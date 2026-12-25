# UI-ADMIN — Bảng quản trị `/admin` (8 tab), CRUD modal, phân trang, doanh thu 10/90 & quản lý thành viên

- **Service / Ứng dụng:** `11-frontend` — React 18 + Vite SPA (`frontend/src/`)
- **Phạm vi trang & thành phần:** `AdminDashboardPage`, `AdminDashboardNav`, `AdminOverviewTab`, `AdminRecipesTab`, `AdminTipsTab`, `AdminContestsTab`, `AdminAnnouncementsTab`, `AdminNotificationsTab`, `AdminFeedbackTab`, `AdminMembersPanel`, `AdminRevenueMetrics`
- **Mã nguồn đối chiếu:** `frontend/src/pages/admin/AdminDashboardPage.jsx`, `frontend/src/pages/admin/tabs/*.jsx`, `frontend/src/pages/admin/modals/*.jsx`, `frontend/src/pages/admin/components/*.jsx`
- **Fixture chuẩn:** Đồng bộ URL `?tab=` cho 8 tab hợp lệ, guard `listRequestIdRef`/`entryRequestIdRef`, chọn Winner, tạo Chef, đổi Role, broadcast & lịch gửi định kỳ, phân quyền chặt ADMIN.
- **Tổng số test case:** **180** (`Critical`: 116 · `Major`: 64 · `Minor`: 0)
- **Trạng thái thực thi:** Tất cả `Untested` — giữ trống `Kết quả thực tế`, `Người thực hiện`, `Ngày thực hiện` cho đến khi QA thực thi trên bản build mục tiêu.

## Danh sách nhanh

| STT | ID/Mã kiểm thử | Tên kiểm thử | Mức độ ưu tiên | Đánh giá |
|---:|---|---|---|---|
| 1 | `UI-ADMIN-0001` | /admin?tab=overview [ADMIN] — ADMIN mở trực tiếp URL /admin?tab=overview [UI-ADMIN-0001] | Critical | Untested |
| 2 | `UI-ADMIN-0002` | /admin?tab=overview [Guest] — Guest chưa đăng nhập mở /admin?tab=overview [UI-ADMIN-0002] | Critical | Untested |
| 3 | `UI-ADMIN-0003` | /admin?tab=overview [MEMBER] — MEMBER mở /admin?tab=overview [UI-ADMIN-0003] | Critical | Untested |
| 4 | `UI-ADMIN-0004` | /admin?tab=overview [CHEF] — CHEF mở /admin?tab=overview [UI-ADMIN-0004] | Critical | Untested |
| 5 | `UI-ADMIN-0005` | /admin?tab=overview [ADMIN (empty dataset)] — Trạng thái rỗng (items=[] / 0 bản ghi) trên /admin?tab=overview [UI-ADMIN-0005] | Major | Untested |
| 6 | `UI-ADMIN-0006` | /admin?tab=recipes [ADMIN] — ADMIN mở trực tiếp URL /admin?tab=recipes [UI-ADMIN-0006] | Critical | Untested |
| 7 | `UI-ADMIN-0007` | /admin?tab=recipes [Guest] — Guest chưa đăng nhập mở /admin?tab=recipes [UI-ADMIN-0007] | Critical | Untested |
| 8 | `UI-ADMIN-0008` | /admin?tab=recipes [MEMBER] — MEMBER mở /admin?tab=recipes [UI-ADMIN-0008] | Critical | Untested |
| 9 | `UI-ADMIN-0009` | /admin?tab=recipes [CHEF] — CHEF mở /admin?tab=recipes [UI-ADMIN-0009] | Critical | Untested |
| 10 | `UI-ADMIN-0010` | /admin?tab=recipes [ADMIN (empty dataset)] — Trạng thái rỗng (items=[] / 0 bản ghi) trên /admin?tab=recipes [UI-ADMIN-0010] | Major | Untested |
| 11 | `UI-ADMIN-0011` | /admin?tab=tips [ADMIN] — ADMIN mở trực tiếp URL /admin?tab=tips [UI-ADMIN-0011] | Critical | Untested |
| 12 | `UI-ADMIN-0012` | /admin?tab=tips [Guest] — Guest chưa đăng nhập mở /admin?tab=tips [UI-ADMIN-0012] | Critical | Untested |
| 13 | `UI-ADMIN-0013` | /admin?tab=tips [MEMBER] — MEMBER mở /admin?tab=tips [UI-ADMIN-0013] | Critical | Untested |
| 14 | `UI-ADMIN-0014` | /admin?tab=tips [CHEF] — CHEF mở /admin?tab=tips [UI-ADMIN-0014] | Critical | Untested |
| 15 | `UI-ADMIN-0015` | /admin?tab=tips [ADMIN (empty dataset)] — Trạng thái rỗng (items=[] / 0 bản ghi) trên /admin?tab=tips [UI-ADMIN-0015] | Major | Untested |
| 16 | `UI-ADMIN-0016` | /admin?tab=contests [ADMIN] — ADMIN mở trực tiếp URL /admin?tab=contests [UI-ADMIN-0016] | Critical | Untested |
| 17 | `UI-ADMIN-0017` | /admin?tab=contests [Guest] — Guest chưa đăng nhập mở /admin?tab=contests [UI-ADMIN-0017] | Critical | Untested |
| 18 | `UI-ADMIN-0018` | /admin?tab=contests [MEMBER] — MEMBER mở /admin?tab=contests [UI-ADMIN-0018] | Critical | Untested |
| 19 | `UI-ADMIN-0019` | /admin?tab=contests [CHEF] — CHEF mở /admin?tab=contests [UI-ADMIN-0019] | Critical | Untested |
| 20 | `UI-ADMIN-0020` | /admin?tab=contests [ADMIN (empty dataset)] — Trạng thái rỗng (items=[] / 0 bản ghi) trên /admin?tab=contests [UI-ADMIN-0020] | Major | Untested |
| 21 | `UI-ADMIN-0021` | /admin?tab=announcements [ADMIN] — ADMIN mở trực tiếp URL /admin?tab=announcements [UI-ADMIN-0021] | Critical | Untested |
| 22 | `UI-ADMIN-0022` | /admin?tab=announcements [Guest] — Guest chưa đăng nhập mở /admin?tab=announcements [UI-ADMIN-0022] | Critical | Untested |
| 23 | `UI-ADMIN-0023` | /admin?tab=announcements [MEMBER] — MEMBER mở /admin?tab=announcements [UI-ADMIN-0023] | Critical | Untested |
| 24 | `UI-ADMIN-0024` | /admin?tab=announcements [CHEF] — CHEF mở /admin?tab=announcements [UI-ADMIN-0024] | Critical | Untested |
| 25 | `UI-ADMIN-0025` | /admin?tab=announcements [ADMIN (empty dataset)] — Trạng thái rỗng (items=[] / 0 bản ghi) trên /admin?tab=announcements [UI-ADMIN-0025] | Major | Untested |
| 26 | `UI-ADMIN-0026` | /admin?tab=notifications [ADMIN] — ADMIN mở trực tiếp URL /admin?tab=notifications [UI-ADMIN-0026] | Critical | Untested |
| 27 | `UI-ADMIN-0027` | /admin?tab=notifications [Guest] — Guest chưa đăng nhập mở /admin?tab=notifications [UI-ADMIN-0027] | Critical | Untested |
| 28 | `UI-ADMIN-0028` | /admin?tab=notifications [MEMBER] — MEMBER mở /admin?tab=notifications [UI-ADMIN-0028] | Critical | Untested |
| 29 | `UI-ADMIN-0029` | /admin?tab=notifications [CHEF] — CHEF mở /admin?tab=notifications [UI-ADMIN-0029] | Critical | Untested |
| 30 | `UI-ADMIN-0030` | /admin?tab=notifications [ADMIN (empty dataset)] — Trạng thái rỗng (items=[] / 0 bản ghi) trên /admin?tab=notifications [UI-ADMIN-0030] | Major | Untested |
| 31 | `UI-ADMIN-0031` | /admin?tab=feedback [ADMIN] — ADMIN mở trực tiếp URL /admin?tab=feedback [UI-ADMIN-0031] | Critical | Untested |
| 32 | `UI-ADMIN-0032` | /admin?tab=feedback [Guest] — Guest chưa đăng nhập mở /admin?tab=feedback [UI-ADMIN-0032] | Critical | Untested |
| 33 | `UI-ADMIN-0033` | /admin?tab=feedback [MEMBER] — MEMBER mở /admin?tab=feedback [UI-ADMIN-0033] | Critical | Untested |
| 34 | `UI-ADMIN-0034` | /admin?tab=feedback [CHEF] — CHEF mở /admin?tab=feedback [UI-ADMIN-0034] | Critical | Untested |
| 35 | `UI-ADMIN-0035` | /admin?tab=feedback [ADMIN (empty dataset)] — Trạng thái rỗng (items=[] / 0 bản ghi) trên /admin?tab=feedback [UI-ADMIN-0035] | Major | Untested |
| 36 | `UI-ADMIN-0036` | /admin?tab=members [ADMIN] — ADMIN mở trực tiếp URL /admin?tab=members [UI-ADMIN-0036] | Critical | Untested |
| 37 | `UI-ADMIN-0037` | /admin?tab=members [Guest] — Guest chưa đăng nhập mở /admin?tab=members [UI-ADMIN-0037] | Critical | Untested |
| 38 | `UI-ADMIN-0038` | /admin?tab=members [MEMBER] — MEMBER mở /admin?tab=members [UI-ADMIN-0038] | Critical | Untested |
| 39 | `UI-ADMIN-0039` | /admin?tab=members [CHEF] — CHEF mở /admin?tab=members [UI-ADMIN-0039] | Critical | Untested |
| 40 | `UI-ADMIN-0040` | /admin?tab=members [ADMIN (empty dataset)] — Trạng thái rỗng (items=[] / 0 bản ghi) trên /admin?tab=members [UI-ADMIN-0040] | Major | Untested |
| 41 | `UI-ADMIN-0041` | Admin [Kịch bản chuẩn (Happy Path 200/201)] — Chuẩn hóa URL /admin?tab=invalid_tab về tab mặc định 'overview' và tải KPI tổng quan [UI-ADMIN-0041] | Critical | Untested |
| 42 | `UI-ADMIN-0042` | Admin [Phục hồi lỗi Server 500 / Timeout mạng] — Chuẩn hóa URL /admin?tab=invalid_tab về tab mặc định 'overview' và tải KPI tổng quan [UI-ADMIN-0042] | Critical | Untested |
| 43 | `UI-ADMIN-0043` | Admin [Hết hạn phiên 401 (Silent Refresh) & Chặn mất quyền 403] — Chuẩn hóa URL /admin?tab=invalid_tab về tab mặc định 'overview' và tải KPI tổng quan [UI-ADMIN-0043] | Critical | Untested |
| 44 | `UI-ADMIN-0044` | Admin [Biên dữ liệu Unicode dài & Chống XSS (<script> / javascript:)] — Chuẩn hóa URL /admin?tab=invalid_tab về tab mặc định 'overview' và tải KPI tổng quan [UI-ADMIN-0044] | Major | Untested |
| 45 | `UI-ADMIN-0045` | Admin [Điều hướng Bàn phím (Tab/Enter/Escape) & Khung nhìn Mobile 360x800] — Chuẩn hóa URL /admin?tab=invalid_tab về tab mặc định 'overview' và tải KPI tổng quan [UI-ADMIN-0045] | Major | Untested |
| 46 | `UI-ADMIN-0046` | Admin [Kịch bản chuẩn (Happy Path 200/201)] — Chuyển tab qua thanh AdminDashboardNav đồng bộ searchParams ?tab= và cuộn lên đầu trang [UI-ADMIN-0046] | Critical | Untested |
| 47 | `UI-ADMIN-0047` | Admin [Phục hồi lỗi Server 500 / Timeout mạng] — Chuyển tab qua thanh AdminDashboardNav đồng bộ searchParams ?tab= và cuộn lên đầu trang [UI-ADMIN-0047] | Critical | Untested |
| 48 | `UI-ADMIN-0048` | Admin [Hết hạn phiên 401 (Silent Refresh) & Chặn mất quyền 403] — Chuyển tab qua thanh AdminDashboardNav đồng bộ searchParams ?tab= và cuộn lên đầu trang [UI-ADMIN-0048] | Critical | Untested |
| 49 | `UI-ADMIN-0049` | Admin [Biên dữ liệu Unicode dài & Chống XSS (<script> / javascript:)] — Chuyển tab qua thanh AdminDashboardNav đồng bộ searchParams ?tab= và cuộn lên đầu trang [UI-ADMIN-0049] | Major | Untested |
| 50 | `UI-ADMIN-0050` | Admin [Điều hướng Bàn phím (Tab/Enter/Escape) & Khung nhìn Mobile 360x800] — Chuyển tab qua thanh AdminDashboardNav đồng bộ searchParams ?tab= và cuộn lên đầu trang [UI-ADMIN-0050] | Major | Untested |
| 51 | `UI-ADMIN-0051` | Admin [Kịch bản chuẩn (Happy Path 200/201)] — Tab Overview: tính và hiển thị doanh thu AdminRevenueMetrics (10% Admin Platform / 90% Resident Chef) [UI-ADMIN-0051] | Critical | Untested |
| 52 | `UI-ADMIN-0052` | Admin [Phục hồi lỗi Server 500 / Timeout mạng] — Tab Overview: tính và hiển thị doanh thu AdminRevenueMetrics (10% Admin Platform / 90% Resident Chef) [UI-ADMIN-0052] | Critical | Untested |
| 53 | `UI-ADMIN-0053` | Admin [Hết hạn phiên 401 (Silent Refresh) & Chặn mất quyền 403] — Tab Overview: tính và hiển thị doanh thu AdminRevenueMetrics (10% Admin Platform / 90% Resident Chef) [UI-ADMIN-0053] | Critical | Untested |
| 54 | `UI-ADMIN-0054` | Admin [Biên dữ liệu Unicode dài & Chống XSS (<script> / javascript:)] — Tab Overview: tính và hiển thị doanh thu AdminRevenueMetrics (10% Admin Platform / 90% Resident Chef) [UI-ADMIN-0054] | Major | Untested |
| 55 | `UI-ADMIN-0055` | Admin [Điều hướng Bàn phím (Tab/Enter/Escape) & Khung nhìn Mobile 360x800] — Tab Overview: tính và hiển thị doanh thu AdminRevenueMetrics (10% Admin Platform / 90% Resident Chef) [UI-ADMIN-0055] | Major | Untested |
| 56 | `UI-ADMIN-0056` | Admin [Kịch bản chuẩn (Happy Path 200/201)] — Tab Overview: tổng hợp đa nguồn bằng Promise.allSettled khi tải số liệu các phân hệ [UI-ADMIN-0056] | Critical | Untested |
| 57 | `UI-ADMIN-0057` | Admin [Phục hồi lỗi Server 500 / Timeout mạng] — Tab Overview: tổng hợp đa nguồn bằng Promise.allSettled khi tải số liệu các phân hệ [UI-ADMIN-0057] | Critical | Untested |
| 58 | `UI-ADMIN-0058` | Admin [Hết hạn phiên 401 (Silent Refresh) & Chặn mất quyền 403] — Tab Overview: tổng hợp đa nguồn bằng Promise.allSettled khi tải số liệu các phân hệ [UI-ADMIN-0058] | Critical | Untested |
| 59 | `UI-ADMIN-0059` | Admin [Biên dữ liệu Unicode dài & Chống XSS (<script> / javascript:)] — Tab Overview: tổng hợp đa nguồn bằng Promise.allSettled khi tải số liệu các phân hệ [UI-ADMIN-0059] | Major | Untested |
| 60 | `UI-ADMIN-0060` | Admin [Điều hướng Bàn phím (Tab/Enter/Escape) & Khung nhìn Mobile 360x800] — Tab Overview: tổng hợp đa nguồn bằng Promise.allSettled khi tải số liệu các phân hệ [UI-ADMIN-0060] | Major | Untested |
| 61 | `UI-ADMIN-0061` | Admin [Kịch bản chuẩn (Happy Path 200/201)] — Tab Recipes: tạo công thức mới (ARTICLE/VIDEO/TALKSHOW/LIVESHOW) qua AdminRecipeModal [UI-ADMIN-0061] | Critical | Untested |
| 62 | `UI-ADMIN-0062` | Admin [Phục hồi lỗi Server 500 / Timeout mạng] — Tab Recipes: tạo công thức mới (ARTICLE/VIDEO/TALKSHOW/LIVESHOW) qua AdminRecipeModal [UI-ADMIN-0062] | Critical | Untested |
| 63 | `UI-ADMIN-0063` | Admin [Hết hạn phiên 401 (Silent Refresh) & Chặn mất quyền 403] — Tab Recipes: tạo công thức mới (ARTICLE/VIDEO/TALKSHOW/LIVESHOW) qua AdminRecipeModal [UI-ADMIN-0063] | Critical | Untested |
| 64 | `UI-ADMIN-0064` | Admin [Biên dữ liệu Unicode dài & Chống XSS (<script> / javascript:)] — Tab Recipes: tạo công thức mới (ARTICLE/VIDEO/TALKSHOW/LIVESHOW) qua AdminRecipeModal [UI-ADMIN-0064] | Major | Untested |
| 65 | `UI-ADMIN-0065` | Admin [Điều hướng Bàn phím (Tab/Enter/Escape) & Khung nhìn Mobile 360x800] — Tab Recipes: tạo công thức mới (ARTICLE/VIDEO/TALKSHOW/LIVESHOW) qua AdminRecipeModal [UI-ADMIN-0065] | Major | Untested |
| 66 | `UI-ADMIN-0066` | Admin [Kịch bản chuẩn (Happy Path 200/201)] — Tab Recipes: tải lên video & ảnh bìa Cloudinary 3 bước ngay trong AdminRecipeModal [UI-ADMIN-0066] | Critical | Untested |
| 67 | `UI-ADMIN-0067` | Admin [Phục hồi lỗi Server 500 / Timeout mạng] — Tab Recipes: tải lên video & ảnh bìa Cloudinary 3 bước ngay trong AdminRecipeModal [UI-ADMIN-0067] | Critical | Untested |
| 68 | `UI-ADMIN-0068` | Admin [Hết hạn phiên 401 (Silent Refresh) & Chặn mất quyền 403] — Tab Recipes: tải lên video & ảnh bìa Cloudinary 3 bước ngay trong AdminRecipeModal [UI-ADMIN-0068] | Critical | Untested |
| 69 | `UI-ADMIN-0069` | Admin [Biên dữ liệu Unicode dài & Chống XSS (<script> / javascript:)] — Tab Recipes: tải lên video & ảnh bìa Cloudinary 3 bước ngay trong AdminRecipeModal [UI-ADMIN-0069] | Major | Untested |
| 70 | `UI-ADMIN-0070` | Admin [Điều hướng Bàn phím (Tab/Enter/Escape) & Khung nhìn Mobile 360x800] — Tab Recipes: tải lên video & ảnh bìa Cloudinary 3 bước ngay trong AdminRecipeModal [UI-ADMIN-0070] | Major | Untested |
| 71 | `UI-ADMIN-0071` | Admin [Kịch bản chuẩn (Happy Path 200/201)] — Tab Recipes: chỉnh sửa công thức hiện có qua AdminRecipeModal (PUT /api/recipes/:id) [UI-ADMIN-0071] | Critical | Untested |
| 72 | `UI-ADMIN-0072` | Admin [Phục hồi lỗi Server 500 / Timeout mạng] — Tab Recipes: chỉnh sửa công thức hiện có qua AdminRecipeModal (PUT /api/recipes/:id) [UI-ADMIN-0072] | Critical | Untested |
| 73 | `UI-ADMIN-0073` | Admin [Hết hạn phiên 401 (Silent Refresh) & Chặn mất quyền 403] — Tab Recipes: chỉnh sửa công thức hiện có qua AdminRecipeModal (PUT /api/recipes/:id) [UI-ADMIN-0073] | Critical | Untested |
| 74 | `UI-ADMIN-0074` | Admin [Biên dữ liệu Unicode dài & Chống XSS (<script> / javascript:)] — Tab Recipes: chỉnh sửa công thức hiện có qua AdminRecipeModal (PUT /api/recipes/:id) [UI-ADMIN-0074] | Major | Untested |
| 75 | `UI-ADMIN-0075` | Admin [Điều hướng Bàn phím (Tab/Enter/Escape) & Khung nhìn Mobile 360x800] — Tab Recipes: chỉnh sửa công thức hiện có qua AdminRecipeModal (PUT /api/recipes/:id) [UI-ADMIN-0075] | Major | Untested |
| 76 | `UI-ADMIN-0076` | Admin [Kịch bản chuẩn (Happy Path 200/201)] — Tab Recipes: xóa công thức trên trang phân trang hiện tại (DELETE /api/recipes/:id) [UI-ADMIN-0076] | Critical | Untested |
| 77 | `UI-ADMIN-0077` | Admin [Phục hồi lỗi Server 500 / Timeout mạng] — Tab Recipes: xóa công thức trên trang phân trang hiện tại (DELETE /api/recipes/:id) [UI-ADMIN-0077] | Critical | Untested |
| 78 | `UI-ADMIN-0078` | Admin [Hết hạn phiên 401 (Silent Refresh) & Chặn mất quyền 403] — Tab Recipes: xóa công thức trên trang phân trang hiện tại (DELETE /api/recipes/:id) [UI-ADMIN-0078] | Critical | Untested |
| 79 | `UI-ADMIN-0079` | Admin [Biên dữ liệu Unicode dài & Chống XSS (<script> / javascript:)] — Tab Recipes: xóa công thức trên trang phân trang hiện tại (DELETE /api/recipes/:id) [UI-ADMIN-0079] | Major | Untested |
| 80 | `UI-ADMIN-0080` | Admin [Điều hướng Bàn phím (Tab/Enter/Escape) & Khung nhìn Mobile 360x800] — Tab Recipes: xóa công thức trên trang phân trang hiện tại (DELETE /api/recipes/:id) [UI-ADMIN-0080] | Major | Untested |
| 81 | `UI-ADMIN-0081` | Admin [Kịch bản chuẩn (Happy Path 200/201)] — Tab Tips: tạo mẹo nấu ăn mới (Free hoặc Members-Only) qua AdminTipModal [UI-ADMIN-0081] | Critical | Untested |
| 82 | `UI-ADMIN-0082` | Admin [Phục hồi lỗi Server 500 / Timeout mạng] — Tab Tips: tạo mẹo nấu ăn mới (Free hoặc Members-Only) qua AdminTipModal [UI-ADMIN-0082] | Critical | Untested |
| 83 | `UI-ADMIN-0083` | Admin [Hết hạn phiên 401 (Silent Refresh) & Chặn mất quyền 403] — Tab Tips: tạo mẹo nấu ăn mới (Free hoặc Members-Only) qua AdminTipModal [UI-ADMIN-0083] | Critical | Untested |
| 84 | `UI-ADMIN-0084` | Admin [Biên dữ liệu Unicode dài & Chống XSS (<script> / javascript:)] — Tab Tips: tạo mẹo nấu ăn mới (Free hoặc Members-Only) qua AdminTipModal [UI-ADMIN-0084] | Major | Untested |
| 85 | `UI-ADMIN-0085` | Admin [Điều hướng Bàn phím (Tab/Enter/Escape) & Khung nhìn Mobile 360x800] — Tab Tips: tạo mẹo nấu ăn mới (Free hoặc Members-Only) qua AdminTipModal [UI-ADMIN-0085] | Major | Untested |
| 86 | `UI-ADMIN-0086` | Admin [Kịch bản chuẩn (Happy Path 200/201)] — Tab Tips: chỉnh sửa nội dung mẹo nấu ăn hiện có (PUT /api/tips/:id) [UI-ADMIN-0086] | Critical | Untested |
| 87 | `UI-ADMIN-0087` | Admin [Phục hồi lỗi Server 500 / Timeout mạng] — Tab Tips: chỉnh sửa nội dung mẹo nấu ăn hiện có (PUT /api/tips/:id) [UI-ADMIN-0087] | Critical | Untested |
| 88 | `UI-ADMIN-0088` | Admin [Hết hạn phiên 401 (Silent Refresh) & Chặn mất quyền 403] — Tab Tips: chỉnh sửa nội dung mẹo nấu ăn hiện có (PUT /api/tips/:id) [UI-ADMIN-0088] | Critical | Untested |
| 89 | `UI-ADMIN-0089` | Admin [Biên dữ liệu Unicode dài & Chống XSS (<script> / javascript:)] — Tab Tips: chỉnh sửa nội dung mẹo nấu ăn hiện có (PUT /api/tips/:id) [UI-ADMIN-0089] | Major | Untested |
| 90 | `UI-ADMIN-0090` | Admin [Điều hướng Bàn phím (Tab/Enter/Escape) & Khung nhìn Mobile 360x800] — Tab Tips: chỉnh sửa nội dung mẹo nấu ăn hiện có (PUT /api/tips/:id) [UI-ADMIN-0090] | Major | Untested |
| 91 | `UI-ADMIN-0091` | Admin [Kịch bản chuẩn (Happy Path 200/201)] — Tab Tips: xóa mẹo nấu ăn khỏi hệ thống (DELETE /api/tips/:id) [UI-ADMIN-0091] | Critical | Untested |
| 92 | `UI-ADMIN-0092` | Admin [Phục hồi lỗi Server 500 / Timeout mạng] — Tab Tips: xóa mẹo nấu ăn khỏi hệ thống (DELETE /api/tips/:id) [UI-ADMIN-0092] | Critical | Untested |
| 93 | `UI-ADMIN-0093` | Admin [Hết hạn phiên 401 (Silent Refresh) & Chặn mất quyền 403] — Tab Tips: xóa mẹo nấu ăn khỏi hệ thống (DELETE /api/tips/:id) [UI-ADMIN-0093] | Critical | Untested |
| 94 | `UI-ADMIN-0094` | Admin [Biên dữ liệu Unicode dài & Chống XSS (<script> / javascript:)] — Tab Tips: xóa mẹo nấu ăn khỏi hệ thống (DELETE /api/tips/:id) [UI-ADMIN-0094] | Major | Untested |
| 95 | `UI-ADMIN-0095` | Admin [Điều hướng Bàn phím (Tab/Enter/Escape) & Khung nhìn Mobile 360x800] — Tab Tips: xóa mẹo nấu ăn khỏi hệ thống (DELETE /api/tips/:id) [UI-ADMIN-0095] | Major | Untested |
| 96 | `UI-ADMIN-0096` | Admin [Kịch bản chuẩn (Happy Path 200/201)] — Tab Contests: tạo cuộc thi ẩm thực mới (RECIPE/TIP) với khoảng thời gian startDate < endDate [UI-ADMIN-0096] | Critical | Untested |
| 97 | `UI-ADMIN-0097` | Admin [Phục hồi lỗi Server 500 / Timeout mạng] — Tab Contests: tạo cuộc thi ẩm thực mới (RECIPE/TIP) với khoảng thời gian startDate < endDate [UI-ADMIN-0097] | Critical | Untested |
| 98 | `UI-ADMIN-0098` | Admin [Hết hạn phiên 401 (Silent Refresh) & Chặn mất quyền 403] — Tab Contests: tạo cuộc thi ẩm thực mới (RECIPE/TIP) với khoảng thời gian startDate < endDate [UI-ADMIN-0098] | Critical | Untested |
| 99 | `UI-ADMIN-0099` | Admin [Biên dữ liệu Unicode dài & Chống XSS (<script> / javascript:)] — Tab Contests: tạo cuộc thi ẩm thực mới (RECIPE/TIP) với khoảng thời gian startDate < endDate [UI-ADMIN-0099] | Major | Untested |
| 100 | `UI-ADMIN-0100` | Admin [Điều hướng Bàn phím (Tab/Enter/Escape) & Khung nhìn Mobile 360x800] — Tab Contests: tạo cuộc thi ẩm thực mới (RECIPE/TIP) với khoảng thời gian startDate < endDate [UI-ADMIN-0100] | Major | Untested |
| 101 | `UI-ADMIN-0101` | Admin [Kịch bản chuẩn (Happy Path 200/201)] — Tab Contests: cập nhật thông tin và hạn nộp bài của cuộc thi (PUT /api/contests/:id) [UI-ADMIN-0101] | Critical | Untested |
| 102 | `UI-ADMIN-0102` | Admin [Phục hồi lỗi Server 500 / Timeout mạng] — Tab Contests: cập nhật thông tin và hạn nộp bài của cuộc thi (PUT /api/contests/:id) [UI-ADMIN-0102] | Critical | Untested |
| 103 | `UI-ADMIN-0103` | Admin [Hết hạn phiên 401 (Silent Refresh) & Chặn mất quyền 403] — Tab Contests: cập nhật thông tin và hạn nộp bài của cuộc thi (PUT /api/contests/:id) [UI-ADMIN-0103] | Critical | Untested |
| 104 | `UI-ADMIN-0104` | Admin [Biên dữ liệu Unicode dài & Chống XSS (<script> / javascript:)] — Tab Contests: cập nhật thông tin và hạn nộp bài của cuộc thi (PUT /api/contests/:id) [UI-ADMIN-0104] | Major | Untested |
| 105 | `UI-ADMIN-0105` | Admin [Điều hướng Bàn phím (Tab/Enter/Escape) & Khung nhìn Mobile 360x800] — Tab Contests: cập nhật thông tin và hạn nộp bài của cuộc thi (PUT /api/contests/:id) [UI-ADMIN-0105] | Major | Untested |
| 106 | `UI-ADMIN-0106` | Admin [Kịch bản chuẩn (Happy Path 200/201)] — Tab Contests: xóa cuộc thi sau khi xác nhận (DELETE /api/contests/:id) [UI-ADMIN-0106] | Critical | Untested |
| 107 | `UI-ADMIN-0107` | Admin [Phục hồi lỗi Server 500 / Timeout mạng] — Tab Contests: xóa cuộc thi sau khi xác nhận (DELETE /api/contests/:id) [UI-ADMIN-0107] | Critical | Untested |
| 108 | `UI-ADMIN-0108` | Admin [Hết hạn phiên 401 (Silent Refresh) & Chặn mất quyền 403] — Tab Contests: xóa cuộc thi sau khi xác nhận (DELETE /api/contests/:id) [UI-ADMIN-0108] | Critical | Untested |
| 109 | `UI-ADMIN-0109` | Admin [Biên dữ liệu Unicode dài & Chống XSS (<script> / javascript:)] — Tab Contests: xóa cuộc thi sau khi xác nhận (DELETE /api/contests/:id) [UI-ADMIN-0109] | Major | Untested |
| 110 | `UI-ADMIN-0110` | Admin [Điều hướng Bàn phím (Tab/Enter/Escape) & Khung nhìn Mobile 360x800] — Tab Contests: xóa cuộc thi sau khi xác nhận (DELETE /api/contests/:id) [UI-ADMIN-0110] | Major | Untested |
| 111 | `UI-ADMIN-0111` | Admin [Kịch bản chuẩn (Happy Path 200/201)] — Tab Contests: mở sub-view xem danh sách bài dự thi phân trang của một cuộc thi [UI-ADMIN-0111] | Critical | Untested |
| 112 | `UI-ADMIN-0112` | Admin [Phục hồi lỗi Server 500 / Timeout mạng] — Tab Contests: mở sub-view xem danh sách bài dự thi phân trang của một cuộc thi [UI-ADMIN-0112] | Critical | Untested |
| 113 | `UI-ADMIN-0113` | Admin [Hết hạn phiên 401 (Silent Refresh) & Chặn mất quyền 403] — Tab Contests: mở sub-view xem danh sách bài dự thi phân trang của một cuộc thi [UI-ADMIN-0113] | Critical | Untested |
| 114 | `UI-ADMIN-0114` | Admin [Biên dữ liệu Unicode dài & Chống XSS (<script> / javascript:)] — Tab Contests: mở sub-view xem danh sách bài dự thi phân trang của một cuộc thi [UI-ADMIN-0114] | Major | Untested |
| 115 | `UI-ADMIN-0115` | Admin [Điều hướng Bàn phím (Tab/Enter/Escape) & Khung nhìn Mobile 360x800] — Tab Contests: mở sub-view xem danh sách bài dự thi phân trang của một cuộc thi [UI-ADMIN-0115] | Major | Untested |
| 116 | `UI-ADMIN-0116` | Admin [Kịch bản chuẩn (Happy Path 200/201)] — Tab Contests: chấm chọn người chiến thắng cho cuộc thi (PUT /api/contests/entries/:entryId/winner) [UI-ADMIN-0116] | Critical | Untested |
| 117 | `UI-ADMIN-0117` | Admin [Phục hồi lỗi Server 500 / Timeout mạng] — Tab Contests: chấm chọn người chiến thắng cho cuộc thi (PUT /api/contests/entries/:entryId/winner) [UI-ADMIN-0117] | Critical | Untested |
| 118 | `UI-ADMIN-0118` | Admin [Hết hạn phiên 401 (Silent Refresh) & Chặn mất quyền 403] — Tab Contests: chấm chọn người chiến thắng cho cuộc thi (PUT /api/contests/entries/:entryId/winner) [UI-ADMIN-0118] | Critical | Untested |
| 119 | `UI-ADMIN-0119` | Admin [Biên dữ liệu Unicode dài & Chống XSS (<script> / javascript:)] — Tab Contests: chấm chọn người chiến thắng cho cuộc thi (PUT /api/contests/entries/:entryId/winner) [UI-ADMIN-0119] | Major | Untested |
| 120 | `UI-ADMIN-0120` | Admin [Điều hướng Bàn phím (Tab/Enter/Escape) & Khung nhìn Mobile 360x800] — Tab Contests: chấm chọn người chiến thắng cho cuộc thi (PUT /api/contests/entries/:entryId/winner) [UI-ADMIN-0120] | Major | Untested |
| 121 | `UI-ADMIN-0121` | Admin [Kịch bản chuẩn (Happy Path 200/201)] — Tab Announcements: phát hành bản tin công bố mới qua AdminAnnouncementModal [UI-ADMIN-0121] | Critical | Untested |
| 122 | `UI-ADMIN-0122` | Admin [Phục hồi lỗi Server 500 / Timeout mạng] — Tab Announcements: phát hành bản tin công bố mới qua AdminAnnouncementModal [UI-ADMIN-0122] | Critical | Untested |
| 123 | `UI-ADMIN-0123` | Admin [Hết hạn phiên 401 (Silent Refresh) & Chặn mất quyền 403] — Tab Announcements: phát hành bản tin công bố mới qua AdminAnnouncementModal [UI-ADMIN-0123] | Critical | Untested |
| 124 | `UI-ADMIN-0124` | Admin [Biên dữ liệu Unicode dài & Chống XSS (<script> / javascript:)] — Tab Announcements: phát hành bản tin công bố mới qua AdminAnnouncementModal [UI-ADMIN-0124] | Major | Untested |
| 125 | `UI-ADMIN-0125` | Admin [Điều hướng Bàn phím (Tab/Enter/Escape) & Khung nhìn Mobile 360x800] — Tab Announcements: phát hành bản tin công bố mới qua AdminAnnouncementModal [UI-ADMIN-0125] | Major | Untested |
| 126 | `UI-ADMIN-0126` | Admin [Kịch bản chuẩn (Happy Path 200/201)] — Tab Announcements: gỡ bỏ bản tin thông báo (DELETE /api/announcements/:id) [UI-ADMIN-0126] | Critical | Untested |
| 127 | `UI-ADMIN-0127` | Admin [Phục hồi lỗi Server 500 / Timeout mạng] — Tab Announcements: gỡ bỏ bản tin thông báo (DELETE /api/announcements/:id) [UI-ADMIN-0127] | Critical | Untested |
| 128 | `UI-ADMIN-0128` | Admin [Hết hạn phiên 401 (Silent Refresh) & Chặn mất quyền 403] — Tab Announcements: gỡ bỏ bản tin thông báo (DELETE /api/announcements/:id) [UI-ADMIN-0128] | Critical | Untested |
| 129 | `UI-ADMIN-0129` | Admin [Biên dữ liệu Unicode dài & Chống XSS (<script> / javascript:)] — Tab Announcements: gỡ bỏ bản tin thông báo (DELETE /api/announcements/:id) [UI-ADMIN-0129] | Major | Untested |
| 130 | `UI-ADMIN-0130` | Admin [Điều hướng Bàn phím (Tab/Enter/Escape) & Khung nhìn Mobile 360x800] — Tab Announcements: gỡ bỏ bản tin thông báo (DELETE /api/announcements/:id) [UI-ADMIN-0130] | Major | Untested |
| 131 | `UI-ADMIN-0131` | Admin [Kịch bản chuẩn (Happy Path 200/201)] — Tab Feedback: tải và lọc danh sách góp ý theo phân loại (ALL / RECIPE / SITE) [UI-ADMIN-0131] | Critical | Untested |
| 132 | `UI-ADMIN-0132` | Admin [Phục hồi lỗi Server 500 / Timeout mạng] — Tab Feedback: tải và lọc danh sách góp ý theo phân loại (ALL / RECIPE / SITE) [UI-ADMIN-0132] | Critical | Untested |
| 133 | `UI-ADMIN-0133` | Admin [Hết hạn phiên 401 (Silent Refresh) & Chặn mất quyền 403] — Tab Feedback: tải và lọc danh sách góp ý theo phân loại (ALL / RECIPE / SITE) [UI-ADMIN-0133] | Critical | Untested |
| 134 | `UI-ADMIN-0134` | Admin [Biên dữ liệu Unicode dài & Chống XSS (<script> / javascript:)] — Tab Feedback: tải và lọc danh sách góp ý theo phân loại (ALL / RECIPE / SITE) [UI-ADMIN-0134] | Major | Untested |
| 135 | `UI-ADMIN-0135` | Admin [Điều hướng Bàn phím (Tab/Enter/Escape) & Khung nhìn Mobile 360x800] — Tab Feedback: tải và lọc danh sách góp ý theo phân loại (ALL / RECIPE / SITE) [UI-ADMIN-0135] | Major | Untested |
| 136 | `UI-ADMIN-0136` | Admin [Kịch bản chuẩn (Happy Path 200/201)] — Tab Feedback: xóa góp ý vi phạm khỏi danh sách (DELETE /api/feedbacks/:id) [UI-ADMIN-0136] | Critical | Untested |
| 137 | `UI-ADMIN-0137` | Admin [Phục hồi lỗi Server 500 / Timeout mạng] — Tab Feedback: xóa góp ý vi phạm khỏi danh sách (DELETE /api/feedbacks/:id) [UI-ADMIN-0137] | Critical | Untested |
| 138 | `UI-ADMIN-0138` | Admin [Hết hạn phiên 401 (Silent Refresh) & Chặn mất quyền 403] — Tab Feedback: xóa góp ý vi phạm khỏi danh sách (DELETE /api/feedbacks/:id) [UI-ADMIN-0138] | Critical | Untested |
| 139 | `UI-ADMIN-0139` | Admin [Biên dữ liệu Unicode dài & Chống XSS (<script> / javascript:)] — Tab Feedback: xóa góp ý vi phạm khỏi danh sách (DELETE /api/feedbacks/:id) [UI-ADMIN-0139] | Major | Untested |
| 140 | `UI-ADMIN-0140` | Admin [Điều hướng Bàn phím (Tab/Enter/Escape) & Khung nhìn Mobile 360x800] — Tab Feedback: xóa góp ý vi phạm khỏi danh sách (DELETE /api/feedbacks/:id) [UI-ADMIN-0140] | Major | Untested |
| 141 | `UI-ADMIN-0141` | Admin [Kịch bản chuẩn (Happy Path 200/201)] — Tab Members: tra cứu và lọc danh sách người dùng phân trang trên AdminMembersPanel [UI-ADMIN-0141] | Critical | Untested |
| 142 | `UI-ADMIN-0142` | Admin [Phục hồi lỗi Server 500 / Timeout mạng] — Tab Members: tra cứu và lọc danh sách người dùng phân trang trên AdminMembersPanel [UI-ADMIN-0142] | Critical | Untested |
| 143 | `UI-ADMIN-0143` | Admin [Hết hạn phiên 401 (Silent Refresh) & Chặn mất quyền 403] — Tab Members: tra cứu và lọc danh sách người dùng phân trang trên AdminMembersPanel [UI-ADMIN-0143] | Critical | Untested |
| 144 | `UI-ADMIN-0144` | Admin [Biên dữ liệu Unicode dài & Chống XSS (<script> / javascript:)] — Tab Members: tra cứu và lọc danh sách người dùng phân trang trên AdminMembersPanel [UI-ADMIN-0144] | Major | Untested |
| 145 | `UI-ADMIN-0145` | Admin [Điều hướng Bàn phím (Tab/Enter/Escape) & Khung nhìn Mobile 360x800] — Tab Members: tra cứu và lọc danh sách người dùng phân trang trên AdminMembersPanel [UI-ADMIN-0145] | Major | Untested |
| 146 | `UI-ADMIN-0146` | Admin [Kịch bản chuẩn (Happy Path 200/201)] — Tab Members: thay đổi vai trò tài khoản người dùng (PUT /api/users/admin/:id/role) [UI-ADMIN-0146] | Critical | Untested |
| 147 | `UI-ADMIN-0147` | Admin [Phục hồi lỗi Server 500 / Timeout mạng] — Tab Members: thay đổi vai trò tài khoản người dùng (PUT /api/users/admin/:id/role) [UI-ADMIN-0147] | Critical | Untested |
| 148 | `UI-ADMIN-0148` | Admin [Hết hạn phiên 401 (Silent Refresh) & Chặn mất quyền 403] — Tab Members: thay đổi vai trò tài khoản người dùng (PUT /api/users/admin/:id/role) [UI-ADMIN-0148] | Critical | Untested |
| 149 | `UI-ADMIN-0149` | Admin [Biên dữ liệu Unicode dài & Chống XSS (<script> / javascript:)] — Tab Members: thay đổi vai trò tài khoản người dùng (PUT /api/users/admin/:id/role) [UI-ADMIN-0149] | Major | Untested |
| 150 | `UI-ADMIN-0150` | Admin [Điều hướng Bàn phím (Tab/Enter/Escape) & Khung nhìn Mobile 360x800] — Tab Members: thay đổi vai trò tài khoản người dùng (PUT /api/users/admin/:id/role) [UI-ADMIN-0150] | Major | Untested |
| 151 | `UI-ADMIN-0151` | Admin [Kịch bản chuẩn (Happy Path 200/201)] — Tab Members: khởi tạo tài khoản Resident Chef mới (POST /api/users/admin/chefs) [UI-ADMIN-0151] | Critical | Untested |
| 152 | `UI-ADMIN-0152` | Admin [Phục hồi lỗi Server 500 / Timeout mạng] — Tab Members: khởi tạo tài khoản Resident Chef mới (POST /api/users/admin/chefs) [UI-ADMIN-0152] | Critical | Untested |
| 153 | `UI-ADMIN-0153` | Admin [Hết hạn phiên 401 (Silent Refresh) & Chặn mất quyền 403] — Tab Members: khởi tạo tài khoản Resident Chef mới (POST /api/users/admin/chefs) [UI-ADMIN-0153] | Critical | Untested |
| 154 | `UI-ADMIN-0154` | Admin [Biên dữ liệu Unicode dài & Chống XSS (<script> / javascript:)] — Tab Members: khởi tạo tài khoản Resident Chef mới (POST /api/users/admin/chefs) [UI-ADMIN-0154] | Major | Untested |
| 155 | `UI-ADMIN-0155` | Admin [Điều hướng Bàn phím (Tab/Enter/Escape) & Khung nhìn Mobile 360x800] — Tab Members: khởi tạo tài khoản Resident Chef mới (POST /api/users/admin/chefs) [UI-ADMIN-0155] | Major | Untested |
| 156 | `UI-ADMIN-0156` | Admin [Kịch bản chuẩn (Happy Path 200/201)] — Điều khiển phân trang AdminPagination: chuyển trang Next/Prev/số trang và đổi pageSize (10/20/50) [UI-ADMIN-0156] | Critical | Untested |
| 157 | `UI-ADMIN-0157` | Admin [Phục hồi lỗi Server 500 / Timeout mạng] — Điều khiển phân trang AdminPagination: chuyển trang Next/Prev/số trang và đổi pageSize (10/20/50) [UI-ADMIN-0157] | Critical | Untested |
| 158 | `UI-ADMIN-0158` | Admin [Hết hạn phiên 401 (Silent Refresh) & Chặn mất quyền 403] — Điều khiển phân trang AdminPagination: chuyển trang Next/Prev/số trang và đổi pageSize (10/20/50) [UI-ADMIN-0158] | Critical | Untested |
| 159 | `UI-ADMIN-0159` | Admin [Biên dữ liệu Unicode dài & Chống XSS (<script> / javascript:)] — Điều khiển phân trang AdminPagination: chuyển trang Next/Prev/số trang và đổi pageSize (10/20/50) [UI-ADMIN-0159] | Major | Untested |
| 160 | `UI-ADMIN-0160` | Admin [Điều hướng Bàn phím (Tab/Enter/Escape) & Khung nhìn Mobile 360x800] — Điều khiển phân trang AdminPagination: chuyển trang Next/Prev/số trang và đổi pageSize (10/20/50) [UI-ADMIN-0160] | Major | Untested |
| 161 | `UI-ADMIN-0161` | Admin [Kịch bản chuẩn (Happy Path 200/201)] — Chống race condition (listRequestIdRef) khi chuyển trang hoặc đổi tab liên tiếp tốc độ cao [UI-ADMIN-0161] | Critical | Untested |
| 162 | `UI-ADMIN-0162` | Admin [Phục hồi lỗi Server 500 / Timeout mạng] — Chống race condition (listRequestIdRef) khi chuyển trang hoặc đổi tab liên tiếp tốc độ cao [UI-ADMIN-0162] | Critical | Untested |
| 163 | `UI-ADMIN-0163` | Admin [Hết hạn phiên 401 (Silent Refresh) & Chặn mất quyền 403] — Chống race condition (listRequestIdRef) khi chuyển trang hoặc đổi tab liên tiếp tốc độ cao [UI-ADMIN-0163] | Critical | Untested |
| 164 | `UI-ADMIN-0164` | Admin [Biên dữ liệu Unicode dài & Chống XSS (<script> / javascript:)] — Chống race condition (listRequestIdRef) khi chuyển trang hoặc đổi tab liên tiếp tốc độ cao [UI-ADMIN-0164] | Major | Untested |
| 165 | `UI-ADMIN-0165` | Admin [Điều hướng Bàn phím (Tab/Enter/Escape) & Khung nhìn Mobile 360x800] — Chống race condition (listRequestIdRef) khi chuyển trang hoặc đổi tab liên tiếp tốc độ cao [UI-ADMIN-0165] | Major | Untested |
| 166 | `UI-ADMIN-0166` | Admin [Kịch bản chuẩn (Happy Path 200/201)] — Tab Notifications: kiểm tra push-status và phát thông báo Broadcast tới nhóm đối tượng mục tiêu [UI-ADMIN-0166] | Critical | Untested |
| 167 | `UI-ADMIN-0167` | Admin [Phục hồi lỗi Server 500 / Timeout mạng] — Tab Notifications: kiểm tra push-status và phát thông báo Broadcast tới nhóm đối tượng mục tiêu [UI-ADMIN-0167] | Critical | Untested |
| 168 | `UI-ADMIN-0168` | Admin [Hết hạn phiên 401 (Silent Refresh) & Chặn mất quyền 403] — Tab Notifications: kiểm tra push-status và phát thông báo Broadcast tới nhóm đối tượng mục tiêu [UI-ADMIN-0168] | Critical | Untested |
| 169 | `UI-ADMIN-0169` | Admin [Biên dữ liệu Unicode dài & Chống XSS (<script> / javascript:)] — Tab Notifications: kiểm tra push-status và phát thông báo Broadcast tới nhóm đối tượng mục tiêu [UI-ADMIN-0169] | Major | Untested |
| 170 | `UI-ADMIN-0170` | Admin [Điều hướng Bàn phím (Tab/Enter/Escape) & Khung nhìn Mobile 360x800] — Tab Notifications: kiểm tra push-status và phát thông báo Broadcast tới nhóm đối tượng mục tiêu [UI-ADMIN-0170] | Major | Untested |
| 171 | `UI-ADMIN-0171` | Admin [Kịch bản chuẩn (Happy Path 200/201)] — Tab Notifications: tạo lịch gửi thông báo định kỳ mới trong AdminRecurringSchedulesSection [UI-ADMIN-0171] | Critical | Untested |
| 172 | `UI-ADMIN-0172` | Admin [Phục hồi lỗi Server 500 / Timeout mạng] — Tab Notifications: tạo lịch gửi thông báo định kỳ mới trong AdminRecurringSchedulesSection [UI-ADMIN-0172] | Critical | Untested |
| 173 | `UI-ADMIN-0173` | Admin [Hết hạn phiên 401 (Silent Refresh) & Chặn mất quyền 403] — Tab Notifications: tạo lịch gửi thông báo định kỳ mới trong AdminRecurringSchedulesSection [UI-ADMIN-0173] | Critical | Untested |
| 174 | `UI-ADMIN-0174` | Admin [Biên dữ liệu Unicode dài & Chống XSS (<script> / javascript:)] — Tab Notifications: tạo lịch gửi thông báo định kỳ mới trong AdminRecurringSchedulesSection [UI-ADMIN-0174] | Major | Untested |
| 175 | `UI-ADMIN-0175` | Admin [Điều hướng Bàn phím (Tab/Enter/Escape) & Khung nhìn Mobile 360x800] — Tab Notifications: tạo lịch gửi thông báo định kỳ mới trong AdminRecurringSchedulesSection [UI-ADMIN-0175] | Major | Untested |
| 176 | `UI-ADMIN-0176` | Admin [Kịch bản chuẩn (Happy Path 200/201)] — Tab Notifications: bật/tắt (PATCH), kích hoạt chạy ngay (POST run-now) và xóa lịch định kỳ [UI-ADMIN-0176] | Critical | Untested |
| 177 | `UI-ADMIN-0177` | Admin [Phục hồi lỗi Server 500 / Timeout mạng] — Tab Notifications: bật/tắt (PATCH), kích hoạt chạy ngay (POST run-now) và xóa lịch định kỳ [UI-ADMIN-0177] | Critical | Untested |
| 178 | `UI-ADMIN-0178` | Admin [Hết hạn phiên 401 (Silent Refresh) & Chặn mất quyền 403] — Tab Notifications: bật/tắt (PATCH), kích hoạt chạy ngay (POST run-now) và xóa lịch định kỳ [UI-ADMIN-0178] | Critical | Untested |
| 179 | `UI-ADMIN-0179` | Admin [Biên dữ liệu Unicode dài & Chống XSS (<script> / javascript:)] — Tab Notifications: bật/tắt (PATCH), kích hoạt chạy ngay (POST run-now) và xóa lịch định kỳ [UI-ADMIN-0179] | Major | Untested |
| 180 | `UI-ADMIN-0180` | Admin [Điều hướng Bàn phím (Tab/Enter/Escape) & Khung nhìn Mobile 360x800] — Tab Notifications: bật/tắt (PATCH), kích hoạt chạy ngay (POST run-now) và xóa lịch định kỳ [UI-ADMIN-0180] | Major | Untested |

## Chi tiết test case (đủ 14 phần tử)

### 1. UI-ADMIN-0001 — /admin?tab=overview [ADMIN] — ADMIN mở trực tiếp URL /admin?tab=overview [UI-ADMIN-0001]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 1 |
| 2 | **ID/Mã kiểm thử** | UI-ADMIN-0001 |
| 3 | **Tên kiểm thử** | /admin?tab=overview [ADMIN] — ADMIN mở trực tiếp URL /admin?tab=overview [UI-ADMIN-0001] |
| 4 | **Mô tả kiểm thử** | Kiểm thử đồng bộ tab và phân quyền cho tab 'overview' (Tổng quan KPI & doanh thu 10/90) với ADMIN. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Admin API qua Gateway hoặc mock phân trang PagedResult; kiểm thử chặt quyền ADMIN vs MEMBER/CHEF/Guest. |
| 6 | **Các bước thực hiện** | 1. Khởi tạo phiên ADMIN.<br>2. Truy cập trực tiếp /admin?tab=overview.<br>3. Kiểm tra tab đang active, lời gọi GET /api/users/admin/revenue + summary counts và DOM. |
| 7 | **Dữ liệu để kiểm thử** | tab='overview'; actor='ADMIN'; targetApi='GET /api/users/admin/revenue + summary counts' |
| 8 | **Kết quả mong đợi** | Tab 'overview' (Tổng quan KPI & doanh thu 10/90) được kích hoạt đúng theo query param; gọi GET /api/users/admin/revenue + summary counts và hiển thị dữ liệu chuẩn. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu AdminDashboardPage.jsx, AdminDashboardNav.jsx, AdminMembersPanel.jsx, AdminRevenueMetrics.jsx, modals/*. |

### 2. UI-ADMIN-0002 — /admin?tab=overview [Guest] — Guest chưa đăng nhập mở /admin?tab=overview [UI-ADMIN-0002]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 2 |
| 2 | **ID/Mã kiểm thử** | UI-ADMIN-0002 |
| 3 | **Tên kiểm thử** | /admin?tab=overview [Guest] — Guest chưa đăng nhập mở /admin?tab=overview [UI-ADMIN-0002] |
| 4 | **Mô tả kiểm thử** | Kiểm thử đồng bộ tab và phân quyền cho tab 'overview' (Tổng quan KPI & doanh thu 10/90) với Guest. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Admin API qua Gateway hoặc mock phân trang PagedResult; kiểm thử chặt quyền ADMIN vs MEMBER/CHEF/Guest. |
| 6 | **Các bước thực hiện** | 1. Khởi tạo phiên Guest.<br>2. Truy cập trực tiếp /admin?tab=overview.<br>3. Kiểm tra tab đang active, lời gọi GET /api/users/admin/revenue + summary counts và DOM. |
| 7 | **Dữ liệu để kiểm thử** | tab='overview'; actor='Guest'; targetApi='GET /api/users/admin/revenue + summary counts' |
| 8 | **Kết quả mong đợi** | ProtectedRoute chặn Guest và redirect sang /login kèm state.from='/admin?tab=overview'; không phát sinh request GET /api/users/admin/revenue + summary counts. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu AdminDashboardPage.jsx, AdminDashboardNav.jsx, AdminMembersPanel.jsx, AdminRevenueMetrics.jsx, modals/*. |

### 3. UI-ADMIN-0003 — /admin?tab=overview [MEMBER] — MEMBER mở /admin?tab=overview [UI-ADMIN-0003]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 3 |
| 2 | **ID/Mã kiểm thử** | UI-ADMIN-0003 |
| 3 | **Tên kiểm thử** | /admin?tab=overview [MEMBER] — MEMBER mở /admin?tab=overview [UI-ADMIN-0003] |
| 4 | **Mô tả kiểm thử** | Kiểm thử đồng bộ tab và phân quyền cho tab 'overview' (Tổng quan KPI & doanh thu 10/90) với MEMBER. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Admin API qua Gateway hoặc mock phân trang PagedResult; kiểm thử chặt quyền ADMIN vs MEMBER/CHEF/Guest. |
| 6 | **Các bước thực hiện** | 1. Khởi tạo phiên MEMBER.<br>2. Truy cập trực tiếp /admin?tab=overview.<br>3. Kiểm tra tab đang active, lời gọi GET /api/users/admin/revenue + summary counts và DOM. |
| 7 | **Dữ liệu để kiểm thử** | tab='overview'; actor='MEMBER'; targetApi='GET /api/users/admin/revenue + summary counts' |
| 8 | **Kết quả mong đợi** | ProtectedRoute chặn role MEMBER, hiển thị ForbiddenPage (403) và tuyệt đối không gọi GET /api/users/admin/revenue + summary counts hay lộ giao diện 'overview'. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu AdminDashboardPage.jsx, AdminDashboardNav.jsx, AdminMembersPanel.jsx, AdminRevenueMetrics.jsx, modals/*. |

### 4. UI-ADMIN-0004 — /admin?tab=overview [CHEF] — CHEF mở /admin?tab=overview [UI-ADMIN-0004]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 4 |
| 2 | **ID/Mã kiểm thử** | UI-ADMIN-0004 |
| 3 | **Tên kiểm thử** | /admin?tab=overview [CHEF] — CHEF mở /admin?tab=overview [UI-ADMIN-0004] |
| 4 | **Mô tả kiểm thử** | Kiểm thử đồng bộ tab và phân quyền cho tab 'overview' (Tổng quan KPI & doanh thu 10/90) với CHEF. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Admin API qua Gateway hoặc mock phân trang PagedResult; kiểm thử chặt quyền ADMIN vs MEMBER/CHEF/Guest. |
| 6 | **Các bước thực hiện** | 1. Khởi tạo phiên CHEF.<br>2. Truy cập trực tiếp /admin?tab=overview.<br>3. Kiểm tra tab đang active, lời gọi GET /api/users/admin/revenue + summary counts và DOM. |
| 7 | **Dữ liệu để kiểm thử** | tab='overview'; actor='CHEF'; targetApi='GET /api/users/admin/revenue + summary counts' |
| 8 | **Kết quả mong đợi** | ProtectedRoute chặn role CHEF, hiển thị ForbiddenPage (403) và không gọi GET /api/users/admin/revenue + summary counts của tab 'overview'. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu AdminDashboardPage.jsx, AdminDashboardNav.jsx, AdminMembersPanel.jsx, AdminRevenueMetrics.jsx, modals/*. |

### 5. UI-ADMIN-0005 — /admin?tab=overview [ADMIN (empty dataset)] — Trạng thái rỗng (items=[] / 0 bản ghi) trên /admin?tab=overview [UI-ADMIN-0005]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 5 |
| 2 | **ID/Mã kiểm thử** | UI-ADMIN-0005 |
| 3 | **Tên kiểm thử** | /admin?tab=overview [ADMIN (empty dataset)] — Trạng thái rỗng (items=[] / 0 bản ghi) trên /admin?tab=overview [UI-ADMIN-0005] |
| 4 | **Mô tả kiểm thử** | Kiểm thử đồng bộ tab và phân quyền cho tab 'overview' (Tổng quan KPI & doanh thu 10/90) với ADMIN (empty dataset). |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Admin API qua Gateway hoặc mock phân trang PagedResult; kiểm thử chặt quyền ADMIN vs MEMBER/CHEF/Guest. |
| 6 | **Các bước thực hiện** | 1. Khởi tạo phiên ADMIN (empty dataset).<br>2. Truy cập trực tiếp /admin?tab=overview.<br>3. Kiểm tra tab đang active, lời gọi GET /api/users/admin/revenue + summary counts và DOM. |
| 7 | **Dữ liệu để kiểm thử** | tab='overview'; actor='ADMIN (empty dataset)'; targetApi='GET /api/users/admin/revenue + summary counts' |
| 8 | **Kết quả mong đợi** | Trên tab 'overview', khi GET /api/users/admin/revenue + summary counts trả tập rỗng/0 số liệu, AdminTableState hiển thị Empty State thân thiện kèm nút tạo mới/làm mới, không vỡ bảng. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu AdminDashboardPage.jsx, AdminDashboardNav.jsx, AdminMembersPanel.jsx, AdminRevenueMetrics.jsx, modals/*. |

### 6. UI-ADMIN-0006 — /admin?tab=recipes [ADMIN] — ADMIN mở trực tiếp URL /admin?tab=recipes [UI-ADMIN-0006]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 6 |
| 2 | **ID/Mã kiểm thử** | UI-ADMIN-0006 |
| 3 | **Tên kiểm thử** | /admin?tab=recipes [ADMIN] — ADMIN mở trực tiếp URL /admin?tab=recipes [UI-ADMIN-0006] |
| 4 | **Mô tả kiểm thử** | Kiểm thử đồng bộ tab và phân quyền cho tab 'recipes' (Quản trị công thức (Paged + CRUD)) với ADMIN. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Admin API qua Gateway hoặc mock phân trang PagedResult; kiểm thử chặt quyền ADMIN vs MEMBER/CHEF/Guest. |
| 6 | **Các bước thực hiện** | 1. Khởi tạo phiên ADMIN.<br>2. Truy cập trực tiếp /admin?tab=recipes.<br>3. Kiểm tra tab đang active, lời gọi GET /api/recipes?page=1&pageSize=10 và DOM. |
| 7 | **Dữ liệu để kiểm thử** | tab='recipes'; actor='ADMIN'; targetApi='GET /api/recipes?page=1&pageSize=10' |
| 8 | **Kết quả mong đợi** | Tab 'recipes' (Quản trị công thức (Paged + CRUD)) được kích hoạt đúng theo query param; gọi GET /api/recipes?page=1&pageSize=10 và hiển thị dữ liệu chuẩn. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu AdminDashboardPage.jsx, AdminDashboardNav.jsx, AdminMembersPanel.jsx, AdminRevenueMetrics.jsx, modals/*. |

### 7. UI-ADMIN-0007 — /admin?tab=recipes [Guest] — Guest chưa đăng nhập mở /admin?tab=recipes [UI-ADMIN-0007]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 7 |
| 2 | **ID/Mã kiểm thử** | UI-ADMIN-0007 |
| 3 | **Tên kiểm thử** | /admin?tab=recipes [Guest] — Guest chưa đăng nhập mở /admin?tab=recipes [UI-ADMIN-0007] |
| 4 | **Mô tả kiểm thử** | Kiểm thử đồng bộ tab và phân quyền cho tab 'recipes' (Quản trị công thức (Paged + CRUD)) với Guest. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Admin API qua Gateway hoặc mock phân trang PagedResult; kiểm thử chặt quyền ADMIN vs MEMBER/CHEF/Guest. |
| 6 | **Các bước thực hiện** | 1. Khởi tạo phiên Guest.<br>2. Truy cập trực tiếp /admin?tab=recipes.<br>3. Kiểm tra tab đang active, lời gọi GET /api/recipes?page=1&pageSize=10 và DOM. |
| 7 | **Dữ liệu để kiểm thử** | tab='recipes'; actor='Guest'; targetApi='GET /api/recipes?page=1&pageSize=10' |
| 8 | **Kết quả mong đợi** | ProtectedRoute chặn Guest và redirect sang /login kèm state.from='/admin?tab=recipes'; không phát sinh request GET /api/recipes?page=1&pageSize=10. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu AdminDashboardPage.jsx, AdminDashboardNav.jsx, AdminMembersPanel.jsx, AdminRevenueMetrics.jsx, modals/*. |

### 8. UI-ADMIN-0008 — /admin?tab=recipes [MEMBER] — MEMBER mở /admin?tab=recipes [UI-ADMIN-0008]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 8 |
| 2 | **ID/Mã kiểm thử** | UI-ADMIN-0008 |
| 3 | **Tên kiểm thử** | /admin?tab=recipes [MEMBER] — MEMBER mở /admin?tab=recipes [UI-ADMIN-0008] |
| 4 | **Mô tả kiểm thử** | Kiểm thử đồng bộ tab và phân quyền cho tab 'recipes' (Quản trị công thức (Paged + CRUD)) với MEMBER. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Admin API qua Gateway hoặc mock phân trang PagedResult; kiểm thử chặt quyền ADMIN vs MEMBER/CHEF/Guest. |
| 6 | **Các bước thực hiện** | 1. Khởi tạo phiên MEMBER.<br>2. Truy cập trực tiếp /admin?tab=recipes.<br>3. Kiểm tra tab đang active, lời gọi GET /api/recipes?page=1&pageSize=10 và DOM. |
| 7 | **Dữ liệu để kiểm thử** | tab='recipes'; actor='MEMBER'; targetApi='GET /api/recipes?page=1&pageSize=10' |
| 8 | **Kết quả mong đợi** | ProtectedRoute chặn role MEMBER, hiển thị ForbiddenPage (403) và tuyệt đối không gọi GET /api/recipes?page=1&pageSize=10 hay lộ giao diện 'recipes'. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu AdminDashboardPage.jsx, AdminDashboardNav.jsx, AdminMembersPanel.jsx, AdminRevenueMetrics.jsx, modals/*. |

### 9. UI-ADMIN-0009 — /admin?tab=recipes [CHEF] — CHEF mở /admin?tab=recipes [UI-ADMIN-0009]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 9 |
| 2 | **ID/Mã kiểm thử** | UI-ADMIN-0009 |
| 3 | **Tên kiểm thử** | /admin?tab=recipes [CHEF] — CHEF mở /admin?tab=recipes [UI-ADMIN-0009] |
| 4 | **Mô tả kiểm thử** | Kiểm thử đồng bộ tab và phân quyền cho tab 'recipes' (Quản trị công thức (Paged + CRUD)) với CHEF. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Admin API qua Gateway hoặc mock phân trang PagedResult; kiểm thử chặt quyền ADMIN vs MEMBER/CHEF/Guest. |
| 6 | **Các bước thực hiện** | 1. Khởi tạo phiên CHEF.<br>2. Truy cập trực tiếp /admin?tab=recipes.<br>3. Kiểm tra tab đang active, lời gọi GET /api/recipes?page=1&pageSize=10 và DOM. |
| 7 | **Dữ liệu để kiểm thử** | tab='recipes'; actor='CHEF'; targetApi='GET /api/recipes?page=1&pageSize=10' |
| 8 | **Kết quả mong đợi** | ProtectedRoute chặn role CHEF, hiển thị ForbiddenPage (403) và không gọi GET /api/recipes?page=1&pageSize=10 của tab 'recipes'. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu AdminDashboardPage.jsx, AdminDashboardNav.jsx, AdminMembersPanel.jsx, AdminRevenueMetrics.jsx, modals/*. |

### 10. UI-ADMIN-0010 — /admin?tab=recipes [ADMIN (empty dataset)] — Trạng thái rỗng (items=[] / 0 bản ghi) trên /admin?tab=recipes [UI-ADMIN-0010]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 10 |
| 2 | **ID/Mã kiểm thử** | UI-ADMIN-0010 |
| 3 | **Tên kiểm thử** | /admin?tab=recipes [ADMIN (empty dataset)] — Trạng thái rỗng (items=[] / 0 bản ghi) trên /admin?tab=recipes [UI-ADMIN-0010] |
| 4 | **Mô tả kiểm thử** | Kiểm thử đồng bộ tab và phân quyền cho tab 'recipes' (Quản trị công thức (Paged + CRUD)) với ADMIN (empty dataset). |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Admin API qua Gateway hoặc mock phân trang PagedResult; kiểm thử chặt quyền ADMIN vs MEMBER/CHEF/Guest. |
| 6 | **Các bước thực hiện** | 1. Khởi tạo phiên ADMIN (empty dataset).<br>2. Truy cập trực tiếp /admin?tab=recipes.<br>3. Kiểm tra tab đang active, lời gọi GET /api/recipes?page=1&pageSize=10 và DOM. |
| 7 | **Dữ liệu để kiểm thử** | tab='recipes'; actor='ADMIN (empty dataset)'; targetApi='GET /api/recipes?page=1&pageSize=10' |
| 8 | **Kết quả mong đợi** | Trên tab 'recipes', khi GET /api/recipes?page=1&pageSize=10 trả tập rỗng/0 số liệu, AdminTableState hiển thị Empty State thân thiện kèm nút tạo mới/làm mới, không vỡ bảng. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu AdminDashboardPage.jsx, AdminDashboardNav.jsx, AdminMembersPanel.jsx, AdminRevenueMetrics.jsx, modals/*. |

### 11. UI-ADMIN-0011 — /admin?tab=tips [ADMIN] — ADMIN mở trực tiếp URL /admin?tab=tips [UI-ADMIN-0011]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 11 |
| 2 | **ID/Mã kiểm thử** | UI-ADMIN-0011 |
| 3 | **Tên kiểm thử** | /admin?tab=tips [ADMIN] — ADMIN mở trực tiếp URL /admin?tab=tips [UI-ADMIN-0011] |
| 4 | **Mô tả kiểm thử** | Kiểm thử đồng bộ tab và phân quyền cho tab 'tips' (Quản trị mẹo nấu ăn (Paged + CRUD)) với ADMIN. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Admin API qua Gateway hoặc mock phân trang PagedResult; kiểm thử chặt quyền ADMIN vs MEMBER/CHEF/Guest. |
| 6 | **Các bước thực hiện** | 1. Khởi tạo phiên ADMIN.<br>2. Truy cập trực tiếp /admin?tab=tips.<br>3. Kiểm tra tab đang active, lời gọi GET /api/tips?page=1&pageSize=10 và DOM. |
| 7 | **Dữ liệu để kiểm thử** | tab='tips'; actor='ADMIN'; targetApi='GET /api/tips?page=1&pageSize=10' |
| 8 | **Kết quả mong đợi** | Tab 'tips' (Quản trị mẹo nấu ăn (Paged + CRUD)) được kích hoạt đúng theo query param; gọi GET /api/tips?page=1&pageSize=10 và hiển thị dữ liệu chuẩn. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu AdminDashboardPage.jsx, AdminDashboardNav.jsx, AdminMembersPanel.jsx, AdminRevenueMetrics.jsx, modals/*. |

### 12. UI-ADMIN-0012 — /admin?tab=tips [Guest] — Guest chưa đăng nhập mở /admin?tab=tips [UI-ADMIN-0012]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 12 |
| 2 | **ID/Mã kiểm thử** | UI-ADMIN-0012 |
| 3 | **Tên kiểm thử** | /admin?tab=tips [Guest] — Guest chưa đăng nhập mở /admin?tab=tips [UI-ADMIN-0012] |
| 4 | **Mô tả kiểm thử** | Kiểm thử đồng bộ tab và phân quyền cho tab 'tips' (Quản trị mẹo nấu ăn (Paged + CRUD)) với Guest. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Admin API qua Gateway hoặc mock phân trang PagedResult; kiểm thử chặt quyền ADMIN vs MEMBER/CHEF/Guest. |
| 6 | **Các bước thực hiện** | 1. Khởi tạo phiên Guest.<br>2. Truy cập trực tiếp /admin?tab=tips.<br>3. Kiểm tra tab đang active, lời gọi GET /api/tips?page=1&pageSize=10 và DOM. |
| 7 | **Dữ liệu để kiểm thử** | tab='tips'; actor='Guest'; targetApi='GET /api/tips?page=1&pageSize=10' |
| 8 | **Kết quả mong đợi** | ProtectedRoute chặn Guest và redirect sang /login kèm state.from='/admin?tab=tips'; không phát sinh request GET /api/tips?page=1&pageSize=10. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu AdminDashboardPage.jsx, AdminDashboardNav.jsx, AdminMembersPanel.jsx, AdminRevenueMetrics.jsx, modals/*. |

### 13. UI-ADMIN-0013 — /admin?tab=tips [MEMBER] — MEMBER mở /admin?tab=tips [UI-ADMIN-0013]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 13 |
| 2 | **ID/Mã kiểm thử** | UI-ADMIN-0013 |
| 3 | **Tên kiểm thử** | /admin?tab=tips [MEMBER] — MEMBER mở /admin?tab=tips [UI-ADMIN-0013] |
| 4 | **Mô tả kiểm thử** | Kiểm thử đồng bộ tab và phân quyền cho tab 'tips' (Quản trị mẹo nấu ăn (Paged + CRUD)) với MEMBER. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Admin API qua Gateway hoặc mock phân trang PagedResult; kiểm thử chặt quyền ADMIN vs MEMBER/CHEF/Guest. |
| 6 | **Các bước thực hiện** | 1. Khởi tạo phiên MEMBER.<br>2. Truy cập trực tiếp /admin?tab=tips.<br>3. Kiểm tra tab đang active, lời gọi GET /api/tips?page=1&pageSize=10 và DOM. |
| 7 | **Dữ liệu để kiểm thử** | tab='tips'; actor='MEMBER'; targetApi='GET /api/tips?page=1&pageSize=10' |
| 8 | **Kết quả mong đợi** | ProtectedRoute chặn role MEMBER, hiển thị ForbiddenPage (403) và tuyệt đối không gọi GET /api/tips?page=1&pageSize=10 hay lộ giao diện 'tips'. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu AdminDashboardPage.jsx, AdminDashboardNav.jsx, AdminMembersPanel.jsx, AdminRevenueMetrics.jsx, modals/*. |

### 14. UI-ADMIN-0014 — /admin?tab=tips [CHEF] — CHEF mở /admin?tab=tips [UI-ADMIN-0014]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 14 |
| 2 | **ID/Mã kiểm thử** | UI-ADMIN-0014 |
| 3 | **Tên kiểm thử** | /admin?tab=tips [CHEF] — CHEF mở /admin?tab=tips [UI-ADMIN-0014] |
| 4 | **Mô tả kiểm thử** | Kiểm thử đồng bộ tab và phân quyền cho tab 'tips' (Quản trị mẹo nấu ăn (Paged + CRUD)) với CHEF. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Admin API qua Gateway hoặc mock phân trang PagedResult; kiểm thử chặt quyền ADMIN vs MEMBER/CHEF/Guest. |
| 6 | **Các bước thực hiện** | 1. Khởi tạo phiên CHEF.<br>2. Truy cập trực tiếp /admin?tab=tips.<br>3. Kiểm tra tab đang active, lời gọi GET /api/tips?page=1&pageSize=10 và DOM. |
| 7 | **Dữ liệu để kiểm thử** | tab='tips'; actor='CHEF'; targetApi='GET /api/tips?page=1&pageSize=10' |
| 8 | **Kết quả mong đợi** | ProtectedRoute chặn role CHEF, hiển thị ForbiddenPage (403) và không gọi GET /api/tips?page=1&pageSize=10 của tab 'tips'. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu AdminDashboardPage.jsx, AdminDashboardNav.jsx, AdminMembersPanel.jsx, AdminRevenueMetrics.jsx, modals/*. |

### 15. UI-ADMIN-0015 — /admin?tab=tips [ADMIN (empty dataset)] — Trạng thái rỗng (items=[] / 0 bản ghi) trên /admin?tab=tips [UI-ADMIN-0015]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 15 |
| 2 | **ID/Mã kiểm thử** | UI-ADMIN-0015 |
| 3 | **Tên kiểm thử** | /admin?tab=tips [ADMIN (empty dataset)] — Trạng thái rỗng (items=[] / 0 bản ghi) trên /admin?tab=tips [UI-ADMIN-0015] |
| 4 | **Mô tả kiểm thử** | Kiểm thử đồng bộ tab và phân quyền cho tab 'tips' (Quản trị mẹo nấu ăn (Paged + CRUD)) với ADMIN (empty dataset). |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Admin API qua Gateway hoặc mock phân trang PagedResult; kiểm thử chặt quyền ADMIN vs MEMBER/CHEF/Guest. |
| 6 | **Các bước thực hiện** | 1. Khởi tạo phiên ADMIN (empty dataset).<br>2. Truy cập trực tiếp /admin?tab=tips.<br>3. Kiểm tra tab đang active, lời gọi GET /api/tips?page=1&pageSize=10 và DOM. |
| 7 | **Dữ liệu để kiểm thử** | tab='tips'; actor='ADMIN (empty dataset)'; targetApi='GET /api/tips?page=1&pageSize=10' |
| 8 | **Kết quả mong đợi** | Trên tab 'tips', khi GET /api/tips?page=1&pageSize=10 trả tập rỗng/0 số liệu, AdminTableState hiển thị Empty State thân thiện kèm nút tạo mới/làm mới, không vỡ bảng. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu AdminDashboardPage.jsx, AdminDashboardNav.jsx, AdminMembersPanel.jsx, AdminRevenueMetrics.jsx, modals/*. |

### 16. UI-ADMIN-0016 — /admin?tab=contests [ADMIN] — ADMIN mở trực tiếp URL /admin?tab=contests [UI-ADMIN-0016]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 16 |
| 2 | **ID/Mã kiểm thử** | UI-ADMIN-0016 |
| 3 | **Tên kiểm thử** | /admin?tab=contests [ADMIN] — ADMIN mở trực tiếp URL /admin?tab=contests [UI-ADMIN-0016] |
| 4 | **Mô tả kiểm thử** | Kiểm thử đồng bộ tab và phân quyền cho tab 'contests' (Quản trị cuộc thi & chọn Winner) với ADMIN. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Admin API qua Gateway hoặc mock phân trang PagedResult; kiểm thử chặt quyền ADMIN vs MEMBER/CHEF/Guest. |
| 6 | **Các bước thực hiện** | 1. Khởi tạo phiên ADMIN.<br>2. Truy cập trực tiếp /admin?tab=contests.<br>3. Kiểm tra tab đang active, lời gọi GET /api/contests?page=1&pageSize=10 và DOM. |
| 7 | **Dữ liệu để kiểm thử** | tab='contests'; actor='ADMIN'; targetApi='GET /api/contests?page=1&pageSize=10' |
| 8 | **Kết quả mong đợi** | Tab 'contests' (Quản trị cuộc thi & chọn Winner) được kích hoạt đúng theo query param; gọi GET /api/contests?page=1&pageSize=10 và hiển thị dữ liệu chuẩn. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu AdminDashboardPage.jsx, AdminDashboardNav.jsx, AdminMembersPanel.jsx, AdminRevenueMetrics.jsx, modals/*. |

### 17. UI-ADMIN-0017 — /admin?tab=contests [Guest] — Guest chưa đăng nhập mở /admin?tab=contests [UI-ADMIN-0017]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 17 |
| 2 | **ID/Mã kiểm thử** | UI-ADMIN-0017 |
| 3 | **Tên kiểm thử** | /admin?tab=contests [Guest] — Guest chưa đăng nhập mở /admin?tab=contests [UI-ADMIN-0017] |
| 4 | **Mô tả kiểm thử** | Kiểm thử đồng bộ tab và phân quyền cho tab 'contests' (Quản trị cuộc thi & chọn Winner) với Guest. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Admin API qua Gateway hoặc mock phân trang PagedResult; kiểm thử chặt quyền ADMIN vs MEMBER/CHEF/Guest. |
| 6 | **Các bước thực hiện** | 1. Khởi tạo phiên Guest.<br>2. Truy cập trực tiếp /admin?tab=contests.<br>3. Kiểm tra tab đang active, lời gọi GET /api/contests?page=1&pageSize=10 và DOM. |
| 7 | **Dữ liệu để kiểm thử** | tab='contests'; actor='Guest'; targetApi='GET /api/contests?page=1&pageSize=10' |
| 8 | **Kết quả mong đợi** | ProtectedRoute chặn Guest và redirect sang /login kèm state.from='/admin?tab=contests'; không phát sinh request GET /api/contests?page=1&pageSize=10. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu AdminDashboardPage.jsx, AdminDashboardNav.jsx, AdminMembersPanel.jsx, AdminRevenueMetrics.jsx, modals/*. |

### 18. UI-ADMIN-0018 — /admin?tab=contests [MEMBER] — MEMBER mở /admin?tab=contests [UI-ADMIN-0018]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 18 |
| 2 | **ID/Mã kiểm thử** | UI-ADMIN-0018 |
| 3 | **Tên kiểm thử** | /admin?tab=contests [MEMBER] — MEMBER mở /admin?tab=contests [UI-ADMIN-0018] |
| 4 | **Mô tả kiểm thử** | Kiểm thử đồng bộ tab và phân quyền cho tab 'contests' (Quản trị cuộc thi & chọn Winner) với MEMBER. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Admin API qua Gateway hoặc mock phân trang PagedResult; kiểm thử chặt quyền ADMIN vs MEMBER/CHEF/Guest. |
| 6 | **Các bước thực hiện** | 1. Khởi tạo phiên MEMBER.<br>2. Truy cập trực tiếp /admin?tab=contests.<br>3. Kiểm tra tab đang active, lời gọi GET /api/contests?page=1&pageSize=10 và DOM. |
| 7 | **Dữ liệu để kiểm thử** | tab='contests'; actor='MEMBER'; targetApi='GET /api/contests?page=1&pageSize=10' |
| 8 | **Kết quả mong đợi** | ProtectedRoute chặn role MEMBER, hiển thị ForbiddenPage (403) và tuyệt đối không gọi GET /api/contests?page=1&pageSize=10 hay lộ giao diện 'contests'. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu AdminDashboardPage.jsx, AdminDashboardNav.jsx, AdminMembersPanel.jsx, AdminRevenueMetrics.jsx, modals/*. |

### 19. UI-ADMIN-0019 — /admin?tab=contests [CHEF] — CHEF mở /admin?tab=contests [UI-ADMIN-0019]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 19 |
| 2 | **ID/Mã kiểm thử** | UI-ADMIN-0019 |
| 3 | **Tên kiểm thử** | /admin?tab=contests [CHEF] — CHEF mở /admin?tab=contests [UI-ADMIN-0019] |
| 4 | **Mô tả kiểm thử** | Kiểm thử đồng bộ tab và phân quyền cho tab 'contests' (Quản trị cuộc thi & chọn Winner) với CHEF. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Admin API qua Gateway hoặc mock phân trang PagedResult; kiểm thử chặt quyền ADMIN vs MEMBER/CHEF/Guest. |
| 6 | **Các bước thực hiện** | 1. Khởi tạo phiên CHEF.<br>2. Truy cập trực tiếp /admin?tab=contests.<br>3. Kiểm tra tab đang active, lời gọi GET /api/contests?page=1&pageSize=10 và DOM. |
| 7 | **Dữ liệu để kiểm thử** | tab='contests'; actor='CHEF'; targetApi='GET /api/contests?page=1&pageSize=10' |
| 8 | **Kết quả mong đợi** | ProtectedRoute chặn role CHEF, hiển thị ForbiddenPage (403) và không gọi GET /api/contests?page=1&pageSize=10 của tab 'contests'. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu AdminDashboardPage.jsx, AdminDashboardNav.jsx, AdminMembersPanel.jsx, AdminRevenueMetrics.jsx, modals/*. |

### 20. UI-ADMIN-0020 — /admin?tab=contests [ADMIN (empty dataset)] — Trạng thái rỗng (items=[] / 0 bản ghi) trên /admin?tab=contests [UI-ADMIN-0020]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 20 |
| 2 | **ID/Mã kiểm thử** | UI-ADMIN-0020 |
| 3 | **Tên kiểm thử** | /admin?tab=contests [ADMIN (empty dataset)] — Trạng thái rỗng (items=[] / 0 bản ghi) trên /admin?tab=contests [UI-ADMIN-0020] |
| 4 | **Mô tả kiểm thử** | Kiểm thử đồng bộ tab và phân quyền cho tab 'contests' (Quản trị cuộc thi & chọn Winner) với ADMIN (empty dataset). |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Admin API qua Gateway hoặc mock phân trang PagedResult; kiểm thử chặt quyền ADMIN vs MEMBER/CHEF/Guest. |
| 6 | **Các bước thực hiện** | 1. Khởi tạo phiên ADMIN (empty dataset).<br>2. Truy cập trực tiếp /admin?tab=contests.<br>3. Kiểm tra tab đang active, lời gọi GET /api/contests?page=1&pageSize=10 và DOM. |
| 7 | **Dữ liệu để kiểm thử** | tab='contests'; actor='ADMIN (empty dataset)'; targetApi='GET /api/contests?page=1&pageSize=10' |
| 8 | **Kết quả mong đợi** | Trên tab 'contests', khi GET /api/contests?page=1&pageSize=10 trả tập rỗng/0 số liệu, AdminTableState hiển thị Empty State thân thiện kèm nút tạo mới/làm mới, không vỡ bảng. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu AdminDashboardPage.jsx, AdminDashboardNav.jsx, AdminMembersPanel.jsx, AdminRevenueMetrics.jsx, modals/*. |

### 21. UI-ADMIN-0021 — /admin?tab=announcements [ADMIN] — ADMIN mở trực tiếp URL /admin?tab=announcements [UI-ADMIN-0021]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 21 |
| 2 | **ID/Mã kiểm thử** | UI-ADMIN-0021 |
| 3 | **Tên kiểm thử** | /admin?tab=announcements [ADMIN] — ADMIN mở trực tiếp URL /admin?tab=announcements [UI-ADMIN-0021] |
| 4 | **Mô tả kiểm thử** | Kiểm thử đồng bộ tab và phân quyền cho tab 'announcements' (Quản trị thông báo & công bố) với ADMIN. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Admin API qua Gateway hoặc mock phân trang PagedResult; kiểm thử chặt quyền ADMIN vs MEMBER/CHEF/Guest. |
| 6 | **Các bước thực hiện** | 1. Khởi tạo phiên ADMIN.<br>2. Truy cập trực tiếp /admin?tab=announcements.<br>3. Kiểm tra tab đang active, lời gọi GET /api/announcements?page=1&pageSize=10 và DOM. |
| 7 | **Dữ liệu để kiểm thử** | tab='announcements'; actor='ADMIN'; targetApi='GET /api/announcements?page=1&pageSize=10' |
| 8 | **Kết quả mong đợi** | Tab 'announcements' (Quản trị thông báo & công bố) được kích hoạt đúng theo query param; gọi GET /api/announcements?page=1&pageSize=10 và hiển thị dữ liệu chuẩn. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu AdminDashboardPage.jsx, AdminDashboardNav.jsx, AdminMembersPanel.jsx, AdminRevenueMetrics.jsx, modals/*. |

### 22. UI-ADMIN-0022 — /admin?tab=announcements [Guest] — Guest chưa đăng nhập mở /admin?tab=announcements [UI-ADMIN-0022]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 22 |
| 2 | **ID/Mã kiểm thử** | UI-ADMIN-0022 |
| 3 | **Tên kiểm thử** | /admin?tab=announcements [Guest] — Guest chưa đăng nhập mở /admin?tab=announcements [UI-ADMIN-0022] |
| 4 | **Mô tả kiểm thử** | Kiểm thử đồng bộ tab và phân quyền cho tab 'announcements' (Quản trị thông báo & công bố) với Guest. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Admin API qua Gateway hoặc mock phân trang PagedResult; kiểm thử chặt quyền ADMIN vs MEMBER/CHEF/Guest. |
| 6 | **Các bước thực hiện** | 1. Khởi tạo phiên Guest.<br>2. Truy cập trực tiếp /admin?tab=announcements.<br>3. Kiểm tra tab đang active, lời gọi GET /api/announcements?page=1&pageSize=10 và DOM. |
| 7 | **Dữ liệu để kiểm thử** | tab='announcements'; actor='Guest'; targetApi='GET /api/announcements?page=1&pageSize=10' |
| 8 | **Kết quả mong đợi** | ProtectedRoute chặn Guest và redirect sang /login kèm state.from='/admin?tab=announcements'; không phát sinh request GET /api/announcements?page=1&pageSize=10. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu AdminDashboardPage.jsx, AdminDashboardNav.jsx, AdminMembersPanel.jsx, AdminRevenueMetrics.jsx, modals/*. |

### 23. UI-ADMIN-0023 — /admin?tab=announcements [MEMBER] — MEMBER mở /admin?tab=announcements [UI-ADMIN-0023]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 23 |
| 2 | **ID/Mã kiểm thử** | UI-ADMIN-0023 |
| 3 | **Tên kiểm thử** | /admin?tab=announcements [MEMBER] — MEMBER mở /admin?tab=announcements [UI-ADMIN-0023] |
| 4 | **Mô tả kiểm thử** | Kiểm thử đồng bộ tab và phân quyền cho tab 'announcements' (Quản trị thông báo & công bố) với MEMBER. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Admin API qua Gateway hoặc mock phân trang PagedResult; kiểm thử chặt quyền ADMIN vs MEMBER/CHEF/Guest. |
| 6 | **Các bước thực hiện** | 1. Khởi tạo phiên MEMBER.<br>2. Truy cập trực tiếp /admin?tab=announcements.<br>3. Kiểm tra tab đang active, lời gọi GET /api/announcements?page=1&pageSize=10 và DOM. |
| 7 | **Dữ liệu để kiểm thử** | tab='announcements'; actor='MEMBER'; targetApi='GET /api/announcements?page=1&pageSize=10' |
| 8 | **Kết quả mong đợi** | ProtectedRoute chặn role MEMBER, hiển thị ForbiddenPage (403) và tuyệt đối không gọi GET /api/announcements?page=1&pageSize=10 hay lộ giao diện 'announcements'. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu AdminDashboardPage.jsx, AdminDashboardNav.jsx, AdminMembersPanel.jsx, AdminRevenueMetrics.jsx, modals/*. |

### 24. UI-ADMIN-0024 — /admin?tab=announcements [CHEF] — CHEF mở /admin?tab=announcements [UI-ADMIN-0024]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 24 |
| 2 | **ID/Mã kiểm thử** | UI-ADMIN-0024 |
| 3 | **Tên kiểm thử** | /admin?tab=announcements [CHEF] — CHEF mở /admin?tab=announcements [UI-ADMIN-0024] |
| 4 | **Mô tả kiểm thử** | Kiểm thử đồng bộ tab và phân quyền cho tab 'announcements' (Quản trị thông báo & công bố) với CHEF. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Admin API qua Gateway hoặc mock phân trang PagedResult; kiểm thử chặt quyền ADMIN vs MEMBER/CHEF/Guest. |
| 6 | **Các bước thực hiện** | 1. Khởi tạo phiên CHEF.<br>2. Truy cập trực tiếp /admin?tab=announcements.<br>3. Kiểm tra tab đang active, lời gọi GET /api/announcements?page=1&pageSize=10 và DOM. |
| 7 | **Dữ liệu để kiểm thử** | tab='announcements'; actor='CHEF'; targetApi='GET /api/announcements?page=1&pageSize=10' |
| 8 | **Kết quả mong đợi** | ProtectedRoute chặn role CHEF, hiển thị ForbiddenPage (403) và không gọi GET /api/announcements?page=1&pageSize=10 của tab 'announcements'. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu AdminDashboardPage.jsx, AdminDashboardNav.jsx, AdminMembersPanel.jsx, AdminRevenueMetrics.jsx, modals/*. |

### 25. UI-ADMIN-0025 — /admin?tab=announcements [ADMIN (empty dataset)] — Trạng thái rỗng (items=[] / 0 bản ghi) trên /admin?tab=announcements [UI-ADMIN-0025]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 25 |
| 2 | **ID/Mã kiểm thử** | UI-ADMIN-0025 |
| 3 | **Tên kiểm thử** | /admin?tab=announcements [ADMIN (empty dataset)] — Trạng thái rỗng (items=[] / 0 bản ghi) trên /admin?tab=announcements [UI-ADMIN-0025] |
| 4 | **Mô tả kiểm thử** | Kiểm thử đồng bộ tab và phân quyền cho tab 'announcements' (Quản trị thông báo & công bố) với ADMIN (empty dataset). |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Admin API qua Gateway hoặc mock phân trang PagedResult; kiểm thử chặt quyền ADMIN vs MEMBER/CHEF/Guest. |
| 6 | **Các bước thực hiện** | 1. Khởi tạo phiên ADMIN (empty dataset).<br>2. Truy cập trực tiếp /admin?tab=announcements.<br>3. Kiểm tra tab đang active, lời gọi GET /api/announcements?page=1&pageSize=10 và DOM. |
| 7 | **Dữ liệu để kiểm thử** | tab='announcements'; actor='ADMIN (empty dataset)'; targetApi='GET /api/announcements?page=1&pageSize=10' |
| 8 | **Kết quả mong đợi** | Trên tab 'announcements', khi GET /api/announcements?page=1&pageSize=10 trả tập rỗng/0 số liệu, AdminTableState hiển thị Empty State thân thiện kèm nút tạo mới/làm mới, không vỡ bảng. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu AdminDashboardPage.jsx, AdminDashboardNav.jsx, AdminMembersPanel.jsx, AdminRevenueMetrics.jsx, modals/*. |

### 26. UI-ADMIN-0026 — /admin?tab=notifications [ADMIN] — ADMIN mở trực tiếp URL /admin?tab=notifications [UI-ADMIN-0026]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 26 |
| 2 | **ID/Mã kiểm thử** | UI-ADMIN-0026 |
| 3 | **Tên kiểm thử** | /admin?tab=notifications [ADMIN] — ADMIN mở trực tiếp URL /admin?tab=notifications [UI-ADMIN-0026] |
| 4 | **Mô tả kiểm thử** | Kiểm thử đồng bộ tab và phân quyền cho tab 'notifications' (Broadcast thông báo & lịch định kỳ) với ADMIN. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Admin API qua Gateway hoặc mock phân trang PagedResult; kiểm thử chặt quyền ADMIN vs MEMBER/CHEF/Guest. |
| 6 | **Các bước thực hiện** | 1. Khởi tạo phiên ADMIN.<br>2. Truy cập trực tiếp /admin?tab=notifications.<br>3. Kiểm tra tab đang active, lời gọi GET /api/notifications/admin/push-status & schedules và DOM. |
| 7 | **Dữ liệu để kiểm thử** | tab='notifications'; actor='ADMIN'; targetApi='GET /api/notifications/admin/push-status & schedules' |
| 8 | **Kết quả mong đợi** | Tab 'notifications' (Broadcast thông báo & lịch định kỳ) được kích hoạt đúng theo query param; gọi GET /api/notifications/admin/push-status & schedules và hiển thị dữ liệu chuẩn. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu AdminDashboardPage.jsx, AdminDashboardNav.jsx, AdminMembersPanel.jsx, AdminRevenueMetrics.jsx, modals/*. |

### 27. UI-ADMIN-0027 — /admin?tab=notifications [Guest] — Guest chưa đăng nhập mở /admin?tab=notifications [UI-ADMIN-0027]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 27 |
| 2 | **ID/Mã kiểm thử** | UI-ADMIN-0027 |
| 3 | **Tên kiểm thử** | /admin?tab=notifications [Guest] — Guest chưa đăng nhập mở /admin?tab=notifications [UI-ADMIN-0027] |
| 4 | **Mô tả kiểm thử** | Kiểm thử đồng bộ tab và phân quyền cho tab 'notifications' (Broadcast thông báo & lịch định kỳ) với Guest. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Admin API qua Gateway hoặc mock phân trang PagedResult; kiểm thử chặt quyền ADMIN vs MEMBER/CHEF/Guest. |
| 6 | **Các bước thực hiện** | 1. Khởi tạo phiên Guest.<br>2. Truy cập trực tiếp /admin?tab=notifications.<br>3. Kiểm tra tab đang active, lời gọi GET /api/notifications/admin/push-status & schedules và DOM. |
| 7 | **Dữ liệu để kiểm thử** | tab='notifications'; actor='Guest'; targetApi='GET /api/notifications/admin/push-status & schedules' |
| 8 | **Kết quả mong đợi** | ProtectedRoute chặn Guest và redirect sang /login kèm state.from='/admin?tab=notifications'; không phát sinh request GET /api/notifications/admin/push-status & schedules. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu AdminDashboardPage.jsx, AdminDashboardNav.jsx, AdminMembersPanel.jsx, AdminRevenueMetrics.jsx, modals/*. |

### 28. UI-ADMIN-0028 — /admin?tab=notifications [MEMBER] — MEMBER mở /admin?tab=notifications [UI-ADMIN-0028]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 28 |
| 2 | **ID/Mã kiểm thử** | UI-ADMIN-0028 |
| 3 | **Tên kiểm thử** | /admin?tab=notifications [MEMBER] — MEMBER mở /admin?tab=notifications [UI-ADMIN-0028] |
| 4 | **Mô tả kiểm thử** | Kiểm thử đồng bộ tab và phân quyền cho tab 'notifications' (Broadcast thông báo & lịch định kỳ) với MEMBER. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Admin API qua Gateway hoặc mock phân trang PagedResult; kiểm thử chặt quyền ADMIN vs MEMBER/CHEF/Guest. |
| 6 | **Các bước thực hiện** | 1. Khởi tạo phiên MEMBER.<br>2. Truy cập trực tiếp /admin?tab=notifications.<br>3. Kiểm tra tab đang active, lời gọi GET /api/notifications/admin/push-status & schedules và DOM. |
| 7 | **Dữ liệu để kiểm thử** | tab='notifications'; actor='MEMBER'; targetApi='GET /api/notifications/admin/push-status & schedules' |
| 8 | **Kết quả mong đợi** | ProtectedRoute chặn role MEMBER, hiển thị ForbiddenPage (403) và tuyệt đối không gọi GET /api/notifications/admin/push-status & schedules hay lộ giao diện 'notifications'. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu AdminDashboardPage.jsx, AdminDashboardNav.jsx, AdminMembersPanel.jsx, AdminRevenueMetrics.jsx, modals/*. |

### 29. UI-ADMIN-0029 — /admin?tab=notifications [CHEF] — CHEF mở /admin?tab=notifications [UI-ADMIN-0029]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 29 |
| 2 | **ID/Mã kiểm thử** | UI-ADMIN-0029 |
| 3 | **Tên kiểm thử** | /admin?tab=notifications [CHEF] — CHEF mở /admin?tab=notifications [UI-ADMIN-0029] |
| 4 | **Mô tả kiểm thử** | Kiểm thử đồng bộ tab và phân quyền cho tab 'notifications' (Broadcast thông báo & lịch định kỳ) với CHEF. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Admin API qua Gateway hoặc mock phân trang PagedResult; kiểm thử chặt quyền ADMIN vs MEMBER/CHEF/Guest. |
| 6 | **Các bước thực hiện** | 1. Khởi tạo phiên CHEF.<br>2. Truy cập trực tiếp /admin?tab=notifications.<br>3. Kiểm tra tab đang active, lời gọi GET /api/notifications/admin/push-status & schedules và DOM. |
| 7 | **Dữ liệu để kiểm thử** | tab='notifications'; actor='CHEF'; targetApi='GET /api/notifications/admin/push-status & schedules' |
| 8 | **Kết quả mong đợi** | ProtectedRoute chặn role CHEF, hiển thị ForbiddenPage (403) và không gọi GET /api/notifications/admin/push-status & schedules của tab 'notifications'. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu AdminDashboardPage.jsx, AdminDashboardNav.jsx, AdminMembersPanel.jsx, AdminRevenueMetrics.jsx, modals/*. |

### 30. UI-ADMIN-0030 — /admin?tab=notifications [ADMIN (empty dataset)] — Trạng thái rỗng (items=[] / 0 bản ghi) trên /admin?tab=notifications [UI-ADMIN-0030]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 30 |
| 2 | **ID/Mã kiểm thử** | UI-ADMIN-0030 |
| 3 | **Tên kiểm thử** | /admin?tab=notifications [ADMIN (empty dataset)] — Trạng thái rỗng (items=[] / 0 bản ghi) trên /admin?tab=notifications [UI-ADMIN-0030] |
| 4 | **Mô tả kiểm thử** | Kiểm thử đồng bộ tab và phân quyền cho tab 'notifications' (Broadcast thông báo & lịch định kỳ) với ADMIN (empty dataset). |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Admin API qua Gateway hoặc mock phân trang PagedResult; kiểm thử chặt quyền ADMIN vs MEMBER/CHEF/Guest. |
| 6 | **Các bước thực hiện** | 1. Khởi tạo phiên ADMIN (empty dataset).<br>2. Truy cập trực tiếp /admin?tab=notifications.<br>3. Kiểm tra tab đang active, lời gọi GET /api/notifications/admin/push-status & schedules và DOM. |
| 7 | **Dữ liệu để kiểm thử** | tab='notifications'; actor='ADMIN (empty dataset)'; targetApi='GET /api/notifications/admin/push-status & schedules' |
| 8 | **Kết quả mong đợi** | Trên tab 'notifications', khi GET /api/notifications/admin/push-status & schedules trả tập rỗng/0 số liệu, AdminTableState hiển thị Empty State thân thiện kèm nút tạo mới/làm mới, không vỡ bảng. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu AdminDashboardPage.jsx, AdminDashboardNav.jsx, AdminMembersPanel.jsx, AdminRevenueMetrics.jsx, modals/*. |

### 31. UI-ADMIN-0031 — /admin?tab=feedback [ADMIN] — ADMIN mở trực tiếp URL /admin?tab=feedback [UI-ADMIN-0031]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 31 |
| 2 | **ID/Mã kiểm thử** | UI-ADMIN-0031 |
| 3 | **Tên kiểm thử** | /admin?tab=feedback [ADMIN] — ADMIN mở trực tiếp URL /admin?tab=feedback [UI-ADMIN-0031] |
| 4 | **Mô tả kiểm thử** | Kiểm thử đồng bộ tab và phân quyền cho tab 'feedback' (Quản trị góp ý & bộ lọc) với ADMIN. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Admin API qua Gateway hoặc mock phân trang PagedResult; kiểm thử chặt quyền ADMIN vs MEMBER/CHEF/Guest. |
| 6 | **Các bước thực hiện** | 1. Khởi tạo phiên ADMIN.<br>2. Truy cập trực tiếp /admin?tab=feedback.<br>3. Kiểm tra tab đang active, lời gọi GET /api/feedbacks?page=1&pageSize=10 và DOM. |
| 7 | **Dữ liệu để kiểm thử** | tab='feedback'; actor='ADMIN'; targetApi='GET /api/feedbacks?page=1&pageSize=10' |
| 8 | **Kết quả mong đợi** | Tab 'feedback' (Quản trị góp ý & bộ lọc) được kích hoạt đúng theo query param; gọi GET /api/feedbacks?page=1&pageSize=10 và hiển thị dữ liệu chuẩn. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu AdminDashboardPage.jsx, AdminDashboardNav.jsx, AdminMembersPanel.jsx, AdminRevenueMetrics.jsx, modals/*. |

### 32. UI-ADMIN-0032 — /admin?tab=feedback [Guest] — Guest chưa đăng nhập mở /admin?tab=feedback [UI-ADMIN-0032]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 32 |
| 2 | **ID/Mã kiểm thử** | UI-ADMIN-0032 |
| 3 | **Tên kiểm thử** | /admin?tab=feedback [Guest] — Guest chưa đăng nhập mở /admin?tab=feedback [UI-ADMIN-0032] |
| 4 | **Mô tả kiểm thử** | Kiểm thử đồng bộ tab và phân quyền cho tab 'feedback' (Quản trị góp ý & bộ lọc) với Guest. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Admin API qua Gateway hoặc mock phân trang PagedResult; kiểm thử chặt quyền ADMIN vs MEMBER/CHEF/Guest. |
| 6 | **Các bước thực hiện** | 1. Khởi tạo phiên Guest.<br>2. Truy cập trực tiếp /admin?tab=feedback.<br>3. Kiểm tra tab đang active, lời gọi GET /api/feedbacks?page=1&pageSize=10 và DOM. |
| 7 | **Dữ liệu để kiểm thử** | tab='feedback'; actor='Guest'; targetApi='GET /api/feedbacks?page=1&pageSize=10' |
| 8 | **Kết quả mong đợi** | ProtectedRoute chặn Guest và redirect sang /login kèm state.from='/admin?tab=feedback'; không phát sinh request GET /api/feedbacks?page=1&pageSize=10. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu AdminDashboardPage.jsx, AdminDashboardNav.jsx, AdminMembersPanel.jsx, AdminRevenueMetrics.jsx, modals/*. |

### 33. UI-ADMIN-0033 — /admin?tab=feedback [MEMBER] — MEMBER mở /admin?tab=feedback [UI-ADMIN-0033]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 33 |
| 2 | **ID/Mã kiểm thử** | UI-ADMIN-0033 |
| 3 | **Tên kiểm thử** | /admin?tab=feedback [MEMBER] — MEMBER mở /admin?tab=feedback [UI-ADMIN-0033] |
| 4 | **Mô tả kiểm thử** | Kiểm thử đồng bộ tab và phân quyền cho tab 'feedback' (Quản trị góp ý & bộ lọc) với MEMBER. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Admin API qua Gateway hoặc mock phân trang PagedResult; kiểm thử chặt quyền ADMIN vs MEMBER/CHEF/Guest. |
| 6 | **Các bước thực hiện** | 1. Khởi tạo phiên MEMBER.<br>2. Truy cập trực tiếp /admin?tab=feedback.<br>3. Kiểm tra tab đang active, lời gọi GET /api/feedbacks?page=1&pageSize=10 và DOM. |
| 7 | **Dữ liệu để kiểm thử** | tab='feedback'; actor='MEMBER'; targetApi='GET /api/feedbacks?page=1&pageSize=10' |
| 8 | **Kết quả mong đợi** | ProtectedRoute chặn role MEMBER, hiển thị ForbiddenPage (403) và tuyệt đối không gọi GET /api/feedbacks?page=1&pageSize=10 hay lộ giao diện 'feedback'. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu AdminDashboardPage.jsx, AdminDashboardNav.jsx, AdminMembersPanel.jsx, AdminRevenueMetrics.jsx, modals/*. |

### 34. UI-ADMIN-0034 — /admin?tab=feedback [CHEF] — CHEF mở /admin?tab=feedback [UI-ADMIN-0034]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 34 |
| 2 | **ID/Mã kiểm thử** | UI-ADMIN-0034 |
| 3 | **Tên kiểm thử** | /admin?tab=feedback [CHEF] — CHEF mở /admin?tab=feedback [UI-ADMIN-0034] |
| 4 | **Mô tả kiểm thử** | Kiểm thử đồng bộ tab và phân quyền cho tab 'feedback' (Quản trị góp ý & bộ lọc) với CHEF. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Admin API qua Gateway hoặc mock phân trang PagedResult; kiểm thử chặt quyền ADMIN vs MEMBER/CHEF/Guest. |
| 6 | **Các bước thực hiện** | 1. Khởi tạo phiên CHEF.<br>2. Truy cập trực tiếp /admin?tab=feedback.<br>3. Kiểm tra tab đang active, lời gọi GET /api/feedbacks?page=1&pageSize=10 và DOM. |
| 7 | **Dữ liệu để kiểm thử** | tab='feedback'; actor='CHEF'; targetApi='GET /api/feedbacks?page=1&pageSize=10' |
| 8 | **Kết quả mong đợi** | ProtectedRoute chặn role CHEF, hiển thị ForbiddenPage (403) và không gọi GET /api/feedbacks?page=1&pageSize=10 của tab 'feedback'. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu AdminDashboardPage.jsx, AdminDashboardNav.jsx, AdminMembersPanel.jsx, AdminRevenueMetrics.jsx, modals/*. |

### 35. UI-ADMIN-0035 — /admin?tab=feedback [ADMIN (empty dataset)] — Trạng thái rỗng (items=[] / 0 bản ghi) trên /admin?tab=feedback [UI-ADMIN-0035]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 35 |
| 2 | **ID/Mã kiểm thử** | UI-ADMIN-0035 |
| 3 | **Tên kiểm thử** | /admin?tab=feedback [ADMIN (empty dataset)] — Trạng thái rỗng (items=[] / 0 bản ghi) trên /admin?tab=feedback [UI-ADMIN-0035] |
| 4 | **Mô tả kiểm thử** | Kiểm thử đồng bộ tab và phân quyền cho tab 'feedback' (Quản trị góp ý & bộ lọc) với ADMIN (empty dataset). |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Admin API qua Gateway hoặc mock phân trang PagedResult; kiểm thử chặt quyền ADMIN vs MEMBER/CHEF/Guest. |
| 6 | **Các bước thực hiện** | 1. Khởi tạo phiên ADMIN (empty dataset).<br>2. Truy cập trực tiếp /admin?tab=feedback.<br>3. Kiểm tra tab đang active, lời gọi GET /api/feedbacks?page=1&pageSize=10 và DOM. |
| 7 | **Dữ liệu để kiểm thử** | tab='feedback'; actor='ADMIN (empty dataset)'; targetApi='GET /api/feedbacks?page=1&pageSize=10' |
| 8 | **Kết quả mong đợi** | Trên tab 'feedback', khi GET /api/feedbacks?page=1&pageSize=10 trả tập rỗng/0 số liệu, AdminTableState hiển thị Empty State thân thiện kèm nút tạo mới/làm mới, không vỡ bảng. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu AdminDashboardPage.jsx, AdminDashboardNav.jsx, AdminMembersPanel.jsx, AdminRevenueMetrics.jsx, modals/*. |

### 36. UI-ADMIN-0036 — /admin?tab=members [ADMIN] — ADMIN mở trực tiếp URL /admin?tab=members [UI-ADMIN-0036]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 36 |
| 2 | **ID/Mã kiểm thử** | UI-ADMIN-0036 |
| 3 | **Tên kiểm thử** | /admin?tab=members [ADMIN] — ADMIN mở trực tiếp URL /admin?tab=members [UI-ADMIN-0036] |
| 4 | **Mô tả kiểm thử** | Kiểm thử đồng bộ tab và phân quyền cho tab 'members' (Quản trị thành viên, đổi Role & tạo Chef) với ADMIN. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Admin API qua Gateway hoặc mock phân trang PagedResult; kiểm thử chặt quyền ADMIN vs MEMBER/CHEF/Guest. |
| 6 | **Các bước thực hiện** | 1. Khởi tạo phiên ADMIN.<br>2. Truy cập trực tiếp /admin?tab=members.<br>3. Kiểm tra tab đang active, lời gọi GET /api/users/admin?page=1&pageSize=10 và DOM. |
| 7 | **Dữ liệu để kiểm thử** | tab='members'; actor='ADMIN'; targetApi='GET /api/users/admin?page=1&pageSize=10' |
| 8 | **Kết quả mong đợi** | Tab 'members' (Quản trị thành viên, đổi Role & tạo Chef) được kích hoạt đúng theo query param; gọi GET /api/users/admin?page=1&pageSize=10 và hiển thị dữ liệu chuẩn. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu AdminDashboardPage.jsx, AdminDashboardNav.jsx, AdminMembersPanel.jsx, AdminRevenueMetrics.jsx, modals/*. |

### 37. UI-ADMIN-0037 — /admin?tab=members [Guest] — Guest chưa đăng nhập mở /admin?tab=members [UI-ADMIN-0037]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 37 |
| 2 | **ID/Mã kiểm thử** | UI-ADMIN-0037 |
| 3 | **Tên kiểm thử** | /admin?tab=members [Guest] — Guest chưa đăng nhập mở /admin?tab=members [UI-ADMIN-0037] |
| 4 | **Mô tả kiểm thử** | Kiểm thử đồng bộ tab và phân quyền cho tab 'members' (Quản trị thành viên, đổi Role & tạo Chef) với Guest. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Admin API qua Gateway hoặc mock phân trang PagedResult; kiểm thử chặt quyền ADMIN vs MEMBER/CHEF/Guest. |
| 6 | **Các bước thực hiện** | 1. Khởi tạo phiên Guest.<br>2. Truy cập trực tiếp /admin?tab=members.<br>3. Kiểm tra tab đang active, lời gọi GET /api/users/admin?page=1&pageSize=10 và DOM. |
| 7 | **Dữ liệu để kiểm thử** | tab='members'; actor='Guest'; targetApi='GET /api/users/admin?page=1&pageSize=10' |
| 8 | **Kết quả mong đợi** | ProtectedRoute chặn Guest và redirect sang /login kèm state.from='/admin?tab=members'; không phát sinh request GET /api/users/admin?page=1&pageSize=10. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu AdminDashboardPage.jsx, AdminDashboardNav.jsx, AdminMembersPanel.jsx, AdminRevenueMetrics.jsx, modals/*. |

### 38. UI-ADMIN-0038 — /admin?tab=members [MEMBER] — MEMBER mở /admin?tab=members [UI-ADMIN-0038]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 38 |
| 2 | **ID/Mã kiểm thử** | UI-ADMIN-0038 |
| 3 | **Tên kiểm thử** | /admin?tab=members [MEMBER] — MEMBER mở /admin?tab=members [UI-ADMIN-0038] |
| 4 | **Mô tả kiểm thử** | Kiểm thử đồng bộ tab và phân quyền cho tab 'members' (Quản trị thành viên, đổi Role & tạo Chef) với MEMBER. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Admin API qua Gateway hoặc mock phân trang PagedResult; kiểm thử chặt quyền ADMIN vs MEMBER/CHEF/Guest. |
| 6 | **Các bước thực hiện** | 1. Khởi tạo phiên MEMBER.<br>2. Truy cập trực tiếp /admin?tab=members.<br>3. Kiểm tra tab đang active, lời gọi GET /api/users/admin?page=1&pageSize=10 và DOM. |
| 7 | **Dữ liệu để kiểm thử** | tab='members'; actor='MEMBER'; targetApi='GET /api/users/admin?page=1&pageSize=10' |
| 8 | **Kết quả mong đợi** | ProtectedRoute chặn role MEMBER, hiển thị ForbiddenPage (403) và tuyệt đối không gọi GET /api/users/admin?page=1&pageSize=10 hay lộ giao diện 'members'. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu AdminDashboardPage.jsx, AdminDashboardNav.jsx, AdminMembersPanel.jsx, AdminRevenueMetrics.jsx, modals/*. |

### 39. UI-ADMIN-0039 — /admin?tab=members [CHEF] — CHEF mở /admin?tab=members [UI-ADMIN-0039]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 39 |
| 2 | **ID/Mã kiểm thử** | UI-ADMIN-0039 |
| 3 | **Tên kiểm thử** | /admin?tab=members [CHEF] — CHEF mở /admin?tab=members [UI-ADMIN-0039] |
| 4 | **Mô tả kiểm thử** | Kiểm thử đồng bộ tab và phân quyền cho tab 'members' (Quản trị thành viên, đổi Role & tạo Chef) với CHEF. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Admin API qua Gateway hoặc mock phân trang PagedResult; kiểm thử chặt quyền ADMIN vs MEMBER/CHEF/Guest. |
| 6 | **Các bước thực hiện** | 1. Khởi tạo phiên CHEF.<br>2. Truy cập trực tiếp /admin?tab=members.<br>3. Kiểm tra tab đang active, lời gọi GET /api/users/admin?page=1&pageSize=10 và DOM. |
| 7 | **Dữ liệu để kiểm thử** | tab='members'; actor='CHEF'; targetApi='GET /api/users/admin?page=1&pageSize=10' |
| 8 | **Kết quả mong đợi** | ProtectedRoute chặn role CHEF, hiển thị ForbiddenPage (403) và không gọi GET /api/users/admin?page=1&pageSize=10 của tab 'members'. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu AdminDashboardPage.jsx, AdminDashboardNav.jsx, AdminMembersPanel.jsx, AdminRevenueMetrics.jsx, modals/*. |

### 40. UI-ADMIN-0040 — /admin?tab=members [ADMIN (empty dataset)] — Trạng thái rỗng (items=[] / 0 bản ghi) trên /admin?tab=members [UI-ADMIN-0040]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 40 |
| 2 | **ID/Mã kiểm thử** | UI-ADMIN-0040 |
| 3 | **Tên kiểm thử** | /admin?tab=members [ADMIN (empty dataset)] — Trạng thái rỗng (items=[] / 0 bản ghi) trên /admin?tab=members [UI-ADMIN-0040] |
| 4 | **Mô tả kiểm thử** | Kiểm thử đồng bộ tab và phân quyền cho tab 'members' (Quản trị thành viên, đổi Role & tạo Chef) với ADMIN (empty dataset). |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Admin API qua Gateway hoặc mock phân trang PagedResult; kiểm thử chặt quyền ADMIN vs MEMBER/CHEF/Guest. |
| 6 | **Các bước thực hiện** | 1. Khởi tạo phiên ADMIN (empty dataset).<br>2. Truy cập trực tiếp /admin?tab=members.<br>3. Kiểm tra tab đang active, lời gọi GET /api/users/admin?page=1&pageSize=10 và DOM. |
| 7 | **Dữ liệu để kiểm thử** | tab='members'; actor='ADMIN (empty dataset)'; targetApi='GET /api/users/admin?page=1&pageSize=10' |
| 8 | **Kết quả mong đợi** | Trên tab 'members', khi GET /api/users/admin?page=1&pageSize=10 trả tập rỗng/0 số liệu, AdminTableState hiển thị Empty State thân thiện kèm nút tạo mới/làm mới, không vỡ bảng. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu AdminDashboardPage.jsx, AdminDashboardNav.jsx, AdminMembersPanel.jsx, AdminRevenueMetrics.jsx, modals/*. |

### 41. UI-ADMIN-0041 — Admin [Kịch bản chuẩn (Happy Path 200/201)] — Chuẩn hóa URL /admin?tab=invalid_tab về tab mặc định 'overview' và tải KPI tổng quan [UI-ADMIN-0041]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 41 |
| 2 | **ID/Mã kiểm thử** | UI-ADMIN-0041 |
| 3 | **Tên kiểm thử** | Admin [Kịch bản chuẩn (Happy Path 200/201)] — Chuẩn hóa URL /admin?tab=invalid_tab về tab mặc định 'overview' và tải KPI tổng quan [UI-ADMIN-0041] |
| 4 | **Mô tả kiểm thử** | Kiểm thử nghiệp vụ quản trị ở nhánh [Kịch bản chuẩn (Happy Path 200/201)]: Chuẩn hóa URL /admin?tab=invalid_tab về tab mặc định 'overview' và tải KPI tổng quan. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Admin API qua Gateway hoặc mock phân trang PagedResult; kiểm thử chặt quyền ADMIN vs MEMBER/CHEF/Guest. |
| 6 | **Các bước thực hiện** | 1. Đăng nhập tài khoản ADMIN và mở /admin.<br>2. Thiết lập điều kiện nhánh: API trả 200/201 đúng contract.<br>3. Thực hiện thao tác: Chuẩn hóa URL /admin?tab=invalid_tab về tab mặc định 'overview' và tải KPI tổng quan.<br>4. Xác minh lời gọi API, trạng thái bảng/modal, thông báo và DOM. |
| 7 | **Dữ liệu để kiểm thử** | workflow='fallback_tab'; URL /admin?tab=unknown_xyz -> activeTab='overview'; branch='happy' (API trả 200/201 đúng contract) |
| 8 | **Kết quả mong đợi** | activeTab tự rơi về 'overview' (do không thuộc VALID_TABS), gọi bộ API tổng hợp KPI và hiển thị bảng điều khiển chính. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu AdminDashboardPage.jsx, AdminDashboardNav.jsx, AdminMembersPanel.jsx, AdminRevenueMetrics.jsx, modals/*. |

### 42. UI-ADMIN-0042 — Admin [Phục hồi lỗi Server 500 / Timeout mạng] — Chuẩn hóa URL /admin?tab=invalid_tab về tab mặc định 'overview' và tải KPI tổng quan [UI-ADMIN-0042]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 42 |
| 2 | **ID/Mã kiểm thử** | UI-ADMIN-0042 |
| 3 | **Tên kiểm thử** | Admin [Phục hồi lỗi Server 500 / Timeout mạng] — Chuẩn hóa URL /admin?tab=invalid_tab về tab mặc định 'overview' và tải KPI tổng quan [UI-ADMIN-0042] |
| 4 | **Mô tả kiểm thử** | Kiểm thử nghiệp vụ quản trị ở nhánh [Phục hồi lỗi Server 500 / Timeout mạng]: Chuẩn hóa URL /admin?tab=invalid_tab về tab mặc định 'overview' và tải KPI tổng quan. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Admin API qua Gateway hoặc mock phân trang PagedResult; kiểm thử chặt quyền ADMIN vs MEMBER/CHEF/Guest. |
| 6 | **Các bước thực hiện** | 1. Đăng nhập tài khoản ADMIN và mở /admin.<br>2. Thiết lập điều kiện nhánh: Mock API mục tiêu trả HTTP 500 hoặc ECONNABORTED timeout.<br>3. Thực hiện thao tác: Chuẩn hóa URL /admin?tab=invalid_tab về tab mặc định 'overview' và tải KPI tổng quan.<br>4. Xác minh lời gọi API, trạng thái bảng/modal, thông báo và DOM. |
| 7 | **Dữ liệu để kiểm thử** | workflow='fallback_tab'; URL /admin?tab=unknown_xyz -> activeTab='overview'; branch='err500' (Mock API mục tiêu trả HTTP 500 hoặc ECONNABORTED timeout) |
| 8 | **Kết quả mong đợi** | Khi API của bước 'Chuẩn hóa URL /admin?tab=invalid_tab về tab mặc định 'overview' và tải KPI tổng quan' gặp lỗi 500/timeout: tắt trạng thái loading/submitting, KHÔNG cập nhật giả hay làm hỏng dữ liệu bảng hiện tại, hiển thị thông báo lỗi thân thiện (role='alert' hoặc AdminTableState kèm nút Retry) và giữ nguyên dữ liệu form để Admin thử lại. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu AdminDashboardPage.jsx, AdminDashboardNav.jsx, AdminMembersPanel.jsx, AdminRevenueMetrics.jsx, modals/*. |

### 43. UI-ADMIN-0043 — Admin [Hết hạn phiên 401 (Silent Refresh) & Chặn mất quyền 403] — Chuẩn hóa URL /admin?tab=invalid_tab về tab mặc định 'overview' và tải KPI tổng quan [UI-ADMIN-0043]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 43 |
| 2 | **ID/Mã kiểm thử** | UI-ADMIN-0043 |
| 3 | **Tên kiểm thử** | Admin [Hết hạn phiên 401 (Silent Refresh) & Chặn mất quyền 403] — Chuẩn hóa URL /admin?tab=invalid_tab về tab mặc định 'overview' và tải KPI tổng quan [UI-ADMIN-0043] |
| 4 | **Mô tả kiểm thử** | Kiểm thử nghiệp vụ quản trị ở nhánh [Hết hạn phiên 401 (Silent Refresh) & Chặn mất quyền 403]: Chuẩn hóa URL /admin?tab=invalid_tab về tab mặc định 'overview' và tải KPI tổng quan. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Admin API qua Gateway hoặc mock phân trang PagedResult; kiểm thử chặt quyền ADMIN vs MEMBER/CHEF/Guest. |
| 6 | **Các bước thực hiện** | 1. Đăng nhập tài khoản ADMIN và mở /admin.<br>2. Thiết lập điều kiện nhánh: Mock API trả 401 lần 1 rồi refresh thất bại / hoặc trả 403 Forbidden khi tài khoản bị thu hồi quyền ADMIN.<br>3. Thực hiện thao tác: Chuẩn hóa URL /admin?tab=invalid_tab về tab mặc định 'overview' và tải KPI tổng quan.<br>4. Xác minh lời gọi API, trạng thái bảng/modal, thông báo và DOM. |
| 7 | **Dữ liệu để kiểm thử** | workflow='fallback_tab'; URL /admin?tab=unknown_xyz -> activeTab='overview'; branch='auth401_403' (Mock API trả 401 lần 1 rồi refresh thất bại / hoặc trả 403 Forbidden khi tài khoản bị thu hồi quyền ADMIN) |
| 8 | **Kết quả mong đợi** | Khi gọi API cho 'Chuẩn hóa URL /admin?tab=invalid_tab về tab mặc định 'overview' và tải KPI tổng quan' gặp 401: interceptor chỉ thử POST /api/auth/refresh-token đúng 1 lần; nếu refresh thất bại hoặc nhận 403 Forbidden, hủy thao tác quản trị an toàn, xóa token hết hạn và yêu cầu xác thực lại mà không rò rỉ dữ liệu Admin. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu AdminDashboardPage.jsx, AdminDashboardNav.jsx, AdminMembersPanel.jsx, AdminRevenueMetrics.jsx, modals/*. |

### 44. UI-ADMIN-0044 — Admin [Biên dữ liệu Unicode dài & Chống XSS (<script> / javascript:)] — Chuẩn hóa URL /admin?tab=invalid_tab về tab mặc định 'overview' và tải KPI tổng quan [UI-ADMIN-0044]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 44 |
| 2 | **ID/Mã kiểm thử** | UI-ADMIN-0044 |
| 3 | **Tên kiểm thử** | Admin [Biên dữ liệu Unicode dài & Chống XSS (<script> / javascript:)] — Chuẩn hóa URL /admin?tab=invalid_tab về tab mặc định 'overview' và tải KPI tổng quan [UI-ADMIN-0044] |
| 4 | **Mô tả kiểm thử** | Kiểm thử nghiệp vụ quản trị ở nhánh [Biên dữ liệu Unicode dài & Chống XSS (<script> / javascript:)]: Chuẩn hóa URL /admin?tab=invalid_tab về tab mặc định 'overview' và tải KPI tổng quan. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Admin API qua Gateway hoặc mock phân trang PagedResult; kiểm thử chặt quyền ADMIN vs MEMBER/CHEF/Guest. |
| 6 | **Các bước thực hiện** | 1. Đăng nhập tài khoản ADMIN và mở /admin.<br>2. Thiết lập điều kiện nhánh: Dữ liệu đầu vào/phản hồi chứa tiếng Việt có dấu dài 500+ ký tự và chuỗi '<img src=x onerror=alert(1)>'.<br>3. Thực hiện thao tác: Chuẩn hóa URL /admin?tab=invalid_tab về tab mặc định 'overview' và tải KPI tổng quan.<br>4. Xác minh lời gọi API, trạng thái bảng/modal, thông báo và DOM. |
| 7 | **Dữ liệu để kiểm thử** | workflow='fallback_tab'; URL /admin?tab=unknown_xyz -> activeTab='overview'; branch='xss_unicode' (Dữ liệu đầu vào/phản hồi chứa tiếng Việt có dấu dài 500+ ký tự và chuỗi '<img src=x onerror=alert(1)>') |
| 8 | **Kết quả mong đợi** | Trong luồng 'Chuẩn hóa URL /admin?tab=invalid_tab về tab mặc định 'overview' và tải KPI tổng quan': chuỗi Unicode hiển thị đúng dấu không vỡ ô bảng/modal; mọi payload HTML/script/URL độc hại bị escape thành văn bản thuần hoặc bị chặn bởi isSupportedRecipeVideoUrl/getSafeMediaUrl, tuyệt đối không thực thi JavaScript. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu AdminDashboardPage.jsx, AdminDashboardNav.jsx, AdminMembersPanel.jsx, AdminRevenueMetrics.jsx, modals/*. |

### 45. UI-ADMIN-0045 — Admin [Điều hướng Bàn phím (Tab/Enter/Escape) & Khung nhìn Mobile 360x800] — Chuẩn hóa URL /admin?tab=invalid_tab về tab mặc định 'overview' và tải KPI tổng quan [UI-ADMIN-0045]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 45 |
| 2 | **ID/Mã kiểm thử** | UI-ADMIN-0045 |
| 3 | **Tên kiểm thử** | Admin [Điều hướng Bàn phím (Tab/Enter/Escape) & Khung nhìn Mobile 360x800] — Chuẩn hóa URL /admin?tab=invalid_tab về tab mặc định 'overview' và tải KPI tổng quan [UI-ADMIN-0045] |
| 4 | **Mô tả kiểm thử** | Kiểm thử nghiệp vụ quản trị ở nhánh [Điều hướng Bàn phím (Tab/Enter/Escape) & Khung nhìn Mobile 360x800]: Chuẩn hóa URL /admin?tab=invalid_tab về tab mặc định 'overview' và tải KPI tổng quan. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Admin API qua Gateway hoặc mock phân trang PagedResult; kiểm thử chặt quyền ADMIN vs MEMBER/CHEF/Guest. |
| 6 | **Các bước thực hiện** | 1. Đăng nhập tài khoản ADMIN và mở /admin.<br>2. Thiết lập điều kiện nhánh: Viewport 360x800 kết hợp thao tác thuần bàn phím (Tab, Shift+Tab, Enter, Escape).<br>3. Thực hiện thao tác: Chuẩn hóa URL /admin?tab=invalid_tab về tab mặc định 'overview' và tải KPI tổng quan.<br>4. Xác minh lời gọi API, trạng thái bảng/modal, thông báo và DOM. |
| 7 | **Dữ liệu để kiểm thử** | workflow='fallback_tab'; URL /admin?tab=unknown_xyz -> activeTab='overview'; branch='kbd_mobile' (Viewport 360x800 kết hợp thao tác thuần bàn phím (Tab, Shift+Tab, Enter, Escape)) |
| 8 | **Kết quả mong đợi** | Thực hiện 'Chuẩn hóa URL /admin?tab=invalid_tab về tab mặc định 'overview' và tải KPI tổng quan' ở viewport 360x800 và bằng bàn phím: thanh tab và bảng nằm trong vùng cuộn ngang có kiểm soát không làm vỡ trang, modal (nếu mở) bẫy focus đúng chuẩn và nhấn Escape đóng/trả focus về nút kích hoạt. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu AdminDashboardPage.jsx, AdminDashboardNav.jsx, AdminMembersPanel.jsx, AdminRevenueMetrics.jsx, modals/*. |

### 46. UI-ADMIN-0046 — Admin [Kịch bản chuẩn (Happy Path 200/201)] — Chuyển tab qua thanh AdminDashboardNav đồng bộ searchParams ?tab= và cuộn lên đầu trang [UI-ADMIN-0046]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 46 |
| 2 | **ID/Mã kiểm thử** | UI-ADMIN-0046 |
| 3 | **Tên kiểm thử** | Admin [Kịch bản chuẩn (Happy Path 200/201)] — Chuyển tab qua thanh AdminDashboardNav đồng bộ searchParams ?tab= và cuộn lên đầu trang [UI-ADMIN-0046] |
| 4 | **Mô tả kiểm thử** | Kiểm thử nghiệp vụ quản trị ở nhánh [Kịch bản chuẩn (Happy Path 200/201)]: Chuyển tab qua thanh AdminDashboardNav đồng bộ searchParams ?tab= và cuộn lên đầu trang. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Admin API qua Gateway hoặc mock phân trang PagedResult; kiểm thử chặt quyền ADMIN vs MEMBER/CHEF/Guest. |
| 6 | **Các bước thực hiện** | 1. Đăng nhập tài khoản ADMIN và mở /admin.<br>2. Thiết lập điều kiện nhánh: API trả 200/201 đúng contract.<br>3. Thực hiện thao tác: Chuyển tab qua thanh AdminDashboardNav đồng bộ searchParams ?tab= và cuộn lên đầu trang.<br>4. Xác minh lời gọi API, trạng thái bảng/modal, thông báo và DOM. |
| 7 | **Dữ liệu để kiểm thử** | workflow='switch_tab_nav'; Click AdminDashboardNav: overview -> recipes -> members; branch='happy' (API trả 200/201 đúng contract) |
| 8 | **Kết quả mong đợi** | URL cập nhật đúng ?tab= mới, kích hoạt tải dữ liệu tab đích và gọi window.scrollTo({ top: 0, behavior: 'smooth' }). |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu AdminDashboardPage.jsx, AdminDashboardNav.jsx, AdminMembersPanel.jsx, AdminRevenueMetrics.jsx, modals/*. |

### 47. UI-ADMIN-0047 — Admin [Phục hồi lỗi Server 500 / Timeout mạng] — Chuyển tab qua thanh AdminDashboardNav đồng bộ searchParams ?tab= và cuộn lên đầu trang [UI-ADMIN-0047]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 47 |
| 2 | **ID/Mã kiểm thử** | UI-ADMIN-0047 |
| 3 | **Tên kiểm thử** | Admin [Phục hồi lỗi Server 500 / Timeout mạng] — Chuyển tab qua thanh AdminDashboardNav đồng bộ searchParams ?tab= và cuộn lên đầu trang [UI-ADMIN-0047] |
| 4 | **Mô tả kiểm thử** | Kiểm thử nghiệp vụ quản trị ở nhánh [Phục hồi lỗi Server 500 / Timeout mạng]: Chuyển tab qua thanh AdminDashboardNav đồng bộ searchParams ?tab= và cuộn lên đầu trang. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Admin API qua Gateway hoặc mock phân trang PagedResult; kiểm thử chặt quyền ADMIN vs MEMBER/CHEF/Guest. |
| 6 | **Các bước thực hiện** | 1. Đăng nhập tài khoản ADMIN và mở /admin.<br>2. Thiết lập điều kiện nhánh: Mock API mục tiêu trả HTTP 500 hoặc ECONNABORTED timeout.<br>3. Thực hiện thao tác: Chuyển tab qua thanh AdminDashboardNav đồng bộ searchParams ?tab= và cuộn lên đầu trang.<br>4. Xác minh lời gọi API, trạng thái bảng/modal, thông báo và DOM. |
| 7 | **Dữ liệu để kiểm thử** | workflow='switch_tab_nav'; Click AdminDashboardNav: overview -> recipes -> members; branch='err500' (Mock API mục tiêu trả HTTP 500 hoặc ECONNABORTED timeout) |
| 8 | **Kết quả mong đợi** | Khi API của bước 'Chuyển tab qua thanh AdminDashboardNav đồng bộ searchParams ?tab= và cuộn lên đầu trang' gặp lỗi 500/timeout: tắt trạng thái loading/submitting, KHÔNG cập nhật giả hay làm hỏng dữ liệu bảng hiện tại, hiển thị thông báo lỗi thân thiện (role='alert' hoặc AdminTableState kèm nút Retry) và giữ nguyên dữ liệu form để Admin thử lại. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu AdminDashboardPage.jsx, AdminDashboardNav.jsx, AdminMembersPanel.jsx, AdminRevenueMetrics.jsx, modals/*. |

### 48. UI-ADMIN-0048 — Admin [Hết hạn phiên 401 (Silent Refresh) & Chặn mất quyền 403] — Chuyển tab qua thanh AdminDashboardNav đồng bộ searchParams ?tab= và cuộn lên đầu trang [UI-ADMIN-0048]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 48 |
| 2 | **ID/Mã kiểm thử** | UI-ADMIN-0048 |
| 3 | **Tên kiểm thử** | Admin [Hết hạn phiên 401 (Silent Refresh) & Chặn mất quyền 403] — Chuyển tab qua thanh AdminDashboardNav đồng bộ searchParams ?tab= và cuộn lên đầu trang [UI-ADMIN-0048] |
| 4 | **Mô tả kiểm thử** | Kiểm thử nghiệp vụ quản trị ở nhánh [Hết hạn phiên 401 (Silent Refresh) & Chặn mất quyền 403]: Chuyển tab qua thanh AdminDashboardNav đồng bộ searchParams ?tab= và cuộn lên đầu trang. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Admin API qua Gateway hoặc mock phân trang PagedResult; kiểm thử chặt quyền ADMIN vs MEMBER/CHEF/Guest. |
| 6 | **Các bước thực hiện** | 1. Đăng nhập tài khoản ADMIN và mở /admin.<br>2. Thiết lập điều kiện nhánh: Mock API trả 401 lần 1 rồi refresh thất bại / hoặc trả 403 Forbidden khi tài khoản bị thu hồi quyền ADMIN.<br>3. Thực hiện thao tác: Chuyển tab qua thanh AdminDashboardNav đồng bộ searchParams ?tab= và cuộn lên đầu trang.<br>4. Xác minh lời gọi API, trạng thái bảng/modal, thông báo và DOM. |
| 7 | **Dữ liệu để kiểm thử** | workflow='switch_tab_nav'; Click AdminDashboardNav: overview -> recipes -> members; branch='auth401_403' (Mock API trả 401 lần 1 rồi refresh thất bại / hoặc trả 403 Forbidden khi tài khoản bị thu hồi quyền ADMIN) |
| 8 | **Kết quả mong đợi** | Khi gọi API cho 'Chuyển tab qua thanh AdminDashboardNav đồng bộ searchParams ?tab= và cuộn lên đầu trang' gặp 401: interceptor chỉ thử POST /api/auth/refresh-token đúng 1 lần; nếu refresh thất bại hoặc nhận 403 Forbidden, hủy thao tác quản trị an toàn, xóa token hết hạn và yêu cầu xác thực lại mà không rò rỉ dữ liệu Admin. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu AdminDashboardPage.jsx, AdminDashboardNav.jsx, AdminMembersPanel.jsx, AdminRevenueMetrics.jsx, modals/*. |

### 49. UI-ADMIN-0049 — Admin [Biên dữ liệu Unicode dài & Chống XSS (<script> / javascript:)] — Chuyển tab qua thanh AdminDashboardNav đồng bộ searchParams ?tab= và cuộn lên đầu trang [UI-ADMIN-0049]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 49 |
| 2 | **ID/Mã kiểm thử** | UI-ADMIN-0049 |
| 3 | **Tên kiểm thử** | Admin [Biên dữ liệu Unicode dài & Chống XSS (<script> / javascript:)] — Chuyển tab qua thanh AdminDashboardNav đồng bộ searchParams ?tab= và cuộn lên đầu trang [UI-ADMIN-0049] |
| 4 | **Mô tả kiểm thử** | Kiểm thử nghiệp vụ quản trị ở nhánh [Biên dữ liệu Unicode dài & Chống XSS (<script> / javascript:)]: Chuyển tab qua thanh AdminDashboardNav đồng bộ searchParams ?tab= và cuộn lên đầu trang. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Admin API qua Gateway hoặc mock phân trang PagedResult; kiểm thử chặt quyền ADMIN vs MEMBER/CHEF/Guest. |
| 6 | **Các bước thực hiện** | 1. Đăng nhập tài khoản ADMIN và mở /admin.<br>2. Thiết lập điều kiện nhánh: Dữ liệu đầu vào/phản hồi chứa tiếng Việt có dấu dài 500+ ký tự và chuỗi '<img src=x onerror=alert(1)>'.<br>3. Thực hiện thao tác: Chuyển tab qua thanh AdminDashboardNav đồng bộ searchParams ?tab= và cuộn lên đầu trang.<br>4. Xác minh lời gọi API, trạng thái bảng/modal, thông báo và DOM. |
| 7 | **Dữ liệu để kiểm thử** | workflow='switch_tab_nav'; Click AdminDashboardNav: overview -> recipes -> members; branch='xss_unicode' (Dữ liệu đầu vào/phản hồi chứa tiếng Việt có dấu dài 500+ ký tự và chuỗi '<img src=x onerror=alert(1)>') |
| 8 | **Kết quả mong đợi** | Trong luồng 'Chuyển tab qua thanh AdminDashboardNav đồng bộ searchParams ?tab= và cuộn lên đầu trang': chuỗi Unicode hiển thị đúng dấu không vỡ ô bảng/modal; mọi payload HTML/script/URL độc hại bị escape thành văn bản thuần hoặc bị chặn bởi isSupportedRecipeVideoUrl/getSafeMediaUrl, tuyệt đối không thực thi JavaScript. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu AdminDashboardPage.jsx, AdminDashboardNav.jsx, AdminMembersPanel.jsx, AdminRevenueMetrics.jsx, modals/*. |

### 50. UI-ADMIN-0050 — Admin [Điều hướng Bàn phím (Tab/Enter/Escape) & Khung nhìn Mobile 360x800] — Chuyển tab qua thanh AdminDashboardNav đồng bộ searchParams ?tab= và cuộn lên đầu trang [UI-ADMIN-0050]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 50 |
| 2 | **ID/Mã kiểm thử** | UI-ADMIN-0050 |
| 3 | **Tên kiểm thử** | Admin [Điều hướng Bàn phím (Tab/Enter/Escape) & Khung nhìn Mobile 360x800] — Chuyển tab qua thanh AdminDashboardNav đồng bộ searchParams ?tab= và cuộn lên đầu trang [UI-ADMIN-0050] |
| 4 | **Mô tả kiểm thử** | Kiểm thử nghiệp vụ quản trị ở nhánh [Điều hướng Bàn phím (Tab/Enter/Escape) & Khung nhìn Mobile 360x800]: Chuyển tab qua thanh AdminDashboardNav đồng bộ searchParams ?tab= và cuộn lên đầu trang. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Admin API qua Gateway hoặc mock phân trang PagedResult; kiểm thử chặt quyền ADMIN vs MEMBER/CHEF/Guest. |
| 6 | **Các bước thực hiện** | 1. Đăng nhập tài khoản ADMIN và mở /admin.<br>2. Thiết lập điều kiện nhánh: Viewport 360x800 kết hợp thao tác thuần bàn phím (Tab, Shift+Tab, Enter, Escape).<br>3. Thực hiện thao tác: Chuyển tab qua thanh AdminDashboardNav đồng bộ searchParams ?tab= và cuộn lên đầu trang.<br>4. Xác minh lời gọi API, trạng thái bảng/modal, thông báo và DOM. |
| 7 | **Dữ liệu để kiểm thử** | workflow='switch_tab_nav'; Click AdminDashboardNav: overview -> recipes -> members; branch='kbd_mobile' (Viewport 360x800 kết hợp thao tác thuần bàn phím (Tab, Shift+Tab, Enter, Escape)) |
| 8 | **Kết quả mong đợi** | Thực hiện 'Chuyển tab qua thanh AdminDashboardNav đồng bộ searchParams ?tab= và cuộn lên đầu trang' ở viewport 360x800 và bằng bàn phím: thanh tab và bảng nằm trong vùng cuộn ngang có kiểm soát không làm vỡ trang, modal (nếu mở) bẫy focus đúng chuẩn và nhấn Escape đóng/trả focus về nút kích hoạt. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu AdminDashboardPage.jsx, AdminDashboardNav.jsx, AdminMembersPanel.jsx, AdminRevenueMetrics.jsx, modals/*. |

### 51. UI-ADMIN-0051 — Admin [Kịch bản chuẩn (Happy Path 200/201)] — Tab Overview: tính và hiển thị doanh thu AdminRevenueMetrics (10% Admin Platform / 90% Resident Chef) [UI-ADMIN-0051]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 51 |
| 2 | **ID/Mã kiểm thử** | UI-ADMIN-0051 |
| 3 | **Tên kiểm thử** | Admin [Kịch bản chuẩn (Happy Path 200/201)] — Tab Overview: tính và hiển thị doanh thu AdminRevenueMetrics (10% Admin Platform / 90% Resident Chef) [UI-ADMIN-0051] |
| 4 | **Mô tả kiểm thử** | Kiểm thử nghiệp vụ quản trị ở nhánh [Kịch bản chuẩn (Happy Path 200/201)]: Tab Overview: tính và hiển thị doanh thu AdminRevenueMetrics (10% Admin Platform / 90% Resident Chef). |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Admin API qua Gateway hoặc mock phân trang PagedResult; kiểm thử chặt quyền ADMIN vs MEMBER/CHEF/Guest. |
| 6 | **Các bước thực hiện** | 1. Đăng nhập tài khoản ADMIN và mở /admin.<br>2. Thiết lập điều kiện nhánh: API trả 200/201 đúng contract.<br>3. Thực hiện thao tác: Tab Overview: tính và hiển thị doanh thu AdminRevenueMetrics (10% Admin Platform / 90% Resident Chef).<br>4. Xác minh lời gọi API, trạng thái bảng/modal, thông báo và DOM. |
| 7 | **Dữ liệu để kiểm thử** | workflow='overview_revenue'; GET /api/users/admin/revenue + summary counts; branch='happy' (API trả 200/201 đúng contract) |
| 8 | **Kết quả mong đợi** | Hiển thị chính xác tổng doanh thu, phần nền tảng 10%, phần đầu bếp 90% và bộ đếm Free/Members theo định dạng tiền tệ. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu AdminDashboardPage.jsx, AdminDashboardNav.jsx, AdminMembersPanel.jsx, AdminRevenueMetrics.jsx, modals/*. |

### 52. UI-ADMIN-0052 — Admin [Phục hồi lỗi Server 500 / Timeout mạng] — Tab Overview: tính và hiển thị doanh thu AdminRevenueMetrics (10% Admin Platform / 90% Resident Chef) [UI-ADMIN-0052]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 52 |
| 2 | **ID/Mã kiểm thử** | UI-ADMIN-0052 |
| 3 | **Tên kiểm thử** | Admin [Phục hồi lỗi Server 500 / Timeout mạng] — Tab Overview: tính và hiển thị doanh thu AdminRevenueMetrics (10% Admin Platform / 90% Resident Chef) [UI-ADMIN-0052] |
| 4 | **Mô tả kiểm thử** | Kiểm thử nghiệp vụ quản trị ở nhánh [Phục hồi lỗi Server 500 / Timeout mạng]: Tab Overview: tính và hiển thị doanh thu AdminRevenueMetrics (10% Admin Platform / 90% Resident Chef). |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Admin API qua Gateway hoặc mock phân trang PagedResult; kiểm thử chặt quyền ADMIN vs MEMBER/CHEF/Guest. |
| 6 | **Các bước thực hiện** | 1. Đăng nhập tài khoản ADMIN và mở /admin.<br>2. Thiết lập điều kiện nhánh: Mock API mục tiêu trả HTTP 500 hoặc ECONNABORTED timeout.<br>3. Thực hiện thao tác: Tab Overview: tính và hiển thị doanh thu AdminRevenueMetrics (10% Admin Platform / 90% Resident Chef).<br>4. Xác minh lời gọi API, trạng thái bảng/modal, thông báo và DOM. |
| 7 | **Dữ liệu để kiểm thử** | workflow='overview_revenue'; GET /api/users/admin/revenue + summary counts; branch='err500' (Mock API mục tiêu trả HTTP 500 hoặc ECONNABORTED timeout) |
| 8 | **Kết quả mong đợi** | Khi API của bước 'Tab Overview: tính và hiển thị doanh thu AdminRevenueMetrics (10% Admin Platform / 90% Resident Chef)' gặp lỗi 500/timeout: tắt trạng thái loading/submitting, KHÔNG cập nhật giả hay làm hỏng dữ liệu bảng hiện tại, hiển thị thông báo lỗi thân thiện (role='alert' hoặc AdminTableState kèm nút Retry) và giữ nguyên dữ liệu form để Admin thử lại. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu AdminDashboardPage.jsx, AdminDashboardNav.jsx, AdminMembersPanel.jsx, AdminRevenueMetrics.jsx, modals/*. |

### 53. UI-ADMIN-0053 — Admin [Hết hạn phiên 401 (Silent Refresh) & Chặn mất quyền 403] — Tab Overview: tính và hiển thị doanh thu AdminRevenueMetrics (10% Admin Platform / 90% Resident Chef) [UI-ADMIN-0053]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 53 |
| 2 | **ID/Mã kiểm thử** | UI-ADMIN-0053 |
| 3 | **Tên kiểm thử** | Admin [Hết hạn phiên 401 (Silent Refresh) & Chặn mất quyền 403] — Tab Overview: tính và hiển thị doanh thu AdminRevenueMetrics (10% Admin Platform / 90% Resident Chef) [UI-ADMIN-0053] |
| 4 | **Mô tả kiểm thử** | Kiểm thử nghiệp vụ quản trị ở nhánh [Hết hạn phiên 401 (Silent Refresh) & Chặn mất quyền 403]: Tab Overview: tính và hiển thị doanh thu AdminRevenueMetrics (10% Admin Platform / 90% Resident Chef). |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Admin API qua Gateway hoặc mock phân trang PagedResult; kiểm thử chặt quyền ADMIN vs MEMBER/CHEF/Guest. |
| 6 | **Các bước thực hiện** | 1. Đăng nhập tài khoản ADMIN và mở /admin.<br>2. Thiết lập điều kiện nhánh: Mock API trả 401 lần 1 rồi refresh thất bại / hoặc trả 403 Forbidden khi tài khoản bị thu hồi quyền ADMIN.<br>3. Thực hiện thao tác: Tab Overview: tính và hiển thị doanh thu AdminRevenueMetrics (10% Admin Platform / 90% Resident Chef).<br>4. Xác minh lời gọi API, trạng thái bảng/modal, thông báo và DOM. |
| 7 | **Dữ liệu để kiểm thử** | workflow='overview_revenue'; GET /api/users/admin/revenue + summary counts; branch='auth401_403' (Mock API trả 401 lần 1 rồi refresh thất bại / hoặc trả 403 Forbidden khi tài khoản bị thu hồi quyền ADMIN) |
| 8 | **Kết quả mong đợi** | Khi gọi API cho 'Tab Overview: tính và hiển thị doanh thu AdminRevenueMetrics (10% Admin Platform / 90% Resident Chef)' gặp 401: interceptor chỉ thử POST /api/auth/refresh-token đúng 1 lần; nếu refresh thất bại hoặc nhận 403 Forbidden, hủy thao tác quản trị an toàn, xóa token hết hạn và yêu cầu xác thực lại mà không rò rỉ dữ liệu Admin. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu AdminDashboardPage.jsx, AdminDashboardNav.jsx, AdminMembersPanel.jsx, AdminRevenueMetrics.jsx, modals/*. |

### 54. UI-ADMIN-0054 — Admin [Biên dữ liệu Unicode dài & Chống XSS (<script> / javascript:)] — Tab Overview: tính và hiển thị doanh thu AdminRevenueMetrics (10% Admin Platform / 90% Resident Chef) [UI-ADMIN-0054]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 54 |
| 2 | **ID/Mã kiểm thử** | UI-ADMIN-0054 |
| 3 | **Tên kiểm thử** | Admin [Biên dữ liệu Unicode dài & Chống XSS (<script> / javascript:)] — Tab Overview: tính và hiển thị doanh thu AdminRevenueMetrics (10% Admin Platform / 90% Resident Chef) [UI-ADMIN-0054] |
| 4 | **Mô tả kiểm thử** | Kiểm thử nghiệp vụ quản trị ở nhánh [Biên dữ liệu Unicode dài & Chống XSS (<script> / javascript:)]: Tab Overview: tính và hiển thị doanh thu AdminRevenueMetrics (10% Admin Platform / 90% Resident Chef). |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Admin API qua Gateway hoặc mock phân trang PagedResult; kiểm thử chặt quyền ADMIN vs MEMBER/CHEF/Guest. |
| 6 | **Các bước thực hiện** | 1. Đăng nhập tài khoản ADMIN và mở /admin.<br>2. Thiết lập điều kiện nhánh: Dữ liệu đầu vào/phản hồi chứa tiếng Việt có dấu dài 500+ ký tự và chuỗi '<img src=x onerror=alert(1)>'.<br>3. Thực hiện thao tác: Tab Overview: tính và hiển thị doanh thu AdminRevenueMetrics (10% Admin Platform / 90% Resident Chef).<br>4. Xác minh lời gọi API, trạng thái bảng/modal, thông báo và DOM. |
| 7 | **Dữ liệu để kiểm thử** | workflow='overview_revenue'; GET /api/users/admin/revenue + summary counts; branch='xss_unicode' (Dữ liệu đầu vào/phản hồi chứa tiếng Việt có dấu dài 500+ ký tự và chuỗi '<img src=x onerror=alert(1)>') |
| 8 | **Kết quả mong đợi** | Trong luồng 'Tab Overview: tính và hiển thị doanh thu AdminRevenueMetrics (10% Admin Platform / 90% Resident Chef)': chuỗi Unicode hiển thị đúng dấu không vỡ ô bảng/modal; mọi payload HTML/script/URL độc hại bị escape thành văn bản thuần hoặc bị chặn bởi isSupportedRecipeVideoUrl/getSafeMediaUrl, tuyệt đối không thực thi JavaScript. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu AdminDashboardPage.jsx, AdminDashboardNav.jsx, AdminMembersPanel.jsx, AdminRevenueMetrics.jsx, modals/*. |

### 55. UI-ADMIN-0055 — Admin [Điều hướng Bàn phím (Tab/Enter/Escape) & Khung nhìn Mobile 360x800] — Tab Overview: tính và hiển thị doanh thu AdminRevenueMetrics (10% Admin Platform / 90% Resident Chef) [UI-ADMIN-0055]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 55 |
| 2 | **ID/Mã kiểm thử** | UI-ADMIN-0055 |
| 3 | **Tên kiểm thử** | Admin [Điều hướng Bàn phím (Tab/Enter/Escape) & Khung nhìn Mobile 360x800] — Tab Overview: tính và hiển thị doanh thu AdminRevenueMetrics (10% Admin Platform / 90% Resident Chef) [UI-ADMIN-0055] |
| 4 | **Mô tả kiểm thử** | Kiểm thử nghiệp vụ quản trị ở nhánh [Điều hướng Bàn phím (Tab/Enter/Escape) & Khung nhìn Mobile 360x800]: Tab Overview: tính và hiển thị doanh thu AdminRevenueMetrics (10% Admin Platform / 90% Resident Chef). |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Admin API qua Gateway hoặc mock phân trang PagedResult; kiểm thử chặt quyền ADMIN vs MEMBER/CHEF/Guest. |
| 6 | **Các bước thực hiện** | 1. Đăng nhập tài khoản ADMIN và mở /admin.<br>2. Thiết lập điều kiện nhánh: Viewport 360x800 kết hợp thao tác thuần bàn phím (Tab, Shift+Tab, Enter, Escape).<br>3. Thực hiện thao tác: Tab Overview: tính và hiển thị doanh thu AdminRevenueMetrics (10% Admin Platform / 90% Resident Chef).<br>4. Xác minh lời gọi API, trạng thái bảng/modal, thông báo và DOM. |
| 7 | **Dữ liệu để kiểm thử** | workflow='overview_revenue'; GET /api/users/admin/revenue + summary counts; branch='kbd_mobile' (Viewport 360x800 kết hợp thao tác thuần bàn phím (Tab, Shift+Tab, Enter, Escape)) |
| 8 | **Kết quả mong đợi** | Thực hiện 'Tab Overview: tính và hiển thị doanh thu AdminRevenueMetrics (10% Admin Platform / 90% Resident Chef)' ở viewport 360x800 và bằng bàn phím: thanh tab và bảng nằm trong vùng cuộn ngang có kiểm soát không làm vỡ trang, modal (nếu mở) bẫy focus đúng chuẩn và nhấn Escape đóng/trả focus về nút kích hoạt. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu AdminDashboardPage.jsx, AdminDashboardNav.jsx, AdminMembersPanel.jsx, AdminRevenueMetrics.jsx, modals/*. |

### 56. UI-ADMIN-0056 — Admin [Kịch bản chuẩn (Happy Path 200/201)] — Tab Overview: tổng hợp đa nguồn bằng Promise.allSettled khi tải số liệu các phân hệ [UI-ADMIN-0056]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 56 |
| 2 | **ID/Mã kiểm thử** | UI-ADMIN-0056 |
| 3 | **Tên kiểm thử** | Admin [Kịch bản chuẩn (Happy Path 200/201)] — Tab Overview: tổng hợp đa nguồn bằng Promise.allSettled khi tải số liệu các phân hệ [UI-ADMIN-0056] |
| 4 | **Mô tả kiểm thử** | Kiểm thử nghiệp vụ quản trị ở nhánh [Kịch bản chuẩn (Happy Path 200/201)]: Tab Overview: tổng hợp đa nguồn bằng Promise.allSettled khi tải số liệu các phân hệ. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Admin API qua Gateway hoặc mock phân trang PagedResult; kiểm thử chặt quyền ADMIN vs MEMBER/CHEF/Guest. |
| 6 | **Các bước thực hiện** | 1. Đăng nhập tài khoản ADMIN và mở /admin.<br>2. Thiết lập điều kiện nhánh: API trả 200/201 đúng contract.<br>3. Thực hiện thao tác: Tab Overview: tổng hợp đa nguồn bằng Promise.allSettled khi tải số liệu các phân hệ.<br>4. Xác minh lời gọi API, trạng thái bảng/modal, thông báo và DOM. |
| 7 | **Dữ liệu để kiểm thử** | workflow='overview_partial'; loadDashboardSummary tổng hợp recipes, tips, contests, members, revenue; branch='happy' (API trả 200/201 đúng contract) |
| 8 | **Kết quả mong đợi** | Các thẻ KPI đọc dữ liệu độc lập qua Promise.allSettled, hiển thị đúng mọi phân hệ phản hồi hợp lệ mà không làm sập toàn trang. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu AdminDashboardPage.jsx, AdminDashboardNav.jsx, AdminMembersPanel.jsx, AdminRevenueMetrics.jsx, modals/*. |

### 57. UI-ADMIN-0057 — Admin [Phục hồi lỗi Server 500 / Timeout mạng] — Tab Overview: tổng hợp đa nguồn bằng Promise.allSettled khi tải số liệu các phân hệ [UI-ADMIN-0057]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 57 |
| 2 | **ID/Mã kiểm thử** | UI-ADMIN-0057 |
| 3 | **Tên kiểm thử** | Admin [Phục hồi lỗi Server 500 / Timeout mạng] — Tab Overview: tổng hợp đa nguồn bằng Promise.allSettled khi tải số liệu các phân hệ [UI-ADMIN-0057] |
| 4 | **Mô tả kiểm thử** | Kiểm thử nghiệp vụ quản trị ở nhánh [Phục hồi lỗi Server 500 / Timeout mạng]: Tab Overview: tổng hợp đa nguồn bằng Promise.allSettled khi tải số liệu các phân hệ. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Admin API qua Gateway hoặc mock phân trang PagedResult; kiểm thử chặt quyền ADMIN vs MEMBER/CHEF/Guest. |
| 6 | **Các bước thực hiện** | 1. Đăng nhập tài khoản ADMIN và mở /admin.<br>2. Thiết lập điều kiện nhánh: Mock API mục tiêu trả HTTP 500 hoặc ECONNABORTED timeout.<br>3. Thực hiện thao tác: Tab Overview: tổng hợp đa nguồn bằng Promise.allSettled khi tải số liệu các phân hệ.<br>4. Xác minh lời gọi API, trạng thái bảng/modal, thông báo và DOM. |
| 7 | **Dữ liệu để kiểm thử** | workflow='overview_partial'; loadDashboardSummary tổng hợp recipes, tips, contests, members, revenue; branch='err500' (Mock API mục tiêu trả HTTP 500 hoặc ECONNABORTED timeout) |
| 8 | **Kết quả mong đợi** | Khi API của bước 'Tab Overview: tổng hợp đa nguồn bằng Promise.allSettled khi tải số liệu các phân hệ' gặp lỗi 500/timeout: tắt trạng thái loading/submitting, KHÔNG cập nhật giả hay làm hỏng dữ liệu bảng hiện tại, hiển thị thông báo lỗi thân thiện (role='alert' hoặc AdminTableState kèm nút Retry) và giữ nguyên dữ liệu form để Admin thử lại. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu AdminDashboardPage.jsx, AdminDashboardNav.jsx, AdminMembersPanel.jsx, AdminRevenueMetrics.jsx, modals/*. |

### 58. UI-ADMIN-0058 — Admin [Hết hạn phiên 401 (Silent Refresh) & Chặn mất quyền 403] — Tab Overview: tổng hợp đa nguồn bằng Promise.allSettled khi tải số liệu các phân hệ [UI-ADMIN-0058]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 58 |
| 2 | **ID/Mã kiểm thử** | UI-ADMIN-0058 |
| 3 | **Tên kiểm thử** | Admin [Hết hạn phiên 401 (Silent Refresh) & Chặn mất quyền 403] — Tab Overview: tổng hợp đa nguồn bằng Promise.allSettled khi tải số liệu các phân hệ [UI-ADMIN-0058] |
| 4 | **Mô tả kiểm thử** | Kiểm thử nghiệp vụ quản trị ở nhánh [Hết hạn phiên 401 (Silent Refresh) & Chặn mất quyền 403]: Tab Overview: tổng hợp đa nguồn bằng Promise.allSettled khi tải số liệu các phân hệ. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Admin API qua Gateway hoặc mock phân trang PagedResult; kiểm thử chặt quyền ADMIN vs MEMBER/CHEF/Guest. |
| 6 | **Các bước thực hiện** | 1. Đăng nhập tài khoản ADMIN và mở /admin.<br>2. Thiết lập điều kiện nhánh: Mock API trả 401 lần 1 rồi refresh thất bại / hoặc trả 403 Forbidden khi tài khoản bị thu hồi quyền ADMIN.<br>3. Thực hiện thao tác: Tab Overview: tổng hợp đa nguồn bằng Promise.allSettled khi tải số liệu các phân hệ.<br>4. Xác minh lời gọi API, trạng thái bảng/modal, thông báo và DOM. |
| 7 | **Dữ liệu để kiểm thử** | workflow='overview_partial'; loadDashboardSummary tổng hợp recipes, tips, contests, members, revenue; branch='auth401_403' (Mock API trả 401 lần 1 rồi refresh thất bại / hoặc trả 403 Forbidden khi tài khoản bị thu hồi quyền ADMIN) |
| 8 | **Kết quả mong đợi** | Khi gọi API cho 'Tab Overview: tổng hợp đa nguồn bằng Promise.allSettled khi tải số liệu các phân hệ' gặp 401: interceptor chỉ thử POST /api/auth/refresh-token đúng 1 lần; nếu refresh thất bại hoặc nhận 403 Forbidden, hủy thao tác quản trị an toàn, xóa token hết hạn và yêu cầu xác thực lại mà không rò rỉ dữ liệu Admin. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu AdminDashboardPage.jsx, AdminDashboardNav.jsx, AdminMembersPanel.jsx, AdminRevenueMetrics.jsx, modals/*. |

### 59. UI-ADMIN-0059 — Admin [Biên dữ liệu Unicode dài & Chống XSS (<script> / javascript:)] — Tab Overview: tổng hợp đa nguồn bằng Promise.allSettled khi tải số liệu các phân hệ [UI-ADMIN-0059]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 59 |
| 2 | **ID/Mã kiểm thử** | UI-ADMIN-0059 |
| 3 | **Tên kiểm thử** | Admin [Biên dữ liệu Unicode dài & Chống XSS (<script> / javascript:)] — Tab Overview: tổng hợp đa nguồn bằng Promise.allSettled khi tải số liệu các phân hệ [UI-ADMIN-0059] |
| 4 | **Mô tả kiểm thử** | Kiểm thử nghiệp vụ quản trị ở nhánh [Biên dữ liệu Unicode dài & Chống XSS (<script> / javascript:)]: Tab Overview: tổng hợp đa nguồn bằng Promise.allSettled khi tải số liệu các phân hệ. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Admin API qua Gateway hoặc mock phân trang PagedResult; kiểm thử chặt quyền ADMIN vs MEMBER/CHEF/Guest. |
| 6 | **Các bước thực hiện** | 1. Đăng nhập tài khoản ADMIN và mở /admin.<br>2. Thiết lập điều kiện nhánh: Dữ liệu đầu vào/phản hồi chứa tiếng Việt có dấu dài 500+ ký tự và chuỗi '<img src=x onerror=alert(1)>'.<br>3. Thực hiện thao tác: Tab Overview: tổng hợp đa nguồn bằng Promise.allSettled khi tải số liệu các phân hệ.<br>4. Xác minh lời gọi API, trạng thái bảng/modal, thông báo và DOM. |
| 7 | **Dữ liệu để kiểm thử** | workflow='overview_partial'; loadDashboardSummary tổng hợp recipes, tips, contests, members, revenue; branch='xss_unicode' (Dữ liệu đầu vào/phản hồi chứa tiếng Việt có dấu dài 500+ ký tự và chuỗi '<img src=x onerror=alert(1)>') |
| 8 | **Kết quả mong đợi** | Trong luồng 'Tab Overview: tổng hợp đa nguồn bằng Promise.allSettled khi tải số liệu các phân hệ': chuỗi Unicode hiển thị đúng dấu không vỡ ô bảng/modal; mọi payload HTML/script/URL độc hại bị escape thành văn bản thuần hoặc bị chặn bởi isSupportedRecipeVideoUrl/getSafeMediaUrl, tuyệt đối không thực thi JavaScript. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu AdminDashboardPage.jsx, AdminDashboardNav.jsx, AdminMembersPanel.jsx, AdminRevenueMetrics.jsx, modals/*. |

### 60. UI-ADMIN-0060 — Admin [Điều hướng Bàn phím (Tab/Enter/Escape) & Khung nhìn Mobile 360x800] — Tab Overview: tổng hợp đa nguồn bằng Promise.allSettled khi tải số liệu các phân hệ [UI-ADMIN-0060]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 60 |
| 2 | **ID/Mã kiểm thử** | UI-ADMIN-0060 |
| 3 | **Tên kiểm thử** | Admin [Điều hướng Bàn phím (Tab/Enter/Escape) & Khung nhìn Mobile 360x800] — Tab Overview: tổng hợp đa nguồn bằng Promise.allSettled khi tải số liệu các phân hệ [UI-ADMIN-0060] |
| 4 | **Mô tả kiểm thử** | Kiểm thử nghiệp vụ quản trị ở nhánh [Điều hướng Bàn phím (Tab/Enter/Escape) & Khung nhìn Mobile 360x800]: Tab Overview: tổng hợp đa nguồn bằng Promise.allSettled khi tải số liệu các phân hệ. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Admin API qua Gateway hoặc mock phân trang PagedResult; kiểm thử chặt quyền ADMIN vs MEMBER/CHEF/Guest. |
| 6 | **Các bước thực hiện** | 1. Đăng nhập tài khoản ADMIN và mở /admin.<br>2. Thiết lập điều kiện nhánh: Viewport 360x800 kết hợp thao tác thuần bàn phím (Tab, Shift+Tab, Enter, Escape).<br>3. Thực hiện thao tác: Tab Overview: tổng hợp đa nguồn bằng Promise.allSettled khi tải số liệu các phân hệ.<br>4. Xác minh lời gọi API, trạng thái bảng/modal, thông báo và DOM. |
| 7 | **Dữ liệu để kiểm thử** | workflow='overview_partial'; loadDashboardSummary tổng hợp recipes, tips, contests, members, revenue; branch='kbd_mobile' (Viewport 360x800 kết hợp thao tác thuần bàn phím (Tab, Shift+Tab, Enter, Escape)) |
| 8 | **Kết quả mong đợi** | Thực hiện 'Tab Overview: tổng hợp đa nguồn bằng Promise.allSettled khi tải số liệu các phân hệ' ở viewport 360x800 và bằng bàn phím: thanh tab và bảng nằm trong vùng cuộn ngang có kiểm soát không làm vỡ trang, modal (nếu mở) bẫy focus đúng chuẩn và nhấn Escape đóng/trả focus về nút kích hoạt. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu AdminDashboardPage.jsx, AdminDashboardNav.jsx, AdminMembersPanel.jsx, AdminRevenueMetrics.jsx, modals/*. |

### 61. UI-ADMIN-0061 — Admin [Kịch bản chuẩn (Happy Path 200/201)] — Tab Recipes: tạo công thức mới (ARTICLE/VIDEO/TALKSHOW/LIVESHOW) qua AdminRecipeModal [UI-ADMIN-0061]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 61 |
| 2 | **ID/Mã kiểm thử** | UI-ADMIN-0061 |
| 3 | **Tên kiểm thử** | Admin [Kịch bản chuẩn (Happy Path 200/201)] — Tab Recipes: tạo công thức mới (ARTICLE/VIDEO/TALKSHOW/LIVESHOW) qua AdminRecipeModal [UI-ADMIN-0061] |
| 4 | **Mô tả kiểm thử** | Kiểm thử nghiệp vụ quản trị ở nhánh [Kịch bản chuẩn (Happy Path 200/201)]: Tab Recipes: tạo công thức mới (ARTICLE/VIDEO/TALKSHOW/LIVESHOW) qua AdminRecipeModal. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Admin API qua Gateway hoặc mock phân trang PagedResult; kiểm thử chặt quyền ADMIN vs MEMBER/CHEF/Guest. |
| 6 | **Các bước thực hiện** | 1. Đăng nhập tài khoản ADMIN và mở /admin.<br>2. Thiết lập điều kiện nhánh: API trả 200/201 đúng contract.<br>3. Thực hiện thao tác: Tab Recipes: tạo công thức mới (ARTICLE/VIDEO/TALKSHOW/LIVESHOW) qua AdminRecipeModal.<br>4. Xác minh lời gọi API, trạng thái bảng/modal, thông báo và DOM. |
| 7 | **Dữ liệu để kiểm thử** | workflow='recipe_create'; POST /api/recipes {title, categoryId, formatType, ingredients, cookingProcedure, isFree}; branch='happy' (API trả 200/201 đúng contract) |
| 8 | **Kết quả mong đợi** | POST /api/recipes trả 201; AdminRecipeModal đóng, hiện statusMessage thành công và bảng công thức tải lại có bản ghi mới. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu AdminDashboardPage.jsx, AdminDashboardNav.jsx, AdminMembersPanel.jsx, AdminRevenueMetrics.jsx, modals/*. |

### 62. UI-ADMIN-0062 — Admin [Phục hồi lỗi Server 500 / Timeout mạng] — Tab Recipes: tạo công thức mới (ARTICLE/VIDEO/TALKSHOW/LIVESHOW) qua AdminRecipeModal [UI-ADMIN-0062]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 62 |
| 2 | **ID/Mã kiểm thử** | UI-ADMIN-0062 |
| 3 | **Tên kiểm thử** | Admin [Phục hồi lỗi Server 500 / Timeout mạng] — Tab Recipes: tạo công thức mới (ARTICLE/VIDEO/TALKSHOW/LIVESHOW) qua AdminRecipeModal [UI-ADMIN-0062] |
| 4 | **Mô tả kiểm thử** | Kiểm thử nghiệp vụ quản trị ở nhánh [Phục hồi lỗi Server 500 / Timeout mạng]: Tab Recipes: tạo công thức mới (ARTICLE/VIDEO/TALKSHOW/LIVESHOW) qua AdminRecipeModal. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Admin API qua Gateway hoặc mock phân trang PagedResult; kiểm thử chặt quyền ADMIN vs MEMBER/CHEF/Guest. |
| 6 | **Các bước thực hiện** | 1. Đăng nhập tài khoản ADMIN và mở /admin.<br>2. Thiết lập điều kiện nhánh: Mock API mục tiêu trả HTTP 500 hoặc ECONNABORTED timeout.<br>3. Thực hiện thao tác: Tab Recipes: tạo công thức mới (ARTICLE/VIDEO/TALKSHOW/LIVESHOW) qua AdminRecipeModal.<br>4. Xác minh lời gọi API, trạng thái bảng/modal, thông báo và DOM. |
| 7 | **Dữ liệu để kiểm thử** | workflow='recipe_create'; POST /api/recipes {title, categoryId, formatType, ingredients, cookingProcedure, isFree}; branch='err500' (Mock API mục tiêu trả HTTP 500 hoặc ECONNABORTED timeout) |
| 8 | **Kết quả mong đợi** | Khi API của bước 'Tab Recipes: tạo công thức mới (ARTICLE/VIDEO/TALKSHOW/LIVESHOW) qua AdminRecipeModal' gặp lỗi 500/timeout: tắt trạng thái loading/submitting, KHÔNG cập nhật giả hay làm hỏng dữ liệu bảng hiện tại, hiển thị thông báo lỗi thân thiện (role='alert' hoặc AdminTableState kèm nút Retry) và giữ nguyên dữ liệu form để Admin thử lại. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu AdminDashboardPage.jsx, AdminDashboardNav.jsx, AdminMembersPanel.jsx, AdminRevenueMetrics.jsx, modals/*. |

### 63. UI-ADMIN-0063 — Admin [Hết hạn phiên 401 (Silent Refresh) & Chặn mất quyền 403] — Tab Recipes: tạo công thức mới (ARTICLE/VIDEO/TALKSHOW/LIVESHOW) qua AdminRecipeModal [UI-ADMIN-0063]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 63 |
| 2 | **ID/Mã kiểm thử** | UI-ADMIN-0063 |
| 3 | **Tên kiểm thử** | Admin [Hết hạn phiên 401 (Silent Refresh) & Chặn mất quyền 403] — Tab Recipes: tạo công thức mới (ARTICLE/VIDEO/TALKSHOW/LIVESHOW) qua AdminRecipeModal [UI-ADMIN-0063] |
| 4 | **Mô tả kiểm thử** | Kiểm thử nghiệp vụ quản trị ở nhánh [Hết hạn phiên 401 (Silent Refresh) & Chặn mất quyền 403]: Tab Recipes: tạo công thức mới (ARTICLE/VIDEO/TALKSHOW/LIVESHOW) qua AdminRecipeModal. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Admin API qua Gateway hoặc mock phân trang PagedResult; kiểm thử chặt quyền ADMIN vs MEMBER/CHEF/Guest. |
| 6 | **Các bước thực hiện** | 1. Đăng nhập tài khoản ADMIN và mở /admin.<br>2. Thiết lập điều kiện nhánh: Mock API trả 401 lần 1 rồi refresh thất bại / hoặc trả 403 Forbidden khi tài khoản bị thu hồi quyền ADMIN.<br>3. Thực hiện thao tác: Tab Recipes: tạo công thức mới (ARTICLE/VIDEO/TALKSHOW/LIVESHOW) qua AdminRecipeModal.<br>4. Xác minh lời gọi API, trạng thái bảng/modal, thông báo và DOM. |
| 7 | **Dữ liệu để kiểm thử** | workflow='recipe_create'; POST /api/recipes {title, categoryId, formatType, ingredients, cookingProcedure, isFree}; branch='auth401_403' (Mock API trả 401 lần 1 rồi refresh thất bại / hoặc trả 403 Forbidden khi tài khoản bị thu hồi quyền ADMIN) |
| 8 | **Kết quả mong đợi** | Khi gọi API cho 'Tab Recipes: tạo công thức mới (ARTICLE/VIDEO/TALKSHOW/LIVESHOW) qua AdminRecipeModal' gặp 401: interceptor chỉ thử POST /api/auth/refresh-token đúng 1 lần; nếu refresh thất bại hoặc nhận 403 Forbidden, hủy thao tác quản trị an toàn, xóa token hết hạn và yêu cầu xác thực lại mà không rò rỉ dữ liệu Admin. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu AdminDashboardPage.jsx, AdminDashboardNav.jsx, AdminMembersPanel.jsx, AdminRevenueMetrics.jsx, modals/*. |

### 64. UI-ADMIN-0064 — Admin [Biên dữ liệu Unicode dài & Chống XSS (<script> / javascript:)] — Tab Recipes: tạo công thức mới (ARTICLE/VIDEO/TALKSHOW/LIVESHOW) qua AdminRecipeModal [UI-ADMIN-0064]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 64 |
| 2 | **ID/Mã kiểm thử** | UI-ADMIN-0064 |
| 3 | **Tên kiểm thử** | Admin [Biên dữ liệu Unicode dài & Chống XSS (<script> / javascript:)] — Tab Recipes: tạo công thức mới (ARTICLE/VIDEO/TALKSHOW/LIVESHOW) qua AdminRecipeModal [UI-ADMIN-0064] |
| 4 | **Mô tả kiểm thử** | Kiểm thử nghiệp vụ quản trị ở nhánh [Biên dữ liệu Unicode dài & Chống XSS (<script> / javascript:)]: Tab Recipes: tạo công thức mới (ARTICLE/VIDEO/TALKSHOW/LIVESHOW) qua AdminRecipeModal. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Admin API qua Gateway hoặc mock phân trang PagedResult; kiểm thử chặt quyền ADMIN vs MEMBER/CHEF/Guest. |
| 6 | **Các bước thực hiện** | 1. Đăng nhập tài khoản ADMIN và mở /admin.<br>2. Thiết lập điều kiện nhánh: Dữ liệu đầu vào/phản hồi chứa tiếng Việt có dấu dài 500+ ký tự và chuỗi '<img src=x onerror=alert(1)>'.<br>3. Thực hiện thao tác: Tab Recipes: tạo công thức mới (ARTICLE/VIDEO/TALKSHOW/LIVESHOW) qua AdminRecipeModal.<br>4. Xác minh lời gọi API, trạng thái bảng/modal, thông báo và DOM. |
| 7 | **Dữ liệu để kiểm thử** | workflow='recipe_create'; POST /api/recipes {title, categoryId, formatType, ingredients, cookingProcedure, isFree}; branch='xss_unicode' (Dữ liệu đầu vào/phản hồi chứa tiếng Việt có dấu dài 500+ ký tự và chuỗi '<img src=x onerror=alert(1)>') |
| 8 | **Kết quả mong đợi** | Trong luồng 'Tab Recipes: tạo công thức mới (ARTICLE/VIDEO/TALKSHOW/LIVESHOW) qua AdminRecipeModal': chuỗi Unicode hiển thị đúng dấu không vỡ ô bảng/modal; mọi payload HTML/script/URL độc hại bị escape thành văn bản thuần hoặc bị chặn bởi isSupportedRecipeVideoUrl/getSafeMediaUrl, tuyệt đối không thực thi JavaScript. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu AdminDashboardPage.jsx, AdminDashboardNav.jsx, AdminMembersPanel.jsx, AdminRevenueMetrics.jsx, modals/*. |

### 65. UI-ADMIN-0065 — Admin [Điều hướng Bàn phím (Tab/Enter/Escape) & Khung nhìn Mobile 360x800] — Tab Recipes: tạo công thức mới (ARTICLE/VIDEO/TALKSHOW/LIVESHOW) qua AdminRecipeModal [UI-ADMIN-0065]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 65 |
| 2 | **ID/Mã kiểm thử** | UI-ADMIN-0065 |
| 3 | **Tên kiểm thử** | Admin [Điều hướng Bàn phím (Tab/Enter/Escape) & Khung nhìn Mobile 360x800] — Tab Recipes: tạo công thức mới (ARTICLE/VIDEO/TALKSHOW/LIVESHOW) qua AdminRecipeModal [UI-ADMIN-0065] |
| 4 | **Mô tả kiểm thử** | Kiểm thử nghiệp vụ quản trị ở nhánh [Điều hướng Bàn phím (Tab/Enter/Escape) & Khung nhìn Mobile 360x800]: Tab Recipes: tạo công thức mới (ARTICLE/VIDEO/TALKSHOW/LIVESHOW) qua AdminRecipeModal. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Admin API qua Gateway hoặc mock phân trang PagedResult; kiểm thử chặt quyền ADMIN vs MEMBER/CHEF/Guest. |
| 6 | **Các bước thực hiện** | 1. Đăng nhập tài khoản ADMIN và mở /admin.<br>2. Thiết lập điều kiện nhánh: Viewport 360x800 kết hợp thao tác thuần bàn phím (Tab, Shift+Tab, Enter, Escape).<br>3. Thực hiện thao tác: Tab Recipes: tạo công thức mới (ARTICLE/VIDEO/TALKSHOW/LIVESHOW) qua AdminRecipeModal.<br>4. Xác minh lời gọi API, trạng thái bảng/modal, thông báo và DOM. |
| 7 | **Dữ liệu để kiểm thử** | workflow='recipe_create'; POST /api/recipes {title, categoryId, formatType, ingredients, cookingProcedure, isFree}; branch='kbd_mobile' (Viewport 360x800 kết hợp thao tác thuần bàn phím (Tab, Shift+Tab, Enter, Escape)) |
| 8 | **Kết quả mong đợi** | Thực hiện 'Tab Recipes: tạo công thức mới (ARTICLE/VIDEO/TALKSHOW/LIVESHOW) qua AdminRecipeModal' ở viewport 360x800 và bằng bàn phím: thanh tab và bảng nằm trong vùng cuộn ngang có kiểm soát không làm vỡ trang, modal (nếu mở) bẫy focus đúng chuẩn và nhấn Escape đóng/trả focus về nút kích hoạt. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu AdminDashboardPage.jsx, AdminDashboardNav.jsx, AdminMembersPanel.jsx, AdminRevenueMetrics.jsx, modals/*. |

### 66. UI-ADMIN-0066 — Admin [Kịch bản chuẩn (Happy Path 200/201)] — Tab Recipes: tải lên video & ảnh bìa Cloudinary 3 bước ngay trong AdminRecipeModal [UI-ADMIN-0066]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 66 |
| 2 | **ID/Mã kiểm thử** | UI-ADMIN-0066 |
| 3 | **Tên kiểm thử** | Admin [Kịch bản chuẩn (Happy Path 200/201)] — Tab Recipes: tải lên video & ảnh bìa Cloudinary 3 bước ngay trong AdminRecipeModal [UI-ADMIN-0066] |
| 4 | **Mô tả kiểm thử** | Kiểm thử nghiệp vụ quản trị ở nhánh [Kịch bản chuẩn (Happy Path 200/201)]: Tab Recipes: tải lên video & ảnh bìa Cloudinary 3 bước ngay trong AdminRecipeModal. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Admin API qua Gateway hoặc mock phân trang PagedResult; kiểm thử chặt quyền ADMIN vs MEMBER/CHEF/Guest. |
| 6 | **Các bước thực hiện** | 1. Đăng nhập tài khoản ADMIN và mở /admin.<br>2. Thiết lập điều kiện nhánh: API trả 200/201 đúng contract.<br>3. Thực hiện thao tác: Tab Recipes: tải lên video & ảnh bìa Cloudinary 3 bước ngay trong AdminRecipeModal.<br>4. Xác minh lời gọi API, trạng thái bảng/modal, thông báo và DOM. |
| 7 | **Dữ liệu để kiểm thử** | workflow='recipe_media_upload'; uploadMediaFile(videoFile, 'video') + uploadMediaFile(thumbFile, 'image') -> POST /api/recipes; branch='happy' (API trả 200/201 đúng contract) |
| 8 | **Kết quả mong đợi** | Khóa nút lưu trong lúc uploadingRecipeVideo=true, nhận secureUrl HTTPS hợp lệ và lưu thành công vào công thức. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu AdminDashboardPage.jsx, AdminDashboardNav.jsx, AdminMembersPanel.jsx, AdminRevenueMetrics.jsx, modals/*. |

### 67. UI-ADMIN-0067 — Admin [Phục hồi lỗi Server 500 / Timeout mạng] — Tab Recipes: tải lên video & ảnh bìa Cloudinary 3 bước ngay trong AdminRecipeModal [UI-ADMIN-0067]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 67 |
| 2 | **ID/Mã kiểm thử** | UI-ADMIN-0067 |
| 3 | **Tên kiểm thử** | Admin [Phục hồi lỗi Server 500 / Timeout mạng] — Tab Recipes: tải lên video & ảnh bìa Cloudinary 3 bước ngay trong AdminRecipeModal [UI-ADMIN-0067] |
| 4 | **Mô tả kiểm thử** | Kiểm thử nghiệp vụ quản trị ở nhánh [Phục hồi lỗi Server 500 / Timeout mạng]: Tab Recipes: tải lên video & ảnh bìa Cloudinary 3 bước ngay trong AdminRecipeModal. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Admin API qua Gateway hoặc mock phân trang PagedResult; kiểm thử chặt quyền ADMIN vs MEMBER/CHEF/Guest. |
| 6 | **Các bước thực hiện** | 1. Đăng nhập tài khoản ADMIN và mở /admin.<br>2. Thiết lập điều kiện nhánh: Mock API mục tiêu trả HTTP 500 hoặc ECONNABORTED timeout.<br>3. Thực hiện thao tác: Tab Recipes: tải lên video & ảnh bìa Cloudinary 3 bước ngay trong AdminRecipeModal.<br>4. Xác minh lời gọi API, trạng thái bảng/modal, thông báo và DOM. |
| 7 | **Dữ liệu để kiểm thử** | workflow='recipe_media_upload'; uploadMediaFile(videoFile, 'video') + uploadMediaFile(thumbFile, 'image') -> POST /api/recipes; branch='err500' (Mock API mục tiêu trả HTTP 500 hoặc ECONNABORTED timeout) |
| 8 | **Kết quả mong đợi** | Khi API của bước 'Tab Recipes: tải lên video & ảnh bìa Cloudinary 3 bước ngay trong AdminRecipeModal' gặp lỗi 500/timeout: tắt trạng thái loading/submitting, KHÔNG cập nhật giả hay làm hỏng dữ liệu bảng hiện tại, hiển thị thông báo lỗi thân thiện (role='alert' hoặc AdminTableState kèm nút Retry) và giữ nguyên dữ liệu form để Admin thử lại. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu AdminDashboardPage.jsx, AdminDashboardNav.jsx, AdminMembersPanel.jsx, AdminRevenueMetrics.jsx, modals/*. |

### 68. UI-ADMIN-0068 — Admin [Hết hạn phiên 401 (Silent Refresh) & Chặn mất quyền 403] — Tab Recipes: tải lên video & ảnh bìa Cloudinary 3 bước ngay trong AdminRecipeModal [UI-ADMIN-0068]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 68 |
| 2 | **ID/Mã kiểm thử** | UI-ADMIN-0068 |
| 3 | **Tên kiểm thử** | Admin [Hết hạn phiên 401 (Silent Refresh) & Chặn mất quyền 403] — Tab Recipes: tải lên video & ảnh bìa Cloudinary 3 bước ngay trong AdminRecipeModal [UI-ADMIN-0068] |
| 4 | **Mô tả kiểm thử** | Kiểm thử nghiệp vụ quản trị ở nhánh [Hết hạn phiên 401 (Silent Refresh) & Chặn mất quyền 403]: Tab Recipes: tải lên video & ảnh bìa Cloudinary 3 bước ngay trong AdminRecipeModal. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Admin API qua Gateway hoặc mock phân trang PagedResult; kiểm thử chặt quyền ADMIN vs MEMBER/CHEF/Guest. |
| 6 | **Các bước thực hiện** | 1. Đăng nhập tài khoản ADMIN và mở /admin.<br>2. Thiết lập điều kiện nhánh: Mock API trả 401 lần 1 rồi refresh thất bại / hoặc trả 403 Forbidden khi tài khoản bị thu hồi quyền ADMIN.<br>3. Thực hiện thao tác: Tab Recipes: tải lên video & ảnh bìa Cloudinary 3 bước ngay trong AdminRecipeModal.<br>4. Xác minh lời gọi API, trạng thái bảng/modal, thông báo và DOM. |
| 7 | **Dữ liệu để kiểm thử** | workflow='recipe_media_upload'; uploadMediaFile(videoFile, 'video') + uploadMediaFile(thumbFile, 'image') -> POST /api/recipes; branch='auth401_403' (Mock API trả 401 lần 1 rồi refresh thất bại / hoặc trả 403 Forbidden khi tài khoản bị thu hồi quyền ADMIN) |
| 8 | **Kết quả mong đợi** | Khi gọi API cho 'Tab Recipes: tải lên video & ảnh bìa Cloudinary 3 bước ngay trong AdminRecipeModal' gặp 401: interceptor chỉ thử POST /api/auth/refresh-token đúng 1 lần; nếu refresh thất bại hoặc nhận 403 Forbidden, hủy thao tác quản trị an toàn, xóa token hết hạn và yêu cầu xác thực lại mà không rò rỉ dữ liệu Admin. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu AdminDashboardPage.jsx, AdminDashboardNav.jsx, AdminMembersPanel.jsx, AdminRevenueMetrics.jsx, modals/*. |

### 69. UI-ADMIN-0069 — Admin [Biên dữ liệu Unicode dài & Chống XSS (<script> / javascript:)] — Tab Recipes: tải lên video & ảnh bìa Cloudinary 3 bước ngay trong AdminRecipeModal [UI-ADMIN-0069]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 69 |
| 2 | **ID/Mã kiểm thử** | UI-ADMIN-0069 |
| 3 | **Tên kiểm thử** | Admin [Biên dữ liệu Unicode dài & Chống XSS (<script> / javascript:)] — Tab Recipes: tải lên video & ảnh bìa Cloudinary 3 bước ngay trong AdminRecipeModal [UI-ADMIN-0069] |
| 4 | **Mô tả kiểm thử** | Kiểm thử nghiệp vụ quản trị ở nhánh [Biên dữ liệu Unicode dài & Chống XSS (<script> / javascript:)]: Tab Recipes: tải lên video & ảnh bìa Cloudinary 3 bước ngay trong AdminRecipeModal. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Admin API qua Gateway hoặc mock phân trang PagedResult; kiểm thử chặt quyền ADMIN vs MEMBER/CHEF/Guest. |
| 6 | **Các bước thực hiện** | 1. Đăng nhập tài khoản ADMIN và mở /admin.<br>2. Thiết lập điều kiện nhánh: Dữ liệu đầu vào/phản hồi chứa tiếng Việt có dấu dài 500+ ký tự và chuỗi '<img src=x onerror=alert(1)>'.<br>3. Thực hiện thao tác: Tab Recipes: tải lên video & ảnh bìa Cloudinary 3 bước ngay trong AdminRecipeModal.<br>4. Xác minh lời gọi API, trạng thái bảng/modal, thông báo và DOM. |
| 7 | **Dữ liệu để kiểm thử** | workflow='recipe_media_upload'; uploadMediaFile(videoFile, 'video') + uploadMediaFile(thumbFile, 'image') -> POST /api/recipes; branch='xss_unicode' (Dữ liệu đầu vào/phản hồi chứa tiếng Việt có dấu dài 500+ ký tự và chuỗi '<img src=x onerror=alert(1)>') |
| 8 | **Kết quả mong đợi** | Trong luồng 'Tab Recipes: tải lên video & ảnh bìa Cloudinary 3 bước ngay trong AdminRecipeModal': chuỗi Unicode hiển thị đúng dấu không vỡ ô bảng/modal; mọi payload HTML/script/URL độc hại bị escape thành văn bản thuần hoặc bị chặn bởi isSupportedRecipeVideoUrl/getSafeMediaUrl, tuyệt đối không thực thi JavaScript. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu AdminDashboardPage.jsx, AdminDashboardNav.jsx, AdminMembersPanel.jsx, AdminRevenueMetrics.jsx, modals/*. |

### 70. UI-ADMIN-0070 — Admin [Điều hướng Bàn phím (Tab/Enter/Escape) & Khung nhìn Mobile 360x800] — Tab Recipes: tải lên video & ảnh bìa Cloudinary 3 bước ngay trong AdminRecipeModal [UI-ADMIN-0070]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 70 |
| 2 | **ID/Mã kiểm thử** | UI-ADMIN-0070 |
| 3 | **Tên kiểm thử** | Admin [Điều hướng Bàn phím (Tab/Enter/Escape) & Khung nhìn Mobile 360x800] — Tab Recipes: tải lên video & ảnh bìa Cloudinary 3 bước ngay trong AdminRecipeModal [UI-ADMIN-0070] |
| 4 | **Mô tả kiểm thử** | Kiểm thử nghiệp vụ quản trị ở nhánh [Điều hướng Bàn phím (Tab/Enter/Escape) & Khung nhìn Mobile 360x800]: Tab Recipes: tải lên video & ảnh bìa Cloudinary 3 bước ngay trong AdminRecipeModal. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Admin API qua Gateway hoặc mock phân trang PagedResult; kiểm thử chặt quyền ADMIN vs MEMBER/CHEF/Guest. |
| 6 | **Các bước thực hiện** | 1. Đăng nhập tài khoản ADMIN và mở /admin.<br>2. Thiết lập điều kiện nhánh: Viewport 360x800 kết hợp thao tác thuần bàn phím (Tab, Shift+Tab, Enter, Escape).<br>3. Thực hiện thao tác: Tab Recipes: tải lên video & ảnh bìa Cloudinary 3 bước ngay trong AdminRecipeModal.<br>4. Xác minh lời gọi API, trạng thái bảng/modal, thông báo và DOM. |
| 7 | **Dữ liệu để kiểm thử** | workflow='recipe_media_upload'; uploadMediaFile(videoFile, 'video') + uploadMediaFile(thumbFile, 'image') -> POST /api/recipes; branch='kbd_mobile' (Viewport 360x800 kết hợp thao tác thuần bàn phím (Tab, Shift+Tab, Enter, Escape)) |
| 8 | **Kết quả mong đợi** | Thực hiện 'Tab Recipes: tải lên video & ảnh bìa Cloudinary 3 bước ngay trong AdminRecipeModal' ở viewport 360x800 và bằng bàn phím: thanh tab và bảng nằm trong vùng cuộn ngang có kiểm soát không làm vỡ trang, modal (nếu mở) bẫy focus đúng chuẩn và nhấn Escape đóng/trả focus về nút kích hoạt. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu AdminDashboardPage.jsx, AdminDashboardNav.jsx, AdminMembersPanel.jsx, AdminRevenueMetrics.jsx, modals/*. |

### 71. UI-ADMIN-0071 — Admin [Kịch bản chuẩn (Happy Path 200/201)] — Tab Recipes: chỉnh sửa công thức hiện có qua AdminRecipeModal (PUT /api/recipes/:id) [UI-ADMIN-0071]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 71 |
| 2 | **ID/Mã kiểm thử** | UI-ADMIN-0071 |
| 3 | **Tên kiểm thử** | Admin [Kịch bản chuẩn (Happy Path 200/201)] — Tab Recipes: chỉnh sửa công thức hiện có qua AdminRecipeModal (PUT /api/recipes/:id) [UI-ADMIN-0071] |
| 4 | **Mô tả kiểm thử** | Kiểm thử nghiệp vụ quản trị ở nhánh [Kịch bản chuẩn (Happy Path 200/201)]: Tab Recipes: chỉnh sửa công thức hiện có qua AdminRecipeModal (PUT /api/recipes/:id). |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Admin API qua Gateway hoặc mock phân trang PagedResult; kiểm thử chặt quyền ADMIN vs MEMBER/CHEF/Guest. |
| 6 | **Các bước thực hiện** | 1. Đăng nhập tài khoản ADMIN và mở /admin.<br>2. Thiết lập điều kiện nhánh: API trả 200/201 đúng contract.<br>3. Thực hiện thao tác: Tab Recipes: chỉnh sửa công thức hiện có qua AdminRecipeModal (PUT /api/recipes/:id).<br>4. Xác minh lời gọi API, trạng thái bảng/modal, thông báo và DOM. |
| 7 | **Dữ liệu để kiểm thử** | workflow='recipe_edit'; PUT /api/recipes/501 cập nhật nội dung, định dạng và cờ isFree; branch='happy' (API trả 200/201 đúng contract) |
| 8 | **Kết quả mong đợi** | Nạp đúng dữ liệu hiện có của công thức 501 vào form, gửi PUT /api/recipes/501 -> 200 và cập nhật dòng tương ứng trên bảng. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu AdminDashboardPage.jsx, AdminDashboardNav.jsx, AdminMembersPanel.jsx, AdminRevenueMetrics.jsx, modals/*. |

### 72. UI-ADMIN-0072 — Admin [Phục hồi lỗi Server 500 / Timeout mạng] — Tab Recipes: chỉnh sửa công thức hiện có qua AdminRecipeModal (PUT /api/recipes/:id) [UI-ADMIN-0072]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 72 |
| 2 | **ID/Mã kiểm thử** | UI-ADMIN-0072 |
| 3 | **Tên kiểm thử** | Admin [Phục hồi lỗi Server 500 / Timeout mạng] — Tab Recipes: chỉnh sửa công thức hiện có qua AdminRecipeModal (PUT /api/recipes/:id) [UI-ADMIN-0072] |
| 4 | **Mô tả kiểm thử** | Kiểm thử nghiệp vụ quản trị ở nhánh [Phục hồi lỗi Server 500 / Timeout mạng]: Tab Recipes: chỉnh sửa công thức hiện có qua AdminRecipeModal (PUT /api/recipes/:id). |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Admin API qua Gateway hoặc mock phân trang PagedResult; kiểm thử chặt quyền ADMIN vs MEMBER/CHEF/Guest. |
| 6 | **Các bước thực hiện** | 1. Đăng nhập tài khoản ADMIN và mở /admin.<br>2. Thiết lập điều kiện nhánh: Mock API mục tiêu trả HTTP 500 hoặc ECONNABORTED timeout.<br>3. Thực hiện thao tác: Tab Recipes: chỉnh sửa công thức hiện có qua AdminRecipeModal (PUT /api/recipes/:id).<br>4. Xác minh lời gọi API, trạng thái bảng/modal, thông báo và DOM. |
| 7 | **Dữ liệu để kiểm thử** | workflow='recipe_edit'; PUT /api/recipes/501 cập nhật nội dung, định dạng và cờ isFree; branch='err500' (Mock API mục tiêu trả HTTP 500 hoặc ECONNABORTED timeout) |
| 8 | **Kết quả mong đợi** | Khi API của bước 'Tab Recipes: chỉnh sửa công thức hiện có qua AdminRecipeModal (PUT /api/recipes/:id)' gặp lỗi 500/timeout: tắt trạng thái loading/submitting, KHÔNG cập nhật giả hay làm hỏng dữ liệu bảng hiện tại, hiển thị thông báo lỗi thân thiện (role='alert' hoặc AdminTableState kèm nút Retry) và giữ nguyên dữ liệu form để Admin thử lại. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu AdminDashboardPage.jsx, AdminDashboardNav.jsx, AdminMembersPanel.jsx, AdminRevenueMetrics.jsx, modals/*. |

### 73. UI-ADMIN-0073 — Admin [Hết hạn phiên 401 (Silent Refresh) & Chặn mất quyền 403] — Tab Recipes: chỉnh sửa công thức hiện có qua AdminRecipeModal (PUT /api/recipes/:id) [UI-ADMIN-0073]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 73 |
| 2 | **ID/Mã kiểm thử** | UI-ADMIN-0073 |
| 3 | **Tên kiểm thử** | Admin [Hết hạn phiên 401 (Silent Refresh) & Chặn mất quyền 403] — Tab Recipes: chỉnh sửa công thức hiện có qua AdminRecipeModal (PUT /api/recipes/:id) [UI-ADMIN-0073] |
| 4 | **Mô tả kiểm thử** | Kiểm thử nghiệp vụ quản trị ở nhánh [Hết hạn phiên 401 (Silent Refresh) & Chặn mất quyền 403]: Tab Recipes: chỉnh sửa công thức hiện có qua AdminRecipeModal (PUT /api/recipes/:id). |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Admin API qua Gateway hoặc mock phân trang PagedResult; kiểm thử chặt quyền ADMIN vs MEMBER/CHEF/Guest. |
| 6 | **Các bước thực hiện** | 1. Đăng nhập tài khoản ADMIN và mở /admin.<br>2. Thiết lập điều kiện nhánh: Mock API trả 401 lần 1 rồi refresh thất bại / hoặc trả 403 Forbidden khi tài khoản bị thu hồi quyền ADMIN.<br>3. Thực hiện thao tác: Tab Recipes: chỉnh sửa công thức hiện có qua AdminRecipeModal (PUT /api/recipes/:id).<br>4. Xác minh lời gọi API, trạng thái bảng/modal, thông báo và DOM. |
| 7 | **Dữ liệu để kiểm thử** | workflow='recipe_edit'; PUT /api/recipes/501 cập nhật nội dung, định dạng và cờ isFree; branch='auth401_403' (Mock API trả 401 lần 1 rồi refresh thất bại / hoặc trả 403 Forbidden khi tài khoản bị thu hồi quyền ADMIN) |
| 8 | **Kết quả mong đợi** | Khi gọi API cho 'Tab Recipes: chỉnh sửa công thức hiện có qua AdminRecipeModal (PUT /api/recipes/:id)' gặp 401: interceptor chỉ thử POST /api/auth/refresh-token đúng 1 lần; nếu refresh thất bại hoặc nhận 403 Forbidden, hủy thao tác quản trị an toàn, xóa token hết hạn và yêu cầu xác thực lại mà không rò rỉ dữ liệu Admin. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu AdminDashboardPage.jsx, AdminDashboardNav.jsx, AdminMembersPanel.jsx, AdminRevenueMetrics.jsx, modals/*. |

### 74. UI-ADMIN-0074 — Admin [Biên dữ liệu Unicode dài & Chống XSS (<script> / javascript:)] — Tab Recipes: chỉnh sửa công thức hiện có qua AdminRecipeModal (PUT /api/recipes/:id) [UI-ADMIN-0074]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 74 |
| 2 | **ID/Mã kiểm thử** | UI-ADMIN-0074 |
| 3 | **Tên kiểm thử** | Admin [Biên dữ liệu Unicode dài & Chống XSS (<script> / javascript:)] — Tab Recipes: chỉnh sửa công thức hiện có qua AdminRecipeModal (PUT /api/recipes/:id) [UI-ADMIN-0074] |
| 4 | **Mô tả kiểm thử** | Kiểm thử nghiệp vụ quản trị ở nhánh [Biên dữ liệu Unicode dài & Chống XSS (<script> / javascript:)]: Tab Recipes: chỉnh sửa công thức hiện có qua AdminRecipeModal (PUT /api/recipes/:id). |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Admin API qua Gateway hoặc mock phân trang PagedResult; kiểm thử chặt quyền ADMIN vs MEMBER/CHEF/Guest. |
| 6 | **Các bước thực hiện** | 1. Đăng nhập tài khoản ADMIN và mở /admin.<br>2. Thiết lập điều kiện nhánh: Dữ liệu đầu vào/phản hồi chứa tiếng Việt có dấu dài 500+ ký tự và chuỗi '<img src=x onerror=alert(1)>'.<br>3. Thực hiện thao tác: Tab Recipes: chỉnh sửa công thức hiện có qua AdminRecipeModal (PUT /api/recipes/:id).<br>4. Xác minh lời gọi API, trạng thái bảng/modal, thông báo và DOM. |
| 7 | **Dữ liệu để kiểm thử** | workflow='recipe_edit'; PUT /api/recipes/501 cập nhật nội dung, định dạng và cờ isFree; branch='xss_unicode' (Dữ liệu đầu vào/phản hồi chứa tiếng Việt có dấu dài 500+ ký tự và chuỗi '<img src=x onerror=alert(1)>') |
| 8 | **Kết quả mong đợi** | Trong luồng 'Tab Recipes: chỉnh sửa công thức hiện có qua AdminRecipeModal (PUT /api/recipes/:id)': chuỗi Unicode hiển thị đúng dấu không vỡ ô bảng/modal; mọi payload HTML/script/URL độc hại bị escape thành văn bản thuần hoặc bị chặn bởi isSupportedRecipeVideoUrl/getSafeMediaUrl, tuyệt đối không thực thi JavaScript. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu AdminDashboardPage.jsx, AdminDashboardNav.jsx, AdminMembersPanel.jsx, AdminRevenueMetrics.jsx, modals/*. |

### 75. UI-ADMIN-0075 — Admin [Điều hướng Bàn phím (Tab/Enter/Escape) & Khung nhìn Mobile 360x800] — Tab Recipes: chỉnh sửa công thức hiện có qua AdminRecipeModal (PUT /api/recipes/:id) [UI-ADMIN-0075]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 75 |
| 2 | **ID/Mã kiểm thử** | UI-ADMIN-0075 |
| 3 | **Tên kiểm thử** | Admin [Điều hướng Bàn phím (Tab/Enter/Escape) & Khung nhìn Mobile 360x800] — Tab Recipes: chỉnh sửa công thức hiện có qua AdminRecipeModal (PUT /api/recipes/:id) [UI-ADMIN-0075] |
| 4 | **Mô tả kiểm thử** | Kiểm thử nghiệp vụ quản trị ở nhánh [Điều hướng Bàn phím (Tab/Enter/Escape) & Khung nhìn Mobile 360x800]: Tab Recipes: chỉnh sửa công thức hiện có qua AdminRecipeModal (PUT /api/recipes/:id). |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Admin API qua Gateway hoặc mock phân trang PagedResult; kiểm thử chặt quyền ADMIN vs MEMBER/CHEF/Guest. |
| 6 | **Các bước thực hiện** | 1. Đăng nhập tài khoản ADMIN và mở /admin.<br>2. Thiết lập điều kiện nhánh: Viewport 360x800 kết hợp thao tác thuần bàn phím (Tab, Shift+Tab, Enter, Escape).<br>3. Thực hiện thao tác: Tab Recipes: chỉnh sửa công thức hiện có qua AdminRecipeModal (PUT /api/recipes/:id).<br>4. Xác minh lời gọi API, trạng thái bảng/modal, thông báo và DOM. |
| 7 | **Dữ liệu để kiểm thử** | workflow='recipe_edit'; PUT /api/recipes/501 cập nhật nội dung, định dạng và cờ isFree; branch='kbd_mobile' (Viewport 360x800 kết hợp thao tác thuần bàn phím (Tab, Shift+Tab, Enter, Escape)) |
| 8 | **Kết quả mong đợi** | Thực hiện 'Tab Recipes: chỉnh sửa công thức hiện có qua AdminRecipeModal (PUT /api/recipes/:id)' ở viewport 360x800 và bằng bàn phím: thanh tab và bảng nằm trong vùng cuộn ngang có kiểm soát không làm vỡ trang, modal (nếu mở) bẫy focus đúng chuẩn và nhấn Escape đóng/trả focus về nút kích hoạt. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu AdminDashboardPage.jsx, AdminDashboardNav.jsx, AdminMembersPanel.jsx, AdminRevenueMetrics.jsx, modals/*. |

### 76. UI-ADMIN-0076 — Admin [Kịch bản chuẩn (Happy Path 200/201)] — Tab Recipes: xóa công thức trên trang phân trang hiện tại (DELETE /api/recipes/:id) [UI-ADMIN-0076]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 76 |
| 2 | **ID/Mã kiểm thử** | UI-ADMIN-0076 |
| 3 | **Tên kiểm thử** | Admin [Kịch bản chuẩn (Happy Path 200/201)] — Tab Recipes: xóa công thức trên trang phân trang hiện tại (DELETE /api/recipes/:id) [UI-ADMIN-0076] |
| 4 | **Mô tả kiểm thử** | Kiểm thử nghiệp vụ quản trị ở nhánh [Kịch bản chuẩn (Happy Path 200/201)]: Tab Recipes: xóa công thức trên trang phân trang hiện tại (DELETE /api/recipes/:id). |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Admin API qua Gateway hoặc mock phân trang PagedResult; kiểm thử chặt quyền ADMIN vs MEMBER/CHEF/Guest. |
| 6 | **Các bước thực hiện** | 1. Đăng nhập tài khoản ADMIN và mở /admin.<br>2. Thiết lập điều kiện nhánh: API trả 200/201 đúng contract.<br>3. Thực hiện thao tác: Tab Recipes: xóa công thức trên trang phân trang hiện tại (DELETE /api/recipes/:id).<br>4. Xác minh lời gọi API, trạng thái bảng/modal, thông báo và DOM. |
| 7 | **Dữ liệu để kiểm thử** | workflow='recipe_delete'; Xác nhận xóa -> DELETE /api/recipes/509 trên page=2; branch='happy' (API trả 200/201 đúng contract) |
| 8 | **Kết quả mong đợi** | Xóa thành công bản ghi 509; nếu là dòng cuối cùng của trang 2 thì tự lùi về trang 1 hợp lệ và cập nhật tổng số. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu AdminDashboardPage.jsx, AdminDashboardNav.jsx, AdminMembersPanel.jsx, AdminRevenueMetrics.jsx, modals/*. |

### 77. UI-ADMIN-0077 — Admin [Phục hồi lỗi Server 500 / Timeout mạng] — Tab Recipes: xóa công thức trên trang phân trang hiện tại (DELETE /api/recipes/:id) [UI-ADMIN-0077]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 77 |
| 2 | **ID/Mã kiểm thử** | UI-ADMIN-0077 |
| 3 | **Tên kiểm thử** | Admin [Phục hồi lỗi Server 500 / Timeout mạng] — Tab Recipes: xóa công thức trên trang phân trang hiện tại (DELETE /api/recipes/:id) [UI-ADMIN-0077] |
| 4 | **Mô tả kiểm thử** | Kiểm thử nghiệp vụ quản trị ở nhánh [Phục hồi lỗi Server 500 / Timeout mạng]: Tab Recipes: xóa công thức trên trang phân trang hiện tại (DELETE /api/recipes/:id). |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Admin API qua Gateway hoặc mock phân trang PagedResult; kiểm thử chặt quyền ADMIN vs MEMBER/CHEF/Guest. |
| 6 | **Các bước thực hiện** | 1. Đăng nhập tài khoản ADMIN và mở /admin.<br>2. Thiết lập điều kiện nhánh: Mock API mục tiêu trả HTTP 500 hoặc ECONNABORTED timeout.<br>3. Thực hiện thao tác: Tab Recipes: xóa công thức trên trang phân trang hiện tại (DELETE /api/recipes/:id).<br>4. Xác minh lời gọi API, trạng thái bảng/modal, thông báo và DOM. |
| 7 | **Dữ liệu để kiểm thử** | workflow='recipe_delete'; Xác nhận xóa -> DELETE /api/recipes/509 trên page=2; branch='err500' (Mock API mục tiêu trả HTTP 500 hoặc ECONNABORTED timeout) |
| 8 | **Kết quả mong đợi** | Khi API của bước 'Tab Recipes: xóa công thức trên trang phân trang hiện tại (DELETE /api/recipes/:id)' gặp lỗi 500/timeout: tắt trạng thái loading/submitting, KHÔNG cập nhật giả hay làm hỏng dữ liệu bảng hiện tại, hiển thị thông báo lỗi thân thiện (role='alert' hoặc AdminTableState kèm nút Retry) và giữ nguyên dữ liệu form để Admin thử lại. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu AdminDashboardPage.jsx, AdminDashboardNav.jsx, AdminMembersPanel.jsx, AdminRevenueMetrics.jsx, modals/*. |

### 78. UI-ADMIN-0078 — Admin [Hết hạn phiên 401 (Silent Refresh) & Chặn mất quyền 403] — Tab Recipes: xóa công thức trên trang phân trang hiện tại (DELETE /api/recipes/:id) [UI-ADMIN-0078]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 78 |
| 2 | **ID/Mã kiểm thử** | UI-ADMIN-0078 |
| 3 | **Tên kiểm thử** | Admin [Hết hạn phiên 401 (Silent Refresh) & Chặn mất quyền 403] — Tab Recipes: xóa công thức trên trang phân trang hiện tại (DELETE /api/recipes/:id) [UI-ADMIN-0078] |
| 4 | **Mô tả kiểm thử** | Kiểm thử nghiệp vụ quản trị ở nhánh [Hết hạn phiên 401 (Silent Refresh) & Chặn mất quyền 403]: Tab Recipes: xóa công thức trên trang phân trang hiện tại (DELETE /api/recipes/:id). |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Admin API qua Gateway hoặc mock phân trang PagedResult; kiểm thử chặt quyền ADMIN vs MEMBER/CHEF/Guest. |
| 6 | **Các bước thực hiện** | 1. Đăng nhập tài khoản ADMIN và mở /admin.<br>2. Thiết lập điều kiện nhánh: Mock API trả 401 lần 1 rồi refresh thất bại / hoặc trả 403 Forbidden khi tài khoản bị thu hồi quyền ADMIN.<br>3. Thực hiện thao tác: Tab Recipes: xóa công thức trên trang phân trang hiện tại (DELETE /api/recipes/:id).<br>4. Xác minh lời gọi API, trạng thái bảng/modal, thông báo và DOM. |
| 7 | **Dữ liệu để kiểm thử** | workflow='recipe_delete'; Xác nhận xóa -> DELETE /api/recipes/509 trên page=2; branch='auth401_403' (Mock API trả 401 lần 1 rồi refresh thất bại / hoặc trả 403 Forbidden khi tài khoản bị thu hồi quyền ADMIN) |
| 8 | **Kết quả mong đợi** | Khi gọi API cho 'Tab Recipes: xóa công thức trên trang phân trang hiện tại (DELETE /api/recipes/:id)' gặp 401: interceptor chỉ thử POST /api/auth/refresh-token đúng 1 lần; nếu refresh thất bại hoặc nhận 403 Forbidden, hủy thao tác quản trị an toàn, xóa token hết hạn và yêu cầu xác thực lại mà không rò rỉ dữ liệu Admin. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu AdminDashboardPage.jsx, AdminDashboardNav.jsx, AdminMembersPanel.jsx, AdminRevenueMetrics.jsx, modals/*. |

### 79. UI-ADMIN-0079 — Admin [Biên dữ liệu Unicode dài & Chống XSS (<script> / javascript:)] — Tab Recipes: xóa công thức trên trang phân trang hiện tại (DELETE /api/recipes/:id) [UI-ADMIN-0079]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 79 |
| 2 | **ID/Mã kiểm thử** | UI-ADMIN-0079 |
| 3 | **Tên kiểm thử** | Admin [Biên dữ liệu Unicode dài & Chống XSS (<script> / javascript:)] — Tab Recipes: xóa công thức trên trang phân trang hiện tại (DELETE /api/recipes/:id) [UI-ADMIN-0079] |
| 4 | **Mô tả kiểm thử** | Kiểm thử nghiệp vụ quản trị ở nhánh [Biên dữ liệu Unicode dài & Chống XSS (<script> / javascript:)]: Tab Recipes: xóa công thức trên trang phân trang hiện tại (DELETE /api/recipes/:id). |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Admin API qua Gateway hoặc mock phân trang PagedResult; kiểm thử chặt quyền ADMIN vs MEMBER/CHEF/Guest. |
| 6 | **Các bước thực hiện** | 1. Đăng nhập tài khoản ADMIN và mở /admin.<br>2. Thiết lập điều kiện nhánh: Dữ liệu đầu vào/phản hồi chứa tiếng Việt có dấu dài 500+ ký tự và chuỗi '<img src=x onerror=alert(1)>'.<br>3. Thực hiện thao tác: Tab Recipes: xóa công thức trên trang phân trang hiện tại (DELETE /api/recipes/:id).<br>4. Xác minh lời gọi API, trạng thái bảng/modal, thông báo và DOM. |
| 7 | **Dữ liệu để kiểm thử** | workflow='recipe_delete'; Xác nhận xóa -> DELETE /api/recipes/509 trên page=2; branch='xss_unicode' (Dữ liệu đầu vào/phản hồi chứa tiếng Việt có dấu dài 500+ ký tự và chuỗi '<img src=x onerror=alert(1)>') |
| 8 | **Kết quả mong đợi** | Trong luồng 'Tab Recipes: xóa công thức trên trang phân trang hiện tại (DELETE /api/recipes/:id)': chuỗi Unicode hiển thị đúng dấu không vỡ ô bảng/modal; mọi payload HTML/script/URL độc hại bị escape thành văn bản thuần hoặc bị chặn bởi isSupportedRecipeVideoUrl/getSafeMediaUrl, tuyệt đối không thực thi JavaScript. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu AdminDashboardPage.jsx, AdminDashboardNav.jsx, AdminMembersPanel.jsx, AdminRevenueMetrics.jsx, modals/*. |

### 80. UI-ADMIN-0080 — Admin [Điều hướng Bàn phím (Tab/Enter/Escape) & Khung nhìn Mobile 360x800] — Tab Recipes: xóa công thức trên trang phân trang hiện tại (DELETE /api/recipes/:id) [UI-ADMIN-0080]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 80 |
| 2 | **ID/Mã kiểm thử** | UI-ADMIN-0080 |
| 3 | **Tên kiểm thử** | Admin [Điều hướng Bàn phím (Tab/Enter/Escape) & Khung nhìn Mobile 360x800] — Tab Recipes: xóa công thức trên trang phân trang hiện tại (DELETE /api/recipes/:id) [UI-ADMIN-0080] |
| 4 | **Mô tả kiểm thử** | Kiểm thử nghiệp vụ quản trị ở nhánh [Điều hướng Bàn phím (Tab/Enter/Escape) & Khung nhìn Mobile 360x800]: Tab Recipes: xóa công thức trên trang phân trang hiện tại (DELETE /api/recipes/:id). |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Admin API qua Gateway hoặc mock phân trang PagedResult; kiểm thử chặt quyền ADMIN vs MEMBER/CHEF/Guest. |
| 6 | **Các bước thực hiện** | 1. Đăng nhập tài khoản ADMIN và mở /admin.<br>2. Thiết lập điều kiện nhánh: Viewport 360x800 kết hợp thao tác thuần bàn phím (Tab, Shift+Tab, Enter, Escape).<br>3. Thực hiện thao tác: Tab Recipes: xóa công thức trên trang phân trang hiện tại (DELETE /api/recipes/:id).<br>4. Xác minh lời gọi API, trạng thái bảng/modal, thông báo và DOM. |
| 7 | **Dữ liệu để kiểm thử** | workflow='recipe_delete'; Xác nhận xóa -> DELETE /api/recipes/509 trên page=2; branch='kbd_mobile' (Viewport 360x800 kết hợp thao tác thuần bàn phím (Tab, Shift+Tab, Enter, Escape)) |
| 8 | **Kết quả mong đợi** | Thực hiện 'Tab Recipes: xóa công thức trên trang phân trang hiện tại (DELETE /api/recipes/:id)' ở viewport 360x800 và bằng bàn phím: thanh tab và bảng nằm trong vùng cuộn ngang có kiểm soát không làm vỡ trang, modal (nếu mở) bẫy focus đúng chuẩn và nhấn Escape đóng/trả focus về nút kích hoạt. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu AdminDashboardPage.jsx, AdminDashboardNav.jsx, AdminMembersPanel.jsx, AdminRevenueMetrics.jsx, modals/*. |

### 81. UI-ADMIN-0081 — Admin [Kịch bản chuẩn (Happy Path 200/201)] — Tab Tips: tạo mẹo nấu ăn mới (Free hoặc Members-Only) qua AdminTipModal [UI-ADMIN-0081]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 81 |
| 2 | **ID/Mã kiểm thử** | UI-ADMIN-0081 |
| 3 | **Tên kiểm thử** | Admin [Kịch bản chuẩn (Happy Path 200/201)] — Tab Tips: tạo mẹo nấu ăn mới (Free hoặc Members-Only) qua AdminTipModal [UI-ADMIN-0081] |
| 4 | **Mô tả kiểm thử** | Kiểm thử nghiệp vụ quản trị ở nhánh [Kịch bản chuẩn (Happy Path 200/201)]: Tab Tips: tạo mẹo nấu ăn mới (Free hoặc Members-Only) qua AdminTipModal. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Admin API qua Gateway hoặc mock phân trang PagedResult; kiểm thử chặt quyền ADMIN vs MEMBER/CHEF/Guest. |
| 6 | **Các bước thực hiện** | 1. Đăng nhập tài khoản ADMIN và mở /admin.<br>2. Thiết lập điều kiện nhánh: API trả 200/201 đúng contract.<br>3. Thực hiện thao tác: Tab Tips: tạo mẹo nấu ăn mới (Free hoặc Members-Only) qua AdminTipModal.<br>4. Xác minh lời gọi API, trạng thái bảng/modal, thông báo và DOM. |
| 7 | **Dữ liệu để kiểm thử** | workflow='tip_create'; POST /api/tips {title, content, isFree}; branch='happy' (API trả 200/201 đúng contract) |
| 8 | **Kết quả mong đợi** | POST /api/tips trả 201; đóng AdminTipModal, cập nhật danh sách mẹo và bộ đếm Free/Members. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu AdminDashboardPage.jsx, AdminDashboardNav.jsx, AdminMembersPanel.jsx, AdminRevenueMetrics.jsx, modals/*. |

### 82. UI-ADMIN-0082 — Admin [Phục hồi lỗi Server 500 / Timeout mạng] — Tab Tips: tạo mẹo nấu ăn mới (Free hoặc Members-Only) qua AdminTipModal [UI-ADMIN-0082]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 82 |
| 2 | **ID/Mã kiểm thử** | UI-ADMIN-0082 |
| 3 | **Tên kiểm thử** | Admin [Phục hồi lỗi Server 500 / Timeout mạng] — Tab Tips: tạo mẹo nấu ăn mới (Free hoặc Members-Only) qua AdminTipModal [UI-ADMIN-0082] |
| 4 | **Mô tả kiểm thử** | Kiểm thử nghiệp vụ quản trị ở nhánh [Phục hồi lỗi Server 500 / Timeout mạng]: Tab Tips: tạo mẹo nấu ăn mới (Free hoặc Members-Only) qua AdminTipModal. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Admin API qua Gateway hoặc mock phân trang PagedResult; kiểm thử chặt quyền ADMIN vs MEMBER/CHEF/Guest. |
| 6 | **Các bước thực hiện** | 1. Đăng nhập tài khoản ADMIN và mở /admin.<br>2. Thiết lập điều kiện nhánh: Mock API mục tiêu trả HTTP 500 hoặc ECONNABORTED timeout.<br>3. Thực hiện thao tác: Tab Tips: tạo mẹo nấu ăn mới (Free hoặc Members-Only) qua AdminTipModal.<br>4. Xác minh lời gọi API, trạng thái bảng/modal, thông báo và DOM. |
| 7 | **Dữ liệu để kiểm thử** | workflow='tip_create'; POST /api/tips {title, content, isFree}; branch='err500' (Mock API mục tiêu trả HTTP 500 hoặc ECONNABORTED timeout) |
| 8 | **Kết quả mong đợi** | Khi API của bước 'Tab Tips: tạo mẹo nấu ăn mới (Free hoặc Members-Only) qua AdminTipModal' gặp lỗi 500/timeout: tắt trạng thái loading/submitting, KHÔNG cập nhật giả hay làm hỏng dữ liệu bảng hiện tại, hiển thị thông báo lỗi thân thiện (role='alert' hoặc AdminTableState kèm nút Retry) và giữ nguyên dữ liệu form để Admin thử lại. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu AdminDashboardPage.jsx, AdminDashboardNav.jsx, AdminMembersPanel.jsx, AdminRevenueMetrics.jsx, modals/*. |

### 83. UI-ADMIN-0083 — Admin [Hết hạn phiên 401 (Silent Refresh) & Chặn mất quyền 403] — Tab Tips: tạo mẹo nấu ăn mới (Free hoặc Members-Only) qua AdminTipModal [UI-ADMIN-0083]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 83 |
| 2 | **ID/Mã kiểm thử** | UI-ADMIN-0083 |
| 3 | **Tên kiểm thử** | Admin [Hết hạn phiên 401 (Silent Refresh) & Chặn mất quyền 403] — Tab Tips: tạo mẹo nấu ăn mới (Free hoặc Members-Only) qua AdminTipModal [UI-ADMIN-0083] |
| 4 | **Mô tả kiểm thử** | Kiểm thử nghiệp vụ quản trị ở nhánh [Hết hạn phiên 401 (Silent Refresh) & Chặn mất quyền 403]: Tab Tips: tạo mẹo nấu ăn mới (Free hoặc Members-Only) qua AdminTipModal. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Admin API qua Gateway hoặc mock phân trang PagedResult; kiểm thử chặt quyền ADMIN vs MEMBER/CHEF/Guest. |
| 6 | **Các bước thực hiện** | 1. Đăng nhập tài khoản ADMIN và mở /admin.<br>2. Thiết lập điều kiện nhánh: Mock API trả 401 lần 1 rồi refresh thất bại / hoặc trả 403 Forbidden khi tài khoản bị thu hồi quyền ADMIN.<br>3. Thực hiện thao tác: Tab Tips: tạo mẹo nấu ăn mới (Free hoặc Members-Only) qua AdminTipModal.<br>4. Xác minh lời gọi API, trạng thái bảng/modal, thông báo và DOM. |
| 7 | **Dữ liệu để kiểm thử** | workflow='tip_create'; POST /api/tips {title, content, isFree}; branch='auth401_403' (Mock API trả 401 lần 1 rồi refresh thất bại / hoặc trả 403 Forbidden khi tài khoản bị thu hồi quyền ADMIN) |
| 8 | **Kết quả mong đợi** | Khi gọi API cho 'Tab Tips: tạo mẹo nấu ăn mới (Free hoặc Members-Only) qua AdminTipModal' gặp 401: interceptor chỉ thử POST /api/auth/refresh-token đúng 1 lần; nếu refresh thất bại hoặc nhận 403 Forbidden, hủy thao tác quản trị an toàn, xóa token hết hạn và yêu cầu xác thực lại mà không rò rỉ dữ liệu Admin. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu AdminDashboardPage.jsx, AdminDashboardNav.jsx, AdminMembersPanel.jsx, AdminRevenueMetrics.jsx, modals/*. |

### 84. UI-ADMIN-0084 — Admin [Biên dữ liệu Unicode dài & Chống XSS (<script> / javascript:)] — Tab Tips: tạo mẹo nấu ăn mới (Free hoặc Members-Only) qua AdminTipModal [UI-ADMIN-0084]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 84 |
| 2 | **ID/Mã kiểm thử** | UI-ADMIN-0084 |
| 3 | **Tên kiểm thử** | Admin [Biên dữ liệu Unicode dài & Chống XSS (<script> / javascript:)] — Tab Tips: tạo mẹo nấu ăn mới (Free hoặc Members-Only) qua AdminTipModal [UI-ADMIN-0084] |
| 4 | **Mô tả kiểm thử** | Kiểm thử nghiệp vụ quản trị ở nhánh [Biên dữ liệu Unicode dài & Chống XSS (<script> / javascript:)]: Tab Tips: tạo mẹo nấu ăn mới (Free hoặc Members-Only) qua AdminTipModal. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Admin API qua Gateway hoặc mock phân trang PagedResult; kiểm thử chặt quyền ADMIN vs MEMBER/CHEF/Guest. |
| 6 | **Các bước thực hiện** | 1. Đăng nhập tài khoản ADMIN và mở /admin.<br>2. Thiết lập điều kiện nhánh: Dữ liệu đầu vào/phản hồi chứa tiếng Việt có dấu dài 500+ ký tự và chuỗi '<img src=x onerror=alert(1)>'.<br>3. Thực hiện thao tác: Tab Tips: tạo mẹo nấu ăn mới (Free hoặc Members-Only) qua AdminTipModal.<br>4. Xác minh lời gọi API, trạng thái bảng/modal, thông báo và DOM. |
| 7 | **Dữ liệu để kiểm thử** | workflow='tip_create'; POST /api/tips {title, content, isFree}; branch='xss_unicode' (Dữ liệu đầu vào/phản hồi chứa tiếng Việt có dấu dài 500+ ký tự và chuỗi '<img src=x onerror=alert(1)>') |
| 8 | **Kết quả mong đợi** | Trong luồng 'Tab Tips: tạo mẹo nấu ăn mới (Free hoặc Members-Only) qua AdminTipModal': chuỗi Unicode hiển thị đúng dấu không vỡ ô bảng/modal; mọi payload HTML/script/URL độc hại bị escape thành văn bản thuần hoặc bị chặn bởi isSupportedRecipeVideoUrl/getSafeMediaUrl, tuyệt đối không thực thi JavaScript. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu AdminDashboardPage.jsx, AdminDashboardNav.jsx, AdminMembersPanel.jsx, AdminRevenueMetrics.jsx, modals/*. |

### 85. UI-ADMIN-0085 — Admin [Điều hướng Bàn phím (Tab/Enter/Escape) & Khung nhìn Mobile 360x800] — Tab Tips: tạo mẹo nấu ăn mới (Free hoặc Members-Only) qua AdminTipModal [UI-ADMIN-0085]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 85 |
| 2 | **ID/Mã kiểm thử** | UI-ADMIN-0085 |
| 3 | **Tên kiểm thử** | Admin [Điều hướng Bàn phím (Tab/Enter/Escape) & Khung nhìn Mobile 360x800] — Tab Tips: tạo mẹo nấu ăn mới (Free hoặc Members-Only) qua AdminTipModal [UI-ADMIN-0085] |
| 4 | **Mô tả kiểm thử** | Kiểm thử nghiệp vụ quản trị ở nhánh [Điều hướng Bàn phím (Tab/Enter/Escape) & Khung nhìn Mobile 360x800]: Tab Tips: tạo mẹo nấu ăn mới (Free hoặc Members-Only) qua AdminTipModal. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Admin API qua Gateway hoặc mock phân trang PagedResult; kiểm thử chặt quyền ADMIN vs MEMBER/CHEF/Guest. |
| 6 | **Các bước thực hiện** | 1. Đăng nhập tài khoản ADMIN và mở /admin.<br>2. Thiết lập điều kiện nhánh: Viewport 360x800 kết hợp thao tác thuần bàn phím (Tab, Shift+Tab, Enter, Escape).<br>3. Thực hiện thao tác: Tab Tips: tạo mẹo nấu ăn mới (Free hoặc Members-Only) qua AdminTipModal.<br>4. Xác minh lời gọi API, trạng thái bảng/modal, thông báo và DOM. |
| 7 | **Dữ liệu để kiểm thử** | workflow='tip_create'; POST /api/tips {title, content, isFree}; branch='kbd_mobile' (Viewport 360x800 kết hợp thao tác thuần bàn phím (Tab, Shift+Tab, Enter, Escape)) |
| 8 | **Kết quả mong đợi** | Thực hiện 'Tab Tips: tạo mẹo nấu ăn mới (Free hoặc Members-Only) qua AdminTipModal' ở viewport 360x800 và bằng bàn phím: thanh tab và bảng nằm trong vùng cuộn ngang có kiểm soát không làm vỡ trang, modal (nếu mở) bẫy focus đúng chuẩn và nhấn Escape đóng/trả focus về nút kích hoạt. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu AdminDashboardPage.jsx, AdminDashboardNav.jsx, AdminMembersPanel.jsx, AdminRevenueMetrics.jsx, modals/*. |

### 86. UI-ADMIN-0086 — Admin [Kịch bản chuẩn (Happy Path 200/201)] — Tab Tips: chỉnh sửa nội dung mẹo nấu ăn hiện có (PUT /api/tips/:id) [UI-ADMIN-0086]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 86 |
| 2 | **ID/Mã kiểm thử** | UI-ADMIN-0086 |
| 3 | **Tên kiểm thử** | Admin [Kịch bản chuẩn (Happy Path 200/201)] — Tab Tips: chỉnh sửa nội dung mẹo nấu ăn hiện có (PUT /api/tips/:id) [UI-ADMIN-0086] |
| 4 | **Mô tả kiểm thử** | Kiểm thử nghiệp vụ quản trị ở nhánh [Kịch bản chuẩn (Happy Path 200/201)]: Tab Tips: chỉnh sửa nội dung mẹo nấu ăn hiện có (PUT /api/tips/:id). |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Admin API qua Gateway hoặc mock phân trang PagedResult; kiểm thử chặt quyền ADMIN vs MEMBER/CHEF/Guest. |
| 6 | **Các bước thực hiện** | 1. Đăng nhập tài khoản ADMIN và mở /admin.<br>2. Thiết lập điều kiện nhánh: API trả 200/201 đúng contract.<br>3. Thực hiện thao tác: Tab Tips: chỉnh sửa nội dung mẹo nấu ăn hiện có (PUT /api/tips/:id).<br>4. Xác minh lời gọi API, trạng thái bảng/modal, thông báo và DOM. |
| 7 | **Dữ liệu để kiểm thử** | workflow='tip_edit'; PUT /api/tips/201 {title, content, isFree}; branch='happy' (API trả 200/201 đúng contract) |
| 8 | **Kết quả mong đợi** | Điền sẵn dữ liệu mẹo 201 vào AdminTipModal, gửi PUT /api/tips/201 -> 200 và làm mới bảng Tips. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu AdminDashboardPage.jsx, AdminDashboardNav.jsx, AdminMembersPanel.jsx, AdminRevenueMetrics.jsx, modals/*. |

### 87. UI-ADMIN-0087 — Admin [Phục hồi lỗi Server 500 / Timeout mạng] — Tab Tips: chỉnh sửa nội dung mẹo nấu ăn hiện có (PUT /api/tips/:id) [UI-ADMIN-0087]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 87 |
| 2 | **ID/Mã kiểm thử** | UI-ADMIN-0087 |
| 3 | **Tên kiểm thử** | Admin [Phục hồi lỗi Server 500 / Timeout mạng] — Tab Tips: chỉnh sửa nội dung mẹo nấu ăn hiện có (PUT /api/tips/:id) [UI-ADMIN-0087] |
| 4 | **Mô tả kiểm thử** | Kiểm thử nghiệp vụ quản trị ở nhánh [Phục hồi lỗi Server 500 / Timeout mạng]: Tab Tips: chỉnh sửa nội dung mẹo nấu ăn hiện có (PUT /api/tips/:id). |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Admin API qua Gateway hoặc mock phân trang PagedResult; kiểm thử chặt quyền ADMIN vs MEMBER/CHEF/Guest. |
| 6 | **Các bước thực hiện** | 1. Đăng nhập tài khoản ADMIN và mở /admin.<br>2. Thiết lập điều kiện nhánh: Mock API mục tiêu trả HTTP 500 hoặc ECONNABORTED timeout.<br>3. Thực hiện thao tác: Tab Tips: chỉnh sửa nội dung mẹo nấu ăn hiện có (PUT /api/tips/:id).<br>4. Xác minh lời gọi API, trạng thái bảng/modal, thông báo và DOM. |
| 7 | **Dữ liệu để kiểm thử** | workflow='tip_edit'; PUT /api/tips/201 {title, content, isFree}; branch='err500' (Mock API mục tiêu trả HTTP 500 hoặc ECONNABORTED timeout) |
| 8 | **Kết quả mong đợi** | Khi API của bước 'Tab Tips: chỉnh sửa nội dung mẹo nấu ăn hiện có (PUT /api/tips/:id)' gặp lỗi 500/timeout: tắt trạng thái loading/submitting, KHÔNG cập nhật giả hay làm hỏng dữ liệu bảng hiện tại, hiển thị thông báo lỗi thân thiện (role='alert' hoặc AdminTableState kèm nút Retry) và giữ nguyên dữ liệu form để Admin thử lại. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu AdminDashboardPage.jsx, AdminDashboardNav.jsx, AdminMembersPanel.jsx, AdminRevenueMetrics.jsx, modals/*. |

### 88. UI-ADMIN-0088 — Admin [Hết hạn phiên 401 (Silent Refresh) & Chặn mất quyền 403] — Tab Tips: chỉnh sửa nội dung mẹo nấu ăn hiện có (PUT /api/tips/:id) [UI-ADMIN-0088]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 88 |
| 2 | **ID/Mã kiểm thử** | UI-ADMIN-0088 |
| 3 | **Tên kiểm thử** | Admin [Hết hạn phiên 401 (Silent Refresh) & Chặn mất quyền 403] — Tab Tips: chỉnh sửa nội dung mẹo nấu ăn hiện có (PUT /api/tips/:id) [UI-ADMIN-0088] |
| 4 | **Mô tả kiểm thử** | Kiểm thử nghiệp vụ quản trị ở nhánh [Hết hạn phiên 401 (Silent Refresh) & Chặn mất quyền 403]: Tab Tips: chỉnh sửa nội dung mẹo nấu ăn hiện có (PUT /api/tips/:id). |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Admin API qua Gateway hoặc mock phân trang PagedResult; kiểm thử chặt quyền ADMIN vs MEMBER/CHEF/Guest. |
| 6 | **Các bước thực hiện** | 1. Đăng nhập tài khoản ADMIN và mở /admin.<br>2. Thiết lập điều kiện nhánh: Mock API trả 401 lần 1 rồi refresh thất bại / hoặc trả 403 Forbidden khi tài khoản bị thu hồi quyền ADMIN.<br>3. Thực hiện thao tác: Tab Tips: chỉnh sửa nội dung mẹo nấu ăn hiện có (PUT /api/tips/:id).<br>4. Xác minh lời gọi API, trạng thái bảng/modal, thông báo và DOM. |
| 7 | **Dữ liệu để kiểm thử** | workflow='tip_edit'; PUT /api/tips/201 {title, content, isFree}; branch='auth401_403' (Mock API trả 401 lần 1 rồi refresh thất bại / hoặc trả 403 Forbidden khi tài khoản bị thu hồi quyền ADMIN) |
| 8 | **Kết quả mong đợi** | Khi gọi API cho 'Tab Tips: chỉnh sửa nội dung mẹo nấu ăn hiện có (PUT /api/tips/:id)' gặp 401: interceptor chỉ thử POST /api/auth/refresh-token đúng 1 lần; nếu refresh thất bại hoặc nhận 403 Forbidden, hủy thao tác quản trị an toàn, xóa token hết hạn và yêu cầu xác thực lại mà không rò rỉ dữ liệu Admin. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu AdminDashboardPage.jsx, AdminDashboardNav.jsx, AdminMembersPanel.jsx, AdminRevenueMetrics.jsx, modals/*. |

### 89. UI-ADMIN-0089 — Admin [Biên dữ liệu Unicode dài & Chống XSS (<script> / javascript:)] — Tab Tips: chỉnh sửa nội dung mẹo nấu ăn hiện có (PUT /api/tips/:id) [UI-ADMIN-0089]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 89 |
| 2 | **ID/Mã kiểm thử** | UI-ADMIN-0089 |
| 3 | **Tên kiểm thử** | Admin [Biên dữ liệu Unicode dài & Chống XSS (<script> / javascript:)] — Tab Tips: chỉnh sửa nội dung mẹo nấu ăn hiện có (PUT /api/tips/:id) [UI-ADMIN-0089] |
| 4 | **Mô tả kiểm thử** | Kiểm thử nghiệp vụ quản trị ở nhánh [Biên dữ liệu Unicode dài & Chống XSS (<script> / javascript:)]: Tab Tips: chỉnh sửa nội dung mẹo nấu ăn hiện có (PUT /api/tips/:id). |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Admin API qua Gateway hoặc mock phân trang PagedResult; kiểm thử chặt quyền ADMIN vs MEMBER/CHEF/Guest. |
| 6 | **Các bước thực hiện** | 1. Đăng nhập tài khoản ADMIN và mở /admin.<br>2. Thiết lập điều kiện nhánh: Dữ liệu đầu vào/phản hồi chứa tiếng Việt có dấu dài 500+ ký tự và chuỗi '<img src=x onerror=alert(1)>'.<br>3. Thực hiện thao tác: Tab Tips: chỉnh sửa nội dung mẹo nấu ăn hiện có (PUT /api/tips/:id).<br>4. Xác minh lời gọi API, trạng thái bảng/modal, thông báo và DOM. |
| 7 | **Dữ liệu để kiểm thử** | workflow='tip_edit'; PUT /api/tips/201 {title, content, isFree}; branch='xss_unicode' (Dữ liệu đầu vào/phản hồi chứa tiếng Việt có dấu dài 500+ ký tự và chuỗi '<img src=x onerror=alert(1)>') |
| 8 | **Kết quả mong đợi** | Trong luồng 'Tab Tips: chỉnh sửa nội dung mẹo nấu ăn hiện có (PUT /api/tips/:id)': chuỗi Unicode hiển thị đúng dấu không vỡ ô bảng/modal; mọi payload HTML/script/URL độc hại bị escape thành văn bản thuần hoặc bị chặn bởi isSupportedRecipeVideoUrl/getSafeMediaUrl, tuyệt đối không thực thi JavaScript. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu AdminDashboardPage.jsx, AdminDashboardNav.jsx, AdminMembersPanel.jsx, AdminRevenueMetrics.jsx, modals/*. |

### 90. UI-ADMIN-0090 — Admin [Điều hướng Bàn phím (Tab/Enter/Escape) & Khung nhìn Mobile 360x800] — Tab Tips: chỉnh sửa nội dung mẹo nấu ăn hiện có (PUT /api/tips/:id) [UI-ADMIN-0090]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 90 |
| 2 | **ID/Mã kiểm thử** | UI-ADMIN-0090 |
| 3 | **Tên kiểm thử** | Admin [Điều hướng Bàn phím (Tab/Enter/Escape) & Khung nhìn Mobile 360x800] — Tab Tips: chỉnh sửa nội dung mẹo nấu ăn hiện có (PUT /api/tips/:id) [UI-ADMIN-0090] |
| 4 | **Mô tả kiểm thử** | Kiểm thử nghiệp vụ quản trị ở nhánh [Điều hướng Bàn phím (Tab/Enter/Escape) & Khung nhìn Mobile 360x800]: Tab Tips: chỉnh sửa nội dung mẹo nấu ăn hiện có (PUT /api/tips/:id). |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Admin API qua Gateway hoặc mock phân trang PagedResult; kiểm thử chặt quyền ADMIN vs MEMBER/CHEF/Guest. |
| 6 | **Các bước thực hiện** | 1. Đăng nhập tài khoản ADMIN và mở /admin.<br>2. Thiết lập điều kiện nhánh: Viewport 360x800 kết hợp thao tác thuần bàn phím (Tab, Shift+Tab, Enter, Escape).<br>3. Thực hiện thao tác: Tab Tips: chỉnh sửa nội dung mẹo nấu ăn hiện có (PUT /api/tips/:id).<br>4. Xác minh lời gọi API, trạng thái bảng/modal, thông báo và DOM. |
| 7 | **Dữ liệu để kiểm thử** | workflow='tip_edit'; PUT /api/tips/201 {title, content, isFree}; branch='kbd_mobile' (Viewport 360x800 kết hợp thao tác thuần bàn phím (Tab, Shift+Tab, Enter, Escape)) |
| 8 | **Kết quả mong đợi** | Thực hiện 'Tab Tips: chỉnh sửa nội dung mẹo nấu ăn hiện có (PUT /api/tips/:id)' ở viewport 360x800 và bằng bàn phím: thanh tab và bảng nằm trong vùng cuộn ngang có kiểm soát không làm vỡ trang, modal (nếu mở) bẫy focus đúng chuẩn và nhấn Escape đóng/trả focus về nút kích hoạt. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu AdminDashboardPage.jsx, AdminDashboardNav.jsx, AdminMembersPanel.jsx, AdminRevenueMetrics.jsx, modals/*. |

### 91. UI-ADMIN-0091 — Admin [Kịch bản chuẩn (Happy Path 200/201)] — Tab Tips: xóa mẹo nấu ăn khỏi hệ thống (DELETE /api/tips/:id) [UI-ADMIN-0091]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 91 |
| 2 | **ID/Mã kiểm thử** | UI-ADMIN-0091 |
| 3 | **Tên kiểm thử** | Admin [Kịch bản chuẩn (Happy Path 200/201)] — Tab Tips: xóa mẹo nấu ăn khỏi hệ thống (DELETE /api/tips/:id) [UI-ADMIN-0091] |
| 4 | **Mô tả kiểm thử** | Kiểm thử nghiệp vụ quản trị ở nhánh [Kịch bản chuẩn (Happy Path 200/201)]: Tab Tips: xóa mẹo nấu ăn khỏi hệ thống (DELETE /api/tips/:id). |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Admin API qua Gateway hoặc mock phân trang PagedResult; kiểm thử chặt quyền ADMIN vs MEMBER/CHEF/Guest. |
| 6 | **Các bước thực hiện** | 1. Đăng nhập tài khoản ADMIN và mở /admin.<br>2. Thiết lập điều kiện nhánh: API trả 200/201 đúng contract.<br>3. Thực hiện thao tác: Tab Tips: xóa mẹo nấu ăn khỏi hệ thống (DELETE /api/tips/:id).<br>4. Xác minh lời gọi API, trạng thái bảng/modal, thông báo và DOM. |
| 7 | **Dữ liệu để kiểm thử** | workflow='tip_delete'; Xác nhận xóa -> DELETE /api/tips/201; branch='happy' (API trả 200/201 đúng contract) |
| 8 | **Kết quả mong đợi** | Gọi DELETE /api/tips/201 -> 200, gỡ bản ghi khỏi bảng và giảm bộ đếm tổng số mẹo đi 1. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu AdminDashboardPage.jsx, AdminDashboardNav.jsx, AdminMembersPanel.jsx, AdminRevenueMetrics.jsx, modals/*. |

### 92. UI-ADMIN-0092 — Admin [Phục hồi lỗi Server 500 / Timeout mạng] — Tab Tips: xóa mẹo nấu ăn khỏi hệ thống (DELETE /api/tips/:id) [UI-ADMIN-0092]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 92 |
| 2 | **ID/Mã kiểm thử** | UI-ADMIN-0092 |
| 3 | **Tên kiểm thử** | Admin [Phục hồi lỗi Server 500 / Timeout mạng] — Tab Tips: xóa mẹo nấu ăn khỏi hệ thống (DELETE /api/tips/:id) [UI-ADMIN-0092] |
| 4 | **Mô tả kiểm thử** | Kiểm thử nghiệp vụ quản trị ở nhánh [Phục hồi lỗi Server 500 / Timeout mạng]: Tab Tips: xóa mẹo nấu ăn khỏi hệ thống (DELETE /api/tips/:id). |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Admin API qua Gateway hoặc mock phân trang PagedResult; kiểm thử chặt quyền ADMIN vs MEMBER/CHEF/Guest. |
| 6 | **Các bước thực hiện** | 1. Đăng nhập tài khoản ADMIN và mở /admin.<br>2. Thiết lập điều kiện nhánh: Mock API mục tiêu trả HTTP 500 hoặc ECONNABORTED timeout.<br>3. Thực hiện thao tác: Tab Tips: xóa mẹo nấu ăn khỏi hệ thống (DELETE /api/tips/:id).<br>4. Xác minh lời gọi API, trạng thái bảng/modal, thông báo và DOM. |
| 7 | **Dữ liệu để kiểm thử** | workflow='tip_delete'; Xác nhận xóa -> DELETE /api/tips/201; branch='err500' (Mock API mục tiêu trả HTTP 500 hoặc ECONNABORTED timeout) |
| 8 | **Kết quả mong đợi** | Khi API của bước 'Tab Tips: xóa mẹo nấu ăn khỏi hệ thống (DELETE /api/tips/:id)' gặp lỗi 500/timeout: tắt trạng thái loading/submitting, KHÔNG cập nhật giả hay làm hỏng dữ liệu bảng hiện tại, hiển thị thông báo lỗi thân thiện (role='alert' hoặc AdminTableState kèm nút Retry) và giữ nguyên dữ liệu form để Admin thử lại. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu AdminDashboardPage.jsx, AdminDashboardNav.jsx, AdminMembersPanel.jsx, AdminRevenueMetrics.jsx, modals/*. |

### 93. UI-ADMIN-0093 — Admin [Hết hạn phiên 401 (Silent Refresh) & Chặn mất quyền 403] — Tab Tips: xóa mẹo nấu ăn khỏi hệ thống (DELETE /api/tips/:id) [UI-ADMIN-0093]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 93 |
| 2 | **ID/Mã kiểm thử** | UI-ADMIN-0093 |
| 3 | **Tên kiểm thử** | Admin [Hết hạn phiên 401 (Silent Refresh) & Chặn mất quyền 403] — Tab Tips: xóa mẹo nấu ăn khỏi hệ thống (DELETE /api/tips/:id) [UI-ADMIN-0093] |
| 4 | **Mô tả kiểm thử** | Kiểm thử nghiệp vụ quản trị ở nhánh [Hết hạn phiên 401 (Silent Refresh) & Chặn mất quyền 403]: Tab Tips: xóa mẹo nấu ăn khỏi hệ thống (DELETE /api/tips/:id). |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Admin API qua Gateway hoặc mock phân trang PagedResult; kiểm thử chặt quyền ADMIN vs MEMBER/CHEF/Guest. |
| 6 | **Các bước thực hiện** | 1. Đăng nhập tài khoản ADMIN và mở /admin.<br>2. Thiết lập điều kiện nhánh: Mock API trả 401 lần 1 rồi refresh thất bại / hoặc trả 403 Forbidden khi tài khoản bị thu hồi quyền ADMIN.<br>3. Thực hiện thao tác: Tab Tips: xóa mẹo nấu ăn khỏi hệ thống (DELETE /api/tips/:id).<br>4. Xác minh lời gọi API, trạng thái bảng/modal, thông báo và DOM. |
| 7 | **Dữ liệu để kiểm thử** | workflow='tip_delete'; Xác nhận xóa -> DELETE /api/tips/201; branch='auth401_403' (Mock API trả 401 lần 1 rồi refresh thất bại / hoặc trả 403 Forbidden khi tài khoản bị thu hồi quyền ADMIN) |
| 8 | **Kết quả mong đợi** | Khi gọi API cho 'Tab Tips: xóa mẹo nấu ăn khỏi hệ thống (DELETE /api/tips/:id)' gặp 401: interceptor chỉ thử POST /api/auth/refresh-token đúng 1 lần; nếu refresh thất bại hoặc nhận 403 Forbidden, hủy thao tác quản trị an toàn, xóa token hết hạn và yêu cầu xác thực lại mà không rò rỉ dữ liệu Admin. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu AdminDashboardPage.jsx, AdminDashboardNav.jsx, AdminMembersPanel.jsx, AdminRevenueMetrics.jsx, modals/*. |

### 94. UI-ADMIN-0094 — Admin [Biên dữ liệu Unicode dài & Chống XSS (<script> / javascript:)] — Tab Tips: xóa mẹo nấu ăn khỏi hệ thống (DELETE /api/tips/:id) [UI-ADMIN-0094]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 94 |
| 2 | **ID/Mã kiểm thử** | UI-ADMIN-0094 |
| 3 | **Tên kiểm thử** | Admin [Biên dữ liệu Unicode dài & Chống XSS (<script> / javascript:)] — Tab Tips: xóa mẹo nấu ăn khỏi hệ thống (DELETE /api/tips/:id) [UI-ADMIN-0094] |
| 4 | **Mô tả kiểm thử** | Kiểm thử nghiệp vụ quản trị ở nhánh [Biên dữ liệu Unicode dài & Chống XSS (<script> / javascript:)]: Tab Tips: xóa mẹo nấu ăn khỏi hệ thống (DELETE /api/tips/:id). |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Admin API qua Gateway hoặc mock phân trang PagedResult; kiểm thử chặt quyền ADMIN vs MEMBER/CHEF/Guest. |
| 6 | **Các bước thực hiện** | 1. Đăng nhập tài khoản ADMIN và mở /admin.<br>2. Thiết lập điều kiện nhánh: Dữ liệu đầu vào/phản hồi chứa tiếng Việt có dấu dài 500+ ký tự và chuỗi '<img src=x onerror=alert(1)>'.<br>3. Thực hiện thao tác: Tab Tips: xóa mẹo nấu ăn khỏi hệ thống (DELETE /api/tips/:id).<br>4. Xác minh lời gọi API, trạng thái bảng/modal, thông báo và DOM. |
| 7 | **Dữ liệu để kiểm thử** | workflow='tip_delete'; Xác nhận xóa -> DELETE /api/tips/201; branch='xss_unicode' (Dữ liệu đầu vào/phản hồi chứa tiếng Việt có dấu dài 500+ ký tự và chuỗi '<img src=x onerror=alert(1)>') |
| 8 | **Kết quả mong đợi** | Trong luồng 'Tab Tips: xóa mẹo nấu ăn khỏi hệ thống (DELETE /api/tips/:id)': chuỗi Unicode hiển thị đúng dấu không vỡ ô bảng/modal; mọi payload HTML/script/URL độc hại bị escape thành văn bản thuần hoặc bị chặn bởi isSupportedRecipeVideoUrl/getSafeMediaUrl, tuyệt đối không thực thi JavaScript. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu AdminDashboardPage.jsx, AdminDashboardNav.jsx, AdminMembersPanel.jsx, AdminRevenueMetrics.jsx, modals/*. |

### 95. UI-ADMIN-0095 — Admin [Điều hướng Bàn phím (Tab/Enter/Escape) & Khung nhìn Mobile 360x800] — Tab Tips: xóa mẹo nấu ăn khỏi hệ thống (DELETE /api/tips/:id) [UI-ADMIN-0095]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 95 |
| 2 | **ID/Mã kiểm thử** | UI-ADMIN-0095 |
| 3 | **Tên kiểm thử** | Admin [Điều hướng Bàn phím (Tab/Enter/Escape) & Khung nhìn Mobile 360x800] — Tab Tips: xóa mẹo nấu ăn khỏi hệ thống (DELETE /api/tips/:id) [UI-ADMIN-0095] |
| 4 | **Mô tả kiểm thử** | Kiểm thử nghiệp vụ quản trị ở nhánh [Điều hướng Bàn phím (Tab/Enter/Escape) & Khung nhìn Mobile 360x800]: Tab Tips: xóa mẹo nấu ăn khỏi hệ thống (DELETE /api/tips/:id). |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Admin API qua Gateway hoặc mock phân trang PagedResult; kiểm thử chặt quyền ADMIN vs MEMBER/CHEF/Guest. |
| 6 | **Các bước thực hiện** | 1. Đăng nhập tài khoản ADMIN và mở /admin.<br>2. Thiết lập điều kiện nhánh: Viewport 360x800 kết hợp thao tác thuần bàn phím (Tab, Shift+Tab, Enter, Escape).<br>3. Thực hiện thao tác: Tab Tips: xóa mẹo nấu ăn khỏi hệ thống (DELETE /api/tips/:id).<br>4. Xác minh lời gọi API, trạng thái bảng/modal, thông báo và DOM. |
| 7 | **Dữ liệu để kiểm thử** | workflow='tip_delete'; Xác nhận xóa -> DELETE /api/tips/201; branch='kbd_mobile' (Viewport 360x800 kết hợp thao tác thuần bàn phím (Tab, Shift+Tab, Enter, Escape)) |
| 8 | **Kết quả mong đợi** | Thực hiện 'Tab Tips: xóa mẹo nấu ăn khỏi hệ thống (DELETE /api/tips/:id)' ở viewport 360x800 và bằng bàn phím: thanh tab và bảng nằm trong vùng cuộn ngang có kiểm soát không làm vỡ trang, modal (nếu mở) bẫy focus đúng chuẩn và nhấn Escape đóng/trả focus về nút kích hoạt. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu AdminDashboardPage.jsx, AdminDashboardNav.jsx, AdminMembersPanel.jsx, AdminRevenueMetrics.jsx, modals/*. |

### 96. UI-ADMIN-0096 — Admin [Kịch bản chuẩn (Happy Path 200/201)] — Tab Contests: tạo cuộc thi ẩm thực mới (RECIPE/TIP) với khoảng thời gian startDate < endDate [UI-ADMIN-0096]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 96 |
| 2 | **ID/Mã kiểm thử** | UI-ADMIN-0096 |
| 3 | **Tên kiểm thử** | Admin [Kịch bản chuẩn (Happy Path 200/201)] — Tab Contests: tạo cuộc thi ẩm thực mới (RECIPE/TIP) với khoảng thời gian startDate < endDate [UI-ADMIN-0096] |
| 4 | **Mô tả kiểm thử** | Kiểm thử nghiệp vụ quản trị ở nhánh [Kịch bản chuẩn (Happy Path 200/201)]: Tab Contests: tạo cuộc thi ẩm thực mới (RECIPE/TIP) với khoảng thời gian startDate < endDate. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Admin API qua Gateway hoặc mock phân trang PagedResult; kiểm thử chặt quyền ADMIN vs MEMBER/CHEF/Guest. |
| 6 | **Các bước thực hiện** | 1. Đăng nhập tài khoản ADMIN và mở /admin.<br>2. Thiết lập điều kiện nhánh: API trả 200/201 đúng contract.<br>3. Thực hiện thao tác: Tab Contests: tạo cuộc thi ẩm thực mới (RECIPE/TIP) với khoảng thời gian startDate < endDate.<br>4. Xác minh lời gọi API, trạng thái bảng/modal, thông báo và DOM. |
| 7 | **Dữ liệu để kiểm thử** | workflow='contest_create'; POST /api/contests {title, description, contestType, prize, startDate, endDate}; branch='happy' (API trả 200/201 đúng contract) |
| 8 | **Kết quả mong đợi** | POST /api/contests trả 201; đóng AdminContestModal và hiển thị cuộc thi mới trong bảng quản trị. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu AdminDashboardPage.jsx, AdminDashboardNav.jsx, AdminMembersPanel.jsx, AdminRevenueMetrics.jsx, modals/*. |

### 97. UI-ADMIN-0097 — Admin [Phục hồi lỗi Server 500 / Timeout mạng] — Tab Contests: tạo cuộc thi ẩm thực mới (RECIPE/TIP) với khoảng thời gian startDate < endDate [UI-ADMIN-0097]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 97 |
| 2 | **ID/Mã kiểm thử** | UI-ADMIN-0097 |
| 3 | **Tên kiểm thử** | Admin [Phục hồi lỗi Server 500 / Timeout mạng] — Tab Contests: tạo cuộc thi ẩm thực mới (RECIPE/TIP) với khoảng thời gian startDate < endDate [UI-ADMIN-0097] |
| 4 | **Mô tả kiểm thử** | Kiểm thử nghiệp vụ quản trị ở nhánh [Phục hồi lỗi Server 500 / Timeout mạng]: Tab Contests: tạo cuộc thi ẩm thực mới (RECIPE/TIP) với khoảng thời gian startDate < endDate. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Admin API qua Gateway hoặc mock phân trang PagedResult; kiểm thử chặt quyền ADMIN vs MEMBER/CHEF/Guest. |
| 6 | **Các bước thực hiện** | 1. Đăng nhập tài khoản ADMIN và mở /admin.<br>2. Thiết lập điều kiện nhánh: Mock API mục tiêu trả HTTP 500 hoặc ECONNABORTED timeout.<br>3. Thực hiện thao tác: Tab Contests: tạo cuộc thi ẩm thực mới (RECIPE/TIP) với khoảng thời gian startDate < endDate.<br>4. Xác minh lời gọi API, trạng thái bảng/modal, thông báo và DOM. |
| 7 | **Dữ liệu để kiểm thử** | workflow='contest_create'; POST /api/contests {title, description, contestType, prize, startDate, endDate}; branch='err500' (Mock API mục tiêu trả HTTP 500 hoặc ECONNABORTED timeout) |
| 8 | **Kết quả mong đợi** | Khi API của bước 'Tab Contests: tạo cuộc thi ẩm thực mới (RECIPE/TIP) với khoảng thời gian startDate < endDate' gặp lỗi 500/timeout: tắt trạng thái loading/submitting, KHÔNG cập nhật giả hay làm hỏng dữ liệu bảng hiện tại, hiển thị thông báo lỗi thân thiện (role='alert' hoặc AdminTableState kèm nút Retry) và giữ nguyên dữ liệu form để Admin thử lại. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu AdminDashboardPage.jsx, AdminDashboardNav.jsx, AdminMembersPanel.jsx, AdminRevenueMetrics.jsx, modals/*. |

### 98. UI-ADMIN-0098 — Admin [Hết hạn phiên 401 (Silent Refresh) & Chặn mất quyền 403] — Tab Contests: tạo cuộc thi ẩm thực mới (RECIPE/TIP) với khoảng thời gian startDate < endDate [UI-ADMIN-0098]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 98 |
| 2 | **ID/Mã kiểm thử** | UI-ADMIN-0098 |
| 3 | **Tên kiểm thử** | Admin [Hết hạn phiên 401 (Silent Refresh) & Chặn mất quyền 403] — Tab Contests: tạo cuộc thi ẩm thực mới (RECIPE/TIP) với khoảng thời gian startDate < endDate [UI-ADMIN-0098] |
| 4 | **Mô tả kiểm thử** | Kiểm thử nghiệp vụ quản trị ở nhánh [Hết hạn phiên 401 (Silent Refresh) & Chặn mất quyền 403]: Tab Contests: tạo cuộc thi ẩm thực mới (RECIPE/TIP) với khoảng thời gian startDate < endDate. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Admin API qua Gateway hoặc mock phân trang PagedResult; kiểm thử chặt quyền ADMIN vs MEMBER/CHEF/Guest. |
| 6 | **Các bước thực hiện** | 1. Đăng nhập tài khoản ADMIN và mở /admin.<br>2. Thiết lập điều kiện nhánh: Mock API trả 401 lần 1 rồi refresh thất bại / hoặc trả 403 Forbidden khi tài khoản bị thu hồi quyền ADMIN.<br>3. Thực hiện thao tác: Tab Contests: tạo cuộc thi ẩm thực mới (RECIPE/TIP) với khoảng thời gian startDate < endDate.<br>4. Xác minh lời gọi API, trạng thái bảng/modal, thông báo và DOM. |
| 7 | **Dữ liệu để kiểm thử** | workflow='contest_create'; POST /api/contests {title, description, contestType, prize, startDate, endDate}; branch='auth401_403' (Mock API trả 401 lần 1 rồi refresh thất bại / hoặc trả 403 Forbidden khi tài khoản bị thu hồi quyền ADMIN) |
| 8 | **Kết quả mong đợi** | Khi gọi API cho 'Tab Contests: tạo cuộc thi ẩm thực mới (RECIPE/TIP) với khoảng thời gian startDate < endDate' gặp 401: interceptor chỉ thử POST /api/auth/refresh-token đúng 1 lần; nếu refresh thất bại hoặc nhận 403 Forbidden, hủy thao tác quản trị an toàn, xóa token hết hạn và yêu cầu xác thực lại mà không rò rỉ dữ liệu Admin. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu AdminDashboardPage.jsx, AdminDashboardNav.jsx, AdminMembersPanel.jsx, AdminRevenueMetrics.jsx, modals/*. |

### 99. UI-ADMIN-0099 — Admin [Biên dữ liệu Unicode dài & Chống XSS (<script> / javascript:)] — Tab Contests: tạo cuộc thi ẩm thực mới (RECIPE/TIP) với khoảng thời gian startDate < endDate [UI-ADMIN-0099]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 99 |
| 2 | **ID/Mã kiểm thử** | UI-ADMIN-0099 |
| 3 | **Tên kiểm thử** | Admin [Biên dữ liệu Unicode dài & Chống XSS (<script> / javascript:)] — Tab Contests: tạo cuộc thi ẩm thực mới (RECIPE/TIP) với khoảng thời gian startDate < endDate [UI-ADMIN-0099] |
| 4 | **Mô tả kiểm thử** | Kiểm thử nghiệp vụ quản trị ở nhánh [Biên dữ liệu Unicode dài & Chống XSS (<script> / javascript:)]: Tab Contests: tạo cuộc thi ẩm thực mới (RECIPE/TIP) với khoảng thời gian startDate < endDate. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Admin API qua Gateway hoặc mock phân trang PagedResult; kiểm thử chặt quyền ADMIN vs MEMBER/CHEF/Guest. |
| 6 | **Các bước thực hiện** | 1. Đăng nhập tài khoản ADMIN và mở /admin.<br>2. Thiết lập điều kiện nhánh: Dữ liệu đầu vào/phản hồi chứa tiếng Việt có dấu dài 500+ ký tự và chuỗi '<img src=x onerror=alert(1)>'.<br>3. Thực hiện thao tác: Tab Contests: tạo cuộc thi ẩm thực mới (RECIPE/TIP) với khoảng thời gian startDate < endDate.<br>4. Xác minh lời gọi API, trạng thái bảng/modal, thông báo và DOM. |
| 7 | **Dữ liệu để kiểm thử** | workflow='contest_create'; POST /api/contests {title, description, contestType, prize, startDate, endDate}; branch='xss_unicode' (Dữ liệu đầu vào/phản hồi chứa tiếng Việt có dấu dài 500+ ký tự và chuỗi '<img src=x onerror=alert(1)>') |
| 8 | **Kết quả mong đợi** | Trong luồng 'Tab Contests: tạo cuộc thi ẩm thực mới (RECIPE/TIP) với khoảng thời gian startDate < endDate': chuỗi Unicode hiển thị đúng dấu không vỡ ô bảng/modal; mọi payload HTML/script/URL độc hại bị escape thành văn bản thuần hoặc bị chặn bởi isSupportedRecipeVideoUrl/getSafeMediaUrl, tuyệt đối không thực thi JavaScript. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu AdminDashboardPage.jsx, AdminDashboardNav.jsx, AdminMembersPanel.jsx, AdminRevenueMetrics.jsx, modals/*. |

### 100. UI-ADMIN-0100 — Admin [Điều hướng Bàn phím (Tab/Enter/Escape) & Khung nhìn Mobile 360x800] — Tab Contests: tạo cuộc thi ẩm thực mới (RECIPE/TIP) với khoảng thời gian startDate < endDate [UI-ADMIN-0100]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 100 |
| 2 | **ID/Mã kiểm thử** | UI-ADMIN-0100 |
| 3 | **Tên kiểm thử** | Admin [Điều hướng Bàn phím (Tab/Enter/Escape) & Khung nhìn Mobile 360x800] — Tab Contests: tạo cuộc thi ẩm thực mới (RECIPE/TIP) với khoảng thời gian startDate < endDate [UI-ADMIN-0100] |
| 4 | **Mô tả kiểm thử** | Kiểm thử nghiệp vụ quản trị ở nhánh [Điều hướng Bàn phím (Tab/Enter/Escape) & Khung nhìn Mobile 360x800]: Tab Contests: tạo cuộc thi ẩm thực mới (RECIPE/TIP) với khoảng thời gian startDate < endDate. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Admin API qua Gateway hoặc mock phân trang PagedResult; kiểm thử chặt quyền ADMIN vs MEMBER/CHEF/Guest. |
| 6 | **Các bước thực hiện** | 1. Đăng nhập tài khoản ADMIN và mở /admin.<br>2. Thiết lập điều kiện nhánh: Viewport 360x800 kết hợp thao tác thuần bàn phím (Tab, Shift+Tab, Enter, Escape).<br>3. Thực hiện thao tác: Tab Contests: tạo cuộc thi ẩm thực mới (RECIPE/TIP) với khoảng thời gian startDate < endDate.<br>4. Xác minh lời gọi API, trạng thái bảng/modal, thông báo và DOM. |
| 7 | **Dữ liệu để kiểm thử** | workflow='contest_create'; POST /api/contests {title, description, contestType, prize, startDate, endDate}; branch='kbd_mobile' (Viewport 360x800 kết hợp thao tác thuần bàn phím (Tab, Shift+Tab, Enter, Escape)) |
| 8 | **Kết quả mong đợi** | Thực hiện 'Tab Contests: tạo cuộc thi ẩm thực mới (RECIPE/TIP) với khoảng thời gian startDate < endDate' ở viewport 360x800 và bằng bàn phím: thanh tab và bảng nằm trong vùng cuộn ngang có kiểm soát không làm vỡ trang, modal (nếu mở) bẫy focus đúng chuẩn và nhấn Escape đóng/trả focus về nút kích hoạt. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu AdminDashboardPage.jsx, AdminDashboardNav.jsx, AdminMembersPanel.jsx, AdminRevenueMetrics.jsx, modals/*. |

### 101. UI-ADMIN-0101 — Admin [Kịch bản chuẩn (Happy Path 200/201)] — Tab Contests: cập nhật thông tin và hạn nộp bài của cuộc thi (PUT /api/contests/:id) [UI-ADMIN-0101]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 101 |
| 2 | **ID/Mã kiểm thử** | UI-ADMIN-0101 |
| 3 | **Tên kiểm thử** | Admin [Kịch bản chuẩn (Happy Path 200/201)] — Tab Contests: cập nhật thông tin và hạn nộp bài của cuộc thi (PUT /api/contests/:id) [UI-ADMIN-0101] |
| 4 | **Mô tả kiểm thử** | Kiểm thử nghiệp vụ quản trị ở nhánh [Kịch bản chuẩn (Happy Path 200/201)]: Tab Contests: cập nhật thông tin và hạn nộp bài của cuộc thi (PUT /api/contests/:id). |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Admin API qua Gateway hoặc mock phân trang PagedResult; kiểm thử chặt quyền ADMIN vs MEMBER/CHEF/Guest. |
| 6 | **Các bước thực hiện** | 1. Đăng nhập tài khoản ADMIN và mở /admin.<br>2. Thiết lập điều kiện nhánh: API trả 200/201 đúng contract.<br>3. Thực hiện thao tác: Tab Contests: cập nhật thông tin và hạn nộp bài của cuộc thi (PUT /api/contests/:id).<br>4. Xác minh lời gọi API, trạng thái bảng/modal, thông báo và DOM. |
| 7 | **Dữ liệu để kiểm thử** | workflow='contest_edit'; PUT /api/contests/3001 cập nhật mô tả, giải thưởng và endDate hợp lệ; branch='happy' (API trả 200/201 đúng contract) |
| 8 | **Kết quả mong đợi** | Lưu thay đổi thành công qua PUT /api/contests/3001 -> 200 và phản ánh ngay thông tin mới trên bảng Contests. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu AdminDashboardPage.jsx, AdminDashboardNav.jsx, AdminMembersPanel.jsx, AdminRevenueMetrics.jsx, modals/*. |

### 102. UI-ADMIN-0102 — Admin [Phục hồi lỗi Server 500 / Timeout mạng] — Tab Contests: cập nhật thông tin và hạn nộp bài của cuộc thi (PUT /api/contests/:id) [UI-ADMIN-0102]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 102 |
| 2 | **ID/Mã kiểm thử** | UI-ADMIN-0102 |
| 3 | **Tên kiểm thử** | Admin [Phục hồi lỗi Server 500 / Timeout mạng] — Tab Contests: cập nhật thông tin và hạn nộp bài của cuộc thi (PUT /api/contests/:id) [UI-ADMIN-0102] |
| 4 | **Mô tả kiểm thử** | Kiểm thử nghiệp vụ quản trị ở nhánh [Phục hồi lỗi Server 500 / Timeout mạng]: Tab Contests: cập nhật thông tin và hạn nộp bài của cuộc thi (PUT /api/contests/:id). |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Admin API qua Gateway hoặc mock phân trang PagedResult; kiểm thử chặt quyền ADMIN vs MEMBER/CHEF/Guest. |
| 6 | **Các bước thực hiện** | 1. Đăng nhập tài khoản ADMIN và mở /admin.<br>2. Thiết lập điều kiện nhánh: Mock API mục tiêu trả HTTP 500 hoặc ECONNABORTED timeout.<br>3. Thực hiện thao tác: Tab Contests: cập nhật thông tin và hạn nộp bài của cuộc thi (PUT /api/contests/:id).<br>4. Xác minh lời gọi API, trạng thái bảng/modal, thông báo và DOM. |
| 7 | **Dữ liệu để kiểm thử** | workflow='contest_edit'; PUT /api/contests/3001 cập nhật mô tả, giải thưởng và endDate hợp lệ; branch='err500' (Mock API mục tiêu trả HTTP 500 hoặc ECONNABORTED timeout) |
| 8 | **Kết quả mong đợi** | Khi API của bước 'Tab Contests: cập nhật thông tin và hạn nộp bài của cuộc thi (PUT /api/contests/:id)' gặp lỗi 500/timeout: tắt trạng thái loading/submitting, KHÔNG cập nhật giả hay làm hỏng dữ liệu bảng hiện tại, hiển thị thông báo lỗi thân thiện (role='alert' hoặc AdminTableState kèm nút Retry) và giữ nguyên dữ liệu form để Admin thử lại. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu AdminDashboardPage.jsx, AdminDashboardNav.jsx, AdminMembersPanel.jsx, AdminRevenueMetrics.jsx, modals/*. |

### 103. UI-ADMIN-0103 — Admin [Hết hạn phiên 401 (Silent Refresh) & Chặn mất quyền 403] — Tab Contests: cập nhật thông tin và hạn nộp bài của cuộc thi (PUT /api/contests/:id) [UI-ADMIN-0103]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 103 |
| 2 | **ID/Mã kiểm thử** | UI-ADMIN-0103 |
| 3 | **Tên kiểm thử** | Admin [Hết hạn phiên 401 (Silent Refresh) & Chặn mất quyền 403] — Tab Contests: cập nhật thông tin và hạn nộp bài của cuộc thi (PUT /api/contests/:id) [UI-ADMIN-0103] |
| 4 | **Mô tả kiểm thử** | Kiểm thử nghiệp vụ quản trị ở nhánh [Hết hạn phiên 401 (Silent Refresh) & Chặn mất quyền 403]: Tab Contests: cập nhật thông tin và hạn nộp bài của cuộc thi (PUT /api/contests/:id). |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Admin API qua Gateway hoặc mock phân trang PagedResult; kiểm thử chặt quyền ADMIN vs MEMBER/CHEF/Guest. |
| 6 | **Các bước thực hiện** | 1. Đăng nhập tài khoản ADMIN và mở /admin.<br>2. Thiết lập điều kiện nhánh: Mock API trả 401 lần 1 rồi refresh thất bại / hoặc trả 403 Forbidden khi tài khoản bị thu hồi quyền ADMIN.<br>3. Thực hiện thao tác: Tab Contests: cập nhật thông tin và hạn nộp bài của cuộc thi (PUT /api/contests/:id).<br>4. Xác minh lời gọi API, trạng thái bảng/modal, thông báo và DOM. |
| 7 | **Dữ liệu để kiểm thử** | workflow='contest_edit'; PUT /api/contests/3001 cập nhật mô tả, giải thưởng và endDate hợp lệ; branch='auth401_403' (Mock API trả 401 lần 1 rồi refresh thất bại / hoặc trả 403 Forbidden khi tài khoản bị thu hồi quyền ADMIN) |
| 8 | **Kết quả mong đợi** | Khi gọi API cho 'Tab Contests: cập nhật thông tin và hạn nộp bài của cuộc thi (PUT /api/contests/:id)' gặp 401: interceptor chỉ thử POST /api/auth/refresh-token đúng 1 lần; nếu refresh thất bại hoặc nhận 403 Forbidden, hủy thao tác quản trị an toàn, xóa token hết hạn và yêu cầu xác thực lại mà không rò rỉ dữ liệu Admin. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu AdminDashboardPage.jsx, AdminDashboardNav.jsx, AdminMembersPanel.jsx, AdminRevenueMetrics.jsx, modals/*. |

### 104. UI-ADMIN-0104 — Admin [Biên dữ liệu Unicode dài & Chống XSS (<script> / javascript:)] — Tab Contests: cập nhật thông tin và hạn nộp bài của cuộc thi (PUT /api/contests/:id) [UI-ADMIN-0104]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 104 |
| 2 | **ID/Mã kiểm thử** | UI-ADMIN-0104 |
| 3 | **Tên kiểm thử** | Admin [Biên dữ liệu Unicode dài & Chống XSS (<script> / javascript:)] — Tab Contests: cập nhật thông tin và hạn nộp bài của cuộc thi (PUT /api/contests/:id) [UI-ADMIN-0104] |
| 4 | **Mô tả kiểm thử** | Kiểm thử nghiệp vụ quản trị ở nhánh [Biên dữ liệu Unicode dài & Chống XSS (<script> / javascript:)]: Tab Contests: cập nhật thông tin và hạn nộp bài của cuộc thi (PUT /api/contests/:id). |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Admin API qua Gateway hoặc mock phân trang PagedResult; kiểm thử chặt quyền ADMIN vs MEMBER/CHEF/Guest. |
| 6 | **Các bước thực hiện** | 1. Đăng nhập tài khoản ADMIN và mở /admin.<br>2. Thiết lập điều kiện nhánh: Dữ liệu đầu vào/phản hồi chứa tiếng Việt có dấu dài 500+ ký tự và chuỗi '<img src=x onerror=alert(1)>'.<br>3. Thực hiện thao tác: Tab Contests: cập nhật thông tin và hạn nộp bài của cuộc thi (PUT /api/contests/:id).<br>4. Xác minh lời gọi API, trạng thái bảng/modal, thông báo và DOM. |
| 7 | **Dữ liệu để kiểm thử** | workflow='contest_edit'; PUT /api/contests/3001 cập nhật mô tả, giải thưởng và endDate hợp lệ; branch='xss_unicode' (Dữ liệu đầu vào/phản hồi chứa tiếng Việt có dấu dài 500+ ký tự và chuỗi '<img src=x onerror=alert(1)>') |
| 8 | **Kết quả mong đợi** | Trong luồng 'Tab Contests: cập nhật thông tin và hạn nộp bài của cuộc thi (PUT /api/contests/:id)': chuỗi Unicode hiển thị đúng dấu không vỡ ô bảng/modal; mọi payload HTML/script/URL độc hại bị escape thành văn bản thuần hoặc bị chặn bởi isSupportedRecipeVideoUrl/getSafeMediaUrl, tuyệt đối không thực thi JavaScript. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu AdminDashboardPage.jsx, AdminDashboardNav.jsx, AdminMembersPanel.jsx, AdminRevenueMetrics.jsx, modals/*. |

### 105. UI-ADMIN-0105 — Admin [Điều hướng Bàn phím (Tab/Enter/Escape) & Khung nhìn Mobile 360x800] — Tab Contests: cập nhật thông tin và hạn nộp bài của cuộc thi (PUT /api/contests/:id) [UI-ADMIN-0105]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 105 |
| 2 | **ID/Mã kiểm thử** | UI-ADMIN-0105 |
| 3 | **Tên kiểm thử** | Admin [Điều hướng Bàn phím (Tab/Enter/Escape) & Khung nhìn Mobile 360x800] — Tab Contests: cập nhật thông tin và hạn nộp bài của cuộc thi (PUT /api/contests/:id) [UI-ADMIN-0105] |
| 4 | **Mô tả kiểm thử** | Kiểm thử nghiệp vụ quản trị ở nhánh [Điều hướng Bàn phím (Tab/Enter/Escape) & Khung nhìn Mobile 360x800]: Tab Contests: cập nhật thông tin và hạn nộp bài của cuộc thi (PUT /api/contests/:id). |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Admin API qua Gateway hoặc mock phân trang PagedResult; kiểm thử chặt quyền ADMIN vs MEMBER/CHEF/Guest. |
| 6 | **Các bước thực hiện** | 1. Đăng nhập tài khoản ADMIN và mở /admin.<br>2. Thiết lập điều kiện nhánh: Viewport 360x800 kết hợp thao tác thuần bàn phím (Tab, Shift+Tab, Enter, Escape).<br>3. Thực hiện thao tác: Tab Contests: cập nhật thông tin và hạn nộp bài của cuộc thi (PUT /api/contests/:id).<br>4. Xác minh lời gọi API, trạng thái bảng/modal, thông báo và DOM. |
| 7 | **Dữ liệu để kiểm thử** | workflow='contest_edit'; PUT /api/contests/3001 cập nhật mô tả, giải thưởng và endDate hợp lệ; branch='kbd_mobile' (Viewport 360x800 kết hợp thao tác thuần bàn phím (Tab, Shift+Tab, Enter, Escape)) |
| 8 | **Kết quả mong đợi** | Thực hiện 'Tab Contests: cập nhật thông tin và hạn nộp bài của cuộc thi (PUT /api/contests/:id)' ở viewport 360x800 và bằng bàn phím: thanh tab và bảng nằm trong vùng cuộn ngang có kiểm soát không làm vỡ trang, modal (nếu mở) bẫy focus đúng chuẩn và nhấn Escape đóng/trả focus về nút kích hoạt. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu AdminDashboardPage.jsx, AdminDashboardNav.jsx, AdminMembersPanel.jsx, AdminRevenueMetrics.jsx, modals/*. |

### 106. UI-ADMIN-0106 — Admin [Kịch bản chuẩn (Happy Path 200/201)] — Tab Contests: xóa cuộc thi sau khi xác nhận (DELETE /api/contests/:id) [UI-ADMIN-0106]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 106 |
| 2 | **ID/Mã kiểm thử** | UI-ADMIN-0106 |
| 3 | **Tên kiểm thử** | Admin [Kịch bản chuẩn (Happy Path 200/201)] — Tab Contests: xóa cuộc thi sau khi xác nhận (DELETE /api/contests/:id) [UI-ADMIN-0106] |
| 4 | **Mô tả kiểm thử** | Kiểm thử nghiệp vụ quản trị ở nhánh [Kịch bản chuẩn (Happy Path 200/201)]: Tab Contests: xóa cuộc thi sau khi xác nhận (DELETE /api/contests/:id). |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Admin API qua Gateway hoặc mock phân trang PagedResult; kiểm thử chặt quyền ADMIN vs MEMBER/CHEF/Guest. |
| 6 | **Các bước thực hiện** | 1. Đăng nhập tài khoản ADMIN và mở /admin.<br>2. Thiết lập điều kiện nhánh: API trả 200/201 đúng contract.<br>3. Thực hiện thao tác: Tab Contests: xóa cuộc thi sau khi xác nhận (DELETE /api/contests/:id).<br>4. Xác minh lời gọi API, trạng thái bảng/modal, thông báo và DOM. |
| 7 | **Dữ liệu để kiểm thử** | workflow='contest_delete'; Xác nhận xóa -> DELETE /api/contests/3001; branch='happy' (API trả 200/201 đúng contract) |
| 8 | **Kết quả mong đợi** | Gọi DELETE /api/contests/3001 -> 200, xóa dòng khỏi bảng và cập nhật totalCounts.contests. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu AdminDashboardPage.jsx, AdminDashboardNav.jsx, AdminMembersPanel.jsx, AdminRevenueMetrics.jsx, modals/*. |

### 107. UI-ADMIN-0107 — Admin [Phục hồi lỗi Server 500 / Timeout mạng] — Tab Contests: xóa cuộc thi sau khi xác nhận (DELETE /api/contests/:id) [UI-ADMIN-0107]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 107 |
| 2 | **ID/Mã kiểm thử** | UI-ADMIN-0107 |
| 3 | **Tên kiểm thử** | Admin [Phục hồi lỗi Server 500 / Timeout mạng] — Tab Contests: xóa cuộc thi sau khi xác nhận (DELETE /api/contests/:id) [UI-ADMIN-0107] |
| 4 | **Mô tả kiểm thử** | Kiểm thử nghiệp vụ quản trị ở nhánh [Phục hồi lỗi Server 500 / Timeout mạng]: Tab Contests: xóa cuộc thi sau khi xác nhận (DELETE /api/contests/:id). |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Admin API qua Gateway hoặc mock phân trang PagedResult; kiểm thử chặt quyền ADMIN vs MEMBER/CHEF/Guest. |
| 6 | **Các bước thực hiện** | 1. Đăng nhập tài khoản ADMIN và mở /admin.<br>2. Thiết lập điều kiện nhánh: Mock API mục tiêu trả HTTP 500 hoặc ECONNABORTED timeout.<br>3. Thực hiện thao tác: Tab Contests: xóa cuộc thi sau khi xác nhận (DELETE /api/contests/:id).<br>4. Xác minh lời gọi API, trạng thái bảng/modal, thông báo và DOM. |
| 7 | **Dữ liệu để kiểm thử** | workflow='contest_delete'; Xác nhận xóa -> DELETE /api/contests/3001; branch='err500' (Mock API mục tiêu trả HTTP 500 hoặc ECONNABORTED timeout) |
| 8 | **Kết quả mong đợi** | Khi API của bước 'Tab Contests: xóa cuộc thi sau khi xác nhận (DELETE /api/contests/:id)' gặp lỗi 500/timeout: tắt trạng thái loading/submitting, KHÔNG cập nhật giả hay làm hỏng dữ liệu bảng hiện tại, hiển thị thông báo lỗi thân thiện (role='alert' hoặc AdminTableState kèm nút Retry) và giữ nguyên dữ liệu form để Admin thử lại. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu AdminDashboardPage.jsx, AdminDashboardNav.jsx, AdminMembersPanel.jsx, AdminRevenueMetrics.jsx, modals/*. |

### 108. UI-ADMIN-0108 — Admin [Hết hạn phiên 401 (Silent Refresh) & Chặn mất quyền 403] — Tab Contests: xóa cuộc thi sau khi xác nhận (DELETE /api/contests/:id) [UI-ADMIN-0108]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 108 |
| 2 | **ID/Mã kiểm thử** | UI-ADMIN-0108 |
| 3 | **Tên kiểm thử** | Admin [Hết hạn phiên 401 (Silent Refresh) & Chặn mất quyền 403] — Tab Contests: xóa cuộc thi sau khi xác nhận (DELETE /api/contests/:id) [UI-ADMIN-0108] |
| 4 | **Mô tả kiểm thử** | Kiểm thử nghiệp vụ quản trị ở nhánh [Hết hạn phiên 401 (Silent Refresh) & Chặn mất quyền 403]: Tab Contests: xóa cuộc thi sau khi xác nhận (DELETE /api/contests/:id). |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Admin API qua Gateway hoặc mock phân trang PagedResult; kiểm thử chặt quyền ADMIN vs MEMBER/CHEF/Guest. |
| 6 | **Các bước thực hiện** | 1. Đăng nhập tài khoản ADMIN và mở /admin.<br>2. Thiết lập điều kiện nhánh: Mock API trả 401 lần 1 rồi refresh thất bại / hoặc trả 403 Forbidden khi tài khoản bị thu hồi quyền ADMIN.<br>3. Thực hiện thao tác: Tab Contests: xóa cuộc thi sau khi xác nhận (DELETE /api/contests/:id).<br>4. Xác minh lời gọi API, trạng thái bảng/modal, thông báo và DOM. |
| 7 | **Dữ liệu để kiểm thử** | workflow='contest_delete'; Xác nhận xóa -> DELETE /api/contests/3001; branch='auth401_403' (Mock API trả 401 lần 1 rồi refresh thất bại / hoặc trả 403 Forbidden khi tài khoản bị thu hồi quyền ADMIN) |
| 8 | **Kết quả mong đợi** | Khi gọi API cho 'Tab Contests: xóa cuộc thi sau khi xác nhận (DELETE /api/contests/:id)' gặp 401: interceptor chỉ thử POST /api/auth/refresh-token đúng 1 lần; nếu refresh thất bại hoặc nhận 403 Forbidden, hủy thao tác quản trị an toàn, xóa token hết hạn và yêu cầu xác thực lại mà không rò rỉ dữ liệu Admin. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu AdminDashboardPage.jsx, AdminDashboardNav.jsx, AdminMembersPanel.jsx, AdminRevenueMetrics.jsx, modals/*. |

### 109. UI-ADMIN-0109 — Admin [Biên dữ liệu Unicode dài & Chống XSS (<script> / javascript:)] — Tab Contests: xóa cuộc thi sau khi xác nhận (DELETE /api/contests/:id) [UI-ADMIN-0109]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 109 |
| 2 | **ID/Mã kiểm thử** | UI-ADMIN-0109 |
| 3 | **Tên kiểm thử** | Admin [Biên dữ liệu Unicode dài & Chống XSS (<script> / javascript:)] — Tab Contests: xóa cuộc thi sau khi xác nhận (DELETE /api/contests/:id) [UI-ADMIN-0109] |
| 4 | **Mô tả kiểm thử** | Kiểm thử nghiệp vụ quản trị ở nhánh [Biên dữ liệu Unicode dài & Chống XSS (<script> / javascript:)]: Tab Contests: xóa cuộc thi sau khi xác nhận (DELETE /api/contests/:id). |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Admin API qua Gateway hoặc mock phân trang PagedResult; kiểm thử chặt quyền ADMIN vs MEMBER/CHEF/Guest. |
| 6 | **Các bước thực hiện** | 1. Đăng nhập tài khoản ADMIN và mở /admin.<br>2. Thiết lập điều kiện nhánh: Dữ liệu đầu vào/phản hồi chứa tiếng Việt có dấu dài 500+ ký tự và chuỗi '<img src=x onerror=alert(1)>'.<br>3. Thực hiện thao tác: Tab Contests: xóa cuộc thi sau khi xác nhận (DELETE /api/contests/:id).<br>4. Xác minh lời gọi API, trạng thái bảng/modal, thông báo và DOM. |
| 7 | **Dữ liệu để kiểm thử** | workflow='contest_delete'; Xác nhận xóa -> DELETE /api/contests/3001; branch='xss_unicode' (Dữ liệu đầu vào/phản hồi chứa tiếng Việt có dấu dài 500+ ký tự và chuỗi '<img src=x onerror=alert(1)>') |
| 8 | **Kết quả mong đợi** | Trong luồng 'Tab Contests: xóa cuộc thi sau khi xác nhận (DELETE /api/contests/:id)': chuỗi Unicode hiển thị đúng dấu không vỡ ô bảng/modal; mọi payload HTML/script/URL độc hại bị escape thành văn bản thuần hoặc bị chặn bởi isSupportedRecipeVideoUrl/getSafeMediaUrl, tuyệt đối không thực thi JavaScript. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu AdminDashboardPage.jsx, AdminDashboardNav.jsx, AdminMembersPanel.jsx, AdminRevenueMetrics.jsx, modals/*. |

### 110. UI-ADMIN-0110 — Admin [Điều hướng Bàn phím (Tab/Enter/Escape) & Khung nhìn Mobile 360x800] — Tab Contests: xóa cuộc thi sau khi xác nhận (DELETE /api/contests/:id) [UI-ADMIN-0110]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 110 |
| 2 | **ID/Mã kiểm thử** | UI-ADMIN-0110 |
| 3 | **Tên kiểm thử** | Admin [Điều hướng Bàn phím (Tab/Enter/Escape) & Khung nhìn Mobile 360x800] — Tab Contests: xóa cuộc thi sau khi xác nhận (DELETE /api/contests/:id) [UI-ADMIN-0110] |
| 4 | **Mô tả kiểm thử** | Kiểm thử nghiệp vụ quản trị ở nhánh [Điều hướng Bàn phím (Tab/Enter/Escape) & Khung nhìn Mobile 360x800]: Tab Contests: xóa cuộc thi sau khi xác nhận (DELETE /api/contests/:id). |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Admin API qua Gateway hoặc mock phân trang PagedResult; kiểm thử chặt quyền ADMIN vs MEMBER/CHEF/Guest. |
| 6 | **Các bước thực hiện** | 1. Đăng nhập tài khoản ADMIN và mở /admin.<br>2. Thiết lập điều kiện nhánh: Viewport 360x800 kết hợp thao tác thuần bàn phím (Tab, Shift+Tab, Enter, Escape).<br>3. Thực hiện thao tác: Tab Contests: xóa cuộc thi sau khi xác nhận (DELETE /api/contests/:id).<br>4. Xác minh lời gọi API, trạng thái bảng/modal, thông báo và DOM. |
| 7 | **Dữ liệu để kiểm thử** | workflow='contest_delete'; Xác nhận xóa -> DELETE /api/contests/3001; branch='kbd_mobile' (Viewport 360x800 kết hợp thao tác thuần bàn phím (Tab, Shift+Tab, Enter, Escape)) |
| 8 | **Kết quả mong đợi** | Thực hiện 'Tab Contests: xóa cuộc thi sau khi xác nhận (DELETE /api/contests/:id)' ở viewport 360x800 và bằng bàn phím: thanh tab và bảng nằm trong vùng cuộn ngang có kiểm soát không làm vỡ trang, modal (nếu mở) bẫy focus đúng chuẩn và nhấn Escape đóng/trả focus về nút kích hoạt. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu AdminDashboardPage.jsx, AdminDashboardNav.jsx, AdminMembersPanel.jsx, AdminRevenueMetrics.jsx, modals/*. |

### 111. UI-ADMIN-0111 — Admin [Kịch bản chuẩn (Happy Path 200/201)] — Tab Contests: mở sub-view xem danh sách bài dự thi phân trang của một cuộc thi [UI-ADMIN-0111]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 111 |
| 2 | **ID/Mã kiểm thử** | UI-ADMIN-0111 |
| 3 | **Tên kiểm thử** | Admin [Kịch bản chuẩn (Happy Path 200/201)] — Tab Contests: mở sub-view xem danh sách bài dự thi phân trang của một cuộc thi [UI-ADMIN-0111] |
| 4 | **Mô tả kiểm thử** | Kiểm thử nghiệp vụ quản trị ở nhánh [Kịch bản chuẩn (Happy Path 200/201)]: Tab Contests: mở sub-view xem danh sách bài dự thi phân trang của một cuộc thi. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Admin API qua Gateway hoặc mock phân trang PagedResult; kiểm thử chặt quyền ADMIN vs MEMBER/CHEF/Guest. |
| 6 | **Các bước thực hiện** | 1. Đăng nhập tài khoản ADMIN và mở /admin.<br>2. Thiết lập điều kiện nhánh: API trả 200/201 đúng contract.<br>3. Thực hiện thao tác: Tab Contests: mở sub-view xem danh sách bài dự thi phân trang của một cuộc thi.<br>4. Xác minh lời gọi API, trạng thái bảng/modal, thông báo và DOM. |
| 7 | **Dữ liệu để kiểm thử** | workflow='contest_entries_view'; GET /api/contests/3001/entries?page=1&pageSize=10 với entryRequestIdRef; branch='happy' (API trả 200/201 đúng contract) |
| 8 | **Kết quả mong đợi** | Chuyển sang bảng bài dự thi của contest 3001 kèm phân trang riêng entryPage/entryMeta và chống ghi đè bằng entryRequestIdRef. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu AdminDashboardPage.jsx, AdminDashboardNav.jsx, AdminMembersPanel.jsx, AdminRevenueMetrics.jsx, modals/*. |

### 112. UI-ADMIN-0112 — Admin [Phục hồi lỗi Server 500 / Timeout mạng] — Tab Contests: mở sub-view xem danh sách bài dự thi phân trang của một cuộc thi [UI-ADMIN-0112]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 112 |
| 2 | **ID/Mã kiểm thử** | UI-ADMIN-0112 |
| 3 | **Tên kiểm thử** | Admin [Phục hồi lỗi Server 500 / Timeout mạng] — Tab Contests: mở sub-view xem danh sách bài dự thi phân trang của một cuộc thi [UI-ADMIN-0112] |
| 4 | **Mô tả kiểm thử** | Kiểm thử nghiệp vụ quản trị ở nhánh [Phục hồi lỗi Server 500 / Timeout mạng]: Tab Contests: mở sub-view xem danh sách bài dự thi phân trang của một cuộc thi. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Admin API qua Gateway hoặc mock phân trang PagedResult; kiểm thử chặt quyền ADMIN vs MEMBER/CHEF/Guest. |
| 6 | **Các bước thực hiện** | 1. Đăng nhập tài khoản ADMIN và mở /admin.<br>2. Thiết lập điều kiện nhánh: Mock API mục tiêu trả HTTP 500 hoặc ECONNABORTED timeout.<br>3. Thực hiện thao tác: Tab Contests: mở sub-view xem danh sách bài dự thi phân trang của một cuộc thi.<br>4. Xác minh lời gọi API, trạng thái bảng/modal, thông báo và DOM. |
| 7 | **Dữ liệu để kiểm thử** | workflow='contest_entries_view'; GET /api/contests/3001/entries?page=1&pageSize=10 với entryRequestIdRef; branch='err500' (Mock API mục tiêu trả HTTP 500 hoặc ECONNABORTED timeout) |
| 8 | **Kết quả mong đợi** | Khi API của bước 'Tab Contests: mở sub-view xem danh sách bài dự thi phân trang của một cuộc thi' gặp lỗi 500/timeout: tắt trạng thái loading/submitting, KHÔNG cập nhật giả hay làm hỏng dữ liệu bảng hiện tại, hiển thị thông báo lỗi thân thiện (role='alert' hoặc AdminTableState kèm nút Retry) và giữ nguyên dữ liệu form để Admin thử lại. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu AdminDashboardPage.jsx, AdminDashboardNav.jsx, AdminMembersPanel.jsx, AdminRevenueMetrics.jsx, modals/*. |

### 113. UI-ADMIN-0113 — Admin [Hết hạn phiên 401 (Silent Refresh) & Chặn mất quyền 403] — Tab Contests: mở sub-view xem danh sách bài dự thi phân trang của một cuộc thi [UI-ADMIN-0113]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 113 |
| 2 | **ID/Mã kiểm thử** | UI-ADMIN-0113 |
| 3 | **Tên kiểm thử** | Admin [Hết hạn phiên 401 (Silent Refresh) & Chặn mất quyền 403] — Tab Contests: mở sub-view xem danh sách bài dự thi phân trang của một cuộc thi [UI-ADMIN-0113] |
| 4 | **Mô tả kiểm thử** | Kiểm thử nghiệp vụ quản trị ở nhánh [Hết hạn phiên 401 (Silent Refresh) & Chặn mất quyền 403]: Tab Contests: mở sub-view xem danh sách bài dự thi phân trang của một cuộc thi. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Admin API qua Gateway hoặc mock phân trang PagedResult; kiểm thử chặt quyền ADMIN vs MEMBER/CHEF/Guest. |
| 6 | **Các bước thực hiện** | 1. Đăng nhập tài khoản ADMIN và mở /admin.<br>2. Thiết lập điều kiện nhánh: Mock API trả 401 lần 1 rồi refresh thất bại / hoặc trả 403 Forbidden khi tài khoản bị thu hồi quyền ADMIN.<br>3. Thực hiện thao tác: Tab Contests: mở sub-view xem danh sách bài dự thi phân trang của một cuộc thi.<br>4. Xác minh lời gọi API, trạng thái bảng/modal, thông báo và DOM. |
| 7 | **Dữ liệu để kiểm thử** | workflow='contest_entries_view'; GET /api/contests/3001/entries?page=1&pageSize=10 với entryRequestIdRef; branch='auth401_403' (Mock API trả 401 lần 1 rồi refresh thất bại / hoặc trả 403 Forbidden khi tài khoản bị thu hồi quyền ADMIN) |
| 8 | **Kết quả mong đợi** | Khi gọi API cho 'Tab Contests: mở sub-view xem danh sách bài dự thi phân trang của một cuộc thi' gặp 401: interceptor chỉ thử POST /api/auth/refresh-token đúng 1 lần; nếu refresh thất bại hoặc nhận 403 Forbidden, hủy thao tác quản trị an toàn, xóa token hết hạn và yêu cầu xác thực lại mà không rò rỉ dữ liệu Admin. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu AdminDashboardPage.jsx, AdminDashboardNav.jsx, AdminMembersPanel.jsx, AdminRevenueMetrics.jsx, modals/*. |

### 114. UI-ADMIN-0114 — Admin [Biên dữ liệu Unicode dài & Chống XSS (<script> / javascript:)] — Tab Contests: mở sub-view xem danh sách bài dự thi phân trang của một cuộc thi [UI-ADMIN-0114]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 114 |
| 2 | **ID/Mã kiểm thử** | UI-ADMIN-0114 |
| 3 | **Tên kiểm thử** | Admin [Biên dữ liệu Unicode dài & Chống XSS (<script> / javascript:)] — Tab Contests: mở sub-view xem danh sách bài dự thi phân trang của một cuộc thi [UI-ADMIN-0114] |
| 4 | **Mô tả kiểm thử** | Kiểm thử nghiệp vụ quản trị ở nhánh [Biên dữ liệu Unicode dài & Chống XSS (<script> / javascript:)]: Tab Contests: mở sub-view xem danh sách bài dự thi phân trang của một cuộc thi. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Admin API qua Gateway hoặc mock phân trang PagedResult; kiểm thử chặt quyền ADMIN vs MEMBER/CHEF/Guest. |
| 6 | **Các bước thực hiện** | 1. Đăng nhập tài khoản ADMIN và mở /admin.<br>2. Thiết lập điều kiện nhánh: Dữ liệu đầu vào/phản hồi chứa tiếng Việt có dấu dài 500+ ký tự và chuỗi '<img src=x onerror=alert(1)>'.<br>3. Thực hiện thao tác: Tab Contests: mở sub-view xem danh sách bài dự thi phân trang của một cuộc thi.<br>4. Xác minh lời gọi API, trạng thái bảng/modal, thông báo và DOM. |
| 7 | **Dữ liệu để kiểm thử** | workflow='contest_entries_view'; GET /api/contests/3001/entries?page=1&pageSize=10 với entryRequestIdRef; branch='xss_unicode' (Dữ liệu đầu vào/phản hồi chứa tiếng Việt có dấu dài 500+ ký tự và chuỗi '<img src=x onerror=alert(1)>') |
| 8 | **Kết quả mong đợi** | Trong luồng 'Tab Contests: mở sub-view xem danh sách bài dự thi phân trang của một cuộc thi': chuỗi Unicode hiển thị đúng dấu không vỡ ô bảng/modal; mọi payload HTML/script/URL độc hại bị escape thành văn bản thuần hoặc bị chặn bởi isSupportedRecipeVideoUrl/getSafeMediaUrl, tuyệt đối không thực thi JavaScript. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu AdminDashboardPage.jsx, AdminDashboardNav.jsx, AdminMembersPanel.jsx, AdminRevenueMetrics.jsx, modals/*. |

### 115. UI-ADMIN-0115 — Admin [Điều hướng Bàn phím (Tab/Enter/Escape) & Khung nhìn Mobile 360x800] — Tab Contests: mở sub-view xem danh sách bài dự thi phân trang của một cuộc thi [UI-ADMIN-0115]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 115 |
| 2 | **ID/Mã kiểm thử** | UI-ADMIN-0115 |
| 3 | **Tên kiểm thử** | Admin [Điều hướng Bàn phím (Tab/Enter/Escape) & Khung nhìn Mobile 360x800] — Tab Contests: mở sub-view xem danh sách bài dự thi phân trang của một cuộc thi [UI-ADMIN-0115] |
| 4 | **Mô tả kiểm thử** | Kiểm thử nghiệp vụ quản trị ở nhánh [Điều hướng Bàn phím (Tab/Enter/Escape) & Khung nhìn Mobile 360x800]: Tab Contests: mở sub-view xem danh sách bài dự thi phân trang của một cuộc thi. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Admin API qua Gateway hoặc mock phân trang PagedResult; kiểm thử chặt quyền ADMIN vs MEMBER/CHEF/Guest. |
| 6 | **Các bước thực hiện** | 1. Đăng nhập tài khoản ADMIN và mở /admin.<br>2. Thiết lập điều kiện nhánh: Viewport 360x800 kết hợp thao tác thuần bàn phím (Tab, Shift+Tab, Enter, Escape).<br>3. Thực hiện thao tác: Tab Contests: mở sub-view xem danh sách bài dự thi phân trang của một cuộc thi.<br>4. Xác minh lời gọi API, trạng thái bảng/modal, thông báo và DOM. |
| 7 | **Dữ liệu để kiểm thử** | workflow='contest_entries_view'; GET /api/contests/3001/entries?page=1&pageSize=10 với entryRequestIdRef; branch='kbd_mobile' (Viewport 360x800 kết hợp thao tác thuần bàn phím (Tab, Shift+Tab, Enter, Escape)) |
| 8 | **Kết quả mong đợi** | Thực hiện 'Tab Contests: mở sub-view xem danh sách bài dự thi phân trang của một cuộc thi' ở viewport 360x800 và bằng bàn phím: thanh tab và bảng nằm trong vùng cuộn ngang có kiểm soát không làm vỡ trang, modal (nếu mở) bẫy focus đúng chuẩn và nhấn Escape đóng/trả focus về nút kích hoạt. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu AdminDashboardPage.jsx, AdminDashboardNav.jsx, AdminMembersPanel.jsx, AdminRevenueMetrics.jsx, modals/*. |

### 116. UI-ADMIN-0116 — Admin [Kịch bản chuẩn (Happy Path 200/201)] — Tab Contests: chấm chọn người chiến thắng cho cuộc thi (PUT /api/contests/entries/:entryId/winner) [UI-ADMIN-0116]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 116 |
| 2 | **ID/Mã kiểm thử** | UI-ADMIN-0116 |
| 3 | **Tên kiểm thử** | Admin [Kịch bản chuẩn (Happy Path 200/201)] — Tab Contests: chấm chọn người chiến thắng cho cuộc thi (PUT /api/contests/entries/:entryId/winner) [UI-ADMIN-0116] |
| 4 | **Mô tả kiểm thử** | Kiểm thử nghiệp vụ quản trị ở nhánh [Kịch bản chuẩn (Happy Path 200/201)]: Tab Contests: chấm chọn người chiến thắng cho cuộc thi (PUT /api/contests/entries/:entryId/winner). |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Admin API qua Gateway hoặc mock phân trang PagedResult; kiểm thử chặt quyền ADMIN vs MEMBER/CHEF/Guest. |
| 6 | **Các bước thực hiện** | 1. Đăng nhập tài khoản ADMIN và mở /admin.<br>2. Thiết lập điều kiện nhánh: API trả 200/201 đúng contract.<br>3. Thực hiện thao tác: Tab Contests: chấm chọn người chiến thắng cho cuộc thi (PUT /api/contests/entries/:entryId/winner).<br>4. Xác minh lời gọi API, trạng thái bảng/modal, thông báo và DOM. |
| 7 | **Dữ liệu để kiểm thử** | workflow='contest_select_winner'; Click Select Winner trên entryId=4001 -> PUT /api/contests/entries/4001/winner; branch='happy' (API trả 200/201 đúng contract) |
| 8 | **Kết quả mong đợi** | Gắn huy hiệu Winner cho bài dự thi 4001, hiện thông báo thành công và đồng bộ dữ liệu vinh danh. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu AdminDashboardPage.jsx, AdminDashboardNav.jsx, AdminMembersPanel.jsx, AdminRevenueMetrics.jsx, modals/*. |

### 117. UI-ADMIN-0117 — Admin [Phục hồi lỗi Server 500 / Timeout mạng] — Tab Contests: chấm chọn người chiến thắng cho cuộc thi (PUT /api/contests/entries/:entryId/winner) [UI-ADMIN-0117]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 117 |
| 2 | **ID/Mã kiểm thử** | UI-ADMIN-0117 |
| 3 | **Tên kiểm thử** | Admin [Phục hồi lỗi Server 500 / Timeout mạng] — Tab Contests: chấm chọn người chiến thắng cho cuộc thi (PUT /api/contests/entries/:entryId/winner) [UI-ADMIN-0117] |
| 4 | **Mô tả kiểm thử** | Kiểm thử nghiệp vụ quản trị ở nhánh [Phục hồi lỗi Server 500 / Timeout mạng]: Tab Contests: chấm chọn người chiến thắng cho cuộc thi (PUT /api/contests/entries/:entryId/winner). |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Admin API qua Gateway hoặc mock phân trang PagedResult; kiểm thử chặt quyền ADMIN vs MEMBER/CHEF/Guest. |
| 6 | **Các bước thực hiện** | 1. Đăng nhập tài khoản ADMIN và mở /admin.<br>2. Thiết lập điều kiện nhánh: Mock API mục tiêu trả HTTP 500 hoặc ECONNABORTED timeout.<br>3. Thực hiện thao tác: Tab Contests: chấm chọn người chiến thắng cho cuộc thi (PUT /api/contests/entries/:entryId/winner).<br>4. Xác minh lời gọi API, trạng thái bảng/modal, thông báo và DOM. |
| 7 | **Dữ liệu để kiểm thử** | workflow='contest_select_winner'; Click Select Winner trên entryId=4001 -> PUT /api/contests/entries/4001/winner; branch='err500' (Mock API mục tiêu trả HTTP 500 hoặc ECONNABORTED timeout) |
| 8 | **Kết quả mong đợi** | Khi API của bước 'Tab Contests: chấm chọn người chiến thắng cho cuộc thi (PUT /api/contests/entries/:entryId/winner)' gặp lỗi 500/timeout: tắt trạng thái loading/submitting, KHÔNG cập nhật giả hay làm hỏng dữ liệu bảng hiện tại, hiển thị thông báo lỗi thân thiện (role='alert' hoặc AdminTableState kèm nút Retry) và giữ nguyên dữ liệu form để Admin thử lại. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu AdminDashboardPage.jsx, AdminDashboardNav.jsx, AdminMembersPanel.jsx, AdminRevenueMetrics.jsx, modals/*. |

### 118. UI-ADMIN-0118 — Admin [Hết hạn phiên 401 (Silent Refresh) & Chặn mất quyền 403] — Tab Contests: chấm chọn người chiến thắng cho cuộc thi (PUT /api/contests/entries/:entryId/winner) [UI-ADMIN-0118]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 118 |
| 2 | **ID/Mã kiểm thử** | UI-ADMIN-0118 |
| 3 | **Tên kiểm thử** | Admin [Hết hạn phiên 401 (Silent Refresh) & Chặn mất quyền 403] — Tab Contests: chấm chọn người chiến thắng cho cuộc thi (PUT /api/contests/entries/:entryId/winner) [UI-ADMIN-0118] |
| 4 | **Mô tả kiểm thử** | Kiểm thử nghiệp vụ quản trị ở nhánh [Hết hạn phiên 401 (Silent Refresh) & Chặn mất quyền 403]: Tab Contests: chấm chọn người chiến thắng cho cuộc thi (PUT /api/contests/entries/:entryId/winner). |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Admin API qua Gateway hoặc mock phân trang PagedResult; kiểm thử chặt quyền ADMIN vs MEMBER/CHEF/Guest. |
| 6 | **Các bước thực hiện** | 1. Đăng nhập tài khoản ADMIN và mở /admin.<br>2. Thiết lập điều kiện nhánh: Mock API trả 401 lần 1 rồi refresh thất bại / hoặc trả 403 Forbidden khi tài khoản bị thu hồi quyền ADMIN.<br>3. Thực hiện thao tác: Tab Contests: chấm chọn người chiến thắng cho cuộc thi (PUT /api/contests/entries/:entryId/winner).<br>4. Xác minh lời gọi API, trạng thái bảng/modal, thông báo và DOM. |
| 7 | **Dữ liệu để kiểm thử** | workflow='contest_select_winner'; Click Select Winner trên entryId=4001 -> PUT /api/contests/entries/4001/winner; branch='auth401_403' (Mock API trả 401 lần 1 rồi refresh thất bại / hoặc trả 403 Forbidden khi tài khoản bị thu hồi quyền ADMIN) |
| 8 | **Kết quả mong đợi** | Khi gọi API cho 'Tab Contests: chấm chọn người chiến thắng cho cuộc thi (PUT /api/contests/entries/:entryId/winner)' gặp 401: interceptor chỉ thử POST /api/auth/refresh-token đúng 1 lần; nếu refresh thất bại hoặc nhận 403 Forbidden, hủy thao tác quản trị an toàn, xóa token hết hạn và yêu cầu xác thực lại mà không rò rỉ dữ liệu Admin. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu AdminDashboardPage.jsx, AdminDashboardNav.jsx, AdminMembersPanel.jsx, AdminRevenueMetrics.jsx, modals/*. |

### 119. UI-ADMIN-0119 — Admin [Biên dữ liệu Unicode dài & Chống XSS (<script> / javascript:)] — Tab Contests: chấm chọn người chiến thắng cho cuộc thi (PUT /api/contests/entries/:entryId/winner) [UI-ADMIN-0119]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 119 |
| 2 | **ID/Mã kiểm thử** | UI-ADMIN-0119 |
| 3 | **Tên kiểm thử** | Admin [Biên dữ liệu Unicode dài & Chống XSS (<script> / javascript:)] — Tab Contests: chấm chọn người chiến thắng cho cuộc thi (PUT /api/contests/entries/:entryId/winner) [UI-ADMIN-0119] |
| 4 | **Mô tả kiểm thử** | Kiểm thử nghiệp vụ quản trị ở nhánh [Biên dữ liệu Unicode dài & Chống XSS (<script> / javascript:)]: Tab Contests: chấm chọn người chiến thắng cho cuộc thi (PUT /api/contests/entries/:entryId/winner). |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Admin API qua Gateway hoặc mock phân trang PagedResult; kiểm thử chặt quyền ADMIN vs MEMBER/CHEF/Guest. |
| 6 | **Các bước thực hiện** | 1. Đăng nhập tài khoản ADMIN và mở /admin.<br>2. Thiết lập điều kiện nhánh: Dữ liệu đầu vào/phản hồi chứa tiếng Việt có dấu dài 500+ ký tự và chuỗi '<img src=x onerror=alert(1)>'.<br>3. Thực hiện thao tác: Tab Contests: chấm chọn người chiến thắng cho cuộc thi (PUT /api/contests/entries/:entryId/winner).<br>4. Xác minh lời gọi API, trạng thái bảng/modal, thông báo và DOM. |
| 7 | **Dữ liệu để kiểm thử** | workflow='contest_select_winner'; Click Select Winner trên entryId=4001 -> PUT /api/contests/entries/4001/winner; branch='xss_unicode' (Dữ liệu đầu vào/phản hồi chứa tiếng Việt có dấu dài 500+ ký tự và chuỗi '<img src=x onerror=alert(1)>') |
| 8 | **Kết quả mong đợi** | Trong luồng 'Tab Contests: chấm chọn người chiến thắng cho cuộc thi (PUT /api/contests/entries/:entryId/winner)': chuỗi Unicode hiển thị đúng dấu không vỡ ô bảng/modal; mọi payload HTML/script/URL độc hại bị escape thành văn bản thuần hoặc bị chặn bởi isSupportedRecipeVideoUrl/getSafeMediaUrl, tuyệt đối không thực thi JavaScript. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu AdminDashboardPage.jsx, AdminDashboardNav.jsx, AdminMembersPanel.jsx, AdminRevenueMetrics.jsx, modals/*. |

### 120. UI-ADMIN-0120 — Admin [Điều hướng Bàn phím (Tab/Enter/Escape) & Khung nhìn Mobile 360x800] — Tab Contests: chấm chọn người chiến thắng cho cuộc thi (PUT /api/contests/entries/:entryId/winner) [UI-ADMIN-0120]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 120 |
| 2 | **ID/Mã kiểm thử** | UI-ADMIN-0120 |
| 3 | **Tên kiểm thử** | Admin [Điều hướng Bàn phím (Tab/Enter/Escape) & Khung nhìn Mobile 360x800] — Tab Contests: chấm chọn người chiến thắng cho cuộc thi (PUT /api/contests/entries/:entryId/winner) [UI-ADMIN-0120] |
| 4 | **Mô tả kiểm thử** | Kiểm thử nghiệp vụ quản trị ở nhánh [Điều hướng Bàn phím (Tab/Enter/Escape) & Khung nhìn Mobile 360x800]: Tab Contests: chấm chọn người chiến thắng cho cuộc thi (PUT /api/contests/entries/:entryId/winner). |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Admin API qua Gateway hoặc mock phân trang PagedResult; kiểm thử chặt quyền ADMIN vs MEMBER/CHEF/Guest. |
| 6 | **Các bước thực hiện** | 1. Đăng nhập tài khoản ADMIN và mở /admin.<br>2. Thiết lập điều kiện nhánh: Viewport 360x800 kết hợp thao tác thuần bàn phím (Tab, Shift+Tab, Enter, Escape).<br>3. Thực hiện thao tác: Tab Contests: chấm chọn người chiến thắng cho cuộc thi (PUT /api/contests/entries/:entryId/winner).<br>4. Xác minh lời gọi API, trạng thái bảng/modal, thông báo và DOM. |
| 7 | **Dữ liệu để kiểm thử** | workflow='contest_select_winner'; Click Select Winner trên entryId=4001 -> PUT /api/contests/entries/4001/winner; branch='kbd_mobile' (Viewport 360x800 kết hợp thao tác thuần bàn phím (Tab, Shift+Tab, Enter, Escape)) |
| 8 | **Kết quả mong đợi** | Thực hiện 'Tab Contests: chấm chọn người chiến thắng cho cuộc thi (PUT /api/contests/entries/:entryId/winner)' ở viewport 360x800 và bằng bàn phím: thanh tab và bảng nằm trong vùng cuộn ngang có kiểm soát không làm vỡ trang, modal (nếu mở) bẫy focus đúng chuẩn và nhấn Escape đóng/trả focus về nút kích hoạt. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu AdminDashboardPage.jsx, AdminDashboardNav.jsx, AdminMembersPanel.jsx, AdminRevenueMetrics.jsx, modals/*. |

### 121. UI-ADMIN-0121 — Admin [Kịch bản chuẩn (Happy Path 200/201)] — Tab Announcements: phát hành bản tin công bố mới qua AdminAnnouncementModal [UI-ADMIN-0121]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 121 |
| 2 | **ID/Mã kiểm thử** | UI-ADMIN-0121 |
| 3 | **Tên kiểm thử** | Admin [Kịch bản chuẩn (Happy Path 200/201)] — Tab Announcements: phát hành bản tin công bố mới qua AdminAnnouncementModal [UI-ADMIN-0121] |
| 4 | **Mô tả kiểm thử** | Kiểm thử nghiệp vụ quản trị ở nhánh [Kịch bản chuẩn (Happy Path 200/201)]: Tab Announcements: phát hành bản tin công bố mới qua AdminAnnouncementModal. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Admin API qua Gateway hoặc mock phân trang PagedResult; kiểm thử chặt quyền ADMIN vs MEMBER/CHEF/Guest. |
| 6 | **Các bước thực hiện** | 1. Đăng nhập tài khoản ADMIN và mở /admin.<br>2. Thiết lập điều kiện nhánh: API trả 200/201 đúng contract.<br>3. Thực hiện thao tác: Tab Announcements: phát hành bản tin công bố mới qua AdminAnnouncementModal.<br>4. Xác minh lời gọi API, trạng thái bảng/modal, thông báo và DOM. |
| 7 | **Dữ liệu để kiểm thử** | workflow='announcement_create'; POST /api/announcements {title, content, contestId, winnerName}; branch='happy' (API trả 200/201 đúng contract) |
| 8 | **Kết quả mong đợi** | POST /api/announcements trả 201; đóng modal, hiển thị thông báo mới lên đầu bảng Announcements. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu AdminDashboardPage.jsx, AdminDashboardNav.jsx, AdminMembersPanel.jsx, AdminRevenueMetrics.jsx, modals/*. |

### 122. UI-ADMIN-0122 — Admin [Phục hồi lỗi Server 500 / Timeout mạng] — Tab Announcements: phát hành bản tin công bố mới qua AdminAnnouncementModal [UI-ADMIN-0122]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 122 |
| 2 | **ID/Mã kiểm thử** | UI-ADMIN-0122 |
| 3 | **Tên kiểm thử** | Admin [Phục hồi lỗi Server 500 / Timeout mạng] — Tab Announcements: phát hành bản tin công bố mới qua AdminAnnouncementModal [UI-ADMIN-0122] |
| 4 | **Mô tả kiểm thử** | Kiểm thử nghiệp vụ quản trị ở nhánh [Phục hồi lỗi Server 500 / Timeout mạng]: Tab Announcements: phát hành bản tin công bố mới qua AdminAnnouncementModal. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Admin API qua Gateway hoặc mock phân trang PagedResult; kiểm thử chặt quyền ADMIN vs MEMBER/CHEF/Guest. |
| 6 | **Các bước thực hiện** | 1. Đăng nhập tài khoản ADMIN và mở /admin.<br>2. Thiết lập điều kiện nhánh: Mock API mục tiêu trả HTTP 500 hoặc ECONNABORTED timeout.<br>3. Thực hiện thao tác: Tab Announcements: phát hành bản tin công bố mới qua AdminAnnouncementModal.<br>4. Xác minh lời gọi API, trạng thái bảng/modal, thông báo và DOM. |
| 7 | **Dữ liệu để kiểm thử** | workflow='announcement_create'; POST /api/announcements {title, content, contestId, winnerName}; branch='err500' (Mock API mục tiêu trả HTTP 500 hoặc ECONNABORTED timeout) |
| 8 | **Kết quả mong đợi** | Khi API của bước 'Tab Announcements: phát hành bản tin công bố mới qua AdminAnnouncementModal' gặp lỗi 500/timeout: tắt trạng thái loading/submitting, KHÔNG cập nhật giả hay làm hỏng dữ liệu bảng hiện tại, hiển thị thông báo lỗi thân thiện (role='alert' hoặc AdminTableState kèm nút Retry) và giữ nguyên dữ liệu form để Admin thử lại. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu AdminDashboardPage.jsx, AdminDashboardNav.jsx, AdminMembersPanel.jsx, AdminRevenueMetrics.jsx, modals/*. |

### 123. UI-ADMIN-0123 — Admin [Hết hạn phiên 401 (Silent Refresh) & Chặn mất quyền 403] — Tab Announcements: phát hành bản tin công bố mới qua AdminAnnouncementModal [UI-ADMIN-0123]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 123 |
| 2 | **ID/Mã kiểm thử** | UI-ADMIN-0123 |
| 3 | **Tên kiểm thử** | Admin [Hết hạn phiên 401 (Silent Refresh) & Chặn mất quyền 403] — Tab Announcements: phát hành bản tin công bố mới qua AdminAnnouncementModal [UI-ADMIN-0123] |
| 4 | **Mô tả kiểm thử** | Kiểm thử nghiệp vụ quản trị ở nhánh [Hết hạn phiên 401 (Silent Refresh) & Chặn mất quyền 403]: Tab Announcements: phát hành bản tin công bố mới qua AdminAnnouncementModal. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Admin API qua Gateway hoặc mock phân trang PagedResult; kiểm thử chặt quyền ADMIN vs MEMBER/CHEF/Guest. |
| 6 | **Các bước thực hiện** | 1. Đăng nhập tài khoản ADMIN và mở /admin.<br>2. Thiết lập điều kiện nhánh: Mock API trả 401 lần 1 rồi refresh thất bại / hoặc trả 403 Forbidden khi tài khoản bị thu hồi quyền ADMIN.<br>3. Thực hiện thao tác: Tab Announcements: phát hành bản tin công bố mới qua AdminAnnouncementModal.<br>4. Xác minh lời gọi API, trạng thái bảng/modal, thông báo và DOM. |
| 7 | **Dữ liệu để kiểm thử** | workflow='announcement_create'; POST /api/announcements {title, content, contestId, winnerName}; branch='auth401_403' (Mock API trả 401 lần 1 rồi refresh thất bại / hoặc trả 403 Forbidden khi tài khoản bị thu hồi quyền ADMIN) |
| 8 | **Kết quả mong đợi** | Khi gọi API cho 'Tab Announcements: phát hành bản tin công bố mới qua AdminAnnouncementModal' gặp 401: interceptor chỉ thử POST /api/auth/refresh-token đúng 1 lần; nếu refresh thất bại hoặc nhận 403 Forbidden, hủy thao tác quản trị an toàn, xóa token hết hạn và yêu cầu xác thực lại mà không rò rỉ dữ liệu Admin. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu AdminDashboardPage.jsx, AdminDashboardNav.jsx, AdminMembersPanel.jsx, AdminRevenueMetrics.jsx, modals/*. |

### 124. UI-ADMIN-0124 — Admin [Biên dữ liệu Unicode dài & Chống XSS (<script> / javascript:)] — Tab Announcements: phát hành bản tin công bố mới qua AdminAnnouncementModal [UI-ADMIN-0124]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 124 |
| 2 | **ID/Mã kiểm thử** | UI-ADMIN-0124 |
| 3 | **Tên kiểm thử** | Admin [Biên dữ liệu Unicode dài & Chống XSS (<script> / javascript:)] — Tab Announcements: phát hành bản tin công bố mới qua AdminAnnouncementModal [UI-ADMIN-0124] |
| 4 | **Mô tả kiểm thử** | Kiểm thử nghiệp vụ quản trị ở nhánh [Biên dữ liệu Unicode dài & Chống XSS (<script> / javascript:)]: Tab Announcements: phát hành bản tin công bố mới qua AdminAnnouncementModal. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Admin API qua Gateway hoặc mock phân trang PagedResult; kiểm thử chặt quyền ADMIN vs MEMBER/CHEF/Guest. |
| 6 | **Các bước thực hiện** | 1. Đăng nhập tài khoản ADMIN và mở /admin.<br>2. Thiết lập điều kiện nhánh: Dữ liệu đầu vào/phản hồi chứa tiếng Việt có dấu dài 500+ ký tự và chuỗi '<img src=x onerror=alert(1)>'.<br>3. Thực hiện thao tác: Tab Announcements: phát hành bản tin công bố mới qua AdminAnnouncementModal.<br>4. Xác minh lời gọi API, trạng thái bảng/modal, thông báo và DOM. |
| 7 | **Dữ liệu để kiểm thử** | workflow='announcement_create'; POST /api/announcements {title, content, contestId, winnerName}; branch='xss_unicode' (Dữ liệu đầu vào/phản hồi chứa tiếng Việt có dấu dài 500+ ký tự và chuỗi '<img src=x onerror=alert(1)>') |
| 8 | **Kết quả mong đợi** | Trong luồng 'Tab Announcements: phát hành bản tin công bố mới qua AdminAnnouncementModal': chuỗi Unicode hiển thị đúng dấu không vỡ ô bảng/modal; mọi payload HTML/script/URL độc hại bị escape thành văn bản thuần hoặc bị chặn bởi isSupportedRecipeVideoUrl/getSafeMediaUrl, tuyệt đối không thực thi JavaScript. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu AdminDashboardPage.jsx, AdminDashboardNav.jsx, AdminMembersPanel.jsx, AdminRevenueMetrics.jsx, modals/*. |

### 125. UI-ADMIN-0125 — Admin [Điều hướng Bàn phím (Tab/Enter/Escape) & Khung nhìn Mobile 360x800] — Tab Announcements: phát hành bản tin công bố mới qua AdminAnnouncementModal [UI-ADMIN-0125]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 125 |
| 2 | **ID/Mã kiểm thử** | UI-ADMIN-0125 |
| 3 | **Tên kiểm thử** | Admin [Điều hướng Bàn phím (Tab/Enter/Escape) & Khung nhìn Mobile 360x800] — Tab Announcements: phát hành bản tin công bố mới qua AdminAnnouncementModal [UI-ADMIN-0125] |
| 4 | **Mô tả kiểm thử** | Kiểm thử nghiệp vụ quản trị ở nhánh [Điều hướng Bàn phím (Tab/Enter/Escape) & Khung nhìn Mobile 360x800]: Tab Announcements: phát hành bản tin công bố mới qua AdminAnnouncementModal. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Admin API qua Gateway hoặc mock phân trang PagedResult; kiểm thử chặt quyền ADMIN vs MEMBER/CHEF/Guest. |
| 6 | **Các bước thực hiện** | 1. Đăng nhập tài khoản ADMIN và mở /admin.<br>2. Thiết lập điều kiện nhánh: Viewport 360x800 kết hợp thao tác thuần bàn phím (Tab, Shift+Tab, Enter, Escape).<br>3. Thực hiện thao tác: Tab Announcements: phát hành bản tin công bố mới qua AdminAnnouncementModal.<br>4. Xác minh lời gọi API, trạng thái bảng/modal, thông báo và DOM. |
| 7 | **Dữ liệu để kiểm thử** | workflow='announcement_create'; POST /api/announcements {title, content, contestId, winnerName}; branch='kbd_mobile' (Viewport 360x800 kết hợp thao tác thuần bàn phím (Tab, Shift+Tab, Enter, Escape)) |
| 8 | **Kết quả mong đợi** | Thực hiện 'Tab Announcements: phát hành bản tin công bố mới qua AdminAnnouncementModal' ở viewport 360x800 và bằng bàn phím: thanh tab và bảng nằm trong vùng cuộn ngang có kiểm soát không làm vỡ trang, modal (nếu mở) bẫy focus đúng chuẩn và nhấn Escape đóng/trả focus về nút kích hoạt. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu AdminDashboardPage.jsx, AdminDashboardNav.jsx, AdminMembersPanel.jsx, AdminRevenueMetrics.jsx, modals/*. |

### 126. UI-ADMIN-0126 — Admin [Kịch bản chuẩn (Happy Path 200/201)] — Tab Announcements: gỡ bỏ bản tin thông báo (DELETE /api/announcements/:id) [UI-ADMIN-0126]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 126 |
| 2 | **ID/Mã kiểm thử** | UI-ADMIN-0126 |
| 3 | **Tên kiểm thử** | Admin [Kịch bản chuẩn (Happy Path 200/201)] — Tab Announcements: gỡ bỏ bản tin thông báo (DELETE /api/announcements/:id) [UI-ADMIN-0126] |
| 4 | **Mô tả kiểm thử** | Kiểm thử nghiệp vụ quản trị ở nhánh [Kịch bản chuẩn (Happy Path 200/201)]: Tab Announcements: gỡ bỏ bản tin thông báo (DELETE /api/announcements/:id). |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Admin API qua Gateway hoặc mock phân trang PagedResult; kiểm thử chặt quyền ADMIN vs MEMBER/CHEF/Guest. |
| 6 | **Các bước thực hiện** | 1. Đăng nhập tài khoản ADMIN và mở /admin.<br>2. Thiết lập điều kiện nhánh: API trả 200/201 đúng contract.<br>3. Thực hiện thao tác: Tab Announcements: gỡ bỏ bản tin thông báo (DELETE /api/announcements/:id).<br>4. Xác minh lời gọi API, trạng thái bảng/modal, thông báo và DOM. |
| 7 | **Dữ liệu để kiểm thử** | workflow='announcement_delete'; Xác nhận xóa -> DELETE /api/announcements/101; branch='happy' (API trả 200/201 đúng contract) |
| 8 | **Kết quả mong đợi** | Gọi DELETE /api/announcements/101 -> 200, xóa bản tin khỏi bảng và giảm bộ đếm thông báo. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu AdminDashboardPage.jsx, AdminDashboardNav.jsx, AdminMembersPanel.jsx, AdminRevenueMetrics.jsx, modals/*. |

### 127. UI-ADMIN-0127 — Admin [Phục hồi lỗi Server 500 / Timeout mạng] — Tab Announcements: gỡ bỏ bản tin thông báo (DELETE /api/announcements/:id) [UI-ADMIN-0127]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 127 |
| 2 | **ID/Mã kiểm thử** | UI-ADMIN-0127 |
| 3 | **Tên kiểm thử** | Admin [Phục hồi lỗi Server 500 / Timeout mạng] — Tab Announcements: gỡ bỏ bản tin thông báo (DELETE /api/announcements/:id) [UI-ADMIN-0127] |
| 4 | **Mô tả kiểm thử** | Kiểm thử nghiệp vụ quản trị ở nhánh [Phục hồi lỗi Server 500 / Timeout mạng]: Tab Announcements: gỡ bỏ bản tin thông báo (DELETE /api/announcements/:id). |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Admin API qua Gateway hoặc mock phân trang PagedResult; kiểm thử chặt quyền ADMIN vs MEMBER/CHEF/Guest. |
| 6 | **Các bước thực hiện** | 1. Đăng nhập tài khoản ADMIN và mở /admin.<br>2. Thiết lập điều kiện nhánh: Mock API mục tiêu trả HTTP 500 hoặc ECONNABORTED timeout.<br>3. Thực hiện thao tác: Tab Announcements: gỡ bỏ bản tin thông báo (DELETE /api/announcements/:id).<br>4. Xác minh lời gọi API, trạng thái bảng/modal, thông báo và DOM. |
| 7 | **Dữ liệu để kiểm thử** | workflow='announcement_delete'; Xác nhận xóa -> DELETE /api/announcements/101; branch='err500' (Mock API mục tiêu trả HTTP 500 hoặc ECONNABORTED timeout) |
| 8 | **Kết quả mong đợi** | Khi API của bước 'Tab Announcements: gỡ bỏ bản tin thông báo (DELETE /api/announcements/:id)' gặp lỗi 500/timeout: tắt trạng thái loading/submitting, KHÔNG cập nhật giả hay làm hỏng dữ liệu bảng hiện tại, hiển thị thông báo lỗi thân thiện (role='alert' hoặc AdminTableState kèm nút Retry) và giữ nguyên dữ liệu form để Admin thử lại. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu AdminDashboardPage.jsx, AdminDashboardNav.jsx, AdminMembersPanel.jsx, AdminRevenueMetrics.jsx, modals/*. |

### 128. UI-ADMIN-0128 — Admin [Hết hạn phiên 401 (Silent Refresh) & Chặn mất quyền 403] — Tab Announcements: gỡ bỏ bản tin thông báo (DELETE /api/announcements/:id) [UI-ADMIN-0128]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 128 |
| 2 | **ID/Mã kiểm thử** | UI-ADMIN-0128 |
| 3 | **Tên kiểm thử** | Admin [Hết hạn phiên 401 (Silent Refresh) & Chặn mất quyền 403] — Tab Announcements: gỡ bỏ bản tin thông báo (DELETE /api/announcements/:id) [UI-ADMIN-0128] |
| 4 | **Mô tả kiểm thử** | Kiểm thử nghiệp vụ quản trị ở nhánh [Hết hạn phiên 401 (Silent Refresh) & Chặn mất quyền 403]: Tab Announcements: gỡ bỏ bản tin thông báo (DELETE /api/announcements/:id). |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Admin API qua Gateway hoặc mock phân trang PagedResult; kiểm thử chặt quyền ADMIN vs MEMBER/CHEF/Guest. |
| 6 | **Các bước thực hiện** | 1. Đăng nhập tài khoản ADMIN và mở /admin.<br>2. Thiết lập điều kiện nhánh: Mock API trả 401 lần 1 rồi refresh thất bại / hoặc trả 403 Forbidden khi tài khoản bị thu hồi quyền ADMIN.<br>3. Thực hiện thao tác: Tab Announcements: gỡ bỏ bản tin thông báo (DELETE /api/announcements/:id).<br>4. Xác minh lời gọi API, trạng thái bảng/modal, thông báo và DOM. |
| 7 | **Dữ liệu để kiểm thử** | workflow='announcement_delete'; Xác nhận xóa -> DELETE /api/announcements/101; branch='auth401_403' (Mock API trả 401 lần 1 rồi refresh thất bại / hoặc trả 403 Forbidden khi tài khoản bị thu hồi quyền ADMIN) |
| 8 | **Kết quả mong đợi** | Khi gọi API cho 'Tab Announcements: gỡ bỏ bản tin thông báo (DELETE /api/announcements/:id)' gặp 401: interceptor chỉ thử POST /api/auth/refresh-token đúng 1 lần; nếu refresh thất bại hoặc nhận 403 Forbidden, hủy thao tác quản trị an toàn, xóa token hết hạn và yêu cầu xác thực lại mà không rò rỉ dữ liệu Admin. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu AdminDashboardPage.jsx, AdminDashboardNav.jsx, AdminMembersPanel.jsx, AdminRevenueMetrics.jsx, modals/*. |

### 129. UI-ADMIN-0129 — Admin [Biên dữ liệu Unicode dài & Chống XSS (<script> / javascript:)] — Tab Announcements: gỡ bỏ bản tin thông báo (DELETE /api/announcements/:id) [UI-ADMIN-0129]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 129 |
| 2 | **ID/Mã kiểm thử** | UI-ADMIN-0129 |
| 3 | **Tên kiểm thử** | Admin [Biên dữ liệu Unicode dài & Chống XSS (<script> / javascript:)] — Tab Announcements: gỡ bỏ bản tin thông báo (DELETE /api/announcements/:id) [UI-ADMIN-0129] |
| 4 | **Mô tả kiểm thử** | Kiểm thử nghiệp vụ quản trị ở nhánh [Biên dữ liệu Unicode dài & Chống XSS (<script> / javascript:)]: Tab Announcements: gỡ bỏ bản tin thông báo (DELETE /api/announcements/:id). |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Admin API qua Gateway hoặc mock phân trang PagedResult; kiểm thử chặt quyền ADMIN vs MEMBER/CHEF/Guest. |
| 6 | **Các bước thực hiện** | 1. Đăng nhập tài khoản ADMIN và mở /admin.<br>2. Thiết lập điều kiện nhánh: Dữ liệu đầu vào/phản hồi chứa tiếng Việt có dấu dài 500+ ký tự và chuỗi '<img src=x onerror=alert(1)>'.<br>3. Thực hiện thao tác: Tab Announcements: gỡ bỏ bản tin thông báo (DELETE /api/announcements/:id).<br>4. Xác minh lời gọi API, trạng thái bảng/modal, thông báo và DOM. |
| 7 | **Dữ liệu để kiểm thử** | workflow='announcement_delete'; Xác nhận xóa -> DELETE /api/announcements/101; branch='xss_unicode' (Dữ liệu đầu vào/phản hồi chứa tiếng Việt có dấu dài 500+ ký tự và chuỗi '<img src=x onerror=alert(1)>') |
| 8 | **Kết quả mong đợi** | Trong luồng 'Tab Announcements: gỡ bỏ bản tin thông báo (DELETE /api/announcements/:id)': chuỗi Unicode hiển thị đúng dấu không vỡ ô bảng/modal; mọi payload HTML/script/URL độc hại bị escape thành văn bản thuần hoặc bị chặn bởi isSupportedRecipeVideoUrl/getSafeMediaUrl, tuyệt đối không thực thi JavaScript. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu AdminDashboardPage.jsx, AdminDashboardNav.jsx, AdminMembersPanel.jsx, AdminRevenueMetrics.jsx, modals/*. |

### 130. UI-ADMIN-0130 — Admin [Điều hướng Bàn phím (Tab/Enter/Escape) & Khung nhìn Mobile 360x800] — Tab Announcements: gỡ bỏ bản tin thông báo (DELETE /api/announcements/:id) [UI-ADMIN-0130]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 130 |
| 2 | **ID/Mã kiểm thử** | UI-ADMIN-0130 |
| 3 | **Tên kiểm thử** | Admin [Điều hướng Bàn phím (Tab/Enter/Escape) & Khung nhìn Mobile 360x800] — Tab Announcements: gỡ bỏ bản tin thông báo (DELETE /api/announcements/:id) [UI-ADMIN-0130] |
| 4 | **Mô tả kiểm thử** | Kiểm thử nghiệp vụ quản trị ở nhánh [Điều hướng Bàn phím (Tab/Enter/Escape) & Khung nhìn Mobile 360x800]: Tab Announcements: gỡ bỏ bản tin thông báo (DELETE /api/announcements/:id). |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Admin API qua Gateway hoặc mock phân trang PagedResult; kiểm thử chặt quyền ADMIN vs MEMBER/CHEF/Guest. |
| 6 | **Các bước thực hiện** | 1. Đăng nhập tài khoản ADMIN và mở /admin.<br>2. Thiết lập điều kiện nhánh: Viewport 360x800 kết hợp thao tác thuần bàn phím (Tab, Shift+Tab, Enter, Escape).<br>3. Thực hiện thao tác: Tab Announcements: gỡ bỏ bản tin thông báo (DELETE /api/announcements/:id).<br>4. Xác minh lời gọi API, trạng thái bảng/modal, thông báo và DOM. |
| 7 | **Dữ liệu để kiểm thử** | workflow='announcement_delete'; Xác nhận xóa -> DELETE /api/announcements/101; branch='kbd_mobile' (Viewport 360x800 kết hợp thao tác thuần bàn phím (Tab, Shift+Tab, Enter, Escape)) |
| 8 | **Kết quả mong đợi** | Thực hiện 'Tab Announcements: gỡ bỏ bản tin thông báo (DELETE /api/announcements/:id)' ở viewport 360x800 và bằng bàn phím: thanh tab và bảng nằm trong vùng cuộn ngang có kiểm soát không làm vỡ trang, modal (nếu mở) bẫy focus đúng chuẩn và nhấn Escape đóng/trả focus về nút kích hoạt. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu AdminDashboardPage.jsx, AdminDashboardNav.jsx, AdminMembersPanel.jsx, AdminRevenueMetrics.jsx, modals/*. |

### 131. UI-ADMIN-0131 — Admin [Kịch bản chuẩn (Happy Path 200/201)] — Tab Feedback: tải và lọc danh sách góp ý theo phân loại (ALL / RECIPE / SITE) [UI-ADMIN-0131]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 131 |
| 2 | **ID/Mã kiểm thử** | UI-ADMIN-0131 |
| 3 | **Tên kiểm thử** | Admin [Kịch bản chuẩn (Happy Path 200/201)] — Tab Feedback: tải và lọc danh sách góp ý theo phân loại (ALL / RECIPE / SITE) [UI-ADMIN-0131] |
| 4 | **Mô tả kiểm thử** | Kiểm thử nghiệp vụ quản trị ở nhánh [Kịch bản chuẩn (Happy Path 200/201)]: Tab Feedback: tải và lọc danh sách góp ý theo phân loại (ALL / RECIPE / SITE). |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Admin API qua Gateway hoặc mock phân trang PagedResult; kiểm thử chặt quyền ADMIN vs MEMBER/CHEF/Guest. |
| 6 | **Các bước thực hiện** | 1. Đăng nhập tài khoản ADMIN và mở /admin.<br>2. Thiết lập điều kiện nhánh: API trả 200/201 đúng contract.<br>3. Thực hiện thao tác: Tab Feedback: tải và lọc danh sách góp ý theo phân loại (ALL / RECIPE / SITE).<br>4. Xác minh lời gọi API, trạng thái bảng/modal, thông báo và DOM. |
| 7 | **Dữ liệu để kiểm thử** | workflow='feedback_filter_list'; GET /api/feedbacks?page=1&pageSize=10&filter=RECIPE; branch='happy' (API trả 200/201 đúng contract) |
| 8 | **Kết quả mong đợi** | Hiển thị chính xác các góp ý khớp bộ lọc đang chọn kèm thông tin người gửi và bài viết liên quan. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu AdminDashboardPage.jsx, AdminDashboardNav.jsx, AdminMembersPanel.jsx, AdminRevenueMetrics.jsx, modals/*. |

### 132. UI-ADMIN-0132 — Admin [Phục hồi lỗi Server 500 / Timeout mạng] — Tab Feedback: tải và lọc danh sách góp ý theo phân loại (ALL / RECIPE / SITE) [UI-ADMIN-0132]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 132 |
| 2 | **ID/Mã kiểm thử** | UI-ADMIN-0132 |
| 3 | **Tên kiểm thử** | Admin [Phục hồi lỗi Server 500 / Timeout mạng] — Tab Feedback: tải và lọc danh sách góp ý theo phân loại (ALL / RECIPE / SITE) [UI-ADMIN-0132] |
| 4 | **Mô tả kiểm thử** | Kiểm thử nghiệp vụ quản trị ở nhánh [Phục hồi lỗi Server 500 / Timeout mạng]: Tab Feedback: tải và lọc danh sách góp ý theo phân loại (ALL / RECIPE / SITE). |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Admin API qua Gateway hoặc mock phân trang PagedResult; kiểm thử chặt quyền ADMIN vs MEMBER/CHEF/Guest. |
| 6 | **Các bước thực hiện** | 1. Đăng nhập tài khoản ADMIN và mở /admin.<br>2. Thiết lập điều kiện nhánh: Mock API mục tiêu trả HTTP 500 hoặc ECONNABORTED timeout.<br>3. Thực hiện thao tác: Tab Feedback: tải và lọc danh sách góp ý theo phân loại (ALL / RECIPE / SITE).<br>4. Xác minh lời gọi API, trạng thái bảng/modal, thông báo và DOM. |
| 7 | **Dữ liệu để kiểm thử** | workflow='feedback_filter_list'; GET /api/feedbacks?page=1&pageSize=10&filter=RECIPE; branch='err500' (Mock API mục tiêu trả HTTP 500 hoặc ECONNABORTED timeout) |
| 8 | **Kết quả mong đợi** | Khi API của bước 'Tab Feedback: tải và lọc danh sách góp ý theo phân loại (ALL / RECIPE / SITE)' gặp lỗi 500/timeout: tắt trạng thái loading/submitting, KHÔNG cập nhật giả hay làm hỏng dữ liệu bảng hiện tại, hiển thị thông báo lỗi thân thiện (role='alert' hoặc AdminTableState kèm nút Retry) và giữ nguyên dữ liệu form để Admin thử lại. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu AdminDashboardPage.jsx, AdminDashboardNav.jsx, AdminMembersPanel.jsx, AdminRevenueMetrics.jsx, modals/*. |

### 133. UI-ADMIN-0133 — Admin [Hết hạn phiên 401 (Silent Refresh) & Chặn mất quyền 403] — Tab Feedback: tải và lọc danh sách góp ý theo phân loại (ALL / RECIPE / SITE) [UI-ADMIN-0133]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 133 |
| 2 | **ID/Mã kiểm thử** | UI-ADMIN-0133 |
| 3 | **Tên kiểm thử** | Admin [Hết hạn phiên 401 (Silent Refresh) & Chặn mất quyền 403] — Tab Feedback: tải và lọc danh sách góp ý theo phân loại (ALL / RECIPE / SITE) [UI-ADMIN-0133] |
| 4 | **Mô tả kiểm thử** | Kiểm thử nghiệp vụ quản trị ở nhánh [Hết hạn phiên 401 (Silent Refresh) & Chặn mất quyền 403]: Tab Feedback: tải và lọc danh sách góp ý theo phân loại (ALL / RECIPE / SITE). |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Admin API qua Gateway hoặc mock phân trang PagedResult; kiểm thử chặt quyền ADMIN vs MEMBER/CHEF/Guest. |
| 6 | **Các bước thực hiện** | 1. Đăng nhập tài khoản ADMIN và mở /admin.<br>2. Thiết lập điều kiện nhánh: Mock API trả 401 lần 1 rồi refresh thất bại / hoặc trả 403 Forbidden khi tài khoản bị thu hồi quyền ADMIN.<br>3. Thực hiện thao tác: Tab Feedback: tải và lọc danh sách góp ý theo phân loại (ALL / RECIPE / SITE).<br>4. Xác minh lời gọi API, trạng thái bảng/modal, thông báo và DOM. |
| 7 | **Dữ liệu để kiểm thử** | workflow='feedback_filter_list'; GET /api/feedbacks?page=1&pageSize=10&filter=RECIPE; branch='auth401_403' (Mock API trả 401 lần 1 rồi refresh thất bại / hoặc trả 403 Forbidden khi tài khoản bị thu hồi quyền ADMIN) |
| 8 | **Kết quả mong đợi** | Khi gọi API cho 'Tab Feedback: tải và lọc danh sách góp ý theo phân loại (ALL / RECIPE / SITE)' gặp 401: interceptor chỉ thử POST /api/auth/refresh-token đúng 1 lần; nếu refresh thất bại hoặc nhận 403 Forbidden, hủy thao tác quản trị an toàn, xóa token hết hạn và yêu cầu xác thực lại mà không rò rỉ dữ liệu Admin. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu AdminDashboardPage.jsx, AdminDashboardNav.jsx, AdminMembersPanel.jsx, AdminRevenueMetrics.jsx, modals/*. |

### 134. UI-ADMIN-0134 — Admin [Biên dữ liệu Unicode dài & Chống XSS (<script> / javascript:)] — Tab Feedback: tải và lọc danh sách góp ý theo phân loại (ALL / RECIPE / SITE) [UI-ADMIN-0134]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 134 |
| 2 | **ID/Mã kiểm thử** | UI-ADMIN-0134 |
| 3 | **Tên kiểm thử** | Admin [Biên dữ liệu Unicode dài & Chống XSS (<script> / javascript:)] — Tab Feedback: tải và lọc danh sách góp ý theo phân loại (ALL / RECIPE / SITE) [UI-ADMIN-0134] |
| 4 | **Mô tả kiểm thử** | Kiểm thử nghiệp vụ quản trị ở nhánh [Biên dữ liệu Unicode dài & Chống XSS (<script> / javascript:)]: Tab Feedback: tải và lọc danh sách góp ý theo phân loại (ALL / RECIPE / SITE). |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Admin API qua Gateway hoặc mock phân trang PagedResult; kiểm thử chặt quyền ADMIN vs MEMBER/CHEF/Guest. |
| 6 | **Các bước thực hiện** | 1. Đăng nhập tài khoản ADMIN và mở /admin.<br>2. Thiết lập điều kiện nhánh: Dữ liệu đầu vào/phản hồi chứa tiếng Việt có dấu dài 500+ ký tự và chuỗi '<img src=x onerror=alert(1)>'.<br>3. Thực hiện thao tác: Tab Feedback: tải và lọc danh sách góp ý theo phân loại (ALL / RECIPE / SITE).<br>4. Xác minh lời gọi API, trạng thái bảng/modal, thông báo và DOM. |
| 7 | **Dữ liệu để kiểm thử** | workflow='feedback_filter_list'; GET /api/feedbacks?page=1&pageSize=10&filter=RECIPE; branch='xss_unicode' (Dữ liệu đầu vào/phản hồi chứa tiếng Việt có dấu dài 500+ ký tự và chuỗi '<img src=x onerror=alert(1)>') |
| 8 | **Kết quả mong đợi** | Trong luồng 'Tab Feedback: tải và lọc danh sách góp ý theo phân loại (ALL / RECIPE / SITE)': chuỗi Unicode hiển thị đúng dấu không vỡ ô bảng/modal; mọi payload HTML/script/URL độc hại bị escape thành văn bản thuần hoặc bị chặn bởi isSupportedRecipeVideoUrl/getSafeMediaUrl, tuyệt đối không thực thi JavaScript. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu AdminDashboardPage.jsx, AdminDashboardNav.jsx, AdminMembersPanel.jsx, AdminRevenueMetrics.jsx, modals/*. |

### 135. UI-ADMIN-0135 — Admin [Điều hướng Bàn phím (Tab/Enter/Escape) & Khung nhìn Mobile 360x800] — Tab Feedback: tải và lọc danh sách góp ý theo phân loại (ALL / RECIPE / SITE) [UI-ADMIN-0135]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 135 |
| 2 | **ID/Mã kiểm thử** | UI-ADMIN-0135 |
| 3 | **Tên kiểm thử** | Admin [Điều hướng Bàn phím (Tab/Enter/Escape) & Khung nhìn Mobile 360x800] — Tab Feedback: tải và lọc danh sách góp ý theo phân loại (ALL / RECIPE / SITE) [UI-ADMIN-0135] |
| 4 | **Mô tả kiểm thử** | Kiểm thử nghiệp vụ quản trị ở nhánh [Điều hướng Bàn phím (Tab/Enter/Escape) & Khung nhìn Mobile 360x800]: Tab Feedback: tải và lọc danh sách góp ý theo phân loại (ALL / RECIPE / SITE). |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Admin API qua Gateway hoặc mock phân trang PagedResult; kiểm thử chặt quyền ADMIN vs MEMBER/CHEF/Guest. |
| 6 | **Các bước thực hiện** | 1. Đăng nhập tài khoản ADMIN và mở /admin.<br>2. Thiết lập điều kiện nhánh: Viewport 360x800 kết hợp thao tác thuần bàn phím (Tab, Shift+Tab, Enter, Escape).<br>3. Thực hiện thao tác: Tab Feedback: tải và lọc danh sách góp ý theo phân loại (ALL / RECIPE / SITE).<br>4. Xác minh lời gọi API, trạng thái bảng/modal, thông báo và DOM. |
| 7 | **Dữ liệu để kiểm thử** | workflow='feedback_filter_list'; GET /api/feedbacks?page=1&pageSize=10&filter=RECIPE; branch='kbd_mobile' (Viewport 360x800 kết hợp thao tác thuần bàn phím (Tab, Shift+Tab, Enter, Escape)) |
| 8 | **Kết quả mong đợi** | Thực hiện 'Tab Feedback: tải và lọc danh sách góp ý theo phân loại (ALL / RECIPE / SITE)' ở viewport 360x800 và bằng bàn phím: thanh tab và bảng nằm trong vùng cuộn ngang có kiểm soát không làm vỡ trang, modal (nếu mở) bẫy focus đúng chuẩn và nhấn Escape đóng/trả focus về nút kích hoạt. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu AdminDashboardPage.jsx, AdminDashboardNav.jsx, AdminMembersPanel.jsx, AdminRevenueMetrics.jsx, modals/*. |

### 136. UI-ADMIN-0136 — Admin [Kịch bản chuẩn (Happy Path 200/201)] — Tab Feedback: xóa góp ý vi phạm khỏi danh sách (DELETE /api/feedbacks/:id) [UI-ADMIN-0136]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 136 |
| 2 | **ID/Mã kiểm thử** | UI-ADMIN-0136 |
| 3 | **Tên kiểm thử** | Admin [Kịch bản chuẩn (Happy Path 200/201)] — Tab Feedback: xóa góp ý vi phạm khỏi danh sách (DELETE /api/feedbacks/:id) [UI-ADMIN-0136] |
| 4 | **Mô tả kiểm thử** | Kiểm thử nghiệp vụ quản trị ở nhánh [Kịch bản chuẩn (Happy Path 200/201)]: Tab Feedback: xóa góp ý vi phạm khỏi danh sách (DELETE /api/feedbacks/:id). |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Admin API qua Gateway hoặc mock phân trang PagedResult; kiểm thử chặt quyền ADMIN vs MEMBER/CHEF/Guest. |
| 6 | **Các bước thực hiện** | 1. Đăng nhập tài khoản ADMIN và mở /admin.<br>2. Thiết lập điều kiện nhánh: API trả 200/201 đúng contract.<br>3. Thực hiện thao tác: Tab Feedback: xóa góp ý vi phạm khỏi danh sách (DELETE /api/feedbacks/:id).<br>4. Xác minh lời gọi API, trạng thái bảng/modal, thông báo và DOM. |
| 7 | **Dữ liệu để kiểm thử** | workflow='feedback_delete'; Xác nhận xóa -> DELETE /api/feedbacks/701; branch='happy' (API trả 200/201 đúng contract) |
| 8 | **Kết quả mong đợi** | Gọi DELETE /api/feedbacks/701 -> 200, làm mới trang hiện tại mà không làm lệch chỉ số phân trang. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu AdminDashboardPage.jsx, AdminDashboardNav.jsx, AdminMembersPanel.jsx, AdminRevenueMetrics.jsx, modals/*. |

### 137. UI-ADMIN-0137 — Admin [Phục hồi lỗi Server 500 / Timeout mạng] — Tab Feedback: xóa góp ý vi phạm khỏi danh sách (DELETE /api/feedbacks/:id) [UI-ADMIN-0137]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 137 |
| 2 | **ID/Mã kiểm thử** | UI-ADMIN-0137 |
| 3 | **Tên kiểm thử** | Admin [Phục hồi lỗi Server 500 / Timeout mạng] — Tab Feedback: xóa góp ý vi phạm khỏi danh sách (DELETE /api/feedbacks/:id) [UI-ADMIN-0137] |
| 4 | **Mô tả kiểm thử** | Kiểm thử nghiệp vụ quản trị ở nhánh [Phục hồi lỗi Server 500 / Timeout mạng]: Tab Feedback: xóa góp ý vi phạm khỏi danh sách (DELETE /api/feedbacks/:id). |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Admin API qua Gateway hoặc mock phân trang PagedResult; kiểm thử chặt quyền ADMIN vs MEMBER/CHEF/Guest. |
| 6 | **Các bước thực hiện** | 1. Đăng nhập tài khoản ADMIN và mở /admin.<br>2. Thiết lập điều kiện nhánh: Mock API mục tiêu trả HTTP 500 hoặc ECONNABORTED timeout.<br>3. Thực hiện thao tác: Tab Feedback: xóa góp ý vi phạm khỏi danh sách (DELETE /api/feedbacks/:id).<br>4. Xác minh lời gọi API, trạng thái bảng/modal, thông báo và DOM. |
| 7 | **Dữ liệu để kiểm thử** | workflow='feedback_delete'; Xác nhận xóa -> DELETE /api/feedbacks/701; branch='err500' (Mock API mục tiêu trả HTTP 500 hoặc ECONNABORTED timeout) |
| 8 | **Kết quả mong đợi** | Khi API của bước 'Tab Feedback: xóa góp ý vi phạm khỏi danh sách (DELETE /api/feedbacks/:id)' gặp lỗi 500/timeout: tắt trạng thái loading/submitting, KHÔNG cập nhật giả hay làm hỏng dữ liệu bảng hiện tại, hiển thị thông báo lỗi thân thiện (role='alert' hoặc AdminTableState kèm nút Retry) và giữ nguyên dữ liệu form để Admin thử lại. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu AdminDashboardPage.jsx, AdminDashboardNav.jsx, AdminMembersPanel.jsx, AdminRevenueMetrics.jsx, modals/*. |

### 138. UI-ADMIN-0138 — Admin [Hết hạn phiên 401 (Silent Refresh) & Chặn mất quyền 403] — Tab Feedback: xóa góp ý vi phạm khỏi danh sách (DELETE /api/feedbacks/:id) [UI-ADMIN-0138]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 138 |
| 2 | **ID/Mã kiểm thử** | UI-ADMIN-0138 |
| 3 | **Tên kiểm thử** | Admin [Hết hạn phiên 401 (Silent Refresh) & Chặn mất quyền 403] — Tab Feedback: xóa góp ý vi phạm khỏi danh sách (DELETE /api/feedbacks/:id) [UI-ADMIN-0138] |
| 4 | **Mô tả kiểm thử** | Kiểm thử nghiệp vụ quản trị ở nhánh [Hết hạn phiên 401 (Silent Refresh) & Chặn mất quyền 403]: Tab Feedback: xóa góp ý vi phạm khỏi danh sách (DELETE /api/feedbacks/:id). |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Admin API qua Gateway hoặc mock phân trang PagedResult; kiểm thử chặt quyền ADMIN vs MEMBER/CHEF/Guest. |
| 6 | **Các bước thực hiện** | 1. Đăng nhập tài khoản ADMIN và mở /admin.<br>2. Thiết lập điều kiện nhánh: Mock API trả 401 lần 1 rồi refresh thất bại / hoặc trả 403 Forbidden khi tài khoản bị thu hồi quyền ADMIN.<br>3. Thực hiện thao tác: Tab Feedback: xóa góp ý vi phạm khỏi danh sách (DELETE /api/feedbacks/:id).<br>4. Xác minh lời gọi API, trạng thái bảng/modal, thông báo và DOM. |
| 7 | **Dữ liệu để kiểm thử** | workflow='feedback_delete'; Xác nhận xóa -> DELETE /api/feedbacks/701; branch='auth401_403' (Mock API trả 401 lần 1 rồi refresh thất bại / hoặc trả 403 Forbidden khi tài khoản bị thu hồi quyền ADMIN) |
| 8 | **Kết quả mong đợi** | Khi gọi API cho 'Tab Feedback: xóa góp ý vi phạm khỏi danh sách (DELETE /api/feedbacks/:id)' gặp 401: interceptor chỉ thử POST /api/auth/refresh-token đúng 1 lần; nếu refresh thất bại hoặc nhận 403 Forbidden, hủy thao tác quản trị an toàn, xóa token hết hạn và yêu cầu xác thực lại mà không rò rỉ dữ liệu Admin. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu AdminDashboardPage.jsx, AdminDashboardNav.jsx, AdminMembersPanel.jsx, AdminRevenueMetrics.jsx, modals/*. |

### 139. UI-ADMIN-0139 — Admin [Biên dữ liệu Unicode dài & Chống XSS (<script> / javascript:)] — Tab Feedback: xóa góp ý vi phạm khỏi danh sách (DELETE /api/feedbacks/:id) [UI-ADMIN-0139]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 139 |
| 2 | **ID/Mã kiểm thử** | UI-ADMIN-0139 |
| 3 | **Tên kiểm thử** | Admin [Biên dữ liệu Unicode dài & Chống XSS (<script> / javascript:)] — Tab Feedback: xóa góp ý vi phạm khỏi danh sách (DELETE /api/feedbacks/:id) [UI-ADMIN-0139] |
| 4 | **Mô tả kiểm thử** | Kiểm thử nghiệp vụ quản trị ở nhánh [Biên dữ liệu Unicode dài & Chống XSS (<script> / javascript:)]: Tab Feedback: xóa góp ý vi phạm khỏi danh sách (DELETE /api/feedbacks/:id). |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Admin API qua Gateway hoặc mock phân trang PagedResult; kiểm thử chặt quyền ADMIN vs MEMBER/CHEF/Guest. |
| 6 | **Các bước thực hiện** | 1. Đăng nhập tài khoản ADMIN và mở /admin.<br>2. Thiết lập điều kiện nhánh: Dữ liệu đầu vào/phản hồi chứa tiếng Việt có dấu dài 500+ ký tự và chuỗi '<img src=x onerror=alert(1)>'.<br>3. Thực hiện thao tác: Tab Feedback: xóa góp ý vi phạm khỏi danh sách (DELETE /api/feedbacks/:id).<br>4. Xác minh lời gọi API, trạng thái bảng/modal, thông báo và DOM. |
| 7 | **Dữ liệu để kiểm thử** | workflow='feedback_delete'; Xác nhận xóa -> DELETE /api/feedbacks/701; branch='xss_unicode' (Dữ liệu đầu vào/phản hồi chứa tiếng Việt có dấu dài 500+ ký tự và chuỗi '<img src=x onerror=alert(1)>') |
| 8 | **Kết quả mong đợi** | Trong luồng 'Tab Feedback: xóa góp ý vi phạm khỏi danh sách (DELETE /api/feedbacks/:id)': chuỗi Unicode hiển thị đúng dấu không vỡ ô bảng/modal; mọi payload HTML/script/URL độc hại bị escape thành văn bản thuần hoặc bị chặn bởi isSupportedRecipeVideoUrl/getSafeMediaUrl, tuyệt đối không thực thi JavaScript. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu AdminDashboardPage.jsx, AdminDashboardNav.jsx, AdminMembersPanel.jsx, AdminRevenueMetrics.jsx, modals/*. |

### 140. UI-ADMIN-0140 — Admin [Điều hướng Bàn phím (Tab/Enter/Escape) & Khung nhìn Mobile 360x800] — Tab Feedback: xóa góp ý vi phạm khỏi danh sách (DELETE /api/feedbacks/:id) [UI-ADMIN-0140]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 140 |
| 2 | **ID/Mã kiểm thử** | UI-ADMIN-0140 |
| 3 | **Tên kiểm thử** | Admin [Điều hướng Bàn phím (Tab/Enter/Escape) & Khung nhìn Mobile 360x800] — Tab Feedback: xóa góp ý vi phạm khỏi danh sách (DELETE /api/feedbacks/:id) [UI-ADMIN-0140] |
| 4 | **Mô tả kiểm thử** | Kiểm thử nghiệp vụ quản trị ở nhánh [Điều hướng Bàn phím (Tab/Enter/Escape) & Khung nhìn Mobile 360x800]: Tab Feedback: xóa góp ý vi phạm khỏi danh sách (DELETE /api/feedbacks/:id). |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Admin API qua Gateway hoặc mock phân trang PagedResult; kiểm thử chặt quyền ADMIN vs MEMBER/CHEF/Guest. |
| 6 | **Các bước thực hiện** | 1. Đăng nhập tài khoản ADMIN và mở /admin.<br>2. Thiết lập điều kiện nhánh: Viewport 360x800 kết hợp thao tác thuần bàn phím (Tab, Shift+Tab, Enter, Escape).<br>3. Thực hiện thao tác: Tab Feedback: xóa góp ý vi phạm khỏi danh sách (DELETE /api/feedbacks/:id).<br>4. Xác minh lời gọi API, trạng thái bảng/modal, thông báo và DOM. |
| 7 | **Dữ liệu để kiểm thử** | workflow='feedback_delete'; Xác nhận xóa -> DELETE /api/feedbacks/701; branch='kbd_mobile' (Viewport 360x800 kết hợp thao tác thuần bàn phím (Tab, Shift+Tab, Enter, Escape)) |
| 8 | **Kết quả mong đợi** | Thực hiện 'Tab Feedback: xóa góp ý vi phạm khỏi danh sách (DELETE /api/feedbacks/:id)' ở viewport 360x800 và bằng bàn phím: thanh tab và bảng nằm trong vùng cuộn ngang có kiểm soát không làm vỡ trang, modal (nếu mở) bẫy focus đúng chuẩn và nhấn Escape đóng/trả focus về nút kích hoạt. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu AdminDashboardPage.jsx, AdminDashboardNav.jsx, AdminMembersPanel.jsx, AdminRevenueMetrics.jsx, modals/*. |

### 141. UI-ADMIN-0141 — Admin [Kịch bản chuẩn (Happy Path 200/201)] — Tab Members: tra cứu và lọc danh sách người dùng phân trang trên AdminMembersPanel [UI-ADMIN-0141]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 141 |
| 2 | **ID/Mã kiểm thử** | UI-ADMIN-0141 |
| 3 | **Tên kiểm thử** | Admin [Kịch bản chuẩn (Happy Path 200/201)] — Tab Members: tra cứu và lọc danh sách người dùng phân trang trên AdminMembersPanel [UI-ADMIN-0141] |
| 4 | **Mô tả kiểm thử** | Kiểm thử nghiệp vụ quản trị ở nhánh [Kịch bản chuẩn (Happy Path 200/201)]: Tab Members: tra cứu và lọc danh sách người dùng phân trang trên AdminMembersPanel. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Admin API qua Gateway hoặc mock phân trang PagedResult; kiểm thử chặt quyền ADMIN vs MEMBER/CHEF/Guest. |
| 6 | **Các bước thực hiện** | 1. Đăng nhập tài khoản ADMIN và mở /admin.<br>2. Thiết lập điều kiện nhánh: API trả 200/201 đúng contract.<br>3. Thực hiện thao tác: Tab Members: tra cứu và lọc danh sách người dùng phân trang trên AdminMembersPanel.<br>4. Xác minh lời gọi API, trạng thái bảng/modal, thông báo và DOM. |
| 7 | **Dữ liệu để kiểm thử** | workflow='members_list_search'; GET /api/users/admin?page=1&pageSize=10&search=eleanor&role=MEMBER; branch='happy' (API trả 200/201 đúng contract) |
| 8 | **Kết quả mong đợi** | Hiển thị đúng họ tên, email, role, hạn gói hội viên; tuyệt đối không lộ passwordHash hay dữ liệu nhạy cảm. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu AdminDashboardPage.jsx, AdminDashboardNav.jsx, AdminMembersPanel.jsx, AdminRevenueMetrics.jsx, modals/*. |

### 142. UI-ADMIN-0142 — Admin [Phục hồi lỗi Server 500 / Timeout mạng] — Tab Members: tra cứu và lọc danh sách người dùng phân trang trên AdminMembersPanel [UI-ADMIN-0142]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 142 |
| 2 | **ID/Mã kiểm thử** | UI-ADMIN-0142 |
| 3 | **Tên kiểm thử** | Admin [Phục hồi lỗi Server 500 / Timeout mạng] — Tab Members: tra cứu và lọc danh sách người dùng phân trang trên AdminMembersPanel [UI-ADMIN-0142] |
| 4 | **Mô tả kiểm thử** | Kiểm thử nghiệp vụ quản trị ở nhánh [Phục hồi lỗi Server 500 / Timeout mạng]: Tab Members: tra cứu và lọc danh sách người dùng phân trang trên AdminMembersPanel. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Admin API qua Gateway hoặc mock phân trang PagedResult; kiểm thử chặt quyền ADMIN vs MEMBER/CHEF/Guest. |
| 6 | **Các bước thực hiện** | 1. Đăng nhập tài khoản ADMIN và mở /admin.<br>2. Thiết lập điều kiện nhánh: Mock API mục tiêu trả HTTP 500 hoặc ECONNABORTED timeout.<br>3. Thực hiện thao tác: Tab Members: tra cứu và lọc danh sách người dùng phân trang trên AdminMembersPanel.<br>4. Xác minh lời gọi API, trạng thái bảng/modal, thông báo và DOM. |
| 7 | **Dữ liệu để kiểm thử** | workflow='members_list_search'; GET /api/users/admin?page=1&pageSize=10&search=eleanor&role=MEMBER; branch='err500' (Mock API mục tiêu trả HTTP 500 hoặc ECONNABORTED timeout) |
| 8 | **Kết quả mong đợi** | Khi API của bước 'Tab Members: tra cứu và lọc danh sách người dùng phân trang trên AdminMembersPanel' gặp lỗi 500/timeout: tắt trạng thái loading/submitting, KHÔNG cập nhật giả hay làm hỏng dữ liệu bảng hiện tại, hiển thị thông báo lỗi thân thiện (role='alert' hoặc AdminTableState kèm nút Retry) và giữ nguyên dữ liệu form để Admin thử lại. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu AdminDashboardPage.jsx, AdminDashboardNav.jsx, AdminMembersPanel.jsx, AdminRevenueMetrics.jsx, modals/*. |

### 143. UI-ADMIN-0143 — Admin [Hết hạn phiên 401 (Silent Refresh) & Chặn mất quyền 403] — Tab Members: tra cứu và lọc danh sách người dùng phân trang trên AdminMembersPanel [UI-ADMIN-0143]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 143 |
| 2 | **ID/Mã kiểm thử** | UI-ADMIN-0143 |
| 3 | **Tên kiểm thử** | Admin [Hết hạn phiên 401 (Silent Refresh) & Chặn mất quyền 403] — Tab Members: tra cứu và lọc danh sách người dùng phân trang trên AdminMembersPanel [UI-ADMIN-0143] |
| 4 | **Mô tả kiểm thử** | Kiểm thử nghiệp vụ quản trị ở nhánh [Hết hạn phiên 401 (Silent Refresh) & Chặn mất quyền 403]: Tab Members: tra cứu và lọc danh sách người dùng phân trang trên AdminMembersPanel. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Admin API qua Gateway hoặc mock phân trang PagedResult; kiểm thử chặt quyền ADMIN vs MEMBER/CHEF/Guest. |
| 6 | **Các bước thực hiện** | 1. Đăng nhập tài khoản ADMIN và mở /admin.<br>2. Thiết lập điều kiện nhánh: Mock API trả 401 lần 1 rồi refresh thất bại / hoặc trả 403 Forbidden khi tài khoản bị thu hồi quyền ADMIN.<br>3. Thực hiện thao tác: Tab Members: tra cứu và lọc danh sách người dùng phân trang trên AdminMembersPanel.<br>4. Xác minh lời gọi API, trạng thái bảng/modal, thông báo và DOM. |
| 7 | **Dữ liệu để kiểm thử** | workflow='members_list_search'; GET /api/users/admin?page=1&pageSize=10&search=eleanor&role=MEMBER; branch='auth401_403' (Mock API trả 401 lần 1 rồi refresh thất bại / hoặc trả 403 Forbidden khi tài khoản bị thu hồi quyền ADMIN) |
| 8 | **Kết quả mong đợi** | Khi gọi API cho 'Tab Members: tra cứu và lọc danh sách người dùng phân trang trên AdminMembersPanel' gặp 401: interceptor chỉ thử POST /api/auth/refresh-token đúng 1 lần; nếu refresh thất bại hoặc nhận 403 Forbidden, hủy thao tác quản trị an toàn, xóa token hết hạn và yêu cầu xác thực lại mà không rò rỉ dữ liệu Admin. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu AdminDashboardPage.jsx, AdminDashboardNav.jsx, AdminMembersPanel.jsx, AdminRevenueMetrics.jsx, modals/*. |

### 144. UI-ADMIN-0144 — Admin [Biên dữ liệu Unicode dài & Chống XSS (<script> / javascript:)] — Tab Members: tra cứu và lọc danh sách người dùng phân trang trên AdminMembersPanel [UI-ADMIN-0144]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 144 |
| 2 | **ID/Mã kiểm thử** | UI-ADMIN-0144 |
| 3 | **Tên kiểm thử** | Admin [Biên dữ liệu Unicode dài & Chống XSS (<script> / javascript:)] — Tab Members: tra cứu và lọc danh sách người dùng phân trang trên AdminMembersPanel [UI-ADMIN-0144] |
| 4 | **Mô tả kiểm thử** | Kiểm thử nghiệp vụ quản trị ở nhánh [Biên dữ liệu Unicode dài & Chống XSS (<script> / javascript:)]: Tab Members: tra cứu và lọc danh sách người dùng phân trang trên AdminMembersPanel. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Admin API qua Gateway hoặc mock phân trang PagedResult; kiểm thử chặt quyền ADMIN vs MEMBER/CHEF/Guest. |
| 6 | **Các bước thực hiện** | 1. Đăng nhập tài khoản ADMIN và mở /admin.<br>2. Thiết lập điều kiện nhánh: Dữ liệu đầu vào/phản hồi chứa tiếng Việt có dấu dài 500+ ký tự và chuỗi '<img src=x onerror=alert(1)>'.<br>3. Thực hiện thao tác: Tab Members: tra cứu và lọc danh sách người dùng phân trang trên AdminMembersPanel.<br>4. Xác minh lời gọi API, trạng thái bảng/modal, thông báo và DOM. |
| 7 | **Dữ liệu để kiểm thử** | workflow='members_list_search'; GET /api/users/admin?page=1&pageSize=10&search=eleanor&role=MEMBER; branch='xss_unicode' (Dữ liệu đầu vào/phản hồi chứa tiếng Việt có dấu dài 500+ ký tự và chuỗi '<img src=x onerror=alert(1)>') |
| 8 | **Kết quả mong đợi** | Trong luồng 'Tab Members: tra cứu và lọc danh sách người dùng phân trang trên AdminMembersPanel': chuỗi Unicode hiển thị đúng dấu không vỡ ô bảng/modal; mọi payload HTML/script/URL độc hại bị escape thành văn bản thuần hoặc bị chặn bởi isSupportedRecipeVideoUrl/getSafeMediaUrl, tuyệt đối không thực thi JavaScript. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu AdminDashboardPage.jsx, AdminDashboardNav.jsx, AdminMembersPanel.jsx, AdminRevenueMetrics.jsx, modals/*. |

### 145. UI-ADMIN-0145 — Admin [Điều hướng Bàn phím (Tab/Enter/Escape) & Khung nhìn Mobile 360x800] — Tab Members: tra cứu và lọc danh sách người dùng phân trang trên AdminMembersPanel [UI-ADMIN-0145]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 145 |
| 2 | **ID/Mã kiểm thử** | UI-ADMIN-0145 |
| 3 | **Tên kiểm thử** | Admin [Điều hướng Bàn phím (Tab/Enter/Escape) & Khung nhìn Mobile 360x800] — Tab Members: tra cứu và lọc danh sách người dùng phân trang trên AdminMembersPanel [UI-ADMIN-0145] |
| 4 | **Mô tả kiểm thử** | Kiểm thử nghiệp vụ quản trị ở nhánh [Điều hướng Bàn phím (Tab/Enter/Escape) & Khung nhìn Mobile 360x800]: Tab Members: tra cứu và lọc danh sách người dùng phân trang trên AdminMembersPanel. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Admin API qua Gateway hoặc mock phân trang PagedResult; kiểm thử chặt quyền ADMIN vs MEMBER/CHEF/Guest. |
| 6 | **Các bước thực hiện** | 1. Đăng nhập tài khoản ADMIN và mở /admin.<br>2. Thiết lập điều kiện nhánh: Viewport 360x800 kết hợp thao tác thuần bàn phím (Tab, Shift+Tab, Enter, Escape).<br>3. Thực hiện thao tác: Tab Members: tra cứu và lọc danh sách người dùng phân trang trên AdminMembersPanel.<br>4. Xác minh lời gọi API, trạng thái bảng/modal, thông báo và DOM. |
| 7 | **Dữ liệu để kiểm thử** | workflow='members_list_search'; GET /api/users/admin?page=1&pageSize=10&search=eleanor&role=MEMBER; branch='kbd_mobile' (Viewport 360x800 kết hợp thao tác thuần bàn phím (Tab, Shift+Tab, Enter, Escape)) |
| 8 | **Kết quả mong đợi** | Thực hiện 'Tab Members: tra cứu và lọc danh sách người dùng phân trang trên AdminMembersPanel' ở viewport 360x800 và bằng bàn phím: thanh tab và bảng nằm trong vùng cuộn ngang có kiểm soát không làm vỡ trang, modal (nếu mở) bẫy focus đúng chuẩn và nhấn Escape đóng/trả focus về nút kích hoạt. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu AdminDashboardPage.jsx, AdminDashboardNav.jsx, AdminMembersPanel.jsx, AdminRevenueMetrics.jsx, modals/*. |

### 146. UI-ADMIN-0146 — Admin [Kịch bản chuẩn (Happy Path 200/201)] — Tab Members: thay đổi vai trò tài khoản người dùng (PUT /api/users/admin/:id/role) [UI-ADMIN-0146]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 146 |
| 2 | **ID/Mã kiểm thử** | UI-ADMIN-0146 |
| 3 | **Tên kiểm thử** | Admin [Kịch bản chuẩn (Happy Path 200/201)] — Tab Members: thay đổi vai trò tài khoản người dùng (PUT /api/users/admin/:id/role) [UI-ADMIN-0146] |
| 4 | **Mô tả kiểm thử** | Kiểm thử nghiệp vụ quản trị ở nhánh [Kịch bản chuẩn (Happy Path 200/201)]: Tab Members: thay đổi vai trò tài khoản người dùng (PUT /api/users/admin/:id/role). |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Admin API qua Gateway hoặc mock phân trang PagedResult; kiểm thử chặt quyền ADMIN vs MEMBER/CHEF/Guest. |
| 6 | **Các bước thực hiện** | 1. Đăng nhập tài khoản ADMIN và mở /admin.<br>2. Thiết lập điều kiện nhánh: API trả 200/201 đúng contract.<br>3. Thực hiện thao tác: Tab Members: thay đổi vai trò tài khoản người dùng (PUT /api/users/admin/:id/role).<br>4. Xác minh lời gọi API, trạng thái bảng/modal, thông báo và DOM. |
| 7 | **Dữ liệu để kiểm thử** | workflow='members_change_role'; PUT /api/users/admin/105/role {role:'CHEF'}; branch='happy' (API trả 200/201 đúng contract) |
| 8 | **Kết quả mong đợi** | Cập nhật vai trò user 105 sang CHEF thành công và phản ánh badge role mới ngay trên dòng tương ứng. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu AdminDashboardPage.jsx, AdminDashboardNav.jsx, AdminMembersPanel.jsx, AdminRevenueMetrics.jsx, modals/*. |

### 147. UI-ADMIN-0147 — Admin [Phục hồi lỗi Server 500 / Timeout mạng] — Tab Members: thay đổi vai trò tài khoản người dùng (PUT /api/users/admin/:id/role) [UI-ADMIN-0147]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 147 |
| 2 | **ID/Mã kiểm thử** | UI-ADMIN-0147 |
| 3 | **Tên kiểm thử** | Admin [Phục hồi lỗi Server 500 / Timeout mạng] — Tab Members: thay đổi vai trò tài khoản người dùng (PUT /api/users/admin/:id/role) [UI-ADMIN-0147] |
| 4 | **Mô tả kiểm thử** | Kiểm thử nghiệp vụ quản trị ở nhánh [Phục hồi lỗi Server 500 / Timeout mạng]: Tab Members: thay đổi vai trò tài khoản người dùng (PUT /api/users/admin/:id/role). |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Admin API qua Gateway hoặc mock phân trang PagedResult; kiểm thử chặt quyền ADMIN vs MEMBER/CHEF/Guest. |
| 6 | **Các bước thực hiện** | 1. Đăng nhập tài khoản ADMIN và mở /admin.<br>2. Thiết lập điều kiện nhánh: Mock API mục tiêu trả HTTP 500 hoặc ECONNABORTED timeout.<br>3. Thực hiện thao tác: Tab Members: thay đổi vai trò tài khoản người dùng (PUT /api/users/admin/:id/role).<br>4. Xác minh lời gọi API, trạng thái bảng/modal, thông báo và DOM. |
| 7 | **Dữ liệu để kiểm thử** | workflow='members_change_role'; PUT /api/users/admin/105/role {role:'CHEF'}; branch='err500' (Mock API mục tiêu trả HTTP 500 hoặc ECONNABORTED timeout) |
| 8 | **Kết quả mong đợi** | Khi API của bước 'Tab Members: thay đổi vai trò tài khoản người dùng (PUT /api/users/admin/:id/role)' gặp lỗi 500/timeout: tắt trạng thái loading/submitting, KHÔNG cập nhật giả hay làm hỏng dữ liệu bảng hiện tại, hiển thị thông báo lỗi thân thiện (role='alert' hoặc AdminTableState kèm nút Retry) và giữ nguyên dữ liệu form để Admin thử lại. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu AdminDashboardPage.jsx, AdminDashboardNav.jsx, AdminMembersPanel.jsx, AdminRevenueMetrics.jsx, modals/*. |

### 148. UI-ADMIN-0148 — Admin [Hết hạn phiên 401 (Silent Refresh) & Chặn mất quyền 403] — Tab Members: thay đổi vai trò tài khoản người dùng (PUT /api/users/admin/:id/role) [UI-ADMIN-0148]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 148 |
| 2 | **ID/Mã kiểm thử** | UI-ADMIN-0148 |
| 3 | **Tên kiểm thử** | Admin [Hết hạn phiên 401 (Silent Refresh) & Chặn mất quyền 403] — Tab Members: thay đổi vai trò tài khoản người dùng (PUT /api/users/admin/:id/role) [UI-ADMIN-0148] |
| 4 | **Mô tả kiểm thử** | Kiểm thử nghiệp vụ quản trị ở nhánh [Hết hạn phiên 401 (Silent Refresh) & Chặn mất quyền 403]: Tab Members: thay đổi vai trò tài khoản người dùng (PUT /api/users/admin/:id/role). |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Admin API qua Gateway hoặc mock phân trang PagedResult; kiểm thử chặt quyền ADMIN vs MEMBER/CHEF/Guest. |
| 6 | **Các bước thực hiện** | 1. Đăng nhập tài khoản ADMIN và mở /admin.<br>2. Thiết lập điều kiện nhánh: Mock API trả 401 lần 1 rồi refresh thất bại / hoặc trả 403 Forbidden khi tài khoản bị thu hồi quyền ADMIN.<br>3. Thực hiện thao tác: Tab Members: thay đổi vai trò tài khoản người dùng (PUT /api/users/admin/:id/role).<br>4. Xác minh lời gọi API, trạng thái bảng/modal, thông báo và DOM. |
| 7 | **Dữ liệu để kiểm thử** | workflow='members_change_role'; PUT /api/users/admin/105/role {role:'CHEF'}; branch='auth401_403' (Mock API trả 401 lần 1 rồi refresh thất bại / hoặc trả 403 Forbidden khi tài khoản bị thu hồi quyền ADMIN) |
| 8 | **Kết quả mong đợi** | Khi gọi API cho 'Tab Members: thay đổi vai trò tài khoản người dùng (PUT /api/users/admin/:id/role)' gặp 401: interceptor chỉ thử POST /api/auth/refresh-token đúng 1 lần; nếu refresh thất bại hoặc nhận 403 Forbidden, hủy thao tác quản trị an toàn, xóa token hết hạn và yêu cầu xác thực lại mà không rò rỉ dữ liệu Admin. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu AdminDashboardPage.jsx, AdminDashboardNav.jsx, AdminMembersPanel.jsx, AdminRevenueMetrics.jsx, modals/*. |

### 149. UI-ADMIN-0149 — Admin [Biên dữ liệu Unicode dài & Chống XSS (<script> / javascript:)] — Tab Members: thay đổi vai trò tài khoản người dùng (PUT /api/users/admin/:id/role) [UI-ADMIN-0149]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 149 |
| 2 | **ID/Mã kiểm thử** | UI-ADMIN-0149 |
| 3 | **Tên kiểm thử** | Admin [Biên dữ liệu Unicode dài & Chống XSS (<script> / javascript:)] — Tab Members: thay đổi vai trò tài khoản người dùng (PUT /api/users/admin/:id/role) [UI-ADMIN-0149] |
| 4 | **Mô tả kiểm thử** | Kiểm thử nghiệp vụ quản trị ở nhánh [Biên dữ liệu Unicode dài & Chống XSS (<script> / javascript:)]: Tab Members: thay đổi vai trò tài khoản người dùng (PUT /api/users/admin/:id/role). |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Admin API qua Gateway hoặc mock phân trang PagedResult; kiểm thử chặt quyền ADMIN vs MEMBER/CHEF/Guest. |
| 6 | **Các bước thực hiện** | 1. Đăng nhập tài khoản ADMIN và mở /admin.<br>2. Thiết lập điều kiện nhánh: Dữ liệu đầu vào/phản hồi chứa tiếng Việt có dấu dài 500+ ký tự và chuỗi '<img src=x onerror=alert(1)>'.<br>3. Thực hiện thao tác: Tab Members: thay đổi vai trò tài khoản người dùng (PUT /api/users/admin/:id/role).<br>4. Xác minh lời gọi API, trạng thái bảng/modal, thông báo và DOM. |
| 7 | **Dữ liệu để kiểm thử** | workflow='members_change_role'; PUT /api/users/admin/105/role {role:'CHEF'}; branch='xss_unicode' (Dữ liệu đầu vào/phản hồi chứa tiếng Việt có dấu dài 500+ ký tự và chuỗi '<img src=x onerror=alert(1)>') |
| 8 | **Kết quả mong đợi** | Trong luồng 'Tab Members: thay đổi vai trò tài khoản người dùng (PUT /api/users/admin/:id/role)': chuỗi Unicode hiển thị đúng dấu không vỡ ô bảng/modal; mọi payload HTML/script/URL độc hại bị escape thành văn bản thuần hoặc bị chặn bởi isSupportedRecipeVideoUrl/getSafeMediaUrl, tuyệt đối không thực thi JavaScript. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu AdminDashboardPage.jsx, AdminDashboardNav.jsx, AdminMembersPanel.jsx, AdminRevenueMetrics.jsx, modals/*. |

### 150. UI-ADMIN-0150 — Admin [Điều hướng Bàn phím (Tab/Enter/Escape) & Khung nhìn Mobile 360x800] — Tab Members: thay đổi vai trò tài khoản người dùng (PUT /api/users/admin/:id/role) [UI-ADMIN-0150]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 150 |
| 2 | **ID/Mã kiểm thử** | UI-ADMIN-0150 |
| 3 | **Tên kiểm thử** | Admin [Điều hướng Bàn phím (Tab/Enter/Escape) & Khung nhìn Mobile 360x800] — Tab Members: thay đổi vai trò tài khoản người dùng (PUT /api/users/admin/:id/role) [UI-ADMIN-0150] |
| 4 | **Mô tả kiểm thử** | Kiểm thử nghiệp vụ quản trị ở nhánh [Điều hướng Bàn phím (Tab/Enter/Escape) & Khung nhìn Mobile 360x800]: Tab Members: thay đổi vai trò tài khoản người dùng (PUT /api/users/admin/:id/role). |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Admin API qua Gateway hoặc mock phân trang PagedResult; kiểm thử chặt quyền ADMIN vs MEMBER/CHEF/Guest. |
| 6 | **Các bước thực hiện** | 1. Đăng nhập tài khoản ADMIN và mở /admin.<br>2. Thiết lập điều kiện nhánh: Viewport 360x800 kết hợp thao tác thuần bàn phím (Tab, Shift+Tab, Enter, Escape).<br>3. Thực hiện thao tác: Tab Members: thay đổi vai trò tài khoản người dùng (PUT /api/users/admin/:id/role).<br>4. Xác minh lời gọi API, trạng thái bảng/modal, thông báo và DOM. |
| 7 | **Dữ liệu để kiểm thử** | workflow='members_change_role'; PUT /api/users/admin/105/role {role:'CHEF'}; branch='kbd_mobile' (Viewport 360x800 kết hợp thao tác thuần bàn phím (Tab, Shift+Tab, Enter, Escape)) |
| 8 | **Kết quả mong đợi** | Thực hiện 'Tab Members: thay đổi vai trò tài khoản người dùng (PUT /api/users/admin/:id/role)' ở viewport 360x800 và bằng bàn phím: thanh tab và bảng nằm trong vùng cuộn ngang có kiểm soát không làm vỡ trang, modal (nếu mở) bẫy focus đúng chuẩn và nhấn Escape đóng/trả focus về nút kích hoạt. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu AdminDashboardPage.jsx, AdminDashboardNav.jsx, AdminMembersPanel.jsx, AdminRevenueMetrics.jsx, modals/*. |

### 151. UI-ADMIN-0151 — Admin [Kịch bản chuẩn (Happy Path 200/201)] — Tab Members: khởi tạo tài khoản Resident Chef mới (POST /api/users/admin/chefs) [UI-ADMIN-0151]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 151 |
| 2 | **ID/Mã kiểm thử** | UI-ADMIN-0151 |
| 3 | **Tên kiểm thử** | Admin [Kịch bản chuẩn (Happy Path 200/201)] — Tab Members: khởi tạo tài khoản Resident Chef mới (POST /api/users/admin/chefs) [UI-ADMIN-0151] |
| 4 | **Mô tả kiểm thử** | Kiểm thử nghiệp vụ quản trị ở nhánh [Kịch bản chuẩn (Happy Path 200/201)]: Tab Members: khởi tạo tài khoản Resident Chef mới (POST /api/users/admin/chefs). |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Admin API qua Gateway hoặc mock phân trang PagedResult; kiểm thử chặt quyền ADMIN vs MEMBER/CHEF/Guest. |
| 6 | **Các bước thực hiện** | 1. Đăng nhập tài khoản ADMIN và mở /admin.<br>2. Thiết lập điều kiện nhánh: API trả 200/201 đúng contract.<br>3. Thực hiện thao tác: Tab Members: khởi tạo tài khoản Resident Chef mới (POST /api/users/admin/chefs).<br>4. Xác minh lời gọi API, trạng thái bảng/modal, thông báo và DOM. |
| 7 | **Dữ liệu để kiểm thử** | workflow='members_create_chef'; POST /api/users/admin/chefs {fullName, username, email, password}; branch='happy' (API trả 200/201 đúng contract) |
| 8 | **Kết quả mong đợi** | Tạo tài khoản role='CHEF' thành công (201), reset form tạo Chef và thêm bản ghi vào danh sách thành viên. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu AdminDashboardPage.jsx, AdminDashboardNav.jsx, AdminMembersPanel.jsx, AdminRevenueMetrics.jsx, modals/*. |

### 152. UI-ADMIN-0152 — Admin [Phục hồi lỗi Server 500 / Timeout mạng] — Tab Members: khởi tạo tài khoản Resident Chef mới (POST /api/users/admin/chefs) [UI-ADMIN-0152]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 152 |
| 2 | **ID/Mã kiểm thử** | UI-ADMIN-0152 |
| 3 | **Tên kiểm thử** | Admin [Phục hồi lỗi Server 500 / Timeout mạng] — Tab Members: khởi tạo tài khoản Resident Chef mới (POST /api/users/admin/chefs) [UI-ADMIN-0152] |
| 4 | **Mô tả kiểm thử** | Kiểm thử nghiệp vụ quản trị ở nhánh [Phục hồi lỗi Server 500 / Timeout mạng]: Tab Members: khởi tạo tài khoản Resident Chef mới (POST /api/users/admin/chefs). |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Admin API qua Gateway hoặc mock phân trang PagedResult; kiểm thử chặt quyền ADMIN vs MEMBER/CHEF/Guest. |
| 6 | **Các bước thực hiện** | 1. Đăng nhập tài khoản ADMIN và mở /admin.<br>2. Thiết lập điều kiện nhánh: Mock API mục tiêu trả HTTP 500 hoặc ECONNABORTED timeout.<br>3. Thực hiện thao tác: Tab Members: khởi tạo tài khoản Resident Chef mới (POST /api/users/admin/chefs).<br>4. Xác minh lời gọi API, trạng thái bảng/modal, thông báo và DOM. |
| 7 | **Dữ liệu để kiểm thử** | workflow='members_create_chef'; POST /api/users/admin/chefs {fullName, username, email, password}; branch='err500' (Mock API mục tiêu trả HTTP 500 hoặc ECONNABORTED timeout) |
| 8 | **Kết quả mong đợi** | Khi API của bước 'Tab Members: khởi tạo tài khoản Resident Chef mới (POST /api/users/admin/chefs)' gặp lỗi 500/timeout: tắt trạng thái loading/submitting, KHÔNG cập nhật giả hay làm hỏng dữ liệu bảng hiện tại, hiển thị thông báo lỗi thân thiện (role='alert' hoặc AdminTableState kèm nút Retry) và giữ nguyên dữ liệu form để Admin thử lại. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu AdminDashboardPage.jsx, AdminDashboardNav.jsx, AdminMembersPanel.jsx, AdminRevenueMetrics.jsx, modals/*. |

### 153. UI-ADMIN-0153 — Admin [Hết hạn phiên 401 (Silent Refresh) & Chặn mất quyền 403] — Tab Members: khởi tạo tài khoản Resident Chef mới (POST /api/users/admin/chefs) [UI-ADMIN-0153]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 153 |
| 2 | **ID/Mã kiểm thử** | UI-ADMIN-0153 |
| 3 | **Tên kiểm thử** | Admin [Hết hạn phiên 401 (Silent Refresh) & Chặn mất quyền 403] — Tab Members: khởi tạo tài khoản Resident Chef mới (POST /api/users/admin/chefs) [UI-ADMIN-0153] |
| 4 | **Mô tả kiểm thử** | Kiểm thử nghiệp vụ quản trị ở nhánh [Hết hạn phiên 401 (Silent Refresh) & Chặn mất quyền 403]: Tab Members: khởi tạo tài khoản Resident Chef mới (POST /api/users/admin/chefs). |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Admin API qua Gateway hoặc mock phân trang PagedResult; kiểm thử chặt quyền ADMIN vs MEMBER/CHEF/Guest. |
| 6 | **Các bước thực hiện** | 1. Đăng nhập tài khoản ADMIN và mở /admin.<br>2. Thiết lập điều kiện nhánh: Mock API trả 401 lần 1 rồi refresh thất bại / hoặc trả 403 Forbidden khi tài khoản bị thu hồi quyền ADMIN.<br>3. Thực hiện thao tác: Tab Members: khởi tạo tài khoản Resident Chef mới (POST /api/users/admin/chefs).<br>4. Xác minh lời gọi API, trạng thái bảng/modal, thông báo và DOM. |
| 7 | **Dữ liệu để kiểm thử** | workflow='members_create_chef'; POST /api/users/admin/chefs {fullName, username, email, password}; branch='auth401_403' (Mock API trả 401 lần 1 rồi refresh thất bại / hoặc trả 403 Forbidden khi tài khoản bị thu hồi quyền ADMIN) |
| 8 | **Kết quả mong đợi** | Khi gọi API cho 'Tab Members: khởi tạo tài khoản Resident Chef mới (POST /api/users/admin/chefs)' gặp 401: interceptor chỉ thử POST /api/auth/refresh-token đúng 1 lần; nếu refresh thất bại hoặc nhận 403 Forbidden, hủy thao tác quản trị an toàn, xóa token hết hạn và yêu cầu xác thực lại mà không rò rỉ dữ liệu Admin. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu AdminDashboardPage.jsx, AdminDashboardNav.jsx, AdminMembersPanel.jsx, AdminRevenueMetrics.jsx, modals/*. |

### 154. UI-ADMIN-0154 — Admin [Biên dữ liệu Unicode dài & Chống XSS (<script> / javascript:)] — Tab Members: khởi tạo tài khoản Resident Chef mới (POST /api/users/admin/chefs) [UI-ADMIN-0154]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 154 |
| 2 | **ID/Mã kiểm thử** | UI-ADMIN-0154 |
| 3 | **Tên kiểm thử** | Admin [Biên dữ liệu Unicode dài & Chống XSS (<script> / javascript:)] — Tab Members: khởi tạo tài khoản Resident Chef mới (POST /api/users/admin/chefs) [UI-ADMIN-0154] |
| 4 | **Mô tả kiểm thử** | Kiểm thử nghiệp vụ quản trị ở nhánh [Biên dữ liệu Unicode dài & Chống XSS (<script> / javascript:)]: Tab Members: khởi tạo tài khoản Resident Chef mới (POST /api/users/admin/chefs). |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Admin API qua Gateway hoặc mock phân trang PagedResult; kiểm thử chặt quyền ADMIN vs MEMBER/CHEF/Guest. |
| 6 | **Các bước thực hiện** | 1. Đăng nhập tài khoản ADMIN và mở /admin.<br>2. Thiết lập điều kiện nhánh: Dữ liệu đầu vào/phản hồi chứa tiếng Việt có dấu dài 500+ ký tự và chuỗi '<img src=x onerror=alert(1)>'.<br>3. Thực hiện thao tác: Tab Members: khởi tạo tài khoản Resident Chef mới (POST /api/users/admin/chefs).<br>4. Xác minh lời gọi API, trạng thái bảng/modal, thông báo và DOM. |
| 7 | **Dữ liệu để kiểm thử** | workflow='members_create_chef'; POST /api/users/admin/chefs {fullName, username, email, password}; branch='xss_unicode' (Dữ liệu đầu vào/phản hồi chứa tiếng Việt có dấu dài 500+ ký tự và chuỗi '<img src=x onerror=alert(1)>') |
| 8 | **Kết quả mong đợi** | Trong luồng 'Tab Members: khởi tạo tài khoản Resident Chef mới (POST /api/users/admin/chefs)': chuỗi Unicode hiển thị đúng dấu không vỡ ô bảng/modal; mọi payload HTML/script/URL độc hại bị escape thành văn bản thuần hoặc bị chặn bởi isSupportedRecipeVideoUrl/getSafeMediaUrl, tuyệt đối không thực thi JavaScript. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu AdminDashboardPage.jsx, AdminDashboardNav.jsx, AdminMembersPanel.jsx, AdminRevenueMetrics.jsx, modals/*. |

### 155. UI-ADMIN-0155 — Admin [Điều hướng Bàn phím (Tab/Enter/Escape) & Khung nhìn Mobile 360x800] — Tab Members: khởi tạo tài khoản Resident Chef mới (POST /api/users/admin/chefs) [UI-ADMIN-0155]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 155 |
| 2 | **ID/Mã kiểm thử** | UI-ADMIN-0155 |
| 3 | **Tên kiểm thử** | Admin [Điều hướng Bàn phím (Tab/Enter/Escape) & Khung nhìn Mobile 360x800] — Tab Members: khởi tạo tài khoản Resident Chef mới (POST /api/users/admin/chefs) [UI-ADMIN-0155] |
| 4 | **Mô tả kiểm thử** | Kiểm thử nghiệp vụ quản trị ở nhánh [Điều hướng Bàn phím (Tab/Enter/Escape) & Khung nhìn Mobile 360x800]: Tab Members: khởi tạo tài khoản Resident Chef mới (POST /api/users/admin/chefs). |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Admin API qua Gateway hoặc mock phân trang PagedResult; kiểm thử chặt quyền ADMIN vs MEMBER/CHEF/Guest. |
| 6 | **Các bước thực hiện** | 1. Đăng nhập tài khoản ADMIN và mở /admin.<br>2. Thiết lập điều kiện nhánh: Viewport 360x800 kết hợp thao tác thuần bàn phím (Tab, Shift+Tab, Enter, Escape).<br>3. Thực hiện thao tác: Tab Members: khởi tạo tài khoản Resident Chef mới (POST /api/users/admin/chefs).<br>4. Xác minh lời gọi API, trạng thái bảng/modal, thông báo và DOM. |
| 7 | **Dữ liệu để kiểm thử** | workflow='members_create_chef'; POST /api/users/admin/chefs {fullName, username, email, password}; branch='kbd_mobile' (Viewport 360x800 kết hợp thao tác thuần bàn phím (Tab, Shift+Tab, Enter, Escape)) |
| 8 | **Kết quả mong đợi** | Thực hiện 'Tab Members: khởi tạo tài khoản Resident Chef mới (POST /api/users/admin/chefs)' ở viewport 360x800 và bằng bàn phím: thanh tab và bảng nằm trong vùng cuộn ngang có kiểm soát không làm vỡ trang, modal (nếu mở) bẫy focus đúng chuẩn và nhấn Escape đóng/trả focus về nút kích hoạt. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu AdminDashboardPage.jsx, AdminDashboardNav.jsx, AdminMembersPanel.jsx, AdminRevenueMetrics.jsx, modals/*. |

### 156. UI-ADMIN-0156 — Admin [Kịch bản chuẩn (Happy Path 200/201)] — Điều khiển phân trang AdminPagination: chuyển trang Next/Prev/số trang và đổi pageSize (10/20/50) [UI-ADMIN-0156]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 156 |
| 2 | **ID/Mã kiểm thử** | UI-ADMIN-0156 |
| 3 | **Tên kiểm thử** | Admin [Kịch bản chuẩn (Happy Path 200/201)] — Điều khiển phân trang AdminPagination: chuyển trang Next/Prev/số trang và đổi pageSize (10/20/50) [UI-ADMIN-0156] |
| 4 | **Mô tả kiểm thử** | Kiểm thử nghiệp vụ quản trị ở nhánh [Kịch bản chuẩn (Happy Path 200/201)]: Điều khiển phân trang AdminPagination: chuyển trang Next/Prev/số trang và đổi pageSize (10/20/50). |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Admin API qua Gateway hoặc mock phân trang PagedResult; kiểm thử chặt quyền ADMIN vs MEMBER/CHEF/Guest. |
| 6 | **Các bước thực hiện** | 1. Đăng nhập tài khoản ADMIN và mở /admin.<br>2. Thiết lập điều kiện nhánh: API trả 200/201 đúng contract.<br>3. Thực hiện thao tác: Điều khiển phân trang AdminPagination: chuyển trang Next/Prev/số trang và đổi pageSize (10/20/50).<br>4. Xác minh lời gọi API, trạng thái bảng/modal, thông báo và DOM. |
| 7 | **Dữ liệu để kiểm thử** | workflow='pagination_controls'; Đổi page 1 -> 2 và pageSize 10 -> 20 trên bảng dữ liệu; branch='happy' (API trả 200/201 đúng contract) |
| 8 | **Kết quả mong đợi** | Gọi lại API với đúng query page & pageSize; AdminPagination cập nhật totalPages và khóa nút Previous/Next ở biên. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu AdminDashboardPage.jsx, AdminDashboardNav.jsx, AdminMembersPanel.jsx, AdminRevenueMetrics.jsx, modals/*. |

### 157. UI-ADMIN-0157 — Admin [Phục hồi lỗi Server 500 / Timeout mạng] — Điều khiển phân trang AdminPagination: chuyển trang Next/Prev/số trang và đổi pageSize (10/20/50) [UI-ADMIN-0157]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 157 |
| 2 | **ID/Mã kiểm thử** | UI-ADMIN-0157 |
| 3 | **Tên kiểm thử** | Admin [Phục hồi lỗi Server 500 / Timeout mạng] — Điều khiển phân trang AdminPagination: chuyển trang Next/Prev/số trang và đổi pageSize (10/20/50) [UI-ADMIN-0157] |
| 4 | **Mô tả kiểm thử** | Kiểm thử nghiệp vụ quản trị ở nhánh [Phục hồi lỗi Server 500 / Timeout mạng]: Điều khiển phân trang AdminPagination: chuyển trang Next/Prev/số trang và đổi pageSize (10/20/50). |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Admin API qua Gateway hoặc mock phân trang PagedResult; kiểm thử chặt quyền ADMIN vs MEMBER/CHEF/Guest. |
| 6 | **Các bước thực hiện** | 1. Đăng nhập tài khoản ADMIN và mở /admin.<br>2. Thiết lập điều kiện nhánh: Mock API mục tiêu trả HTTP 500 hoặc ECONNABORTED timeout.<br>3. Thực hiện thao tác: Điều khiển phân trang AdminPagination: chuyển trang Next/Prev/số trang và đổi pageSize (10/20/50).<br>4. Xác minh lời gọi API, trạng thái bảng/modal, thông báo và DOM. |
| 7 | **Dữ liệu để kiểm thử** | workflow='pagination_controls'; Đổi page 1 -> 2 và pageSize 10 -> 20 trên bảng dữ liệu; branch='err500' (Mock API mục tiêu trả HTTP 500 hoặc ECONNABORTED timeout) |
| 8 | **Kết quả mong đợi** | Khi API của bước 'Điều khiển phân trang AdminPagination: chuyển trang Next/Prev/số trang và đổi pageSize (10/20/50)' gặp lỗi 500/timeout: tắt trạng thái loading/submitting, KHÔNG cập nhật giả hay làm hỏng dữ liệu bảng hiện tại, hiển thị thông báo lỗi thân thiện (role='alert' hoặc AdminTableState kèm nút Retry) và giữ nguyên dữ liệu form để Admin thử lại. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu AdminDashboardPage.jsx, AdminDashboardNav.jsx, AdminMembersPanel.jsx, AdminRevenueMetrics.jsx, modals/*. |

### 158. UI-ADMIN-0158 — Admin [Hết hạn phiên 401 (Silent Refresh) & Chặn mất quyền 403] — Điều khiển phân trang AdminPagination: chuyển trang Next/Prev/số trang và đổi pageSize (10/20/50) [UI-ADMIN-0158]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 158 |
| 2 | **ID/Mã kiểm thử** | UI-ADMIN-0158 |
| 3 | **Tên kiểm thử** | Admin [Hết hạn phiên 401 (Silent Refresh) & Chặn mất quyền 403] — Điều khiển phân trang AdminPagination: chuyển trang Next/Prev/số trang và đổi pageSize (10/20/50) [UI-ADMIN-0158] |
| 4 | **Mô tả kiểm thử** | Kiểm thử nghiệp vụ quản trị ở nhánh [Hết hạn phiên 401 (Silent Refresh) & Chặn mất quyền 403]: Điều khiển phân trang AdminPagination: chuyển trang Next/Prev/số trang và đổi pageSize (10/20/50). |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Admin API qua Gateway hoặc mock phân trang PagedResult; kiểm thử chặt quyền ADMIN vs MEMBER/CHEF/Guest. |
| 6 | **Các bước thực hiện** | 1. Đăng nhập tài khoản ADMIN và mở /admin.<br>2. Thiết lập điều kiện nhánh: Mock API trả 401 lần 1 rồi refresh thất bại / hoặc trả 403 Forbidden khi tài khoản bị thu hồi quyền ADMIN.<br>3. Thực hiện thao tác: Điều khiển phân trang AdminPagination: chuyển trang Next/Prev/số trang và đổi pageSize (10/20/50).<br>4. Xác minh lời gọi API, trạng thái bảng/modal, thông báo và DOM. |
| 7 | **Dữ liệu để kiểm thử** | workflow='pagination_controls'; Đổi page 1 -> 2 và pageSize 10 -> 20 trên bảng dữ liệu; branch='auth401_403' (Mock API trả 401 lần 1 rồi refresh thất bại / hoặc trả 403 Forbidden khi tài khoản bị thu hồi quyền ADMIN) |
| 8 | **Kết quả mong đợi** | Khi gọi API cho 'Điều khiển phân trang AdminPagination: chuyển trang Next/Prev/số trang và đổi pageSize (10/20/50)' gặp 401: interceptor chỉ thử POST /api/auth/refresh-token đúng 1 lần; nếu refresh thất bại hoặc nhận 403 Forbidden, hủy thao tác quản trị an toàn, xóa token hết hạn và yêu cầu xác thực lại mà không rò rỉ dữ liệu Admin. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu AdminDashboardPage.jsx, AdminDashboardNav.jsx, AdminMembersPanel.jsx, AdminRevenueMetrics.jsx, modals/*. |

### 159. UI-ADMIN-0159 — Admin [Biên dữ liệu Unicode dài & Chống XSS (<script> / javascript:)] — Điều khiển phân trang AdminPagination: chuyển trang Next/Prev/số trang và đổi pageSize (10/20/50) [UI-ADMIN-0159]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 159 |
| 2 | **ID/Mã kiểm thử** | UI-ADMIN-0159 |
| 3 | **Tên kiểm thử** | Admin [Biên dữ liệu Unicode dài & Chống XSS (<script> / javascript:)] — Điều khiển phân trang AdminPagination: chuyển trang Next/Prev/số trang và đổi pageSize (10/20/50) [UI-ADMIN-0159] |
| 4 | **Mô tả kiểm thử** | Kiểm thử nghiệp vụ quản trị ở nhánh [Biên dữ liệu Unicode dài & Chống XSS (<script> / javascript:)]: Điều khiển phân trang AdminPagination: chuyển trang Next/Prev/số trang và đổi pageSize (10/20/50). |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Admin API qua Gateway hoặc mock phân trang PagedResult; kiểm thử chặt quyền ADMIN vs MEMBER/CHEF/Guest. |
| 6 | **Các bước thực hiện** | 1. Đăng nhập tài khoản ADMIN và mở /admin.<br>2. Thiết lập điều kiện nhánh: Dữ liệu đầu vào/phản hồi chứa tiếng Việt có dấu dài 500+ ký tự và chuỗi '<img src=x onerror=alert(1)>'.<br>3. Thực hiện thao tác: Điều khiển phân trang AdminPagination: chuyển trang Next/Prev/số trang và đổi pageSize (10/20/50).<br>4. Xác minh lời gọi API, trạng thái bảng/modal, thông báo và DOM. |
| 7 | **Dữ liệu để kiểm thử** | workflow='pagination_controls'; Đổi page 1 -> 2 và pageSize 10 -> 20 trên bảng dữ liệu; branch='xss_unicode' (Dữ liệu đầu vào/phản hồi chứa tiếng Việt có dấu dài 500+ ký tự và chuỗi '<img src=x onerror=alert(1)>') |
| 8 | **Kết quả mong đợi** | Trong luồng 'Điều khiển phân trang AdminPagination: chuyển trang Next/Prev/số trang và đổi pageSize (10/20/50)': chuỗi Unicode hiển thị đúng dấu không vỡ ô bảng/modal; mọi payload HTML/script/URL độc hại bị escape thành văn bản thuần hoặc bị chặn bởi isSupportedRecipeVideoUrl/getSafeMediaUrl, tuyệt đối không thực thi JavaScript. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu AdminDashboardPage.jsx, AdminDashboardNav.jsx, AdminMembersPanel.jsx, AdminRevenueMetrics.jsx, modals/*. |

### 160. UI-ADMIN-0160 — Admin [Điều hướng Bàn phím (Tab/Enter/Escape) & Khung nhìn Mobile 360x800] — Điều khiển phân trang AdminPagination: chuyển trang Next/Prev/số trang và đổi pageSize (10/20/50) [UI-ADMIN-0160]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 160 |
| 2 | **ID/Mã kiểm thử** | UI-ADMIN-0160 |
| 3 | **Tên kiểm thử** | Admin [Điều hướng Bàn phím (Tab/Enter/Escape) & Khung nhìn Mobile 360x800] — Điều khiển phân trang AdminPagination: chuyển trang Next/Prev/số trang và đổi pageSize (10/20/50) [UI-ADMIN-0160] |
| 4 | **Mô tả kiểm thử** | Kiểm thử nghiệp vụ quản trị ở nhánh [Điều hướng Bàn phím (Tab/Enter/Escape) & Khung nhìn Mobile 360x800]: Điều khiển phân trang AdminPagination: chuyển trang Next/Prev/số trang và đổi pageSize (10/20/50). |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Admin API qua Gateway hoặc mock phân trang PagedResult; kiểm thử chặt quyền ADMIN vs MEMBER/CHEF/Guest. |
| 6 | **Các bước thực hiện** | 1. Đăng nhập tài khoản ADMIN và mở /admin.<br>2. Thiết lập điều kiện nhánh: Viewport 360x800 kết hợp thao tác thuần bàn phím (Tab, Shift+Tab, Enter, Escape).<br>3. Thực hiện thao tác: Điều khiển phân trang AdminPagination: chuyển trang Next/Prev/số trang và đổi pageSize (10/20/50).<br>4. Xác minh lời gọi API, trạng thái bảng/modal, thông báo và DOM. |
| 7 | **Dữ liệu để kiểm thử** | workflow='pagination_controls'; Đổi page 1 -> 2 và pageSize 10 -> 20 trên bảng dữ liệu; branch='kbd_mobile' (Viewport 360x800 kết hợp thao tác thuần bàn phím (Tab, Shift+Tab, Enter, Escape)) |
| 8 | **Kết quả mong đợi** | Thực hiện 'Điều khiển phân trang AdminPagination: chuyển trang Next/Prev/số trang và đổi pageSize (10/20/50)' ở viewport 360x800 và bằng bàn phím: thanh tab và bảng nằm trong vùng cuộn ngang có kiểm soát không làm vỡ trang, modal (nếu mở) bẫy focus đúng chuẩn và nhấn Escape đóng/trả focus về nút kích hoạt. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu AdminDashboardPage.jsx, AdminDashboardNav.jsx, AdminMembersPanel.jsx, AdminRevenueMetrics.jsx, modals/*. |

### 161. UI-ADMIN-0161 — Admin [Kịch bản chuẩn (Happy Path 200/201)] — Chống race condition (listRequestIdRef) khi chuyển trang hoặc đổi tab liên tiếp tốc độ cao [UI-ADMIN-0161]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 161 |
| 2 | **ID/Mã kiểm thử** | UI-ADMIN-0161 |
| 3 | **Tên kiểm thử** | Admin [Kịch bản chuẩn (Happy Path 200/201)] — Chống race condition (listRequestIdRef) khi chuyển trang hoặc đổi tab liên tiếp tốc độ cao [UI-ADMIN-0161] |
| 4 | **Mô tả kiểm thử** | Kiểm thử nghiệp vụ quản trị ở nhánh [Kịch bản chuẩn (Happy Path 200/201)]: Chống race condition (listRequestIdRef) khi chuyển trang hoặc đổi tab liên tiếp tốc độ cao. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Admin API qua Gateway hoặc mock phân trang PagedResult; kiểm thử chặt quyền ADMIN vs MEMBER/CHEF/Guest. |
| 6 | **Các bước thực hiện** | 1. Đăng nhập tài khoản ADMIN và mở /admin.<br>2. Thiết lập điều kiện nhánh: API trả 200/201 đúng contract.<br>3. Thực hiện thao tác: Chống race condition (listRequestIdRef) khi chuyển trang hoặc đổi tab liên tiếp tốc độ cao.<br>4. Xác minh lời gọi API, trạng thái bảng/modal, thông báo và DOM. |
| 7 | **Dữ liệu để kiểm thử** | workflow='pagination_race_guard'; Bấm trang 1 -> 2 (trễ 1500ms) -> 3 (trễ 100ms); branch='happy' (API trả 200/201 đúng contract) |
| 8 | **Kết quả mong đợi** | Phản hồi trễ của trang 2 bị loại bỏ nhờ requestId !== listRequestIdRef.current; bảng giữ đúng dữ liệu trang 3. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu AdminDashboardPage.jsx, AdminDashboardNav.jsx, AdminMembersPanel.jsx, AdminRevenueMetrics.jsx, modals/*. |

### 162. UI-ADMIN-0162 — Admin [Phục hồi lỗi Server 500 / Timeout mạng] — Chống race condition (listRequestIdRef) khi chuyển trang hoặc đổi tab liên tiếp tốc độ cao [UI-ADMIN-0162]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 162 |
| 2 | **ID/Mã kiểm thử** | UI-ADMIN-0162 |
| 3 | **Tên kiểm thử** | Admin [Phục hồi lỗi Server 500 / Timeout mạng] — Chống race condition (listRequestIdRef) khi chuyển trang hoặc đổi tab liên tiếp tốc độ cao [UI-ADMIN-0162] |
| 4 | **Mô tả kiểm thử** | Kiểm thử nghiệp vụ quản trị ở nhánh [Phục hồi lỗi Server 500 / Timeout mạng]: Chống race condition (listRequestIdRef) khi chuyển trang hoặc đổi tab liên tiếp tốc độ cao. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Admin API qua Gateway hoặc mock phân trang PagedResult; kiểm thử chặt quyền ADMIN vs MEMBER/CHEF/Guest. |
| 6 | **Các bước thực hiện** | 1. Đăng nhập tài khoản ADMIN và mở /admin.<br>2. Thiết lập điều kiện nhánh: Mock API mục tiêu trả HTTP 500 hoặc ECONNABORTED timeout.<br>3. Thực hiện thao tác: Chống race condition (listRequestIdRef) khi chuyển trang hoặc đổi tab liên tiếp tốc độ cao.<br>4. Xác minh lời gọi API, trạng thái bảng/modal, thông báo và DOM. |
| 7 | **Dữ liệu để kiểm thử** | workflow='pagination_race_guard'; Bấm trang 1 -> 2 (trễ 1500ms) -> 3 (trễ 100ms); branch='err500' (Mock API mục tiêu trả HTTP 500 hoặc ECONNABORTED timeout) |
| 8 | **Kết quả mong đợi** | Khi API của bước 'Chống race condition (listRequestIdRef) khi chuyển trang hoặc đổi tab liên tiếp tốc độ cao' gặp lỗi 500/timeout: tắt trạng thái loading/submitting, KHÔNG cập nhật giả hay làm hỏng dữ liệu bảng hiện tại, hiển thị thông báo lỗi thân thiện (role='alert' hoặc AdminTableState kèm nút Retry) và giữ nguyên dữ liệu form để Admin thử lại. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu AdminDashboardPage.jsx, AdminDashboardNav.jsx, AdminMembersPanel.jsx, AdminRevenueMetrics.jsx, modals/*. |

### 163. UI-ADMIN-0163 — Admin [Hết hạn phiên 401 (Silent Refresh) & Chặn mất quyền 403] — Chống race condition (listRequestIdRef) khi chuyển trang hoặc đổi tab liên tiếp tốc độ cao [UI-ADMIN-0163]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 163 |
| 2 | **ID/Mã kiểm thử** | UI-ADMIN-0163 |
| 3 | **Tên kiểm thử** | Admin [Hết hạn phiên 401 (Silent Refresh) & Chặn mất quyền 403] — Chống race condition (listRequestIdRef) khi chuyển trang hoặc đổi tab liên tiếp tốc độ cao [UI-ADMIN-0163] |
| 4 | **Mô tả kiểm thử** | Kiểm thử nghiệp vụ quản trị ở nhánh [Hết hạn phiên 401 (Silent Refresh) & Chặn mất quyền 403]: Chống race condition (listRequestIdRef) khi chuyển trang hoặc đổi tab liên tiếp tốc độ cao. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Admin API qua Gateway hoặc mock phân trang PagedResult; kiểm thử chặt quyền ADMIN vs MEMBER/CHEF/Guest. |
| 6 | **Các bước thực hiện** | 1. Đăng nhập tài khoản ADMIN và mở /admin.<br>2. Thiết lập điều kiện nhánh: Mock API trả 401 lần 1 rồi refresh thất bại / hoặc trả 403 Forbidden khi tài khoản bị thu hồi quyền ADMIN.<br>3. Thực hiện thao tác: Chống race condition (listRequestIdRef) khi chuyển trang hoặc đổi tab liên tiếp tốc độ cao.<br>4. Xác minh lời gọi API, trạng thái bảng/modal, thông báo và DOM. |
| 7 | **Dữ liệu để kiểm thử** | workflow='pagination_race_guard'; Bấm trang 1 -> 2 (trễ 1500ms) -> 3 (trễ 100ms); branch='auth401_403' (Mock API trả 401 lần 1 rồi refresh thất bại / hoặc trả 403 Forbidden khi tài khoản bị thu hồi quyền ADMIN) |
| 8 | **Kết quả mong đợi** | Khi gọi API cho 'Chống race condition (listRequestIdRef) khi chuyển trang hoặc đổi tab liên tiếp tốc độ cao' gặp 401: interceptor chỉ thử POST /api/auth/refresh-token đúng 1 lần; nếu refresh thất bại hoặc nhận 403 Forbidden, hủy thao tác quản trị an toàn, xóa token hết hạn và yêu cầu xác thực lại mà không rò rỉ dữ liệu Admin. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu AdminDashboardPage.jsx, AdminDashboardNav.jsx, AdminMembersPanel.jsx, AdminRevenueMetrics.jsx, modals/*. |

### 164. UI-ADMIN-0164 — Admin [Biên dữ liệu Unicode dài & Chống XSS (<script> / javascript:)] — Chống race condition (listRequestIdRef) khi chuyển trang hoặc đổi tab liên tiếp tốc độ cao [UI-ADMIN-0164]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 164 |
| 2 | **ID/Mã kiểm thử** | UI-ADMIN-0164 |
| 3 | **Tên kiểm thử** | Admin [Biên dữ liệu Unicode dài & Chống XSS (<script> / javascript:)] — Chống race condition (listRequestIdRef) khi chuyển trang hoặc đổi tab liên tiếp tốc độ cao [UI-ADMIN-0164] |
| 4 | **Mô tả kiểm thử** | Kiểm thử nghiệp vụ quản trị ở nhánh [Biên dữ liệu Unicode dài & Chống XSS (<script> / javascript:)]: Chống race condition (listRequestIdRef) khi chuyển trang hoặc đổi tab liên tiếp tốc độ cao. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Admin API qua Gateway hoặc mock phân trang PagedResult; kiểm thử chặt quyền ADMIN vs MEMBER/CHEF/Guest. |
| 6 | **Các bước thực hiện** | 1. Đăng nhập tài khoản ADMIN và mở /admin.<br>2. Thiết lập điều kiện nhánh: Dữ liệu đầu vào/phản hồi chứa tiếng Việt có dấu dài 500+ ký tự và chuỗi '<img src=x onerror=alert(1)>'.<br>3. Thực hiện thao tác: Chống race condition (listRequestIdRef) khi chuyển trang hoặc đổi tab liên tiếp tốc độ cao.<br>4. Xác minh lời gọi API, trạng thái bảng/modal, thông báo và DOM. |
| 7 | **Dữ liệu để kiểm thử** | workflow='pagination_race_guard'; Bấm trang 1 -> 2 (trễ 1500ms) -> 3 (trễ 100ms); branch='xss_unicode' (Dữ liệu đầu vào/phản hồi chứa tiếng Việt có dấu dài 500+ ký tự và chuỗi '<img src=x onerror=alert(1)>') |
| 8 | **Kết quả mong đợi** | Trong luồng 'Chống race condition (listRequestIdRef) khi chuyển trang hoặc đổi tab liên tiếp tốc độ cao': chuỗi Unicode hiển thị đúng dấu không vỡ ô bảng/modal; mọi payload HTML/script/URL độc hại bị escape thành văn bản thuần hoặc bị chặn bởi isSupportedRecipeVideoUrl/getSafeMediaUrl, tuyệt đối không thực thi JavaScript. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu AdminDashboardPage.jsx, AdminDashboardNav.jsx, AdminMembersPanel.jsx, AdminRevenueMetrics.jsx, modals/*. |

### 165. UI-ADMIN-0165 — Admin [Điều hướng Bàn phím (Tab/Enter/Escape) & Khung nhìn Mobile 360x800] — Chống race condition (listRequestIdRef) khi chuyển trang hoặc đổi tab liên tiếp tốc độ cao [UI-ADMIN-0165]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 165 |
| 2 | **ID/Mã kiểm thử** | UI-ADMIN-0165 |
| 3 | **Tên kiểm thử** | Admin [Điều hướng Bàn phím (Tab/Enter/Escape) & Khung nhìn Mobile 360x800] — Chống race condition (listRequestIdRef) khi chuyển trang hoặc đổi tab liên tiếp tốc độ cao [UI-ADMIN-0165] |
| 4 | **Mô tả kiểm thử** | Kiểm thử nghiệp vụ quản trị ở nhánh [Điều hướng Bàn phím (Tab/Enter/Escape) & Khung nhìn Mobile 360x800]: Chống race condition (listRequestIdRef) khi chuyển trang hoặc đổi tab liên tiếp tốc độ cao. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Admin API qua Gateway hoặc mock phân trang PagedResult; kiểm thử chặt quyền ADMIN vs MEMBER/CHEF/Guest. |
| 6 | **Các bước thực hiện** | 1. Đăng nhập tài khoản ADMIN và mở /admin.<br>2. Thiết lập điều kiện nhánh: Viewport 360x800 kết hợp thao tác thuần bàn phím (Tab, Shift+Tab, Enter, Escape).<br>3. Thực hiện thao tác: Chống race condition (listRequestIdRef) khi chuyển trang hoặc đổi tab liên tiếp tốc độ cao.<br>4. Xác minh lời gọi API, trạng thái bảng/modal, thông báo và DOM. |
| 7 | **Dữ liệu để kiểm thử** | workflow='pagination_race_guard'; Bấm trang 1 -> 2 (trễ 1500ms) -> 3 (trễ 100ms); branch='kbd_mobile' (Viewport 360x800 kết hợp thao tác thuần bàn phím (Tab, Shift+Tab, Enter, Escape)) |
| 8 | **Kết quả mong đợi** | Thực hiện 'Chống race condition (listRequestIdRef) khi chuyển trang hoặc đổi tab liên tiếp tốc độ cao' ở viewport 360x800 và bằng bàn phím: thanh tab và bảng nằm trong vùng cuộn ngang có kiểm soát không làm vỡ trang, modal (nếu mở) bẫy focus đúng chuẩn và nhấn Escape đóng/trả focus về nút kích hoạt. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu AdminDashboardPage.jsx, AdminDashboardNav.jsx, AdminMembersPanel.jsx, AdminRevenueMetrics.jsx, modals/*. |

### 166. UI-ADMIN-0166 — Admin [Kịch bản chuẩn (Happy Path 200/201)] — Tab Notifications: kiểm tra push-status và phát thông báo Broadcast tới nhóm đối tượng mục tiêu [UI-ADMIN-0166]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 166 |
| 2 | **ID/Mã kiểm thử** | UI-ADMIN-0166 |
| 3 | **Tên kiểm thử** | Admin [Kịch bản chuẩn (Happy Path 200/201)] — Tab Notifications: kiểm tra push-status và phát thông báo Broadcast tới nhóm đối tượng mục tiêu [UI-ADMIN-0166] |
| 4 | **Mô tả kiểm thử** | Kiểm thử nghiệp vụ quản trị ở nhánh [Kịch bản chuẩn (Happy Path 200/201)]: Tab Notifications: kiểm tra push-status và phát thông báo Broadcast tới nhóm đối tượng mục tiêu. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Admin API qua Gateway hoặc mock phân trang PagedResult; kiểm thử chặt quyền ADMIN vs MEMBER/CHEF/Guest. |
| 6 | **Các bước thực hiện** | 1. Đăng nhập tài khoản ADMIN và mở /admin.<br>2. Thiết lập điều kiện nhánh: API trả 200/201 đúng contract.<br>3. Thực hiện thao tác: Tab Notifications: kiểm tra push-status và phát thông báo Broadcast tới nhóm đối tượng mục tiêu.<br>4. Xác minh lời gọi API, trạng thái bảng/modal, thông báo và DOM. |
| 7 | **Dữ liệu để kiểm thử** | workflow='notif_broadcast'; GET /notifications/admin/push-status + POST /notifications/admin/broadcast; branch='happy' (API trả 200/201 đúng contract) |
| 8 | **Kết quả mong đợi** | Hiển thị trạng thái cấu hình FCM rõ ràng; gửi Broadcast thành công và báo số lượng người nhận được tạo. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu AdminDashboardPage.jsx, AdminDashboardNav.jsx, AdminMembersPanel.jsx, AdminRevenueMetrics.jsx, modals/*. |

### 167. UI-ADMIN-0167 — Admin [Phục hồi lỗi Server 500 / Timeout mạng] — Tab Notifications: kiểm tra push-status và phát thông báo Broadcast tới nhóm đối tượng mục tiêu [UI-ADMIN-0167]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 167 |
| 2 | **ID/Mã kiểm thử** | UI-ADMIN-0167 |
| 3 | **Tên kiểm thử** | Admin [Phục hồi lỗi Server 500 / Timeout mạng] — Tab Notifications: kiểm tra push-status và phát thông báo Broadcast tới nhóm đối tượng mục tiêu [UI-ADMIN-0167] |
| 4 | **Mô tả kiểm thử** | Kiểm thử nghiệp vụ quản trị ở nhánh [Phục hồi lỗi Server 500 / Timeout mạng]: Tab Notifications: kiểm tra push-status và phát thông báo Broadcast tới nhóm đối tượng mục tiêu. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Admin API qua Gateway hoặc mock phân trang PagedResult; kiểm thử chặt quyền ADMIN vs MEMBER/CHEF/Guest. |
| 6 | **Các bước thực hiện** | 1. Đăng nhập tài khoản ADMIN và mở /admin.<br>2. Thiết lập điều kiện nhánh: Mock API mục tiêu trả HTTP 500 hoặc ECONNABORTED timeout.<br>3. Thực hiện thao tác: Tab Notifications: kiểm tra push-status và phát thông báo Broadcast tới nhóm đối tượng mục tiêu.<br>4. Xác minh lời gọi API, trạng thái bảng/modal, thông báo và DOM. |
| 7 | **Dữ liệu để kiểm thử** | workflow='notif_broadcast'; GET /notifications/admin/push-status + POST /notifications/admin/broadcast; branch='err500' (Mock API mục tiêu trả HTTP 500 hoặc ECONNABORTED timeout) |
| 8 | **Kết quả mong đợi** | Khi API của bước 'Tab Notifications: kiểm tra push-status và phát thông báo Broadcast tới nhóm đối tượng mục tiêu' gặp lỗi 500/timeout: tắt trạng thái loading/submitting, KHÔNG cập nhật giả hay làm hỏng dữ liệu bảng hiện tại, hiển thị thông báo lỗi thân thiện (role='alert' hoặc AdminTableState kèm nút Retry) và giữ nguyên dữ liệu form để Admin thử lại. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu AdminDashboardPage.jsx, AdminDashboardNav.jsx, AdminMembersPanel.jsx, AdminRevenueMetrics.jsx, modals/*. |

### 168. UI-ADMIN-0168 — Admin [Hết hạn phiên 401 (Silent Refresh) & Chặn mất quyền 403] — Tab Notifications: kiểm tra push-status và phát thông báo Broadcast tới nhóm đối tượng mục tiêu [UI-ADMIN-0168]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 168 |
| 2 | **ID/Mã kiểm thử** | UI-ADMIN-0168 |
| 3 | **Tên kiểm thử** | Admin [Hết hạn phiên 401 (Silent Refresh) & Chặn mất quyền 403] — Tab Notifications: kiểm tra push-status và phát thông báo Broadcast tới nhóm đối tượng mục tiêu [UI-ADMIN-0168] |
| 4 | **Mô tả kiểm thử** | Kiểm thử nghiệp vụ quản trị ở nhánh [Hết hạn phiên 401 (Silent Refresh) & Chặn mất quyền 403]: Tab Notifications: kiểm tra push-status và phát thông báo Broadcast tới nhóm đối tượng mục tiêu. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Admin API qua Gateway hoặc mock phân trang PagedResult; kiểm thử chặt quyền ADMIN vs MEMBER/CHEF/Guest. |
| 6 | **Các bước thực hiện** | 1. Đăng nhập tài khoản ADMIN và mở /admin.<br>2. Thiết lập điều kiện nhánh: Mock API trả 401 lần 1 rồi refresh thất bại / hoặc trả 403 Forbidden khi tài khoản bị thu hồi quyền ADMIN.<br>3. Thực hiện thao tác: Tab Notifications: kiểm tra push-status và phát thông báo Broadcast tới nhóm đối tượng mục tiêu.<br>4. Xác minh lời gọi API, trạng thái bảng/modal, thông báo và DOM. |
| 7 | **Dữ liệu để kiểm thử** | workflow='notif_broadcast'; GET /notifications/admin/push-status + POST /notifications/admin/broadcast; branch='auth401_403' (Mock API trả 401 lần 1 rồi refresh thất bại / hoặc trả 403 Forbidden khi tài khoản bị thu hồi quyền ADMIN) |
| 8 | **Kết quả mong đợi** | Khi gọi API cho 'Tab Notifications: kiểm tra push-status và phát thông báo Broadcast tới nhóm đối tượng mục tiêu' gặp 401: interceptor chỉ thử POST /api/auth/refresh-token đúng 1 lần; nếu refresh thất bại hoặc nhận 403 Forbidden, hủy thao tác quản trị an toàn, xóa token hết hạn và yêu cầu xác thực lại mà không rò rỉ dữ liệu Admin. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu AdminDashboardPage.jsx, AdminDashboardNav.jsx, AdminMembersPanel.jsx, AdminRevenueMetrics.jsx, modals/*. |

### 169. UI-ADMIN-0169 — Admin [Biên dữ liệu Unicode dài & Chống XSS (<script> / javascript:)] — Tab Notifications: kiểm tra push-status và phát thông báo Broadcast tới nhóm đối tượng mục tiêu [UI-ADMIN-0169]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 169 |
| 2 | **ID/Mã kiểm thử** | UI-ADMIN-0169 |
| 3 | **Tên kiểm thử** | Admin [Biên dữ liệu Unicode dài & Chống XSS (<script> / javascript:)] — Tab Notifications: kiểm tra push-status và phát thông báo Broadcast tới nhóm đối tượng mục tiêu [UI-ADMIN-0169] |
| 4 | **Mô tả kiểm thử** | Kiểm thử nghiệp vụ quản trị ở nhánh [Biên dữ liệu Unicode dài & Chống XSS (<script> / javascript:)]: Tab Notifications: kiểm tra push-status và phát thông báo Broadcast tới nhóm đối tượng mục tiêu. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Admin API qua Gateway hoặc mock phân trang PagedResult; kiểm thử chặt quyền ADMIN vs MEMBER/CHEF/Guest. |
| 6 | **Các bước thực hiện** | 1. Đăng nhập tài khoản ADMIN và mở /admin.<br>2. Thiết lập điều kiện nhánh: Dữ liệu đầu vào/phản hồi chứa tiếng Việt có dấu dài 500+ ký tự và chuỗi '<img src=x onerror=alert(1)>'.<br>3. Thực hiện thao tác: Tab Notifications: kiểm tra push-status và phát thông báo Broadcast tới nhóm đối tượng mục tiêu.<br>4. Xác minh lời gọi API, trạng thái bảng/modal, thông báo và DOM. |
| 7 | **Dữ liệu để kiểm thử** | workflow='notif_broadcast'; GET /notifications/admin/push-status + POST /notifications/admin/broadcast; branch='xss_unicode' (Dữ liệu đầu vào/phản hồi chứa tiếng Việt có dấu dài 500+ ký tự và chuỗi '<img src=x onerror=alert(1)>') |
| 8 | **Kết quả mong đợi** | Trong luồng 'Tab Notifications: kiểm tra push-status và phát thông báo Broadcast tới nhóm đối tượng mục tiêu': chuỗi Unicode hiển thị đúng dấu không vỡ ô bảng/modal; mọi payload HTML/script/URL độc hại bị escape thành văn bản thuần hoặc bị chặn bởi isSupportedRecipeVideoUrl/getSafeMediaUrl, tuyệt đối không thực thi JavaScript. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu AdminDashboardPage.jsx, AdminDashboardNav.jsx, AdminMembersPanel.jsx, AdminRevenueMetrics.jsx, modals/*. |

### 170. UI-ADMIN-0170 — Admin [Điều hướng Bàn phím (Tab/Enter/Escape) & Khung nhìn Mobile 360x800] — Tab Notifications: kiểm tra push-status và phát thông báo Broadcast tới nhóm đối tượng mục tiêu [UI-ADMIN-0170]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 170 |
| 2 | **ID/Mã kiểm thử** | UI-ADMIN-0170 |
| 3 | **Tên kiểm thử** | Admin [Điều hướng Bàn phím (Tab/Enter/Escape) & Khung nhìn Mobile 360x800] — Tab Notifications: kiểm tra push-status và phát thông báo Broadcast tới nhóm đối tượng mục tiêu [UI-ADMIN-0170] |
| 4 | **Mô tả kiểm thử** | Kiểm thử nghiệp vụ quản trị ở nhánh [Điều hướng Bàn phím (Tab/Enter/Escape) & Khung nhìn Mobile 360x800]: Tab Notifications: kiểm tra push-status và phát thông báo Broadcast tới nhóm đối tượng mục tiêu. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Admin API qua Gateway hoặc mock phân trang PagedResult; kiểm thử chặt quyền ADMIN vs MEMBER/CHEF/Guest. |
| 6 | **Các bước thực hiện** | 1. Đăng nhập tài khoản ADMIN và mở /admin.<br>2. Thiết lập điều kiện nhánh: Viewport 360x800 kết hợp thao tác thuần bàn phím (Tab, Shift+Tab, Enter, Escape).<br>3. Thực hiện thao tác: Tab Notifications: kiểm tra push-status và phát thông báo Broadcast tới nhóm đối tượng mục tiêu.<br>4. Xác minh lời gọi API, trạng thái bảng/modal, thông báo và DOM. |
| 7 | **Dữ liệu để kiểm thử** | workflow='notif_broadcast'; GET /notifications/admin/push-status + POST /notifications/admin/broadcast; branch='kbd_mobile' (Viewport 360x800 kết hợp thao tác thuần bàn phím (Tab, Shift+Tab, Enter, Escape)) |
| 8 | **Kết quả mong đợi** | Thực hiện 'Tab Notifications: kiểm tra push-status và phát thông báo Broadcast tới nhóm đối tượng mục tiêu' ở viewport 360x800 và bằng bàn phím: thanh tab và bảng nằm trong vùng cuộn ngang có kiểm soát không làm vỡ trang, modal (nếu mở) bẫy focus đúng chuẩn và nhấn Escape đóng/trả focus về nút kích hoạt. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu AdminDashboardPage.jsx, AdminDashboardNav.jsx, AdminMembersPanel.jsx, AdminRevenueMetrics.jsx, modals/*. |

### 171. UI-ADMIN-0171 — Admin [Kịch bản chuẩn (Happy Path 200/201)] — Tab Notifications: tạo lịch gửi thông báo định kỳ mới trong AdminRecurringSchedulesSection [UI-ADMIN-0171]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 171 |
| 2 | **ID/Mã kiểm thử** | UI-ADMIN-0171 |
| 3 | **Tên kiểm thử** | Admin [Kịch bản chuẩn (Happy Path 200/201)] — Tab Notifications: tạo lịch gửi thông báo định kỳ mới trong AdminRecurringSchedulesSection [UI-ADMIN-0171] |
| 4 | **Mô tả kiểm thử** | Kiểm thử nghiệp vụ quản trị ở nhánh [Kịch bản chuẩn (Happy Path 200/201)]: Tab Notifications: tạo lịch gửi thông báo định kỳ mới trong AdminRecurringSchedulesSection. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Admin API qua Gateway hoặc mock phân trang PagedResult; kiểm thử chặt quyền ADMIN vs MEMBER/CHEF/Guest. |
| 6 | **Các bước thực hiện** | 1. Đăng nhập tài khoản ADMIN và mở /admin.<br>2. Thiết lập điều kiện nhánh: API trả 200/201 đúng contract.<br>3. Thực hiện thao tác: Tab Notifications: tạo lịch gửi thông báo định kỳ mới trong AdminRecurringSchedulesSection.<br>4. Xác minh lời gọi API, trạng thái bảng/modal, thông báo và DOM. |
| 7 | **Dữ liệu để kiểm thử** | workflow='notif_schedule_create'; POST /api/notifications/admin/schedules {title, message, cronOrCadence, audience}; branch='happy' (API trả 200/201 đúng contract) |
| 8 | **Kết quả mong đợi** | Lịch định kỳ mới được lưu thành công (201) và xuất hiện ngay trong bảng quản lý lịch. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu AdminDashboardPage.jsx, AdminDashboardNav.jsx, AdminMembersPanel.jsx, AdminRevenueMetrics.jsx, modals/*. |

### 172. UI-ADMIN-0172 — Admin [Phục hồi lỗi Server 500 / Timeout mạng] — Tab Notifications: tạo lịch gửi thông báo định kỳ mới trong AdminRecurringSchedulesSection [UI-ADMIN-0172]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 172 |
| 2 | **ID/Mã kiểm thử** | UI-ADMIN-0172 |
| 3 | **Tên kiểm thử** | Admin [Phục hồi lỗi Server 500 / Timeout mạng] — Tab Notifications: tạo lịch gửi thông báo định kỳ mới trong AdminRecurringSchedulesSection [UI-ADMIN-0172] |
| 4 | **Mô tả kiểm thử** | Kiểm thử nghiệp vụ quản trị ở nhánh [Phục hồi lỗi Server 500 / Timeout mạng]: Tab Notifications: tạo lịch gửi thông báo định kỳ mới trong AdminRecurringSchedulesSection. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Admin API qua Gateway hoặc mock phân trang PagedResult; kiểm thử chặt quyền ADMIN vs MEMBER/CHEF/Guest. |
| 6 | **Các bước thực hiện** | 1. Đăng nhập tài khoản ADMIN và mở /admin.<br>2. Thiết lập điều kiện nhánh: Mock API mục tiêu trả HTTP 500 hoặc ECONNABORTED timeout.<br>3. Thực hiện thao tác: Tab Notifications: tạo lịch gửi thông báo định kỳ mới trong AdminRecurringSchedulesSection.<br>4. Xác minh lời gọi API, trạng thái bảng/modal, thông báo và DOM. |
| 7 | **Dữ liệu để kiểm thử** | workflow='notif_schedule_create'; POST /api/notifications/admin/schedules {title, message, cronOrCadence, audience}; branch='err500' (Mock API mục tiêu trả HTTP 500 hoặc ECONNABORTED timeout) |
| 8 | **Kết quả mong đợi** | Khi API của bước 'Tab Notifications: tạo lịch gửi thông báo định kỳ mới trong AdminRecurringSchedulesSection' gặp lỗi 500/timeout: tắt trạng thái loading/submitting, KHÔNG cập nhật giả hay làm hỏng dữ liệu bảng hiện tại, hiển thị thông báo lỗi thân thiện (role='alert' hoặc AdminTableState kèm nút Retry) và giữ nguyên dữ liệu form để Admin thử lại. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu AdminDashboardPage.jsx, AdminDashboardNav.jsx, AdminMembersPanel.jsx, AdminRevenueMetrics.jsx, modals/*. |

### 173. UI-ADMIN-0173 — Admin [Hết hạn phiên 401 (Silent Refresh) & Chặn mất quyền 403] — Tab Notifications: tạo lịch gửi thông báo định kỳ mới trong AdminRecurringSchedulesSection [UI-ADMIN-0173]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 173 |
| 2 | **ID/Mã kiểm thử** | UI-ADMIN-0173 |
| 3 | **Tên kiểm thử** | Admin [Hết hạn phiên 401 (Silent Refresh) & Chặn mất quyền 403] — Tab Notifications: tạo lịch gửi thông báo định kỳ mới trong AdminRecurringSchedulesSection [UI-ADMIN-0173] |
| 4 | **Mô tả kiểm thử** | Kiểm thử nghiệp vụ quản trị ở nhánh [Hết hạn phiên 401 (Silent Refresh) & Chặn mất quyền 403]: Tab Notifications: tạo lịch gửi thông báo định kỳ mới trong AdminRecurringSchedulesSection. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Admin API qua Gateway hoặc mock phân trang PagedResult; kiểm thử chặt quyền ADMIN vs MEMBER/CHEF/Guest. |
| 6 | **Các bước thực hiện** | 1. Đăng nhập tài khoản ADMIN và mở /admin.<br>2. Thiết lập điều kiện nhánh: Mock API trả 401 lần 1 rồi refresh thất bại / hoặc trả 403 Forbidden khi tài khoản bị thu hồi quyền ADMIN.<br>3. Thực hiện thao tác: Tab Notifications: tạo lịch gửi thông báo định kỳ mới trong AdminRecurringSchedulesSection.<br>4. Xác minh lời gọi API, trạng thái bảng/modal, thông báo và DOM. |
| 7 | **Dữ liệu để kiểm thử** | workflow='notif_schedule_create'; POST /api/notifications/admin/schedules {title, message, cronOrCadence, audience}; branch='auth401_403' (Mock API trả 401 lần 1 rồi refresh thất bại / hoặc trả 403 Forbidden khi tài khoản bị thu hồi quyền ADMIN) |
| 8 | **Kết quả mong đợi** | Khi gọi API cho 'Tab Notifications: tạo lịch gửi thông báo định kỳ mới trong AdminRecurringSchedulesSection' gặp 401: interceptor chỉ thử POST /api/auth/refresh-token đúng 1 lần; nếu refresh thất bại hoặc nhận 403 Forbidden, hủy thao tác quản trị an toàn, xóa token hết hạn và yêu cầu xác thực lại mà không rò rỉ dữ liệu Admin. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu AdminDashboardPage.jsx, AdminDashboardNav.jsx, AdminMembersPanel.jsx, AdminRevenueMetrics.jsx, modals/*. |

### 174. UI-ADMIN-0174 — Admin [Biên dữ liệu Unicode dài & Chống XSS (<script> / javascript:)] — Tab Notifications: tạo lịch gửi thông báo định kỳ mới trong AdminRecurringSchedulesSection [UI-ADMIN-0174]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 174 |
| 2 | **ID/Mã kiểm thử** | UI-ADMIN-0174 |
| 3 | **Tên kiểm thử** | Admin [Biên dữ liệu Unicode dài & Chống XSS (<script> / javascript:)] — Tab Notifications: tạo lịch gửi thông báo định kỳ mới trong AdminRecurringSchedulesSection [UI-ADMIN-0174] |
| 4 | **Mô tả kiểm thử** | Kiểm thử nghiệp vụ quản trị ở nhánh [Biên dữ liệu Unicode dài & Chống XSS (<script> / javascript:)]: Tab Notifications: tạo lịch gửi thông báo định kỳ mới trong AdminRecurringSchedulesSection. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Admin API qua Gateway hoặc mock phân trang PagedResult; kiểm thử chặt quyền ADMIN vs MEMBER/CHEF/Guest. |
| 6 | **Các bước thực hiện** | 1. Đăng nhập tài khoản ADMIN và mở /admin.<br>2. Thiết lập điều kiện nhánh: Dữ liệu đầu vào/phản hồi chứa tiếng Việt có dấu dài 500+ ký tự và chuỗi '<img src=x onerror=alert(1)>'.<br>3. Thực hiện thao tác: Tab Notifications: tạo lịch gửi thông báo định kỳ mới trong AdminRecurringSchedulesSection.<br>4. Xác minh lời gọi API, trạng thái bảng/modal, thông báo và DOM. |
| 7 | **Dữ liệu để kiểm thử** | workflow='notif_schedule_create'; POST /api/notifications/admin/schedules {title, message, cronOrCadence, audience}; branch='xss_unicode' (Dữ liệu đầu vào/phản hồi chứa tiếng Việt có dấu dài 500+ ký tự và chuỗi '<img src=x onerror=alert(1)>') |
| 8 | **Kết quả mong đợi** | Trong luồng 'Tab Notifications: tạo lịch gửi thông báo định kỳ mới trong AdminRecurringSchedulesSection': chuỗi Unicode hiển thị đúng dấu không vỡ ô bảng/modal; mọi payload HTML/script/URL độc hại bị escape thành văn bản thuần hoặc bị chặn bởi isSupportedRecipeVideoUrl/getSafeMediaUrl, tuyệt đối không thực thi JavaScript. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu AdminDashboardPage.jsx, AdminDashboardNav.jsx, AdminMembersPanel.jsx, AdminRevenueMetrics.jsx, modals/*. |

### 175. UI-ADMIN-0175 — Admin [Điều hướng Bàn phím (Tab/Enter/Escape) & Khung nhìn Mobile 360x800] — Tab Notifications: tạo lịch gửi thông báo định kỳ mới trong AdminRecurringSchedulesSection [UI-ADMIN-0175]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 175 |
| 2 | **ID/Mã kiểm thử** | UI-ADMIN-0175 |
| 3 | **Tên kiểm thử** | Admin [Điều hướng Bàn phím (Tab/Enter/Escape) & Khung nhìn Mobile 360x800] — Tab Notifications: tạo lịch gửi thông báo định kỳ mới trong AdminRecurringSchedulesSection [UI-ADMIN-0175] |
| 4 | **Mô tả kiểm thử** | Kiểm thử nghiệp vụ quản trị ở nhánh [Điều hướng Bàn phím (Tab/Enter/Escape) & Khung nhìn Mobile 360x800]: Tab Notifications: tạo lịch gửi thông báo định kỳ mới trong AdminRecurringSchedulesSection. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Admin API qua Gateway hoặc mock phân trang PagedResult; kiểm thử chặt quyền ADMIN vs MEMBER/CHEF/Guest. |
| 6 | **Các bước thực hiện** | 1. Đăng nhập tài khoản ADMIN và mở /admin.<br>2. Thiết lập điều kiện nhánh: Viewport 360x800 kết hợp thao tác thuần bàn phím (Tab, Shift+Tab, Enter, Escape).<br>3. Thực hiện thao tác: Tab Notifications: tạo lịch gửi thông báo định kỳ mới trong AdminRecurringSchedulesSection.<br>4. Xác minh lời gọi API, trạng thái bảng/modal, thông báo và DOM. |
| 7 | **Dữ liệu để kiểm thử** | workflow='notif_schedule_create'; POST /api/notifications/admin/schedules {title, message, cronOrCadence, audience}; branch='kbd_mobile' (Viewport 360x800 kết hợp thao tác thuần bàn phím (Tab, Shift+Tab, Enter, Escape)) |
| 8 | **Kết quả mong đợi** | Thực hiện 'Tab Notifications: tạo lịch gửi thông báo định kỳ mới trong AdminRecurringSchedulesSection' ở viewport 360x800 và bằng bàn phím: thanh tab và bảng nằm trong vùng cuộn ngang có kiểm soát không làm vỡ trang, modal (nếu mở) bẫy focus đúng chuẩn và nhấn Escape đóng/trả focus về nút kích hoạt. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu AdminDashboardPage.jsx, AdminDashboardNav.jsx, AdminMembersPanel.jsx, AdminRevenueMetrics.jsx, modals/*. |

### 176. UI-ADMIN-0176 — Admin [Kịch bản chuẩn (Happy Path 200/201)] — Tab Notifications: bật/tắt (PATCH), kích hoạt chạy ngay (POST run-now) và xóa lịch định kỳ [UI-ADMIN-0176]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 176 |
| 2 | **ID/Mã kiểm thử** | UI-ADMIN-0176 |
| 3 | **Tên kiểm thử** | Admin [Kịch bản chuẩn (Happy Path 200/201)] — Tab Notifications: bật/tắt (PATCH), kích hoạt chạy ngay (POST run-now) và xóa lịch định kỳ [UI-ADMIN-0176] |
| 4 | **Mô tả kiểm thử** | Kiểm thử nghiệp vụ quản trị ở nhánh [Kịch bản chuẩn (Happy Path 200/201)]: Tab Notifications: bật/tắt (PATCH), kích hoạt chạy ngay (POST run-now) và xóa lịch định kỳ. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Admin API qua Gateway hoặc mock phân trang PagedResult; kiểm thử chặt quyền ADMIN vs MEMBER/CHEF/Guest. |
| 6 | **Các bước thực hiện** | 1. Đăng nhập tài khoản ADMIN và mở /admin.<br>2. Thiết lập điều kiện nhánh: API trả 200/201 đúng contract.<br>3. Thực hiện thao tác: Tab Notifications: bật/tắt (PATCH), kích hoạt chạy ngay (POST run-now) và xóa lịch định kỳ.<br>4. Xác minh lời gọi API, trạng thái bảng/modal, thông báo và DOM. |
| 7 | **Dữ liệu để kiểm thử** | workflow='notif_schedule_manage'; PATCH toggle / POST run-now / DELETE /notifications/admin/schedules/:id; branch='happy' (API trả 200/201 đúng contract) |
| 8 | **Kết quả mong đợi** | Mỗi thao tác cập nhật đúng trạng thái enabled/lastRunAt hoặc gỡ lịch khỏi danh sách kèm thông báo xác nhận. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu AdminDashboardPage.jsx, AdminDashboardNav.jsx, AdminMembersPanel.jsx, AdminRevenueMetrics.jsx, modals/*. |

### 177. UI-ADMIN-0177 — Admin [Phục hồi lỗi Server 500 / Timeout mạng] — Tab Notifications: bật/tắt (PATCH), kích hoạt chạy ngay (POST run-now) và xóa lịch định kỳ [UI-ADMIN-0177]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 177 |
| 2 | **ID/Mã kiểm thử** | UI-ADMIN-0177 |
| 3 | **Tên kiểm thử** | Admin [Phục hồi lỗi Server 500 / Timeout mạng] — Tab Notifications: bật/tắt (PATCH), kích hoạt chạy ngay (POST run-now) và xóa lịch định kỳ [UI-ADMIN-0177] |
| 4 | **Mô tả kiểm thử** | Kiểm thử nghiệp vụ quản trị ở nhánh [Phục hồi lỗi Server 500 / Timeout mạng]: Tab Notifications: bật/tắt (PATCH), kích hoạt chạy ngay (POST run-now) và xóa lịch định kỳ. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Admin API qua Gateway hoặc mock phân trang PagedResult; kiểm thử chặt quyền ADMIN vs MEMBER/CHEF/Guest. |
| 6 | **Các bước thực hiện** | 1. Đăng nhập tài khoản ADMIN và mở /admin.<br>2. Thiết lập điều kiện nhánh: Mock API mục tiêu trả HTTP 500 hoặc ECONNABORTED timeout.<br>3. Thực hiện thao tác: Tab Notifications: bật/tắt (PATCH), kích hoạt chạy ngay (POST run-now) và xóa lịch định kỳ.<br>4. Xác minh lời gọi API, trạng thái bảng/modal, thông báo và DOM. |
| 7 | **Dữ liệu để kiểm thử** | workflow='notif_schedule_manage'; PATCH toggle / POST run-now / DELETE /notifications/admin/schedules/:id; branch='err500' (Mock API mục tiêu trả HTTP 500 hoặc ECONNABORTED timeout) |
| 8 | **Kết quả mong đợi** | Khi API của bước 'Tab Notifications: bật/tắt (PATCH), kích hoạt chạy ngay (POST run-now) và xóa lịch định kỳ' gặp lỗi 500/timeout: tắt trạng thái loading/submitting, KHÔNG cập nhật giả hay làm hỏng dữ liệu bảng hiện tại, hiển thị thông báo lỗi thân thiện (role='alert' hoặc AdminTableState kèm nút Retry) và giữ nguyên dữ liệu form để Admin thử lại. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu AdminDashboardPage.jsx, AdminDashboardNav.jsx, AdminMembersPanel.jsx, AdminRevenueMetrics.jsx, modals/*. |

### 178. UI-ADMIN-0178 — Admin [Hết hạn phiên 401 (Silent Refresh) & Chặn mất quyền 403] — Tab Notifications: bật/tắt (PATCH), kích hoạt chạy ngay (POST run-now) và xóa lịch định kỳ [UI-ADMIN-0178]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 178 |
| 2 | **ID/Mã kiểm thử** | UI-ADMIN-0178 |
| 3 | **Tên kiểm thử** | Admin [Hết hạn phiên 401 (Silent Refresh) & Chặn mất quyền 403] — Tab Notifications: bật/tắt (PATCH), kích hoạt chạy ngay (POST run-now) và xóa lịch định kỳ [UI-ADMIN-0178] |
| 4 | **Mô tả kiểm thử** | Kiểm thử nghiệp vụ quản trị ở nhánh [Hết hạn phiên 401 (Silent Refresh) & Chặn mất quyền 403]: Tab Notifications: bật/tắt (PATCH), kích hoạt chạy ngay (POST run-now) và xóa lịch định kỳ. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Admin API qua Gateway hoặc mock phân trang PagedResult; kiểm thử chặt quyền ADMIN vs MEMBER/CHEF/Guest. |
| 6 | **Các bước thực hiện** | 1. Đăng nhập tài khoản ADMIN và mở /admin.<br>2. Thiết lập điều kiện nhánh: Mock API trả 401 lần 1 rồi refresh thất bại / hoặc trả 403 Forbidden khi tài khoản bị thu hồi quyền ADMIN.<br>3. Thực hiện thao tác: Tab Notifications: bật/tắt (PATCH), kích hoạt chạy ngay (POST run-now) và xóa lịch định kỳ.<br>4. Xác minh lời gọi API, trạng thái bảng/modal, thông báo và DOM. |
| 7 | **Dữ liệu để kiểm thử** | workflow='notif_schedule_manage'; PATCH toggle / POST run-now / DELETE /notifications/admin/schedules/:id; branch='auth401_403' (Mock API trả 401 lần 1 rồi refresh thất bại / hoặc trả 403 Forbidden khi tài khoản bị thu hồi quyền ADMIN) |
| 8 | **Kết quả mong đợi** | Khi gọi API cho 'Tab Notifications: bật/tắt (PATCH), kích hoạt chạy ngay (POST run-now) và xóa lịch định kỳ' gặp 401: interceptor chỉ thử POST /api/auth/refresh-token đúng 1 lần; nếu refresh thất bại hoặc nhận 403 Forbidden, hủy thao tác quản trị an toàn, xóa token hết hạn và yêu cầu xác thực lại mà không rò rỉ dữ liệu Admin. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu AdminDashboardPage.jsx, AdminDashboardNav.jsx, AdminMembersPanel.jsx, AdminRevenueMetrics.jsx, modals/*. |

### 179. UI-ADMIN-0179 — Admin [Biên dữ liệu Unicode dài & Chống XSS (<script> / javascript:)] — Tab Notifications: bật/tắt (PATCH), kích hoạt chạy ngay (POST run-now) và xóa lịch định kỳ [UI-ADMIN-0179]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 179 |
| 2 | **ID/Mã kiểm thử** | UI-ADMIN-0179 |
| 3 | **Tên kiểm thử** | Admin [Biên dữ liệu Unicode dài & Chống XSS (<script> / javascript:)] — Tab Notifications: bật/tắt (PATCH), kích hoạt chạy ngay (POST run-now) và xóa lịch định kỳ [UI-ADMIN-0179] |
| 4 | **Mô tả kiểm thử** | Kiểm thử nghiệp vụ quản trị ở nhánh [Biên dữ liệu Unicode dài & Chống XSS (<script> / javascript:)]: Tab Notifications: bật/tắt (PATCH), kích hoạt chạy ngay (POST run-now) và xóa lịch định kỳ. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Admin API qua Gateway hoặc mock phân trang PagedResult; kiểm thử chặt quyền ADMIN vs MEMBER/CHEF/Guest. |
| 6 | **Các bước thực hiện** | 1. Đăng nhập tài khoản ADMIN và mở /admin.<br>2. Thiết lập điều kiện nhánh: Dữ liệu đầu vào/phản hồi chứa tiếng Việt có dấu dài 500+ ký tự và chuỗi '<img src=x onerror=alert(1)>'.<br>3. Thực hiện thao tác: Tab Notifications: bật/tắt (PATCH), kích hoạt chạy ngay (POST run-now) và xóa lịch định kỳ.<br>4. Xác minh lời gọi API, trạng thái bảng/modal, thông báo và DOM. |
| 7 | **Dữ liệu để kiểm thử** | workflow='notif_schedule_manage'; PATCH toggle / POST run-now / DELETE /notifications/admin/schedules/:id; branch='xss_unicode' (Dữ liệu đầu vào/phản hồi chứa tiếng Việt có dấu dài 500+ ký tự và chuỗi '<img src=x onerror=alert(1)>') |
| 8 | **Kết quả mong đợi** | Trong luồng 'Tab Notifications: bật/tắt (PATCH), kích hoạt chạy ngay (POST run-now) và xóa lịch định kỳ': chuỗi Unicode hiển thị đúng dấu không vỡ ô bảng/modal; mọi payload HTML/script/URL độc hại bị escape thành văn bản thuần hoặc bị chặn bởi isSupportedRecipeVideoUrl/getSafeMediaUrl, tuyệt đối không thực thi JavaScript. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu AdminDashboardPage.jsx, AdminDashboardNav.jsx, AdminMembersPanel.jsx, AdminRevenueMetrics.jsx, modals/*. |

### 180. UI-ADMIN-0180 — Admin [Điều hướng Bàn phím (Tab/Enter/Escape) & Khung nhìn Mobile 360x800] — Tab Notifications: bật/tắt (PATCH), kích hoạt chạy ngay (POST run-now) và xóa lịch định kỳ [UI-ADMIN-0180]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 180 |
| 2 | **ID/Mã kiểm thử** | UI-ADMIN-0180 |
| 3 | **Tên kiểm thử** | Admin [Điều hướng Bàn phím (Tab/Enter/Escape) & Khung nhìn Mobile 360x800] — Tab Notifications: bật/tắt (PATCH), kích hoạt chạy ngay (POST run-now) và xóa lịch định kỳ [UI-ADMIN-0180] |
| 4 | **Mô tả kiểm thử** | Kiểm thử nghiệp vụ quản trị ở nhánh [Điều hướng Bàn phím (Tab/Enter/Escape) & Khung nhìn Mobile 360x800]: Tab Notifications: bật/tắt (PATCH), kích hoạt chạy ngay (POST run-now) và xóa lịch định kỳ. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite kết nối Admin API qua Gateway hoặc mock phân trang PagedResult; kiểm thử chặt quyền ADMIN vs MEMBER/CHEF/Guest. |
| 6 | **Các bước thực hiện** | 1. Đăng nhập tài khoản ADMIN và mở /admin.<br>2. Thiết lập điều kiện nhánh: Viewport 360x800 kết hợp thao tác thuần bàn phím (Tab, Shift+Tab, Enter, Escape).<br>3. Thực hiện thao tác: Tab Notifications: bật/tắt (PATCH), kích hoạt chạy ngay (POST run-now) và xóa lịch định kỳ.<br>4. Xác minh lời gọi API, trạng thái bảng/modal, thông báo và DOM. |
| 7 | **Dữ liệu để kiểm thử** | workflow='notif_schedule_manage'; PATCH toggle / POST run-now / DELETE /notifications/admin/schedules/:id; branch='kbd_mobile' (Viewport 360x800 kết hợp thao tác thuần bàn phím (Tab, Shift+Tab, Enter, Escape)) |
| 8 | **Kết quả mong đợi** | Thực hiện 'Tab Notifications: bật/tắt (PATCH), kích hoạt chạy ngay (POST run-now) và xóa lịch định kỳ' ở viewport 360x800 và bằng bàn phím: thanh tab và bảng nằm trong vùng cuộn ngang có kiểm soát không làm vỡ trang, modal (nếu mở) bẫy focus đúng chuẩn và nhấn Escape đóng/trả focus về nút kích hoạt. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu AdminDashboardPage.jsx, AdminDashboardNav.jsx, AdminMembersPanel.jsx, AdminRevenueMetrics.jsx, modals/*. |
