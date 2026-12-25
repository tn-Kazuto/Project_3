# UI-RECIPES — Trang công thức `/recipes`, chi tiết `/recipes/:id`, tìm kiếm debounce, Free/Paid 30% & SafeUrl

- **Service / Ứng dụng:** `11-frontend` — React 18 + Vite SPA (`frontend/src/`)
- **Phạm vi trang & thành phần:** `RecipesPage`, `RecipeDetailPage`, `recipe-detail/*`, `useDebouncedValue`, `contentPreview.js`, `recipeVideo.js`, `safeUrl.js`, `withCommunityShareCounts`
- **Mã nguồn đối chiếu:** `frontend/src/pages/public/RecipesPage.jsx`, `frontend/src/pages/public/RecipeDetailPage.jsx`, `frontend/src/utils/contentPreview.js`, `frontend/src/utils/recipeVideo.js`, `frontend/src/utils/safeUrl.js`
- **Fixture chuẩn:** 4 danh mục trực quan, 4 định dạng (ARTICLE/VIDEO/TALKSHOW/LIVESHOW), AbortController chống stale search, cắt 30% tránh double-truncation, chặn `javascript:`/`http://`/path traversal, share/copy/print & feedback.
- **Tổng số test case:** **400** (`Critical`: 146 · `Major`: 193 · `Minor`: 61)
- **Trạng thái thực thi:** Tất cả `Untested` — giữ trống `Kết quả thực tế`, `Người thực hiện`, `Ngày thực hiện` cho đến khi QA thực thi trên bản build mục tiêu.

## Danh sách nhanh

| STT | ID/Mã kiểm thử | Tên kiểm thử | Mức độ ưu tiên | Đánh giá |
|---:|---|---|---|---|
| 1 | `UI-RECIPES-0001` | /recipes [Guest] — tải mặc định trang 1 (All tier, All format) [UI-RECIPES-0001] | Critical | Untested |
| 2 | `UI-RECIPES-0002` | /recipes [Guest] — tìm kiếm từ khóa 'risotto' với debounce 300ms [UI-RECIPES-0002] | Critical | Untested |
| 3 | `UI-RECIPES-0003` | /recipes [Guest] — hủy request chậm bằng AbortController khi gõ từ khóa mới [UI-RECIPES-0003] | Critical | Untested |
| 4 | `UI-RECIPES-0004` | /recipes [Guest] — lọc Access Tier = Free (isFreeOnly=true) [UI-RECIPES-0004] | Major | Untested |
| 5 | `UI-RECIPES-0005` | /recipes [Guest] — lọc Access Tier = Members (isFreeOnly=false) [UI-RECIPES-0005] | Critical | Untested |
| 6 | `UI-RECIPES-0006` | /recipes [Guest] — lọc Format = ARTICLE [UI-RECIPES-0006] | Major | Untested |
| 7 | `UI-RECIPES-0007` | /recipes [Guest] — lọc Format = VIDEO [UI-RECIPES-0007] | Major | Untested |
| 8 | `UI-RECIPES-0008` | /recipes [Guest] — lọc Format = TALKSHOW [UI-RECIPES-0008] | Major | Untested |
| 9 | `UI-RECIPES-0009` | /recipes [Guest] — lọc Format = LIVESHOW [UI-RECIPES-0009] | Major | Untested |
| 10 | `UI-RECIPES-0010` | /recipes [Guest] — chọn danh mục trực quan 01 Juices & Nectars [UI-RECIPES-0010] | Major | Untested |
| 11 | `UI-RECIPES-0011` | /recipes [Guest] — chọn danh mục trực quan 02 Vegetarian Gastronomy (exclude 'non') [UI-RECIPES-0011] | Major | Untested |
| 12 | `UI-RECIPES-0012` | /recipes [Guest] — chọn danh mục trực quan 03 Prime Cuts & Meats [UI-RECIPES-0012] | Major | Untested |
| 13 | `UI-RECIPES-0013` | /recipes [Guest] — chọn danh mục trực quan 04 Artisanal Italian [UI-RECIPES-0013] | Major | Untested |
| 14 | `UI-RECIPES-0014` | /recipes [Guest] — kết hợp Category + Tier + Format + Search đồng thời [UI-RECIPES-0014] | Major | Untested |
| 15 | `UI-RECIPES-0015` | /recipes [Guest] — kết quả rỗng [] từ API: hiển thị EmptyState và nút xóa bộ lọc [UI-RECIPES-0015] | Major | Untested |
| 16 | `UI-RECIPES-0016` | /recipes [Guest] — phân trang sang trang 2 và cuộn mượt lên #catalog-content-section [UI-RECIPES-0016] | Major | Untested |
| 17 | `UI-RECIPES-0017` | /recipes [Guest] — kẹp trang tự động khi currentPage > maxPage sau khi thu hẹp bộ lọc [UI-RECIPES-0017] | Major | Untested |
| 18 | `UI-RECIPES-0018` | /recipes [Guest] — API trả dạng mảng phẳng legacy [] vs dạng phân trang { items, totalCount } [UI-RECIPES-0018] | Major | Untested |
| 19 | `UI-RECIPES-0019` | /recipes [Guest] — API share-counts thất bại/timeout 5000ms nhưng danh sách recipes vẫn hiển thị [UI-RECIPES-0019] | Critical | Untested |
| 20 | `UI-RECIPES-0020` | /recipes [Guest] — API GET /api/recipes lỗi 500 / Network Offline và bấm nút Retry [UI-RECIPES-0020] | Critical | Untested |
| 21 | `UI-RECIPES-0021` | /recipes [Guest] — từ khóa tìm kiếm có khoảng trắng thừa hai đầu ('   risotto   ') [UI-RECIPES-0021] | Major | Untested |
| 22 | `UI-RECIPES-0022` | /recipes [Guest] — từ khóa tìm kiếm chứa ký tự đặc biệt & XSS sentinel [UI-RECIPES-0022] | Major | Untested |
| 23 | `UI-RECIPES-0023` | /recipes [Guest] — chuyển tab từ Recipes sang Tips rồi quay lại Recipes trên cùng trang /recipes [UI-RECIPES-0023] | Major | Untested |
| 24 | `UI-RECIPES-0024` | /recipes [Guest] — kiểm toán: điều hướng SPA từ /recipes sang /tips qua Navbar [UI-RECIPES-0024] | Critical | Untested |
| 25 | `UI-RECIPES-0025` | /recipes [Member active] — tải mặc định trang 1 (All tier, All format) [UI-RECIPES-0025] | Critical | Untested |
| 26 | `UI-RECIPES-0026` | /recipes [Member active] — tìm kiếm từ khóa 'risotto' với debounce 300ms [UI-RECIPES-0026] | Critical | Untested |
| 27 | `UI-RECIPES-0027` | /recipes [Member active] — hủy request chậm bằng AbortController khi gõ từ khóa mới [UI-RECIPES-0027] | Critical | Untested |
| 28 | `UI-RECIPES-0028` | /recipes [Member active] — lọc Access Tier = Free (isFreeOnly=true) [UI-RECIPES-0028] | Major | Untested |
| 29 | `UI-RECIPES-0029` | /recipes [Member active] — lọc Access Tier = Members (isFreeOnly=false) [UI-RECIPES-0029] | Critical | Untested |
| 30 | `UI-RECIPES-0030` | /recipes [Member active] — lọc Format = ARTICLE [UI-RECIPES-0030] | Major | Untested |
| 31 | `UI-RECIPES-0031` | /recipes [Member active] — lọc Format = VIDEO [UI-RECIPES-0031] | Major | Untested |
| 32 | `UI-RECIPES-0032` | /recipes [Member active] — lọc Format = TALKSHOW [UI-RECIPES-0032] | Major | Untested |
| 33 | `UI-RECIPES-0033` | /recipes [Member active] — lọc Format = LIVESHOW [UI-RECIPES-0033] | Major | Untested |
| 34 | `UI-RECIPES-0034` | /recipes [Member active] — chọn danh mục trực quan 01 Juices & Nectars [UI-RECIPES-0034] | Major | Untested |
| 35 | `UI-RECIPES-0035` | /recipes [Member active] — chọn danh mục trực quan 02 Vegetarian Gastronomy (exclude 'non') [UI-RECIPES-0035] | Major | Untested |
| 36 | `UI-RECIPES-0036` | /recipes [Member active] — chọn danh mục trực quan 03 Prime Cuts & Meats [UI-RECIPES-0036] | Major | Untested |
| 37 | `UI-RECIPES-0037` | /recipes [Member active] — chọn danh mục trực quan 04 Artisanal Italian [UI-RECIPES-0037] | Major | Untested |
| 38 | `UI-RECIPES-0038` | /recipes [Member active] — kết hợp Category + Tier + Format + Search đồng thời [UI-RECIPES-0038] | Major | Untested |
| 39 | `UI-RECIPES-0039` | /recipes [Member active] — kết quả rỗng [] từ API: hiển thị EmptyState và nút xóa bộ lọc [UI-RECIPES-0039] | Major | Untested |
| 40 | `UI-RECIPES-0040` | /recipes [Member active] — phân trang sang trang 2 và cuộn mượt lên #catalog-content-section [UI-RECIPES-0040] | Major | Untested |
| 41 | `UI-RECIPES-0041` | /recipes [Member active] — kẹp trang tự động khi currentPage > maxPage sau khi thu hẹp bộ lọc [UI-RECIPES-0041] | Major | Untested |
| 42 | `UI-RECIPES-0042` | /recipes [Member active] — API trả dạng mảng phẳng legacy [] vs dạng phân trang { items, totalCount } [UI-RECIPES-0042] | Major | Untested |
| 43 | `UI-RECIPES-0043` | /recipes [Member active] — API share-counts thất bại/timeout 5000ms nhưng danh sách recipes vẫn hiển thị [UI-RECIPES-0043] | Critical | Untested |
| 44 | `UI-RECIPES-0044` | /recipes [Member active] — API GET /api/recipes lỗi 500 / Network Offline và bấm nút Retry [UI-RECIPES-0044] | Critical | Untested |
| 45 | `UI-RECIPES-0045` | /recipes [Member active] — từ khóa tìm kiếm có khoảng trắng thừa hai đầu ('   risotto   ') [UI-RECIPES-0045] | Major | Untested |
| 46 | `UI-RECIPES-0046` | /recipes [Member active] — từ khóa tìm kiếm chứa ký tự đặc biệt & XSS sentinel [UI-RECIPES-0046] | Major | Untested |
| 47 | `UI-RECIPES-0047` | /recipes [Member active] — chuyển tab từ Recipes sang Tips rồi quay lại Recipes trên cùng trang /recipes [UI-RECIPES-0047] | Major | Untested |
| 48 | `UI-RECIPES-0048` | /recipes [Member active] — kiểm toán: điều hướng SPA từ /recipes sang /tips qua Navbar [UI-RECIPES-0048] | Critical | Untested |
| 49 | `UI-RECIPES-0049` | /recipes [Member expired] — tải mặc định trang 1 (All tier, All format) [UI-RECIPES-0049] | Critical | Untested |
| 50 | `UI-RECIPES-0050` | /recipes [Member expired] — tìm kiếm từ khóa 'risotto' với debounce 300ms [UI-RECIPES-0050] | Critical | Untested |
| 51 | `UI-RECIPES-0051` | /recipes [Member expired] — hủy request chậm bằng AbortController khi gõ từ khóa mới [UI-RECIPES-0051] | Critical | Untested |
| 52 | `UI-RECIPES-0052` | /recipes [Member expired] — lọc Access Tier = Free (isFreeOnly=true) [UI-RECIPES-0052] | Major | Untested |
| 53 | `UI-RECIPES-0053` | /recipes [Member expired] — lọc Access Tier = Members (isFreeOnly=false) [UI-RECIPES-0053] | Critical | Untested |
| 54 | `UI-RECIPES-0054` | /recipes [Member expired] — lọc Format = ARTICLE [UI-RECIPES-0054] | Major | Untested |
| 55 | `UI-RECIPES-0055` | /recipes [Member expired] — lọc Format = VIDEO [UI-RECIPES-0055] | Major | Untested |
| 56 | `UI-RECIPES-0056` | /recipes [Member expired] — lọc Format = TALKSHOW [UI-RECIPES-0056] | Major | Untested |
| 57 | `UI-RECIPES-0057` | /recipes [Member expired] — lọc Format = LIVESHOW [UI-RECIPES-0057] | Major | Untested |
| 58 | `UI-RECIPES-0058` | /recipes [Member expired] — chọn danh mục trực quan 01 Juices & Nectars [UI-RECIPES-0058] | Major | Untested |
| 59 | `UI-RECIPES-0059` | /recipes [Member expired] — chọn danh mục trực quan 02 Vegetarian Gastronomy (exclude 'non') [UI-RECIPES-0059] | Major | Untested |
| 60 | `UI-RECIPES-0060` | /recipes [Member expired] — chọn danh mục trực quan 03 Prime Cuts & Meats [UI-RECIPES-0060] | Major | Untested |
| 61 | `UI-RECIPES-0061` | /recipes [Member expired] — chọn danh mục trực quan 04 Artisanal Italian [UI-RECIPES-0061] | Major | Untested |
| 62 | `UI-RECIPES-0062` | /recipes [Member expired] — kết hợp Category + Tier + Format + Search đồng thời [UI-RECIPES-0062] | Major | Untested |
| 63 | `UI-RECIPES-0063` | /recipes [Member expired] — kết quả rỗng [] từ API: hiển thị EmptyState và nút xóa bộ lọc [UI-RECIPES-0063] | Major | Untested |
| 64 | `UI-RECIPES-0064` | /recipes [Member expired] — phân trang sang trang 2 và cuộn mượt lên #catalog-content-section [UI-RECIPES-0064] | Major | Untested |
| 65 | `UI-RECIPES-0065` | /recipes [Member expired] — kẹp trang tự động khi currentPage > maxPage sau khi thu hẹp bộ lọc [UI-RECIPES-0065] | Major | Untested |
| 66 | `UI-RECIPES-0066` | /recipes [Member expired] — API trả dạng mảng phẳng legacy [] vs dạng phân trang { items, totalCount } [UI-RECIPES-0066] | Major | Untested |
| 67 | `UI-RECIPES-0067` | /recipes [Member expired] — API share-counts thất bại/timeout 5000ms nhưng danh sách recipes vẫn hiển thị [UI-RECIPES-0067] | Critical | Untested |
| 68 | `UI-RECIPES-0068` | /recipes [Member expired] — API GET /api/recipes lỗi 500 / Network Offline và bấm nút Retry [UI-RECIPES-0068] | Critical | Untested |
| 69 | `UI-RECIPES-0069` | /recipes [Member expired] — từ khóa tìm kiếm có khoảng trắng thừa hai đầu ('   risotto   ') [UI-RECIPES-0069] | Major | Untested |
| 70 | `UI-RECIPES-0070` | /recipes [Member expired] — từ khóa tìm kiếm chứa ký tự đặc biệt & XSS sentinel [UI-RECIPES-0070] | Major | Untested |
| 71 | `UI-RECIPES-0071` | /recipes [Member expired] — chuyển tab từ Recipes sang Tips rồi quay lại Recipes trên cùng trang /recipes [UI-RECIPES-0071] | Major | Untested |
| 72 | `UI-RECIPES-0072` | /recipes [Member expired] — kiểm toán: điều hướng SPA từ /recipes sang /tips qua Navbar [UI-RECIPES-0072] | Critical | Untested |
| 73 | `UI-RECIPES-0073` | /recipes [Chef] — tải mặc định trang 1 (All tier, All format) [UI-RECIPES-0073] | Critical | Untested |
| 74 | `UI-RECIPES-0074` | /recipes [Chef] — tìm kiếm từ khóa 'risotto' với debounce 300ms [UI-RECIPES-0074] | Critical | Untested |
| 75 | `UI-RECIPES-0075` | /recipes [Chef] — hủy request chậm bằng AbortController khi gõ từ khóa mới [UI-RECIPES-0075] | Critical | Untested |
| 76 | `UI-RECIPES-0076` | /recipes [Chef] — lọc Access Tier = Free (isFreeOnly=true) [UI-RECIPES-0076] | Major | Untested |
| 77 | `UI-RECIPES-0077` | /recipes [Chef] — lọc Access Tier = Members (isFreeOnly=false) [UI-RECIPES-0077] | Critical | Untested |
| 78 | `UI-RECIPES-0078` | /recipes [Chef] — lọc Format = ARTICLE [UI-RECIPES-0078] | Major | Untested |
| 79 | `UI-RECIPES-0079` | /recipes [Chef] — lọc Format = VIDEO [UI-RECIPES-0079] | Major | Untested |
| 80 | `UI-RECIPES-0080` | /recipes [Chef] — lọc Format = TALKSHOW [UI-RECIPES-0080] | Major | Untested |
| 81 | `UI-RECIPES-0081` | /recipes [Chef] — lọc Format = LIVESHOW [UI-RECIPES-0081] | Major | Untested |
| 82 | `UI-RECIPES-0082` | /recipes [Chef] — chọn danh mục trực quan 01 Juices & Nectars [UI-RECIPES-0082] | Major | Untested |
| 83 | `UI-RECIPES-0083` | /recipes [Chef] — chọn danh mục trực quan 02 Vegetarian Gastronomy (exclude 'non') [UI-RECIPES-0083] | Major | Untested |
| 84 | `UI-RECIPES-0084` | /recipes [Chef] — chọn danh mục trực quan 03 Prime Cuts & Meats [UI-RECIPES-0084] | Major | Untested |
| 85 | `UI-RECIPES-0085` | /recipes [Chef] — chọn danh mục trực quan 04 Artisanal Italian [UI-RECIPES-0085] | Major | Untested |
| 86 | `UI-RECIPES-0086` | /recipes [Chef] — kết hợp Category + Tier + Format + Search đồng thời [UI-RECIPES-0086] | Major | Untested |
| 87 | `UI-RECIPES-0087` | /recipes [Chef] — kết quả rỗng [] từ API: hiển thị EmptyState và nút xóa bộ lọc [UI-RECIPES-0087] | Major | Untested |
| 88 | `UI-RECIPES-0088` | /recipes [Chef] — phân trang sang trang 2 và cuộn mượt lên #catalog-content-section [UI-RECIPES-0088] | Major | Untested |
| 89 | `UI-RECIPES-0089` | /recipes [Chef] — kẹp trang tự động khi currentPage > maxPage sau khi thu hẹp bộ lọc [UI-RECIPES-0089] | Major | Untested |
| 90 | `UI-RECIPES-0090` | /recipes [Chef] — API trả dạng mảng phẳng legacy [] vs dạng phân trang { items, totalCount } [UI-RECIPES-0090] | Major | Untested |
| 91 | `UI-RECIPES-0091` | /recipes [Chef] — API share-counts thất bại/timeout 5000ms nhưng danh sách recipes vẫn hiển thị [UI-RECIPES-0091] | Critical | Untested |
| 92 | `UI-RECIPES-0092` | /recipes [Chef] — API GET /api/recipes lỗi 500 / Network Offline và bấm nút Retry [UI-RECIPES-0092] | Critical | Untested |
| 93 | `UI-RECIPES-0093` | /recipes [Chef] — từ khóa tìm kiếm có khoảng trắng thừa hai đầu ('   risotto   ') [UI-RECIPES-0093] | Major | Untested |
| 94 | `UI-RECIPES-0094` | /recipes [Chef] — từ khóa tìm kiếm chứa ký tự đặc biệt & XSS sentinel [UI-RECIPES-0094] | Major | Untested |
| 95 | `UI-RECIPES-0095` | /recipes [Chef] — chuyển tab từ Recipes sang Tips rồi quay lại Recipes trên cùng trang /recipes [UI-RECIPES-0095] | Major | Untested |
| 96 | `UI-RECIPES-0096` | /recipes [Chef] — kiểm toán: điều hướng SPA từ /recipes sang /tips qua Navbar [UI-RECIPES-0096] | Critical | Untested |
| 97 | `UI-RECIPES-0097` | /recipes [Admin] — tải mặc định trang 1 (All tier, All format) [UI-RECIPES-0097] | Critical | Untested |
| 98 | `UI-RECIPES-0098` | /recipes [Admin] — tìm kiếm từ khóa 'risotto' với debounce 300ms [UI-RECIPES-0098] | Critical | Untested |
| 99 | `UI-RECIPES-0099` | /recipes [Admin] — hủy request chậm bằng AbortController khi gõ từ khóa mới [UI-RECIPES-0099] | Critical | Untested |
| 100 | `UI-RECIPES-0100` | /recipes [Admin] — lọc Access Tier = Free (isFreeOnly=true) [UI-RECIPES-0100] | Major | Untested |
| 101 | `UI-RECIPES-0101` | /recipes [Admin] — lọc Access Tier = Members (isFreeOnly=false) [UI-RECIPES-0101] | Critical | Untested |
| 102 | `UI-RECIPES-0102` | /recipes [Admin] — lọc Format = ARTICLE [UI-RECIPES-0102] | Major | Untested |
| 103 | `UI-RECIPES-0103` | /recipes [Admin] — lọc Format = VIDEO [UI-RECIPES-0103] | Major | Untested |
| 104 | `UI-RECIPES-0104` | /recipes [Admin] — lọc Format = TALKSHOW [UI-RECIPES-0104] | Major | Untested |
| 105 | `UI-RECIPES-0105` | /recipes [Admin] — lọc Format = LIVESHOW [UI-RECIPES-0105] | Major | Untested |
| 106 | `UI-RECIPES-0106` | /recipes [Admin] — chọn danh mục trực quan 01 Juices & Nectars [UI-RECIPES-0106] | Major | Untested |
| 107 | `UI-RECIPES-0107` | /recipes [Admin] — chọn danh mục trực quan 02 Vegetarian Gastronomy (exclude 'non') [UI-RECIPES-0107] | Major | Untested |
| 108 | `UI-RECIPES-0108` | /recipes [Admin] — chọn danh mục trực quan 03 Prime Cuts & Meats [UI-RECIPES-0108] | Major | Untested |
| 109 | `UI-RECIPES-0109` | /recipes [Admin] — chọn danh mục trực quan 04 Artisanal Italian [UI-RECIPES-0109] | Major | Untested |
| 110 | `UI-RECIPES-0110` | /recipes [Admin] — kết hợp Category + Tier + Format + Search đồng thời [UI-RECIPES-0110] | Major | Untested |
| 111 | `UI-RECIPES-0111` | /recipes [Admin] — kết quả rỗng [] từ API: hiển thị EmptyState và nút xóa bộ lọc [UI-RECIPES-0111] | Major | Untested |
| 112 | `UI-RECIPES-0112` | /recipes [Admin] — phân trang sang trang 2 và cuộn mượt lên #catalog-content-section [UI-RECIPES-0112] | Major | Untested |
| 113 | `UI-RECIPES-0113` | /recipes [Admin] — kẹp trang tự động khi currentPage > maxPage sau khi thu hẹp bộ lọc [UI-RECIPES-0113] | Major | Untested |
| 114 | `UI-RECIPES-0114` | /recipes [Admin] — API trả dạng mảng phẳng legacy [] vs dạng phân trang { items, totalCount } [UI-RECIPES-0114] | Major | Untested |
| 115 | `UI-RECIPES-0115` | /recipes [Admin] — API share-counts thất bại/timeout 5000ms nhưng danh sách recipes vẫn hiển thị [UI-RECIPES-0115] | Critical | Untested |
| 116 | `UI-RECIPES-0116` | /recipes [Admin] — API GET /api/recipes lỗi 500 / Network Offline và bấm nút Retry [UI-RECIPES-0116] | Critical | Untested |
| 117 | `UI-RECIPES-0117` | /recipes [Admin] — từ khóa tìm kiếm có khoảng trắng thừa hai đầu ('   risotto   ') [UI-RECIPES-0117] | Major | Untested |
| 118 | `UI-RECIPES-0118` | /recipes [Admin] — từ khóa tìm kiếm chứa ký tự đặc biệt & XSS sentinel [UI-RECIPES-0118] | Major | Untested |
| 119 | `UI-RECIPES-0119` | /recipes [Admin] — chuyển tab từ Recipes sang Tips rồi quay lại Recipes trên cùng trang /recipes [UI-RECIPES-0119] | Major | Untested |
| 120 | `UI-RECIPES-0120` | /recipes [Admin] — kiểm toán: điều hướng SPA từ /recipes sang /tips qua Navbar [UI-RECIPES-0120] | Critical | Untested |
| 121 | `UI-RECIPES-0121` | /recipes/:id [Guest] — Xem chi tiết công thức Miễn phí (isFree=true, recipeId=501) với đầy đủ nguyên liệu và quy trình [UI-RECIPES-0121] | Critical | Untested |
| 122 | `UI-RECIPES-0122` | /recipes/:id [Guest] — Truy cập công thức Trả phí (isFree=false, recipeId=502) theo phản hồi phân quyền chuẩn của server [UI-RECIPES-0122] | Critical | Untested |
| 123 | `UI-RECIPES-0123` | /recipes/:id [Guest] — Cơ chế chống cắt đúp 30% (shouldClientTruncate = isPreview && !recipe.isContentTruncated) trên bài Paid [UI-RECIPES-0123] | Critical | Untested |
| 124 | `UI-RECIPES-0124` | /recipes/:id [Guest] — Fallback cắt 30% phía Client khi payload bài Paid chưa gắn cờ isContentTruncated (isContentTruncated=false) [UI-RECIPES-0124] | Critical | Untested |
| 125 | `UI-RECIPES-0125` | /recipes/:id [Guest] — Xử lý khi endpoint GET /api/recipes/502 trả thẳng mã HTTP 403 Forbidden [UI-RECIPES-0125] | Critical | Untested |
| 126 | `UI-RECIPES-0126` | /recipes/:id [Guest] — Kiểm toán đồng bộ phiên đăng nhập khi trạng thái AuthContext thay đổi ngay trên trang /recipes/502 [UI-RECIPES-0126] | Critical | Untested |
| 127 | `UI-RECIPES-0127` | /recipes/:id [Guest] — Công thức không tồn tại (HTTP 404) hoặc tham số route không phải số (/recipes/not-a-number) [UI-RECIPES-0127] | Major | Untested |
| 128 | `UI-RECIPES-0128` | /recipes/:id [Guest] — Phục hồi sau lỗi mạng / HTTP 500 trên /recipes/501 bằng nút Retry (gọi fetchRecipe()) [UI-RECIPES-0128] | Critical | Untested |
| 129 | `UI-RECIPES-0129` | /recipes/:id [Guest] — Hiển thị khung xương RecipeDetailSkeleton chống nhảy bố cục (CLS) khi mạng chậm [UI-RECIPES-0129] | Minor | Untested |
| 130 | `UI-RECIPES-0130` | /recipes/:id [Guest] — Phân tích danh sách nguyên liệu phân tách bằng xuống dòng CRLF/LF và dấu chấm tròn '•' [UI-RECIPES-0130] | Major | Untested |
| 131 | `UI-RECIPES-0131` | /recipes/:id [Guest] — Bảo toàn dấu phẩy nằm trong ngoặc đơn nguyên liệu (regex /,(?![^(]*\))/) trên dòng đơn [UI-RECIPES-0131] | Critical | Untested |
| 132 | `UI-RECIPES-0132` | /recipes/:id [Guest] — Xử lý công thức chỉ viết thành 1 đoạn văn dài duy nhất (single-paragraph fallback sang splitHalfText) [UI-RECIPES-0132] | Major | Untested |
| 133 | `UI-RECIPES-0133` | /recipes/:id [Guest] — Xử lý biên văn bản chỉ có đúng 2 từ khi từ đầu rất ngắn trong bộ cắt preview [UI-RECIPES-0133] | Major | Untested |
| 134 | `UI-RECIPES-0134` | /recipes/:id [Guest] — Chống thực thi Stored XSS trong Tiêu đề, Nguyên liệu và Quy trình nấu [UI-RECIPES-0134] | Critical | Untested |
| 135 | `UI-RECIPES-0135` | /recipes/:id [Guest] — Chống vỡ bố cục 2 cột Ingredients / Procedure khi gặp chuỗi văn bản dài 10.000 ký tự [UI-RECIPES-0135] | Minor | Untested |
| 136 | `UI-RECIPES-0136` | /recipes/:id [Guest] — Sao chép liên kết bài viết (Copy Link -> clipboard + POST /api/recipes/:id/share channel='link') [UI-RECIPES-0136] | Major | Untested |
| 137 | `UI-RECIPES-0137` | /recipes/:id [Guest] — Chia sẻ lên Facebook (window.open sharer URL đã encode + POST /api/recipes/:id/share channel='facebook') [UI-RECIPES-0137] | Major | Untested |
| 138 | `UI-RECIPES-0138` | /recipes/:id [Guest] — Suy giảm êm ái khi API ghi nhận lượt chia sẻ (/share) trả lỗi 500 hoặc timeout [UI-RECIPES-0138] | Minor | Untested |
| 139 | `UI-RECIPES-0139` | /recipes/:id [Guest] — Hiển thị trình phát video Masterclass (contentType='VIDEO') theo tầng quyền truy cập [UI-RECIPES-0139] | Critical | Untested |
| 140 | `UI-RECIPES-0140` | /recipes/:id [Guest] — Chế độ In ấn Dossier 5 sao (@media print) trên bài viết đang mở [UI-RECIPES-0140] | Major | Untested |
| 141 | `UI-RECIPES-0141` | /recipes/:id [Member active] — Xem chi tiết công thức Miễn phí (isFree=true, recipeId=501) với đầy đủ nguyên liệu và quy trình [UI-RECIPES-0141] | Critical | Untested |
| 142 | `UI-RECIPES-0142` | /recipes/:id [Member active] — Truy cập công thức Trả phí (isFree=false, recipeId=502) theo phản hồi phân quyền chuẩn của server [UI-RECIPES-0142] | Critical | Untested |
| 143 | `UI-RECIPES-0143` | /recipes/:id [Member active] — Cơ chế chống cắt đúp 30% (shouldClientTruncate = isPreview && !recipe.isContentTruncated) trên bài Paid [UI-RECIPES-0143] | Critical | Untested |
| 144 | `UI-RECIPES-0144` | /recipes/:id [Member active] — Fallback cắt 30% phía Client khi payload bài Paid chưa gắn cờ isContentTruncated (isContentTruncated=false) [UI-RECIPES-0144] | Critical | Untested |
| 145 | `UI-RECIPES-0145` | /recipes/:id [Member active] — Xử lý khi endpoint GET /api/recipes/502 trả thẳng mã HTTP 403 Forbidden [UI-RECIPES-0145] | Critical | Untested |
| 146 | `UI-RECIPES-0146` | /recipes/:id [Member active] — Kiểm toán đồng bộ phiên đăng nhập khi trạng thái AuthContext thay đổi ngay trên trang /recipes/502 [UI-RECIPES-0146] | Critical | Untested |
| 147 | `UI-RECIPES-0147` | /recipes/:id [Member active] — Công thức không tồn tại (HTTP 404) hoặc tham số route không phải số (/recipes/not-a-number) [UI-RECIPES-0147] | Major | Untested |
| 148 | `UI-RECIPES-0148` | /recipes/:id [Member active] — Phục hồi sau lỗi mạng / HTTP 500 trên /recipes/501 bằng nút Retry (gọi fetchRecipe()) [UI-RECIPES-0148] | Critical | Untested |
| 149 | `UI-RECIPES-0149` | /recipes/:id [Member active] — Hiển thị khung xương RecipeDetailSkeleton chống nhảy bố cục (CLS) khi mạng chậm [UI-RECIPES-0149] | Minor | Untested |
| 150 | `UI-RECIPES-0150` | /recipes/:id [Member active] — Phân tích danh sách nguyên liệu phân tách bằng xuống dòng CRLF/LF và dấu chấm tròn '•' [UI-RECIPES-0150] | Major | Untested |
| 151 | `UI-RECIPES-0151` | /recipes/:id [Member active] — Bảo toàn dấu phẩy nằm trong ngoặc đơn nguyên liệu (regex /,(?![^(]*\))/) trên dòng đơn [UI-RECIPES-0151] | Critical | Untested |
| 152 | `UI-RECIPES-0152` | /recipes/:id [Member active] — Xử lý công thức chỉ viết thành 1 đoạn văn dài duy nhất (single-paragraph fallback sang splitHalfText) [UI-RECIPES-0152] | Major | Untested |
| 153 | `UI-RECIPES-0153` | /recipes/:id [Member active] — Xử lý biên văn bản chỉ có đúng 2 từ khi từ đầu rất ngắn trong bộ cắt preview [UI-RECIPES-0153] | Major | Untested |
| 154 | `UI-RECIPES-0154` | /recipes/:id [Member active] — Chống thực thi Stored XSS trong Tiêu đề, Nguyên liệu và Quy trình nấu [UI-RECIPES-0154] | Critical | Untested |
| 155 | `UI-RECIPES-0155` | /recipes/:id [Member active] — Chống vỡ bố cục 2 cột Ingredients / Procedure khi gặp chuỗi văn bản dài 10.000 ký tự [UI-RECIPES-0155] | Minor | Untested |
| 156 | `UI-RECIPES-0156` | /recipes/:id [Member active] — Sao chép liên kết bài viết (Copy Link -> clipboard + POST /api/recipes/:id/share channel='link') [UI-RECIPES-0156] | Major | Untested |
| 157 | `UI-RECIPES-0157` | /recipes/:id [Member active] — Chia sẻ lên Facebook (window.open sharer URL đã encode + POST /api/recipes/:id/share channel='facebook') [UI-RECIPES-0157] | Major | Untested |
| 158 | `UI-RECIPES-0158` | /recipes/:id [Member active] — Suy giảm êm ái khi API ghi nhận lượt chia sẻ (/share) trả lỗi 500 hoặc timeout [UI-RECIPES-0158] | Minor | Untested |
| 159 | `UI-RECIPES-0159` | /recipes/:id [Member active] — Hiển thị trình phát video Masterclass (contentType='VIDEO') theo tầng quyền truy cập [UI-RECIPES-0159] | Critical | Untested |
| 160 | `UI-RECIPES-0160` | /recipes/:id [Member active] — Chế độ In ấn Dossier 5 sao (@media print) trên bài viết đang mở [UI-RECIPES-0160] | Major | Untested |
| 161 | `UI-RECIPES-0161` | /recipes/:id [Member expired] — Xem chi tiết công thức Miễn phí (isFree=true, recipeId=501) với đầy đủ nguyên liệu và quy trình [UI-RECIPES-0161] | Critical | Untested |
| 162 | `UI-RECIPES-0162` | /recipes/:id [Member expired] — Truy cập công thức Trả phí (isFree=false, recipeId=502) theo phản hồi phân quyền chuẩn của server [UI-RECIPES-0162] | Critical | Untested |
| 163 | `UI-RECIPES-0163` | /recipes/:id [Member expired] — Cơ chế chống cắt đúp 30% (shouldClientTruncate = isPreview && !recipe.isContentTruncated) trên bài Paid [UI-RECIPES-0163] | Critical | Untested |
| 164 | `UI-RECIPES-0164` | /recipes/:id [Member expired] — Fallback cắt 30% phía Client khi payload bài Paid chưa gắn cờ isContentTruncated (isContentTruncated=false) [UI-RECIPES-0164] | Critical | Untested |
| 165 | `UI-RECIPES-0165` | /recipes/:id [Member expired] — Xử lý khi endpoint GET /api/recipes/502 trả thẳng mã HTTP 403 Forbidden [UI-RECIPES-0165] | Critical | Untested |
| 166 | `UI-RECIPES-0166` | /recipes/:id [Member expired] — Kiểm toán đồng bộ phiên đăng nhập khi trạng thái AuthContext thay đổi ngay trên trang /recipes/502 [UI-RECIPES-0166] | Critical | Untested |
| 167 | `UI-RECIPES-0167` | /recipes/:id [Member expired] — Công thức không tồn tại (HTTP 404) hoặc tham số route không phải số (/recipes/not-a-number) [UI-RECIPES-0167] | Major | Untested |
| 168 | `UI-RECIPES-0168` | /recipes/:id [Member expired] — Phục hồi sau lỗi mạng / HTTP 500 trên /recipes/501 bằng nút Retry (gọi fetchRecipe()) [UI-RECIPES-0168] | Critical | Untested |
| 169 | `UI-RECIPES-0169` | /recipes/:id [Member expired] — Hiển thị khung xương RecipeDetailSkeleton chống nhảy bố cục (CLS) khi mạng chậm [UI-RECIPES-0169] | Minor | Untested |
| 170 | `UI-RECIPES-0170` | /recipes/:id [Member expired] — Phân tích danh sách nguyên liệu phân tách bằng xuống dòng CRLF/LF và dấu chấm tròn '•' [UI-RECIPES-0170] | Major | Untested |
| 171 | `UI-RECIPES-0171` | /recipes/:id [Member expired] — Bảo toàn dấu phẩy nằm trong ngoặc đơn nguyên liệu (regex /,(?![^(]*\))/) trên dòng đơn [UI-RECIPES-0171] | Critical | Untested |
| 172 | `UI-RECIPES-0172` | /recipes/:id [Member expired] — Xử lý công thức chỉ viết thành 1 đoạn văn dài duy nhất (single-paragraph fallback sang splitHalfText) [UI-RECIPES-0172] | Major | Untested |
| 173 | `UI-RECIPES-0173` | /recipes/:id [Member expired] — Xử lý biên văn bản chỉ có đúng 2 từ khi từ đầu rất ngắn trong bộ cắt preview [UI-RECIPES-0173] | Major | Untested |
| 174 | `UI-RECIPES-0174` | /recipes/:id [Member expired] — Chống thực thi Stored XSS trong Tiêu đề, Nguyên liệu và Quy trình nấu [UI-RECIPES-0174] | Critical | Untested |
| 175 | `UI-RECIPES-0175` | /recipes/:id [Member expired] — Chống vỡ bố cục 2 cột Ingredients / Procedure khi gặp chuỗi văn bản dài 10.000 ký tự [UI-RECIPES-0175] | Minor | Untested |
| 176 | `UI-RECIPES-0176` | /recipes/:id [Member expired] — Sao chép liên kết bài viết (Copy Link -> clipboard + POST /api/recipes/:id/share channel='link') [UI-RECIPES-0176] | Major | Untested |
| 177 | `UI-RECIPES-0177` | /recipes/:id [Member expired] — Chia sẻ lên Facebook (window.open sharer URL đã encode + POST /api/recipes/:id/share channel='facebook') [UI-RECIPES-0177] | Major | Untested |
| 178 | `UI-RECIPES-0178` | /recipes/:id [Member expired] — Suy giảm êm ái khi API ghi nhận lượt chia sẻ (/share) trả lỗi 500 hoặc timeout [UI-RECIPES-0178] | Minor | Untested |
| 179 | `UI-RECIPES-0179` | /recipes/:id [Member expired] — Hiển thị trình phát video Masterclass (contentType='VIDEO') theo tầng quyền truy cập [UI-RECIPES-0179] | Critical | Untested |
| 180 | `UI-RECIPES-0180` | /recipes/:id [Member expired] — Chế độ In ấn Dossier 5 sao (@media print) trên bài viết đang mở [UI-RECIPES-0180] | Major | Untested |
| 181 | `UI-RECIPES-0181` | /recipes/:id [Chef] — Xem chi tiết công thức Miễn phí (isFree=true, recipeId=501) với đầy đủ nguyên liệu và quy trình [UI-RECIPES-0181] | Critical | Untested |
| 182 | `UI-RECIPES-0182` | /recipes/:id [Chef] — Truy cập công thức Trả phí (isFree=false, recipeId=502) theo phản hồi phân quyền chuẩn của server [UI-RECIPES-0182] | Critical | Untested |
| 183 | `UI-RECIPES-0183` | /recipes/:id [Chef] — Cơ chế chống cắt đúp 30% (shouldClientTruncate = isPreview && !recipe.isContentTruncated) trên bài Paid [UI-RECIPES-0183] | Critical | Untested |
| 184 | `UI-RECIPES-0184` | /recipes/:id [Chef] — Fallback cắt 30% phía Client khi payload bài Paid chưa gắn cờ isContentTruncated (isContentTruncated=false) [UI-RECIPES-0184] | Critical | Untested |
| 185 | `UI-RECIPES-0185` | /recipes/:id [Chef] — Xử lý khi endpoint GET /api/recipes/502 trả thẳng mã HTTP 403 Forbidden [UI-RECIPES-0185] | Critical | Untested |
| 186 | `UI-RECIPES-0186` | /recipes/:id [Chef] — Kiểm toán đồng bộ phiên đăng nhập khi trạng thái AuthContext thay đổi ngay trên trang /recipes/502 [UI-RECIPES-0186] | Critical | Untested |
| 187 | `UI-RECIPES-0187` | /recipes/:id [Chef] — Công thức không tồn tại (HTTP 404) hoặc tham số route không phải số (/recipes/not-a-number) [UI-RECIPES-0187] | Major | Untested |
| 188 | `UI-RECIPES-0188` | /recipes/:id [Chef] — Phục hồi sau lỗi mạng / HTTP 500 trên /recipes/501 bằng nút Retry (gọi fetchRecipe()) [UI-RECIPES-0188] | Critical | Untested |
| 189 | `UI-RECIPES-0189` | /recipes/:id [Chef] — Hiển thị khung xương RecipeDetailSkeleton chống nhảy bố cục (CLS) khi mạng chậm [UI-RECIPES-0189] | Minor | Untested |
| 190 | `UI-RECIPES-0190` | /recipes/:id [Chef] — Phân tích danh sách nguyên liệu phân tách bằng xuống dòng CRLF/LF và dấu chấm tròn '•' [UI-RECIPES-0190] | Major | Untested |
| 191 | `UI-RECIPES-0191` | /recipes/:id [Chef] — Bảo toàn dấu phẩy nằm trong ngoặc đơn nguyên liệu (regex /,(?![^(]*\))/) trên dòng đơn [UI-RECIPES-0191] | Critical | Untested |
| 192 | `UI-RECIPES-0192` | /recipes/:id [Chef] — Xử lý công thức chỉ viết thành 1 đoạn văn dài duy nhất (single-paragraph fallback sang splitHalfText) [UI-RECIPES-0192] | Major | Untested |
| 193 | `UI-RECIPES-0193` | /recipes/:id [Chef] — Xử lý biên văn bản chỉ có đúng 2 từ khi từ đầu rất ngắn trong bộ cắt preview [UI-RECIPES-0193] | Major | Untested |
| 194 | `UI-RECIPES-0194` | /recipes/:id [Chef] — Chống thực thi Stored XSS trong Tiêu đề, Nguyên liệu và Quy trình nấu [UI-RECIPES-0194] | Critical | Untested |
| 195 | `UI-RECIPES-0195` | /recipes/:id [Chef] — Chống vỡ bố cục 2 cột Ingredients / Procedure khi gặp chuỗi văn bản dài 10.000 ký tự [UI-RECIPES-0195] | Minor | Untested |
| 196 | `UI-RECIPES-0196` | /recipes/:id [Chef] — Sao chép liên kết bài viết (Copy Link -> clipboard + POST /api/recipes/:id/share channel='link') [UI-RECIPES-0196] | Major | Untested |
| 197 | `UI-RECIPES-0197` | /recipes/:id [Chef] — Chia sẻ lên Facebook (window.open sharer URL đã encode + POST /api/recipes/:id/share channel='facebook') [UI-RECIPES-0197] | Major | Untested |
| 198 | `UI-RECIPES-0198` | /recipes/:id [Chef] — Suy giảm êm ái khi API ghi nhận lượt chia sẻ (/share) trả lỗi 500 hoặc timeout [UI-RECIPES-0198] | Minor | Untested |
| 199 | `UI-RECIPES-0199` | /recipes/:id [Chef] — Hiển thị trình phát video Masterclass (contentType='VIDEO') theo tầng quyền truy cập [UI-RECIPES-0199] | Critical | Untested |
| 200 | `UI-RECIPES-0200` | /recipes/:id [Chef] — Chế độ In ấn Dossier 5 sao (@media print) trên bài viết đang mở [UI-RECIPES-0200] | Major | Untested |
| 201 | `UI-RECIPES-0201` | /recipes/:id [Admin] — Xem chi tiết công thức Miễn phí (isFree=true, recipeId=501) với đầy đủ nguyên liệu và quy trình [UI-RECIPES-0201] | Critical | Untested |
| 202 | `UI-RECIPES-0202` | /recipes/:id [Admin] — Truy cập công thức Trả phí (isFree=false, recipeId=502) theo phản hồi phân quyền chuẩn của server [UI-RECIPES-0202] | Critical | Untested |
| 203 | `UI-RECIPES-0203` | /recipes/:id [Admin] — Cơ chế chống cắt đúp 30% (shouldClientTruncate = isPreview && !recipe.isContentTruncated) trên bài Paid [UI-RECIPES-0203] | Critical | Untested |
| 204 | `UI-RECIPES-0204` | /recipes/:id [Admin] — Fallback cắt 30% phía Client khi payload bài Paid chưa gắn cờ isContentTruncated (isContentTruncated=false) [UI-RECIPES-0204] | Critical | Untested |
| 205 | `UI-RECIPES-0205` | /recipes/:id [Admin] — Xử lý khi endpoint GET /api/recipes/502 trả thẳng mã HTTP 403 Forbidden [UI-RECIPES-0205] | Critical | Untested |
| 206 | `UI-RECIPES-0206` | /recipes/:id [Admin] — Kiểm toán đồng bộ phiên đăng nhập khi trạng thái AuthContext thay đổi ngay trên trang /recipes/502 [UI-RECIPES-0206] | Critical | Untested |
| 207 | `UI-RECIPES-0207` | /recipes/:id [Admin] — Công thức không tồn tại (HTTP 404) hoặc tham số route không phải số (/recipes/not-a-number) [UI-RECIPES-0207] | Major | Untested |
| 208 | `UI-RECIPES-0208` | /recipes/:id [Admin] — Phục hồi sau lỗi mạng / HTTP 500 trên /recipes/501 bằng nút Retry (gọi fetchRecipe()) [UI-RECIPES-0208] | Critical | Untested |
| 209 | `UI-RECIPES-0209` | /recipes/:id [Admin] — Hiển thị khung xương RecipeDetailSkeleton chống nhảy bố cục (CLS) khi mạng chậm [UI-RECIPES-0209] | Minor | Untested |
| 210 | `UI-RECIPES-0210` | /recipes/:id [Admin] — Phân tích danh sách nguyên liệu phân tách bằng xuống dòng CRLF/LF và dấu chấm tròn '•' [UI-RECIPES-0210] | Major | Untested |
| 211 | `UI-RECIPES-0211` | /recipes/:id [Admin] — Bảo toàn dấu phẩy nằm trong ngoặc đơn nguyên liệu (regex /,(?![^(]*\))/) trên dòng đơn [UI-RECIPES-0211] | Critical | Untested |
| 212 | `UI-RECIPES-0212` | /recipes/:id [Admin] — Xử lý công thức chỉ viết thành 1 đoạn văn dài duy nhất (single-paragraph fallback sang splitHalfText) [UI-RECIPES-0212] | Major | Untested |
| 213 | `UI-RECIPES-0213` | /recipes/:id [Admin] — Xử lý biên văn bản chỉ có đúng 2 từ khi từ đầu rất ngắn trong bộ cắt preview [UI-RECIPES-0213] | Major | Untested |
| 214 | `UI-RECIPES-0214` | /recipes/:id [Admin] — Chống thực thi Stored XSS trong Tiêu đề, Nguyên liệu và Quy trình nấu [UI-RECIPES-0214] | Critical | Untested |
| 215 | `UI-RECIPES-0215` | /recipes/:id [Admin] — Chống vỡ bố cục 2 cột Ingredients / Procedure khi gặp chuỗi văn bản dài 10.000 ký tự [UI-RECIPES-0215] | Minor | Untested |
| 216 | `UI-RECIPES-0216` | /recipes/:id [Admin] — Sao chép liên kết bài viết (Copy Link -> clipboard + POST /api/recipes/:id/share channel='link') [UI-RECIPES-0216] | Major | Untested |
| 217 | `UI-RECIPES-0217` | /recipes/:id [Admin] — Chia sẻ lên Facebook (window.open sharer URL đã encode + POST /api/recipes/:id/share channel='facebook') [UI-RECIPES-0217] | Major | Untested |
| 218 | `UI-RECIPES-0218` | /recipes/:id [Admin] — Suy giảm êm ái khi API ghi nhận lượt chia sẻ (/share) trả lỗi 500 hoặc timeout [UI-RECIPES-0218] | Minor | Untested |
| 219 | `UI-RECIPES-0219` | /recipes/:id [Admin] — Hiển thị trình phát video Masterclass (contentType='VIDEO') theo tầng quyền truy cập [UI-RECIPES-0219] | Critical | Untested |
| 220 | `UI-RECIPES-0220` | /recipes/:id [Admin] — Chế độ In ấn Dossier 5 sao (@media print) trên bài viết đang mở [UI-RECIPES-0220] | Major | Untested |
| 221 | `UI-RECIPES-0221` | Media & SafeUrl [RecipeVideoPlayer trên RecipeDetailPage]: YouTube watch URL chuẩn [UI-RECIPES-0221] | Critical | Untested |
| 222 | `UI-RECIPES-0222` | Media & SafeUrl [RecipeCard & PreviewRecipeImage trên danh sách /recipes]: YouTube watch URL chuẩn [UI-RECIPES-0222] | Critical | Untested |
| 223 | `UI-RECIPES-0223` | Media & SafeUrl [RecipeVideoField validation trong Modal Tạo/Sửa (MyRecipes & Admin)]: YouTube watch URL chuẩn [UI-RECIPES-0223] | Critical | Untested |
| 224 | `UI-RECIPES-0224` | Media & SafeUrl [RecipeVideoPlayer trên RecipeDetailPage]: YouTube rút gọn youtu.be [UI-RECIPES-0224] | Major | Untested |
| 225 | `UI-RECIPES-0225` | Media & SafeUrl [RecipeCard & PreviewRecipeImage trên danh sách /recipes]: YouTube rút gọn youtu.be [UI-RECIPES-0225] | Major | Untested |
| 226 | `UI-RECIPES-0226` | Media & SafeUrl [RecipeVideoField validation trong Modal Tạo/Sửa (MyRecipes & Admin)]: YouTube rút gọn youtu.be [UI-RECIPES-0226] | Major | Untested |
| 227 | `UI-RECIPES-0227` | Media & SafeUrl [RecipeVideoPlayer trên RecipeDetailPage]: YouTube Shorts URL [UI-RECIPES-0227] | Major | Untested |
| 228 | `UI-RECIPES-0228` | Media & SafeUrl [RecipeCard & PreviewRecipeImage trên danh sách /recipes]: YouTube Shorts URL [UI-RECIPES-0228] | Major | Untested |
| 229 | `UI-RECIPES-0229` | Media & SafeUrl [RecipeVideoField validation trong Modal Tạo/Sửa (MyRecipes & Admin)]: YouTube Shorts URL [UI-RECIPES-0229] | Major | Untested |
| 230 | `UI-RECIPES-0230` | Media & SafeUrl [RecipeVideoPlayer trên RecipeDetailPage]: YouTube Live URL [UI-RECIPES-0230] | Minor | Untested |
| 231 | `UI-RECIPES-0231` | Media & SafeUrl [RecipeCard & PreviewRecipeImage trên danh sách /recipes]: YouTube Live URL [UI-RECIPES-0231] | Minor | Untested |
| 232 | `UI-RECIPES-0232` | Media & SafeUrl [RecipeVideoField validation trong Modal Tạo/Sửa (MyRecipes & Admin)]: YouTube Live URL [UI-RECIPES-0232] | Minor | Untested |
| 233 | `UI-RECIPES-0233` | Media & SafeUrl [RecipeVideoPlayer trên RecipeDetailPage]: YouTube Embed URL sẵn có [UI-RECIPES-0233] | Major | Untested |
| 234 | `UI-RECIPES-0234` | Media & SafeUrl [RecipeCard & PreviewRecipeImage trên danh sách /recipes]: YouTube Embed URL sẵn có [UI-RECIPES-0234] | Major | Untested |
| 235 | `UI-RECIPES-0235` | Media & SafeUrl [RecipeVideoField validation trong Modal Tạo/Sửa (MyRecipes & Admin)]: YouTube Embed URL sẵn có [UI-RECIPES-0235] | Major | Untested |
| 236 | `UI-RECIPES-0236` | Media & SafeUrl [RecipeVideoPlayer trên RecipeDetailPage]: YouTube ID sai độ dài (10 ký tự) [UI-RECIPES-0236] | Major | Untested |
| 237 | `UI-RECIPES-0237` | Media & SafeUrl [RecipeCard & PreviewRecipeImage trên danh sách /recipes]: YouTube ID sai độ dài (10 ký tự) [UI-RECIPES-0237] | Major | Untested |
| 238 | `UI-RECIPES-0238` | Media & SafeUrl [RecipeVideoField validation trong Modal Tạo/Sửa (MyRecipes & Admin)]: YouTube ID sai độ dài (10 ký tự) [UI-RECIPES-0238] | Major | Untested |
| 239 | `UI-RECIPES-0239` | Media & SafeUrl [RecipeVideoPlayer trên RecipeDetailPage]: Vimeo URL chuẩn [UI-RECIPES-0239] | Major | Untested |
| 240 | `UI-RECIPES-0240` | Media & SafeUrl [RecipeCard & PreviewRecipeImage trên danh sách /recipes]: Vimeo URL chuẩn [UI-RECIPES-0240] | Major | Untested |
| 241 | `UI-RECIPES-0241` | Media & SafeUrl [RecipeVideoField validation trong Modal Tạo/Sửa (MyRecipes & Admin)]: Vimeo URL chuẩn [UI-RECIPES-0241] | Major | Untested |
| 242 | `UI-RECIPES-0242` | Media & SafeUrl [RecipeVideoPlayer trên RecipeDetailPage]: Vimeo player URL [UI-RECIPES-0242] | Minor | Untested |
| 243 | `UI-RECIPES-0243` | Media & SafeUrl [RecipeCard & PreviewRecipeImage trên danh sách /recipes]: Vimeo player URL [UI-RECIPES-0243] | Minor | Untested |
| 244 | `UI-RECIPES-0244` | Media & SafeUrl [RecipeVideoField validation trong Modal Tạo/Sửa (MyRecipes & Admin)]: Vimeo player URL [UI-RECIPES-0244] | Minor | Untested |
| 245 | `UI-RECIPES-0245` | Media & SafeUrl [RecipeVideoPlayer trên RecipeDetailPage]: Video trực tiếp .mp4 HTTPS [UI-RECIPES-0245] | Critical | Untested |
| 246 | `UI-RECIPES-0246` | Media & SafeUrl [RecipeCard & PreviewRecipeImage trên danh sách /recipes]: Video trực tiếp .mp4 HTTPS [UI-RECIPES-0246] | Critical | Untested |
| 247 | `UI-RECIPES-0247` | Media & SafeUrl [RecipeVideoField validation trong Modal Tạo/Sửa (MyRecipes & Admin)]: Video trực tiếp .mp4 HTTPS [UI-RECIPES-0247] | Critical | Untested |
| 248 | `UI-RECIPES-0248` | Media & SafeUrl [RecipeVideoPlayer trên RecipeDetailPage]: Video trực tiếp .webm HTTPS [UI-RECIPES-0248] | Major | Untested |
| 249 | `UI-RECIPES-0249` | Media & SafeUrl [RecipeCard & PreviewRecipeImage trên danh sách /recipes]: Video trực tiếp .webm HTTPS [UI-RECIPES-0249] | Major | Untested |
| 250 | `UI-RECIPES-0250` | Media & SafeUrl [RecipeVideoField validation trong Modal Tạo/Sửa (MyRecipes & Admin)]: Video trực tiếp .webm HTTPS [UI-RECIPES-0250] | Major | Untested |
| 251 | `UI-RECIPES-0251` | Media & SafeUrl [RecipeVideoPlayer trên RecipeDetailPage]: Video trực tiếp .ogg HTTPS [UI-RECIPES-0251] | Minor | Untested |
| 252 | `UI-RECIPES-0252` | Media & SafeUrl [RecipeCard & PreviewRecipeImage trên danh sách /recipes]: Video trực tiếp .ogg HTTPS [UI-RECIPES-0252] | Minor | Untested |
| 253 | `UI-RECIPES-0253` | Media & SafeUrl [RecipeVideoField validation trong Modal Tạo/Sửa (MyRecipes & Admin)]: Video trực tiếp .ogg HTTPS [UI-RECIPES-0253] | Minor | Untested |
| 254 | `UI-RECIPES-0254` | Media & SafeUrl [RecipeVideoPlayer trên RecipeDetailPage]: Video trực tiếp .mov HTTPS [UI-RECIPES-0254] | Minor | Untested |
| 255 | `UI-RECIPES-0255` | Media & SafeUrl [RecipeCard & PreviewRecipeImage trên danh sách /recipes]: Video trực tiếp .mov HTTPS [UI-RECIPES-0255] | Minor | Untested |
| 256 | `UI-RECIPES-0256` | Media & SafeUrl [RecipeVideoField validation trong Modal Tạo/Sửa (MyRecipes & Admin)]: Video trực tiếp .mov HTTPS [UI-RECIPES-0256] | Minor | Untested |
| 257 | `UI-RECIPES-0257` | Media & SafeUrl [RecipeVideoPlayer trên RecipeDetailPage]: Chặn giao thức HTTP không mã hóa (http://) [UI-RECIPES-0257] | Critical | Untested |
| 258 | `UI-RECIPES-0258` | Media & SafeUrl [RecipeCard & PreviewRecipeImage trên danh sách /recipes]: Chặn giao thức HTTP không mã hóa (http://) [UI-RECIPES-0258] | Critical | Untested |
| 259 | `UI-RECIPES-0259` | Media & SafeUrl [RecipeVideoField validation trong Modal Tạo/Sửa (MyRecipes & Admin)]: Chặn giao thức HTTP không mã hóa (http://) [UI-RECIPES-0259] | Critical | Untested |
| 260 | `UI-RECIPES-0260` | Media & SafeUrl [RecipeVideoPlayer trên RecipeDetailPage]: Chặn giao thức javascript: XSS [UI-RECIPES-0260] | Critical | Untested |
| 261 | `UI-RECIPES-0261` | Media & SafeUrl [RecipeCard & PreviewRecipeImage trên danh sách /recipes]: Chặn giao thức javascript: XSS [UI-RECIPES-0261] | Critical | Untested |
| 262 | `UI-RECIPES-0262` | Media & SafeUrl [RecipeVideoField validation trong Modal Tạo/Sửa (MyRecipes & Admin)]: Chặn giao thức javascript: XSS [UI-RECIPES-0262] | Critical | Untested |
| 263 | `UI-RECIPES-0263` | Media & SafeUrl [RecipeVideoPlayer trên RecipeDetailPage]: Chặn giao thức data:text/html [UI-RECIPES-0263] | Critical | Untested |
| 264 | `UI-RECIPES-0264` | Media & SafeUrl [RecipeCard & PreviewRecipeImage trên danh sách /recipes]: Chặn giao thức data:text/html [UI-RECIPES-0264] | Critical | Untested |
| 265 | `UI-RECIPES-0265` | Media & SafeUrl [RecipeVideoField validation trong Modal Tạo/Sửa (MyRecipes & Admin)]: Chặn giao thức data:text/html [UI-RECIPES-0265] | Critical | Untested |
| 266 | `UI-RECIPES-0266` | Media & SafeUrl [RecipeVideoPlayer trên RecipeDetailPage]: Chặn URL có thông tin đăng nhập user:pass@host [UI-RECIPES-0266] | Critical | Untested |
| 267 | `UI-RECIPES-0267` | Media & SafeUrl [RecipeCard & PreviewRecipeImage trên danh sách /recipes]: Chặn URL có thông tin đăng nhập user:pass@host [UI-RECIPES-0267] | Critical | Untested |
| 268 | `UI-RECIPES-0268` | Media & SafeUrl [RecipeVideoField validation trong Modal Tạo/Sửa (MyRecipes & Admin)]: Chặn URL có thông tin đăng nhập user:pass@host [UI-RECIPES-0268] | Critical | Untested |
| 269 | `UI-RECIPES-0269` | Media & SafeUrl [RecipeVideoPlayer trên RecipeDetailPage]: Chặn path traversal '/uploads/../secrets/key.txt' [UI-RECIPES-0269] | Critical | Untested |
| 270 | `UI-RECIPES-0270` | Media & SafeUrl [RecipeCard & PreviewRecipeImage trên danh sách /recipes]: Chặn path traversal '/uploads/../secrets/key.txt' [UI-RECIPES-0270] | Critical | Untested |
| 271 | `UI-RECIPES-0271` | Media & SafeUrl [RecipeVideoField validation trong Modal Tạo/Sửa (MyRecipes & Admin)]: Chặn path traversal '/uploads/../secrets/key.txt' [UI-RECIPES-0271] | Critical | Untested |
| 272 | `UI-RECIPES-0272` | Media & SafeUrl [RecipeVideoPlayer trên RecipeDetailPage]: Chặn dấu backslash '/api/upload/\evil.jpg' [UI-RECIPES-0272] | Critical | Untested |
| 273 | `UI-RECIPES-0273` | Media & SafeUrl [RecipeCard & PreviewRecipeImage trên danh sách /recipes]: Chặn dấu backslash '/api/upload/\evil.jpg' [UI-RECIPES-0273] | Critical | Untested |
| 274 | `UI-RECIPES-0274` | Media & SafeUrl [RecipeVideoField validation trong Modal Tạo/Sửa (MyRecipes & Admin)]: Chặn dấu backslash '/api/upload/\evil.jpg' [UI-RECIPES-0274] | Critical | Untested |
| 275 | `UI-RECIPES-0275` | Media & SafeUrl [RecipeVideoPlayer trên RecipeDetailPage]: Chấp nhận ảnh nội bộ '/api/upload/recipes/pasta.webp' [UI-RECIPES-0275] | Major | Untested |
| 276 | `UI-RECIPES-0276` | Media & SafeUrl [RecipeCard & PreviewRecipeImage trên danh sách /recipes]: Chấp nhận ảnh nội bộ '/api/upload/recipes/pasta.webp' [UI-RECIPES-0276] | Major | Untested |
| 277 | `UI-RECIPES-0277` | Media & SafeUrl [RecipeVideoField validation trong Modal Tạo/Sửa (MyRecipes & Admin)]: Chấp nhận ảnh nội bộ '/api/upload/recipes/pasta.webp' [UI-RECIPES-0277] | Major | Untested |
| 278 | `UI-RECIPES-0278` | Media & SafeUrl [RecipeVideoPlayer trên RecipeDetailPage]: Chấp nhận ảnh nội bộ '/uploads/recipes/pasta.jpg' [UI-RECIPES-0278] | Major | Untested |
| 279 | `UI-RECIPES-0279` | Media & SafeUrl [RecipeCard & PreviewRecipeImage trên danh sách /recipes]: Chấp nhận ảnh nội bộ '/uploads/recipes/pasta.jpg' [UI-RECIPES-0279] | Major | Untested |
| 280 | `UI-RECIPES-0280` | Media & SafeUrl [RecipeVideoField validation trong Modal Tạo/Sửa (MyRecipes & Admin)]: Chấp nhận ảnh nội bộ '/uploads/recipes/pasta.jpg' [UI-RECIPES-0280] | Major | Untested |
| 281 | `UI-RECIPES-0281` | Media & SafeUrl [RecipeVideoPlayer trên RecipeDetailPage]: Chuỗi rỗng '' trên trường media/video không bắt buộc [UI-RECIPES-0281] | Major | Untested |
| 282 | `UI-RECIPES-0282` | Media & SafeUrl [RecipeCard & PreviewRecipeImage trên danh sách /recipes]: Chuỗi rỗng '' trên trường media/video không bắt buộc [UI-RECIPES-0282] | Major | Untested |
| 283 | `UI-RECIPES-0283` | Media & SafeUrl [RecipeVideoField validation trong Modal Tạo/Sửa (MyRecipes & Admin)]: Chuỗi rỗng '' trên trường media/video không bắt buộc [UI-RECIPES-0283] | Major | Untested |
| 284 | `UI-RECIPES-0284` | Media & SafeUrl [RecipeVideoPlayer trên RecipeDetailPage]: URL hợp lệ khi bài đang ở chế độ khóa xem trước (isPreview=true) [UI-RECIPES-0284] | Critical | Untested |
| 285 | `UI-RECIPES-0285` | Media & SafeUrl [RecipeCard & PreviewRecipeImage trên danh sách /recipes]: URL hợp lệ khi bài đang ở chế độ khóa xem trước (isPreview=true) [UI-RECIPES-0285] | Critical | Untested |
| 286 | `UI-RECIPES-0286` | Media & SafeUrl [RecipeVideoField validation trong Modal Tạo/Sửa (MyRecipes & Admin)]: URL hợp lệ khi bài đang ở chế độ khóa xem trước (isPreview=true) [UI-RECIPES-0286] | Critical | Untested |
| 287 | `UI-RECIPES-0287` | Media & SafeUrl [RecipeVideoPlayer trên RecipeDetailPage]: Đuôi tệp thực thi không hỗ trợ (.exe) trên HTTPS [UI-RECIPES-0287] | Major | Untested |
| 288 | `UI-RECIPES-0288` | Media & SafeUrl [RecipeCard & PreviewRecipeImage trên danh sách /recipes]: Đuôi tệp thực thi không hỗ trợ (.exe) trên HTTPS [UI-RECIPES-0288] | Major | Untested |
| 289 | `UI-RECIPES-0289` | Media & SafeUrl [RecipeVideoField validation trong Modal Tạo/Sửa (MyRecipes & Admin)]: Đuôi tệp thực thi không hỗ trợ (.exe) trên HTTPS [UI-RECIPES-0289] | Major | Untested |
| 290 | `UI-RECIPES-0290` | Media & SafeUrl [RecipeVideoPlayer trên RecipeDetailPage]: Domain giả mạo youtube.com.evil.com [UI-RECIPES-0290] | Critical | Untested |
| 291 | `UI-RECIPES-0291` | Media & SafeUrl [RecipeCard & PreviewRecipeImage trên danh sách /recipes]: Domain giả mạo youtube.com.evil.com [UI-RECIPES-0291] | Critical | Untested |
| 292 | `UI-RECIPES-0292` | Media & SafeUrl [RecipeVideoField validation trong Modal Tạo/Sửa (MyRecipes & Admin)]: Domain giả mạo youtube.com.evil.com [UI-RECIPES-0292] | Critical | Untested |
| 293 | `UI-RECIPES-0293` | Media & SafeUrl [RecipeVideoPlayer trên RecipeDetailPage]: Giá trị null hoặc undefined từ API DTO [UI-RECIPES-0293] | Minor | Untested |
| 294 | `UI-RECIPES-0294` | Media & SafeUrl [RecipeCard & PreviewRecipeImage trên danh sách /recipes]: Giá trị null hoặc undefined từ API DTO [UI-RECIPES-0294] | Minor | Untested |
| 295 | `UI-RECIPES-0295` | Media & SafeUrl [RecipeVideoField validation trong Modal Tạo/Sửa (MyRecipes & Admin)]: Giá trị null hoặc undefined từ API DTO [UI-RECIPES-0295] | Minor | Untested |
| 296 | `UI-RECIPES-0296` | Media & SafeUrl [RecipeVideoPlayer trên RecipeDetailPage]: Sai kiểu dữ liệu (số 12345 thay vì chuỗi) [UI-RECIPES-0296] | Minor | Untested |
| 297 | `UI-RECIPES-0297` | Media & SafeUrl [RecipeCard & PreviewRecipeImage trên danh sách /recipes]: Sai kiểu dữ liệu (số 12345 thay vì chuỗi) [UI-RECIPES-0297] | Minor | Untested |
| 298 | `UI-RECIPES-0298` | Media & SafeUrl [RecipeVideoField validation trong Modal Tạo/Sửa (MyRecipes & Admin)]: Sai kiểu dữ liệu (số 12345 thay vì chuỗi) [UI-RECIPES-0298] | Minor | Untested |
| 299 | `UI-RECIPES-0299` | Media & SafeUrl [RecipeVideoPlayer trên RecipeDetailPage]: URL hợp lệ có khoảng trắng bao quanh [UI-RECIPES-0299] | Minor | Untested |
| 300 | `UI-RECIPES-0300` | Media & SafeUrl [RecipeCard & PreviewRecipeImage trên danh sách /recipes]: URL hợp lệ có khoảng trắng bao quanh [UI-RECIPES-0300] | Minor | Untested |
| 301 | `UI-RECIPES-0301` | Media & SafeUrl [RecipeVideoField validation trong Modal Tạo/Sửa (MyRecipes & Admin)]: URL hợp lệ có khoảng trắng bao quanh [UI-RECIPES-0301] | Minor | Untested |
| 302 | `UI-RECIPES-0302` | Media & SafeUrl [RecipeVideoPlayer trên RecipeDetailPage]: Thumbnail URL không an toàn (http://insecure.local/t.jpg) [UI-RECIPES-0302] | Major | Untested |
| 303 | `UI-RECIPES-0303` | Media & SafeUrl [RecipeCard & PreviewRecipeImage trên danh sách /recipes]: Thumbnail URL không an toàn (http://insecure.local/t.jpg) [UI-RECIPES-0303] | Major | Untested |
| 304 | `UI-RECIPES-0304` | Media & SafeUrl [RecipeVideoField validation trong Modal Tạo/Sửa (MyRecipes & Admin)]: Thumbnail URL không an toàn (http://insecure.local/t.jpg) [UI-RECIPES-0304] | Major | Untested |
| 305 | `UI-RECIPES-0305` | Media & SafeUrl [RecipeVideoPlayer trên RecipeDetailPage]: Đường dẫn nội bộ chứa ký tự điều khiển CRLF (\r\n) [UI-RECIPES-0305] | Critical | Untested |
| 306 | `UI-RECIPES-0306` | Media & SafeUrl [RecipeCard & PreviewRecipeImage trên danh sách /recipes]: Đường dẫn nội bộ chứa ký tự điều khiển CRLF (\r\n) [UI-RECIPES-0306] | Critical | Untested |
| 307 | `UI-RECIPES-0307` | Media & SafeUrl [RecipeVideoField validation trong Modal Tạo/Sửa (MyRecipes & Admin)]: Đường dẫn nội bộ chứa ký tự điều khiển CRLF (\r\n) [UI-RECIPES-0307] | Critical | Untested |
| 308 | `UI-RECIPES-0308` | Media & SafeUrl [RecipeVideoPlayer trên RecipeDetailPage]: Đường dẫn protocol-relative ngoại lai '//attacker.com/recipes' [UI-RECIPES-0308] | Critical | Untested |
| 309 | `UI-RECIPES-0309` | Media & SafeUrl [RecipeCard & PreviewRecipeImage trên danh sách /recipes]: Đường dẫn protocol-relative ngoại lai '//attacker.com/recipes' [UI-RECIPES-0309] | Critical | Untested |
| 310 | `UI-RECIPES-0310` | Media & SafeUrl [RecipeVideoField validation trong Modal Tạo/Sửa (MyRecipes & Admin)]: Đường dẫn protocol-relative ngoại lai '//attacker.com/recipes' [UI-RECIPES-0310] | Critical | Untested |
| 311 | `UI-RECIPES-0311` | Feedback /recipes/:id [Guest] — Hiển thị khu vực đánh giá & form gửi bình luận dưới chân trang /recipes/501 [UI-RECIPES-0311] | Major | Untested |
| 312 | `UI-RECIPES-0312` | Feedback /recipes/:id [Member active] — Hiển thị khu vực đánh giá & form gửi bình luận dưới chân trang /recipes/501 [UI-RECIPES-0312] | Major | Untested |
| 313 | `UI-RECIPES-0313` | Feedback /recipes/:id [Member expired] — Hiển thị khu vực đánh giá & form gửi bình luận dưới chân trang /recipes/501 [UI-RECIPES-0313] | Major | Untested |
| 314 | `UI-RECIPES-0314` | Feedback /recipes/:id [Chef] — Hiển thị khu vực đánh giá & form gửi bình luận dưới chân trang /recipes/501 [UI-RECIPES-0314] | Major | Untested |
| 315 | `UI-RECIPES-0315` | Feedback /recipes/:id [Admin] — Hiển thị khu vực đánh giá & form gửi bình luận dưới chân trang /recipes/501 [UI-RECIPES-0315] | Major | Untested |
| 316 | `UI-RECIPES-0316` | Feedback /recipes/:id [Guest] — Thực hiện gửi đánh giá 5 sao kèm nhận xét hợp lệ cho món ăn [UI-RECIPES-0316] | Critical | Untested |
| 317 | `UI-RECIPES-0317` | Feedback /recipes/:id [Member active] — Thực hiện gửi đánh giá 5 sao kèm nhận xét hợp lệ cho món ăn [UI-RECIPES-0317] | Critical | Untested |
| 318 | `UI-RECIPES-0318` | Feedback /recipes/:id [Member expired] — Thực hiện gửi đánh giá 5 sao kèm nhận xét hợp lệ cho món ăn [UI-RECIPES-0318] | Critical | Untested |
| 319 | `UI-RECIPES-0319` | Feedback /recipes/:id [Chef] — Thực hiện gửi đánh giá 5 sao kèm nhận xét hợp lệ cho món ăn [UI-RECIPES-0319] | Critical | Untested |
| 320 | `UI-RECIPES-0320` | Feedback /recipes/:id [Admin] — Thực hiện gửi đánh giá 5 sao kèm nhận xét hợp lệ cho món ăn [UI-RECIPES-0320] | Critical | Untested |
| 321 | `UI-RECIPES-0321` | Feedback /recipes/:id [Guest] — Chặn gửi nhận xét rỗng hoặc chỉ toàn khoảng trắng ('   ') [UI-RECIPES-0321] | Major | Untested |
| 322 | `UI-RECIPES-0322` | Feedback /recipes/:id [Member active] — Chặn gửi nhận xét rỗng hoặc chỉ toàn khoảng trắng ('   ') [UI-RECIPES-0322] | Major | Untested |
| 323 | `UI-RECIPES-0323` | Feedback /recipes/:id [Member expired] — Chặn gửi nhận xét rỗng hoặc chỉ toàn khoảng trắng ('   ') [UI-RECIPES-0323] | Major | Untested |
| 324 | `UI-RECIPES-0324` | Feedback /recipes/:id [Chef] — Chặn gửi nhận xét rỗng hoặc chỉ toàn khoảng trắng ('   ') [UI-RECIPES-0324] | Major | Untested |
| 325 | `UI-RECIPES-0325` | Feedback /recipes/:id [Admin] — Chặn gửi nhận xét rỗng hoặc chỉ toàn khoảng trắng ('   ') [UI-RECIPES-0325] | Major | Untested |
| 326 | `UI-RECIPES-0326` | Feedback /recipes/:id [Guest] — Hiển thị bình luận có chứa chuỗi XSS sentinel (<script>alert(1)</script>) [UI-RECIPES-0326] | Critical | Untested |
| 327 | `UI-RECIPES-0327` | Feedback /recipes/:id [Member active] — Hiển thị bình luận có chứa chuỗi XSS sentinel (<script>alert(1)</script>) [UI-RECIPES-0327] | Critical | Untested |
| 328 | `UI-RECIPES-0328` | Feedback /recipes/:id [Member expired] — Hiển thị bình luận có chứa chuỗi XSS sentinel (<script>alert(1)</script>) [UI-RECIPES-0328] | Critical | Untested |
| 329 | `UI-RECIPES-0329` | Feedback /recipes/:id [Chef] — Hiển thị bình luận có chứa chuỗi XSS sentinel (<script>alert(1)</script>) [UI-RECIPES-0329] | Critical | Untested |
| 330 | `UI-RECIPES-0330` | Feedback /recipes/:id [Admin] — Hiển thị bình luận có chứa chuỗi XSS sentinel (<script>alert(1)</script>) [UI-RECIPES-0330] | Critical | Untested |
| 331 | `UI-RECIPES-0331` | Feedback /recipes/:id [Guest] — Hiển thị nhận xét dài 2.000 ký tự gồm tiếng Việt có dấu và emoji ẩm thực [UI-RECIPES-0331] | Minor | Untested |
| 332 | `UI-RECIPES-0332` | Feedback /recipes/:id [Member active] — Hiển thị nhận xét dài 2.000 ký tự gồm tiếng Việt có dấu và emoji ẩm thực [UI-RECIPES-0332] | Minor | Untested |
| 333 | `UI-RECIPES-0333` | Feedback /recipes/:id [Member expired] — Hiển thị nhận xét dài 2.000 ký tự gồm tiếng Việt có dấu và emoji ẩm thực [UI-RECIPES-0333] | Minor | Untested |
| 334 | `UI-RECIPES-0334` | Feedback /recipes/:id [Chef] — Hiển thị nhận xét dài 2.000 ký tự gồm tiếng Việt có dấu và emoji ẩm thực [UI-RECIPES-0334] | Minor | Untested |
| 335 | `UI-RECIPES-0335` | Feedback /recipes/:id [Admin] — Hiển thị nhận xét dài 2.000 ký tự gồm tiếng Việt có dấu và emoji ẩm thực [UI-RECIPES-0335] | Minor | Untested |
| 336 | `UI-RECIPES-0336` | Feedback /recipes/:id [Guest] — Suy giảm êm ái khi GET /api/feedbacks/recipe/:id trả lỗi HTTP 500 [UI-RECIPES-0336] | Critical | Untested |
| 337 | `UI-RECIPES-0337` | Feedback /recipes/:id [Member active] — Suy giảm êm ái khi GET /api/feedbacks/recipe/:id trả lỗi HTTP 500 [UI-RECIPES-0337] | Critical | Untested |
| 338 | `UI-RECIPES-0338` | Feedback /recipes/:id [Member expired] — Suy giảm êm ái khi GET /api/feedbacks/recipe/:id trả lỗi HTTP 500 [UI-RECIPES-0338] | Critical | Untested |
| 339 | `UI-RECIPES-0339` | Feedback /recipes/:id [Chef] — Suy giảm êm ái khi GET /api/feedbacks/recipe/:id trả lỗi HTTP 500 [UI-RECIPES-0339] | Critical | Untested |
| 340 | `UI-RECIPES-0340` | Feedback /recipes/:id [Admin] — Suy giảm êm ái khi GET /api/feedbacks/recipe/:id trả lỗi HTTP 500 [UI-RECIPES-0340] | Critical | Untested |
| 341 | `UI-RECIPES-0341` | Feedback /recipes/:id [Guest] — Xử lý lỗi HTTP 400 / 500 khi gửi POST /api/feedbacks thất bại [UI-RECIPES-0341] | Major | Untested |
| 342 | `UI-RECIPES-0342` | Feedback /recipes/:id [Member active] — Xử lý lỗi HTTP 400 / 500 khi gửi POST /api/feedbacks thất bại [UI-RECIPES-0342] | Major | Untested |
| 343 | `UI-RECIPES-0343` | Feedback /recipes/:id [Member expired] — Xử lý lỗi HTTP 400 / 500 khi gửi POST /api/feedbacks thất bại [UI-RECIPES-0343] | Major | Untested |
| 344 | `UI-RECIPES-0344` | Feedback /recipes/:id [Chef] — Xử lý lỗi HTTP 400 / 500 khi gửi POST /api/feedbacks thất bại [UI-RECIPES-0344] | Major | Untested |
| 345 | `UI-RECIPES-0345` | Feedback /recipes/:id [Admin] — Xử lý lỗi HTTP 400 / 500 khi gửi POST /api/feedbacks thất bại [UI-RECIPES-0345] | Major | Untested |
| 346 | `UI-RECIPES-0346` | Feedback /recipes/:id [Guest] — Chống bấm đúp nút gửi đánh giá khi mạng trễ 1.200ms [UI-RECIPES-0346] | Major | Untested |
| 347 | `UI-RECIPES-0347` | Feedback /recipes/:id [Member active] — Chống bấm đúp nút gửi đánh giá khi mạng trễ 1.200ms [UI-RECIPES-0347] | Major | Untested |
| 348 | `UI-RECIPES-0348` | Feedback /recipes/:id [Member expired] — Chống bấm đúp nút gửi đánh giá khi mạng trễ 1.200ms [UI-RECIPES-0348] | Major | Untested |
| 349 | `UI-RECIPES-0349` | Feedback /recipes/:id [Chef] — Chống bấm đúp nút gửi đánh giá khi mạng trễ 1.200ms [UI-RECIPES-0349] | Major | Untested |
| 350 | `UI-RECIPES-0350` | Feedback /recipes/:id [Admin] — Chống bấm đúp nút gửi đánh giá khi mạng trễ 1.200ms [UI-RECIPES-0350] | Major | Untested |
| 351 | `UI-RECIPES-0351` | Feedback /recipes/:id [Guest] — Trạng thái rỗng khi công thức chưa có bất kỳ đánh giá nào (feedbacks=[]) [UI-RECIPES-0351] | Minor | Untested |
| 352 | `UI-RECIPES-0352` | Feedback /recipes/:id [Member active] — Trạng thái rỗng khi công thức chưa có bất kỳ đánh giá nào (feedbacks=[]) [UI-RECIPES-0352] | Minor | Untested |
| 353 | `UI-RECIPES-0353` | Feedback /recipes/:id [Member expired] — Trạng thái rỗng khi công thức chưa có bất kỳ đánh giá nào (feedbacks=[]) [UI-RECIPES-0353] | Minor | Untested |
| 354 | `UI-RECIPES-0354` | Feedback /recipes/:id [Chef] — Trạng thái rỗng khi công thức chưa có bất kỳ đánh giá nào (feedbacks=[]) [UI-RECIPES-0354] | Minor | Untested |
| 355 | `UI-RECIPES-0355` | Feedback /recipes/:id [Admin] — Trạng thái rỗng khi công thức chưa có bất kỳ đánh giá nào (feedbacks=[]) [UI-RECIPES-0355] | Minor | Untested |
| 356 | `UI-RECIPES-0356` | Feedback /recipes/:id [Guest] — Tính toán và hiển thị điểm sao trung bình cùng tổng số lượt đánh giá [UI-RECIPES-0356] | Major | Untested |
| 357 | `UI-RECIPES-0357` | Feedback /recipes/:id [Member active] — Tính toán và hiển thị điểm sao trung bình cùng tổng số lượt đánh giá [UI-RECIPES-0357] | Major | Untested |
| 358 | `UI-RECIPES-0358` | Feedback /recipes/:id [Member expired] — Tính toán và hiển thị điểm sao trung bình cùng tổng số lượt đánh giá [UI-RECIPES-0358] | Major | Untested |
| 359 | `UI-RECIPES-0359` | Feedback /recipes/:id [Chef] — Tính toán và hiển thị điểm sao trung bình cùng tổng số lượt đánh giá [UI-RECIPES-0359] | Major | Untested |
| 360 | `UI-RECIPES-0360` | Feedback /recipes/:id [Admin] — Tính toán và hiển thị điểm sao trung bình cùng tổng số lượt đánh giá [UI-RECIPES-0360] | Major | Untested |
| 361 | `UI-RECIPES-0361` | Feedback /recipes/:id [Guest] — Làm mới danh sách đánh giá khi chuyển route trực tiếp từ /recipes/501 sang /recipes/503 [UI-RECIPES-0361] | Critical | Untested |
| 362 | `UI-RECIPES-0362` | Feedback /recipes/:id [Member active] — Làm mới danh sách đánh giá khi chuyển route trực tiếp từ /recipes/501 sang /recipes/503 [UI-RECIPES-0362] | Critical | Untested |
| 363 | `UI-RECIPES-0363` | Feedback /recipes/:id [Member expired] — Làm mới danh sách đánh giá khi chuyển route trực tiếp từ /recipes/501 sang /recipes/503 [UI-RECIPES-0363] | Critical | Untested |
| 364 | `UI-RECIPES-0364` | Feedback /recipes/:id [Chef] — Làm mới danh sách đánh giá khi chuyển route trực tiếp từ /recipes/501 sang /recipes/503 [UI-RECIPES-0364] | Critical | Untested |
| 365 | `UI-RECIPES-0365` | Feedback /recipes/:id [Admin] — Làm mới danh sách đánh giá khi chuyển route trực tiếp từ /recipes/501 sang /recipes/503 [UI-RECIPES-0365] | Critical | Untested |
| 366 | `UI-RECIPES-0366` | Feedback /recipes/:id [Guest] — Tương tác khu vực đánh giá trên bài công thức Trả phí (/recipes/502) [UI-RECIPES-0366] | Major | Untested |
| 367 | `UI-RECIPES-0367` | Feedback /recipes/:id [Member active] — Tương tác khu vực đánh giá trên bài công thức Trả phí (/recipes/502) [UI-RECIPES-0367] | Major | Untested |
| 368 | `UI-RECIPES-0368` | Feedback /recipes/:id [Member expired] — Tương tác khu vực đánh giá trên bài công thức Trả phí (/recipes/502) [UI-RECIPES-0368] | Major | Untested |
| 369 | `UI-RECIPES-0369` | Feedback /recipes/:id [Chef] — Tương tác khu vực đánh giá trên bài công thức Trả phí (/recipes/502) [UI-RECIPES-0369] | Major | Untested |
| 370 | `UI-RECIPES-0370` | Feedback /recipes/:id [Admin] — Tương tác khu vực đánh giá trên bài công thức Trả phí (/recipes/502) [UI-RECIPES-0370] | Major | Untested |
| 371 | `UI-RECIPES-0371` | Feedback /recipes/:id [Guest] — Bảo mật quyền riêng tư (PII): Không phơi bày địa chỉ email người bình luận trên DOM [UI-RECIPES-0371] | Critical | Untested |
| 372 | `UI-RECIPES-0372` | Feedback /recipes/:id [Member active] — Bảo mật quyền riêng tư (PII): Không phơi bày địa chỉ email người bình luận trên DOM [UI-RECIPES-0372] | Critical | Untested |
| 373 | `UI-RECIPES-0373` | Feedback /recipes/:id [Member expired] — Bảo mật quyền riêng tư (PII): Không phơi bày địa chỉ email người bình luận trên DOM [UI-RECIPES-0373] | Critical | Untested |
| 374 | `UI-RECIPES-0374` | Feedback /recipes/:id [Chef] — Bảo mật quyền riêng tư (PII): Không phơi bày địa chỉ email người bình luận trên DOM [UI-RECIPES-0374] | Critical | Untested |
| 375 | `UI-RECIPES-0375` | Feedback /recipes/:id [Admin] — Bảo mật quyền riêng tư (PII): Không phơi bày địa chỉ email người bình luận trên DOM [UI-RECIPES-0375] | Critical | Untested |
| 376 | `UI-RECIPES-0376` | Feedback /recipes/:id [Guest] — Chọn mức sao đánh giá (1 -> 5 sao) bằng cả chuột và bàn phím (Tab + Enter/Space) [UI-RECIPES-0376] | Major | Untested |
| 377 | `UI-RECIPES-0377` | Feedback /recipes/:id [Member active] — Chọn mức sao đánh giá (1 -> 5 sao) bằng cả chuột và bàn phím (Tab + Enter/Space) [UI-RECIPES-0377] | Major | Untested |
| 378 | `UI-RECIPES-0378` | Feedback /recipes/:id [Member expired] — Chọn mức sao đánh giá (1 -> 5 sao) bằng cả chuột và bàn phím (Tab + Enter/Space) [UI-RECIPES-0378] | Major | Untested |
| 379 | `UI-RECIPES-0379` | Feedback /recipes/:id [Chef] — Chọn mức sao đánh giá (1 -> 5 sao) bằng cả chuột và bàn phím (Tab + Enter/Space) [UI-RECIPES-0379] | Major | Untested |
| 380 | `UI-RECIPES-0380` | Feedback /recipes/:id [Admin] — Chọn mức sao đánh giá (1 -> 5 sao) bằng cả chuột và bàn phím (Tab + Enter/Space) [UI-RECIPES-0380] | Major | Untested |
| 381 | `UI-RECIPES-0381` | Feedback /recipes/:id [Guest] — Bố cục hiển thị danh sách bình luận và form trên màn hình Mobile hẹp 360x800 [UI-RECIPES-0381] | Minor | Untested |
| 382 | `UI-RECIPES-0382` | Feedback /recipes/:id [Member active] — Bố cục hiển thị danh sách bình luận và form trên màn hình Mobile hẹp 360x800 [UI-RECIPES-0382] | Minor | Untested |
| 383 | `UI-RECIPES-0383` | Feedback /recipes/:id [Member expired] — Bố cục hiển thị danh sách bình luận và form trên màn hình Mobile hẹp 360x800 [UI-RECIPES-0383] | Minor | Untested |
| 384 | `UI-RECIPES-0384` | Feedback /recipes/:id [Chef] — Bố cục hiển thị danh sách bình luận và form trên màn hình Mobile hẹp 360x800 [UI-RECIPES-0384] | Minor | Untested |
| 385 | `UI-RECIPES-0385` | Feedback /recipes/:id [Admin] — Bố cục hiển thị danh sách bình luận và form trên màn hình Mobile hẹp 360x800 [UI-RECIPES-0385] | Minor | Untested |
| 386 | `UI-RECIPES-0386` | Feedback /recipes/:id [Guest] — Hủy cập nhật state (isMounted=false) khi người dùng rời trang trước khi GET feedbacks trả về [UI-RECIPES-0386] | Minor | Untested |
| 387 | `UI-RECIPES-0387` | Feedback /recipes/:id [Member active] — Hủy cập nhật state (isMounted=false) khi người dùng rời trang trước khi GET feedbacks trả về [UI-RECIPES-0387] | Minor | Untested |
| 388 | `UI-RECIPES-0388` | Feedback /recipes/:id [Member expired] — Hủy cập nhật state (isMounted=false) khi người dùng rời trang trước khi GET feedbacks trả về [UI-RECIPES-0388] | Minor | Untested |
| 389 | `UI-RECIPES-0389` | Feedback /recipes/:id [Chef] — Hủy cập nhật state (isMounted=false) khi người dùng rời trang trước khi GET feedbacks trả về [UI-RECIPES-0389] | Minor | Untested |
| 390 | `UI-RECIPES-0390` | Feedback /recipes/:id [Admin] — Hủy cập nhật state (isMounted=false) khi người dùng rời trang trước khi GET feedbacks trả về [UI-RECIPES-0390] | Minor | Untested |
| 391 | `UI-RECIPES-0391` | Feedback /recipes/:id [Guest] — Xử lý bình luận không đính kèm số sao (rating=null, chỉ có nhận xét văn bản) [UI-RECIPES-0391] | Minor | Untested |
| 392 | `UI-RECIPES-0392` | Feedback /recipes/:id [Member active] — Xử lý bình luận không đính kèm số sao (rating=null, chỉ có nhận xét văn bản) [UI-RECIPES-0392] | Minor | Untested |
| 393 | `UI-RECIPES-0393` | Feedback /recipes/:id [Member expired] — Xử lý bình luận không đính kèm số sao (rating=null, chỉ có nhận xét văn bản) [UI-RECIPES-0393] | Minor | Untested |
| 394 | `UI-RECIPES-0394` | Feedback /recipes/:id [Chef] — Xử lý bình luận không đính kèm số sao (rating=null, chỉ có nhận xét văn bản) [UI-RECIPES-0394] | Minor | Untested |
| 395 | `UI-RECIPES-0395` | Feedback /recipes/:id [Admin] — Xử lý bình luận không đính kèm số sao (rating=null, chỉ có nhận xét văn bản) [UI-RECIPES-0395] | Minor | Untested |
| 396 | `UI-RECIPES-0396` | Feedback /recipes/:id [Guest] — Xóa trắng ô nhập nhận xét và thông báo lỗi cũ ngay sau khi gửi đánh giá thành công [UI-RECIPES-0396] | Major | Untested |
| 397 | `UI-RECIPES-0397` | Feedback /recipes/:id [Member active] — Xóa trắng ô nhập nhận xét và thông báo lỗi cũ ngay sau khi gửi đánh giá thành công [UI-RECIPES-0397] | Major | Untested |
| 398 | `UI-RECIPES-0398` | Feedback /recipes/:id [Member expired] — Xóa trắng ô nhập nhận xét và thông báo lỗi cũ ngay sau khi gửi đánh giá thành công [UI-RECIPES-0398] | Major | Untested |
| 399 | `UI-RECIPES-0399` | Feedback /recipes/:id [Chef] — Xóa trắng ô nhập nhận xét và thông báo lỗi cũ ngay sau khi gửi đánh giá thành công [UI-RECIPES-0399] | Major | Untested |
| 400 | `UI-RECIPES-0400` | Feedback /recipes/:id [Admin] — Xóa trắng ô nhập nhận xét và thông báo lỗi cũ ngay sau khi gửi đánh giá thành công [UI-RECIPES-0400] | Major | Untested |

## Chi tiết test case (đủ 14 phần tử)

### 1. UI-RECIPES-0001 — /recipes [Guest] — tải mặc định trang 1 (All tier, All format) [UI-RECIPES-0001]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 1 |
| 2 | **ID/Mã kiểm thử** | UI-RECIPES-0001 |
| 3 | **Tên kiểm thử** | /recipes [Guest] — tải mặc định trang 1 (All tier, All format) [UI-RECIPES-0001] |
| 4 | **Mô tả kiểm thử** | Kiểm thử danh mục công thức trên RecipesPage.jsx với vai trò Guest: tải mặc định trang 1 (All tier, All format). |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Thiết lập phiên Guest (không có Bearer token; gửi includePreviews=true; bài Members gắn badge khóa xem trước).<br>2. Mở /recipes và thực hiện: tải mặc định trang 1 (All tier, All format).<br>3. Kiểm tra query params/headers, DOM thẻ công thức và trạng thái loading/empty/error. |
| 7 | **Dữ liệu để kiểm thử** | actor=Guest; isAuthenticated=False; page=1, pageSize=12 |
| 8 | **Kết quả mong đợi** | Gọi GET /api/recipes và GET /api/recipes/share-counts; hiển thị tối đa 12 thẻ công thức. Query đính kèm includePreviews=true (không có header Authorization). |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RecipesPage.jsx, RecipeDetailPage.jsx, contentPreview.js, recipeVideo.js, safeUrl.js. |

### 2. UI-RECIPES-0002 — /recipes [Guest] — tìm kiếm từ khóa 'risotto' với debounce 300ms [UI-RECIPES-0002]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 2 |
| 2 | **ID/Mã kiểm thử** | UI-RECIPES-0002 |
| 3 | **Tên kiểm thử** | /recipes [Guest] — tìm kiếm từ khóa 'risotto' với debounce 300ms [UI-RECIPES-0002] |
| 4 | **Mô tả kiểm thử** | Kiểm thử danh mục công thức trên RecipesPage.jsx với vai trò Guest: tìm kiếm từ khóa 'risotto' với debounce 300ms. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Thiết lập phiên Guest (không có Bearer token; gửi includePreviews=true; bài Members gắn badge khóa xem trước).<br>2. Mở /recipes và thực hiện: tìm kiếm từ khóa 'risotto' với debounce 300ms.<br>3. Kiểm tra query params/headers, DOM thẻ công thức và trạng thái loading/empty/error. |
| 7 | **Dữ liệu để kiểm thử** | actor=Guest; isAuthenticated=False; search='risotto'; gõ từng ký tự nhanh |
| 8 | **Kết quả mong đợi** | useDebouncedValue chờ 300ms mới gọi GET /api/recipes?search=risotto; không bắn request cho từng ký tự. Query đính kèm includePreviews=true (không có header Authorization). |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RecipesPage.jsx, RecipeDetailPage.jsx, contentPreview.js, recipeVideo.js, safeUrl.js. |

### 3. UI-RECIPES-0003 — /recipes [Guest] — hủy request chậm bằng AbortController khi gõ từ khóa mới [UI-RECIPES-0003]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 3 |
| 2 | **ID/Mã kiểm thử** | UI-RECIPES-0003 |
| 3 | **Tên kiểm thử** | /recipes [Guest] — hủy request chậm bằng AbortController khi gõ từ khóa mới [UI-RECIPES-0003] |
| 4 | **Mô tả kiểm thử** | Kiểm thử danh mục công thức trên RecipesPage.jsx với vai trò Guest: hủy request chậm bằng AbortController khi gõ từ khóa mới. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Thiết lập phiên Guest (không có Bearer token; gửi includePreviews=true; bài Members gắn badge khóa xem trước).<br>2. Mở /recipes và thực hiện: hủy request chậm bằng AbortController khi gõ từ khóa mới.<br>3. Kiểm tra query params/headers, DOM thẻ công thức và trạng thái loading/empty/error. |
| 7 | **Dữ liệu để kiểm thử** | actor=Guest; isAuthenticated=False; Query 1 'pasta' trễ 1000ms -> Query 2 'risotto' nhanh 100ms |
| 8 | **Kết quả mong đợi** | Request 'pasta' bị abort; kết quả cũ KHÔNG ghi đè danh sách 'risotto' mới nhất. Query đính kèm includePreviews=true (không có header Authorization). |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RecipesPage.jsx, RecipeDetailPage.jsx, contentPreview.js, recipeVideo.js, safeUrl.js. |

### 4. UI-RECIPES-0004 — /recipes [Guest] — lọc Access Tier = Free (isFreeOnly=true) [UI-RECIPES-0004]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 4 |
| 2 | **ID/Mã kiểm thử** | UI-RECIPES-0004 |
| 3 | **Tên kiểm thử** | /recipes [Guest] — lọc Access Tier = Free (isFreeOnly=true) [UI-RECIPES-0004] |
| 4 | **Mô tả kiểm thử** | Kiểm thử danh mục công thức trên RecipesPage.jsx với vai trò Guest: lọc Access Tier = Free (isFreeOnly=true). |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Thiết lập phiên Guest (không có Bearer token; gửi includePreviews=true; bài Members gắn badge khóa xem trước).<br>2. Mở /recipes và thực hiện: lọc Access Tier = Free (isFreeOnly=true).<br>3. Kiểm tra query params/headers, DOM thẻ công thức và trạng thái loading/empty/error. |
| 7 | **Dữ liệu để kiểm thử** | actor=Guest; isAuthenticated=False; tierFilter='free' |
| 8 | **Kết quả mong đợi** | Gửi isFreeOnly=true; chỉ hiển thị công thức miễn phí mở hoàn toàn. Query đính kèm includePreviews=true (không có header Authorization). |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RecipesPage.jsx, RecipeDetailPage.jsx, contentPreview.js, recipeVideo.js, safeUrl.js. |

### 5. UI-RECIPES-0005 — /recipes [Guest] — lọc Access Tier = Members (isFreeOnly=false) [UI-RECIPES-0005]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 5 |
| 2 | **ID/Mã kiểm thử** | UI-RECIPES-0005 |
| 3 | **Tên kiểm thử** | /recipes [Guest] — lọc Access Tier = Members (isFreeOnly=false) [UI-RECIPES-0005] |
| 4 | **Mô tả kiểm thử** | Kiểm thử danh mục công thức trên RecipesPage.jsx với vai trò Guest: lọc Access Tier = Members (isFreeOnly=false). |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Thiết lập phiên Guest (không có Bearer token; gửi includePreviews=true; bài Members gắn badge khóa xem trước).<br>2. Mở /recipes và thực hiện: lọc Access Tier = Members (isFreeOnly=false).<br>3. Kiểm tra query params/headers, DOM thẻ công thức và trạng thái loading/empty/error. |
| 7 | **Dữ liệu để kiểm thử** | actor=Guest; isAuthenticated=False; tierFilter='members' |
| 8 | **Kết quả mong đợi** | Gửi isFreeOnly=false; chỉ lọc nhóm công thức Members-only với nhãn quyền tương ứng vai trò hiện tại. Query đính kèm includePreviews=true (không có header Authorization). |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RecipesPage.jsx, RecipeDetailPage.jsx, contentPreview.js, recipeVideo.js, safeUrl.js. |

### 6. UI-RECIPES-0006 — /recipes [Guest] — lọc Format = ARTICLE [UI-RECIPES-0006]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 6 |
| 2 | **ID/Mã kiểm thử** | UI-RECIPES-0006 |
| 3 | **Tên kiểm thử** | /recipes [Guest] — lọc Format = ARTICLE [UI-RECIPES-0006] |
| 4 | **Mô tả kiểm thử** | Kiểm thử danh mục công thức trên RecipesPage.jsx với vai trò Guest: lọc Format = ARTICLE. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Thiết lập phiên Guest (không có Bearer token; gửi includePreviews=true; bài Members gắn badge khóa xem trước).<br>2. Mở /recipes và thực hiện: lọc Format = ARTICLE.<br>3. Kiểm tra query params/headers, DOM thẻ công thức và trạng thái loading/empty/error. |
| 7 | **Dữ liệu để kiểm thử** | actor=Guest; isAuthenticated=False; contentType='ARTICLE' |
| 8 | **Kết quả mong đợi** | Gửi contentType=ARTICLE và lọc client an toàn theo contentType. Query đính kèm includePreviews=true (không có header Authorization). |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RecipesPage.jsx, RecipeDetailPage.jsx, contentPreview.js, recipeVideo.js, safeUrl.js. |

### 7. UI-RECIPES-0007 — /recipes [Guest] — lọc Format = VIDEO [UI-RECIPES-0007]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 7 |
| 2 | **ID/Mã kiểm thử** | UI-RECIPES-0007 |
| 3 | **Tên kiểm thử** | /recipes [Guest] — lọc Format = VIDEO [UI-RECIPES-0007] |
| 4 | **Mô tả kiểm thử** | Kiểm thử danh mục công thức trên RecipesPage.jsx với vai trò Guest: lọc Format = VIDEO. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Thiết lập phiên Guest (không có Bearer token; gửi includePreviews=true; bài Members gắn badge khóa xem trước).<br>2. Mở /recipes và thực hiện: lọc Format = VIDEO.<br>3. Kiểm tra query params/headers, DOM thẻ công thức và trạng thái loading/empty/error. |
| 7 | **Dữ liệu để kiểm thử** | actor=Guest; isAuthenticated=False; contentType='VIDEO' |
| 8 | **Kết quả mong đợi** | Gửi contentType=VIDEO; thẻ công thức hiển thị biểu tượng/nhãn Video. Query đính kèm includePreviews=true (không có header Authorization). |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RecipesPage.jsx, RecipeDetailPage.jsx, contentPreview.js, recipeVideo.js, safeUrl.js. |

### 8. UI-RECIPES-0008 — /recipes [Guest] — lọc Format = TALKSHOW [UI-RECIPES-0008]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 8 |
| 2 | **ID/Mã kiểm thử** | UI-RECIPES-0008 |
| 3 | **Tên kiểm thử** | /recipes [Guest] — lọc Format = TALKSHOW [UI-RECIPES-0008] |
| 4 | **Mô tả kiểm thử** | Kiểm thử danh mục công thức trên RecipesPage.jsx với vai trò Guest: lọc Format = TALKSHOW. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Thiết lập phiên Guest (không có Bearer token; gửi includePreviews=true; bài Members gắn badge khóa xem trước).<br>2. Mở /recipes và thực hiện: lọc Format = TALKSHOW.<br>3. Kiểm tra query params/headers, DOM thẻ công thức và trạng thái loading/empty/error. |
| 7 | **Dữ liệu để kiểm thử** | actor=Guest; isAuthenticated=False; contentType='TALKSHOW' |
| 8 | **Kết quả mong đợi** | Gửi contentType=TALKSHOW; chỉ hiển thị bài Talkshow. Query đính kèm includePreviews=true (không có header Authorization). |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RecipesPage.jsx, RecipeDetailPage.jsx, contentPreview.js, recipeVideo.js, safeUrl.js. |

### 9. UI-RECIPES-0009 — /recipes [Guest] — lọc Format = LIVESHOW [UI-RECIPES-0009]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 9 |
| 2 | **ID/Mã kiểm thử** | UI-RECIPES-0009 |
| 3 | **Tên kiểm thử** | /recipes [Guest] — lọc Format = LIVESHOW [UI-RECIPES-0009] |
| 4 | **Mô tả kiểm thử** | Kiểm thử danh mục công thức trên RecipesPage.jsx với vai trò Guest: lọc Format = LIVESHOW. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Thiết lập phiên Guest (không có Bearer token; gửi includePreviews=true; bài Members gắn badge khóa xem trước).<br>2. Mở /recipes và thực hiện: lọc Format = LIVESHOW.<br>3. Kiểm tra query params/headers, DOM thẻ công thức và trạng thái loading/empty/error. |
| 7 | **Dữ liệu để kiểm thử** | actor=Guest; isAuthenticated=False; contentType='LIVESHOW' |
| 8 | **Kết quả mong đợi** | Gửi contentType=LIVESHOW; chỉ hiển thị bài Live Show. Query đính kèm includePreviews=true (không có header Authorization). |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RecipesPage.jsx, RecipeDetailPage.jsx, contentPreview.js, recipeVideo.js, safeUrl.js. |

### 10. UI-RECIPES-0010 — /recipes [Guest] — chọn danh mục trực quan 01 Juices & Nectars [UI-RECIPES-0010]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 10 |
| 2 | **ID/Mã kiểm thử** | UI-RECIPES-0010 |
| 3 | **Tên kiểm thử** | /recipes [Guest] — chọn danh mục trực quan 01 Juices & Nectars [UI-RECIPES-0010] |
| 4 | **Mô tả kiểm thử** | Kiểm thử danh mục công thức trên RecipesPage.jsx với vai trò Guest: chọn danh mục trực quan 01 Juices & Nectars. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Thiết lập phiên Guest (không có Bearer token; gửi includePreviews=true; bài Members gắn badge khóa xem trước).<br>2. Mở /recipes và thực hiện: chọn danh mục trực quan 01 Juices & Nectars.<br>3. Kiểm tra query params/headers, DOM thẻ công thức và trạng thái loading/empty/error. |
| 7 | **Dữ liệu để kiểm thử** | actor=Guest; isAuthenticated=False; matchName='juice' |
| 8 | **Kết quả mong đợi** | Gửi categoryId tương ứng; click lại lần 2 để bỏ chọn (toggle null). Query đính kèm includePreviews=true (không có header Authorization). |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RecipesPage.jsx, RecipeDetailPage.jsx, contentPreview.js, recipeVideo.js, safeUrl.js. |

### 11. UI-RECIPES-0011 — /recipes [Guest] — chọn danh mục trực quan 02 Vegetarian Gastronomy (exclude 'non') [UI-RECIPES-0011]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 11 |
| 2 | **ID/Mã kiểm thử** | UI-RECIPES-0011 |
| 3 | **Tên kiểm thử** | /recipes [Guest] — chọn danh mục trực quan 02 Vegetarian Gastronomy (exclude 'non') [UI-RECIPES-0011] |
| 4 | **Mô tả kiểm thử** | Kiểm thử danh mục công thức trên RecipesPage.jsx với vai trò Guest: chọn danh mục trực quan 02 Vegetarian Gastronomy (exclude 'non'). |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Thiết lập phiên Guest (không có Bearer token; gửi includePreviews=true; bài Members gắn badge khóa xem trước).<br>2. Mở /recipes và thực hiện: chọn danh mục trực quan 02 Vegetarian Gastronomy (exclude 'non').<br>3. Kiểm tra query params/headers, DOM thẻ công thức và trạng thái loading/empty/error. |
| 7 | **Dữ liệu để kiểm thử** | actor=Guest; isAuthenticated=False; matchName='vegetarian', excludeName='non' |
| 8 | **Kết quả mong đợi** | Khớp đúng danh mục Vegetarian, KHÔNG khớp nhầm Non-Vegetarian. Query đính kèm includePreviews=true (không có header Authorization). |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RecipesPage.jsx, RecipeDetailPage.jsx, contentPreview.js, recipeVideo.js, safeUrl.js. |

### 12. UI-RECIPES-0012 — /recipes [Guest] — chọn danh mục trực quan 03 Prime Cuts & Meats [UI-RECIPES-0012]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 12 |
| 2 | **ID/Mã kiểm thử** | UI-RECIPES-0012 |
| 3 | **Tên kiểm thử** | /recipes [Guest] — chọn danh mục trực quan 03 Prime Cuts & Meats [UI-RECIPES-0012] |
| 4 | **Mô tả kiểm thử** | Kiểm thử danh mục công thức trên RecipesPage.jsx với vai trò Guest: chọn danh mục trực quan 03 Prime Cuts & Meats. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Thiết lập phiên Guest (không có Bearer token; gửi includePreviews=true; bài Members gắn badge khóa xem trước).<br>2. Mở /recipes và thực hiện: chọn danh mục trực quan 03 Prime Cuts & Meats.<br>3. Kiểm tra query params/headers, DOM thẻ công thức và trạng thái loading/empty/error. |
| 7 | **Dữ liệu để kiểm thử** | actor=Guest; isAuthenticated=False; matchName='non-vegetarian' |
| 8 | **Kết quả mong đợi** | Khớp đúng danh mục Non-Vegetarian và lọc danh sách. Query đính kèm includePreviews=true (không có header Authorization). |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RecipesPage.jsx, RecipeDetailPage.jsx, contentPreview.js, recipeVideo.js, safeUrl.js. |

### 13. UI-RECIPES-0013 — /recipes [Guest] — chọn danh mục trực quan 04 Artisanal Italian [UI-RECIPES-0013]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 13 |
| 2 | **ID/Mã kiểm thử** | UI-RECIPES-0013 |
| 3 | **Tên kiểm thử** | /recipes [Guest] — chọn danh mục trực quan 04 Artisanal Italian [UI-RECIPES-0013] |
| 4 | **Mô tả kiểm thử** | Kiểm thử danh mục công thức trên RecipesPage.jsx với vai trò Guest: chọn danh mục trực quan 04 Artisanal Italian. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Thiết lập phiên Guest (không có Bearer token; gửi includePreviews=true; bài Members gắn badge khóa xem trước).<br>2. Mở /recipes và thực hiện: chọn danh mục trực quan 04 Artisanal Italian.<br>3. Kiểm tra query params/headers, DOM thẻ công thức và trạng thái loading/empty/error. |
| 7 | **Dữ liệu để kiểm thử** | actor=Guest; isAuthenticated=False; matchName='italian' |
| 8 | **Kết quả mong đợi** | Khớp đúng danh mục Italian và lọc danh sách. Query đính kèm includePreviews=true (không có header Authorization). |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RecipesPage.jsx, RecipeDetailPage.jsx, contentPreview.js, recipeVideo.js, safeUrl.js. |

### 14. UI-RECIPES-0014 — /recipes [Guest] — kết hợp Category + Tier + Format + Search đồng thời [UI-RECIPES-0014]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 14 |
| 2 | **ID/Mã kiểm thử** | UI-RECIPES-0014 |
| 3 | **Tên kiểm thử** | /recipes [Guest] — kết hợp Category + Tier + Format + Search đồng thời [UI-RECIPES-0014] |
| 4 | **Mô tả kiểm thử** | Kiểm thử danh mục công thức trên RecipesPage.jsx với vai trò Guest: kết hợp Category + Tier + Format + Search đồng thời. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Thiết lập phiên Guest (không có Bearer token; gửi includePreviews=true; bài Members gắn badge khóa xem trước).<br>2. Mở /recipes và thực hiện: kết hợp Category + Tier + Format + Search đồng thời.<br>3. Kiểm tra query params/headers, DOM thẻ công thức và trạng thái loading/empty/error. |
| 7 | **Dữ liệu để kiểm thử** | actor=Guest; isAuthenticated=False; categoryId=4, isFreeOnly=false, contentType='VIDEO', search='truffle' |
| 8 | **Kết quả mong đợi** | Tất cả query param được gửi đồng thời; danh sách khớp đúng giao điểm điều kiện. Query đính kèm includePreviews=true (không có header Authorization). |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RecipesPage.jsx, RecipeDetailPage.jsx, contentPreview.js, recipeVideo.js, safeUrl.js. |

### 15. UI-RECIPES-0015 — /recipes [Guest] — kết quả rỗng [] từ API: hiển thị EmptyState và nút xóa bộ lọc [UI-RECIPES-0015]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 15 |
| 2 | **ID/Mã kiểm thử** | UI-RECIPES-0015 |
| 3 | **Tên kiểm thử** | /recipes [Guest] — kết quả rỗng [] từ API: hiển thị EmptyState và nút xóa bộ lọc [UI-RECIPES-0015] |
| 4 | **Mô tả kiểm thử** | Kiểm thử danh mục công thức trên RecipesPage.jsx với vai trò Guest: kết quả rỗng [] từ API: hiển thị EmptyState và nút xóa bộ lọc. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Thiết lập phiên Guest (không có Bearer token; gửi includePreviews=true; bài Members gắn badge khóa xem trước).<br>2. Mở /recipes và thực hiện: kết quả rỗng [] từ API: hiển thị EmptyState và nút xóa bộ lọc.<br>3. Kiểm tra query params/headers, DOM thẻ công thức và trạng thái loading/empty/error. |
| 7 | **Dữ liệu để kiểm thử** | actor=Guest; isAuthenticated=False; API 200 items=[] |
| 8 | **Kết quả mong đợi** | Hiển thị EmptyState thân thiện, không trang trắng lỗi layout; bấm Reset trả về danh sách mặc định. Query đính kèm includePreviews=true (không có header Authorization). |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RecipesPage.jsx, RecipeDetailPage.jsx, contentPreview.js, recipeVideo.js, safeUrl.js. |

### 16. UI-RECIPES-0016 — /recipes [Guest] — phân trang sang trang 2 và cuộn mượt lên #catalog-content-section [UI-RECIPES-0016]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 16 |
| 2 | **ID/Mã kiểm thử** | UI-RECIPES-0016 |
| 3 | **Tên kiểm thử** | /recipes [Guest] — phân trang sang trang 2 và cuộn mượt lên #catalog-content-section [UI-RECIPES-0016] |
| 4 | **Mô tả kiểm thử** | Kiểm thử danh mục công thức trên RecipesPage.jsx với vai trò Guest: phân trang sang trang 2 và cuộn mượt lên #catalog-content-section. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Thiết lập phiên Guest (không có Bearer token; gửi includePreviews=true; bài Members gắn badge khóa xem trước).<br>2. Mở /recipes và thực hiện: phân trang sang trang 2 và cuộn mượt lên #catalog-content-section.<br>3. Kiểm tra query params/headers, DOM thẻ công thức và trạng thái loading/empty/error. |
| 7 | **Dữ liệu để kiểm thử** | actor=Guest; isAuthenticated=False; totalCount=30, page=2, pageSize=12 |
| 8 | **Kết quả mong đợi** | Gọi page=2; scrollIntoView({behavior:'smooth'}); không trùng bản ghi giữa trang 1 và trang 2. Query đính kèm includePreviews=true (không có header Authorization). |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RecipesPage.jsx, RecipeDetailPage.jsx, contentPreview.js, recipeVideo.js, safeUrl.js. |

### 17. UI-RECIPES-0017 — /recipes [Guest] — kẹp trang tự động khi currentPage > maxPage sau khi thu hẹp bộ lọc [UI-RECIPES-0017]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 17 |
| 2 | **ID/Mã kiểm thử** | UI-RECIPES-0017 |
| 3 | **Tên kiểm thử** | /recipes [Guest] — kẹp trang tự động khi currentPage > maxPage sau khi thu hẹp bộ lọc [UI-RECIPES-0017] |
| 4 | **Mô tả kiểm thử** | Kiểm thử danh mục công thức trên RecipesPage.jsx với vai trò Guest: kẹp trang tự động khi currentPage > maxPage sau khi thu hẹp bộ lọc. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Thiết lập phiên Guest (không có Bearer token; gửi includePreviews=true; bài Members gắn badge khóa xem trước).<br>2. Mở /recipes và thực hiện: kẹp trang tự động khi currentPage > maxPage sau khi thu hẹp bộ lọc.<br>3. Kiểm tra query params/headers, DOM thẻ công thức và trạng thái loading/empty/error. |
| 7 | **Dữ liệu để kiểm thử** | actor=Guest; isAuthenticated=False; Đang ở page=3 -> lọc chỉ còn 5 bản ghi (maxPage=1) |
| 8 | **Kết quả mong đợi** | RecipesPage L118-122 tự gọi setCurrentPage(1) và tải lại trang 1 hợp lệ. Query đính kèm includePreviews=true (không có header Authorization). |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RecipesPage.jsx, RecipeDetailPage.jsx, contentPreview.js, recipeVideo.js, safeUrl.js. |

### 18. UI-RECIPES-0018 — /recipes [Guest] — API trả dạng mảng phẳng legacy [] vs dạng phân trang { items, totalCount } [UI-RECIPES-0018]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 18 |
| 2 | **ID/Mã kiểm thử** | UI-RECIPES-0018 |
| 3 | **Tên kiểm thử** | /recipes [Guest] — API trả dạng mảng phẳng legacy [] vs dạng phân trang { items, totalCount } [UI-RECIPES-0018] |
| 4 | **Mô tả kiểm thử** | Kiểm thử danh mục công thức trên RecipesPage.jsx với vai trò Guest: API trả dạng mảng phẳng legacy [] vs dạng phân trang { items, totalCount }. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Thiết lập phiên Guest (không có Bearer token; gửi includePreviews=true; bài Members gắn badge khóa xem trước).<br>2. Mở /recipes và thực hiện: API trả dạng mảng phẳng legacy [] vs dạng phân trang { items, totalCount }.<br>3. Kiểm tra query params/headers, DOM thẻ công thức và trạng thái loading/empty/error. |
| 7 | **Dữ liệu để kiểm thử** | actor=Guest; isAuthenticated=False; Response dạng Array vs PagedResult |
| 8 | **Kết quả mong đợi** | Cả hai định dạng đều được parse chính xác, tính totalItems và hiển thị đủ thẻ. Query đính kèm includePreviews=true (không có header Authorization). |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RecipesPage.jsx, RecipeDetailPage.jsx, contentPreview.js, recipeVideo.js, safeUrl.js. |

### 19. UI-RECIPES-0019 — /recipes [Guest] — API share-counts thất bại/timeout 5000ms nhưng danh sách recipes vẫn hiển thị [UI-RECIPES-0019]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 19 |
| 2 | **ID/Mã kiểm thử** | UI-RECIPES-0019 |
| 3 | **Tên kiểm thử** | /recipes [Guest] — API share-counts thất bại/timeout 5000ms nhưng danh sách recipes vẫn hiển thị [UI-RECIPES-0019] |
| 4 | **Mô tả kiểm thử** | Kiểm thử danh mục công thức trên RecipesPage.jsx với vai trò Guest: API share-counts thất bại/timeout 5000ms nhưng danh sách recipes vẫn hiển thị. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Thiết lập phiên Guest (không có Bearer token; gửi includePreviews=true; bài Members gắn badge khóa xem trước).<br>2. Mở /recipes và thực hiện: API share-counts thất bại/timeout 5000ms nhưng danh sách recipes vẫn hiển thị.<br>3. Kiểm tra query params/headers, DOM thẻ công thức và trạng thái loading/empty/error. |
| 7 | **Dữ liệu để kiểm thử** | actor=Guest; isAuthenticated=False; GET /recipes 200; GET /recipes/share-counts 503 |
| 8 | **Kết quả mong đợi** | withCommunityShareCounts dùng Promise.allSettled nên lỗi share-counts KHÔNG làm sập trang công thức. Query đính kèm includePreviews=true (không có header Authorization). |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RecipesPage.jsx, RecipeDetailPage.jsx, contentPreview.js, recipeVideo.js, safeUrl.js. |

### 20. UI-RECIPES-0020 — /recipes [Guest] — API GET /api/recipes lỗi 500 / Network Offline và bấm nút Retry [UI-RECIPES-0020]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 20 |
| 2 | **ID/Mã kiểm thử** | UI-RECIPES-0020 |
| 3 | **Tên kiểm thử** | /recipes [Guest] — API GET /api/recipes lỗi 500 / Network Offline và bấm nút Retry [UI-RECIPES-0020] |
| 4 | **Mô tả kiểm thử** | Kiểm thử danh mục công thức trên RecipesPage.jsx với vai trò Guest: API GET /api/recipes lỗi 500 / Network Offline và bấm nút Retry. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Thiết lập phiên Guest (không có Bearer token; gửi includePreviews=true; bài Members gắn badge khóa xem trước).<br>2. Mở /recipes và thực hiện: API GET /api/recipes lỗi 500 / Network Offline và bấm nút Retry.<br>3. Kiểm tra query params/headers, DOM thẻ công thức và trạng thái loading/empty/error. |
| 7 | **Dữ liệu để kiểm thử** | actor=Guest; isAuthenticated=False; GET /recipes -> 500 -> Retry -> 200 |
| 8 | **Kết quả mong đợi** | Hiển thị thông báo lỗi 'The culinary library could not be loaded...' kèm nút thử lại; bấm Retry tăng retryKey và tải thành công. Query đính kèm includePreviews=true (không có header Authorization). |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RecipesPage.jsx, RecipeDetailPage.jsx, contentPreview.js, recipeVideo.js, safeUrl.js. |

### 21. UI-RECIPES-0021 — /recipes [Guest] — từ khóa tìm kiếm có khoảng trắng thừa hai đầu ('   risotto   ') [UI-RECIPES-0021]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 21 |
| 2 | **ID/Mã kiểm thử** | UI-RECIPES-0021 |
| 3 | **Tên kiểm thử** | /recipes [Guest] — từ khóa tìm kiếm có khoảng trắng thừa hai đầu ('   risotto   ') [UI-RECIPES-0021] |
| 4 | **Mô tả kiểm thử** | Kiểm thử danh mục công thức trên RecipesPage.jsx với vai trò Guest: từ khóa tìm kiếm có khoảng trắng thừa hai đầu ('   risotto   '). |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Thiết lập phiên Guest (không có Bearer token; gửi includePreviews=true; bài Members gắn badge khóa xem trước).<br>2. Mở /recipes và thực hiện: từ khóa tìm kiếm có khoảng trắng thừa hai đầu ('   risotto   ').<br>3. Kiểm tra query params/headers, DOM thẻ công thức và trạng thái loading/empty/error. |
| 7 | **Dữ liệu để kiểm thử** | actor=Guest; isAuthenticated=False; searchTerm='   risotto   ' |
| 8 | **Kết quả mong đợi** | useDebouncedValue nhận searchTerm.trim() -> chỉ gửi search='risotto'. Query đính kèm includePreviews=true (không có header Authorization). |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RecipesPage.jsx, RecipeDetailPage.jsx, contentPreview.js, recipeVideo.js, safeUrl.js. |

### 22. UI-RECIPES-0022 — /recipes [Guest] — từ khóa tìm kiếm chứa ký tự đặc biệt & XSS sentinel [UI-RECIPES-0022]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 22 |
| 2 | **ID/Mã kiểm thử** | UI-RECIPES-0022 |
| 3 | **Tên kiểm thử** | /recipes [Guest] — từ khóa tìm kiếm chứa ký tự đặc biệt & XSS sentinel [UI-RECIPES-0022] |
| 4 | **Mô tả kiểm thử** | Kiểm thử danh mục công thức trên RecipesPage.jsx với vai trò Guest: từ khóa tìm kiếm chứa ký tự đặc biệt & XSS sentinel. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Thiết lập phiên Guest (không có Bearer token; gửi includePreviews=true; bài Members gắn badge khóa xem trước).<br>2. Mở /recipes và thực hiện: từ khóa tìm kiếm chứa ký tự đặc biệt & XSS sentinel.<br>3. Kiểm tra query params/headers, DOM thẻ công thức và trạng thái loading/empty/error. |
| 7 | **Dữ liệu để kiểm thử** | actor=Guest; isAuthenticated=False; searchTerm='<script>alert(1)</script> & %20' |
| 8 | **Kết quả mong đợi** | URL encode an toàn; không thực thi script trong EmptyState hay thẻ kết quả. Query đính kèm includePreviews=true (không có header Authorization). |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RecipesPage.jsx, RecipeDetailPage.jsx, contentPreview.js, recipeVideo.js, safeUrl.js. |

### 23. UI-RECIPES-0023 — /recipes [Guest] — chuyển tab từ Recipes sang Tips rồi quay lại Recipes trên cùng trang /recipes [UI-RECIPES-0023]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 23 |
| 2 | **ID/Mã kiểm thử** | UI-RECIPES-0023 |
| 3 | **Tên kiểm thử** | /recipes [Guest] — chuyển tab từ Recipes sang Tips rồi quay lại Recipes trên cùng trang /recipes [UI-RECIPES-0023] |
| 4 | **Mô tả kiểm thử** | Kiểm thử danh mục công thức trên RecipesPage.jsx với vai trò Guest: chuyển tab từ Recipes sang Tips rồi quay lại Recipes trên cùng trang /recipes. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Thiết lập phiên Guest (không có Bearer token; gửi includePreviews=true; bài Members gắn badge khóa xem trước).<br>2. Mở /recipes và thực hiện: chuyển tab từ Recipes sang Tips rồi quay lại Recipes trên cùng trang /recipes.<br>3. Kiểm tra query params/headers, DOM thẻ công thức và trạng thái loading/empty/error. |
| 7 | **Dữ liệu để kiểm thử** | actor=Guest; isAuthenticated=False; activeTab: recipes -> tips -> recipes |
| 8 | **Kết quả mong đợi** | Số lượng trên nút tab đồng bộ; dữ liệu tab Recipes tải lại đúng bộ lọc. Query đính kèm includePreviews=true (không có header Authorization). |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RecipesPage.jsx, RecipeDetailPage.jsx, contentPreview.js, recipeVideo.js, safeUrl.js. |

### 24. UI-RECIPES-0024 — /recipes [Guest] — kiểm toán: điều hướng SPA từ /recipes sang /tips qua Navbar [UI-RECIPES-0024]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 24 |
| 2 | **ID/Mã kiểm thử** | UI-RECIPES-0024 |
| 3 | **Tên kiểm thử** | /recipes [Guest] — kiểm toán: điều hướng SPA từ /recipes sang /tips qua Navbar [UI-RECIPES-0024] |
| 4 | **Mô tả kiểm thử** | Kiểm thử danh mục công thức trên RecipesPage.jsx với vai trò Guest: kiểm toán: điều hướng SPA từ /recipes sang /tips qua Navbar. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Thiết lập phiên Guest (không có Bearer token; gửi includePreviews=true; bài Members gắn badge khóa xem trước).<br>2. Mở /recipes và thực hiện: kiểm toán: điều hướng SPA từ /recipes sang /tips qua Navbar.<br>3. Kiểm tra query params/headers, DOM thẻ công thức và trạng thái loading/empty/error. |
| 7 | **Dữ liệu để kiểm thử** | actor=Guest; isAuthenticated=False; Link to='/tips' khi đang đứng ở /recipes |
| 8 | **Kết quả mong đợi** | Kiểm toán Senior QA: RecipesPage L31 dùng useState(initialTab) không có useEffect sync prop initialTab -> kiểm chứng việc chuyển route /recipes <-> /tips. Query đính kèm includePreviews=true (không có header Authorization). |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RecipesPage.jsx, RecipeDetailPage.jsx, contentPreview.js, recipeVideo.js, safeUrl.js. |

### 25. UI-RECIPES-0025 — /recipes [Member active] — tải mặc định trang 1 (All tier, All format) [UI-RECIPES-0025]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 25 |
| 2 | **ID/Mã kiểm thử** | UI-RECIPES-0025 |
| 3 | **Tên kiểm thử** | /recipes [Member active] — tải mặc định trang 1 (All tier, All format) [UI-RECIPES-0025] |
| 4 | **Mô tả kiểm thử** | Kiểm thử danh mục công thức trên RecipesPage.jsx với vai trò Member active: tải mặc định trang 1 (All tier, All format). |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Thiết lập phiên Member active (Bearer JWT MEMBER còn hạn; không gửi includePreviews; mở khóa toàn bộ bài Members).<br>2. Mở /recipes và thực hiện: tải mặc định trang 1 (All tier, All format).<br>3. Kiểm tra query params/headers, DOM thẻ công thức và trạng thái loading/empty/error. |
| 7 | **Dữ liệu để kiểm thử** | actor=Member active; isAuthenticated=True; page=1, pageSize=12 |
| 8 | **Kết quả mong đợi** | Gọi GET /api/recipes và GET /api/recipes/share-counts; hiển thị tối đa 12 thẻ công thức. Request đính kèm Authorization Bearer của Member active và KHÔNG gửi includePreviews. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RecipesPage.jsx, RecipeDetailPage.jsx, contentPreview.js, recipeVideo.js, safeUrl.js. |

### 26. UI-RECIPES-0026 — /recipes [Member active] — tìm kiếm từ khóa 'risotto' với debounce 300ms [UI-RECIPES-0026]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 26 |
| 2 | **ID/Mã kiểm thử** | UI-RECIPES-0026 |
| 3 | **Tên kiểm thử** | /recipes [Member active] — tìm kiếm từ khóa 'risotto' với debounce 300ms [UI-RECIPES-0026] |
| 4 | **Mô tả kiểm thử** | Kiểm thử danh mục công thức trên RecipesPage.jsx với vai trò Member active: tìm kiếm từ khóa 'risotto' với debounce 300ms. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Thiết lập phiên Member active (Bearer JWT MEMBER còn hạn; không gửi includePreviews; mở khóa toàn bộ bài Members).<br>2. Mở /recipes và thực hiện: tìm kiếm từ khóa 'risotto' với debounce 300ms.<br>3. Kiểm tra query params/headers, DOM thẻ công thức và trạng thái loading/empty/error. |
| 7 | **Dữ liệu để kiểm thử** | actor=Member active; isAuthenticated=True; search='risotto'; gõ từng ký tự nhanh |
| 8 | **Kết quả mong đợi** | useDebouncedValue chờ 300ms mới gọi GET /api/recipes?search=risotto; không bắn request cho từng ký tự. Request đính kèm Authorization Bearer của Member active và KHÔNG gửi includePreviews. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RecipesPage.jsx, RecipeDetailPage.jsx, contentPreview.js, recipeVideo.js, safeUrl.js. |

### 27. UI-RECIPES-0027 — /recipes [Member active] — hủy request chậm bằng AbortController khi gõ từ khóa mới [UI-RECIPES-0027]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 27 |
| 2 | **ID/Mã kiểm thử** | UI-RECIPES-0027 |
| 3 | **Tên kiểm thử** | /recipes [Member active] — hủy request chậm bằng AbortController khi gõ từ khóa mới [UI-RECIPES-0027] |
| 4 | **Mô tả kiểm thử** | Kiểm thử danh mục công thức trên RecipesPage.jsx với vai trò Member active: hủy request chậm bằng AbortController khi gõ từ khóa mới. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Thiết lập phiên Member active (Bearer JWT MEMBER còn hạn; không gửi includePreviews; mở khóa toàn bộ bài Members).<br>2. Mở /recipes và thực hiện: hủy request chậm bằng AbortController khi gõ từ khóa mới.<br>3. Kiểm tra query params/headers, DOM thẻ công thức và trạng thái loading/empty/error. |
| 7 | **Dữ liệu để kiểm thử** | actor=Member active; isAuthenticated=True; Query 1 'pasta' trễ 1000ms -> Query 2 'risotto' nhanh 100ms |
| 8 | **Kết quả mong đợi** | Request 'pasta' bị abort; kết quả cũ KHÔNG ghi đè danh sách 'risotto' mới nhất. Request đính kèm Authorization Bearer của Member active và KHÔNG gửi includePreviews. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RecipesPage.jsx, RecipeDetailPage.jsx, contentPreview.js, recipeVideo.js, safeUrl.js. |

### 28. UI-RECIPES-0028 — /recipes [Member active] — lọc Access Tier = Free (isFreeOnly=true) [UI-RECIPES-0028]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 28 |
| 2 | **ID/Mã kiểm thử** | UI-RECIPES-0028 |
| 3 | **Tên kiểm thử** | /recipes [Member active] — lọc Access Tier = Free (isFreeOnly=true) [UI-RECIPES-0028] |
| 4 | **Mô tả kiểm thử** | Kiểm thử danh mục công thức trên RecipesPage.jsx với vai trò Member active: lọc Access Tier = Free (isFreeOnly=true). |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Thiết lập phiên Member active (Bearer JWT MEMBER còn hạn; không gửi includePreviews; mở khóa toàn bộ bài Members).<br>2. Mở /recipes và thực hiện: lọc Access Tier = Free (isFreeOnly=true).<br>3. Kiểm tra query params/headers, DOM thẻ công thức và trạng thái loading/empty/error. |
| 7 | **Dữ liệu để kiểm thử** | actor=Member active; isAuthenticated=True; tierFilter='free' |
| 8 | **Kết quả mong đợi** | Gửi isFreeOnly=true; chỉ hiển thị công thức miễn phí mở hoàn toàn. Request đính kèm Authorization Bearer của Member active và KHÔNG gửi includePreviews. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RecipesPage.jsx, RecipeDetailPage.jsx, contentPreview.js, recipeVideo.js, safeUrl.js. |

### 29. UI-RECIPES-0029 — /recipes [Member active] — lọc Access Tier = Members (isFreeOnly=false) [UI-RECIPES-0029]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 29 |
| 2 | **ID/Mã kiểm thử** | UI-RECIPES-0029 |
| 3 | **Tên kiểm thử** | /recipes [Member active] — lọc Access Tier = Members (isFreeOnly=false) [UI-RECIPES-0029] |
| 4 | **Mô tả kiểm thử** | Kiểm thử danh mục công thức trên RecipesPage.jsx với vai trò Member active: lọc Access Tier = Members (isFreeOnly=false). |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Thiết lập phiên Member active (Bearer JWT MEMBER còn hạn; không gửi includePreviews; mở khóa toàn bộ bài Members).<br>2. Mở /recipes và thực hiện: lọc Access Tier = Members (isFreeOnly=false).<br>3. Kiểm tra query params/headers, DOM thẻ công thức và trạng thái loading/empty/error. |
| 7 | **Dữ liệu để kiểm thử** | actor=Member active; isAuthenticated=True; tierFilter='members' |
| 8 | **Kết quả mong đợi** | Gửi isFreeOnly=false; chỉ lọc nhóm công thức Members-only với nhãn quyền tương ứng vai trò hiện tại. Request đính kèm Authorization Bearer của Member active và KHÔNG gửi includePreviews. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RecipesPage.jsx, RecipeDetailPage.jsx, contentPreview.js, recipeVideo.js, safeUrl.js. |

### 30. UI-RECIPES-0030 — /recipes [Member active] — lọc Format = ARTICLE [UI-RECIPES-0030]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 30 |
| 2 | **ID/Mã kiểm thử** | UI-RECIPES-0030 |
| 3 | **Tên kiểm thử** | /recipes [Member active] — lọc Format = ARTICLE [UI-RECIPES-0030] |
| 4 | **Mô tả kiểm thử** | Kiểm thử danh mục công thức trên RecipesPage.jsx với vai trò Member active: lọc Format = ARTICLE. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Thiết lập phiên Member active (Bearer JWT MEMBER còn hạn; không gửi includePreviews; mở khóa toàn bộ bài Members).<br>2. Mở /recipes và thực hiện: lọc Format = ARTICLE.<br>3. Kiểm tra query params/headers, DOM thẻ công thức và trạng thái loading/empty/error. |
| 7 | **Dữ liệu để kiểm thử** | actor=Member active; isAuthenticated=True; contentType='ARTICLE' |
| 8 | **Kết quả mong đợi** | Gửi contentType=ARTICLE và lọc client an toàn theo contentType. Request đính kèm Authorization Bearer của Member active và KHÔNG gửi includePreviews. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RecipesPage.jsx, RecipeDetailPage.jsx, contentPreview.js, recipeVideo.js, safeUrl.js. |

### 31. UI-RECIPES-0031 — /recipes [Member active] — lọc Format = VIDEO [UI-RECIPES-0031]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 31 |
| 2 | **ID/Mã kiểm thử** | UI-RECIPES-0031 |
| 3 | **Tên kiểm thử** | /recipes [Member active] — lọc Format = VIDEO [UI-RECIPES-0031] |
| 4 | **Mô tả kiểm thử** | Kiểm thử danh mục công thức trên RecipesPage.jsx với vai trò Member active: lọc Format = VIDEO. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Thiết lập phiên Member active (Bearer JWT MEMBER còn hạn; không gửi includePreviews; mở khóa toàn bộ bài Members).<br>2. Mở /recipes và thực hiện: lọc Format = VIDEO.<br>3. Kiểm tra query params/headers, DOM thẻ công thức và trạng thái loading/empty/error. |
| 7 | **Dữ liệu để kiểm thử** | actor=Member active; isAuthenticated=True; contentType='VIDEO' |
| 8 | **Kết quả mong đợi** | Gửi contentType=VIDEO; thẻ công thức hiển thị biểu tượng/nhãn Video. Request đính kèm Authorization Bearer của Member active và KHÔNG gửi includePreviews. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RecipesPage.jsx, RecipeDetailPage.jsx, contentPreview.js, recipeVideo.js, safeUrl.js. |

### 32. UI-RECIPES-0032 — /recipes [Member active] — lọc Format = TALKSHOW [UI-RECIPES-0032]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 32 |
| 2 | **ID/Mã kiểm thử** | UI-RECIPES-0032 |
| 3 | **Tên kiểm thử** | /recipes [Member active] — lọc Format = TALKSHOW [UI-RECIPES-0032] |
| 4 | **Mô tả kiểm thử** | Kiểm thử danh mục công thức trên RecipesPage.jsx với vai trò Member active: lọc Format = TALKSHOW. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Thiết lập phiên Member active (Bearer JWT MEMBER còn hạn; không gửi includePreviews; mở khóa toàn bộ bài Members).<br>2. Mở /recipes và thực hiện: lọc Format = TALKSHOW.<br>3. Kiểm tra query params/headers, DOM thẻ công thức và trạng thái loading/empty/error. |
| 7 | **Dữ liệu để kiểm thử** | actor=Member active; isAuthenticated=True; contentType='TALKSHOW' |
| 8 | **Kết quả mong đợi** | Gửi contentType=TALKSHOW; chỉ hiển thị bài Talkshow. Request đính kèm Authorization Bearer của Member active và KHÔNG gửi includePreviews. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RecipesPage.jsx, RecipeDetailPage.jsx, contentPreview.js, recipeVideo.js, safeUrl.js. |

### 33. UI-RECIPES-0033 — /recipes [Member active] — lọc Format = LIVESHOW [UI-RECIPES-0033]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 33 |
| 2 | **ID/Mã kiểm thử** | UI-RECIPES-0033 |
| 3 | **Tên kiểm thử** | /recipes [Member active] — lọc Format = LIVESHOW [UI-RECIPES-0033] |
| 4 | **Mô tả kiểm thử** | Kiểm thử danh mục công thức trên RecipesPage.jsx với vai trò Member active: lọc Format = LIVESHOW. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Thiết lập phiên Member active (Bearer JWT MEMBER còn hạn; không gửi includePreviews; mở khóa toàn bộ bài Members).<br>2. Mở /recipes và thực hiện: lọc Format = LIVESHOW.<br>3. Kiểm tra query params/headers, DOM thẻ công thức và trạng thái loading/empty/error. |
| 7 | **Dữ liệu để kiểm thử** | actor=Member active; isAuthenticated=True; contentType='LIVESHOW' |
| 8 | **Kết quả mong đợi** | Gửi contentType=LIVESHOW; chỉ hiển thị bài Live Show. Request đính kèm Authorization Bearer của Member active và KHÔNG gửi includePreviews. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RecipesPage.jsx, RecipeDetailPage.jsx, contentPreview.js, recipeVideo.js, safeUrl.js. |

### 34. UI-RECIPES-0034 — /recipes [Member active] — chọn danh mục trực quan 01 Juices & Nectars [UI-RECIPES-0034]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 34 |
| 2 | **ID/Mã kiểm thử** | UI-RECIPES-0034 |
| 3 | **Tên kiểm thử** | /recipes [Member active] — chọn danh mục trực quan 01 Juices & Nectars [UI-RECIPES-0034] |
| 4 | **Mô tả kiểm thử** | Kiểm thử danh mục công thức trên RecipesPage.jsx với vai trò Member active: chọn danh mục trực quan 01 Juices & Nectars. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Thiết lập phiên Member active (Bearer JWT MEMBER còn hạn; không gửi includePreviews; mở khóa toàn bộ bài Members).<br>2. Mở /recipes và thực hiện: chọn danh mục trực quan 01 Juices & Nectars.<br>3. Kiểm tra query params/headers, DOM thẻ công thức và trạng thái loading/empty/error. |
| 7 | **Dữ liệu để kiểm thử** | actor=Member active; isAuthenticated=True; matchName='juice' |
| 8 | **Kết quả mong đợi** | Gửi categoryId tương ứng; click lại lần 2 để bỏ chọn (toggle null). Request đính kèm Authorization Bearer của Member active và KHÔNG gửi includePreviews. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RecipesPage.jsx, RecipeDetailPage.jsx, contentPreview.js, recipeVideo.js, safeUrl.js. |

### 35. UI-RECIPES-0035 — /recipes [Member active] — chọn danh mục trực quan 02 Vegetarian Gastronomy (exclude 'non') [UI-RECIPES-0035]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 35 |
| 2 | **ID/Mã kiểm thử** | UI-RECIPES-0035 |
| 3 | **Tên kiểm thử** | /recipes [Member active] — chọn danh mục trực quan 02 Vegetarian Gastronomy (exclude 'non') [UI-RECIPES-0035] |
| 4 | **Mô tả kiểm thử** | Kiểm thử danh mục công thức trên RecipesPage.jsx với vai trò Member active: chọn danh mục trực quan 02 Vegetarian Gastronomy (exclude 'non'). |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Thiết lập phiên Member active (Bearer JWT MEMBER còn hạn; không gửi includePreviews; mở khóa toàn bộ bài Members).<br>2. Mở /recipes và thực hiện: chọn danh mục trực quan 02 Vegetarian Gastronomy (exclude 'non').<br>3. Kiểm tra query params/headers, DOM thẻ công thức và trạng thái loading/empty/error. |
| 7 | **Dữ liệu để kiểm thử** | actor=Member active; isAuthenticated=True; matchName='vegetarian', excludeName='non' |
| 8 | **Kết quả mong đợi** | Khớp đúng danh mục Vegetarian, KHÔNG khớp nhầm Non-Vegetarian. Request đính kèm Authorization Bearer của Member active và KHÔNG gửi includePreviews. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RecipesPage.jsx, RecipeDetailPage.jsx, contentPreview.js, recipeVideo.js, safeUrl.js. |

### 36. UI-RECIPES-0036 — /recipes [Member active] — chọn danh mục trực quan 03 Prime Cuts & Meats [UI-RECIPES-0036]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 36 |
| 2 | **ID/Mã kiểm thử** | UI-RECIPES-0036 |
| 3 | **Tên kiểm thử** | /recipes [Member active] — chọn danh mục trực quan 03 Prime Cuts & Meats [UI-RECIPES-0036] |
| 4 | **Mô tả kiểm thử** | Kiểm thử danh mục công thức trên RecipesPage.jsx với vai trò Member active: chọn danh mục trực quan 03 Prime Cuts & Meats. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Thiết lập phiên Member active (Bearer JWT MEMBER còn hạn; không gửi includePreviews; mở khóa toàn bộ bài Members).<br>2. Mở /recipes và thực hiện: chọn danh mục trực quan 03 Prime Cuts & Meats.<br>3. Kiểm tra query params/headers, DOM thẻ công thức và trạng thái loading/empty/error. |
| 7 | **Dữ liệu để kiểm thử** | actor=Member active; isAuthenticated=True; matchName='non-vegetarian' |
| 8 | **Kết quả mong đợi** | Khớp đúng danh mục Non-Vegetarian và lọc danh sách. Request đính kèm Authorization Bearer của Member active và KHÔNG gửi includePreviews. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RecipesPage.jsx, RecipeDetailPage.jsx, contentPreview.js, recipeVideo.js, safeUrl.js. |

### 37. UI-RECIPES-0037 — /recipes [Member active] — chọn danh mục trực quan 04 Artisanal Italian [UI-RECIPES-0037]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 37 |
| 2 | **ID/Mã kiểm thử** | UI-RECIPES-0037 |
| 3 | **Tên kiểm thử** | /recipes [Member active] — chọn danh mục trực quan 04 Artisanal Italian [UI-RECIPES-0037] |
| 4 | **Mô tả kiểm thử** | Kiểm thử danh mục công thức trên RecipesPage.jsx với vai trò Member active: chọn danh mục trực quan 04 Artisanal Italian. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Thiết lập phiên Member active (Bearer JWT MEMBER còn hạn; không gửi includePreviews; mở khóa toàn bộ bài Members).<br>2. Mở /recipes và thực hiện: chọn danh mục trực quan 04 Artisanal Italian.<br>3. Kiểm tra query params/headers, DOM thẻ công thức và trạng thái loading/empty/error. |
| 7 | **Dữ liệu để kiểm thử** | actor=Member active; isAuthenticated=True; matchName='italian' |
| 8 | **Kết quả mong đợi** | Khớp đúng danh mục Italian và lọc danh sách. Request đính kèm Authorization Bearer của Member active và KHÔNG gửi includePreviews. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RecipesPage.jsx, RecipeDetailPage.jsx, contentPreview.js, recipeVideo.js, safeUrl.js. |

### 38. UI-RECIPES-0038 — /recipes [Member active] — kết hợp Category + Tier + Format + Search đồng thời [UI-RECIPES-0038]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 38 |
| 2 | **ID/Mã kiểm thử** | UI-RECIPES-0038 |
| 3 | **Tên kiểm thử** | /recipes [Member active] — kết hợp Category + Tier + Format + Search đồng thời [UI-RECIPES-0038] |
| 4 | **Mô tả kiểm thử** | Kiểm thử danh mục công thức trên RecipesPage.jsx với vai trò Member active: kết hợp Category + Tier + Format + Search đồng thời. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Thiết lập phiên Member active (Bearer JWT MEMBER còn hạn; không gửi includePreviews; mở khóa toàn bộ bài Members).<br>2. Mở /recipes và thực hiện: kết hợp Category + Tier + Format + Search đồng thời.<br>3. Kiểm tra query params/headers, DOM thẻ công thức và trạng thái loading/empty/error. |
| 7 | **Dữ liệu để kiểm thử** | actor=Member active; isAuthenticated=True; categoryId=4, isFreeOnly=false, contentType='VIDEO', search='truffle' |
| 8 | **Kết quả mong đợi** | Tất cả query param được gửi đồng thời; danh sách khớp đúng giao điểm điều kiện. Request đính kèm Authorization Bearer của Member active và KHÔNG gửi includePreviews. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RecipesPage.jsx, RecipeDetailPage.jsx, contentPreview.js, recipeVideo.js, safeUrl.js. |

### 39. UI-RECIPES-0039 — /recipes [Member active] — kết quả rỗng [] từ API: hiển thị EmptyState và nút xóa bộ lọc [UI-RECIPES-0039]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 39 |
| 2 | **ID/Mã kiểm thử** | UI-RECIPES-0039 |
| 3 | **Tên kiểm thử** | /recipes [Member active] — kết quả rỗng [] từ API: hiển thị EmptyState và nút xóa bộ lọc [UI-RECIPES-0039] |
| 4 | **Mô tả kiểm thử** | Kiểm thử danh mục công thức trên RecipesPage.jsx với vai trò Member active: kết quả rỗng [] từ API: hiển thị EmptyState và nút xóa bộ lọc. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Thiết lập phiên Member active (Bearer JWT MEMBER còn hạn; không gửi includePreviews; mở khóa toàn bộ bài Members).<br>2. Mở /recipes và thực hiện: kết quả rỗng [] từ API: hiển thị EmptyState và nút xóa bộ lọc.<br>3. Kiểm tra query params/headers, DOM thẻ công thức và trạng thái loading/empty/error. |
| 7 | **Dữ liệu để kiểm thử** | actor=Member active; isAuthenticated=True; API 200 items=[] |
| 8 | **Kết quả mong đợi** | Hiển thị EmptyState thân thiện, không trang trắng lỗi layout; bấm Reset trả về danh sách mặc định. Request đính kèm Authorization Bearer của Member active và KHÔNG gửi includePreviews. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RecipesPage.jsx, RecipeDetailPage.jsx, contentPreview.js, recipeVideo.js, safeUrl.js. |

### 40. UI-RECIPES-0040 — /recipes [Member active] — phân trang sang trang 2 và cuộn mượt lên #catalog-content-section [UI-RECIPES-0040]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 40 |
| 2 | **ID/Mã kiểm thử** | UI-RECIPES-0040 |
| 3 | **Tên kiểm thử** | /recipes [Member active] — phân trang sang trang 2 và cuộn mượt lên #catalog-content-section [UI-RECIPES-0040] |
| 4 | **Mô tả kiểm thử** | Kiểm thử danh mục công thức trên RecipesPage.jsx với vai trò Member active: phân trang sang trang 2 và cuộn mượt lên #catalog-content-section. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Thiết lập phiên Member active (Bearer JWT MEMBER còn hạn; không gửi includePreviews; mở khóa toàn bộ bài Members).<br>2. Mở /recipes và thực hiện: phân trang sang trang 2 và cuộn mượt lên #catalog-content-section.<br>3. Kiểm tra query params/headers, DOM thẻ công thức và trạng thái loading/empty/error. |
| 7 | **Dữ liệu để kiểm thử** | actor=Member active; isAuthenticated=True; totalCount=30, page=2, pageSize=12 |
| 8 | **Kết quả mong đợi** | Gọi page=2; scrollIntoView({behavior:'smooth'}); không trùng bản ghi giữa trang 1 và trang 2. Request đính kèm Authorization Bearer của Member active và KHÔNG gửi includePreviews. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RecipesPage.jsx, RecipeDetailPage.jsx, contentPreview.js, recipeVideo.js, safeUrl.js. |

### 41. UI-RECIPES-0041 — /recipes [Member active] — kẹp trang tự động khi currentPage > maxPage sau khi thu hẹp bộ lọc [UI-RECIPES-0041]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 41 |
| 2 | **ID/Mã kiểm thử** | UI-RECIPES-0041 |
| 3 | **Tên kiểm thử** | /recipes [Member active] — kẹp trang tự động khi currentPage > maxPage sau khi thu hẹp bộ lọc [UI-RECIPES-0041] |
| 4 | **Mô tả kiểm thử** | Kiểm thử danh mục công thức trên RecipesPage.jsx với vai trò Member active: kẹp trang tự động khi currentPage > maxPage sau khi thu hẹp bộ lọc. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Thiết lập phiên Member active (Bearer JWT MEMBER còn hạn; không gửi includePreviews; mở khóa toàn bộ bài Members).<br>2. Mở /recipes và thực hiện: kẹp trang tự động khi currentPage > maxPage sau khi thu hẹp bộ lọc.<br>3. Kiểm tra query params/headers, DOM thẻ công thức và trạng thái loading/empty/error. |
| 7 | **Dữ liệu để kiểm thử** | actor=Member active; isAuthenticated=True; Đang ở page=3 -> lọc chỉ còn 5 bản ghi (maxPage=1) |
| 8 | **Kết quả mong đợi** | RecipesPage L118-122 tự gọi setCurrentPage(1) và tải lại trang 1 hợp lệ. Request đính kèm Authorization Bearer của Member active và KHÔNG gửi includePreviews. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RecipesPage.jsx, RecipeDetailPage.jsx, contentPreview.js, recipeVideo.js, safeUrl.js. |

### 42. UI-RECIPES-0042 — /recipes [Member active] — API trả dạng mảng phẳng legacy [] vs dạng phân trang { items, totalCount } [UI-RECIPES-0042]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 42 |
| 2 | **ID/Mã kiểm thử** | UI-RECIPES-0042 |
| 3 | **Tên kiểm thử** | /recipes [Member active] — API trả dạng mảng phẳng legacy [] vs dạng phân trang { items, totalCount } [UI-RECIPES-0042] |
| 4 | **Mô tả kiểm thử** | Kiểm thử danh mục công thức trên RecipesPage.jsx với vai trò Member active: API trả dạng mảng phẳng legacy [] vs dạng phân trang { items, totalCount }. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Thiết lập phiên Member active (Bearer JWT MEMBER còn hạn; không gửi includePreviews; mở khóa toàn bộ bài Members).<br>2. Mở /recipes và thực hiện: API trả dạng mảng phẳng legacy [] vs dạng phân trang { items, totalCount }.<br>3. Kiểm tra query params/headers, DOM thẻ công thức và trạng thái loading/empty/error. |
| 7 | **Dữ liệu để kiểm thử** | actor=Member active; isAuthenticated=True; Response dạng Array vs PagedResult |
| 8 | **Kết quả mong đợi** | Cả hai định dạng đều được parse chính xác, tính totalItems và hiển thị đủ thẻ. Request đính kèm Authorization Bearer của Member active và KHÔNG gửi includePreviews. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RecipesPage.jsx, RecipeDetailPage.jsx, contentPreview.js, recipeVideo.js, safeUrl.js. |

### 43. UI-RECIPES-0043 — /recipes [Member active] — API share-counts thất bại/timeout 5000ms nhưng danh sách recipes vẫn hiển thị [UI-RECIPES-0043]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 43 |
| 2 | **ID/Mã kiểm thử** | UI-RECIPES-0043 |
| 3 | **Tên kiểm thử** | /recipes [Member active] — API share-counts thất bại/timeout 5000ms nhưng danh sách recipes vẫn hiển thị [UI-RECIPES-0043] |
| 4 | **Mô tả kiểm thử** | Kiểm thử danh mục công thức trên RecipesPage.jsx với vai trò Member active: API share-counts thất bại/timeout 5000ms nhưng danh sách recipes vẫn hiển thị. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Thiết lập phiên Member active (Bearer JWT MEMBER còn hạn; không gửi includePreviews; mở khóa toàn bộ bài Members).<br>2. Mở /recipes và thực hiện: API share-counts thất bại/timeout 5000ms nhưng danh sách recipes vẫn hiển thị.<br>3. Kiểm tra query params/headers, DOM thẻ công thức và trạng thái loading/empty/error. |
| 7 | **Dữ liệu để kiểm thử** | actor=Member active; isAuthenticated=True; GET /recipes 200; GET /recipes/share-counts 503 |
| 8 | **Kết quả mong đợi** | withCommunityShareCounts dùng Promise.allSettled nên lỗi share-counts KHÔNG làm sập trang công thức. Request đính kèm Authorization Bearer của Member active và KHÔNG gửi includePreviews. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RecipesPage.jsx, RecipeDetailPage.jsx, contentPreview.js, recipeVideo.js, safeUrl.js. |

### 44. UI-RECIPES-0044 — /recipes [Member active] — API GET /api/recipes lỗi 500 / Network Offline và bấm nút Retry [UI-RECIPES-0044]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 44 |
| 2 | **ID/Mã kiểm thử** | UI-RECIPES-0044 |
| 3 | **Tên kiểm thử** | /recipes [Member active] — API GET /api/recipes lỗi 500 / Network Offline và bấm nút Retry [UI-RECIPES-0044] |
| 4 | **Mô tả kiểm thử** | Kiểm thử danh mục công thức trên RecipesPage.jsx với vai trò Member active: API GET /api/recipes lỗi 500 / Network Offline và bấm nút Retry. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Thiết lập phiên Member active (Bearer JWT MEMBER còn hạn; không gửi includePreviews; mở khóa toàn bộ bài Members).<br>2. Mở /recipes và thực hiện: API GET /api/recipes lỗi 500 / Network Offline và bấm nút Retry.<br>3. Kiểm tra query params/headers, DOM thẻ công thức và trạng thái loading/empty/error. |
| 7 | **Dữ liệu để kiểm thử** | actor=Member active; isAuthenticated=True; GET /recipes -> 500 -> Retry -> 200 |
| 8 | **Kết quả mong đợi** | Hiển thị thông báo lỗi 'The culinary library could not be loaded...' kèm nút thử lại; bấm Retry tăng retryKey và tải thành công. Request đính kèm Authorization Bearer của Member active và KHÔNG gửi includePreviews. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RecipesPage.jsx, RecipeDetailPage.jsx, contentPreview.js, recipeVideo.js, safeUrl.js. |

### 45. UI-RECIPES-0045 — /recipes [Member active] — từ khóa tìm kiếm có khoảng trắng thừa hai đầu ('   risotto   ') [UI-RECIPES-0045]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 45 |
| 2 | **ID/Mã kiểm thử** | UI-RECIPES-0045 |
| 3 | **Tên kiểm thử** | /recipes [Member active] — từ khóa tìm kiếm có khoảng trắng thừa hai đầu ('   risotto   ') [UI-RECIPES-0045] |
| 4 | **Mô tả kiểm thử** | Kiểm thử danh mục công thức trên RecipesPage.jsx với vai trò Member active: từ khóa tìm kiếm có khoảng trắng thừa hai đầu ('   risotto   '). |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Thiết lập phiên Member active (Bearer JWT MEMBER còn hạn; không gửi includePreviews; mở khóa toàn bộ bài Members).<br>2. Mở /recipes và thực hiện: từ khóa tìm kiếm có khoảng trắng thừa hai đầu ('   risotto   ').<br>3. Kiểm tra query params/headers, DOM thẻ công thức và trạng thái loading/empty/error. |
| 7 | **Dữ liệu để kiểm thử** | actor=Member active; isAuthenticated=True; searchTerm='   risotto   ' |
| 8 | **Kết quả mong đợi** | useDebouncedValue nhận searchTerm.trim() -> chỉ gửi search='risotto'. Request đính kèm Authorization Bearer của Member active và KHÔNG gửi includePreviews. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RecipesPage.jsx, RecipeDetailPage.jsx, contentPreview.js, recipeVideo.js, safeUrl.js. |

### 46. UI-RECIPES-0046 — /recipes [Member active] — từ khóa tìm kiếm chứa ký tự đặc biệt & XSS sentinel [UI-RECIPES-0046]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 46 |
| 2 | **ID/Mã kiểm thử** | UI-RECIPES-0046 |
| 3 | **Tên kiểm thử** | /recipes [Member active] — từ khóa tìm kiếm chứa ký tự đặc biệt & XSS sentinel [UI-RECIPES-0046] |
| 4 | **Mô tả kiểm thử** | Kiểm thử danh mục công thức trên RecipesPage.jsx với vai trò Member active: từ khóa tìm kiếm chứa ký tự đặc biệt & XSS sentinel. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Thiết lập phiên Member active (Bearer JWT MEMBER còn hạn; không gửi includePreviews; mở khóa toàn bộ bài Members).<br>2. Mở /recipes và thực hiện: từ khóa tìm kiếm chứa ký tự đặc biệt & XSS sentinel.<br>3. Kiểm tra query params/headers, DOM thẻ công thức và trạng thái loading/empty/error. |
| 7 | **Dữ liệu để kiểm thử** | actor=Member active; isAuthenticated=True; searchTerm='<script>alert(1)</script> & %20' |
| 8 | **Kết quả mong đợi** | URL encode an toàn; không thực thi script trong EmptyState hay thẻ kết quả. Request đính kèm Authorization Bearer của Member active và KHÔNG gửi includePreviews. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RecipesPage.jsx, RecipeDetailPage.jsx, contentPreview.js, recipeVideo.js, safeUrl.js. |

### 47. UI-RECIPES-0047 — /recipes [Member active] — chuyển tab từ Recipes sang Tips rồi quay lại Recipes trên cùng trang /recipes [UI-RECIPES-0047]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 47 |
| 2 | **ID/Mã kiểm thử** | UI-RECIPES-0047 |
| 3 | **Tên kiểm thử** | /recipes [Member active] — chuyển tab từ Recipes sang Tips rồi quay lại Recipes trên cùng trang /recipes [UI-RECIPES-0047] |
| 4 | **Mô tả kiểm thử** | Kiểm thử danh mục công thức trên RecipesPage.jsx với vai trò Member active: chuyển tab từ Recipes sang Tips rồi quay lại Recipes trên cùng trang /recipes. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Thiết lập phiên Member active (Bearer JWT MEMBER còn hạn; không gửi includePreviews; mở khóa toàn bộ bài Members).<br>2. Mở /recipes và thực hiện: chuyển tab từ Recipes sang Tips rồi quay lại Recipes trên cùng trang /recipes.<br>3. Kiểm tra query params/headers, DOM thẻ công thức và trạng thái loading/empty/error. |
| 7 | **Dữ liệu để kiểm thử** | actor=Member active; isAuthenticated=True; activeTab: recipes -> tips -> recipes |
| 8 | **Kết quả mong đợi** | Số lượng trên nút tab đồng bộ; dữ liệu tab Recipes tải lại đúng bộ lọc. Request đính kèm Authorization Bearer của Member active và KHÔNG gửi includePreviews. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RecipesPage.jsx, RecipeDetailPage.jsx, contentPreview.js, recipeVideo.js, safeUrl.js. |

### 48. UI-RECIPES-0048 — /recipes [Member active] — kiểm toán: điều hướng SPA từ /recipes sang /tips qua Navbar [UI-RECIPES-0048]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 48 |
| 2 | **ID/Mã kiểm thử** | UI-RECIPES-0048 |
| 3 | **Tên kiểm thử** | /recipes [Member active] — kiểm toán: điều hướng SPA từ /recipes sang /tips qua Navbar [UI-RECIPES-0048] |
| 4 | **Mô tả kiểm thử** | Kiểm thử danh mục công thức trên RecipesPage.jsx với vai trò Member active: kiểm toán: điều hướng SPA từ /recipes sang /tips qua Navbar. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Thiết lập phiên Member active (Bearer JWT MEMBER còn hạn; không gửi includePreviews; mở khóa toàn bộ bài Members).<br>2. Mở /recipes và thực hiện: kiểm toán: điều hướng SPA từ /recipes sang /tips qua Navbar.<br>3. Kiểm tra query params/headers, DOM thẻ công thức và trạng thái loading/empty/error. |
| 7 | **Dữ liệu để kiểm thử** | actor=Member active; isAuthenticated=True; Link to='/tips' khi đang đứng ở /recipes |
| 8 | **Kết quả mong đợi** | Kiểm toán Senior QA: RecipesPage L31 dùng useState(initialTab) không có useEffect sync prop initialTab -> kiểm chứng việc chuyển route /recipes <-> /tips. Request đính kèm Authorization Bearer của Member active và KHÔNG gửi includePreviews. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RecipesPage.jsx, RecipeDetailPage.jsx, contentPreview.js, recipeVideo.js, safeUrl.js. |

### 49. UI-RECIPES-0049 — /recipes [Member expired] — tải mặc định trang 1 (All tier, All format) [UI-RECIPES-0049]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 49 |
| 2 | **ID/Mã kiểm thử** | UI-RECIPES-0049 |
| 3 | **Tên kiểm thử** | /recipes [Member expired] — tải mặc định trang 1 (All tier, All format) [UI-RECIPES-0049] |
| 4 | **Mô tả kiểm thử** | Kiểm thử danh mục công thức trên RecipesPage.jsx với vai trò Member expired: tải mặc định trang 1 (All tier, All format). |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Thiết lập phiên Member expired (Bearer JWT MEMBER hết hạn; không gửi includePreviews; server trả bản cắt preview cho bài Paid).<br>2. Mở /recipes và thực hiện: tải mặc định trang 1 (All tier, All format).<br>3. Kiểm tra query params/headers, DOM thẻ công thức và trạng thái loading/empty/error. |
| 7 | **Dữ liệu để kiểm thử** | actor=Member expired; isAuthenticated=True; page=1, pageSize=12 |
| 8 | **Kết quả mong đợi** | Gọi GET /api/recipes và GET /api/recipes/share-counts; hiển thị tối đa 12 thẻ công thức. Request đính kèm Authorization Bearer của Member expired và KHÔNG gửi includePreviews. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RecipesPage.jsx, RecipeDetailPage.jsx, contentPreview.js, recipeVideo.js, safeUrl.js. |

### 50. UI-RECIPES-0050 — /recipes [Member expired] — tìm kiếm từ khóa 'risotto' với debounce 300ms [UI-RECIPES-0050]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 50 |
| 2 | **ID/Mã kiểm thử** | UI-RECIPES-0050 |
| 3 | **Tên kiểm thử** | /recipes [Member expired] — tìm kiếm từ khóa 'risotto' với debounce 300ms [UI-RECIPES-0050] |
| 4 | **Mô tả kiểm thử** | Kiểm thử danh mục công thức trên RecipesPage.jsx với vai trò Member expired: tìm kiếm từ khóa 'risotto' với debounce 300ms. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Thiết lập phiên Member expired (Bearer JWT MEMBER hết hạn; không gửi includePreviews; server trả bản cắt preview cho bài Paid).<br>2. Mở /recipes và thực hiện: tìm kiếm từ khóa 'risotto' với debounce 300ms.<br>3. Kiểm tra query params/headers, DOM thẻ công thức và trạng thái loading/empty/error. |
| 7 | **Dữ liệu để kiểm thử** | actor=Member expired; isAuthenticated=True; search='risotto'; gõ từng ký tự nhanh |
| 8 | **Kết quả mong đợi** | useDebouncedValue chờ 300ms mới gọi GET /api/recipes?search=risotto; không bắn request cho từng ký tự. Request đính kèm Authorization Bearer của Member expired và KHÔNG gửi includePreviews. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RecipesPage.jsx, RecipeDetailPage.jsx, contentPreview.js, recipeVideo.js, safeUrl.js. |

### 51. UI-RECIPES-0051 — /recipes [Member expired] — hủy request chậm bằng AbortController khi gõ từ khóa mới [UI-RECIPES-0051]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 51 |
| 2 | **ID/Mã kiểm thử** | UI-RECIPES-0051 |
| 3 | **Tên kiểm thử** | /recipes [Member expired] — hủy request chậm bằng AbortController khi gõ từ khóa mới [UI-RECIPES-0051] |
| 4 | **Mô tả kiểm thử** | Kiểm thử danh mục công thức trên RecipesPage.jsx với vai trò Member expired: hủy request chậm bằng AbortController khi gõ từ khóa mới. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Thiết lập phiên Member expired (Bearer JWT MEMBER hết hạn; không gửi includePreviews; server trả bản cắt preview cho bài Paid).<br>2. Mở /recipes và thực hiện: hủy request chậm bằng AbortController khi gõ từ khóa mới.<br>3. Kiểm tra query params/headers, DOM thẻ công thức và trạng thái loading/empty/error. |
| 7 | **Dữ liệu để kiểm thử** | actor=Member expired; isAuthenticated=True; Query 1 'pasta' trễ 1000ms -> Query 2 'risotto' nhanh 100ms |
| 8 | **Kết quả mong đợi** | Request 'pasta' bị abort; kết quả cũ KHÔNG ghi đè danh sách 'risotto' mới nhất. Request đính kèm Authorization Bearer của Member expired và KHÔNG gửi includePreviews. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RecipesPage.jsx, RecipeDetailPage.jsx, contentPreview.js, recipeVideo.js, safeUrl.js. |

### 52. UI-RECIPES-0052 — /recipes [Member expired] — lọc Access Tier = Free (isFreeOnly=true) [UI-RECIPES-0052]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 52 |
| 2 | **ID/Mã kiểm thử** | UI-RECIPES-0052 |
| 3 | **Tên kiểm thử** | /recipes [Member expired] — lọc Access Tier = Free (isFreeOnly=true) [UI-RECIPES-0052] |
| 4 | **Mô tả kiểm thử** | Kiểm thử danh mục công thức trên RecipesPage.jsx với vai trò Member expired: lọc Access Tier = Free (isFreeOnly=true). |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Thiết lập phiên Member expired (Bearer JWT MEMBER hết hạn; không gửi includePreviews; server trả bản cắt preview cho bài Paid).<br>2. Mở /recipes và thực hiện: lọc Access Tier = Free (isFreeOnly=true).<br>3. Kiểm tra query params/headers, DOM thẻ công thức và trạng thái loading/empty/error. |
| 7 | **Dữ liệu để kiểm thử** | actor=Member expired; isAuthenticated=True; tierFilter='free' |
| 8 | **Kết quả mong đợi** | Gửi isFreeOnly=true; chỉ hiển thị công thức miễn phí mở hoàn toàn. Request đính kèm Authorization Bearer của Member expired và KHÔNG gửi includePreviews. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RecipesPage.jsx, RecipeDetailPage.jsx, contentPreview.js, recipeVideo.js, safeUrl.js. |

### 53. UI-RECIPES-0053 — /recipes [Member expired] — lọc Access Tier = Members (isFreeOnly=false) [UI-RECIPES-0053]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 53 |
| 2 | **ID/Mã kiểm thử** | UI-RECIPES-0053 |
| 3 | **Tên kiểm thử** | /recipes [Member expired] — lọc Access Tier = Members (isFreeOnly=false) [UI-RECIPES-0053] |
| 4 | **Mô tả kiểm thử** | Kiểm thử danh mục công thức trên RecipesPage.jsx với vai trò Member expired: lọc Access Tier = Members (isFreeOnly=false). |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Thiết lập phiên Member expired (Bearer JWT MEMBER hết hạn; không gửi includePreviews; server trả bản cắt preview cho bài Paid).<br>2. Mở /recipes và thực hiện: lọc Access Tier = Members (isFreeOnly=false).<br>3. Kiểm tra query params/headers, DOM thẻ công thức và trạng thái loading/empty/error. |
| 7 | **Dữ liệu để kiểm thử** | actor=Member expired; isAuthenticated=True; tierFilter='members' |
| 8 | **Kết quả mong đợi** | Gửi isFreeOnly=false; chỉ lọc nhóm công thức Members-only với nhãn quyền tương ứng vai trò hiện tại. Request đính kèm Authorization Bearer của Member expired và KHÔNG gửi includePreviews. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RecipesPage.jsx, RecipeDetailPage.jsx, contentPreview.js, recipeVideo.js, safeUrl.js. |

### 54. UI-RECIPES-0054 — /recipes [Member expired] — lọc Format = ARTICLE [UI-RECIPES-0054]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 54 |
| 2 | **ID/Mã kiểm thử** | UI-RECIPES-0054 |
| 3 | **Tên kiểm thử** | /recipes [Member expired] — lọc Format = ARTICLE [UI-RECIPES-0054] |
| 4 | **Mô tả kiểm thử** | Kiểm thử danh mục công thức trên RecipesPage.jsx với vai trò Member expired: lọc Format = ARTICLE. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Thiết lập phiên Member expired (Bearer JWT MEMBER hết hạn; không gửi includePreviews; server trả bản cắt preview cho bài Paid).<br>2. Mở /recipes và thực hiện: lọc Format = ARTICLE.<br>3. Kiểm tra query params/headers, DOM thẻ công thức và trạng thái loading/empty/error. |
| 7 | **Dữ liệu để kiểm thử** | actor=Member expired; isAuthenticated=True; contentType='ARTICLE' |
| 8 | **Kết quả mong đợi** | Gửi contentType=ARTICLE và lọc client an toàn theo contentType. Request đính kèm Authorization Bearer của Member expired và KHÔNG gửi includePreviews. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RecipesPage.jsx, RecipeDetailPage.jsx, contentPreview.js, recipeVideo.js, safeUrl.js. |

### 55. UI-RECIPES-0055 — /recipes [Member expired] — lọc Format = VIDEO [UI-RECIPES-0055]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 55 |
| 2 | **ID/Mã kiểm thử** | UI-RECIPES-0055 |
| 3 | **Tên kiểm thử** | /recipes [Member expired] — lọc Format = VIDEO [UI-RECIPES-0055] |
| 4 | **Mô tả kiểm thử** | Kiểm thử danh mục công thức trên RecipesPage.jsx với vai trò Member expired: lọc Format = VIDEO. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Thiết lập phiên Member expired (Bearer JWT MEMBER hết hạn; không gửi includePreviews; server trả bản cắt preview cho bài Paid).<br>2. Mở /recipes và thực hiện: lọc Format = VIDEO.<br>3. Kiểm tra query params/headers, DOM thẻ công thức và trạng thái loading/empty/error. |
| 7 | **Dữ liệu để kiểm thử** | actor=Member expired; isAuthenticated=True; contentType='VIDEO' |
| 8 | **Kết quả mong đợi** | Gửi contentType=VIDEO; thẻ công thức hiển thị biểu tượng/nhãn Video. Request đính kèm Authorization Bearer của Member expired và KHÔNG gửi includePreviews. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RecipesPage.jsx, RecipeDetailPage.jsx, contentPreview.js, recipeVideo.js, safeUrl.js. |

### 56. UI-RECIPES-0056 — /recipes [Member expired] — lọc Format = TALKSHOW [UI-RECIPES-0056]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 56 |
| 2 | **ID/Mã kiểm thử** | UI-RECIPES-0056 |
| 3 | **Tên kiểm thử** | /recipes [Member expired] — lọc Format = TALKSHOW [UI-RECIPES-0056] |
| 4 | **Mô tả kiểm thử** | Kiểm thử danh mục công thức trên RecipesPage.jsx với vai trò Member expired: lọc Format = TALKSHOW. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Thiết lập phiên Member expired (Bearer JWT MEMBER hết hạn; không gửi includePreviews; server trả bản cắt preview cho bài Paid).<br>2. Mở /recipes và thực hiện: lọc Format = TALKSHOW.<br>3. Kiểm tra query params/headers, DOM thẻ công thức và trạng thái loading/empty/error. |
| 7 | **Dữ liệu để kiểm thử** | actor=Member expired; isAuthenticated=True; contentType='TALKSHOW' |
| 8 | **Kết quả mong đợi** | Gửi contentType=TALKSHOW; chỉ hiển thị bài Talkshow. Request đính kèm Authorization Bearer của Member expired và KHÔNG gửi includePreviews. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RecipesPage.jsx, RecipeDetailPage.jsx, contentPreview.js, recipeVideo.js, safeUrl.js. |

### 57. UI-RECIPES-0057 — /recipes [Member expired] — lọc Format = LIVESHOW [UI-RECIPES-0057]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 57 |
| 2 | **ID/Mã kiểm thử** | UI-RECIPES-0057 |
| 3 | **Tên kiểm thử** | /recipes [Member expired] — lọc Format = LIVESHOW [UI-RECIPES-0057] |
| 4 | **Mô tả kiểm thử** | Kiểm thử danh mục công thức trên RecipesPage.jsx với vai trò Member expired: lọc Format = LIVESHOW. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Thiết lập phiên Member expired (Bearer JWT MEMBER hết hạn; không gửi includePreviews; server trả bản cắt preview cho bài Paid).<br>2. Mở /recipes và thực hiện: lọc Format = LIVESHOW.<br>3. Kiểm tra query params/headers, DOM thẻ công thức và trạng thái loading/empty/error. |
| 7 | **Dữ liệu để kiểm thử** | actor=Member expired; isAuthenticated=True; contentType='LIVESHOW' |
| 8 | **Kết quả mong đợi** | Gửi contentType=LIVESHOW; chỉ hiển thị bài Live Show. Request đính kèm Authorization Bearer của Member expired và KHÔNG gửi includePreviews. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RecipesPage.jsx, RecipeDetailPage.jsx, contentPreview.js, recipeVideo.js, safeUrl.js. |

### 58. UI-RECIPES-0058 — /recipes [Member expired] — chọn danh mục trực quan 01 Juices & Nectars [UI-RECIPES-0058]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 58 |
| 2 | **ID/Mã kiểm thử** | UI-RECIPES-0058 |
| 3 | **Tên kiểm thử** | /recipes [Member expired] — chọn danh mục trực quan 01 Juices & Nectars [UI-RECIPES-0058] |
| 4 | **Mô tả kiểm thử** | Kiểm thử danh mục công thức trên RecipesPage.jsx với vai trò Member expired: chọn danh mục trực quan 01 Juices & Nectars. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Thiết lập phiên Member expired (Bearer JWT MEMBER hết hạn; không gửi includePreviews; server trả bản cắt preview cho bài Paid).<br>2. Mở /recipes và thực hiện: chọn danh mục trực quan 01 Juices & Nectars.<br>3. Kiểm tra query params/headers, DOM thẻ công thức và trạng thái loading/empty/error. |
| 7 | **Dữ liệu để kiểm thử** | actor=Member expired; isAuthenticated=True; matchName='juice' |
| 8 | **Kết quả mong đợi** | Gửi categoryId tương ứng; click lại lần 2 để bỏ chọn (toggle null). Request đính kèm Authorization Bearer của Member expired và KHÔNG gửi includePreviews. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RecipesPage.jsx, RecipeDetailPage.jsx, contentPreview.js, recipeVideo.js, safeUrl.js. |

### 59. UI-RECIPES-0059 — /recipes [Member expired] — chọn danh mục trực quan 02 Vegetarian Gastronomy (exclude 'non') [UI-RECIPES-0059]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 59 |
| 2 | **ID/Mã kiểm thử** | UI-RECIPES-0059 |
| 3 | **Tên kiểm thử** | /recipes [Member expired] — chọn danh mục trực quan 02 Vegetarian Gastronomy (exclude 'non') [UI-RECIPES-0059] |
| 4 | **Mô tả kiểm thử** | Kiểm thử danh mục công thức trên RecipesPage.jsx với vai trò Member expired: chọn danh mục trực quan 02 Vegetarian Gastronomy (exclude 'non'). |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Thiết lập phiên Member expired (Bearer JWT MEMBER hết hạn; không gửi includePreviews; server trả bản cắt preview cho bài Paid).<br>2. Mở /recipes và thực hiện: chọn danh mục trực quan 02 Vegetarian Gastronomy (exclude 'non').<br>3. Kiểm tra query params/headers, DOM thẻ công thức và trạng thái loading/empty/error. |
| 7 | **Dữ liệu để kiểm thử** | actor=Member expired; isAuthenticated=True; matchName='vegetarian', excludeName='non' |
| 8 | **Kết quả mong đợi** | Khớp đúng danh mục Vegetarian, KHÔNG khớp nhầm Non-Vegetarian. Request đính kèm Authorization Bearer của Member expired và KHÔNG gửi includePreviews. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RecipesPage.jsx, RecipeDetailPage.jsx, contentPreview.js, recipeVideo.js, safeUrl.js. |

### 60. UI-RECIPES-0060 — /recipes [Member expired] — chọn danh mục trực quan 03 Prime Cuts & Meats [UI-RECIPES-0060]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 60 |
| 2 | **ID/Mã kiểm thử** | UI-RECIPES-0060 |
| 3 | **Tên kiểm thử** | /recipes [Member expired] — chọn danh mục trực quan 03 Prime Cuts & Meats [UI-RECIPES-0060] |
| 4 | **Mô tả kiểm thử** | Kiểm thử danh mục công thức trên RecipesPage.jsx với vai trò Member expired: chọn danh mục trực quan 03 Prime Cuts & Meats. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Thiết lập phiên Member expired (Bearer JWT MEMBER hết hạn; không gửi includePreviews; server trả bản cắt preview cho bài Paid).<br>2. Mở /recipes và thực hiện: chọn danh mục trực quan 03 Prime Cuts & Meats.<br>3. Kiểm tra query params/headers, DOM thẻ công thức và trạng thái loading/empty/error. |
| 7 | **Dữ liệu để kiểm thử** | actor=Member expired; isAuthenticated=True; matchName='non-vegetarian' |
| 8 | **Kết quả mong đợi** | Khớp đúng danh mục Non-Vegetarian và lọc danh sách. Request đính kèm Authorization Bearer của Member expired và KHÔNG gửi includePreviews. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RecipesPage.jsx, RecipeDetailPage.jsx, contentPreview.js, recipeVideo.js, safeUrl.js. |

### 61. UI-RECIPES-0061 — /recipes [Member expired] — chọn danh mục trực quan 04 Artisanal Italian [UI-RECIPES-0061]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 61 |
| 2 | **ID/Mã kiểm thử** | UI-RECIPES-0061 |
| 3 | **Tên kiểm thử** | /recipes [Member expired] — chọn danh mục trực quan 04 Artisanal Italian [UI-RECIPES-0061] |
| 4 | **Mô tả kiểm thử** | Kiểm thử danh mục công thức trên RecipesPage.jsx với vai trò Member expired: chọn danh mục trực quan 04 Artisanal Italian. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Thiết lập phiên Member expired (Bearer JWT MEMBER hết hạn; không gửi includePreviews; server trả bản cắt preview cho bài Paid).<br>2. Mở /recipes và thực hiện: chọn danh mục trực quan 04 Artisanal Italian.<br>3. Kiểm tra query params/headers, DOM thẻ công thức và trạng thái loading/empty/error. |
| 7 | **Dữ liệu để kiểm thử** | actor=Member expired; isAuthenticated=True; matchName='italian' |
| 8 | **Kết quả mong đợi** | Khớp đúng danh mục Italian và lọc danh sách. Request đính kèm Authorization Bearer của Member expired và KHÔNG gửi includePreviews. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RecipesPage.jsx, RecipeDetailPage.jsx, contentPreview.js, recipeVideo.js, safeUrl.js. |

### 62. UI-RECIPES-0062 — /recipes [Member expired] — kết hợp Category + Tier + Format + Search đồng thời [UI-RECIPES-0062]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 62 |
| 2 | **ID/Mã kiểm thử** | UI-RECIPES-0062 |
| 3 | **Tên kiểm thử** | /recipes [Member expired] — kết hợp Category + Tier + Format + Search đồng thời [UI-RECIPES-0062] |
| 4 | **Mô tả kiểm thử** | Kiểm thử danh mục công thức trên RecipesPage.jsx với vai trò Member expired: kết hợp Category + Tier + Format + Search đồng thời. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Thiết lập phiên Member expired (Bearer JWT MEMBER hết hạn; không gửi includePreviews; server trả bản cắt preview cho bài Paid).<br>2. Mở /recipes và thực hiện: kết hợp Category + Tier + Format + Search đồng thời.<br>3. Kiểm tra query params/headers, DOM thẻ công thức và trạng thái loading/empty/error. |
| 7 | **Dữ liệu để kiểm thử** | actor=Member expired; isAuthenticated=True; categoryId=4, isFreeOnly=false, contentType='VIDEO', search='truffle' |
| 8 | **Kết quả mong đợi** | Tất cả query param được gửi đồng thời; danh sách khớp đúng giao điểm điều kiện. Request đính kèm Authorization Bearer của Member expired và KHÔNG gửi includePreviews. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RecipesPage.jsx, RecipeDetailPage.jsx, contentPreview.js, recipeVideo.js, safeUrl.js. |

### 63. UI-RECIPES-0063 — /recipes [Member expired] — kết quả rỗng [] từ API: hiển thị EmptyState và nút xóa bộ lọc [UI-RECIPES-0063]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 63 |
| 2 | **ID/Mã kiểm thử** | UI-RECIPES-0063 |
| 3 | **Tên kiểm thử** | /recipes [Member expired] — kết quả rỗng [] từ API: hiển thị EmptyState và nút xóa bộ lọc [UI-RECIPES-0063] |
| 4 | **Mô tả kiểm thử** | Kiểm thử danh mục công thức trên RecipesPage.jsx với vai trò Member expired: kết quả rỗng [] từ API: hiển thị EmptyState và nút xóa bộ lọc. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Thiết lập phiên Member expired (Bearer JWT MEMBER hết hạn; không gửi includePreviews; server trả bản cắt preview cho bài Paid).<br>2. Mở /recipes và thực hiện: kết quả rỗng [] từ API: hiển thị EmptyState và nút xóa bộ lọc.<br>3. Kiểm tra query params/headers, DOM thẻ công thức và trạng thái loading/empty/error. |
| 7 | **Dữ liệu để kiểm thử** | actor=Member expired; isAuthenticated=True; API 200 items=[] |
| 8 | **Kết quả mong đợi** | Hiển thị EmptyState thân thiện, không trang trắng lỗi layout; bấm Reset trả về danh sách mặc định. Request đính kèm Authorization Bearer của Member expired và KHÔNG gửi includePreviews. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RecipesPage.jsx, RecipeDetailPage.jsx, contentPreview.js, recipeVideo.js, safeUrl.js. |

### 64. UI-RECIPES-0064 — /recipes [Member expired] — phân trang sang trang 2 và cuộn mượt lên #catalog-content-section [UI-RECIPES-0064]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 64 |
| 2 | **ID/Mã kiểm thử** | UI-RECIPES-0064 |
| 3 | **Tên kiểm thử** | /recipes [Member expired] — phân trang sang trang 2 và cuộn mượt lên #catalog-content-section [UI-RECIPES-0064] |
| 4 | **Mô tả kiểm thử** | Kiểm thử danh mục công thức trên RecipesPage.jsx với vai trò Member expired: phân trang sang trang 2 và cuộn mượt lên #catalog-content-section. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Thiết lập phiên Member expired (Bearer JWT MEMBER hết hạn; không gửi includePreviews; server trả bản cắt preview cho bài Paid).<br>2. Mở /recipes và thực hiện: phân trang sang trang 2 và cuộn mượt lên #catalog-content-section.<br>3. Kiểm tra query params/headers, DOM thẻ công thức và trạng thái loading/empty/error. |
| 7 | **Dữ liệu để kiểm thử** | actor=Member expired; isAuthenticated=True; totalCount=30, page=2, pageSize=12 |
| 8 | **Kết quả mong đợi** | Gọi page=2; scrollIntoView({behavior:'smooth'}); không trùng bản ghi giữa trang 1 và trang 2. Request đính kèm Authorization Bearer của Member expired và KHÔNG gửi includePreviews. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RecipesPage.jsx, RecipeDetailPage.jsx, contentPreview.js, recipeVideo.js, safeUrl.js. |

### 65. UI-RECIPES-0065 — /recipes [Member expired] — kẹp trang tự động khi currentPage > maxPage sau khi thu hẹp bộ lọc [UI-RECIPES-0065]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 65 |
| 2 | **ID/Mã kiểm thử** | UI-RECIPES-0065 |
| 3 | **Tên kiểm thử** | /recipes [Member expired] — kẹp trang tự động khi currentPage > maxPage sau khi thu hẹp bộ lọc [UI-RECIPES-0065] |
| 4 | **Mô tả kiểm thử** | Kiểm thử danh mục công thức trên RecipesPage.jsx với vai trò Member expired: kẹp trang tự động khi currentPage > maxPage sau khi thu hẹp bộ lọc. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Thiết lập phiên Member expired (Bearer JWT MEMBER hết hạn; không gửi includePreviews; server trả bản cắt preview cho bài Paid).<br>2. Mở /recipes và thực hiện: kẹp trang tự động khi currentPage > maxPage sau khi thu hẹp bộ lọc.<br>3. Kiểm tra query params/headers, DOM thẻ công thức và trạng thái loading/empty/error. |
| 7 | **Dữ liệu để kiểm thử** | actor=Member expired; isAuthenticated=True; Đang ở page=3 -> lọc chỉ còn 5 bản ghi (maxPage=1) |
| 8 | **Kết quả mong đợi** | RecipesPage L118-122 tự gọi setCurrentPage(1) và tải lại trang 1 hợp lệ. Request đính kèm Authorization Bearer của Member expired và KHÔNG gửi includePreviews. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RecipesPage.jsx, RecipeDetailPage.jsx, contentPreview.js, recipeVideo.js, safeUrl.js. |

### 66. UI-RECIPES-0066 — /recipes [Member expired] — API trả dạng mảng phẳng legacy [] vs dạng phân trang { items, totalCount } [UI-RECIPES-0066]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 66 |
| 2 | **ID/Mã kiểm thử** | UI-RECIPES-0066 |
| 3 | **Tên kiểm thử** | /recipes [Member expired] — API trả dạng mảng phẳng legacy [] vs dạng phân trang { items, totalCount } [UI-RECIPES-0066] |
| 4 | **Mô tả kiểm thử** | Kiểm thử danh mục công thức trên RecipesPage.jsx với vai trò Member expired: API trả dạng mảng phẳng legacy [] vs dạng phân trang { items, totalCount }. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Thiết lập phiên Member expired (Bearer JWT MEMBER hết hạn; không gửi includePreviews; server trả bản cắt preview cho bài Paid).<br>2. Mở /recipes và thực hiện: API trả dạng mảng phẳng legacy [] vs dạng phân trang { items, totalCount }.<br>3. Kiểm tra query params/headers, DOM thẻ công thức và trạng thái loading/empty/error. |
| 7 | **Dữ liệu để kiểm thử** | actor=Member expired; isAuthenticated=True; Response dạng Array vs PagedResult |
| 8 | **Kết quả mong đợi** | Cả hai định dạng đều được parse chính xác, tính totalItems và hiển thị đủ thẻ. Request đính kèm Authorization Bearer của Member expired và KHÔNG gửi includePreviews. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RecipesPage.jsx, RecipeDetailPage.jsx, contentPreview.js, recipeVideo.js, safeUrl.js. |

### 67. UI-RECIPES-0067 — /recipes [Member expired] — API share-counts thất bại/timeout 5000ms nhưng danh sách recipes vẫn hiển thị [UI-RECIPES-0067]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 67 |
| 2 | **ID/Mã kiểm thử** | UI-RECIPES-0067 |
| 3 | **Tên kiểm thử** | /recipes [Member expired] — API share-counts thất bại/timeout 5000ms nhưng danh sách recipes vẫn hiển thị [UI-RECIPES-0067] |
| 4 | **Mô tả kiểm thử** | Kiểm thử danh mục công thức trên RecipesPage.jsx với vai trò Member expired: API share-counts thất bại/timeout 5000ms nhưng danh sách recipes vẫn hiển thị. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Thiết lập phiên Member expired (Bearer JWT MEMBER hết hạn; không gửi includePreviews; server trả bản cắt preview cho bài Paid).<br>2. Mở /recipes và thực hiện: API share-counts thất bại/timeout 5000ms nhưng danh sách recipes vẫn hiển thị.<br>3. Kiểm tra query params/headers, DOM thẻ công thức và trạng thái loading/empty/error. |
| 7 | **Dữ liệu để kiểm thử** | actor=Member expired; isAuthenticated=True; GET /recipes 200; GET /recipes/share-counts 503 |
| 8 | **Kết quả mong đợi** | withCommunityShareCounts dùng Promise.allSettled nên lỗi share-counts KHÔNG làm sập trang công thức. Request đính kèm Authorization Bearer của Member expired và KHÔNG gửi includePreviews. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RecipesPage.jsx, RecipeDetailPage.jsx, contentPreview.js, recipeVideo.js, safeUrl.js. |

### 68. UI-RECIPES-0068 — /recipes [Member expired] — API GET /api/recipes lỗi 500 / Network Offline và bấm nút Retry [UI-RECIPES-0068]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 68 |
| 2 | **ID/Mã kiểm thử** | UI-RECIPES-0068 |
| 3 | **Tên kiểm thử** | /recipes [Member expired] — API GET /api/recipes lỗi 500 / Network Offline và bấm nút Retry [UI-RECIPES-0068] |
| 4 | **Mô tả kiểm thử** | Kiểm thử danh mục công thức trên RecipesPage.jsx với vai trò Member expired: API GET /api/recipes lỗi 500 / Network Offline và bấm nút Retry. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Thiết lập phiên Member expired (Bearer JWT MEMBER hết hạn; không gửi includePreviews; server trả bản cắt preview cho bài Paid).<br>2. Mở /recipes và thực hiện: API GET /api/recipes lỗi 500 / Network Offline và bấm nút Retry.<br>3. Kiểm tra query params/headers, DOM thẻ công thức và trạng thái loading/empty/error. |
| 7 | **Dữ liệu để kiểm thử** | actor=Member expired; isAuthenticated=True; GET /recipes -> 500 -> Retry -> 200 |
| 8 | **Kết quả mong đợi** | Hiển thị thông báo lỗi 'The culinary library could not be loaded...' kèm nút thử lại; bấm Retry tăng retryKey và tải thành công. Request đính kèm Authorization Bearer của Member expired và KHÔNG gửi includePreviews. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RecipesPage.jsx, RecipeDetailPage.jsx, contentPreview.js, recipeVideo.js, safeUrl.js. |

### 69. UI-RECIPES-0069 — /recipes [Member expired] — từ khóa tìm kiếm có khoảng trắng thừa hai đầu ('   risotto   ') [UI-RECIPES-0069]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 69 |
| 2 | **ID/Mã kiểm thử** | UI-RECIPES-0069 |
| 3 | **Tên kiểm thử** | /recipes [Member expired] — từ khóa tìm kiếm có khoảng trắng thừa hai đầu ('   risotto   ') [UI-RECIPES-0069] |
| 4 | **Mô tả kiểm thử** | Kiểm thử danh mục công thức trên RecipesPage.jsx với vai trò Member expired: từ khóa tìm kiếm có khoảng trắng thừa hai đầu ('   risotto   '). |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Thiết lập phiên Member expired (Bearer JWT MEMBER hết hạn; không gửi includePreviews; server trả bản cắt preview cho bài Paid).<br>2. Mở /recipes và thực hiện: từ khóa tìm kiếm có khoảng trắng thừa hai đầu ('   risotto   ').<br>3. Kiểm tra query params/headers, DOM thẻ công thức và trạng thái loading/empty/error. |
| 7 | **Dữ liệu để kiểm thử** | actor=Member expired; isAuthenticated=True; searchTerm='   risotto   ' |
| 8 | **Kết quả mong đợi** | useDebouncedValue nhận searchTerm.trim() -> chỉ gửi search='risotto'. Request đính kèm Authorization Bearer của Member expired và KHÔNG gửi includePreviews. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RecipesPage.jsx, RecipeDetailPage.jsx, contentPreview.js, recipeVideo.js, safeUrl.js. |

### 70. UI-RECIPES-0070 — /recipes [Member expired] — từ khóa tìm kiếm chứa ký tự đặc biệt & XSS sentinel [UI-RECIPES-0070]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 70 |
| 2 | **ID/Mã kiểm thử** | UI-RECIPES-0070 |
| 3 | **Tên kiểm thử** | /recipes [Member expired] — từ khóa tìm kiếm chứa ký tự đặc biệt & XSS sentinel [UI-RECIPES-0070] |
| 4 | **Mô tả kiểm thử** | Kiểm thử danh mục công thức trên RecipesPage.jsx với vai trò Member expired: từ khóa tìm kiếm chứa ký tự đặc biệt & XSS sentinel. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Thiết lập phiên Member expired (Bearer JWT MEMBER hết hạn; không gửi includePreviews; server trả bản cắt preview cho bài Paid).<br>2. Mở /recipes và thực hiện: từ khóa tìm kiếm chứa ký tự đặc biệt & XSS sentinel.<br>3. Kiểm tra query params/headers, DOM thẻ công thức và trạng thái loading/empty/error. |
| 7 | **Dữ liệu để kiểm thử** | actor=Member expired; isAuthenticated=True; searchTerm='<script>alert(1)</script> & %20' |
| 8 | **Kết quả mong đợi** | URL encode an toàn; không thực thi script trong EmptyState hay thẻ kết quả. Request đính kèm Authorization Bearer của Member expired và KHÔNG gửi includePreviews. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RecipesPage.jsx, RecipeDetailPage.jsx, contentPreview.js, recipeVideo.js, safeUrl.js. |

### 71. UI-RECIPES-0071 — /recipes [Member expired] — chuyển tab từ Recipes sang Tips rồi quay lại Recipes trên cùng trang /recipes [UI-RECIPES-0071]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 71 |
| 2 | **ID/Mã kiểm thử** | UI-RECIPES-0071 |
| 3 | **Tên kiểm thử** | /recipes [Member expired] — chuyển tab từ Recipes sang Tips rồi quay lại Recipes trên cùng trang /recipes [UI-RECIPES-0071] |
| 4 | **Mô tả kiểm thử** | Kiểm thử danh mục công thức trên RecipesPage.jsx với vai trò Member expired: chuyển tab từ Recipes sang Tips rồi quay lại Recipes trên cùng trang /recipes. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Thiết lập phiên Member expired (Bearer JWT MEMBER hết hạn; không gửi includePreviews; server trả bản cắt preview cho bài Paid).<br>2. Mở /recipes và thực hiện: chuyển tab từ Recipes sang Tips rồi quay lại Recipes trên cùng trang /recipes.<br>3. Kiểm tra query params/headers, DOM thẻ công thức và trạng thái loading/empty/error. |
| 7 | **Dữ liệu để kiểm thử** | actor=Member expired; isAuthenticated=True; activeTab: recipes -> tips -> recipes |
| 8 | **Kết quả mong đợi** | Số lượng trên nút tab đồng bộ; dữ liệu tab Recipes tải lại đúng bộ lọc. Request đính kèm Authorization Bearer của Member expired và KHÔNG gửi includePreviews. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RecipesPage.jsx, RecipeDetailPage.jsx, contentPreview.js, recipeVideo.js, safeUrl.js. |

### 72. UI-RECIPES-0072 — /recipes [Member expired] — kiểm toán: điều hướng SPA từ /recipes sang /tips qua Navbar [UI-RECIPES-0072]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 72 |
| 2 | **ID/Mã kiểm thử** | UI-RECIPES-0072 |
| 3 | **Tên kiểm thử** | /recipes [Member expired] — kiểm toán: điều hướng SPA từ /recipes sang /tips qua Navbar [UI-RECIPES-0072] |
| 4 | **Mô tả kiểm thử** | Kiểm thử danh mục công thức trên RecipesPage.jsx với vai trò Member expired: kiểm toán: điều hướng SPA từ /recipes sang /tips qua Navbar. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Thiết lập phiên Member expired (Bearer JWT MEMBER hết hạn; không gửi includePreviews; server trả bản cắt preview cho bài Paid).<br>2. Mở /recipes và thực hiện: kiểm toán: điều hướng SPA từ /recipes sang /tips qua Navbar.<br>3. Kiểm tra query params/headers, DOM thẻ công thức và trạng thái loading/empty/error. |
| 7 | **Dữ liệu để kiểm thử** | actor=Member expired; isAuthenticated=True; Link to='/tips' khi đang đứng ở /recipes |
| 8 | **Kết quả mong đợi** | Kiểm toán Senior QA: RecipesPage L31 dùng useState(initialTab) không có useEffect sync prop initialTab -> kiểm chứng việc chuyển route /recipes <-> /tips. Request đính kèm Authorization Bearer của Member expired và KHÔNG gửi includePreviews. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RecipesPage.jsx, RecipeDetailPage.jsx, contentPreview.js, recipeVideo.js, safeUrl.js. |

### 73. UI-RECIPES-0073 — /recipes [Chef] — tải mặc định trang 1 (All tier, All format) [UI-RECIPES-0073]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 73 |
| 2 | **ID/Mã kiểm thử** | UI-RECIPES-0073 |
| 3 | **Tên kiểm thử** | /recipes [Chef] — tải mặc định trang 1 (All tier, All format) [UI-RECIPES-0073] |
| 4 | **Mô tả kiểm thử** | Kiểm thử danh mục công thức trên RecipesPage.jsx với vai trò Chef: tải mặc định trang 1 (All tier, All format). |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Thiết lập phiên Chef (Bearer JWT CHEF; không gửi includePreviews; đọc đầy đủ mọi bài Free & Paid).<br>2. Mở /recipes và thực hiện: tải mặc định trang 1 (All tier, All format).<br>3. Kiểm tra query params/headers, DOM thẻ công thức và trạng thái loading/empty/error. |
| 7 | **Dữ liệu để kiểm thử** | actor=Chef; isAuthenticated=True; page=1, pageSize=12 |
| 8 | **Kết quả mong đợi** | Gọi GET /api/recipes và GET /api/recipes/share-counts; hiển thị tối đa 12 thẻ công thức. Request đính kèm Authorization Bearer của Chef và KHÔNG gửi includePreviews. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RecipesPage.jsx, RecipeDetailPage.jsx, contentPreview.js, recipeVideo.js, safeUrl.js. |

### 74. UI-RECIPES-0074 — /recipes [Chef] — tìm kiếm từ khóa 'risotto' với debounce 300ms [UI-RECIPES-0074]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 74 |
| 2 | **ID/Mã kiểm thử** | UI-RECIPES-0074 |
| 3 | **Tên kiểm thử** | /recipes [Chef] — tìm kiếm từ khóa 'risotto' với debounce 300ms [UI-RECIPES-0074] |
| 4 | **Mô tả kiểm thử** | Kiểm thử danh mục công thức trên RecipesPage.jsx với vai trò Chef: tìm kiếm từ khóa 'risotto' với debounce 300ms. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Thiết lập phiên Chef (Bearer JWT CHEF; không gửi includePreviews; đọc đầy đủ mọi bài Free & Paid).<br>2. Mở /recipes và thực hiện: tìm kiếm từ khóa 'risotto' với debounce 300ms.<br>3. Kiểm tra query params/headers, DOM thẻ công thức và trạng thái loading/empty/error. |
| 7 | **Dữ liệu để kiểm thử** | actor=Chef; isAuthenticated=True; search='risotto'; gõ từng ký tự nhanh |
| 8 | **Kết quả mong đợi** | useDebouncedValue chờ 300ms mới gọi GET /api/recipes?search=risotto; không bắn request cho từng ký tự. Request đính kèm Authorization Bearer của Chef và KHÔNG gửi includePreviews. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RecipesPage.jsx, RecipeDetailPage.jsx, contentPreview.js, recipeVideo.js, safeUrl.js. |

### 75. UI-RECIPES-0075 — /recipes [Chef] — hủy request chậm bằng AbortController khi gõ từ khóa mới [UI-RECIPES-0075]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 75 |
| 2 | **ID/Mã kiểm thử** | UI-RECIPES-0075 |
| 3 | **Tên kiểm thử** | /recipes [Chef] — hủy request chậm bằng AbortController khi gõ từ khóa mới [UI-RECIPES-0075] |
| 4 | **Mô tả kiểm thử** | Kiểm thử danh mục công thức trên RecipesPage.jsx với vai trò Chef: hủy request chậm bằng AbortController khi gõ từ khóa mới. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Thiết lập phiên Chef (Bearer JWT CHEF; không gửi includePreviews; đọc đầy đủ mọi bài Free & Paid).<br>2. Mở /recipes và thực hiện: hủy request chậm bằng AbortController khi gõ từ khóa mới.<br>3. Kiểm tra query params/headers, DOM thẻ công thức và trạng thái loading/empty/error. |
| 7 | **Dữ liệu để kiểm thử** | actor=Chef; isAuthenticated=True; Query 1 'pasta' trễ 1000ms -> Query 2 'risotto' nhanh 100ms |
| 8 | **Kết quả mong đợi** | Request 'pasta' bị abort; kết quả cũ KHÔNG ghi đè danh sách 'risotto' mới nhất. Request đính kèm Authorization Bearer của Chef và KHÔNG gửi includePreviews. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RecipesPage.jsx, RecipeDetailPage.jsx, contentPreview.js, recipeVideo.js, safeUrl.js. |

### 76. UI-RECIPES-0076 — /recipes [Chef] — lọc Access Tier = Free (isFreeOnly=true) [UI-RECIPES-0076]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 76 |
| 2 | **ID/Mã kiểm thử** | UI-RECIPES-0076 |
| 3 | **Tên kiểm thử** | /recipes [Chef] — lọc Access Tier = Free (isFreeOnly=true) [UI-RECIPES-0076] |
| 4 | **Mô tả kiểm thử** | Kiểm thử danh mục công thức trên RecipesPage.jsx với vai trò Chef: lọc Access Tier = Free (isFreeOnly=true). |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Thiết lập phiên Chef (Bearer JWT CHEF; không gửi includePreviews; đọc đầy đủ mọi bài Free & Paid).<br>2. Mở /recipes và thực hiện: lọc Access Tier = Free (isFreeOnly=true).<br>3. Kiểm tra query params/headers, DOM thẻ công thức và trạng thái loading/empty/error. |
| 7 | **Dữ liệu để kiểm thử** | actor=Chef; isAuthenticated=True; tierFilter='free' |
| 8 | **Kết quả mong đợi** | Gửi isFreeOnly=true; chỉ hiển thị công thức miễn phí mở hoàn toàn. Request đính kèm Authorization Bearer của Chef và KHÔNG gửi includePreviews. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RecipesPage.jsx, RecipeDetailPage.jsx, contentPreview.js, recipeVideo.js, safeUrl.js. |

### 77. UI-RECIPES-0077 — /recipes [Chef] — lọc Access Tier = Members (isFreeOnly=false) [UI-RECIPES-0077]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 77 |
| 2 | **ID/Mã kiểm thử** | UI-RECIPES-0077 |
| 3 | **Tên kiểm thử** | /recipes [Chef] — lọc Access Tier = Members (isFreeOnly=false) [UI-RECIPES-0077] |
| 4 | **Mô tả kiểm thử** | Kiểm thử danh mục công thức trên RecipesPage.jsx với vai trò Chef: lọc Access Tier = Members (isFreeOnly=false). |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Thiết lập phiên Chef (Bearer JWT CHEF; không gửi includePreviews; đọc đầy đủ mọi bài Free & Paid).<br>2. Mở /recipes và thực hiện: lọc Access Tier = Members (isFreeOnly=false).<br>3. Kiểm tra query params/headers, DOM thẻ công thức và trạng thái loading/empty/error. |
| 7 | **Dữ liệu để kiểm thử** | actor=Chef; isAuthenticated=True; tierFilter='members' |
| 8 | **Kết quả mong đợi** | Gửi isFreeOnly=false; chỉ lọc nhóm công thức Members-only với nhãn quyền tương ứng vai trò hiện tại. Request đính kèm Authorization Bearer của Chef và KHÔNG gửi includePreviews. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RecipesPage.jsx, RecipeDetailPage.jsx, contentPreview.js, recipeVideo.js, safeUrl.js. |

### 78. UI-RECIPES-0078 — /recipes [Chef] — lọc Format = ARTICLE [UI-RECIPES-0078]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 78 |
| 2 | **ID/Mã kiểm thử** | UI-RECIPES-0078 |
| 3 | **Tên kiểm thử** | /recipes [Chef] — lọc Format = ARTICLE [UI-RECIPES-0078] |
| 4 | **Mô tả kiểm thử** | Kiểm thử danh mục công thức trên RecipesPage.jsx với vai trò Chef: lọc Format = ARTICLE. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Thiết lập phiên Chef (Bearer JWT CHEF; không gửi includePreviews; đọc đầy đủ mọi bài Free & Paid).<br>2. Mở /recipes và thực hiện: lọc Format = ARTICLE.<br>3. Kiểm tra query params/headers, DOM thẻ công thức và trạng thái loading/empty/error. |
| 7 | **Dữ liệu để kiểm thử** | actor=Chef; isAuthenticated=True; contentType='ARTICLE' |
| 8 | **Kết quả mong đợi** | Gửi contentType=ARTICLE và lọc client an toàn theo contentType. Request đính kèm Authorization Bearer của Chef và KHÔNG gửi includePreviews. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RecipesPage.jsx, RecipeDetailPage.jsx, contentPreview.js, recipeVideo.js, safeUrl.js. |

### 79. UI-RECIPES-0079 — /recipes [Chef] — lọc Format = VIDEO [UI-RECIPES-0079]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 79 |
| 2 | **ID/Mã kiểm thử** | UI-RECIPES-0079 |
| 3 | **Tên kiểm thử** | /recipes [Chef] — lọc Format = VIDEO [UI-RECIPES-0079] |
| 4 | **Mô tả kiểm thử** | Kiểm thử danh mục công thức trên RecipesPage.jsx với vai trò Chef: lọc Format = VIDEO. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Thiết lập phiên Chef (Bearer JWT CHEF; không gửi includePreviews; đọc đầy đủ mọi bài Free & Paid).<br>2. Mở /recipes và thực hiện: lọc Format = VIDEO.<br>3. Kiểm tra query params/headers, DOM thẻ công thức và trạng thái loading/empty/error. |
| 7 | **Dữ liệu để kiểm thử** | actor=Chef; isAuthenticated=True; contentType='VIDEO' |
| 8 | **Kết quả mong đợi** | Gửi contentType=VIDEO; thẻ công thức hiển thị biểu tượng/nhãn Video. Request đính kèm Authorization Bearer của Chef và KHÔNG gửi includePreviews. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RecipesPage.jsx, RecipeDetailPage.jsx, contentPreview.js, recipeVideo.js, safeUrl.js. |

### 80. UI-RECIPES-0080 — /recipes [Chef] — lọc Format = TALKSHOW [UI-RECIPES-0080]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 80 |
| 2 | **ID/Mã kiểm thử** | UI-RECIPES-0080 |
| 3 | **Tên kiểm thử** | /recipes [Chef] — lọc Format = TALKSHOW [UI-RECIPES-0080] |
| 4 | **Mô tả kiểm thử** | Kiểm thử danh mục công thức trên RecipesPage.jsx với vai trò Chef: lọc Format = TALKSHOW. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Thiết lập phiên Chef (Bearer JWT CHEF; không gửi includePreviews; đọc đầy đủ mọi bài Free & Paid).<br>2. Mở /recipes và thực hiện: lọc Format = TALKSHOW.<br>3. Kiểm tra query params/headers, DOM thẻ công thức và trạng thái loading/empty/error. |
| 7 | **Dữ liệu để kiểm thử** | actor=Chef; isAuthenticated=True; contentType='TALKSHOW' |
| 8 | **Kết quả mong đợi** | Gửi contentType=TALKSHOW; chỉ hiển thị bài Talkshow. Request đính kèm Authorization Bearer của Chef và KHÔNG gửi includePreviews. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RecipesPage.jsx, RecipeDetailPage.jsx, contentPreview.js, recipeVideo.js, safeUrl.js. |

### 81. UI-RECIPES-0081 — /recipes [Chef] — lọc Format = LIVESHOW [UI-RECIPES-0081]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 81 |
| 2 | **ID/Mã kiểm thử** | UI-RECIPES-0081 |
| 3 | **Tên kiểm thử** | /recipes [Chef] — lọc Format = LIVESHOW [UI-RECIPES-0081] |
| 4 | **Mô tả kiểm thử** | Kiểm thử danh mục công thức trên RecipesPage.jsx với vai trò Chef: lọc Format = LIVESHOW. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Thiết lập phiên Chef (Bearer JWT CHEF; không gửi includePreviews; đọc đầy đủ mọi bài Free & Paid).<br>2. Mở /recipes và thực hiện: lọc Format = LIVESHOW.<br>3. Kiểm tra query params/headers, DOM thẻ công thức và trạng thái loading/empty/error. |
| 7 | **Dữ liệu để kiểm thử** | actor=Chef; isAuthenticated=True; contentType='LIVESHOW' |
| 8 | **Kết quả mong đợi** | Gửi contentType=LIVESHOW; chỉ hiển thị bài Live Show. Request đính kèm Authorization Bearer của Chef và KHÔNG gửi includePreviews. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RecipesPage.jsx, RecipeDetailPage.jsx, contentPreview.js, recipeVideo.js, safeUrl.js. |

### 82. UI-RECIPES-0082 — /recipes [Chef] — chọn danh mục trực quan 01 Juices & Nectars [UI-RECIPES-0082]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 82 |
| 2 | **ID/Mã kiểm thử** | UI-RECIPES-0082 |
| 3 | **Tên kiểm thử** | /recipes [Chef] — chọn danh mục trực quan 01 Juices & Nectars [UI-RECIPES-0082] |
| 4 | **Mô tả kiểm thử** | Kiểm thử danh mục công thức trên RecipesPage.jsx với vai trò Chef: chọn danh mục trực quan 01 Juices & Nectars. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Thiết lập phiên Chef (Bearer JWT CHEF; không gửi includePreviews; đọc đầy đủ mọi bài Free & Paid).<br>2. Mở /recipes và thực hiện: chọn danh mục trực quan 01 Juices & Nectars.<br>3. Kiểm tra query params/headers, DOM thẻ công thức và trạng thái loading/empty/error. |
| 7 | **Dữ liệu để kiểm thử** | actor=Chef; isAuthenticated=True; matchName='juice' |
| 8 | **Kết quả mong đợi** | Gửi categoryId tương ứng; click lại lần 2 để bỏ chọn (toggle null). Request đính kèm Authorization Bearer của Chef và KHÔNG gửi includePreviews. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RecipesPage.jsx, RecipeDetailPage.jsx, contentPreview.js, recipeVideo.js, safeUrl.js. |

### 83. UI-RECIPES-0083 — /recipes [Chef] — chọn danh mục trực quan 02 Vegetarian Gastronomy (exclude 'non') [UI-RECIPES-0083]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 83 |
| 2 | **ID/Mã kiểm thử** | UI-RECIPES-0083 |
| 3 | **Tên kiểm thử** | /recipes [Chef] — chọn danh mục trực quan 02 Vegetarian Gastronomy (exclude 'non') [UI-RECIPES-0083] |
| 4 | **Mô tả kiểm thử** | Kiểm thử danh mục công thức trên RecipesPage.jsx với vai trò Chef: chọn danh mục trực quan 02 Vegetarian Gastronomy (exclude 'non'). |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Thiết lập phiên Chef (Bearer JWT CHEF; không gửi includePreviews; đọc đầy đủ mọi bài Free & Paid).<br>2. Mở /recipes và thực hiện: chọn danh mục trực quan 02 Vegetarian Gastronomy (exclude 'non').<br>3. Kiểm tra query params/headers, DOM thẻ công thức và trạng thái loading/empty/error. |
| 7 | **Dữ liệu để kiểm thử** | actor=Chef; isAuthenticated=True; matchName='vegetarian', excludeName='non' |
| 8 | **Kết quả mong đợi** | Khớp đúng danh mục Vegetarian, KHÔNG khớp nhầm Non-Vegetarian. Request đính kèm Authorization Bearer của Chef và KHÔNG gửi includePreviews. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RecipesPage.jsx, RecipeDetailPage.jsx, contentPreview.js, recipeVideo.js, safeUrl.js. |

### 84. UI-RECIPES-0084 — /recipes [Chef] — chọn danh mục trực quan 03 Prime Cuts & Meats [UI-RECIPES-0084]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 84 |
| 2 | **ID/Mã kiểm thử** | UI-RECIPES-0084 |
| 3 | **Tên kiểm thử** | /recipes [Chef] — chọn danh mục trực quan 03 Prime Cuts & Meats [UI-RECIPES-0084] |
| 4 | **Mô tả kiểm thử** | Kiểm thử danh mục công thức trên RecipesPage.jsx với vai trò Chef: chọn danh mục trực quan 03 Prime Cuts & Meats. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Thiết lập phiên Chef (Bearer JWT CHEF; không gửi includePreviews; đọc đầy đủ mọi bài Free & Paid).<br>2. Mở /recipes và thực hiện: chọn danh mục trực quan 03 Prime Cuts & Meats.<br>3. Kiểm tra query params/headers, DOM thẻ công thức và trạng thái loading/empty/error. |
| 7 | **Dữ liệu để kiểm thử** | actor=Chef; isAuthenticated=True; matchName='non-vegetarian' |
| 8 | **Kết quả mong đợi** | Khớp đúng danh mục Non-Vegetarian và lọc danh sách. Request đính kèm Authorization Bearer của Chef và KHÔNG gửi includePreviews. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RecipesPage.jsx, RecipeDetailPage.jsx, contentPreview.js, recipeVideo.js, safeUrl.js. |

### 85. UI-RECIPES-0085 — /recipes [Chef] — chọn danh mục trực quan 04 Artisanal Italian [UI-RECIPES-0085]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 85 |
| 2 | **ID/Mã kiểm thử** | UI-RECIPES-0085 |
| 3 | **Tên kiểm thử** | /recipes [Chef] — chọn danh mục trực quan 04 Artisanal Italian [UI-RECIPES-0085] |
| 4 | **Mô tả kiểm thử** | Kiểm thử danh mục công thức trên RecipesPage.jsx với vai trò Chef: chọn danh mục trực quan 04 Artisanal Italian. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Thiết lập phiên Chef (Bearer JWT CHEF; không gửi includePreviews; đọc đầy đủ mọi bài Free & Paid).<br>2. Mở /recipes và thực hiện: chọn danh mục trực quan 04 Artisanal Italian.<br>3. Kiểm tra query params/headers, DOM thẻ công thức và trạng thái loading/empty/error. |
| 7 | **Dữ liệu để kiểm thử** | actor=Chef; isAuthenticated=True; matchName='italian' |
| 8 | **Kết quả mong đợi** | Khớp đúng danh mục Italian và lọc danh sách. Request đính kèm Authorization Bearer của Chef và KHÔNG gửi includePreviews. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RecipesPage.jsx, RecipeDetailPage.jsx, contentPreview.js, recipeVideo.js, safeUrl.js. |

### 86. UI-RECIPES-0086 — /recipes [Chef] — kết hợp Category + Tier + Format + Search đồng thời [UI-RECIPES-0086]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 86 |
| 2 | **ID/Mã kiểm thử** | UI-RECIPES-0086 |
| 3 | **Tên kiểm thử** | /recipes [Chef] — kết hợp Category + Tier + Format + Search đồng thời [UI-RECIPES-0086] |
| 4 | **Mô tả kiểm thử** | Kiểm thử danh mục công thức trên RecipesPage.jsx với vai trò Chef: kết hợp Category + Tier + Format + Search đồng thời. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Thiết lập phiên Chef (Bearer JWT CHEF; không gửi includePreviews; đọc đầy đủ mọi bài Free & Paid).<br>2. Mở /recipes và thực hiện: kết hợp Category + Tier + Format + Search đồng thời.<br>3. Kiểm tra query params/headers, DOM thẻ công thức và trạng thái loading/empty/error. |
| 7 | **Dữ liệu để kiểm thử** | actor=Chef; isAuthenticated=True; categoryId=4, isFreeOnly=false, contentType='VIDEO', search='truffle' |
| 8 | **Kết quả mong đợi** | Tất cả query param được gửi đồng thời; danh sách khớp đúng giao điểm điều kiện. Request đính kèm Authorization Bearer của Chef và KHÔNG gửi includePreviews. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RecipesPage.jsx, RecipeDetailPage.jsx, contentPreview.js, recipeVideo.js, safeUrl.js. |

### 87. UI-RECIPES-0087 — /recipes [Chef] — kết quả rỗng [] từ API: hiển thị EmptyState và nút xóa bộ lọc [UI-RECIPES-0087]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 87 |
| 2 | **ID/Mã kiểm thử** | UI-RECIPES-0087 |
| 3 | **Tên kiểm thử** | /recipes [Chef] — kết quả rỗng [] từ API: hiển thị EmptyState và nút xóa bộ lọc [UI-RECIPES-0087] |
| 4 | **Mô tả kiểm thử** | Kiểm thử danh mục công thức trên RecipesPage.jsx với vai trò Chef: kết quả rỗng [] từ API: hiển thị EmptyState và nút xóa bộ lọc. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Thiết lập phiên Chef (Bearer JWT CHEF; không gửi includePreviews; đọc đầy đủ mọi bài Free & Paid).<br>2. Mở /recipes và thực hiện: kết quả rỗng [] từ API: hiển thị EmptyState và nút xóa bộ lọc.<br>3. Kiểm tra query params/headers, DOM thẻ công thức và trạng thái loading/empty/error. |
| 7 | **Dữ liệu để kiểm thử** | actor=Chef; isAuthenticated=True; API 200 items=[] |
| 8 | **Kết quả mong đợi** | Hiển thị EmptyState thân thiện, không trang trắng lỗi layout; bấm Reset trả về danh sách mặc định. Request đính kèm Authorization Bearer của Chef và KHÔNG gửi includePreviews. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RecipesPage.jsx, RecipeDetailPage.jsx, contentPreview.js, recipeVideo.js, safeUrl.js. |

### 88. UI-RECIPES-0088 — /recipes [Chef] — phân trang sang trang 2 và cuộn mượt lên #catalog-content-section [UI-RECIPES-0088]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 88 |
| 2 | **ID/Mã kiểm thử** | UI-RECIPES-0088 |
| 3 | **Tên kiểm thử** | /recipes [Chef] — phân trang sang trang 2 và cuộn mượt lên #catalog-content-section [UI-RECIPES-0088] |
| 4 | **Mô tả kiểm thử** | Kiểm thử danh mục công thức trên RecipesPage.jsx với vai trò Chef: phân trang sang trang 2 và cuộn mượt lên #catalog-content-section. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Thiết lập phiên Chef (Bearer JWT CHEF; không gửi includePreviews; đọc đầy đủ mọi bài Free & Paid).<br>2. Mở /recipes và thực hiện: phân trang sang trang 2 và cuộn mượt lên #catalog-content-section.<br>3. Kiểm tra query params/headers, DOM thẻ công thức và trạng thái loading/empty/error. |
| 7 | **Dữ liệu để kiểm thử** | actor=Chef; isAuthenticated=True; totalCount=30, page=2, pageSize=12 |
| 8 | **Kết quả mong đợi** | Gọi page=2; scrollIntoView({behavior:'smooth'}); không trùng bản ghi giữa trang 1 và trang 2. Request đính kèm Authorization Bearer của Chef và KHÔNG gửi includePreviews. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RecipesPage.jsx, RecipeDetailPage.jsx, contentPreview.js, recipeVideo.js, safeUrl.js. |

### 89. UI-RECIPES-0089 — /recipes [Chef] — kẹp trang tự động khi currentPage > maxPage sau khi thu hẹp bộ lọc [UI-RECIPES-0089]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 89 |
| 2 | **ID/Mã kiểm thử** | UI-RECIPES-0089 |
| 3 | **Tên kiểm thử** | /recipes [Chef] — kẹp trang tự động khi currentPage > maxPage sau khi thu hẹp bộ lọc [UI-RECIPES-0089] |
| 4 | **Mô tả kiểm thử** | Kiểm thử danh mục công thức trên RecipesPage.jsx với vai trò Chef: kẹp trang tự động khi currentPage > maxPage sau khi thu hẹp bộ lọc. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Thiết lập phiên Chef (Bearer JWT CHEF; không gửi includePreviews; đọc đầy đủ mọi bài Free & Paid).<br>2. Mở /recipes và thực hiện: kẹp trang tự động khi currentPage > maxPage sau khi thu hẹp bộ lọc.<br>3. Kiểm tra query params/headers, DOM thẻ công thức và trạng thái loading/empty/error. |
| 7 | **Dữ liệu để kiểm thử** | actor=Chef; isAuthenticated=True; Đang ở page=3 -> lọc chỉ còn 5 bản ghi (maxPage=1) |
| 8 | **Kết quả mong đợi** | RecipesPage L118-122 tự gọi setCurrentPage(1) và tải lại trang 1 hợp lệ. Request đính kèm Authorization Bearer của Chef và KHÔNG gửi includePreviews. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RecipesPage.jsx, RecipeDetailPage.jsx, contentPreview.js, recipeVideo.js, safeUrl.js. |

### 90. UI-RECIPES-0090 — /recipes [Chef] — API trả dạng mảng phẳng legacy [] vs dạng phân trang { items, totalCount } [UI-RECIPES-0090]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 90 |
| 2 | **ID/Mã kiểm thử** | UI-RECIPES-0090 |
| 3 | **Tên kiểm thử** | /recipes [Chef] — API trả dạng mảng phẳng legacy [] vs dạng phân trang { items, totalCount } [UI-RECIPES-0090] |
| 4 | **Mô tả kiểm thử** | Kiểm thử danh mục công thức trên RecipesPage.jsx với vai trò Chef: API trả dạng mảng phẳng legacy [] vs dạng phân trang { items, totalCount }. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Thiết lập phiên Chef (Bearer JWT CHEF; không gửi includePreviews; đọc đầy đủ mọi bài Free & Paid).<br>2. Mở /recipes và thực hiện: API trả dạng mảng phẳng legacy [] vs dạng phân trang { items, totalCount }.<br>3. Kiểm tra query params/headers, DOM thẻ công thức và trạng thái loading/empty/error. |
| 7 | **Dữ liệu để kiểm thử** | actor=Chef; isAuthenticated=True; Response dạng Array vs PagedResult |
| 8 | **Kết quả mong đợi** | Cả hai định dạng đều được parse chính xác, tính totalItems và hiển thị đủ thẻ. Request đính kèm Authorization Bearer của Chef và KHÔNG gửi includePreviews. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RecipesPage.jsx, RecipeDetailPage.jsx, contentPreview.js, recipeVideo.js, safeUrl.js. |

### 91. UI-RECIPES-0091 — /recipes [Chef] — API share-counts thất bại/timeout 5000ms nhưng danh sách recipes vẫn hiển thị [UI-RECIPES-0091]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 91 |
| 2 | **ID/Mã kiểm thử** | UI-RECIPES-0091 |
| 3 | **Tên kiểm thử** | /recipes [Chef] — API share-counts thất bại/timeout 5000ms nhưng danh sách recipes vẫn hiển thị [UI-RECIPES-0091] |
| 4 | **Mô tả kiểm thử** | Kiểm thử danh mục công thức trên RecipesPage.jsx với vai trò Chef: API share-counts thất bại/timeout 5000ms nhưng danh sách recipes vẫn hiển thị. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Thiết lập phiên Chef (Bearer JWT CHEF; không gửi includePreviews; đọc đầy đủ mọi bài Free & Paid).<br>2. Mở /recipes và thực hiện: API share-counts thất bại/timeout 5000ms nhưng danh sách recipes vẫn hiển thị.<br>3. Kiểm tra query params/headers, DOM thẻ công thức và trạng thái loading/empty/error. |
| 7 | **Dữ liệu để kiểm thử** | actor=Chef; isAuthenticated=True; GET /recipes 200; GET /recipes/share-counts 503 |
| 8 | **Kết quả mong đợi** | withCommunityShareCounts dùng Promise.allSettled nên lỗi share-counts KHÔNG làm sập trang công thức. Request đính kèm Authorization Bearer của Chef và KHÔNG gửi includePreviews. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RecipesPage.jsx, RecipeDetailPage.jsx, contentPreview.js, recipeVideo.js, safeUrl.js. |

### 92. UI-RECIPES-0092 — /recipes [Chef] — API GET /api/recipes lỗi 500 / Network Offline và bấm nút Retry [UI-RECIPES-0092]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 92 |
| 2 | **ID/Mã kiểm thử** | UI-RECIPES-0092 |
| 3 | **Tên kiểm thử** | /recipes [Chef] — API GET /api/recipes lỗi 500 / Network Offline và bấm nút Retry [UI-RECIPES-0092] |
| 4 | **Mô tả kiểm thử** | Kiểm thử danh mục công thức trên RecipesPage.jsx với vai trò Chef: API GET /api/recipes lỗi 500 / Network Offline và bấm nút Retry. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Thiết lập phiên Chef (Bearer JWT CHEF; không gửi includePreviews; đọc đầy đủ mọi bài Free & Paid).<br>2. Mở /recipes và thực hiện: API GET /api/recipes lỗi 500 / Network Offline và bấm nút Retry.<br>3. Kiểm tra query params/headers, DOM thẻ công thức và trạng thái loading/empty/error. |
| 7 | **Dữ liệu để kiểm thử** | actor=Chef; isAuthenticated=True; GET /recipes -> 500 -> Retry -> 200 |
| 8 | **Kết quả mong đợi** | Hiển thị thông báo lỗi 'The culinary library could not be loaded...' kèm nút thử lại; bấm Retry tăng retryKey và tải thành công. Request đính kèm Authorization Bearer của Chef và KHÔNG gửi includePreviews. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RecipesPage.jsx, RecipeDetailPage.jsx, contentPreview.js, recipeVideo.js, safeUrl.js. |

### 93. UI-RECIPES-0093 — /recipes [Chef] — từ khóa tìm kiếm có khoảng trắng thừa hai đầu ('   risotto   ') [UI-RECIPES-0093]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 93 |
| 2 | **ID/Mã kiểm thử** | UI-RECIPES-0093 |
| 3 | **Tên kiểm thử** | /recipes [Chef] — từ khóa tìm kiếm có khoảng trắng thừa hai đầu ('   risotto   ') [UI-RECIPES-0093] |
| 4 | **Mô tả kiểm thử** | Kiểm thử danh mục công thức trên RecipesPage.jsx với vai trò Chef: từ khóa tìm kiếm có khoảng trắng thừa hai đầu ('   risotto   '). |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Thiết lập phiên Chef (Bearer JWT CHEF; không gửi includePreviews; đọc đầy đủ mọi bài Free & Paid).<br>2. Mở /recipes và thực hiện: từ khóa tìm kiếm có khoảng trắng thừa hai đầu ('   risotto   ').<br>3. Kiểm tra query params/headers, DOM thẻ công thức và trạng thái loading/empty/error. |
| 7 | **Dữ liệu để kiểm thử** | actor=Chef; isAuthenticated=True; searchTerm='   risotto   ' |
| 8 | **Kết quả mong đợi** | useDebouncedValue nhận searchTerm.trim() -> chỉ gửi search='risotto'. Request đính kèm Authorization Bearer của Chef và KHÔNG gửi includePreviews. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RecipesPage.jsx, RecipeDetailPage.jsx, contentPreview.js, recipeVideo.js, safeUrl.js. |

### 94. UI-RECIPES-0094 — /recipes [Chef] — từ khóa tìm kiếm chứa ký tự đặc biệt & XSS sentinel [UI-RECIPES-0094]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 94 |
| 2 | **ID/Mã kiểm thử** | UI-RECIPES-0094 |
| 3 | **Tên kiểm thử** | /recipes [Chef] — từ khóa tìm kiếm chứa ký tự đặc biệt & XSS sentinel [UI-RECIPES-0094] |
| 4 | **Mô tả kiểm thử** | Kiểm thử danh mục công thức trên RecipesPage.jsx với vai trò Chef: từ khóa tìm kiếm chứa ký tự đặc biệt & XSS sentinel. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Thiết lập phiên Chef (Bearer JWT CHEF; không gửi includePreviews; đọc đầy đủ mọi bài Free & Paid).<br>2. Mở /recipes và thực hiện: từ khóa tìm kiếm chứa ký tự đặc biệt & XSS sentinel.<br>3. Kiểm tra query params/headers, DOM thẻ công thức và trạng thái loading/empty/error. |
| 7 | **Dữ liệu để kiểm thử** | actor=Chef; isAuthenticated=True; searchTerm='<script>alert(1)</script> & %20' |
| 8 | **Kết quả mong đợi** | URL encode an toàn; không thực thi script trong EmptyState hay thẻ kết quả. Request đính kèm Authorization Bearer của Chef và KHÔNG gửi includePreviews. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RecipesPage.jsx, RecipeDetailPage.jsx, contentPreview.js, recipeVideo.js, safeUrl.js. |

### 95. UI-RECIPES-0095 — /recipes [Chef] — chuyển tab từ Recipes sang Tips rồi quay lại Recipes trên cùng trang /recipes [UI-RECIPES-0095]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 95 |
| 2 | **ID/Mã kiểm thử** | UI-RECIPES-0095 |
| 3 | **Tên kiểm thử** | /recipes [Chef] — chuyển tab từ Recipes sang Tips rồi quay lại Recipes trên cùng trang /recipes [UI-RECIPES-0095] |
| 4 | **Mô tả kiểm thử** | Kiểm thử danh mục công thức trên RecipesPage.jsx với vai trò Chef: chuyển tab từ Recipes sang Tips rồi quay lại Recipes trên cùng trang /recipes. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Thiết lập phiên Chef (Bearer JWT CHEF; không gửi includePreviews; đọc đầy đủ mọi bài Free & Paid).<br>2. Mở /recipes và thực hiện: chuyển tab từ Recipes sang Tips rồi quay lại Recipes trên cùng trang /recipes.<br>3. Kiểm tra query params/headers, DOM thẻ công thức và trạng thái loading/empty/error. |
| 7 | **Dữ liệu để kiểm thử** | actor=Chef; isAuthenticated=True; activeTab: recipes -> tips -> recipes |
| 8 | **Kết quả mong đợi** | Số lượng trên nút tab đồng bộ; dữ liệu tab Recipes tải lại đúng bộ lọc. Request đính kèm Authorization Bearer của Chef và KHÔNG gửi includePreviews. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RecipesPage.jsx, RecipeDetailPage.jsx, contentPreview.js, recipeVideo.js, safeUrl.js. |

### 96. UI-RECIPES-0096 — /recipes [Chef] — kiểm toán: điều hướng SPA từ /recipes sang /tips qua Navbar [UI-RECIPES-0096]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 96 |
| 2 | **ID/Mã kiểm thử** | UI-RECIPES-0096 |
| 3 | **Tên kiểm thử** | /recipes [Chef] — kiểm toán: điều hướng SPA từ /recipes sang /tips qua Navbar [UI-RECIPES-0096] |
| 4 | **Mô tả kiểm thử** | Kiểm thử danh mục công thức trên RecipesPage.jsx với vai trò Chef: kiểm toán: điều hướng SPA từ /recipes sang /tips qua Navbar. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Thiết lập phiên Chef (Bearer JWT CHEF; không gửi includePreviews; đọc đầy đủ mọi bài Free & Paid).<br>2. Mở /recipes và thực hiện: kiểm toán: điều hướng SPA từ /recipes sang /tips qua Navbar.<br>3. Kiểm tra query params/headers, DOM thẻ công thức và trạng thái loading/empty/error. |
| 7 | **Dữ liệu để kiểm thử** | actor=Chef; isAuthenticated=True; Link to='/tips' khi đang đứng ở /recipes |
| 8 | **Kết quả mong đợi** | Kiểm toán Senior QA: RecipesPage L31 dùng useState(initialTab) không có useEffect sync prop initialTab -> kiểm chứng việc chuyển route /recipes <-> /tips. Request đính kèm Authorization Bearer của Chef và KHÔNG gửi includePreviews. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RecipesPage.jsx, RecipeDetailPage.jsx, contentPreview.js, recipeVideo.js, safeUrl.js. |

### 97. UI-RECIPES-0097 — /recipes [Admin] — tải mặc định trang 1 (All tier, All format) [UI-RECIPES-0097]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 97 |
| 2 | **ID/Mã kiểm thử** | UI-RECIPES-0097 |
| 3 | **Tên kiểm thử** | /recipes [Admin] — tải mặc định trang 1 (All tier, All format) [UI-RECIPES-0097] |
| 4 | **Mô tả kiểm thử** | Kiểm thử danh mục công thức trên RecipesPage.jsx với vai trò Admin: tải mặc định trang 1 (All tier, All format). |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Thiết lập phiên Admin (Bearer JWT ADMIN; không gửi includePreviews; đọc đầy đủ mọi bài Free & Paid).<br>2. Mở /recipes và thực hiện: tải mặc định trang 1 (All tier, All format).<br>3. Kiểm tra query params/headers, DOM thẻ công thức và trạng thái loading/empty/error. |
| 7 | **Dữ liệu để kiểm thử** | actor=Admin; isAuthenticated=True; page=1, pageSize=12 |
| 8 | **Kết quả mong đợi** | Gọi GET /api/recipes và GET /api/recipes/share-counts; hiển thị tối đa 12 thẻ công thức. Request đính kèm Authorization Bearer của Admin và KHÔNG gửi includePreviews. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RecipesPage.jsx, RecipeDetailPage.jsx, contentPreview.js, recipeVideo.js, safeUrl.js. |

### 98. UI-RECIPES-0098 — /recipes [Admin] — tìm kiếm từ khóa 'risotto' với debounce 300ms [UI-RECIPES-0098]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 98 |
| 2 | **ID/Mã kiểm thử** | UI-RECIPES-0098 |
| 3 | **Tên kiểm thử** | /recipes [Admin] — tìm kiếm từ khóa 'risotto' với debounce 300ms [UI-RECIPES-0098] |
| 4 | **Mô tả kiểm thử** | Kiểm thử danh mục công thức trên RecipesPage.jsx với vai trò Admin: tìm kiếm từ khóa 'risotto' với debounce 300ms. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Thiết lập phiên Admin (Bearer JWT ADMIN; không gửi includePreviews; đọc đầy đủ mọi bài Free & Paid).<br>2. Mở /recipes và thực hiện: tìm kiếm từ khóa 'risotto' với debounce 300ms.<br>3. Kiểm tra query params/headers, DOM thẻ công thức và trạng thái loading/empty/error. |
| 7 | **Dữ liệu để kiểm thử** | actor=Admin; isAuthenticated=True; search='risotto'; gõ từng ký tự nhanh |
| 8 | **Kết quả mong đợi** | useDebouncedValue chờ 300ms mới gọi GET /api/recipes?search=risotto; không bắn request cho từng ký tự. Request đính kèm Authorization Bearer của Admin và KHÔNG gửi includePreviews. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RecipesPage.jsx, RecipeDetailPage.jsx, contentPreview.js, recipeVideo.js, safeUrl.js. |

### 99. UI-RECIPES-0099 — /recipes [Admin] — hủy request chậm bằng AbortController khi gõ từ khóa mới [UI-RECIPES-0099]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 99 |
| 2 | **ID/Mã kiểm thử** | UI-RECIPES-0099 |
| 3 | **Tên kiểm thử** | /recipes [Admin] — hủy request chậm bằng AbortController khi gõ từ khóa mới [UI-RECIPES-0099] |
| 4 | **Mô tả kiểm thử** | Kiểm thử danh mục công thức trên RecipesPage.jsx với vai trò Admin: hủy request chậm bằng AbortController khi gõ từ khóa mới. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Thiết lập phiên Admin (Bearer JWT ADMIN; không gửi includePreviews; đọc đầy đủ mọi bài Free & Paid).<br>2. Mở /recipes và thực hiện: hủy request chậm bằng AbortController khi gõ từ khóa mới.<br>3. Kiểm tra query params/headers, DOM thẻ công thức và trạng thái loading/empty/error. |
| 7 | **Dữ liệu để kiểm thử** | actor=Admin; isAuthenticated=True; Query 1 'pasta' trễ 1000ms -> Query 2 'risotto' nhanh 100ms |
| 8 | **Kết quả mong đợi** | Request 'pasta' bị abort; kết quả cũ KHÔNG ghi đè danh sách 'risotto' mới nhất. Request đính kèm Authorization Bearer của Admin và KHÔNG gửi includePreviews. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RecipesPage.jsx, RecipeDetailPage.jsx, contentPreview.js, recipeVideo.js, safeUrl.js. |

### 100. UI-RECIPES-0100 — /recipes [Admin] — lọc Access Tier = Free (isFreeOnly=true) [UI-RECIPES-0100]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 100 |
| 2 | **ID/Mã kiểm thử** | UI-RECIPES-0100 |
| 3 | **Tên kiểm thử** | /recipes [Admin] — lọc Access Tier = Free (isFreeOnly=true) [UI-RECIPES-0100] |
| 4 | **Mô tả kiểm thử** | Kiểm thử danh mục công thức trên RecipesPage.jsx với vai trò Admin: lọc Access Tier = Free (isFreeOnly=true). |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Thiết lập phiên Admin (Bearer JWT ADMIN; không gửi includePreviews; đọc đầy đủ mọi bài Free & Paid).<br>2. Mở /recipes và thực hiện: lọc Access Tier = Free (isFreeOnly=true).<br>3. Kiểm tra query params/headers, DOM thẻ công thức và trạng thái loading/empty/error. |
| 7 | **Dữ liệu để kiểm thử** | actor=Admin; isAuthenticated=True; tierFilter='free' |
| 8 | **Kết quả mong đợi** | Gửi isFreeOnly=true; chỉ hiển thị công thức miễn phí mở hoàn toàn. Request đính kèm Authorization Bearer của Admin và KHÔNG gửi includePreviews. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RecipesPage.jsx, RecipeDetailPage.jsx, contentPreview.js, recipeVideo.js, safeUrl.js. |

### 101. UI-RECIPES-0101 — /recipes [Admin] — lọc Access Tier = Members (isFreeOnly=false) [UI-RECIPES-0101]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 101 |
| 2 | **ID/Mã kiểm thử** | UI-RECIPES-0101 |
| 3 | **Tên kiểm thử** | /recipes [Admin] — lọc Access Tier = Members (isFreeOnly=false) [UI-RECIPES-0101] |
| 4 | **Mô tả kiểm thử** | Kiểm thử danh mục công thức trên RecipesPage.jsx với vai trò Admin: lọc Access Tier = Members (isFreeOnly=false). |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Thiết lập phiên Admin (Bearer JWT ADMIN; không gửi includePreviews; đọc đầy đủ mọi bài Free & Paid).<br>2. Mở /recipes và thực hiện: lọc Access Tier = Members (isFreeOnly=false).<br>3. Kiểm tra query params/headers, DOM thẻ công thức và trạng thái loading/empty/error. |
| 7 | **Dữ liệu để kiểm thử** | actor=Admin; isAuthenticated=True; tierFilter='members' |
| 8 | **Kết quả mong đợi** | Gửi isFreeOnly=false; chỉ lọc nhóm công thức Members-only với nhãn quyền tương ứng vai trò hiện tại. Request đính kèm Authorization Bearer của Admin và KHÔNG gửi includePreviews. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RecipesPage.jsx, RecipeDetailPage.jsx, contentPreview.js, recipeVideo.js, safeUrl.js. |

### 102. UI-RECIPES-0102 — /recipes [Admin] — lọc Format = ARTICLE [UI-RECIPES-0102]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 102 |
| 2 | **ID/Mã kiểm thử** | UI-RECIPES-0102 |
| 3 | **Tên kiểm thử** | /recipes [Admin] — lọc Format = ARTICLE [UI-RECIPES-0102] |
| 4 | **Mô tả kiểm thử** | Kiểm thử danh mục công thức trên RecipesPage.jsx với vai trò Admin: lọc Format = ARTICLE. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Thiết lập phiên Admin (Bearer JWT ADMIN; không gửi includePreviews; đọc đầy đủ mọi bài Free & Paid).<br>2. Mở /recipes và thực hiện: lọc Format = ARTICLE.<br>3. Kiểm tra query params/headers, DOM thẻ công thức và trạng thái loading/empty/error. |
| 7 | **Dữ liệu để kiểm thử** | actor=Admin; isAuthenticated=True; contentType='ARTICLE' |
| 8 | **Kết quả mong đợi** | Gửi contentType=ARTICLE và lọc client an toàn theo contentType. Request đính kèm Authorization Bearer của Admin và KHÔNG gửi includePreviews. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RecipesPage.jsx, RecipeDetailPage.jsx, contentPreview.js, recipeVideo.js, safeUrl.js. |

### 103. UI-RECIPES-0103 — /recipes [Admin] — lọc Format = VIDEO [UI-RECIPES-0103]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 103 |
| 2 | **ID/Mã kiểm thử** | UI-RECIPES-0103 |
| 3 | **Tên kiểm thử** | /recipes [Admin] — lọc Format = VIDEO [UI-RECIPES-0103] |
| 4 | **Mô tả kiểm thử** | Kiểm thử danh mục công thức trên RecipesPage.jsx với vai trò Admin: lọc Format = VIDEO. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Thiết lập phiên Admin (Bearer JWT ADMIN; không gửi includePreviews; đọc đầy đủ mọi bài Free & Paid).<br>2. Mở /recipes và thực hiện: lọc Format = VIDEO.<br>3. Kiểm tra query params/headers, DOM thẻ công thức và trạng thái loading/empty/error. |
| 7 | **Dữ liệu để kiểm thử** | actor=Admin; isAuthenticated=True; contentType='VIDEO' |
| 8 | **Kết quả mong đợi** | Gửi contentType=VIDEO; thẻ công thức hiển thị biểu tượng/nhãn Video. Request đính kèm Authorization Bearer của Admin và KHÔNG gửi includePreviews. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RecipesPage.jsx, RecipeDetailPage.jsx, contentPreview.js, recipeVideo.js, safeUrl.js. |

### 104. UI-RECIPES-0104 — /recipes [Admin] — lọc Format = TALKSHOW [UI-RECIPES-0104]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 104 |
| 2 | **ID/Mã kiểm thử** | UI-RECIPES-0104 |
| 3 | **Tên kiểm thử** | /recipes [Admin] — lọc Format = TALKSHOW [UI-RECIPES-0104] |
| 4 | **Mô tả kiểm thử** | Kiểm thử danh mục công thức trên RecipesPage.jsx với vai trò Admin: lọc Format = TALKSHOW. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Thiết lập phiên Admin (Bearer JWT ADMIN; không gửi includePreviews; đọc đầy đủ mọi bài Free & Paid).<br>2. Mở /recipes và thực hiện: lọc Format = TALKSHOW.<br>3. Kiểm tra query params/headers, DOM thẻ công thức và trạng thái loading/empty/error. |
| 7 | **Dữ liệu để kiểm thử** | actor=Admin; isAuthenticated=True; contentType='TALKSHOW' |
| 8 | **Kết quả mong đợi** | Gửi contentType=TALKSHOW; chỉ hiển thị bài Talkshow. Request đính kèm Authorization Bearer của Admin và KHÔNG gửi includePreviews. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RecipesPage.jsx, RecipeDetailPage.jsx, contentPreview.js, recipeVideo.js, safeUrl.js. |

### 105. UI-RECIPES-0105 — /recipes [Admin] — lọc Format = LIVESHOW [UI-RECIPES-0105]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 105 |
| 2 | **ID/Mã kiểm thử** | UI-RECIPES-0105 |
| 3 | **Tên kiểm thử** | /recipes [Admin] — lọc Format = LIVESHOW [UI-RECIPES-0105] |
| 4 | **Mô tả kiểm thử** | Kiểm thử danh mục công thức trên RecipesPage.jsx với vai trò Admin: lọc Format = LIVESHOW. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Thiết lập phiên Admin (Bearer JWT ADMIN; không gửi includePreviews; đọc đầy đủ mọi bài Free & Paid).<br>2. Mở /recipes và thực hiện: lọc Format = LIVESHOW.<br>3. Kiểm tra query params/headers, DOM thẻ công thức và trạng thái loading/empty/error. |
| 7 | **Dữ liệu để kiểm thử** | actor=Admin; isAuthenticated=True; contentType='LIVESHOW' |
| 8 | **Kết quả mong đợi** | Gửi contentType=LIVESHOW; chỉ hiển thị bài Live Show. Request đính kèm Authorization Bearer của Admin và KHÔNG gửi includePreviews. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RecipesPage.jsx, RecipeDetailPage.jsx, contentPreview.js, recipeVideo.js, safeUrl.js. |

### 106. UI-RECIPES-0106 — /recipes [Admin] — chọn danh mục trực quan 01 Juices & Nectars [UI-RECIPES-0106]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 106 |
| 2 | **ID/Mã kiểm thử** | UI-RECIPES-0106 |
| 3 | **Tên kiểm thử** | /recipes [Admin] — chọn danh mục trực quan 01 Juices & Nectars [UI-RECIPES-0106] |
| 4 | **Mô tả kiểm thử** | Kiểm thử danh mục công thức trên RecipesPage.jsx với vai trò Admin: chọn danh mục trực quan 01 Juices & Nectars. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Thiết lập phiên Admin (Bearer JWT ADMIN; không gửi includePreviews; đọc đầy đủ mọi bài Free & Paid).<br>2. Mở /recipes và thực hiện: chọn danh mục trực quan 01 Juices & Nectars.<br>3. Kiểm tra query params/headers, DOM thẻ công thức và trạng thái loading/empty/error. |
| 7 | **Dữ liệu để kiểm thử** | actor=Admin; isAuthenticated=True; matchName='juice' |
| 8 | **Kết quả mong đợi** | Gửi categoryId tương ứng; click lại lần 2 để bỏ chọn (toggle null). Request đính kèm Authorization Bearer của Admin và KHÔNG gửi includePreviews. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RecipesPage.jsx, RecipeDetailPage.jsx, contentPreview.js, recipeVideo.js, safeUrl.js. |

### 107. UI-RECIPES-0107 — /recipes [Admin] — chọn danh mục trực quan 02 Vegetarian Gastronomy (exclude 'non') [UI-RECIPES-0107]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 107 |
| 2 | **ID/Mã kiểm thử** | UI-RECIPES-0107 |
| 3 | **Tên kiểm thử** | /recipes [Admin] — chọn danh mục trực quan 02 Vegetarian Gastronomy (exclude 'non') [UI-RECIPES-0107] |
| 4 | **Mô tả kiểm thử** | Kiểm thử danh mục công thức trên RecipesPage.jsx với vai trò Admin: chọn danh mục trực quan 02 Vegetarian Gastronomy (exclude 'non'). |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Thiết lập phiên Admin (Bearer JWT ADMIN; không gửi includePreviews; đọc đầy đủ mọi bài Free & Paid).<br>2. Mở /recipes và thực hiện: chọn danh mục trực quan 02 Vegetarian Gastronomy (exclude 'non').<br>3. Kiểm tra query params/headers, DOM thẻ công thức và trạng thái loading/empty/error. |
| 7 | **Dữ liệu để kiểm thử** | actor=Admin; isAuthenticated=True; matchName='vegetarian', excludeName='non' |
| 8 | **Kết quả mong đợi** | Khớp đúng danh mục Vegetarian, KHÔNG khớp nhầm Non-Vegetarian. Request đính kèm Authorization Bearer của Admin và KHÔNG gửi includePreviews. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RecipesPage.jsx, RecipeDetailPage.jsx, contentPreview.js, recipeVideo.js, safeUrl.js. |

### 108. UI-RECIPES-0108 — /recipes [Admin] — chọn danh mục trực quan 03 Prime Cuts & Meats [UI-RECIPES-0108]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 108 |
| 2 | **ID/Mã kiểm thử** | UI-RECIPES-0108 |
| 3 | **Tên kiểm thử** | /recipes [Admin] — chọn danh mục trực quan 03 Prime Cuts & Meats [UI-RECIPES-0108] |
| 4 | **Mô tả kiểm thử** | Kiểm thử danh mục công thức trên RecipesPage.jsx với vai trò Admin: chọn danh mục trực quan 03 Prime Cuts & Meats. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Thiết lập phiên Admin (Bearer JWT ADMIN; không gửi includePreviews; đọc đầy đủ mọi bài Free & Paid).<br>2. Mở /recipes và thực hiện: chọn danh mục trực quan 03 Prime Cuts & Meats.<br>3. Kiểm tra query params/headers, DOM thẻ công thức và trạng thái loading/empty/error. |
| 7 | **Dữ liệu để kiểm thử** | actor=Admin; isAuthenticated=True; matchName='non-vegetarian' |
| 8 | **Kết quả mong đợi** | Khớp đúng danh mục Non-Vegetarian và lọc danh sách. Request đính kèm Authorization Bearer của Admin và KHÔNG gửi includePreviews. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RecipesPage.jsx, RecipeDetailPage.jsx, contentPreview.js, recipeVideo.js, safeUrl.js. |

### 109. UI-RECIPES-0109 — /recipes [Admin] — chọn danh mục trực quan 04 Artisanal Italian [UI-RECIPES-0109]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 109 |
| 2 | **ID/Mã kiểm thử** | UI-RECIPES-0109 |
| 3 | **Tên kiểm thử** | /recipes [Admin] — chọn danh mục trực quan 04 Artisanal Italian [UI-RECIPES-0109] |
| 4 | **Mô tả kiểm thử** | Kiểm thử danh mục công thức trên RecipesPage.jsx với vai trò Admin: chọn danh mục trực quan 04 Artisanal Italian. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Thiết lập phiên Admin (Bearer JWT ADMIN; không gửi includePreviews; đọc đầy đủ mọi bài Free & Paid).<br>2. Mở /recipes và thực hiện: chọn danh mục trực quan 04 Artisanal Italian.<br>3. Kiểm tra query params/headers, DOM thẻ công thức và trạng thái loading/empty/error. |
| 7 | **Dữ liệu để kiểm thử** | actor=Admin; isAuthenticated=True; matchName='italian' |
| 8 | **Kết quả mong đợi** | Khớp đúng danh mục Italian và lọc danh sách. Request đính kèm Authorization Bearer của Admin và KHÔNG gửi includePreviews. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RecipesPage.jsx, RecipeDetailPage.jsx, contentPreview.js, recipeVideo.js, safeUrl.js. |

### 110. UI-RECIPES-0110 — /recipes [Admin] — kết hợp Category + Tier + Format + Search đồng thời [UI-RECIPES-0110]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 110 |
| 2 | **ID/Mã kiểm thử** | UI-RECIPES-0110 |
| 3 | **Tên kiểm thử** | /recipes [Admin] — kết hợp Category + Tier + Format + Search đồng thời [UI-RECIPES-0110] |
| 4 | **Mô tả kiểm thử** | Kiểm thử danh mục công thức trên RecipesPage.jsx với vai trò Admin: kết hợp Category + Tier + Format + Search đồng thời. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Thiết lập phiên Admin (Bearer JWT ADMIN; không gửi includePreviews; đọc đầy đủ mọi bài Free & Paid).<br>2. Mở /recipes và thực hiện: kết hợp Category + Tier + Format + Search đồng thời.<br>3. Kiểm tra query params/headers, DOM thẻ công thức và trạng thái loading/empty/error. |
| 7 | **Dữ liệu để kiểm thử** | actor=Admin; isAuthenticated=True; categoryId=4, isFreeOnly=false, contentType='VIDEO', search='truffle' |
| 8 | **Kết quả mong đợi** | Tất cả query param được gửi đồng thời; danh sách khớp đúng giao điểm điều kiện. Request đính kèm Authorization Bearer của Admin và KHÔNG gửi includePreviews. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RecipesPage.jsx, RecipeDetailPage.jsx, contentPreview.js, recipeVideo.js, safeUrl.js. |

### 111. UI-RECIPES-0111 — /recipes [Admin] — kết quả rỗng [] từ API: hiển thị EmptyState và nút xóa bộ lọc [UI-RECIPES-0111]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 111 |
| 2 | **ID/Mã kiểm thử** | UI-RECIPES-0111 |
| 3 | **Tên kiểm thử** | /recipes [Admin] — kết quả rỗng [] từ API: hiển thị EmptyState và nút xóa bộ lọc [UI-RECIPES-0111] |
| 4 | **Mô tả kiểm thử** | Kiểm thử danh mục công thức trên RecipesPage.jsx với vai trò Admin: kết quả rỗng [] từ API: hiển thị EmptyState và nút xóa bộ lọc. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Thiết lập phiên Admin (Bearer JWT ADMIN; không gửi includePreviews; đọc đầy đủ mọi bài Free & Paid).<br>2. Mở /recipes và thực hiện: kết quả rỗng [] từ API: hiển thị EmptyState và nút xóa bộ lọc.<br>3. Kiểm tra query params/headers, DOM thẻ công thức và trạng thái loading/empty/error. |
| 7 | **Dữ liệu để kiểm thử** | actor=Admin; isAuthenticated=True; API 200 items=[] |
| 8 | **Kết quả mong đợi** | Hiển thị EmptyState thân thiện, không trang trắng lỗi layout; bấm Reset trả về danh sách mặc định. Request đính kèm Authorization Bearer của Admin và KHÔNG gửi includePreviews. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RecipesPage.jsx, RecipeDetailPage.jsx, contentPreview.js, recipeVideo.js, safeUrl.js. |

### 112. UI-RECIPES-0112 — /recipes [Admin] — phân trang sang trang 2 và cuộn mượt lên #catalog-content-section [UI-RECIPES-0112]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 112 |
| 2 | **ID/Mã kiểm thử** | UI-RECIPES-0112 |
| 3 | **Tên kiểm thử** | /recipes [Admin] — phân trang sang trang 2 và cuộn mượt lên #catalog-content-section [UI-RECIPES-0112] |
| 4 | **Mô tả kiểm thử** | Kiểm thử danh mục công thức trên RecipesPage.jsx với vai trò Admin: phân trang sang trang 2 và cuộn mượt lên #catalog-content-section. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Thiết lập phiên Admin (Bearer JWT ADMIN; không gửi includePreviews; đọc đầy đủ mọi bài Free & Paid).<br>2. Mở /recipes và thực hiện: phân trang sang trang 2 và cuộn mượt lên #catalog-content-section.<br>3. Kiểm tra query params/headers, DOM thẻ công thức và trạng thái loading/empty/error. |
| 7 | **Dữ liệu để kiểm thử** | actor=Admin; isAuthenticated=True; totalCount=30, page=2, pageSize=12 |
| 8 | **Kết quả mong đợi** | Gọi page=2; scrollIntoView({behavior:'smooth'}); không trùng bản ghi giữa trang 1 và trang 2. Request đính kèm Authorization Bearer của Admin và KHÔNG gửi includePreviews. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RecipesPage.jsx, RecipeDetailPage.jsx, contentPreview.js, recipeVideo.js, safeUrl.js. |

### 113. UI-RECIPES-0113 — /recipes [Admin] — kẹp trang tự động khi currentPage > maxPage sau khi thu hẹp bộ lọc [UI-RECIPES-0113]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 113 |
| 2 | **ID/Mã kiểm thử** | UI-RECIPES-0113 |
| 3 | **Tên kiểm thử** | /recipes [Admin] — kẹp trang tự động khi currentPage > maxPage sau khi thu hẹp bộ lọc [UI-RECIPES-0113] |
| 4 | **Mô tả kiểm thử** | Kiểm thử danh mục công thức trên RecipesPage.jsx với vai trò Admin: kẹp trang tự động khi currentPage > maxPage sau khi thu hẹp bộ lọc. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Thiết lập phiên Admin (Bearer JWT ADMIN; không gửi includePreviews; đọc đầy đủ mọi bài Free & Paid).<br>2. Mở /recipes và thực hiện: kẹp trang tự động khi currentPage > maxPage sau khi thu hẹp bộ lọc.<br>3. Kiểm tra query params/headers, DOM thẻ công thức và trạng thái loading/empty/error. |
| 7 | **Dữ liệu để kiểm thử** | actor=Admin; isAuthenticated=True; Đang ở page=3 -> lọc chỉ còn 5 bản ghi (maxPage=1) |
| 8 | **Kết quả mong đợi** | RecipesPage L118-122 tự gọi setCurrentPage(1) và tải lại trang 1 hợp lệ. Request đính kèm Authorization Bearer của Admin và KHÔNG gửi includePreviews. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RecipesPage.jsx, RecipeDetailPage.jsx, contentPreview.js, recipeVideo.js, safeUrl.js. |

### 114. UI-RECIPES-0114 — /recipes [Admin] — API trả dạng mảng phẳng legacy [] vs dạng phân trang { items, totalCount } [UI-RECIPES-0114]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 114 |
| 2 | **ID/Mã kiểm thử** | UI-RECIPES-0114 |
| 3 | **Tên kiểm thử** | /recipes [Admin] — API trả dạng mảng phẳng legacy [] vs dạng phân trang { items, totalCount } [UI-RECIPES-0114] |
| 4 | **Mô tả kiểm thử** | Kiểm thử danh mục công thức trên RecipesPage.jsx với vai trò Admin: API trả dạng mảng phẳng legacy [] vs dạng phân trang { items, totalCount }. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Thiết lập phiên Admin (Bearer JWT ADMIN; không gửi includePreviews; đọc đầy đủ mọi bài Free & Paid).<br>2. Mở /recipes và thực hiện: API trả dạng mảng phẳng legacy [] vs dạng phân trang { items, totalCount }.<br>3. Kiểm tra query params/headers, DOM thẻ công thức và trạng thái loading/empty/error. |
| 7 | **Dữ liệu để kiểm thử** | actor=Admin; isAuthenticated=True; Response dạng Array vs PagedResult |
| 8 | **Kết quả mong đợi** | Cả hai định dạng đều được parse chính xác, tính totalItems và hiển thị đủ thẻ. Request đính kèm Authorization Bearer của Admin và KHÔNG gửi includePreviews. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RecipesPage.jsx, RecipeDetailPage.jsx, contentPreview.js, recipeVideo.js, safeUrl.js. |

### 115. UI-RECIPES-0115 — /recipes [Admin] — API share-counts thất bại/timeout 5000ms nhưng danh sách recipes vẫn hiển thị [UI-RECIPES-0115]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 115 |
| 2 | **ID/Mã kiểm thử** | UI-RECIPES-0115 |
| 3 | **Tên kiểm thử** | /recipes [Admin] — API share-counts thất bại/timeout 5000ms nhưng danh sách recipes vẫn hiển thị [UI-RECIPES-0115] |
| 4 | **Mô tả kiểm thử** | Kiểm thử danh mục công thức trên RecipesPage.jsx với vai trò Admin: API share-counts thất bại/timeout 5000ms nhưng danh sách recipes vẫn hiển thị. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Thiết lập phiên Admin (Bearer JWT ADMIN; không gửi includePreviews; đọc đầy đủ mọi bài Free & Paid).<br>2. Mở /recipes và thực hiện: API share-counts thất bại/timeout 5000ms nhưng danh sách recipes vẫn hiển thị.<br>3. Kiểm tra query params/headers, DOM thẻ công thức và trạng thái loading/empty/error. |
| 7 | **Dữ liệu để kiểm thử** | actor=Admin; isAuthenticated=True; GET /recipes 200; GET /recipes/share-counts 503 |
| 8 | **Kết quả mong đợi** | withCommunityShareCounts dùng Promise.allSettled nên lỗi share-counts KHÔNG làm sập trang công thức. Request đính kèm Authorization Bearer của Admin và KHÔNG gửi includePreviews. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RecipesPage.jsx, RecipeDetailPage.jsx, contentPreview.js, recipeVideo.js, safeUrl.js. |

### 116. UI-RECIPES-0116 — /recipes [Admin] — API GET /api/recipes lỗi 500 / Network Offline và bấm nút Retry [UI-RECIPES-0116]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 116 |
| 2 | **ID/Mã kiểm thử** | UI-RECIPES-0116 |
| 3 | **Tên kiểm thử** | /recipes [Admin] — API GET /api/recipes lỗi 500 / Network Offline và bấm nút Retry [UI-RECIPES-0116] |
| 4 | **Mô tả kiểm thử** | Kiểm thử danh mục công thức trên RecipesPage.jsx với vai trò Admin: API GET /api/recipes lỗi 500 / Network Offline và bấm nút Retry. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Thiết lập phiên Admin (Bearer JWT ADMIN; không gửi includePreviews; đọc đầy đủ mọi bài Free & Paid).<br>2. Mở /recipes và thực hiện: API GET /api/recipes lỗi 500 / Network Offline và bấm nút Retry.<br>3. Kiểm tra query params/headers, DOM thẻ công thức và trạng thái loading/empty/error. |
| 7 | **Dữ liệu để kiểm thử** | actor=Admin; isAuthenticated=True; GET /recipes -> 500 -> Retry -> 200 |
| 8 | **Kết quả mong đợi** | Hiển thị thông báo lỗi 'The culinary library could not be loaded...' kèm nút thử lại; bấm Retry tăng retryKey và tải thành công. Request đính kèm Authorization Bearer của Admin và KHÔNG gửi includePreviews. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RecipesPage.jsx, RecipeDetailPage.jsx, contentPreview.js, recipeVideo.js, safeUrl.js. |

### 117. UI-RECIPES-0117 — /recipes [Admin] — từ khóa tìm kiếm có khoảng trắng thừa hai đầu ('   risotto   ') [UI-RECIPES-0117]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 117 |
| 2 | **ID/Mã kiểm thử** | UI-RECIPES-0117 |
| 3 | **Tên kiểm thử** | /recipes [Admin] — từ khóa tìm kiếm có khoảng trắng thừa hai đầu ('   risotto   ') [UI-RECIPES-0117] |
| 4 | **Mô tả kiểm thử** | Kiểm thử danh mục công thức trên RecipesPage.jsx với vai trò Admin: từ khóa tìm kiếm có khoảng trắng thừa hai đầu ('   risotto   '). |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Thiết lập phiên Admin (Bearer JWT ADMIN; không gửi includePreviews; đọc đầy đủ mọi bài Free & Paid).<br>2. Mở /recipes và thực hiện: từ khóa tìm kiếm có khoảng trắng thừa hai đầu ('   risotto   ').<br>3. Kiểm tra query params/headers, DOM thẻ công thức và trạng thái loading/empty/error. |
| 7 | **Dữ liệu để kiểm thử** | actor=Admin; isAuthenticated=True; searchTerm='   risotto   ' |
| 8 | **Kết quả mong đợi** | useDebouncedValue nhận searchTerm.trim() -> chỉ gửi search='risotto'. Request đính kèm Authorization Bearer của Admin và KHÔNG gửi includePreviews. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RecipesPage.jsx, RecipeDetailPage.jsx, contentPreview.js, recipeVideo.js, safeUrl.js. |

### 118. UI-RECIPES-0118 — /recipes [Admin] — từ khóa tìm kiếm chứa ký tự đặc biệt & XSS sentinel [UI-RECIPES-0118]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 118 |
| 2 | **ID/Mã kiểm thử** | UI-RECIPES-0118 |
| 3 | **Tên kiểm thử** | /recipes [Admin] — từ khóa tìm kiếm chứa ký tự đặc biệt & XSS sentinel [UI-RECIPES-0118] |
| 4 | **Mô tả kiểm thử** | Kiểm thử danh mục công thức trên RecipesPage.jsx với vai trò Admin: từ khóa tìm kiếm chứa ký tự đặc biệt & XSS sentinel. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Thiết lập phiên Admin (Bearer JWT ADMIN; không gửi includePreviews; đọc đầy đủ mọi bài Free & Paid).<br>2. Mở /recipes và thực hiện: từ khóa tìm kiếm chứa ký tự đặc biệt & XSS sentinel.<br>3. Kiểm tra query params/headers, DOM thẻ công thức và trạng thái loading/empty/error. |
| 7 | **Dữ liệu để kiểm thử** | actor=Admin; isAuthenticated=True; searchTerm='<script>alert(1)</script> & %20' |
| 8 | **Kết quả mong đợi** | URL encode an toàn; không thực thi script trong EmptyState hay thẻ kết quả. Request đính kèm Authorization Bearer của Admin và KHÔNG gửi includePreviews. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RecipesPage.jsx, RecipeDetailPage.jsx, contentPreview.js, recipeVideo.js, safeUrl.js. |

### 119. UI-RECIPES-0119 — /recipes [Admin] — chuyển tab từ Recipes sang Tips rồi quay lại Recipes trên cùng trang /recipes [UI-RECIPES-0119]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 119 |
| 2 | **ID/Mã kiểm thử** | UI-RECIPES-0119 |
| 3 | **Tên kiểm thử** | /recipes [Admin] — chuyển tab từ Recipes sang Tips rồi quay lại Recipes trên cùng trang /recipes [UI-RECIPES-0119] |
| 4 | **Mô tả kiểm thử** | Kiểm thử danh mục công thức trên RecipesPage.jsx với vai trò Admin: chuyển tab từ Recipes sang Tips rồi quay lại Recipes trên cùng trang /recipes. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Thiết lập phiên Admin (Bearer JWT ADMIN; không gửi includePreviews; đọc đầy đủ mọi bài Free & Paid).<br>2. Mở /recipes và thực hiện: chuyển tab từ Recipes sang Tips rồi quay lại Recipes trên cùng trang /recipes.<br>3. Kiểm tra query params/headers, DOM thẻ công thức và trạng thái loading/empty/error. |
| 7 | **Dữ liệu để kiểm thử** | actor=Admin; isAuthenticated=True; activeTab: recipes -> tips -> recipes |
| 8 | **Kết quả mong đợi** | Số lượng trên nút tab đồng bộ; dữ liệu tab Recipes tải lại đúng bộ lọc. Request đính kèm Authorization Bearer của Admin và KHÔNG gửi includePreviews. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RecipesPage.jsx, RecipeDetailPage.jsx, contentPreview.js, recipeVideo.js, safeUrl.js. |

### 120. UI-RECIPES-0120 — /recipes [Admin] — kiểm toán: điều hướng SPA từ /recipes sang /tips qua Navbar [UI-RECIPES-0120]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 120 |
| 2 | **ID/Mã kiểm thử** | UI-RECIPES-0120 |
| 3 | **Tên kiểm thử** | /recipes [Admin] — kiểm toán: điều hướng SPA từ /recipes sang /tips qua Navbar [UI-RECIPES-0120] |
| 4 | **Mô tả kiểm thử** | Kiểm thử danh mục công thức trên RecipesPage.jsx với vai trò Admin: kiểm toán: điều hướng SPA từ /recipes sang /tips qua Navbar. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Thiết lập phiên Admin (Bearer JWT ADMIN; không gửi includePreviews; đọc đầy đủ mọi bài Free & Paid).<br>2. Mở /recipes và thực hiện: kiểm toán: điều hướng SPA từ /recipes sang /tips qua Navbar.<br>3. Kiểm tra query params/headers, DOM thẻ công thức và trạng thái loading/empty/error. |
| 7 | **Dữ liệu để kiểm thử** | actor=Admin; isAuthenticated=True; Link to='/tips' khi đang đứng ở /recipes |
| 8 | **Kết quả mong đợi** | Kiểm toán Senior QA: RecipesPage L31 dùng useState(initialTab) không có useEffect sync prop initialTab -> kiểm chứng việc chuyển route /recipes <-> /tips. Request đính kèm Authorization Bearer của Admin và KHÔNG gửi includePreviews. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RecipesPage.jsx, RecipeDetailPage.jsx, contentPreview.js, recipeVideo.js, safeUrl.js. |

### 121. UI-RECIPES-0121 — /recipes/:id [Guest] — Xem chi tiết công thức Miễn phí (isFree=true, recipeId=501) với đầy đủ nguyên liệu và quy trình [UI-RECIPES-0121]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 121 |
| 2 | **ID/Mã kiểm thử** | UI-RECIPES-0121 |
| 3 | **Tên kiểm thử** | /recipes/:id [Guest] — Xem chi tiết công thức Miễn phí (isFree=true, recipeId=501) với đầy đủ nguyên liệu và quy trình [UI-RECIPES-0121] |
| 4 | **Mô tả kiểm thử** | Kiểm thử trang chi tiết công thức với vai trò Guest: Xem chi tiết công thức Miễn phí (isFree=true, recipeId=501) với đầy đủ nguyên liệu và quy trình. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Khởi tạo phiên Guest (không có Bearer token; gửi includePreviews=true; bài Members gắn badge khóa xem trước).<br>2. Mở /recipes/:id với dữ liệu kiểm thử.<br>3. Kiểm tra DOM nguyên liệu, quy trình, trình phát video, gate khóa và toolbar. |
| 7 | **Dữ liệu để kiểm thử** | route='/recipes/:id'; actor=Guest; isAuthenticated=False; recipeId=501; isFree=true; accessLevel='FULL' |
| 8 | **Kết quả mong đợi** | Cho phép Guest đọc 100% nguyên liệu, 100% bước nấu và xem video hướng dẫn (nếu có); tuyệt đối không hiện PreviewGateCard. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RecipesPage.jsx, RecipeDetailPage.jsx, contentPreview.js, recipeVideo.js, safeUrl.js. |

### 122. UI-RECIPES-0122 — /recipes/:id [Guest] — Truy cập công thức Trả phí (isFree=false, recipeId=502) theo phản hồi phân quyền chuẩn của server [UI-RECIPES-0122]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 122 |
| 2 | **ID/Mã kiểm thử** | UI-RECIPES-0122 |
| 3 | **Tên kiểm thử** | /recipes/:id [Guest] — Truy cập công thức Trả phí (isFree=false, recipeId=502) theo phản hồi phân quyền chuẩn của server [UI-RECIPES-0122] |
| 4 | **Mô tả kiểm thử** | Kiểm thử trang chi tiết công thức với vai trò Guest: Truy cập công thức Trả phí (isFree=false, recipeId=502) theo phản hồi phân quyền chuẩn của server. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Khởi tạo phiên Guest (không có Bearer token; gửi includePreviews=true; bài Members gắn badge khóa xem trước).<br>2. Mở /recipes/:id với dữ liệu kiểm thử.<br>3. Kiểm tra DOM nguyên liệu, quy trình, trình phát video, gate khóa và toolbar. |
| 7 | **Dữ liệu để kiểm thử** | route='/recipes/:id'; actor=Guest; isAuthenticated=False; recipeId=502; isFree=false; 10 nguyên liệu, 10 bước nấu, có videoUrl |
| 8 | **Kết quả mong đợi** | Guest chưa xác thực: isPreview=true -> hiển thị 30% nguyên liệu/bước làm kèm đoạn teaser mờ <= 65 ký tự, khóa video bằng RecipeLockedStream và hiện PreviewGateCard dẫn tới /register & /login kèm state.from. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RecipesPage.jsx, RecipeDetailPage.jsx, contentPreview.js, recipeVideo.js, safeUrl.js. |

### 123. UI-RECIPES-0123 — /recipes/:id [Guest] — Cơ chế chống cắt đúp 30% (shouldClientTruncate = isPreview && !recipe.isContentTruncated) trên bài Paid [UI-RECIPES-0123]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 123 |
| 2 | **ID/Mã kiểm thử** | UI-RECIPES-0123 |
| 3 | **Tên kiểm thử** | /recipes/:id [Guest] — Cơ chế chống cắt đúp 30% (shouldClientTruncate = isPreview && !recipe.isContentTruncated) trên bài Paid [UI-RECIPES-0123] |
| 4 | **Mô tả kiểm thử** | Kiểm thử trang chi tiết công thức với vai trò Guest: Cơ chế chống cắt đúp 30% (shouldClientTruncate = isPreview && !recipe.isContentTruncated) trên bài Paid. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Khởi tạo phiên Guest (không có Bearer token; gửi includePreviews=true; bài Members gắn badge khóa xem trước).<br>2. Mở /recipes/:id với dữ liệu kiểm thử.<br>3. Kiểm tra DOM nguyên liệu, quy trình, trình phát video, gate khóa và toolbar. |
| 7 | **Dữ liệu để kiểm thử** | route='/recipes/:id'; actor=Guest; isAuthenticated=False; recipeId=502; server trả isContentTruncated=true khi PREVIEW hoặc false khi FULL |
| 8 | **Kết quả mong đợi** | Vì server đã cắt sẵn 3/10 mục (isContentTruncated=true), client KHÔNG cắt lần 2 (giữ nguyên 3 mục thay vì cắt tiếp còn 1) và hiện PreviewGateCard. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RecipesPage.jsx, RecipeDetailPage.jsx, contentPreview.js, recipeVideo.js, safeUrl.js. |

### 124. UI-RECIPES-0124 — /recipes/:id [Guest] — Fallback cắt 30% phía Client khi payload bài Paid chưa gắn cờ isContentTruncated (isContentTruncated=false) [UI-RECIPES-0124]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 124 |
| 2 | **ID/Mã kiểm thử** | UI-RECIPES-0124 |
| 3 | **Tên kiểm thử** | /recipes/:id [Guest] — Fallback cắt 30% phía Client khi payload bài Paid chưa gắn cờ isContentTruncated (isContentTruncated=false) [UI-RECIPES-0124] |
| 4 | **Mô tả kiểm thử** | Kiểm thử trang chi tiết công thức với vai trò Guest: Fallback cắt 30% phía Client khi payload bài Paid chưa gắn cờ isContentTruncated (isContentTruncated=false). |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Khởi tạo phiên Guest (không có Bearer token; gửi includePreviews=true; bài Members gắn badge khóa xem trước).<br>2. Mở /recipes/:id với dữ liệu kiểm thử.<br>3. Kiểm tra DOM nguyên liệu, quy trình, trình phát video, gate khóa và toolbar. |
| 7 | **Dữ liệu để kiểm thử** | route='/recipes/:id'; actor=Guest; isAuthenticated=False; recipeId=502; isFree=false; isContentTruncated=false; 10 nguyên liệu, 10 bước |
| 8 | **Kết quả mong đợi** | Với Guest ở chế độ xem trước: buildHalfPreview cắt đúng Math.ceil(10*0.3)=3 mục đầu + tạo hiddenTeaser làm mờ tối đa 65 ký tự. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RecipesPage.jsx, RecipeDetailPage.jsx, contentPreview.js, recipeVideo.js, safeUrl.js. |

### 125. UI-RECIPES-0125 — /recipes/:id [Guest] — Xử lý khi endpoint GET /api/recipes/502 trả thẳng mã HTTP 403 Forbidden [UI-RECIPES-0125]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 125 |
| 2 | **ID/Mã kiểm thử** | UI-RECIPES-0125 |
| 3 | **Tên kiểm thử** | /recipes/:id [Guest] — Xử lý khi endpoint GET /api/recipes/502 trả thẳng mã HTTP 403 Forbidden [UI-RECIPES-0125] |
| 4 | **Mô tả kiểm thử** | Kiểm thử trang chi tiết công thức với vai trò Guest: Xử lý khi endpoint GET /api/recipes/502 trả thẳng mã HTTP 403 Forbidden. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Khởi tạo phiên Guest (không có Bearer token; gửi includePreviews=true; bài Members gắn badge khóa xem trước).<br>2. Mở /recipes/:id với dữ liệu kiểm thử.<br>3. Kiểm tra DOM nguyên liệu, quy trình, trình phát video, gate khóa và toolbar. |
| 7 | **Dữ liệu để kiểm thử** | route='/recipes/:id'; actor=Guest; isAuthenticated=False; GET /api/recipes/502 -> HTTP 403 Forbidden |
| 8 | **Kết quả mong đợi** | Render RecipeDetailErrorState (accessDenied=true) kèm nút Sign In / Subscribe truyền state.from='/recipes/502'. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RecipesPage.jsx, RecipeDetailPage.jsx, contentPreview.js, recipeVideo.js, safeUrl.js. |

### 126. UI-RECIPES-0126 — /recipes/:id [Guest] — Kiểm toán đồng bộ phiên đăng nhập khi trạng thái AuthContext thay đổi ngay trên trang /recipes/502 [UI-RECIPES-0126]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 126 |
| 2 | **ID/Mã kiểm thử** | UI-RECIPES-0126 |
| 3 | **Tên kiểm thử** | /recipes/:id [Guest] — Kiểm toán đồng bộ phiên đăng nhập khi trạng thái AuthContext thay đổi ngay trên trang /recipes/502 [UI-RECIPES-0126] |
| 4 | **Mô tả kiểm thử** | Kiểm thử trang chi tiết công thức với vai trò Guest: Kiểm toán đồng bộ phiên đăng nhập khi trạng thái AuthContext thay đổi ngay trên trang /recipes/502. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Khởi tạo phiên Guest (không có Bearer token; gửi includePreviews=true; bài Members gắn badge khóa xem trước).<br>2. Mở /recipes/:id với dữ liệu kiểm thử.<br>3. Kiểm tra DOM nguyên liệu, quy trình, trình phát video, gate khóa và toolbar. |
| 7 | **Dữ liệu để kiểm thử** | route='/recipes/:id'; actor=Guest; isAuthenticated=False; Mount /recipes/502 khi auth đang chuyển trạng thái (useEffect([id]) trên RecipeDetailPage.jsx L64) |
| 8 | **Kết quả mong đợi** | Kiểm toán Senior QA cho Guest: ghi nhận useEffect hiện chỉ phụ thuộc [id]; xác minh nút Retry / điều hướng lại nạp đúng header Authorization của Guest. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RecipesPage.jsx, RecipeDetailPage.jsx, contentPreview.js, recipeVideo.js, safeUrl.js. |

### 127. UI-RECIPES-0127 — /recipes/:id [Guest] — Công thức không tồn tại (HTTP 404) hoặc tham số route không phải số (/recipes/not-a-number) [UI-RECIPES-0127]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 127 |
| 2 | **ID/Mã kiểm thử** | UI-RECIPES-0127 |
| 3 | **Tên kiểm thử** | /recipes/:id [Guest] — Công thức không tồn tại (HTTP 404) hoặc tham số route không phải số (/recipes/not-a-number) [UI-RECIPES-0127] |
| 4 | **Mô tả kiểm thử** | Kiểm thử trang chi tiết công thức với vai trò Guest: Công thức không tồn tại (HTTP 404) hoặc tham số route không phải số (/recipes/not-a-number). |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Khởi tạo phiên Guest (không có Bearer token; gửi includePreviews=true; bài Members gắn badge khóa xem trước).<br>2. Mở /recipes/:id với dữ liệu kiểm thử.<br>3. Kiểm tra DOM nguyên liệu, quy trình, trình phát video, gate khóa và toolbar. |
| 7 | **Dữ liệu để kiểm thử** | route='/recipes/:id'; actor=Guest; isAuthenticated=False; GET /api/recipes/not-a-number -> 404 |
| 8 | **Kết quả mong đợi** | Hiển thị RecipeDetailErrorState (accessDenied=false) cho Guest kèm nút Retry và liên kết quay về /recipes; không văng lỗi runtime. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RecipesPage.jsx, RecipeDetailPage.jsx, contentPreview.js, recipeVideo.js, safeUrl.js. |

### 128. UI-RECIPES-0128 — /recipes/:id [Guest] — Phục hồi sau lỗi mạng / HTTP 500 trên /recipes/501 bằng nút Retry (gọi fetchRecipe()) [UI-RECIPES-0128]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 128 |
| 2 | **ID/Mã kiểm thử** | UI-RECIPES-0128 |
| 3 | **Tên kiểm thử** | /recipes/:id [Guest] — Phục hồi sau lỗi mạng / HTTP 500 trên /recipes/501 bằng nút Retry (gọi fetchRecipe()) [UI-RECIPES-0128] |
| 4 | **Mô tả kiểm thử** | Kiểm thử trang chi tiết công thức với vai trò Guest: Phục hồi sau lỗi mạng / HTTP 500 trên /recipes/501 bằng nút Retry (gọi fetchRecipe()). |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Khởi tạo phiên Guest (không có Bearer token; gửi includePreviews=true; bài Members gắn badge khóa xem trước).<br>2. Mở /recipes/:id với dữ liệu kiểm thử.<br>3. Kiểm tra DOM nguyên liệu, quy trình, trình phát video, gate khóa và toolbar. |
| 7 | **Dữ liệu để kiểm thử** | route='/recipes/:id'; actor=Guest; isAuthenticated=False; Lần 1: GET /recipes/501 -> 500; click Retry -> Lần 2: 200 OK |
| 8 | **Kết quả mong đợi** | Lần 1 hiển thị thông báo lỗi tải chi tiết; khi Guest bấm Retry, fetchRecipe() gửi lại kèm token hiện tại và render thành công bài viết. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RecipesPage.jsx, RecipeDetailPage.jsx, contentPreview.js, recipeVideo.js, safeUrl.js. |

### 129. UI-RECIPES-0129 — /recipes/:id [Guest] — Hiển thị khung xương RecipeDetailSkeleton chống nhảy bố cục (CLS) khi mạng chậm [UI-RECIPES-0129]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 129 |
| 2 | **ID/Mã kiểm thử** | UI-RECIPES-0129 |
| 3 | **Tên kiểm thử** | /recipes/:id [Guest] — Hiển thị khung xương RecipeDetailSkeleton chống nhảy bố cục (CLS) khi mạng chậm [UI-RECIPES-0129] |
| 4 | **Mô tả kiểm thử** | Kiểm thử trang chi tiết công thức với vai trò Guest: Hiển thị khung xương RecipeDetailSkeleton chống nhảy bố cục (CLS) khi mạng chậm. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Khởi tạo phiên Guest (không có Bearer token; gửi includePreviews=true; bài Members gắn badge khóa xem trước).<br>2. Mở /recipes/:id với dữ liệu kiểm thử.<br>3. Kiểm tra DOM nguyên liệu, quy trình, trình phát video, gate khóa và toolbar. |
| 7 | **Dữ liệu để kiểm thử** | route='/recipes/:id'; actor=Guest; isAuthenticated=False; GET /api/recipes/501 trễ 900ms |
| 8 | **Kết quả mong đợi** | Trong 900ms chờ phản hồi cho Guest, hiển thị RecipeDetailSkeleton giữ ổn định kích thước vùng hero và 2 cột trước khi đổ dữ liệu thật. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RecipesPage.jsx, RecipeDetailPage.jsx, contentPreview.js, recipeVideo.js, safeUrl.js. |

### 130. UI-RECIPES-0130 — /recipes/:id [Guest] — Phân tích danh sách nguyên liệu phân tách bằng xuống dòng CRLF/LF và dấu chấm tròn '•' [UI-RECIPES-0130]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 130 |
| 2 | **ID/Mã kiểm thử** | UI-RECIPES-0130 |
| 3 | **Tên kiểm thử** | /recipes/:id [Guest] — Phân tích danh sách nguyên liệu phân tách bằng xuống dòng CRLF/LF và dấu chấm tròn '•' [UI-RECIPES-0130] |
| 4 | **Mô tả kiểm thử** | Kiểm thử trang chi tiết công thức với vai trò Guest: Phân tích danh sách nguyên liệu phân tách bằng xuống dòng CRLF/LF và dấu chấm tròn '•'. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Khởi tạo phiên Guest (không có Bearer token; gửi includePreviews=true; bài Members gắn badge khóa xem trước).<br>2. Mở /recipes/:id với dữ liệu kiểm thử.<br>3. Kiểm tra DOM nguyên liệu, quy trình, trình phát video, gate khóa và toolbar. |
| 7 | **Dữ liệu để kiểm thử** | route='/recipes/:id'; actor=Guest; isAuthenticated=False; ingredients='• 200g Gạo Arborio\r\n• 50g Bơ lạt\n• 100ml Vang trắng\n• 1g Nghệ tây' |
| 8 | **Kết quả mong đợi** | parseIngredientList tách chuẩn 4 mục; chế độ xem trước chỉ hiển thị Math.ceil(4*0.3)=2 mục đầu. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RecipesPage.jsx, RecipeDetailPage.jsx, contentPreview.js, recipeVideo.js, safeUrl.js. |

### 131. UI-RECIPES-0131 — /recipes/:id [Guest] — Bảo toàn dấu phẩy nằm trong ngoặc đơn nguyên liệu (regex /,(?![^(]*\))/) trên dòng đơn [UI-RECIPES-0131]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 131 |
| 2 | **ID/Mã kiểm thử** | UI-RECIPES-0131 |
| 3 | **Tên kiểm thử** | /recipes/:id [Guest] — Bảo toàn dấu phẩy nằm trong ngoặc đơn nguyên liệu (regex /,(?![^(]*\))/) trên dòng đơn [UI-RECIPES-0131] |
| 4 | **Mô tả kiểm thử** | Kiểm thử trang chi tiết công thức với vai trò Guest: Bảo toàn dấu phẩy nằm trong ngoặc đơn nguyên liệu (regex /,(?![^(]*\))/) trên dòng đơn. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Khởi tạo phiên Guest (không có Bearer token; gửi includePreviews=true; bài Members gắn badge khóa xem trước).<br>2. Mở /recipes/:id với dữ liệu kiểm thử.<br>3. Kiểm tra DOM nguyên liệu, quy trình, trình phát video, gate khóa và toolbar. |
| 7 | **Dữ liệu để kiểm thử** | route='/recipes/:id'; actor=Guest; isAuthenticated=False; ingredients='200g Bò Wagyu (thái mỏng, ướp tiêu), 10g Muối biển, 5g Tiêu đen, 15ml Dầu nấm' |
| 8 | **Kết quả mong đợi** | Cụm '200g Bò Wagyu (thái mỏng, ướp tiêu)' không bị xé đôi; bản xem trước hiển thị 2/4 nguyên liệu đầu. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RecipesPage.jsx, RecipeDetailPage.jsx, contentPreview.js, recipeVideo.js, safeUrl.js. |

### 132. UI-RECIPES-0132 — /recipes/:id [Guest] — Xử lý công thức chỉ viết thành 1 đoạn văn dài duy nhất (single-paragraph fallback sang splitHalfText) [UI-RECIPES-0132]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 132 |
| 2 | **ID/Mã kiểm thử** | UI-RECIPES-0132 |
| 3 | **Tên kiểm thử** | /recipes/:id [Guest] — Xử lý công thức chỉ viết thành 1 đoạn văn dài duy nhất (single-paragraph fallback sang splitHalfText) [UI-RECIPES-0132] |
| 4 | **Mô tả kiểm thử** | Kiểm thử trang chi tiết công thức với vai trò Guest: Xử lý công thức chỉ viết thành 1 đoạn văn dài duy nhất (single-paragraph fallback sang splitHalfText). |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Khởi tạo phiên Guest (không có Bearer token; gửi includePreviews=true; bài Members gắn badge khóa xem trước).<br>2. Mở /recipes/:id với dữ liệu kiểm thử.<br>3. Kiểm tra DOM nguyên liệu, quy trình, trình phát video, gate khóa và toolbar. |
| 7 | **Dữ liệu để kiểm thử** | route='/recipes/:id'; actor=Guest; isAuthenticated=False; cookingProcedure gồm 1 đoạn 4 câu cân đối không xuống dòng |
| 8 | **Kết quả mong đợi** | Chế độ xem trước kích hoạt splitHalfText giữ câu trong ngưỡng tỷ lệ [0.15, 0.60] kèm đoạn teaser mờ. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RecipesPage.jsx, RecipeDetailPage.jsx, contentPreview.js, recipeVideo.js, safeUrl.js. |

### 133. UI-RECIPES-0133 — /recipes/:id [Guest] — Xử lý biên văn bản chỉ có đúng 2 từ khi từ đầu rất ngắn trong bộ cắt preview [UI-RECIPES-0133]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 133 |
| 2 | **ID/Mã kiểm thử** | UI-RECIPES-0133 |
| 3 | **Tên kiểm thử** | /recipes/:id [Guest] — Xử lý biên văn bản chỉ có đúng 2 từ khi từ đầu rất ngắn trong bộ cắt preview [UI-RECIPES-0133] |
| 4 | **Mô tả kiểm thử** | Kiểm thử trang chi tiết công thức với vai trò Guest: Xử lý biên văn bản chỉ có đúng 2 từ khi từ đầu rất ngắn trong bộ cắt preview. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Khởi tạo phiên Guest (không có Bearer token; gửi includePreviews=true; bài Members gắn badge khóa xem trước).<br>2. Mở /recipes/:id với dữ liệu kiểm thử.<br>3. Kiểm tra DOM nguyên liệu, quy trình, trình phát video, gate khóa và toolbar. |
| 7 | **Dữ liệu để kiểm thử** | route='/recipes/:id'; actor=Guest; isAuthenticated=False; cookingProcedure='Đun sôi_lăn_tăn_120_phút_với_lửa_nhỏ' |
| 8 | **Kết quả mong đợi** | splitHalfText kẹp splitWordIndex = words.length - 1 = 1 và gắn '...', đảm bảo luôn ẩn từ thứ hai ở chế độ preview. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RecipesPage.jsx, RecipeDetailPage.jsx, contentPreview.js, recipeVideo.js, safeUrl.js. |

### 134. UI-RECIPES-0134 — /recipes/:id [Guest] — Chống thực thi Stored XSS trong Tiêu đề, Nguyên liệu và Quy trình nấu [UI-RECIPES-0134]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 134 |
| 2 | **ID/Mã kiểm thử** | UI-RECIPES-0134 |
| 3 | **Tên kiểm thử** | /recipes/:id [Guest] — Chống thực thi Stored XSS trong Tiêu đề, Nguyên liệu và Quy trình nấu [UI-RECIPES-0134] |
| 4 | **Mô tả kiểm thử** | Kiểm thử trang chi tiết công thức với vai trò Guest: Chống thực thi Stored XSS trong Tiêu đề, Nguyên liệu và Quy trình nấu. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Khởi tạo phiên Guest (không có Bearer token; gửi includePreviews=true; bài Members gắn badge khóa xem trước).<br>2. Mở /recipes/:id với dữ liệu kiểm thử.<br>3. Kiểm tra DOM nguyên liệu, quy trình, trình phát video, gate khóa và toolbar. |
| 7 | **Dữ liệu để kiểm thử** | route='/recipes/:id'; actor=Guest; isAuthenticated=False; title='<script>alert(1)</script> Risotto'; ingredients='<img src=x onerror=alert(2)>' |
| 8 | **Kết quả mong đợi** | Trên phiên Guest, React escape hoàn toàn chuỗi HTML/script thành văn bản hiển thị an toàn, 0 thực thi mã độc. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RecipesPage.jsx, RecipeDetailPage.jsx, contentPreview.js, recipeVideo.js, safeUrl.js. |

### 135. UI-RECIPES-0135 — /recipes/:id [Guest] — Chống vỡ bố cục 2 cột Ingredients / Procedure khi gặp chuỗi văn bản dài 10.000 ký tự [UI-RECIPES-0135]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 135 |
| 2 | **ID/Mã kiểm thử** | UI-RECIPES-0135 |
| 3 | **Tên kiểm thử** | /recipes/:id [Guest] — Chống vỡ bố cục 2 cột Ingredients / Procedure khi gặp chuỗi văn bản dài 10.000 ký tự [UI-RECIPES-0135] |
| 4 | **Mô tả kiểm thử** | Kiểm thử trang chi tiết công thức với vai trò Guest: Chống vỡ bố cục 2 cột Ingredients / Procedure khi gặp chuỗi văn bản dài 10.000 ký tự. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Khởi tạo phiên Guest (không có Bearer token; gửi includePreviews=true; bài Members gắn badge khóa xem trước).<br>2. Mở /recipes/:id với dữ liệu kiểm thử.<br>3. Kiểm tra DOM nguyên liệu, quy trình, trình phát video, gate khóa và toolbar. |
| 7 | **Dữ liệu để kiểm thử** | route='/recipes/:id'; actor=Guest; isAuthenticated=False; 10.000 ký tự Unicode liên tiếp trong nguyên liệu và bước làm |
| 8 | **Kết quả mong đợi** | Bố cục 2 cột trên phiên Guest tự ngắt dòng gọn gàng, không đè lên thanh RecipeDetailToolbar hay phần bình luận. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RecipesPage.jsx, RecipeDetailPage.jsx, contentPreview.js, recipeVideo.js, safeUrl.js. |

### 136. UI-RECIPES-0136 — /recipes/:id [Guest] — Sao chép liên kết bài viết (Copy Link -> clipboard + POST /api/recipes/:id/share channel='link') [UI-RECIPES-0136]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 136 |
| 2 | **ID/Mã kiểm thử** | UI-RECIPES-0136 |
| 3 | **Tên kiểm thử** | /recipes/:id [Guest] — Sao chép liên kết bài viết (Copy Link -> clipboard + POST /api/recipes/:id/share channel='link') [UI-RECIPES-0136] |
| 4 | **Mô tả kiểm thử** | Kiểm thử trang chi tiết công thức với vai trò Guest: Sao chép liên kết bài viết (Copy Link -> clipboard + POST /api/recipes/:id/share channel='link'). |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Khởi tạo phiên Guest (không có Bearer token; gửi includePreviews=true; bài Members gắn badge khóa xem trước).<br>2. Mở /recipes/:id với dữ liệu kiểm thử.<br>3. Kiểm tra DOM nguyên liệu, quy trình, trình phát video, gate khóa và toolbar. |
| 7 | **Dữ liệu để kiểm thử** | route='/recipes/:id'; actor=Guest; isAuthenticated=False; Click Copy Link trên RecipeDetailToolbar (recipeId=501) |
| 8 | **Kết quả mong đợi** | Sao chép URL vào clipboard cho Guest, hiện xác nhận 'Copied' trong 3000ms và cập nhật shareCount từ phản hồi API. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RecipesPage.jsx, RecipeDetailPage.jsx, contentPreview.js, recipeVideo.js, safeUrl.js. |

### 137. UI-RECIPES-0137 — /recipes/:id [Guest] — Chia sẻ lên Facebook (window.open sharer URL đã encode + POST /api/recipes/:id/share channel='facebook') [UI-RECIPES-0137]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 137 |
| 2 | **ID/Mã kiểm thử** | UI-RECIPES-0137 |
| 3 | **Tên kiểm thử** | /recipes/:id [Guest] — Chia sẻ lên Facebook (window.open sharer URL đã encode + POST /api/recipes/:id/share channel='facebook') [UI-RECIPES-0137] |
| 4 | **Mô tả kiểm thử** | Kiểm thử trang chi tiết công thức với vai trò Guest: Chia sẻ lên Facebook (window.open sharer URL đã encode + POST /api/recipes/:id/share channel='facebook'). |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Khởi tạo phiên Guest (không có Bearer token; gửi includePreviews=true; bài Members gắn badge khóa xem trước).<br>2. Mở /recipes/:id với dữ liệu kiểm thử.<br>3. Kiểm tra DOM nguyên liệu, quy trình, trình phát video, gate khóa và toolbar. |
| 7 | **Dữ liệu để kiểm thử** | route='/recipes/:id'; actor=Guest; isAuthenticated=False; Click Share Facebook trên RecipeDetailToolbar (recipeId=501) |
| 8 | **Kết quả mong đợi** | Mở popup facebook.com/sharer/sharer.php?u=... an toàn và tăng shareCount trên giao diện của Guest. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RecipesPage.jsx, RecipeDetailPage.jsx, contentPreview.js, recipeVideo.js, safeUrl.js. |

### 138. UI-RECIPES-0138 — /recipes/:id [Guest] — Suy giảm êm ái khi API ghi nhận lượt chia sẻ (/share) trả lỗi 500 hoặc timeout [UI-RECIPES-0138]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 138 |
| 2 | **ID/Mã kiểm thử** | UI-RECIPES-0138 |
| 3 | **Tên kiểm thử** | /recipes/:id [Guest] — Suy giảm êm ái khi API ghi nhận lượt chia sẻ (/share) trả lỗi 500 hoặc timeout [UI-RECIPES-0138] |
| 4 | **Mô tả kiểm thử** | Kiểm thử trang chi tiết công thức với vai trò Guest: Suy giảm êm ái khi API ghi nhận lượt chia sẻ (/share) trả lỗi 500 hoặc timeout. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Khởi tạo phiên Guest (không có Bearer token; gửi includePreviews=true; bài Members gắn badge khóa xem trước).<br>2. Mở /recipes/:id với dữ liệu kiểm thử.<br>3. Kiểm tra DOM nguyên liệu, quy trình, trình phát video, gate khóa và toolbar. |
| 7 | **Dữ liệu để kiểm thử** | route='/recipes/:id'; actor=Guest; isAuthenticated=False; POST /api/recipes/501/share -> HTTP 500 |
| 8 | **Kết quả mong đợi** | Thao tác copy link trên trình duyệt của Guest vẫn hoàn tất, lỗi tăng bộ đếm được bắt gọn không làm sập trang chi tiết. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RecipesPage.jsx, RecipeDetailPage.jsx, contentPreview.js, recipeVideo.js, safeUrl.js. |

### 139. UI-RECIPES-0139 — /recipes/:id [Guest] — Hiển thị trình phát video Masterclass (contentType='VIDEO') theo tầng quyền truy cập [UI-RECIPES-0139]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 139 |
| 2 | **ID/Mã kiểm thử** | UI-RECIPES-0139 |
| 3 | **Tên kiểm thử** | /recipes/:id [Guest] — Hiển thị trình phát video Masterclass (contentType='VIDEO') theo tầng quyền truy cập [UI-RECIPES-0139] |
| 4 | **Mô tả kiểm thử** | Kiểm thử trang chi tiết công thức với vai trò Guest: Hiển thị trình phát video Masterclass (contentType='VIDEO') theo tầng quyền truy cập. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Khởi tạo phiên Guest (không có Bearer token; gửi includePreviews=true; bài Members gắn badge khóa xem trước).<br>2. Mở /recipes/:id với dữ liệu kiểm thử.<br>3. Kiểm tra DOM nguyên liệu, quy trình, trình phát video, gate khóa và toolbar. |
| 7 | **Dữ liệu để kiểm thử** | route='/recipes/:id'; actor=Guest; isAuthenticated=False; recipeId=502; isFree=false; contentType='VIDEO'; videoUrl='https://www.youtube.com/watch?v=dQw4w9WgXcQ' |
| 8 | **Kết quả mong đợi** | Ở trạng thái xem trước của Guest: ẩn iframe YouTube thật, chỉ render khung khóa RecipeLockedStream mời nâng cấp/gia hạn. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RecipesPage.jsx, RecipeDetailPage.jsx, contentPreview.js, recipeVideo.js, safeUrl.js. |

### 140. UI-RECIPES-0140 — /recipes/:id [Guest] — Chế độ In ấn Dossier 5 sao (@media print) trên bài viết đang mở [UI-RECIPES-0140]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 140 |
| 2 | **ID/Mã kiểm thử** | UI-RECIPES-0140 |
| 3 | **Tên kiểm thử** | /recipes/:id [Guest] — Chế độ In ấn Dossier 5 sao (@media print) trên bài viết đang mở [UI-RECIPES-0140] |
| 4 | **Mô tả kiểm thử** | Kiểm thử trang chi tiết công thức với vai trò Guest: Chế độ In ấn Dossier 5 sao (@media print) trên bài viết đang mở. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Khởi tạo phiên Guest (không có Bearer token; gửi includePreviews=true; bài Members gắn badge khóa xem trước).<br>2. Mở /recipes/:id với dữ liệu kiểm thử.<br>3. Kiểm tra DOM nguyên liệu, quy trình, trình phát video, gate khóa và toolbar. |
| 7 | **Dữ liệu để kiểm thử** | route='/recipes/:id'; actor=Guest; isAuthenticated=False; Kích hoạt lệnh in trên /recipes/501 (Free) và /recipes/502 (Paid) |
| 8 | **Kết quả mong đợi** | Hiện watermark 'Official Culinary Dossier'; với bài Paid ở chế độ preview vẫn chỉ in được phần 30% đã lộ, không thể dùng lệnh Print để xem trộm 70% còn lại! |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RecipesPage.jsx, RecipeDetailPage.jsx, contentPreview.js, recipeVideo.js, safeUrl.js. |

### 141. UI-RECIPES-0141 — /recipes/:id [Member active] — Xem chi tiết công thức Miễn phí (isFree=true, recipeId=501) với đầy đủ nguyên liệu và quy trình [UI-RECIPES-0141]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 141 |
| 2 | **ID/Mã kiểm thử** | UI-RECIPES-0141 |
| 3 | **Tên kiểm thử** | /recipes/:id [Member active] — Xem chi tiết công thức Miễn phí (isFree=true, recipeId=501) với đầy đủ nguyên liệu và quy trình [UI-RECIPES-0141] |
| 4 | **Mô tả kiểm thử** | Kiểm thử trang chi tiết công thức với vai trò Member active: Xem chi tiết công thức Miễn phí (isFree=true, recipeId=501) với đầy đủ nguyên liệu và quy trình. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Khởi tạo phiên Member active (Bearer JWT MEMBER còn hạn; không gửi includePreviews; mở khóa toàn bộ bài Members).<br>2. Mở /recipes/:id với dữ liệu kiểm thử.<br>3. Kiểm tra DOM nguyên liệu, quy trình, trình phát video, gate khóa và toolbar. |
| 7 | **Dữ liệu để kiểm thử** | route='/recipes/:id'; actor=Member active; isAuthenticated=True; recipeId=501; isFree=true; accessLevel='FULL' |
| 8 | **Kết quả mong đợi** | Cho phép Member active đọc 100% nguyên liệu, 100% bước nấu và xem video hướng dẫn (nếu có); tuyệt đối không hiện PreviewGateCard. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RecipesPage.jsx, RecipeDetailPage.jsx, contentPreview.js, recipeVideo.js, safeUrl.js. |

### 142. UI-RECIPES-0142 — /recipes/:id [Member active] — Truy cập công thức Trả phí (isFree=false, recipeId=502) theo phản hồi phân quyền chuẩn của server [UI-RECIPES-0142]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 142 |
| 2 | **ID/Mã kiểm thử** | UI-RECIPES-0142 |
| 3 | **Tên kiểm thử** | /recipes/:id [Member active] — Truy cập công thức Trả phí (isFree=false, recipeId=502) theo phản hồi phân quyền chuẩn của server [UI-RECIPES-0142] |
| 4 | **Mô tả kiểm thử** | Kiểm thử trang chi tiết công thức với vai trò Member active: Truy cập công thức Trả phí (isFree=false, recipeId=502) theo phản hồi phân quyền chuẩn của server. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Khởi tạo phiên Member active (Bearer JWT MEMBER còn hạn; không gửi includePreviews; mở khóa toàn bộ bài Members).<br>2. Mở /recipes/:id với dữ liệu kiểm thử.<br>3. Kiểm tra DOM nguyên liệu, quy trình, trình phát video, gate khóa và toolbar. |
| 7 | **Dữ liệu để kiểm thử** | route='/recipes/:id'; actor=Member active; isAuthenticated=True; recipeId=502; isFree=false; 10 nguyên liệu, 10 bước nấu, có videoUrl |
| 8 | **Kết quả mong đợi** | Member còn hạn (Active): accessLevel='FULL' -> hiển thị 100% nguyên liệu, toàn bộ quy trình nấu, phát video bài học đầy đủ và ẩn hoàn toàn PreviewGateCard. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RecipesPage.jsx, RecipeDetailPage.jsx, contentPreview.js, recipeVideo.js, safeUrl.js. |

### 143. UI-RECIPES-0143 — /recipes/:id [Member active] — Cơ chế chống cắt đúp 30% (shouldClientTruncate = isPreview && !recipe.isContentTruncated) trên bài Paid [UI-RECIPES-0143]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 143 |
| 2 | **ID/Mã kiểm thử** | UI-RECIPES-0143 |
| 3 | **Tên kiểm thử** | /recipes/:id [Member active] — Cơ chế chống cắt đúp 30% (shouldClientTruncate = isPreview && !recipe.isContentTruncated) trên bài Paid [UI-RECIPES-0143] |
| 4 | **Mô tả kiểm thử** | Kiểm thử trang chi tiết công thức với vai trò Member active: Cơ chế chống cắt đúp 30% (shouldClientTruncate = isPreview && !recipe.isContentTruncated) trên bài Paid. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Khởi tạo phiên Member active (Bearer JWT MEMBER còn hạn; không gửi includePreviews; mở khóa toàn bộ bài Members).<br>2. Mở /recipes/:id với dữ liệu kiểm thử.<br>3. Kiểm tra DOM nguyên liệu, quy trình, trình phát video, gate khóa và toolbar. |
| 7 | **Dữ liệu để kiểm thử** | route='/recipes/:id'; actor=Member active; isAuthenticated=True; recipeId=502; server trả isContentTruncated=true khi PREVIEW hoặc false khi FULL |
| 8 | **Kết quả mong đợi** | Member active nhận accessLevel='FULL' (isPreview=false) nên buildHalfPreview giữ nguyên trọn vẹn 10/10 nguyên liệu và 10/10 bước nấu. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RecipesPage.jsx, RecipeDetailPage.jsx, contentPreview.js, recipeVideo.js, safeUrl.js. |

### 144. UI-RECIPES-0144 — /recipes/:id [Member active] — Fallback cắt 30% phía Client khi payload bài Paid chưa gắn cờ isContentTruncated (isContentTruncated=false) [UI-RECIPES-0144]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 144 |
| 2 | **ID/Mã kiểm thử** | UI-RECIPES-0144 |
| 3 | **Tên kiểm thử** | /recipes/:id [Member active] — Fallback cắt 30% phía Client khi payload bài Paid chưa gắn cờ isContentTruncated (isContentTruncated=false) [UI-RECIPES-0144] |
| 4 | **Mô tả kiểm thử** | Kiểm thử trang chi tiết công thức với vai trò Member active: Fallback cắt 30% phía Client khi payload bài Paid chưa gắn cờ isContentTruncated (isContentTruncated=false). |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Khởi tạo phiên Member active (Bearer JWT MEMBER còn hạn; không gửi includePreviews; mở khóa toàn bộ bài Members).<br>2. Mở /recipes/:id với dữ liệu kiểm thử.<br>3. Kiểm tra DOM nguyên liệu, quy trình, trình phát video, gate khóa và toolbar. |
| 7 | **Dữ liệu để kiểm thử** | route='/recipes/:id'; actor=Member active; isAuthenticated=True; recipeId=502; isFree=false; isContentTruncated=false; 10 nguyên liệu, 10 bước |
| 8 | **Kết quả mong đợi** | Với Member active có quyền FULL: isPreview=false nên không kích hoạt cắt client, hiển thị đủ 10 mục. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RecipesPage.jsx, RecipeDetailPage.jsx, contentPreview.js, recipeVideo.js, safeUrl.js. |

### 145. UI-RECIPES-0145 — /recipes/:id [Member active] — Xử lý khi endpoint GET /api/recipes/502 trả thẳng mã HTTP 403 Forbidden [UI-RECIPES-0145]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 145 |
| 2 | **ID/Mã kiểm thử** | UI-RECIPES-0145 |
| 3 | **Tên kiểm thử** | /recipes/:id [Member active] — Xử lý khi endpoint GET /api/recipes/502 trả thẳng mã HTTP 403 Forbidden [UI-RECIPES-0145] |
| 4 | **Mô tả kiểm thử** | Kiểm thử trang chi tiết công thức với vai trò Member active: Xử lý khi endpoint GET /api/recipes/502 trả thẳng mã HTTP 403 Forbidden. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Khởi tạo phiên Member active (Bearer JWT MEMBER còn hạn; không gửi includePreviews; mở khóa toàn bộ bài Members).<br>2. Mở /recipes/:id với dữ liệu kiểm thử.<br>3. Kiểm tra DOM nguyên liệu, quy trình, trình phát video, gate khóa và toolbar. |
| 7 | **Dữ liệu để kiểm thử** | route='/recipes/:id'; actor=Member active; isAuthenticated=True; GET /api/recipes/502 -> HTTP 403 Forbidden |
| 8 | **Kết quả mong đợi** | Render RecipeDetailErrorState (accessDenied=true) cho Member active đã đăng nhập kèm hướng dẫn kiểm tra/gia hạn gói thành viên mà không đẩy nhầm sang form tạo tài khoản mới. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RecipesPage.jsx, RecipeDetailPage.jsx, contentPreview.js, recipeVideo.js, safeUrl.js. |

### 146. UI-RECIPES-0146 — /recipes/:id [Member active] — Kiểm toán đồng bộ phiên đăng nhập khi trạng thái AuthContext thay đổi ngay trên trang /recipes/502 [UI-RECIPES-0146]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 146 |
| 2 | **ID/Mã kiểm thử** | UI-RECIPES-0146 |
| 3 | **Tên kiểm thử** | /recipes/:id [Member active] — Kiểm toán đồng bộ phiên đăng nhập khi trạng thái AuthContext thay đổi ngay trên trang /recipes/502 [UI-RECIPES-0146] |
| 4 | **Mô tả kiểm thử** | Kiểm thử trang chi tiết công thức với vai trò Member active: Kiểm toán đồng bộ phiên đăng nhập khi trạng thái AuthContext thay đổi ngay trên trang /recipes/502. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Khởi tạo phiên Member active (Bearer JWT MEMBER còn hạn; không gửi includePreviews; mở khóa toàn bộ bài Members).<br>2. Mở /recipes/:id với dữ liệu kiểm thử.<br>3. Kiểm tra DOM nguyên liệu, quy trình, trình phát video, gate khóa và toolbar. |
| 7 | **Dữ liệu để kiểm thử** | route='/recipes/:id'; actor=Member active; isAuthenticated=True; Mount /recipes/502 khi auth đang chuyển trạng thái (useEffect([id]) trên RecipeDetailPage.jsx L64) |
| 8 | **Kết quả mong đợi** | Kiểm toán Senior QA cho Member active: ghi nhận useEffect hiện chỉ phụ thuộc [id]; xác minh nút Retry / điều hướng lại nạp đúng header Authorization của Member active. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RecipesPage.jsx, RecipeDetailPage.jsx, contentPreview.js, recipeVideo.js, safeUrl.js. |

### 147. UI-RECIPES-0147 — /recipes/:id [Member active] — Công thức không tồn tại (HTTP 404) hoặc tham số route không phải số (/recipes/not-a-number) [UI-RECIPES-0147]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 147 |
| 2 | **ID/Mã kiểm thử** | UI-RECIPES-0147 |
| 3 | **Tên kiểm thử** | /recipes/:id [Member active] — Công thức không tồn tại (HTTP 404) hoặc tham số route không phải số (/recipes/not-a-number) [UI-RECIPES-0147] |
| 4 | **Mô tả kiểm thử** | Kiểm thử trang chi tiết công thức với vai trò Member active: Công thức không tồn tại (HTTP 404) hoặc tham số route không phải số (/recipes/not-a-number). |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Khởi tạo phiên Member active (Bearer JWT MEMBER còn hạn; không gửi includePreviews; mở khóa toàn bộ bài Members).<br>2. Mở /recipes/:id với dữ liệu kiểm thử.<br>3. Kiểm tra DOM nguyên liệu, quy trình, trình phát video, gate khóa và toolbar. |
| 7 | **Dữ liệu để kiểm thử** | route='/recipes/:id'; actor=Member active; isAuthenticated=True; GET /api/recipes/not-a-number -> 404 |
| 8 | **Kết quả mong đợi** | Hiển thị RecipeDetailErrorState (accessDenied=false) cho Member active kèm nút Retry và liên kết quay về /recipes; không văng lỗi runtime. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RecipesPage.jsx, RecipeDetailPage.jsx, contentPreview.js, recipeVideo.js, safeUrl.js. |

### 148. UI-RECIPES-0148 — /recipes/:id [Member active] — Phục hồi sau lỗi mạng / HTTP 500 trên /recipes/501 bằng nút Retry (gọi fetchRecipe()) [UI-RECIPES-0148]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 148 |
| 2 | **ID/Mã kiểm thử** | UI-RECIPES-0148 |
| 3 | **Tên kiểm thử** | /recipes/:id [Member active] — Phục hồi sau lỗi mạng / HTTP 500 trên /recipes/501 bằng nút Retry (gọi fetchRecipe()) [UI-RECIPES-0148] |
| 4 | **Mô tả kiểm thử** | Kiểm thử trang chi tiết công thức với vai trò Member active: Phục hồi sau lỗi mạng / HTTP 500 trên /recipes/501 bằng nút Retry (gọi fetchRecipe()). |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Khởi tạo phiên Member active (Bearer JWT MEMBER còn hạn; không gửi includePreviews; mở khóa toàn bộ bài Members).<br>2. Mở /recipes/:id với dữ liệu kiểm thử.<br>3. Kiểm tra DOM nguyên liệu, quy trình, trình phát video, gate khóa và toolbar. |
| 7 | **Dữ liệu để kiểm thử** | route='/recipes/:id'; actor=Member active; isAuthenticated=True; Lần 1: GET /recipes/501 -> 500; click Retry -> Lần 2: 200 OK |
| 8 | **Kết quả mong đợi** | Lần 1 hiển thị thông báo lỗi tải chi tiết; khi Member active bấm Retry, fetchRecipe() gửi lại kèm token hiện tại và render thành công bài viết. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RecipesPage.jsx, RecipeDetailPage.jsx, contentPreview.js, recipeVideo.js, safeUrl.js. |

### 149. UI-RECIPES-0149 — /recipes/:id [Member active] — Hiển thị khung xương RecipeDetailSkeleton chống nhảy bố cục (CLS) khi mạng chậm [UI-RECIPES-0149]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 149 |
| 2 | **ID/Mã kiểm thử** | UI-RECIPES-0149 |
| 3 | **Tên kiểm thử** | /recipes/:id [Member active] — Hiển thị khung xương RecipeDetailSkeleton chống nhảy bố cục (CLS) khi mạng chậm [UI-RECIPES-0149] |
| 4 | **Mô tả kiểm thử** | Kiểm thử trang chi tiết công thức với vai trò Member active: Hiển thị khung xương RecipeDetailSkeleton chống nhảy bố cục (CLS) khi mạng chậm. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Khởi tạo phiên Member active (Bearer JWT MEMBER còn hạn; không gửi includePreviews; mở khóa toàn bộ bài Members).<br>2. Mở /recipes/:id với dữ liệu kiểm thử.<br>3. Kiểm tra DOM nguyên liệu, quy trình, trình phát video, gate khóa và toolbar. |
| 7 | **Dữ liệu để kiểm thử** | route='/recipes/:id'; actor=Member active; isAuthenticated=True; GET /api/recipes/501 trễ 900ms |
| 8 | **Kết quả mong đợi** | Trong 900ms chờ phản hồi cho Member active, hiển thị RecipeDetailSkeleton giữ ổn định kích thước vùng hero và 2 cột trước khi đổ dữ liệu thật. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RecipesPage.jsx, RecipeDetailPage.jsx, contentPreview.js, recipeVideo.js, safeUrl.js. |

### 150. UI-RECIPES-0150 — /recipes/:id [Member active] — Phân tích danh sách nguyên liệu phân tách bằng xuống dòng CRLF/LF và dấu chấm tròn '•' [UI-RECIPES-0150]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 150 |
| 2 | **ID/Mã kiểm thử** | UI-RECIPES-0150 |
| 3 | **Tên kiểm thử** | /recipes/:id [Member active] — Phân tích danh sách nguyên liệu phân tách bằng xuống dòng CRLF/LF và dấu chấm tròn '•' [UI-RECIPES-0150] |
| 4 | **Mô tả kiểm thử** | Kiểm thử trang chi tiết công thức với vai trò Member active: Phân tích danh sách nguyên liệu phân tách bằng xuống dòng CRLF/LF và dấu chấm tròn '•'. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Khởi tạo phiên Member active (Bearer JWT MEMBER còn hạn; không gửi includePreviews; mở khóa toàn bộ bài Members).<br>2. Mở /recipes/:id với dữ liệu kiểm thử.<br>3. Kiểm tra DOM nguyên liệu, quy trình, trình phát video, gate khóa và toolbar. |
| 7 | **Dữ liệu để kiểm thử** | route='/recipes/:id'; actor=Member active; isAuthenticated=True; ingredients='• 200g Gạo Arborio\r\n• 50g Bơ lạt\n• 100ml Vang trắng\n• 1g Nghệ tây' |
| 8 | **Kết quả mong đợi** | parseIngredientList tách chuẩn và hiển thị đủ cả 4 mục sạch khoảng trắng cho Member active. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RecipesPage.jsx, RecipeDetailPage.jsx, contentPreview.js, recipeVideo.js, safeUrl.js. |

### 151. UI-RECIPES-0151 — /recipes/:id [Member active] — Bảo toàn dấu phẩy nằm trong ngoặc đơn nguyên liệu (regex /,(?![^(]*\))/) trên dòng đơn [UI-RECIPES-0151]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 151 |
| 2 | **ID/Mã kiểm thử** | UI-RECIPES-0151 |
| 3 | **Tên kiểm thử** | /recipes/:id [Member active] — Bảo toàn dấu phẩy nằm trong ngoặc đơn nguyên liệu (regex /,(?![^(]*\))/) trên dòng đơn [UI-RECIPES-0151] |
| 4 | **Mô tả kiểm thử** | Kiểm thử trang chi tiết công thức với vai trò Member active: Bảo toàn dấu phẩy nằm trong ngoặc đơn nguyên liệu (regex /,(?![^(]*\))/) trên dòng đơn. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Khởi tạo phiên Member active (Bearer JWT MEMBER còn hạn; không gửi includePreviews; mở khóa toàn bộ bài Members).<br>2. Mở /recipes/:id với dữ liệu kiểm thử.<br>3. Kiểm tra DOM nguyên liệu, quy trình, trình phát video, gate khóa và toolbar. |
| 7 | **Dữ liệu để kiểm thử** | route='/recipes/:id'; actor=Member active; isAuthenticated=True; ingredients='200g Bò Wagyu (thái mỏng, ướp tiêu), 10g Muối biển, 5g Tiêu đen, 15ml Dầu nấm' |
| 8 | **Kết quả mong đợi** | Hiển thị trọn vẹn 4 dòng nguyên liệu cho Member active, bảo toàn nguyên văn phần chú thích trong ngoặc đơn. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RecipesPage.jsx, RecipeDetailPage.jsx, contentPreview.js, recipeVideo.js, safeUrl.js. |

### 152. UI-RECIPES-0152 — /recipes/:id [Member active] — Xử lý công thức chỉ viết thành 1 đoạn văn dài duy nhất (single-paragraph fallback sang splitHalfText) [UI-RECIPES-0152]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 152 |
| 2 | **ID/Mã kiểm thử** | UI-RECIPES-0152 |
| 3 | **Tên kiểm thử** | /recipes/:id [Member active] — Xử lý công thức chỉ viết thành 1 đoạn văn dài duy nhất (single-paragraph fallback sang splitHalfText) [UI-RECIPES-0152] |
| 4 | **Mô tả kiểm thử** | Kiểm thử trang chi tiết công thức với vai trò Member active: Xử lý công thức chỉ viết thành 1 đoạn văn dài duy nhất (single-paragraph fallback sang splitHalfText). |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Khởi tạo phiên Member active (Bearer JWT MEMBER còn hạn; không gửi includePreviews; mở khóa toàn bộ bài Members).<br>2. Mở /recipes/:id với dữ liệu kiểm thử.<br>3. Kiểm tra DOM nguyên liệu, quy trình, trình phát video, gate khóa và toolbar. |
| 7 | **Dữ liệu để kiểm thử** | route='/recipes/:id'; actor=Member active; isAuthenticated=True; cookingProcedure gồm 1 đoạn 4 câu cân đối không xuống dòng |
| 8 | **Kết quả mong đợi** | Với quyền FULL của Member active, đoạn văn 4 câu hiển thị nguyên vẹn không bị cắt câu. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RecipesPage.jsx, RecipeDetailPage.jsx, contentPreview.js, recipeVideo.js, safeUrl.js. |

### 153. UI-RECIPES-0153 — /recipes/:id [Member active] — Xử lý biên văn bản chỉ có đúng 2 từ khi từ đầu rất ngắn trong bộ cắt preview [UI-RECIPES-0153]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 153 |
| 2 | **ID/Mã kiểm thử** | UI-RECIPES-0153 |
| 3 | **Tên kiểm thử** | /recipes/:id [Member active] — Xử lý biên văn bản chỉ có đúng 2 từ khi từ đầu rất ngắn trong bộ cắt preview [UI-RECIPES-0153] |
| 4 | **Mô tả kiểm thử** | Kiểm thử trang chi tiết công thức với vai trò Member active: Xử lý biên văn bản chỉ có đúng 2 từ khi từ đầu rất ngắn trong bộ cắt preview. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Khởi tạo phiên Member active (Bearer JWT MEMBER còn hạn; không gửi includePreviews; mở khóa toàn bộ bài Members).<br>2. Mở /recipes/:id với dữ liệu kiểm thử.<br>3. Kiểm tra DOM nguyên liệu, quy trình, trình phát video, gate khóa và toolbar. |
| 7 | **Dữ liệu để kiểm thử** | route='/recipes/:id'; actor=Member active; isAuthenticated=True; cookingProcedure='Đun sôi_lăn_tăn_120_phút_với_lửa_nhỏ' |
| 8 | **Kết quả mong đợi** | Với quyền FULL của Member active, hiển thị đầy đủ cả cụm 2 từ không gắn '...'. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RecipesPage.jsx, RecipeDetailPage.jsx, contentPreview.js, recipeVideo.js, safeUrl.js. |

### 154. UI-RECIPES-0154 — /recipes/:id [Member active] — Chống thực thi Stored XSS trong Tiêu đề, Nguyên liệu và Quy trình nấu [UI-RECIPES-0154]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 154 |
| 2 | **ID/Mã kiểm thử** | UI-RECIPES-0154 |
| 3 | **Tên kiểm thử** | /recipes/:id [Member active] — Chống thực thi Stored XSS trong Tiêu đề, Nguyên liệu và Quy trình nấu [UI-RECIPES-0154] |
| 4 | **Mô tả kiểm thử** | Kiểm thử trang chi tiết công thức với vai trò Member active: Chống thực thi Stored XSS trong Tiêu đề, Nguyên liệu và Quy trình nấu. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Khởi tạo phiên Member active (Bearer JWT MEMBER còn hạn; không gửi includePreviews; mở khóa toàn bộ bài Members).<br>2. Mở /recipes/:id với dữ liệu kiểm thử.<br>3. Kiểm tra DOM nguyên liệu, quy trình, trình phát video, gate khóa và toolbar. |
| 7 | **Dữ liệu để kiểm thử** | route='/recipes/:id'; actor=Member active; isAuthenticated=True; title='<script>alert(1)</script> Risotto'; ingredients='<img src=x onerror=alert(2)>' |
| 8 | **Kết quả mong đợi** | Trên phiên Member active, React escape hoàn toàn chuỗi HTML/script thành văn bản hiển thị an toàn, 0 thực thi mã độc. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RecipesPage.jsx, RecipeDetailPage.jsx, contentPreview.js, recipeVideo.js, safeUrl.js. |

### 155. UI-RECIPES-0155 — /recipes/:id [Member active] — Chống vỡ bố cục 2 cột Ingredients / Procedure khi gặp chuỗi văn bản dài 10.000 ký tự [UI-RECIPES-0155]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 155 |
| 2 | **ID/Mã kiểm thử** | UI-RECIPES-0155 |
| 3 | **Tên kiểm thử** | /recipes/:id [Member active] — Chống vỡ bố cục 2 cột Ingredients / Procedure khi gặp chuỗi văn bản dài 10.000 ký tự [UI-RECIPES-0155] |
| 4 | **Mô tả kiểm thử** | Kiểm thử trang chi tiết công thức với vai trò Member active: Chống vỡ bố cục 2 cột Ingredients / Procedure khi gặp chuỗi văn bản dài 10.000 ký tự. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Khởi tạo phiên Member active (Bearer JWT MEMBER còn hạn; không gửi includePreviews; mở khóa toàn bộ bài Members).<br>2. Mở /recipes/:id với dữ liệu kiểm thử.<br>3. Kiểm tra DOM nguyên liệu, quy trình, trình phát video, gate khóa và toolbar. |
| 7 | **Dữ liệu để kiểm thử** | route='/recipes/:id'; actor=Member active; isAuthenticated=True; 10.000 ký tự Unicode liên tiếp trong nguyên liệu và bước làm |
| 8 | **Kết quả mong đợi** | Bố cục 2 cột trên phiên Member active tự ngắt dòng gọn gàng, không đè lên thanh RecipeDetailToolbar hay phần bình luận. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RecipesPage.jsx, RecipeDetailPage.jsx, contentPreview.js, recipeVideo.js, safeUrl.js. |

### 156. UI-RECIPES-0156 — /recipes/:id [Member active] — Sao chép liên kết bài viết (Copy Link -> clipboard + POST /api/recipes/:id/share channel='link') [UI-RECIPES-0156]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 156 |
| 2 | **ID/Mã kiểm thử** | UI-RECIPES-0156 |
| 3 | **Tên kiểm thử** | /recipes/:id [Member active] — Sao chép liên kết bài viết (Copy Link -> clipboard + POST /api/recipes/:id/share channel='link') [UI-RECIPES-0156] |
| 4 | **Mô tả kiểm thử** | Kiểm thử trang chi tiết công thức với vai trò Member active: Sao chép liên kết bài viết (Copy Link -> clipboard + POST /api/recipes/:id/share channel='link'). |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Khởi tạo phiên Member active (Bearer JWT MEMBER còn hạn; không gửi includePreviews; mở khóa toàn bộ bài Members).<br>2. Mở /recipes/:id với dữ liệu kiểm thử.<br>3. Kiểm tra DOM nguyên liệu, quy trình, trình phát video, gate khóa và toolbar. |
| 7 | **Dữ liệu để kiểm thử** | route='/recipes/:id'; actor=Member active; isAuthenticated=True; Click Copy Link trên RecipeDetailToolbar (recipeId=501) |
| 8 | **Kết quả mong đợi** | Sao chép URL vào clipboard cho Member active, hiện xác nhận 'Copied' trong 3000ms và cập nhật shareCount từ phản hồi API. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RecipesPage.jsx, RecipeDetailPage.jsx, contentPreview.js, recipeVideo.js, safeUrl.js. |

### 157. UI-RECIPES-0157 — /recipes/:id [Member active] — Chia sẻ lên Facebook (window.open sharer URL đã encode + POST /api/recipes/:id/share channel='facebook') [UI-RECIPES-0157]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 157 |
| 2 | **ID/Mã kiểm thử** | UI-RECIPES-0157 |
| 3 | **Tên kiểm thử** | /recipes/:id [Member active] — Chia sẻ lên Facebook (window.open sharer URL đã encode + POST /api/recipes/:id/share channel='facebook') [UI-RECIPES-0157] |
| 4 | **Mô tả kiểm thử** | Kiểm thử trang chi tiết công thức với vai trò Member active: Chia sẻ lên Facebook (window.open sharer URL đã encode + POST /api/recipes/:id/share channel='facebook'). |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Khởi tạo phiên Member active (Bearer JWT MEMBER còn hạn; không gửi includePreviews; mở khóa toàn bộ bài Members).<br>2. Mở /recipes/:id với dữ liệu kiểm thử.<br>3. Kiểm tra DOM nguyên liệu, quy trình, trình phát video, gate khóa và toolbar. |
| 7 | **Dữ liệu để kiểm thử** | route='/recipes/:id'; actor=Member active; isAuthenticated=True; Click Share Facebook trên RecipeDetailToolbar (recipeId=501) |
| 8 | **Kết quả mong đợi** | Mở popup facebook.com/sharer/sharer.php?u=... an toàn và tăng shareCount trên giao diện của Member active. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RecipesPage.jsx, RecipeDetailPage.jsx, contentPreview.js, recipeVideo.js, safeUrl.js. |

### 158. UI-RECIPES-0158 — /recipes/:id [Member active] — Suy giảm êm ái khi API ghi nhận lượt chia sẻ (/share) trả lỗi 500 hoặc timeout [UI-RECIPES-0158]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 158 |
| 2 | **ID/Mã kiểm thử** | UI-RECIPES-0158 |
| 3 | **Tên kiểm thử** | /recipes/:id [Member active] — Suy giảm êm ái khi API ghi nhận lượt chia sẻ (/share) trả lỗi 500 hoặc timeout [UI-RECIPES-0158] |
| 4 | **Mô tả kiểm thử** | Kiểm thử trang chi tiết công thức với vai trò Member active: Suy giảm êm ái khi API ghi nhận lượt chia sẻ (/share) trả lỗi 500 hoặc timeout. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Khởi tạo phiên Member active (Bearer JWT MEMBER còn hạn; không gửi includePreviews; mở khóa toàn bộ bài Members).<br>2. Mở /recipes/:id với dữ liệu kiểm thử.<br>3. Kiểm tra DOM nguyên liệu, quy trình, trình phát video, gate khóa và toolbar. |
| 7 | **Dữ liệu để kiểm thử** | route='/recipes/:id'; actor=Member active; isAuthenticated=True; POST /api/recipes/501/share -> HTTP 500 |
| 8 | **Kết quả mong đợi** | Thao tác copy link trên trình duyệt của Member active vẫn hoàn tất, lỗi tăng bộ đếm được bắt gọn không làm sập trang chi tiết. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RecipesPage.jsx, RecipeDetailPage.jsx, contentPreview.js, recipeVideo.js, safeUrl.js. |

### 159. UI-RECIPES-0159 — /recipes/:id [Member active] — Hiển thị trình phát video Masterclass (contentType='VIDEO') theo tầng quyền truy cập [UI-RECIPES-0159]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 159 |
| 2 | **ID/Mã kiểm thử** | UI-RECIPES-0159 |
| 3 | **Tên kiểm thử** | /recipes/:id [Member active] — Hiển thị trình phát video Masterclass (contentType='VIDEO') theo tầng quyền truy cập [UI-RECIPES-0159] |
| 4 | **Mô tả kiểm thử** | Kiểm thử trang chi tiết công thức với vai trò Member active: Hiển thị trình phát video Masterclass (contentType='VIDEO') theo tầng quyền truy cập. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Khởi tạo phiên Member active (Bearer JWT MEMBER còn hạn; không gửi includePreviews; mở khóa toàn bộ bài Members).<br>2. Mở /recipes/:id với dữ liệu kiểm thử.<br>3. Kiểm tra DOM nguyên liệu, quy trình, trình phát video, gate khóa và toolbar. |
| 7 | **Dữ liệu để kiểm thử** | route='/recipes/:id'; actor=Member active; isAuthenticated=True; recipeId=502; isFree=false; contentType='VIDEO'; videoUrl='https://www.youtube.com/watch?v=dQw4w9WgXcQ' |
| 8 | **Kết quả mong đợi** | Với quyền FULL của Member active: nhúng iframe https://www.youtube.com/embed/dQw4w9WgXcQ kèm nhãn 'CHEF MASTERCLASS BROADCAST'. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RecipesPage.jsx, RecipeDetailPage.jsx, contentPreview.js, recipeVideo.js, safeUrl.js. |

### 160. UI-RECIPES-0160 — /recipes/:id [Member active] — Chế độ In ấn Dossier 5 sao (@media print) trên bài viết đang mở [UI-RECIPES-0160]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 160 |
| 2 | **ID/Mã kiểm thử** | UI-RECIPES-0160 |
| 3 | **Tên kiểm thử** | /recipes/:id [Member active] — Chế độ In ấn Dossier 5 sao (@media print) trên bài viết đang mở [UI-RECIPES-0160] |
| 4 | **Mô tả kiểm thử** | Kiểm thử trang chi tiết công thức với vai trò Member active: Chế độ In ấn Dossier 5 sao (@media print) trên bài viết đang mở. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Khởi tạo phiên Member active (Bearer JWT MEMBER còn hạn; không gửi includePreviews; mở khóa toàn bộ bài Members).<br>2. Mở /recipes/:id với dữ liệu kiểm thử.<br>3. Kiểm tra DOM nguyên liệu, quy trình, trình phát video, gate khóa và toolbar. |
| 7 | **Dữ liệu để kiểm thử** | route='/recipes/:id'; actor=Member active; isAuthenticated=True; Kích hoạt lệnh in trên /recipes/501 (Free) và /recipes/502 (Paid) |
| 8 | **Kết quả mong đợi** | Hiện watermark 'Official Culinary Dossier' và ẩn các nút tương tác thừa để Member active in trọn vẹn hồ sơ công thức. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RecipesPage.jsx, RecipeDetailPage.jsx, contentPreview.js, recipeVideo.js, safeUrl.js. |

### 161. UI-RECIPES-0161 — /recipes/:id [Member expired] — Xem chi tiết công thức Miễn phí (isFree=true, recipeId=501) với đầy đủ nguyên liệu và quy trình [UI-RECIPES-0161]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 161 |
| 2 | **ID/Mã kiểm thử** | UI-RECIPES-0161 |
| 3 | **Tên kiểm thử** | /recipes/:id [Member expired] — Xem chi tiết công thức Miễn phí (isFree=true, recipeId=501) với đầy đủ nguyên liệu và quy trình [UI-RECIPES-0161] |
| 4 | **Mô tả kiểm thử** | Kiểm thử trang chi tiết công thức với vai trò Member expired: Xem chi tiết công thức Miễn phí (isFree=true, recipeId=501) với đầy đủ nguyên liệu và quy trình. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Khởi tạo phiên Member expired (Bearer JWT MEMBER hết hạn; không gửi includePreviews; server trả bản cắt preview cho bài Paid).<br>2. Mở /recipes/:id với dữ liệu kiểm thử.<br>3. Kiểm tra DOM nguyên liệu, quy trình, trình phát video, gate khóa và toolbar. |
| 7 | **Dữ liệu để kiểm thử** | route='/recipes/:id'; actor=Member expired; isAuthenticated=True; recipeId=501; isFree=true; accessLevel='FULL' |
| 8 | **Kết quả mong đợi** | Cho phép Member expired đọc 100% nguyên liệu, 100% bước nấu và xem video hướng dẫn (nếu có); tuyệt đối không hiện PreviewGateCard. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RecipesPage.jsx, RecipeDetailPage.jsx, contentPreview.js, recipeVideo.js, safeUrl.js. |

### 162. UI-RECIPES-0162 — /recipes/:id [Member expired] — Truy cập công thức Trả phí (isFree=false, recipeId=502) theo phản hồi phân quyền chuẩn của server [UI-RECIPES-0162]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 162 |
| 2 | **ID/Mã kiểm thử** | UI-RECIPES-0162 |
| 3 | **Tên kiểm thử** | /recipes/:id [Member expired] — Truy cập công thức Trả phí (isFree=false, recipeId=502) theo phản hồi phân quyền chuẩn của server [UI-RECIPES-0162] |
| 4 | **Mô tả kiểm thử** | Kiểm thử trang chi tiết công thức với vai trò Member expired: Truy cập công thức Trả phí (isFree=false, recipeId=502) theo phản hồi phân quyền chuẩn của server. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Khởi tạo phiên Member expired (Bearer JWT MEMBER hết hạn; không gửi includePreviews; server trả bản cắt preview cho bài Paid).<br>2. Mở /recipes/:id với dữ liệu kiểm thử.<br>3. Kiểm tra DOM nguyên liệu, quy trình, trình phát video, gate khóa và toolbar. |
| 7 | **Dữ liệu để kiểm thử** | route='/recipes/:id'; actor=Member expired; isAuthenticated=True; recipeId=502; isFree=false; 10 nguyên liệu, 10 bước nấu, có videoUrl |
| 8 | **Kết quả mong đợi** | Member đã hết hạn gói: API trả accessLevel='PREVIEW' hoặc 403 -> UI không bao giờ lộ 70% thân bài trả phí hay video stream, hiển thị cổng khóa hội viên hướng dẫn gia hạn gói tại /profile. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RecipesPage.jsx, RecipeDetailPage.jsx, contentPreview.js, recipeVideo.js, safeUrl.js. |

### 163. UI-RECIPES-0163 — /recipes/:id [Member expired] — Cơ chế chống cắt đúp 30% (shouldClientTruncate = isPreview && !recipe.isContentTruncated) trên bài Paid [UI-RECIPES-0163]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 163 |
| 2 | **ID/Mã kiểm thử** | UI-RECIPES-0163 |
| 3 | **Tên kiểm thử** | /recipes/:id [Member expired] — Cơ chế chống cắt đúp 30% (shouldClientTruncate = isPreview && !recipe.isContentTruncated) trên bài Paid [UI-RECIPES-0163] |
| 4 | **Mô tả kiểm thử** | Kiểm thử trang chi tiết công thức với vai trò Member expired: Cơ chế chống cắt đúp 30% (shouldClientTruncate = isPreview && !recipe.isContentTruncated) trên bài Paid. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Khởi tạo phiên Member expired (Bearer JWT MEMBER hết hạn; không gửi includePreviews; server trả bản cắt preview cho bài Paid).<br>2. Mở /recipes/:id với dữ liệu kiểm thử.<br>3. Kiểm tra DOM nguyên liệu, quy trình, trình phát video, gate khóa và toolbar. |
| 7 | **Dữ liệu để kiểm thử** | route='/recipes/:id'; actor=Member expired; isAuthenticated=True; recipeId=502; server trả isContentTruncated=true khi PREVIEW hoặc false khi FULL |
| 8 | **Kết quả mong đợi** | Vì server đã cắt sẵn 3/10 mục (isContentTruncated=true), client KHÔNG cắt lần 2 (giữ nguyên 3 mục thay vì cắt tiếp còn 1) và hiện PreviewGateCard. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RecipesPage.jsx, RecipeDetailPage.jsx, contentPreview.js, recipeVideo.js, safeUrl.js. |

### 164. UI-RECIPES-0164 — /recipes/:id [Member expired] — Fallback cắt 30% phía Client khi payload bài Paid chưa gắn cờ isContentTruncated (isContentTruncated=false) [UI-RECIPES-0164]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 164 |
| 2 | **ID/Mã kiểm thử** | UI-RECIPES-0164 |
| 3 | **Tên kiểm thử** | /recipes/:id [Member expired] — Fallback cắt 30% phía Client khi payload bài Paid chưa gắn cờ isContentTruncated (isContentTruncated=false) [UI-RECIPES-0164] |
| 4 | **Mô tả kiểm thử** | Kiểm thử trang chi tiết công thức với vai trò Member expired: Fallback cắt 30% phía Client khi payload bài Paid chưa gắn cờ isContentTruncated (isContentTruncated=false). |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Khởi tạo phiên Member expired (Bearer JWT MEMBER hết hạn; không gửi includePreviews; server trả bản cắt preview cho bài Paid).<br>2. Mở /recipes/:id với dữ liệu kiểm thử.<br>3. Kiểm tra DOM nguyên liệu, quy trình, trình phát video, gate khóa và toolbar. |
| 7 | **Dữ liệu để kiểm thử** | route='/recipes/:id'; actor=Member expired; isAuthenticated=True; recipeId=502; isFree=false; isContentTruncated=false; 10 nguyên liệu, 10 bước |
| 8 | **Kết quả mong đợi** | Với Member expired ở chế độ xem trước: buildHalfPreview cắt đúng Math.ceil(10*0.3)=3 mục đầu + tạo hiddenTeaser làm mờ tối đa 65 ký tự. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RecipesPage.jsx, RecipeDetailPage.jsx, contentPreview.js, recipeVideo.js, safeUrl.js. |

### 165. UI-RECIPES-0165 — /recipes/:id [Member expired] — Xử lý khi endpoint GET /api/recipes/502 trả thẳng mã HTTP 403 Forbidden [UI-RECIPES-0165]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 165 |
| 2 | **ID/Mã kiểm thử** | UI-RECIPES-0165 |
| 3 | **Tên kiểm thử** | /recipes/:id [Member expired] — Xử lý khi endpoint GET /api/recipes/502 trả thẳng mã HTTP 403 Forbidden [UI-RECIPES-0165] |
| 4 | **Mô tả kiểm thử** | Kiểm thử trang chi tiết công thức với vai trò Member expired: Xử lý khi endpoint GET /api/recipes/502 trả thẳng mã HTTP 403 Forbidden. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Khởi tạo phiên Member expired (Bearer JWT MEMBER hết hạn; không gửi includePreviews; server trả bản cắt preview cho bài Paid).<br>2. Mở /recipes/:id với dữ liệu kiểm thử.<br>3. Kiểm tra DOM nguyên liệu, quy trình, trình phát video, gate khóa và toolbar. |
| 7 | **Dữ liệu để kiểm thử** | route='/recipes/:id'; actor=Member expired; isAuthenticated=True; GET /api/recipes/502 -> HTTP 403 Forbidden |
| 8 | **Kết quả mong đợi** | Render RecipeDetailErrorState (accessDenied=true) cho Member expired đã đăng nhập kèm hướng dẫn kiểm tra/gia hạn gói thành viên mà không đẩy nhầm sang form tạo tài khoản mới. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RecipesPage.jsx, RecipeDetailPage.jsx, contentPreview.js, recipeVideo.js, safeUrl.js. |

### 166. UI-RECIPES-0166 — /recipes/:id [Member expired] — Kiểm toán đồng bộ phiên đăng nhập khi trạng thái AuthContext thay đổi ngay trên trang /recipes/502 [UI-RECIPES-0166]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 166 |
| 2 | **ID/Mã kiểm thử** | UI-RECIPES-0166 |
| 3 | **Tên kiểm thử** | /recipes/:id [Member expired] — Kiểm toán đồng bộ phiên đăng nhập khi trạng thái AuthContext thay đổi ngay trên trang /recipes/502 [UI-RECIPES-0166] |
| 4 | **Mô tả kiểm thử** | Kiểm thử trang chi tiết công thức với vai trò Member expired: Kiểm toán đồng bộ phiên đăng nhập khi trạng thái AuthContext thay đổi ngay trên trang /recipes/502. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Khởi tạo phiên Member expired (Bearer JWT MEMBER hết hạn; không gửi includePreviews; server trả bản cắt preview cho bài Paid).<br>2. Mở /recipes/:id với dữ liệu kiểm thử.<br>3. Kiểm tra DOM nguyên liệu, quy trình, trình phát video, gate khóa và toolbar. |
| 7 | **Dữ liệu để kiểm thử** | route='/recipes/:id'; actor=Member expired; isAuthenticated=True; Mount /recipes/502 khi auth đang chuyển trạng thái (useEffect([id]) trên RecipeDetailPage.jsx L64) |
| 8 | **Kết quả mong đợi** | Kiểm toán Senior QA cho Member expired: ghi nhận useEffect hiện chỉ phụ thuộc [id]; xác minh nút Retry / điều hướng lại nạp đúng header Authorization của Member expired. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RecipesPage.jsx, RecipeDetailPage.jsx, contentPreview.js, recipeVideo.js, safeUrl.js. |

### 167. UI-RECIPES-0167 — /recipes/:id [Member expired] — Công thức không tồn tại (HTTP 404) hoặc tham số route không phải số (/recipes/not-a-number) [UI-RECIPES-0167]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 167 |
| 2 | **ID/Mã kiểm thử** | UI-RECIPES-0167 |
| 3 | **Tên kiểm thử** | /recipes/:id [Member expired] — Công thức không tồn tại (HTTP 404) hoặc tham số route không phải số (/recipes/not-a-number) [UI-RECIPES-0167] |
| 4 | **Mô tả kiểm thử** | Kiểm thử trang chi tiết công thức với vai trò Member expired: Công thức không tồn tại (HTTP 404) hoặc tham số route không phải số (/recipes/not-a-number). |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Khởi tạo phiên Member expired (Bearer JWT MEMBER hết hạn; không gửi includePreviews; server trả bản cắt preview cho bài Paid).<br>2. Mở /recipes/:id với dữ liệu kiểm thử.<br>3. Kiểm tra DOM nguyên liệu, quy trình, trình phát video, gate khóa và toolbar. |
| 7 | **Dữ liệu để kiểm thử** | route='/recipes/:id'; actor=Member expired; isAuthenticated=True; GET /api/recipes/not-a-number -> 404 |
| 8 | **Kết quả mong đợi** | Hiển thị RecipeDetailErrorState (accessDenied=false) cho Member expired kèm nút Retry và liên kết quay về /recipes; không văng lỗi runtime. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RecipesPage.jsx, RecipeDetailPage.jsx, contentPreview.js, recipeVideo.js, safeUrl.js. |

### 168. UI-RECIPES-0168 — /recipes/:id [Member expired] — Phục hồi sau lỗi mạng / HTTP 500 trên /recipes/501 bằng nút Retry (gọi fetchRecipe()) [UI-RECIPES-0168]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 168 |
| 2 | **ID/Mã kiểm thử** | UI-RECIPES-0168 |
| 3 | **Tên kiểm thử** | /recipes/:id [Member expired] — Phục hồi sau lỗi mạng / HTTP 500 trên /recipes/501 bằng nút Retry (gọi fetchRecipe()) [UI-RECIPES-0168] |
| 4 | **Mô tả kiểm thử** | Kiểm thử trang chi tiết công thức với vai trò Member expired: Phục hồi sau lỗi mạng / HTTP 500 trên /recipes/501 bằng nút Retry (gọi fetchRecipe()). |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Khởi tạo phiên Member expired (Bearer JWT MEMBER hết hạn; không gửi includePreviews; server trả bản cắt preview cho bài Paid).<br>2. Mở /recipes/:id với dữ liệu kiểm thử.<br>3. Kiểm tra DOM nguyên liệu, quy trình, trình phát video, gate khóa và toolbar. |
| 7 | **Dữ liệu để kiểm thử** | route='/recipes/:id'; actor=Member expired; isAuthenticated=True; Lần 1: GET /recipes/501 -> 500; click Retry -> Lần 2: 200 OK |
| 8 | **Kết quả mong đợi** | Lần 1 hiển thị thông báo lỗi tải chi tiết; khi Member expired bấm Retry, fetchRecipe() gửi lại kèm token hiện tại và render thành công bài viết. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RecipesPage.jsx, RecipeDetailPage.jsx, contentPreview.js, recipeVideo.js, safeUrl.js. |

### 169. UI-RECIPES-0169 — /recipes/:id [Member expired] — Hiển thị khung xương RecipeDetailSkeleton chống nhảy bố cục (CLS) khi mạng chậm [UI-RECIPES-0169]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 169 |
| 2 | **ID/Mã kiểm thử** | UI-RECIPES-0169 |
| 3 | **Tên kiểm thử** | /recipes/:id [Member expired] — Hiển thị khung xương RecipeDetailSkeleton chống nhảy bố cục (CLS) khi mạng chậm [UI-RECIPES-0169] |
| 4 | **Mô tả kiểm thử** | Kiểm thử trang chi tiết công thức với vai trò Member expired: Hiển thị khung xương RecipeDetailSkeleton chống nhảy bố cục (CLS) khi mạng chậm. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Khởi tạo phiên Member expired (Bearer JWT MEMBER hết hạn; không gửi includePreviews; server trả bản cắt preview cho bài Paid).<br>2. Mở /recipes/:id với dữ liệu kiểm thử.<br>3. Kiểm tra DOM nguyên liệu, quy trình, trình phát video, gate khóa và toolbar. |
| 7 | **Dữ liệu để kiểm thử** | route='/recipes/:id'; actor=Member expired; isAuthenticated=True; GET /api/recipes/501 trễ 900ms |
| 8 | **Kết quả mong đợi** | Trong 900ms chờ phản hồi cho Member expired, hiển thị RecipeDetailSkeleton giữ ổn định kích thước vùng hero và 2 cột trước khi đổ dữ liệu thật. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RecipesPage.jsx, RecipeDetailPage.jsx, contentPreview.js, recipeVideo.js, safeUrl.js. |

### 170. UI-RECIPES-0170 — /recipes/:id [Member expired] — Phân tích danh sách nguyên liệu phân tách bằng xuống dòng CRLF/LF và dấu chấm tròn '•' [UI-RECIPES-0170]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 170 |
| 2 | **ID/Mã kiểm thử** | UI-RECIPES-0170 |
| 3 | **Tên kiểm thử** | /recipes/:id [Member expired] — Phân tích danh sách nguyên liệu phân tách bằng xuống dòng CRLF/LF và dấu chấm tròn '•' [UI-RECIPES-0170] |
| 4 | **Mô tả kiểm thử** | Kiểm thử trang chi tiết công thức với vai trò Member expired: Phân tích danh sách nguyên liệu phân tách bằng xuống dòng CRLF/LF và dấu chấm tròn '•'. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Khởi tạo phiên Member expired (Bearer JWT MEMBER hết hạn; không gửi includePreviews; server trả bản cắt preview cho bài Paid).<br>2. Mở /recipes/:id với dữ liệu kiểm thử.<br>3. Kiểm tra DOM nguyên liệu, quy trình, trình phát video, gate khóa và toolbar. |
| 7 | **Dữ liệu để kiểm thử** | route='/recipes/:id'; actor=Member expired; isAuthenticated=True; ingredients='• 200g Gạo Arborio\r\n• 50g Bơ lạt\n• 100ml Vang trắng\n• 1g Nghệ tây' |
| 8 | **Kết quả mong đợi** | parseIngredientList tách chuẩn 4 mục; chế độ xem trước chỉ hiển thị Math.ceil(4*0.3)=2 mục đầu. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RecipesPage.jsx, RecipeDetailPage.jsx, contentPreview.js, recipeVideo.js, safeUrl.js. |

### 171. UI-RECIPES-0171 — /recipes/:id [Member expired] — Bảo toàn dấu phẩy nằm trong ngoặc đơn nguyên liệu (regex /,(?![^(]*\))/) trên dòng đơn [UI-RECIPES-0171]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 171 |
| 2 | **ID/Mã kiểm thử** | UI-RECIPES-0171 |
| 3 | **Tên kiểm thử** | /recipes/:id [Member expired] — Bảo toàn dấu phẩy nằm trong ngoặc đơn nguyên liệu (regex /,(?![^(]*\))/) trên dòng đơn [UI-RECIPES-0171] |
| 4 | **Mô tả kiểm thử** | Kiểm thử trang chi tiết công thức với vai trò Member expired: Bảo toàn dấu phẩy nằm trong ngoặc đơn nguyên liệu (regex /,(?![^(]*\))/) trên dòng đơn. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Khởi tạo phiên Member expired (Bearer JWT MEMBER hết hạn; không gửi includePreviews; server trả bản cắt preview cho bài Paid).<br>2. Mở /recipes/:id với dữ liệu kiểm thử.<br>3. Kiểm tra DOM nguyên liệu, quy trình, trình phát video, gate khóa và toolbar. |
| 7 | **Dữ liệu để kiểm thử** | route='/recipes/:id'; actor=Member expired; isAuthenticated=True; ingredients='200g Bò Wagyu (thái mỏng, ướp tiêu), 10g Muối biển, 5g Tiêu đen, 15ml Dầu nấm' |
| 8 | **Kết quả mong đợi** | Cụm '200g Bò Wagyu (thái mỏng, ướp tiêu)' không bị xé đôi; bản xem trước hiển thị 2/4 nguyên liệu đầu. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RecipesPage.jsx, RecipeDetailPage.jsx, contentPreview.js, recipeVideo.js, safeUrl.js. |

### 172. UI-RECIPES-0172 — /recipes/:id [Member expired] — Xử lý công thức chỉ viết thành 1 đoạn văn dài duy nhất (single-paragraph fallback sang splitHalfText) [UI-RECIPES-0172]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 172 |
| 2 | **ID/Mã kiểm thử** | UI-RECIPES-0172 |
| 3 | **Tên kiểm thử** | /recipes/:id [Member expired] — Xử lý công thức chỉ viết thành 1 đoạn văn dài duy nhất (single-paragraph fallback sang splitHalfText) [UI-RECIPES-0172] |
| 4 | **Mô tả kiểm thử** | Kiểm thử trang chi tiết công thức với vai trò Member expired: Xử lý công thức chỉ viết thành 1 đoạn văn dài duy nhất (single-paragraph fallback sang splitHalfText). |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Khởi tạo phiên Member expired (Bearer JWT MEMBER hết hạn; không gửi includePreviews; server trả bản cắt preview cho bài Paid).<br>2. Mở /recipes/:id với dữ liệu kiểm thử.<br>3. Kiểm tra DOM nguyên liệu, quy trình, trình phát video, gate khóa và toolbar. |
| 7 | **Dữ liệu để kiểm thử** | route='/recipes/:id'; actor=Member expired; isAuthenticated=True; cookingProcedure gồm 1 đoạn 4 câu cân đối không xuống dòng |
| 8 | **Kết quả mong đợi** | Chế độ xem trước kích hoạt splitHalfText giữ câu trong ngưỡng tỷ lệ [0.15, 0.60] kèm đoạn teaser mờ. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RecipesPage.jsx, RecipeDetailPage.jsx, contentPreview.js, recipeVideo.js, safeUrl.js. |

### 173. UI-RECIPES-0173 — /recipes/:id [Member expired] — Xử lý biên văn bản chỉ có đúng 2 từ khi từ đầu rất ngắn trong bộ cắt preview [UI-RECIPES-0173]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 173 |
| 2 | **ID/Mã kiểm thử** | UI-RECIPES-0173 |
| 3 | **Tên kiểm thử** | /recipes/:id [Member expired] — Xử lý biên văn bản chỉ có đúng 2 từ khi từ đầu rất ngắn trong bộ cắt preview [UI-RECIPES-0173] |
| 4 | **Mô tả kiểm thử** | Kiểm thử trang chi tiết công thức với vai trò Member expired: Xử lý biên văn bản chỉ có đúng 2 từ khi từ đầu rất ngắn trong bộ cắt preview. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Khởi tạo phiên Member expired (Bearer JWT MEMBER hết hạn; không gửi includePreviews; server trả bản cắt preview cho bài Paid).<br>2. Mở /recipes/:id với dữ liệu kiểm thử.<br>3. Kiểm tra DOM nguyên liệu, quy trình, trình phát video, gate khóa và toolbar. |
| 7 | **Dữ liệu để kiểm thử** | route='/recipes/:id'; actor=Member expired; isAuthenticated=True; cookingProcedure='Đun sôi_lăn_tăn_120_phút_với_lửa_nhỏ' |
| 8 | **Kết quả mong đợi** | splitHalfText kẹp splitWordIndex = words.length - 1 = 1 và gắn '...', đảm bảo luôn ẩn từ thứ hai ở chế độ preview. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RecipesPage.jsx, RecipeDetailPage.jsx, contentPreview.js, recipeVideo.js, safeUrl.js. |

### 174. UI-RECIPES-0174 — /recipes/:id [Member expired] — Chống thực thi Stored XSS trong Tiêu đề, Nguyên liệu và Quy trình nấu [UI-RECIPES-0174]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 174 |
| 2 | **ID/Mã kiểm thử** | UI-RECIPES-0174 |
| 3 | **Tên kiểm thử** | /recipes/:id [Member expired] — Chống thực thi Stored XSS trong Tiêu đề, Nguyên liệu và Quy trình nấu [UI-RECIPES-0174] |
| 4 | **Mô tả kiểm thử** | Kiểm thử trang chi tiết công thức với vai trò Member expired: Chống thực thi Stored XSS trong Tiêu đề, Nguyên liệu và Quy trình nấu. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Khởi tạo phiên Member expired (Bearer JWT MEMBER hết hạn; không gửi includePreviews; server trả bản cắt preview cho bài Paid).<br>2. Mở /recipes/:id với dữ liệu kiểm thử.<br>3. Kiểm tra DOM nguyên liệu, quy trình, trình phát video, gate khóa và toolbar. |
| 7 | **Dữ liệu để kiểm thử** | route='/recipes/:id'; actor=Member expired; isAuthenticated=True; title='<script>alert(1)</script> Risotto'; ingredients='<img src=x onerror=alert(2)>' |
| 8 | **Kết quả mong đợi** | Trên phiên Member expired, React escape hoàn toàn chuỗi HTML/script thành văn bản hiển thị an toàn, 0 thực thi mã độc. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RecipesPage.jsx, RecipeDetailPage.jsx, contentPreview.js, recipeVideo.js, safeUrl.js. |

### 175. UI-RECIPES-0175 — /recipes/:id [Member expired] — Chống vỡ bố cục 2 cột Ingredients / Procedure khi gặp chuỗi văn bản dài 10.000 ký tự [UI-RECIPES-0175]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 175 |
| 2 | **ID/Mã kiểm thử** | UI-RECIPES-0175 |
| 3 | **Tên kiểm thử** | /recipes/:id [Member expired] — Chống vỡ bố cục 2 cột Ingredients / Procedure khi gặp chuỗi văn bản dài 10.000 ký tự [UI-RECIPES-0175] |
| 4 | **Mô tả kiểm thử** | Kiểm thử trang chi tiết công thức với vai trò Member expired: Chống vỡ bố cục 2 cột Ingredients / Procedure khi gặp chuỗi văn bản dài 10.000 ký tự. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Khởi tạo phiên Member expired (Bearer JWT MEMBER hết hạn; không gửi includePreviews; server trả bản cắt preview cho bài Paid).<br>2. Mở /recipes/:id với dữ liệu kiểm thử.<br>3. Kiểm tra DOM nguyên liệu, quy trình, trình phát video, gate khóa và toolbar. |
| 7 | **Dữ liệu để kiểm thử** | route='/recipes/:id'; actor=Member expired; isAuthenticated=True; 10.000 ký tự Unicode liên tiếp trong nguyên liệu và bước làm |
| 8 | **Kết quả mong đợi** | Bố cục 2 cột trên phiên Member expired tự ngắt dòng gọn gàng, không đè lên thanh RecipeDetailToolbar hay phần bình luận. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RecipesPage.jsx, RecipeDetailPage.jsx, contentPreview.js, recipeVideo.js, safeUrl.js. |

### 176. UI-RECIPES-0176 — /recipes/:id [Member expired] — Sao chép liên kết bài viết (Copy Link -> clipboard + POST /api/recipes/:id/share channel='link') [UI-RECIPES-0176]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 176 |
| 2 | **ID/Mã kiểm thử** | UI-RECIPES-0176 |
| 3 | **Tên kiểm thử** | /recipes/:id [Member expired] — Sao chép liên kết bài viết (Copy Link -> clipboard + POST /api/recipes/:id/share channel='link') [UI-RECIPES-0176] |
| 4 | **Mô tả kiểm thử** | Kiểm thử trang chi tiết công thức với vai trò Member expired: Sao chép liên kết bài viết (Copy Link -> clipboard + POST /api/recipes/:id/share channel='link'). |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Khởi tạo phiên Member expired (Bearer JWT MEMBER hết hạn; không gửi includePreviews; server trả bản cắt preview cho bài Paid).<br>2. Mở /recipes/:id với dữ liệu kiểm thử.<br>3. Kiểm tra DOM nguyên liệu, quy trình, trình phát video, gate khóa và toolbar. |
| 7 | **Dữ liệu để kiểm thử** | route='/recipes/:id'; actor=Member expired; isAuthenticated=True; Click Copy Link trên RecipeDetailToolbar (recipeId=501) |
| 8 | **Kết quả mong đợi** | Sao chép URL vào clipboard cho Member expired, hiện xác nhận 'Copied' trong 3000ms và cập nhật shareCount từ phản hồi API. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RecipesPage.jsx, RecipeDetailPage.jsx, contentPreview.js, recipeVideo.js, safeUrl.js. |

### 177. UI-RECIPES-0177 — /recipes/:id [Member expired] — Chia sẻ lên Facebook (window.open sharer URL đã encode + POST /api/recipes/:id/share channel='facebook') [UI-RECIPES-0177]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 177 |
| 2 | **ID/Mã kiểm thử** | UI-RECIPES-0177 |
| 3 | **Tên kiểm thử** | /recipes/:id [Member expired] — Chia sẻ lên Facebook (window.open sharer URL đã encode + POST /api/recipes/:id/share channel='facebook') [UI-RECIPES-0177] |
| 4 | **Mô tả kiểm thử** | Kiểm thử trang chi tiết công thức với vai trò Member expired: Chia sẻ lên Facebook (window.open sharer URL đã encode + POST /api/recipes/:id/share channel='facebook'). |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Khởi tạo phiên Member expired (Bearer JWT MEMBER hết hạn; không gửi includePreviews; server trả bản cắt preview cho bài Paid).<br>2. Mở /recipes/:id với dữ liệu kiểm thử.<br>3. Kiểm tra DOM nguyên liệu, quy trình, trình phát video, gate khóa và toolbar. |
| 7 | **Dữ liệu để kiểm thử** | route='/recipes/:id'; actor=Member expired; isAuthenticated=True; Click Share Facebook trên RecipeDetailToolbar (recipeId=501) |
| 8 | **Kết quả mong đợi** | Mở popup facebook.com/sharer/sharer.php?u=... an toàn và tăng shareCount trên giao diện của Member expired. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RecipesPage.jsx, RecipeDetailPage.jsx, contentPreview.js, recipeVideo.js, safeUrl.js. |

### 178. UI-RECIPES-0178 — /recipes/:id [Member expired] — Suy giảm êm ái khi API ghi nhận lượt chia sẻ (/share) trả lỗi 500 hoặc timeout [UI-RECIPES-0178]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 178 |
| 2 | **ID/Mã kiểm thử** | UI-RECIPES-0178 |
| 3 | **Tên kiểm thử** | /recipes/:id [Member expired] — Suy giảm êm ái khi API ghi nhận lượt chia sẻ (/share) trả lỗi 500 hoặc timeout [UI-RECIPES-0178] |
| 4 | **Mô tả kiểm thử** | Kiểm thử trang chi tiết công thức với vai trò Member expired: Suy giảm êm ái khi API ghi nhận lượt chia sẻ (/share) trả lỗi 500 hoặc timeout. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Khởi tạo phiên Member expired (Bearer JWT MEMBER hết hạn; không gửi includePreviews; server trả bản cắt preview cho bài Paid).<br>2. Mở /recipes/:id với dữ liệu kiểm thử.<br>3. Kiểm tra DOM nguyên liệu, quy trình, trình phát video, gate khóa và toolbar. |
| 7 | **Dữ liệu để kiểm thử** | route='/recipes/:id'; actor=Member expired; isAuthenticated=True; POST /api/recipes/501/share -> HTTP 500 |
| 8 | **Kết quả mong đợi** | Thao tác copy link trên trình duyệt của Member expired vẫn hoàn tất, lỗi tăng bộ đếm được bắt gọn không làm sập trang chi tiết. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RecipesPage.jsx, RecipeDetailPage.jsx, contentPreview.js, recipeVideo.js, safeUrl.js. |

### 179. UI-RECIPES-0179 — /recipes/:id [Member expired] — Hiển thị trình phát video Masterclass (contentType='VIDEO') theo tầng quyền truy cập [UI-RECIPES-0179]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 179 |
| 2 | **ID/Mã kiểm thử** | UI-RECIPES-0179 |
| 3 | **Tên kiểm thử** | /recipes/:id [Member expired] — Hiển thị trình phát video Masterclass (contentType='VIDEO') theo tầng quyền truy cập [UI-RECIPES-0179] |
| 4 | **Mô tả kiểm thử** | Kiểm thử trang chi tiết công thức với vai trò Member expired: Hiển thị trình phát video Masterclass (contentType='VIDEO') theo tầng quyền truy cập. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Khởi tạo phiên Member expired (Bearer JWT MEMBER hết hạn; không gửi includePreviews; server trả bản cắt preview cho bài Paid).<br>2. Mở /recipes/:id với dữ liệu kiểm thử.<br>3. Kiểm tra DOM nguyên liệu, quy trình, trình phát video, gate khóa và toolbar. |
| 7 | **Dữ liệu để kiểm thử** | route='/recipes/:id'; actor=Member expired; isAuthenticated=True; recipeId=502; isFree=false; contentType='VIDEO'; videoUrl='https://www.youtube.com/watch?v=dQw4w9WgXcQ' |
| 8 | **Kết quả mong đợi** | Ở trạng thái xem trước của Member expired: ẩn iframe YouTube thật, chỉ render khung khóa RecipeLockedStream mời nâng cấp/gia hạn. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RecipesPage.jsx, RecipeDetailPage.jsx, contentPreview.js, recipeVideo.js, safeUrl.js. |

### 180. UI-RECIPES-0180 — /recipes/:id [Member expired] — Chế độ In ấn Dossier 5 sao (@media print) trên bài viết đang mở [UI-RECIPES-0180]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 180 |
| 2 | **ID/Mã kiểm thử** | UI-RECIPES-0180 |
| 3 | **Tên kiểm thử** | /recipes/:id [Member expired] — Chế độ In ấn Dossier 5 sao (@media print) trên bài viết đang mở [UI-RECIPES-0180] |
| 4 | **Mô tả kiểm thử** | Kiểm thử trang chi tiết công thức với vai trò Member expired: Chế độ In ấn Dossier 5 sao (@media print) trên bài viết đang mở. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Khởi tạo phiên Member expired (Bearer JWT MEMBER hết hạn; không gửi includePreviews; server trả bản cắt preview cho bài Paid).<br>2. Mở /recipes/:id với dữ liệu kiểm thử.<br>3. Kiểm tra DOM nguyên liệu, quy trình, trình phát video, gate khóa và toolbar. |
| 7 | **Dữ liệu để kiểm thử** | route='/recipes/:id'; actor=Member expired; isAuthenticated=True; Kích hoạt lệnh in trên /recipes/501 (Free) và /recipes/502 (Paid) |
| 8 | **Kết quả mong đợi** | Hiện watermark 'Official Culinary Dossier'; với bài Paid ở chế độ preview vẫn chỉ in được phần 30% đã lộ, không thể dùng lệnh Print để xem trộm 70% còn lại! |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RecipesPage.jsx, RecipeDetailPage.jsx, contentPreview.js, recipeVideo.js, safeUrl.js. |

### 181. UI-RECIPES-0181 — /recipes/:id [Chef] — Xem chi tiết công thức Miễn phí (isFree=true, recipeId=501) với đầy đủ nguyên liệu và quy trình [UI-RECIPES-0181]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 181 |
| 2 | **ID/Mã kiểm thử** | UI-RECIPES-0181 |
| 3 | **Tên kiểm thử** | /recipes/:id [Chef] — Xem chi tiết công thức Miễn phí (isFree=true, recipeId=501) với đầy đủ nguyên liệu và quy trình [UI-RECIPES-0181] |
| 4 | **Mô tả kiểm thử** | Kiểm thử trang chi tiết công thức với vai trò Chef: Xem chi tiết công thức Miễn phí (isFree=true, recipeId=501) với đầy đủ nguyên liệu và quy trình. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Khởi tạo phiên Chef (Bearer JWT CHEF; không gửi includePreviews; đọc đầy đủ mọi bài Free & Paid).<br>2. Mở /recipes/:id với dữ liệu kiểm thử.<br>3. Kiểm tra DOM nguyên liệu, quy trình, trình phát video, gate khóa và toolbar. |
| 7 | **Dữ liệu để kiểm thử** | route='/recipes/:id'; actor=Chef; isAuthenticated=True; recipeId=501; isFree=true; accessLevel='FULL' |
| 8 | **Kết quả mong đợi** | Cho phép Chef đọc 100% nguyên liệu, 100% bước nấu và xem video hướng dẫn (nếu có); tuyệt đối không hiện PreviewGateCard. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RecipesPage.jsx, RecipeDetailPage.jsx, contentPreview.js, recipeVideo.js, safeUrl.js. |

### 182. UI-RECIPES-0182 — /recipes/:id [Chef] — Truy cập công thức Trả phí (isFree=false, recipeId=502) theo phản hồi phân quyền chuẩn của server [UI-RECIPES-0182]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 182 |
| 2 | **ID/Mã kiểm thử** | UI-RECIPES-0182 |
| 3 | **Tên kiểm thử** | /recipes/:id [Chef] — Truy cập công thức Trả phí (isFree=false, recipeId=502) theo phản hồi phân quyền chuẩn của server [UI-RECIPES-0182] |
| 4 | **Mô tả kiểm thử** | Kiểm thử trang chi tiết công thức với vai trò Chef: Truy cập công thức Trả phí (isFree=false, recipeId=502) theo phản hồi phân quyền chuẩn của server. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Khởi tạo phiên Chef (Bearer JWT CHEF; không gửi includePreviews; đọc đầy đủ mọi bài Free & Paid).<br>2. Mở /recipes/:id với dữ liệu kiểm thử.<br>3. Kiểm tra DOM nguyên liệu, quy trình, trình phát video, gate khóa và toolbar. |
| 7 | **Dữ liệu để kiểm thử** | route='/recipes/:id'; actor=Chef; isAuthenticated=True; recipeId=502; isFree=false; 10 nguyên liệu, 10 bước nấu, có videoUrl |
| 8 | **Kết quả mong đợi** | Resident Chef (quyền Tier-0): accessLevel='FULL' -> mở khóa 100% nguyên liệu, quy trình nấu, phát RecipeVideoPlayer (kèm nhãn CHEF MASTERCLASS BROADCAST nếu là VIDEO) và không hiện PreviewGateCard. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RecipesPage.jsx, RecipeDetailPage.jsx, contentPreview.js, recipeVideo.js, safeUrl.js. |

### 183. UI-RECIPES-0183 — /recipes/:id [Chef] — Cơ chế chống cắt đúp 30% (shouldClientTruncate = isPreview && !recipe.isContentTruncated) trên bài Paid [UI-RECIPES-0183]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 183 |
| 2 | **ID/Mã kiểm thử** | UI-RECIPES-0183 |
| 3 | **Tên kiểm thử** | /recipes/:id [Chef] — Cơ chế chống cắt đúp 30% (shouldClientTruncate = isPreview && !recipe.isContentTruncated) trên bài Paid [UI-RECIPES-0183] |
| 4 | **Mô tả kiểm thử** | Kiểm thử trang chi tiết công thức với vai trò Chef: Cơ chế chống cắt đúp 30% (shouldClientTruncate = isPreview && !recipe.isContentTruncated) trên bài Paid. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Khởi tạo phiên Chef (Bearer JWT CHEF; không gửi includePreviews; đọc đầy đủ mọi bài Free & Paid).<br>2. Mở /recipes/:id với dữ liệu kiểm thử.<br>3. Kiểm tra DOM nguyên liệu, quy trình, trình phát video, gate khóa và toolbar. |
| 7 | **Dữ liệu để kiểm thử** | route='/recipes/:id'; actor=Chef; isAuthenticated=True; recipeId=502; server trả isContentTruncated=true khi PREVIEW hoặc false khi FULL |
| 8 | **Kết quả mong đợi** | Chef nhận accessLevel='FULL' (isPreview=false) nên buildHalfPreview giữ nguyên trọn vẹn 10/10 nguyên liệu và 10/10 bước nấu. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RecipesPage.jsx, RecipeDetailPage.jsx, contentPreview.js, recipeVideo.js, safeUrl.js. |

### 184. UI-RECIPES-0184 — /recipes/:id [Chef] — Fallback cắt 30% phía Client khi payload bài Paid chưa gắn cờ isContentTruncated (isContentTruncated=false) [UI-RECIPES-0184]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 184 |
| 2 | **ID/Mã kiểm thử** | UI-RECIPES-0184 |
| 3 | **Tên kiểm thử** | /recipes/:id [Chef] — Fallback cắt 30% phía Client khi payload bài Paid chưa gắn cờ isContentTruncated (isContentTruncated=false) [UI-RECIPES-0184] |
| 4 | **Mô tả kiểm thử** | Kiểm thử trang chi tiết công thức với vai trò Chef: Fallback cắt 30% phía Client khi payload bài Paid chưa gắn cờ isContentTruncated (isContentTruncated=false). |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Khởi tạo phiên Chef (Bearer JWT CHEF; không gửi includePreviews; đọc đầy đủ mọi bài Free & Paid).<br>2. Mở /recipes/:id với dữ liệu kiểm thử.<br>3. Kiểm tra DOM nguyên liệu, quy trình, trình phát video, gate khóa và toolbar. |
| 7 | **Dữ liệu để kiểm thử** | route='/recipes/:id'; actor=Chef; isAuthenticated=True; recipeId=502; isFree=false; isContentTruncated=false; 10 nguyên liệu, 10 bước |
| 8 | **Kết quả mong đợi** | Với Chef có quyền FULL: isPreview=false nên không kích hoạt cắt client, hiển thị đủ 10 mục. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RecipesPage.jsx, RecipeDetailPage.jsx, contentPreview.js, recipeVideo.js, safeUrl.js. |

### 185. UI-RECIPES-0185 — /recipes/:id [Chef] — Xử lý khi endpoint GET /api/recipes/502 trả thẳng mã HTTP 403 Forbidden [UI-RECIPES-0185]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 185 |
| 2 | **ID/Mã kiểm thử** | UI-RECIPES-0185 |
| 3 | **Tên kiểm thử** | /recipes/:id [Chef] — Xử lý khi endpoint GET /api/recipes/502 trả thẳng mã HTTP 403 Forbidden [UI-RECIPES-0185] |
| 4 | **Mô tả kiểm thử** | Kiểm thử trang chi tiết công thức với vai trò Chef: Xử lý khi endpoint GET /api/recipes/502 trả thẳng mã HTTP 403 Forbidden. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Khởi tạo phiên Chef (Bearer JWT CHEF; không gửi includePreviews; đọc đầy đủ mọi bài Free & Paid).<br>2. Mở /recipes/:id với dữ liệu kiểm thử.<br>3. Kiểm tra DOM nguyên liệu, quy trình, trình phát video, gate khóa và toolbar. |
| 7 | **Dữ liệu để kiểm thử** | route='/recipes/:id'; actor=Chef; isAuthenticated=True; GET /api/recipes/502 -> HTTP 403 Forbidden |
| 8 | **Kết quả mong đợi** | Render RecipeDetailErrorState (accessDenied=true) cho Chef đã đăng nhập kèm hướng dẫn kiểm tra/gia hạn gói thành viên mà không đẩy nhầm sang form tạo tài khoản mới. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RecipesPage.jsx, RecipeDetailPage.jsx, contentPreview.js, recipeVideo.js, safeUrl.js. |

### 186. UI-RECIPES-0186 — /recipes/:id [Chef] — Kiểm toán đồng bộ phiên đăng nhập khi trạng thái AuthContext thay đổi ngay trên trang /recipes/502 [UI-RECIPES-0186]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 186 |
| 2 | **ID/Mã kiểm thử** | UI-RECIPES-0186 |
| 3 | **Tên kiểm thử** | /recipes/:id [Chef] — Kiểm toán đồng bộ phiên đăng nhập khi trạng thái AuthContext thay đổi ngay trên trang /recipes/502 [UI-RECIPES-0186] |
| 4 | **Mô tả kiểm thử** | Kiểm thử trang chi tiết công thức với vai trò Chef: Kiểm toán đồng bộ phiên đăng nhập khi trạng thái AuthContext thay đổi ngay trên trang /recipes/502. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Khởi tạo phiên Chef (Bearer JWT CHEF; không gửi includePreviews; đọc đầy đủ mọi bài Free & Paid).<br>2. Mở /recipes/:id với dữ liệu kiểm thử.<br>3. Kiểm tra DOM nguyên liệu, quy trình, trình phát video, gate khóa và toolbar. |
| 7 | **Dữ liệu để kiểm thử** | route='/recipes/:id'; actor=Chef; isAuthenticated=True; Mount /recipes/502 khi auth đang chuyển trạng thái (useEffect([id]) trên RecipeDetailPage.jsx L64) |
| 8 | **Kết quả mong đợi** | Kiểm toán Senior QA cho Chef: ghi nhận useEffect hiện chỉ phụ thuộc [id]; xác minh nút Retry / điều hướng lại nạp đúng header Authorization của Chef. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RecipesPage.jsx, RecipeDetailPage.jsx, contentPreview.js, recipeVideo.js, safeUrl.js. |

### 187. UI-RECIPES-0187 — /recipes/:id [Chef] — Công thức không tồn tại (HTTP 404) hoặc tham số route không phải số (/recipes/not-a-number) [UI-RECIPES-0187]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 187 |
| 2 | **ID/Mã kiểm thử** | UI-RECIPES-0187 |
| 3 | **Tên kiểm thử** | /recipes/:id [Chef] — Công thức không tồn tại (HTTP 404) hoặc tham số route không phải số (/recipes/not-a-number) [UI-RECIPES-0187] |
| 4 | **Mô tả kiểm thử** | Kiểm thử trang chi tiết công thức với vai trò Chef: Công thức không tồn tại (HTTP 404) hoặc tham số route không phải số (/recipes/not-a-number). |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Khởi tạo phiên Chef (Bearer JWT CHEF; không gửi includePreviews; đọc đầy đủ mọi bài Free & Paid).<br>2. Mở /recipes/:id với dữ liệu kiểm thử.<br>3. Kiểm tra DOM nguyên liệu, quy trình, trình phát video, gate khóa và toolbar. |
| 7 | **Dữ liệu để kiểm thử** | route='/recipes/:id'; actor=Chef; isAuthenticated=True; GET /api/recipes/not-a-number -> 404 |
| 8 | **Kết quả mong đợi** | Hiển thị RecipeDetailErrorState (accessDenied=false) cho Chef kèm nút Retry và liên kết quay về /recipes; không văng lỗi runtime. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RecipesPage.jsx, RecipeDetailPage.jsx, contentPreview.js, recipeVideo.js, safeUrl.js. |

### 188. UI-RECIPES-0188 — /recipes/:id [Chef] — Phục hồi sau lỗi mạng / HTTP 500 trên /recipes/501 bằng nút Retry (gọi fetchRecipe()) [UI-RECIPES-0188]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 188 |
| 2 | **ID/Mã kiểm thử** | UI-RECIPES-0188 |
| 3 | **Tên kiểm thử** | /recipes/:id [Chef] — Phục hồi sau lỗi mạng / HTTP 500 trên /recipes/501 bằng nút Retry (gọi fetchRecipe()) [UI-RECIPES-0188] |
| 4 | **Mô tả kiểm thử** | Kiểm thử trang chi tiết công thức với vai trò Chef: Phục hồi sau lỗi mạng / HTTP 500 trên /recipes/501 bằng nút Retry (gọi fetchRecipe()). |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Khởi tạo phiên Chef (Bearer JWT CHEF; không gửi includePreviews; đọc đầy đủ mọi bài Free & Paid).<br>2. Mở /recipes/:id với dữ liệu kiểm thử.<br>3. Kiểm tra DOM nguyên liệu, quy trình, trình phát video, gate khóa và toolbar. |
| 7 | **Dữ liệu để kiểm thử** | route='/recipes/:id'; actor=Chef; isAuthenticated=True; Lần 1: GET /recipes/501 -> 500; click Retry -> Lần 2: 200 OK |
| 8 | **Kết quả mong đợi** | Lần 1 hiển thị thông báo lỗi tải chi tiết; khi Chef bấm Retry, fetchRecipe() gửi lại kèm token hiện tại và render thành công bài viết. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RecipesPage.jsx, RecipeDetailPage.jsx, contentPreview.js, recipeVideo.js, safeUrl.js. |

### 189. UI-RECIPES-0189 — /recipes/:id [Chef] — Hiển thị khung xương RecipeDetailSkeleton chống nhảy bố cục (CLS) khi mạng chậm [UI-RECIPES-0189]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 189 |
| 2 | **ID/Mã kiểm thử** | UI-RECIPES-0189 |
| 3 | **Tên kiểm thử** | /recipes/:id [Chef] — Hiển thị khung xương RecipeDetailSkeleton chống nhảy bố cục (CLS) khi mạng chậm [UI-RECIPES-0189] |
| 4 | **Mô tả kiểm thử** | Kiểm thử trang chi tiết công thức với vai trò Chef: Hiển thị khung xương RecipeDetailSkeleton chống nhảy bố cục (CLS) khi mạng chậm. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Khởi tạo phiên Chef (Bearer JWT CHEF; không gửi includePreviews; đọc đầy đủ mọi bài Free & Paid).<br>2. Mở /recipes/:id với dữ liệu kiểm thử.<br>3. Kiểm tra DOM nguyên liệu, quy trình, trình phát video, gate khóa và toolbar. |
| 7 | **Dữ liệu để kiểm thử** | route='/recipes/:id'; actor=Chef; isAuthenticated=True; GET /api/recipes/501 trễ 900ms |
| 8 | **Kết quả mong đợi** | Trong 900ms chờ phản hồi cho Chef, hiển thị RecipeDetailSkeleton giữ ổn định kích thước vùng hero và 2 cột trước khi đổ dữ liệu thật. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RecipesPage.jsx, RecipeDetailPage.jsx, contentPreview.js, recipeVideo.js, safeUrl.js. |

### 190. UI-RECIPES-0190 — /recipes/:id [Chef] — Phân tích danh sách nguyên liệu phân tách bằng xuống dòng CRLF/LF và dấu chấm tròn '•' [UI-RECIPES-0190]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 190 |
| 2 | **ID/Mã kiểm thử** | UI-RECIPES-0190 |
| 3 | **Tên kiểm thử** | /recipes/:id [Chef] — Phân tích danh sách nguyên liệu phân tách bằng xuống dòng CRLF/LF và dấu chấm tròn '•' [UI-RECIPES-0190] |
| 4 | **Mô tả kiểm thử** | Kiểm thử trang chi tiết công thức với vai trò Chef: Phân tích danh sách nguyên liệu phân tách bằng xuống dòng CRLF/LF và dấu chấm tròn '•'. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Khởi tạo phiên Chef (Bearer JWT CHEF; không gửi includePreviews; đọc đầy đủ mọi bài Free & Paid).<br>2. Mở /recipes/:id với dữ liệu kiểm thử.<br>3. Kiểm tra DOM nguyên liệu, quy trình, trình phát video, gate khóa và toolbar. |
| 7 | **Dữ liệu để kiểm thử** | route='/recipes/:id'; actor=Chef; isAuthenticated=True; ingredients='• 200g Gạo Arborio\r\n• 50g Bơ lạt\n• 100ml Vang trắng\n• 1g Nghệ tây' |
| 8 | **Kết quả mong đợi** | parseIngredientList tách chuẩn và hiển thị đủ cả 4 mục sạch khoảng trắng cho Chef. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RecipesPage.jsx, RecipeDetailPage.jsx, contentPreview.js, recipeVideo.js, safeUrl.js. |

### 191. UI-RECIPES-0191 — /recipes/:id [Chef] — Bảo toàn dấu phẩy nằm trong ngoặc đơn nguyên liệu (regex /,(?![^(]*\))/) trên dòng đơn [UI-RECIPES-0191]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 191 |
| 2 | **ID/Mã kiểm thử** | UI-RECIPES-0191 |
| 3 | **Tên kiểm thử** | /recipes/:id [Chef] — Bảo toàn dấu phẩy nằm trong ngoặc đơn nguyên liệu (regex /,(?![^(]*\))/) trên dòng đơn [UI-RECIPES-0191] |
| 4 | **Mô tả kiểm thử** | Kiểm thử trang chi tiết công thức với vai trò Chef: Bảo toàn dấu phẩy nằm trong ngoặc đơn nguyên liệu (regex /,(?![^(]*\))/) trên dòng đơn. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Khởi tạo phiên Chef (Bearer JWT CHEF; không gửi includePreviews; đọc đầy đủ mọi bài Free & Paid).<br>2. Mở /recipes/:id với dữ liệu kiểm thử.<br>3. Kiểm tra DOM nguyên liệu, quy trình, trình phát video, gate khóa và toolbar. |
| 7 | **Dữ liệu để kiểm thử** | route='/recipes/:id'; actor=Chef; isAuthenticated=True; ingredients='200g Bò Wagyu (thái mỏng, ướp tiêu), 10g Muối biển, 5g Tiêu đen, 15ml Dầu nấm' |
| 8 | **Kết quả mong đợi** | Hiển thị trọn vẹn 4 dòng nguyên liệu cho Chef, bảo toàn nguyên văn phần chú thích trong ngoặc đơn. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RecipesPage.jsx, RecipeDetailPage.jsx, contentPreview.js, recipeVideo.js, safeUrl.js. |

### 192. UI-RECIPES-0192 — /recipes/:id [Chef] — Xử lý công thức chỉ viết thành 1 đoạn văn dài duy nhất (single-paragraph fallback sang splitHalfText) [UI-RECIPES-0192]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 192 |
| 2 | **ID/Mã kiểm thử** | UI-RECIPES-0192 |
| 3 | **Tên kiểm thử** | /recipes/:id [Chef] — Xử lý công thức chỉ viết thành 1 đoạn văn dài duy nhất (single-paragraph fallback sang splitHalfText) [UI-RECIPES-0192] |
| 4 | **Mô tả kiểm thử** | Kiểm thử trang chi tiết công thức với vai trò Chef: Xử lý công thức chỉ viết thành 1 đoạn văn dài duy nhất (single-paragraph fallback sang splitHalfText). |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Khởi tạo phiên Chef (Bearer JWT CHEF; không gửi includePreviews; đọc đầy đủ mọi bài Free & Paid).<br>2. Mở /recipes/:id với dữ liệu kiểm thử.<br>3. Kiểm tra DOM nguyên liệu, quy trình, trình phát video, gate khóa và toolbar. |
| 7 | **Dữ liệu để kiểm thử** | route='/recipes/:id'; actor=Chef; isAuthenticated=True; cookingProcedure gồm 1 đoạn 4 câu cân đối không xuống dòng |
| 8 | **Kết quả mong đợi** | Với quyền FULL của Chef, đoạn văn 4 câu hiển thị nguyên vẹn không bị cắt câu. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RecipesPage.jsx, RecipeDetailPage.jsx, contentPreview.js, recipeVideo.js, safeUrl.js. |

### 193. UI-RECIPES-0193 — /recipes/:id [Chef] — Xử lý biên văn bản chỉ có đúng 2 từ khi từ đầu rất ngắn trong bộ cắt preview [UI-RECIPES-0193]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 193 |
| 2 | **ID/Mã kiểm thử** | UI-RECIPES-0193 |
| 3 | **Tên kiểm thử** | /recipes/:id [Chef] — Xử lý biên văn bản chỉ có đúng 2 từ khi từ đầu rất ngắn trong bộ cắt preview [UI-RECIPES-0193] |
| 4 | **Mô tả kiểm thử** | Kiểm thử trang chi tiết công thức với vai trò Chef: Xử lý biên văn bản chỉ có đúng 2 từ khi từ đầu rất ngắn trong bộ cắt preview. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Khởi tạo phiên Chef (Bearer JWT CHEF; không gửi includePreviews; đọc đầy đủ mọi bài Free & Paid).<br>2. Mở /recipes/:id với dữ liệu kiểm thử.<br>3. Kiểm tra DOM nguyên liệu, quy trình, trình phát video, gate khóa và toolbar. |
| 7 | **Dữ liệu để kiểm thử** | route='/recipes/:id'; actor=Chef; isAuthenticated=True; cookingProcedure='Đun sôi_lăn_tăn_120_phút_với_lửa_nhỏ' |
| 8 | **Kết quả mong đợi** | Với quyền FULL của Chef, hiển thị đầy đủ cả cụm 2 từ không gắn '...'. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RecipesPage.jsx, RecipeDetailPage.jsx, contentPreview.js, recipeVideo.js, safeUrl.js. |

### 194. UI-RECIPES-0194 — /recipes/:id [Chef] — Chống thực thi Stored XSS trong Tiêu đề, Nguyên liệu và Quy trình nấu [UI-RECIPES-0194]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 194 |
| 2 | **ID/Mã kiểm thử** | UI-RECIPES-0194 |
| 3 | **Tên kiểm thử** | /recipes/:id [Chef] — Chống thực thi Stored XSS trong Tiêu đề, Nguyên liệu và Quy trình nấu [UI-RECIPES-0194] |
| 4 | **Mô tả kiểm thử** | Kiểm thử trang chi tiết công thức với vai trò Chef: Chống thực thi Stored XSS trong Tiêu đề, Nguyên liệu và Quy trình nấu. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Khởi tạo phiên Chef (Bearer JWT CHEF; không gửi includePreviews; đọc đầy đủ mọi bài Free & Paid).<br>2. Mở /recipes/:id với dữ liệu kiểm thử.<br>3. Kiểm tra DOM nguyên liệu, quy trình, trình phát video, gate khóa và toolbar. |
| 7 | **Dữ liệu để kiểm thử** | route='/recipes/:id'; actor=Chef; isAuthenticated=True; title='<script>alert(1)</script> Risotto'; ingredients='<img src=x onerror=alert(2)>' |
| 8 | **Kết quả mong đợi** | Trên phiên Chef, React escape hoàn toàn chuỗi HTML/script thành văn bản hiển thị an toàn, 0 thực thi mã độc. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RecipesPage.jsx, RecipeDetailPage.jsx, contentPreview.js, recipeVideo.js, safeUrl.js. |

### 195. UI-RECIPES-0195 — /recipes/:id [Chef] — Chống vỡ bố cục 2 cột Ingredients / Procedure khi gặp chuỗi văn bản dài 10.000 ký tự [UI-RECIPES-0195]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 195 |
| 2 | **ID/Mã kiểm thử** | UI-RECIPES-0195 |
| 3 | **Tên kiểm thử** | /recipes/:id [Chef] — Chống vỡ bố cục 2 cột Ingredients / Procedure khi gặp chuỗi văn bản dài 10.000 ký tự [UI-RECIPES-0195] |
| 4 | **Mô tả kiểm thử** | Kiểm thử trang chi tiết công thức với vai trò Chef: Chống vỡ bố cục 2 cột Ingredients / Procedure khi gặp chuỗi văn bản dài 10.000 ký tự. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Khởi tạo phiên Chef (Bearer JWT CHEF; không gửi includePreviews; đọc đầy đủ mọi bài Free & Paid).<br>2. Mở /recipes/:id với dữ liệu kiểm thử.<br>3. Kiểm tra DOM nguyên liệu, quy trình, trình phát video, gate khóa và toolbar. |
| 7 | **Dữ liệu để kiểm thử** | route='/recipes/:id'; actor=Chef; isAuthenticated=True; 10.000 ký tự Unicode liên tiếp trong nguyên liệu và bước làm |
| 8 | **Kết quả mong đợi** | Bố cục 2 cột trên phiên Chef tự ngắt dòng gọn gàng, không đè lên thanh RecipeDetailToolbar hay phần bình luận. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RecipesPage.jsx, RecipeDetailPage.jsx, contentPreview.js, recipeVideo.js, safeUrl.js. |

### 196. UI-RECIPES-0196 — /recipes/:id [Chef] — Sao chép liên kết bài viết (Copy Link -> clipboard + POST /api/recipes/:id/share channel='link') [UI-RECIPES-0196]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 196 |
| 2 | **ID/Mã kiểm thử** | UI-RECIPES-0196 |
| 3 | **Tên kiểm thử** | /recipes/:id [Chef] — Sao chép liên kết bài viết (Copy Link -> clipboard + POST /api/recipes/:id/share channel='link') [UI-RECIPES-0196] |
| 4 | **Mô tả kiểm thử** | Kiểm thử trang chi tiết công thức với vai trò Chef: Sao chép liên kết bài viết (Copy Link -> clipboard + POST /api/recipes/:id/share channel='link'). |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Khởi tạo phiên Chef (Bearer JWT CHEF; không gửi includePreviews; đọc đầy đủ mọi bài Free & Paid).<br>2. Mở /recipes/:id với dữ liệu kiểm thử.<br>3. Kiểm tra DOM nguyên liệu, quy trình, trình phát video, gate khóa và toolbar. |
| 7 | **Dữ liệu để kiểm thử** | route='/recipes/:id'; actor=Chef; isAuthenticated=True; Click Copy Link trên RecipeDetailToolbar (recipeId=501) |
| 8 | **Kết quả mong đợi** | Sao chép URL vào clipboard cho Chef, hiện xác nhận 'Copied' trong 3000ms và cập nhật shareCount từ phản hồi API. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RecipesPage.jsx, RecipeDetailPage.jsx, contentPreview.js, recipeVideo.js, safeUrl.js. |

### 197. UI-RECIPES-0197 — /recipes/:id [Chef] — Chia sẻ lên Facebook (window.open sharer URL đã encode + POST /api/recipes/:id/share channel='facebook') [UI-RECIPES-0197]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 197 |
| 2 | **ID/Mã kiểm thử** | UI-RECIPES-0197 |
| 3 | **Tên kiểm thử** | /recipes/:id [Chef] — Chia sẻ lên Facebook (window.open sharer URL đã encode + POST /api/recipes/:id/share channel='facebook') [UI-RECIPES-0197] |
| 4 | **Mô tả kiểm thử** | Kiểm thử trang chi tiết công thức với vai trò Chef: Chia sẻ lên Facebook (window.open sharer URL đã encode + POST /api/recipes/:id/share channel='facebook'). |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Khởi tạo phiên Chef (Bearer JWT CHEF; không gửi includePreviews; đọc đầy đủ mọi bài Free & Paid).<br>2. Mở /recipes/:id với dữ liệu kiểm thử.<br>3. Kiểm tra DOM nguyên liệu, quy trình, trình phát video, gate khóa và toolbar. |
| 7 | **Dữ liệu để kiểm thử** | route='/recipes/:id'; actor=Chef; isAuthenticated=True; Click Share Facebook trên RecipeDetailToolbar (recipeId=501) |
| 8 | **Kết quả mong đợi** | Mở popup facebook.com/sharer/sharer.php?u=... an toàn và tăng shareCount trên giao diện của Chef. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RecipesPage.jsx, RecipeDetailPage.jsx, contentPreview.js, recipeVideo.js, safeUrl.js. |

### 198. UI-RECIPES-0198 — /recipes/:id [Chef] — Suy giảm êm ái khi API ghi nhận lượt chia sẻ (/share) trả lỗi 500 hoặc timeout [UI-RECIPES-0198]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 198 |
| 2 | **ID/Mã kiểm thử** | UI-RECIPES-0198 |
| 3 | **Tên kiểm thử** | /recipes/:id [Chef] — Suy giảm êm ái khi API ghi nhận lượt chia sẻ (/share) trả lỗi 500 hoặc timeout [UI-RECIPES-0198] |
| 4 | **Mô tả kiểm thử** | Kiểm thử trang chi tiết công thức với vai trò Chef: Suy giảm êm ái khi API ghi nhận lượt chia sẻ (/share) trả lỗi 500 hoặc timeout. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Khởi tạo phiên Chef (Bearer JWT CHEF; không gửi includePreviews; đọc đầy đủ mọi bài Free & Paid).<br>2. Mở /recipes/:id với dữ liệu kiểm thử.<br>3. Kiểm tra DOM nguyên liệu, quy trình, trình phát video, gate khóa và toolbar. |
| 7 | **Dữ liệu để kiểm thử** | route='/recipes/:id'; actor=Chef; isAuthenticated=True; POST /api/recipes/501/share -> HTTP 500 |
| 8 | **Kết quả mong đợi** | Thao tác copy link trên trình duyệt của Chef vẫn hoàn tất, lỗi tăng bộ đếm được bắt gọn không làm sập trang chi tiết. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RecipesPage.jsx, RecipeDetailPage.jsx, contentPreview.js, recipeVideo.js, safeUrl.js. |

### 199. UI-RECIPES-0199 — /recipes/:id [Chef] — Hiển thị trình phát video Masterclass (contentType='VIDEO') theo tầng quyền truy cập [UI-RECIPES-0199]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 199 |
| 2 | **ID/Mã kiểm thử** | UI-RECIPES-0199 |
| 3 | **Tên kiểm thử** | /recipes/:id [Chef] — Hiển thị trình phát video Masterclass (contentType='VIDEO') theo tầng quyền truy cập [UI-RECIPES-0199] |
| 4 | **Mô tả kiểm thử** | Kiểm thử trang chi tiết công thức với vai trò Chef: Hiển thị trình phát video Masterclass (contentType='VIDEO') theo tầng quyền truy cập. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Khởi tạo phiên Chef (Bearer JWT CHEF; không gửi includePreviews; đọc đầy đủ mọi bài Free & Paid).<br>2. Mở /recipes/:id với dữ liệu kiểm thử.<br>3. Kiểm tra DOM nguyên liệu, quy trình, trình phát video, gate khóa và toolbar. |
| 7 | **Dữ liệu để kiểm thử** | route='/recipes/:id'; actor=Chef; isAuthenticated=True; recipeId=502; isFree=false; contentType='VIDEO'; videoUrl='https://www.youtube.com/watch?v=dQw4w9WgXcQ' |
| 8 | **Kết quả mong đợi** | Với quyền FULL của Chef: nhúng iframe https://www.youtube.com/embed/dQw4w9WgXcQ kèm nhãn 'CHEF MASTERCLASS BROADCAST'. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RecipesPage.jsx, RecipeDetailPage.jsx, contentPreview.js, recipeVideo.js, safeUrl.js. |

### 200. UI-RECIPES-0200 — /recipes/:id [Chef] — Chế độ In ấn Dossier 5 sao (@media print) trên bài viết đang mở [UI-RECIPES-0200]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 200 |
| 2 | **ID/Mã kiểm thử** | UI-RECIPES-0200 |
| 3 | **Tên kiểm thử** | /recipes/:id [Chef] — Chế độ In ấn Dossier 5 sao (@media print) trên bài viết đang mở [UI-RECIPES-0200] |
| 4 | **Mô tả kiểm thử** | Kiểm thử trang chi tiết công thức với vai trò Chef: Chế độ In ấn Dossier 5 sao (@media print) trên bài viết đang mở. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Khởi tạo phiên Chef (Bearer JWT CHEF; không gửi includePreviews; đọc đầy đủ mọi bài Free & Paid).<br>2. Mở /recipes/:id với dữ liệu kiểm thử.<br>3. Kiểm tra DOM nguyên liệu, quy trình, trình phát video, gate khóa và toolbar. |
| 7 | **Dữ liệu để kiểm thử** | route='/recipes/:id'; actor=Chef; isAuthenticated=True; Kích hoạt lệnh in trên /recipes/501 (Free) và /recipes/502 (Paid) |
| 8 | **Kết quả mong đợi** | Hiện watermark 'Official Culinary Dossier' và ẩn các nút tương tác thừa để Chef in trọn vẹn hồ sơ công thức. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RecipesPage.jsx, RecipeDetailPage.jsx, contentPreview.js, recipeVideo.js, safeUrl.js. |

### 201. UI-RECIPES-0201 — /recipes/:id [Admin] — Xem chi tiết công thức Miễn phí (isFree=true, recipeId=501) với đầy đủ nguyên liệu và quy trình [UI-RECIPES-0201]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 201 |
| 2 | **ID/Mã kiểm thử** | UI-RECIPES-0201 |
| 3 | **Tên kiểm thử** | /recipes/:id [Admin] — Xem chi tiết công thức Miễn phí (isFree=true, recipeId=501) với đầy đủ nguyên liệu và quy trình [UI-RECIPES-0201] |
| 4 | **Mô tả kiểm thử** | Kiểm thử trang chi tiết công thức với vai trò Admin: Xem chi tiết công thức Miễn phí (isFree=true, recipeId=501) với đầy đủ nguyên liệu và quy trình. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Khởi tạo phiên Admin (Bearer JWT ADMIN; không gửi includePreviews; đọc đầy đủ mọi bài Free & Paid).<br>2. Mở /recipes/:id với dữ liệu kiểm thử.<br>3. Kiểm tra DOM nguyên liệu, quy trình, trình phát video, gate khóa và toolbar. |
| 7 | **Dữ liệu để kiểm thử** | route='/recipes/:id'; actor=Admin; isAuthenticated=True; recipeId=501; isFree=true; accessLevel='FULL' |
| 8 | **Kết quả mong đợi** | Cho phép Admin đọc 100% nguyên liệu, 100% bước nấu và xem video hướng dẫn (nếu có); tuyệt đối không hiện PreviewGateCard. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RecipesPage.jsx, RecipeDetailPage.jsx, contentPreview.js, recipeVideo.js, safeUrl.js. |

### 202. UI-RECIPES-0202 — /recipes/:id [Admin] — Truy cập công thức Trả phí (isFree=false, recipeId=502) theo phản hồi phân quyền chuẩn của server [UI-RECIPES-0202]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 202 |
| 2 | **ID/Mã kiểm thử** | UI-RECIPES-0202 |
| 3 | **Tên kiểm thử** | /recipes/:id [Admin] — Truy cập công thức Trả phí (isFree=false, recipeId=502) theo phản hồi phân quyền chuẩn của server [UI-RECIPES-0202] |
| 4 | **Mô tả kiểm thử** | Kiểm thử trang chi tiết công thức với vai trò Admin: Truy cập công thức Trả phí (isFree=false, recipeId=502) theo phản hồi phân quyền chuẩn của server. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Khởi tạo phiên Admin (Bearer JWT ADMIN; không gửi includePreviews; đọc đầy đủ mọi bài Free & Paid).<br>2. Mở /recipes/:id với dữ liệu kiểm thử.<br>3. Kiểm tra DOM nguyên liệu, quy trình, trình phát video, gate khóa và toolbar. |
| 7 | **Dữ liệu để kiểm thử** | route='/recipes/:id'; actor=Admin; isAuthenticated=True; recipeId=502; isFree=false; 10 nguyên liệu, 10 bước nấu, có videoUrl |
| 8 | **Kết quả mong đợi** | Admin (quyền Tier-0): accessLevel='FULL' -> hiển thị 100% nguyên liệu, các bước nấu, video nhúng HTTPS và đầy đủ thanh công cụ Chia sẻ / In Dossier, không bị chặn bởi bất kỳ gate nào. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RecipesPage.jsx, RecipeDetailPage.jsx, contentPreview.js, recipeVideo.js, safeUrl.js. |

### 203. UI-RECIPES-0203 — /recipes/:id [Admin] — Cơ chế chống cắt đúp 30% (shouldClientTruncate = isPreview && !recipe.isContentTruncated) trên bài Paid [UI-RECIPES-0203]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 203 |
| 2 | **ID/Mã kiểm thử** | UI-RECIPES-0203 |
| 3 | **Tên kiểm thử** | /recipes/:id [Admin] — Cơ chế chống cắt đúp 30% (shouldClientTruncate = isPreview && !recipe.isContentTruncated) trên bài Paid [UI-RECIPES-0203] |
| 4 | **Mô tả kiểm thử** | Kiểm thử trang chi tiết công thức với vai trò Admin: Cơ chế chống cắt đúp 30% (shouldClientTruncate = isPreview && !recipe.isContentTruncated) trên bài Paid. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Khởi tạo phiên Admin (Bearer JWT ADMIN; không gửi includePreviews; đọc đầy đủ mọi bài Free & Paid).<br>2. Mở /recipes/:id với dữ liệu kiểm thử.<br>3. Kiểm tra DOM nguyên liệu, quy trình, trình phát video, gate khóa và toolbar. |
| 7 | **Dữ liệu để kiểm thử** | route='/recipes/:id'; actor=Admin; isAuthenticated=True; recipeId=502; server trả isContentTruncated=true khi PREVIEW hoặc false khi FULL |
| 8 | **Kết quả mong đợi** | Admin nhận accessLevel='FULL' (isPreview=false) nên buildHalfPreview giữ nguyên trọn vẹn 10/10 nguyên liệu và 10/10 bước nấu. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RecipesPage.jsx, RecipeDetailPage.jsx, contentPreview.js, recipeVideo.js, safeUrl.js. |

### 204. UI-RECIPES-0204 — /recipes/:id [Admin] — Fallback cắt 30% phía Client khi payload bài Paid chưa gắn cờ isContentTruncated (isContentTruncated=false) [UI-RECIPES-0204]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 204 |
| 2 | **ID/Mã kiểm thử** | UI-RECIPES-0204 |
| 3 | **Tên kiểm thử** | /recipes/:id [Admin] — Fallback cắt 30% phía Client khi payload bài Paid chưa gắn cờ isContentTruncated (isContentTruncated=false) [UI-RECIPES-0204] |
| 4 | **Mô tả kiểm thử** | Kiểm thử trang chi tiết công thức với vai trò Admin: Fallback cắt 30% phía Client khi payload bài Paid chưa gắn cờ isContentTruncated (isContentTruncated=false). |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Khởi tạo phiên Admin (Bearer JWT ADMIN; không gửi includePreviews; đọc đầy đủ mọi bài Free & Paid).<br>2. Mở /recipes/:id với dữ liệu kiểm thử.<br>3. Kiểm tra DOM nguyên liệu, quy trình, trình phát video, gate khóa và toolbar. |
| 7 | **Dữ liệu để kiểm thử** | route='/recipes/:id'; actor=Admin; isAuthenticated=True; recipeId=502; isFree=false; isContentTruncated=false; 10 nguyên liệu, 10 bước |
| 8 | **Kết quả mong đợi** | Với Admin có quyền FULL: isPreview=false nên không kích hoạt cắt client, hiển thị đủ 10 mục. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RecipesPage.jsx, RecipeDetailPage.jsx, contentPreview.js, recipeVideo.js, safeUrl.js. |

### 205. UI-RECIPES-0205 — /recipes/:id [Admin] — Xử lý khi endpoint GET /api/recipes/502 trả thẳng mã HTTP 403 Forbidden [UI-RECIPES-0205]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 205 |
| 2 | **ID/Mã kiểm thử** | UI-RECIPES-0205 |
| 3 | **Tên kiểm thử** | /recipes/:id [Admin] — Xử lý khi endpoint GET /api/recipes/502 trả thẳng mã HTTP 403 Forbidden [UI-RECIPES-0205] |
| 4 | **Mô tả kiểm thử** | Kiểm thử trang chi tiết công thức với vai trò Admin: Xử lý khi endpoint GET /api/recipes/502 trả thẳng mã HTTP 403 Forbidden. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Khởi tạo phiên Admin (Bearer JWT ADMIN; không gửi includePreviews; đọc đầy đủ mọi bài Free & Paid).<br>2. Mở /recipes/:id với dữ liệu kiểm thử.<br>3. Kiểm tra DOM nguyên liệu, quy trình, trình phát video, gate khóa và toolbar. |
| 7 | **Dữ liệu để kiểm thử** | route='/recipes/:id'; actor=Admin; isAuthenticated=True; GET /api/recipes/502 -> HTTP 403 Forbidden |
| 8 | **Kết quả mong đợi** | Render RecipeDetailErrorState (accessDenied=true) cho Admin đã đăng nhập kèm hướng dẫn kiểm tra/gia hạn gói thành viên mà không đẩy nhầm sang form tạo tài khoản mới. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RecipesPage.jsx, RecipeDetailPage.jsx, contentPreview.js, recipeVideo.js, safeUrl.js. |

### 206. UI-RECIPES-0206 — /recipes/:id [Admin] — Kiểm toán đồng bộ phiên đăng nhập khi trạng thái AuthContext thay đổi ngay trên trang /recipes/502 [UI-RECIPES-0206]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 206 |
| 2 | **ID/Mã kiểm thử** | UI-RECIPES-0206 |
| 3 | **Tên kiểm thử** | /recipes/:id [Admin] — Kiểm toán đồng bộ phiên đăng nhập khi trạng thái AuthContext thay đổi ngay trên trang /recipes/502 [UI-RECIPES-0206] |
| 4 | **Mô tả kiểm thử** | Kiểm thử trang chi tiết công thức với vai trò Admin: Kiểm toán đồng bộ phiên đăng nhập khi trạng thái AuthContext thay đổi ngay trên trang /recipes/502. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Khởi tạo phiên Admin (Bearer JWT ADMIN; không gửi includePreviews; đọc đầy đủ mọi bài Free & Paid).<br>2. Mở /recipes/:id với dữ liệu kiểm thử.<br>3. Kiểm tra DOM nguyên liệu, quy trình, trình phát video, gate khóa và toolbar. |
| 7 | **Dữ liệu để kiểm thử** | route='/recipes/:id'; actor=Admin; isAuthenticated=True; Mount /recipes/502 khi auth đang chuyển trạng thái (useEffect([id]) trên RecipeDetailPage.jsx L64) |
| 8 | **Kết quả mong đợi** | Kiểm toán Senior QA cho Admin: ghi nhận useEffect hiện chỉ phụ thuộc [id]; xác minh nút Retry / điều hướng lại nạp đúng header Authorization của Admin. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RecipesPage.jsx, RecipeDetailPage.jsx, contentPreview.js, recipeVideo.js, safeUrl.js. |

### 207. UI-RECIPES-0207 — /recipes/:id [Admin] — Công thức không tồn tại (HTTP 404) hoặc tham số route không phải số (/recipes/not-a-number) [UI-RECIPES-0207]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 207 |
| 2 | **ID/Mã kiểm thử** | UI-RECIPES-0207 |
| 3 | **Tên kiểm thử** | /recipes/:id [Admin] — Công thức không tồn tại (HTTP 404) hoặc tham số route không phải số (/recipes/not-a-number) [UI-RECIPES-0207] |
| 4 | **Mô tả kiểm thử** | Kiểm thử trang chi tiết công thức với vai trò Admin: Công thức không tồn tại (HTTP 404) hoặc tham số route không phải số (/recipes/not-a-number). |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Khởi tạo phiên Admin (Bearer JWT ADMIN; không gửi includePreviews; đọc đầy đủ mọi bài Free & Paid).<br>2. Mở /recipes/:id với dữ liệu kiểm thử.<br>3. Kiểm tra DOM nguyên liệu, quy trình, trình phát video, gate khóa và toolbar. |
| 7 | **Dữ liệu để kiểm thử** | route='/recipes/:id'; actor=Admin; isAuthenticated=True; GET /api/recipes/not-a-number -> 404 |
| 8 | **Kết quả mong đợi** | Hiển thị RecipeDetailErrorState (accessDenied=false) cho Admin kèm nút Retry và liên kết quay về /recipes; không văng lỗi runtime. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RecipesPage.jsx, RecipeDetailPage.jsx, contentPreview.js, recipeVideo.js, safeUrl.js. |

### 208. UI-RECIPES-0208 — /recipes/:id [Admin] — Phục hồi sau lỗi mạng / HTTP 500 trên /recipes/501 bằng nút Retry (gọi fetchRecipe()) [UI-RECIPES-0208]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 208 |
| 2 | **ID/Mã kiểm thử** | UI-RECIPES-0208 |
| 3 | **Tên kiểm thử** | /recipes/:id [Admin] — Phục hồi sau lỗi mạng / HTTP 500 trên /recipes/501 bằng nút Retry (gọi fetchRecipe()) [UI-RECIPES-0208] |
| 4 | **Mô tả kiểm thử** | Kiểm thử trang chi tiết công thức với vai trò Admin: Phục hồi sau lỗi mạng / HTTP 500 trên /recipes/501 bằng nút Retry (gọi fetchRecipe()). |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Khởi tạo phiên Admin (Bearer JWT ADMIN; không gửi includePreviews; đọc đầy đủ mọi bài Free & Paid).<br>2. Mở /recipes/:id với dữ liệu kiểm thử.<br>3. Kiểm tra DOM nguyên liệu, quy trình, trình phát video, gate khóa và toolbar. |
| 7 | **Dữ liệu để kiểm thử** | route='/recipes/:id'; actor=Admin; isAuthenticated=True; Lần 1: GET /recipes/501 -> 500; click Retry -> Lần 2: 200 OK |
| 8 | **Kết quả mong đợi** | Lần 1 hiển thị thông báo lỗi tải chi tiết; khi Admin bấm Retry, fetchRecipe() gửi lại kèm token hiện tại và render thành công bài viết. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RecipesPage.jsx, RecipeDetailPage.jsx, contentPreview.js, recipeVideo.js, safeUrl.js. |

### 209. UI-RECIPES-0209 — /recipes/:id [Admin] — Hiển thị khung xương RecipeDetailSkeleton chống nhảy bố cục (CLS) khi mạng chậm [UI-RECIPES-0209]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 209 |
| 2 | **ID/Mã kiểm thử** | UI-RECIPES-0209 |
| 3 | **Tên kiểm thử** | /recipes/:id [Admin] — Hiển thị khung xương RecipeDetailSkeleton chống nhảy bố cục (CLS) khi mạng chậm [UI-RECIPES-0209] |
| 4 | **Mô tả kiểm thử** | Kiểm thử trang chi tiết công thức với vai trò Admin: Hiển thị khung xương RecipeDetailSkeleton chống nhảy bố cục (CLS) khi mạng chậm. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Khởi tạo phiên Admin (Bearer JWT ADMIN; không gửi includePreviews; đọc đầy đủ mọi bài Free & Paid).<br>2. Mở /recipes/:id với dữ liệu kiểm thử.<br>3. Kiểm tra DOM nguyên liệu, quy trình, trình phát video, gate khóa và toolbar. |
| 7 | **Dữ liệu để kiểm thử** | route='/recipes/:id'; actor=Admin; isAuthenticated=True; GET /api/recipes/501 trễ 900ms |
| 8 | **Kết quả mong đợi** | Trong 900ms chờ phản hồi cho Admin, hiển thị RecipeDetailSkeleton giữ ổn định kích thước vùng hero và 2 cột trước khi đổ dữ liệu thật. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RecipesPage.jsx, RecipeDetailPage.jsx, contentPreview.js, recipeVideo.js, safeUrl.js. |

### 210. UI-RECIPES-0210 — /recipes/:id [Admin] — Phân tích danh sách nguyên liệu phân tách bằng xuống dòng CRLF/LF và dấu chấm tròn '•' [UI-RECIPES-0210]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 210 |
| 2 | **ID/Mã kiểm thử** | UI-RECIPES-0210 |
| 3 | **Tên kiểm thử** | /recipes/:id [Admin] — Phân tích danh sách nguyên liệu phân tách bằng xuống dòng CRLF/LF và dấu chấm tròn '•' [UI-RECIPES-0210] |
| 4 | **Mô tả kiểm thử** | Kiểm thử trang chi tiết công thức với vai trò Admin: Phân tích danh sách nguyên liệu phân tách bằng xuống dòng CRLF/LF và dấu chấm tròn '•'. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Khởi tạo phiên Admin (Bearer JWT ADMIN; không gửi includePreviews; đọc đầy đủ mọi bài Free & Paid).<br>2. Mở /recipes/:id với dữ liệu kiểm thử.<br>3. Kiểm tra DOM nguyên liệu, quy trình, trình phát video, gate khóa và toolbar. |
| 7 | **Dữ liệu để kiểm thử** | route='/recipes/:id'; actor=Admin; isAuthenticated=True; ingredients='• 200g Gạo Arborio\r\n• 50g Bơ lạt\n• 100ml Vang trắng\n• 1g Nghệ tây' |
| 8 | **Kết quả mong đợi** | parseIngredientList tách chuẩn và hiển thị đủ cả 4 mục sạch khoảng trắng cho Admin. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RecipesPage.jsx, RecipeDetailPage.jsx, contentPreview.js, recipeVideo.js, safeUrl.js. |

### 211. UI-RECIPES-0211 — /recipes/:id [Admin] — Bảo toàn dấu phẩy nằm trong ngoặc đơn nguyên liệu (regex /,(?![^(]*\))/) trên dòng đơn [UI-RECIPES-0211]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 211 |
| 2 | **ID/Mã kiểm thử** | UI-RECIPES-0211 |
| 3 | **Tên kiểm thử** | /recipes/:id [Admin] — Bảo toàn dấu phẩy nằm trong ngoặc đơn nguyên liệu (regex /,(?![^(]*\))/) trên dòng đơn [UI-RECIPES-0211] |
| 4 | **Mô tả kiểm thử** | Kiểm thử trang chi tiết công thức với vai trò Admin: Bảo toàn dấu phẩy nằm trong ngoặc đơn nguyên liệu (regex /,(?![^(]*\))/) trên dòng đơn. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Khởi tạo phiên Admin (Bearer JWT ADMIN; không gửi includePreviews; đọc đầy đủ mọi bài Free & Paid).<br>2. Mở /recipes/:id với dữ liệu kiểm thử.<br>3. Kiểm tra DOM nguyên liệu, quy trình, trình phát video, gate khóa và toolbar. |
| 7 | **Dữ liệu để kiểm thử** | route='/recipes/:id'; actor=Admin; isAuthenticated=True; ingredients='200g Bò Wagyu (thái mỏng, ướp tiêu), 10g Muối biển, 5g Tiêu đen, 15ml Dầu nấm' |
| 8 | **Kết quả mong đợi** | Hiển thị trọn vẹn 4 dòng nguyên liệu cho Admin, bảo toàn nguyên văn phần chú thích trong ngoặc đơn. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RecipesPage.jsx, RecipeDetailPage.jsx, contentPreview.js, recipeVideo.js, safeUrl.js. |

### 212. UI-RECIPES-0212 — /recipes/:id [Admin] — Xử lý công thức chỉ viết thành 1 đoạn văn dài duy nhất (single-paragraph fallback sang splitHalfText) [UI-RECIPES-0212]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 212 |
| 2 | **ID/Mã kiểm thử** | UI-RECIPES-0212 |
| 3 | **Tên kiểm thử** | /recipes/:id [Admin] — Xử lý công thức chỉ viết thành 1 đoạn văn dài duy nhất (single-paragraph fallback sang splitHalfText) [UI-RECIPES-0212] |
| 4 | **Mô tả kiểm thử** | Kiểm thử trang chi tiết công thức với vai trò Admin: Xử lý công thức chỉ viết thành 1 đoạn văn dài duy nhất (single-paragraph fallback sang splitHalfText). |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Khởi tạo phiên Admin (Bearer JWT ADMIN; không gửi includePreviews; đọc đầy đủ mọi bài Free & Paid).<br>2. Mở /recipes/:id với dữ liệu kiểm thử.<br>3. Kiểm tra DOM nguyên liệu, quy trình, trình phát video, gate khóa và toolbar. |
| 7 | **Dữ liệu để kiểm thử** | route='/recipes/:id'; actor=Admin; isAuthenticated=True; cookingProcedure gồm 1 đoạn 4 câu cân đối không xuống dòng |
| 8 | **Kết quả mong đợi** | Với quyền FULL của Admin, đoạn văn 4 câu hiển thị nguyên vẹn không bị cắt câu. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RecipesPage.jsx, RecipeDetailPage.jsx, contentPreview.js, recipeVideo.js, safeUrl.js. |

### 213. UI-RECIPES-0213 — /recipes/:id [Admin] — Xử lý biên văn bản chỉ có đúng 2 từ khi từ đầu rất ngắn trong bộ cắt preview [UI-RECIPES-0213]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 213 |
| 2 | **ID/Mã kiểm thử** | UI-RECIPES-0213 |
| 3 | **Tên kiểm thử** | /recipes/:id [Admin] — Xử lý biên văn bản chỉ có đúng 2 từ khi từ đầu rất ngắn trong bộ cắt preview [UI-RECIPES-0213] |
| 4 | **Mô tả kiểm thử** | Kiểm thử trang chi tiết công thức với vai trò Admin: Xử lý biên văn bản chỉ có đúng 2 từ khi từ đầu rất ngắn trong bộ cắt preview. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Khởi tạo phiên Admin (Bearer JWT ADMIN; không gửi includePreviews; đọc đầy đủ mọi bài Free & Paid).<br>2. Mở /recipes/:id với dữ liệu kiểm thử.<br>3. Kiểm tra DOM nguyên liệu, quy trình, trình phát video, gate khóa và toolbar. |
| 7 | **Dữ liệu để kiểm thử** | route='/recipes/:id'; actor=Admin; isAuthenticated=True; cookingProcedure='Đun sôi_lăn_tăn_120_phút_với_lửa_nhỏ' |
| 8 | **Kết quả mong đợi** | Với quyền FULL của Admin, hiển thị đầy đủ cả cụm 2 từ không gắn '...'. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RecipesPage.jsx, RecipeDetailPage.jsx, contentPreview.js, recipeVideo.js, safeUrl.js. |

### 214. UI-RECIPES-0214 — /recipes/:id [Admin] — Chống thực thi Stored XSS trong Tiêu đề, Nguyên liệu và Quy trình nấu [UI-RECIPES-0214]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 214 |
| 2 | **ID/Mã kiểm thử** | UI-RECIPES-0214 |
| 3 | **Tên kiểm thử** | /recipes/:id [Admin] — Chống thực thi Stored XSS trong Tiêu đề, Nguyên liệu và Quy trình nấu [UI-RECIPES-0214] |
| 4 | **Mô tả kiểm thử** | Kiểm thử trang chi tiết công thức với vai trò Admin: Chống thực thi Stored XSS trong Tiêu đề, Nguyên liệu và Quy trình nấu. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Khởi tạo phiên Admin (Bearer JWT ADMIN; không gửi includePreviews; đọc đầy đủ mọi bài Free & Paid).<br>2. Mở /recipes/:id với dữ liệu kiểm thử.<br>3. Kiểm tra DOM nguyên liệu, quy trình, trình phát video, gate khóa và toolbar. |
| 7 | **Dữ liệu để kiểm thử** | route='/recipes/:id'; actor=Admin; isAuthenticated=True; title='<script>alert(1)</script> Risotto'; ingredients='<img src=x onerror=alert(2)>' |
| 8 | **Kết quả mong đợi** | Trên phiên Admin, React escape hoàn toàn chuỗi HTML/script thành văn bản hiển thị an toàn, 0 thực thi mã độc. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RecipesPage.jsx, RecipeDetailPage.jsx, contentPreview.js, recipeVideo.js, safeUrl.js. |

### 215. UI-RECIPES-0215 — /recipes/:id [Admin] — Chống vỡ bố cục 2 cột Ingredients / Procedure khi gặp chuỗi văn bản dài 10.000 ký tự [UI-RECIPES-0215]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 215 |
| 2 | **ID/Mã kiểm thử** | UI-RECIPES-0215 |
| 3 | **Tên kiểm thử** | /recipes/:id [Admin] — Chống vỡ bố cục 2 cột Ingredients / Procedure khi gặp chuỗi văn bản dài 10.000 ký tự [UI-RECIPES-0215] |
| 4 | **Mô tả kiểm thử** | Kiểm thử trang chi tiết công thức với vai trò Admin: Chống vỡ bố cục 2 cột Ingredients / Procedure khi gặp chuỗi văn bản dài 10.000 ký tự. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Khởi tạo phiên Admin (Bearer JWT ADMIN; không gửi includePreviews; đọc đầy đủ mọi bài Free & Paid).<br>2. Mở /recipes/:id với dữ liệu kiểm thử.<br>3. Kiểm tra DOM nguyên liệu, quy trình, trình phát video, gate khóa và toolbar. |
| 7 | **Dữ liệu để kiểm thử** | route='/recipes/:id'; actor=Admin; isAuthenticated=True; 10.000 ký tự Unicode liên tiếp trong nguyên liệu và bước làm |
| 8 | **Kết quả mong đợi** | Bố cục 2 cột trên phiên Admin tự ngắt dòng gọn gàng, không đè lên thanh RecipeDetailToolbar hay phần bình luận. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RecipesPage.jsx, RecipeDetailPage.jsx, contentPreview.js, recipeVideo.js, safeUrl.js. |

### 216. UI-RECIPES-0216 — /recipes/:id [Admin] — Sao chép liên kết bài viết (Copy Link -> clipboard + POST /api/recipes/:id/share channel='link') [UI-RECIPES-0216]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 216 |
| 2 | **ID/Mã kiểm thử** | UI-RECIPES-0216 |
| 3 | **Tên kiểm thử** | /recipes/:id [Admin] — Sao chép liên kết bài viết (Copy Link -> clipboard + POST /api/recipes/:id/share channel='link') [UI-RECIPES-0216] |
| 4 | **Mô tả kiểm thử** | Kiểm thử trang chi tiết công thức với vai trò Admin: Sao chép liên kết bài viết (Copy Link -> clipboard + POST /api/recipes/:id/share channel='link'). |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Khởi tạo phiên Admin (Bearer JWT ADMIN; không gửi includePreviews; đọc đầy đủ mọi bài Free & Paid).<br>2. Mở /recipes/:id với dữ liệu kiểm thử.<br>3. Kiểm tra DOM nguyên liệu, quy trình, trình phát video, gate khóa và toolbar. |
| 7 | **Dữ liệu để kiểm thử** | route='/recipes/:id'; actor=Admin; isAuthenticated=True; Click Copy Link trên RecipeDetailToolbar (recipeId=501) |
| 8 | **Kết quả mong đợi** | Sao chép URL vào clipboard cho Admin, hiện xác nhận 'Copied' trong 3000ms và cập nhật shareCount từ phản hồi API. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RecipesPage.jsx, RecipeDetailPage.jsx, contentPreview.js, recipeVideo.js, safeUrl.js. |

### 217. UI-RECIPES-0217 — /recipes/:id [Admin] — Chia sẻ lên Facebook (window.open sharer URL đã encode + POST /api/recipes/:id/share channel='facebook') [UI-RECIPES-0217]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 217 |
| 2 | **ID/Mã kiểm thử** | UI-RECIPES-0217 |
| 3 | **Tên kiểm thử** | /recipes/:id [Admin] — Chia sẻ lên Facebook (window.open sharer URL đã encode + POST /api/recipes/:id/share channel='facebook') [UI-RECIPES-0217] |
| 4 | **Mô tả kiểm thử** | Kiểm thử trang chi tiết công thức với vai trò Admin: Chia sẻ lên Facebook (window.open sharer URL đã encode + POST /api/recipes/:id/share channel='facebook'). |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Khởi tạo phiên Admin (Bearer JWT ADMIN; không gửi includePreviews; đọc đầy đủ mọi bài Free & Paid).<br>2. Mở /recipes/:id với dữ liệu kiểm thử.<br>3. Kiểm tra DOM nguyên liệu, quy trình, trình phát video, gate khóa và toolbar. |
| 7 | **Dữ liệu để kiểm thử** | route='/recipes/:id'; actor=Admin; isAuthenticated=True; Click Share Facebook trên RecipeDetailToolbar (recipeId=501) |
| 8 | **Kết quả mong đợi** | Mở popup facebook.com/sharer/sharer.php?u=... an toàn và tăng shareCount trên giao diện của Admin. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RecipesPage.jsx, RecipeDetailPage.jsx, contentPreview.js, recipeVideo.js, safeUrl.js. |

### 218. UI-RECIPES-0218 — /recipes/:id [Admin] — Suy giảm êm ái khi API ghi nhận lượt chia sẻ (/share) trả lỗi 500 hoặc timeout [UI-RECIPES-0218]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 218 |
| 2 | **ID/Mã kiểm thử** | UI-RECIPES-0218 |
| 3 | **Tên kiểm thử** | /recipes/:id [Admin] — Suy giảm êm ái khi API ghi nhận lượt chia sẻ (/share) trả lỗi 500 hoặc timeout [UI-RECIPES-0218] |
| 4 | **Mô tả kiểm thử** | Kiểm thử trang chi tiết công thức với vai trò Admin: Suy giảm êm ái khi API ghi nhận lượt chia sẻ (/share) trả lỗi 500 hoặc timeout. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Khởi tạo phiên Admin (Bearer JWT ADMIN; không gửi includePreviews; đọc đầy đủ mọi bài Free & Paid).<br>2. Mở /recipes/:id với dữ liệu kiểm thử.<br>3. Kiểm tra DOM nguyên liệu, quy trình, trình phát video, gate khóa và toolbar. |
| 7 | **Dữ liệu để kiểm thử** | route='/recipes/:id'; actor=Admin; isAuthenticated=True; POST /api/recipes/501/share -> HTTP 500 |
| 8 | **Kết quả mong đợi** | Thao tác copy link trên trình duyệt của Admin vẫn hoàn tất, lỗi tăng bộ đếm được bắt gọn không làm sập trang chi tiết. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RecipesPage.jsx, RecipeDetailPage.jsx, contentPreview.js, recipeVideo.js, safeUrl.js. |

### 219. UI-RECIPES-0219 — /recipes/:id [Admin] — Hiển thị trình phát video Masterclass (contentType='VIDEO') theo tầng quyền truy cập [UI-RECIPES-0219]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 219 |
| 2 | **ID/Mã kiểm thử** | UI-RECIPES-0219 |
| 3 | **Tên kiểm thử** | /recipes/:id [Admin] — Hiển thị trình phát video Masterclass (contentType='VIDEO') theo tầng quyền truy cập [UI-RECIPES-0219] |
| 4 | **Mô tả kiểm thử** | Kiểm thử trang chi tiết công thức với vai trò Admin: Hiển thị trình phát video Masterclass (contentType='VIDEO') theo tầng quyền truy cập. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Khởi tạo phiên Admin (Bearer JWT ADMIN; không gửi includePreviews; đọc đầy đủ mọi bài Free & Paid).<br>2. Mở /recipes/:id với dữ liệu kiểm thử.<br>3. Kiểm tra DOM nguyên liệu, quy trình, trình phát video, gate khóa và toolbar. |
| 7 | **Dữ liệu để kiểm thử** | route='/recipes/:id'; actor=Admin; isAuthenticated=True; recipeId=502; isFree=false; contentType='VIDEO'; videoUrl='https://www.youtube.com/watch?v=dQw4w9WgXcQ' |
| 8 | **Kết quả mong đợi** | Với quyền FULL của Admin: nhúng iframe https://www.youtube.com/embed/dQw4w9WgXcQ kèm nhãn 'CHEF MASTERCLASS BROADCAST'. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RecipesPage.jsx, RecipeDetailPage.jsx, contentPreview.js, recipeVideo.js, safeUrl.js. |

### 220. UI-RECIPES-0220 — /recipes/:id [Admin] — Chế độ In ấn Dossier 5 sao (@media print) trên bài viết đang mở [UI-RECIPES-0220]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 220 |
| 2 | **ID/Mã kiểm thử** | UI-RECIPES-0220 |
| 3 | **Tên kiểm thử** | /recipes/:id [Admin] — Chế độ In ấn Dossier 5 sao (@media print) trên bài viết đang mở [UI-RECIPES-0220] |
| 4 | **Mô tả kiểm thử** | Kiểm thử trang chi tiết công thức với vai trò Admin: Chế độ In ấn Dossier 5 sao (@media print) trên bài viết đang mở. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Khởi tạo phiên Admin (Bearer JWT ADMIN; không gửi includePreviews; đọc đầy đủ mọi bài Free & Paid).<br>2. Mở /recipes/:id với dữ liệu kiểm thử.<br>3. Kiểm tra DOM nguyên liệu, quy trình, trình phát video, gate khóa và toolbar. |
| 7 | **Dữ liệu để kiểm thử** | route='/recipes/:id'; actor=Admin; isAuthenticated=True; Kích hoạt lệnh in trên /recipes/501 (Free) và /recipes/502 (Paid) |
| 8 | **Kết quả mong đợi** | Hiện watermark 'Official Culinary Dossier' và ẩn các nút tương tác thừa để Admin in trọn vẹn hồ sơ công thức. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RecipesPage.jsx, RecipeDetailPage.jsx, contentPreview.js, recipeVideo.js, safeUrl.js. |

### 221. UI-RECIPES-0221 — Media & SafeUrl [RecipeVideoPlayer trên RecipeDetailPage]: YouTube watch URL chuẩn [UI-RECIPES-0221]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 221 |
| 2 | **ID/Mã kiểm thử** | UI-RECIPES-0221 |
| 3 | **Tên kiểm thử** | Media & SafeUrl [RecipeVideoPlayer trên RecipeDetailPage]: YouTube watch URL chuẩn [UI-RECIPES-0221] |
| 4 | **Mô tả kiểm thử** | Kiểm chứng bảo mật URL và xử lý media tại 'RecipeVideoPlayer trên RecipeDetailPage': YouTube watch URL chuẩn. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Mở bề mặt kiểm thử: Render component trình phát trên trang chi tiết /recipes/501.<br>2. Truyền giá trị media/URL='https://www.youtube.com/watch?v=dQw4w9WgXcQ'.<br>3. Kiểm tra kết quả hàm helper và phần tử DOM/validation sinh ra. |
| 7 | **Dữ liệu để kiểm thử** | surface='RecipeVideoPlayer trên RecipeDetailPage'; inputUrl='https://www.youtube.com/watch?v=dQw4w9WgXcQ' |
| 8 | **Kết quả mong đợi** | Hợp lệ HTTPS YouTube -> embed https://www.youtube.com/embed/dQw4w9WgXcQ. Tại RecipeVideoPlayer trên RecipeDetailPage: Nếu hợp lệ video/embed thì tạo đúng <iframe> hoặc <video controls>; nếu bị từ chối thì ẩn player an toàn không sinh thẻ DOM hỏng. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RecipesPage.jsx, RecipeDetailPage.jsx, contentPreview.js, recipeVideo.js, safeUrl.js. |

### 222. UI-RECIPES-0222 — Media & SafeUrl [RecipeCard & PreviewRecipeImage trên danh sách /recipes]: YouTube watch URL chuẩn [UI-RECIPES-0222]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 222 |
| 2 | **ID/Mã kiểm thử** | UI-RECIPES-0222 |
| 3 | **Tên kiểm thử** | Media & SafeUrl [RecipeCard & PreviewRecipeImage trên danh sách /recipes]: YouTube watch URL chuẩn [UI-RECIPES-0222] |
| 4 | **Mô tả kiểm thử** | Kiểm chứng bảo mật URL và xử lý media tại 'RecipeCard & PreviewRecipeImage trên danh sách /recipes': YouTube watch URL chuẩn. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Mở bề mặt kiểm thử: Render thẻ công thức và thumbnail trên lưới danh mục.<br>2. Truyền giá trị media/URL='https://www.youtube.com/watch?v=dQw4w9WgXcQ'.<br>3. Kiểm tra kết quả hàm helper và phần tử DOM/validation sinh ra. |
| 7 | **Dữ liệu để kiểm thử** | surface='RecipeCard & PreviewRecipeImage trên danh sách /recipes'; inputUrl='https://www.youtube.com/watch?v=dQw4w9WgXcQ' |
| 8 | **Kết quả mong đợi** | Hợp lệ HTTPS YouTube -> embed https://www.youtube.com/embed/dQw4w9WgXcQ. Tại RecipeCard & PreviewRecipeImage trên danh sách /recipes: Ảnh qua getSafeHttpsUrl/getSafeMediaUrl; nếu null hoặc lỗi tải onError thì tự chuyển về FALLBACK_RECIPE_IMAGE không vỡ khung thẻ. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RecipesPage.jsx, RecipeDetailPage.jsx, contentPreview.js, recipeVideo.js, safeUrl.js. |

### 223. UI-RECIPES-0223 — Media & SafeUrl [RecipeVideoField validation trong Modal Tạo/Sửa (MyRecipes & Admin)]: YouTube watch URL chuẩn [UI-RECIPES-0223]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 223 |
| 2 | **ID/Mã kiểm thử** | UI-RECIPES-0223 |
| 3 | **Tên kiểm thử** | Media & SafeUrl [RecipeVideoField validation trong Modal Tạo/Sửa (MyRecipes & Admin)]: YouTube watch URL chuẩn [UI-RECIPES-0223] |
| 4 | **Mô tả kiểm thử** | Kiểm chứng bảo mật URL và xử lý media tại 'RecipeVideoField validation trong Modal Tạo/Sửa (MyRecipes & Admin)': YouTube watch URL chuẩn. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Mở bề mặt kiểm thử: Người dùng nhập giá trị vào ô Video URL / Thumbnail rồi bấm Save.<br>2. Truyền giá trị media/URL='https://www.youtube.com/watch?v=dQw4w9WgXcQ'.<br>3. Kiểm tra kết quả hàm helper và phần tử DOM/validation sinh ra. |
| 7 | **Dữ liệu để kiểm thử** | surface='RecipeVideoField validation trong Modal Tạo/Sửa (MyRecipes & Admin)'; inputUrl='https://www.youtube.com/watch?v=dQw4w9WgXcQ' |
| 8 | **Kết quả mong đợi** | Hợp lệ HTTPS YouTube -> embed https://www.youtube.com/embed/dQw4w9WgXcQ. Tại RecipeVideoField validation trong Modal Tạo/Sửa (MyRecipes & Admin): isSupportedRecipeVideoUrl kiểm tra trước khi gọi API: hợp lệ cho phép submit, không hợp lệ chặn submit ngay tại form kèm thông báo lỗi rõ ràng. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RecipesPage.jsx, RecipeDetailPage.jsx, contentPreview.js, recipeVideo.js, safeUrl.js. |

### 224. UI-RECIPES-0224 — Media & SafeUrl [RecipeVideoPlayer trên RecipeDetailPage]: YouTube rút gọn youtu.be [UI-RECIPES-0224]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 224 |
| 2 | **ID/Mã kiểm thử** | UI-RECIPES-0224 |
| 3 | **Tên kiểm thử** | Media & SafeUrl [RecipeVideoPlayer trên RecipeDetailPage]: YouTube rút gọn youtu.be [UI-RECIPES-0224] |
| 4 | **Mô tả kiểm thử** | Kiểm chứng bảo mật URL và xử lý media tại 'RecipeVideoPlayer trên RecipeDetailPage': YouTube rút gọn youtu.be. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Mở bề mặt kiểm thử: Render component trình phát trên trang chi tiết /recipes/501.<br>2. Truyền giá trị media/URL='https://youtu.be/dQw4w9WgXcQ?t=30'.<br>3. Kiểm tra kết quả hàm helper và phần tử DOM/validation sinh ra. |
| 7 | **Dữ liệu để kiểm thử** | surface='RecipeVideoPlayer trên RecipeDetailPage'; inputUrl='https://youtu.be/dQw4w9WgXcQ?t=30' |
| 8 | **Kết quả mong đợi** | Hợp lệ HTTPS youtu.be -> trích đúng ID 11 ký tự sang embed URL. Tại RecipeVideoPlayer trên RecipeDetailPage: Nếu hợp lệ video/embed thì tạo đúng <iframe> hoặc <video controls>; nếu bị từ chối thì ẩn player an toàn không sinh thẻ DOM hỏng. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RecipesPage.jsx, RecipeDetailPage.jsx, contentPreview.js, recipeVideo.js, safeUrl.js. |

### 225. UI-RECIPES-0225 — Media & SafeUrl [RecipeCard & PreviewRecipeImage trên danh sách /recipes]: YouTube rút gọn youtu.be [UI-RECIPES-0225]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 225 |
| 2 | **ID/Mã kiểm thử** | UI-RECIPES-0225 |
| 3 | **Tên kiểm thử** | Media & SafeUrl [RecipeCard & PreviewRecipeImage trên danh sách /recipes]: YouTube rút gọn youtu.be [UI-RECIPES-0225] |
| 4 | **Mô tả kiểm thử** | Kiểm chứng bảo mật URL và xử lý media tại 'RecipeCard & PreviewRecipeImage trên danh sách /recipes': YouTube rút gọn youtu.be. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Mở bề mặt kiểm thử: Render thẻ công thức và thumbnail trên lưới danh mục.<br>2. Truyền giá trị media/URL='https://youtu.be/dQw4w9WgXcQ?t=30'.<br>3. Kiểm tra kết quả hàm helper và phần tử DOM/validation sinh ra. |
| 7 | **Dữ liệu để kiểm thử** | surface='RecipeCard & PreviewRecipeImage trên danh sách /recipes'; inputUrl='https://youtu.be/dQw4w9WgXcQ?t=30' |
| 8 | **Kết quả mong đợi** | Hợp lệ HTTPS youtu.be -> trích đúng ID 11 ký tự sang embed URL. Tại RecipeCard & PreviewRecipeImage trên danh sách /recipes: Ảnh qua getSafeHttpsUrl/getSafeMediaUrl; nếu null hoặc lỗi tải onError thì tự chuyển về FALLBACK_RECIPE_IMAGE không vỡ khung thẻ. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RecipesPage.jsx, RecipeDetailPage.jsx, contentPreview.js, recipeVideo.js, safeUrl.js. |

### 226. UI-RECIPES-0226 — Media & SafeUrl [RecipeVideoField validation trong Modal Tạo/Sửa (MyRecipes & Admin)]: YouTube rút gọn youtu.be [UI-RECIPES-0226]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 226 |
| 2 | **ID/Mã kiểm thử** | UI-RECIPES-0226 |
| 3 | **Tên kiểm thử** | Media & SafeUrl [RecipeVideoField validation trong Modal Tạo/Sửa (MyRecipes & Admin)]: YouTube rút gọn youtu.be [UI-RECIPES-0226] |
| 4 | **Mô tả kiểm thử** | Kiểm chứng bảo mật URL và xử lý media tại 'RecipeVideoField validation trong Modal Tạo/Sửa (MyRecipes & Admin)': YouTube rút gọn youtu.be. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Mở bề mặt kiểm thử: Người dùng nhập giá trị vào ô Video URL / Thumbnail rồi bấm Save.<br>2. Truyền giá trị media/URL='https://youtu.be/dQw4w9WgXcQ?t=30'.<br>3. Kiểm tra kết quả hàm helper và phần tử DOM/validation sinh ra. |
| 7 | **Dữ liệu để kiểm thử** | surface='RecipeVideoField validation trong Modal Tạo/Sửa (MyRecipes & Admin)'; inputUrl='https://youtu.be/dQw4w9WgXcQ?t=30' |
| 8 | **Kết quả mong đợi** | Hợp lệ HTTPS youtu.be -> trích đúng ID 11 ký tự sang embed URL. Tại RecipeVideoField validation trong Modal Tạo/Sửa (MyRecipes & Admin): isSupportedRecipeVideoUrl kiểm tra trước khi gọi API: hợp lệ cho phép submit, không hợp lệ chặn submit ngay tại form kèm thông báo lỗi rõ ràng. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RecipesPage.jsx, RecipeDetailPage.jsx, contentPreview.js, recipeVideo.js, safeUrl.js. |

### 227. UI-RECIPES-0227 — Media & SafeUrl [RecipeVideoPlayer trên RecipeDetailPage]: YouTube Shorts URL [UI-RECIPES-0227]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 227 |
| 2 | **ID/Mã kiểm thử** | UI-RECIPES-0227 |
| 3 | **Tên kiểm thử** | Media & SafeUrl [RecipeVideoPlayer trên RecipeDetailPage]: YouTube Shorts URL [UI-RECIPES-0227] |
| 4 | **Mô tả kiểm thử** | Kiểm chứng bảo mật URL và xử lý media tại 'RecipeVideoPlayer trên RecipeDetailPage': YouTube Shorts URL. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Mở bề mặt kiểm thử: Render component trình phát trên trang chi tiết /recipes/501.<br>2. Truyền giá trị media/URL='https://youtube.com/shorts/dQw4w9WgXcQ'.<br>3. Kiểm tra kết quả hàm helper và phần tử DOM/validation sinh ra. |
| 7 | **Dữ liệu để kiểm thử** | surface='RecipeVideoPlayer trên RecipeDetailPage'; inputUrl='https://youtube.com/shorts/dQw4w9WgXcQ' |
| 8 | **Kết quả mong đợi** | Hợp lệ YouTube Shorts -> chuyển thành embed URL chuẩn. Tại RecipeVideoPlayer trên RecipeDetailPage: Nếu hợp lệ video/embed thì tạo đúng <iframe> hoặc <video controls>; nếu bị từ chối thì ẩn player an toàn không sinh thẻ DOM hỏng. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RecipesPage.jsx, RecipeDetailPage.jsx, contentPreview.js, recipeVideo.js, safeUrl.js. |

### 228. UI-RECIPES-0228 — Media & SafeUrl [RecipeCard & PreviewRecipeImage trên danh sách /recipes]: YouTube Shorts URL [UI-RECIPES-0228]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 228 |
| 2 | **ID/Mã kiểm thử** | UI-RECIPES-0228 |
| 3 | **Tên kiểm thử** | Media & SafeUrl [RecipeCard & PreviewRecipeImage trên danh sách /recipes]: YouTube Shorts URL [UI-RECIPES-0228] |
| 4 | **Mô tả kiểm thử** | Kiểm chứng bảo mật URL và xử lý media tại 'RecipeCard & PreviewRecipeImage trên danh sách /recipes': YouTube Shorts URL. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Mở bề mặt kiểm thử: Render thẻ công thức và thumbnail trên lưới danh mục.<br>2. Truyền giá trị media/URL='https://youtube.com/shorts/dQw4w9WgXcQ'.<br>3. Kiểm tra kết quả hàm helper và phần tử DOM/validation sinh ra. |
| 7 | **Dữ liệu để kiểm thử** | surface='RecipeCard & PreviewRecipeImage trên danh sách /recipes'; inputUrl='https://youtube.com/shorts/dQw4w9WgXcQ' |
| 8 | **Kết quả mong đợi** | Hợp lệ YouTube Shorts -> chuyển thành embed URL chuẩn. Tại RecipeCard & PreviewRecipeImage trên danh sách /recipes: Ảnh qua getSafeHttpsUrl/getSafeMediaUrl; nếu null hoặc lỗi tải onError thì tự chuyển về FALLBACK_RECIPE_IMAGE không vỡ khung thẻ. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RecipesPage.jsx, RecipeDetailPage.jsx, contentPreview.js, recipeVideo.js, safeUrl.js. |

### 229. UI-RECIPES-0229 — Media & SafeUrl [RecipeVideoField validation trong Modal Tạo/Sửa (MyRecipes & Admin)]: YouTube Shorts URL [UI-RECIPES-0229]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 229 |
| 2 | **ID/Mã kiểm thử** | UI-RECIPES-0229 |
| 3 | **Tên kiểm thử** | Media & SafeUrl [RecipeVideoField validation trong Modal Tạo/Sửa (MyRecipes & Admin)]: YouTube Shorts URL [UI-RECIPES-0229] |
| 4 | **Mô tả kiểm thử** | Kiểm chứng bảo mật URL và xử lý media tại 'RecipeVideoField validation trong Modal Tạo/Sửa (MyRecipes & Admin)': YouTube Shorts URL. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Mở bề mặt kiểm thử: Người dùng nhập giá trị vào ô Video URL / Thumbnail rồi bấm Save.<br>2. Truyền giá trị media/URL='https://youtube.com/shorts/dQw4w9WgXcQ'.<br>3. Kiểm tra kết quả hàm helper và phần tử DOM/validation sinh ra. |
| 7 | **Dữ liệu để kiểm thử** | surface='RecipeVideoField validation trong Modal Tạo/Sửa (MyRecipes & Admin)'; inputUrl='https://youtube.com/shorts/dQw4w9WgXcQ' |
| 8 | **Kết quả mong đợi** | Hợp lệ YouTube Shorts -> chuyển thành embed URL chuẩn. Tại RecipeVideoField validation trong Modal Tạo/Sửa (MyRecipes & Admin): isSupportedRecipeVideoUrl kiểm tra trước khi gọi API: hợp lệ cho phép submit, không hợp lệ chặn submit ngay tại form kèm thông báo lỗi rõ ràng. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RecipesPage.jsx, RecipeDetailPage.jsx, contentPreview.js, recipeVideo.js, safeUrl.js. |

### 230. UI-RECIPES-0230 — Media & SafeUrl [RecipeVideoPlayer trên RecipeDetailPage]: YouTube Live URL [UI-RECIPES-0230]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 230 |
| 2 | **ID/Mã kiểm thử** | UI-RECIPES-0230 |
| 3 | **Tên kiểm thử** | Media & SafeUrl [RecipeVideoPlayer trên RecipeDetailPage]: YouTube Live URL [UI-RECIPES-0230] |
| 4 | **Mô tả kiểm thử** | Kiểm chứng bảo mật URL và xử lý media tại 'RecipeVideoPlayer trên RecipeDetailPage': YouTube Live URL. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Mở bề mặt kiểm thử: Render component trình phát trên trang chi tiết /recipes/501.<br>2. Truyền giá trị media/URL='https://m.youtube.com/live/dQw4w9WgXcQ'.<br>3. Kiểm tra kết quả hàm helper và phần tử DOM/validation sinh ra. |
| 7 | **Dữ liệu để kiểm thử** | surface='RecipeVideoPlayer trên RecipeDetailPage'; inputUrl='https://m.youtube.com/live/dQw4w9WgXcQ' |
| 8 | **Kết quả mong đợi** | Hợp lệ m.youtube.com/live -> chuyển thành embed URL chuẩn. Tại RecipeVideoPlayer trên RecipeDetailPage: Nếu hợp lệ video/embed thì tạo đúng <iframe> hoặc <video controls>; nếu bị từ chối thì ẩn player an toàn không sinh thẻ DOM hỏng. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RecipesPage.jsx, RecipeDetailPage.jsx, contentPreview.js, recipeVideo.js, safeUrl.js. |

### 231. UI-RECIPES-0231 — Media & SafeUrl [RecipeCard & PreviewRecipeImage trên danh sách /recipes]: YouTube Live URL [UI-RECIPES-0231]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 231 |
| 2 | **ID/Mã kiểm thử** | UI-RECIPES-0231 |
| 3 | **Tên kiểm thử** | Media & SafeUrl [RecipeCard & PreviewRecipeImage trên danh sách /recipes]: YouTube Live URL [UI-RECIPES-0231] |
| 4 | **Mô tả kiểm thử** | Kiểm chứng bảo mật URL và xử lý media tại 'RecipeCard & PreviewRecipeImage trên danh sách /recipes': YouTube Live URL. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Mở bề mặt kiểm thử: Render thẻ công thức và thumbnail trên lưới danh mục.<br>2. Truyền giá trị media/URL='https://m.youtube.com/live/dQw4w9WgXcQ'.<br>3. Kiểm tra kết quả hàm helper và phần tử DOM/validation sinh ra. |
| 7 | **Dữ liệu để kiểm thử** | surface='RecipeCard & PreviewRecipeImage trên danh sách /recipes'; inputUrl='https://m.youtube.com/live/dQw4w9WgXcQ' |
| 8 | **Kết quả mong đợi** | Hợp lệ m.youtube.com/live -> chuyển thành embed URL chuẩn. Tại RecipeCard & PreviewRecipeImage trên danh sách /recipes: Ảnh qua getSafeHttpsUrl/getSafeMediaUrl; nếu null hoặc lỗi tải onError thì tự chuyển về FALLBACK_RECIPE_IMAGE không vỡ khung thẻ. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RecipesPage.jsx, RecipeDetailPage.jsx, contentPreview.js, recipeVideo.js, safeUrl.js. |

### 232. UI-RECIPES-0232 — Media & SafeUrl [RecipeVideoField validation trong Modal Tạo/Sửa (MyRecipes & Admin)]: YouTube Live URL [UI-RECIPES-0232]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 232 |
| 2 | **ID/Mã kiểm thử** | UI-RECIPES-0232 |
| 3 | **Tên kiểm thử** | Media & SafeUrl [RecipeVideoField validation trong Modal Tạo/Sửa (MyRecipes & Admin)]: YouTube Live URL [UI-RECIPES-0232] |
| 4 | **Mô tả kiểm thử** | Kiểm chứng bảo mật URL và xử lý media tại 'RecipeVideoField validation trong Modal Tạo/Sửa (MyRecipes & Admin)': YouTube Live URL. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Mở bề mặt kiểm thử: Người dùng nhập giá trị vào ô Video URL / Thumbnail rồi bấm Save.<br>2. Truyền giá trị media/URL='https://m.youtube.com/live/dQw4w9WgXcQ'.<br>3. Kiểm tra kết quả hàm helper và phần tử DOM/validation sinh ra. |
| 7 | **Dữ liệu để kiểm thử** | surface='RecipeVideoField validation trong Modal Tạo/Sửa (MyRecipes & Admin)'; inputUrl='https://m.youtube.com/live/dQw4w9WgXcQ' |
| 8 | **Kết quả mong đợi** | Hợp lệ m.youtube.com/live -> chuyển thành embed URL chuẩn. Tại RecipeVideoField validation trong Modal Tạo/Sửa (MyRecipes & Admin): isSupportedRecipeVideoUrl kiểm tra trước khi gọi API: hợp lệ cho phép submit, không hợp lệ chặn submit ngay tại form kèm thông báo lỗi rõ ràng. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RecipesPage.jsx, RecipeDetailPage.jsx, contentPreview.js, recipeVideo.js, safeUrl.js. |

### 233. UI-RECIPES-0233 — Media & SafeUrl [RecipeVideoPlayer trên RecipeDetailPage]: YouTube Embed URL sẵn có [UI-RECIPES-0233]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 233 |
| 2 | **ID/Mã kiểm thử** | UI-RECIPES-0233 |
| 3 | **Tên kiểm thử** | Media & SafeUrl [RecipeVideoPlayer trên RecipeDetailPage]: YouTube Embed URL sẵn có [UI-RECIPES-0233] |
| 4 | **Mô tả kiểm thử** | Kiểm chứng bảo mật URL và xử lý media tại 'RecipeVideoPlayer trên RecipeDetailPage': YouTube Embed URL sẵn có. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Mở bề mặt kiểm thử: Render component trình phát trên trang chi tiết /recipes/501.<br>2. Truyền giá trị media/URL='https://www.youtube.com/embed/dQw4w9WgXcQ'.<br>3. Kiểm tra kết quả hàm helper và phần tử DOM/validation sinh ra. |
| 7 | **Dữ liệu để kiểm thử** | surface='RecipeVideoPlayer trên RecipeDetailPage'; inputUrl='https://www.youtube.com/embed/dQw4w9WgXcQ' |
| 8 | **Kết quả mong đợi** | Giữ nguyên embed URL HTTPS hợp lệ. Tại RecipeVideoPlayer trên RecipeDetailPage: Nếu hợp lệ video/embed thì tạo đúng <iframe> hoặc <video controls>; nếu bị từ chối thì ẩn player an toàn không sinh thẻ DOM hỏng. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RecipesPage.jsx, RecipeDetailPage.jsx, contentPreview.js, recipeVideo.js, safeUrl.js. |

### 234. UI-RECIPES-0234 — Media & SafeUrl [RecipeCard & PreviewRecipeImage trên danh sách /recipes]: YouTube Embed URL sẵn có [UI-RECIPES-0234]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 234 |
| 2 | **ID/Mã kiểm thử** | UI-RECIPES-0234 |
| 3 | **Tên kiểm thử** | Media & SafeUrl [RecipeCard & PreviewRecipeImage trên danh sách /recipes]: YouTube Embed URL sẵn có [UI-RECIPES-0234] |
| 4 | **Mô tả kiểm thử** | Kiểm chứng bảo mật URL và xử lý media tại 'RecipeCard & PreviewRecipeImage trên danh sách /recipes': YouTube Embed URL sẵn có. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Mở bề mặt kiểm thử: Render thẻ công thức và thumbnail trên lưới danh mục.<br>2. Truyền giá trị media/URL='https://www.youtube.com/embed/dQw4w9WgXcQ'.<br>3. Kiểm tra kết quả hàm helper và phần tử DOM/validation sinh ra. |
| 7 | **Dữ liệu để kiểm thử** | surface='RecipeCard & PreviewRecipeImage trên danh sách /recipes'; inputUrl='https://www.youtube.com/embed/dQw4w9WgXcQ' |
| 8 | **Kết quả mong đợi** | Giữ nguyên embed URL HTTPS hợp lệ. Tại RecipeCard & PreviewRecipeImage trên danh sách /recipes: Ảnh qua getSafeHttpsUrl/getSafeMediaUrl; nếu null hoặc lỗi tải onError thì tự chuyển về FALLBACK_RECIPE_IMAGE không vỡ khung thẻ. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RecipesPage.jsx, RecipeDetailPage.jsx, contentPreview.js, recipeVideo.js, safeUrl.js. |

### 235. UI-RECIPES-0235 — Media & SafeUrl [RecipeVideoField validation trong Modal Tạo/Sửa (MyRecipes & Admin)]: YouTube Embed URL sẵn có [UI-RECIPES-0235]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 235 |
| 2 | **ID/Mã kiểm thử** | UI-RECIPES-0235 |
| 3 | **Tên kiểm thử** | Media & SafeUrl [RecipeVideoField validation trong Modal Tạo/Sửa (MyRecipes & Admin)]: YouTube Embed URL sẵn có [UI-RECIPES-0235] |
| 4 | **Mô tả kiểm thử** | Kiểm chứng bảo mật URL và xử lý media tại 'RecipeVideoField validation trong Modal Tạo/Sửa (MyRecipes & Admin)': YouTube Embed URL sẵn có. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Mở bề mặt kiểm thử: Người dùng nhập giá trị vào ô Video URL / Thumbnail rồi bấm Save.<br>2. Truyền giá trị media/URL='https://www.youtube.com/embed/dQw4w9WgXcQ'.<br>3. Kiểm tra kết quả hàm helper và phần tử DOM/validation sinh ra. |
| 7 | **Dữ liệu để kiểm thử** | surface='RecipeVideoField validation trong Modal Tạo/Sửa (MyRecipes & Admin)'; inputUrl='https://www.youtube.com/embed/dQw4w9WgXcQ' |
| 8 | **Kết quả mong đợi** | Giữ nguyên embed URL HTTPS hợp lệ. Tại RecipeVideoField validation trong Modal Tạo/Sửa (MyRecipes & Admin): isSupportedRecipeVideoUrl kiểm tra trước khi gọi API: hợp lệ cho phép submit, không hợp lệ chặn submit ngay tại form kèm thông báo lỗi rõ ràng. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RecipesPage.jsx, RecipeDetailPage.jsx, contentPreview.js, recipeVideo.js, safeUrl.js. |

### 236. UI-RECIPES-0236 — Media & SafeUrl [RecipeVideoPlayer trên RecipeDetailPage]: YouTube ID sai độ dài (10 ký tự) [UI-RECIPES-0236]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 236 |
| 2 | **ID/Mã kiểm thử** | UI-RECIPES-0236 |
| 3 | **Tên kiểm thử** | Media & SafeUrl [RecipeVideoPlayer trên RecipeDetailPage]: YouTube ID sai độ dài (10 ký tự) [UI-RECIPES-0236] |
| 4 | **Mô tả kiểm thử** | Kiểm chứng bảo mật URL và xử lý media tại 'RecipeVideoPlayer trên RecipeDetailPage': YouTube ID sai độ dài (10 ký tự). |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Mở bề mặt kiểm thử: Render component trình phát trên trang chi tiết /recipes/501.<br>2. Truyền giá trị media/URL='https://www.youtube.com/watch?v=shortID123'.<br>3. Kiểm tra kết quả hàm helper và phần tử DOM/validation sinh ra. |
| 7 | **Dữ liệu để kiểm thử** | surface='RecipeVideoPlayer trên RecipeDetailPage'; inputUrl='https://www.youtube.com/watch?v=shortID123' |
| 8 | **Kết quả mong đợi** | Không khớp regex 11 ký tự -> từ chối (trả null / false). Tại RecipeVideoPlayer trên RecipeDetailPage: Nếu hợp lệ video/embed thì tạo đúng <iframe> hoặc <video controls>; nếu bị từ chối thì ẩn player an toàn không sinh thẻ DOM hỏng. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RecipesPage.jsx, RecipeDetailPage.jsx, contentPreview.js, recipeVideo.js, safeUrl.js. |

### 237. UI-RECIPES-0237 — Media & SafeUrl [RecipeCard & PreviewRecipeImage trên danh sách /recipes]: YouTube ID sai độ dài (10 ký tự) [UI-RECIPES-0237]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 237 |
| 2 | **ID/Mã kiểm thử** | UI-RECIPES-0237 |
| 3 | **Tên kiểm thử** | Media & SafeUrl [RecipeCard & PreviewRecipeImage trên danh sách /recipes]: YouTube ID sai độ dài (10 ký tự) [UI-RECIPES-0237] |
| 4 | **Mô tả kiểm thử** | Kiểm chứng bảo mật URL và xử lý media tại 'RecipeCard & PreviewRecipeImage trên danh sách /recipes': YouTube ID sai độ dài (10 ký tự). |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Mở bề mặt kiểm thử: Render thẻ công thức và thumbnail trên lưới danh mục.<br>2. Truyền giá trị media/URL='https://www.youtube.com/watch?v=shortID123'.<br>3. Kiểm tra kết quả hàm helper và phần tử DOM/validation sinh ra. |
| 7 | **Dữ liệu để kiểm thử** | surface='RecipeCard & PreviewRecipeImage trên danh sách /recipes'; inputUrl='https://www.youtube.com/watch?v=shortID123' |
| 8 | **Kết quả mong đợi** | Không khớp regex 11 ký tự -> từ chối (trả null / false). Tại RecipeCard & PreviewRecipeImage trên danh sách /recipes: Ảnh qua getSafeHttpsUrl/getSafeMediaUrl; nếu null hoặc lỗi tải onError thì tự chuyển về FALLBACK_RECIPE_IMAGE không vỡ khung thẻ. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RecipesPage.jsx, RecipeDetailPage.jsx, contentPreview.js, recipeVideo.js, safeUrl.js. |

### 238. UI-RECIPES-0238 — Media & SafeUrl [RecipeVideoField validation trong Modal Tạo/Sửa (MyRecipes & Admin)]: YouTube ID sai độ dài (10 ký tự) [UI-RECIPES-0238]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 238 |
| 2 | **ID/Mã kiểm thử** | UI-RECIPES-0238 |
| 3 | **Tên kiểm thử** | Media & SafeUrl [RecipeVideoField validation trong Modal Tạo/Sửa (MyRecipes & Admin)]: YouTube ID sai độ dài (10 ký tự) [UI-RECIPES-0238] |
| 4 | **Mô tả kiểm thử** | Kiểm chứng bảo mật URL và xử lý media tại 'RecipeVideoField validation trong Modal Tạo/Sửa (MyRecipes & Admin)': YouTube ID sai độ dài (10 ký tự). |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Mở bề mặt kiểm thử: Người dùng nhập giá trị vào ô Video URL / Thumbnail rồi bấm Save.<br>2. Truyền giá trị media/URL='https://www.youtube.com/watch?v=shortID123'.<br>3. Kiểm tra kết quả hàm helper và phần tử DOM/validation sinh ra. |
| 7 | **Dữ liệu để kiểm thử** | surface='RecipeVideoField validation trong Modal Tạo/Sửa (MyRecipes & Admin)'; inputUrl='https://www.youtube.com/watch?v=shortID123' |
| 8 | **Kết quả mong đợi** | Không khớp regex 11 ký tự -> từ chối (trả null / false). Tại RecipeVideoField validation trong Modal Tạo/Sửa (MyRecipes & Admin): isSupportedRecipeVideoUrl kiểm tra trước khi gọi API: hợp lệ cho phép submit, không hợp lệ chặn submit ngay tại form kèm thông báo lỗi rõ ràng. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RecipesPage.jsx, RecipeDetailPage.jsx, contentPreview.js, recipeVideo.js, safeUrl.js. |

### 239. UI-RECIPES-0239 — Media & SafeUrl [RecipeVideoPlayer trên RecipeDetailPage]: Vimeo URL chuẩn [UI-RECIPES-0239]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 239 |
| 2 | **ID/Mã kiểm thử** | UI-RECIPES-0239 |
| 3 | **Tên kiểm thử** | Media & SafeUrl [RecipeVideoPlayer trên RecipeDetailPage]: Vimeo URL chuẩn [UI-RECIPES-0239] |
| 4 | **Mô tả kiểm thử** | Kiểm chứng bảo mật URL và xử lý media tại 'RecipeVideoPlayer trên RecipeDetailPage': Vimeo URL chuẩn. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Mở bề mặt kiểm thử: Render component trình phát trên trang chi tiết /recipes/501.<br>2. Truyền giá trị media/URL='https://vimeo.com/123456789'.<br>3. Kiểm tra kết quả hàm helper và phần tử DOM/validation sinh ra. |
| 7 | **Dữ liệu để kiểm thử** | surface='RecipeVideoPlayer trên RecipeDetailPage'; inputUrl='https://vimeo.com/123456789' |
| 8 | **Kết quả mong đợi** | Hợp lệ Vimeo -> chuyển thành https://player.vimeo.com/video/123456789. Tại RecipeVideoPlayer trên RecipeDetailPage: Nếu hợp lệ video/embed thì tạo đúng <iframe> hoặc <video controls>; nếu bị từ chối thì ẩn player an toàn không sinh thẻ DOM hỏng. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RecipesPage.jsx, RecipeDetailPage.jsx, contentPreview.js, recipeVideo.js, safeUrl.js. |

### 240. UI-RECIPES-0240 — Media & SafeUrl [RecipeCard & PreviewRecipeImage trên danh sách /recipes]: Vimeo URL chuẩn [UI-RECIPES-0240]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 240 |
| 2 | **ID/Mã kiểm thử** | UI-RECIPES-0240 |
| 3 | **Tên kiểm thử** | Media & SafeUrl [RecipeCard & PreviewRecipeImage trên danh sách /recipes]: Vimeo URL chuẩn [UI-RECIPES-0240] |
| 4 | **Mô tả kiểm thử** | Kiểm chứng bảo mật URL và xử lý media tại 'RecipeCard & PreviewRecipeImage trên danh sách /recipes': Vimeo URL chuẩn. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Mở bề mặt kiểm thử: Render thẻ công thức và thumbnail trên lưới danh mục.<br>2. Truyền giá trị media/URL='https://vimeo.com/123456789'.<br>3. Kiểm tra kết quả hàm helper và phần tử DOM/validation sinh ra. |
| 7 | **Dữ liệu để kiểm thử** | surface='RecipeCard & PreviewRecipeImage trên danh sách /recipes'; inputUrl='https://vimeo.com/123456789' |
| 8 | **Kết quả mong đợi** | Hợp lệ Vimeo -> chuyển thành https://player.vimeo.com/video/123456789. Tại RecipeCard & PreviewRecipeImage trên danh sách /recipes: Ảnh qua getSafeHttpsUrl/getSafeMediaUrl; nếu null hoặc lỗi tải onError thì tự chuyển về FALLBACK_RECIPE_IMAGE không vỡ khung thẻ. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RecipesPage.jsx, RecipeDetailPage.jsx, contentPreview.js, recipeVideo.js, safeUrl.js. |

### 241. UI-RECIPES-0241 — Media & SafeUrl [RecipeVideoField validation trong Modal Tạo/Sửa (MyRecipes & Admin)]: Vimeo URL chuẩn [UI-RECIPES-0241]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 241 |
| 2 | **ID/Mã kiểm thử** | UI-RECIPES-0241 |
| 3 | **Tên kiểm thử** | Media & SafeUrl [RecipeVideoField validation trong Modal Tạo/Sửa (MyRecipes & Admin)]: Vimeo URL chuẩn [UI-RECIPES-0241] |
| 4 | **Mô tả kiểm thử** | Kiểm chứng bảo mật URL và xử lý media tại 'RecipeVideoField validation trong Modal Tạo/Sửa (MyRecipes & Admin)': Vimeo URL chuẩn. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Mở bề mặt kiểm thử: Người dùng nhập giá trị vào ô Video URL / Thumbnail rồi bấm Save.<br>2. Truyền giá trị media/URL='https://vimeo.com/123456789'.<br>3. Kiểm tra kết quả hàm helper và phần tử DOM/validation sinh ra. |
| 7 | **Dữ liệu để kiểm thử** | surface='RecipeVideoField validation trong Modal Tạo/Sửa (MyRecipes & Admin)'; inputUrl='https://vimeo.com/123456789' |
| 8 | **Kết quả mong đợi** | Hợp lệ Vimeo -> chuyển thành https://player.vimeo.com/video/123456789. Tại RecipeVideoField validation trong Modal Tạo/Sửa (MyRecipes & Admin): isSupportedRecipeVideoUrl kiểm tra trước khi gọi API: hợp lệ cho phép submit, không hợp lệ chặn submit ngay tại form kèm thông báo lỗi rõ ràng. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RecipesPage.jsx, RecipeDetailPage.jsx, contentPreview.js, recipeVideo.js, safeUrl.js. |

### 242. UI-RECIPES-0242 — Media & SafeUrl [RecipeVideoPlayer trên RecipeDetailPage]: Vimeo player URL [UI-RECIPES-0242]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 242 |
| 2 | **ID/Mã kiểm thử** | UI-RECIPES-0242 |
| 3 | **Tên kiểm thử** | Media & SafeUrl [RecipeVideoPlayer trên RecipeDetailPage]: Vimeo player URL [UI-RECIPES-0242] |
| 4 | **Mô tả kiểm thử** | Kiểm chứng bảo mật URL và xử lý media tại 'RecipeVideoPlayer trên RecipeDetailPage': Vimeo player URL. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Mở bề mặt kiểm thử: Render component trình phát trên trang chi tiết /recipes/501.<br>2. Truyền giá trị media/URL='https://player.vimeo.com/video/987654321'.<br>3. Kiểm tra kết quả hàm helper và phần tử DOM/validation sinh ra. |
| 7 | **Dữ liệu để kiểm thử** | surface='RecipeVideoPlayer trên RecipeDetailPage'; inputUrl='https://player.vimeo.com/video/987654321' |
| 8 | **Kết quả mong đợi** | Hợp lệ player.vimeo.com -> trích đúng ID số. Tại RecipeVideoPlayer trên RecipeDetailPage: Nếu hợp lệ video/embed thì tạo đúng <iframe> hoặc <video controls>; nếu bị từ chối thì ẩn player an toàn không sinh thẻ DOM hỏng. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RecipesPage.jsx, RecipeDetailPage.jsx, contentPreview.js, recipeVideo.js, safeUrl.js. |

### 243. UI-RECIPES-0243 — Media & SafeUrl [RecipeCard & PreviewRecipeImage trên danh sách /recipes]: Vimeo player URL [UI-RECIPES-0243]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 243 |
| 2 | **ID/Mã kiểm thử** | UI-RECIPES-0243 |
| 3 | **Tên kiểm thử** | Media & SafeUrl [RecipeCard & PreviewRecipeImage trên danh sách /recipes]: Vimeo player URL [UI-RECIPES-0243] |
| 4 | **Mô tả kiểm thử** | Kiểm chứng bảo mật URL và xử lý media tại 'RecipeCard & PreviewRecipeImage trên danh sách /recipes': Vimeo player URL. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Mở bề mặt kiểm thử: Render thẻ công thức và thumbnail trên lưới danh mục.<br>2. Truyền giá trị media/URL='https://player.vimeo.com/video/987654321'.<br>3. Kiểm tra kết quả hàm helper và phần tử DOM/validation sinh ra. |
| 7 | **Dữ liệu để kiểm thử** | surface='RecipeCard & PreviewRecipeImage trên danh sách /recipes'; inputUrl='https://player.vimeo.com/video/987654321' |
| 8 | **Kết quả mong đợi** | Hợp lệ player.vimeo.com -> trích đúng ID số. Tại RecipeCard & PreviewRecipeImage trên danh sách /recipes: Ảnh qua getSafeHttpsUrl/getSafeMediaUrl; nếu null hoặc lỗi tải onError thì tự chuyển về FALLBACK_RECIPE_IMAGE không vỡ khung thẻ. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RecipesPage.jsx, RecipeDetailPage.jsx, contentPreview.js, recipeVideo.js, safeUrl.js. |

### 244. UI-RECIPES-0244 — Media & SafeUrl [RecipeVideoField validation trong Modal Tạo/Sửa (MyRecipes & Admin)]: Vimeo player URL [UI-RECIPES-0244]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 244 |
| 2 | **ID/Mã kiểm thử** | UI-RECIPES-0244 |
| 3 | **Tên kiểm thử** | Media & SafeUrl [RecipeVideoField validation trong Modal Tạo/Sửa (MyRecipes & Admin)]: Vimeo player URL [UI-RECIPES-0244] |
| 4 | **Mô tả kiểm thử** | Kiểm chứng bảo mật URL và xử lý media tại 'RecipeVideoField validation trong Modal Tạo/Sửa (MyRecipes & Admin)': Vimeo player URL. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Mở bề mặt kiểm thử: Người dùng nhập giá trị vào ô Video URL / Thumbnail rồi bấm Save.<br>2. Truyền giá trị media/URL='https://player.vimeo.com/video/987654321'.<br>3. Kiểm tra kết quả hàm helper và phần tử DOM/validation sinh ra. |
| 7 | **Dữ liệu để kiểm thử** | surface='RecipeVideoField validation trong Modal Tạo/Sửa (MyRecipes & Admin)'; inputUrl='https://player.vimeo.com/video/987654321' |
| 8 | **Kết quả mong đợi** | Hợp lệ player.vimeo.com -> trích đúng ID số. Tại RecipeVideoField validation trong Modal Tạo/Sửa (MyRecipes & Admin): isSupportedRecipeVideoUrl kiểm tra trước khi gọi API: hợp lệ cho phép submit, không hợp lệ chặn submit ngay tại form kèm thông báo lỗi rõ ràng. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RecipesPage.jsx, RecipeDetailPage.jsx, contentPreview.js, recipeVideo.js, safeUrl.js. |

### 245. UI-RECIPES-0245 — Media & SafeUrl [RecipeVideoPlayer trên RecipeDetailPage]: Video trực tiếp .mp4 HTTPS [UI-RECIPES-0245]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 245 |
| 2 | **ID/Mã kiểm thử** | UI-RECIPES-0245 |
| 3 | **Tên kiểm thử** | Media & SafeUrl [RecipeVideoPlayer trên RecipeDetailPage]: Video trực tiếp .mp4 HTTPS [UI-RECIPES-0245] |
| 4 | **Mô tả kiểm thử** | Kiểm chứng bảo mật URL và xử lý media tại 'RecipeVideoPlayer trên RecipeDetailPage': Video trực tiếp .mp4 HTTPS. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Mở bề mặt kiểm thử: Render component trình phát trên trang chi tiết /recipes/501.<br>2. Truyền giá trị media/URL='https://res.cloudinary.com/demo/video/upload/dish.mp4'.<br>3. Kiểm tra kết quả hàm helper và phần tử DOM/validation sinh ra. |
| 7 | **Dữ liệu để kiểm thử** | surface='RecipeVideoPlayer trên RecipeDetailPage'; inputUrl='https://res.cloudinary.com/demo/video/upload/dish.mp4' |
| 8 | **Kết quả mong đợi** | Hợp lệ file trực tiếp -> type='video', mimeType='video/mp4'. Tại RecipeVideoPlayer trên RecipeDetailPage: Nếu hợp lệ video/embed thì tạo đúng <iframe> hoặc <video controls>; nếu bị từ chối thì ẩn player an toàn không sinh thẻ DOM hỏng. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RecipesPage.jsx, RecipeDetailPage.jsx, contentPreview.js, recipeVideo.js, safeUrl.js. |

### 246. UI-RECIPES-0246 — Media & SafeUrl [RecipeCard & PreviewRecipeImage trên danh sách /recipes]: Video trực tiếp .mp4 HTTPS [UI-RECIPES-0246]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 246 |
| 2 | **ID/Mã kiểm thử** | UI-RECIPES-0246 |
| 3 | **Tên kiểm thử** | Media & SafeUrl [RecipeCard & PreviewRecipeImage trên danh sách /recipes]: Video trực tiếp .mp4 HTTPS [UI-RECIPES-0246] |
| 4 | **Mô tả kiểm thử** | Kiểm chứng bảo mật URL và xử lý media tại 'RecipeCard & PreviewRecipeImage trên danh sách /recipes': Video trực tiếp .mp4 HTTPS. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Mở bề mặt kiểm thử: Render thẻ công thức và thumbnail trên lưới danh mục.<br>2. Truyền giá trị media/URL='https://res.cloudinary.com/demo/video/upload/dish.mp4'.<br>3. Kiểm tra kết quả hàm helper và phần tử DOM/validation sinh ra. |
| 7 | **Dữ liệu để kiểm thử** | surface='RecipeCard & PreviewRecipeImage trên danh sách /recipes'; inputUrl='https://res.cloudinary.com/demo/video/upload/dish.mp4' |
| 8 | **Kết quả mong đợi** | Hợp lệ file trực tiếp -> type='video', mimeType='video/mp4'. Tại RecipeCard & PreviewRecipeImage trên danh sách /recipes: Ảnh qua getSafeHttpsUrl/getSafeMediaUrl; nếu null hoặc lỗi tải onError thì tự chuyển về FALLBACK_RECIPE_IMAGE không vỡ khung thẻ. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RecipesPage.jsx, RecipeDetailPage.jsx, contentPreview.js, recipeVideo.js, safeUrl.js. |

### 247. UI-RECIPES-0247 — Media & SafeUrl [RecipeVideoField validation trong Modal Tạo/Sửa (MyRecipes & Admin)]: Video trực tiếp .mp4 HTTPS [UI-RECIPES-0247]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 247 |
| 2 | **ID/Mã kiểm thử** | UI-RECIPES-0247 |
| 3 | **Tên kiểm thử** | Media & SafeUrl [RecipeVideoField validation trong Modal Tạo/Sửa (MyRecipes & Admin)]: Video trực tiếp .mp4 HTTPS [UI-RECIPES-0247] |
| 4 | **Mô tả kiểm thử** | Kiểm chứng bảo mật URL và xử lý media tại 'RecipeVideoField validation trong Modal Tạo/Sửa (MyRecipes & Admin)': Video trực tiếp .mp4 HTTPS. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Mở bề mặt kiểm thử: Người dùng nhập giá trị vào ô Video URL / Thumbnail rồi bấm Save.<br>2. Truyền giá trị media/URL='https://res.cloudinary.com/demo/video/upload/dish.mp4'.<br>3. Kiểm tra kết quả hàm helper và phần tử DOM/validation sinh ra. |
| 7 | **Dữ liệu để kiểm thử** | surface='RecipeVideoField validation trong Modal Tạo/Sửa (MyRecipes & Admin)'; inputUrl='https://res.cloudinary.com/demo/video/upload/dish.mp4' |
| 8 | **Kết quả mong đợi** | Hợp lệ file trực tiếp -> type='video', mimeType='video/mp4'. Tại RecipeVideoField validation trong Modal Tạo/Sửa (MyRecipes & Admin): isSupportedRecipeVideoUrl kiểm tra trước khi gọi API: hợp lệ cho phép submit, không hợp lệ chặn submit ngay tại form kèm thông báo lỗi rõ ràng. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RecipesPage.jsx, RecipeDetailPage.jsx, contentPreview.js, recipeVideo.js, safeUrl.js. |

### 248. UI-RECIPES-0248 — Media & SafeUrl [RecipeVideoPlayer trên RecipeDetailPage]: Video trực tiếp .webm HTTPS [UI-RECIPES-0248]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 248 |
| 2 | **ID/Mã kiểm thử** | UI-RECIPES-0248 |
| 3 | **Tên kiểm thử** | Media & SafeUrl [RecipeVideoPlayer trên RecipeDetailPage]: Video trực tiếp .webm HTTPS [UI-RECIPES-0248] |
| 4 | **Mô tả kiểm thử** | Kiểm chứng bảo mật URL và xử lý media tại 'RecipeVideoPlayer trên RecipeDetailPage': Video trực tiếp .webm HTTPS. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Mở bề mặt kiểm thử: Render component trình phát trên trang chi tiết /recipes/501.<br>2. Truyền giá trị media/URL='https://cdn.example.com/clips/sauce.webm'.<br>3. Kiểm tra kết quả hàm helper và phần tử DOM/validation sinh ra. |
| 7 | **Dữ liệu để kiểm thử** | surface='RecipeVideoPlayer trên RecipeDetailPage'; inputUrl='https://cdn.example.com/clips/sauce.webm' |
| 8 | **Kết quả mong đợi** | Hợp lệ file trực tiếp -> type='video', mimeType='video/webm'. Tại RecipeVideoPlayer trên RecipeDetailPage: Nếu hợp lệ video/embed thì tạo đúng <iframe> hoặc <video controls>; nếu bị từ chối thì ẩn player an toàn không sinh thẻ DOM hỏng. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RecipesPage.jsx, RecipeDetailPage.jsx, contentPreview.js, recipeVideo.js, safeUrl.js. |

### 249. UI-RECIPES-0249 — Media & SafeUrl [RecipeCard & PreviewRecipeImage trên danh sách /recipes]: Video trực tiếp .webm HTTPS [UI-RECIPES-0249]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 249 |
| 2 | **ID/Mã kiểm thử** | UI-RECIPES-0249 |
| 3 | **Tên kiểm thử** | Media & SafeUrl [RecipeCard & PreviewRecipeImage trên danh sách /recipes]: Video trực tiếp .webm HTTPS [UI-RECIPES-0249] |
| 4 | **Mô tả kiểm thử** | Kiểm chứng bảo mật URL và xử lý media tại 'RecipeCard & PreviewRecipeImage trên danh sách /recipes': Video trực tiếp .webm HTTPS. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Mở bề mặt kiểm thử: Render thẻ công thức và thumbnail trên lưới danh mục.<br>2. Truyền giá trị media/URL='https://cdn.example.com/clips/sauce.webm'.<br>3. Kiểm tra kết quả hàm helper và phần tử DOM/validation sinh ra. |
| 7 | **Dữ liệu để kiểm thử** | surface='RecipeCard & PreviewRecipeImage trên danh sách /recipes'; inputUrl='https://cdn.example.com/clips/sauce.webm' |
| 8 | **Kết quả mong đợi** | Hợp lệ file trực tiếp -> type='video', mimeType='video/webm'. Tại RecipeCard & PreviewRecipeImage trên danh sách /recipes: Ảnh qua getSafeHttpsUrl/getSafeMediaUrl; nếu null hoặc lỗi tải onError thì tự chuyển về FALLBACK_RECIPE_IMAGE không vỡ khung thẻ. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RecipesPage.jsx, RecipeDetailPage.jsx, contentPreview.js, recipeVideo.js, safeUrl.js. |

### 250. UI-RECIPES-0250 — Media & SafeUrl [RecipeVideoField validation trong Modal Tạo/Sửa (MyRecipes & Admin)]: Video trực tiếp .webm HTTPS [UI-RECIPES-0250]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 250 |
| 2 | **ID/Mã kiểm thử** | UI-RECIPES-0250 |
| 3 | **Tên kiểm thử** | Media & SafeUrl [RecipeVideoField validation trong Modal Tạo/Sửa (MyRecipes & Admin)]: Video trực tiếp .webm HTTPS [UI-RECIPES-0250] |
| 4 | **Mô tả kiểm thử** | Kiểm chứng bảo mật URL và xử lý media tại 'RecipeVideoField validation trong Modal Tạo/Sửa (MyRecipes & Admin)': Video trực tiếp .webm HTTPS. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Mở bề mặt kiểm thử: Người dùng nhập giá trị vào ô Video URL / Thumbnail rồi bấm Save.<br>2. Truyền giá trị media/URL='https://cdn.example.com/clips/sauce.webm'.<br>3. Kiểm tra kết quả hàm helper và phần tử DOM/validation sinh ra. |
| 7 | **Dữ liệu để kiểm thử** | surface='RecipeVideoField validation trong Modal Tạo/Sửa (MyRecipes & Admin)'; inputUrl='https://cdn.example.com/clips/sauce.webm' |
| 8 | **Kết quả mong đợi** | Hợp lệ file trực tiếp -> type='video', mimeType='video/webm'. Tại RecipeVideoField validation trong Modal Tạo/Sửa (MyRecipes & Admin): isSupportedRecipeVideoUrl kiểm tra trước khi gọi API: hợp lệ cho phép submit, không hợp lệ chặn submit ngay tại form kèm thông báo lỗi rõ ràng. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RecipesPage.jsx, RecipeDetailPage.jsx, contentPreview.js, recipeVideo.js, safeUrl.js. |

### 251. UI-RECIPES-0251 — Media & SafeUrl [RecipeVideoPlayer trên RecipeDetailPage]: Video trực tiếp .ogg HTTPS [UI-RECIPES-0251]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 251 |
| 2 | **ID/Mã kiểm thử** | UI-RECIPES-0251 |
| 3 | **Tên kiểm thử** | Media & SafeUrl [RecipeVideoPlayer trên RecipeDetailPage]: Video trực tiếp .ogg HTTPS [UI-RECIPES-0251] |
| 4 | **Mô tả kiểm thử** | Kiểm chứng bảo mật URL và xử lý media tại 'RecipeVideoPlayer trên RecipeDetailPage': Video trực tiếp .ogg HTTPS. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Mở bề mặt kiểm thử: Render component trình phát trên trang chi tiết /recipes/501.<br>2. Truyền giá trị media/URL='https://cdn.example.com/clips/sauce.ogg'.<br>3. Kiểm tra kết quả hàm helper và phần tử DOM/validation sinh ra. |
| 7 | **Dữ liệu để kiểm thử** | surface='RecipeVideoPlayer trên RecipeDetailPage'; inputUrl='https://cdn.example.com/clips/sauce.ogg' |
| 8 | **Kết quả mong đợi** | Hợp lệ file trực tiếp -> type='video', mimeType='video/ogg'. Tại RecipeVideoPlayer trên RecipeDetailPage: Nếu hợp lệ video/embed thì tạo đúng <iframe> hoặc <video controls>; nếu bị từ chối thì ẩn player an toàn không sinh thẻ DOM hỏng. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RecipesPage.jsx, RecipeDetailPage.jsx, contentPreview.js, recipeVideo.js, safeUrl.js. |

### 252. UI-RECIPES-0252 — Media & SafeUrl [RecipeCard & PreviewRecipeImage trên danh sách /recipes]: Video trực tiếp .ogg HTTPS [UI-RECIPES-0252]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 252 |
| 2 | **ID/Mã kiểm thử** | UI-RECIPES-0252 |
| 3 | **Tên kiểm thử** | Media & SafeUrl [RecipeCard & PreviewRecipeImage trên danh sách /recipes]: Video trực tiếp .ogg HTTPS [UI-RECIPES-0252] |
| 4 | **Mô tả kiểm thử** | Kiểm chứng bảo mật URL và xử lý media tại 'RecipeCard & PreviewRecipeImage trên danh sách /recipes': Video trực tiếp .ogg HTTPS. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Mở bề mặt kiểm thử: Render thẻ công thức và thumbnail trên lưới danh mục.<br>2. Truyền giá trị media/URL='https://cdn.example.com/clips/sauce.ogg'.<br>3. Kiểm tra kết quả hàm helper và phần tử DOM/validation sinh ra. |
| 7 | **Dữ liệu để kiểm thử** | surface='RecipeCard & PreviewRecipeImage trên danh sách /recipes'; inputUrl='https://cdn.example.com/clips/sauce.ogg' |
| 8 | **Kết quả mong đợi** | Hợp lệ file trực tiếp -> type='video', mimeType='video/ogg'. Tại RecipeCard & PreviewRecipeImage trên danh sách /recipes: Ảnh qua getSafeHttpsUrl/getSafeMediaUrl; nếu null hoặc lỗi tải onError thì tự chuyển về FALLBACK_RECIPE_IMAGE không vỡ khung thẻ. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RecipesPage.jsx, RecipeDetailPage.jsx, contentPreview.js, recipeVideo.js, safeUrl.js. |

### 253. UI-RECIPES-0253 — Media & SafeUrl [RecipeVideoField validation trong Modal Tạo/Sửa (MyRecipes & Admin)]: Video trực tiếp .ogg HTTPS [UI-RECIPES-0253]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 253 |
| 2 | **ID/Mã kiểm thử** | UI-RECIPES-0253 |
| 3 | **Tên kiểm thử** | Media & SafeUrl [RecipeVideoField validation trong Modal Tạo/Sửa (MyRecipes & Admin)]: Video trực tiếp .ogg HTTPS [UI-RECIPES-0253] |
| 4 | **Mô tả kiểm thử** | Kiểm chứng bảo mật URL và xử lý media tại 'RecipeVideoField validation trong Modal Tạo/Sửa (MyRecipes & Admin)': Video trực tiếp .ogg HTTPS. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Mở bề mặt kiểm thử: Người dùng nhập giá trị vào ô Video URL / Thumbnail rồi bấm Save.<br>2. Truyền giá trị media/URL='https://cdn.example.com/clips/sauce.ogg'.<br>3. Kiểm tra kết quả hàm helper và phần tử DOM/validation sinh ra. |
| 7 | **Dữ liệu để kiểm thử** | surface='RecipeVideoField validation trong Modal Tạo/Sửa (MyRecipes & Admin)'; inputUrl='https://cdn.example.com/clips/sauce.ogg' |
| 8 | **Kết quả mong đợi** | Hợp lệ file trực tiếp -> type='video', mimeType='video/ogg'. Tại RecipeVideoField validation trong Modal Tạo/Sửa (MyRecipes & Admin): isSupportedRecipeVideoUrl kiểm tra trước khi gọi API: hợp lệ cho phép submit, không hợp lệ chặn submit ngay tại form kèm thông báo lỗi rõ ràng. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RecipesPage.jsx, RecipeDetailPage.jsx, contentPreview.js, recipeVideo.js, safeUrl.js. |

### 254. UI-RECIPES-0254 — Media & SafeUrl [RecipeVideoPlayer trên RecipeDetailPage]: Video trực tiếp .mov HTTPS [UI-RECIPES-0254]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 254 |
| 2 | **ID/Mã kiểm thử** | UI-RECIPES-0254 |
| 3 | **Tên kiểm thử** | Media & SafeUrl [RecipeVideoPlayer trên RecipeDetailPage]: Video trực tiếp .mov HTTPS [UI-RECIPES-0254] |
| 4 | **Mô tả kiểm thử** | Kiểm chứng bảo mật URL và xử lý media tại 'RecipeVideoPlayer trên RecipeDetailPage': Video trực tiếp .mov HTTPS. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Mở bề mặt kiểm thử: Render component trình phát trên trang chi tiết /recipes/501.<br>2. Truyền giá trị media/URL='https://cdn.example.com/clips/sauce.mov'.<br>3. Kiểm tra kết quả hàm helper và phần tử DOM/validation sinh ra. |
| 7 | **Dữ liệu để kiểm thử** | surface='RecipeVideoPlayer trên RecipeDetailPage'; inputUrl='https://cdn.example.com/clips/sauce.mov' |
| 8 | **Kết quả mong đợi** | Hợp lệ file trực tiếp -> type='video', mimeType='video/quicktime'. Tại RecipeVideoPlayer trên RecipeDetailPage: Nếu hợp lệ video/embed thì tạo đúng <iframe> hoặc <video controls>; nếu bị từ chối thì ẩn player an toàn không sinh thẻ DOM hỏng. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RecipesPage.jsx, RecipeDetailPage.jsx, contentPreview.js, recipeVideo.js, safeUrl.js. |

### 255. UI-RECIPES-0255 — Media & SafeUrl [RecipeCard & PreviewRecipeImage trên danh sách /recipes]: Video trực tiếp .mov HTTPS [UI-RECIPES-0255]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 255 |
| 2 | **ID/Mã kiểm thử** | UI-RECIPES-0255 |
| 3 | **Tên kiểm thử** | Media & SafeUrl [RecipeCard & PreviewRecipeImage trên danh sách /recipes]: Video trực tiếp .mov HTTPS [UI-RECIPES-0255] |
| 4 | **Mô tả kiểm thử** | Kiểm chứng bảo mật URL và xử lý media tại 'RecipeCard & PreviewRecipeImage trên danh sách /recipes': Video trực tiếp .mov HTTPS. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Mở bề mặt kiểm thử: Render thẻ công thức và thumbnail trên lưới danh mục.<br>2. Truyền giá trị media/URL='https://cdn.example.com/clips/sauce.mov'.<br>3. Kiểm tra kết quả hàm helper và phần tử DOM/validation sinh ra. |
| 7 | **Dữ liệu để kiểm thử** | surface='RecipeCard & PreviewRecipeImage trên danh sách /recipes'; inputUrl='https://cdn.example.com/clips/sauce.mov' |
| 8 | **Kết quả mong đợi** | Hợp lệ file trực tiếp -> type='video', mimeType='video/quicktime'. Tại RecipeCard & PreviewRecipeImage trên danh sách /recipes: Ảnh qua getSafeHttpsUrl/getSafeMediaUrl; nếu null hoặc lỗi tải onError thì tự chuyển về FALLBACK_RECIPE_IMAGE không vỡ khung thẻ. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RecipesPage.jsx, RecipeDetailPage.jsx, contentPreview.js, recipeVideo.js, safeUrl.js. |

### 256. UI-RECIPES-0256 — Media & SafeUrl [RecipeVideoField validation trong Modal Tạo/Sửa (MyRecipes & Admin)]: Video trực tiếp .mov HTTPS [UI-RECIPES-0256]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 256 |
| 2 | **ID/Mã kiểm thử** | UI-RECIPES-0256 |
| 3 | **Tên kiểm thử** | Media & SafeUrl [RecipeVideoField validation trong Modal Tạo/Sửa (MyRecipes & Admin)]: Video trực tiếp .mov HTTPS [UI-RECIPES-0256] |
| 4 | **Mô tả kiểm thử** | Kiểm chứng bảo mật URL và xử lý media tại 'RecipeVideoField validation trong Modal Tạo/Sửa (MyRecipes & Admin)': Video trực tiếp .mov HTTPS. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Mở bề mặt kiểm thử: Người dùng nhập giá trị vào ô Video URL / Thumbnail rồi bấm Save.<br>2. Truyền giá trị media/URL='https://cdn.example.com/clips/sauce.mov'.<br>3. Kiểm tra kết quả hàm helper và phần tử DOM/validation sinh ra. |
| 7 | **Dữ liệu để kiểm thử** | surface='RecipeVideoField validation trong Modal Tạo/Sửa (MyRecipes & Admin)'; inputUrl='https://cdn.example.com/clips/sauce.mov' |
| 8 | **Kết quả mong đợi** | Hợp lệ file trực tiếp -> type='video', mimeType='video/quicktime'. Tại RecipeVideoField validation trong Modal Tạo/Sửa (MyRecipes & Admin): isSupportedRecipeVideoUrl kiểm tra trước khi gọi API: hợp lệ cho phép submit, không hợp lệ chặn submit ngay tại form kèm thông báo lỗi rõ ràng. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RecipesPage.jsx, RecipeDetailPage.jsx, contentPreview.js, recipeVideo.js, safeUrl.js. |

### 257. UI-RECIPES-0257 — Media & SafeUrl [RecipeVideoPlayer trên RecipeDetailPage]: Chặn giao thức HTTP không mã hóa (http://) [UI-RECIPES-0257]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 257 |
| 2 | **ID/Mã kiểm thử** | UI-RECIPES-0257 |
| 3 | **Tên kiểm thử** | Media & SafeUrl [RecipeVideoPlayer trên RecipeDetailPage]: Chặn giao thức HTTP không mã hóa (http://) [UI-RECIPES-0257] |
| 4 | **Mô tả kiểm thử** | Kiểm chứng bảo mật URL và xử lý media tại 'RecipeVideoPlayer trên RecipeDetailPage': Chặn giao thức HTTP không mã hóa (http://). |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Mở bề mặt kiểm thử: Render component trình phát trên trang chi tiết /recipes/501.<br>2. Truyền giá trị media/URL='http://www.youtube.com/watch?v=dQw4w9WgXcQ'.<br>3. Kiểm tra kết quả hàm helper và phần tử DOM/validation sinh ra. |
| 7 | **Dữ liệu để kiểm thử** | surface='RecipeVideoPlayer trên RecipeDetailPage'; inputUrl='http://www.youtube.com/watch?v=dQw4w9WgXcQ' |
| 8 | **Kết quả mong đợi** | Từ chối hoàn toàn giao thức không mã hóa http:// chống Mixed Content. Tại RecipeVideoPlayer trên RecipeDetailPage: Nếu hợp lệ video/embed thì tạo đúng <iframe> hoặc <video controls>; nếu bị từ chối thì ẩn player an toàn không sinh thẻ DOM hỏng. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RecipesPage.jsx, RecipeDetailPage.jsx, contentPreview.js, recipeVideo.js, safeUrl.js. |

### 258. UI-RECIPES-0258 — Media & SafeUrl [RecipeCard & PreviewRecipeImage trên danh sách /recipes]: Chặn giao thức HTTP không mã hóa (http://) [UI-RECIPES-0258]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 258 |
| 2 | **ID/Mã kiểm thử** | UI-RECIPES-0258 |
| 3 | **Tên kiểm thử** | Media & SafeUrl [RecipeCard & PreviewRecipeImage trên danh sách /recipes]: Chặn giao thức HTTP không mã hóa (http://) [UI-RECIPES-0258] |
| 4 | **Mô tả kiểm thử** | Kiểm chứng bảo mật URL và xử lý media tại 'RecipeCard & PreviewRecipeImage trên danh sách /recipes': Chặn giao thức HTTP không mã hóa (http://). |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Mở bề mặt kiểm thử: Render thẻ công thức và thumbnail trên lưới danh mục.<br>2. Truyền giá trị media/URL='http://www.youtube.com/watch?v=dQw4w9WgXcQ'.<br>3. Kiểm tra kết quả hàm helper và phần tử DOM/validation sinh ra. |
| 7 | **Dữ liệu để kiểm thử** | surface='RecipeCard & PreviewRecipeImage trên danh sách /recipes'; inputUrl='http://www.youtube.com/watch?v=dQw4w9WgXcQ' |
| 8 | **Kết quả mong đợi** | Từ chối hoàn toàn giao thức không mã hóa http:// chống Mixed Content. Tại RecipeCard & PreviewRecipeImage trên danh sách /recipes: Ảnh qua getSafeHttpsUrl/getSafeMediaUrl; nếu null hoặc lỗi tải onError thì tự chuyển về FALLBACK_RECIPE_IMAGE không vỡ khung thẻ. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RecipesPage.jsx, RecipeDetailPage.jsx, contentPreview.js, recipeVideo.js, safeUrl.js. |

### 259. UI-RECIPES-0259 — Media & SafeUrl [RecipeVideoField validation trong Modal Tạo/Sửa (MyRecipes & Admin)]: Chặn giao thức HTTP không mã hóa (http://) [UI-RECIPES-0259]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 259 |
| 2 | **ID/Mã kiểm thử** | UI-RECIPES-0259 |
| 3 | **Tên kiểm thử** | Media & SafeUrl [RecipeVideoField validation trong Modal Tạo/Sửa (MyRecipes & Admin)]: Chặn giao thức HTTP không mã hóa (http://) [UI-RECIPES-0259] |
| 4 | **Mô tả kiểm thử** | Kiểm chứng bảo mật URL và xử lý media tại 'RecipeVideoField validation trong Modal Tạo/Sửa (MyRecipes & Admin)': Chặn giao thức HTTP không mã hóa (http://). |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Mở bề mặt kiểm thử: Người dùng nhập giá trị vào ô Video URL / Thumbnail rồi bấm Save.<br>2. Truyền giá trị media/URL='http://www.youtube.com/watch?v=dQw4w9WgXcQ'.<br>3. Kiểm tra kết quả hàm helper và phần tử DOM/validation sinh ra. |
| 7 | **Dữ liệu để kiểm thử** | surface='RecipeVideoField validation trong Modal Tạo/Sửa (MyRecipes & Admin)'; inputUrl='http://www.youtube.com/watch?v=dQw4w9WgXcQ' |
| 8 | **Kết quả mong đợi** | Từ chối hoàn toàn giao thức không mã hóa http:// chống Mixed Content. Tại RecipeVideoField validation trong Modal Tạo/Sửa (MyRecipes & Admin): isSupportedRecipeVideoUrl kiểm tra trước khi gọi API: hợp lệ cho phép submit, không hợp lệ chặn submit ngay tại form kèm thông báo lỗi rõ ràng. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RecipesPage.jsx, RecipeDetailPage.jsx, contentPreview.js, recipeVideo.js, safeUrl.js. |

### 260. UI-RECIPES-0260 — Media & SafeUrl [RecipeVideoPlayer trên RecipeDetailPage]: Chặn giao thức javascript: XSS [UI-RECIPES-0260]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 260 |
| 2 | **ID/Mã kiểm thử** | UI-RECIPES-0260 |
| 3 | **Tên kiểm thử** | Media & SafeUrl [RecipeVideoPlayer trên RecipeDetailPage]: Chặn giao thức javascript: XSS [UI-RECIPES-0260] |
| 4 | **Mô tả kiểm thử** | Kiểm chứng bảo mật URL và xử lý media tại 'RecipeVideoPlayer trên RecipeDetailPage': Chặn giao thức javascript: XSS. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Mở bề mặt kiểm thử: Render component trình phát trên trang chi tiết /recipes/501.<br>2. Truyền giá trị media/URL='javascript:alert(document.cookie)'.<br>3. Kiểm tra kết quả hàm helper và phần tử DOM/validation sinh ra. |
| 7 | **Dữ liệu để kiểm thử** | surface='RecipeVideoPlayer trên RecipeDetailPage'; inputUrl='javascript:alert(document.cookie)' |
| 8 | **Kết quả mong đợi** | Từ chối tuyệt đối giao thức javascript: chống DOM XSS. Tại RecipeVideoPlayer trên RecipeDetailPage: Nếu hợp lệ video/embed thì tạo đúng <iframe> hoặc <video controls>; nếu bị từ chối thì ẩn player an toàn không sinh thẻ DOM hỏng. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RecipesPage.jsx, RecipeDetailPage.jsx, contentPreview.js, recipeVideo.js, safeUrl.js. |

### 261. UI-RECIPES-0261 — Media & SafeUrl [RecipeCard & PreviewRecipeImage trên danh sách /recipes]: Chặn giao thức javascript: XSS [UI-RECIPES-0261]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 261 |
| 2 | **ID/Mã kiểm thử** | UI-RECIPES-0261 |
| 3 | **Tên kiểm thử** | Media & SafeUrl [RecipeCard & PreviewRecipeImage trên danh sách /recipes]: Chặn giao thức javascript: XSS [UI-RECIPES-0261] |
| 4 | **Mô tả kiểm thử** | Kiểm chứng bảo mật URL và xử lý media tại 'RecipeCard & PreviewRecipeImage trên danh sách /recipes': Chặn giao thức javascript: XSS. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Mở bề mặt kiểm thử: Render thẻ công thức và thumbnail trên lưới danh mục.<br>2. Truyền giá trị media/URL='javascript:alert(document.cookie)'.<br>3. Kiểm tra kết quả hàm helper và phần tử DOM/validation sinh ra. |
| 7 | **Dữ liệu để kiểm thử** | surface='RecipeCard & PreviewRecipeImage trên danh sách /recipes'; inputUrl='javascript:alert(document.cookie)' |
| 8 | **Kết quả mong đợi** | Từ chối tuyệt đối giao thức javascript: chống DOM XSS. Tại RecipeCard & PreviewRecipeImage trên danh sách /recipes: Ảnh qua getSafeHttpsUrl/getSafeMediaUrl; nếu null hoặc lỗi tải onError thì tự chuyển về FALLBACK_RECIPE_IMAGE không vỡ khung thẻ. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RecipesPage.jsx, RecipeDetailPage.jsx, contentPreview.js, recipeVideo.js, safeUrl.js. |

### 262. UI-RECIPES-0262 — Media & SafeUrl [RecipeVideoField validation trong Modal Tạo/Sửa (MyRecipes & Admin)]: Chặn giao thức javascript: XSS [UI-RECIPES-0262]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 262 |
| 2 | **ID/Mã kiểm thử** | UI-RECIPES-0262 |
| 3 | **Tên kiểm thử** | Media & SafeUrl [RecipeVideoField validation trong Modal Tạo/Sửa (MyRecipes & Admin)]: Chặn giao thức javascript: XSS [UI-RECIPES-0262] |
| 4 | **Mô tả kiểm thử** | Kiểm chứng bảo mật URL và xử lý media tại 'RecipeVideoField validation trong Modal Tạo/Sửa (MyRecipes & Admin)': Chặn giao thức javascript: XSS. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Mở bề mặt kiểm thử: Người dùng nhập giá trị vào ô Video URL / Thumbnail rồi bấm Save.<br>2. Truyền giá trị media/URL='javascript:alert(document.cookie)'.<br>3. Kiểm tra kết quả hàm helper và phần tử DOM/validation sinh ra. |
| 7 | **Dữ liệu để kiểm thử** | surface='RecipeVideoField validation trong Modal Tạo/Sửa (MyRecipes & Admin)'; inputUrl='javascript:alert(document.cookie)' |
| 8 | **Kết quả mong đợi** | Từ chối tuyệt đối giao thức javascript: chống DOM XSS. Tại RecipeVideoField validation trong Modal Tạo/Sửa (MyRecipes & Admin): isSupportedRecipeVideoUrl kiểm tra trước khi gọi API: hợp lệ cho phép submit, không hợp lệ chặn submit ngay tại form kèm thông báo lỗi rõ ràng. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RecipesPage.jsx, RecipeDetailPage.jsx, contentPreview.js, recipeVideo.js, safeUrl.js. |

### 263. UI-RECIPES-0263 — Media & SafeUrl [RecipeVideoPlayer trên RecipeDetailPage]: Chặn giao thức data:text/html [UI-RECIPES-0263]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 263 |
| 2 | **ID/Mã kiểm thử** | UI-RECIPES-0263 |
| 3 | **Tên kiểm thử** | Media & SafeUrl [RecipeVideoPlayer trên RecipeDetailPage]: Chặn giao thức data:text/html [UI-RECIPES-0263] |
| 4 | **Mô tả kiểm thử** | Kiểm chứng bảo mật URL và xử lý media tại 'RecipeVideoPlayer trên RecipeDetailPage': Chặn giao thức data:text/html. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Mở bề mặt kiểm thử: Render component trình phát trên trang chi tiết /recipes/501.<br>2. Truyền giá trị media/URL='data:text/html,<script>alert(1)</script>'.<br>3. Kiểm tra kết quả hàm helper và phần tử DOM/validation sinh ra. |
| 7 | **Dữ liệu để kiểm thử** | surface='RecipeVideoPlayer trên RecipeDetailPage'; inputUrl='data:text/html,<script>alert(1)</script>' |
| 8 | **Kết quả mong đợi** | Từ chối giao thức data: chống chèn mã độc. Tại RecipeVideoPlayer trên RecipeDetailPage: Nếu hợp lệ video/embed thì tạo đúng <iframe> hoặc <video controls>; nếu bị từ chối thì ẩn player an toàn không sinh thẻ DOM hỏng. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RecipesPage.jsx, RecipeDetailPage.jsx, contentPreview.js, recipeVideo.js, safeUrl.js. |

### 264. UI-RECIPES-0264 — Media & SafeUrl [RecipeCard & PreviewRecipeImage trên danh sách /recipes]: Chặn giao thức data:text/html [UI-RECIPES-0264]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 264 |
| 2 | **ID/Mã kiểm thử** | UI-RECIPES-0264 |
| 3 | **Tên kiểm thử** | Media & SafeUrl [RecipeCard & PreviewRecipeImage trên danh sách /recipes]: Chặn giao thức data:text/html [UI-RECIPES-0264] |
| 4 | **Mô tả kiểm thử** | Kiểm chứng bảo mật URL và xử lý media tại 'RecipeCard & PreviewRecipeImage trên danh sách /recipes': Chặn giao thức data:text/html. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Mở bề mặt kiểm thử: Render thẻ công thức và thumbnail trên lưới danh mục.<br>2. Truyền giá trị media/URL='data:text/html,<script>alert(1)</script>'.<br>3. Kiểm tra kết quả hàm helper và phần tử DOM/validation sinh ra. |
| 7 | **Dữ liệu để kiểm thử** | surface='RecipeCard & PreviewRecipeImage trên danh sách /recipes'; inputUrl='data:text/html,<script>alert(1)</script>' |
| 8 | **Kết quả mong đợi** | Từ chối giao thức data: chống chèn mã độc. Tại RecipeCard & PreviewRecipeImage trên danh sách /recipes: Ảnh qua getSafeHttpsUrl/getSafeMediaUrl; nếu null hoặc lỗi tải onError thì tự chuyển về FALLBACK_RECIPE_IMAGE không vỡ khung thẻ. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RecipesPage.jsx, RecipeDetailPage.jsx, contentPreview.js, recipeVideo.js, safeUrl.js. |

### 265. UI-RECIPES-0265 — Media & SafeUrl [RecipeVideoField validation trong Modal Tạo/Sửa (MyRecipes & Admin)]: Chặn giao thức data:text/html [UI-RECIPES-0265]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 265 |
| 2 | **ID/Mã kiểm thử** | UI-RECIPES-0265 |
| 3 | **Tên kiểm thử** | Media & SafeUrl [RecipeVideoField validation trong Modal Tạo/Sửa (MyRecipes & Admin)]: Chặn giao thức data:text/html [UI-RECIPES-0265] |
| 4 | **Mô tả kiểm thử** | Kiểm chứng bảo mật URL và xử lý media tại 'RecipeVideoField validation trong Modal Tạo/Sửa (MyRecipes & Admin)': Chặn giao thức data:text/html. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Mở bề mặt kiểm thử: Người dùng nhập giá trị vào ô Video URL / Thumbnail rồi bấm Save.<br>2. Truyền giá trị media/URL='data:text/html,<script>alert(1)</script>'.<br>3. Kiểm tra kết quả hàm helper và phần tử DOM/validation sinh ra. |
| 7 | **Dữ liệu để kiểm thử** | surface='RecipeVideoField validation trong Modal Tạo/Sửa (MyRecipes & Admin)'; inputUrl='data:text/html,<script>alert(1)</script>' |
| 8 | **Kết quả mong đợi** | Từ chối giao thức data: chống chèn mã độc. Tại RecipeVideoField validation trong Modal Tạo/Sửa (MyRecipes & Admin): isSupportedRecipeVideoUrl kiểm tra trước khi gọi API: hợp lệ cho phép submit, không hợp lệ chặn submit ngay tại form kèm thông báo lỗi rõ ràng. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RecipesPage.jsx, RecipeDetailPage.jsx, contentPreview.js, recipeVideo.js, safeUrl.js. |

### 266. UI-RECIPES-0266 — Media & SafeUrl [RecipeVideoPlayer trên RecipeDetailPage]: Chặn URL có thông tin đăng nhập user:pass@host [UI-RECIPES-0266]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 266 |
| 2 | **ID/Mã kiểm thử** | UI-RECIPES-0266 |
| 3 | **Tên kiểm thử** | Media & SafeUrl [RecipeVideoPlayer trên RecipeDetailPage]: Chặn URL có thông tin đăng nhập user:pass@host [UI-RECIPES-0266] |
| 4 | **Mô tả kiểm thử** | Kiểm chứng bảo mật URL và xử lý media tại 'RecipeVideoPlayer trên RecipeDetailPage': Chặn URL có thông tin đăng nhập user:pass@host. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Mở bề mặt kiểm thử: Render component trình phát trên trang chi tiết /recipes/501.<br>2. Truyền giá trị media/URL='https://user:pass@cdn.example.com/photo.jpg'.<br>3. Kiểm tra kết quả hàm helper và phần tử DOM/validation sinh ra. |
| 7 | **Dữ liệu để kiểm thử** | surface='RecipeVideoPlayer trên RecipeDetailPage'; inputUrl='https://user:pass@cdn.example.com/photo.jpg' |
| 8 | **Kết quả mong đợi** | getSafeHttpsUrl từ chối URL chứa credentials nhúng. Tại RecipeVideoPlayer trên RecipeDetailPage: Nếu hợp lệ video/embed thì tạo đúng <iframe> hoặc <video controls>; nếu bị từ chối thì ẩn player an toàn không sinh thẻ DOM hỏng. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RecipesPage.jsx, RecipeDetailPage.jsx, contentPreview.js, recipeVideo.js, safeUrl.js. |

### 267. UI-RECIPES-0267 — Media & SafeUrl [RecipeCard & PreviewRecipeImage trên danh sách /recipes]: Chặn URL có thông tin đăng nhập user:pass@host [UI-RECIPES-0267]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 267 |
| 2 | **ID/Mã kiểm thử** | UI-RECIPES-0267 |
| 3 | **Tên kiểm thử** | Media & SafeUrl [RecipeCard & PreviewRecipeImage trên danh sách /recipes]: Chặn URL có thông tin đăng nhập user:pass@host [UI-RECIPES-0267] |
| 4 | **Mô tả kiểm thử** | Kiểm chứng bảo mật URL và xử lý media tại 'RecipeCard & PreviewRecipeImage trên danh sách /recipes': Chặn URL có thông tin đăng nhập user:pass@host. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Mở bề mặt kiểm thử: Render thẻ công thức và thumbnail trên lưới danh mục.<br>2. Truyền giá trị media/URL='https://user:pass@cdn.example.com/photo.jpg'.<br>3. Kiểm tra kết quả hàm helper và phần tử DOM/validation sinh ra. |
| 7 | **Dữ liệu để kiểm thử** | surface='RecipeCard & PreviewRecipeImage trên danh sách /recipes'; inputUrl='https://user:pass@cdn.example.com/photo.jpg' |
| 8 | **Kết quả mong đợi** | getSafeHttpsUrl từ chối URL chứa credentials nhúng. Tại RecipeCard & PreviewRecipeImage trên danh sách /recipes: Ảnh qua getSafeHttpsUrl/getSafeMediaUrl; nếu null hoặc lỗi tải onError thì tự chuyển về FALLBACK_RECIPE_IMAGE không vỡ khung thẻ. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RecipesPage.jsx, RecipeDetailPage.jsx, contentPreview.js, recipeVideo.js, safeUrl.js. |

### 268. UI-RECIPES-0268 — Media & SafeUrl [RecipeVideoField validation trong Modal Tạo/Sửa (MyRecipes & Admin)]: Chặn URL có thông tin đăng nhập user:pass@host [UI-RECIPES-0268]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 268 |
| 2 | **ID/Mã kiểm thử** | UI-RECIPES-0268 |
| 3 | **Tên kiểm thử** | Media & SafeUrl [RecipeVideoField validation trong Modal Tạo/Sửa (MyRecipes & Admin)]: Chặn URL có thông tin đăng nhập user:pass@host [UI-RECIPES-0268] |
| 4 | **Mô tả kiểm thử** | Kiểm chứng bảo mật URL và xử lý media tại 'RecipeVideoField validation trong Modal Tạo/Sửa (MyRecipes & Admin)': Chặn URL có thông tin đăng nhập user:pass@host. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Mở bề mặt kiểm thử: Người dùng nhập giá trị vào ô Video URL / Thumbnail rồi bấm Save.<br>2. Truyền giá trị media/URL='https://user:pass@cdn.example.com/photo.jpg'.<br>3. Kiểm tra kết quả hàm helper và phần tử DOM/validation sinh ra. |
| 7 | **Dữ liệu để kiểm thử** | surface='RecipeVideoField validation trong Modal Tạo/Sửa (MyRecipes & Admin)'; inputUrl='https://user:pass@cdn.example.com/photo.jpg' |
| 8 | **Kết quả mong đợi** | getSafeHttpsUrl từ chối URL chứa credentials nhúng. Tại RecipeVideoField validation trong Modal Tạo/Sửa (MyRecipes & Admin): isSupportedRecipeVideoUrl kiểm tra trước khi gọi API: hợp lệ cho phép submit, không hợp lệ chặn submit ngay tại form kèm thông báo lỗi rõ ràng. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RecipesPage.jsx, RecipeDetailPage.jsx, contentPreview.js, recipeVideo.js, safeUrl.js. |

### 269. UI-RECIPES-0269 — Media & SafeUrl [RecipeVideoPlayer trên RecipeDetailPage]: Chặn path traversal '/uploads/../secrets/key.txt' [UI-RECIPES-0269]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 269 |
| 2 | **ID/Mã kiểm thử** | UI-RECIPES-0269 |
| 3 | **Tên kiểm thử** | Media & SafeUrl [RecipeVideoPlayer trên RecipeDetailPage]: Chặn path traversal '/uploads/../secrets/key.txt' [UI-RECIPES-0269] |
| 4 | **Mô tả kiểm thử** | Kiểm chứng bảo mật URL và xử lý media tại 'RecipeVideoPlayer trên RecipeDetailPage': Chặn path traversal '/uploads/../secrets/key.txt'. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Mở bề mặt kiểm thử: Render component trình phát trên trang chi tiết /recipes/501.<br>2. Truyền giá trị media/URL='/uploads/../secrets/key.txt'.<br>3. Kiểm tra kết quả hàm helper và phần tử DOM/validation sinh ra. |
| 7 | **Dữ liệu để kiểm thử** | surface='RecipeVideoPlayer trên RecipeDetailPage'; inputUrl='/uploads/../secrets/key.txt' |
| 8 | **Kết quả mong đợi** | getSafeMediaUrl chặn đứng dấu '..' vượt thư mục. Tại RecipeVideoPlayer trên RecipeDetailPage: Nếu hợp lệ video/embed thì tạo đúng <iframe> hoặc <video controls>; nếu bị từ chối thì ẩn player an toàn không sinh thẻ DOM hỏng. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RecipesPage.jsx, RecipeDetailPage.jsx, contentPreview.js, recipeVideo.js, safeUrl.js. |

### 270. UI-RECIPES-0270 — Media & SafeUrl [RecipeCard & PreviewRecipeImage trên danh sách /recipes]: Chặn path traversal '/uploads/../secrets/key.txt' [UI-RECIPES-0270]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 270 |
| 2 | **ID/Mã kiểm thử** | UI-RECIPES-0270 |
| 3 | **Tên kiểm thử** | Media & SafeUrl [RecipeCard & PreviewRecipeImage trên danh sách /recipes]: Chặn path traversal '/uploads/../secrets/key.txt' [UI-RECIPES-0270] |
| 4 | **Mô tả kiểm thử** | Kiểm chứng bảo mật URL và xử lý media tại 'RecipeCard & PreviewRecipeImage trên danh sách /recipes': Chặn path traversal '/uploads/../secrets/key.txt'. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Mở bề mặt kiểm thử: Render thẻ công thức và thumbnail trên lưới danh mục.<br>2. Truyền giá trị media/URL='/uploads/../secrets/key.txt'.<br>3. Kiểm tra kết quả hàm helper và phần tử DOM/validation sinh ra. |
| 7 | **Dữ liệu để kiểm thử** | surface='RecipeCard & PreviewRecipeImage trên danh sách /recipes'; inputUrl='/uploads/../secrets/key.txt' |
| 8 | **Kết quả mong đợi** | getSafeMediaUrl chặn đứng dấu '..' vượt thư mục. Tại RecipeCard & PreviewRecipeImage trên danh sách /recipes: Ảnh qua getSafeHttpsUrl/getSafeMediaUrl; nếu null hoặc lỗi tải onError thì tự chuyển về FALLBACK_RECIPE_IMAGE không vỡ khung thẻ. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RecipesPage.jsx, RecipeDetailPage.jsx, contentPreview.js, recipeVideo.js, safeUrl.js. |

### 271. UI-RECIPES-0271 — Media & SafeUrl [RecipeVideoField validation trong Modal Tạo/Sửa (MyRecipes & Admin)]: Chặn path traversal '/uploads/../secrets/key.txt' [UI-RECIPES-0271]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 271 |
| 2 | **ID/Mã kiểm thử** | UI-RECIPES-0271 |
| 3 | **Tên kiểm thử** | Media & SafeUrl [RecipeVideoField validation trong Modal Tạo/Sửa (MyRecipes & Admin)]: Chặn path traversal '/uploads/../secrets/key.txt' [UI-RECIPES-0271] |
| 4 | **Mô tả kiểm thử** | Kiểm chứng bảo mật URL và xử lý media tại 'RecipeVideoField validation trong Modal Tạo/Sửa (MyRecipes & Admin)': Chặn path traversal '/uploads/../secrets/key.txt'. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Mở bề mặt kiểm thử: Người dùng nhập giá trị vào ô Video URL / Thumbnail rồi bấm Save.<br>2. Truyền giá trị media/URL='/uploads/../secrets/key.txt'.<br>3. Kiểm tra kết quả hàm helper và phần tử DOM/validation sinh ra. |
| 7 | **Dữ liệu để kiểm thử** | surface='RecipeVideoField validation trong Modal Tạo/Sửa (MyRecipes & Admin)'; inputUrl='/uploads/../secrets/key.txt' |
| 8 | **Kết quả mong đợi** | getSafeMediaUrl chặn đứng dấu '..' vượt thư mục. Tại RecipeVideoField validation trong Modal Tạo/Sửa (MyRecipes & Admin): isSupportedRecipeVideoUrl kiểm tra trước khi gọi API: hợp lệ cho phép submit, không hợp lệ chặn submit ngay tại form kèm thông báo lỗi rõ ràng. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RecipesPage.jsx, RecipeDetailPage.jsx, contentPreview.js, recipeVideo.js, safeUrl.js. |

### 272. UI-RECIPES-0272 — Media & SafeUrl [RecipeVideoPlayer trên RecipeDetailPage]: Chặn dấu backslash '/api/upload/\evil.jpg' [UI-RECIPES-0272]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 272 |
| 2 | **ID/Mã kiểm thử** | UI-RECIPES-0272 |
| 3 | **Tên kiểm thử** | Media & SafeUrl [RecipeVideoPlayer trên RecipeDetailPage]: Chặn dấu backslash '/api/upload/\evil.jpg' [UI-RECIPES-0272] |
| 4 | **Mô tả kiểm thử** | Kiểm chứng bảo mật URL và xử lý media tại 'RecipeVideoPlayer trên RecipeDetailPage': Chặn dấu backslash '/api/upload/\evil.jpg'. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Mở bề mặt kiểm thử: Render component trình phát trên trang chi tiết /recipes/501.<br>2. Truyền giá trị media/URL='/api/upload/\\evil.jpg'.<br>3. Kiểm tra kết quả hàm helper và phần tử DOM/validation sinh ra. |
| 7 | **Dữ liệu để kiểm thử** | surface='RecipeVideoPlayer trên RecipeDetailPage'; inputUrl='/api/upload/\\evil.jpg' |
| 8 | **Kết quả mong đợi** | getSafeMediaUrl chặn ký tự '\' chống chuẩn hóa lệch đường dẫn. Tại RecipeVideoPlayer trên RecipeDetailPage: Nếu hợp lệ video/embed thì tạo đúng <iframe> hoặc <video controls>; nếu bị từ chối thì ẩn player an toàn không sinh thẻ DOM hỏng. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RecipesPage.jsx, RecipeDetailPage.jsx, contentPreview.js, recipeVideo.js, safeUrl.js. |

### 273. UI-RECIPES-0273 — Media & SafeUrl [RecipeCard & PreviewRecipeImage trên danh sách /recipes]: Chặn dấu backslash '/api/upload/\evil.jpg' [UI-RECIPES-0273]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 273 |
| 2 | **ID/Mã kiểm thử** | UI-RECIPES-0273 |
| 3 | **Tên kiểm thử** | Media & SafeUrl [RecipeCard & PreviewRecipeImage trên danh sách /recipes]: Chặn dấu backslash '/api/upload/\evil.jpg' [UI-RECIPES-0273] |
| 4 | **Mô tả kiểm thử** | Kiểm chứng bảo mật URL và xử lý media tại 'RecipeCard & PreviewRecipeImage trên danh sách /recipes': Chặn dấu backslash '/api/upload/\evil.jpg'. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Mở bề mặt kiểm thử: Render thẻ công thức và thumbnail trên lưới danh mục.<br>2. Truyền giá trị media/URL='/api/upload/\\evil.jpg'.<br>3. Kiểm tra kết quả hàm helper và phần tử DOM/validation sinh ra. |
| 7 | **Dữ liệu để kiểm thử** | surface='RecipeCard & PreviewRecipeImage trên danh sách /recipes'; inputUrl='/api/upload/\\evil.jpg' |
| 8 | **Kết quả mong đợi** | getSafeMediaUrl chặn ký tự '\' chống chuẩn hóa lệch đường dẫn. Tại RecipeCard & PreviewRecipeImage trên danh sách /recipes: Ảnh qua getSafeHttpsUrl/getSafeMediaUrl; nếu null hoặc lỗi tải onError thì tự chuyển về FALLBACK_RECIPE_IMAGE không vỡ khung thẻ. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RecipesPage.jsx, RecipeDetailPage.jsx, contentPreview.js, recipeVideo.js, safeUrl.js. |

### 274. UI-RECIPES-0274 — Media & SafeUrl [RecipeVideoField validation trong Modal Tạo/Sửa (MyRecipes & Admin)]: Chặn dấu backslash '/api/upload/\evil.jpg' [UI-RECIPES-0274]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 274 |
| 2 | **ID/Mã kiểm thử** | UI-RECIPES-0274 |
| 3 | **Tên kiểm thử** | Media & SafeUrl [RecipeVideoField validation trong Modal Tạo/Sửa (MyRecipes & Admin)]: Chặn dấu backslash '/api/upload/\evil.jpg' [UI-RECIPES-0274] |
| 4 | **Mô tả kiểm thử** | Kiểm chứng bảo mật URL và xử lý media tại 'RecipeVideoField validation trong Modal Tạo/Sửa (MyRecipes & Admin)': Chặn dấu backslash '/api/upload/\evil.jpg'. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Mở bề mặt kiểm thử: Người dùng nhập giá trị vào ô Video URL / Thumbnail rồi bấm Save.<br>2. Truyền giá trị media/URL='/api/upload/\\evil.jpg'.<br>3. Kiểm tra kết quả hàm helper và phần tử DOM/validation sinh ra. |
| 7 | **Dữ liệu để kiểm thử** | surface='RecipeVideoField validation trong Modal Tạo/Sửa (MyRecipes & Admin)'; inputUrl='/api/upload/\\evil.jpg' |
| 8 | **Kết quả mong đợi** | getSafeMediaUrl chặn ký tự '\' chống chuẩn hóa lệch đường dẫn. Tại RecipeVideoField validation trong Modal Tạo/Sửa (MyRecipes & Admin): isSupportedRecipeVideoUrl kiểm tra trước khi gọi API: hợp lệ cho phép submit, không hợp lệ chặn submit ngay tại form kèm thông báo lỗi rõ ràng. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RecipesPage.jsx, RecipeDetailPage.jsx, contentPreview.js, recipeVideo.js, safeUrl.js. |

### 275. UI-RECIPES-0275 — Media & SafeUrl [RecipeVideoPlayer trên RecipeDetailPage]: Chấp nhận ảnh nội bộ '/api/upload/recipes/pasta.webp' [UI-RECIPES-0275]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 275 |
| 2 | **ID/Mã kiểm thử** | UI-RECIPES-0275 |
| 3 | **Tên kiểm thử** | Media & SafeUrl [RecipeVideoPlayer trên RecipeDetailPage]: Chấp nhận ảnh nội bộ '/api/upload/recipes/pasta.webp' [UI-RECIPES-0275] |
| 4 | **Mô tả kiểm thử** | Kiểm chứng bảo mật URL và xử lý media tại 'RecipeVideoPlayer trên RecipeDetailPage': Chấp nhận ảnh nội bộ '/api/upload/recipes/pasta.webp'. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Mở bề mặt kiểm thử: Render component trình phát trên trang chi tiết /recipes/501.<br>2. Truyền giá trị media/URL='/api/upload/recipes/pasta.webp'.<br>3. Kiểm tra kết quả hàm helper và phần tử DOM/validation sinh ra. |
| 7 | **Dữ liệu để kiểm thử** | surface='RecipeVideoPlayer trên RecipeDetailPage'; inputUrl='/api/upload/recipes/pasta.webp' |
| 8 | **Kết quả mong đợi** | getSafeMediaUrl chấp nhận đường dẫn nội bộ /api/upload/. Tại RecipeVideoPlayer trên RecipeDetailPage: Nếu hợp lệ video/embed thì tạo đúng <iframe> hoặc <video controls>; nếu bị từ chối thì ẩn player an toàn không sinh thẻ DOM hỏng. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RecipesPage.jsx, RecipeDetailPage.jsx, contentPreview.js, recipeVideo.js, safeUrl.js. |

### 276. UI-RECIPES-0276 — Media & SafeUrl [RecipeCard & PreviewRecipeImage trên danh sách /recipes]: Chấp nhận ảnh nội bộ '/api/upload/recipes/pasta.webp' [UI-RECIPES-0276]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 276 |
| 2 | **ID/Mã kiểm thử** | UI-RECIPES-0276 |
| 3 | **Tên kiểm thử** | Media & SafeUrl [RecipeCard & PreviewRecipeImage trên danh sách /recipes]: Chấp nhận ảnh nội bộ '/api/upload/recipes/pasta.webp' [UI-RECIPES-0276] |
| 4 | **Mô tả kiểm thử** | Kiểm chứng bảo mật URL và xử lý media tại 'RecipeCard & PreviewRecipeImage trên danh sách /recipes': Chấp nhận ảnh nội bộ '/api/upload/recipes/pasta.webp'. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Mở bề mặt kiểm thử: Render thẻ công thức và thumbnail trên lưới danh mục.<br>2. Truyền giá trị media/URL='/api/upload/recipes/pasta.webp'.<br>3. Kiểm tra kết quả hàm helper và phần tử DOM/validation sinh ra. |
| 7 | **Dữ liệu để kiểm thử** | surface='RecipeCard & PreviewRecipeImage trên danh sách /recipes'; inputUrl='/api/upload/recipes/pasta.webp' |
| 8 | **Kết quả mong đợi** | getSafeMediaUrl chấp nhận đường dẫn nội bộ /api/upload/. Tại RecipeCard & PreviewRecipeImage trên danh sách /recipes: Ảnh qua getSafeHttpsUrl/getSafeMediaUrl; nếu null hoặc lỗi tải onError thì tự chuyển về FALLBACK_RECIPE_IMAGE không vỡ khung thẻ. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RecipesPage.jsx, RecipeDetailPage.jsx, contentPreview.js, recipeVideo.js, safeUrl.js. |

### 277. UI-RECIPES-0277 — Media & SafeUrl [RecipeVideoField validation trong Modal Tạo/Sửa (MyRecipes & Admin)]: Chấp nhận ảnh nội bộ '/api/upload/recipes/pasta.webp' [UI-RECIPES-0277]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 277 |
| 2 | **ID/Mã kiểm thử** | UI-RECIPES-0277 |
| 3 | **Tên kiểm thử** | Media & SafeUrl [RecipeVideoField validation trong Modal Tạo/Sửa (MyRecipes & Admin)]: Chấp nhận ảnh nội bộ '/api/upload/recipes/pasta.webp' [UI-RECIPES-0277] |
| 4 | **Mô tả kiểm thử** | Kiểm chứng bảo mật URL và xử lý media tại 'RecipeVideoField validation trong Modal Tạo/Sửa (MyRecipes & Admin)': Chấp nhận ảnh nội bộ '/api/upload/recipes/pasta.webp'. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Mở bề mặt kiểm thử: Người dùng nhập giá trị vào ô Video URL / Thumbnail rồi bấm Save.<br>2. Truyền giá trị media/URL='/api/upload/recipes/pasta.webp'.<br>3. Kiểm tra kết quả hàm helper và phần tử DOM/validation sinh ra. |
| 7 | **Dữ liệu để kiểm thử** | surface='RecipeVideoField validation trong Modal Tạo/Sửa (MyRecipes & Admin)'; inputUrl='/api/upload/recipes/pasta.webp' |
| 8 | **Kết quả mong đợi** | getSafeMediaUrl chấp nhận đường dẫn nội bộ /api/upload/. Tại RecipeVideoField validation trong Modal Tạo/Sửa (MyRecipes & Admin): isSupportedRecipeVideoUrl kiểm tra trước khi gọi API: hợp lệ cho phép submit, không hợp lệ chặn submit ngay tại form kèm thông báo lỗi rõ ràng. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RecipesPage.jsx, RecipeDetailPage.jsx, contentPreview.js, recipeVideo.js, safeUrl.js. |

### 278. UI-RECIPES-0278 — Media & SafeUrl [RecipeVideoPlayer trên RecipeDetailPage]: Chấp nhận ảnh nội bộ '/uploads/recipes/pasta.jpg' [UI-RECIPES-0278]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 278 |
| 2 | **ID/Mã kiểm thử** | UI-RECIPES-0278 |
| 3 | **Tên kiểm thử** | Media & SafeUrl [RecipeVideoPlayer trên RecipeDetailPage]: Chấp nhận ảnh nội bộ '/uploads/recipes/pasta.jpg' [UI-RECIPES-0278] |
| 4 | **Mô tả kiểm thử** | Kiểm chứng bảo mật URL và xử lý media tại 'RecipeVideoPlayer trên RecipeDetailPage': Chấp nhận ảnh nội bộ '/uploads/recipes/pasta.jpg'. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Mở bề mặt kiểm thử: Render component trình phát trên trang chi tiết /recipes/501.<br>2. Truyền giá trị media/URL='/uploads/recipes/pasta.jpg'.<br>3. Kiểm tra kết quả hàm helper và phần tử DOM/validation sinh ra. |
| 7 | **Dữ liệu để kiểm thử** | surface='RecipeVideoPlayer trên RecipeDetailPage'; inputUrl='/uploads/recipes/pasta.jpg' |
| 8 | **Kết quả mong đợi** | getSafeMediaUrl chấp nhận đường dẫn nội bộ /uploads/. Tại RecipeVideoPlayer trên RecipeDetailPage: Nếu hợp lệ video/embed thì tạo đúng <iframe> hoặc <video controls>; nếu bị từ chối thì ẩn player an toàn không sinh thẻ DOM hỏng. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RecipesPage.jsx, RecipeDetailPage.jsx, contentPreview.js, recipeVideo.js, safeUrl.js. |

### 279. UI-RECIPES-0279 — Media & SafeUrl [RecipeCard & PreviewRecipeImage trên danh sách /recipes]: Chấp nhận ảnh nội bộ '/uploads/recipes/pasta.jpg' [UI-RECIPES-0279]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 279 |
| 2 | **ID/Mã kiểm thử** | UI-RECIPES-0279 |
| 3 | **Tên kiểm thử** | Media & SafeUrl [RecipeCard & PreviewRecipeImage trên danh sách /recipes]: Chấp nhận ảnh nội bộ '/uploads/recipes/pasta.jpg' [UI-RECIPES-0279] |
| 4 | **Mô tả kiểm thử** | Kiểm chứng bảo mật URL và xử lý media tại 'RecipeCard & PreviewRecipeImage trên danh sách /recipes': Chấp nhận ảnh nội bộ '/uploads/recipes/pasta.jpg'. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Mở bề mặt kiểm thử: Render thẻ công thức và thumbnail trên lưới danh mục.<br>2. Truyền giá trị media/URL='/uploads/recipes/pasta.jpg'.<br>3. Kiểm tra kết quả hàm helper và phần tử DOM/validation sinh ra. |
| 7 | **Dữ liệu để kiểm thử** | surface='RecipeCard & PreviewRecipeImage trên danh sách /recipes'; inputUrl='/uploads/recipes/pasta.jpg' |
| 8 | **Kết quả mong đợi** | getSafeMediaUrl chấp nhận đường dẫn nội bộ /uploads/. Tại RecipeCard & PreviewRecipeImage trên danh sách /recipes: Ảnh qua getSafeHttpsUrl/getSafeMediaUrl; nếu null hoặc lỗi tải onError thì tự chuyển về FALLBACK_RECIPE_IMAGE không vỡ khung thẻ. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RecipesPage.jsx, RecipeDetailPage.jsx, contentPreview.js, recipeVideo.js, safeUrl.js. |

### 280. UI-RECIPES-0280 — Media & SafeUrl [RecipeVideoField validation trong Modal Tạo/Sửa (MyRecipes & Admin)]: Chấp nhận ảnh nội bộ '/uploads/recipes/pasta.jpg' [UI-RECIPES-0280]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 280 |
| 2 | **ID/Mã kiểm thử** | UI-RECIPES-0280 |
| 3 | **Tên kiểm thử** | Media & SafeUrl [RecipeVideoField validation trong Modal Tạo/Sửa (MyRecipes & Admin)]: Chấp nhận ảnh nội bộ '/uploads/recipes/pasta.jpg' [UI-RECIPES-0280] |
| 4 | **Mô tả kiểm thử** | Kiểm chứng bảo mật URL và xử lý media tại 'RecipeVideoField validation trong Modal Tạo/Sửa (MyRecipes & Admin)': Chấp nhận ảnh nội bộ '/uploads/recipes/pasta.jpg'. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Mở bề mặt kiểm thử: Người dùng nhập giá trị vào ô Video URL / Thumbnail rồi bấm Save.<br>2. Truyền giá trị media/URL='/uploads/recipes/pasta.jpg'.<br>3. Kiểm tra kết quả hàm helper và phần tử DOM/validation sinh ra. |
| 7 | **Dữ liệu để kiểm thử** | surface='RecipeVideoField validation trong Modal Tạo/Sửa (MyRecipes & Admin)'; inputUrl='/uploads/recipes/pasta.jpg' |
| 8 | **Kết quả mong đợi** | getSafeMediaUrl chấp nhận đường dẫn nội bộ /uploads/. Tại RecipeVideoField validation trong Modal Tạo/Sửa (MyRecipes & Admin): isSupportedRecipeVideoUrl kiểm tra trước khi gọi API: hợp lệ cho phép submit, không hợp lệ chặn submit ngay tại form kèm thông báo lỗi rõ ràng. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RecipesPage.jsx, RecipeDetailPage.jsx, contentPreview.js, recipeVideo.js, safeUrl.js. |

### 281. UI-RECIPES-0281 — Media & SafeUrl [RecipeVideoPlayer trên RecipeDetailPage]: Chuỗi rỗng '' trên trường media/video không bắt buộc [UI-RECIPES-0281]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 281 |
| 2 | **ID/Mã kiểm thử** | UI-RECIPES-0281 |
| 3 | **Tên kiểm thử** | Media & SafeUrl [RecipeVideoPlayer trên RecipeDetailPage]: Chuỗi rỗng '' trên trường media/video không bắt buộc [UI-RECIPES-0281] |
| 4 | **Mô tả kiểm thử** | Kiểm chứng bảo mật URL và xử lý media tại 'RecipeVideoPlayer trên RecipeDetailPage': Chuỗi rỗng '' trên trường media/video không bắt buộc. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Mở bề mặt kiểm thử: Render component trình phát trên trang chi tiết /recipes/501.<br>2. Truyền giá trị media/URL=''.<br>3. Kiểm tra kết quả hàm helper và phần tử DOM/validation sinh ra. |
| 7 | **Dữ liệu để kiểm thử** | surface='RecipeVideoPlayer trên RecipeDetailPage'; inputUrl='' |
| 8 | **Kết quả mong đợi** | Ảnh rơi về FALLBACK_RECIPE_IMAGE; isSupportedRecipeVideoUrl('') trả true vì video là tùy chọn. Tại RecipeVideoPlayer trên RecipeDetailPage: Nếu hợp lệ video/embed thì tạo đúng <iframe> hoặc <video controls>; nếu bị từ chối thì ẩn player an toàn không sinh thẻ DOM hỏng. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RecipesPage.jsx, RecipeDetailPage.jsx, contentPreview.js, recipeVideo.js, safeUrl.js. |

### 282. UI-RECIPES-0282 — Media & SafeUrl [RecipeCard & PreviewRecipeImage trên danh sách /recipes]: Chuỗi rỗng '' trên trường media/video không bắt buộc [UI-RECIPES-0282]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 282 |
| 2 | **ID/Mã kiểm thử** | UI-RECIPES-0282 |
| 3 | **Tên kiểm thử** | Media & SafeUrl [RecipeCard & PreviewRecipeImage trên danh sách /recipes]: Chuỗi rỗng '' trên trường media/video không bắt buộc [UI-RECIPES-0282] |
| 4 | **Mô tả kiểm thử** | Kiểm chứng bảo mật URL và xử lý media tại 'RecipeCard & PreviewRecipeImage trên danh sách /recipes': Chuỗi rỗng '' trên trường media/video không bắt buộc. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Mở bề mặt kiểm thử: Render thẻ công thức và thumbnail trên lưới danh mục.<br>2. Truyền giá trị media/URL=''.<br>3. Kiểm tra kết quả hàm helper và phần tử DOM/validation sinh ra. |
| 7 | **Dữ liệu để kiểm thử** | surface='RecipeCard & PreviewRecipeImage trên danh sách /recipes'; inputUrl='' |
| 8 | **Kết quả mong đợi** | Ảnh rơi về FALLBACK_RECIPE_IMAGE; isSupportedRecipeVideoUrl('') trả true vì video là tùy chọn. Tại RecipeCard & PreviewRecipeImage trên danh sách /recipes: Ảnh qua getSafeHttpsUrl/getSafeMediaUrl; nếu null hoặc lỗi tải onError thì tự chuyển về FALLBACK_RECIPE_IMAGE không vỡ khung thẻ. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RecipesPage.jsx, RecipeDetailPage.jsx, contentPreview.js, recipeVideo.js, safeUrl.js. |

### 283. UI-RECIPES-0283 — Media & SafeUrl [RecipeVideoField validation trong Modal Tạo/Sửa (MyRecipes & Admin)]: Chuỗi rỗng '' trên trường media/video không bắt buộc [UI-RECIPES-0283]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 283 |
| 2 | **ID/Mã kiểm thử** | UI-RECIPES-0283 |
| 3 | **Tên kiểm thử** | Media & SafeUrl [RecipeVideoField validation trong Modal Tạo/Sửa (MyRecipes & Admin)]: Chuỗi rỗng '' trên trường media/video không bắt buộc [UI-RECIPES-0283] |
| 4 | **Mô tả kiểm thử** | Kiểm chứng bảo mật URL và xử lý media tại 'RecipeVideoField validation trong Modal Tạo/Sửa (MyRecipes & Admin)': Chuỗi rỗng '' trên trường media/video không bắt buộc. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Mở bề mặt kiểm thử: Người dùng nhập giá trị vào ô Video URL / Thumbnail rồi bấm Save.<br>2. Truyền giá trị media/URL=''.<br>3. Kiểm tra kết quả hàm helper và phần tử DOM/validation sinh ra. |
| 7 | **Dữ liệu để kiểm thử** | surface='RecipeVideoField validation trong Modal Tạo/Sửa (MyRecipes & Admin)'; inputUrl='' |
| 8 | **Kết quả mong đợi** | Ảnh rơi về FALLBACK_RECIPE_IMAGE; isSupportedRecipeVideoUrl('') trả true vì video là tùy chọn. Tại RecipeVideoField validation trong Modal Tạo/Sửa (MyRecipes & Admin): isSupportedRecipeVideoUrl kiểm tra trước khi gọi API: hợp lệ cho phép submit, không hợp lệ chặn submit ngay tại form kèm thông báo lỗi rõ ràng. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RecipesPage.jsx, RecipeDetailPage.jsx, contentPreview.js, recipeVideo.js, safeUrl.js. |

### 284. UI-RECIPES-0284 — Media & SafeUrl [RecipeVideoPlayer trên RecipeDetailPage]: URL hợp lệ khi bài đang ở chế độ khóa xem trước (isPreview=true) [UI-RECIPES-0284]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 284 |
| 2 | **ID/Mã kiểm thử** | UI-RECIPES-0284 |
| 3 | **Tên kiểm thử** | Media & SafeUrl [RecipeVideoPlayer trên RecipeDetailPage]: URL hợp lệ khi bài đang ở chế độ khóa xem trước (isPreview=true) [UI-RECIPES-0284] |
| 4 | **Mô tả kiểm thử** | Kiểm chứng bảo mật URL và xử lý media tại 'RecipeVideoPlayer trên RecipeDetailPage': URL hợp lệ khi bài đang ở chế độ khóa xem trước (isPreview=true). |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Mở bề mặt kiểm thử: Render component trình phát trên trang chi tiết /recipes/501.<br>2. Truyền giá trị media/URL='https://res.cloudinary.com/demo/video/upload/vip.mp4'.<br>3. Kiểm tra kết quả hàm helper và phần tử DOM/validation sinh ra. |
| 7 | **Dữ liệu để kiểm thử** | surface='RecipeVideoPlayer trên RecipeDetailPage'; inputUrl='https://res.cloudinary.com/demo/video/upload/vip.mp4' |
| 8 | **Kết quả mong đợi** | Ảnh dùng PreviewRecipeImage làm mờ có kiểm soát; video thật bị chặn thay bằng RecipeLockedStream. Tại RecipeVideoPlayer trên RecipeDetailPage: Nếu hợp lệ video/embed thì tạo đúng <iframe> hoặc <video controls>; nếu bị từ chối thì ẩn player an toàn không sinh thẻ DOM hỏng. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RecipesPage.jsx, RecipeDetailPage.jsx, contentPreview.js, recipeVideo.js, safeUrl.js. |

### 285. UI-RECIPES-0285 — Media & SafeUrl [RecipeCard & PreviewRecipeImage trên danh sách /recipes]: URL hợp lệ khi bài đang ở chế độ khóa xem trước (isPreview=true) [UI-RECIPES-0285]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 285 |
| 2 | **ID/Mã kiểm thử** | UI-RECIPES-0285 |
| 3 | **Tên kiểm thử** | Media & SafeUrl [RecipeCard & PreviewRecipeImage trên danh sách /recipes]: URL hợp lệ khi bài đang ở chế độ khóa xem trước (isPreview=true) [UI-RECIPES-0285] |
| 4 | **Mô tả kiểm thử** | Kiểm chứng bảo mật URL và xử lý media tại 'RecipeCard & PreviewRecipeImage trên danh sách /recipes': URL hợp lệ khi bài đang ở chế độ khóa xem trước (isPreview=true). |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Mở bề mặt kiểm thử: Render thẻ công thức và thumbnail trên lưới danh mục.<br>2. Truyền giá trị media/URL='https://res.cloudinary.com/demo/video/upload/vip.mp4'.<br>3. Kiểm tra kết quả hàm helper và phần tử DOM/validation sinh ra. |
| 7 | **Dữ liệu để kiểm thử** | surface='RecipeCard & PreviewRecipeImage trên danh sách /recipes'; inputUrl='https://res.cloudinary.com/demo/video/upload/vip.mp4' |
| 8 | **Kết quả mong đợi** | Ảnh dùng PreviewRecipeImage làm mờ có kiểm soát; video thật bị chặn thay bằng RecipeLockedStream. Tại RecipeCard & PreviewRecipeImage trên danh sách /recipes: Ảnh qua getSafeHttpsUrl/getSafeMediaUrl; nếu null hoặc lỗi tải onError thì tự chuyển về FALLBACK_RECIPE_IMAGE không vỡ khung thẻ. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RecipesPage.jsx, RecipeDetailPage.jsx, contentPreview.js, recipeVideo.js, safeUrl.js. |

### 286. UI-RECIPES-0286 — Media & SafeUrl [RecipeVideoField validation trong Modal Tạo/Sửa (MyRecipes & Admin)]: URL hợp lệ khi bài đang ở chế độ khóa xem trước (isPreview=true) [UI-RECIPES-0286]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 286 |
| 2 | **ID/Mã kiểm thử** | UI-RECIPES-0286 |
| 3 | **Tên kiểm thử** | Media & SafeUrl [RecipeVideoField validation trong Modal Tạo/Sửa (MyRecipes & Admin)]: URL hợp lệ khi bài đang ở chế độ khóa xem trước (isPreview=true) [UI-RECIPES-0286] |
| 4 | **Mô tả kiểm thử** | Kiểm chứng bảo mật URL và xử lý media tại 'RecipeVideoField validation trong Modal Tạo/Sửa (MyRecipes & Admin)': URL hợp lệ khi bài đang ở chế độ khóa xem trước (isPreview=true). |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Mở bề mặt kiểm thử: Người dùng nhập giá trị vào ô Video URL / Thumbnail rồi bấm Save.<br>2. Truyền giá trị media/URL='https://res.cloudinary.com/demo/video/upload/vip.mp4'.<br>3. Kiểm tra kết quả hàm helper và phần tử DOM/validation sinh ra. |
| 7 | **Dữ liệu để kiểm thử** | surface='RecipeVideoField validation trong Modal Tạo/Sửa (MyRecipes & Admin)'; inputUrl='https://res.cloudinary.com/demo/video/upload/vip.mp4' |
| 8 | **Kết quả mong đợi** | Ảnh dùng PreviewRecipeImage làm mờ có kiểm soát; video thật bị chặn thay bằng RecipeLockedStream. Tại RecipeVideoField validation trong Modal Tạo/Sửa (MyRecipes & Admin): isSupportedRecipeVideoUrl kiểm tra trước khi gọi API: hợp lệ cho phép submit, không hợp lệ chặn submit ngay tại form kèm thông báo lỗi rõ ràng. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RecipesPage.jsx, RecipeDetailPage.jsx, contentPreview.js, recipeVideo.js, safeUrl.js. |

### 287. UI-RECIPES-0287 — Media & SafeUrl [RecipeVideoPlayer trên RecipeDetailPage]: Đuôi tệp thực thi không hỗ trợ (.exe) trên HTTPS [UI-RECIPES-0287]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 287 |
| 2 | **ID/Mã kiểm thử** | UI-RECIPES-0287 |
| 3 | **Tên kiểm thử** | Media & SafeUrl [RecipeVideoPlayer trên RecipeDetailPage]: Đuôi tệp thực thi không hỗ trợ (.exe) trên HTTPS [UI-RECIPES-0287] |
| 4 | **Mô tả kiểm thử** | Kiểm chứng bảo mật URL và xử lý media tại 'RecipeVideoPlayer trên RecipeDetailPage': Đuôi tệp thực thi không hỗ trợ (.exe) trên HTTPS. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Mở bề mặt kiểm thử: Render component trình phát trên trang chi tiết /recipes/501.<br>2. Truyền giá trị media/URL='https://cdn.example.com/file.exe'.<br>3. Kiểm tra kết quả hàm helper và phần tử DOM/validation sinh ra. |
| 7 | **Dữ liệu để kiểm thử** | surface='RecipeVideoPlayer trên RecipeDetailPage'; inputUrl='https://cdn.example.com/file.exe' |
| 8 | **Kết quả mong đợi** | getVideoEmbed trả null; isSupportedRecipeVideoUrl trả false. Tại RecipeVideoPlayer trên RecipeDetailPage: Nếu hợp lệ video/embed thì tạo đúng <iframe> hoặc <video controls>; nếu bị từ chối thì ẩn player an toàn không sinh thẻ DOM hỏng. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RecipesPage.jsx, RecipeDetailPage.jsx, contentPreview.js, recipeVideo.js, safeUrl.js. |

### 288. UI-RECIPES-0288 — Media & SafeUrl [RecipeCard & PreviewRecipeImage trên danh sách /recipes]: Đuôi tệp thực thi không hỗ trợ (.exe) trên HTTPS [UI-RECIPES-0288]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 288 |
| 2 | **ID/Mã kiểm thử** | UI-RECIPES-0288 |
| 3 | **Tên kiểm thử** | Media & SafeUrl [RecipeCard & PreviewRecipeImage trên danh sách /recipes]: Đuôi tệp thực thi không hỗ trợ (.exe) trên HTTPS [UI-RECIPES-0288] |
| 4 | **Mô tả kiểm thử** | Kiểm chứng bảo mật URL và xử lý media tại 'RecipeCard & PreviewRecipeImage trên danh sách /recipes': Đuôi tệp thực thi không hỗ trợ (.exe) trên HTTPS. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Mở bề mặt kiểm thử: Render thẻ công thức và thumbnail trên lưới danh mục.<br>2. Truyền giá trị media/URL='https://cdn.example.com/file.exe'.<br>3. Kiểm tra kết quả hàm helper và phần tử DOM/validation sinh ra. |
| 7 | **Dữ liệu để kiểm thử** | surface='RecipeCard & PreviewRecipeImage trên danh sách /recipes'; inputUrl='https://cdn.example.com/file.exe' |
| 8 | **Kết quả mong đợi** | getVideoEmbed trả null; isSupportedRecipeVideoUrl trả false. Tại RecipeCard & PreviewRecipeImage trên danh sách /recipes: Ảnh qua getSafeHttpsUrl/getSafeMediaUrl; nếu null hoặc lỗi tải onError thì tự chuyển về FALLBACK_RECIPE_IMAGE không vỡ khung thẻ. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RecipesPage.jsx, RecipeDetailPage.jsx, contentPreview.js, recipeVideo.js, safeUrl.js. |

### 289. UI-RECIPES-0289 — Media & SafeUrl [RecipeVideoField validation trong Modal Tạo/Sửa (MyRecipes & Admin)]: Đuôi tệp thực thi không hỗ trợ (.exe) trên HTTPS [UI-RECIPES-0289]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 289 |
| 2 | **ID/Mã kiểm thử** | UI-RECIPES-0289 |
| 3 | **Tên kiểm thử** | Media & SafeUrl [RecipeVideoField validation trong Modal Tạo/Sửa (MyRecipes & Admin)]: Đuôi tệp thực thi không hỗ trợ (.exe) trên HTTPS [UI-RECIPES-0289] |
| 4 | **Mô tả kiểm thử** | Kiểm chứng bảo mật URL và xử lý media tại 'RecipeVideoField validation trong Modal Tạo/Sửa (MyRecipes & Admin)': Đuôi tệp thực thi không hỗ trợ (.exe) trên HTTPS. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Mở bề mặt kiểm thử: Người dùng nhập giá trị vào ô Video URL / Thumbnail rồi bấm Save.<br>2. Truyền giá trị media/URL='https://cdn.example.com/file.exe'.<br>3. Kiểm tra kết quả hàm helper và phần tử DOM/validation sinh ra. |
| 7 | **Dữ liệu để kiểm thử** | surface='RecipeVideoField validation trong Modal Tạo/Sửa (MyRecipes & Admin)'; inputUrl='https://cdn.example.com/file.exe' |
| 8 | **Kết quả mong đợi** | getVideoEmbed trả null; isSupportedRecipeVideoUrl trả false. Tại RecipeVideoField validation trong Modal Tạo/Sửa (MyRecipes & Admin): isSupportedRecipeVideoUrl kiểm tra trước khi gọi API: hợp lệ cho phép submit, không hợp lệ chặn submit ngay tại form kèm thông báo lỗi rõ ràng. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RecipesPage.jsx, RecipeDetailPage.jsx, contentPreview.js, recipeVideo.js, safeUrl.js. |

### 290. UI-RECIPES-0290 — Media & SafeUrl [RecipeVideoPlayer trên RecipeDetailPage]: Domain giả mạo youtube.com.evil.com [UI-RECIPES-0290]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 290 |
| 2 | **ID/Mã kiểm thử** | UI-RECIPES-0290 |
| 3 | **Tên kiểm thử** | Media & SafeUrl [RecipeVideoPlayer trên RecipeDetailPage]: Domain giả mạo youtube.com.evil.com [UI-RECIPES-0290] |
| 4 | **Mô tả kiểm thử** | Kiểm chứng bảo mật URL và xử lý media tại 'RecipeVideoPlayer trên RecipeDetailPage': Domain giả mạo youtube.com.evil.com. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Mở bề mặt kiểm thử: Render component trình phát trên trang chi tiết /recipes/501.<br>2. Truyền giá trị media/URL='https://youtube.com.evil.com/watch?v=dQw4w9WgXcQ'.<br>3. Kiểm tra kết quả hàm helper và phần tử DOM/validation sinh ra. |
| 7 | **Dữ liệu để kiểm thử** | surface='RecipeVideoPlayer trên RecipeDetailPage'; inputUrl='https://youtube.com.evil.com/watch?v=dQw4w9WgXcQ' |
| 8 | **Kết quả mong đợi** | So khớp hostname nghiêm ngặt -> từ chối domain giả mạo. Tại RecipeVideoPlayer trên RecipeDetailPage: Nếu hợp lệ video/embed thì tạo đúng <iframe> hoặc <video controls>; nếu bị từ chối thì ẩn player an toàn không sinh thẻ DOM hỏng. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RecipesPage.jsx, RecipeDetailPage.jsx, contentPreview.js, recipeVideo.js, safeUrl.js. |

### 291. UI-RECIPES-0291 — Media & SafeUrl [RecipeCard & PreviewRecipeImage trên danh sách /recipes]: Domain giả mạo youtube.com.evil.com [UI-RECIPES-0291]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 291 |
| 2 | **ID/Mã kiểm thử** | UI-RECIPES-0291 |
| 3 | **Tên kiểm thử** | Media & SafeUrl [RecipeCard & PreviewRecipeImage trên danh sách /recipes]: Domain giả mạo youtube.com.evil.com [UI-RECIPES-0291] |
| 4 | **Mô tả kiểm thử** | Kiểm chứng bảo mật URL và xử lý media tại 'RecipeCard & PreviewRecipeImage trên danh sách /recipes': Domain giả mạo youtube.com.evil.com. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Mở bề mặt kiểm thử: Render thẻ công thức và thumbnail trên lưới danh mục.<br>2. Truyền giá trị media/URL='https://youtube.com.evil.com/watch?v=dQw4w9WgXcQ'.<br>3. Kiểm tra kết quả hàm helper và phần tử DOM/validation sinh ra. |
| 7 | **Dữ liệu để kiểm thử** | surface='RecipeCard & PreviewRecipeImage trên danh sách /recipes'; inputUrl='https://youtube.com.evil.com/watch?v=dQw4w9WgXcQ' |
| 8 | **Kết quả mong đợi** | So khớp hostname nghiêm ngặt -> từ chối domain giả mạo. Tại RecipeCard & PreviewRecipeImage trên danh sách /recipes: Ảnh qua getSafeHttpsUrl/getSafeMediaUrl; nếu null hoặc lỗi tải onError thì tự chuyển về FALLBACK_RECIPE_IMAGE không vỡ khung thẻ. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RecipesPage.jsx, RecipeDetailPage.jsx, contentPreview.js, recipeVideo.js, safeUrl.js. |

### 292. UI-RECIPES-0292 — Media & SafeUrl [RecipeVideoField validation trong Modal Tạo/Sửa (MyRecipes & Admin)]: Domain giả mạo youtube.com.evil.com [UI-RECIPES-0292]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 292 |
| 2 | **ID/Mã kiểm thử** | UI-RECIPES-0292 |
| 3 | **Tên kiểm thử** | Media & SafeUrl [RecipeVideoField validation trong Modal Tạo/Sửa (MyRecipes & Admin)]: Domain giả mạo youtube.com.evil.com [UI-RECIPES-0292] |
| 4 | **Mô tả kiểm thử** | Kiểm chứng bảo mật URL và xử lý media tại 'RecipeVideoField validation trong Modal Tạo/Sửa (MyRecipes & Admin)': Domain giả mạo youtube.com.evil.com. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Mở bề mặt kiểm thử: Người dùng nhập giá trị vào ô Video URL / Thumbnail rồi bấm Save.<br>2. Truyền giá trị media/URL='https://youtube.com.evil.com/watch?v=dQw4w9WgXcQ'.<br>3. Kiểm tra kết quả hàm helper và phần tử DOM/validation sinh ra. |
| 7 | **Dữ liệu để kiểm thử** | surface='RecipeVideoField validation trong Modal Tạo/Sửa (MyRecipes & Admin)'; inputUrl='https://youtube.com.evil.com/watch?v=dQw4w9WgXcQ' |
| 8 | **Kết quả mong đợi** | So khớp hostname nghiêm ngặt -> từ chối domain giả mạo. Tại RecipeVideoField validation trong Modal Tạo/Sửa (MyRecipes & Admin): isSupportedRecipeVideoUrl kiểm tra trước khi gọi API: hợp lệ cho phép submit, không hợp lệ chặn submit ngay tại form kèm thông báo lỗi rõ ràng. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RecipesPage.jsx, RecipeDetailPage.jsx, contentPreview.js, recipeVideo.js, safeUrl.js. |

### 293. UI-RECIPES-0293 — Media & SafeUrl [RecipeVideoPlayer trên RecipeDetailPage]: Giá trị null hoặc undefined từ API DTO [UI-RECIPES-0293]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 293 |
| 2 | **ID/Mã kiểm thử** | UI-RECIPES-0293 |
| 3 | **Tên kiểm thử** | Media & SafeUrl [RecipeVideoPlayer trên RecipeDetailPage]: Giá trị null hoặc undefined từ API DTO [UI-RECIPES-0293] |
| 4 | **Mô tả kiểm thử** | Kiểm chứng bảo mật URL và xử lý media tại 'RecipeVideoPlayer trên RecipeDetailPage': Giá trị null hoặc undefined từ API DTO. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Mở bề mặt kiểm thử: Render component trình phát trên trang chi tiết /recipes/501.<br>2. Truyền giá trị media/URL='null'.<br>3. Kiểm tra kết quả hàm helper và phần tử DOM/validation sinh ra. |
| 7 | **Dữ liệu để kiểm thử** | surface='RecipeVideoPlayer trên RecipeDetailPage'; inputUrl='null' |
| 8 | **Kết quả mong đợi** | Không văng TypeError; dùng fallback ảnh hoặc ẩn khối video êm ái. Tại RecipeVideoPlayer trên RecipeDetailPage: Nếu hợp lệ video/embed thì tạo đúng <iframe> hoặc <video controls>; nếu bị từ chối thì ẩn player an toàn không sinh thẻ DOM hỏng. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RecipesPage.jsx, RecipeDetailPage.jsx, contentPreview.js, recipeVideo.js, safeUrl.js. |

### 294. UI-RECIPES-0294 — Media & SafeUrl [RecipeCard & PreviewRecipeImage trên danh sách /recipes]: Giá trị null hoặc undefined từ API DTO [UI-RECIPES-0294]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 294 |
| 2 | **ID/Mã kiểm thử** | UI-RECIPES-0294 |
| 3 | **Tên kiểm thử** | Media & SafeUrl [RecipeCard & PreviewRecipeImage trên danh sách /recipes]: Giá trị null hoặc undefined từ API DTO [UI-RECIPES-0294] |
| 4 | **Mô tả kiểm thử** | Kiểm chứng bảo mật URL và xử lý media tại 'RecipeCard & PreviewRecipeImage trên danh sách /recipes': Giá trị null hoặc undefined từ API DTO. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Mở bề mặt kiểm thử: Render thẻ công thức và thumbnail trên lưới danh mục.<br>2. Truyền giá trị media/URL='null'.<br>3. Kiểm tra kết quả hàm helper và phần tử DOM/validation sinh ra. |
| 7 | **Dữ liệu để kiểm thử** | surface='RecipeCard & PreviewRecipeImage trên danh sách /recipes'; inputUrl='null' |
| 8 | **Kết quả mong đợi** | Không văng TypeError; dùng fallback ảnh hoặc ẩn khối video êm ái. Tại RecipeCard & PreviewRecipeImage trên danh sách /recipes: Ảnh qua getSafeHttpsUrl/getSafeMediaUrl; nếu null hoặc lỗi tải onError thì tự chuyển về FALLBACK_RECIPE_IMAGE không vỡ khung thẻ. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RecipesPage.jsx, RecipeDetailPage.jsx, contentPreview.js, recipeVideo.js, safeUrl.js. |

### 295. UI-RECIPES-0295 — Media & SafeUrl [RecipeVideoField validation trong Modal Tạo/Sửa (MyRecipes & Admin)]: Giá trị null hoặc undefined từ API DTO [UI-RECIPES-0295]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 295 |
| 2 | **ID/Mã kiểm thử** | UI-RECIPES-0295 |
| 3 | **Tên kiểm thử** | Media & SafeUrl [RecipeVideoField validation trong Modal Tạo/Sửa (MyRecipes & Admin)]: Giá trị null hoặc undefined từ API DTO [UI-RECIPES-0295] |
| 4 | **Mô tả kiểm thử** | Kiểm chứng bảo mật URL và xử lý media tại 'RecipeVideoField validation trong Modal Tạo/Sửa (MyRecipes & Admin)': Giá trị null hoặc undefined từ API DTO. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Mở bề mặt kiểm thử: Người dùng nhập giá trị vào ô Video URL / Thumbnail rồi bấm Save.<br>2. Truyền giá trị media/URL='null'.<br>3. Kiểm tra kết quả hàm helper và phần tử DOM/validation sinh ra. |
| 7 | **Dữ liệu để kiểm thử** | surface='RecipeVideoField validation trong Modal Tạo/Sửa (MyRecipes & Admin)'; inputUrl='null' |
| 8 | **Kết quả mong đợi** | Không văng TypeError; dùng fallback ảnh hoặc ẩn khối video êm ái. Tại RecipeVideoField validation trong Modal Tạo/Sửa (MyRecipes & Admin): isSupportedRecipeVideoUrl kiểm tra trước khi gọi API: hợp lệ cho phép submit, không hợp lệ chặn submit ngay tại form kèm thông báo lỗi rõ ràng. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RecipesPage.jsx, RecipeDetailPage.jsx, contentPreview.js, recipeVideo.js, safeUrl.js. |

### 296. UI-RECIPES-0296 — Media & SafeUrl [RecipeVideoPlayer trên RecipeDetailPage]: Sai kiểu dữ liệu (số 12345 thay vì chuỗi) [UI-RECIPES-0296]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 296 |
| 2 | **ID/Mã kiểm thử** | UI-RECIPES-0296 |
| 3 | **Tên kiểm thử** | Media & SafeUrl [RecipeVideoPlayer trên RecipeDetailPage]: Sai kiểu dữ liệu (số 12345 thay vì chuỗi) [UI-RECIPES-0296] |
| 4 | **Mô tả kiểm thử** | Kiểm chứng bảo mật URL và xử lý media tại 'RecipeVideoPlayer trên RecipeDetailPage': Sai kiểu dữ liệu (số 12345 thay vì chuỗi). |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Mở bề mặt kiểm thử: Render component trình phát trên trang chi tiết /recipes/501.<br>2. Truyền giá trị media/URL='12345'.<br>3. Kiểm tra kết quả hàm helper và phần tử DOM/validation sinh ra. |
| 7 | **Dữ liệu để kiểm thử** | surface='RecipeVideoPlayer trên RecipeDetailPage'; inputUrl='12345' |
| 8 | **Kết quả mong đợi** | Kiểm tra typeof === 'string' chặn an toàn không crash. Tại RecipeVideoPlayer trên RecipeDetailPage: Nếu hợp lệ video/embed thì tạo đúng <iframe> hoặc <video controls>; nếu bị từ chối thì ẩn player an toàn không sinh thẻ DOM hỏng. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RecipesPage.jsx, RecipeDetailPage.jsx, contentPreview.js, recipeVideo.js, safeUrl.js. |

### 297. UI-RECIPES-0297 — Media & SafeUrl [RecipeCard & PreviewRecipeImage trên danh sách /recipes]: Sai kiểu dữ liệu (số 12345 thay vì chuỗi) [UI-RECIPES-0297]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 297 |
| 2 | **ID/Mã kiểm thử** | UI-RECIPES-0297 |
| 3 | **Tên kiểm thử** | Media & SafeUrl [RecipeCard & PreviewRecipeImage trên danh sách /recipes]: Sai kiểu dữ liệu (số 12345 thay vì chuỗi) [UI-RECIPES-0297] |
| 4 | **Mô tả kiểm thử** | Kiểm chứng bảo mật URL và xử lý media tại 'RecipeCard & PreviewRecipeImage trên danh sách /recipes': Sai kiểu dữ liệu (số 12345 thay vì chuỗi). |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Mở bề mặt kiểm thử: Render thẻ công thức và thumbnail trên lưới danh mục.<br>2. Truyền giá trị media/URL='12345'.<br>3. Kiểm tra kết quả hàm helper và phần tử DOM/validation sinh ra. |
| 7 | **Dữ liệu để kiểm thử** | surface='RecipeCard & PreviewRecipeImage trên danh sách /recipes'; inputUrl='12345' |
| 8 | **Kết quả mong đợi** | Kiểm tra typeof === 'string' chặn an toàn không crash. Tại RecipeCard & PreviewRecipeImage trên danh sách /recipes: Ảnh qua getSafeHttpsUrl/getSafeMediaUrl; nếu null hoặc lỗi tải onError thì tự chuyển về FALLBACK_RECIPE_IMAGE không vỡ khung thẻ. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RecipesPage.jsx, RecipeDetailPage.jsx, contentPreview.js, recipeVideo.js, safeUrl.js. |

### 298. UI-RECIPES-0298 — Media & SafeUrl [RecipeVideoField validation trong Modal Tạo/Sửa (MyRecipes & Admin)]: Sai kiểu dữ liệu (số 12345 thay vì chuỗi) [UI-RECIPES-0298]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 298 |
| 2 | **ID/Mã kiểm thử** | UI-RECIPES-0298 |
| 3 | **Tên kiểm thử** | Media & SafeUrl [RecipeVideoField validation trong Modal Tạo/Sửa (MyRecipes & Admin)]: Sai kiểu dữ liệu (số 12345 thay vì chuỗi) [UI-RECIPES-0298] |
| 4 | **Mô tả kiểm thử** | Kiểm chứng bảo mật URL và xử lý media tại 'RecipeVideoField validation trong Modal Tạo/Sửa (MyRecipes & Admin)': Sai kiểu dữ liệu (số 12345 thay vì chuỗi). |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Mở bề mặt kiểm thử: Người dùng nhập giá trị vào ô Video URL / Thumbnail rồi bấm Save.<br>2. Truyền giá trị media/URL='12345'.<br>3. Kiểm tra kết quả hàm helper và phần tử DOM/validation sinh ra. |
| 7 | **Dữ liệu để kiểm thử** | surface='RecipeVideoField validation trong Modal Tạo/Sửa (MyRecipes & Admin)'; inputUrl='12345' |
| 8 | **Kết quả mong đợi** | Kiểm tra typeof === 'string' chặn an toàn không crash. Tại RecipeVideoField validation trong Modal Tạo/Sửa (MyRecipes & Admin): isSupportedRecipeVideoUrl kiểm tra trước khi gọi API: hợp lệ cho phép submit, không hợp lệ chặn submit ngay tại form kèm thông báo lỗi rõ ràng. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RecipesPage.jsx, RecipeDetailPage.jsx, contentPreview.js, recipeVideo.js, safeUrl.js. |

### 299. UI-RECIPES-0299 — Media & SafeUrl [RecipeVideoPlayer trên RecipeDetailPage]: URL hợp lệ có khoảng trắng bao quanh [UI-RECIPES-0299]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 299 |
| 2 | **ID/Mã kiểm thử** | UI-RECIPES-0299 |
| 3 | **Tên kiểm thử** | Media & SafeUrl [RecipeVideoPlayer trên RecipeDetailPage]: URL hợp lệ có khoảng trắng bao quanh [UI-RECIPES-0299] |
| 4 | **Mô tả kiểm thử** | Kiểm chứng bảo mật URL và xử lý media tại 'RecipeVideoPlayer trên RecipeDetailPage': URL hợp lệ có khoảng trắng bao quanh. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Mở bề mặt kiểm thử: Render component trình phát trên trang chi tiết /recipes/501.<br>2. Truyền giá trị media/URL='  https://youtu.be/dQw4w9WgXcQ  '.<br>3. Kiểm tra kết quả hàm helper và phần tử DOM/validation sinh ra. |
| 7 | **Dữ liệu để kiểm thử** | surface='RecipeVideoPlayer trên RecipeDetailPage'; inputUrl='  https://youtu.be/dQw4w9WgXcQ  ' |
| 8 | **Kết quả mong đợi** | .trim() chuẩn hóa sạch trước khi parse URL. Tại RecipeVideoPlayer trên RecipeDetailPage: Nếu hợp lệ video/embed thì tạo đúng <iframe> hoặc <video controls>; nếu bị từ chối thì ẩn player an toàn không sinh thẻ DOM hỏng. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RecipesPage.jsx, RecipeDetailPage.jsx, contentPreview.js, recipeVideo.js, safeUrl.js. |

### 300. UI-RECIPES-0300 — Media & SafeUrl [RecipeCard & PreviewRecipeImage trên danh sách /recipes]: URL hợp lệ có khoảng trắng bao quanh [UI-RECIPES-0300]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 300 |
| 2 | **ID/Mã kiểm thử** | UI-RECIPES-0300 |
| 3 | **Tên kiểm thử** | Media & SafeUrl [RecipeCard & PreviewRecipeImage trên danh sách /recipes]: URL hợp lệ có khoảng trắng bao quanh [UI-RECIPES-0300] |
| 4 | **Mô tả kiểm thử** | Kiểm chứng bảo mật URL và xử lý media tại 'RecipeCard & PreviewRecipeImage trên danh sách /recipes': URL hợp lệ có khoảng trắng bao quanh. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Mở bề mặt kiểm thử: Render thẻ công thức và thumbnail trên lưới danh mục.<br>2. Truyền giá trị media/URL='  https://youtu.be/dQw4w9WgXcQ  '.<br>3. Kiểm tra kết quả hàm helper và phần tử DOM/validation sinh ra. |
| 7 | **Dữ liệu để kiểm thử** | surface='RecipeCard & PreviewRecipeImage trên danh sách /recipes'; inputUrl='  https://youtu.be/dQw4w9WgXcQ  ' |
| 8 | **Kết quả mong đợi** | .trim() chuẩn hóa sạch trước khi parse URL. Tại RecipeCard & PreviewRecipeImage trên danh sách /recipes: Ảnh qua getSafeHttpsUrl/getSafeMediaUrl; nếu null hoặc lỗi tải onError thì tự chuyển về FALLBACK_RECIPE_IMAGE không vỡ khung thẻ. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RecipesPage.jsx, RecipeDetailPage.jsx, contentPreview.js, recipeVideo.js, safeUrl.js. |

### 301. UI-RECIPES-0301 — Media & SafeUrl [RecipeVideoField validation trong Modal Tạo/Sửa (MyRecipes & Admin)]: URL hợp lệ có khoảng trắng bao quanh [UI-RECIPES-0301]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 301 |
| 2 | **ID/Mã kiểm thử** | UI-RECIPES-0301 |
| 3 | **Tên kiểm thử** | Media & SafeUrl [RecipeVideoField validation trong Modal Tạo/Sửa (MyRecipes & Admin)]: URL hợp lệ có khoảng trắng bao quanh [UI-RECIPES-0301] |
| 4 | **Mô tả kiểm thử** | Kiểm chứng bảo mật URL và xử lý media tại 'RecipeVideoField validation trong Modal Tạo/Sửa (MyRecipes & Admin)': URL hợp lệ có khoảng trắng bao quanh. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Mở bề mặt kiểm thử: Người dùng nhập giá trị vào ô Video URL / Thumbnail rồi bấm Save.<br>2. Truyền giá trị media/URL='  https://youtu.be/dQw4w9WgXcQ  '.<br>3. Kiểm tra kết quả hàm helper và phần tử DOM/validation sinh ra. |
| 7 | **Dữ liệu để kiểm thử** | surface='RecipeVideoField validation trong Modal Tạo/Sửa (MyRecipes & Admin)'; inputUrl='  https://youtu.be/dQw4w9WgXcQ  ' |
| 8 | **Kết quả mong đợi** | .trim() chuẩn hóa sạch trước khi parse URL. Tại RecipeVideoField validation trong Modal Tạo/Sửa (MyRecipes & Admin): isSupportedRecipeVideoUrl kiểm tra trước khi gọi API: hợp lệ cho phép submit, không hợp lệ chặn submit ngay tại form kèm thông báo lỗi rõ ràng. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RecipesPage.jsx, RecipeDetailPage.jsx, contentPreview.js, recipeVideo.js, safeUrl.js. |

### 302. UI-RECIPES-0302 — Media & SafeUrl [RecipeVideoPlayer trên RecipeDetailPage]: Thumbnail URL không an toàn (http://insecure.local/t.jpg) [UI-RECIPES-0302]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 302 |
| 2 | **ID/Mã kiểm thử** | UI-RECIPES-0302 |
| 3 | **Tên kiểm thử** | Media & SafeUrl [RecipeVideoPlayer trên RecipeDetailPage]: Thumbnail URL không an toàn (http://insecure.local/t.jpg) [UI-RECIPES-0302] |
| 4 | **Mô tả kiểm thử** | Kiểm chứng bảo mật URL và xử lý media tại 'RecipeVideoPlayer trên RecipeDetailPage': Thumbnail URL không an toàn (http://insecure.local/t.jpg). |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Mở bề mặt kiểm thử: Render component trình phát trên trang chi tiết /recipes/501.<br>2. Truyền giá trị media/URL='http://insecure.local/t.jpg'.<br>3. Kiểm tra kết quả hàm helper và phần tử DOM/validation sinh ra. |
| 7 | **Dữ liệu để kiểm thử** | surface='RecipeVideoPlayer trên RecipeDetailPage'; inputUrl='http://insecure.local/t.jpg' |
| 8 | **Kết quả mong đợi** | getSafeMediaUrl từ chối và thay bằng poster/ảnh fallback an toàn. Tại RecipeVideoPlayer trên RecipeDetailPage: Nếu hợp lệ video/embed thì tạo đúng <iframe> hoặc <video controls>; nếu bị từ chối thì ẩn player an toàn không sinh thẻ DOM hỏng. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RecipesPage.jsx, RecipeDetailPage.jsx, contentPreview.js, recipeVideo.js, safeUrl.js. |

### 303. UI-RECIPES-0303 — Media & SafeUrl [RecipeCard & PreviewRecipeImage trên danh sách /recipes]: Thumbnail URL không an toàn (http://insecure.local/t.jpg) [UI-RECIPES-0303]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 303 |
| 2 | **ID/Mã kiểm thử** | UI-RECIPES-0303 |
| 3 | **Tên kiểm thử** | Media & SafeUrl [RecipeCard & PreviewRecipeImage trên danh sách /recipes]: Thumbnail URL không an toàn (http://insecure.local/t.jpg) [UI-RECIPES-0303] |
| 4 | **Mô tả kiểm thử** | Kiểm chứng bảo mật URL và xử lý media tại 'RecipeCard & PreviewRecipeImage trên danh sách /recipes': Thumbnail URL không an toàn (http://insecure.local/t.jpg). |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Mở bề mặt kiểm thử: Render thẻ công thức và thumbnail trên lưới danh mục.<br>2. Truyền giá trị media/URL='http://insecure.local/t.jpg'.<br>3. Kiểm tra kết quả hàm helper và phần tử DOM/validation sinh ra. |
| 7 | **Dữ liệu để kiểm thử** | surface='RecipeCard & PreviewRecipeImage trên danh sách /recipes'; inputUrl='http://insecure.local/t.jpg' |
| 8 | **Kết quả mong đợi** | getSafeMediaUrl từ chối và thay bằng poster/ảnh fallback an toàn. Tại RecipeCard & PreviewRecipeImage trên danh sách /recipes: Ảnh qua getSafeHttpsUrl/getSafeMediaUrl; nếu null hoặc lỗi tải onError thì tự chuyển về FALLBACK_RECIPE_IMAGE không vỡ khung thẻ. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RecipesPage.jsx, RecipeDetailPage.jsx, contentPreview.js, recipeVideo.js, safeUrl.js. |

### 304. UI-RECIPES-0304 — Media & SafeUrl [RecipeVideoField validation trong Modal Tạo/Sửa (MyRecipes & Admin)]: Thumbnail URL không an toàn (http://insecure.local/t.jpg) [UI-RECIPES-0304]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 304 |
| 2 | **ID/Mã kiểm thử** | UI-RECIPES-0304 |
| 3 | **Tên kiểm thử** | Media & SafeUrl [RecipeVideoField validation trong Modal Tạo/Sửa (MyRecipes & Admin)]: Thumbnail URL không an toàn (http://insecure.local/t.jpg) [UI-RECIPES-0304] |
| 4 | **Mô tả kiểm thử** | Kiểm chứng bảo mật URL và xử lý media tại 'RecipeVideoField validation trong Modal Tạo/Sửa (MyRecipes & Admin)': Thumbnail URL không an toàn (http://insecure.local/t.jpg). |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Mở bề mặt kiểm thử: Người dùng nhập giá trị vào ô Video URL / Thumbnail rồi bấm Save.<br>2. Truyền giá trị media/URL='http://insecure.local/t.jpg'.<br>3. Kiểm tra kết quả hàm helper và phần tử DOM/validation sinh ra. |
| 7 | **Dữ liệu để kiểm thử** | surface='RecipeVideoField validation trong Modal Tạo/Sửa (MyRecipes & Admin)'; inputUrl='http://insecure.local/t.jpg' |
| 8 | **Kết quả mong đợi** | getSafeMediaUrl từ chối và thay bằng poster/ảnh fallback an toàn. Tại RecipeVideoField validation trong Modal Tạo/Sửa (MyRecipes & Admin): isSupportedRecipeVideoUrl kiểm tra trước khi gọi API: hợp lệ cho phép submit, không hợp lệ chặn submit ngay tại form kèm thông báo lỗi rõ ràng. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RecipesPage.jsx, RecipeDetailPage.jsx, contentPreview.js, recipeVideo.js, safeUrl.js. |

### 305. UI-RECIPES-0305 — Media & SafeUrl [RecipeVideoPlayer trên RecipeDetailPage]: Đường dẫn nội bộ chứa ký tự điều khiển CRLF (\r\n) [UI-RECIPES-0305]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 305 |
| 2 | **ID/Mã kiểm thử** | UI-RECIPES-0305 |
| 3 | **Tên kiểm thử** | Media & SafeUrl [RecipeVideoPlayer trên RecipeDetailPage]: Đường dẫn nội bộ chứa ký tự điều khiển CRLF (\r\n) [UI-RECIPES-0305] |
| 4 | **Mô tả kiểm thử** | Kiểm chứng bảo mật URL và xử lý media tại 'RecipeVideoPlayer trên RecipeDetailPage': Đường dẫn nội bộ chứa ký tự điều khiển CRLF (\r\n). |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Mở bề mặt kiểm thử: Render component trình phát trên trang chi tiết /recipes/501.<br>2. Truyền giá trị media/URL='/recipes/501\r\nSet-Cookie:a=1'.<br>3. Kiểm tra kết quả hàm helper và phần tử DOM/validation sinh ra. |
| 7 | **Dữ liệu để kiểm thử** | surface='RecipeVideoPlayer trên RecipeDetailPage'; inputUrl='/recipes/501\r\nSet-Cookie:a=1' |
| 8 | **Kết quả mong đợi** | getSafeInternalPath từ chối ký tự ASCII < 0x20. Tại RecipeVideoPlayer trên RecipeDetailPage: Nếu hợp lệ video/embed thì tạo đúng <iframe> hoặc <video controls>; nếu bị từ chối thì ẩn player an toàn không sinh thẻ DOM hỏng. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RecipesPage.jsx, RecipeDetailPage.jsx, contentPreview.js, recipeVideo.js, safeUrl.js. |

### 306. UI-RECIPES-0306 — Media & SafeUrl [RecipeCard & PreviewRecipeImage trên danh sách /recipes]: Đường dẫn nội bộ chứa ký tự điều khiển CRLF (\r\n) [UI-RECIPES-0306]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 306 |
| 2 | **ID/Mã kiểm thử** | UI-RECIPES-0306 |
| 3 | **Tên kiểm thử** | Media & SafeUrl [RecipeCard & PreviewRecipeImage trên danh sách /recipes]: Đường dẫn nội bộ chứa ký tự điều khiển CRLF (\r\n) [UI-RECIPES-0306] |
| 4 | **Mô tả kiểm thử** | Kiểm chứng bảo mật URL và xử lý media tại 'RecipeCard & PreviewRecipeImage trên danh sách /recipes': Đường dẫn nội bộ chứa ký tự điều khiển CRLF (\r\n). |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Mở bề mặt kiểm thử: Render thẻ công thức và thumbnail trên lưới danh mục.<br>2. Truyền giá trị media/URL='/recipes/501\r\nSet-Cookie:a=1'.<br>3. Kiểm tra kết quả hàm helper và phần tử DOM/validation sinh ra. |
| 7 | **Dữ liệu để kiểm thử** | surface='RecipeCard & PreviewRecipeImage trên danh sách /recipes'; inputUrl='/recipes/501\r\nSet-Cookie:a=1' |
| 8 | **Kết quả mong đợi** | getSafeInternalPath từ chối ký tự ASCII < 0x20. Tại RecipeCard & PreviewRecipeImage trên danh sách /recipes: Ảnh qua getSafeHttpsUrl/getSafeMediaUrl; nếu null hoặc lỗi tải onError thì tự chuyển về FALLBACK_RECIPE_IMAGE không vỡ khung thẻ. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RecipesPage.jsx, RecipeDetailPage.jsx, contentPreview.js, recipeVideo.js, safeUrl.js. |

### 307. UI-RECIPES-0307 — Media & SafeUrl [RecipeVideoField validation trong Modal Tạo/Sửa (MyRecipes & Admin)]: Đường dẫn nội bộ chứa ký tự điều khiển CRLF (\r\n) [UI-RECIPES-0307]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 307 |
| 2 | **ID/Mã kiểm thử** | UI-RECIPES-0307 |
| 3 | **Tên kiểm thử** | Media & SafeUrl [RecipeVideoField validation trong Modal Tạo/Sửa (MyRecipes & Admin)]: Đường dẫn nội bộ chứa ký tự điều khiển CRLF (\r\n) [UI-RECIPES-0307] |
| 4 | **Mô tả kiểm thử** | Kiểm chứng bảo mật URL và xử lý media tại 'RecipeVideoField validation trong Modal Tạo/Sửa (MyRecipes & Admin)': Đường dẫn nội bộ chứa ký tự điều khiển CRLF (\r\n). |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Mở bề mặt kiểm thử: Người dùng nhập giá trị vào ô Video URL / Thumbnail rồi bấm Save.<br>2. Truyền giá trị media/URL='/recipes/501\r\nSet-Cookie:a=1'.<br>3. Kiểm tra kết quả hàm helper và phần tử DOM/validation sinh ra. |
| 7 | **Dữ liệu để kiểm thử** | surface='RecipeVideoField validation trong Modal Tạo/Sửa (MyRecipes & Admin)'; inputUrl='/recipes/501\r\nSet-Cookie:a=1' |
| 8 | **Kết quả mong đợi** | getSafeInternalPath từ chối ký tự ASCII < 0x20. Tại RecipeVideoField validation trong Modal Tạo/Sửa (MyRecipes & Admin): isSupportedRecipeVideoUrl kiểm tra trước khi gọi API: hợp lệ cho phép submit, không hợp lệ chặn submit ngay tại form kèm thông báo lỗi rõ ràng. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RecipesPage.jsx, RecipeDetailPage.jsx, contentPreview.js, recipeVideo.js, safeUrl.js. |

### 308. UI-RECIPES-0308 — Media & SafeUrl [RecipeVideoPlayer trên RecipeDetailPage]: Đường dẫn protocol-relative ngoại lai '//attacker.com/recipes' [UI-RECIPES-0308]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 308 |
| 2 | **ID/Mã kiểm thử** | UI-RECIPES-0308 |
| 3 | **Tên kiểm thử** | Media & SafeUrl [RecipeVideoPlayer trên RecipeDetailPage]: Đường dẫn protocol-relative ngoại lai '//attacker.com/recipes' [UI-RECIPES-0308] |
| 4 | **Mô tả kiểm thử** | Kiểm chứng bảo mật URL và xử lý media tại 'RecipeVideoPlayer trên RecipeDetailPage': Đường dẫn protocol-relative ngoại lai '//attacker.com/recipes'. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Mở bề mặt kiểm thử: Render component trình phát trên trang chi tiết /recipes/501.<br>2. Truyền giá trị media/URL='//attacker.com/recipes'.<br>3. Kiểm tra kết quả hàm helper và phần tử DOM/validation sinh ra. |
| 7 | **Dữ liệu để kiểm thử** | surface='RecipeVideoPlayer trên RecipeDetailPage'; inputUrl='//attacker.com/recipes' |
| 8 | **Kết quả mong đợi** | Cả getSafeMediaUrl và getSafeInternalPath đều trả null. Tại RecipeVideoPlayer trên RecipeDetailPage: Nếu hợp lệ video/embed thì tạo đúng <iframe> hoặc <video controls>; nếu bị từ chối thì ẩn player an toàn không sinh thẻ DOM hỏng. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RecipesPage.jsx, RecipeDetailPage.jsx, contentPreview.js, recipeVideo.js, safeUrl.js. |

### 309. UI-RECIPES-0309 — Media & SafeUrl [RecipeCard & PreviewRecipeImage trên danh sách /recipes]: Đường dẫn protocol-relative ngoại lai '//attacker.com/recipes' [UI-RECIPES-0309]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 309 |
| 2 | **ID/Mã kiểm thử** | UI-RECIPES-0309 |
| 3 | **Tên kiểm thử** | Media & SafeUrl [RecipeCard & PreviewRecipeImage trên danh sách /recipes]: Đường dẫn protocol-relative ngoại lai '//attacker.com/recipes' [UI-RECIPES-0309] |
| 4 | **Mô tả kiểm thử** | Kiểm chứng bảo mật URL và xử lý media tại 'RecipeCard & PreviewRecipeImage trên danh sách /recipes': Đường dẫn protocol-relative ngoại lai '//attacker.com/recipes'. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Mở bề mặt kiểm thử: Render thẻ công thức và thumbnail trên lưới danh mục.<br>2. Truyền giá trị media/URL='//attacker.com/recipes'.<br>3. Kiểm tra kết quả hàm helper và phần tử DOM/validation sinh ra. |
| 7 | **Dữ liệu để kiểm thử** | surface='RecipeCard & PreviewRecipeImage trên danh sách /recipes'; inputUrl='//attacker.com/recipes' |
| 8 | **Kết quả mong đợi** | Cả getSafeMediaUrl và getSafeInternalPath đều trả null. Tại RecipeCard & PreviewRecipeImage trên danh sách /recipes: Ảnh qua getSafeHttpsUrl/getSafeMediaUrl; nếu null hoặc lỗi tải onError thì tự chuyển về FALLBACK_RECIPE_IMAGE không vỡ khung thẻ. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RecipesPage.jsx, RecipeDetailPage.jsx, contentPreview.js, recipeVideo.js, safeUrl.js. |

### 310. UI-RECIPES-0310 — Media & SafeUrl [RecipeVideoField validation trong Modal Tạo/Sửa (MyRecipes & Admin)]: Đường dẫn protocol-relative ngoại lai '//attacker.com/recipes' [UI-RECIPES-0310]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 310 |
| 2 | **ID/Mã kiểm thử** | UI-RECIPES-0310 |
| 3 | **Tên kiểm thử** | Media & SafeUrl [RecipeVideoField validation trong Modal Tạo/Sửa (MyRecipes & Admin)]: Đường dẫn protocol-relative ngoại lai '//attacker.com/recipes' [UI-RECIPES-0310] |
| 4 | **Mô tả kiểm thử** | Kiểm chứng bảo mật URL và xử lý media tại 'RecipeVideoField validation trong Modal Tạo/Sửa (MyRecipes & Admin)': Đường dẫn protocol-relative ngoại lai '//attacker.com/recipes'. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Mở bề mặt kiểm thử: Người dùng nhập giá trị vào ô Video URL / Thumbnail rồi bấm Save.<br>2. Truyền giá trị media/URL='//attacker.com/recipes'.<br>3. Kiểm tra kết quả hàm helper và phần tử DOM/validation sinh ra. |
| 7 | **Dữ liệu để kiểm thử** | surface='RecipeVideoField validation trong Modal Tạo/Sửa (MyRecipes & Admin)'; inputUrl='//attacker.com/recipes' |
| 8 | **Kết quả mong đợi** | Cả getSafeMediaUrl và getSafeInternalPath đều trả null. Tại RecipeVideoField validation trong Modal Tạo/Sửa (MyRecipes & Admin): isSupportedRecipeVideoUrl kiểm tra trước khi gọi API: hợp lệ cho phép submit, không hợp lệ chặn submit ngay tại form kèm thông báo lỗi rõ ràng. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RecipesPage.jsx, RecipeDetailPage.jsx, contentPreview.js, recipeVideo.js, safeUrl.js. |

### 311. UI-RECIPES-0311 — Feedback /recipes/:id [Guest] — Hiển thị khu vực đánh giá & form gửi bình luận dưới chân trang /recipes/501 [UI-RECIPES-0311]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 311 |
| 2 | **ID/Mã kiểm thử** | UI-RECIPES-0311 |
| 3 | **Tên kiểm thử** | Feedback /recipes/:id [Guest] — Hiển thị khu vực đánh giá & form gửi bình luận dưới chân trang /recipes/501 [UI-RECIPES-0311] |
| 4 | **Mô tả kiểm thử** | Kiểm thử khu vực đánh giá công thức với vai trò Guest: Hiển thị khu vực đánh giá & form gửi bình luận dưới chân trang /recipes/501. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Mở /recipes/:id với vai trò Guest (isAuthenticated=False).<br>2. Thực hiện thao tác: Hiển thị khu vực đánh giá & form gửi bình luận dưới chân trang /recipes/501.<br>3. Xác minh danh sách bình luận, form state, network calls và DOM. |
| 7 | **Dữ liệu để kiểm thử** | actor=Guest; isAuthenticated=False; recipeId=501; 3 bình luận mẫu |
| 8 | **Kết quả mong đợi** | Hiển thị danh sách 3 bình luận công khai; với Guest chưa đăng nhập, hiển thị hướng dẫn/ô thông tin khách hoặc nhắc đăng nhập theo quy tắc RecipeFeedbackSection. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RecipesPage.jsx, RecipeDetailPage.jsx, contentPreview.js, recipeVideo.js, safeUrl.js. |

### 312. UI-RECIPES-0312 — Feedback /recipes/:id [Member active] — Hiển thị khu vực đánh giá & form gửi bình luận dưới chân trang /recipes/501 [UI-RECIPES-0312]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 312 |
| 2 | **ID/Mã kiểm thử** | UI-RECIPES-0312 |
| 3 | **Tên kiểm thử** | Feedback /recipes/:id [Member active] — Hiển thị khu vực đánh giá & form gửi bình luận dưới chân trang /recipes/501 [UI-RECIPES-0312] |
| 4 | **Mô tả kiểm thử** | Kiểm thử khu vực đánh giá công thức với vai trò Member active: Hiển thị khu vực đánh giá & form gửi bình luận dưới chân trang /recipes/501. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Mở /recipes/:id với vai trò Member active (isAuthenticated=True).<br>2. Thực hiện thao tác: Hiển thị khu vực đánh giá & form gửi bình luận dưới chân trang /recipes/501.<br>3. Xác minh danh sách bình luận, form state, network calls và DOM. |
| 7 | **Dữ liệu để kiểm thử** | actor=Member active; isAuthenticated=True; recipeId=501; 3 bình luận mẫu |
| 8 | **Kết quả mong đợi** | Hiển thị 3 bình luận kèm form đánh giá đã gắn sẵn phiên đăng nhập của Member active. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RecipesPage.jsx, RecipeDetailPage.jsx, contentPreview.js, recipeVideo.js, safeUrl.js. |

### 313. UI-RECIPES-0313 — Feedback /recipes/:id [Member expired] — Hiển thị khu vực đánh giá & form gửi bình luận dưới chân trang /recipes/501 [UI-RECIPES-0313]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 313 |
| 2 | **ID/Mã kiểm thử** | UI-RECIPES-0313 |
| 3 | **Tên kiểm thử** | Feedback /recipes/:id [Member expired] — Hiển thị khu vực đánh giá & form gửi bình luận dưới chân trang /recipes/501 [UI-RECIPES-0313] |
| 4 | **Mô tả kiểm thử** | Kiểm thử khu vực đánh giá công thức với vai trò Member expired: Hiển thị khu vực đánh giá & form gửi bình luận dưới chân trang /recipes/501. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Mở /recipes/:id với vai trò Member expired (isAuthenticated=True).<br>2. Thực hiện thao tác: Hiển thị khu vực đánh giá & form gửi bình luận dưới chân trang /recipes/501.<br>3. Xác minh danh sách bình luận, form state, network calls và DOM. |
| 7 | **Dữ liệu để kiểm thử** | actor=Member expired; isAuthenticated=True; recipeId=501; 3 bình luận mẫu |
| 8 | **Kết quả mong đợi** | Hiển thị 3 bình luận kèm form đánh giá đã gắn sẵn phiên đăng nhập của Member expired. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RecipesPage.jsx, RecipeDetailPage.jsx, contentPreview.js, recipeVideo.js, safeUrl.js. |

### 314. UI-RECIPES-0314 — Feedback /recipes/:id [Chef] — Hiển thị khu vực đánh giá & form gửi bình luận dưới chân trang /recipes/501 [UI-RECIPES-0314]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 314 |
| 2 | **ID/Mã kiểm thử** | UI-RECIPES-0314 |
| 3 | **Tên kiểm thử** | Feedback /recipes/:id [Chef] — Hiển thị khu vực đánh giá & form gửi bình luận dưới chân trang /recipes/501 [UI-RECIPES-0314] |
| 4 | **Mô tả kiểm thử** | Kiểm thử khu vực đánh giá công thức với vai trò Chef: Hiển thị khu vực đánh giá & form gửi bình luận dưới chân trang /recipes/501. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Mở /recipes/:id với vai trò Chef (isAuthenticated=True).<br>2. Thực hiện thao tác: Hiển thị khu vực đánh giá & form gửi bình luận dưới chân trang /recipes/501.<br>3. Xác minh danh sách bình luận, form state, network calls và DOM. |
| 7 | **Dữ liệu để kiểm thử** | actor=Chef; isAuthenticated=True; recipeId=501; 3 bình luận mẫu |
| 8 | **Kết quả mong đợi** | Hiển thị 3 bình luận kèm form đánh giá đã gắn sẵn phiên đăng nhập của Chef. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RecipesPage.jsx, RecipeDetailPage.jsx, contentPreview.js, recipeVideo.js, safeUrl.js. |

### 315. UI-RECIPES-0315 — Feedback /recipes/:id [Admin] — Hiển thị khu vực đánh giá & form gửi bình luận dưới chân trang /recipes/501 [UI-RECIPES-0315]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 315 |
| 2 | **ID/Mã kiểm thử** | UI-RECIPES-0315 |
| 3 | **Tên kiểm thử** | Feedback /recipes/:id [Admin] — Hiển thị khu vực đánh giá & form gửi bình luận dưới chân trang /recipes/501 [UI-RECIPES-0315] |
| 4 | **Mô tả kiểm thử** | Kiểm thử khu vực đánh giá công thức với vai trò Admin: Hiển thị khu vực đánh giá & form gửi bình luận dưới chân trang /recipes/501. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Mở /recipes/:id với vai trò Admin (isAuthenticated=True).<br>2. Thực hiện thao tác: Hiển thị khu vực đánh giá & form gửi bình luận dưới chân trang /recipes/501.<br>3. Xác minh danh sách bình luận, form state, network calls và DOM. |
| 7 | **Dữ liệu để kiểm thử** | actor=Admin; isAuthenticated=True; recipeId=501; 3 bình luận mẫu |
| 8 | **Kết quả mong đợi** | Hiển thị 3 bình luận kèm form đánh giá đã gắn sẵn phiên đăng nhập của Admin. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RecipesPage.jsx, RecipeDetailPage.jsx, contentPreview.js, recipeVideo.js, safeUrl.js. |

### 316. UI-RECIPES-0316 — Feedback /recipes/:id [Guest] — Thực hiện gửi đánh giá 5 sao kèm nhận xét hợp lệ cho món ăn [UI-RECIPES-0316]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 316 |
| 2 | **ID/Mã kiểm thử** | UI-RECIPES-0316 |
| 3 | **Tên kiểm thử** | Feedback /recipes/:id [Guest] — Thực hiện gửi đánh giá 5 sao kèm nhận xét hợp lệ cho món ăn [UI-RECIPES-0316] |
| 4 | **Mô tả kiểm thử** | Kiểm thử khu vực đánh giá công thức với vai trò Guest: Thực hiện gửi đánh giá 5 sao kèm nhận xét hợp lệ cho món ăn. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Mở /recipes/:id với vai trò Guest (isAuthenticated=False).<br>2. Thực hiện thao tác: Thực hiện gửi đánh giá 5 sao kèm nhận xét hợp lệ cho món ăn.<br>3. Xác minh danh sách bình luận, form state, network calls và DOM. |
| 7 | **Dữ liệu để kiểm thử** | actor=Guest; isAuthenticated=False; rating=5; comment='Hương vị nấm truffle cân bằng xuất sắc!' |
| 8 | **Kết quả mong đợi** | Nếu Guest gửi hợp lệ (hoặc bị yêu cầu đăng nhập theo contract form): không tạo bản ghi mạo danh thành viên; email khách không bị lộ lại trên danh sách công khai. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RecipesPage.jsx, RecipeDetailPage.jsx, contentPreview.js, recipeVideo.js, safeUrl.js. |

### 317. UI-RECIPES-0317 — Feedback /recipes/:id [Member active] — Thực hiện gửi đánh giá 5 sao kèm nhận xét hợp lệ cho món ăn [UI-RECIPES-0317]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 317 |
| 2 | **ID/Mã kiểm thử** | UI-RECIPES-0317 |
| 3 | **Tên kiểm thử** | Feedback /recipes/:id [Member active] — Thực hiện gửi đánh giá 5 sao kèm nhận xét hợp lệ cho món ăn [UI-RECIPES-0317] |
| 4 | **Mô tả kiểm thử** | Kiểm thử khu vực đánh giá công thức với vai trò Member active: Thực hiện gửi đánh giá 5 sao kèm nhận xét hợp lệ cho món ăn. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Mở /recipes/:id với vai trò Member active (isAuthenticated=True).<br>2. Thực hiện thao tác: Thực hiện gửi đánh giá 5 sao kèm nhận xét hợp lệ cho món ăn.<br>3. Xác minh danh sách bình luận, form state, network calls và DOM. |
| 7 | **Dữ liệu để kiểm thử** | actor=Member active; isAuthenticated=True; rating=5; comment='Hương vị nấm truffle cân bằng xuất sắc!' |
| 8 | **Kết quả mong đợi** | Gửi POST /api/feedbacks kèm Bearer JWT của Member active -> 201 Created; gọi onPosted() tải lại danh sách xuất hiện ngay bình luận mới. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RecipesPage.jsx, RecipeDetailPage.jsx, contentPreview.js, recipeVideo.js, safeUrl.js. |

### 318. UI-RECIPES-0318 — Feedback /recipes/:id [Member expired] — Thực hiện gửi đánh giá 5 sao kèm nhận xét hợp lệ cho món ăn [UI-RECIPES-0318]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 318 |
| 2 | **ID/Mã kiểm thử** | UI-RECIPES-0318 |
| 3 | **Tên kiểm thử** | Feedback /recipes/:id [Member expired] — Thực hiện gửi đánh giá 5 sao kèm nhận xét hợp lệ cho món ăn [UI-RECIPES-0318] |
| 4 | **Mô tả kiểm thử** | Kiểm thử khu vực đánh giá công thức với vai trò Member expired: Thực hiện gửi đánh giá 5 sao kèm nhận xét hợp lệ cho món ăn. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Mở /recipes/:id với vai trò Member expired (isAuthenticated=True).<br>2. Thực hiện thao tác: Thực hiện gửi đánh giá 5 sao kèm nhận xét hợp lệ cho món ăn.<br>3. Xác minh danh sách bình luận, form state, network calls và DOM. |
| 7 | **Dữ liệu để kiểm thử** | actor=Member expired; isAuthenticated=True; rating=5; comment='Hương vị nấm truffle cân bằng xuất sắc!' |
| 8 | **Kết quả mong đợi** | Gửi POST /api/feedbacks kèm Bearer JWT của Member expired -> 201 Created; gọi onPosted() tải lại danh sách xuất hiện ngay bình luận mới. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RecipesPage.jsx, RecipeDetailPage.jsx, contentPreview.js, recipeVideo.js, safeUrl.js. |

### 319. UI-RECIPES-0319 — Feedback /recipes/:id [Chef] — Thực hiện gửi đánh giá 5 sao kèm nhận xét hợp lệ cho món ăn [UI-RECIPES-0319]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 319 |
| 2 | **ID/Mã kiểm thử** | UI-RECIPES-0319 |
| 3 | **Tên kiểm thử** | Feedback /recipes/:id [Chef] — Thực hiện gửi đánh giá 5 sao kèm nhận xét hợp lệ cho món ăn [UI-RECIPES-0319] |
| 4 | **Mô tả kiểm thử** | Kiểm thử khu vực đánh giá công thức với vai trò Chef: Thực hiện gửi đánh giá 5 sao kèm nhận xét hợp lệ cho món ăn. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Mở /recipes/:id với vai trò Chef (isAuthenticated=True).<br>2. Thực hiện thao tác: Thực hiện gửi đánh giá 5 sao kèm nhận xét hợp lệ cho món ăn.<br>3. Xác minh danh sách bình luận, form state, network calls và DOM. |
| 7 | **Dữ liệu để kiểm thử** | actor=Chef; isAuthenticated=True; rating=5; comment='Hương vị nấm truffle cân bằng xuất sắc!' |
| 8 | **Kết quả mong đợi** | Gửi POST /api/feedbacks kèm Bearer JWT của Chef -> 201 Created; gọi onPosted() tải lại danh sách xuất hiện ngay bình luận mới. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RecipesPage.jsx, RecipeDetailPage.jsx, contentPreview.js, recipeVideo.js, safeUrl.js. |

### 320. UI-RECIPES-0320 — Feedback /recipes/:id [Admin] — Thực hiện gửi đánh giá 5 sao kèm nhận xét hợp lệ cho món ăn [UI-RECIPES-0320]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 320 |
| 2 | **ID/Mã kiểm thử** | UI-RECIPES-0320 |
| 3 | **Tên kiểm thử** | Feedback /recipes/:id [Admin] — Thực hiện gửi đánh giá 5 sao kèm nhận xét hợp lệ cho món ăn [UI-RECIPES-0320] |
| 4 | **Mô tả kiểm thử** | Kiểm thử khu vực đánh giá công thức với vai trò Admin: Thực hiện gửi đánh giá 5 sao kèm nhận xét hợp lệ cho món ăn. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Mở /recipes/:id với vai trò Admin (isAuthenticated=True).<br>2. Thực hiện thao tác: Thực hiện gửi đánh giá 5 sao kèm nhận xét hợp lệ cho món ăn.<br>3. Xác minh danh sách bình luận, form state, network calls và DOM. |
| 7 | **Dữ liệu để kiểm thử** | actor=Admin; isAuthenticated=True; rating=5; comment='Hương vị nấm truffle cân bằng xuất sắc!' |
| 8 | **Kết quả mong đợi** | Gửi POST /api/feedbacks kèm Bearer JWT của Admin -> 201 Created; gọi onPosted() tải lại danh sách xuất hiện ngay bình luận mới. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RecipesPage.jsx, RecipeDetailPage.jsx, contentPreview.js, recipeVideo.js, safeUrl.js. |

### 321. UI-RECIPES-0321 — Feedback /recipes/:id [Guest] — Chặn gửi nhận xét rỗng hoặc chỉ toàn khoảng trắng ('   ') [UI-RECIPES-0321]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 321 |
| 2 | **ID/Mã kiểm thử** | UI-RECIPES-0321 |
| 3 | **Tên kiểm thử** | Feedback /recipes/:id [Guest] — Chặn gửi nhận xét rỗng hoặc chỉ toàn khoảng trắng ('   ') [UI-RECIPES-0321] |
| 4 | **Mô tả kiểm thử** | Kiểm thử khu vực đánh giá công thức với vai trò Guest: Chặn gửi nhận xét rỗng hoặc chỉ toàn khoảng trắng ('   '). |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Mở /recipes/:id với vai trò Guest (isAuthenticated=False).<br>2. Thực hiện thao tác: Chặn gửi nhận xét rỗng hoặc chỉ toàn khoảng trắng ('   ').<br>3. Xác minh danh sách bình luận, form state, network calls và DOM. |
| 7 | **Dữ liệu để kiểm thử** | actor=Guest; isAuthenticated=False; comment='   ' |
| 8 | **Kết quả mong đợi** | Trên phiên Guest, validation phía client chặn submit ngay lập tức, báo lỗi trường nhận xét và không bắn POST /api/feedbacks. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RecipesPage.jsx, RecipeDetailPage.jsx, contentPreview.js, recipeVideo.js, safeUrl.js. |

### 322. UI-RECIPES-0322 — Feedback /recipes/:id [Member active] — Chặn gửi nhận xét rỗng hoặc chỉ toàn khoảng trắng ('   ') [UI-RECIPES-0322]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 322 |
| 2 | **ID/Mã kiểm thử** | UI-RECIPES-0322 |
| 3 | **Tên kiểm thử** | Feedback /recipes/:id [Member active] — Chặn gửi nhận xét rỗng hoặc chỉ toàn khoảng trắng ('   ') [UI-RECIPES-0322] |
| 4 | **Mô tả kiểm thử** | Kiểm thử khu vực đánh giá công thức với vai trò Member active: Chặn gửi nhận xét rỗng hoặc chỉ toàn khoảng trắng ('   '). |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Mở /recipes/:id với vai trò Member active (isAuthenticated=True).<br>2. Thực hiện thao tác: Chặn gửi nhận xét rỗng hoặc chỉ toàn khoảng trắng ('   ').<br>3. Xác minh danh sách bình luận, form state, network calls và DOM. |
| 7 | **Dữ liệu để kiểm thử** | actor=Member active; isAuthenticated=True; comment='   ' |
| 8 | **Kết quả mong đợi** | Trên phiên Member active, validation phía client chặn submit ngay lập tức, báo lỗi trường nhận xét và không bắn POST /api/feedbacks. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RecipesPage.jsx, RecipeDetailPage.jsx, contentPreview.js, recipeVideo.js, safeUrl.js. |

### 323. UI-RECIPES-0323 — Feedback /recipes/:id [Member expired] — Chặn gửi nhận xét rỗng hoặc chỉ toàn khoảng trắng ('   ') [UI-RECIPES-0323]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 323 |
| 2 | **ID/Mã kiểm thử** | UI-RECIPES-0323 |
| 3 | **Tên kiểm thử** | Feedback /recipes/:id [Member expired] — Chặn gửi nhận xét rỗng hoặc chỉ toàn khoảng trắng ('   ') [UI-RECIPES-0323] |
| 4 | **Mô tả kiểm thử** | Kiểm thử khu vực đánh giá công thức với vai trò Member expired: Chặn gửi nhận xét rỗng hoặc chỉ toàn khoảng trắng ('   '). |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Mở /recipes/:id với vai trò Member expired (isAuthenticated=True).<br>2. Thực hiện thao tác: Chặn gửi nhận xét rỗng hoặc chỉ toàn khoảng trắng ('   ').<br>3. Xác minh danh sách bình luận, form state, network calls và DOM. |
| 7 | **Dữ liệu để kiểm thử** | actor=Member expired; isAuthenticated=True; comment='   ' |
| 8 | **Kết quả mong đợi** | Trên phiên Member expired, validation phía client chặn submit ngay lập tức, báo lỗi trường nhận xét và không bắn POST /api/feedbacks. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RecipesPage.jsx, RecipeDetailPage.jsx, contentPreview.js, recipeVideo.js, safeUrl.js. |

### 324. UI-RECIPES-0324 — Feedback /recipes/:id [Chef] — Chặn gửi nhận xét rỗng hoặc chỉ toàn khoảng trắng ('   ') [UI-RECIPES-0324]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 324 |
| 2 | **ID/Mã kiểm thử** | UI-RECIPES-0324 |
| 3 | **Tên kiểm thử** | Feedback /recipes/:id [Chef] — Chặn gửi nhận xét rỗng hoặc chỉ toàn khoảng trắng ('   ') [UI-RECIPES-0324] |
| 4 | **Mô tả kiểm thử** | Kiểm thử khu vực đánh giá công thức với vai trò Chef: Chặn gửi nhận xét rỗng hoặc chỉ toàn khoảng trắng ('   '). |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Mở /recipes/:id với vai trò Chef (isAuthenticated=True).<br>2. Thực hiện thao tác: Chặn gửi nhận xét rỗng hoặc chỉ toàn khoảng trắng ('   ').<br>3. Xác minh danh sách bình luận, form state, network calls và DOM. |
| 7 | **Dữ liệu để kiểm thử** | actor=Chef; isAuthenticated=True; comment='   ' |
| 8 | **Kết quả mong đợi** | Trên phiên Chef, validation phía client chặn submit ngay lập tức, báo lỗi trường nhận xét và không bắn POST /api/feedbacks. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RecipesPage.jsx, RecipeDetailPage.jsx, contentPreview.js, recipeVideo.js, safeUrl.js. |

### 325. UI-RECIPES-0325 — Feedback /recipes/:id [Admin] — Chặn gửi nhận xét rỗng hoặc chỉ toàn khoảng trắng ('   ') [UI-RECIPES-0325]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 325 |
| 2 | **ID/Mã kiểm thử** | UI-RECIPES-0325 |
| 3 | **Tên kiểm thử** | Feedback /recipes/:id [Admin] — Chặn gửi nhận xét rỗng hoặc chỉ toàn khoảng trắng ('   ') [UI-RECIPES-0325] |
| 4 | **Mô tả kiểm thử** | Kiểm thử khu vực đánh giá công thức với vai trò Admin: Chặn gửi nhận xét rỗng hoặc chỉ toàn khoảng trắng ('   '). |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Mở /recipes/:id với vai trò Admin (isAuthenticated=True).<br>2. Thực hiện thao tác: Chặn gửi nhận xét rỗng hoặc chỉ toàn khoảng trắng ('   ').<br>3. Xác minh danh sách bình luận, form state, network calls và DOM. |
| 7 | **Dữ liệu để kiểm thử** | actor=Admin; isAuthenticated=True; comment='   ' |
| 8 | **Kết quả mong đợi** | Trên phiên Admin, validation phía client chặn submit ngay lập tức, báo lỗi trường nhận xét và không bắn POST /api/feedbacks. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RecipesPage.jsx, RecipeDetailPage.jsx, contentPreview.js, recipeVideo.js, safeUrl.js. |

### 326. UI-RECIPES-0326 — Feedback /recipes/:id [Guest] — Hiển thị bình luận có chứa chuỗi XSS sentinel (<script>alert(1)</script>) [UI-RECIPES-0326]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 326 |
| 2 | **ID/Mã kiểm thử** | UI-RECIPES-0326 |
| 3 | **Tên kiểm thử** | Feedback /recipes/:id [Guest] — Hiển thị bình luận có chứa chuỗi XSS sentinel (<script>alert(1)</script>) [UI-RECIPES-0326] |
| 4 | **Mô tả kiểm thử** | Kiểm thử khu vực đánh giá công thức với vai trò Guest: Hiển thị bình luận có chứa chuỗi XSS sentinel (<script>alert(1)</script>). |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Mở /recipes/:id với vai trò Guest (isAuthenticated=False).<br>2. Thực hiện thao tác: Hiển thị bình luận có chứa chuỗi XSS sentinel (<script>alert(1)</script>).<br>3. Xác minh danh sách bình luận, form state, network calls và DOM. |
| 7 | **Dữ liệu để kiểm thử** | actor=Guest; isAuthenticated=False; feedback.comment='<script>alert(1)</script> Rất ngon!' |
| 8 | **Kết quả mong đợi** | Khi Guest xem danh sách đánh giá, chuỗi script được React escape thành văn bản thuần, tuyệt đối không thực thi mã. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RecipesPage.jsx, RecipeDetailPage.jsx, contentPreview.js, recipeVideo.js, safeUrl.js. |

### 327. UI-RECIPES-0327 — Feedback /recipes/:id [Member active] — Hiển thị bình luận có chứa chuỗi XSS sentinel (<script>alert(1)</script>) [UI-RECIPES-0327]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 327 |
| 2 | **ID/Mã kiểm thử** | UI-RECIPES-0327 |
| 3 | **Tên kiểm thử** | Feedback /recipes/:id [Member active] — Hiển thị bình luận có chứa chuỗi XSS sentinel (<script>alert(1)</script>) [UI-RECIPES-0327] |
| 4 | **Mô tả kiểm thử** | Kiểm thử khu vực đánh giá công thức với vai trò Member active: Hiển thị bình luận có chứa chuỗi XSS sentinel (<script>alert(1)</script>). |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Mở /recipes/:id với vai trò Member active (isAuthenticated=True).<br>2. Thực hiện thao tác: Hiển thị bình luận có chứa chuỗi XSS sentinel (<script>alert(1)</script>).<br>3. Xác minh danh sách bình luận, form state, network calls và DOM. |
| 7 | **Dữ liệu để kiểm thử** | actor=Member active; isAuthenticated=True; feedback.comment='<script>alert(1)</script> Rất ngon!' |
| 8 | **Kết quả mong đợi** | Khi Member active xem danh sách đánh giá, chuỗi script được React escape thành văn bản thuần, tuyệt đối không thực thi mã. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RecipesPage.jsx, RecipeDetailPage.jsx, contentPreview.js, recipeVideo.js, safeUrl.js. |

### 328. UI-RECIPES-0328 — Feedback /recipes/:id [Member expired] — Hiển thị bình luận có chứa chuỗi XSS sentinel (<script>alert(1)</script>) [UI-RECIPES-0328]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 328 |
| 2 | **ID/Mã kiểm thử** | UI-RECIPES-0328 |
| 3 | **Tên kiểm thử** | Feedback /recipes/:id [Member expired] — Hiển thị bình luận có chứa chuỗi XSS sentinel (<script>alert(1)</script>) [UI-RECIPES-0328] |
| 4 | **Mô tả kiểm thử** | Kiểm thử khu vực đánh giá công thức với vai trò Member expired: Hiển thị bình luận có chứa chuỗi XSS sentinel (<script>alert(1)</script>). |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Mở /recipes/:id với vai trò Member expired (isAuthenticated=True).<br>2. Thực hiện thao tác: Hiển thị bình luận có chứa chuỗi XSS sentinel (<script>alert(1)</script>).<br>3. Xác minh danh sách bình luận, form state, network calls và DOM. |
| 7 | **Dữ liệu để kiểm thử** | actor=Member expired; isAuthenticated=True; feedback.comment='<script>alert(1)</script> Rất ngon!' |
| 8 | **Kết quả mong đợi** | Khi Member expired xem danh sách đánh giá, chuỗi script được React escape thành văn bản thuần, tuyệt đối không thực thi mã. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RecipesPage.jsx, RecipeDetailPage.jsx, contentPreview.js, recipeVideo.js, safeUrl.js. |

### 329. UI-RECIPES-0329 — Feedback /recipes/:id [Chef] — Hiển thị bình luận có chứa chuỗi XSS sentinel (<script>alert(1)</script>) [UI-RECIPES-0329]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 329 |
| 2 | **ID/Mã kiểm thử** | UI-RECIPES-0329 |
| 3 | **Tên kiểm thử** | Feedback /recipes/:id [Chef] — Hiển thị bình luận có chứa chuỗi XSS sentinel (<script>alert(1)</script>) [UI-RECIPES-0329] |
| 4 | **Mô tả kiểm thử** | Kiểm thử khu vực đánh giá công thức với vai trò Chef: Hiển thị bình luận có chứa chuỗi XSS sentinel (<script>alert(1)</script>). |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Mở /recipes/:id với vai trò Chef (isAuthenticated=True).<br>2. Thực hiện thao tác: Hiển thị bình luận có chứa chuỗi XSS sentinel (<script>alert(1)</script>).<br>3. Xác minh danh sách bình luận, form state, network calls và DOM. |
| 7 | **Dữ liệu để kiểm thử** | actor=Chef; isAuthenticated=True; feedback.comment='<script>alert(1)</script> Rất ngon!' |
| 8 | **Kết quả mong đợi** | Khi Chef xem danh sách đánh giá, chuỗi script được React escape thành văn bản thuần, tuyệt đối không thực thi mã. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RecipesPage.jsx, RecipeDetailPage.jsx, contentPreview.js, recipeVideo.js, safeUrl.js. |

### 330. UI-RECIPES-0330 — Feedback /recipes/:id [Admin] — Hiển thị bình luận có chứa chuỗi XSS sentinel (<script>alert(1)</script>) [UI-RECIPES-0330]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 330 |
| 2 | **ID/Mã kiểm thử** | UI-RECIPES-0330 |
| 3 | **Tên kiểm thử** | Feedback /recipes/:id [Admin] — Hiển thị bình luận có chứa chuỗi XSS sentinel (<script>alert(1)</script>) [UI-RECIPES-0330] |
| 4 | **Mô tả kiểm thử** | Kiểm thử khu vực đánh giá công thức với vai trò Admin: Hiển thị bình luận có chứa chuỗi XSS sentinel (<script>alert(1)</script>). |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Mở /recipes/:id với vai trò Admin (isAuthenticated=True).<br>2. Thực hiện thao tác: Hiển thị bình luận có chứa chuỗi XSS sentinel (<script>alert(1)</script>).<br>3. Xác minh danh sách bình luận, form state, network calls và DOM. |
| 7 | **Dữ liệu để kiểm thử** | actor=Admin; isAuthenticated=True; feedback.comment='<script>alert(1)</script> Rất ngon!' |
| 8 | **Kết quả mong đợi** | Khi Admin xem danh sách đánh giá, chuỗi script được React escape thành văn bản thuần, tuyệt đối không thực thi mã. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RecipesPage.jsx, RecipeDetailPage.jsx, contentPreview.js, recipeVideo.js, safeUrl.js. |

### 331. UI-RECIPES-0331 — Feedback /recipes/:id [Guest] — Hiển thị nhận xét dài 2.000 ký tự gồm tiếng Việt có dấu và emoji ẩm thực [UI-RECIPES-0331]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 331 |
| 2 | **ID/Mã kiểm thử** | UI-RECIPES-0331 |
| 3 | **Tên kiểm thử** | Feedback /recipes/:id [Guest] — Hiển thị nhận xét dài 2.000 ký tự gồm tiếng Việt có dấu và emoji ẩm thực [UI-RECIPES-0331] |
| 4 | **Mô tả kiểm thử** | Kiểm thử khu vực đánh giá công thức với vai trò Guest: Hiển thị nhận xét dài 2.000 ký tự gồm tiếng Việt có dấu và emoji ẩm thực. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Mở /recipes/:id với vai trò Guest (isAuthenticated=False).<br>2. Thực hiện thao tác: Hiển thị nhận xét dài 2.000 ký tự gồm tiếng Việt có dấu và emoji ẩm thực.<br>3. Xác minh danh sách bình luận, form state, network calls và DOM. |
| 7 | **Dữ liệu để kiểm thử** | actor=Guest; isAuthenticated=False; comment dài 2.000 ký tự UTF-8 + '🍜' |
| 8 | **Kết quả mong đợi** | Khung bình luận trên màn hình của Guest tự động xuống dòng (word-break), không tràn ngang và giữ nguyên dấu tiếng Việt. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RecipesPage.jsx, RecipeDetailPage.jsx, contentPreview.js, recipeVideo.js, safeUrl.js. |

### 332. UI-RECIPES-0332 — Feedback /recipes/:id [Member active] — Hiển thị nhận xét dài 2.000 ký tự gồm tiếng Việt có dấu và emoji ẩm thực [UI-RECIPES-0332]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 332 |
| 2 | **ID/Mã kiểm thử** | UI-RECIPES-0332 |
| 3 | **Tên kiểm thử** | Feedback /recipes/:id [Member active] — Hiển thị nhận xét dài 2.000 ký tự gồm tiếng Việt có dấu và emoji ẩm thực [UI-RECIPES-0332] |
| 4 | **Mô tả kiểm thử** | Kiểm thử khu vực đánh giá công thức với vai trò Member active: Hiển thị nhận xét dài 2.000 ký tự gồm tiếng Việt có dấu và emoji ẩm thực. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Mở /recipes/:id với vai trò Member active (isAuthenticated=True).<br>2. Thực hiện thao tác: Hiển thị nhận xét dài 2.000 ký tự gồm tiếng Việt có dấu và emoji ẩm thực.<br>3. Xác minh danh sách bình luận, form state, network calls và DOM. |
| 7 | **Dữ liệu để kiểm thử** | actor=Member active; isAuthenticated=True; comment dài 2.000 ký tự UTF-8 + '🍜' |
| 8 | **Kết quả mong đợi** | Khung bình luận trên màn hình của Member active tự động xuống dòng (word-break), không tràn ngang và giữ nguyên dấu tiếng Việt. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RecipesPage.jsx, RecipeDetailPage.jsx, contentPreview.js, recipeVideo.js, safeUrl.js. |

### 333. UI-RECIPES-0333 — Feedback /recipes/:id [Member expired] — Hiển thị nhận xét dài 2.000 ký tự gồm tiếng Việt có dấu và emoji ẩm thực [UI-RECIPES-0333]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 333 |
| 2 | **ID/Mã kiểm thử** | UI-RECIPES-0333 |
| 3 | **Tên kiểm thử** | Feedback /recipes/:id [Member expired] — Hiển thị nhận xét dài 2.000 ký tự gồm tiếng Việt có dấu và emoji ẩm thực [UI-RECIPES-0333] |
| 4 | **Mô tả kiểm thử** | Kiểm thử khu vực đánh giá công thức với vai trò Member expired: Hiển thị nhận xét dài 2.000 ký tự gồm tiếng Việt có dấu và emoji ẩm thực. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Mở /recipes/:id với vai trò Member expired (isAuthenticated=True).<br>2. Thực hiện thao tác: Hiển thị nhận xét dài 2.000 ký tự gồm tiếng Việt có dấu và emoji ẩm thực.<br>3. Xác minh danh sách bình luận, form state, network calls và DOM. |
| 7 | **Dữ liệu để kiểm thử** | actor=Member expired; isAuthenticated=True; comment dài 2.000 ký tự UTF-8 + '🍜' |
| 8 | **Kết quả mong đợi** | Khung bình luận trên màn hình của Member expired tự động xuống dòng (word-break), không tràn ngang và giữ nguyên dấu tiếng Việt. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RecipesPage.jsx, RecipeDetailPage.jsx, contentPreview.js, recipeVideo.js, safeUrl.js. |

### 334. UI-RECIPES-0334 — Feedback /recipes/:id [Chef] — Hiển thị nhận xét dài 2.000 ký tự gồm tiếng Việt có dấu và emoji ẩm thực [UI-RECIPES-0334]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 334 |
| 2 | **ID/Mã kiểm thử** | UI-RECIPES-0334 |
| 3 | **Tên kiểm thử** | Feedback /recipes/:id [Chef] — Hiển thị nhận xét dài 2.000 ký tự gồm tiếng Việt có dấu và emoji ẩm thực [UI-RECIPES-0334] |
| 4 | **Mô tả kiểm thử** | Kiểm thử khu vực đánh giá công thức với vai trò Chef: Hiển thị nhận xét dài 2.000 ký tự gồm tiếng Việt có dấu và emoji ẩm thực. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Mở /recipes/:id với vai trò Chef (isAuthenticated=True).<br>2. Thực hiện thao tác: Hiển thị nhận xét dài 2.000 ký tự gồm tiếng Việt có dấu và emoji ẩm thực.<br>3. Xác minh danh sách bình luận, form state, network calls và DOM. |
| 7 | **Dữ liệu để kiểm thử** | actor=Chef; isAuthenticated=True; comment dài 2.000 ký tự UTF-8 + '🍜' |
| 8 | **Kết quả mong đợi** | Khung bình luận trên màn hình của Chef tự động xuống dòng (word-break), không tràn ngang và giữ nguyên dấu tiếng Việt. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RecipesPage.jsx, RecipeDetailPage.jsx, contentPreview.js, recipeVideo.js, safeUrl.js. |

### 335. UI-RECIPES-0335 — Feedback /recipes/:id [Admin] — Hiển thị nhận xét dài 2.000 ký tự gồm tiếng Việt có dấu và emoji ẩm thực [UI-RECIPES-0335]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 335 |
| 2 | **ID/Mã kiểm thử** | UI-RECIPES-0335 |
| 3 | **Tên kiểm thử** | Feedback /recipes/:id [Admin] — Hiển thị nhận xét dài 2.000 ký tự gồm tiếng Việt có dấu và emoji ẩm thực [UI-RECIPES-0335] |
| 4 | **Mô tả kiểm thử** | Kiểm thử khu vực đánh giá công thức với vai trò Admin: Hiển thị nhận xét dài 2.000 ký tự gồm tiếng Việt có dấu và emoji ẩm thực. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Mở /recipes/:id với vai trò Admin (isAuthenticated=True).<br>2. Thực hiện thao tác: Hiển thị nhận xét dài 2.000 ký tự gồm tiếng Việt có dấu và emoji ẩm thực.<br>3. Xác minh danh sách bình luận, form state, network calls và DOM. |
| 7 | **Dữ liệu để kiểm thử** | actor=Admin; isAuthenticated=True; comment dài 2.000 ký tự UTF-8 + '🍜' |
| 8 | **Kết quả mong đợi** | Khung bình luận trên màn hình của Admin tự động xuống dòng (word-break), không tràn ngang và giữ nguyên dấu tiếng Việt. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RecipesPage.jsx, RecipeDetailPage.jsx, contentPreview.js, recipeVideo.js, safeUrl.js. |

### 336. UI-RECIPES-0336 — Feedback /recipes/:id [Guest] — Suy giảm êm ái khi GET /api/feedbacks/recipe/:id trả lỗi HTTP 500 [UI-RECIPES-0336]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 336 |
| 2 | **ID/Mã kiểm thử** | UI-RECIPES-0336 |
| 3 | **Tên kiểm thử** | Feedback /recipes/:id [Guest] — Suy giảm êm ái khi GET /api/feedbacks/recipe/:id trả lỗi HTTP 500 [UI-RECIPES-0336] |
| 4 | **Mô tả kiểm thử** | Kiểm thử khu vực đánh giá công thức với vai trò Guest: Suy giảm êm ái khi GET /api/feedbacks/recipe/:id trả lỗi HTTP 500. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Mở /recipes/:id với vai trò Guest (isAuthenticated=False).<br>2. Thực hiện thao tác: Suy giảm êm ái khi GET /api/feedbacks/recipe/:id trả lỗi HTTP 500.<br>3. Xác minh danh sách bình luận, form state, network calls và DOM. |
| 7 | **Dữ liệu để kiểm thử** | actor=Guest; isAuthenticated=False; GET /recipes/501 -> 200; GET /feedbacks/recipe/501 -> 500 |
| 8 | **Kết quả mong đợi** | Lỗi tải bình luận được bắt gọn trong .catch(() => {}); Guest vẫn đọc trọn vẹn nội dung công thức 501 phía trên. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RecipesPage.jsx, RecipeDetailPage.jsx, contentPreview.js, recipeVideo.js, safeUrl.js. |

### 337. UI-RECIPES-0337 — Feedback /recipes/:id [Member active] — Suy giảm êm ái khi GET /api/feedbacks/recipe/:id trả lỗi HTTP 500 [UI-RECIPES-0337]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 337 |
| 2 | **ID/Mã kiểm thử** | UI-RECIPES-0337 |
| 3 | **Tên kiểm thử** | Feedback /recipes/:id [Member active] — Suy giảm êm ái khi GET /api/feedbacks/recipe/:id trả lỗi HTTP 500 [UI-RECIPES-0337] |
| 4 | **Mô tả kiểm thử** | Kiểm thử khu vực đánh giá công thức với vai trò Member active: Suy giảm êm ái khi GET /api/feedbacks/recipe/:id trả lỗi HTTP 500. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Mở /recipes/:id với vai trò Member active (isAuthenticated=True).<br>2. Thực hiện thao tác: Suy giảm êm ái khi GET /api/feedbacks/recipe/:id trả lỗi HTTP 500.<br>3. Xác minh danh sách bình luận, form state, network calls và DOM. |
| 7 | **Dữ liệu để kiểm thử** | actor=Member active; isAuthenticated=True; GET /recipes/501 -> 200; GET /feedbacks/recipe/501 -> 500 |
| 8 | **Kết quả mong đợi** | Lỗi tải bình luận được bắt gọn trong .catch(() => {}); Member active vẫn đọc trọn vẹn nội dung công thức 501 phía trên. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RecipesPage.jsx, RecipeDetailPage.jsx, contentPreview.js, recipeVideo.js, safeUrl.js. |

### 338. UI-RECIPES-0338 — Feedback /recipes/:id [Member expired] — Suy giảm êm ái khi GET /api/feedbacks/recipe/:id trả lỗi HTTP 500 [UI-RECIPES-0338]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 338 |
| 2 | **ID/Mã kiểm thử** | UI-RECIPES-0338 |
| 3 | **Tên kiểm thử** | Feedback /recipes/:id [Member expired] — Suy giảm êm ái khi GET /api/feedbacks/recipe/:id trả lỗi HTTP 500 [UI-RECIPES-0338] |
| 4 | **Mô tả kiểm thử** | Kiểm thử khu vực đánh giá công thức với vai trò Member expired: Suy giảm êm ái khi GET /api/feedbacks/recipe/:id trả lỗi HTTP 500. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Mở /recipes/:id với vai trò Member expired (isAuthenticated=True).<br>2. Thực hiện thao tác: Suy giảm êm ái khi GET /api/feedbacks/recipe/:id trả lỗi HTTP 500.<br>3. Xác minh danh sách bình luận, form state, network calls và DOM. |
| 7 | **Dữ liệu để kiểm thử** | actor=Member expired; isAuthenticated=True; GET /recipes/501 -> 200; GET /feedbacks/recipe/501 -> 500 |
| 8 | **Kết quả mong đợi** | Lỗi tải bình luận được bắt gọn trong .catch(() => {}); Member expired vẫn đọc trọn vẹn nội dung công thức 501 phía trên. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RecipesPage.jsx, RecipeDetailPage.jsx, contentPreview.js, recipeVideo.js, safeUrl.js. |

### 339. UI-RECIPES-0339 — Feedback /recipes/:id [Chef] — Suy giảm êm ái khi GET /api/feedbacks/recipe/:id trả lỗi HTTP 500 [UI-RECIPES-0339]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 339 |
| 2 | **ID/Mã kiểm thử** | UI-RECIPES-0339 |
| 3 | **Tên kiểm thử** | Feedback /recipes/:id [Chef] — Suy giảm êm ái khi GET /api/feedbacks/recipe/:id trả lỗi HTTP 500 [UI-RECIPES-0339] |
| 4 | **Mô tả kiểm thử** | Kiểm thử khu vực đánh giá công thức với vai trò Chef: Suy giảm êm ái khi GET /api/feedbacks/recipe/:id trả lỗi HTTP 500. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Mở /recipes/:id với vai trò Chef (isAuthenticated=True).<br>2. Thực hiện thao tác: Suy giảm êm ái khi GET /api/feedbacks/recipe/:id trả lỗi HTTP 500.<br>3. Xác minh danh sách bình luận, form state, network calls và DOM. |
| 7 | **Dữ liệu để kiểm thử** | actor=Chef; isAuthenticated=True; GET /recipes/501 -> 200; GET /feedbacks/recipe/501 -> 500 |
| 8 | **Kết quả mong đợi** | Lỗi tải bình luận được bắt gọn trong .catch(() => {}); Chef vẫn đọc trọn vẹn nội dung công thức 501 phía trên. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RecipesPage.jsx, RecipeDetailPage.jsx, contentPreview.js, recipeVideo.js, safeUrl.js. |

### 340. UI-RECIPES-0340 — Feedback /recipes/:id [Admin] — Suy giảm êm ái khi GET /api/feedbacks/recipe/:id trả lỗi HTTP 500 [UI-RECIPES-0340]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 340 |
| 2 | **ID/Mã kiểm thử** | UI-RECIPES-0340 |
| 3 | **Tên kiểm thử** | Feedback /recipes/:id [Admin] — Suy giảm êm ái khi GET /api/feedbacks/recipe/:id trả lỗi HTTP 500 [UI-RECIPES-0340] |
| 4 | **Mô tả kiểm thử** | Kiểm thử khu vực đánh giá công thức với vai trò Admin: Suy giảm êm ái khi GET /api/feedbacks/recipe/:id trả lỗi HTTP 500. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Mở /recipes/:id với vai trò Admin (isAuthenticated=True).<br>2. Thực hiện thao tác: Suy giảm êm ái khi GET /api/feedbacks/recipe/:id trả lỗi HTTP 500.<br>3. Xác minh danh sách bình luận, form state, network calls và DOM. |
| 7 | **Dữ liệu để kiểm thử** | actor=Admin; isAuthenticated=True; GET /recipes/501 -> 200; GET /feedbacks/recipe/501 -> 500 |
| 8 | **Kết quả mong đợi** | Lỗi tải bình luận được bắt gọn trong .catch(() => {}); Admin vẫn đọc trọn vẹn nội dung công thức 501 phía trên. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RecipesPage.jsx, RecipeDetailPage.jsx, contentPreview.js, recipeVideo.js, safeUrl.js. |

### 341. UI-RECIPES-0341 — Feedback /recipes/:id [Guest] — Xử lý lỗi HTTP 400 / 500 khi gửi POST /api/feedbacks thất bại [UI-RECIPES-0341]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 341 |
| 2 | **ID/Mã kiểm thử** | UI-RECIPES-0341 |
| 3 | **Tên kiểm thử** | Feedback /recipes/:id [Guest] — Xử lý lỗi HTTP 400 / 500 khi gửi POST /api/feedbacks thất bại [UI-RECIPES-0341] |
| 4 | **Mô tả kiểm thử** | Kiểm thử khu vực đánh giá công thức với vai trò Guest: Xử lý lỗi HTTP 400 / 500 khi gửi POST /api/feedbacks thất bại. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Mở /recipes/:id với vai trò Guest (isAuthenticated=False).<br>2. Thực hiện thao tác: Xử lý lỗi HTTP 400 / 500 khi gửi POST /api/feedbacks thất bại.<br>3. Xác minh danh sách bình luận, form state, network calls và DOM. |
| 7 | **Dữ liệu để kiểm thử** | actor=Guest; isAuthenticated=False; POST /api/feedbacks -> HTTP 500 |
| 8 | **Kết quả mong đợi** | Guest nhận thông báo lỗi/yêu cầu xác thực an toàn mà không crash trang. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RecipesPage.jsx, RecipeDetailPage.jsx, contentPreview.js, recipeVideo.js, safeUrl.js. |

### 342. UI-RECIPES-0342 — Feedback /recipes/:id [Member active] — Xử lý lỗi HTTP 400 / 500 khi gửi POST /api/feedbacks thất bại [UI-RECIPES-0342]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 342 |
| 2 | **ID/Mã kiểm thử** | UI-RECIPES-0342 |
| 3 | **Tên kiểm thử** | Feedback /recipes/:id [Member active] — Xử lý lỗi HTTP 400 / 500 khi gửi POST /api/feedbacks thất bại [UI-RECIPES-0342] |
| 4 | **Mô tả kiểm thử** | Kiểm thử khu vực đánh giá công thức với vai trò Member active: Xử lý lỗi HTTP 400 / 500 khi gửi POST /api/feedbacks thất bại. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Mở /recipes/:id với vai trò Member active (isAuthenticated=True).<br>2. Thực hiện thao tác: Xử lý lỗi HTTP 400 / 500 khi gửi POST /api/feedbacks thất bại.<br>3. Xác minh danh sách bình luận, form state, network calls và DOM. |
| 7 | **Dữ liệu để kiểm thử** | actor=Member active; isAuthenticated=True; POST /api/feedbacks -> HTTP 500 |
| 8 | **Kết quả mong đợi** | Hiển thị thông báo lỗi gửi đánh giá cho Member active, mở khóa lại nút Submit và giữ nguyên đoạn nhận xét người dùng đã gõ để thử lại. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RecipesPage.jsx, RecipeDetailPage.jsx, contentPreview.js, recipeVideo.js, safeUrl.js. |

### 343. UI-RECIPES-0343 — Feedback /recipes/:id [Member expired] — Xử lý lỗi HTTP 400 / 500 khi gửi POST /api/feedbacks thất bại [UI-RECIPES-0343]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 343 |
| 2 | **ID/Mã kiểm thử** | UI-RECIPES-0343 |
| 3 | **Tên kiểm thử** | Feedback /recipes/:id [Member expired] — Xử lý lỗi HTTP 400 / 500 khi gửi POST /api/feedbacks thất bại [UI-RECIPES-0343] |
| 4 | **Mô tả kiểm thử** | Kiểm thử khu vực đánh giá công thức với vai trò Member expired: Xử lý lỗi HTTP 400 / 500 khi gửi POST /api/feedbacks thất bại. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Mở /recipes/:id với vai trò Member expired (isAuthenticated=True).<br>2. Thực hiện thao tác: Xử lý lỗi HTTP 400 / 500 khi gửi POST /api/feedbacks thất bại.<br>3. Xác minh danh sách bình luận, form state, network calls và DOM. |
| 7 | **Dữ liệu để kiểm thử** | actor=Member expired; isAuthenticated=True; POST /api/feedbacks -> HTTP 500 |
| 8 | **Kết quả mong đợi** | Hiển thị thông báo lỗi gửi đánh giá cho Member expired, mở khóa lại nút Submit và giữ nguyên đoạn nhận xét người dùng đã gõ để thử lại. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RecipesPage.jsx, RecipeDetailPage.jsx, contentPreview.js, recipeVideo.js, safeUrl.js. |

### 344. UI-RECIPES-0344 — Feedback /recipes/:id [Chef] — Xử lý lỗi HTTP 400 / 500 khi gửi POST /api/feedbacks thất bại [UI-RECIPES-0344]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 344 |
| 2 | **ID/Mã kiểm thử** | UI-RECIPES-0344 |
| 3 | **Tên kiểm thử** | Feedback /recipes/:id [Chef] — Xử lý lỗi HTTP 400 / 500 khi gửi POST /api/feedbacks thất bại [UI-RECIPES-0344] |
| 4 | **Mô tả kiểm thử** | Kiểm thử khu vực đánh giá công thức với vai trò Chef: Xử lý lỗi HTTP 400 / 500 khi gửi POST /api/feedbacks thất bại. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Mở /recipes/:id với vai trò Chef (isAuthenticated=True).<br>2. Thực hiện thao tác: Xử lý lỗi HTTP 400 / 500 khi gửi POST /api/feedbacks thất bại.<br>3. Xác minh danh sách bình luận, form state, network calls và DOM. |
| 7 | **Dữ liệu để kiểm thử** | actor=Chef; isAuthenticated=True; POST /api/feedbacks -> HTTP 500 |
| 8 | **Kết quả mong đợi** | Hiển thị thông báo lỗi gửi đánh giá cho Chef, mở khóa lại nút Submit và giữ nguyên đoạn nhận xét người dùng đã gõ để thử lại. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RecipesPage.jsx, RecipeDetailPage.jsx, contentPreview.js, recipeVideo.js, safeUrl.js. |

### 345. UI-RECIPES-0345 — Feedback /recipes/:id [Admin] — Xử lý lỗi HTTP 400 / 500 khi gửi POST /api/feedbacks thất bại [UI-RECIPES-0345]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 345 |
| 2 | **ID/Mã kiểm thử** | UI-RECIPES-0345 |
| 3 | **Tên kiểm thử** | Feedback /recipes/:id [Admin] — Xử lý lỗi HTTP 400 / 500 khi gửi POST /api/feedbacks thất bại [UI-RECIPES-0345] |
| 4 | **Mô tả kiểm thử** | Kiểm thử khu vực đánh giá công thức với vai trò Admin: Xử lý lỗi HTTP 400 / 500 khi gửi POST /api/feedbacks thất bại. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Mở /recipes/:id với vai trò Admin (isAuthenticated=True).<br>2. Thực hiện thao tác: Xử lý lỗi HTTP 400 / 500 khi gửi POST /api/feedbacks thất bại.<br>3. Xác minh danh sách bình luận, form state, network calls và DOM. |
| 7 | **Dữ liệu để kiểm thử** | actor=Admin; isAuthenticated=True; POST /api/feedbacks -> HTTP 500 |
| 8 | **Kết quả mong đợi** | Hiển thị thông báo lỗi gửi đánh giá cho Admin, mở khóa lại nút Submit và giữ nguyên đoạn nhận xét người dùng đã gõ để thử lại. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RecipesPage.jsx, RecipeDetailPage.jsx, contentPreview.js, recipeVideo.js, safeUrl.js. |

### 346. UI-RECIPES-0346 — Feedback /recipes/:id [Guest] — Chống bấm đúp nút gửi đánh giá khi mạng trễ 1.200ms [UI-RECIPES-0346]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 346 |
| 2 | **ID/Mã kiểm thử** | UI-RECIPES-0346 |
| 3 | **Tên kiểm thử** | Feedback /recipes/:id [Guest] — Chống bấm đúp nút gửi đánh giá khi mạng trễ 1.200ms [UI-RECIPES-0346] |
| 4 | **Mô tả kiểm thử** | Kiểm thử khu vực đánh giá công thức với vai trò Guest: Chống bấm đúp nút gửi đánh giá khi mạng trễ 1.200ms. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Mở /recipes/:id với vai trò Guest (isAuthenticated=False).<br>2. Thực hiện thao tác: Chống bấm đúp nút gửi đánh giá khi mạng trễ 1.200ms.<br>3. Xác minh danh sách bình luận, form state, network calls và DOM. |
| 7 | **Dữ liệu để kiểm thử** | actor=Guest; isAuthenticated=False; POST /api/feedbacks delay 1200ms -> double click |
| 8 | **Kết quả mong đợi** | Nút gửi chuyển sang disabled ngay từ cú nhấp đầu tiên trên phiên Guest; không phát sinh bản ghi bình luận nhân đôi. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RecipesPage.jsx, RecipeDetailPage.jsx, contentPreview.js, recipeVideo.js, safeUrl.js. |

### 347. UI-RECIPES-0347 — Feedback /recipes/:id [Member active] — Chống bấm đúp nút gửi đánh giá khi mạng trễ 1.200ms [UI-RECIPES-0347]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 347 |
| 2 | **ID/Mã kiểm thử** | UI-RECIPES-0347 |
| 3 | **Tên kiểm thử** | Feedback /recipes/:id [Member active] — Chống bấm đúp nút gửi đánh giá khi mạng trễ 1.200ms [UI-RECIPES-0347] |
| 4 | **Mô tả kiểm thử** | Kiểm thử khu vực đánh giá công thức với vai trò Member active: Chống bấm đúp nút gửi đánh giá khi mạng trễ 1.200ms. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Mở /recipes/:id với vai trò Member active (isAuthenticated=True).<br>2. Thực hiện thao tác: Chống bấm đúp nút gửi đánh giá khi mạng trễ 1.200ms.<br>3. Xác minh danh sách bình luận, form state, network calls và DOM. |
| 7 | **Dữ liệu để kiểm thử** | actor=Member active; isAuthenticated=True; POST /api/feedbacks delay 1200ms -> double click |
| 8 | **Kết quả mong đợi** | Nút gửi chuyển sang disabled ngay từ cú nhấp đầu tiên trên phiên Member active; không phát sinh bản ghi bình luận nhân đôi. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RecipesPage.jsx, RecipeDetailPage.jsx, contentPreview.js, recipeVideo.js, safeUrl.js. |

### 348. UI-RECIPES-0348 — Feedback /recipes/:id [Member expired] — Chống bấm đúp nút gửi đánh giá khi mạng trễ 1.200ms [UI-RECIPES-0348]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 348 |
| 2 | **ID/Mã kiểm thử** | UI-RECIPES-0348 |
| 3 | **Tên kiểm thử** | Feedback /recipes/:id [Member expired] — Chống bấm đúp nút gửi đánh giá khi mạng trễ 1.200ms [UI-RECIPES-0348] |
| 4 | **Mô tả kiểm thử** | Kiểm thử khu vực đánh giá công thức với vai trò Member expired: Chống bấm đúp nút gửi đánh giá khi mạng trễ 1.200ms. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Mở /recipes/:id với vai trò Member expired (isAuthenticated=True).<br>2. Thực hiện thao tác: Chống bấm đúp nút gửi đánh giá khi mạng trễ 1.200ms.<br>3. Xác minh danh sách bình luận, form state, network calls và DOM. |
| 7 | **Dữ liệu để kiểm thử** | actor=Member expired; isAuthenticated=True; POST /api/feedbacks delay 1200ms -> double click |
| 8 | **Kết quả mong đợi** | Nút gửi chuyển sang disabled ngay từ cú nhấp đầu tiên trên phiên Member expired; không phát sinh bản ghi bình luận nhân đôi. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RecipesPage.jsx, RecipeDetailPage.jsx, contentPreview.js, recipeVideo.js, safeUrl.js. |

### 349. UI-RECIPES-0349 — Feedback /recipes/:id [Chef] — Chống bấm đúp nút gửi đánh giá khi mạng trễ 1.200ms [UI-RECIPES-0349]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 349 |
| 2 | **ID/Mã kiểm thử** | UI-RECIPES-0349 |
| 3 | **Tên kiểm thử** | Feedback /recipes/:id [Chef] — Chống bấm đúp nút gửi đánh giá khi mạng trễ 1.200ms [UI-RECIPES-0349] |
| 4 | **Mô tả kiểm thử** | Kiểm thử khu vực đánh giá công thức với vai trò Chef: Chống bấm đúp nút gửi đánh giá khi mạng trễ 1.200ms. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Mở /recipes/:id với vai trò Chef (isAuthenticated=True).<br>2. Thực hiện thao tác: Chống bấm đúp nút gửi đánh giá khi mạng trễ 1.200ms.<br>3. Xác minh danh sách bình luận, form state, network calls và DOM. |
| 7 | **Dữ liệu để kiểm thử** | actor=Chef; isAuthenticated=True; POST /api/feedbacks delay 1200ms -> double click |
| 8 | **Kết quả mong đợi** | Nút gửi chuyển sang disabled ngay từ cú nhấp đầu tiên trên phiên Chef; không phát sinh bản ghi bình luận nhân đôi. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RecipesPage.jsx, RecipeDetailPage.jsx, contentPreview.js, recipeVideo.js, safeUrl.js. |

### 350. UI-RECIPES-0350 — Feedback /recipes/:id [Admin] — Chống bấm đúp nút gửi đánh giá khi mạng trễ 1.200ms [UI-RECIPES-0350]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 350 |
| 2 | **ID/Mã kiểm thử** | UI-RECIPES-0350 |
| 3 | **Tên kiểm thử** | Feedback /recipes/:id [Admin] — Chống bấm đúp nút gửi đánh giá khi mạng trễ 1.200ms [UI-RECIPES-0350] |
| 4 | **Mô tả kiểm thử** | Kiểm thử khu vực đánh giá công thức với vai trò Admin: Chống bấm đúp nút gửi đánh giá khi mạng trễ 1.200ms. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Mở /recipes/:id với vai trò Admin (isAuthenticated=True).<br>2. Thực hiện thao tác: Chống bấm đúp nút gửi đánh giá khi mạng trễ 1.200ms.<br>3. Xác minh danh sách bình luận, form state, network calls và DOM. |
| 7 | **Dữ liệu để kiểm thử** | actor=Admin; isAuthenticated=True; POST /api/feedbacks delay 1200ms -> double click |
| 8 | **Kết quả mong đợi** | Nút gửi chuyển sang disabled ngay từ cú nhấp đầu tiên trên phiên Admin; không phát sinh bản ghi bình luận nhân đôi. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RecipesPage.jsx, RecipeDetailPage.jsx, contentPreview.js, recipeVideo.js, safeUrl.js. |

### 351. UI-RECIPES-0351 — Feedback /recipes/:id [Guest] — Trạng thái rỗng khi công thức chưa có bất kỳ đánh giá nào (feedbacks=[]) [UI-RECIPES-0351]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 351 |
| 2 | **ID/Mã kiểm thử** | UI-RECIPES-0351 |
| 3 | **Tên kiểm thử** | Feedback /recipes/:id [Guest] — Trạng thái rỗng khi công thức chưa có bất kỳ đánh giá nào (feedbacks=[]) [UI-RECIPES-0351] |
| 4 | **Mô tả kiểm thử** | Kiểm thử khu vực đánh giá công thức với vai trò Guest: Trạng thái rỗng khi công thức chưa có bất kỳ đánh giá nào (feedbacks=[]). |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Mở /recipes/:id với vai trò Guest (isAuthenticated=False).<br>2. Thực hiện thao tác: Trạng thái rỗng khi công thức chưa có bất kỳ đánh giá nào (feedbacks=[]).<br>3. Xác minh danh sách bình luận, form state, network calls và DOM. |
| 7 | **Dữ liệu để kiểm thử** | actor=Guest; isAuthenticated=False; GET /api/feedbacks/recipe/501 -> [] |
| 8 | **Kết quả mong đợi** | Hiển thị thông điệp mời đánh giá đầu tiên gọn gàng cho Guest, không hiển thị điểm sao NaN hay khung trống vỡ. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RecipesPage.jsx, RecipeDetailPage.jsx, contentPreview.js, recipeVideo.js, safeUrl.js. |

### 352. UI-RECIPES-0352 — Feedback /recipes/:id [Member active] — Trạng thái rỗng khi công thức chưa có bất kỳ đánh giá nào (feedbacks=[]) [UI-RECIPES-0352]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 352 |
| 2 | **ID/Mã kiểm thử** | UI-RECIPES-0352 |
| 3 | **Tên kiểm thử** | Feedback /recipes/:id [Member active] — Trạng thái rỗng khi công thức chưa có bất kỳ đánh giá nào (feedbacks=[]) [UI-RECIPES-0352] |
| 4 | **Mô tả kiểm thử** | Kiểm thử khu vực đánh giá công thức với vai trò Member active: Trạng thái rỗng khi công thức chưa có bất kỳ đánh giá nào (feedbacks=[]). |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Mở /recipes/:id với vai trò Member active (isAuthenticated=True).<br>2. Thực hiện thao tác: Trạng thái rỗng khi công thức chưa có bất kỳ đánh giá nào (feedbacks=[]).<br>3. Xác minh danh sách bình luận, form state, network calls và DOM. |
| 7 | **Dữ liệu để kiểm thử** | actor=Member active; isAuthenticated=True; GET /api/feedbacks/recipe/501 -> [] |
| 8 | **Kết quả mong đợi** | Hiển thị thông điệp mời đánh giá đầu tiên gọn gàng cho Member active, không hiển thị điểm sao NaN hay khung trống vỡ. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RecipesPage.jsx, RecipeDetailPage.jsx, contentPreview.js, recipeVideo.js, safeUrl.js. |

### 353. UI-RECIPES-0353 — Feedback /recipes/:id [Member expired] — Trạng thái rỗng khi công thức chưa có bất kỳ đánh giá nào (feedbacks=[]) [UI-RECIPES-0353]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 353 |
| 2 | **ID/Mã kiểm thử** | UI-RECIPES-0353 |
| 3 | **Tên kiểm thử** | Feedback /recipes/:id [Member expired] — Trạng thái rỗng khi công thức chưa có bất kỳ đánh giá nào (feedbacks=[]) [UI-RECIPES-0353] |
| 4 | **Mô tả kiểm thử** | Kiểm thử khu vực đánh giá công thức với vai trò Member expired: Trạng thái rỗng khi công thức chưa có bất kỳ đánh giá nào (feedbacks=[]). |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Mở /recipes/:id với vai trò Member expired (isAuthenticated=True).<br>2. Thực hiện thao tác: Trạng thái rỗng khi công thức chưa có bất kỳ đánh giá nào (feedbacks=[]).<br>3. Xác minh danh sách bình luận, form state, network calls và DOM. |
| 7 | **Dữ liệu để kiểm thử** | actor=Member expired; isAuthenticated=True; GET /api/feedbacks/recipe/501 -> [] |
| 8 | **Kết quả mong đợi** | Hiển thị thông điệp mời đánh giá đầu tiên gọn gàng cho Member expired, không hiển thị điểm sao NaN hay khung trống vỡ. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RecipesPage.jsx, RecipeDetailPage.jsx, contentPreview.js, recipeVideo.js, safeUrl.js. |

### 354. UI-RECIPES-0354 — Feedback /recipes/:id [Chef] — Trạng thái rỗng khi công thức chưa có bất kỳ đánh giá nào (feedbacks=[]) [UI-RECIPES-0354]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 354 |
| 2 | **ID/Mã kiểm thử** | UI-RECIPES-0354 |
| 3 | **Tên kiểm thử** | Feedback /recipes/:id [Chef] — Trạng thái rỗng khi công thức chưa có bất kỳ đánh giá nào (feedbacks=[]) [UI-RECIPES-0354] |
| 4 | **Mô tả kiểm thử** | Kiểm thử khu vực đánh giá công thức với vai trò Chef: Trạng thái rỗng khi công thức chưa có bất kỳ đánh giá nào (feedbacks=[]). |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Mở /recipes/:id với vai trò Chef (isAuthenticated=True).<br>2. Thực hiện thao tác: Trạng thái rỗng khi công thức chưa có bất kỳ đánh giá nào (feedbacks=[]).<br>3. Xác minh danh sách bình luận, form state, network calls và DOM. |
| 7 | **Dữ liệu để kiểm thử** | actor=Chef; isAuthenticated=True; GET /api/feedbacks/recipe/501 -> [] |
| 8 | **Kết quả mong đợi** | Hiển thị thông điệp mời đánh giá đầu tiên gọn gàng cho Chef, không hiển thị điểm sao NaN hay khung trống vỡ. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RecipesPage.jsx, RecipeDetailPage.jsx, contentPreview.js, recipeVideo.js, safeUrl.js. |

### 355. UI-RECIPES-0355 — Feedback /recipes/:id [Admin] — Trạng thái rỗng khi công thức chưa có bất kỳ đánh giá nào (feedbacks=[]) [UI-RECIPES-0355]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 355 |
| 2 | **ID/Mã kiểm thử** | UI-RECIPES-0355 |
| 3 | **Tên kiểm thử** | Feedback /recipes/:id [Admin] — Trạng thái rỗng khi công thức chưa có bất kỳ đánh giá nào (feedbacks=[]) [UI-RECIPES-0355] |
| 4 | **Mô tả kiểm thử** | Kiểm thử khu vực đánh giá công thức với vai trò Admin: Trạng thái rỗng khi công thức chưa có bất kỳ đánh giá nào (feedbacks=[]). |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Mở /recipes/:id với vai trò Admin (isAuthenticated=True).<br>2. Thực hiện thao tác: Trạng thái rỗng khi công thức chưa có bất kỳ đánh giá nào (feedbacks=[]).<br>3. Xác minh danh sách bình luận, form state, network calls và DOM. |
| 7 | **Dữ liệu để kiểm thử** | actor=Admin; isAuthenticated=True; GET /api/feedbacks/recipe/501 -> [] |
| 8 | **Kết quả mong đợi** | Hiển thị thông điệp mời đánh giá đầu tiên gọn gàng cho Admin, không hiển thị điểm sao NaN hay khung trống vỡ. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RecipesPage.jsx, RecipeDetailPage.jsx, contentPreview.js, recipeVideo.js, safeUrl.js. |

### 356. UI-RECIPES-0356 — Feedback /recipes/:id [Guest] — Tính toán và hiển thị điểm sao trung bình cùng tổng số lượt đánh giá [UI-RECIPES-0356]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 356 |
| 2 | **ID/Mã kiểm thử** | UI-RECIPES-0356 |
| 3 | **Tên kiểm thử** | Feedback /recipes/:id [Guest] — Tính toán và hiển thị điểm sao trung bình cùng tổng số lượt đánh giá [UI-RECIPES-0356] |
| 4 | **Mô tả kiểm thử** | Kiểm thử khu vực đánh giá công thức với vai trò Guest: Tính toán và hiển thị điểm sao trung bình cùng tổng số lượt đánh giá. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Mở /recipes/:id với vai trò Guest (isAuthenticated=False).<br>2. Thực hiện thao tác: Tính toán và hiển thị điểm sao trung bình cùng tổng số lượt đánh giá.<br>3. Xác minh danh sách bình luận, form state, network calls và DOM. |
| 7 | **Dữ liệu để kiểm thử** | actor=Guest; isAuthenticated=False; 3 đánh giá với số sao [5, 4, 3] |
| 8 | **Kết quả mong đợi** | Trên giao diện của Guest, hiển thị chính xác trung bình 4.0 sao từ 3 đánh giá. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RecipesPage.jsx, RecipeDetailPage.jsx, contentPreview.js, recipeVideo.js, safeUrl.js. |

### 357. UI-RECIPES-0357 — Feedback /recipes/:id [Member active] — Tính toán và hiển thị điểm sao trung bình cùng tổng số lượt đánh giá [UI-RECIPES-0357]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 357 |
| 2 | **ID/Mã kiểm thử** | UI-RECIPES-0357 |
| 3 | **Tên kiểm thử** | Feedback /recipes/:id [Member active] — Tính toán và hiển thị điểm sao trung bình cùng tổng số lượt đánh giá [UI-RECIPES-0357] |
| 4 | **Mô tả kiểm thử** | Kiểm thử khu vực đánh giá công thức với vai trò Member active: Tính toán và hiển thị điểm sao trung bình cùng tổng số lượt đánh giá. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Mở /recipes/:id với vai trò Member active (isAuthenticated=True).<br>2. Thực hiện thao tác: Tính toán và hiển thị điểm sao trung bình cùng tổng số lượt đánh giá.<br>3. Xác minh danh sách bình luận, form state, network calls và DOM. |
| 7 | **Dữ liệu để kiểm thử** | actor=Member active; isAuthenticated=True; 3 đánh giá với số sao [5, 4, 3] |
| 8 | **Kết quả mong đợi** | Trên giao diện của Member active, hiển thị chính xác trung bình 4.0 sao từ 3 đánh giá. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RecipesPage.jsx, RecipeDetailPage.jsx, contentPreview.js, recipeVideo.js, safeUrl.js. |

### 358. UI-RECIPES-0358 — Feedback /recipes/:id [Member expired] — Tính toán và hiển thị điểm sao trung bình cùng tổng số lượt đánh giá [UI-RECIPES-0358]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 358 |
| 2 | **ID/Mã kiểm thử** | UI-RECIPES-0358 |
| 3 | **Tên kiểm thử** | Feedback /recipes/:id [Member expired] — Tính toán và hiển thị điểm sao trung bình cùng tổng số lượt đánh giá [UI-RECIPES-0358] |
| 4 | **Mô tả kiểm thử** | Kiểm thử khu vực đánh giá công thức với vai trò Member expired: Tính toán và hiển thị điểm sao trung bình cùng tổng số lượt đánh giá. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Mở /recipes/:id với vai trò Member expired (isAuthenticated=True).<br>2. Thực hiện thao tác: Tính toán và hiển thị điểm sao trung bình cùng tổng số lượt đánh giá.<br>3. Xác minh danh sách bình luận, form state, network calls và DOM. |
| 7 | **Dữ liệu để kiểm thử** | actor=Member expired; isAuthenticated=True; 3 đánh giá với số sao [5, 4, 3] |
| 8 | **Kết quả mong đợi** | Trên giao diện của Member expired, hiển thị chính xác trung bình 4.0 sao từ 3 đánh giá. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RecipesPage.jsx, RecipeDetailPage.jsx, contentPreview.js, recipeVideo.js, safeUrl.js. |

### 359. UI-RECIPES-0359 — Feedback /recipes/:id [Chef] — Tính toán và hiển thị điểm sao trung bình cùng tổng số lượt đánh giá [UI-RECIPES-0359]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 359 |
| 2 | **ID/Mã kiểm thử** | UI-RECIPES-0359 |
| 3 | **Tên kiểm thử** | Feedback /recipes/:id [Chef] — Tính toán và hiển thị điểm sao trung bình cùng tổng số lượt đánh giá [UI-RECIPES-0359] |
| 4 | **Mô tả kiểm thử** | Kiểm thử khu vực đánh giá công thức với vai trò Chef: Tính toán và hiển thị điểm sao trung bình cùng tổng số lượt đánh giá. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Mở /recipes/:id với vai trò Chef (isAuthenticated=True).<br>2. Thực hiện thao tác: Tính toán và hiển thị điểm sao trung bình cùng tổng số lượt đánh giá.<br>3. Xác minh danh sách bình luận, form state, network calls và DOM. |
| 7 | **Dữ liệu để kiểm thử** | actor=Chef; isAuthenticated=True; 3 đánh giá với số sao [5, 4, 3] |
| 8 | **Kết quả mong đợi** | Trên giao diện của Chef, hiển thị chính xác trung bình 4.0 sao từ 3 đánh giá. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RecipesPage.jsx, RecipeDetailPage.jsx, contentPreview.js, recipeVideo.js, safeUrl.js. |

### 360. UI-RECIPES-0360 — Feedback /recipes/:id [Admin] — Tính toán và hiển thị điểm sao trung bình cùng tổng số lượt đánh giá [UI-RECIPES-0360]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 360 |
| 2 | **ID/Mã kiểm thử** | UI-RECIPES-0360 |
| 3 | **Tên kiểm thử** | Feedback /recipes/:id [Admin] — Tính toán và hiển thị điểm sao trung bình cùng tổng số lượt đánh giá [UI-RECIPES-0360] |
| 4 | **Mô tả kiểm thử** | Kiểm thử khu vực đánh giá công thức với vai trò Admin: Tính toán và hiển thị điểm sao trung bình cùng tổng số lượt đánh giá. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Mở /recipes/:id với vai trò Admin (isAuthenticated=True).<br>2. Thực hiện thao tác: Tính toán và hiển thị điểm sao trung bình cùng tổng số lượt đánh giá.<br>3. Xác minh danh sách bình luận, form state, network calls và DOM. |
| 7 | **Dữ liệu để kiểm thử** | actor=Admin; isAuthenticated=True; 3 đánh giá với số sao [5, 4, 3] |
| 8 | **Kết quả mong đợi** | Trên giao diện của Admin, hiển thị chính xác trung bình 4.0 sao từ 3 đánh giá. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RecipesPage.jsx, RecipeDetailPage.jsx, contentPreview.js, recipeVideo.js, safeUrl.js. |

### 361. UI-RECIPES-0361 — Feedback /recipes/:id [Guest] — Làm mới danh sách đánh giá khi chuyển route trực tiếp từ /recipes/501 sang /recipes/503 [UI-RECIPES-0361]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 361 |
| 2 | **ID/Mã kiểm thử** | UI-RECIPES-0361 |
| 3 | **Tên kiểm thử** | Feedback /recipes/:id [Guest] — Làm mới danh sách đánh giá khi chuyển route trực tiếp từ /recipes/501 sang /recipes/503 [UI-RECIPES-0361] |
| 4 | **Mô tả kiểm thử** | Kiểm thử khu vực đánh giá công thức với vai trò Guest: Làm mới danh sách đánh giá khi chuyển route trực tiếp từ /recipes/501 sang /recipes/503. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Mở /recipes/:id với vai trò Guest (isAuthenticated=False).<br>2. Thực hiện thao tác: Làm mới danh sách đánh giá khi chuyển route trực tiếp từ /recipes/501 sang /recipes/503.<br>3. Xác minh danh sách bình luận, form state, network calls và DOM. |
| 7 | **Dữ liệu để kiểm thử** | actor=Guest; isAuthenticated=False; Route param id đổi 501 -> 503 |
| 8 | **Kết quả mong đợi** | useEffect([id]) chạy lại trên phiên Guest, xóa danh sách đánh giá cũ của bài 501 và nạp đúng đánh giá của bài 503. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RecipesPage.jsx, RecipeDetailPage.jsx, contentPreview.js, recipeVideo.js, safeUrl.js. |

### 362. UI-RECIPES-0362 — Feedback /recipes/:id [Member active] — Làm mới danh sách đánh giá khi chuyển route trực tiếp từ /recipes/501 sang /recipes/503 [UI-RECIPES-0362]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 362 |
| 2 | **ID/Mã kiểm thử** | UI-RECIPES-0362 |
| 3 | **Tên kiểm thử** | Feedback /recipes/:id [Member active] — Làm mới danh sách đánh giá khi chuyển route trực tiếp từ /recipes/501 sang /recipes/503 [UI-RECIPES-0362] |
| 4 | **Mô tả kiểm thử** | Kiểm thử khu vực đánh giá công thức với vai trò Member active: Làm mới danh sách đánh giá khi chuyển route trực tiếp từ /recipes/501 sang /recipes/503. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Mở /recipes/:id với vai trò Member active (isAuthenticated=True).<br>2. Thực hiện thao tác: Làm mới danh sách đánh giá khi chuyển route trực tiếp từ /recipes/501 sang /recipes/503.<br>3. Xác minh danh sách bình luận, form state, network calls và DOM. |
| 7 | **Dữ liệu để kiểm thử** | actor=Member active; isAuthenticated=True; Route param id đổi 501 -> 503 |
| 8 | **Kết quả mong đợi** | useEffect([id]) chạy lại trên phiên Member active, xóa danh sách đánh giá cũ của bài 501 và nạp đúng đánh giá của bài 503. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RecipesPage.jsx, RecipeDetailPage.jsx, contentPreview.js, recipeVideo.js, safeUrl.js. |

### 363. UI-RECIPES-0363 — Feedback /recipes/:id [Member expired] — Làm mới danh sách đánh giá khi chuyển route trực tiếp từ /recipes/501 sang /recipes/503 [UI-RECIPES-0363]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 363 |
| 2 | **ID/Mã kiểm thử** | UI-RECIPES-0363 |
| 3 | **Tên kiểm thử** | Feedback /recipes/:id [Member expired] — Làm mới danh sách đánh giá khi chuyển route trực tiếp từ /recipes/501 sang /recipes/503 [UI-RECIPES-0363] |
| 4 | **Mô tả kiểm thử** | Kiểm thử khu vực đánh giá công thức với vai trò Member expired: Làm mới danh sách đánh giá khi chuyển route trực tiếp từ /recipes/501 sang /recipes/503. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Mở /recipes/:id với vai trò Member expired (isAuthenticated=True).<br>2. Thực hiện thao tác: Làm mới danh sách đánh giá khi chuyển route trực tiếp từ /recipes/501 sang /recipes/503.<br>3. Xác minh danh sách bình luận, form state, network calls và DOM. |
| 7 | **Dữ liệu để kiểm thử** | actor=Member expired; isAuthenticated=True; Route param id đổi 501 -> 503 |
| 8 | **Kết quả mong đợi** | useEffect([id]) chạy lại trên phiên Member expired, xóa danh sách đánh giá cũ của bài 501 và nạp đúng đánh giá của bài 503. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RecipesPage.jsx, RecipeDetailPage.jsx, contentPreview.js, recipeVideo.js, safeUrl.js. |

### 364. UI-RECIPES-0364 — Feedback /recipes/:id [Chef] — Làm mới danh sách đánh giá khi chuyển route trực tiếp từ /recipes/501 sang /recipes/503 [UI-RECIPES-0364]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 364 |
| 2 | **ID/Mã kiểm thử** | UI-RECIPES-0364 |
| 3 | **Tên kiểm thử** | Feedback /recipes/:id [Chef] — Làm mới danh sách đánh giá khi chuyển route trực tiếp từ /recipes/501 sang /recipes/503 [UI-RECIPES-0364] |
| 4 | **Mô tả kiểm thử** | Kiểm thử khu vực đánh giá công thức với vai trò Chef: Làm mới danh sách đánh giá khi chuyển route trực tiếp từ /recipes/501 sang /recipes/503. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Mở /recipes/:id với vai trò Chef (isAuthenticated=True).<br>2. Thực hiện thao tác: Làm mới danh sách đánh giá khi chuyển route trực tiếp từ /recipes/501 sang /recipes/503.<br>3. Xác minh danh sách bình luận, form state, network calls và DOM. |
| 7 | **Dữ liệu để kiểm thử** | actor=Chef; isAuthenticated=True; Route param id đổi 501 -> 503 |
| 8 | **Kết quả mong đợi** | useEffect([id]) chạy lại trên phiên Chef, xóa danh sách đánh giá cũ của bài 501 và nạp đúng đánh giá của bài 503. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RecipesPage.jsx, RecipeDetailPage.jsx, contentPreview.js, recipeVideo.js, safeUrl.js. |

### 365. UI-RECIPES-0365 — Feedback /recipes/:id [Admin] — Làm mới danh sách đánh giá khi chuyển route trực tiếp từ /recipes/501 sang /recipes/503 [UI-RECIPES-0365]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 365 |
| 2 | **ID/Mã kiểm thử** | UI-RECIPES-0365 |
| 3 | **Tên kiểm thử** | Feedback /recipes/:id [Admin] — Làm mới danh sách đánh giá khi chuyển route trực tiếp từ /recipes/501 sang /recipes/503 [UI-RECIPES-0365] |
| 4 | **Mô tả kiểm thử** | Kiểm thử khu vực đánh giá công thức với vai trò Admin: Làm mới danh sách đánh giá khi chuyển route trực tiếp từ /recipes/501 sang /recipes/503. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Mở /recipes/:id với vai trò Admin (isAuthenticated=True).<br>2. Thực hiện thao tác: Làm mới danh sách đánh giá khi chuyển route trực tiếp từ /recipes/501 sang /recipes/503.<br>3. Xác minh danh sách bình luận, form state, network calls và DOM. |
| 7 | **Dữ liệu để kiểm thử** | actor=Admin; isAuthenticated=True; Route param id đổi 501 -> 503 |
| 8 | **Kết quả mong đợi** | useEffect([id]) chạy lại trên phiên Admin, xóa danh sách đánh giá cũ của bài 501 và nạp đúng đánh giá của bài 503. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RecipesPage.jsx, RecipeDetailPage.jsx, contentPreview.js, recipeVideo.js, safeUrl.js. |

### 366. UI-RECIPES-0366 — Feedback /recipes/:id [Guest] — Tương tác khu vực đánh giá trên bài công thức Trả phí (/recipes/502) [UI-RECIPES-0366]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 366 |
| 2 | **ID/Mã kiểm thử** | UI-RECIPES-0366 |
| 3 | **Tên kiểm thử** | Feedback /recipes/:id [Guest] — Tương tác khu vực đánh giá trên bài công thức Trả phí (/recipes/502) [UI-RECIPES-0366] |
| 4 | **Mô tả kiểm thử** | Kiểm thử khu vực đánh giá công thức với vai trò Guest: Tương tác khu vực đánh giá trên bài công thức Trả phí (/recipes/502). |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Mở /recipes/:id với vai trò Guest (isAuthenticated=False).<br>2. Thực hiện thao tác: Tương tác khu vực đánh giá trên bài công thức Trả phí (/recipes/502).<br>3. Xác minh danh sách bình luận, form state, network calls và DOM. |
| 7 | **Dữ liệu để kiểm thử** | actor=Guest; isAuthenticated=False; recipeId=502 (isFree=false) |
| 8 | **Kết quả mong đợi** | Khi Guest đang ở chế độ xem trước 30% (hoặc màn hình 403 gate), không cho phép gửi đánh giá giả mạo như người đã đọc toàn bài. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RecipesPage.jsx, RecipeDetailPage.jsx, contentPreview.js, recipeVideo.js, safeUrl.js. |

### 367. UI-RECIPES-0367 — Feedback /recipes/:id [Member active] — Tương tác khu vực đánh giá trên bài công thức Trả phí (/recipes/502) [UI-RECIPES-0367]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 367 |
| 2 | **ID/Mã kiểm thử** | UI-RECIPES-0367 |
| 3 | **Tên kiểm thử** | Feedback /recipes/:id [Member active] — Tương tác khu vực đánh giá trên bài công thức Trả phí (/recipes/502) [UI-RECIPES-0367] |
| 4 | **Mô tả kiểm thử** | Kiểm thử khu vực đánh giá công thức với vai trò Member active: Tương tác khu vực đánh giá trên bài công thức Trả phí (/recipes/502). |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Mở /recipes/:id với vai trò Member active (isAuthenticated=True).<br>2. Thực hiện thao tác: Tương tác khu vực đánh giá trên bài công thức Trả phí (/recipes/502).<br>3. Xác minh danh sách bình luận, form state, network calls và DOM. |
| 7 | **Dữ liệu để kiểm thử** | actor=Member active; isAuthenticated=True; recipeId=502 (isFree=false) |
| 8 | **Kết quả mong đợi** | Với quyền đọc FULL của Member active, cả nội dung bài 502 lẫn khu vực gửi/đọc đánh giá bên dưới đều hoạt động đầy đủ. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RecipesPage.jsx, RecipeDetailPage.jsx, contentPreview.js, recipeVideo.js, safeUrl.js. |

### 368. UI-RECIPES-0368 — Feedback /recipes/:id [Member expired] — Tương tác khu vực đánh giá trên bài công thức Trả phí (/recipes/502) [UI-RECIPES-0368]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 368 |
| 2 | **ID/Mã kiểm thử** | UI-RECIPES-0368 |
| 3 | **Tên kiểm thử** | Feedback /recipes/:id [Member expired] — Tương tác khu vực đánh giá trên bài công thức Trả phí (/recipes/502) [UI-RECIPES-0368] |
| 4 | **Mô tả kiểm thử** | Kiểm thử khu vực đánh giá công thức với vai trò Member expired: Tương tác khu vực đánh giá trên bài công thức Trả phí (/recipes/502). |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Mở /recipes/:id với vai trò Member expired (isAuthenticated=True).<br>2. Thực hiện thao tác: Tương tác khu vực đánh giá trên bài công thức Trả phí (/recipes/502).<br>3. Xác minh danh sách bình luận, form state, network calls và DOM. |
| 7 | **Dữ liệu để kiểm thử** | actor=Member expired; isAuthenticated=True; recipeId=502 (isFree=false) |
| 8 | **Kết quả mong đợi** | Khi Member expired đang ở chế độ xem trước 30% (hoặc màn hình 403 gate), không cho phép gửi đánh giá giả mạo như người đã đọc toàn bài. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RecipesPage.jsx, RecipeDetailPage.jsx, contentPreview.js, recipeVideo.js, safeUrl.js. |

### 369. UI-RECIPES-0369 — Feedback /recipes/:id [Chef] — Tương tác khu vực đánh giá trên bài công thức Trả phí (/recipes/502) [UI-RECIPES-0369]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 369 |
| 2 | **ID/Mã kiểm thử** | UI-RECIPES-0369 |
| 3 | **Tên kiểm thử** | Feedback /recipes/:id [Chef] — Tương tác khu vực đánh giá trên bài công thức Trả phí (/recipes/502) [UI-RECIPES-0369] |
| 4 | **Mô tả kiểm thử** | Kiểm thử khu vực đánh giá công thức với vai trò Chef: Tương tác khu vực đánh giá trên bài công thức Trả phí (/recipes/502). |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Mở /recipes/:id với vai trò Chef (isAuthenticated=True).<br>2. Thực hiện thao tác: Tương tác khu vực đánh giá trên bài công thức Trả phí (/recipes/502).<br>3. Xác minh danh sách bình luận, form state, network calls và DOM. |
| 7 | **Dữ liệu để kiểm thử** | actor=Chef; isAuthenticated=True; recipeId=502 (isFree=false) |
| 8 | **Kết quả mong đợi** | Với quyền đọc FULL của Chef, cả nội dung bài 502 lẫn khu vực gửi/đọc đánh giá bên dưới đều hoạt động đầy đủ. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RecipesPage.jsx, RecipeDetailPage.jsx, contentPreview.js, recipeVideo.js, safeUrl.js. |

### 370. UI-RECIPES-0370 — Feedback /recipes/:id [Admin] — Tương tác khu vực đánh giá trên bài công thức Trả phí (/recipes/502) [UI-RECIPES-0370]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 370 |
| 2 | **ID/Mã kiểm thử** | UI-RECIPES-0370 |
| 3 | **Tên kiểm thử** | Feedback /recipes/:id [Admin] — Tương tác khu vực đánh giá trên bài công thức Trả phí (/recipes/502) [UI-RECIPES-0370] |
| 4 | **Mô tả kiểm thử** | Kiểm thử khu vực đánh giá công thức với vai trò Admin: Tương tác khu vực đánh giá trên bài công thức Trả phí (/recipes/502). |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Mở /recipes/:id với vai trò Admin (isAuthenticated=True).<br>2. Thực hiện thao tác: Tương tác khu vực đánh giá trên bài công thức Trả phí (/recipes/502).<br>3. Xác minh danh sách bình luận, form state, network calls và DOM. |
| 7 | **Dữ liệu để kiểm thử** | actor=Admin; isAuthenticated=True; recipeId=502 (isFree=false) |
| 8 | **Kết quả mong đợi** | Với quyền đọc FULL của Admin, cả nội dung bài 502 lẫn khu vực gửi/đọc đánh giá bên dưới đều hoạt động đầy đủ. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RecipesPage.jsx, RecipeDetailPage.jsx, contentPreview.js, recipeVideo.js, safeUrl.js. |

### 371. UI-RECIPES-0371 — Feedback /recipes/:id [Guest] — Bảo mật quyền riêng tư (PII): Không phơi bày địa chỉ email người bình luận trên DOM [UI-RECIPES-0371]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 371 |
| 2 | **ID/Mã kiểm thử** | UI-RECIPES-0371 |
| 3 | **Tên kiểm thử** | Feedback /recipes/:id [Guest] — Bảo mật quyền riêng tư (PII): Không phơi bày địa chỉ email người bình luận trên DOM [UI-RECIPES-0371] |
| 4 | **Mô tả kiểm thử** | Kiểm thử khu vực đánh giá công thức với vai trò Guest: Bảo mật quyền riêng tư (PII): Không phơi bày địa chỉ email người bình luận trên DOM. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Mở /recipes/:id với vai trò Guest (isAuthenticated=False).<br>2. Thực hiện thao tác: Bảo mật quyền riêng tư (PII): Không phơi bày địa chỉ email người bình luận trên DOM.<br>3. Xác minh danh sách bình luận, form state, network calls và DOM. |
| 7 | **Dữ liệu để kiểm thử** | actor=Guest; isAuthenticated=False; Payload bình luận có senderName='Chef Marco', senderEmail='' (đã scrub) |
| 8 | **Kết quả mong đợi** | DOM hiển thị cho Guest chỉ chứa tên người gửi, thời gian và nội dung nhận xét; không lộ email hay userId nhạy cảm. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RecipesPage.jsx, RecipeDetailPage.jsx, contentPreview.js, recipeVideo.js, safeUrl.js. |

### 372. UI-RECIPES-0372 — Feedback /recipes/:id [Member active] — Bảo mật quyền riêng tư (PII): Không phơi bày địa chỉ email người bình luận trên DOM [UI-RECIPES-0372]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 372 |
| 2 | **ID/Mã kiểm thử** | UI-RECIPES-0372 |
| 3 | **Tên kiểm thử** | Feedback /recipes/:id [Member active] — Bảo mật quyền riêng tư (PII): Không phơi bày địa chỉ email người bình luận trên DOM [UI-RECIPES-0372] |
| 4 | **Mô tả kiểm thử** | Kiểm thử khu vực đánh giá công thức với vai trò Member active: Bảo mật quyền riêng tư (PII): Không phơi bày địa chỉ email người bình luận trên DOM. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Mở /recipes/:id với vai trò Member active (isAuthenticated=True).<br>2. Thực hiện thao tác: Bảo mật quyền riêng tư (PII): Không phơi bày địa chỉ email người bình luận trên DOM.<br>3. Xác minh danh sách bình luận, form state, network calls và DOM. |
| 7 | **Dữ liệu để kiểm thử** | actor=Member active; isAuthenticated=True; Payload bình luận có senderName='Chef Marco', senderEmail='' (đã scrub) |
| 8 | **Kết quả mong đợi** | DOM hiển thị cho Member active chỉ chứa tên người gửi, thời gian và nội dung nhận xét; không lộ email hay userId nhạy cảm. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RecipesPage.jsx, RecipeDetailPage.jsx, contentPreview.js, recipeVideo.js, safeUrl.js. |

### 373. UI-RECIPES-0373 — Feedback /recipes/:id [Member expired] — Bảo mật quyền riêng tư (PII): Không phơi bày địa chỉ email người bình luận trên DOM [UI-RECIPES-0373]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 373 |
| 2 | **ID/Mã kiểm thử** | UI-RECIPES-0373 |
| 3 | **Tên kiểm thử** | Feedback /recipes/:id [Member expired] — Bảo mật quyền riêng tư (PII): Không phơi bày địa chỉ email người bình luận trên DOM [UI-RECIPES-0373] |
| 4 | **Mô tả kiểm thử** | Kiểm thử khu vực đánh giá công thức với vai trò Member expired: Bảo mật quyền riêng tư (PII): Không phơi bày địa chỉ email người bình luận trên DOM. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Mở /recipes/:id với vai trò Member expired (isAuthenticated=True).<br>2. Thực hiện thao tác: Bảo mật quyền riêng tư (PII): Không phơi bày địa chỉ email người bình luận trên DOM.<br>3. Xác minh danh sách bình luận, form state, network calls và DOM. |
| 7 | **Dữ liệu để kiểm thử** | actor=Member expired; isAuthenticated=True; Payload bình luận có senderName='Chef Marco', senderEmail='' (đã scrub) |
| 8 | **Kết quả mong đợi** | DOM hiển thị cho Member expired chỉ chứa tên người gửi, thời gian và nội dung nhận xét; không lộ email hay userId nhạy cảm. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RecipesPage.jsx, RecipeDetailPage.jsx, contentPreview.js, recipeVideo.js, safeUrl.js. |

### 374. UI-RECIPES-0374 — Feedback /recipes/:id [Chef] — Bảo mật quyền riêng tư (PII): Không phơi bày địa chỉ email người bình luận trên DOM [UI-RECIPES-0374]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 374 |
| 2 | **ID/Mã kiểm thử** | UI-RECIPES-0374 |
| 3 | **Tên kiểm thử** | Feedback /recipes/:id [Chef] — Bảo mật quyền riêng tư (PII): Không phơi bày địa chỉ email người bình luận trên DOM [UI-RECIPES-0374] |
| 4 | **Mô tả kiểm thử** | Kiểm thử khu vực đánh giá công thức với vai trò Chef: Bảo mật quyền riêng tư (PII): Không phơi bày địa chỉ email người bình luận trên DOM. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Mở /recipes/:id với vai trò Chef (isAuthenticated=True).<br>2. Thực hiện thao tác: Bảo mật quyền riêng tư (PII): Không phơi bày địa chỉ email người bình luận trên DOM.<br>3. Xác minh danh sách bình luận, form state, network calls và DOM. |
| 7 | **Dữ liệu để kiểm thử** | actor=Chef; isAuthenticated=True; Payload bình luận có senderName='Chef Marco', senderEmail='' (đã scrub) |
| 8 | **Kết quả mong đợi** | DOM hiển thị cho Chef chỉ chứa tên người gửi, thời gian và nội dung nhận xét; không lộ email hay userId nhạy cảm. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RecipesPage.jsx, RecipeDetailPage.jsx, contentPreview.js, recipeVideo.js, safeUrl.js. |

### 375. UI-RECIPES-0375 — Feedback /recipes/:id [Admin] — Bảo mật quyền riêng tư (PII): Không phơi bày địa chỉ email người bình luận trên DOM [UI-RECIPES-0375]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 375 |
| 2 | **ID/Mã kiểm thử** | UI-RECIPES-0375 |
| 3 | **Tên kiểm thử** | Feedback /recipes/:id [Admin] — Bảo mật quyền riêng tư (PII): Không phơi bày địa chỉ email người bình luận trên DOM [UI-RECIPES-0375] |
| 4 | **Mô tả kiểm thử** | Kiểm thử khu vực đánh giá công thức với vai trò Admin: Bảo mật quyền riêng tư (PII): Không phơi bày địa chỉ email người bình luận trên DOM. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Mở /recipes/:id với vai trò Admin (isAuthenticated=True).<br>2. Thực hiện thao tác: Bảo mật quyền riêng tư (PII): Không phơi bày địa chỉ email người bình luận trên DOM.<br>3. Xác minh danh sách bình luận, form state, network calls và DOM. |
| 7 | **Dữ liệu để kiểm thử** | actor=Admin; isAuthenticated=True; Payload bình luận có senderName='Chef Marco', senderEmail='' (đã scrub) |
| 8 | **Kết quả mong đợi** | DOM hiển thị cho Admin chỉ chứa tên người gửi, thời gian và nội dung nhận xét; không lộ email hay userId nhạy cảm. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RecipesPage.jsx, RecipeDetailPage.jsx, contentPreview.js, recipeVideo.js, safeUrl.js. |

### 376. UI-RECIPES-0376 — Feedback /recipes/:id [Guest] — Chọn mức sao đánh giá (1 -> 5 sao) bằng cả chuột và bàn phím (Tab + Enter/Space) [UI-RECIPES-0376]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 376 |
| 2 | **ID/Mã kiểm thử** | UI-RECIPES-0376 |
| 3 | **Tên kiểm thử** | Feedback /recipes/:id [Guest] — Chọn mức sao đánh giá (1 -> 5 sao) bằng cả chuột và bàn phím (Tab + Enter/Space) [UI-RECIPES-0376] |
| 4 | **Mô tả kiểm thử** | Kiểm thử khu vực đánh giá công thức với vai trò Guest: Chọn mức sao đánh giá (1 -> 5 sao) bằng cả chuột và bàn phím (Tab + Enter/Space). |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Mở /recipes/:id với vai trò Guest (isAuthenticated=False).<br>2. Thực hiện thao tác: Chọn mức sao đánh giá (1 -> 5 sao) bằng cả chuột và bàn phím (Tab + Enter/Space).<br>3. Xác minh danh sách bình luận, form state, network calls và DOM. |
| 7 | **Dữ liệu để kiểm thử** | actor=Guest; isAuthenticated=False; Keyboard focus trên các nút chọn sao |
| 8 | **Kết quả mong đợi** | Các điều khiển trên phiên Guest có nhãn aria-label rõ ràng và phản hồi trạng thái sao đang chọn chính xác. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RecipesPage.jsx, RecipeDetailPage.jsx, contentPreview.js, recipeVideo.js, safeUrl.js. |

### 377. UI-RECIPES-0377 — Feedback /recipes/:id [Member active] — Chọn mức sao đánh giá (1 -> 5 sao) bằng cả chuột và bàn phím (Tab + Enter/Space) [UI-RECIPES-0377]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 377 |
| 2 | **ID/Mã kiểm thử** | UI-RECIPES-0377 |
| 3 | **Tên kiểm thử** | Feedback /recipes/:id [Member active] — Chọn mức sao đánh giá (1 -> 5 sao) bằng cả chuột và bàn phím (Tab + Enter/Space) [UI-RECIPES-0377] |
| 4 | **Mô tả kiểm thử** | Kiểm thử khu vực đánh giá công thức với vai trò Member active: Chọn mức sao đánh giá (1 -> 5 sao) bằng cả chuột và bàn phím (Tab + Enter/Space). |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Mở /recipes/:id với vai trò Member active (isAuthenticated=True).<br>2. Thực hiện thao tác: Chọn mức sao đánh giá (1 -> 5 sao) bằng cả chuột và bàn phím (Tab + Enter/Space).<br>3. Xác minh danh sách bình luận, form state, network calls và DOM. |
| 7 | **Dữ liệu để kiểm thử** | actor=Member active; isAuthenticated=True; Keyboard focus trên các nút chọn sao |
| 8 | **Kết quả mong đợi** | Các điều khiển trên phiên Member active có nhãn aria-label rõ ràng và phản hồi trạng thái sao đang chọn chính xác. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RecipesPage.jsx, RecipeDetailPage.jsx, contentPreview.js, recipeVideo.js, safeUrl.js. |

### 378. UI-RECIPES-0378 — Feedback /recipes/:id [Member expired] — Chọn mức sao đánh giá (1 -> 5 sao) bằng cả chuột và bàn phím (Tab + Enter/Space) [UI-RECIPES-0378]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 378 |
| 2 | **ID/Mã kiểm thử** | UI-RECIPES-0378 |
| 3 | **Tên kiểm thử** | Feedback /recipes/:id [Member expired] — Chọn mức sao đánh giá (1 -> 5 sao) bằng cả chuột và bàn phím (Tab + Enter/Space) [UI-RECIPES-0378] |
| 4 | **Mô tả kiểm thử** | Kiểm thử khu vực đánh giá công thức với vai trò Member expired: Chọn mức sao đánh giá (1 -> 5 sao) bằng cả chuột và bàn phím (Tab + Enter/Space). |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Mở /recipes/:id với vai trò Member expired (isAuthenticated=True).<br>2. Thực hiện thao tác: Chọn mức sao đánh giá (1 -> 5 sao) bằng cả chuột và bàn phím (Tab + Enter/Space).<br>3. Xác minh danh sách bình luận, form state, network calls và DOM. |
| 7 | **Dữ liệu để kiểm thử** | actor=Member expired; isAuthenticated=True; Keyboard focus trên các nút chọn sao |
| 8 | **Kết quả mong đợi** | Các điều khiển trên phiên Member expired có nhãn aria-label rõ ràng và phản hồi trạng thái sao đang chọn chính xác. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RecipesPage.jsx, RecipeDetailPage.jsx, contentPreview.js, recipeVideo.js, safeUrl.js. |

### 379. UI-RECIPES-0379 — Feedback /recipes/:id [Chef] — Chọn mức sao đánh giá (1 -> 5 sao) bằng cả chuột và bàn phím (Tab + Enter/Space) [UI-RECIPES-0379]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 379 |
| 2 | **ID/Mã kiểm thử** | UI-RECIPES-0379 |
| 3 | **Tên kiểm thử** | Feedback /recipes/:id [Chef] — Chọn mức sao đánh giá (1 -> 5 sao) bằng cả chuột và bàn phím (Tab + Enter/Space) [UI-RECIPES-0379] |
| 4 | **Mô tả kiểm thử** | Kiểm thử khu vực đánh giá công thức với vai trò Chef: Chọn mức sao đánh giá (1 -> 5 sao) bằng cả chuột và bàn phím (Tab + Enter/Space). |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Mở /recipes/:id với vai trò Chef (isAuthenticated=True).<br>2. Thực hiện thao tác: Chọn mức sao đánh giá (1 -> 5 sao) bằng cả chuột và bàn phím (Tab + Enter/Space).<br>3. Xác minh danh sách bình luận, form state, network calls và DOM. |
| 7 | **Dữ liệu để kiểm thử** | actor=Chef; isAuthenticated=True; Keyboard focus trên các nút chọn sao |
| 8 | **Kết quả mong đợi** | Các điều khiển trên phiên Chef có nhãn aria-label rõ ràng và phản hồi trạng thái sao đang chọn chính xác. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RecipesPage.jsx, RecipeDetailPage.jsx, contentPreview.js, recipeVideo.js, safeUrl.js. |

### 380. UI-RECIPES-0380 — Feedback /recipes/:id [Admin] — Chọn mức sao đánh giá (1 -> 5 sao) bằng cả chuột và bàn phím (Tab + Enter/Space) [UI-RECIPES-0380]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 380 |
| 2 | **ID/Mã kiểm thử** | UI-RECIPES-0380 |
| 3 | **Tên kiểm thử** | Feedback /recipes/:id [Admin] — Chọn mức sao đánh giá (1 -> 5 sao) bằng cả chuột và bàn phím (Tab + Enter/Space) [UI-RECIPES-0380] |
| 4 | **Mô tả kiểm thử** | Kiểm thử khu vực đánh giá công thức với vai trò Admin: Chọn mức sao đánh giá (1 -> 5 sao) bằng cả chuột và bàn phím (Tab + Enter/Space). |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Mở /recipes/:id với vai trò Admin (isAuthenticated=True).<br>2. Thực hiện thao tác: Chọn mức sao đánh giá (1 -> 5 sao) bằng cả chuột và bàn phím (Tab + Enter/Space).<br>3. Xác minh danh sách bình luận, form state, network calls và DOM. |
| 7 | **Dữ liệu để kiểm thử** | actor=Admin; isAuthenticated=True; Keyboard focus trên các nút chọn sao |
| 8 | **Kết quả mong đợi** | Các điều khiển trên phiên Admin có nhãn aria-label rõ ràng và phản hồi trạng thái sao đang chọn chính xác. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RecipesPage.jsx, RecipeDetailPage.jsx, contentPreview.js, recipeVideo.js, safeUrl.js. |

### 381. UI-RECIPES-0381 — Feedback /recipes/:id [Guest] — Bố cục hiển thị danh sách bình luận và form trên màn hình Mobile hẹp 360x800 [UI-RECIPES-0381]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 381 |
| 2 | **ID/Mã kiểm thử** | UI-RECIPES-0381 |
| 3 | **Tên kiểm thử** | Feedback /recipes/:id [Guest] — Bố cục hiển thị danh sách bình luận và form trên màn hình Mobile hẹp 360x800 [UI-RECIPES-0381] |
| 4 | **Mô tả kiểm thử** | Kiểm thử khu vực đánh giá công thức với vai trò Guest: Bố cục hiển thị danh sách bình luận và form trên màn hình Mobile hẹp 360x800. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Mở /recipes/:id với vai trò Guest (isAuthenticated=False).<br>2. Thực hiện thao tác: Bố cục hiển thị danh sách bình luận và form trên màn hình Mobile hẹp 360x800.<br>3. Xác minh danh sách bình luận, form state, network calls và DOM. |
| 7 | **Dữ liệu để kiểm thử** | actor=Guest; isAuthenticated=False; Viewport 360x800; 5 bình luận |
| 8 | **Kết quả mong đợi** | Trên phiên Guest ở màn hình 360px, thẻ bình luận và nút gửi xếp dọc vừa khít khung nhìn, không có thanh cuộn ngang. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RecipesPage.jsx, RecipeDetailPage.jsx, contentPreview.js, recipeVideo.js, safeUrl.js. |

### 382. UI-RECIPES-0382 — Feedback /recipes/:id [Member active] — Bố cục hiển thị danh sách bình luận và form trên màn hình Mobile hẹp 360x800 [UI-RECIPES-0382]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 382 |
| 2 | **ID/Mã kiểm thử** | UI-RECIPES-0382 |
| 3 | **Tên kiểm thử** | Feedback /recipes/:id [Member active] — Bố cục hiển thị danh sách bình luận và form trên màn hình Mobile hẹp 360x800 [UI-RECIPES-0382] |
| 4 | **Mô tả kiểm thử** | Kiểm thử khu vực đánh giá công thức với vai trò Member active: Bố cục hiển thị danh sách bình luận và form trên màn hình Mobile hẹp 360x800. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Mở /recipes/:id với vai trò Member active (isAuthenticated=True).<br>2. Thực hiện thao tác: Bố cục hiển thị danh sách bình luận và form trên màn hình Mobile hẹp 360x800.<br>3. Xác minh danh sách bình luận, form state, network calls và DOM. |
| 7 | **Dữ liệu để kiểm thử** | actor=Member active; isAuthenticated=True; Viewport 360x800; 5 bình luận |
| 8 | **Kết quả mong đợi** | Trên phiên Member active ở màn hình 360px, thẻ bình luận và nút gửi xếp dọc vừa khít khung nhìn, không có thanh cuộn ngang. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RecipesPage.jsx, RecipeDetailPage.jsx, contentPreview.js, recipeVideo.js, safeUrl.js. |

### 383. UI-RECIPES-0383 — Feedback /recipes/:id [Member expired] — Bố cục hiển thị danh sách bình luận và form trên màn hình Mobile hẹp 360x800 [UI-RECIPES-0383]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 383 |
| 2 | **ID/Mã kiểm thử** | UI-RECIPES-0383 |
| 3 | **Tên kiểm thử** | Feedback /recipes/:id [Member expired] — Bố cục hiển thị danh sách bình luận và form trên màn hình Mobile hẹp 360x800 [UI-RECIPES-0383] |
| 4 | **Mô tả kiểm thử** | Kiểm thử khu vực đánh giá công thức với vai trò Member expired: Bố cục hiển thị danh sách bình luận và form trên màn hình Mobile hẹp 360x800. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Mở /recipes/:id với vai trò Member expired (isAuthenticated=True).<br>2. Thực hiện thao tác: Bố cục hiển thị danh sách bình luận và form trên màn hình Mobile hẹp 360x800.<br>3. Xác minh danh sách bình luận, form state, network calls và DOM. |
| 7 | **Dữ liệu để kiểm thử** | actor=Member expired; isAuthenticated=True; Viewport 360x800; 5 bình luận |
| 8 | **Kết quả mong đợi** | Trên phiên Member expired ở màn hình 360px, thẻ bình luận và nút gửi xếp dọc vừa khít khung nhìn, không có thanh cuộn ngang. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RecipesPage.jsx, RecipeDetailPage.jsx, contentPreview.js, recipeVideo.js, safeUrl.js. |

### 384. UI-RECIPES-0384 — Feedback /recipes/:id [Chef] — Bố cục hiển thị danh sách bình luận và form trên màn hình Mobile hẹp 360x800 [UI-RECIPES-0384]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 384 |
| 2 | **ID/Mã kiểm thử** | UI-RECIPES-0384 |
| 3 | **Tên kiểm thử** | Feedback /recipes/:id [Chef] — Bố cục hiển thị danh sách bình luận và form trên màn hình Mobile hẹp 360x800 [UI-RECIPES-0384] |
| 4 | **Mô tả kiểm thử** | Kiểm thử khu vực đánh giá công thức với vai trò Chef: Bố cục hiển thị danh sách bình luận và form trên màn hình Mobile hẹp 360x800. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Mở /recipes/:id với vai trò Chef (isAuthenticated=True).<br>2. Thực hiện thao tác: Bố cục hiển thị danh sách bình luận và form trên màn hình Mobile hẹp 360x800.<br>3. Xác minh danh sách bình luận, form state, network calls và DOM. |
| 7 | **Dữ liệu để kiểm thử** | actor=Chef; isAuthenticated=True; Viewport 360x800; 5 bình luận |
| 8 | **Kết quả mong đợi** | Trên phiên Chef ở màn hình 360px, thẻ bình luận và nút gửi xếp dọc vừa khít khung nhìn, không có thanh cuộn ngang. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RecipesPage.jsx, RecipeDetailPage.jsx, contentPreview.js, recipeVideo.js, safeUrl.js. |

### 385. UI-RECIPES-0385 — Feedback /recipes/:id [Admin] — Bố cục hiển thị danh sách bình luận và form trên màn hình Mobile hẹp 360x800 [UI-RECIPES-0385]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 385 |
| 2 | **ID/Mã kiểm thử** | UI-RECIPES-0385 |
| 3 | **Tên kiểm thử** | Feedback /recipes/:id [Admin] — Bố cục hiển thị danh sách bình luận và form trên màn hình Mobile hẹp 360x800 [UI-RECIPES-0385] |
| 4 | **Mô tả kiểm thử** | Kiểm thử khu vực đánh giá công thức với vai trò Admin: Bố cục hiển thị danh sách bình luận và form trên màn hình Mobile hẹp 360x800. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Mở /recipes/:id với vai trò Admin (isAuthenticated=True).<br>2. Thực hiện thao tác: Bố cục hiển thị danh sách bình luận và form trên màn hình Mobile hẹp 360x800.<br>3. Xác minh danh sách bình luận, form state, network calls và DOM. |
| 7 | **Dữ liệu để kiểm thử** | actor=Admin; isAuthenticated=True; Viewport 360x800; 5 bình luận |
| 8 | **Kết quả mong đợi** | Trên phiên Admin ở màn hình 360px, thẻ bình luận và nút gửi xếp dọc vừa khít khung nhìn, không có thanh cuộn ngang. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RecipesPage.jsx, RecipeDetailPage.jsx, contentPreview.js, recipeVideo.js, safeUrl.js. |

### 386. UI-RECIPES-0386 — Feedback /recipes/:id [Guest] — Hủy cập nhật state (isMounted=false) khi người dùng rời trang trước khi GET feedbacks trả về [UI-RECIPES-0386]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 386 |
| 2 | **ID/Mã kiểm thử** | UI-RECIPES-0386 |
| 3 | **Tên kiểm thử** | Feedback /recipes/:id [Guest] — Hủy cập nhật state (isMounted=false) khi người dùng rời trang trước khi GET feedbacks trả về [UI-RECIPES-0386] |
| 4 | **Mô tả kiểm thử** | Kiểm thử khu vực đánh giá công thức với vai trò Guest: Hủy cập nhật state (isMounted=false) khi người dùng rời trang trước khi GET feedbacks trả về. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Mở /recipes/:id với vai trò Guest (isAuthenticated=False).<br>2. Thực hiện thao tác: Hủy cập nhật state (isMounted=false) khi người dùng rời trang trước khi GET feedbacks trả về.<br>3. Xác minh danh sách bình luận, form state, network calls và DOM. |
| 7 | **Dữ liệu để kiểm thử** | actor=Guest; isAuthenticated=False; GET /feedbacks/recipe/501 trễ 1000ms -> bấm Back về /recipes ở 200ms |
| 8 | **Kết quả mong đợi** | Cờ isMounted ngăn gọi setFeedbacks sau unmount trên phiên Guest, không sinh cảnh báo memory leak. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RecipesPage.jsx, RecipeDetailPage.jsx, contentPreview.js, recipeVideo.js, safeUrl.js. |

### 387. UI-RECIPES-0387 — Feedback /recipes/:id [Member active] — Hủy cập nhật state (isMounted=false) khi người dùng rời trang trước khi GET feedbacks trả về [UI-RECIPES-0387]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 387 |
| 2 | **ID/Mã kiểm thử** | UI-RECIPES-0387 |
| 3 | **Tên kiểm thử** | Feedback /recipes/:id [Member active] — Hủy cập nhật state (isMounted=false) khi người dùng rời trang trước khi GET feedbacks trả về [UI-RECIPES-0387] |
| 4 | **Mô tả kiểm thử** | Kiểm thử khu vực đánh giá công thức với vai trò Member active: Hủy cập nhật state (isMounted=false) khi người dùng rời trang trước khi GET feedbacks trả về. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Mở /recipes/:id với vai trò Member active (isAuthenticated=True).<br>2. Thực hiện thao tác: Hủy cập nhật state (isMounted=false) khi người dùng rời trang trước khi GET feedbacks trả về.<br>3. Xác minh danh sách bình luận, form state, network calls và DOM. |
| 7 | **Dữ liệu để kiểm thử** | actor=Member active; isAuthenticated=True; GET /feedbacks/recipe/501 trễ 1000ms -> bấm Back về /recipes ở 200ms |
| 8 | **Kết quả mong đợi** | Cờ isMounted ngăn gọi setFeedbacks sau unmount trên phiên Member active, không sinh cảnh báo memory leak. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RecipesPage.jsx, RecipeDetailPage.jsx, contentPreview.js, recipeVideo.js, safeUrl.js. |

### 388. UI-RECIPES-0388 — Feedback /recipes/:id [Member expired] — Hủy cập nhật state (isMounted=false) khi người dùng rời trang trước khi GET feedbacks trả về [UI-RECIPES-0388]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 388 |
| 2 | **ID/Mã kiểm thử** | UI-RECIPES-0388 |
| 3 | **Tên kiểm thử** | Feedback /recipes/:id [Member expired] — Hủy cập nhật state (isMounted=false) khi người dùng rời trang trước khi GET feedbacks trả về [UI-RECIPES-0388] |
| 4 | **Mô tả kiểm thử** | Kiểm thử khu vực đánh giá công thức với vai trò Member expired: Hủy cập nhật state (isMounted=false) khi người dùng rời trang trước khi GET feedbacks trả về. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Mở /recipes/:id với vai trò Member expired (isAuthenticated=True).<br>2. Thực hiện thao tác: Hủy cập nhật state (isMounted=false) khi người dùng rời trang trước khi GET feedbacks trả về.<br>3. Xác minh danh sách bình luận, form state, network calls và DOM. |
| 7 | **Dữ liệu để kiểm thử** | actor=Member expired; isAuthenticated=True; GET /feedbacks/recipe/501 trễ 1000ms -> bấm Back về /recipes ở 200ms |
| 8 | **Kết quả mong đợi** | Cờ isMounted ngăn gọi setFeedbacks sau unmount trên phiên Member expired, không sinh cảnh báo memory leak. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RecipesPage.jsx, RecipeDetailPage.jsx, contentPreview.js, recipeVideo.js, safeUrl.js. |

### 389. UI-RECIPES-0389 — Feedback /recipes/:id [Chef] — Hủy cập nhật state (isMounted=false) khi người dùng rời trang trước khi GET feedbacks trả về [UI-RECIPES-0389]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 389 |
| 2 | **ID/Mã kiểm thử** | UI-RECIPES-0389 |
| 3 | **Tên kiểm thử** | Feedback /recipes/:id [Chef] — Hủy cập nhật state (isMounted=false) khi người dùng rời trang trước khi GET feedbacks trả về [UI-RECIPES-0389] |
| 4 | **Mô tả kiểm thử** | Kiểm thử khu vực đánh giá công thức với vai trò Chef: Hủy cập nhật state (isMounted=false) khi người dùng rời trang trước khi GET feedbacks trả về. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Mở /recipes/:id với vai trò Chef (isAuthenticated=True).<br>2. Thực hiện thao tác: Hủy cập nhật state (isMounted=false) khi người dùng rời trang trước khi GET feedbacks trả về.<br>3. Xác minh danh sách bình luận, form state, network calls và DOM. |
| 7 | **Dữ liệu để kiểm thử** | actor=Chef; isAuthenticated=True; GET /feedbacks/recipe/501 trễ 1000ms -> bấm Back về /recipes ở 200ms |
| 8 | **Kết quả mong đợi** | Cờ isMounted ngăn gọi setFeedbacks sau unmount trên phiên Chef, không sinh cảnh báo memory leak. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RecipesPage.jsx, RecipeDetailPage.jsx, contentPreview.js, recipeVideo.js, safeUrl.js. |

### 390. UI-RECIPES-0390 — Feedback /recipes/:id [Admin] — Hủy cập nhật state (isMounted=false) khi người dùng rời trang trước khi GET feedbacks trả về [UI-RECIPES-0390]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 390 |
| 2 | **ID/Mã kiểm thử** | UI-RECIPES-0390 |
| 3 | **Tên kiểm thử** | Feedback /recipes/:id [Admin] — Hủy cập nhật state (isMounted=false) khi người dùng rời trang trước khi GET feedbacks trả về [UI-RECIPES-0390] |
| 4 | **Mô tả kiểm thử** | Kiểm thử khu vực đánh giá công thức với vai trò Admin: Hủy cập nhật state (isMounted=false) khi người dùng rời trang trước khi GET feedbacks trả về. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Mở /recipes/:id với vai trò Admin (isAuthenticated=True).<br>2. Thực hiện thao tác: Hủy cập nhật state (isMounted=false) khi người dùng rời trang trước khi GET feedbacks trả về.<br>3. Xác minh danh sách bình luận, form state, network calls và DOM. |
| 7 | **Dữ liệu để kiểm thử** | actor=Admin; isAuthenticated=True; GET /feedbacks/recipe/501 trễ 1000ms -> bấm Back về /recipes ở 200ms |
| 8 | **Kết quả mong đợi** | Cờ isMounted ngăn gọi setFeedbacks sau unmount trên phiên Admin, không sinh cảnh báo memory leak. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RecipesPage.jsx, RecipeDetailPage.jsx, contentPreview.js, recipeVideo.js, safeUrl.js. |

### 391. UI-RECIPES-0391 — Feedback /recipes/:id [Guest] — Xử lý bình luận không đính kèm số sao (rating=null, chỉ có nhận xét văn bản) [UI-RECIPES-0391]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 391 |
| 2 | **ID/Mã kiểm thử** | UI-RECIPES-0391 |
| 3 | **Tên kiểm thử** | Feedback /recipes/:id [Guest] — Xử lý bình luận không đính kèm số sao (rating=null, chỉ có nhận xét văn bản) [UI-RECIPES-0391] |
| 4 | **Mô tả kiểm thử** | Kiểm thử khu vực đánh giá công thức với vai trò Guest: Xử lý bình luận không đính kèm số sao (rating=null, chỉ có nhận xét văn bản). |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Mở /recipes/:id với vai trò Guest (isAuthenticated=False).<br>2. Thực hiện thao tác: Xử lý bình luận không đính kèm số sao (rating=null, chỉ có nhận xét văn bản).<br>3. Xác minh danh sách bình luận, form state, network calls và DOM. |
| 7 | **Dữ liệu để kiểm thử** | actor=Guest; isAuthenticated=False; feedback item có rating=null, comment='Cảm ơn Chef!' |
| 8 | **Kết quả mong đợi** | Hiển thị nhận xét văn bản bình thường cho Guest mà không render số sao 0 giả hoặc làm sai lệch trung bình cộng các lượt có sao. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RecipesPage.jsx, RecipeDetailPage.jsx, contentPreview.js, recipeVideo.js, safeUrl.js. |

### 392. UI-RECIPES-0392 — Feedback /recipes/:id [Member active] — Xử lý bình luận không đính kèm số sao (rating=null, chỉ có nhận xét văn bản) [UI-RECIPES-0392]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 392 |
| 2 | **ID/Mã kiểm thử** | UI-RECIPES-0392 |
| 3 | **Tên kiểm thử** | Feedback /recipes/:id [Member active] — Xử lý bình luận không đính kèm số sao (rating=null, chỉ có nhận xét văn bản) [UI-RECIPES-0392] |
| 4 | **Mô tả kiểm thử** | Kiểm thử khu vực đánh giá công thức với vai trò Member active: Xử lý bình luận không đính kèm số sao (rating=null, chỉ có nhận xét văn bản). |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Mở /recipes/:id với vai trò Member active (isAuthenticated=True).<br>2. Thực hiện thao tác: Xử lý bình luận không đính kèm số sao (rating=null, chỉ có nhận xét văn bản).<br>3. Xác minh danh sách bình luận, form state, network calls và DOM. |
| 7 | **Dữ liệu để kiểm thử** | actor=Member active; isAuthenticated=True; feedback item có rating=null, comment='Cảm ơn Chef!' |
| 8 | **Kết quả mong đợi** | Hiển thị nhận xét văn bản bình thường cho Member active mà không render số sao 0 giả hoặc làm sai lệch trung bình cộng các lượt có sao. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RecipesPage.jsx, RecipeDetailPage.jsx, contentPreview.js, recipeVideo.js, safeUrl.js. |

### 393. UI-RECIPES-0393 — Feedback /recipes/:id [Member expired] — Xử lý bình luận không đính kèm số sao (rating=null, chỉ có nhận xét văn bản) [UI-RECIPES-0393]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 393 |
| 2 | **ID/Mã kiểm thử** | UI-RECIPES-0393 |
| 3 | **Tên kiểm thử** | Feedback /recipes/:id [Member expired] — Xử lý bình luận không đính kèm số sao (rating=null, chỉ có nhận xét văn bản) [UI-RECIPES-0393] |
| 4 | **Mô tả kiểm thử** | Kiểm thử khu vực đánh giá công thức với vai trò Member expired: Xử lý bình luận không đính kèm số sao (rating=null, chỉ có nhận xét văn bản). |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Mở /recipes/:id với vai trò Member expired (isAuthenticated=True).<br>2. Thực hiện thao tác: Xử lý bình luận không đính kèm số sao (rating=null, chỉ có nhận xét văn bản).<br>3. Xác minh danh sách bình luận, form state, network calls và DOM. |
| 7 | **Dữ liệu để kiểm thử** | actor=Member expired; isAuthenticated=True; feedback item có rating=null, comment='Cảm ơn Chef!' |
| 8 | **Kết quả mong đợi** | Hiển thị nhận xét văn bản bình thường cho Member expired mà không render số sao 0 giả hoặc làm sai lệch trung bình cộng các lượt có sao. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RecipesPage.jsx, RecipeDetailPage.jsx, contentPreview.js, recipeVideo.js, safeUrl.js. |

### 394. UI-RECIPES-0394 — Feedback /recipes/:id [Chef] — Xử lý bình luận không đính kèm số sao (rating=null, chỉ có nhận xét văn bản) [UI-RECIPES-0394]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 394 |
| 2 | **ID/Mã kiểm thử** | UI-RECIPES-0394 |
| 3 | **Tên kiểm thử** | Feedback /recipes/:id [Chef] — Xử lý bình luận không đính kèm số sao (rating=null, chỉ có nhận xét văn bản) [UI-RECIPES-0394] |
| 4 | **Mô tả kiểm thử** | Kiểm thử khu vực đánh giá công thức với vai trò Chef: Xử lý bình luận không đính kèm số sao (rating=null, chỉ có nhận xét văn bản). |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Mở /recipes/:id với vai trò Chef (isAuthenticated=True).<br>2. Thực hiện thao tác: Xử lý bình luận không đính kèm số sao (rating=null, chỉ có nhận xét văn bản).<br>3. Xác minh danh sách bình luận, form state, network calls và DOM. |
| 7 | **Dữ liệu để kiểm thử** | actor=Chef; isAuthenticated=True; feedback item có rating=null, comment='Cảm ơn Chef!' |
| 8 | **Kết quả mong đợi** | Hiển thị nhận xét văn bản bình thường cho Chef mà không render số sao 0 giả hoặc làm sai lệch trung bình cộng các lượt có sao. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RecipesPage.jsx, RecipeDetailPage.jsx, contentPreview.js, recipeVideo.js, safeUrl.js. |

### 395. UI-RECIPES-0395 — Feedback /recipes/:id [Admin] — Xử lý bình luận không đính kèm số sao (rating=null, chỉ có nhận xét văn bản) [UI-RECIPES-0395]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 395 |
| 2 | **ID/Mã kiểm thử** | UI-RECIPES-0395 |
| 3 | **Tên kiểm thử** | Feedback /recipes/:id [Admin] — Xử lý bình luận không đính kèm số sao (rating=null, chỉ có nhận xét văn bản) [UI-RECIPES-0395] |
| 4 | **Mô tả kiểm thử** | Kiểm thử khu vực đánh giá công thức với vai trò Admin: Xử lý bình luận không đính kèm số sao (rating=null, chỉ có nhận xét văn bản). |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Mở /recipes/:id với vai trò Admin (isAuthenticated=True).<br>2. Thực hiện thao tác: Xử lý bình luận không đính kèm số sao (rating=null, chỉ có nhận xét văn bản).<br>3. Xác minh danh sách bình luận, form state, network calls và DOM. |
| 7 | **Dữ liệu để kiểm thử** | actor=Admin; isAuthenticated=True; feedback item có rating=null, comment='Cảm ơn Chef!' |
| 8 | **Kết quả mong đợi** | Hiển thị nhận xét văn bản bình thường cho Admin mà không render số sao 0 giả hoặc làm sai lệch trung bình cộng các lượt có sao. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RecipesPage.jsx, RecipeDetailPage.jsx, contentPreview.js, recipeVideo.js, safeUrl.js. |

### 396. UI-RECIPES-0396 — Feedback /recipes/:id [Guest] — Xóa trắng ô nhập nhận xét và thông báo lỗi cũ ngay sau khi gửi đánh giá thành công [UI-RECIPES-0396]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 396 |
| 2 | **ID/Mã kiểm thử** | UI-RECIPES-0396 |
| 3 | **Tên kiểm thử** | Feedback /recipes/:id [Guest] — Xóa trắng ô nhập nhận xét và thông báo lỗi cũ ngay sau khi gửi đánh giá thành công [UI-RECIPES-0396] |
| 4 | **Mô tả kiểm thử** | Kiểm thử khu vực đánh giá công thức với vai trò Guest: Xóa trắng ô nhập nhận xét và thông báo lỗi cũ ngay sau khi gửi đánh giá thành công. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Mở /recipes/:id với vai trò Guest (isAuthenticated=False).<br>2. Thực hiện thao tác: Xóa trắng ô nhập nhận xét và thông báo lỗi cũ ngay sau khi gửi đánh giá thành công.<br>3. Xác minh danh sách bình luận, form state, network calls và DOM. |
| 7 | **Dữ liệu để kiểm thử** | actor=Guest; isAuthenticated=False; Lần 1 lỗi mạng -> Lần 2 gửi thành công 201 |
| 8 | **Kết quả mong đợi** | Guest được giữ an toàn theo quy tắc xác thực của form. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RecipesPage.jsx, RecipeDetailPage.jsx, contentPreview.js, recipeVideo.js, safeUrl.js. |

### 397. UI-RECIPES-0397 — Feedback /recipes/:id [Member active] — Xóa trắng ô nhập nhận xét và thông báo lỗi cũ ngay sau khi gửi đánh giá thành công [UI-RECIPES-0397]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 397 |
| 2 | **ID/Mã kiểm thử** | UI-RECIPES-0397 |
| 3 | **Tên kiểm thử** | Feedback /recipes/:id [Member active] — Xóa trắng ô nhập nhận xét và thông báo lỗi cũ ngay sau khi gửi đánh giá thành công [UI-RECIPES-0397] |
| 4 | **Mô tả kiểm thử** | Kiểm thử khu vực đánh giá công thức với vai trò Member active: Xóa trắng ô nhập nhận xét và thông báo lỗi cũ ngay sau khi gửi đánh giá thành công. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Mở /recipes/:id với vai trò Member active (isAuthenticated=True).<br>2. Thực hiện thao tác: Xóa trắng ô nhập nhận xét và thông báo lỗi cũ ngay sau khi gửi đánh giá thành công.<br>3. Xác minh danh sách bình luận, form state, network calls và DOM. |
| 7 | **Dữ liệu để kiểm thử** | actor=Member active; isAuthenticated=True; Lần 1 lỗi mạng -> Lần 2 gửi thành công 201 |
| 8 | **Kết quả mong đợi** | Sau khi POST 201 trên phiên Member active, thông báo lỗi cũ biến mất, textarea được reset rỗng sẵn sàng cho lượt tiếp theo. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RecipesPage.jsx, RecipeDetailPage.jsx, contentPreview.js, recipeVideo.js, safeUrl.js. |

### 398. UI-RECIPES-0398 — Feedback /recipes/:id [Member expired] — Xóa trắng ô nhập nhận xét và thông báo lỗi cũ ngay sau khi gửi đánh giá thành công [UI-RECIPES-0398]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 398 |
| 2 | **ID/Mã kiểm thử** | UI-RECIPES-0398 |
| 3 | **Tên kiểm thử** | Feedback /recipes/:id [Member expired] — Xóa trắng ô nhập nhận xét và thông báo lỗi cũ ngay sau khi gửi đánh giá thành công [UI-RECIPES-0398] |
| 4 | **Mô tả kiểm thử** | Kiểm thử khu vực đánh giá công thức với vai trò Member expired: Xóa trắng ô nhập nhận xét và thông báo lỗi cũ ngay sau khi gửi đánh giá thành công. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Mở /recipes/:id với vai trò Member expired (isAuthenticated=True).<br>2. Thực hiện thao tác: Xóa trắng ô nhập nhận xét và thông báo lỗi cũ ngay sau khi gửi đánh giá thành công.<br>3. Xác minh danh sách bình luận, form state, network calls và DOM. |
| 7 | **Dữ liệu để kiểm thử** | actor=Member expired; isAuthenticated=True; Lần 1 lỗi mạng -> Lần 2 gửi thành công 201 |
| 8 | **Kết quả mong đợi** | Sau khi POST 201 trên phiên Member expired, thông báo lỗi cũ biến mất, textarea được reset rỗng sẵn sàng cho lượt tiếp theo. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RecipesPage.jsx, RecipeDetailPage.jsx, contentPreview.js, recipeVideo.js, safeUrl.js. |

### 399. UI-RECIPES-0399 — Feedback /recipes/:id [Chef] — Xóa trắng ô nhập nhận xét và thông báo lỗi cũ ngay sau khi gửi đánh giá thành công [UI-RECIPES-0399]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 399 |
| 2 | **ID/Mã kiểm thử** | UI-RECIPES-0399 |
| 3 | **Tên kiểm thử** | Feedback /recipes/:id [Chef] — Xóa trắng ô nhập nhận xét và thông báo lỗi cũ ngay sau khi gửi đánh giá thành công [UI-RECIPES-0399] |
| 4 | **Mô tả kiểm thử** | Kiểm thử khu vực đánh giá công thức với vai trò Chef: Xóa trắng ô nhập nhận xét và thông báo lỗi cũ ngay sau khi gửi đánh giá thành công. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Mở /recipes/:id với vai trò Chef (isAuthenticated=True).<br>2. Thực hiện thao tác: Xóa trắng ô nhập nhận xét và thông báo lỗi cũ ngay sau khi gửi đánh giá thành công.<br>3. Xác minh danh sách bình luận, form state, network calls và DOM. |
| 7 | **Dữ liệu để kiểm thử** | actor=Chef; isAuthenticated=True; Lần 1 lỗi mạng -> Lần 2 gửi thành công 201 |
| 8 | **Kết quả mong đợi** | Sau khi POST 201 trên phiên Chef, thông báo lỗi cũ biến mất, textarea được reset rỗng sẵn sàng cho lượt tiếp theo. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RecipesPage.jsx, RecipeDetailPage.jsx, contentPreview.js, recipeVideo.js, safeUrl.js. |

### 400. UI-RECIPES-0400 — Feedback /recipes/:id [Admin] — Xóa trắng ô nhập nhận xét và thông báo lỗi cũ ngay sau khi gửi đánh giá thành công [UI-RECIPES-0400]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 400 |
| 2 | **ID/Mã kiểm thử** | UI-RECIPES-0400 |
| 3 | **Tên kiểm thử** | Feedback /recipes/:id [Admin] — Xóa trắng ô nhập nhận xét và thông báo lỗi cũ ngay sau khi gửi đánh giá thành công [UI-RECIPES-0400] |
| 4 | **Mô tả kiểm thử** | Kiểm thử khu vực đánh giá công thức với vai trò Admin: Xóa trắng ô nhập nhận xét và thông báo lỗi cũ ngay sau khi gửi đánh giá thành công. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Catalog/Community API qua Gateway hoặc mock phản hồi có kiểm soát độ trễ (network throttling / AbortController); tài khoản QA tổng hợp Guest / Member active / Member expired / Chef / Admin. |
| 6 | **Các bước thực hiện** | 1. Mở /recipes/:id với vai trò Admin (isAuthenticated=True).<br>2. Thực hiện thao tác: Xóa trắng ô nhập nhận xét và thông báo lỗi cũ ngay sau khi gửi đánh giá thành công.<br>3. Xác minh danh sách bình luận, form state, network calls và DOM. |
| 7 | **Dữ liệu để kiểm thử** | actor=Admin; isAuthenticated=True; Lần 1 lỗi mạng -> Lần 2 gửi thành công 201 |
| 8 | **Kết quả mong đợi** | Sau khi POST 201 trên phiên Admin, thông báo lỗi cũ biến mất, textarea được reset rỗng sẵn sàng cho lượt tiếp theo. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RecipesPage.jsx, RecipeDetailPage.jsx, contentPreview.js, recipeVideo.js, safeUrl.js. |
