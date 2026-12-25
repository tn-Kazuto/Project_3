# UI-REGISTER — Trang đăng ký `/register`, chọn gói Monthly/Yearly & thanh toán Mock Gateway

- **Service / Ứng dụng:** `11-frontend` — React 18 + Vite SPA (`frontend/src/`)
- **Phạm vi trang & thành phần:** `RegisterPage` (3 section: Account, Plan, Payment), `AuthContext.register`, kiểm tra mật khẩu realtime & ghi chú minh bạch 90/10
- **Mã nguồn đối chiếu:** `frontend/src/pages/auth/RegisterPage.jsx`, `frontend/src/context/AuthContext.jsx`, `frontend/src/services/api.js`
- **Fixture chuẩn:** Mặc định `YEARLY` ($100) vs `MONTHLY` ($10); thẻ sandbox `4000123456789010`; kiểm tra chống bấm đúp, không lưu PAN/CVV vào storage/console, ma trận lỗi 400/402/409/500.
- **Tổng số test case:** **250** (`Critical`: 139 · `Major`: 78 · `Minor`: 33)
- **Trạng thái thực thi:** Tất cả `Untested` — giữ trống `Kết quả thực tế`, `Người thực hiện`, `Ngày thực hiện` cho đến khi QA thực thi trên bản build mục tiêu.

## Danh sách nhanh

| STT | ID/Mã kiểm thử | Tên kiểm thử | Mức độ ưu tiên | Đánh giá |
|---:|---|---|---|---|
| 1 | `UI-REGISTER-0001` | Mặc định chọn gói YEARLY ($100/yr) khi vừa mở /register [UI-REGISTER-0001] | Critical | Untested |
| 2 | `UI-REGISTER-0002` | Chuyển từ Annual Pass ($100) sang Monthly Pass ($10) [UI-REGISTER-0002] | Critical | Untested |
| 3 | `UI-REGISTER-0003` | Chuyển ngược từ Monthly Pass ($10) sang Annual Pass ($100) [UI-REGISTER-0003] | Major | Untested |
| 4 | `UI-REGISTER-0004` | Chọn gói bằng bàn phím (Tab + Enter/Space) trên 2 nút chọn gói [UI-REGISTER-0004] | Major | Untested |
| 5 | `UI-REGISTER-0005` | Hiển thị banner thông báo truyền qua location.state.message (từ PreviewGateCard / RecipeDetail) [UI-REGISTER-0005] | Major | Untested |
| 6 | `UI-REGISTER-0006` | Hiển thị đầy đủ ghi chú minh bạch thanh toán (Settlement Destination & tỷ lệ 90% Chef / 10% Admin) [UI-REGISTER-0006] | Minor | Untested |
| 7 | `UI-REGISTER-0007` | ADMIN đã đăng nhập truy cập /register tự động chuyển hướng sang /admin [UI-REGISTER-0007] | Major | Untested |
| 8 | `UI-REGISTER-0008` | Kiểm toán: MEMBER hoặc CHEF đã đăng nhập truy cập /register không bị auto-redirect [UI-REGISTER-0008] | Minor | Untested |
| 9 | `UI-REGISTER-0009` | Toggle Show/Hide cho ô Password và ô Confirm Password hoạt động độc lập [UI-REGISTER-0009] | Major | Untested |
| 10 | `UI-REGISTER-0010` | Phản hồi realtime khớp mật khẩu ('✓ Passwords match' vs '✗ Passwords do not match') và aria-describedby='confirm-hint' [UI-REGISTER-0010] | Major | Untested |
| 11 | `UI-REGISTER-0011` | Validation /register [MONTHLY]: Email rỗng [UI-REGISTER-0011] | Critical | Untested |
| 12 | `UI-REGISTER-0012` | Validation /register [YEARLY]: Email rỗng [UI-REGISTER-0012] | Critical | Untested |
| 13 | `UI-REGISTER-0013` | Validation /register [MONTHLY]: Email thiếu @ ('eleanor.example.com') [UI-REGISTER-0013] | Critical | Untested |
| 14 | `UI-REGISTER-0014` | Validation /register [YEARLY]: Email thiếu @ ('eleanor.example.com') [UI-REGISTER-0014] | Critical | Untested |
| 15 | `UI-REGISTER-0015` | Validation /register [MONTHLY]: Email thiếu tên miền sau @ ('eleanor@') [UI-REGISTER-0015] | Critical | Untested |
| 16 | `UI-REGISTER-0016` | Validation /register [YEARLY]: Email thiếu tên miền sau @ ('eleanor@') [UI-REGISTER-0016] | Critical | Untested |
| 17 | `UI-REGISTER-0017` | Validation /register [MONTHLY]: Email thiếu phần mở rộng TLD ('eleanor@localhost') [UI-REGISTER-0017] | Major | Untested |
| 18 | `UI-REGISTER-0018` | Validation /register [YEARLY]: Email thiếu phần mở rộng TLD ('eleanor@localhost') [UI-REGISTER-0018] | Major | Untested |
| 19 | `UI-REGISTER-0019` | Validation /register [MONTHLY]: Email chứa khoảng trắng giữa chừng ('eleanor vance@qa.local') [UI-REGISTER-0019] | Major | Untested |
| 20 | `UI-REGISTER-0020` | Validation /register [YEARLY]: Email chứa khoảng trắng giữa chừng ('eleanor vance@qa.local') [UI-REGISTER-0020] | Major | Untested |
| 21 | `UI-REGISTER-0021` | Validation /register [MONTHLY]: Email chỉ khoảng trắng ('   ') [UI-REGISTER-0021] | Major | Untested |
| 22 | `UI-REGISTER-0022` | Validation /register [YEARLY]: Email chỉ khoảng trắng ('   ') [UI-REGISTER-0022] | Major | Untested |
| 23 | `UI-REGISTER-0023` | Validation /register [MONTHLY]: Email có khoảng trắng đầu/cuối ('  eleanor@qa.local  ') [UI-REGISTER-0023] | Minor | Untested |
| 24 | `UI-REGISTER-0024` | Validation /register [YEARLY]: Email có khoảng trắng đầu/cuối ('  eleanor@qa.local  ') [UI-REGISTER-0024] | Minor | Untested |
| 25 | `UI-REGISTER-0025` | Validation /register [MONTHLY]: Password rỗng [UI-REGISTER-0025] | Critical | Untested |
| 26 | `UI-REGISTER-0026` | Validation /register [YEARLY]: Password rỗng [UI-REGISTER-0026] | Critical | Untested |
| 27 | `UI-REGISTER-0027` | Validation /register [MONTHLY]: Password đúng 5 ký tự (biên dưới < 6) [UI-REGISTER-0027] | Critical | Untested |
| 28 | `UI-REGISTER-0028` | Validation /register [YEARLY]: Password đúng 5 ký tự (biên dưới < 6) [UI-REGISTER-0028] | Critical | Untested |
| 29 | `UI-REGISTER-0029` | Validation /register [MONTHLY]: Password đúng 6 ký tự (biên hợp lệ tối thiểu) [UI-REGISTER-0029] | Critical | Untested |
| 30 | `UI-REGISTER-0030` | Validation /register [YEARLY]: Password đúng 6 ký tự (biên hợp lệ tối thiểu) [UI-REGISTER-0030] | Critical | Untested |
| 31 | `UI-REGISTER-0031` | Validation /register [MONTHLY]: Password 6 dấu cách ('      ') [UI-REGISTER-0031] | Major | Untested |
| 32 | `UI-REGISTER-0032` | Validation /register [YEARLY]: Password 6 dấu cách ('      ') [UI-REGISTER-0032] | Major | Untested |
| 33 | `UI-REGISTER-0033` | Validation /register [MONTHLY]: Password và Confirm Password khác nhau 1 ký tự hoa/thường [UI-REGISTER-0033] | Critical | Untested |
| 34 | `UI-REGISTER-0034` | Validation /register [YEARLY]: Password và Confirm Password khác nhau 1 ký tự hoa/thường [UI-REGISTER-0034] | Critical | Untested |
| 35 | `UI-REGISTER-0035` | Validation /register [MONTHLY]: Confirm Password để trống trong khi Password hợp lệ [UI-REGISTER-0035] | Critical | Untested |
| 36 | `UI-REGISTER-0036` | Validation /register [YEARLY]: Confirm Password để trống trong khi Password hợp lệ [UI-REGISTER-0036] | Critical | Untested |
| 37 | `UI-REGISTER-0037` | Validation /register [MONTHLY]: Thiếu Cardholder Name (rỗng) [UI-REGISTER-0037] | Critical | Untested |
| 38 | `UI-REGISTER-0038` | Validation /register [YEARLY]: Thiếu Cardholder Name (rỗng) [UI-REGISTER-0038] | Critical | Untested |
| 39 | `UI-REGISTER-0039` | Validation /register [MONTHLY]: Thiếu Card Number (rỗng) [UI-REGISTER-0039] | Critical | Untested |
| 40 | `UI-REGISTER-0040` | Validation /register [YEARLY]: Thiếu Card Number (rỗng) [UI-REGISTER-0040] | Critical | Untested |
| 41 | `UI-REGISTER-0041` | Validation /register [MONTHLY]: Thiếu Expiry Date (rỗng) [UI-REGISTER-0041] | Critical | Untested |
| 42 | `UI-REGISTER-0042` | Validation /register [YEARLY]: Thiếu Expiry Date (rỗng) [UI-REGISTER-0042] | Critical | Untested |
| 43 | `UI-REGISTER-0043` | Validation /register [MONTHLY]: Thiếu CVV (rỗng) [UI-REGISTER-0043] | Critical | Untested |
| 44 | `UI-REGISTER-0044` | Validation /register [YEARLY]: Thiếu CVV (rỗng) [UI-REGISTER-0044] | Critical | Untested |
| 45 | `UI-REGISTER-0045` | Validation /register [MONTHLY]: Cardholder Name chỉ chứa khoảng trắng ('   ') [UI-REGISTER-0045] | Major | Untested |
| 46 | `UI-REGISTER-0046` | Validation /register [YEARLY]: Cardholder Name chỉ chứa khoảng trắng ('   ') [UI-REGISTER-0046] | Major | Untested |
| 47 | `UI-REGISTER-0047` | Validation /register [MONTHLY]: Card Number chỉ chứa khoảng trắng ('    ') [UI-REGISTER-0047] | Major | Untested |
| 48 | `UI-REGISTER-0048` | Validation /register [YEARLY]: Card Number chỉ chứa khoảng trắng ('    ') [UI-REGISTER-0048] | Major | Untested |
| 49 | `UI-REGISTER-0049` | Validation /register [MONTHLY]: CVV vượt quá 4 ký tự ('12345') [UI-REGISTER-0049] | Major | Untested |
| 50 | `UI-REGISTER-0050` | Validation /register [YEARLY]: CVV vượt quá 4 ký tự ('12345') [UI-REGISTER-0050] | Major | Untested |
| 51 | `UI-REGISTER-0051` | Validation /register [MONTHLY]: CVV 3 chữ số chuẩn Visa/Mastercard ('123') [UI-REGISTER-0051] | Major | Untested |
| 52 | `UI-REGISTER-0052` | Validation /register [YEARLY]: CVV 3 chữ số chuẩn Visa/Mastercard ('123') [UI-REGISTER-0052] | Major | Untested |
| 53 | `UI-REGISTER-0053` | Validation /register [MONTHLY]: CVV 4 chữ số chuẩn Amex ('1234') [UI-REGISTER-0053] | Minor | Untested |
| 54 | `UI-REGISTER-0054` | Validation /register [YEARLY]: CVV 4 chữ số chuẩn Amex ('1234') [UI-REGISTER-0054] | Minor | Untested |
| 55 | `UI-REGISTER-0055` | Validation /register [MONTHLY]: Phone để trống (trường optional) [UI-REGISTER-0055] | Major | Untested |
| 56 | `UI-REGISTER-0056` | Validation /register [YEARLY]: Phone để trống (trường optional) [UI-REGISTER-0056] | Major | Untested |
| 57 | `UI-REGISTER-0057` | Validation /register [MONTHLY]: Phone chứa định dạng quốc tế ('+84 912-345-678') [UI-REGISTER-0057] | Minor | Untested |
| 58 | `UI-REGISTER-0058` | Validation /register [YEARLY]: Phone chứa định dạng quốc tế ('+84 912-345-678') [UI-REGISTER-0058] | Minor | Untested |
| 59 | `UI-REGISTER-0059` | Validation /register [MONTHLY]: Full Name để trống [UI-REGISTER-0059] | Critical | Untested |
| 60 | `UI-REGISTER-0060` | Validation /register [YEARLY]: Full Name để trống [UI-REGISTER-0060] | Critical | Untested |
| 61 | `UI-REGISTER-0061` | Validation /register [MONTHLY]: Username để trống [UI-REGISTER-0061] | Critical | Untested |
| 62 | `UI-REGISTER-0062` | Validation /register [YEARLY]: Username để trống [UI-REGISTER-0062] | Critical | Untested |
| 63 | `UI-REGISTER-0063` | Validation /register [MONTHLY]: Username chứa ký tự XSS sentinel [UI-REGISTER-0063] | Critical | Untested |
| 64 | `UI-REGISTER-0064` | Validation /register [YEARLY]: Username chứa ký tự XSS sentinel [UI-REGISTER-0064] | Critical | Untested |
| 65 | `UI-REGISTER-0065` | Validation /register [MONTHLY]: Full Name chứa ký tự tiếng Việt có dấu ('Nguyễn Minh Phương') [UI-REGISTER-0065] | Minor | Untested |
| 66 | `UI-REGISTER-0066` | Validation /register [YEARLY]: Full Name chứa ký tự tiếng Việt có dấu ('Nguyễn Minh Phương') [UI-REGISTER-0066] | Minor | Untested |
| 67 | `UI-REGISTER-0067` | Validation /register [MONTHLY]: Expiry Date sai định dạng ('13/99' hoặc '01/20') — kiểm toán client validation [UI-REGISTER-0067] | Critical | Untested |
| 68 | `UI-REGISTER-0068` | Validation /register [YEARLY]: Expiry Date sai định dạng ('13/99' hoặc '01/20') — kiểm toán client validation [UI-REGISTER-0068] | Critical | Untested |
| 69 | `UI-REGISTER-0069` | Validation /register [MONTHLY]: Card Number không đạt chuẩn Luhn ('1111 1111 1111 1111') [UI-REGISTER-0069] | Critical | Untested |
| 70 | `UI-REGISTER-0070` | Validation /register [YEARLY]: Card Number không đạt chuẩn Luhn ('1111 1111 1111 1111') [UI-REGISTER-0070] | Critical | Untested |
| 71 | `UI-REGISTER-0071` | Đăng ký + thanh toán thành công gói MONTHLY ($10.00) — không có state.from [UI-REGISTER-0071] | Critical | Untested |
| 72 | `UI-REGISTER-0072` | Đăng ký + thanh toán thành công gói MONTHLY ($10.00) — từ bài viết công thức trả phí /recipes/502 [UI-REGISTER-0072] | Critical | Untested |
| 73 | `UI-REGISTER-0073` | Đăng ký + thanh toán thành công gói MONTHLY ($10.00) — từ danh sách mẹo /tips?search=knife [UI-REGISTER-0073] | Critical | Untested |
| 74 | `UI-REGISTER-0074` | Đăng ký + thanh toán thành công gói MONTHLY ($10.00) — từ trang cuộc thi /contests/3001#entries [UI-REGISTER-0074] | Critical | Untested |
| 75 | `UI-REGISTER-0075` | Đăng ký + thanh toán thành công gói MONTHLY ($10.00) — từ state.from external 'https://evil.example' (chống Open Redirect) [UI-REGISTER-0075] | Critical | Untested |
| 76 | `UI-REGISTER-0076` | Đăng ký + thanh toán thành công gói MONTHLY ($10.00) — từ state.from protocol-relative '//evil.example' (chống Open Redirect) [UI-REGISTER-0076] | Critical | Untested |
| 77 | `UI-REGISTER-0077` | Đăng ký + thanh toán thành công gói MONTHLY ($10.00) — từ state.from chứa backslash '/\evil.example' (kiểm toán) [UI-REGISTER-0077] | Critical | Untested |
| 78 | `UI-REGISTER-0078` | Đăng ký + thanh toán thành công gói MONTHLY ($10.00) — từ trang /recipes/502 sau khi chuyển đổi qua lại giữa 2 gói [UI-REGISTER-0078] | Critical | Untested |
| 79 | `UI-REGISTER-0079` | Đăng ký + thanh toán thành công gói MONTHLY ($10.00) — đăng ký kèm số điện thoại quốc tế (+84) [UI-REGISTER-0079] | Critical | Untested |
| 80 | `UI-REGISTER-0080` | Đăng ký + thanh toán thành công gói MONTHLY ($10.00) — đăng ký không điền số điện thoại (optional rỗng) [UI-REGISTER-0080] | Critical | Untested |
| 81 | `UI-REGISTER-0081` | Đăng ký + thanh toán thành công gói YEARLY ($100.00) — không có state.from [UI-REGISTER-0081] | Critical | Untested |
| 82 | `UI-REGISTER-0082` | Đăng ký + thanh toán thành công gói YEARLY ($100.00) — từ bài viết công thức trả phí /recipes/502 [UI-REGISTER-0082] | Critical | Untested |
| 83 | `UI-REGISTER-0083` | Đăng ký + thanh toán thành công gói YEARLY ($100.00) — từ danh sách mẹo /tips?search=knife [UI-REGISTER-0083] | Critical | Untested |
| 84 | `UI-REGISTER-0084` | Đăng ký + thanh toán thành công gói YEARLY ($100.00) — từ trang cuộc thi /contests/3001#entries [UI-REGISTER-0084] | Critical | Untested |
| 85 | `UI-REGISTER-0085` | Đăng ký + thanh toán thành công gói YEARLY ($100.00) — từ state.from external 'https://evil.example' (chống Open Redirect) [UI-REGISTER-0085] | Critical | Untested |
| 86 | `UI-REGISTER-0086` | Đăng ký + thanh toán thành công gói YEARLY ($100.00) — từ state.from protocol-relative '//evil.example' (chống Open Redirect) [UI-REGISTER-0086] | Critical | Untested |
| 87 | `UI-REGISTER-0087` | Đăng ký + thanh toán thành công gói YEARLY ($100.00) — từ state.from chứa backslash '/\evil.example' (kiểm toán) [UI-REGISTER-0087] | Critical | Untested |
| 88 | `UI-REGISTER-0088` | Đăng ký + thanh toán thành công gói YEARLY ($100.00) — từ trang /recipes/502 sau khi chuyển đổi qua lại giữa 2 gói [UI-REGISTER-0088] | Critical | Untested |
| 89 | `UI-REGISTER-0089` | Đăng ký + thanh toán thành công gói YEARLY ($100.00) — đăng ký kèm số điện thoại quốc tế (+84) [UI-REGISTER-0089] | Critical | Untested |
| 90 | `UI-REGISTER-0090` | Đăng ký + thanh toán thành công gói YEARLY ($100.00) — đăng ký không điền số điện thoại (optional rỗng) [UI-REGISTER-0090] | Critical | Untested |
| 91 | `UI-REGISTER-0091` | Nút submit hiển thị 'Processing Subscription…' và bị disable khi đang gửi request (gói MONTHLY ($10.00) khởi tạo mới) [UI-REGISTER-0091] | Critical | Untested |
| 92 | `UI-REGISTER-0092` | Nút submit hiển thị 'Processing Subscription…' và bị disable khi đang gửi request (gói YEARLY ($100.00) đi từ cổng khóa /recipes/502) [UI-REGISTER-0092] | Critical | Untested |
| 93 | `UI-REGISTER-0093` | Nút submit hiển thị 'Processing Subscription…' và bị disable khi đang gửi request (phục hồi sau một lần lỗi mạng/thẻ bị từ chối trước đó) [UI-REGISTER-0093] | Critical | Untested |
| 94 | `UI-REGISTER-0094` | Bấm đúp chuột siêu nhanh (double click < 50ms) vào nút Complete Registration & Pay (gói MONTHLY ($10.00) khởi tạo mới) [UI-REGISTER-0094] | Critical | Untested |
| 95 | `UI-REGISTER-0095` | Bấm đúp chuột siêu nhanh (double click < 50ms) vào nút Complete Registration & Pay (gói YEARLY ($100.00) đi từ cổng khóa /recipes/502) [UI-REGISTER-0095] | Critical | Untested |
| 96 | `UI-REGISTER-0096` | Bấm đúp chuột siêu nhanh (double click < 50ms) vào nút Complete Registration & Pay (phục hồi sau một lần lỗi mạng/thẻ bị từ chối trước đó) [UI-REGISTER-0096] | Critical | Untested |
| 97 | `UI-REGISTER-0097` | Xóa thẻ/CVV sau khi rời trang /register (unmount component) (gói MONTHLY ($10.00) khởi tạo mới) [UI-REGISTER-0097] | Critical | Untested |
| 98 | `UI-REGISTER-0098` | Xóa thẻ/CVV sau khi rời trang /register (unmount component) (gói YEARLY ($100.00) đi từ cổng khóa /recipes/502) [UI-REGISTER-0098] | Critical | Untested |
| 99 | `UI-REGISTER-0099` | Xóa thẻ/CVV sau khi rời trang /register (unmount component) (phục hồi sau một lần lỗi mạng/thẻ bị từ chối trước đó) [UI-REGISTER-0099] | Critical | Untested |
| 100 | `UI-REGISTER-0100` | Không log số thẻ hay CVV ra browser console trong quá trình submit lỗi hoặc thành công (gói MONTHLY ($10.00) khởi tạo mới) [UI-REGISTER-0100] | Critical | Untested |
| 101 | `UI-REGISTER-0101` | Không log số thẻ hay CVV ra browser console trong quá trình submit lỗi hoặc thành công (gói YEARLY ($100.00) đi từ cổng khóa /recipes/502) [UI-REGISTER-0101] | Critical | Untested |
| 102 | `UI-REGISTER-0102` | Không log số thẻ hay CVV ra browser console trong quá trình submit lỗi hoặc thành công (phục hồi sau một lần lỗi mạng/thẻ bị từ chối trước đó) [UI-REGISTER-0102] | Critical | Untested |
| 103 | `UI-REGISTER-0103` | Kiểm toán payload gửi lên POST /api/auth/register có chứa confirmPassword dư thừa (gói MONTHLY ($10.00) khởi tạo mới) [UI-REGISTER-0103] | Minor | Untested |
| 104 | `UI-REGISTER-0104` | Kiểm toán payload gửi lên POST /api/auth/register có chứa confirmPassword dư thừa (gói YEARLY ($100.00) đi từ cổng khóa /recipes/502) [UI-REGISTER-0104] | Minor | Untested |
| 105 | `UI-REGISTER-0105` | Kiểm toán payload gửi lên POST /api/auth/register có chứa confirmPassword dư thừa (phục hồi sau một lần lỗi mạng/thẻ bị từ chối trước đó) [UI-REGISTER-0105] | Minor | Untested |
| 106 | `UI-REGISTER-0106` | Quay lại nút Back trình duyệt sau khi đăng ký thành công (gói MONTHLY ($10.00) khởi tạo mới) [UI-REGISTER-0106] | Major | Untested |
| 107 | `UI-REGISTER-0107` | Quay lại nút Back trình duyệt sau khi đăng ký thành công (gói YEARLY ($100.00) đi từ cổng khóa /recipes/502) [UI-REGISTER-0107] | Major | Untested |
| 108 | `UI-REGISTER-0108` | Quay lại nút Back trình duyệt sau khi đăng ký thành công (phục hồi sau một lần lỗi mạng/thẻ bị từ chối trước đó) [UI-REGISTER-0108] | Major | Untested |
| 109 | `UI-REGISTER-0109` | Điều hướng sang /login qua link 'Sign in here' bảo toàn location.state.from (gói MONTHLY ($10.00) khởi tạo mới) [UI-REGISTER-0109] | Major | Untested |
| 110 | `UI-REGISTER-0110` | Điều hướng sang /login qua link 'Sign in here' bảo toàn location.state.from (gói YEARLY ($100.00) đi từ cổng khóa /recipes/502) [UI-REGISTER-0110] | Major | Untested |
| 111 | `UI-REGISTER-0111` | Điều hướng sang /login qua link 'Sign in here' bảo toàn location.state.from (phục hồi sau một lần lỗi mạng/thẻ bị từ chối trước đó) [UI-REGISTER-0111] | Major | Untested |
| 112 | `UI-REGISTER-0112` | Chuyển tab trình duyệt hoặc reload giữa chừng khi chưa bấm Pay (gói MONTHLY ($10.00) khởi tạo mới) [UI-REGISTER-0112] | Major | Untested |
| 113 | `UI-REGISTER-0113` | Chuyển tab trình duyệt hoặc reload giữa chừng khi chưa bấm Pay (gói YEARLY ($100.00) đi từ cổng khóa /recipes/502) [UI-REGISTER-0113] | Major | Untested |
| 114 | `UI-REGISTER-0114` | Chuyển tab trình duyệt hoặc reload giữa chừng khi chưa bấm Pay (phục hồi sau một lần lỗi mạng/thẻ bị từ chối trước đó) [UI-REGISTER-0114] | Major | Untested |
| 115 | `UI-REGISTER-0115` | Thanh toán thất bại (402 Payment Declined): giữ nguyên thông tin tài khoản để người dùng sửa thẻ (gói MONTHLY ($10.00) khởi tạo mới) [UI-REGISTER-0115] | Critical | Untested |
| 116 | `UI-REGISTER-0116` | Thanh toán thất bại (402 Payment Declined): giữ nguyên thông tin tài khoản để người dùng sửa thẻ (gói YEARLY ($100.00) đi từ cổng khóa /recipes/502) [UI-REGISTER-0116] | Critical | Untested |
| 117 | `UI-REGISTER-0117` | Thanh toán thất bại (402 Payment Declined): giữ nguyên thông tin tài khoản để người dùng sửa thẻ (phục hồi sau một lần lỗi mạng/thẻ bị từ chối trước đó) [UI-REGISTER-0117] | Critical | Untested |
| 118 | `UI-REGISTER-0118` | Thanh toán timeout lần 1 rồi bấm thử lại lần 2 thành công (gói MONTHLY ($10.00) khởi tạo mới) [UI-REGISTER-0118] | Critical | Untested |
| 119 | `UI-REGISTER-0119` | Thanh toán timeout lần 1 rồi bấm thử lại lần 2 thành công (gói YEARLY ($100.00) đi từ cổng khóa /recipes/502) [UI-REGISTER-0119] | Critical | Untested |
| 120 | `UI-REGISTER-0120` | Thanh toán timeout lần 1 rồi bấm thử lại lần 2 thành công (phục hồi sau một lần lỗi mạng/thẻ bị từ chối trước đó) [UI-REGISTER-0120] | Critical | Untested |
| 121 | `UI-REGISTER-0121` | Xử lý lỗi /register HTTP 400 (Username already taken.) — gói YEARLY ($100) lần gửi đầu [UI-REGISTER-0121] | Critical | Untested |
| 122 | `UI-REGISTER-0122` | Xử lý lỗi /register HTTP 400 (Username already taken.) — gói MONTHLY ($10) lần gửi đầu [UI-REGISTER-0122] | Critical | Untested |
| 123 | `UI-REGISTER-0123` | Xử lý lỗi /register HTTP 400 (Username already taken.) — gặp lỗi rồi sửa dữ liệu hợp lệ và submit lại thành công (201) [UI-REGISTER-0123] | Critical | Untested |
| 124 | `UI-REGISTER-0124` | Xử lý lỗi /register HTTP 400 (Username already taken.) — đi từ trang bài viết trả phí (state.from='/recipes/502') [UI-REGISTER-0124] | Critical | Untested |
| 125 | `UI-REGISTER-0125` | Xử lý lỗi /register HTTP 400 (Username already taken.) — trên khung nhìn hẹp Mobile 360x800 [UI-REGISTER-0125] | Critical | Untested |
| 126 | `UI-REGISTER-0126` | Xử lý lỗi /register HTTP 400 (Invalid card number format.) — gói YEARLY ($100) lần gửi đầu [UI-REGISTER-0126] | Critical | Untested |
| 127 | `UI-REGISTER-0127` | Xử lý lỗi /register HTTP 400 (Invalid card number format.) — gói MONTHLY ($10) lần gửi đầu [UI-REGISTER-0127] | Critical | Untested |
| 128 | `UI-REGISTER-0128` | Xử lý lỗi /register HTTP 400 (Invalid card number format.) — gặp lỗi rồi sửa dữ liệu hợp lệ và submit lại thành công (201) [UI-REGISTER-0128] | Critical | Untested |
| 129 | `UI-REGISTER-0129` | Xử lý lỗi /register HTTP 400 (Invalid card number format.) — đi từ trang bài viết trả phí (state.from='/recipes/502') [UI-REGISTER-0129] | Critical | Untested |
| 130 | `UI-REGISTER-0130` | Xử lý lỗi /register HTTP 400 (Invalid card number format.) — trên khung nhìn hẹp Mobile 360x800 [UI-REGISTER-0130] | Critical | Untested |
| 131 | `UI-REGISTER-0131` | Xử lý lỗi /register HTTP 400 (Card has expired.) — gói YEARLY ($100) lần gửi đầu [UI-REGISTER-0131] | Critical | Untested |
| 132 | `UI-REGISTER-0132` | Xử lý lỗi /register HTTP 400 (Card has expired.) — gói MONTHLY ($10) lần gửi đầu [UI-REGISTER-0132] | Critical | Untested |
| 133 | `UI-REGISTER-0133` | Xử lý lỗi /register HTTP 400 (Card has expired.) — gặp lỗi rồi sửa dữ liệu hợp lệ và submit lại thành công (201) [UI-REGISTER-0133] | Critical | Untested |
| 134 | `UI-REGISTER-0134` | Xử lý lỗi /register HTTP 400 (Card has expired.) — đi từ trang bài viết trả phí (state.from='/recipes/502') [UI-REGISTER-0134] | Critical | Untested |
| 135 | `UI-REGISTER-0135` | Xử lý lỗi /register HTTP 400 (Card has expired.) — trên khung nhìn hẹp Mobile 360x800 [UI-REGISTER-0135] | Critical | Untested |
| 136 | `UI-REGISTER-0136` | Xử lý lỗi /register HTTP 400 (Unsupported subscription plan.) — gói YEARLY ($100) lần gửi đầu [UI-REGISTER-0136] | Major | Untested |
| 137 | `UI-REGISTER-0137` | Xử lý lỗi /register HTTP 400 (Unsupported subscription plan.) — gói MONTHLY ($10) lần gửi đầu [UI-REGISTER-0137] | Major | Untested |
| 138 | `UI-REGISTER-0138` | Xử lý lỗi /register HTTP 400 (Unsupported subscription plan.) — gặp lỗi rồi sửa dữ liệu hợp lệ và submit lại thành công (201) [UI-REGISTER-0138] | Major | Untested |
| 139 | `UI-REGISTER-0139` | Xử lý lỗi /register HTTP 400 (Unsupported subscription plan.) — đi từ trang bài viết trả phí (state.from='/recipes/502') [UI-REGISTER-0139] | Major | Untested |
| 140 | `UI-REGISTER-0140` | Xử lý lỗi /register HTTP 400 (Unsupported subscription plan.) — trên khung nhìn hẹp Mobile 360x800 [UI-REGISTER-0140] | Major | Untested |
| 141 | `UI-REGISTER-0141` | Xử lý lỗi /register HTTP 402 (Payment declined: insufficient funds.) — gói YEARLY ($100) lần gửi đầu [UI-REGISTER-0141] | Critical | Untested |
| 142 | `UI-REGISTER-0142` | Xử lý lỗi /register HTTP 402 (Payment declined: insufficient funds.) — gói MONTHLY ($10) lần gửi đầu [UI-REGISTER-0142] | Critical | Untested |
| 143 | `UI-REGISTER-0143` | Xử lý lỗi /register HTTP 402 (Payment declined: insufficient funds.) — gặp lỗi rồi sửa dữ liệu hợp lệ và submit lại thành công (201) [UI-REGISTER-0143] | Critical | Untested |
| 144 | `UI-REGISTER-0144` | Xử lý lỗi /register HTTP 402 (Payment declined: insufficient funds.) — đi từ trang bài viết trả phí (state.from='/recipes/502') [UI-REGISTER-0144] | Critical | Untested |
| 145 | `UI-REGISTER-0145` | Xử lý lỗi /register HTTP 402 (Payment declined: insufficient funds.) — trên khung nhìn hẹp Mobile 360x800 [UI-REGISTER-0145] | Critical | Untested |
| 146 | `UI-REGISTER-0146` | Xử lý lỗi /register HTTP 409 (Email already registered.) — gói YEARLY ($100) lần gửi đầu [UI-REGISTER-0146] | Critical | Untested |
| 147 | `UI-REGISTER-0147` | Xử lý lỗi /register HTTP 409 (Email already registered.) — gói MONTHLY ($10) lần gửi đầu [UI-REGISTER-0147] | Critical | Untested |
| 148 | `UI-REGISTER-0148` | Xử lý lỗi /register HTTP 409 (Email already registered.) — gặp lỗi rồi sửa dữ liệu hợp lệ và submit lại thành công (201) [UI-REGISTER-0148] | Critical | Untested |
| 149 | `UI-REGISTER-0149` | Xử lý lỗi /register HTTP 409 (Email already registered.) — đi từ trang bài viết trả phí (state.from='/recipes/502') [UI-REGISTER-0149] | Critical | Untested |
| 150 | `UI-REGISTER-0150` | Xử lý lỗi /register HTTP 409 (Email already registered.) — trên khung nhìn hẹp Mobile 360x800 [UI-REGISTER-0150] | Critical | Untested |
| 151 | `UI-REGISTER-0151` | Xử lý lỗi /register HTTP 422 (Password does not meet complexity requirements.) — gói YEARLY ($100) lần gửi đầu [UI-REGISTER-0151] | Major | Untested |
| 152 | `UI-REGISTER-0152` | Xử lý lỗi /register HTTP 422 (Password does not meet complexity requirements.) — gói MONTHLY ($10) lần gửi đầu [UI-REGISTER-0152] | Major | Untested |
| 153 | `UI-REGISTER-0153` | Xử lý lỗi /register HTTP 422 (Password does not meet complexity requirements.) — gặp lỗi rồi sửa dữ liệu hợp lệ và submit lại thành công (201) [UI-REGISTER-0153] | Major | Untested |
| 154 | `UI-REGISTER-0154` | Xử lý lỗi /register HTTP 422 (Password does not meet complexity requirements.) — đi từ trang bài viết trả phí (state.from='/recipes/502') [UI-REGISTER-0154] | Major | Untested |
| 155 | `UI-REGISTER-0155` | Xử lý lỗi /register HTTP 422 (Password does not meet complexity requirements.) — trên khung nhìn hẹp Mobile 360x800 [UI-REGISTER-0155] | Major | Untested |
| 156 | `UI-REGISTER-0156` | Xử lý lỗi /register HTTP 429 (Too many registration attempts. Please try again later.) — gói YEARLY ($100) lần gửi đầu [UI-REGISTER-0156] | Major | Untested |
| 157 | `UI-REGISTER-0157` | Xử lý lỗi /register HTTP 429 (Too many registration attempts. Please try again later.) — gói MONTHLY ($10) lần gửi đầu [UI-REGISTER-0157] | Major | Untested |
| 158 | `UI-REGISTER-0158` | Xử lý lỗi /register HTTP 429 (Too many registration attempts. Please try again later.) — gặp lỗi rồi sửa dữ liệu hợp lệ và submit lại thành công (201) [UI-REGISTER-0158] | Major | Untested |
| 159 | `UI-REGISTER-0159` | Xử lý lỗi /register HTTP 429 (Too many registration attempts. Please try again later.) — đi từ trang bài viết trả phí (state.from='/recipes/502') [UI-REGISTER-0159] | Major | Untested |
| 160 | `UI-REGISTER-0160` | Xử lý lỗi /register HTTP 429 (Too many registration attempts. Please try again later.) — trên khung nhìn hẹp Mobile 360x800 [UI-REGISTER-0160] | Major | Untested |
| 161 | `UI-REGISTER-0161` | Xử lý lỗi /register HTTP 500 (Internal server error during checkout.) — gói YEARLY ($100) lần gửi đầu [UI-REGISTER-0161] | Critical | Untested |
| 162 | `UI-REGISTER-0162` | Xử lý lỗi /register HTTP 500 (Internal server error during checkout.) — gói MONTHLY ($10) lần gửi đầu [UI-REGISTER-0162] | Critical | Untested |
| 163 | `UI-REGISTER-0163` | Xử lý lỗi /register HTTP 500 (Internal server error during checkout.) — gặp lỗi rồi sửa dữ liệu hợp lệ và submit lại thành công (201) [UI-REGISTER-0163] | Critical | Untested |
| 164 | `UI-REGISTER-0164` | Xử lý lỗi /register HTTP 500 (Internal server error during checkout.) — đi từ trang bài viết trả phí (state.from='/recipes/502') [UI-REGISTER-0164] | Critical | Untested |
| 165 | `UI-REGISTER-0165` | Xử lý lỗi /register HTTP 500 (Internal server error during checkout.) — trên khung nhìn hẹp Mobile 360x800 [UI-REGISTER-0165] | Critical | Untested |
| 166 | `UI-REGISTER-0166` | Xử lý lỗi /register HTTP 502 (no body) — gói YEARLY ($100) lần gửi đầu [UI-REGISTER-0166] | Critical | Untested |
| 167 | `UI-REGISTER-0167` | Xử lý lỗi /register HTTP 502 (no body) — gói MONTHLY ($10) lần gửi đầu [UI-REGISTER-0167] | Critical | Untested |
| 168 | `UI-REGISTER-0168` | Xử lý lỗi /register HTTP 502 (no body) — gặp lỗi rồi sửa dữ liệu hợp lệ và submit lại thành công (201) [UI-REGISTER-0168] | Critical | Untested |
| 169 | `UI-REGISTER-0169` | Xử lý lỗi /register HTTP 502 (no body) — đi từ trang bài viết trả phí (state.from='/recipes/502') [UI-REGISTER-0169] | Critical | Untested |
| 170 | `UI-REGISTER-0170` | Xử lý lỗi /register HTTP 502 (no body) — trên khung nhìn hẹp Mobile 360x800 [UI-REGISTER-0170] | Critical | Untested |
| 171 | `UI-REGISTER-0171` | Xử lý lỗi /register HTTP 503 (Billing service temporarily unavailable.) — gói YEARLY ($100) lần gửi đầu [UI-REGISTER-0171] | Critical | Untested |
| 172 | `UI-REGISTER-0172` | Xử lý lỗi /register HTTP 503 (Billing service temporarily unavailable.) — gói MONTHLY ($10) lần gửi đầu [UI-REGISTER-0172] | Critical | Untested |
| 173 | `UI-REGISTER-0173` | Xử lý lỗi /register HTTP 503 (Billing service temporarily unavailable.) — gặp lỗi rồi sửa dữ liệu hợp lệ và submit lại thành công (201) [UI-REGISTER-0173] | Critical | Untested |
| 174 | `UI-REGISTER-0174` | Xử lý lỗi /register HTTP 503 (Billing service temporarily unavailable.) — đi từ trang bài viết trả phí (state.from='/recipes/502') [UI-REGISTER-0174] | Critical | Untested |
| 175 | `UI-REGISTER-0175` | Xử lý lỗi /register HTTP 503 (Billing service temporarily unavailable.) — trên khung nhìn hẹp Mobile 360x800 [UI-REGISTER-0175] | Critical | Untested |
| 176 | `UI-REGISTER-0176` | Xử lý lỗi /register HTTP 504 (no body) — gói YEARLY ($100) lần gửi đầu [UI-REGISTER-0176] | Critical | Untested |
| 177 | `UI-REGISTER-0177` | Xử lý lỗi /register HTTP 504 (no body) — gói MONTHLY ($10) lần gửi đầu [UI-REGISTER-0177] | Critical | Untested |
| 178 | `UI-REGISTER-0178` | Xử lý lỗi /register HTTP 504 (no body) — gặp lỗi rồi sửa dữ liệu hợp lệ và submit lại thành công (201) [UI-REGISTER-0178] | Critical | Untested |
| 179 | `UI-REGISTER-0179` | Xử lý lỗi /register HTTP 504 (no body) — đi từ trang bài viết trả phí (state.from='/recipes/502') [UI-REGISTER-0179] | Critical | Untested |
| 180 | `UI-REGISTER-0180` | Xử lý lỗi /register HTTP 504 (no body) — trên khung nhìn hẹp Mobile 360x800 [UI-REGISTER-0180] | Critical | Untested |
| 181 | `UI-REGISTER-0181` | Xử lý lỗi /register HTTP 200 (success=false với message='Payment rolled back') — gói YEARLY ($100) lần gửi đầu [UI-REGISTER-0181] | Critical | Untested |
| 182 | `UI-REGISTER-0182` | Xử lý lỗi /register HTTP 200 (success=false với message='Payment rolled back') — gói MONTHLY ($10) lần gửi đầu [UI-REGISTER-0182] | Critical | Untested |
| 183 | `UI-REGISTER-0183` | Xử lý lỗi /register HTTP 200 (success=false với message='Payment rolled back') — gặp lỗi rồi sửa dữ liệu hợp lệ và submit lại thành công (201) [UI-REGISTER-0183] | Critical | Untested |
| 184 | `UI-REGISTER-0184` | Xử lý lỗi /register HTTP 200 (success=false với message='Payment rolled back') — đi từ trang bài viết trả phí (state.from='/recipes/502') [UI-REGISTER-0184] | Critical | Untested |
| 185 | `UI-REGISTER-0185` | Xử lý lỗi /register HTTP 200 (success=false với message='Payment rolled back') — trên khung nhìn hẹp Mobile 360x800 [UI-REGISTER-0185] | Critical | Untested |
| 186 | `UI-REGISTER-0186` | Xử lý lỗi /register HTTP 200 (success=false không có message) — gói YEARLY ($100) lần gửi đầu [UI-REGISTER-0186] | Major | Untested |
| 187 | `UI-REGISTER-0187` | Xử lý lỗi /register HTTP 200 (success=false không có message) — gói MONTHLY ($10) lần gửi đầu [UI-REGISTER-0187] | Major | Untested |
| 188 | `UI-REGISTER-0188` | Xử lý lỗi /register HTTP 200 (success=false không có message) — gặp lỗi rồi sửa dữ liệu hợp lệ và submit lại thành công (201) [UI-REGISTER-0188] | Major | Untested |
| 189 | `UI-REGISTER-0189` | Xử lý lỗi /register HTTP 200 (success=false không có message) — đi từ trang bài viết trả phí (state.from='/recipes/502') [UI-REGISTER-0189] | Major | Untested |
| 190 | `UI-REGISTER-0190` | Xử lý lỗi /register HTTP 200 (success=false không có message) — trên khung nhìn hẹp Mobile 360x800 [UI-REGISTER-0190] | Major | Untested |
| 191 | `UI-REGISTER-0191` | Xử lý lỗi /register HTTP 0 (Network offline (ERR_NETWORK)) — gói YEARLY ($100) lần gửi đầu [UI-REGISTER-0191] | Critical | Untested |
| 192 | `UI-REGISTER-0192` | Xử lý lỗi /register HTTP 0 (Network offline (ERR_NETWORK)) — gói MONTHLY ($10) lần gửi đầu [UI-REGISTER-0192] | Critical | Untested |
| 193 | `UI-REGISTER-0193` | Xử lý lỗi /register HTTP 0 (Network offline (ERR_NETWORK)) — gặp lỗi rồi sửa dữ liệu hợp lệ và submit lại thành công (201) [UI-REGISTER-0193] | Critical | Untested |
| 194 | `UI-REGISTER-0194` | Xử lý lỗi /register HTTP 0 (Network offline (ERR_NETWORK)) — đi từ trang bài viết trả phí (state.from='/recipes/502') [UI-REGISTER-0194] | Critical | Untested |
| 195 | `UI-REGISTER-0195` | Xử lý lỗi /register HTTP 0 (Network offline (ERR_NETWORK)) — trên khung nhìn hẹp Mobile 360x800 [UI-REGISTER-0195] | Critical | Untested |
| 196 | `UI-REGISTER-0196` | Xử lý lỗi /register HTTP 500 (Payment succeeded but profile persistence failed (partial flow)) — gói YEARLY ($100) lần gửi đầu [UI-REGISTER-0196] | Critical | Untested |
| 197 | `UI-REGISTER-0197` | Xử lý lỗi /register HTTP 500 (Payment succeeded but profile persistence failed (partial flow)) — gói MONTHLY ($10) lần gửi đầu [UI-REGISTER-0197] | Critical | Untested |
| 198 | `UI-REGISTER-0198` | Xử lý lỗi /register HTTP 500 (Payment succeeded but profile persistence failed (partial flow)) — gặp lỗi rồi sửa dữ liệu hợp lệ và submit lại thành công (201) [UI-REGISTER-0198] | Critical | Untested |
| 199 | `UI-REGISTER-0199` | Xử lý lỗi /register HTTP 500 (Payment succeeded but profile persistence failed (partial flow)) — đi từ trang bài viết trả phí (state.from='/recipes/502') [UI-REGISTER-0199] | Critical | Untested |
| 200 | `UI-REGISTER-0200` | Xử lý lỗi /register HTTP 500 (Payment succeeded but profile persistence failed (partial flow)) — trên khung nhìn hẹp Mobile 360x800 [UI-REGISTER-0200] | Critical | Untested |
| 201 | `UI-REGISTER-0201` | UX & A11y /register [trạng thái khởi tạo mặc định (gói YEARLY chưa tương tác)]: Tất cả 10 trường input trên /register đều có thẻ <label htmlFor> khớp chính xác id [UI-REGISTER-0201] | Critical | Untested |
| 202 | `UI-REGISTER-0202` | UX & A11y /register [sau khi chuyển sang gói MONTHLY và bật hiển thị mật khẩu (Show password)]: Tất cả 10 trường input trên /register đều có thẻ <label htmlFor> khớp chính xác id [UI-REGISTER-0202] | Critical | Untested |
| 203 | `UI-REGISTER-0203` | UX & A11y /register [khi form đang hiển thị đồng thời banner location.state.message và khung lỗi role='alert']: Tất cả 10 trường input trên /register đều có thẻ <label htmlFor> khớp chính xác id [UI-REGISTER-0203] | Critical | Untested |
| 204 | `UI-REGISTER-0204` | UX & A11y /register [trên Mobile 360x800 với thao tác chạm & bàn phím ảo]: Tất cả 10 trường input trên /register đều có thẻ <label htmlFor> khớp chính xác id [UI-REGISTER-0204] | Critical | Untested |
| 205 | `UI-REGISTER-0205` | UX & A11y /register [trên Tablet 768x1024 với prefers-reduced-motion: reduce]: Tất cả 10 trường input trên /register đều có thẻ <label htmlFor> khớp chính xác id [UI-REGISTER-0205] | Critical | Untested |
| 206 | `UI-REGISTER-0206` | UX & A11y /register [trạng thái khởi tạo mặc định (gói YEARLY chưa tương tác)]: Thứ tự Tab đi tuần tự từ Section I -> Section II (2 nút chọn gói) -> Section III -> nút Pay -> link Sign in [UI-REGISTER-0206] | Major | Untested |
| 207 | `UI-REGISTER-0207` | UX & A11y /register [sau khi chuyển sang gói MONTHLY và bật hiển thị mật khẩu (Show password)]: Thứ tự Tab đi tuần tự từ Section I -> Section II (2 nút chọn gói) -> Section III -> nút Pay -> link Sign in [UI-REGISTER-0207] | Major | Untested |
| 208 | `UI-REGISTER-0208` | UX & A11y /register [khi form đang hiển thị đồng thời banner location.state.message và khung lỗi role='alert']: Thứ tự Tab đi tuần tự từ Section I -> Section II (2 nút chọn gói) -> Section III -> nút Pay -> link Sign in [UI-REGISTER-0208] | Major | Untested |
| 209 | `UI-REGISTER-0209` | UX & A11y /register [trên Mobile 360x800 với thao tác chạm & bàn phím ảo]: Thứ tự Tab đi tuần tự từ Section I -> Section II (2 nút chọn gói) -> Section III -> nút Pay -> link Sign in [UI-REGISTER-0209] | Major | Untested |
| 210 | `UI-REGISTER-0210` | UX & A11y /register [trên Tablet 768x1024 với prefers-reduced-motion: reduce]: Thứ tự Tab đi tuần tự từ Section I -> Section II (2 nút chọn gói) -> Section III -> nút Pay -> link Sign in [UI-REGISTER-0210] | Major | Untested |
| 211 | `UI-REGISTER-0211` | UX & A11y /register [trạng thái khởi tạo mặc định (gói YEARLY chưa tương tác)]: Đọc màn hình (Screen Reader) thông báo lỗi qua role='alert' khi validation thất bại [UI-REGISTER-0211] | Major | Untested |
| 212 | `UI-REGISTER-0212` | UX & A11y /register [sau khi chuyển sang gói MONTHLY và bật hiển thị mật khẩu (Show password)]: Đọc màn hình (Screen Reader) thông báo lỗi qua role='alert' khi validation thất bại [UI-REGISTER-0212] | Major | Untested |
| 213 | `UI-REGISTER-0213` | UX & A11y /register [khi form đang hiển thị đồng thời banner location.state.message và khung lỗi role='alert']: Đọc màn hình (Screen Reader) thông báo lỗi qua role='alert' khi validation thất bại [UI-REGISTER-0213] | Major | Untested |
| 214 | `UI-REGISTER-0214` | UX & A11y /register [trên Mobile 360x800 với thao tác chạm & bàn phím ảo]: Đọc màn hình (Screen Reader) thông báo lỗi qua role='alert' khi validation thất bại [UI-REGISTER-0214] | Major | Untested |
| 215 | `UI-REGISTER-0215` | UX & A11y /register [trên Tablet 768x1024 với prefers-reduced-motion: reduce]: Đọc màn hình (Screen Reader) thông báo lỗi qua role='alert' khi validation thất bại [UI-REGISTER-0215] | Major | Untested |
| 216 | `UI-REGISTER-0216` | UX & A11y /register [trạng thái khởi tạo mặc định (gói YEARLY chưa tương tác)]: Đọc màn hình thông báo trạng thái khi có location.state.message qua role='status' [UI-REGISTER-0216] | Minor | Untested |
| 217 | `UI-REGISTER-0217` | UX & A11y /register [sau khi chuyển sang gói MONTHLY và bật hiển thị mật khẩu (Show password)]: Đọc màn hình thông báo trạng thái khi có location.state.message qua role='status' [UI-REGISTER-0217] | Minor | Untested |
| 218 | `UI-REGISTER-0218` | UX & A11y /register [khi form đang hiển thị đồng thời banner location.state.message và khung lỗi role='alert']: Đọc màn hình thông báo trạng thái khi có location.state.message qua role='status' [UI-REGISTER-0218] | Minor | Untested |
| 219 | `UI-REGISTER-0219` | UX & A11y /register [trên Mobile 360x800 với thao tác chạm & bàn phím ảo]: Đọc màn hình thông báo trạng thái khi có location.state.message qua role='status' [UI-REGISTER-0219] | Minor | Untested |
| 220 | `UI-REGISTER-0220` | UX & A11y /register [trên Tablet 768x1024 với prefers-reduced-motion: reduce]: Đọc màn hình thông báo trạng thái khi có location.state.message qua role='status' [UI-REGISTER-0220] | Minor | Untested |
| 221 | `UI-REGISTER-0221` | UX & A11y /register [trạng thái khởi tạo mặc định (gói YEARLY chưa tương tác)]: Độ tương phản màu trên thẻ Annual Pass nền tối (--dp-color-field) và Monthly Pass nền sáng [UI-REGISTER-0221] | Major | Untested |
| 222 | `UI-REGISTER-0222` | UX & A11y /register [sau khi chuyển sang gói MONTHLY và bật hiển thị mật khẩu (Show password)]: Độ tương phản màu trên thẻ Annual Pass nền tối (--dp-color-field) và Monthly Pass nền sáng [UI-REGISTER-0222] | Major | Untested |
| 223 | `UI-REGISTER-0223` | UX & A11y /register [khi form đang hiển thị đồng thời banner location.state.message và khung lỗi role='alert']: Độ tương phản màu trên thẻ Annual Pass nền tối (--dp-color-field) và Monthly Pass nền sáng [UI-REGISTER-0223] | Major | Untested |
| 224 | `UI-REGISTER-0224` | UX & A11y /register [trên Mobile 360x800 với thao tác chạm & bàn phím ảo]: Độ tương phản màu trên thẻ Annual Pass nền tối (--dp-color-field) và Monthly Pass nền sáng [UI-REGISTER-0224] | Major | Untested |
| 225 | `UI-REGISTER-0225` | UX & A11y /register [trên Tablet 768x1024 với prefers-reduced-motion: reduce]: Độ tương phản màu trên thẻ Annual Pass nền tối (--dp-color-field) và Monthly Pass nền sáng [UI-REGISTER-0225] | Major | Untested |
| 226 | `UI-REGISTER-0226` | UX & A11y /register [trạng thái khởi tạo mặc định (gói YEARLY chưa tương tác)]: Hỗ trợ dán (paste) số thẻ có dấu cách '4000 1234 5678 9010' và dấu gạch ngang '4000-1234-5678-9010' [UI-REGISTER-0226] | Major | Untested |
| 227 | `UI-REGISTER-0227` | UX & A11y /register [sau khi chuyển sang gói MONTHLY và bật hiển thị mật khẩu (Show password)]: Hỗ trợ dán (paste) số thẻ có dấu cách '4000 1234 5678 9010' và dấu gạch ngang '4000-1234-5678-9010' [UI-REGISTER-0227] | Major | Untested |
| 228 | `UI-REGISTER-0228` | UX & A11y /register [khi form đang hiển thị đồng thời banner location.state.message và khung lỗi role='alert']: Hỗ trợ dán (paste) số thẻ có dấu cách '4000 1234 5678 9010' và dấu gạch ngang '4000-1234-5678-9010' [UI-REGISTER-0228] | Major | Untested |
| 229 | `UI-REGISTER-0229` | UX & A11y /register [trên Mobile 360x800 với thao tác chạm & bàn phím ảo]: Hỗ trợ dán (paste) số thẻ có dấu cách '4000 1234 5678 9010' và dấu gạch ngang '4000-1234-5678-9010' [UI-REGISTER-0229] | Major | Untested |
| 230 | `UI-REGISTER-0230` | UX & A11y /register [trên Tablet 768x1024 với prefers-reduced-motion: reduce]: Hỗ trợ dán (paste) số thẻ có dấu cách '4000 1234 5678 9010' và dấu gạch ngang '4000-1234-5678-9010' [UI-REGISTER-0230] | Major | Untested |
| 231 | `UI-REGISTER-0231` | UX & A11y /register [trạng thái khởi tạo mặc định (gói YEARLY chưa tương tác)]: Zoom trình duyệt 200% trên desktop 1280x800: toàn bộ 3 section hiển thị rõ không chồng chữ [UI-REGISTER-0231] | Minor | Untested |
| 232 | `UI-REGISTER-0232` | UX & A11y /register [sau khi chuyển sang gói MONTHLY và bật hiển thị mật khẩu (Show password)]: Zoom trình duyệt 200% trên desktop 1280x800: toàn bộ 3 section hiển thị rõ không chồng chữ [UI-REGISTER-0232] | Minor | Untested |
| 233 | `UI-REGISTER-0233` | UX & A11y /register [khi form đang hiển thị đồng thời banner location.state.message và khung lỗi role='alert']: Zoom trình duyệt 200% trên desktop 1280x800: toàn bộ 3 section hiển thị rõ không chồng chữ [UI-REGISTER-0233] | Minor | Untested |
| 234 | `UI-REGISTER-0234` | UX & A11y /register [trên Mobile 360x800 với thao tác chạm & bàn phím ảo]: Zoom trình duyệt 200% trên desktop 1280x800: toàn bộ 3 section hiển thị rõ không chồng chữ [UI-REGISTER-0234] | Minor | Untested |
| 235 | `UI-REGISTER-0235` | UX & A11y /register [trên Tablet 768x1024 với prefers-reduced-motion: reduce]: Zoom trình duyệt 200% trên desktop 1280x800: toàn bộ 3 section hiển thị rõ không chồng chữ [UI-REGISTER-0235] | Minor | Untested |
| 236 | `UI-REGISTER-0236` | UX & A11y /register [trạng thái khởi tạo mặc định (gói YEARLY chưa tương tác)]: Thay đổi gói liên tục 10 lần không gây re-render lỗi hay mất dữ liệu đã gõ ở Section I & III [UI-REGISTER-0236] | Major | Untested |
| 237 | `UI-REGISTER-0237` | UX & A11y /register [sau khi chuyển sang gói MONTHLY và bật hiển thị mật khẩu (Show password)]: Thay đổi gói liên tục 10 lần không gây re-render lỗi hay mất dữ liệu đã gõ ở Section I & III [UI-REGISTER-0237] | Major | Untested |
| 238 | `UI-REGISTER-0238` | UX & A11y /register [khi form đang hiển thị đồng thời banner location.state.message và khung lỗi role='alert']: Thay đổi gói liên tục 10 lần không gây re-render lỗi hay mất dữ liệu đã gõ ở Section I & III [UI-REGISTER-0238] | Major | Untested |
| 239 | `UI-REGISTER-0239` | UX & A11y /register [trên Mobile 360x800 với thao tác chạm & bàn phím ảo]: Thay đổi gói liên tục 10 lần không gây re-render lỗi hay mất dữ liệu đã gõ ở Section I & III [UI-REGISTER-0239] | Major | Untested |
| 240 | `UI-REGISTER-0240` | UX & A11y /register [trên Tablet 768x1024 với prefers-reduced-motion: reduce]: Thay đổi gói liên tục 10 lần không gây re-render lỗi hay mất dữ liệu đã gõ ở Section I & III [UI-REGISTER-0240] | Major | Untested |
| 241 | `UI-REGISTER-0241` | UX & A11y /register [trạng thái khởi tạo mặc định (gói YEARLY chưa tương tác)]: Nhập mật khẩu dài 128 ký tự trong #reg-password và #reg-confirm [UI-REGISTER-0241] | Minor | Untested |
| 242 | `UI-REGISTER-0242` | UX & A11y /register [sau khi chuyển sang gói MONTHLY và bật hiển thị mật khẩu (Show password)]: Nhập mật khẩu dài 128 ký tự trong #reg-password và #reg-confirm [UI-REGISTER-0242] | Minor | Untested |
| 243 | `UI-REGISTER-0243` | UX & A11y /register [khi form đang hiển thị đồng thời banner location.state.message và khung lỗi role='alert']: Nhập mật khẩu dài 128 ký tự trong #reg-password và #reg-confirm [UI-REGISTER-0243] | Minor | Untested |
| 244 | `UI-REGISTER-0244` | UX & A11y /register [trên Mobile 360x800 với thao tác chạm & bàn phím ảo]: Nhập mật khẩu dài 128 ký tự trong #reg-password và #reg-confirm [UI-REGISTER-0244] | Minor | Untested |
| 245 | `UI-REGISTER-0245` | UX & A11y /register [trên Tablet 768x1024 với prefers-reduced-motion: reduce]: Nhập mật khẩu dài 128 ký tự trong #reg-password và #reg-confirm [UI-REGISTER-0245] | Minor | Untested |
| 246 | `UI-REGISTER-0246` | UX & A11y /register [trạng thái khởi tạo mặc định (gói YEARLY chưa tương tác)]: Xóa sạch #reg-confirm sau khi đã khớp: khung #confirm-hint ẩn đi và viền trở về màu rule mặc định [UI-REGISTER-0246] | Minor | Untested |
| 247 | `UI-REGISTER-0247` | UX & A11y /register [sau khi chuyển sang gói MONTHLY và bật hiển thị mật khẩu (Show password)]: Xóa sạch #reg-confirm sau khi đã khớp: khung #confirm-hint ẩn đi và viền trở về màu rule mặc định [UI-REGISTER-0247] | Minor | Untested |
| 248 | `UI-REGISTER-0248` | UX & A11y /register [khi form đang hiển thị đồng thời banner location.state.message và khung lỗi role='alert']: Xóa sạch #reg-confirm sau khi đã khớp: khung #confirm-hint ẩn đi và viền trở về màu rule mặc định [UI-REGISTER-0248] | Minor | Untested |
| 249 | `UI-REGISTER-0249` | UX & A11y /register [trên Mobile 360x800 với thao tác chạm & bàn phím ảo]: Xóa sạch #reg-confirm sau khi đã khớp: khung #confirm-hint ẩn đi và viền trở về màu rule mặc định [UI-REGISTER-0249] | Minor | Untested |
| 250 | `UI-REGISTER-0250` | UX & A11y /register [trên Tablet 768x1024 với prefers-reduced-motion: reduce]: Xóa sạch #reg-confirm sau khi đã khớp: khung #confirm-hint ẩn đi và viền trở về màu rule mặc định [UI-REGISTER-0250] | Minor | Untested |

## Chi tiết test case (đủ 14 phần tử)

### 1. UI-REGISTER-0001 — Mặc định chọn gói YEARLY ($100/yr) khi vừa mở /register [UI-REGISTER-0001]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 1 |
| 2 | **ID/Mã kiểm thử** | UI-REGISTER-0001 |
| 3 | **Tên kiểm thử** | Mặc định chọn gói YEARLY ($100/yr) khi vừa mở /register [UI-REGISTER-0001] |
| 4 | **Mô tả kiểm thử** | Kiểm tra initial state planType='YEARLY' trong RegisterPage.jsx L14. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite dev/preview build qua API Gateway (:8080) hoặc MSW/axios mock cô lập; localStorage sạch trước mỗi case; cookie HttpOnly refresh token bật withCredentials: true; viewport chuẩn 1280x800 (và 360x800 cho responsive). |
| 6 | **Các bước thực hiện** | 1. Mở /register.<br>2. Quan sát 2 thẻ gói Monthly Pass và Annual Pass.<br>3. Kiểm tra dòng 'Amount due now' và nhãn nút Submit. |
| 7 | **Dữ liệu để kiểm thử** | Route /register; trạng thái mặc định. |
| 8 | **Kết quả mong đợi** | Thẻ Annual Pass có aria-pressed='true' và dấu ✓ góc trên phải; Monthly Pass có aria-pressed='false'; 'Amount due now' hiện '$100.00 USD'; nút submit hiện 'Complete Registration & Pay $100.00'. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RegisterPage.jsx, AuthContext.jsx, api.js. |

### 2. UI-REGISTER-0002 — Chuyển từ Annual Pass ($100) sang Monthly Pass ($10) [UI-REGISTER-0002]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 2 |
| 2 | **ID/Mã kiểm thử** | UI-REGISTER-0002 |
| 3 | **Tên kiểm thử** | Chuyển từ Annual Pass ($100) sang Monthly Pass ($10) [UI-REGISTER-0002] |
| 4 | **Mô tả kiểm thử** | Kiểm tra handlePlanSelect('MONTHLY') cập nhật đồng bộ giá và aria-pressed. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite dev/preview build qua API Gateway (:8080) hoặc MSW/axios mock cô lập; localStorage sạch trước mỗi case; cookie HttpOnly refresh token bật withCredentials: true; viewport chuẩn 1280x800 (và 360x800 cho responsive). |
| 6 | **Các bước thực hiện** | 1. Mở /register.<br>2. Click thẻ Monthly Pass. |
| 7 | **Dữ liệu để kiểm thử** | planType: YEARLY -> MONTHLY |
| 8 | **Kết quả mong đợi** | Monthly Pass có aria-pressed='true'; Annual Pass có aria-pressed='false'; 'Amount due now' đổi thành '$10.00 USD'; nút submit đổi thành 'Complete Registration & Pay $10.00'. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RegisterPage.jsx, AuthContext.jsx, api.js. |

### 3. UI-REGISTER-0003 — Chuyển ngược từ Monthly Pass ($10) sang Annual Pass ($100) [UI-REGISTER-0003]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 3 |
| 2 | **ID/Mã kiểm thử** | UI-REGISTER-0003 |
| 3 | **Tên kiểm thử** | Chuyển ngược từ Monthly Pass ($10) sang Annual Pass ($100) [UI-REGISTER-0003] |
| 4 | **Mô tả kiểm thử** | Đảm bảo chuyển đổi qua lại nhiều lần không làm sai giá trị planType. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite dev/preview build qua API Gateway (:8080) hoặc MSW/axios mock cô lập; localStorage sạch trước mỗi case; cookie HttpOnly refresh token bật withCredentials: true; viewport chuẩn 1280x800 (và 360x800 cho responsive). |
| 6 | **Các bước thực hiện** | 1. Click Monthly Pass.<br>2. Click lại Annual Pass. |
| 7 | **Dữ liệu để kiểm thử** | planType: MONTHLY -> YEARLY |
| 8 | **Kết quả mong đợi** | Giá hiển thị quay lại '$100.00 USD'; payload gửi lên API có planType='YEARLY'. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RegisterPage.jsx, AuthContext.jsx, api.js. |

### 4. UI-REGISTER-0004 — Chọn gói bằng bàn phím (Tab + Enter/Space) trên 2 nút chọn gói [UI-REGISTER-0004]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 4 |
| 2 | **ID/Mã kiểm thử** | UI-REGISTER-0004 |
| 3 | **Tên kiểm thử** | Chọn gói bằng bàn phím (Tab + Enter/Space) trên 2 nút chọn gói [UI-REGISTER-0004] |
| 4 | **Mô tả kiểm thử** | Xác nhận thẻ chọn gói là thẻ <button type='button'> chuẩn semantic. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite dev/preview build qua API Gateway (:8080) hoặc MSW/axios mock cô lập; localStorage sạch trước mỗi case; cookie HttpOnly refresh token bật withCredentials: true; viewport chuẩn 1280x800 (và 360x800 cho responsive). |
| 6 | **Các bước thực hiện** | 1. Tab tới thẻ Monthly Pass.<br>2. Nhấn Space hoặc Enter. |
| 7 | **Dữ liệu để kiểm thử** | Keyboard navigation |
| 8 | **Kết quả mong đợi** | Gói chuyển sang MONTHLY mà không vô tình submit form đăng ký. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RegisterPage.jsx, AuthContext.jsx, api.js. |

### 5. UI-REGISTER-0005 — Hiển thị banner thông báo truyền qua location.state.message (từ PreviewGateCard / RecipeDetail) [UI-REGISTER-0005]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 5 |
| 2 | **ID/Mã kiểm thử** | UI-REGISTER-0005 |
| 3 | **Tên kiểm thử** | Hiển thị banner thông báo truyền qua location.state.message (từ PreviewGateCard / RecipeDetail) [UI-REGISTER-0005] |
| 4 | **Mô tả kiểm thử** | Kiểm tra khối role='status' ở RegisterPage.jsx L118-130. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite dev/preview build qua API Gateway (:8080) hoặc MSW/axios mock cô lập; localStorage sạch trước mỗi case; cookie HttpOnly refresh token bật withCredentials: true; viewport chuẩn 1280x800 (và 360x800 cho responsive). |
| 6 | **Các bước thực hiện** | 1. Điều hướng sang /register với state={{ message: 'Subscribe to unlock this secret recipe', from: { pathname: '/recipes/502' } }}.<br>2. Quan sát đầu form. |
| 7 | **Dữ liệu để kiểm thử** | location.state.message có giá trị |
| 8 | **Kết quả mong đợi** | Khung thông báo role='status' hiển thị đúng nội dung; link 'Sign in here' giữ nguyên state.from='/recipes/502'. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RegisterPage.jsx, AuthContext.jsx, api.js. |

### 6. UI-REGISTER-0006 — Hiển thị đầy đủ ghi chú minh bạch thanh toán (Settlement Destination & tỷ lệ 90% Chef / 10% Admin) [UI-REGISTER-0006]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 6 |
| 2 | **ID/Mã kiểm thử** | UI-REGISTER-0006 |
| 3 | **Tên kiểm thử** | Hiển thị đầy đủ ghi chú minh bạch thanh toán (Settlement Destination & tỷ lệ 90% Chef / 10% Admin) [UI-REGISTER-0006] |
| 4 | **Mô tả kiểm thử** | Kiểm tra khối Settlement & Gateway Transparency Note ở RegisterPage.jsx L349-366. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite dev/preview build qua API Gateway (:8080) hoặc MSW/axios mock cô lập; localStorage sạch trước mỗi case; cookie HttpOnly refresh token bật withCredentials: true; viewport chuẩn 1280x800 (và 360x800 cho responsive). |
| 6 | **Các bước thực hiện** | 1. Cuộn tới Section III Payment Details.<br>2. Đọc nội dung minh bạch doanh thu và lưu trữ 4 số cuối thẻ. |
| 7 | **Dữ liệu để kiểm thử** | Section III DOM check |
| 8 | **Kết quả mong đợi** | Hiển thị rõ 'Settlement Destination: Chef James Thew Culinary Atelier', tỷ lệ 90% Resident Chef / 10% Admin và cam kết chỉ lưu 4 số cuối thẻ. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RegisterPage.jsx, AuthContext.jsx, api.js. |

### 7. UI-REGISTER-0007 — ADMIN đã đăng nhập truy cập /register tự động chuyển hướng sang /admin [UI-REGISTER-0007]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 7 |
| 2 | **ID/Mã kiểm thử** | UI-REGISTER-0007 |
| 3 | **Tên kiểm thử** | ADMIN đã đăng nhập truy cập /register tự động chuyển hướng sang /admin [UI-REGISTER-0007] |
| 4 | **Mô tả kiểm thử** | Kiểm tra useEffect L30-34 trên RegisterPage.jsx. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite dev/preview build qua API Gateway (:8080) hoặc MSW/axios mock cô lập; localStorage sạch trước mỗi case; cookie HttpOnly refresh token bật withCredentials: true; viewport chuẩn 1280x800 (và 360x800 cho responsive). |
| 6 | **Các bước thực hiện** | 1. Đăng nhập tài khoản ADMIN.<br>2. Truy cập /register. |
| 7 | **Dữ liệu để kiểm thử** | isAuthenticated=true, isAdmin=true |
| 8 | **Kết quả mong đợi** | Tự động navigate('/admin', { replace: true }). |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RegisterPage.jsx, AuthContext.jsx, api.js. |

### 8. UI-REGISTER-0008 — Kiểm toán: MEMBER hoặc CHEF đã đăng nhập truy cập /register không bị auto-redirect [UI-REGISTER-0008]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 8 |
| 2 | **ID/Mã kiểm thử** | UI-REGISTER-0008 |
| 3 | **Tên kiểm thử** | Kiểm toán: MEMBER hoặc CHEF đã đăng nhập truy cập /register không bị auto-redirect [UI-REGISTER-0008] |
| 4 | **Mô tả kiểm thử** | Kiểm tra useEffect L30-34 chỉ kiểm tra isAdmin. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite dev/preview build qua API Gateway (:8080) hoặc MSW/axios mock cô lập; localStorage sạch trước mỗi case; cookie HttpOnly refresh token bật withCredentials: true; viewport chuẩn 1280x800 (và 360x800 cho responsive). |
| 6 | **Các bước thực hiện** | 1. Đăng nhập tài khoản MEMBER.<br>2. Truy cập /register. |
| 7 | **Dữ liệu để kiểm thử** | isAuthenticated=true, role='MEMBER' |
| 8 | **Kết quả mong đợi** | Kiểm toán Senior QA: RegisterPage hiện không redirect MEMBER/CHEF đã có tài khoản; ghi nhận hành vi thực tế để đối chiếu yêu cầu nghiệp vụ. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RegisterPage.jsx, AuthContext.jsx, api.js. |

### 9. UI-REGISTER-0009 — Toggle Show/Hide cho ô Password và ô Confirm Password hoạt động độc lập [UI-REGISTER-0009]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 9 |
| 2 | **ID/Mã kiểm thử** | UI-REGISTER-0009 |
| 3 | **Tên kiểm thử** | Toggle Show/Hide cho ô Password và ô Confirm Password hoạt động độc lập [UI-REGISTER-0009] |
| 4 | **Mô tả kiểm thử** | Đảm bảo 2 state showPassword và showConfirmPassword không ảnh hưởng lẫn nhau. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite dev/preview build qua API Gateway (:8080) hoặc MSW/axios mock cô lập; localStorage sạch trước mỗi case; cookie HttpOnly refresh token bật withCredentials: true; viewport chuẩn 1280x800 (và 360x800 cho responsive). |
| 6 | **Các bước thực hiện** | 1. Nhập mật khẩu vào cả 2 ô.<br>2. Bấm Show ở #reg-password.<br>3. Kiểm tra #reg-confirm vẫn là type='password'.<br>4. Bấm Show ở #reg-confirm. |
| 7 | **Dữ liệu để kiểm thử** | password='Password123!'; confirmPassword='Password123!' |
| 8 | **Kết quả mong đợi** | Mỗi ô chuyển đổi độc lập type='text'/'password' và không kích hoạt submit. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RegisterPage.jsx, AuthContext.jsx, api.js. |

### 10. UI-REGISTER-0010 — Phản hồi realtime khớp mật khẩu ('✓ Passwords match' vs '✗ Passwords do not match') và aria-describedby='confirm-hint' [UI-REGISTER-0010]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 10 |
| 2 | **ID/Mã kiểm thử** | UI-REGISTER-0010 |
| 3 | **Tên kiểm thử** | Phản hồi realtime khớp mật khẩu ('✓ Passwords match' vs '✗ Passwords do not match') và aria-describedby='confirm-hint' [UI-REGISTER-0010] |
| 4 | **Mô tả kiểm thử** | Kiểm tra chỉ báo trực quan trên #reg-confirm L192-215. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite dev/preview build qua API Gateway (:8080) hoặc MSW/axios mock cô lập; localStorage sạch trước mỗi case; cookie HttpOnly refresh token bật withCredentials: true; viewport chuẩn 1280x800 (và 360x800 cho responsive). |
| 6 | **Các bước thực hiện** | 1. Nhập 'Secret123' vào Password.<br>2. Nhập 'Secret12' vào Confirm Password.<br>3. Nhập thêm '3' để khớp. |
| 7 | **Dữ liệu để kiểm thử** | confirmPassword mismatch -> match |
| 8 | **Kết quả mong đợi** | Khi lệch: viền danger và #confirm-hint hiện '✗ Passwords do not match'. Khi khớp: viền success và hiện '✓ Passwords match'. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RegisterPage.jsx, AuthContext.jsx, api.js. |

### 11. UI-REGISTER-0011 — Validation /register [MONTHLY]: Email rỗng [UI-REGISTER-0011]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 11 |
| 2 | **ID/Mã kiểm thử** | UI-REGISTER-0011 |
| 3 | **Tên kiểm thử** | Validation /register [MONTHLY]: Email rỗng [UI-REGISTER-0011] |
| 4 | **Mô tả kiểm thử** | Kiểm tra ràng buộc nhập liệu trang đăng ký với gói MONTHLY ($10.00): Email rỗng. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite dev/preview build qua API Gateway (:8080) hoặc MSW/axios mock cô lập; localStorage sạch trước mỗi case; cookie HttpOnly refresh token bật withCredentials: true; viewport chuẩn 1280x800 (và 360x800 cho responsive). |
| 6 | **Các bước thực hiện** | 1. Mở /register và chọn gói MONTHLY ($10.00).<br>2. Điền các trường hợp lệ ngoại trừ trường kiểm thử {'email': ''}.<br>3. Bấm 'Complete Registration & Pay $10.00'.<br>4. Kiểm tra thông báo lỗi, trạng thái thẻ gói MONTHLY và network log. |
| 7 | **Dữ liệu để kiểm thử** | planType=MONTHLY; amount=$10.00; scenario='Email rỗng'; overrides={'email': ''} |
| 8 | **Kết quả mong đợi** | Chặn submit (HTML5 required hoặc client regex 'Please provide a valid email address.'). Thẻ gói MONTHLY vẫn giữ trạng thái được chọn ($10.00 USD) và localStorage không lưu token. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RegisterPage.jsx, AuthContext.jsx, api.js. |

### 12. UI-REGISTER-0012 — Validation /register [YEARLY]: Email rỗng [UI-REGISTER-0012]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 12 |
| 2 | **ID/Mã kiểm thử** | UI-REGISTER-0012 |
| 3 | **Tên kiểm thử** | Validation /register [YEARLY]: Email rỗng [UI-REGISTER-0012] |
| 4 | **Mô tả kiểm thử** | Kiểm tra ràng buộc nhập liệu trang đăng ký với gói YEARLY ($100.00): Email rỗng. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite dev/preview build qua API Gateway (:8080) hoặc MSW/axios mock cô lập; localStorage sạch trước mỗi case; cookie HttpOnly refresh token bật withCredentials: true; viewport chuẩn 1280x800 (và 360x800 cho responsive). |
| 6 | **Các bước thực hiện** | 1. Mở /register và chọn gói YEARLY ($100.00).<br>2. Điền các trường hợp lệ ngoại trừ trường kiểm thử {'email': ''}.<br>3. Bấm 'Complete Registration & Pay $100.00'.<br>4. Kiểm tra thông báo lỗi, trạng thái thẻ gói YEARLY và network log. |
| 7 | **Dữ liệu để kiểm thử** | planType=YEARLY; amount=$100.00; scenario='Email rỗng'; overrides={'email': ''} |
| 8 | **Kết quả mong đợi** | Chặn submit (HTML5 required hoặc client regex 'Please provide a valid email address.'). Thẻ gói YEARLY vẫn giữ trạng thái được chọn ($100.00 USD) và localStorage không lưu token. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RegisterPage.jsx, AuthContext.jsx, api.js. |

### 13. UI-REGISTER-0013 — Validation /register [MONTHLY]: Email thiếu @ ('eleanor.example.com') [UI-REGISTER-0013]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 13 |
| 2 | **ID/Mã kiểm thử** | UI-REGISTER-0013 |
| 3 | **Tên kiểm thử** | Validation /register [MONTHLY]: Email thiếu @ ('eleanor.example.com') [UI-REGISTER-0013] |
| 4 | **Mô tả kiểm thử** | Kiểm tra ràng buộc nhập liệu trang đăng ký với gói MONTHLY ($10.00): Email thiếu @ ('eleanor.example.com'). |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite dev/preview build qua API Gateway (:8080) hoặc MSW/axios mock cô lập; localStorage sạch trước mỗi case; cookie HttpOnly refresh token bật withCredentials: true; viewport chuẩn 1280x800 (và 360x800 cho responsive). |
| 6 | **Các bước thực hiện** | 1. Mở /register và chọn gói MONTHLY ($10.00).<br>2. Điền các trường hợp lệ ngoại trừ trường kiểm thử {'email': 'eleanor.example.com'}.<br>3. Bấm 'Complete Registration & Pay $10.00'.<br>4. Kiểm tra thông báo lỗi, trạng thái thẻ gói MONTHLY và network log. |
| 7 | **Dữ liệu để kiểm thử** | planType=MONTHLY; amount=$10.00; scenario="Email thiếu @ ('eleanor.example.com')"; overrides={'email': 'eleanor.example.com'} |
| 8 | **Kết quả mong đợi** | Hiển thị 'Please provide a valid email address.'; không gọi API. Thẻ gói MONTHLY vẫn giữ trạng thái được chọn ($10.00 USD) và localStorage không lưu token. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RegisterPage.jsx, AuthContext.jsx, api.js. |

### 14. UI-REGISTER-0014 — Validation /register [YEARLY]: Email thiếu @ ('eleanor.example.com') [UI-REGISTER-0014]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 14 |
| 2 | **ID/Mã kiểm thử** | UI-REGISTER-0014 |
| 3 | **Tên kiểm thử** | Validation /register [YEARLY]: Email thiếu @ ('eleanor.example.com') [UI-REGISTER-0014] |
| 4 | **Mô tả kiểm thử** | Kiểm tra ràng buộc nhập liệu trang đăng ký với gói YEARLY ($100.00): Email thiếu @ ('eleanor.example.com'). |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite dev/preview build qua API Gateway (:8080) hoặc MSW/axios mock cô lập; localStorage sạch trước mỗi case; cookie HttpOnly refresh token bật withCredentials: true; viewport chuẩn 1280x800 (và 360x800 cho responsive). |
| 6 | **Các bước thực hiện** | 1. Mở /register và chọn gói YEARLY ($100.00).<br>2. Điền các trường hợp lệ ngoại trừ trường kiểm thử {'email': 'eleanor.example.com'}.<br>3. Bấm 'Complete Registration & Pay $100.00'.<br>4. Kiểm tra thông báo lỗi, trạng thái thẻ gói YEARLY và network log. |
| 7 | **Dữ liệu để kiểm thử** | planType=YEARLY; amount=$100.00; scenario="Email thiếu @ ('eleanor.example.com')"; overrides={'email': 'eleanor.example.com'} |
| 8 | **Kết quả mong đợi** | Hiển thị 'Please provide a valid email address.'; không gọi API. Thẻ gói YEARLY vẫn giữ trạng thái được chọn ($100.00 USD) và localStorage không lưu token. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RegisterPage.jsx, AuthContext.jsx, api.js. |

### 15. UI-REGISTER-0015 — Validation /register [MONTHLY]: Email thiếu tên miền sau @ ('eleanor@') [UI-REGISTER-0015]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 15 |
| 2 | **ID/Mã kiểm thử** | UI-REGISTER-0015 |
| 3 | **Tên kiểm thử** | Validation /register [MONTHLY]: Email thiếu tên miền sau @ ('eleanor@') [UI-REGISTER-0015] |
| 4 | **Mô tả kiểm thử** | Kiểm tra ràng buộc nhập liệu trang đăng ký với gói MONTHLY ($10.00): Email thiếu tên miền sau @ ('eleanor@'). |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite dev/preview build qua API Gateway (:8080) hoặc MSW/axios mock cô lập; localStorage sạch trước mỗi case; cookie HttpOnly refresh token bật withCredentials: true; viewport chuẩn 1280x800 (và 360x800 cho responsive). |
| 6 | **Các bước thực hiện** | 1. Mở /register và chọn gói MONTHLY ($10.00).<br>2. Điền các trường hợp lệ ngoại trừ trường kiểm thử {'email': 'eleanor@'}.<br>3. Bấm 'Complete Registration & Pay $10.00'.<br>4. Kiểm tra thông báo lỗi, trạng thái thẻ gói MONTHLY và network log. |
| 7 | **Dữ liệu để kiểm thử** | planType=MONTHLY; amount=$10.00; scenario="Email thiếu tên miền sau @ ('eleanor@')"; overrides={'email': 'eleanor@'} |
| 8 | **Kết quả mong đợi** | Hiển thị 'Please provide a valid email address.'; không gọi API. Thẻ gói MONTHLY vẫn giữ trạng thái được chọn ($10.00 USD) và localStorage không lưu token. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RegisterPage.jsx, AuthContext.jsx, api.js. |

### 16. UI-REGISTER-0016 — Validation /register [YEARLY]: Email thiếu tên miền sau @ ('eleanor@') [UI-REGISTER-0016]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 16 |
| 2 | **ID/Mã kiểm thử** | UI-REGISTER-0016 |
| 3 | **Tên kiểm thử** | Validation /register [YEARLY]: Email thiếu tên miền sau @ ('eleanor@') [UI-REGISTER-0016] |
| 4 | **Mô tả kiểm thử** | Kiểm tra ràng buộc nhập liệu trang đăng ký với gói YEARLY ($100.00): Email thiếu tên miền sau @ ('eleanor@'). |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite dev/preview build qua API Gateway (:8080) hoặc MSW/axios mock cô lập; localStorage sạch trước mỗi case; cookie HttpOnly refresh token bật withCredentials: true; viewport chuẩn 1280x800 (và 360x800 cho responsive). |
| 6 | **Các bước thực hiện** | 1. Mở /register và chọn gói YEARLY ($100.00).<br>2. Điền các trường hợp lệ ngoại trừ trường kiểm thử {'email': 'eleanor@'}.<br>3. Bấm 'Complete Registration & Pay $100.00'.<br>4. Kiểm tra thông báo lỗi, trạng thái thẻ gói YEARLY và network log. |
| 7 | **Dữ liệu để kiểm thử** | planType=YEARLY; amount=$100.00; scenario="Email thiếu tên miền sau @ ('eleanor@')"; overrides={'email': 'eleanor@'} |
| 8 | **Kết quả mong đợi** | Hiển thị 'Please provide a valid email address.'; không gọi API. Thẻ gói YEARLY vẫn giữ trạng thái được chọn ($100.00 USD) và localStorage không lưu token. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RegisterPage.jsx, AuthContext.jsx, api.js. |

### 17. UI-REGISTER-0017 — Validation /register [MONTHLY]: Email thiếu phần mở rộng TLD ('eleanor@localhost') [UI-REGISTER-0017]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 17 |
| 2 | **ID/Mã kiểm thử** | UI-REGISTER-0017 |
| 3 | **Tên kiểm thử** | Validation /register [MONTHLY]: Email thiếu phần mở rộng TLD ('eleanor@localhost') [UI-REGISTER-0017] |
| 4 | **Mô tả kiểm thử** | Kiểm tra ràng buộc nhập liệu trang đăng ký với gói MONTHLY ($10.00): Email thiếu phần mở rộng TLD ('eleanor@localhost'). |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite dev/preview build qua API Gateway (:8080) hoặc MSW/axios mock cô lập; localStorage sạch trước mỗi case; cookie HttpOnly refresh token bật withCredentials: true; viewport chuẩn 1280x800 (và 360x800 cho responsive). |
| 6 | **Các bước thực hiện** | 1. Mở /register và chọn gói MONTHLY ($10.00).<br>2. Điền các trường hợp lệ ngoại trừ trường kiểm thử {'email': 'eleanor@localhost'}.<br>3. Bấm 'Complete Registration & Pay $10.00'.<br>4. Kiểm tra thông báo lỗi, trạng thái thẻ gói MONTHLY và network log. |
| 7 | **Dữ liệu để kiểm thử** | planType=MONTHLY; amount=$10.00; scenario="Email thiếu phần mở rộng TLD ('eleanor@localhost')"; overrides={'email': 'eleanor@localhost'} |
| 8 | **Kết quả mong đợi** | Regex /^[^\s@]+@[^\s@]+\.[^\s@]+$/ chặn submit. Thẻ gói MONTHLY vẫn giữ trạng thái được chọn ($10.00 USD) và localStorage không lưu token. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RegisterPage.jsx, AuthContext.jsx, api.js. |

### 18. UI-REGISTER-0018 — Validation /register [YEARLY]: Email thiếu phần mở rộng TLD ('eleanor@localhost') [UI-REGISTER-0018]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 18 |
| 2 | **ID/Mã kiểm thử** | UI-REGISTER-0018 |
| 3 | **Tên kiểm thử** | Validation /register [YEARLY]: Email thiếu phần mở rộng TLD ('eleanor@localhost') [UI-REGISTER-0018] |
| 4 | **Mô tả kiểm thử** | Kiểm tra ràng buộc nhập liệu trang đăng ký với gói YEARLY ($100.00): Email thiếu phần mở rộng TLD ('eleanor@localhost'). |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite dev/preview build qua API Gateway (:8080) hoặc MSW/axios mock cô lập; localStorage sạch trước mỗi case; cookie HttpOnly refresh token bật withCredentials: true; viewport chuẩn 1280x800 (và 360x800 cho responsive). |
| 6 | **Các bước thực hiện** | 1. Mở /register và chọn gói YEARLY ($100.00).<br>2. Điền các trường hợp lệ ngoại trừ trường kiểm thử {'email': 'eleanor@localhost'}.<br>3. Bấm 'Complete Registration & Pay $100.00'.<br>4. Kiểm tra thông báo lỗi, trạng thái thẻ gói YEARLY và network log. |
| 7 | **Dữ liệu để kiểm thử** | planType=YEARLY; amount=$100.00; scenario="Email thiếu phần mở rộng TLD ('eleanor@localhost')"; overrides={'email': 'eleanor@localhost'} |
| 8 | **Kết quả mong đợi** | Regex /^[^\s@]+@[^\s@]+\.[^\s@]+$/ chặn submit. Thẻ gói YEARLY vẫn giữ trạng thái được chọn ($100.00 USD) và localStorage không lưu token. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RegisterPage.jsx, AuthContext.jsx, api.js. |

### 19. UI-REGISTER-0019 — Validation /register [MONTHLY]: Email chứa khoảng trắng giữa chừng ('eleanor vance@qa.local') [UI-REGISTER-0019]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 19 |
| 2 | **ID/Mã kiểm thử** | UI-REGISTER-0019 |
| 3 | **Tên kiểm thử** | Validation /register [MONTHLY]: Email chứa khoảng trắng giữa chừng ('eleanor vance@qa.local') [UI-REGISTER-0019] |
| 4 | **Mô tả kiểm thử** | Kiểm tra ràng buộc nhập liệu trang đăng ký với gói MONTHLY ($10.00): Email chứa khoảng trắng giữa chừng ('eleanor vance@qa.local'). |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite dev/preview build qua API Gateway (:8080) hoặc MSW/axios mock cô lập; localStorage sạch trước mỗi case; cookie HttpOnly refresh token bật withCredentials: true; viewport chuẩn 1280x800 (và 360x800 cho responsive). |
| 6 | **Các bước thực hiện** | 1. Mở /register và chọn gói MONTHLY ($10.00).<br>2. Điền các trường hợp lệ ngoại trừ trường kiểm thử {'email': 'eleanor vance@qa.local'}.<br>3. Bấm 'Complete Registration & Pay $10.00'.<br>4. Kiểm tra thông báo lỗi, trạng thái thẻ gói MONTHLY và network log. |
| 7 | **Dữ liệu để kiểm thử** | planType=MONTHLY; amount=$10.00; scenario="Email chứa khoảng trắng giữa chừng ('eleanor vance@qa.local')"; overrides={'email': 'eleanor vance@qa.local'} |
| 8 | **Kết quả mong đợi** | Hiển thị 'Please provide a valid email address.'; không gọi API. Thẻ gói MONTHLY vẫn giữ trạng thái được chọn ($10.00 USD) và localStorage không lưu token. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RegisterPage.jsx, AuthContext.jsx, api.js. |

### 20. UI-REGISTER-0020 — Validation /register [YEARLY]: Email chứa khoảng trắng giữa chừng ('eleanor vance@qa.local') [UI-REGISTER-0020]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 20 |
| 2 | **ID/Mã kiểm thử** | UI-REGISTER-0020 |
| 3 | **Tên kiểm thử** | Validation /register [YEARLY]: Email chứa khoảng trắng giữa chừng ('eleanor vance@qa.local') [UI-REGISTER-0020] |
| 4 | **Mô tả kiểm thử** | Kiểm tra ràng buộc nhập liệu trang đăng ký với gói YEARLY ($100.00): Email chứa khoảng trắng giữa chừng ('eleanor vance@qa.local'). |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite dev/preview build qua API Gateway (:8080) hoặc MSW/axios mock cô lập; localStorage sạch trước mỗi case; cookie HttpOnly refresh token bật withCredentials: true; viewport chuẩn 1280x800 (và 360x800 cho responsive). |
| 6 | **Các bước thực hiện** | 1. Mở /register và chọn gói YEARLY ($100.00).<br>2. Điền các trường hợp lệ ngoại trừ trường kiểm thử {'email': 'eleanor vance@qa.local'}.<br>3. Bấm 'Complete Registration & Pay $100.00'.<br>4. Kiểm tra thông báo lỗi, trạng thái thẻ gói YEARLY và network log. |
| 7 | **Dữ liệu để kiểm thử** | planType=YEARLY; amount=$100.00; scenario="Email chứa khoảng trắng giữa chừng ('eleanor vance@qa.local')"; overrides={'email': 'eleanor vance@qa.local'} |
| 8 | **Kết quả mong đợi** | Hiển thị 'Please provide a valid email address.'; không gọi API. Thẻ gói YEARLY vẫn giữ trạng thái được chọn ($100.00 USD) và localStorage không lưu token. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RegisterPage.jsx, AuthContext.jsx, api.js. |

### 21. UI-REGISTER-0021 — Validation /register [MONTHLY]: Email chỉ khoảng trắng ('   ') [UI-REGISTER-0021]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 21 |
| 2 | **ID/Mã kiểm thử** | UI-REGISTER-0021 |
| 3 | **Tên kiểm thử** | Validation /register [MONTHLY]: Email chỉ khoảng trắng ('   ') [UI-REGISTER-0021] |
| 4 | **Mô tả kiểm thử** | Kiểm tra ràng buộc nhập liệu trang đăng ký với gói MONTHLY ($10.00): Email chỉ khoảng trắng ('   '). |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite dev/preview build qua API Gateway (:8080) hoặc MSW/axios mock cô lập; localStorage sạch trước mỗi case; cookie HttpOnly refresh token bật withCredentials: true; viewport chuẩn 1280x800 (và 360x800 cho responsive). |
| 6 | **Các bước thực hiện** | 1. Mở /register và chọn gói MONTHLY ($10.00).<br>2. Điền các trường hợp lệ ngoại trừ trường kiểm thử {'email': '   '}.<br>3. Bấm 'Complete Registration & Pay $10.00'.<br>4. Kiểm tra thông báo lỗi, trạng thái thẻ gói MONTHLY và network log. |
| 7 | **Dữ liệu để kiểm thử** | planType=MONTHLY; amount=$10.00; scenario="Email chỉ khoảng trắng ('   ')"; overrides={'email': '   '} |
| 8 | **Kết quả mong đợi** | Chặn submit; không gọi API. Thẻ gói MONTHLY vẫn giữ trạng thái được chọn ($10.00 USD) và localStorage không lưu token. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RegisterPage.jsx, AuthContext.jsx, api.js. |

### 22. UI-REGISTER-0022 — Validation /register [YEARLY]: Email chỉ khoảng trắng ('   ') [UI-REGISTER-0022]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 22 |
| 2 | **ID/Mã kiểm thử** | UI-REGISTER-0022 |
| 3 | **Tên kiểm thử** | Validation /register [YEARLY]: Email chỉ khoảng trắng ('   ') [UI-REGISTER-0022] |
| 4 | **Mô tả kiểm thử** | Kiểm tra ràng buộc nhập liệu trang đăng ký với gói YEARLY ($100.00): Email chỉ khoảng trắng ('   '). |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite dev/preview build qua API Gateway (:8080) hoặc MSW/axios mock cô lập; localStorage sạch trước mỗi case; cookie HttpOnly refresh token bật withCredentials: true; viewport chuẩn 1280x800 (và 360x800 cho responsive). |
| 6 | **Các bước thực hiện** | 1. Mở /register và chọn gói YEARLY ($100.00).<br>2. Điền các trường hợp lệ ngoại trừ trường kiểm thử {'email': '   '}.<br>3. Bấm 'Complete Registration & Pay $100.00'.<br>4. Kiểm tra thông báo lỗi, trạng thái thẻ gói YEARLY và network log. |
| 7 | **Dữ liệu để kiểm thử** | planType=YEARLY; amount=$100.00; scenario="Email chỉ khoảng trắng ('   ')"; overrides={'email': '   '} |
| 8 | **Kết quả mong đợi** | Chặn submit; không gọi API. Thẻ gói YEARLY vẫn giữ trạng thái được chọn ($100.00 USD) và localStorage không lưu token. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RegisterPage.jsx, AuthContext.jsx, api.js. |

### 23. UI-REGISTER-0023 — Validation /register [MONTHLY]: Email có khoảng trắng đầu/cuối ('  eleanor@qa.local  ') [UI-REGISTER-0023]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 23 |
| 2 | **ID/Mã kiểm thử** | UI-REGISTER-0023 |
| 3 | **Tên kiểm thử** | Validation /register [MONTHLY]: Email có khoảng trắng đầu/cuối ('  eleanor@qa.local  ') [UI-REGISTER-0023] |
| 4 | **Mô tả kiểm thử** | Kiểm tra ràng buộc nhập liệu trang đăng ký với gói MONTHLY ($10.00): Email có khoảng trắng đầu/cuối ('  eleanor@qa.local  '). |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite dev/preview build qua API Gateway (:8080) hoặc MSW/axios mock cô lập; localStorage sạch trước mỗi case; cookie HttpOnly refresh token bật withCredentials: true; viewport chuẩn 1280x800 (và 360x800 cho responsive). |
| 6 | **Các bước thực hiện** | 1. Mở /register và chọn gói MONTHLY ($10.00).<br>2. Điền các trường hợp lệ ngoại trừ trường kiểm thử {'email': '  eleanor@qa.local  '}.<br>3. Bấm 'Complete Registration & Pay $10.00'.<br>4. Kiểm tra thông báo lỗi, trạng thái thẻ gói MONTHLY và network log. |
| 7 | **Dữ liệu để kiểm thử** | planType=MONTHLY; amount=$10.00; scenario="Email có khoảng trắng đầu/cuối ('  eleanor@qa.local  ')"; overrides={'email': '  eleanor@qa.local  '} |
| 8 | **Kết quả mong đợi** | Pass regex (vì .trim()); kiểm tra payload gửi đi có được trim hay giữ nguyên. Thẻ gói MONTHLY vẫn giữ trạng thái được chọn ($10.00 USD) và localStorage không lưu token. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RegisterPage.jsx, AuthContext.jsx, api.js. |

### 24. UI-REGISTER-0024 — Validation /register [YEARLY]: Email có khoảng trắng đầu/cuối ('  eleanor@qa.local  ') [UI-REGISTER-0024]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 24 |
| 2 | **ID/Mã kiểm thử** | UI-REGISTER-0024 |
| 3 | **Tên kiểm thử** | Validation /register [YEARLY]: Email có khoảng trắng đầu/cuối ('  eleanor@qa.local  ') [UI-REGISTER-0024] |
| 4 | **Mô tả kiểm thử** | Kiểm tra ràng buộc nhập liệu trang đăng ký với gói YEARLY ($100.00): Email có khoảng trắng đầu/cuối ('  eleanor@qa.local  '). |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite dev/preview build qua API Gateway (:8080) hoặc MSW/axios mock cô lập; localStorage sạch trước mỗi case; cookie HttpOnly refresh token bật withCredentials: true; viewport chuẩn 1280x800 (và 360x800 cho responsive). |
| 6 | **Các bước thực hiện** | 1. Mở /register và chọn gói YEARLY ($100.00).<br>2. Điền các trường hợp lệ ngoại trừ trường kiểm thử {'email': '  eleanor@qa.local  '}.<br>3. Bấm 'Complete Registration & Pay $100.00'.<br>4. Kiểm tra thông báo lỗi, trạng thái thẻ gói YEARLY và network log. |
| 7 | **Dữ liệu để kiểm thử** | planType=YEARLY; amount=$100.00; scenario="Email có khoảng trắng đầu/cuối ('  eleanor@qa.local  ')"; overrides={'email': '  eleanor@qa.local  '} |
| 8 | **Kết quả mong đợi** | Pass regex (vì .trim()); kiểm tra payload gửi đi có được trim hay giữ nguyên. Thẻ gói YEARLY vẫn giữ trạng thái được chọn ($100.00 USD) và localStorage không lưu token. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RegisterPage.jsx, AuthContext.jsx, api.js. |

### 25. UI-REGISTER-0025 — Validation /register [MONTHLY]: Password rỗng [UI-REGISTER-0025]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 25 |
| 2 | **ID/Mã kiểm thử** | UI-REGISTER-0025 |
| 3 | **Tên kiểm thử** | Validation /register [MONTHLY]: Password rỗng [UI-REGISTER-0025] |
| 4 | **Mô tả kiểm thử** | Kiểm tra ràng buộc nhập liệu trang đăng ký với gói MONTHLY ($10.00): Password rỗng. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite dev/preview build qua API Gateway (:8080) hoặc MSW/axios mock cô lập; localStorage sạch trước mỗi case; cookie HttpOnly refresh token bật withCredentials: true; viewport chuẩn 1280x800 (và 360x800 cho responsive). |
| 6 | **Các bước thực hiện** | 1. Mở /register và chọn gói MONTHLY ($10.00).<br>2. Điền các trường hợp lệ ngoại trừ trường kiểm thử {'password': '', 'confirmPassword': ''}.<br>3. Bấm 'Complete Registration & Pay $10.00'.<br>4. Kiểm tra thông báo lỗi, trạng thái thẻ gói MONTHLY và network log. |
| 7 | **Dữ liệu để kiểm thử** | planType=MONTHLY; amount=$10.00; scenario='Password rỗng'; overrides={'password': '', 'confirmPassword': ''} |
| 8 | **Kết quả mong đợi** | Hiển thị 'Password must be at least 6 characters.' (hoặc HTML5 required); không gọi API. Thẻ gói MONTHLY vẫn giữ trạng thái được chọn ($10.00 USD) và localStorage không lưu token. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RegisterPage.jsx, AuthContext.jsx, api.js. |

### 26. UI-REGISTER-0026 — Validation /register [YEARLY]: Password rỗng [UI-REGISTER-0026]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 26 |
| 2 | **ID/Mã kiểm thử** | UI-REGISTER-0026 |
| 3 | **Tên kiểm thử** | Validation /register [YEARLY]: Password rỗng [UI-REGISTER-0026] |
| 4 | **Mô tả kiểm thử** | Kiểm tra ràng buộc nhập liệu trang đăng ký với gói YEARLY ($100.00): Password rỗng. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite dev/preview build qua API Gateway (:8080) hoặc MSW/axios mock cô lập; localStorage sạch trước mỗi case; cookie HttpOnly refresh token bật withCredentials: true; viewport chuẩn 1280x800 (và 360x800 cho responsive). |
| 6 | **Các bước thực hiện** | 1. Mở /register và chọn gói YEARLY ($100.00).<br>2. Điền các trường hợp lệ ngoại trừ trường kiểm thử {'password': '', 'confirmPassword': ''}.<br>3. Bấm 'Complete Registration & Pay $100.00'.<br>4. Kiểm tra thông báo lỗi, trạng thái thẻ gói YEARLY và network log. |
| 7 | **Dữ liệu để kiểm thử** | planType=YEARLY; amount=$100.00; scenario='Password rỗng'; overrides={'password': '', 'confirmPassword': ''} |
| 8 | **Kết quả mong đợi** | Hiển thị 'Password must be at least 6 characters.' (hoặc HTML5 required); không gọi API. Thẻ gói YEARLY vẫn giữ trạng thái được chọn ($100.00 USD) và localStorage không lưu token. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RegisterPage.jsx, AuthContext.jsx, api.js. |

### 27. UI-REGISTER-0027 — Validation /register [MONTHLY]: Password đúng 5 ký tự (biên dưới < 6) [UI-REGISTER-0027]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 27 |
| 2 | **ID/Mã kiểm thử** | UI-REGISTER-0027 |
| 3 | **Tên kiểm thử** | Validation /register [MONTHLY]: Password đúng 5 ký tự (biên dưới < 6) [UI-REGISTER-0027] |
| 4 | **Mô tả kiểm thử** | Kiểm tra ràng buộc nhập liệu trang đăng ký với gói MONTHLY ($10.00): Password đúng 5 ký tự (biên dưới < 6). |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite dev/preview build qua API Gateway (:8080) hoặc MSW/axios mock cô lập; localStorage sạch trước mỗi case; cookie HttpOnly refresh token bật withCredentials: true; viewport chuẩn 1280x800 (và 360x800 cho responsive). |
| 6 | **Các bước thực hiện** | 1. Mở /register và chọn gói MONTHLY ($10.00).<br>2. Điền các trường hợp lệ ngoại trừ trường kiểm thử {'password': '12345', 'confirmPassword': '12345'}.<br>3. Bấm 'Complete Registration & Pay $10.00'.<br>4. Kiểm tra thông báo lỗi, trạng thái thẻ gói MONTHLY và network log. |
| 7 | **Dữ liệu để kiểm thử** | planType=MONTHLY; amount=$10.00; scenario='Password đúng 5 ký tự (biên dưới < 6)'; overrides={'password': '12345', 'confirmPassword': '12345'} |
| 8 | **Kết quả mong đợi** | Hiển thị 'Password must be at least 6 characters.'; không gọi API. Thẻ gói MONTHLY vẫn giữ trạng thái được chọn ($10.00 USD) và localStorage không lưu token. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RegisterPage.jsx, AuthContext.jsx, api.js. |

### 28. UI-REGISTER-0028 — Validation /register [YEARLY]: Password đúng 5 ký tự (biên dưới < 6) [UI-REGISTER-0028]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 28 |
| 2 | **ID/Mã kiểm thử** | UI-REGISTER-0028 |
| 3 | **Tên kiểm thử** | Validation /register [YEARLY]: Password đúng 5 ký tự (biên dưới < 6) [UI-REGISTER-0028] |
| 4 | **Mô tả kiểm thử** | Kiểm tra ràng buộc nhập liệu trang đăng ký với gói YEARLY ($100.00): Password đúng 5 ký tự (biên dưới < 6). |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite dev/preview build qua API Gateway (:8080) hoặc MSW/axios mock cô lập; localStorage sạch trước mỗi case; cookie HttpOnly refresh token bật withCredentials: true; viewport chuẩn 1280x800 (và 360x800 cho responsive). |
| 6 | **Các bước thực hiện** | 1. Mở /register và chọn gói YEARLY ($100.00).<br>2. Điền các trường hợp lệ ngoại trừ trường kiểm thử {'password': '12345', 'confirmPassword': '12345'}.<br>3. Bấm 'Complete Registration & Pay $100.00'.<br>4. Kiểm tra thông báo lỗi, trạng thái thẻ gói YEARLY và network log. |
| 7 | **Dữ liệu để kiểm thử** | planType=YEARLY; amount=$100.00; scenario='Password đúng 5 ký tự (biên dưới < 6)'; overrides={'password': '12345', 'confirmPassword': '12345'} |
| 8 | **Kết quả mong đợi** | Hiển thị 'Password must be at least 6 characters.'; không gọi API. Thẻ gói YEARLY vẫn giữ trạng thái được chọn ($100.00 USD) và localStorage không lưu token. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RegisterPage.jsx, AuthContext.jsx, api.js. |

### 29. UI-REGISTER-0029 — Validation /register [MONTHLY]: Password đúng 6 ký tự (biên hợp lệ tối thiểu) [UI-REGISTER-0029]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 29 |
| 2 | **ID/Mã kiểm thử** | UI-REGISTER-0029 |
| 3 | **Tên kiểm thử** | Validation /register [MONTHLY]: Password đúng 6 ký tự (biên hợp lệ tối thiểu) [UI-REGISTER-0029] |
| 4 | **Mô tả kiểm thử** | Kiểm tra ràng buộc nhập liệu trang đăng ký với gói MONTHLY ($10.00): Password đúng 6 ký tự (biên hợp lệ tối thiểu). |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite dev/preview build qua API Gateway (:8080) hoặc MSW/axios mock cô lập; localStorage sạch trước mỗi case; cookie HttpOnly refresh token bật withCredentials: true; viewport chuẩn 1280x800 (và 360x800 cho responsive). |
| 6 | **Các bước thực hiện** | 1. Mở /register và chọn gói MONTHLY ($10.00).<br>2. Điền các trường hợp lệ ngoại trừ trường kiểm thử {'password': '123456', 'confirmPassword': '123456'}.<br>3. Bấm 'Complete Registration & Pay $10.00'.<br>4. Kiểm tra thông báo lỗi, trạng thái thẻ gói MONTHLY và network log. |
| 7 | **Dữ liệu để kiểm thử** | planType=MONTHLY; amount=$10.00; scenario='Password đúng 6 ký tự (biên hợp lệ tối thiểu)'; overrides={'password': '123456', 'confirmPassword': '123456'} |
| 8 | **Kết quả mong đợi** | Pass client validation (length >= 6); gửi request lên backend (kiểm tra nếu backend yêu cầu chính sách mạnh hơn). Thẻ gói MONTHLY vẫn giữ trạng thái được chọn ($10.00 USD) và localStorage không lưu token. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RegisterPage.jsx, AuthContext.jsx, api.js. |

### 30. UI-REGISTER-0030 — Validation /register [YEARLY]: Password đúng 6 ký tự (biên hợp lệ tối thiểu) [UI-REGISTER-0030]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 30 |
| 2 | **ID/Mã kiểm thử** | UI-REGISTER-0030 |
| 3 | **Tên kiểm thử** | Validation /register [YEARLY]: Password đúng 6 ký tự (biên hợp lệ tối thiểu) [UI-REGISTER-0030] |
| 4 | **Mô tả kiểm thử** | Kiểm tra ràng buộc nhập liệu trang đăng ký với gói YEARLY ($100.00): Password đúng 6 ký tự (biên hợp lệ tối thiểu). |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite dev/preview build qua API Gateway (:8080) hoặc MSW/axios mock cô lập; localStorage sạch trước mỗi case; cookie HttpOnly refresh token bật withCredentials: true; viewport chuẩn 1280x800 (và 360x800 cho responsive). |
| 6 | **Các bước thực hiện** | 1. Mở /register và chọn gói YEARLY ($100.00).<br>2. Điền các trường hợp lệ ngoại trừ trường kiểm thử {'password': '123456', 'confirmPassword': '123456'}.<br>3. Bấm 'Complete Registration & Pay $100.00'.<br>4. Kiểm tra thông báo lỗi, trạng thái thẻ gói YEARLY và network log. |
| 7 | **Dữ liệu để kiểm thử** | planType=YEARLY; amount=$100.00; scenario='Password đúng 6 ký tự (biên hợp lệ tối thiểu)'; overrides={'password': '123456', 'confirmPassword': '123456'} |
| 8 | **Kết quả mong đợi** | Pass client validation (length >= 6); gửi request lên backend (kiểm tra nếu backend yêu cầu chính sách mạnh hơn). Thẻ gói YEARLY vẫn giữ trạng thái được chọn ($100.00 USD) và localStorage không lưu token. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RegisterPage.jsx, AuthContext.jsx, api.js. |

### 31. UI-REGISTER-0031 — Validation /register [MONTHLY]: Password 6 dấu cách ('      ') [UI-REGISTER-0031]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 31 |
| 2 | **ID/Mã kiểm thử** | UI-REGISTER-0031 |
| 3 | **Tên kiểm thử** | Validation /register [MONTHLY]: Password 6 dấu cách ('      ') [UI-REGISTER-0031] |
| 4 | **Mô tả kiểm thử** | Kiểm tra ràng buộc nhập liệu trang đăng ký với gói MONTHLY ($10.00): Password 6 dấu cách ('      '). |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite dev/preview build qua API Gateway (:8080) hoặc MSW/axios mock cô lập; localStorage sạch trước mỗi case; cookie HttpOnly refresh token bật withCredentials: true; viewport chuẩn 1280x800 (và 360x800 cho responsive). |
| 6 | **Các bước thực hiện** | 1. Mở /register và chọn gói MONTHLY ($10.00).<br>2. Điền các trường hợp lệ ngoại trừ trường kiểm thử {'password': '      ', 'confirmPassword': '      '}.<br>3. Bấm 'Complete Registration & Pay $10.00'.<br>4. Kiểm tra thông báo lỗi, trạng thái thẻ gói MONTHLY và network log. |
| 7 | **Dữ liệu để kiểm thử** | planType=MONTHLY; amount=$10.00; scenario="Password 6 dấu cách ('      ')"; overrides={'password': '      ', 'confirmPassword': '      '} |
| 8 | **Kết quả mong đợi** | Kiểm toán: client chỉ check length < 6 không trim, pass lên server để server từ chối. Thẻ gói MONTHLY vẫn giữ trạng thái được chọn ($10.00 USD) và localStorage không lưu token. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RegisterPage.jsx, AuthContext.jsx, api.js. |

### 32. UI-REGISTER-0032 — Validation /register [YEARLY]: Password 6 dấu cách ('      ') [UI-REGISTER-0032]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 32 |
| 2 | **ID/Mã kiểm thử** | UI-REGISTER-0032 |
| 3 | **Tên kiểm thử** | Validation /register [YEARLY]: Password 6 dấu cách ('      ') [UI-REGISTER-0032] |
| 4 | **Mô tả kiểm thử** | Kiểm tra ràng buộc nhập liệu trang đăng ký với gói YEARLY ($100.00): Password 6 dấu cách ('      '). |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite dev/preview build qua API Gateway (:8080) hoặc MSW/axios mock cô lập; localStorage sạch trước mỗi case; cookie HttpOnly refresh token bật withCredentials: true; viewport chuẩn 1280x800 (và 360x800 cho responsive). |
| 6 | **Các bước thực hiện** | 1. Mở /register và chọn gói YEARLY ($100.00).<br>2. Điền các trường hợp lệ ngoại trừ trường kiểm thử {'password': '      ', 'confirmPassword': '      '}.<br>3. Bấm 'Complete Registration & Pay $100.00'.<br>4. Kiểm tra thông báo lỗi, trạng thái thẻ gói YEARLY và network log. |
| 7 | **Dữ liệu để kiểm thử** | planType=YEARLY; amount=$100.00; scenario="Password 6 dấu cách ('      ')"; overrides={'password': '      ', 'confirmPassword': '      '} |
| 8 | **Kết quả mong đợi** | Kiểm toán: client chỉ check length < 6 không trim, pass lên server để server từ chối. Thẻ gói YEARLY vẫn giữ trạng thái được chọn ($100.00 USD) và localStorage không lưu token. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RegisterPage.jsx, AuthContext.jsx, api.js. |

### 33. UI-REGISTER-0033 — Validation /register [MONTHLY]: Password và Confirm Password khác nhau 1 ký tự hoa/thường [UI-REGISTER-0033]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 33 |
| 2 | **ID/Mã kiểm thử** | UI-REGISTER-0033 |
| 3 | **Tên kiểm thử** | Validation /register [MONTHLY]: Password và Confirm Password khác nhau 1 ký tự hoa/thường [UI-REGISTER-0033] |
| 4 | **Mô tả kiểm thử** | Kiểm tra ràng buộc nhập liệu trang đăng ký với gói MONTHLY ($10.00): Password và Confirm Password khác nhau 1 ký tự hoa/thường. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite dev/preview build qua API Gateway (:8080) hoặc MSW/axios mock cô lập; localStorage sạch trước mỗi case; cookie HttpOnly refresh token bật withCredentials: true; viewport chuẩn 1280x800 (và 360x800 cho responsive). |
| 6 | **Các bước thực hiện** | 1. Mở /register và chọn gói MONTHLY ($10.00).<br>2. Điền các trường hợp lệ ngoại trừ trường kiểm thử {'password': 'Password1', 'confirmPassword': 'password1'}.<br>3. Bấm 'Complete Registration & Pay $10.00'.<br>4. Kiểm tra thông báo lỗi, trạng thái thẻ gói MONTHLY và network log. |
| 7 | **Dữ liệu để kiểm thử** | planType=MONTHLY; amount=$10.00; scenario='Password và Confirm Password khác nhau 1 ký tự hoa/thường'; overrides={'password': 'Password1', 'confirmPassword': 'password1'} |
| 8 | **Kết quả mong đợi** | Hiển thị 'Passwords do not match.' và hint đỏ; không gọi API. Thẻ gói MONTHLY vẫn giữ trạng thái được chọn ($10.00 USD) và localStorage không lưu token. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RegisterPage.jsx, AuthContext.jsx, api.js. |

### 34. UI-REGISTER-0034 — Validation /register [YEARLY]: Password và Confirm Password khác nhau 1 ký tự hoa/thường [UI-REGISTER-0034]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 34 |
| 2 | **ID/Mã kiểm thử** | UI-REGISTER-0034 |
| 3 | **Tên kiểm thử** | Validation /register [YEARLY]: Password và Confirm Password khác nhau 1 ký tự hoa/thường [UI-REGISTER-0034] |
| 4 | **Mô tả kiểm thử** | Kiểm tra ràng buộc nhập liệu trang đăng ký với gói YEARLY ($100.00): Password và Confirm Password khác nhau 1 ký tự hoa/thường. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite dev/preview build qua API Gateway (:8080) hoặc MSW/axios mock cô lập; localStorage sạch trước mỗi case; cookie HttpOnly refresh token bật withCredentials: true; viewport chuẩn 1280x800 (và 360x800 cho responsive). |
| 6 | **Các bước thực hiện** | 1. Mở /register và chọn gói YEARLY ($100.00).<br>2. Điền các trường hợp lệ ngoại trừ trường kiểm thử {'password': 'Password1', 'confirmPassword': 'password1'}.<br>3. Bấm 'Complete Registration & Pay $100.00'.<br>4. Kiểm tra thông báo lỗi, trạng thái thẻ gói YEARLY và network log. |
| 7 | **Dữ liệu để kiểm thử** | planType=YEARLY; amount=$100.00; scenario='Password và Confirm Password khác nhau 1 ký tự hoa/thường'; overrides={'password': 'Password1', 'confirmPassword': 'password1'} |
| 8 | **Kết quả mong đợi** | Hiển thị 'Passwords do not match.' và hint đỏ; không gọi API. Thẻ gói YEARLY vẫn giữ trạng thái được chọn ($100.00 USD) và localStorage không lưu token. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RegisterPage.jsx, AuthContext.jsx, api.js. |

### 35. UI-REGISTER-0035 — Validation /register [MONTHLY]: Confirm Password để trống trong khi Password hợp lệ [UI-REGISTER-0035]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 35 |
| 2 | **ID/Mã kiểm thử** | UI-REGISTER-0035 |
| 3 | **Tên kiểm thử** | Validation /register [MONTHLY]: Confirm Password để trống trong khi Password hợp lệ [UI-REGISTER-0035] |
| 4 | **Mô tả kiểm thử** | Kiểm tra ràng buộc nhập liệu trang đăng ký với gói MONTHLY ($10.00): Confirm Password để trống trong khi Password hợp lệ. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite dev/preview build qua API Gateway (:8080) hoặc MSW/axios mock cô lập; localStorage sạch trước mỗi case; cookie HttpOnly refresh token bật withCredentials: true; viewport chuẩn 1280x800 (và 360x800 cho responsive). |
| 6 | **Các bước thực hiện** | 1. Mở /register và chọn gói MONTHLY ($10.00).<br>2. Điền các trường hợp lệ ngoại trừ trường kiểm thử {'password': 'Password123!', 'confirmPassword': ''}.<br>3. Bấm 'Complete Registration & Pay $10.00'.<br>4. Kiểm tra thông báo lỗi, trạng thái thẻ gói MONTHLY và network log. |
| 7 | **Dữ liệu để kiểm thử** | planType=MONTHLY; amount=$10.00; scenario='Confirm Password để trống trong khi Password hợp lệ'; overrides={'password': 'Password123!', 'confirmPassword': ''} |
| 8 | **Kết quả mong đợi** | Hiển thị 'Passwords do not match.'; không gọi API. Thẻ gói MONTHLY vẫn giữ trạng thái được chọn ($10.00 USD) và localStorage không lưu token. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RegisterPage.jsx, AuthContext.jsx, api.js. |

### 36. UI-REGISTER-0036 — Validation /register [YEARLY]: Confirm Password để trống trong khi Password hợp lệ [UI-REGISTER-0036]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 36 |
| 2 | **ID/Mã kiểm thử** | UI-REGISTER-0036 |
| 3 | **Tên kiểm thử** | Validation /register [YEARLY]: Confirm Password để trống trong khi Password hợp lệ [UI-REGISTER-0036] |
| 4 | **Mô tả kiểm thử** | Kiểm tra ràng buộc nhập liệu trang đăng ký với gói YEARLY ($100.00): Confirm Password để trống trong khi Password hợp lệ. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite dev/preview build qua API Gateway (:8080) hoặc MSW/axios mock cô lập; localStorage sạch trước mỗi case; cookie HttpOnly refresh token bật withCredentials: true; viewport chuẩn 1280x800 (và 360x800 cho responsive). |
| 6 | **Các bước thực hiện** | 1. Mở /register và chọn gói YEARLY ($100.00).<br>2. Điền các trường hợp lệ ngoại trừ trường kiểm thử {'password': 'Password123!', 'confirmPassword': ''}.<br>3. Bấm 'Complete Registration & Pay $100.00'.<br>4. Kiểm tra thông báo lỗi, trạng thái thẻ gói YEARLY và network log. |
| 7 | **Dữ liệu để kiểm thử** | planType=YEARLY; amount=$100.00; scenario='Confirm Password để trống trong khi Password hợp lệ'; overrides={'password': 'Password123!', 'confirmPassword': ''} |
| 8 | **Kết quả mong đợi** | Hiển thị 'Passwords do not match.'; không gọi API. Thẻ gói YEARLY vẫn giữ trạng thái được chọn ($100.00 USD) và localStorage không lưu token. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RegisterPage.jsx, AuthContext.jsx, api.js. |

### 37. UI-REGISTER-0037 — Validation /register [MONTHLY]: Thiếu Cardholder Name (rỗng) [UI-REGISTER-0037]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 37 |
| 2 | **ID/Mã kiểm thử** | UI-REGISTER-0037 |
| 3 | **Tên kiểm thử** | Validation /register [MONTHLY]: Thiếu Cardholder Name (rỗng) [UI-REGISTER-0037] |
| 4 | **Mô tả kiểm thử** | Kiểm tra ràng buộc nhập liệu trang đăng ký với gói MONTHLY ($10.00): Thiếu Cardholder Name (rỗng). |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite dev/preview build qua API Gateway (:8080) hoặc MSW/axios mock cô lập; localStorage sạch trước mỗi case; cookie HttpOnly refresh token bật withCredentials: true; viewport chuẩn 1280x800 (và 360x800 cho responsive). |
| 6 | **Các bước thực hiện** | 1. Mở /register và chọn gói MONTHLY ($10.00).<br>2. Điền các trường hợp lệ ngoại trừ trường kiểm thử {'cardHolderName': ''}.<br>3. Bấm 'Complete Registration & Pay $10.00'.<br>4. Kiểm tra thông báo lỗi, trạng thái thẻ gói MONTHLY và network log. |
| 7 | **Dữ liệu để kiểm thử** | planType=MONTHLY; amount=$10.00; scenario='Thiếu Cardholder Name (rỗng)'; overrides={'cardHolderName': ''} |
| 8 | **Kết quả mong đợi** | Hiển thị 'Please complete all payment details.'; không gọi API. Thẻ gói MONTHLY vẫn giữ trạng thái được chọn ($10.00 USD) và localStorage không lưu token. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RegisterPage.jsx, AuthContext.jsx, api.js. |

### 38. UI-REGISTER-0038 — Validation /register [YEARLY]: Thiếu Cardholder Name (rỗng) [UI-REGISTER-0038]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 38 |
| 2 | **ID/Mã kiểm thử** | UI-REGISTER-0038 |
| 3 | **Tên kiểm thử** | Validation /register [YEARLY]: Thiếu Cardholder Name (rỗng) [UI-REGISTER-0038] |
| 4 | **Mô tả kiểm thử** | Kiểm tra ràng buộc nhập liệu trang đăng ký với gói YEARLY ($100.00): Thiếu Cardholder Name (rỗng). |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite dev/preview build qua API Gateway (:8080) hoặc MSW/axios mock cô lập; localStorage sạch trước mỗi case; cookie HttpOnly refresh token bật withCredentials: true; viewport chuẩn 1280x800 (và 360x800 cho responsive). |
| 6 | **Các bước thực hiện** | 1. Mở /register và chọn gói YEARLY ($100.00).<br>2. Điền các trường hợp lệ ngoại trừ trường kiểm thử {'cardHolderName': ''}.<br>3. Bấm 'Complete Registration & Pay $100.00'.<br>4. Kiểm tra thông báo lỗi, trạng thái thẻ gói YEARLY và network log. |
| 7 | **Dữ liệu để kiểm thử** | planType=YEARLY; amount=$100.00; scenario='Thiếu Cardholder Name (rỗng)'; overrides={'cardHolderName': ''} |
| 8 | **Kết quả mong đợi** | Hiển thị 'Please complete all payment details.'; không gọi API. Thẻ gói YEARLY vẫn giữ trạng thái được chọn ($100.00 USD) và localStorage không lưu token. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RegisterPage.jsx, AuthContext.jsx, api.js. |

### 39. UI-REGISTER-0039 — Validation /register [MONTHLY]: Thiếu Card Number (rỗng) [UI-REGISTER-0039]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 39 |
| 2 | **ID/Mã kiểm thử** | UI-REGISTER-0039 |
| 3 | **Tên kiểm thử** | Validation /register [MONTHLY]: Thiếu Card Number (rỗng) [UI-REGISTER-0039] |
| 4 | **Mô tả kiểm thử** | Kiểm tra ràng buộc nhập liệu trang đăng ký với gói MONTHLY ($10.00): Thiếu Card Number (rỗng). |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite dev/preview build qua API Gateway (:8080) hoặc MSW/axios mock cô lập; localStorage sạch trước mỗi case; cookie HttpOnly refresh token bật withCredentials: true; viewport chuẩn 1280x800 (và 360x800 cho responsive). |
| 6 | **Các bước thực hiện** | 1. Mở /register và chọn gói MONTHLY ($10.00).<br>2. Điền các trường hợp lệ ngoại trừ trường kiểm thử {'cardNumber': ''}.<br>3. Bấm 'Complete Registration & Pay $10.00'.<br>4. Kiểm tra thông báo lỗi, trạng thái thẻ gói MONTHLY và network log. |
| 7 | **Dữ liệu để kiểm thử** | planType=MONTHLY; amount=$10.00; scenario='Thiếu Card Number (rỗng)'; overrides={'cardNumber': ''} |
| 8 | **Kết quả mong đợi** | Hiển thị 'Please complete all payment details.'; không gọi API. Thẻ gói MONTHLY vẫn giữ trạng thái được chọn ($10.00 USD) và localStorage không lưu token. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RegisterPage.jsx, AuthContext.jsx, api.js. |

### 40. UI-REGISTER-0040 — Validation /register [YEARLY]: Thiếu Card Number (rỗng) [UI-REGISTER-0040]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 40 |
| 2 | **ID/Mã kiểm thử** | UI-REGISTER-0040 |
| 3 | **Tên kiểm thử** | Validation /register [YEARLY]: Thiếu Card Number (rỗng) [UI-REGISTER-0040] |
| 4 | **Mô tả kiểm thử** | Kiểm tra ràng buộc nhập liệu trang đăng ký với gói YEARLY ($100.00): Thiếu Card Number (rỗng). |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite dev/preview build qua API Gateway (:8080) hoặc MSW/axios mock cô lập; localStorage sạch trước mỗi case; cookie HttpOnly refresh token bật withCredentials: true; viewport chuẩn 1280x800 (và 360x800 cho responsive). |
| 6 | **Các bước thực hiện** | 1. Mở /register và chọn gói YEARLY ($100.00).<br>2. Điền các trường hợp lệ ngoại trừ trường kiểm thử {'cardNumber': ''}.<br>3. Bấm 'Complete Registration & Pay $100.00'.<br>4. Kiểm tra thông báo lỗi, trạng thái thẻ gói YEARLY và network log. |
| 7 | **Dữ liệu để kiểm thử** | planType=YEARLY; amount=$100.00; scenario='Thiếu Card Number (rỗng)'; overrides={'cardNumber': ''} |
| 8 | **Kết quả mong đợi** | Hiển thị 'Please complete all payment details.'; không gọi API. Thẻ gói YEARLY vẫn giữ trạng thái được chọn ($100.00 USD) và localStorage không lưu token. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RegisterPage.jsx, AuthContext.jsx, api.js. |

### 41. UI-REGISTER-0041 — Validation /register [MONTHLY]: Thiếu Expiry Date (rỗng) [UI-REGISTER-0041]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 41 |
| 2 | **ID/Mã kiểm thử** | UI-REGISTER-0041 |
| 3 | **Tên kiểm thử** | Validation /register [MONTHLY]: Thiếu Expiry Date (rỗng) [UI-REGISTER-0041] |
| 4 | **Mô tả kiểm thử** | Kiểm tra ràng buộc nhập liệu trang đăng ký với gói MONTHLY ($10.00): Thiếu Expiry Date (rỗng). |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite dev/preview build qua API Gateway (:8080) hoặc MSW/axios mock cô lập; localStorage sạch trước mỗi case; cookie HttpOnly refresh token bật withCredentials: true; viewport chuẩn 1280x800 (và 360x800 cho responsive). |
| 6 | **Các bước thực hiện** | 1. Mở /register và chọn gói MONTHLY ($10.00).<br>2. Điền các trường hợp lệ ngoại trừ trường kiểm thử {'expiryDate': ''}.<br>3. Bấm 'Complete Registration & Pay $10.00'.<br>4. Kiểm tra thông báo lỗi, trạng thái thẻ gói MONTHLY và network log. |
| 7 | **Dữ liệu để kiểm thử** | planType=MONTHLY; amount=$10.00; scenario='Thiếu Expiry Date (rỗng)'; overrides={'expiryDate': ''} |
| 8 | **Kết quả mong đợi** | Hiển thị 'Please complete all payment details.'; không gọi API. Thẻ gói MONTHLY vẫn giữ trạng thái được chọn ($10.00 USD) và localStorage không lưu token. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RegisterPage.jsx, AuthContext.jsx, api.js. |

### 42. UI-REGISTER-0042 — Validation /register [YEARLY]: Thiếu Expiry Date (rỗng) [UI-REGISTER-0042]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 42 |
| 2 | **ID/Mã kiểm thử** | UI-REGISTER-0042 |
| 3 | **Tên kiểm thử** | Validation /register [YEARLY]: Thiếu Expiry Date (rỗng) [UI-REGISTER-0042] |
| 4 | **Mô tả kiểm thử** | Kiểm tra ràng buộc nhập liệu trang đăng ký với gói YEARLY ($100.00): Thiếu Expiry Date (rỗng). |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite dev/preview build qua API Gateway (:8080) hoặc MSW/axios mock cô lập; localStorage sạch trước mỗi case; cookie HttpOnly refresh token bật withCredentials: true; viewport chuẩn 1280x800 (và 360x800 cho responsive). |
| 6 | **Các bước thực hiện** | 1. Mở /register và chọn gói YEARLY ($100.00).<br>2. Điền các trường hợp lệ ngoại trừ trường kiểm thử {'expiryDate': ''}.<br>3. Bấm 'Complete Registration & Pay $100.00'.<br>4. Kiểm tra thông báo lỗi, trạng thái thẻ gói YEARLY và network log. |
| 7 | **Dữ liệu để kiểm thử** | planType=YEARLY; amount=$100.00; scenario='Thiếu Expiry Date (rỗng)'; overrides={'expiryDate': ''} |
| 8 | **Kết quả mong đợi** | Hiển thị 'Please complete all payment details.'; không gọi API. Thẻ gói YEARLY vẫn giữ trạng thái được chọn ($100.00 USD) và localStorage không lưu token. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RegisterPage.jsx, AuthContext.jsx, api.js. |

### 43. UI-REGISTER-0043 — Validation /register [MONTHLY]: Thiếu CVV (rỗng) [UI-REGISTER-0043]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 43 |
| 2 | **ID/Mã kiểm thử** | UI-REGISTER-0043 |
| 3 | **Tên kiểm thử** | Validation /register [MONTHLY]: Thiếu CVV (rỗng) [UI-REGISTER-0043] |
| 4 | **Mô tả kiểm thử** | Kiểm tra ràng buộc nhập liệu trang đăng ký với gói MONTHLY ($10.00): Thiếu CVV (rỗng). |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite dev/preview build qua API Gateway (:8080) hoặc MSW/axios mock cô lập; localStorage sạch trước mỗi case; cookie HttpOnly refresh token bật withCredentials: true; viewport chuẩn 1280x800 (và 360x800 cho responsive). |
| 6 | **Các bước thực hiện** | 1. Mở /register và chọn gói MONTHLY ($10.00).<br>2. Điền các trường hợp lệ ngoại trừ trường kiểm thử {'cvv': ''}.<br>3. Bấm 'Complete Registration & Pay $10.00'.<br>4. Kiểm tra thông báo lỗi, trạng thái thẻ gói MONTHLY và network log. |
| 7 | **Dữ liệu để kiểm thử** | planType=MONTHLY; amount=$10.00; scenario='Thiếu CVV (rỗng)'; overrides={'cvv': ''} |
| 8 | **Kết quả mong đợi** | Hiển thị 'Please complete all payment details.'; không gọi API. Thẻ gói MONTHLY vẫn giữ trạng thái được chọn ($10.00 USD) và localStorage không lưu token. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RegisterPage.jsx, AuthContext.jsx, api.js. |

### 44. UI-REGISTER-0044 — Validation /register [YEARLY]: Thiếu CVV (rỗng) [UI-REGISTER-0044]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 44 |
| 2 | **ID/Mã kiểm thử** | UI-REGISTER-0044 |
| 3 | **Tên kiểm thử** | Validation /register [YEARLY]: Thiếu CVV (rỗng) [UI-REGISTER-0044] |
| 4 | **Mô tả kiểm thử** | Kiểm tra ràng buộc nhập liệu trang đăng ký với gói YEARLY ($100.00): Thiếu CVV (rỗng). |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite dev/preview build qua API Gateway (:8080) hoặc MSW/axios mock cô lập; localStorage sạch trước mỗi case; cookie HttpOnly refresh token bật withCredentials: true; viewport chuẩn 1280x800 (và 360x800 cho responsive). |
| 6 | **Các bước thực hiện** | 1. Mở /register và chọn gói YEARLY ($100.00).<br>2. Điền các trường hợp lệ ngoại trừ trường kiểm thử {'cvv': ''}.<br>3. Bấm 'Complete Registration & Pay $100.00'.<br>4. Kiểm tra thông báo lỗi, trạng thái thẻ gói YEARLY và network log. |
| 7 | **Dữ liệu để kiểm thử** | planType=YEARLY; amount=$100.00; scenario='Thiếu CVV (rỗng)'; overrides={'cvv': ''} |
| 8 | **Kết quả mong đợi** | Hiển thị 'Please complete all payment details.'; không gọi API. Thẻ gói YEARLY vẫn giữ trạng thái được chọn ($100.00 USD) và localStorage không lưu token. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RegisterPage.jsx, AuthContext.jsx, api.js. |

### 45. UI-REGISTER-0045 — Validation /register [MONTHLY]: Cardholder Name chỉ chứa khoảng trắng ('   ') [UI-REGISTER-0045]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 45 |
| 2 | **ID/Mã kiểm thử** | UI-REGISTER-0045 |
| 3 | **Tên kiểm thử** | Validation /register [MONTHLY]: Cardholder Name chỉ chứa khoảng trắng ('   ') [UI-REGISTER-0045] |
| 4 | **Mô tả kiểm thử** | Kiểm tra ràng buộc nhập liệu trang đăng ký với gói MONTHLY ($10.00): Cardholder Name chỉ chứa khoảng trắng ('   '). |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite dev/preview build qua API Gateway (:8080) hoặc MSW/axios mock cô lập; localStorage sạch trước mỗi case; cookie HttpOnly refresh token bật withCredentials: true; viewport chuẩn 1280x800 (và 360x800 cho responsive). |
| 6 | **Các bước thực hiện** | 1. Mở /register và chọn gói MONTHLY ($10.00).<br>2. Điền các trường hợp lệ ngoại trừ trường kiểm thử {'cardHolderName': '   '}.<br>3. Bấm 'Complete Registration & Pay $10.00'.<br>4. Kiểm tra thông báo lỗi, trạng thái thẻ gói MONTHLY và network log. |
| 7 | **Dữ liệu để kiểm thử** | planType=MONTHLY; amount=$10.00; scenario="Cardholder Name chỉ chứa khoảng trắng ('   ')"; overrides={'cardHolderName': '   '} |
| 8 | **Kết quả mong đợi** | Kiểm toán Senior QA: RegisterPage L51 kiểm tra !formData.cardHolderName (không .trim()), nên chuỗi toàn khoảng trắng vượt qua client validation và đẩy xuống server. Thẻ gói MONTHLY vẫn giữ trạng thái được chọn ($10.00 USD) và localStorage không lưu token. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RegisterPage.jsx, AuthContext.jsx, api.js. |

### 46. UI-REGISTER-0046 — Validation /register [YEARLY]: Cardholder Name chỉ chứa khoảng trắng ('   ') [UI-REGISTER-0046]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 46 |
| 2 | **ID/Mã kiểm thử** | UI-REGISTER-0046 |
| 3 | **Tên kiểm thử** | Validation /register [YEARLY]: Cardholder Name chỉ chứa khoảng trắng ('   ') [UI-REGISTER-0046] |
| 4 | **Mô tả kiểm thử** | Kiểm tra ràng buộc nhập liệu trang đăng ký với gói YEARLY ($100.00): Cardholder Name chỉ chứa khoảng trắng ('   '). |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite dev/preview build qua API Gateway (:8080) hoặc MSW/axios mock cô lập; localStorage sạch trước mỗi case; cookie HttpOnly refresh token bật withCredentials: true; viewport chuẩn 1280x800 (và 360x800 cho responsive). |
| 6 | **Các bước thực hiện** | 1. Mở /register và chọn gói YEARLY ($100.00).<br>2. Điền các trường hợp lệ ngoại trừ trường kiểm thử {'cardHolderName': '   '}.<br>3. Bấm 'Complete Registration & Pay $100.00'.<br>4. Kiểm tra thông báo lỗi, trạng thái thẻ gói YEARLY và network log. |
| 7 | **Dữ liệu để kiểm thử** | planType=YEARLY; amount=$100.00; scenario="Cardholder Name chỉ chứa khoảng trắng ('   ')"; overrides={'cardHolderName': '   '} |
| 8 | **Kết quả mong đợi** | Kiểm toán Senior QA: RegisterPage L51 kiểm tra !formData.cardHolderName (không .trim()), nên chuỗi toàn khoảng trắng vượt qua client validation và đẩy xuống server. Thẻ gói YEARLY vẫn giữ trạng thái được chọn ($100.00 USD) và localStorage không lưu token. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RegisterPage.jsx, AuthContext.jsx, api.js. |

### 47. UI-REGISTER-0047 — Validation /register [MONTHLY]: Card Number chỉ chứa khoảng trắng ('    ') [UI-REGISTER-0047]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 47 |
| 2 | **ID/Mã kiểm thử** | UI-REGISTER-0047 |
| 3 | **Tên kiểm thử** | Validation /register [MONTHLY]: Card Number chỉ chứa khoảng trắng ('    ') [UI-REGISTER-0047] |
| 4 | **Mô tả kiểm thử** | Kiểm tra ràng buộc nhập liệu trang đăng ký với gói MONTHLY ($10.00): Card Number chỉ chứa khoảng trắng ('    '). |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite dev/preview build qua API Gateway (:8080) hoặc MSW/axios mock cô lập; localStorage sạch trước mỗi case; cookie HttpOnly refresh token bật withCredentials: true; viewport chuẩn 1280x800 (và 360x800 cho responsive). |
| 6 | **Các bước thực hiện** | 1. Mở /register và chọn gói MONTHLY ($10.00).<br>2. Điền các trường hợp lệ ngoại trừ trường kiểm thử {'cardNumber': '    '}.<br>3. Bấm 'Complete Registration & Pay $10.00'.<br>4. Kiểm tra thông báo lỗi, trạng thái thẻ gói MONTHLY và network log. |
| 7 | **Dữ liệu để kiểm thử** | planType=MONTHLY; amount=$10.00; scenario="Card Number chỉ chứa khoảng trắng ('    ')"; overrides={'cardNumber': '    '} |
| 8 | **Kết quả mong đợi** | Kiểm toán Senior QA: vượt qua check truthy client, backend phải trả 400 và UI hiển thị lỗi từ server. Thẻ gói MONTHLY vẫn giữ trạng thái được chọn ($10.00 USD) và localStorage không lưu token. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RegisterPage.jsx, AuthContext.jsx, api.js. |

### 48. UI-REGISTER-0048 — Validation /register [YEARLY]: Card Number chỉ chứa khoảng trắng ('    ') [UI-REGISTER-0048]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 48 |
| 2 | **ID/Mã kiểm thử** | UI-REGISTER-0048 |
| 3 | **Tên kiểm thử** | Validation /register [YEARLY]: Card Number chỉ chứa khoảng trắng ('    ') [UI-REGISTER-0048] |
| 4 | **Mô tả kiểm thử** | Kiểm tra ràng buộc nhập liệu trang đăng ký với gói YEARLY ($100.00): Card Number chỉ chứa khoảng trắng ('    '). |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite dev/preview build qua API Gateway (:8080) hoặc MSW/axios mock cô lập; localStorage sạch trước mỗi case; cookie HttpOnly refresh token bật withCredentials: true; viewport chuẩn 1280x800 (và 360x800 cho responsive). |
| 6 | **Các bước thực hiện** | 1. Mở /register và chọn gói YEARLY ($100.00).<br>2. Điền các trường hợp lệ ngoại trừ trường kiểm thử {'cardNumber': '    '}.<br>3. Bấm 'Complete Registration & Pay $100.00'.<br>4. Kiểm tra thông báo lỗi, trạng thái thẻ gói YEARLY và network log. |
| 7 | **Dữ liệu để kiểm thử** | planType=YEARLY; amount=$100.00; scenario="Card Number chỉ chứa khoảng trắng ('    ')"; overrides={'cardNumber': '    '} |
| 8 | **Kết quả mong đợi** | Kiểm toán Senior QA: vượt qua check truthy client, backend phải trả 400 và UI hiển thị lỗi từ server. Thẻ gói YEARLY vẫn giữ trạng thái được chọn ($100.00 USD) và localStorage không lưu token. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RegisterPage.jsx, AuthContext.jsx, api.js. |

### 49. UI-REGISTER-0049 — Validation /register [MONTHLY]: CVV vượt quá 4 ký tự ('12345') [UI-REGISTER-0049]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 49 |
| 2 | **ID/Mã kiểm thử** | UI-REGISTER-0049 |
| 3 | **Tên kiểm thử** | Validation /register [MONTHLY]: CVV vượt quá 4 ký tự ('12345') [UI-REGISTER-0049] |
| 4 | **Mô tả kiểm thử** | Kiểm tra ràng buộc nhập liệu trang đăng ký với gói MONTHLY ($10.00): CVV vượt quá 4 ký tự ('12345'). |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite dev/preview build qua API Gateway (:8080) hoặc MSW/axios mock cô lập; localStorage sạch trước mỗi case; cookie HttpOnly refresh token bật withCredentials: true; viewport chuẩn 1280x800 (và 360x800 cho responsive). |
| 6 | **Các bước thực hiện** | 1. Mở /register và chọn gói MONTHLY ($10.00).<br>2. Điền các trường hợp lệ ngoại trừ trường kiểm thử {'cvv': '12345'}.<br>3. Bấm 'Complete Registration & Pay $10.00'.<br>4. Kiểm tra thông báo lỗi, trạng thái thẻ gói MONTHLY và network log. |
| 7 | **Dữ liệu để kiểm thử** | planType=MONTHLY; amount=$10.00; scenario="CVV vượt quá 4 ký tự ('12345')"; overrides={'cvv': '12345'} |
| 8 | **Kết quả mong đợi** | Thuộc tính maxLength={4} trên #pay-cvv giới hạn nhập tối đa 4 ký tự; trường là type='password' che số CVV. Thẻ gói MONTHLY vẫn giữ trạng thái được chọn ($10.00 USD) và localStorage không lưu token. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RegisterPage.jsx, AuthContext.jsx, api.js. |

### 50. UI-REGISTER-0050 — Validation /register [YEARLY]: CVV vượt quá 4 ký tự ('12345') [UI-REGISTER-0050]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 50 |
| 2 | **ID/Mã kiểm thử** | UI-REGISTER-0050 |
| 3 | **Tên kiểm thử** | Validation /register [YEARLY]: CVV vượt quá 4 ký tự ('12345') [UI-REGISTER-0050] |
| 4 | **Mô tả kiểm thử** | Kiểm tra ràng buộc nhập liệu trang đăng ký với gói YEARLY ($100.00): CVV vượt quá 4 ký tự ('12345'). |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite dev/preview build qua API Gateway (:8080) hoặc MSW/axios mock cô lập; localStorage sạch trước mỗi case; cookie HttpOnly refresh token bật withCredentials: true; viewport chuẩn 1280x800 (và 360x800 cho responsive). |
| 6 | **Các bước thực hiện** | 1. Mở /register và chọn gói YEARLY ($100.00).<br>2. Điền các trường hợp lệ ngoại trừ trường kiểm thử {'cvv': '12345'}.<br>3. Bấm 'Complete Registration & Pay $100.00'.<br>4. Kiểm tra thông báo lỗi, trạng thái thẻ gói YEARLY và network log. |
| 7 | **Dữ liệu để kiểm thử** | planType=YEARLY; amount=$100.00; scenario="CVV vượt quá 4 ký tự ('12345')"; overrides={'cvv': '12345'} |
| 8 | **Kết quả mong đợi** | Thuộc tính maxLength={4} trên #pay-cvv giới hạn nhập tối đa 4 ký tự; trường là type='password' che số CVV. Thẻ gói YEARLY vẫn giữ trạng thái được chọn ($100.00 USD) và localStorage không lưu token. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RegisterPage.jsx, AuthContext.jsx, api.js. |

### 51. UI-REGISTER-0051 — Validation /register [MONTHLY]: CVV 3 chữ số chuẩn Visa/Mastercard ('123') [UI-REGISTER-0051]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 51 |
| 2 | **ID/Mã kiểm thử** | UI-REGISTER-0051 |
| 3 | **Tên kiểm thử** | Validation /register [MONTHLY]: CVV 3 chữ số chuẩn Visa/Mastercard ('123') [UI-REGISTER-0051] |
| 4 | **Mô tả kiểm thử** | Kiểm tra ràng buộc nhập liệu trang đăng ký với gói MONTHLY ($10.00): CVV 3 chữ số chuẩn Visa/Mastercard ('123'). |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite dev/preview build qua API Gateway (:8080) hoặc MSW/axios mock cô lập; localStorage sạch trước mỗi case; cookie HttpOnly refresh token bật withCredentials: true; viewport chuẩn 1280x800 (và 360x800 cho responsive). |
| 6 | **Các bước thực hiện** | 1. Mở /register và chọn gói MONTHLY ($10.00).<br>2. Điền các trường hợp lệ ngoại trừ trường kiểm thử {'cvv': '123'}.<br>3. Bấm 'Complete Registration & Pay $10.00'.<br>4. Kiểm tra thông báo lỗi, trạng thái thẻ gói MONTHLY và network log. |
| 7 | **Dữ liệu để kiểm thử** | planType=MONTHLY; amount=$10.00; scenario="CVV 3 chữ số chuẩn Visa/Mastercard ('123')"; overrides={'cvv': '123'} |
| 8 | **Kết quả mong đợi** | Hợp lệ, được che bằng dấu chấm password. Thẻ gói MONTHLY vẫn giữ trạng thái được chọn ($10.00 USD) và localStorage không lưu token. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RegisterPage.jsx, AuthContext.jsx, api.js. |

### 52. UI-REGISTER-0052 — Validation /register [YEARLY]: CVV 3 chữ số chuẩn Visa/Mastercard ('123') [UI-REGISTER-0052]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 52 |
| 2 | **ID/Mã kiểm thử** | UI-REGISTER-0052 |
| 3 | **Tên kiểm thử** | Validation /register [YEARLY]: CVV 3 chữ số chuẩn Visa/Mastercard ('123') [UI-REGISTER-0052] |
| 4 | **Mô tả kiểm thử** | Kiểm tra ràng buộc nhập liệu trang đăng ký với gói YEARLY ($100.00): CVV 3 chữ số chuẩn Visa/Mastercard ('123'). |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite dev/preview build qua API Gateway (:8080) hoặc MSW/axios mock cô lập; localStorage sạch trước mỗi case; cookie HttpOnly refresh token bật withCredentials: true; viewport chuẩn 1280x800 (và 360x800 cho responsive). |
| 6 | **Các bước thực hiện** | 1. Mở /register và chọn gói YEARLY ($100.00).<br>2. Điền các trường hợp lệ ngoại trừ trường kiểm thử {'cvv': '123'}.<br>3. Bấm 'Complete Registration & Pay $100.00'.<br>4. Kiểm tra thông báo lỗi, trạng thái thẻ gói YEARLY và network log. |
| 7 | **Dữ liệu để kiểm thử** | planType=YEARLY; amount=$100.00; scenario="CVV 3 chữ số chuẩn Visa/Mastercard ('123')"; overrides={'cvv': '123'} |
| 8 | **Kết quả mong đợi** | Hợp lệ, được che bằng dấu chấm password. Thẻ gói YEARLY vẫn giữ trạng thái được chọn ($100.00 USD) và localStorage không lưu token. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RegisterPage.jsx, AuthContext.jsx, api.js. |

### 53. UI-REGISTER-0053 — Validation /register [MONTHLY]: CVV 4 chữ số chuẩn Amex ('1234') [UI-REGISTER-0053]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 53 |
| 2 | **ID/Mã kiểm thử** | UI-REGISTER-0053 |
| 3 | **Tên kiểm thử** | Validation /register [MONTHLY]: CVV 4 chữ số chuẩn Amex ('1234') [UI-REGISTER-0053] |
| 4 | **Mô tả kiểm thử** | Kiểm tra ràng buộc nhập liệu trang đăng ký với gói MONTHLY ($10.00): CVV 4 chữ số chuẩn Amex ('1234'). |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite dev/preview build qua API Gateway (:8080) hoặc MSW/axios mock cô lập; localStorage sạch trước mỗi case; cookie HttpOnly refresh token bật withCredentials: true; viewport chuẩn 1280x800 (và 360x800 cho responsive). |
| 6 | **Các bước thực hiện** | 1. Mở /register và chọn gói MONTHLY ($10.00).<br>2. Điền các trường hợp lệ ngoại trừ trường kiểm thử {'cvv': '1234'}.<br>3. Bấm 'Complete Registration & Pay $10.00'.<br>4. Kiểm tra thông báo lỗi, trạng thái thẻ gói MONTHLY và network log. |
| 7 | **Dữ liệu để kiểm thử** | planType=MONTHLY; amount=$10.00; scenario="CVV 4 chữ số chuẩn Amex ('1234')"; overrides={'cvv': '1234'} |
| 8 | **Kết quả mong đợi** | Hợp lệ, được chấp nhận bởi maxLength={4}. Thẻ gói MONTHLY vẫn giữ trạng thái được chọn ($10.00 USD) và localStorage không lưu token. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RegisterPage.jsx, AuthContext.jsx, api.js. |

### 54. UI-REGISTER-0054 — Validation /register [YEARLY]: CVV 4 chữ số chuẩn Amex ('1234') [UI-REGISTER-0054]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 54 |
| 2 | **ID/Mã kiểm thử** | UI-REGISTER-0054 |
| 3 | **Tên kiểm thử** | Validation /register [YEARLY]: CVV 4 chữ số chuẩn Amex ('1234') [UI-REGISTER-0054] |
| 4 | **Mô tả kiểm thử** | Kiểm tra ràng buộc nhập liệu trang đăng ký với gói YEARLY ($100.00): CVV 4 chữ số chuẩn Amex ('1234'). |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite dev/preview build qua API Gateway (:8080) hoặc MSW/axios mock cô lập; localStorage sạch trước mỗi case; cookie HttpOnly refresh token bật withCredentials: true; viewport chuẩn 1280x800 (và 360x800 cho responsive). |
| 6 | **Các bước thực hiện** | 1. Mở /register và chọn gói YEARLY ($100.00).<br>2. Điền các trường hợp lệ ngoại trừ trường kiểm thử {'cvv': '1234'}.<br>3. Bấm 'Complete Registration & Pay $100.00'.<br>4. Kiểm tra thông báo lỗi, trạng thái thẻ gói YEARLY và network log. |
| 7 | **Dữ liệu để kiểm thử** | planType=YEARLY; amount=$100.00; scenario="CVV 4 chữ số chuẩn Amex ('1234')"; overrides={'cvv': '1234'} |
| 8 | **Kết quả mong đợi** | Hợp lệ, được chấp nhận bởi maxLength={4}. Thẻ gói YEARLY vẫn giữ trạng thái được chọn ($100.00 USD) và localStorage không lưu token. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RegisterPage.jsx, AuthContext.jsx, api.js. |

### 55. UI-REGISTER-0055 — Validation /register [MONTHLY]: Phone để trống (trường optional) [UI-REGISTER-0055]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 55 |
| 2 | **ID/Mã kiểm thử** | UI-REGISTER-0055 |
| 3 | **Tên kiểm thử** | Validation /register [MONTHLY]: Phone để trống (trường optional) [UI-REGISTER-0055] |
| 4 | **Mô tả kiểm thử** | Kiểm tra ràng buộc nhập liệu trang đăng ký với gói MONTHLY ($10.00): Phone để trống (trường optional). |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite dev/preview build qua API Gateway (:8080) hoặc MSW/axios mock cô lập; localStorage sạch trước mỗi case; cookie HttpOnly refresh token bật withCredentials: true; viewport chuẩn 1280x800 (và 360x800 cho responsive). |
| 6 | **Các bước thực hiện** | 1. Mở /register và chọn gói MONTHLY ($10.00).<br>2. Điền các trường hợp lệ ngoại trừ trường kiểm thử {'phone': ''}.<br>3. Bấm 'Complete Registration & Pay $10.00'.<br>4. Kiểm tra thông báo lỗi, trạng thái thẻ gói MONTHLY và network log. |
| 7 | **Dữ liệu để kiểm thử** | planType=MONTHLY; amount=$10.00; scenario='Phone để trống (trường optional)'; overrides={'phone': ''} |
| 8 | **Kết quả mong đợi** | Không chặn submit; gửi phone='' hợp lệ lên API. Thẻ gói MONTHLY vẫn giữ trạng thái được chọn ($10.00 USD) và localStorage không lưu token. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RegisterPage.jsx, AuthContext.jsx, api.js. |

### 56. UI-REGISTER-0056 — Validation /register [YEARLY]: Phone để trống (trường optional) [UI-REGISTER-0056]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 56 |
| 2 | **ID/Mã kiểm thử** | UI-REGISTER-0056 |
| 3 | **Tên kiểm thử** | Validation /register [YEARLY]: Phone để trống (trường optional) [UI-REGISTER-0056] |
| 4 | **Mô tả kiểm thử** | Kiểm tra ràng buộc nhập liệu trang đăng ký với gói YEARLY ($100.00): Phone để trống (trường optional). |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite dev/preview build qua API Gateway (:8080) hoặc MSW/axios mock cô lập; localStorage sạch trước mỗi case; cookie HttpOnly refresh token bật withCredentials: true; viewport chuẩn 1280x800 (và 360x800 cho responsive). |
| 6 | **Các bước thực hiện** | 1. Mở /register và chọn gói YEARLY ($100.00).<br>2. Điền các trường hợp lệ ngoại trừ trường kiểm thử {'phone': ''}.<br>3. Bấm 'Complete Registration & Pay $100.00'.<br>4. Kiểm tra thông báo lỗi, trạng thái thẻ gói YEARLY và network log. |
| 7 | **Dữ liệu để kiểm thử** | planType=YEARLY; amount=$100.00; scenario='Phone để trống (trường optional)'; overrides={'phone': ''} |
| 8 | **Kết quả mong đợi** | Không chặn submit; gửi phone='' hợp lệ lên API. Thẻ gói YEARLY vẫn giữ trạng thái được chọn ($100.00 USD) và localStorage không lưu token. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RegisterPage.jsx, AuthContext.jsx, api.js. |

### 57. UI-REGISTER-0057 — Validation /register [MONTHLY]: Phone chứa định dạng quốc tế ('+84 912-345-678') [UI-REGISTER-0057]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 57 |
| 2 | **ID/Mã kiểm thử** | UI-REGISTER-0057 |
| 3 | **Tên kiểm thử** | Validation /register [MONTHLY]: Phone chứa định dạng quốc tế ('+84 912-345-678') [UI-REGISTER-0057] |
| 4 | **Mô tả kiểm thử** | Kiểm tra ràng buộc nhập liệu trang đăng ký với gói MONTHLY ($10.00): Phone chứa định dạng quốc tế ('+84 912-345-678'). |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite dev/preview build qua API Gateway (:8080) hoặc MSW/axios mock cô lập; localStorage sạch trước mỗi case; cookie HttpOnly refresh token bật withCredentials: true; viewport chuẩn 1280x800 (và 360x800 cho responsive). |
| 6 | **Các bước thực hiện** | 1. Mở /register và chọn gói MONTHLY ($10.00).<br>2. Điền các trường hợp lệ ngoại trừ trường kiểm thử {'phone': '+84 912-345-678'}.<br>3. Bấm 'Complete Registration & Pay $10.00'.<br>4. Kiểm tra thông báo lỗi, trạng thái thẻ gói MONTHLY và network log. |
| 7 | **Dữ liệu để kiểm thử** | planType=MONTHLY; amount=$10.00; scenario="Phone chứa định dạng quốc tế ('+84 912-345-678')"; overrides={'phone': '+84 912-345-678'} |
| 8 | **Kết quả mong đợi** | Hợp lệ, gửi đúng lên API. Thẻ gói MONTHLY vẫn giữ trạng thái được chọn ($10.00 USD) và localStorage không lưu token. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RegisterPage.jsx, AuthContext.jsx, api.js. |

### 58. UI-REGISTER-0058 — Validation /register [YEARLY]: Phone chứa định dạng quốc tế ('+84 912-345-678') [UI-REGISTER-0058]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 58 |
| 2 | **ID/Mã kiểm thử** | UI-REGISTER-0058 |
| 3 | **Tên kiểm thử** | Validation /register [YEARLY]: Phone chứa định dạng quốc tế ('+84 912-345-678') [UI-REGISTER-0058] |
| 4 | **Mô tả kiểm thử** | Kiểm tra ràng buộc nhập liệu trang đăng ký với gói YEARLY ($100.00): Phone chứa định dạng quốc tế ('+84 912-345-678'). |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite dev/preview build qua API Gateway (:8080) hoặc MSW/axios mock cô lập; localStorage sạch trước mỗi case; cookie HttpOnly refresh token bật withCredentials: true; viewport chuẩn 1280x800 (và 360x800 cho responsive). |
| 6 | **Các bước thực hiện** | 1. Mở /register và chọn gói YEARLY ($100.00).<br>2. Điền các trường hợp lệ ngoại trừ trường kiểm thử {'phone': '+84 912-345-678'}.<br>3. Bấm 'Complete Registration & Pay $100.00'.<br>4. Kiểm tra thông báo lỗi, trạng thái thẻ gói YEARLY và network log. |
| 7 | **Dữ liệu để kiểm thử** | planType=YEARLY; amount=$100.00; scenario="Phone chứa định dạng quốc tế ('+84 912-345-678')"; overrides={'phone': '+84 912-345-678'} |
| 8 | **Kết quả mong đợi** | Hợp lệ, gửi đúng lên API. Thẻ gói YEARLY vẫn giữ trạng thái được chọn ($100.00 USD) và localStorage không lưu token. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RegisterPage.jsx, AuthContext.jsx, api.js. |

### 59. UI-REGISTER-0059 — Validation /register [MONTHLY]: Full Name để trống [UI-REGISTER-0059]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 59 |
| 2 | **ID/Mã kiểm thử** | UI-REGISTER-0059 |
| 3 | **Tên kiểm thử** | Validation /register [MONTHLY]: Full Name để trống [UI-REGISTER-0059] |
| 4 | **Mô tả kiểm thử** | Kiểm tra ràng buộc nhập liệu trang đăng ký với gói MONTHLY ($10.00): Full Name để trống. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite dev/preview build qua API Gateway (:8080) hoặc MSW/axios mock cô lập; localStorage sạch trước mỗi case; cookie HttpOnly refresh token bật withCredentials: true; viewport chuẩn 1280x800 (và 360x800 cho responsive). |
| 6 | **Các bước thực hiện** | 1. Mở /register và chọn gói MONTHLY ($10.00).<br>2. Điền các trường hợp lệ ngoại trừ trường kiểm thử {'fullName': ''}.<br>3. Bấm 'Complete Registration & Pay $10.00'.<br>4. Kiểm tra thông báo lỗi, trạng thái thẻ gói MONTHLY và network log. |
| 7 | **Dữ liệu để kiểm thử** | planType=MONTHLY; amount=$10.00; scenario='Full Name để trống'; overrides={'fullName': ''} |
| 8 | **Kết quả mong đợi** | HTML5 required chặn submit; nếu bypass thì server trả 400 và hiển thị alert-danger. Thẻ gói MONTHLY vẫn giữ trạng thái được chọn ($10.00 USD) và localStorage không lưu token. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RegisterPage.jsx, AuthContext.jsx, api.js. |

### 60. UI-REGISTER-0060 — Validation /register [YEARLY]: Full Name để trống [UI-REGISTER-0060]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 60 |
| 2 | **ID/Mã kiểm thử** | UI-REGISTER-0060 |
| 3 | **Tên kiểm thử** | Validation /register [YEARLY]: Full Name để trống [UI-REGISTER-0060] |
| 4 | **Mô tả kiểm thử** | Kiểm tra ràng buộc nhập liệu trang đăng ký với gói YEARLY ($100.00): Full Name để trống. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite dev/preview build qua API Gateway (:8080) hoặc MSW/axios mock cô lập; localStorage sạch trước mỗi case; cookie HttpOnly refresh token bật withCredentials: true; viewport chuẩn 1280x800 (và 360x800 cho responsive). |
| 6 | **Các bước thực hiện** | 1. Mở /register và chọn gói YEARLY ($100.00).<br>2. Điền các trường hợp lệ ngoại trừ trường kiểm thử {'fullName': ''}.<br>3. Bấm 'Complete Registration & Pay $100.00'.<br>4. Kiểm tra thông báo lỗi, trạng thái thẻ gói YEARLY và network log. |
| 7 | **Dữ liệu để kiểm thử** | planType=YEARLY; amount=$100.00; scenario='Full Name để trống'; overrides={'fullName': ''} |
| 8 | **Kết quả mong đợi** | HTML5 required chặn submit; nếu bypass thì server trả 400 và hiển thị alert-danger. Thẻ gói YEARLY vẫn giữ trạng thái được chọn ($100.00 USD) và localStorage không lưu token. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RegisterPage.jsx, AuthContext.jsx, api.js. |

### 61. UI-REGISTER-0061 — Validation /register [MONTHLY]: Username để trống [UI-REGISTER-0061]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 61 |
| 2 | **ID/Mã kiểm thử** | UI-REGISTER-0061 |
| 3 | **Tên kiểm thử** | Validation /register [MONTHLY]: Username để trống [UI-REGISTER-0061] |
| 4 | **Mô tả kiểm thử** | Kiểm tra ràng buộc nhập liệu trang đăng ký với gói MONTHLY ($10.00): Username để trống. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite dev/preview build qua API Gateway (:8080) hoặc MSW/axios mock cô lập; localStorage sạch trước mỗi case; cookie HttpOnly refresh token bật withCredentials: true; viewport chuẩn 1280x800 (và 360x800 cho responsive). |
| 6 | **Các bước thực hiện** | 1. Mở /register và chọn gói MONTHLY ($10.00).<br>2. Điền các trường hợp lệ ngoại trừ trường kiểm thử {'username': ''}.<br>3. Bấm 'Complete Registration & Pay $10.00'.<br>4. Kiểm tra thông báo lỗi, trạng thái thẻ gói MONTHLY và network log. |
| 7 | **Dữ liệu để kiểm thử** | planType=MONTHLY; amount=$10.00; scenario='Username để trống'; overrides={'username': ''} |
| 8 | **Kết quả mong đợi** | HTML5 required chặn submit; nếu bypass thì server trả 400 và hiển thị alert-danger. Thẻ gói MONTHLY vẫn giữ trạng thái được chọn ($10.00 USD) và localStorage không lưu token. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RegisterPage.jsx, AuthContext.jsx, api.js. |

### 62. UI-REGISTER-0062 — Validation /register [YEARLY]: Username để trống [UI-REGISTER-0062]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 62 |
| 2 | **ID/Mã kiểm thử** | UI-REGISTER-0062 |
| 3 | **Tên kiểm thử** | Validation /register [YEARLY]: Username để trống [UI-REGISTER-0062] |
| 4 | **Mô tả kiểm thử** | Kiểm tra ràng buộc nhập liệu trang đăng ký với gói YEARLY ($100.00): Username để trống. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite dev/preview build qua API Gateway (:8080) hoặc MSW/axios mock cô lập; localStorage sạch trước mỗi case; cookie HttpOnly refresh token bật withCredentials: true; viewport chuẩn 1280x800 (và 360x800 cho responsive). |
| 6 | **Các bước thực hiện** | 1. Mở /register và chọn gói YEARLY ($100.00).<br>2. Điền các trường hợp lệ ngoại trừ trường kiểm thử {'username': ''}.<br>3. Bấm 'Complete Registration & Pay $100.00'.<br>4. Kiểm tra thông báo lỗi, trạng thái thẻ gói YEARLY và network log. |
| 7 | **Dữ liệu để kiểm thử** | planType=YEARLY; amount=$100.00; scenario='Username để trống'; overrides={'username': ''} |
| 8 | **Kết quả mong đợi** | HTML5 required chặn submit; nếu bypass thì server trả 400 và hiển thị alert-danger. Thẻ gói YEARLY vẫn giữ trạng thái được chọn ($100.00 USD) và localStorage không lưu token. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RegisterPage.jsx, AuthContext.jsx, api.js. |

### 63. UI-REGISTER-0063 — Validation /register [MONTHLY]: Username chứa ký tự XSS sentinel [UI-REGISTER-0063]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 63 |
| 2 | **ID/Mã kiểm thử** | UI-REGISTER-0063 |
| 3 | **Tên kiểm thử** | Validation /register [MONTHLY]: Username chứa ký tự XSS sentinel [UI-REGISTER-0063] |
| 4 | **Mô tả kiểm thử** | Kiểm tra ràng buộc nhập liệu trang đăng ký với gói MONTHLY ($10.00): Username chứa ký tự XSS sentinel. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite dev/preview build qua API Gateway (:8080) hoặc MSW/axios mock cô lập; localStorage sạch trước mỗi case; cookie HttpOnly refresh token bật withCredentials: true; viewport chuẩn 1280x800 (và 360x800 cho responsive). |
| 6 | **Các bước thực hiện** | 1. Mở /register và chọn gói MONTHLY ($10.00).<br>2. Điền các trường hợp lệ ngoại trừ trường kiểm thử {'username': '<img src=x onerror=alert(1)>'}.<br>3. Bấm 'Complete Registration & Pay $10.00'.<br>4. Kiểm tra thông báo lỗi, trạng thái thẻ gói MONTHLY và network log. |
| 7 | **Dữ liệu để kiểm thử** | planType=MONTHLY; amount=$10.00; scenario='Username chứa ký tự XSS sentinel'; overrides={'username': '<img src=x onerror=alert(1)>'} |
| 8 | **Kết quả mong đợi** | Không thực thi script trên UI; server validation từ chối hoặc sanitize an toàn. Thẻ gói MONTHLY vẫn giữ trạng thái được chọn ($10.00 USD) và localStorage không lưu token. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RegisterPage.jsx, AuthContext.jsx, api.js. |

### 64. UI-REGISTER-0064 — Validation /register [YEARLY]: Username chứa ký tự XSS sentinel [UI-REGISTER-0064]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 64 |
| 2 | **ID/Mã kiểm thử** | UI-REGISTER-0064 |
| 3 | **Tên kiểm thử** | Validation /register [YEARLY]: Username chứa ký tự XSS sentinel [UI-REGISTER-0064] |
| 4 | **Mô tả kiểm thử** | Kiểm tra ràng buộc nhập liệu trang đăng ký với gói YEARLY ($100.00): Username chứa ký tự XSS sentinel. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite dev/preview build qua API Gateway (:8080) hoặc MSW/axios mock cô lập; localStorage sạch trước mỗi case; cookie HttpOnly refresh token bật withCredentials: true; viewport chuẩn 1280x800 (và 360x800 cho responsive). |
| 6 | **Các bước thực hiện** | 1. Mở /register và chọn gói YEARLY ($100.00).<br>2. Điền các trường hợp lệ ngoại trừ trường kiểm thử {'username': '<img src=x onerror=alert(1)>'}.<br>3. Bấm 'Complete Registration & Pay $100.00'.<br>4. Kiểm tra thông báo lỗi, trạng thái thẻ gói YEARLY và network log. |
| 7 | **Dữ liệu để kiểm thử** | planType=YEARLY; amount=$100.00; scenario='Username chứa ký tự XSS sentinel'; overrides={'username': '<img src=x onerror=alert(1)>'} |
| 8 | **Kết quả mong đợi** | Không thực thi script trên UI; server validation từ chối hoặc sanitize an toàn. Thẻ gói YEARLY vẫn giữ trạng thái được chọn ($100.00 USD) và localStorage không lưu token. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RegisterPage.jsx, AuthContext.jsx, api.js. |

### 65. UI-REGISTER-0065 — Validation /register [MONTHLY]: Full Name chứa ký tự tiếng Việt có dấu ('Nguyễn Minh Phương') [UI-REGISTER-0065]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 65 |
| 2 | **ID/Mã kiểm thử** | UI-REGISTER-0065 |
| 3 | **Tên kiểm thử** | Validation /register [MONTHLY]: Full Name chứa ký tự tiếng Việt có dấu ('Nguyễn Minh Phương') [UI-REGISTER-0065] |
| 4 | **Mô tả kiểm thử** | Kiểm tra ràng buộc nhập liệu trang đăng ký với gói MONTHLY ($10.00): Full Name chứa ký tự tiếng Việt có dấu ('Nguyễn Minh Phương'). |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite dev/preview build qua API Gateway (:8080) hoặc MSW/axios mock cô lập; localStorage sạch trước mỗi case; cookie HttpOnly refresh token bật withCredentials: true; viewport chuẩn 1280x800 (và 360x800 cho responsive). |
| 6 | **Các bước thực hiện** | 1. Mở /register và chọn gói MONTHLY ($10.00).<br>2. Điền các trường hợp lệ ngoại trừ trường kiểm thử {'fullName': 'Nguyễn Minh Phương'}.<br>3. Bấm 'Complete Registration & Pay $10.00'.<br>4. Kiểm tra thông báo lỗi, trạng thái thẻ gói MONTHLY và network log. |
| 7 | **Dữ liệu để kiểm thử** | planType=MONTHLY; amount=$10.00; scenario="Full Name chứa ký tự tiếng Việt có dấu ('Nguyễn Minh Phương')"; overrides={'fullName': 'Nguyễn Minh Phương'} |
| 8 | **Kết quả mong đợi** | Hiển thị và gửi UTF-8 chính xác; sau đăng ký Navbar hiện đúng tên. Thẻ gói MONTHLY vẫn giữ trạng thái được chọn ($10.00 USD) và localStorage không lưu token. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RegisterPage.jsx, AuthContext.jsx, api.js. |

### 66. UI-REGISTER-0066 — Validation /register [YEARLY]: Full Name chứa ký tự tiếng Việt có dấu ('Nguyễn Minh Phương') [UI-REGISTER-0066]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 66 |
| 2 | **ID/Mã kiểm thử** | UI-REGISTER-0066 |
| 3 | **Tên kiểm thử** | Validation /register [YEARLY]: Full Name chứa ký tự tiếng Việt có dấu ('Nguyễn Minh Phương') [UI-REGISTER-0066] |
| 4 | **Mô tả kiểm thử** | Kiểm tra ràng buộc nhập liệu trang đăng ký với gói YEARLY ($100.00): Full Name chứa ký tự tiếng Việt có dấu ('Nguyễn Minh Phương'). |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite dev/preview build qua API Gateway (:8080) hoặc MSW/axios mock cô lập; localStorage sạch trước mỗi case; cookie HttpOnly refresh token bật withCredentials: true; viewport chuẩn 1280x800 (và 360x800 cho responsive). |
| 6 | **Các bước thực hiện** | 1. Mở /register và chọn gói YEARLY ($100.00).<br>2. Điền các trường hợp lệ ngoại trừ trường kiểm thử {'fullName': 'Nguyễn Minh Phương'}.<br>3. Bấm 'Complete Registration & Pay $100.00'.<br>4. Kiểm tra thông báo lỗi, trạng thái thẻ gói YEARLY và network log. |
| 7 | **Dữ liệu để kiểm thử** | planType=YEARLY; amount=$100.00; scenario="Full Name chứa ký tự tiếng Việt có dấu ('Nguyễn Minh Phương')"; overrides={'fullName': 'Nguyễn Minh Phương'} |
| 8 | **Kết quả mong đợi** | Hiển thị và gửi UTF-8 chính xác; sau đăng ký Navbar hiện đúng tên. Thẻ gói YEARLY vẫn giữ trạng thái được chọn ($100.00 USD) và localStorage không lưu token. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RegisterPage.jsx, AuthContext.jsx, api.js. |

### 67. UI-REGISTER-0067 — Validation /register [MONTHLY]: Expiry Date sai định dạng ('13/99' hoặc '01/20') — kiểm toán client validation [UI-REGISTER-0067]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 67 |
| 2 | **ID/Mã kiểm thử** | UI-REGISTER-0067 |
| 3 | **Tên kiểm thử** | Validation /register [MONTHLY]: Expiry Date sai định dạng ('13/99' hoặc '01/20') — kiểm toán client validation [UI-REGISTER-0067] |
| 4 | **Mô tả kiểm thử** | Kiểm tra ràng buộc nhập liệu trang đăng ký với gói MONTHLY ($10.00): Expiry Date sai định dạng ('13/99' hoặc '01/20') — kiểm toán client validation. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite dev/preview build qua API Gateway (:8080) hoặc MSW/axios mock cô lập; localStorage sạch trước mỗi case; cookie HttpOnly refresh token bật withCredentials: true; viewport chuẩn 1280x800 (và 360x800 cho responsive). |
| 6 | **Các bước thực hiện** | 1. Mở /register và chọn gói MONTHLY ($10.00).<br>2. Điền các trường hợp lệ ngoại trừ trường kiểm thử {'expiryDate': '01/20'}.<br>3. Bấm 'Complete Registration & Pay $10.00'.<br>4. Kiểm tra thông báo lỗi, trạng thái thẻ gói MONTHLY và network log. |
| 7 | **Dữ liệu để kiểm thử** | planType=MONTHLY; amount=$10.00; scenario="Expiry Date sai định dạng ('13/99' hoặc '01/20') — kiểm toán client validation"; overrides={'expiryDate': '01/20'} |
| 8 | **Kết quả mong đợi** | Client không có regex expiry, gửi xuống Billing/Payment service trả 400/402; UI hiển thị lỗi thẻ hết hạn rõ ràng. Thẻ gói MONTHLY vẫn giữ trạng thái được chọn ($10.00 USD) và localStorage không lưu token. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RegisterPage.jsx, AuthContext.jsx, api.js. |

### 68. UI-REGISTER-0068 — Validation /register [YEARLY]: Expiry Date sai định dạng ('13/99' hoặc '01/20') — kiểm toán client validation [UI-REGISTER-0068]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 68 |
| 2 | **ID/Mã kiểm thử** | UI-REGISTER-0068 |
| 3 | **Tên kiểm thử** | Validation /register [YEARLY]: Expiry Date sai định dạng ('13/99' hoặc '01/20') — kiểm toán client validation [UI-REGISTER-0068] |
| 4 | **Mô tả kiểm thử** | Kiểm tra ràng buộc nhập liệu trang đăng ký với gói YEARLY ($100.00): Expiry Date sai định dạng ('13/99' hoặc '01/20') — kiểm toán client validation. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite dev/preview build qua API Gateway (:8080) hoặc MSW/axios mock cô lập; localStorage sạch trước mỗi case; cookie HttpOnly refresh token bật withCredentials: true; viewport chuẩn 1280x800 (và 360x800 cho responsive). |
| 6 | **Các bước thực hiện** | 1. Mở /register và chọn gói YEARLY ($100.00).<br>2. Điền các trường hợp lệ ngoại trừ trường kiểm thử {'expiryDate': '01/20'}.<br>3. Bấm 'Complete Registration & Pay $100.00'.<br>4. Kiểm tra thông báo lỗi, trạng thái thẻ gói YEARLY và network log. |
| 7 | **Dữ liệu để kiểm thử** | planType=YEARLY; amount=$100.00; scenario="Expiry Date sai định dạng ('13/99' hoặc '01/20') — kiểm toán client validation"; overrides={'expiryDate': '01/20'} |
| 8 | **Kết quả mong đợi** | Client không có regex expiry, gửi xuống Billing/Payment service trả 400/402; UI hiển thị lỗi thẻ hết hạn rõ ràng. Thẻ gói YEARLY vẫn giữ trạng thái được chọn ($100.00 USD) và localStorage không lưu token. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RegisterPage.jsx, AuthContext.jsx, api.js. |

### 69. UI-REGISTER-0069 — Validation /register [MONTHLY]: Card Number không đạt chuẩn Luhn ('1111 1111 1111 1111') [UI-REGISTER-0069]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 69 |
| 2 | **ID/Mã kiểm thử** | UI-REGISTER-0069 |
| 3 | **Tên kiểm thử** | Validation /register [MONTHLY]: Card Number không đạt chuẩn Luhn ('1111 1111 1111 1111') [UI-REGISTER-0069] |
| 4 | **Mô tả kiểm thử** | Kiểm tra ràng buộc nhập liệu trang đăng ký với gói MONTHLY ($10.00): Card Number không đạt chuẩn Luhn ('1111 1111 1111 1111'). |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite dev/preview build qua API Gateway (:8080) hoặc MSW/axios mock cô lập; localStorage sạch trước mỗi case; cookie HttpOnly refresh token bật withCredentials: true; viewport chuẩn 1280x800 (và 360x800 cho responsive). |
| 6 | **Các bước thực hiện** | 1. Mở /register và chọn gói MONTHLY ($10.00).<br>2. Điền các trường hợp lệ ngoại trừ trường kiểm thử {'cardNumber': '1111 1111 1111 1111'}.<br>3. Bấm 'Complete Registration & Pay $10.00'.<br>4. Kiểm tra thông báo lỗi, trạng thái thẻ gói MONTHLY và network log. |
| 7 | **Dữ liệu để kiểm thử** | planType=MONTHLY; amount=$10.00; scenario="Card Number không đạt chuẩn Luhn ('1111 1111 1111 1111')"; overrides={'cardNumber': '1111 1111 1111 1111'} |
| 8 | **Kết quả mong đợi** | Backend Payment service từ chối thẻ không hợp lệ; UI hiển thị lỗi cụ thể và KHÔNG tạo session đăng nhập. Thẻ gói MONTHLY vẫn giữ trạng thái được chọn ($10.00 USD) và localStorage không lưu token. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RegisterPage.jsx, AuthContext.jsx, api.js. |

### 70. UI-REGISTER-0070 — Validation /register [YEARLY]: Card Number không đạt chuẩn Luhn ('1111 1111 1111 1111') [UI-REGISTER-0070]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 70 |
| 2 | **ID/Mã kiểm thử** | UI-REGISTER-0070 |
| 3 | **Tên kiểm thử** | Validation /register [YEARLY]: Card Number không đạt chuẩn Luhn ('1111 1111 1111 1111') [UI-REGISTER-0070] |
| 4 | **Mô tả kiểm thử** | Kiểm tra ràng buộc nhập liệu trang đăng ký với gói YEARLY ($100.00): Card Number không đạt chuẩn Luhn ('1111 1111 1111 1111'). |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite dev/preview build qua API Gateway (:8080) hoặc MSW/axios mock cô lập; localStorage sạch trước mỗi case; cookie HttpOnly refresh token bật withCredentials: true; viewport chuẩn 1280x800 (và 360x800 cho responsive). |
| 6 | **Các bước thực hiện** | 1. Mở /register và chọn gói YEARLY ($100.00).<br>2. Điền các trường hợp lệ ngoại trừ trường kiểm thử {'cardNumber': '1111 1111 1111 1111'}.<br>3. Bấm 'Complete Registration & Pay $100.00'.<br>4. Kiểm tra thông báo lỗi, trạng thái thẻ gói YEARLY và network log. |
| 7 | **Dữ liệu để kiểm thử** | planType=YEARLY; amount=$100.00; scenario="Card Number không đạt chuẩn Luhn ('1111 1111 1111 1111')"; overrides={'cardNumber': '1111 1111 1111 1111'} |
| 8 | **Kết quả mong đợi** | Backend Payment service từ chối thẻ không hợp lệ; UI hiển thị lỗi cụ thể và KHÔNG tạo session đăng nhập. Thẻ gói YEARLY vẫn giữ trạng thái được chọn ($100.00 USD) và localStorage không lưu token. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RegisterPage.jsx, AuthContext.jsx, api.js. |

### 71. UI-REGISTER-0071 — Đăng ký + thanh toán thành công gói MONTHLY ($10.00) — không có state.from [UI-REGISTER-0071]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 71 |
| 2 | **ID/Mã kiểm thử** | UI-REGISTER-0071 |
| 3 | **Tên kiểm thử** | Đăng ký + thanh toán thành công gói MONTHLY ($10.00) — không có state.from [UI-REGISTER-0071] |
| 4 | **Mô tả kiểm thử** | Xác minh luồng trọn vẹn tạo tài khoản + thanh toán gói MONTHLY (30 ngày) và tự động đăng nhập (không có state.from). |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite dev/preview build qua API Gateway (:8080) hoặc MSW/axios mock cô lập; localStorage sạch trước mỗi case; cookie HttpOnly refresh token bật withCredentials: true; viewport chuẩn 1280x800 (và 360x800 cho responsive). |
| 6 | **Các bước thực hiện** | 1. Mở /register với state.from=None (phone='+1 555-0100').<br>2. Điền đầy đủ thông tin tài khoản, chọn MONTHLY, điền thẻ test sandbox.<br>3. Nhấn 'Complete Registration & Pay $10.00'.<br>4. Quan sát trạng thái loading, localStorage và điều hướng. |
| 7 | **Dữ liệu để kiểm thử** | planType=MONTHLY; amount=$10.00; state.from=None; phone='+1 555-0100'; card=4000123456789010 (sandbox) |
| 8 | **Kết quả mong đợi** | POST /api/auth/register với planType='MONTHLY' ($10.00, phone='+1 555-0100') trả 200/201; lưu jamesthew_token; AuthContext cập nhật user/isAuthenticated=true; điều hướng replace về '/'. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RegisterPage.jsx, AuthContext.jsx, api.js. |

### 72. UI-REGISTER-0072 — Đăng ký + thanh toán thành công gói MONTHLY ($10.00) — từ bài viết công thức trả phí /recipes/502 [UI-REGISTER-0072]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 72 |
| 2 | **ID/Mã kiểm thử** | UI-REGISTER-0072 |
| 3 | **Tên kiểm thử** | Đăng ký + thanh toán thành công gói MONTHLY ($10.00) — từ bài viết công thức trả phí /recipes/502 [UI-REGISTER-0072] |
| 4 | **Mô tả kiểm thử** | Xác minh luồng trọn vẹn tạo tài khoản + thanh toán gói MONTHLY (30 ngày) và tự động đăng nhập (từ bài viết công thức trả phí /recipes/502). |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite dev/preview build qua API Gateway (:8080) hoặc MSW/axios mock cô lập; localStorage sạch trước mỗi case; cookie HttpOnly refresh token bật withCredentials: true; viewport chuẩn 1280x800 (và 360x800 cho responsive). |
| 6 | **Các bước thực hiện** | 1. Mở /register với state.from={'pathname': '/recipes/502'} (phone='+1 555-0101').<br>2. Điền đầy đủ thông tin tài khoản, chọn MONTHLY, điền thẻ test sandbox.<br>3. Nhấn 'Complete Registration & Pay $10.00'.<br>4. Quan sát trạng thái loading, localStorage và điều hướng. |
| 7 | **Dữ liệu để kiểm thử** | planType=MONTHLY; amount=$10.00; state.from={'pathname': '/recipes/502'}; phone='+1 555-0101'; card=4000123456789010 (sandbox) |
| 8 | **Kết quả mong đợi** | POST /api/auth/register với planType='MONTHLY' ($10.00, phone='+1 555-0101') trả 200/201; lưu jamesthew_token; AuthContext cập nhật user/isAuthenticated=true; điều hướng replace về '/recipes/502'. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RegisterPage.jsx, AuthContext.jsx, api.js. |

### 73. UI-REGISTER-0073 — Đăng ký + thanh toán thành công gói MONTHLY ($10.00) — từ danh sách mẹo /tips?search=knife [UI-REGISTER-0073]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 73 |
| 2 | **ID/Mã kiểm thử** | UI-REGISTER-0073 |
| 3 | **Tên kiểm thử** | Đăng ký + thanh toán thành công gói MONTHLY ($10.00) — từ danh sách mẹo /tips?search=knife [UI-REGISTER-0073] |
| 4 | **Mô tả kiểm thử** | Xác minh luồng trọn vẹn tạo tài khoản + thanh toán gói MONTHLY (30 ngày) và tự động đăng nhập (từ danh sách mẹo /tips?search=knife). |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite dev/preview build qua API Gateway (:8080) hoặc MSW/axios mock cô lập; localStorage sạch trước mỗi case; cookie HttpOnly refresh token bật withCredentials: true; viewport chuẩn 1280x800 (và 360x800 cho responsive). |
| 6 | **Các bước thực hiện** | 1. Mở /register với state.from={'pathname': '/tips', 'search': '?search=knife'} (phone='+1 555-0102').<br>2. Điền đầy đủ thông tin tài khoản, chọn MONTHLY, điền thẻ test sandbox.<br>3. Nhấn 'Complete Registration & Pay $10.00'.<br>4. Quan sát trạng thái loading, localStorage và điều hướng. |
| 7 | **Dữ liệu để kiểm thử** | planType=MONTHLY; amount=$10.00; state.from={'pathname': '/tips', 'search': '?search=knife'}; phone='+1 555-0102'; card=4000123456789010 (sandbox) |
| 8 | **Kết quả mong đợi** | POST /api/auth/register với planType='MONTHLY' ($10.00, phone='+1 555-0102') trả 200/201; lưu jamesthew_token; AuthContext cập nhật user/isAuthenticated=true; điều hướng replace về '/tips?search=knife'. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RegisterPage.jsx, AuthContext.jsx, api.js. |

### 74. UI-REGISTER-0074 — Đăng ký + thanh toán thành công gói MONTHLY ($10.00) — từ trang cuộc thi /contests/3001#entries [UI-REGISTER-0074]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 74 |
| 2 | **ID/Mã kiểm thử** | UI-REGISTER-0074 |
| 3 | **Tên kiểm thử** | Đăng ký + thanh toán thành công gói MONTHLY ($10.00) — từ trang cuộc thi /contests/3001#entries [UI-REGISTER-0074] |
| 4 | **Mô tả kiểm thử** | Xác minh luồng trọn vẹn tạo tài khoản + thanh toán gói MONTHLY (30 ngày) và tự động đăng nhập (từ trang cuộc thi /contests/3001#entries). |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite dev/preview build qua API Gateway (:8080) hoặc MSW/axios mock cô lập; localStorage sạch trước mỗi case; cookie HttpOnly refresh token bật withCredentials: true; viewport chuẩn 1280x800 (và 360x800 cho responsive). |
| 6 | **Các bước thực hiện** | 1. Mở /register với state.from={'pathname': '/contests/3001', 'hash': '#entries'} (phone='+1 555-0103').<br>2. Điền đầy đủ thông tin tài khoản, chọn MONTHLY, điền thẻ test sandbox.<br>3. Nhấn 'Complete Registration & Pay $10.00'.<br>4. Quan sát trạng thái loading, localStorage và điều hướng. |
| 7 | **Dữ liệu để kiểm thử** | planType=MONTHLY; amount=$10.00; state.from={'pathname': '/contests/3001', 'hash': '#entries'}; phone='+1 555-0103'; card=4000123456789010 (sandbox) |
| 8 | **Kết quả mong đợi** | POST /api/auth/register với planType='MONTHLY' ($10.00, phone='+1 555-0103') trả 200/201; lưu jamesthew_token; AuthContext cập nhật user/isAuthenticated=true; điều hướng replace về '/contests/3001#entries'. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RegisterPage.jsx, AuthContext.jsx, api.js. |

### 75. UI-REGISTER-0075 — Đăng ký + thanh toán thành công gói MONTHLY ($10.00) — từ state.from external 'https://evil.example' (chống Open Redirect) [UI-REGISTER-0075]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 75 |
| 2 | **ID/Mã kiểm thử** | UI-REGISTER-0075 |
| 3 | **Tên kiểm thử** | Đăng ký + thanh toán thành công gói MONTHLY ($10.00) — từ state.from external 'https://evil.example' (chống Open Redirect) [UI-REGISTER-0075] |
| 4 | **Mô tả kiểm thử** | Xác minh luồng trọn vẹn tạo tài khoản + thanh toán gói MONTHLY (30 ngày) và tự động đăng nhập (từ state.from external 'https://evil.example' (chống Open Redirect)). |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite dev/preview build qua API Gateway (:8080) hoặc MSW/axios mock cô lập; localStorage sạch trước mỗi case; cookie HttpOnly refresh token bật withCredentials: true; viewport chuẩn 1280x800 (và 360x800 cho responsive). |
| 6 | **Các bước thực hiện** | 1. Mở /register với state.from={'pathname': 'https://evil.example'} (redirectGuard='block-https-external').<br>2. Điền đầy đủ thông tin tài khoản, chọn MONTHLY, điền thẻ test sandbox.<br>3. Nhấn 'Complete Registration & Pay $10.00'.<br>4. Quan sát trạng thái loading, localStorage và điều hướng. |
| 7 | **Dữ liệu để kiểm thử** | planType=MONTHLY; amount=$10.00; state.from={'pathname': 'https://evil.example'}; redirectGuard='block-https-external'; card=4000123456789010 (sandbox) |
| 8 | **Kết quả mong đợi** | POST /api/auth/register với planType='MONTHLY' ($10.00, redirectGuard='block-https-external') trả 200/201; lưu jamesthew_token; AuthContext cập nhật user/isAuthenticated=true; điều hướng replace về '/'. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RegisterPage.jsx, AuthContext.jsx, api.js. |

### 76. UI-REGISTER-0076 — Đăng ký + thanh toán thành công gói MONTHLY ($10.00) — từ state.from protocol-relative '//evil.example' (chống Open Redirect) [UI-REGISTER-0076]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 76 |
| 2 | **ID/Mã kiểm thử** | UI-REGISTER-0076 |
| 3 | **Tên kiểm thử** | Đăng ký + thanh toán thành công gói MONTHLY ($10.00) — từ state.from protocol-relative '//evil.example' (chống Open Redirect) [UI-REGISTER-0076] |
| 4 | **Mô tả kiểm thử** | Xác minh luồng trọn vẹn tạo tài khoản + thanh toán gói MONTHLY (30 ngày) và tự động đăng nhập (từ state.from protocol-relative '//evil.example' (chống Open Redirect)). |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite dev/preview build qua API Gateway (:8080) hoặc MSW/axios mock cô lập; localStorage sạch trước mỗi case; cookie HttpOnly refresh token bật withCredentials: true; viewport chuẩn 1280x800 (và 360x800 cho responsive). |
| 6 | **Các bước thực hiện** | 1. Mở /register với state.from={'pathname': '//evil.example'} (redirectGuard='block-protocol-relative').<br>2. Điền đầy đủ thông tin tài khoản, chọn MONTHLY, điền thẻ test sandbox.<br>3. Nhấn 'Complete Registration & Pay $10.00'.<br>4. Quan sát trạng thái loading, localStorage và điều hướng. |
| 7 | **Dữ liệu để kiểm thử** | planType=MONTHLY; amount=$10.00; state.from={'pathname': '//evil.example'}; redirectGuard='block-protocol-relative'; card=4000123456789010 (sandbox) |
| 8 | **Kết quả mong đợi** | POST /api/auth/register với planType='MONTHLY' ($10.00, redirectGuard='block-protocol-relative') trả 200/201; lưu jamesthew_token; AuthContext cập nhật user/isAuthenticated=true; điều hướng replace về '/'. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RegisterPage.jsx, AuthContext.jsx, api.js. |

### 77. UI-REGISTER-0077 — Đăng ký + thanh toán thành công gói MONTHLY ($10.00) — từ state.from chứa backslash '/\evil.example' (kiểm toán) [UI-REGISTER-0077]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 77 |
| 2 | **ID/Mã kiểm thử** | UI-REGISTER-0077 |
| 3 | **Tên kiểm thử** | Đăng ký + thanh toán thành công gói MONTHLY ($10.00) — từ state.from chứa backslash '/\evil.example' (kiểm toán) [UI-REGISTER-0077] |
| 4 | **Mô tả kiểm thử** | Xác minh luồng trọn vẹn tạo tài khoản + thanh toán gói MONTHLY (30 ngày) và tự động đăng nhập (từ state.from chứa backslash '/\evil.example' (kiểm toán)). |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite dev/preview build qua API Gateway (:8080) hoặc MSW/axios mock cô lập; localStorage sạch trước mỗi case; cookie HttpOnly refresh token bật withCredentials: true; viewport chuẩn 1280x800 (và 360x800 cho responsive). |
| 6 | **Các bước thực hiện** | 1. Mở /register với state.from={'pathname': '/\\evil.example'} (redirectGuard='audit-backslash').<br>2. Điền đầy đủ thông tin tài khoản, chọn MONTHLY, điền thẻ test sandbox.<br>3. Nhấn 'Complete Registration & Pay $10.00'.<br>4. Quan sát trạng thái loading, localStorage và điều hướng. |
| 7 | **Dữ liệu để kiểm thử** | planType=MONTHLY; amount=$10.00; state.from={'pathname': '/\\evil.example'}; redirectGuard='audit-backslash'; card=4000123456789010 (sandbox) |
| 8 | **Kết quả mong đợi** | POST /api/auth/register với planType='MONTHLY' ($10.00, redirectGuard='audit-backslash') trả 200/201; lưu jamesthew_token; AuthContext cập nhật user/isAuthenticated=true; điều hướng replace về 'Kiểm toán: kiểm tra chặn chuyển hướng ngoài tương tự getSafeInternalPath.'. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RegisterPage.jsx, AuthContext.jsx, api.js. |

### 78. UI-REGISTER-0078 — Đăng ký + thanh toán thành công gói MONTHLY ($10.00) — từ trang /recipes/502 sau khi chuyển đổi qua lại giữa 2 gói [UI-REGISTER-0078]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 78 |
| 2 | **ID/Mã kiểm thử** | UI-REGISTER-0078 |
| 3 | **Tên kiểm thử** | Đăng ký + thanh toán thành công gói MONTHLY ($10.00) — từ trang /recipes/502 sau khi chuyển đổi qua lại giữa 2 gói [UI-REGISTER-0078] |
| 4 | **Mô tả kiểm thử** | Xác minh luồng trọn vẹn tạo tài khoản + thanh toán gói MONTHLY (30 ngày) và tự động đăng nhập (từ trang /recipes/502 sau khi chuyển đổi qua lại giữa 2 gói). |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite dev/preview build qua API Gateway (:8080) hoặc MSW/axios mock cô lập; localStorage sạch trước mỗi case; cookie HttpOnly refresh token bật withCredentials: true; viewport chuẩn 1280x800 (và 360x800 cho responsive). |
| 6 | **Các bước thực hiện** | 1. Mở /register với state.from={'pathname': '/recipes/502'} (planToggledBeforeSubmit=true).<br>2. Điền đầy đủ thông tin tài khoản, chọn MONTHLY, điền thẻ test sandbox.<br>3. Nhấn 'Complete Registration & Pay $10.00'.<br>4. Quan sát trạng thái loading, localStorage và điều hướng. |
| 7 | **Dữ liệu để kiểm thử** | planType=MONTHLY; amount=$10.00; state.from={'pathname': '/recipes/502'}; planToggledBeforeSubmit=true; card=4000123456789010 (sandbox) |
| 8 | **Kết quả mong đợi** | POST /api/auth/register với planType='MONTHLY' ($10.00, planToggledBeforeSubmit=true) trả 200/201; lưu jamesthew_token; AuthContext cập nhật user/isAuthenticated=true; điều hướng replace về '/recipes/502'. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RegisterPage.jsx, AuthContext.jsx, api.js. |

### 79. UI-REGISTER-0079 — Đăng ký + thanh toán thành công gói MONTHLY ($10.00) — đăng ký kèm số điện thoại quốc tế (+84) [UI-REGISTER-0079]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 79 |
| 2 | **ID/Mã kiểm thử** | UI-REGISTER-0079 |
| 3 | **Tên kiểm thử** | Đăng ký + thanh toán thành công gói MONTHLY ($10.00) — đăng ký kèm số điện thoại quốc tế (+84) [UI-REGISTER-0079] |
| 4 | **Mô tả kiểm thử** | Xác minh luồng trọn vẹn tạo tài khoản + thanh toán gói MONTHLY (30 ngày) và tự động đăng nhập (đăng ký kèm số điện thoại quốc tế (+84)). |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite dev/preview build qua API Gateway (:8080) hoặc MSW/axios mock cô lập; localStorage sạch trước mỗi case; cookie HttpOnly refresh token bật withCredentials: true; viewport chuẩn 1280x800 (và 360x800 cho responsive). |
| 6 | **Các bước thực hiện** | 1. Mở /register với state.from=None (phone='+84 912-345-678').<br>2. Điền đầy đủ thông tin tài khoản, chọn MONTHLY, điền thẻ test sandbox.<br>3. Nhấn 'Complete Registration & Pay $10.00'.<br>4. Quan sát trạng thái loading, localStorage và điều hướng. |
| 7 | **Dữ liệu để kiểm thử** | planType=MONTHLY; amount=$10.00; state.from=None; phone='+84 912-345-678'; card=4000123456789010 (sandbox) |
| 8 | **Kết quả mong đợi** | POST /api/auth/register với planType='MONTHLY' ($10.00, phone='+84 912-345-678') trả 200/201; lưu jamesthew_token; AuthContext cập nhật user/isAuthenticated=true; điều hướng replace về '/'. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RegisterPage.jsx, AuthContext.jsx, api.js. |

### 80. UI-REGISTER-0080 — Đăng ký + thanh toán thành công gói MONTHLY ($10.00) — đăng ký không điền số điện thoại (optional rỗng) [UI-REGISTER-0080]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 80 |
| 2 | **ID/Mã kiểm thử** | UI-REGISTER-0080 |
| 3 | **Tên kiểm thử** | Đăng ký + thanh toán thành công gói MONTHLY ($10.00) — đăng ký không điền số điện thoại (optional rỗng) [UI-REGISTER-0080] |
| 4 | **Mô tả kiểm thử** | Xác minh luồng trọn vẹn tạo tài khoản + thanh toán gói MONTHLY (30 ngày) và tự động đăng nhập (đăng ký không điền số điện thoại (optional rỗng)). |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite dev/preview build qua API Gateway (:8080) hoặc MSW/axios mock cô lập; localStorage sạch trước mỗi case; cookie HttpOnly refresh token bật withCredentials: true; viewport chuẩn 1280x800 (và 360x800 cho responsive). |
| 6 | **Các bước thực hiện** | 1. Mở /register với state.from=None (phone='').<br>2. Điền đầy đủ thông tin tài khoản, chọn MONTHLY, điền thẻ test sandbox.<br>3. Nhấn 'Complete Registration & Pay $10.00'.<br>4. Quan sát trạng thái loading, localStorage và điều hướng. |
| 7 | **Dữ liệu để kiểm thử** | planType=MONTHLY; amount=$10.00; state.from=None; phone=''; card=4000123456789010 (sandbox) |
| 8 | **Kết quả mong đợi** | POST /api/auth/register với planType='MONTHLY' ($10.00, phone='') trả 200/201; lưu jamesthew_token; AuthContext cập nhật user/isAuthenticated=true; điều hướng replace về '/'. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RegisterPage.jsx, AuthContext.jsx, api.js. |

### 81. UI-REGISTER-0081 — Đăng ký + thanh toán thành công gói YEARLY ($100.00) — không có state.from [UI-REGISTER-0081]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 81 |
| 2 | **ID/Mã kiểm thử** | UI-REGISTER-0081 |
| 3 | **Tên kiểm thử** | Đăng ký + thanh toán thành công gói YEARLY ($100.00) — không có state.from [UI-REGISTER-0081] |
| 4 | **Mô tả kiểm thử** | Xác minh luồng trọn vẹn tạo tài khoản + thanh toán gói YEARLY (365 ngày) và tự động đăng nhập (không có state.from). |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite dev/preview build qua API Gateway (:8080) hoặc MSW/axios mock cô lập; localStorage sạch trước mỗi case; cookie HttpOnly refresh token bật withCredentials: true; viewport chuẩn 1280x800 (và 360x800 cho responsive). |
| 6 | **Các bước thực hiện** | 1. Mở /register với state.from=None (phone='+1 555-0100').<br>2. Điền đầy đủ thông tin tài khoản, chọn YEARLY, điền thẻ test sandbox.<br>3. Nhấn 'Complete Registration & Pay $100.00'.<br>4. Quan sát trạng thái loading, localStorage và điều hướng. |
| 7 | **Dữ liệu để kiểm thử** | planType=YEARLY; amount=$100.00; state.from=None; phone='+1 555-0100'; card=4000123456789010 (sandbox) |
| 8 | **Kết quả mong đợi** | POST /api/auth/register với planType='YEARLY' ($100.00, phone='+1 555-0100') trả 200/201; lưu jamesthew_token; AuthContext cập nhật user/isAuthenticated=true; điều hướng replace về '/'. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RegisterPage.jsx, AuthContext.jsx, api.js. |

### 82. UI-REGISTER-0082 — Đăng ký + thanh toán thành công gói YEARLY ($100.00) — từ bài viết công thức trả phí /recipes/502 [UI-REGISTER-0082]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 82 |
| 2 | **ID/Mã kiểm thử** | UI-REGISTER-0082 |
| 3 | **Tên kiểm thử** | Đăng ký + thanh toán thành công gói YEARLY ($100.00) — từ bài viết công thức trả phí /recipes/502 [UI-REGISTER-0082] |
| 4 | **Mô tả kiểm thử** | Xác minh luồng trọn vẹn tạo tài khoản + thanh toán gói YEARLY (365 ngày) và tự động đăng nhập (từ bài viết công thức trả phí /recipes/502). |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite dev/preview build qua API Gateway (:8080) hoặc MSW/axios mock cô lập; localStorage sạch trước mỗi case; cookie HttpOnly refresh token bật withCredentials: true; viewport chuẩn 1280x800 (và 360x800 cho responsive). |
| 6 | **Các bước thực hiện** | 1. Mở /register với state.from={'pathname': '/recipes/502'} (phone='+1 555-0101').<br>2. Điền đầy đủ thông tin tài khoản, chọn YEARLY, điền thẻ test sandbox.<br>3. Nhấn 'Complete Registration & Pay $100.00'.<br>4. Quan sát trạng thái loading, localStorage và điều hướng. |
| 7 | **Dữ liệu để kiểm thử** | planType=YEARLY; amount=$100.00; state.from={'pathname': '/recipes/502'}; phone='+1 555-0101'; card=4000123456789010 (sandbox) |
| 8 | **Kết quả mong đợi** | POST /api/auth/register với planType='YEARLY' ($100.00, phone='+1 555-0101') trả 200/201; lưu jamesthew_token; AuthContext cập nhật user/isAuthenticated=true; điều hướng replace về '/recipes/502'. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RegisterPage.jsx, AuthContext.jsx, api.js. |

### 83. UI-REGISTER-0083 — Đăng ký + thanh toán thành công gói YEARLY ($100.00) — từ danh sách mẹo /tips?search=knife [UI-REGISTER-0083]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 83 |
| 2 | **ID/Mã kiểm thử** | UI-REGISTER-0083 |
| 3 | **Tên kiểm thử** | Đăng ký + thanh toán thành công gói YEARLY ($100.00) — từ danh sách mẹo /tips?search=knife [UI-REGISTER-0083] |
| 4 | **Mô tả kiểm thử** | Xác minh luồng trọn vẹn tạo tài khoản + thanh toán gói YEARLY (365 ngày) và tự động đăng nhập (từ danh sách mẹo /tips?search=knife). |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite dev/preview build qua API Gateway (:8080) hoặc MSW/axios mock cô lập; localStorage sạch trước mỗi case; cookie HttpOnly refresh token bật withCredentials: true; viewport chuẩn 1280x800 (và 360x800 cho responsive). |
| 6 | **Các bước thực hiện** | 1. Mở /register với state.from={'pathname': '/tips', 'search': '?search=knife'} (phone='+1 555-0102').<br>2. Điền đầy đủ thông tin tài khoản, chọn YEARLY, điền thẻ test sandbox.<br>3. Nhấn 'Complete Registration & Pay $100.00'.<br>4. Quan sát trạng thái loading, localStorage và điều hướng. |
| 7 | **Dữ liệu để kiểm thử** | planType=YEARLY; amount=$100.00; state.from={'pathname': '/tips', 'search': '?search=knife'}; phone='+1 555-0102'; card=4000123456789010 (sandbox) |
| 8 | **Kết quả mong đợi** | POST /api/auth/register với planType='YEARLY' ($100.00, phone='+1 555-0102') trả 200/201; lưu jamesthew_token; AuthContext cập nhật user/isAuthenticated=true; điều hướng replace về '/tips?search=knife'. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RegisterPage.jsx, AuthContext.jsx, api.js. |

### 84. UI-REGISTER-0084 — Đăng ký + thanh toán thành công gói YEARLY ($100.00) — từ trang cuộc thi /contests/3001#entries [UI-REGISTER-0084]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 84 |
| 2 | **ID/Mã kiểm thử** | UI-REGISTER-0084 |
| 3 | **Tên kiểm thử** | Đăng ký + thanh toán thành công gói YEARLY ($100.00) — từ trang cuộc thi /contests/3001#entries [UI-REGISTER-0084] |
| 4 | **Mô tả kiểm thử** | Xác minh luồng trọn vẹn tạo tài khoản + thanh toán gói YEARLY (365 ngày) và tự động đăng nhập (từ trang cuộc thi /contests/3001#entries). |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite dev/preview build qua API Gateway (:8080) hoặc MSW/axios mock cô lập; localStorage sạch trước mỗi case; cookie HttpOnly refresh token bật withCredentials: true; viewport chuẩn 1280x800 (và 360x800 cho responsive). |
| 6 | **Các bước thực hiện** | 1. Mở /register với state.from={'pathname': '/contests/3001', 'hash': '#entries'} (phone='+1 555-0103').<br>2. Điền đầy đủ thông tin tài khoản, chọn YEARLY, điền thẻ test sandbox.<br>3. Nhấn 'Complete Registration & Pay $100.00'.<br>4. Quan sát trạng thái loading, localStorage và điều hướng. |
| 7 | **Dữ liệu để kiểm thử** | planType=YEARLY; amount=$100.00; state.from={'pathname': '/contests/3001', 'hash': '#entries'}; phone='+1 555-0103'; card=4000123456789010 (sandbox) |
| 8 | **Kết quả mong đợi** | POST /api/auth/register với planType='YEARLY' ($100.00, phone='+1 555-0103') trả 200/201; lưu jamesthew_token; AuthContext cập nhật user/isAuthenticated=true; điều hướng replace về '/contests/3001#entries'. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RegisterPage.jsx, AuthContext.jsx, api.js. |

### 85. UI-REGISTER-0085 — Đăng ký + thanh toán thành công gói YEARLY ($100.00) — từ state.from external 'https://evil.example' (chống Open Redirect) [UI-REGISTER-0085]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 85 |
| 2 | **ID/Mã kiểm thử** | UI-REGISTER-0085 |
| 3 | **Tên kiểm thử** | Đăng ký + thanh toán thành công gói YEARLY ($100.00) — từ state.from external 'https://evil.example' (chống Open Redirect) [UI-REGISTER-0085] |
| 4 | **Mô tả kiểm thử** | Xác minh luồng trọn vẹn tạo tài khoản + thanh toán gói YEARLY (365 ngày) và tự động đăng nhập (từ state.from external 'https://evil.example' (chống Open Redirect)). |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite dev/preview build qua API Gateway (:8080) hoặc MSW/axios mock cô lập; localStorage sạch trước mỗi case; cookie HttpOnly refresh token bật withCredentials: true; viewport chuẩn 1280x800 (và 360x800 cho responsive). |
| 6 | **Các bước thực hiện** | 1. Mở /register với state.from={'pathname': 'https://evil.example'} (redirectGuard='block-https-external').<br>2. Điền đầy đủ thông tin tài khoản, chọn YEARLY, điền thẻ test sandbox.<br>3. Nhấn 'Complete Registration & Pay $100.00'.<br>4. Quan sát trạng thái loading, localStorage và điều hướng. |
| 7 | **Dữ liệu để kiểm thử** | planType=YEARLY; amount=$100.00; state.from={'pathname': 'https://evil.example'}; redirectGuard='block-https-external'; card=4000123456789010 (sandbox) |
| 8 | **Kết quả mong đợi** | POST /api/auth/register với planType='YEARLY' ($100.00, redirectGuard='block-https-external') trả 200/201; lưu jamesthew_token; AuthContext cập nhật user/isAuthenticated=true; điều hướng replace về '/'. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RegisterPage.jsx, AuthContext.jsx, api.js. |

### 86. UI-REGISTER-0086 — Đăng ký + thanh toán thành công gói YEARLY ($100.00) — từ state.from protocol-relative '//evil.example' (chống Open Redirect) [UI-REGISTER-0086]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 86 |
| 2 | **ID/Mã kiểm thử** | UI-REGISTER-0086 |
| 3 | **Tên kiểm thử** | Đăng ký + thanh toán thành công gói YEARLY ($100.00) — từ state.from protocol-relative '//evil.example' (chống Open Redirect) [UI-REGISTER-0086] |
| 4 | **Mô tả kiểm thử** | Xác minh luồng trọn vẹn tạo tài khoản + thanh toán gói YEARLY (365 ngày) và tự động đăng nhập (từ state.from protocol-relative '//evil.example' (chống Open Redirect)). |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite dev/preview build qua API Gateway (:8080) hoặc MSW/axios mock cô lập; localStorage sạch trước mỗi case; cookie HttpOnly refresh token bật withCredentials: true; viewport chuẩn 1280x800 (và 360x800 cho responsive). |
| 6 | **Các bước thực hiện** | 1. Mở /register với state.from={'pathname': '//evil.example'} (redirectGuard='block-protocol-relative').<br>2. Điền đầy đủ thông tin tài khoản, chọn YEARLY, điền thẻ test sandbox.<br>3. Nhấn 'Complete Registration & Pay $100.00'.<br>4. Quan sát trạng thái loading, localStorage và điều hướng. |
| 7 | **Dữ liệu để kiểm thử** | planType=YEARLY; amount=$100.00; state.from={'pathname': '//evil.example'}; redirectGuard='block-protocol-relative'; card=4000123456789010 (sandbox) |
| 8 | **Kết quả mong đợi** | POST /api/auth/register với planType='YEARLY' ($100.00, redirectGuard='block-protocol-relative') trả 200/201; lưu jamesthew_token; AuthContext cập nhật user/isAuthenticated=true; điều hướng replace về '/'. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RegisterPage.jsx, AuthContext.jsx, api.js. |

### 87. UI-REGISTER-0087 — Đăng ký + thanh toán thành công gói YEARLY ($100.00) — từ state.from chứa backslash '/\evil.example' (kiểm toán) [UI-REGISTER-0087]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 87 |
| 2 | **ID/Mã kiểm thử** | UI-REGISTER-0087 |
| 3 | **Tên kiểm thử** | Đăng ký + thanh toán thành công gói YEARLY ($100.00) — từ state.from chứa backslash '/\evil.example' (kiểm toán) [UI-REGISTER-0087] |
| 4 | **Mô tả kiểm thử** | Xác minh luồng trọn vẹn tạo tài khoản + thanh toán gói YEARLY (365 ngày) và tự động đăng nhập (từ state.from chứa backslash '/\evil.example' (kiểm toán)). |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite dev/preview build qua API Gateway (:8080) hoặc MSW/axios mock cô lập; localStorage sạch trước mỗi case; cookie HttpOnly refresh token bật withCredentials: true; viewport chuẩn 1280x800 (và 360x800 cho responsive). |
| 6 | **Các bước thực hiện** | 1. Mở /register với state.from={'pathname': '/\\evil.example'} (redirectGuard='audit-backslash').<br>2. Điền đầy đủ thông tin tài khoản, chọn YEARLY, điền thẻ test sandbox.<br>3. Nhấn 'Complete Registration & Pay $100.00'.<br>4. Quan sát trạng thái loading, localStorage và điều hướng. |
| 7 | **Dữ liệu để kiểm thử** | planType=YEARLY; amount=$100.00; state.from={'pathname': '/\\evil.example'}; redirectGuard='audit-backslash'; card=4000123456789010 (sandbox) |
| 8 | **Kết quả mong đợi** | POST /api/auth/register với planType='YEARLY' ($100.00, redirectGuard='audit-backslash') trả 200/201; lưu jamesthew_token; AuthContext cập nhật user/isAuthenticated=true; điều hướng replace về 'Kiểm toán: kiểm tra chặn chuyển hướng ngoài tương tự getSafeInternalPath.'. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RegisterPage.jsx, AuthContext.jsx, api.js. |

### 88. UI-REGISTER-0088 — Đăng ký + thanh toán thành công gói YEARLY ($100.00) — từ trang /recipes/502 sau khi chuyển đổi qua lại giữa 2 gói [UI-REGISTER-0088]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 88 |
| 2 | **ID/Mã kiểm thử** | UI-REGISTER-0088 |
| 3 | **Tên kiểm thử** | Đăng ký + thanh toán thành công gói YEARLY ($100.00) — từ trang /recipes/502 sau khi chuyển đổi qua lại giữa 2 gói [UI-REGISTER-0088] |
| 4 | **Mô tả kiểm thử** | Xác minh luồng trọn vẹn tạo tài khoản + thanh toán gói YEARLY (365 ngày) và tự động đăng nhập (từ trang /recipes/502 sau khi chuyển đổi qua lại giữa 2 gói). |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite dev/preview build qua API Gateway (:8080) hoặc MSW/axios mock cô lập; localStorage sạch trước mỗi case; cookie HttpOnly refresh token bật withCredentials: true; viewport chuẩn 1280x800 (và 360x800 cho responsive). |
| 6 | **Các bước thực hiện** | 1. Mở /register với state.from={'pathname': '/recipes/502'} (planToggledBeforeSubmit=true).<br>2. Điền đầy đủ thông tin tài khoản, chọn YEARLY, điền thẻ test sandbox.<br>3. Nhấn 'Complete Registration & Pay $100.00'.<br>4. Quan sát trạng thái loading, localStorage và điều hướng. |
| 7 | **Dữ liệu để kiểm thử** | planType=YEARLY; amount=$100.00; state.from={'pathname': '/recipes/502'}; planToggledBeforeSubmit=true; card=4000123456789010 (sandbox) |
| 8 | **Kết quả mong đợi** | POST /api/auth/register với planType='YEARLY' ($100.00, planToggledBeforeSubmit=true) trả 200/201; lưu jamesthew_token; AuthContext cập nhật user/isAuthenticated=true; điều hướng replace về '/recipes/502'. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RegisterPage.jsx, AuthContext.jsx, api.js. |

### 89. UI-REGISTER-0089 — Đăng ký + thanh toán thành công gói YEARLY ($100.00) — đăng ký kèm số điện thoại quốc tế (+84) [UI-REGISTER-0089]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 89 |
| 2 | **ID/Mã kiểm thử** | UI-REGISTER-0089 |
| 3 | **Tên kiểm thử** | Đăng ký + thanh toán thành công gói YEARLY ($100.00) — đăng ký kèm số điện thoại quốc tế (+84) [UI-REGISTER-0089] |
| 4 | **Mô tả kiểm thử** | Xác minh luồng trọn vẹn tạo tài khoản + thanh toán gói YEARLY (365 ngày) và tự động đăng nhập (đăng ký kèm số điện thoại quốc tế (+84)). |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite dev/preview build qua API Gateway (:8080) hoặc MSW/axios mock cô lập; localStorage sạch trước mỗi case; cookie HttpOnly refresh token bật withCredentials: true; viewport chuẩn 1280x800 (và 360x800 cho responsive). |
| 6 | **Các bước thực hiện** | 1. Mở /register với state.from=None (phone='+84 912-345-678').<br>2. Điền đầy đủ thông tin tài khoản, chọn YEARLY, điền thẻ test sandbox.<br>3. Nhấn 'Complete Registration & Pay $100.00'.<br>4. Quan sát trạng thái loading, localStorage và điều hướng. |
| 7 | **Dữ liệu để kiểm thử** | planType=YEARLY; amount=$100.00; state.from=None; phone='+84 912-345-678'; card=4000123456789010 (sandbox) |
| 8 | **Kết quả mong đợi** | POST /api/auth/register với planType='YEARLY' ($100.00, phone='+84 912-345-678') trả 200/201; lưu jamesthew_token; AuthContext cập nhật user/isAuthenticated=true; điều hướng replace về '/'. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RegisterPage.jsx, AuthContext.jsx, api.js. |

### 90. UI-REGISTER-0090 — Đăng ký + thanh toán thành công gói YEARLY ($100.00) — đăng ký không điền số điện thoại (optional rỗng) [UI-REGISTER-0090]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 90 |
| 2 | **ID/Mã kiểm thử** | UI-REGISTER-0090 |
| 3 | **Tên kiểm thử** | Đăng ký + thanh toán thành công gói YEARLY ($100.00) — đăng ký không điền số điện thoại (optional rỗng) [UI-REGISTER-0090] |
| 4 | **Mô tả kiểm thử** | Xác minh luồng trọn vẹn tạo tài khoản + thanh toán gói YEARLY (365 ngày) và tự động đăng nhập (đăng ký không điền số điện thoại (optional rỗng)). |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite dev/preview build qua API Gateway (:8080) hoặc MSW/axios mock cô lập; localStorage sạch trước mỗi case; cookie HttpOnly refresh token bật withCredentials: true; viewport chuẩn 1280x800 (và 360x800 cho responsive). |
| 6 | **Các bước thực hiện** | 1. Mở /register với state.from=None (phone='').<br>2. Điền đầy đủ thông tin tài khoản, chọn YEARLY, điền thẻ test sandbox.<br>3. Nhấn 'Complete Registration & Pay $100.00'.<br>4. Quan sát trạng thái loading, localStorage và điều hướng. |
| 7 | **Dữ liệu để kiểm thử** | planType=YEARLY; amount=$100.00; state.from=None; phone=''; card=4000123456789010 (sandbox) |
| 8 | **Kết quả mong đợi** | POST /api/auth/register với planType='YEARLY' ($100.00, phone='') trả 200/201; lưu jamesthew_token; AuthContext cập nhật user/isAuthenticated=true; điều hướng replace về '/'. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RegisterPage.jsx, AuthContext.jsx, api.js. |

### 91. UI-REGISTER-0091 — Nút submit hiển thị 'Processing Subscription…' và bị disable khi đang gửi request (gói MONTHLY ($10.00) khởi tạo mới) [UI-REGISTER-0091]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 91 |
| 2 | **ID/Mã kiểm thử** | UI-REGISTER-0091 |
| 3 | **Tên kiểm thử** | Nút submit hiển thị 'Processing Subscription…' và bị disable khi đang gửi request (gói MONTHLY ($10.00) khởi tạo mới) [UI-REGISTER-0091] |
| 4 | **Mô tả kiểm thử** | Kiểm tra hành vi UX/bảo mật thanh toán đăng ký (gói MONTHLY ($10.00) khởi tạo mới). |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite dev/preview build qua API Gateway (:8080) hoặc MSW/axios mock cô lập; localStorage sạch trước mỗi case; cookie HttpOnly refresh token bật withCredentials: true; viewport chuẩn 1280x800 (và 360x800 cho responsive). |
| 6 | **Các bước thực hiện** | 1. Mở /register với cấu hình planType=MONTHLY; amount=$10.00.<br>2. Thực hiện kịch bản kiểm thử: API /auth/register trễ 2000ms.<br>3. Kiểm tra DOM, network, console và storage. |
| 7 | **Dữ liệu để kiểm thử** | API /auth/register trễ 2000ms; planType=MONTHLY; amount=$10.00 |
| 8 | **Kết quả mong đợi** | Nút disabled=true, spinner hiển thị; bấm đúp liên tiếp không tạo request thứ 2. Nhãn nút và tổng tiền phản ánh đúng gói MONTHLY $10.00 USD. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RegisterPage.jsx, AuthContext.jsx, api.js. |

### 92. UI-REGISTER-0092 — Nút submit hiển thị 'Processing Subscription…' và bị disable khi đang gửi request (gói YEARLY ($100.00) đi từ cổng khóa /recipes/502) [UI-REGISTER-0092]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 92 |
| 2 | **ID/Mã kiểm thử** | UI-REGISTER-0092 |
| 3 | **Tên kiểm thử** | Nút submit hiển thị 'Processing Subscription…' và bị disable khi đang gửi request (gói YEARLY ($100.00) đi từ cổng khóa /recipes/502) [UI-REGISTER-0092] |
| 4 | **Mô tả kiểm thử** | Kiểm tra hành vi UX/bảo mật thanh toán đăng ký (gói YEARLY ($100.00) đi từ cổng khóa /recipes/502). |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite dev/preview build qua API Gateway (:8080) hoặc MSW/axios mock cô lập; localStorage sạch trước mỗi case; cookie HttpOnly refresh token bật withCredentials: true; viewport chuẩn 1280x800 (và 360x800 cho responsive). |
| 6 | **Các bước thực hiện** | 1. Mở /register với cấu hình planType=YEARLY; state.from=/recipes/502.<br>2. Thực hiện kịch bản kiểm thử: API /auth/register trễ 2000ms.<br>3. Kiểm tra DOM, network, console và storage. |
| 7 | **Dữ liệu để kiểm thử** | API /auth/register trễ 2000ms; planType=YEARLY; state.from=/recipes/502 |
| 8 | **Kết quả mong đợi** | Nút disabled=true, spinner hiển thị; bấm đúp liên tiếp không tạo request thứ 2. Bảo toàn ngữ cảnh returnLocation '/recipes/502' và mệnh giá YEARLY $100.00 USD. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RegisterPage.jsx, AuthContext.jsx, api.js. |

### 93. UI-REGISTER-0093 — Nút submit hiển thị 'Processing Subscription…' và bị disable khi đang gửi request (phục hồi sau một lần lỗi mạng/thẻ bị từ chối trước đó) [UI-REGISTER-0093]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 93 |
| 2 | **ID/Mã kiểm thử** | UI-REGISTER-0093 |
| 3 | **Tên kiểm thử** | Nút submit hiển thị 'Processing Subscription…' và bị disable khi đang gửi request (phục hồi sau một lần lỗi mạng/thẻ bị từ chối trước đó) [UI-REGISTER-0093] |
| 4 | **Mô tả kiểm thử** | Kiểm tra hành vi UX/bảo mật thanh toán đăng ký (phục hồi sau một lần lỗi mạng/thẻ bị từ chối trước đó). |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite dev/preview build qua API Gateway (:8080) hoặc MSW/axios mock cô lập; localStorage sạch trước mỗi case; cookie HttpOnly refresh token bật withCredentials: true; viewport chuẩn 1280x800 (và 360x800 cho responsive). |
| 6 | **Các bước thực hiện** | 1. Mở /register với cấu hình priorAttempt=failed -> secondAttempt.<br>2. Thực hiện kịch bản kiểm thử: API /auth/register trễ 2000ms.<br>3. Kiểm tra DOM, network, console và storage. |
| 7 | **Dữ liệu để kiểm thử** | API /auth/register trễ 2000ms; priorAttempt=failed -> secondAttempt |
| 8 | **Kết quả mong đợi** | Nút disabled=true, spinner hiển thị; bấm đúp liên tiếp không tạo request thứ 2. Trạng thái lỗi của lần thử trước được dọn sạch, không kẹt state hay rò rỉ dữ liệu thẻ giữa hai lần submit. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RegisterPage.jsx, AuthContext.jsx, api.js. |

### 94. UI-REGISTER-0094 — Bấm đúp chuột siêu nhanh (double click < 50ms) vào nút Complete Registration & Pay (gói MONTHLY ($10.00) khởi tạo mới) [UI-REGISTER-0094]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 94 |
| 2 | **ID/Mã kiểm thử** | UI-REGISTER-0094 |
| 3 | **Tên kiểm thử** | Bấm đúp chuột siêu nhanh (double click < 50ms) vào nút Complete Registration & Pay (gói MONTHLY ($10.00) khởi tạo mới) [UI-REGISTER-0094] |
| 4 | **Mô tả kiểm thử** | Kiểm tra hành vi UX/bảo mật thanh toán đăng ký (gói MONTHLY ($10.00) khởi tạo mới). |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite dev/preview build qua API Gateway (:8080) hoặc MSW/axios mock cô lập; localStorage sạch trước mỗi case; cookie HttpOnly refresh token bật withCredentials: true; viewport chuẩn 1280x800 (và 360x800 cho responsive). |
| 6 | **Các bước thực hiện** | 1. Mở /register với cấu hình planType=MONTHLY; amount=$10.00.<br>2. Thực hiện kịch bản kiểm thử: Rapid double click trên nút submit.<br>3. Kiểm tra DOM, network, console và storage. |
| 7 | **Dữ liệu để kiểm thử** | Rapid double click trên nút submit; planType=MONTHLY; amount=$10.00 |
| 8 | **Kết quả mong đợi** | Chỉ duy nhất 1 request POST /api/auth/register được gửi; không nhân đôi giao dịch thanh toán. Nhãn nút và tổng tiền phản ánh đúng gói MONTHLY $10.00 USD. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RegisterPage.jsx, AuthContext.jsx, api.js. |

### 95. UI-REGISTER-0095 — Bấm đúp chuột siêu nhanh (double click < 50ms) vào nút Complete Registration & Pay (gói YEARLY ($100.00) đi từ cổng khóa /recipes/502) [UI-REGISTER-0095]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 95 |
| 2 | **ID/Mã kiểm thử** | UI-REGISTER-0095 |
| 3 | **Tên kiểm thử** | Bấm đúp chuột siêu nhanh (double click < 50ms) vào nút Complete Registration & Pay (gói YEARLY ($100.00) đi từ cổng khóa /recipes/502) [UI-REGISTER-0095] |
| 4 | **Mô tả kiểm thử** | Kiểm tra hành vi UX/bảo mật thanh toán đăng ký (gói YEARLY ($100.00) đi từ cổng khóa /recipes/502). |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite dev/preview build qua API Gateway (:8080) hoặc MSW/axios mock cô lập; localStorage sạch trước mỗi case; cookie HttpOnly refresh token bật withCredentials: true; viewport chuẩn 1280x800 (và 360x800 cho responsive). |
| 6 | **Các bước thực hiện** | 1. Mở /register với cấu hình planType=YEARLY; state.from=/recipes/502.<br>2. Thực hiện kịch bản kiểm thử: Rapid double click trên nút submit.<br>3. Kiểm tra DOM, network, console và storage. |
| 7 | **Dữ liệu để kiểm thử** | Rapid double click trên nút submit; planType=YEARLY; state.from=/recipes/502 |
| 8 | **Kết quả mong đợi** | Chỉ duy nhất 1 request POST /api/auth/register được gửi; không nhân đôi giao dịch thanh toán. Bảo toàn ngữ cảnh returnLocation '/recipes/502' và mệnh giá YEARLY $100.00 USD. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RegisterPage.jsx, AuthContext.jsx, api.js. |

### 96. UI-REGISTER-0096 — Bấm đúp chuột siêu nhanh (double click < 50ms) vào nút Complete Registration & Pay (phục hồi sau một lần lỗi mạng/thẻ bị từ chối trước đó) [UI-REGISTER-0096]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 96 |
| 2 | **ID/Mã kiểm thử** | UI-REGISTER-0096 |
| 3 | **Tên kiểm thử** | Bấm đúp chuột siêu nhanh (double click < 50ms) vào nút Complete Registration & Pay (phục hồi sau một lần lỗi mạng/thẻ bị từ chối trước đó) [UI-REGISTER-0096] |
| 4 | **Mô tả kiểm thử** | Kiểm tra hành vi UX/bảo mật thanh toán đăng ký (phục hồi sau một lần lỗi mạng/thẻ bị từ chối trước đó). |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite dev/preview build qua API Gateway (:8080) hoặc MSW/axios mock cô lập; localStorage sạch trước mỗi case; cookie HttpOnly refresh token bật withCredentials: true; viewport chuẩn 1280x800 (và 360x800 cho responsive). |
| 6 | **Các bước thực hiện** | 1. Mở /register với cấu hình priorAttempt=failed -> secondAttempt.<br>2. Thực hiện kịch bản kiểm thử: Rapid double click trên nút submit.<br>3. Kiểm tra DOM, network, console và storage. |
| 7 | **Dữ liệu để kiểm thử** | Rapid double click trên nút submit; priorAttempt=failed -> secondAttempt |
| 8 | **Kết quả mong đợi** | Chỉ duy nhất 1 request POST /api/auth/register được gửi; không nhân đôi giao dịch thanh toán. Trạng thái lỗi của lần thử trước được dọn sạch, không kẹt state hay rò rỉ dữ liệu thẻ giữa hai lần submit. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RegisterPage.jsx, AuthContext.jsx, api.js. |

### 97. UI-REGISTER-0097 — Xóa thẻ/CVV sau khi rời trang /register (unmount component) (gói MONTHLY ($10.00) khởi tạo mới) [UI-REGISTER-0097]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 97 |
| 2 | **ID/Mã kiểm thử** | UI-REGISTER-0097 |
| 3 | **Tên kiểm thử** | Xóa thẻ/CVV sau khi rời trang /register (unmount component) (gói MONTHLY ($10.00) khởi tạo mới) [UI-REGISTER-0097] |
| 4 | **Mô tả kiểm thử** | Kiểm tra hành vi UX/bảo mật thanh toán đăng ký (gói MONTHLY ($10.00) khởi tạo mới). |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite dev/preview build qua API Gateway (:8080) hoặc MSW/axios mock cô lập; localStorage sạch trước mỗi case; cookie HttpOnly refresh token bật withCredentials: true; viewport chuẩn 1280x800 (và 360x800 cho responsive). |
| 6 | **Các bước thực hiện** | 1. Mở /register với cấu hình planType=MONTHLY; amount=$10.00.<br>2. Thực hiện kịch bản kiểm thử: Đăng ký xong điều hướng sang / -> inspect memory/localStorage/sessionStorage.<br>3. Kiểm tra DOM, network, console và storage. |
| 7 | **Dữ liệu để kiểm thử** | Đăng ký xong điều hướng sang / -> inspect memory/localStorage/sessionStorage; planType=MONTHLY; amount=$10.00 |
| 8 | **Kết quả mong đợi** | PAN đầy đủ và CVV KHÔNG bao giờ được lưu trong localStorage, sessionStorage hay URL. Nhãn nút và tổng tiền phản ánh đúng gói MONTHLY $10.00 USD. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RegisterPage.jsx, AuthContext.jsx, api.js. |

### 98. UI-REGISTER-0098 — Xóa thẻ/CVV sau khi rời trang /register (unmount component) (gói YEARLY ($100.00) đi từ cổng khóa /recipes/502) [UI-REGISTER-0098]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 98 |
| 2 | **ID/Mã kiểm thử** | UI-REGISTER-0098 |
| 3 | **Tên kiểm thử** | Xóa thẻ/CVV sau khi rời trang /register (unmount component) (gói YEARLY ($100.00) đi từ cổng khóa /recipes/502) [UI-REGISTER-0098] |
| 4 | **Mô tả kiểm thử** | Kiểm tra hành vi UX/bảo mật thanh toán đăng ký (gói YEARLY ($100.00) đi từ cổng khóa /recipes/502). |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite dev/preview build qua API Gateway (:8080) hoặc MSW/axios mock cô lập; localStorage sạch trước mỗi case; cookie HttpOnly refresh token bật withCredentials: true; viewport chuẩn 1280x800 (và 360x800 cho responsive). |
| 6 | **Các bước thực hiện** | 1. Mở /register với cấu hình planType=YEARLY; state.from=/recipes/502.<br>2. Thực hiện kịch bản kiểm thử: Đăng ký xong điều hướng sang / -> inspect memory/localStorage/sessionStorage.<br>3. Kiểm tra DOM, network, console và storage. |
| 7 | **Dữ liệu để kiểm thử** | Đăng ký xong điều hướng sang / -> inspect memory/localStorage/sessionStorage; planType=YEARLY; state.from=/recipes/502 |
| 8 | **Kết quả mong đợi** | PAN đầy đủ và CVV KHÔNG bao giờ được lưu trong localStorage, sessionStorage hay URL. Bảo toàn ngữ cảnh returnLocation '/recipes/502' và mệnh giá YEARLY $100.00 USD. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RegisterPage.jsx, AuthContext.jsx, api.js. |

### 99. UI-REGISTER-0099 — Xóa thẻ/CVV sau khi rời trang /register (unmount component) (phục hồi sau một lần lỗi mạng/thẻ bị từ chối trước đó) [UI-REGISTER-0099]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 99 |
| 2 | **ID/Mã kiểm thử** | UI-REGISTER-0099 |
| 3 | **Tên kiểm thử** | Xóa thẻ/CVV sau khi rời trang /register (unmount component) (phục hồi sau một lần lỗi mạng/thẻ bị từ chối trước đó) [UI-REGISTER-0099] |
| 4 | **Mô tả kiểm thử** | Kiểm tra hành vi UX/bảo mật thanh toán đăng ký (phục hồi sau một lần lỗi mạng/thẻ bị từ chối trước đó). |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite dev/preview build qua API Gateway (:8080) hoặc MSW/axios mock cô lập; localStorage sạch trước mỗi case; cookie HttpOnly refresh token bật withCredentials: true; viewport chuẩn 1280x800 (và 360x800 cho responsive). |
| 6 | **Các bước thực hiện** | 1. Mở /register với cấu hình priorAttempt=failed -> secondAttempt.<br>2. Thực hiện kịch bản kiểm thử: Đăng ký xong điều hướng sang / -> inspect memory/localStorage/sessionStorage.<br>3. Kiểm tra DOM, network, console và storage. |
| 7 | **Dữ liệu để kiểm thử** | Đăng ký xong điều hướng sang / -> inspect memory/localStorage/sessionStorage; priorAttempt=failed -> secondAttempt |
| 8 | **Kết quả mong đợi** | PAN đầy đủ và CVV KHÔNG bao giờ được lưu trong localStorage, sessionStorage hay URL. Trạng thái lỗi của lần thử trước được dọn sạch, không kẹt state hay rò rỉ dữ liệu thẻ giữa hai lần submit. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RegisterPage.jsx, AuthContext.jsx, api.js. |

### 100. UI-REGISTER-0100 — Không log số thẻ hay CVV ra browser console trong quá trình submit lỗi hoặc thành công (gói MONTHLY ($10.00) khởi tạo mới) [UI-REGISTER-0100]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 100 |
| 2 | **ID/Mã kiểm thử** | UI-REGISTER-0100 |
| 3 | **Tên kiểm thử** | Không log số thẻ hay CVV ra browser console trong quá trình submit lỗi hoặc thành công (gói MONTHLY ($10.00) khởi tạo mới) [UI-REGISTER-0100] |
| 4 | **Mô tả kiểm thử** | Kiểm tra hành vi UX/bảo mật thanh toán đăng ký (gói MONTHLY ($10.00) khởi tạo mới). |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite dev/preview build qua API Gateway (:8080) hoặc MSW/axios mock cô lập; localStorage sạch trước mỗi case; cookie HttpOnly refresh token bật withCredentials: true; viewport chuẩn 1280x800 (và 360x800 cho responsive). |
| 6 | **Các bước thực hiện** | 1. Mở /register với cấu hình planType=MONTHLY; amount=$10.00.<br>2. Thực hiện kịch bản kiểm thử: Theo dõi console.log/error/warn khi submit.<br>3. Kiểm tra DOM, network, console và storage. |
| 7 | **Dữ liệu để kiểm thử** | Theo dõi console.log/error/warn khi submit; planType=MONTHLY; amount=$10.00 |
| 8 | **Kết quả mong đợi** | Không xuất hiện chuỗi số thẻ 16 số hoặc CVV trong console. Nhãn nút và tổng tiền phản ánh đúng gói MONTHLY $10.00 USD. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RegisterPage.jsx, AuthContext.jsx, api.js. |

### 101. UI-REGISTER-0101 — Không log số thẻ hay CVV ra browser console trong quá trình submit lỗi hoặc thành công (gói YEARLY ($100.00) đi từ cổng khóa /recipes/502) [UI-REGISTER-0101]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 101 |
| 2 | **ID/Mã kiểm thử** | UI-REGISTER-0101 |
| 3 | **Tên kiểm thử** | Không log số thẻ hay CVV ra browser console trong quá trình submit lỗi hoặc thành công (gói YEARLY ($100.00) đi từ cổng khóa /recipes/502) [UI-REGISTER-0101] |
| 4 | **Mô tả kiểm thử** | Kiểm tra hành vi UX/bảo mật thanh toán đăng ký (gói YEARLY ($100.00) đi từ cổng khóa /recipes/502). |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite dev/preview build qua API Gateway (:8080) hoặc MSW/axios mock cô lập; localStorage sạch trước mỗi case; cookie HttpOnly refresh token bật withCredentials: true; viewport chuẩn 1280x800 (và 360x800 cho responsive). |
| 6 | **Các bước thực hiện** | 1. Mở /register với cấu hình planType=YEARLY; state.from=/recipes/502.<br>2. Thực hiện kịch bản kiểm thử: Theo dõi console.log/error/warn khi submit.<br>3. Kiểm tra DOM, network, console và storage. |
| 7 | **Dữ liệu để kiểm thử** | Theo dõi console.log/error/warn khi submit; planType=YEARLY; state.from=/recipes/502 |
| 8 | **Kết quả mong đợi** | Không xuất hiện chuỗi số thẻ 16 số hoặc CVV trong console. Bảo toàn ngữ cảnh returnLocation '/recipes/502' và mệnh giá YEARLY $100.00 USD. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RegisterPage.jsx, AuthContext.jsx, api.js. |

### 102. UI-REGISTER-0102 — Không log số thẻ hay CVV ra browser console trong quá trình submit lỗi hoặc thành công (phục hồi sau một lần lỗi mạng/thẻ bị từ chối trước đó) [UI-REGISTER-0102]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 102 |
| 2 | **ID/Mã kiểm thử** | UI-REGISTER-0102 |
| 3 | **Tên kiểm thử** | Không log số thẻ hay CVV ra browser console trong quá trình submit lỗi hoặc thành công (phục hồi sau một lần lỗi mạng/thẻ bị từ chối trước đó) [UI-REGISTER-0102] |
| 4 | **Mô tả kiểm thử** | Kiểm tra hành vi UX/bảo mật thanh toán đăng ký (phục hồi sau một lần lỗi mạng/thẻ bị từ chối trước đó). |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite dev/preview build qua API Gateway (:8080) hoặc MSW/axios mock cô lập; localStorage sạch trước mỗi case; cookie HttpOnly refresh token bật withCredentials: true; viewport chuẩn 1280x800 (và 360x800 cho responsive). |
| 6 | **Các bước thực hiện** | 1. Mở /register với cấu hình priorAttempt=failed -> secondAttempt.<br>2. Thực hiện kịch bản kiểm thử: Theo dõi console.log/error/warn khi submit.<br>3. Kiểm tra DOM, network, console và storage. |
| 7 | **Dữ liệu để kiểm thử** | Theo dõi console.log/error/warn khi submit; priorAttempt=failed -> secondAttempt |
| 8 | **Kết quả mong đợi** | Không xuất hiện chuỗi số thẻ 16 số hoặc CVV trong console. Trạng thái lỗi của lần thử trước được dọn sạch, không kẹt state hay rò rỉ dữ liệu thẻ giữa hai lần submit. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RegisterPage.jsx, AuthContext.jsx, api.js. |

### 103. UI-REGISTER-0103 — Kiểm toán payload gửi lên POST /api/auth/register có chứa confirmPassword dư thừa (gói MONTHLY ($10.00) khởi tạo mới) [UI-REGISTER-0103]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 103 |
| 2 | **ID/Mã kiểm thử** | UI-REGISTER-0103 |
| 3 | **Tên kiểm thử** | Kiểm toán payload gửi lên POST /api/auth/register có chứa confirmPassword dư thừa (gói MONTHLY ($10.00) khởi tạo mới) [UI-REGISTER-0103] |
| 4 | **Mô tả kiểm thử** | Kiểm tra hành vi UX/bảo mật thanh toán đăng ký (gói MONTHLY ($10.00) khởi tạo mới). |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite dev/preview build qua API Gateway (:8080) hoặc MSW/axios mock cô lập; localStorage sạch trước mỗi case; cookie HttpOnly refresh token bật withCredentials: true; viewport chuẩn 1280x800 (và 360x800 cho responsive). |
| 6 | **Các bước thực hiện** | 1. Mở /register với cấu hình planType=MONTHLY; amount=$10.00.<br>2. Thực hiện kịch bản kiểm thử: Inspect Network request body.<br>3. Kiểm tra DOM, network, console và storage. |
| 7 | **Dữ liệu để kiểm thử** | Inspect Network request body; planType=MONTHLY; amount=$10.00 |
| 8 | **Kết quả mong đợi** | Ghi nhận RegisterPage L57 gửi nguyên formData (gồm cả confirmPassword); backend bỏ qua trường thừa nhưng vẫn cần kiểm chứng contract. Nhãn nút và tổng tiền phản ánh đúng gói MONTHLY $10.00 USD. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RegisterPage.jsx, AuthContext.jsx, api.js. |

### 104. UI-REGISTER-0104 — Kiểm toán payload gửi lên POST /api/auth/register có chứa confirmPassword dư thừa (gói YEARLY ($100.00) đi từ cổng khóa /recipes/502) [UI-REGISTER-0104]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 104 |
| 2 | **ID/Mã kiểm thử** | UI-REGISTER-0104 |
| 3 | **Tên kiểm thử** | Kiểm toán payload gửi lên POST /api/auth/register có chứa confirmPassword dư thừa (gói YEARLY ($100.00) đi từ cổng khóa /recipes/502) [UI-REGISTER-0104] |
| 4 | **Mô tả kiểm thử** | Kiểm tra hành vi UX/bảo mật thanh toán đăng ký (gói YEARLY ($100.00) đi từ cổng khóa /recipes/502). |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite dev/preview build qua API Gateway (:8080) hoặc MSW/axios mock cô lập; localStorage sạch trước mỗi case; cookie HttpOnly refresh token bật withCredentials: true; viewport chuẩn 1280x800 (và 360x800 cho responsive). |
| 6 | **Các bước thực hiện** | 1. Mở /register với cấu hình planType=YEARLY; state.from=/recipes/502.<br>2. Thực hiện kịch bản kiểm thử: Inspect Network request body.<br>3. Kiểm tra DOM, network, console và storage. |
| 7 | **Dữ liệu để kiểm thử** | Inspect Network request body; planType=YEARLY; state.from=/recipes/502 |
| 8 | **Kết quả mong đợi** | Ghi nhận RegisterPage L57 gửi nguyên formData (gồm cả confirmPassword); backend bỏ qua trường thừa nhưng vẫn cần kiểm chứng contract. Bảo toàn ngữ cảnh returnLocation '/recipes/502' và mệnh giá YEARLY $100.00 USD. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RegisterPage.jsx, AuthContext.jsx, api.js. |

### 105. UI-REGISTER-0105 — Kiểm toán payload gửi lên POST /api/auth/register có chứa confirmPassword dư thừa (phục hồi sau một lần lỗi mạng/thẻ bị từ chối trước đó) [UI-REGISTER-0105]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 105 |
| 2 | **ID/Mã kiểm thử** | UI-REGISTER-0105 |
| 3 | **Tên kiểm thử** | Kiểm toán payload gửi lên POST /api/auth/register có chứa confirmPassword dư thừa (phục hồi sau một lần lỗi mạng/thẻ bị từ chối trước đó) [UI-REGISTER-0105] |
| 4 | **Mô tả kiểm thử** | Kiểm tra hành vi UX/bảo mật thanh toán đăng ký (phục hồi sau một lần lỗi mạng/thẻ bị từ chối trước đó). |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite dev/preview build qua API Gateway (:8080) hoặc MSW/axios mock cô lập; localStorage sạch trước mỗi case; cookie HttpOnly refresh token bật withCredentials: true; viewport chuẩn 1280x800 (và 360x800 cho responsive). |
| 6 | **Các bước thực hiện** | 1. Mở /register với cấu hình priorAttempt=failed -> secondAttempt.<br>2. Thực hiện kịch bản kiểm thử: Inspect Network request body.<br>3. Kiểm tra DOM, network, console và storage. |
| 7 | **Dữ liệu để kiểm thử** | Inspect Network request body; priorAttempt=failed -> secondAttempt |
| 8 | **Kết quả mong đợi** | Ghi nhận RegisterPage L57 gửi nguyên formData (gồm cả confirmPassword); backend bỏ qua trường thừa nhưng vẫn cần kiểm chứng contract. Trạng thái lỗi của lần thử trước được dọn sạch, không kẹt state hay rò rỉ dữ liệu thẻ giữa hai lần submit. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RegisterPage.jsx, AuthContext.jsx, api.js. |

### 106. UI-REGISTER-0106 — Quay lại nút Back trình duyệt sau khi đăng ký thành công (gói MONTHLY ($10.00) khởi tạo mới) [UI-REGISTER-0106]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 106 |
| 2 | **ID/Mã kiểm thử** | UI-REGISTER-0106 |
| 3 | **Tên kiểm thử** | Quay lại nút Back trình duyệt sau khi đăng ký thành công (gói MONTHLY ($10.00) khởi tạo mới) [UI-REGISTER-0106] |
| 4 | **Mô tả kiểm thử** | Kiểm tra hành vi UX/bảo mật thanh toán đăng ký (gói MONTHLY ($10.00) khởi tạo mới). |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite dev/preview build qua API Gateway (:8080) hoặc MSW/axios mock cô lập; localStorage sạch trước mỗi case; cookie HttpOnly refresh token bật withCredentials: true; viewport chuẩn 1280x800 (và 360x800 cho responsive). |
| 6 | **Các bước thực hiện** | 1. Mở /register với cấu hình planType=MONTHLY; amount=$10.00.<br>2. Thực hiện kịch bản kiểm thử: Đăng ký xong ở '/' -> nhấn Browser Back.<br>3. Kiểm tra DOM, network, console và storage. |
| 7 | **Dữ liệu để kiểm thử** | Đăng ký xong ở '/' -> nhấn Browser Back; planType=MONTHLY; amount=$10.00 |
| 8 | **Kết quả mong đợi** | Vì navigate(returnTo, { replace: true }), nút Back không đưa người dùng quay lại form đã điền thẻ. Nhãn nút và tổng tiền phản ánh đúng gói MONTHLY $10.00 USD. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RegisterPage.jsx, AuthContext.jsx, api.js. |

### 107. UI-REGISTER-0107 — Quay lại nút Back trình duyệt sau khi đăng ký thành công (gói YEARLY ($100.00) đi từ cổng khóa /recipes/502) [UI-REGISTER-0107]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 107 |
| 2 | **ID/Mã kiểm thử** | UI-REGISTER-0107 |
| 3 | **Tên kiểm thử** | Quay lại nút Back trình duyệt sau khi đăng ký thành công (gói YEARLY ($100.00) đi từ cổng khóa /recipes/502) [UI-REGISTER-0107] |
| 4 | **Mô tả kiểm thử** | Kiểm tra hành vi UX/bảo mật thanh toán đăng ký (gói YEARLY ($100.00) đi từ cổng khóa /recipes/502). |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite dev/preview build qua API Gateway (:8080) hoặc MSW/axios mock cô lập; localStorage sạch trước mỗi case; cookie HttpOnly refresh token bật withCredentials: true; viewport chuẩn 1280x800 (và 360x800 cho responsive). |
| 6 | **Các bước thực hiện** | 1. Mở /register với cấu hình planType=YEARLY; state.from=/recipes/502.<br>2. Thực hiện kịch bản kiểm thử: Đăng ký xong ở '/' -> nhấn Browser Back.<br>3. Kiểm tra DOM, network, console và storage. |
| 7 | **Dữ liệu để kiểm thử** | Đăng ký xong ở '/' -> nhấn Browser Back; planType=YEARLY; state.from=/recipes/502 |
| 8 | **Kết quả mong đợi** | Vì navigate(returnTo, { replace: true }), nút Back không đưa người dùng quay lại form đã điền thẻ. Bảo toàn ngữ cảnh returnLocation '/recipes/502' và mệnh giá YEARLY $100.00 USD. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RegisterPage.jsx, AuthContext.jsx, api.js. |

### 108. UI-REGISTER-0108 — Quay lại nút Back trình duyệt sau khi đăng ký thành công (phục hồi sau một lần lỗi mạng/thẻ bị từ chối trước đó) [UI-REGISTER-0108]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 108 |
| 2 | **ID/Mã kiểm thử** | UI-REGISTER-0108 |
| 3 | **Tên kiểm thử** | Quay lại nút Back trình duyệt sau khi đăng ký thành công (phục hồi sau một lần lỗi mạng/thẻ bị từ chối trước đó) [UI-REGISTER-0108] |
| 4 | **Mô tả kiểm thử** | Kiểm tra hành vi UX/bảo mật thanh toán đăng ký (phục hồi sau một lần lỗi mạng/thẻ bị từ chối trước đó). |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite dev/preview build qua API Gateway (:8080) hoặc MSW/axios mock cô lập; localStorage sạch trước mỗi case; cookie HttpOnly refresh token bật withCredentials: true; viewport chuẩn 1280x800 (và 360x800 cho responsive). |
| 6 | **Các bước thực hiện** | 1. Mở /register với cấu hình priorAttempt=failed -> secondAttempt.<br>2. Thực hiện kịch bản kiểm thử: Đăng ký xong ở '/' -> nhấn Browser Back.<br>3. Kiểm tra DOM, network, console và storage. |
| 7 | **Dữ liệu để kiểm thử** | Đăng ký xong ở '/' -> nhấn Browser Back; priorAttempt=failed -> secondAttempt |
| 8 | **Kết quả mong đợi** | Vì navigate(returnTo, { replace: true }), nút Back không đưa người dùng quay lại form đã điền thẻ. Trạng thái lỗi của lần thử trước được dọn sạch, không kẹt state hay rò rỉ dữ liệu thẻ giữa hai lần submit. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RegisterPage.jsx, AuthContext.jsx, api.js. |

### 109. UI-REGISTER-0109 — Điều hướng sang /login qua link 'Sign in here' bảo toàn location.state.from (gói MONTHLY ($10.00) khởi tạo mới) [UI-REGISTER-0109]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 109 |
| 2 | **ID/Mã kiểm thử** | UI-REGISTER-0109 |
| 3 | **Tên kiểm thử** | Điều hướng sang /login qua link 'Sign in here' bảo toàn location.state.from (gói MONTHLY ($10.00) khởi tạo mới) [UI-REGISTER-0109] |
| 4 | **Mô tả kiểm thử** | Kiểm tra hành vi UX/bảo mật thanh toán đăng ký (gói MONTHLY ($10.00) khởi tạo mới). |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite dev/preview build qua API Gateway (:8080) hoặc MSW/axios mock cô lập; localStorage sạch trước mỗi case; cookie HttpOnly refresh token bật withCredentials: true; viewport chuẩn 1280x800 (và 360x800 cho responsive). |
| 6 | **Các bước thực hiện** | 1. Mở /register với cấu hình planType=MONTHLY; amount=$10.00.<br>2. Thực hiện kịch bản kiểm thử: Từ /recipes/502 -> /register -> click 'Sign in here'.<br>3. Kiểm tra DOM, network, console và storage. |
| 7 | **Dữ liệu để kiểm thử** | Từ /recipes/502 -> /register -> click 'Sign in here'; planType=MONTHLY; amount=$10.00 |
| 8 | **Kết quả mong đợi** | LoginPage nhận đúng location.state.from='/recipes/502'. Nhãn nút và tổng tiền phản ánh đúng gói MONTHLY $10.00 USD. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RegisterPage.jsx, AuthContext.jsx, api.js. |

### 110. UI-REGISTER-0110 — Điều hướng sang /login qua link 'Sign in here' bảo toàn location.state.from (gói YEARLY ($100.00) đi từ cổng khóa /recipes/502) [UI-REGISTER-0110]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 110 |
| 2 | **ID/Mã kiểm thử** | UI-REGISTER-0110 |
| 3 | **Tên kiểm thử** | Điều hướng sang /login qua link 'Sign in here' bảo toàn location.state.from (gói YEARLY ($100.00) đi từ cổng khóa /recipes/502) [UI-REGISTER-0110] |
| 4 | **Mô tả kiểm thử** | Kiểm tra hành vi UX/bảo mật thanh toán đăng ký (gói YEARLY ($100.00) đi từ cổng khóa /recipes/502). |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite dev/preview build qua API Gateway (:8080) hoặc MSW/axios mock cô lập; localStorage sạch trước mỗi case; cookie HttpOnly refresh token bật withCredentials: true; viewport chuẩn 1280x800 (và 360x800 cho responsive). |
| 6 | **Các bước thực hiện** | 1. Mở /register với cấu hình planType=YEARLY; state.from=/recipes/502.<br>2. Thực hiện kịch bản kiểm thử: Từ /recipes/502 -> /register -> click 'Sign in here'.<br>3. Kiểm tra DOM, network, console và storage. |
| 7 | **Dữ liệu để kiểm thử** | Từ /recipes/502 -> /register -> click 'Sign in here'; planType=YEARLY; state.from=/recipes/502 |
| 8 | **Kết quả mong đợi** | LoginPage nhận đúng location.state.from='/recipes/502'. Bảo toàn ngữ cảnh returnLocation '/recipes/502' và mệnh giá YEARLY $100.00 USD. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RegisterPage.jsx, AuthContext.jsx, api.js. |

### 111. UI-REGISTER-0111 — Điều hướng sang /login qua link 'Sign in here' bảo toàn location.state.from (phục hồi sau một lần lỗi mạng/thẻ bị từ chối trước đó) [UI-REGISTER-0111]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 111 |
| 2 | **ID/Mã kiểm thử** | UI-REGISTER-0111 |
| 3 | **Tên kiểm thử** | Điều hướng sang /login qua link 'Sign in here' bảo toàn location.state.from (phục hồi sau một lần lỗi mạng/thẻ bị từ chối trước đó) [UI-REGISTER-0111] |
| 4 | **Mô tả kiểm thử** | Kiểm tra hành vi UX/bảo mật thanh toán đăng ký (phục hồi sau một lần lỗi mạng/thẻ bị từ chối trước đó). |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite dev/preview build qua API Gateway (:8080) hoặc MSW/axios mock cô lập; localStorage sạch trước mỗi case; cookie HttpOnly refresh token bật withCredentials: true; viewport chuẩn 1280x800 (và 360x800 cho responsive). |
| 6 | **Các bước thực hiện** | 1. Mở /register với cấu hình priorAttempt=failed -> secondAttempt.<br>2. Thực hiện kịch bản kiểm thử: Từ /recipes/502 -> /register -> click 'Sign in here'.<br>3. Kiểm tra DOM, network, console và storage. |
| 7 | **Dữ liệu để kiểm thử** | Từ /recipes/502 -> /register -> click 'Sign in here'; priorAttempt=failed -> secondAttempt |
| 8 | **Kết quả mong đợi** | LoginPage nhận đúng location.state.from='/recipes/502'. Trạng thái lỗi của lần thử trước được dọn sạch, không kẹt state hay rò rỉ dữ liệu thẻ giữa hai lần submit. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RegisterPage.jsx, AuthContext.jsx, api.js. |

### 112. UI-REGISTER-0112 — Chuyển tab trình duyệt hoặc reload giữa chừng khi chưa bấm Pay (gói MONTHLY ($10.00) khởi tạo mới) [UI-REGISTER-0112]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 112 |
| 2 | **ID/Mã kiểm thử** | UI-REGISTER-0112 |
| 3 | **Tên kiểm thử** | Chuyển tab trình duyệt hoặc reload giữa chừng khi chưa bấm Pay (gói MONTHLY ($10.00) khởi tạo mới) [UI-REGISTER-0112] |
| 4 | **Mô tả kiểm thử** | Kiểm tra hành vi UX/bảo mật thanh toán đăng ký (gói MONTHLY ($10.00) khởi tạo mới). |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite dev/preview build qua API Gateway (:8080) hoặc MSW/axios mock cô lập; localStorage sạch trước mỗi case; cookie HttpOnly refresh token bật withCredentials: true; viewport chuẩn 1280x800 (và 360x800 cho responsive). |
| 6 | **Các bước thực hiện** | 1. Mở /register với cấu hình planType=MONTHLY; amount=$10.00.<br>2. Thực hiện kịch bản kiểm thử: Điền nửa form -> F5 reload.<br>3. Kiểm tra DOM, network, console và storage. |
| 7 | **Dữ liệu để kiểm thử** | Điền nửa form -> F5 reload; planType=MONTHLY; amount=$10.00 |
| 8 | **Kết quả mong đợi** | Form reset về trạng thái mặc định YEARLY, không lưu nhầm dữ liệu thẻ nhạy cảm vào storage. Nhãn nút và tổng tiền phản ánh đúng gói MONTHLY $10.00 USD. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RegisterPage.jsx, AuthContext.jsx, api.js. |

### 113. UI-REGISTER-0113 — Chuyển tab trình duyệt hoặc reload giữa chừng khi chưa bấm Pay (gói YEARLY ($100.00) đi từ cổng khóa /recipes/502) [UI-REGISTER-0113]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 113 |
| 2 | **ID/Mã kiểm thử** | UI-REGISTER-0113 |
| 3 | **Tên kiểm thử** | Chuyển tab trình duyệt hoặc reload giữa chừng khi chưa bấm Pay (gói YEARLY ($100.00) đi từ cổng khóa /recipes/502) [UI-REGISTER-0113] |
| 4 | **Mô tả kiểm thử** | Kiểm tra hành vi UX/bảo mật thanh toán đăng ký (gói YEARLY ($100.00) đi từ cổng khóa /recipes/502). |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite dev/preview build qua API Gateway (:8080) hoặc MSW/axios mock cô lập; localStorage sạch trước mỗi case; cookie HttpOnly refresh token bật withCredentials: true; viewport chuẩn 1280x800 (và 360x800 cho responsive). |
| 6 | **Các bước thực hiện** | 1. Mở /register với cấu hình planType=YEARLY; state.from=/recipes/502.<br>2. Thực hiện kịch bản kiểm thử: Điền nửa form -> F5 reload.<br>3. Kiểm tra DOM, network, console và storage. |
| 7 | **Dữ liệu để kiểm thử** | Điền nửa form -> F5 reload; planType=YEARLY; state.from=/recipes/502 |
| 8 | **Kết quả mong đợi** | Form reset về trạng thái mặc định YEARLY, không lưu nhầm dữ liệu thẻ nhạy cảm vào storage. Bảo toàn ngữ cảnh returnLocation '/recipes/502' và mệnh giá YEARLY $100.00 USD. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RegisterPage.jsx, AuthContext.jsx, api.js. |

### 114. UI-REGISTER-0114 — Chuyển tab trình duyệt hoặc reload giữa chừng khi chưa bấm Pay (phục hồi sau một lần lỗi mạng/thẻ bị từ chối trước đó) [UI-REGISTER-0114]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 114 |
| 2 | **ID/Mã kiểm thử** | UI-REGISTER-0114 |
| 3 | **Tên kiểm thử** | Chuyển tab trình duyệt hoặc reload giữa chừng khi chưa bấm Pay (phục hồi sau một lần lỗi mạng/thẻ bị từ chối trước đó) [UI-REGISTER-0114] |
| 4 | **Mô tả kiểm thử** | Kiểm tra hành vi UX/bảo mật thanh toán đăng ký (phục hồi sau một lần lỗi mạng/thẻ bị từ chối trước đó). |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite dev/preview build qua API Gateway (:8080) hoặc MSW/axios mock cô lập; localStorage sạch trước mỗi case; cookie HttpOnly refresh token bật withCredentials: true; viewport chuẩn 1280x800 (và 360x800 cho responsive). |
| 6 | **Các bước thực hiện** | 1. Mở /register với cấu hình priorAttempt=failed -> secondAttempt.<br>2. Thực hiện kịch bản kiểm thử: Điền nửa form -> F5 reload.<br>3. Kiểm tra DOM, network, console và storage. |
| 7 | **Dữ liệu để kiểm thử** | Điền nửa form -> F5 reload; priorAttempt=failed -> secondAttempt |
| 8 | **Kết quả mong đợi** | Form reset về trạng thái mặc định YEARLY, không lưu nhầm dữ liệu thẻ nhạy cảm vào storage. Trạng thái lỗi của lần thử trước được dọn sạch, không kẹt state hay rò rỉ dữ liệu thẻ giữa hai lần submit. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RegisterPage.jsx, AuthContext.jsx, api.js. |

### 115. UI-REGISTER-0115 — Thanh toán thất bại (402 Payment Declined): giữ nguyên thông tin tài khoản để người dùng sửa thẻ (gói MONTHLY ($10.00) khởi tạo mới) [UI-REGISTER-0115]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 115 |
| 2 | **ID/Mã kiểm thử** | UI-REGISTER-0115 |
| 3 | **Tên kiểm thử** | Thanh toán thất bại (402 Payment Declined): giữ nguyên thông tin tài khoản để người dùng sửa thẻ (gói MONTHLY ($10.00) khởi tạo mới) [UI-REGISTER-0115] |
| 4 | **Mô tả kiểm thử** | Kiểm tra hành vi UX/bảo mật thanh toán đăng ký (gói MONTHLY ($10.00) khởi tạo mới). |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite dev/preview build qua API Gateway (:8080) hoặc MSW/axios mock cô lập; localStorage sạch trước mỗi case; cookie HttpOnly refresh token bật withCredentials: true; viewport chuẩn 1280x800 (và 360x800 cho responsive). |
| 6 | **Các bước thực hiện** | 1. Mở /register với cấu hình planType=MONTHLY; amount=$10.00.<br>2. Thực hiện kịch bản kiểm thử: POST /auth/register -> 402 {message:'Card declined by issuer'}.<br>3. Kiểm tra DOM, network, console và storage. |
| 7 | **Dữ liệu để kiểm thử** | POST /auth/register -> 402 {message:'Card declined by issuer'}; planType=MONTHLY; amount=$10.00 |
| 8 | **Kết quả mong đợi** | Hiển thị alert-danger 'Card declined by issuer'; KHÔNG lưu jamesthew_token; KHÔNG báo đăng ký thành công; người dùng sửa số thẻ và bấm lại được. Nhãn nút và tổng tiền phản ánh đúng gói MONTHLY $10.00 USD. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RegisterPage.jsx, AuthContext.jsx, api.js. |

### 116. UI-REGISTER-0116 — Thanh toán thất bại (402 Payment Declined): giữ nguyên thông tin tài khoản để người dùng sửa thẻ (gói YEARLY ($100.00) đi từ cổng khóa /recipes/502) [UI-REGISTER-0116]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 116 |
| 2 | **ID/Mã kiểm thử** | UI-REGISTER-0116 |
| 3 | **Tên kiểm thử** | Thanh toán thất bại (402 Payment Declined): giữ nguyên thông tin tài khoản để người dùng sửa thẻ (gói YEARLY ($100.00) đi từ cổng khóa /recipes/502) [UI-REGISTER-0116] |
| 4 | **Mô tả kiểm thử** | Kiểm tra hành vi UX/bảo mật thanh toán đăng ký (gói YEARLY ($100.00) đi từ cổng khóa /recipes/502). |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite dev/preview build qua API Gateway (:8080) hoặc MSW/axios mock cô lập; localStorage sạch trước mỗi case; cookie HttpOnly refresh token bật withCredentials: true; viewport chuẩn 1280x800 (và 360x800 cho responsive). |
| 6 | **Các bước thực hiện** | 1. Mở /register với cấu hình planType=YEARLY; state.from=/recipes/502.<br>2. Thực hiện kịch bản kiểm thử: POST /auth/register -> 402 {message:'Card declined by issuer'}.<br>3. Kiểm tra DOM, network, console và storage. |
| 7 | **Dữ liệu để kiểm thử** | POST /auth/register -> 402 {message:'Card declined by issuer'}; planType=YEARLY; state.from=/recipes/502 |
| 8 | **Kết quả mong đợi** | Hiển thị alert-danger 'Card declined by issuer'; KHÔNG lưu jamesthew_token; KHÔNG báo đăng ký thành công; người dùng sửa số thẻ và bấm lại được. Bảo toàn ngữ cảnh returnLocation '/recipes/502' và mệnh giá YEARLY $100.00 USD. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RegisterPage.jsx, AuthContext.jsx, api.js. |

### 117. UI-REGISTER-0117 — Thanh toán thất bại (402 Payment Declined): giữ nguyên thông tin tài khoản để người dùng sửa thẻ (phục hồi sau một lần lỗi mạng/thẻ bị từ chối trước đó) [UI-REGISTER-0117]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 117 |
| 2 | **ID/Mã kiểm thử** | UI-REGISTER-0117 |
| 3 | **Tên kiểm thử** | Thanh toán thất bại (402 Payment Declined): giữ nguyên thông tin tài khoản để người dùng sửa thẻ (phục hồi sau một lần lỗi mạng/thẻ bị từ chối trước đó) [UI-REGISTER-0117] |
| 4 | **Mô tả kiểm thử** | Kiểm tra hành vi UX/bảo mật thanh toán đăng ký (phục hồi sau một lần lỗi mạng/thẻ bị từ chối trước đó). |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite dev/preview build qua API Gateway (:8080) hoặc MSW/axios mock cô lập; localStorage sạch trước mỗi case; cookie HttpOnly refresh token bật withCredentials: true; viewport chuẩn 1280x800 (và 360x800 cho responsive). |
| 6 | **Các bước thực hiện** | 1. Mở /register với cấu hình priorAttempt=failed -> secondAttempt.<br>2. Thực hiện kịch bản kiểm thử: POST /auth/register -> 402 {message:'Card declined by issuer'}.<br>3. Kiểm tra DOM, network, console và storage. |
| 7 | **Dữ liệu để kiểm thử** | POST /auth/register -> 402 {message:'Card declined by issuer'}; priorAttempt=failed -> secondAttempt |
| 8 | **Kết quả mong đợi** | Hiển thị alert-danger 'Card declined by issuer'; KHÔNG lưu jamesthew_token; KHÔNG báo đăng ký thành công; người dùng sửa số thẻ và bấm lại được. Trạng thái lỗi của lần thử trước được dọn sạch, không kẹt state hay rò rỉ dữ liệu thẻ giữa hai lần submit. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RegisterPage.jsx, AuthContext.jsx, api.js. |

### 118. UI-REGISTER-0118 — Thanh toán timeout lần 1 rồi bấm thử lại lần 2 thành công (gói MONTHLY ($10.00) khởi tạo mới) [UI-REGISTER-0118]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 118 |
| 2 | **ID/Mã kiểm thử** | UI-REGISTER-0118 |
| 3 | **Tên kiểm thử** | Thanh toán timeout lần 1 rồi bấm thử lại lần 2 thành công (gói MONTHLY ($10.00) khởi tạo mới) [UI-REGISTER-0118] |
| 4 | **Mô tả kiểm thử** | Kiểm tra hành vi UX/bảo mật thanh toán đăng ký (gói MONTHLY ($10.00) khởi tạo mới). |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite dev/preview build qua API Gateway (:8080) hoặc MSW/axios mock cô lập; localStorage sạch trước mỗi case; cookie HttpOnly refresh token bật withCredentials: true; viewport chuẩn 1280x800 (và 360x800 cho responsive). |
| 6 | **Các bước thực hiện** | 1. Mở /register với cấu hình planType=MONTHLY; amount=$10.00.<br>2. Thực hiện kịch bản kiểm thử: Lần 1: timeout; Lần 2: 201 Created.<br>3. Kiểm tra DOM, network, console và storage. |
| 7 | **Dữ liệu để kiểm thử** | Lần 1: timeout; Lần 2: 201 Created; planType=MONTHLY; amount=$10.00 |
| 8 | **Kết quả mong đợi** | Lần 1 tắt spinner, hiện lỗi rõ ràng; lần 2 gửi lại thành công và kích hoạt session. Nhãn nút và tổng tiền phản ánh đúng gói MONTHLY $10.00 USD. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RegisterPage.jsx, AuthContext.jsx, api.js. |

### 119. UI-REGISTER-0119 — Thanh toán timeout lần 1 rồi bấm thử lại lần 2 thành công (gói YEARLY ($100.00) đi từ cổng khóa /recipes/502) [UI-REGISTER-0119]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 119 |
| 2 | **ID/Mã kiểm thử** | UI-REGISTER-0119 |
| 3 | **Tên kiểm thử** | Thanh toán timeout lần 1 rồi bấm thử lại lần 2 thành công (gói YEARLY ($100.00) đi từ cổng khóa /recipes/502) [UI-REGISTER-0119] |
| 4 | **Mô tả kiểm thử** | Kiểm tra hành vi UX/bảo mật thanh toán đăng ký (gói YEARLY ($100.00) đi từ cổng khóa /recipes/502). |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite dev/preview build qua API Gateway (:8080) hoặc MSW/axios mock cô lập; localStorage sạch trước mỗi case; cookie HttpOnly refresh token bật withCredentials: true; viewport chuẩn 1280x800 (và 360x800 cho responsive). |
| 6 | **Các bước thực hiện** | 1. Mở /register với cấu hình planType=YEARLY; state.from=/recipes/502.<br>2. Thực hiện kịch bản kiểm thử: Lần 1: timeout; Lần 2: 201 Created.<br>3. Kiểm tra DOM, network, console và storage. |
| 7 | **Dữ liệu để kiểm thử** | Lần 1: timeout; Lần 2: 201 Created; planType=YEARLY; state.from=/recipes/502 |
| 8 | **Kết quả mong đợi** | Lần 1 tắt spinner, hiện lỗi rõ ràng; lần 2 gửi lại thành công và kích hoạt session. Bảo toàn ngữ cảnh returnLocation '/recipes/502' và mệnh giá YEARLY $100.00 USD. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RegisterPage.jsx, AuthContext.jsx, api.js. |

### 120. UI-REGISTER-0120 — Thanh toán timeout lần 1 rồi bấm thử lại lần 2 thành công (phục hồi sau một lần lỗi mạng/thẻ bị từ chối trước đó) [UI-REGISTER-0120]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 120 |
| 2 | **ID/Mã kiểm thử** | UI-REGISTER-0120 |
| 3 | **Tên kiểm thử** | Thanh toán timeout lần 1 rồi bấm thử lại lần 2 thành công (phục hồi sau một lần lỗi mạng/thẻ bị từ chối trước đó) [UI-REGISTER-0120] |
| 4 | **Mô tả kiểm thử** | Kiểm tra hành vi UX/bảo mật thanh toán đăng ký (phục hồi sau một lần lỗi mạng/thẻ bị từ chối trước đó). |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite dev/preview build qua API Gateway (:8080) hoặc MSW/axios mock cô lập; localStorage sạch trước mỗi case; cookie HttpOnly refresh token bật withCredentials: true; viewport chuẩn 1280x800 (và 360x800 cho responsive). |
| 6 | **Các bước thực hiện** | 1. Mở /register với cấu hình priorAttempt=failed -> secondAttempt.<br>2. Thực hiện kịch bản kiểm thử: Lần 1: timeout; Lần 2: 201 Created.<br>3. Kiểm tra DOM, network, console và storage. |
| 7 | **Dữ liệu để kiểm thử** | Lần 1: timeout; Lần 2: 201 Created; priorAttempt=failed -> secondAttempt |
| 8 | **Kết quả mong đợi** | Lần 1 tắt spinner, hiện lỗi rõ ràng; lần 2 gửi lại thành công và kích hoạt session. Trạng thái lỗi của lần thử trước được dọn sạch, không kẹt state hay rò rỉ dữ liệu thẻ giữa hai lần submit. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RegisterPage.jsx, AuthContext.jsx, api.js. |

### 121. UI-REGISTER-0121 — Xử lý lỗi /register HTTP 400 (Username already taken.) — gói YEARLY ($100) lần gửi đầu [UI-REGISTER-0121]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 121 |
| 2 | **ID/Mã kiểm thử** | UI-REGISTER-0121 |
| 3 | **Tên kiểm thử** | Xử lý lỗi /register HTTP 400 (Username already taken.) — gói YEARLY ($100) lần gửi đầu [UI-REGISTER-0121] |
| 4 | **Mô tả kiểm thử** | Kiểm tra xử lý phản hồi lỗi từ POST /api/auth/register trong ngữ cảnh gói YEARLY ($100) lần gửi đầu. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite dev/preview build qua API Gateway (:8080) hoặc MSW/axios mock cô lập; localStorage sạch trước mỗi case; cookie HttpOnly refresh token bật withCredentials: true; viewport chuẩn 1280x800 (và 360x800 cho responsive). |
| 6 | **Các bước thực hiện** | 1. Mở /register (planType=YEARLY) và điền đầy đủ form.<br>2. Mock phản hồi lỗi HTTP 400 từ /api/auth/register.<br>3. Nhấn Complete Registration & Pay (và sửa thử lại nếu là kịch bản retry).<br>4. Kiểm tra alert role='alert', nút loading, location.state và localStorage. |
| 7 | **Dữ liệu để kiểm thử** | HTTP 400; message='Username already taken.'; planType=YEARLY |
| 8 | **Kết quả mong đợi** | Hiển thị lỗi trùng username; không gọi payment / không lưu token. localStorage không có jamesthew_token; Amount due giữ $100.00 USD và form cho phép sửa lại. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RegisterPage.jsx, AuthContext.jsx, api.js. |

### 122. UI-REGISTER-0122 — Xử lý lỗi /register HTTP 400 (Username already taken.) — gói MONTHLY ($10) lần gửi đầu [UI-REGISTER-0122]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 122 |
| 2 | **ID/Mã kiểm thử** | UI-REGISTER-0122 |
| 3 | **Tên kiểm thử** | Xử lý lỗi /register HTTP 400 (Username already taken.) — gói MONTHLY ($10) lần gửi đầu [UI-REGISTER-0122] |
| 4 | **Mô tả kiểm thử** | Kiểm tra xử lý phản hồi lỗi từ POST /api/auth/register trong ngữ cảnh gói MONTHLY ($10) lần gửi đầu. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite dev/preview build qua API Gateway (:8080) hoặc MSW/axios mock cô lập; localStorage sạch trước mỗi case; cookie HttpOnly refresh token bật withCredentials: true; viewport chuẩn 1280x800 (và 360x800 cho responsive). |
| 6 | **Các bước thực hiện** | 1. Mở /register (planType=MONTHLY) và điền đầy đủ form.<br>2. Mock phản hồi lỗi HTTP 400 từ /api/auth/register.<br>3. Nhấn Complete Registration & Pay (và sửa thử lại nếu là kịch bản retry).<br>4. Kiểm tra alert role='alert', nút loading, location.state và localStorage. |
| 7 | **Dữ liệu để kiểm thử** | HTTP 400; message='Username already taken.'; planType=MONTHLY |
| 8 | **Kết quả mong đợi** | Hiển thị lỗi trùng username; không gọi payment / không lưu token. localStorage không có jamesthew_token; Amount due giữ $10.00 USD và thẻ Monthly Pass vẫn giữ aria-pressed='true'. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RegisterPage.jsx, AuthContext.jsx, api.js. |

### 123. UI-REGISTER-0123 — Xử lý lỗi /register HTTP 400 (Username already taken.) — gặp lỗi rồi sửa dữ liệu hợp lệ và submit lại thành công (201) [UI-REGISTER-0123]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 123 |
| 2 | **ID/Mã kiểm thử** | UI-REGISTER-0123 |
| 3 | **Tên kiểm thử** | Xử lý lỗi /register HTTP 400 (Username already taken.) — gặp lỗi rồi sửa dữ liệu hợp lệ và submit lại thành công (201) [UI-REGISTER-0123] |
| 4 | **Mô tả kiểm thử** | Kiểm tra xử lý phản hồi lỗi từ POST /api/auth/register trong ngữ cảnh gặp lỗi rồi sửa dữ liệu hợp lệ và submit lại thành công (201). |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite dev/preview build qua API Gateway (:8080) hoặc MSW/axios mock cô lập; localStorage sạch trước mỗi case; cookie HttpOnly refresh token bật withCredentials: true; viewport chuẩn 1280x800 (và 360x800 cho responsive). |
| 6 | **Các bước thực hiện** | 1. Mở /register (attempt1=error -> fix input -> attempt2=201) và điền đầy đủ form.<br>2. Mock phản hồi lỗi HTTP 400 từ /api/auth/register.<br>3. Nhấn Complete Registration & Pay (và sửa thử lại nếu là kịch bản retry).<br>4. Kiểm tra alert role='alert', nút loading, location.state và localStorage. |
| 7 | **Dữ liệu để kiểm thử** | HTTP 400; message='Username already taken.'; attempt1=error -> fix input -> attempt2=201 |
| 8 | **Kết quả mong đợi** | Hiển thị lỗi trùng username; không gọi payment / không lưu token. Lần 1 chặn đăng nhập và báo lỗi đúng như trên; lần 2 xóa sạch alert-danger, nhận 201 Created, lưu jamesthew_token và điều hướng thành công. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RegisterPage.jsx, AuthContext.jsx, api.js. |

### 124. UI-REGISTER-0124 — Xử lý lỗi /register HTTP 400 (Username already taken.) — đi từ trang bài viết trả phí (state.from='/recipes/502') [UI-REGISTER-0124]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 124 |
| 2 | **ID/Mã kiểm thử** | UI-REGISTER-0124 |
| 3 | **Tên kiểm thử** | Xử lý lỗi /register HTTP 400 (Username already taken.) — đi từ trang bài viết trả phí (state.from='/recipes/502') [UI-REGISTER-0124] |
| 4 | **Mô tả kiểm thử** | Kiểm tra xử lý phản hồi lỗi từ POST /api/auth/register trong ngữ cảnh đi từ trang bài viết trả phí (state.from='/recipes/502'). |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite dev/preview build qua API Gateway (:8080) hoặc MSW/axios mock cô lập; localStorage sạch trước mỗi case; cookie HttpOnly refresh token bật withCredentials: true; viewport chuẩn 1280x800 (và 360x800 cho responsive). |
| 6 | **Các bước thực hiện** | 1. Mở /register (state.from=/recipes/502) và điền đầy đủ form.<br>2. Mock phản hồi lỗi HTTP 400 từ /api/auth/register.<br>3. Nhấn Complete Registration & Pay (và sửa thử lại nếu là kịch bản retry).<br>4. Kiểm tra alert role='alert', nút loading, location.state và localStorage. |
| 7 | **Dữ liệu để kiểm thử** | HTTP 400; message='Username already taken.'; state.from=/recipes/502 |
| 8 | **Kết quả mong đợi** | Hiển thị lỗi trùng username; không gọi payment / không lưu token. localStorage không có jamesthew_token; location.state.from='/recipes/502' không bị mất sau lần submit lỗi. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RegisterPage.jsx, AuthContext.jsx, api.js. |

### 125. UI-REGISTER-0125 — Xử lý lỗi /register HTTP 400 (Username already taken.) — trên khung nhìn hẹp Mobile 360x800 [UI-REGISTER-0125]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 125 |
| 2 | **ID/Mã kiểm thử** | UI-REGISTER-0125 |
| 3 | **Tên kiểm thử** | Xử lý lỗi /register HTTP 400 (Username already taken.) — trên khung nhìn hẹp Mobile 360x800 [UI-REGISTER-0125] |
| 4 | **Mô tả kiểm thử** | Kiểm tra xử lý phản hồi lỗi từ POST /api/auth/register trong ngữ cảnh trên khung nhìn hẹp Mobile 360x800. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite dev/preview build qua API Gateway (:8080) hoặc MSW/axios mock cô lập; localStorage sạch trước mỗi case; cookie HttpOnly refresh token bật withCredentials: true; viewport chuẩn 1280x800 (và 360x800 cho responsive). |
| 6 | **Các bước thực hiện** | 1. Mở /register (viewport=360x800) và điền đầy đủ form.<br>2. Mock phản hồi lỗi HTTP 400 từ /api/auth/register.<br>3. Nhấn Complete Registration & Pay (và sửa thử lại nếu là kịch bản retry).<br>4. Kiểm tra alert role='alert', nút loading, location.state và localStorage. |
| 7 | **Dữ liệu để kiểm thử** | HTTP 400; message='Username already taken.'; viewport=360x800 |
| 8 | **Kết quả mong đợi** | Hiển thị lỗi trùng username; không gọi payment / không lưu token. localStorage không có jamesthew_token; khung role='alert' hiển thị rõ không gây cuộn ngang hay che nút Pay. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RegisterPage.jsx, AuthContext.jsx, api.js. |

### 126. UI-REGISTER-0126 — Xử lý lỗi /register HTTP 400 (Invalid card number format.) — gói YEARLY ($100) lần gửi đầu [UI-REGISTER-0126]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 126 |
| 2 | **ID/Mã kiểm thử** | UI-REGISTER-0126 |
| 3 | **Tên kiểm thử** | Xử lý lỗi /register HTTP 400 (Invalid card number format.) — gói YEARLY ($100) lần gửi đầu [UI-REGISTER-0126] |
| 4 | **Mô tả kiểm thử** | Kiểm tra xử lý phản hồi lỗi từ POST /api/auth/register trong ngữ cảnh gói YEARLY ($100) lần gửi đầu. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite dev/preview build qua API Gateway (:8080) hoặc MSW/axios mock cô lập; localStorage sạch trước mỗi case; cookie HttpOnly refresh token bật withCredentials: true; viewport chuẩn 1280x800 (và 360x800 cho responsive). |
| 6 | **Các bước thực hiện** | 1. Mở /register (planType=YEARLY) và điền đầy đủ form.<br>2. Mock phản hồi lỗi HTTP 400 từ /api/auth/register.<br>3. Nhấn Complete Registration & Pay (và sửa thử lại nếu là kịch bản retry).<br>4. Kiểm tra alert role='alert', nút loading, location.state và localStorage. |
| 7 | **Dữ liệu để kiểm thử** | HTTP 400; message='Invalid card number format.'; planType=YEARLY |
| 8 | **Kết quả mong đợi** | Hiển thị lỗi định dạng thẻ; không đăng nhập. localStorage không có jamesthew_token; Amount due giữ $100.00 USD và form cho phép sửa lại. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RegisterPage.jsx, AuthContext.jsx, api.js. |

### 127. UI-REGISTER-0127 — Xử lý lỗi /register HTTP 400 (Invalid card number format.) — gói MONTHLY ($10) lần gửi đầu [UI-REGISTER-0127]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 127 |
| 2 | **ID/Mã kiểm thử** | UI-REGISTER-0127 |
| 3 | **Tên kiểm thử** | Xử lý lỗi /register HTTP 400 (Invalid card number format.) — gói MONTHLY ($10) lần gửi đầu [UI-REGISTER-0127] |
| 4 | **Mô tả kiểm thử** | Kiểm tra xử lý phản hồi lỗi từ POST /api/auth/register trong ngữ cảnh gói MONTHLY ($10) lần gửi đầu. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite dev/preview build qua API Gateway (:8080) hoặc MSW/axios mock cô lập; localStorage sạch trước mỗi case; cookie HttpOnly refresh token bật withCredentials: true; viewport chuẩn 1280x800 (và 360x800 cho responsive). |
| 6 | **Các bước thực hiện** | 1. Mở /register (planType=MONTHLY) và điền đầy đủ form.<br>2. Mock phản hồi lỗi HTTP 400 từ /api/auth/register.<br>3. Nhấn Complete Registration & Pay (và sửa thử lại nếu là kịch bản retry).<br>4. Kiểm tra alert role='alert', nút loading, location.state và localStorage. |
| 7 | **Dữ liệu để kiểm thử** | HTTP 400; message='Invalid card number format.'; planType=MONTHLY |
| 8 | **Kết quả mong đợi** | Hiển thị lỗi định dạng thẻ; không đăng nhập. localStorage không có jamesthew_token; Amount due giữ $10.00 USD và thẻ Monthly Pass vẫn giữ aria-pressed='true'. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RegisterPage.jsx, AuthContext.jsx, api.js. |

### 128. UI-REGISTER-0128 — Xử lý lỗi /register HTTP 400 (Invalid card number format.) — gặp lỗi rồi sửa dữ liệu hợp lệ và submit lại thành công (201) [UI-REGISTER-0128]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 128 |
| 2 | **ID/Mã kiểm thử** | UI-REGISTER-0128 |
| 3 | **Tên kiểm thử** | Xử lý lỗi /register HTTP 400 (Invalid card number format.) — gặp lỗi rồi sửa dữ liệu hợp lệ và submit lại thành công (201) [UI-REGISTER-0128] |
| 4 | **Mô tả kiểm thử** | Kiểm tra xử lý phản hồi lỗi từ POST /api/auth/register trong ngữ cảnh gặp lỗi rồi sửa dữ liệu hợp lệ và submit lại thành công (201). |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite dev/preview build qua API Gateway (:8080) hoặc MSW/axios mock cô lập; localStorage sạch trước mỗi case; cookie HttpOnly refresh token bật withCredentials: true; viewport chuẩn 1280x800 (và 360x800 cho responsive). |
| 6 | **Các bước thực hiện** | 1. Mở /register (attempt1=error -> fix input -> attempt2=201) và điền đầy đủ form.<br>2. Mock phản hồi lỗi HTTP 400 từ /api/auth/register.<br>3. Nhấn Complete Registration & Pay (và sửa thử lại nếu là kịch bản retry).<br>4. Kiểm tra alert role='alert', nút loading, location.state và localStorage. |
| 7 | **Dữ liệu để kiểm thử** | HTTP 400; message='Invalid card number format.'; attempt1=error -> fix input -> attempt2=201 |
| 8 | **Kết quả mong đợi** | Hiển thị lỗi định dạng thẻ; không đăng nhập. Lần 1 chặn đăng nhập và báo lỗi đúng như trên; lần 2 xóa sạch alert-danger, nhận 201 Created, lưu jamesthew_token và điều hướng thành công. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RegisterPage.jsx, AuthContext.jsx, api.js. |

### 129. UI-REGISTER-0129 — Xử lý lỗi /register HTTP 400 (Invalid card number format.) — đi từ trang bài viết trả phí (state.from='/recipes/502') [UI-REGISTER-0129]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 129 |
| 2 | **ID/Mã kiểm thử** | UI-REGISTER-0129 |
| 3 | **Tên kiểm thử** | Xử lý lỗi /register HTTP 400 (Invalid card number format.) — đi từ trang bài viết trả phí (state.from='/recipes/502') [UI-REGISTER-0129] |
| 4 | **Mô tả kiểm thử** | Kiểm tra xử lý phản hồi lỗi từ POST /api/auth/register trong ngữ cảnh đi từ trang bài viết trả phí (state.from='/recipes/502'). |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite dev/preview build qua API Gateway (:8080) hoặc MSW/axios mock cô lập; localStorage sạch trước mỗi case; cookie HttpOnly refresh token bật withCredentials: true; viewport chuẩn 1280x800 (và 360x800 cho responsive). |
| 6 | **Các bước thực hiện** | 1. Mở /register (state.from=/recipes/502) và điền đầy đủ form.<br>2. Mock phản hồi lỗi HTTP 400 từ /api/auth/register.<br>3. Nhấn Complete Registration & Pay (và sửa thử lại nếu là kịch bản retry).<br>4. Kiểm tra alert role='alert', nút loading, location.state và localStorage. |
| 7 | **Dữ liệu để kiểm thử** | HTTP 400; message='Invalid card number format.'; state.from=/recipes/502 |
| 8 | **Kết quả mong đợi** | Hiển thị lỗi định dạng thẻ; không đăng nhập. localStorage không có jamesthew_token; location.state.from='/recipes/502' không bị mất sau lần submit lỗi. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RegisterPage.jsx, AuthContext.jsx, api.js. |

### 130. UI-REGISTER-0130 — Xử lý lỗi /register HTTP 400 (Invalid card number format.) — trên khung nhìn hẹp Mobile 360x800 [UI-REGISTER-0130]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 130 |
| 2 | **ID/Mã kiểm thử** | UI-REGISTER-0130 |
| 3 | **Tên kiểm thử** | Xử lý lỗi /register HTTP 400 (Invalid card number format.) — trên khung nhìn hẹp Mobile 360x800 [UI-REGISTER-0130] |
| 4 | **Mô tả kiểm thử** | Kiểm tra xử lý phản hồi lỗi từ POST /api/auth/register trong ngữ cảnh trên khung nhìn hẹp Mobile 360x800. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite dev/preview build qua API Gateway (:8080) hoặc MSW/axios mock cô lập; localStorage sạch trước mỗi case; cookie HttpOnly refresh token bật withCredentials: true; viewport chuẩn 1280x800 (và 360x800 cho responsive). |
| 6 | **Các bước thực hiện** | 1. Mở /register (viewport=360x800) và điền đầy đủ form.<br>2. Mock phản hồi lỗi HTTP 400 từ /api/auth/register.<br>3. Nhấn Complete Registration & Pay (và sửa thử lại nếu là kịch bản retry).<br>4. Kiểm tra alert role='alert', nút loading, location.state và localStorage. |
| 7 | **Dữ liệu để kiểm thử** | HTTP 400; message='Invalid card number format.'; viewport=360x800 |
| 8 | **Kết quả mong đợi** | Hiển thị lỗi định dạng thẻ; không đăng nhập. localStorage không có jamesthew_token; khung role='alert' hiển thị rõ không gây cuộn ngang hay che nút Pay. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RegisterPage.jsx, AuthContext.jsx, api.js. |

### 131. UI-REGISTER-0131 — Xử lý lỗi /register HTTP 400 (Card has expired.) — gói YEARLY ($100) lần gửi đầu [UI-REGISTER-0131]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 131 |
| 2 | **ID/Mã kiểm thử** | UI-REGISTER-0131 |
| 3 | **Tên kiểm thử** | Xử lý lỗi /register HTTP 400 (Card has expired.) — gói YEARLY ($100) lần gửi đầu [UI-REGISTER-0131] |
| 4 | **Mô tả kiểm thử** | Kiểm tra xử lý phản hồi lỗi từ POST /api/auth/register trong ngữ cảnh gói YEARLY ($100) lần gửi đầu. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite dev/preview build qua API Gateway (:8080) hoặc MSW/axios mock cô lập; localStorage sạch trước mỗi case; cookie HttpOnly refresh token bật withCredentials: true; viewport chuẩn 1280x800 (và 360x800 cho responsive). |
| 6 | **Các bước thực hiện** | 1. Mở /register (planType=YEARLY) và điền đầy đủ form.<br>2. Mock phản hồi lỗi HTTP 400 từ /api/auth/register.<br>3. Nhấn Complete Registration & Pay (và sửa thử lại nếu là kịch bản retry).<br>4. Kiểm tra alert role='alert', nút loading, location.state và localStorage. |
| 7 | **Dữ liệu để kiểm thử** | HTTP 400; message='Card has expired.'; planType=YEARLY |
| 8 | **Kết quả mong đợi** | Hiển thị lỗi thẻ hết hạn; không đăng nhập. localStorage không có jamesthew_token; Amount due giữ $100.00 USD và form cho phép sửa lại. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RegisterPage.jsx, AuthContext.jsx, api.js. |

### 132. UI-REGISTER-0132 — Xử lý lỗi /register HTTP 400 (Card has expired.) — gói MONTHLY ($10) lần gửi đầu [UI-REGISTER-0132]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 132 |
| 2 | **ID/Mã kiểm thử** | UI-REGISTER-0132 |
| 3 | **Tên kiểm thử** | Xử lý lỗi /register HTTP 400 (Card has expired.) — gói MONTHLY ($10) lần gửi đầu [UI-REGISTER-0132] |
| 4 | **Mô tả kiểm thử** | Kiểm tra xử lý phản hồi lỗi từ POST /api/auth/register trong ngữ cảnh gói MONTHLY ($10) lần gửi đầu. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite dev/preview build qua API Gateway (:8080) hoặc MSW/axios mock cô lập; localStorage sạch trước mỗi case; cookie HttpOnly refresh token bật withCredentials: true; viewport chuẩn 1280x800 (và 360x800 cho responsive). |
| 6 | **Các bước thực hiện** | 1. Mở /register (planType=MONTHLY) và điền đầy đủ form.<br>2. Mock phản hồi lỗi HTTP 400 từ /api/auth/register.<br>3. Nhấn Complete Registration & Pay (và sửa thử lại nếu là kịch bản retry).<br>4. Kiểm tra alert role='alert', nút loading, location.state và localStorage. |
| 7 | **Dữ liệu để kiểm thử** | HTTP 400; message='Card has expired.'; planType=MONTHLY |
| 8 | **Kết quả mong đợi** | Hiển thị lỗi thẻ hết hạn; không đăng nhập. localStorage không có jamesthew_token; Amount due giữ $10.00 USD và thẻ Monthly Pass vẫn giữ aria-pressed='true'. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RegisterPage.jsx, AuthContext.jsx, api.js. |

### 133. UI-REGISTER-0133 — Xử lý lỗi /register HTTP 400 (Card has expired.) — gặp lỗi rồi sửa dữ liệu hợp lệ và submit lại thành công (201) [UI-REGISTER-0133]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 133 |
| 2 | **ID/Mã kiểm thử** | UI-REGISTER-0133 |
| 3 | **Tên kiểm thử** | Xử lý lỗi /register HTTP 400 (Card has expired.) — gặp lỗi rồi sửa dữ liệu hợp lệ và submit lại thành công (201) [UI-REGISTER-0133] |
| 4 | **Mô tả kiểm thử** | Kiểm tra xử lý phản hồi lỗi từ POST /api/auth/register trong ngữ cảnh gặp lỗi rồi sửa dữ liệu hợp lệ và submit lại thành công (201). |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite dev/preview build qua API Gateway (:8080) hoặc MSW/axios mock cô lập; localStorage sạch trước mỗi case; cookie HttpOnly refresh token bật withCredentials: true; viewport chuẩn 1280x800 (và 360x800 cho responsive). |
| 6 | **Các bước thực hiện** | 1. Mở /register (attempt1=error -> fix input -> attempt2=201) và điền đầy đủ form.<br>2. Mock phản hồi lỗi HTTP 400 từ /api/auth/register.<br>3. Nhấn Complete Registration & Pay (và sửa thử lại nếu là kịch bản retry).<br>4. Kiểm tra alert role='alert', nút loading, location.state và localStorage. |
| 7 | **Dữ liệu để kiểm thử** | HTTP 400; message='Card has expired.'; attempt1=error -> fix input -> attempt2=201 |
| 8 | **Kết quả mong đợi** | Hiển thị lỗi thẻ hết hạn; không đăng nhập. Lần 1 chặn đăng nhập và báo lỗi đúng như trên; lần 2 xóa sạch alert-danger, nhận 201 Created, lưu jamesthew_token và điều hướng thành công. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RegisterPage.jsx, AuthContext.jsx, api.js. |

### 134. UI-REGISTER-0134 — Xử lý lỗi /register HTTP 400 (Card has expired.) — đi từ trang bài viết trả phí (state.from='/recipes/502') [UI-REGISTER-0134]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 134 |
| 2 | **ID/Mã kiểm thử** | UI-REGISTER-0134 |
| 3 | **Tên kiểm thử** | Xử lý lỗi /register HTTP 400 (Card has expired.) — đi từ trang bài viết trả phí (state.from='/recipes/502') [UI-REGISTER-0134] |
| 4 | **Mô tả kiểm thử** | Kiểm tra xử lý phản hồi lỗi từ POST /api/auth/register trong ngữ cảnh đi từ trang bài viết trả phí (state.from='/recipes/502'). |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite dev/preview build qua API Gateway (:8080) hoặc MSW/axios mock cô lập; localStorage sạch trước mỗi case; cookie HttpOnly refresh token bật withCredentials: true; viewport chuẩn 1280x800 (và 360x800 cho responsive). |
| 6 | **Các bước thực hiện** | 1. Mở /register (state.from=/recipes/502) và điền đầy đủ form.<br>2. Mock phản hồi lỗi HTTP 400 từ /api/auth/register.<br>3. Nhấn Complete Registration & Pay (và sửa thử lại nếu là kịch bản retry).<br>4. Kiểm tra alert role='alert', nút loading, location.state và localStorage. |
| 7 | **Dữ liệu để kiểm thử** | HTTP 400; message='Card has expired.'; state.from=/recipes/502 |
| 8 | **Kết quả mong đợi** | Hiển thị lỗi thẻ hết hạn; không đăng nhập. localStorage không có jamesthew_token; location.state.from='/recipes/502' không bị mất sau lần submit lỗi. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RegisterPage.jsx, AuthContext.jsx, api.js. |

### 135. UI-REGISTER-0135 — Xử lý lỗi /register HTTP 400 (Card has expired.) — trên khung nhìn hẹp Mobile 360x800 [UI-REGISTER-0135]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 135 |
| 2 | **ID/Mã kiểm thử** | UI-REGISTER-0135 |
| 3 | **Tên kiểm thử** | Xử lý lỗi /register HTTP 400 (Card has expired.) — trên khung nhìn hẹp Mobile 360x800 [UI-REGISTER-0135] |
| 4 | **Mô tả kiểm thử** | Kiểm tra xử lý phản hồi lỗi từ POST /api/auth/register trong ngữ cảnh trên khung nhìn hẹp Mobile 360x800. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite dev/preview build qua API Gateway (:8080) hoặc MSW/axios mock cô lập; localStorage sạch trước mỗi case; cookie HttpOnly refresh token bật withCredentials: true; viewport chuẩn 1280x800 (và 360x800 cho responsive). |
| 6 | **Các bước thực hiện** | 1. Mở /register (viewport=360x800) và điền đầy đủ form.<br>2. Mock phản hồi lỗi HTTP 400 từ /api/auth/register.<br>3. Nhấn Complete Registration & Pay (và sửa thử lại nếu là kịch bản retry).<br>4. Kiểm tra alert role='alert', nút loading, location.state và localStorage. |
| 7 | **Dữ liệu để kiểm thử** | HTTP 400; message='Card has expired.'; viewport=360x800 |
| 8 | **Kết quả mong đợi** | Hiển thị lỗi thẻ hết hạn; không đăng nhập. localStorage không có jamesthew_token; khung role='alert' hiển thị rõ không gây cuộn ngang hay che nút Pay. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RegisterPage.jsx, AuthContext.jsx, api.js. |

### 136. UI-REGISTER-0136 — Xử lý lỗi /register HTTP 400 (Unsupported subscription plan.) — gói YEARLY ($100) lần gửi đầu [UI-REGISTER-0136]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 136 |
| 2 | **ID/Mã kiểm thử** | UI-REGISTER-0136 |
| 3 | **Tên kiểm thử** | Xử lý lỗi /register HTTP 400 (Unsupported subscription plan.) — gói YEARLY ($100) lần gửi đầu [UI-REGISTER-0136] |
| 4 | **Mô tả kiểm thử** | Kiểm tra xử lý phản hồi lỗi từ POST /api/auth/register trong ngữ cảnh gói YEARLY ($100) lần gửi đầu. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite dev/preview build qua API Gateway (:8080) hoặc MSW/axios mock cô lập; localStorage sạch trước mỗi case; cookie HttpOnly refresh token bật withCredentials: true; viewport chuẩn 1280x800 (và 360x800 cho responsive). |
| 6 | **Các bước thực hiện** | 1. Mở /register (planType=YEARLY) và điền đầy đủ form.<br>2. Mock phản hồi lỗi HTTP 400 từ /api/auth/register.<br>3. Nhấn Complete Registration & Pay (và sửa thử lại nếu là kịch bản retry).<br>4. Kiểm tra alert role='alert', nút loading, location.state và localStorage. |
| 7 | **Dữ liệu để kiểm thử** | HTTP 400; message='Unsupported subscription plan.'; planType=YEARLY |
| 8 | **Kết quả mong đợi** | Hiển thị lỗi gói đăng ký không hợp lệ. localStorage không có jamesthew_token; Amount due giữ $100.00 USD và form cho phép sửa lại. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RegisterPage.jsx, AuthContext.jsx, api.js. |

### 137. UI-REGISTER-0137 — Xử lý lỗi /register HTTP 400 (Unsupported subscription plan.) — gói MONTHLY ($10) lần gửi đầu [UI-REGISTER-0137]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 137 |
| 2 | **ID/Mã kiểm thử** | UI-REGISTER-0137 |
| 3 | **Tên kiểm thử** | Xử lý lỗi /register HTTP 400 (Unsupported subscription plan.) — gói MONTHLY ($10) lần gửi đầu [UI-REGISTER-0137] |
| 4 | **Mô tả kiểm thử** | Kiểm tra xử lý phản hồi lỗi từ POST /api/auth/register trong ngữ cảnh gói MONTHLY ($10) lần gửi đầu. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite dev/preview build qua API Gateway (:8080) hoặc MSW/axios mock cô lập; localStorage sạch trước mỗi case; cookie HttpOnly refresh token bật withCredentials: true; viewport chuẩn 1280x800 (và 360x800 cho responsive). |
| 6 | **Các bước thực hiện** | 1. Mở /register (planType=MONTHLY) và điền đầy đủ form.<br>2. Mock phản hồi lỗi HTTP 400 từ /api/auth/register.<br>3. Nhấn Complete Registration & Pay (và sửa thử lại nếu là kịch bản retry).<br>4. Kiểm tra alert role='alert', nút loading, location.state và localStorage. |
| 7 | **Dữ liệu để kiểm thử** | HTTP 400; message='Unsupported subscription plan.'; planType=MONTHLY |
| 8 | **Kết quả mong đợi** | Hiển thị lỗi gói đăng ký không hợp lệ. localStorage không có jamesthew_token; Amount due giữ $10.00 USD và thẻ Monthly Pass vẫn giữ aria-pressed='true'. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RegisterPage.jsx, AuthContext.jsx, api.js. |

### 138. UI-REGISTER-0138 — Xử lý lỗi /register HTTP 400 (Unsupported subscription plan.) — gặp lỗi rồi sửa dữ liệu hợp lệ và submit lại thành công (201) [UI-REGISTER-0138]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 138 |
| 2 | **ID/Mã kiểm thử** | UI-REGISTER-0138 |
| 3 | **Tên kiểm thử** | Xử lý lỗi /register HTTP 400 (Unsupported subscription plan.) — gặp lỗi rồi sửa dữ liệu hợp lệ và submit lại thành công (201) [UI-REGISTER-0138] |
| 4 | **Mô tả kiểm thử** | Kiểm tra xử lý phản hồi lỗi từ POST /api/auth/register trong ngữ cảnh gặp lỗi rồi sửa dữ liệu hợp lệ và submit lại thành công (201). |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite dev/preview build qua API Gateway (:8080) hoặc MSW/axios mock cô lập; localStorage sạch trước mỗi case; cookie HttpOnly refresh token bật withCredentials: true; viewport chuẩn 1280x800 (và 360x800 cho responsive). |
| 6 | **Các bước thực hiện** | 1. Mở /register (attempt1=error -> fix input -> attempt2=201) và điền đầy đủ form.<br>2. Mock phản hồi lỗi HTTP 400 từ /api/auth/register.<br>3. Nhấn Complete Registration & Pay (và sửa thử lại nếu là kịch bản retry).<br>4. Kiểm tra alert role='alert', nút loading, location.state và localStorage. |
| 7 | **Dữ liệu để kiểm thử** | HTTP 400; message='Unsupported subscription plan.'; attempt1=error -> fix input -> attempt2=201 |
| 8 | **Kết quả mong đợi** | Hiển thị lỗi gói đăng ký không hợp lệ. Lần 1 chặn đăng nhập và báo lỗi đúng như trên; lần 2 xóa sạch alert-danger, nhận 201 Created, lưu jamesthew_token và điều hướng thành công. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RegisterPage.jsx, AuthContext.jsx, api.js. |

### 139. UI-REGISTER-0139 — Xử lý lỗi /register HTTP 400 (Unsupported subscription plan.) — đi từ trang bài viết trả phí (state.from='/recipes/502') [UI-REGISTER-0139]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 139 |
| 2 | **ID/Mã kiểm thử** | UI-REGISTER-0139 |
| 3 | **Tên kiểm thử** | Xử lý lỗi /register HTTP 400 (Unsupported subscription plan.) — đi từ trang bài viết trả phí (state.from='/recipes/502') [UI-REGISTER-0139] |
| 4 | **Mô tả kiểm thử** | Kiểm tra xử lý phản hồi lỗi từ POST /api/auth/register trong ngữ cảnh đi từ trang bài viết trả phí (state.from='/recipes/502'). |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite dev/preview build qua API Gateway (:8080) hoặc MSW/axios mock cô lập; localStorage sạch trước mỗi case; cookie HttpOnly refresh token bật withCredentials: true; viewport chuẩn 1280x800 (và 360x800 cho responsive). |
| 6 | **Các bước thực hiện** | 1. Mở /register (state.from=/recipes/502) và điền đầy đủ form.<br>2. Mock phản hồi lỗi HTTP 400 từ /api/auth/register.<br>3. Nhấn Complete Registration & Pay (và sửa thử lại nếu là kịch bản retry).<br>4. Kiểm tra alert role='alert', nút loading, location.state và localStorage. |
| 7 | **Dữ liệu để kiểm thử** | HTTP 400; message='Unsupported subscription plan.'; state.from=/recipes/502 |
| 8 | **Kết quả mong đợi** | Hiển thị lỗi gói đăng ký không hợp lệ. localStorage không có jamesthew_token; location.state.from='/recipes/502' không bị mất sau lần submit lỗi. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RegisterPage.jsx, AuthContext.jsx, api.js. |

### 140. UI-REGISTER-0140 — Xử lý lỗi /register HTTP 400 (Unsupported subscription plan.) — trên khung nhìn hẹp Mobile 360x800 [UI-REGISTER-0140]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 140 |
| 2 | **ID/Mã kiểm thử** | UI-REGISTER-0140 |
| 3 | **Tên kiểm thử** | Xử lý lỗi /register HTTP 400 (Unsupported subscription plan.) — trên khung nhìn hẹp Mobile 360x800 [UI-REGISTER-0140] |
| 4 | **Mô tả kiểm thử** | Kiểm tra xử lý phản hồi lỗi từ POST /api/auth/register trong ngữ cảnh trên khung nhìn hẹp Mobile 360x800. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite dev/preview build qua API Gateway (:8080) hoặc MSW/axios mock cô lập; localStorage sạch trước mỗi case; cookie HttpOnly refresh token bật withCredentials: true; viewport chuẩn 1280x800 (và 360x800 cho responsive). |
| 6 | **Các bước thực hiện** | 1. Mở /register (viewport=360x800) và điền đầy đủ form.<br>2. Mock phản hồi lỗi HTTP 400 từ /api/auth/register.<br>3. Nhấn Complete Registration & Pay (và sửa thử lại nếu là kịch bản retry).<br>4. Kiểm tra alert role='alert', nút loading, location.state và localStorage. |
| 7 | **Dữ liệu để kiểm thử** | HTTP 400; message='Unsupported subscription plan.'; viewport=360x800 |
| 8 | **Kết quả mong đợi** | Hiển thị lỗi gói đăng ký không hợp lệ. localStorage không có jamesthew_token; khung role='alert' hiển thị rõ không gây cuộn ngang hay che nút Pay. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RegisterPage.jsx, AuthContext.jsx, api.js. |

### 141. UI-REGISTER-0141 — Xử lý lỗi /register HTTP 402 (Payment declined: insufficient funds.) — gói YEARLY ($100) lần gửi đầu [UI-REGISTER-0141]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 141 |
| 2 | **ID/Mã kiểm thử** | UI-REGISTER-0141 |
| 3 | **Tên kiểm thử** | Xử lý lỗi /register HTTP 402 (Payment declined: insufficient funds.) — gói YEARLY ($100) lần gửi đầu [UI-REGISTER-0141] |
| 4 | **Mô tả kiểm thử** | Kiểm tra xử lý phản hồi lỗi từ POST /api/auth/register trong ngữ cảnh gói YEARLY ($100) lần gửi đầu. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite dev/preview build qua API Gateway (:8080) hoặc MSW/axios mock cô lập; localStorage sạch trước mỗi case; cookie HttpOnly refresh token bật withCredentials: true; viewport chuẩn 1280x800 (và 360x800 cho responsive). |
| 6 | **Các bước thực hiện** | 1. Mở /register (planType=YEARLY) và điền đầy đủ form.<br>2. Mock phản hồi lỗi HTTP 402 từ /api/auth/register.<br>3. Nhấn Complete Registration & Pay (và sửa thử lại nếu là kịch bản retry).<br>4. Kiểm tra alert role='alert', nút loading, location.state và localStorage. |
| 7 | **Dữ liệu để kiểm thử** | HTTP 402; message='Payment declined: insufficient funds.'; planType=YEARLY |
| 8 | **Kết quả mong đợi** | Hiển thị lỗi thanh toán bị từ chối; không báo đăng ký thành công. localStorage không có jamesthew_token; Amount due giữ $100.00 USD và form cho phép sửa lại. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RegisterPage.jsx, AuthContext.jsx, api.js. |

### 142. UI-REGISTER-0142 — Xử lý lỗi /register HTTP 402 (Payment declined: insufficient funds.) — gói MONTHLY ($10) lần gửi đầu [UI-REGISTER-0142]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 142 |
| 2 | **ID/Mã kiểm thử** | UI-REGISTER-0142 |
| 3 | **Tên kiểm thử** | Xử lý lỗi /register HTTP 402 (Payment declined: insufficient funds.) — gói MONTHLY ($10) lần gửi đầu [UI-REGISTER-0142] |
| 4 | **Mô tả kiểm thử** | Kiểm tra xử lý phản hồi lỗi từ POST /api/auth/register trong ngữ cảnh gói MONTHLY ($10) lần gửi đầu. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite dev/preview build qua API Gateway (:8080) hoặc MSW/axios mock cô lập; localStorage sạch trước mỗi case; cookie HttpOnly refresh token bật withCredentials: true; viewport chuẩn 1280x800 (và 360x800 cho responsive). |
| 6 | **Các bước thực hiện** | 1. Mở /register (planType=MONTHLY) và điền đầy đủ form.<br>2. Mock phản hồi lỗi HTTP 402 từ /api/auth/register.<br>3. Nhấn Complete Registration & Pay (và sửa thử lại nếu là kịch bản retry).<br>4. Kiểm tra alert role='alert', nút loading, location.state và localStorage. |
| 7 | **Dữ liệu để kiểm thử** | HTTP 402; message='Payment declined: insufficient funds.'; planType=MONTHLY |
| 8 | **Kết quả mong đợi** | Hiển thị lỗi thanh toán bị từ chối; không báo đăng ký thành công. localStorage không có jamesthew_token; Amount due giữ $10.00 USD và thẻ Monthly Pass vẫn giữ aria-pressed='true'. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RegisterPage.jsx, AuthContext.jsx, api.js. |

### 143. UI-REGISTER-0143 — Xử lý lỗi /register HTTP 402 (Payment declined: insufficient funds.) — gặp lỗi rồi sửa dữ liệu hợp lệ và submit lại thành công (201) [UI-REGISTER-0143]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 143 |
| 2 | **ID/Mã kiểm thử** | UI-REGISTER-0143 |
| 3 | **Tên kiểm thử** | Xử lý lỗi /register HTTP 402 (Payment declined: insufficient funds.) — gặp lỗi rồi sửa dữ liệu hợp lệ và submit lại thành công (201) [UI-REGISTER-0143] |
| 4 | **Mô tả kiểm thử** | Kiểm tra xử lý phản hồi lỗi từ POST /api/auth/register trong ngữ cảnh gặp lỗi rồi sửa dữ liệu hợp lệ và submit lại thành công (201). |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite dev/preview build qua API Gateway (:8080) hoặc MSW/axios mock cô lập; localStorage sạch trước mỗi case; cookie HttpOnly refresh token bật withCredentials: true; viewport chuẩn 1280x800 (và 360x800 cho responsive). |
| 6 | **Các bước thực hiện** | 1. Mở /register (attempt1=error -> fix input -> attempt2=201) và điền đầy đủ form.<br>2. Mock phản hồi lỗi HTTP 402 từ /api/auth/register.<br>3. Nhấn Complete Registration & Pay (và sửa thử lại nếu là kịch bản retry).<br>4. Kiểm tra alert role='alert', nút loading, location.state và localStorage. |
| 7 | **Dữ liệu để kiểm thử** | HTTP 402; message='Payment declined: insufficient funds.'; attempt1=error -> fix input -> attempt2=201 |
| 8 | **Kết quả mong đợi** | Hiển thị lỗi thanh toán bị từ chối; không báo đăng ký thành công. Lần 1 chặn đăng nhập và báo lỗi đúng như trên; lần 2 xóa sạch alert-danger, nhận 201 Created, lưu jamesthew_token và điều hướng thành công. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RegisterPage.jsx, AuthContext.jsx, api.js. |

### 144. UI-REGISTER-0144 — Xử lý lỗi /register HTTP 402 (Payment declined: insufficient funds.) — đi từ trang bài viết trả phí (state.from='/recipes/502') [UI-REGISTER-0144]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 144 |
| 2 | **ID/Mã kiểm thử** | UI-REGISTER-0144 |
| 3 | **Tên kiểm thử** | Xử lý lỗi /register HTTP 402 (Payment declined: insufficient funds.) — đi từ trang bài viết trả phí (state.from='/recipes/502') [UI-REGISTER-0144] |
| 4 | **Mô tả kiểm thử** | Kiểm tra xử lý phản hồi lỗi từ POST /api/auth/register trong ngữ cảnh đi từ trang bài viết trả phí (state.from='/recipes/502'). |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite dev/preview build qua API Gateway (:8080) hoặc MSW/axios mock cô lập; localStorage sạch trước mỗi case; cookie HttpOnly refresh token bật withCredentials: true; viewport chuẩn 1280x800 (và 360x800 cho responsive). |
| 6 | **Các bước thực hiện** | 1. Mở /register (state.from=/recipes/502) và điền đầy đủ form.<br>2. Mock phản hồi lỗi HTTP 402 từ /api/auth/register.<br>3. Nhấn Complete Registration & Pay (và sửa thử lại nếu là kịch bản retry).<br>4. Kiểm tra alert role='alert', nút loading, location.state và localStorage. |
| 7 | **Dữ liệu để kiểm thử** | HTTP 402; message='Payment declined: insufficient funds.'; state.from=/recipes/502 |
| 8 | **Kết quả mong đợi** | Hiển thị lỗi thanh toán bị từ chối; không báo đăng ký thành công. localStorage không có jamesthew_token; location.state.from='/recipes/502' không bị mất sau lần submit lỗi. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RegisterPage.jsx, AuthContext.jsx, api.js. |

### 145. UI-REGISTER-0145 — Xử lý lỗi /register HTTP 402 (Payment declined: insufficient funds.) — trên khung nhìn hẹp Mobile 360x800 [UI-REGISTER-0145]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 145 |
| 2 | **ID/Mã kiểm thử** | UI-REGISTER-0145 |
| 3 | **Tên kiểm thử** | Xử lý lỗi /register HTTP 402 (Payment declined: insufficient funds.) — trên khung nhìn hẹp Mobile 360x800 [UI-REGISTER-0145] |
| 4 | **Mô tả kiểm thử** | Kiểm tra xử lý phản hồi lỗi từ POST /api/auth/register trong ngữ cảnh trên khung nhìn hẹp Mobile 360x800. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite dev/preview build qua API Gateway (:8080) hoặc MSW/axios mock cô lập; localStorage sạch trước mỗi case; cookie HttpOnly refresh token bật withCredentials: true; viewport chuẩn 1280x800 (và 360x800 cho responsive). |
| 6 | **Các bước thực hiện** | 1. Mở /register (viewport=360x800) và điền đầy đủ form.<br>2. Mock phản hồi lỗi HTTP 402 từ /api/auth/register.<br>3. Nhấn Complete Registration & Pay (và sửa thử lại nếu là kịch bản retry).<br>4. Kiểm tra alert role='alert', nút loading, location.state và localStorage. |
| 7 | **Dữ liệu để kiểm thử** | HTTP 402; message='Payment declined: insufficient funds.'; viewport=360x800 |
| 8 | **Kết quả mong đợi** | Hiển thị lỗi thanh toán bị từ chối; không báo đăng ký thành công. localStorage không có jamesthew_token; khung role='alert' hiển thị rõ không gây cuộn ngang hay che nút Pay. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RegisterPage.jsx, AuthContext.jsx, api.js. |

### 146. UI-REGISTER-0146 — Xử lý lỗi /register HTTP 409 (Email already registered.) — gói YEARLY ($100) lần gửi đầu [UI-REGISTER-0146]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 146 |
| 2 | **ID/Mã kiểm thử** | UI-REGISTER-0146 |
| 3 | **Tên kiểm thử** | Xử lý lỗi /register HTTP 409 (Email already registered.) — gói YEARLY ($100) lần gửi đầu [UI-REGISTER-0146] |
| 4 | **Mô tả kiểm thử** | Kiểm tra xử lý phản hồi lỗi từ POST /api/auth/register trong ngữ cảnh gói YEARLY ($100) lần gửi đầu. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite dev/preview build qua API Gateway (:8080) hoặc MSW/axios mock cô lập; localStorage sạch trước mỗi case; cookie HttpOnly refresh token bật withCredentials: true; viewport chuẩn 1280x800 (và 360x800 cho responsive). |
| 6 | **Các bước thực hiện** | 1. Mở /register (planType=YEARLY) và điền đầy đủ form.<br>2. Mock phản hồi lỗi HTTP 409 từ /api/auth/register.<br>3. Nhấn Complete Registration & Pay (và sửa thử lại nếu là kịch bản retry).<br>4. Kiểm tra alert role='alert', nút loading, location.state và localStorage. |
| 7 | **Dữ liệu để kiểm thử** | HTTP 409; message='Email already registered.'; planType=YEARLY |
| 8 | **Kết quả mong đợi** | Hiển thị lỗi trùng email; gợi ý đăng nhập; không tiến hành cấp quyền. localStorage không có jamesthew_token; Amount due giữ $100.00 USD và form cho phép sửa lại. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RegisterPage.jsx, AuthContext.jsx, api.js. |

### 147. UI-REGISTER-0147 — Xử lý lỗi /register HTTP 409 (Email already registered.) — gói MONTHLY ($10) lần gửi đầu [UI-REGISTER-0147]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 147 |
| 2 | **ID/Mã kiểm thử** | UI-REGISTER-0147 |
| 3 | **Tên kiểm thử** | Xử lý lỗi /register HTTP 409 (Email already registered.) — gói MONTHLY ($10) lần gửi đầu [UI-REGISTER-0147] |
| 4 | **Mô tả kiểm thử** | Kiểm tra xử lý phản hồi lỗi từ POST /api/auth/register trong ngữ cảnh gói MONTHLY ($10) lần gửi đầu. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite dev/preview build qua API Gateway (:8080) hoặc MSW/axios mock cô lập; localStorage sạch trước mỗi case; cookie HttpOnly refresh token bật withCredentials: true; viewport chuẩn 1280x800 (và 360x800 cho responsive). |
| 6 | **Các bước thực hiện** | 1. Mở /register (planType=MONTHLY) và điền đầy đủ form.<br>2. Mock phản hồi lỗi HTTP 409 từ /api/auth/register.<br>3. Nhấn Complete Registration & Pay (và sửa thử lại nếu là kịch bản retry).<br>4. Kiểm tra alert role='alert', nút loading, location.state và localStorage. |
| 7 | **Dữ liệu để kiểm thử** | HTTP 409; message='Email already registered.'; planType=MONTHLY |
| 8 | **Kết quả mong đợi** | Hiển thị lỗi trùng email; gợi ý đăng nhập; không tiến hành cấp quyền. localStorage không có jamesthew_token; Amount due giữ $10.00 USD và thẻ Monthly Pass vẫn giữ aria-pressed='true'. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RegisterPage.jsx, AuthContext.jsx, api.js. |

### 148. UI-REGISTER-0148 — Xử lý lỗi /register HTTP 409 (Email already registered.) — gặp lỗi rồi sửa dữ liệu hợp lệ và submit lại thành công (201) [UI-REGISTER-0148]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 148 |
| 2 | **ID/Mã kiểm thử** | UI-REGISTER-0148 |
| 3 | **Tên kiểm thử** | Xử lý lỗi /register HTTP 409 (Email already registered.) — gặp lỗi rồi sửa dữ liệu hợp lệ và submit lại thành công (201) [UI-REGISTER-0148] |
| 4 | **Mô tả kiểm thử** | Kiểm tra xử lý phản hồi lỗi từ POST /api/auth/register trong ngữ cảnh gặp lỗi rồi sửa dữ liệu hợp lệ và submit lại thành công (201). |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite dev/preview build qua API Gateway (:8080) hoặc MSW/axios mock cô lập; localStorage sạch trước mỗi case; cookie HttpOnly refresh token bật withCredentials: true; viewport chuẩn 1280x800 (và 360x800 cho responsive). |
| 6 | **Các bước thực hiện** | 1. Mở /register (attempt1=error -> fix input -> attempt2=201) và điền đầy đủ form.<br>2. Mock phản hồi lỗi HTTP 409 từ /api/auth/register.<br>3. Nhấn Complete Registration & Pay (và sửa thử lại nếu là kịch bản retry).<br>4. Kiểm tra alert role='alert', nút loading, location.state và localStorage. |
| 7 | **Dữ liệu để kiểm thử** | HTTP 409; message='Email already registered.'; attempt1=error -> fix input -> attempt2=201 |
| 8 | **Kết quả mong đợi** | Hiển thị lỗi trùng email; gợi ý đăng nhập; không tiến hành cấp quyền. Lần 1 chặn đăng nhập và báo lỗi đúng như trên; lần 2 xóa sạch alert-danger, nhận 201 Created, lưu jamesthew_token và điều hướng thành công. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RegisterPage.jsx, AuthContext.jsx, api.js. |

### 149. UI-REGISTER-0149 — Xử lý lỗi /register HTTP 409 (Email already registered.) — đi từ trang bài viết trả phí (state.from='/recipes/502') [UI-REGISTER-0149]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 149 |
| 2 | **ID/Mã kiểm thử** | UI-REGISTER-0149 |
| 3 | **Tên kiểm thử** | Xử lý lỗi /register HTTP 409 (Email already registered.) — đi từ trang bài viết trả phí (state.from='/recipes/502') [UI-REGISTER-0149] |
| 4 | **Mô tả kiểm thử** | Kiểm tra xử lý phản hồi lỗi từ POST /api/auth/register trong ngữ cảnh đi từ trang bài viết trả phí (state.from='/recipes/502'). |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite dev/preview build qua API Gateway (:8080) hoặc MSW/axios mock cô lập; localStorage sạch trước mỗi case; cookie HttpOnly refresh token bật withCredentials: true; viewport chuẩn 1280x800 (và 360x800 cho responsive). |
| 6 | **Các bước thực hiện** | 1. Mở /register (state.from=/recipes/502) và điền đầy đủ form.<br>2. Mock phản hồi lỗi HTTP 409 từ /api/auth/register.<br>3. Nhấn Complete Registration & Pay (và sửa thử lại nếu là kịch bản retry).<br>4. Kiểm tra alert role='alert', nút loading, location.state và localStorage. |
| 7 | **Dữ liệu để kiểm thử** | HTTP 409; message='Email already registered.'; state.from=/recipes/502 |
| 8 | **Kết quả mong đợi** | Hiển thị lỗi trùng email; gợi ý đăng nhập; không tiến hành cấp quyền. localStorage không có jamesthew_token; location.state.from='/recipes/502' không bị mất sau lần submit lỗi. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RegisterPage.jsx, AuthContext.jsx, api.js. |

### 150. UI-REGISTER-0150 — Xử lý lỗi /register HTTP 409 (Email already registered.) — trên khung nhìn hẹp Mobile 360x800 [UI-REGISTER-0150]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 150 |
| 2 | **ID/Mã kiểm thử** | UI-REGISTER-0150 |
| 3 | **Tên kiểm thử** | Xử lý lỗi /register HTTP 409 (Email already registered.) — trên khung nhìn hẹp Mobile 360x800 [UI-REGISTER-0150] |
| 4 | **Mô tả kiểm thử** | Kiểm tra xử lý phản hồi lỗi từ POST /api/auth/register trong ngữ cảnh trên khung nhìn hẹp Mobile 360x800. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite dev/preview build qua API Gateway (:8080) hoặc MSW/axios mock cô lập; localStorage sạch trước mỗi case; cookie HttpOnly refresh token bật withCredentials: true; viewport chuẩn 1280x800 (và 360x800 cho responsive). |
| 6 | **Các bước thực hiện** | 1. Mở /register (viewport=360x800) và điền đầy đủ form.<br>2. Mock phản hồi lỗi HTTP 409 từ /api/auth/register.<br>3. Nhấn Complete Registration & Pay (và sửa thử lại nếu là kịch bản retry).<br>4. Kiểm tra alert role='alert', nút loading, location.state và localStorage. |
| 7 | **Dữ liệu để kiểm thử** | HTTP 409; message='Email already registered.'; viewport=360x800 |
| 8 | **Kết quả mong đợi** | Hiển thị lỗi trùng email; gợi ý đăng nhập; không tiến hành cấp quyền. localStorage không có jamesthew_token; khung role='alert' hiển thị rõ không gây cuộn ngang hay che nút Pay. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RegisterPage.jsx, AuthContext.jsx, api.js. |

### 151. UI-REGISTER-0151 — Xử lý lỗi /register HTTP 422 (Password does not meet complexity requirements.) — gói YEARLY ($100) lần gửi đầu [UI-REGISTER-0151]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 151 |
| 2 | **ID/Mã kiểm thử** | UI-REGISTER-0151 |
| 3 | **Tên kiểm thử** | Xử lý lỗi /register HTTP 422 (Password does not meet complexity requirements.) — gói YEARLY ($100) lần gửi đầu [UI-REGISTER-0151] |
| 4 | **Mô tả kiểm thử** | Kiểm tra xử lý phản hồi lỗi từ POST /api/auth/register trong ngữ cảnh gói YEARLY ($100) lần gửi đầu. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite dev/preview build qua API Gateway (:8080) hoặc MSW/axios mock cô lập; localStorage sạch trước mỗi case; cookie HttpOnly refresh token bật withCredentials: true; viewport chuẩn 1280x800 (và 360x800 cho responsive). |
| 6 | **Các bước thực hiện** | 1. Mở /register (planType=YEARLY) và điền đầy đủ form.<br>2. Mock phản hồi lỗi HTTP 422 từ /api/auth/register.<br>3. Nhấn Complete Registration & Pay (và sửa thử lại nếu là kịch bản retry).<br>4. Kiểm tra alert role='alert', nút loading, location.state và localStorage. |
| 7 | **Dữ liệu để kiểm thử** | HTTP 422; message='Password does not meet complexity requirements.'; planType=YEARLY |
| 8 | **Kết quả mong đợi** | Hiển thị lỗi chính sách mật khẩu từ server. localStorage không có jamesthew_token; Amount due giữ $100.00 USD và form cho phép sửa lại. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RegisterPage.jsx, AuthContext.jsx, api.js. |

### 152. UI-REGISTER-0152 — Xử lý lỗi /register HTTP 422 (Password does not meet complexity requirements.) — gói MONTHLY ($10) lần gửi đầu [UI-REGISTER-0152]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 152 |
| 2 | **ID/Mã kiểm thử** | UI-REGISTER-0152 |
| 3 | **Tên kiểm thử** | Xử lý lỗi /register HTTP 422 (Password does not meet complexity requirements.) — gói MONTHLY ($10) lần gửi đầu [UI-REGISTER-0152] |
| 4 | **Mô tả kiểm thử** | Kiểm tra xử lý phản hồi lỗi từ POST /api/auth/register trong ngữ cảnh gói MONTHLY ($10) lần gửi đầu. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite dev/preview build qua API Gateway (:8080) hoặc MSW/axios mock cô lập; localStorage sạch trước mỗi case; cookie HttpOnly refresh token bật withCredentials: true; viewport chuẩn 1280x800 (và 360x800 cho responsive). |
| 6 | **Các bước thực hiện** | 1. Mở /register (planType=MONTHLY) và điền đầy đủ form.<br>2. Mock phản hồi lỗi HTTP 422 từ /api/auth/register.<br>3. Nhấn Complete Registration & Pay (và sửa thử lại nếu là kịch bản retry).<br>4. Kiểm tra alert role='alert', nút loading, location.state và localStorage. |
| 7 | **Dữ liệu để kiểm thử** | HTTP 422; message='Password does not meet complexity requirements.'; planType=MONTHLY |
| 8 | **Kết quả mong đợi** | Hiển thị lỗi chính sách mật khẩu từ server. localStorage không có jamesthew_token; Amount due giữ $10.00 USD và thẻ Monthly Pass vẫn giữ aria-pressed='true'. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RegisterPage.jsx, AuthContext.jsx, api.js. |

### 153. UI-REGISTER-0153 — Xử lý lỗi /register HTTP 422 (Password does not meet complexity requirements.) — gặp lỗi rồi sửa dữ liệu hợp lệ và submit lại thành công (201) [UI-REGISTER-0153]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 153 |
| 2 | **ID/Mã kiểm thử** | UI-REGISTER-0153 |
| 3 | **Tên kiểm thử** | Xử lý lỗi /register HTTP 422 (Password does not meet complexity requirements.) — gặp lỗi rồi sửa dữ liệu hợp lệ và submit lại thành công (201) [UI-REGISTER-0153] |
| 4 | **Mô tả kiểm thử** | Kiểm tra xử lý phản hồi lỗi từ POST /api/auth/register trong ngữ cảnh gặp lỗi rồi sửa dữ liệu hợp lệ và submit lại thành công (201). |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite dev/preview build qua API Gateway (:8080) hoặc MSW/axios mock cô lập; localStorage sạch trước mỗi case; cookie HttpOnly refresh token bật withCredentials: true; viewport chuẩn 1280x800 (và 360x800 cho responsive). |
| 6 | **Các bước thực hiện** | 1. Mở /register (attempt1=error -> fix input -> attempt2=201) và điền đầy đủ form.<br>2. Mock phản hồi lỗi HTTP 422 từ /api/auth/register.<br>3. Nhấn Complete Registration & Pay (và sửa thử lại nếu là kịch bản retry).<br>4. Kiểm tra alert role='alert', nút loading, location.state và localStorage. |
| 7 | **Dữ liệu để kiểm thử** | HTTP 422; message='Password does not meet complexity requirements.'; attempt1=error -> fix input -> attempt2=201 |
| 8 | **Kết quả mong đợi** | Hiển thị lỗi chính sách mật khẩu từ server. Lần 1 chặn đăng nhập và báo lỗi đúng như trên; lần 2 xóa sạch alert-danger, nhận 201 Created, lưu jamesthew_token và điều hướng thành công. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RegisterPage.jsx, AuthContext.jsx, api.js. |

### 154. UI-REGISTER-0154 — Xử lý lỗi /register HTTP 422 (Password does not meet complexity requirements.) — đi từ trang bài viết trả phí (state.from='/recipes/502') [UI-REGISTER-0154]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 154 |
| 2 | **ID/Mã kiểm thử** | UI-REGISTER-0154 |
| 3 | **Tên kiểm thử** | Xử lý lỗi /register HTTP 422 (Password does not meet complexity requirements.) — đi từ trang bài viết trả phí (state.from='/recipes/502') [UI-REGISTER-0154] |
| 4 | **Mô tả kiểm thử** | Kiểm tra xử lý phản hồi lỗi từ POST /api/auth/register trong ngữ cảnh đi từ trang bài viết trả phí (state.from='/recipes/502'). |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite dev/preview build qua API Gateway (:8080) hoặc MSW/axios mock cô lập; localStorage sạch trước mỗi case; cookie HttpOnly refresh token bật withCredentials: true; viewport chuẩn 1280x800 (và 360x800 cho responsive). |
| 6 | **Các bước thực hiện** | 1. Mở /register (state.from=/recipes/502) và điền đầy đủ form.<br>2. Mock phản hồi lỗi HTTP 422 từ /api/auth/register.<br>3. Nhấn Complete Registration & Pay (và sửa thử lại nếu là kịch bản retry).<br>4. Kiểm tra alert role='alert', nút loading, location.state và localStorage. |
| 7 | **Dữ liệu để kiểm thử** | HTTP 422; message='Password does not meet complexity requirements.'; state.from=/recipes/502 |
| 8 | **Kết quả mong đợi** | Hiển thị lỗi chính sách mật khẩu từ server. localStorage không có jamesthew_token; location.state.from='/recipes/502' không bị mất sau lần submit lỗi. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RegisterPage.jsx, AuthContext.jsx, api.js. |

### 155. UI-REGISTER-0155 — Xử lý lỗi /register HTTP 422 (Password does not meet complexity requirements.) — trên khung nhìn hẹp Mobile 360x800 [UI-REGISTER-0155]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 155 |
| 2 | **ID/Mã kiểm thử** | UI-REGISTER-0155 |
| 3 | **Tên kiểm thử** | Xử lý lỗi /register HTTP 422 (Password does not meet complexity requirements.) — trên khung nhìn hẹp Mobile 360x800 [UI-REGISTER-0155] |
| 4 | **Mô tả kiểm thử** | Kiểm tra xử lý phản hồi lỗi từ POST /api/auth/register trong ngữ cảnh trên khung nhìn hẹp Mobile 360x800. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite dev/preview build qua API Gateway (:8080) hoặc MSW/axios mock cô lập; localStorage sạch trước mỗi case; cookie HttpOnly refresh token bật withCredentials: true; viewport chuẩn 1280x800 (và 360x800 cho responsive). |
| 6 | **Các bước thực hiện** | 1. Mở /register (viewport=360x800) và điền đầy đủ form.<br>2. Mock phản hồi lỗi HTTP 422 từ /api/auth/register.<br>3. Nhấn Complete Registration & Pay (và sửa thử lại nếu là kịch bản retry).<br>4. Kiểm tra alert role='alert', nút loading, location.state và localStorage. |
| 7 | **Dữ liệu để kiểm thử** | HTTP 422; message='Password does not meet complexity requirements.'; viewport=360x800 |
| 8 | **Kết quả mong đợi** | Hiển thị lỗi chính sách mật khẩu từ server. localStorage không có jamesthew_token; khung role='alert' hiển thị rõ không gây cuộn ngang hay che nút Pay. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RegisterPage.jsx, AuthContext.jsx, api.js. |

### 156. UI-REGISTER-0156 — Xử lý lỗi /register HTTP 429 (Too many registration attempts. Please try again later.) — gói YEARLY ($100) lần gửi đầu [UI-REGISTER-0156]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 156 |
| 2 | **ID/Mã kiểm thử** | UI-REGISTER-0156 |
| 3 | **Tên kiểm thử** | Xử lý lỗi /register HTTP 429 (Too many registration attempts. Please try again later.) — gói YEARLY ($100) lần gửi đầu [UI-REGISTER-0156] |
| 4 | **Mô tả kiểm thử** | Kiểm tra xử lý phản hồi lỗi từ POST /api/auth/register trong ngữ cảnh gói YEARLY ($100) lần gửi đầu. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite dev/preview build qua API Gateway (:8080) hoặc MSW/axios mock cô lập; localStorage sạch trước mỗi case; cookie HttpOnly refresh token bật withCredentials: true; viewport chuẩn 1280x800 (và 360x800 cho responsive). |
| 6 | **Các bước thực hiện** | 1. Mở /register (planType=YEARLY) và điền đầy đủ form.<br>2. Mock phản hồi lỗi HTTP 429 từ /api/auth/register.<br>3. Nhấn Complete Registration & Pay (và sửa thử lại nếu là kịch bản retry).<br>4. Kiểm tra alert role='alert', nút loading, location.state và localStorage. |
| 7 | **Dữ liệu để kiểm thử** | HTTP 429; message='Too many registration attempts. Please try again later.'; planType=YEARLY |
| 8 | **Kết quả mong đợi** | Hiển thị thông báo rate-limit; tắt loading. localStorage không có jamesthew_token; Amount due giữ $100.00 USD và form cho phép sửa lại. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RegisterPage.jsx, AuthContext.jsx, api.js. |

### 157. UI-REGISTER-0157 — Xử lý lỗi /register HTTP 429 (Too many registration attempts. Please try again later.) — gói MONTHLY ($10) lần gửi đầu [UI-REGISTER-0157]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 157 |
| 2 | **ID/Mã kiểm thử** | UI-REGISTER-0157 |
| 3 | **Tên kiểm thử** | Xử lý lỗi /register HTTP 429 (Too many registration attempts. Please try again later.) — gói MONTHLY ($10) lần gửi đầu [UI-REGISTER-0157] |
| 4 | **Mô tả kiểm thử** | Kiểm tra xử lý phản hồi lỗi từ POST /api/auth/register trong ngữ cảnh gói MONTHLY ($10) lần gửi đầu. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite dev/preview build qua API Gateway (:8080) hoặc MSW/axios mock cô lập; localStorage sạch trước mỗi case; cookie HttpOnly refresh token bật withCredentials: true; viewport chuẩn 1280x800 (và 360x800 cho responsive). |
| 6 | **Các bước thực hiện** | 1. Mở /register (planType=MONTHLY) và điền đầy đủ form.<br>2. Mock phản hồi lỗi HTTP 429 từ /api/auth/register.<br>3. Nhấn Complete Registration & Pay (và sửa thử lại nếu là kịch bản retry).<br>4. Kiểm tra alert role='alert', nút loading, location.state và localStorage. |
| 7 | **Dữ liệu để kiểm thử** | HTTP 429; message='Too many registration attempts. Please try again later.'; planType=MONTHLY |
| 8 | **Kết quả mong đợi** | Hiển thị thông báo rate-limit; tắt loading. localStorage không có jamesthew_token; Amount due giữ $10.00 USD và thẻ Monthly Pass vẫn giữ aria-pressed='true'. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RegisterPage.jsx, AuthContext.jsx, api.js. |

### 158. UI-REGISTER-0158 — Xử lý lỗi /register HTTP 429 (Too many registration attempts. Please try again later.) — gặp lỗi rồi sửa dữ liệu hợp lệ và submit lại thành công (201) [UI-REGISTER-0158]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 158 |
| 2 | **ID/Mã kiểm thử** | UI-REGISTER-0158 |
| 3 | **Tên kiểm thử** | Xử lý lỗi /register HTTP 429 (Too many registration attempts. Please try again later.) — gặp lỗi rồi sửa dữ liệu hợp lệ và submit lại thành công (201) [UI-REGISTER-0158] |
| 4 | **Mô tả kiểm thử** | Kiểm tra xử lý phản hồi lỗi từ POST /api/auth/register trong ngữ cảnh gặp lỗi rồi sửa dữ liệu hợp lệ và submit lại thành công (201). |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite dev/preview build qua API Gateway (:8080) hoặc MSW/axios mock cô lập; localStorage sạch trước mỗi case; cookie HttpOnly refresh token bật withCredentials: true; viewport chuẩn 1280x800 (và 360x800 cho responsive). |
| 6 | **Các bước thực hiện** | 1. Mở /register (attempt1=error -> fix input -> attempt2=201) và điền đầy đủ form.<br>2. Mock phản hồi lỗi HTTP 429 từ /api/auth/register.<br>3. Nhấn Complete Registration & Pay (và sửa thử lại nếu là kịch bản retry).<br>4. Kiểm tra alert role='alert', nút loading, location.state và localStorage. |
| 7 | **Dữ liệu để kiểm thử** | HTTP 429; message='Too many registration attempts. Please try again later.'; attempt1=error -> fix input -> attempt2=201 |
| 8 | **Kết quả mong đợi** | Hiển thị thông báo rate-limit; tắt loading. Lần 1 chặn đăng nhập và báo lỗi đúng như trên; lần 2 xóa sạch alert-danger, nhận 201 Created, lưu jamesthew_token và điều hướng thành công. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RegisterPage.jsx, AuthContext.jsx, api.js. |

### 159. UI-REGISTER-0159 — Xử lý lỗi /register HTTP 429 (Too many registration attempts. Please try again later.) — đi từ trang bài viết trả phí (state.from='/recipes/502') [UI-REGISTER-0159]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 159 |
| 2 | **ID/Mã kiểm thử** | UI-REGISTER-0159 |
| 3 | **Tên kiểm thử** | Xử lý lỗi /register HTTP 429 (Too many registration attempts. Please try again later.) — đi từ trang bài viết trả phí (state.from='/recipes/502') [UI-REGISTER-0159] |
| 4 | **Mô tả kiểm thử** | Kiểm tra xử lý phản hồi lỗi từ POST /api/auth/register trong ngữ cảnh đi từ trang bài viết trả phí (state.from='/recipes/502'). |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite dev/preview build qua API Gateway (:8080) hoặc MSW/axios mock cô lập; localStorage sạch trước mỗi case; cookie HttpOnly refresh token bật withCredentials: true; viewport chuẩn 1280x800 (và 360x800 cho responsive). |
| 6 | **Các bước thực hiện** | 1. Mở /register (state.from=/recipes/502) và điền đầy đủ form.<br>2. Mock phản hồi lỗi HTTP 429 từ /api/auth/register.<br>3. Nhấn Complete Registration & Pay (và sửa thử lại nếu là kịch bản retry).<br>4. Kiểm tra alert role='alert', nút loading, location.state và localStorage. |
| 7 | **Dữ liệu để kiểm thử** | HTTP 429; message='Too many registration attempts. Please try again later.'; state.from=/recipes/502 |
| 8 | **Kết quả mong đợi** | Hiển thị thông báo rate-limit; tắt loading. localStorage không có jamesthew_token; location.state.from='/recipes/502' không bị mất sau lần submit lỗi. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RegisterPage.jsx, AuthContext.jsx, api.js. |

### 160. UI-REGISTER-0160 — Xử lý lỗi /register HTTP 429 (Too many registration attempts. Please try again later.) — trên khung nhìn hẹp Mobile 360x800 [UI-REGISTER-0160]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 160 |
| 2 | **ID/Mã kiểm thử** | UI-REGISTER-0160 |
| 3 | **Tên kiểm thử** | Xử lý lỗi /register HTTP 429 (Too many registration attempts. Please try again later.) — trên khung nhìn hẹp Mobile 360x800 [UI-REGISTER-0160] |
| 4 | **Mô tả kiểm thử** | Kiểm tra xử lý phản hồi lỗi từ POST /api/auth/register trong ngữ cảnh trên khung nhìn hẹp Mobile 360x800. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite dev/preview build qua API Gateway (:8080) hoặc MSW/axios mock cô lập; localStorage sạch trước mỗi case; cookie HttpOnly refresh token bật withCredentials: true; viewport chuẩn 1280x800 (và 360x800 cho responsive). |
| 6 | **Các bước thực hiện** | 1. Mở /register (viewport=360x800) và điền đầy đủ form.<br>2. Mock phản hồi lỗi HTTP 429 từ /api/auth/register.<br>3. Nhấn Complete Registration & Pay (và sửa thử lại nếu là kịch bản retry).<br>4. Kiểm tra alert role='alert', nút loading, location.state và localStorage. |
| 7 | **Dữ liệu để kiểm thử** | HTTP 429; message='Too many registration attempts. Please try again later.'; viewport=360x800 |
| 8 | **Kết quả mong đợi** | Hiển thị thông báo rate-limit; tắt loading. localStorage không có jamesthew_token; khung role='alert' hiển thị rõ không gây cuộn ngang hay che nút Pay. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RegisterPage.jsx, AuthContext.jsx, api.js. |

### 161. UI-REGISTER-0161 — Xử lý lỗi /register HTTP 500 (Internal server error during checkout.) — gói YEARLY ($100) lần gửi đầu [UI-REGISTER-0161]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 161 |
| 2 | **ID/Mã kiểm thử** | UI-REGISTER-0161 |
| 3 | **Tên kiểm thử** | Xử lý lỗi /register HTTP 500 (Internal server error during checkout.) — gói YEARLY ($100) lần gửi đầu [UI-REGISTER-0161] |
| 4 | **Mô tả kiểm thử** | Kiểm tra xử lý phản hồi lỗi từ POST /api/auth/register trong ngữ cảnh gói YEARLY ($100) lần gửi đầu. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite dev/preview build qua API Gateway (:8080) hoặc MSW/axios mock cô lập; localStorage sạch trước mỗi case; cookie HttpOnly refresh token bật withCredentials: true; viewport chuẩn 1280x800 (và 360x800 cho responsive). |
| 6 | **Các bước thực hiện** | 1. Mở /register (planType=YEARLY) và điền đầy đủ form.<br>2. Mock phản hồi lỗi HTTP 500 từ /api/auth/register.<br>3. Nhấn Complete Registration & Pay (và sửa thử lại nếu là kịch bản retry).<br>4. Kiểm tra alert role='alert', nút loading, location.state và localStorage. |
| 7 | **Dữ liệu để kiểm thử** | HTTP 500; message='Internal server error during checkout.'; planType=YEARLY |
| 8 | **Kết quả mong đợi** | Hiển thị lỗi hệ thống an toàn, không lộ stack trace. localStorage không có jamesthew_token; Amount due giữ $100.00 USD và form cho phép sửa lại. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RegisterPage.jsx, AuthContext.jsx, api.js. |

### 162. UI-REGISTER-0162 — Xử lý lỗi /register HTTP 500 (Internal server error during checkout.) — gói MONTHLY ($10) lần gửi đầu [UI-REGISTER-0162]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 162 |
| 2 | **ID/Mã kiểm thử** | UI-REGISTER-0162 |
| 3 | **Tên kiểm thử** | Xử lý lỗi /register HTTP 500 (Internal server error during checkout.) — gói MONTHLY ($10) lần gửi đầu [UI-REGISTER-0162] |
| 4 | **Mô tả kiểm thử** | Kiểm tra xử lý phản hồi lỗi từ POST /api/auth/register trong ngữ cảnh gói MONTHLY ($10) lần gửi đầu. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite dev/preview build qua API Gateway (:8080) hoặc MSW/axios mock cô lập; localStorage sạch trước mỗi case; cookie HttpOnly refresh token bật withCredentials: true; viewport chuẩn 1280x800 (và 360x800 cho responsive). |
| 6 | **Các bước thực hiện** | 1. Mở /register (planType=MONTHLY) và điền đầy đủ form.<br>2. Mock phản hồi lỗi HTTP 500 từ /api/auth/register.<br>3. Nhấn Complete Registration & Pay (và sửa thử lại nếu là kịch bản retry).<br>4. Kiểm tra alert role='alert', nút loading, location.state và localStorage. |
| 7 | **Dữ liệu để kiểm thử** | HTTP 500; message='Internal server error during checkout.'; planType=MONTHLY |
| 8 | **Kết quả mong đợi** | Hiển thị lỗi hệ thống an toàn, không lộ stack trace. localStorage không có jamesthew_token; Amount due giữ $10.00 USD và thẻ Monthly Pass vẫn giữ aria-pressed='true'. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RegisterPage.jsx, AuthContext.jsx, api.js. |

### 163. UI-REGISTER-0163 — Xử lý lỗi /register HTTP 500 (Internal server error during checkout.) — gặp lỗi rồi sửa dữ liệu hợp lệ và submit lại thành công (201) [UI-REGISTER-0163]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 163 |
| 2 | **ID/Mã kiểm thử** | UI-REGISTER-0163 |
| 3 | **Tên kiểm thử** | Xử lý lỗi /register HTTP 500 (Internal server error during checkout.) — gặp lỗi rồi sửa dữ liệu hợp lệ và submit lại thành công (201) [UI-REGISTER-0163] |
| 4 | **Mô tả kiểm thử** | Kiểm tra xử lý phản hồi lỗi từ POST /api/auth/register trong ngữ cảnh gặp lỗi rồi sửa dữ liệu hợp lệ và submit lại thành công (201). |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite dev/preview build qua API Gateway (:8080) hoặc MSW/axios mock cô lập; localStorage sạch trước mỗi case; cookie HttpOnly refresh token bật withCredentials: true; viewport chuẩn 1280x800 (và 360x800 cho responsive). |
| 6 | **Các bước thực hiện** | 1. Mở /register (attempt1=error -> fix input -> attempt2=201) và điền đầy đủ form.<br>2. Mock phản hồi lỗi HTTP 500 từ /api/auth/register.<br>3. Nhấn Complete Registration & Pay (và sửa thử lại nếu là kịch bản retry).<br>4. Kiểm tra alert role='alert', nút loading, location.state và localStorage. |
| 7 | **Dữ liệu để kiểm thử** | HTTP 500; message='Internal server error during checkout.'; attempt1=error -> fix input -> attempt2=201 |
| 8 | **Kết quả mong đợi** | Hiển thị lỗi hệ thống an toàn, không lộ stack trace. Lần 1 chặn đăng nhập và báo lỗi đúng như trên; lần 2 xóa sạch alert-danger, nhận 201 Created, lưu jamesthew_token và điều hướng thành công. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RegisterPage.jsx, AuthContext.jsx, api.js. |

### 164. UI-REGISTER-0164 — Xử lý lỗi /register HTTP 500 (Internal server error during checkout.) — đi từ trang bài viết trả phí (state.from='/recipes/502') [UI-REGISTER-0164]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 164 |
| 2 | **ID/Mã kiểm thử** | UI-REGISTER-0164 |
| 3 | **Tên kiểm thử** | Xử lý lỗi /register HTTP 500 (Internal server error during checkout.) — đi từ trang bài viết trả phí (state.from='/recipes/502') [UI-REGISTER-0164] |
| 4 | **Mô tả kiểm thử** | Kiểm tra xử lý phản hồi lỗi từ POST /api/auth/register trong ngữ cảnh đi từ trang bài viết trả phí (state.from='/recipes/502'). |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite dev/preview build qua API Gateway (:8080) hoặc MSW/axios mock cô lập; localStorage sạch trước mỗi case; cookie HttpOnly refresh token bật withCredentials: true; viewport chuẩn 1280x800 (và 360x800 cho responsive). |
| 6 | **Các bước thực hiện** | 1. Mở /register (state.from=/recipes/502) và điền đầy đủ form.<br>2. Mock phản hồi lỗi HTTP 500 từ /api/auth/register.<br>3. Nhấn Complete Registration & Pay (và sửa thử lại nếu là kịch bản retry).<br>4. Kiểm tra alert role='alert', nút loading, location.state và localStorage. |
| 7 | **Dữ liệu để kiểm thử** | HTTP 500; message='Internal server error during checkout.'; state.from=/recipes/502 |
| 8 | **Kết quả mong đợi** | Hiển thị lỗi hệ thống an toàn, không lộ stack trace. localStorage không có jamesthew_token; location.state.from='/recipes/502' không bị mất sau lần submit lỗi. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RegisterPage.jsx, AuthContext.jsx, api.js. |

### 165. UI-REGISTER-0165 — Xử lý lỗi /register HTTP 500 (Internal server error during checkout.) — trên khung nhìn hẹp Mobile 360x800 [UI-REGISTER-0165]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 165 |
| 2 | **ID/Mã kiểm thử** | UI-REGISTER-0165 |
| 3 | **Tên kiểm thử** | Xử lý lỗi /register HTTP 500 (Internal server error during checkout.) — trên khung nhìn hẹp Mobile 360x800 [UI-REGISTER-0165] |
| 4 | **Mô tả kiểm thử** | Kiểm tra xử lý phản hồi lỗi từ POST /api/auth/register trong ngữ cảnh trên khung nhìn hẹp Mobile 360x800. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite dev/preview build qua API Gateway (:8080) hoặc MSW/axios mock cô lập; localStorage sạch trước mỗi case; cookie HttpOnly refresh token bật withCredentials: true; viewport chuẩn 1280x800 (và 360x800 cho responsive). |
| 6 | **Các bước thực hiện** | 1. Mở /register (viewport=360x800) và điền đầy đủ form.<br>2. Mock phản hồi lỗi HTTP 500 từ /api/auth/register.<br>3. Nhấn Complete Registration & Pay (và sửa thử lại nếu là kịch bản retry).<br>4. Kiểm tra alert role='alert', nút loading, location.state và localStorage. |
| 7 | **Dữ liệu để kiểm thử** | HTTP 500; message='Internal server error during checkout.'; viewport=360x800 |
| 8 | **Kết quả mong đợi** | Hiển thị lỗi hệ thống an toàn, không lộ stack trace. localStorage không có jamesthew_token; khung role='alert' hiển thị rõ không gây cuộn ngang hay che nút Pay. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RegisterPage.jsx, AuthContext.jsx, api.js. |

### 166. UI-REGISTER-0166 — Xử lý lỗi /register HTTP 502 (no body) — gói YEARLY ($100) lần gửi đầu [UI-REGISTER-0166]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 166 |
| 2 | **ID/Mã kiểm thử** | UI-REGISTER-0166 |
| 3 | **Tên kiểm thử** | Xử lý lỗi /register HTTP 502 (no body) — gói YEARLY ($100) lần gửi đầu [UI-REGISTER-0166] |
| 4 | **Mô tả kiểm thử** | Kiểm tra xử lý phản hồi lỗi từ POST /api/auth/register trong ngữ cảnh gói YEARLY ($100) lần gửi đầu. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite dev/preview build qua API Gateway (:8080) hoặc MSW/axios mock cô lập; localStorage sạch trước mỗi case; cookie HttpOnly refresh token bật withCredentials: true; viewport chuẩn 1280x800 (và 360x800 cho responsive). |
| 6 | **Các bước thực hiện** | 1. Mở /register (planType=YEARLY) và điền đầy đủ form.<br>2. Mock phản hồi lỗi HTTP 502 từ /api/auth/register.<br>3. Nhấn Complete Registration & Pay (và sửa thử lại nếu là kịch bản retry).<br>4. Kiểm tra alert role='alert', nút loading, location.state và localStorage. |
| 7 | **Dữ liệu để kiểm thử** | HTTP 502; message=None; planType=YEARLY |
| 8 | **Kết quả mong đợi** | Gateway lỗi 502 không JSON -> hiện fallback 'Registration failed. Please check your information.'. localStorage không có jamesthew_token; Amount due giữ $100.00 USD và form cho phép sửa lại. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RegisterPage.jsx, AuthContext.jsx, api.js. |

### 167. UI-REGISTER-0167 — Xử lý lỗi /register HTTP 502 (no body) — gói MONTHLY ($10) lần gửi đầu [UI-REGISTER-0167]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 167 |
| 2 | **ID/Mã kiểm thử** | UI-REGISTER-0167 |
| 3 | **Tên kiểm thử** | Xử lý lỗi /register HTTP 502 (no body) — gói MONTHLY ($10) lần gửi đầu [UI-REGISTER-0167] |
| 4 | **Mô tả kiểm thử** | Kiểm tra xử lý phản hồi lỗi từ POST /api/auth/register trong ngữ cảnh gói MONTHLY ($10) lần gửi đầu. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite dev/preview build qua API Gateway (:8080) hoặc MSW/axios mock cô lập; localStorage sạch trước mỗi case; cookie HttpOnly refresh token bật withCredentials: true; viewport chuẩn 1280x800 (và 360x800 cho responsive). |
| 6 | **Các bước thực hiện** | 1. Mở /register (planType=MONTHLY) và điền đầy đủ form.<br>2. Mock phản hồi lỗi HTTP 502 từ /api/auth/register.<br>3. Nhấn Complete Registration & Pay (và sửa thử lại nếu là kịch bản retry).<br>4. Kiểm tra alert role='alert', nút loading, location.state và localStorage. |
| 7 | **Dữ liệu để kiểm thử** | HTTP 502; message=None; planType=MONTHLY |
| 8 | **Kết quả mong đợi** | Gateway lỗi 502 không JSON -> hiện fallback 'Registration failed. Please check your information.'. localStorage không có jamesthew_token; Amount due giữ $10.00 USD và thẻ Monthly Pass vẫn giữ aria-pressed='true'. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RegisterPage.jsx, AuthContext.jsx, api.js. |

### 168. UI-REGISTER-0168 — Xử lý lỗi /register HTTP 502 (no body) — gặp lỗi rồi sửa dữ liệu hợp lệ và submit lại thành công (201) [UI-REGISTER-0168]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 168 |
| 2 | **ID/Mã kiểm thử** | UI-REGISTER-0168 |
| 3 | **Tên kiểm thử** | Xử lý lỗi /register HTTP 502 (no body) — gặp lỗi rồi sửa dữ liệu hợp lệ và submit lại thành công (201) [UI-REGISTER-0168] |
| 4 | **Mô tả kiểm thử** | Kiểm tra xử lý phản hồi lỗi từ POST /api/auth/register trong ngữ cảnh gặp lỗi rồi sửa dữ liệu hợp lệ và submit lại thành công (201). |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite dev/preview build qua API Gateway (:8080) hoặc MSW/axios mock cô lập; localStorage sạch trước mỗi case; cookie HttpOnly refresh token bật withCredentials: true; viewport chuẩn 1280x800 (và 360x800 cho responsive). |
| 6 | **Các bước thực hiện** | 1. Mở /register (attempt1=error -> fix input -> attempt2=201) và điền đầy đủ form.<br>2. Mock phản hồi lỗi HTTP 502 từ /api/auth/register.<br>3. Nhấn Complete Registration & Pay (và sửa thử lại nếu là kịch bản retry).<br>4. Kiểm tra alert role='alert', nút loading, location.state và localStorage. |
| 7 | **Dữ liệu để kiểm thử** | HTTP 502; message=None; attempt1=error -> fix input -> attempt2=201 |
| 8 | **Kết quả mong đợi** | Gateway lỗi 502 không JSON -> hiện fallback 'Registration failed. Please check your information.'. Lần 1 chặn đăng nhập và báo lỗi đúng như trên; lần 2 xóa sạch alert-danger, nhận 201 Created, lưu jamesthew_token và điều hướng thành công. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RegisterPage.jsx, AuthContext.jsx, api.js. |

### 169. UI-REGISTER-0169 — Xử lý lỗi /register HTTP 502 (no body) — đi từ trang bài viết trả phí (state.from='/recipes/502') [UI-REGISTER-0169]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 169 |
| 2 | **ID/Mã kiểm thử** | UI-REGISTER-0169 |
| 3 | **Tên kiểm thử** | Xử lý lỗi /register HTTP 502 (no body) — đi từ trang bài viết trả phí (state.from='/recipes/502') [UI-REGISTER-0169] |
| 4 | **Mô tả kiểm thử** | Kiểm tra xử lý phản hồi lỗi từ POST /api/auth/register trong ngữ cảnh đi từ trang bài viết trả phí (state.from='/recipes/502'). |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite dev/preview build qua API Gateway (:8080) hoặc MSW/axios mock cô lập; localStorage sạch trước mỗi case; cookie HttpOnly refresh token bật withCredentials: true; viewport chuẩn 1280x800 (và 360x800 cho responsive). |
| 6 | **Các bước thực hiện** | 1. Mở /register (state.from=/recipes/502) và điền đầy đủ form.<br>2. Mock phản hồi lỗi HTTP 502 từ /api/auth/register.<br>3. Nhấn Complete Registration & Pay (và sửa thử lại nếu là kịch bản retry).<br>4. Kiểm tra alert role='alert', nút loading, location.state và localStorage. |
| 7 | **Dữ liệu để kiểm thử** | HTTP 502; message=None; state.from=/recipes/502 |
| 8 | **Kết quả mong đợi** | Gateway lỗi 502 không JSON -> hiện fallback 'Registration failed. Please check your information.'. localStorage không có jamesthew_token; location.state.from='/recipes/502' không bị mất sau lần submit lỗi. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RegisterPage.jsx, AuthContext.jsx, api.js. |

### 170. UI-REGISTER-0170 — Xử lý lỗi /register HTTP 502 (no body) — trên khung nhìn hẹp Mobile 360x800 [UI-REGISTER-0170]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 170 |
| 2 | **ID/Mã kiểm thử** | UI-REGISTER-0170 |
| 3 | **Tên kiểm thử** | Xử lý lỗi /register HTTP 502 (no body) — trên khung nhìn hẹp Mobile 360x800 [UI-REGISTER-0170] |
| 4 | **Mô tả kiểm thử** | Kiểm tra xử lý phản hồi lỗi từ POST /api/auth/register trong ngữ cảnh trên khung nhìn hẹp Mobile 360x800. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite dev/preview build qua API Gateway (:8080) hoặc MSW/axios mock cô lập; localStorage sạch trước mỗi case; cookie HttpOnly refresh token bật withCredentials: true; viewport chuẩn 1280x800 (và 360x800 cho responsive). |
| 6 | **Các bước thực hiện** | 1. Mở /register (viewport=360x800) và điền đầy đủ form.<br>2. Mock phản hồi lỗi HTTP 502 từ /api/auth/register.<br>3. Nhấn Complete Registration & Pay (và sửa thử lại nếu là kịch bản retry).<br>4. Kiểm tra alert role='alert', nút loading, location.state và localStorage. |
| 7 | **Dữ liệu để kiểm thử** | HTTP 502; message=None; viewport=360x800 |
| 8 | **Kết quả mong đợi** | Gateway lỗi 502 không JSON -> hiện fallback 'Registration failed. Please check your information.'. localStorage không có jamesthew_token; khung role='alert' hiển thị rõ không gây cuộn ngang hay che nút Pay. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RegisterPage.jsx, AuthContext.jsx, api.js. |

### 171. UI-REGISTER-0171 — Xử lý lỗi /register HTTP 503 (Billing service temporarily unavailable.) — gói YEARLY ($100) lần gửi đầu [UI-REGISTER-0171]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 171 |
| 2 | **ID/Mã kiểm thử** | UI-REGISTER-0171 |
| 3 | **Tên kiểm thử** | Xử lý lỗi /register HTTP 503 (Billing service temporarily unavailable.) — gói YEARLY ($100) lần gửi đầu [UI-REGISTER-0171] |
| 4 | **Mô tả kiểm thử** | Kiểm tra xử lý phản hồi lỗi từ POST /api/auth/register trong ngữ cảnh gói YEARLY ($100) lần gửi đầu. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite dev/preview build qua API Gateway (:8080) hoặc MSW/axios mock cô lập; localStorage sạch trước mỗi case; cookie HttpOnly refresh token bật withCredentials: true; viewport chuẩn 1280x800 (và 360x800 cho responsive). |
| 6 | **Các bước thực hiện** | 1. Mở /register (planType=YEARLY) và điền đầy đủ form.<br>2. Mock phản hồi lỗi HTTP 503 từ /api/auth/register.<br>3. Nhấn Complete Registration & Pay (và sửa thử lại nếu là kịch bản retry).<br>4. Kiểm tra alert role='alert', nút loading, location.state và localStorage. |
| 7 | **Dữ liệu để kiểm thử** | HTTP 503; message='Billing service temporarily unavailable.'; planType=YEARLY |
| 8 | **Kết quả mong đợi** | Hiển thị lỗi dịch vụ Billing gián đoạn; cho phép retry. localStorage không có jamesthew_token; Amount due giữ $100.00 USD và form cho phép sửa lại. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RegisterPage.jsx, AuthContext.jsx, api.js. |

### 172. UI-REGISTER-0172 — Xử lý lỗi /register HTTP 503 (Billing service temporarily unavailable.) — gói MONTHLY ($10) lần gửi đầu [UI-REGISTER-0172]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 172 |
| 2 | **ID/Mã kiểm thử** | UI-REGISTER-0172 |
| 3 | **Tên kiểm thử** | Xử lý lỗi /register HTTP 503 (Billing service temporarily unavailable.) — gói MONTHLY ($10) lần gửi đầu [UI-REGISTER-0172] |
| 4 | **Mô tả kiểm thử** | Kiểm tra xử lý phản hồi lỗi từ POST /api/auth/register trong ngữ cảnh gói MONTHLY ($10) lần gửi đầu. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite dev/preview build qua API Gateway (:8080) hoặc MSW/axios mock cô lập; localStorage sạch trước mỗi case; cookie HttpOnly refresh token bật withCredentials: true; viewport chuẩn 1280x800 (và 360x800 cho responsive). |
| 6 | **Các bước thực hiện** | 1. Mở /register (planType=MONTHLY) và điền đầy đủ form.<br>2. Mock phản hồi lỗi HTTP 503 từ /api/auth/register.<br>3. Nhấn Complete Registration & Pay (và sửa thử lại nếu là kịch bản retry).<br>4. Kiểm tra alert role='alert', nút loading, location.state và localStorage. |
| 7 | **Dữ liệu để kiểm thử** | HTTP 503; message='Billing service temporarily unavailable.'; planType=MONTHLY |
| 8 | **Kết quả mong đợi** | Hiển thị lỗi dịch vụ Billing gián đoạn; cho phép retry. localStorage không có jamesthew_token; Amount due giữ $10.00 USD và thẻ Monthly Pass vẫn giữ aria-pressed='true'. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RegisterPage.jsx, AuthContext.jsx, api.js. |

### 173. UI-REGISTER-0173 — Xử lý lỗi /register HTTP 503 (Billing service temporarily unavailable.) — gặp lỗi rồi sửa dữ liệu hợp lệ và submit lại thành công (201) [UI-REGISTER-0173]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 173 |
| 2 | **ID/Mã kiểm thử** | UI-REGISTER-0173 |
| 3 | **Tên kiểm thử** | Xử lý lỗi /register HTTP 503 (Billing service temporarily unavailable.) — gặp lỗi rồi sửa dữ liệu hợp lệ và submit lại thành công (201) [UI-REGISTER-0173] |
| 4 | **Mô tả kiểm thử** | Kiểm tra xử lý phản hồi lỗi từ POST /api/auth/register trong ngữ cảnh gặp lỗi rồi sửa dữ liệu hợp lệ và submit lại thành công (201). |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite dev/preview build qua API Gateway (:8080) hoặc MSW/axios mock cô lập; localStorage sạch trước mỗi case; cookie HttpOnly refresh token bật withCredentials: true; viewport chuẩn 1280x800 (và 360x800 cho responsive). |
| 6 | **Các bước thực hiện** | 1. Mở /register (attempt1=error -> fix input -> attempt2=201) và điền đầy đủ form.<br>2. Mock phản hồi lỗi HTTP 503 từ /api/auth/register.<br>3. Nhấn Complete Registration & Pay (và sửa thử lại nếu là kịch bản retry).<br>4. Kiểm tra alert role='alert', nút loading, location.state và localStorage. |
| 7 | **Dữ liệu để kiểm thử** | HTTP 503; message='Billing service temporarily unavailable.'; attempt1=error -> fix input -> attempt2=201 |
| 8 | **Kết quả mong đợi** | Hiển thị lỗi dịch vụ Billing gián đoạn; cho phép retry. Lần 1 chặn đăng nhập và báo lỗi đúng như trên; lần 2 xóa sạch alert-danger, nhận 201 Created, lưu jamesthew_token và điều hướng thành công. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RegisterPage.jsx, AuthContext.jsx, api.js. |

### 174. UI-REGISTER-0174 — Xử lý lỗi /register HTTP 503 (Billing service temporarily unavailable.) — đi từ trang bài viết trả phí (state.from='/recipes/502') [UI-REGISTER-0174]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 174 |
| 2 | **ID/Mã kiểm thử** | UI-REGISTER-0174 |
| 3 | **Tên kiểm thử** | Xử lý lỗi /register HTTP 503 (Billing service temporarily unavailable.) — đi từ trang bài viết trả phí (state.from='/recipes/502') [UI-REGISTER-0174] |
| 4 | **Mô tả kiểm thử** | Kiểm tra xử lý phản hồi lỗi từ POST /api/auth/register trong ngữ cảnh đi từ trang bài viết trả phí (state.from='/recipes/502'). |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite dev/preview build qua API Gateway (:8080) hoặc MSW/axios mock cô lập; localStorage sạch trước mỗi case; cookie HttpOnly refresh token bật withCredentials: true; viewport chuẩn 1280x800 (và 360x800 cho responsive). |
| 6 | **Các bước thực hiện** | 1. Mở /register (state.from=/recipes/502) và điền đầy đủ form.<br>2. Mock phản hồi lỗi HTTP 503 từ /api/auth/register.<br>3. Nhấn Complete Registration & Pay (và sửa thử lại nếu là kịch bản retry).<br>4. Kiểm tra alert role='alert', nút loading, location.state và localStorage. |
| 7 | **Dữ liệu để kiểm thử** | HTTP 503; message='Billing service temporarily unavailable.'; state.from=/recipes/502 |
| 8 | **Kết quả mong đợi** | Hiển thị lỗi dịch vụ Billing gián đoạn; cho phép retry. localStorage không có jamesthew_token; location.state.from='/recipes/502' không bị mất sau lần submit lỗi. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RegisterPage.jsx, AuthContext.jsx, api.js. |

### 175. UI-REGISTER-0175 — Xử lý lỗi /register HTTP 503 (Billing service temporarily unavailable.) — trên khung nhìn hẹp Mobile 360x800 [UI-REGISTER-0175]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 175 |
| 2 | **ID/Mã kiểm thử** | UI-REGISTER-0175 |
| 3 | **Tên kiểm thử** | Xử lý lỗi /register HTTP 503 (Billing service temporarily unavailable.) — trên khung nhìn hẹp Mobile 360x800 [UI-REGISTER-0175] |
| 4 | **Mô tả kiểm thử** | Kiểm tra xử lý phản hồi lỗi từ POST /api/auth/register trong ngữ cảnh trên khung nhìn hẹp Mobile 360x800. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite dev/preview build qua API Gateway (:8080) hoặc MSW/axios mock cô lập; localStorage sạch trước mỗi case; cookie HttpOnly refresh token bật withCredentials: true; viewport chuẩn 1280x800 (và 360x800 cho responsive). |
| 6 | **Các bước thực hiện** | 1. Mở /register (viewport=360x800) và điền đầy đủ form.<br>2. Mock phản hồi lỗi HTTP 503 từ /api/auth/register.<br>3. Nhấn Complete Registration & Pay (và sửa thử lại nếu là kịch bản retry).<br>4. Kiểm tra alert role='alert', nút loading, location.state và localStorage. |
| 7 | **Dữ liệu để kiểm thử** | HTTP 503; message='Billing service temporarily unavailable.'; viewport=360x800 |
| 8 | **Kết quả mong đợi** | Hiển thị lỗi dịch vụ Billing gián đoạn; cho phép retry. localStorage không có jamesthew_token; khung role='alert' hiển thị rõ không gây cuộn ngang hay che nút Pay. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RegisterPage.jsx, AuthContext.jsx, api.js. |

### 176. UI-REGISTER-0176 — Xử lý lỗi /register HTTP 504 (no body) — gói YEARLY ($100) lần gửi đầu [UI-REGISTER-0176]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 176 |
| 2 | **ID/Mã kiểm thử** | UI-REGISTER-0176 |
| 3 | **Tên kiểm thử** | Xử lý lỗi /register HTTP 504 (no body) — gói YEARLY ($100) lần gửi đầu [UI-REGISTER-0176] |
| 4 | **Mô tả kiểm thử** | Kiểm tra xử lý phản hồi lỗi từ POST /api/auth/register trong ngữ cảnh gói YEARLY ($100) lần gửi đầu. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite dev/preview build qua API Gateway (:8080) hoặc MSW/axios mock cô lập; localStorage sạch trước mỗi case; cookie HttpOnly refresh token bật withCredentials: true; viewport chuẩn 1280x800 (và 360x800 cho responsive). |
| 6 | **Các bước thực hiện** | 1. Mở /register (planType=YEARLY) và điền đầy đủ form.<br>2. Mock phản hồi lỗi HTTP 504 từ /api/auth/register.<br>3. Nhấn Complete Registration & Pay (và sửa thử lại nếu là kịch bản retry).<br>4. Kiểm tra alert role='alert', nút loading, location.state và localStorage. |
| 7 | **Dữ liệu để kiểm thử** | HTTP 504; message=None; planType=YEARLY |
| 8 | **Kết quả mong đợi** | Gateway timeout 504 -> tắt loading, hiện fallback message. localStorage không có jamesthew_token; Amount due giữ $100.00 USD và form cho phép sửa lại. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RegisterPage.jsx, AuthContext.jsx, api.js. |

### 177. UI-REGISTER-0177 — Xử lý lỗi /register HTTP 504 (no body) — gói MONTHLY ($10) lần gửi đầu [UI-REGISTER-0177]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 177 |
| 2 | **ID/Mã kiểm thử** | UI-REGISTER-0177 |
| 3 | **Tên kiểm thử** | Xử lý lỗi /register HTTP 504 (no body) — gói MONTHLY ($10) lần gửi đầu [UI-REGISTER-0177] |
| 4 | **Mô tả kiểm thử** | Kiểm tra xử lý phản hồi lỗi từ POST /api/auth/register trong ngữ cảnh gói MONTHLY ($10) lần gửi đầu. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite dev/preview build qua API Gateway (:8080) hoặc MSW/axios mock cô lập; localStorage sạch trước mỗi case; cookie HttpOnly refresh token bật withCredentials: true; viewport chuẩn 1280x800 (và 360x800 cho responsive). |
| 6 | **Các bước thực hiện** | 1. Mở /register (planType=MONTHLY) và điền đầy đủ form.<br>2. Mock phản hồi lỗi HTTP 504 từ /api/auth/register.<br>3. Nhấn Complete Registration & Pay (và sửa thử lại nếu là kịch bản retry).<br>4. Kiểm tra alert role='alert', nút loading, location.state và localStorage. |
| 7 | **Dữ liệu để kiểm thử** | HTTP 504; message=None; planType=MONTHLY |
| 8 | **Kết quả mong đợi** | Gateway timeout 504 -> tắt loading, hiện fallback message. localStorage không có jamesthew_token; Amount due giữ $10.00 USD và thẻ Monthly Pass vẫn giữ aria-pressed='true'. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RegisterPage.jsx, AuthContext.jsx, api.js. |

### 178. UI-REGISTER-0178 — Xử lý lỗi /register HTTP 504 (no body) — gặp lỗi rồi sửa dữ liệu hợp lệ và submit lại thành công (201) [UI-REGISTER-0178]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 178 |
| 2 | **ID/Mã kiểm thử** | UI-REGISTER-0178 |
| 3 | **Tên kiểm thử** | Xử lý lỗi /register HTTP 504 (no body) — gặp lỗi rồi sửa dữ liệu hợp lệ và submit lại thành công (201) [UI-REGISTER-0178] |
| 4 | **Mô tả kiểm thử** | Kiểm tra xử lý phản hồi lỗi từ POST /api/auth/register trong ngữ cảnh gặp lỗi rồi sửa dữ liệu hợp lệ và submit lại thành công (201). |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite dev/preview build qua API Gateway (:8080) hoặc MSW/axios mock cô lập; localStorage sạch trước mỗi case; cookie HttpOnly refresh token bật withCredentials: true; viewport chuẩn 1280x800 (và 360x800 cho responsive). |
| 6 | **Các bước thực hiện** | 1. Mở /register (attempt1=error -> fix input -> attempt2=201) và điền đầy đủ form.<br>2. Mock phản hồi lỗi HTTP 504 từ /api/auth/register.<br>3. Nhấn Complete Registration & Pay (và sửa thử lại nếu là kịch bản retry).<br>4. Kiểm tra alert role='alert', nút loading, location.state và localStorage. |
| 7 | **Dữ liệu để kiểm thử** | HTTP 504; message=None; attempt1=error -> fix input -> attempt2=201 |
| 8 | **Kết quả mong đợi** | Gateway timeout 504 -> tắt loading, hiện fallback message. Lần 1 chặn đăng nhập và báo lỗi đúng như trên; lần 2 xóa sạch alert-danger, nhận 201 Created, lưu jamesthew_token và điều hướng thành công. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RegisterPage.jsx, AuthContext.jsx, api.js. |

### 179. UI-REGISTER-0179 — Xử lý lỗi /register HTTP 504 (no body) — đi từ trang bài viết trả phí (state.from='/recipes/502') [UI-REGISTER-0179]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 179 |
| 2 | **ID/Mã kiểm thử** | UI-REGISTER-0179 |
| 3 | **Tên kiểm thử** | Xử lý lỗi /register HTTP 504 (no body) — đi từ trang bài viết trả phí (state.from='/recipes/502') [UI-REGISTER-0179] |
| 4 | **Mô tả kiểm thử** | Kiểm tra xử lý phản hồi lỗi từ POST /api/auth/register trong ngữ cảnh đi từ trang bài viết trả phí (state.from='/recipes/502'). |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite dev/preview build qua API Gateway (:8080) hoặc MSW/axios mock cô lập; localStorage sạch trước mỗi case; cookie HttpOnly refresh token bật withCredentials: true; viewport chuẩn 1280x800 (và 360x800 cho responsive). |
| 6 | **Các bước thực hiện** | 1. Mở /register (state.from=/recipes/502) và điền đầy đủ form.<br>2. Mock phản hồi lỗi HTTP 504 từ /api/auth/register.<br>3. Nhấn Complete Registration & Pay (và sửa thử lại nếu là kịch bản retry).<br>4. Kiểm tra alert role='alert', nút loading, location.state và localStorage. |
| 7 | **Dữ liệu để kiểm thử** | HTTP 504; message=None; state.from=/recipes/502 |
| 8 | **Kết quả mong đợi** | Gateway timeout 504 -> tắt loading, hiện fallback message. localStorage không có jamesthew_token; location.state.from='/recipes/502' không bị mất sau lần submit lỗi. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RegisterPage.jsx, AuthContext.jsx, api.js. |

### 180. UI-REGISTER-0180 — Xử lý lỗi /register HTTP 504 (no body) — trên khung nhìn hẹp Mobile 360x800 [UI-REGISTER-0180]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 180 |
| 2 | **ID/Mã kiểm thử** | UI-REGISTER-0180 |
| 3 | **Tên kiểm thử** | Xử lý lỗi /register HTTP 504 (no body) — trên khung nhìn hẹp Mobile 360x800 [UI-REGISTER-0180] |
| 4 | **Mô tả kiểm thử** | Kiểm tra xử lý phản hồi lỗi từ POST /api/auth/register trong ngữ cảnh trên khung nhìn hẹp Mobile 360x800. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite dev/preview build qua API Gateway (:8080) hoặc MSW/axios mock cô lập; localStorage sạch trước mỗi case; cookie HttpOnly refresh token bật withCredentials: true; viewport chuẩn 1280x800 (và 360x800 cho responsive). |
| 6 | **Các bước thực hiện** | 1. Mở /register (viewport=360x800) và điền đầy đủ form.<br>2. Mock phản hồi lỗi HTTP 504 từ /api/auth/register.<br>3. Nhấn Complete Registration & Pay (và sửa thử lại nếu là kịch bản retry).<br>4. Kiểm tra alert role='alert', nút loading, location.state và localStorage. |
| 7 | **Dữ liệu để kiểm thử** | HTTP 504; message=None; viewport=360x800 |
| 8 | **Kết quả mong đợi** | Gateway timeout 504 -> tắt loading, hiện fallback message. localStorage không có jamesthew_token; khung role='alert' hiển thị rõ không gây cuộn ngang hay che nút Pay. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RegisterPage.jsx, AuthContext.jsx, api.js. |

### 181. UI-REGISTER-0181 — Xử lý lỗi /register HTTP 200 (success=false với message='Payment rolled back') — gói YEARLY ($100) lần gửi đầu [UI-REGISTER-0181]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 181 |
| 2 | **ID/Mã kiểm thử** | UI-REGISTER-0181 |
| 3 | **Tên kiểm thử** | Xử lý lỗi /register HTTP 200 (success=false với message='Payment rolled back') — gói YEARLY ($100) lần gửi đầu [UI-REGISTER-0181] |
| 4 | **Mô tả kiểm thử** | Kiểm tra xử lý phản hồi lỗi từ POST /api/auth/register trong ngữ cảnh gói YEARLY ($100) lần gửi đầu. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite dev/preview build qua API Gateway (:8080) hoặc MSW/axios mock cô lập; localStorage sạch trước mỗi case; cookie HttpOnly refresh token bật withCredentials: true; viewport chuẩn 1280x800 (và 360x800 cho responsive). |
| 6 | **Các bước thực hiện** | 1. Mở /register (planType=YEARLY) và điền đầy đủ form.<br>2. Mock phản hồi lỗi HTTP 200 từ /api/auth/register.<br>3. Nhấn Complete Registration & Pay (và sửa thử lại nếu là kịch bản retry).<br>4. Kiểm tra alert role='alert', nút loading, location.state và localStorage. |
| 7 | **Dữ liệu để kiểm thử** | HTTP 200; message="success=false với message='Payment rolled back'"; planType=YEARLY |
| 8 | **Kết quả mong đợi** | Hiển thị 'Payment rolled back'; không thiết lập session. localStorage không có jamesthew_token; Amount due giữ $100.00 USD và form cho phép sửa lại. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RegisterPage.jsx, AuthContext.jsx, api.js. |

### 182. UI-REGISTER-0182 — Xử lý lỗi /register HTTP 200 (success=false với message='Payment rolled back') — gói MONTHLY ($10) lần gửi đầu [UI-REGISTER-0182]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 182 |
| 2 | **ID/Mã kiểm thử** | UI-REGISTER-0182 |
| 3 | **Tên kiểm thử** | Xử lý lỗi /register HTTP 200 (success=false với message='Payment rolled back') — gói MONTHLY ($10) lần gửi đầu [UI-REGISTER-0182] |
| 4 | **Mô tả kiểm thử** | Kiểm tra xử lý phản hồi lỗi từ POST /api/auth/register trong ngữ cảnh gói MONTHLY ($10) lần gửi đầu. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite dev/preview build qua API Gateway (:8080) hoặc MSW/axios mock cô lập; localStorage sạch trước mỗi case; cookie HttpOnly refresh token bật withCredentials: true; viewport chuẩn 1280x800 (và 360x800 cho responsive). |
| 6 | **Các bước thực hiện** | 1. Mở /register (planType=MONTHLY) và điền đầy đủ form.<br>2. Mock phản hồi lỗi HTTP 200 từ /api/auth/register.<br>3. Nhấn Complete Registration & Pay (và sửa thử lại nếu là kịch bản retry).<br>4. Kiểm tra alert role='alert', nút loading, location.state và localStorage. |
| 7 | **Dữ liệu để kiểm thử** | HTTP 200; message="success=false với message='Payment rolled back'"; planType=MONTHLY |
| 8 | **Kết quả mong đợi** | Hiển thị 'Payment rolled back'; không thiết lập session. localStorage không có jamesthew_token; Amount due giữ $10.00 USD và thẻ Monthly Pass vẫn giữ aria-pressed='true'. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RegisterPage.jsx, AuthContext.jsx, api.js. |

### 183. UI-REGISTER-0183 — Xử lý lỗi /register HTTP 200 (success=false với message='Payment rolled back') — gặp lỗi rồi sửa dữ liệu hợp lệ và submit lại thành công (201) [UI-REGISTER-0183]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 183 |
| 2 | **ID/Mã kiểm thử** | UI-REGISTER-0183 |
| 3 | **Tên kiểm thử** | Xử lý lỗi /register HTTP 200 (success=false với message='Payment rolled back') — gặp lỗi rồi sửa dữ liệu hợp lệ và submit lại thành công (201) [UI-REGISTER-0183] |
| 4 | **Mô tả kiểm thử** | Kiểm tra xử lý phản hồi lỗi từ POST /api/auth/register trong ngữ cảnh gặp lỗi rồi sửa dữ liệu hợp lệ và submit lại thành công (201). |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite dev/preview build qua API Gateway (:8080) hoặc MSW/axios mock cô lập; localStorage sạch trước mỗi case; cookie HttpOnly refresh token bật withCredentials: true; viewport chuẩn 1280x800 (và 360x800 cho responsive). |
| 6 | **Các bước thực hiện** | 1. Mở /register (attempt1=error -> fix input -> attempt2=201) và điền đầy đủ form.<br>2. Mock phản hồi lỗi HTTP 200 từ /api/auth/register.<br>3. Nhấn Complete Registration & Pay (và sửa thử lại nếu là kịch bản retry).<br>4. Kiểm tra alert role='alert', nút loading, location.state và localStorage. |
| 7 | **Dữ liệu để kiểm thử** | HTTP 200; message="success=false với message='Payment rolled back'"; attempt1=error -> fix input -> attempt2=201 |
| 8 | **Kết quả mong đợi** | Hiển thị 'Payment rolled back'; không thiết lập session. Lần 1 chặn đăng nhập và báo lỗi đúng như trên; lần 2 xóa sạch alert-danger, nhận 201 Created, lưu jamesthew_token và điều hướng thành công. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RegisterPage.jsx, AuthContext.jsx, api.js. |

### 184. UI-REGISTER-0184 — Xử lý lỗi /register HTTP 200 (success=false với message='Payment rolled back') — đi từ trang bài viết trả phí (state.from='/recipes/502') [UI-REGISTER-0184]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 184 |
| 2 | **ID/Mã kiểm thử** | UI-REGISTER-0184 |
| 3 | **Tên kiểm thử** | Xử lý lỗi /register HTTP 200 (success=false với message='Payment rolled back') — đi từ trang bài viết trả phí (state.from='/recipes/502') [UI-REGISTER-0184] |
| 4 | **Mô tả kiểm thử** | Kiểm tra xử lý phản hồi lỗi từ POST /api/auth/register trong ngữ cảnh đi từ trang bài viết trả phí (state.from='/recipes/502'). |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite dev/preview build qua API Gateway (:8080) hoặc MSW/axios mock cô lập; localStorage sạch trước mỗi case; cookie HttpOnly refresh token bật withCredentials: true; viewport chuẩn 1280x800 (và 360x800 cho responsive). |
| 6 | **Các bước thực hiện** | 1. Mở /register (state.from=/recipes/502) và điền đầy đủ form.<br>2. Mock phản hồi lỗi HTTP 200 từ /api/auth/register.<br>3. Nhấn Complete Registration & Pay (và sửa thử lại nếu là kịch bản retry).<br>4. Kiểm tra alert role='alert', nút loading, location.state và localStorage. |
| 7 | **Dữ liệu để kiểm thử** | HTTP 200; message="success=false với message='Payment rolled back'"; state.from=/recipes/502 |
| 8 | **Kết quả mong đợi** | Hiển thị 'Payment rolled back'; không thiết lập session. localStorage không có jamesthew_token; location.state.from='/recipes/502' không bị mất sau lần submit lỗi. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RegisterPage.jsx, AuthContext.jsx, api.js. |

### 185. UI-REGISTER-0185 — Xử lý lỗi /register HTTP 200 (success=false với message='Payment rolled back') — trên khung nhìn hẹp Mobile 360x800 [UI-REGISTER-0185]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 185 |
| 2 | **ID/Mã kiểm thử** | UI-REGISTER-0185 |
| 3 | **Tên kiểm thử** | Xử lý lỗi /register HTTP 200 (success=false với message='Payment rolled back') — trên khung nhìn hẹp Mobile 360x800 [UI-REGISTER-0185] |
| 4 | **Mô tả kiểm thử** | Kiểm tra xử lý phản hồi lỗi từ POST /api/auth/register trong ngữ cảnh trên khung nhìn hẹp Mobile 360x800. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite dev/preview build qua API Gateway (:8080) hoặc MSW/axios mock cô lập; localStorage sạch trước mỗi case; cookie HttpOnly refresh token bật withCredentials: true; viewport chuẩn 1280x800 (và 360x800 cho responsive). |
| 6 | **Các bước thực hiện** | 1. Mở /register (viewport=360x800) và điền đầy đủ form.<br>2. Mock phản hồi lỗi HTTP 200 từ /api/auth/register.<br>3. Nhấn Complete Registration & Pay (và sửa thử lại nếu là kịch bản retry).<br>4. Kiểm tra alert role='alert', nút loading, location.state và localStorage. |
| 7 | **Dữ liệu để kiểm thử** | HTTP 200; message="success=false với message='Payment rolled back'"; viewport=360x800 |
| 8 | **Kết quả mong đợi** | Hiển thị 'Payment rolled back'; không thiết lập session. localStorage không có jamesthew_token; khung role='alert' hiển thị rõ không gây cuộn ngang hay che nút Pay. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RegisterPage.jsx, AuthContext.jsx, api.js. |

### 186. UI-REGISTER-0186 — Xử lý lỗi /register HTTP 200 (success=false không có message) — gói YEARLY ($100) lần gửi đầu [UI-REGISTER-0186]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 186 |
| 2 | **ID/Mã kiểm thử** | UI-REGISTER-0186 |
| 3 | **Tên kiểm thử** | Xử lý lỗi /register HTTP 200 (success=false không có message) — gói YEARLY ($100) lần gửi đầu [UI-REGISTER-0186] |
| 4 | **Mô tả kiểm thử** | Kiểm tra xử lý phản hồi lỗi từ POST /api/auth/register trong ngữ cảnh gói YEARLY ($100) lần gửi đầu. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite dev/preview build qua API Gateway (:8080) hoặc MSW/axios mock cô lập; localStorage sạch trước mỗi case; cookie HttpOnly refresh token bật withCredentials: true; viewport chuẩn 1280x800 (và 360x800 cho responsive). |
| 6 | **Các bước thực hiện** | 1. Mở /register (planType=YEARLY) và điền đầy đủ form.<br>2. Mock phản hồi lỗi HTTP 200 từ /api/auth/register.<br>3. Nhấn Complete Registration & Pay (và sửa thử lại nếu là kịch bản retry).<br>4. Kiểm tra alert role='alert', nút loading, location.state và localStorage. |
| 7 | **Dữ liệu để kiểm thử** | HTTP 200; message='success=false không có message'; planType=YEARLY |
| 8 | **Kết quả mong đợi** | Hiển thị fallback 'Registration failed.'. localStorage không có jamesthew_token; Amount due giữ $100.00 USD và form cho phép sửa lại. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RegisterPage.jsx, AuthContext.jsx, api.js. |

### 187. UI-REGISTER-0187 — Xử lý lỗi /register HTTP 200 (success=false không có message) — gói MONTHLY ($10) lần gửi đầu [UI-REGISTER-0187]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 187 |
| 2 | **ID/Mã kiểm thử** | UI-REGISTER-0187 |
| 3 | **Tên kiểm thử** | Xử lý lỗi /register HTTP 200 (success=false không có message) — gói MONTHLY ($10) lần gửi đầu [UI-REGISTER-0187] |
| 4 | **Mô tả kiểm thử** | Kiểm tra xử lý phản hồi lỗi từ POST /api/auth/register trong ngữ cảnh gói MONTHLY ($10) lần gửi đầu. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite dev/preview build qua API Gateway (:8080) hoặc MSW/axios mock cô lập; localStorage sạch trước mỗi case; cookie HttpOnly refresh token bật withCredentials: true; viewport chuẩn 1280x800 (và 360x800 cho responsive). |
| 6 | **Các bước thực hiện** | 1. Mở /register (planType=MONTHLY) và điền đầy đủ form.<br>2. Mock phản hồi lỗi HTTP 200 từ /api/auth/register.<br>3. Nhấn Complete Registration & Pay (và sửa thử lại nếu là kịch bản retry).<br>4. Kiểm tra alert role='alert', nút loading, location.state và localStorage. |
| 7 | **Dữ liệu để kiểm thử** | HTTP 200; message='success=false không có message'; planType=MONTHLY |
| 8 | **Kết quả mong đợi** | Hiển thị fallback 'Registration failed.'. localStorage không có jamesthew_token; Amount due giữ $10.00 USD và thẻ Monthly Pass vẫn giữ aria-pressed='true'. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RegisterPage.jsx, AuthContext.jsx, api.js. |

### 188. UI-REGISTER-0188 — Xử lý lỗi /register HTTP 200 (success=false không có message) — gặp lỗi rồi sửa dữ liệu hợp lệ và submit lại thành công (201) [UI-REGISTER-0188]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 188 |
| 2 | **ID/Mã kiểm thử** | UI-REGISTER-0188 |
| 3 | **Tên kiểm thử** | Xử lý lỗi /register HTTP 200 (success=false không có message) — gặp lỗi rồi sửa dữ liệu hợp lệ và submit lại thành công (201) [UI-REGISTER-0188] |
| 4 | **Mô tả kiểm thử** | Kiểm tra xử lý phản hồi lỗi từ POST /api/auth/register trong ngữ cảnh gặp lỗi rồi sửa dữ liệu hợp lệ và submit lại thành công (201). |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite dev/preview build qua API Gateway (:8080) hoặc MSW/axios mock cô lập; localStorage sạch trước mỗi case; cookie HttpOnly refresh token bật withCredentials: true; viewport chuẩn 1280x800 (và 360x800 cho responsive). |
| 6 | **Các bước thực hiện** | 1. Mở /register (attempt1=error -> fix input -> attempt2=201) và điền đầy đủ form.<br>2. Mock phản hồi lỗi HTTP 200 từ /api/auth/register.<br>3. Nhấn Complete Registration & Pay (và sửa thử lại nếu là kịch bản retry).<br>4. Kiểm tra alert role='alert', nút loading, location.state và localStorage. |
| 7 | **Dữ liệu để kiểm thử** | HTTP 200; message='success=false không có message'; attempt1=error -> fix input -> attempt2=201 |
| 8 | **Kết quả mong đợi** | Hiển thị fallback 'Registration failed.'. Lần 1 chặn đăng nhập và báo lỗi đúng như trên; lần 2 xóa sạch alert-danger, nhận 201 Created, lưu jamesthew_token và điều hướng thành công. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RegisterPage.jsx, AuthContext.jsx, api.js. |

### 189. UI-REGISTER-0189 — Xử lý lỗi /register HTTP 200 (success=false không có message) — đi từ trang bài viết trả phí (state.from='/recipes/502') [UI-REGISTER-0189]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 189 |
| 2 | **ID/Mã kiểm thử** | UI-REGISTER-0189 |
| 3 | **Tên kiểm thử** | Xử lý lỗi /register HTTP 200 (success=false không có message) — đi từ trang bài viết trả phí (state.from='/recipes/502') [UI-REGISTER-0189] |
| 4 | **Mô tả kiểm thử** | Kiểm tra xử lý phản hồi lỗi từ POST /api/auth/register trong ngữ cảnh đi từ trang bài viết trả phí (state.from='/recipes/502'). |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite dev/preview build qua API Gateway (:8080) hoặc MSW/axios mock cô lập; localStorage sạch trước mỗi case; cookie HttpOnly refresh token bật withCredentials: true; viewport chuẩn 1280x800 (và 360x800 cho responsive). |
| 6 | **Các bước thực hiện** | 1. Mở /register (state.from=/recipes/502) và điền đầy đủ form.<br>2. Mock phản hồi lỗi HTTP 200 từ /api/auth/register.<br>3. Nhấn Complete Registration & Pay (và sửa thử lại nếu là kịch bản retry).<br>4. Kiểm tra alert role='alert', nút loading, location.state và localStorage. |
| 7 | **Dữ liệu để kiểm thử** | HTTP 200; message='success=false không có message'; state.from=/recipes/502 |
| 8 | **Kết quả mong đợi** | Hiển thị fallback 'Registration failed.'. localStorage không có jamesthew_token; location.state.from='/recipes/502' không bị mất sau lần submit lỗi. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RegisterPage.jsx, AuthContext.jsx, api.js. |

### 190. UI-REGISTER-0190 — Xử lý lỗi /register HTTP 200 (success=false không có message) — trên khung nhìn hẹp Mobile 360x800 [UI-REGISTER-0190]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 190 |
| 2 | **ID/Mã kiểm thử** | UI-REGISTER-0190 |
| 3 | **Tên kiểm thử** | Xử lý lỗi /register HTTP 200 (success=false không có message) — trên khung nhìn hẹp Mobile 360x800 [UI-REGISTER-0190] |
| 4 | **Mô tả kiểm thử** | Kiểm tra xử lý phản hồi lỗi từ POST /api/auth/register trong ngữ cảnh trên khung nhìn hẹp Mobile 360x800. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite dev/preview build qua API Gateway (:8080) hoặc MSW/axios mock cô lập; localStorage sạch trước mỗi case; cookie HttpOnly refresh token bật withCredentials: true; viewport chuẩn 1280x800 (và 360x800 cho responsive). |
| 6 | **Các bước thực hiện** | 1. Mở /register (viewport=360x800) và điền đầy đủ form.<br>2. Mock phản hồi lỗi HTTP 200 từ /api/auth/register.<br>3. Nhấn Complete Registration & Pay (và sửa thử lại nếu là kịch bản retry).<br>4. Kiểm tra alert role='alert', nút loading, location.state và localStorage. |
| 7 | **Dữ liệu để kiểm thử** | HTTP 200; message='success=false không có message'; viewport=360x800 |
| 8 | **Kết quả mong đợi** | Hiển thị fallback 'Registration failed.'. localStorage không có jamesthew_token; khung role='alert' hiển thị rõ không gây cuộn ngang hay che nút Pay. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RegisterPage.jsx, AuthContext.jsx, api.js. |

### 191. UI-REGISTER-0191 — Xử lý lỗi /register HTTP 0 (Network offline (ERR_NETWORK)) — gói YEARLY ($100) lần gửi đầu [UI-REGISTER-0191]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 191 |
| 2 | **ID/Mã kiểm thử** | UI-REGISTER-0191 |
| 3 | **Tên kiểm thử** | Xử lý lỗi /register HTTP 0 (Network offline (ERR_NETWORK)) — gói YEARLY ($100) lần gửi đầu [UI-REGISTER-0191] |
| 4 | **Mô tả kiểm thử** | Kiểm tra xử lý phản hồi lỗi từ POST /api/auth/register trong ngữ cảnh gói YEARLY ($100) lần gửi đầu. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite dev/preview build qua API Gateway (:8080) hoặc MSW/axios mock cô lập; localStorage sạch trước mỗi case; cookie HttpOnly refresh token bật withCredentials: true; viewport chuẩn 1280x800 (và 360x800 cho responsive). |
| 6 | **Các bước thực hiện** | 1. Mở /register (planType=YEARLY) và điền đầy đủ form.<br>2. Mock phản hồi lỗi HTTP 0 từ /api/auth/register.<br>3. Nhấn Complete Registration & Pay (và sửa thử lại nếu là kịch bản retry).<br>4. Kiểm tra alert role='alert', nút loading, location.state và localStorage. |
| 7 | **Dữ liệu để kiểm thử** | HTTP 0; message='Network offline (ERR_NETWORK)'; planType=YEARLY |
| 8 | **Kết quả mong đợi** | Tắt loading, hiển thị fallback 'Registration failed. Please check your information.'. localStorage không có jamesthew_token; Amount due giữ $100.00 USD và form cho phép sửa lại. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RegisterPage.jsx, AuthContext.jsx, api.js. |

### 192. UI-REGISTER-0192 — Xử lý lỗi /register HTTP 0 (Network offline (ERR_NETWORK)) — gói MONTHLY ($10) lần gửi đầu [UI-REGISTER-0192]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 192 |
| 2 | **ID/Mã kiểm thử** | UI-REGISTER-0192 |
| 3 | **Tên kiểm thử** | Xử lý lỗi /register HTTP 0 (Network offline (ERR_NETWORK)) — gói MONTHLY ($10) lần gửi đầu [UI-REGISTER-0192] |
| 4 | **Mô tả kiểm thử** | Kiểm tra xử lý phản hồi lỗi từ POST /api/auth/register trong ngữ cảnh gói MONTHLY ($10) lần gửi đầu. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite dev/preview build qua API Gateway (:8080) hoặc MSW/axios mock cô lập; localStorage sạch trước mỗi case; cookie HttpOnly refresh token bật withCredentials: true; viewport chuẩn 1280x800 (và 360x800 cho responsive). |
| 6 | **Các bước thực hiện** | 1. Mở /register (planType=MONTHLY) và điền đầy đủ form.<br>2. Mock phản hồi lỗi HTTP 0 từ /api/auth/register.<br>3. Nhấn Complete Registration & Pay (và sửa thử lại nếu là kịch bản retry).<br>4. Kiểm tra alert role='alert', nút loading, location.state và localStorage. |
| 7 | **Dữ liệu để kiểm thử** | HTTP 0; message='Network offline (ERR_NETWORK)'; planType=MONTHLY |
| 8 | **Kết quả mong đợi** | Tắt loading, hiển thị fallback 'Registration failed. Please check your information.'. localStorage không có jamesthew_token; Amount due giữ $10.00 USD và thẻ Monthly Pass vẫn giữ aria-pressed='true'. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RegisterPage.jsx, AuthContext.jsx, api.js. |

### 193. UI-REGISTER-0193 — Xử lý lỗi /register HTTP 0 (Network offline (ERR_NETWORK)) — gặp lỗi rồi sửa dữ liệu hợp lệ và submit lại thành công (201) [UI-REGISTER-0193]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 193 |
| 2 | **ID/Mã kiểm thử** | UI-REGISTER-0193 |
| 3 | **Tên kiểm thử** | Xử lý lỗi /register HTTP 0 (Network offline (ERR_NETWORK)) — gặp lỗi rồi sửa dữ liệu hợp lệ và submit lại thành công (201) [UI-REGISTER-0193] |
| 4 | **Mô tả kiểm thử** | Kiểm tra xử lý phản hồi lỗi từ POST /api/auth/register trong ngữ cảnh gặp lỗi rồi sửa dữ liệu hợp lệ và submit lại thành công (201). |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite dev/preview build qua API Gateway (:8080) hoặc MSW/axios mock cô lập; localStorage sạch trước mỗi case; cookie HttpOnly refresh token bật withCredentials: true; viewport chuẩn 1280x800 (và 360x800 cho responsive). |
| 6 | **Các bước thực hiện** | 1. Mở /register (attempt1=error -> fix input -> attempt2=201) và điền đầy đủ form.<br>2. Mock phản hồi lỗi HTTP 0 từ /api/auth/register.<br>3. Nhấn Complete Registration & Pay (và sửa thử lại nếu là kịch bản retry).<br>4. Kiểm tra alert role='alert', nút loading, location.state và localStorage. |
| 7 | **Dữ liệu để kiểm thử** | HTTP 0; message='Network offline (ERR_NETWORK)'; attempt1=error -> fix input -> attempt2=201 |
| 8 | **Kết quả mong đợi** | Tắt loading, hiển thị fallback 'Registration failed. Please check your information.'. Lần 1 chặn đăng nhập và báo lỗi đúng như trên; lần 2 xóa sạch alert-danger, nhận 201 Created, lưu jamesthew_token và điều hướng thành công. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RegisterPage.jsx, AuthContext.jsx, api.js. |

### 194. UI-REGISTER-0194 — Xử lý lỗi /register HTTP 0 (Network offline (ERR_NETWORK)) — đi từ trang bài viết trả phí (state.from='/recipes/502') [UI-REGISTER-0194]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 194 |
| 2 | **ID/Mã kiểm thử** | UI-REGISTER-0194 |
| 3 | **Tên kiểm thử** | Xử lý lỗi /register HTTP 0 (Network offline (ERR_NETWORK)) — đi từ trang bài viết trả phí (state.from='/recipes/502') [UI-REGISTER-0194] |
| 4 | **Mô tả kiểm thử** | Kiểm tra xử lý phản hồi lỗi từ POST /api/auth/register trong ngữ cảnh đi từ trang bài viết trả phí (state.from='/recipes/502'). |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite dev/preview build qua API Gateway (:8080) hoặc MSW/axios mock cô lập; localStorage sạch trước mỗi case; cookie HttpOnly refresh token bật withCredentials: true; viewport chuẩn 1280x800 (và 360x800 cho responsive). |
| 6 | **Các bước thực hiện** | 1. Mở /register (state.from=/recipes/502) và điền đầy đủ form.<br>2. Mock phản hồi lỗi HTTP 0 từ /api/auth/register.<br>3. Nhấn Complete Registration & Pay (và sửa thử lại nếu là kịch bản retry).<br>4. Kiểm tra alert role='alert', nút loading, location.state và localStorage. |
| 7 | **Dữ liệu để kiểm thử** | HTTP 0; message='Network offline (ERR_NETWORK)'; state.from=/recipes/502 |
| 8 | **Kết quả mong đợi** | Tắt loading, hiển thị fallback 'Registration failed. Please check your information.'. localStorage không có jamesthew_token; location.state.from='/recipes/502' không bị mất sau lần submit lỗi. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RegisterPage.jsx, AuthContext.jsx, api.js. |

### 195. UI-REGISTER-0195 — Xử lý lỗi /register HTTP 0 (Network offline (ERR_NETWORK)) — trên khung nhìn hẹp Mobile 360x800 [UI-REGISTER-0195]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 195 |
| 2 | **ID/Mã kiểm thử** | UI-REGISTER-0195 |
| 3 | **Tên kiểm thử** | Xử lý lỗi /register HTTP 0 (Network offline (ERR_NETWORK)) — trên khung nhìn hẹp Mobile 360x800 [UI-REGISTER-0195] |
| 4 | **Mô tả kiểm thử** | Kiểm tra xử lý phản hồi lỗi từ POST /api/auth/register trong ngữ cảnh trên khung nhìn hẹp Mobile 360x800. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite dev/preview build qua API Gateway (:8080) hoặc MSW/axios mock cô lập; localStorage sạch trước mỗi case; cookie HttpOnly refresh token bật withCredentials: true; viewport chuẩn 1280x800 (và 360x800 cho responsive). |
| 6 | **Các bước thực hiện** | 1. Mở /register (viewport=360x800) và điền đầy đủ form.<br>2. Mock phản hồi lỗi HTTP 0 từ /api/auth/register.<br>3. Nhấn Complete Registration & Pay (và sửa thử lại nếu là kịch bản retry).<br>4. Kiểm tra alert role='alert', nút loading, location.state và localStorage. |
| 7 | **Dữ liệu để kiểm thử** | HTTP 0; message='Network offline (ERR_NETWORK)'; viewport=360x800 |
| 8 | **Kết quả mong đợi** | Tắt loading, hiển thị fallback 'Registration failed. Please check your information.'. localStorage không có jamesthew_token; khung role='alert' hiển thị rõ không gây cuộn ngang hay che nút Pay. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RegisterPage.jsx, AuthContext.jsx, api.js. |

### 196. UI-REGISTER-0196 — Xử lý lỗi /register HTTP 500 (Payment succeeded but profile persistence failed (partial flow)) — gói YEARLY ($100) lần gửi đầu [UI-REGISTER-0196]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 196 |
| 2 | **ID/Mã kiểm thử** | UI-REGISTER-0196 |
| 3 | **Tên kiểm thử** | Xử lý lỗi /register HTTP 500 (Payment succeeded but profile persistence failed (partial flow)) — gói YEARLY ($100) lần gửi đầu [UI-REGISTER-0196] |
| 4 | **Mô tả kiểm thử** | Kiểm tra xử lý phản hồi lỗi từ POST /api/auth/register trong ngữ cảnh gói YEARLY ($100) lần gửi đầu. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite dev/preview build qua API Gateway (:8080) hoặc MSW/axios mock cô lập; localStorage sạch trước mỗi case; cookie HttpOnly refresh token bật withCredentials: true; viewport chuẩn 1280x800 (và 360x800 cho responsive). |
| 6 | **Các bước thực hiện** | 1. Mở /register (planType=YEARLY) và điền đầy đủ form.<br>2. Mock phản hồi lỗi HTTP 500 từ /api/auth/register.<br>3. Nhấn Complete Registration & Pay (và sửa thử lại nếu là kịch bản retry).<br>4. Kiểm tra alert role='alert', nút loading, location.state và localStorage. |
| 7 | **Dữ liệu để kiểm thử** | HTTP 500; message='Payment succeeded but profile persistence failed (partial flow)'; planType=YEARLY |
| 8 | **Kết quả mong đợi** | Hiển thị thông báo lỗi & hướng dẫn liên hệ/thử lại; KHÔNG hiển thị trạng thái Member Active giả. localStorage không có jamesthew_token; Amount due giữ $100.00 USD và form cho phép sửa lại. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RegisterPage.jsx, AuthContext.jsx, api.js. |

### 197. UI-REGISTER-0197 — Xử lý lỗi /register HTTP 500 (Payment succeeded but profile persistence failed (partial flow)) — gói MONTHLY ($10) lần gửi đầu [UI-REGISTER-0197]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 197 |
| 2 | **ID/Mã kiểm thử** | UI-REGISTER-0197 |
| 3 | **Tên kiểm thử** | Xử lý lỗi /register HTTP 500 (Payment succeeded but profile persistence failed (partial flow)) — gói MONTHLY ($10) lần gửi đầu [UI-REGISTER-0197] |
| 4 | **Mô tả kiểm thử** | Kiểm tra xử lý phản hồi lỗi từ POST /api/auth/register trong ngữ cảnh gói MONTHLY ($10) lần gửi đầu. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite dev/preview build qua API Gateway (:8080) hoặc MSW/axios mock cô lập; localStorage sạch trước mỗi case; cookie HttpOnly refresh token bật withCredentials: true; viewport chuẩn 1280x800 (và 360x800 cho responsive). |
| 6 | **Các bước thực hiện** | 1. Mở /register (planType=MONTHLY) và điền đầy đủ form.<br>2. Mock phản hồi lỗi HTTP 500 từ /api/auth/register.<br>3. Nhấn Complete Registration & Pay (và sửa thử lại nếu là kịch bản retry).<br>4. Kiểm tra alert role='alert', nút loading, location.state và localStorage. |
| 7 | **Dữ liệu để kiểm thử** | HTTP 500; message='Payment succeeded but profile persistence failed (partial flow)'; planType=MONTHLY |
| 8 | **Kết quả mong đợi** | Hiển thị thông báo lỗi & hướng dẫn liên hệ/thử lại; KHÔNG hiển thị trạng thái Member Active giả. localStorage không có jamesthew_token; Amount due giữ $10.00 USD và thẻ Monthly Pass vẫn giữ aria-pressed='true'. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RegisterPage.jsx, AuthContext.jsx, api.js. |

### 198. UI-REGISTER-0198 — Xử lý lỗi /register HTTP 500 (Payment succeeded but profile persistence failed (partial flow)) — gặp lỗi rồi sửa dữ liệu hợp lệ và submit lại thành công (201) [UI-REGISTER-0198]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 198 |
| 2 | **ID/Mã kiểm thử** | UI-REGISTER-0198 |
| 3 | **Tên kiểm thử** | Xử lý lỗi /register HTTP 500 (Payment succeeded but profile persistence failed (partial flow)) — gặp lỗi rồi sửa dữ liệu hợp lệ và submit lại thành công (201) [UI-REGISTER-0198] |
| 4 | **Mô tả kiểm thử** | Kiểm tra xử lý phản hồi lỗi từ POST /api/auth/register trong ngữ cảnh gặp lỗi rồi sửa dữ liệu hợp lệ và submit lại thành công (201). |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite dev/preview build qua API Gateway (:8080) hoặc MSW/axios mock cô lập; localStorage sạch trước mỗi case; cookie HttpOnly refresh token bật withCredentials: true; viewport chuẩn 1280x800 (và 360x800 cho responsive). |
| 6 | **Các bước thực hiện** | 1. Mở /register (attempt1=error -> fix input -> attempt2=201) và điền đầy đủ form.<br>2. Mock phản hồi lỗi HTTP 500 từ /api/auth/register.<br>3. Nhấn Complete Registration & Pay (và sửa thử lại nếu là kịch bản retry).<br>4. Kiểm tra alert role='alert', nút loading, location.state và localStorage. |
| 7 | **Dữ liệu để kiểm thử** | HTTP 500; message='Payment succeeded but profile persistence failed (partial flow)'; attempt1=error -> fix input -> attempt2=201 |
| 8 | **Kết quả mong đợi** | Hiển thị thông báo lỗi & hướng dẫn liên hệ/thử lại; KHÔNG hiển thị trạng thái Member Active giả. Lần 1 chặn đăng nhập và báo lỗi đúng như trên; lần 2 xóa sạch alert-danger, nhận 201 Created, lưu jamesthew_token và điều hướng thành công. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RegisterPage.jsx, AuthContext.jsx, api.js. |

### 199. UI-REGISTER-0199 — Xử lý lỗi /register HTTP 500 (Payment succeeded but profile persistence failed (partial flow)) — đi từ trang bài viết trả phí (state.from='/recipes/502') [UI-REGISTER-0199]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 199 |
| 2 | **ID/Mã kiểm thử** | UI-REGISTER-0199 |
| 3 | **Tên kiểm thử** | Xử lý lỗi /register HTTP 500 (Payment succeeded but profile persistence failed (partial flow)) — đi từ trang bài viết trả phí (state.from='/recipes/502') [UI-REGISTER-0199] |
| 4 | **Mô tả kiểm thử** | Kiểm tra xử lý phản hồi lỗi từ POST /api/auth/register trong ngữ cảnh đi từ trang bài viết trả phí (state.from='/recipes/502'). |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite dev/preview build qua API Gateway (:8080) hoặc MSW/axios mock cô lập; localStorage sạch trước mỗi case; cookie HttpOnly refresh token bật withCredentials: true; viewport chuẩn 1280x800 (và 360x800 cho responsive). |
| 6 | **Các bước thực hiện** | 1. Mở /register (state.from=/recipes/502) và điền đầy đủ form.<br>2. Mock phản hồi lỗi HTTP 500 từ /api/auth/register.<br>3. Nhấn Complete Registration & Pay (và sửa thử lại nếu là kịch bản retry).<br>4. Kiểm tra alert role='alert', nút loading, location.state và localStorage. |
| 7 | **Dữ liệu để kiểm thử** | HTTP 500; message='Payment succeeded but profile persistence failed (partial flow)'; state.from=/recipes/502 |
| 8 | **Kết quả mong đợi** | Hiển thị thông báo lỗi & hướng dẫn liên hệ/thử lại; KHÔNG hiển thị trạng thái Member Active giả. localStorage không có jamesthew_token; location.state.from='/recipes/502' không bị mất sau lần submit lỗi. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RegisterPage.jsx, AuthContext.jsx, api.js. |

### 200. UI-REGISTER-0200 — Xử lý lỗi /register HTTP 500 (Payment succeeded but profile persistence failed (partial flow)) — trên khung nhìn hẹp Mobile 360x800 [UI-REGISTER-0200]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 200 |
| 2 | **ID/Mã kiểm thử** | UI-REGISTER-0200 |
| 3 | **Tên kiểm thử** | Xử lý lỗi /register HTTP 500 (Payment succeeded but profile persistence failed (partial flow)) — trên khung nhìn hẹp Mobile 360x800 [UI-REGISTER-0200] |
| 4 | **Mô tả kiểm thử** | Kiểm tra xử lý phản hồi lỗi từ POST /api/auth/register trong ngữ cảnh trên khung nhìn hẹp Mobile 360x800. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite dev/preview build qua API Gateway (:8080) hoặc MSW/axios mock cô lập; localStorage sạch trước mỗi case; cookie HttpOnly refresh token bật withCredentials: true; viewport chuẩn 1280x800 (và 360x800 cho responsive). |
| 6 | **Các bước thực hiện** | 1. Mở /register (viewport=360x800) và điền đầy đủ form.<br>2. Mock phản hồi lỗi HTTP 500 từ /api/auth/register.<br>3. Nhấn Complete Registration & Pay (và sửa thử lại nếu là kịch bản retry).<br>4. Kiểm tra alert role='alert', nút loading, location.state và localStorage. |
| 7 | **Dữ liệu để kiểm thử** | HTTP 500; message='Payment succeeded but profile persistence failed (partial flow)'; viewport=360x800 |
| 8 | **Kết quả mong đợi** | Hiển thị thông báo lỗi & hướng dẫn liên hệ/thử lại; KHÔNG hiển thị trạng thái Member Active giả. localStorage không có jamesthew_token; khung role='alert' hiển thị rõ không gây cuộn ngang hay che nút Pay. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RegisterPage.jsx, AuthContext.jsx, api.js. |

### 201. UI-REGISTER-0201 — UX & A11y /register [trạng thái khởi tạo mặc định (gói YEARLY chưa tương tác)]: Tất cả 10 trường input trên /register đều có thẻ <label htmlFor> khớp chính xác id [UI-REGISTER-0201]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 201 |
| 2 | **ID/Mã kiểm thử** | UI-REGISTER-0201 |
| 3 | **Tên kiểm thử** | UX & A11y /register [trạng thái khởi tạo mặc định (gói YEARLY chưa tương tác)]: Tất cả 10 trường input trên /register đều có thẻ <label htmlFor> khớp chính xác id [UI-REGISTER-0201] |
| 4 | **Mô tả kiểm thử** | Xác minh chất lượng trải nghiệm và khả năng tiếp cận trang /register (trạng thái khởi tạo mặc định (gói YEARLY chưa tương tác)). |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite dev/preview build qua API Gateway (:8080) hoặc MSW/axios mock cô lập; localStorage sạch trước mỗi case; cookie HttpOnly refresh token bật withCredentials: true; viewport chuẩn 1280x800 (và 360x800 cho responsive). |
| 6 | **Các bước thực hiện** | 1. Mở /register ở trạng thái 'initial state YEARLY'.<br>2. Thực hiện thao tác kiểm thử: Kiểm tra #reg-fullname, #reg-username, #reg-email, #reg-phone, #reg-password, #reg-confirm, #pay-name, #pay-number, #pay-expiry, #pay-cvv.<br>3. Kiểm tra DOM, accessibility tree và bố cục hiển thị. |
| 7 | **Dữ liệu để kiểm thử** | Kiểm tra #reg-fullname, #reg-username, #reg-email, #reg-phone, #reg-password, #reg-confirm, #pay-name, #pay-number, #pay-expiry, #pay-cvv; state=initial state YEARLY |
| 8 | **Kết quả mong đợi** | 10/10 input có accessible name chuẩn khi truy vấn theo role/label (Testing Library getByLabelText). Kiểm chứng ngay sau mount lần đầu, 0 cảnh báo console hay lệch ARIA state. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RegisterPage.jsx, AuthContext.jsx, api.js. |

### 202. UI-REGISTER-0202 — UX & A11y /register [sau khi chuyển sang gói MONTHLY và bật hiển thị mật khẩu (Show password)]: Tất cả 10 trường input trên /register đều có thẻ <label htmlFor> khớp chính xác id [UI-REGISTER-0202]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 202 |
| 2 | **ID/Mã kiểm thử** | UI-REGISTER-0202 |
| 3 | **Tên kiểm thử** | UX & A11y /register [sau khi chuyển sang gói MONTHLY và bật hiển thị mật khẩu (Show password)]: Tất cả 10 trường input trên /register đều có thẻ <label htmlFor> khớp chính xác id [UI-REGISTER-0202] |
| 4 | **Mô tả kiểm thử** | Xác minh chất lượng trải nghiệm và khả năng tiếp cận trang /register (sau khi chuyển sang gói MONTHLY và bật hiển thị mật khẩu (Show password)). |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite dev/preview build qua API Gateway (:8080) hoặc MSW/axios mock cô lập; localStorage sạch trước mỗi case; cookie HttpOnly refresh token bật withCredentials: true; viewport chuẩn 1280x800 (và 360x800 cho responsive). |
| 6 | **Các bước thực hiện** | 1. Mở /register ở trạng thái 'planType=MONTHLY; showPassword=true'.<br>2. Thực hiện thao tác kiểm thử: Kiểm tra #reg-fullname, #reg-username, #reg-email, #reg-phone, #reg-password, #reg-confirm, #pay-name, #pay-number, #pay-expiry, #pay-cvv.<br>3. Kiểm tra DOM, accessibility tree và bố cục hiển thị. |
| 7 | **Dữ liệu để kiểm thử** | Kiểm tra #reg-fullname, #reg-username, #reg-email, #reg-phone, #reg-password, #reg-confirm, #pay-name, #pay-number, #pay-expiry, #pay-cvv; state=planType=MONTHLY; showPassword=true |
| 8 | **Kết quả mong đợi** | 10/10 input có accessible name chuẩn khi truy vấn theo role/label (Testing Library getByLabelText). Trạng thái aria-pressed='true' trên Monthly và aria-label='Hide password' đồng bộ chính xác trong Accessibility Tree. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RegisterPage.jsx, AuthContext.jsx, api.js. |

### 203. UI-REGISTER-0203 — UX & A11y /register [khi form đang hiển thị đồng thời banner location.state.message và khung lỗi role='alert']: Tất cả 10 trường input trên /register đều có thẻ <label htmlFor> khớp chính xác id [UI-REGISTER-0203]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 203 |
| 2 | **ID/Mã kiểm thử** | UI-REGISTER-0203 |
| 3 | **Tên kiểm thử** | UX & A11y /register [khi form đang hiển thị đồng thời banner location.state.message và khung lỗi role='alert']: Tất cả 10 trường input trên /register đều có thẻ <label htmlFor> khớp chính xác id [UI-REGISTER-0203] |
| 4 | **Mô tả kiểm thử** | Xác minh chất lượng trải nghiệm và khả năng tiếp cận trang /register (khi form đang hiển thị đồng thời banner location.state.message và khung lỗi role='alert'). |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite dev/preview build qua API Gateway (:8080) hoặc MSW/axios mock cô lập; localStorage sạch trước mỗi case; cookie HttpOnly refresh token bật withCredentials: true; viewport chuẩn 1280x800 (và 360x800 cho responsive). |
| 6 | **Các bước thực hiện** | 1. Mở /register ở trạng thái 'state.message + validation error active'.<br>2. Thực hiện thao tác kiểm thử: Kiểm tra #reg-fullname, #reg-username, #reg-email, #reg-phone, #reg-password, #reg-confirm, #pay-name, #pay-number, #pay-expiry, #pay-cvv.<br>3. Kiểm tra DOM, accessibility tree và bố cục hiển thị. |
| 7 | **Dữ liệu để kiểm thử** | Kiểm tra #reg-fullname, #reg-username, #reg-email, #reg-phone, #reg-password, #reg-confirm, #pay-name, #pay-number, #pay-expiry, #pay-cvv; state=state.message + validation error active |
| 8 | **Kết quả mong đợi** | 10/10 input có accessible name chuẩn khi truy vấn theo role/label (Testing Library getByLabelText). Cả hai vùng thông báo phân tách rõ (role='status' vs role='alert'), không chồng chéo bố cục. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RegisterPage.jsx, AuthContext.jsx, api.js. |

### 204. UI-REGISTER-0204 — UX & A11y /register [trên Mobile 360x800 với thao tác chạm & bàn phím ảo]: Tất cả 10 trường input trên /register đều có thẻ <label htmlFor> khớp chính xác id [UI-REGISTER-0204]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 204 |
| 2 | **ID/Mã kiểm thử** | UI-REGISTER-0204 |
| 3 | **Tên kiểm thử** | UX & A11y /register [trên Mobile 360x800 với thao tác chạm & bàn phím ảo]: Tất cả 10 trường input trên /register đều có thẻ <label htmlFor> khớp chính xác id [UI-REGISTER-0204] |
| 4 | **Mô tả kiểm thử** | Xác minh chất lượng trải nghiệm và khả năng tiếp cận trang /register (trên Mobile 360x800 với thao tác chạm & bàn phím ảo). |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite dev/preview build qua API Gateway (:8080) hoặc MSW/axios mock cô lập; localStorage sạch trước mỗi case; cookie HttpOnly refresh token bật withCredentials: true; viewport chuẩn 1280x800 (và 360x800 cho responsive). |
| 6 | **Các bước thực hiện** | 1. Mở /register ở trạng thái 'Mobile 360x800 touch'.<br>2. Thực hiện thao tác kiểm thử: Kiểm tra #reg-fullname, #reg-username, #reg-email, #reg-phone, #reg-password, #reg-confirm, #pay-name, #pay-number, #pay-expiry, #pay-cvv.<br>3. Kiểm tra DOM, accessibility tree và bố cục hiển thị. |
| 7 | **Dữ liệu để kiểm thử** | Kiểm tra #reg-fullname, #reg-username, #reg-email, #reg-phone, #reg-password, #reg-confirm, #pay-name, #pay-number, #pay-expiry, #pay-cvv; state=Mobile 360x800 touch |
| 8 | **Kết quả mong đợi** | 10/10 input có accessible name chuẩn khi truy vấn theo role/label (Testing Library getByLabelText). Các cột xếp chồng 1 cột, vùng chạm >= 44px, không tràn ngang scrollWidth <= clientWidth. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RegisterPage.jsx, AuthContext.jsx, api.js. |

### 205. UI-REGISTER-0205 — UX & A11y /register [trên Tablet 768x1024 với prefers-reduced-motion: reduce]: Tất cả 10 trường input trên /register đều có thẻ <label htmlFor> khớp chính xác id [UI-REGISTER-0205]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 205 |
| 2 | **ID/Mã kiểm thử** | UI-REGISTER-0205 |
| 3 | **Tên kiểm thử** | UX & A11y /register [trên Tablet 768x1024 với prefers-reduced-motion: reduce]: Tất cả 10 trường input trên /register đều có thẻ <label htmlFor> khớp chính xác id [UI-REGISTER-0205] |
| 4 | **Mô tả kiểm thử** | Xác minh chất lượng trải nghiệm và khả năng tiếp cận trang /register (trên Tablet 768x1024 với prefers-reduced-motion: reduce). |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite dev/preview build qua API Gateway (:8080) hoặc MSW/axios mock cô lập; localStorage sạch trước mỗi case; cookie HttpOnly refresh token bật withCredentials: true; viewport chuẩn 1280x800 (và 360x800 cho responsive). |
| 6 | **Các bước thực hiện** | 1. Mở /register ở trạng thái 'Tablet 768x1024; reduced-motion'.<br>2. Thực hiện thao tác kiểm thử: Kiểm tra #reg-fullname, #reg-username, #reg-email, #reg-phone, #reg-password, #reg-confirm, #pay-name, #pay-number, #pay-expiry, #pay-cvv.<br>3. Kiểm tra DOM, accessibility tree và bố cục hiển thị. |
| 7 | **Dữ liệu để kiểm thử** | Kiểm tra #reg-fullname, #reg-username, #reg-email, #reg-phone, #reg-password, #reg-confirm, #pay-name, #pay-number, #pay-expiry, #pay-cvv; state=Tablet 768x1024; reduced-motion |
| 8 | **Kết quả mong đợi** | 10/10 input có accessible name chuẩn khi truy vấn theo role/label (Testing Library getByLabelText). Lưới 2 cột col-md-6 cân đối, hiệu ứng chuyển viền tôn trọng reduced-motion. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RegisterPage.jsx, AuthContext.jsx, api.js. |

### 206. UI-REGISTER-0206 — UX & A11y /register [trạng thái khởi tạo mặc định (gói YEARLY chưa tương tác)]: Thứ tự Tab đi tuần tự từ Section I -> Section II (2 nút chọn gói) -> Section III -> nút Pay -> link Sign in [UI-REGISTER-0206]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 206 |
| 2 | **ID/Mã kiểm thử** | UI-REGISTER-0206 |
| 3 | **Tên kiểm thử** | UX & A11y /register [trạng thái khởi tạo mặc định (gói YEARLY chưa tương tác)]: Thứ tự Tab đi tuần tự từ Section I -> Section II (2 nút chọn gói) -> Section III -> nút Pay -> link Sign in [UI-REGISTER-0206] |
| 4 | **Mô tả kiểm thử** | Xác minh chất lượng trải nghiệm và khả năng tiếp cận trang /register (trạng thái khởi tạo mặc định (gói YEARLY chưa tương tác)). |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite dev/preview build qua API Gateway (:8080) hoặc MSW/axios mock cô lập; localStorage sạch trước mỗi case; cookie HttpOnly refresh token bật withCredentials: true; viewport chuẩn 1280x800 (và 360x800 cho responsive). |
| 6 | **Các bước thực hiện** | 1. Mở /register ở trạng thái 'initial state YEARLY'.<br>2. Thực hiện thao tác kiểm thử: Điều hướng toàn bộ trang /register chỉ bằng phím Tab/Shift+Tab.<br>3. Kiểm tra DOM, accessibility tree và bố cục hiển thị. |
| 7 | **Dữ liệu để kiểm thử** | Điều hướng toàn bộ trang /register chỉ bằng phím Tab/Shift+Tab; state=initial state YEARLY |
| 8 | **Kết quả mong đợi** | Thứ tự focus tự nhiên, không bỏ sót điều khiển, không bị kẹt focus. Kiểm chứng ngay sau mount lần đầu, 0 cảnh báo console hay lệch ARIA state. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RegisterPage.jsx, AuthContext.jsx, api.js. |

### 207. UI-REGISTER-0207 — UX & A11y /register [sau khi chuyển sang gói MONTHLY và bật hiển thị mật khẩu (Show password)]: Thứ tự Tab đi tuần tự từ Section I -> Section II (2 nút chọn gói) -> Section III -> nút Pay -> link Sign in [UI-REGISTER-0207]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 207 |
| 2 | **ID/Mã kiểm thử** | UI-REGISTER-0207 |
| 3 | **Tên kiểm thử** | UX & A11y /register [sau khi chuyển sang gói MONTHLY và bật hiển thị mật khẩu (Show password)]: Thứ tự Tab đi tuần tự từ Section I -> Section II (2 nút chọn gói) -> Section III -> nút Pay -> link Sign in [UI-REGISTER-0207] |
| 4 | **Mô tả kiểm thử** | Xác minh chất lượng trải nghiệm và khả năng tiếp cận trang /register (sau khi chuyển sang gói MONTHLY và bật hiển thị mật khẩu (Show password)). |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite dev/preview build qua API Gateway (:8080) hoặc MSW/axios mock cô lập; localStorage sạch trước mỗi case; cookie HttpOnly refresh token bật withCredentials: true; viewport chuẩn 1280x800 (và 360x800 cho responsive). |
| 6 | **Các bước thực hiện** | 1. Mở /register ở trạng thái 'planType=MONTHLY; showPassword=true'.<br>2. Thực hiện thao tác kiểm thử: Điều hướng toàn bộ trang /register chỉ bằng phím Tab/Shift+Tab.<br>3. Kiểm tra DOM, accessibility tree và bố cục hiển thị. |
| 7 | **Dữ liệu để kiểm thử** | Điều hướng toàn bộ trang /register chỉ bằng phím Tab/Shift+Tab; state=planType=MONTHLY; showPassword=true |
| 8 | **Kết quả mong đợi** | Thứ tự focus tự nhiên, không bỏ sót điều khiển, không bị kẹt focus. Trạng thái aria-pressed='true' trên Monthly và aria-label='Hide password' đồng bộ chính xác trong Accessibility Tree. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RegisterPage.jsx, AuthContext.jsx, api.js. |

### 208. UI-REGISTER-0208 — UX & A11y /register [khi form đang hiển thị đồng thời banner location.state.message và khung lỗi role='alert']: Thứ tự Tab đi tuần tự từ Section I -> Section II (2 nút chọn gói) -> Section III -> nút Pay -> link Sign in [UI-REGISTER-0208]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 208 |
| 2 | **ID/Mã kiểm thử** | UI-REGISTER-0208 |
| 3 | **Tên kiểm thử** | UX & A11y /register [khi form đang hiển thị đồng thời banner location.state.message và khung lỗi role='alert']: Thứ tự Tab đi tuần tự từ Section I -> Section II (2 nút chọn gói) -> Section III -> nút Pay -> link Sign in [UI-REGISTER-0208] |
| 4 | **Mô tả kiểm thử** | Xác minh chất lượng trải nghiệm và khả năng tiếp cận trang /register (khi form đang hiển thị đồng thời banner location.state.message và khung lỗi role='alert'). |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite dev/preview build qua API Gateway (:8080) hoặc MSW/axios mock cô lập; localStorage sạch trước mỗi case; cookie HttpOnly refresh token bật withCredentials: true; viewport chuẩn 1280x800 (và 360x800 cho responsive). |
| 6 | **Các bước thực hiện** | 1. Mở /register ở trạng thái 'state.message + validation error active'.<br>2. Thực hiện thao tác kiểm thử: Điều hướng toàn bộ trang /register chỉ bằng phím Tab/Shift+Tab.<br>3. Kiểm tra DOM, accessibility tree và bố cục hiển thị. |
| 7 | **Dữ liệu để kiểm thử** | Điều hướng toàn bộ trang /register chỉ bằng phím Tab/Shift+Tab; state=state.message + validation error active |
| 8 | **Kết quả mong đợi** | Thứ tự focus tự nhiên, không bỏ sót điều khiển, không bị kẹt focus. Cả hai vùng thông báo phân tách rõ (role='status' vs role='alert'), không chồng chéo bố cục. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RegisterPage.jsx, AuthContext.jsx, api.js. |

### 209. UI-REGISTER-0209 — UX & A11y /register [trên Mobile 360x800 với thao tác chạm & bàn phím ảo]: Thứ tự Tab đi tuần tự từ Section I -> Section II (2 nút chọn gói) -> Section III -> nút Pay -> link Sign in [UI-REGISTER-0209]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 209 |
| 2 | **ID/Mã kiểm thử** | UI-REGISTER-0209 |
| 3 | **Tên kiểm thử** | UX & A11y /register [trên Mobile 360x800 với thao tác chạm & bàn phím ảo]: Thứ tự Tab đi tuần tự từ Section I -> Section II (2 nút chọn gói) -> Section III -> nút Pay -> link Sign in [UI-REGISTER-0209] |
| 4 | **Mô tả kiểm thử** | Xác minh chất lượng trải nghiệm và khả năng tiếp cận trang /register (trên Mobile 360x800 với thao tác chạm & bàn phím ảo). |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite dev/preview build qua API Gateway (:8080) hoặc MSW/axios mock cô lập; localStorage sạch trước mỗi case; cookie HttpOnly refresh token bật withCredentials: true; viewport chuẩn 1280x800 (và 360x800 cho responsive). |
| 6 | **Các bước thực hiện** | 1. Mở /register ở trạng thái 'Mobile 360x800 touch'.<br>2. Thực hiện thao tác kiểm thử: Điều hướng toàn bộ trang /register chỉ bằng phím Tab/Shift+Tab.<br>3. Kiểm tra DOM, accessibility tree và bố cục hiển thị. |
| 7 | **Dữ liệu để kiểm thử** | Điều hướng toàn bộ trang /register chỉ bằng phím Tab/Shift+Tab; state=Mobile 360x800 touch |
| 8 | **Kết quả mong đợi** | Thứ tự focus tự nhiên, không bỏ sót điều khiển, không bị kẹt focus. Các cột xếp chồng 1 cột, vùng chạm >= 44px, không tràn ngang scrollWidth <= clientWidth. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RegisterPage.jsx, AuthContext.jsx, api.js. |

### 210. UI-REGISTER-0210 — UX & A11y /register [trên Tablet 768x1024 với prefers-reduced-motion: reduce]: Thứ tự Tab đi tuần tự từ Section I -> Section II (2 nút chọn gói) -> Section III -> nút Pay -> link Sign in [UI-REGISTER-0210]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 210 |
| 2 | **ID/Mã kiểm thử** | UI-REGISTER-0210 |
| 3 | **Tên kiểm thử** | UX & A11y /register [trên Tablet 768x1024 với prefers-reduced-motion: reduce]: Thứ tự Tab đi tuần tự từ Section I -> Section II (2 nút chọn gói) -> Section III -> nút Pay -> link Sign in [UI-REGISTER-0210] |
| 4 | **Mô tả kiểm thử** | Xác minh chất lượng trải nghiệm và khả năng tiếp cận trang /register (trên Tablet 768x1024 với prefers-reduced-motion: reduce). |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite dev/preview build qua API Gateway (:8080) hoặc MSW/axios mock cô lập; localStorage sạch trước mỗi case; cookie HttpOnly refresh token bật withCredentials: true; viewport chuẩn 1280x800 (và 360x800 cho responsive). |
| 6 | **Các bước thực hiện** | 1. Mở /register ở trạng thái 'Tablet 768x1024; reduced-motion'.<br>2. Thực hiện thao tác kiểm thử: Điều hướng toàn bộ trang /register chỉ bằng phím Tab/Shift+Tab.<br>3. Kiểm tra DOM, accessibility tree và bố cục hiển thị. |
| 7 | **Dữ liệu để kiểm thử** | Điều hướng toàn bộ trang /register chỉ bằng phím Tab/Shift+Tab; state=Tablet 768x1024; reduced-motion |
| 8 | **Kết quả mong đợi** | Thứ tự focus tự nhiên, không bỏ sót điều khiển, không bị kẹt focus. Lưới 2 cột col-md-6 cân đối, hiệu ứng chuyển viền tôn trọng reduced-motion. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RegisterPage.jsx, AuthContext.jsx, api.js. |

### 211. UI-REGISTER-0211 — UX & A11y /register [trạng thái khởi tạo mặc định (gói YEARLY chưa tương tác)]: Đọc màn hình (Screen Reader) thông báo lỗi qua role='alert' khi validation thất bại [UI-REGISTER-0211]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 211 |
| 2 | **ID/Mã kiểm thử** | UI-REGISTER-0211 |
| 3 | **Tên kiểm thử** | UX & A11y /register [trạng thái khởi tạo mặc định (gói YEARLY chưa tương tác)]: Đọc màn hình (Screen Reader) thông báo lỗi qua role='alert' khi validation thất bại [UI-REGISTER-0211] |
| 4 | **Mô tả kiểm thử** | Xác minh chất lượng trải nghiệm và khả năng tiếp cận trang /register (trạng thái khởi tạo mặc định (gói YEARLY chưa tương tác)). |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite dev/preview build qua API Gateway (:8080) hoặc MSW/axios mock cô lập; localStorage sạch trước mỗi case; cookie HttpOnly refresh token bật withCredentials: true; viewport chuẩn 1280x800 (và 360x800 cho responsive). |
| 6 | **Các bước thực hiện** | 1. Mở /register ở trạng thái 'initial state YEARLY'.<br>2. Thực hiện thao tác kiểm thử: Submit thiếu CVV -> kiểm tra DOM alert-danger.<br>3. Kiểm tra DOM, accessibility tree và bố cục hiển thị. |
| 7 | **Dữ liệu để kiểm thử** | Submit thiếu CVV -> kiểm tra DOM alert-danger; state=initial state YEARLY |
| 8 | **Kết quả mong đợi** | Phần tử alert có role='alert', công cụ hỗ trợ đọc ngay lỗi 'Please complete all payment details.'. Kiểm chứng ngay sau mount lần đầu, 0 cảnh báo console hay lệch ARIA state. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RegisterPage.jsx, AuthContext.jsx, api.js. |

### 212. UI-REGISTER-0212 — UX & A11y /register [sau khi chuyển sang gói MONTHLY và bật hiển thị mật khẩu (Show password)]: Đọc màn hình (Screen Reader) thông báo lỗi qua role='alert' khi validation thất bại [UI-REGISTER-0212]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 212 |
| 2 | **ID/Mã kiểm thử** | UI-REGISTER-0212 |
| 3 | **Tên kiểm thử** | UX & A11y /register [sau khi chuyển sang gói MONTHLY và bật hiển thị mật khẩu (Show password)]: Đọc màn hình (Screen Reader) thông báo lỗi qua role='alert' khi validation thất bại [UI-REGISTER-0212] |
| 4 | **Mô tả kiểm thử** | Xác minh chất lượng trải nghiệm và khả năng tiếp cận trang /register (sau khi chuyển sang gói MONTHLY và bật hiển thị mật khẩu (Show password)). |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite dev/preview build qua API Gateway (:8080) hoặc MSW/axios mock cô lập; localStorage sạch trước mỗi case; cookie HttpOnly refresh token bật withCredentials: true; viewport chuẩn 1280x800 (và 360x800 cho responsive). |
| 6 | **Các bước thực hiện** | 1. Mở /register ở trạng thái 'planType=MONTHLY; showPassword=true'.<br>2. Thực hiện thao tác kiểm thử: Submit thiếu CVV -> kiểm tra DOM alert-danger.<br>3. Kiểm tra DOM, accessibility tree và bố cục hiển thị. |
| 7 | **Dữ liệu để kiểm thử** | Submit thiếu CVV -> kiểm tra DOM alert-danger; state=planType=MONTHLY; showPassword=true |
| 8 | **Kết quả mong đợi** | Phần tử alert có role='alert', công cụ hỗ trợ đọc ngay lỗi 'Please complete all payment details.'. Trạng thái aria-pressed='true' trên Monthly và aria-label='Hide password' đồng bộ chính xác trong Accessibility Tree. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RegisterPage.jsx, AuthContext.jsx, api.js. |

### 213. UI-REGISTER-0213 — UX & A11y /register [khi form đang hiển thị đồng thời banner location.state.message và khung lỗi role='alert']: Đọc màn hình (Screen Reader) thông báo lỗi qua role='alert' khi validation thất bại [UI-REGISTER-0213]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 213 |
| 2 | **ID/Mã kiểm thử** | UI-REGISTER-0213 |
| 3 | **Tên kiểm thử** | UX & A11y /register [khi form đang hiển thị đồng thời banner location.state.message và khung lỗi role='alert']: Đọc màn hình (Screen Reader) thông báo lỗi qua role='alert' khi validation thất bại [UI-REGISTER-0213] |
| 4 | **Mô tả kiểm thử** | Xác minh chất lượng trải nghiệm và khả năng tiếp cận trang /register (khi form đang hiển thị đồng thời banner location.state.message và khung lỗi role='alert'). |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite dev/preview build qua API Gateway (:8080) hoặc MSW/axios mock cô lập; localStorage sạch trước mỗi case; cookie HttpOnly refresh token bật withCredentials: true; viewport chuẩn 1280x800 (và 360x800 cho responsive). |
| 6 | **Các bước thực hiện** | 1. Mở /register ở trạng thái 'state.message + validation error active'.<br>2. Thực hiện thao tác kiểm thử: Submit thiếu CVV -> kiểm tra DOM alert-danger.<br>3. Kiểm tra DOM, accessibility tree và bố cục hiển thị. |
| 7 | **Dữ liệu để kiểm thử** | Submit thiếu CVV -> kiểm tra DOM alert-danger; state=state.message + validation error active |
| 8 | **Kết quả mong đợi** | Phần tử alert có role='alert', công cụ hỗ trợ đọc ngay lỗi 'Please complete all payment details.'. Cả hai vùng thông báo phân tách rõ (role='status' vs role='alert'), không chồng chéo bố cục. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RegisterPage.jsx, AuthContext.jsx, api.js. |

### 214. UI-REGISTER-0214 — UX & A11y /register [trên Mobile 360x800 với thao tác chạm & bàn phím ảo]: Đọc màn hình (Screen Reader) thông báo lỗi qua role='alert' khi validation thất bại [UI-REGISTER-0214]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 214 |
| 2 | **ID/Mã kiểm thử** | UI-REGISTER-0214 |
| 3 | **Tên kiểm thử** | UX & A11y /register [trên Mobile 360x800 với thao tác chạm & bàn phím ảo]: Đọc màn hình (Screen Reader) thông báo lỗi qua role='alert' khi validation thất bại [UI-REGISTER-0214] |
| 4 | **Mô tả kiểm thử** | Xác minh chất lượng trải nghiệm và khả năng tiếp cận trang /register (trên Mobile 360x800 với thao tác chạm & bàn phím ảo). |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite dev/preview build qua API Gateway (:8080) hoặc MSW/axios mock cô lập; localStorage sạch trước mỗi case; cookie HttpOnly refresh token bật withCredentials: true; viewport chuẩn 1280x800 (và 360x800 cho responsive). |
| 6 | **Các bước thực hiện** | 1. Mở /register ở trạng thái 'Mobile 360x800 touch'.<br>2. Thực hiện thao tác kiểm thử: Submit thiếu CVV -> kiểm tra DOM alert-danger.<br>3. Kiểm tra DOM, accessibility tree và bố cục hiển thị. |
| 7 | **Dữ liệu để kiểm thử** | Submit thiếu CVV -> kiểm tra DOM alert-danger; state=Mobile 360x800 touch |
| 8 | **Kết quả mong đợi** | Phần tử alert có role='alert', công cụ hỗ trợ đọc ngay lỗi 'Please complete all payment details.'. Các cột xếp chồng 1 cột, vùng chạm >= 44px, không tràn ngang scrollWidth <= clientWidth. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RegisterPage.jsx, AuthContext.jsx, api.js. |

### 215. UI-REGISTER-0215 — UX & A11y /register [trên Tablet 768x1024 với prefers-reduced-motion: reduce]: Đọc màn hình (Screen Reader) thông báo lỗi qua role='alert' khi validation thất bại [UI-REGISTER-0215]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 215 |
| 2 | **ID/Mã kiểm thử** | UI-REGISTER-0215 |
| 3 | **Tên kiểm thử** | UX & A11y /register [trên Tablet 768x1024 với prefers-reduced-motion: reduce]: Đọc màn hình (Screen Reader) thông báo lỗi qua role='alert' khi validation thất bại [UI-REGISTER-0215] |
| 4 | **Mô tả kiểm thử** | Xác minh chất lượng trải nghiệm và khả năng tiếp cận trang /register (trên Tablet 768x1024 với prefers-reduced-motion: reduce). |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite dev/preview build qua API Gateway (:8080) hoặc MSW/axios mock cô lập; localStorage sạch trước mỗi case; cookie HttpOnly refresh token bật withCredentials: true; viewport chuẩn 1280x800 (và 360x800 cho responsive). |
| 6 | **Các bước thực hiện** | 1. Mở /register ở trạng thái 'Tablet 768x1024; reduced-motion'.<br>2. Thực hiện thao tác kiểm thử: Submit thiếu CVV -> kiểm tra DOM alert-danger.<br>3. Kiểm tra DOM, accessibility tree và bố cục hiển thị. |
| 7 | **Dữ liệu để kiểm thử** | Submit thiếu CVV -> kiểm tra DOM alert-danger; state=Tablet 768x1024; reduced-motion |
| 8 | **Kết quả mong đợi** | Phần tử alert có role='alert', công cụ hỗ trợ đọc ngay lỗi 'Please complete all payment details.'. Lưới 2 cột col-md-6 cân đối, hiệu ứng chuyển viền tôn trọng reduced-motion. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RegisterPage.jsx, AuthContext.jsx, api.js. |

### 216. UI-REGISTER-0216 — UX & A11y /register [trạng thái khởi tạo mặc định (gói YEARLY chưa tương tác)]: Đọc màn hình thông báo trạng thái khi có location.state.message qua role='status' [UI-REGISTER-0216]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 216 |
| 2 | **ID/Mã kiểm thử** | UI-REGISTER-0216 |
| 3 | **Tên kiểm thử** | UX & A11y /register [trạng thái khởi tạo mặc định (gói YEARLY chưa tương tác)]: Đọc màn hình thông báo trạng thái khi có location.state.message qua role='status' [UI-REGISTER-0216] |
| 4 | **Mô tả kiểm thử** | Xác minh chất lượng trải nghiệm và khả năng tiếp cận trang /register (trạng thái khởi tạo mặc định (gói YEARLY chưa tương tác)). |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite dev/preview build qua API Gateway (:8080) hoặc MSW/axios mock cô lập; localStorage sạch trước mỗi case; cookie HttpOnly refresh token bật withCredentials: true; viewport chuẩn 1280x800 (và 360x800 cho responsive). |
| 6 | **Các bước thực hiện** | 1. Mở /register ở trạng thái 'initial state YEARLY'.<br>2. Thực hiện thao tác kiểm thử: Mở /register từ PreviewGateCard.<br>3. Kiểm tra DOM, accessibility tree và bố cục hiển thị. |
| 7 | **Dữ liệu để kiểm thử** | Mở /register từ PreviewGateCard; state=initial state YEARLY |
| 8 | **Kết quả mong đợi** | Banner dẫn nhập dùng role='status' (polite live region), không cắt ngang tiêu đề trang. Kiểm chứng ngay sau mount lần đầu, 0 cảnh báo console hay lệch ARIA state. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RegisterPage.jsx, AuthContext.jsx, api.js. |

### 217. UI-REGISTER-0217 — UX & A11y /register [sau khi chuyển sang gói MONTHLY và bật hiển thị mật khẩu (Show password)]: Đọc màn hình thông báo trạng thái khi có location.state.message qua role='status' [UI-REGISTER-0217]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 217 |
| 2 | **ID/Mã kiểm thử** | UI-REGISTER-0217 |
| 3 | **Tên kiểm thử** | UX & A11y /register [sau khi chuyển sang gói MONTHLY và bật hiển thị mật khẩu (Show password)]: Đọc màn hình thông báo trạng thái khi có location.state.message qua role='status' [UI-REGISTER-0217] |
| 4 | **Mô tả kiểm thử** | Xác minh chất lượng trải nghiệm và khả năng tiếp cận trang /register (sau khi chuyển sang gói MONTHLY và bật hiển thị mật khẩu (Show password)). |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite dev/preview build qua API Gateway (:8080) hoặc MSW/axios mock cô lập; localStorage sạch trước mỗi case; cookie HttpOnly refresh token bật withCredentials: true; viewport chuẩn 1280x800 (và 360x800 cho responsive). |
| 6 | **Các bước thực hiện** | 1. Mở /register ở trạng thái 'planType=MONTHLY; showPassword=true'.<br>2. Thực hiện thao tác kiểm thử: Mở /register từ PreviewGateCard.<br>3. Kiểm tra DOM, accessibility tree và bố cục hiển thị. |
| 7 | **Dữ liệu để kiểm thử** | Mở /register từ PreviewGateCard; state=planType=MONTHLY; showPassword=true |
| 8 | **Kết quả mong đợi** | Banner dẫn nhập dùng role='status' (polite live region), không cắt ngang tiêu đề trang. Trạng thái aria-pressed='true' trên Monthly và aria-label='Hide password' đồng bộ chính xác trong Accessibility Tree. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RegisterPage.jsx, AuthContext.jsx, api.js. |

### 218. UI-REGISTER-0218 — UX & A11y /register [khi form đang hiển thị đồng thời banner location.state.message và khung lỗi role='alert']: Đọc màn hình thông báo trạng thái khi có location.state.message qua role='status' [UI-REGISTER-0218]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 218 |
| 2 | **ID/Mã kiểm thử** | UI-REGISTER-0218 |
| 3 | **Tên kiểm thử** | UX & A11y /register [khi form đang hiển thị đồng thời banner location.state.message và khung lỗi role='alert']: Đọc màn hình thông báo trạng thái khi có location.state.message qua role='status' [UI-REGISTER-0218] |
| 4 | **Mô tả kiểm thử** | Xác minh chất lượng trải nghiệm và khả năng tiếp cận trang /register (khi form đang hiển thị đồng thời banner location.state.message và khung lỗi role='alert'). |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite dev/preview build qua API Gateway (:8080) hoặc MSW/axios mock cô lập; localStorage sạch trước mỗi case; cookie HttpOnly refresh token bật withCredentials: true; viewport chuẩn 1280x800 (và 360x800 cho responsive). |
| 6 | **Các bước thực hiện** | 1. Mở /register ở trạng thái 'state.message + validation error active'.<br>2. Thực hiện thao tác kiểm thử: Mở /register từ PreviewGateCard.<br>3. Kiểm tra DOM, accessibility tree và bố cục hiển thị. |
| 7 | **Dữ liệu để kiểm thử** | Mở /register từ PreviewGateCard; state=state.message + validation error active |
| 8 | **Kết quả mong đợi** | Banner dẫn nhập dùng role='status' (polite live region), không cắt ngang tiêu đề trang. Cả hai vùng thông báo phân tách rõ (role='status' vs role='alert'), không chồng chéo bố cục. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RegisterPage.jsx, AuthContext.jsx, api.js. |

### 219. UI-REGISTER-0219 — UX & A11y /register [trên Mobile 360x800 với thao tác chạm & bàn phím ảo]: Đọc màn hình thông báo trạng thái khi có location.state.message qua role='status' [UI-REGISTER-0219]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 219 |
| 2 | **ID/Mã kiểm thử** | UI-REGISTER-0219 |
| 3 | **Tên kiểm thử** | UX & A11y /register [trên Mobile 360x800 với thao tác chạm & bàn phím ảo]: Đọc màn hình thông báo trạng thái khi có location.state.message qua role='status' [UI-REGISTER-0219] |
| 4 | **Mô tả kiểm thử** | Xác minh chất lượng trải nghiệm và khả năng tiếp cận trang /register (trên Mobile 360x800 với thao tác chạm & bàn phím ảo). |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite dev/preview build qua API Gateway (:8080) hoặc MSW/axios mock cô lập; localStorage sạch trước mỗi case; cookie HttpOnly refresh token bật withCredentials: true; viewport chuẩn 1280x800 (và 360x800 cho responsive). |
| 6 | **Các bước thực hiện** | 1. Mở /register ở trạng thái 'Mobile 360x800 touch'.<br>2. Thực hiện thao tác kiểm thử: Mở /register từ PreviewGateCard.<br>3. Kiểm tra DOM, accessibility tree và bố cục hiển thị. |
| 7 | **Dữ liệu để kiểm thử** | Mở /register từ PreviewGateCard; state=Mobile 360x800 touch |
| 8 | **Kết quả mong đợi** | Banner dẫn nhập dùng role='status' (polite live region), không cắt ngang tiêu đề trang. Các cột xếp chồng 1 cột, vùng chạm >= 44px, không tràn ngang scrollWidth <= clientWidth. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RegisterPage.jsx, AuthContext.jsx, api.js. |

### 220. UI-REGISTER-0220 — UX & A11y /register [trên Tablet 768x1024 với prefers-reduced-motion: reduce]: Đọc màn hình thông báo trạng thái khi có location.state.message qua role='status' [UI-REGISTER-0220]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 220 |
| 2 | **ID/Mã kiểm thử** | UI-REGISTER-0220 |
| 3 | **Tên kiểm thử** | UX & A11y /register [trên Tablet 768x1024 với prefers-reduced-motion: reduce]: Đọc màn hình thông báo trạng thái khi có location.state.message qua role='status' [UI-REGISTER-0220] |
| 4 | **Mô tả kiểm thử** | Xác minh chất lượng trải nghiệm và khả năng tiếp cận trang /register (trên Tablet 768x1024 với prefers-reduced-motion: reduce). |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite dev/preview build qua API Gateway (:8080) hoặc MSW/axios mock cô lập; localStorage sạch trước mỗi case; cookie HttpOnly refresh token bật withCredentials: true; viewport chuẩn 1280x800 (và 360x800 cho responsive). |
| 6 | **Các bước thực hiện** | 1. Mở /register ở trạng thái 'Tablet 768x1024; reduced-motion'.<br>2. Thực hiện thao tác kiểm thử: Mở /register từ PreviewGateCard.<br>3. Kiểm tra DOM, accessibility tree và bố cục hiển thị. |
| 7 | **Dữ liệu để kiểm thử** | Mở /register từ PreviewGateCard; state=Tablet 768x1024; reduced-motion |
| 8 | **Kết quả mong đợi** | Banner dẫn nhập dùng role='status' (polite live region), không cắt ngang tiêu đề trang. Lưới 2 cột col-md-6 cân đối, hiệu ứng chuyển viền tôn trọng reduced-motion. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RegisterPage.jsx, AuthContext.jsx, api.js. |

### 221. UI-REGISTER-0221 — UX & A11y /register [trạng thái khởi tạo mặc định (gói YEARLY chưa tương tác)]: Độ tương phản màu trên thẻ Annual Pass nền tối (--dp-color-field) và Monthly Pass nền sáng [UI-REGISTER-0221]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 221 |
| 2 | **ID/Mã kiểm thử** | UI-REGISTER-0221 |
| 3 | **Tên kiểm thử** | UX & A11y /register [trạng thái khởi tạo mặc định (gói YEARLY chưa tương tác)]: Độ tương phản màu trên thẻ Annual Pass nền tối (--dp-color-field) và Monthly Pass nền sáng [UI-REGISTER-0221] |
| 4 | **Mô tả kiểm thử** | Xác minh chất lượng trải nghiệm và khả năng tiếp cận trang /register (trạng thái khởi tạo mặc định (gói YEARLY chưa tương tác)). |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite dev/preview build qua API Gateway (:8080) hoặc MSW/axios mock cô lập; localStorage sạch trước mỗi case; cookie HttpOnly refresh token bật withCredentials: true; viewport chuẩn 1280x800 (và 360x800 cho responsive). |
| 6 | **Các bước thực hiện** | 1. Mở /register ở trạng thái 'initial state YEARLY'.<br>2. Thực hiện thao tác kiểm thử: Đo contrast chữ giá, badge và danh sách perks.<br>3. Kiểm tra DOM, accessibility tree và bố cục hiển thị. |
| 7 | **Dữ liệu để kiểm thử** | Đo contrast chữ giá, badge và danh sách perks; state=initial state YEARLY |
| 8 | **Kết quả mong đợi** | Đạt tối thiểu WCAG AA 4.5:1 cho chữ thường và 3:1 cho chữ lớn. Kiểm chứng ngay sau mount lần đầu, 0 cảnh báo console hay lệch ARIA state. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RegisterPage.jsx, AuthContext.jsx, api.js. |

### 222. UI-REGISTER-0222 — UX & A11y /register [sau khi chuyển sang gói MONTHLY và bật hiển thị mật khẩu (Show password)]: Độ tương phản màu trên thẻ Annual Pass nền tối (--dp-color-field) và Monthly Pass nền sáng [UI-REGISTER-0222]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 222 |
| 2 | **ID/Mã kiểm thử** | UI-REGISTER-0222 |
| 3 | **Tên kiểm thử** | UX & A11y /register [sau khi chuyển sang gói MONTHLY và bật hiển thị mật khẩu (Show password)]: Độ tương phản màu trên thẻ Annual Pass nền tối (--dp-color-field) và Monthly Pass nền sáng [UI-REGISTER-0222] |
| 4 | **Mô tả kiểm thử** | Xác minh chất lượng trải nghiệm và khả năng tiếp cận trang /register (sau khi chuyển sang gói MONTHLY và bật hiển thị mật khẩu (Show password)). |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite dev/preview build qua API Gateway (:8080) hoặc MSW/axios mock cô lập; localStorage sạch trước mỗi case; cookie HttpOnly refresh token bật withCredentials: true; viewport chuẩn 1280x800 (và 360x800 cho responsive). |
| 6 | **Các bước thực hiện** | 1. Mở /register ở trạng thái 'planType=MONTHLY; showPassword=true'.<br>2. Thực hiện thao tác kiểm thử: Đo contrast chữ giá, badge và danh sách perks.<br>3. Kiểm tra DOM, accessibility tree và bố cục hiển thị. |
| 7 | **Dữ liệu để kiểm thử** | Đo contrast chữ giá, badge và danh sách perks; state=planType=MONTHLY; showPassword=true |
| 8 | **Kết quả mong đợi** | Đạt tối thiểu WCAG AA 4.5:1 cho chữ thường và 3:1 cho chữ lớn. Trạng thái aria-pressed='true' trên Monthly và aria-label='Hide password' đồng bộ chính xác trong Accessibility Tree. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RegisterPage.jsx, AuthContext.jsx, api.js. |

### 223. UI-REGISTER-0223 — UX & A11y /register [khi form đang hiển thị đồng thời banner location.state.message và khung lỗi role='alert']: Độ tương phản màu trên thẻ Annual Pass nền tối (--dp-color-field) và Monthly Pass nền sáng [UI-REGISTER-0223]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 223 |
| 2 | **ID/Mã kiểm thử** | UI-REGISTER-0223 |
| 3 | **Tên kiểm thử** | UX & A11y /register [khi form đang hiển thị đồng thời banner location.state.message và khung lỗi role='alert']: Độ tương phản màu trên thẻ Annual Pass nền tối (--dp-color-field) và Monthly Pass nền sáng [UI-REGISTER-0223] |
| 4 | **Mô tả kiểm thử** | Xác minh chất lượng trải nghiệm và khả năng tiếp cận trang /register (khi form đang hiển thị đồng thời banner location.state.message và khung lỗi role='alert'). |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite dev/preview build qua API Gateway (:8080) hoặc MSW/axios mock cô lập; localStorage sạch trước mỗi case; cookie HttpOnly refresh token bật withCredentials: true; viewport chuẩn 1280x800 (và 360x800 cho responsive). |
| 6 | **Các bước thực hiện** | 1. Mở /register ở trạng thái 'state.message + validation error active'.<br>2. Thực hiện thao tác kiểm thử: Đo contrast chữ giá, badge và danh sách perks.<br>3. Kiểm tra DOM, accessibility tree và bố cục hiển thị. |
| 7 | **Dữ liệu để kiểm thử** | Đo contrast chữ giá, badge và danh sách perks; state=state.message + validation error active |
| 8 | **Kết quả mong đợi** | Đạt tối thiểu WCAG AA 4.5:1 cho chữ thường và 3:1 cho chữ lớn. Cả hai vùng thông báo phân tách rõ (role='status' vs role='alert'), không chồng chéo bố cục. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RegisterPage.jsx, AuthContext.jsx, api.js. |

### 224. UI-REGISTER-0224 — UX & A11y /register [trên Mobile 360x800 với thao tác chạm & bàn phím ảo]: Độ tương phản màu trên thẻ Annual Pass nền tối (--dp-color-field) và Monthly Pass nền sáng [UI-REGISTER-0224]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 224 |
| 2 | **ID/Mã kiểm thử** | UI-REGISTER-0224 |
| 3 | **Tên kiểm thử** | UX & A11y /register [trên Mobile 360x800 với thao tác chạm & bàn phím ảo]: Độ tương phản màu trên thẻ Annual Pass nền tối (--dp-color-field) và Monthly Pass nền sáng [UI-REGISTER-0224] |
| 4 | **Mô tả kiểm thử** | Xác minh chất lượng trải nghiệm và khả năng tiếp cận trang /register (trên Mobile 360x800 với thao tác chạm & bàn phím ảo). |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite dev/preview build qua API Gateway (:8080) hoặc MSW/axios mock cô lập; localStorage sạch trước mỗi case; cookie HttpOnly refresh token bật withCredentials: true; viewport chuẩn 1280x800 (và 360x800 cho responsive). |
| 6 | **Các bước thực hiện** | 1. Mở /register ở trạng thái 'Mobile 360x800 touch'.<br>2. Thực hiện thao tác kiểm thử: Đo contrast chữ giá, badge và danh sách perks.<br>3. Kiểm tra DOM, accessibility tree và bố cục hiển thị. |
| 7 | **Dữ liệu để kiểm thử** | Đo contrast chữ giá, badge và danh sách perks; state=Mobile 360x800 touch |
| 8 | **Kết quả mong đợi** | Đạt tối thiểu WCAG AA 4.5:1 cho chữ thường và 3:1 cho chữ lớn. Các cột xếp chồng 1 cột, vùng chạm >= 44px, không tràn ngang scrollWidth <= clientWidth. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RegisterPage.jsx, AuthContext.jsx, api.js. |

### 225. UI-REGISTER-0225 — UX & A11y /register [trên Tablet 768x1024 với prefers-reduced-motion: reduce]: Độ tương phản màu trên thẻ Annual Pass nền tối (--dp-color-field) và Monthly Pass nền sáng [UI-REGISTER-0225]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 225 |
| 2 | **ID/Mã kiểm thử** | UI-REGISTER-0225 |
| 3 | **Tên kiểm thử** | UX & A11y /register [trên Tablet 768x1024 với prefers-reduced-motion: reduce]: Độ tương phản màu trên thẻ Annual Pass nền tối (--dp-color-field) và Monthly Pass nền sáng [UI-REGISTER-0225] |
| 4 | **Mô tả kiểm thử** | Xác minh chất lượng trải nghiệm và khả năng tiếp cận trang /register (trên Tablet 768x1024 với prefers-reduced-motion: reduce). |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite dev/preview build qua API Gateway (:8080) hoặc MSW/axios mock cô lập; localStorage sạch trước mỗi case; cookie HttpOnly refresh token bật withCredentials: true; viewport chuẩn 1280x800 (và 360x800 cho responsive). |
| 6 | **Các bước thực hiện** | 1. Mở /register ở trạng thái 'Tablet 768x1024; reduced-motion'.<br>2. Thực hiện thao tác kiểm thử: Đo contrast chữ giá, badge và danh sách perks.<br>3. Kiểm tra DOM, accessibility tree và bố cục hiển thị. |
| 7 | **Dữ liệu để kiểm thử** | Đo contrast chữ giá, badge và danh sách perks; state=Tablet 768x1024; reduced-motion |
| 8 | **Kết quả mong đợi** | Đạt tối thiểu WCAG AA 4.5:1 cho chữ thường và 3:1 cho chữ lớn. Lưới 2 cột col-md-6 cân đối, hiệu ứng chuyển viền tôn trọng reduced-motion. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RegisterPage.jsx, AuthContext.jsx, api.js. |

### 226. UI-REGISTER-0226 — UX & A11y /register [trạng thái khởi tạo mặc định (gói YEARLY chưa tương tác)]: Hỗ trợ dán (paste) số thẻ có dấu cách '4000 1234 5678 9010' và dấu gạch ngang '4000-1234-5678-9010' [UI-REGISTER-0226]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 226 |
| 2 | **ID/Mã kiểm thử** | UI-REGISTER-0226 |
| 3 | **Tên kiểm thử** | UX & A11y /register [trạng thái khởi tạo mặc định (gói YEARLY chưa tương tác)]: Hỗ trợ dán (paste) số thẻ có dấu cách '4000 1234 5678 9010' và dấu gạch ngang '4000-1234-5678-9010' [UI-REGISTER-0226] |
| 4 | **Mô tả kiểm thử** | Xác minh chất lượng trải nghiệm và khả năng tiếp cận trang /register (trạng thái khởi tạo mặc định (gói YEARLY chưa tương tác)). |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite dev/preview build qua API Gateway (:8080) hoặc MSW/axios mock cô lập; localStorage sạch trước mỗi case; cookie HttpOnly refresh token bật withCredentials: true; viewport chuẩn 1280x800 (và 360x800 cho responsive). |
| 6 | **Các bước thực hiện** | 1. Mở /register ở trạng thái 'initial state YEARLY'.<br>2. Thực hiện thao tác kiểm thử: Paste vào #pay-number.<br>3. Kiểm tra DOM, accessibility tree và bố cục hiển thị. |
| 7 | **Dữ liệu để kiểm thử** | Paste vào #pay-number; state=initial state YEARLY |
| 8 | **Kết quả mong đợi** | Ô input nhận nguyên giá trị dán vào không bị cắt cụt. Kiểm chứng ngay sau mount lần đầu, 0 cảnh báo console hay lệch ARIA state. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RegisterPage.jsx, AuthContext.jsx, api.js. |

### 227. UI-REGISTER-0227 — UX & A11y /register [sau khi chuyển sang gói MONTHLY và bật hiển thị mật khẩu (Show password)]: Hỗ trợ dán (paste) số thẻ có dấu cách '4000 1234 5678 9010' và dấu gạch ngang '4000-1234-5678-9010' [UI-REGISTER-0227]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 227 |
| 2 | **ID/Mã kiểm thử** | UI-REGISTER-0227 |
| 3 | **Tên kiểm thử** | UX & A11y /register [sau khi chuyển sang gói MONTHLY và bật hiển thị mật khẩu (Show password)]: Hỗ trợ dán (paste) số thẻ có dấu cách '4000 1234 5678 9010' và dấu gạch ngang '4000-1234-5678-9010' [UI-REGISTER-0227] |
| 4 | **Mô tả kiểm thử** | Xác minh chất lượng trải nghiệm và khả năng tiếp cận trang /register (sau khi chuyển sang gói MONTHLY và bật hiển thị mật khẩu (Show password)). |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite dev/preview build qua API Gateway (:8080) hoặc MSW/axios mock cô lập; localStorage sạch trước mỗi case; cookie HttpOnly refresh token bật withCredentials: true; viewport chuẩn 1280x800 (và 360x800 cho responsive). |
| 6 | **Các bước thực hiện** | 1. Mở /register ở trạng thái 'planType=MONTHLY; showPassword=true'.<br>2. Thực hiện thao tác kiểm thử: Paste vào #pay-number.<br>3. Kiểm tra DOM, accessibility tree và bố cục hiển thị. |
| 7 | **Dữ liệu để kiểm thử** | Paste vào #pay-number; state=planType=MONTHLY; showPassword=true |
| 8 | **Kết quả mong đợi** | Ô input nhận nguyên giá trị dán vào không bị cắt cụt. Trạng thái aria-pressed='true' trên Monthly và aria-label='Hide password' đồng bộ chính xác trong Accessibility Tree. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RegisterPage.jsx, AuthContext.jsx, api.js. |

### 228. UI-REGISTER-0228 — UX & A11y /register [khi form đang hiển thị đồng thời banner location.state.message và khung lỗi role='alert']: Hỗ trợ dán (paste) số thẻ có dấu cách '4000 1234 5678 9010' và dấu gạch ngang '4000-1234-5678-9010' [UI-REGISTER-0228]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 228 |
| 2 | **ID/Mã kiểm thử** | UI-REGISTER-0228 |
| 3 | **Tên kiểm thử** | UX & A11y /register [khi form đang hiển thị đồng thời banner location.state.message và khung lỗi role='alert']: Hỗ trợ dán (paste) số thẻ có dấu cách '4000 1234 5678 9010' và dấu gạch ngang '4000-1234-5678-9010' [UI-REGISTER-0228] |
| 4 | **Mô tả kiểm thử** | Xác minh chất lượng trải nghiệm và khả năng tiếp cận trang /register (khi form đang hiển thị đồng thời banner location.state.message và khung lỗi role='alert'). |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite dev/preview build qua API Gateway (:8080) hoặc MSW/axios mock cô lập; localStorage sạch trước mỗi case; cookie HttpOnly refresh token bật withCredentials: true; viewport chuẩn 1280x800 (và 360x800 cho responsive). |
| 6 | **Các bước thực hiện** | 1. Mở /register ở trạng thái 'state.message + validation error active'.<br>2. Thực hiện thao tác kiểm thử: Paste vào #pay-number.<br>3. Kiểm tra DOM, accessibility tree và bố cục hiển thị. |
| 7 | **Dữ liệu để kiểm thử** | Paste vào #pay-number; state=state.message + validation error active |
| 8 | **Kết quả mong đợi** | Ô input nhận nguyên giá trị dán vào không bị cắt cụt. Cả hai vùng thông báo phân tách rõ (role='status' vs role='alert'), không chồng chéo bố cục. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RegisterPage.jsx, AuthContext.jsx, api.js. |

### 229. UI-REGISTER-0229 — UX & A11y /register [trên Mobile 360x800 với thao tác chạm & bàn phím ảo]: Hỗ trợ dán (paste) số thẻ có dấu cách '4000 1234 5678 9010' và dấu gạch ngang '4000-1234-5678-9010' [UI-REGISTER-0229]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 229 |
| 2 | **ID/Mã kiểm thử** | UI-REGISTER-0229 |
| 3 | **Tên kiểm thử** | UX & A11y /register [trên Mobile 360x800 với thao tác chạm & bàn phím ảo]: Hỗ trợ dán (paste) số thẻ có dấu cách '4000 1234 5678 9010' và dấu gạch ngang '4000-1234-5678-9010' [UI-REGISTER-0229] |
| 4 | **Mô tả kiểm thử** | Xác minh chất lượng trải nghiệm và khả năng tiếp cận trang /register (trên Mobile 360x800 với thao tác chạm & bàn phím ảo). |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite dev/preview build qua API Gateway (:8080) hoặc MSW/axios mock cô lập; localStorage sạch trước mỗi case; cookie HttpOnly refresh token bật withCredentials: true; viewport chuẩn 1280x800 (và 360x800 cho responsive). |
| 6 | **Các bước thực hiện** | 1. Mở /register ở trạng thái 'Mobile 360x800 touch'.<br>2. Thực hiện thao tác kiểm thử: Paste vào #pay-number.<br>3. Kiểm tra DOM, accessibility tree và bố cục hiển thị. |
| 7 | **Dữ liệu để kiểm thử** | Paste vào #pay-number; state=Mobile 360x800 touch |
| 8 | **Kết quả mong đợi** | Ô input nhận nguyên giá trị dán vào không bị cắt cụt. Các cột xếp chồng 1 cột, vùng chạm >= 44px, không tràn ngang scrollWidth <= clientWidth. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RegisterPage.jsx, AuthContext.jsx, api.js. |

### 230. UI-REGISTER-0230 — UX & A11y /register [trên Tablet 768x1024 với prefers-reduced-motion: reduce]: Hỗ trợ dán (paste) số thẻ có dấu cách '4000 1234 5678 9010' và dấu gạch ngang '4000-1234-5678-9010' [UI-REGISTER-0230]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 230 |
| 2 | **ID/Mã kiểm thử** | UI-REGISTER-0230 |
| 3 | **Tên kiểm thử** | UX & A11y /register [trên Tablet 768x1024 với prefers-reduced-motion: reduce]: Hỗ trợ dán (paste) số thẻ có dấu cách '4000 1234 5678 9010' và dấu gạch ngang '4000-1234-5678-9010' [UI-REGISTER-0230] |
| 4 | **Mô tả kiểm thử** | Xác minh chất lượng trải nghiệm và khả năng tiếp cận trang /register (trên Tablet 768x1024 với prefers-reduced-motion: reduce). |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite dev/preview build qua API Gateway (:8080) hoặc MSW/axios mock cô lập; localStorage sạch trước mỗi case; cookie HttpOnly refresh token bật withCredentials: true; viewport chuẩn 1280x800 (và 360x800 cho responsive). |
| 6 | **Các bước thực hiện** | 1. Mở /register ở trạng thái 'Tablet 768x1024; reduced-motion'.<br>2. Thực hiện thao tác kiểm thử: Paste vào #pay-number.<br>3. Kiểm tra DOM, accessibility tree và bố cục hiển thị. |
| 7 | **Dữ liệu để kiểm thử** | Paste vào #pay-number; state=Tablet 768x1024; reduced-motion |
| 8 | **Kết quả mong đợi** | Ô input nhận nguyên giá trị dán vào không bị cắt cụt. Lưới 2 cột col-md-6 cân đối, hiệu ứng chuyển viền tôn trọng reduced-motion. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RegisterPage.jsx, AuthContext.jsx, api.js. |

### 231. UI-REGISTER-0231 — UX & A11y /register [trạng thái khởi tạo mặc định (gói YEARLY chưa tương tác)]: Zoom trình duyệt 200% trên desktop 1280x800: toàn bộ 3 section hiển thị rõ không chồng chữ [UI-REGISTER-0231]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 231 |
| 2 | **ID/Mã kiểm thử** | UI-REGISTER-0231 |
| 3 | **Tên kiểm thử** | UX & A11y /register [trạng thái khởi tạo mặc định (gói YEARLY chưa tương tác)]: Zoom trình duyệt 200% trên desktop 1280x800: toàn bộ 3 section hiển thị rõ không chồng chữ [UI-REGISTER-0231] |
| 4 | **Mô tả kiểm thử** | Xác minh chất lượng trải nghiệm và khả năng tiếp cận trang /register (trạng thái khởi tạo mặc định (gói YEARLY chưa tương tác)). |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite dev/preview build qua API Gateway (:8080) hoặc MSW/axios mock cô lập; localStorage sạch trước mỗi case; cookie HttpOnly refresh token bật withCredentials: true; viewport chuẩn 1280x800 (và 360x800 cho responsive). |
| 6 | **Các bước thực hiện** | 1. Mở /register ở trạng thái 'initial state YEARLY'.<br>2. Thực hiện thao tác kiểm thử: Browser zoom 200%.<br>3. Kiểm tra DOM, accessibility tree và bố cục hiển thị. |
| 7 | **Dữ liệu để kiểm thử** | Browser zoom 200%; state=initial state YEARLY |
| 8 | **Kết quả mong đợi** | Các cột col-md-6 tự xếp dọc gọn gàng, nút Pay và 2 thẻ gói vẫn bấm được. Kiểm chứng ngay sau mount lần đầu, 0 cảnh báo console hay lệch ARIA state. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RegisterPage.jsx, AuthContext.jsx, api.js. |

### 232. UI-REGISTER-0232 — UX & A11y /register [sau khi chuyển sang gói MONTHLY và bật hiển thị mật khẩu (Show password)]: Zoom trình duyệt 200% trên desktop 1280x800: toàn bộ 3 section hiển thị rõ không chồng chữ [UI-REGISTER-0232]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 232 |
| 2 | **ID/Mã kiểm thử** | UI-REGISTER-0232 |
| 3 | **Tên kiểm thử** | UX & A11y /register [sau khi chuyển sang gói MONTHLY và bật hiển thị mật khẩu (Show password)]: Zoom trình duyệt 200% trên desktop 1280x800: toàn bộ 3 section hiển thị rõ không chồng chữ [UI-REGISTER-0232] |
| 4 | **Mô tả kiểm thử** | Xác minh chất lượng trải nghiệm và khả năng tiếp cận trang /register (sau khi chuyển sang gói MONTHLY và bật hiển thị mật khẩu (Show password)). |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite dev/preview build qua API Gateway (:8080) hoặc MSW/axios mock cô lập; localStorage sạch trước mỗi case; cookie HttpOnly refresh token bật withCredentials: true; viewport chuẩn 1280x800 (và 360x800 cho responsive). |
| 6 | **Các bước thực hiện** | 1. Mở /register ở trạng thái 'planType=MONTHLY; showPassword=true'.<br>2. Thực hiện thao tác kiểm thử: Browser zoom 200%.<br>3. Kiểm tra DOM, accessibility tree và bố cục hiển thị. |
| 7 | **Dữ liệu để kiểm thử** | Browser zoom 200%; state=planType=MONTHLY; showPassword=true |
| 8 | **Kết quả mong đợi** | Các cột col-md-6 tự xếp dọc gọn gàng, nút Pay và 2 thẻ gói vẫn bấm được. Trạng thái aria-pressed='true' trên Monthly và aria-label='Hide password' đồng bộ chính xác trong Accessibility Tree. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RegisterPage.jsx, AuthContext.jsx, api.js. |

### 233. UI-REGISTER-0233 — UX & A11y /register [khi form đang hiển thị đồng thời banner location.state.message và khung lỗi role='alert']: Zoom trình duyệt 200% trên desktop 1280x800: toàn bộ 3 section hiển thị rõ không chồng chữ [UI-REGISTER-0233]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 233 |
| 2 | **ID/Mã kiểm thử** | UI-REGISTER-0233 |
| 3 | **Tên kiểm thử** | UX & A11y /register [khi form đang hiển thị đồng thời banner location.state.message và khung lỗi role='alert']: Zoom trình duyệt 200% trên desktop 1280x800: toàn bộ 3 section hiển thị rõ không chồng chữ [UI-REGISTER-0233] |
| 4 | **Mô tả kiểm thử** | Xác minh chất lượng trải nghiệm và khả năng tiếp cận trang /register (khi form đang hiển thị đồng thời banner location.state.message và khung lỗi role='alert'). |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite dev/preview build qua API Gateway (:8080) hoặc MSW/axios mock cô lập; localStorage sạch trước mỗi case; cookie HttpOnly refresh token bật withCredentials: true; viewport chuẩn 1280x800 (và 360x800 cho responsive). |
| 6 | **Các bước thực hiện** | 1. Mở /register ở trạng thái 'state.message + validation error active'.<br>2. Thực hiện thao tác kiểm thử: Browser zoom 200%.<br>3. Kiểm tra DOM, accessibility tree và bố cục hiển thị. |
| 7 | **Dữ liệu để kiểm thử** | Browser zoom 200%; state=state.message + validation error active |
| 8 | **Kết quả mong đợi** | Các cột col-md-6 tự xếp dọc gọn gàng, nút Pay và 2 thẻ gói vẫn bấm được. Cả hai vùng thông báo phân tách rõ (role='status' vs role='alert'), không chồng chéo bố cục. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RegisterPage.jsx, AuthContext.jsx, api.js. |

### 234. UI-REGISTER-0234 — UX & A11y /register [trên Mobile 360x800 với thao tác chạm & bàn phím ảo]: Zoom trình duyệt 200% trên desktop 1280x800: toàn bộ 3 section hiển thị rõ không chồng chữ [UI-REGISTER-0234]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 234 |
| 2 | **ID/Mã kiểm thử** | UI-REGISTER-0234 |
| 3 | **Tên kiểm thử** | UX & A11y /register [trên Mobile 360x800 với thao tác chạm & bàn phím ảo]: Zoom trình duyệt 200% trên desktop 1280x800: toàn bộ 3 section hiển thị rõ không chồng chữ [UI-REGISTER-0234] |
| 4 | **Mô tả kiểm thử** | Xác minh chất lượng trải nghiệm và khả năng tiếp cận trang /register (trên Mobile 360x800 với thao tác chạm & bàn phím ảo). |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite dev/preview build qua API Gateway (:8080) hoặc MSW/axios mock cô lập; localStorage sạch trước mỗi case; cookie HttpOnly refresh token bật withCredentials: true; viewport chuẩn 1280x800 (và 360x800 cho responsive). |
| 6 | **Các bước thực hiện** | 1. Mở /register ở trạng thái 'Mobile 360x800 touch'.<br>2. Thực hiện thao tác kiểm thử: Browser zoom 200%.<br>3. Kiểm tra DOM, accessibility tree và bố cục hiển thị. |
| 7 | **Dữ liệu để kiểm thử** | Browser zoom 200%; state=Mobile 360x800 touch |
| 8 | **Kết quả mong đợi** | Các cột col-md-6 tự xếp dọc gọn gàng, nút Pay và 2 thẻ gói vẫn bấm được. Các cột xếp chồng 1 cột, vùng chạm >= 44px, không tràn ngang scrollWidth <= clientWidth. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RegisterPage.jsx, AuthContext.jsx, api.js. |

### 235. UI-REGISTER-0235 — UX & A11y /register [trên Tablet 768x1024 với prefers-reduced-motion: reduce]: Zoom trình duyệt 200% trên desktop 1280x800: toàn bộ 3 section hiển thị rõ không chồng chữ [UI-REGISTER-0235]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 235 |
| 2 | **ID/Mã kiểm thử** | UI-REGISTER-0235 |
| 3 | **Tên kiểm thử** | UX & A11y /register [trên Tablet 768x1024 với prefers-reduced-motion: reduce]: Zoom trình duyệt 200% trên desktop 1280x800: toàn bộ 3 section hiển thị rõ không chồng chữ [UI-REGISTER-0235] |
| 4 | **Mô tả kiểm thử** | Xác minh chất lượng trải nghiệm và khả năng tiếp cận trang /register (trên Tablet 768x1024 với prefers-reduced-motion: reduce). |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite dev/preview build qua API Gateway (:8080) hoặc MSW/axios mock cô lập; localStorage sạch trước mỗi case; cookie HttpOnly refresh token bật withCredentials: true; viewport chuẩn 1280x800 (và 360x800 cho responsive). |
| 6 | **Các bước thực hiện** | 1. Mở /register ở trạng thái 'Tablet 768x1024; reduced-motion'.<br>2. Thực hiện thao tác kiểm thử: Browser zoom 200%.<br>3. Kiểm tra DOM, accessibility tree và bố cục hiển thị. |
| 7 | **Dữ liệu để kiểm thử** | Browser zoom 200%; state=Tablet 768x1024; reduced-motion |
| 8 | **Kết quả mong đợi** | Các cột col-md-6 tự xếp dọc gọn gàng, nút Pay và 2 thẻ gói vẫn bấm được. Lưới 2 cột col-md-6 cân đối, hiệu ứng chuyển viền tôn trọng reduced-motion. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RegisterPage.jsx, AuthContext.jsx, api.js. |

### 236. UI-REGISTER-0236 — UX & A11y /register [trạng thái khởi tạo mặc định (gói YEARLY chưa tương tác)]: Thay đổi gói liên tục 10 lần không gây re-render lỗi hay mất dữ liệu đã gõ ở Section I & III [UI-REGISTER-0236]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 236 |
| 2 | **ID/Mã kiểm thử** | UI-REGISTER-0236 |
| 3 | **Tên kiểm thử** | UX & A11y /register [trạng thái khởi tạo mặc định (gói YEARLY chưa tương tác)]: Thay đổi gói liên tục 10 lần không gây re-render lỗi hay mất dữ liệu đã gõ ở Section I & III [UI-REGISTER-0236] |
| 4 | **Mô tả kiểm thử** | Xác minh chất lượng trải nghiệm và khả năng tiếp cận trang /register (trạng thái khởi tạo mặc định (gói YEARLY chưa tương tác)). |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite dev/preview build qua API Gateway (:8080) hoặc MSW/axios mock cô lập; localStorage sạch trước mỗi case; cookie HttpOnly refresh token bật withCredentials: true; viewport chuẩn 1280x800 (và 360x800 cho responsive). |
| 6 | **Các bước thực hiện** | 1. Mở /register ở trạng thái 'initial state YEARLY'.<br>2. Thực hiện thao tác kiểm thử: Điền tên/email/thẻ -> click qua lại Monthly/Yearly 10 lần.<br>3. Kiểm tra DOM, accessibility tree và bố cục hiển thị. |
| 7 | **Dữ liệu để kiểm thử** | Điền tên/email/thẻ -> click qua lại Monthly/Yearly 10 lần; state=initial state YEARLY |
| 8 | **Kết quả mong đợi** | Mọi giá trị trong formData trừ planType được giữ nguyên 100%. Kiểm chứng ngay sau mount lần đầu, 0 cảnh báo console hay lệch ARIA state. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RegisterPage.jsx, AuthContext.jsx, api.js. |

### 237. UI-REGISTER-0237 — UX & A11y /register [sau khi chuyển sang gói MONTHLY và bật hiển thị mật khẩu (Show password)]: Thay đổi gói liên tục 10 lần không gây re-render lỗi hay mất dữ liệu đã gõ ở Section I & III [UI-REGISTER-0237]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 237 |
| 2 | **ID/Mã kiểm thử** | UI-REGISTER-0237 |
| 3 | **Tên kiểm thử** | UX & A11y /register [sau khi chuyển sang gói MONTHLY và bật hiển thị mật khẩu (Show password)]: Thay đổi gói liên tục 10 lần không gây re-render lỗi hay mất dữ liệu đã gõ ở Section I & III [UI-REGISTER-0237] |
| 4 | **Mô tả kiểm thử** | Xác minh chất lượng trải nghiệm và khả năng tiếp cận trang /register (sau khi chuyển sang gói MONTHLY và bật hiển thị mật khẩu (Show password)). |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite dev/preview build qua API Gateway (:8080) hoặc MSW/axios mock cô lập; localStorage sạch trước mỗi case; cookie HttpOnly refresh token bật withCredentials: true; viewport chuẩn 1280x800 (và 360x800 cho responsive). |
| 6 | **Các bước thực hiện** | 1. Mở /register ở trạng thái 'planType=MONTHLY; showPassword=true'.<br>2. Thực hiện thao tác kiểm thử: Điền tên/email/thẻ -> click qua lại Monthly/Yearly 10 lần.<br>3. Kiểm tra DOM, accessibility tree và bố cục hiển thị. |
| 7 | **Dữ liệu để kiểm thử** | Điền tên/email/thẻ -> click qua lại Monthly/Yearly 10 lần; state=planType=MONTHLY; showPassword=true |
| 8 | **Kết quả mong đợi** | Mọi giá trị trong formData trừ planType được giữ nguyên 100%. Trạng thái aria-pressed='true' trên Monthly và aria-label='Hide password' đồng bộ chính xác trong Accessibility Tree. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RegisterPage.jsx, AuthContext.jsx, api.js. |

### 238. UI-REGISTER-0238 — UX & A11y /register [khi form đang hiển thị đồng thời banner location.state.message và khung lỗi role='alert']: Thay đổi gói liên tục 10 lần không gây re-render lỗi hay mất dữ liệu đã gõ ở Section I & III [UI-REGISTER-0238]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 238 |
| 2 | **ID/Mã kiểm thử** | UI-REGISTER-0238 |
| 3 | **Tên kiểm thử** | UX & A11y /register [khi form đang hiển thị đồng thời banner location.state.message và khung lỗi role='alert']: Thay đổi gói liên tục 10 lần không gây re-render lỗi hay mất dữ liệu đã gõ ở Section I & III [UI-REGISTER-0238] |
| 4 | **Mô tả kiểm thử** | Xác minh chất lượng trải nghiệm và khả năng tiếp cận trang /register (khi form đang hiển thị đồng thời banner location.state.message và khung lỗi role='alert'). |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite dev/preview build qua API Gateway (:8080) hoặc MSW/axios mock cô lập; localStorage sạch trước mỗi case; cookie HttpOnly refresh token bật withCredentials: true; viewport chuẩn 1280x800 (và 360x800 cho responsive). |
| 6 | **Các bước thực hiện** | 1. Mở /register ở trạng thái 'state.message + validation error active'.<br>2. Thực hiện thao tác kiểm thử: Điền tên/email/thẻ -> click qua lại Monthly/Yearly 10 lần.<br>3. Kiểm tra DOM, accessibility tree và bố cục hiển thị. |
| 7 | **Dữ liệu để kiểm thử** | Điền tên/email/thẻ -> click qua lại Monthly/Yearly 10 lần; state=state.message + validation error active |
| 8 | **Kết quả mong đợi** | Mọi giá trị trong formData trừ planType được giữ nguyên 100%. Cả hai vùng thông báo phân tách rõ (role='status' vs role='alert'), không chồng chéo bố cục. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RegisterPage.jsx, AuthContext.jsx, api.js. |

### 239. UI-REGISTER-0239 — UX & A11y /register [trên Mobile 360x800 với thao tác chạm & bàn phím ảo]: Thay đổi gói liên tục 10 lần không gây re-render lỗi hay mất dữ liệu đã gõ ở Section I & III [UI-REGISTER-0239]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 239 |
| 2 | **ID/Mã kiểm thử** | UI-REGISTER-0239 |
| 3 | **Tên kiểm thử** | UX & A11y /register [trên Mobile 360x800 với thao tác chạm & bàn phím ảo]: Thay đổi gói liên tục 10 lần không gây re-render lỗi hay mất dữ liệu đã gõ ở Section I & III [UI-REGISTER-0239] |
| 4 | **Mô tả kiểm thử** | Xác minh chất lượng trải nghiệm và khả năng tiếp cận trang /register (trên Mobile 360x800 với thao tác chạm & bàn phím ảo). |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite dev/preview build qua API Gateway (:8080) hoặc MSW/axios mock cô lập; localStorage sạch trước mỗi case; cookie HttpOnly refresh token bật withCredentials: true; viewport chuẩn 1280x800 (và 360x800 cho responsive). |
| 6 | **Các bước thực hiện** | 1. Mở /register ở trạng thái 'Mobile 360x800 touch'.<br>2. Thực hiện thao tác kiểm thử: Điền tên/email/thẻ -> click qua lại Monthly/Yearly 10 lần.<br>3. Kiểm tra DOM, accessibility tree và bố cục hiển thị. |
| 7 | **Dữ liệu để kiểm thử** | Điền tên/email/thẻ -> click qua lại Monthly/Yearly 10 lần; state=Mobile 360x800 touch |
| 8 | **Kết quả mong đợi** | Mọi giá trị trong formData trừ planType được giữ nguyên 100%. Các cột xếp chồng 1 cột, vùng chạm >= 44px, không tràn ngang scrollWidth <= clientWidth. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RegisterPage.jsx, AuthContext.jsx, api.js. |

### 240. UI-REGISTER-0240 — UX & A11y /register [trên Tablet 768x1024 với prefers-reduced-motion: reduce]: Thay đổi gói liên tục 10 lần không gây re-render lỗi hay mất dữ liệu đã gõ ở Section I & III [UI-REGISTER-0240]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 240 |
| 2 | **ID/Mã kiểm thử** | UI-REGISTER-0240 |
| 3 | **Tên kiểm thử** | UX & A11y /register [trên Tablet 768x1024 với prefers-reduced-motion: reduce]: Thay đổi gói liên tục 10 lần không gây re-render lỗi hay mất dữ liệu đã gõ ở Section I & III [UI-REGISTER-0240] |
| 4 | **Mô tả kiểm thử** | Xác minh chất lượng trải nghiệm và khả năng tiếp cận trang /register (trên Tablet 768x1024 với prefers-reduced-motion: reduce). |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite dev/preview build qua API Gateway (:8080) hoặc MSW/axios mock cô lập; localStorage sạch trước mỗi case; cookie HttpOnly refresh token bật withCredentials: true; viewport chuẩn 1280x800 (và 360x800 cho responsive). |
| 6 | **Các bước thực hiện** | 1. Mở /register ở trạng thái 'Tablet 768x1024; reduced-motion'.<br>2. Thực hiện thao tác kiểm thử: Điền tên/email/thẻ -> click qua lại Monthly/Yearly 10 lần.<br>3. Kiểm tra DOM, accessibility tree và bố cục hiển thị. |
| 7 | **Dữ liệu để kiểm thử** | Điền tên/email/thẻ -> click qua lại Monthly/Yearly 10 lần; state=Tablet 768x1024; reduced-motion |
| 8 | **Kết quả mong đợi** | Mọi giá trị trong formData trừ planType được giữ nguyên 100%. Lưới 2 cột col-md-6 cân đối, hiệu ứng chuyển viền tôn trọng reduced-motion. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RegisterPage.jsx, AuthContext.jsx, api.js. |

### 241. UI-REGISTER-0241 — UX & A11y /register [trạng thái khởi tạo mặc định (gói YEARLY chưa tương tác)]: Nhập mật khẩu dài 128 ký tự trong #reg-password và #reg-confirm [UI-REGISTER-0241]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 241 |
| 2 | **ID/Mã kiểm thử** | UI-REGISTER-0241 |
| 3 | **Tên kiểm thử** | UX & A11y /register [trạng thái khởi tạo mặc định (gói YEARLY chưa tương tác)]: Nhập mật khẩu dài 128 ký tự trong #reg-password và #reg-confirm [UI-REGISTER-0241] |
| 4 | **Mô tả kiểm thử** | Xác minh chất lượng trải nghiệm và khả năng tiếp cận trang /register (trạng thái khởi tạo mặc định (gói YEARLY chưa tương tác)). |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite dev/preview build qua API Gateway (:8080) hoặc MSW/axios mock cô lập; localStorage sạch trước mỗi case; cookie HttpOnly refresh token bật withCredentials: true; viewport chuẩn 1280x800 (và 360x800 cho responsive). |
| 6 | **Các bước thực hiện** | 1. Mở /register ở trạng thái 'initial state YEARLY'.<br>2. Thực hiện thao tác kiểm thử: password = 128 chars.<br>3. Kiểm tra DOM, accessibility tree và bố cục hiển thị. |
| 7 | **Dữ liệu để kiểm thử** | password = 128 chars; state=initial state YEARLY |
| 8 | **Kết quả mong đợi** | Không bị tràn khung input (có padding-end pe-5 chừa chỗ cho nút mắt); hint khớp hoạt động bình thường. Kiểm chứng ngay sau mount lần đầu, 0 cảnh báo console hay lệch ARIA state. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RegisterPage.jsx, AuthContext.jsx, api.js. |

### 242. UI-REGISTER-0242 — UX & A11y /register [sau khi chuyển sang gói MONTHLY và bật hiển thị mật khẩu (Show password)]: Nhập mật khẩu dài 128 ký tự trong #reg-password và #reg-confirm [UI-REGISTER-0242]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 242 |
| 2 | **ID/Mã kiểm thử** | UI-REGISTER-0242 |
| 3 | **Tên kiểm thử** | UX & A11y /register [sau khi chuyển sang gói MONTHLY và bật hiển thị mật khẩu (Show password)]: Nhập mật khẩu dài 128 ký tự trong #reg-password và #reg-confirm [UI-REGISTER-0242] |
| 4 | **Mô tả kiểm thử** | Xác minh chất lượng trải nghiệm và khả năng tiếp cận trang /register (sau khi chuyển sang gói MONTHLY và bật hiển thị mật khẩu (Show password)). |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite dev/preview build qua API Gateway (:8080) hoặc MSW/axios mock cô lập; localStorage sạch trước mỗi case; cookie HttpOnly refresh token bật withCredentials: true; viewport chuẩn 1280x800 (và 360x800 cho responsive). |
| 6 | **Các bước thực hiện** | 1. Mở /register ở trạng thái 'planType=MONTHLY; showPassword=true'.<br>2. Thực hiện thao tác kiểm thử: password = 128 chars.<br>3. Kiểm tra DOM, accessibility tree và bố cục hiển thị. |
| 7 | **Dữ liệu để kiểm thử** | password = 128 chars; state=planType=MONTHLY; showPassword=true |
| 8 | **Kết quả mong đợi** | Không bị tràn khung input (có padding-end pe-5 chừa chỗ cho nút mắt); hint khớp hoạt động bình thường. Trạng thái aria-pressed='true' trên Monthly và aria-label='Hide password' đồng bộ chính xác trong Accessibility Tree. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RegisterPage.jsx, AuthContext.jsx, api.js. |

### 243. UI-REGISTER-0243 — UX & A11y /register [khi form đang hiển thị đồng thời banner location.state.message và khung lỗi role='alert']: Nhập mật khẩu dài 128 ký tự trong #reg-password và #reg-confirm [UI-REGISTER-0243]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 243 |
| 2 | **ID/Mã kiểm thử** | UI-REGISTER-0243 |
| 3 | **Tên kiểm thử** | UX & A11y /register [khi form đang hiển thị đồng thời banner location.state.message và khung lỗi role='alert']: Nhập mật khẩu dài 128 ký tự trong #reg-password và #reg-confirm [UI-REGISTER-0243] |
| 4 | **Mô tả kiểm thử** | Xác minh chất lượng trải nghiệm và khả năng tiếp cận trang /register (khi form đang hiển thị đồng thời banner location.state.message và khung lỗi role='alert'). |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite dev/preview build qua API Gateway (:8080) hoặc MSW/axios mock cô lập; localStorage sạch trước mỗi case; cookie HttpOnly refresh token bật withCredentials: true; viewport chuẩn 1280x800 (và 360x800 cho responsive). |
| 6 | **Các bước thực hiện** | 1. Mở /register ở trạng thái 'state.message + validation error active'.<br>2. Thực hiện thao tác kiểm thử: password = 128 chars.<br>3. Kiểm tra DOM, accessibility tree và bố cục hiển thị. |
| 7 | **Dữ liệu để kiểm thử** | password = 128 chars; state=state.message + validation error active |
| 8 | **Kết quả mong đợi** | Không bị tràn khung input (có padding-end pe-5 chừa chỗ cho nút mắt); hint khớp hoạt động bình thường. Cả hai vùng thông báo phân tách rõ (role='status' vs role='alert'), không chồng chéo bố cục. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RegisterPage.jsx, AuthContext.jsx, api.js. |

### 244. UI-REGISTER-0244 — UX & A11y /register [trên Mobile 360x800 với thao tác chạm & bàn phím ảo]: Nhập mật khẩu dài 128 ký tự trong #reg-password và #reg-confirm [UI-REGISTER-0244]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 244 |
| 2 | **ID/Mã kiểm thử** | UI-REGISTER-0244 |
| 3 | **Tên kiểm thử** | UX & A11y /register [trên Mobile 360x800 với thao tác chạm & bàn phím ảo]: Nhập mật khẩu dài 128 ký tự trong #reg-password và #reg-confirm [UI-REGISTER-0244] |
| 4 | **Mô tả kiểm thử** | Xác minh chất lượng trải nghiệm và khả năng tiếp cận trang /register (trên Mobile 360x800 với thao tác chạm & bàn phím ảo). |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite dev/preview build qua API Gateway (:8080) hoặc MSW/axios mock cô lập; localStorage sạch trước mỗi case; cookie HttpOnly refresh token bật withCredentials: true; viewport chuẩn 1280x800 (và 360x800 cho responsive). |
| 6 | **Các bước thực hiện** | 1. Mở /register ở trạng thái 'Mobile 360x800 touch'.<br>2. Thực hiện thao tác kiểm thử: password = 128 chars.<br>3. Kiểm tra DOM, accessibility tree và bố cục hiển thị. |
| 7 | **Dữ liệu để kiểm thử** | password = 128 chars; state=Mobile 360x800 touch |
| 8 | **Kết quả mong đợi** | Không bị tràn khung input (có padding-end pe-5 chừa chỗ cho nút mắt); hint khớp hoạt động bình thường. Các cột xếp chồng 1 cột, vùng chạm >= 44px, không tràn ngang scrollWidth <= clientWidth. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RegisterPage.jsx, AuthContext.jsx, api.js. |

### 245. UI-REGISTER-0245 — UX & A11y /register [trên Tablet 768x1024 với prefers-reduced-motion: reduce]: Nhập mật khẩu dài 128 ký tự trong #reg-password và #reg-confirm [UI-REGISTER-0245]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 245 |
| 2 | **ID/Mã kiểm thử** | UI-REGISTER-0245 |
| 3 | **Tên kiểm thử** | UX & A11y /register [trên Tablet 768x1024 với prefers-reduced-motion: reduce]: Nhập mật khẩu dài 128 ký tự trong #reg-password và #reg-confirm [UI-REGISTER-0245] |
| 4 | **Mô tả kiểm thử** | Xác minh chất lượng trải nghiệm và khả năng tiếp cận trang /register (trên Tablet 768x1024 với prefers-reduced-motion: reduce). |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite dev/preview build qua API Gateway (:8080) hoặc MSW/axios mock cô lập; localStorage sạch trước mỗi case; cookie HttpOnly refresh token bật withCredentials: true; viewport chuẩn 1280x800 (và 360x800 cho responsive). |
| 6 | **Các bước thực hiện** | 1. Mở /register ở trạng thái 'Tablet 768x1024; reduced-motion'.<br>2. Thực hiện thao tác kiểm thử: password = 128 chars.<br>3. Kiểm tra DOM, accessibility tree và bố cục hiển thị. |
| 7 | **Dữ liệu để kiểm thử** | password = 128 chars; state=Tablet 768x1024; reduced-motion |
| 8 | **Kết quả mong đợi** | Không bị tràn khung input (có padding-end pe-5 chừa chỗ cho nút mắt); hint khớp hoạt động bình thường. Lưới 2 cột col-md-6 cân đối, hiệu ứng chuyển viền tôn trọng reduced-motion. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RegisterPage.jsx, AuthContext.jsx, api.js. |

### 246. UI-REGISTER-0246 — UX & A11y /register [trạng thái khởi tạo mặc định (gói YEARLY chưa tương tác)]: Xóa sạch #reg-confirm sau khi đã khớp: khung #confirm-hint ẩn đi và viền trở về màu rule mặc định [UI-REGISTER-0246]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 246 |
| 2 | **ID/Mã kiểm thử** | UI-REGISTER-0246 |
| 3 | **Tên kiểm thử** | UX & A11y /register [trạng thái khởi tạo mặc định (gói YEARLY chưa tương tác)]: Xóa sạch #reg-confirm sau khi đã khớp: khung #confirm-hint ẩn đi và viền trở về màu rule mặc định [UI-REGISTER-0246] |
| 4 | **Mô tả kiểm thử** | Xác minh chất lượng trải nghiệm và khả năng tiếp cận trang /register (trạng thái khởi tạo mặc định (gói YEARLY chưa tương tác)). |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite dev/preview build qua API Gateway (:8080) hoặc MSW/axios mock cô lập; localStorage sạch trước mỗi case; cookie HttpOnly refresh token bật withCredentials: true; viewport chuẩn 1280x800 (và 360x800 cho responsive). |
| 6 | **Các bước thực hiện** | 1. Mở /register ở trạng thái 'initial state YEARLY'.<br>2. Thực hiện thao tác kiểm thử: Nhập khớp -> xóa trống confirmPassword.<br>3. Kiểm tra DOM, accessibility tree và bố cục hiển thị. |
| 7 | **Dữ liệu để kiểm thử** | Nhập khớp -> xóa trống confirmPassword; state=initial state YEARLY |
| 8 | **Kết quả mong đợi** | Không còn hiển thị dấu ✓ hay ✗ thừa khi confirmPassword rỗng. Kiểm chứng ngay sau mount lần đầu, 0 cảnh báo console hay lệch ARIA state. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RegisterPage.jsx, AuthContext.jsx, api.js. |

### 247. UI-REGISTER-0247 — UX & A11y /register [sau khi chuyển sang gói MONTHLY và bật hiển thị mật khẩu (Show password)]: Xóa sạch #reg-confirm sau khi đã khớp: khung #confirm-hint ẩn đi và viền trở về màu rule mặc định [UI-REGISTER-0247]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 247 |
| 2 | **ID/Mã kiểm thử** | UI-REGISTER-0247 |
| 3 | **Tên kiểm thử** | UX & A11y /register [sau khi chuyển sang gói MONTHLY và bật hiển thị mật khẩu (Show password)]: Xóa sạch #reg-confirm sau khi đã khớp: khung #confirm-hint ẩn đi và viền trở về màu rule mặc định [UI-REGISTER-0247] |
| 4 | **Mô tả kiểm thử** | Xác minh chất lượng trải nghiệm và khả năng tiếp cận trang /register (sau khi chuyển sang gói MONTHLY và bật hiển thị mật khẩu (Show password)). |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite dev/preview build qua API Gateway (:8080) hoặc MSW/axios mock cô lập; localStorage sạch trước mỗi case; cookie HttpOnly refresh token bật withCredentials: true; viewport chuẩn 1280x800 (và 360x800 cho responsive). |
| 6 | **Các bước thực hiện** | 1. Mở /register ở trạng thái 'planType=MONTHLY; showPassword=true'.<br>2. Thực hiện thao tác kiểm thử: Nhập khớp -> xóa trống confirmPassword.<br>3. Kiểm tra DOM, accessibility tree và bố cục hiển thị. |
| 7 | **Dữ liệu để kiểm thử** | Nhập khớp -> xóa trống confirmPassword; state=planType=MONTHLY; showPassword=true |
| 8 | **Kết quả mong đợi** | Không còn hiển thị dấu ✓ hay ✗ thừa khi confirmPassword rỗng. Trạng thái aria-pressed='true' trên Monthly và aria-label='Hide password' đồng bộ chính xác trong Accessibility Tree. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RegisterPage.jsx, AuthContext.jsx, api.js. |

### 248. UI-REGISTER-0248 — UX & A11y /register [khi form đang hiển thị đồng thời banner location.state.message và khung lỗi role='alert']: Xóa sạch #reg-confirm sau khi đã khớp: khung #confirm-hint ẩn đi và viền trở về màu rule mặc định [UI-REGISTER-0248]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 248 |
| 2 | **ID/Mã kiểm thử** | UI-REGISTER-0248 |
| 3 | **Tên kiểm thử** | UX & A11y /register [khi form đang hiển thị đồng thời banner location.state.message và khung lỗi role='alert']: Xóa sạch #reg-confirm sau khi đã khớp: khung #confirm-hint ẩn đi và viền trở về màu rule mặc định [UI-REGISTER-0248] |
| 4 | **Mô tả kiểm thử** | Xác minh chất lượng trải nghiệm và khả năng tiếp cận trang /register (khi form đang hiển thị đồng thời banner location.state.message và khung lỗi role='alert'). |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite dev/preview build qua API Gateway (:8080) hoặc MSW/axios mock cô lập; localStorage sạch trước mỗi case; cookie HttpOnly refresh token bật withCredentials: true; viewport chuẩn 1280x800 (và 360x800 cho responsive). |
| 6 | **Các bước thực hiện** | 1. Mở /register ở trạng thái 'state.message + validation error active'.<br>2. Thực hiện thao tác kiểm thử: Nhập khớp -> xóa trống confirmPassword.<br>3. Kiểm tra DOM, accessibility tree và bố cục hiển thị. |
| 7 | **Dữ liệu để kiểm thử** | Nhập khớp -> xóa trống confirmPassword; state=state.message + validation error active |
| 8 | **Kết quả mong đợi** | Không còn hiển thị dấu ✓ hay ✗ thừa khi confirmPassword rỗng. Cả hai vùng thông báo phân tách rõ (role='status' vs role='alert'), không chồng chéo bố cục. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RegisterPage.jsx, AuthContext.jsx, api.js. |

### 249. UI-REGISTER-0249 — UX & A11y /register [trên Mobile 360x800 với thao tác chạm & bàn phím ảo]: Xóa sạch #reg-confirm sau khi đã khớp: khung #confirm-hint ẩn đi và viền trở về màu rule mặc định [UI-REGISTER-0249]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 249 |
| 2 | **ID/Mã kiểm thử** | UI-REGISTER-0249 |
| 3 | **Tên kiểm thử** | UX & A11y /register [trên Mobile 360x800 với thao tác chạm & bàn phím ảo]: Xóa sạch #reg-confirm sau khi đã khớp: khung #confirm-hint ẩn đi và viền trở về màu rule mặc định [UI-REGISTER-0249] |
| 4 | **Mô tả kiểm thử** | Xác minh chất lượng trải nghiệm và khả năng tiếp cận trang /register (trên Mobile 360x800 với thao tác chạm & bàn phím ảo). |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite dev/preview build qua API Gateway (:8080) hoặc MSW/axios mock cô lập; localStorage sạch trước mỗi case; cookie HttpOnly refresh token bật withCredentials: true; viewport chuẩn 1280x800 (và 360x800 cho responsive). |
| 6 | **Các bước thực hiện** | 1. Mở /register ở trạng thái 'Mobile 360x800 touch'.<br>2. Thực hiện thao tác kiểm thử: Nhập khớp -> xóa trống confirmPassword.<br>3. Kiểm tra DOM, accessibility tree và bố cục hiển thị. |
| 7 | **Dữ liệu để kiểm thử** | Nhập khớp -> xóa trống confirmPassword; state=Mobile 360x800 touch |
| 8 | **Kết quả mong đợi** | Không còn hiển thị dấu ✓ hay ✗ thừa khi confirmPassword rỗng. Các cột xếp chồng 1 cột, vùng chạm >= 44px, không tràn ngang scrollWidth <= clientWidth. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RegisterPage.jsx, AuthContext.jsx, api.js. |

### 250. UI-REGISTER-0250 — UX & A11y /register [trên Tablet 768x1024 với prefers-reduced-motion: reduce]: Xóa sạch #reg-confirm sau khi đã khớp: khung #confirm-hint ẩn đi và viền trở về màu rule mặc định [UI-REGISTER-0250]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 250 |
| 2 | **ID/Mã kiểm thử** | UI-REGISTER-0250 |
| 3 | **Tên kiểm thử** | UX & A11y /register [trên Tablet 768x1024 với prefers-reduced-motion: reduce]: Xóa sạch #reg-confirm sau khi đã khớp: khung #confirm-hint ẩn đi và viền trở về màu rule mặc định [UI-REGISTER-0250] |
| 4 | **Mô tả kiểm thử** | Xác minh chất lượng trải nghiệm và khả năng tiếp cận trang /register (trên Tablet 768x1024 với prefers-reduced-motion: reduce). |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite dev/preview build qua API Gateway (:8080) hoặc MSW/axios mock cô lập; localStorage sạch trước mỗi case; cookie HttpOnly refresh token bật withCredentials: true; viewport chuẩn 1280x800 (và 360x800 cho responsive). |
| 6 | **Các bước thực hiện** | 1. Mở /register ở trạng thái 'Tablet 768x1024; reduced-motion'.<br>2. Thực hiện thao tác kiểm thử: Nhập khớp -> xóa trống confirmPassword.<br>3. Kiểm tra DOM, accessibility tree và bố cục hiển thị. |
| 7 | **Dữ liệu để kiểm thử** | Nhập khớp -> xóa trống confirmPassword; state=Tablet 768x1024; reduced-motion |
| 8 | **Kết quả mong đợi** | Không còn hiển thị dấu ✓ hay ✗ thừa khi confirmPassword rỗng. Lưới 2 cột col-md-6 cân đối, hiệu ứng chuyển viền tôn trọng reduced-motion. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu RegisterPage.jsx, AuthContext.jsx, api.js. |
