# UI-LOGIN — Trang đăng nhập `/login`, `AuthContext`, `ProtectedRoute` & Silent JWT Refresh

- **Service / Ứng dụng:** `11-frontend` — React 18 + Vite SPA (`frontend/src/`)
- **Phạm vi trang & thành phần:** `LoginPage`, `AuthContext`, `ProtectedRoute`, `Navbar`/`UserMenu`, và interceptor `api.js` (`refreshTokenPromise` single-flight)
- **Mã nguồn đối chiếu:** `frontend/src/pages/auth/LoginPage.jsx`, `frontend/src/context/AuthContext.jsx`, `frontend/src/components/common/ProtectedRoute.jsx`, `frontend/src/services/api.js`
- **Fixture chuẩn:** Guest / Member active / Member expired / Chef / Admin; ma trận returnUrl chống Open Redirect (`https://`, `//`, `/\`); 5 request 401 song song; lỗi HTTP 400–504 & offline.
- **Tổng số test case:** **250** (`Critical`: 114 · `Major`: 118 · `Minor`: 18)
- **Trạng thái thực thi:** Tất cả `Untested` — giữ trống `Kết quả thực tế`, `Người thực hiện`, `Ngày thực hiện` cho đến khi QA thực thi trên bản build mục tiêu.

## Danh sách nhanh

| STT | ID/Mã kiểm thử | Tên kiểm thử | Mức độ ưu tiên | Đánh giá |
|---:|---|---|---|---|
| 1 | `UI-LOGIN-0001` | Hiển thị đầy đủ cấu trúc 2 cột trang /login trên desktop (1280x800) [UI-LOGIN-0001] | Major | Untested |
| 2 | `UI-LOGIN-0002` | Ẩn panel hero trái và hiển thị header mobile trên /login ở viewport 360x800 [UI-LOGIN-0002] | Minor | Untested |
| 3 | `UI-LOGIN-0003` | Mặc định ô mật khẩu có type='password' và nút toggle mang aria-label='Show password' [UI-LOGIN-0003] | Major | Untested |
| 4 | `UI-LOGIN-0004` | Nhấn nút Show/Hide password chuyển đổi qua lại type='text' và type='password' mà không submit form [UI-LOGIN-0004] | Major | Untested |
| 5 | `UI-LOGIN-0005` | Liên kết CTA 'Subscribe & Register — $10/mo or $100/yr' điều hướng sang /register [UI-LOGIN-0005] | Minor | Untested |
| 6 | `UI-LOGIN-0006` | Kiểm tra thuộc tính autoComplete='username' và autoComplete='current-password' cho password manager [UI-LOGIN-0006] | Minor | Untested |
| 7 | `UI-LOGIN-0007` | Hỗ trợ submit form bằng phím Enter khi focus đang ở ô Password [UI-LOGIN-0007] | Major | Untested |
| 8 | `UI-LOGIN-0008` | Trạng thái loading khi request đăng nhập đang chờ phản hồi: vô hiệu hóa nút Sign In và hiển thị spinner [UI-LOGIN-0008] | Critical | Untested |
| 9 | `UI-LOGIN-0009` | Xóa thông báo lỗi cũ ngay khi người dùng submit lại form [UI-LOGIN-0009] | Minor | Untested |
| 10 | `UI-LOGIN-0010` | Thông báo lỗi hiển thị trong phần tử role='alert' để screen reader đọc ngay lập tức [UI-LOGIN-0010] | Major | Untested |
| 11 | `UI-LOGIN-0011` | Validation & đầu vào /login: Cả email và password đều trống (bypass HTML5 required) [UI-LOGIN-0011] | Critical | Untested |
| 12 | `UI-LOGIN-0012` | Validation & đầu vào /login: Email chỉ gồm khoảng trắng '   ' và password hợp lệ [UI-LOGIN-0012] | Critical | Untested |
| 13 | `UI-LOGIN-0013` | Validation & đầu vào /login: Email hợp lệ nhưng password trống hoàn toàn [UI-LOGIN-0013] | Critical | Untested |
| 14 | `UI-LOGIN-0014` | Validation & đầu vào /login: Email hợp lệ nhưng password chỉ có 1 dấu cách ' ' (lưu ý LoginPage chỉ check !password không trim password) [UI-LOGIN-0014] | Major | Untested |
| 15 | `UI-LOGIN-0015` | Validation & đầu vào /login: Email có khoảng trắng đầu/cuối '  member@qa.local  ' [UI-LOGIN-0015] | Major | Untested |
| 16 | `UI-LOGIN-0016` | Validation & đầu vào /login: Đăng nhập bằng username thay vì email ('qa_member') [UI-LOGIN-0016] | Critical | Untested |
| 17 | `UI-LOGIN-0017` | Validation & đầu vào /login: Username chứa ký tự gạch dưới và dấu chấm ('chef.james_01') [UI-LOGIN-0017] | Minor | Untested |
| 18 | `UI-LOGIN-0018` | Validation & đầu vào /login: Email chữ hoa lẫn thường ('QA.Member@Example.COM') [UI-LOGIN-0018] | Major | Untested |
| 19 | `UI-LOGIN-0019` | Validation & đầu vào /login: Email chứa dấu cộng sub-addressing ('member+qa1@example.com') [UI-LOGIN-0019] | Minor | Untested |
| 20 | `UI-LOGIN-0020` | Validation & đầu vào /login: Chuỗi XSS sentinel trong ô emailOrUsername [UI-LOGIN-0020] | Critical | Untested |
| 21 | `UI-LOGIN-0021` | Validation & đầu vào /login: Chuỗi SQL injection sentinel trong ô emailOrUsername [UI-LOGIN-0021] | Critical | Untested |
| 22 | `UI-LOGIN-0022` | Validation & đầu vào /login: Đầu vào quá dài 500 ký tự ở emailOrUsername [UI-LOGIN-0022] | Minor | Untested |
| 23 | `UI-LOGIN-0023` | Validation & đầu vào /login: Mật khẩu chứa ký tự Unicode tiếng Việt và emoji [UI-LOGIN-0023] | Minor | Untested |
| 24 | `UI-LOGIN-0024` | Validation & đầu vào /login: Mật khẩu chứa ký tự đặc biệt HTML (<>&"') [UI-LOGIN-0024] | Major | Untested |
| 25 | `UI-LOGIN-0025` | Validation & đầu vào /login: Ký tự điều khiển tab/newline dán vào emailOrUsername [UI-LOGIN-0025] | Minor | Untested |
| 26 | `UI-LOGIN-0026` | Validation & đầu vào /login: Email quốc tế IDN/Unicode ('người.dùng@qa.local') [UI-LOGIN-0026] | Minor | Untested |
| 27 | `UI-LOGIN-0027` | Validation & đầu vào /login: Submit form khi state loading=true thông qua sự kiện submit trực tiếp (JS dispatch) [UI-LOGIN-0027] | Major | Untested |
| 28 | `UI-LOGIN-0028` | Validation & đầu vào /login: Chuyển đổi qua lại giữa 2 lỗi validation liên tiếp [UI-LOGIN-0028] | Minor | Untested |
| 29 | `UI-LOGIN-0029` | Validation & đầu vào /login: Gõ lại vào ô input sau khi hiện lỗi 401 [UI-LOGIN-0029] | Minor | Untested |
| 30 | `UI-LOGIN-0030` | Validation & đầu vào /login: Mất kết nối mạng (Axios Network Error không có err.response) [UI-LOGIN-0030] | Critical | Untested |
| 31 | `UI-LOGIN-0031` | Điều hướng sau đăng nhập [MEMBER] với returnLocation: không có location.state.from [UI-LOGIN-0031] | Critical | Untested |
| 32 | `UI-LOGIN-0032` | Điều hướng sau đăng nhập [MEMBER] với returnLocation: from.pathname='/' [UI-LOGIN-0032] | Major | Untested |
| 33 | `UI-LOGIN-0033` | Điều hướng sau đăng nhập [MEMBER] với returnLocation: from.pathname='/profile' [UI-LOGIN-0033] | Major | Untested |
| 34 | `UI-LOGIN-0034` | Điều hướng sau đăng nhập [MEMBER] với returnLocation: from.pathname='/recipes/501' [UI-LOGIN-0034] | Major | Untested |
| 35 | `UI-LOGIN-0035` | Điều hướng sau đăng nhập [MEMBER] với returnLocation: from.pathname='/recipes/502' kèm search & hash [UI-LOGIN-0035] | Major | Untested |
| 36 | `UI-LOGIN-0036` | Điều hướng sau đăng nhập [MEMBER] với returnLocation: from.pathname='/my-recipes' [UI-LOGIN-0036] | Major | Untested |
| 37 | `UI-LOGIN-0037` | Điều hướng sau đăng nhập [MEMBER] với returnLocation: from.pathname='/contests/3001' [UI-LOGIN-0037] | Major | Untested |
| 38 | `UI-LOGIN-0038` | Điều hướng sau đăng nhập [MEMBER] với returnLocation: from.pathname='/admin' kèm ?tab=contests [UI-LOGIN-0038] | Critical | Untested |
| 39 | `UI-LOGIN-0039` | Điều hướng sau đăng nhập [MEMBER] với returnLocation: from.pathname='https://evil.example/phish' (Open Redirect URL tuyệt đối) [UI-LOGIN-0039] | Critical | Untested |
| 40 | `UI-LOGIN-0040` | Điều hướng sau đăng nhập [MEMBER] với returnLocation: from.pathname='//evil.example/phish' (Protocol-relative Open Redirect) [UI-LOGIN-0040] | Critical | Untested |
| 41 | `UI-LOGIN-0041` | Điều hướng sau đăng nhập [MEMBER] với returnLocation: from.pathname='///evil.example' (Triple slash) [UI-LOGIN-0041] | Major | Untested |
| 42 | `UI-LOGIN-0042` | Điều hướng sau đăng nhập [MEMBER] với returnLocation: from.pathname='/\evil.example' (Backslash bypass kiểm toán bảo mật) [UI-LOGIN-0042] | Critical | Untested |
| 43 | `UI-LOGIN-0043` | Điều hướng sau đăng nhập [MEMBER] với returnLocation: from.pathname='javascript:alert(1)' [UI-LOGIN-0043] | Critical | Untested |
| 44 | `UI-LOGIN-0044` | Điều hướng sau đăng nhập [MEMBER] với returnLocation: from.pathname=12345 (sai kiểu không phải string) [UI-LOGIN-0044] | Major | Untested |
| 45 | `UI-LOGIN-0045` | Điều hướng sau đăng nhập [MEMBER] với returnLocation: from=null hoặc {} rỗng [UI-LOGIN-0045] | Major | Untested |
| 46 | `UI-LOGIN-0046` | Điều hướng sau đăng nhập [EXPIRED_MEMBER] với returnLocation: không có location.state.from [UI-LOGIN-0046] | Critical | Untested |
| 47 | `UI-LOGIN-0047` | Điều hướng sau đăng nhập [EXPIRED_MEMBER] với returnLocation: from.pathname='/' [UI-LOGIN-0047] | Major | Untested |
| 48 | `UI-LOGIN-0048` | Điều hướng sau đăng nhập [EXPIRED_MEMBER] với returnLocation: from.pathname='/profile' [UI-LOGIN-0048] | Major | Untested |
| 49 | `UI-LOGIN-0049` | Điều hướng sau đăng nhập [EXPIRED_MEMBER] với returnLocation: from.pathname='/recipes/501' [UI-LOGIN-0049] | Major | Untested |
| 50 | `UI-LOGIN-0050` | Điều hướng sau đăng nhập [EXPIRED_MEMBER] với returnLocation: from.pathname='/recipes/502' kèm search & hash [UI-LOGIN-0050] | Major | Untested |
| 51 | `UI-LOGIN-0051` | Điều hướng sau đăng nhập [EXPIRED_MEMBER] với returnLocation: from.pathname='/my-recipes' [UI-LOGIN-0051] | Major | Untested |
| 52 | `UI-LOGIN-0052` | Điều hướng sau đăng nhập [EXPIRED_MEMBER] với returnLocation: from.pathname='/contests/3001' [UI-LOGIN-0052] | Major | Untested |
| 53 | `UI-LOGIN-0053` | Điều hướng sau đăng nhập [EXPIRED_MEMBER] với returnLocation: from.pathname='/admin' kèm ?tab=contests [UI-LOGIN-0053] | Critical | Untested |
| 54 | `UI-LOGIN-0054` | Điều hướng sau đăng nhập [EXPIRED_MEMBER] với returnLocation: from.pathname='https://evil.example/phish' (Open Redirect URL tuyệt đối) [UI-LOGIN-0054] | Critical | Untested |
| 55 | `UI-LOGIN-0055` | Điều hướng sau đăng nhập [EXPIRED_MEMBER] với returnLocation: from.pathname='//evil.example/phish' (Protocol-relative Open Redirect) [UI-LOGIN-0055] | Critical | Untested |
| 56 | `UI-LOGIN-0056` | Điều hướng sau đăng nhập [EXPIRED_MEMBER] với returnLocation: from.pathname='///evil.example' (Triple slash) [UI-LOGIN-0056] | Major | Untested |
| 57 | `UI-LOGIN-0057` | Điều hướng sau đăng nhập [EXPIRED_MEMBER] với returnLocation: from.pathname='/\evil.example' (Backslash bypass kiểm toán bảo mật) [UI-LOGIN-0057] | Critical | Untested |
| 58 | `UI-LOGIN-0058` | Điều hướng sau đăng nhập [EXPIRED_MEMBER] với returnLocation: from.pathname='javascript:alert(1)' [UI-LOGIN-0058] | Critical | Untested |
| 59 | `UI-LOGIN-0059` | Điều hướng sau đăng nhập [EXPIRED_MEMBER] với returnLocation: from.pathname=12345 (sai kiểu không phải string) [UI-LOGIN-0059] | Major | Untested |
| 60 | `UI-LOGIN-0060` | Điều hướng sau đăng nhập [EXPIRED_MEMBER] với returnLocation: from=null hoặc {} rỗng [UI-LOGIN-0060] | Major | Untested |
| 61 | `UI-LOGIN-0061` | Điều hướng sau đăng nhập [CHEF] với returnLocation: không có location.state.from [UI-LOGIN-0061] | Critical | Untested |
| 62 | `UI-LOGIN-0062` | Điều hướng sau đăng nhập [CHEF] với returnLocation: from.pathname='/' [UI-LOGIN-0062] | Major | Untested |
| 63 | `UI-LOGIN-0063` | Điều hướng sau đăng nhập [CHEF] với returnLocation: from.pathname='/profile' [UI-LOGIN-0063] | Major | Untested |
| 64 | `UI-LOGIN-0064` | Điều hướng sau đăng nhập [CHEF] với returnLocation: from.pathname='/recipes/501' [UI-LOGIN-0064] | Major | Untested |
| 65 | `UI-LOGIN-0065` | Điều hướng sau đăng nhập [CHEF] với returnLocation: from.pathname='/recipes/502' kèm search & hash [UI-LOGIN-0065] | Major | Untested |
| 66 | `UI-LOGIN-0066` | Điều hướng sau đăng nhập [CHEF] với returnLocation: from.pathname='/my-recipes' [UI-LOGIN-0066] | Major | Untested |
| 67 | `UI-LOGIN-0067` | Điều hướng sau đăng nhập [CHEF] với returnLocation: from.pathname='/contests/3001' [UI-LOGIN-0067] | Major | Untested |
| 68 | `UI-LOGIN-0068` | Điều hướng sau đăng nhập [CHEF] với returnLocation: from.pathname='/admin' kèm ?tab=contests [UI-LOGIN-0068] | Critical | Untested |
| 69 | `UI-LOGIN-0069` | Điều hướng sau đăng nhập [CHEF] với returnLocation: from.pathname='https://evil.example/phish' (Open Redirect URL tuyệt đối) [UI-LOGIN-0069] | Critical | Untested |
| 70 | `UI-LOGIN-0070` | Điều hướng sau đăng nhập [CHEF] với returnLocation: from.pathname='//evil.example/phish' (Protocol-relative Open Redirect) [UI-LOGIN-0070] | Critical | Untested |
| 71 | `UI-LOGIN-0071` | Điều hướng sau đăng nhập [CHEF] với returnLocation: from.pathname='///evil.example' (Triple slash) [UI-LOGIN-0071] | Major | Untested |
| 72 | `UI-LOGIN-0072` | Điều hướng sau đăng nhập [CHEF] với returnLocation: from.pathname='/\evil.example' (Backslash bypass kiểm toán bảo mật) [UI-LOGIN-0072] | Critical | Untested |
| 73 | `UI-LOGIN-0073` | Điều hướng sau đăng nhập [CHEF] với returnLocation: from.pathname='javascript:alert(1)' [UI-LOGIN-0073] | Critical | Untested |
| 74 | `UI-LOGIN-0074` | Điều hướng sau đăng nhập [CHEF] với returnLocation: from.pathname=12345 (sai kiểu không phải string) [UI-LOGIN-0074] | Major | Untested |
| 75 | `UI-LOGIN-0075` | Điều hướng sau đăng nhập [CHEF] với returnLocation: from=null hoặc {} rỗng [UI-LOGIN-0075] | Major | Untested |
| 76 | `UI-LOGIN-0076` | Điều hướng sau đăng nhập [ADMIN] với returnLocation: không có location.state.from [UI-LOGIN-0076] | Critical | Untested |
| 77 | `UI-LOGIN-0077` | Điều hướng sau đăng nhập [ADMIN] với returnLocation: from.pathname='/' [UI-LOGIN-0077] | Major | Untested |
| 78 | `UI-LOGIN-0078` | Điều hướng sau đăng nhập [ADMIN] với returnLocation: from.pathname='/profile' [UI-LOGIN-0078] | Major | Untested |
| 79 | `UI-LOGIN-0079` | Điều hướng sau đăng nhập [ADMIN] với returnLocation: from.pathname='/recipes/501' [UI-LOGIN-0079] | Major | Untested |
| 80 | `UI-LOGIN-0080` | Điều hướng sau đăng nhập [ADMIN] với returnLocation: from.pathname='/recipes/502' kèm search & hash [UI-LOGIN-0080] | Major | Untested |
| 81 | `UI-LOGIN-0081` | Điều hướng sau đăng nhập [ADMIN] với returnLocation: from.pathname='/my-recipes' [UI-LOGIN-0081] | Major | Untested |
| 82 | `UI-LOGIN-0082` | Điều hướng sau đăng nhập [ADMIN] với returnLocation: from.pathname='/contests/3001' [UI-LOGIN-0082] | Major | Untested |
| 83 | `UI-LOGIN-0083` | Điều hướng sau đăng nhập [ADMIN] với returnLocation: from.pathname='/admin' kèm ?tab=contests [UI-LOGIN-0083] | Critical | Untested |
| 84 | `UI-LOGIN-0084` | Điều hướng sau đăng nhập [ADMIN] với returnLocation: from.pathname='https://evil.example/phish' (Open Redirect URL tuyệt đối) [UI-LOGIN-0084] | Critical | Untested |
| 85 | `UI-LOGIN-0085` | Điều hướng sau đăng nhập [ADMIN] với returnLocation: from.pathname='//evil.example/phish' (Protocol-relative Open Redirect) [UI-LOGIN-0085] | Critical | Untested |
| 86 | `UI-LOGIN-0086` | Điều hướng sau đăng nhập [ADMIN] với returnLocation: from.pathname='///evil.example' (Triple slash) [UI-LOGIN-0086] | Major | Untested |
| 87 | `UI-LOGIN-0087` | Điều hướng sau đăng nhập [ADMIN] với returnLocation: from.pathname='/\evil.example' (Backslash bypass kiểm toán bảo mật) [UI-LOGIN-0087] | Critical | Untested |
| 88 | `UI-LOGIN-0088` | Điều hướng sau đăng nhập [ADMIN] với returnLocation: from.pathname='javascript:alert(1)' [UI-LOGIN-0088] | Critical | Untested |
| 89 | `UI-LOGIN-0089` | Điều hướng sau đăng nhập [ADMIN] với returnLocation: from.pathname=12345 (sai kiểu không phải string) [UI-LOGIN-0089] | Major | Untested |
| 90 | `UI-LOGIN-0090` | Điều hướng sau đăng nhập [ADMIN] với returnLocation: from=null hoặc {} rỗng [UI-LOGIN-0090] | Major | Untested |
| 91 | `UI-LOGIN-0091` | ADMIN đã đăng nhập truy cập trực tiếp /login [UI-LOGIN-0091] | Critical | Untested |
| 92 | `UI-LOGIN-0092` | CHEF đã đăng nhập truy cập trực tiếp /login [UI-LOGIN-0092] | Critical | Untested |
| 93 | `UI-LOGIN-0093` | Kiểm toán: MEMBER đã đăng nhập truy cập trực tiếp /login [UI-LOGIN-0093] | Major | Untested |
| 94 | `UI-LOGIN-0094` | ADMIN đăng nhập xong với returnUrl='/recipes/501' — kiểm tra race condition giữa handleSubmit và useEffect [UI-LOGIN-0094] | Critical | Untested |
| 95 | `UI-LOGIN-0095` | CHEF đăng nhập xong với returnUrl='/recipes/501' — kiểm tra race condition useEffect [UI-LOGIN-0095] | Major | Untested |
| 96 | `UI-LOGIN-0096` | ProtectedRoute [/profile] với actor: Guest chưa đăng nhập [UI-LOGIN-0096] | Critical | Untested |
| 97 | `UI-LOGIN-0097` | ProtectedRoute [/profile] với actor: AuthContext đang loading=true [UI-LOGIN-0097] | Critical | Untested |
| 98 | `UI-LOGIN-0098` | ProtectedRoute [/profile] với actor: MEMBER đã đăng nhập [UI-LOGIN-0098] | Major | Untested |
| 99 | `UI-LOGIN-0099` | ProtectedRoute [/profile] với actor: CHEF đã đăng nhập [UI-LOGIN-0099] | Major | Untested |
| 100 | `UI-LOGIN-0100` | ProtectedRoute [/profile] với actor: ADMIN đã đăng nhập [UI-LOGIN-0100] | Major | Untested |
| 101 | `UI-LOGIN-0101` | ProtectedRoute [/my-recipes] với actor: Guest chưa đăng nhập [UI-LOGIN-0101] | Critical | Untested |
| 102 | `UI-LOGIN-0102` | ProtectedRoute [/my-recipes] với actor: AuthContext đang loading=true [UI-LOGIN-0102] | Critical | Untested |
| 103 | `UI-LOGIN-0103` | ProtectedRoute [/my-recipes] với actor: MEMBER đã đăng nhập [UI-LOGIN-0103] | Major | Untested |
| 104 | `UI-LOGIN-0104` | ProtectedRoute [/my-recipes] với actor: CHEF đã đăng nhập [UI-LOGIN-0104] | Major | Untested |
| 105 | `UI-LOGIN-0105` | ProtectedRoute [/my-recipes] với actor: ADMIN đã đăng nhập [UI-LOGIN-0105] | Major | Untested |
| 106 | `UI-LOGIN-0106` | ProtectedRoute [/chef] với actor: Guest chưa đăng nhập [UI-LOGIN-0106] | Critical | Untested |
| 107 | `UI-LOGIN-0107` | ProtectedRoute [/chef] với actor: AuthContext đang loading=true [UI-LOGIN-0107] | Critical | Untested |
| 108 | `UI-LOGIN-0108` | ProtectedRoute [/chef] với actor: MEMBER đã đăng nhập [UI-LOGIN-0108] | Critical | Untested |
| 109 | `UI-LOGIN-0109` | ProtectedRoute [/chef] với actor: CHEF đã đăng nhập [UI-LOGIN-0109] | Major | Untested |
| 110 | `UI-LOGIN-0110` | ProtectedRoute [/chef] với actor: ADMIN đã đăng nhập [UI-LOGIN-0110] | Major | Untested |
| 111 | `UI-LOGIN-0111` | ProtectedRoute [/admin] với actor: Guest chưa đăng nhập [UI-LOGIN-0111] | Critical | Untested |
| 112 | `UI-LOGIN-0112` | ProtectedRoute [/admin] với actor: AuthContext đang loading=true [UI-LOGIN-0112] | Critical | Untested |
| 113 | `UI-LOGIN-0113` | ProtectedRoute [/admin] với actor: MEMBER đã đăng nhập [UI-LOGIN-0113] | Critical | Untested |
| 114 | `UI-LOGIN-0114` | ProtectedRoute [/admin] với actor: CHEF đã đăng nhập [UI-LOGIN-0114] | Critical | Untested |
| 115 | `UI-LOGIN-0115` | ProtectedRoute [/admin] với actor: ADMIN đã đăng nhập [UI-LOGIN-0115] | Critical | Untested |
| 116 | `UI-LOGIN-0116` | ProtectedRoute [/admin?tab=recipes] với actor: Guest chưa đăng nhập [UI-LOGIN-0116] | Critical | Untested |
| 117 | `UI-LOGIN-0117` | ProtectedRoute [/admin?tab=recipes] với actor: AuthContext đang loading=true [UI-LOGIN-0117] | Critical | Untested |
| 118 | `UI-LOGIN-0118` | ProtectedRoute [/admin?tab=recipes] với actor: MEMBER đã đăng nhập [UI-LOGIN-0118] | Critical | Untested |
| 119 | `UI-LOGIN-0119` | ProtectedRoute [/admin?tab=recipes] với actor: CHEF đã đăng nhập [UI-LOGIN-0119] | Critical | Untested |
| 120 | `UI-LOGIN-0120` | ProtectedRoute [/admin?tab=recipes] với actor: ADMIN đã đăng nhập [UI-LOGIN-0120] | Critical | Untested |
| 121 | `UI-LOGIN-0121` | ProtectedRoute [/admin?tab=members] với actor: Guest chưa đăng nhập [UI-LOGIN-0121] | Critical | Untested |
| 122 | `UI-LOGIN-0122` | ProtectedRoute [/admin?tab=members] với actor: AuthContext đang loading=true [UI-LOGIN-0122] | Critical | Untested |
| 123 | `UI-LOGIN-0123` | ProtectedRoute [/admin?tab=members] với actor: MEMBER đã đăng nhập [UI-LOGIN-0123] | Critical | Untested |
| 124 | `UI-LOGIN-0124` | ProtectedRoute [/admin?tab=members] với actor: CHEF đã đăng nhập [UI-LOGIN-0124] | Critical | Untested |
| 125 | `UI-LOGIN-0125` | ProtectedRoute [/admin?tab=members] với actor: ADMIN đã đăng nhập [UI-LOGIN-0125] | Critical | Untested |
| 126 | `UI-LOGIN-0126` | ProtectedRoute [/admin/subpath] với actor: Guest chưa đăng nhập [UI-LOGIN-0126] | Critical | Untested |
| 127 | `UI-LOGIN-0127` | ProtectedRoute [/admin/subpath] với actor: AuthContext đang loading=true [UI-LOGIN-0127] | Critical | Untested |
| 128 | `UI-LOGIN-0128` | ProtectedRoute [/admin/subpath] với actor: MEMBER đã đăng nhập [UI-LOGIN-0128] | Critical | Untested |
| 129 | `UI-LOGIN-0129` | ProtectedRoute [/admin/subpath] với actor: CHEF đã đăng nhập [UI-LOGIN-0129] | Critical | Untested |
| 130 | `UI-LOGIN-0130` | ProtectedRoute [/admin/subpath] với actor: ADMIN đã đăng nhập [UI-LOGIN-0130] | Critical | Untested |
| 131 | `UI-LOGIN-0131` | ProtectedRoute [/my-recipes?tab=tips] với actor: Guest chưa đăng nhập [UI-LOGIN-0131] | Critical | Untested |
| 132 | `UI-LOGIN-0132` | ProtectedRoute [/my-recipes?tab=tips] với actor: AuthContext đang loading=true [UI-LOGIN-0132] | Critical | Untested |
| 133 | `UI-LOGIN-0133` | ProtectedRoute [/my-recipes?tab=tips] với actor: MEMBER đã đăng nhập [UI-LOGIN-0133] | Major | Untested |
| 134 | `UI-LOGIN-0134` | ProtectedRoute [/my-recipes?tab=tips] với actor: CHEF đã đăng nhập [UI-LOGIN-0134] | Major | Untested |
| 135 | `UI-LOGIN-0135` | ProtectedRoute [/my-recipes?tab=tips] với actor: ADMIN đã đăng nhập [UI-LOGIN-0135] | Major | Untested |
| 136 | `UI-LOGIN-0136` | Hydration khởi động khi localStorage có token hợp lệ: gọi GET /api/auth/me và set user [UI-LOGIN-0136] | Critical | Untested |
| 137 | `UI-LOGIN-0137` | Hydration khởi động khi localStorage trống: không gọi GET /api/auth/me [UI-LOGIN-0137] | Major | Untested |
| 138 | `UI-LOGIN-0138` | Hydration khi /api/auth/me trả { success: false } [UI-LOGIN-0138] | Critical | Untested |
| 139 | `UI-LOGIN-0139` | Hydration khi /api/auth/me trả 401 và refresh-token thất bại [UI-LOGIN-0139] | Critical | Untested |
| 140 | `UI-LOGIN-0140` | Hydration khi /api/auth/me trả 401 nhưng silent refresh-token thành công [UI-LOGIN-0140] | Critical | Untested |
| 141 | `UI-LOGIN-0141` | Hydration khi mạng offline (/auth/me lỗi 503/Network Error) [UI-LOGIN-0141] | Major | Untested |
| 142 | `UI-LOGIN-0142` | Request interceptor tự động gắn header Authorization: Bearer <token> cho mọi API gọi qua api.js [UI-LOGIN-0142] | Critical | Untested |
| 143 | `UI-LOGIN-0143` | Request interceptor không gắn header Authorization khi localStorage không có token [UI-LOGIN-0143] | Major | Untested |
| 144 | `UI-LOGIN-0144` | axios instance bật withCredentials: true để gửi HttpOnly refresh cookie qua Gateway [UI-LOGIN-0144] | Critical | Untested |
| 145 | `UI-LOGIN-0145` | Silent refresh thành công trên API nghiệp vụ (GET /users/profile trả 401 lần 1) [UI-LOGIN-0145] | Critical | Untested |
| 146 | `UI-LOGIN-0146` | Chống vòng lặp vô hạn: retry lần 2 vẫn trả 401 không kích hoạt refresh lại nhờ cờ _retry=true [UI-LOGIN-0146] | Critical | Untested |
| 147 | `UI-LOGIN-0147` | Không kích hoạt silent refresh cho endpoint /auth/login khi trả 401 [UI-LOGIN-0147] | Critical | Untested |
| 148 | `UI-LOGIN-0148` | Không kích hoạt silent refresh cho endpoint /auth/register khi trả 401 [UI-LOGIN-0148] | Major | Untested |
| 149 | `UI-LOGIN-0149` | Không kích hoạt silent refresh cho endpoint /auth/refresh-token khi trả 401 [UI-LOGIN-0149] | Critical | Untested |
| 150 | `UI-LOGIN-0150` | Không kích hoạt silent refresh cho endpoint /auth/logout khi trả 401 [UI-LOGIN-0150] | Major | Untested |
| 151 | `UI-LOGIN-0151` | Hàng đợi đồng thời (refreshTokenPromise single-flight): 5 request song song cùng nhận 401 [UI-LOGIN-0151] | Critical | Untested |
| 152 | `UI-LOGIN-0152` | Giải phóng refreshTokenPromise trong khối finally sau khi refresh thành công [UI-LOGIN-0152] | Critical | Untested |
| 153 | `UI-LOGIN-0153` | Giải phóng refreshTokenPromise trong khối finally sau khi refresh thất bại [UI-LOGIN-0153] | Critical | Untested |
| 154 | `UI-LOGIN-0154` | Refresh-token trả HTTP 200 nhưng { success: false } hoặc thiếu data.token [UI-LOGIN-0154] | Critical | Untested |
| 155 | `UI-LOGIN-0155` | Kiểm toán bảo mật AuthContext.logout(): không gọi POST /api/auth/logout lên server [UI-LOGIN-0155] | Critical | Untested |
| 156 | `UI-LOGIN-0156` | Kiểm toán đồng bộ state: api.js xóa localStorage khi refresh thất bại nhưng AuthContext.user chưa tự reset [UI-LOGIN-0156] | Critical | Untested |
| 157 | `UI-LOGIN-0157` | Kiểm toán dư thừa request: sau login() gọi setToken(jwtToken) kích hoạt lại useEffect([token]) gọi thừa GET /api/auth/me [UI-LOGIN-0157] | Major | Untested |
| 158 | `UI-LOGIN-0158` | Logout gọi unregisterCurrentWebPushToken(activeToken) với token trước khi xóa localStorage [UI-LOGIN-0158] | Major | Untested |
| 159 | `UI-LOGIN-0159` | Logout khi chưa từng bật Web Push (không có jamesthew_fcm_token) [UI-LOGIN-0159] | Minor | Untested |
| 160 | `UI-LOGIN-0160` | useAuth() gọi ngoài <AuthProvider> ném Error tường minh [UI-LOGIN-0160] | Minor | Untested |
| 161 | `UI-LOGIN-0161` | useOptionalAuth() gọi ngoài <AuthProvider> trả fallback Guest an toàn [UI-LOGIN-0161] | Minor | Untested |
| 162 | `UI-LOGIN-0162` | refreshUser() cập nhật lại thông tin user mới nhất mà không văng lỗi khi mạng chập chờn [UI-LOGIN-0162] | Minor | Untested |
| 163 | `UI-LOGIN-0163` | updateUser(partial) trộn trường mới vào user hiện có và giữ nguyên null khi chưa đăng nhập [UI-LOGIN-0163] | Minor | Untested |
| 164 | `UI-LOGIN-0164` | Navbar UserMenu hiển thị đúng các liên kết theo role (MEMBER vs CHEF vs ADMIN) [UI-LOGIN-0164] | Critical | Untested |
| 165 | `UI-LOGIN-0165` | Đồng bộ giao diện sau khi Logout từ trang bảo vệ (/profile hoặc /admin) [UI-LOGIN-0165] | Critical | Untested |
| 166 | `UI-LOGIN-0166` | Xử lý phản hồi HTTP 400 (Invalid request payload.) từ /login trực tiếp [UI-LOGIN-0166] | Major | Untested |
| 167 | `UI-LOGIN-0167` | Xử lý phản hồi HTTP 400 (Invalid request payload.) từ redirect ProtectedRoute (/profile) [UI-LOGIN-0167] | Major | Untested |
| 168 | `UI-LOGIN-0168` | Xử lý phản hồi HTTP 400 (Invalid request payload.) trên viewport mobile 360x800 [UI-LOGIN-0168] | Major | Untested |
| 169 | `UI-LOGIN-0169` | Xử lý phản hồi HTTP 401 (Invalid email/username or password.) từ /login trực tiếp [UI-LOGIN-0169] | Critical | Untested |
| 170 | `UI-LOGIN-0170` | Xử lý phản hồi HTTP 401 (Invalid email/username or password.) từ redirect ProtectedRoute (/profile) [UI-LOGIN-0170] | Critical | Untested |
| 171 | `UI-LOGIN-0171` | Xử lý phản hồi HTTP 401 (Invalid email/username or password.) trên viewport mobile 360x800 [UI-LOGIN-0171] | Critical | Untested |
| 172 | `UI-LOGIN-0172` | Xử lý phản hồi HTTP 403 (Account is suspended.) từ /login trực tiếp [UI-LOGIN-0172] | Major | Untested |
| 173 | `UI-LOGIN-0173` | Xử lý phản hồi HTTP 403 (Account is suspended.) từ redirect ProtectedRoute (/profile) [UI-LOGIN-0173] | Major | Untested |
| 174 | `UI-LOGIN-0174` | Xử lý phản hồi HTTP 403 (Account is suspended.) trên viewport mobile 360x800 [UI-LOGIN-0174] | Major | Untested |
| 175 | `UI-LOGIN-0175` | Xử lý phản hồi HTTP 404 (User account not found.) từ /login trực tiếp [UI-LOGIN-0175] | Major | Untested |
| 176 | `UI-LOGIN-0176` | Xử lý phản hồi HTTP 404 (User account not found.) từ redirect ProtectedRoute (/profile) [UI-LOGIN-0176] | Major | Untested |
| 177 | `UI-LOGIN-0177` | Xử lý phản hồi HTTP 404 (User account not found.) trên viewport mobile 360x800 [UI-LOGIN-0177] | Major | Untested |
| 178 | `UI-LOGIN-0178` | Xử lý phản hồi HTTP 423 (Account temporarily locked due to too many failed attempts.) từ /login trực tiếp [UI-LOGIN-0178] | Major | Untested |
| 179 | `UI-LOGIN-0179` | Xử lý phản hồi HTTP 423 (Account temporarily locked due to too many failed attempts.) từ redirect ProtectedRoute (/profile) [UI-LOGIN-0179] | Major | Untested |
| 180 | `UI-LOGIN-0180` | Xử lý phản hồi HTTP 423 (Account temporarily locked due to too many failed attempts.) trên viewport mobile 360x800 [UI-LOGIN-0180] | Major | Untested |
| 181 | `UI-LOGIN-0181` | Xử lý phản hồi HTTP 429 (Too many login attempts. Please wait 60 seconds.) từ /login trực tiếp [UI-LOGIN-0181] | Critical | Untested |
| 182 | `UI-LOGIN-0182` | Xử lý phản hồi HTTP 429 (Too many login attempts. Please wait 60 seconds.) từ redirect ProtectedRoute (/profile) [UI-LOGIN-0182] | Critical | Untested |
| 183 | `UI-LOGIN-0183` | Xử lý phản hồi HTTP 429 (Too many login attempts. Please wait 60 seconds.) trên viewport mobile 360x800 [UI-LOGIN-0183] | Critical | Untested |
| 184 | `UI-LOGIN-0184` | Xử lý phản hồi HTTP 500 (Internal server error) từ /login trực tiếp [UI-LOGIN-0184] | Critical | Untested |
| 185 | `UI-LOGIN-0185` | Xử lý phản hồi HTTP 500 (Internal server error) từ redirect ProtectedRoute (/profile) [UI-LOGIN-0185] | Critical | Untested |
| 186 | `UI-LOGIN-0186` | Xử lý phản hồi HTTP 500 (Internal server error) trên viewport mobile 360x800 [UI-LOGIN-0186] | Critical | Untested |
| 187 | `UI-LOGIN-0187` | Xử lý phản hồi HTTP 502 (no JSON body) từ /login trực tiếp [UI-LOGIN-0187] | Major | Untested |
| 188 | `UI-LOGIN-0188` | Xử lý phản hồi HTTP 502 (no JSON body) từ redirect ProtectedRoute (/profile) [UI-LOGIN-0188] | Major | Untested |
| 189 | `UI-LOGIN-0189` | Xử lý phản hồi HTTP 502 (no JSON body) trên viewport mobile 360x800 [UI-LOGIN-0189] | Major | Untested |
| 190 | `UI-LOGIN-0190` | Xử lý phản hồi HTTP 503 (Identity service unavailable) từ /login trực tiếp [UI-LOGIN-0190] | Critical | Untested |
| 191 | `UI-LOGIN-0191` | Xử lý phản hồi HTTP 503 (Identity service unavailable) từ redirect ProtectedRoute (/profile) [UI-LOGIN-0191] | Critical | Untested |
| 192 | `UI-LOGIN-0192` | Xử lý phản hồi HTTP 503 (Identity service unavailable) trên viewport mobile 360x800 [UI-LOGIN-0192] | Critical | Untested |
| 193 | `UI-LOGIN-0193` | Xử lý phản hồi HTTP 504 (no JSON body) từ /login trực tiếp [UI-LOGIN-0193] | Major | Untested |
| 194 | `UI-LOGIN-0194` | Xử lý phản hồi HTTP 504 (no JSON body) từ redirect ProtectedRoute (/profile) [UI-LOGIN-0194] | Major | Untested |
| 195 | `UI-LOGIN-0195` | Xử lý phản hồi HTTP 504 (no JSON body) trên viewport mobile 360x800 [UI-LOGIN-0195] | Major | Untested |
| 196 | `UI-LOGIN-0196` | Xử lý phản hồi HTTP 200 (success=false với message tùy chỉnh) từ /login trực tiếp [UI-LOGIN-0196] | Major | Untested |
| 197 | `UI-LOGIN-0197` | Xử lý phản hồi HTTP 200 (success=false với message tùy chỉnh) từ redirect ProtectedRoute (/profile) [UI-LOGIN-0197] | Major | Untested |
| 198 | `UI-LOGIN-0198` | Xử lý phản hồi HTTP 200 (success=false với message tùy chỉnh) trên viewport mobile 360x800 [UI-LOGIN-0198] | Major | Untested |
| 199 | `UI-LOGIN-0199` | Xử lý phản hồi HTTP 200 (success=false không có message) từ /login trực tiếp [UI-LOGIN-0199] | Major | Untested |
| 200 | `UI-LOGIN-0200` | Xử lý phản hồi HTTP 200 (success=false không có message) từ redirect ProtectedRoute (/profile) [UI-LOGIN-0200] | Major | Untested |
| 201 | `UI-LOGIN-0201` | Xử lý phản hồi HTTP 200 (success=false không có message) trên viewport mobile 360x800 [UI-LOGIN-0201] | Major | Untested |
| 202 | `UI-LOGIN-0202` | Xóa localStorage ở Tab 2 trong lúc Tab 1 đang mở trang bảo vệ [UI-LOGIN-0202] | Major | Untested |
| 203 | `UI-LOGIN-0203` | Trình duyệt chặn cookie bên thứ 3 nhưng cùng origin qua Gateway (/api/auth/refresh-token) [UI-LOGIN-0203] | Major | Untested |
| 204 | `UI-LOGIN-0204` | Mở /login bằng phím Tab từ thanh Navbar: thứ tự focus hợp lý [UI-LOGIN-0204] | Major | Untested |
| 205 | `UI-LOGIN-0205` | F5 tải lại trang /login sau khi hiển thị lỗi 401 [UI-LOGIN-0205] | Minor | Untested |
| 206 | `UI-LOGIN-0206` | Navbar & UserMenu [Guest] trên Desktop 1280x800 [UI-LOGIN-0206] | Major | Untested |
| 207 | `UI-LOGIN-0207` | Navbar & UserMenu [Guest] trên Tablet 768x1024 [UI-LOGIN-0207] | Major | Untested |
| 208 | `UI-LOGIN-0208` | Navbar & UserMenu [Guest] trên Mobile 360x800 (menu thu gọn) [UI-LOGIN-0208] | Major | Untested |
| 209 | `UI-LOGIN-0209` | Navbar & UserMenu [Member active] trên Desktop 1280x800 [UI-LOGIN-0209] | Major | Untested |
| 210 | `UI-LOGIN-0210` | Navbar & UserMenu [Member active] trên Tablet 768x1024 [UI-LOGIN-0210] | Major | Untested |
| 211 | `UI-LOGIN-0211` | Navbar & UserMenu [Member active] trên Mobile 360x800 (menu thu gọn) [UI-LOGIN-0211] | Major | Untested |
| 212 | `UI-LOGIN-0212` | Navbar & UserMenu [Member expired] trên Desktop 1280x800 [UI-LOGIN-0212] | Major | Untested |
| 213 | `UI-LOGIN-0213` | Navbar & UserMenu [Member expired] trên Tablet 768x1024 [UI-LOGIN-0213] | Major | Untested |
| 214 | `UI-LOGIN-0214` | Navbar & UserMenu [Member expired] trên Mobile 360x800 (menu thu gọn) [UI-LOGIN-0214] | Major | Untested |
| 215 | `UI-LOGIN-0215` | Navbar & UserMenu [Chef] trên Desktop 1280x800 [UI-LOGIN-0215] | Major | Untested |
| 216 | `UI-LOGIN-0216` | Navbar & UserMenu [Chef] trên Tablet 768x1024 [UI-LOGIN-0216] | Major | Untested |
| 217 | `UI-LOGIN-0217` | Navbar & UserMenu [Chef] trên Mobile 360x800 (menu thu gọn) [UI-LOGIN-0217] | Major | Untested |
| 218 | `UI-LOGIN-0218` | Navbar & UserMenu [Admin] trên Desktop 1280x800 [UI-LOGIN-0218] | Major | Untested |
| 219 | `UI-LOGIN-0219` | Navbar & UserMenu [Admin] trên Tablet 768x1024 [UI-LOGIN-0219] | Major | Untested |
| 220 | `UI-LOGIN-0220` | Navbar & UserMenu [Admin] trên Mobile 360x800 (menu thu gọn) [UI-LOGIN-0220] | Major | Untested |
| 221 | `UI-LOGIN-0221` | Interceptor 401 [GET /api/users/profile] (Trang /profile) — 401 lần 1 -> silent refresh 200 -> retry thành công [UI-LOGIN-0221] | Critical | Untested |
| 222 | `UI-LOGIN-0222` | Interceptor 401 [GET /api/users/profile] (Trang /profile) — 401 lần 1 -> silent refresh 401 -> xóa token và trả lỗi về caller [UI-LOGIN-0222] | Critical | Untested |
| 223 | `UI-LOGIN-0223` | Interceptor 401 [GET /api/users/profile] (Trang /profile) — 401 lần 1 -> silent refresh 200 -> retry vẫn 401 -> dừng không lặp vô hạn [UI-LOGIN-0223] | Major | Untested |
| 224 | `UI-LOGIN-0224` | Interceptor 401 [PUT /api/users/profile] (Cập nhật hồ sơ /profile) — 401 lần 1 -> silent refresh 200 -> retry thành công [UI-LOGIN-0224] | Critical | Untested |
| 225 | `UI-LOGIN-0225` | Interceptor 401 [PUT /api/users/profile] (Cập nhật hồ sơ /profile) — 401 lần 1 -> silent refresh 401 -> xóa token và trả lỗi về caller [UI-LOGIN-0225] | Critical | Untested |
| 226 | `UI-LOGIN-0226` | Interceptor 401 [PUT /api/users/profile] (Cập nhật hồ sơ /profile) — 401 lần 1 -> silent refresh 200 -> retry vẫn 401 -> dừng không lặp vô hạn [UI-LOGIN-0226] | Major | Untested |
| 227 | `UI-LOGIN-0227` | Interceptor 401 [POST /api/users/change-password] (Đổi mật khẩu /profile) — 401 lần 1 -> silent refresh 200 -> retry thành công [UI-LOGIN-0227] | Critical | Untested |
| 228 | `UI-LOGIN-0228` | Interceptor 401 [POST /api/users/change-password] (Đổi mật khẩu /profile) — 401 lần 1 -> silent refresh 401 -> xóa token và trả lỗi về caller [UI-LOGIN-0228] | Critical | Untested |
| 229 | `UI-LOGIN-0229` | Interceptor 401 [POST /api/users/change-password] (Đổi mật khẩu /profile) — 401 lần 1 -> silent refresh 200 -> retry vẫn 401 -> dừng không lặp vô hạn [UI-LOGIN-0229] | Major | Untested |
| 230 | `UI-LOGIN-0230` | Interceptor 401 [POST /api/users/subscription/renew] (Gia hạn gói /profile) — 401 lần 1 -> silent refresh 200 -> retry thành công [UI-LOGIN-0230] | Critical | Untested |
| 231 | `UI-LOGIN-0231` | Interceptor 401 [POST /api/users/subscription/renew] (Gia hạn gói /profile) — 401 lần 1 -> silent refresh 401 -> xóa token và trả lỗi về caller [UI-LOGIN-0231] | Critical | Untested |
| 232 | `UI-LOGIN-0232` | Interceptor 401 [POST /api/users/subscription/renew] (Gia hạn gói /profile) — 401 lần 1 -> silent refresh 200 -> retry vẫn 401 -> dừng không lặp vô hạn [UI-LOGIN-0232] | Major | Untested |
| 233 | `UI-LOGIN-0233` | Interceptor 401 [GET /api/recipes/my-recipes] (Studio cá nhân /my-recipes) — 401 lần 1 -> silent refresh 200 -> retry thành công [UI-LOGIN-0233] | Critical | Untested |
| 234 | `UI-LOGIN-0234` | Interceptor 401 [GET /api/recipes/my-recipes] (Studio cá nhân /my-recipes) — 401 lần 1 -> silent refresh 401 -> xóa token và trả lỗi về caller [UI-LOGIN-0234] | Critical | Untested |
| 235 | `UI-LOGIN-0235` | Interceptor 401 [GET /api/recipes/my-recipes] (Studio cá nhân /my-recipes) — 401 lần 1 -> silent refresh 200 -> retry vẫn 401 -> dừng không lặp vô hạn [UI-LOGIN-0235] | Major | Untested |
| 236 | `UI-LOGIN-0236` | Interceptor 401 [POST /api/recipes] (Tạo công thức /my-recipes) — 401 lần 1 -> silent refresh 200 -> retry thành công [UI-LOGIN-0236] | Critical | Untested |
| 237 | `UI-LOGIN-0237` | Interceptor 401 [POST /api/recipes] (Tạo công thức /my-recipes) — 401 lần 1 -> silent refresh 401 -> xóa token và trả lỗi về caller [UI-LOGIN-0237] | Critical | Untested |
| 238 | `UI-LOGIN-0238` | Interceptor 401 [POST /api/recipes] (Tạo công thức /my-recipes) — 401 lần 1 -> silent refresh 200 -> retry vẫn 401 -> dừng không lặp vô hạn [UI-LOGIN-0238] | Major | Untested |
| 239 | `UI-LOGIN-0239` | Interceptor 401 [GET /api/tips/my-tips] (Tab Tips /my-recipes) — 401 lần 1 -> silent refresh 200 -> retry thành công [UI-LOGIN-0239] | Critical | Untested |
| 240 | `UI-LOGIN-0240` | Interceptor 401 [GET /api/tips/my-tips] (Tab Tips /my-recipes) — 401 lần 1 -> silent refresh 401 -> xóa token và trả lỗi về caller [UI-LOGIN-0240] | Critical | Untested |
| 241 | `UI-LOGIN-0241` | Interceptor 401 [GET /api/tips/my-tips] (Tab Tips /my-recipes) — 401 lần 1 -> silent refresh 200 -> retry vẫn 401 -> dừng không lặp vô hạn [UI-LOGIN-0241] | Major | Untested |
| 242 | `UI-LOGIN-0242` | Interceptor 401 [GET /api/notifications/summary] (NotificationDropdown) — 401 lần 1 -> silent refresh 200 -> retry thành công [UI-LOGIN-0242] | Critical | Untested |
| 243 | `UI-LOGIN-0243` | Interceptor 401 [GET /api/notifications/summary] (NotificationDropdown) — 401 lần 1 -> silent refresh 401 -> xóa token và trả lỗi về caller [UI-LOGIN-0243] | Critical | Untested |
| 244 | `UI-LOGIN-0244` | Interceptor 401 [GET /api/notifications/summary] (NotificationDropdown) — 401 lần 1 -> silent refresh 200 -> retry vẫn 401 -> dừng không lặp vô hạn [UI-LOGIN-0244] | Major | Untested |
| 245 | `UI-LOGIN-0245` | Interceptor 401 [GET /api/users/admin] (Admin Members tab) — 401 lần 1 -> silent refresh 200 -> retry thành công [UI-LOGIN-0245] | Critical | Untested |
| 246 | `UI-LOGIN-0246` | Interceptor 401 [GET /api/users/admin] (Admin Members tab) — 401 lần 1 -> silent refresh 401 -> xóa token và trả lỗi về caller [UI-LOGIN-0246] | Critical | Untested |
| 247 | `UI-LOGIN-0247` | Interceptor 401 [GET /api/users/admin] (Admin Members tab) — 401 lần 1 -> silent refresh 200 -> retry vẫn 401 -> dừng không lặp vô hạn [UI-LOGIN-0247] | Major | Untested |
| 248 | `UI-LOGIN-0248` | Interceptor 401 [GET /api/users/admin/revenue] (Admin Overview revenue) — 401 lần 1 -> silent refresh 200 -> retry thành công [UI-LOGIN-0248] | Critical | Untested |
| 249 | `UI-LOGIN-0249` | Interceptor 401 [GET /api/users/admin/revenue] (Admin Overview revenue) — 401 lần 1 -> silent refresh 401 -> xóa token và trả lỗi về caller [UI-LOGIN-0249] | Critical | Untested |
| 250 | `UI-LOGIN-0250` | Interceptor 401 [GET /api/users/admin/revenue] (Admin Overview revenue) — 401 lần 1 -> silent refresh 200 -> retry vẫn 401 -> dừng không lặp vô hạn [UI-LOGIN-0250] | Major | Untested |

## Chi tiết test case (đủ 14 phần tử)

### 1. UI-LOGIN-0001 — Hiển thị đầy đủ cấu trúc 2 cột trang /login trên desktop (1280x800) [UI-LOGIN-0001]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 1 |
| 2 | **ID/Mã kiểm thử** | UI-LOGIN-0001 |
| 3 | **Tên kiểm thử** | Hiển thị đầy đủ cấu trúc 2 cột trang /login trên desktop (1280x800) [UI-LOGIN-0001] |
| 4 | **Mô tả kiểm thử** | Xác nhận panel hero bên trái (col-lg-5) và form đăng nhập bên phải (col-lg-7) hiển thị đúng thiết kế Atelier. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite dev/preview build qua API Gateway (:8080) hoặc MSW/axios mock cô lập; localStorage sạch trước mỗi case; cookie HttpOnly refresh token bật withCredentials: true; viewport chuẩn 1280x800 (và 360x800 cho responsive). |
| 6 | **Các bước thực hiện** | 1. Mở /login ở viewport 1280x800 với trạng thái chưa đăng nhập.<br>2. Kiểm tra panel trái (brand mark, trích dẫn Chef James Thew, 3 quyền lợi) và panel phải (heading Welcome Back, form, nút Sign In, link Register). |
| 7 | **Dữ liệu để kiểm thử** | Viewport 1280x800; localStorage trống. |
| 8 | **Kết quả mong đợi** | Cả 2 cột hiển thị cân đối, không tràn ngang; heading H1 'Welcome Back', label 'Email or Username' và 'Password' liên kết đúng htmlFor='login-email'/'login-password'. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu LoginPage.jsx, AuthContext.jsx, ProtectedRoute.jsx, api.js. |

### 2. UI-LOGIN-0002 — Ẩn panel hero trái và hiển thị header mobile trên /login ở viewport 360x800 [UI-LOGIN-0002]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 2 |
| 2 | **ID/Mã kiểm thử** | UI-LOGIN-0002 |
| 3 | **Tên kiểm thử** | Ẩn panel hero trái và hiển thị header mobile trên /login ở viewport 360x800 [UI-LOGIN-0002] |
| 4 | **Mô tả kiểm thử** | Kiểm tra lớp d-none d-lg-flex và d-lg-none trên LoginPage.jsx ở màn hình nhỏ. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite dev/preview build qua API Gateway (:8080) hoặc MSW/axios mock cô lập; localStorage sạch trước mỗi case; cookie HttpOnly refresh token bật withCredentials: true; viewport chuẩn 1280x800 (và 360x800 cho responsive). |
| 6 | **Các bước thực hiện** | 1. Mở /login ở viewport 360x800.<br>2. Quan sát vùng hero trái và header mobile. |
| 7 | **Dữ liệu để kiểm thử** | Viewport 360x800. |
| 8 | **Kết quả mong đợi** | Panel hero trái ẩn hoàn toàn; banner mobile 'I · CREDENTIALS & ACCESS' xuất hiện phía trên form; không có thanh cuộn ngang. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu LoginPage.jsx, AuthContext.jsx, ProtectedRoute.jsx, api.js. |

### 3. UI-LOGIN-0003 — Mặc định ô mật khẩu có type='password' và nút toggle mang aria-label='Show password' [UI-LOGIN-0003]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 3 |
| 2 | **ID/Mã kiểm thử** | UI-LOGIN-0003 |
| 3 | **Tên kiểm thử** | Mặc định ô mật khẩu có type='password' và nút toggle mang aria-label='Show password' [UI-LOGIN-0003] |
| 4 | **Mô tả kiểm thử** | Đảm bảo mật khẩu bị che khi người dùng gõ và nút mắt có accessible name đúng. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite dev/preview build qua API Gateway (:8080) hoặc MSW/axios mock cô lập; localStorage sạch trước mỗi case; cookie HttpOnly refresh token bật withCredentials: true; viewport chuẩn 1280x800 (và 360x800 cho responsive). |
| 6 | **Các bước thực hiện** | 1. Mở /login.<br>2. Nhập 'Secret123!' vào #login-password.<br>3. Kiểm tra thuộc tính type và aria-label nút toggle. |
| 7 | **Dữ liệu để kiểm thử** | password='Secret123!' |
| 8 | **Kết quả mong đợi** | Input có type='password', autoComplete='current-password'; nút toggle có type='button' và aria-label='Show password'. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu LoginPage.jsx, AuthContext.jsx, ProtectedRoute.jsx, api.js. |

### 4. UI-LOGIN-0004 — Nhấn nút Show/Hide password chuyển đổi qua lại type='text' và type='password' mà không submit form [UI-LOGIN-0004]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 4 |
| 2 | **ID/Mã kiểm thử** | UI-LOGIN-0004 |
| 3 | **Tên kiểm thử** | Nhấn nút Show/Hide password chuyển đổi qua lại type='text' và type='password' mà không submit form [UI-LOGIN-0004] |
| 4 | **Mô tả kiểm thử** | Xác nhận nút toggle có type='button' nên không vô tình kích hoạt onSubmit. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite dev/preview build qua API Gateway (:8080) hoặc MSW/axios mock cô lập; localStorage sạch trước mỗi case; cookie HttpOnly refresh token bật withCredentials: true; viewport chuẩn 1280x800 (và 360x800 cho responsive). |
| 6 | **Các bước thực hiện** | 1. Nhập email và password.<br>2. Click nút 'Show password' lần 1.<br>3. Click nút 'Hide password' lần 2.<br>4. Kiểm tra network log. |
| 7 | **Dữ liệu để kiểm thử** | emailOrUsername='qa_member'; password='Password123!' |
| 8 | **Kết quả mong đợi** | Lần 1: type='text', aria-label='Hide password'. Lần 2: type='password', aria-label='Show password'. Không có request POST /api/auth/login nào được gửi. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu LoginPage.jsx, AuthContext.jsx, ProtectedRoute.jsx, api.js. |

### 5. UI-LOGIN-0005 — Liên kết CTA 'Subscribe & Register — $10/mo or $100/yr' điều hướng sang /register [UI-LOGIN-0005]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 5 |
| 2 | **ID/Mã kiểm thử** | UI-LOGIN-0005 |
| 3 | **Tên kiểm thử** | Liên kết CTA 'Subscribe & Register — $10/mo or $100/yr' điều hướng sang /register [UI-LOGIN-0005] |
| 4 | **Mô tả kiểm thử** | Kiểm tra link chuyển trang đăng ký ngay dưới nút Sign In. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite dev/preview build qua API Gateway (:8080) hoặc MSW/axios mock cô lập; localStorage sạch trước mỗi case; cookie HttpOnly refresh token bật withCredentials: true; viewport chuẩn 1280x800 (và 360x800 cho responsive). |
| 6 | **Các bước thực hiện** | 1. Mở /login.<br>2. Click nút/link 'Subscribe & Register — $10/mo or $100/yr'. |
| 7 | **Dữ liệu để kiểm thử** | Route khởi đầu /login. |
| 8 | **Kết quả mong đợi** | URL đổi sang /register; trang RegisterPage render thành công. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu LoginPage.jsx, AuthContext.jsx, ProtectedRoute.jsx, api.js. |

### 6. UI-LOGIN-0006 — Kiểm tra thuộc tính autoComplete='username' và autoComplete='current-password' cho password manager [UI-LOGIN-0006]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 6 |
| 2 | **ID/Mã kiểm thử** | UI-LOGIN-0006 |
| 3 | **Tên kiểm thử** | Kiểm tra thuộc tính autoComplete='username' và autoComplete='current-password' cho password manager [UI-LOGIN-0006] |
| 4 | **Mô tả kiểm thử** | Đảm bảo trình duyệt và trình quản lý mật khẩu nhận diện đúng trường đăng nhập. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite dev/preview build qua API Gateway (:8080) hoặc MSW/axios mock cô lập; localStorage sạch trước mỗi case; cookie HttpOnly refresh token bật withCredentials: true; viewport chuẩn 1280x800 (và 360x800 cho responsive). |
| 6 | **Các bước thực hiện** | 1. Inspect #login-email và #login-password trên /login. |
| 7 | **Dữ liệu để kiểm thử** | DOM attributes check. |
| 8 | **Kết quả mong đợi** | #login-email có autoComplete='username' và required; #login-password có autoComplete='current-password' và required. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu LoginPage.jsx, AuthContext.jsx, ProtectedRoute.jsx, api.js. |

### 7. UI-LOGIN-0007 — Hỗ trợ submit form bằng phím Enter khi focus đang ở ô Password [UI-LOGIN-0007]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 7 |
| 2 | **ID/Mã kiểm thử** | UI-LOGIN-0007 |
| 3 | **Tên kiểm thử** | Hỗ trợ submit form bằng phím Enter khi focus đang ở ô Password [UI-LOGIN-0007] |
| 4 | **Mô tả kiểm thử** | Xác nhận luồng bàn phím tiêu chuẩn trên form đăng nhập. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite dev/preview build qua API Gateway (:8080) hoặc MSW/axios mock cô lập; localStorage sạch trước mỗi case; cookie HttpOnly refresh token bật withCredentials: true; viewport chuẩn 1280x800 (và 360x800 cho responsive). |
| 6 | **Các bước thực hiện** | 1. Nhập email hợp lệ vào #login-email.<br>2. Nhấn Tab sang #login-password, nhập mật khẩu.<br>3. Nhấn Enter. |
| 7 | **Dữ liệu để kiểm thử** | emailOrUsername='member@qa.local'; password='Password123!' |
| 8 | **Kết quả mong đợi** | Form gọi handleSubmit -> POST /api/auth/login với payload chính xác. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu LoginPage.jsx, AuthContext.jsx, ProtectedRoute.jsx, api.js. |

### 8. UI-LOGIN-0008 — Trạng thái loading khi request đăng nhập đang chờ phản hồi: vô hiệu hóa nút Sign In và hiển thị spinner [UI-LOGIN-0008]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 8 |
| 2 | **ID/Mã kiểm thử** | UI-LOGIN-0008 |
| 3 | **Tên kiểm thử** | Trạng thái loading khi request đăng nhập đang chờ phản hồi: vô hiệu hóa nút Sign In và hiển thị spinner [UI-LOGIN-0008] |
| 4 | **Mô tả kiểm thử** | Kiểm tra chống bấm đúp và phản hồi thị giác khi API chậm. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite dev/preview build qua API Gateway (:8080) hoặc MSW/axios mock cô lập; localStorage sạch trước mỗi case; cookie HttpOnly refresh token bật withCredentials: true; viewport chuẩn 1280x800 (và 360x800 cho responsive). |
| 6 | **Các bước thực hiện** | 1. Mock POST /api/auth/login trễ 1500ms.<br>2. Submit form hợp lệ.<br>3. Quan sát nút submit và thử click thêm lần nữa trong lúc đang chờ. |
| 7 | **Dữ liệu để kiểm thử** | API delay 1500ms. |
| 8 | **Kết quả mong đợi** | Nút submit có disabled=true, hiển thị spinner-border và chữ 'Signing in…'; không phát sinh request thứ 2. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu LoginPage.jsx, AuthContext.jsx, ProtectedRoute.jsx, api.js. |

### 9. UI-LOGIN-0009 — Xóa thông báo lỗi cũ ngay khi người dùng submit lại form [UI-LOGIN-0009]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 9 |
| 2 | **ID/Mã kiểm thử** | UI-LOGIN-0009 |
| 3 | **Tên kiểm thử** | Xóa thông báo lỗi cũ ngay khi người dùng submit lại form [UI-LOGIN-0009] |
| 4 | **Mô tả kiểm thử** | Kiểm tra setError('') ở đầu handleSubmit trong LoginPage.jsx. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite dev/preview build qua API Gateway (:8080) hoặc MSW/axios mock cô lập; localStorage sạch trước mỗi case; cookie HttpOnly refresh token bật withCredentials: true; viewport chuẩn 1280x800 (và 360x800 cho responsive). |
| 6 | **Các bước thực hiện** | 1. Đăng nhập sai mật khẩu để hiện alert lỗi.<br>2. Sửa lại mật khẩu đúng và bấm Sign In với API trễ 500ms. |
| 7 | **Dữ liệu để kiểm thử** | Lần 1: 401; Lần 2: 200 (delay 500ms). |
| 8 | **Kết quả mong đợi** | Ngay khi bấm Sign In lần 2, khung alert-danger cũ biến mất trước khi request mới hoàn tất. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu LoginPage.jsx, AuthContext.jsx, ProtectedRoute.jsx, api.js. |

### 10. UI-LOGIN-0010 — Thông báo lỗi hiển thị trong phần tử role='alert' để screen reader đọc ngay lập tức [UI-LOGIN-0010]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 10 |
| 2 | **ID/Mã kiểm thử** | UI-LOGIN-0010 |
| 3 | **Tên kiểm thử** | Thông báo lỗi hiển thị trong phần tử role='alert' để screen reader đọc ngay lập tức [UI-LOGIN-0010] |
| 4 | **Mô tả kiểm thử** | Kiểm tra accessibility cho thông báo lỗi đăng nhập. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite dev/preview build qua API Gateway (:8080) hoặc MSW/axios mock cô lập; localStorage sạch trước mỗi case; cookie HttpOnly refresh token bật withCredentials: true; viewport chuẩn 1280x800 (và 360x800 cho responsive). |
| 6 | **Các bước thực hiện** | 1. Gửi thông tin sai để API trả 401.<br>2. Kiểm tra DOM phần tử hiển thị lỗi. |
| 7 | **Dữ liệu để kiểm thử** | API 401 message='Invalid email or password.' |
| 8 | **Kết quả mong đợi** | Phần tử lỗi có role='alert' và nội dung khớp thông điệp từ server. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu LoginPage.jsx, AuthContext.jsx, ProtectedRoute.jsx, api.js. |

### 11. UI-LOGIN-0011 — Validation & đầu vào /login: Cả email và password đều trống (bypass HTML5 required) [UI-LOGIN-0011]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 11 |
| 2 | **ID/Mã kiểm thử** | UI-LOGIN-0011 |
| 3 | **Tên kiểm thử** | Validation & đầu vào /login: Cả email và password đều trống (bypass HTML5 required) [UI-LOGIN-0011] |
| 4 | **Mô tả kiểm thử** | Kiểm tra xử lý client/server trên LoginPage.jsx với đầu vào 'Cả email và password đều trống (bypass HTML5 required)'. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite dev/preview build qua API Gateway (:8080) hoặc MSW/axios mock cô lập; localStorage sạch trước mỗi case; cookie HttpOnly refresh token bật withCredentials: true; viewport chuẩn 1280x800 (và 360x800 cho responsive). |
| 6 | **Các bước thực hiện** | 1. Mở /login.<br>2. Điền emailOrUsername='' và mật khẩu theo kịch bản 'Cả email và password đều trống (bypass HTML5 required)'.<br>3. Submit form và quan sát request POST /api/auth/login cùng thông báo role='alert'. |
| 7 | **Dữ liệu để kiểm thử** | scenario='Cả email và password đều trống (bypass HTML5 required)'; emailOrUsername=''; password='' (empty) |
| 8 | **Kết quả mong đợi** | Please provide your email/username and password. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu LoginPage.jsx, AuthContext.jsx, ProtectedRoute.jsx, api.js. |

### 12. UI-LOGIN-0012 — Validation & đầu vào /login: Email chỉ gồm khoảng trắng '   ' và password hợp lệ [UI-LOGIN-0012]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 12 |
| 2 | **ID/Mã kiểm thử** | UI-LOGIN-0012 |
| 3 | **Tên kiểm thử** | Validation & đầu vào /login: Email chỉ gồm khoảng trắng '   ' và password hợp lệ [UI-LOGIN-0012] |
| 4 | **Mô tả kiểm thử** | Kiểm tra xử lý client/server trên LoginPage.jsx với đầu vào 'Email chỉ gồm khoảng trắng '   ' và password hợp lệ'. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite dev/preview build qua API Gateway (:8080) hoặc MSW/axios mock cô lập; localStorage sạch trước mỗi case; cookie HttpOnly refresh token bật withCredentials: true; viewport chuẩn 1280x800 (và 360x800 cho responsive). |
| 6 | **Các bước thực hiện** | 1. Mở /login.<br>2. Điền emailOrUsername='     ' và mật khẩu theo kịch bản 'Email chỉ gồm khoảng trắng '   ' và password hợp lệ'.<br>3. Submit form và quan sát request POST /api/auth/login cùng thông báo role='alert'. |
| 7 | **Dữ liệu để kiểm thử** | scenario="Email chỉ gồm khoảng trắng '   ' và password hợp lệ"; emailOrUsername='     '; password=<hidden len=12 sample='Passwo'> |
| 8 | **Kết quả mong đợi** | Please provide your email/username and password. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu LoginPage.jsx, AuthContext.jsx, ProtectedRoute.jsx, api.js. |

### 13. UI-LOGIN-0013 — Validation & đầu vào /login: Email hợp lệ nhưng password trống hoàn toàn [UI-LOGIN-0013]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 13 |
| 2 | **ID/Mã kiểm thử** | UI-LOGIN-0013 |
| 3 | **Tên kiểm thử** | Validation & đầu vào /login: Email hợp lệ nhưng password trống hoàn toàn [UI-LOGIN-0013] |
| 4 | **Mô tả kiểm thử** | Kiểm tra xử lý client/server trên LoginPage.jsx với đầu vào 'Email hợp lệ nhưng password trống hoàn toàn'. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite dev/preview build qua API Gateway (:8080) hoặc MSW/axios mock cô lập; localStorage sạch trước mỗi case; cookie HttpOnly refresh token bật withCredentials: true; viewport chuẩn 1280x800 (và 360x800 cho responsive). |
| 6 | **Các bước thực hiện** | 1. Mở /login.<br>2. Điền emailOrUsername='member@qa.local' và mật khẩu theo kịch bản 'Email hợp lệ nhưng password trống hoàn toàn'.<br>3. Submit form và quan sát request POST /api/auth/login cùng thông báo role='alert'. |
| 7 | **Dữ liệu để kiểm thử** | scenario='Email hợp lệ nhưng password trống hoàn toàn'; emailOrUsername='member@qa.local'; password='' (empty) |
| 8 | **Kết quả mong đợi** | Please provide your email/username and password. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu LoginPage.jsx, AuthContext.jsx, ProtectedRoute.jsx, api.js. |

### 14. UI-LOGIN-0014 — Validation & đầu vào /login: Email hợp lệ nhưng password chỉ có 1 dấu cách ' ' (lưu ý LoginPage chỉ check !password không trim password) [UI-LOGIN-0014]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 14 |
| 2 | **ID/Mã kiểm thử** | UI-LOGIN-0014 |
| 3 | **Tên kiểm thử** | Validation & đầu vào /login: Email hợp lệ nhưng password chỉ có 1 dấu cách ' ' (lưu ý LoginPage chỉ check !password không trim password) [UI-LOGIN-0014] |
| 4 | **Mô tả kiểm thử** | Kiểm tra xử lý client/server trên LoginPage.jsx với đầu vào 'Email hợp lệ nhưng password chỉ có 1 dấu cách ' ' (lưu ý LoginPage chỉ check !password không trim password)'. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite dev/preview build qua API Gateway (:8080) hoặc MSW/axios mock cô lập; localStorage sạch trước mỗi case; cookie HttpOnly refresh token bật withCredentials: true; viewport chuẩn 1280x800 (và 360x800 cho responsive). |
| 6 | **Các bước thực hiện** | 1. Mở /login.<br>2. Điền emailOrUsername='member@qa.local' và mật khẩu theo kịch bản 'Email hợp lệ nhưng password chỉ có 1 dấu cách ' ' (lưu ý LoginPage chỉ check !password không trim password)'.<br>3. Submit form và quan sát request POST /api/auth/login cùng thông báo role='alert'. |
| 7 | **Dữ liệu để kiểm thử** | scenario="Email hợp lệ nhưng password chỉ có 1 dấu cách ' ' (lưu ý LoginPage chỉ check !password không trim password)"; emailOrUsername='member@qa.local'; password=' ' (1 space) |
| 8 | **Kết quả mong đợi** | Gửi POST /api/auth/login với password=' ' và hiển thị lỗi 401 từ server; không tự trim mật khẩu người dùng. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu LoginPage.jsx, AuthContext.jsx, ProtectedRoute.jsx, api.js. |

### 15. UI-LOGIN-0015 — Validation & đầu vào /login: Email có khoảng trắng đầu/cuối '  member@qa.local  ' [UI-LOGIN-0015]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 15 |
| 2 | **ID/Mã kiểm thử** | UI-LOGIN-0015 |
| 3 | **Tên kiểm thử** | Validation & đầu vào /login: Email có khoảng trắng đầu/cuối '  member@qa.local  ' [UI-LOGIN-0015] |
| 4 | **Mô tả kiểm thử** | Kiểm tra xử lý client/server trên LoginPage.jsx với đầu vào 'Email có khoảng trắng đầu/cuối '  member@qa.local  ''. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite dev/preview build qua API Gateway (:8080) hoặc MSW/axios mock cô lập; localStorage sạch trước mỗi case; cookie HttpOnly refresh token bật withCredentials: true; viewport chuẩn 1280x800 (và 360x800 cho responsive). |
| 6 | **Các bước thực hiện** | 1. Mở /login.<br>2. Điền emailOrUsername='  member@qa.local  ' và mật khẩu theo kịch bản 'Email có khoảng trắng đầu/cuối '  member@qa.local  ''.<br>3. Submit form và quan sát request POST /api/auth/login cùng thông báo role='alert'. |
| 7 | **Dữ liệu để kiểm thử** | scenario="Email có khoảng trắng đầu/cuối '  member@qa.local  '"; emailOrUsername='  member@qa.local  '; password=<hidden len=12 sample='Passwo'> |
| 8 | **Kết quả mong đợi** | Form pass qua check emailOrUsername.trim(); kiểm tra payload gửi lên API khớp contract backend. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu LoginPage.jsx, AuthContext.jsx, ProtectedRoute.jsx, api.js. |

### 16. UI-LOGIN-0016 — Validation & đầu vào /login: Đăng nhập bằng username thay vì email ('qa_member') [UI-LOGIN-0016]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 16 |
| 2 | **ID/Mã kiểm thử** | UI-LOGIN-0016 |
| 3 | **Tên kiểm thử** | Validation & đầu vào /login: Đăng nhập bằng username thay vì email ('qa_member') [UI-LOGIN-0016] |
| 4 | **Mô tả kiểm thử** | Kiểm tra xử lý client/server trên LoginPage.jsx với đầu vào 'Đăng nhập bằng username thay vì email ('qa_member')'. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite dev/preview build qua API Gateway (:8080) hoặc MSW/axios mock cô lập; localStorage sạch trước mỗi case; cookie HttpOnly refresh token bật withCredentials: true; viewport chuẩn 1280x800 (và 360x800 cho responsive). |
| 6 | **Các bước thực hiện** | 1. Mở /login.<br>2. Điền emailOrUsername='qa_member' và mật khẩu theo kịch bản 'Đăng nhập bằng username thay vì email ('qa_member')'.<br>3. Submit form và quan sát request POST /api/auth/login cùng thông báo role='alert'. |
| 7 | **Dữ liệu để kiểm thử** | scenario="Đăng nhập bằng username thay vì email ('qa_member')"; emailOrUsername='qa_member'; password=<hidden len=12 sample='Passwo'> |
| 8 | **Kết quả mong đợi** | Cho phép nhập username (type='text', không ép type='email'); POST /api/auth/login thành công. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu LoginPage.jsx, AuthContext.jsx, ProtectedRoute.jsx, api.js. |

### 17. UI-LOGIN-0017 — Validation & đầu vào /login: Username chứa ký tự gạch dưới và dấu chấm ('chef.james_01') [UI-LOGIN-0017]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 17 |
| 2 | **ID/Mã kiểm thử** | UI-LOGIN-0017 |
| 3 | **Tên kiểm thử** | Validation & đầu vào /login: Username chứa ký tự gạch dưới và dấu chấm ('chef.james_01') [UI-LOGIN-0017] |
| 4 | **Mô tả kiểm thử** | Kiểm tra xử lý client/server trên LoginPage.jsx với đầu vào 'Username chứa ký tự gạch dưới và dấu chấm ('chef.james_01')'. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite dev/preview build qua API Gateway (:8080) hoặc MSW/axios mock cô lập; localStorage sạch trước mỗi case; cookie HttpOnly refresh token bật withCredentials: true; viewport chuẩn 1280x800 (và 360x800 cho responsive). |
| 6 | **Các bước thực hiện** | 1. Mở /login.<br>2. Điền emailOrUsername='chef.james_01' và mật khẩu theo kịch bản 'Username chứa ký tự gạch dưới và dấu chấm ('chef.james_01')'.<br>3. Submit form và quan sát request POST /api/auth/login cùng thông báo role='alert'. |
| 7 | **Dữ liệu để kiểm thử** | scenario="Username chứa ký tự gạch dưới và dấu chấm ('chef.james_01')"; emailOrUsername='chef.james_01'; password=<hidden len=12 sample='Passwo'> |
| 8 | **Kết quả mong đợi** | Cho phép submit bình thường; server xác thực theo emailOrUsername. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu LoginPage.jsx, AuthContext.jsx, ProtectedRoute.jsx, api.js. |

### 18. UI-LOGIN-0018 — Validation & đầu vào /login: Email chữ hoa lẫn thường ('QA.Member@Example.COM') [UI-LOGIN-0018]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 18 |
| 2 | **ID/Mã kiểm thử** | UI-LOGIN-0018 |
| 3 | **Tên kiểm thử** | Validation & đầu vào /login: Email chữ hoa lẫn thường ('QA.Member@Example.COM') [UI-LOGIN-0018] |
| 4 | **Mô tả kiểm thử** | Kiểm tra xử lý client/server trên LoginPage.jsx với đầu vào 'Email chữ hoa lẫn thường ('QA.Member@Example.COM')'. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite dev/preview build qua API Gateway (:8080) hoặc MSW/axios mock cô lập; localStorage sạch trước mỗi case; cookie HttpOnly refresh token bật withCredentials: true; viewport chuẩn 1280x800 (và 360x800 cho responsive). |
| 6 | **Các bước thực hiện** | 1. Mở /login.<br>2. Điền emailOrUsername='QA.Member@Example.COM' và mật khẩu theo kịch bản 'Email chữ hoa lẫn thường ('QA.Member@Example.COM')'.<br>3. Submit form và quan sát request POST /api/auth/login cùng thông báo role='alert'. |
| 7 | **Dữ liệu để kiểm thử** | scenario="Email chữ hoa lẫn thường ('QA.Member@Example.COM')"; emailOrUsername='QA.Member@Example.COM'; password=<hidden len=12 sample='Passwo'> |
| 8 | **Kết quả mong đợi** | Gửi nguyên chuỗi lên API; đăng nhập thành công nếu backend so khớp case-insensitive. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu LoginPage.jsx, AuthContext.jsx, ProtectedRoute.jsx, api.js. |

### 19. UI-LOGIN-0019 — Validation & đầu vào /login: Email chứa dấu cộng sub-addressing ('member+qa1@example.com') [UI-LOGIN-0019]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 19 |
| 2 | **ID/Mã kiểm thử** | UI-LOGIN-0019 |
| 3 | **Tên kiểm thử** | Validation & đầu vào /login: Email chứa dấu cộng sub-addressing ('member+qa1@example.com') [UI-LOGIN-0019] |
| 4 | **Mô tả kiểm thử** | Kiểm tra xử lý client/server trên LoginPage.jsx với đầu vào 'Email chứa dấu cộng sub-addressing ('member+qa1@example.com')'. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite dev/preview build qua API Gateway (:8080) hoặc MSW/axios mock cô lập; localStorage sạch trước mỗi case; cookie HttpOnly refresh token bật withCredentials: true; viewport chuẩn 1280x800 (và 360x800 cho responsive). |
| 6 | **Các bước thực hiện** | 1. Mở /login.<br>2. Điền emailOrUsername='member+qa1@example.com' và mật khẩu theo kịch bản 'Email chứa dấu cộng sub-addressing ('member+qa1@example.com')'.<br>3. Submit form và quan sát request POST /api/auth/login cùng thông báo role='alert'. |
| 7 | **Dữ liệu để kiểm thử** | scenario="Email chứa dấu cộng sub-addressing ('member+qa1@example.com')"; emailOrUsername='member+qa1@example.com'; password=<hidden len=12 sample='Passwo'> |
| 8 | **Kết quả mong đợi** | Không bị client chặn sai; gửi đúng payload JSON. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu LoginPage.jsx, AuthContext.jsx, ProtectedRoute.jsx, api.js. |

### 20. UI-LOGIN-0020 — Validation & đầu vào /login: Chuỗi XSS sentinel trong ô emailOrUsername [UI-LOGIN-0020]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 20 |
| 2 | **ID/Mã kiểm thử** | UI-LOGIN-0020 |
| 3 | **Tên kiểm thử** | Validation & đầu vào /login: Chuỗi XSS sentinel trong ô emailOrUsername [UI-LOGIN-0020] |
| 4 | **Mô tả kiểm thử** | Kiểm tra xử lý client/server trên LoginPage.jsx với đầu vào 'Chuỗi XSS sentinel trong ô emailOrUsername'. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite dev/preview build qua API Gateway (:8080) hoặc MSW/axios mock cô lập; localStorage sạch trước mỗi case; cookie HttpOnly refresh token bật withCredentials: true; viewport chuẩn 1280x800 (và 360x800 cho responsive). |
| 6 | **Các bước thực hiện** | 1. Mở /login.<br>2. Điền emailOrUsername="<script>alert('xss')</script>" và mật khẩu theo kịch bản 'Chuỗi XSS sentinel trong ô emailOrUsername'.<br>3. Submit form và quan sát request POST /api/auth/login cùng thông báo role='alert'. |
| 7 | **Dữ liệu để kiểm thử** | scenario='Chuỗi XSS sentinel trong ô emailOrUsername'; emailOrUsername="<script>alert('xss')</script>"; password=<hidden len=12 sample='Passwo'> |
| 8 | **Kết quả mong đợi** | Gửi chuỗi literal qua JSON; khi server báo lỗi, UI render dạng text thuần không thực thi script. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu LoginPage.jsx, AuthContext.jsx, ProtectedRoute.jsx, api.js. |

### 21. UI-LOGIN-0021 — Validation & đầu vào /login: Chuỗi SQL injection sentinel trong ô emailOrUsername [UI-LOGIN-0021]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 21 |
| 2 | **ID/Mã kiểm thử** | UI-LOGIN-0021 |
| 3 | **Tên kiểm thử** | Validation & đầu vào /login: Chuỗi SQL injection sentinel trong ô emailOrUsername [UI-LOGIN-0021] |
| 4 | **Mô tả kiểm thử** | Kiểm tra xử lý client/server trên LoginPage.jsx với đầu vào 'Chuỗi SQL injection sentinel trong ô emailOrUsername'. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite dev/preview build qua API Gateway (:8080) hoặc MSW/axios mock cô lập; localStorage sạch trước mỗi case; cookie HttpOnly refresh token bật withCredentials: true; viewport chuẩn 1280x800 (và 360x800 cho responsive). |
| 6 | **Các bước thực hiện** | 1. Mở /login.<br>2. Điền emailOrUsername="' OR 1=1 --" và mật khẩu theo kịch bản 'Chuỗi SQL injection sentinel trong ô emailOrUsername'.<br>3. Submit form và quan sát request POST /api/auth/login cùng thông báo role='alert'. |
| 7 | **Dữ liệu để kiểm thử** | scenario='Chuỗi SQL injection sentinel trong ô emailOrUsername'; emailOrUsername="' OR 1=1 --"; password=<hidden len=8 sample='anythi'> |
| 8 | **Kết quả mong đợi** | Server trả 401; UI hiển thị lỗi thân thiện, không lộ stack trace. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu LoginPage.jsx, AuthContext.jsx, ProtectedRoute.jsx, api.js. |

### 22. UI-LOGIN-0022 — Validation & đầu vào /login: Đầu vào quá dài 500 ký tự ở emailOrUsername [UI-LOGIN-0022]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 22 |
| 2 | **ID/Mã kiểm thử** | UI-LOGIN-0022 |
| 3 | **Tên kiểm thử** | Validation & đầu vào /login: Đầu vào quá dài 500 ký tự ở emailOrUsername [UI-LOGIN-0022] |
| 4 | **Mô tả kiểm thử** | Kiểm tra xử lý client/server trên LoginPage.jsx với đầu vào 'Đầu vào quá dài 500 ký tự ở emailOrUsername'. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite dev/preview build qua API Gateway (:8080) hoặc MSW/axios mock cô lập; localStorage sạch trước mỗi case; cookie HttpOnly refresh token bật withCredentials: true; viewport chuẩn 1280x800 (và 360x800 cho responsive). |
| 6 | **Các bước thực hiện** | 1. Mở /login.<br>2. Điền emailOrUsername='aaaaaaaaaaaaaaaaaaaaaaaaaaaaaa' và mật khẩu theo kịch bản 'Đầu vào quá dài 500 ký tự ở emailOrUsername'.<br>3. Submit form và quan sát request POST /api/auth/login cùng thông báo role='alert'. |
| 7 | **Dữ liệu để kiểm thử** | scenario='Đầu vào quá dài 500 ký tự ở emailOrUsername'; emailOrUsername='aaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaa'; password=<hidden len=12 sample='Passwo'> |
| 8 | **Kết quả mong đợi** | Layout ô input không vỡ; server trả 400/401 và UI hiển thị lỗi an toàn. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu LoginPage.jsx, AuthContext.jsx, ProtectedRoute.jsx, api.js. |

### 23. UI-LOGIN-0023 — Validation & đầu vào /login: Mật khẩu chứa ký tự Unicode tiếng Việt và emoji [UI-LOGIN-0023]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 23 |
| 2 | **ID/Mã kiểm thử** | UI-LOGIN-0023 |
| 3 | **Tên kiểm thử** | Validation & đầu vào /login: Mật khẩu chứa ký tự Unicode tiếng Việt và emoji [UI-LOGIN-0023] |
| 4 | **Mô tả kiểm thử** | Kiểm tra xử lý client/server trên LoginPage.jsx với đầu vào 'Mật khẩu chứa ký tự Unicode tiếng Việt và emoji'. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite dev/preview build qua API Gateway (:8080) hoặc MSW/axios mock cô lập; localStorage sạch trước mỗi case; cookie HttpOnly refresh token bật withCredentials: true; viewport chuẩn 1280x800 (và 360x800 cho responsive). |
| 6 | **Các bước thực hiện** | 1. Mở /login.<br>2. Điền emailOrUsername='member@qa.local' và mật khẩu theo kịch bản 'Mật khẩu chứa ký tự Unicode tiếng Việt và emoji'.<br>3. Submit form và quan sát request POST /api/auth/login cùng thông báo role='alert'. |
| 7 | **Dữ liệu để kiểm thử** | scenario='Mật khẩu chứa ký tự Unicode tiếng Việt và emoji'; emailOrUsername='member@qa.local'; password=<hidden len=13 sample='MậtKhẩ'> |
| 8 | **Kết quả mong đợi** | Gửi UTF-8 JSON chính xác; show/hide password hiển thị đúng ký tự. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu LoginPage.jsx, AuthContext.jsx, ProtectedRoute.jsx, api.js. |

### 24. UI-LOGIN-0024 — Validation & đầu vào /login: Mật khẩu chứa ký tự đặc biệt HTML (<>&"') [UI-LOGIN-0024]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 24 |
| 2 | **ID/Mã kiểm thử** | UI-LOGIN-0024 |
| 3 | **Tên kiểm thử** | Validation & đầu vào /login: Mật khẩu chứa ký tự đặc biệt HTML (<>&"') [UI-LOGIN-0024] |
| 4 | **Mô tả kiểm thử** | Kiểm tra xử lý client/server trên LoginPage.jsx với đầu vào 'Mật khẩu chứa ký tự đặc biệt HTML (<>&"')'. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite dev/preview build qua API Gateway (:8080) hoặc MSW/axios mock cô lập; localStorage sạch trước mỗi case; cookie HttpOnly refresh token bật withCredentials: true; viewport chuẩn 1280x800 (và 360x800 cho responsive). |
| 6 | **Các bước thực hiện** | 1. Mở /login.<br>2. Điền emailOrUsername='member@qa.local' và mật khẩu theo kịch bản 'Mật khẩu chứa ký tự đặc biệt HTML (<>&"')'.<br>3. Submit form và quan sát request POST /api/auth/login cùng thông báo role='alert'. |
| 7 | **Dữ liệu để kiểm thử** | scenario='Mật khẩu chứa ký tự đặc biệt HTML (<>&"\')'; emailOrUsername='member@qa.local'; password=<hidden len=12 sample='P@ss<>'> |
| 8 | **Kết quả mong đợi** | Không bị escape sai trước khi gửi JSON lên /api/auth/login. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu LoginPage.jsx, AuthContext.jsx, ProtectedRoute.jsx, api.js. |

### 25. UI-LOGIN-0025 — Validation & đầu vào /login: Ký tự điều khiển tab/newline dán vào emailOrUsername [UI-LOGIN-0025]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 25 |
| 2 | **ID/Mã kiểm thử** | UI-LOGIN-0025 |
| 3 | **Tên kiểm thử** | Validation & đầu vào /login: Ký tự điều khiển tab/newline dán vào emailOrUsername [UI-LOGIN-0025] |
| 4 | **Mô tả kiểm thử** | Kiểm tra xử lý client/server trên LoginPage.jsx với đầu vào 'Ký tự điều khiển tab/newline dán vào emailOrUsername'. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite dev/preview build qua API Gateway (:8080) hoặc MSW/axios mock cô lập; localStorage sạch trước mỗi case; cookie HttpOnly refresh token bật withCredentials: true; viewport chuẩn 1280x800 (và 360x800 cho responsive). |
| 6 | **Các bước thực hiện** | 1. Mở /login.<br>2. Điền emailOrUsername='member@qa.local\t' và mật khẩu theo kịch bản 'Ký tự điều khiển tab/newline dán vào emailOrUsername'.<br>3. Submit form và quan sát request POST /api/auth/login cùng thông báo role='alert'. |
| 7 | **Dữ liệu để kiểm thử** | scenario='Ký tự điều khiển tab/newline dán vào emailOrUsername'; emailOrUsername='member@qa.local\t'; password=<hidden len=12 sample='Passwo'> |
| 8 | **Kết quả mong đợi** | Kiểm tra hành vi trim/gửi dữ liệu khi người dùng copy-paste thừa tab. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu LoginPage.jsx, AuthContext.jsx, ProtectedRoute.jsx, api.js. |

### 26. UI-LOGIN-0026 — Validation & đầu vào /login: Email quốc tế IDN/Unicode ('người.dùng@qa.local') [UI-LOGIN-0026]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 26 |
| 2 | **ID/Mã kiểm thử** | UI-LOGIN-0026 |
| 3 | **Tên kiểm thử** | Validation & đầu vào /login: Email quốc tế IDN/Unicode ('người.dùng@qa.local') [UI-LOGIN-0026] |
| 4 | **Mô tả kiểm thử** | Kiểm tra xử lý client/server trên LoginPage.jsx với đầu vào 'Email quốc tế IDN/Unicode ('người.dùng@qa.local')'. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite dev/preview build qua API Gateway (:8080) hoặc MSW/axios mock cô lập; localStorage sạch trước mỗi case; cookie HttpOnly refresh token bật withCredentials: true; viewport chuẩn 1280x800 (và 360x800 cho responsive). |
| 6 | **Các bước thực hiện** | 1. Mở /login.<br>2. Điền emailOrUsername='người.dùng@qa.local' và mật khẩu theo kịch bản 'Email quốc tế IDN/Unicode ('người.dùng@qa.local')'.<br>3. Submit form và quan sát request POST /api/auth/login cùng thông báo role='alert'. |
| 7 | **Dữ liệu để kiểm thử** | scenario="Email quốc tế IDN/Unicode ('người.dùng@qa.local')"; emailOrUsername='người.dùng@qa.local'; password=<hidden len=12 sample='Passwo'> |
| 8 | **Kết quả mong đợi** | Form không crash; gửi request và xử lý kết quả 401/200 theo backend. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu LoginPage.jsx, AuthContext.jsx, ProtectedRoute.jsx, api.js. |

### 27. UI-LOGIN-0027 — Validation & đầu vào /login: Submit form khi state loading=true thông qua sự kiện submit trực tiếp (JS dispatch) [UI-LOGIN-0027]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 27 |
| 2 | **ID/Mã kiểm thử** | UI-LOGIN-0027 |
| 3 | **Tên kiểm thử** | Validation & đầu vào /login: Submit form khi state loading=true thông qua sự kiện submit trực tiếp (JS dispatch) [UI-LOGIN-0027] |
| 4 | **Mô tả kiểm thử** | Kiểm tra xử lý client/server trên LoginPage.jsx với đầu vào 'Submit form khi state loading=true thông qua sự kiện submit trực tiếp (JS dispatch)'. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite dev/preview build qua API Gateway (:8080) hoặc MSW/axios mock cô lập; localStorage sạch trước mỗi case; cookie HttpOnly refresh token bật withCredentials: true; viewport chuẩn 1280x800 (và 360x800 cho responsive). |
| 6 | **Các bước thực hiện** | 1. Mở /login.<br>2. Điền emailOrUsername='member@qa.local' và mật khẩu theo kịch bản 'Submit form khi state loading=true thông qua sự kiện submit trực tiếp (JS dispatch)'.<br>3. Submit form và quan sát request POST /api/auth/login cùng thông báo role='alert'. |
| 7 | **Dữ liệu để kiểm thử** | scenario='Submit form khi state loading=true thông qua sự kiện submit trực tiếp (JS dispatch)'; emailOrUsername='member@qa.local'; password=<hidden len=12 sample='Passwo'> |
| 8 | **Kết quả mong đợi** | Kiểm toán: LoginPage dựa vào disabled={loading} trên nút; ghi nhận nếu cần thêm guard if (loading) return trong handleSubmit. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu LoginPage.jsx, AuthContext.jsx, ProtectedRoute.jsx, api.js. |

### 28. UI-LOGIN-0028 — Validation & đầu vào /login: Chuyển đổi qua lại giữa 2 lỗi validation liên tiếp [UI-LOGIN-0028]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 28 |
| 2 | **ID/Mã kiểm thử** | UI-LOGIN-0028 |
| 3 | **Tên kiểm thử** | Validation & đầu vào /login: Chuyển đổi qua lại giữa 2 lỗi validation liên tiếp [UI-LOGIN-0028] |
| 4 | **Mô tả kiểm thử** | Kiểm tra xử lý client/server trên LoginPage.jsx với đầu vào 'Chuyển đổi qua lại giữa 2 lỗi validation liên tiếp'. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite dev/preview build qua API Gateway (:8080) hoặc MSW/axios mock cô lập; localStorage sạch trước mỗi case; cookie HttpOnly refresh token bật withCredentials: true; viewport chuẩn 1280x800 (và 360x800 cho responsive). |
| 6 | **Các bước thực hiện** | 1. Mở /login.<br>2. Điền emailOrUsername='' và mật khẩu theo kịch bản 'Chuyển đổi qua lại giữa 2 lỗi validation liên tiếp'.<br>3. Submit form và quan sát request POST /api/auth/login cùng thông báo role='alert'. |
| 7 | **Dữ liệu để kiểm thử** | scenario='Chuyển đổi qua lại giữa 2 lỗi validation liên tiếp'; emailOrUsername=''; password='' (empty) |
| 8 | **Kết quả mong đợi** | Thông báo lỗi cập nhật sạch, không bị nhân đôi khung alert. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu LoginPage.jsx, AuthContext.jsx, ProtectedRoute.jsx, api.js. |

### 29. UI-LOGIN-0029 — Validation & đầu vào /login: Gõ lại vào ô input sau khi hiện lỗi 401 [UI-LOGIN-0029]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 29 |
| 2 | **ID/Mã kiểm thử** | UI-LOGIN-0029 |
| 3 | **Tên kiểm thử** | Validation & đầu vào /login: Gõ lại vào ô input sau khi hiện lỗi 401 [UI-LOGIN-0029] |
| 4 | **Mô tả kiểm thử** | Kiểm tra xử lý client/server trên LoginPage.jsx với đầu vào 'Gõ lại vào ô input sau khi hiện lỗi 401'. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite dev/preview build qua API Gateway (:8080) hoặc MSW/axios mock cô lập; localStorage sạch trước mỗi case; cookie HttpOnly refresh token bật withCredentials: true; viewport chuẩn 1280x800 (và 360x800 cho responsive). |
| 6 | **Các bước thực hiện** | 1. Mở /login.<br>2. Điền emailOrUsername='wrong@qa.local' và mật khẩu theo kịch bản 'Gõ lại vào ô input sau khi hiện lỗi 401'.<br>3. Submit form và quan sát request POST /api/auth/login cùng thông báo role='alert'. |
| 7 | **Dữ liệu để kiểm thử** | scenario='Gõ lại vào ô input sau khi hiện lỗi 401'; emailOrUsername='wrong@qa.local'; password=<hidden len=9 sample='Wrong1'> |
| 8 | **Kết quả mong đợi** | Người dùng chỉnh sửa ngay không bị khóa input; lỗi cũ xóa khi submit mới. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu LoginPage.jsx, AuthContext.jsx, ProtectedRoute.jsx, api.js. |

### 30. UI-LOGIN-0030 — Validation & đầu vào /login: Mất kết nối mạng (Axios Network Error không có err.response) [UI-LOGIN-0030]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 30 |
| 2 | **ID/Mã kiểm thử** | UI-LOGIN-0030 |
| 3 | **Tên kiểm thử** | Validation & đầu vào /login: Mất kết nối mạng (Axios Network Error không có err.response) [UI-LOGIN-0030] |
| 4 | **Mô tả kiểm thử** | Kiểm tra xử lý client/server trên LoginPage.jsx với đầu vào 'Mất kết nối mạng (Axios Network Error không có err.response)'. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite dev/preview build qua API Gateway (:8080) hoặc MSW/axios mock cô lập; localStorage sạch trước mỗi case; cookie HttpOnly refresh token bật withCredentials: true; viewport chuẩn 1280x800 (và 360x800 cho responsive). |
| 6 | **Các bước thực hiện** | 1. Mở /login.<br>2. Điền emailOrUsername='member@qa.local' và mật khẩu theo kịch bản 'Mất kết nối mạng (Axios Network Error không có err.response)'.<br>3. Submit form và quan sát request POST /api/auth/login cùng thông báo role='alert'. |
| 7 | **Dữ liệu để kiểm thử** | scenario='Mất kết nối mạng (Axios Network Error không có err.response)'; emailOrUsername='member@qa.local'; password=<hidden len=12 sample='Passwo'> |
| 8 | **Kết quả mong đợi** | Hiển thị fallback 'Login failed. Please check your credentials.'; tắt spinner loading. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu LoginPage.jsx, AuthContext.jsx, ProtectedRoute.jsx, api.js. |

### 31. UI-LOGIN-0031 — Điều hướng sau đăng nhập [MEMBER] với returnLocation: không có location.state.from [UI-LOGIN-0031]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 31 |
| 2 | **ID/Mã kiểm thử** | UI-LOGIN-0031 |
| 3 | **Tên kiểm thử** | Điều hướng sau đăng nhập [MEMBER] với returnLocation: không có location.state.from [UI-LOGIN-0031] |
| 4 | **Mô tả kiểm thử** | Kiểm tra logic tính target redirect trong LoginPage.jsx dòng 25-47 cho Member thường đang còn hạn. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite dev/preview build qua API Gateway (:8080) hoặc MSW/axios mock cô lập; localStorage sạch trước mỗi case; cookie HttpOnly refresh token bật withCredentials: true; viewport chuẩn 1280x800 (và 360x800 cho responsive). |
| 6 | **Các bước thực hiện** | 1. Mở /login kèm location.state.from theo fixture.<br>2. Đăng nhập thành công với tài khoản đúng role.<br>3. Kiểm tra URL cuối cùng, history replace=true và nội dung trang đích. |
| 7 | **Dữ liệu để kiểm thử** | role=MEMBER; defaultTarget=/; location.state.from=None |
| 8 | **Kết quả mong đợi** | Đăng nhập lưu jamesthew_token vào localStorage; dùng fallbackTarget theo role. History dùng replace: true nên bấm Back không quay lại /login. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu LoginPage.jsx L25-47 và safeUrl.js getSafeInternalPath. |

### 32. UI-LOGIN-0032 — Điều hướng sau đăng nhập [MEMBER] với returnLocation: from.pathname='/' [UI-LOGIN-0032]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 32 |
| 2 | **ID/Mã kiểm thử** | UI-LOGIN-0032 |
| 3 | **Tên kiểm thử** | Điều hướng sau đăng nhập [MEMBER] với returnLocation: from.pathname='/' [UI-LOGIN-0032] |
| 4 | **Mô tả kiểm thử** | Kiểm tra logic tính target redirect trong LoginPage.jsx dòng 25-47 cho Member thường đang còn hạn. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite dev/preview build qua API Gateway (:8080) hoặc MSW/axios mock cô lập; localStorage sạch trước mỗi case; cookie HttpOnly refresh token bật withCredentials: true; viewport chuẩn 1280x800 (và 360x800 cho responsive). |
| 6 | **Các bước thực hiện** | 1. Mở /login kèm location.state.from theo fixture.<br>2. Đăng nhập thành công với tài khoản đúng role.<br>3. Kiểm tra URL cuối cùng, history replace=true và nội dung trang đích. |
| 7 | **Dữ liệu để kiểm thử** | role=MEMBER; defaultTarget=/; location.state.from={'pathname': '/'} |
| 8 | **Kết quả mong đợi** | Đăng nhập lưu jamesthew_token vào localStorage; dùng fallbackTarget theo role (vì pathname === '/'). History dùng replace: true nên bấm Back không quay lại /login. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu LoginPage.jsx L25-47 và safeUrl.js getSafeInternalPath. |

### 33. UI-LOGIN-0033 — Điều hướng sau đăng nhập [MEMBER] với returnLocation: from.pathname='/profile' [UI-LOGIN-0033]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 33 |
| 2 | **ID/Mã kiểm thử** | UI-LOGIN-0033 |
| 3 | **Tên kiểm thử** | Điều hướng sau đăng nhập [MEMBER] với returnLocation: from.pathname='/profile' [UI-LOGIN-0033] |
| 4 | **Mô tả kiểm thử** | Kiểm tra logic tính target redirect trong LoginPage.jsx dòng 25-47 cho Member thường đang còn hạn. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite dev/preview build qua API Gateway (:8080) hoặc MSW/axios mock cô lập; localStorage sạch trước mỗi case; cookie HttpOnly refresh token bật withCredentials: true; viewport chuẩn 1280x800 (và 360x800 cho responsive). |
| 6 | **Các bước thực hiện** | 1. Mở /login kèm location.state.from theo fixture.<br>2. Đăng nhập thành công với tài khoản đúng role.<br>3. Kiểm tra URL cuối cùng, history replace=true và nội dung trang đích. |
| 7 | **Dữ liệu để kiểm thử** | role=MEMBER; defaultTarget=/; location.state.from={'pathname': '/profile'} |
| 8 | **Kết quả mong đợi** | Đăng nhập lưu jamesthew_token vào localStorage; điều hướng về /profile (trừ khi role redirect guard can thiệp). History dùng replace: true nên bấm Back không quay lại /login. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu LoginPage.jsx L25-47 và safeUrl.js getSafeInternalPath. |

### 34. UI-LOGIN-0034 — Điều hướng sau đăng nhập [MEMBER] với returnLocation: from.pathname='/recipes/501' [UI-LOGIN-0034]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 34 |
| 2 | **ID/Mã kiểm thử** | UI-LOGIN-0034 |
| 3 | **Tên kiểm thử** | Điều hướng sau đăng nhập [MEMBER] với returnLocation: from.pathname='/recipes/501' [UI-LOGIN-0034] |
| 4 | **Mô tả kiểm thử** | Kiểm tra logic tính target redirect trong LoginPage.jsx dòng 25-47 cho Member thường đang còn hạn. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite dev/preview build qua API Gateway (:8080) hoặc MSW/axios mock cô lập; localStorage sạch trước mỗi case; cookie HttpOnly refresh token bật withCredentials: true; viewport chuẩn 1280x800 (và 360x800 cho responsive). |
| 6 | **Các bước thực hiện** | 1. Mở /login kèm location.state.from theo fixture.<br>2. Đăng nhập thành công với tài khoản đúng role.<br>3. Kiểm tra URL cuối cùng, history replace=true và nội dung trang đích. |
| 7 | **Dữ liệu để kiểm thử** | role=MEMBER; defaultTarget=/; location.state.from={'pathname': '/recipes/501'} |
| 8 | **Kết quả mong đợi** | Đăng nhập lưu jamesthew_token vào localStorage; điều hướng về /recipes/501. History dùng replace: true nên bấm Back không quay lại /login. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu LoginPage.jsx L25-47 và safeUrl.js getSafeInternalPath. |

### 35. UI-LOGIN-0035 — Điều hướng sau đăng nhập [MEMBER] với returnLocation: from.pathname='/recipes/502' kèm search & hash [UI-LOGIN-0035]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 35 |
| 2 | **ID/Mã kiểm thử** | UI-LOGIN-0035 |
| 3 | **Tên kiểm thử** | Điều hướng sau đăng nhập [MEMBER] với returnLocation: from.pathname='/recipes/502' kèm search & hash [UI-LOGIN-0035] |
| 4 | **Mô tả kiểm thử** | Kiểm tra logic tính target redirect trong LoginPage.jsx dòng 25-47 cho Member thường đang còn hạn. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite dev/preview build qua API Gateway (:8080) hoặc MSW/axios mock cô lập; localStorage sạch trước mỗi case; cookie HttpOnly refresh token bật withCredentials: true; viewport chuẩn 1280x800 (và 360x800 cho responsive). |
| 6 | **Các bước thực hiện** | 1. Mở /login kèm location.state.from theo fixture.<br>2. Đăng nhập thành công với tài khoản đúng role.<br>3. Kiểm tra URL cuối cùng, history replace=true và nội dung trang đích. |
| 7 | **Dữ liệu để kiểm thử** | role=MEMBER; defaultTarget=/; location.state.from={'pathname': '/recipes/502', 'search': '?tab=steps', 'hash': '#ingredients'} |
| 8 | **Kết quả mong đợi** | Đăng nhập lưu jamesthew_token vào localStorage; giữ nguyên '/recipes/502?tab=steps#ingredients'. History dùng replace: true nên bấm Back không quay lại /login. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu LoginPage.jsx L25-47 và safeUrl.js getSafeInternalPath. |

### 36. UI-LOGIN-0036 — Điều hướng sau đăng nhập [MEMBER] với returnLocation: from.pathname='/my-recipes' [UI-LOGIN-0036]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 36 |
| 2 | **ID/Mã kiểm thử** | UI-LOGIN-0036 |
| 3 | **Tên kiểm thử** | Điều hướng sau đăng nhập [MEMBER] với returnLocation: from.pathname='/my-recipes' [UI-LOGIN-0036] |
| 4 | **Mô tả kiểm thử** | Kiểm tra logic tính target redirect trong LoginPage.jsx dòng 25-47 cho Member thường đang còn hạn. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite dev/preview build qua API Gateway (:8080) hoặc MSW/axios mock cô lập; localStorage sạch trước mỗi case; cookie HttpOnly refresh token bật withCredentials: true; viewport chuẩn 1280x800 (và 360x800 cho responsive). |
| 6 | **Các bước thực hiện** | 1. Mở /login kèm location.state.from theo fixture.<br>2. Đăng nhập thành công với tài khoản đúng role.<br>3. Kiểm tra URL cuối cùng, history replace=true và nội dung trang đích. |
| 7 | **Dữ liệu để kiểm thử** | role=MEMBER; defaultTarget=/; location.state.from={'pathname': '/my-recipes'} |
| 8 | **Kết quả mong đợi** | Đăng nhập lưu jamesthew_token vào localStorage; điều hướng về /my-recipes. History dùng replace: true nên bấm Back không quay lại /login. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu LoginPage.jsx L25-47 và safeUrl.js getSafeInternalPath. |

### 37. UI-LOGIN-0037 — Điều hướng sau đăng nhập [MEMBER] với returnLocation: from.pathname='/contests/3001' [UI-LOGIN-0037]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 37 |
| 2 | **ID/Mã kiểm thử** | UI-LOGIN-0037 |
| 3 | **Tên kiểm thử** | Điều hướng sau đăng nhập [MEMBER] với returnLocation: from.pathname='/contests/3001' [UI-LOGIN-0037] |
| 4 | **Mô tả kiểm thử** | Kiểm tra logic tính target redirect trong LoginPage.jsx dòng 25-47 cho Member thường đang còn hạn. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite dev/preview build qua API Gateway (:8080) hoặc MSW/axios mock cô lập; localStorage sạch trước mỗi case; cookie HttpOnly refresh token bật withCredentials: true; viewport chuẩn 1280x800 (và 360x800 cho responsive). |
| 6 | **Các bước thực hiện** | 1. Mở /login kèm location.state.from theo fixture.<br>2. Đăng nhập thành công với tài khoản đúng role.<br>3. Kiểm tra URL cuối cùng, history replace=true và nội dung trang đích. |
| 7 | **Dữ liệu để kiểm thử** | role=MEMBER; defaultTarget=/; location.state.from={'pathname': '/contests/3001'} |
| 8 | **Kết quả mong đợi** | Đăng nhập lưu jamesthew_token vào localStorage; điều hướng về /contests/3001. History dùng replace: true nên bấm Back không quay lại /login. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu LoginPage.jsx L25-47 và safeUrl.js getSafeInternalPath. |

### 38. UI-LOGIN-0038 — Điều hướng sau đăng nhập [MEMBER] với returnLocation: from.pathname='/admin' kèm ?tab=contests [UI-LOGIN-0038]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 38 |
| 2 | **ID/Mã kiểm thử** | UI-LOGIN-0038 |
| 3 | **Tên kiểm thử** | Điều hướng sau đăng nhập [MEMBER] với returnLocation: from.pathname='/admin' kèm ?tab=contests [UI-LOGIN-0038] |
| 4 | **Mô tả kiểm thử** | Kiểm tra logic tính target redirect trong LoginPage.jsx dòng 25-47 cho Member thường đang còn hạn. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite dev/preview build qua API Gateway (:8080) hoặc MSW/axios mock cô lập; localStorage sạch trước mỗi case; cookie HttpOnly refresh token bật withCredentials: true; viewport chuẩn 1280x800 (và 360x800 cho responsive). |
| 6 | **Các bước thực hiện** | 1. Mở /login kèm location.state.from theo fixture.<br>2. Đăng nhập thành công với tài khoản đúng role.<br>3. Kiểm tra URL cuối cùng, history replace=true và nội dung trang đích. |
| 7 | **Dữ liệu để kiểm thử** | role=MEMBER; defaultTarget=/; location.state.from={'pathname': '/admin', 'search': '?tab=contests'} |
| 8 | **Kết quả mong đợi** | Đăng nhập lưu jamesthew_token vào localStorage; ADMIN vào đúng /admin?tab=contests; role khác bị ProtectedRoute chặn hiển thị ForbiddenPage. History dùng replace: true nên bấm Back không quay lại /login. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu LoginPage.jsx L25-47 và safeUrl.js getSafeInternalPath. |

### 39. UI-LOGIN-0039 — Điều hướng sau đăng nhập [MEMBER] với returnLocation: from.pathname='https://evil.example/phish' (Open Redirect URL tuyệt đối) [UI-LOGIN-0039]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 39 |
| 2 | **ID/Mã kiểm thử** | UI-LOGIN-0039 |
| 3 | **Tên kiểm thử** | Điều hướng sau đăng nhập [MEMBER] với returnLocation: from.pathname='https://evil.example/phish' (Open Redirect URL tuyệt đối) [UI-LOGIN-0039] |
| 4 | **Mô tả kiểm thử** | Kiểm tra logic tính target redirect trong LoginPage.jsx dòng 25-47 cho Member thường đang còn hạn. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite dev/preview build qua API Gateway (:8080) hoặc MSW/axios mock cô lập; localStorage sạch trước mỗi case; cookie HttpOnly refresh token bật withCredentials: true; viewport chuẩn 1280x800 (và 360x800 cho responsive). |
| 6 | **Các bước thực hiện** | 1. Mở /login kèm location.state.from theo fixture.<br>2. Đăng nhập thành công với tài khoản đúng role.<br>3. Kiểm tra URL cuối cùng, history replace=true và nội dung trang đích. |
| 7 | **Dữ liệu để kiểm thử** | role=MEMBER; defaultTarget=/; location.state.from={'pathname': 'https://evil.example/phish'} |
| 8 | **Kết quả mong đợi** | Đăng nhập lưu jamesthew_token vào localStorage; bị chặn (không bắt đầu bằng '/'), rơi về '/' hoặc fallbackTarget. History dùng replace: true nên bấm Back không quay lại /login. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu LoginPage.jsx L25-47 và safeUrl.js getSafeInternalPath. |

### 40. UI-LOGIN-0040 — Điều hướng sau đăng nhập [MEMBER] với returnLocation: from.pathname='//evil.example/phish' (Protocol-relative Open Redirect) [UI-LOGIN-0040]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 40 |
| 2 | **ID/Mã kiểm thử** | UI-LOGIN-0040 |
| 3 | **Tên kiểm thử** | Điều hướng sau đăng nhập [MEMBER] với returnLocation: from.pathname='//evil.example/phish' (Protocol-relative Open Redirect) [UI-LOGIN-0040] |
| 4 | **Mô tả kiểm thử** | Kiểm tra logic tính target redirect trong LoginPage.jsx dòng 25-47 cho Member thường đang còn hạn. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite dev/preview build qua API Gateway (:8080) hoặc MSW/axios mock cô lập; localStorage sạch trước mỗi case; cookie HttpOnly refresh token bật withCredentials: true; viewport chuẩn 1280x800 (và 360x800 cho responsive). |
| 6 | **Các bước thực hiện** | 1. Mở /login kèm location.state.from theo fixture.<br>2. Đăng nhập thành công với tài khoản đúng role.<br>3. Kiểm tra URL cuối cùng, history replace=true và nội dung trang đích. |
| 7 | **Dữ liệu để kiểm thử** | role=MEMBER; defaultTarget=/; location.state.from={'pathname': '//evil.example/phish'} |
| 8 | **Kết quả mong đợi** | Đăng nhập lưu jamesthew_token vào localStorage; bị chặn bởi !pathname.startsWith('//'), không chuyển ra domain ngoài. History dùng replace: true nên bấm Back không quay lại /login. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu LoginPage.jsx L25-47 và safeUrl.js getSafeInternalPath. |

### 41. UI-LOGIN-0041 — Điều hướng sau đăng nhập [MEMBER] với returnLocation: from.pathname='///evil.example' (Triple slash) [UI-LOGIN-0041]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 41 |
| 2 | **ID/Mã kiểm thử** | UI-LOGIN-0041 |
| 3 | **Tên kiểm thử** | Điều hướng sau đăng nhập [MEMBER] với returnLocation: from.pathname='///evil.example' (Triple slash) [UI-LOGIN-0041] |
| 4 | **Mô tả kiểm thử** | Kiểm tra logic tính target redirect trong LoginPage.jsx dòng 25-47 cho Member thường đang còn hạn. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite dev/preview build qua API Gateway (:8080) hoặc MSW/axios mock cô lập; localStorage sạch trước mỗi case; cookie HttpOnly refresh token bật withCredentials: true; viewport chuẩn 1280x800 (và 360x800 cho responsive). |
| 6 | **Các bước thực hiện** | 1. Mở /login kèm location.state.from theo fixture.<br>2. Đăng nhập thành công với tài khoản đúng role.<br>3. Kiểm tra URL cuối cùng, history replace=true và nội dung trang đích. |
| 7 | **Dữ liệu để kiểm thử** | role=MEMBER; defaultTarget=/; location.state.from={'pathname': '///evil.example'} |
| 8 | **Kết quả mong đợi** | Đăng nhập lưu jamesthew_token vào localStorage; bị chặn bởi !pathname.startsWith('//'), an toàn nội bộ. History dùng replace: true nên bấm Back không quay lại /login. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu LoginPage.jsx L25-47 và safeUrl.js getSafeInternalPath. |

### 42. UI-LOGIN-0042 — Điều hướng sau đăng nhập [MEMBER] với returnLocation: from.pathname='/\evil.example' (Backslash bypass kiểm toán bảo mật) [UI-LOGIN-0042]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 42 |
| 2 | **ID/Mã kiểm thử** | UI-LOGIN-0042 |
| 3 | **Tên kiểm thử** | Điều hướng sau đăng nhập [MEMBER] với returnLocation: from.pathname='/\evil.example' (Backslash bypass kiểm toán bảo mật) [UI-LOGIN-0042] |
| 4 | **Mô tả kiểm thử** | Kiểm tra logic tính target redirect trong LoginPage.jsx dòng 25-47 cho Member thường đang còn hạn. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite dev/preview build qua API Gateway (:8080) hoặc MSW/axios mock cô lập; localStorage sạch trước mỗi case; cookie HttpOnly refresh token bật withCredentials: true; viewport chuẩn 1280x800 (và 360x800 cho responsive). |
| 6 | **Các bước thực hiện** | 1. Mở /login kèm location.state.from theo fixture.<br>2. Đăng nhập thành công với tài khoản đúng role.<br>3. Kiểm tra URL cuối cùng, history replace=true và nội dung trang đích. |
| 7 | **Dữ liệu để kiểm thử** | role=MEMBER; defaultTarget=/; location.state.from={'pathname': '/\\evil.example'} |
| 8 | **Kết quả mong đợi** | Đăng nhập lưu jamesthew_token vào localStorage; Kiểm toán Senior QA: LoginPage hiện chỉ kiểm tra startsWith('/') && !startsWith('//'), cần đối chiếu với getSafeInternalPath trong safeUrl.js chặn dấu '\'.. History dùng replace: true nên bấm Back không quay lại /login. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu LoginPage.jsx L25-47 và safeUrl.js getSafeInternalPath. |

### 43. UI-LOGIN-0043 — Điều hướng sau đăng nhập [MEMBER] với returnLocation: from.pathname='javascript:alert(1)' [UI-LOGIN-0043]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 43 |
| 2 | **ID/Mã kiểm thử** | UI-LOGIN-0043 |
| 3 | **Tên kiểm thử** | Điều hướng sau đăng nhập [MEMBER] với returnLocation: from.pathname='javascript:alert(1)' [UI-LOGIN-0043] |
| 4 | **Mô tả kiểm thử** | Kiểm tra logic tính target redirect trong LoginPage.jsx dòng 25-47 cho Member thường đang còn hạn. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite dev/preview build qua API Gateway (:8080) hoặc MSW/axios mock cô lập; localStorage sạch trước mỗi case; cookie HttpOnly refresh token bật withCredentials: true; viewport chuẩn 1280x800 (và 360x800 cho responsive). |
| 6 | **Các bước thực hiện** | 1. Mở /login kèm location.state.from theo fixture.<br>2. Đăng nhập thành công với tài khoản đúng role.<br>3. Kiểm tra URL cuối cùng, history replace=true và nội dung trang đích. |
| 7 | **Dữ liệu để kiểm thử** | role=MEMBER; defaultTarget=/; location.state.from={'pathname': 'javascript:alert(1)'} |
| 8 | **Kết quả mong đợi** | Đăng nhập lưu jamesthew_token vào localStorage; bị chặn (không bắt đầu bằng '/'), chuyển về fallback an toàn. History dùng replace: true nên bấm Back không quay lại /login. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu LoginPage.jsx L25-47 và safeUrl.js getSafeInternalPath. |

### 44. UI-LOGIN-0044 — Điều hướng sau đăng nhập [MEMBER] với returnLocation: from.pathname=12345 (sai kiểu không phải string) [UI-LOGIN-0044]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 44 |
| 2 | **ID/Mã kiểm thử** | UI-LOGIN-0044 |
| 3 | **Tên kiểm thử** | Điều hướng sau đăng nhập [MEMBER] với returnLocation: from.pathname=12345 (sai kiểu không phải string) [UI-LOGIN-0044] |
| 4 | **Mô tả kiểm thử** | Kiểm tra logic tính target redirect trong LoginPage.jsx dòng 25-47 cho Member thường đang còn hạn. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite dev/preview build qua API Gateway (:8080) hoặc MSW/axios mock cô lập; localStorage sạch trước mỗi case; cookie HttpOnly refresh token bật withCredentials: true; viewport chuẩn 1280x800 (và 360x800 cho responsive). |
| 6 | **Các bước thực hiện** | 1. Mở /login kèm location.state.from theo fixture.<br>2. Đăng nhập thành công với tài khoản đúng role.<br>3. Kiểm tra URL cuối cùng, history replace=true và nội dung trang đích. |
| 7 | **Dữ liệu để kiểm thử** | role=MEMBER; defaultTarget=/; location.state.from={'pathname': 12345} |
| 8 | **Kết quả mong đợi** | Đăng nhập lưu jamesthew_token vào localStorage; typeof check chặn an toàn, rơi về '/'. History dùng replace: true nên bấm Back không quay lại /login. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu LoginPage.jsx L25-47 và safeUrl.js getSafeInternalPath. |

### 45. UI-LOGIN-0045 — Điều hướng sau đăng nhập [MEMBER] với returnLocation: from=null hoặc {} rỗng [UI-LOGIN-0045]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 45 |
| 2 | **ID/Mã kiểm thử** | UI-LOGIN-0045 |
| 3 | **Tên kiểm thử** | Điều hướng sau đăng nhập [MEMBER] với returnLocation: from=null hoặc {} rỗng [UI-LOGIN-0045] |
| 4 | **Mô tả kiểm thử** | Kiểm tra logic tính target redirect trong LoginPage.jsx dòng 25-47 cho Member thường đang còn hạn. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite dev/preview build qua API Gateway (:8080) hoặc MSW/axios mock cô lập; localStorage sạch trước mỗi case; cookie HttpOnly refresh token bật withCredentials: true; viewport chuẩn 1280x800 (và 360x800 cho responsive). |
| 6 | **Các bước thực hiện** | 1. Mở /login kèm location.state.from theo fixture.<br>2. Đăng nhập thành công với tài khoản đúng role.<br>3. Kiểm tra URL cuối cùng, history replace=true và nội dung trang đích. |
| 7 | **Dữ liệu để kiểm thử** | role=MEMBER; defaultTarget=/; location.state.from={} |
| 8 | **Kết quả mong đợi** | Đăng nhập lưu jamesthew_token vào localStorage; rơi về fallbackTarget theo role mà không crash. History dùng replace: true nên bấm Back không quay lại /login. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu LoginPage.jsx L25-47 và safeUrl.js getSafeInternalPath. |

### 46. UI-LOGIN-0046 — Điều hướng sau đăng nhập [EXPIRED_MEMBER] với returnLocation: không có location.state.from [UI-LOGIN-0046]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 46 |
| 2 | **ID/Mã kiểm thử** | UI-LOGIN-0046 |
| 3 | **Tên kiểm thử** | Điều hướng sau đăng nhập [EXPIRED_MEMBER] với returnLocation: không có location.state.from [UI-LOGIN-0046] |
| 4 | **Mô tả kiểm thử** | Kiểm tra logic tính target redirect trong LoginPage.jsx dòng 25-47 cho Member đã hết hạn gói (role='MEMBER', subscriptionExpired=true). |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite dev/preview build qua API Gateway (:8080) hoặc MSW/axios mock cô lập; localStorage sạch trước mỗi case; cookie HttpOnly refresh token bật withCredentials: true; viewport chuẩn 1280x800 (và 360x800 cho responsive). |
| 6 | **Các bước thực hiện** | 1. Mở /login kèm location.state.from theo fixture.<br>2. Đăng nhập thành công với tài khoản đúng role.<br>3. Kiểm tra URL cuối cùng, history replace=true và nội dung trang đích. |
| 7 | **Dữ liệu để kiểm thử** | role=EXPIRED_MEMBER; defaultTarget=/; location.state.from=None |
| 8 | **Kết quả mong đợi** | Đăng nhập lưu jamesthew_token vào localStorage; dùng fallbackTarget theo role. History dùng replace: true nên bấm Back không quay lại /login. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu LoginPage.jsx L25-47 và safeUrl.js getSafeInternalPath. |

### 47. UI-LOGIN-0047 — Điều hướng sau đăng nhập [EXPIRED_MEMBER] với returnLocation: from.pathname='/' [UI-LOGIN-0047]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 47 |
| 2 | **ID/Mã kiểm thử** | UI-LOGIN-0047 |
| 3 | **Tên kiểm thử** | Điều hướng sau đăng nhập [EXPIRED_MEMBER] với returnLocation: from.pathname='/' [UI-LOGIN-0047] |
| 4 | **Mô tả kiểm thử** | Kiểm tra logic tính target redirect trong LoginPage.jsx dòng 25-47 cho Member đã hết hạn gói (role='MEMBER', subscriptionExpired=true). |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite dev/preview build qua API Gateway (:8080) hoặc MSW/axios mock cô lập; localStorage sạch trước mỗi case; cookie HttpOnly refresh token bật withCredentials: true; viewport chuẩn 1280x800 (và 360x800 cho responsive). |
| 6 | **Các bước thực hiện** | 1. Mở /login kèm location.state.from theo fixture.<br>2. Đăng nhập thành công với tài khoản đúng role.<br>3. Kiểm tra URL cuối cùng, history replace=true và nội dung trang đích. |
| 7 | **Dữ liệu để kiểm thử** | role=EXPIRED_MEMBER; defaultTarget=/; location.state.from={'pathname': '/'} |
| 8 | **Kết quả mong đợi** | Đăng nhập lưu jamesthew_token vào localStorage; dùng fallbackTarget theo role (vì pathname === '/'). History dùng replace: true nên bấm Back không quay lại /login. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu LoginPage.jsx L25-47 và safeUrl.js getSafeInternalPath. |

### 48. UI-LOGIN-0048 — Điều hướng sau đăng nhập [EXPIRED_MEMBER] với returnLocation: from.pathname='/profile' [UI-LOGIN-0048]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 48 |
| 2 | **ID/Mã kiểm thử** | UI-LOGIN-0048 |
| 3 | **Tên kiểm thử** | Điều hướng sau đăng nhập [EXPIRED_MEMBER] với returnLocation: from.pathname='/profile' [UI-LOGIN-0048] |
| 4 | **Mô tả kiểm thử** | Kiểm tra logic tính target redirect trong LoginPage.jsx dòng 25-47 cho Member đã hết hạn gói (role='MEMBER', subscriptionExpired=true). |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite dev/preview build qua API Gateway (:8080) hoặc MSW/axios mock cô lập; localStorage sạch trước mỗi case; cookie HttpOnly refresh token bật withCredentials: true; viewport chuẩn 1280x800 (và 360x800 cho responsive). |
| 6 | **Các bước thực hiện** | 1. Mở /login kèm location.state.from theo fixture.<br>2. Đăng nhập thành công với tài khoản đúng role.<br>3. Kiểm tra URL cuối cùng, history replace=true và nội dung trang đích. |
| 7 | **Dữ liệu để kiểm thử** | role=EXPIRED_MEMBER; defaultTarget=/; location.state.from={'pathname': '/profile'} |
| 8 | **Kết quả mong đợi** | Đăng nhập lưu jamesthew_token vào localStorage; điều hướng về /profile (trừ khi role redirect guard can thiệp). History dùng replace: true nên bấm Back không quay lại /login. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu LoginPage.jsx L25-47 và safeUrl.js getSafeInternalPath. |

### 49. UI-LOGIN-0049 — Điều hướng sau đăng nhập [EXPIRED_MEMBER] với returnLocation: from.pathname='/recipes/501' [UI-LOGIN-0049]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 49 |
| 2 | **ID/Mã kiểm thử** | UI-LOGIN-0049 |
| 3 | **Tên kiểm thử** | Điều hướng sau đăng nhập [EXPIRED_MEMBER] với returnLocation: from.pathname='/recipes/501' [UI-LOGIN-0049] |
| 4 | **Mô tả kiểm thử** | Kiểm tra logic tính target redirect trong LoginPage.jsx dòng 25-47 cho Member đã hết hạn gói (role='MEMBER', subscriptionExpired=true). |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite dev/preview build qua API Gateway (:8080) hoặc MSW/axios mock cô lập; localStorage sạch trước mỗi case; cookie HttpOnly refresh token bật withCredentials: true; viewport chuẩn 1280x800 (và 360x800 cho responsive). |
| 6 | **Các bước thực hiện** | 1. Mở /login kèm location.state.from theo fixture.<br>2. Đăng nhập thành công với tài khoản đúng role.<br>3. Kiểm tra URL cuối cùng, history replace=true và nội dung trang đích. |
| 7 | **Dữ liệu để kiểm thử** | role=EXPIRED_MEMBER; defaultTarget=/; location.state.from={'pathname': '/recipes/501'} |
| 8 | **Kết quả mong đợi** | Đăng nhập lưu jamesthew_token vào localStorage; điều hướng về /recipes/501. History dùng replace: true nên bấm Back không quay lại /login. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu LoginPage.jsx L25-47 và safeUrl.js getSafeInternalPath. |

### 50. UI-LOGIN-0050 — Điều hướng sau đăng nhập [EXPIRED_MEMBER] với returnLocation: from.pathname='/recipes/502' kèm search & hash [UI-LOGIN-0050]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 50 |
| 2 | **ID/Mã kiểm thử** | UI-LOGIN-0050 |
| 3 | **Tên kiểm thử** | Điều hướng sau đăng nhập [EXPIRED_MEMBER] với returnLocation: from.pathname='/recipes/502' kèm search & hash [UI-LOGIN-0050] |
| 4 | **Mô tả kiểm thử** | Kiểm tra logic tính target redirect trong LoginPage.jsx dòng 25-47 cho Member đã hết hạn gói (role='MEMBER', subscriptionExpired=true). |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite dev/preview build qua API Gateway (:8080) hoặc MSW/axios mock cô lập; localStorage sạch trước mỗi case; cookie HttpOnly refresh token bật withCredentials: true; viewport chuẩn 1280x800 (và 360x800 cho responsive). |
| 6 | **Các bước thực hiện** | 1. Mở /login kèm location.state.from theo fixture.<br>2. Đăng nhập thành công với tài khoản đúng role.<br>3. Kiểm tra URL cuối cùng, history replace=true và nội dung trang đích. |
| 7 | **Dữ liệu để kiểm thử** | role=EXPIRED_MEMBER; defaultTarget=/; location.state.from={'pathname': '/recipes/502', 'search': '?tab=steps', 'hash': '#ingredients'} |
| 8 | **Kết quả mong đợi** | Đăng nhập lưu jamesthew_token vào localStorage; giữ nguyên '/recipes/502?tab=steps#ingredients'. History dùng replace: true nên bấm Back không quay lại /login. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu LoginPage.jsx L25-47 và safeUrl.js getSafeInternalPath. |

### 51. UI-LOGIN-0051 — Điều hướng sau đăng nhập [EXPIRED_MEMBER] với returnLocation: from.pathname='/my-recipes' [UI-LOGIN-0051]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 51 |
| 2 | **ID/Mã kiểm thử** | UI-LOGIN-0051 |
| 3 | **Tên kiểm thử** | Điều hướng sau đăng nhập [EXPIRED_MEMBER] với returnLocation: from.pathname='/my-recipes' [UI-LOGIN-0051] |
| 4 | **Mô tả kiểm thử** | Kiểm tra logic tính target redirect trong LoginPage.jsx dòng 25-47 cho Member đã hết hạn gói (role='MEMBER', subscriptionExpired=true). |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite dev/preview build qua API Gateway (:8080) hoặc MSW/axios mock cô lập; localStorage sạch trước mỗi case; cookie HttpOnly refresh token bật withCredentials: true; viewport chuẩn 1280x800 (và 360x800 cho responsive). |
| 6 | **Các bước thực hiện** | 1. Mở /login kèm location.state.from theo fixture.<br>2. Đăng nhập thành công với tài khoản đúng role.<br>3. Kiểm tra URL cuối cùng, history replace=true và nội dung trang đích. |
| 7 | **Dữ liệu để kiểm thử** | role=EXPIRED_MEMBER; defaultTarget=/; location.state.from={'pathname': '/my-recipes'} |
| 8 | **Kết quả mong đợi** | Đăng nhập lưu jamesthew_token vào localStorage; điều hướng về /my-recipes. History dùng replace: true nên bấm Back không quay lại /login. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu LoginPage.jsx L25-47 và safeUrl.js getSafeInternalPath. |

### 52. UI-LOGIN-0052 — Điều hướng sau đăng nhập [EXPIRED_MEMBER] với returnLocation: from.pathname='/contests/3001' [UI-LOGIN-0052]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 52 |
| 2 | **ID/Mã kiểm thử** | UI-LOGIN-0052 |
| 3 | **Tên kiểm thử** | Điều hướng sau đăng nhập [EXPIRED_MEMBER] với returnLocation: from.pathname='/contests/3001' [UI-LOGIN-0052] |
| 4 | **Mô tả kiểm thử** | Kiểm tra logic tính target redirect trong LoginPage.jsx dòng 25-47 cho Member đã hết hạn gói (role='MEMBER', subscriptionExpired=true). |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite dev/preview build qua API Gateway (:8080) hoặc MSW/axios mock cô lập; localStorage sạch trước mỗi case; cookie HttpOnly refresh token bật withCredentials: true; viewport chuẩn 1280x800 (và 360x800 cho responsive). |
| 6 | **Các bước thực hiện** | 1. Mở /login kèm location.state.from theo fixture.<br>2. Đăng nhập thành công với tài khoản đúng role.<br>3. Kiểm tra URL cuối cùng, history replace=true và nội dung trang đích. |
| 7 | **Dữ liệu để kiểm thử** | role=EXPIRED_MEMBER; defaultTarget=/; location.state.from={'pathname': '/contests/3001'} |
| 8 | **Kết quả mong đợi** | Đăng nhập lưu jamesthew_token vào localStorage; điều hướng về /contests/3001. History dùng replace: true nên bấm Back không quay lại /login. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu LoginPage.jsx L25-47 và safeUrl.js getSafeInternalPath. |

### 53. UI-LOGIN-0053 — Điều hướng sau đăng nhập [EXPIRED_MEMBER] với returnLocation: from.pathname='/admin' kèm ?tab=contests [UI-LOGIN-0053]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 53 |
| 2 | **ID/Mã kiểm thử** | UI-LOGIN-0053 |
| 3 | **Tên kiểm thử** | Điều hướng sau đăng nhập [EXPIRED_MEMBER] với returnLocation: from.pathname='/admin' kèm ?tab=contests [UI-LOGIN-0053] |
| 4 | **Mô tả kiểm thử** | Kiểm tra logic tính target redirect trong LoginPage.jsx dòng 25-47 cho Member đã hết hạn gói (role='MEMBER', subscriptionExpired=true). |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite dev/preview build qua API Gateway (:8080) hoặc MSW/axios mock cô lập; localStorage sạch trước mỗi case; cookie HttpOnly refresh token bật withCredentials: true; viewport chuẩn 1280x800 (và 360x800 cho responsive). |
| 6 | **Các bước thực hiện** | 1. Mở /login kèm location.state.from theo fixture.<br>2. Đăng nhập thành công với tài khoản đúng role.<br>3. Kiểm tra URL cuối cùng, history replace=true và nội dung trang đích. |
| 7 | **Dữ liệu để kiểm thử** | role=EXPIRED_MEMBER; defaultTarget=/; location.state.from={'pathname': '/admin', 'search': '?tab=contests'} |
| 8 | **Kết quả mong đợi** | Đăng nhập lưu jamesthew_token vào localStorage; ADMIN vào đúng /admin?tab=contests; role khác bị ProtectedRoute chặn hiển thị ForbiddenPage. History dùng replace: true nên bấm Back không quay lại /login. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu LoginPage.jsx L25-47 và safeUrl.js getSafeInternalPath. |

### 54. UI-LOGIN-0054 — Điều hướng sau đăng nhập [EXPIRED_MEMBER] với returnLocation: from.pathname='https://evil.example/phish' (Open Redirect URL tuyệt đối) [UI-LOGIN-0054]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 54 |
| 2 | **ID/Mã kiểm thử** | UI-LOGIN-0054 |
| 3 | **Tên kiểm thử** | Điều hướng sau đăng nhập [EXPIRED_MEMBER] với returnLocation: from.pathname='https://evil.example/phish' (Open Redirect URL tuyệt đối) [UI-LOGIN-0054] |
| 4 | **Mô tả kiểm thử** | Kiểm tra logic tính target redirect trong LoginPage.jsx dòng 25-47 cho Member đã hết hạn gói (role='MEMBER', subscriptionExpired=true). |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite dev/preview build qua API Gateway (:8080) hoặc MSW/axios mock cô lập; localStorage sạch trước mỗi case; cookie HttpOnly refresh token bật withCredentials: true; viewport chuẩn 1280x800 (và 360x800 cho responsive). |
| 6 | **Các bước thực hiện** | 1. Mở /login kèm location.state.from theo fixture.<br>2. Đăng nhập thành công với tài khoản đúng role.<br>3. Kiểm tra URL cuối cùng, history replace=true và nội dung trang đích. |
| 7 | **Dữ liệu để kiểm thử** | role=EXPIRED_MEMBER; defaultTarget=/; location.state.from={'pathname': 'https://evil.example/phish'} |
| 8 | **Kết quả mong đợi** | Đăng nhập lưu jamesthew_token vào localStorage; bị chặn (không bắt đầu bằng '/'), rơi về '/' hoặc fallbackTarget. History dùng replace: true nên bấm Back không quay lại /login. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu LoginPage.jsx L25-47 và safeUrl.js getSafeInternalPath. |

### 55. UI-LOGIN-0055 — Điều hướng sau đăng nhập [EXPIRED_MEMBER] với returnLocation: from.pathname='//evil.example/phish' (Protocol-relative Open Redirect) [UI-LOGIN-0055]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 55 |
| 2 | **ID/Mã kiểm thử** | UI-LOGIN-0055 |
| 3 | **Tên kiểm thử** | Điều hướng sau đăng nhập [EXPIRED_MEMBER] với returnLocation: from.pathname='//evil.example/phish' (Protocol-relative Open Redirect) [UI-LOGIN-0055] |
| 4 | **Mô tả kiểm thử** | Kiểm tra logic tính target redirect trong LoginPage.jsx dòng 25-47 cho Member đã hết hạn gói (role='MEMBER', subscriptionExpired=true). |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite dev/preview build qua API Gateway (:8080) hoặc MSW/axios mock cô lập; localStorage sạch trước mỗi case; cookie HttpOnly refresh token bật withCredentials: true; viewport chuẩn 1280x800 (và 360x800 cho responsive). |
| 6 | **Các bước thực hiện** | 1. Mở /login kèm location.state.from theo fixture.<br>2. Đăng nhập thành công với tài khoản đúng role.<br>3. Kiểm tra URL cuối cùng, history replace=true và nội dung trang đích. |
| 7 | **Dữ liệu để kiểm thử** | role=EXPIRED_MEMBER; defaultTarget=/; location.state.from={'pathname': '//evil.example/phish'} |
| 8 | **Kết quả mong đợi** | Đăng nhập lưu jamesthew_token vào localStorage; bị chặn bởi !pathname.startsWith('//'), không chuyển ra domain ngoài. History dùng replace: true nên bấm Back không quay lại /login. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu LoginPage.jsx L25-47 và safeUrl.js getSafeInternalPath. |

### 56. UI-LOGIN-0056 — Điều hướng sau đăng nhập [EXPIRED_MEMBER] với returnLocation: from.pathname='///evil.example' (Triple slash) [UI-LOGIN-0056]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 56 |
| 2 | **ID/Mã kiểm thử** | UI-LOGIN-0056 |
| 3 | **Tên kiểm thử** | Điều hướng sau đăng nhập [EXPIRED_MEMBER] với returnLocation: from.pathname='///evil.example' (Triple slash) [UI-LOGIN-0056] |
| 4 | **Mô tả kiểm thử** | Kiểm tra logic tính target redirect trong LoginPage.jsx dòng 25-47 cho Member đã hết hạn gói (role='MEMBER', subscriptionExpired=true). |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite dev/preview build qua API Gateway (:8080) hoặc MSW/axios mock cô lập; localStorage sạch trước mỗi case; cookie HttpOnly refresh token bật withCredentials: true; viewport chuẩn 1280x800 (và 360x800 cho responsive). |
| 6 | **Các bước thực hiện** | 1. Mở /login kèm location.state.from theo fixture.<br>2. Đăng nhập thành công với tài khoản đúng role.<br>3. Kiểm tra URL cuối cùng, history replace=true và nội dung trang đích. |
| 7 | **Dữ liệu để kiểm thử** | role=EXPIRED_MEMBER; defaultTarget=/; location.state.from={'pathname': '///evil.example'} |
| 8 | **Kết quả mong đợi** | Đăng nhập lưu jamesthew_token vào localStorage; bị chặn bởi !pathname.startsWith('//'), an toàn nội bộ. History dùng replace: true nên bấm Back không quay lại /login. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu LoginPage.jsx L25-47 và safeUrl.js getSafeInternalPath. |

### 57. UI-LOGIN-0057 — Điều hướng sau đăng nhập [EXPIRED_MEMBER] với returnLocation: from.pathname='/\evil.example' (Backslash bypass kiểm toán bảo mật) [UI-LOGIN-0057]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 57 |
| 2 | **ID/Mã kiểm thử** | UI-LOGIN-0057 |
| 3 | **Tên kiểm thử** | Điều hướng sau đăng nhập [EXPIRED_MEMBER] với returnLocation: from.pathname='/\evil.example' (Backslash bypass kiểm toán bảo mật) [UI-LOGIN-0057] |
| 4 | **Mô tả kiểm thử** | Kiểm tra logic tính target redirect trong LoginPage.jsx dòng 25-47 cho Member đã hết hạn gói (role='MEMBER', subscriptionExpired=true). |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite dev/preview build qua API Gateway (:8080) hoặc MSW/axios mock cô lập; localStorage sạch trước mỗi case; cookie HttpOnly refresh token bật withCredentials: true; viewport chuẩn 1280x800 (và 360x800 cho responsive). |
| 6 | **Các bước thực hiện** | 1. Mở /login kèm location.state.from theo fixture.<br>2. Đăng nhập thành công với tài khoản đúng role.<br>3. Kiểm tra URL cuối cùng, history replace=true và nội dung trang đích. |
| 7 | **Dữ liệu để kiểm thử** | role=EXPIRED_MEMBER; defaultTarget=/; location.state.from={'pathname': '/\\evil.example'} |
| 8 | **Kết quả mong đợi** | Đăng nhập lưu jamesthew_token vào localStorage; Kiểm toán Senior QA: LoginPage hiện chỉ kiểm tra startsWith('/') && !startsWith('//'), cần đối chiếu với getSafeInternalPath trong safeUrl.js chặn dấu '\'.. History dùng replace: true nên bấm Back không quay lại /login. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu LoginPage.jsx L25-47 và safeUrl.js getSafeInternalPath. |

### 58. UI-LOGIN-0058 — Điều hướng sau đăng nhập [EXPIRED_MEMBER] với returnLocation: from.pathname='javascript:alert(1)' [UI-LOGIN-0058]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 58 |
| 2 | **ID/Mã kiểm thử** | UI-LOGIN-0058 |
| 3 | **Tên kiểm thử** | Điều hướng sau đăng nhập [EXPIRED_MEMBER] với returnLocation: from.pathname='javascript:alert(1)' [UI-LOGIN-0058] |
| 4 | **Mô tả kiểm thử** | Kiểm tra logic tính target redirect trong LoginPage.jsx dòng 25-47 cho Member đã hết hạn gói (role='MEMBER', subscriptionExpired=true). |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite dev/preview build qua API Gateway (:8080) hoặc MSW/axios mock cô lập; localStorage sạch trước mỗi case; cookie HttpOnly refresh token bật withCredentials: true; viewport chuẩn 1280x800 (và 360x800 cho responsive). |
| 6 | **Các bước thực hiện** | 1. Mở /login kèm location.state.from theo fixture.<br>2. Đăng nhập thành công với tài khoản đúng role.<br>3. Kiểm tra URL cuối cùng, history replace=true và nội dung trang đích. |
| 7 | **Dữ liệu để kiểm thử** | role=EXPIRED_MEMBER; defaultTarget=/; location.state.from={'pathname': 'javascript:alert(1)'} |
| 8 | **Kết quả mong đợi** | Đăng nhập lưu jamesthew_token vào localStorage; bị chặn (không bắt đầu bằng '/'), chuyển về fallback an toàn. History dùng replace: true nên bấm Back không quay lại /login. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu LoginPage.jsx L25-47 và safeUrl.js getSafeInternalPath. |

### 59. UI-LOGIN-0059 — Điều hướng sau đăng nhập [EXPIRED_MEMBER] với returnLocation: from.pathname=12345 (sai kiểu không phải string) [UI-LOGIN-0059]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 59 |
| 2 | **ID/Mã kiểm thử** | UI-LOGIN-0059 |
| 3 | **Tên kiểm thử** | Điều hướng sau đăng nhập [EXPIRED_MEMBER] với returnLocation: from.pathname=12345 (sai kiểu không phải string) [UI-LOGIN-0059] |
| 4 | **Mô tả kiểm thử** | Kiểm tra logic tính target redirect trong LoginPage.jsx dòng 25-47 cho Member đã hết hạn gói (role='MEMBER', subscriptionExpired=true). |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite dev/preview build qua API Gateway (:8080) hoặc MSW/axios mock cô lập; localStorage sạch trước mỗi case; cookie HttpOnly refresh token bật withCredentials: true; viewport chuẩn 1280x800 (và 360x800 cho responsive). |
| 6 | **Các bước thực hiện** | 1. Mở /login kèm location.state.from theo fixture.<br>2. Đăng nhập thành công với tài khoản đúng role.<br>3. Kiểm tra URL cuối cùng, history replace=true và nội dung trang đích. |
| 7 | **Dữ liệu để kiểm thử** | role=EXPIRED_MEMBER; defaultTarget=/; location.state.from={'pathname': 12345} |
| 8 | **Kết quả mong đợi** | Đăng nhập lưu jamesthew_token vào localStorage; typeof check chặn an toàn, rơi về '/'. History dùng replace: true nên bấm Back không quay lại /login. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu LoginPage.jsx L25-47 và safeUrl.js getSafeInternalPath. |

### 60. UI-LOGIN-0060 — Điều hướng sau đăng nhập [EXPIRED_MEMBER] với returnLocation: from=null hoặc {} rỗng [UI-LOGIN-0060]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 60 |
| 2 | **ID/Mã kiểm thử** | UI-LOGIN-0060 |
| 3 | **Tên kiểm thử** | Điều hướng sau đăng nhập [EXPIRED_MEMBER] với returnLocation: from=null hoặc {} rỗng [UI-LOGIN-0060] |
| 4 | **Mô tả kiểm thử** | Kiểm tra logic tính target redirect trong LoginPage.jsx dòng 25-47 cho Member đã hết hạn gói (role='MEMBER', subscriptionExpired=true). |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite dev/preview build qua API Gateway (:8080) hoặc MSW/axios mock cô lập; localStorage sạch trước mỗi case; cookie HttpOnly refresh token bật withCredentials: true; viewport chuẩn 1280x800 (và 360x800 cho responsive). |
| 6 | **Các bước thực hiện** | 1. Mở /login kèm location.state.from theo fixture.<br>2. Đăng nhập thành công với tài khoản đúng role.<br>3. Kiểm tra URL cuối cùng, history replace=true và nội dung trang đích. |
| 7 | **Dữ liệu để kiểm thử** | role=EXPIRED_MEMBER; defaultTarget=/; location.state.from={} |
| 8 | **Kết quả mong đợi** | Đăng nhập lưu jamesthew_token vào localStorage; rơi về fallbackTarget theo role mà không crash. History dùng replace: true nên bấm Back không quay lại /login. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu LoginPage.jsx L25-47 và safeUrl.js getSafeInternalPath. |

### 61. UI-LOGIN-0061 — Điều hướng sau đăng nhập [CHEF] với returnLocation: không có location.state.from [UI-LOGIN-0061]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 61 |
| 2 | **ID/Mã kiểm thử** | UI-LOGIN-0061 |
| 3 | **Tên kiểm thử** | Điều hướng sau đăng nhập [CHEF] với returnLocation: không có location.state.from [UI-LOGIN-0061] |
| 4 | **Mô tả kiểm thử** | Kiểm tra logic tính target redirect trong LoginPage.jsx dòng 25-47 cho Resident Chef (role='CHEF'). |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite dev/preview build qua API Gateway (:8080) hoặc MSW/axios mock cô lập; localStorage sạch trước mỗi case; cookie HttpOnly refresh token bật withCredentials: true; viewport chuẩn 1280x800 (và 360x800 cho responsive). |
| 6 | **Các bước thực hiện** | 1. Mở /login kèm location.state.from theo fixture.<br>2. Đăng nhập thành công với tài khoản đúng role.<br>3. Kiểm tra URL cuối cùng, history replace=true và nội dung trang đích. |
| 7 | **Dữ liệu để kiểm thử** | role=CHEF; defaultTarget=/chef; location.state.from=None |
| 8 | **Kết quả mong đợi** | Đăng nhập lưu jamesthew_token vào localStorage; dùng fallbackTarget theo role. History dùng replace: true nên bấm Back không quay lại /login. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu LoginPage.jsx L25-47 và safeUrl.js getSafeInternalPath. |

### 62. UI-LOGIN-0062 — Điều hướng sau đăng nhập [CHEF] với returnLocation: from.pathname='/' [UI-LOGIN-0062]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 62 |
| 2 | **ID/Mã kiểm thử** | UI-LOGIN-0062 |
| 3 | **Tên kiểm thử** | Điều hướng sau đăng nhập [CHEF] với returnLocation: from.pathname='/' [UI-LOGIN-0062] |
| 4 | **Mô tả kiểm thử** | Kiểm tra logic tính target redirect trong LoginPage.jsx dòng 25-47 cho Resident Chef (role='CHEF'). |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite dev/preview build qua API Gateway (:8080) hoặc MSW/axios mock cô lập; localStorage sạch trước mỗi case; cookie HttpOnly refresh token bật withCredentials: true; viewport chuẩn 1280x800 (và 360x800 cho responsive). |
| 6 | **Các bước thực hiện** | 1. Mở /login kèm location.state.from theo fixture.<br>2. Đăng nhập thành công với tài khoản đúng role.<br>3. Kiểm tra URL cuối cùng, history replace=true và nội dung trang đích. |
| 7 | **Dữ liệu để kiểm thử** | role=CHEF; defaultTarget=/chef; location.state.from={'pathname': '/'} |
| 8 | **Kết quả mong đợi** | Đăng nhập lưu jamesthew_token vào localStorage; dùng fallbackTarget theo role (vì pathname === '/'). History dùng replace: true nên bấm Back không quay lại /login. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu LoginPage.jsx L25-47 và safeUrl.js getSafeInternalPath. |

### 63. UI-LOGIN-0063 — Điều hướng sau đăng nhập [CHEF] với returnLocation: from.pathname='/profile' [UI-LOGIN-0063]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 63 |
| 2 | **ID/Mã kiểm thử** | UI-LOGIN-0063 |
| 3 | **Tên kiểm thử** | Điều hướng sau đăng nhập [CHEF] với returnLocation: from.pathname='/profile' [UI-LOGIN-0063] |
| 4 | **Mô tả kiểm thử** | Kiểm tra logic tính target redirect trong LoginPage.jsx dòng 25-47 cho Resident Chef (role='CHEF'). |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite dev/preview build qua API Gateway (:8080) hoặc MSW/axios mock cô lập; localStorage sạch trước mỗi case; cookie HttpOnly refresh token bật withCredentials: true; viewport chuẩn 1280x800 (và 360x800 cho responsive). |
| 6 | **Các bước thực hiện** | 1. Mở /login kèm location.state.from theo fixture.<br>2. Đăng nhập thành công với tài khoản đúng role.<br>3. Kiểm tra URL cuối cùng, history replace=true và nội dung trang đích. |
| 7 | **Dữ liệu để kiểm thử** | role=CHEF; defaultTarget=/chef; location.state.from={'pathname': '/profile'} |
| 8 | **Kết quả mong đợi** | Đăng nhập lưu jamesthew_token vào localStorage; điều hướng về /profile (trừ khi role redirect guard can thiệp). History dùng replace: true nên bấm Back không quay lại /login. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu LoginPage.jsx L25-47 và safeUrl.js getSafeInternalPath. |

### 64. UI-LOGIN-0064 — Điều hướng sau đăng nhập [CHEF] với returnLocation: from.pathname='/recipes/501' [UI-LOGIN-0064]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 64 |
| 2 | **ID/Mã kiểm thử** | UI-LOGIN-0064 |
| 3 | **Tên kiểm thử** | Điều hướng sau đăng nhập [CHEF] với returnLocation: from.pathname='/recipes/501' [UI-LOGIN-0064] |
| 4 | **Mô tả kiểm thử** | Kiểm tra logic tính target redirect trong LoginPage.jsx dòng 25-47 cho Resident Chef (role='CHEF'). |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite dev/preview build qua API Gateway (:8080) hoặc MSW/axios mock cô lập; localStorage sạch trước mỗi case; cookie HttpOnly refresh token bật withCredentials: true; viewport chuẩn 1280x800 (và 360x800 cho responsive). |
| 6 | **Các bước thực hiện** | 1. Mở /login kèm location.state.from theo fixture.<br>2. Đăng nhập thành công với tài khoản đúng role.<br>3. Kiểm tra URL cuối cùng, history replace=true và nội dung trang đích. |
| 7 | **Dữ liệu để kiểm thử** | role=CHEF; defaultTarget=/chef; location.state.from={'pathname': '/recipes/501'} |
| 8 | **Kết quả mong đợi** | Đăng nhập lưu jamesthew_token vào localStorage; điều hướng về /recipes/501. History dùng replace: true nên bấm Back không quay lại /login. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu LoginPage.jsx L25-47 và safeUrl.js getSafeInternalPath. |

### 65. UI-LOGIN-0065 — Điều hướng sau đăng nhập [CHEF] với returnLocation: from.pathname='/recipes/502' kèm search & hash [UI-LOGIN-0065]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 65 |
| 2 | **ID/Mã kiểm thử** | UI-LOGIN-0065 |
| 3 | **Tên kiểm thử** | Điều hướng sau đăng nhập [CHEF] với returnLocation: from.pathname='/recipes/502' kèm search & hash [UI-LOGIN-0065] |
| 4 | **Mô tả kiểm thử** | Kiểm tra logic tính target redirect trong LoginPage.jsx dòng 25-47 cho Resident Chef (role='CHEF'). |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite dev/preview build qua API Gateway (:8080) hoặc MSW/axios mock cô lập; localStorage sạch trước mỗi case; cookie HttpOnly refresh token bật withCredentials: true; viewport chuẩn 1280x800 (và 360x800 cho responsive). |
| 6 | **Các bước thực hiện** | 1. Mở /login kèm location.state.from theo fixture.<br>2. Đăng nhập thành công với tài khoản đúng role.<br>3. Kiểm tra URL cuối cùng, history replace=true và nội dung trang đích. |
| 7 | **Dữ liệu để kiểm thử** | role=CHEF; defaultTarget=/chef; location.state.from={'pathname': '/recipes/502', 'search': '?tab=steps', 'hash': '#ingredients'} |
| 8 | **Kết quả mong đợi** | Đăng nhập lưu jamesthew_token vào localStorage; giữ nguyên '/recipes/502?tab=steps#ingredients'. History dùng replace: true nên bấm Back không quay lại /login. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu LoginPage.jsx L25-47 và safeUrl.js getSafeInternalPath. |

### 66. UI-LOGIN-0066 — Điều hướng sau đăng nhập [CHEF] với returnLocation: from.pathname='/my-recipes' [UI-LOGIN-0066]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 66 |
| 2 | **ID/Mã kiểm thử** | UI-LOGIN-0066 |
| 3 | **Tên kiểm thử** | Điều hướng sau đăng nhập [CHEF] với returnLocation: from.pathname='/my-recipes' [UI-LOGIN-0066] |
| 4 | **Mô tả kiểm thử** | Kiểm tra logic tính target redirect trong LoginPage.jsx dòng 25-47 cho Resident Chef (role='CHEF'). |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite dev/preview build qua API Gateway (:8080) hoặc MSW/axios mock cô lập; localStorage sạch trước mỗi case; cookie HttpOnly refresh token bật withCredentials: true; viewport chuẩn 1280x800 (và 360x800 cho responsive). |
| 6 | **Các bước thực hiện** | 1. Mở /login kèm location.state.from theo fixture.<br>2. Đăng nhập thành công với tài khoản đúng role.<br>3. Kiểm tra URL cuối cùng, history replace=true và nội dung trang đích. |
| 7 | **Dữ liệu để kiểm thử** | role=CHEF; defaultTarget=/chef; location.state.from={'pathname': '/my-recipes'} |
| 8 | **Kết quả mong đợi** | Đăng nhập lưu jamesthew_token vào localStorage; điều hướng về /my-recipes. History dùng replace: true nên bấm Back không quay lại /login. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu LoginPage.jsx L25-47 và safeUrl.js getSafeInternalPath. |

### 67. UI-LOGIN-0067 — Điều hướng sau đăng nhập [CHEF] với returnLocation: from.pathname='/contests/3001' [UI-LOGIN-0067]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 67 |
| 2 | **ID/Mã kiểm thử** | UI-LOGIN-0067 |
| 3 | **Tên kiểm thử** | Điều hướng sau đăng nhập [CHEF] với returnLocation: from.pathname='/contests/3001' [UI-LOGIN-0067] |
| 4 | **Mô tả kiểm thử** | Kiểm tra logic tính target redirect trong LoginPage.jsx dòng 25-47 cho Resident Chef (role='CHEF'). |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite dev/preview build qua API Gateway (:8080) hoặc MSW/axios mock cô lập; localStorage sạch trước mỗi case; cookie HttpOnly refresh token bật withCredentials: true; viewport chuẩn 1280x800 (và 360x800 cho responsive). |
| 6 | **Các bước thực hiện** | 1. Mở /login kèm location.state.from theo fixture.<br>2. Đăng nhập thành công với tài khoản đúng role.<br>3. Kiểm tra URL cuối cùng, history replace=true và nội dung trang đích. |
| 7 | **Dữ liệu để kiểm thử** | role=CHEF; defaultTarget=/chef; location.state.from={'pathname': '/contests/3001'} |
| 8 | **Kết quả mong đợi** | Đăng nhập lưu jamesthew_token vào localStorage; điều hướng về /contests/3001. History dùng replace: true nên bấm Back không quay lại /login. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu LoginPage.jsx L25-47 và safeUrl.js getSafeInternalPath. |

### 68. UI-LOGIN-0068 — Điều hướng sau đăng nhập [CHEF] với returnLocation: from.pathname='/admin' kèm ?tab=contests [UI-LOGIN-0068]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 68 |
| 2 | **ID/Mã kiểm thử** | UI-LOGIN-0068 |
| 3 | **Tên kiểm thử** | Điều hướng sau đăng nhập [CHEF] với returnLocation: from.pathname='/admin' kèm ?tab=contests [UI-LOGIN-0068] |
| 4 | **Mô tả kiểm thử** | Kiểm tra logic tính target redirect trong LoginPage.jsx dòng 25-47 cho Resident Chef (role='CHEF'). |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite dev/preview build qua API Gateway (:8080) hoặc MSW/axios mock cô lập; localStorage sạch trước mỗi case; cookie HttpOnly refresh token bật withCredentials: true; viewport chuẩn 1280x800 (và 360x800 cho responsive). |
| 6 | **Các bước thực hiện** | 1. Mở /login kèm location.state.from theo fixture.<br>2. Đăng nhập thành công với tài khoản đúng role.<br>3. Kiểm tra URL cuối cùng, history replace=true và nội dung trang đích. |
| 7 | **Dữ liệu để kiểm thử** | role=CHEF; defaultTarget=/chef; location.state.from={'pathname': '/admin', 'search': '?tab=contests'} |
| 8 | **Kết quả mong đợi** | Đăng nhập lưu jamesthew_token vào localStorage; ADMIN vào đúng /admin?tab=contests; role khác bị ProtectedRoute chặn hiển thị ForbiddenPage. History dùng replace: true nên bấm Back không quay lại /login. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu LoginPage.jsx L25-47 và safeUrl.js getSafeInternalPath. |

### 69. UI-LOGIN-0069 — Điều hướng sau đăng nhập [CHEF] với returnLocation: from.pathname='https://evil.example/phish' (Open Redirect URL tuyệt đối) [UI-LOGIN-0069]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 69 |
| 2 | **ID/Mã kiểm thử** | UI-LOGIN-0069 |
| 3 | **Tên kiểm thử** | Điều hướng sau đăng nhập [CHEF] với returnLocation: from.pathname='https://evil.example/phish' (Open Redirect URL tuyệt đối) [UI-LOGIN-0069] |
| 4 | **Mô tả kiểm thử** | Kiểm tra logic tính target redirect trong LoginPage.jsx dòng 25-47 cho Resident Chef (role='CHEF'). |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite dev/preview build qua API Gateway (:8080) hoặc MSW/axios mock cô lập; localStorage sạch trước mỗi case; cookie HttpOnly refresh token bật withCredentials: true; viewport chuẩn 1280x800 (và 360x800 cho responsive). |
| 6 | **Các bước thực hiện** | 1. Mở /login kèm location.state.from theo fixture.<br>2. Đăng nhập thành công với tài khoản đúng role.<br>3. Kiểm tra URL cuối cùng, history replace=true và nội dung trang đích. |
| 7 | **Dữ liệu để kiểm thử** | role=CHEF; defaultTarget=/chef; location.state.from={'pathname': 'https://evil.example/phish'} |
| 8 | **Kết quả mong đợi** | Đăng nhập lưu jamesthew_token vào localStorage; bị chặn (không bắt đầu bằng '/'), rơi về '/' hoặc fallbackTarget. History dùng replace: true nên bấm Back không quay lại /login. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu LoginPage.jsx L25-47 và safeUrl.js getSafeInternalPath. |

### 70. UI-LOGIN-0070 — Điều hướng sau đăng nhập [CHEF] với returnLocation: from.pathname='//evil.example/phish' (Protocol-relative Open Redirect) [UI-LOGIN-0070]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 70 |
| 2 | **ID/Mã kiểm thử** | UI-LOGIN-0070 |
| 3 | **Tên kiểm thử** | Điều hướng sau đăng nhập [CHEF] với returnLocation: from.pathname='//evil.example/phish' (Protocol-relative Open Redirect) [UI-LOGIN-0070] |
| 4 | **Mô tả kiểm thử** | Kiểm tra logic tính target redirect trong LoginPage.jsx dòng 25-47 cho Resident Chef (role='CHEF'). |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite dev/preview build qua API Gateway (:8080) hoặc MSW/axios mock cô lập; localStorage sạch trước mỗi case; cookie HttpOnly refresh token bật withCredentials: true; viewport chuẩn 1280x800 (và 360x800 cho responsive). |
| 6 | **Các bước thực hiện** | 1. Mở /login kèm location.state.from theo fixture.<br>2. Đăng nhập thành công với tài khoản đúng role.<br>3. Kiểm tra URL cuối cùng, history replace=true và nội dung trang đích. |
| 7 | **Dữ liệu để kiểm thử** | role=CHEF; defaultTarget=/chef; location.state.from={'pathname': '//evil.example/phish'} |
| 8 | **Kết quả mong đợi** | Đăng nhập lưu jamesthew_token vào localStorage; bị chặn bởi !pathname.startsWith('//'), không chuyển ra domain ngoài. History dùng replace: true nên bấm Back không quay lại /login. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu LoginPage.jsx L25-47 và safeUrl.js getSafeInternalPath. |

### 71. UI-LOGIN-0071 — Điều hướng sau đăng nhập [CHEF] với returnLocation: from.pathname='///evil.example' (Triple slash) [UI-LOGIN-0071]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 71 |
| 2 | **ID/Mã kiểm thử** | UI-LOGIN-0071 |
| 3 | **Tên kiểm thử** | Điều hướng sau đăng nhập [CHEF] với returnLocation: from.pathname='///evil.example' (Triple slash) [UI-LOGIN-0071] |
| 4 | **Mô tả kiểm thử** | Kiểm tra logic tính target redirect trong LoginPage.jsx dòng 25-47 cho Resident Chef (role='CHEF'). |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite dev/preview build qua API Gateway (:8080) hoặc MSW/axios mock cô lập; localStorage sạch trước mỗi case; cookie HttpOnly refresh token bật withCredentials: true; viewport chuẩn 1280x800 (và 360x800 cho responsive). |
| 6 | **Các bước thực hiện** | 1. Mở /login kèm location.state.from theo fixture.<br>2. Đăng nhập thành công với tài khoản đúng role.<br>3. Kiểm tra URL cuối cùng, history replace=true và nội dung trang đích. |
| 7 | **Dữ liệu để kiểm thử** | role=CHEF; defaultTarget=/chef; location.state.from={'pathname': '///evil.example'} |
| 8 | **Kết quả mong đợi** | Đăng nhập lưu jamesthew_token vào localStorage; bị chặn bởi !pathname.startsWith('//'), an toàn nội bộ. History dùng replace: true nên bấm Back không quay lại /login. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu LoginPage.jsx L25-47 và safeUrl.js getSafeInternalPath. |

### 72. UI-LOGIN-0072 — Điều hướng sau đăng nhập [CHEF] với returnLocation: from.pathname='/\evil.example' (Backslash bypass kiểm toán bảo mật) [UI-LOGIN-0072]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 72 |
| 2 | **ID/Mã kiểm thử** | UI-LOGIN-0072 |
| 3 | **Tên kiểm thử** | Điều hướng sau đăng nhập [CHEF] với returnLocation: from.pathname='/\evil.example' (Backslash bypass kiểm toán bảo mật) [UI-LOGIN-0072] |
| 4 | **Mô tả kiểm thử** | Kiểm tra logic tính target redirect trong LoginPage.jsx dòng 25-47 cho Resident Chef (role='CHEF'). |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite dev/preview build qua API Gateway (:8080) hoặc MSW/axios mock cô lập; localStorage sạch trước mỗi case; cookie HttpOnly refresh token bật withCredentials: true; viewport chuẩn 1280x800 (và 360x800 cho responsive). |
| 6 | **Các bước thực hiện** | 1. Mở /login kèm location.state.from theo fixture.<br>2. Đăng nhập thành công với tài khoản đúng role.<br>3. Kiểm tra URL cuối cùng, history replace=true và nội dung trang đích. |
| 7 | **Dữ liệu để kiểm thử** | role=CHEF; defaultTarget=/chef; location.state.from={'pathname': '/\\evil.example'} |
| 8 | **Kết quả mong đợi** | Đăng nhập lưu jamesthew_token vào localStorage; Kiểm toán Senior QA: LoginPage hiện chỉ kiểm tra startsWith('/') && !startsWith('//'), cần đối chiếu với getSafeInternalPath trong safeUrl.js chặn dấu '\'.. History dùng replace: true nên bấm Back không quay lại /login. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu LoginPage.jsx L25-47 và safeUrl.js getSafeInternalPath. |

### 73. UI-LOGIN-0073 — Điều hướng sau đăng nhập [CHEF] với returnLocation: from.pathname='javascript:alert(1)' [UI-LOGIN-0073]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 73 |
| 2 | **ID/Mã kiểm thử** | UI-LOGIN-0073 |
| 3 | **Tên kiểm thử** | Điều hướng sau đăng nhập [CHEF] với returnLocation: from.pathname='javascript:alert(1)' [UI-LOGIN-0073] |
| 4 | **Mô tả kiểm thử** | Kiểm tra logic tính target redirect trong LoginPage.jsx dòng 25-47 cho Resident Chef (role='CHEF'). |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite dev/preview build qua API Gateway (:8080) hoặc MSW/axios mock cô lập; localStorage sạch trước mỗi case; cookie HttpOnly refresh token bật withCredentials: true; viewport chuẩn 1280x800 (và 360x800 cho responsive). |
| 6 | **Các bước thực hiện** | 1. Mở /login kèm location.state.from theo fixture.<br>2. Đăng nhập thành công với tài khoản đúng role.<br>3. Kiểm tra URL cuối cùng, history replace=true và nội dung trang đích. |
| 7 | **Dữ liệu để kiểm thử** | role=CHEF; defaultTarget=/chef; location.state.from={'pathname': 'javascript:alert(1)'} |
| 8 | **Kết quả mong đợi** | Đăng nhập lưu jamesthew_token vào localStorage; bị chặn (không bắt đầu bằng '/'), chuyển về fallback an toàn. History dùng replace: true nên bấm Back không quay lại /login. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu LoginPage.jsx L25-47 và safeUrl.js getSafeInternalPath. |

### 74. UI-LOGIN-0074 — Điều hướng sau đăng nhập [CHEF] với returnLocation: from.pathname=12345 (sai kiểu không phải string) [UI-LOGIN-0074]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 74 |
| 2 | **ID/Mã kiểm thử** | UI-LOGIN-0074 |
| 3 | **Tên kiểm thử** | Điều hướng sau đăng nhập [CHEF] với returnLocation: from.pathname=12345 (sai kiểu không phải string) [UI-LOGIN-0074] |
| 4 | **Mô tả kiểm thử** | Kiểm tra logic tính target redirect trong LoginPage.jsx dòng 25-47 cho Resident Chef (role='CHEF'). |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite dev/preview build qua API Gateway (:8080) hoặc MSW/axios mock cô lập; localStorage sạch trước mỗi case; cookie HttpOnly refresh token bật withCredentials: true; viewport chuẩn 1280x800 (và 360x800 cho responsive). |
| 6 | **Các bước thực hiện** | 1. Mở /login kèm location.state.from theo fixture.<br>2. Đăng nhập thành công với tài khoản đúng role.<br>3. Kiểm tra URL cuối cùng, history replace=true và nội dung trang đích. |
| 7 | **Dữ liệu để kiểm thử** | role=CHEF; defaultTarget=/chef; location.state.from={'pathname': 12345} |
| 8 | **Kết quả mong đợi** | Đăng nhập lưu jamesthew_token vào localStorage; typeof check chặn an toàn, rơi về '/'. History dùng replace: true nên bấm Back không quay lại /login. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu LoginPage.jsx L25-47 và safeUrl.js getSafeInternalPath. |

### 75. UI-LOGIN-0075 — Điều hướng sau đăng nhập [CHEF] với returnLocation: from=null hoặc {} rỗng [UI-LOGIN-0075]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 75 |
| 2 | **ID/Mã kiểm thử** | UI-LOGIN-0075 |
| 3 | **Tên kiểm thử** | Điều hướng sau đăng nhập [CHEF] với returnLocation: from=null hoặc {} rỗng [UI-LOGIN-0075] |
| 4 | **Mô tả kiểm thử** | Kiểm tra logic tính target redirect trong LoginPage.jsx dòng 25-47 cho Resident Chef (role='CHEF'). |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite dev/preview build qua API Gateway (:8080) hoặc MSW/axios mock cô lập; localStorage sạch trước mỗi case; cookie HttpOnly refresh token bật withCredentials: true; viewport chuẩn 1280x800 (và 360x800 cho responsive). |
| 6 | **Các bước thực hiện** | 1. Mở /login kèm location.state.from theo fixture.<br>2. Đăng nhập thành công với tài khoản đúng role.<br>3. Kiểm tra URL cuối cùng, history replace=true và nội dung trang đích. |
| 7 | **Dữ liệu để kiểm thử** | role=CHEF; defaultTarget=/chef; location.state.from={} |
| 8 | **Kết quả mong đợi** | Đăng nhập lưu jamesthew_token vào localStorage; rơi về fallbackTarget theo role mà không crash. History dùng replace: true nên bấm Back không quay lại /login. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu LoginPage.jsx L25-47 và safeUrl.js getSafeInternalPath. |

### 76. UI-LOGIN-0076 — Điều hướng sau đăng nhập [ADMIN] với returnLocation: không có location.state.from [UI-LOGIN-0076]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 76 |
| 2 | **ID/Mã kiểm thử** | UI-LOGIN-0076 |
| 3 | **Tên kiểm thử** | Điều hướng sau đăng nhập [ADMIN] với returnLocation: không có location.state.from [UI-LOGIN-0076] |
| 4 | **Mô tả kiểm thử** | Kiểm tra logic tính target redirect trong LoginPage.jsx dòng 25-47 cho Quản trị viên (role='ADMIN'). |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite dev/preview build qua API Gateway (:8080) hoặc MSW/axios mock cô lập; localStorage sạch trước mỗi case; cookie HttpOnly refresh token bật withCredentials: true; viewport chuẩn 1280x800 (và 360x800 cho responsive). |
| 6 | **Các bước thực hiện** | 1. Mở /login kèm location.state.from theo fixture.<br>2. Đăng nhập thành công với tài khoản đúng role.<br>3. Kiểm tra URL cuối cùng, history replace=true và nội dung trang đích. |
| 7 | **Dữ liệu để kiểm thử** | role=ADMIN; defaultTarget=/admin; location.state.from=None |
| 8 | **Kết quả mong đợi** | Đăng nhập lưu jamesthew_token vào localStorage; dùng fallbackTarget theo role. History dùng replace: true nên bấm Back không quay lại /login. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu LoginPage.jsx L25-47 và safeUrl.js getSafeInternalPath. |

### 77. UI-LOGIN-0077 — Điều hướng sau đăng nhập [ADMIN] với returnLocation: from.pathname='/' [UI-LOGIN-0077]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 77 |
| 2 | **ID/Mã kiểm thử** | UI-LOGIN-0077 |
| 3 | **Tên kiểm thử** | Điều hướng sau đăng nhập [ADMIN] với returnLocation: from.pathname='/' [UI-LOGIN-0077] |
| 4 | **Mô tả kiểm thử** | Kiểm tra logic tính target redirect trong LoginPage.jsx dòng 25-47 cho Quản trị viên (role='ADMIN'). |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite dev/preview build qua API Gateway (:8080) hoặc MSW/axios mock cô lập; localStorage sạch trước mỗi case; cookie HttpOnly refresh token bật withCredentials: true; viewport chuẩn 1280x800 (và 360x800 cho responsive). |
| 6 | **Các bước thực hiện** | 1. Mở /login kèm location.state.from theo fixture.<br>2. Đăng nhập thành công với tài khoản đúng role.<br>3. Kiểm tra URL cuối cùng, history replace=true và nội dung trang đích. |
| 7 | **Dữ liệu để kiểm thử** | role=ADMIN; defaultTarget=/admin; location.state.from={'pathname': '/'} |
| 8 | **Kết quả mong đợi** | Đăng nhập lưu jamesthew_token vào localStorage; dùng fallbackTarget theo role (vì pathname === '/'). History dùng replace: true nên bấm Back không quay lại /login. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu LoginPage.jsx L25-47 và safeUrl.js getSafeInternalPath. |

### 78. UI-LOGIN-0078 — Điều hướng sau đăng nhập [ADMIN] với returnLocation: from.pathname='/profile' [UI-LOGIN-0078]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 78 |
| 2 | **ID/Mã kiểm thử** | UI-LOGIN-0078 |
| 3 | **Tên kiểm thử** | Điều hướng sau đăng nhập [ADMIN] với returnLocation: from.pathname='/profile' [UI-LOGIN-0078] |
| 4 | **Mô tả kiểm thử** | Kiểm tra logic tính target redirect trong LoginPage.jsx dòng 25-47 cho Quản trị viên (role='ADMIN'). |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite dev/preview build qua API Gateway (:8080) hoặc MSW/axios mock cô lập; localStorage sạch trước mỗi case; cookie HttpOnly refresh token bật withCredentials: true; viewport chuẩn 1280x800 (và 360x800 cho responsive). |
| 6 | **Các bước thực hiện** | 1. Mở /login kèm location.state.from theo fixture.<br>2. Đăng nhập thành công với tài khoản đúng role.<br>3. Kiểm tra URL cuối cùng, history replace=true và nội dung trang đích. |
| 7 | **Dữ liệu để kiểm thử** | role=ADMIN; defaultTarget=/admin; location.state.from={'pathname': '/profile'} |
| 8 | **Kết quả mong đợi** | Đăng nhập lưu jamesthew_token vào localStorage; điều hướng về /profile (trừ khi role redirect guard can thiệp). History dùng replace: true nên bấm Back không quay lại /login. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu LoginPage.jsx L25-47 và safeUrl.js getSafeInternalPath. |

### 79. UI-LOGIN-0079 — Điều hướng sau đăng nhập [ADMIN] với returnLocation: from.pathname='/recipes/501' [UI-LOGIN-0079]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 79 |
| 2 | **ID/Mã kiểm thử** | UI-LOGIN-0079 |
| 3 | **Tên kiểm thử** | Điều hướng sau đăng nhập [ADMIN] với returnLocation: from.pathname='/recipes/501' [UI-LOGIN-0079] |
| 4 | **Mô tả kiểm thử** | Kiểm tra logic tính target redirect trong LoginPage.jsx dòng 25-47 cho Quản trị viên (role='ADMIN'). |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite dev/preview build qua API Gateway (:8080) hoặc MSW/axios mock cô lập; localStorage sạch trước mỗi case; cookie HttpOnly refresh token bật withCredentials: true; viewport chuẩn 1280x800 (và 360x800 cho responsive). |
| 6 | **Các bước thực hiện** | 1. Mở /login kèm location.state.from theo fixture.<br>2. Đăng nhập thành công với tài khoản đúng role.<br>3. Kiểm tra URL cuối cùng, history replace=true và nội dung trang đích. |
| 7 | **Dữ liệu để kiểm thử** | role=ADMIN; defaultTarget=/admin; location.state.from={'pathname': '/recipes/501'} |
| 8 | **Kết quả mong đợi** | Đăng nhập lưu jamesthew_token vào localStorage; điều hướng về /recipes/501. History dùng replace: true nên bấm Back không quay lại /login. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu LoginPage.jsx L25-47 và safeUrl.js getSafeInternalPath. |

### 80. UI-LOGIN-0080 — Điều hướng sau đăng nhập [ADMIN] với returnLocation: from.pathname='/recipes/502' kèm search & hash [UI-LOGIN-0080]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 80 |
| 2 | **ID/Mã kiểm thử** | UI-LOGIN-0080 |
| 3 | **Tên kiểm thử** | Điều hướng sau đăng nhập [ADMIN] với returnLocation: from.pathname='/recipes/502' kèm search & hash [UI-LOGIN-0080] |
| 4 | **Mô tả kiểm thử** | Kiểm tra logic tính target redirect trong LoginPage.jsx dòng 25-47 cho Quản trị viên (role='ADMIN'). |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite dev/preview build qua API Gateway (:8080) hoặc MSW/axios mock cô lập; localStorage sạch trước mỗi case; cookie HttpOnly refresh token bật withCredentials: true; viewport chuẩn 1280x800 (và 360x800 cho responsive). |
| 6 | **Các bước thực hiện** | 1. Mở /login kèm location.state.from theo fixture.<br>2. Đăng nhập thành công với tài khoản đúng role.<br>3. Kiểm tra URL cuối cùng, history replace=true và nội dung trang đích. |
| 7 | **Dữ liệu để kiểm thử** | role=ADMIN; defaultTarget=/admin; location.state.from={'pathname': '/recipes/502', 'search': '?tab=steps', 'hash': '#ingredients'} |
| 8 | **Kết quả mong đợi** | Đăng nhập lưu jamesthew_token vào localStorage; giữ nguyên '/recipes/502?tab=steps#ingredients'. History dùng replace: true nên bấm Back không quay lại /login. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu LoginPage.jsx L25-47 và safeUrl.js getSafeInternalPath. |

### 81. UI-LOGIN-0081 — Điều hướng sau đăng nhập [ADMIN] với returnLocation: from.pathname='/my-recipes' [UI-LOGIN-0081]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 81 |
| 2 | **ID/Mã kiểm thử** | UI-LOGIN-0081 |
| 3 | **Tên kiểm thử** | Điều hướng sau đăng nhập [ADMIN] với returnLocation: from.pathname='/my-recipes' [UI-LOGIN-0081] |
| 4 | **Mô tả kiểm thử** | Kiểm tra logic tính target redirect trong LoginPage.jsx dòng 25-47 cho Quản trị viên (role='ADMIN'). |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite dev/preview build qua API Gateway (:8080) hoặc MSW/axios mock cô lập; localStorage sạch trước mỗi case; cookie HttpOnly refresh token bật withCredentials: true; viewport chuẩn 1280x800 (và 360x800 cho responsive). |
| 6 | **Các bước thực hiện** | 1. Mở /login kèm location.state.from theo fixture.<br>2. Đăng nhập thành công với tài khoản đúng role.<br>3. Kiểm tra URL cuối cùng, history replace=true và nội dung trang đích. |
| 7 | **Dữ liệu để kiểm thử** | role=ADMIN; defaultTarget=/admin; location.state.from={'pathname': '/my-recipes'} |
| 8 | **Kết quả mong đợi** | Đăng nhập lưu jamesthew_token vào localStorage; điều hướng về /my-recipes. History dùng replace: true nên bấm Back không quay lại /login. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu LoginPage.jsx L25-47 và safeUrl.js getSafeInternalPath. |

### 82. UI-LOGIN-0082 — Điều hướng sau đăng nhập [ADMIN] với returnLocation: from.pathname='/contests/3001' [UI-LOGIN-0082]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 82 |
| 2 | **ID/Mã kiểm thử** | UI-LOGIN-0082 |
| 3 | **Tên kiểm thử** | Điều hướng sau đăng nhập [ADMIN] với returnLocation: from.pathname='/contests/3001' [UI-LOGIN-0082] |
| 4 | **Mô tả kiểm thử** | Kiểm tra logic tính target redirect trong LoginPage.jsx dòng 25-47 cho Quản trị viên (role='ADMIN'). |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite dev/preview build qua API Gateway (:8080) hoặc MSW/axios mock cô lập; localStorage sạch trước mỗi case; cookie HttpOnly refresh token bật withCredentials: true; viewport chuẩn 1280x800 (và 360x800 cho responsive). |
| 6 | **Các bước thực hiện** | 1. Mở /login kèm location.state.from theo fixture.<br>2. Đăng nhập thành công với tài khoản đúng role.<br>3. Kiểm tra URL cuối cùng, history replace=true và nội dung trang đích. |
| 7 | **Dữ liệu để kiểm thử** | role=ADMIN; defaultTarget=/admin; location.state.from={'pathname': '/contests/3001'} |
| 8 | **Kết quả mong đợi** | Đăng nhập lưu jamesthew_token vào localStorage; điều hướng về /contests/3001. History dùng replace: true nên bấm Back không quay lại /login. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu LoginPage.jsx L25-47 và safeUrl.js getSafeInternalPath. |

### 83. UI-LOGIN-0083 — Điều hướng sau đăng nhập [ADMIN] với returnLocation: from.pathname='/admin' kèm ?tab=contests [UI-LOGIN-0083]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 83 |
| 2 | **ID/Mã kiểm thử** | UI-LOGIN-0083 |
| 3 | **Tên kiểm thử** | Điều hướng sau đăng nhập [ADMIN] với returnLocation: from.pathname='/admin' kèm ?tab=contests [UI-LOGIN-0083] |
| 4 | **Mô tả kiểm thử** | Kiểm tra logic tính target redirect trong LoginPage.jsx dòng 25-47 cho Quản trị viên (role='ADMIN'). |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite dev/preview build qua API Gateway (:8080) hoặc MSW/axios mock cô lập; localStorage sạch trước mỗi case; cookie HttpOnly refresh token bật withCredentials: true; viewport chuẩn 1280x800 (và 360x800 cho responsive). |
| 6 | **Các bước thực hiện** | 1. Mở /login kèm location.state.from theo fixture.<br>2. Đăng nhập thành công với tài khoản đúng role.<br>3. Kiểm tra URL cuối cùng, history replace=true và nội dung trang đích. |
| 7 | **Dữ liệu để kiểm thử** | role=ADMIN; defaultTarget=/admin; location.state.from={'pathname': '/admin', 'search': '?tab=contests'} |
| 8 | **Kết quả mong đợi** | Đăng nhập lưu jamesthew_token vào localStorage; ADMIN vào đúng /admin?tab=contests; role khác bị ProtectedRoute chặn hiển thị ForbiddenPage. History dùng replace: true nên bấm Back không quay lại /login. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu LoginPage.jsx L25-47 và safeUrl.js getSafeInternalPath. |

### 84. UI-LOGIN-0084 — Điều hướng sau đăng nhập [ADMIN] với returnLocation: from.pathname='https://evil.example/phish' (Open Redirect URL tuyệt đối) [UI-LOGIN-0084]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 84 |
| 2 | **ID/Mã kiểm thử** | UI-LOGIN-0084 |
| 3 | **Tên kiểm thử** | Điều hướng sau đăng nhập [ADMIN] với returnLocation: from.pathname='https://evil.example/phish' (Open Redirect URL tuyệt đối) [UI-LOGIN-0084] |
| 4 | **Mô tả kiểm thử** | Kiểm tra logic tính target redirect trong LoginPage.jsx dòng 25-47 cho Quản trị viên (role='ADMIN'). |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite dev/preview build qua API Gateway (:8080) hoặc MSW/axios mock cô lập; localStorage sạch trước mỗi case; cookie HttpOnly refresh token bật withCredentials: true; viewport chuẩn 1280x800 (và 360x800 cho responsive). |
| 6 | **Các bước thực hiện** | 1. Mở /login kèm location.state.from theo fixture.<br>2. Đăng nhập thành công với tài khoản đúng role.<br>3. Kiểm tra URL cuối cùng, history replace=true và nội dung trang đích. |
| 7 | **Dữ liệu để kiểm thử** | role=ADMIN; defaultTarget=/admin; location.state.from={'pathname': 'https://evil.example/phish'} |
| 8 | **Kết quả mong đợi** | Đăng nhập lưu jamesthew_token vào localStorage; bị chặn (không bắt đầu bằng '/'), rơi về '/' hoặc fallbackTarget. History dùng replace: true nên bấm Back không quay lại /login. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu LoginPage.jsx L25-47 và safeUrl.js getSafeInternalPath. |

### 85. UI-LOGIN-0085 — Điều hướng sau đăng nhập [ADMIN] với returnLocation: from.pathname='//evil.example/phish' (Protocol-relative Open Redirect) [UI-LOGIN-0085]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 85 |
| 2 | **ID/Mã kiểm thử** | UI-LOGIN-0085 |
| 3 | **Tên kiểm thử** | Điều hướng sau đăng nhập [ADMIN] với returnLocation: from.pathname='//evil.example/phish' (Protocol-relative Open Redirect) [UI-LOGIN-0085] |
| 4 | **Mô tả kiểm thử** | Kiểm tra logic tính target redirect trong LoginPage.jsx dòng 25-47 cho Quản trị viên (role='ADMIN'). |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite dev/preview build qua API Gateway (:8080) hoặc MSW/axios mock cô lập; localStorage sạch trước mỗi case; cookie HttpOnly refresh token bật withCredentials: true; viewport chuẩn 1280x800 (và 360x800 cho responsive). |
| 6 | **Các bước thực hiện** | 1. Mở /login kèm location.state.from theo fixture.<br>2. Đăng nhập thành công với tài khoản đúng role.<br>3. Kiểm tra URL cuối cùng, history replace=true và nội dung trang đích. |
| 7 | **Dữ liệu để kiểm thử** | role=ADMIN; defaultTarget=/admin; location.state.from={'pathname': '//evil.example/phish'} |
| 8 | **Kết quả mong đợi** | Đăng nhập lưu jamesthew_token vào localStorage; bị chặn bởi !pathname.startsWith('//'), không chuyển ra domain ngoài. History dùng replace: true nên bấm Back không quay lại /login. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu LoginPage.jsx L25-47 và safeUrl.js getSafeInternalPath. |

### 86. UI-LOGIN-0086 — Điều hướng sau đăng nhập [ADMIN] với returnLocation: from.pathname='///evil.example' (Triple slash) [UI-LOGIN-0086]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 86 |
| 2 | **ID/Mã kiểm thử** | UI-LOGIN-0086 |
| 3 | **Tên kiểm thử** | Điều hướng sau đăng nhập [ADMIN] với returnLocation: from.pathname='///evil.example' (Triple slash) [UI-LOGIN-0086] |
| 4 | **Mô tả kiểm thử** | Kiểm tra logic tính target redirect trong LoginPage.jsx dòng 25-47 cho Quản trị viên (role='ADMIN'). |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite dev/preview build qua API Gateway (:8080) hoặc MSW/axios mock cô lập; localStorage sạch trước mỗi case; cookie HttpOnly refresh token bật withCredentials: true; viewport chuẩn 1280x800 (và 360x800 cho responsive). |
| 6 | **Các bước thực hiện** | 1. Mở /login kèm location.state.from theo fixture.<br>2. Đăng nhập thành công với tài khoản đúng role.<br>3. Kiểm tra URL cuối cùng, history replace=true và nội dung trang đích. |
| 7 | **Dữ liệu để kiểm thử** | role=ADMIN; defaultTarget=/admin; location.state.from={'pathname': '///evil.example'} |
| 8 | **Kết quả mong đợi** | Đăng nhập lưu jamesthew_token vào localStorage; bị chặn bởi !pathname.startsWith('//'), an toàn nội bộ. History dùng replace: true nên bấm Back không quay lại /login. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu LoginPage.jsx L25-47 và safeUrl.js getSafeInternalPath. |

### 87. UI-LOGIN-0087 — Điều hướng sau đăng nhập [ADMIN] với returnLocation: from.pathname='/\evil.example' (Backslash bypass kiểm toán bảo mật) [UI-LOGIN-0087]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 87 |
| 2 | **ID/Mã kiểm thử** | UI-LOGIN-0087 |
| 3 | **Tên kiểm thử** | Điều hướng sau đăng nhập [ADMIN] với returnLocation: from.pathname='/\evil.example' (Backslash bypass kiểm toán bảo mật) [UI-LOGIN-0087] |
| 4 | **Mô tả kiểm thử** | Kiểm tra logic tính target redirect trong LoginPage.jsx dòng 25-47 cho Quản trị viên (role='ADMIN'). |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite dev/preview build qua API Gateway (:8080) hoặc MSW/axios mock cô lập; localStorage sạch trước mỗi case; cookie HttpOnly refresh token bật withCredentials: true; viewport chuẩn 1280x800 (và 360x800 cho responsive). |
| 6 | **Các bước thực hiện** | 1. Mở /login kèm location.state.from theo fixture.<br>2. Đăng nhập thành công với tài khoản đúng role.<br>3. Kiểm tra URL cuối cùng, history replace=true và nội dung trang đích. |
| 7 | **Dữ liệu để kiểm thử** | role=ADMIN; defaultTarget=/admin; location.state.from={'pathname': '/\\evil.example'} |
| 8 | **Kết quả mong đợi** | Đăng nhập lưu jamesthew_token vào localStorage; Kiểm toán Senior QA: LoginPage hiện chỉ kiểm tra startsWith('/') && !startsWith('//'), cần đối chiếu với getSafeInternalPath trong safeUrl.js chặn dấu '\'.. History dùng replace: true nên bấm Back không quay lại /login. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu LoginPage.jsx L25-47 và safeUrl.js getSafeInternalPath. |

### 88. UI-LOGIN-0088 — Điều hướng sau đăng nhập [ADMIN] với returnLocation: from.pathname='javascript:alert(1)' [UI-LOGIN-0088]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 88 |
| 2 | **ID/Mã kiểm thử** | UI-LOGIN-0088 |
| 3 | **Tên kiểm thử** | Điều hướng sau đăng nhập [ADMIN] với returnLocation: from.pathname='javascript:alert(1)' [UI-LOGIN-0088] |
| 4 | **Mô tả kiểm thử** | Kiểm tra logic tính target redirect trong LoginPage.jsx dòng 25-47 cho Quản trị viên (role='ADMIN'). |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite dev/preview build qua API Gateway (:8080) hoặc MSW/axios mock cô lập; localStorage sạch trước mỗi case; cookie HttpOnly refresh token bật withCredentials: true; viewport chuẩn 1280x800 (và 360x800 cho responsive). |
| 6 | **Các bước thực hiện** | 1. Mở /login kèm location.state.from theo fixture.<br>2. Đăng nhập thành công với tài khoản đúng role.<br>3. Kiểm tra URL cuối cùng, history replace=true và nội dung trang đích. |
| 7 | **Dữ liệu để kiểm thử** | role=ADMIN; defaultTarget=/admin; location.state.from={'pathname': 'javascript:alert(1)'} |
| 8 | **Kết quả mong đợi** | Đăng nhập lưu jamesthew_token vào localStorage; bị chặn (không bắt đầu bằng '/'), chuyển về fallback an toàn. History dùng replace: true nên bấm Back không quay lại /login. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu LoginPage.jsx L25-47 và safeUrl.js getSafeInternalPath. |

### 89. UI-LOGIN-0089 — Điều hướng sau đăng nhập [ADMIN] với returnLocation: from.pathname=12345 (sai kiểu không phải string) [UI-LOGIN-0089]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 89 |
| 2 | **ID/Mã kiểm thử** | UI-LOGIN-0089 |
| 3 | **Tên kiểm thử** | Điều hướng sau đăng nhập [ADMIN] với returnLocation: from.pathname=12345 (sai kiểu không phải string) [UI-LOGIN-0089] |
| 4 | **Mô tả kiểm thử** | Kiểm tra logic tính target redirect trong LoginPage.jsx dòng 25-47 cho Quản trị viên (role='ADMIN'). |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite dev/preview build qua API Gateway (:8080) hoặc MSW/axios mock cô lập; localStorage sạch trước mỗi case; cookie HttpOnly refresh token bật withCredentials: true; viewport chuẩn 1280x800 (và 360x800 cho responsive). |
| 6 | **Các bước thực hiện** | 1. Mở /login kèm location.state.from theo fixture.<br>2. Đăng nhập thành công với tài khoản đúng role.<br>3. Kiểm tra URL cuối cùng, history replace=true và nội dung trang đích. |
| 7 | **Dữ liệu để kiểm thử** | role=ADMIN; defaultTarget=/admin; location.state.from={'pathname': 12345} |
| 8 | **Kết quả mong đợi** | Đăng nhập lưu jamesthew_token vào localStorage; typeof check chặn an toàn, rơi về '/'. History dùng replace: true nên bấm Back không quay lại /login. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu LoginPage.jsx L25-47 và safeUrl.js getSafeInternalPath. |

### 90. UI-LOGIN-0090 — Điều hướng sau đăng nhập [ADMIN] với returnLocation: from=null hoặc {} rỗng [UI-LOGIN-0090]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 90 |
| 2 | **ID/Mã kiểm thử** | UI-LOGIN-0090 |
| 3 | **Tên kiểm thử** | Điều hướng sau đăng nhập [ADMIN] với returnLocation: from=null hoặc {} rỗng [UI-LOGIN-0090] |
| 4 | **Mô tả kiểm thử** | Kiểm tra logic tính target redirect trong LoginPage.jsx dòng 25-47 cho Quản trị viên (role='ADMIN'). |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite dev/preview build qua API Gateway (:8080) hoặc MSW/axios mock cô lập; localStorage sạch trước mỗi case; cookie HttpOnly refresh token bật withCredentials: true; viewport chuẩn 1280x800 (và 360x800 cho responsive). |
| 6 | **Các bước thực hiện** | 1. Mở /login kèm location.state.from theo fixture.<br>2. Đăng nhập thành công với tài khoản đúng role.<br>3. Kiểm tra URL cuối cùng, history replace=true và nội dung trang đích. |
| 7 | **Dữ liệu để kiểm thử** | role=ADMIN; defaultTarget=/admin; location.state.from={} |
| 8 | **Kết quả mong đợi** | Đăng nhập lưu jamesthew_token vào localStorage; rơi về fallbackTarget theo role mà không crash. History dùng replace: true nên bấm Back không quay lại /login. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu LoginPage.jsx L25-47 và safeUrl.js getSafeInternalPath. |

### 91. UI-LOGIN-0091 — ADMIN đã đăng nhập truy cập trực tiếp /login [UI-LOGIN-0091]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 91 |
| 2 | **ID/Mã kiểm thử** | UI-LOGIN-0091 |
| 3 | **Tên kiểm thử** | ADMIN đã đăng nhập truy cập trực tiếp /login [UI-LOGIN-0091] |
| 4 | **Mô tả kiểm thử** | Kiểm tra tương tác giữa useEffect auto-redirect và trạng thái AuthContext trên LoginPage.jsx. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite dev/preview build qua API Gateway (:8080) hoặc MSW/axios mock cô lập; localStorage sạch trước mỗi case; cookie HttpOnly refresh token bật withCredentials: true; viewport chuẩn 1280x800 (và 360x800 cho responsive). |
| 6 | **Các bước thực hiện** | 1. Thiết lập session đã đăng nhập (hoặc vừa submit login).<br>2. Quan sát URL đích và số lần gọi navigate. |
| 7 | **Dữ liệu để kiểm thử** | role=ADMIN; expectedDest=/admin |
| 8 | **Kết quả mong đợi** | useEffect L17-23 tự động navigate('/admin', { replace: true }). |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Phát hiện kiểm toán mã nguồn LoginPage.jsx L17-23. |

### 92. UI-LOGIN-0092 — CHEF đã đăng nhập truy cập trực tiếp /login [UI-LOGIN-0092]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 92 |
| 2 | **ID/Mã kiểm thử** | UI-LOGIN-0092 |
| 3 | **Tên kiểm thử** | CHEF đã đăng nhập truy cập trực tiếp /login [UI-LOGIN-0092] |
| 4 | **Mô tả kiểm thử** | Kiểm tra tương tác giữa useEffect auto-redirect và trạng thái AuthContext trên LoginPage.jsx. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite dev/preview build qua API Gateway (:8080) hoặc MSW/axios mock cô lập; localStorage sạch trước mỗi case; cookie HttpOnly refresh token bật withCredentials: true; viewport chuẩn 1280x800 (và 360x800 cho responsive). |
| 6 | **Các bước thực hiện** | 1. Thiết lập session đã đăng nhập (hoặc vừa submit login).<br>2. Quan sát URL đích và số lần gọi navigate. |
| 7 | **Dữ liệu để kiểm thử** | role=CHEF; expectedDest=/chef |
| 8 | **Kết quả mong đợi** | useEffect L17-23 tự động navigate('/chef', { replace: true }). |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Phát hiện kiểm toán mã nguồn LoginPage.jsx L17-23. |

### 93. UI-LOGIN-0093 — Kiểm toán: MEMBER đã đăng nhập truy cập trực tiếp /login [UI-LOGIN-0093]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 93 |
| 2 | **ID/Mã kiểm thử** | UI-LOGIN-0093 |
| 3 | **Tên kiểm thử** | Kiểm toán: MEMBER đã đăng nhập truy cập trực tiếp /login [UI-LOGIN-0093] |
| 4 | **Mô tả kiểm thử** | Kiểm tra tương tác giữa useEffect auto-redirect và trạng thái AuthContext trên LoginPage.jsx. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite dev/preview build qua API Gateway (:8080) hoặc MSW/axios mock cô lập; localStorage sạch trước mỗi case; cookie HttpOnly refresh token bật withCredentials: true; viewport chuẩn 1280x800 (và 360x800 cho responsive). |
| 6 | **Các bước thực hiện** | 1. Thiết lập session đã đăng nhập (hoặc vừa submit login).<br>2. Quan sát URL đích và số lần gọi navigate. |
| 7 | **Dữ liệu để kiểm thử** | role=MEMBER; expectedDest=/login (hiện tại) |
| 8 | **Kết quả mong đợi** | Kiểm toán Senior QA: LoginPage L17-23 chỉ auto-redirect ADMIN/CHEF, chưa redirect MEMBER đã xác thực về '/' hoặc '/profile'. Ghi nhận hành vi thực tế. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Phát hiện kiểm toán mã nguồn LoginPage.jsx L17-23. |

### 94. UI-LOGIN-0094 — ADMIN đăng nhập xong với returnUrl='/recipes/501' — kiểm tra race condition giữa handleSubmit và useEffect [UI-LOGIN-0094]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 94 |
| 2 | **ID/Mã kiểm thử** | UI-LOGIN-0094 |
| 3 | **Tên kiểm thử** | ADMIN đăng nhập xong với returnUrl='/recipes/501' — kiểm tra race condition giữa handleSubmit và useEffect [UI-LOGIN-0094] |
| 4 | **Mô tả kiểm thử** | Kiểm tra tương tác giữa useEffect auto-redirect và trạng thái AuthContext trên LoginPage.jsx. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite dev/preview build qua API Gateway (:8080) hoặc MSW/axios mock cô lập; localStorage sạch trước mỗi case; cookie HttpOnly refresh token bật withCredentials: true; viewport chuẩn 1280x800 (và 360x800 cho responsive). |
| 6 | **Các bước thực hiện** | 1. Thiết lập session đã đăng nhập (hoặc vừa submit login).<br>2. Quan sát URL đích và số lần gọi navigate. |
| 7 | **Dữ liệu để kiểm thử** | role=ADMIN; expectedDest=/admin hoặc /recipes/501 |
| 8 | **Kết quả mong đợi** | Kiểm toán Senior QA: useEffect L18 chạy ngay khi isAuthenticated && isAdmin đổi sang true, có thể ghi đè target '/recipes/501' thành '/admin'! |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Phát hiện kiểm toán mã nguồn LoginPage.jsx L17-23. |

### 95. UI-LOGIN-0095 — CHEF đăng nhập xong với returnUrl='/recipes/501' — kiểm tra race condition useEffect [UI-LOGIN-0095]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 95 |
| 2 | **ID/Mã kiểm thử** | UI-LOGIN-0095 |
| 3 | **Tên kiểm thử** | CHEF đăng nhập xong với returnUrl='/recipes/501' — kiểm tra race condition useEffect [UI-LOGIN-0095] |
| 4 | **Mô tả kiểm thử** | Kiểm tra tương tác giữa useEffect auto-redirect và trạng thái AuthContext trên LoginPage.jsx. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite dev/preview build qua API Gateway (:8080) hoặc MSW/axios mock cô lập; localStorage sạch trước mỗi case; cookie HttpOnly refresh token bật withCredentials: true; viewport chuẩn 1280x800 (và 360x800 cho responsive). |
| 6 | **Các bước thực hiện** | 1. Thiết lập session đã đăng nhập (hoặc vừa submit login).<br>2. Quan sát URL đích và số lần gọi navigate. |
| 7 | **Dữ liệu để kiểm thử** | role=CHEF; expectedDest=/chef hoặc /recipes/501 |
| 8 | **Kết quả mong đợi** | Kiểm toán Senior QA: useEffect L20 có thể ép điều hướng về '/chef' thay vì returnUrl '/recipes/501'. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Phát hiện kiểm toán mã nguồn LoginPage.jsx L17-23. |

### 96. UI-LOGIN-0096 — ProtectedRoute [/profile] với actor: Guest chưa đăng nhập [UI-LOGIN-0096]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 96 |
| 2 | **ID/Mã kiểm thử** | UI-LOGIN-0096 |
| 3 | **Tên kiểm thử** | ProtectedRoute [/profile] với actor: Guest chưa đăng nhập [UI-LOGIN-0096] |
| 4 | **Mô tả kiểm thử** | Xác minh phân quyền route '/profile' (requiredRole=bất kỳ user đăng nhập) trong App.jsx và ProtectedRoute.jsx. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite dev/preview build qua API Gateway (:8080) hoặc MSW/axios mock cô lập; localStorage sạch trước mỗi case; cookie HttpOnly refresh token bật withCredentials: true; viewport chuẩn 1280x800 (và 360x800 cho responsive). |
| 6 | **Các bước thực hiện** | 1. Khởi tạo trạng thái AuthContext cho 'Guest chưa đăng nhập'.<br>2. Điều hướng tới '/profile'.<br>3. Kiểm tra component hiển thị, URL và location.state.from. |
| 7 | **Dữ liệu để kiểm thử** | route='/profile'; requiredRole='bất kỳ user đăng nhập'; actor='Guest chưa đăng nhập' |
| 8 | **Kết quả mong đợi** | Redirect sang /login (replace=true) và truyền state.from='/profile' để quay lại sau khi đăng nhập. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu LoginPage.jsx, AuthContext.jsx, ProtectedRoute.jsx, api.js. |

### 97. UI-LOGIN-0097 — ProtectedRoute [/profile] với actor: AuthContext đang loading=true [UI-LOGIN-0097]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 97 |
| 2 | **ID/Mã kiểm thử** | UI-LOGIN-0097 |
| 3 | **Tên kiểm thử** | ProtectedRoute [/profile] với actor: AuthContext đang loading=true [UI-LOGIN-0097] |
| 4 | **Mô tả kiểm thử** | Xác minh phân quyền route '/profile' (requiredRole=bất kỳ user đăng nhập) trong App.jsx và ProtectedRoute.jsx. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite dev/preview build qua API Gateway (:8080) hoặc MSW/axios mock cô lập; localStorage sạch trước mỗi case; cookie HttpOnly refresh token bật withCredentials: true; viewport chuẩn 1280x800 (và 360x800 cho responsive). |
| 6 | **Các bước thực hiện** | 1. Khởi tạo trạng thái AuthContext cho 'AuthContext đang loading=true'.<br>2. Điều hướng tới '/profile'.<br>3. Kiểm tra component hiển thị, URL và location.state.from. |
| 7 | **Dữ liệu để kiểm thử** | route='/profile'; requiredRole='bất kỳ user đăng nhập'; actor='AuthContext đang loading=true' |
| 8 | **Kết quả mong đợi** | ProtectedRoute hiển thị spinner-border với role='status' và visually-hidden 'Loading...'; KHÔNG redirect sớm sang /login. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu LoginPage.jsx, AuthContext.jsx, ProtectedRoute.jsx, api.js. |

### 98. UI-LOGIN-0098 — ProtectedRoute [/profile] với actor: MEMBER đã đăng nhập [UI-LOGIN-0098]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 98 |
| 2 | **ID/Mã kiểm thử** | UI-LOGIN-0098 |
| 3 | **Tên kiểm thử** | ProtectedRoute [/profile] với actor: MEMBER đã đăng nhập [UI-LOGIN-0098] |
| 4 | **Mô tả kiểm thử** | Xác minh phân quyền route '/profile' (requiredRole=bất kỳ user đăng nhập) trong App.jsx và ProtectedRoute.jsx. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite dev/preview build qua API Gateway (:8080) hoặc MSW/axios mock cô lập; localStorage sạch trước mỗi case; cookie HttpOnly refresh token bật withCredentials: true; viewport chuẩn 1280x800 (và 360x800 cho responsive). |
| 6 | **Các bước thực hiện** | 1. Khởi tạo trạng thái AuthContext cho 'MEMBER đã đăng nhập'.<br>2. Điều hướng tới '/profile'.<br>3. Kiểm tra component hiển thị, URL và location.state.from. |
| 7 | **Dữ liệu để kiểm thử** | route='/profile'; requiredRole='bất kỳ user đăng nhập'; actor='MEMBER đã đăng nhập' |
| 8 | **Kết quả mong đợi** | Cho phép truy cập /profile và render component đích bình thường. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu LoginPage.jsx, AuthContext.jsx, ProtectedRoute.jsx, api.js. |

### 99. UI-LOGIN-0099 — ProtectedRoute [/profile] với actor: CHEF đã đăng nhập [UI-LOGIN-0099]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 99 |
| 2 | **ID/Mã kiểm thử** | UI-LOGIN-0099 |
| 3 | **Tên kiểm thử** | ProtectedRoute [/profile] với actor: CHEF đã đăng nhập [UI-LOGIN-0099] |
| 4 | **Mô tả kiểm thử** | Xác minh phân quyền route '/profile' (requiredRole=bất kỳ user đăng nhập) trong App.jsx và ProtectedRoute.jsx. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite dev/preview build qua API Gateway (:8080) hoặc MSW/axios mock cô lập; localStorage sạch trước mỗi case; cookie HttpOnly refresh token bật withCredentials: true; viewport chuẩn 1280x800 (và 360x800 cho responsive). |
| 6 | **Các bước thực hiện** | 1. Khởi tạo trạng thái AuthContext cho 'CHEF đã đăng nhập'.<br>2. Điều hướng tới '/profile'.<br>3. Kiểm tra component hiển thị, URL và location.state.from. |
| 7 | **Dữ liệu để kiểm thử** | route='/profile'; requiredRole='bất kỳ user đăng nhập'; actor='CHEF đã đăng nhập' |
| 8 | **Kết quả mong đợi** | Cho phép truy cập /profile và render component đích bình thường. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu LoginPage.jsx, AuthContext.jsx, ProtectedRoute.jsx, api.js. |

### 100. UI-LOGIN-0100 — ProtectedRoute [/profile] với actor: ADMIN đã đăng nhập [UI-LOGIN-0100]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 100 |
| 2 | **ID/Mã kiểm thử** | UI-LOGIN-0100 |
| 3 | **Tên kiểm thử** | ProtectedRoute [/profile] với actor: ADMIN đã đăng nhập [UI-LOGIN-0100] |
| 4 | **Mô tả kiểm thử** | Xác minh phân quyền route '/profile' (requiredRole=bất kỳ user đăng nhập) trong App.jsx và ProtectedRoute.jsx. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite dev/preview build qua API Gateway (:8080) hoặc MSW/axios mock cô lập; localStorage sạch trước mỗi case; cookie HttpOnly refresh token bật withCredentials: true; viewport chuẩn 1280x800 (và 360x800 cho responsive). |
| 6 | **Các bước thực hiện** | 1. Khởi tạo trạng thái AuthContext cho 'ADMIN đã đăng nhập'.<br>2. Điều hướng tới '/profile'.<br>3. Kiểm tra component hiển thị, URL và location.state.from. |
| 7 | **Dữ liệu để kiểm thử** | route='/profile'; requiredRole='bất kỳ user đăng nhập'; actor='ADMIN đã đăng nhập' |
| 8 | **Kết quả mong đợi** | Cho phép truy cập /profile và render component đích bình thường. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu LoginPage.jsx, AuthContext.jsx, ProtectedRoute.jsx, api.js. |

### 101. UI-LOGIN-0101 — ProtectedRoute [/my-recipes] với actor: Guest chưa đăng nhập [UI-LOGIN-0101]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 101 |
| 2 | **ID/Mã kiểm thử** | UI-LOGIN-0101 |
| 3 | **Tên kiểm thử** | ProtectedRoute [/my-recipes] với actor: Guest chưa đăng nhập [UI-LOGIN-0101] |
| 4 | **Mô tả kiểm thử** | Xác minh phân quyền route '/my-recipes' (requiredRole=MEMBER,CHEF,ADMIN) trong App.jsx và ProtectedRoute.jsx. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite dev/preview build qua API Gateway (:8080) hoặc MSW/axios mock cô lập; localStorage sạch trước mỗi case; cookie HttpOnly refresh token bật withCredentials: true; viewport chuẩn 1280x800 (và 360x800 cho responsive). |
| 6 | **Các bước thực hiện** | 1. Khởi tạo trạng thái AuthContext cho 'Guest chưa đăng nhập'.<br>2. Điều hướng tới '/my-recipes'.<br>3. Kiểm tra component hiển thị, URL và location.state.from. |
| 7 | **Dữ liệu để kiểm thử** | route='/my-recipes'; requiredRole='MEMBER,CHEF,ADMIN'; actor='Guest chưa đăng nhập' |
| 8 | **Kết quả mong đợi** | Redirect sang /login (replace=true) và truyền state.from='/my-recipes' để quay lại sau khi đăng nhập. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu LoginPage.jsx, AuthContext.jsx, ProtectedRoute.jsx, api.js. |

### 102. UI-LOGIN-0102 — ProtectedRoute [/my-recipes] với actor: AuthContext đang loading=true [UI-LOGIN-0102]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 102 |
| 2 | **ID/Mã kiểm thử** | UI-LOGIN-0102 |
| 3 | **Tên kiểm thử** | ProtectedRoute [/my-recipes] với actor: AuthContext đang loading=true [UI-LOGIN-0102] |
| 4 | **Mô tả kiểm thử** | Xác minh phân quyền route '/my-recipes' (requiredRole=MEMBER,CHEF,ADMIN) trong App.jsx và ProtectedRoute.jsx. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite dev/preview build qua API Gateway (:8080) hoặc MSW/axios mock cô lập; localStorage sạch trước mỗi case; cookie HttpOnly refresh token bật withCredentials: true; viewport chuẩn 1280x800 (và 360x800 cho responsive). |
| 6 | **Các bước thực hiện** | 1. Khởi tạo trạng thái AuthContext cho 'AuthContext đang loading=true'.<br>2. Điều hướng tới '/my-recipes'.<br>3. Kiểm tra component hiển thị, URL và location.state.from. |
| 7 | **Dữ liệu để kiểm thử** | route='/my-recipes'; requiredRole='MEMBER,CHEF,ADMIN'; actor='AuthContext đang loading=true' |
| 8 | **Kết quả mong đợi** | ProtectedRoute hiển thị spinner-border với role='status' và visually-hidden 'Loading...'; KHÔNG redirect sớm sang /login. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu LoginPage.jsx, AuthContext.jsx, ProtectedRoute.jsx, api.js. |

### 103. UI-LOGIN-0103 — ProtectedRoute [/my-recipes] với actor: MEMBER đã đăng nhập [UI-LOGIN-0103]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 103 |
| 2 | **ID/Mã kiểm thử** | UI-LOGIN-0103 |
| 3 | **Tên kiểm thử** | ProtectedRoute [/my-recipes] với actor: MEMBER đã đăng nhập [UI-LOGIN-0103] |
| 4 | **Mô tả kiểm thử** | Xác minh phân quyền route '/my-recipes' (requiredRole=MEMBER,CHEF,ADMIN) trong App.jsx và ProtectedRoute.jsx. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite dev/preview build qua API Gateway (:8080) hoặc MSW/axios mock cô lập; localStorage sạch trước mỗi case; cookie HttpOnly refresh token bật withCredentials: true; viewport chuẩn 1280x800 (và 360x800 cho responsive). |
| 6 | **Các bước thực hiện** | 1. Khởi tạo trạng thái AuthContext cho 'MEMBER đã đăng nhập'.<br>2. Điều hướng tới '/my-recipes'.<br>3. Kiểm tra component hiển thị, URL và location.state.from. |
| 7 | **Dữ liệu để kiểm thử** | route='/my-recipes'; requiredRole='MEMBER,CHEF,ADMIN'; actor='MEMBER đã đăng nhập' |
| 8 | **Kết quả mong đợi** | Cho phép truy cập /my-recipes và render component đích bình thường. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu LoginPage.jsx, AuthContext.jsx, ProtectedRoute.jsx, api.js. |

### 104. UI-LOGIN-0104 — ProtectedRoute [/my-recipes] với actor: CHEF đã đăng nhập [UI-LOGIN-0104]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 104 |
| 2 | **ID/Mã kiểm thử** | UI-LOGIN-0104 |
| 3 | **Tên kiểm thử** | ProtectedRoute [/my-recipes] với actor: CHEF đã đăng nhập [UI-LOGIN-0104] |
| 4 | **Mô tả kiểm thử** | Xác minh phân quyền route '/my-recipes' (requiredRole=MEMBER,CHEF,ADMIN) trong App.jsx và ProtectedRoute.jsx. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite dev/preview build qua API Gateway (:8080) hoặc MSW/axios mock cô lập; localStorage sạch trước mỗi case; cookie HttpOnly refresh token bật withCredentials: true; viewport chuẩn 1280x800 (và 360x800 cho responsive). |
| 6 | **Các bước thực hiện** | 1. Khởi tạo trạng thái AuthContext cho 'CHEF đã đăng nhập'.<br>2. Điều hướng tới '/my-recipes'.<br>3. Kiểm tra component hiển thị, URL và location.state.from. |
| 7 | **Dữ liệu để kiểm thử** | route='/my-recipes'; requiredRole='MEMBER,CHEF,ADMIN'; actor='CHEF đã đăng nhập' |
| 8 | **Kết quả mong đợi** | Cho phép truy cập /my-recipes và render component đích bình thường. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu LoginPage.jsx, AuthContext.jsx, ProtectedRoute.jsx, api.js. |

### 105. UI-LOGIN-0105 — ProtectedRoute [/my-recipes] với actor: ADMIN đã đăng nhập [UI-LOGIN-0105]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 105 |
| 2 | **ID/Mã kiểm thử** | UI-LOGIN-0105 |
| 3 | **Tên kiểm thử** | ProtectedRoute [/my-recipes] với actor: ADMIN đã đăng nhập [UI-LOGIN-0105] |
| 4 | **Mô tả kiểm thử** | Xác minh phân quyền route '/my-recipes' (requiredRole=MEMBER,CHEF,ADMIN) trong App.jsx và ProtectedRoute.jsx. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite dev/preview build qua API Gateway (:8080) hoặc MSW/axios mock cô lập; localStorage sạch trước mỗi case; cookie HttpOnly refresh token bật withCredentials: true; viewport chuẩn 1280x800 (và 360x800 cho responsive). |
| 6 | **Các bước thực hiện** | 1. Khởi tạo trạng thái AuthContext cho 'ADMIN đã đăng nhập'.<br>2. Điều hướng tới '/my-recipes'.<br>3. Kiểm tra component hiển thị, URL và location.state.from. |
| 7 | **Dữ liệu để kiểm thử** | route='/my-recipes'; requiredRole='MEMBER,CHEF,ADMIN'; actor='ADMIN đã đăng nhập' |
| 8 | **Kết quả mong đợi** | Cho phép truy cập /my-recipes và render component đích bình thường. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu LoginPage.jsx, AuthContext.jsx, ProtectedRoute.jsx, api.js. |

### 106. UI-LOGIN-0106 — ProtectedRoute [/chef] với actor: Guest chưa đăng nhập [UI-LOGIN-0106]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 106 |
| 2 | **ID/Mã kiểm thử** | UI-LOGIN-0106 |
| 3 | **Tên kiểm thử** | ProtectedRoute [/chef] với actor: Guest chưa đăng nhập [UI-LOGIN-0106] |
| 4 | **Mô tả kiểm thử** | Xác minh phân quyền route '/chef' (requiredRole=CHEF,ADMIN) trong App.jsx và ProtectedRoute.jsx. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite dev/preview build qua API Gateway (:8080) hoặc MSW/axios mock cô lập; localStorage sạch trước mỗi case; cookie HttpOnly refresh token bật withCredentials: true; viewport chuẩn 1280x800 (và 360x800 cho responsive). |
| 6 | **Các bước thực hiện** | 1. Khởi tạo trạng thái AuthContext cho 'Guest chưa đăng nhập'.<br>2. Điều hướng tới '/chef'.<br>3. Kiểm tra component hiển thị, URL và location.state.from. |
| 7 | **Dữ liệu để kiểm thử** | route='/chef'; requiredRole='CHEF,ADMIN'; actor='Guest chưa đăng nhập' |
| 8 | **Kết quả mong đợi** | Redirect sang /login (replace=true) và truyền state.from='/chef' để quay lại sau khi đăng nhập. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu LoginPage.jsx, AuthContext.jsx, ProtectedRoute.jsx, api.js. |

### 107. UI-LOGIN-0107 — ProtectedRoute [/chef] với actor: AuthContext đang loading=true [UI-LOGIN-0107]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 107 |
| 2 | **ID/Mã kiểm thử** | UI-LOGIN-0107 |
| 3 | **Tên kiểm thử** | ProtectedRoute [/chef] với actor: AuthContext đang loading=true [UI-LOGIN-0107] |
| 4 | **Mô tả kiểm thử** | Xác minh phân quyền route '/chef' (requiredRole=CHEF,ADMIN) trong App.jsx và ProtectedRoute.jsx. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite dev/preview build qua API Gateway (:8080) hoặc MSW/axios mock cô lập; localStorage sạch trước mỗi case; cookie HttpOnly refresh token bật withCredentials: true; viewport chuẩn 1280x800 (và 360x800 cho responsive). |
| 6 | **Các bước thực hiện** | 1. Khởi tạo trạng thái AuthContext cho 'AuthContext đang loading=true'.<br>2. Điều hướng tới '/chef'.<br>3. Kiểm tra component hiển thị, URL và location.state.from. |
| 7 | **Dữ liệu để kiểm thử** | route='/chef'; requiredRole='CHEF,ADMIN'; actor='AuthContext đang loading=true' |
| 8 | **Kết quả mong đợi** | ProtectedRoute hiển thị spinner-border với role='status' và visually-hidden 'Loading...'; KHÔNG redirect sớm sang /login. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu LoginPage.jsx, AuthContext.jsx, ProtectedRoute.jsx, api.js. |

### 108. UI-LOGIN-0108 — ProtectedRoute [/chef] với actor: MEMBER đã đăng nhập [UI-LOGIN-0108]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 108 |
| 2 | **ID/Mã kiểm thử** | UI-LOGIN-0108 |
| 3 | **Tên kiểm thử** | ProtectedRoute [/chef] với actor: MEMBER đã đăng nhập [UI-LOGIN-0108] |
| 4 | **Mô tả kiểm thử** | Xác minh phân quyền route '/chef' (requiredRole=CHEF,ADMIN) trong App.jsx và ProtectedRoute.jsx. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite dev/preview build qua API Gateway (:8080) hoặc MSW/axios mock cô lập; localStorage sạch trước mỗi case; cookie HttpOnly refresh token bật withCredentials: true; viewport chuẩn 1280x800 (và 360x800 cho responsive). |
| 6 | **Các bước thực hiện** | 1. Khởi tạo trạng thái AuthContext cho 'MEMBER đã đăng nhập'.<br>2. Điều hướng tới '/chef'.<br>3. Kiểm tra component hiển thị, URL và location.state.from. |
| 7 | **Dữ liệu để kiểm thử** | route='/chef'; requiredRole='CHEF,ADMIN'; actor='MEMBER đã đăng nhập' |
| 8 | **Kết quả mong đợi** | Chặn truy cập /chef và render ForbiddenPage (HTTP/UI 403) thay vì lộ dữ liệu hay redirect vòng lặp. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu LoginPage.jsx, AuthContext.jsx, ProtectedRoute.jsx, api.js. |

### 109. UI-LOGIN-0109 — ProtectedRoute [/chef] với actor: CHEF đã đăng nhập [UI-LOGIN-0109]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 109 |
| 2 | **ID/Mã kiểm thử** | UI-LOGIN-0109 |
| 3 | **Tên kiểm thử** | ProtectedRoute [/chef] với actor: CHEF đã đăng nhập [UI-LOGIN-0109] |
| 4 | **Mô tả kiểm thử** | Xác minh phân quyền route '/chef' (requiredRole=CHEF,ADMIN) trong App.jsx và ProtectedRoute.jsx. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite dev/preview build qua API Gateway (:8080) hoặc MSW/axios mock cô lập; localStorage sạch trước mỗi case; cookie HttpOnly refresh token bật withCredentials: true; viewport chuẩn 1280x800 (và 360x800 cho responsive). |
| 6 | **Các bước thực hiện** | 1. Khởi tạo trạng thái AuthContext cho 'CHEF đã đăng nhập'.<br>2. Điều hướng tới '/chef'.<br>3. Kiểm tra component hiển thị, URL và location.state.from. |
| 7 | **Dữ liệu để kiểm thử** | route='/chef'; requiredRole='CHEF,ADMIN'; actor='CHEF đã đăng nhập' |
| 8 | **Kết quả mong đợi** | Cho phép truy cập /chef và render component đích bình thường. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu LoginPage.jsx, AuthContext.jsx, ProtectedRoute.jsx, api.js. |

### 110. UI-LOGIN-0110 — ProtectedRoute [/chef] với actor: ADMIN đã đăng nhập [UI-LOGIN-0110]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 110 |
| 2 | **ID/Mã kiểm thử** | UI-LOGIN-0110 |
| 3 | **Tên kiểm thử** | ProtectedRoute [/chef] với actor: ADMIN đã đăng nhập [UI-LOGIN-0110] |
| 4 | **Mô tả kiểm thử** | Xác minh phân quyền route '/chef' (requiredRole=CHEF,ADMIN) trong App.jsx và ProtectedRoute.jsx. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite dev/preview build qua API Gateway (:8080) hoặc MSW/axios mock cô lập; localStorage sạch trước mỗi case; cookie HttpOnly refresh token bật withCredentials: true; viewport chuẩn 1280x800 (và 360x800 cho responsive). |
| 6 | **Các bước thực hiện** | 1. Khởi tạo trạng thái AuthContext cho 'ADMIN đã đăng nhập'.<br>2. Điều hướng tới '/chef'.<br>3. Kiểm tra component hiển thị, URL và location.state.from. |
| 7 | **Dữ liệu để kiểm thử** | route='/chef'; requiredRole='CHEF,ADMIN'; actor='ADMIN đã đăng nhập' |
| 8 | **Kết quả mong đợi** | Cho phép truy cập /chef và render component đích bình thường. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu LoginPage.jsx, AuthContext.jsx, ProtectedRoute.jsx, api.js. |

### 111. UI-LOGIN-0111 — ProtectedRoute [/admin] với actor: Guest chưa đăng nhập [UI-LOGIN-0111]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 111 |
| 2 | **ID/Mã kiểm thử** | UI-LOGIN-0111 |
| 3 | **Tên kiểm thử** | ProtectedRoute [/admin] với actor: Guest chưa đăng nhập [UI-LOGIN-0111] |
| 4 | **Mô tả kiểm thử** | Xác minh phân quyền route '/admin' (requiredRole=ADMIN) trong App.jsx và ProtectedRoute.jsx. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite dev/preview build qua API Gateway (:8080) hoặc MSW/axios mock cô lập; localStorage sạch trước mỗi case; cookie HttpOnly refresh token bật withCredentials: true; viewport chuẩn 1280x800 (và 360x800 cho responsive). |
| 6 | **Các bước thực hiện** | 1. Khởi tạo trạng thái AuthContext cho 'Guest chưa đăng nhập'.<br>2. Điều hướng tới '/admin'.<br>3. Kiểm tra component hiển thị, URL và location.state.from. |
| 7 | **Dữ liệu để kiểm thử** | route='/admin'; requiredRole='ADMIN'; actor='Guest chưa đăng nhập' |
| 8 | **Kết quả mong đợi** | Redirect sang /login (replace=true) và truyền state.from='/admin' để quay lại sau khi đăng nhập. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu LoginPage.jsx, AuthContext.jsx, ProtectedRoute.jsx, api.js. |

### 112. UI-LOGIN-0112 — ProtectedRoute [/admin] với actor: AuthContext đang loading=true [UI-LOGIN-0112]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 112 |
| 2 | **ID/Mã kiểm thử** | UI-LOGIN-0112 |
| 3 | **Tên kiểm thử** | ProtectedRoute [/admin] với actor: AuthContext đang loading=true [UI-LOGIN-0112] |
| 4 | **Mô tả kiểm thử** | Xác minh phân quyền route '/admin' (requiredRole=ADMIN) trong App.jsx và ProtectedRoute.jsx. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite dev/preview build qua API Gateway (:8080) hoặc MSW/axios mock cô lập; localStorage sạch trước mỗi case; cookie HttpOnly refresh token bật withCredentials: true; viewport chuẩn 1280x800 (và 360x800 cho responsive). |
| 6 | **Các bước thực hiện** | 1. Khởi tạo trạng thái AuthContext cho 'AuthContext đang loading=true'.<br>2. Điều hướng tới '/admin'.<br>3. Kiểm tra component hiển thị, URL và location.state.from. |
| 7 | **Dữ liệu để kiểm thử** | route='/admin'; requiredRole='ADMIN'; actor='AuthContext đang loading=true' |
| 8 | **Kết quả mong đợi** | ProtectedRoute hiển thị spinner-border với role='status' và visually-hidden 'Loading...'; KHÔNG redirect sớm sang /login. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu LoginPage.jsx, AuthContext.jsx, ProtectedRoute.jsx, api.js. |

### 113. UI-LOGIN-0113 — ProtectedRoute [/admin] với actor: MEMBER đã đăng nhập [UI-LOGIN-0113]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 113 |
| 2 | **ID/Mã kiểm thử** | UI-LOGIN-0113 |
| 3 | **Tên kiểm thử** | ProtectedRoute [/admin] với actor: MEMBER đã đăng nhập [UI-LOGIN-0113] |
| 4 | **Mô tả kiểm thử** | Xác minh phân quyền route '/admin' (requiredRole=ADMIN) trong App.jsx và ProtectedRoute.jsx. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite dev/preview build qua API Gateway (:8080) hoặc MSW/axios mock cô lập; localStorage sạch trước mỗi case; cookie HttpOnly refresh token bật withCredentials: true; viewport chuẩn 1280x800 (và 360x800 cho responsive). |
| 6 | **Các bước thực hiện** | 1. Khởi tạo trạng thái AuthContext cho 'MEMBER đã đăng nhập'.<br>2. Điều hướng tới '/admin'.<br>3. Kiểm tra component hiển thị, URL và location.state.from. |
| 7 | **Dữ liệu để kiểm thử** | route='/admin'; requiredRole='ADMIN'; actor='MEMBER đã đăng nhập' |
| 8 | **Kết quả mong đợi** | Chặn truy cập /admin và render ForbiddenPage (HTTP/UI 403) thay vì lộ dữ liệu hay redirect vòng lặp. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu LoginPage.jsx, AuthContext.jsx, ProtectedRoute.jsx, api.js. |

### 114. UI-LOGIN-0114 — ProtectedRoute [/admin] với actor: CHEF đã đăng nhập [UI-LOGIN-0114]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 114 |
| 2 | **ID/Mã kiểm thử** | UI-LOGIN-0114 |
| 3 | **Tên kiểm thử** | ProtectedRoute [/admin] với actor: CHEF đã đăng nhập [UI-LOGIN-0114] |
| 4 | **Mô tả kiểm thử** | Xác minh phân quyền route '/admin' (requiredRole=ADMIN) trong App.jsx và ProtectedRoute.jsx. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite dev/preview build qua API Gateway (:8080) hoặc MSW/axios mock cô lập; localStorage sạch trước mỗi case; cookie HttpOnly refresh token bật withCredentials: true; viewport chuẩn 1280x800 (và 360x800 cho responsive). |
| 6 | **Các bước thực hiện** | 1. Khởi tạo trạng thái AuthContext cho 'CHEF đã đăng nhập'.<br>2. Điều hướng tới '/admin'.<br>3. Kiểm tra component hiển thị, URL và location.state.from. |
| 7 | **Dữ liệu để kiểm thử** | route='/admin'; requiredRole='ADMIN'; actor='CHEF đã đăng nhập' |
| 8 | **Kết quả mong đợi** | Chặn truy cập /admin và render ForbiddenPage (HTTP/UI 403) thay vì lộ dữ liệu hay redirect vòng lặp. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu LoginPage.jsx, AuthContext.jsx, ProtectedRoute.jsx, api.js. |

### 115. UI-LOGIN-0115 — ProtectedRoute [/admin] với actor: ADMIN đã đăng nhập [UI-LOGIN-0115]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 115 |
| 2 | **ID/Mã kiểm thử** | UI-LOGIN-0115 |
| 3 | **Tên kiểm thử** | ProtectedRoute [/admin] với actor: ADMIN đã đăng nhập [UI-LOGIN-0115] |
| 4 | **Mô tả kiểm thử** | Xác minh phân quyền route '/admin' (requiredRole=ADMIN) trong App.jsx và ProtectedRoute.jsx. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite dev/preview build qua API Gateway (:8080) hoặc MSW/axios mock cô lập; localStorage sạch trước mỗi case; cookie HttpOnly refresh token bật withCredentials: true; viewport chuẩn 1280x800 (và 360x800 cho responsive). |
| 6 | **Các bước thực hiện** | 1. Khởi tạo trạng thái AuthContext cho 'ADMIN đã đăng nhập'.<br>2. Điều hướng tới '/admin'.<br>3. Kiểm tra component hiển thị, URL và location.state.from. |
| 7 | **Dữ liệu để kiểm thử** | route='/admin'; requiredRole='ADMIN'; actor='ADMIN đã đăng nhập' |
| 8 | **Kết quả mong đợi** | Cho phép truy cập /admin và render component đích bình thường. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu LoginPage.jsx, AuthContext.jsx, ProtectedRoute.jsx, api.js. |

### 116. UI-LOGIN-0116 — ProtectedRoute [/admin?tab=recipes] với actor: Guest chưa đăng nhập [UI-LOGIN-0116]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 116 |
| 2 | **ID/Mã kiểm thử** | UI-LOGIN-0116 |
| 3 | **Tên kiểm thử** | ProtectedRoute [/admin?tab=recipes] với actor: Guest chưa đăng nhập [UI-LOGIN-0116] |
| 4 | **Mô tả kiểm thử** | Xác minh phân quyền route '/admin?tab=recipes' (requiredRole=ADMIN) trong App.jsx và ProtectedRoute.jsx. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite dev/preview build qua API Gateway (:8080) hoặc MSW/axios mock cô lập; localStorage sạch trước mỗi case; cookie HttpOnly refresh token bật withCredentials: true; viewport chuẩn 1280x800 (và 360x800 cho responsive). |
| 6 | **Các bước thực hiện** | 1. Khởi tạo trạng thái AuthContext cho 'Guest chưa đăng nhập'.<br>2. Điều hướng tới '/admin?tab=recipes'.<br>3. Kiểm tra component hiển thị, URL và location.state.from. |
| 7 | **Dữ liệu để kiểm thử** | route='/admin?tab=recipes'; requiredRole='ADMIN'; actor='Guest chưa đăng nhập' |
| 8 | **Kết quả mong đợi** | Redirect sang /login (replace=true) và truyền state.from='/admin?tab=recipes' để quay lại sau khi đăng nhập. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu LoginPage.jsx, AuthContext.jsx, ProtectedRoute.jsx, api.js. |

### 117. UI-LOGIN-0117 — ProtectedRoute [/admin?tab=recipes] với actor: AuthContext đang loading=true [UI-LOGIN-0117]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 117 |
| 2 | **ID/Mã kiểm thử** | UI-LOGIN-0117 |
| 3 | **Tên kiểm thử** | ProtectedRoute [/admin?tab=recipes] với actor: AuthContext đang loading=true [UI-LOGIN-0117] |
| 4 | **Mô tả kiểm thử** | Xác minh phân quyền route '/admin?tab=recipes' (requiredRole=ADMIN) trong App.jsx và ProtectedRoute.jsx. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite dev/preview build qua API Gateway (:8080) hoặc MSW/axios mock cô lập; localStorage sạch trước mỗi case; cookie HttpOnly refresh token bật withCredentials: true; viewport chuẩn 1280x800 (và 360x800 cho responsive). |
| 6 | **Các bước thực hiện** | 1. Khởi tạo trạng thái AuthContext cho 'AuthContext đang loading=true'.<br>2. Điều hướng tới '/admin?tab=recipes'.<br>3. Kiểm tra component hiển thị, URL và location.state.from. |
| 7 | **Dữ liệu để kiểm thử** | route='/admin?tab=recipes'; requiredRole='ADMIN'; actor='AuthContext đang loading=true' |
| 8 | **Kết quả mong đợi** | ProtectedRoute hiển thị spinner-border với role='status' và visually-hidden 'Loading...'; KHÔNG redirect sớm sang /login. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu LoginPage.jsx, AuthContext.jsx, ProtectedRoute.jsx, api.js. |

### 118. UI-LOGIN-0118 — ProtectedRoute [/admin?tab=recipes] với actor: MEMBER đã đăng nhập [UI-LOGIN-0118]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 118 |
| 2 | **ID/Mã kiểm thử** | UI-LOGIN-0118 |
| 3 | **Tên kiểm thử** | ProtectedRoute [/admin?tab=recipes] với actor: MEMBER đã đăng nhập [UI-LOGIN-0118] |
| 4 | **Mô tả kiểm thử** | Xác minh phân quyền route '/admin?tab=recipes' (requiredRole=ADMIN) trong App.jsx và ProtectedRoute.jsx. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite dev/preview build qua API Gateway (:8080) hoặc MSW/axios mock cô lập; localStorage sạch trước mỗi case; cookie HttpOnly refresh token bật withCredentials: true; viewport chuẩn 1280x800 (và 360x800 cho responsive). |
| 6 | **Các bước thực hiện** | 1. Khởi tạo trạng thái AuthContext cho 'MEMBER đã đăng nhập'.<br>2. Điều hướng tới '/admin?tab=recipes'.<br>3. Kiểm tra component hiển thị, URL và location.state.from. |
| 7 | **Dữ liệu để kiểm thử** | route='/admin?tab=recipes'; requiredRole='ADMIN'; actor='MEMBER đã đăng nhập' |
| 8 | **Kết quả mong đợi** | Chặn truy cập /admin?tab=recipes và render ForbiddenPage (HTTP/UI 403) thay vì lộ dữ liệu hay redirect vòng lặp. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu LoginPage.jsx, AuthContext.jsx, ProtectedRoute.jsx, api.js. |

### 119. UI-LOGIN-0119 — ProtectedRoute [/admin?tab=recipes] với actor: CHEF đã đăng nhập [UI-LOGIN-0119]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 119 |
| 2 | **ID/Mã kiểm thử** | UI-LOGIN-0119 |
| 3 | **Tên kiểm thử** | ProtectedRoute [/admin?tab=recipes] với actor: CHEF đã đăng nhập [UI-LOGIN-0119] |
| 4 | **Mô tả kiểm thử** | Xác minh phân quyền route '/admin?tab=recipes' (requiredRole=ADMIN) trong App.jsx và ProtectedRoute.jsx. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite dev/preview build qua API Gateway (:8080) hoặc MSW/axios mock cô lập; localStorage sạch trước mỗi case; cookie HttpOnly refresh token bật withCredentials: true; viewport chuẩn 1280x800 (và 360x800 cho responsive). |
| 6 | **Các bước thực hiện** | 1. Khởi tạo trạng thái AuthContext cho 'CHEF đã đăng nhập'.<br>2. Điều hướng tới '/admin?tab=recipes'.<br>3. Kiểm tra component hiển thị, URL và location.state.from. |
| 7 | **Dữ liệu để kiểm thử** | route='/admin?tab=recipes'; requiredRole='ADMIN'; actor='CHEF đã đăng nhập' |
| 8 | **Kết quả mong đợi** | Chặn truy cập /admin?tab=recipes và render ForbiddenPage (HTTP/UI 403) thay vì lộ dữ liệu hay redirect vòng lặp. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu LoginPage.jsx, AuthContext.jsx, ProtectedRoute.jsx, api.js. |

### 120. UI-LOGIN-0120 — ProtectedRoute [/admin?tab=recipes] với actor: ADMIN đã đăng nhập [UI-LOGIN-0120]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 120 |
| 2 | **ID/Mã kiểm thử** | UI-LOGIN-0120 |
| 3 | **Tên kiểm thử** | ProtectedRoute [/admin?tab=recipes] với actor: ADMIN đã đăng nhập [UI-LOGIN-0120] |
| 4 | **Mô tả kiểm thử** | Xác minh phân quyền route '/admin?tab=recipes' (requiredRole=ADMIN) trong App.jsx và ProtectedRoute.jsx. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite dev/preview build qua API Gateway (:8080) hoặc MSW/axios mock cô lập; localStorage sạch trước mỗi case; cookie HttpOnly refresh token bật withCredentials: true; viewport chuẩn 1280x800 (và 360x800 cho responsive). |
| 6 | **Các bước thực hiện** | 1. Khởi tạo trạng thái AuthContext cho 'ADMIN đã đăng nhập'.<br>2. Điều hướng tới '/admin?tab=recipes'.<br>3. Kiểm tra component hiển thị, URL và location.state.from. |
| 7 | **Dữ liệu để kiểm thử** | route='/admin?tab=recipes'; requiredRole='ADMIN'; actor='ADMIN đã đăng nhập' |
| 8 | **Kết quả mong đợi** | Cho phép truy cập /admin?tab=recipes và render component đích bình thường. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu LoginPage.jsx, AuthContext.jsx, ProtectedRoute.jsx, api.js. |

### 121. UI-LOGIN-0121 — ProtectedRoute [/admin?tab=members] với actor: Guest chưa đăng nhập [UI-LOGIN-0121]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 121 |
| 2 | **ID/Mã kiểm thử** | UI-LOGIN-0121 |
| 3 | **Tên kiểm thử** | ProtectedRoute [/admin?tab=members] với actor: Guest chưa đăng nhập [UI-LOGIN-0121] |
| 4 | **Mô tả kiểm thử** | Xác minh phân quyền route '/admin?tab=members' (requiredRole=ADMIN) trong App.jsx và ProtectedRoute.jsx. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite dev/preview build qua API Gateway (:8080) hoặc MSW/axios mock cô lập; localStorage sạch trước mỗi case; cookie HttpOnly refresh token bật withCredentials: true; viewport chuẩn 1280x800 (và 360x800 cho responsive). |
| 6 | **Các bước thực hiện** | 1. Khởi tạo trạng thái AuthContext cho 'Guest chưa đăng nhập'.<br>2. Điều hướng tới '/admin?tab=members'.<br>3. Kiểm tra component hiển thị, URL và location.state.from. |
| 7 | **Dữ liệu để kiểm thử** | route='/admin?tab=members'; requiredRole='ADMIN'; actor='Guest chưa đăng nhập' |
| 8 | **Kết quả mong đợi** | Redirect sang /login (replace=true) và truyền state.from='/admin?tab=members' để quay lại sau khi đăng nhập. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu LoginPage.jsx, AuthContext.jsx, ProtectedRoute.jsx, api.js. |

### 122. UI-LOGIN-0122 — ProtectedRoute [/admin?tab=members] với actor: AuthContext đang loading=true [UI-LOGIN-0122]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 122 |
| 2 | **ID/Mã kiểm thử** | UI-LOGIN-0122 |
| 3 | **Tên kiểm thử** | ProtectedRoute [/admin?tab=members] với actor: AuthContext đang loading=true [UI-LOGIN-0122] |
| 4 | **Mô tả kiểm thử** | Xác minh phân quyền route '/admin?tab=members' (requiredRole=ADMIN) trong App.jsx và ProtectedRoute.jsx. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite dev/preview build qua API Gateway (:8080) hoặc MSW/axios mock cô lập; localStorage sạch trước mỗi case; cookie HttpOnly refresh token bật withCredentials: true; viewport chuẩn 1280x800 (và 360x800 cho responsive). |
| 6 | **Các bước thực hiện** | 1. Khởi tạo trạng thái AuthContext cho 'AuthContext đang loading=true'.<br>2. Điều hướng tới '/admin?tab=members'.<br>3. Kiểm tra component hiển thị, URL và location.state.from. |
| 7 | **Dữ liệu để kiểm thử** | route='/admin?tab=members'; requiredRole='ADMIN'; actor='AuthContext đang loading=true' |
| 8 | **Kết quả mong đợi** | ProtectedRoute hiển thị spinner-border với role='status' và visually-hidden 'Loading...'; KHÔNG redirect sớm sang /login. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu LoginPage.jsx, AuthContext.jsx, ProtectedRoute.jsx, api.js. |

### 123. UI-LOGIN-0123 — ProtectedRoute [/admin?tab=members] với actor: MEMBER đã đăng nhập [UI-LOGIN-0123]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 123 |
| 2 | **ID/Mã kiểm thử** | UI-LOGIN-0123 |
| 3 | **Tên kiểm thử** | ProtectedRoute [/admin?tab=members] với actor: MEMBER đã đăng nhập [UI-LOGIN-0123] |
| 4 | **Mô tả kiểm thử** | Xác minh phân quyền route '/admin?tab=members' (requiredRole=ADMIN) trong App.jsx và ProtectedRoute.jsx. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite dev/preview build qua API Gateway (:8080) hoặc MSW/axios mock cô lập; localStorage sạch trước mỗi case; cookie HttpOnly refresh token bật withCredentials: true; viewport chuẩn 1280x800 (và 360x800 cho responsive). |
| 6 | **Các bước thực hiện** | 1. Khởi tạo trạng thái AuthContext cho 'MEMBER đã đăng nhập'.<br>2. Điều hướng tới '/admin?tab=members'.<br>3. Kiểm tra component hiển thị, URL và location.state.from. |
| 7 | **Dữ liệu để kiểm thử** | route='/admin?tab=members'; requiredRole='ADMIN'; actor='MEMBER đã đăng nhập' |
| 8 | **Kết quả mong đợi** | Chặn truy cập /admin?tab=members và render ForbiddenPage (HTTP/UI 403) thay vì lộ dữ liệu hay redirect vòng lặp. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu LoginPage.jsx, AuthContext.jsx, ProtectedRoute.jsx, api.js. |

### 124. UI-LOGIN-0124 — ProtectedRoute [/admin?tab=members] với actor: CHEF đã đăng nhập [UI-LOGIN-0124]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 124 |
| 2 | **ID/Mã kiểm thử** | UI-LOGIN-0124 |
| 3 | **Tên kiểm thử** | ProtectedRoute [/admin?tab=members] với actor: CHEF đã đăng nhập [UI-LOGIN-0124] |
| 4 | **Mô tả kiểm thử** | Xác minh phân quyền route '/admin?tab=members' (requiredRole=ADMIN) trong App.jsx và ProtectedRoute.jsx. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite dev/preview build qua API Gateway (:8080) hoặc MSW/axios mock cô lập; localStorage sạch trước mỗi case; cookie HttpOnly refresh token bật withCredentials: true; viewport chuẩn 1280x800 (và 360x800 cho responsive). |
| 6 | **Các bước thực hiện** | 1. Khởi tạo trạng thái AuthContext cho 'CHEF đã đăng nhập'.<br>2. Điều hướng tới '/admin?tab=members'.<br>3. Kiểm tra component hiển thị, URL và location.state.from. |
| 7 | **Dữ liệu để kiểm thử** | route='/admin?tab=members'; requiredRole='ADMIN'; actor='CHEF đã đăng nhập' |
| 8 | **Kết quả mong đợi** | Chặn truy cập /admin?tab=members và render ForbiddenPage (HTTP/UI 403) thay vì lộ dữ liệu hay redirect vòng lặp. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu LoginPage.jsx, AuthContext.jsx, ProtectedRoute.jsx, api.js. |

### 125. UI-LOGIN-0125 — ProtectedRoute [/admin?tab=members] với actor: ADMIN đã đăng nhập [UI-LOGIN-0125]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 125 |
| 2 | **ID/Mã kiểm thử** | UI-LOGIN-0125 |
| 3 | **Tên kiểm thử** | ProtectedRoute [/admin?tab=members] với actor: ADMIN đã đăng nhập [UI-LOGIN-0125] |
| 4 | **Mô tả kiểm thử** | Xác minh phân quyền route '/admin?tab=members' (requiredRole=ADMIN) trong App.jsx và ProtectedRoute.jsx. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite dev/preview build qua API Gateway (:8080) hoặc MSW/axios mock cô lập; localStorage sạch trước mỗi case; cookie HttpOnly refresh token bật withCredentials: true; viewport chuẩn 1280x800 (và 360x800 cho responsive). |
| 6 | **Các bước thực hiện** | 1. Khởi tạo trạng thái AuthContext cho 'ADMIN đã đăng nhập'.<br>2. Điều hướng tới '/admin?tab=members'.<br>3. Kiểm tra component hiển thị, URL và location.state.from. |
| 7 | **Dữ liệu để kiểm thử** | route='/admin?tab=members'; requiredRole='ADMIN'; actor='ADMIN đã đăng nhập' |
| 8 | **Kết quả mong đợi** | Cho phép truy cập /admin?tab=members và render component đích bình thường. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu LoginPage.jsx, AuthContext.jsx, ProtectedRoute.jsx, api.js. |

### 126. UI-LOGIN-0126 — ProtectedRoute [/admin/subpath] với actor: Guest chưa đăng nhập [UI-LOGIN-0126]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 126 |
| 2 | **ID/Mã kiểm thử** | UI-LOGIN-0126 |
| 3 | **Tên kiểm thử** | ProtectedRoute [/admin/subpath] với actor: Guest chưa đăng nhập [UI-LOGIN-0126] |
| 4 | **Mô tả kiểm thử** | Xác minh phân quyền route '/admin/subpath' (requiredRole=ADMIN (wildcard /admin/*)) trong App.jsx và ProtectedRoute.jsx. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite dev/preview build qua API Gateway (:8080) hoặc MSW/axios mock cô lập; localStorage sạch trước mỗi case; cookie HttpOnly refresh token bật withCredentials: true; viewport chuẩn 1280x800 (và 360x800 cho responsive). |
| 6 | **Các bước thực hiện** | 1. Khởi tạo trạng thái AuthContext cho 'Guest chưa đăng nhập'.<br>2. Điều hướng tới '/admin/subpath'.<br>3. Kiểm tra component hiển thị, URL và location.state.from. |
| 7 | **Dữ liệu để kiểm thử** | route='/admin/subpath'; requiredRole='ADMIN (wildcard /admin/*)'; actor='Guest chưa đăng nhập' |
| 8 | **Kết quả mong đợi** | Redirect sang /login (replace=true) và truyền state.from='/admin/subpath' để quay lại sau khi đăng nhập. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu LoginPage.jsx, AuthContext.jsx, ProtectedRoute.jsx, api.js. |

### 127. UI-LOGIN-0127 — ProtectedRoute [/admin/subpath] với actor: AuthContext đang loading=true [UI-LOGIN-0127]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 127 |
| 2 | **ID/Mã kiểm thử** | UI-LOGIN-0127 |
| 3 | **Tên kiểm thử** | ProtectedRoute [/admin/subpath] với actor: AuthContext đang loading=true [UI-LOGIN-0127] |
| 4 | **Mô tả kiểm thử** | Xác minh phân quyền route '/admin/subpath' (requiredRole=ADMIN (wildcard /admin/*)) trong App.jsx và ProtectedRoute.jsx. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite dev/preview build qua API Gateway (:8080) hoặc MSW/axios mock cô lập; localStorage sạch trước mỗi case; cookie HttpOnly refresh token bật withCredentials: true; viewport chuẩn 1280x800 (và 360x800 cho responsive). |
| 6 | **Các bước thực hiện** | 1. Khởi tạo trạng thái AuthContext cho 'AuthContext đang loading=true'.<br>2. Điều hướng tới '/admin/subpath'.<br>3. Kiểm tra component hiển thị, URL và location.state.from. |
| 7 | **Dữ liệu để kiểm thử** | route='/admin/subpath'; requiredRole='ADMIN (wildcard /admin/*)'; actor='AuthContext đang loading=true' |
| 8 | **Kết quả mong đợi** | ProtectedRoute hiển thị spinner-border với role='status' và visually-hidden 'Loading...'; KHÔNG redirect sớm sang /login. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu LoginPage.jsx, AuthContext.jsx, ProtectedRoute.jsx, api.js. |

### 128. UI-LOGIN-0128 — ProtectedRoute [/admin/subpath] với actor: MEMBER đã đăng nhập [UI-LOGIN-0128]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 128 |
| 2 | **ID/Mã kiểm thử** | UI-LOGIN-0128 |
| 3 | **Tên kiểm thử** | ProtectedRoute [/admin/subpath] với actor: MEMBER đã đăng nhập [UI-LOGIN-0128] |
| 4 | **Mô tả kiểm thử** | Xác minh phân quyền route '/admin/subpath' (requiredRole=ADMIN (wildcard /admin/*)) trong App.jsx và ProtectedRoute.jsx. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite dev/preview build qua API Gateway (:8080) hoặc MSW/axios mock cô lập; localStorage sạch trước mỗi case; cookie HttpOnly refresh token bật withCredentials: true; viewport chuẩn 1280x800 (và 360x800 cho responsive). |
| 6 | **Các bước thực hiện** | 1. Khởi tạo trạng thái AuthContext cho 'MEMBER đã đăng nhập'.<br>2. Điều hướng tới '/admin/subpath'.<br>3. Kiểm tra component hiển thị, URL và location.state.from. |
| 7 | **Dữ liệu để kiểm thử** | route='/admin/subpath'; requiredRole='ADMIN (wildcard /admin/*)'; actor='MEMBER đã đăng nhập' |
| 8 | **Kết quả mong đợi** | Chặn truy cập /admin/subpath và render ForbiddenPage (HTTP/UI 403) thay vì lộ dữ liệu hay redirect vòng lặp. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu LoginPage.jsx, AuthContext.jsx, ProtectedRoute.jsx, api.js. |

### 129. UI-LOGIN-0129 — ProtectedRoute [/admin/subpath] với actor: CHEF đã đăng nhập [UI-LOGIN-0129]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 129 |
| 2 | **ID/Mã kiểm thử** | UI-LOGIN-0129 |
| 3 | **Tên kiểm thử** | ProtectedRoute [/admin/subpath] với actor: CHEF đã đăng nhập [UI-LOGIN-0129] |
| 4 | **Mô tả kiểm thử** | Xác minh phân quyền route '/admin/subpath' (requiredRole=ADMIN (wildcard /admin/*)) trong App.jsx và ProtectedRoute.jsx. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite dev/preview build qua API Gateway (:8080) hoặc MSW/axios mock cô lập; localStorage sạch trước mỗi case; cookie HttpOnly refresh token bật withCredentials: true; viewport chuẩn 1280x800 (và 360x800 cho responsive). |
| 6 | **Các bước thực hiện** | 1. Khởi tạo trạng thái AuthContext cho 'CHEF đã đăng nhập'.<br>2. Điều hướng tới '/admin/subpath'.<br>3. Kiểm tra component hiển thị, URL và location.state.from. |
| 7 | **Dữ liệu để kiểm thử** | route='/admin/subpath'; requiredRole='ADMIN (wildcard /admin/*)'; actor='CHEF đã đăng nhập' |
| 8 | **Kết quả mong đợi** | Chặn truy cập /admin/subpath và render ForbiddenPage (HTTP/UI 403) thay vì lộ dữ liệu hay redirect vòng lặp. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu LoginPage.jsx, AuthContext.jsx, ProtectedRoute.jsx, api.js. |

### 130. UI-LOGIN-0130 — ProtectedRoute [/admin/subpath] với actor: ADMIN đã đăng nhập [UI-LOGIN-0130]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 130 |
| 2 | **ID/Mã kiểm thử** | UI-LOGIN-0130 |
| 3 | **Tên kiểm thử** | ProtectedRoute [/admin/subpath] với actor: ADMIN đã đăng nhập [UI-LOGIN-0130] |
| 4 | **Mô tả kiểm thử** | Xác minh phân quyền route '/admin/subpath' (requiredRole=ADMIN (wildcard /admin/*)) trong App.jsx và ProtectedRoute.jsx. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite dev/preview build qua API Gateway (:8080) hoặc MSW/axios mock cô lập; localStorage sạch trước mỗi case; cookie HttpOnly refresh token bật withCredentials: true; viewport chuẩn 1280x800 (và 360x800 cho responsive). |
| 6 | **Các bước thực hiện** | 1. Khởi tạo trạng thái AuthContext cho 'ADMIN đã đăng nhập'.<br>2. Điều hướng tới '/admin/subpath'.<br>3. Kiểm tra component hiển thị, URL và location.state.from. |
| 7 | **Dữ liệu để kiểm thử** | route='/admin/subpath'; requiredRole='ADMIN (wildcard /admin/*)'; actor='ADMIN đã đăng nhập' |
| 8 | **Kết quả mong đợi** | Cho phép truy cập /admin/subpath và render component đích bình thường. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu LoginPage.jsx, AuthContext.jsx, ProtectedRoute.jsx, api.js. |

### 131. UI-LOGIN-0131 — ProtectedRoute [/my-recipes?tab=tips] với actor: Guest chưa đăng nhập [UI-LOGIN-0131]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 131 |
| 2 | **ID/Mã kiểm thử** | UI-LOGIN-0131 |
| 3 | **Tên kiểm thử** | ProtectedRoute [/my-recipes?tab=tips] với actor: Guest chưa đăng nhập [UI-LOGIN-0131] |
| 4 | **Mô tả kiểm thử** | Xác minh phân quyền route '/my-recipes?tab=tips' (requiredRole=MEMBER,CHEF,ADMIN) trong App.jsx và ProtectedRoute.jsx. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite dev/preview build qua API Gateway (:8080) hoặc MSW/axios mock cô lập; localStorage sạch trước mỗi case; cookie HttpOnly refresh token bật withCredentials: true; viewport chuẩn 1280x800 (và 360x800 cho responsive). |
| 6 | **Các bước thực hiện** | 1. Khởi tạo trạng thái AuthContext cho 'Guest chưa đăng nhập'.<br>2. Điều hướng tới '/my-recipes?tab=tips'.<br>3. Kiểm tra component hiển thị, URL và location.state.from. |
| 7 | **Dữ liệu để kiểm thử** | route='/my-recipes?tab=tips'; requiredRole='MEMBER,CHEF,ADMIN'; actor='Guest chưa đăng nhập' |
| 8 | **Kết quả mong đợi** | Redirect sang /login (replace=true) và truyền state.from='/my-recipes?tab=tips' để quay lại sau khi đăng nhập. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu LoginPage.jsx, AuthContext.jsx, ProtectedRoute.jsx, api.js. |

### 132. UI-LOGIN-0132 — ProtectedRoute [/my-recipes?tab=tips] với actor: AuthContext đang loading=true [UI-LOGIN-0132]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 132 |
| 2 | **ID/Mã kiểm thử** | UI-LOGIN-0132 |
| 3 | **Tên kiểm thử** | ProtectedRoute [/my-recipes?tab=tips] với actor: AuthContext đang loading=true [UI-LOGIN-0132] |
| 4 | **Mô tả kiểm thử** | Xác minh phân quyền route '/my-recipes?tab=tips' (requiredRole=MEMBER,CHEF,ADMIN) trong App.jsx và ProtectedRoute.jsx. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite dev/preview build qua API Gateway (:8080) hoặc MSW/axios mock cô lập; localStorage sạch trước mỗi case; cookie HttpOnly refresh token bật withCredentials: true; viewport chuẩn 1280x800 (và 360x800 cho responsive). |
| 6 | **Các bước thực hiện** | 1. Khởi tạo trạng thái AuthContext cho 'AuthContext đang loading=true'.<br>2. Điều hướng tới '/my-recipes?tab=tips'.<br>3. Kiểm tra component hiển thị, URL và location.state.from. |
| 7 | **Dữ liệu để kiểm thử** | route='/my-recipes?tab=tips'; requiredRole='MEMBER,CHEF,ADMIN'; actor='AuthContext đang loading=true' |
| 8 | **Kết quả mong đợi** | ProtectedRoute hiển thị spinner-border với role='status' và visually-hidden 'Loading...'; KHÔNG redirect sớm sang /login. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu LoginPage.jsx, AuthContext.jsx, ProtectedRoute.jsx, api.js. |

### 133. UI-LOGIN-0133 — ProtectedRoute [/my-recipes?tab=tips] với actor: MEMBER đã đăng nhập [UI-LOGIN-0133]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 133 |
| 2 | **ID/Mã kiểm thử** | UI-LOGIN-0133 |
| 3 | **Tên kiểm thử** | ProtectedRoute [/my-recipes?tab=tips] với actor: MEMBER đã đăng nhập [UI-LOGIN-0133] |
| 4 | **Mô tả kiểm thử** | Xác minh phân quyền route '/my-recipes?tab=tips' (requiredRole=MEMBER,CHEF,ADMIN) trong App.jsx và ProtectedRoute.jsx. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite dev/preview build qua API Gateway (:8080) hoặc MSW/axios mock cô lập; localStorage sạch trước mỗi case; cookie HttpOnly refresh token bật withCredentials: true; viewport chuẩn 1280x800 (và 360x800 cho responsive). |
| 6 | **Các bước thực hiện** | 1. Khởi tạo trạng thái AuthContext cho 'MEMBER đã đăng nhập'.<br>2. Điều hướng tới '/my-recipes?tab=tips'.<br>3. Kiểm tra component hiển thị, URL và location.state.from. |
| 7 | **Dữ liệu để kiểm thử** | route='/my-recipes?tab=tips'; requiredRole='MEMBER,CHEF,ADMIN'; actor='MEMBER đã đăng nhập' |
| 8 | **Kết quả mong đợi** | Cho phép truy cập /my-recipes?tab=tips và render component đích bình thường. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu LoginPage.jsx, AuthContext.jsx, ProtectedRoute.jsx, api.js. |

### 134. UI-LOGIN-0134 — ProtectedRoute [/my-recipes?tab=tips] với actor: CHEF đã đăng nhập [UI-LOGIN-0134]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 134 |
| 2 | **ID/Mã kiểm thử** | UI-LOGIN-0134 |
| 3 | **Tên kiểm thử** | ProtectedRoute [/my-recipes?tab=tips] với actor: CHEF đã đăng nhập [UI-LOGIN-0134] |
| 4 | **Mô tả kiểm thử** | Xác minh phân quyền route '/my-recipes?tab=tips' (requiredRole=MEMBER,CHEF,ADMIN) trong App.jsx và ProtectedRoute.jsx. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite dev/preview build qua API Gateway (:8080) hoặc MSW/axios mock cô lập; localStorage sạch trước mỗi case; cookie HttpOnly refresh token bật withCredentials: true; viewport chuẩn 1280x800 (và 360x800 cho responsive). |
| 6 | **Các bước thực hiện** | 1. Khởi tạo trạng thái AuthContext cho 'CHEF đã đăng nhập'.<br>2. Điều hướng tới '/my-recipes?tab=tips'.<br>3. Kiểm tra component hiển thị, URL và location.state.from. |
| 7 | **Dữ liệu để kiểm thử** | route='/my-recipes?tab=tips'; requiredRole='MEMBER,CHEF,ADMIN'; actor='CHEF đã đăng nhập' |
| 8 | **Kết quả mong đợi** | Cho phép truy cập /my-recipes?tab=tips và render component đích bình thường. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu LoginPage.jsx, AuthContext.jsx, ProtectedRoute.jsx, api.js. |

### 135. UI-LOGIN-0135 — ProtectedRoute [/my-recipes?tab=tips] với actor: ADMIN đã đăng nhập [UI-LOGIN-0135]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 135 |
| 2 | **ID/Mã kiểm thử** | UI-LOGIN-0135 |
| 3 | **Tên kiểm thử** | ProtectedRoute [/my-recipes?tab=tips] với actor: ADMIN đã đăng nhập [UI-LOGIN-0135] |
| 4 | **Mô tả kiểm thử** | Xác minh phân quyền route '/my-recipes?tab=tips' (requiredRole=MEMBER,CHEF,ADMIN) trong App.jsx và ProtectedRoute.jsx. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite dev/preview build qua API Gateway (:8080) hoặc MSW/axios mock cô lập; localStorage sạch trước mỗi case; cookie HttpOnly refresh token bật withCredentials: true; viewport chuẩn 1280x800 (và 360x800 cho responsive). |
| 6 | **Các bước thực hiện** | 1. Khởi tạo trạng thái AuthContext cho 'ADMIN đã đăng nhập'.<br>2. Điều hướng tới '/my-recipes?tab=tips'.<br>3. Kiểm tra component hiển thị, URL và location.state.from. |
| 7 | **Dữ liệu để kiểm thử** | route='/my-recipes?tab=tips'; requiredRole='MEMBER,CHEF,ADMIN'; actor='ADMIN đã đăng nhập' |
| 8 | **Kết quả mong đợi** | Cho phép truy cập /my-recipes?tab=tips và render component đích bình thường. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu LoginPage.jsx, AuthContext.jsx, ProtectedRoute.jsx, api.js. |

### 136. UI-LOGIN-0136 — Hydration khởi động khi localStorage có token hợp lệ: gọi GET /api/auth/me và set user [UI-LOGIN-0136]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 136 |
| 2 | **ID/Mã kiểm thử** | UI-LOGIN-0136 |
| 3 | **Tên kiểm thử** | Hydration khởi động khi localStorage có token hợp lệ: gọi GET /api/auth/me và set user [UI-LOGIN-0136] |
| 4 | **Mô tả kiểm thử** | Kiểm thử vòng đời phiên đăng nhập và interceptor xác thực: Hydration khởi động khi localStorage có token hợp lệ: gọi GET /api/auth/me và set user. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite dev/preview build qua API Gateway (:8080) hoặc MSW/axios mock cô lập; localStorage sạch trước mỗi case; cookie HttpOnly refresh token bật withCredentials: true; viewport chuẩn 1280x800 (và 360x800 cho responsive). |
| 6 | **Các bước thực hiện** | 1. Thiết lập localStorage và mock API theo dữ liệu kiểm thử.<br>2. Thực hiện thao tác tương ứng (tải trang / gọi API / đăng xuất).<br>3. Xác minh network calls, localStorage và trạng thái UI. |
| 7 | **Dữ liệu để kiểm thử** | localStorage.jamesthew_token='VALID_JWT'; GET /auth/me -> 200 |
| 8 | **Kết quả mong đợi** | loading chuyển true -> false; isAuthenticated=true; Navbar hiện UserMenu thay vì nút Sign In. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu AuthContext.jsx, api.js L45-105, Navbar/UserMenu.jsx. |

### 137. UI-LOGIN-0137 — Hydration khởi động khi localStorage trống: không gọi GET /api/auth/me [UI-LOGIN-0137]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 137 |
| 2 | **ID/Mã kiểm thử** | UI-LOGIN-0137 |
| 3 | **Tên kiểm thử** | Hydration khởi động khi localStorage trống: không gọi GET /api/auth/me [UI-LOGIN-0137] |
| 4 | **Mô tả kiểm thử** | Kiểm thử vòng đời phiên đăng nhập và interceptor xác thực: Hydration khởi động khi localStorage trống: không gọi GET /api/auth/me. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite dev/preview build qua API Gateway (:8080) hoặc MSW/axios mock cô lập; localStorage sạch trước mỗi case; cookie HttpOnly refresh token bật withCredentials: true; viewport chuẩn 1280x800 (và 360x800 cho responsive). |
| 6 | **Các bước thực hiện** | 1. Thiết lập localStorage và mock API theo dữ liệu kiểm thử.<br>2. Thực hiện thao tác tương ứng (tải trang / gọi API / đăng xuất).<br>3. Xác minh network calls, localStorage và trạng thái UI. |
| 7 | **Dữ liệu để kiểm thử** | localStorage trống khi boot ứng dụng (kiểm tra /auth/me) |
| 8 | **Kết quả mong đợi** | Không phát sinh request /auth/me; loading=false ngay; isAuthenticated=false. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu AuthContext.jsx, api.js L45-105, Navbar/UserMenu.jsx. |

### 138. UI-LOGIN-0138 — Hydration khi /api/auth/me trả { success: false } [UI-LOGIN-0138]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 138 |
| 2 | **ID/Mã kiểm thử** | UI-LOGIN-0138 |
| 3 | **Tên kiểm thử** | Hydration khi /api/auth/me trả { success: false } [UI-LOGIN-0138] |
| 4 | **Mô tả kiểm thử** | Kiểm thử vòng đời phiên đăng nhập và interceptor xác thực: Hydration khi /api/auth/me trả { success: false }. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite dev/preview build qua API Gateway (:8080) hoặc MSW/axios mock cô lập; localStorage sạch trước mỗi case; cookie HttpOnly refresh token bật withCredentials: true; viewport chuẩn 1280x800 (và 360x800 cho responsive). |
| 6 | **Các bước thực hiện** | 1. Thiết lập localStorage và mock API theo dữ liệu kiểm thử.<br>2. Thực hiện thao tác tương ứng (tải trang / gọi API / đăng xuất).<br>3. Xác minh network calls, localStorage và trạng thái UI. |
| 7 | **Dữ liệu để kiểm thử** | token='STALE'; /auth/me -> 200 {success:false} |
| 8 | **Kết quả mong đợi** | Gọi logout(): xóa jamesthew_token khỏi localStorage, user=null, token=null. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu AuthContext.jsx, api.js L45-105, Navbar/UserMenu.jsx. |

### 139. UI-LOGIN-0139 — Hydration khi /api/auth/me trả 401 và refresh-token thất bại [UI-LOGIN-0139]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 139 |
| 2 | **ID/Mã kiểm thử** | UI-LOGIN-0139 |
| 3 | **Tên kiểm thử** | Hydration khi /api/auth/me trả 401 và refresh-token thất bại [UI-LOGIN-0139] |
| 4 | **Mô tả kiểm thử** | Kiểm thử vòng đời phiên đăng nhập và interceptor xác thực: Hydration khi /api/auth/me trả 401 và refresh-token thất bại. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite dev/preview build qua API Gateway (:8080) hoặc MSW/axios mock cô lập; localStorage sạch trước mỗi case; cookie HttpOnly refresh token bật withCredentials: true; viewport chuẩn 1280x800 (và 360x800 cho responsive). |
| 6 | **Các bước thực hiện** | 1. Thiết lập localStorage và mock API theo dữ liệu kiểm thử.<br>2. Thực hiện thao tác tương ứng (tải trang / gọi API / đăng xuất).<br>3. Xác minh network calls, localStorage và trạng thái UI. |
| 7 | **Dữ liệu để kiểm thử** | token='EXPIRED'; /auth/me -> 401; /refresh-token -> 401 |
| 8 | **Kết quả mong đợi** | Interceptor xóa localStorage, catch gọi logout(), người dùng trở về Guest không crash. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu AuthContext.jsx, api.js L45-105, Navbar/UserMenu.jsx. |

### 140. UI-LOGIN-0140 — Hydration khi /api/auth/me trả 401 nhưng silent refresh-token thành công [UI-LOGIN-0140]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 140 |
| 2 | **ID/Mã kiểm thử** | UI-LOGIN-0140 |
| 3 | **Tên kiểm thử** | Hydration khi /api/auth/me trả 401 nhưng silent refresh-token thành công [UI-LOGIN-0140] |
| 4 | **Mô tả kiểm thử** | Kiểm thử vòng đời phiên đăng nhập và interceptor xác thực: Hydration khi /api/auth/me trả 401 nhưng silent refresh-token thành công. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite dev/preview build qua API Gateway (:8080) hoặc MSW/axios mock cô lập; localStorage sạch trước mỗi case; cookie HttpOnly refresh token bật withCredentials: true; viewport chuẩn 1280x800 (và 360x800 cho responsive). |
| 6 | **Các bước thực hiện** | 1. Thiết lập localStorage và mock API theo dữ liệu kiểm thử.<br>2. Thực hiện thao tác tương ứng (tải trang / gọi API / đăng xuất).<br>3. Xác minh network calls, localStorage và trạng thái UI. |
| 7 | **Dữ liệu để kiểm thử** | token='EXPIRED'; /refresh-token -> 200 {token:'NEW_JWT'}; retry /auth/me -> 200 |
| 8 | **Kết quả mong đợi** | Interceptor cập nhật jamesthew_token='NEW_JWT' và retry /auth/me thành công; user vẫn đăng nhập liền mạch. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu AuthContext.jsx, api.js L45-105, Navbar/UserMenu.jsx. |

### 141. UI-LOGIN-0141 — Hydration khi mạng offline (/auth/me lỗi 503/Network Error) [UI-LOGIN-0141]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 141 |
| 2 | **ID/Mã kiểm thử** | UI-LOGIN-0141 |
| 3 | **Tên kiểm thử** | Hydration khi mạng offline (/auth/me lỗi 503/Network Error) [UI-LOGIN-0141] |
| 4 | **Mô tả kiểm thử** | Kiểm thử vòng đời phiên đăng nhập và interceptor xác thực: Hydration khi mạng offline (/auth/me lỗi 503/Network Error). |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite dev/preview build qua API Gateway (:8080) hoặc MSW/axios mock cô lập; localStorage sạch trước mỗi case; cookie HttpOnly refresh token bật withCredentials: true; viewport chuẩn 1280x800 (và 360x800 cho responsive). |
| 6 | **Các bước thực hiện** | 1. Thiết lập localStorage và mock API theo dữ liệu kiểm thử.<br>2. Thực hiện thao tác tương ứng (tải trang / gọi API / đăng xuất).<br>3. Xác minh network calls, localStorage và trạng thái UI. |
| 7 | **Dữ liệu để kiểm thử** | token='VALID'; /auth/me -> Network Error |
| 8 | **Kết quả mong đợi** | Kiểm toán: AuthContext catch mọi lỗi và gọi logout() xóa token ngay cả khi chỉ mất mạng tạm thời — ghi nhận hành vi hiện tại. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu AuthContext.jsx, api.js L45-105, Navbar/UserMenu.jsx. |

### 142. UI-LOGIN-0142 — Request interceptor tự động gắn header Authorization: Bearer <token> cho mọi API gọi qua api.js [UI-LOGIN-0142]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 142 |
| 2 | **ID/Mã kiểm thử** | UI-LOGIN-0142 |
| 3 | **Tên kiểm thử** | Request interceptor tự động gắn header Authorization: Bearer <token> cho mọi API gọi qua api.js [UI-LOGIN-0142] |
| 4 | **Mô tả kiểm thử** | Kiểm thử vòng đời phiên đăng nhập và interceptor xác thực: Request interceptor tự động gắn header Authorization: Bearer <token> cho mọi API gọi qua api.js. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite dev/preview build qua API Gateway (:8080) hoặc MSW/axios mock cô lập; localStorage sạch trước mỗi case; cookie HttpOnly refresh token bật withCredentials: true; viewport chuẩn 1280x800 (và 360x800 cho responsive). |
| 6 | **Các bước thực hiện** | 1. Thiết lập localStorage và mock API theo dữ liệu kiểm thử.<br>2. Thực hiện thao tác tương ứng (tải trang / gọi API / đăng xuất).<br>3. Xác minh network calls, localStorage và trạng thái UI. |
| 7 | **Dữ liệu để kiểm thử** | localStorage.jamesthew_token='JWT_ABC' |
| 8 | **Kết quả mong đợi** | Header Authorization='Bearer JWT_ABC' có mặt trên GET /users/profile, POST /recipes, v.v. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu AuthContext.jsx, api.js L45-105, Navbar/UserMenu.jsx. |

### 143. UI-LOGIN-0143 — Request interceptor không gắn header Authorization khi localStorage không có token [UI-LOGIN-0143]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 143 |
| 2 | **ID/Mã kiểm thử** | UI-LOGIN-0143 |
| 3 | **Tên kiểm thử** | Request interceptor không gắn header Authorization khi localStorage không có token [UI-LOGIN-0143] |
| 4 | **Mô tả kiểm thử** | Kiểm thử vòng đời phiên đăng nhập và interceptor xác thực: Request interceptor không gắn header Authorization khi localStorage không có token. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite dev/preview build qua API Gateway (:8080) hoặc MSW/axios mock cô lập; localStorage sạch trước mỗi case; cookie HttpOnly refresh token bật withCredentials: true; viewport chuẩn 1280x800 (và 360x800 cho responsive). |
| 6 | **Các bước thực hiện** | 1. Thiết lập localStorage và mock API theo dữ liệu kiểm thử.<br>2. Thực hiện thao tác tương ứng (tải trang / gọi API / đăng xuất).<br>3. Xác minh network calls, localStorage và trạng thái UI. |
| 7 | **Dữ liệu để kiểm thử** | localStorage trống khi gọi API công khai GET /api/recipes |
| 8 | **Kết quả mong đợi** | Header Authorization không xuất hiện; request public hoạt động bình thường. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu AuthContext.jsx, api.js L45-105, Navbar/UserMenu.jsx. |

### 144. UI-LOGIN-0144 — axios instance bật withCredentials: true để gửi HttpOnly refresh cookie qua Gateway [UI-LOGIN-0144]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 144 |
| 2 | **ID/Mã kiểm thử** | UI-LOGIN-0144 |
| 3 | **Tên kiểm thử** | axios instance bật withCredentials: true để gửi HttpOnly refresh cookie qua Gateway [UI-LOGIN-0144] |
| 4 | **Mô tả kiểm thử** | Kiểm thử vòng đời phiên đăng nhập và interceptor xác thực: axios instance bật withCredentials: true để gửi HttpOnly refresh cookie qua Gateway. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite dev/preview build qua API Gateway (:8080) hoặc MSW/axios mock cô lập; localStorage sạch trước mỗi case; cookie HttpOnly refresh token bật withCredentials: true; viewport chuẩn 1280x800 (và 360x800 cho responsive). |
| 6 | **Các bước thực hiện** | 1. Thiết lập localStorage và mock API theo dữ liệu kiểm thử.<br>2. Thực hiện thao tác tương ứng (tải trang / gọi API / đăng xuất).<br>3. Xác minh network calls, localStorage và trạng thái UI. |
| 7 | **Dữ liệu để kiểm thử** | api.defaults.withCredentials |
| 8 | **Kết quả mong đợi** | Mọi request tới /api/* kèm credentials cookie phục vụ /auth/refresh-token. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu AuthContext.jsx, api.js L45-105, Navbar/UserMenu.jsx. |

### 145. UI-LOGIN-0145 — Silent refresh thành công trên API nghiệp vụ (GET /users/profile trả 401 lần 1) [UI-LOGIN-0145]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 145 |
| 2 | **ID/Mã kiểm thử** | UI-LOGIN-0145 |
| 3 | **Tên kiểm thử** | Silent refresh thành công trên API nghiệp vụ (GET /users/profile trả 401 lần 1) [UI-LOGIN-0145] |
| 4 | **Mô tả kiểm thử** | Kiểm thử vòng đời phiên đăng nhập và interceptor xác thực: Silent refresh thành công trên API nghiệp vụ (GET /users/profile trả 401 lần 1). |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite dev/preview build qua API Gateway (:8080) hoặc MSW/axios mock cô lập; localStorage sạch trước mỗi case; cookie HttpOnly refresh token bật withCredentials: true; viewport chuẩn 1280x800 (và 360x800 cho responsive). |
| 6 | **Các bước thực hiện** | 1. Thiết lập localStorage và mock API theo dữ liệu kiểm thử.<br>2. Thực hiện thao tác tương ứng (tải trang / gọi API / đăng xuất).<br>3. Xác minh network calls, localStorage và trạng thái UI. |
| 7 | **Dữ liệu để kiểm thử** | GET /users/profile -> 401; POST /auth/refresh-token -> 200; retry GET /users/profile -> 200 |
| 8 | **Kết quả mong đợi** | Người dùng không bị đá ra /login; dữ liệu profile tải thành công sau 1 lần retry duy nhất. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu AuthContext.jsx, api.js L45-105, Navbar/UserMenu.jsx. |

### 146. UI-LOGIN-0146 — Chống vòng lặp vô hạn: retry lần 2 vẫn trả 401 không kích hoạt refresh lại nhờ cờ _retry=true [UI-LOGIN-0146]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 146 |
| 2 | **ID/Mã kiểm thử** | UI-LOGIN-0146 |
| 3 | **Tên kiểm thử** | Chống vòng lặp vô hạn: retry lần 2 vẫn trả 401 không kích hoạt refresh lại nhờ cờ _retry=true [UI-LOGIN-0146] |
| 4 | **Mô tả kiểm thử** | Kiểm thử vòng đời phiên đăng nhập và interceptor xác thực: Chống vòng lặp vô hạn: retry lần 2 vẫn trả 401 không kích hoạt refresh lại nhờ cờ _retry=true. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite dev/preview build qua API Gateway (:8080) hoặc MSW/axios mock cô lập; localStorage sạch trước mỗi case; cookie HttpOnly refresh token bật withCredentials: true; viewport chuẩn 1280x800 (và 360x800 cho responsive). |
| 6 | **Các bước thực hiện** | 1. Thiết lập localStorage và mock API theo dữ liệu kiểm thử.<br>2. Thực hiện thao tác tương ứng (tải trang / gọi API / đăng xuất).<br>3. Xác minh network calls, localStorage và trạng thái UI. |
| 7 | **Dữ liệu để kiểm thử** | GET /users/profile -> 401 cả 2 lần |
| 8 | **Kết quả mong đợi** | Chỉ gọi POST /auth/refresh-token đúng 1 lần; lần 2 reject về caller. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu AuthContext.jsx, api.js L45-105, Navbar/UserMenu.jsx. |

### 147. UI-LOGIN-0147 — Không kích hoạt silent refresh cho endpoint /auth/login khi trả 401 [UI-LOGIN-0147]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 147 |
| 2 | **ID/Mã kiểm thử** | UI-LOGIN-0147 |
| 3 | **Tên kiểm thử** | Không kích hoạt silent refresh cho endpoint /auth/login khi trả 401 [UI-LOGIN-0147] |
| 4 | **Mô tả kiểm thử** | Kiểm thử vòng đời phiên đăng nhập và interceptor xác thực: Không kích hoạt silent refresh cho endpoint /auth/login khi trả 401. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite dev/preview build qua API Gateway (:8080) hoặc MSW/axios mock cô lập; localStorage sạch trước mỗi case; cookie HttpOnly refresh token bật withCredentials: true; viewport chuẩn 1280x800 (và 360x800 cho responsive). |
| 6 | **Các bước thực hiện** | 1. Thiết lập localStorage và mock API theo dữ liệu kiểm thử.<br>2. Thực hiện thao tác tương ứng (tải trang / gọi API / đăng xuất).<br>3. Xác minh network calls, localStorage và trạng thái UI. |
| 7 | **Dữ liệu để kiểm thử** | POST /auth/login -> 401 |
| 8 | **Kết quả mong đợi** | isAuthEndpoint=true nên bỏ qua interceptor refresh và trả thẳng lỗi 401 cho LoginPage. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu AuthContext.jsx, api.js L45-105, Navbar/UserMenu.jsx. |

### 148. UI-LOGIN-0148 — Không kích hoạt silent refresh cho endpoint /auth/register khi trả 401 [UI-LOGIN-0148]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 148 |
| 2 | **ID/Mã kiểm thử** | UI-LOGIN-0148 |
| 3 | **Tên kiểm thử** | Không kích hoạt silent refresh cho endpoint /auth/register khi trả 401 [UI-LOGIN-0148] |
| 4 | **Mô tả kiểm thử** | Kiểm thử vòng đời phiên đăng nhập và interceptor xác thực: Không kích hoạt silent refresh cho endpoint /auth/register khi trả 401. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite dev/preview build qua API Gateway (:8080) hoặc MSW/axios mock cô lập; localStorage sạch trước mỗi case; cookie HttpOnly refresh token bật withCredentials: true; viewport chuẩn 1280x800 (và 360x800 cho responsive). |
| 6 | **Các bước thực hiện** | 1. Thiết lập localStorage và mock API theo dữ liệu kiểm thử.<br>2. Thực hiện thao tác tương ứng (tải trang / gọi API / đăng xuất).<br>3. Xác minh network calls, localStorage và trạng thái UI. |
| 7 | **Dữ liệu để kiểm thử** | POST /auth/register -> 401 |
| 8 | **Kết quả mong đợi** | Bỏ qua interceptor refresh, trả thẳng lỗi cho RegisterPage. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu AuthContext.jsx, api.js L45-105, Navbar/UserMenu.jsx. |

### 149. UI-LOGIN-0149 — Không kích hoạt silent refresh cho endpoint /auth/refresh-token khi trả 401 [UI-LOGIN-0149]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 149 |
| 2 | **ID/Mã kiểm thử** | UI-LOGIN-0149 |
| 3 | **Tên kiểm thử** | Không kích hoạt silent refresh cho endpoint /auth/refresh-token khi trả 401 [UI-LOGIN-0149] |
| 4 | **Mô tả kiểm thử** | Kiểm thử vòng đời phiên đăng nhập và interceptor xác thực: Không kích hoạt silent refresh cho endpoint /auth/refresh-token khi trả 401. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite dev/preview build qua API Gateway (:8080) hoặc MSW/axios mock cô lập; localStorage sạch trước mỗi case; cookie HttpOnly refresh token bật withCredentials: true; viewport chuẩn 1280x800 (và 360x800 cho responsive). |
| 6 | **Các bước thực hiện** | 1. Thiết lập localStorage và mock API theo dữ liệu kiểm thử.<br>2. Thực hiện thao tác tương ứng (tải trang / gọi API / đăng xuất).<br>3. Xác minh network calls, localStorage và trạng thái UI. |
| 7 | **Dữ liệu để kiểm thử** | POST /auth/refresh-token -> 401 |
| 8 | **Kết quả mong đợi** | Không tự đệ quy gọi refresh-token; xóa localStorage.jamesthew_token và reject. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu AuthContext.jsx, api.js L45-105, Navbar/UserMenu.jsx. |

### 150. UI-LOGIN-0150 — Không kích hoạt silent refresh cho endpoint /auth/logout khi trả 401 [UI-LOGIN-0150]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 150 |
| 2 | **ID/Mã kiểm thử** | UI-LOGIN-0150 |
| 3 | **Tên kiểm thử** | Không kích hoạt silent refresh cho endpoint /auth/logout khi trả 401 [UI-LOGIN-0150] |
| 4 | **Mô tả kiểm thử** | Kiểm thử vòng đời phiên đăng nhập và interceptor xác thực: Không kích hoạt silent refresh cho endpoint /auth/logout khi trả 401. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite dev/preview build qua API Gateway (:8080) hoặc MSW/axios mock cô lập; localStorage sạch trước mỗi case; cookie HttpOnly refresh token bật withCredentials: true; viewport chuẩn 1280x800 (và 360x800 cho responsive). |
| 6 | **Các bước thực hiện** | 1. Thiết lập localStorage và mock API theo dữ liệu kiểm thử.<br>2. Thực hiện thao tác tương ứng (tải trang / gọi API / đăng xuất).<br>3. Xác minh network calls, localStorage và trạng thái UI. |
| 7 | **Dữ liệu để kiểm thử** | POST /auth/logout -> 401 |
| 8 | **Kết quả mong đợi** | Bỏ qua interceptor refresh để không cản trở quá trình đăng xuất. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu AuthContext.jsx, api.js L45-105, Navbar/UserMenu.jsx. |

### 151. UI-LOGIN-0151 — Hàng đợi đồng thời (refreshTokenPromise single-flight): 5 request song song cùng nhận 401 [UI-LOGIN-0151]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 151 |
| 2 | **ID/Mã kiểm thử** | UI-LOGIN-0151 |
| 3 | **Tên kiểm thử** | Hàng đợi đồng thời (refreshTokenPromise single-flight): 5 request song song cùng nhận 401 [UI-LOGIN-0151] |
| 4 | **Mô tả kiểm thử** | Kiểm thử vòng đời phiên đăng nhập và interceptor xác thực: Hàng đợi đồng thời (refreshTokenPromise single-flight): 5 request song song cùng nhận 401. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite dev/preview build qua API Gateway (:8080) hoặc MSW/axios mock cô lập; localStorage sạch trước mỗi case; cookie HttpOnly refresh token bật withCredentials: true; viewport chuẩn 1280x800 (và 360x800 cho responsive). |
| 6 | **Các bước thực hiện** | 1. Thiết lập localStorage và mock API theo dữ liệu kiểm thử.<br>2. Thực hiện thao tác tương ứng (tải trang / gọi API / đăng xuất).<br>3. Xác minh network calls, localStorage và trạng thái UI. |
| 7 | **Dữ liệu để kiểm thử** | 5 API call song song -> đều 401; /refresh-token trễ 300ms -> 200 |
| 8 | **Kết quả mong đợi** | Chỉ phát sinh ĐÚNG 1 request POST /api/auth/refresh-token; cả 5 request gốc đều chờ promise chung và retry thành công với token mới. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu AuthContext.jsx, api.js L45-105, Navbar/UserMenu.jsx. |

### 152. UI-LOGIN-0152 — Giải phóng refreshTokenPromise trong khối finally sau khi refresh thành công [UI-LOGIN-0152]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 152 |
| 2 | **ID/Mã kiểm thử** | UI-LOGIN-0152 |
| 3 | **Tên kiểm thử** | Giải phóng refreshTokenPromise trong khối finally sau khi refresh thành công [UI-LOGIN-0152] |
| 4 | **Mô tả kiểm thử** | Kiểm thử vòng đời phiên đăng nhập và interceptor xác thực: Giải phóng refreshTokenPromise trong khối finally sau khi refresh thành công. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite dev/preview build qua API Gateway (:8080) hoặc MSW/axios mock cô lập; localStorage sạch trước mỗi case; cookie HttpOnly refresh token bật withCredentials: true; viewport chuẩn 1280x800 (và 360x800 cho responsive). |
| 6 | **Các bước thực hiện** | 1. Thiết lập localStorage và mock API theo dữ liệu kiểm thử.<br>2. Thực hiện thao tác tương ứng (tải trang / gọi API / đăng xuất).<br>3. Xác minh network calls, localStorage và trạng thái UI. |
| 7 | **Dữ liệu để kiểm thử** | Refresh đợt 1 xong -> đợt 2 gặp 401 sau 15 phút |
| 8 | **Kết quả mong đợi** | refreshTokenPromise được reset về null trong finally nên đợt 2 có thể refresh bình thường. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu AuthContext.jsx, api.js L45-105, Navbar/UserMenu.jsx. |

### 153. UI-LOGIN-0153 — Giải phóng refreshTokenPromise trong khối finally sau khi refresh thất bại [UI-LOGIN-0153]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 153 |
| 2 | **ID/Mã kiểm thử** | UI-LOGIN-0153 |
| 3 | **Tên kiểm thử** | Giải phóng refreshTokenPromise trong khối finally sau khi refresh thất bại [UI-LOGIN-0153] |
| 4 | **Mô tả kiểm thử** | Kiểm thử vòng đời phiên đăng nhập và interceptor xác thực: Giải phóng refreshTokenPromise trong khối finally sau khi refresh thất bại. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite dev/preview build qua API Gateway (:8080) hoặc MSW/axios mock cô lập; localStorage sạch trước mỗi case; cookie HttpOnly refresh token bật withCredentials: true; viewport chuẩn 1280x800 (và 360x800 cho responsive). |
| 6 | **Các bước thực hiện** | 1. Thiết lập localStorage và mock API theo dữ liệu kiểm thử.<br>2. Thực hiện thao tác tương ứng (tải trang / gọi API / đăng xuất).<br>3. Xác minh network calls, localStorage và trạng thái UI. |
| 7 | **Dữ liệu để kiểm thử** | Refresh đợt 1 lỗi 401 -> user login lại -> đợt 2 gặp 401 |
| 8 | **Kết quả mong đợi** | refreshTokenPromise được reset về null nên không kẹt vĩnh viễn ở promise rejected. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu AuthContext.jsx, api.js L45-105, Navbar/UserMenu.jsx. |

### 154. UI-LOGIN-0154 — Refresh-token trả HTTP 200 nhưng { success: false } hoặc thiếu data.token [UI-LOGIN-0154]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 154 |
| 2 | **ID/Mã kiểm thử** | UI-LOGIN-0154 |
| 3 | **Tên kiểm thử** | Refresh-token trả HTTP 200 nhưng { success: false } hoặc thiếu data.token [UI-LOGIN-0154] |
| 4 | **Mô tả kiểm thử** | Kiểm thử vòng đời phiên đăng nhập và interceptor xác thực: Refresh-token trả HTTP 200 nhưng { success: false } hoặc thiếu data.token. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite dev/preview build qua API Gateway (:8080) hoặc MSW/axios mock cô lập; localStorage sạch trước mỗi case; cookie HttpOnly refresh token bật withCredentials: true; viewport chuẩn 1280x800 (và 360x800 cho responsive). |
| 6 | **Các bước thực hiện** | 1. Thiết lập localStorage và mock API theo dữ liệu kiểm thử.<br>2. Thực hiện thao tác tương ứng (tải trang / gọi API / đăng xuất).<br>3. Xác minh network calls, localStorage và trạng thái UI. |
| 7 | **Dữ liệu để kiểm thử** | POST /auth/refresh-token -> 200 {success:true, data:{}} |
| 8 | **Kết quả mong đợi** | Throw 'Refresh failed', xóa localStorage.jamesthew_token và reject request gốc. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu AuthContext.jsx, api.js L45-105, Navbar/UserMenu.jsx. |

### 155. UI-LOGIN-0155 — Kiểm toán bảo mật AuthContext.logout(): không gọi POST /api/auth/logout lên server [UI-LOGIN-0155]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 155 |
| 2 | **ID/Mã kiểm thử** | UI-LOGIN-0155 |
| 3 | **Tên kiểm thử** | Kiểm toán bảo mật AuthContext.logout(): không gọi POST /api/auth/logout lên server [UI-LOGIN-0155] |
| 4 | **Mô tả kiểm thử** | Kiểm thử vòng đời phiên đăng nhập và interceptor xác thực: Kiểm toán bảo mật AuthContext.logout(): không gọi POST /api/auth/logout lên server. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite dev/preview build qua API Gateway (:8080) hoặc MSW/axios mock cô lập; localStorage sạch trước mỗi case; cookie HttpOnly refresh token bật withCredentials: true; viewport chuẩn 1280x800 (và 360x800 cho responsive). |
| 6 | **Các bước thực hiện** | 1. Thiết lập localStorage và mock API theo dữ liệu kiểm thử.<br>2. Thực hiện thao tác tương ứng (tải trang / gọi API / đăng xuất).<br>3. Xác minh network calls, localStorage và trạng thái UI. |
| 7 | **Dữ liệu để kiểm thử** | User nhấn Sign Out trong UserMenu |
| 8 | **Kết quả mong đợi** | Kiểm toán Senior QA: AuthContext.jsx L57-63 chỉ gọi unregisterCurrentWebPushToken và xóa localStorage.jamesthew_token mà KHÔNG gọi POST /api/auth/logout để thu hồi HttpOnly refresh cookie trên server! |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu AuthContext.jsx, api.js L45-105, Navbar/UserMenu.jsx. |

### 156. UI-LOGIN-0156 — Kiểm toán đồng bộ state: api.js xóa localStorage khi refresh thất bại nhưng AuthContext.user chưa tự reset [UI-LOGIN-0156]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 156 |
| 2 | **ID/Mã kiểm thử** | UI-LOGIN-0156 |
| 3 | **Tên kiểm thử** | Kiểm toán đồng bộ state: api.js xóa localStorage khi refresh thất bại nhưng AuthContext.user chưa tự reset [UI-LOGIN-0156] |
| 4 | **Mô tả kiểm thử** | Kiểm thử vòng đời phiên đăng nhập và interceptor xác thực: Kiểm toán đồng bộ state: api.js xóa localStorage khi refresh thất bại nhưng AuthContext.user chưa tự reset. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite dev/preview build qua API Gateway (:8080) hoặc MSW/axios mock cô lập; localStorage sạch trước mỗi case; cookie HttpOnly refresh token bật withCredentials: true; viewport chuẩn 1280x800 (và 360x800 cho responsive). |
| 6 | **Các bước thực hiện** | 1. Thiết lập localStorage và mock API theo dữ liệu kiểm thử.<br>2. Thực hiện thao tác tương ứng (tải trang / gọi API / đăng xuất).<br>3. Xác minh network calls, localStorage và trạng thái UI. |
| 7 | **Dữ liệu để kiểm thử** | Đang ở /recipes -> gọi API 401 -> refresh fail -> localStorage bị xóa |
| 8 | **Kết quả mong đợi** | Kiểm toán Senior QA: api.js L99 xóa localStorage nhưng không phát event cho AuthContext, nên UI Navbar có thể vẫn hiển thị UserMenu cho đến khi F5. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu AuthContext.jsx, api.js L45-105, Navbar/UserMenu.jsx. |

### 157. UI-LOGIN-0157 — Kiểm toán dư thừa request: sau login() gọi setToken(jwtToken) kích hoạt lại useEffect([token]) gọi thừa GET /api/auth/me [UI-LOGIN-0157]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 157 |
| 2 | **ID/Mã kiểm thử** | UI-LOGIN-0157 |
| 3 | **Tên kiểm thử** | Kiểm toán dư thừa request: sau login() gọi setToken(jwtToken) kích hoạt lại useEffect([token]) gọi thừa GET /api/auth/me [UI-LOGIN-0157] |
| 4 | **Mô tả kiểm thử** | Kiểm thử vòng đời phiên đăng nhập và interceptor xác thực: Kiểm toán dư thừa request: sau login() gọi setToken(jwtToken) kích hoạt lại useEffect([token]) gọi thừa GET /api/auth/me. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite dev/preview build qua API Gateway (:8080) hoặc MSW/axios mock cô lập; localStorage sạch trước mỗi case; cookie HttpOnly refresh token bật withCredentials: true; viewport chuẩn 1280x800 (và 360x800 cho responsive). |
| 6 | **Các bước thực hiện** | 1. Thiết lập localStorage và mock API theo dữ liệu kiểm thử.<br>2. Thực hiện thao tác tương ứng (tải trang / gọi API / đăng xuất).<br>3. Xác minh network calls, localStorage và trạng thái UI. |
| 7 | **Dữ liệu để kiểm thử** | POST /auth/login -> 200 {token, user} |
| 8 | **Kết quả mong đợi** | Kiểm toán Senior QA: AuthContext.jsx L31 phụ thuộc [token], khiến ngay sau login() thành công lại bắn thêm 1 request GET /api/auth/me không cần thiết. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu AuthContext.jsx, api.js L45-105, Navbar/UserMenu.jsx. |

### 158. UI-LOGIN-0158 — Logout gọi unregisterCurrentWebPushToken(activeToken) với token trước khi xóa localStorage [UI-LOGIN-0158]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 158 |
| 2 | **ID/Mã kiểm thử** | UI-LOGIN-0158 |
| 3 | **Tên kiểm thử** | Logout gọi unregisterCurrentWebPushToken(activeToken) với token trước khi xóa localStorage [UI-LOGIN-0158] |
| 4 | **Mô tả kiểm thử** | Kiểm thử vòng đời phiên đăng nhập và interceptor xác thực: Logout gọi unregisterCurrentWebPushToken(activeToken) với token trước khi xóa localStorage. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite dev/preview build qua API Gateway (:8080) hoặc MSW/axios mock cô lập; localStorage sạch trước mỗi case; cookie HttpOnly refresh token bật withCredentials: true; viewport chuẩn 1280x800 (và 360x800 cho responsive). |
| 6 | **Các bước thực hiện** | 1. Thiết lập localStorage và mock API theo dữ liệu kiểm thử.<br>2. Thực hiện thao tác tương ứng (tải trang / gọi API / đăng xuất).<br>3. Xác minh network calls, localStorage và trạng thái UI. |
| 7 | **Dữ liệu để kiểm thử** | Có cả jamesthew_token và jamesthew_fcm_token trong localStorage |
| 8 | **Kết quả mong đợi** | Truyền activeToken vào DELETE /api/notifications/device-tokens trước khi localStorage.removeItem('jamesthew_token'). |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu AuthContext.jsx, api.js L45-105, Navbar/UserMenu.jsx. |

### 159. UI-LOGIN-0159 — Logout khi chưa từng bật Web Push (không có jamesthew_fcm_token) [UI-LOGIN-0159]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 159 |
| 2 | **ID/Mã kiểm thử** | UI-LOGIN-0159 |
| 3 | **Tên kiểm thử** | Logout khi chưa từng bật Web Push (không có jamesthew_fcm_token) [UI-LOGIN-0159] |
| 4 | **Mô tả kiểm thử** | Kiểm thử vòng đời phiên đăng nhập và interceptor xác thực: Logout khi chưa từng bật Web Push (không có jamesthew_fcm_token). |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite dev/preview build qua API Gateway (:8080) hoặc MSW/axios mock cô lập; localStorage sạch trước mỗi case; cookie HttpOnly refresh token bật withCredentials: true; viewport chuẩn 1280x800 (và 360x800 cho responsive). |
| 6 | **Các bước thực hiện** | 1. Thiết lập localStorage và mock API theo dữ liệu kiểm thử.<br>2. Thực hiện thao tác tương ứng (tải trang / gọi API / đăng xuất).<br>3. Xác minh network calls, localStorage và trạng thái UI. |
| 7 | **Dữ liệu để kiểm thử** | Chỉ có jamesthew_token |
| 8 | **Kết quả mong đợi** | unregisterCurrentWebPushToken thoát êm, không gọi DELETE device-tokens; logout hoàn tất tức thì. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu AuthContext.jsx, api.js L45-105, Navbar/UserMenu.jsx. |

### 160. UI-LOGIN-0160 — useAuth() gọi ngoài <AuthProvider> ném Error tường minh [UI-LOGIN-0160]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 160 |
| 2 | **ID/Mã kiểm thử** | UI-LOGIN-0160 |
| 3 | **Tên kiểm thử** | useAuth() gọi ngoài <AuthProvider> ném Error tường minh [UI-LOGIN-0160] |
| 4 | **Mô tả kiểm thử** | Kiểm thử vòng đời phiên đăng nhập và interceptor xác thực: useAuth() gọi ngoài <AuthProvider> ném Error tường minh. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite dev/preview build qua API Gateway (:8080) hoặc MSW/axios mock cô lập; localStorage sạch trước mỗi case; cookie HttpOnly refresh token bật withCredentials: true; viewport chuẩn 1280x800 (và 360x800 cho responsive). |
| 6 | **Các bước thực hiện** | 1. Thiết lập localStorage và mock API theo dữ liệu kiểm thử.<br>2. Thực hiện thao tác tương ứng (tải trang / gọi API / đăng xuất).<br>3. Xác minh network calls, localStorage và trạng thái UI. |
| 7 | **Dữ liệu để kiểm thử** | Render component gọi useAuth() không bọc AuthProvider |
| 8 | **Kết quả mong đợi** | Ném Error('useAuth must be used within an AuthProvider'). |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu AuthContext.jsx, api.js L45-105, Navbar/UserMenu.jsx. |

### 161. UI-LOGIN-0161 — useOptionalAuth() gọi ngoài <AuthProvider> trả fallback Guest an toàn [UI-LOGIN-0161]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 161 |
| 2 | **ID/Mã kiểm thử** | UI-LOGIN-0161 |
| 3 | **Tên kiểm thử** | useOptionalAuth() gọi ngoài <AuthProvider> trả fallback Guest an toàn [UI-LOGIN-0161] |
| 4 | **Mô tả kiểm thử** | Kiểm thử vòng đời phiên đăng nhập và interceptor xác thực: useOptionalAuth() gọi ngoài <AuthProvider> trả fallback Guest an toàn. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite dev/preview build qua API Gateway (:8080) hoặc MSW/axios mock cô lập; localStorage sạch trước mỗi case; cookie HttpOnly refresh token bật withCredentials: true; viewport chuẩn 1280x800 (và 360x800 cho responsive). |
| 6 | **Các bước thực hiện** | 1. Thiết lập localStorage và mock API theo dữ liệu kiểm thử.<br>2. Thực hiện thao tác tương ứng (tải trang / gọi API / đăng xuất).<br>3. Xác minh network calls, localStorage và trạng thái UI. |
| 7 | **Dữ liệu để kiểm thử** | Render component gọi useOptionalAuth() không bọc AuthProvider |
| 8 | **Kết quả mong đợi** | Trả về object { user: null, isAuthenticated: false, isAdmin: false, isMember: false, isChef: false, loading: false }. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu AuthContext.jsx, api.js L45-105, Navbar/UserMenu.jsx. |

### 162. UI-LOGIN-0162 — refreshUser() cập nhật lại thông tin user mới nhất mà không văng lỗi khi mạng chập chờn [UI-LOGIN-0162]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 162 |
| 2 | **ID/Mã kiểm thử** | UI-LOGIN-0162 |
| 3 | **Tên kiểm thử** | refreshUser() cập nhật lại thông tin user mới nhất mà không văng lỗi khi mạng chập chờn [UI-LOGIN-0162] |
| 4 | **Mô tả kiểm thử** | Kiểm thử vòng đời phiên đăng nhập và interceptor xác thực: refreshUser() cập nhật lại thông tin user mới nhất mà không văng lỗi khi mạng chập chờn. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite dev/preview build qua API Gateway (:8080) hoặc MSW/axios mock cô lập; localStorage sạch trước mỗi case; cookie HttpOnly refresh token bật withCredentials: true; viewport chuẩn 1280x800 (và 360x800 cho responsive). |
| 6 | **Các bước thực hiện** | 1. Thiết lập localStorage và mock API theo dữ liệu kiểm thử.<br>2. Thực hiện thao tác tương ứng (tải trang / gọi API / đăng xuất).<br>3. Xác minh network calls, localStorage và trạng thái UI. |
| 7 | **Dữ liệu để kiểm thử** | Gọi refreshUser() khi /auth/me trả 200 rồi 500 |
| 8 | **Kết quả mong đợi** | 200 cập nhật setUser; 500 bị bỏ qua êm ái, không làm mất session hiện tại. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu AuthContext.jsx, api.js L45-105, Navbar/UserMenu.jsx. |

### 163. UI-LOGIN-0163 — updateUser(partial) trộn trường mới vào user hiện có và giữ nguyên null khi chưa đăng nhập [UI-LOGIN-0163]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 163 |
| 2 | **ID/Mã kiểm thử** | UI-LOGIN-0163 |
| 3 | **Tên kiểm thử** | updateUser(partial) trộn trường mới vào user hiện có và giữ nguyên null khi chưa đăng nhập [UI-LOGIN-0163] |
| 4 | **Mô tả kiểm thử** | Kiểm thử vòng đời phiên đăng nhập và interceptor xác thực: updateUser(partial) trộn trường mới vào user hiện có và giữ nguyên null khi chưa đăng nhập. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite dev/preview build qua API Gateway (:8080) hoặc MSW/axios mock cô lập; localStorage sạch trước mỗi case; cookie HttpOnly refresh token bật withCredentials: true; viewport chuẩn 1280x800 (và 360x800 cho responsive). |
| 6 | **Các bước thực hiện** | 1. Thiết lập localStorage và mock API theo dữ liệu kiểm thử.<br>2. Thực hiện thao tác tương ứng (tải trang / gọi API / đăng xuất).<br>3. Xác minh network calls, localStorage và trạng thái UI. |
| 7 | **Dữ liệu để kiểm thử** | updateUser({ fullName: 'New Name' }) khi user!=null và khi user==null |
| 8 | **Kết quả mong đợi** | Khi đã login chỉ cập nhật fullName; khi user==null vẫn giữ null. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu AuthContext.jsx, api.js L45-105, Navbar/UserMenu.jsx. |

### 164. UI-LOGIN-0164 — Navbar UserMenu hiển thị đúng các liên kết theo role (MEMBER vs CHEF vs ADMIN) [UI-LOGIN-0164]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 164 |
| 2 | **ID/Mã kiểm thử** | UI-LOGIN-0164 |
| 3 | **Tên kiểm thử** | Navbar UserMenu hiển thị đúng các liên kết theo role (MEMBER vs CHEF vs ADMIN) [UI-LOGIN-0164] |
| 4 | **Mô tả kiểm thử** | Kiểm thử vòng đời phiên đăng nhập và interceptor xác thực: Navbar UserMenu hiển thị đúng các liên kết theo role (MEMBER vs CHEF vs ADMIN). |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite dev/preview build qua API Gateway (:8080) hoặc MSW/axios mock cô lập; localStorage sạch trước mỗi case; cookie HttpOnly refresh token bật withCredentials: true; viewport chuẩn 1280x800 (và 360x800 cho responsive). |
| 6 | **Các bước thực hiện** | 1. Thiết lập localStorage và mock API theo dữ liệu kiểm thử.<br>2. Thực hiện thao tác tương ứng (tải trang / gọi API / đăng xuất).<br>3. Xác minh network calls, localStorage và trạng thái UI. |
| 7 | **Dữ liệu để kiểm thử** | Đăng nhập lần lượt MEMBER, CHEF, ADMIN |
| 8 | **Kết quả mong đợi** | ADMIN thấy Admin Dashboard; CHEF thấy Chef Studio (/chef); MEMBER thấy My Recipes & Profile; Guest thấy Login & Register. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu AuthContext.jsx, api.js L45-105, Navbar/UserMenu.jsx. |

### 165. UI-LOGIN-0165 — Đồng bộ giao diện sau khi Logout từ trang bảo vệ (/profile hoặc /admin) [UI-LOGIN-0165]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 165 |
| 2 | **ID/Mã kiểm thử** | UI-LOGIN-0165 |
| 3 | **Tên kiểm thử** | Đồng bộ giao diện sau khi Logout từ trang bảo vệ (/profile hoặc /admin) [UI-LOGIN-0165] |
| 4 | **Mô tả kiểm thử** | Kiểm thử vòng đời phiên đăng nhập và interceptor xác thực: Đồng bộ giao diện sau khi Logout từ trang bảo vệ (/profile hoặc /admin). |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite dev/preview build qua API Gateway (:8080) hoặc MSW/axios mock cô lập; localStorage sạch trước mỗi case; cookie HttpOnly refresh token bật withCredentials: true; viewport chuẩn 1280x800 (và 360x800 cho responsive). |
| 6 | **Các bước thực hiện** | 1. Thiết lập localStorage và mock API theo dữ liệu kiểm thử.<br>2. Thực hiện thao tác tương ứng (tải trang / gọi API / đăng xuất).<br>3. Xác minh network calls, localStorage và trạng thái UI. |
| 7 | **Dữ liệu để kiểm thử** | Đang ở /profile -> nhấn Sign Out |
| 8 | **Kết quả mong đợi** | AuthContext.isAuthenticated -> false; ProtectedRoute lập tức điều hướng về /login. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu AuthContext.jsx, api.js L45-105, Navbar/UserMenu.jsx. |

### 166. UI-LOGIN-0166 — Xử lý phản hồi HTTP 400 (Invalid request payload.) từ /login trực tiếp [UI-LOGIN-0166]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 166 |
| 2 | **ID/Mã kiểm thử** | UI-LOGIN-0166 |
| 3 | **Tên kiểm thử** | Xử lý phản hồi HTTP 400 (Invalid request payload.) từ /login trực tiếp [UI-LOGIN-0166] |
| 4 | **Mô tả kiểm thử** | Kiểm tra khả năng phục hồi UI khi POST /api/auth/login trả HTTP 400 từ /login trực tiếp. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite dev/preview build qua API Gateway (:8080) hoặc MSW/axios mock cô lập; localStorage sạch trước mỗi case; cookie HttpOnly refresh token bật withCredentials: true; viewport chuẩn 1280x800 (và 360x800 cho responsive). |
| 6 | **Các bước thực hiện** | 1. Mở /login (route=/login; state=null).<br>2. Mock POST /api/auth/login trả HTTP 400 ('Invalid request payload.').<br>3. Nhập tài khoản và bấm Sign In.<br>4. Kiểm tra alert lỗi, nút loading, state điều hướng và localStorage. |
| 7 | **Dữ liệu để kiểm thử** | HTTP 400; body.message='Invalid request payload.'; route=/login; state=null |
| 8 | **Kết quả mong đợi** | Hiển thị 'Invalid request payload.' trong alert-danger; giữ nguyên giá trị email đã nhập. Giữ nguyên người dùng tại /login, focus vẫn thao tác lại được trên #login-email/#login-password. localStorage không chứa jamesthew_token. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu LoginPage.jsx, AuthContext.jsx, ProtectedRoute.jsx, api.js. |

### 167. UI-LOGIN-0167 — Xử lý phản hồi HTTP 400 (Invalid request payload.) từ redirect ProtectedRoute (/profile) [UI-LOGIN-0167]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 167 |
| 2 | **ID/Mã kiểm thử** | UI-LOGIN-0167 |
| 3 | **Tên kiểm thử** | Xử lý phản hồi HTTP 400 (Invalid request payload.) từ redirect ProtectedRoute (/profile) [UI-LOGIN-0167] |
| 4 | **Mô tả kiểm thử** | Kiểm tra khả năng phục hồi UI khi POST /api/auth/login trả HTTP 400 từ redirect ProtectedRoute (/profile). |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite dev/preview build qua API Gateway (:8080) hoặc MSW/axios mock cô lập; localStorage sạch trước mỗi case; cookie HttpOnly refresh token bật withCredentials: true; viewport chuẩn 1280x800 (và 360x800 cho responsive). |
| 6 | **Các bước thực hiện** | 1. Mở /login (route=/login; state.from=/profile).<br>2. Mock POST /api/auth/login trả HTTP 400 ('Invalid request payload.').<br>3. Nhập tài khoản và bấm Sign In.<br>4. Kiểm tra alert lỗi, nút loading, state điều hướng và localStorage. |
| 7 | **Dữ liệu để kiểm thử** | HTTP 400; body.message='Invalid request payload.'; route=/login; state.from=/profile |
| 8 | **Kết quả mong đợi** | Hiển thị 'Invalid request payload.' trong alert-danger; giữ nguyên giá trị email đã nhập. Bảo toàn nguyên vẹn location.state.from='/profile' để nếu người dùng sửa đúng mật khẩu ở lần kế tiếp vẫn quay về đúng /profile. localStorage không chứa jamesthew_token. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu LoginPage.jsx, AuthContext.jsx, ProtectedRoute.jsx, api.js. |

### 168. UI-LOGIN-0168 — Xử lý phản hồi HTTP 400 (Invalid request payload.) trên viewport mobile 360x800 [UI-LOGIN-0168]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 168 |
| 2 | **ID/Mã kiểm thử** | UI-LOGIN-0168 |
| 3 | **Tên kiểm thử** | Xử lý phản hồi HTTP 400 (Invalid request payload.) trên viewport mobile 360x800 [UI-LOGIN-0168] |
| 4 | **Mô tả kiểm thử** | Kiểm tra khả năng phục hồi UI khi POST /api/auth/login trả HTTP 400 trên viewport mobile 360x800. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite dev/preview build qua API Gateway (:8080) hoặc MSW/axios mock cô lập; localStorage sạch trước mỗi case; cookie HttpOnly refresh token bật withCredentials: true; viewport chuẩn 1280x800 (và 360x800 cho responsive). |
| 6 | **Các bước thực hiện** | 1. Mở /login (route=/login; viewport=360x800).<br>2. Mock POST /api/auth/login trả HTTP 400 ('Invalid request payload.').<br>3. Nhập tài khoản và bấm Sign In.<br>4. Kiểm tra alert lỗi, nút loading, state điều hướng và localStorage. |
| 7 | **Dữ liệu để kiểm thử** | HTTP 400; body.message='Invalid request payload.'; route=/login; viewport=360x800 |
| 8 | **Kết quả mong đợi** | Hiển thị 'Invalid request payload.' trong alert-danger; giữ nguyên giá trị email đã nhập. Khung alert-danger tự ngắt dòng trong màn hình 360px, không tràn ngang và không che khuất nút Sign In. localStorage không chứa jamesthew_token. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu LoginPage.jsx, AuthContext.jsx, ProtectedRoute.jsx, api.js. |

### 169. UI-LOGIN-0169 — Xử lý phản hồi HTTP 401 (Invalid email/username or password.) từ /login trực tiếp [UI-LOGIN-0169]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 169 |
| 2 | **ID/Mã kiểm thử** | UI-LOGIN-0169 |
| 3 | **Tên kiểm thử** | Xử lý phản hồi HTTP 401 (Invalid email/username or password.) từ /login trực tiếp [UI-LOGIN-0169] |
| 4 | **Mô tả kiểm thử** | Kiểm tra khả năng phục hồi UI khi POST /api/auth/login trả HTTP 401 từ /login trực tiếp. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite dev/preview build qua API Gateway (:8080) hoặc MSW/axios mock cô lập; localStorage sạch trước mỗi case; cookie HttpOnly refresh token bật withCredentials: true; viewport chuẩn 1280x800 (và 360x800 cho responsive). |
| 6 | **Các bước thực hiện** | 1. Mở /login (route=/login; state=null).<br>2. Mock POST /api/auth/login trả HTTP 401 ('Invalid email/username or password.').<br>3. Nhập tài khoản và bấm Sign In.<br>4. Kiểm tra alert lỗi, nút loading, state điều hướng và localStorage. |
| 7 | **Dữ liệu để kiểm thử** | HTTP 401; body.message='Invalid email/username or password.'; route=/login; state=null |
| 8 | **Kết quả mong đợi** | Hiển thị đúng thông báo 401 từ server; không lưu token. Giữ nguyên người dùng tại /login, focus vẫn thao tác lại được trên #login-email/#login-password. localStorage không chứa jamesthew_token. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu LoginPage.jsx, AuthContext.jsx, ProtectedRoute.jsx, api.js. |

### 170. UI-LOGIN-0170 — Xử lý phản hồi HTTP 401 (Invalid email/username or password.) từ redirect ProtectedRoute (/profile) [UI-LOGIN-0170]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 170 |
| 2 | **ID/Mã kiểm thử** | UI-LOGIN-0170 |
| 3 | **Tên kiểm thử** | Xử lý phản hồi HTTP 401 (Invalid email/username or password.) từ redirect ProtectedRoute (/profile) [UI-LOGIN-0170] |
| 4 | **Mô tả kiểm thử** | Kiểm tra khả năng phục hồi UI khi POST /api/auth/login trả HTTP 401 từ redirect ProtectedRoute (/profile). |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite dev/preview build qua API Gateway (:8080) hoặc MSW/axios mock cô lập; localStorage sạch trước mỗi case; cookie HttpOnly refresh token bật withCredentials: true; viewport chuẩn 1280x800 (và 360x800 cho responsive). |
| 6 | **Các bước thực hiện** | 1. Mở /login (route=/login; state.from=/profile).<br>2. Mock POST /api/auth/login trả HTTP 401 ('Invalid email/username or password.').<br>3. Nhập tài khoản và bấm Sign In.<br>4. Kiểm tra alert lỗi, nút loading, state điều hướng và localStorage. |
| 7 | **Dữ liệu để kiểm thử** | HTTP 401; body.message='Invalid email/username or password.'; route=/login; state.from=/profile |
| 8 | **Kết quả mong đợi** | Hiển thị đúng thông báo 401 từ server; không lưu token. Bảo toàn nguyên vẹn location.state.from='/profile' để nếu người dùng sửa đúng mật khẩu ở lần kế tiếp vẫn quay về đúng /profile. localStorage không chứa jamesthew_token. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu LoginPage.jsx, AuthContext.jsx, ProtectedRoute.jsx, api.js. |

### 171. UI-LOGIN-0171 — Xử lý phản hồi HTTP 401 (Invalid email/username or password.) trên viewport mobile 360x800 [UI-LOGIN-0171]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 171 |
| 2 | **ID/Mã kiểm thử** | UI-LOGIN-0171 |
| 3 | **Tên kiểm thử** | Xử lý phản hồi HTTP 401 (Invalid email/username or password.) trên viewport mobile 360x800 [UI-LOGIN-0171] |
| 4 | **Mô tả kiểm thử** | Kiểm tra khả năng phục hồi UI khi POST /api/auth/login trả HTTP 401 trên viewport mobile 360x800. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite dev/preview build qua API Gateway (:8080) hoặc MSW/axios mock cô lập; localStorage sạch trước mỗi case; cookie HttpOnly refresh token bật withCredentials: true; viewport chuẩn 1280x800 (và 360x800 cho responsive). |
| 6 | **Các bước thực hiện** | 1. Mở /login (route=/login; viewport=360x800).<br>2. Mock POST /api/auth/login trả HTTP 401 ('Invalid email/username or password.').<br>3. Nhập tài khoản và bấm Sign In.<br>4. Kiểm tra alert lỗi, nút loading, state điều hướng và localStorage. |
| 7 | **Dữ liệu để kiểm thử** | HTTP 401; body.message='Invalid email/username or password.'; route=/login; viewport=360x800 |
| 8 | **Kết quả mong đợi** | Hiển thị đúng thông báo 401 từ server; không lưu token. Khung alert-danger tự ngắt dòng trong màn hình 360px, không tràn ngang và không che khuất nút Sign In. localStorage không chứa jamesthew_token. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu LoginPage.jsx, AuthContext.jsx, ProtectedRoute.jsx, api.js. |

### 172. UI-LOGIN-0172 — Xử lý phản hồi HTTP 403 (Account is suspended.) từ /login trực tiếp [UI-LOGIN-0172]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 172 |
| 2 | **ID/Mã kiểm thử** | UI-LOGIN-0172 |
| 3 | **Tên kiểm thử** | Xử lý phản hồi HTTP 403 (Account is suspended.) từ /login trực tiếp [UI-LOGIN-0172] |
| 4 | **Mô tả kiểm thử** | Kiểm tra khả năng phục hồi UI khi POST /api/auth/login trả HTTP 403 từ /login trực tiếp. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite dev/preview build qua API Gateway (:8080) hoặc MSW/axios mock cô lập; localStorage sạch trước mỗi case; cookie HttpOnly refresh token bật withCredentials: true; viewport chuẩn 1280x800 (và 360x800 cho responsive). |
| 6 | **Các bước thực hiện** | 1. Mở /login (route=/login; state=null).<br>2. Mock POST /api/auth/login trả HTTP 403 ('Account is suspended.').<br>3. Nhập tài khoản và bấm Sign In.<br>4. Kiểm tra alert lỗi, nút loading, state điều hướng và localStorage. |
| 7 | **Dữ liệu để kiểm thử** | HTTP 403; body.message='Account is suspended.'; route=/login; state=null |
| 8 | **Kết quả mong đợi** | Hiển thị thông báo tài khoản bị khóa; không điều hướng. Giữ nguyên người dùng tại /login, focus vẫn thao tác lại được trên #login-email/#login-password. localStorage không chứa jamesthew_token. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu LoginPage.jsx, AuthContext.jsx, ProtectedRoute.jsx, api.js. |

### 173. UI-LOGIN-0173 — Xử lý phản hồi HTTP 403 (Account is suspended.) từ redirect ProtectedRoute (/profile) [UI-LOGIN-0173]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 173 |
| 2 | **ID/Mã kiểm thử** | UI-LOGIN-0173 |
| 3 | **Tên kiểm thử** | Xử lý phản hồi HTTP 403 (Account is suspended.) từ redirect ProtectedRoute (/profile) [UI-LOGIN-0173] |
| 4 | **Mô tả kiểm thử** | Kiểm tra khả năng phục hồi UI khi POST /api/auth/login trả HTTP 403 từ redirect ProtectedRoute (/profile). |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite dev/preview build qua API Gateway (:8080) hoặc MSW/axios mock cô lập; localStorage sạch trước mỗi case; cookie HttpOnly refresh token bật withCredentials: true; viewport chuẩn 1280x800 (và 360x800 cho responsive). |
| 6 | **Các bước thực hiện** | 1. Mở /login (route=/login; state.from=/profile).<br>2. Mock POST /api/auth/login trả HTTP 403 ('Account is suspended.').<br>3. Nhập tài khoản và bấm Sign In.<br>4. Kiểm tra alert lỗi, nút loading, state điều hướng và localStorage. |
| 7 | **Dữ liệu để kiểm thử** | HTTP 403; body.message='Account is suspended.'; route=/login; state.from=/profile |
| 8 | **Kết quả mong đợi** | Hiển thị thông báo tài khoản bị khóa; không điều hướng. Bảo toàn nguyên vẹn location.state.from='/profile' để nếu người dùng sửa đúng mật khẩu ở lần kế tiếp vẫn quay về đúng /profile. localStorage không chứa jamesthew_token. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu LoginPage.jsx, AuthContext.jsx, ProtectedRoute.jsx, api.js. |

### 174. UI-LOGIN-0174 — Xử lý phản hồi HTTP 403 (Account is suspended.) trên viewport mobile 360x800 [UI-LOGIN-0174]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 174 |
| 2 | **ID/Mã kiểm thử** | UI-LOGIN-0174 |
| 3 | **Tên kiểm thử** | Xử lý phản hồi HTTP 403 (Account is suspended.) trên viewport mobile 360x800 [UI-LOGIN-0174] |
| 4 | **Mô tả kiểm thử** | Kiểm tra khả năng phục hồi UI khi POST /api/auth/login trả HTTP 403 trên viewport mobile 360x800. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite dev/preview build qua API Gateway (:8080) hoặc MSW/axios mock cô lập; localStorage sạch trước mỗi case; cookie HttpOnly refresh token bật withCredentials: true; viewport chuẩn 1280x800 (và 360x800 cho responsive). |
| 6 | **Các bước thực hiện** | 1. Mở /login (route=/login; viewport=360x800).<br>2. Mock POST /api/auth/login trả HTTP 403 ('Account is suspended.').<br>3. Nhập tài khoản và bấm Sign In.<br>4. Kiểm tra alert lỗi, nút loading, state điều hướng và localStorage. |
| 7 | **Dữ liệu để kiểm thử** | HTTP 403; body.message='Account is suspended.'; route=/login; viewport=360x800 |
| 8 | **Kết quả mong đợi** | Hiển thị thông báo tài khoản bị khóa; không điều hướng. Khung alert-danger tự ngắt dòng trong màn hình 360px, không tràn ngang và không che khuất nút Sign In. localStorage không chứa jamesthew_token. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu LoginPage.jsx, AuthContext.jsx, ProtectedRoute.jsx, api.js. |

### 175. UI-LOGIN-0175 — Xử lý phản hồi HTTP 404 (User account not found.) từ /login trực tiếp [UI-LOGIN-0175]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 175 |
| 2 | **ID/Mã kiểm thử** | UI-LOGIN-0175 |
| 3 | **Tên kiểm thử** | Xử lý phản hồi HTTP 404 (User account not found.) từ /login trực tiếp [UI-LOGIN-0175] |
| 4 | **Mô tả kiểm thử** | Kiểm tra khả năng phục hồi UI khi POST /api/auth/login trả HTTP 404 từ /login trực tiếp. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite dev/preview build qua API Gateway (:8080) hoặc MSW/axios mock cô lập; localStorage sạch trước mỗi case; cookie HttpOnly refresh token bật withCredentials: true; viewport chuẩn 1280x800 (và 360x800 cho responsive). |
| 6 | **Các bước thực hiện** | 1. Mở /login (route=/login; state=null).<br>2. Mock POST /api/auth/login trả HTTP 404 ('User account not found.').<br>3. Nhập tài khoản và bấm Sign In.<br>4. Kiểm tra alert lỗi, nút loading, state điều hướng và localStorage. |
| 7 | **Dữ liệu để kiểm thử** | HTTP 404; body.message='User account not found.'; route=/login; state=null |
| 8 | **Kết quả mong đợi** | Hiển thị thông báo lỗi từ server; nút Sign In mở khóa lại. Giữ nguyên người dùng tại /login, focus vẫn thao tác lại được trên #login-email/#login-password. localStorage không chứa jamesthew_token. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu LoginPage.jsx, AuthContext.jsx, ProtectedRoute.jsx, api.js. |

### 176. UI-LOGIN-0176 — Xử lý phản hồi HTTP 404 (User account not found.) từ redirect ProtectedRoute (/profile) [UI-LOGIN-0176]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 176 |
| 2 | **ID/Mã kiểm thử** | UI-LOGIN-0176 |
| 3 | **Tên kiểm thử** | Xử lý phản hồi HTTP 404 (User account not found.) từ redirect ProtectedRoute (/profile) [UI-LOGIN-0176] |
| 4 | **Mô tả kiểm thử** | Kiểm tra khả năng phục hồi UI khi POST /api/auth/login trả HTTP 404 từ redirect ProtectedRoute (/profile). |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite dev/preview build qua API Gateway (:8080) hoặc MSW/axios mock cô lập; localStorage sạch trước mỗi case; cookie HttpOnly refresh token bật withCredentials: true; viewport chuẩn 1280x800 (và 360x800 cho responsive). |
| 6 | **Các bước thực hiện** | 1. Mở /login (route=/login; state.from=/profile).<br>2. Mock POST /api/auth/login trả HTTP 404 ('User account not found.').<br>3. Nhập tài khoản và bấm Sign In.<br>4. Kiểm tra alert lỗi, nút loading, state điều hướng và localStorage. |
| 7 | **Dữ liệu để kiểm thử** | HTTP 404; body.message='User account not found.'; route=/login; state.from=/profile |
| 8 | **Kết quả mong đợi** | Hiển thị thông báo lỗi từ server; nút Sign In mở khóa lại. Bảo toàn nguyên vẹn location.state.from='/profile' để nếu người dùng sửa đúng mật khẩu ở lần kế tiếp vẫn quay về đúng /profile. localStorage không chứa jamesthew_token. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu LoginPage.jsx, AuthContext.jsx, ProtectedRoute.jsx, api.js. |

### 177. UI-LOGIN-0177 — Xử lý phản hồi HTTP 404 (User account not found.) trên viewport mobile 360x800 [UI-LOGIN-0177]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 177 |
| 2 | **ID/Mã kiểm thử** | UI-LOGIN-0177 |
| 3 | **Tên kiểm thử** | Xử lý phản hồi HTTP 404 (User account not found.) trên viewport mobile 360x800 [UI-LOGIN-0177] |
| 4 | **Mô tả kiểm thử** | Kiểm tra khả năng phục hồi UI khi POST /api/auth/login trả HTTP 404 trên viewport mobile 360x800. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite dev/preview build qua API Gateway (:8080) hoặc MSW/axios mock cô lập; localStorage sạch trước mỗi case; cookie HttpOnly refresh token bật withCredentials: true; viewport chuẩn 1280x800 (và 360x800 cho responsive). |
| 6 | **Các bước thực hiện** | 1. Mở /login (route=/login; viewport=360x800).<br>2. Mock POST /api/auth/login trả HTTP 404 ('User account not found.').<br>3. Nhập tài khoản và bấm Sign In.<br>4. Kiểm tra alert lỗi, nút loading, state điều hướng và localStorage. |
| 7 | **Dữ liệu để kiểm thử** | HTTP 404; body.message='User account not found.'; route=/login; viewport=360x800 |
| 8 | **Kết quả mong đợi** | Hiển thị thông báo lỗi từ server; nút Sign In mở khóa lại. Khung alert-danger tự ngắt dòng trong màn hình 360px, không tràn ngang và không che khuất nút Sign In. localStorage không chứa jamesthew_token. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu LoginPage.jsx, AuthContext.jsx, ProtectedRoute.jsx, api.js. |

### 178. UI-LOGIN-0178 — Xử lý phản hồi HTTP 423 (Account temporarily locked due to too many failed attempts.) từ /login trực tiếp [UI-LOGIN-0178]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 178 |
| 2 | **ID/Mã kiểm thử** | UI-LOGIN-0178 |
| 3 | **Tên kiểm thử** | Xử lý phản hồi HTTP 423 (Account temporarily locked due to too many failed attempts.) từ /login trực tiếp [UI-LOGIN-0178] |
| 4 | **Mô tả kiểm thử** | Kiểm tra khả năng phục hồi UI khi POST /api/auth/login trả HTTP 423 từ /login trực tiếp. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite dev/preview build qua API Gateway (:8080) hoặc MSW/axios mock cô lập; localStorage sạch trước mỗi case; cookie HttpOnly refresh token bật withCredentials: true; viewport chuẩn 1280x800 (và 360x800 cho responsive). |
| 6 | **Các bước thực hiện** | 1. Mở /login (route=/login; state=null).<br>2. Mock POST /api/auth/login trả HTTP 423 ('Account temporarily locked due to too many failed attempts.').<br>3. Nhập tài khoản và bấm Sign In.<br>4. Kiểm tra alert lỗi, nút loading, state điều hướng và localStorage. |
| 7 | **Dữ liệu để kiểm thử** | HTTP 423; body.message='Account temporarily locked due to too many failed attempts.'; route=/login; state=null |
| 8 | **Kết quả mong đợi** | Hiển thị cảnh báo khóa tạm thời; không retry tự động. Giữ nguyên người dùng tại /login, focus vẫn thao tác lại được trên #login-email/#login-password. localStorage không chứa jamesthew_token. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu LoginPage.jsx, AuthContext.jsx, ProtectedRoute.jsx, api.js. |

### 179. UI-LOGIN-0179 — Xử lý phản hồi HTTP 423 (Account temporarily locked due to too many failed attempts.) từ redirect ProtectedRoute (/profile) [UI-LOGIN-0179]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 179 |
| 2 | **ID/Mã kiểm thử** | UI-LOGIN-0179 |
| 3 | **Tên kiểm thử** | Xử lý phản hồi HTTP 423 (Account temporarily locked due to too many failed attempts.) từ redirect ProtectedRoute (/profile) [UI-LOGIN-0179] |
| 4 | **Mô tả kiểm thử** | Kiểm tra khả năng phục hồi UI khi POST /api/auth/login trả HTTP 423 từ redirect ProtectedRoute (/profile). |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite dev/preview build qua API Gateway (:8080) hoặc MSW/axios mock cô lập; localStorage sạch trước mỗi case; cookie HttpOnly refresh token bật withCredentials: true; viewport chuẩn 1280x800 (và 360x800 cho responsive). |
| 6 | **Các bước thực hiện** | 1. Mở /login (route=/login; state.from=/profile).<br>2. Mock POST /api/auth/login trả HTTP 423 ('Account temporarily locked due to too many failed attempts.').<br>3. Nhập tài khoản và bấm Sign In.<br>4. Kiểm tra alert lỗi, nút loading, state điều hướng và localStorage. |
| 7 | **Dữ liệu để kiểm thử** | HTTP 423; body.message='Account temporarily locked due to too many failed attempts.'; route=/login; state.from=/profile |
| 8 | **Kết quả mong đợi** | Hiển thị cảnh báo khóa tạm thời; không retry tự động. Bảo toàn nguyên vẹn location.state.from='/profile' để nếu người dùng sửa đúng mật khẩu ở lần kế tiếp vẫn quay về đúng /profile. localStorage không chứa jamesthew_token. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu LoginPage.jsx, AuthContext.jsx, ProtectedRoute.jsx, api.js. |

### 180. UI-LOGIN-0180 — Xử lý phản hồi HTTP 423 (Account temporarily locked due to too many failed attempts.) trên viewport mobile 360x800 [UI-LOGIN-0180]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 180 |
| 2 | **ID/Mã kiểm thử** | UI-LOGIN-0180 |
| 3 | **Tên kiểm thử** | Xử lý phản hồi HTTP 423 (Account temporarily locked due to too many failed attempts.) trên viewport mobile 360x800 [UI-LOGIN-0180] |
| 4 | **Mô tả kiểm thử** | Kiểm tra khả năng phục hồi UI khi POST /api/auth/login trả HTTP 423 trên viewport mobile 360x800. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite dev/preview build qua API Gateway (:8080) hoặc MSW/axios mock cô lập; localStorage sạch trước mỗi case; cookie HttpOnly refresh token bật withCredentials: true; viewport chuẩn 1280x800 (và 360x800 cho responsive). |
| 6 | **Các bước thực hiện** | 1. Mở /login (route=/login; viewport=360x800).<br>2. Mock POST /api/auth/login trả HTTP 423 ('Account temporarily locked due to too many failed attempts.').<br>3. Nhập tài khoản và bấm Sign In.<br>4. Kiểm tra alert lỗi, nút loading, state điều hướng và localStorage. |
| 7 | **Dữ liệu để kiểm thử** | HTTP 423; body.message='Account temporarily locked due to too many failed attempts.'; route=/login; viewport=360x800 |
| 8 | **Kết quả mong đợi** | Hiển thị cảnh báo khóa tạm thời; không retry tự động. Khung alert-danger tự ngắt dòng trong màn hình 360px, không tràn ngang và không che khuất nút Sign In. localStorage không chứa jamesthew_token. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu LoginPage.jsx, AuthContext.jsx, ProtectedRoute.jsx, api.js. |

### 181. UI-LOGIN-0181 — Xử lý phản hồi HTTP 429 (Too many login attempts. Please wait 60 seconds.) từ /login trực tiếp [UI-LOGIN-0181]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 181 |
| 2 | **ID/Mã kiểm thử** | UI-LOGIN-0181 |
| 3 | **Tên kiểm thử** | Xử lý phản hồi HTTP 429 (Too many login attempts. Please wait 60 seconds.) từ /login trực tiếp [UI-LOGIN-0181] |
| 4 | **Mô tả kiểm thử** | Kiểm tra khả năng phục hồi UI khi POST /api/auth/login trả HTTP 429 từ /login trực tiếp. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite dev/preview build qua API Gateway (:8080) hoặc MSW/axios mock cô lập; localStorage sạch trước mỗi case; cookie HttpOnly refresh token bật withCredentials: true; viewport chuẩn 1280x800 (và 360x800 cho responsive). |
| 6 | **Các bước thực hiện** | 1. Mở /login (route=/login; state=null).<br>2. Mock POST /api/auth/login trả HTTP 429 ('Too many login attempts. Please wait 60 seconds.').<br>3. Nhập tài khoản và bấm Sign In.<br>4. Kiểm tra alert lỗi, nút loading, state điều hướng và localStorage. |
| 7 | **Dữ liệu để kiểm thử** | HTTP 429; body.message='Too many login attempts. Please wait 60 seconds.'; route=/login; state=null |
| 8 | **Kết quả mong đợi** | Hiển thị thông báo giới hạn tần suất; người dùng có thể thử lại sau. Giữ nguyên người dùng tại /login, focus vẫn thao tác lại được trên #login-email/#login-password. localStorage không chứa jamesthew_token. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu LoginPage.jsx, AuthContext.jsx, ProtectedRoute.jsx, api.js. |

### 182. UI-LOGIN-0182 — Xử lý phản hồi HTTP 429 (Too many login attempts. Please wait 60 seconds.) từ redirect ProtectedRoute (/profile) [UI-LOGIN-0182]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 182 |
| 2 | **ID/Mã kiểm thử** | UI-LOGIN-0182 |
| 3 | **Tên kiểm thử** | Xử lý phản hồi HTTP 429 (Too many login attempts. Please wait 60 seconds.) từ redirect ProtectedRoute (/profile) [UI-LOGIN-0182] |
| 4 | **Mô tả kiểm thử** | Kiểm tra khả năng phục hồi UI khi POST /api/auth/login trả HTTP 429 từ redirect ProtectedRoute (/profile). |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite dev/preview build qua API Gateway (:8080) hoặc MSW/axios mock cô lập; localStorage sạch trước mỗi case; cookie HttpOnly refresh token bật withCredentials: true; viewport chuẩn 1280x800 (và 360x800 cho responsive). |
| 6 | **Các bước thực hiện** | 1. Mở /login (route=/login; state.from=/profile).<br>2. Mock POST /api/auth/login trả HTTP 429 ('Too many login attempts. Please wait 60 seconds.').<br>3. Nhập tài khoản và bấm Sign In.<br>4. Kiểm tra alert lỗi, nút loading, state điều hướng và localStorage. |
| 7 | **Dữ liệu để kiểm thử** | HTTP 429; body.message='Too many login attempts. Please wait 60 seconds.'; route=/login; state.from=/profile |
| 8 | **Kết quả mong đợi** | Hiển thị thông báo giới hạn tần suất; người dùng có thể thử lại sau. Bảo toàn nguyên vẹn location.state.from='/profile' để nếu người dùng sửa đúng mật khẩu ở lần kế tiếp vẫn quay về đúng /profile. localStorage không chứa jamesthew_token. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu LoginPage.jsx, AuthContext.jsx, ProtectedRoute.jsx, api.js. |

### 183. UI-LOGIN-0183 — Xử lý phản hồi HTTP 429 (Too many login attempts. Please wait 60 seconds.) trên viewport mobile 360x800 [UI-LOGIN-0183]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 183 |
| 2 | **ID/Mã kiểm thử** | UI-LOGIN-0183 |
| 3 | **Tên kiểm thử** | Xử lý phản hồi HTTP 429 (Too many login attempts. Please wait 60 seconds.) trên viewport mobile 360x800 [UI-LOGIN-0183] |
| 4 | **Mô tả kiểm thử** | Kiểm tra khả năng phục hồi UI khi POST /api/auth/login trả HTTP 429 trên viewport mobile 360x800. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite dev/preview build qua API Gateway (:8080) hoặc MSW/axios mock cô lập; localStorage sạch trước mỗi case; cookie HttpOnly refresh token bật withCredentials: true; viewport chuẩn 1280x800 (và 360x800 cho responsive). |
| 6 | **Các bước thực hiện** | 1. Mở /login (route=/login; viewport=360x800).<br>2. Mock POST /api/auth/login trả HTTP 429 ('Too many login attempts. Please wait 60 seconds.').<br>3. Nhập tài khoản và bấm Sign In.<br>4. Kiểm tra alert lỗi, nút loading, state điều hướng và localStorage. |
| 7 | **Dữ liệu để kiểm thử** | HTTP 429; body.message='Too many login attempts. Please wait 60 seconds.'; route=/login; viewport=360x800 |
| 8 | **Kết quả mong đợi** | Hiển thị thông báo giới hạn tần suất; người dùng có thể thử lại sau. Khung alert-danger tự ngắt dòng trong màn hình 360px, không tràn ngang và không che khuất nút Sign In. localStorage không chứa jamesthew_token. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu LoginPage.jsx, AuthContext.jsx, ProtectedRoute.jsx, api.js. |

### 184. UI-LOGIN-0184 — Xử lý phản hồi HTTP 500 (Internal server error) từ /login trực tiếp [UI-LOGIN-0184]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 184 |
| 2 | **ID/Mã kiểm thử** | UI-LOGIN-0184 |
| 3 | **Tên kiểm thử** | Xử lý phản hồi HTTP 500 (Internal server error) từ /login trực tiếp [UI-LOGIN-0184] |
| 4 | **Mô tả kiểm thử** | Kiểm tra khả năng phục hồi UI khi POST /api/auth/login trả HTTP 500 từ /login trực tiếp. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite dev/preview build qua API Gateway (:8080) hoặc MSW/axios mock cô lập; localStorage sạch trước mỗi case; cookie HttpOnly refresh token bật withCredentials: true; viewport chuẩn 1280x800 (và 360x800 cho responsive). |
| 6 | **Các bước thực hiện** | 1. Mở /login (route=/login; state=null).<br>2. Mock POST /api/auth/login trả HTTP 500 ('Internal server error').<br>3. Nhập tài khoản và bấm Sign In.<br>4. Kiểm tra alert lỗi, nút loading, state điều hướng và localStorage. |
| 7 | **Dữ liệu để kiểm thử** | HTTP 500; body.message='Internal server error'; route=/login; state=null |
| 8 | **Kết quả mong đợi** | Hiển thị thông báo lỗi thân thiện; không lộ stack trace hay exception C#. Giữ nguyên người dùng tại /login, focus vẫn thao tác lại được trên #login-email/#login-password. localStorage không chứa jamesthew_token. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu LoginPage.jsx, AuthContext.jsx, ProtectedRoute.jsx, api.js. |

### 185. UI-LOGIN-0185 — Xử lý phản hồi HTTP 500 (Internal server error) từ redirect ProtectedRoute (/profile) [UI-LOGIN-0185]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 185 |
| 2 | **ID/Mã kiểm thử** | UI-LOGIN-0185 |
| 3 | **Tên kiểm thử** | Xử lý phản hồi HTTP 500 (Internal server error) từ redirect ProtectedRoute (/profile) [UI-LOGIN-0185] |
| 4 | **Mô tả kiểm thử** | Kiểm tra khả năng phục hồi UI khi POST /api/auth/login trả HTTP 500 từ redirect ProtectedRoute (/profile). |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite dev/preview build qua API Gateway (:8080) hoặc MSW/axios mock cô lập; localStorage sạch trước mỗi case; cookie HttpOnly refresh token bật withCredentials: true; viewport chuẩn 1280x800 (và 360x800 cho responsive). |
| 6 | **Các bước thực hiện** | 1. Mở /login (route=/login; state.from=/profile).<br>2. Mock POST /api/auth/login trả HTTP 500 ('Internal server error').<br>3. Nhập tài khoản và bấm Sign In.<br>4. Kiểm tra alert lỗi, nút loading, state điều hướng và localStorage. |
| 7 | **Dữ liệu để kiểm thử** | HTTP 500; body.message='Internal server error'; route=/login; state.from=/profile |
| 8 | **Kết quả mong đợi** | Hiển thị thông báo lỗi thân thiện; không lộ stack trace hay exception C#. Bảo toàn nguyên vẹn location.state.from='/profile' để nếu người dùng sửa đúng mật khẩu ở lần kế tiếp vẫn quay về đúng /profile. localStorage không chứa jamesthew_token. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu LoginPage.jsx, AuthContext.jsx, ProtectedRoute.jsx, api.js. |

### 186. UI-LOGIN-0186 — Xử lý phản hồi HTTP 500 (Internal server error) trên viewport mobile 360x800 [UI-LOGIN-0186]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 186 |
| 2 | **ID/Mã kiểm thử** | UI-LOGIN-0186 |
| 3 | **Tên kiểm thử** | Xử lý phản hồi HTTP 500 (Internal server error) trên viewport mobile 360x800 [UI-LOGIN-0186] |
| 4 | **Mô tả kiểm thử** | Kiểm tra khả năng phục hồi UI khi POST /api/auth/login trả HTTP 500 trên viewport mobile 360x800. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite dev/preview build qua API Gateway (:8080) hoặc MSW/axios mock cô lập; localStorage sạch trước mỗi case; cookie HttpOnly refresh token bật withCredentials: true; viewport chuẩn 1280x800 (và 360x800 cho responsive). |
| 6 | **Các bước thực hiện** | 1. Mở /login (route=/login; viewport=360x800).<br>2. Mock POST /api/auth/login trả HTTP 500 ('Internal server error').<br>3. Nhập tài khoản và bấm Sign In.<br>4. Kiểm tra alert lỗi, nút loading, state điều hướng và localStorage. |
| 7 | **Dữ liệu để kiểm thử** | HTTP 500; body.message='Internal server error'; route=/login; viewport=360x800 |
| 8 | **Kết quả mong đợi** | Hiển thị thông báo lỗi thân thiện; không lộ stack trace hay exception C#. Khung alert-danger tự ngắt dòng trong màn hình 360px, không tràn ngang và không che khuất nút Sign In. localStorage không chứa jamesthew_token. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu LoginPage.jsx, AuthContext.jsx, ProtectedRoute.jsx, api.js. |

### 187. UI-LOGIN-0187 — Xử lý phản hồi HTTP 502 (no JSON body) từ /login trực tiếp [UI-LOGIN-0187]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 187 |
| 2 | **ID/Mã kiểm thử** | UI-LOGIN-0187 |
| 3 | **Tên kiểm thử** | Xử lý phản hồi HTTP 502 (no JSON body) từ /login trực tiếp [UI-LOGIN-0187] |
| 4 | **Mô tả kiểm thử** | Kiểm tra khả năng phục hồi UI khi POST /api/auth/login trả HTTP 502 từ /login trực tiếp. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite dev/preview build qua API Gateway (:8080) hoặc MSW/axios mock cô lập; localStorage sạch trước mỗi case; cookie HttpOnly refresh token bật withCredentials: true; viewport chuẩn 1280x800 (và 360x800 cho responsive). |
| 6 | **Các bước thực hiện** | 1. Mở /login (route=/login; state=null).<br>2. Mock POST /api/auth/login trả HTTP 502 (None).<br>3. Nhập tài khoản và bấm Sign In.<br>4. Kiểm tra alert lỗi, nút loading, state điều hướng và localStorage. |
| 7 | **Dữ liệu để kiểm thử** | HTTP 502; body.message=None; route=/login; state=null |
| 8 | **Kết quả mong đợi** | Gateway Bad Gateway không có JSON message -> hiển thị fallback 'Login failed. Please check your credentials.'. Giữ nguyên người dùng tại /login, focus vẫn thao tác lại được trên #login-email/#login-password. localStorage không chứa jamesthew_token. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu LoginPage.jsx, AuthContext.jsx, ProtectedRoute.jsx, api.js. |

### 188. UI-LOGIN-0188 — Xử lý phản hồi HTTP 502 (no JSON body) từ redirect ProtectedRoute (/profile) [UI-LOGIN-0188]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 188 |
| 2 | **ID/Mã kiểm thử** | UI-LOGIN-0188 |
| 3 | **Tên kiểm thử** | Xử lý phản hồi HTTP 502 (no JSON body) từ redirect ProtectedRoute (/profile) [UI-LOGIN-0188] |
| 4 | **Mô tả kiểm thử** | Kiểm tra khả năng phục hồi UI khi POST /api/auth/login trả HTTP 502 từ redirect ProtectedRoute (/profile). |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite dev/preview build qua API Gateway (:8080) hoặc MSW/axios mock cô lập; localStorage sạch trước mỗi case; cookie HttpOnly refresh token bật withCredentials: true; viewport chuẩn 1280x800 (và 360x800 cho responsive). |
| 6 | **Các bước thực hiện** | 1. Mở /login (route=/login; state.from=/profile).<br>2. Mock POST /api/auth/login trả HTTP 502 (None).<br>3. Nhập tài khoản và bấm Sign In.<br>4. Kiểm tra alert lỗi, nút loading, state điều hướng và localStorage. |
| 7 | **Dữ liệu để kiểm thử** | HTTP 502; body.message=None; route=/login; state.from=/profile |
| 8 | **Kết quả mong đợi** | Gateway Bad Gateway không có JSON message -> hiển thị fallback 'Login failed. Please check your credentials.'. Bảo toàn nguyên vẹn location.state.from='/profile' để nếu người dùng sửa đúng mật khẩu ở lần kế tiếp vẫn quay về đúng /profile. localStorage không chứa jamesthew_token. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu LoginPage.jsx, AuthContext.jsx, ProtectedRoute.jsx, api.js. |

### 189. UI-LOGIN-0189 — Xử lý phản hồi HTTP 502 (no JSON body) trên viewport mobile 360x800 [UI-LOGIN-0189]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 189 |
| 2 | **ID/Mã kiểm thử** | UI-LOGIN-0189 |
| 3 | **Tên kiểm thử** | Xử lý phản hồi HTTP 502 (no JSON body) trên viewport mobile 360x800 [UI-LOGIN-0189] |
| 4 | **Mô tả kiểm thử** | Kiểm tra khả năng phục hồi UI khi POST /api/auth/login trả HTTP 502 trên viewport mobile 360x800. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite dev/preview build qua API Gateway (:8080) hoặc MSW/axios mock cô lập; localStorage sạch trước mỗi case; cookie HttpOnly refresh token bật withCredentials: true; viewport chuẩn 1280x800 (và 360x800 cho responsive). |
| 6 | **Các bước thực hiện** | 1. Mở /login (route=/login; viewport=360x800).<br>2. Mock POST /api/auth/login trả HTTP 502 (None).<br>3. Nhập tài khoản và bấm Sign In.<br>4. Kiểm tra alert lỗi, nút loading, state điều hướng và localStorage. |
| 7 | **Dữ liệu để kiểm thử** | HTTP 502; body.message=None; route=/login; viewport=360x800 |
| 8 | **Kết quả mong đợi** | Gateway Bad Gateway không có JSON message -> hiển thị fallback 'Login failed. Please check your credentials.'. Khung alert-danger tự ngắt dòng trong màn hình 360px, không tràn ngang và không che khuất nút Sign In. localStorage không chứa jamesthew_token. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu LoginPage.jsx, AuthContext.jsx, ProtectedRoute.jsx, api.js. |

### 190. UI-LOGIN-0190 — Xử lý phản hồi HTTP 503 (Identity service unavailable) từ /login trực tiếp [UI-LOGIN-0190]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 190 |
| 2 | **ID/Mã kiểm thử** | UI-LOGIN-0190 |
| 3 | **Tên kiểm thử** | Xử lý phản hồi HTTP 503 (Identity service unavailable) từ /login trực tiếp [UI-LOGIN-0190] |
| 4 | **Mô tả kiểm thử** | Kiểm tra khả năng phục hồi UI khi POST /api/auth/login trả HTTP 503 từ /login trực tiếp. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite dev/preview build qua API Gateway (:8080) hoặc MSW/axios mock cô lập; localStorage sạch trước mỗi case; cookie HttpOnly refresh token bật withCredentials: true; viewport chuẩn 1280x800 (và 360x800 cho responsive). |
| 6 | **Các bước thực hiện** | 1. Mở /login (route=/login; state=null).<br>2. Mock POST /api/auth/login trả HTTP 503 ('Identity service unavailable').<br>3. Nhập tài khoản và bấm Sign In.<br>4. Kiểm tra alert lỗi, nút loading, state điều hướng và localStorage. |
| 7 | **Dữ liệu để kiểm thử** | HTTP 503; body.message='Identity service unavailable'; route=/login; state=null |
| 8 | **Kết quả mong đợi** | Hiển thị thông báo dịch vụ tạm gián đoạn; giữ form để retry. Giữ nguyên người dùng tại /login, focus vẫn thao tác lại được trên #login-email/#login-password. localStorage không chứa jamesthew_token. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu LoginPage.jsx, AuthContext.jsx, ProtectedRoute.jsx, api.js. |

### 191. UI-LOGIN-0191 — Xử lý phản hồi HTTP 503 (Identity service unavailable) từ redirect ProtectedRoute (/profile) [UI-LOGIN-0191]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 191 |
| 2 | **ID/Mã kiểm thử** | UI-LOGIN-0191 |
| 3 | **Tên kiểm thử** | Xử lý phản hồi HTTP 503 (Identity service unavailable) từ redirect ProtectedRoute (/profile) [UI-LOGIN-0191] |
| 4 | **Mô tả kiểm thử** | Kiểm tra khả năng phục hồi UI khi POST /api/auth/login trả HTTP 503 từ redirect ProtectedRoute (/profile). |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite dev/preview build qua API Gateway (:8080) hoặc MSW/axios mock cô lập; localStorage sạch trước mỗi case; cookie HttpOnly refresh token bật withCredentials: true; viewport chuẩn 1280x800 (và 360x800 cho responsive). |
| 6 | **Các bước thực hiện** | 1. Mở /login (route=/login; state.from=/profile).<br>2. Mock POST /api/auth/login trả HTTP 503 ('Identity service unavailable').<br>3. Nhập tài khoản và bấm Sign In.<br>4. Kiểm tra alert lỗi, nút loading, state điều hướng và localStorage. |
| 7 | **Dữ liệu để kiểm thử** | HTTP 503; body.message='Identity service unavailable'; route=/login; state.from=/profile |
| 8 | **Kết quả mong đợi** | Hiển thị thông báo dịch vụ tạm gián đoạn; giữ form để retry. Bảo toàn nguyên vẹn location.state.from='/profile' để nếu người dùng sửa đúng mật khẩu ở lần kế tiếp vẫn quay về đúng /profile. localStorage không chứa jamesthew_token. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu LoginPage.jsx, AuthContext.jsx, ProtectedRoute.jsx, api.js. |

### 192. UI-LOGIN-0192 — Xử lý phản hồi HTTP 503 (Identity service unavailable) trên viewport mobile 360x800 [UI-LOGIN-0192]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 192 |
| 2 | **ID/Mã kiểm thử** | UI-LOGIN-0192 |
| 3 | **Tên kiểm thử** | Xử lý phản hồi HTTP 503 (Identity service unavailable) trên viewport mobile 360x800 [UI-LOGIN-0192] |
| 4 | **Mô tả kiểm thử** | Kiểm tra khả năng phục hồi UI khi POST /api/auth/login trả HTTP 503 trên viewport mobile 360x800. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite dev/preview build qua API Gateway (:8080) hoặc MSW/axios mock cô lập; localStorage sạch trước mỗi case; cookie HttpOnly refresh token bật withCredentials: true; viewport chuẩn 1280x800 (và 360x800 cho responsive). |
| 6 | **Các bước thực hiện** | 1. Mở /login (route=/login; viewport=360x800).<br>2. Mock POST /api/auth/login trả HTTP 503 ('Identity service unavailable').<br>3. Nhập tài khoản và bấm Sign In.<br>4. Kiểm tra alert lỗi, nút loading, state điều hướng và localStorage. |
| 7 | **Dữ liệu để kiểm thử** | HTTP 503; body.message='Identity service unavailable'; route=/login; viewport=360x800 |
| 8 | **Kết quả mong đợi** | Hiển thị thông báo dịch vụ tạm gián đoạn; giữ form để retry. Khung alert-danger tự ngắt dòng trong màn hình 360px, không tràn ngang và không che khuất nút Sign In. localStorage không chứa jamesthew_token. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu LoginPage.jsx, AuthContext.jsx, ProtectedRoute.jsx, api.js. |

### 193. UI-LOGIN-0193 — Xử lý phản hồi HTTP 504 (no JSON body) từ /login trực tiếp [UI-LOGIN-0193]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 193 |
| 2 | **ID/Mã kiểm thử** | UI-LOGIN-0193 |
| 3 | **Tên kiểm thử** | Xử lý phản hồi HTTP 504 (no JSON body) từ /login trực tiếp [UI-LOGIN-0193] |
| 4 | **Mô tả kiểm thử** | Kiểm tra khả năng phục hồi UI khi POST /api/auth/login trả HTTP 504 từ /login trực tiếp. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite dev/preview build qua API Gateway (:8080) hoặc MSW/axios mock cô lập; localStorage sạch trước mỗi case; cookie HttpOnly refresh token bật withCredentials: true; viewport chuẩn 1280x800 (và 360x800 cho responsive). |
| 6 | **Các bước thực hiện** | 1. Mở /login (route=/login; state=null).<br>2. Mock POST /api/auth/login trả HTTP 504 (None).<br>3. Nhập tài khoản và bấm Sign In.<br>4. Kiểm tra alert lỗi, nút loading, state điều hướng và localStorage. |
| 7 | **Dữ liệu để kiểm thử** | HTTP 504; body.message=None; route=/login; state=null |
| 8 | **Kết quả mong đợi** | Gateway Timeout -> tắt loading, hiển thị fallback message. Giữ nguyên người dùng tại /login, focus vẫn thao tác lại được trên #login-email/#login-password. localStorage không chứa jamesthew_token. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu LoginPage.jsx, AuthContext.jsx, ProtectedRoute.jsx, api.js. |

### 194. UI-LOGIN-0194 — Xử lý phản hồi HTTP 504 (no JSON body) từ redirect ProtectedRoute (/profile) [UI-LOGIN-0194]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 194 |
| 2 | **ID/Mã kiểm thử** | UI-LOGIN-0194 |
| 3 | **Tên kiểm thử** | Xử lý phản hồi HTTP 504 (no JSON body) từ redirect ProtectedRoute (/profile) [UI-LOGIN-0194] |
| 4 | **Mô tả kiểm thử** | Kiểm tra khả năng phục hồi UI khi POST /api/auth/login trả HTTP 504 từ redirect ProtectedRoute (/profile). |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite dev/preview build qua API Gateway (:8080) hoặc MSW/axios mock cô lập; localStorage sạch trước mỗi case; cookie HttpOnly refresh token bật withCredentials: true; viewport chuẩn 1280x800 (và 360x800 cho responsive). |
| 6 | **Các bước thực hiện** | 1. Mở /login (route=/login; state.from=/profile).<br>2. Mock POST /api/auth/login trả HTTP 504 (None).<br>3. Nhập tài khoản và bấm Sign In.<br>4. Kiểm tra alert lỗi, nút loading, state điều hướng và localStorage. |
| 7 | **Dữ liệu để kiểm thử** | HTTP 504; body.message=None; route=/login; state.from=/profile |
| 8 | **Kết quả mong đợi** | Gateway Timeout -> tắt loading, hiển thị fallback message. Bảo toàn nguyên vẹn location.state.from='/profile' để nếu người dùng sửa đúng mật khẩu ở lần kế tiếp vẫn quay về đúng /profile. localStorage không chứa jamesthew_token. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu LoginPage.jsx, AuthContext.jsx, ProtectedRoute.jsx, api.js. |

### 195. UI-LOGIN-0195 — Xử lý phản hồi HTTP 504 (no JSON body) trên viewport mobile 360x800 [UI-LOGIN-0195]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 195 |
| 2 | **ID/Mã kiểm thử** | UI-LOGIN-0195 |
| 3 | **Tên kiểm thử** | Xử lý phản hồi HTTP 504 (no JSON body) trên viewport mobile 360x800 [UI-LOGIN-0195] |
| 4 | **Mô tả kiểm thử** | Kiểm tra khả năng phục hồi UI khi POST /api/auth/login trả HTTP 504 trên viewport mobile 360x800. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite dev/preview build qua API Gateway (:8080) hoặc MSW/axios mock cô lập; localStorage sạch trước mỗi case; cookie HttpOnly refresh token bật withCredentials: true; viewport chuẩn 1280x800 (và 360x800 cho responsive). |
| 6 | **Các bước thực hiện** | 1. Mở /login (route=/login; viewport=360x800).<br>2. Mock POST /api/auth/login trả HTTP 504 (None).<br>3. Nhập tài khoản và bấm Sign In.<br>4. Kiểm tra alert lỗi, nút loading, state điều hướng và localStorage. |
| 7 | **Dữ liệu để kiểm thử** | HTTP 504; body.message=None; route=/login; viewport=360x800 |
| 8 | **Kết quả mong đợi** | Gateway Timeout -> tắt loading, hiển thị fallback message. Khung alert-danger tự ngắt dòng trong màn hình 360px, không tràn ngang và không che khuất nút Sign In. localStorage không chứa jamesthew_token. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu LoginPage.jsx, AuthContext.jsx, ProtectedRoute.jsx, api.js. |

### 196. UI-LOGIN-0196 — Xử lý phản hồi HTTP 200 (success=false với message tùy chỉnh) từ /login trực tiếp [UI-LOGIN-0196]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 196 |
| 2 | **ID/Mã kiểm thử** | UI-LOGIN-0196 |
| 3 | **Tên kiểm thử** | Xử lý phản hồi HTTP 200 (success=false với message tùy chỉnh) từ /login trực tiếp [UI-LOGIN-0196] |
| 4 | **Mô tả kiểm thử** | Kiểm tra khả năng phục hồi UI khi POST /api/auth/login trả HTTP 200 từ /login trực tiếp. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite dev/preview build qua API Gateway (:8080) hoặc MSW/axios mock cô lập; localStorage sạch trước mỗi case; cookie HttpOnly refresh token bật withCredentials: true; viewport chuẩn 1280x800 (và 360x800 cho responsive). |
| 6 | **Các bước thực hiện** | 1. Mở /login (route=/login; state=null).<br>2. Mock POST /api/auth/login trả HTTP 200 ('success=false với message tùy chỉnh').<br>3. Nhập tài khoản và bấm Sign In.<br>4. Kiểm tra alert lỗi, nút loading, state điều hướng và localStorage. |
| 7 | **Dữ liệu để kiểm thử** | HTTP 200; body.message='success=false với message tùy chỉnh'; route=/login; state=null |
| 8 | **Kết quả mong đợi** | login() trả { success: false, message } -> LoginPage hiện đúng message đó. Giữ nguyên người dùng tại /login, focus vẫn thao tác lại được trên #login-email/#login-password. localStorage không chứa jamesthew_token. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu LoginPage.jsx, AuthContext.jsx, ProtectedRoute.jsx, api.js. |

### 197. UI-LOGIN-0197 — Xử lý phản hồi HTTP 200 (success=false với message tùy chỉnh) từ redirect ProtectedRoute (/profile) [UI-LOGIN-0197]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 197 |
| 2 | **ID/Mã kiểm thử** | UI-LOGIN-0197 |
| 3 | **Tên kiểm thử** | Xử lý phản hồi HTTP 200 (success=false với message tùy chỉnh) từ redirect ProtectedRoute (/profile) [UI-LOGIN-0197] |
| 4 | **Mô tả kiểm thử** | Kiểm tra khả năng phục hồi UI khi POST /api/auth/login trả HTTP 200 từ redirect ProtectedRoute (/profile). |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite dev/preview build qua API Gateway (:8080) hoặc MSW/axios mock cô lập; localStorage sạch trước mỗi case; cookie HttpOnly refresh token bật withCredentials: true; viewport chuẩn 1280x800 (và 360x800 cho responsive). |
| 6 | **Các bước thực hiện** | 1. Mở /login (route=/login; state.from=/profile).<br>2. Mock POST /api/auth/login trả HTTP 200 ('success=false với message tùy chỉnh').<br>3. Nhập tài khoản và bấm Sign In.<br>4. Kiểm tra alert lỗi, nút loading, state điều hướng và localStorage. |
| 7 | **Dữ liệu để kiểm thử** | HTTP 200; body.message='success=false với message tùy chỉnh'; route=/login; state.from=/profile |
| 8 | **Kết quả mong đợi** | login() trả { success: false, message } -> LoginPage hiện đúng message đó. Bảo toàn nguyên vẹn location.state.from='/profile' để nếu người dùng sửa đúng mật khẩu ở lần kế tiếp vẫn quay về đúng /profile. localStorage không chứa jamesthew_token. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu LoginPage.jsx, AuthContext.jsx, ProtectedRoute.jsx, api.js. |

### 198. UI-LOGIN-0198 — Xử lý phản hồi HTTP 200 (success=false với message tùy chỉnh) trên viewport mobile 360x800 [UI-LOGIN-0198]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 198 |
| 2 | **ID/Mã kiểm thử** | UI-LOGIN-0198 |
| 3 | **Tên kiểm thử** | Xử lý phản hồi HTTP 200 (success=false với message tùy chỉnh) trên viewport mobile 360x800 [UI-LOGIN-0198] |
| 4 | **Mô tả kiểm thử** | Kiểm tra khả năng phục hồi UI khi POST /api/auth/login trả HTTP 200 trên viewport mobile 360x800. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite dev/preview build qua API Gateway (:8080) hoặc MSW/axios mock cô lập; localStorage sạch trước mỗi case; cookie HttpOnly refresh token bật withCredentials: true; viewport chuẩn 1280x800 (và 360x800 cho responsive). |
| 6 | **Các bước thực hiện** | 1. Mở /login (route=/login; viewport=360x800).<br>2. Mock POST /api/auth/login trả HTTP 200 ('success=false với message tùy chỉnh').<br>3. Nhập tài khoản và bấm Sign In.<br>4. Kiểm tra alert lỗi, nút loading, state điều hướng và localStorage. |
| 7 | **Dữ liệu để kiểm thử** | HTTP 200; body.message='success=false với message tùy chỉnh'; route=/login; viewport=360x800 |
| 8 | **Kết quả mong đợi** | login() trả { success: false, message } -> LoginPage hiện đúng message đó. Khung alert-danger tự ngắt dòng trong màn hình 360px, không tràn ngang và không che khuất nút Sign In. localStorage không chứa jamesthew_token. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu LoginPage.jsx, AuthContext.jsx, ProtectedRoute.jsx, api.js. |

### 199. UI-LOGIN-0199 — Xử lý phản hồi HTTP 200 (success=false không có message) từ /login trực tiếp [UI-LOGIN-0199]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 199 |
| 2 | **ID/Mã kiểm thử** | UI-LOGIN-0199 |
| 3 | **Tên kiểm thử** | Xử lý phản hồi HTTP 200 (success=false không có message) từ /login trực tiếp [UI-LOGIN-0199] |
| 4 | **Mô tả kiểm thử** | Kiểm tra khả năng phục hồi UI khi POST /api/auth/login trả HTTP 200 từ /login trực tiếp. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite dev/preview build qua API Gateway (:8080) hoặc MSW/axios mock cô lập; localStorage sạch trước mỗi case; cookie HttpOnly refresh token bật withCredentials: true; viewport chuẩn 1280x800 (và 360x800 cho responsive). |
| 6 | **Các bước thực hiện** | 1. Mở /login (route=/login; state=null).<br>2. Mock POST /api/auth/login trả HTTP 200 ('success=false không có message').<br>3. Nhập tài khoản và bấm Sign In.<br>4. Kiểm tra alert lỗi, nút loading, state điều hướng và localStorage. |
| 7 | **Dữ liệu để kiểm thử** | HTTP 200; body.message='success=false không có message'; route=/login; state=null |
| 8 | **Kết quả mong đợi** | LoginPage hiện fallback 'Login failed' hoặc 'Invalid credentials. Please verify your password.'. Giữ nguyên người dùng tại /login, focus vẫn thao tác lại được trên #login-email/#login-password. localStorage không chứa jamesthew_token. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu LoginPage.jsx, AuthContext.jsx, ProtectedRoute.jsx, api.js. |

### 200. UI-LOGIN-0200 — Xử lý phản hồi HTTP 200 (success=false không có message) từ redirect ProtectedRoute (/profile) [UI-LOGIN-0200]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 200 |
| 2 | **ID/Mã kiểm thử** | UI-LOGIN-0200 |
| 3 | **Tên kiểm thử** | Xử lý phản hồi HTTP 200 (success=false không có message) từ redirect ProtectedRoute (/profile) [UI-LOGIN-0200] |
| 4 | **Mô tả kiểm thử** | Kiểm tra khả năng phục hồi UI khi POST /api/auth/login trả HTTP 200 từ redirect ProtectedRoute (/profile). |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite dev/preview build qua API Gateway (:8080) hoặc MSW/axios mock cô lập; localStorage sạch trước mỗi case; cookie HttpOnly refresh token bật withCredentials: true; viewport chuẩn 1280x800 (và 360x800 cho responsive). |
| 6 | **Các bước thực hiện** | 1. Mở /login (route=/login; state.from=/profile).<br>2. Mock POST /api/auth/login trả HTTP 200 ('success=false không có message').<br>3. Nhập tài khoản và bấm Sign In.<br>4. Kiểm tra alert lỗi, nút loading, state điều hướng và localStorage. |
| 7 | **Dữ liệu để kiểm thử** | HTTP 200; body.message='success=false không có message'; route=/login; state.from=/profile |
| 8 | **Kết quả mong đợi** | LoginPage hiện fallback 'Login failed' hoặc 'Invalid credentials. Please verify your password.'. Bảo toàn nguyên vẹn location.state.from='/profile' để nếu người dùng sửa đúng mật khẩu ở lần kế tiếp vẫn quay về đúng /profile. localStorage không chứa jamesthew_token. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu LoginPage.jsx, AuthContext.jsx, ProtectedRoute.jsx, api.js. |

### 201. UI-LOGIN-0201 — Xử lý phản hồi HTTP 200 (success=false không có message) trên viewport mobile 360x800 [UI-LOGIN-0201]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 201 |
| 2 | **ID/Mã kiểm thử** | UI-LOGIN-0201 |
| 3 | **Tên kiểm thử** | Xử lý phản hồi HTTP 200 (success=false không có message) trên viewport mobile 360x800 [UI-LOGIN-0201] |
| 4 | **Mô tả kiểm thử** | Kiểm tra khả năng phục hồi UI khi POST /api/auth/login trả HTTP 200 trên viewport mobile 360x800. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite dev/preview build qua API Gateway (:8080) hoặc MSW/axios mock cô lập; localStorage sạch trước mỗi case; cookie HttpOnly refresh token bật withCredentials: true; viewport chuẩn 1280x800 (và 360x800 cho responsive). |
| 6 | **Các bước thực hiện** | 1. Mở /login (route=/login; viewport=360x800).<br>2. Mock POST /api/auth/login trả HTTP 200 ('success=false không có message').<br>3. Nhập tài khoản và bấm Sign In.<br>4. Kiểm tra alert lỗi, nút loading, state điều hướng và localStorage. |
| 7 | **Dữ liệu để kiểm thử** | HTTP 200; body.message='success=false không có message'; route=/login; viewport=360x800 |
| 8 | **Kết quả mong đợi** | LoginPage hiện fallback 'Login failed' hoặc 'Invalid credentials. Please verify your password.'. Khung alert-danger tự ngắt dòng trong màn hình 360px, không tràn ngang và không che khuất nút Sign In. localStorage không chứa jamesthew_token. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu LoginPage.jsx, AuthContext.jsx, ProtectedRoute.jsx, api.js. |

### 202. UI-LOGIN-0202 — Xóa localStorage ở Tab 2 trong lúc Tab 1 đang mở trang bảo vệ [UI-LOGIN-0202]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 202 |
| 2 | **ID/Mã kiểm thử** | UI-LOGIN-0202 |
| 3 | **Tên kiểm thử** | Xóa localStorage ở Tab 2 trong lúc Tab 1 đang mở trang bảo vệ [UI-LOGIN-0202] |
| 4 | **Mô tả kiểm thử** | Kiểm tra biên phiên trình duyệt trên /login: Xóa localStorage ở Tab 2 trong lúc Tab 1 đang mở trang bảo vệ. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite dev/preview build qua API Gateway (:8080) hoặc MSW/axios mock cô lập; localStorage sạch trước mỗi case; cookie HttpOnly refresh token bật withCredentials: true; viewport chuẩn 1280x800 (và 360x800 cho responsive). |
| 6 | **Các bước thực hiện** | 1. Thiết lập kịch bản trình duyệt.<br>2. Thực hiện thao tác.<br>3. Quan sát DOM và network. |
| 7 | **Dữ liệu để kiểm thử** | Tab 1 mở /profile; Tab 2 chạy localStorage.removeItem('jamesthew_token') |
| 8 | **Kết quả mong đợi** | Khi Tab 1 gọi API tiếp theo nhận 401 -> refresh thất bại hoặc yêu cầu đăng nhập lại; ghi nhận có cần storage event listener hay không. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu LoginPage.jsx, AuthContext.jsx, ProtectedRoute.jsx, api.js. |

### 203. UI-LOGIN-0203 — Trình duyệt chặn cookie bên thứ 3 nhưng cùng origin qua Gateway (/api/auth/refresh-token) [UI-LOGIN-0203]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 203 |
| 2 | **ID/Mã kiểm thử** | UI-LOGIN-0203 |
| 3 | **Tên kiểm thử** | Trình duyệt chặn cookie bên thứ 3 nhưng cùng origin qua Gateway (/api/auth/refresh-token) [UI-LOGIN-0203] |
| 4 | **Mô tả kiểm thử** | Kiểm tra biên phiên trình duyệt trên /login: Trình duyệt chặn cookie bên thứ 3 nhưng cùng origin qua Gateway (/api/auth/refresh-token). |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite dev/preview build qua API Gateway (:8080) hoặc MSW/axios mock cô lập; localStorage sạch trước mỗi case; cookie HttpOnly refresh token bật withCredentials: true; viewport chuẩn 1280x800 (và 360x800 cho responsive). |
| 6 | **Các bước thực hiện** | 1. Thiết lập kịch bản trình duyệt.<br>2. Thực hiện thao tác.<br>3. Quan sát DOM và network. |
| 7 | **Dữ liệu để kiểm thử** | Same-origin proxy :8080 -> withCredentials:true |
| 8 | **Kết quả mong đợi** | Cookie refresh cùng origin vẫn gửi bình thường khi đi qua API Gateway. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu LoginPage.jsx, AuthContext.jsx, ProtectedRoute.jsx, api.js. |

### 204. UI-LOGIN-0204 — Mở /login bằng phím Tab từ thanh Navbar: thứ tự focus hợp lý [UI-LOGIN-0204]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 204 |
| 2 | **ID/Mã kiểm thử** | UI-LOGIN-0204 |
| 3 | **Tên kiểm thử** | Mở /login bằng phím Tab từ thanh Navbar: thứ tự focus hợp lý [UI-LOGIN-0204] |
| 4 | **Mô tả kiểm thử** | Kiểm tra biên phiên trình duyệt trên /login: Mở /login bằng phím Tab từ thanh Navbar: thứ tự focus hợp lý. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite dev/preview build qua API Gateway (:8080) hoặc MSW/axios mock cô lập; localStorage sạch trước mỗi case; cookie HttpOnly refresh token bật withCredentials: true; viewport chuẩn 1280x800 (và 360x800 cho responsive). |
| 6 | **Các bước thực hiện** | 1. Thiết lập kịch bản trình duyệt.<br>2. Thực hiện thao tác.<br>3. Quan sát DOM và network. |
| 7 | **Dữ liệu để kiểm thử** | Nhấn Tab liên tiếp từ skip/brand -> nav -> #login-email -> #login-password -> nút Show password -> Sign In -> Register link |
| 8 | **Kết quả mong đợi** | Thứ tự focus tuyến tính từ trên xuống dưới, không nhảy vòng hay bẫy focus. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu LoginPage.jsx, AuthContext.jsx, ProtectedRoute.jsx, api.js. |

### 205. UI-LOGIN-0205 — F5 tải lại trang /login sau khi hiển thị lỗi 401 [UI-LOGIN-0205]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 205 |
| 2 | **ID/Mã kiểm thử** | UI-LOGIN-0205 |
| 3 | **Tên kiểm thử** | F5 tải lại trang /login sau khi hiển thị lỗi 401 [UI-LOGIN-0205] |
| 4 | **Mô tả kiểm thử** | Kiểm tra biên phiên trình duyệt trên /login: F5 tải lại trang /login sau khi hiển thị lỗi 401. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite dev/preview build qua API Gateway (:8080) hoặc MSW/axios mock cô lập; localStorage sạch trước mỗi case; cookie HttpOnly refresh token bật withCredentials: true; viewport chuẩn 1280x800 (và 360x800 cho responsive). |
| 6 | **Các bước thực hiện** | 1. Thiết lập kịch bản trình duyệt.<br>2. Thực hiện thao tác.<br>3. Quan sát DOM và network. |
| 7 | **Dữ liệu để kiểm thử** | Đang có alert lỗi -> nhấn F5 |
| 8 | **Kết quả mong đợi** | Form sạch trở lại, không giữ lỗi cũ hay mật khẩu trong DOM. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu LoginPage.jsx, AuthContext.jsx, ProtectedRoute.jsx, api.js. |

### 206. UI-LOGIN-0206 — Navbar & UserMenu [Guest] trên Desktop 1280x800 [UI-LOGIN-0206]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 206 |
| 2 | **ID/Mã kiểm thử** | UI-LOGIN-0206 |
| 3 | **Tên kiểm thử** | Navbar & UserMenu [Guest] trên Desktop 1280x800 [UI-LOGIN-0206] |
| 4 | **Mô tả kiểm thử** | Xác minh hiển thị menu điều hướng và hành động phiên đăng nhập cho Guest ở Desktop 1280x800. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite dev/preview build qua API Gateway (:8080) hoặc MSW/axios mock cô lập; localStorage sạch trước mỗi case; cookie HttpOnly refresh token bật withCredentials: true; viewport chuẩn 1280x800 (và 360x800 cho responsive). |
| 6 | **Các bước thực hiện** | 1. Thiết lập phiên Guest ở viewport 1280x800.<br>2. Mở menu điều hướng (bấm hamburger nếu mobile 1280x800) và kiểm tra các mục UserMenu. |
| 7 | **Dữ liệu để kiểm thử** | actor=Guest; viewport=1280x800 |
| 8 | **Kết quả mong đợi** | Hiển thị liên kết Login và Register; không hiển thị chuông thông báo hay UserMenu. Thanh điều hướng ngang hiển thị trực tiếp đầy đủ liên kết, không hiện nút hamburger thu gọn. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu LoginPage.jsx, AuthContext.jsx, ProtectedRoute.jsx, api.js. |

### 207. UI-LOGIN-0207 — Navbar & UserMenu [Guest] trên Tablet 768x1024 [UI-LOGIN-0207]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 207 |
| 2 | **ID/Mã kiểm thử** | UI-LOGIN-0207 |
| 3 | **Tên kiểm thử** | Navbar & UserMenu [Guest] trên Tablet 768x1024 [UI-LOGIN-0207] |
| 4 | **Mô tả kiểm thử** | Xác minh hiển thị menu điều hướng và hành động phiên đăng nhập cho Guest ở Tablet 768x1024. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite dev/preview build qua API Gateway (:8080) hoặc MSW/axios mock cô lập; localStorage sạch trước mỗi case; cookie HttpOnly refresh token bật withCredentials: true; viewport chuẩn 1280x800 (và 360x800 cho responsive). |
| 6 | **Các bước thực hiện** | 1. Thiết lập phiên Guest ở viewport 768x1024.<br>2. Mở menu điều hướng (bấm hamburger nếu mobile 768x1024) và kiểm tra các mục UserMenu. |
| 7 | **Dữ liệu để kiểm thử** | actor=Guest; viewport=768x1024 |
| 8 | **Kết quả mong đợi** | Hiển thị liên kết Login và Register; không hiển thị chuông thông báo hay UserMenu. Bố cục điều hướng co giãn cân đối ở 768px, logo và cụm UserMenu/CTA không chồng lấp. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu LoginPage.jsx, AuthContext.jsx, ProtectedRoute.jsx, api.js. |

### 208. UI-LOGIN-0208 — Navbar & UserMenu [Guest] trên Mobile 360x800 (menu thu gọn) [UI-LOGIN-0208]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 208 |
| 2 | **ID/Mã kiểm thử** | UI-LOGIN-0208 |
| 3 | **Tên kiểm thử** | Navbar & UserMenu [Guest] trên Mobile 360x800 (menu thu gọn) [UI-LOGIN-0208] |
| 4 | **Mô tả kiểm thử** | Xác minh hiển thị menu điều hướng và hành động phiên đăng nhập cho Guest ở Mobile 360x800 (menu thu gọn). |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite dev/preview build qua API Gateway (:8080) hoặc MSW/axios mock cô lập; localStorage sạch trước mỗi case; cookie HttpOnly refresh token bật withCredentials: true; viewport chuẩn 1280x800 (và 360x800 cho responsive). |
| 6 | **Các bước thực hiện** | 1. Thiết lập phiên Guest ở viewport 360x800.<br>2. Mở menu điều hướng (bấm hamburger nếu mobile 360x800) và kiểm tra các mục UserMenu. |
| 7 | **Dữ liệu để kiểm thử** | actor=Guest; viewport=360x800 |
| 8 | **Kết quả mong đợi** | Hiển thị liên kết Login và Register; không hiển thị chuông thông báo hay UserMenu. Navbar thu gọn sau nút hamburger toggle; khi mở menu dọc hiển thị đủ mục thao tác chạm >= 44px và không tràn ngang. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu LoginPage.jsx, AuthContext.jsx, ProtectedRoute.jsx, api.js. |

### 209. UI-LOGIN-0209 — Navbar & UserMenu [Member active] trên Desktop 1280x800 [UI-LOGIN-0209]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 209 |
| 2 | **ID/Mã kiểm thử** | UI-LOGIN-0209 |
| 3 | **Tên kiểm thử** | Navbar & UserMenu [Member active] trên Desktop 1280x800 [UI-LOGIN-0209] |
| 4 | **Mô tả kiểm thử** | Xác minh hiển thị menu điều hướng và hành động phiên đăng nhập cho Member active ở Desktop 1280x800. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite dev/preview build qua API Gateway (:8080) hoặc MSW/axios mock cô lập; localStorage sạch trước mỗi case; cookie HttpOnly refresh token bật withCredentials: true; viewport chuẩn 1280x800 (và 360x800 cho responsive). |
| 6 | **Các bước thực hiện** | 1. Thiết lập phiên Member active ở viewport 1280x800.<br>2. Mở menu điều hướng (bấm hamburger nếu mobile 1280x800) và kiểm tra các mục UserMenu. |
| 7 | **Dữ liệu để kiểm thử** | actor=Member active; viewport=1280x800 |
| 8 | **Kết quả mong đợi** | Hiển thị UserMenu với Profile, My Recipes, nút Sign Out và NotificationDropdown; không thấy Admin Dashboard. Thanh điều hướng ngang hiển thị trực tiếp đầy đủ liên kết, không hiện nút hamburger thu gọn. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu LoginPage.jsx, AuthContext.jsx, ProtectedRoute.jsx, api.js. |

### 210. UI-LOGIN-0210 — Navbar & UserMenu [Member active] trên Tablet 768x1024 [UI-LOGIN-0210]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 210 |
| 2 | **ID/Mã kiểm thử** | UI-LOGIN-0210 |
| 3 | **Tên kiểm thử** | Navbar & UserMenu [Member active] trên Tablet 768x1024 [UI-LOGIN-0210] |
| 4 | **Mô tả kiểm thử** | Xác minh hiển thị menu điều hướng và hành động phiên đăng nhập cho Member active ở Tablet 768x1024. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite dev/preview build qua API Gateway (:8080) hoặc MSW/axios mock cô lập; localStorage sạch trước mỗi case; cookie HttpOnly refresh token bật withCredentials: true; viewport chuẩn 1280x800 (và 360x800 cho responsive). |
| 6 | **Các bước thực hiện** | 1. Thiết lập phiên Member active ở viewport 768x1024.<br>2. Mở menu điều hướng (bấm hamburger nếu mobile 768x1024) và kiểm tra các mục UserMenu. |
| 7 | **Dữ liệu để kiểm thử** | actor=Member active; viewport=768x1024 |
| 8 | **Kết quả mong đợi** | Hiển thị UserMenu với Profile, My Recipes, nút Sign Out và NotificationDropdown; không thấy Admin Dashboard. Bố cục điều hướng co giãn cân đối ở 768px, logo và cụm UserMenu/CTA không chồng lấp. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu LoginPage.jsx, AuthContext.jsx, ProtectedRoute.jsx, api.js. |

### 211. UI-LOGIN-0211 — Navbar & UserMenu [Member active] trên Mobile 360x800 (menu thu gọn) [UI-LOGIN-0211]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 211 |
| 2 | **ID/Mã kiểm thử** | UI-LOGIN-0211 |
| 3 | **Tên kiểm thử** | Navbar & UserMenu [Member active] trên Mobile 360x800 (menu thu gọn) [UI-LOGIN-0211] |
| 4 | **Mô tả kiểm thử** | Xác minh hiển thị menu điều hướng và hành động phiên đăng nhập cho Member active ở Mobile 360x800 (menu thu gọn). |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite dev/preview build qua API Gateway (:8080) hoặc MSW/axios mock cô lập; localStorage sạch trước mỗi case; cookie HttpOnly refresh token bật withCredentials: true; viewport chuẩn 1280x800 (và 360x800 cho responsive). |
| 6 | **Các bước thực hiện** | 1. Thiết lập phiên Member active ở viewport 360x800.<br>2. Mở menu điều hướng (bấm hamburger nếu mobile 360x800) và kiểm tra các mục UserMenu. |
| 7 | **Dữ liệu để kiểm thử** | actor=Member active; viewport=360x800 |
| 8 | **Kết quả mong đợi** | Hiển thị UserMenu với Profile, My Recipes, nút Sign Out và NotificationDropdown; không thấy Admin Dashboard. Navbar thu gọn sau nút hamburger toggle; khi mở menu dọc hiển thị đủ mục thao tác chạm >= 44px và không tràn ngang. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu LoginPage.jsx, AuthContext.jsx, ProtectedRoute.jsx, api.js. |

### 212. UI-LOGIN-0212 — Navbar & UserMenu [Member expired] trên Desktop 1280x800 [UI-LOGIN-0212]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 212 |
| 2 | **ID/Mã kiểm thử** | UI-LOGIN-0212 |
| 3 | **Tên kiểm thử** | Navbar & UserMenu [Member expired] trên Desktop 1280x800 [UI-LOGIN-0212] |
| 4 | **Mô tả kiểm thử** | Xác minh hiển thị menu điều hướng và hành động phiên đăng nhập cho Member expired ở Desktop 1280x800. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite dev/preview build qua API Gateway (:8080) hoặc MSW/axios mock cô lập; localStorage sạch trước mỗi case; cookie HttpOnly refresh token bật withCredentials: true; viewport chuẩn 1280x800 (và 360x800 cho responsive). |
| 6 | **Các bước thực hiện** | 1. Thiết lập phiên Member expired ở viewport 1280x800.<br>2. Mở menu điều hướng (bấm hamburger nếu mobile 1280x800) và kiểm tra các mục UserMenu. |
| 7 | **Dữ liệu để kiểm thử** | actor=Member expired; viewport=1280x800 |
| 8 | **Kết quả mong đợi** | Hiển thị UserMenu và cảnh báo/liên kết gia hạn ở Profile; không thấy Admin Dashboard. Thanh điều hướng ngang hiển thị trực tiếp đầy đủ liên kết, không hiện nút hamburger thu gọn. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu LoginPage.jsx, AuthContext.jsx, ProtectedRoute.jsx, api.js. |

### 213. UI-LOGIN-0213 — Navbar & UserMenu [Member expired] trên Tablet 768x1024 [UI-LOGIN-0213]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 213 |
| 2 | **ID/Mã kiểm thử** | UI-LOGIN-0213 |
| 3 | **Tên kiểm thử** | Navbar & UserMenu [Member expired] trên Tablet 768x1024 [UI-LOGIN-0213] |
| 4 | **Mô tả kiểm thử** | Xác minh hiển thị menu điều hướng và hành động phiên đăng nhập cho Member expired ở Tablet 768x1024. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite dev/preview build qua API Gateway (:8080) hoặc MSW/axios mock cô lập; localStorage sạch trước mỗi case; cookie HttpOnly refresh token bật withCredentials: true; viewport chuẩn 1280x800 (và 360x800 cho responsive). |
| 6 | **Các bước thực hiện** | 1. Thiết lập phiên Member expired ở viewport 768x1024.<br>2. Mở menu điều hướng (bấm hamburger nếu mobile 768x1024) và kiểm tra các mục UserMenu. |
| 7 | **Dữ liệu để kiểm thử** | actor=Member expired; viewport=768x1024 |
| 8 | **Kết quả mong đợi** | Hiển thị UserMenu và cảnh báo/liên kết gia hạn ở Profile; không thấy Admin Dashboard. Bố cục điều hướng co giãn cân đối ở 768px, logo và cụm UserMenu/CTA không chồng lấp. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu LoginPage.jsx, AuthContext.jsx, ProtectedRoute.jsx, api.js. |

### 214. UI-LOGIN-0214 — Navbar & UserMenu [Member expired] trên Mobile 360x800 (menu thu gọn) [UI-LOGIN-0214]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 214 |
| 2 | **ID/Mã kiểm thử** | UI-LOGIN-0214 |
| 3 | **Tên kiểm thử** | Navbar & UserMenu [Member expired] trên Mobile 360x800 (menu thu gọn) [UI-LOGIN-0214] |
| 4 | **Mô tả kiểm thử** | Xác minh hiển thị menu điều hướng và hành động phiên đăng nhập cho Member expired ở Mobile 360x800 (menu thu gọn). |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite dev/preview build qua API Gateway (:8080) hoặc MSW/axios mock cô lập; localStorage sạch trước mỗi case; cookie HttpOnly refresh token bật withCredentials: true; viewport chuẩn 1280x800 (và 360x800 cho responsive). |
| 6 | **Các bước thực hiện** | 1. Thiết lập phiên Member expired ở viewport 360x800.<br>2. Mở menu điều hướng (bấm hamburger nếu mobile 360x800) và kiểm tra các mục UserMenu. |
| 7 | **Dữ liệu để kiểm thử** | actor=Member expired; viewport=360x800 |
| 8 | **Kết quả mong đợi** | Hiển thị UserMenu và cảnh báo/liên kết gia hạn ở Profile; không thấy Admin Dashboard. Navbar thu gọn sau nút hamburger toggle; khi mở menu dọc hiển thị đủ mục thao tác chạm >= 44px và không tràn ngang. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu LoginPage.jsx, AuthContext.jsx, ProtectedRoute.jsx, api.js. |

### 215. UI-LOGIN-0215 — Navbar & UserMenu [Chef] trên Desktop 1280x800 [UI-LOGIN-0215]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 215 |
| 2 | **ID/Mã kiểm thử** | UI-LOGIN-0215 |
| 3 | **Tên kiểm thử** | Navbar & UserMenu [Chef] trên Desktop 1280x800 [UI-LOGIN-0215] |
| 4 | **Mô tả kiểm thử** | Xác minh hiển thị menu điều hướng và hành động phiên đăng nhập cho Chef ở Desktop 1280x800. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite dev/preview build qua API Gateway (:8080) hoặc MSW/axios mock cô lập; localStorage sạch trước mỗi case; cookie HttpOnly refresh token bật withCredentials: true; viewport chuẩn 1280x800 (và 360x800 cho responsive). |
| 6 | **Các bước thực hiện** | 1. Thiết lập phiên Chef ở viewport 1280x800.<br>2. Mở menu điều hướng (bấm hamburger nếu mobile 1280x800) và kiểm tra các mục UserMenu. |
| 7 | **Dữ liệu để kiểm thử** | actor=Chef; viewport=1280x800 |
| 8 | **Kết quả mong đợi** | Hiển thị UserMenu với Chef Studio (/chef), My Recipes, Profile và Sign Out; không thấy Admin Dashboard. Thanh điều hướng ngang hiển thị trực tiếp đầy đủ liên kết, không hiện nút hamburger thu gọn. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu LoginPage.jsx, AuthContext.jsx, ProtectedRoute.jsx, api.js. |

### 216. UI-LOGIN-0216 — Navbar & UserMenu [Chef] trên Tablet 768x1024 [UI-LOGIN-0216]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 216 |
| 2 | **ID/Mã kiểm thử** | UI-LOGIN-0216 |
| 3 | **Tên kiểm thử** | Navbar & UserMenu [Chef] trên Tablet 768x1024 [UI-LOGIN-0216] |
| 4 | **Mô tả kiểm thử** | Xác minh hiển thị menu điều hướng và hành động phiên đăng nhập cho Chef ở Tablet 768x1024. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite dev/preview build qua API Gateway (:8080) hoặc MSW/axios mock cô lập; localStorage sạch trước mỗi case; cookie HttpOnly refresh token bật withCredentials: true; viewport chuẩn 1280x800 (và 360x800 cho responsive). |
| 6 | **Các bước thực hiện** | 1. Thiết lập phiên Chef ở viewport 768x1024.<br>2. Mở menu điều hướng (bấm hamburger nếu mobile 768x1024) và kiểm tra các mục UserMenu. |
| 7 | **Dữ liệu để kiểm thử** | actor=Chef; viewport=768x1024 |
| 8 | **Kết quả mong đợi** | Hiển thị UserMenu với Chef Studio (/chef), My Recipes, Profile và Sign Out; không thấy Admin Dashboard. Bố cục điều hướng co giãn cân đối ở 768px, logo và cụm UserMenu/CTA không chồng lấp. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu LoginPage.jsx, AuthContext.jsx, ProtectedRoute.jsx, api.js. |

### 217. UI-LOGIN-0217 — Navbar & UserMenu [Chef] trên Mobile 360x800 (menu thu gọn) [UI-LOGIN-0217]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 217 |
| 2 | **ID/Mã kiểm thử** | UI-LOGIN-0217 |
| 3 | **Tên kiểm thử** | Navbar & UserMenu [Chef] trên Mobile 360x800 (menu thu gọn) [UI-LOGIN-0217] |
| 4 | **Mô tả kiểm thử** | Xác minh hiển thị menu điều hướng và hành động phiên đăng nhập cho Chef ở Mobile 360x800 (menu thu gọn). |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite dev/preview build qua API Gateway (:8080) hoặc MSW/axios mock cô lập; localStorage sạch trước mỗi case; cookie HttpOnly refresh token bật withCredentials: true; viewport chuẩn 1280x800 (và 360x800 cho responsive). |
| 6 | **Các bước thực hiện** | 1. Thiết lập phiên Chef ở viewport 360x800.<br>2. Mở menu điều hướng (bấm hamburger nếu mobile 360x800) và kiểm tra các mục UserMenu. |
| 7 | **Dữ liệu để kiểm thử** | actor=Chef; viewport=360x800 |
| 8 | **Kết quả mong đợi** | Hiển thị UserMenu với Chef Studio (/chef), My Recipes, Profile và Sign Out; không thấy Admin Dashboard. Navbar thu gọn sau nút hamburger toggle; khi mở menu dọc hiển thị đủ mục thao tác chạm >= 44px và không tràn ngang. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu LoginPage.jsx, AuthContext.jsx, ProtectedRoute.jsx, api.js. |

### 218. UI-LOGIN-0218 — Navbar & UserMenu [Admin] trên Desktop 1280x800 [UI-LOGIN-0218]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 218 |
| 2 | **ID/Mã kiểm thử** | UI-LOGIN-0218 |
| 3 | **Tên kiểm thử** | Navbar & UserMenu [Admin] trên Desktop 1280x800 [UI-LOGIN-0218] |
| 4 | **Mô tả kiểm thử** | Xác minh hiển thị menu điều hướng và hành động phiên đăng nhập cho Admin ở Desktop 1280x800. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite dev/preview build qua API Gateway (:8080) hoặc MSW/axios mock cô lập; localStorage sạch trước mỗi case; cookie HttpOnly refresh token bật withCredentials: true; viewport chuẩn 1280x800 (và 360x800 cho responsive). |
| 6 | **Các bước thực hiện** | 1. Thiết lập phiên Admin ở viewport 1280x800.<br>2. Mở menu điều hướng (bấm hamburger nếu mobile 1280x800) và kiểm tra các mục UserMenu. |
| 7 | **Dữ liệu để kiểm thử** | actor=Admin; viewport=1280x800 |
| 8 | **Kết quả mong đợi** | Hiển thị UserMenu với Admin Dashboard (/admin), Profile, My Recipes, Sign Out và NotificationDropdown. Thanh điều hướng ngang hiển thị trực tiếp đầy đủ liên kết, không hiện nút hamburger thu gọn. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu LoginPage.jsx, AuthContext.jsx, ProtectedRoute.jsx, api.js. |

### 219. UI-LOGIN-0219 — Navbar & UserMenu [Admin] trên Tablet 768x1024 [UI-LOGIN-0219]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 219 |
| 2 | **ID/Mã kiểm thử** | UI-LOGIN-0219 |
| 3 | **Tên kiểm thử** | Navbar & UserMenu [Admin] trên Tablet 768x1024 [UI-LOGIN-0219] |
| 4 | **Mô tả kiểm thử** | Xác minh hiển thị menu điều hướng và hành động phiên đăng nhập cho Admin ở Tablet 768x1024. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite dev/preview build qua API Gateway (:8080) hoặc MSW/axios mock cô lập; localStorage sạch trước mỗi case; cookie HttpOnly refresh token bật withCredentials: true; viewport chuẩn 1280x800 (và 360x800 cho responsive). |
| 6 | **Các bước thực hiện** | 1. Thiết lập phiên Admin ở viewport 768x1024.<br>2. Mở menu điều hướng (bấm hamburger nếu mobile 768x1024) và kiểm tra các mục UserMenu. |
| 7 | **Dữ liệu để kiểm thử** | actor=Admin; viewport=768x1024 |
| 8 | **Kết quả mong đợi** | Hiển thị UserMenu với Admin Dashboard (/admin), Profile, My Recipes, Sign Out và NotificationDropdown. Bố cục điều hướng co giãn cân đối ở 768px, logo và cụm UserMenu/CTA không chồng lấp. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu LoginPage.jsx, AuthContext.jsx, ProtectedRoute.jsx, api.js. |

### 220. UI-LOGIN-0220 — Navbar & UserMenu [Admin] trên Mobile 360x800 (menu thu gọn) [UI-LOGIN-0220]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 220 |
| 2 | **ID/Mã kiểm thử** | UI-LOGIN-0220 |
| 3 | **Tên kiểm thử** | Navbar & UserMenu [Admin] trên Mobile 360x800 (menu thu gọn) [UI-LOGIN-0220] |
| 4 | **Mô tả kiểm thử** | Xác minh hiển thị menu điều hướng và hành động phiên đăng nhập cho Admin ở Mobile 360x800 (menu thu gọn). |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite dev/preview build qua API Gateway (:8080) hoặc MSW/axios mock cô lập; localStorage sạch trước mỗi case; cookie HttpOnly refresh token bật withCredentials: true; viewport chuẩn 1280x800 (và 360x800 cho responsive). |
| 6 | **Các bước thực hiện** | 1. Thiết lập phiên Admin ở viewport 360x800.<br>2. Mở menu điều hướng (bấm hamburger nếu mobile 360x800) và kiểm tra các mục UserMenu. |
| 7 | **Dữ liệu để kiểm thử** | actor=Admin; viewport=360x800 |
| 8 | **Kết quả mong đợi** | Hiển thị UserMenu với Admin Dashboard (/admin), Profile, My Recipes, Sign Out và NotificationDropdown. Navbar thu gọn sau nút hamburger toggle; khi mở menu dọc hiển thị đủ mục thao tác chạm >= 44px và không tràn ngang. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu LoginPage.jsx, AuthContext.jsx, ProtectedRoute.jsx, api.js. |

### 221. UI-LOGIN-0221 — Interceptor 401 [GET /api/users/profile] (Trang /profile) — 401 lần 1 -> silent refresh 200 -> retry thành công [UI-LOGIN-0221]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 221 |
| 2 | **ID/Mã kiểm thử** | UI-LOGIN-0221 |
| 3 | **Tên kiểm thử** | Interceptor 401 [GET /api/users/profile] (Trang /profile) — 401 lần 1 -> silent refresh 200 -> retry thành công [UI-LOGIN-0221] |
| 4 | **Mô tả kiểm thử** | Kiểm thử cơ chế silent refresh trên endpoint GET /api/users/profile từ Trang /profile. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite dev/preview build qua API Gateway (:8080) hoặc MSW/axios mock cô lập; localStorage sạch trước mỗi case; cookie HttpOnly refresh token bật withCredentials: true; viewport chuẩn 1280x800 (và 360x800 cho responsive). |
| 6 | **Các bước thực hiện** | 1. Mở Trang /profile với JWT sắp hết hạn.<br>2. Thực hiện thao tác kích hoạt request GET /api/users/profile.<br>3. Mock phản hồi (POST /auth/refresh-token -> 200; retry -> 200) và kiểm tra số lần gọi /auth/refresh-token + trạng thái UI tại Trang /profile. |
| 7 | **Dữ liệu để kiểm thử** | endpoint='GET /api/users/profile'; surface='Trang /profile'; POST /auth/refresh-token -> 200; retry -> 200 |
| 8 | **Kết quả mong đợi** | Tại Trang /profile khi gọi GET /api/users/profile: Cập nhật jamesthew_token mới và retry thành công liền mạch cho UI. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu LoginPage.jsx, AuthContext.jsx, ProtectedRoute.jsx, api.js. |

### 222. UI-LOGIN-0222 — Interceptor 401 [GET /api/users/profile] (Trang /profile) — 401 lần 1 -> silent refresh 401 -> xóa token và trả lỗi về caller [UI-LOGIN-0222]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 222 |
| 2 | **ID/Mã kiểm thử** | UI-LOGIN-0222 |
| 3 | **Tên kiểm thử** | Interceptor 401 [GET /api/users/profile] (Trang /profile) — 401 lần 1 -> silent refresh 401 -> xóa token và trả lỗi về caller [UI-LOGIN-0222] |
| 4 | **Mô tả kiểm thử** | Kiểm thử cơ chế silent refresh trên endpoint GET /api/users/profile từ Trang /profile. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite dev/preview build qua API Gateway (:8080) hoặc MSW/axios mock cô lập; localStorage sạch trước mỗi case; cookie HttpOnly refresh token bật withCredentials: true; viewport chuẩn 1280x800 (và 360x800 cho responsive). |
| 6 | **Các bước thực hiện** | 1. Mở Trang /profile với JWT sắp hết hạn.<br>2. Thực hiện thao tác kích hoạt request GET /api/users/profile.<br>3. Mock phản hồi (POST /auth/refresh-token -> 401) và kiểm tra số lần gọi /auth/refresh-token + trạng thái UI tại Trang /profile. |
| 7 | **Dữ liệu để kiểm thử** | endpoint='GET /api/users/profile'; surface='Trang /profile'; POST /auth/refresh-token -> 401 |
| 8 | **Kết quả mong đợi** | Tại Trang /profile khi gọi GET /api/users/profile: Xóa jamesthew_token khỏi localStorage và reject lỗi về component gọi API để hiển thị thông báo/yêu cầu đăng nhập lại. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu LoginPage.jsx, AuthContext.jsx, ProtectedRoute.jsx, api.js. |

### 223. UI-LOGIN-0223 — Interceptor 401 [GET /api/users/profile] (Trang /profile) — 401 lần 1 -> silent refresh 200 -> retry vẫn 401 -> dừng không lặp vô hạn [UI-LOGIN-0223]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 223 |
| 2 | **ID/Mã kiểm thử** | UI-LOGIN-0223 |
| 3 | **Tên kiểm thử** | Interceptor 401 [GET /api/users/profile] (Trang /profile) — 401 lần 1 -> silent refresh 200 -> retry vẫn 401 -> dừng không lặp vô hạn [UI-LOGIN-0223] |
| 4 | **Mô tả kiểm thử** | Kiểm thử cơ chế silent refresh trên endpoint GET /api/users/profile từ Trang /profile. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite dev/preview build qua API Gateway (:8080) hoặc MSW/axios mock cô lập; localStorage sạch trước mỗi case; cookie HttpOnly refresh token bật withCredentials: true; viewport chuẩn 1280x800 (và 360x800 cho responsive). |
| 6 | **Các bước thực hiện** | 1. Mở Trang /profile với JWT sắp hết hạn.<br>2. Thực hiện thao tác kích hoạt request GET /api/users/profile.<br>3. Mock phản hồi (retry lần 2 -> 401) và kiểm tra số lần gọi /auth/refresh-token + trạng thái UI tại Trang /profile. |
| 7 | **Dữ liệu để kiểm thử** | endpoint='GET /api/users/profile'; surface='Trang /profile'; retry lần 2 -> 401 |
| 8 | **Kết quả mong đợi** | Tại Trang /profile khi gọi GET /api/users/profile: Cờ originalRequest._retry=true chặn đệ quy; chỉ gọi POST /api/auth/refresh-token đúng 1 lần duy nhất. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu LoginPage.jsx, AuthContext.jsx, ProtectedRoute.jsx, api.js. |

### 224. UI-LOGIN-0224 — Interceptor 401 [PUT /api/users/profile] (Cập nhật hồ sơ /profile) — 401 lần 1 -> silent refresh 200 -> retry thành công [UI-LOGIN-0224]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 224 |
| 2 | **ID/Mã kiểm thử** | UI-LOGIN-0224 |
| 3 | **Tên kiểm thử** | Interceptor 401 [PUT /api/users/profile] (Cập nhật hồ sơ /profile) — 401 lần 1 -> silent refresh 200 -> retry thành công [UI-LOGIN-0224] |
| 4 | **Mô tả kiểm thử** | Kiểm thử cơ chế silent refresh trên endpoint PUT /api/users/profile từ Cập nhật hồ sơ /profile. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite dev/preview build qua API Gateway (:8080) hoặc MSW/axios mock cô lập; localStorage sạch trước mỗi case; cookie HttpOnly refresh token bật withCredentials: true; viewport chuẩn 1280x800 (và 360x800 cho responsive). |
| 6 | **Các bước thực hiện** | 1. Mở Cập nhật hồ sơ /profile với JWT sắp hết hạn.<br>2. Thực hiện thao tác kích hoạt request PUT /api/users/profile.<br>3. Mock phản hồi (POST /auth/refresh-token -> 200; retry -> 200) và kiểm tra số lần gọi /auth/refresh-token + trạng thái UI tại Cập nhật hồ sơ /profile. |
| 7 | **Dữ liệu để kiểm thử** | endpoint='PUT /api/users/profile'; surface='Cập nhật hồ sơ /profile'; POST /auth/refresh-token -> 200; retry -> 200 |
| 8 | **Kết quả mong đợi** | Tại Cập nhật hồ sơ /profile khi gọi PUT /api/users/profile: Cập nhật jamesthew_token mới và retry thành công liền mạch cho UI. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu LoginPage.jsx, AuthContext.jsx, ProtectedRoute.jsx, api.js. |

### 225. UI-LOGIN-0225 — Interceptor 401 [PUT /api/users/profile] (Cập nhật hồ sơ /profile) — 401 lần 1 -> silent refresh 401 -> xóa token và trả lỗi về caller [UI-LOGIN-0225]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 225 |
| 2 | **ID/Mã kiểm thử** | UI-LOGIN-0225 |
| 3 | **Tên kiểm thử** | Interceptor 401 [PUT /api/users/profile] (Cập nhật hồ sơ /profile) — 401 lần 1 -> silent refresh 401 -> xóa token và trả lỗi về caller [UI-LOGIN-0225] |
| 4 | **Mô tả kiểm thử** | Kiểm thử cơ chế silent refresh trên endpoint PUT /api/users/profile từ Cập nhật hồ sơ /profile. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite dev/preview build qua API Gateway (:8080) hoặc MSW/axios mock cô lập; localStorage sạch trước mỗi case; cookie HttpOnly refresh token bật withCredentials: true; viewport chuẩn 1280x800 (và 360x800 cho responsive). |
| 6 | **Các bước thực hiện** | 1. Mở Cập nhật hồ sơ /profile với JWT sắp hết hạn.<br>2. Thực hiện thao tác kích hoạt request PUT /api/users/profile.<br>3. Mock phản hồi (POST /auth/refresh-token -> 401) và kiểm tra số lần gọi /auth/refresh-token + trạng thái UI tại Cập nhật hồ sơ /profile. |
| 7 | **Dữ liệu để kiểm thử** | endpoint='PUT /api/users/profile'; surface='Cập nhật hồ sơ /profile'; POST /auth/refresh-token -> 401 |
| 8 | **Kết quả mong đợi** | Tại Cập nhật hồ sơ /profile khi gọi PUT /api/users/profile: Xóa jamesthew_token khỏi localStorage và reject lỗi về component gọi API để hiển thị thông báo/yêu cầu đăng nhập lại. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu LoginPage.jsx, AuthContext.jsx, ProtectedRoute.jsx, api.js. |

### 226. UI-LOGIN-0226 — Interceptor 401 [PUT /api/users/profile] (Cập nhật hồ sơ /profile) — 401 lần 1 -> silent refresh 200 -> retry vẫn 401 -> dừng không lặp vô hạn [UI-LOGIN-0226]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 226 |
| 2 | **ID/Mã kiểm thử** | UI-LOGIN-0226 |
| 3 | **Tên kiểm thử** | Interceptor 401 [PUT /api/users/profile] (Cập nhật hồ sơ /profile) — 401 lần 1 -> silent refresh 200 -> retry vẫn 401 -> dừng không lặp vô hạn [UI-LOGIN-0226] |
| 4 | **Mô tả kiểm thử** | Kiểm thử cơ chế silent refresh trên endpoint PUT /api/users/profile từ Cập nhật hồ sơ /profile. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite dev/preview build qua API Gateway (:8080) hoặc MSW/axios mock cô lập; localStorage sạch trước mỗi case; cookie HttpOnly refresh token bật withCredentials: true; viewport chuẩn 1280x800 (và 360x800 cho responsive). |
| 6 | **Các bước thực hiện** | 1. Mở Cập nhật hồ sơ /profile với JWT sắp hết hạn.<br>2. Thực hiện thao tác kích hoạt request PUT /api/users/profile.<br>3. Mock phản hồi (retry lần 2 -> 401) và kiểm tra số lần gọi /auth/refresh-token + trạng thái UI tại Cập nhật hồ sơ /profile. |
| 7 | **Dữ liệu để kiểm thử** | endpoint='PUT /api/users/profile'; surface='Cập nhật hồ sơ /profile'; retry lần 2 -> 401 |
| 8 | **Kết quả mong đợi** | Tại Cập nhật hồ sơ /profile khi gọi PUT /api/users/profile: Cờ originalRequest._retry=true chặn đệ quy; chỉ gọi POST /api/auth/refresh-token đúng 1 lần duy nhất. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu LoginPage.jsx, AuthContext.jsx, ProtectedRoute.jsx, api.js. |

### 227. UI-LOGIN-0227 — Interceptor 401 [POST /api/users/change-password] (Đổi mật khẩu /profile) — 401 lần 1 -> silent refresh 200 -> retry thành công [UI-LOGIN-0227]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 227 |
| 2 | **ID/Mã kiểm thử** | UI-LOGIN-0227 |
| 3 | **Tên kiểm thử** | Interceptor 401 [POST /api/users/change-password] (Đổi mật khẩu /profile) — 401 lần 1 -> silent refresh 200 -> retry thành công [UI-LOGIN-0227] |
| 4 | **Mô tả kiểm thử** | Kiểm thử cơ chế silent refresh trên endpoint POST /api/users/change-password từ Đổi mật khẩu /profile. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite dev/preview build qua API Gateway (:8080) hoặc MSW/axios mock cô lập; localStorage sạch trước mỗi case; cookie HttpOnly refresh token bật withCredentials: true; viewport chuẩn 1280x800 (và 360x800 cho responsive). |
| 6 | **Các bước thực hiện** | 1. Mở Đổi mật khẩu /profile với JWT sắp hết hạn.<br>2. Thực hiện thao tác kích hoạt request POST /api/users/change-password.<br>3. Mock phản hồi (POST /auth/refresh-token -> 200; retry -> 200) và kiểm tra số lần gọi /auth/refresh-token + trạng thái UI tại Đổi mật khẩu /profile. |
| 7 | **Dữ liệu để kiểm thử** | endpoint='POST /api/users/change-password'; surface='Đổi mật khẩu /profile'; POST /auth/refresh-token -> 200; retry -> 200 |
| 8 | **Kết quả mong đợi** | Tại Đổi mật khẩu /profile khi gọi POST /api/users/change-password: Cập nhật jamesthew_token mới và retry thành công liền mạch cho UI. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu LoginPage.jsx, AuthContext.jsx, ProtectedRoute.jsx, api.js. |

### 228. UI-LOGIN-0228 — Interceptor 401 [POST /api/users/change-password] (Đổi mật khẩu /profile) — 401 lần 1 -> silent refresh 401 -> xóa token và trả lỗi về caller [UI-LOGIN-0228]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 228 |
| 2 | **ID/Mã kiểm thử** | UI-LOGIN-0228 |
| 3 | **Tên kiểm thử** | Interceptor 401 [POST /api/users/change-password] (Đổi mật khẩu /profile) — 401 lần 1 -> silent refresh 401 -> xóa token và trả lỗi về caller [UI-LOGIN-0228] |
| 4 | **Mô tả kiểm thử** | Kiểm thử cơ chế silent refresh trên endpoint POST /api/users/change-password từ Đổi mật khẩu /profile. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite dev/preview build qua API Gateway (:8080) hoặc MSW/axios mock cô lập; localStorage sạch trước mỗi case; cookie HttpOnly refresh token bật withCredentials: true; viewport chuẩn 1280x800 (và 360x800 cho responsive). |
| 6 | **Các bước thực hiện** | 1. Mở Đổi mật khẩu /profile với JWT sắp hết hạn.<br>2. Thực hiện thao tác kích hoạt request POST /api/users/change-password.<br>3. Mock phản hồi (POST /auth/refresh-token -> 401) và kiểm tra số lần gọi /auth/refresh-token + trạng thái UI tại Đổi mật khẩu /profile. |
| 7 | **Dữ liệu để kiểm thử** | endpoint='POST /api/users/change-password'; surface='Đổi mật khẩu /profile'; POST /auth/refresh-token -> 401 |
| 8 | **Kết quả mong đợi** | Tại Đổi mật khẩu /profile khi gọi POST /api/users/change-password: Xóa jamesthew_token khỏi localStorage và reject lỗi về component gọi API để hiển thị thông báo/yêu cầu đăng nhập lại. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu LoginPage.jsx, AuthContext.jsx, ProtectedRoute.jsx, api.js. |

### 229. UI-LOGIN-0229 — Interceptor 401 [POST /api/users/change-password] (Đổi mật khẩu /profile) — 401 lần 1 -> silent refresh 200 -> retry vẫn 401 -> dừng không lặp vô hạn [UI-LOGIN-0229]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 229 |
| 2 | **ID/Mã kiểm thử** | UI-LOGIN-0229 |
| 3 | **Tên kiểm thử** | Interceptor 401 [POST /api/users/change-password] (Đổi mật khẩu /profile) — 401 lần 1 -> silent refresh 200 -> retry vẫn 401 -> dừng không lặp vô hạn [UI-LOGIN-0229] |
| 4 | **Mô tả kiểm thử** | Kiểm thử cơ chế silent refresh trên endpoint POST /api/users/change-password từ Đổi mật khẩu /profile. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite dev/preview build qua API Gateway (:8080) hoặc MSW/axios mock cô lập; localStorage sạch trước mỗi case; cookie HttpOnly refresh token bật withCredentials: true; viewport chuẩn 1280x800 (và 360x800 cho responsive). |
| 6 | **Các bước thực hiện** | 1. Mở Đổi mật khẩu /profile với JWT sắp hết hạn.<br>2. Thực hiện thao tác kích hoạt request POST /api/users/change-password.<br>3. Mock phản hồi (retry lần 2 -> 401) và kiểm tra số lần gọi /auth/refresh-token + trạng thái UI tại Đổi mật khẩu /profile. |
| 7 | **Dữ liệu để kiểm thử** | endpoint='POST /api/users/change-password'; surface='Đổi mật khẩu /profile'; retry lần 2 -> 401 |
| 8 | **Kết quả mong đợi** | Tại Đổi mật khẩu /profile khi gọi POST /api/users/change-password: Cờ originalRequest._retry=true chặn đệ quy; chỉ gọi POST /api/auth/refresh-token đúng 1 lần duy nhất. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu LoginPage.jsx, AuthContext.jsx, ProtectedRoute.jsx, api.js. |

### 230. UI-LOGIN-0230 — Interceptor 401 [POST /api/users/subscription/renew] (Gia hạn gói /profile) — 401 lần 1 -> silent refresh 200 -> retry thành công [UI-LOGIN-0230]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 230 |
| 2 | **ID/Mã kiểm thử** | UI-LOGIN-0230 |
| 3 | **Tên kiểm thử** | Interceptor 401 [POST /api/users/subscription/renew] (Gia hạn gói /profile) — 401 lần 1 -> silent refresh 200 -> retry thành công [UI-LOGIN-0230] |
| 4 | **Mô tả kiểm thử** | Kiểm thử cơ chế silent refresh trên endpoint POST /api/users/subscription/renew từ Gia hạn gói /profile. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite dev/preview build qua API Gateway (:8080) hoặc MSW/axios mock cô lập; localStorage sạch trước mỗi case; cookie HttpOnly refresh token bật withCredentials: true; viewport chuẩn 1280x800 (và 360x800 cho responsive). |
| 6 | **Các bước thực hiện** | 1. Mở Gia hạn gói /profile với JWT sắp hết hạn.<br>2. Thực hiện thao tác kích hoạt request POST /api/users/subscription/renew.<br>3. Mock phản hồi (POST /auth/refresh-token -> 200; retry -> 200) và kiểm tra số lần gọi /auth/refresh-token + trạng thái UI tại Gia hạn gói /profile. |
| 7 | **Dữ liệu để kiểm thử** | endpoint='POST /api/users/subscription/renew'; surface='Gia hạn gói /profile'; POST /auth/refresh-token -> 200; retry -> 200 |
| 8 | **Kết quả mong đợi** | Tại Gia hạn gói /profile khi gọi POST /api/users/subscription/renew: Cập nhật jamesthew_token mới và retry thành công liền mạch cho UI. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu LoginPage.jsx, AuthContext.jsx, ProtectedRoute.jsx, api.js. |

### 231. UI-LOGIN-0231 — Interceptor 401 [POST /api/users/subscription/renew] (Gia hạn gói /profile) — 401 lần 1 -> silent refresh 401 -> xóa token và trả lỗi về caller [UI-LOGIN-0231]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 231 |
| 2 | **ID/Mã kiểm thử** | UI-LOGIN-0231 |
| 3 | **Tên kiểm thử** | Interceptor 401 [POST /api/users/subscription/renew] (Gia hạn gói /profile) — 401 lần 1 -> silent refresh 401 -> xóa token và trả lỗi về caller [UI-LOGIN-0231] |
| 4 | **Mô tả kiểm thử** | Kiểm thử cơ chế silent refresh trên endpoint POST /api/users/subscription/renew từ Gia hạn gói /profile. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite dev/preview build qua API Gateway (:8080) hoặc MSW/axios mock cô lập; localStorage sạch trước mỗi case; cookie HttpOnly refresh token bật withCredentials: true; viewport chuẩn 1280x800 (và 360x800 cho responsive). |
| 6 | **Các bước thực hiện** | 1. Mở Gia hạn gói /profile với JWT sắp hết hạn.<br>2. Thực hiện thao tác kích hoạt request POST /api/users/subscription/renew.<br>3. Mock phản hồi (POST /auth/refresh-token -> 401) và kiểm tra số lần gọi /auth/refresh-token + trạng thái UI tại Gia hạn gói /profile. |
| 7 | **Dữ liệu để kiểm thử** | endpoint='POST /api/users/subscription/renew'; surface='Gia hạn gói /profile'; POST /auth/refresh-token -> 401 |
| 8 | **Kết quả mong đợi** | Tại Gia hạn gói /profile khi gọi POST /api/users/subscription/renew: Xóa jamesthew_token khỏi localStorage và reject lỗi về component gọi API để hiển thị thông báo/yêu cầu đăng nhập lại. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu LoginPage.jsx, AuthContext.jsx, ProtectedRoute.jsx, api.js. |

### 232. UI-LOGIN-0232 — Interceptor 401 [POST /api/users/subscription/renew] (Gia hạn gói /profile) — 401 lần 1 -> silent refresh 200 -> retry vẫn 401 -> dừng không lặp vô hạn [UI-LOGIN-0232]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 232 |
| 2 | **ID/Mã kiểm thử** | UI-LOGIN-0232 |
| 3 | **Tên kiểm thử** | Interceptor 401 [POST /api/users/subscription/renew] (Gia hạn gói /profile) — 401 lần 1 -> silent refresh 200 -> retry vẫn 401 -> dừng không lặp vô hạn [UI-LOGIN-0232] |
| 4 | **Mô tả kiểm thử** | Kiểm thử cơ chế silent refresh trên endpoint POST /api/users/subscription/renew từ Gia hạn gói /profile. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite dev/preview build qua API Gateway (:8080) hoặc MSW/axios mock cô lập; localStorage sạch trước mỗi case; cookie HttpOnly refresh token bật withCredentials: true; viewport chuẩn 1280x800 (và 360x800 cho responsive). |
| 6 | **Các bước thực hiện** | 1. Mở Gia hạn gói /profile với JWT sắp hết hạn.<br>2. Thực hiện thao tác kích hoạt request POST /api/users/subscription/renew.<br>3. Mock phản hồi (retry lần 2 -> 401) và kiểm tra số lần gọi /auth/refresh-token + trạng thái UI tại Gia hạn gói /profile. |
| 7 | **Dữ liệu để kiểm thử** | endpoint='POST /api/users/subscription/renew'; surface='Gia hạn gói /profile'; retry lần 2 -> 401 |
| 8 | **Kết quả mong đợi** | Tại Gia hạn gói /profile khi gọi POST /api/users/subscription/renew: Cờ originalRequest._retry=true chặn đệ quy; chỉ gọi POST /api/auth/refresh-token đúng 1 lần duy nhất. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu LoginPage.jsx, AuthContext.jsx, ProtectedRoute.jsx, api.js. |

### 233. UI-LOGIN-0233 — Interceptor 401 [GET /api/recipes/my-recipes] (Studio cá nhân /my-recipes) — 401 lần 1 -> silent refresh 200 -> retry thành công [UI-LOGIN-0233]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 233 |
| 2 | **ID/Mã kiểm thử** | UI-LOGIN-0233 |
| 3 | **Tên kiểm thử** | Interceptor 401 [GET /api/recipes/my-recipes] (Studio cá nhân /my-recipes) — 401 lần 1 -> silent refresh 200 -> retry thành công [UI-LOGIN-0233] |
| 4 | **Mô tả kiểm thử** | Kiểm thử cơ chế silent refresh trên endpoint GET /api/recipes/my-recipes từ Studio cá nhân /my-recipes. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite dev/preview build qua API Gateway (:8080) hoặc MSW/axios mock cô lập; localStorage sạch trước mỗi case; cookie HttpOnly refresh token bật withCredentials: true; viewport chuẩn 1280x800 (và 360x800 cho responsive). |
| 6 | **Các bước thực hiện** | 1. Mở Studio cá nhân /my-recipes với JWT sắp hết hạn.<br>2. Thực hiện thao tác kích hoạt request GET /api/recipes/my-recipes.<br>3. Mock phản hồi (POST /auth/refresh-token -> 200; retry -> 200) và kiểm tra số lần gọi /auth/refresh-token + trạng thái UI tại Studio cá nhân /my-recipes. |
| 7 | **Dữ liệu để kiểm thử** | endpoint='GET /api/recipes/my-recipes'; surface='Studio cá nhân /my-recipes'; POST /auth/refresh-token -> 200; retry -> 200 |
| 8 | **Kết quả mong đợi** | Tại Studio cá nhân /my-recipes khi gọi GET /api/recipes/my-recipes: Cập nhật jamesthew_token mới và retry thành công liền mạch cho UI. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu LoginPage.jsx, AuthContext.jsx, ProtectedRoute.jsx, api.js. |

### 234. UI-LOGIN-0234 — Interceptor 401 [GET /api/recipes/my-recipes] (Studio cá nhân /my-recipes) — 401 lần 1 -> silent refresh 401 -> xóa token và trả lỗi về caller [UI-LOGIN-0234]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 234 |
| 2 | **ID/Mã kiểm thử** | UI-LOGIN-0234 |
| 3 | **Tên kiểm thử** | Interceptor 401 [GET /api/recipes/my-recipes] (Studio cá nhân /my-recipes) — 401 lần 1 -> silent refresh 401 -> xóa token và trả lỗi về caller [UI-LOGIN-0234] |
| 4 | **Mô tả kiểm thử** | Kiểm thử cơ chế silent refresh trên endpoint GET /api/recipes/my-recipes từ Studio cá nhân /my-recipes. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite dev/preview build qua API Gateway (:8080) hoặc MSW/axios mock cô lập; localStorage sạch trước mỗi case; cookie HttpOnly refresh token bật withCredentials: true; viewport chuẩn 1280x800 (và 360x800 cho responsive). |
| 6 | **Các bước thực hiện** | 1. Mở Studio cá nhân /my-recipes với JWT sắp hết hạn.<br>2. Thực hiện thao tác kích hoạt request GET /api/recipes/my-recipes.<br>3. Mock phản hồi (POST /auth/refresh-token -> 401) và kiểm tra số lần gọi /auth/refresh-token + trạng thái UI tại Studio cá nhân /my-recipes. |
| 7 | **Dữ liệu để kiểm thử** | endpoint='GET /api/recipes/my-recipes'; surface='Studio cá nhân /my-recipes'; POST /auth/refresh-token -> 401 |
| 8 | **Kết quả mong đợi** | Tại Studio cá nhân /my-recipes khi gọi GET /api/recipes/my-recipes: Xóa jamesthew_token khỏi localStorage và reject lỗi về component gọi API để hiển thị thông báo/yêu cầu đăng nhập lại. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu LoginPage.jsx, AuthContext.jsx, ProtectedRoute.jsx, api.js. |

### 235. UI-LOGIN-0235 — Interceptor 401 [GET /api/recipes/my-recipes] (Studio cá nhân /my-recipes) — 401 lần 1 -> silent refresh 200 -> retry vẫn 401 -> dừng không lặp vô hạn [UI-LOGIN-0235]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 235 |
| 2 | **ID/Mã kiểm thử** | UI-LOGIN-0235 |
| 3 | **Tên kiểm thử** | Interceptor 401 [GET /api/recipes/my-recipes] (Studio cá nhân /my-recipes) — 401 lần 1 -> silent refresh 200 -> retry vẫn 401 -> dừng không lặp vô hạn [UI-LOGIN-0235] |
| 4 | **Mô tả kiểm thử** | Kiểm thử cơ chế silent refresh trên endpoint GET /api/recipes/my-recipes từ Studio cá nhân /my-recipes. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite dev/preview build qua API Gateway (:8080) hoặc MSW/axios mock cô lập; localStorage sạch trước mỗi case; cookie HttpOnly refresh token bật withCredentials: true; viewport chuẩn 1280x800 (và 360x800 cho responsive). |
| 6 | **Các bước thực hiện** | 1. Mở Studio cá nhân /my-recipes với JWT sắp hết hạn.<br>2. Thực hiện thao tác kích hoạt request GET /api/recipes/my-recipes.<br>3. Mock phản hồi (retry lần 2 -> 401) và kiểm tra số lần gọi /auth/refresh-token + trạng thái UI tại Studio cá nhân /my-recipes. |
| 7 | **Dữ liệu để kiểm thử** | endpoint='GET /api/recipes/my-recipes'; surface='Studio cá nhân /my-recipes'; retry lần 2 -> 401 |
| 8 | **Kết quả mong đợi** | Tại Studio cá nhân /my-recipes khi gọi GET /api/recipes/my-recipes: Cờ originalRequest._retry=true chặn đệ quy; chỉ gọi POST /api/auth/refresh-token đúng 1 lần duy nhất. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu LoginPage.jsx, AuthContext.jsx, ProtectedRoute.jsx, api.js. |

### 236. UI-LOGIN-0236 — Interceptor 401 [POST /api/recipes] (Tạo công thức /my-recipes) — 401 lần 1 -> silent refresh 200 -> retry thành công [UI-LOGIN-0236]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 236 |
| 2 | **ID/Mã kiểm thử** | UI-LOGIN-0236 |
| 3 | **Tên kiểm thử** | Interceptor 401 [POST /api/recipes] (Tạo công thức /my-recipes) — 401 lần 1 -> silent refresh 200 -> retry thành công [UI-LOGIN-0236] |
| 4 | **Mô tả kiểm thử** | Kiểm thử cơ chế silent refresh trên endpoint POST /api/recipes từ Tạo công thức /my-recipes. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite dev/preview build qua API Gateway (:8080) hoặc MSW/axios mock cô lập; localStorage sạch trước mỗi case; cookie HttpOnly refresh token bật withCredentials: true; viewport chuẩn 1280x800 (và 360x800 cho responsive). |
| 6 | **Các bước thực hiện** | 1. Mở Tạo công thức /my-recipes với JWT sắp hết hạn.<br>2. Thực hiện thao tác kích hoạt request POST /api/recipes.<br>3. Mock phản hồi (POST /auth/refresh-token -> 200; retry -> 200) và kiểm tra số lần gọi /auth/refresh-token + trạng thái UI tại Tạo công thức /my-recipes. |
| 7 | **Dữ liệu để kiểm thử** | endpoint='POST /api/recipes'; surface='Tạo công thức /my-recipes'; POST /auth/refresh-token -> 200; retry -> 200 |
| 8 | **Kết quả mong đợi** | Tại Tạo công thức /my-recipes khi gọi POST /api/recipes: Cập nhật jamesthew_token mới và retry thành công liền mạch cho UI. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu LoginPage.jsx, AuthContext.jsx, ProtectedRoute.jsx, api.js. |

### 237. UI-LOGIN-0237 — Interceptor 401 [POST /api/recipes] (Tạo công thức /my-recipes) — 401 lần 1 -> silent refresh 401 -> xóa token và trả lỗi về caller [UI-LOGIN-0237]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 237 |
| 2 | **ID/Mã kiểm thử** | UI-LOGIN-0237 |
| 3 | **Tên kiểm thử** | Interceptor 401 [POST /api/recipes] (Tạo công thức /my-recipes) — 401 lần 1 -> silent refresh 401 -> xóa token và trả lỗi về caller [UI-LOGIN-0237] |
| 4 | **Mô tả kiểm thử** | Kiểm thử cơ chế silent refresh trên endpoint POST /api/recipes từ Tạo công thức /my-recipes. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite dev/preview build qua API Gateway (:8080) hoặc MSW/axios mock cô lập; localStorage sạch trước mỗi case; cookie HttpOnly refresh token bật withCredentials: true; viewport chuẩn 1280x800 (và 360x800 cho responsive). |
| 6 | **Các bước thực hiện** | 1. Mở Tạo công thức /my-recipes với JWT sắp hết hạn.<br>2. Thực hiện thao tác kích hoạt request POST /api/recipes.<br>3. Mock phản hồi (POST /auth/refresh-token -> 401) và kiểm tra số lần gọi /auth/refresh-token + trạng thái UI tại Tạo công thức /my-recipes. |
| 7 | **Dữ liệu để kiểm thử** | endpoint='POST /api/recipes'; surface='Tạo công thức /my-recipes'; POST /auth/refresh-token -> 401 |
| 8 | **Kết quả mong đợi** | Tại Tạo công thức /my-recipes khi gọi POST /api/recipes: Xóa jamesthew_token khỏi localStorage và reject lỗi về component gọi API để hiển thị thông báo/yêu cầu đăng nhập lại. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu LoginPage.jsx, AuthContext.jsx, ProtectedRoute.jsx, api.js. |

### 238. UI-LOGIN-0238 — Interceptor 401 [POST /api/recipes] (Tạo công thức /my-recipes) — 401 lần 1 -> silent refresh 200 -> retry vẫn 401 -> dừng không lặp vô hạn [UI-LOGIN-0238]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 238 |
| 2 | **ID/Mã kiểm thử** | UI-LOGIN-0238 |
| 3 | **Tên kiểm thử** | Interceptor 401 [POST /api/recipes] (Tạo công thức /my-recipes) — 401 lần 1 -> silent refresh 200 -> retry vẫn 401 -> dừng không lặp vô hạn [UI-LOGIN-0238] |
| 4 | **Mô tả kiểm thử** | Kiểm thử cơ chế silent refresh trên endpoint POST /api/recipes từ Tạo công thức /my-recipes. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite dev/preview build qua API Gateway (:8080) hoặc MSW/axios mock cô lập; localStorage sạch trước mỗi case; cookie HttpOnly refresh token bật withCredentials: true; viewport chuẩn 1280x800 (và 360x800 cho responsive). |
| 6 | **Các bước thực hiện** | 1. Mở Tạo công thức /my-recipes với JWT sắp hết hạn.<br>2. Thực hiện thao tác kích hoạt request POST /api/recipes.<br>3. Mock phản hồi (retry lần 2 -> 401) và kiểm tra số lần gọi /auth/refresh-token + trạng thái UI tại Tạo công thức /my-recipes. |
| 7 | **Dữ liệu để kiểm thử** | endpoint='POST /api/recipes'; surface='Tạo công thức /my-recipes'; retry lần 2 -> 401 |
| 8 | **Kết quả mong đợi** | Tại Tạo công thức /my-recipes khi gọi POST /api/recipes: Cờ originalRequest._retry=true chặn đệ quy; chỉ gọi POST /api/auth/refresh-token đúng 1 lần duy nhất. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu LoginPage.jsx, AuthContext.jsx, ProtectedRoute.jsx, api.js. |

### 239. UI-LOGIN-0239 — Interceptor 401 [GET /api/tips/my-tips] (Tab Tips /my-recipes) — 401 lần 1 -> silent refresh 200 -> retry thành công [UI-LOGIN-0239]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 239 |
| 2 | **ID/Mã kiểm thử** | UI-LOGIN-0239 |
| 3 | **Tên kiểm thử** | Interceptor 401 [GET /api/tips/my-tips] (Tab Tips /my-recipes) — 401 lần 1 -> silent refresh 200 -> retry thành công [UI-LOGIN-0239] |
| 4 | **Mô tả kiểm thử** | Kiểm thử cơ chế silent refresh trên endpoint GET /api/tips/my-tips từ Tab Tips /my-recipes. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite dev/preview build qua API Gateway (:8080) hoặc MSW/axios mock cô lập; localStorage sạch trước mỗi case; cookie HttpOnly refresh token bật withCredentials: true; viewport chuẩn 1280x800 (và 360x800 cho responsive). |
| 6 | **Các bước thực hiện** | 1. Mở Tab Tips /my-recipes với JWT sắp hết hạn.<br>2. Thực hiện thao tác kích hoạt request GET /api/tips/my-tips.<br>3. Mock phản hồi (POST /auth/refresh-token -> 200; retry -> 200) và kiểm tra số lần gọi /auth/refresh-token + trạng thái UI tại Tab Tips /my-recipes. |
| 7 | **Dữ liệu để kiểm thử** | endpoint='GET /api/tips/my-tips'; surface='Tab Tips /my-recipes'; POST /auth/refresh-token -> 200; retry -> 200 |
| 8 | **Kết quả mong đợi** | Tại Tab Tips /my-recipes khi gọi GET /api/tips/my-tips: Cập nhật jamesthew_token mới và retry thành công liền mạch cho UI. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu LoginPage.jsx, AuthContext.jsx, ProtectedRoute.jsx, api.js. |

### 240. UI-LOGIN-0240 — Interceptor 401 [GET /api/tips/my-tips] (Tab Tips /my-recipes) — 401 lần 1 -> silent refresh 401 -> xóa token và trả lỗi về caller [UI-LOGIN-0240]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 240 |
| 2 | **ID/Mã kiểm thử** | UI-LOGIN-0240 |
| 3 | **Tên kiểm thử** | Interceptor 401 [GET /api/tips/my-tips] (Tab Tips /my-recipes) — 401 lần 1 -> silent refresh 401 -> xóa token và trả lỗi về caller [UI-LOGIN-0240] |
| 4 | **Mô tả kiểm thử** | Kiểm thử cơ chế silent refresh trên endpoint GET /api/tips/my-tips từ Tab Tips /my-recipes. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite dev/preview build qua API Gateway (:8080) hoặc MSW/axios mock cô lập; localStorage sạch trước mỗi case; cookie HttpOnly refresh token bật withCredentials: true; viewport chuẩn 1280x800 (và 360x800 cho responsive). |
| 6 | **Các bước thực hiện** | 1. Mở Tab Tips /my-recipes với JWT sắp hết hạn.<br>2. Thực hiện thao tác kích hoạt request GET /api/tips/my-tips.<br>3. Mock phản hồi (POST /auth/refresh-token -> 401) và kiểm tra số lần gọi /auth/refresh-token + trạng thái UI tại Tab Tips /my-recipes. |
| 7 | **Dữ liệu để kiểm thử** | endpoint='GET /api/tips/my-tips'; surface='Tab Tips /my-recipes'; POST /auth/refresh-token -> 401 |
| 8 | **Kết quả mong đợi** | Tại Tab Tips /my-recipes khi gọi GET /api/tips/my-tips: Xóa jamesthew_token khỏi localStorage và reject lỗi về component gọi API để hiển thị thông báo/yêu cầu đăng nhập lại. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu LoginPage.jsx, AuthContext.jsx, ProtectedRoute.jsx, api.js. |

### 241. UI-LOGIN-0241 — Interceptor 401 [GET /api/tips/my-tips] (Tab Tips /my-recipes) — 401 lần 1 -> silent refresh 200 -> retry vẫn 401 -> dừng không lặp vô hạn [UI-LOGIN-0241]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 241 |
| 2 | **ID/Mã kiểm thử** | UI-LOGIN-0241 |
| 3 | **Tên kiểm thử** | Interceptor 401 [GET /api/tips/my-tips] (Tab Tips /my-recipes) — 401 lần 1 -> silent refresh 200 -> retry vẫn 401 -> dừng không lặp vô hạn [UI-LOGIN-0241] |
| 4 | **Mô tả kiểm thử** | Kiểm thử cơ chế silent refresh trên endpoint GET /api/tips/my-tips từ Tab Tips /my-recipes. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite dev/preview build qua API Gateway (:8080) hoặc MSW/axios mock cô lập; localStorage sạch trước mỗi case; cookie HttpOnly refresh token bật withCredentials: true; viewport chuẩn 1280x800 (và 360x800 cho responsive). |
| 6 | **Các bước thực hiện** | 1. Mở Tab Tips /my-recipes với JWT sắp hết hạn.<br>2. Thực hiện thao tác kích hoạt request GET /api/tips/my-tips.<br>3. Mock phản hồi (retry lần 2 -> 401) và kiểm tra số lần gọi /auth/refresh-token + trạng thái UI tại Tab Tips /my-recipes. |
| 7 | **Dữ liệu để kiểm thử** | endpoint='GET /api/tips/my-tips'; surface='Tab Tips /my-recipes'; retry lần 2 -> 401 |
| 8 | **Kết quả mong đợi** | Tại Tab Tips /my-recipes khi gọi GET /api/tips/my-tips: Cờ originalRequest._retry=true chặn đệ quy; chỉ gọi POST /api/auth/refresh-token đúng 1 lần duy nhất. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu LoginPage.jsx, AuthContext.jsx, ProtectedRoute.jsx, api.js. |

### 242. UI-LOGIN-0242 — Interceptor 401 [GET /api/notifications/summary] (NotificationDropdown) — 401 lần 1 -> silent refresh 200 -> retry thành công [UI-LOGIN-0242]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 242 |
| 2 | **ID/Mã kiểm thử** | UI-LOGIN-0242 |
| 3 | **Tên kiểm thử** | Interceptor 401 [GET /api/notifications/summary] (NotificationDropdown) — 401 lần 1 -> silent refresh 200 -> retry thành công [UI-LOGIN-0242] |
| 4 | **Mô tả kiểm thử** | Kiểm thử cơ chế silent refresh trên endpoint GET /api/notifications/summary từ NotificationDropdown. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite dev/preview build qua API Gateway (:8080) hoặc MSW/axios mock cô lập; localStorage sạch trước mỗi case; cookie HttpOnly refresh token bật withCredentials: true; viewport chuẩn 1280x800 (và 360x800 cho responsive). |
| 6 | **Các bước thực hiện** | 1. Mở NotificationDropdown với JWT sắp hết hạn.<br>2. Thực hiện thao tác kích hoạt request GET /api/notifications/summary.<br>3. Mock phản hồi (POST /auth/refresh-token -> 200; retry -> 200) và kiểm tra số lần gọi /auth/refresh-token + trạng thái UI tại NotificationDropdown. |
| 7 | **Dữ liệu để kiểm thử** | endpoint='GET /api/notifications/summary'; surface='NotificationDropdown'; POST /auth/refresh-token -> 200; retry -> 200 |
| 8 | **Kết quả mong đợi** | Tại NotificationDropdown khi gọi GET /api/notifications/summary: Cập nhật jamesthew_token mới và retry thành công liền mạch cho UI. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu LoginPage.jsx, AuthContext.jsx, ProtectedRoute.jsx, api.js. |

### 243. UI-LOGIN-0243 — Interceptor 401 [GET /api/notifications/summary] (NotificationDropdown) — 401 lần 1 -> silent refresh 401 -> xóa token và trả lỗi về caller [UI-LOGIN-0243]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 243 |
| 2 | **ID/Mã kiểm thử** | UI-LOGIN-0243 |
| 3 | **Tên kiểm thử** | Interceptor 401 [GET /api/notifications/summary] (NotificationDropdown) — 401 lần 1 -> silent refresh 401 -> xóa token và trả lỗi về caller [UI-LOGIN-0243] |
| 4 | **Mô tả kiểm thử** | Kiểm thử cơ chế silent refresh trên endpoint GET /api/notifications/summary từ NotificationDropdown. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite dev/preview build qua API Gateway (:8080) hoặc MSW/axios mock cô lập; localStorage sạch trước mỗi case; cookie HttpOnly refresh token bật withCredentials: true; viewport chuẩn 1280x800 (và 360x800 cho responsive). |
| 6 | **Các bước thực hiện** | 1. Mở NotificationDropdown với JWT sắp hết hạn.<br>2. Thực hiện thao tác kích hoạt request GET /api/notifications/summary.<br>3. Mock phản hồi (POST /auth/refresh-token -> 401) và kiểm tra số lần gọi /auth/refresh-token + trạng thái UI tại NotificationDropdown. |
| 7 | **Dữ liệu để kiểm thử** | endpoint='GET /api/notifications/summary'; surface='NotificationDropdown'; POST /auth/refresh-token -> 401 |
| 8 | **Kết quả mong đợi** | Tại NotificationDropdown khi gọi GET /api/notifications/summary: Xóa jamesthew_token khỏi localStorage và reject lỗi về component gọi API để hiển thị thông báo/yêu cầu đăng nhập lại. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu LoginPage.jsx, AuthContext.jsx, ProtectedRoute.jsx, api.js. |

### 244. UI-LOGIN-0244 — Interceptor 401 [GET /api/notifications/summary] (NotificationDropdown) — 401 lần 1 -> silent refresh 200 -> retry vẫn 401 -> dừng không lặp vô hạn [UI-LOGIN-0244]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 244 |
| 2 | **ID/Mã kiểm thử** | UI-LOGIN-0244 |
| 3 | **Tên kiểm thử** | Interceptor 401 [GET /api/notifications/summary] (NotificationDropdown) — 401 lần 1 -> silent refresh 200 -> retry vẫn 401 -> dừng không lặp vô hạn [UI-LOGIN-0244] |
| 4 | **Mô tả kiểm thử** | Kiểm thử cơ chế silent refresh trên endpoint GET /api/notifications/summary từ NotificationDropdown. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite dev/preview build qua API Gateway (:8080) hoặc MSW/axios mock cô lập; localStorage sạch trước mỗi case; cookie HttpOnly refresh token bật withCredentials: true; viewport chuẩn 1280x800 (và 360x800 cho responsive). |
| 6 | **Các bước thực hiện** | 1. Mở NotificationDropdown với JWT sắp hết hạn.<br>2. Thực hiện thao tác kích hoạt request GET /api/notifications/summary.<br>3. Mock phản hồi (retry lần 2 -> 401) và kiểm tra số lần gọi /auth/refresh-token + trạng thái UI tại NotificationDropdown. |
| 7 | **Dữ liệu để kiểm thử** | endpoint='GET /api/notifications/summary'; surface='NotificationDropdown'; retry lần 2 -> 401 |
| 8 | **Kết quả mong đợi** | Tại NotificationDropdown khi gọi GET /api/notifications/summary: Cờ originalRequest._retry=true chặn đệ quy; chỉ gọi POST /api/auth/refresh-token đúng 1 lần duy nhất. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu LoginPage.jsx, AuthContext.jsx, ProtectedRoute.jsx, api.js. |

### 245. UI-LOGIN-0245 — Interceptor 401 [GET /api/users/admin] (Admin Members tab) — 401 lần 1 -> silent refresh 200 -> retry thành công [UI-LOGIN-0245]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 245 |
| 2 | **ID/Mã kiểm thử** | UI-LOGIN-0245 |
| 3 | **Tên kiểm thử** | Interceptor 401 [GET /api/users/admin] (Admin Members tab) — 401 lần 1 -> silent refresh 200 -> retry thành công [UI-LOGIN-0245] |
| 4 | **Mô tả kiểm thử** | Kiểm thử cơ chế silent refresh trên endpoint GET /api/users/admin từ Admin Members tab. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite dev/preview build qua API Gateway (:8080) hoặc MSW/axios mock cô lập; localStorage sạch trước mỗi case; cookie HttpOnly refresh token bật withCredentials: true; viewport chuẩn 1280x800 (và 360x800 cho responsive). |
| 6 | **Các bước thực hiện** | 1. Mở Admin Members tab với JWT sắp hết hạn.<br>2. Thực hiện thao tác kích hoạt request GET /api/users/admin.<br>3. Mock phản hồi (POST /auth/refresh-token -> 200; retry -> 200) và kiểm tra số lần gọi /auth/refresh-token + trạng thái UI tại Admin Members tab. |
| 7 | **Dữ liệu để kiểm thử** | endpoint='GET /api/users/admin'; surface='Admin Members tab'; POST /auth/refresh-token -> 200; retry -> 200 |
| 8 | **Kết quả mong đợi** | Tại Admin Members tab khi gọi GET /api/users/admin: Cập nhật jamesthew_token mới và retry thành công liền mạch cho UI. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu LoginPage.jsx, AuthContext.jsx, ProtectedRoute.jsx, api.js. |

### 246. UI-LOGIN-0246 — Interceptor 401 [GET /api/users/admin] (Admin Members tab) — 401 lần 1 -> silent refresh 401 -> xóa token và trả lỗi về caller [UI-LOGIN-0246]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 246 |
| 2 | **ID/Mã kiểm thử** | UI-LOGIN-0246 |
| 3 | **Tên kiểm thử** | Interceptor 401 [GET /api/users/admin] (Admin Members tab) — 401 lần 1 -> silent refresh 401 -> xóa token và trả lỗi về caller [UI-LOGIN-0246] |
| 4 | **Mô tả kiểm thử** | Kiểm thử cơ chế silent refresh trên endpoint GET /api/users/admin từ Admin Members tab. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite dev/preview build qua API Gateway (:8080) hoặc MSW/axios mock cô lập; localStorage sạch trước mỗi case; cookie HttpOnly refresh token bật withCredentials: true; viewport chuẩn 1280x800 (và 360x800 cho responsive). |
| 6 | **Các bước thực hiện** | 1. Mở Admin Members tab với JWT sắp hết hạn.<br>2. Thực hiện thao tác kích hoạt request GET /api/users/admin.<br>3. Mock phản hồi (POST /auth/refresh-token -> 401) và kiểm tra số lần gọi /auth/refresh-token + trạng thái UI tại Admin Members tab. |
| 7 | **Dữ liệu để kiểm thử** | endpoint='GET /api/users/admin'; surface='Admin Members tab'; POST /auth/refresh-token -> 401 |
| 8 | **Kết quả mong đợi** | Tại Admin Members tab khi gọi GET /api/users/admin: Xóa jamesthew_token khỏi localStorage và reject lỗi về component gọi API để hiển thị thông báo/yêu cầu đăng nhập lại. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu LoginPage.jsx, AuthContext.jsx, ProtectedRoute.jsx, api.js. |

### 247. UI-LOGIN-0247 — Interceptor 401 [GET /api/users/admin] (Admin Members tab) — 401 lần 1 -> silent refresh 200 -> retry vẫn 401 -> dừng không lặp vô hạn [UI-LOGIN-0247]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 247 |
| 2 | **ID/Mã kiểm thử** | UI-LOGIN-0247 |
| 3 | **Tên kiểm thử** | Interceptor 401 [GET /api/users/admin] (Admin Members tab) — 401 lần 1 -> silent refresh 200 -> retry vẫn 401 -> dừng không lặp vô hạn [UI-LOGIN-0247] |
| 4 | **Mô tả kiểm thử** | Kiểm thử cơ chế silent refresh trên endpoint GET /api/users/admin từ Admin Members tab. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite dev/preview build qua API Gateway (:8080) hoặc MSW/axios mock cô lập; localStorage sạch trước mỗi case; cookie HttpOnly refresh token bật withCredentials: true; viewport chuẩn 1280x800 (và 360x800 cho responsive). |
| 6 | **Các bước thực hiện** | 1. Mở Admin Members tab với JWT sắp hết hạn.<br>2. Thực hiện thao tác kích hoạt request GET /api/users/admin.<br>3. Mock phản hồi (retry lần 2 -> 401) và kiểm tra số lần gọi /auth/refresh-token + trạng thái UI tại Admin Members tab. |
| 7 | **Dữ liệu để kiểm thử** | endpoint='GET /api/users/admin'; surface='Admin Members tab'; retry lần 2 -> 401 |
| 8 | **Kết quả mong đợi** | Tại Admin Members tab khi gọi GET /api/users/admin: Cờ originalRequest._retry=true chặn đệ quy; chỉ gọi POST /api/auth/refresh-token đúng 1 lần duy nhất. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu LoginPage.jsx, AuthContext.jsx, ProtectedRoute.jsx, api.js. |

### 248. UI-LOGIN-0248 — Interceptor 401 [GET /api/users/admin/revenue] (Admin Overview revenue) — 401 lần 1 -> silent refresh 200 -> retry thành công [UI-LOGIN-0248]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 248 |
| 2 | **ID/Mã kiểm thử** | UI-LOGIN-0248 |
| 3 | **Tên kiểm thử** | Interceptor 401 [GET /api/users/admin/revenue] (Admin Overview revenue) — 401 lần 1 -> silent refresh 200 -> retry thành công [UI-LOGIN-0248] |
| 4 | **Mô tả kiểm thử** | Kiểm thử cơ chế silent refresh trên endpoint GET /api/users/admin/revenue từ Admin Overview revenue. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite dev/preview build qua API Gateway (:8080) hoặc MSW/axios mock cô lập; localStorage sạch trước mỗi case; cookie HttpOnly refresh token bật withCredentials: true; viewport chuẩn 1280x800 (và 360x800 cho responsive). |
| 6 | **Các bước thực hiện** | 1. Mở Admin Overview revenue với JWT sắp hết hạn.<br>2. Thực hiện thao tác kích hoạt request GET /api/users/admin/revenue.<br>3. Mock phản hồi (POST /auth/refresh-token -> 200; retry -> 200) và kiểm tra số lần gọi /auth/refresh-token + trạng thái UI tại Admin Overview revenue. |
| 7 | **Dữ liệu để kiểm thử** | endpoint='GET /api/users/admin/revenue'; surface='Admin Overview revenue'; POST /auth/refresh-token -> 200; retry -> 200 |
| 8 | **Kết quả mong đợi** | Tại Admin Overview revenue khi gọi GET /api/users/admin/revenue: Cập nhật jamesthew_token mới và retry thành công liền mạch cho UI. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu LoginPage.jsx, AuthContext.jsx, ProtectedRoute.jsx, api.js. |

### 249. UI-LOGIN-0249 — Interceptor 401 [GET /api/users/admin/revenue] (Admin Overview revenue) — 401 lần 1 -> silent refresh 401 -> xóa token và trả lỗi về caller [UI-LOGIN-0249]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 249 |
| 2 | **ID/Mã kiểm thử** | UI-LOGIN-0249 |
| 3 | **Tên kiểm thử** | Interceptor 401 [GET /api/users/admin/revenue] (Admin Overview revenue) — 401 lần 1 -> silent refresh 401 -> xóa token và trả lỗi về caller [UI-LOGIN-0249] |
| 4 | **Mô tả kiểm thử** | Kiểm thử cơ chế silent refresh trên endpoint GET /api/users/admin/revenue từ Admin Overview revenue. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite dev/preview build qua API Gateway (:8080) hoặc MSW/axios mock cô lập; localStorage sạch trước mỗi case; cookie HttpOnly refresh token bật withCredentials: true; viewport chuẩn 1280x800 (và 360x800 cho responsive). |
| 6 | **Các bước thực hiện** | 1. Mở Admin Overview revenue với JWT sắp hết hạn.<br>2. Thực hiện thao tác kích hoạt request GET /api/users/admin/revenue.<br>3. Mock phản hồi (POST /auth/refresh-token -> 401) và kiểm tra số lần gọi /auth/refresh-token + trạng thái UI tại Admin Overview revenue. |
| 7 | **Dữ liệu để kiểm thử** | endpoint='GET /api/users/admin/revenue'; surface='Admin Overview revenue'; POST /auth/refresh-token -> 401 |
| 8 | **Kết quả mong đợi** | Tại Admin Overview revenue khi gọi GET /api/users/admin/revenue: Xóa jamesthew_token khỏi localStorage và reject lỗi về component gọi API để hiển thị thông báo/yêu cầu đăng nhập lại. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu LoginPage.jsx, AuthContext.jsx, ProtectedRoute.jsx, api.js. |

### 250. UI-LOGIN-0250 — Interceptor 401 [GET /api/users/admin/revenue] (Admin Overview revenue) — 401 lần 1 -> silent refresh 200 -> retry vẫn 401 -> dừng không lặp vô hạn [UI-LOGIN-0250]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 250 |
| 2 | **ID/Mã kiểm thử** | UI-LOGIN-0250 |
| 3 | **Tên kiểm thử** | Interceptor 401 [GET /api/users/admin/revenue] (Admin Overview revenue) — 401 lần 1 -> silent refresh 200 -> retry vẫn 401 -> dừng không lặp vô hạn [UI-LOGIN-0250] |
| 4 | **Mô tả kiểm thử** | Kiểm thử cơ chế silent refresh trên endpoint GET /api/users/admin/revenue từ Admin Overview revenue. |
| 5 | **Môi trường kiểm thử** | Trình duyệt Chromium/Firefox/WebKit (Playwright + Vitest/RTL); React 18 + Vite dev/preview build qua API Gateway (:8080) hoặc MSW/axios mock cô lập; localStorage sạch trước mỗi case; cookie HttpOnly refresh token bật withCredentials: true; viewport chuẩn 1280x800 (và 360x800 cho responsive). |
| 6 | **Các bước thực hiện** | 1. Mở Admin Overview revenue với JWT sắp hết hạn.<br>2. Thực hiện thao tác kích hoạt request GET /api/users/admin/revenue.<br>3. Mock phản hồi (retry lần 2 -> 401) và kiểm tra số lần gọi /auth/refresh-token + trạng thái UI tại Admin Overview revenue. |
| 7 | **Dữ liệu để kiểm thử** | endpoint='GET /api/users/admin/revenue'; surface='Admin Overview revenue'; retry lần 2 -> 401 |
| 8 | **Kết quả mong đợi** | Tại Admin Overview revenue khi gọi GET /api/users/admin/revenue: Cờ originalRequest._retry=true chặn đệ quy; chỉ gọi POST /api/auth/refresh-token đúng 1 lần duy nhất. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Đối chiếu LoginPage.jsx, AuthContext.jsx, ProtectedRoute.jsx, api.js. |
