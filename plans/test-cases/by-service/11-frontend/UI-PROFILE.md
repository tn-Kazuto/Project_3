# UI-PROFILE — Trang hồ sơ `/profile`, studio cá nhân `/my-recipes` & `/chef`

- **Service / Ứng dụng:** `11-frontend` — React 18 + Vite SPA (`frontend/src/`)
- **Phạm vi trang & thành phần:** `ProfilePage` (subscription progress, edit profile, change password, renew modal + `Idempotency-Key`), `MyRecipesPage` (CRUD recipe/tip, upload media, `loadRequestIdRef`)
- **Mã nguồn đối chiếu:** `frontend/src/pages/member/ProfilePage.jsx`, `frontend/src/pages/member/MyRecipesPage.jsx`, `frontend/src/components/common/ProtectedRoute.jsx`
- **Fixture chuẩn:** Ngưỡng màu gói hội viên (`>30` xanh, `<=30` vàng, `<=7` đỏ, `0` hết hạn); retry gia hạn giữ nguyên `Idempotency-Key`; phân quyền `/chef` (`CHEF,ADMIN`) vs `/my-recipes` (`MEMBER,CHEF,ADMIN`).
- **Tổng số test case:** **180** (`Critical`: 120 · `Major`: 50 · `Minor`: 10)
- **Trạng thái thực thi:** Tất cả `Untested` — giữ trống `Kết quả thực tế`, `Người thực hiện`, `Ngày thực hiện` cho đến khi QA thực thi trên bản build mục tiêu.

## Danh sách nhanh

| STT | ID/Mã kiểm thử | Tên kiểm thử | Mức độ ưu tiên | Đánh giá |
|---:|---|---|---|---|
| 1 | `UI-PROFILE-0001` | /profile [Tài khoản MEMBER · Desktop 1280px] — Tải hồ sơ thành công (GET /api/users/profile) với gói ANNUAL còn 180 ngày [UI-PROFILE-0001] | Critical | Untested |
| 2 | `UI-PROFILE-0002` | /profile [Tài khoản MEMBER sau F5 Hydrate (/auth/me)] — Tải hồ sơ thành công (GET /api/users/profile) với gói ANNUAL còn 180 ngày [UI-PROFILE-0002] | Critical | Untested |
| 3 | `UI-PROFILE-0003` | /profile [Tài khoản CHEF · Desktop 1280px] — Tải hồ sơ thành công (GET /api/users/profile) với gói ANNUAL còn 180 ngày [UI-PROFILE-0003] | Critical | Untested |
| 4 | `UI-PROFILE-0004` | /profile [Tài khoản ADMIN · Desktop 1280px] — Tải hồ sơ thành công (GET /api/users/profile) với gói ANNUAL còn 180 ngày [UI-PROFILE-0004] | Critical | Untested |
| 5 | `UI-PROFILE-0005` | /profile [Tài khoản MEMBER · Mobile 360x800] — Tải hồ sơ thành công (GET /api/users/profile) với gói ANNUAL còn 180 ngày [UI-PROFILE-0005] | Critical | Untested |
| 6 | `UI-PROFILE-0006` | /profile [Tài khoản MEMBER · Desktop 1280px] — Màu thanh tiến độ gói thành viên ở ngưỡng vàng (8 <= daysRemaining <= 30) [UI-PROFILE-0006] | Major | Untested |
| 7 | `UI-PROFILE-0007` | /profile [Tài khoản MEMBER sau F5 Hydrate (/auth/me)] — Màu thanh tiến độ gói thành viên ở ngưỡng vàng (8 <= daysRemaining <= 30) [UI-PROFILE-0007] | Major | Untested |
| 8 | `UI-PROFILE-0008` | /profile [Tài khoản CHEF · Desktop 1280px] — Màu thanh tiến độ gói thành viên ở ngưỡng vàng (8 <= daysRemaining <= 30) [UI-PROFILE-0008] | Major | Untested |
| 9 | `UI-PROFILE-0009` | /profile [Tài khoản ADMIN · Desktop 1280px] — Màu thanh tiến độ gói thành viên ở ngưỡng vàng (8 <= daysRemaining <= 30) [UI-PROFILE-0009] | Major | Untested |
| 10 | `UI-PROFILE-0010` | /profile [Tài khoản MEMBER · Mobile 360x800] — Màu thanh tiến độ gói thành viên ở ngưỡng vàng (8 <= daysRemaining <= 30) [UI-PROFILE-0010] | Major | Untested |
| 11 | `UI-PROFILE-0011` | /profile [Tài khoản MEMBER · Desktop 1280px] — Màu thanh tiến độ gói thành viên ở ngưỡng đỏ (1 <= daysRemaining <= 7) [UI-PROFILE-0011] | Major | Untested |
| 12 | `UI-PROFILE-0012` | /profile [Tài khoản MEMBER sau F5 Hydrate (/auth/me)] — Màu thanh tiến độ gói thành viên ở ngưỡng đỏ (1 <= daysRemaining <= 7) [UI-PROFILE-0012] | Major | Untested |
| 13 | `UI-PROFILE-0013` | /profile [Tài khoản CHEF · Desktop 1280px] — Màu thanh tiến độ gói thành viên ở ngưỡng đỏ (1 <= daysRemaining <= 7) [UI-PROFILE-0013] | Major | Untested |
| 14 | `UI-PROFILE-0014` | /profile [Tài khoản ADMIN · Desktop 1280px] — Màu thanh tiến độ gói thành viên ở ngưỡng đỏ (1 <= daysRemaining <= 7) [UI-PROFILE-0014] | Major | Untested |
| 15 | `UI-PROFILE-0015` | /profile [Tài khoản MEMBER · Mobile 360x800] — Màu thanh tiến độ gói thành viên ở ngưỡng đỏ (1 <= daysRemaining <= 7) [UI-PROFILE-0015] | Major | Untested |
| 16 | `UI-PROFILE-0016` | /profile [Tài khoản MEMBER · Desktop 1280px] — Gói thành viên đã hết hạn (daysRemaining = 0, subscriptionEndDate trong quá khứ) [UI-PROFILE-0016] | Critical | Untested |
| 17 | `UI-PROFILE-0017` | /profile [Tài khoản MEMBER sau F5 Hydrate (/auth/me)] — Gói thành viên đã hết hạn (daysRemaining = 0, subscriptionEndDate trong quá khứ) [UI-PROFILE-0017] | Critical | Untested |
| 18 | `UI-PROFILE-0018` | /profile [Tài khoản CHEF · Desktop 1280px] — Gói thành viên đã hết hạn (daysRemaining = 0, subscriptionEndDate trong quá khứ) [UI-PROFILE-0018] | Critical | Untested |
| 19 | `UI-PROFILE-0019` | /profile [Tài khoản ADMIN · Desktop 1280px] — Gói thành viên đã hết hạn (daysRemaining = 0, subscriptionEndDate trong quá khứ) [UI-PROFILE-0019] | Critical | Untested |
| 20 | `UI-PROFILE-0020` | /profile [Tài khoản MEMBER · Mobile 360x800] — Gói thành viên đã hết hạn (daysRemaining = 0, subscriptionEndDate trong quá khứ) [UI-PROFILE-0020] | Critical | Untested |
| 21 | `UI-PROFILE-0021` | /profile [Tài khoản MEMBER · Desktop 1280px] — Hiển thị gói MONTHLY ('Monthly Pass', '$10 / mo') và trường hợp chưa có gói ('Standard Member', '—') [UI-PROFILE-0021] | Major | Untested |
| 22 | `UI-PROFILE-0022` | /profile [Tài khoản MEMBER sau F5 Hydrate (/auth/me)] — Hiển thị gói MONTHLY ('Monthly Pass', '$10 / mo') và trường hợp chưa có gói ('Standard Member', '—') [UI-PROFILE-0022] | Major | Untested |
| 23 | `UI-PROFILE-0023` | /profile [Tài khoản CHEF · Desktop 1280px] — Hiển thị gói MONTHLY ('Monthly Pass', '$10 / mo') và trường hợp chưa có gói ('Standard Member', '—') [UI-PROFILE-0023] | Major | Untested |
| 24 | `UI-PROFILE-0024` | /profile [Tài khoản ADMIN · Desktop 1280px] — Hiển thị gói MONTHLY ('Monthly Pass', '$10 / mo') và trường hợp chưa có gói ('Standard Member', '—') [UI-PROFILE-0024] | Major | Untested |
| 25 | `UI-PROFILE-0025` | /profile [Tài khoản MEMBER · Mobile 360x800] — Hiển thị gói MONTHLY ('Monthly Pass', '$10 / mo') và trường hợp chưa có gói ('Standard Member', '—') [UI-PROFILE-0025] | Major | Untested |
| 26 | `UI-PROFILE-0026` | /profile [Tài khoản MEMBER · Desktop 1280px] — Lỗi tải GET /api/users/profile (500/Network Error) hiển thị thông báo thân thiện [UI-PROFILE-0026] | Critical | Untested |
| 27 | `UI-PROFILE-0027` | /profile [Tài khoản MEMBER sau F5 Hydrate (/auth/me)] — Lỗi tải GET /api/users/profile (500/Network Error) hiển thị thông báo thân thiện [UI-PROFILE-0027] | Critical | Untested |
| 28 | `UI-PROFILE-0028` | /profile [Tài khoản CHEF · Desktop 1280px] — Lỗi tải GET /api/users/profile (500/Network Error) hiển thị thông báo thân thiện [UI-PROFILE-0028] | Critical | Untested |
| 29 | `UI-PROFILE-0029` | /profile [Tài khoản ADMIN · Desktop 1280px] — Lỗi tải GET /api/users/profile (500/Network Error) hiển thị thông báo thân thiện [UI-PROFILE-0029] | Critical | Untested |
| 30 | `UI-PROFILE-0030` | /profile [Tài khoản MEMBER · Mobile 360x800] — Lỗi tải GET /api/users/profile (500/Network Error) hiển thị thông báo thân thiện [UI-PROFILE-0030] | Critical | Untested |
| 31 | `UI-PROFILE-0031` | /profile [Tài khoản MEMBER · Desktop 1280px] — Cập nhật hồ sơ hợp lệ (fullName & phone) đồng bộ ngay với AuthContext.updateUser() [UI-PROFILE-0031] | Critical | Untested |
| 32 | `UI-PROFILE-0032` | /profile [Tài khoản MEMBER sau F5 Hydrate (/auth/me)] — Cập nhật hồ sơ hợp lệ (fullName & phone) đồng bộ ngay với AuthContext.updateUser() [UI-PROFILE-0032] | Critical | Untested |
| 33 | `UI-PROFILE-0033` | /profile [Tài khoản CHEF · Desktop 1280px] — Cập nhật hồ sơ hợp lệ (fullName & phone) đồng bộ ngay với AuthContext.updateUser() [UI-PROFILE-0033] | Critical | Untested |
| 34 | `UI-PROFILE-0034` | /profile [Tài khoản ADMIN · Desktop 1280px] — Cập nhật hồ sơ hợp lệ (fullName & phone) đồng bộ ngay với AuthContext.updateUser() [UI-PROFILE-0034] | Critical | Untested |
| 35 | `UI-PROFILE-0035` | /profile [Tài khoản MEMBER · Mobile 360x800] — Cập nhật hồ sơ hợp lệ (fullName & phone) đồng bộ ngay với AuthContext.updateUser() [UI-PROFILE-0035] | Critical | Untested |
| 36 | `UI-PROFILE-0036` | /profile [Tài khoản MEMBER · Desktop 1280px] — Cập nhật hồ sơ với phone chỉ có khoảng trắng: chuẩn hóa gửi phone=null [UI-PROFILE-0036] | Minor | Untested |
| 37 | `UI-PROFILE-0037` | /profile [Tài khoản MEMBER sau F5 Hydrate (/auth/me)] — Cập nhật hồ sơ với phone chỉ có khoảng trắng: chuẩn hóa gửi phone=null [UI-PROFILE-0037] | Minor | Untested |
| 38 | `UI-PROFILE-0038` | /profile [Tài khoản CHEF · Desktop 1280px] — Cập nhật hồ sơ với phone chỉ có khoảng trắng: chuẩn hóa gửi phone=null [UI-PROFILE-0038] | Minor | Untested |
| 39 | `UI-PROFILE-0039` | /profile [Tài khoản ADMIN · Desktop 1280px] — Cập nhật hồ sơ với phone chỉ có khoảng trắng: chuẩn hóa gửi phone=null [UI-PROFILE-0039] | Minor | Untested |
| 40 | `UI-PROFILE-0040` | /profile [Tài khoản MEMBER · Mobile 360x800] — Cập nhật hồ sơ với phone chỉ có khoảng trắng: chuẩn hóa gửi phone=null [UI-PROFILE-0040] | Minor | Untested |
| 41 | `UI-PROFILE-0041` | /profile [Tài khoản MEMBER · Desktop 1280px] — Chặn cập nhật hồ sơ khi fullName trống hoặc chỉ có khoảng trắng [UI-PROFILE-0041] | Critical | Untested |
| 42 | `UI-PROFILE-0042` | /profile [Tài khoản MEMBER sau F5 Hydrate (/auth/me)] — Chặn cập nhật hồ sơ khi fullName trống hoặc chỉ có khoảng trắng [UI-PROFILE-0042] | Critical | Untested |
| 43 | `UI-PROFILE-0043` | /profile [Tài khoản CHEF · Desktop 1280px] — Chặn cập nhật hồ sơ khi fullName trống hoặc chỉ có khoảng trắng [UI-PROFILE-0043] | Critical | Untested |
| 44 | `UI-PROFILE-0044` | /profile [Tài khoản ADMIN · Desktop 1280px] — Chặn cập nhật hồ sơ khi fullName trống hoặc chỉ có khoảng trắng [UI-PROFILE-0044] | Critical | Untested |
| 45 | `UI-PROFILE-0045` | /profile [Tài khoản MEMBER · Mobile 360x800] — Chặn cập nhật hồ sơ khi fullName trống hoặc chỉ có khoảng trắng [UI-PROFILE-0045] | Critical | Untested |
| 46 | `UI-PROFILE-0046` | /profile [Tài khoản MEMBER · Desktop 1280px] — Cập nhật hồ sơ thất bại (API 400/500) hiển thị lỗi từ server và mở khóa nút Save [UI-PROFILE-0046] | Major | Untested |
| 47 | `UI-PROFILE-0047` | /profile [Tài khoản MEMBER sau F5 Hydrate (/auth/me)] — Cập nhật hồ sơ thất bại (API 400/500) hiển thị lỗi từ server và mở khóa nút Save [UI-PROFILE-0047] | Major | Untested |
| 48 | `UI-PROFILE-0048` | /profile [Tài khoản CHEF · Desktop 1280px] — Cập nhật hồ sơ thất bại (API 400/500) hiển thị lỗi từ server và mở khóa nút Save [UI-PROFILE-0048] | Major | Untested |
| 49 | `UI-PROFILE-0049` | /profile [Tài khoản ADMIN · Desktop 1280px] — Cập nhật hồ sơ thất bại (API 400/500) hiển thị lỗi từ server và mở khóa nút Save [UI-PROFILE-0049] | Major | Untested |
| 50 | `UI-PROFILE-0050` | /profile [Tài khoản MEMBER · Mobile 360x800] — Cập nhật hồ sơ thất bại (API 400/500) hiển thị lỗi từ server và mở khóa nút Save [UI-PROFILE-0050] | Major | Untested |
| 51 | `UI-PROFILE-0051` | /profile [Tài khoản MEMBER · Desktop 1280px] — Đổi mật khẩu thành công: xóa sạch 3 ô currentPassword/newPassword/confirmPassword sau khi đổi [UI-PROFILE-0051] | Critical | Untested |
| 52 | `UI-PROFILE-0052` | /profile [Tài khoản MEMBER sau F5 Hydrate (/auth/me)] — Đổi mật khẩu thành công: xóa sạch 3 ô currentPassword/newPassword/confirmPassword sau khi đổi [UI-PROFILE-0052] | Critical | Untested |
| 53 | `UI-PROFILE-0053` | /profile [Tài khoản CHEF · Desktop 1280px] — Đổi mật khẩu thành công: xóa sạch 3 ô currentPassword/newPassword/confirmPassword sau khi đổi [UI-PROFILE-0053] | Critical | Untested |
| 54 | `UI-PROFILE-0054` | /profile [Tài khoản ADMIN · Desktop 1280px] — Đổi mật khẩu thành công: xóa sạch 3 ô currentPassword/newPassword/confirmPassword sau khi đổi [UI-PROFILE-0054] | Critical | Untested |
| 55 | `UI-PROFILE-0055` | /profile [Tài khoản MEMBER · Mobile 360x800] — Đổi mật khẩu thành công: xóa sạch 3 ô currentPassword/newPassword/confirmPassword sau khi đổi [UI-PROFILE-0055] | Critical | Untested |
| 56 | `UI-PROFILE-0056` | /profile [Tài khoản MEMBER · Desktop 1280px] — Đổi mật khẩu thiếu mật khẩu hiện tại (currentPassword trống) [UI-PROFILE-0056] | Critical | Untested |
| 57 | `UI-PROFILE-0057` | /profile [Tài khoản MEMBER sau F5 Hydrate (/auth/me)] — Đổi mật khẩu thiếu mật khẩu hiện tại (currentPassword trống) [UI-PROFILE-0057] | Critical | Untested |
| 58 | `UI-PROFILE-0058` | /profile [Tài khoản CHEF · Desktop 1280px] — Đổi mật khẩu thiếu mật khẩu hiện tại (currentPassword trống) [UI-PROFILE-0058] | Critical | Untested |
| 59 | `UI-PROFILE-0059` | /profile [Tài khoản ADMIN · Desktop 1280px] — Đổi mật khẩu thiếu mật khẩu hiện tại (currentPassword trống) [UI-PROFILE-0059] | Critical | Untested |
| 60 | `UI-PROFILE-0060` | /profile [Tài khoản MEMBER · Mobile 360x800] — Đổi mật khẩu thiếu mật khẩu hiện tại (currentPassword trống) [UI-PROFILE-0060] | Critical | Untested |
| 61 | `UI-PROFILE-0061` | /profile [Tài khoản MEMBER · Desktop 1280px] — Đổi mật khẩu mới ngắn hơn 6 ký tự (5 ký tự) [UI-PROFILE-0061] | Critical | Untested |
| 62 | `UI-PROFILE-0062` | /profile [Tài khoản MEMBER sau F5 Hydrate (/auth/me)] — Đổi mật khẩu mới ngắn hơn 6 ký tự (5 ký tự) [UI-PROFILE-0062] | Critical | Untested |
| 63 | `UI-PROFILE-0063` | /profile [Tài khoản CHEF · Desktop 1280px] — Đổi mật khẩu mới ngắn hơn 6 ký tự (5 ký tự) [UI-PROFILE-0063] | Critical | Untested |
| 64 | `UI-PROFILE-0064` | /profile [Tài khoản ADMIN · Desktop 1280px] — Đổi mật khẩu mới ngắn hơn 6 ký tự (5 ký tự) [UI-PROFILE-0064] | Critical | Untested |
| 65 | `UI-PROFILE-0065` | /profile [Tài khoản MEMBER · Mobile 360x800] — Đổi mật khẩu mới ngắn hơn 6 ký tự (5 ký tự) [UI-PROFILE-0065] | Critical | Untested |
| 66 | `UI-PROFILE-0066` | /profile [Tài khoản MEMBER · Desktop 1280px] — Đổi mật khẩu với confirmPassword không khớp newPassword [UI-PROFILE-0066] | Critical | Untested |
| 67 | `UI-PROFILE-0067` | /profile [Tài khoản MEMBER sau F5 Hydrate (/auth/me)] — Đổi mật khẩu với confirmPassword không khớp newPassword [UI-PROFILE-0067] | Critical | Untested |
| 68 | `UI-PROFILE-0068` | /profile [Tài khoản CHEF · Desktop 1280px] — Đổi mật khẩu với confirmPassword không khớp newPassword [UI-PROFILE-0068] | Critical | Untested |
| 69 | `UI-PROFILE-0069` | /profile [Tài khoản ADMIN · Desktop 1280px] — Đổi mật khẩu với confirmPassword không khớp newPassword [UI-PROFILE-0069] | Critical | Untested |
| 70 | `UI-PROFILE-0070` | /profile [Tài khoản MEMBER · Mobile 360x800] — Đổi mật khẩu với confirmPassword không khớp newPassword [UI-PROFILE-0070] | Critical | Untested |
| 71 | `UI-PROFILE-0071` | /profile [Tài khoản MEMBER · Desktop 1280px] — Đổi mật khẩu sai mật khẩu hiện tại (API 400/401) [UI-PROFILE-0071] | Critical | Untested |
| 72 | `UI-PROFILE-0072` | /profile [Tài khoản MEMBER sau F5 Hydrate (/auth/me)] — Đổi mật khẩu sai mật khẩu hiện tại (API 400/401) [UI-PROFILE-0072] | Critical | Untested |
| 73 | `UI-PROFILE-0073` | /profile [Tài khoản CHEF · Desktop 1280px] — Đổi mật khẩu sai mật khẩu hiện tại (API 400/401) [UI-PROFILE-0073] | Critical | Untested |
| 74 | `UI-PROFILE-0074` | /profile [Tài khoản ADMIN · Desktop 1280px] — Đổi mật khẩu sai mật khẩu hiện tại (API 400/401) [UI-PROFILE-0074] | Critical | Untested |
| 75 | `UI-PROFILE-0075` | /profile [Tài khoản MEMBER · Mobile 360x800] — Đổi mật khẩu sai mật khẩu hiện tại (API 400/401) [UI-PROFILE-0075] | Critical | Untested |
| 76 | `UI-PROFILE-0076` | /profile [Tài khoản MEMBER · Desktop 1280px] — Mở modal gia hạn (Renew Subscription) chọn MONTHLY ($10) hoặc YEARLY ($100) kèm header Idempotency-Key [UI-PROFILE-0076] | Critical | Untested |
| 77 | `UI-PROFILE-0077` | /profile [Tài khoản MEMBER sau F5 Hydrate (/auth/me)] — Mở modal gia hạn (Renew Subscription) chọn MONTHLY ($10) hoặc YEARLY ($100) kèm header Idempotency-Key [UI-PROFILE-0077] | Critical | Untested |
| 78 | `UI-PROFILE-0078` | /profile [Tài khoản CHEF · Desktop 1280px] — Mở modal gia hạn (Renew Subscription) chọn MONTHLY ($10) hoặc YEARLY ($100) kèm header Idempotency-Key [UI-PROFILE-0078] | Critical | Untested |
| 79 | `UI-PROFILE-0079` | /profile [Tài khoản ADMIN · Desktop 1280px] — Mở modal gia hạn (Renew Subscription) chọn MONTHLY ($10) hoặc YEARLY ($100) kèm header Idempotency-Key [UI-PROFILE-0079] | Critical | Untested |
| 80 | `UI-PROFILE-0080` | /profile [Tài khoản MEMBER · Mobile 360x800] — Mở modal gia hạn (Renew Subscription) chọn MONTHLY ($10) hoặc YEARLY ($100) kèm header Idempotency-Key [UI-PROFILE-0080] | Critical | Untested |
| 81 | `UI-PROFILE-0081` | /profile [Tài khoản MEMBER · Desktop 1280px] — Gia hạn thiếu thông tin thẻ (cardHolderName / cardNumber / expiryDate / cvv trống) [UI-PROFILE-0081] | Critical | Untested |
| 82 | `UI-PROFILE-0082` | /profile [Tài khoản MEMBER sau F5 Hydrate (/auth/me)] — Gia hạn thiếu thông tin thẻ (cardHolderName / cardNumber / expiryDate / cvv trống) [UI-PROFILE-0082] | Critical | Untested |
| 83 | `UI-PROFILE-0083` | /profile [Tài khoản CHEF · Desktop 1280px] — Gia hạn thiếu thông tin thẻ (cardHolderName / cardNumber / expiryDate / cvv trống) [UI-PROFILE-0083] | Critical | Untested |
| 84 | `UI-PROFILE-0084` | /profile [Tài khoản ADMIN · Desktop 1280px] — Gia hạn thiếu thông tin thẻ (cardHolderName / cardNumber / expiryDate / cvv trống) [UI-PROFILE-0084] | Critical | Untested |
| 85 | `UI-PROFILE-0085` | /profile [Tài khoản MEMBER · Mobile 360x800] — Gia hạn thiếu thông tin thẻ (cardHolderName / cardNumber / expiryDate / cvv trống) [UI-PROFILE-0085] | Critical | Untested |
| 86 | `UI-PROFILE-0086` | /profile [Tài khoản MEMBER · Desktop 1280px] — Gia hạn retry sau timeout mạng giữ nguyên renewIdempotencyKey để chống trừ tiền 2 lần [UI-PROFILE-0086] | Critical | Untested |
| 87 | `UI-PROFILE-0087` | /profile [Tài khoản MEMBER sau F5 Hydrate (/auth/me)] — Gia hạn retry sau timeout mạng giữ nguyên renewIdempotencyKey để chống trừ tiền 2 lần [UI-PROFILE-0087] | Critical | Untested |
| 88 | `UI-PROFILE-0088` | /profile [Tài khoản CHEF · Desktop 1280px] — Gia hạn retry sau timeout mạng giữ nguyên renewIdempotencyKey để chống trừ tiền 2 lần [UI-PROFILE-0088] | Critical | Untested |
| 89 | `UI-PROFILE-0089` | /profile [Tài khoản ADMIN · Desktop 1280px] — Gia hạn retry sau timeout mạng giữ nguyên renewIdempotencyKey để chống trừ tiền 2 lần [UI-PROFILE-0089] | Critical | Untested |
| 90 | `UI-PROFILE-0090` | /profile [Tài khoản MEMBER · Mobile 360x800] — Gia hạn retry sau timeout mạng giữ nguyên renewIdempotencyKey để chống trừ tiền 2 lần [UI-PROFILE-0090] | Critical | Untested |
| 91 | `UI-PROFILE-0091` | Studio cá nhân [/my-recipes · MEMBER (Desktop 1280px)] — Tải đồng thời my-recipes, my-tips và categories bằng Promise.all với guard loadRequestIdRef [UI-PROFILE-0091] | Critical | Untested |
| 92 | `UI-PROFILE-0092` | Studio cá nhân [/chef · CHEF (Resident Chef Studio)] — Tải đồng thời my-recipes, my-tips và categories bằng Promise.all với guard loadRequestIdRef [UI-PROFILE-0092] | Critical | Untested |
| 93 | `UI-PROFILE-0093` | Studio cá nhân [/my-recipes · ADMIN (Quản trị viên)] — Tải đồng thời my-recipes, my-tips và categories bằng Promise.all với guard loadRequestIdRef [UI-PROFILE-0093] | Critical | Untested |
| 94 | `UI-PROFILE-0094` | Studio cá nhân [/my-recipes · MEMBER (Mobile 360x800)] — Tải đồng thời my-recipes, my-tips và categories bằng Promise.all với guard loadRequestIdRef [UI-PROFILE-0094] | Critical | Untested |
| 95 | `UI-PROFILE-0095` | Studio cá nhân [/my-recipes & /chef · Kiểm chứng Phân quyền & Silent Refresh 401] — Tải đồng thời my-recipes, my-tips và categories bằng Promise.all với guard loadRequestIdRef [UI-PROFILE-0095] | Critical | Untested |
| 96 | `UI-PROFILE-0096` | Studio cá nhân [/my-recipes · MEMBER (Desktop 1280px)] — Trạng thái rỗng khi tài khoản chưa đăng công thức hoặc mẹo nào [UI-PROFILE-0096] | Major | Untested |
| 97 | `UI-PROFILE-0097` | Studio cá nhân [/chef · CHEF (Resident Chef Studio)] — Trạng thái rỗng khi tài khoản chưa đăng công thức hoặc mẹo nào [UI-PROFILE-0097] | Major | Untested |
| 98 | `UI-PROFILE-0098` | Studio cá nhân [/my-recipes · ADMIN (Quản trị viên)] — Trạng thái rỗng khi tài khoản chưa đăng công thức hoặc mẹo nào [UI-PROFILE-0098] | Major | Untested |
| 99 | `UI-PROFILE-0099` | Studio cá nhân [/my-recipes · MEMBER (Mobile 360x800)] — Trạng thái rỗng khi tài khoản chưa đăng công thức hoặc mẹo nào [UI-PROFILE-0099] | Major | Untested |
| 100 | `UI-PROFILE-0100` | Studio cá nhân [/my-recipes & /chef · Kiểm chứng Phân quyền & Silent Refresh 401] — Trạng thái rỗng khi tài khoản chưa đăng công thức hoặc mẹo nào [UI-PROFILE-0100] | Major | Untested |
| 101 | `UI-PROFILE-0101` | Studio cá nhân [/my-recipes · MEMBER (Desktop 1280px)] — Lỗi 1 trong 3 API trong Promise.all hiển thị thông báo lỗi và nút Retry [UI-PROFILE-0101] | Critical | Untested |
| 102 | `UI-PROFILE-0102` | Studio cá nhân [/chef · CHEF (Resident Chef Studio)] — Lỗi 1 trong 3 API trong Promise.all hiển thị thông báo lỗi và nút Retry [UI-PROFILE-0102] | Critical | Untested |
| 103 | `UI-PROFILE-0103` | Studio cá nhân [/my-recipes · ADMIN (Quản trị viên)] — Lỗi 1 trong 3 API trong Promise.all hiển thị thông báo lỗi và nút Retry [UI-PROFILE-0103] | Critical | Untested |
| 104 | `UI-PROFILE-0104` | Studio cá nhân [/my-recipes · MEMBER (Mobile 360x800)] — Lỗi 1 trong 3 API trong Promise.all hiển thị thông báo lỗi và nút Retry [UI-PROFILE-0104] | Critical | Untested |
| 105 | `UI-PROFILE-0105` | Studio cá nhân [/my-recipes & /chef · Kiểm chứng Phân quyền & Silent Refresh 401] — Lỗi 1 trong 3 API trong Promise.all hiển thị thông báo lỗi và nút Retry [UI-PROFILE-0105] | Critical | Untested |
| 106 | `UI-PROFILE-0106` | Studio cá nhân [/my-recipes · MEMBER (Desktop 1280px)] — Tạo công thức mới (POST /api/recipes) kèm tiêu đề, danh mục, nguyên liệu, cách làm [UI-PROFILE-0106] | Critical | Untested |
| 107 | `UI-PROFILE-0107` | Studio cá nhân [/chef · CHEF (Resident Chef Studio)] — Tạo công thức mới (POST /api/recipes) kèm tiêu đề, danh mục, nguyên liệu, cách làm [UI-PROFILE-0107] | Critical | Untested |
| 108 | `UI-PROFILE-0108` | Studio cá nhân [/my-recipes · ADMIN (Quản trị viên)] — Tạo công thức mới (POST /api/recipes) kèm tiêu đề, danh mục, nguyên liệu, cách làm [UI-PROFILE-0108] | Critical | Untested |
| 109 | `UI-PROFILE-0109` | Studio cá nhân [/my-recipes · MEMBER (Mobile 360x800)] — Tạo công thức mới (POST /api/recipes) kèm tiêu đề, danh mục, nguyên liệu, cách làm [UI-PROFILE-0109] | Critical | Untested |
| 110 | `UI-PROFILE-0110` | Studio cá nhân [/my-recipes & /chef · Kiểm chứng Phân quyền & Silent Refresh 401] — Tạo công thức mới (POST /api/recipes) kèm tiêu đề, danh mục, nguyên liệu, cách làm [UI-PROFILE-0110] | Critical | Untested |
| 111 | `UI-PROFILE-0111` | Studio cá nhân [/my-recipes · MEMBER (Desktop 1280px)] — Chuyển đổi cờ miễn phí (isFree=true Free vs isFree=false Members-Only) khi lưu công thức [UI-PROFILE-0111] | Major | Untested |
| 112 | `UI-PROFILE-0112` | Studio cá nhân [/chef · CHEF (Resident Chef Studio)] — Chuyển đổi cờ miễn phí (isFree=true Free vs isFree=false Members-Only) khi lưu công thức [UI-PROFILE-0112] | Major | Untested |
| 113 | `UI-PROFILE-0113` | Studio cá nhân [/my-recipes · ADMIN (Quản trị viên)] — Chuyển đổi cờ miễn phí (isFree=true Free vs isFree=false Members-Only) khi lưu công thức [UI-PROFILE-0113] | Major | Untested |
| 114 | `UI-PROFILE-0114` | Studio cá nhân [/my-recipes · MEMBER (Mobile 360x800)] — Chuyển đổi cờ miễn phí (isFree=true Free vs isFree=false Members-Only) khi lưu công thức [UI-PROFILE-0114] | Major | Untested |
| 115 | `UI-PROFILE-0115` | Studio cá nhân [/my-recipes & /chef · Kiểm chứng Phân quyền & Silent Refresh 401] — Chuyển đổi cờ miễn phí (isFree=true Free vs isFree=false Members-Only) khi lưu công thức [UI-PROFILE-0115] | Major | Untested |
| 116 | `UI-PROFILE-0116` | Studio cá nhân [/my-recipes · MEMBER (Desktop 1280px)] — Chỉnh sửa công thức hiện có (PUT /api/recipes/:id) nạp đúng dữ liệu cũ vào form [UI-PROFILE-0116] | Critical | Untested |
| 117 | `UI-PROFILE-0117` | Studio cá nhân [/chef · CHEF (Resident Chef Studio)] — Chỉnh sửa công thức hiện có (PUT /api/recipes/:id) nạp đúng dữ liệu cũ vào form [UI-PROFILE-0117] | Critical | Untested |
| 118 | `UI-PROFILE-0118` | Studio cá nhân [/my-recipes · ADMIN (Quản trị viên)] — Chỉnh sửa công thức hiện có (PUT /api/recipes/:id) nạp đúng dữ liệu cũ vào form [UI-PROFILE-0118] | Critical | Untested |
| 119 | `UI-PROFILE-0119` | Studio cá nhân [/my-recipes · MEMBER (Mobile 360x800)] — Chỉnh sửa công thức hiện có (PUT /api/recipes/:id) nạp đúng dữ liệu cũ vào form [UI-PROFILE-0119] | Critical | Untested |
| 120 | `UI-PROFILE-0120` | Studio cá nhân [/my-recipes & /chef · Kiểm chứng Phân quyền & Silent Refresh 401] — Chỉnh sửa công thức hiện có (PUT /api/recipes/:id) nạp đúng dữ liệu cũ vào form [UI-PROFILE-0120] | Critical | Untested |
| 121 | `UI-PROFILE-0121` | Studio cá nhân [/my-recipes · MEMBER (Desktop 1280px)] — Xóa công thức sau khi xác nhận window.confirm (DELETE /api/recipes/:id) [UI-PROFILE-0121] | Critical | Untested |
| 122 | `UI-PROFILE-0122` | Studio cá nhân [/chef · CHEF (Resident Chef Studio)] — Xóa công thức sau khi xác nhận window.confirm (DELETE /api/recipes/:id) [UI-PROFILE-0122] | Critical | Untested |
| 123 | `UI-PROFILE-0123` | Studio cá nhân [/my-recipes · ADMIN (Quản trị viên)] — Xóa công thức sau khi xác nhận window.confirm (DELETE /api/recipes/:id) [UI-PROFILE-0123] | Critical | Untested |
| 124 | `UI-PROFILE-0124` | Studio cá nhân [/my-recipes · MEMBER (Mobile 360x800)] — Xóa công thức sau khi xác nhận window.confirm (DELETE /api/recipes/:id) [UI-PROFILE-0124] | Critical | Untested |
| 125 | `UI-PROFILE-0125` | Studio cá nhân [/my-recipes & /chef · Kiểm chứng Phân quyền & Silent Refresh 401] — Xóa công thức sau khi xác nhận window.confirm (DELETE /api/recipes/:id) [UI-PROFILE-0125] | Critical | Untested |
| 126 | `UI-PROFILE-0126` | Studio cá nhân [/my-recipes · MEMBER (Desktop 1280px)] — Hủy xóa công thức khi nhấn Cancel trên hộp thoại window.confirm [UI-PROFILE-0126] | Major | Untested |
| 127 | `UI-PROFILE-0127` | Studio cá nhân [/chef · CHEF (Resident Chef Studio)] — Hủy xóa công thức khi nhấn Cancel trên hộp thoại window.confirm [UI-PROFILE-0127] | Major | Untested |
| 128 | `UI-PROFILE-0128` | Studio cá nhân [/my-recipes · ADMIN (Quản trị viên)] — Hủy xóa công thức khi nhấn Cancel trên hộp thoại window.confirm [UI-PROFILE-0128] | Major | Untested |
| 129 | `UI-PROFILE-0129` | Studio cá nhân [/my-recipes · MEMBER (Mobile 360x800)] — Hủy xóa công thức khi nhấn Cancel trên hộp thoại window.confirm [UI-PROFILE-0129] | Major | Untested |
| 130 | `UI-PROFILE-0130` | Studio cá nhân [/my-recipes & /chef · Kiểm chứng Phân quyền & Silent Refresh 401] — Hủy xóa công thức khi nhấn Cancel trên hộp thoại window.confirm [UI-PROFILE-0130] | Major | Untested |
| 131 | `UI-PROFILE-0131` | Studio cá nhân [/my-recipes · MEMBER (Desktop 1280px)] — Thao tác tạo/sửa/xóa mẹo nấu ăn trên tab Tips (POST/PUT/DELETE /api/tips) [UI-PROFILE-0131] | Critical | Untested |
| 132 | `UI-PROFILE-0132` | Studio cá nhân [/chef · CHEF (Resident Chef Studio)] — Thao tác tạo/sửa/xóa mẹo nấu ăn trên tab Tips (POST/PUT/DELETE /api/tips) [UI-PROFILE-0132] | Critical | Untested |
| 133 | `UI-PROFILE-0133` | Studio cá nhân [/my-recipes · ADMIN (Quản trị viên)] — Thao tác tạo/sửa/xóa mẹo nấu ăn trên tab Tips (POST/PUT/DELETE /api/tips) [UI-PROFILE-0133] | Critical | Untested |
| 134 | `UI-PROFILE-0134` | Studio cá nhân [/my-recipes · MEMBER (Mobile 360x800)] — Thao tác tạo/sửa/xóa mẹo nấu ăn trên tab Tips (POST/PUT/DELETE /api/tips) [UI-PROFILE-0134] | Critical | Untested |
| 135 | `UI-PROFILE-0135` | Studio cá nhân [/my-recipes & /chef · Kiểm chứng Phân quyền & Silent Refresh 401] — Thao tác tạo/sửa/xóa mẹo nấu ăn trên tab Tips (POST/PUT/DELETE /api/tips) [UI-PROFILE-0135] | Critical | Untested |
| 136 | `UI-PROFILE-0136` | Studio cá nhân [/my-recipes · MEMBER (Desktop 1280px)] — Chuyển tab Recipes <-> Tips tự động cuộn mượt lên đầu trang và đổi nút CTA tương ứng [UI-PROFILE-0136] | Minor | Untested |
| 137 | `UI-PROFILE-0137` | Studio cá nhân [/chef · CHEF (Resident Chef Studio)] — Chuyển tab Recipes <-> Tips tự động cuộn mượt lên đầu trang và đổi nút CTA tương ứng [UI-PROFILE-0137] | Minor | Untested |
| 138 | `UI-PROFILE-0138` | Studio cá nhân [/my-recipes · ADMIN (Quản trị viên)] — Chuyển tab Recipes <-> Tips tự động cuộn mượt lên đầu trang và đổi nút CTA tương ứng [UI-PROFILE-0138] | Minor | Untested |
| 139 | `UI-PROFILE-0139` | Studio cá nhân [/my-recipes · MEMBER (Mobile 360x800)] — Chuyển tab Recipes <-> Tips tự động cuộn mượt lên đầu trang và đổi nút CTA tương ứng [UI-PROFILE-0139] | Minor | Untested |
| 140 | `UI-PROFILE-0140` | Studio cá nhân [/my-recipes & /chef · Kiểm chứng Phân quyền & Silent Refresh 401] — Chuyển tab Recipes <-> Tips tự động cuộn mượt lên đầu trang và đổi nút CTA tương ứng [UI-PROFILE-0140] | Minor | Untested |
| 141 | `UI-PROFILE-0141` | Studio cá nhân [/my-recipes · MEMBER (Desktop 1280px)] — Upload ảnh đại diện công thức thành công qua uploadMediaFile / uploadImage [UI-PROFILE-0141] | Critical | Untested |
| 142 | `UI-PROFILE-0142` | Studio cá nhân [/chef · CHEF (Resident Chef Studio)] — Upload ảnh đại diện công thức thành công qua uploadMediaFile / uploadImage [UI-PROFILE-0142] | Critical | Untested |
| 143 | `UI-PROFILE-0143` | Studio cá nhân [/my-recipes · ADMIN (Quản trị viên)] — Upload ảnh đại diện công thức thành công qua uploadMediaFile / uploadImage [UI-PROFILE-0143] | Critical | Untested |
| 144 | `UI-PROFILE-0144` | Studio cá nhân [/my-recipes · MEMBER (Mobile 360x800)] — Upload ảnh đại diện công thức thành công qua uploadMediaFile / uploadImage [UI-PROFILE-0144] | Critical | Untested |
| 145 | `UI-PROFILE-0145` | Studio cá nhân [/my-recipes & /chef · Kiểm chứng Phân quyền & Silent Refresh 401] — Upload ảnh đại diện công thức thành công qua uploadMediaFile / uploadImage [UI-PROFILE-0145] | Critical | Untested |
| 146 | `UI-PROFILE-0146` | Studio cá nhân [/my-recipes · MEMBER (Desktop 1280px)] — Upload video hướng dẫn nấu ăn qua RecipeVideoField (3 bước Cloudinary) và lưu vào công thức [UI-PROFILE-0146] | Critical | Untested |
| 147 | `UI-PROFILE-0147` | Studio cá nhân [/chef · CHEF (Resident Chef Studio)] — Upload video hướng dẫn nấu ăn qua RecipeVideoField (3 bước Cloudinary) và lưu vào công thức [UI-PROFILE-0147] | Critical | Untested |
| 148 | `UI-PROFILE-0148` | Studio cá nhân [/my-recipes · ADMIN (Quản trị viên)] — Upload video hướng dẫn nấu ăn qua RecipeVideoField (3 bước Cloudinary) và lưu vào công thức [UI-PROFILE-0148] | Critical | Untested |
| 149 | `UI-PROFILE-0149` | Studio cá nhân [/my-recipes · MEMBER (Mobile 360x800)] — Upload video hướng dẫn nấu ăn qua RecipeVideoField (3 bước Cloudinary) và lưu vào công thức [UI-PROFILE-0149] | Critical | Untested |
| 150 | `UI-PROFILE-0150` | Studio cá nhân [/my-recipes & /chef · Kiểm chứng Phân quyền & Silent Refresh 401] — Upload video hướng dẫn nấu ăn qua RecipeVideoField (3 bước Cloudinary) và lưu vào công thức [UI-PROFILE-0150] | Critical | Untested |
| 151 | `UI-PROFILE-0151` | Studio cá nhân [/my-recipes · MEMBER (Desktop 1280px)] — Upload media thất bại (sai định dạng / 413 / 500) hiển thị uploadError và reset input.value [UI-PROFILE-0151] | Major | Untested |
| 152 | `UI-PROFILE-0152` | Studio cá nhân [/chef · CHEF (Resident Chef Studio)] — Upload media thất bại (sai định dạng / 413 / 500) hiển thị uploadError và reset input.value [UI-PROFILE-0152] | Major | Untested |
| 153 | `UI-PROFILE-0153` | Studio cá nhân [/my-recipes · ADMIN (Quản trị viên)] — Upload media thất bại (sai định dạng / 413 / 500) hiển thị uploadError và reset input.value [UI-PROFILE-0153] | Major | Untested |
| 154 | `UI-PROFILE-0154` | Studio cá nhân [/my-recipes · MEMBER (Mobile 360x800)] — Upload media thất bại (sai định dạng / 413 / 500) hiển thị uploadError và reset input.value [UI-PROFILE-0154] | Major | Untested |
| 155 | `UI-PROFILE-0155` | Studio cá nhân [/my-recipes & /chef · Kiểm chứng Phân quyền & Silent Refresh 401] — Upload media thất bại (sai định dạng / 413 / 500) hiển thị uploadError và reset input.value [UI-PROFILE-0155] | Major | Untested |
| 156 | `UI-PROFILE-0156` | Studio cá nhân [/my-recipes · MEMBER (Desktop 1280px)] — Chặn submit form trong khi ảnh hoặc video đang upload dở (uploadingImage \|\| uploadingVideo) [UI-PROFILE-0156] | Critical | Untested |
| 157 | `UI-PROFILE-0157` | Studio cá nhân [/chef · CHEF (Resident Chef Studio)] — Chặn submit form trong khi ảnh hoặc video đang upload dở (uploadingImage \|\| uploadingVideo) [UI-PROFILE-0157] | Critical | Untested |
| 158 | `UI-PROFILE-0158` | Studio cá nhân [/my-recipes · ADMIN (Quản trị viên)] — Chặn submit form trong khi ảnh hoặc video đang upload dở (uploadingImage \|\| uploadingVideo) [UI-PROFILE-0158] | Critical | Untested |
| 159 | `UI-PROFILE-0159` | Studio cá nhân [/my-recipes · MEMBER (Mobile 360x800)] — Chặn submit form trong khi ảnh hoặc video đang upload dở (uploadingImage \|\| uploadingVideo) [UI-PROFILE-0159] | Critical | Untested |
| 160 | `UI-PROFILE-0160` | Studio cá nhân [/my-recipes & /chef · Kiểm chứng Phân quyền & Silent Refresh 401] — Chặn submit form trong khi ảnh hoặc video đang upload dở (uploadingImage \|\| uploadingVideo) [UI-PROFILE-0160] | Critical | Untested |
| 161 | `UI-PROFILE-0161` | Studio cá nhân [/my-recipes · MEMBER (Desktop 1280px)] — Chặn đóng modal bằng phím Escape khi đang submitting hoặc đang upload media [UI-PROFILE-0161] | Major | Untested |
| 162 | `UI-PROFILE-0162` | Studio cá nhân [/chef · CHEF (Resident Chef Studio)] — Chặn đóng modal bằng phím Escape khi đang submitting hoặc đang upload media [UI-PROFILE-0162] | Major | Untested |
| 163 | `UI-PROFILE-0163` | Studio cá nhân [/my-recipes · ADMIN (Quản trị viên)] — Chặn đóng modal bằng phím Escape khi đang submitting hoặc đang upload media [UI-PROFILE-0163] | Major | Untested |
| 164 | `UI-PROFILE-0164` | Studio cá nhân [/my-recipes · MEMBER (Mobile 360x800)] — Chặn đóng modal bằng phím Escape khi đang submitting hoặc đang upload media [UI-PROFILE-0164] | Major | Untested |
| 165 | `UI-PROFILE-0165` | Studio cá nhân [/my-recipes & /chef · Kiểm chứng Phân quyền & Silent Refresh 401] — Chặn đóng modal bằng phím Escape khi đang submitting hoặc đang upload media [UI-PROFILE-0165] | Major | Untested |
| 166 | `UI-PROFILE-0166` | Studio cá nhân [/my-recipes · MEMBER (Desktop 1280px)] — Đóng modal bằng phím Escape khi ở trạng thái rảnh và trả focus về nút mở modal [UI-PROFILE-0166] | Major | Untested |
| 167 | `UI-PROFILE-0167` | Studio cá nhân [/chef · CHEF (Resident Chef Studio)] — Đóng modal bằng phím Escape khi ở trạng thái rảnh và trả focus về nút mở modal [UI-PROFILE-0167] | Major | Untested |
| 168 | `UI-PROFILE-0168` | Studio cá nhân [/my-recipes · ADMIN (Quản trị viên)] — Đóng modal bằng phím Escape khi ở trạng thái rảnh và trả focus về nút mở modal [UI-PROFILE-0168] | Major | Untested |
| 169 | `UI-PROFILE-0169` | Studio cá nhân [/my-recipes · MEMBER (Mobile 360x800)] — Đóng modal bằng phím Escape khi ở trạng thái rảnh và trả focus về nút mở modal [UI-PROFILE-0169] | Major | Untested |
| 170 | `UI-PROFILE-0170` | Studio cá nhân [/my-recipes & /chef · Kiểm chứng Phân quyền & Silent Refresh 401] — Đóng modal bằng phím Escape khi ở trạng thái rảnh và trả focus về nút mở modal [UI-PROFILE-0170] | Major | Untested |
| 171 | `UI-PROFILE-0171` | Studio cá nhân [/my-recipes · MEMBER (Desktop 1280px)] — Validate URL video không an toàn trong RecipeVideoField (http:// hoặc javascript:) [UI-PROFILE-0171] | Critical | Untested |
| 172 | `UI-PROFILE-0172` | Studio cá nhân [/chef · CHEF (Resident Chef Studio)] — Validate URL video không an toàn trong RecipeVideoField (http:// hoặc javascript:) [UI-PROFILE-0172] | Critical | Untested |
| 173 | `UI-PROFILE-0173` | Studio cá nhân [/my-recipes · ADMIN (Quản trị viên)] — Validate URL video không an toàn trong RecipeVideoField (http:// hoặc javascript:) [UI-PROFILE-0173] | Critical | Untested |
| 174 | `UI-PROFILE-0174` | Studio cá nhân [/my-recipes · MEMBER (Mobile 360x800)] — Validate URL video không an toàn trong RecipeVideoField (http:// hoặc javascript:) [UI-PROFILE-0174] | Critical | Untested |
| 175 | `UI-PROFILE-0175` | Studio cá nhân [/my-recipes & /chef · Kiểm chứng Phân quyền & Silent Refresh 401] — Validate URL video không an toàn trong RecipeVideoField (http:// hoặc javascript:) [UI-PROFILE-0175] | Critical | Untested |
| 176 | `UI-PROFILE-0176` | Studio cá nhân [/my-recipes · MEMBER (Desktop 1280px)] — Validation các trường bắt buộc (title, ingredients, cookingProcedure / tip content) khi bỏ trống [UI-PROFILE-0176] | Critical | Untested |
| 177 | `UI-PROFILE-0177` | Studio cá nhân [/chef · CHEF (Resident Chef Studio)] — Validation các trường bắt buộc (title, ingredients, cookingProcedure / tip content) khi bỏ trống [UI-PROFILE-0177] | Critical | Untested |
| 178 | `UI-PROFILE-0178` | Studio cá nhân [/my-recipes · ADMIN (Quản trị viên)] — Validation các trường bắt buộc (title, ingredients, cookingProcedure / tip content) khi bỏ trống [UI-PROFILE-0178] | Critical | Untested |
| 179 | `UI-PROFILE-0179` | Studio cá nhân [/my-recipes · MEMBER (Mobile 360x800)] — Validation các trường bắt buộc (title, ingredients, cookingProcedure / tip content) khi bỏ trống [UI-PROFILE-0179] | Critical | Untested |
| 180 | `UI-PROFILE-0180` | Studio cá nhân [/my-recipes & /chef · Kiểm chứng Phân quyền & Silent Refresh 401] — Validation các trường bắt buộc (title, ingredients, cookingProcedure / tip content) khi bỏ trống [UI-PROFILE-0180] | Critical | Untested |

## Chi tiết test case (đủ 14 phần tử)

### 1. UI-PROFILE-0001 — /profile [Tài khoản MEMBER · Desktop 1280px] — Tải hồ sơ thành công (GET /api/users/profile) với gói ANNUAL còn 180 ngày [UI-PROFILE-0001]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 1 |
| 2 | **ID/Mã kiểm thử** | UI-PROFILE-0001 |
| 3 | **Tên kiểm thử** | /profile [Tài khoản MEMBER · Desktop 1280px] — Tải hồ sơ thành công (GET /api/users/profile) với gói ANNUAL còn 180 ngày [UI-PROFILE-0001] |
| 4 | **Mô tả kiểm thử** | Kiểm thử trang hồ sơ cá nhân (/profile) trong ngữ cảnh Tài khoản MEMBER · Desktop 1280px: Tải hồ sơ thành công (GET /api/users/profile) với gói ANNUAL còn 180 ngày. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite dev/preview build qua API Gateway (:8080) hoặc MSW/axios mock cô lập; localStorage sạch trước mỗi case; cookie HttpOnly refresh token bật withCredentials: true; viewport chuẩn 1280x800 (và 360x800 cho responsive). |
| 6 | **Các bước thực hiện** | 1. Khởi tạo phiên (role='MEMBER'; viewport=1280x800) và điều hướng tới /profile.<br>2. Thiết lập mock/dữ liệu (subscriptionType='ANNUAL', remainingDays=180) và thực hiện: Tải hồ sơ thành công (GET /api/users/profile) với gói ANNUAL còn 180 ngày.<br>3. Xác minh API payload/headers, thông báo role='status'/'alert' và bố cục hiển thị. |
| 7 | **Dữ liệu để kiểm thử** | role='MEMBER'; viewport=1280x800; subscriptionType='ANNUAL', remainingDays=180 |
| 8 | **Kết quả mong đợi** | Hiển thị tên, email, avatar initials, planLabel='Annual Pass', planPrice='$100 / yr' và thanh tiến độ màu xanh (--dp-color-status-high vì > 30 ngày). Hiển thị badge role 'MEMBER'; UserMenu giữ liên kết My Recipes & Profile, không lộ mục Admin. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu ProfilePage.jsx, MyRecipesPage.jsx, ProtectedRoute.jsx, api.js. |

### 2. UI-PROFILE-0002 — /profile [Tài khoản MEMBER sau F5 Hydrate (/auth/me)] — Tải hồ sơ thành công (GET /api/users/profile) với gói ANNUAL còn 180 ngày [UI-PROFILE-0002]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 2 |
| 2 | **ID/Mã kiểm thử** | UI-PROFILE-0002 |
| 3 | **Tên kiểm thử** | /profile [Tài khoản MEMBER sau F5 Hydrate (/auth/me)] — Tải hồ sơ thành công (GET /api/users/profile) với gói ANNUAL còn 180 ngày [UI-PROFILE-0002] |
| 4 | **Mô tả kiểm thử** | Kiểm thử trang hồ sơ cá nhân (/profile) trong ngữ cảnh Tài khoản MEMBER sau F5 Hydrate (/auth/me): Tải hồ sơ thành công (GET /api/users/profile) với gói ANNUAL còn 180 ngày. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite dev/preview build qua API Gateway (:8080) hoặc MSW/axios mock cô lập; localStorage sạch trước mỗi case; cookie HttpOnly refresh token bật withCredentials: true; viewport chuẩn 1280x800 (và 360x800 cho responsive). |
| 6 | **Các bước thực hiện** | 1. Khởi tạo phiên (role='MEMBER'; hydratedFromStorage=true) và điều hướng tới /profile.<br>2. Thiết lập mock/dữ liệu (subscriptionType='ANNUAL', remainingDays=180) và thực hiện: Tải hồ sơ thành công (GET /api/users/profile) với gói ANNUAL còn 180 ngày.<br>3. Xác minh API payload/headers, thông báo role='status'/'alert' và bố cục hiển thị. |
| 7 | **Dữ liệu để kiểm thử** | role='MEMBER'; hydratedFromStorage=true; subscriptionType='ANNUAL', remainingDays=180 |
| 8 | **Kết quả mong đợi** | Hiển thị tên, email, avatar initials, planLabel='Annual Pass', planPrice='$100 / yr' và thanh tiến độ màu xanh (--dp-color-status-high vì > 30 ngày). Phiên khôi phục qua GET /api/auth/me trước khi nạp /profile, không bị nháy redirect sang /login. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu ProfilePage.jsx, MyRecipesPage.jsx, ProtectedRoute.jsx, api.js. |

### 3. UI-PROFILE-0003 — /profile [Tài khoản CHEF · Desktop 1280px] — Tải hồ sơ thành công (GET /api/users/profile) với gói ANNUAL còn 180 ngày [UI-PROFILE-0003]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 3 |
| 2 | **ID/Mã kiểm thử** | UI-PROFILE-0003 |
| 3 | **Tên kiểm thử** | /profile [Tài khoản CHEF · Desktop 1280px] — Tải hồ sơ thành công (GET /api/users/profile) với gói ANNUAL còn 180 ngày [UI-PROFILE-0003] |
| 4 | **Mô tả kiểm thử** | Kiểm thử trang hồ sơ cá nhân (/profile) trong ngữ cảnh Tài khoản CHEF · Desktop 1280px: Tải hồ sơ thành công (GET /api/users/profile) với gói ANNUAL còn 180 ngày. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite dev/preview build qua API Gateway (:8080) hoặc MSW/axios mock cô lập; localStorage sạch trước mỗi case; cookie HttpOnly refresh token bật withCredentials: true; viewport chuẩn 1280x800 (và 360x800 cho responsive). |
| 6 | **Các bước thực hiện** | 1. Khởi tạo phiên (role='CHEF'; viewport=1280x800) và điều hướng tới /profile.<br>2. Thiết lập mock/dữ liệu (subscriptionType='ANNUAL', remainingDays=180) và thực hiện: Tải hồ sơ thành công (GET /api/users/profile) với gói ANNUAL còn 180 ngày.<br>3. Xác minh API payload/headers, thông báo role='status'/'alert' và bố cục hiển thị. |
| 7 | **Dữ liệu để kiểm thử** | role='CHEF'; viewport=1280x800; subscriptionType='ANNUAL', remainingDays=180 |
| 8 | **Kết quả mong đợi** | Hiển thị tên, email, avatar initials, planLabel='Annual Pass', planPrice='$100 / yr' và thanh tiến độ màu xanh (--dp-color-status-high vì > 30 ngày). Hiển thị badge role 'CHEF'; UserMenu đồng bộ liên kết Chef Studio (/chef) cùng tên hồ sơ. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu ProfilePage.jsx, MyRecipesPage.jsx, ProtectedRoute.jsx, api.js. |

### 4. UI-PROFILE-0004 — /profile [Tài khoản ADMIN · Desktop 1280px] — Tải hồ sơ thành công (GET /api/users/profile) với gói ANNUAL còn 180 ngày [UI-PROFILE-0004]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 4 |
| 2 | **ID/Mã kiểm thử** | UI-PROFILE-0004 |
| 3 | **Tên kiểm thử** | /profile [Tài khoản ADMIN · Desktop 1280px] — Tải hồ sơ thành công (GET /api/users/profile) với gói ANNUAL còn 180 ngày [UI-PROFILE-0004] |
| 4 | **Mô tả kiểm thử** | Kiểm thử trang hồ sơ cá nhân (/profile) trong ngữ cảnh Tài khoản ADMIN · Desktop 1280px: Tải hồ sơ thành công (GET /api/users/profile) với gói ANNUAL còn 180 ngày. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite dev/preview build qua API Gateway (:8080) hoặc MSW/axios mock cô lập; localStorage sạch trước mỗi case; cookie HttpOnly refresh token bật withCredentials: true; viewport chuẩn 1280x800 (và 360x800 cho responsive). |
| 6 | **Các bước thực hiện** | 1. Khởi tạo phiên (role='ADMIN'; viewport=1280x800) và điều hướng tới /profile.<br>2. Thiết lập mock/dữ liệu (subscriptionType='ANNUAL', remainingDays=180) và thực hiện: Tải hồ sơ thành công (GET /api/users/profile) với gói ANNUAL còn 180 ngày.<br>3. Xác minh API payload/headers, thông báo role='status'/'alert' và bố cục hiển thị. |
| 7 | **Dữ liệu để kiểm thử** | role='ADMIN'; viewport=1280x800; subscriptionType='ANNUAL', remainingDays=180 |
| 8 | **Kết quả mong đợi** | Hiển thị tên, email, avatar initials, planLabel='Annual Pass', planPrice='$100 / yr' và thanh tiến độ màu xanh (--dp-color-status-high vì > 30 ngày). Hiển thị badge role 'ADMIN'; UserMenu giữ nguyên quyền truy cập Admin Dashboard (/admin). |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu ProfilePage.jsx, MyRecipesPage.jsx, ProtectedRoute.jsx, api.js. |

### 5. UI-PROFILE-0005 — /profile [Tài khoản MEMBER · Mobile 360x800] — Tải hồ sơ thành công (GET /api/users/profile) với gói ANNUAL còn 180 ngày [UI-PROFILE-0005]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 5 |
| 2 | **ID/Mã kiểm thử** | UI-PROFILE-0005 |
| 3 | **Tên kiểm thử** | /profile [Tài khoản MEMBER · Mobile 360x800] — Tải hồ sơ thành công (GET /api/users/profile) với gói ANNUAL còn 180 ngày [UI-PROFILE-0005] |
| 4 | **Mô tả kiểm thử** | Kiểm thử trang hồ sơ cá nhân (/profile) trong ngữ cảnh Tài khoản MEMBER · Mobile 360x800: Tải hồ sơ thành công (GET /api/users/profile) với gói ANNUAL còn 180 ngày. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite dev/preview build qua API Gateway (:8080) hoặc MSW/axios mock cô lập; localStorage sạch trước mỗi case; cookie HttpOnly refresh token bật withCredentials: true; viewport chuẩn 1280x800 (và 360x800 cho responsive). |
| 6 | **Các bước thực hiện** | 1. Khởi tạo phiên (role='MEMBER'; viewport=360x800) và điều hướng tới /profile.<br>2. Thiết lập mock/dữ liệu (subscriptionType='ANNUAL', remainingDays=180) và thực hiện: Tải hồ sơ thành công (GET /api/users/profile) với gói ANNUAL còn 180 ngày.<br>3. Xác minh API payload/headers, thông báo role='status'/'alert' và bố cục hiển thị. |
| 7 | **Dữ liệu để kiểm thử** | role='MEMBER'; viewport=360x800; subscriptionType='ANNUAL', remainingDays=180 |
| 8 | **Kết quả mong đợi** | Hiển thị tên, email, avatar initials, planLabel='Annual Pass', planPrice='$100 / yr' và thanh tiến độ màu xanh (--dp-color-status-high vì > 30 ngày). Bố cục thẻ hồ sơ, đổi mật khẩu và modal gia hạn xếp chồng 1 cột gọn trên 360x800, không tràn ngang. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu ProfilePage.jsx, MyRecipesPage.jsx, ProtectedRoute.jsx, api.js. |

### 6. UI-PROFILE-0006 — /profile [Tài khoản MEMBER · Desktop 1280px] — Màu thanh tiến độ gói thành viên ở ngưỡng vàng (8 <= daysRemaining <= 30) [UI-PROFILE-0006]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 6 |
| 2 | **ID/Mã kiểm thử** | UI-PROFILE-0006 |
| 3 | **Tên kiểm thử** | /profile [Tài khoản MEMBER · Desktop 1280px] — Màu thanh tiến độ gói thành viên ở ngưỡng vàng (8 <= daysRemaining <= 30) [UI-PROFILE-0006] |
| 4 | **Mô tả kiểm thử** | Kiểm thử trang hồ sơ cá nhân (/profile) trong ngữ cảnh Tài khoản MEMBER · Desktop 1280px: Màu thanh tiến độ gói thành viên ở ngưỡng vàng (8 <= daysRemaining <= 30). |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite dev/preview build qua API Gateway (:8080) hoặc MSW/axios mock cô lập; localStorage sạch trước mỗi case; cookie HttpOnly refresh token bật withCredentials: true; viewport chuẩn 1280x800 (và 360x800 cho responsive). |
| 6 | **Các bước thực hiện** | 1. Khởi tạo phiên (role='MEMBER'; viewport=1280x800) và điều hướng tới /profile.<br>2. Thiết lập mock/dữ liệu (subscriptionEndDate còn đúng 15 ngày) và thực hiện: Màu thanh tiến độ gói thành viên ở ngưỡng vàng (8 <= daysRemaining <= 30).<br>3. Xác minh API payload/headers, thông báo role='status'/'alert' và bố cục hiển thị. |
| 7 | **Dữ liệu để kiểm thử** | role='MEMBER'; viewport=1280x800; subscriptionEndDate còn đúng 15 ngày |
| 8 | **Kết quả mong đợi** | progressColor trả var(--dp-color-status-mid); hiển thị số ngày còn lại chính xác là 15 ngày. Hiển thị badge role 'MEMBER'; UserMenu giữ liên kết My Recipes & Profile, không lộ mục Admin. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu ProfilePage.jsx, MyRecipesPage.jsx, ProtectedRoute.jsx, api.js. |

### 7. UI-PROFILE-0007 — /profile [Tài khoản MEMBER sau F5 Hydrate (/auth/me)] — Màu thanh tiến độ gói thành viên ở ngưỡng vàng (8 <= daysRemaining <= 30) [UI-PROFILE-0007]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 7 |
| 2 | **ID/Mã kiểm thử** | UI-PROFILE-0007 |
| 3 | **Tên kiểm thử** | /profile [Tài khoản MEMBER sau F5 Hydrate (/auth/me)] — Màu thanh tiến độ gói thành viên ở ngưỡng vàng (8 <= daysRemaining <= 30) [UI-PROFILE-0007] |
| 4 | **Mô tả kiểm thử** | Kiểm thử trang hồ sơ cá nhân (/profile) trong ngữ cảnh Tài khoản MEMBER sau F5 Hydrate (/auth/me): Màu thanh tiến độ gói thành viên ở ngưỡng vàng (8 <= daysRemaining <= 30). |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite dev/preview build qua API Gateway (:8080) hoặc MSW/axios mock cô lập; localStorage sạch trước mỗi case; cookie HttpOnly refresh token bật withCredentials: true; viewport chuẩn 1280x800 (và 360x800 cho responsive). |
| 6 | **Các bước thực hiện** | 1. Khởi tạo phiên (role='MEMBER'; hydratedFromStorage=true) và điều hướng tới /profile.<br>2. Thiết lập mock/dữ liệu (subscriptionEndDate còn đúng 15 ngày) và thực hiện: Màu thanh tiến độ gói thành viên ở ngưỡng vàng (8 <= daysRemaining <= 30).<br>3. Xác minh API payload/headers, thông báo role='status'/'alert' và bố cục hiển thị. |
| 7 | **Dữ liệu để kiểm thử** | role='MEMBER'; hydratedFromStorage=true; subscriptionEndDate còn đúng 15 ngày |
| 8 | **Kết quả mong đợi** | progressColor trả var(--dp-color-status-mid); hiển thị số ngày còn lại chính xác là 15 ngày. Phiên khôi phục qua GET /api/auth/me trước khi nạp /profile, không bị nháy redirect sang /login. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu ProfilePage.jsx, MyRecipesPage.jsx, ProtectedRoute.jsx, api.js. |

### 8. UI-PROFILE-0008 — /profile [Tài khoản CHEF · Desktop 1280px] — Màu thanh tiến độ gói thành viên ở ngưỡng vàng (8 <= daysRemaining <= 30) [UI-PROFILE-0008]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 8 |
| 2 | **ID/Mã kiểm thử** | UI-PROFILE-0008 |
| 3 | **Tên kiểm thử** | /profile [Tài khoản CHEF · Desktop 1280px] — Màu thanh tiến độ gói thành viên ở ngưỡng vàng (8 <= daysRemaining <= 30) [UI-PROFILE-0008] |
| 4 | **Mô tả kiểm thử** | Kiểm thử trang hồ sơ cá nhân (/profile) trong ngữ cảnh Tài khoản CHEF · Desktop 1280px: Màu thanh tiến độ gói thành viên ở ngưỡng vàng (8 <= daysRemaining <= 30). |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite dev/preview build qua API Gateway (:8080) hoặc MSW/axios mock cô lập; localStorage sạch trước mỗi case; cookie HttpOnly refresh token bật withCredentials: true; viewport chuẩn 1280x800 (và 360x800 cho responsive). |
| 6 | **Các bước thực hiện** | 1. Khởi tạo phiên (role='CHEF'; viewport=1280x800) và điều hướng tới /profile.<br>2. Thiết lập mock/dữ liệu (subscriptionEndDate còn đúng 15 ngày) và thực hiện: Màu thanh tiến độ gói thành viên ở ngưỡng vàng (8 <= daysRemaining <= 30).<br>3. Xác minh API payload/headers, thông báo role='status'/'alert' và bố cục hiển thị. |
| 7 | **Dữ liệu để kiểm thử** | role='CHEF'; viewport=1280x800; subscriptionEndDate còn đúng 15 ngày |
| 8 | **Kết quả mong đợi** | progressColor trả var(--dp-color-status-mid); hiển thị số ngày còn lại chính xác là 15 ngày. Hiển thị badge role 'CHEF'; UserMenu đồng bộ liên kết Chef Studio (/chef) cùng tên hồ sơ. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu ProfilePage.jsx, MyRecipesPage.jsx, ProtectedRoute.jsx, api.js. |

### 9. UI-PROFILE-0009 — /profile [Tài khoản ADMIN · Desktop 1280px] — Màu thanh tiến độ gói thành viên ở ngưỡng vàng (8 <= daysRemaining <= 30) [UI-PROFILE-0009]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 9 |
| 2 | **ID/Mã kiểm thử** | UI-PROFILE-0009 |
| 3 | **Tên kiểm thử** | /profile [Tài khoản ADMIN · Desktop 1280px] — Màu thanh tiến độ gói thành viên ở ngưỡng vàng (8 <= daysRemaining <= 30) [UI-PROFILE-0009] |
| 4 | **Mô tả kiểm thử** | Kiểm thử trang hồ sơ cá nhân (/profile) trong ngữ cảnh Tài khoản ADMIN · Desktop 1280px: Màu thanh tiến độ gói thành viên ở ngưỡng vàng (8 <= daysRemaining <= 30). |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite dev/preview build qua API Gateway (:8080) hoặc MSW/axios mock cô lập; localStorage sạch trước mỗi case; cookie HttpOnly refresh token bật withCredentials: true; viewport chuẩn 1280x800 (và 360x800 cho responsive). |
| 6 | **Các bước thực hiện** | 1. Khởi tạo phiên (role='ADMIN'; viewport=1280x800) và điều hướng tới /profile.<br>2. Thiết lập mock/dữ liệu (subscriptionEndDate còn đúng 15 ngày) và thực hiện: Màu thanh tiến độ gói thành viên ở ngưỡng vàng (8 <= daysRemaining <= 30).<br>3. Xác minh API payload/headers, thông báo role='status'/'alert' và bố cục hiển thị. |
| 7 | **Dữ liệu để kiểm thử** | role='ADMIN'; viewport=1280x800; subscriptionEndDate còn đúng 15 ngày |
| 8 | **Kết quả mong đợi** | progressColor trả var(--dp-color-status-mid); hiển thị số ngày còn lại chính xác là 15 ngày. Hiển thị badge role 'ADMIN'; UserMenu giữ nguyên quyền truy cập Admin Dashboard (/admin). |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu ProfilePage.jsx, MyRecipesPage.jsx, ProtectedRoute.jsx, api.js. |

### 10. UI-PROFILE-0010 — /profile [Tài khoản MEMBER · Mobile 360x800] — Màu thanh tiến độ gói thành viên ở ngưỡng vàng (8 <= daysRemaining <= 30) [UI-PROFILE-0010]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 10 |
| 2 | **ID/Mã kiểm thử** | UI-PROFILE-0010 |
| 3 | **Tên kiểm thử** | /profile [Tài khoản MEMBER · Mobile 360x800] — Màu thanh tiến độ gói thành viên ở ngưỡng vàng (8 <= daysRemaining <= 30) [UI-PROFILE-0010] |
| 4 | **Mô tả kiểm thử** | Kiểm thử trang hồ sơ cá nhân (/profile) trong ngữ cảnh Tài khoản MEMBER · Mobile 360x800: Màu thanh tiến độ gói thành viên ở ngưỡng vàng (8 <= daysRemaining <= 30). |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite dev/preview build qua API Gateway (:8080) hoặc MSW/axios mock cô lập; localStorage sạch trước mỗi case; cookie HttpOnly refresh token bật withCredentials: true; viewport chuẩn 1280x800 (và 360x800 cho responsive). |
| 6 | **Các bước thực hiện** | 1. Khởi tạo phiên (role='MEMBER'; viewport=360x800) và điều hướng tới /profile.<br>2. Thiết lập mock/dữ liệu (subscriptionEndDate còn đúng 15 ngày) và thực hiện: Màu thanh tiến độ gói thành viên ở ngưỡng vàng (8 <= daysRemaining <= 30).<br>3. Xác minh API payload/headers, thông báo role='status'/'alert' và bố cục hiển thị. |
| 7 | **Dữ liệu để kiểm thử** | role='MEMBER'; viewport=360x800; subscriptionEndDate còn đúng 15 ngày |
| 8 | **Kết quả mong đợi** | progressColor trả var(--dp-color-status-mid); hiển thị số ngày còn lại chính xác là 15 ngày. Bố cục thẻ hồ sơ, đổi mật khẩu và modal gia hạn xếp chồng 1 cột gọn trên 360x800, không tràn ngang. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu ProfilePage.jsx, MyRecipesPage.jsx, ProtectedRoute.jsx, api.js. |

### 11. UI-PROFILE-0011 — /profile [Tài khoản MEMBER · Desktop 1280px] — Màu thanh tiến độ gói thành viên ở ngưỡng đỏ (1 <= daysRemaining <= 7) [UI-PROFILE-0011]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 11 |
| 2 | **ID/Mã kiểm thử** | UI-PROFILE-0011 |
| 3 | **Tên kiểm thử** | /profile [Tài khoản MEMBER · Desktop 1280px] — Màu thanh tiến độ gói thành viên ở ngưỡng đỏ (1 <= daysRemaining <= 7) [UI-PROFILE-0011] |
| 4 | **Mô tả kiểm thử** | Kiểm thử trang hồ sơ cá nhân (/profile) trong ngữ cảnh Tài khoản MEMBER · Desktop 1280px: Màu thanh tiến độ gói thành viên ở ngưỡng đỏ (1 <= daysRemaining <= 7). |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite dev/preview build qua API Gateway (:8080) hoặc MSW/axios mock cô lập; localStorage sạch trước mỗi case; cookie HttpOnly refresh token bật withCredentials: true; viewport chuẩn 1280x800 (và 360x800 cho responsive). |
| 6 | **Các bước thực hiện** | 1. Khởi tạo phiên (role='MEMBER'; viewport=1280x800) và điều hướng tới /profile.<br>2. Thiết lập mock/dữ liệu (subscriptionEndDate còn đúng 5 ngày) và thực hiện: Màu thanh tiến độ gói thành viên ở ngưỡng đỏ (1 <= daysRemaining <= 7).<br>3. Xác minh API payload/headers, thông báo role='status'/'alert' và bố cục hiển thị. |
| 7 | **Dữ liệu để kiểm thử** | role='MEMBER'; viewport=1280x800; subscriptionEndDate còn đúng 5 ngày |
| 8 | **Kết quả mong đợi** | progressColor trả var(--dp-color-status-low); hiển thị cảnh báo sắp hết hạn rõ ràng (5 ngày). Hiển thị badge role 'MEMBER'; UserMenu giữ liên kết My Recipes & Profile, không lộ mục Admin. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu ProfilePage.jsx, MyRecipesPage.jsx, ProtectedRoute.jsx, api.js. |

### 12. UI-PROFILE-0012 — /profile [Tài khoản MEMBER sau F5 Hydrate (/auth/me)] — Màu thanh tiến độ gói thành viên ở ngưỡng đỏ (1 <= daysRemaining <= 7) [UI-PROFILE-0012]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 12 |
| 2 | **ID/Mã kiểm thử** | UI-PROFILE-0012 |
| 3 | **Tên kiểm thử** | /profile [Tài khoản MEMBER sau F5 Hydrate (/auth/me)] — Màu thanh tiến độ gói thành viên ở ngưỡng đỏ (1 <= daysRemaining <= 7) [UI-PROFILE-0012] |
| 4 | **Mô tả kiểm thử** | Kiểm thử trang hồ sơ cá nhân (/profile) trong ngữ cảnh Tài khoản MEMBER sau F5 Hydrate (/auth/me): Màu thanh tiến độ gói thành viên ở ngưỡng đỏ (1 <= daysRemaining <= 7). |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite dev/preview build qua API Gateway (:8080) hoặc MSW/axios mock cô lập; localStorage sạch trước mỗi case; cookie HttpOnly refresh token bật withCredentials: true; viewport chuẩn 1280x800 (và 360x800 cho responsive). |
| 6 | **Các bước thực hiện** | 1. Khởi tạo phiên (role='MEMBER'; hydratedFromStorage=true) và điều hướng tới /profile.<br>2. Thiết lập mock/dữ liệu (subscriptionEndDate còn đúng 5 ngày) và thực hiện: Màu thanh tiến độ gói thành viên ở ngưỡng đỏ (1 <= daysRemaining <= 7).<br>3. Xác minh API payload/headers, thông báo role='status'/'alert' và bố cục hiển thị. |
| 7 | **Dữ liệu để kiểm thử** | role='MEMBER'; hydratedFromStorage=true; subscriptionEndDate còn đúng 5 ngày |
| 8 | **Kết quả mong đợi** | progressColor trả var(--dp-color-status-low); hiển thị cảnh báo sắp hết hạn rõ ràng (5 ngày). Phiên khôi phục qua GET /api/auth/me trước khi nạp /profile, không bị nháy redirect sang /login. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu ProfilePage.jsx, MyRecipesPage.jsx, ProtectedRoute.jsx, api.js. |

### 13. UI-PROFILE-0013 — /profile [Tài khoản CHEF · Desktop 1280px] — Màu thanh tiến độ gói thành viên ở ngưỡng đỏ (1 <= daysRemaining <= 7) [UI-PROFILE-0013]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 13 |
| 2 | **ID/Mã kiểm thử** | UI-PROFILE-0013 |
| 3 | **Tên kiểm thử** | /profile [Tài khoản CHEF · Desktop 1280px] — Màu thanh tiến độ gói thành viên ở ngưỡng đỏ (1 <= daysRemaining <= 7) [UI-PROFILE-0013] |
| 4 | **Mô tả kiểm thử** | Kiểm thử trang hồ sơ cá nhân (/profile) trong ngữ cảnh Tài khoản CHEF · Desktop 1280px: Màu thanh tiến độ gói thành viên ở ngưỡng đỏ (1 <= daysRemaining <= 7). |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite dev/preview build qua API Gateway (:8080) hoặc MSW/axios mock cô lập; localStorage sạch trước mỗi case; cookie HttpOnly refresh token bật withCredentials: true; viewport chuẩn 1280x800 (và 360x800 cho responsive). |
| 6 | **Các bước thực hiện** | 1. Khởi tạo phiên (role='CHEF'; viewport=1280x800) và điều hướng tới /profile.<br>2. Thiết lập mock/dữ liệu (subscriptionEndDate còn đúng 5 ngày) và thực hiện: Màu thanh tiến độ gói thành viên ở ngưỡng đỏ (1 <= daysRemaining <= 7).<br>3. Xác minh API payload/headers, thông báo role='status'/'alert' và bố cục hiển thị. |
| 7 | **Dữ liệu để kiểm thử** | role='CHEF'; viewport=1280x800; subscriptionEndDate còn đúng 5 ngày |
| 8 | **Kết quả mong đợi** | progressColor trả var(--dp-color-status-low); hiển thị cảnh báo sắp hết hạn rõ ràng (5 ngày). Hiển thị badge role 'CHEF'; UserMenu đồng bộ liên kết Chef Studio (/chef) cùng tên hồ sơ. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu ProfilePage.jsx, MyRecipesPage.jsx, ProtectedRoute.jsx, api.js. |

### 14. UI-PROFILE-0014 — /profile [Tài khoản ADMIN · Desktop 1280px] — Màu thanh tiến độ gói thành viên ở ngưỡng đỏ (1 <= daysRemaining <= 7) [UI-PROFILE-0014]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 14 |
| 2 | **ID/Mã kiểm thử** | UI-PROFILE-0014 |
| 3 | **Tên kiểm thử** | /profile [Tài khoản ADMIN · Desktop 1280px] — Màu thanh tiến độ gói thành viên ở ngưỡng đỏ (1 <= daysRemaining <= 7) [UI-PROFILE-0014] |
| 4 | **Mô tả kiểm thử** | Kiểm thử trang hồ sơ cá nhân (/profile) trong ngữ cảnh Tài khoản ADMIN · Desktop 1280px: Màu thanh tiến độ gói thành viên ở ngưỡng đỏ (1 <= daysRemaining <= 7). |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite dev/preview build qua API Gateway (:8080) hoặc MSW/axios mock cô lập; localStorage sạch trước mỗi case; cookie HttpOnly refresh token bật withCredentials: true; viewport chuẩn 1280x800 (và 360x800 cho responsive). |
| 6 | **Các bước thực hiện** | 1. Khởi tạo phiên (role='ADMIN'; viewport=1280x800) và điều hướng tới /profile.<br>2. Thiết lập mock/dữ liệu (subscriptionEndDate còn đúng 5 ngày) và thực hiện: Màu thanh tiến độ gói thành viên ở ngưỡng đỏ (1 <= daysRemaining <= 7).<br>3. Xác minh API payload/headers, thông báo role='status'/'alert' và bố cục hiển thị. |
| 7 | **Dữ liệu để kiểm thử** | role='ADMIN'; viewport=1280x800; subscriptionEndDate còn đúng 5 ngày |
| 8 | **Kết quả mong đợi** | progressColor trả var(--dp-color-status-low); hiển thị cảnh báo sắp hết hạn rõ ràng (5 ngày). Hiển thị badge role 'ADMIN'; UserMenu giữ nguyên quyền truy cập Admin Dashboard (/admin). |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu ProfilePage.jsx, MyRecipesPage.jsx, ProtectedRoute.jsx, api.js. |

### 15. UI-PROFILE-0015 — /profile [Tài khoản MEMBER · Mobile 360x800] — Màu thanh tiến độ gói thành viên ở ngưỡng đỏ (1 <= daysRemaining <= 7) [UI-PROFILE-0015]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 15 |
| 2 | **ID/Mã kiểm thử** | UI-PROFILE-0015 |
| 3 | **Tên kiểm thử** | /profile [Tài khoản MEMBER · Mobile 360x800] — Màu thanh tiến độ gói thành viên ở ngưỡng đỏ (1 <= daysRemaining <= 7) [UI-PROFILE-0015] |
| 4 | **Mô tả kiểm thử** | Kiểm thử trang hồ sơ cá nhân (/profile) trong ngữ cảnh Tài khoản MEMBER · Mobile 360x800: Màu thanh tiến độ gói thành viên ở ngưỡng đỏ (1 <= daysRemaining <= 7). |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite dev/preview build qua API Gateway (:8080) hoặc MSW/axios mock cô lập; localStorage sạch trước mỗi case; cookie HttpOnly refresh token bật withCredentials: true; viewport chuẩn 1280x800 (và 360x800 cho responsive). |
| 6 | **Các bước thực hiện** | 1. Khởi tạo phiên (role='MEMBER'; viewport=360x800) và điều hướng tới /profile.<br>2. Thiết lập mock/dữ liệu (subscriptionEndDate còn đúng 5 ngày) và thực hiện: Màu thanh tiến độ gói thành viên ở ngưỡng đỏ (1 <= daysRemaining <= 7).<br>3. Xác minh API payload/headers, thông báo role='status'/'alert' và bố cục hiển thị. |
| 7 | **Dữ liệu để kiểm thử** | role='MEMBER'; viewport=360x800; subscriptionEndDate còn đúng 5 ngày |
| 8 | **Kết quả mong đợi** | progressColor trả var(--dp-color-status-low); hiển thị cảnh báo sắp hết hạn rõ ràng (5 ngày). Bố cục thẻ hồ sơ, đổi mật khẩu và modal gia hạn xếp chồng 1 cột gọn trên 360x800, không tràn ngang. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu ProfilePage.jsx, MyRecipesPage.jsx, ProtectedRoute.jsx, api.js. |

### 16. UI-PROFILE-0016 — /profile [Tài khoản MEMBER · Desktop 1280px] — Gói thành viên đã hết hạn (daysRemaining = 0, subscriptionEndDate trong quá khứ) [UI-PROFILE-0016]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 16 |
| 2 | **ID/Mã kiểm thử** | UI-PROFILE-0016 |
| 3 | **Tên kiểm thử** | /profile [Tài khoản MEMBER · Desktop 1280px] — Gói thành viên đã hết hạn (daysRemaining = 0, subscriptionEndDate trong quá khứ) [UI-PROFILE-0016] |
| 4 | **Mô tả kiểm thử** | Kiểm thử trang hồ sơ cá nhân (/profile) trong ngữ cảnh Tài khoản MEMBER · Desktop 1280px: Gói thành viên đã hết hạn (daysRemaining = 0, subscriptionEndDate trong quá khứ). |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite dev/preview build qua API Gateway (:8080) hoặc MSW/axios mock cô lập; localStorage sạch trước mỗi case; cookie HttpOnly refresh token bật withCredentials: true; viewport chuẩn 1280x800 (và 360x800 cho responsive). |
| 6 | **Các bước thực hiện** | 1. Khởi tạo phiên (role='MEMBER'; viewport=1280x800) và điều hướng tới /profile.<br>2. Thiết lập mock/dữ liệu (subscriptionEndDate='2025-01-01') và thực hiện: Gói thành viên đã hết hạn (daysRemaining = 0, subscriptionEndDate trong quá khứ).<br>3. Xác minh API payload/headers, thông báo role='status'/'alert' và bố cục hiển thị. |
| 7 | **Dữ liệu để kiểm thử** | role='MEMBER'; viewport=1280x800; subscriptionEndDate='2025-01-01' |
| 8 | **Kết quả mong đợi** | daysRemaining trả 0 (không bị số âm); hiển thị trạng thái hết hạn và nút Renew Subscription nổi bật. Hiển thị badge role 'MEMBER'; UserMenu giữ liên kết My Recipes & Profile, không lộ mục Admin. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu ProfilePage.jsx, MyRecipesPage.jsx, ProtectedRoute.jsx, api.js. |

### 17. UI-PROFILE-0017 — /profile [Tài khoản MEMBER sau F5 Hydrate (/auth/me)] — Gói thành viên đã hết hạn (daysRemaining = 0, subscriptionEndDate trong quá khứ) [UI-PROFILE-0017]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 17 |
| 2 | **ID/Mã kiểm thử** | UI-PROFILE-0017 |
| 3 | **Tên kiểm thử** | /profile [Tài khoản MEMBER sau F5 Hydrate (/auth/me)] — Gói thành viên đã hết hạn (daysRemaining = 0, subscriptionEndDate trong quá khứ) [UI-PROFILE-0017] |
| 4 | **Mô tả kiểm thử** | Kiểm thử trang hồ sơ cá nhân (/profile) trong ngữ cảnh Tài khoản MEMBER sau F5 Hydrate (/auth/me): Gói thành viên đã hết hạn (daysRemaining = 0, subscriptionEndDate trong quá khứ). |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite dev/preview build qua API Gateway (:8080) hoặc MSW/axios mock cô lập; localStorage sạch trước mỗi case; cookie HttpOnly refresh token bật withCredentials: true; viewport chuẩn 1280x800 (và 360x800 cho responsive). |
| 6 | **Các bước thực hiện** | 1. Khởi tạo phiên (role='MEMBER'; hydratedFromStorage=true) và điều hướng tới /profile.<br>2. Thiết lập mock/dữ liệu (subscriptionEndDate='2025-01-01') và thực hiện: Gói thành viên đã hết hạn (daysRemaining = 0, subscriptionEndDate trong quá khứ).<br>3. Xác minh API payload/headers, thông báo role='status'/'alert' và bố cục hiển thị. |
| 7 | **Dữ liệu để kiểm thử** | role='MEMBER'; hydratedFromStorage=true; subscriptionEndDate='2025-01-01' |
| 8 | **Kết quả mong đợi** | daysRemaining trả 0 (không bị số âm); hiển thị trạng thái hết hạn và nút Renew Subscription nổi bật. Phiên khôi phục qua GET /api/auth/me trước khi nạp /profile, không bị nháy redirect sang /login. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu ProfilePage.jsx, MyRecipesPage.jsx, ProtectedRoute.jsx, api.js. |

### 18. UI-PROFILE-0018 — /profile [Tài khoản CHEF · Desktop 1280px] — Gói thành viên đã hết hạn (daysRemaining = 0, subscriptionEndDate trong quá khứ) [UI-PROFILE-0018]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 18 |
| 2 | **ID/Mã kiểm thử** | UI-PROFILE-0018 |
| 3 | **Tên kiểm thử** | /profile [Tài khoản CHEF · Desktop 1280px] — Gói thành viên đã hết hạn (daysRemaining = 0, subscriptionEndDate trong quá khứ) [UI-PROFILE-0018] |
| 4 | **Mô tả kiểm thử** | Kiểm thử trang hồ sơ cá nhân (/profile) trong ngữ cảnh Tài khoản CHEF · Desktop 1280px: Gói thành viên đã hết hạn (daysRemaining = 0, subscriptionEndDate trong quá khứ). |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite dev/preview build qua API Gateway (:8080) hoặc MSW/axios mock cô lập; localStorage sạch trước mỗi case; cookie HttpOnly refresh token bật withCredentials: true; viewport chuẩn 1280x800 (và 360x800 cho responsive). |
| 6 | **Các bước thực hiện** | 1. Khởi tạo phiên (role='CHEF'; viewport=1280x800) và điều hướng tới /profile.<br>2. Thiết lập mock/dữ liệu (subscriptionEndDate='2025-01-01') và thực hiện: Gói thành viên đã hết hạn (daysRemaining = 0, subscriptionEndDate trong quá khứ).<br>3. Xác minh API payload/headers, thông báo role='status'/'alert' và bố cục hiển thị. |
| 7 | **Dữ liệu để kiểm thử** | role='CHEF'; viewport=1280x800; subscriptionEndDate='2025-01-01' |
| 8 | **Kết quả mong đợi** | daysRemaining trả 0 (không bị số âm); hiển thị trạng thái hết hạn và nút Renew Subscription nổi bật. Hiển thị badge role 'CHEF'; UserMenu đồng bộ liên kết Chef Studio (/chef) cùng tên hồ sơ. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu ProfilePage.jsx, MyRecipesPage.jsx, ProtectedRoute.jsx, api.js. |

### 19. UI-PROFILE-0019 — /profile [Tài khoản ADMIN · Desktop 1280px] — Gói thành viên đã hết hạn (daysRemaining = 0, subscriptionEndDate trong quá khứ) [UI-PROFILE-0019]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 19 |
| 2 | **ID/Mã kiểm thử** | UI-PROFILE-0019 |
| 3 | **Tên kiểm thử** | /profile [Tài khoản ADMIN · Desktop 1280px] — Gói thành viên đã hết hạn (daysRemaining = 0, subscriptionEndDate trong quá khứ) [UI-PROFILE-0019] |
| 4 | **Mô tả kiểm thử** | Kiểm thử trang hồ sơ cá nhân (/profile) trong ngữ cảnh Tài khoản ADMIN · Desktop 1280px: Gói thành viên đã hết hạn (daysRemaining = 0, subscriptionEndDate trong quá khứ). |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite dev/preview build qua API Gateway (:8080) hoặc MSW/axios mock cô lập; localStorage sạch trước mỗi case; cookie HttpOnly refresh token bật withCredentials: true; viewport chuẩn 1280x800 (và 360x800 cho responsive). |
| 6 | **Các bước thực hiện** | 1. Khởi tạo phiên (role='ADMIN'; viewport=1280x800) và điều hướng tới /profile.<br>2. Thiết lập mock/dữ liệu (subscriptionEndDate='2025-01-01') và thực hiện: Gói thành viên đã hết hạn (daysRemaining = 0, subscriptionEndDate trong quá khứ).<br>3. Xác minh API payload/headers, thông báo role='status'/'alert' và bố cục hiển thị. |
| 7 | **Dữ liệu để kiểm thử** | role='ADMIN'; viewport=1280x800; subscriptionEndDate='2025-01-01' |
| 8 | **Kết quả mong đợi** | daysRemaining trả 0 (không bị số âm); hiển thị trạng thái hết hạn và nút Renew Subscription nổi bật. Hiển thị badge role 'ADMIN'; UserMenu giữ nguyên quyền truy cập Admin Dashboard (/admin). |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu ProfilePage.jsx, MyRecipesPage.jsx, ProtectedRoute.jsx, api.js. |

### 20. UI-PROFILE-0020 — /profile [Tài khoản MEMBER · Mobile 360x800] — Gói thành viên đã hết hạn (daysRemaining = 0, subscriptionEndDate trong quá khứ) [UI-PROFILE-0020]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 20 |
| 2 | **ID/Mã kiểm thử** | UI-PROFILE-0020 |
| 3 | **Tên kiểm thử** | /profile [Tài khoản MEMBER · Mobile 360x800] — Gói thành viên đã hết hạn (daysRemaining = 0, subscriptionEndDate trong quá khứ) [UI-PROFILE-0020] |
| 4 | **Mô tả kiểm thử** | Kiểm thử trang hồ sơ cá nhân (/profile) trong ngữ cảnh Tài khoản MEMBER · Mobile 360x800: Gói thành viên đã hết hạn (daysRemaining = 0, subscriptionEndDate trong quá khứ). |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite dev/preview build qua API Gateway (:8080) hoặc MSW/axios mock cô lập; localStorage sạch trước mỗi case; cookie HttpOnly refresh token bật withCredentials: true; viewport chuẩn 1280x800 (và 360x800 cho responsive). |
| 6 | **Các bước thực hiện** | 1. Khởi tạo phiên (role='MEMBER'; viewport=360x800) và điều hướng tới /profile.<br>2. Thiết lập mock/dữ liệu (subscriptionEndDate='2025-01-01') và thực hiện: Gói thành viên đã hết hạn (daysRemaining = 0, subscriptionEndDate trong quá khứ).<br>3. Xác minh API payload/headers, thông báo role='status'/'alert' và bố cục hiển thị. |
| 7 | **Dữ liệu để kiểm thử** | role='MEMBER'; viewport=360x800; subscriptionEndDate='2025-01-01' |
| 8 | **Kết quả mong đợi** | daysRemaining trả 0 (không bị số âm); hiển thị trạng thái hết hạn và nút Renew Subscription nổi bật. Bố cục thẻ hồ sơ, đổi mật khẩu và modal gia hạn xếp chồng 1 cột gọn trên 360x800, không tràn ngang. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu ProfilePage.jsx, MyRecipesPage.jsx, ProtectedRoute.jsx, api.js. |

### 21. UI-PROFILE-0021 — /profile [Tài khoản MEMBER · Desktop 1280px] — Hiển thị gói MONTHLY ('Monthly Pass', '$10 / mo') và trường hợp chưa có gói ('Standard Member', '—') [UI-PROFILE-0021]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 21 |
| 2 | **ID/Mã kiểm thử** | UI-PROFILE-0021 |
| 3 | **Tên kiểm thử** | /profile [Tài khoản MEMBER · Desktop 1280px] — Hiển thị gói MONTHLY ('Monthly Pass', '$10 / mo') và trường hợp chưa có gói ('Standard Member', '—') [UI-PROFILE-0021] |
| 4 | **Mô tả kiểm thử** | Kiểm thử trang hồ sơ cá nhân (/profile) trong ngữ cảnh Tài khoản MEMBER · Desktop 1280px: Hiển thị gói MONTHLY ('Monthly Pass', '$10 / mo') và trường hợp chưa có gói ('Standard Member', '—'). |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite dev/preview build qua API Gateway (:8080) hoặc MSW/axios mock cô lập; localStorage sạch trước mỗi case; cookie HttpOnly refresh token bật withCredentials: true; viewport chuẩn 1280x800 (và 360x800 cho responsive). |
| 6 | **Các bước thực hiện** | 1. Khởi tạo phiên (role='MEMBER'; viewport=1280x800) và điều hướng tới /profile.<br>2. Thiết lập mock/dữ liệu (subscriptionType='MONTHLY' vs null) và thực hiện: Hiển thị gói MONTHLY ('Monthly Pass', '$10 / mo') và trường hợp chưa có gói ('Standard Member', '—').<br>3. Xác minh API payload/headers, thông báo role='status'/'alert' và bố cục hiển thị. |
| 7 | **Dữ liệu để kiểm thử** | role='MEMBER'; viewport=1280x800; subscriptionType='MONTHLY' vs null |
| 8 | **Kết quả mong đợi** | planLabel và planPrice khớp chính xác helper ProfilePage.jsx L8-18 cho từng giá trị subscriptionType. Hiển thị badge role 'MEMBER'; UserMenu giữ liên kết My Recipes & Profile, không lộ mục Admin. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu ProfilePage.jsx, MyRecipesPage.jsx, ProtectedRoute.jsx, api.js. |

### 22. UI-PROFILE-0022 — /profile [Tài khoản MEMBER sau F5 Hydrate (/auth/me)] — Hiển thị gói MONTHLY ('Monthly Pass', '$10 / mo') và trường hợp chưa có gói ('Standard Member', '—') [UI-PROFILE-0022]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 22 |
| 2 | **ID/Mã kiểm thử** | UI-PROFILE-0022 |
| 3 | **Tên kiểm thử** | /profile [Tài khoản MEMBER sau F5 Hydrate (/auth/me)] — Hiển thị gói MONTHLY ('Monthly Pass', '$10 / mo') và trường hợp chưa có gói ('Standard Member', '—') [UI-PROFILE-0022] |
| 4 | **Mô tả kiểm thử** | Kiểm thử trang hồ sơ cá nhân (/profile) trong ngữ cảnh Tài khoản MEMBER sau F5 Hydrate (/auth/me): Hiển thị gói MONTHLY ('Monthly Pass', '$10 / mo') và trường hợp chưa có gói ('Standard Member', '—'). |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite dev/preview build qua API Gateway (:8080) hoặc MSW/axios mock cô lập; localStorage sạch trước mỗi case; cookie HttpOnly refresh token bật withCredentials: true; viewport chuẩn 1280x800 (và 360x800 cho responsive). |
| 6 | **Các bước thực hiện** | 1. Khởi tạo phiên (role='MEMBER'; hydratedFromStorage=true) và điều hướng tới /profile.<br>2. Thiết lập mock/dữ liệu (subscriptionType='MONTHLY' vs null) và thực hiện: Hiển thị gói MONTHLY ('Monthly Pass', '$10 / mo') và trường hợp chưa có gói ('Standard Member', '—').<br>3. Xác minh API payload/headers, thông báo role='status'/'alert' và bố cục hiển thị. |
| 7 | **Dữ liệu để kiểm thử** | role='MEMBER'; hydratedFromStorage=true; subscriptionType='MONTHLY' vs null |
| 8 | **Kết quả mong đợi** | planLabel và planPrice khớp chính xác helper ProfilePage.jsx L8-18 cho từng giá trị subscriptionType. Phiên khôi phục qua GET /api/auth/me trước khi nạp /profile, không bị nháy redirect sang /login. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu ProfilePage.jsx, MyRecipesPage.jsx, ProtectedRoute.jsx, api.js. |

### 23. UI-PROFILE-0023 — /profile [Tài khoản CHEF · Desktop 1280px] — Hiển thị gói MONTHLY ('Monthly Pass', '$10 / mo') và trường hợp chưa có gói ('Standard Member', '—') [UI-PROFILE-0023]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 23 |
| 2 | **ID/Mã kiểm thử** | UI-PROFILE-0023 |
| 3 | **Tên kiểm thử** | /profile [Tài khoản CHEF · Desktop 1280px] — Hiển thị gói MONTHLY ('Monthly Pass', '$10 / mo') và trường hợp chưa có gói ('Standard Member', '—') [UI-PROFILE-0023] |
| 4 | **Mô tả kiểm thử** | Kiểm thử trang hồ sơ cá nhân (/profile) trong ngữ cảnh Tài khoản CHEF · Desktop 1280px: Hiển thị gói MONTHLY ('Monthly Pass', '$10 / mo') và trường hợp chưa có gói ('Standard Member', '—'). |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite dev/preview build qua API Gateway (:8080) hoặc MSW/axios mock cô lập; localStorage sạch trước mỗi case; cookie HttpOnly refresh token bật withCredentials: true; viewport chuẩn 1280x800 (và 360x800 cho responsive). |
| 6 | **Các bước thực hiện** | 1. Khởi tạo phiên (role='CHEF'; viewport=1280x800) và điều hướng tới /profile.<br>2. Thiết lập mock/dữ liệu (subscriptionType='MONTHLY' vs null) và thực hiện: Hiển thị gói MONTHLY ('Monthly Pass', '$10 / mo') và trường hợp chưa có gói ('Standard Member', '—').<br>3. Xác minh API payload/headers, thông báo role='status'/'alert' và bố cục hiển thị. |
| 7 | **Dữ liệu để kiểm thử** | role='CHEF'; viewport=1280x800; subscriptionType='MONTHLY' vs null |
| 8 | **Kết quả mong đợi** | planLabel và planPrice khớp chính xác helper ProfilePage.jsx L8-18 cho từng giá trị subscriptionType. Hiển thị badge role 'CHEF'; UserMenu đồng bộ liên kết Chef Studio (/chef) cùng tên hồ sơ. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu ProfilePage.jsx, MyRecipesPage.jsx, ProtectedRoute.jsx, api.js. |

### 24. UI-PROFILE-0024 — /profile [Tài khoản ADMIN · Desktop 1280px] — Hiển thị gói MONTHLY ('Monthly Pass', '$10 / mo') và trường hợp chưa có gói ('Standard Member', '—') [UI-PROFILE-0024]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 24 |
| 2 | **ID/Mã kiểm thử** | UI-PROFILE-0024 |
| 3 | **Tên kiểm thử** | /profile [Tài khoản ADMIN · Desktop 1280px] — Hiển thị gói MONTHLY ('Monthly Pass', '$10 / mo') và trường hợp chưa có gói ('Standard Member', '—') [UI-PROFILE-0024] |
| 4 | **Mô tả kiểm thử** | Kiểm thử trang hồ sơ cá nhân (/profile) trong ngữ cảnh Tài khoản ADMIN · Desktop 1280px: Hiển thị gói MONTHLY ('Monthly Pass', '$10 / mo') và trường hợp chưa có gói ('Standard Member', '—'). |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite dev/preview build qua API Gateway (:8080) hoặc MSW/axios mock cô lập; localStorage sạch trước mỗi case; cookie HttpOnly refresh token bật withCredentials: true; viewport chuẩn 1280x800 (và 360x800 cho responsive). |
| 6 | **Các bước thực hiện** | 1. Khởi tạo phiên (role='ADMIN'; viewport=1280x800) và điều hướng tới /profile.<br>2. Thiết lập mock/dữ liệu (subscriptionType='MONTHLY' vs null) và thực hiện: Hiển thị gói MONTHLY ('Monthly Pass', '$10 / mo') và trường hợp chưa có gói ('Standard Member', '—').<br>3. Xác minh API payload/headers, thông báo role='status'/'alert' và bố cục hiển thị. |
| 7 | **Dữ liệu để kiểm thử** | role='ADMIN'; viewport=1280x800; subscriptionType='MONTHLY' vs null |
| 8 | **Kết quả mong đợi** | planLabel và planPrice khớp chính xác helper ProfilePage.jsx L8-18 cho từng giá trị subscriptionType. Hiển thị badge role 'ADMIN'; UserMenu giữ nguyên quyền truy cập Admin Dashboard (/admin). |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu ProfilePage.jsx, MyRecipesPage.jsx, ProtectedRoute.jsx, api.js. |

### 25. UI-PROFILE-0025 — /profile [Tài khoản MEMBER · Mobile 360x800] — Hiển thị gói MONTHLY ('Monthly Pass', '$10 / mo') và trường hợp chưa có gói ('Standard Member', '—') [UI-PROFILE-0025]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 25 |
| 2 | **ID/Mã kiểm thử** | UI-PROFILE-0025 |
| 3 | **Tên kiểm thử** | /profile [Tài khoản MEMBER · Mobile 360x800] — Hiển thị gói MONTHLY ('Monthly Pass', '$10 / mo') và trường hợp chưa có gói ('Standard Member', '—') [UI-PROFILE-0025] |
| 4 | **Mô tả kiểm thử** | Kiểm thử trang hồ sơ cá nhân (/profile) trong ngữ cảnh Tài khoản MEMBER · Mobile 360x800: Hiển thị gói MONTHLY ('Monthly Pass', '$10 / mo') và trường hợp chưa có gói ('Standard Member', '—'). |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite dev/preview build qua API Gateway (:8080) hoặc MSW/axios mock cô lập; localStorage sạch trước mỗi case; cookie HttpOnly refresh token bật withCredentials: true; viewport chuẩn 1280x800 (và 360x800 cho responsive). |
| 6 | **Các bước thực hiện** | 1. Khởi tạo phiên (role='MEMBER'; viewport=360x800) và điều hướng tới /profile.<br>2. Thiết lập mock/dữ liệu (subscriptionType='MONTHLY' vs null) và thực hiện: Hiển thị gói MONTHLY ('Monthly Pass', '$10 / mo') và trường hợp chưa có gói ('Standard Member', '—').<br>3. Xác minh API payload/headers, thông báo role='status'/'alert' và bố cục hiển thị. |
| 7 | **Dữ liệu để kiểm thử** | role='MEMBER'; viewport=360x800; subscriptionType='MONTHLY' vs null |
| 8 | **Kết quả mong đợi** | planLabel và planPrice khớp chính xác helper ProfilePage.jsx L8-18 cho từng giá trị subscriptionType. Bố cục thẻ hồ sơ, đổi mật khẩu và modal gia hạn xếp chồng 1 cột gọn trên 360x800, không tràn ngang. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu ProfilePage.jsx, MyRecipesPage.jsx, ProtectedRoute.jsx, api.js. |

### 26. UI-PROFILE-0026 — /profile [Tài khoản MEMBER · Desktop 1280px] — Lỗi tải GET /api/users/profile (500/Network Error) hiển thị thông báo thân thiện [UI-PROFILE-0026]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 26 |
| 2 | **ID/Mã kiểm thử** | UI-PROFILE-0026 |
| 3 | **Tên kiểm thử** | /profile [Tài khoản MEMBER · Desktop 1280px] — Lỗi tải GET /api/users/profile (500/Network Error) hiển thị thông báo thân thiện [UI-PROFILE-0026] |
| 4 | **Mô tả kiểm thử** | Kiểm thử trang hồ sơ cá nhân (/profile) trong ngữ cảnh Tài khoản MEMBER · Desktop 1280px: Lỗi tải GET /api/users/profile (500/Network Error) hiển thị thông báo thân thiện. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite dev/preview build qua API Gateway (:8080) hoặc MSW/axios mock cô lập; localStorage sạch trước mỗi case; cookie HttpOnly refresh token bật withCredentials: true; viewport chuẩn 1280x800 (và 360x800 cho responsive). |
| 6 | **Các bước thực hiện** | 1. Khởi tạo phiên (role='MEMBER'; viewport=1280x800) và điều hướng tới /profile.<br>2. Thiết lập mock/dữ liệu (GET /users/profile -> 500) và thực hiện: Lỗi tải GET /api/users/profile (500/Network Error) hiển thị thông báo thân thiện.<br>3. Xác minh API payload/headers, thông báo role='status'/'alert' và bố cục hiển thị. |
| 7 | **Dữ liệu để kiểm thử** | role='MEMBER'; viewport=1280x800; GET /users/profile -> 500 |
| 8 | **Kết quả mong đợi** | Hiển thị 'Unable to load your profile. Please try again.'; tắt loading spinner, không crash trang. Hiển thị badge role 'MEMBER'; UserMenu giữ liên kết My Recipes & Profile, không lộ mục Admin. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu ProfilePage.jsx, MyRecipesPage.jsx, ProtectedRoute.jsx, api.js. |

### 27. UI-PROFILE-0027 — /profile [Tài khoản MEMBER sau F5 Hydrate (/auth/me)] — Lỗi tải GET /api/users/profile (500/Network Error) hiển thị thông báo thân thiện [UI-PROFILE-0027]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 27 |
| 2 | **ID/Mã kiểm thử** | UI-PROFILE-0027 |
| 3 | **Tên kiểm thử** | /profile [Tài khoản MEMBER sau F5 Hydrate (/auth/me)] — Lỗi tải GET /api/users/profile (500/Network Error) hiển thị thông báo thân thiện [UI-PROFILE-0027] |
| 4 | **Mô tả kiểm thử** | Kiểm thử trang hồ sơ cá nhân (/profile) trong ngữ cảnh Tài khoản MEMBER sau F5 Hydrate (/auth/me): Lỗi tải GET /api/users/profile (500/Network Error) hiển thị thông báo thân thiện. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite dev/preview build qua API Gateway (:8080) hoặc MSW/axios mock cô lập; localStorage sạch trước mỗi case; cookie HttpOnly refresh token bật withCredentials: true; viewport chuẩn 1280x800 (và 360x800 cho responsive). |
| 6 | **Các bước thực hiện** | 1. Khởi tạo phiên (role='MEMBER'; hydratedFromStorage=true) và điều hướng tới /profile.<br>2. Thiết lập mock/dữ liệu (GET /users/profile -> 500) và thực hiện: Lỗi tải GET /api/users/profile (500/Network Error) hiển thị thông báo thân thiện.<br>3. Xác minh API payload/headers, thông báo role='status'/'alert' và bố cục hiển thị. |
| 7 | **Dữ liệu để kiểm thử** | role='MEMBER'; hydratedFromStorage=true; GET /users/profile -> 500 |
| 8 | **Kết quả mong đợi** | Hiển thị 'Unable to load your profile. Please try again.'; tắt loading spinner, không crash trang. Phiên khôi phục qua GET /api/auth/me trước khi nạp /profile, không bị nháy redirect sang /login. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu ProfilePage.jsx, MyRecipesPage.jsx, ProtectedRoute.jsx, api.js. |

### 28. UI-PROFILE-0028 — /profile [Tài khoản CHEF · Desktop 1280px] — Lỗi tải GET /api/users/profile (500/Network Error) hiển thị thông báo thân thiện [UI-PROFILE-0028]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 28 |
| 2 | **ID/Mã kiểm thử** | UI-PROFILE-0028 |
| 3 | **Tên kiểm thử** | /profile [Tài khoản CHEF · Desktop 1280px] — Lỗi tải GET /api/users/profile (500/Network Error) hiển thị thông báo thân thiện [UI-PROFILE-0028] |
| 4 | **Mô tả kiểm thử** | Kiểm thử trang hồ sơ cá nhân (/profile) trong ngữ cảnh Tài khoản CHEF · Desktop 1280px: Lỗi tải GET /api/users/profile (500/Network Error) hiển thị thông báo thân thiện. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite dev/preview build qua API Gateway (:8080) hoặc MSW/axios mock cô lập; localStorage sạch trước mỗi case; cookie HttpOnly refresh token bật withCredentials: true; viewport chuẩn 1280x800 (và 360x800 cho responsive). |
| 6 | **Các bước thực hiện** | 1. Khởi tạo phiên (role='CHEF'; viewport=1280x800) và điều hướng tới /profile.<br>2. Thiết lập mock/dữ liệu (GET /users/profile -> 500) và thực hiện: Lỗi tải GET /api/users/profile (500/Network Error) hiển thị thông báo thân thiện.<br>3. Xác minh API payload/headers, thông báo role='status'/'alert' và bố cục hiển thị. |
| 7 | **Dữ liệu để kiểm thử** | role='CHEF'; viewport=1280x800; GET /users/profile -> 500 |
| 8 | **Kết quả mong đợi** | Hiển thị 'Unable to load your profile. Please try again.'; tắt loading spinner, không crash trang. Hiển thị badge role 'CHEF'; UserMenu đồng bộ liên kết Chef Studio (/chef) cùng tên hồ sơ. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu ProfilePage.jsx, MyRecipesPage.jsx, ProtectedRoute.jsx, api.js. |

### 29. UI-PROFILE-0029 — /profile [Tài khoản ADMIN · Desktop 1280px] — Lỗi tải GET /api/users/profile (500/Network Error) hiển thị thông báo thân thiện [UI-PROFILE-0029]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 29 |
| 2 | **ID/Mã kiểm thử** | UI-PROFILE-0029 |
| 3 | **Tên kiểm thử** | /profile [Tài khoản ADMIN · Desktop 1280px] — Lỗi tải GET /api/users/profile (500/Network Error) hiển thị thông báo thân thiện [UI-PROFILE-0029] |
| 4 | **Mô tả kiểm thử** | Kiểm thử trang hồ sơ cá nhân (/profile) trong ngữ cảnh Tài khoản ADMIN · Desktop 1280px: Lỗi tải GET /api/users/profile (500/Network Error) hiển thị thông báo thân thiện. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite dev/preview build qua API Gateway (:8080) hoặc MSW/axios mock cô lập; localStorage sạch trước mỗi case; cookie HttpOnly refresh token bật withCredentials: true; viewport chuẩn 1280x800 (và 360x800 cho responsive). |
| 6 | **Các bước thực hiện** | 1. Khởi tạo phiên (role='ADMIN'; viewport=1280x800) và điều hướng tới /profile.<br>2. Thiết lập mock/dữ liệu (GET /users/profile -> 500) và thực hiện: Lỗi tải GET /api/users/profile (500/Network Error) hiển thị thông báo thân thiện.<br>3. Xác minh API payload/headers, thông báo role='status'/'alert' và bố cục hiển thị. |
| 7 | **Dữ liệu để kiểm thử** | role='ADMIN'; viewport=1280x800; GET /users/profile -> 500 |
| 8 | **Kết quả mong đợi** | Hiển thị 'Unable to load your profile. Please try again.'; tắt loading spinner, không crash trang. Hiển thị badge role 'ADMIN'; UserMenu giữ nguyên quyền truy cập Admin Dashboard (/admin). |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu ProfilePage.jsx, MyRecipesPage.jsx, ProtectedRoute.jsx, api.js. |

### 30. UI-PROFILE-0030 — /profile [Tài khoản MEMBER · Mobile 360x800] — Lỗi tải GET /api/users/profile (500/Network Error) hiển thị thông báo thân thiện [UI-PROFILE-0030]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 30 |
| 2 | **ID/Mã kiểm thử** | UI-PROFILE-0030 |
| 3 | **Tên kiểm thử** | /profile [Tài khoản MEMBER · Mobile 360x800] — Lỗi tải GET /api/users/profile (500/Network Error) hiển thị thông báo thân thiện [UI-PROFILE-0030] |
| 4 | **Mô tả kiểm thử** | Kiểm thử trang hồ sơ cá nhân (/profile) trong ngữ cảnh Tài khoản MEMBER · Mobile 360x800: Lỗi tải GET /api/users/profile (500/Network Error) hiển thị thông báo thân thiện. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite dev/preview build qua API Gateway (:8080) hoặc MSW/axios mock cô lập; localStorage sạch trước mỗi case; cookie HttpOnly refresh token bật withCredentials: true; viewport chuẩn 1280x800 (và 360x800 cho responsive). |
| 6 | **Các bước thực hiện** | 1. Khởi tạo phiên (role='MEMBER'; viewport=360x800) và điều hướng tới /profile.<br>2. Thiết lập mock/dữ liệu (GET /users/profile -> 500) và thực hiện: Lỗi tải GET /api/users/profile (500/Network Error) hiển thị thông báo thân thiện.<br>3. Xác minh API payload/headers, thông báo role='status'/'alert' và bố cục hiển thị. |
| 7 | **Dữ liệu để kiểm thử** | role='MEMBER'; viewport=360x800; GET /users/profile -> 500 |
| 8 | **Kết quả mong đợi** | Hiển thị 'Unable to load your profile. Please try again.'; tắt loading spinner, không crash trang. Bố cục thẻ hồ sơ, đổi mật khẩu và modal gia hạn xếp chồng 1 cột gọn trên 360x800, không tràn ngang. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu ProfilePage.jsx, MyRecipesPage.jsx, ProtectedRoute.jsx, api.js. |

### 31. UI-PROFILE-0031 — /profile [Tài khoản MEMBER · Desktop 1280px] — Cập nhật hồ sơ hợp lệ (fullName & phone) đồng bộ ngay với AuthContext.updateUser() [UI-PROFILE-0031]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 31 |
| 2 | **ID/Mã kiểm thử** | UI-PROFILE-0031 |
| 3 | **Tên kiểm thử** | /profile [Tài khoản MEMBER · Desktop 1280px] — Cập nhật hồ sơ hợp lệ (fullName & phone) đồng bộ ngay với AuthContext.updateUser() [UI-PROFILE-0031] |
| 4 | **Mô tả kiểm thử** | Kiểm thử trang hồ sơ cá nhân (/profile) trong ngữ cảnh Tài khoản MEMBER · Desktop 1280px: Cập nhật hồ sơ hợp lệ (fullName & phone) đồng bộ ngay với AuthContext.updateUser(). |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite dev/preview build qua API Gateway (:8080) hoặc MSW/axios mock cô lập; localStorage sạch trước mỗi case; cookie HttpOnly refresh token bật withCredentials: true; viewport chuẩn 1280x800 (và 360x800 cho responsive). |
| 6 | **Các bước thực hiện** | 1. Khởi tạo phiên (role='MEMBER'; viewport=1280x800) và điều hướng tới /profile.<br>2. Thiết lập mock/dữ liệu (PUT /users/profile {fullName:'Eleanor Vance Updated', phone:'+1 555-9999'} -> 200) và thực hiện: Cập nhật hồ sơ hợp lệ (fullName & phone) đồng bộ ngay với AuthContext.updateUser().<br>3. Xác minh API payload/headers, thông báo role='status'/'alert' và bố cục hiển thị. |
| 7 | **Dữ liệu để kiểm thử** | role='MEMBER'; viewport=1280x800; PUT /users/profile {fullName:'Eleanor Vance Updated', phone:'+1 555-9999'} -> 200 |
| 8 | **Kết quả mong đợi** | Hiện 'Profile updated successfully!' trong role='status'; Navbar/UserMenu cập nhật tên mới ngay lập tức không cần F5. Hiển thị badge role 'MEMBER'; UserMenu giữ liên kết My Recipes & Profile, không lộ mục Admin. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu ProfilePage.jsx, MyRecipesPage.jsx, ProtectedRoute.jsx, api.js. |

### 32. UI-PROFILE-0032 — /profile [Tài khoản MEMBER sau F5 Hydrate (/auth/me)] — Cập nhật hồ sơ hợp lệ (fullName & phone) đồng bộ ngay với AuthContext.updateUser() [UI-PROFILE-0032]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 32 |
| 2 | **ID/Mã kiểm thử** | UI-PROFILE-0032 |
| 3 | **Tên kiểm thử** | /profile [Tài khoản MEMBER sau F5 Hydrate (/auth/me)] — Cập nhật hồ sơ hợp lệ (fullName & phone) đồng bộ ngay với AuthContext.updateUser() [UI-PROFILE-0032] |
| 4 | **Mô tả kiểm thử** | Kiểm thử trang hồ sơ cá nhân (/profile) trong ngữ cảnh Tài khoản MEMBER sau F5 Hydrate (/auth/me): Cập nhật hồ sơ hợp lệ (fullName & phone) đồng bộ ngay với AuthContext.updateUser(). |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite dev/preview build qua API Gateway (:8080) hoặc MSW/axios mock cô lập; localStorage sạch trước mỗi case; cookie HttpOnly refresh token bật withCredentials: true; viewport chuẩn 1280x800 (và 360x800 cho responsive). |
| 6 | **Các bước thực hiện** | 1. Khởi tạo phiên (role='MEMBER'; hydratedFromStorage=true) và điều hướng tới /profile.<br>2. Thiết lập mock/dữ liệu (PUT /users/profile {fullName:'Eleanor Vance Updated', phone:'+1 555-9999'} -> 200) và thực hiện: Cập nhật hồ sơ hợp lệ (fullName & phone) đồng bộ ngay với AuthContext.updateUser().<br>3. Xác minh API payload/headers, thông báo role='status'/'alert' và bố cục hiển thị. |
| 7 | **Dữ liệu để kiểm thử** | role='MEMBER'; hydratedFromStorage=true; PUT /users/profile {fullName:'Eleanor Vance Updated', phone:'+1 555-9999'} -> 200 |
| 8 | **Kết quả mong đợi** | Hiện 'Profile updated successfully!' trong role='status'; Navbar/UserMenu cập nhật tên mới ngay lập tức không cần F5. Phiên khôi phục qua GET /api/auth/me trước khi nạp /profile, không bị nháy redirect sang /login. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu ProfilePage.jsx, MyRecipesPage.jsx, ProtectedRoute.jsx, api.js. |

### 33. UI-PROFILE-0033 — /profile [Tài khoản CHEF · Desktop 1280px] — Cập nhật hồ sơ hợp lệ (fullName & phone) đồng bộ ngay với AuthContext.updateUser() [UI-PROFILE-0033]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 33 |
| 2 | **ID/Mã kiểm thử** | UI-PROFILE-0033 |
| 3 | **Tên kiểm thử** | /profile [Tài khoản CHEF · Desktop 1280px] — Cập nhật hồ sơ hợp lệ (fullName & phone) đồng bộ ngay với AuthContext.updateUser() [UI-PROFILE-0033] |
| 4 | **Mô tả kiểm thử** | Kiểm thử trang hồ sơ cá nhân (/profile) trong ngữ cảnh Tài khoản CHEF · Desktop 1280px: Cập nhật hồ sơ hợp lệ (fullName & phone) đồng bộ ngay với AuthContext.updateUser(). |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite dev/preview build qua API Gateway (:8080) hoặc MSW/axios mock cô lập; localStorage sạch trước mỗi case; cookie HttpOnly refresh token bật withCredentials: true; viewport chuẩn 1280x800 (và 360x800 cho responsive). |
| 6 | **Các bước thực hiện** | 1. Khởi tạo phiên (role='CHEF'; viewport=1280x800) và điều hướng tới /profile.<br>2. Thiết lập mock/dữ liệu (PUT /users/profile {fullName:'Eleanor Vance Updated', phone:'+1 555-9999'} -> 200) và thực hiện: Cập nhật hồ sơ hợp lệ (fullName & phone) đồng bộ ngay với AuthContext.updateUser().<br>3. Xác minh API payload/headers, thông báo role='status'/'alert' và bố cục hiển thị. |
| 7 | **Dữ liệu để kiểm thử** | role='CHEF'; viewport=1280x800; PUT /users/profile {fullName:'Eleanor Vance Updated', phone:'+1 555-9999'} -> 200 |
| 8 | **Kết quả mong đợi** | Hiện 'Profile updated successfully!' trong role='status'; Navbar/UserMenu cập nhật tên mới ngay lập tức không cần F5. Hiển thị badge role 'CHEF'; UserMenu đồng bộ liên kết Chef Studio (/chef) cùng tên hồ sơ. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu ProfilePage.jsx, MyRecipesPage.jsx, ProtectedRoute.jsx, api.js. |

### 34. UI-PROFILE-0034 — /profile [Tài khoản ADMIN · Desktop 1280px] — Cập nhật hồ sơ hợp lệ (fullName & phone) đồng bộ ngay với AuthContext.updateUser() [UI-PROFILE-0034]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 34 |
| 2 | **ID/Mã kiểm thử** | UI-PROFILE-0034 |
| 3 | **Tên kiểm thử** | /profile [Tài khoản ADMIN · Desktop 1280px] — Cập nhật hồ sơ hợp lệ (fullName & phone) đồng bộ ngay với AuthContext.updateUser() [UI-PROFILE-0034] |
| 4 | **Mô tả kiểm thử** | Kiểm thử trang hồ sơ cá nhân (/profile) trong ngữ cảnh Tài khoản ADMIN · Desktop 1280px: Cập nhật hồ sơ hợp lệ (fullName & phone) đồng bộ ngay với AuthContext.updateUser(). |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite dev/preview build qua API Gateway (:8080) hoặc MSW/axios mock cô lập; localStorage sạch trước mỗi case; cookie HttpOnly refresh token bật withCredentials: true; viewport chuẩn 1280x800 (và 360x800 cho responsive). |
| 6 | **Các bước thực hiện** | 1. Khởi tạo phiên (role='ADMIN'; viewport=1280x800) và điều hướng tới /profile.<br>2. Thiết lập mock/dữ liệu (PUT /users/profile {fullName:'Eleanor Vance Updated', phone:'+1 555-9999'} -> 200) và thực hiện: Cập nhật hồ sơ hợp lệ (fullName & phone) đồng bộ ngay với AuthContext.updateUser().<br>3. Xác minh API payload/headers, thông báo role='status'/'alert' và bố cục hiển thị. |
| 7 | **Dữ liệu để kiểm thử** | role='ADMIN'; viewport=1280x800; PUT /users/profile {fullName:'Eleanor Vance Updated', phone:'+1 555-9999'} -> 200 |
| 8 | **Kết quả mong đợi** | Hiện 'Profile updated successfully!' trong role='status'; Navbar/UserMenu cập nhật tên mới ngay lập tức không cần F5. Hiển thị badge role 'ADMIN'; UserMenu giữ nguyên quyền truy cập Admin Dashboard (/admin). |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu ProfilePage.jsx, MyRecipesPage.jsx, ProtectedRoute.jsx, api.js. |

### 35. UI-PROFILE-0035 — /profile [Tài khoản MEMBER · Mobile 360x800] — Cập nhật hồ sơ hợp lệ (fullName & phone) đồng bộ ngay với AuthContext.updateUser() [UI-PROFILE-0035]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 35 |
| 2 | **ID/Mã kiểm thử** | UI-PROFILE-0035 |
| 3 | **Tên kiểm thử** | /profile [Tài khoản MEMBER · Mobile 360x800] — Cập nhật hồ sơ hợp lệ (fullName & phone) đồng bộ ngay với AuthContext.updateUser() [UI-PROFILE-0035] |
| 4 | **Mô tả kiểm thử** | Kiểm thử trang hồ sơ cá nhân (/profile) trong ngữ cảnh Tài khoản MEMBER · Mobile 360x800: Cập nhật hồ sơ hợp lệ (fullName & phone) đồng bộ ngay với AuthContext.updateUser(). |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite dev/preview build qua API Gateway (:8080) hoặc MSW/axios mock cô lập; localStorage sạch trước mỗi case; cookie HttpOnly refresh token bật withCredentials: true; viewport chuẩn 1280x800 (và 360x800 cho responsive). |
| 6 | **Các bước thực hiện** | 1. Khởi tạo phiên (role='MEMBER'; viewport=360x800) và điều hướng tới /profile.<br>2. Thiết lập mock/dữ liệu (PUT /users/profile {fullName:'Eleanor Vance Updated', phone:'+1 555-9999'} -> 200) và thực hiện: Cập nhật hồ sơ hợp lệ (fullName & phone) đồng bộ ngay với AuthContext.updateUser().<br>3. Xác minh API payload/headers, thông báo role='status'/'alert' và bố cục hiển thị. |
| 7 | **Dữ liệu để kiểm thử** | role='MEMBER'; viewport=360x800; PUT /users/profile {fullName:'Eleanor Vance Updated', phone:'+1 555-9999'} -> 200 |
| 8 | **Kết quả mong đợi** | Hiện 'Profile updated successfully!' trong role='status'; Navbar/UserMenu cập nhật tên mới ngay lập tức không cần F5. Bố cục thẻ hồ sơ, đổi mật khẩu và modal gia hạn xếp chồng 1 cột gọn trên 360x800, không tràn ngang. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu ProfilePage.jsx, MyRecipesPage.jsx, ProtectedRoute.jsx, api.js. |

### 36. UI-PROFILE-0036 — /profile [Tài khoản MEMBER · Desktop 1280px] — Cập nhật hồ sơ với phone chỉ có khoảng trắng: chuẩn hóa gửi phone=null [UI-PROFILE-0036]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 36 |
| 2 | **ID/Mã kiểm thử** | UI-PROFILE-0036 |
| 3 | **Tên kiểm thử** | /profile [Tài khoản MEMBER · Desktop 1280px] — Cập nhật hồ sơ với phone chỉ có khoảng trắng: chuẩn hóa gửi phone=null [UI-PROFILE-0036] |
| 4 | **Mô tả kiểm thử** | Kiểm thử trang hồ sơ cá nhân (/profile) trong ngữ cảnh Tài khoản MEMBER · Desktop 1280px: Cập nhật hồ sơ với phone chỉ có khoảng trắng: chuẩn hóa gửi phone=null. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite dev/preview build qua API Gateway (:8080) hoặc MSW/axios mock cô lập; localStorage sạch trước mỗi case; cookie HttpOnly refresh token bật withCredentials: true; viewport chuẩn 1280x800 (và 360x800 cho responsive). |
| 6 | **Các bước thực hiện** | 1. Khởi tạo phiên (role='MEMBER'; viewport=1280x800) và điều hướng tới /profile.<br>2. Thiết lập mock/dữ liệu (phone='   ', fullName='Eleanor Vance') và thực hiện: Cập nhật hồ sơ với phone chỉ có khoảng trắng: chuẩn hóa gửi phone=null.<br>3. Xác minh API payload/headers, thông báo role='status'/'alert' và bố cục hiển thị. |
| 7 | **Dữ liệu để kiểm thử** | role='MEMBER'; viewport=1280x800; phone='   ', fullName='Eleanor Vance' |
| 8 | **Kết quả mong đợi** | Payload PUT /api/users/profile gửi { fullName: 'Eleanor Vance', phone: null } theo ProfilePage.jsx L137. Hiển thị badge role 'MEMBER'; UserMenu giữ liên kết My Recipes & Profile, không lộ mục Admin. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu ProfilePage.jsx, MyRecipesPage.jsx, ProtectedRoute.jsx, api.js. |

### 37. UI-PROFILE-0037 — /profile [Tài khoản MEMBER sau F5 Hydrate (/auth/me)] — Cập nhật hồ sơ với phone chỉ có khoảng trắng: chuẩn hóa gửi phone=null [UI-PROFILE-0037]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 37 |
| 2 | **ID/Mã kiểm thử** | UI-PROFILE-0037 |
| 3 | **Tên kiểm thử** | /profile [Tài khoản MEMBER sau F5 Hydrate (/auth/me)] — Cập nhật hồ sơ với phone chỉ có khoảng trắng: chuẩn hóa gửi phone=null [UI-PROFILE-0037] |
| 4 | **Mô tả kiểm thử** | Kiểm thử trang hồ sơ cá nhân (/profile) trong ngữ cảnh Tài khoản MEMBER sau F5 Hydrate (/auth/me): Cập nhật hồ sơ với phone chỉ có khoảng trắng: chuẩn hóa gửi phone=null. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite dev/preview build qua API Gateway (:8080) hoặc MSW/axios mock cô lập; localStorage sạch trước mỗi case; cookie HttpOnly refresh token bật withCredentials: true; viewport chuẩn 1280x800 (và 360x800 cho responsive). |
| 6 | **Các bước thực hiện** | 1. Khởi tạo phiên (role='MEMBER'; hydratedFromStorage=true) và điều hướng tới /profile.<br>2. Thiết lập mock/dữ liệu (phone='   ', fullName='Eleanor Vance') và thực hiện: Cập nhật hồ sơ với phone chỉ có khoảng trắng: chuẩn hóa gửi phone=null.<br>3. Xác minh API payload/headers, thông báo role='status'/'alert' và bố cục hiển thị. |
| 7 | **Dữ liệu để kiểm thử** | role='MEMBER'; hydratedFromStorage=true; phone='   ', fullName='Eleanor Vance' |
| 8 | **Kết quả mong đợi** | Payload PUT /api/users/profile gửi { fullName: 'Eleanor Vance', phone: null } theo ProfilePage.jsx L137. Phiên khôi phục qua GET /api/auth/me trước khi nạp /profile, không bị nháy redirect sang /login. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu ProfilePage.jsx, MyRecipesPage.jsx, ProtectedRoute.jsx, api.js. |

### 38. UI-PROFILE-0038 — /profile [Tài khoản CHEF · Desktop 1280px] — Cập nhật hồ sơ với phone chỉ có khoảng trắng: chuẩn hóa gửi phone=null [UI-PROFILE-0038]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 38 |
| 2 | **ID/Mã kiểm thử** | UI-PROFILE-0038 |
| 3 | **Tên kiểm thử** | /profile [Tài khoản CHEF · Desktop 1280px] — Cập nhật hồ sơ với phone chỉ có khoảng trắng: chuẩn hóa gửi phone=null [UI-PROFILE-0038] |
| 4 | **Mô tả kiểm thử** | Kiểm thử trang hồ sơ cá nhân (/profile) trong ngữ cảnh Tài khoản CHEF · Desktop 1280px: Cập nhật hồ sơ với phone chỉ có khoảng trắng: chuẩn hóa gửi phone=null. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite dev/preview build qua API Gateway (:8080) hoặc MSW/axios mock cô lập; localStorage sạch trước mỗi case; cookie HttpOnly refresh token bật withCredentials: true; viewport chuẩn 1280x800 (và 360x800 cho responsive). |
| 6 | **Các bước thực hiện** | 1. Khởi tạo phiên (role='CHEF'; viewport=1280x800) và điều hướng tới /profile.<br>2. Thiết lập mock/dữ liệu (phone='   ', fullName='Eleanor Vance') và thực hiện: Cập nhật hồ sơ với phone chỉ có khoảng trắng: chuẩn hóa gửi phone=null.<br>3. Xác minh API payload/headers, thông báo role='status'/'alert' và bố cục hiển thị. |
| 7 | **Dữ liệu để kiểm thử** | role='CHEF'; viewport=1280x800; phone='   ', fullName='Eleanor Vance' |
| 8 | **Kết quả mong đợi** | Payload PUT /api/users/profile gửi { fullName: 'Eleanor Vance', phone: null } theo ProfilePage.jsx L137. Hiển thị badge role 'CHEF'; UserMenu đồng bộ liên kết Chef Studio (/chef) cùng tên hồ sơ. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu ProfilePage.jsx, MyRecipesPage.jsx, ProtectedRoute.jsx, api.js. |

### 39. UI-PROFILE-0039 — /profile [Tài khoản ADMIN · Desktop 1280px] — Cập nhật hồ sơ với phone chỉ có khoảng trắng: chuẩn hóa gửi phone=null [UI-PROFILE-0039]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 39 |
| 2 | **ID/Mã kiểm thử** | UI-PROFILE-0039 |
| 3 | **Tên kiểm thử** | /profile [Tài khoản ADMIN · Desktop 1280px] — Cập nhật hồ sơ với phone chỉ có khoảng trắng: chuẩn hóa gửi phone=null [UI-PROFILE-0039] |
| 4 | **Mô tả kiểm thử** | Kiểm thử trang hồ sơ cá nhân (/profile) trong ngữ cảnh Tài khoản ADMIN · Desktop 1280px: Cập nhật hồ sơ với phone chỉ có khoảng trắng: chuẩn hóa gửi phone=null. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite dev/preview build qua API Gateway (:8080) hoặc MSW/axios mock cô lập; localStorage sạch trước mỗi case; cookie HttpOnly refresh token bật withCredentials: true; viewport chuẩn 1280x800 (và 360x800 cho responsive). |
| 6 | **Các bước thực hiện** | 1. Khởi tạo phiên (role='ADMIN'; viewport=1280x800) và điều hướng tới /profile.<br>2. Thiết lập mock/dữ liệu (phone='   ', fullName='Eleanor Vance') và thực hiện: Cập nhật hồ sơ với phone chỉ có khoảng trắng: chuẩn hóa gửi phone=null.<br>3. Xác minh API payload/headers, thông báo role='status'/'alert' và bố cục hiển thị. |
| 7 | **Dữ liệu để kiểm thử** | role='ADMIN'; viewport=1280x800; phone='   ', fullName='Eleanor Vance' |
| 8 | **Kết quả mong đợi** | Payload PUT /api/users/profile gửi { fullName: 'Eleanor Vance', phone: null } theo ProfilePage.jsx L137. Hiển thị badge role 'ADMIN'; UserMenu giữ nguyên quyền truy cập Admin Dashboard (/admin). |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu ProfilePage.jsx, MyRecipesPage.jsx, ProtectedRoute.jsx, api.js. |

### 40. UI-PROFILE-0040 — /profile [Tài khoản MEMBER · Mobile 360x800] — Cập nhật hồ sơ với phone chỉ có khoảng trắng: chuẩn hóa gửi phone=null [UI-PROFILE-0040]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 40 |
| 2 | **ID/Mã kiểm thử** | UI-PROFILE-0040 |
| 3 | **Tên kiểm thử** | /profile [Tài khoản MEMBER · Mobile 360x800] — Cập nhật hồ sơ với phone chỉ có khoảng trắng: chuẩn hóa gửi phone=null [UI-PROFILE-0040] |
| 4 | **Mô tả kiểm thử** | Kiểm thử trang hồ sơ cá nhân (/profile) trong ngữ cảnh Tài khoản MEMBER · Mobile 360x800: Cập nhật hồ sơ với phone chỉ có khoảng trắng: chuẩn hóa gửi phone=null. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite dev/preview build qua API Gateway (:8080) hoặc MSW/axios mock cô lập; localStorage sạch trước mỗi case; cookie HttpOnly refresh token bật withCredentials: true; viewport chuẩn 1280x800 (và 360x800 cho responsive). |
| 6 | **Các bước thực hiện** | 1. Khởi tạo phiên (role='MEMBER'; viewport=360x800) và điều hướng tới /profile.<br>2. Thiết lập mock/dữ liệu (phone='   ', fullName='Eleanor Vance') và thực hiện: Cập nhật hồ sơ với phone chỉ có khoảng trắng: chuẩn hóa gửi phone=null.<br>3. Xác minh API payload/headers, thông báo role='status'/'alert' và bố cục hiển thị. |
| 7 | **Dữ liệu để kiểm thử** | role='MEMBER'; viewport=360x800; phone='   ', fullName='Eleanor Vance' |
| 8 | **Kết quả mong đợi** | Payload PUT /api/users/profile gửi { fullName: 'Eleanor Vance', phone: null } theo ProfilePage.jsx L137. Bố cục thẻ hồ sơ, đổi mật khẩu và modal gia hạn xếp chồng 1 cột gọn trên 360x800, không tràn ngang. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu ProfilePage.jsx, MyRecipesPage.jsx, ProtectedRoute.jsx, api.js. |

### 41. UI-PROFILE-0041 — /profile [Tài khoản MEMBER · Desktop 1280px] — Chặn cập nhật hồ sơ khi fullName trống hoặc chỉ có khoảng trắng [UI-PROFILE-0041]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 41 |
| 2 | **ID/Mã kiểm thử** | UI-PROFILE-0041 |
| 3 | **Tên kiểm thử** | /profile [Tài khoản MEMBER · Desktop 1280px] — Chặn cập nhật hồ sơ khi fullName trống hoặc chỉ có khoảng trắng [UI-PROFILE-0041] |
| 4 | **Mô tả kiểm thử** | Kiểm thử trang hồ sơ cá nhân (/profile) trong ngữ cảnh Tài khoản MEMBER · Desktop 1280px: Chặn cập nhật hồ sơ khi fullName trống hoặc chỉ có khoảng trắng. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite dev/preview build qua API Gateway (:8080) hoặc MSW/axios mock cô lập; localStorage sạch trước mỗi case; cookie HttpOnly refresh token bật withCredentials: true; viewport chuẩn 1280x800 (và 360x800 cho responsive). |
| 6 | **Các bước thực hiện** | 1. Khởi tạo phiên (role='MEMBER'; viewport=1280x800) và điều hướng tới /profile.<br>2. Thiết lập mock/dữ liệu (fullName='   ') và thực hiện: Chặn cập nhật hồ sơ khi fullName trống hoặc chỉ có khoảng trắng.<br>3. Xác minh API payload/headers, thông báo role='status'/'alert' và bố cục hiển thị. |
| 7 | **Dữ liệu để kiểm thử** | role='MEMBER'; viewport=1280x800; fullName='   ' |
| 8 | **Kết quả mong đợi** | Hiện 'Full name cannot be empty.' trong role='alert'; không phát sinh request PUT /users/profile. Hiển thị badge role 'MEMBER'; UserMenu giữ liên kết My Recipes & Profile, không lộ mục Admin. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu ProfilePage.jsx, MyRecipesPage.jsx, ProtectedRoute.jsx, api.js. |

### 42. UI-PROFILE-0042 — /profile [Tài khoản MEMBER sau F5 Hydrate (/auth/me)] — Chặn cập nhật hồ sơ khi fullName trống hoặc chỉ có khoảng trắng [UI-PROFILE-0042]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 42 |
| 2 | **ID/Mã kiểm thử** | UI-PROFILE-0042 |
| 3 | **Tên kiểm thử** | /profile [Tài khoản MEMBER sau F5 Hydrate (/auth/me)] — Chặn cập nhật hồ sơ khi fullName trống hoặc chỉ có khoảng trắng [UI-PROFILE-0042] |
| 4 | **Mô tả kiểm thử** | Kiểm thử trang hồ sơ cá nhân (/profile) trong ngữ cảnh Tài khoản MEMBER sau F5 Hydrate (/auth/me): Chặn cập nhật hồ sơ khi fullName trống hoặc chỉ có khoảng trắng. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite dev/preview build qua API Gateway (:8080) hoặc MSW/axios mock cô lập; localStorage sạch trước mỗi case; cookie HttpOnly refresh token bật withCredentials: true; viewport chuẩn 1280x800 (và 360x800 cho responsive). |
| 6 | **Các bước thực hiện** | 1. Khởi tạo phiên (role='MEMBER'; hydratedFromStorage=true) và điều hướng tới /profile.<br>2. Thiết lập mock/dữ liệu (fullName='   ') và thực hiện: Chặn cập nhật hồ sơ khi fullName trống hoặc chỉ có khoảng trắng.<br>3. Xác minh API payload/headers, thông báo role='status'/'alert' và bố cục hiển thị. |
| 7 | **Dữ liệu để kiểm thử** | role='MEMBER'; hydratedFromStorage=true; fullName='   ' |
| 8 | **Kết quả mong đợi** | Hiện 'Full name cannot be empty.' trong role='alert'; không phát sinh request PUT /users/profile. Phiên khôi phục qua GET /api/auth/me trước khi nạp /profile, không bị nháy redirect sang /login. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu ProfilePage.jsx, MyRecipesPage.jsx, ProtectedRoute.jsx, api.js. |

### 43. UI-PROFILE-0043 — /profile [Tài khoản CHEF · Desktop 1280px] — Chặn cập nhật hồ sơ khi fullName trống hoặc chỉ có khoảng trắng [UI-PROFILE-0043]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 43 |
| 2 | **ID/Mã kiểm thử** | UI-PROFILE-0043 |
| 3 | **Tên kiểm thử** | /profile [Tài khoản CHEF · Desktop 1280px] — Chặn cập nhật hồ sơ khi fullName trống hoặc chỉ có khoảng trắng [UI-PROFILE-0043] |
| 4 | **Mô tả kiểm thử** | Kiểm thử trang hồ sơ cá nhân (/profile) trong ngữ cảnh Tài khoản CHEF · Desktop 1280px: Chặn cập nhật hồ sơ khi fullName trống hoặc chỉ có khoảng trắng. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite dev/preview build qua API Gateway (:8080) hoặc MSW/axios mock cô lập; localStorage sạch trước mỗi case; cookie HttpOnly refresh token bật withCredentials: true; viewport chuẩn 1280x800 (và 360x800 cho responsive). |
| 6 | **Các bước thực hiện** | 1. Khởi tạo phiên (role='CHEF'; viewport=1280x800) và điều hướng tới /profile.<br>2. Thiết lập mock/dữ liệu (fullName='   ') và thực hiện: Chặn cập nhật hồ sơ khi fullName trống hoặc chỉ có khoảng trắng.<br>3. Xác minh API payload/headers, thông báo role='status'/'alert' và bố cục hiển thị. |
| 7 | **Dữ liệu để kiểm thử** | role='CHEF'; viewport=1280x800; fullName='   ' |
| 8 | **Kết quả mong đợi** | Hiện 'Full name cannot be empty.' trong role='alert'; không phát sinh request PUT /users/profile. Hiển thị badge role 'CHEF'; UserMenu đồng bộ liên kết Chef Studio (/chef) cùng tên hồ sơ. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu ProfilePage.jsx, MyRecipesPage.jsx, ProtectedRoute.jsx, api.js. |

### 44. UI-PROFILE-0044 — /profile [Tài khoản ADMIN · Desktop 1280px] — Chặn cập nhật hồ sơ khi fullName trống hoặc chỉ có khoảng trắng [UI-PROFILE-0044]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 44 |
| 2 | **ID/Mã kiểm thử** | UI-PROFILE-0044 |
| 3 | **Tên kiểm thử** | /profile [Tài khoản ADMIN · Desktop 1280px] — Chặn cập nhật hồ sơ khi fullName trống hoặc chỉ có khoảng trắng [UI-PROFILE-0044] |
| 4 | **Mô tả kiểm thử** | Kiểm thử trang hồ sơ cá nhân (/profile) trong ngữ cảnh Tài khoản ADMIN · Desktop 1280px: Chặn cập nhật hồ sơ khi fullName trống hoặc chỉ có khoảng trắng. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite dev/preview build qua API Gateway (:8080) hoặc MSW/axios mock cô lập; localStorage sạch trước mỗi case; cookie HttpOnly refresh token bật withCredentials: true; viewport chuẩn 1280x800 (và 360x800 cho responsive). |
| 6 | **Các bước thực hiện** | 1. Khởi tạo phiên (role='ADMIN'; viewport=1280x800) và điều hướng tới /profile.<br>2. Thiết lập mock/dữ liệu (fullName='   ') và thực hiện: Chặn cập nhật hồ sơ khi fullName trống hoặc chỉ có khoảng trắng.<br>3. Xác minh API payload/headers, thông báo role='status'/'alert' và bố cục hiển thị. |
| 7 | **Dữ liệu để kiểm thử** | role='ADMIN'; viewport=1280x800; fullName='   ' |
| 8 | **Kết quả mong đợi** | Hiện 'Full name cannot be empty.' trong role='alert'; không phát sinh request PUT /users/profile. Hiển thị badge role 'ADMIN'; UserMenu giữ nguyên quyền truy cập Admin Dashboard (/admin). |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu ProfilePage.jsx, MyRecipesPage.jsx, ProtectedRoute.jsx, api.js. |

### 45. UI-PROFILE-0045 — /profile [Tài khoản MEMBER · Mobile 360x800] — Chặn cập nhật hồ sơ khi fullName trống hoặc chỉ có khoảng trắng [UI-PROFILE-0045]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 45 |
| 2 | **ID/Mã kiểm thử** | UI-PROFILE-0045 |
| 3 | **Tên kiểm thử** | /profile [Tài khoản MEMBER · Mobile 360x800] — Chặn cập nhật hồ sơ khi fullName trống hoặc chỉ có khoảng trắng [UI-PROFILE-0045] |
| 4 | **Mô tả kiểm thử** | Kiểm thử trang hồ sơ cá nhân (/profile) trong ngữ cảnh Tài khoản MEMBER · Mobile 360x800: Chặn cập nhật hồ sơ khi fullName trống hoặc chỉ có khoảng trắng. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite dev/preview build qua API Gateway (:8080) hoặc MSW/axios mock cô lập; localStorage sạch trước mỗi case; cookie HttpOnly refresh token bật withCredentials: true; viewport chuẩn 1280x800 (và 360x800 cho responsive). |
| 6 | **Các bước thực hiện** | 1. Khởi tạo phiên (role='MEMBER'; viewport=360x800) và điều hướng tới /profile.<br>2. Thiết lập mock/dữ liệu (fullName='   ') và thực hiện: Chặn cập nhật hồ sơ khi fullName trống hoặc chỉ có khoảng trắng.<br>3. Xác minh API payload/headers, thông báo role='status'/'alert' và bố cục hiển thị. |
| 7 | **Dữ liệu để kiểm thử** | role='MEMBER'; viewport=360x800; fullName='   ' |
| 8 | **Kết quả mong đợi** | Hiện 'Full name cannot be empty.' trong role='alert'; không phát sinh request PUT /users/profile. Bố cục thẻ hồ sơ, đổi mật khẩu và modal gia hạn xếp chồng 1 cột gọn trên 360x800, không tràn ngang. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu ProfilePage.jsx, MyRecipesPage.jsx, ProtectedRoute.jsx, api.js. |

### 46. UI-PROFILE-0046 — /profile [Tài khoản MEMBER · Desktop 1280px] — Cập nhật hồ sơ thất bại (API 400/500) hiển thị lỗi từ server và mở khóa nút Save [UI-PROFILE-0046]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 46 |
| 2 | **ID/Mã kiểm thử** | UI-PROFILE-0046 |
| 3 | **Tên kiểm thử** | /profile [Tài khoản MEMBER · Desktop 1280px] — Cập nhật hồ sơ thất bại (API 400/500) hiển thị lỗi từ server và mở khóa nút Save [UI-PROFILE-0046] |
| 4 | **Mô tả kiểm thử** | Kiểm thử trang hồ sơ cá nhân (/profile) trong ngữ cảnh Tài khoản MEMBER · Desktop 1280px: Cập nhật hồ sơ thất bại (API 400/500) hiển thị lỗi từ server và mở khóa nút Save. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite dev/preview build qua API Gateway (:8080) hoặc MSW/axios mock cô lập; localStorage sạch trước mỗi case; cookie HttpOnly refresh token bật withCredentials: true; viewport chuẩn 1280x800 (và 360x800 cho responsive). |
| 6 | **Các bước thực hiện** | 1. Khởi tạo phiên (role='MEMBER'; viewport=1280x800) và điều hướng tới /profile.<br>2. Thiết lập mock/dữ liệu (PUT /users/profile -> 400 {message:'Invalid phone format'}) và thực hiện: Cập nhật hồ sơ thất bại (API 400/500) hiển thị lỗi từ server và mở khóa nút Save.<br>3. Xác minh API payload/headers, thông báo role='status'/'alert' và bố cục hiển thị. |
| 7 | **Dữ liệu để kiểm thử** | role='MEMBER'; viewport=1280x800; PUT /users/profile -> 400 {message:'Invalid phone format'} |
| 8 | **Kết quả mong đợi** | Hiện alert-danger 'Invalid phone format'; savingProfile trở về false để người dùng sửa lại. Hiển thị badge role 'MEMBER'; UserMenu giữ liên kết My Recipes & Profile, không lộ mục Admin. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu ProfilePage.jsx, MyRecipesPage.jsx, ProtectedRoute.jsx, api.js. |

### 47. UI-PROFILE-0047 — /profile [Tài khoản MEMBER sau F5 Hydrate (/auth/me)] — Cập nhật hồ sơ thất bại (API 400/500) hiển thị lỗi từ server và mở khóa nút Save [UI-PROFILE-0047]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 47 |
| 2 | **ID/Mã kiểm thử** | UI-PROFILE-0047 |
| 3 | **Tên kiểm thử** | /profile [Tài khoản MEMBER sau F5 Hydrate (/auth/me)] — Cập nhật hồ sơ thất bại (API 400/500) hiển thị lỗi từ server và mở khóa nút Save [UI-PROFILE-0047] |
| 4 | **Mô tả kiểm thử** | Kiểm thử trang hồ sơ cá nhân (/profile) trong ngữ cảnh Tài khoản MEMBER sau F5 Hydrate (/auth/me): Cập nhật hồ sơ thất bại (API 400/500) hiển thị lỗi từ server và mở khóa nút Save. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite dev/preview build qua API Gateway (:8080) hoặc MSW/axios mock cô lập; localStorage sạch trước mỗi case; cookie HttpOnly refresh token bật withCredentials: true; viewport chuẩn 1280x800 (và 360x800 cho responsive). |
| 6 | **Các bước thực hiện** | 1. Khởi tạo phiên (role='MEMBER'; hydratedFromStorage=true) và điều hướng tới /profile.<br>2. Thiết lập mock/dữ liệu (PUT /users/profile -> 400 {message:'Invalid phone format'}) và thực hiện: Cập nhật hồ sơ thất bại (API 400/500) hiển thị lỗi từ server và mở khóa nút Save.<br>3. Xác minh API payload/headers, thông báo role='status'/'alert' và bố cục hiển thị. |
| 7 | **Dữ liệu để kiểm thử** | role='MEMBER'; hydratedFromStorage=true; PUT /users/profile -> 400 {message:'Invalid phone format'} |
| 8 | **Kết quả mong đợi** | Hiện alert-danger 'Invalid phone format'; savingProfile trở về false để người dùng sửa lại. Phiên khôi phục qua GET /api/auth/me trước khi nạp /profile, không bị nháy redirect sang /login. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu ProfilePage.jsx, MyRecipesPage.jsx, ProtectedRoute.jsx, api.js. |

### 48. UI-PROFILE-0048 — /profile [Tài khoản CHEF · Desktop 1280px] — Cập nhật hồ sơ thất bại (API 400/500) hiển thị lỗi từ server và mở khóa nút Save [UI-PROFILE-0048]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 48 |
| 2 | **ID/Mã kiểm thử** | UI-PROFILE-0048 |
| 3 | **Tên kiểm thử** | /profile [Tài khoản CHEF · Desktop 1280px] — Cập nhật hồ sơ thất bại (API 400/500) hiển thị lỗi từ server và mở khóa nút Save [UI-PROFILE-0048] |
| 4 | **Mô tả kiểm thử** | Kiểm thử trang hồ sơ cá nhân (/profile) trong ngữ cảnh Tài khoản CHEF · Desktop 1280px: Cập nhật hồ sơ thất bại (API 400/500) hiển thị lỗi từ server và mở khóa nút Save. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite dev/preview build qua API Gateway (:8080) hoặc MSW/axios mock cô lập; localStorage sạch trước mỗi case; cookie HttpOnly refresh token bật withCredentials: true; viewport chuẩn 1280x800 (và 360x800 cho responsive). |
| 6 | **Các bước thực hiện** | 1. Khởi tạo phiên (role='CHEF'; viewport=1280x800) và điều hướng tới /profile.<br>2. Thiết lập mock/dữ liệu (PUT /users/profile -> 400 {message:'Invalid phone format'}) và thực hiện: Cập nhật hồ sơ thất bại (API 400/500) hiển thị lỗi từ server và mở khóa nút Save.<br>3. Xác minh API payload/headers, thông báo role='status'/'alert' và bố cục hiển thị. |
| 7 | **Dữ liệu để kiểm thử** | role='CHEF'; viewport=1280x800; PUT /users/profile -> 400 {message:'Invalid phone format'} |
| 8 | **Kết quả mong đợi** | Hiện alert-danger 'Invalid phone format'; savingProfile trở về false để người dùng sửa lại. Hiển thị badge role 'CHEF'; UserMenu đồng bộ liên kết Chef Studio (/chef) cùng tên hồ sơ. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu ProfilePage.jsx, MyRecipesPage.jsx, ProtectedRoute.jsx, api.js. |

### 49. UI-PROFILE-0049 — /profile [Tài khoản ADMIN · Desktop 1280px] — Cập nhật hồ sơ thất bại (API 400/500) hiển thị lỗi từ server và mở khóa nút Save [UI-PROFILE-0049]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 49 |
| 2 | **ID/Mã kiểm thử** | UI-PROFILE-0049 |
| 3 | **Tên kiểm thử** | /profile [Tài khoản ADMIN · Desktop 1280px] — Cập nhật hồ sơ thất bại (API 400/500) hiển thị lỗi từ server và mở khóa nút Save [UI-PROFILE-0049] |
| 4 | **Mô tả kiểm thử** | Kiểm thử trang hồ sơ cá nhân (/profile) trong ngữ cảnh Tài khoản ADMIN · Desktop 1280px: Cập nhật hồ sơ thất bại (API 400/500) hiển thị lỗi từ server và mở khóa nút Save. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite dev/preview build qua API Gateway (:8080) hoặc MSW/axios mock cô lập; localStorage sạch trước mỗi case; cookie HttpOnly refresh token bật withCredentials: true; viewport chuẩn 1280x800 (và 360x800 cho responsive). |
| 6 | **Các bước thực hiện** | 1. Khởi tạo phiên (role='ADMIN'; viewport=1280x800) và điều hướng tới /profile.<br>2. Thiết lập mock/dữ liệu (PUT /users/profile -> 400 {message:'Invalid phone format'}) và thực hiện: Cập nhật hồ sơ thất bại (API 400/500) hiển thị lỗi từ server và mở khóa nút Save.<br>3. Xác minh API payload/headers, thông báo role='status'/'alert' và bố cục hiển thị. |
| 7 | **Dữ liệu để kiểm thử** | role='ADMIN'; viewport=1280x800; PUT /users/profile -> 400 {message:'Invalid phone format'} |
| 8 | **Kết quả mong đợi** | Hiện alert-danger 'Invalid phone format'; savingProfile trở về false để người dùng sửa lại. Hiển thị badge role 'ADMIN'; UserMenu giữ nguyên quyền truy cập Admin Dashboard (/admin). |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu ProfilePage.jsx, MyRecipesPage.jsx, ProtectedRoute.jsx, api.js. |

### 50. UI-PROFILE-0050 — /profile [Tài khoản MEMBER · Mobile 360x800] — Cập nhật hồ sơ thất bại (API 400/500) hiển thị lỗi từ server và mở khóa nút Save [UI-PROFILE-0050]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 50 |
| 2 | **ID/Mã kiểm thử** | UI-PROFILE-0050 |
| 3 | **Tên kiểm thử** | /profile [Tài khoản MEMBER · Mobile 360x800] — Cập nhật hồ sơ thất bại (API 400/500) hiển thị lỗi từ server và mở khóa nút Save [UI-PROFILE-0050] |
| 4 | **Mô tả kiểm thử** | Kiểm thử trang hồ sơ cá nhân (/profile) trong ngữ cảnh Tài khoản MEMBER · Mobile 360x800: Cập nhật hồ sơ thất bại (API 400/500) hiển thị lỗi từ server và mở khóa nút Save. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite dev/preview build qua API Gateway (:8080) hoặc MSW/axios mock cô lập; localStorage sạch trước mỗi case; cookie HttpOnly refresh token bật withCredentials: true; viewport chuẩn 1280x800 (và 360x800 cho responsive). |
| 6 | **Các bước thực hiện** | 1. Khởi tạo phiên (role='MEMBER'; viewport=360x800) và điều hướng tới /profile.<br>2. Thiết lập mock/dữ liệu (PUT /users/profile -> 400 {message:'Invalid phone format'}) và thực hiện: Cập nhật hồ sơ thất bại (API 400/500) hiển thị lỗi từ server và mở khóa nút Save.<br>3. Xác minh API payload/headers, thông báo role='status'/'alert' và bố cục hiển thị. |
| 7 | **Dữ liệu để kiểm thử** | role='MEMBER'; viewport=360x800; PUT /users/profile -> 400 {message:'Invalid phone format'} |
| 8 | **Kết quả mong đợi** | Hiện alert-danger 'Invalid phone format'; savingProfile trở về false để người dùng sửa lại. Bố cục thẻ hồ sơ, đổi mật khẩu và modal gia hạn xếp chồng 1 cột gọn trên 360x800, không tràn ngang. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu ProfilePage.jsx, MyRecipesPage.jsx, ProtectedRoute.jsx, api.js. |

### 51. UI-PROFILE-0051 — /profile [Tài khoản MEMBER · Desktop 1280px] — Đổi mật khẩu thành công: xóa sạch 3 ô currentPassword/newPassword/confirmPassword sau khi đổi [UI-PROFILE-0051]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 51 |
| 2 | **ID/Mã kiểm thử** | UI-PROFILE-0051 |
| 3 | **Tên kiểm thử** | /profile [Tài khoản MEMBER · Desktop 1280px] — Đổi mật khẩu thành công: xóa sạch 3 ô currentPassword/newPassword/confirmPassword sau khi đổi [UI-PROFILE-0051] |
| 4 | **Mô tả kiểm thử** | Kiểm thử trang hồ sơ cá nhân (/profile) trong ngữ cảnh Tài khoản MEMBER · Desktop 1280px: Đổi mật khẩu thành công: xóa sạch 3 ô currentPassword/newPassword/confirmPassword sau khi đổi. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite dev/preview build qua API Gateway (:8080) hoặc MSW/axios mock cô lập; localStorage sạch trước mỗi case; cookie HttpOnly refresh token bật withCredentials: true; viewport chuẩn 1280x800 (và 360x800 cho responsive). |
| 6 | **Các bước thực hiện** | 1. Khởi tạo phiên (role='MEMBER'; viewport=1280x800) và điều hướng tới /profile.<br>2. Thiết lập mock/dữ liệu (POST /users/change-password -> 200) và thực hiện: Đổi mật khẩu thành công: xóa sạch 3 ô currentPassword/newPassword/confirmPassword sau khi đổi.<br>3. Xác minh API payload/headers, thông báo role='status'/'alert' và bố cục hiển thị. |
| 7 | **Dữ liệu để kiểm thử** | role='MEMBER'; viewport=1280x800; POST /users/change-password -> 200 |
| 8 | **Kết quả mong đợi** | Hiện 'Password changed successfully!'; cả 3 ô mật khẩu được reset về chuỗi rỗng. Hiển thị badge role 'MEMBER'; UserMenu giữ liên kết My Recipes & Profile, không lộ mục Admin. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu ProfilePage.jsx, MyRecipesPage.jsx, ProtectedRoute.jsx, api.js. |

### 52. UI-PROFILE-0052 — /profile [Tài khoản MEMBER sau F5 Hydrate (/auth/me)] — Đổi mật khẩu thành công: xóa sạch 3 ô currentPassword/newPassword/confirmPassword sau khi đổi [UI-PROFILE-0052]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 52 |
| 2 | **ID/Mã kiểm thử** | UI-PROFILE-0052 |
| 3 | **Tên kiểm thử** | /profile [Tài khoản MEMBER sau F5 Hydrate (/auth/me)] — Đổi mật khẩu thành công: xóa sạch 3 ô currentPassword/newPassword/confirmPassword sau khi đổi [UI-PROFILE-0052] |
| 4 | **Mô tả kiểm thử** | Kiểm thử trang hồ sơ cá nhân (/profile) trong ngữ cảnh Tài khoản MEMBER sau F5 Hydrate (/auth/me): Đổi mật khẩu thành công: xóa sạch 3 ô currentPassword/newPassword/confirmPassword sau khi đổi. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite dev/preview build qua API Gateway (:8080) hoặc MSW/axios mock cô lập; localStorage sạch trước mỗi case; cookie HttpOnly refresh token bật withCredentials: true; viewport chuẩn 1280x800 (và 360x800 cho responsive). |
| 6 | **Các bước thực hiện** | 1. Khởi tạo phiên (role='MEMBER'; hydratedFromStorage=true) và điều hướng tới /profile.<br>2. Thiết lập mock/dữ liệu (POST /users/change-password -> 200) và thực hiện: Đổi mật khẩu thành công: xóa sạch 3 ô currentPassword/newPassword/confirmPassword sau khi đổi.<br>3. Xác minh API payload/headers, thông báo role='status'/'alert' và bố cục hiển thị. |
| 7 | **Dữ liệu để kiểm thử** | role='MEMBER'; hydratedFromStorage=true; POST /users/change-password -> 200 |
| 8 | **Kết quả mong đợi** | Hiện 'Password changed successfully!'; cả 3 ô mật khẩu được reset về chuỗi rỗng. Phiên khôi phục qua GET /api/auth/me trước khi nạp /profile, không bị nháy redirect sang /login. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu ProfilePage.jsx, MyRecipesPage.jsx, ProtectedRoute.jsx, api.js. |

### 53. UI-PROFILE-0053 — /profile [Tài khoản CHEF · Desktop 1280px] — Đổi mật khẩu thành công: xóa sạch 3 ô currentPassword/newPassword/confirmPassword sau khi đổi [UI-PROFILE-0053]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 53 |
| 2 | **ID/Mã kiểm thử** | UI-PROFILE-0053 |
| 3 | **Tên kiểm thử** | /profile [Tài khoản CHEF · Desktop 1280px] — Đổi mật khẩu thành công: xóa sạch 3 ô currentPassword/newPassword/confirmPassword sau khi đổi [UI-PROFILE-0053] |
| 4 | **Mô tả kiểm thử** | Kiểm thử trang hồ sơ cá nhân (/profile) trong ngữ cảnh Tài khoản CHEF · Desktop 1280px: Đổi mật khẩu thành công: xóa sạch 3 ô currentPassword/newPassword/confirmPassword sau khi đổi. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite dev/preview build qua API Gateway (:8080) hoặc MSW/axios mock cô lập; localStorage sạch trước mỗi case; cookie HttpOnly refresh token bật withCredentials: true; viewport chuẩn 1280x800 (và 360x800 cho responsive). |
| 6 | **Các bước thực hiện** | 1. Khởi tạo phiên (role='CHEF'; viewport=1280x800) và điều hướng tới /profile.<br>2. Thiết lập mock/dữ liệu (POST /users/change-password -> 200) và thực hiện: Đổi mật khẩu thành công: xóa sạch 3 ô currentPassword/newPassword/confirmPassword sau khi đổi.<br>3. Xác minh API payload/headers, thông báo role='status'/'alert' và bố cục hiển thị. |
| 7 | **Dữ liệu để kiểm thử** | role='CHEF'; viewport=1280x800; POST /users/change-password -> 200 |
| 8 | **Kết quả mong đợi** | Hiện 'Password changed successfully!'; cả 3 ô mật khẩu được reset về chuỗi rỗng. Hiển thị badge role 'CHEF'; UserMenu đồng bộ liên kết Chef Studio (/chef) cùng tên hồ sơ. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu ProfilePage.jsx, MyRecipesPage.jsx, ProtectedRoute.jsx, api.js. |

### 54. UI-PROFILE-0054 — /profile [Tài khoản ADMIN · Desktop 1280px] — Đổi mật khẩu thành công: xóa sạch 3 ô currentPassword/newPassword/confirmPassword sau khi đổi [UI-PROFILE-0054]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 54 |
| 2 | **ID/Mã kiểm thử** | UI-PROFILE-0054 |
| 3 | **Tên kiểm thử** | /profile [Tài khoản ADMIN · Desktop 1280px] — Đổi mật khẩu thành công: xóa sạch 3 ô currentPassword/newPassword/confirmPassword sau khi đổi [UI-PROFILE-0054] |
| 4 | **Mô tả kiểm thử** | Kiểm thử trang hồ sơ cá nhân (/profile) trong ngữ cảnh Tài khoản ADMIN · Desktop 1280px: Đổi mật khẩu thành công: xóa sạch 3 ô currentPassword/newPassword/confirmPassword sau khi đổi. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite dev/preview build qua API Gateway (:8080) hoặc MSW/axios mock cô lập; localStorage sạch trước mỗi case; cookie HttpOnly refresh token bật withCredentials: true; viewport chuẩn 1280x800 (và 360x800 cho responsive). |
| 6 | **Các bước thực hiện** | 1. Khởi tạo phiên (role='ADMIN'; viewport=1280x800) và điều hướng tới /profile.<br>2. Thiết lập mock/dữ liệu (POST /users/change-password -> 200) và thực hiện: Đổi mật khẩu thành công: xóa sạch 3 ô currentPassword/newPassword/confirmPassword sau khi đổi.<br>3. Xác minh API payload/headers, thông báo role='status'/'alert' và bố cục hiển thị. |
| 7 | **Dữ liệu để kiểm thử** | role='ADMIN'; viewport=1280x800; POST /users/change-password -> 200 |
| 8 | **Kết quả mong đợi** | Hiện 'Password changed successfully!'; cả 3 ô mật khẩu được reset về chuỗi rỗng. Hiển thị badge role 'ADMIN'; UserMenu giữ nguyên quyền truy cập Admin Dashboard (/admin). |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu ProfilePage.jsx, MyRecipesPage.jsx, ProtectedRoute.jsx, api.js. |

### 55. UI-PROFILE-0055 — /profile [Tài khoản MEMBER · Mobile 360x800] — Đổi mật khẩu thành công: xóa sạch 3 ô currentPassword/newPassword/confirmPassword sau khi đổi [UI-PROFILE-0055]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 55 |
| 2 | **ID/Mã kiểm thử** | UI-PROFILE-0055 |
| 3 | **Tên kiểm thử** | /profile [Tài khoản MEMBER · Mobile 360x800] — Đổi mật khẩu thành công: xóa sạch 3 ô currentPassword/newPassword/confirmPassword sau khi đổi [UI-PROFILE-0055] |
| 4 | **Mô tả kiểm thử** | Kiểm thử trang hồ sơ cá nhân (/profile) trong ngữ cảnh Tài khoản MEMBER · Mobile 360x800: Đổi mật khẩu thành công: xóa sạch 3 ô currentPassword/newPassword/confirmPassword sau khi đổi. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite dev/preview build qua API Gateway (:8080) hoặc MSW/axios mock cô lập; localStorage sạch trước mỗi case; cookie HttpOnly refresh token bật withCredentials: true; viewport chuẩn 1280x800 (và 360x800 cho responsive). |
| 6 | **Các bước thực hiện** | 1. Khởi tạo phiên (role='MEMBER'; viewport=360x800) và điều hướng tới /profile.<br>2. Thiết lập mock/dữ liệu (POST /users/change-password -> 200) và thực hiện: Đổi mật khẩu thành công: xóa sạch 3 ô currentPassword/newPassword/confirmPassword sau khi đổi.<br>3. Xác minh API payload/headers, thông báo role='status'/'alert' và bố cục hiển thị. |
| 7 | **Dữ liệu để kiểm thử** | role='MEMBER'; viewport=360x800; POST /users/change-password -> 200 |
| 8 | **Kết quả mong đợi** | Hiện 'Password changed successfully!'; cả 3 ô mật khẩu được reset về chuỗi rỗng. Bố cục thẻ hồ sơ, đổi mật khẩu và modal gia hạn xếp chồng 1 cột gọn trên 360x800, không tràn ngang. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu ProfilePage.jsx, MyRecipesPage.jsx, ProtectedRoute.jsx, api.js. |

### 56. UI-PROFILE-0056 — /profile [Tài khoản MEMBER · Desktop 1280px] — Đổi mật khẩu thiếu mật khẩu hiện tại (currentPassword trống) [UI-PROFILE-0056]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 56 |
| 2 | **ID/Mã kiểm thử** | UI-PROFILE-0056 |
| 3 | **Tên kiểm thử** | /profile [Tài khoản MEMBER · Desktop 1280px] — Đổi mật khẩu thiếu mật khẩu hiện tại (currentPassword trống) [UI-PROFILE-0056] |
| 4 | **Mô tả kiểm thử** | Kiểm thử trang hồ sơ cá nhân (/profile) trong ngữ cảnh Tài khoản MEMBER · Desktop 1280px: Đổi mật khẩu thiếu mật khẩu hiện tại (currentPassword trống). |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite dev/preview build qua API Gateway (:8080) hoặc MSW/axios mock cô lập; localStorage sạch trước mỗi case; cookie HttpOnly refresh token bật withCredentials: true; viewport chuẩn 1280x800 (và 360x800 cho responsive). |
| 6 | **Các bước thực hiện** | 1. Khởi tạo phiên (role='MEMBER'; viewport=1280x800) và điều hướng tới /profile.<br>2. Thiết lập mock/dữ liệu (currentPassword='', newPassword='NewPass123!') và thực hiện: Đổi mật khẩu thiếu mật khẩu hiện tại (currentPassword trống).<br>3. Xác minh API payload/headers, thông báo role='status'/'alert' và bố cục hiển thị. |
| 7 | **Dữ liệu để kiểm thử** | role='MEMBER'; viewport=1280x800; currentPassword='', newPassword='NewPass123!' |
| 8 | **Kết quả mong đợi** | Hiện 'Please enter your current password.'; không gọi POST /users/change-password. Hiển thị badge role 'MEMBER'; UserMenu giữ liên kết My Recipes & Profile, không lộ mục Admin. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu ProfilePage.jsx, MyRecipesPage.jsx, ProtectedRoute.jsx, api.js. |

### 57. UI-PROFILE-0057 — /profile [Tài khoản MEMBER sau F5 Hydrate (/auth/me)] — Đổi mật khẩu thiếu mật khẩu hiện tại (currentPassword trống) [UI-PROFILE-0057]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 57 |
| 2 | **ID/Mã kiểm thử** | UI-PROFILE-0057 |
| 3 | **Tên kiểm thử** | /profile [Tài khoản MEMBER sau F5 Hydrate (/auth/me)] — Đổi mật khẩu thiếu mật khẩu hiện tại (currentPassword trống) [UI-PROFILE-0057] |
| 4 | **Mô tả kiểm thử** | Kiểm thử trang hồ sơ cá nhân (/profile) trong ngữ cảnh Tài khoản MEMBER sau F5 Hydrate (/auth/me): Đổi mật khẩu thiếu mật khẩu hiện tại (currentPassword trống). |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite dev/preview build qua API Gateway (:8080) hoặc MSW/axios mock cô lập; localStorage sạch trước mỗi case; cookie HttpOnly refresh token bật withCredentials: true; viewport chuẩn 1280x800 (và 360x800 cho responsive). |
| 6 | **Các bước thực hiện** | 1. Khởi tạo phiên (role='MEMBER'; hydratedFromStorage=true) và điều hướng tới /profile.<br>2. Thiết lập mock/dữ liệu (currentPassword='', newPassword='NewPass123!') và thực hiện: Đổi mật khẩu thiếu mật khẩu hiện tại (currentPassword trống).<br>3. Xác minh API payload/headers, thông báo role='status'/'alert' và bố cục hiển thị. |
| 7 | **Dữ liệu để kiểm thử** | role='MEMBER'; hydratedFromStorage=true; currentPassword='', newPassword='NewPass123!' |
| 8 | **Kết quả mong đợi** | Hiện 'Please enter your current password.'; không gọi POST /users/change-password. Phiên khôi phục qua GET /api/auth/me trước khi nạp /profile, không bị nháy redirect sang /login. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu ProfilePage.jsx, MyRecipesPage.jsx, ProtectedRoute.jsx, api.js. |

### 58. UI-PROFILE-0058 — /profile [Tài khoản CHEF · Desktop 1280px] — Đổi mật khẩu thiếu mật khẩu hiện tại (currentPassword trống) [UI-PROFILE-0058]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 58 |
| 2 | **ID/Mã kiểm thử** | UI-PROFILE-0058 |
| 3 | **Tên kiểm thử** | /profile [Tài khoản CHEF · Desktop 1280px] — Đổi mật khẩu thiếu mật khẩu hiện tại (currentPassword trống) [UI-PROFILE-0058] |
| 4 | **Mô tả kiểm thử** | Kiểm thử trang hồ sơ cá nhân (/profile) trong ngữ cảnh Tài khoản CHEF · Desktop 1280px: Đổi mật khẩu thiếu mật khẩu hiện tại (currentPassword trống). |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite dev/preview build qua API Gateway (:8080) hoặc MSW/axios mock cô lập; localStorage sạch trước mỗi case; cookie HttpOnly refresh token bật withCredentials: true; viewport chuẩn 1280x800 (và 360x800 cho responsive). |
| 6 | **Các bước thực hiện** | 1. Khởi tạo phiên (role='CHEF'; viewport=1280x800) và điều hướng tới /profile.<br>2. Thiết lập mock/dữ liệu (currentPassword='', newPassword='NewPass123!') và thực hiện: Đổi mật khẩu thiếu mật khẩu hiện tại (currentPassword trống).<br>3. Xác minh API payload/headers, thông báo role='status'/'alert' và bố cục hiển thị. |
| 7 | **Dữ liệu để kiểm thử** | role='CHEF'; viewport=1280x800; currentPassword='', newPassword='NewPass123!' |
| 8 | **Kết quả mong đợi** | Hiện 'Please enter your current password.'; không gọi POST /users/change-password. Hiển thị badge role 'CHEF'; UserMenu đồng bộ liên kết Chef Studio (/chef) cùng tên hồ sơ. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu ProfilePage.jsx, MyRecipesPage.jsx, ProtectedRoute.jsx, api.js. |

### 59. UI-PROFILE-0059 — /profile [Tài khoản ADMIN · Desktop 1280px] — Đổi mật khẩu thiếu mật khẩu hiện tại (currentPassword trống) [UI-PROFILE-0059]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 59 |
| 2 | **ID/Mã kiểm thử** | UI-PROFILE-0059 |
| 3 | **Tên kiểm thử** | /profile [Tài khoản ADMIN · Desktop 1280px] — Đổi mật khẩu thiếu mật khẩu hiện tại (currentPassword trống) [UI-PROFILE-0059] |
| 4 | **Mô tả kiểm thử** | Kiểm thử trang hồ sơ cá nhân (/profile) trong ngữ cảnh Tài khoản ADMIN · Desktop 1280px: Đổi mật khẩu thiếu mật khẩu hiện tại (currentPassword trống). |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite dev/preview build qua API Gateway (:8080) hoặc MSW/axios mock cô lập; localStorage sạch trước mỗi case; cookie HttpOnly refresh token bật withCredentials: true; viewport chuẩn 1280x800 (và 360x800 cho responsive). |
| 6 | **Các bước thực hiện** | 1. Khởi tạo phiên (role='ADMIN'; viewport=1280x800) và điều hướng tới /profile.<br>2. Thiết lập mock/dữ liệu (currentPassword='', newPassword='NewPass123!') và thực hiện: Đổi mật khẩu thiếu mật khẩu hiện tại (currentPassword trống).<br>3. Xác minh API payload/headers, thông báo role='status'/'alert' và bố cục hiển thị. |
| 7 | **Dữ liệu để kiểm thử** | role='ADMIN'; viewport=1280x800; currentPassword='', newPassword='NewPass123!' |
| 8 | **Kết quả mong đợi** | Hiện 'Please enter your current password.'; không gọi POST /users/change-password. Hiển thị badge role 'ADMIN'; UserMenu giữ nguyên quyền truy cập Admin Dashboard (/admin). |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu ProfilePage.jsx, MyRecipesPage.jsx, ProtectedRoute.jsx, api.js. |

### 60. UI-PROFILE-0060 — /profile [Tài khoản MEMBER · Mobile 360x800] — Đổi mật khẩu thiếu mật khẩu hiện tại (currentPassword trống) [UI-PROFILE-0060]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 60 |
| 2 | **ID/Mã kiểm thử** | UI-PROFILE-0060 |
| 3 | **Tên kiểm thử** | /profile [Tài khoản MEMBER · Mobile 360x800] — Đổi mật khẩu thiếu mật khẩu hiện tại (currentPassword trống) [UI-PROFILE-0060] |
| 4 | **Mô tả kiểm thử** | Kiểm thử trang hồ sơ cá nhân (/profile) trong ngữ cảnh Tài khoản MEMBER · Mobile 360x800: Đổi mật khẩu thiếu mật khẩu hiện tại (currentPassword trống). |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite dev/preview build qua API Gateway (:8080) hoặc MSW/axios mock cô lập; localStorage sạch trước mỗi case; cookie HttpOnly refresh token bật withCredentials: true; viewport chuẩn 1280x800 (và 360x800 cho responsive). |
| 6 | **Các bước thực hiện** | 1. Khởi tạo phiên (role='MEMBER'; viewport=360x800) và điều hướng tới /profile.<br>2. Thiết lập mock/dữ liệu (currentPassword='', newPassword='NewPass123!') và thực hiện: Đổi mật khẩu thiếu mật khẩu hiện tại (currentPassword trống).<br>3. Xác minh API payload/headers, thông báo role='status'/'alert' và bố cục hiển thị. |
| 7 | **Dữ liệu để kiểm thử** | role='MEMBER'; viewport=360x800; currentPassword='', newPassword='NewPass123!' |
| 8 | **Kết quả mong đợi** | Hiện 'Please enter your current password.'; không gọi POST /users/change-password. Bố cục thẻ hồ sơ, đổi mật khẩu và modal gia hạn xếp chồng 1 cột gọn trên 360x800, không tràn ngang. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu ProfilePage.jsx, MyRecipesPage.jsx, ProtectedRoute.jsx, api.js. |

### 61. UI-PROFILE-0061 — /profile [Tài khoản MEMBER · Desktop 1280px] — Đổi mật khẩu mới ngắn hơn 6 ký tự (5 ký tự) [UI-PROFILE-0061]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 61 |
| 2 | **ID/Mã kiểm thử** | UI-PROFILE-0061 |
| 3 | **Tên kiểm thử** | /profile [Tài khoản MEMBER · Desktop 1280px] — Đổi mật khẩu mới ngắn hơn 6 ký tự (5 ký tự) [UI-PROFILE-0061] |
| 4 | **Mô tả kiểm thử** | Kiểm thử trang hồ sơ cá nhân (/profile) trong ngữ cảnh Tài khoản MEMBER · Desktop 1280px: Đổi mật khẩu mới ngắn hơn 6 ký tự (5 ký tự). |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite dev/preview build qua API Gateway (:8080) hoặc MSW/axios mock cô lập; localStorage sạch trước mỗi case; cookie HttpOnly refresh token bật withCredentials: true; viewport chuẩn 1280x800 (và 360x800 cho responsive). |
| 6 | **Các bước thực hiện** | 1. Khởi tạo phiên (role='MEMBER'; viewport=1280x800) và điều hướng tới /profile.<br>2. Thiết lập mock/dữ liệu (currentPassword='OldPass123!', newPassword='12345') và thực hiện: Đổi mật khẩu mới ngắn hơn 6 ký tự (5 ký tự).<br>3. Xác minh API payload/headers, thông báo role='status'/'alert' và bố cục hiển thị. |
| 7 | **Dữ liệu để kiểm thử** | role='MEMBER'; viewport=1280x800; currentPassword='OldPass123!', newPassword='12345' |
| 8 | **Kết quả mong đợi** | Hiện 'New password must be at least 6 characters.'; không gọi POST /users/change-password. Hiển thị badge role 'MEMBER'; UserMenu giữ liên kết My Recipes & Profile, không lộ mục Admin. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu ProfilePage.jsx, MyRecipesPage.jsx, ProtectedRoute.jsx, api.js. |

### 62. UI-PROFILE-0062 — /profile [Tài khoản MEMBER sau F5 Hydrate (/auth/me)] — Đổi mật khẩu mới ngắn hơn 6 ký tự (5 ký tự) [UI-PROFILE-0062]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 62 |
| 2 | **ID/Mã kiểm thử** | UI-PROFILE-0062 |
| 3 | **Tên kiểm thử** | /profile [Tài khoản MEMBER sau F5 Hydrate (/auth/me)] — Đổi mật khẩu mới ngắn hơn 6 ký tự (5 ký tự) [UI-PROFILE-0062] |
| 4 | **Mô tả kiểm thử** | Kiểm thử trang hồ sơ cá nhân (/profile) trong ngữ cảnh Tài khoản MEMBER sau F5 Hydrate (/auth/me): Đổi mật khẩu mới ngắn hơn 6 ký tự (5 ký tự). |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite dev/preview build qua API Gateway (:8080) hoặc MSW/axios mock cô lập; localStorage sạch trước mỗi case; cookie HttpOnly refresh token bật withCredentials: true; viewport chuẩn 1280x800 (và 360x800 cho responsive). |
| 6 | **Các bước thực hiện** | 1. Khởi tạo phiên (role='MEMBER'; hydratedFromStorage=true) và điều hướng tới /profile.<br>2. Thiết lập mock/dữ liệu (currentPassword='OldPass123!', newPassword='12345') và thực hiện: Đổi mật khẩu mới ngắn hơn 6 ký tự (5 ký tự).<br>3. Xác minh API payload/headers, thông báo role='status'/'alert' và bố cục hiển thị. |
| 7 | **Dữ liệu để kiểm thử** | role='MEMBER'; hydratedFromStorage=true; currentPassword='OldPass123!', newPassword='12345' |
| 8 | **Kết quả mong đợi** | Hiện 'New password must be at least 6 characters.'; không gọi POST /users/change-password. Phiên khôi phục qua GET /api/auth/me trước khi nạp /profile, không bị nháy redirect sang /login. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu ProfilePage.jsx, MyRecipesPage.jsx, ProtectedRoute.jsx, api.js. |

### 63. UI-PROFILE-0063 — /profile [Tài khoản CHEF · Desktop 1280px] — Đổi mật khẩu mới ngắn hơn 6 ký tự (5 ký tự) [UI-PROFILE-0063]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 63 |
| 2 | **ID/Mã kiểm thử** | UI-PROFILE-0063 |
| 3 | **Tên kiểm thử** | /profile [Tài khoản CHEF · Desktop 1280px] — Đổi mật khẩu mới ngắn hơn 6 ký tự (5 ký tự) [UI-PROFILE-0063] |
| 4 | **Mô tả kiểm thử** | Kiểm thử trang hồ sơ cá nhân (/profile) trong ngữ cảnh Tài khoản CHEF · Desktop 1280px: Đổi mật khẩu mới ngắn hơn 6 ký tự (5 ký tự). |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite dev/preview build qua API Gateway (:8080) hoặc MSW/axios mock cô lập; localStorage sạch trước mỗi case; cookie HttpOnly refresh token bật withCredentials: true; viewport chuẩn 1280x800 (và 360x800 cho responsive). |
| 6 | **Các bước thực hiện** | 1. Khởi tạo phiên (role='CHEF'; viewport=1280x800) và điều hướng tới /profile.<br>2. Thiết lập mock/dữ liệu (currentPassword='OldPass123!', newPassword='12345') và thực hiện: Đổi mật khẩu mới ngắn hơn 6 ký tự (5 ký tự).<br>3. Xác minh API payload/headers, thông báo role='status'/'alert' và bố cục hiển thị. |
| 7 | **Dữ liệu để kiểm thử** | role='CHEF'; viewport=1280x800; currentPassword='OldPass123!', newPassword='12345' |
| 8 | **Kết quả mong đợi** | Hiện 'New password must be at least 6 characters.'; không gọi POST /users/change-password. Hiển thị badge role 'CHEF'; UserMenu đồng bộ liên kết Chef Studio (/chef) cùng tên hồ sơ. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu ProfilePage.jsx, MyRecipesPage.jsx, ProtectedRoute.jsx, api.js. |

### 64. UI-PROFILE-0064 — /profile [Tài khoản ADMIN · Desktop 1280px] — Đổi mật khẩu mới ngắn hơn 6 ký tự (5 ký tự) [UI-PROFILE-0064]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 64 |
| 2 | **ID/Mã kiểm thử** | UI-PROFILE-0064 |
| 3 | **Tên kiểm thử** | /profile [Tài khoản ADMIN · Desktop 1280px] — Đổi mật khẩu mới ngắn hơn 6 ký tự (5 ký tự) [UI-PROFILE-0064] |
| 4 | **Mô tả kiểm thử** | Kiểm thử trang hồ sơ cá nhân (/profile) trong ngữ cảnh Tài khoản ADMIN · Desktop 1280px: Đổi mật khẩu mới ngắn hơn 6 ký tự (5 ký tự). |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite dev/preview build qua API Gateway (:8080) hoặc MSW/axios mock cô lập; localStorage sạch trước mỗi case; cookie HttpOnly refresh token bật withCredentials: true; viewport chuẩn 1280x800 (và 360x800 cho responsive). |
| 6 | **Các bước thực hiện** | 1. Khởi tạo phiên (role='ADMIN'; viewport=1280x800) và điều hướng tới /profile.<br>2. Thiết lập mock/dữ liệu (currentPassword='OldPass123!', newPassword='12345') và thực hiện: Đổi mật khẩu mới ngắn hơn 6 ký tự (5 ký tự).<br>3. Xác minh API payload/headers, thông báo role='status'/'alert' và bố cục hiển thị. |
| 7 | **Dữ liệu để kiểm thử** | role='ADMIN'; viewport=1280x800; currentPassword='OldPass123!', newPassword='12345' |
| 8 | **Kết quả mong đợi** | Hiện 'New password must be at least 6 characters.'; không gọi POST /users/change-password. Hiển thị badge role 'ADMIN'; UserMenu giữ nguyên quyền truy cập Admin Dashboard (/admin). |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu ProfilePage.jsx, MyRecipesPage.jsx, ProtectedRoute.jsx, api.js. |

### 65. UI-PROFILE-0065 — /profile [Tài khoản MEMBER · Mobile 360x800] — Đổi mật khẩu mới ngắn hơn 6 ký tự (5 ký tự) [UI-PROFILE-0065]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 65 |
| 2 | **ID/Mã kiểm thử** | UI-PROFILE-0065 |
| 3 | **Tên kiểm thử** | /profile [Tài khoản MEMBER · Mobile 360x800] — Đổi mật khẩu mới ngắn hơn 6 ký tự (5 ký tự) [UI-PROFILE-0065] |
| 4 | **Mô tả kiểm thử** | Kiểm thử trang hồ sơ cá nhân (/profile) trong ngữ cảnh Tài khoản MEMBER · Mobile 360x800: Đổi mật khẩu mới ngắn hơn 6 ký tự (5 ký tự). |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite dev/preview build qua API Gateway (:8080) hoặc MSW/axios mock cô lập; localStorage sạch trước mỗi case; cookie HttpOnly refresh token bật withCredentials: true; viewport chuẩn 1280x800 (và 360x800 cho responsive). |
| 6 | **Các bước thực hiện** | 1. Khởi tạo phiên (role='MEMBER'; viewport=360x800) và điều hướng tới /profile.<br>2. Thiết lập mock/dữ liệu (currentPassword='OldPass123!', newPassword='12345') và thực hiện: Đổi mật khẩu mới ngắn hơn 6 ký tự (5 ký tự).<br>3. Xác minh API payload/headers, thông báo role='status'/'alert' và bố cục hiển thị. |
| 7 | **Dữ liệu để kiểm thử** | role='MEMBER'; viewport=360x800; currentPassword='OldPass123!', newPassword='12345' |
| 8 | **Kết quả mong đợi** | Hiện 'New password must be at least 6 characters.'; không gọi POST /users/change-password. Bố cục thẻ hồ sơ, đổi mật khẩu và modal gia hạn xếp chồng 1 cột gọn trên 360x800, không tràn ngang. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu ProfilePage.jsx, MyRecipesPage.jsx, ProtectedRoute.jsx, api.js. |

### 66. UI-PROFILE-0066 — /profile [Tài khoản MEMBER · Desktop 1280px] — Đổi mật khẩu với confirmPassword không khớp newPassword [UI-PROFILE-0066]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 66 |
| 2 | **ID/Mã kiểm thử** | UI-PROFILE-0066 |
| 3 | **Tên kiểm thử** | /profile [Tài khoản MEMBER · Desktop 1280px] — Đổi mật khẩu với confirmPassword không khớp newPassword [UI-PROFILE-0066] |
| 4 | **Mô tả kiểm thử** | Kiểm thử trang hồ sơ cá nhân (/profile) trong ngữ cảnh Tài khoản MEMBER · Desktop 1280px: Đổi mật khẩu với confirmPassword không khớp newPassword. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite dev/preview build qua API Gateway (:8080) hoặc MSW/axios mock cô lập; localStorage sạch trước mỗi case; cookie HttpOnly refresh token bật withCredentials: true; viewport chuẩn 1280x800 (và 360x800 cho responsive). |
| 6 | **Các bước thực hiện** | 1. Khởi tạo phiên (role='MEMBER'; viewport=1280x800) và điều hướng tới /profile.<br>2. Thiết lập mock/dữ liệu (newPassword='NewPass123', confirmPassword='NewPass124') và thực hiện: Đổi mật khẩu với confirmPassword không khớp newPassword.<br>3. Xác minh API payload/headers, thông báo role='status'/'alert' và bố cục hiển thị. |
| 7 | **Dữ liệu để kiểm thử** | role='MEMBER'; viewport=1280x800; newPassword='NewPass123', confirmPassword='NewPass124' |
| 8 | **Kết quả mong đợi** | Hiện 'New passwords do not match.'; không gọi POST /users/change-password. Hiển thị badge role 'MEMBER'; UserMenu giữ liên kết My Recipes & Profile, không lộ mục Admin. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu ProfilePage.jsx, MyRecipesPage.jsx, ProtectedRoute.jsx, api.js. |

### 67. UI-PROFILE-0067 — /profile [Tài khoản MEMBER sau F5 Hydrate (/auth/me)] — Đổi mật khẩu với confirmPassword không khớp newPassword [UI-PROFILE-0067]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 67 |
| 2 | **ID/Mã kiểm thử** | UI-PROFILE-0067 |
| 3 | **Tên kiểm thử** | /profile [Tài khoản MEMBER sau F5 Hydrate (/auth/me)] — Đổi mật khẩu với confirmPassword không khớp newPassword [UI-PROFILE-0067] |
| 4 | **Mô tả kiểm thử** | Kiểm thử trang hồ sơ cá nhân (/profile) trong ngữ cảnh Tài khoản MEMBER sau F5 Hydrate (/auth/me): Đổi mật khẩu với confirmPassword không khớp newPassword. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite dev/preview build qua API Gateway (:8080) hoặc MSW/axios mock cô lập; localStorage sạch trước mỗi case; cookie HttpOnly refresh token bật withCredentials: true; viewport chuẩn 1280x800 (và 360x800 cho responsive). |
| 6 | **Các bước thực hiện** | 1. Khởi tạo phiên (role='MEMBER'; hydratedFromStorage=true) và điều hướng tới /profile.<br>2. Thiết lập mock/dữ liệu (newPassword='NewPass123', confirmPassword='NewPass124') và thực hiện: Đổi mật khẩu với confirmPassword không khớp newPassword.<br>3. Xác minh API payload/headers, thông báo role='status'/'alert' và bố cục hiển thị. |
| 7 | **Dữ liệu để kiểm thử** | role='MEMBER'; hydratedFromStorage=true; newPassword='NewPass123', confirmPassword='NewPass124' |
| 8 | **Kết quả mong đợi** | Hiện 'New passwords do not match.'; không gọi POST /users/change-password. Phiên khôi phục qua GET /api/auth/me trước khi nạp /profile, không bị nháy redirect sang /login. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu ProfilePage.jsx, MyRecipesPage.jsx, ProtectedRoute.jsx, api.js. |

### 68. UI-PROFILE-0068 — /profile [Tài khoản CHEF · Desktop 1280px] — Đổi mật khẩu với confirmPassword không khớp newPassword [UI-PROFILE-0068]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 68 |
| 2 | **ID/Mã kiểm thử** | UI-PROFILE-0068 |
| 3 | **Tên kiểm thử** | /profile [Tài khoản CHEF · Desktop 1280px] — Đổi mật khẩu với confirmPassword không khớp newPassword [UI-PROFILE-0068] |
| 4 | **Mô tả kiểm thử** | Kiểm thử trang hồ sơ cá nhân (/profile) trong ngữ cảnh Tài khoản CHEF · Desktop 1280px: Đổi mật khẩu với confirmPassword không khớp newPassword. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite dev/preview build qua API Gateway (:8080) hoặc MSW/axios mock cô lập; localStorage sạch trước mỗi case; cookie HttpOnly refresh token bật withCredentials: true; viewport chuẩn 1280x800 (và 360x800 cho responsive). |
| 6 | **Các bước thực hiện** | 1. Khởi tạo phiên (role='CHEF'; viewport=1280x800) và điều hướng tới /profile.<br>2. Thiết lập mock/dữ liệu (newPassword='NewPass123', confirmPassword='NewPass124') và thực hiện: Đổi mật khẩu với confirmPassword không khớp newPassword.<br>3. Xác minh API payload/headers, thông báo role='status'/'alert' và bố cục hiển thị. |
| 7 | **Dữ liệu để kiểm thử** | role='CHEF'; viewport=1280x800; newPassword='NewPass123', confirmPassword='NewPass124' |
| 8 | **Kết quả mong đợi** | Hiện 'New passwords do not match.'; không gọi POST /users/change-password. Hiển thị badge role 'CHEF'; UserMenu đồng bộ liên kết Chef Studio (/chef) cùng tên hồ sơ. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu ProfilePage.jsx, MyRecipesPage.jsx, ProtectedRoute.jsx, api.js. |

### 69. UI-PROFILE-0069 — /profile [Tài khoản ADMIN · Desktop 1280px] — Đổi mật khẩu với confirmPassword không khớp newPassword [UI-PROFILE-0069]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 69 |
| 2 | **ID/Mã kiểm thử** | UI-PROFILE-0069 |
| 3 | **Tên kiểm thử** | /profile [Tài khoản ADMIN · Desktop 1280px] — Đổi mật khẩu với confirmPassword không khớp newPassword [UI-PROFILE-0069] |
| 4 | **Mô tả kiểm thử** | Kiểm thử trang hồ sơ cá nhân (/profile) trong ngữ cảnh Tài khoản ADMIN · Desktop 1280px: Đổi mật khẩu với confirmPassword không khớp newPassword. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite dev/preview build qua API Gateway (:8080) hoặc MSW/axios mock cô lập; localStorage sạch trước mỗi case; cookie HttpOnly refresh token bật withCredentials: true; viewport chuẩn 1280x800 (và 360x800 cho responsive). |
| 6 | **Các bước thực hiện** | 1. Khởi tạo phiên (role='ADMIN'; viewport=1280x800) và điều hướng tới /profile.<br>2. Thiết lập mock/dữ liệu (newPassword='NewPass123', confirmPassword='NewPass124') và thực hiện: Đổi mật khẩu với confirmPassword không khớp newPassword.<br>3. Xác minh API payload/headers, thông báo role='status'/'alert' và bố cục hiển thị. |
| 7 | **Dữ liệu để kiểm thử** | role='ADMIN'; viewport=1280x800; newPassword='NewPass123', confirmPassword='NewPass124' |
| 8 | **Kết quả mong đợi** | Hiện 'New passwords do not match.'; không gọi POST /users/change-password. Hiển thị badge role 'ADMIN'; UserMenu giữ nguyên quyền truy cập Admin Dashboard (/admin). |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu ProfilePage.jsx, MyRecipesPage.jsx, ProtectedRoute.jsx, api.js. |

### 70. UI-PROFILE-0070 — /profile [Tài khoản MEMBER · Mobile 360x800] — Đổi mật khẩu với confirmPassword không khớp newPassword [UI-PROFILE-0070]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 70 |
| 2 | **ID/Mã kiểm thử** | UI-PROFILE-0070 |
| 3 | **Tên kiểm thử** | /profile [Tài khoản MEMBER · Mobile 360x800] — Đổi mật khẩu với confirmPassword không khớp newPassword [UI-PROFILE-0070] |
| 4 | **Mô tả kiểm thử** | Kiểm thử trang hồ sơ cá nhân (/profile) trong ngữ cảnh Tài khoản MEMBER · Mobile 360x800: Đổi mật khẩu với confirmPassword không khớp newPassword. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite dev/preview build qua API Gateway (:8080) hoặc MSW/axios mock cô lập; localStorage sạch trước mỗi case; cookie HttpOnly refresh token bật withCredentials: true; viewport chuẩn 1280x800 (và 360x800 cho responsive). |
| 6 | **Các bước thực hiện** | 1. Khởi tạo phiên (role='MEMBER'; viewport=360x800) và điều hướng tới /profile.<br>2. Thiết lập mock/dữ liệu (newPassword='NewPass123', confirmPassword='NewPass124') và thực hiện: Đổi mật khẩu với confirmPassword không khớp newPassword.<br>3. Xác minh API payload/headers, thông báo role='status'/'alert' và bố cục hiển thị. |
| 7 | **Dữ liệu để kiểm thử** | role='MEMBER'; viewport=360x800; newPassword='NewPass123', confirmPassword='NewPass124' |
| 8 | **Kết quả mong đợi** | Hiện 'New passwords do not match.'; không gọi POST /users/change-password. Bố cục thẻ hồ sơ, đổi mật khẩu và modal gia hạn xếp chồng 1 cột gọn trên 360x800, không tràn ngang. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu ProfilePage.jsx, MyRecipesPage.jsx, ProtectedRoute.jsx, api.js. |

### 71. UI-PROFILE-0071 — /profile [Tài khoản MEMBER · Desktop 1280px] — Đổi mật khẩu sai mật khẩu hiện tại (API 400/401) [UI-PROFILE-0071]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 71 |
| 2 | **ID/Mã kiểm thử** | UI-PROFILE-0071 |
| 3 | **Tên kiểm thử** | /profile [Tài khoản MEMBER · Desktop 1280px] — Đổi mật khẩu sai mật khẩu hiện tại (API 400/401) [UI-PROFILE-0071] |
| 4 | **Mô tả kiểm thử** | Kiểm thử trang hồ sơ cá nhân (/profile) trong ngữ cảnh Tài khoản MEMBER · Desktop 1280px: Đổi mật khẩu sai mật khẩu hiện tại (API 400/401). |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite dev/preview build qua API Gateway (:8080) hoặc MSW/axios mock cô lập; localStorage sạch trước mỗi case; cookie HttpOnly refresh token bật withCredentials: true; viewport chuẩn 1280x800 (và 360x800 cho responsive). |
| 6 | **Các bước thực hiện** | 1. Khởi tạo phiên (role='MEMBER'; viewport=1280x800) và điều hướng tới /profile.<br>2. Thiết lập mock/dữ liệu (POST /users/change-password -> 400 {message:'Current password is incorrect'}) và thực hiện: Đổi mật khẩu sai mật khẩu hiện tại (API 400/401).<br>3. Xác minh API payload/headers, thông báo role='status'/'alert' và bố cục hiển thị. |
| 7 | **Dữ liệu để kiểm thử** | role='MEMBER'; viewport=1280x800; POST /users/change-password -> 400 {message:'Current password is incorrect'} |
| 8 | **Kết quả mong đợi** | Hiển thị đúng thông báo lỗi 'Current password is incorrect'; giữ nguyên phiên đăng nhập hiện tại. Hiển thị badge role 'MEMBER'; UserMenu giữ liên kết My Recipes & Profile, không lộ mục Admin. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu ProfilePage.jsx, MyRecipesPage.jsx, ProtectedRoute.jsx, api.js. |

### 72. UI-PROFILE-0072 — /profile [Tài khoản MEMBER sau F5 Hydrate (/auth/me)] — Đổi mật khẩu sai mật khẩu hiện tại (API 400/401) [UI-PROFILE-0072]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 72 |
| 2 | **ID/Mã kiểm thử** | UI-PROFILE-0072 |
| 3 | **Tên kiểm thử** | /profile [Tài khoản MEMBER sau F5 Hydrate (/auth/me)] — Đổi mật khẩu sai mật khẩu hiện tại (API 400/401) [UI-PROFILE-0072] |
| 4 | **Mô tả kiểm thử** | Kiểm thử trang hồ sơ cá nhân (/profile) trong ngữ cảnh Tài khoản MEMBER sau F5 Hydrate (/auth/me): Đổi mật khẩu sai mật khẩu hiện tại (API 400/401). |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite dev/preview build qua API Gateway (:8080) hoặc MSW/axios mock cô lập; localStorage sạch trước mỗi case; cookie HttpOnly refresh token bật withCredentials: true; viewport chuẩn 1280x800 (và 360x800 cho responsive). |
| 6 | **Các bước thực hiện** | 1. Khởi tạo phiên (role='MEMBER'; hydratedFromStorage=true) và điều hướng tới /profile.<br>2. Thiết lập mock/dữ liệu (POST /users/change-password -> 400 {message:'Current password is incorrect'}) và thực hiện: Đổi mật khẩu sai mật khẩu hiện tại (API 400/401).<br>3. Xác minh API payload/headers, thông báo role='status'/'alert' và bố cục hiển thị. |
| 7 | **Dữ liệu để kiểm thử** | role='MEMBER'; hydratedFromStorage=true; POST /users/change-password -> 400 {message:'Current password is incorrect'} |
| 8 | **Kết quả mong đợi** | Hiển thị đúng thông báo lỗi 'Current password is incorrect'; giữ nguyên phiên đăng nhập hiện tại. Phiên khôi phục qua GET /api/auth/me trước khi nạp /profile, không bị nháy redirect sang /login. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu ProfilePage.jsx, MyRecipesPage.jsx, ProtectedRoute.jsx, api.js. |

### 73. UI-PROFILE-0073 — /profile [Tài khoản CHEF · Desktop 1280px] — Đổi mật khẩu sai mật khẩu hiện tại (API 400/401) [UI-PROFILE-0073]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 73 |
| 2 | **ID/Mã kiểm thử** | UI-PROFILE-0073 |
| 3 | **Tên kiểm thử** | /profile [Tài khoản CHEF · Desktop 1280px] — Đổi mật khẩu sai mật khẩu hiện tại (API 400/401) [UI-PROFILE-0073] |
| 4 | **Mô tả kiểm thử** | Kiểm thử trang hồ sơ cá nhân (/profile) trong ngữ cảnh Tài khoản CHEF · Desktop 1280px: Đổi mật khẩu sai mật khẩu hiện tại (API 400/401). |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite dev/preview build qua API Gateway (:8080) hoặc MSW/axios mock cô lập; localStorage sạch trước mỗi case; cookie HttpOnly refresh token bật withCredentials: true; viewport chuẩn 1280x800 (và 360x800 cho responsive). |
| 6 | **Các bước thực hiện** | 1. Khởi tạo phiên (role='CHEF'; viewport=1280x800) và điều hướng tới /profile.<br>2. Thiết lập mock/dữ liệu (POST /users/change-password -> 400 {message:'Current password is incorrect'}) và thực hiện: Đổi mật khẩu sai mật khẩu hiện tại (API 400/401).<br>3. Xác minh API payload/headers, thông báo role='status'/'alert' và bố cục hiển thị. |
| 7 | **Dữ liệu để kiểm thử** | role='CHEF'; viewport=1280x800; POST /users/change-password -> 400 {message:'Current password is incorrect'} |
| 8 | **Kết quả mong đợi** | Hiển thị đúng thông báo lỗi 'Current password is incorrect'; giữ nguyên phiên đăng nhập hiện tại. Hiển thị badge role 'CHEF'; UserMenu đồng bộ liên kết Chef Studio (/chef) cùng tên hồ sơ. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu ProfilePage.jsx, MyRecipesPage.jsx, ProtectedRoute.jsx, api.js. |

### 74. UI-PROFILE-0074 — /profile [Tài khoản ADMIN · Desktop 1280px] — Đổi mật khẩu sai mật khẩu hiện tại (API 400/401) [UI-PROFILE-0074]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 74 |
| 2 | **ID/Mã kiểm thử** | UI-PROFILE-0074 |
| 3 | **Tên kiểm thử** | /profile [Tài khoản ADMIN · Desktop 1280px] — Đổi mật khẩu sai mật khẩu hiện tại (API 400/401) [UI-PROFILE-0074] |
| 4 | **Mô tả kiểm thử** | Kiểm thử trang hồ sơ cá nhân (/profile) trong ngữ cảnh Tài khoản ADMIN · Desktop 1280px: Đổi mật khẩu sai mật khẩu hiện tại (API 400/401). |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite dev/preview build qua API Gateway (:8080) hoặc MSW/axios mock cô lập; localStorage sạch trước mỗi case; cookie HttpOnly refresh token bật withCredentials: true; viewport chuẩn 1280x800 (và 360x800 cho responsive). |
| 6 | **Các bước thực hiện** | 1. Khởi tạo phiên (role='ADMIN'; viewport=1280x800) và điều hướng tới /profile.<br>2. Thiết lập mock/dữ liệu (POST /users/change-password -> 400 {message:'Current password is incorrect'}) và thực hiện: Đổi mật khẩu sai mật khẩu hiện tại (API 400/401).<br>3. Xác minh API payload/headers, thông báo role='status'/'alert' và bố cục hiển thị. |
| 7 | **Dữ liệu để kiểm thử** | role='ADMIN'; viewport=1280x800; POST /users/change-password -> 400 {message:'Current password is incorrect'} |
| 8 | **Kết quả mong đợi** | Hiển thị đúng thông báo lỗi 'Current password is incorrect'; giữ nguyên phiên đăng nhập hiện tại. Hiển thị badge role 'ADMIN'; UserMenu giữ nguyên quyền truy cập Admin Dashboard (/admin). |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu ProfilePage.jsx, MyRecipesPage.jsx, ProtectedRoute.jsx, api.js. |

### 75. UI-PROFILE-0075 — /profile [Tài khoản MEMBER · Mobile 360x800] — Đổi mật khẩu sai mật khẩu hiện tại (API 400/401) [UI-PROFILE-0075]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 75 |
| 2 | **ID/Mã kiểm thử** | UI-PROFILE-0075 |
| 3 | **Tên kiểm thử** | /profile [Tài khoản MEMBER · Mobile 360x800] — Đổi mật khẩu sai mật khẩu hiện tại (API 400/401) [UI-PROFILE-0075] |
| 4 | **Mô tả kiểm thử** | Kiểm thử trang hồ sơ cá nhân (/profile) trong ngữ cảnh Tài khoản MEMBER · Mobile 360x800: Đổi mật khẩu sai mật khẩu hiện tại (API 400/401). |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite dev/preview build qua API Gateway (:8080) hoặc MSW/axios mock cô lập; localStorage sạch trước mỗi case; cookie HttpOnly refresh token bật withCredentials: true; viewport chuẩn 1280x800 (và 360x800 cho responsive). |
| 6 | **Các bước thực hiện** | 1. Khởi tạo phiên (role='MEMBER'; viewport=360x800) và điều hướng tới /profile.<br>2. Thiết lập mock/dữ liệu (POST /users/change-password -> 400 {message:'Current password is incorrect'}) và thực hiện: Đổi mật khẩu sai mật khẩu hiện tại (API 400/401).<br>3. Xác minh API payload/headers, thông báo role='status'/'alert' và bố cục hiển thị. |
| 7 | **Dữ liệu để kiểm thử** | role='MEMBER'; viewport=360x800; POST /users/change-password -> 400 {message:'Current password is incorrect'} |
| 8 | **Kết quả mong đợi** | Hiển thị đúng thông báo lỗi 'Current password is incorrect'; giữ nguyên phiên đăng nhập hiện tại. Bố cục thẻ hồ sơ, đổi mật khẩu và modal gia hạn xếp chồng 1 cột gọn trên 360x800, không tràn ngang. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu ProfilePage.jsx, MyRecipesPage.jsx, ProtectedRoute.jsx, api.js. |

### 76. UI-PROFILE-0076 — /profile [Tài khoản MEMBER · Desktop 1280px] — Mở modal gia hạn (Renew Subscription) chọn MONTHLY ($10) hoặc YEARLY ($100) kèm header Idempotency-Key [UI-PROFILE-0076]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 76 |
| 2 | **ID/Mã kiểm thử** | UI-PROFILE-0076 |
| 3 | **Tên kiểm thử** | /profile [Tài khoản MEMBER · Desktop 1280px] — Mở modal gia hạn (Renew Subscription) chọn MONTHLY ($10) hoặc YEARLY ($100) kèm header Idempotency-Key [UI-PROFILE-0076] |
| 4 | **Mô tả kiểm thử** | Kiểm thử trang hồ sơ cá nhân (/profile) trong ngữ cảnh Tài khoản MEMBER · Desktop 1280px: Mở modal gia hạn (Renew Subscription) chọn MONTHLY ($10) hoặc YEARLY ($100) kèm header Idempotency-Key. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite dev/preview build qua API Gateway (:8080) hoặc MSW/axios mock cô lập; localStorage sạch trước mỗi case; cookie HttpOnly refresh token bật withCredentials: true; viewport chuẩn 1280x800 (và 360x800 cho responsive). |
| 6 | **Các bước thực hiện** | 1. Khởi tạo phiên (role='MEMBER'; viewport=1280x800) và điều hướng tới /profile.<br>2. Thiết lập mock/dữ liệu (POST /users/subscription/renew + header Idempotency-Key) và thực hiện: Mở modal gia hạn (Renew Subscription) chọn MONTHLY ($10) hoặc YEARLY ($100) kèm header Idempotency-Key.<br>3. Xác minh API payload/headers, thông báo role='status'/'alert' và bố cục hiển thị. |
| 7 | **Dữ liệu để kiểm thử** | role='MEMBER'; viewport=1280x800; POST /users/subscription/renew + header Idempotency-Key |
| 8 | **Kết quả mong đợi** | Gửi đúng header Idempotency-Key và planType; thành công cập nhật subscriptionEndDate mới trên UI. Hiển thị badge role 'MEMBER'; UserMenu giữ liên kết My Recipes & Profile, không lộ mục Admin. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu ProfilePage.jsx, MyRecipesPage.jsx, ProtectedRoute.jsx, api.js. |

### 77. UI-PROFILE-0077 — /profile [Tài khoản MEMBER sau F5 Hydrate (/auth/me)] — Mở modal gia hạn (Renew Subscription) chọn MONTHLY ($10) hoặc YEARLY ($100) kèm header Idempotency-Key [UI-PROFILE-0077]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 77 |
| 2 | **ID/Mã kiểm thử** | UI-PROFILE-0077 |
| 3 | **Tên kiểm thử** | /profile [Tài khoản MEMBER sau F5 Hydrate (/auth/me)] — Mở modal gia hạn (Renew Subscription) chọn MONTHLY ($10) hoặc YEARLY ($100) kèm header Idempotency-Key [UI-PROFILE-0077] |
| 4 | **Mô tả kiểm thử** | Kiểm thử trang hồ sơ cá nhân (/profile) trong ngữ cảnh Tài khoản MEMBER sau F5 Hydrate (/auth/me): Mở modal gia hạn (Renew Subscription) chọn MONTHLY ($10) hoặc YEARLY ($100) kèm header Idempotency-Key. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite dev/preview build qua API Gateway (:8080) hoặc MSW/axios mock cô lập; localStorage sạch trước mỗi case; cookie HttpOnly refresh token bật withCredentials: true; viewport chuẩn 1280x800 (và 360x800 cho responsive). |
| 6 | **Các bước thực hiện** | 1. Khởi tạo phiên (role='MEMBER'; hydratedFromStorage=true) và điều hướng tới /profile.<br>2. Thiết lập mock/dữ liệu (POST /users/subscription/renew + header Idempotency-Key) và thực hiện: Mở modal gia hạn (Renew Subscription) chọn MONTHLY ($10) hoặc YEARLY ($100) kèm header Idempotency-Key.<br>3. Xác minh API payload/headers, thông báo role='status'/'alert' và bố cục hiển thị. |
| 7 | **Dữ liệu để kiểm thử** | role='MEMBER'; hydratedFromStorage=true; POST /users/subscription/renew + header Idempotency-Key |
| 8 | **Kết quả mong đợi** | Gửi đúng header Idempotency-Key và planType; thành công cập nhật subscriptionEndDate mới trên UI. Phiên khôi phục qua GET /api/auth/me trước khi nạp /profile, không bị nháy redirect sang /login. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu ProfilePage.jsx, MyRecipesPage.jsx, ProtectedRoute.jsx, api.js. |

### 78. UI-PROFILE-0078 — /profile [Tài khoản CHEF · Desktop 1280px] — Mở modal gia hạn (Renew Subscription) chọn MONTHLY ($10) hoặc YEARLY ($100) kèm header Idempotency-Key [UI-PROFILE-0078]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 78 |
| 2 | **ID/Mã kiểm thử** | UI-PROFILE-0078 |
| 3 | **Tên kiểm thử** | /profile [Tài khoản CHEF · Desktop 1280px] — Mở modal gia hạn (Renew Subscription) chọn MONTHLY ($10) hoặc YEARLY ($100) kèm header Idempotency-Key [UI-PROFILE-0078] |
| 4 | **Mô tả kiểm thử** | Kiểm thử trang hồ sơ cá nhân (/profile) trong ngữ cảnh Tài khoản CHEF · Desktop 1280px: Mở modal gia hạn (Renew Subscription) chọn MONTHLY ($10) hoặc YEARLY ($100) kèm header Idempotency-Key. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite dev/preview build qua API Gateway (:8080) hoặc MSW/axios mock cô lập; localStorage sạch trước mỗi case; cookie HttpOnly refresh token bật withCredentials: true; viewport chuẩn 1280x800 (và 360x800 cho responsive). |
| 6 | **Các bước thực hiện** | 1. Khởi tạo phiên (role='CHEF'; viewport=1280x800) và điều hướng tới /profile.<br>2. Thiết lập mock/dữ liệu (POST /users/subscription/renew + header Idempotency-Key) và thực hiện: Mở modal gia hạn (Renew Subscription) chọn MONTHLY ($10) hoặc YEARLY ($100) kèm header Idempotency-Key.<br>3. Xác minh API payload/headers, thông báo role='status'/'alert' và bố cục hiển thị. |
| 7 | **Dữ liệu để kiểm thử** | role='CHEF'; viewport=1280x800; POST /users/subscription/renew + header Idempotency-Key |
| 8 | **Kết quả mong đợi** | Gửi đúng header Idempotency-Key và planType; thành công cập nhật subscriptionEndDate mới trên UI. Hiển thị badge role 'CHEF'; UserMenu đồng bộ liên kết Chef Studio (/chef) cùng tên hồ sơ. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu ProfilePage.jsx, MyRecipesPage.jsx, ProtectedRoute.jsx, api.js. |

### 79. UI-PROFILE-0079 — /profile [Tài khoản ADMIN · Desktop 1280px] — Mở modal gia hạn (Renew Subscription) chọn MONTHLY ($10) hoặc YEARLY ($100) kèm header Idempotency-Key [UI-PROFILE-0079]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 79 |
| 2 | **ID/Mã kiểm thử** | UI-PROFILE-0079 |
| 3 | **Tên kiểm thử** | /profile [Tài khoản ADMIN · Desktop 1280px] — Mở modal gia hạn (Renew Subscription) chọn MONTHLY ($10) hoặc YEARLY ($100) kèm header Idempotency-Key [UI-PROFILE-0079] |
| 4 | **Mô tả kiểm thử** | Kiểm thử trang hồ sơ cá nhân (/profile) trong ngữ cảnh Tài khoản ADMIN · Desktop 1280px: Mở modal gia hạn (Renew Subscription) chọn MONTHLY ($10) hoặc YEARLY ($100) kèm header Idempotency-Key. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite dev/preview build qua API Gateway (:8080) hoặc MSW/axios mock cô lập; localStorage sạch trước mỗi case; cookie HttpOnly refresh token bật withCredentials: true; viewport chuẩn 1280x800 (và 360x800 cho responsive). |
| 6 | **Các bước thực hiện** | 1. Khởi tạo phiên (role='ADMIN'; viewport=1280x800) và điều hướng tới /profile.<br>2. Thiết lập mock/dữ liệu (POST /users/subscription/renew + header Idempotency-Key) và thực hiện: Mở modal gia hạn (Renew Subscription) chọn MONTHLY ($10) hoặc YEARLY ($100) kèm header Idempotency-Key.<br>3. Xác minh API payload/headers, thông báo role='status'/'alert' và bố cục hiển thị. |
| 7 | **Dữ liệu để kiểm thử** | role='ADMIN'; viewport=1280x800; POST /users/subscription/renew + header Idempotency-Key |
| 8 | **Kết quả mong đợi** | Gửi đúng header Idempotency-Key và planType; thành công cập nhật subscriptionEndDate mới trên UI. Hiển thị badge role 'ADMIN'; UserMenu giữ nguyên quyền truy cập Admin Dashboard (/admin). |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu ProfilePage.jsx, MyRecipesPage.jsx, ProtectedRoute.jsx, api.js. |

### 80. UI-PROFILE-0080 — /profile [Tài khoản MEMBER · Mobile 360x800] — Mở modal gia hạn (Renew Subscription) chọn MONTHLY ($10) hoặc YEARLY ($100) kèm header Idempotency-Key [UI-PROFILE-0080]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 80 |
| 2 | **ID/Mã kiểm thử** | UI-PROFILE-0080 |
| 3 | **Tên kiểm thử** | /profile [Tài khoản MEMBER · Mobile 360x800] — Mở modal gia hạn (Renew Subscription) chọn MONTHLY ($10) hoặc YEARLY ($100) kèm header Idempotency-Key [UI-PROFILE-0080] |
| 4 | **Mô tả kiểm thử** | Kiểm thử trang hồ sơ cá nhân (/profile) trong ngữ cảnh Tài khoản MEMBER · Mobile 360x800: Mở modal gia hạn (Renew Subscription) chọn MONTHLY ($10) hoặc YEARLY ($100) kèm header Idempotency-Key. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite dev/preview build qua API Gateway (:8080) hoặc MSW/axios mock cô lập; localStorage sạch trước mỗi case; cookie HttpOnly refresh token bật withCredentials: true; viewport chuẩn 1280x800 (và 360x800 cho responsive). |
| 6 | **Các bước thực hiện** | 1. Khởi tạo phiên (role='MEMBER'; viewport=360x800) và điều hướng tới /profile.<br>2. Thiết lập mock/dữ liệu (POST /users/subscription/renew + header Idempotency-Key) và thực hiện: Mở modal gia hạn (Renew Subscription) chọn MONTHLY ($10) hoặc YEARLY ($100) kèm header Idempotency-Key.<br>3. Xác minh API payload/headers, thông báo role='status'/'alert' và bố cục hiển thị. |
| 7 | **Dữ liệu để kiểm thử** | role='MEMBER'; viewport=360x800; POST /users/subscription/renew + header Idempotency-Key |
| 8 | **Kết quả mong đợi** | Gửi đúng header Idempotency-Key và planType; thành công cập nhật subscriptionEndDate mới trên UI. Bố cục thẻ hồ sơ, đổi mật khẩu và modal gia hạn xếp chồng 1 cột gọn trên 360x800, không tràn ngang. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu ProfilePage.jsx, MyRecipesPage.jsx, ProtectedRoute.jsx, api.js. |

### 81. UI-PROFILE-0081 — /profile [Tài khoản MEMBER · Desktop 1280px] — Gia hạn thiếu thông tin thẻ (cardHolderName / cardNumber / expiryDate / cvv trống) [UI-PROFILE-0081]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 81 |
| 2 | **ID/Mã kiểm thử** | UI-PROFILE-0081 |
| 3 | **Tên kiểm thử** | /profile [Tài khoản MEMBER · Desktop 1280px] — Gia hạn thiếu thông tin thẻ (cardHolderName / cardNumber / expiryDate / cvv trống) [UI-PROFILE-0081] |
| 4 | **Mô tả kiểm thử** | Kiểm thử trang hồ sơ cá nhân (/profile) trong ngữ cảnh Tài khoản MEMBER · Desktop 1280px: Gia hạn thiếu thông tin thẻ (cardHolderName / cardNumber / expiryDate / cvv trống). |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite dev/preview build qua API Gateway (:8080) hoặc MSW/axios mock cô lập; localStorage sạch trước mỗi case; cookie HttpOnly refresh token bật withCredentials: true; viewport chuẩn 1280x800 (và 360x800 cho responsive). |
| 6 | **Các bước thực hiện** | 1. Khởi tạo phiên (role='MEMBER'; viewport=1280x800) và điều hướng tới /profile.<br>2. Thiết lập mock/dữ liệu (cardNumber='', planType='YEARLY') và thực hiện: Gia hạn thiếu thông tin thẻ (cardHolderName / cardNumber / expiryDate / cvv trống).<br>3. Xác minh API payload/headers, thông báo role='status'/'alert' và bố cục hiển thị. |
| 7 | **Dữ liệu để kiểm thử** | role='MEMBER'; viewport=1280x800; cardNumber='', planType='YEARLY' |
| 8 | **Kết quả mong đợi** | Hiện 'Please complete all payment card details.'; không gọi POST /users/subscription/renew. Hiển thị badge role 'MEMBER'; UserMenu giữ liên kết My Recipes & Profile, không lộ mục Admin. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu ProfilePage.jsx, MyRecipesPage.jsx, ProtectedRoute.jsx, api.js. |

### 82. UI-PROFILE-0082 — /profile [Tài khoản MEMBER sau F5 Hydrate (/auth/me)] — Gia hạn thiếu thông tin thẻ (cardHolderName / cardNumber / expiryDate / cvv trống) [UI-PROFILE-0082]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 82 |
| 2 | **ID/Mã kiểm thử** | UI-PROFILE-0082 |
| 3 | **Tên kiểm thử** | /profile [Tài khoản MEMBER sau F5 Hydrate (/auth/me)] — Gia hạn thiếu thông tin thẻ (cardHolderName / cardNumber / expiryDate / cvv trống) [UI-PROFILE-0082] |
| 4 | **Mô tả kiểm thử** | Kiểm thử trang hồ sơ cá nhân (/profile) trong ngữ cảnh Tài khoản MEMBER sau F5 Hydrate (/auth/me): Gia hạn thiếu thông tin thẻ (cardHolderName / cardNumber / expiryDate / cvv trống). |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite dev/preview build qua API Gateway (:8080) hoặc MSW/axios mock cô lập; localStorage sạch trước mỗi case; cookie HttpOnly refresh token bật withCredentials: true; viewport chuẩn 1280x800 (và 360x800 cho responsive). |
| 6 | **Các bước thực hiện** | 1. Khởi tạo phiên (role='MEMBER'; hydratedFromStorage=true) và điều hướng tới /profile.<br>2. Thiết lập mock/dữ liệu (cardNumber='', planType='YEARLY') và thực hiện: Gia hạn thiếu thông tin thẻ (cardHolderName / cardNumber / expiryDate / cvv trống).<br>3. Xác minh API payload/headers, thông báo role='status'/'alert' và bố cục hiển thị. |
| 7 | **Dữ liệu để kiểm thử** | role='MEMBER'; hydratedFromStorage=true; cardNumber='', planType='YEARLY' |
| 8 | **Kết quả mong đợi** | Hiện 'Please complete all payment card details.'; không gọi POST /users/subscription/renew. Phiên khôi phục qua GET /api/auth/me trước khi nạp /profile, không bị nháy redirect sang /login. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu ProfilePage.jsx, MyRecipesPage.jsx, ProtectedRoute.jsx, api.js. |

### 83. UI-PROFILE-0083 — /profile [Tài khoản CHEF · Desktop 1280px] — Gia hạn thiếu thông tin thẻ (cardHolderName / cardNumber / expiryDate / cvv trống) [UI-PROFILE-0083]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 83 |
| 2 | **ID/Mã kiểm thử** | UI-PROFILE-0083 |
| 3 | **Tên kiểm thử** | /profile [Tài khoản CHEF · Desktop 1280px] — Gia hạn thiếu thông tin thẻ (cardHolderName / cardNumber / expiryDate / cvv trống) [UI-PROFILE-0083] |
| 4 | **Mô tả kiểm thử** | Kiểm thử trang hồ sơ cá nhân (/profile) trong ngữ cảnh Tài khoản CHEF · Desktop 1280px: Gia hạn thiếu thông tin thẻ (cardHolderName / cardNumber / expiryDate / cvv trống). |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite dev/preview build qua API Gateway (:8080) hoặc MSW/axios mock cô lập; localStorage sạch trước mỗi case; cookie HttpOnly refresh token bật withCredentials: true; viewport chuẩn 1280x800 (và 360x800 cho responsive). |
| 6 | **Các bước thực hiện** | 1. Khởi tạo phiên (role='CHEF'; viewport=1280x800) và điều hướng tới /profile.<br>2. Thiết lập mock/dữ liệu (cardNumber='', planType='YEARLY') và thực hiện: Gia hạn thiếu thông tin thẻ (cardHolderName / cardNumber / expiryDate / cvv trống).<br>3. Xác minh API payload/headers, thông báo role='status'/'alert' và bố cục hiển thị. |
| 7 | **Dữ liệu để kiểm thử** | role='CHEF'; viewport=1280x800; cardNumber='', planType='YEARLY' |
| 8 | **Kết quả mong đợi** | Hiện 'Please complete all payment card details.'; không gọi POST /users/subscription/renew. Hiển thị badge role 'CHEF'; UserMenu đồng bộ liên kết Chef Studio (/chef) cùng tên hồ sơ. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu ProfilePage.jsx, MyRecipesPage.jsx, ProtectedRoute.jsx, api.js. |

### 84. UI-PROFILE-0084 — /profile [Tài khoản ADMIN · Desktop 1280px] — Gia hạn thiếu thông tin thẻ (cardHolderName / cardNumber / expiryDate / cvv trống) [UI-PROFILE-0084]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 84 |
| 2 | **ID/Mã kiểm thử** | UI-PROFILE-0084 |
| 3 | **Tên kiểm thử** | /profile [Tài khoản ADMIN · Desktop 1280px] — Gia hạn thiếu thông tin thẻ (cardHolderName / cardNumber / expiryDate / cvv trống) [UI-PROFILE-0084] |
| 4 | **Mô tả kiểm thử** | Kiểm thử trang hồ sơ cá nhân (/profile) trong ngữ cảnh Tài khoản ADMIN · Desktop 1280px: Gia hạn thiếu thông tin thẻ (cardHolderName / cardNumber / expiryDate / cvv trống). |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite dev/preview build qua API Gateway (:8080) hoặc MSW/axios mock cô lập; localStorage sạch trước mỗi case; cookie HttpOnly refresh token bật withCredentials: true; viewport chuẩn 1280x800 (và 360x800 cho responsive). |
| 6 | **Các bước thực hiện** | 1. Khởi tạo phiên (role='ADMIN'; viewport=1280x800) và điều hướng tới /profile.<br>2. Thiết lập mock/dữ liệu (cardNumber='', planType='YEARLY') và thực hiện: Gia hạn thiếu thông tin thẻ (cardHolderName / cardNumber / expiryDate / cvv trống).<br>3. Xác minh API payload/headers, thông báo role='status'/'alert' và bố cục hiển thị. |
| 7 | **Dữ liệu để kiểm thử** | role='ADMIN'; viewport=1280x800; cardNumber='', planType='YEARLY' |
| 8 | **Kết quả mong đợi** | Hiện 'Please complete all payment card details.'; không gọi POST /users/subscription/renew. Hiển thị badge role 'ADMIN'; UserMenu giữ nguyên quyền truy cập Admin Dashboard (/admin). |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu ProfilePage.jsx, MyRecipesPage.jsx, ProtectedRoute.jsx, api.js. |

### 85. UI-PROFILE-0085 — /profile [Tài khoản MEMBER · Mobile 360x800] — Gia hạn thiếu thông tin thẻ (cardHolderName / cardNumber / expiryDate / cvv trống) [UI-PROFILE-0085]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 85 |
| 2 | **ID/Mã kiểm thử** | UI-PROFILE-0085 |
| 3 | **Tên kiểm thử** | /profile [Tài khoản MEMBER · Mobile 360x800] — Gia hạn thiếu thông tin thẻ (cardHolderName / cardNumber / expiryDate / cvv trống) [UI-PROFILE-0085] |
| 4 | **Mô tả kiểm thử** | Kiểm thử trang hồ sơ cá nhân (/profile) trong ngữ cảnh Tài khoản MEMBER · Mobile 360x800: Gia hạn thiếu thông tin thẻ (cardHolderName / cardNumber / expiryDate / cvv trống). |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite dev/preview build qua API Gateway (:8080) hoặc MSW/axios mock cô lập; localStorage sạch trước mỗi case; cookie HttpOnly refresh token bật withCredentials: true; viewport chuẩn 1280x800 (và 360x800 cho responsive). |
| 6 | **Các bước thực hiện** | 1. Khởi tạo phiên (role='MEMBER'; viewport=360x800) và điều hướng tới /profile.<br>2. Thiết lập mock/dữ liệu (cardNumber='', planType='YEARLY') và thực hiện: Gia hạn thiếu thông tin thẻ (cardHolderName / cardNumber / expiryDate / cvv trống).<br>3. Xác minh API payload/headers, thông báo role='status'/'alert' và bố cục hiển thị. |
| 7 | **Dữ liệu để kiểm thử** | role='MEMBER'; viewport=360x800; cardNumber='', planType='YEARLY' |
| 8 | **Kết quả mong đợi** | Hiện 'Please complete all payment card details.'; không gọi POST /users/subscription/renew. Bố cục thẻ hồ sơ, đổi mật khẩu và modal gia hạn xếp chồng 1 cột gọn trên 360x800, không tràn ngang. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu ProfilePage.jsx, MyRecipesPage.jsx, ProtectedRoute.jsx, api.js. |

### 86. UI-PROFILE-0086 — /profile [Tài khoản MEMBER · Desktop 1280px] — Gia hạn retry sau timeout mạng giữ nguyên renewIdempotencyKey để chống trừ tiền 2 lần [UI-PROFILE-0086]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 86 |
| 2 | **ID/Mã kiểm thử** | UI-PROFILE-0086 |
| 3 | **Tên kiểm thử** | /profile [Tài khoản MEMBER · Desktop 1280px] — Gia hạn retry sau timeout mạng giữ nguyên renewIdempotencyKey để chống trừ tiền 2 lần [UI-PROFILE-0086] |
| 4 | **Mô tả kiểm thử** | Kiểm thử trang hồ sơ cá nhân (/profile) trong ngữ cảnh Tài khoản MEMBER · Desktop 1280px: Gia hạn retry sau timeout mạng giữ nguyên renewIdempotencyKey để chống trừ tiền 2 lần. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite dev/preview build qua API Gateway (:8080) hoặc MSW/axios mock cô lập; localStorage sạch trước mỗi case; cookie HttpOnly refresh token bật withCredentials: true; viewport chuẩn 1280x800 (và 360x800 cho responsive). |
| 6 | **Các bước thực hiện** | 1. Khởi tạo phiên (role='MEMBER'; viewport=1280x800) và điều hướng tới /profile.<br>2. Thiết lập mock/dữ liệu (Attempt 1 timeout -> bấm Pay lại Attempt 2 -> 200) và thực hiện: Gia hạn retry sau timeout mạng giữ nguyên renewIdempotencyKey để chống trừ tiền 2 lần.<br>3. Xác minh API payload/headers, thông báo role='status'/'alert' và bố cục hiển thị. |
| 7 | **Dữ liệu để kiểm thử** | role='MEMBER'; viewport=1280x800; Attempt 1 timeout -> bấm Pay lại Attempt 2 -> 200 |
| 8 | **Kết quả mong đợi** | Header Idempotency-Key ở lần gửi thứ 2 trùng khớp 100% lần 1 (chống duplicate charge) và chỉ tạo নতুন key sau khi thanh toán thành công. Hiển thị badge role 'MEMBER'; UserMenu giữ liên kết My Recipes & Profile, không lộ mục Admin. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu ProfilePage.jsx, MyRecipesPage.jsx, ProtectedRoute.jsx, api.js. |

### 87. UI-PROFILE-0087 — /profile [Tài khoản MEMBER sau F5 Hydrate (/auth/me)] — Gia hạn retry sau timeout mạng giữ nguyên renewIdempotencyKey để chống trừ tiền 2 lần [UI-PROFILE-0087]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 87 |
| 2 | **ID/Mã kiểm thử** | UI-PROFILE-0087 |
| 3 | **Tên kiểm thử** | /profile [Tài khoản MEMBER sau F5 Hydrate (/auth/me)] — Gia hạn retry sau timeout mạng giữ nguyên renewIdempotencyKey để chống trừ tiền 2 lần [UI-PROFILE-0087] |
| 4 | **Mô tả kiểm thử** | Kiểm thử trang hồ sơ cá nhân (/profile) trong ngữ cảnh Tài khoản MEMBER sau F5 Hydrate (/auth/me): Gia hạn retry sau timeout mạng giữ nguyên renewIdempotencyKey để chống trừ tiền 2 lần. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite dev/preview build qua API Gateway (:8080) hoặc MSW/axios mock cô lập; localStorage sạch trước mỗi case; cookie HttpOnly refresh token bật withCredentials: true; viewport chuẩn 1280x800 (và 360x800 cho responsive). |
| 6 | **Các bước thực hiện** | 1. Khởi tạo phiên (role='MEMBER'; hydratedFromStorage=true) và điều hướng tới /profile.<br>2. Thiết lập mock/dữ liệu (Attempt 1 timeout -> bấm Pay lại Attempt 2 -> 200) và thực hiện: Gia hạn retry sau timeout mạng giữ nguyên renewIdempotencyKey để chống trừ tiền 2 lần.<br>3. Xác minh API payload/headers, thông báo role='status'/'alert' và bố cục hiển thị. |
| 7 | **Dữ liệu để kiểm thử** | role='MEMBER'; hydratedFromStorage=true; Attempt 1 timeout -> bấm Pay lại Attempt 2 -> 200 |
| 8 | **Kết quả mong đợi** | Header Idempotency-Key ở lần gửi thứ 2 trùng khớp 100% lần 1 (chống duplicate charge) và chỉ tạo নতুন key sau khi thanh toán thành công. Phiên khôi phục qua GET /api/auth/me trước khi nạp /profile, không bị nháy redirect sang /login. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu ProfilePage.jsx, MyRecipesPage.jsx, ProtectedRoute.jsx, api.js. |

### 88. UI-PROFILE-0088 — /profile [Tài khoản CHEF · Desktop 1280px] — Gia hạn retry sau timeout mạng giữ nguyên renewIdempotencyKey để chống trừ tiền 2 lần [UI-PROFILE-0088]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 88 |
| 2 | **ID/Mã kiểm thử** | UI-PROFILE-0088 |
| 3 | **Tên kiểm thử** | /profile [Tài khoản CHEF · Desktop 1280px] — Gia hạn retry sau timeout mạng giữ nguyên renewIdempotencyKey để chống trừ tiền 2 lần [UI-PROFILE-0088] |
| 4 | **Mô tả kiểm thử** | Kiểm thử trang hồ sơ cá nhân (/profile) trong ngữ cảnh Tài khoản CHEF · Desktop 1280px: Gia hạn retry sau timeout mạng giữ nguyên renewIdempotencyKey để chống trừ tiền 2 lần. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite dev/preview build qua API Gateway (:8080) hoặc MSW/axios mock cô lập; localStorage sạch trước mỗi case; cookie HttpOnly refresh token bật withCredentials: true; viewport chuẩn 1280x800 (và 360x800 cho responsive). |
| 6 | **Các bước thực hiện** | 1. Khởi tạo phiên (role='CHEF'; viewport=1280x800) và điều hướng tới /profile.<br>2. Thiết lập mock/dữ liệu (Attempt 1 timeout -> bấm Pay lại Attempt 2 -> 200) và thực hiện: Gia hạn retry sau timeout mạng giữ nguyên renewIdempotencyKey để chống trừ tiền 2 lần.<br>3. Xác minh API payload/headers, thông báo role='status'/'alert' và bố cục hiển thị. |
| 7 | **Dữ liệu để kiểm thử** | role='CHEF'; viewport=1280x800; Attempt 1 timeout -> bấm Pay lại Attempt 2 -> 200 |
| 8 | **Kết quả mong đợi** | Header Idempotency-Key ở lần gửi thứ 2 trùng khớp 100% lần 1 (chống duplicate charge) và chỉ tạo নতুন key sau khi thanh toán thành công. Hiển thị badge role 'CHEF'; UserMenu đồng bộ liên kết Chef Studio (/chef) cùng tên hồ sơ. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu ProfilePage.jsx, MyRecipesPage.jsx, ProtectedRoute.jsx, api.js. |

### 89. UI-PROFILE-0089 — /profile [Tài khoản ADMIN · Desktop 1280px] — Gia hạn retry sau timeout mạng giữ nguyên renewIdempotencyKey để chống trừ tiền 2 lần [UI-PROFILE-0089]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 89 |
| 2 | **ID/Mã kiểm thử** | UI-PROFILE-0089 |
| 3 | **Tên kiểm thử** | /profile [Tài khoản ADMIN · Desktop 1280px] — Gia hạn retry sau timeout mạng giữ nguyên renewIdempotencyKey để chống trừ tiền 2 lần [UI-PROFILE-0089] |
| 4 | **Mô tả kiểm thử** | Kiểm thử trang hồ sơ cá nhân (/profile) trong ngữ cảnh Tài khoản ADMIN · Desktop 1280px: Gia hạn retry sau timeout mạng giữ nguyên renewIdempotencyKey để chống trừ tiền 2 lần. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite dev/preview build qua API Gateway (:8080) hoặc MSW/axios mock cô lập; localStorage sạch trước mỗi case; cookie HttpOnly refresh token bật withCredentials: true; viewport chuẩn 1280x800 (và 360x800 cho responsive). |
| 6 | **Các bước thực hiện** | 1. Khởi tạo phiên (role='ADMIN'; viewport=1280x800) và điều hướng tới /profile.<br>2. Thiết lập mock/dữ liệu (Attempt 1 timeout -> bấm Pay lại Attempt 2 -> 200) và thực hiện: Gia hạn retry sau timeout mạng giữ nguyên renewIdempotencyKey để chống trừ tiền 2 lần.<br>3. Xác minh API payload/headers, thông báo role='status'/'alert' và bố cục hiển thị. |
| 7 | **Dữ liệu để kiểm thử** | role='ADMIN'; viewport=1280x800; Attempt 1 timeout -> bấm Pay lại Attempt 2 -> 200 |
| 8 | **Kết quả mong đợi** | Header Idempotency-Key ở lần gửi thứ 2 trùng khớp 100% lần 1 (chống duplicate charge) và chỉ tạo নতুন key sau khi thanh toán thành công. Hiển thị badge role 'ADMIN'; UserMenu giữ nguyên quyền truy cập Admin Dashboard (/admin). |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu ProfilePage.jsx, MyRecipesPage.jsx, ProtectedRoute.jsx, api.js. |

### 90. UI-PROFILE-0090 — /profile [Tài khoản MEMBER · Mobile 360x800] — Gia hạn retry sau timeout mạng giữ nguyên renewIdempotencyKey để chống trừ tiền 2 lần [UI-PROFILE-0090]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 90 |
| 2 | **ID/Mã kiểm thử** | UI-PROFILE-0090 |
| 3 | **Tên kiểm thử** | /profile [Tài khoản MEMBER · Mobile 360x800] — Gia hạn retry sau timeout mạng giữ nguyên renewIdempotencyKey để chống trừ tiền 2 lần [UI-PROFILE-0090] |
| 4 | **Mô tả kiểm thử** | Kiểm thử trang hồ sơ cá nhân (/profile) trong ngữ cảnh Tài khoản MEMBER · Mobile 360x800: Gia hạn retry sau timeout mạng giữ nguyên renewIdempotencyKey để chống trừ tiền 2 lần. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite dev/preview build qua API Gateway (:8080) hoặc MSW/axios mock cô lập; localStorage sạch trước mỗi case; cookie HttpOnly refresh token bật withCredentials: true; viewport chuẩn 1280x800 (và 360x800 cho responsive). |
| 6 | **Các bước thực hiện** | 1. Khởi tạo phiên (role='MEMBER'; viewport=360x800) và điều hướng tới /profile.<br>2. Thiết lập mock/dữ liệu (Attempt 1 timeout -> bấm Pay lại Attempt 2 -> 200) và thực hiện: Gia hạn retry sau timeout mạng giữ nguyên renewIdempotencyKey để chống trừ tiền 2 lần.<br>3. Xác minh API payload/headers, thông báo role='status'/'alert' và bố cục hiển thị. |
| 7 | **Dữ liệu để kiểm thử** | role='MEMBER'; viewport=360x800; Attempt 1 timeout -> bấm Pay lại Attempt 2 -> 200 |
| 8 | **Kết quả mong đợi** | Header Idempotency-Key ở lần gửi thứ 2 trùng khớp 100% lần 1 (chống duplicate charge) và chỉ tạo নতুন key sau khi thanh toán thành công. Bố cục thẻ hồ sơ, đổi mật khẩu và modal gia hạn xếp chồng 1 cột gọn trên 360x800, không tràn ngang. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu ProfilePage.jsx, MyRecipesPage.jsx, ProtectedRoute.jsx, api.js. |

### 91. UI-PROFILE-0091 — Studio cá nhân [/my-recipes · MEMBER (Desktop 1280px)] — Tải đồng thời my-recipes, my-tips và categories bằng Promise.all với guard loadRequestIdRef [UI-PROFILE-0091]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 91 |
| 2 | **ID/Mã kiểm thử** | UI-PROFILE-0091 |
| 3 | **Tên kiểm thử** | Studio cá nhân [/my-recipes · MEMBER (Desktop 1280px)] — Tải đồng thời my-recipes, my-tips và categories bằng Promise.all với guard loadRequestIdRef [UI-PROFILE-0091] |
| 4 | **Mô tả kiểm thử** | Kiểm thử trang quản lý nội dung cá nhân (/my-recipes · MEMBER (Desktop 1280px)): Tải đồng thời my-recipes, my-tips và categories bằng Promise.all với guard loadRequestIdRef. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite dev/preview build qua API Gateway (:8080) hoặc MSW/axios mock cô lập; localStorage sạch trước mỗi case; cookie HttpOnly refresh token bật withCredentials: true; viewport chuẩn 1280x800 (và 360x800 cho responsive). |
| 6 | **Các bước thực hiện** | 1. Mở ngữ cảnh route='/my-recipes'; role='MEMBER'; viewport=1280x800.<br>2. Thực hiện kịch bản: Tải đồng thời my-recipes, my-tips và categories bằng Promise.all với guard loadRequestIdRef (GET /recipes/my-recipes + /tips/my-tips + /categories).<br>3. Kiểm tra phân quyền route/API, modal state và danh sách hiển thị. |
| 7 | **Dữ liệu để kiểm thử** | context=(route='/my-recipes'; role='MEMBER'; viewport=1280x800); GET /recipes/my-recipes + /tips/my-tips + /categories |
| 8 | **Kết quả mong đợi** | Hiển thị đúng danh sách bài của chính user hiện tại (không lẫn bài user khác); unmount giữa chừng không gây setState leak. MEMBER thao tác hợp lệ trên /my-recipes (thuộc cả ContentCreators và TipCreators). |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu ProfilePage.jsx, MyRecipesPage.jsx, ProtectedRoute.jsx, api.js. |

### 92. UI-PROFILE-0092 — Studio cá nhân [/chef · CHEF (Resident Chef Studio)] — Tải đồng thời my-recipes, my-tips và categories bằng Promise.all với guard loadRequestIdRef [UI-PROFILE-0092]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 92 |
| 2 | **ID/Mã kiểm thử** | UI-PROFILE-0092 |
| 3 | **Tên kiểm thử** | Studio cá nhân [/chef · CHEF (Resident Chef Studio)] — Tải đồng thời my-recipes, my-tips và categories bằng Promise.all với guard loadRequestIdRef [UI-PROFILE-0092] |
| 4 | **Mô tả kiểm thử** | Kiểm thử trang quản lý nội dung cá nhân (/chef · CHEF (Resident Chef Studio)): Tải đồng thời my-recipes, my-tips và categories bằng Promise.all với guard loadRequestIdRef. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite dev/preview build qua API Gateway (:8080) hoặc MSW/axios mock cô lập; localStorage sạch trước mỗi case; cookie HttpOnly refresh token bật withCredentials: true; viewport chuẩn 1280x800 (và 360x800 cho responsive). |
| 6 | **Các bước thực hiện** | 1. Mở ngữ cảnh route='/chef'; role='CHEF'; viewport=1280x800.<br>2. Thực hiện kịch bản: Tải đồng thời my-recipes, my-tips và categories bằng Promise.all với guard loadRequestIdRef (GET /recipes/my-recipes + /tips/my-tips + /categories).<br>3. Kiểm tra phân quyền route/API, modal state và danh sách hiển thị. |
| 7 | **Dữ liệu để kiểm thử** | context=(route='/chef'; role='CHEF'; viewport=1280x800); GET /recipes/my-recipes + /tips/my-tips + /categories |
| 8 | **Kết quả mong đợi** | Hiển thị đúng danh sách bài của chính user hiện tại (không lẫn bài user khác); unmount giữa chừng không gây setState leak. ProtectedRoute cho phép CHEF truy cập /chef (requiredRole='CHEF,ADMIN') và gắn author là Resident Chef. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu ProfilePage.jsx, MyRecipesPage.jsx, ProtectedRoute.jsx, api.js. |

### 93. UI-PROFILE-0093 — Studio cá nhân [/my-recipes · ADMIN (Quản trị viên)] — Tải đồng thời my-recipes, my-tips và categories bằng Promise.all với guard loadRequestIdRef [UI-PROFILE-0093]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 93 |
| 2 | **ID/Mã kiểm thử** | UI-PROFILE-0093 |
| 3 | **Tên kiểm thử** | Studio cá nhân [/my-recipes · ADMIN (Quản trị viên)] — Tải đồng thời my-recipes, my-tips và categories bằng Promise.all với guard loadRequestIdRef [UI-PROFILE-0093] |
| 4 | **Mô tả kiểm thử** | Kiểm thử trang quản lý nội dung cá nhân (/my-recipes · ADMIN (Quản trị viên)): Tải đồng thời my-recipes, my-tips và categories bằng Promise.all với guard loadRequestIdRef. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite dev/preview build qua API Gateway (:8080) hoặc MSW/axios mock cô lập; localStorage sạch trước mỗi case; cookie HttpOnly refresh token bật withCredentials: true; viewport chuẩn 1280x800 (và 360x800 cho responsive). |
| 6 | **Các bước thực hiện** | 1. Mở ngữ cảnh route='/my-recipes'; role='ADMIN'; viewport=1280x800.<br>2. Thực hiện kịch bản: Tải đồng thời my-recipes, my-tips và categories bằng Promise.all với guard loadRequestIdRef (GET /recipes/my-recipes + /tips/my-tips + /categories).<br>3. Kiểm tra phân quyền route/API, modal state và danh sách hiển thị. |
| 7 | **Dữ liệu để kiểm thử** | context=(route='/my-recipes'; role='ADMIN'; viewport=1280x800); GET /recipes/my-recipes + /tips/my-tips + /categories |
| 8 | **Kết quả mong đợi** | Hiển thị đúng danh sách bài của chính user hiện tại (không lẫn bài user khác); unmount giữa chừng không gây setState leak. ADMIN có toàn quyền trên cả tab Recipes lẫn Tips (thuộc cả ContentCreators và TipCreators). |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu ProfilePage.jsx, MyRecipesPage.jsx, ProtectedRoute.jsx, api.js. |

### 94. UI-PROFILE-0094 — Studio cá nhân [/my-recipes · MEMBER (Mobile 360x800)] — Tải đồng thời my-recipes, my-tips và categories bằng Promise.all với guard loadRequestIdRef [UI-PROFILE-0094]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 94 |
| 2 | **ID/Mã kiểm thử** | UI-PROFILE-0094 |
| 3 | **Tên kiểm thử** | Studio cá nhân [/my-recipes · MEMBER (Mobile 360x800)] — Tải đồng thời my-recipes, my-tips và categories bằng Promise.all với guard loadRequestIdRef [UI-PROFILE-0094] |
| 4 | **Mô tả kiểm thử** | Kiểm thử trang quản lý nội dung cá nhân (/my-recipes · MEMBER (Mobile 360x800)): Tải đồng thời my-recipes, my-tips và categories bằng Promise.all với guard loadRequestIdRef. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite dev/preview build qua API Gateway (:8080) hoặc MSW/axios mock cô lập; localStorage sạch trước mỗi case; cookie HttpOnly refresh token bật withCredentials: true; viewport chuẩn 1280x800 (và 360x800 cho responsive). |
| 6 | **Các bước thực hiện** | 1. Mở ngữ cảnh route='/my-recipes'; role='MEMBER'; viewport=360x800.<br>2. Thực hiện kịch bản: Tải đồng thời my-recipes, my-tips và categories bằng Promise.all với guard loadRequestIdRef (GET /recipes/my-recipes + /tips/my-tips + /categories).<br>3. Kiểm tra phân quyền route/API, modal state và danh sách hiển thị. |
| 7 | **Dữ liệu để kiểm thử** | context=(route='/my-recipes'; role='MEMBER'; viewport=360x800); GET /recipes/my-recipes + /tips/my-tips + /categories |
| 8 | **Kết quả mong đợi** | Hiển thị đúng danh sách bài của chính user hiện tại (không lẫn bài user khác); unmount giữa chừng không gây setState leak. Trên Mobile 360x800, thanh chuyển tab Recipes/Tips, danh sách thẻ và modal cuộn dọc mượt, không tràn ngang. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu ProfilePage.jsx, MyRecipesPage.jsx, ProtectedRoute.jsx, api.js. |

### 95. UI-PROFILE-0095 — Studio cá nhân [/my-recipes & /chef · Kiểm chứng Phân quyền & Silent Refresh 401] — Tải đồng thời my-recipes, my-tips và categories bằng Promise.all với guard loadRequestIdRef [UI-PROFILE-0095]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 95 |
| 2 | **ID/Mã kiểm thử** | UI-PROFILE-0095 |
| 3 | **Tên kiểm thử** | Studio cá nhân [/my-recipes & /chef · Kiểm chứng Phân quyền & Silent Refresh 401] — Tải đồng thời my-recipes, my-tips và categories bằng Promise.all với guard loadRequestIdRef [UI-PROFILE-0095] |
| 4 | **Mô tả kiểm thử** | Kiểm thử trang quản lý nội dung cá nhân (/my-recipes & /chef · Kiểm chứng Phân quyền & Silent Refresh 401): Tải đồng thời my-recipes, my-tips và categories bằng Promise.all với guard loadRequestIdRef. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite dev/preview build qua API Gateway (:8080) hoặc MSW/axios mock cô lập; localStorage sạch trước mỗi case; cookie HttpOnly refresh token bật withCredentials: true; viewport chuẩn 1280x800 (và 360x800 cho responsive). |
| 6 | **Các bước thực hiện** | 1. Mở ngữ cảnh route='/my-recipes\|/chef'; roleGuard & 401-refresh.<br>2. Thực hiện kịch bản: Tải đồng thời my-recipes, my-tips và categories bằng Promise.all với guard loadRequestIdRef (GET /recipes/my-recipes + /tips/my-tips + /categories).<br>3. Kiểm tra phân quyền route/API, modal state và danh sách hiển thị. |
| 7 | **Dữ liệu để kiểm thử** | context=(route='/my-recipes\|/chef'; roleGuard & 401-refresh); GET /recipes/my-recipes + /tips/my-tips + /categories |
| 8 | **Kết quả mong đợi** | Nếu MEMBER cố mở /chef thì bị ProtectedRoute chặn ngay ở ForbiddenPage (403); còn trên /my-recipes khi JWT hết hạn 401 ở bước 'Tải đồng thời my-recipes, my-tips và categories bằng Promise.all với guard loadRequestIdRef', interceptor tự gọi /auth/refresh-token 1 lần rồi hoàn tất đúng hành vi: Hiển thị đúng danh sách bài của chính user hiện tại (không lẫn bài user khác); unmount giữa chừng không gây setState leak. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu ProfilePage.jsx, MyRecipesPage.jsx, ProtectedRoute.jsx, api.js. |

### 96. UI-PROFILE-0096 — Studio cá nhân [/my-recipes · MEMBER (Desktop 1280px)] — Trạng thái rỗng khi tài khoản chưa đăng công thức hoặc mẹo nào [UI-PROFILE-0096]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 96 |
| 2 | **ID/Mã kiểm thử** | UI-PROFILE-0096 |
| 3 | **Tên kiểm thử** | Studio cá nhân [/my-recipes · MEMBER (Desktop 1280px)] — Trạng thái rỗng khi tài khoản chưa đăng công thức hoặc mẹo nào [UI-PROFILE-0096] |
| 4 | **Mô tả kiểm thử** | Kiểm thử trang quản lý nội dung cá nhân (/my-recipes · MEMBER (Desktop 1280px)): Trạng thái rỗng khi tài khoản chưa đăng công thức hoặc mẹo nào. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite dev/preview build qua API Gateway (:8080) hoặc MSW/axios mock cô lập; localStorage sạch trước mỗi case; cookie HttpOnly refresh token bật withCredentials: true; viewport chuẩn 1280x800 (và 360x800 cho responsive). |
| 6 | **Các bước thực hiện** | 1. Mở ngữ cảnh route='/my-recipes'; role='MEMBER'; viewport=1280x800.<br>2. Thực hiện kịch bản: Trạng thái rỗng khi tài khoản chưa đăng công thức hoặc mẹo nào (my-recipes=[], my-tips=[]).<br>3. Kiểm tra phân quyền route/API, modal state và danh sách hiển thị. |
| 7 | **Dữ liệu để kiểm thử** | context=(route='/my-recipes'; role='MEMBER'; viewport=1280x800); my-recipes=[], my-tips=[] |
| 8 | **Kết quả mong đợi** | Hiển thị Empty State rõ ràng trên cả tab Recipes và Tips kèm nút CTA mở modal tạo mới. MEMBER thao tác hợp lệ trên /my-recipes (thuộc cả ContentCreators và TipCreators). |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu ProfilePage.jsx, MyRecipesPage.jsx, ProtectedRoute.jsx, api.js. |

### 97. UI-PROFILE-0097 — Studio cá nhân [/chef · CHEF (Resident Chef Studio)] — Trạng thái rỗng khi tài khoản chưa đăng công thức hoặc mẹo nào [UI-PROFILE-0097]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 97 |
| 2 | **ID/Mã kiểm thử** | UI-PROFILE-0097 |
| 3 | **Tên kiểm thử** | Studio cá nhân [/chef · CHEF (Resident Chef Studio)] — Trạng thái rỗng khi tài khoản chưa đăng công thức hoặc mẹo nào [UI-PROFILE-0097] |
| 4 | **Mô tả kiểm thử** | Kiểm thử trang quản lý nội dung cá nhân (/chef · CHEF (Resident Chef Studio)): Trạng thái rỗng khi tài khoản chưa đăng công thức hoặc mẹo nào. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite dev/preview build qua API Gateway (:8080) hoặc MSW/axios mock cô lập; localStorage sạch trước mỗi case; cookie HttpOnly refresh token bật withCredentials: true; viewport chuẩn 1280x800 (và 360x800 cho responsive). |
| 6 | **Các bước thực hiện** | 1. Mở ngữ cảnh route='/chef'; role='CHEF'; viewport=1280x800.<br>2. Thực hiện kịch bản: Trạng thái rỗng khi tài khoản chưa đăng công thức hoặc mẹo nào (my-recipes=[], my-tips=[]).<br>3. Kiểm tra phân quyền route/API, modal state và danh sách hiển thị. |
| 7 | **Dữ liệu để kiểm thử** | context=(route='/chef'; role='CHEF'; viewport=1280x800); my-recipes=[], my-tips=[] |
| 8 | **Kết quả mong đợi** | Hiển thị Empty State rõ ràng trên cả tab Recipes và Tips kèm nút CTA mở modal tạo mới. ProtectedRoute cho phép CHEF truy cập /chef (requiredRole='CHEF,ADMIN') và gắn author là Resident Chef. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu ProfilePage.jsx, MyRecipesPage.jsx, ProtectedRoute.jsx, api.js. |

### 98. UI-PROFILE-0098 — Studio cá nhân [/my-recipes · ADMIN (Quản trị viên)] — Trạng thái rỗng khi tài khoản chưa đăng công thức hoặc mẹo nào [UI-PROFILE-0098]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 98 |
| 2 | **ID/Mã kiểm thử** | UI-PROFILE-0098 |
| 3 | **Tên kiểm thử** | Studio cá nhân [/my-recipes · ADMIN (Quản trị viên)] — Trạng thái rỗng khi tài khoản chưa đăng công thức hoặc mẹo nào [UI-PROFILE-0098] |
| 4 | **Mô tả kiểm thử** | Kiểm thử trang quản lý nội dung cá nhân (/my-recipes · ADMIN (Quản trị viên)): Trạng thái rỗng khi tài khoản chưa đăng công thức hoặc mẹo nào. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite dev/preview build qua API Gateway (:8080) hoặc MSW/axios mock cô lập; localStorage sạch trước mỗi case; cookie HttpOnly refresh token bật withCredentials: true; viewport chuẩn 1280x800 (và 360x800 cho responsive). |
| 6 | **Các bước thực hiện** | 1. Mở ngữ cảnh route='/my-recipes'; role='ADMIN'; viewport=1280x800.<br>2. Thực hiện kịch bản: Trạng thái rỗng khi tài khoản chưa đăng công thức hoặc mẹo nào (my-recipes=[], my-tips=[]).<br>3. Kiểm tra phân quyền route/API, modal state và danh sách hiển thị. |
| 7 | **Dữ liệu để kiểm thử** | context=(route='/my-recipes'; role='ADMIN'; viewport=1280x800); my-recipes=[], my-tips=[] |
| 8 | **Kết quả mong đợi** | Hiển thị Empty State rõ ràng trên cả tab Recipes và Tips kèm nút CTA mở modal tạo mới. ADMIN có toàn quyền trên cả tab Recipes lẫn Tips (thuộc cả ContentCreators và TipCreators). |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu ProfilePage.jsx, MyRecipesPage.jsx, ProtectedRoute.jsx, api.js. |

### 99. UI-PROFILE-0099 — Studio cá nhân [/my-recipes · MEMBER (Mobile 360x800)] — Trạng thái rỗng khi tài khoản chưa đăng công thức hoặc mẹo nào [UI-PROFILE-0099]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 99 |
| 2 | **ID/Mã kiểm thử** | UI-PROFILE-0099 |
| 3 | **Tên kiểm thử** | Studio cá nhân [/my-recipes · MEMBER (Mobile 360x800)] — Trạng thái rỗng khi tài khoản chưa đăng công thức hoặc mẹo nào [UI-PROFILE-0099] |
| 4 | **Mô tả kiểm thử** | Kiểm thử trang quản lý nội dung cá nhân (/my-recipes · MEMBER (Mobile 360x800)): Trạng thái rỗng khi tài khoản chưa đăng công thức hoặc mẹo nào. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite dev/preview build qua API Gateway (:8080) hoặc MSW/axios mock cô lập; localStorage sạch trước mỗi case; cookie HttpOnly refresh token bật withCredentials: true; viewport chuẩn 1280x800 (và 360x800 cho responsive). |
| 6 | **Các bước thực hiện** | 1. Mở ngữ cảnh route='/my-recipes'; role='MEMBER'; viewport=360x800.<br>2. Thực hiện kịch bản: Trạng thái rỗng khi tài khoản chưa đăng công thức hoặc mẹo nào (my-recipes=[], my-tips=[]).<br>3. Kiểm tra phân quyền route/API, modal state và danh sách hiển thị. |
| 7 | **Dữ liệu để kiểm thử** | context=(route='/my-recipes'; role='MEMBER'; viewport=360x800); my-recipes=[], my-tips=[] |
| 8 | **Kết quả mong đợi** | Hiển thị Empty State rõ ràng trên cả tab Recipes và Tips kèm nút CTA mở modal tạo mới. Trên Mobile 360x800, thanh chuyển tab Recipes/Tips, danh sách thẻ và modal cuộn dọc mượt, không tràn ngang. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu ProfilePage.jsx, MyRecipesPage.jsx, ProtectedRoute.jsx, api.js. |

### 100. UI-PROFILE-0100 — Studio cá nhân [/my-recipes & /chef · Kiểm chứng Phân quyền & Silent Refresh 401] — Trạng thái rỗng khi tài khoản chưa đăng công thức hoặc mẹo nào [UI-PROFILE-0100]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 100 |
| 2 | **ID/Mã kiểm thử** | UI-PROFILE-0100 |
| 3 | **Tên kiểm thử** | Studio cá nhân [/my-recipes & /chef · Kiểm chứng Phân quyền & Silent Refresh 401] — Trạng thái rỗng khi tài khoản chưa đăng công thức hoặc mẹo nào [UI-PROFILE-0100] |
| 4 | **Mô tả kiểm thử** | Kiểm thử trang quản lý nội dung cá nhân (/my-recipes & /chef · Kiểm chứng Phân quyền & Silent Refresh 401): Trạng thái rỗng khi tài khoản chưa đăng công thức hoặc mẹo nào. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite dev/preview build qua API Gateway (:8080) hoặc MSW/axios mock cô lập; localStorage sạch trước mỗi case; cookie HttpOnly refresh token bật withCredentials: true; viewport chuẩn 1280x800 (và 360x800 cho responsive). |
| 6 | **Các bước thực hiện** | 1. Mở ngữ cảnh route='/my-recipes\|/chef'; roleGuard & 401-refresh.<br>2. Thực hiện kịch bản: Trạng thái rỗng khi tài khoản chưa đăng công thức hoặc mẹo nào (my-recipes=[], my-tips=[]).<br>3. Kiểm tra phân quyền route/API, modal state và danh sách hiển thị. |
| 7 | **Dữ liệu để kiểm thử** | context=(route='/my-recipes\|/chef'; roleGuard & 401-refresh); my-recipes=[], my-tips=[] |
| 8 | **Kết quả mong đợi** | Nếu MEMBER cố mở /chef thì bị ProtectedRoute chặn ngay ở ForbiddenPage (403); còn trên /my-recipes khi JWT hết hạn 401 ở bước 'Trạng thái rỗng khi tài khoản chưa đăng công thức hoặc mẹo nào', interceptor tự gọi /auth/refresh-token 1 lần rồi hoàn tất đúng hành vi: Hiển thị Empty State rõ ràng trên cả tab Recipes và Tips kèm nút CTA mở modal tạo mới. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu ProfilePage.jsx, MyRecipesPage.jsx, ProtectedRoute.jsx, api.js. |

### 101. UI-PROFILE-0101 — Studio cá nhân [/my-recipes · MEMBER (Desktop 1280px)] — Lỗi 1 trong 3 API trong Promise.all hiển thị thông báo lỗi và nút Retry [UI-PROFILE-0101]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 101 |
| 2 | **ID/Mã kiểm thử** | UI-PROFILE-0101 |
| 3 | **Tên kiểm thử** | Studio cá nhân [/my-recipes · MEMBER (Desktop 1280px)] — Lỗi 1 trong 3 API trong Promise.all hiển thị thông báo lỗi và nút Retry [UI-PROFILE-0101] |
| 4 | **Mô tả kiểm thử** | Kiểm thử trang quản lý nội dung cá nhân (/my-recipes · MEMBER (Desktop 1280px)): Lỗi 1 trong 3 API trong Promise.all hiển thị thông báo lỗi và nút Retry. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite dev/preview build qua API Gateway (:8080) hoặc MSW/axios mock cô lập; localStorage sạch trước mỗi case; cookie HttpOnly refresh token bật withCredentials: true; viewport chuẩn 1280x800 (và 360x800 cho responsive). |
| 6 | **Các bước thực hiện** | 1. Mở ngữ cảnh route='/my-recipes'; role='MEMBER'; viewport=1280x800.<br>2. Thực hiện kịch bản: Lỗi 1 trong 3 API trong Promise.all hiển thị thông báo lỗi và nút Retry (GET /tips/my-tips -> 500).<br>3. Kiểm tra phân quyền route/API, modal state và danh sách hiển thị. |
| 7 | **Dữ liệu để kiểm thử** | context=(route='/my-recipes'; role='MEMBER'; viewport=1280x800); GET /tips/my-tips -> 500 |
| 8 | **Kết quả mong đợi** | Hiện 'Could not load your recipes and tips. Check your connection and try again.' kèm nút Retry tải lại thành công. MEMBER thao tác hợp lệ trên /my-recipes (thuộc cả ContentCreators và TipCreators). |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu ProfilePage.jsx, MyRecipesPage.jsx, ProtectedRoute.jsx, api.js. |

### 102. UI-PROFILE-0102 — Studio cá nhân [/chef · CHEF (Resident Chef Studio)] — Lỗi 1 trong 3 API trong Promise.all hiển thị thông báo lỗi và nút Retry [UI-PROFILE-0102]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 102 |
| 2 | **ID/Mã kiểm thử** | UI-PROFILE-0102 |
| 3 | **Tên kiểm thử** | Studio cá nhân [/chef · CHEF (Resident Chef Studio)] — Lỗi 1 trong 3 API trong Promise.all hiển thị thông báo lỗi và nút Retry [UI-PROFILE-0102] |
| 4 | **Mô tả kiểm thử** | Kiểm thử trang quản lý nội dung cá nhân (/chef · CHEF (Resident Chef Studio)): Lỗi 1 trong 3 API trong Promise.all hiển thị thông báo lỗi và nút Retry. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite dev/preview build qua API Gateway (:8080) hoặc MSW/axios mock cô lập; localStorage sạch trước mỗi case; cookie HttpOnly refresh token bật withCredentials: true; viewport chuẩn 1280x800 (và 360x800 cho responsive). |
| 6 | **Các bước thực hiện** | 1. Mở ngữ cảnh route='/chef'; role='CHEF'; viewport=1280x800.<br>2. Thực hiện kịch bản: Lỗi 1 trong 3 API trong Promise.all hiển thị thông báo lỗi và nút Retry (GET /tips/my-tips -> 500).<br>3. Kiểm tra phân quyền route/API, modal state và danh sách hiển thị. |
| 7 | **Dữ liệu để kiểm thử** | context=(route='/chef'; role='CHEF'; viewport=1280x800); GET /tips/my-tips -> 500 |
| 8 | **Kết quả mong đợi** | Hiện 'Could not load your recipes and tips. Check your connection and try again.' kèm nút Retry tải lại thành công. ProtectedRoute cho phép CHEF truy cập /chef (requiredRole='CHEF,ADMIN') và gắn author là Resident Chef. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu ProfilePage.jsx, MyRecipesPage.jsx, ProtectedRoute.jsx, api.js. |

### 103. UI-PROFILE-0103 — Studio cá nhân [/my-recipes · ADMIN (Quản trị viên)] — Lỗi 1 trong 3 API trong Promise.all hiển thị thông báo lỗi và nút Retry [UI-PROFILE-0103]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 103 |
| 2 | **ID/Mã kiểm thử** | UI-PROFILE-0103 |
| 3 | **Tên kiểm thử** | Studio cá nhân [/my-recipes · ADMIN (Quản trị viên)] — Lỗi 1 trong 3 API trong Promise.all hiển thị thông báo lỗi và nút Retry [UI-PROFILE-0103] |
| 4 | **Mô tả kiểm thử** | Kiểm thử trang quản lý nội dung cá nhân (/my-recipes · ADMIN (Quản trị viên)): Lỗi 1 trong 3 API trong Promise.all hiển thị thông báo lỗi và nút Retry. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite dev/preview build qua API Gateway (:8080) hoặc MSW/axios mock cô lập; localStorage sạch trước mỗi case; cookie HttpOnly refresh token bật withCredentials: true; viewport chuẩn 1280x800 (và 360x800 cho responsive). |
| 6 | **Các bước thực hiện** | 1. Mở ngữ cảnh route='/my-recipes'; role='ADMIN'; viewport=1280x800.<br>2. Thực hiện kịch bản: Lỗi 1 trong 3 API trong Promise.all hiển thị thông báo lỗi và nút Retry (GET /tips/my-tips -> 500).<br>3. Kiểm tra phân quyền route/API, modal state và danh sách hiển thị. |
| 7 | **Dữ liệu để kiểm thử** | context=(route='/my-recipes'; role='ADMIN'; viewport=1280x800); GET /tips/my-tips -> 500 |
| 8 | **Kết quả mong đợi** | Hiện 'Could not load your recipes and tips. Check your connection and try again.' kèm nút Retry tải lại thành công. ADMIN có toàn quyền trên cả tab Recipes lẫn Tips (thuộc cả ContentCreators và TipCreators). |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu ProfilePage.jsx, MyRecipesPage.jsx, ProtectedRoute.jsx, api.js. |

### 104. UI-PROFILE-0104 — Studio cá nhân [/my-recipes · MEMBER (Mobile 360x800)] — Lỗi 1 trong 3 API trong Promise.all hiển thị thông báo lỗi và nút Retry [UI-PROFILE-0104]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 104 |
| 2 | **ID/Mã kiểm thử** | UI-PROFILE-0104 |
| 3 | **Tên kiểm thử** | Studio cá nhân [/my-recipes · MEMBER (Mobile 360x800)] — Lỗi 1 trong 3 API trong Promise.all hiển thị thông báo lỗi và nút Retry [UI-PROFILE-0104] |
| 4 | **Mô tả kiểm thử** | Kiểm thử trang quản lý nội dung cá nhân (/my-recipes · MEMBER (Mobile 360x800)): Lỗi 1 trong 3 API trong Promise.all hiển thị thông báo lỗi và nút Retry. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite dev/preview build qua API Gateway (:8080) hoặc MSW/axios mock cô lập; localStorage sạch trước mỗi case; cookie HttpOnly refresh token bật withCredentials: true; viewport chuẩn 1280x800 (và 360x800 cho responsive). |
| 6 | **Các bước thực hiện** | 1. Mở ngữ cảnh route='/my-recipes'; role='MEMBER'; viewport=360x800.<br>2. Thực hiện kịch bản: Lỗi 1 trong 3 API trong Promise.all hiển thị thông báo lỗi và nút Retry (GET /tips/my-tips -> 500).<br>3. Kiểm tra phân quyền route/API, modal state và danh sách hiển thị. |
| 7 | **Dữ liệu để kiểm thử** | context=(route='/my-recipes'; role='MEMBER'; viewport=360x800); GET /tips/my-tips -> 500 |
| 8 | **Kết quả mong đợi** | Hiện 'Could not load your recipes and tips. Check your connection and try again.' kèm nút Retry tải lại thành công. Trên Mobile 360x800, thanh chuyển tab Recipes/Tips, danh sách thẻ và modal cuộn dọc mượt, không tràn ngang. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu ProfilePage.jsx, MyRecipesPage.jsx, ProtectedRoute.jsx, api.js. |

### 105. UI-PROFILE-0105 — Studio cá nhân [/my-recipes & /chef · Kiểm chứng Phân quyền & Silent Refresh 401] — Lỗi 1 trong 3 API trong Promise.all hiển thị thông báo lỗi và nút Retry [UI-PROFILE-0105]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 105 |
| 2 | **ID/Mã kiểm thử** | UI-PROFILE-0105 |
| 3 | **Tên kiểm thử** | Studio cá nhân [/my-recipes & /chef · Kiểm chứng Phân quyền & Silent Refresh 401] — Lỗi 1 trong 3 API trong Promise.all hiển thị thông báo lỗi và nút Retry [UI-PROFILE-0105] |
| 4 | **Mô tả kiểm thử** | Kiểm thử trang quản lý nội dung cá nhân (/my-recipes & /chef · Kiểm chứng Phân quyền & Silent Refresh 401): Lỗi 1 trong 3 API trong Promise.all hiển thị thông báo lỗi và nút Retry. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite dev/preview build qua API Gateway (:8080) hoặc MSW/axios mock cô lập; localStorage sạch trước mỗi case; cookie HttpOnly refresh token bật withCredentials: true; viewport chuẩn 1280x800 (và 360x800 cho responsive). |
| 6 | **Các bước thực hiện** | 1. Mở ngữ cảnh route='/my-recipes\|/chef'; roleGuard & 401-refresh.<br>2. Thực hiện kịch bản: Lỗi 1 trong 3 API trong Promise.all hiển thị thông báo lỗi và nút Retry (GET /tips/my-tips -> 500).<br>3. Kiểm tra phân quyền route/API, modal state và danh sách hiển thị. |
| 7 | **Dữ liệu để kiểm thử** | context=(route='/my-recipes\|/chef'; roleGuard & 401-refresh); GET /tips/my-tips -> 500 |
| 8 | **Kết quả mong đợi** | Nếu MEMBER cố mở /chef thì bị ProtectedRoute chặn ngay ở ForbiddenPage (403); còn trên /my-recipes khi JWT hết hạn 401 ở bước 'Lỗi 1 trong 3 API trong Promise.all hiển thị thông báo lỗi và nút Retry', interceptor tự gọi /auth/refresh-token 1 lần rồi hoàn tất đúng hành vi: Hiện 'Could not load your recipes and tips. Check your connection and try again.' kèm nút Retry tải lại thành công. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu ProfilePage.jsx, MyRecipesPage.jsx, ProtectedRoute.jsx, api.js. |

### 106. UI-PROFILE-0106 — Studio cá nhân [/my-recipes · MEMBER (Desktop 1280px)] — Tạo công thức mới (POST /api/recipes) kèm tiêu đề, danh mục, nguyên liệu, cách làm [UI-PROFILE-0106]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 106 |
| 2 | **ID/Mã kiểm thử** | UI-PROFILE-0106 |
| 3 | **Tên kiểm thử** | Studio cá nhân [/my-recipes · MEMBER (Desktop 1280px)] — Tạo công thức mới (POST /api/recipes) kèm tiêu đề, danh mục, nguyên liệu, cách làm [UI-PROFILE-0106] |
| 4 | **Mô tả kiểm thử** | Kiểm thử trang quản lý nội dung cá nhân (/my-recipes · MEMBER (Desktop 1280px)): Tạo công thức mới (POST /api/recipes) kèm tiêu đề, danh mục, nguyên liệu, cách làm. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite dev/preview build qua API Gateway (:8080) hoặc MSW/axios mock cô lập; localStorage sạch trước mỗi case; cookie HttpOnly refresh token bật withCredentials: true; viewport chuẩn 1280x800 (và 360x800 cho responsive). |
| 6 | **Các bước thực hiện** | 1. Mở ngữ cảnh route='/my-recipes'; role='MEMBER'; viewport=1280x800.<br>2. Thực hiện kịch bản: Tạo công thức mới (POST /api/recipes) kèm tiêu đề, danh mục, nguyên liệu, cách làm (modalMode='create', activeTab='recipes').<br>3. Kiểm tra phân quyền route/API, modal state và danh sách hiển thị. |
| 7 | **Dữ liệu để kiểm thử** | context=(route='/my-recipes'; role='MEMBER'; viewport=1280x800); modalMode='create', activeTab='recipes' |
| 8 | **Kết quả mong đợi** | Gửi POST /api/recipes -> 201; đóng modal và tải lại danh sách hiển thị ngay công thức vừa tạo. MEMBER thao tác hợp lệ trên /my-recipes (thuộc cả ContentCreators và TipCreators). |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu ProfilePage.jsx, MyRecipesPage.jsx, ProtectedRoute.jsx, api.js. |

### 107. UI-PROFILE-0107 — Studio cá nhân [/chef · CHEF (Resident Chef Studio)] — Tạo công thức mới (POST /api/recipes) kèm tiêu đề, danh mục, nguyên liệu, cách làm [UI-PROFILE-0107]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 107 |
| 2 | **ID/Mã kiểm thử** | UI-PROFILE-0107 |
| 3 | **Tên kiểm thử** | Studio cá nhân [/chef · CHEF (Resident Chef Studio)] — Tạo công thức mới (POST /api/recipes) kèm tiêu đề, danh mục, nguyên liệu, cách làm [UI-PROFILE-0107] |
| 4 | **Mô tả kiểm thử** | Kiểm thử trang quản lý nội dung cá nhân (/chef · CHEF (Resident Chef Studio)): Tạo công thức mới (POST /api/recipes) kèm tiêu đề, danh mục, nguyên liệu, cách làm. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite dev/preview build qua API Gateway (:8080) hoặc MSW/axios mock cô lập; localStorage sạch trước mỗi case; cookie HttpOnly refresh token bật withCredentials: true; viewport chuẩn 1280x800 (và 360x800 cho responsive). |
| 6 | **Các bước thực hiện** | 1. Mở ngữ cảnh route='/chef'; role='CHEF'; viewport=1280x800.<br>2. Thực hiện kịch bản: Tạo công thức mới (POST /api/recipes) kèm tiêu đề, danh mục, nguyên liệu, cách làm (modalMode='create', activeTab='recipes').<br>3. Kiểm tra phân quyền route/API, modal state và danh sách hiển thị. |
| 7 | **Dữ liệu để kiểm thử** | context=(route='/chef'; role='CHEF'; viewport=1280x800); modalMode='create', activeTab='recipes' |
| 8 | **Kết quả mong đợi** | Gửi POST /api/recipes -> 201; đóng modal và tải lại danh sách hiển thị ngay công thức vừa tạo. ProtectedRoute cho phép CHEF truy cập /chef (requiredRole='CHEF,ADMIN') và gắn author là Resident Chef. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu ProfilePage.jsx, MyRecipesPage.jsx, ProtectedRoute.jsx, api.js. |

### 108. UI-PROFILE-0108 — Studio cá nhân [/my-recipes · ADMIN (Quản trị viên)] — Tạo công thức mới (POST /api/recipes) kèm tiêu đề, danh mục, nguyên liệu, cách làm [UI-PROFILE-0108]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 108 |
| 2 | **ID/Mã kiểm thử** | UI-PROFILE-0108 |
| 3 | **Tên kiểm thử** | Studio cá nhân [/my-recipes · ADMIN (Quản trị viên)] — Tạo công thức mới (POST /api/recipes) kèm tiêu đề, danh mục, nguyên liệu, cách làm [UI-PROFILE-0108] |
| 4 | **Mô tả kiểm thử** | Kiểm thử trang quản lý nội dung cá nhân (/my-recipes · ADMIN (Quản trị viên)): Tạo công thức mới (POST /api/recipes) kèm tiêu đề, danh mục, nguyên liệu, cách làm. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite dev/preview build qua API Gateway (:8080) hoặc MSW/axios mock cô lập; localStorage sạch trước mỗi case; cookie HttpOnly refresh token bật withCredentials: true; viewport chuẩn 1280x800 (và 360x800 cho responsive). |
| 6 | **Các bước thực hiện** | 1. Mở ngữ cảnh route='/my-recipes'; role='ADMIN'; viewport=1280x800.<br>2. Thực hiện kịch bản: Tạo công thức mới (POST /api/recipes) kèm tiêu đề, danh mục, nguyên liệu, cách làm (modalMode='create', activeTab='recipes').<br>3. Kiểm tra phân quyền route/API, modal state và danh sách hiển thị. |
| 7 | **Dữ liệu để kiểm thử** | context=(route='/my-recipes'; role='ADMIN'; viewport=1280x800); modalMode='create', activeTab='recipes' |
| 8 | **Kết quả mong đợi** | Gửi POST /api/recipes -> 201; đóng modal và tải lại danh sách hiển thị ngay công thức vừa tạo. ADMIN có toàn quyền trên cả tab Recipes lẫn Tips (thuộc cả ContentCreators và TipCreators). |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu ProfilePage.jsx, MyRecipesPage.jsx, ProtectedRoute.jsx, api.js. |

### 109. UI-PROFILE-0109 — Studio cá nhân [/my-recipes · MEMBER (Mobile 360x800)] — Tạo công thức mới (POST /api/recipes) kèm tiêu đề, danh mục, nguyên liệu, cách làm [UI-PROFILE-0109]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 109 |
| 2 | **ID/Mã kiểm thử** | UI-PROFILE-0109 |
| 3 | **Tên kiểm thử** | Studio cá nhân [/my-recipes · MEMBER (Mobile 360x800)] — Tạo công thức mới (POST /api/recipes) kèm tiêu đề, danh mục, nguyên liệu, cách làm [UI-PROFILE-0109] |
| 4 | **Mô tả kiểm thử** | Kiểm thử trang quản lý nội dung cá nhân (/my-recipes · MEMBER (Mobile 360x800)): Tạo công thức mới (POST /api/recipes) kèm tiêu đề, danh mục, nguyên liệu, cách làm. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite dev/preview build qua API Gateway (:8080) hoặc MSW/axios mock cô lập; localStorage sạch trước mỗi case; cookie HttpOnly refresh token bật withCredentials: true; viewport chuẩn 1280x800 (và 360x800 cho responsive). |
| 6 | **Các bước thực hiện** | 1. Mở ngữ cảnh route='/my-recipes'; role='MEMBER'; viewport=360x800.<br>2. Thực hiện kịch bản: Tạo công thức mới (POST /api/recipes) kèm tiêu đề, danh mục, nguyên liệu, cách làm (modalMode='create', activeTab='recipes').<br>3. Kiểm tra phân quyền route/API, modal state và danh sách hiển thị. |
| 7 | **Dữ liệu để kiểm thử** | context=(route='/my-recipes'; role='MEMBER'; viewport=360x800); modalMode='create', activeTab='recipes' |
| 8 | **Kết quả mong đợi** | Gửi POST /api/recipes -> 201; đóng modal và tải lại danh sách hiển thị ngay công thức vừa tạo. Trên Mobile 360x800, thanh chuyển tab Recipes/Tips, danh sách thẻ và modal cuộn dọc mượt, không tràn ngang. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu ProfilePage.jsx, MyRecipesPage.jsx, ProtectedRoute.jsx, api.js. |

### 110. UI-PROFILE-0110 — Studio cá nhân [/my-recipes & /chef · Kiểm chứng Phân quyền & Silent Refresh 401] — Tạo công thức mới (POST /api/recipes) kèm tiêu đề, danh mục, nguyên liệu, cách làm [UI-PROFILE-0110]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 110 |
| 2 | **ID/Mã kiểm thử** | UI-PROFILE-0110 |
| 3 | **Tên kiểm thử** | Studio cá nhân [/my-recipes & /chef · Kiểm chứng Phân quyền & Silent Refresh 401] — Tạo công thức mới (POST /api/recipes) kèm tiêu đề, danh mục, nguyên liệu, cách làm [UI-PROFILE-0110] |
| 4 | **Mô tả kiểm thử** | Kiểm thử trang quản lý nội dung cá nhân (/my-recipes & /chef · Kiểm chứng Phân quyền & Silent Refresh 401): Tạo công thức mới (POST /api/recipes) kèm tiêu đề, danh mục, nguyên liệu, cách làm. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite dev/preview build qua API Gateway (:8080) hoặc MSW/axios mock cô lập; localStorage sạch trước mỗi case; cookie HttpOnly refresh token bật withCredentials: true; viewport chuẩn 1280x800 (và 360x800 cho responsive). |
| 6 | **Các bước thực hiện** | 1. Mở ngữ cảnh route='/my-recipes\|/chef'; roleGuard & 401-refresh.<br>2. Thực hiện kịch bản: Tạo công thức mới (POST /api/recipes) kèm tiêu đề, danh mục, nguyên liệu, cách làm (modalMode='create', activeTab='recipes').<br>3. Kiểm tra phân quyền route/API, modal state và danh sách hiển thị. |
| 7 | **Dữ liệu để kiểm thử** | context=(route='/my-recipes\|/chef'; roleGuard & 401-refresh); modalMode='create', activeTab='recipes' |
| 8 | **Kết quả mong đợi** | Nếu MEMBER cố mở /chef thì bị ProtectedRoute chặn ngay ở ForbiddenPage (403); còn trên /my-recipes khi JWT hết hạn 401 ở bước 'Tạo công thức mới (POST /api/recipes) kèm tiêu đề, danh mục, nguyên liệu, cách làm', interceptor tự gọi /auth/refresh-token 1 lần rồi hoàn tất đúng hành vi: Gửi POST /api/recipes -> 201; đóng modal và tải lại danh sách hiển thị ngay công thức vừa tạo. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu ProfilePage.jsx, MyRecipesPage.jsx, ProtectedRoute.jsx, api.js. |

### 111. UI-PROFILE-0111 — Studio cá nhân [/my-recipes · MEMBER (Desktop 1280px)] — Chuyển đổi cờ miễn phí (isFree=true Free vs isFree=false Members-Only) khi lưu công thức [UI-PROFILE-0111]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 111 |
| 2 | **ID/Mã kiểm thử** | UI-PROFILE-0111 |
| 3 | **Tên kiểm thử** | Studio cá nhân [/my-recipes · MEMBER (Desktop 1280px)] — Chuyển đổi cờ miễn phí (isFree=true Free vs isFree=false Members-Only) khi lưu công thức [UI-PROFILE-0111] |
| 4 | **Mô tả kiểm thử** | Kiểm thử trang quản lý nội dung cá nhân (/my-recipes · MEMBER (Desktop 1280px)): Chuyển đổi cờ miễn phí (isFree=true Free vs isFree=false Members-Only) khi lưu công thức. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite dev/preview build qua API Gateway (:8080) hoặc MSW/axios mock cô lập; localStorage sạch trước mỗi case; cookie HttpOnly refresh token bật withCredentials: true; viewport chuẩn 1280x800 (và 360x800 cho responsive). |
| 6 | **Các bước thực hiện** | 1. Mở ngữ cảnh route='/my-recipes'; role='MEMBER'; viewport=1280x800.<br>2. Thực hiện kịch bản: Chuyển đổi cờ miễn phí (isFree=true Free vs isFree=false Members-Only) khi lưu công thức (activeTab='recipes', isFree toggle true <-> false).<br>3. Kiểm tra phân quyền route/API, modal state và danh sách hiển thị. |
| 7 | **Dữ liệu để kiểm thử** | context=(route='/my-recipes'; role='MEMBER'; viewport=1280x800); activeTab='recipes', isFree toggle true <-> false |
| 8 | **Kết quả mong đợi** | Payload gửi đúng boolean isFree như người dùng chọn; badge Free / Members-Only trên thẻ cập nhật khớp sau khi lưu. MEMBER thao tác hợp lệ trên /my-recipes (thuộc cả ContentCreators và TipCreators). |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu ProfilePage.jsx, MyRecipesPage.jsx, ProtectedRoute.jsx, api.js. |

### 112. UI-PROFILE-0112 — Studio cá nhân [/chef · CHEF (Resident Chef Studio)] — Chuyển đổi cờ miễn phí (isFree=true Free vs isFree=false Members-Only) khi lưu công thức [UI-PROFILE-0112]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 112 |
| 2 | **ID/Mã kiểm thử** | UI-PROFILE-0112 |
| 3 | **Tên kiểm thử** | Studio cá nhân [/chef · CHEF (Resident Chef Studio)] — Chuyển đổi cờ miễn phí (isFree=true Free vs isFree=false Members-Only) khi lưu công thức [UI-PROFILE-0112] |
| 4 | **Mô tả kiểm thử** | Kiểm thử trang quản lý nội dung cá nhân (/chef · CHEF (Resident Chef Studio)): Chuyển đổi cờ miễn phí (isFree=true Free vs isFree=false Members-Only) khi lưu công thức. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite dev/preview build qua API Gateway (:8080) hoặc MSW/axios mock cô lập; localStorage sạch trước mỗi case; cookie HttpOnly refresh token bật withCredentials: true; viewport chuẩn 1280x800 (và 360x800 cho responsive). |
| 6 | **Các bước thực hiện** | 1. Mở ngữ cảnh route='/chef'; role='CHEF'; viewport=1280x800.<br>2. Thực hiện kịch bản: Chuyển đổi cờ miễn phí (isFree=true Free vs isFree=false Members-Only) khi lưu công thức (activeTab='recipes', isFree toggle true <-> false).<br>3. Kiểm tra phân quyền route/API, modal state và danh sách hiển thị. |
| 7 | **Dữ liệu để kiểm thử** | context=(route='/chef'; role='CHEF'; viewport=1280x800); activeTab='recipes', isFree toggle true <-> false |
| 8 | **Kết quả mong đợi** | Payload gửi đúng boolean isFree như người dùng chọn; badge Free / Members-Only trên thẻ cập nhật khớp sau khi lưu. ProtectedRoute cho phép CHEF truy cập /chef (requiredRole='CHEF,ADMIN') và gắn author là Resident Chef. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu ProfilePage.jsx, MyRecipesPage.jsx, ProtectedRoute.jsx, api.js. |

### 113. UI-PROFILE-0113 — Studio cá nhân [/my-recipes · ADMIN (Quản trị viên)] — Chuyển đổi cờ miễn phí (isFree=true Free vs isFree=false Members-Only) khi lưu công thức [UI-PROFILE-0113]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 113 |
| 2 | **ID/Mã kiểm thử** | UI-PROFILE-0113 |
| 3 | **Tên kiểm thử** | Studio cá nhân [/my-recipes · ADMIN (Quản trị viên)] — Chuyển đổi cờ miễn phí (isFree=true Free vs isFree=false Members-Only) khi lưu công thức [UI-PROFILE-0113] |
| 4 | **Mô tả kiểm thử** | Kiểm thử trang quản lý nội dung cá nhân (/my-recipes · ADMIN (Quản trị viên)): Chuyển đổi cờ miễn phí (isFree=true Free vs isFree=false Members-Only) khi lưu công thức. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite dev/preview build qua API Gateway (:8080) hoặc MSW/axios mock cô lập; localStorage sạch trước mỗi case; cookie HttpOnly refresh token bật withCredentials: true; viewport chuẩn 1280x800 (và 360x800 cho responsive). |
| 6 | **Các bước thực hiện** | 1. Mở ngữ cảnh route='/my-recipes'; role='ADMIN'; viewport=1280x800.<br>2. Thực hiện kịch bản: Chuyển đổi cờ miễn phí (isFree=true Free vs isFree=false Members-Only) khi lưu công thức (activeTab='recipes', isFree toggle true <-> false).<br>3. Kiểm tra phân quyền route/API, modal state và danh sách hiển thị. |
| 7 | **Dữ liệu để kiểm thử** | context=(route='/my-recipes'; role='ADMIN'; viewport=1280x800); activeTab='recipes', isFree toggle true <-> false |
| 8 | **Kết quả mong đợi** | Payload gửi đúng boolean isFree như người dùng chọn; badge Free / Members-Only trên thẻ cập nhật khớp sau khi lưu. ADMIN có toàn quyền trên cả tab Recipes lẫn Tips (thuộc cả ContentCreators và TipCreators). |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu ProfilePage.jsx, MyRecipesPage.jsx, ProtectedRoute.jsx, api.js. |

### 114. UI-PROFILE-0114 — Studio cá nhân [/my-recipes · MEMBER (Mobile 360x800)] — Chuyển đổi cờ miễn phí (isFree=true Free vs isFree=false Members-Only) khi lưu công thức [UI-PROFILE-0114]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 114 |
| 2 | **ID/Mã kiểm thử** | UI-PROFILE-0114 |
| 3 | **Tên kiểm thử** | Studio cá nhân [/my-recipes · MEMBER (Mobile 360x800)] — Chuyển đổi cờ miễn phí (isFree=true Free vs isFree=false Members-Only) khi lưu công thức [UI-PROFILE-0114] |
| 4 | **Mô tả kiểm thử** | Kiểm thử trang quản lý nội dung cá nhân (/my-recipes · MEMBER (Mobile 360x800)): Chuyển đổi cờ miễn phí (isFree=true Free vs isFree=false Members-Only) khi lưu công thức. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite dev/preview build qua API Gateway (:8080) hoặc MSW/axios mock cô lập; localStorage sạch trước mỗi case; cookie HttpOnly refresh token bật withCredentials: true; viewport chuẩn 1280x800 (và 360x800 cho responsive). |
| 6 | **Các bước thực hiện** | 1. Mở ngữ cảnh route='/my-recipes'; role='MEMBER'; viewport=360x800.<br>2. Thực hiện kịch bản: Chuyển đổi cờ miễn phí (isFree=true Free vs isFree=false Members-Only) khi lưu công thức (activeTab='recipes', isFree toggle true <-> false).<br>3. Kiểm tra phân quyền route/API, modal state và danh sách hiển thị. |
| 7 | **Dữ liệu để kiểm thử** | context=(route='/my-recipes'; role='MEMBER'; viewport=360x800); activeTab='recipes', isFree toggle true <-> false |
| 8 | **Kết quả mong đợi** | Payload gửi đúng boolean isFree như người dùng chọn; badge Free / Members-Only trên thẻ cập nhật khớp sau khi lưu. Trên Mobile 360x800, thanh chuyển tab Recipes/Tips, danh sách thẻ và modal cuộn dọc mượt, không tràn ngang. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu ProfilePage.jsx, MyRecipesPage.jsx, ProtectedRoute.jsx, api.js. |

### 115. UI-PROFILE-0115 — Studio cá nhân [/my-recipes & /chef · Kiểm chứng Phân quyền & Silent Refresh 401] — Chuyển đổi cờ miễn phí (isFree=true Free vs isFree=false Members-Only) khi lưu công thức [UI-PROFILE-0115]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 115 |
| 2 | **ID/Mã kiểm thử** | UI-PROFILE-0115 |
| 3 | **Tên kiểm thử** | Studio cá nhân [/my-recipes & /chef · Kiểm chứng Phân quyền & Silent Refresh 401] — Chuyển đổi cờ miễn phí (isFree=true Free vs isFree=false Members-Only) khi lưu công thức [UI-PROFILE-0115] |
| 4 | **Mô tả kiểm thử** | Kiểm thử trang quản lý nội dung cá nhân (/my-recipes & /chef · Kiểm chứng Phân quyền & Silent Refresh 401): Chuyển đổi cờ miễn phí (isFree=true Free vs isFree=false Members-Only) khi lưu công thức. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite dev/preview build qua API Gateway (:8080) hoặc MSW/axios mock cô lập; localStorage sạch trước mỗi case; cookie HttpOnly refresh token bật withCredentials: true; viewport chuẩn 1280x800 (và 360x800 cho responsive). |
| 6 | **Các bước thực hiện** | 1. Mở ngữ cảnh route='/my-recipes\|/chef'; roleGuard & 401-refresh.<br>2. Thực hiện kịch bản: Chuyển đổi cờ miễn phí (isFree=true Free vs isFree=false Members-Only) khi lưu công thức (activeTab='recipes', isFree toggle true <-> false).<br>3. Kiểm tra phân quyền route/API, modal state và danh sách hiển thị. |
| 7 | **Dữ liệu để kiểm thử** | context=(route='/my-recipes\|/chef'; roleGuard & 401-refresh); activeTab='recipes', isFree toggle true <-> false |
| 8 | **Kết quả mong đợi** | Nếu MEMBER cố mở /chef thì bị ProtectedRoute chặn ngay ở ForbiddenPage (403); còn trên /my-recipes khi JWT hết hạn 401 ở bước 'Chuyển đổi cờ miễn phí (isFree=true Free vs isFree=false Members-Only) khi lưu công thức', interceptor tự gọi /auth/refresh-token 1 lần rồi hoàn tất đúng hành vi: Payload gửi đúng boolean isFree như người dùng chọn; badge Free / Members-Only trên thẻ cập nhật khớp sau khi lưu. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu ProfilePage.jsx, MyRecipesPage.jsx, ProtectedRoute.jsx, api.js. |

### 116. UI-PROFILE-0116 — Studio cá nhân [/my-recipes · MEMBER (Desktop 1280px)] — Chỉnh sửa công thức hiện có (PUT /api/recipes/:id) nạp đúng dữ liệu cũ vào form [UI-PROFILE-0116]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 116 |
| 2 | **ID/Mã kiểm thử** | UI-PROFILE-0116 |
| 3 | **Tên kiểm thử** | Studio cá nhân [/my-recipes · MEMBER (Desktop 1280px)] — Chỉnh sửa công thức hiện có (PUT /api/recipes/:id) nạp đúng dữ liệu cũ vào form [UI-PROFILE-0116] |
| 4 | **Mô tả kiểm thử** | Kiểm thử trang quản lý nội dung cá nhân (/my-recipes · MEMBER (Desktop 1280px)): Chỉnh sửa công thức hiện có (PUT /api/recipes/:id) nạp đúng dữ liệu cũ vào form. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite dev/preview build qua API Gateway (:8080) hoặc MSW/axios mock cô lập; localStorage sạch trước mỗi case; cookie HttpOnly refresh token bật withCredentials: true; viewport chuẩn 1280x800 (và 360x800 cho responsive). |
| 6 | **Các bước thực hiện** | 1. Mở ngữ cảnh route='/my-recipes'; role='MEMBER'; viewport=1280x800.<br>2. Thực hiện kịch bản: Chỉnh sửa công thức hiện có (PUT /api/recipes/:id) nạp đúng dữ liệu cũ vào form (modalMode='edit', editingId=501).<br>3. Kiểm tra phân quyền route/API, modal state và danh sách hiển thị. |
| 7 | **Dữ liệu để kiểm thử** | context=(route='/my-recipes'; role='MEMBER'; viewport=1280x800); modalMode='edit', editingId=501 |
| 8 | **Kết quả mong đợi** | Form điền sẵn title, categoryId, ingredients, cookingProcedure, isFree, videoUrl; lưu PUT /api/recipes/501 cập nhật thành công. MEMBER thao tác hợp lệ trên /my-recipes (thuộc cả ContentCreators và TipCreators). |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu ProfilePage.jsx, MyRecipesPage.jsx, ProtectedRoute.jsx, api.js. |

### 117. UI-PROFILE-0117 — Studio cá nhân [/chef · CHEF (Resident Chef Studio)] — Chỉnh sửa công thức hiện có (PUT /api/recipes/:id) nạp đúng dữ liệu cũ vào form [UI-PROFILE-0117]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 117 |
| 2 | **ID/Mã kiểm thử** | UI-PROFILE-0117 |
| 3 | **Tên kiểm thử** | Studio cá nhân [/chef · CHEF (Resident Chef Studio)] — Chỉnh sửa công thức hiện có (PUT /api/recipes/:id) nạp đúng dữ liệu cũ vào form [UI-PROFILE-0117] |
| 4 | **Mô tả kiểm thử** | Kiểm thử trang quản lý nội dung cá nhân (/chef · CHEF (Resident Chef Studio)): Chỉnh sửa công thức hiện có (PUT /api/recipes/:id) nạp đúng dữ liệu cũ vào form. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite dev/preview build qua API Gateway (:8080) hoặc MSW/axios mock cô lập; localStorage sạch trước mỗi case; cookie HttpOnly refresh token bật withCredentials: true; viewport chuẩn 1280x800 (và 360x800 cho responsive). |
| 6 | **Các bước thực hiện** | 1. Mở ngữ cảnh route='/chef'; role='CHEF'; viewport=1280x800.<br>2. Thực hiện kịch bản: Chỉnh sửa công thức hiện có (PUT /api/recipes/:id) nạp đúng dữ liệu cũ vào form (modalMode='edit', editingId=501).<br>3. Kiểm tra phân quyền route/API, modal state và danh sách hiển thị. |
| 7 | **Dữ liệu để kiểm thử** | context=(route='/chef'; role='CHEF'; viewport=1280x800); modalMode='edit', editingId=501 |
| 8 | **Kết quả mong đợi** | Form điền sẵn title, categoryId, ingredients, cookingProcedure, isFree, videoUrl; lưu PUT /api/recipes/501 cập nhật thành công. ProtectedRoute cho phép CHEF truy cập /chef (requiredRole='CHEF,ADMIN') và gắn author là Resident Chef. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu ProfilePage.jsx, MyRecipesPage.jsx, ProtectedRoute.jsx, api.js. |

### 118. UI-PROFILE-0118 — Studio cá nhân [/my-recipes · ADMIN (Quản trị viên)] — Chỉnh sửa công thức hiện có (PUT /api/recipes/:id) nạp đúng dữ liệu cũ vào form [UI-PROFILE-0118]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 118 |
| 2 | **ID/Mã kiểm thử** | UI-PROFILE-0118 |
| 3 | **Tên kiểm thử** | Studio cá nhân [/my-recipes · ADMIN (Quản trị viên)] — Chỉnh sửa công thức hiện có (PUT /api/recipes/:id) nạp đúng dữ liệu cũ vào form [UI-PROFILE-0118] |
| 4 | **Mô tả kiểm thử** | Kiểm thử trang quản lý nội dung cá nhân (/my-recipes · ADMIN (Quản trị viên)): Chỉnh sửa công thức hiện có (PUT /api/recipes/:id) nạp đúng dữ liệu cũ vào form. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite dev/preview build qua API Gateway (:8080) hoặc MSW/axios mock cô lập; localStorage sạch trước mỗi case; cookie HttpOnly refresh token bật withCredentials: true; viewport chuẩn 1280x800 (và 360x800 cho responsive). |
| 6 | **Các bước thực hiện** | 1. Mở ngữ cảnh route='/my-recipes'; role='ADMIN'; viewport=1280x800.<br>2. Thực hiện kịch bản: Chỉnh sửa công thức hiện có (PUT /api/recipes/:id) nạp đúng dữ liệu cũ vào form (modalMode='edit', editingId=501).<br>3. Kiểm tra phân quyền route/API, modal state và danh sách hiển thị. |
| 7 | **Dữ liệu để kiểm thử** | context=(route='/my-recipes'; role='ADMIN'; viewport=1280x800); modalMode='edit', editingId=501 |
| 8 | **Kết quả mong đợi** | Form điền sẵn title, categoryId, ingredients, cookingProcedure, isFree, videoUrl; lưu PUT /api/recipes/501 cập nhật thành công. ADMIN có toàn quyền trên cả tab Recipes lẫn Tips (thuộc cả ContentCreators và TipCreators). |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu ProfilePage.jsx, MyRecipesPage.jsx, ProtectedRoute.jsx, api.js. |

### 119. UI-PROFILE-0119 — Studio cá nhân [/my-recipes · MEMBER (Mobile 360x800)] — Chỉnh sửa công thức hiện có (PUT /api/recipes/:id) nạp đúng dữ liệu cũ vào form [UI-PROFILE-0119]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 119 |
| 2 | **ID/Mã kiểm thử** | UI-PROFILE-0119 |
| 3 | **Tên kiểm thử** | Studio cá nhân [/my-recipes · MEMBER (Mobile 360x800)] — Chỉnh sửa công thức hiện có (PUT /api/recipes/:id) nạp đúng dữ liệu cũ vào form [UI-PROFILE-0119] |
| 4 | **Mô tả kiểm thử** | Kiểm thử trang quản lý nội dung cá nhân (/my-recipes · MEMBER (Mobile 360x800)): Chỉnh sửa công thức hiện có (PUT /api/recipes/:id) nạp đúng dữ liệu cũ vào form. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite dev/preview build qua API Gateway (:8080) hoặc MSW/axios mock cô lập; localStorage sạch trước mỗi case; cookie HttpOnly refresh token bật withCredentials: true; viewport chuẩn 1280x800 (và 360x800 cho responsive). |
| 6 | **Các bước thực hiện** | 1. Mở ngữ cảnh route='/my-recipes'; role='MEMBER'; viewport=360x800.<br>2. Thực hiện kịch bản: Chỉnh sửa công thức hiện có (PUT /api/recipes/:id) nạp đúng dữ liệu cũ vào form (modalMode='edit', editingId=501).<br>3. Kiểm tra phân quyền route/API, modal state và danh sách hiển thị. |
| 7 | **Dữ liệu để kiểm thử** | context=(route='/my-recipes'; role='MEMBER'; viewport=360x800); modalMode='edit', editingId=501 |
| 8 | **Kết quả mong đợi** | Form điền sẵn title, categoryId, ingredients, cookingProcedure, isFree, videoUrl; lưu PUT /api/recipes/501 cập nhật thành công. Trên Mobile 360x800, thanh chuyển tab Recipes/Tips, danh sách thẻ và modal cuộn dọc mượt, không tràn ngang. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu ProfilePage.jsx, MyRecipesPage.jsx, ProtectedRoute.jsx, api.js. |

### 120. UI-PROFILE-0120 — Studio cá nhân [/my-recipes & /chef · Kiểm chứng Phân quyền & Silent Refresh 401] — Chỉnh sửa công thức hiện có (PUT /api/recipes/:id) nạp đúng dữ liệu cũ vào form [UI-PROFILE-0120]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 120 |
| 2 | **ID/Mã kiểm thử** | UI-PROFILE-0120 |
| 3 | **Tên kiểm thử** | Studio cá nhân [/my-recipes & /chef · Kiểm chứng Phân quyền & Silent Refresh 401] — Chỉnh sửa công thức hiện có (PUT /api/recipes/:id) nạp đúng dữ liệu cũ vào form [UI-PROFILE-0120] |
| 4 | **Mô tả kiểm thử** | Kiểm thử trang quản lý nội dung cá nhân (/my-recipes & /chef · Kiểm chứng Phân quyền & Silent Refresh 401): Chỉnh sửa công thức hiện có (PUT /api/recipes/:id) nạp đúng dữ liệu cũ vào form. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite dev/preview build qua API Gateway (:8080) hoặc MSW/axios mock cô lập; localStorage sạch trước mỗi case; cookie HttpOnly refresh token bật withCredentials: true; viewport chuẩn 1280x800 (và 360x800 cho responsive). |
| 6 | **Các bước thực hiện** | 1. Mở ngữ cảnh route='/my-recipes\|/chef'; roleGuard & 401-refresh.<br>2. Thực hiện kịch bản: Chỉnh sửa công thức hiện có (PUT /api/recipes/:id) nạp đúng dữ liệu cũ vào form (modalMode='edit', editingId=501).<br>3. Kiểm tra phân quyền route/API, modal state và danh sách hiển thị. |
| 7 | **Dữ liệu để kiểm thử** | context=(route='/my-recipes\|/chef'; roleGuard & 401-refresh); modalMode='edit', editingId=501 |
| 8 | **Kết quả mong đợi** | Nếu MEMBER cố mở /chef thì bị ProtectedRoute chặn ngay ở ForbiddenPage (403); còn trên /my-recipes khi JWT hết hạn 401 ở bước 'Chỉnh sửa công thức hiện có (PUT /api/recipes/:id) nạp đúng dữ liệu cũ vào form', interceptor tự gọi /auth/refresh-token 1 lần rồi hoàn tất đúng hành vi: Form điền sẵn title, categoryId, ingredients, cookingProcedure, isFree, videoUrl; lưu PUT /api/recipes/501 cập nhật thành công. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu ProfilePage.jsx, MyRecipesPage.jsx, ProtectedRoute.jsx, api.js. |

### 121. UI-PROFILE-0121 — Studio cá nhân [/my-recipes · MEMBER (Desktop 1280px)] — Xóa công thức sau khi xác nhận window.confirm (DELETE /api/recipes/:id) [UI-PROFILE-0121]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 121 |
| 2 | **ID/Mã kiểm thử** | UI-PROFILE-0121 |
| 3 | **Tên kiểm thử** | Studio cá nhân [/my-recipes · MEMBER (Desktop 1280px)] — Xóa công thức sau khi xác nhận window.confirm (DELETE /api/recipes/:id) [UI-PROFILE-0121] |
| 4 | **Mô tả kiểm thử** | Kiểm thử trang quản lý nội dung cá nhân (/my-recipes · MEMBER (Desktop 1280px)): Xóa công thức sau khi xác nhận window.confirm (DELETE /api/recipes/:id). |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite dev/preview build qua API Gateway (:8080) hoặc MSW/axios mock cô lập; localStorage sạch trước mỗi case; cookie HttpOnly refresh token bật withCredentials: true; viewport chuẩn 1280x800 (và 360x800 cho responsive). |
| 6 | **Các bước thực hiện** | 1. Mở ngữ cảnh route='/my-recipes'; role='MEMBER'; viewport=1280x800.<br>2. Thực hiện kịch bản: Xóa công thức sau khi xác nhận window.confirm (DELETE /api/recipes/:id) (window.confirm=true -> DELETE /recipes/501).<br>3. Kiểm tra phân quyền route/API, modal state và danh sách hiển thị. |
| 7 | **Dữ liệu để kiểm thử** | context=(route='/my-recipes'; role='MEMBER'; viewport=1280x800); window.confirm=true -> DELETE /recipes/501 |
| 8 | **Kết quả mong đợi** | Gọi DELETE /api/recipes/501 và reload danh sách; công thức 501 biến mất khỏi bảng. MEMBER thao tác hợp lệ trên /my-recipes (thuộc cả ContentCreators và TipCreators). |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu ProfilePage.jsx, MyRecipesPage.jsx, ProtectedRoute.jsx, api.js. |

### 122. UI-PROFILE-0122 — Studio cá nhân [/chef · CHEF (Resident Chef Studio)] — Xóa công thức sau khi xác nhận window.confirm (DELETE /api/recipes/:id) [UI-PROFILE-0122]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 122 |
| 2 | **ID/Mã kiểm thử** | UI-PROFILE-0122 |
| 3 | **Tên kiểm thử** | Studio cá nhân [/chef · CHEF (Resident Chef Studio)] — Xóa công thức sau khi xác nhận window.confirm (DELETE /api/recipes/:id) [UI-PROFILE-0122] |
| 4 | **Mô tả kiểm thử** | Kiểm thử trang quản lý nội dung cá nhân (/chef · CHEF (Resident Chef Studio)): Xóa công thức sau khi xác nhận window.confirm (DELETE /api/recipes/:id). |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite dev/preview build qua API Gateway (:8080) hoặc MSW/axios mock cô lập; localStorage sạch trước mỗi case; cookie HttpOnly refresh token bật withCredentials: true; viewport chuẩn 1280x800 (và 360x800 cho responsive). |
| 6 | **Các bước thực hiện** | 1. Mở ngữ cảnh route='/chef'; role='CHEF'; viewport=1280x800.<br>2. Thực hiện kịch bản: Xóa công thức sau khi xác nhận window.confirm (DELETE /api/recipes/:id) (window.confirm=true -> DELETE /recipes/501).<br>3. Kiểm tra phân quyền route/API, modal state và danh sách hiển thị. |
| 7 | **Dữ liệu để kiểm thử** | context=(route='/chef'; role='CHEF'; viewport=1280x800); window.confirm=true -> DELETE /recipes/501 |
| 8 | **Kết quả mong đợi** | Gọi DELETE /api/recipes/501 và reload danh sách; công thức 501 biến mất khỏi bảng. ProtectedRoute cho phép CHEF truy cập /chef (requiredRole='CHEF,ADMIN') và gắn author là Resident Chef. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu ProfilePage.jsx, MyRecipesPage.jsx, ProtectedRoute.jsx, api.js. |

### 123. UI-PROFILE-0123 — Studio cá nhân [/my-recipes · ADMIN (Quản trị viên)] — Xóa công thức sau khi xác nhận window.confirm (DELETE /api/recipes/:id) [UI-PROFILE-0123]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 123 |
| 2 | **ID/Mã kiểm thử** | UI-PROFILE-0123 |
| 3 | **Tên kiểm thử** | Studio cá nhân [/my-recipes · ADMIN (Quản trị viên)] — Xóa công thức sau khi xác nhận window.confirm (DELETE /api/recipes/:id) [UI-PROFILE-0123] |
| 4 | **Mô tả kiểm thử** | Kiểm thử trang quản lý nội dung cá nhân (/my-recipes · ADMIN (Quản trị viên)): Xóa công thức sau khi xác nhận window.confirm (DELETE /api/recipes/:id). |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite dev/preview build qua API Gateway (:8080) hoặc MSW/axios mock cô lập; localStorage sạch trước mỗi case; cookie HttpOnly refresh token bật withCredentials: true; viewport chuẩn 1280x800 (và 360x800 cho responsive). |
| 6 | **Các bước thực hiện** | 1. Mở ngữ cảnh route='/my-recipes'; role='ADMIN'; viewport=1280x800.<br>2. Thực hiện kịch bản: Xóa công thức sau khi xác nhận window.confirm (DELETE /api/recipes/:id) (window.confirm=true -> DELETE /recipes/501).<br>3. Kiểm tra phân quyền route/API, modal state và danh sách hiển thị. |
| 7 | **Dữ liệu để kiểm thử** | context=(route='/my-recipes'; role='ADMIN'; viewport=1280x800); window.confirm=true -> DELETE /recipes/501 |
| 8 | **Kết quả mong đợi** | Gọi DELETE /api/recipes/501 và reload danh sách; công thức 501 biến mất khỏi bảng. ADMIN có toàn quyền trên cả tab Recipes lẫn Tips (thuộc cả ContentCreators và TipCreators). |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu ProfilePage.jsx, MyRecipesPage.jsx, ProtectedRoute.jsx, api.js. |

### 124. UI-PROFILE-0124 — Studio cá nhân [/my-recipes · MEMBER (Mobile 360x800)] — Xóa công thức sau khi xác nhận window.confirm (DELETE /api/recipes/:id) [UI-PROFILE-0124]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 124 |
| 2 | **ID/Mã kiểm thử** | UI-PROFILE-0124 |
| 3 | **Tên kiểm thử** | Studio cá nhân [/my-recipes · MEMBER (Mobile 360x800)] — Xóa công thức sau khi xác nhận window.confirm (DELETE /api/recipes/:id) [UI-PROFILE-0124] |
| 4 | **Mô tả kiểm thử** | Kiểm thử trang quản lý nội dung cá nhân (/my-recipes · MEMBER (Mobile 360x800)): Xóa công thức sau khi xác nhận window.confirm (DELETE /api/recipes/:id). |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite dev/preview build qua API Gateway (:8080) hoặc MSW/axios mock cô lập; localStorage sạch trước mỗi case; cookie HttpOnly refresh token bật withCredentials: true; viewport chuẩn 1280x800 (và 360x800 cho responsive). |
| 6 | **Các bước thực hiện** | 1. Mở ngữ cảnh route='/my-recipes'; role='MEMBER'; viewport=360x800.<br>2. Thực hiện kịch bản: Xóa công thức sau khi xác nhận window.confirm (DELETE /api/recipes/:id) (window.confirm=true -> DELETE /recipes/501).<br>3. Kiểm tra phân quyền route/API, modal state và danh sách hiển thị. |
| 7 | **Dữ liệu để kiểm thử** | context=(route='/my-recipes'; role='MEMBER'; viewport=360x800); window.confirm=true -> DELETE /recipes/501 |
| 8 | **Kết quả mong đợi** | Gọi DELETE /api/recipes/501 và reload danh sách; công thức 501 biến mất khỏi bảng. Trên Mobile 360x800, thanh chuyển tab Recipes/Tips, danh sách thẻ và modal cuộn dọc mượt, không tràn ngang. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu ProfilePage.jsx, MyRecipesPage.jsx, ProtectedRoute.jsx, api.js. |

### 125. UI-PROFILE-0125 — Studio cá nhân [/my-recipes & /chef · Kiểm chứng Phân quyền & Silent Refresh 401] — Xóa công thức sau khi xác nhận window.confirm (DELETE /api/recipes/:id) [UI-PROFILE-0125]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 125 |
| 2 | **ID/Mã kiểm thử** | UI-PROFILE-0125 |
| 3 | **Tên kiểm thử** | Studio cá nhân [/my-recipes & /chef · Kiểm chứng Phân quyền & Silent Refresh 401] — Xóa công thức sau khi xác nhận window.confirm (DELETE /api/recipes/:id) [UI-PROFILE-0125] |
| 4 | **Mô tả kiểm thử** | Kiểm thử trang quản lý nội dung cá nhân (/my-recipes & /chef · Kiểm chứng Phân quyền & Silent Refresh 401): Xóa công thức sau khi xác nhận window.confirm (DELETE /api/recipes/:id). |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite dev/preview build qua API Gateway (:8080) hoặc MSW/axios mock cô lập; localStorage sạch trước mỗi case; cookie HttpOnly refresh token bật withCredentials: true; viewport chuẩn 1280x800 (và 360x800 cho responsive). |
| 6 | **Các bước thực hiện** | 1. Mở ngữ cảnh route='/my-recipes\|/chef'; roleGuard & 401-refresh.<br>2. Thực hiện kịch bản: Xóa công thức sau khi xác nhận window.confirm (DELETE /api/recipes/:id) (window.confirm=true -> DELETE /recipes/501).<br>3. Kiểm tra phân quyền route/API, modal state và danh sách hiển thị. |
| 7 | **Dữ liệu để kiểm thử** | context=(route='/my-recipes\|/chef'; roleGuard & 401-refresh); window.confirm=true -> DELETE /recipes/501 |
| 8 | **Kết quả mong đợi** | Nếu MEMBER cố mở /chef thì bị ProtectedRoute chặn ngay ở ForbiddenPage (403); còn trên /my-recipes khi JWT hết hạn 401 ở bước 'Xóa công thức sau khi xác nhận window.confirm (DELETE /api/recipes/:id)', interceptor tự gọi /auth/refresh-token 1 lần rồi hoàn tất đúng hành vi: Gọi DELETE /api/recipes/501 và reload danh sách; công thức 501 biến mất khỏi bảng. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu ProfilePage.jsx, MyRecipesPage.jsx, ProtectedRoute.jsx, api.js. |

### 126. UI-PROFILE-0126 — Studio cá nhân [/my-recipes · MEMBER (Desktop 1280px)] — Hủy xóa công thức khi nhấn Cancel trên hộp thoại window.confirm [UI-PROFILE-0126]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 126 |
| 2 | **ID/Mã kiểm thử** | UI-PROFILE-0126 |
| 3 | **Tên kiểm thử** | Studio cá nhân [/my-recipes · MEMBER (Desktop 1280px)] — Hủy xóa công thức khi nhấn Cancel trên hộp thoại window.confirm [UI-PROFILE-0126] |
| 4 | **Mô tả kiểm thử** | Kiểm thử trang quản lý nội dung cá nhân (/my-recipes · MEMBER (Desktop 1280px)): Hủy xóa công thức khi nhấn Cancel trên hộp thoại window.confirm. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite dev/preview build qua API Gateway (:8080) hoặc MSW/axios mock cô lập; localStorage sạch trước mỗi case; cookie HttpOnly refresh token bật withCredentials: true; viewport chuẩn 1280x800 (và 360x800 cho responsive). |
| 6 | **Các bước thực hiện** | 1. Mở ngữ cảnh route='/my-recipes'; role='MEMBER'; viewport=1280x800.<br>2. Thực hiện kịch bản: Hủy xóa công thức khi nhấn Cancel trên hộp thoại window.confirm (window.confirm=false trên recipeId=501).<br>3. Kiểm tra phân quyền route/API, modal state và danh sách hiển thị. |
| 7 | **Dữ liệu để kiểm thử** | context=(route='/my-recipes'; role='MEMBER'; viewport=1280x800); window.confirm=false trên recipeId=501 |
| 8 | **Kết quả mong đợi** | Tuyệt đối không gọi DELETE /api/recipes/501; danh sách giữ nguyên không đổi. MEMBER thao tác hợp lệ trên /my-recipes (thuộc cả ContentCreators và TipCreators). |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu ProfilePage.jsx, MyRecipesPage.jsx, ProtectedRoute.jsx, api.js. |

### 127. UI-PROFILE-0127 — Studio cá nhân [/chef · CHEF (Resident Chef Studio)] — Hủy xóa công thức khi nhấn Cancel trên hộp thoại window.confirm [UI-PROFILE-0127]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 127 |
| 2 | **ID/Mã kiểm thử** | UI-PROFILE-0127 |
| 3 | **Tên kiểm thử** | Studio cá nhân [/chef · CHEF (Resident Chef Studio)] — Hủy xóa công thức khi nhấn Cancel trên hộp thoại window.confirm [UI-PROFILE-0127] |
| 4 | **Mô tả kiểm thử** | Kiểm thử trang quản lý nội dung cá nhân (/chef · CHEF (Resident Chef Studio)): Hủy xóa công thức khi nhấn Cancel trên hộp thoại window.confirm. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite dev/preview build qua API Gateway (:8080) hoặc MSW/axios mock cô lập; localStorage sạch trước mỗi case; cookie HttpOnly refresh token bật withCredentials: true; viewport chuẩn 1280x800 (và 360x800 cho responsive). |
| 6 | **Các bước thực hiện** | 1. Mở ngữ cảnh route='/chef'; role='CHEF'; viewport=1280x800.<br>2. Thực hiện kịch bản: Hủy xóa công thức khi nhấn Cancel trên hộp thoại window.confirm (window.confirm=false trên recipeId=501).<br>3. Kiểm tra phân quyền route/API, modal state và danh sách hiển thị. |
| 7 | **Dữ liệu để kiểm thử** | context=(route='/chef'; role='CHEF'; viewport=1280x800); window.confirm=false trên recipeId=501 |
| 8 | **Kết quả mong đợi** | Tuyệt đối không gọi DELETE /api/recipes/501; danh sách giữ nguyên không đổi. ProtectedRoute cho phép CHEF truy cập /chef (requiredRole='CHEF,ADMIN') và gắn author là Resident Chef. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu ProfilePage.jsx, MyRecipesPage.jsx, ProtectedRoute.jsx, api.js. |

### 128. UI-PROFILE-0128 — Studio cá nhân [/my-recipes · ADMIN (Quản trị viên)] — Hủy xóa công thức khi nhấn Cancel trên hộp thoại window.confirm [UI-PROFILE-0128]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 128 |
| 2 | **ID/Mã kiểm thử** | UI-PROFILE-0128 |
| 3 | **Tên kiểm thử** | Studio cá nhân [/my-recipes · ADMIN (Quản trị viên)] — Hủy xóa công thức khi nhấn Cancel trên hộp thoại window.confirm [UI-PROFILE-0128] |
| 4 | **Mô tả kiểm thử** | Kiểm thử trang quản lý nội dung cá nhân (/my-recipes · ADMIN (Quản trị viên)): Hủy xóa công thức khi nhấn Cancel trên hộp thoại window.confirm. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite dev/preview build qua API Gateway (:8080) hoặc MSW/axios mock cô lập; localStorage sạch trước mỗi case; cookie HttpOnly refresh token bật withCredentials: true; viewport chuẩn 1280x800 (và 360x800 cho responsive). |
| 6 | **Các bước thực hiện** | 1. Mở ngữ cảnh route='/my-recipes'; role='ADMIN'; viewport=1280x800.<br>2. Thực hiện kịch bản: Hủy xóa công thức khi nhấn Cancel trên hộp thoại window.confirm (window.confirm=false trên recipeId=501).<br>3. Kiểm tra phân quyền route/API, modal state và danh sách hiển thị. |
| 7 | **Dữ liệu để kiểm thử** | context=(route='/my-recipes'; role='ADMIN'; viewport=1280x800); window.confirm=false trên recipeId=501 |
| 8 | **Kết quả mong đợi** | Tuyệt đối không gọi DELETE /api/recipes/501; danh sách giữ nguyên không đổi. ADMIN có toàn quyền trên cả tab Recipes lẫn Tips (thuộc cả ContentCreators và TipCreators). |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu ProfilePage.jsx, MyRecipesPage.jsx, ProtectedRoute.jsx, api.js. |

### 129. UI-PROFILE-0129 — Studio cá nhân [/my-recipes · MEMBER (Mobile 360x800)] — Hủy xóa công thức khi nhấn Cancel trên hộp thoại window.confirm [UI-PROFILE-0129]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 129 |
| 2 | **ID/Mã kiểm thử** | UI-PROFILE-0129 |
| 3 | **Tên kiểm thử** | Studio cá nhân [/my-recipes · MEMBER (Mobile 360x800)] — Hủy xóa công thức khi nhấn Cancel trên hộp thoại window.confirm [UI-PROFILE-0129] |
| 4 | **Mô tả kiểm thử** | Kiểm thử trang quản lý nội dung cá nhân (/my-recipes · MEMBER (Mobile 360x800)): Hủy xóa công thức khi nhấn Cancel trên hộp thoại window.confirm. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite dev/preview build qua API Gateway (:8080) hoặc MSW/axios mock cô lập; localStorage sạch trước mỗi case; cookie HttpOnly refresh token bật withCredentials: true; viewport chuẩn 1280x800 (và 360x800 cho responsive). |
| 6 | **Các bước thực hiện** | 1. Mở ngữ cảnh route='/my-recipes'; role='MEMBER'; viewport=360x800.<br>2. Thực hiện kịch bản: Hủy xóa công thức khi nhấn Cancel trên hộp thoại window.confirm (window.confirm=false trên recipeId=501).<br>3. Kiểm tra phân quyền route/API, modal state và danh sách hiển thị. |
| 7 | **Dữ liệu để kiểm thử** | context=(route='/my-recipes'; role='MEMBER'; viewport=360x800); window.confirm=false trên recipeId=501 |
| 8 | **Kết quả mong đợi** | Tuyệt đối không gọi DELETE /api/recipes/501; danh sách giữ nguyên không đổi. Trên Mobile 360x800, thanh chuyển tab Recipes/Tips, danh sách thẻ và modal cuộn dọc mượt, không tràn ngang. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu ProfilePage.jsx, MyRecipesPage.jsx, ProtectedRoute.jsx, api.js. |

### 130. UI-PROFILE-0130 — Studio cá nhân [/my-recipes & /chef · Kiểm chứng Phân quyền & Silent Refresh 401] — Hủy xóa công thức khi nhấn Cancel trên hộp thoại window.confirm [UI-PROFILE-0130]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 130 |
| 2 | **ID/Mã kiểm thử** | UI-PROFILE-0130 |
| 3 | **Tên kiểm thử** | Studio cá nhân [/my-recipes & /chef · Kiểm chứng Phân quyền & Silent Refresh 401] — Hủy xóa công thức khi nhấn Cancel trên hộp thoại window.confirm [UI-PROFILE-0130] |
| 4 | **Mô tả kiểm thử** | Kiểm thử trang quản lý nội dung cá nhân (/my-recipes & /chef · Kiểm chứng Phân quyền & Silent Refresh 401): Hủy xóa công thức khi nhấn Cancel trên hộp thoại window.confirm. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite dev/preview build qua API Gateway (:8080) hoặc MSW/axios mock cô lập; localStorage sạch trước mỗi case; cookie HttpOnly refresh token bật withCredentials: true; viewport chuẩn 1280x800 (và 360x800 cho responsive). |
| 6 | **Các bước thực hiện** | 1. Mở ngữ cảnh route='/my-recipes\|/chef'; roleGuard & 401-refresh.<br>2. Thực hiện kịch bản: Hủy xóa công thức khi nhấn Cancel trên hộp thoại window.confirm (window.confirm=false trên recipeId=501).<br>3. Kiểm tra phân quyền route/API, modal state và danh sách hiển thị. |
| 7 | **Dữ liệu để kiểm thử** | context=(route='/my-recipes\|/chef'; roleGuard & 401-refresh); window.confirm=false trên recipeId=501 |
| 8 | **Kết quả mong đợi** | Nếu MEMBER cố mở /chef thì bị ProtectedRoute chặn ngay ở ForbiddenPage (403); còn trên /my-recipes khi JWT hết hạn 401 ở bước 'Hủy xóa công thức khi nhấn Cancel trên hộp thoại window.confirm', interceptor tự gọi /auth/refresh-token 1 lần rồi hoàn tất đúng hành vi: Tuyệt đối không gọi DELETE /api/recipes/501; danh sách giữ nguyên không đổi. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu ProfilePage.jsx, MyRecipesPage.jsx, ProtectedRoute.jsx, api.js. |

### 131. UI-PROFILE-0131 — Studio cá nhân [/my-recipes · MEMBER (Desktop 1280px)] — Thao tác tạo/sửa/xóa mẹo nấu ăn trên tab Tips (POST/PUT/DELETE /api/tips) [UI-PROFILE-0131]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 131 |
| 2 | **ID/Mã kiểm thử** | UI-PROFILE-0131 |
| 3 | **Tên kiểm thử** | Studio cá nhân [/my-recipes · MEMBER (Desktop 1280px)] — Thao tác tạo/sửa/xóa mẹo nấu ăn trên tab Tips (POST/PUT/DELETE /api/tips) [UI-PROFILE-0131] |
| 4 | **Mô tả kiểm thử** | Kiểm thử trang quản lý nội dung cá nhân (/my-recipes · MEMBER (Desktop 1280px)): Thao tác tạo/sửa/xóa mẹo nấu ăn trên tab Tips (POST/PUT/DELETE /api/tips). |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite dev/preview build qua API Gateway (:8080) hoặc MSW/axios mock cô lập; localStorage sạch trước mỗi case; cookie HttpOnly refresh token bật withCredentials: true; viewport chuẩn 1280x800 (và 360x800 cho responsive). |
| 6 | **Các bước thực hiện** | 1. Mở ngữ cảnh route='/my-recipes'; role='MEMBER'; viewport=1280x800.<br>2. Thực hiện kịch bản: Thao tác tạo/sửa/xóa mẹo nấu ăn trên tab Tips (POST/PUT/DELETE /api/tips) (activeTab='tips', payload {title, content, isFree}).<br>3. Kiểm tra phân quyền route/API, modal state và danh sách hiển thị. |
| 7 | **Dữ liệu để kiểm thử** | context=(route='/my-recipes'; role='MEMBER'; viewport=1280x800); activeTab='tips', payload {title, content, isFree} |
| 8 | **Kết quả mong đợi** | Gọi đúng tipApi tương ứng và đồng bộ danh sách Tips theo quyền thực tế của role. MEMBER thao tác hợp lệ trên /my-recipes (thuộc cả ContentCreators và TipCreators). |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu ProfilePage.jsx, MyRecipesPage.jsx, ProtectedRoute.jsx, api.js. |

### 132. UI-PROFILE-0132 — Studio cá nhân [/chef · CHEF (Resident Chef Studio)] — Thao tác tạo/sửa/xóa mẹo nấu ăn trên tab Tips (POST/PUT/DELETE /api/tips) [UI-PROFILE-0132]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 132 |
| 2 | **ID/Mã kiểm thử** | UI-PROFILE-0132 |
| 3 | **Tên kiểm thử** | Studio cá nhân [/chef · CHEF (Resident Chef Studio)] — Thao tác tạo/sửa/xóa mẹo nấu ăn trên tab Tips (POST/PUT/DELETE /api/tips) [UI-PROFILE-0132] |
| 4 | **Mô tả kiểm thử** | Kiểm thử trang quản lý nội dung cá nhân (/chef · CHEF (Resident Chef Studio)): Thao tác tạo/sửa/xóa mẹo nấu ăn trên tab Tips (POST/PUT/DELETE /api/tips). |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite dev/preview build qua API Gateway (:8080) hoặc MSW/axios mock cô lập; localStorage sạch trước mỗi case; cookie HttpOnly refresh token bật withCredentials: true; viewport chuẩn 1280x800 (và 360x800 cho responsive). |
| 6 | **Các bước thực hiện** | 1. Mở ngữ cảnh route='/chef'; role='CHEF'; viewport=1280x800.<br>2. Thực hiện kịch bản: Thao tác tạo/sửa/xóa mẹo nấu ăn trên tab Tips (POST/PUT/DELETE /api/tips) (activeTab='tips', payload {title, content, isFree}).<br>3. Kiểm tra phân quyền route/API, modal state và danh sách hiển thị. |
| 7 | **Dữ liệu để kiểm thử** | context=(route='/chef'; role='CHEF'; viewport=1280x800); activeTab='tips', payload {title, content, isFree} |
| 8 | **Kết quả mong đợi** | Kiểm toán phân quyền CHEF trên tab Tips: UI mở form trên /chef nhưng backend Catalog [Authorize(Roles = TipCreators)] (TipCreators='ADMIN,MEMBER', không gồm CHEF) trả HTTP 403 Forbidden cho POST/PUT/DELETE /api/tips; UI hiển thị lỗi 403 rõ ràng, không crash và không thêm bản ghi giả. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu ProfilePage.jsx, MyRecipesPage.jsx, ProtectedRoute.jsx, api.js. |

### 133. UI-PROFILE-0133 — Studio cá nhân [/my-recipes · ADMIN (Quản trị viên)] — Thao tác tạo/sửa/xóa mẹo nấu ăn trên tab Tips (POST/PUT/DELETE /api/tips) [UI-PROFILE-0133]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 133 |
| 2 | **ID/Mã kiểm thử** | UI-PROFILE-0133 |
| 3 | **Tên kiểm thử** | Studio cá nhân [/my-recipes · ADMIN (Quản trị viên)] — Thao tác tạo/sửa/xóa mẹo nấu ăn trên tab Tips (POST/PUT/DELETE /api/tips) [UI-PROFILE-0133] |
| 4 | **Mô tả kiểm thử** | Kiểm thử trang quản lý nội dung cá nhân (/my-recipes · ADMIN (Quản trị viên)): Thao tác tạo/sửa/xóa mẹo nấu ăn trên tab Tips (POST/PUT/DELETE /api/tips). |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite dev/preview build qua API Gateway (:8080) hoặc MSW/axios mock cô lập; localStorage sạch trước mỗi case; cookie HttpOnly refresh token bật withCredentials: true; viewport chuẩn 1280x800 (và 360x800 cho responsive). |
| 6 | **Các bước thực hiện** | 1. Mở ngữ cảnh route='/my-recipes'; role='ADMIN'; viewport=1280x800.<br>2. Thực hiện kịch bản: Thao tác tạo/sửa/xóa mẹo nấu ăn trên tab Tips (POST/PUT/DELETE /api/tips) (activeTab='tips', payload {title, content, isFree}).<br>3. Kiểm tra phân quyền route/API, modal state và danh sách hiển thị. |
| 7 | **Dữ liệu để kiểm thử** | context=(route='/my-recipes'; role='ADMIN'; viewport=1280x800); activeTab='tips', payload {title, content, isFree} |
| 8 | **Kết quả mong đợi** | Gọi đúng tipApi tương ứng và đồng bộ danh sách Tips theo quyền thực tế của role. ADMIN có toàn quyền trên cả tab Recipes lẫn Tips (thuộc cả ContentCreators và TipCreators). |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu ProfilePage.jsx, MyRecipesPage.jsx, ProtectedRoute.jsx, api.js. |

### 134. UI-PROFILE-0134 — Studio cá nhân [/my-recipes · MEMBER (Mobile 360x800)] — Thao tác tạo/sửa/xóa mẹo nấu ăn trên tab Tips (POST/PUT/DELETE /api/tips) [UI-PROFILE-0134]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 134 |
| 2 | **ID/Mã kiểm thử** | UI-PROFILE-0134 |
| 3 | **Tên kiểm thử** | Studio cá nhân [/my-recipes · MEMBER (Mobile 360x800)] — Thao tác tạo/sửa/xóa mẹo nấu ăn trên tab Tips (POST/PUT/DELETE /api/tips) [UI-PROFILE-0134] |
| 4 | **Mô tả kiểm thử** | Kiểm thử trang quản lý nội dung cá nhân (/my-recipes · MEMBER (Mobile 360x800)): Thao tác tạo/sửa/xóa mẹo nấu ăn trên tab Tips (POST/PUT/DELETE /api/tips). |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite dev/preview build qua API Gateway (:8080) hoặc MSW/axios mock cô lập; localStorage sạch trước mỗi case; cookie HttpOnly refresh token bật withCredentials: true; viewport chuẩn 1280x800 (và 360x800 cho responsive). |
| 6 | **Các bước thực hiện** | 1. Mở ngữ cảnh route='/my-recipes'; role='MEMBER'; viewport=360x800.<br>2. Thực hiện kịch bản: Thao tác tạo/sửa/xóa mẹo nấu ăn trên tab Tips (POST/PUT/DELETE /api/tips) (activeTab='tips', payload {title, content, isFree}).<br>3. Kiểm tra phân quyền route/API, modal state và danh sách hiển thị. |
| 7 | **Dữ liệu để kiểm thử** | context=(route='/my-recipes'; role='MEMBER'; viewport=360x800); activeTab='tips', payload {title, content, isFree} |
| 8 | **Kết quả mong đợi** | Gọi đúng tipApi tương ứng và đồng bộ danh sách Tips theo quyền thực tế của role. Trên Mobile 360x800, thanh chuyển tab Recipes/Tips, danh sách thẻ và modal cuộn dọc mượt, không tràn ngang. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu ProfilePage.jsx, MyRecipesPage.jsx, ProtectedRoute.jsx, api.js. |

### 135. UI-PROFILE-0135 — Studio cá nhân [/my-recipes & /chef · Kiểm chứng Phân quyền & Silent Refresh 401] — Thao tác tạo/sửa/xóa mẹo nấu ăn trên tab Tips (POST/PUT/DELETE /api/tips) [UI-PROFILE-0135]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 135 |
| 2 | **ID/Mã kiểm thử** | UI-PROFILE-0135 |
| 3 | **Tên kiểm thử** | Studio cá nhân [/my-recipes & /chef · Kiểm chứng Phân quyền & Silent Refresh 401] — Thao tác tạo/sửa/xóa mẹo nấu ăn trên tab Tips (POST/PUT/DELETE /api/tips) [UI-PROFILE-0135] |
| 4 | **Mô tả kiểm thử** | Kiểm thử trang quản lý nội dung cá nhân (/my-recipes & /chef · Kiểm chứng Phân quyền & Silent Refresh 401): Thao tác tạo/sửa/xóa mẹo nấu ăn trên tab Tips (POST/PUT/DELETE /api/tips). |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite dev/preview build qua API Gateway (:8080) hoặc MSW/axios mock cô lập; localStorage sạch trước mỗi case; cookie HttpOnly refresh token bật withCredentials: true; viewport chuẩn 1280x800 (và 360x800 cho responsive). |
| 6 | **Các bước thực hiện** | 1. Mở ngữ cảnh route='/my-recipes\|/chef'; roleGuard & 401-refresh.<br>2. Thực hiện kịch bản: Thao tác tạo/sửa/xóa mẹo nấu ăn trên tab Tips (POST/PUT/DELETE /api/tips) (activeTab='tips', payload {title, content, isFree}).<br>3. Kiểm tra phân quyền route/API, modal state và danh sách hiển thị. |
| 7 | **Dữ liệu để kiểm thử** | context=(route='/my-recipes\|/chef'; roleGuard & 401-refresh); activeTab='tips', payload {title, content, isFree} |
| 8 | **Kết quả mong đợi** | Nếu MEMBER cố mở /chef thì bị ProtectedRoute chặn ngay ở ForbiddenPage (403); còn trên /my-recipes khi JWT hết hạn 401 ở bước 'Thao tác tạo/sửa/xóa mẹo nấu ăn trên tab Tips (POST/PUT/DELETE /api/tips)', interceptor tự gọi /auth/refresh-token 1 lần rồi hoàn tất đúng hành vi: Gọi đúng tipApi tương ứng và đồng bộ danh sách Tips theo quyền thực tế của role. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu ProfilePage.jsx, MyRecipesPage.jsx, ProtectedRoute.jsx, api.js. |

### 136. UI-PROFILE-0136 — Studio cá nhân [/my-recipes · MEMBER (Desktop 1280px)] — Chuyển tab Recipes <-> Tips tự động cuộn mượt lên đầu trang và đổi nút CTA tương ứng [UI-PROFILE-0136]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 136 |
| 2 | **ID/Mã kiểm thử** | UI-PROFILE-0136 |
| 3 | **Tên kiểm thử** | Studio cá nhân [/my-recipes · MEMBER (Desktop 1280px)] — Chuyển tab Recipes <-> Tips tự động cuộn mượt lên đầu trang và đổi nút CTA tương ứng [UI-PROFILE-0136] |
| 4 | **Mô tả kiểm thử** | Kiểm thử trang quản lý nội dung cá nhân (/my-recipes · MEMBER (Desktop 1280px)): Chuyển tab Recipes <-> Tips tự động cuộn mượt lên đầu trang và đổi nút CTA tương ứng. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite dev/preview build qua API Gateway (:8080) hoặc MSW/axios mock cô lập; localStorage sạch trước mỗi case; cookie HttpOnly refresh token bật withCredentials: true; viewport chuẩn 1280x800 (và 360x800 cho responsive). |
| 6 | **Các bước thực hiện** | 1. Mở ngữ cảnh route='/my-recipes'; role='MEMBER'; viewport=1280x800.<br>2. Thực hiện kịch bản: Chuyển tab Recipes <-> Tips tự động cuộn mượt lên đầu trang và đổi nút CTA tương ứng (activeTab: 'recipes' <-> 'tips').<br>3. Kiểm tra phân quyền route/API, modal state và danh sách hiển thị. |
| 7 | **Dữ liệu để kiểm thử** | context=(route='/my-recipes'; role='MEMBER'; viewport=1280x800); activeTab: 'recipes' <-> 'tips' |
| 8 | **Kết quả mong đợi** | window.scrollTo({ top: 0, behavior: 'smooth' }) kích hoạt; nhãn nút tạo mới đổi khớp tab đang chọn. MEMBER thao tác hợp lệ trên /my-recipes (thuộc cả ContentCreators và TipCreators). |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu ProfilePage.jsx, MyRecipesPage.jsx, ProtectedRoute.jsx, api.js. |

### 137. UI-PROFILE-0137 — Studio cá nhân [/chef · CHEF (Resident Chef Studio)] — Chuyển tab Recipes <-> Tips tự động cuộn mượt lên đầu trang và đổi nút CTA tương ứng [UI-PROFILE-0137]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 137 |
| 2 | **ID/Mã kiểm thử** | UI-PROFILE-0137 |
| 3 | **Tên kiểm thử** | Studio cá nhân [/chef · CHEF (Resident Chef Studio)] — Chuyển tab Recipes <-> Tips tự động cuộn mượt lên đầu trang và đổi nút CTA tương ứng [UI-PROFILE-0137] |
| 4 | **Mô tả kiểm thử** | Kiểm thử trang quản lý nội dung cá nhân (/chef · CHEF (Resident Chef Studio)): Chuyển tab Recipes <-> Tips tự động cuộn mượt lên đầu trang và đổi nút CTA tương ứng. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite dev/preview build qua API Gateway (:8080) hoặc MSW/axios mock cô lập; localStorage sạch trước mỗi case; cookie HttpOnly refresh token bật withCredentials: true; viewport chuẩn 1280x800 (và 360x800 cho responsive). |
| 6 | **Các bước thực hiện** | 1. Mở ngữ cảnh route='/chef'; role='CHEF'; viewport=1280x800.<br>2. Thực hiện kịch bản: Chuyển tab Recipes <-> Tips tự động cuộn mượt lên đầu trang và đổi nút CTA tương ứng (activeTab: 'recipes' <-> 'tips').<br>3. Kiểm tra phân quyền route/API, modal state và danh sách hiển thị. |
| 7 | **Dữ liệu để kiểm thử** | context=(route='/chef'; role='CHEF'; viewport=1280x800); activeTab: 'recipes' <-> 'tips' |
| 8 | **Kết quả mong đợi** | window.scrollTo({ top: 0, behavior: 'smooth' }) kích hoạt; nhãn nút tạo mới đổi khớp tab đang chọn. ProtectedRoute cho phép CHEF truy cập /chef (requiredRole='CHEF,ADMIN') và gắn author là Resident Chef. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu ProfilePage.jsx, MyRecipesPage.jsx, ProtectedRoute.jsx, api.js. |

### 138. UI-PROFILE-0138 — Studio cá nhân [/my-recipes · ADMIN (Quản trị viên)] — Chuyển tab Recipes <-> Tips tự động cuộn mượt lên đầu trang và đổi nút CTA tương ứng [UI-PROFILE-0138]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 138 |
| 2 | **ID/Mã kiểm thử** | UI-PROFILE-0138 |
| 3 | **Tên kiểm thử** | Studio cá nhân [/my-recipes · ADMIN (Quản trị viên)] — Chuyển tab Recipes <-> Tips tự động cuộn mượt lên đầu trang và đổi nút CTA tương ứng [UI-PROFILE-0138] |
| 4 | **Mô tả kiểm thử** | Kiểm thử trang quản lý nội dung cá nhân (/my-recipes · ADMIN (Quản trị viên)): Chuyển tab Recipes <-> Tips tự động cuộn mượt lên đầu trang và đổi nút CTA tương ứng. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite dev/preview build qua API Gateway (:8080) hoặc MSW/axios mock cô lập; localStorage sạch trước mỗi case; cookie HttpOnly refresh token bật withCredentials: true; viewport chuẩn 1280x800 (và 360x800 cho responsive). |
| 6 | **Các bước thực hiện** | 1. Mở ngữ cảnh route='/my-recipes'; role='ADMIN'; viewport=1280x800.<br>2. Thực hiện kịch bản: Chuyển tab Recipes <-> Tips tự động cuộn mượt lên đầu trang và đổi nút CTA tương ứng (activeTab: 'recipes' <-> 'tips').<br>3. Kiểm tra phân quyền route/API, modal state và danh sách hiển thị. |
| 7 | **Dữ liệu để kiểm thử** | context=(route='/my-recipes'; role='ADMIN'; viewport=1280x800); activeTab: 'recipes' <-> 'tips' |
| 8 | **Kết quả mong đợi** | window.scrollTo({ top: 0, behavior: 'smooth' }) kích hoạt; nhãn nút tạo mới đổi khớp tab đang chọn. ADMIN có toàn quyền trên cả tab Recipes lẫn Tips (thuộc cả ContentCreators và TipCreators). |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu ProfilePage.jsx, MyRecipesPage.jsx, ProtectedRoute.jsx, api.js. |

### 139. UI-PROFILE-0139 — Studio cá nhân [/my-recipes · MEMBER (Mobile 360x800)] — Chuyển tab Recipes <-> Tips tự động cuộn mượt lên đầu trang và đổi nút CTA tương ứng [UI-PROFILE-0139]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 139 |
| 2 | **ID/Mã kiểm thử** | UI-PROFILE-0139 |
| 3 | **Tên kiểm thử** | Studio cá nhân [/my-recipes · MEMBER (Mobile 360x800)] — Chuyển tab Recipes <-> Tips tự động cuộn mượt lên đầu trang và đổi nút CTA tương ứng [UI-PROFILE-0139] |
| 4 | **Mô tả kiểm thử** | Kiểm thử trang quản lý nội dung cá nhân (/my-recipes · MEMBER (Mobile 360x800)): Chuyển tab Recipes <-> Tips tự động cuộn mượt lên đầu trang và đổi nút CTA tương ứng. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite dev/preview build qua API Gateway (:8080) hoặc MSW/axios mock cô lập; localStorage sạch trước mỗi case; cookie HttpOnly refresh token bật withCredentials: true; viewport chuẩn 1280x800 (và 360x800 cho responsive). |
| 6 | **Các bước thực hiện** | 1. Mở ngữ cảnh route='/my-recipes'; role='MEMBER'; viewport=360x800.<br>2. Thực hiện kịch bản: Chuyển tab Recipes <-> Tips tự động cuộn mượt lên đầu trang và đổi nút CTA tương ứng (activeTab: 'recipes' <-> 'tips').<br>3. Kiểm tra phân quyền route/API, modal state và danh sách hiển thị. |
| 7 | **Dữ liệu để kiểm thử** | context=(route='/my-recipes'; role='MEMBER'; viewport=360x800); activeTab: 'recipes' <-> 'tips' |
| 8 | **Kết quả mong đợi** | window.scrollTo({ top: 0, behavior: 'smooth' }) kích hoạt; nhãn nút tạo mới đổi khớp tab đang chọn. Trên Mobile 360x800, thanh chuyển tab Recipes/Tips, danh sách thẻ và modal cuộn dọc mượt, không tràn ngang. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu ProfilePage.jsx, MyRecipesPage.jsx, ProtectedRoute.jsx, api.js. |

### 140. UI-PROFILE-0140 — Studio cá nhân [/my-recipes & /chef · Kiểm chứng Phân quyền & Silent Refresh 401] — Chuyển tab Recipes <-> Tips tự động cuộn mượt lên đầu trang và đổi nút CTA tương ứng [UI-PROFILE-0140]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 140 |
| 2 | **ID/Mã kiểm thử** | UI-PROFILE-0140 |
| 3 | **Tên kiểm thử** | Studio cá nhân [/my-recipes & /chef · Kiểm chứng Phân quyền & Silent Refresh 401] — Chuyển tab Recipes <-> Tips tự động cuộn mượt lên đầu trang và đổi nút CTA tương ứng [UI-PROFILE-0140] |
| 4 | **Mô tả kiểm thử** | Kiểm thử trang quản lý nội dung cá nhân (/my-recipes & /chef · Kiểm chứng Phân quyền & Silent Refresh 401): Chuyển tab Recipes <-> Tips tự động cuộn mượt lên đầu trang và đổi nút CTA tương ứng. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite dev/preview build qua API Gateway (:8080) hoặc MSW/axios mock cô lập; localStorage sạch trước mỗi case; cookie HttpOnly refresh token bật withCredentials: true; viewport chuẩn 1280x800 (và 360x800 cho responsive). |
| 6 | **Các bước thực hiện** | 1. Mở ngữ cảnh route='/my-recipes\|/chef'; roleGuard & 401-refresh.<br>2. Thực hiện kịch bản: Chuyển tab Recipes <-> Tips tự động cuộn mượt lên đầu trang và đổi nút CTA tương ứng (activeTab: 'recipes' <-> 'tips').<br>3. Kiểm tra phân quyền route/API, modal state và danh sách hiển thị. |
| 7 | **Dữ liệu để kiểm thử** | context=(route='/my-recipes\|/chef'; roleGuard & 401-refresh); activeTab: 'recipes' <-> 'tips' |
| 8 | **Kết quả mong đợi** | Nếu MEMBER cố mở /chef thì bị ProtectedRoute chặn ngay ở ForbiddenPage (403); còn trên /my-recipes khi JWT hết hạn 401 ở bước 'Chuyển tab Recipes <-> Tips tự động cuộn mượt lên đầu trang và đổi nút CTA tương ứng', interceptor tự gọi /auth/refresh-token 1 lần rồi hoàn tất đúng hành vi: window.scrollTo({ top: 0, behavior: 'smooth' }) kích hoạt; nhãn nút tạo mới đổi khớp tab đang chọn. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu ProfilePage.jsx, MyRecipesPage.jsx, ProtectedRoute.jsx, api.js. |

### 141. UI-PROFILE-0141 — Studio cá nhân [/my-recipes · MEMBER (Desktop 1280px)] — Upload ảnh đại diện công thức thành công qua uploadMediaFile / uploadImage [UI-PROFILE-0141]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 141 |
| 2 | **ID/Mã kiểm thử** | UI-PROFILE-0141 |
| 3 | **Tên kiểm thử** | Studio cá nhân [/my-recipes · MEMBER (Desktop 1280px)] — Upload ảnh đại diện công thức thành công qua uploadMediaFile / uploadImage [UI-PROFILE-0141] |
| 4 | **Mô tả kiểm thử** | Kiểm thử trang quản lý nội dung cá nhân (/my-recipes · MEMBER (Desktop 1280px)): Upload ảnh đại diện công thức thành công qua uploadMediaFile / uploadImage. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite dev/preview build qua API Gateway (:8080) hoặc MSW/axios mock cô lập; localStorage sạch trước mỗi case; cookie HttpOnly refresh token bật withCredentials: true; viewport chuẩn 1280x800 (và 360x800 cho responsive). |
| 6 | **Các bước thực hiện** | 1. Mở ngữ cảnh route='/my-recipes'; role='MEMBER'; viewport=1280x800.<br>2. Thực hiện kịch bản: Upload ảnh đại diện công thức thành công qua uploadMediaFile / uploadImage (file=dish.jpg (image/jpeg, 1.5MB)).<br>3. Kiểm tra phân quyền route/API, modal state và danh sách hiển thị. |
| 7 | **Dữ liệu để kiểm thử** | context=(route='/my-recipes'; role='MEMBER'; viewport=1280x800); file=dish.jpg (image/jpeg, 1.5MB) |
| 8 | **Kết quả mong đợi** | Hoàn tất upload, cập nhật formData.imageUrl bằng HTTPS secureUrl và hiển thị ảnh xem trước qua getSafeMediaUrl. MEMBER thao tác hợp lệ trên /my-recipes (thuộc cả ContentCreators và TipCreators). |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu ProfilePage.jsx, MyRecipesPage.jsx, ProtectedRoute.jsx, api.js. |

### 142. UI-PROFILE-0142 — Studio cá nhân [/chef · CHEF (Resident Chef Studio)] — Upload ảnh đại diện công thức thành công qua uploadMediaFile / uploadImage [UI-PROFILE-0142]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 142 |
| 2 | **ID/Mã kiểm thử** | UI-PROFILE-0142 |
| 3 | **Tên kiểm thử** | Studio cá nhân [/chef · CHEF (Resident Chef Studio)] — Upload ảnh đại diện công thức thành công qua uploadMediaFile / uploadImage [UI-PROFILE-0142] |
| 4 | **Mô tả kiểm thử** | Kiểm thử trang quản lý nội dung cá nhân (/chef · CHEF (Resident Chef Studio)): Upload ảnh đại diện công thức thành công qua uploadMediaFile / uploadImage. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite dev/preview build qua API Gateway (:8080) hoặc MSW/axios mock cô lập; localStorage sạch trước mỗi case; cookie HttpOnly refresh token bật withCredentials: true; viewport chuẩn 1280x800 (và 360x800 cho responsive). |
| 6 | **Các bước thực hiện** | 1. Mở ngữ cảnh route='/chef'; role='CHEF'; viewport=1280x800.<br>2. Thực hiện kịch bản: Upload ảnh đại diện công thức thành công qua uploadMediaFile / uploadImage (file=dish.jpg (image/jpeg, 1.5MB)).<br>3. Kiểm tra phân quyền route/API, modal state và danh sách hiển thị. |
| 7 | **Dữ liệu để kiểm thử** | context=(route='/chef'; role='CHEF'; viewport=1280x800); file=dish.jpg (image/jpeg, 1.5MB) |
| 8 | **Kết quả mong đợi** | Hoàn tất upload, cập nhật formData.imageUrl bằng HTTPS secureUrl và hiển thị ảnh xem trước qua getSafeMediaUrl. ProtectedRoute cho phép CHEF truy cập /chef (requiredRole='CHEF,ADMIN') và gắn author là Resident Chef. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu ProfilePage.jsx, MyRecipesPage.jsx, ProtectedRoute.jsx, api.js. |

### 143. UI-PROFILE-0143 — Studio cá nhân [/my-recipes · ADMIN (Quản trị viên)] — Upload ảnh đại diện công thức thành công qua uploadMediaFile / uploadImage [UI-PROFILE-0143]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 143 |
| 2 | **ID/Mã kiểm thử** | UI-PROFILE-0143 |
| 3 | **Tên kiểm thử** | Studio cá nhân [/my-recipes · ADMIN (Quản trị viên)] — Upload ảnh đại diện công thức thành công qua uploadMediaFile / uploadImage [UI-PROFILE-0143] |
| 4 | **Mô tả kiểm thử** | Kiểm thử trang quản lý nội dung cá nhân (/my-recipes · ADMIN (Quản trị viên)): Upload ảnh đại diện công thức thành công qua uploadMediaFile / uploadImage. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite dev/preview build qua API Gateway (:8080) hoặc MSW/axios mock cô lập; localStorage sạch trước mỗi case; cookie HttpOnly refresh token bật withCredentials: true; viewport chuẩn 1280x800 (và 360x800 cho responsive). |
| 6 | **Các bước thực hiện** | 1. Mở ngữ cảnh route='/my-recipes'; role='ADMIN'; viewport=1280x800.<br>2. Thực hiện kịch bản: Upload ảnh đại diện công thức thành công qua uploadMediaFile / uploadImage (file=dish.jpg (image/jpeg, 1.5MB)).<br>3. Kiểm tra phân quyền route/API, modal state và danh sách hiển thị. |
| 7 | **Dữ liệu để kiểm thử** | context=(route='/my-recipes'; role='ADMIN'; viewport=1280x800); file=dish.jpg (image/jpeg, 1.5MB) |
| 8 | **Kết quả mong đợi** | Hoàn tất upload, cập nhật formData.imageUrl bằng HTTPS secureUrl và hiển thị ảnh xem trước qua getSafeMediaUrl. ADMIN có toàn quyền trên cả tab Recipes lẫn Tips (thuộc cả ContentCreators và TipCreators). |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu ProfilePage.jsx, MyRecipesPage.jsx, ProtectedRoute.jsx, api.js. |

### 144. UI-PROFILE-0144 — Studio cá nhân [/my-recipes · MEMBER (Mobile 360x800)] — Upload ảnh đại diện công thức thành công qua uploadMediaFile / uploadImage [UI-PROFILE-0144]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 144 |
| 2 | **ID/Mã kiểm thử** | UI-PROFILE-0144 |
| 3 | **Tên kiểm thử** | Studio cá nhân [/my-recipes · MEMBER (Mobile 360x800)] — Upload ảnh đại diện công thức thành công qua uploadMediaFile / uploadImage [UI-PROFILE-0144] |
| 4 | **Mô tả kiểm thử** | Kiểm thử trang quản lý nội dung cá nhân (/my-recipes · MEMBER (Mobile 360x800)): Upload ảnh đại diện công thức thành công qua uploadMediaFile / uploadImage. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite dev/preview build qua API Gateway (:8080) hoặc MSW/axios mock cô lập; localStorage sạch trước mỗi case; cookie HttpOnly refresh token bật withCredentials: true; viewport chuẩn 1280x800 (và 360x800 cho responsive). |
| 6 | **Các bước thực hiện** | 1. Mở ngữ cảnh route='/my-recipes'; role='MEMBER'; viewport=360x800.<br>2. Thực hiện kịch bản: Upload ảnh đại diện công thức thành công qua uploadMediaFile / uploadImage (file=dish.jpg (image/jpeg, 1.5MB)).<br>3. Kiểm tra phân quyền route/API, modal state và danh sách hiển thị. |
| 7 | **Dữ liệu để kiểm thử** | context=(route='/my-recipes'; role='MEMBER'; viewport=360x800); file=dish.jpg (image/jpeg, 1.5MB) |
| 8 | **Kết quả mong đợi** | Hoàn tất upload, cập nhật formData.imageUrl bằng HTTPS secureUrl và hiển thị ảnh xem trước qua getSafeMediaUrl. Trên Mobile 360x800, thanh chuyển tab Recipes/Tips, danh sách thẻ và modal cuộn dọc mượt, không tràn ngang. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu ProfilePage.jsx, MyRecipesPage.jsx, ProtectedRoute.jsx, api.js. |

### 145. UI-PROFILE-0145 — Studio cá nhân [/my-recipes & /chef · Kiểm chứng Phân quyền & Silent Refresh 401] — Upload ảnh đại diện công thức thành công qua uploadMediaFile / uploadImage [UI-PROFILE-0145]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 145 |
| 2 | **ID/Mã kiểm thử** | UI-PROFILE-0145 |
| 3 | **Tên kiểm thử** | Studio cá nhân [/my-recipes & /chef · Kiểm chứng Phân quyền & Silent Refresh 401] — Upload ảnh đại diện công thức thành công qua uploadMediaFile / uploadImage [UI-PROFILE-0145] |
| 4 | **Mô tả kiểm thử** | Kiểm thử trang quản lý nội dung cá nhân (/my-recipes & /chef · Kiểm chứng Phân quyền & Silent Refresh 401): Upload ảnh đại diện công thức thành công qua uploadMediaFile / uploadImage. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite dev/preview build qua API Gateway (:8080) hoặc MSW/axios mock cô lập; localStorage sạch trước mỗi case; cookie HttpOnly refresh token bật withCredentials: true; viewport chuẩn 1280x800 (và 360x800 cho responsive). |
| 6 | **Các bước thực hiện** | 1. Mở ngữ cảnh route='/my-recipes\|/chef'; roleGuard & 401-refresh.<br>2. Thực hiện kịch bản: Upload ảnh đại diện công thức thành công qua uploadMediaFile / uploadImage (file=dish.jpg (image/jpeg, 1.5MB)).<br>3. Kiểm tra phân quyền route/API, modal state và danh sách hiển thị. |
| 7 | **Dữ liệu để kiểm thử** | context=(route='/my-recipes\|/chef'; roleGuard & 401-refresh); file=dish.jpg (image/jpeg, 1.5MB) |
| 8 | **Kết quả mong đợi** | Nếu MEMBER cố mở /chef thì bị ProtectedRoute chặn ngay ở ForbiddenPage (403); còn trên /my-recipes khi JWT hết hạn 401 ở bước 'Upload ảnh đại diện công thức thành công qua uploadMediaFile / uploadImage', interceptor tự gọi /auth/refresh-token 1 lần rồi hoàn tất đúng hành vi: Hoàn tất upload, cập nhật formData.imageUrl bằng HTTPS secureUrl và hiển thị ảnh xem trước qua getSafeMediaUrl. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu ProfilePage.jsx, MyRecipesPage.jsx, ProtectedRoute.jsx, api.js. |

### 146. UI-PROFILE-0146 — Studio cá nhân [/my-recipes · MEMBER (Desktop 1280px)] — Upload video hướng dẫn nấu ăn qua RecipeVideoField (3 bước Cloudinary) và lưu vào công thức [UI-PROFILE-0146]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 146 |
| 2 | **ID/Mã kiểm thử** | UI-PROFILE-0146 |
| 3 | **Tên kiểm thử** | Studio cá nhân [/my-recipes · MEMBER (Desktop 1280px)] — Upload video hướng dẫn nấu ăn qua RecipeVideoField (3 bước Cloudinary) và lưu vào công thức [UI-PROFILE-0146] |
| 4 | **Mô tả kiểm thử** | Kiểm thử trang quản lý nội dung cá nhân (/my-recipes · MEMBER (Desktop 1280px)): Upload video hướng dẫn nấu ăn qua RecipeVideoField (3 bước Cloudinary) và lưu vào công thức. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite dev/preview build qua API Gateway (:8080) hoặc MSW/axios mock cô lập; localStorage sạch trước mỗi case; cookie HttpOnly refresh token bật withCredentials: true; viewport chuẩn 1280x800 (và 360x800 cho responsive). |
| 6 | **Các bước thực hiện** | 1. Mở ngữ cảnh route='/my-recipes'; role='MEMBER'; viewport=1280x800.<br>2. Thực hiện kịch bản: Upload video hướng dẫn nấu ăn qua RecipeVideoField (3 bước Cloudinary) và lưu vào công thức (file=demo.mp4 (video/mp4, 12MB)).<br>3. Kiểm tra phân quyền route/API, modal state và danh sách hiển thị. |
| 7 | **Dữ liệu để kiểm thử** | context=(route='/my-recipes'; role='MEMBER'; viewport=1280x800); file=demo.mp4 (video/mp4, 12MB) |
| 8 | **Kết quả mong đợi** | RecipeVideoField hoàn tất ticket -> Cloudinary -> complete, gán videoUrl HTTPS và hiển thị trình phát xem trước. MEMBER thao tác hợp lệ trên /my-recipes (thuộc cả ContentCreators và TipCreators). |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu ProfilePage.jsx, MyRecipesPage.jsx, ProtectedRoute.jsx, api.js. |

### 147. UI-PROFILE-0147 — Studio cá nhân [/chef · CHEF (Resident Chef Studio)] — Upload video hướng dẫn nấu ăn qua RecipeVideoField (3 bước Cloudinary) và lưu vào công thức [UI-PROFILE-0147]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 147 |
| 2 | **ID/Mã kiểm thử** | UI-PROFILE-0147 |
| 3 | **Tên kiểm thử** | Studio cá nhân [/chef · CHEF (Resident Chef Studio)] — Upload video hướng dẫn nấu ăn qua RecipeVideoField (3 bước Cloudinary) và lưu vào công thức [UI-PROFILE-0147] |
| 4 | **Mô tả kiểm thử** | Kiểm thử trang quản lý nội dung cá nhân (/chef · CHEF (Resident Chef Studio)): Upload video hướng dẫn nấu ăn qua RecipeVideoField (3 bước Cloudinary) và lưu vào công thức. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite dev/preview build qua API Gateway (:8080) hoặc MSW/axios mock cô lập; localStorage sạch trước mỗi case; cookie HttpOnly refresh token bật withCredentials: true; viewport chuẩn 1280x800 (và 360x800 cho responsive). |
| 6 | **Các bước thực hiện** | 1. Mở ngữ cảnh route='/chef'; role='CHEF'; viewport=1280x800.<br>2. Thực hiện kịch bản: Upload video hướng dẫn nấu ăn qua RecipeVideoField (3 bước Cloudinary) và lưu vào công thức (file=demo.mp4 (video/mp4, 12MB)).<br>3. Kiểm tra phân quyền route/API, modal state và danh sách hiển thị. |
| 7 | **Dữ liệu để kiểm thử** | context=(route='/chef'; role='CHEF'; viewport=1280x800); file=demo.mp4 (video/mp4, 12MB) |
| 8 | **Kết quả mong đợi** | RecipeVideoField hoàn tất ticket -> Cloudinary -> complete, gán videoUrl HTTPS và hiển thị trình phát xem trước. ProtectedRoute cho phép CHEF truy cập /chef (requiredRole='CHEF,ADMIN') và gắn author là Resident Chef. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu ProfilePage.jsx, MyRecipesPage.jsx, ProtectedRoute.jsx, api.js. |

### 148. UI-PROFILE-0148 — Studio cá nhân [/my-recipes · ADMIN (Quản trị viên)] — Upload video hướng dẫn nấu ăn qua RecipeVideoField (3 bước Cloudinary) và lưu vào công thức [UI-PROFILE-0148]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 148 |
| 2 | **ID/Mã kiểm thử** | UI-PROFILE-0148 |
| 3 | **Tên kiểm thử** | Studio cá nhân [/my-recipes · ADMIN (Quản trị viên)] — Upload video hướng dẫn nấu ăn qua RecipeVideoField (3 bước Cloudinary) và lưu vào công thức [UI-PROFILE-0148] |
| 4 | **Mô tả kiểm thử** | Kiểm thử trang quản lý nội dung cá nhân (/my-recipes · ADMIN (Quản trị viên)): Upload video hướng dẫn nấu ăn qua RecipeVideoField (3 bước Cloudinary) và lưu vào công thức. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite dev/preview build qua API Gateway (:8080) hoặc MSW/axios mock cô lập; localStorage sạch trước mỗi case; cookie HttpOnly refresh token bật withCredentials: true; viewport chuẩn 1280x800 (và 360x800 cho responsive). |
| 6 | **Các bước thực hiện** | 1. Mở ngữ cảnh route='/my-recipes'; role='ADMIN'; viewport=1280x800.<br>2. Thực hiện kịch bản: Upload video hướng dẫn nấu ăn qua RecipeVideoField (3 bước Cloudinary) và lưu vào công thức (file=demo.mp4 (video/mp4, 12MB)).<br>3. Kiểm tra phân quyền route/API, modal state và danh sách hiển thị. |
| 7 | **Dữ liệu để kiểm thử** | context=(route='/my-recipes'; role='ADMIN'; viewport=1280x800); file=demo.mp4 (video/mp4, 12MB) |
| 8 | **Kết quả mong đợi** | RecipeVideoField hoàn tất ticket -> Cloudinary -> complete, gán videoUrl HTTPS và hiển thị trình phát xem trước. ADMIN có toàn quyền trên cả tab Recipes lẫn Tips (thuộc cả ContentCreators và TipCreators). |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu ProfilePage.jsx, MyRecipesPage.jsx, ProtectedRoute.jsx, api.js. |

### 149. UI-PROFILE-0149 — Studio cá nhân [/my-recipes · MEMBER (Mobile 360x800)] — Upload video hướng dẫn nấu ăn qua RecipeVideoField (3 bước Cloudinary) và lưu vào công thức [UI-PROFILE-0149]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 149 |
| 2 | **ID/Mã kiểm thử** | UI-PROFILE-0149 |
| 3 | **Tên kiểm thử** | Studio cá nhân [/my-recipes · MEMBER (Mobile 360x800)] — Upload video hướng dẫn nấu ăn qua RecipeVideoField (3 bước Cloudinary) và lưu vào công thức [UI-PROFILE-0149] |
| 4 | **Mô tả kiểm thử** | Kiểm thử trang quản lý nội dung cá nhân (/my-recipes · MEMBER (Mobile 360x800)): Upload video hướng dẫn nấu ăn qua RecipeVideoField (3 bước Cloudinary) và lưu vào công thức. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite dev/preview build qua API Gateway (:8080) hoặc MSW/axios mock cô lập; localStorage sạch trước mỗi case; cookie HttpOnly refresh token bật withCredentials: true; viewport chuẩn 1280x800 (và 360x800 cho responsive). |
| 6 | **Các bước thực hiện** | 1. Mở ngữ cảnh route='/my-recipes'; role='MEMBER'; viewport=360x800.<br>2. Thực hiện kịch bản: Upload video hướng dẫn nấu ăn qua RecipeVideoField (3 bước Cloudinary) và lưu vào công thức (file=demo.mp4 (video/mp4, 12MB)).<br>3. Kiểm tra phân quyền route/API, modal state và danh sách hiển thị. |
| 7 | **Dữ liệu để kiểm thử** | context=(route='/my-recipes'; role='MEMBER'; viewport=360x800); file=demo.mp4 (video/mp4, 12MB) |
| 8 | **Kết quả mong đợi** | RecipeVideoField hoàn tất ticket -> Cloudinary -> complete, gán videoUrl HTTPS và hiển thị trình phát xem trước. Trên Mobile 360x800, thanh chuyển tab Recipes/Tips, danh sách thẻ và modal cuộn dọc mượt, không tràn ngang. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu ProfilePage.jsx, MyRecipesPage.jsx, ProtectedRoute.jsx, api.js. |

### 150. UI-PROFILE-0150 — Studio cá nhân [/my-recipes & /chef · Kiểm chứng Phân quyền & Silent Refresh 401] — Upload video hướng dẫn nấu ăn qua RecipeVideoField (3 bước Cloudinary) và lưu vào công thức [UI-PROFILE-0150]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 150 |
| 2 | **ID/Mã kiểm thử** | UI-PROFILE-0150 |
| 3 | **Tên kiểm thử** | Studio cá nhân [/my-recipes & /chef · Kiểm chứng Phân quyền & Silent Refresh 401] — Upload video hướng dẫn nấu ăn qua RecipeVideoField (3 bước Cloudinary) và lưu vào công thức [UI-PROFILE-0150] |
| 4 | **Mô tả kiểm thử** | Kiểm thử trang quản lý nội dung cá nhân (/my-recipes & /chef · Kiểm chứng Phân quyền & Silent Refresh 401): Upload video hướng dẫn nấu ăn qua RecipeVideoField (3 bước Cloudinary) và lưu vào công thức. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite dev/preview build qua API Gateway (:8080) hoặc MSW/axios mock cô lập; localStorage sạch trước mỗi case; cookie HttpOnly refresh token bật withCredentials: true; viewport chuẩn 1280x800 (và 360x800 cho responsive). |
| 6 | **Các bước thực hiện** | 1. Mở ngữ cảnh route='/my-recipes\|/chef'; roleGuard & 401-refresh.<br>2. Thực hiện kịch bản: Upload video hướng dẫn nấu ăn qua RecipeVideoField (3 bước Cloudinary) và lưu vào công thức (file=demo.mp4 (video/mp4, 12MB)).<br>3. Kiểm tra phân quyền route/API, modal state và danh sách hiển thị. |
| 7 | **Dữ liệu để kiểm thử** | context=(route='/my-recipes\|/chef'; roleGuard & 401-refresh); file=demo.mp4 (video/mp4, 12MB) |
| 8 | **Kết quả mong đợi** | Nếu MEMBER cố mở /chef thì bị ProtectedRoute chặn ngay ở ForbiddenPage (403); còn trên /my-recipes khi JWT hết hạn 401 ở bước 'Upload video hướng dẫn nấu ăn qua RecipeVideoField (3 bước Cloudinary) và lưu vào công thức', interceptor tự gọi /auth/refresh-token 1 lần rồi hoàn tất đúng hành vi: RecipeVideoField hoàn tất ticket -> Cloudinary -> complete, gán videoUrl HTTPS và hiển thị trình phát xem trước. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu ProfilePage.jsx, MyRecipesPage.jsx, ProtectedRoute.jsx, api.js. |

### 151. UI-PROFILE-0151 — Studio cá nhân [/my-recipes · MEMBER (Desktop 1280px)] — Upload media thất bại (sai định dạng / 413 / 500) hiển thị uploadError và reset input.value [UI-PROFILE-0151]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 151 |
| 2 | **ID/Mã kiểm thử** | UI-PROFILE-0151 |
| 3 | **Tên kiểm thử** | Studio cá nhân [/my-recipes · MEMBER (Desktop 1280px)] — Upload media thất bại (sai định dạng / 413 / 500) hiển thị uploadError và reset input.value [UI-PROFILE-0151] |
| 4 | **Mô tả kiểm thử** | Kiểm thử trang quản lý nội dung cá nhân (/my-recipes · MEMBER (Desktop 1280px)): Upload media thất bại (sai định dạng / 413 / 500) hiển thị uploadError và reset input.value. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite dev/preview build qua API Gateway (:8080) hoặc MSW/axios mock cô lập; localStorage sạch trước mỗi case; cookie HttpOnly refresh token bật withCredentials: true; viewport chuẩn 1280x800 (và 360x800 cho responsive). |
| 6 | **Các bước thực hiện** | 1. Mở ngữ cảnh route='/my-recipes'; role='MEMBER'; viewport=1280x800.<br>2. Thực hiện kịch bản: Upload media thất bại (sai định dạng / 413 / 500) hiển thị uploadError và reset input.value (file lỗi hoặc API upload -> 400).<br>3. Kiểm tra phân quyền route/API, modal state và danh sách hiển thị. |
| 7 | **Dữ liệu để kiểm thử** | context=(route='/my-recipes'; role='MEMBER'; viewport=1280x800); file lỗi hoặc API upload -> 400 |
| 8 | **Kết quả mong đợi** | Hiện thông báo lỗi upload rõ ràng trong modal; input.value='' cho phép chọn lại ngay cùng file. MEMBER thao tác hợp lệ trên /my-recipes (thuộc cả ContentCreators và TipCreators). |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu ProfilePage.jsx, MyRecipesPage.jsx, ProtectedRoute.jsx, api.js. |

### 152. UI-PROFILE-0152 — Studio cá nhân [/chef · CHEF (Resident Chef Studio)] — Upload media thất bại (sai định dạng / 413 / 500) hiển thị uploadError và reset input.value [UI-PROFILE-0152]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 152 |
| 2 | **ID/Mã kiểm thử** | UI-PROFILE-0152 |
| 3 | **Tên kiểm thử** | Studio cá nhân [/chef · CHEF (Resident Chef Studio)] — Upload media thất bại (sai định dạng / 413 / 500) hiển thị uploadError và reset input.value [UI-PROFILE-0152] |
| 4 | **Mô tả kiểm thử** | Kiểm thử trang quản lý nội dung cá nhân (/chef · CHEF (Resident Chef Studio)): Upload media thất bại (sai định dạng / 413 / 500) hiển thị uploadError và reset input.value. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite dev/preview build qua API Gateway (:8080) hoặc MSW/axios mock cô lập; localStorage sạch trước mỗi case; cookie HttpOnly refresh token bật withCredentials: true; viewport chuẩn 1280x800 (và 360x800 cho responsive). |
| 6 | **Các bước thực hiện** | 1. Mở ngữ cảnh route='/chef'; role='CHEF'; viewport=1280x800.<br>2. Thực hiện kịch bản: Upload media thất bại (sai định dạng / 413 / 500) hiển thị uploadError và reset input.value (file lỗi hoặc API upload -> 400).<br>3. Kiểm tra phân quyền route/API, modal state và danh sách hiển thị. |
| 7 | **Dữ liệu để kiểm thử** | context=(route='/chef'; role='CHEF'; viewport=1280x800); file lỗi hoặc API upload -> 400 |
| 8 | **Kết quả mong đợi** | Hiện thông báo lỗi upload rõ ràng trong modal; input.value='' cho phép chọn lại ngay cùng file. ProtectedRoute cho phép CHEF truy cập /chef (requiredRole='CHEF,ADMIN') và gắn author là Resident Chef. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu ProfilePage.jsx, MyRecipesPage.jsx, ProtectedRoute.jsx, api.js. |

### 153. UI-PROFILE-0153 — Studio cá nhân [/my-recipes · ADMIN (Quản trị viên)] — Upload media thất bại (sai định dạng / 413 / 500) hiển thị uploadError và reset input.value [UI-PROFILE-0153]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 153 |
| 2 | **ID/Mã kiểm thử** | UI-PROFILE-0153 |
| 3 | **Tên kiểm thử** | Studio cá nhân [/my-recipes · ADMIN (Quản trị viên)] — Upload media thất bại (sai định dạng / 413 / 500) hiển thị uploadError và reset input.value [UI-PROFILE-0153] |
| 4 | **Mô tả kiểm thử** | Kiểm thử trang quản lý nội dung cá nhân (/my-recipes · ADMIN (Quản trị viên)): Upload media thất bại (sai định dạng / 413 / 500) hiển thị uploadError và reset input.value. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite dev/preview build qua API Gateway (:8080) hoặc MSW/axios mock cô lập; localStorage sạch trước mỗi case; cookie HttpOnly refresh token bật withCredentials: true; viewport chuẩn 1280x800 (và 360x800 cho responsive). |
| 6 | **Các bước thực hiện** | 1. Mở ngữ cảnh route='/my-recipes'; role='ADMIN'; viewport=1280x800.<br>2. Thực hiện kịch bản: Upload media thất bại (sai định dạng / 413 / 500) hiển thị uploadError và reset input.value (file lỗi hoặc API upload -> 400).<br>3. Kiểm tra phân quyền route/API, modal state và danh sách hiển thị. |
| 7 | **Dữ liệu để kiểm thử** | context=(route='/my-recipes'; role='ADMIN'; viewport=1280x800); file lỗi hoặc API upload -> 400 |
| 8 | **Kết quả mong đợi** | Hiện thông báo lỗi upload rõ ràng trong modal; input.value='' cho phép chọn lại ngay cùng file. ADMIN có toàn quyền trên cả tab Recipes lẫn Tips (thuộc cả ContentCreators và TipCreators). |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu ProfilePage.jsx, MyRecipesPage.jsx, ProtectedRoute.jsx, api.js. |

### 154. UI-PROFILE-0154 — Studio cá nhân [/my-recipes · MEMBER (Mobile 360x800)] — Upload media thất bại (sai định dạng / 413 / 500) hiển thị uploadError và reset input.value [UI-PROFILE-0154]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 154 |
| 2 | **ID/Mã kiểm thử** | UI-PROFILE-0154 |
| 3 | **Tên kiểm thử** | Studio cá nhân [/my-recipes · MEMBER (Mobile 360x800)] — Upload media thất bại (sai định dạng / 413 / 500) hiển thị uploadError và reset input.value [UI-PROFILE-0154] |
| 4 | **Mô tả kiểm thử** | Kiểm thử trang quản lý nội dung cá nhân (/my-recipes · MEMBER (Mobile 360x800)): Upload media thất bại (sai định dạng / 413 / 500) hiển thị uploadError và reset input.value. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite dev/preview build qua API Gateway (:8080) hoặc MSW/axios mock cô lập; localStorage sạch trước mỗi case; cookie HttpOnly refresh token bật withCredentials: true; viewport chuẩn 1280x800 (và 360x800 cho responsive). |
| 6 | **Các bước thực hiện** | 1. Mở ngữ cảnh route='/my-recipes'; role='MEMBER'; viewport=360x800.<br>2. Thực hiện kịch bản: Upload media thất bại (sai định dạng / 413 / 500) hiển thị uploadError và reset input.value (file lỗi hoặc API upload -> 400).<br>3. Kiểm tra phân quyền route/API, modal state và danh sách hiển thị. |
| 7 | **Dữ liệu để kiểm thử** | context=(route='/my-recipes'; role='MEMBER'; viewport=360x800); file lỗi hoặc API upload -> 400 |
| 8 | **Kết quả mong đợi** | Hiện thông báo lỗi upload rõ ràng trong modal; input.value='' cho phép chọn lại ngay cùng file. Trên Mobile 360x800, thanh chuyển tab Recipes/Tips, danh sách thẻ và modal cuộn dọc mượt, không tràn ngang. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu ProfilePage.jsx, MyRecipesPage.jsx, ProtectedRoute.jsx, api.js. |

### 155. UI-PROFILE-0155 — Studio cá nhân [/my-recipes & /chef · Kiểm chứng Phân quyền & Silent Refresh 401] — Upload media thất bại (sai định dạng / 413 / 500) hiển thị uploadError và reset input.value [UI-PROFILE-0155]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 155 |
| 2 | **ID/Mã kiểm thử** | UI-PROFILE-0155 |
| 3 | **Tên kiểm thử** | Studio cá nhân [/my-recipes & /chef · Kiểm chứng Phân quyền & Silent Refresh 401] — Upload media thất bại (sai định dạng / 413 / 500) hiển thị uploadError và reset input.value [UI-PROFILE-0155] |
| 4 | **Mô tả kiểm thử** | Kiểm thử trang quản lý nội dung cá nhân (/my-recipes & /chef · Kiểm chứng Phân quyền & Silent Refresh 401): Upload media thất bại (sai định dạng / 413 / 500) hiển thị uploadError và reset input.value. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite dev/preview build qua API Gateway (:8080) hoặc MSW/axios mock cô lập; localStorage sạch trước mỗi case; cookie HttpOnly refresh token bật withCredentials: true; viewport chuẩn 1280x800 (và 360x800 cho responsive). |
| 6 | **Các bước thực hiện** | 1. Mở ngữ cảnh route='/my-recipes\|/chef'; roleGuard & 401-refresh.<br>2. Thực hiện kịch bản: Upload media thất bại (sai định dạng / 413 / 500) hiển thị uploadError và reset input.value (file lỗi hoặc API upload -> 400).<br>3. Kiểm tra phân quyền route/API, modal state và danh sách hiển thị. |
| 7 | **Dữ liệu để kiểm thử** | context=(route='/my-recipes\|/chef'; roleGuard & 401-refresh); file lỗi hoặc API upload -> 400 |
| 8 | **Kết quả mong đợi** | Nếu MEMBER cố mở /chef thì bị ProtectedRoute chặn ngay ở ForbiddenPage (403); còn trên /my-recipes khi JWT hết hạn 401 ở bước 'Upload media thất bại (sai định dạng / 413 / 500) hiển thị uploadError và reset input.value', interceptor tự gọi /auth/refresh-token 1 lần rồi hoàn tất đúng hành vi: Hiện thông báo lỗi upload rõ ràng trong modal; input.value='' cho phép chọn lại ngay cùng file. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu ProfilePage.jsx, MyRecipesPage.jsx, ProtectedRoute.jsx, api.js. |

### 156. UI-PROFILE-0156 — Studio cá nhân [/my-recipes · MEMBER (Desktop 1280px)] — Chặn submit form trong khi ảnh hoặc video đang upload dở (uploadingImage || uploadingVideo) [UI-PROFILE-0156]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 156 |
| 2 | **ID/Mã kiểm thử** | UI-PROFILE-0156 |
| 3 | **Tên kiểm thử** | Studio cá nhân [/my-recipes · MEMBER (Desktop 1280px)] — Chặn submit form trong khi ảnh hoặc video đang upload dở (uploadingImage \|\| uploadingVideo) [UI-PROFILE-0156] |
| 4 | **Mô tả kiểm thử** | Kiểm thử trang quản lý nội dung cá nhân (/my-recipes · MEMBER (Desktop 1280px)): Chặn submit form trong khi ảnh hoặc video đang upload dở (uploadingImage \|\| uploadingVideo). |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite dev/preview build qua API Gateway (:8080) hoặc MSW/axios mock cô lập; localStorage sạch trước mỗi case; cookie HttpOnly refresh token bật withCredentials: true; viewport chuẩn 1280x800 (và 360x800 cho responsive). |
| 6 | **Các bước thực hiện** | 1. Mở ngữ cảnh route='/my-recipes'; role='MEMBER'; viewport=1280x800.<br>2. Thực hiện kịch bản: Chặn submit form trong khi ảnh hoặc video đang upload dở (uploadingImage \|\| uploadingVideo) (uploadingVideo=true -> bấm Save).<br>3. Kiểm tra phân quyền route/API, modal state và danh sách hiển thị. |
| 7 | **Dữ liệu để kiểm thử** | context=(route='/my-recipes'; role='MEMBER'; viewport=1280x800); uploadingVideo=true -> bấm Save |
| 8 | **Kết quả mong đợi** | Hiện 'Wait for media uploads to finish before saving.'; không gọi POST/PUT /api/recipes. MEMBER thao tác hợp lệ trên /my-recipes (thuộc cả ContentCreators và TipCreators). |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu ProfilePage.jsx, MyRecipesPage.jsx, ProtectedRoute.jsx, api.js. |

### 157. UI-PROFILE-0157 — Studio cá nhân [/chef · CHEF (Resident Chef Studio)] — Chặn submit form trong khi ảnh hoặc video đang upload dở (uploadingImage || uploadingVideo) [UI-PROFILE-0157]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 157 |
| 2 | **ID/Mã kiểm thử** | UI-PROFILE-0157 |
| 3 | **Tên kiểm thử** | Studio cá nhân [/chef · CHEF (Resident Chef Studio)] — Chặn submit form trong khi ảnh hoặc video đang upload dở (uploadingImage \|\| uploadingVideo) [UI-PROFILE-0157] |
| 4 | **Mô tả kiểm thử** | Kiểm thử trang quản lý nội dung cá nhân (/chef · CHEF (Resident Chef Studio)): Chặn submit form trong khi ảnh hoặc video đang upload dở (uploadingImage \|\| uploadingVideo). |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite dev/preview build qua API Gateway (:8080) hoặc MSW/axios mock cô lập; localStorage sạch trước mỗi case; cookie HttpOnly refresh token bật withCredentials: true; viewport chuẩn 1280x800 (và 360x800 cho responsive). |
| 6 | **Các bước thực hiện** | 1. Mở ngữ cảnh route='/chef'; role='CHEF'; viewport=1280x800.<br>2. Thực hiện kịch bản: Chặn submit form trong khi ảnh hoặc video đang upload dở (uploadingImage \|\| uploadingVideo) (uploadingVideo=true -> bấm Save).<br>3. Kiểm tra phân quyền route/API, modal state và danh sách hiển thị. |
| 7 | **Dữ liệu để kiểm thử** | context=(route='/chef'; role='CHEF'; viewport=1280x800); uploadingVideo=true -> bấm Save |
| 8 | **Kết quả mong đợi** | Hiện 'Wait for media uploads to finish before saving.'; không gọi POST/PUT /api/recipes. ProtectedRoute cho phép CHEF truy cập /chef (requiredRole='CHEF,ADMIN') và gắn author là Resident Chef. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu ProfilePage.jsx, MyRecipesPage.jsx, ProtectedRoute.jsx, api.js. |

### 158. UI-PROFILE-0158 — Studio cá nhân [/my-recipes · ADMIN (Quản trị viên)] — Chặn submit form trong khi ảnh hoặc video đang upload dở (uploadingImage || uploadingVideo) [UI-PROFILE-0158]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 158 |
| 2 | **ID/Mã kiểm thử** | UI-PROFILE-0158 |
| 3 | **Tên kiểm thử** | Studio cá nhân [/my-recipes · ADMIN (Quản trị viên)] — Chặn submit form trong khi ảnh hoặc video đang upload dở (uploadingImage \|\| uploadingVideo) [UI-PROFILE-0158] |
| 4 | **Mô tả kiểm thử** | Kiểm thử trang quản lý nội dung cá nhân (/my-recipes · ADMIN (Quản trị viên)): Chặn submit form trong khi ảnh hoặc video đang upload dở (uploadingImage \|\| uploadingVideo). |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite dev/preview build qua API Gateway (:8080) hoặc MSW/axios mock cô lập; localStorage sạch trước mỗi case; cookie HttpOnly refresh token bật withCredentials: true; viewport chuẩn 1280x800 (và 360x800 cho responsive). |
| 6 | **Các bước thực hiện** | 1. Mở ngữ cảnh route='/my-recipes'; role='ADMIN'; viewport=1280x800.<br>2. Thực hiện kịch bản: Chặn submit form trong khi ảnh hoặc video đang upload dở (uploadingImage \|\| uploadingVideo) (uploadingVideo=true -> bấm Save).<br>3. Kiểm tra phân quyền route/API, modal state và danh sách hiển thị. |
| 7 | **Dữ liệu để kiểm thử** | context=(route='/my-recipes'; role='ADMIN'; viewport=1280x800); uploadingVideo=true -> bấm Save |
| 8 | **Kết quả mong đợi** | Hiện 'Wait for media uploads to finish before saving.'; không gọi POST/PUT /api/recipes. ADMIN có toàn quyền trên cả tab Recipes lẫn Tips (thuộc cả ContentCreators và TipCreators). |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu ProfilePage.jsx, MyRecipesPage.jsx, ProtectedRoute.jsx, api.js. |

### 159. UI-PROFILE-0159 — Studio cá nhân [/my-recipes · MEMBER (Mobile 360x800)] — Chặn submit form trong khi ảnh hoặc video đang upload dở (uploadingImage || uploadingVideo) [UI-PROFILE-0159]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 159 |
| 2 | **ID/Mã kiểm thử** | UI-PROFILE-0159 |
| 3 | **Tên kiểm thử** | Studio cá nhân [/my-recipes · MEMBER (Mobile 360x800)] — Chặn submit form trong khi ảnh hoặc video đang upload dở (uploadingImage \|\| uploadingVideo) [UI-PROFILE-0159] |
| 4 | **Mô tả kiểm thử** | Kiểm thử trang quản lý nội dung cá nhân (/my-recipes · MEMBER (Mobile 360x800)): Chặn submit form trong khi ảnh hoặc video đang upload dở (uploadingImage \|\| uploadingVideo). |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite dev/preview build qua API Gateway (:8080) hoặc MSW/axios mock cô lập; localStorage sạch trước mỗi case; cookie HttpOnly refresh token bật withCredentials: true; viewport chuẩn 1280x800 (và 360x800 cho responsive). |
| 6 | **Các bước thực hiện** | 1. Mở ngữ cảnh route='/my-recipes'; role='MEMBER'; viewport=360x800.<br>2. Thực hiện kịch bản: Chặn submit form trong khi ảnh hoặc video đang upload dở (uploadingImage \|\| uploadingVideo) (uploadingVideo=true -> bấm Save).<br>3. Kiểm tra phân quyền route/API, modal state và danh sách hiển thị. |
| 7 | **Dữ liệu để kiểm thử** | context=(route='/my-recipes'; role='MEMBER'; viewport=360x800); uploadingVideo=true -> bấm Save |
| 8 | **Kết quả mong đợi** | Hiện 'Wait for media uploads to finish before saving.'; không gọi POST/PUT /api/recipes. Trên Mobile 360x800, thanh chuyển tab Recipes/Tips, danh sách thẻ và modal cuộn dọc mượt, không tràn ngang. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu ProfilePage.jsx, MyRecipesPage.jsx, ProtectedRoute.jsx, api.js. |

### 160. UI-PROFILE-0160 — Studio cá nhân [/my-recipes & /chef · Kiểm chứng Phân quyền & Silent Refresh 401] — Chặn submit form trong khi ảnh hoặc video đang upload dở (uploadingImage || uploadingVideo) [UI-PROFILE-0160]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 160 |
| 2 | **ID/Mã kiểm thử** | UI-PROFILE-0160 |
| 3 | **Tên kiểm thử** | Studio cá nhân [/my-recipes & /chef · Kiểm chứng Phân quyền & Silent Refresh 401] — Chặn submit form trong khi ảnh hoặc video đang upload dở (uploadingImage \|\| uploadingVideo) [UI-PROFILE-0160] |
| 4 | **Mô tả kiểm thử** | Kiểm thử trang quản lý nội dung cá nhân (/my-recipes & /chef · Kiểm chứng Phân quyền & Silent Refresh 401): Chặn submit form trong khi ảnh hoặc video đang upload dở (uploadingImage \|\| uploadingVideo). |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite dev/preview build qua API Gateway (:8080) hoặc MSW/axios mock cô lập; localStorage sạch trước mỗi case; cookie HttpOnly refresh token bật withCredentials: true; viewport chuẩn 1280x800 (và 360x800 cho responsive). |
| 6 | **Các bước thực hiện** | 1. Mở ngữ cảnh route='/my-recipes\|/chef'; roleGuard & 401-refresh.<br>2. Thực hiện kịch bản: Chặn submit form trong khi ảnh hoặc video đang upload dở (uploadingImage \|\| uploadingVideo) (uploadingVideo=true -> bấm Save).<br>3. Kiểm tra phân quyền route/API, modal state và danh sách hiển thị. |
| 7 | **Dữ liệu để kiểm thử** | context=(route='/my-recipes\|/chef'; roleGuard & 401-refresh); uploadingVideo=true -> bấm Save |
| 8 | **Kết quả mong đợi** | Nếu MEMBER cố mở /chef thì bị ProtectedRoute chặn ngay ở ForbiddenPage (403); còn trên /my-recipes khi JWT hết hạn 401 ở bước 'Chặn submit form trong khi ảnh hoặc video đang upload dở (uploadingImage \|\| uploadingVideo)', interceptor tự gọi /auth/refresh-token 1 lần rồi hoàn tất đúng hành vi: Hiện 'Wait for media uploads to finish before saving.'; không gọi POST/PUT /api/recipes. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu ProfilePage.jsx, MyRecipesPage.jsx, ProtectedRoute.jsx, api.js. |

### 161. UI-PROFILE-0161 — Studio cá nhân [/my-recipes · MEMBER (Desktop 1280px)] — Chặn đóng modal bằng phím Escape khi đang submitting hoặc đang upload media [UI-PROFILE-0161]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 161 |
| 2 | **ID/Mã kiểm thử** | UI-PROFILE-0161 |
| 3 | **Tên kiểm thử** | Studio cá nhân [/my-recipes · MEMBER (Desktop 1280px)] — Chặn đóng modal bằng phím Escape khi đang submitting hoặc đang upload media [UI-PROFILE-0161] |
| 4 | **Mô tả kiểm thử** | Kiểm thử trang quản lý nội dung cá nhân (/my-recipes · MEMBER (Desktop 1280px)): Chặn đóng modal bằng phím Escape khi đang submitting hoặc đang upload media. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite dev/preview build qua API Gateway (:8080) hoặc MSW/axios mock cô lập; localStorage sạch trước mỗi case; cookie HttpOnly refresh token bật withCredentials: true; viewport chuẩn 1280x800 (và 360x800 cho responsive). |
| 6 | **Các bước thực hiện** | 1. Mở ngữ cảnh route='/my-recipes'; role='MEMBER'; viewport=1280x800.<br>2. Thực hiện kịch bản: Chặn đóng modal bằng phím Escape khi đang submitting hoặc đang upload media (submitting=true -> nhấn phím Escape).<br>3. Kiểm tra phân quyền route/API, modal state và danh sách hiển thị. |
| 7 | **Dữ liệu để kiểm thử** | context=(route='/my-recipes'; role='MEMBER'; viewport=1280x800); submitting=true -> nhấn phím Escape |
| 8 | **Kết quả mong đợi** | Callback guard trong useDialogAccessibility giữ modal mở để không làm mất tiến trình lưu/upload. MEMBER thao tác hợp lệ trên /my-recipes (thuộc cả ContentCreators và TipCreators). |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu ProfilePage.jsx, MyRecipesPage.jsx, ProtectedRoute.jsx, api.js. |

### 162. UI-PROFILE-0162 — Studio cá nhân [/chef · CHEF (Resident Chef Studio)] — Chặn đóng modal bằng phím Escape khi đang submitting hoặc đang upload media [UI-PROFILE-0162]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 162 |
| 2 | **ID/Mã kiểm thử** | UI-PROFILE-0162 |
| 3 | **Tên kiểm thử** | Studio cá nhân [/chef · CHEF (Resident Chef Studio)] — Chặn đóng modal bằng phím Escape khi đang submitting hoặc đang upload media [UI-PROFILE-0162] |
| 4 | **Mô tả kiểm thử** | Kiểm thử trang quản lý nội dung cá nhân (/chef · CHEF (Resident Chef Studio)): Chặn đóng modal bằng phím Escape khi đang submitting hoặc đang upload media. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite dev/preview build qua API Gateway (:8080) hoặc MSW/axios mock cô lập; localStorage sạch trước mỗi case; cookie HttpOnly refresh token bật withCredentials: true; viewport chuẩn 1280x800 (và 360x800 cho responsive). |
| 6 | **Các bước thực hiện** | 1. Mở ngữ cảnh route='/chef'; role='CHEF'; viewport=1280x800.<br>2. Thực hiện kịch bản: Chặn đóng modal bằng phím Escape khi đang submitting hoặc đang upload media (submitting=true -> nhấn phím Escape).<br>3. Kiểm tra phân quyền route/API, modal state và danh sách hiển thị. |
| 7 | **Dữ liệu để kiểm thử** | context=(route='/chef'; role='CHEF'; viewport=1280x800); submitting=true -> nhấn phím Escape |
| 8 | **Kết quả mong đợi** | Callback guard trong useDialogAccessibility giữ modal mở để không làm mất tiến trình lưu/upload. ProtectedRoute cho phép CHEF truy cập /chef (requiredRole='CHEF,ADMIN') và gắn author là Resident Chef. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu ProfilePage.jsx, MyRecipesPage.jsx, ProtectedRoute.jsx, api.js. |

### 163. UI-PROFILE-0163 — Studio cá nhân [/my-recipes · ADMIN (Quản trị viên)] — Chặn đóng modal bằng phím Escape khi đang submitting hoặc đang upload media [UI-PROFILE-0163]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 163 |
| 2 | **ID/Mã kiểm thử** | UI-PROFILE-0163 |
| 3 | **Tên kiểm thử** | Studio cá nhân [/my-recipes · ADMIN (Quản trị viên)] — Chặn đóng modal bằng phím Escape khi đang submitting hoặc đang upload media [UI-PROFILE-0163] |
| 4 | **Mô tả kiểm thử** | Kiểm thử trang quản lý nội dung cá nhân (/my-recipes · ADMIN (Quản trị viên)): Chặn đóng modal bằng phím Escape khi đang submitting hoặc đang upload media. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite dev/preview build qua API Gateway (:8080) hoặc MSW/axios mock cô lập; localStorage sạch trước mỗi case; cookie HttpOnly refresh token bật withCredentials: true; viewport chuẩn 1280x800 (và 360x800 cho responsive). |
| 6 | **Các bước thực hiện** | 1. Mở ngữ cảnh route='/my-recipes'; role='ADMIN'; viewport=1280x800.<br>2. Thực hiện kịch bản: Chặn đóng modal bằng phím Escape khi đang submitting hoặc đang upload media (submitting=true -> nhấn phím Escape).<br>3. Kiểm tra phân quyền route/API, modal state và danh sách hiển thị. |
| 7 | **Dữ liệu để kiểm thử** | context=(route='/my-recipes'; role='ADMIN'; viewport=1280x800); submitting=true -> nhấn phím Escape |
| 8 | **Kết quả mong đợi** | Callback guard trong useDialogAccessibility giữ modal mở để không làm mất tiến trình lưu/upload. ADMIN có toàn quyền trên cả tab Recipes lẫn Tips (thuộc cả ContentCreators và TipCreators). |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu ProfilePage.jsx, MyRecipesPage.jsx, ProtectedRoute.jsx, api.js. |

### 164. UI-PROFILE-0164 — Studio cá nhân [/my-recipes · MEMBER (Mobile 360x800)] — Chặn đóng modal bằng phím Escape khi đang submitting hoặc đang upload media [UI-PROFILE-0164]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 164 |
| 2 | **ID/Mã kiểm thử** | UI-PROFILE-0164 |
| 3 | **Tên kiểm thử** | Studio cá nhân [/my-recipes · MEMBER (Mobile 360x800)] — Chặn đóng modal bằng phím Escape khi đang submitting hoặc đang upload media [UI-PROFILE-0164] |
| 4 | **Mô tả kiểm thử** | Kiểm thử trang quản lý nội dung cá nhân (/my-recipes · MEMBER (Mobile 360x800)): Chặn đóng modal bằng phím Escape khi đang submitting hoặc đang upload media. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite dev/preview build qua API Gateway (:8080) hoặc MSW/axios mock cô lập; localStorage sạch trước mỗi case; cookie HttpOnly refresh token bật withCredentials: true; viewport chuẩn 1280x800 (và 360x800 cho responsive). |
| 6 | **Các bước thực hiện** | 1. Mở ngữ cảnh route='/my-recipes'; role='MEMBER'; viewport=360x800.<br>2. Thực hiện kịch bản: Chặn đóng modal bằng phím Escape khi đang submitting hoặc đang upload media (submitting=true -> nhấn phím Escape).<br>3. Kiểm tra phân quyền route/API, modal state và danh sách hiển thị. |
| 7 | **Dữ liệu để kiểm thử** | context=(route='/my-recipes'; role='MEMBER'; viewport=360x800); submitting=true -> nhấn phím Escape |
| 8 | **Kết quả mong đợi** | Callback guard trong useDialogAccessibility giữ modal mở để không làm mất tiến trình lưu/upload. Trên Mobile 360x800, thanh chuyển tab Recipes/Tips, danh sách thẻ và modal cuộn dọc mượt, không tràn ngang. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu ProfilePage.jsx, MyRecipesPage.jsx, ProtectedRoute.jsx, api.js. |

### 165. UI-PROFILE-0165 — Studio cá nhân [/my-recipes & /chef · Kiểm chứng Phân quyền & Silent Refresh 401] — Chặn đóng modal bằng phím Escape khi đang submitting hoặc đang upload media [UI-PROFILE-0165]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 165 |
| 2 | **ID/Mã kiểm thử** | UI-PROFILE-0165 |
| 3 | **Tên kiểm thử** | Studio cá nhân [/my-recipes & /chef · Kiểm chứng Phân quyền & Silent Refresh 401] — Chặn đóng modal bằng phím Escape khi đang submitting hoặc đang upload media [UI-PROFILE-0165] |
| 4 | **Mô tả kiểm thử** | Kiểm thử trang quản lý nội dung cá nhân (/my-recipes & /chef · Kiểm chứng Phân quyền & Silent Refresh 401): Chặn đóng modal bằng phím Escape khi đang submitting hoặc đang upload media. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite dev/preview build qua API Gateway (:8080) hoặc MSW/axios mock cô lập; localStorage sạch trước mỗi case; cookie HttpOnly refresh token bật withCredentials: true; viewport chuẩn 1280x800 (và 360x800 cho responsive). |
| 6 | **Các bước thực hiện** | 1. Mở ngữ cảnh route='/my-recipes\|/chef'; roleGuard & 401-refresh.<br>2. Thực hiện kịch bản: Chặn đóng modal bằng phím Escape khi đang submitting hoặc đang upload media (submitting=true -> nhấn phím Escape).<br>3. Kiểm tra phân quyền route/API, modal state và danh sách hiển thị. |
| 7 | **Dữ liệu để kiểm thử** | context=(route='/my-recipes\|/chef'; roleGuard & 401-refresh); submitting=true -> nhấn phím Escape |
| 8 | **Kết quả mong đợi** | Nếu MEMBER cố mở /chef thì bị ProtectedRoute chặn ngay ở ForbiddenPage (403); còn trên /my-recipes khi JWT hết hạn 401 ở bước 'Chặn đóng modal bằng phím Escape khi đang submitting hoặc đang upload media', interceptor tự gọi /auth/refresh-token 1 lần rồi hoàn tất đúng hành vi: Callback guard trong useDialogAccessibility giữ modal mở để không làm mất tiến trình lưu/upload. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu ProfilePage.jsx, MyRecipesPage.jsx, ProtectedRoute.jsx, api.js. |

### 166. UI-PROFILE-0166 — Studio cá nhân [/my-recipes · MEMBER (Desktop 1280px)] — Đóng modal bằng phím Escape khi ở trạng thái rảnh và trả focus về nút mở modal [UI-PROFILE-0166]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 166 |
| 2 | **ID/Mã kiểm thử** | UI-PROFILE-0166 |
| 3 | **Tên kiểm thử** | Studio cá nhân [/my-recipes · MEMBER (Desktop 1280px)] — Đóng modal bằng phím Escape khi ở trạng thái rảnh và trả focus về nút mở modal [UI-PROFILE-0166] |
| 4 | **Mô tả kiểm thử** | Kiểm thử trang quản lý nội dung cá nhân (/my-recipes · MEMBER (Desktop 1280px)): Đóng modal bằng phím Escape khi ở trạng thái rảnh và trả focus về nút mở modal. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite dev/preview build qua API Gateway (:8080) hoặc MSW/axios mock cô lập; localStorage sạch trước mỗi case; cookie HttpOnly refresh token bật withCredentials: true; viewport chuẩn 1280x800 (và 360x800 cho responsive). |
| 6 | **Các bước thực hiện** | 1. Mở ngữ cảnh route='/my-recipes'; role='MEMBER'; viewport=1280x800.<br>2. Thực hiện kịch bản: Đóng modal bằng phím Escape khi ở trạng thái rảnh và trả focus về nút mở modal (modal idle -> nhấn phím Escape).<br>3. Kiểm tra phân quyền route/API, modal state và danh sách hiển thị. |
| 7 | **Dữ liệu để kiểm thử** | context=(route='/my-recipes'; role='MEMBER'; viewport=1280x800); modal idle -> nhấn phím Escape |
| 8 | **Kết quả mong đợi** | Modal đóng sạch sẽ và document.activeElement quay về đúng nút Create/Edit ban đầu. MEMBER thao tác hợp lệ trên /my-recipes (thuộc cả ContentCreators và TipCreators). |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu ProfilePage.jsx, MyRecipesPage.jsx, ProtectedRoute.jsx, api.js. |

### 167. UI-PROFILE-0167 — Studio cá nhân [/chef · CHEF (Resident Chef Studio)] — Đóng modal bằng phím Escape khi ở trạng thái rảnh và trả focus về nút mở modal [UI-PROFILE-0167]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 167 |
| 2 | **ID/Mã kiểm thử** | UI-PROFILE-0167 |
| 3 | **Tên kiểm thử** | Studio cá nhân [/chef · CHEF (Resident Chef Studio)] — Đóng modal bằng phím Escape khi ở trạng thái rảnh và trả focus về nút mở modal [UI-PROFILE-0167] |
| 4 | **Mô tả kiểm thử** | Kiểm thử trang quản lý nội dung cá nhân (/chef · CHEF (Resident Chef Studio)): Đóng modal bằng phím Escape khi ở trạng thái rảnh và trả focus về nút mở modal. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite dev/preview build qua API Gateway (:8080) hoặc MSW/axios mock cô lập; localStorage sạch trước mỗi case; cookie HttpOnly refresh token bật withCredentials: true; viewport chuẩn 1280x800 (và 360x800 cho responsive). |
| 6 | **Các bước thực hiện** | 1. Mở ngữ cảnh route='/chef'; role='CHEF'; viewport=1280x800.<br>2. Thực hiện kịch bản: Đóng modal bằng phím Escape khi ở trạng thái rảnh và trả focus về nút mở modal (modal idle -> nhấn phím Escape).<br>3. Kiểm tra phân quyền route/API, modal state và danh sách hiển thị. |
| 7 | **Dữ liệu để kiểm thử** | context=(route='/chef'; role='CHEF'; viewport=1280x800); modal idle -> nhấn phím Escape |
| 8 | **Kết quả mong đợi** | Modal đóng sạch sẽ và document.activeElement quay về đúng nút Create/Edit ban đầu. ProtectedRoute cho phép CHEF truy cập /chef (requiredRole='CHEF,ADMIN') và gắn author là Resident Chef. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu ProfilePage.jsx, MyRecipesPage.jsx, ProtectedRoute.jsx, api.js. |

### 168. UI-PROFILE-0168 — Studio cá nhân [/my-recipes · ADMIN (Quản trị viên)] — Đóng modal bằng phím Escape khi ở trạng thái rảnh và trả focus về nút mở modal [UI-PROFILE-0168]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 168 |
| 2 | **ID/Mã kiểm thử** | UI-PROFILE-0168 |
| 3 | **Tên kiểm thử** | Studio cá nhân [/my-recipes · ADMIN (Quản trị viên)] — Đóng modal bằng phím Escape khi ở trạng thái rảnh và trả focus về nút mở modal [UI-PROFILE-0168] |
| 4 | **Mô tả kiểm thử** | Kiểm thử trang quản lý nội dung cá nhân (/my-recipes · ADMIN (Quản trị viên)): Đóng modal bằng phím Escape khi ở trạng thái rảnh và trả focus về nút mở modal. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite dev/preview build qua API Gateway (:8080) hoặc MSW/axios mock cô lập; localStorage sạch trước mỗi case; cookie HttpOnly refresh token bật withCredentials: true; viewport chuẩn 1280x800 (và 360x800 cho responsive). |
| 6 | **Các bước thực hiện** | 1. Mở ngữ cảnh route='/my-recipes'; role='ADMIN'; viewport=1280x800.<br>2. Thực hiện kịch bản: Đóng modal bằng phím Escape khi ở trạng thái rảnh và trả focus về nút mở modal (modal idle -> nhấn phím Escape).<br>3. Kiểm tra phân quyền route/API, modal state và danh sách hiển thị. |
| 7 | **Dữ liệu để kiểm thử** | context=(route='/my-recipes'; role='ADMIN'; viewport=1280x800); modal idle -> nhấn phím Escape |
| 8 | **Kết quả mong đợi** | Modal đóng sạch sẽ và document.activeElement quay về đúng nút Create/Edit ban đầu. ADMIN có toàn quyền trên cả tab Recipes lẫn Tips (thuộc cả ContentCreators và TipCreators). |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu ProfilePage.jsx, MyRecipesPage.jsx, ProtectedRoute.jsx, api.js. |

### 169. UI-PROFILE-0169 — Studio cá nhân [/my-recipes · MEMBER (Mobile 360x800)] — Đóng modal bằng phím Escape khi ở trạng thái rảnh và trả focus về nút mở modal [UI-PROFILE-0169]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 169 |
| 2 | **ID/Mã kiểm thử** | UI-PROFILE-0169 |
| 3 | **Tên kiểm thử** | Studio cá nhân [/my-recipes · MEMBER (Mobile 360x800)] — Đóng modal bằng phím Escape khi ở trạng thái rảnh và trả focus về nút mở modal [UI-PROFILE-0169] |
| 4 | **Mô tả kiểm thử** | Kiểm thử trang quản lý nội dung cá nhân (/my-recipes · MEMBER (Mobile 360x800)): Đóng modal bằng phím Escape khi ở trạng thái rảnh và trả focus về nút mở modal. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite dev/preview build qua API Gateway (:8080) hoặc MSW/axios mock cô lập; localStorage sạch trước mỗi case; cookie HttpOnly refresh token bật withCredentials: true; viewport chuẩn 1280x800 (và 360x800 cho responsive). |
| 6 | **Các bước thực hiện** | 1. Mở ngữ cảnh route='/my-recipes'; role='MEMBER'; viewport=360x800.<br>2. Thực hiện kịch bản: Đóng modal bằng phím Escape khi ở trạng thái rảnh và trả focus về nút mở modal (modal idle -> nhấn phím Escape).<br>3. Kiểm tra phân quyền route/API, modal state và danh sách hiển thị. |
| 7 | **Dữ liệu để kiểm thử** | context=(route='/my-recipes'; role='MEMBER'; viewport=360x800); modal idle -> nhấn phím Escape |
| 8 | **Kết quả mong đợi** | Modal đóng sạch sẽ và document.activeElement quay về đúng nút Create/Edit ban đầu. Trên Mobile 360x800, thanh chuyển tab Recipes/Tips, danh sách thẻ và modal cuộn dọc mượt, không tràn ngang. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu ProfilePage.jsx, MyRecipesPage.jsx, ProtectedRoute.jsx, api.js. |

### 170. UI-PROFILE-0170 — Studio cá nhân [/my-recipes & /chef · Kiểm chứng Phân quyền & Silent Refresh 401] — Đóng modal bằng phím Escape khi ở trạng thái rảnh và trả focus về nút mở modal [UI-PROFILE-0170]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 170 |
| 2 | **ID/Mã kiểm thử** | UI-PROFILE-0170 |
| 3 | **Tên kiểm thử** | Studio cá nhân [/my-recipes & /chef · Kiểm chứng Phân quyền & Silent Refresh 401] — Đóng modal bằng phím Escape khi ở trạng thái rảnh và trả focus về nút mở modal [UI-PROFILE-0170] |
| 4 | **Mô tả kiểm thử** | Kiểm thử trang quản lý nội dung cá nhân (/my-recipes & /chef · Kiểm chứng Phân quyền & Silent Refresh 401): Đóng modal bằng phím Escape khi ở trạng thái rảnh và trả focus về nút mở modal. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite dev/preview build qua API Gateway (:8080) hoặc MSW/axios mock cô lập; localStorage sạch trước mỗi case; cookie HttpOnly refresh token bật withCredentials: true; viewport chuẩn 1280x800 (và 360x800 cho responsive). |
| 6 | **Các bước thực hiện** | 1. Mở ngữ cảnh route='/my-recipes\|/chef'; roleGuard & 401-refresh.<br>2. Thực hiện kịch bản: Đóng modal bằng phím Escape khi ở trạng thái rảnh và trả focus về nút mở modal (modal idle -> nhấn phím Escape).<br>3. Kiểm tra phân quyền route/API, modal state và danh sách hiển thị. |
| 7 | **Dữ liệu để kiểm thử** | context=(route='/my-recipes\|/chef'; roleGuard & 401-refresh); modal idle -> nhấn phím Escape |
| 8 | **Kết quả mong đợi** | Nếu MEMBER cố mở /chef thì bị ProtectedRoute chặn ngay ở ForbiddenPage (403); còn trên /my-recipes khi JWT hết hạn 401 ở bước 'Đóng modal bằng phím Escape khi ở trạng thái rảnh và trả focus về nút mở modal', interceptor tự gọi /auth/refresh-token 1 lần rồi hoàn tất đúng hành vi: Modal đóng sạch sẽ và document.activeElement quay về đúng nút Create/Edit ban đầu. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu ProfilePage.jsx, MyRecipesPage.jsx, ProtectedRoute.jsx, api.js. |

### 171. UI-PROFILE-0171 — Studio cá nhân [/my-recipes · MEMBER (Desktop 1280px)] — Validate URL video không an toàn trong RecipeVideoField (http:// hoặc javascript:) [UI-PROFILE-0171]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 171 |
| 2 | **ID/Mã kiểm thử** | UI-PROFILE-0171 |
| 3 | **Tên kiểm thử** | Studio cá nhân [/my-recipes · MEMBER (Desktop 1280px)] — Validate URL video không an toàn trong RecipeVideoField (http:// hoặc javascript:) [UI-PROFILE-0171] |
| 4 | **Mô tả kiểm thử** | Kiểm thử trang quản lý nội dung cá nhân (/my-recipes · MEMBER (Desktop 1280px)): Validate URL video không an toàn trong RecipeVideoField (http:// hoặc javascript:). |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite dev/preview build qua API Gateway (:8080) hoặc MSW/axios mock cô lập; localStorage sạch trước mỗi case; cookie HttpOnly refresh token bật withCredentials: true; viewport chuẩn 1280x800 (và 360x800 cho responsive). |
| 6 | **Các bước thực hiện** | 1. Mở ngữ cảnh route='/my-recipes'; role='MEMBER'; viewport=1280x800.<br>2. Thực hiện kịch bản: Validate URL video không an toàn trong RecipeVideoField (http:// hoặc javascript:) (videoUrl='javascript:alert(1)').<br>3. Kiểm tra phân quyền route/API, modal state và danh sách hiển thị. |
| 7 | **Dữ liệu để kiểm thử** | context=(route='/my-recipes'; role='MEMBER'; viewport=1280x800); videoUrl='javascript:alert(1)' |
| 8 | **Kết quả mong đợi** | isSupportedRecipeVideoUrl chặn submit, báo lỗi định dạng URL video và không gọi API lưu. MEMBER thao tác hợp lệ trên /my-recipes (thuộc cả ContentCreators và TipCreators). |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu ProfilePage.jsx, MyRecipesPage.jsx, ProtectedRoute.jsx, api.js. |

### 172. UI-PROFILE-0172 — Studio cá nhân [/chef · CHEF (Resident Chef Studio)] — Validate URL video không an toàn trong RecipeVideoField (http:// hoặc javascript:) [UI-PROFILE-0172]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 172 |
| 2 | **ID/Mã kiểm thử** | UI-PROFILE-0172 |
| 3 | **Tên kiểm thử** | Studio cá nhân [/chef · CHEF (Resident Chef Studio)] — Validate URL video không an toàn trong RecipeVideoField (http:// hoặc javascript:) [UI-PROFILE-0172] |
| 4 | **Mô tả kiểm thử** | Kiểm thử trang quản lý nội dung cá nhân (/chef · CHEF (Resident Chef Studio)): Validate URL video không an toàn trong RecipeVideoField (http:// hoặc javascript:). |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite dev/preview build qua API Gateway (:8080) hoặc MSW/axios mock cô lập; localStorage sạch trước mỗi case; cookie HttpOnly refresh token bật withCredentials: true; viewport chuẩn 1280x800 (và 360x800 cho responsive). |
| 6 | **Các bước thực hiện** | 1. Mở ngữ cảnh route='/chef'; role='CHEF'; viewport=1280x800.<br>2. Thực hiện kịch bản: Validate URL video không an toàn trong RecipeVideoField (http:// hoặc javascript:) (videoUrl='javascript:alert(1)').<br>3. Kiểm tra phân quyền route/API, modal state và danh sách hiển thị. |
| 7 | **Dữ liệu để kiểm thử** | context=(route='/chef'; role='CHEF'; viewport=1280x800); videoUrl='javascript:alert(1)' |
| 8 | **Kết quả mong đợi** | isSupportedRecipeVideoUrl chặn submit, báo lỗi định dạng URL video và không gọi API lưu. ProtectedRoute cho phép CHEF truy cập /chef (requiredRole='CHEF,ADMIN') và gắn author là Resident Chef. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu ProfilePage.jsx, MyRecipesPage.jsx, ProtectedRoute.jsx, api.js. |

### 173. UI-PROFILE-0173 — Studio cá nhân [/my-recipes · ADMIN (Quản trị viên)] — Validate URL video không an toàn trong RecipeVideoField (http:// hoặc javascript:) [UI-PROFILE-0173]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 173 |
| 2 | **ID/Mã kiểm thử** | UI-PROFILE-0173 |
| 3 | **Tên kiểm thử** | Studio cá nhân [/my-recipes · ADMIN (Quản trị viên)] — Validate URL video không an toàn trong RecipeVideoField (http:// hoặc javascript:) [UI-PROFILE-0173] |
| 4 | **Mô tả kiểm thử** | Kiểm thử trang quản lý nội dung cá nhân (/my-recipes · ADMIN (Quản trị viên)): Validate URL video không an toàn trong RecipeVideoField (http:// hoặc javascript:). |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite dev/preview build qua API Gateway (:8080) hoặc MSW/axios mock cô lập; localStorage sạch trước mỗi case; cookie HttpOnly refresh token bật withCredentials: true; viewport chuẩn 1280x800 (và 360x800 cho responsive). |
| 6 | **Các bước thực hiện** | 1. Mở ngữ cảnh route='/my-recipes'; role='ADMIN'; viewport=1280x800.<br>2. Thực hiện kịch bản: Validate URL video không an toàn trong RecipeVideoField (http:// hoặc javascript:) (videoUrl='javascript:alert(1)').<br>3. Kiểm tra phân quyền route/API, modal state và danh sách hiển thị. |
| 7 | **Dữ liệu để kiểm thử** | context=(route='/my-recipes'; role='ADMIN'; viewport=1280x800); videoUrl='javascript:alert(1)' |
| 8 | **Kết quả mong đợi** | isSupportedRecipeVideoUrl chặn submit, báo lỗi định dạng URL video và không gọi API lưu. ADMIN có toàn quyền trên cả tab Recipes lẫn Tips (thuộc cả ContentCreators và TipCreators). |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu ProfilePage.jsx, MyRecipesPage.jsx, ProtectedRoute.jsx, api.js. |

### 174. UI-PROFILE-0174 — Studio cá nhân [/my-recipes · MEMBER (Mobile 360x800)] — Validate URL video không an toàn trong RecipeVideoField (http:// hoặc javascript:) [UI-PROFILE-0174]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 174 |
| 2 | **ID/Mã kiểm thử** | UI-PROFILE-0174 |
| 3 | **Tên kiểm thử** | Studio cá nhân [/my-recipes · MEMBER (Mobile 360x800)] — Validate URL video không an toàn trong RecipeVideoField (http:// hoặc javascript:) [UI-PROFILE-0174] |
| 4 | **Mô tả kiểm thử** | Kiểm thử trang quản lý nội dung cá nhân (/my-recipes · MEMBER (Mobile 360x800)): Validate URL video không an toàn trong RecipeVideoField (http:// hoặc javascript:). |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite dev/preview build qua API Gateway (:8080) hoặc MSW/axios mock cô lập; localStorage sạch trước mỗi case; cookie HttpOnly refresh token bật withCredentials: true; viewport chuẩn 1280x800 (và 360x800 cho responsive). |
| 6 | **Các bước thực hiện** | 1. Mở ngữ cảnh route='/my-recipes'; role='MEMBER'; viewport=360x800.<br>2. Thực hiện kịch bản: Validate URL video không an toàn trong RecipeVideoField (http:// hoặc javascript:) (videoUrl='javascript:alert(1)').<br>3. Kiểm tra phân quyền route/API, modal state và danh sách hiển thị. |
| 7 | **Dữ liệu để kiểm thử** | context=(route='/my-recipes'; role='MEMBER'; viewport=360x800); videoUrl='javascript:alert(1)' |
| 8 | **Kết quả mong đợi** | isSupportedRecipeVideoUrl chặn submit, báo lỗi định dạng URL video và không gọi API lưu. Trên Mobile 360x800, thanh chuyển tab Recipes/Tips, danh sách thẻ và modal cuộn dọc mượt, không tràn ngang. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu ProfilePage.jsx, MyRecipesPage.jsx, ProtectedRoute.jsx, api.js. |

### 175. UI-PROFILE-0175 — Studio cá nhân [/my-recipes & /chef · Kiểm chứng Phân quyền & Silent Refresh 401] — Validate URL video không an toàn trong RecipeVideoField (http:// hoặc javascript:) [UI-PROFILE-0175]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 175 |
| 2 | **ID/Mã kiểm thử** | UI-PROFILE-0175 |
| 3 | **Tên kiểm thử** | Studio cá nhân [/my-recipes & /chef · Kiểm chứng Phân quyền & Silent Refresh 401] — Validate URL video không an toàn trong RecipeVideoField (http:// hoặc javascript:) [UI-PROFILE-0175] |
| 4 | **Mô tả kiểm thử** | Kiểm thử trang quản lý nội dung cá nhân (/my-recipes & /chef · Kiểm chứng Phân quyền & Silent Refresh 401): Validate URL video không an toàn trong RecipeVideoField (http:// hoặc javascript:). |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite dev/preview build qua API Gateway (:8080) hoặc MSW/axios mock cô lập; localStorage sạch trước mỗi case; cookie HttpOnly refresh token bật withCredentials: true; viewport chuẩn 1280x800 (và 360x800 cho responsive). |
| 6 | **Các bước thực hiện** | 1. Mở ngữ cảnh route='/my-recipes\|/chef'; roleGuard & 401-refresh.<br>2. Thực hiện kịch bản: Validate URL video không an toàn trong RecipeVideoField (http:// hoặc javascript:) (videoUrl='javascript:alert(1)').<br>3. Kiểm tra phân quyền route/API, modal state và danh sách hiển thị. |
| 7 | **Dữ liệu để kiểm thử** | context=(route='/my-recipes\|/chef'; roleGuard & 401-refresh); videoUrl='javascript:alert(1)' |
| 8 | **Kết quả mong đợi** | Nếu MEMBER cố mở /chef thì bị ProtectedRoute chặn ngay ở ForbiddenPage (403); còn trên /my-recipes khi JWT hết hạn 401 ở bước 'Validate URL video không an toàn trong RecipeVideoField (http:// hoặc javascript:)', interceptor tự gọi /auth/refresh-token 1 lần rồi hoàn tất đúng hành vi: isSupportedRecipeVideoUrl chặn submit, báo lỗi định dạng URL video và không gọi API lưu. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu ProfilePage.jsx, MyRecipesPage.jsx, ProtectedRoute.jsx, api.js. |

### 176. UI-PROFILE-0176 — Studio cá nhân [/my-recipes · MEMBER (Desktop 1280px)] — Validation các trường bắt buộc (title, ingredients, cookingProcedure / tip content) khi bỏ trống [UI-PROFILE-0176]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 176 |
| 2 | **ID/Mã kiểm thử** | UI-PROFILE-0176 |
| 3 | **Tên kiểm thử** | Studio cá nhân [/my-recipes · MEMBER (Desktop 1280px)] — Validation các trường bắt buộc (title, ingredients, cookingProcedure / tip content) khi bỏ trống [UI-PROFILE-0176] |
| 4 | **Mô tả kiểm thử** | Kiểm thử trang quản lý nội dung cá nhân (/my-recipes · MEMBER (Desktop 1280px)): Validation các trường bắt buộc (title, ingredients, cookingProcedure / tip content) khi bỏ trống. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite dev/preview build qua API Gateway (:8080) hoặc MSW/axios mock cô lập; localStorage sạch trước mỗi case; cookie HttpOnly refresh token bật withCredentials: true; viewport chuẩn 1280x800 (và 360x800 cho responsive). |
| 6 | **Các bước thực hiện** | 1. Mở ngữ cảnh route='/my-recipes'; role='MEMBER'; viewport=1280x800.<br>2. Thực hiện kịch bản: Validation các trường bắt buộc (title, ingredients, cookingProcedure / tip content) khi bỏ trống (Submit form với title='   ' hoặc ingredients='').<br>3. Kiểm tra phân quyền route/API, modal state và danh sách hiển thị. |
| 7 | **Dữ liệu để kiểm thử** | context=(route='/my-recipes'; role='MEMBER'; viewport=1280x800); Submit form với title='   ' hoặc ingredients='' |
| 8 | **Kết quả mong đợi** | Hiển thị formError tương ứng ngay đầu modal; không gửi request POST/PUT lên backend. MEMBER thao tác hợp lệ trên /my-recipes (thuộc cả ContentCreators và TipCreators). |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu ProfilePage.jsx, MyRecipesPage.jsx, ProtectedRoute.jsx, api.js. |

### 177. UI-PROFILE-0177 — Studio cá nhân [/chef · CHEF (Resident Chef Studio)] — Validation các trường bắt buộc (title, ingredients, cookingProcedure / tip content) khi bỏ trống [UI-PROFILE-0177]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 177 |
| 2 | **ID/Mã kiểm thử** | UI-PROFILE-0177 |
| 3 | **Tên kiểm thử** | Studio cá nhân [/chef · CHEF (Resident Chef Studio)] — Validation các trường bắt buộc (title, ingredients, cookingProcedure / tip content) khi bỏ trống [UI-PROFILE-0177] |
| 4 | **Mô tả kiểm thử** | Kiểm thử trang quản lý nội dung cá nhân (/chef · CHEF (Resident Chef Studio)): Validation các trường bắt buộc (title, ingredients, cookingProcedure / tip content) khi bỏ trống. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite dev/preview build qua API Gateway (:8080) hoặc MSW/axios mock cô lập; localStorage sạch trước mỗi case; cookie HttpOnly refresh token bật withCredentials: true; viewport chuẩn 1280x800 (và 360x800 cho responsive). |
| 6 | **Các bước thực hiện** | 1. Mở ngữ cảnh route='/chef'; role='CHEF'; viewport=1280x800.<br>2. Thực hiện kịch bản: Validation các trường bắt buộc (title, ingredients, cookingProcedure / tip content) khi bỏ trống (Submit form với title='   ' hoặc ingredients='').<br>3. Kiểm tra phân quyền route/API, modal state và danh sách hiển thị. |
| 7 | **Dữ liệu để kiểm thử** | context=(route='/chef'; role='CHEF'; viewport=1280x800); Submit form với title='   ' hoặc ingredients='' |
| 8 | **Kết quả mong đợi** | Hiển thị formError tương ứng ngay đầu modal; không gửi request POST/PUT lên backend. ProtectedRoute cho phép CHEF truy cập /chef (requiredRole='CHEF,ADMIN') và gắn author là Resident Chef. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu ProfilePage.jsx, MyRecipesPage.jsx, ProtectedRoute.jsx, api.js. |

### 178. UI-PROFILE-0178 — Studio cá nhân [/my-recipes · ADMIN (Quản trị viên)] — Validation các trường bắt buộc (title, ingredients, cookingProcedure / tip content) khi bỏ trống [UI-PROFILE-0178]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 178 |
| 2 | **ID/Mã kiểm thử** | UI-PROFILE-0178 |
| 3 | **Tên kiểm thử** | Studio cá nhân [/my-recipes · ADMIN (Quản trị viên)] — Validation các trường bắt buộc (title, ingredients, cookingProcedure / tip content) khi bỏ trống [UI-PROFILE-0178] |
| 4 | **Mô tả kiểm thử** | Kiểm thử trang quản lý nội dung cá nhân (/my-recipes · ADMIN (Quản trị viên)): Validation các trường bắt buộc (title, ingredients, cookingProcedure / tip content) khi bỏ trống. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite dev/preview build qua API Gateway (:8080) hoặc MSW/axios mock cô lập; localStorage sạch trước mỗi case; cookie HttpOnly refresh token bật withCredentials: true; viewport chuẩn 1280x800 (và 360x800 cho responsive). |
| 6 | **Các bước thực hiện** | 1. Mở ngữ cảnh route='/my-recipes'; role='ADMIN'; viewport=1280x800.<br>2. Thực hiện kịch bản: Validation các trường bắt buộc (title, ingredients, cookingProcedure / tip content) khi bỏ trống (Submit form với title='   ' hoặc ingredients='').<br>3. Kiểm tra phân quyền route/API, modal state và danh sách hiển thị. |
| 7 | **Dữ liệu để kiểm thử** | context=(route='/my-recipes'; role='ADMIN'; viewport=1280x800); Submit form với title='   ' hoặc ingredients='' |
| 8 | **Kết quả mong đợi** | Hiển thị formError tương ứng ngay đầu modal; không gửi request POST/PUT lên backend. ADMIN có toàn quyền trên cả tab Recipes lẫn Tips (thuộc cả ContentCreators và TipCreators). |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu ProfilePage.jsx, MyRecipesPage.jsx, ProtectedRoute.jsx, api.js. |

### 179. UI-PROFILE-0179 — Studio cá nhân [/my-recipes · MEMBER (Mobile 360x800)] — Validation các trường bắt buộc (title, ingredients, cookingProcedure / tip content) khi bỏ trống [UI-PROFILE-0179]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 179 |
| 2 | **ID/Mã kiểm thử** | UI-PROFILE-0179 |
| 3 | **Tên kiểm thử** | Studio cá nhân [/my-recipes · MEMBER (Mobile 360x800)] — Validation các trường bắt buộc (title, ingredients, cookingProcedure / tip content) khi bỏ trống [UI-PROFILE-0179] |
| 4 | **Mô tả kiểm thử** | Kiểm thử trang quản lý nội dung cá nhân (/my-recipes · MEMBER (Mobile 360x800)): Validation các trường bắt buộc (title, ingredients, cookingProcedure / tip content) khi bỏ trống. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite dev/preview build qua API Gateway (:8080) hoặc MSW/axios mock cô lập; localStorage sạch trước mỗi case; cookie HttpOnly refresh token bật withCredentials: true; viewport chuẩn 1280x800 (và 360x800 cho responsive). |
| 6 | **Các bước thực hiện** | 1. Mở ngữ cảnh route='/my-recipes'; role='MEMBER'; viewport=360x800.<br>2. Thực hiện kịch bản: Validation các trường bắt buộc (title, ingredients, cookingProcedure / tip content) khi bỏ trống (Submit form với title='   ' hoặc ingredients='').<br>3. Kiểm tra phân quyền route/API, modal state và danh sách hiển thị. |
| 7 | **Dữ liệu để kiểm thử** | context=(route='/my-recipes'; role='MEMBER'; viewport=360x800); Submit form với title='   ' hoặc ingredients='' |
| 8 | **Kết quả mong đợi** | Hiển thị formError tương ứng ngay đầu modal; không gửi request POST/PUT lên backend. Trên Mobile 360x800, thanh chuyển tab Recipes/Tips, danh sách thẻ và modal cuộn dọc mượt, không tràn ngang. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu ProfilePage.jsx, MyRecipesPage.jsx, ProtectedRoute.jsx, api.js. |

### 180. UI-PROFILE-0180 — Studio cá nhân [/my-recipes & /chef · Kiểm chứng Phân quyền & Silent Refresh 401] — Validation các trường bắt buộc (title, ingredients, cookingProcedure / tip content) khi bỏ trống [UI-PROFILE-0180]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 180 |
| 2 | **ID/Mã kiểm thử** | UI-PROFILE-0180 |
| 3 | **Tên kiểm thử** | Studio cá nhân [/my-recipes & /chef · Kiểm chứng Phân quyền & Silent Refresh 401] — Validation các trường bắt buộc (title, ingredients, cookingProcedure / tip content) khi bỏ trống [UI-PROFILE-0180] |
| 4 | **Mô tả kiểm thử** | Kiểm thử trang quản lý nội dung cá nhân (/my-recipes & /chef · Kiểm chứng Phân quyền & Silent Refresh 401): Validation các trường bắt buộc (title, ingredients, cookingProcedure / tip content) khi bỏ trống. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite dev/preview build qua API Gateway (:8080) hoặc MSW/axios mock cô lập; localStorage sạch trước mỗi case; cookie HttpOnly refresh token bật withCredentials: true; viewport chuẩn 1280x800 (và 360x800 cho responsive). |
| 6 | **Các bước thực hiện** | 1. Mở ngữ cảnh route='/my-recipes\|/chef'; roleGuard & 401-refresh.<br>2. Thực hiện kịch bản: Validation các trường bắt buộc (title, ingredients, cookingProcedure / tip content) khi bỏ trống (Submit form với title='   ' hoặc ingredients='').<br>3. Kiểm tra phân quyền route/API, modal state và danh sách hiển thị. |
| 7 | **Dữ liệu để kiểm thử** | context=(route='/my-recipes\|/chef'; roleGuard & 401-refresh); Submit form với title='   ' hoặc ingredients='' |
| 8 | **Kết quả mong đợi** | Nếu MEMBER cố mở /chef thì bị ProtectedRoute chặn ngay ở ForbiddenPage (403); còn trên /my-recipes khi JWT hết hạn 401 ở bước 'Validation các trường bắt buộc (title, ingredients, cookingProcedure / tip content) khi bỏ trống', interceptor tự gọi /auth/refresh-token 1 lần rồi hoàn tất đúng hành vi: Hiển thị formError tương ứng ngay đầu modal; không gửi request POST/PUT lên backend. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu ProfilePage.jsx, MyRecipesPage.jsx, ProtectedRoute.jsx, api.js. |
