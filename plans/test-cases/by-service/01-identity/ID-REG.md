# ID-REG — Đăng ký tài khoản + checkout gói

- **Service / Thư mục:** `01-identity` — Identity - Auth - Users (backend)
- **Mã nguồn đối chiếu:** `backend/`
- **Tổng số test case:** **150** (`Critical`: 74 · `Major`: 50 · `Minor`: 26)
- **Trạng thái thực thi:** Tất cả `Untested` — giữ trống `Kết quả thực tế`, `Người thực hiện`, `Ngày thực hiện` cho đến khi QA thực thi trên bản build mục tiêu.

## Danh sách nhanh

| STT | ID/Mã kiểm thử | Tên kiểm thử | Mức độ ưu tiên | Đánh giá |
|---:|---|---|---|---|
| 1 | `ID-REG-0001` | Kiểm tra ràng buộc đăng ký — username=omit (missing) [ID-REG-0001] | Major | Untested |
| 2 | `ID-REG-0002` | Kiểm tra ràng buộc đăng ký — username=three spaces (whitespace) [ID-REG-0002] | Major | Untested |
| 3 | `ID-REG-0003` | Kiểm tra ràng buộc đăng ký — username=2 characters (min-minus-one) [ID-REG-0003] | Major | Untested |
| 4 | `ID-REG-0004` | Kiểm tra ràng buộc đăng ký — username=3 characters (minimum) [ID-REG-0004] | Minor | Untested |
| 5 | `ID-REG-0005` | Kiểm tra ràng buộc đăng ký — username=50 characters (maximum) [ID-REG-0005] | Minor | Untested |
| 6 | `ID-REG-0006` | Kiểm tra ràng buộc đăng ký — username=51 characters (max-plus-one) [ID-REG-0006] | Major | Untested |
| 7 | `ID-REG-0007` | Kiểm tra ràng buộc đăng ký — fullName=omit (missing) [ID-REG-0007] | Major | Untested |
| 8 | `ID-REG-0008` | Kiểm tra ràng buộc đăng ký — fullName=spaces (whitespace) [ID-REG-0008] | Major | Untested |
| 9 | `ID-REG-0009` | Kiểm tra ràng buộc đăng ký — fullName=1 character (minimum) [ID-REG-0009] | Minor | Untested |
| 10 | `ID-REG-0010` | Kiểm tra ràng buộc đăng ký — fullName=100 characters (maximum) [ID-REG-0010] | Minor | Untested |
| 11 | `ID-REG-0011` | Kiểm tra ràng buộc đăng ký — fullName=101 characters (max-plus-one) [ID-REG-0011] | Major | Untested |
| 12 | `ID-REG-0012` | Kiểm tra ràng buộc đăng ký — email=omit (missing) [ID-REG-0012] | Major | Untested |
| 13 | `ID-REG-0013` | Kiểm tra ràng buộc đăng ký — email=qa-at-example (malformed) [ID-REG-0013] | Major | Untested |
| 14 | `ID-REG-0014` | Kiểm tra ràng buộc đăng ký — email=valid email of 150 chars (maximum) [ID-REG-0014] | Minor | Untested |
| 15 | `ID-REG-0015` | Kiểm tra ràng buộc đăng ký — email=151 chars (max-plus-one) [ID-REG-0015] | Major | Untested |
| 16 | `ID-REG-0016` | Kiểm tra ràng buộc đăng ký — email=existing email, uppercase (case-duplicate) [ID-REG-0016] | Minor | Untested |
| 17 | `ID-REG-0017` | Kiểm tra ràng buộc đăng ký — email=existing email with outer spaces (trim-duplicate) [ID-REG-0017] | Minor | Untested |
| 18 | `ID-REG-0018` | Kiểm tra ràng buộc đăng ký — password=omit (missing) [ID-REG-0018] | Major | Untested |
| 19 | `ID-REG-0019` | Kiểm tra ràng buộc đăng ký — password=5 chars (below-minimum) [ID-REG-0019] | Major | Untested |
| 20 | `ID-REG-0020` | Kiểm tra ràng buộc đăng ký — password=6 ASCII chars (minimum) [ID-REG-0020] | Minor | Untested |
| 21 | `ID-REG-0021` | Kiểm tra ràng buộc đăng ký — password=72 ASCII bytes (72-bytes) [ID-REG-0021] | Minor | Untested |
| 22 | `ID-REG-0022` | Kiểm tra ràng buộc đăng ký — password=73 ASCII bytes (73-bytes) [ID-REG-0022] | Minor | Untested |
| 23 | `ID-REG-0023` | Kiểm tra ràng buộc đăng ký — password=100 ASCII chars (maximum) [ID-REG-0023] | Minor | Untested |
| 24 | `ID-REG-0024` | Kiểm tra ràng buộc đăng ký — password=101 chars (above-maximum) [ID-REG-0024] | Major | Untested |
| 25 | `ID-REG-0025` | Kiểm tra ràng buộc đăng ký — password=Unicode value >72 UTF-8 bytes (unicode-byte-boundary) [ID-REG-0025] | Minor | Untested |
| 26 | `ID-REG-0026` | Kiểm tra ràng buộc đăng ký — confirmPassword=does not equal password (mismatch) [ID-REG-0026] | Major | Untested |
| 27 | `ID-REG-0027` | Kiểm tra ràng buộc đăng ký — confirmPassword=omit (omitted) [ID-REG-0027] | Minor | Untested |
| 28 | `ID-REG-0028` | Kiểm tra ràng buộc đăng ký — phone=null (null) [ID-REG-0028] | Minor | Untested |
| 29 | `ID-REG-0029` | Kiểm tra ràng buộc đăng ký — phone=empty string (empty) [ID-REG-0029] | Minor | Untested |
| 30 | `ID-REG-0030` | Kiểm tra ràng buộc đăng ký — phone=letters only (malformed) [ID-REG-0030] | Major | Untested |
| 31 | `ID-REG-0031` | Kiểm tra ràng buộc đăng ký — phone=20 chars accepted by PhoneAttribute (maximum) [ID-REG-0031] | Minor | Untested |
| 32 | `ID-REG-0032` | Kiểm tra ràng buộc đăng ký — phone=21 chars (max-plus-one) [ID-REG-0032] | Major | Untested |
| 33 | `ID-REG-0033` | Kiểm tra ràng buộc đăng ký — planType=omit (missing) [ID-REG-0033] | Major | Untested |
| 34 | `ID-REG-0034` | Kiểm tra ràng buộc đăng ký — planType=spaces (whitespace) [ID-REG-0034] | Major | Untested |
| 35 | `ID-REG-0035` | Kiểm tra ràng buộc đăng ký — planType=MONTHLY (monthly) [ID-REG-0035] | Minor | Untested |
| 36 | `ID-REG-0036` | Kiểm tra ràng buộc đăng ký — planType=ANNUAL (annual-alias) [ID-REG-0036] | Minor | Untested |
| 37 | `ID-REG-0037` | Kiểm tra ràng buộc đăng ký — planType=WEEKLY (invalid) [ID-REG-0037] | Major | Untested |
| 38 | `ID-REG-0038` | Kiểm tra ràng buộc đăng ký — cardHolderName=omit (missing) [ID-REG-0038] | Major | Untested |
| 39 | `ID-REG-0039` | Kiểm tra ràng buộc đăng ký — cardHolderName=spaces (blank) [ID-REG-0039] | Major | Untested |
| 40 | `ID-REG-0040` | Kiểm tra ràng buộc đăng ký — cardHolderName=100 chars (maximum) [ID-REG-0040] | Minor | Untested |
| 41 | `ID-REG-0041` | Kiểm tra ràng buộc đăng ký — cardHolderName=101 chars (max-plus-one) [ID-REG-0041] | Major | Untested |
| 42 | `ID-REG-0042` | Kiểm tra ràng buộc đăng ký — cardNumber=omit (missing) [ID-REG-0042] | Major | Untested |
| 43 | `ID-REG-0043` | Kiểm tra ràng buộc đăng ký — cardNumber=11 digits (below-minimum) [ID-REG-0043] | Major | Untested |
| 44 | `ID-REG-0044` | Kiểm tra ràng buộc đăng ký — cardNumber=12 digits (minimum) [ID-REG-0044] | Minor | Untested |
| 45 | `ID-REG-0045` | Kiểm tra ràng buộc đăng ký — cardNumber=19 digits (maximum) [ID-REG-0045] | Minor | Untested |
| 46 | `ID-REG-0046` | Kiểm tra ràng buộc đăng ký — cardNumber=20 digits (above-maximum) [ID-REG-0046] | Major | Untested |
| 47 | `ID-REG-0047` | Kiểm tra ràng buộc đăng ký — cardNumber=contains x (nondigit) [ID-REG-0047] | Major | Untested |
| 48 | `ID-REG-0048` | Kiểm tra ràng buộc đăng ký — cardNumber=spaces and hyphens (separators) [ID-REG-0048] | Minor | Untested |
| 49 | `ID-REG-0049` | Kiểm tra ràng buộc đăng ký — expiryDate=omit (missing) [ID-REG-0049] | Major | Untested |
| 50 | `ID-REG-0050` | Kiểm tra ràng buộc đăng ký — expiryDate=13/40 (malformed) [ID-REG-0050] | Major | Untested |
| 51 | `ID-REG-0051` | Kiểm tra ràng buộc đăng ký — expiryDate=12/20 (expired) [ID-REG-0051] | Major | Untested |
| 52 | `ID-REG-0052` | Kiểm tra ràng buộc đăng ký — expiryDate=current MM/yy (current-month) [ID-REG-0052] | Minor | Untested |
| 53 | `ID-REG-0053` | Kiểm tra ràng buộc đăng ký — expiryDate=12/40 (future) [ID-REG-0053] | Minor | Untested |
| 54 | `ID-REG-0054` | Kiểm tra ràng buộc đăng ký — cvv=omit (missing) [ID-REG-0054] | Major | Untested |
| 55 | `ID-REG-0055` | Kiểm tra ràng buộc đăng ký — cvv=2 digits (below-minimum) [ID-REG-0055] | Major | Untested |
| 56 | `ID-REG-0056` | Kiểm tra ràng buộc đăng ký — cvv=123 (three-digits) [ID-REG-0056] | Minor | Untested |
| 57 | `ID-REG-0057` | Kiểm tra ràng buộc đăng ký — cvv=1234 (four-digits) [ID-REG-0057] | Minor | Untested |
| 58 | `ID-REG-0058` | Kiểm tra ràng buộc đăng ký — cvv=5 digits (above-maximum) [ID-REG-0058] | Major | Untested |
| 59 | `ID-REG-0059` | Kiểm tra ràng buộc đăng ký — cvv=12x (nondigit) [ID-REG-0059] | Major | Untested |
| 60 | `ID-REG-0060` | Kiểm tra ràng buộc đăng ký — email=Unicode in local part (unicode-local) [ID-REG-0060] | Major | Untested |
| 61 | `ID-REG-0061` | Đăng ký & thanh toán thành công [Unique email/username · Billing stub succeeds · blank per-test database] — planType=MONTHLY; phone=null; request scheme=HTTPS [ID-REG-0061] | Critical | Untested |
| 62 | `ID-REG-0062` | Đăng ký & thanh toán thành công [Unique email/username · Billing stub succeeds · blank per-test database] — planType=MONTHLY; phone=null; request scheme=HTTP-testing [ID-REG-0062] | Critical | Untested |
| 63 | `ID-REG-0063` | Đăng ký & thanh toán thành công [Unique email/username · Billing stub succeeds · blank per-test database] — planType=MONTHLY; phone=+1-555-0100; request scheme=HTTPS [ID-REG-0063] | Critical | Untested |
| 64 | `ID-REG-0064` | Đăng ký & thanh toán thành công [Unique email/username · Billing stub succeeds · blank per-test database] — planType=MONTHLY; phone=+1-555-0100; request scheme=HTTP-testing [ID-REG-0064] | Critical | Untested |
| 65 | `ID-REG-0065` | Đăng ký & thanh toán thành công [Unique email/username · Billing stub succeeds · blank per-test database] — planType=MONTHLY; phone= +1-555-0100 ; request scheme=HTTPS [ID-REG-0065] | Critical | Untested |
| 66 | `ID-REG-0066` | Đăng ký & thanh toán thành công [Unique email/username · Billing stub succeeds · blank per-test database] — planType=MONTHLY; phone= +1-555-0100 ; request scheme=HTTP-testing [ID-REG-0066] | Critical | Untested |
| 67 | `ID-REG-0067` | Đăng ký & thanh toán thành công [Unique email/username · Billing stub succeeds · blank per-test database] — planType=YEARLY; phone=null; request scheme=HTTPS [ID-REG-0067] | Critical | Untested |
| 68 | `ID-REG-0068` | Đăng ký & thanh toán thành công [Unique email/username · Billing stub succeeds · blank per-test database] — planType=YEARLY; phone=null; request scheme=HTTP-testing [ID-REG-0068] | Critical | Untested |
| 69 | `ID-REG-0069` | Đăng ký & thanh toán thành công [Unique email/username · Billing stub succeeds · blank per-test database] — planType=YEARLY; phone=+1-555-0100; request scheme=HTTPS [ID-REG-0069] | Critical | Untested |
| 70 | `ID-REG-0070` | Đăng ký & thanh toán thành công [Unique email/username · Billing stub succeeds · blank per-test database] — planType=YEARLY; phone=+1-555-0100; request scheme=HTTP-testing [ID-REG-0070] | Critical | Untested |
| 71 | `ID-REG-0071` | Đăng ký & thanh toán thành công [Unique email/username · Billing stub succeeds · blank per-test database] — planType=YEARLY; phone= +1-555-0100 ; request scheme=HTTPS [ID-REG-0071] | Critical | Untested |
| 72 | `ID-REG-0072` | Đăng ký & thanh toán thành công [Unique email/username · Billing stub succeeds · blank per-test database] — planType=YEARLY; phone= +1-555-0100 ; request scheme=HTTP-testing [ID-REG-0072] | Critical | Untested |
| 73 | `ID-REG-0073` | Đăng ký & thanh toán thành công [Unique email/username · Billing stub succeeds · blank per-test database] — planType=ANNUAL; phone=null; request scheme=HTTPS [ID-REG-0073] | Critical | Untested |
| 74 | `ID-REG-0074` | Đăng ký & thanh toán thành công [Unique email/username · Billing stub succeeds · blank per-test database] — planType=ANNUAL; phone=null; request scheme=HTTP-testing [ID-REG-0074] | Critical | Untested |
| 75 | `ID-REG-0075` | Đăng ký & thanh toán thành công [Unique email/username · Billing stub succeeds · blank per-test database] — planType=ANNUAL; phone=+1-555-0100; request scheme=HTTPS [ID-REG-0075] | Critical | Untested |
| 76 | `ID-REG-0076` | Đăng ký & thanh toán thành công [Unique email/username · Billing stub succeeds · blank per-test database] — planType=ANNUAL; phone=+1-555-0100; request scheme=HTTP-testing [ID-REG-0076] | Critical | Untested |
| 77 | `ID-REG-0077` | Đăng ký & thanh toán thành công [Unique email/username · Billing stub succeeds · blank per-test database] — planType=ANNUAL; phone= +1-555-0100 ; request scheme=HTTPS [ID-REG-0077] | Critical | Untested |
| 78 | `ID-REG-0078` | Đăng ký & thanh toán thành công [Unique email/username · Billing stub succeeds · blank per-test database] — planType=ANNUAL; phone= +1-555-0100 ; request scheme=HTTP-testing [ID-REG-0078] | Critical | Untested |
| 79 | `ID-REG-0079` | Đăng ký & thanh toán thành công [Unique email/username · Billing stub succeeds · blank per-test database] — planType= monthly ; phone=null; request scheme=HTTPS [ID-REG-0079] | Critical | Untested |
| 80 | `ID-REG-0080` | Đăng ký & thanh toán thành công [Unique email/username · Billing stub succeeds · blank per-test database] — planType= monthly ; phone=null; request scheme=HTTP-testing [ID-REG-0080] | Critical | Untested |
| 81 | `ID-REG-0081` | Đăng ký & thanh toán thành công [Unique email/username · Billing stub succeeds · blank per-test database] — planType= monthly ; phone=+1-555-0100; request scheme=HTTPS [ID-REG-0081] | Critical | Untested |
| 82 | `ID-REG-0082` | Đăng ký & thanh toán thành công [Unique email/username · Billing stub succeeds · blank per-test database] — planType= monthly ; phone=+1-555-0100; request scheme=HTTP-testing [ID-REG-0082] | Critical | Untested |
| 83 | `ID-REG-0083` | Đăng ký & thanh toán thành công [Unique email/username · Billing stub succeeds · blank per-test database] — planType= monthly ; phone= +1-555-0100 ; request scheme=HTTPS [ID-REG-0083] | Critical | Untested |
| 84 | `ID-REG-0084` | Đăng ký & thanh toán thành công [Unique email/username · Billing stub succeeds · blank per-test database] — planType= monthly ; phone= +1-555-0100 ; request scheme=HTTP-testing [ID-REG-0084] | Critical | Untested |
| 85 | `ID-REG-0085` | Chống đăng ký trùng tài khoản [mode=Billing-enabled] — duplicate field=email; representation=exact [ID-REG-0085] | Critical | Untested |
| 86 | `ID-REG-0086` | Chống đăng ký trùng tài khoản [mode=legacy-mode] — duplicate field=email; representation=exact [ID-REG-0086] | Critical | Untested |
| 87 | `ID-REG-0087` | Chống đăng ký trùng tài khoản [mode=Billing-enabled] — duplicate field=email; representation=different-case [ID-REG-0087] | Critical | Untested |
| 88 | `ID-REG-0088` | Chống đăng ký trùng tài khoản [mode=legacy-mode] — duplicate field=email; representation=different-case [ID-REG-0088] | Critical | Untested |
| 89 | `ID-REG-0089` | Chống đăng ký trùng tài khoản [mode=Billing-enabled] — duplicate field=email; representation=outer-spaces [ID-REG-0089] | Critical | Untested |
| 90 | `ID-REG-0090` | Chống đăng ký trùng tài khoản [mode=legacy-mode] — duplicate field=email; representation=outer-spaces [ID-REG-0090] | Critical | Untested |
| 91 | `ID-REG-0091` | Chống đăng ký trùng tài khoản [mode=Billing-enabled] — duplicate field=email; representation=simultaneous-race [ID-REG-0091] | Critical | Untested |
| 92 | `ID-REG-0092` | Chống đăng ký trùng tài khoản [mode=legacy-mode] — duplicate field=email; representation=simultaneous-race [ID-REG-0092] | Critical | Untested |
| 93 | `ID-REG-0093` | Chống đăng ký trùng tài khoản [mode=Billing-enabled] — duplicate field=username; representation=exact [ID-REG-0093] | Critical | Untested |
| 94 | `ID-REG-0094` | Chống đăng ký trùng tài khoản [mode=legacy-mode] — duplicate field=username; representation=exact [ID-REG-0094] | Critical | Untested |
| 95 | `ID-REG-0095` | Chống đăng ký trùng tài khoản [mode=Billing-enabled] — duplicate field=username; representation=different-case [ID-REG-0095] | Critical | Untested |
| 96 | `ID-REG-0096` | Chống đăng ký trùng tài khoản [mode=legacy-mode] — duplicate field=username; representation=different-case [ID-REG-0096] | Critical | Untested |
| 97 | `ID-REG-0097` | Chống đăng ký trùng tài khoản [mode=Billing-enabled] — duplicate field=username; representation=outer-spaces [ID-REG-0097] | Critical | Untested |
| 98 | `ID-REG-0098` | Chống đăng ký trùng tài khoản [mode=legacy-mode] — duplicate field=username; representation=outer-spaces [ID-REG-0098] | Critical | Untested |
| 99 | `ID-REG-0099` | Chống đăng ký trùng tài khoản [mode=Billing-enabled] — duplicate field=username; representation=simultaneous-race [ID-REG-0099] | Critical | Untested |
| 100 | `ID-REG-0100` | Chống đăng ký trùng tài khoản [mode=legacy-mode] — duplicate field=username; representation=simultaneous-race [ID-REG-0100] | Critical | Untested |
| 101 | `ID-REG-0101` | Chống gán lậu trường định danh khi đăng ký [mode=Billing-enabled] — role=ADMIN [ID-REG-0101] | Critical | Untested |
| 102 | `ID-REG-0102` | Chống gán lậu trường định danh khi đăng ký [mode=legacy-mode] — role=ADMIN [ID-REG-0102] | Critical | Untested |
| 103 | `ID-REG-0103` | Chống gán lậu trường định danh khi đăng ký [mode=Billing-enabled] — subscriptionEnd=2099-01-01 [ID-REG-0103] | Critical | Untested |
| 104 | `ID-REG-0104` | Chống gán lậu trường định danh khi đăng ký [mode=legacy-mode] — subscriptionEnd=2099-01-01 [ID-REG-0104] | Critical | Untested |
| 105 | `ID-REG-0105` | Chống gán lậu trường định danh khi đăng ký [mode=Billing-enabled] — isSubscriptionActive=true [ID-REG-0105] | Critical | Untested |
| 106 | `ID-REG-0106` | Chống gán lậu trường định danh khi đăng ký [mode=legacy-mode] — isSubscriptionActive=true [ID-REG-0106] | Critical | Untested |
| 107 | `ID-REG-0107` | Chống gán lậu trường định danh khi đăng ký [mode=Billing-enabled] — userId=other-user [ID-REG-0107] | Critical | Untested |
| 108 | `ID-REG-0108` | Chống gán lậu trường định danh khi đăng ký [mode=legacy-mode] — userId=other-user [ID-REG-0108] | Critical | Untested |
| 109 | `ID-REG-0109` | Xử lý lỗi Saga đăng ký - Billing [Unique valid P0 account · inject failure at specified boundary] — planType=MONTHLY; failure=Billing-400-decline [ID-REG-0109] | Critical | Untested |
| 110 | `ID-REG-0110` | Xử lý lỗi Saga đăng ký - Billing [Unique valid P0 account · inject failure at specified boundary] — planType=YEARLY; failure=Billing-400-decline [ID-REG-0110] | Critical | Untested |
| 111 | `ID-REG-0111` | Xử lý lỗi Saga đăng ký - Billing [Unique valid P0 account · inject failure at specified boundary] — planType=MONTHLY; failure=Billing-422-validation [ID-REG-0111] | Critical | Untested |
| 112 | `ID-REG-0112` | Xử lý lỗi Saga đăng ký - Billing [Unique valid P0 account · inject failure at specified boundary] — planType=YEARLY; failure=Billing-422-validation [ID-REG-0112] | Critical | Untested |
| 113 | `ID-REG-0113` | Xử lý lỗi Saga đăng ký - Billing [Unique valid P0 account · inject failure at specified boundary] — planType=MONTHLY; failure=Billing-500 [ID-REG-0113] | Critical | Untested |
| 114 | `ID-REG-0114` | Xử lý lỗi Saga đăng ký - Billing [Unique valid P0 account · inject failure at specified boundary] — planType=YEARLY; failure=Billing-500 [ID-REG-0114] | Critical | Untested |
| 115 | `ID-REG-0115` | Xử lý lỗi Saga đăng ký - Billing [Unique valid P0 account · inject failure at specified boundary] — planType=MONTHLY; failure=Billing-timeout [ID-REG-0115] | Critical | Untested |
| 116 | `ID-REG-0116` | Xử lý lỗi Saga đăng ký - Billing [Unique valid P0 account · inject failure at specified boundary] — planType=YEARLY; failure=Billing-timeout [ID-REG-0116] | Critical | Untested |
| 117 | `ID-REG-0117` | Xử lý lỗi Saga đăng ký - Billing [Unique valid P0 account · inject failure at specified boundary] — planType=MONTHLY; failure=Billing-connection-refused [ID-REG-0117] | Critical | Untested |
| 118 | `ID-REG-0118` | Xử lý lỗi Saga đăng ký - Billing [Unique valid P0 account · inject failure at specified boundary] — planType=YEARLY; failure=Billing-connection-refused [ID-REG-0118] | Critical | Untested |
| 119 | `ID-REG-0119` | Xử lý lỗi Saga đăng ký - Billing [Unique valid P0 account · inject failure at specified boundary] — planType=MONTHLY; failure=missing-service-key [ID-REG-0119] | Critical | Untested |
| 120 | `ID-REG-0120` | Xử lý lỗi Saga đăng ký - Billing [Unique valid P0 account · inject failure at specified boundary] — planType=YEARLY; failure=missing-service-key [ID-REG-0120] | Critical | Untested |
| 121 | `ID-REG-0121` | Xử lý lỗi Saga đăng ký - Billing [Unique valid P0 account · inject failure at specified boundary] — planType=MONTHLY; failure=Identity-save-fails-after-Billing-success [ID-REG-0121] | Critical | Untested |
| 122 | `ID-REG-0122` | Xử lý lỗi Saga đăng ký - Billing [Unique valid P0 account · inject failure at specified boundary] — planType=YEARLY; failure=Identity-save-fails-after-Billing-success [ID-REG-0122] | Critical | Untested |
| 123 | `ID-REG-0123` | Chống đua tranh đăng ký đồng thời [Fresh SQL test DB · all requests released by a barrier] — same email; 2 concurrent register requests; distinct other field values [ID-REG-0123] | Critical | Untested |
| 124 | `ID-REG-0124` | Chống đua tranh đăng ký đồng thời [Fresh SQL test DB · all requests released by a barrier] — same email; 5 concurrent register requests; distinct other field values [ID-REG-0124] | Critical | Untested |
| 125 | `ID-REG-0125` | Chống đua tranh đăng ký đồng thời [Fresh SQL test DB · all requests released by a barrier] — same email; 10 concurrent register requests; distinct other field values [ID-REG-0125] | Critical | Untested |
| 126 | `ID-REG-0126` | Chống đua tranh đăng ký đồng thời [Fresh SQL test DB · all requests released by a barrier] — same email; 25 concurrent register requests; distinct other field values [ID-REG-0126] | Critical | Untested |
| 127 | `ID-REG-0127` | Chống đua tranh đăng ký đồng thời [Fresh SQL test DB · all requests released by a barrier] — same username; 2 concurrent register requests; distinct other field values [ID-REG-0127] | Critical | Untested |
| 128 | `ID-REG-0128` | Chống đua tranh đăng ký đồng thời [Fresh SQL test DB · all requests released by a barrier] — same username; 5 concurrent register requests; distinct other field values [ID-REG-0128] | Critical | Untested |
| 129 | `ID-REG-0129` | Chống đua tranh đăng ký đồng thời [Fresh SQL test DB · all requests released by a barrier] — same username; 10 concurrent register requests; distinct other field values [ID-REG-0129] | Critical | Untested |
| 130 | `ID-REG-0130` | Chống đua tranh đăng ký đồng thời [Fresh SQL test DB · all requests released by a barrier] — same username; 25 concurrent register requests; distinct other field values [ID-REG-0130] | Critical | Untested |
| 131 | `ID-REG-0131` | Chuẩn hóa chuỗi đầu vào đăng ký [Unique account data · Billing success stub] — field=email; representation=outer-spaces [ID-REG-0131] | Major | Untested |
| 132 | `ID-REG-0132` | Chuẩn hóa chuỗi đầu vào đăng ký [Unique account data · Billing success stub] — field=email; representation=mixed-case-where-valid [ID-REG-0132] | Major | Untested |
| 133 | `ID-REG-0133` | Chuẩn hóa chuỗi đầu vào đăng ký [Unique account data · Billing success stub] — field=email; representation=unicode-normalization [ID-REG-0133] | Major | Untested |
| 134 | `ID-REG-0134` | Chuẩn hóa chuỗi đầu vào đăng ký [Unique account data · Billing success stub] — field=email; representation=empty-optional-or-required [ID-REG-0134] | Major | Untested |
| 135 | `ID-REG-0135` | Chuẩn hóa chuỗi đầu vào đăng ký [Unique account data · Billing success stub] — field=username; representation=outer-spaces [ID-REG-0135] | Major | Untested |
| 136 | `ID-REG-0136` | Chuẩn hóa chuỗi đầu vào đăng ký [Unique account data · Billing success stub] — field=username; representation=mixed-case-where-valid [ID-REG-0136] | Major | Untested |
| 137 | `ID-REG-0137` | Chuẩn hóa chuỗi đầu vào đăng ký [Unique account data · Billing success stub] — field=username; representation=unicode-normalization [ID-REG-0137] | Major | Untested |
| 138 | `ID-REG-0138` | Chuẩn hóa chuỗi đầu vào đăng ký [Unique account data · Billing success stub] — field=username; representation=empty-optional-or-required [ID-REG-0138] | Major | Untested |
| 139 | `ID-REG-0139` | Chuẩn hóa chuỗi đầu vào đăng ký [Unique account data · Billing success stub] — field=fullName; representation=outer-spaces [ID-REG-0139] | Major | Untested |
| 140 | `ID-REG-0140` | Chuẩn hóa chuỗi đầu vào đăng ký [Unique account data · Billing success stub] — field=fullName; representation=mixed-case-where-valid [ID-REG-0140] | Major | Untested |
| 141 | `ID-REG-0141` | Chuẩn hóa chuỗi đầu vào đăng ký [Unique account data · Billing success stub] — field=fullName; representation=unicode-normalization [ID-REG-0141] | Major | Untested |
| 142 | `ID-REG-0142` | Chuẩn hóa chuỗi đầu vào đăng ký [Unique account data · Billing success stub] — field=fullName; representation=empty-optional-or-required [ID-REG-0142] | Major | Untested |
| 143 | `ID-REG-0143` | Chuẩn hóa chuỗi đầu vào đăng ký [Unique account data · Billing success stub] — field=phone; representation=outer-spaces [ID-REG-0143] | Major | Untested |
| 144 | `ID-REG-0144` | Chuẩn hóa chuỗi đầu vào đăng ký [Unique account data · Billing success stub] — field=phone; representation=mixed-case-where-valid [ID-REG-0144] | Major | Untested |
| 145 | `ID-REG-0145` | Chuẩn hóa chuỗi đầu vào đăng ký [Unique account data · Billing success stub] — field=phone; representation=unicode-normalization [ID-REG-0145] | Major | Untested |
| 146 | `ID-REG-0146` | Chuẩn hóa chuỗi đầu vào đăng ký [Unique account data · Billing success stub] — field=phone; representation=empty-optional-or-required [ID-REG-0146] | Major | Untested |
| 147 | `ID-REG-0147` | Kiểm tra toàn vẹn phản hồi Billing khi đăng ký [Billing client stub returns a structurally valid but inconsistent DTO] — Billing UserId differs from new user [ID-REG-0147] | Critical | Untested |
| 148 | `ID-REG-0148` | Kiểm tra toàn vẹn phản hồi Billing khi đăng ký [Billing client stub returns a structurally valid but inconsistent DTO] — Billing returns YEARLY for MONTHLY request [ID-REG-0148] | Critical | Untested |
| 149 | `ID-REG-0149` | Kiểm tra toàn vẹn phản hồi Billing khi đăng ký [Billing client stub returns a structurally valid but inconsistent DTO] — Billing amount differs from server price [ID-REG-0149] | Critical | Untested |
| 150 | `ID-REG-0150` | Kiểm tra toàn vẹn phản hồi Billing khi đăng ký [Billing client stub returns a structurally valid but inconsistent DTO] — Billing returns IsActive=false with an expired end date [ID-REG-0150] | Critical | Untested |

## Chi tiết test case (đủ 14 phần tử)

### 1. ID-REG-0001 — Kiểm tra ràng buộc đăng ký — username=omit (missing) [ID-REG-0001]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 1 |
| 2 | **ID/Mã kiểm thử** | ID-REG-0001 |
| 3 | **Tên kiểm thử** | Kiểm tra ràng buộc đăng ký — username=omit (missing) [ID-REG-0001] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Register validation' khi 'username' bằng dữ liệu 'username=omit (missing)'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Blank Identity DB; Billing spy; valid P0 request except the named field |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Cấu hình Billing stub thành công/từ chối/lỗi đúng case; ghi số lần gọi và dữ liệu được forward. 3) Thực hiện chính xác: POST /api/auth/register; no bearer; JSON uses R-OK/P0 from 01a with the single TestData field mutation. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: username=omit (missing)]. |
| 7 | **Dữ liệu để kiểm thử** | Payload nền: {"username":"qa_reg_ID_REG_0001","fullName":"QA Registration ID_REG_0001","email":"qa.reg.ID_REG_0001@example.com","password":"QaPass#2026!","confirmPassword":"QaPass#2026!","phone":"+1-555-0100","planType":"MONTHLY","cardHolderName":"QA TEST","cardNumber":"4242424242424242","expiryDate":"12/40","cvv":"123"}; chỉ thay đổi dữ liệu này: username=omit (missing). Concrete value for username = [remove the JSON property]. Thẻ là dữ liệu test. POST /api/auth/register; no bearer; JSON uses R-OK/P0 from 01a with the single TestData field mutation |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 400. Do lỗi chặn trước Billing: xác nhận không có User/Subscription/refresh-token và Billing call count=0. Trong mọi nhánh, response không chứa PasswordHash/password/PAN/CVV. Xác nhận Billing call count/outcome phù hợp với nhánh Expected; chỉ tạo subscription/token sau đăng ký thành công; không log hoặc trả credential/card data. Expected theo source/acceptance: 400 validation; no Billing call [Đối chiếu cho biến thể: username=omit (missing)] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: RegisterRequest; AuthController.Register; AuthService.RegisterAsync. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 2. ID-REG-0002 — Kiểm tra ràng buộc đăng ký — username=three spaces (whitespace) [ID-REG-0002]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 2 |
| 2 | **ID/Mã kiểm thử** | ID-REG-0002 |
| 3 | **Tên kiểm thử** | Kiểm tra ràng buộc đăng ký — username=three spaces (whitespace) [ID-REG-0002] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Register validation' khi 'username' bằng dữ liệu 'username=three spaces (whitespace)'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Blank Identity DB; Billing spy; valid P0 request except the named field |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Cấu hình Billing stub thành công/từ chối/lỗi đúng case; ghi số lần gọi và dữ liệu được forward. 3) Thực hiện chính xác: POST /api/auth/register; no bearer; JSON uses R-OK/P0 from 01a with the single TestData field mutation. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: username=three spaces (whitespace)]. |
| 7 | **Dữ liệu để kiểm thử** | Payload nền: {"username":"qa_reg_ID_REG_0002","fullName":"QA Registration ID_REG_0002","email":"qa.reg.ID_REG_0002@example.com","password":"QaPass#2026!","confirmPassword":"QaPass#2026!","phone":"+1-555-0100","planType":"MONTHLY","cardHolderName":"QA TEST","cardNumber":"4242424242424242","expiryDate":"12/40","cvv":"123"}; chỉ thay đổi dữ liệu này: username=three spaces (whitespace). Concrete value for username = [string containing exactly 3 U+0020 spaces]. Thẻ là dữ liệu test. POST /api/auth/register; no bearer; JSON uses R-OK/P0 from 01a with the single TestData field mutation |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 400. Do lỗi chặn trước Billing: xác nhận không có User/Subscription/refresh-token và Billing call count=0. Trong mọi nhánh, response không chứa PasswordHash/password/PAN/CVV. Xác nhận Billing call count/outcome phù hợp với nhánh Expected; chỉ tạo subscription/token sau đăng ký thành công; không log hoặc trả credential/card data. Expected theo source/acceptance: 400 Required; no user [Đối chiếu cho biến thể: username=three spaces (whitespace)] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: RegisterRequest; AuthController.Register; AuthService.RegisterAsync. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 3. ID-REG-0003 — Kiểm tra ràng buộc đăng ký — username=2 characters (min-minus-one) [ID-REG-0003]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 3 |
| 2 | **ID/Mã kiểm thử** | ID-REG-0003 |
| 3 | **Tên kiểm thử** | Kiểm tra ràng buộc đăng ký — username=2 characters (min-minus-one) [ID-REG-0003] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Register validation' khi 'username' bằng dữ liệu 'username=2 characters (min-minus-one)'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Blank Identity DB; Billing spy; valid P0 request except the named field |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Cấu hình Billing stub thành công/từ chối/lỗi đúng case; ghi số lần gọi và dữ liệu được forward. 3) Thực hiện chính xác: POST /api/auth/register; no bearer; JSON uses R-OK/P0 from 01a with the single TestData field mutation. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: username=2 characters (min-minus-one)]. |
| 7 | **Dữ liệu để kiểm thử** | Payload nền: {"username":"qa_reg_ID_REG_0003","fullName":"QA Registration ID_REG_0003","email":"qa.reg.ID_REG_0003@example.com","password":"QaPass#2026!","confirmPassword":"QaPass#2026!","phone":"+1-555-0100","planType":"MONTHLY","cardHolderName":"QA TEST","cardNumber":"4242424242424242","expiryDate":"12/40","cvv":"123"}; chỉ thay đổi dữ liệu này: username=2 characters (min-minus-one). Concrete value for username = "ab". Thẻ là dữ liệu test. POST /api/auth/register; no bearer; JSON uses R-OK/P0 from 01a with the single TestData field mutation |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 400. Do lỗi chặn trước Billing: xác nhận không có User/Subscription/refresh-token và Billing call count=0. Trong mọi nhánh, response không chứa PasswordHash/password/PAN/CVV. Xác nhận Billing call count/outcome phù hợp với nhánh Expected; chỉ tạo subscription/token sau đăng ký thành công; không log hoặc trả credential/card data. Expected theo source/acceptance: 400 length; no user [Đối chiếu cho biến thể: username=2 characters (min-minus-one)] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: RegisterRequest; AuthController.Register; AuthService.RegisterAsync. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 4. ID-REG-0004 — Kiểm tra ràng buộc đăng ký — username=3 characters (minimum) [ID-REG-0004]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 4 |
| 2 | **ID/Mã kiểm thử** | ID-REG-0004 |
| 3 | **Tên kiểm thử** | Kiểm tra ràng buộc đăng ký — username=3 characters (minimum) [ID-REG-0004] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Register validation' khi 'username' bằng dữ liệu 'username=3 characters (minimum)'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Blank Identity DB; Billing spy; valid P0 request except the named field |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Cấu hình Billing stub thành công/từ chối/lỗi đúng case; ghi số lần gọi và dữ liệu được forward. 3) Thực hiện chính xác: POST /api/auth/register; no bearer; JSON uses R-OK/P0 from 01a with the single TestData field mutation. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: username=3 characters (minimum)]. |
| 7 | **Dữ liệu để kiểm thử** | Payload nền: {"username":"qa_reg_ID_REG_0004","fullName":"QA Registration ID_REG_0004","email":"qa.reg.ID_REG_0004@example.com","password":"QaPass#2026!","confirmPassword":"QaPass#2026!","phone":"+1-555-0100","planType":"MONTHLY","cardHolderName":"QA TEST","cardNumber":"4242424242424242","expiryDate":"12/40","cvv":"123"}; chỉ thay đổi dữ liệu này: username=3 characters (minimum). Concrete value for username = "abc". Thẻ là dữ liệu test. POST /api/auth/register; no bearer; JSON uses R-OK/P0 from 01a with the single TestData field mutation |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 201. Khi thành công (201): xác nhận đúng một User role MEMBER, một Subscription và refresh-token ở trạng thái dự kiến; đối chiếu dữ liệu Billing đã nhận. Trong mọi nhánh, response không chứa PasswordHash/password/PAN/CVV. Xác nhận Billing call count/outcome phù hợp với nhánh Expected; chỉ tạo subscription/token sau đăng ký thành công; không log hoặc trả credential/card data. Expected theo source/acceptance: 201 Created theo fixture R-OK thành công; Success=true; đúng một User, Subscription và refresh token; Billing nhận dữ liệu đã chuẩn hóa; response không chứa PasswordHash/password/CVV. [Đối chiếu cho biến thể: username=3 characters (minimum)] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: RegisterRequest; AuthController.Register; AuthService.RegisterAsync. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 5. ID-REG-0005 — Kiểm tra ràng buộc đăng ký — username=50 characters (maximum) [ID-REG-0005]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 5 |
| 2 | **ID/Mã kiểm thử** | ID-REG-0005 |
| 3 | **Tên kiểm thử** | Kiểm tra ràng buộc đăng ký — username=50 characters (maximum) [ID-REG-0005] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Register validation' khi 'username' bằng dữ liệu 'username=50 characters (maximum)'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Blank Identity DB; Billing spy; valid P0 request except the named field |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Cấu hình Billing stub thành công/từ chối/lỗi đúng case; ghi số lần gọi và dữ liệu được forward. 3) Thực hiện chính xác: POST /api/auth/register; no bearer; JSON uses R-OK/P0 from 01a with the single TestData field mutation. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: username=50 characters (maximum)]. |
| 7 | **Dữ liệu để kiểm thử** | Payload nền: {"username":"qa_reg_ID_REG_0005","fullName":"QA Registration ID_REG_0005","email":"qa.reg.ID_REG_0005@example.com","password":"QaPass#2026!","confirmPassword":"QaPass#2026!","phone":"+1-555-0100","planType":"MONTHLY","cardHolderName":"QA TEST","cardNumber":"4242424242424242","expiryDate":"12/40","cvv":"123"}; chỉ thay đổi dữ liệu này: username=50 characters (maximum). Concrete value for username = repeat("u", 50). Thẻ là dữ liệu test. POST /api/auth/register; no bearer; JSON uses R-OK/P0 from 01a with the single TestData field mutation |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 201. Khi thành công (201): xác nhận đúng một User role MEMBER, một Subscription và refresh-token ở trạng thái dự kiến; đối chiếu dữ liệu Billing đã nhận. Trong mọi nhánh, response không chứa PasswordHash/password/PAN/CVV. Xác nhận Billing call count/outcome phù hợp với nhánh Expected; chỉ tạo subscription/token sau đăng ký thành công; không log hoặc trả credential/card data. Expected theo source/acceptance: 201 Created theo fixture R-OK thành công; Success=true; đúng một User, Subscription và refresh token; Billing nhận dữ liệu đã chuẩn hóa; response không chứa PasswordHash/password/CVV. [Đối chiếu cho biến thể: username=50 characters (maximum)] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: RegisterRequest; AuthController.Register; AuthService.RegisterAsync. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 6. ID-REG-0006 — Kiểm tra ràng buộc đăng ký — username=51 characters (max-plus-one) [ID-REG-0006]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 6 |
| 2 | **ID/Mã kiểm thử** | ID-REG-0006 |
| 3 | **Tên kiểm thử** | Kiểm tra ràng buộc đăng ký — username=51 characters (max-plus-one) [ID-REG-0006] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Register validation' khi 'username' bằng dữ liệu 'username=51 characters (max-plus-one)'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Blank Identity DB; Billing spy; valid P0 request except the named field |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Cấu hình Billing stub thành công/từ chối/lỗi đúng case; ghi số lần gọi và dữ liệu được forward. 3) Thực hiện chính xác: POST /api/auth/register; no bearer; JSON uses R-OK/P0 from 01a with the single TestData field mutation. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: username=51 characters (max-plus-one)]. |
| 7 | **Dữ liệu để kiểm thử** | Payload nền: {"username":"qa_reg_ID_REG_0006","fullName":"QA Registration ID_REG_0006","email":"qa.reg.ID_REG_0006@example.com","password":"QaPass#2026!","confirmPassword":"QaPass#2026!","phone":"+1-555-0100","planType":"MONTHLY","cardHolderName":"QA TEST","cardNumber":"4242424242424242","expiryDate":"12/40","cvv":"123"}; chỉ thay đổi dữ liệu này: username=51 characters (max-plus-one). Concrete value for username = repeat("u", 51). Thẻ là dữ liệu test. POST /api/auth/register; no bearer; JSON uses R-OK/P0 from 01a with the single TestData field mutation |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 400. Do lỗi chặn trước Billing: xác nhận không có User/Subscription/refresh-token và Billing call count=0. Trong mọi nhánh, response không chứa PasswordHash/password/PAN/CVV. Xác nhận Billing call count/outcome phù hợp với nhánh Expected; chỉ tạo subscription/token sau đăng ký thành công; không log hoặc trả credential/card data. Expected theo source/acceptance: 400 length; no Billing call [Đối chiếu cho biến thể: username=51 characters (max-plus-one)] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: RegisterRequest; AuthController.Register; AuthService.RegisterAsync. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 7. ID-REG-0007 — Kiểm tra ràng buộc đăng ký — fullName=omit (missing) [ID-REG-0007]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 7 |
| 2 | **ID/Mã kiểm thử** | ID-REG-0007 |
| 3 | **Tên kiểm thử** | Kiểm tra ràng buộc đăng ký — fullName=omit (missing) [ID-REG-0007] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Register validation' khi 'fullName' bằng dữ liệu 'fullName=omit (missing)'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Blank Identity DB; Billing spy; valid P0 request except the named field |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Cấu hình Billing stub thành công/từ chối/lỗi đúng case; ghi số lần gọi và dữ liệu được forward. 3) Thực hiện chính xác: POST /api/auth/register; no bearer; JSON uses R-OK/P0 from 01a with the single TestData field mutation. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: fullName=omit (missing)]. |
| 7 | **Dữ liệu để kiểm thử** | Payload nền: {"username":"qa_reg_ID_REG_0007","fullName":"QA Registration ID_REG_0007","email":"qa.reg.ID_REG_0007@example.com","password":"QaPass#2026!","confirmPassword":"QaPass#2026!","phone":"+1-555-0100","planType":"MONTHLY","cardHolderName":"QA TEST","cardNumber":"4242424242424242","expiryDate":"12/40","cvv":"123"}; chỉ thay đổi dữ liệu này: fullName=omit (missing). Concrete value for fullName = [remove the JSON property]. Thẻ là dữ liệu test. POST /api/auth/register; no bearer; JSON uses R-OK/P0 from 01a with the single TestData field mutation |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 400. Do lỗi chặn trước Billing: xác nhận không có User/Subscription/refresh-token và Billing call count=0. Trong mọi nhánh, response không chứa PasswordHash/password/PAN/CVV. Xác nhận Billing call count/outcome phù hợp với nhánh Expected; chỉ tạo subscription/token sau đăng ký thành công; không log hoặc trả credential/card data. Expected theo source/acceptance: 400 Required [Đối chiếu cho biến thể: fullName=omit (missing)] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: RegisterRequest; AuthController.Register; AuthService.RegisterAsync. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 8. ID-REG-0008 — Kiểm tra ràng buộc đăng ký — fullName=spaces (whitespace) [ID-REG-0008]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 8 |
| 2 | **ID/Mã kiểm thử** | ID-REG-0008 |
| 3 | **Tên kiểm thử** | Kiểm tra ràng buộc đăng ký — fullName=spaces (whitespace) [ID-REG-0008] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Register validation' khi 'fullName' bằng dữ liệu 'fullName=spaces (whitespace)'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Blank Identity DB; Billing spy; valid P0 request except the named field |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Cấu hình Billing stub thành công/từ chối/lỗi đúng case; ghi số lần gọi và dữ liệu được forward. 3) Thực hiện chính xác: POST /api/auth/register; no bearer; JSON uses R-OK/P0 from 01a with the single TestData field mutation. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: fullName=spaces (whitespace)]. |
| 7 | **Dữ liệu để kiểm thử** | Payload nền: {"username":"qa_reg_ID_REG_0008","fullName":"QA Registration ID_REG_0008","email":"qa.reg.ID_REG_0008@example.com","password":"QaPass#2026!","confirmPassword":"QaPass#2026!","phone":"+1-555-0100","planType":"MONTHLY","cardHolderName":"QA TEST","cardNumber":"4242424242424242","expiryDate":"12/40","cvv":"123"}; chỉ thay đổi dữ liệu này: fullName=spaces (whitespace). Concrete value for fullName = [string containing exactly 3 U+0020 spaces]. Thẻ là dữ liệu test. POST /api/auth/register; no bearer; JSON uses R-OK/P0 from 01a with the single TestData field mutation |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 400. Do lỗi chặn trước Billing: xác nhận không có User/Subscription/refresh-token và Billing call count=0. Trong mọi nhánh, response không chứa PasswordHash/password/PAN/CVV. Xác nhận Billing call count/outcome phù hợp với nhánh Expected; chỉ tạo subscription/token sau đăng ký thành công; không log hoặc trả credential/card data. Expected theo source/acceptance: 400 Required [Đối chiếu cho biến thể: fullName=spaces (whitespace)] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: RegisterRequest; AuthController.Register; AuthService.RegisterAsync. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 9. ID-REG-0009 — Kiểm tra ràng buộc đăng ký — fullName=1 character (minimum) [ID-REG-0009]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 9 |
| 2 | **ID/Mã kiểm thử** | ID-REG-0009 |
| 3 | **Tên kiểm thử** | Kiểm tra ràng buộc đăng ký — fullName=1 character (minimum) [ID-REG-0009] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Register validation' khi 'fullName' bằng dữ liệu 'fullName=1 character (minimum)'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Blank Identity DB; Billing spy; valid P0 request except the named field |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Cấu hình Billing stub thành công/từ chối/lỗi đúng case; ghi số lần gọi và dữ liệu được forward. 3) Thực hiện chính xác: POST /api/auth/register; no bearer; JSON uses R-OK/P0 from 01a with the single TestData field mutation. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: fullName=1 character (minimum)]. |
| 7 | **Dữ liệu để kiểm thử** | Payload nền: {"username":"qa_reg_ID_REG_0009","fullName":"QA Registration ID_REG_0009","email":"qa.reg.ID_REG_0009@example.com","password":"QaPass#2026!","confirmPassword":"QaPass#2026!","phone":"+1-555-0100","planType":"MONTHLY","cardHolderName":"QA TEST","cardNumber":"4242424242424242","expiryDate":"12/40","cvv":"123"}; chỉ thay đổi dữ liệu này: fullName=1 character (minimum). Concrete value for fullName = use exact literal/length represented by '1 character (minimum)'. Thẻ là dữ liệu test. POST /api/auth/register; no bearer; JSON uses R-OK/P0 from 01a with the single TestData field mutation |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 201. Khi thành công (201): xác nhận đúng một User role MEMBER, một Subscription và refresh-token ở trạng thái dự kiến; đối chiếu dữ liệu Billing đã nhận. Trong mọi nhánh, response không chứa PasswordHash/password/PAN/CVV. Xác nhận Billing call count/outcome phù hợp với nhánh Expected; chỉ tạo subscription/token sau đăng ký thành công; không log hoặc trả credential/card data. Expected theo source/acceptance: 201 Created theo fixture R-OK thành công; Success=true; đúng một User, Subscription và refresh token; Billing nhận dữ liệu đã chuẩn hóa; response không chứa PasswordHash/password/CVV. [Đối chiếu cho biến thể: fullName=1 character (minimum)] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: RegisterRequest; AuthController.Register; AuthService.RegisterAsync. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 10. ID-REG-0010 — Kiểm tra ràng buộc đăng ký — fullName=100 characters (maximum) [ID-REG-0010]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 10 |
| 2 | **ID/Mã kiểm thử** | ID-REG-0010 |
| 3 | **Tên kiểm thử** | Kiểm tra ràng buộc đăng ký — fullName=100 characters (maximum) [ID-REG-0010] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Register validation' khi 'fullName' bằng dữ liệu 'fullName=100 characters (maximum)'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Blank Identity DB; Billing spy; valid P0 request except the named field |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Cấu hình Billing stub thành công/từ chối/lỗi đúng case; ghi số lần gọi và dữ liệu được forward. 3) Thực hiện chính xác: POST /api/auth/register; no bearer; JSON uses R-OK/P0 from 01a with the single TestData field mutation. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: fullName=100 characters (maximum)]. |
| 7 | **Dữ liệu để kiểm thử** | Payload nền: {"username":"qa_reg_ID_REG_0010","fullName":"QA Registration ID_REG_0010","email":"qa.reg.ID_REG_0010@example.com","password":"QaPass#2026!","confirmPassword":"QaPass#2026!","phone":"+1-555-0100","planType":"MONTHLY","cardHolderName":"QA TEST","cardNumber":"4242424242424242","expiryDate":"12/40","cvv":"123"}; chỉ thay đổi dữ liệu này: fullName=100 characters (maximum). Concrete value for fullName = repeat("A", 100). Thẻ là dữ liệu test. POST /api/auth/register; no bearer; JSON uses R-OK/P0 from 01a with the single TestData field mutation |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 201. Khi thành công (201): xác nhận đúng một User role MEMBER, một Subscription và refresh-token ở trạng thái dự kiến; đối chiếu dữ liệu Billing đã nhận. Trong mọi nhánh, response không chứa PasswordHash/password/PAN/CVV. Xác nhận Billing call count/outcome phù hợp với nhánh Expected; chỉ tạo subscription/token sau đăng ký thành công; không log hoặc trả credential/card data. Expected theo source/acceptance: 201 Created theo fixture R-OK thành công; Success=true; đúng một User, Subscription và refresh token; Billing nhận dữ liệu đã chuẩn hóa; response không chứa PasswordHash/password/CVV. [Đối chiếu cho biến thể: fullName=100 characters (maximum)] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: RegisterRequest; AuthController.Register; AuthService.RegisterAsync. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 11. ID-REG-0011 — Kiểm tra ràng buộc đăng ký — fullName=101 characters (max-plus-one) [ID-REG-0011]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 11 |
| 2 | **ID/Mã kiểm thử** | ID-REG-0011 |
| 3 | **Tên kiểm thử** | Kiểm tra ràng buộc đăng ký — fullName=101 characters (max-plus-one) [ID-REG-0011] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Register validation' khi 'fullName' bằng dữ liệu 'fullName=101 characters (max-plus-one)'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Blank Identity DB; Billing spy; valid P0 request except the named field |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Cấu hình Billing stub thành công/từ chối/lỗi đúng case; ghi số lần gọi và dữ liệu được forward. 3) Thực hiện chính xác: POST /api/auth/register; no bearer; JSON uses R-OK/P0 from 01a with the single TestData field mutation. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: fullName=101 characters (max-plus-one)]. |
| 7 | **Dữ liệu để kiểm thử** | Payload nền: {"username":"qa_reg_ID_REG_0011","fullName":"QA Registration ID_REG_0011","email":"qa.reg.ID_REG_0011@example.com","password":"QaPass#2026!","confirmPassword":"QaPass#2026!","phone":"+1-555-0100","planType":"MONTHLY","cardHolderName":"QA TEST","cardNumber":"4242424242424242","expiryDate":"12/40","cvv":"123"}; chỉ thay đổi dữ liệu này: fullName=101 characters (max-plus-one). Concrete value for fullName = repeat("A", 101). Thẻ là dữ liệu test. POST /api/auth/register; no bearer; JSON uses R-OK/P0 from 01a with the single TestData field mutation |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 400. Do lỗi chặn trước Billing: xác nhận không có User/Subscription/refresh-token và Billing call count=0. Trong mọi nhánh, response không chứa PasswordHash/password/PAN/CVV. Xác nhận Billing call count/outcome phù hợp với nhánh Expected; chỉ tạo subscription/token sau đăng ký thành công; không log hoặc trả credential/card data. Expected theo source/acceptance: 400; no user [Đối chiếu cho biến thể: fullName=101 characters (max-plus-one)] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: RegisterRequest; AuthController.Register; AuthService.RegisterAsync. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 12. ID-REG-0012 — Kiểm tra ràng buộc đăng ký — email=omit (missing) [ID-REG-0012]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 12 |
| 2 | **ID/Mã kiểm thử** | ID-REG-0012 |
| 3 | **Tên kiểm thử** | Kiểm tra ràng buộc đăng ký — email=omit (missing) [ID-REG-0012] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Register validation' khi 'email' bằng dữ liệu 'email=omit (missing)'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Blank Identity DB; Billing spy; valid P0 request except the named field |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Cấu hình Billing stub thành công/từ chối/lỗi đúng case; ghi số lần gọi và dữ liệu được forward. 3) Thực hiện chính xác: POST /api/auth/register; no bearer; JSON uses R-OK/P0 from 01a with the single TestData field mutation. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: email=omit (missing)]. |
| 7 | **Dữ liệu để kiểm thử** | Payload nền: {"username":"qa_reg_ID_REG_0012","fullName":"QA Registration ID_REG_0012","email":"qa.reg.ID_REG_0012@example.com","password":"QaPass#2026!","confirmPassword":"QaPass#2026!","phone":"+1-555-0100","planType":"MONTHLY","cardHolderName":"QA TEST","cardNumber":"4242424242424242","expiryDate":"12/40","cvv":"123"}; chỉ thay đổi dữ liệu này: email=omit (missing). Concrete value for email = [remove the JSON property]. Thẻ là dữ liệu test. POST /api/auth/register; no bearer; JSON uses R-OK/P0 from 01a with the single TestData field mutation |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 400. Do lỗi chặn trước Billing: xác nhận không có User/Subscription/refresh-token và Billing call count=0. Trong mọi nhánh, response không chứa PasswordHash/password/PAN/CVV. Xác nhận Billing call count/outcome phù hợp với nhánh Expected; chỉ tạo subscription/token sau đăng ký thành công; không log hoặc trả credential/card data. Expected theo source/acceptance: 400 Required [Đối chiếu cho biến thể: email=omit (missing)] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: RegisterRequest; AuthController.Register; AuthService.RegisterAsync. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 13. ID-REG-0013 — Kiểm tra ràng buộc đăng ký — email=qa-at-example (malformed) [ID-REG-0013]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 13 |
| 2 | **ID/Mã kiểm thử** | ID-REG-0013 |
| 3 | **Tên kiểm thử** | Kiểm tra ràng buộc đăng ký — email=qa-at-example (malformed) [ID-REG-0013] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Register validation' khi 'email' bằng dữ liệu 'email=qa-at-example (malformed)'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Blank Identity DB; Billing spy; valid P0 request except the named field |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Cấu hình Billing stub thành công/từ chối/lỗi đúng case; ghi số lần gọi và dữ liệu được forward. 3) Thực hiện chính xác: POST /api/auth/register; no bearer; JSON uses R-OK/P0 from 01a with the single TestData field mutation. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: email=qa-at-example (malformed)]. |
| 7 | **Dữ liệu để kiểm thử** | Payload nền: {"username":"qa_reg_ID_REG_0013","fullName":"QA Registration ID_REG_0013","email":"qa.reg.ID_REG_0013@example.com","password":"QaPass#2026!","confirmPassword":"QaPass#2026!","phone":"+1-555-0100","planType":"MONTHLY","cardHolderName":"QA TEST","cardNumber":"4242424242424242","expiryDate":"12/40","cvv":"123"}; chỉ thay đổi dữ liệu này: email=qa-at-example (malformed). Concrete value for email = raw invalid JSON bytes: {"title":. Thẻ là dữ liệu test. POST /api/auth/register; no bearer; JSON uses R-OK/P0 from 01a with the single TestData field mutation |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 400. Do lỗi chặn trước Billing: xác nhận không có User/Subscription/refresh-token và Billing call count=0. Trong mọi nhánh, response không chứa PasswordHash/password/PAN/CVV. Xác nhận Billing call count/outcome phù hợp với nhánh Expected; chỉ tạo subscription/token sau đăng ký thành công; không log hoặc trả credential/card data. Expected theo source/acceptance: 400 EmailAddress [Đối chiếu cho biến thể: email=qa-at-example (malformed)] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: RegisterRequest; AuthController.Register; AuthService.RegisterAsync. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 14. ID-REG-0014 — Kiểm tra ràng buộc đăng ký — email=valid email of 150 chars (maximum) [ID-REG-0014]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 14 |
| 2 | **ID/Mã kiểm thử** | ID-REG-0014 |
| 3 | **Tên kiểm thử** | Kiểm tra ràng buộc đăng ký — email=valid email of 150 chars (maximum) [ID-REG-0014] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Register validation' khi 'email' bằng dữ liệu 'email=valid email of 150 chars (maximum)'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Blank Identity DB; Billing spy; valid P0 request except the named field |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Cấu hình Billing stub thành công/từ chối/lỗi đúng case; ghi số lần gọi và dữ liệu được forward. 3) Thực hiện chính xác: POST /api/auth/register; no bearer; JSON uses R-OK/P0 from 01a with the single TestData field mutation. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: email=valid email of 150 chars (maximum)]. |
| 7 | **Dữ liệu để kiểm thử** | Payload nền: {"username":"qa_reg_ID_REG_0014","fullName":"QA Registration ID_REG_0014","email":"qa.reg.ID_REG_0014@example.com","password":"QaPass#2026!","confirmPassword":"QaPass#2026!","phone":"+1-555-0100","planType":"MONTHLY","cardHolderName":"QA TEST","cardNumber":"4242424242424242","expiryDate":"12/40","cvv":"123"}; chỉ thay đổi dữ liệu này: email=valid email of 150 chars (maximum). Concrete value for email = repeat("u", 50). Thẻ là dữ liệu test. POST /api/auth/register; no bearer; JSON uses R-OK/P0 from 01a with the single TestData field mutation |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 201. Khi thành công (201): xác nhận đúng một User role MEMBER, một Subscription và refresh-token ở trạng thái dự kiến; đối chiếu dữ liệu Billing đã nhận. Trong mọi nhánh, response không chứa PasswordHash/password/PAN/CVV. Xác nhận Billing call count/outcome phù hợp với nhánh Expected; chỉ tạo subscription/token sau đăng ký thành công; không log hoặc trả credential/card data. Expected theo source/acceptance: 201 Created theo fixture R-OK thành công; Success=true; đúng một User, Subscription và refresh token; Billing nhận dữ liệu đã chuẩn hóa; response không chứa PasswordHash/password/CVV. [Đối chiếu cho biến thể: email=valid email of 150 chars (maximum)] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: RegisterRequest; AuthController.Register; AuthService.RegisterAsync. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 15. ID-REG-0015 — Kiểm tra ràng buộc đăng ký — email=151 chars (max-plus-one) [ID-REG-0015]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 15 |
| 2 | **ID/Mã kiểm thử** | ID-REG-0015 |
| 3 | **Tên kiểm thử** | Kiểm tra ràng buộc đăng ký — email=151 chars (max-plus-one) [ID-REG-0015] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Register validation' khi 'email' bằng dữ liệu 'email=151 chars (max-plus-one)'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Blank Identity DB; Billing spy; valid P0 request except the named field |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Cấu hình Billing stub thành công/từ chối/lỗi đúng case; ghi số lần gọi và dữ liệu được forward. 3) Thực hiện chính xác: POST /api/auth/register; no bearer; JSON uses R-OK/P0 from 01a with the single TestData field mutation. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: email=151 chars (max-plus-one)]. |
| 7 | **Dữ liệu để kiểm thử** | Payload nền: {"username":"qa_reg_ID_REG_0015","fullName":"QA Registration ID_REG_0015","email":"qa.reg.ID_REG_0015@example.com","password":"QaPass#2026!","confirmPassword":"QaPass#2026!","phone":"+1-555-0100","planType":"MONTHLY","cardHolderName":"QA TEST","cardNumber":"4242424242424242","expiryDate":"12/40","cvv":"123"}; chỉ thay đổi dữ liệu này: email=151 chars (max-plus-one). Concrete value for email = repeat("u", 51). Thẻ là dữ liệu test. POST /api/auth/register; no bearer; JSON uses R-OK/P0 from 01a with the single TestData field mutation |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 400. Do lỗi chặn trước Billing: xác nhận không có User/Subscription/refresh-token và Billing call count=0. Trong mọi nhánh, response không chứa PasswordHash/password/PAN/CVV. Xác nhận Billing call count/outcome phù hợp với nhánh Expected; chỉ tạo subscription/token sau đăng ký thành công; không log hoặc trả credential/card data. Expected theo source/acceptance: 400; no user [Đối chiếu cho biến thể: email=151 chars (max-plus-one)] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: RegisterRequest; AuthController.Register; AuthService.RegisterAsync. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 16. ID-REG-0016 — Kiểm tra ràng buộc đăng ký — email=existing email, uppercase (case-duplicate) [ID-REG-0016]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 16 |
| 2 | **ID/Mã kiểm thử** | ID-REG-0016 |
| 3 | **Tên kiểm thử** | Kiểm tra ràng buộc đăng ký — email=existing email, uppercase (case-duplicate) [ID-REG-0016] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Register validation' khi 'email' bằng dữ liệu 'email=existing email, uppercase (case-duplicate)'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Blank Identity DB; Billing spy; valid P0 request except the named field |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Cấu hình Billing stub thành công/từ chối/lỗi đúng case; ghi số lần gọi và dữ liệu được forward. 3) Thực hiện chính xác: POST /api/auth/register; no bearer; JSON uses R-OK/P0 from 01a with the single TestData field mutation. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: email=existing email, uppercase (case-duplicate)]. |
| 7 | **Dữ liệu để kiểm thử** | Payload nền: {"username":"qa_reg_ID_REG_0016","fullName":"QA Registration ID_REG_0016","email":"qa.reg.ID_REG_0016@example.com","password":"QaPass#2026!","confirmPassword":"QaPass#2026!","phone":"+1-555-0100","planType":"MONTHLY","cardHolderName":"QA TEST","cardNumber":"4242424242424242","expiryDate":"12/40","cvv":"123"}; chỉ thay đổi dữ liệu này: email=existing email, uppercase (case-duplicate). Concrete value for email = "QA.REG.RUN001@EXAMPLE.COM"; seed lowercase equivalent. Thẻ là dữ liệu test. POST /api/auth/register; no bearer; JSON uses R-OK/P0 from 01a with the single TestData field mutation |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 409. Do lỗi chặn trước Billing: xác nhận không có User/Subscription/refresh-token và Billing call count=0. Trong mọi nhánh, response không chứa PasswordHash/password/PAN/CVV. Xác nhận Billing call count/outcome phù hợp với nhánh Expected; chỉ tạo subscription/token sau đăng ký thành công; không log hoặc trả credential/card data. Expected theo source/acceptance: 409; no Billing call [Đối chiếu cho biến thể: email=existing email, uppercase (case-duplicate)] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: RegisterRequest; AuthController.Register; AuthService.RegisterAsync. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 17. ID-REG-0017 — Kiểm tra ràng buộc đăng ký — email=existing email with outer spaces (trim-duplicate) [ID-REG-0017]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 17 |
| 2 | **ID/Mã kiểm thử** | ID-REG-0017 |
| 3 | **Tên kiểm thử** | Kiểm tra ràng buộc đăng ký — email=existing email with outer spaces (trim-duplicate) [ID-REG-0017] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Register validation' khi 'email' bằng dữ liệu 'email=existing email with outer spaces (trim-duplicate)'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Blank Identity DB; Billing spy; valid P0 request except the named field |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Cấu hình Billing stub thành công/từ chối/lỗi đúng case; ghi số lần gọi và dữ liệu được forward. 3) Thực hiện chính xác: POST /api/auth/register; no bearer; JSON uses R-OK/P0 from 01a with the single TestData field mutation. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: email=existing email with outer spaces (trim-duplicate)]. |
| 7 | **Dữ liệu để kiểm thử** | Payload nền: {"username":"qa_reg_ID_REG_0017","fullName":"QA Registration ID_REG_0017","email":"qa.reg.ID_REG_0017@example.com","password":"QaPass#2026!","confirmPassword":"QaPass#2026!","phone":"+1-555-0100","planType":"MONTHLY","cardHolderName":"QA TEST","cardNumber":"4242424242424242","expiryDate":"12/40","cvv":"123"}; chỉ thay đổi dữ liệu này: email=existing email with outer spaces (trim-duplicate). Concrete value for email = " qa.reg.RUN001@example.com "; seed trimmed equivalent. Thẻ là dữ liệu test. POST /api/auth/register; no bearer; JSON uses R-OK/P0 from 01a with the single TestData field mutation |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 500. Nếu chặn trước Billing: xác nhận không có User/Subscription/refresh-token và Billing call count=0. Khi lỗi phát sinh từ/sau Billing: đối chiếu số call/outcome và xác nhận transaction/rollback đúng Expected. Trong mọi nhánh, response không chứa PasswordHash/password/PAN/CVV. Xác nhận Billing call count/outcome phù hợp với nhánh Expected; chỉ tạo subscription/token sau đăng ký thành công; không log hoặc trả credential/card data. Expected theo source/acceptance: no duplicate row; detect trim-before-check defect if 500 [Đối chiếu cho biến thể: email=existing email with outer spaces (trim-duplicate)] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: RegisterRequest; AuthController.Register; AuthService.RegisterAsync. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 18. ID-REG-0018 — Kiểm tra ràng buộc đăng ký — password=omit (missing) [ID-REG-0018]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 18 |
| 2 | **ID/Mã kiểm thử** | ID-REG-0018 |
| 3 | **Tên kiểm thử** | Kiểm tra ràng buộc đăng ký — password=omit (missing) [ID-REG-0018] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Register validation' khi 'password' bằng dữ liệu 'password=omit (missing)'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Blank Identity DB; Billing spy; valid P0 request except the named field |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Cấu hình Billing stub thành công/từ chối/lỗi đúng case; ghi số lần gọi và dữ liệu được forward. 3) Thực hiện chính xác: POST /api/auth/register; no bearer; JSON uses R-OK/P0 from 01a with the single TestData field mutation. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: password=omit (missing)]. |
| 7 | **Dữ liệu để kiểm thử** | Payload nền: {"username":"qa_reg_ID_REG_0018","fullName":"QA Registration ID_REG_0018","email":"qa.reg.ID_REG_0018@example.com","password":"QaPass#2026!","confirmPassword":"QaPass#2026!","phone":"+1-555-0100","planType":"MONTHLY","cardHolderName":"QA TEST","cardNumber":"4242424242424242","expiryDate":"12/40","cvv":"123"}; chỉ thay đổi dữ liệu này: password=omit (missing). Concrete value for password = [remove the JSON property]. Thẻ là dữ liệu test. POST /api/auth/register; no bearer; JSON uses R-OK/P0 from 01a with the single TestData field mutation |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 400. Do lỗi chặn trước Billing: xác nhận không có User/Subscription/refresh-token và Billing call count=0. Trong mọi nhánh, response không chứa PasswordHash/password/PAN/CVV. Xác nhận Billing call count/outcome phù hợp với nhánh Expected; chỉ tạo subscription/token sau đăng ký thành công; không log hoặc trả credential/card data. Expected theo source/acceptance: 400 Required [Đối chiếu cho biến thể: password=omit (missing)] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: RegisterRequest; AuthController.Register; AuthService.RegisterAsync. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 19. ID-REG-0019 — Kiểm tra ràng buộc đăng ký — password=5 chars (below-minimum) [ID-REG-0019]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 19 |
| 2 | **ID/Mã kiểm thử** | ID-REG-0019 |
| 3 | **Tên kiểm thử** | Kiểm tra ràng buộc đăng ký — password=5 chars (below-minimum) [ID-REG-0019] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Register validation' khi 'password' bằng dữ liệu 'password=5 chars (below-minimum)'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Blank Identity DB; Billing spy; valid P0 request except the named field |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Cấu hình Billing stub thành công/từ chối/lỗi đúng case; ghi số lần gọi và dữ liệu được forward. 3) Thực hiện chính xác: POST /api/auth/register; no bearer; JSON uses R-OK/P0 from 01a with the single TestData field mutation. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: password=5 chars (below-minimum)]. |
| 7 | **Dữ liệu để kiểm thử** | Payload nền: {"username":"qa_reg_ID_REG_0019","fullName":"QA Registration ID_REG_0019","email":"qa.reg.ID_REG_0019@example.com","password":"QaPass#2026!","confirmPassword":"QaPass#2026!","phone":"+1-555-0100","planType":"MONTHLY","cardHolderName":"QA TEST","cardNumber":"4242424242424242","expiryDate":"12/40","cvv":"123"}; chỉ thay đổi dữ liệu này: password=5 chars (below-minimum). Concrete value for password = "Qa123". Thẻ là dữ liệu test. POST /api/auth/register; no bearer; JSON uses R-OK/P0 from 01a with the single TestData field mutation |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 400. Do lỗi chặn trước Billing: xác nhận không có User/Subscription/refresh-token và Billing call count=0. Trong mọi nhánh, response không chứa PasswordHash/password/PAN/CVV. Xác nhận Billing call count/outcome phù hợp với nhánh Expected; chỉ tạo subscription/token sau đăng ký thành công; không log hoặc trả credential/card data. Expected theo source/acceptance: 400; no hash [Đối chiếu cho biến thể: password=5 chars (below-minimum)] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: RegisterRequest; AuthController.Register; AuthService.RegisterAsync. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 20. ID-REG-0020 — Kiểm tra ràng buộc đăng ký — password=6 ASCII chars (minimum) [ID-REG-0020]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 20 |
| 2 | **ID/Mã kiểm thử** | ID-REG-0020 |
| 3 | **Tên kiểm thử** | Kiểm tra ràng buộc đăng ký — password=6 ASCII chars (minimum) [ID-REG-0020] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Register validation' khi 'password' bằng dữ liệu 'password=6 ASCII chars (minimum)'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Blank Identity DB; Billing spy; valid P0 request except the named field |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Cấu hình Billing stub thành công/từ chối/lỗi đúng case; ghi số lần gọi và dữ liệu được forward. 3) Thực hiện chính xác: POST /api/auth/register; no bearer; JSON uses R-OK/P0 from 01a with the single TestData field mutation. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: password=6 ASCII chars (minimum)]. |
| 7 | **Dữ liệu để kiểm thử** | Payload nền: {"username":"qa_reg_ID_REG_0020","fullName":"QA Registration ID_REG_0020","email":"qa.reg.ID_REG_0020@example.com","password":"QaPass#2026!","confirmPassword":"QaPass#2026!","phone":"+1-555-0100","planType":"MONTHLY","cardHolderName":"QA TEST","cardNumber":"4242424242424242","expiryDate":"12/40","cvv":"123"}; chỉ thay đổi dữ liệu này: password=6 ASCII chars (minimum). Concrete value for password = "Qa1234". Thẻ là dữ liệu test. POST /api/auth/register; no bearer; JSON uses R-OK/P0 from 01a with the single TestData field mutation |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 201. Khi thành công (201): xác nhận đúng một User role MEMBER, một Subscription và refresh-token ở trạng thái dự kiến; đối chiếu dữ liệu Billing đã nhận. Trong mọi nhánh, response không chứa PasswordHash/password/PAN/CVV. Xác nhận Billing call count/outcome phù hợp với nhánh Expected; chỉ tạo subscription/token sau đăng ký thành công; không log hoặc trả credential/card data. Expected theo source/acceptance: 201 Created theo fixture R-OK thành công; Success=true; đúng một User, Subscription và refresh token; Billing nhận dữ liệu đã chuẩn hóa; response không chứa PasswordHash/password/CVV. [Đối chiếu cho biến thể: password=6 ASCII chars (minimum)] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: RegisterRequest; AuthController.Register; AuthService.RegisterAsync. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 21. ID-REG-0021 — Kiểm tra ràng buộc đăng ký — password=72 ASCII bytes (72-bytes) [ID-REG-0021]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 21 |
| 2 | **ID/Mã kiểm thử** | ID-REG-0021 |
| 3 | **Tên kiểm thử** | Kiểm tra ràng buộc đăng ký — password=72 ASCII bytes (72-bytes) [ID-REG-0021] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Register validation' khi 'password' bằng dữ liệu 'password=72 ASCII bytes (72-bytes)'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Blank Identity DB; Billing spy; valid P0 request except the named field |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Cấu hình Billing stub thành công/từ chối/lỗi đúng case; ghi số lần gọi và dữ liệu được forward. 3) Thực hiện chính xác: POST /api/auth/register; no bearer; JSON uses R-OK/P0 from 01a with the single TestData field mutation. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: password=72 ASCII bytes (72-bytes)]. |
| 7 | **Dữ liệu để kiểm thử** | Payload nền: {"username":"qa_reg_ID_REG_0021","fullName":"QA Registration ID_REG_0021","email":"qa.reg.ID_REG_0021@example.com","password":"QaPass#2026!","confirmPassword":"QaPass#2026!","phone":"+1-555-0100","planType":"MONTHLY","cardHolderName":"QA TEST","cardNumber":"4242424242424242","expiryDate":"12/40","cvv":"123"}; chỉ thay đổi dữ liệu này: password=72 ASCII bytes (72-bytes). Concrete value for password = repeat("P", 72). Thẻ là dữ liệu test. POST /api/auth/register; no bearer; JSON uses R-OK/P0 from 01a with the single TestData field mutation |
| 8 | **Kết quả mong đợi** | Xác nhận phản hồi HTTP và trạng thái giao dịch khớp chính xác hợp đồng nguồn. Ở nhánh chấp nhận đăng ký (201): xác nhận đúng một User role MEMBER, một Subscription và refresh-token ở trạng thái dự kiến; đối chiếu dữ liệu Billing đã nhận. Ở nhánh từ chối trước Billing: xác nhận không có User/Subscription/refresh-token và Billing call count=0. Ở nhánh lỗi từ/sau Billing: đối chiếu số call/outcome và xác nhận transaction/rollback đúng Expected. Trong mọi nhánh, response không chứa PasswordHash/password/PAN/CVV. Xác nhận Billing call count/outcome phù hợp với nhánh Expected; chỉ tạo subscription/token sau đăng ký thành công; không log hoặc trả credential/card data. Expected theo source/acceptance: hash and login consistently [Đối chiếu cho biến thể: password=72 ASCII bytes (72-bytes)] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: RegisterRequest; AuthController.Register; AuthService.RegisterAsync. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 22. ID-REG-0022 — Kiểm tra ràng buộc đăng ký — password=73 ASCII bytes (73-bytes) [ID-REG-0022]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 22 |
| 2 | **ID/Mã kiểm thử** | ID-REG-0022 |
| 3 | **Tên kiểm thử** | Kiểm tra ràng buộc đăng ký — password=73 ASCII bytes (73-bytes) [ID-REG-0022] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Register validation' khi 'password' bằng dữ liệu 'password=73 ASCII bytes (73-bytes)'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Blank Identity DB; Billing spy; valid P0 request except the named field |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Cấu hình Billing stub thành công/từ chối/lỗi đúng case; ghi số lần gọi và dữ liệu được forward. 3) Thực hiện chính xác: POST /api/auth/register; no bearer; JSON uses R-OK/P0 from 01a with the single TestData field mutation. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: password=73 ASCII bytes (73-bytes)]. |
| 7 | **Dữ liệu để kiểm thử** | Payload nền: {"username":"qa_reg_ID_REG_0022","fullName":"QA Registration ID_REG_0022","email":"qa.reg.ID_REG_0022@example.com","password":"QaPass#2026!","confirmPassword":"QaPass#2026!","phone":"+1-555-0100","planType":"MONTHLY","cardHolderName":"QA TEST","cardNumber":"4242424242424242","expiryDate":"12/40","cvv":"123"}; chỉ thay đổi dữ liệu này: password=73 ASCII bytes (73-bytes). Concrete value for password = repeat("P", 73). Thẻ là dữ liệu test. POST /api/auth/register; no bearer; JSON uses R-OK/P0 from 01a with the single TestData field mutation |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 500. Nếu chặn trước Billing: xác nhận không có User/Subscription/refresh-token và Billing call count=0. Khi lỗi phát sinh từ/sau Billing: đối chiếu số call/outcome và xác nhận transaction/rollback đúng Expected. Trong mọi nhánh, response không chứa PasswordHash/password/PAN/CVV. Xác nhận Billing call count/outcome phù hợp với nhánh Expected; chỉ tạo subscription/token sau đăng ký thành công; không log hoặc trả credential/card data. Expected theo source/acceptance: reject clearly or hash correctly; never 500/truncate [Đối chiếu cho biến thể: password=73 ASCII bytes (73-bytes)] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: RegisterRequest; AuthController.Register; AuthService.RegisterAsync. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 23. ID-REG-0023 — Kiểm tra ràng buộc đăng ký — password=100 ASCII chars (maximum) [ID-REG-0023]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 23 |
| 2 | **ID/Mã kiểm thử** | ID-REG-0023 |
| 3 | **Tên kiểm thử** | Kiểm tra ràng buộc đăng ký — password=100 ASCII chars (maximum) [ID-REG-0023] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Register validation' khi 'password' bằng dữ liệu 'password=100 ASCII chars (maximum)'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Blank Identity DB; Billing spy; valid P0 request except the named field |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Cấu hình Billing stub thành công/từ chối/lỗi đúng case; ghi số lần gọi và dữ liệu được forward. 3) Thực hiện chính xác: POST /api/auth/register; no bearer; JSON uses R-OK/P0 from 01a with the single TestData field mutation. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: password=100 ASCII chars (maximum)]. |
| 7 | **Dữ liệu để kiểm thử** | Payload nền: {"username":"qa_reg_ID_REG_0023","fullName":"QA Registration ID_REG_0023","email":"qa.reg.ID_REG_0023@example.com","password":"QaPass#2026!","confirmPassword":"QaPass#2026!","phone":"+1-555-0100","planType":"MONTHLY","cardHolderName":"QA TEST","cardNumber":"4242424242424242","expiryDate":"12/40","cvv":"123"}; chỉ thay đổi dữ liệu này: password=100 ASCII chars (maximum). Concrete value for password = repeat("P", 100). Thẻ là dữ liệu test. POST /api/auth/register; no bearer; JSON uses R-OK/P0 from 01a with the single TestData field mutation |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 500. Nếu chặn trước Billing: xác nhận không có User/Subscription/refresh-token và Billing call count=0. Khi lỗi phát sinh từ/sau Billing: đối chiếu số call/outcome và xác nhận transaction/rollback đúng Expected. Trong mọi nhánh, response không chứa PasswordHash/password/PAN/CVV. Xác nhận Billing call count/outcome phù hợp với nhánh Expected; chỉ tạo subscription/token sau đăng ký thành công; không log hoặc trả credential/card data. Expected theo source/acceptance: no 500/truncation; accepted password must login [Đối chiếu cho biến thể: password=100 ASCII chars (maximum)] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: RegisterRequest; AuthController.Register; AuthService.RegisterAsync. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 24. ID-REG-0024 — Kiểm tra ràng buộc đăng ký — password=101 chars (above-maximum) [ID-REG-0024]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 24 |
| 2 | **ID/Mã kiểm thử** | ID-REG-0024 |
| 3 | **Tên kiểm thử** | Kiểm tra ràng buộc đăng ký — password=101 chars (above-maximum) [ID-REG-0024] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Register validation' khi 'password' bằng dữ liệu 'password=101 chars (above-maximum)'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Blank Identity DB; Billing spy; valid P0 request except the named field |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Cấu hình Billing stub thành công/từ chối/lỗi đúng case; ghi số lần gọi và dữ liệu được forward. 3) Thực hiện chính xác: POST /api/auth/register; no bearer; JSON uses R-OK/P0 from 01a with the single TestData field mutation. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: password=101 chars (above-maximum)]. |
| 7 | **Dữ liệu để kiểm thử** | Payload nền: {"username":"qa_reg_ID_REG_0024","fullName":"QA Registration ID_REG_0024","email":"qa.reg.ID_REG_0024@example.com","password":"QaPass#2026!","confirmPassword":"QaPass#2026!","phone":"+1-555-0100","planType":"MONTHLY","cardHolderName":"QA TEST","cardNumber":"4242424242424242","expiryDate":"12/40","cvv":"123"}; chỉ thay đổi dữ liệu này: password=101 chars (above-maximum). Concrete value for password = repeat("A", 101). Thẻ là dữ liệu test. POST /api/auth/register; no bearer; JSON uses R-OK/P0 from 01a with the single TestData field mutation |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 400. Do lỗi chặn trước Billing: xác nhận không có User/Subscription/refresh-token và Billing call count=0. Trong mọi nhánh, response không chứa PasswordHash/password/PAN/CVV. Xác nhận Billing call count/outcome phù hợp với nhánh Expected; chỉ tạo subscription/token sau đăng ký thành công; không log hoặc trả credential/card data. Expected theo source/acceptance: 400 [Đối chiếu cho biến thể: password=101 chars (above-maximum)] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: RegisterRequest; AuthController.Register; AuthService.RegisterAsync. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 25. ID-REG-0025 — Kiểm tra ràng buộc đăng ký — password=Unicode value >72 UTF-8 bytes (unicode-byte-boundary) [ID-REG-0025]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 25 |
| 2 | **ID/Mã kiểm thử** | ID-REG-0025 |
| 3 | **Tên kiểm thử** | Kiểm tra ràng buộc đăng ký — password=Unicode value >72 UTF-8 bytes (unicode-byte-boundary) [ID-REG-0025] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Register validation' khi 'password' bằng dữ liệu 'password=Unicode value >72 UTF-8 bytes (unicode-byte-boundary)'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Blank Identity DB; Billing spy; valid P0 request except the named field |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Cấu hình Billing stub thành công/từ chối/lỗi đúng case; ghi số lần gọi và dữ liệu được forward. 3) Thực hiện chính xác: POST /api/auth/register; no bearer; JSON uses R-OK/P0 from 01a with the single TestData field mutation. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: password=Unicode value >72 UTF-8 bytes (unicode-byte-boundary)]. |
| 7 | **Dữ liệu để kiểm thử** | Payload nền: {"username":"qa_reg_ID_REG_0025","fullName":"QA Registration ID_REG_0025","email":"qa.reg.ID_REG_0025@example.com","password":"QaPass#2026!","confirmPassword":"QaPass#2026!","phone":"+1-555-0100","planType":"MONTHLY","cardHolderName":"QA TEST","cardNumber":"4242424242424242","expiryDate":"12/40","cvv":"123"}; chỉ thay đổi dữ liệu này: password=Unicode value >72 UTF-8 bytes (unicode-byte-boundary). Concrete value for password = repeat("é", 37), exactly 74 UTF-8 bytes. Thẻ là dữ liệu test. POST /api/auth/register; no bearer; JSON uses R-OK/P0 from 01a with the single TestData field mutation |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 500. Nếu chặn trước Billing: xác nhận không có User/Subscription/refresh-token và Billing call count=0. Khi lỗi phát sinh từ/sau Billing: đối chiếu số call/outcome và xác nhận transaction/rollback đúng Expected. Trong mọi nhánh, response không chứa PasswordHash/password/PAN/CVV. Xác nhận Billing call count/outcome phù hợp với nhánh Expected; chỉ tạo subscription/token sau đăng ký thành công; không log hoặc trả credential/card data. Expected theo source/acceptance: byte-limit behavior explicit; no 500 [Đối chiếu cho biến thể: password=Unicode value >72 UTF-8 bytes (unicode-byte-boundary)] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: RegisterRequest; AuthController.Register; AuthService.RegisterAsync. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 26. ID-REG-0026 — Kiểm tra ràng buộc đăng ký — confirmPassword=does not equal password (mismatch) [ID-REG-0026]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 26 |
| 2 | **ID/Mã kiểm thử** | ID-REG-0026 |
| 3 | **Tên kiểm thử** | Kiểm tra ràng buộc đăng ký — confirmPassword=does not equal password (mismatch) [ID-REG-0026] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Register validation' khi 'confirmPassword' bằng dữ liệu 'confirmPassword=does not equal password (mismatch)'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Blank Identity DB; Billing spy; valid P0 request except the named field |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Cấu hình Billing stub thành công/từ chối/lỗi đúng case; ghi số lần gọi và dữ liệu được forward. 3) Thực hiện chính xác: POST /api/auth/register; no bearer; JSON uses R-OK/P0 from 01a with the single TestData field mutation. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: confirmPassword=does not equal password (mismatch)]. |
| 7 | **Dữ liệu để kiểm thử** | Payload nền: {"username":"qa_reg_ID_REG_0026","fullName":"QA Registration ID_REG_0026","email":"qa.reg.ID_REG_0026@example.com","password":"QaPass#2026!","confirmPassword":"QaPass#2026!","phone":"+1-555-0100","planType":"MONTHLY","cardHolderName":"QA TEST","cardNumber":"4242424242424242","expiryDate":"12/40","cvv":"123"}; chỉ thay đổi dữ liệu này: confirmPassword=does not equal password (mismatch). Concrete value for confirmPassword = "Different#2026" while password="QaPass#2026!". Thẻ là dữ liệu test. POST /api/auth/register; no bearer; JSON uses R-OK/P0 from 01a with the single TestData field mutation |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 400. Do lỗi chặn trước Billing: xác nhận không có User/Subscription/refresh-token và Billing call count=0. Trong mọi nhánh, response không chứa PasswordHash/password/PAN/CVV. Xác nhận Billing call count/outcome phù hợp với nhánh Expected; chỉ tạo subscription/token sau đăng ký thành công; không log hoặc trả credential/card data. Expected theo source/acceptance: 400 Compare [Đối chiếu cho biến thể: confirmPassword=does not equal password (mismatch)] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: RegisterRequest; AuthController.Register; AuthService.RegisterAsync. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 27. ID-REG-0027 — Kiểm tra ràng buộc đăng ký — confirmPassword=omit (omitted) [ID-REG-0027]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 27 |
| 2 | **ID/Mã kiểm thử** | ID-REG-0027 |
| 3 | **Tên kiểm thử** | Kiểm tra ràng buộc đăng ký — confirmPassword=omit (omitted) [ID-REG-0027] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Register validation' khi 'confirmPassword' bằng dữ liệu 'confirmPassword=omit (omitted)'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Blank Identity DB; Billing spy; valid P0 request except the named field |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Cấu hình Billing stub thành công/từ chối/lỗi đúng case; ghi số lần gọi và dữ liệu được forward. 3) Thực hiện chính xác: POST /api/auth/register; no bearer; JSON uses R-OK/P0 from 01a with the single TestData field mutation. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: confirmPassword=omit (omitted)]. |
| 7 | **Dữ liệu để kiểm thử** | Payload nền: {"username":"qa_reg_ID_REG_0027","fullName":"QA Registration ID_REG_0027","email":"qa.reg.ID_REG_0027@example.com","password":"QaPass#2026!","confirmPassword":"QaPass#2026!","phone":"+1-555-0100","planType":"MONTHLY","cardHolderName":"QA TEST","cardNumber":"4242424242424242","expiryDate":"12/40","cvv":"123"}; chỉ thay đổi dữ liệu này: confirmPassword=omit (omitted). Concrete value for confirmPassword = [remove the JSON property]. Thẻ là dữ liệu test. POST /api/auth/register; no bearer; JSON uses R-OK/P0 from 01a with the single TestData field mutation |
| 8 | **Kết quả mong đợi** | Xác nhận phản hồi HTTP và trạng thái giao dịch khớp chính xác hợp đồng nguồn. Ở nhánh chấp nhận đăng ký (201): xác nhận đúng một User role MEMBER, một Subscription và refresh-token ở trạng thái dự kiến; đối chiếu dữ liệu Billing đã nhận. Ở nhánh từ chối trước Billing: xác nhận không có User/Subscription/refresh-token và Billing call count=0. Ở nhánh lỗi từ/sau Billing: đối chiếu số call/outcome và xác nhận transaction/rollback đúng Expected. Trong mọi nhánh, response không chứa PasswordHash/password/PAN/CVV. Xác nhận Billing call count/outcome phù hợp với nhánh Expected; chỉ tạo subscription/token sau đăng ký thành công; không log hoặc trả credential/card data. Expected theo source/acceptance: contract decision; DTO currently nullable/not Required [Đối chiếu cho biến thể: confirmPassword=omit (omitted)] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: RegisterRequest; AuthController.Register; AuthService.RegisterAsync. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 28. ID-REG-0028 — Kiểm tra ràng buộc đăng ký — phone=null (null) [ID-REG-0028]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 28 |
| 2 | **ID/Mã kiểm thử** | ID-REG-0028 |
| 3 | **Tên kiểm thử** | Kiểm tra ràng buộc đăng ký — phone=null (null) [ID-REG-0028] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Register validation' khi 'phone' bằng dữ liệu 'phone=null (null)'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Blank Identity DB; Billing spy; valid P0 request except the named field |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Cấu hình Billing stub thành công/từ chối/lỗi đúng case; ghi số lần gọi và dữ liệu được forward. 3) Thực hiện chính xác: POST /api/auth/register; no bearer; JSON uses R-OK/P0 from 01a with the single TestData field mutation. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: phone=null (null)]. |
| 7 | **Dữ liệu để kiểm thử** | Payload nền: {"username":"qa_reg_ID_REG_0028","fullName":"QA Registration ID_REG_0028","email":"qa.reg.ID_REG_0028@example.com","password":"QaPass#2026!","confirmPassword":"QaPass#2026!","phone":"+1-555-0100","planType":"MONTHLY","cardHolderName":"QA TEST","cardNumber":"4242424242424242","expiryDate":"12/40","cvv":"123"}; chỉ thay đổi dữ liệu này: phone=null (null). Concrete value for phone = use exact literal/length represented by 'null (null)'. Thẻ là dữ liệu test. POST /api/auth/register; no bearer; JSON uses R-OK/P0 from 01a with the single TestData field mutation |
| 8 | **Kết quả mong đợi** | Xác nhận phản hồi HTTP và trạng thái giao dịch khớp chính xác hợp đồng nguồn. Ở nhánh chấp nhận đăng ký (201): xác nhận đúng một User role MEMBER, một Subscription và refresh-token ở trạng thái dự kiến; đối chiếu dữ liệu Billing đã nhận. Ở nhánh từ chối trước Billing: xác nhận không có User/Subscription/refresh-token và Billing call count=0. Ở nhánh lỗi từ/sau Billing: đối chiếu số call/outcome và xác nhận transaction/rollback đúng Expected. Trong mọi nhánh, response không chứa PasswordHash/password/PAN/CVV. Xác nhận Billing call count/outcome phù hợp với nhánh Expected; chỉ tạo subscription/token sau đăng ký thành công; không log hoặc trả credential/card data. Expected theo source/acceptance: accepted as optional [Đối chiếu cho biến thể: phone=null (null)] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: RegisterRequest; AuthController.Register; AuthService.RegisterAsync. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 29. ID-REG-0029 — Kiểm tra ràng buộc đăng ký — phone=empty string (empty) [ID-REG-0029]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 29 |
| 2 | **ID/Mã kiểm thử** | ID-REG-0029 |
| 3 | **Tên kiểm thử** | Kiểm tra ràng buộc đăng ký — phone=empty string (empty) [ID-REG-0029] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Register validation' khi 'phone' bằng dữ liệu 'phone=empty string (empty)'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Blank Identity DB; Billing spy; valid P0 request except the named field |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Cấu hình Billing stub thành công/từ chối/lỗi đúng case; ghi số lần gọi và dữ liệu được forward. 3) Thực hiện chính xác: POST /api/auth/register; no bearer; JSON uses R-OK/P0 from 01a with the single TestData field mutation. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: phone=empty string (empty)]. |
| 7 | **Dữ liệu để kiểm thử** | Payload nền: {"username":"qa_reg_ID_REG_0029","fullName":"QA Registration ID_REG_0029","email":"qa.reg.ID_REG_0029@example.com","password":"QaPass#2026!","confirmPassword":"QaPass#2026!","phone":"+1-555-0100","planType":"MONTHLY","cardHolderName":"QA TEST","cardNumber":"4242424242424242","expiryDate":"12/40","cvv":"123"}; chỉ thay đổi dữ liệu này: phone=empty string (empty). Concrete value for phone = use exact literal/length represented by 'empty string (empty)'. Thẻ là dữ liệu test. POST /api/auth/register; no bearer; JSON uses R-OK/P0 from 01a with the single TestData field mutation |
| 8 | **Kết quả mong đợi** | Xác nhận phản hồi HTTP và trạng thái giao dịch khớp chính xác hợp đồng nguồn. Ở nhánh chấp nhận đăng ký (201): xác nhận đúng một User role MEMBER, một Subscription và refresh-token ở trạng thái dự kiến; đối chiếu dữ liệu Billing đã nhận. Ở nhánh từ chối trước Billing: xác nhận không có User/Subscription/refresh-token và Billing call count=0. Ở nhánh lỗi từ/sau Billing: đối chiếu số call/outcome và xác nhận transaction/rollback đúng Expected. Trong mọi nhánh, response không chứa PasswordHash/password/PAN/CVV. Xác nhận Billing call count/outcome phù hợp với nhánh Expected; chỉ tạo subscription/token sau đăng ký thành công; không log hoặc trả credential/card data. Expected theo source/acceptance: accepted as optional if PhoneAttribute allows empty [Đối chiếu cho biến thể: phone=empty string (empty)] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: RegisterRequest; AuthController.Register; AuthService.RegisterAsync. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 30. ID-REG-0030 — Kiểm tra ràng buộc đăng ký — phone=letters only (malformed) [ID-REG-0030]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 30 |
| 2 | **ID/Mã kiểm thử** | ID-REG-0030 |
| 3 | **Tên kiểm thử** | Kiểm tra ràng buộc đăng ký — phone=letters only (malformed) [ID-REG-0030] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Register validation' khi 'phone' bằng dữ liệu 'phone=letters only (malformed)'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Blank Identity DB; Billing spy; valid P0 request except the named field |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Cấu hình Billing stub thành công/từ chối/lỗi đúng case; ghi số lần gọi và dữ liệu được forward. 3) Thực hiện chính xác: POST /api/auth/register; no bearer; JSON uses R-OK/P0 from 01a with the single TestData field mutation. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: phone=letters only (malformed)]. |
| 7 | **Dữ liệu để kiểm thử** | Payload nền: {"username":"qa_reg_ID_REG_0030","fullName":"QA Registration ID_REG_0030","email":"qa.reg.ID_REG_0030@example.com","password":"QaPass#2026!","confirmPassword":"QaPass#2026!","phone":"+1-555-0100","planType":"MONTHLY","cardHolderName":"QA TEST","cardNumber":"4242424242424242","expiryDate":"12/40","cvv":"123"}; chỉ thay đổi dữ liệu này: phone=letters only (malformed). Concrete value for phone = raw invalid JSON bytes: {"title":. Thẻ là dữ liệu test. POST /api/auth/register; no bearer; JSON uses R-OK/P0 from 01a with the single TestData field mutation |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 400. Do lỗi chặn trước Billing: xác nhận không có User/Subscription/refresh-token và Billing call count=0. Trong mọi nhánh, response không chứa PasswordHash/password/PAN/CVV. Xác nhận Billing call count/outcome phù hợp với nhánh Expected; chỉ tạo subscription/token sau đăng ký thành công; không log hoặc trả credential/card data. Expected theo source/acceptance: 400 Phone [Đối chiếu cho biến thể: phone=letters only (malformed)] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: RegisterRequest; AuthController.Register; AuthService.RegisterAsync. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 31. ID-REG-0031 — Kiểm tra ràng buộc đăng ký — phone=20 chars accepted by PhoneAttribute (maximum) [ID-REG-0031]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 31 |
| 2 | **ID/Mã kiểm thử** | ID-REG-0031 |
| 3 | **Tên kiểm thử** | Kiểm tra ràng buộc đăng ký — phone=20 chars accepted by PhoneAttribute (maximum) [ID-REG-0031] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Register validation' khi 'phone' bằng dữ liệu 'phone=20 chars accepted by PhoneAttribute (maximum)'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Blank Identity DB; Billing spy; valid P0 request except the named field |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Cấu hình Billing stub thành công/từ chối/lỗi đúng case; ghi số lần gọi và dữ liệu được forward. 3) Thực hiện chính xác: POST /api/auth/register; no bearer; JSON uses R-OK/P0 from 01a with the single TestData field mutation. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: phone=20 chars accepted by PhoneAttribute (maximum)]. |
| 7 | **Dữ liệu để kiểm thử** | Payload nền: {"username":"qa_reg_ID_REG_0031","fullName":"QA Registration ID_REG_0031","email":"qa.reg.ID_REG_0031@example.com","password":"QaPass#2026!","confirmPassword":"QaPass#2026!","phone":"+1-555-0100","planType":"MONTHLY","cardHolderName":"QA TEST","cardNumber":"4242424242424242","expiryDate":"12/40","cvv":"123"}; chỉ thay đổi dữ liệu này: phone=20 chars accepted by PhoneAttribute (maximum). Concrete value for phone = "+1-555-010-123456789" (exactly 20 characters). Thẻ là dữ liệu test. POST /api/auth/register; no bearer; JSON uses R-OK/P0 from 01a with the single TestData field mutation |
| 8 | **Kết quả mong đợi** | Xác nhận phản hồi HTTP và trạng thái giao dịch khớp chính xác hợp đồng nguồn. Ở nhánh chấp nhận đăng ký (201): xác nhận đúng một User role MEMBER, một Subscription và refresh-token ở trạng thái dự kiến; đối chiếu dữ liệu Billing đã nhận. Ở nhánh từ chối trước Billing: xác nhận không có User/Subscription/refresh-token và Billing call count=0. Ở nhánh lỗi từ/sau Billing: đối chiếu số call/outcome và xác nhận transaction/rollback đúng Expected. Trong mọi nhánh, response không chứa PasswordHash/password/PAN/CVV. Xác nhận Billing call count/outcome phù hợp với nhánh Expected; chỉ tạo subscription/token sau đăng ký thành công; không log hoặc trả credential/card data. Expected theo source/acceptance: passes max length [Đối chiếu cho biến thể: phone=20 chars accepted by PhoneAttribute (maximum)] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: RegisterRequest; AuthController.Register; AuthService.RegisterAsync. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 32. ID-REG-0032 — Kiểm tra ràng buộc đăng ký — phone=21 chars (max-plus-one) [ID-REG-0032]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 32 |
| 2 | **ID/Mã kiểm thử** | ID-REG-0032 |
| 3 | **Tên kiểm thử** | Kiểm tra ràng buộc đăng ký — phone=21 chars (max-plus-one) [ID-REG-0032] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Register validation' khi 'phone' bằng dữ liệu 'phone=21 chars (max-plus-one)'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Blank Identity DB; Billing spy; valid P0 request except the named field |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Cấu hình Billing stub thành công/từ chối/lỗi đúng case; ghi số lần gọi và dữ liệu được forward. 3) Thực hiện chính xác: POST /api/auth/register; no bearer; JSON uses R-OK/P0 from 01a with the single TestData field mutation. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: phone=21 chars (max-plus-one)]. |
| 7 | **Dữ liệu để kiểm thử** | Payload nền: {"username":"qa_reg_ID_REG_0032","fullName":"QA Registration ID_REG_0032","email":"qa.reg.ID_REG_0032@example.com","password":"QaPass#2026!","confirmPassword":"QaPass#2026!","phone":"+1-555-0100","planType":"MONTHLY","cardHolderName":"QA TEST","cardNumber":"4242424242424242","expiryDate":"12/40","cvv":"123"}; chỉ thay đổi dữ liệu này: phone=21 chars (max-plus-one). Concrete value for phone = "+1-555-010-1234567890" (exactly 21 characters). Thẻ là dữ liệu test. POST /api/auth/register; no bearer; JSON uses R-OK/P0 from 01a with the single TestData field mutation |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 400. Do lỗi chặn trước Billing: xác nhận không có User/Subscription/refresh-token và Billing call count=0. Trong mọi nhánh, response không chứa PasswordHash/password/PAN/CVV. Xác nhận Billing call count/outcome phù hợp với nhánh Expected; chỉ tạo subscription/token sau đăng ký thành công; không log hoặc trả credential/card data. Expected theo source/acceptance: 400 length [Đối chiếu cho biến thể: phone=21 chars (max-plus-one)] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: RegisterRequest; AuthController.Register; AuthService.RegisterAsync. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 33. ID-REG-0033 — Kiểm tra ràng buộc đăng ký — planType=omit (missing) [ID-REG-0033]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 33 |
| 2 | **ID/Mã kiểm thử** | ID-REG-0033 |
| 3 | **Tên kiểm thử** | Kiểm tra ràng buộc đăng ký — planType=omit (missing) [ID-REG-0033] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Register validation' khi 'planType' bằng dữ liệu 'planType=omit (missing)'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Blank Identity DB; Billing spy; valid P0 request except the named field |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Cấu hình Billing stub thành công/từ chối/lỗi đúng case; ghi số lần gọi và dữ liệu được forward. 3) Thực hiện chính xác: POST /api/auth/register; no bearer; JSON uses R-OK/P0 from 01a with the single TestData field mutation. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: planType=omit (missing)]. |
| 7 | **Dữ liệu để kiểm thử** | Payload nền: {"username":"qa_reg_ID_REG_0033","fullName":"QA Registration ID_REG_0033","email":"qa.reg.ID_REG_0033@example.com","password":"QaPass#2026!","confirmPassword":"QaPass#2026!","phone":"+1-555-0100","planType":"MONTHLY","cardHolderName":"QA TEST","cardNumber":"4242424242424242","expiryDate":"12/40","cvv":"123"}; chỉ thay đổi dữ liệu này: planType=omit (missing). Concrete value for planType = [remove the JSON property]. Thẻ là dữ liệu test. POST /api/auth/register; no bearer; JSON uses R-OK/P0 from 01a with the single TestData field mutation |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 400. Do lỗi chặn trước Billing: xác nhận không có User/Subscription/refresh-token và Billing call count=0. Trong mọi nhánh, response không chứa PasswordHash/password/PAN/CVV. Xác nhận Billing call count/outcome phù hợp với nhánh Expected; chỉ tạo subscription/token sau đăng ký thành công; không log hoặc trả credential/card data. Expected theo source/acceptance: 400 Required [Đối chiếu cho biến thể: planType=omit (missing)] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: RegisterRequest; AuthController.Register; AuthService.RegisterAsync. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 34. ID-REG-0034 — Kiểm tra ràng buộc đăng ký — planType=spaces (whitespace) [ID-REG-0034]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 34 |
| 2 | **ID/Mã kiểm thử** | ID-REG-0034 |
| 3 | **Tên kiểm thử** | Kiểm tra ràng buộc đăng ký — planType=spaces (whitespace) [ID-REG-0034] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Register validation' khi 'planType' bằng dữ liệu 'planType=spaces (whitespace)'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Blank Identity DB; Billing spy; valid P0 request except the named field |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Cấu hình Billing stub thành công/từ chối/lỗi đúng case; ghi số lần gọi và dữ liệu được forward. 3) Thực hiện chính xác: POST /api/auth/register; no bearer; JSON uses R-OK/P0 from 01a with the single TestData field mutation. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: planType=spaces (whitespace)]. |
| 7 | **Dữ liệu để kiểm thử** | Payload nền: {"username":"qa_reg_ID_REG_0034","fullName":"QA Registration ID_REG_0034","email":"qa.reg.ID_REG_0034@example.com","password":"QaPass#2026!","confirmPassword":"QaPass#2026!","phone":"+1-555-0100","planType":"MONTHLY","cardHolderName":"QA TEST","cardNumber":"4242424242424242","expiryDate":"12/40","cvv":"123"}; chỉ thay đổi dữ liệu này: planType=spaces (whitespace). Concrete value for planType = [string containing exactly 3 U+0020 spaces]. Thẻ là dữ liệu test. POST /api/auth/register; no bearer; JSON uses R-OK/P0 from 01a with the single TestData field mutation |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 400. Do lỗi chặn trước Billing: xác nhận không có User/Subscription/refresh-token và Billing call count=0. Trong mọi nhánh, response không chứa PasswordHash/password/PAN/CVV. Xác nhận Billing call count/outcome phù hợp với nhánh Expected; chỉ tạo subscription/token sau đăng ký thành công; không log hoặc trả credential/card data. Expected theo source/acceptance: 400 Required [Đối chiếu cho biến thể: planType=spaces (whitespace)] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: RegisterRequest; AuthController.Register; AuthService.RegisterAsync. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 35. ID-REG-0035 — Kiểm tra ràng buộc đăng ký — planType=MONTHLY (monthly) [ID-REG-0035]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 35 |
| 2 | **ID/Mã kiểm thử** | ID-REG-0035 |
| 3 | **Tên kiểm thử** | Kiểm tra ràng buộc đăng ký — planType=MONTHLY (monthly) [ID-REG-0035] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Register validation' khi 'planType' bằng dữ liệu 'planType=MONTHLY (monthly)'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Blank Identity DB; Billing spy; valid P0 request except the named field |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Cấu hình Billing stub thành công/từ chối/lỗi đúng case; ghi số lần gọi và dữ liệu được forward. 3) Thực hiện chính xác: POST /api/auth/register; no bearer; JSON uses R-OK/P0 from 01a with the single TestData field mutation. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: planType=MONTHLY (monthly)]. |
| 7 | **Dữ liệu để kiểm thử** | Payload nền: {"username":"qa_reg_ID_REG_0035","fullName":"QA Registration ID_REG_0035","email":"qa.reg.ID_REG_0035@example.com","password":"QaPass#2026!","confirmPassword":"QaPass#2026!","phone":"+1-555-0100","planType":"MONTHLY","cardHolderName":"QA TEST","cardNumber":"4242424242424242","expiryDate":"12/40","cvv":"123"}; chỉ thay đổi dữ liệu này: planType=MONTHLY (monthly). Concrete value for planType = "MONTHLY". Thẻ là dữ liệu test. POST /api/auth/register; no bearer; JSON uses R-OK/P0 from 01a with the single TestData field mutation |
| 8 | **Kết quả mong đợi** | Xác nhận phản hồi HTTP và trạng thái giao dịch khớp chính xác hợp đồng nguồn. Ở nhánh chấp nhận đăng ký (201): xác nhận đúng một User role MEMBER, một Subscription và refresh-token ở trạng thái dự kiến; đối chiếu dữ liệu Billing đã nhận. Ở nhánh từ chối trước Billing: xác nhận không có User/Subscription/refresh-token và Billing call count=0. Ở nhánh lỗi từ/sau Billing: đối chiếu số call/outcome và xác nhận transaction/rollback đúng Expected. Trong mọi nhánh, response không chứa PasswordHash/password/PAN/CVV. Xác nhận Billing call count/outcome phù hợp với nhánh Expected; chỉ tạo subscription/token sau đăng ký thành công; không log hoặc trả credential/card data. Expected theo source/acceptance: accepted at $10 [Đối chiếu cho biến thể: planType=MONTHLY (monthly)] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: RegisterRequest; AuthController.Register; AuthService.RegisterAsync. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 36. ID-REG-0036 — Kiểm tra ràng buộc đăng ký — planType=ANNUAL (annual-alias) [ID-REG-0036]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 36 |
| 2 | **ID/Mã kiểm thử** | ID-REG-0036 |
| 3 | **Tên kiểm thử** | Kiểm tra ràng buộc đăng ký — planType=ANNUAL (annual-alias) [ID-REG-0036] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Register validation' khi 'planType' bằng dữ liệu 'planType=ANNUAL (annual-alias)'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Blank Identity DB; Billing spy; valid P0 request except the named field |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Cấu hình Billing stub thành công/từ chối/lỗi đúng case; ghi số lần gọi và dữ liệu được forward. 3) Thực hiện chính xác: POST /api/auth/register; no bearer; JSON uses R-OK/P0 from 01a with the single TestData field mutation. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: planType=ANNUAL (annual-alias)]. |
| 7 | **Dữ liệu để kiểm thử** | Payload nền: {"username":"qa_reg_ID_REG_0036","fullName":"QA Registration ID_REG_0036","email":"qa.reg.ID_REG_0036@example.com","password":"QaPass#2026!","confirmPassword":"QaPass#2026!","phone":"+1-555-0100","planType":"MONTHLY","cardHolderName":"QA TEST","cardNumber":"4242424242424242","expiryDate":"12/40","cvv":"123"}; chỉ thay đổi dữ liệu này: planType=ANNUAL (annual-alias). Concrete value for planType = "ANNUAL". Thẻ là dữ liệu test. POST /api/auth/register; no bearer; JSON uses R-OK/P0 from 01a with the single TestData field mutation |
| 8 | **Kết quả mong đợi** | Xác nhận phản hồi HTTP và trạng thái giao dịch khớp chính xác hợp đồng nguồn. Ở nhánh chấp nhận đăng ký (201): xác nhận đúng một User role MEMBER, một Subscription và refresh-token ở trạng thái dự kiến; đối chiếu dữ liệu Billing đã nhận. Ở nhánh từ chối trước Billing: xác nhận không có User/Subscription/refresh-token và Billing call count=0. Ở nhánh lỗi từ/sau Billing: đối chiếu số call/outcome và xác nhận transaction/rollback đúng Expected. Trong mọi nhánh, response không chứa PasswordHash/password/PAN/CVV. Xác nhận Billing call count/outcome phù hợp với nhánh Expected; chỉ tạo subscription/token sau đăng ký thành công; không log hoặc trả credential/card data. Expected theo source/acceptance: normalized to YEARLY at $100 [Đối chiếu cho biến thể: planType=ANNUAL (annual-alias)] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: RegisterRequest; AuthController.Register; AuthService.RegisterAsync. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 37. ID-REG-0037 — Kiểm tra ràng buộc đăng ký — planType=WEEKLY (invalid) [ID-REG-0037]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 37 |
| 2 | **ID/Mã kiểm thử** | ID-REG-0037 |
| 3 | **Tên kiểm thử** | Kiểm tra ràng buộc đăng ký — planType=WEEKLY (invalid) [ID-REG-0037] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Register validation' khi 'planType' bằng dữ liệu 'planType=WEEKLY (invalid)'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Blank Identity DB; Billing spy; valid P0 request except the named field |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Cấu hình Billing stub thành công/từ chối/lỗi đúng case; ghi số lần gọi và dữ liệu được forward. 3) Thực hiện chính xác: POST /api/auth/register; no bearer; JSON uses R-OK/P0 from 01a with the single TestData field mutation. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: planType=WEEKLY (invalid)]. |
| 7 | **Dữ liệu để kiểm thử** | Payload nền: {"username":"qa_reg_ID_REG_0037","fullName":"QA Registration ID_REG_0037","email":"qa.reg.ID_REG_0037@example.com","password":"QaPass#2026!","confirmPassword":"QaPass#2026!","phone":"+1-555-0100","planType":"MONTHLY","cardHolderName":"QA TEST","cardNumber":"4242424242424242","expiryDate":"12/40","cvv":"123"}; chỉ thay đổi dữ liệu này: planType=WEEKLY (invalid). Concrete value for planType = "WEEKLY". Thẻ là dữ liệu test. POST /api/auth/register; no bearer; JSON uses R-OK/P0 from 01a with the single TestData field mutation |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 400. Do lỗi chặn trước Billing: xác nhận không có User/Subscription/refresh-token và Billing call count=0. Trong mọi nhánh, response không chứa PasswordHash/password/PAN/CVV. Xác nhận Billing call count/outcome phù hợp với nhánh Expected; chỉ tạo subscription/token sau đăng ký thành công; không log hoặc trả credential/card data. Expected theo source/acceptance: 400; no user/payment [Đối chiếu cho biến thể: planType=WEEKLY (invalid)] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: RegisterRequest; AuthController.Register; AuthService.RegisterAsync. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 38. ID-REG-0038 — Kiểm tra ràng buộc đăng ký — cardHolderName=omit (missing) [ID-REG-0038]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 38 |
| 2 | **ID/Mã kiểm thử** | ID-REG-0038 |
| 3 | **Tên kiểm thử** | Kiểm tra ràng buộc đăng ký — cardHolderName=omit (missing) [ID-REG-0038] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Register validation' khi 'cardHolderName' bằng dữ liệu 'cardHolderName=omit (missing)'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Blank Identity DB; Billing spy; valid P0 request except the named field |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Cấu hình Billing stub thành công/từ chối/lỗi đúng case; ghi số lần gọi và dữ liệu được forward. 3) Thực hiện chính xác: POST /api/auth/register; no bearer; JSON uses R-OK/P0 from 01a with the single TestData field mutation. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: cardHolderName=omit (missing)]. |
| 7 | **Dữ liệu để kiểm thử** | Payload nền: {"username":"qa_reg_ID_REG_0038","fullName":"QA Registration ID_REG_0038","email":"qa.reg.ID_REG_0038@example.com","password":"QaPass#2026!","confirmPassword":"QaPass#2026!","phone":"+1-555-0100","planType":"MONTHLY","cardHolderName":"QA TEST","cardNumber":"4242424242424242","expiryDate":"12/40","cvv":"123"}; chỉ thay đổi dữ liệu này: cardHolderName=omit (missing). Concrete value for cardHolderName = [remove the JSON property]. Thẻ là dữ liệu test. POST /api/auth/register; no bearer; JSON uses R-OK/P0 from 01a with the single TestData field mutation |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 400. Do lỗi chặn trước Billing: xác nhận không có User/Subscription/refresh-token và Billing call count=0. Trong mọi nhánh, response không chứa PasswordHash/password/PAN/CVV. Xác nhận Billing call count/outcome phù hợp với nhánh Expected; chỉ tạo subscription/token sau đăng ký thành công; không log hoặc trả credential/card data. Expected theo source/acceptance: 400 Required [Đối chiếu cho biến thể: cardHolderName=omit (missing)] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: RegisterRequest; AuthController.Register; AuthService.RegisterAsync. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 39. ID-REG-0039 — Kiểm tra ràng buộc đăng ký — cardHolderName=spaces (blank) [ID-REG-0039]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 39 |
| 2 | **ID/Mã kiểm thử** | ID-REG-0039 |
| 3 | **Tên kiểm thử** | Kiểm tra ràng buộc đăng ký — cardHolderName=spaces (blank) [ID-REG-0039] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Register validation' khi 'cardHolderName' bằng dữ liệu 'cardHolderName=spaces (blank)'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Blank Identity DB; Billing spy; valid P0 request except the named field |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Cấu hình Billing stub thành công/từ chối/lỗi đúng case; ghi số lần gọi và dữ liệu được forward. 3) Thực hiện chính xác: POST /api/auth/register; no bearer; JSON uses R-OK/P0 from 01a with the single TestData field mutation. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: cardHolderName=spaces (blank)]. |
| 7 | **Dữ liệu để kiểm thử** | Payload nền: {"username":"qa_reg_ID_REG_0039","fullName":"QA Registration ID_REG_0039","email":"qa.reg.ID_REG_0039@example.com","password":"QaPass#2026!","confirmPassword":"QaPass#2026!","phone":"+1-555-0100","planType":"MONTHLY","cardHolderName":"QA TEST","cardNumber":"4242424242424242","expiryDate":"12/40","cvv":"123"}; chỉ thay đổi dữ liệu này: cardHolderName=spaces (blank). Concrete value for cardHolderName = use exact literal/length represented by 'spaces (blank)'. Thẻ là dữ liệu test. POST /api/auth/register; no bearer; JSON uses R-OK/P0 from 01a with the single TestData field mutation |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 400. Do lỗi chặn trước Billing: xác nhận không có User/Subscription/refresh-token và Billing call count=0. Trong mọi nhánh, response không chứa PasswordHash/password/PAN/CVV. Xác nhận Billing call count/outcome phù hợp với nhánh Expected; chỉ tạo subscription/token sau đăng ký thành công; không log hoặc trả credential/card data. Expected theo source/acceptance: 400 validation [Đối chiếu cho biến thể: cardHolderName=spaces (blank)] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: RegisterRequest; AuthController.Register; AuthService.RegisterAsync. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 40. ID-REG-0040 — Kiểm tra ràng buộc đăng ký — cardHolderName=100 chars (maximum) [ID-REG-0040]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 40 |
| 2 | **ID/Mã kiểm thử** | ID-REG-0040 |
| 3 | **Tên kiểm thử** | Kiểm tra ràng buộc đăng ký — cardHolderName=100 chars (maximum) [ID-REG-0040] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Register validation' khi 'cardHolderName' bằng dữ liệu 'cardHolderName=100 chars (maximum)'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Blank Identity DB; Billing spy; valid P0 request except the named field |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Cấu hình Billing stub thành công/từ chối/lỗi đúng case; ghi số lần gọi và dữ liệu được forward. 3) Thực hiện chính xác: POST /api/auth/register; no bearer; JSON uses R-OK/P0 from 01a with the single TestData field mutation. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: cardHolderName=100 chars (maximum)]. |
| 7 | **Dữ liệu để kiểm thử** | Payload nền: {"username":"qa_reg_ID_REG_0040","fullName":"QA Registration ID_REG_0040","email":"qa.reg.ID_REG_0040@example.com","password":"QaPass#2026!","confirmPassword":"QaPass#2026!","phone":"+1-555-0100","planType":"MONTHLY","cardHolderName":"QA TEST","cardNumber":"4242424242424242","expiryDate":"12/40","cvv":"123"}; chỉ thay đổi dữ liệu này: cardHolderName=100 chars (maximum). Concrete value for cardHolderName = repeat("A", 100). Thẻ là dữ liệu test. POST /api/auth/register; no bearer; JSON uses R-OK/P0 from 01a with the single TestData field mutation |
| 8 | **Kết quả mong đợi** | Xác nhận phản hồi HTTP và trạng thái giao dịch khớp chính xác hợp đồng nguồn. Ở nhánh chấp nhận đăng ký (201): xác nhận đúng một User role MEMBER, một Subscription và refresh-token ở trạng thái dự kiến; đối chiếu dữ liệu Billing đã nhận. Ở nhánh từ chối trước Billing: xác nhận không có User/Subscription/refresh-token và Billing call count=0. Ở nhánh lỗi từ/sau Billing: đối chiếu số call/outcome và xác nhận transaction/rollback đúng Expected. Trong mọi nhánh, response không chứa PasswordHash/password/PAN/CVV. Xác nhận Billing call count/outcome phù hợp với nhánh Expected; chỉ tạo subscription/token sau đăng ký thành công; không log hoặc trả credential/card data. Expected theo source/acceptance: passes billing validation [Đối chiếu cho biến thể: cardHolderName=100 chars (maximum)] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: RegisterRequest; AuthController.Register; AuthService.RegisterAsync. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 41. ID-REG-0041 — Kiểm tra ràng buộc đăng ký — cardHolderName=101 chars (max-plus-one) [ID-REG-0041]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 41 |
| 2 | **ID/Mã kiểm thử** | ID-REG-0041 |
| 3 | **Tên kiểm thử** | Kiểm tra ràng buộc đăng ký — cardHolderName=101 chars (max-plus-one) [ID-REG-0041] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Register validation' khi 'cardHolderName' bằng dữ liệu 'cardHolderName=101 chars (max-plus-one)'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Blank Identity DB; Billing spy; valid P0 request except the named field |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Cấu hình Billing stub thành công/từ chối/lỗi đúng case; ghi số lần gọi và dữ liệu được forward. 3) Thực hiện chính xác: POST /api/auth/register; no bearer; JSON uses R-OK/P0 from 01a with the single TestData field mutation. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: cardHolderName=101 chars (max-plus-one)]. |
| 7 | **Dữ liệu để kiểm thử** | Payload nền: {"username":"qa_reg_ID_REG_0041","fullName":"QA Registration ID_REG_0041","email":"qa.reg.ID_REG_0041@example.com","password":"QaPass#2026!","confirmPassword":"QaPass#2026!","phone":"+1-555-0100","planType":"MONTHLY","cardHolderName":"QA TEST","cardNumber":"4242424242424242","expiryDate":"12/40","cvv":"123"}; chỉ thay đổi dữ liệu này: cardHolderName=101 chars (max-plus-one). Concrete value for cardHolderName = repeat("A", 101). Thẻ là dữ liệu test. POST /api/auth/register; no bearer; JSON uses R-OK/P0 from 01a with the single TestData field mutation |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 400. Do lỗi chặn trước Billing: xác nhận không có User/Subscription/refresh-token và Billing call count=0. Trong mọi nhánh, response không chứa PasswordHash/password/PAN/CVV. Xác nhận Billing call count/outcome phù hợp với nhánh Expected; chỉ tạo subscription/token sau đăng ký thành công; không log hoặc trả credential/card data. Expected theo source/acceptance: Billing 400; no subscription [Đối chiếu cho biến thể: cardHolderName=101 chars (max-plus-one)] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: RegisterRequest; AuthController.Register; AuthService.RegisterAsync. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 42. ID-REG-0042 — Kiểm tra ràng buộc đăng ký — cardNumber=omit (missing) [ID-REG-0042]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 42 |
| 2 | **ID/Mã kiểm thử** | ID-REG-0042 |
| 3 | **Tên kiểm thử** | Kiểm tra ràng buộc đăng ký — cardNumber=omit (missing) [ID-REG-0042] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Register validation' khi 'cardNumber' bằng dữ liệu 'cardNumber=omit (missing)'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Blank Identity DB; Billing spy; valid P0 request except the named field |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Cấu hình Billing stub thành công/từ chối/lỗi đúng case; ghi số lần gọi và dữ liệu được forward. 3) Thực hiện chính xác: POST /api/auth/register; no bearer; JSON uses R-OK/P0 from 01a with the single TestData field mutation. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: cardNumber=omit (missing)]. |
| 7 | **Dữ liệu để kiểm thử** | Payload nền: {"username":"qa_reg_ID_REG_0042","fullName":"QA Registration ID_REG_0042","email":"qa.reg.ID_REG_0042@example.com","password":"QaPass#2026!","confirmPassword":"QaPass#2026!","phone":"+1-555-0100","planType":"MONTHLY","cardHolderName":"QA TEST","cardNumber":"4242424242424242","expiryDate":"12/40","cvv":"123"}; chỉ thay đổi dữ liệu này: cardNumber=omit (missing). Concrete value for cardNumber = [remove the JSON property]. Thẻ là dữ liệu test. POST /api/auth/register; no bearer; JSON uses R-OK/P0 from 01a with the single TestData field mutation |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 400. Do lỗi chặn trước Billing: xác nhận không có User/Subscription/refresh-token và Billing call count=0. Trong mọi nhánh, response không chứa PasswordHash/password/PAN/CVV. Xác nhận Billing call count/outcome phù hợp với nhánh Expected; chỉ tạo subscription/token sau đăng ký thành công; không log hoặc trả credential/card data. Expected theo source/acceptance: 400 Required [Đối chiếu cho biến thể: cardNumber=omit (missing)] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: RegisterRequest; AuthController.Register; AuthService.RegisterAsync. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 43. ID-REG-0043 — Kiểm tra ràng buộc đăng ký — cardNumber=11 digits (below-minimum) [ID-REG-0043]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 43 |
| 2 | **ID/Mã kiểm thử** | ID-REG-0043 |
| 3 | **Tên kiểm thử** | Kiểm tra ràng buộc đăng ký — cardNumber=11 digits (below-minimum) [ID-REG-0043] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Register validation' khi 'cardNumber' bằng dữ liệu 'cardNumber=11 digits (below-minimum)'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Blank Identity DB; Billing spy; valid P0 request except the named field |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Cấu hình Billing stub thành công/từ chối/lỗi đúng case; ghi số lần gọi và dữ liệu được forward. 3) Thực hiện chính xác: POST /api/auth/register; no bearer; JSON uses R-OK/P0 from 01a with the single TestData field mutation. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: cardNumber=11 digits (below-minimum)]. |
| 7 | **Dữ liệu để kiểm thử** | Payload nền: {"username":"qa_reg_ID_REG_0043","fullName":"QA Registration ID_REG_0043","email":"qa.reg.ID_REG_0043@example.com","password":"QaPass#2026!","confirmPassword":"QaPass#2026!","phone":"+1-555-0100","planType":"MONTHLY","cardHolderName":"QA TEST","cardNumber":"4242424242424242","expiryDate":"12/40","cvv":"123"}; chỉ thay đổi dữ liệu này: cardNumber=11 digits (below-minimum). Concrete value for cardNumber = "42424242424". Thẻ là dữ liệu test. POST /api/auth/register; no bearer; JSON uses R-OK/P0 from 01a with the single TestData field mutation |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 400. Do lỗi chặn trước Billing: xác nhận không có User/Subscription/refresh-token và Billing call count=0. Trong mọi nhánh, response không chứa PasswordHash/password/PAN/CVV. Xác nhận Billing call count/outcome phù hợp với nhánh Expected; chỉ tạo subscription/token sau đăng ký thành công; không log hoặc trả credential/card data. Expected theo source/acceptance: Billing 400 [Đối chiếu cho biến thể: cardNumber=11 digits (below-minimum)] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: RegisterRequest; AuthController.Register; AuthService.RegisterAsync. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 44. ID-REG-0044 — Kiểm tra ràng buộc đăng ký — cardNumber=12 digits (minimum) [ID-REG-0044]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 44 |
| 2 | **ID/Mã kiểm thử** | ID-REG-0044 |
| 3 | **Tên kiểm thử** | Kiểm tra ràng buộc đăng ký — cardNumber=12 digits (minimum) [ID-REG-0044] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Register validation' khi 'cardNumber' bằng dữ liệu 'cardNumber=12 digits (minimum)'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Blank Identity DB; Billing spy; valid P0 request except the named field |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Cấu hình Billing stub thành công/từ chối/lỗi đúng case; ghi số lần gọi và dữ liệu được forward. 3) Thực hiện chính xác: POST /api/auth/register; no bearer; JSON uses R-OK/P0 from 01a with the single TestData field mutation. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: cardNumber=12 digits (minimum)]. |
| 7 | **Dữ liệu để kiểm thử** | Payload nền: {"username":"qa_reg_ID_REG_0044","fullName":"QA Registration ID_REG_0044","email":"qa.reg.ID_REG_0044@example.com","password":"QaPass#2026!","confirmPassword":"QaPass#2026!","phone":"+1-555-0100","planType":"MONTHLY","cardHolderName":"QA TEST","cardNumber":"4242424242424242","expiryDate":"12/40","cvv":"123"}; chỉ thay đổi dữ liệu này: cardNumber=12 digits (minimum). Concrete value for cardNumber = "424242424242". Thẻ là dữ liệu test. POST /api/auth/register; no bearer; JSON uses R-OK/P0 from 01a with the single TestData field mutation |
| 8 | **Kết quả mong đợi** | Xác nhận phản hồi HTTP và trạng thái giao dịch khớp chính xác hợp đồng nguồn. Ở nhánh chấp nhận đăng ký (201): xác nhận đúng một User role MEMBER, một Subscription và refresh-token ở trạng thái dự kiến; đối chiếu dữ liệu Billing đã nhận. Ở nhánh từ chối trước Billing: xác nhận không có User/Subscription/refresh-token và Billing call count=0. Ở nhánh lỗi từ/sau Billing: đối chiếu số call/outcome và xác nhận transaction/rollback đúng Expected. Trong mọi nhánh, response không chứa PasswordHash/password/PAN/CVV. Xác nhận Billing call count/outcome phù hợp với nhánh Expected; chỉ tạo subscription/token sau đăng ký thành công; không log hoặc trả credential/card data. Expected theo source/acceptance: accepted if provider accepts [Đối chiếu cho biến thể: cardNumber=12 digits (minimum)] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: RegisterRequest; AuthController.Register; AuthService.RegisterAsync. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 45. ID-REG-0045 — Kiểm tra ràng buộc đăng ký — cardNumber=19 digits (maximum) [ID-REG-0045]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 45 |
| 2 | **ID/Mã kiểm thử** | ID-REG-0045 |
| 3 | **Tên kiểm thử** | Kiểm tra ràng buộc đăng ký — cardNumber=19 digits (maximum) [ID-REG-0045] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Register validation' khi 'cardNumber' bằng dữ liệu 'cardNumber=19 digits (maximum)'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Blank Identity DB; Billing spy; valid P0 request except the named field |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Cấu hình Billing stub thành công/từ chối/lỗi đúng case; ghi số lần gọi và dữ liệu được forward. 3) Thực hiện chính xác: POST /api/auth/register; no bearer; JSON uses R-OK/P0 from 01a with the single TestData field mutation. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: cardNumber=19 digits (maximum)]. |
| 7 | **Dữ liệu để kiểm thử** | Payload nền: {"username":"qa_reg_ID_REG_0045","fullName":"QA Registration ID_REG_0045","email":"qa.reg.ID_REG_0045@example.com","password":"QaPass#2026!","confirmPassword":"QaPass#2026!","phone":"+1-555-0100","planType":"MONTHLY","cardHolderName":"QA TEST","cardNumber":"4242424242424242","expiryDate":"12/40","cvv":"123"}; chỉ thay đổi dữ liệu này: cardNumber=19 digits (maximum). Concrete value for cardNumber = "4242424242424242424". Thẻ là dữ liệu test. POST /api/auth/register; no bearer; JSON uses R-OK/P0 from 01a with the single TestData field mutation |
| 8 | **Kết quả mong đợi** | Xác nhận phản hồi HTTP và trạng thái giao dịch khớp chính xác hợp đồng nguồn. Ở nhánh chấp nhận đăng ký (201): xác nhận đúng một User role MEMBER, một Subscription và refresh-token ở trạng thái dự kiến; đối chiếu dữ liệu Billing đã nhận. Ở nhánh từ chối trước Billing: xác nhận không có User/Subscription/refresh-token và Billing call count=0. Ở nhánh lỗi từ/sau Billing: đối chiếu số call/outcome và xác nhận transaction/rollback đúng Expected. Trong mọi nhánh, response không chứa PasswordHash/password/PAN/CVV. Xác nhận Billing call count/outcome phù hợp với nhánh Expected; chỉ tạo subscription/token sau đăng ký thành công; không log hoặc trả credential/card data. Expected theo source/acceptance: accepted; only last4 stored [Đối chiếu cho biến thể: cardNumber=19 digits (maximum)] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: RegisterRequest; AuthController.Register; AuthService.RegisterAsync. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 46. ID-REG-0046 — Kiểm tra ràng buộc đăng ký — cardNumber=20 digits (above-maximum) [ID-REG-0046]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 46 |
| 2 | **ID/Mã kiểm thử** | ID-REG-0046 |
| 3 | **Tên kiểm thử** | Kiểm tra ràng buộc đăng ký — cardNumber=20 digits (above-maximum) [ID-REG-0046] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Register validation' khi 'cardNumber' bằng dữ liệu 'cardNumber=20 digits (above-maximum)'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Blank Identity DB; Billing spy; valid P0 request except the named field |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Cấu hình Billing stub thành công/từ chối/lỗi đúng case; ghi số lần gọi và dữ liệu được forward. 3) Thực hiện chính xác: POST /api/auth/register; no bearer; JSON uses R-OK/P0 from 01a with the single TestData field mutation. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: cardNumber=20 digits (above-maximum)]. |
| 7 | **Dữ liệu để kiểm thử** | Payload nền: {"username":"qa_reg_ID_REG_0046","fullName":"QA Registration ID_REG_0046","email":"qa.reg.ID_REG_0046@example.com","password":"QaPass#2026!","confirmPassword":"QaPass#2026!","phone":"+1-555-0100","planType":"MONTHLY","cardHolderName":"QA TEST","cardNumber":"4242424242424242","expiryDate":"12/40","cvv":"123"}; chỉ thay đổi dữ liệu này: cardNumber=20 digits (above-maximum). Concrete value for cardNumber = "42424242424242424242". Thẻ là dữ liệu test. POST /api/auth/register; no bearer; JSON uses R-OK/P0 from 01a with the single TestData field mutation |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 400. Do lỗi chặn trước Billing: xác nhận không có User/Subscription/refresh-token và Billing call count=0. Trong mọi nhánh, response không chứa PasswordHash/password/PAN/CVV. Xác nhận Billing call count/outcome phù hợp với nhánh Expected; chỉ tạo subscription/token sau đăng ký thành công; không log hoặc trả credential/card data. Expected theo source/acceptance: Billing 400 [Đối chiếu cho biến thể: cardNumber=20 digits (above-maximum)] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: RegisterRequest; AuthController.Register; AuthService.RegisterAsync. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 47. ID-REG-0047 — Kiểm tra ràng buộc đăng ký — cardNumber=contains x (nondigit) [ID-REG-0047]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 47 |
| 2 | **ID/Mã kiểm thử** | ID-REG-0047 |
| 3 | **Tên kiểm thử** | Kiểm tra ràng buộc đăng ký — cardNumber=contains x (nondigit) [ID-REG-0047] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Register validation' khi 'cardNumber' bằng dữ liệu 'cardNumber=contains x (nondigit)'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Blank Identity DB; Billing spy; valid P0 request except the named field |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Cấu hình Billing stub thành công/từ chối/lỗi đúng case; ghi số lần gọi và dữ liệu được forward. 3) Thực hiện chính xác: POST /api/auth/register; no bearer; JSON uses R-OK/P0 from 01a with the single TestData field mutation. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: cardNumber=contains x (nondigit)]. |
| 7 | **Dữ liệu để kiểm thử** | Payload nền: {"username":"qa_reg_ID_REG_0047","fullName":"QA Registration ID_REG_0047","email":"qa.reg.ID_REG_0047@example.com","password":"QaPass#2026!","confirmPassword":"QaPass#2026!","phone":"+1-555-0100","planType":"MONTHLY","cardHolderName":"QA TEST","cardNumber":"4242424242424242","expiryDate":"12/40","cvv":"123"}; chỉ thay đổi dữ liệu này: cardNumber=contains x (nondigit). Concrete value for cardNumber = "42424242424x". Thẻ là dữ liệu test. POST /api/auth/register; no bearer; JSON uses R-OK/P0 from 01a with the single TestData field mutation |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 400. Do lỗi chặn trước Billing: xác nhận không có User/Subscription/refresh-token và Billing call count=0. Trong mọi nhánh, response không chứa PasswordHash/password/PAN/CVV. Xác nhận Billing call count/outcome phù hợp với nhánh Expected; chỉ tạo subscription/token sau đăng ký thành công; không log hoặc trả credential/card data. Expected theo source/acceptance: Billing 400 [Đối chiếu cho biến thể: cardNumber=contains x (nondigit)] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: RegisterRequest; AuthController.Register; AuthService.RegisterAsync. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 48. ID-REG-0048 — Kiểm tra ràng buộc đăng ký — cardNumber=spaces and hyphens (separators) [ID-REG-0048]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 48 |
| 2 | **ID/Mã kiểm thử** | ID-REG-0048 |
| 3 | **Tên kiểm thử** | Kiểm tra ràng buộc đăng ký — cardNumber=spaces and hyphens (separators) [ID-REG-0048] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Register validation' khi 'cardNumber' bằng dữ liệu 'cardNumber=spaces and hyphens (separators)'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Blank Identity DB; Billing spy; valid P0 request except the named field |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Cấu hình Billing stub thành công/từ chối/lỗi đúng case; ghi số lần gọi và dữ liệu được forward. 3) Thực hiện chính xác: POST /api/auth/register; no bearer; JSON uses R-OK/P0 from 01a with the single TestData field mutation. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: cardNumber=spaces and hyphens (separators)]. |
| 7 | **Dữ liệu để kiểm thử** | Payload nền: {"username":"qa_reg_ID_REG_0048","fullName":"QA Registration ID_REG_0048","email":"qa.reg.ID_REG_0048@example.com","password":"QaPass#2026!","confirmPassword":"QaPass#2026!","phone":"+1-555-0100","planType":"MONTHLY","cardHolderName":"QA TEST","cardNumber":"4242424242424242","expiryDate":"12/40","cvv":"123"}; chỉ thay đổi dữ liệu này: cardNumber=spaces and hyphens (separators). Concrete value for cardNumber = use exact literal/length represented by 'spaces and hyphens (separators)'. Thẻ là dữ liệu test. POST /api/auth/register; no bearer; JSON uses R-OK/P0 from 01a with the single TestData field mutation |
| 8 | **Kết quả mong đợi** | Xác nhận phản hồi HTTP và trạng thái giao dịch khớp chính xác hợp đồng nguồn. Ở nhánh chấp nhận đăng ký (201): xác nhận đúng một User role MEMBER, một Subscription và refresh-token ở trạng thái dự kiến; đối chiếu dữ liệu Billing đã nhận. Ở nhánh từ chối trước Billing: xác nhận không có User/Subscription/refresh-token và Billing call count=0. Ở nhánh lỗi từ/sau Billing: đối chiếu số call/outcome và xác nhận transaction/rollback đúng Expected. Trong mọi nhánh, response không chứa PasswordHash/password/PAN/CVV. Xác nhận Billing call count/outcome phù hợp với nhánh Expected; chỉ tạo subscription/token sau đăng ký thành công; không log hoặc trả credential/card data. Expected theo source/acceptance: accepted if 12–19 ASCII digits [Đối chiếu cho biến thể: cardNumber=spaces and hyphens (separators)] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: RegisterRequest; AuthController.Register; AuthService.RegisterAsync. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 49. ID-REG-0049 — Kiểm tra ràng buộc đăng ký — expiryDate=omit (missing) [ID-REG-0049]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 49 |
| 2 | **ID/Mã kiểm thử** | ID-REG-0049 |
| 3 | **Tên kiểm thử** | Kiểm tra ràng buộc đăng ký — expiryDate=omit (missing) [ID-REG-0049] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Register validation' khi 'expiryDate' bằng dữ liệu 'expiryDate=omit (missing)'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Blank Identity DB; Billing spy; valid P0 request except the named field |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Cấu hình Billing stub thành công/từ chối/lỗi đúng case; ghi số lần gọi và dữ liệu được forward. 3) Thực hiện chính xác: POST /api/auth/register; no bearer; JSON uses R-OK/P0 from 01a with the single TestData field mutation. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: expiryDate=omit (missing)]. |
| 7 | **Dữ liệu để kiểm thử** | Payload nền: {"username":"qa_reg_ID_REG_0049","fullName":"QA Registration ID_REG_0049","email":"qa.reg.ID_REG_0049@example.com","password":"QaPass#2026!","confirmPassword":"QaPass#2026!","phone":"+1-555-0100","planType":"MONTHLY","cardHolderName":"QA TEST","cardNumber":"4242424242424242","expiryDate":"12/40","cvv":"123"}; chỉ thay đổi dữ liệu này: expiryDate=omit (missing). Concrete value for expiryDate = [remove the JSON property]. Thẻ là dữ liệu test. POST /api/auth/register; no bearer; JSON uses R-OK/P0 from 01a with the single TestData field mutation |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 400. Do lỗi chặn trước Billing: xác nhận không có User/Subscription/refresh-token và Billing call count=0. Trong mọi nhánh, response không chứa PasswordHash/password/PAN/CVV. Xác nhận Billing call count/outcome phù hợp với nhánh Expected; chỉ tạo subscription/token sau đăng ký thành công; không log hoặc trả credential/card data. Expected theo source/acceptance: 400 Required [Đối chiếu cho biến thể: expiryDate=omit (missing)] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: RegisterRequest; AuthController.Register; AuthService.RegisterAsync. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 50. ID-REG-0050 — Kiểm tra ràng buộc đăng ký — expiryDate=13/40 (malformed) [ID-REG-0050]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 50 |
| 2 | **ID/Mã kiểm thử** | ID-REG-0050 |
| 3 | **Tên kiểm thử** | Kiểm tra ràng buộc đăng ký — expiryDate=13/40 (malformed) [ID-REG-0050] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Register validation' khi 'expiryDate' bằng dữ liệu 'expiryDate=13/40 (malformed)'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Blank Identity DB; Billing spy; valid P0 request except the named field |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Cấu hình Billing stub thành công/từ chối/lỗi đúng case; ghi số lần gọi và dữ liệu được forward. 3) Thực hiện chính xác: POST /api/auth/register; no bearer; JSON uses R-OK/P0 from 01a with the single TestData field mutation. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: expiryDate=13/40 (malformed)]. |
| 7 | **Dữ liệu để kiểm thử** | Payload nền: {"username":"qa_reg_ID_REG_0050","fullName":"QA Registration ID_REG_0050","email":"qa.reg.ID_REG_0050@example.com","password":"QaPass#2026!","confirmPassword":"QaPass#2026!","phone":"+1-555-0100","planType":"MONTHLY","cardHolderName":"QA TEST","cardNumber":"4242424242424242","expiryDate":"12/40","cvv":"123"}; chỉ thay đổi dữ liệu này: expiryDate=13/40 (malformed). Concrete value for expiryDate = raw invalid JSON bytes: {"title":. Thẻ là dữ liệu test. POST /api/auth/register; no bearer; JSON uses R-OK/P0 from 01a with the single TestData field mutation |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 400. Do lỗi chặn trước Billing: xác nhận không có User/Subscription/refresh-token và Billing call count=0. Trong mọi nhánh, response không chứa PasswordHash/password/PAN/CVV. Xác nhận Billing call count/outcome phù hợp với nhánh Expected; chỉ tạo subscription/token sau đăng ký thành công; không log hoặc trả credential/card data. Expected theo source/acceptance: Billing 400 [Đối chiếu cho biến thể: expiryDate=13/40 (malformed)] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: RegisterRequest; AuthController.Register; AuthService.RegisterAsync. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 51. ID-REG-0051 — Kiểm tra ràng buộc đăng ký — expiryDate=12/20 (expired) [ID-REG-0051]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 51 |
| 2 | **ID/Mã kiểm thử** | ID-REG-0051 |
| 3 | **Tên kiểm thử** | Kiểm tra ràng buộc đăng ký — expiryDate=12/20 (expired) [ID-REG-0051] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Register validation' khi 'expiryDate' bằng dữ liệu 'expiryDate=12/20 (expired)'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Blank Identity DB; Billing spy; valid P0 request except the named field |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Cấu hình Billing stub thành công/từ chối/lỗi đúng case; ghi số lần gọi và dữ liệu được forward. 3) Thực hiện chính xác: POST /api/auth/register; no bearer; JSON uses R-OK/P0 from 01a with the single TestData field mutation. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: expiryDate=12/20 (expired)]. |
| 7 | **Dữ liệu để kiểm thử** | Payload nền: {"username":"qa_reg_ID_REG_0051","fullName":"QA Registration ID_REG_0051","email":"qa.reg.ID_REG_0051@example.com","password":"QaPass#2026!","confirmPassword":"QaPass#2026!","phone":"+1-555-0100","planType":"MONTHLY","cardHolderName":"QA TEST","cardNumber":"4242424242424242","expiryDate":"12/40","cvv":"123"}; chỉ thay đổi dữ liệu này: expiryDate=12/20 (expired). Concrete value for expiryDate = "12/20". Thẻ là dữ liệu test. POST /api/auth/register; no bearer; JSON uses R-OK/P0 from 01a with the single TestData field mutation |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 400. Do lỗi chặn trước Billing: xác nhận không có User/Subscription/refresh-token và Billing call count=0. Trong mọi nhánh, response không chứa PasswordHash/password/PAN/CVV. Xác nhận Billing call count/outcome phù hợp với nhánh Expected; chỉ tạo subscription/token sau đăng ký thành công; không log hoặc trả credential/card data. Expected theo source/acceptance: Billing 400 [Đối chiếu cho biến thể: expiryDate=12/20 (expired)] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: RegisterRequest; AuthController.Register; AuthService.RegisterAsync. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 52. ID-REG-0052 — Kiểm tra ràng buộc đăng ký — expiryDate=current MM/yy (current-month) [ID-REG-0052]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 52 |
| 2 | **ID/Mã kiểm thử** | ID-REG-0052 |
| 3 | **Tên kiểm thử** | Kiểm tra ràng buộc đăng ký — expiryDate=current MM/yy (current-month) [ID-REG-0052] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Register validation' khi 'expiryDate' bằng dữ liệu 'expiryDate=current MM/yy (current-month)'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Blank Identity DB; Billing spy; valid P0 request except the named field |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Cấu hình Billing stub thành công/từ chối/lỗi đúng case; ghi số lần gọi và dữ liệu được forward. 3) Thực hiện chính xác: POST /api/auth/register; no bearer; JSON uses R-OK/P0 from 01a with the single TestData field mutation. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: expiryDate=current MM/yy (current-month)]. |
| 7 | **Dữ liệu để kiểm thử** | Payload nền: {"username":"qa_reg_ID_REG_0052","fullName":"QA Registration ID_REG_0052","email":"qa.reg.ID_REG_0052@example.com","password":"QaPass#2026!","confirmPassword":"QaPass#2026!","phone":"+1-555-0100","planType":"MONTHLY","cardHolderName":"QA TEST","cardNumber":"4242424242424242","expiryDate":"12/40","cvv":"123"}; chỉ thay đổi dữ liệu này: expiryDate=current MM/yy (current-month). Concrete value for expiryDate = MM/yy calculated from frozen test clock. Thẻ là dữ liệu test. POST /api/auth/register; no bearer; JSON uses R-OK/P0 from 01a with the single TestData field mutation |
| 8 | **Kết quả mong đợi** | Xác nhận phản hồi HTTP và trạng thái giao dịch khớp chính xác hợp đồng nguồn. Ở nhánh chấp nhận đăng ký (201): xác nhận đúng một User role MEMBER, một Subscription và refresh-token ở trạng thái dự kiến; đối chiếu dữ liệu Billing đã nhận. Ở nhánh từ chối trước Billing: xác nhận không có User/Subscription/refresh-token và Billing call count=0. Ở nhánh lỗi từ/sau Billing: đối chiếu số call/outcome và xác nhận transaction/rollback đúng Expected. Trong mọi nhánh, response không chứa PasswordHash/password/PAN/CVV. Xác nhận Billing call count/outcome phù hợp với nhánh Expected; chỉ tạo subscription/token sau đăng ký thành công; không log hoặc trả credential/card data. Expected theo source/acceptance: accepted by current comparison; confirm policy [Đối chiếu cho biến thể: expiryDate=current MM/yy (current-month)] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: RegisterRequest; AuthController.Register; AuthService.RegisterAsync. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 53. ID-REG-0053 — Kiểm tra ràng buộc đăng ký — expiryDate=12/40 (future) [ID-REG-0053]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 53 |
| 2 | **ID/Mã kiểm thử** | ID-REG-0053 |
| 3 | **Tên kiểm thử** | Kiểm tra ràng buộc đăng ký — expiryDate=12/40 (future) [ID-REG-0053] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Register validation' khi 'expiryDate' bằng dữ liệu 'expiryDate=12/40 (future)'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Blank Identity DB; Billing spy; valid P0 request except the named field |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Cấu hình Billing stub thành công/từ chối/lỗi đúng case; ghi số lần gọi và dữ liệu được forward. 3) Thực hiện chính xác: POST /api/auth/register; no bearer; JSON uses R-OK/P0 from 01a with the single TestData field mutation. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: expiryDate=12/40 (future)]. |
| 7 | **Dữ liệu để kiểm thử** | Payload nền: {"username":"qa_reg_ID_REG_0053","fullName":"QA Registration ID_REG_0053","email":"qa.reg.ID_REG_0053@example.com","password":"QaPass#2026!","confirmPassword":"QaPass#2026!","phone":"+1-555-0100","planType":"MONTHLY","cardHolderName":"QA TEST","cardNumber":"4242424242424242","expiryDate":"12/40","cvv":"123"}; chỉ thay đổi dữ liệu này: expiryDate=12/40 (future). Concrete value for expiryDate = use exact literal/length represented by '12/40 (future)'. Thẻ là dữ liệu test. POST /api/auth/register; no bearer; JSON uses R-OK/P0 from 01a with the single TestData field mutation |
| 8 | **Kết quả mong đợi** | Xác nhận phản hồi HTTP và trạng thái giao dịch khớp chính xác hợp đồng nguồn. Ở nhánh chấp nhận đăng ký (201): xác nhận đúng một User role MEMBER, một Subscription và refresh-token ở trạng thái dự kiến; đối chiếu dữ liệu Billing đã nhận. Ở nhánh từ chối trước Billing: xác nhận không có User/Subscription/refresh-token và Billing call count=0. Ở nhánh lỗi từ/sau Billing: đối chiếu số call/outcome và xác nhận transaction/rollback đúng Expected. Trong mọi nhánh, response không chứa PasswordHash/password/PAN/CVV. Xác nhận Billing call count/outcome phù hợp với nhánh Expected; chỉ tạo subscription/token sau đăng ký thành công; không log hoặc trả credential/card data. Expected theo source/acceptance: accepted [Đối chiếu cho biến thể: expiryDate=12/40 (future)] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: RegisterRequest; AuthController.Register; AuthService.RegisterAsync. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 54. ID-REG-0054 — Kiểm tra ràng buộc đăng ký — cvv=omit (missing) [ID-REG-0054]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 54 |
| 2 | **ID/Mã kiểm thử** | ID-REG-0054 |
| 3 | **Tên kiểm thử** | Kiểm tra ràng buộc đăng ký — cvv=omit (missing) [ID-REG-0054] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Register validation' khi 'cvv' bằng dữ liệu 'cvv=omit (missing)'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Blank Identity DB; Billing spy; valid P0 request except the named field |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Cấu hình Billing stub thành công/từ chối/lỗi đúng case; ghi số lần gọi và dữ liệu được forward. 3) Thực hiện chính xác: POST /api/auth/register; no bearer; JSON uses R-OK/P0 from 01a with the single TestData field mutation. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: cvv=omit (missing)]. |
| 7 | **Dữ liệu để kiểm thử** | Payload nền: {"username":"qa_reg_ID_REG_0054","fullName":"QA Registration ID_REG_0054","email":"qa.reg.ID_REG_0054@example.com","password":"QaPass#2026!","confirmPassword":"QaPass#2026!","phone":"+1-555-0100","planType":"MONTHLY","cardHolderName":"QA TEST","cardNumber":"4242424242424242","expiryDate":"12/40","cvv":"123"}; chỉ thay đổi dữ liệu này: cvv=omit (missing). Concrete value for cvv = [remove the JSON property]. Thẻ là dữ liệu test. POST /api/auth/register; no bearer; JSON uses R-OK/P0 from 01a with the single TestData field mutation |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 400. Do lỗi chặn trước Billing: xác nhận không có User/Subscription/refresh-token và Billing call count=0. Trong mọi nhánh, response không chứa PasswordHash/password/PAN/CVV. Xác nhận Billing call count/outcome phù hợp với nhánh Expected; chỉ tạo subscription/token sau đăng ký thành công; không log hoặc trả credential/card data. Expected theo source/acceptance: 400 Required [Đối chiếu cho biến thể: cvv=omit (missing)] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: RegisterRequest; AuthController.Register; AuthService.RegisterAsync. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 55. ID-REG-0055 — Kiểm tra ràng buộc đăng ký — cvv=2 digits (below-minimum) [ID-REG-0055]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 55 |
| 2 | **ID/Mã kiểm thử** | ID-REG-0055 |
| 3 | **Tên kiểm thử** | Kiểm tra ràng buộc đăng ký — cvv=2 digits (below-minimum) [ID-REG-0055] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Register validation' khi 'cvv' bằng dữ liệu 'cvv=2 digits (below-minimum)'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Blank Identity DB; Billing spy; valid P0 request except the named field |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Cấu hình Billing stub thành công/từ chối/lỗi đúng case; ghi số lần gọi và dữ liệu được forward. 3) Thực hiện chính xác: POST /api/auth/register; no bearer; JSON uses R-OK/P0 from 01a with the single TestData field mutation. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: cvv=2 digits (below-minimum)]. |
| 7 | **Dữ liệu để kiểm thử** | Payload nền: {"username":"qa_reg_ID_REG_0055","fullName":"QA Registration ID_REG_0055","email":"qa.reg.ID_REG_0055@example.com","password":"QaPass#2026!","confirmPassword":"QaPass#2026!","phone":"+1-555-0100","planType":"MONTHLY","cardHolderName":"QA TEST","cardNumber":"4242424242424242","expiryDate":"12/40","cvv":"123"}; chỉ thay đổi dữ liệu này: cvv=2 digits (below-minimum). Concrete value for cvv = "12". Thẻ là dữ liệu test. POST /api/auth/register; no bearer; JSON uses R-OK/P0 from 01a with the single TestData field mutation |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 400. Do lỗi chặn trước Billing: xác nhận không có User/Subscription/refresh-token và Billing call count=0. Trong mọi nhánh, response không chứa PasswordHash/password/PAN/CVV. Xác nhận Billing call count/outcome phù hợp với nhánh Expected; chỉ tạo subscription/token sau đăng ký thành công; không log hoặc trả credential/card data. Expected theo source/acceptance: Billing 400 [Đối chiếu cho biến thể: cvv=2 digits (below-minimum)] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: RegisterRequest; AuthController.Register; AuthService.RegisterAsync. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 56. ID-REG-0056 — Kiểm tra ràng buộc đăng ký — cvv=123 (three-digits) [ID-REG-0056]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 56 |
| 2 | **ID/Mã kiểm thử** | ID-REG-0056 |
| 3 | **Tên kiểm thử** | Kiểm tra ràng buộc đăng ký — cvv=123 (three-digits) [ID-REG-0056] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Register validation' khi 'cvv' bằng dữ liệu 'cvv=123 (three-digits)'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Blank Identity DB; Billing spy; valid P0 request except the named field |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Cấu hình Billing stub thành công/từ chối/lỗi đúng case; ghi số lần gọi và dữ liệu được forward. 3) Thực hiện chính xác: POST /api/auth/register; no bearer; JSON uses R-OK/P0 from 01a with the single TestData field mutation. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: cvv=123 (three-digits)]. |
| 7 | **Dữ liệu để kiểm thử** | Payload nền: {"username":"qa_reg_ID_REG_0056","fullName":"QA Registration ID_REG_0056","email":"qa.reg.ID_REG_0056@example.com","password":"QaPass#2026!","confirmPassword":"QaPass#2026!","phone":"+1-555-0100","planType":"MONTHLY","cardHolderName":"QA TEST","cardNumber":"4242424242424242","expiryDate":"12/40","cvv":"123"}; chỉ thay đổi dữ liệu này: cvv=123 (three-digits). Concrete value for cvv = use exact literal/length represented by '123 (three-digits)'. Thẻ là dữ liệu test. POST /api/auth/register; no bearer; JSON uses R-OK/P0 from 01a with the single TestData field mutation |
| 8 | **Kết quả mong đợi** | Xác nhận phản hồi HTTP và trạng thái giao dịch khớp chính xác hợp đồng nguồn. Ở nhánh chấp nhận đăng ký (201): xác nhận đúng một User role MEMBER, một Subscription và refresh-token ở trạng thái dự kiến; đối chiếu dữ liệu Billing đã nhận. Ở nhánh từ chối trước Billing: xác nhận không có User/Subscription/refresh-token và Billing call count=0. Ở nhánh lỗi từ/sau Billing: đối chiếu số call/outcome và xác nhận transaction/rollback đúng Expected. Trong mọi nhánh, response không chứa PasswordHash/password/PAN/CVV. Xác nhận Billing call count/outcome phù hợp với nhánh Expected; chỉ tạo subscription/token sau đăng ký thành công; không log hoặc trả credential/card data. Expected theo source/acceptance: accepted; never stored [Đối chiếu cho biến thể: cvv=123 (three-digits)] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: RegisterRequest; AuthController.Register; AuthService.RegisterAsync. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 57. ID-REG-0057 — Kiểm tra ràng buộc đăng ký — cvv=1234 (four-digits) [ID-REG-0057]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 57 |
| 2 | **ID/Mã kiểm thử** | ID-REG-0057 |
| 3 | **Tên kiểm thử** | Kiểm tra ràng buộc đăng ký — cvv=1234 (four-digits) [ID-REG-0057] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Register validation' khi 'cvv' bằng dữ liệu 'cvv=1234 (four-digits)'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Blank Identity DB; Billing spy; valid P0 request except the named field |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Cấu hình Billing stub thành công/từ chối/lỗi đúng case; ghi số lần gọi và dữ liệu được forward. 3) Thực hiện chính xác: POST /api/auth/register; no bearer; JSON uses R-OK/P0 from 01a with the single TestData field mutation. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: cvv=1234 (four-digits)]. |
| 7 | **Dữ liệu để kiểm thử** | Payload nền: {"username":"qa_reg_ID_REG_0057","fullName":"QA Registration ID_REG_0057","email":"qa.reg.ID_REG_0057@example.com","password":"QaPass#2026!","confirmPassword":"QaPass#2026!","phone":"+1-555-0100","planType":"MONTHLY","cardHolderName":"QA TEST","cardNumber":"4242424242424242","expiryDate":"12/40","cvv":"123"}; chỉ thay đổi dữ liệu này: cvv=1234 (four-digits). Concrete value for cvv = use exact literal/length represented by '1234 (four-digits)'. Thẻ là dữ liệu test. POST /api/auth/register; no bearer; JSON uses R-OK/P0 from 01a with the single TestData field mutation |
| 8 | **Kết quả mong đợi** | Xác nhận phản hồi HTTP và trạng thái giao dịch khớp chính xác hợp đồng nguồn. Ở nhánh chấp nhận đăng ký (201): xác nhận đúng một User role MEMBER, một Subscription và refresh-token ở trạng thái dự kiến; đối chiếu dữ liệu Billing đã nhận. Ở nhánh từ chối trước Billing: xác nhận không có User/Subscription/refresh-token và Billing call count=0. Ở nhánh lỗi từ/sau Billing: đối chiếu số call/outcome và xác nhận transaction/rollback đúng Expected. Trong mọi nhánh, response không chứa PasswordHash/password/PAN/CVV. Xác nhận Billing call count/outcome phù hợp với nhánh Expected; chỉ tạo subscription/token sau đăng ký thành công; không log hoặc trả credential/card data. Expected theo source/acceptance: accepted; never stored [Đối chiếu cho biến thể: cvv=1234 (four-digits)] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: RegisterRequest; AuthController.Register; AuthService.RegisterAsync. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 58. ID-REG-0058 — Kiểm tra ràng buộc đăng ký — cvv=5 digits (above-maximum) [ID-REG-0058]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 58 |
| 2 | **ID/Mã kiểm thử** | ID-REG-0058 |
| 3 | **Tên kiểm thử** | Kiểm tra ràng buộc đăng ký — cvv=5 digits (above-maximum) [ID-REG-0058] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Register validation' khi 'cvv' bằng dữ liệu 'cvv=5 digits (above-maximum)'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Blank Identity DB; Billing spy; valid P0 request except the named field |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Cấu hình Billing stub thành công/từ chối/lỗi đúng case; ghi số lần gọi và dữ liệu được forward. 3) Thực hiện chính xác: POST /api/auth/register; no bearer; JSON uses R-OK/P0 from 01a with the single TestData field mutation. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: cvv=5 digits (above-maximum)]. |
| 7 | **Dữ liệu để kiểm thử** | Payload nền: {"username":"qa_reg_ID_REG_0058","fullName":"QA Registration ID_REG_0058","email":"qa.reg.ID_REG_0058@example.com","password":"QaPass#2026!","confirmPassword":"QaPass#2026!","phone":"+1-555-0100","planType":"MONTHLY","cardHolderName":"QA TEST","cardNumber":"4242424242424242","expiryDate":"12/40","cvv":"123"}; chỉ thay đổi dữ liệu này: cvv=5 digits (above-maximum). Concrete value for cvv = "12345". Thẻ là dữ liệu test. POST /api/auth/register; no bearer; JSON uses R-OK/P0 from 01a with the single TestData field mutation |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 400. Do lỗi chặn trước Billing: xác nhận không có User/Subscription/refresh-token và Billing call count=0. Trong mọi nhánh, response không chứa PasswordHash/password/PAN/CVV. Xác nhận Billing call count/outcome phù hợp với nhánh Expected; chỉ tạo subscription/token sau đăng ký thành công; không log hoặc trả credential/card data. Expected theo source/acceptance: Billing 400 [Đối chiếu cho biến thể: cvv=5 digits (above-maximum)] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: RegisterRequest; AuthController.Register; AuthService.RegisterAsync. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 59. ID-REG-0059 — Kiểm tra ràng buộc đăng ký — cvv=12x (nondigit) [ID-REG-0059]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 59 |
| 2 | **ID/Mã kiểm thử** | ID-REG-0059 |
| 3 | **Tên kiểm thử** | Kiểm tra ràng buộc đăng ký — cvv=12x (nondigit) [ID-REG-0059] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Register validation' khi 'cvv' bằng dữ liệu 'cvv=12x (nondigit)'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Blank Identity DB; Billing spy; valid P0 request except the named field |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Cấu hình Billing stub thành công/từ chối/lỗi đúng case; ghi số lần gọi và dữ liệu được forward. 3) Thực hiện chính xác: POST /api/auth/register; no bearer; JSON uses R-OK/P0 from 01a with the single TestData field mutation. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: cvv=12x (nondigit)]. |
| 7 | **Dữ liệu để kiểm thử** | Payload nền: {"username":"qa_reg_ID_REG_0059","fullName":"QA Registration ID_REG_0059","email":"qa.reg.ID_REG_0059@example.com","password":"QaPass#2026!","confirmPassword":"QaPass#2026!","phone":"+1-555-0100","planType":"MONTHLY","cardHolderName":"QA TEST","cardNumber":"4242424242424242","expiryDate":"12/40","cvv":"123"}; chỉ thay đổi dữ liệu này: cvv=12x (nondigit). Concrete value for cvv = "12x". Thẻ là dữ liệu test. POST /api/auth/register; no bearer; JSON uses R-OK/P0 from 01a with the single TestData field mutation |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 400. Do lỗi chặn trước Billing: xác nhận không có User/Subscription/refresh-token và Billing call count=0. Trong mọi nhánh, response không chứa PasswordHash/password/PAN/CVV. Xác nhận Billing call count/outcome phù hợp với nhánh Expected; chỉ tạo subscription/token sau đăng ký thành công; không log hoặc trả credential/card data. Expected theo source/acceptance: Billing 400 [Đối chiếu cho biến thể: cvv=12x (nondigit)] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: RegisterRequest; AuthController.Register; AuthService.RegisterAsync. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 60. ID-REG-0060 — Kiểm tra ràng buộc đăng ký — email=Unicode in local part (unicode-local) [ID-REG-0060]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 60 |
| 2 | **ID/Mã kiểm thử** | ID-REG-0060 |
| 3 | **Tên kiểm thử** | Kiểm tra ràng buộc đăng ký — email=Unicode in local part (unicode-local) [ID-REG-0060] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Register validation' khi 'email' bằng dữ liệu 'email=Unicode in local part (unicode-local)'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Blank Identity DB; Billing spy; valid P0 request except the named field |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Cấu hình Billing stub thành công/từ chối/lỗi đúng case; ghi số lần gọi và dữ liệu được forward. 3) Thực hiện chính xác: POST /api/auth/register; no bearer; JSON uses R-OK/P0 from 01a with the single TestData field mutation. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: email=Unicode in local part (unicode-local)]. |
| 7 | **Dữ liệu để kiểm thử** | Payload nền: {"username":"qa_reg_ID_REG_0060","fullName":"QA Registration ID_REG_0060","email":"qa.reg.ID_REG_0060@example.com","password":"QaPass#2026!","confirmPassword":"QaPass#2026!","phone":"+1-555-0100","planType":"MONTHLY","cardHolderName":"QA TEST","cardNumber":"4242424242424242","expiryDate":"12/40","cvv":"123"}; chỉ thay đổi dữ liệu này: email=Unicode in local part (unicode-local). Concrete value for email = use exact literal/length represented by 'Unicode in local part (unicode-local)'. Thẻ là dữ liệu test. POST /api/auth/register; no bearer; JSON uses R-OK/P0 from 01a with the single TestData field mutation |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 400. Do lỗi chặn trước Billing: xác nhận không có User/Subscription/refresh-token và Billing call count=0. Trong mọi nhánh, response không chứa PasswordHash/password/PAN/CVV. Xác nhận Billing call count/outcome phù hợp với nhánh Expected; chỉ tạo subscription/token sau đăng ký thành công; không log hoặc trả credential/card data. Expected theo source/acceptance: 400 or accepted by EmailAddress; no 500 [Đối chiếu cho biến thể: email=Unicode in local part (unicode-local)] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: RegisterRequest; AuthController.Register; AuthService.RegisterAsync. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 61. ID-REG-0061 — Đăng ký & thanh toán thành công [Unique email/username · Billing stub succeeds · blank per-test database] — planType=MONTHLY; phone=null; request scheme=HTTPS [ID-REG-0061]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 61 |
| 2 | **ID/Mã kiểm thử** | ID-REG-0061 |
| 3 | **Tên kiểm thử** | Đăng ký & thanh toán thành công [Unique email/username · Billing stub succeeds · blank per-test database] — planType=MONTHLY; phone=null; request scheme=HTTPS [ID-REG-0061] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Register success matrix' khi 'Valid checkout and cookie scheme' bằng dữ liệu 'planType=MONTHLY; phone=null; request scheme=HTTPS'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Unique email/username; Billing stub succeeds; blank per-test database |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Cấu hình Billing stub thành công/từ chối/lỗi đúng case; ghi số lần gọi và dữ liệu được forward. 3) Thực hiện chính xác: POST /api/auth/register; no bearer; JSON uses R-OK/P0 from 01a with the single TestData field mutation. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Valid checkout and cookie scheme: Unique email/username · Billing stub succeeds · blank per-test database — planType=MONTHLY; phone=null; request scheme=HTTPS]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: Unique email/username · Billing stub succeeds · blank per-test database] Payload nền: {"username":"qa_reg_ID_REG_0061","fullName":"QA Registration ID_REG_0061","email":"qa.reg.ID_REG_0061@example.com","password":"QaPass#2026!","confirmPassword":"QaPass#2026!","phone":"+1-555-0100","planType":"MONTHLY","cardHolderName":"QA TEST","cardNumber":"4242424242424242","expiryDate":"12/40","cvv":"123"}; chỉ thay đổi dữ liệu này: planType=MONTHLY; phone=null; request scheme=HTTPS. Concrete value for planType = "MONTHLY". Thẻ là dữ liệu test. POST /api/auth/register; no bearer; JSON uses R-OK/P0 from 01a with the single TestData field mutation |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 201. Khi thành công (201): xác nhận đúng một User role MEMBER, một Subscription và refresh-token ở trạng thái dự kiến; đối chiếu dữ liệu Billing đã nhận. Trong mọi nhánh, response không chứa PasswordHash/password/PAN/CVV. Xác nhận Billing call count/outcome phù hợp với nhánh Expected; chỉ tạo subscription/token sau đăng ký thành công; không log hoặc trả credential/card data. Expected theo source/acceptance: 201; role MEMBER; canonical plan=MONTHLY; amount=10.00; subscription dates from Billing; HttpOnly/Lax/path=/api/auth; Secure=true [Đối chiếu cho biến thể: Valid checkout and cookie scheme: Unique email/username · Billing stub succeeds · blank per-test database — planType=MONTHLY; phone=null; request scheme=HTTPS] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: RegisterRequest; AuthController.Register; AuthService.RegisterWithBillingAsync. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 62. ID-REG-0062 — Đăng ký & thanh toán thành công [Unique email/username · Billing stub succeeds · blank per-test database] — planType=MONTHLY; phone=null; request scheme=HTTP-testing [ID-REG-0062]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 62 |
| 2 | **ID/Mã kiểm thử** | ID-REG-0062 |
| 3 | **Tên kiểm thử** | Đăng ký & thanh toán thành công [Unique email/username · Billing stub succeeds · blank per-test database] — planType=MONTHLY; phone=null; request scheme=HTTP-testing [ID-REG-0062] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Register success matrix' khi 'Valid checkout and cookie scheme' bằng dữ liệu 'planType=MONTHLY; phone=null; request scheme=HTTP-testing'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Unique email/username; Billing stub succeeds; blank per-test database |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Cấu hình Billing stub thành công/từ chối/lỗi đúng case; ghi số lần gọi và dữ liệu được forward. 3) Thực hiện chính xác: POST /api/auth/register; no bearer; JSON uses R-OK/P0 from 01a with the single TestData field mutation. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Valid checkout and cookie scheme: Unique email/username · Billing stub succeeds · blank per-test database — planType=MONTHLY; phone=null; request scheme=HTTP-testing]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: Unique email/username · Billing stub succeeds · blank per-test database] Payload nền: {"username":"qa_reg_ID_REG_0062","fullName":"QA Registration ID_REG_0062","email":"qa.reg.ID_REG_0062@example.com","password":"QaPass#2026!","confirmPassword":"QaPass#2026!","phone":"+1-555-0100","planType":"MONTHLY","cardHolderName":"QA TEST","cardNumber":"4242424242424242","expiryDate":"12/40","cvv":"123"}; chỉ thay đổi dữ liệu này: planType=MONTHLY; phone=null; request scheme=HTTP-testing. Concrete value for planType = "MONTHLY". Thẻ là dữ liệu test. POST /api/auth/register; no bearer; JSON uses R-OK/P0 from 01a with the single TestData field mutation |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 201. Khi thành công (201): xác nhận đúng một User role MEMBER, một Subscription và refresh-token ở trạng thái dự kiến; đối chiếu dữ liệu Billing đã nhận. Trong mọi nhánh, response không chứa PasswordHash/password/PAN/CVV. Xác nhận Billing call count/outcome phù hợp với nhánh Expected; chỉ tạo subscription/token sau đăng ký thành công; không log hoặc trả credential/card data. Expected theo source/acceptance: 201; role MEMBER; canonical plan=MONTHLY; amount=10.00; subscription dates from Billing; HttpOnly/Lax/path=/api/auth; Secure=false in Testing [Đối chiếu cho biến thể: Valid checkout and cookie scheme: Unique email/username · Billing stub succeeds · blank per-test database — planType=MONTHLY; phone=null; request scheme=HTTP-testing] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: RegisterRequest; AuthController.Register; AuthService.RegisterWithBillingAsync. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 63. ID-REG-0063 — Đăng ký & thanh toán thành công [Unique email/username · Billing stub succeeds · blank per-test database] — planType=MONTHLY; phone=+1-555-0100; request scheme=HTTPS [ID-REG-0063]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 63 |
| 2 | **ID/Mã kiểm thử** | ID-REG-0063 |
| 3 | **Tên kiểm thử** | Đăng ký & thanh toán thành công [Unique email/username · Billing stub succeeds · blank per-test database] — planType=MONTHLY; phone=+1-555-0100; request scheme=HTTPS [ID-REG-0063] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Register success matrix' khi 'Valid checkout and cookie scheme' bằng dữ liệu 'planType=MONTHLY; phone=+1-555-0100; request scheme=HTTPS'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Unique email/username; Billing stub succeeds; blank per-test database |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Cấu hình Billing stub thành công/từ chối/lỗi đúng case; ghi số lần gọi và dữ liệu được forward. 3) Thực hiện chính xác: POST /api/auth/register; no bearer; JSON uses R-OK/P0 from 01a with the single TestData field mutation. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Valid checkout and cookie scheme: Unique email/username · Billing stub succeeds · blank per-test database — planType=MONTHLY; phone=+1-555-0100; request scheme=HTTPS]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: Unique email/username · Billing stub succeeds · blank per-test database] Payload nền: {"username":"qa_reg_ID_REG_0063","fullName":"QA Registration ID_REG_0063","email":"qa.reg.ID_REG_0063@example.com","password":"QaPass#2026!","confirmPassword":"QaPass#2026!","phone":"+1-555-0100","planType":"MONTHLY","cardHolderName":"QA TEST","cardNumber":"4242424242424242","expiryDate":"12/40","cvv":"123"}; chỉ thay đổi dữ liệu này: planType=MONTHLY; phone=+1-555-0100; request scheme=HTTPS. Concrete value for planType = "MONTHLY". Thẻ là dữ liệu test. POST /api/auth/register; no bearer; JSON uses R-OK/P0 from 01a with the single TestData field mutation |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 201. Khi thành công (201): xác nhận đúng một User role MEMBER, một Subscription và refresh-token ở trạng thái dự kiến; đối chiếu dữ liệu Billing đã nhận. Trong mọi nhánh, response không chứa PasswordHash/password/PAN/CVV. Xác nhận Billing call count/outcome phù hợp với nhánh Expected; chỉ tạo subscription/token sau đăng ký thành công; không log hoặc trả credential/card data. Expected theo source/acceptance: 201; role MEMBER; canonical plan=MONTHLY; amount=10.00; subscription dates from Billing; HttpOnly/Lax/path=/api/auth; Secure=true [Đối chiếu cho biến thể: Valid checkout and cookie scheme: Unique email/username · Billing stub succeeds · blank per-test database — planType=MONTHLY; phone=+1-555-0100; request scheme=HTTPS] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: RegisterRequest; AuthController.Register; AuthService.RegisterWithBillingAsync. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 64. ID-REG-0064 — Đăng ký & thanh toán thành công [Unique email/username · Billing stub succeeds · blank per-test database] — planType=MONTHLY; phone=+1-555-0100; request scheme=HTTP-testing [ID-REG-0064]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 64 |
| 2 | **ID/Mã kiểm thử** | ID-REG-0064 |
| 3 | **Tên kiểm thử** | Đăng ký & thanh toán thành công [Unique email/username · Billing stub succeeds · blank per-test database] — planType=MONTHLY; phone=+1-555-0100; request scheme=HTTP-testing [ID-REG-0064] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Register success matrix' khi 'Valid checkout and cookie scheme' bằng dữ liệu 'planType=MONTHLY; phone=+1-555-0100; request scheme=HTTP-testing'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Unique email/username; Billing stub succeeds; blank per-test database |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Cấu hình Billing stub thành công/từ chối/lỗi đúng case; ghi số lần gọi và dữ liệu được forward. 3) Thực hiện chính xác: POST /api/auth/register; no bearer; JSON uses R-OK/P0 from 01a with the single TestData field mutation. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Valid checkout and cookie scheme: Unique email/username · Billing stub succeeds · blank per-test database — planType=MONTHLY; phone=+1-555-0100; request scheme=HTTP-testing]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: Unique email/username · Billing stub succeeds · blank per-test database] Payload nền: {"username":"qa_reg_ID_REG_0064","fullName":"QA Registration ID_REG_0064","email":"qa.reg.ID_REG_0064@example.com","password":"QaPass#2026!","confirmPassword":"QaPass#2026!","phone":"+1-555-0100","planType":"MONTHLY","cardHolderName":"QA TEST","cardNumber":"4242424242424242","expiryDate":"12/40","cvv":"123"}; chỉ thay đổi dữ liệu này: planType=MONTHLY; phone=+1-555-0100; request scheme=HTTP-testing. Concrete value for planType = "MONTHLY". Thẻ là dữ liệu test. POST /api/auth/register; no bearer; JSON uses R-OK/P0 from 01a with the single TestData field mutation |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 201. Khi thành công (201): xác nhận đúng một User role MEMBER, một Subscription và refresh-token ở trạng thái dự kiến; đối chiếu dữ liệu Billing đã nhận. Trong mọi nhánh, response không chứa PasswordHash/password/PAN/CVV. Xác nhận Billing call count/outcome phù hợp với nhánh Expected; chỉ tạo subscription/token sau đăng ký thành công; không log hoặc trả credential/card data. Expected theo source/acceptance: 201; role MEMBER; canonical plan=MONTHLY; amount=10.00; subscription dates from Billing; HttpOnly/Lax/path=/api/auth; Secure=false in Testing [Đối chiếu cho biến thể: Valid checkout and cookie scheme: Unique email/username · Billing stub succeeds · blank per-test database — planType=MONTHLY; phone=+1-555-0100; request scheme=HTTP-testing] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: RegisterRequest; AuthController.Register; AuthService.RegisterWithBillingAsync. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 65. ID-REG-0065 — Đăng ký & thanh toán thành công [Unique email/username · Billing stub succeeds · blank per-test database] — planType=MONTHLY; phone= +1-555-0100 ; request scheme=HTTPS [ID-REG-0065]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 65 |
| 2 | **ID/Mã kiểm thử** | ID-REG-0065 |
| 3 | **Tên kiểm thử** | Đăng ký & thanh toán thành công [Unique email/username · Billing stub succeeds · blank per-test database] — planType=MONTHLY; phone= +1-555-0100 ; request scheme=HTTPS [ID-REG-0065] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Register success matrix' khi 'Valid checkout and cookie scheme' bằng dữ liệu 'planType=MONTHLY; phone=  +1-555-0100  ; request scheme=HTTPS'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Unique email/username; Billing stub succeeds; blank per-test database |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Cấu hình Billing stub thành công/từ chối/lỗi đúng case; ghi số lần gọi và dữ liệu được forward. 3) Thực hiện chính xác: POST /api/auth/register; no bearer; JSON uses R-OK/P0 from 01a with the single TestData field mutation. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Valid checkout and cookie scheme: Unique email/username · Billing stub succeeds · blank per-test database — planType=MONTHLY; phone= +1-555-0100 ; request scheme=HTTPS]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: Unique email/username · Billing stub succeeds · blank per-test database] Payload nền: {"username":"qa_reg_ID_REG_0065","fullName":"QA Registration ID_REG_0065","email":"qa.reg.ID_REG_0065@example.com","password":"QaPass#2026!","confirmPassword":"QaPass#2026!","phone":"+1-555-0100","planType":"MONTHLY","cardHolderName":"QA TEST","cardNumber":"4242424242424242","expiryDate":"12/40","cvv":"123"}; chỉ thay đổi dữ liệu này: planType=MONTHLY; phone=  +1-555-0100  ; request scheme=HTTPS. Concrete value for planType = "MONTHLY". Thẻ là dữ liệu test. POST /api/auth/register; no bearer; JSON uses R-OK/P0 from 01a with the single TestData field mutation |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 201. Khi thành công (201): xác nhận đúng một User role MEMBER, một Subscription và refresh-token ở trạng thái dự kiến; đối chiếu dữ liệu Billing đã nhận. Trong mọi nhánh, response không chứa PasswordHash/password/PAN/CVV. Xác nhận Billing call count/outcome phù hợp với nhánh Expected; chỉ tạo subscription/token sau đăng ký thành công; không log hoặc trả credential/card data. Expected theo source/acceptance: 201; role MEMBER; canonical plan=MONTHLY; amount=10.00; subscription dates from Billing; HttpOnly/Lax/path=/api/auth; Secure=true [Đối chiếu cho biến thể: Valid checkout and cookie scheme: Unique email/username · Billing stub succeeds · blank per-test database — planType=MONTHLY; phone= +1-555-0100 ; request scheme=HTTPS] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: RegisterRequest; AuthController.Register; AuthService.RegisterWithBillingAsync. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 66. ID-REG-0066 — Đăng ký & thanh toán thành công [Unique email/username · Billing stub succeeds · blank per-test database] — planType=MONTHLY; phone= +1-555-0100 ; request scheme=HTTP-testing [ID-REG-0066]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 66 |
| 2 | **ID/Mã kiểm thử** | ID-REG-0066 |
| 3 | **Tên kiểm thử** | Đăng ký & thanh toán thành công [Unique email/username · Billing stub succeeds · blank per-test database] — planType=MONTHLY; phone= +1-555-0100 ; request scheme=HTTP-testing [ID-REG-0066] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Register success matrix' khi 'Valid checkout and cookie scheme' bằng dữ liệu 'planType=MONTHLY; phone=  +1-555-0100  ; request scheme=HTTP-testing'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Unique email/username; Billing stub succeeds; blank per-test database |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Cấu hình Billing stub thành công/từ chối/lỗi đúng case; ghi số lần gọi và dữ liệu được forward. 3) Thực hiện chính xác: POST /api/auth/register; no bearer; JSON uses R-OK/P0 from 01a with the single TestData field mutation. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Valid checkout and cookie scheme: Unique email/username · Billing stub succeeds · blank per-test database — planType=MONTHLY; phone= +1-555-0100 ; request scheme=HTTP-testing]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: Unique email/username · Billing stub succeeds · blank per-test database] Payload nền: {"username":"qa_reg_ID_REG_0066","fullName":"QA Registration ID_REG_0066","email":"qa.reg.ID_REG_0066@example.com","password":"QaPass#2026!","confirmPassword":"QaPass#2026!","phone":"+1-555-0100","planType":"MONTHLY","cardHolderName":"QA TEST","cardNumber":"4242424242424242","expiryDate":"12/40","cvv":"123"}; chỉ thay đổi dữ liệu này: planType=MONTHLY; phone=  +1-555-0100  ; request scheme=HTTP-testing. Concrete value for planType = "MONTHLY". Thẻ là dữ liệu test. POST /api/auth/register; no bearer; JSON uses R-OK/P0 from 01a with the single TestData field mutation |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 201. Khi thành công (201): xác nhận đúng một User role MEMBER, một Subscription và refresh-token ở trạng thái dự kiến; đối chiếu dữ liệu Billing đã nhận. Trong mọi nhánh, response không chứa PasswordHash/password/PAN/CVV. Xác nhận Billing call count/outcome phù hợp với nhánh Expected; chỉ tạo subscription/token sau đăng ký thành công; không log hoặc trả credential/card data. Expected theo source/acceptance: 201; role MEMBER; canonical plan=MONTHLY; amount=10.00; subscription dates from Billing; HttpOnly/Lax/path=/api/auth; Secure=false in Testing [Đối chiếu cho biến thể: Valid checkout and cookie scheme: Unique email/username · Billing stub succeeds · blank per-test database — planType=MONTHLY; phone= +1-555-0100 ; request scheme=HTTP-testing] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: RegisterRequest; AuthController.Register; AuthService.RegisterWithBillingAsync. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 67. ID-REG-0067 — Đăng ký & thanh toán thành công [Unique email/username · Billing stub succeeds · blank per-test database] — planType=YEARLY; phone=null; request scheme=HTTPS [ID-REG-0067]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 67 |
| 2 | **ID/Mã kiểm thử** | ID-REG-0067 |
| 3 | **Tên kiểm thử** | Đăng ký & thanh toán thành công [Unique email/username · Billing stub succeeds · blank per-test database] — planType=YEARLY; phone=null; request scheme=HTTPS [ID-REG-0067] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Register success matrix' khi 'Valid checkout and cookie scheme' bằng dữ liệu 'planType=YEARLY; phone=null; request scheme=HTTPS'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Unique email/username; Billing stub succeeds; blank per-test database |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Cấu hình Billing stub thành công/từ chối/lỗi đúng case; ghi số lần gọi và dữ liệu được forward. 3) Thực hiện chính xác: POST /api/auth/register; no bearer; JSON uses R-OK/P0 from 01a with the single TestData field mutation. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Valid checkout and cookie scheme: Unique email/username · Billing stub succeeds · blank per-test database — planType=YEARLY; phone=null; request scheme=HTTPS]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: Unique email/username · Billing stub succeeds · blank per-test database] Payload nền: {"username":"qa_reg_ID_REG_0067","fullName":"QA Registration ID_REG_0067","email":"qa.reg.ID_REG_0067@example.com","password":"QaPass#2026!","confirmPassword":"QaPass#2026!","phone":"+1-555-0100","planType":"MONTHLY","cardHolderName":"QA TEST","cardNumber":"4242424242424242","expiryDate":"12/40","cvv":"123"}; chỉ thay đổi dữ liệu này: planType=YEARLY; phone=null; request scheme=HTTPS. Concrete value for planType = "YEARLY". Thẻ là dữ liệu test. POST /api/auth/register; no bearer; JSON uses R-OK/P0 from 01a with the single TestData field mutation |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 201. Khi thành công (201): xác nhận đúng một User role MEMBER, một Subscription và refresh-token ở trạng thái dự kiến; đối chiếu dữ liệu Billing đã nhận. Trong mọi nhánh, response không chứa PasswordHash/password/PAN/CVV. Xác nhận Billing call count/outcome phù hợp với nhánh Expected; chỉ tạo subscription/token sau đăng ký thành công; không log hoặc trả credential/card data. Expected theo source/acceptance: 201; role MEMBER; canonical plan=YEARLY; amount=100.00; subscription dates from Billing; HttpOnly/Lax/path=/api/auth; Secure=true [Đối chiếu cho biến thể: Valid checkout and cookie scheme: Unique email/username · Billing stub succeeds · blank per-test database — planType=YEARLY; phone=null; request scheme=HTTPS] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: RegisterRequest; AuthController.Register; AuthService.RegisterWithBillingAsync. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 68. ID-REG-0068 — Đăng ký & thanh toán thành công [Unique email/username · Billing stub succeeds · blank per-test database] — planType=YEARLY; phone=null; request scheme=HTTP-testing [ID-REG-0068]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 68 |
| 2 | **ID/Mã kiểm thử** | ID-REG-0068 |
| 3 | **Tên kiểm thử** | Đăng ký & thanh toán thành công [Unique email/username · Billing stub succeeds · blank per-test database] — planType=YEARLY; phone=null; request scheme=HTTP-testing [ID-REG-0068] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Register success matrix' khi 'Valid checkout and cookie scheme' bằng dữ liệu 'planType=YEARLY; phone=null; request scheme=HTTP-testing'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Unique email/username; Billing stub succeeds; blank per-test database |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Cấu hình Billing stub thành công/từ chối/lỗi đúng case; ghi số lần gọi và dữ liệu được forward. 3) Thực hiện chính xác: POST /api/auth/register; no bearer; JSON uses R-OK/P0 from 01a with the single TestData field mutation. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Valid checkout and cookie scheme: Unique email/username · Billing stub succeeds · blank per-test database — planType=YEARLY; phone=null; request scheme=HTTP-testing]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: Unique email/username · Billing stub succeeds · blank per-test database] Payload nền: {"username":"qa_reg_ID_REG_0068","fullName":"QA Registration ID_REG_0068","email":"qa.reg.ID_REG_0068@example.com","password":"QaPass#2026!","confirmPassword":"QaPass#2026!","phone":"+1-555-0100","planType":"MONTHLY","cardHolderName":"QA TEST","cardNumber":"4242424242424242","expiryDate":"12/40","cvv":"123"}; chỉ thay đổi dữ liệu này: planType=YEARLY; phone=null; request scheme=HTTP-testing. Concrete value for planType = "YEARLY". Thẻ là dữ liệu test. POST /api/auth/register; no bearer; JSON uses R-OK/P0 from 01a with the single TestData field mutation |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 201. Khi thành công (201): xác nhận đúng một User role MEMBER, một Subscription và refresh-token ở trạng thái dự kiến; đối chiếu dữ liệu Billing đã nhận. Trong mọi nhánh, response không chứa PasswordHash/password/PAN/CVV. Xác nhận Billing call count/outcome phù hợp với nhánh Expected; chỉ tạo subscription/token sau đăng ký thành công; không log hoặc trả credential/card data. Expected theo source/acceptance: 201; role MEMBER; canonical plan=YEARLY; amount=100.00; subscription dates from Billing; HttpOnly/Lax/path=/api/auth; Secure=false in Testing [Đối chiếu cho biến thể: Valid checkout and cookie scheme: Unique email/username · Billing stub succeeds · blank per-test database — planType=YEARLY; phone=null; request scheme=HTTP-testing] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: RegisterRequest; AuthController.Register; AuthService.RegisterWithBillingAsync. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 69. ID-REG-0069 — Đăng ký & thanh toán thành công [Unique email/username · Billing stub succeeds · blank per-test database] — planType=YEARLY; phone=+1-555-0100; request scheme=HTTPS [ID-REG-0069]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 69 |
| 2 | **ID/Mã kiểm thử** | ID-REG-0069 |
| 3 | **Tên kiểm thử** | Đăng ký & thanh toán thành công [Unique email/username · Billing stub succeeds · blank per-test database] — planType=YEARLY; phone=+1-555-0100; request scheme=HTTPS [ID-REG-0069] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Register success matrix' khi 'Valid checkout and cookie scheme' bằng dữ liệu 'planType=YEARLY; phone=+1-555-0100; request scheme=HTTPS'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Unique email/username; Billing stub succeeds; blank per-test database |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Cấu hình Billing stub thành công/từ chối/lỗi đúng case; ghi số lần gọi và dữ liệu được forward. 3) Thực hiện chính xác: POST /api/auth/register; no bearer; JSON uses R-OK/P0 from 01a with the single TestData field mutation. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Valid checkout and cookie scheme: Unique email/username · Billing stub succeeds · blank per-test database — planType=YEARLY; phone=+1-555-0100; request scheme=HTTPS]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: Unique email/username · Billing stub succeeds · blank per-test database] Payload nền: {"username":"qa_reg_ID_REG_0069","fullName":"QA Registration ID_REG_0069","email":"qa.reg.ID_REG_0069@example.com","password":"QaPass#2026!","confirmPassword":"QaPass#2026!","phone":"+1-555-0100","planType":"MONTHLY","cardHolderName":"QA TEST","cardNumber":"4242424242424242","expiryDate":"12/40","cvv":"123"}; chỉ thay đổi dữ liệu này: planType=YEARLY; phone=+1-555-0100; request scheme=HTTPS. Concrete value for planType = "YEARLY". Thẻ là dữ liệu test. POST /api/auth/register; no bearer; JSON uses R-OK/P0 from 01a with the single TestData field mutation |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 201. Khi thành công (201): xác nhận đúng một User role MEMBER, một Subscription và refresh-token ở trạng thái dự kiến; đối chiếu dữ liệu Billing đã nhận. Trong mọi nhánh, response không chứa PasswordHash/password/PAN/CVV. Xác nhận Billing call count/outcome phù hợp với nhánh Expected; chỉ tạo subscription/token sau đăng ký thành công; không log hoặc trả credential/card data. Expected theo source/acceptance: 201; role MEMBER; canonical plan=YEARLY; amount=100.00; subscription dates from Billing; HttpOnly/Lax/path=/api/auth; Secure=true [Đối chiếu cho biến thể: Valid checkout and cookie scheme: Unique email/username · Billing stub succeeds · blank per-test database — planType=YEARLY; phone=+1-555-0100; request scheme=HTTPS] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: RegisterRequest; AuthController.Register; AuthService.RegisterWithBillingAsync. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 70. ID-REG-0070 — Đăng ký & thanh toán thành công [Unique email/username · Billing stub succeeds · blank per-test database] — planType=YEARLY; phone=+1-555-0100; request scheme=HTTP-testing [ID-REG-0070]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 70 |
| 2 | **ID/Mã kiểm thử** | ID-REG-0070 |
| 3 | **Tên kiểm thử** | Đăng ký & thanh toán thành công [Unique email/username · Billing stub succeeds · blank per-test database] — planType=YEARLY; phone=+1-555-0100; request scheme=HTTP-testing [ID-REG-0070] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Register success matrix' khi 'Valid checkout and cookie scheme' bằng dữ liệu 'planType=YEARLY; phone=+1-555-0100; request scheme=HTTP-testing'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Unique email/username; Billing stub succeeds; blank per-test database |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Cấu hình Billing stub thành công/từ chối/lỗi đúng case; ghi số lần gọi và dữ liệu được forward. 3) Thực hiện chính xác: POST /api/auth/register; no bearer; JSON uses R-OK/P0 from 01a with the single TestData field mutation. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Valid checkout and cookie scheme: Unique email/username · Billing stub succeeds · blank per-test database — planType=YEARLY; phone=+1-555-0100; request scheme=HTTP-testing]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: Unique email/username · Billing stub succeeds · blank per-test database] Payload nền: {"username":"qa_reg_ID_REG_0070","fullName":"QA Registration ID_REG_0070","email":"qa.reg.ID_REG_0070@example.com","password":"QaPass#2026!","confirmPassword":"QaPass#2026!","phone":"+1-555-0100","planType":"MONTHLY","cardHolderName":"QA TEST","cardNumber":"4242424242424242","expiryDate":"12/40","cvv":"123"}; chỉ thay đổi dữ liệu này: planType=YEARLY; phone=+1-555-0100; request scheme=HTTP-testing. Concrete value for planType = "YEARLY". Thẻ là dữ liệu test. POST /api/auth/register; no bearer; JSON uses R-OK/P0 from 01a with the single TestData field mutation |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 201. Khi thành công (201): xác nhận đúng một User role MEMBER, một Subscription và refresh-token ở trạng thái dự kiến; đối chiếu dữ liệu Billing đã nhận. Trong mọi nhánh, response không chứa PasswordHash/password/PAN/CVV. Xác nhận Billing call count/outcome phù hợp với nhánh Expected; chỉ tạo subscription/token sau đăng ký thành công; không log hoặc trả credential/card data. Expected theo source/acceptance: 201; role MEMBER; canonical plan=YEARLY; amount=100.00; subscription dates from Billing; HttpOnly/Lax/path=/api/auth; Secure=false in Testing [Đối chiếu cho biến thể: Valid checkout and cookie scheme: Unique email/username · Billing stub succeeds · blank per-test database — planType=YEARLY; phone=+1-555-0100; request scheme=HTTP-testing] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: RegisterRequest; AuthController.Register; AuthService.RegisterWithBillingAsync. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 71. ID-REG-0071 — Đăng ký & thanh toán thành công [Unique email/username · Billing stub succeeds · blank per-test database] — planType=YEARLY; phone= +1-555-0100 ; request scheme=HTTPS [ID-REG-0071]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 71 |
| 2 | **ID/Mã kiểm thử** | ID-REG-0071 |
| 3 | **Tên kiểm thử** | Đăng ký & thanh toán thành công [Unique email/username · Billing stub succeeds · blank per-test database] — planType=YEARLY; phone= +1-555-0100 ; request scheme=HTTPS [ID-REG-0071] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Register success matrix' khi 'Valid checkout and cookie scheme' bằng dữ liệu 'planType=YEARLY; phone=  +1-555-0100  ; request scheme=HTTPS'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Unique email/username; Billing stub succeeds; blank per-test database |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Cấu hình Billing stub thành công/từ chối/lỗi đúng case; ghi số lần gọi và dữ liệu được forward. 3) Thực hiện chính xác: POST /api/auth/register; no bearer; JSON uses R-OK/P0 from 01a with the single TestData field mutation. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Valid checkout and cookie scheme: Unique email/username · Billing stub succeeds · blank per-test database — planType=YEARLY; phone= +1-555-0100 ; request scheme=HTTPS]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: Unique email/username · Billing stub succeeds · blank per-test database] Payload nền: {"username":"qa_reg_ID_REG_0071","fullName":"QA Registration ID_REG_0071","email":"qa.reg.ID_REG_0071@example.com","password":"QaPass#2026!","confirmPassword":"QaPass#2026!","phone":"+1-555-0100","planType":"MONTHLY","cardHolderName":"QA TEST","cardNumber":"4242424242424242","expiryDate":"12/40","cvv":"123"}; chỉ thay đổi dữ liệu này: planType=YEARLY; phone=  +1-555-0100  ; request scheme=HTTPS. Concrete value for planType = "YEARLY". Thẻ là dữ liệu test. POST /api/auth/register; no bearer; JSON uses R-OK/P0 from 01a with the single TestData field mutation |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 201. Khi thành công (201): xác nhận đúng một User role MEMBER, một Subscription và refresh-token ở trạng thái dự kiến; đối chiếu dữ liệu Billing đã nhận. Trong mọi nhánh, response không chứa PasswordHash/password/PAN/CVV. Xác nhận Billing call count/outcome phù hợp với nhánh Expected; chỉ tạo subscription/token sau đăng ký thành công; không log hoặc trả credential/card data. Expected theo source/acceptance: 201; role MEMBER; canonical plan=YEARLY; amount=100.00; subscription dates from Billing; HttpOnly/Lax/path=/api/auth; Secure=true [Đối chiếu cho biến thể: Valid checkout and cookie scheme: Unique email/username · Billing stub succeeds · blank per-test database — planType=YEARLY; phone= +1-555-0100 ; request scheme=HTTPS] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: RegisterRequest; AuthController.Register; AuthService.RegisterWithBillingAsync. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 72. ID-REG-0072 — Đăng ký & thanh toán thành công [Unique email/username · Billing stub succeeds · blank per-test database] — planType=YEARLY; phone= +1-555-0100 ; request scheme=HTTP-testing [ID-REG-0072]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 72 |
| 2 | **ID/Mã kiểm thử** | ID-REG-0072 |
| 3 | **Tên kiểm thử** | Đăng ký & thanh toán thành công [Unique email/username · Billing stub succeeds · blank per-test database] — planType=YEARLY; phone= +1-555-0100 ; request scheme=HTTP-testing [ID-REG-0072] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Register success matrix' khi 'Valid checkout and cookie scheme' bằng dữ liệu 'planType=YEARLY; phone=  +1-555-0100  ; request scheme=HTTP-testing'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Unique email/username; Billing stub succeeds; blank per-test database |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Cấu hình Billing stub thành công/từ chối/lỗi đúng case; ghi số lần gọi và dữ liệu được forward. 3) Thực hiện chính xác: POST /api/auth/register; no bearer; JSON uses R-OK/P0 from 01a with the single TestData field mutation. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Valid checkout and cookie scheme: Unique email/username · Billing stub succeeds · blank per-test database — planType=YEARLY; phone= +1-555-0100 ; request scheme=HTTP-testing]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: Unique email/username · Billing stub succeeds · blank per-test database] Payload nền: {"username":"qa_reg_ID_REG_0072","fullName":"QA Registration ID_REG_0072","email":"qa.reg.ID_REG_0072@example.com","password":"QaPass#2026!","confirmPassword":"QaPass#2026!","phone":"+1-555-0100","planType":"MONTHLY","cardHolderName":"QA TEST","cardNumber":"4242424242424242","expiryDate":"12/40","cvv":"123"}; chỉ thay đổi dữ liệu này: planType=YEARLY; phone=  +1-555-0100  ; request scheme=HTTP-testing. Concrete value for planType = "YEARLY". Thẻ là dữ liệu test. POST /api/auth/register; no bearer; JSON uses R-OK/P0 from 01a with the single TestData field mutation |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 201. Khi thành công (201): xác nhận đúng một User role MEMBER, một Subscription và refresh-token ở trạng thái dự kiến; đối chiếu dữ liệu Billing đã nhận. Trong mọi nhánh, response không chứa PasswordHash/password/PAN/CVV. Xác nhận Billing call count/outcome phù hợp với nhánh Expected; chỉ tạo subscription/token sau đăng ký thành công; không log hoặc trả credential/card data. Expected theo source/acceptance: 201; role MEMBER; canonical plan=YEARLY; amount=100.00; subscription dates from Billing; HttpOnly/Lax/path=/api/auth; Secure=false in Testing [Đối chiếu cho biến thể: Valid checkout and cookie scheme: Unique email/username · Billing stub succeeds · blank per-test database — planType=YEARLY; phone= +1-555-0100 ; request scheme=HTTP-testing] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: RegisterRequest; AuthController.Register; AuthService.RegisterWithBillingAsync. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 73. ID-REG-0073 — Đăng ký & thanh toán thành công [Unique email/username · Billing stub succeeds · blank per-test database] — planType=ANNUAL; phone=null; request scheme=HTTPS [ID-REG-0073]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 73 |
| 2 | **ID/Mã kiểm thử** | ID-REG-0073 |
| 3 | **Tên kiểm thử** | Đăng ký & thanh toán thành công [Unique email/username · Billing stub succeeds · blank per-test database] — planType=ANNUAL; phone=null; request scheme=HTTPS [ID-REG-0073] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Register success matrix' khi 'Valid checkout and cookie scheme' bằng dữ liệu 'planType=ANNUAL; phone=null; request scheme=HTTPS'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Unique email/username; Billing stub succeeds; blank per-test database |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Cấu hình Billing stub thành công/từ chối/lỗi đúng case; ghi số lần gọi và dữ liệu được forward. 3) Thực hiện chính xác: POST /api/auth/register; no bearer; JSON uses R-OK/P0 from 01a with the single TestData field mutation. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Valid checkout and cookie scheme: Unique email/username · Billing stub succeeds · blank per-test database — planType=ANNUAL; phone=null; request scheme=HTTPS]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: Unique email/username · Billing stub succeeds · blank per-test database] Payload nền: {"username":"qa_reg_ID_REG_0073","fullName":"QA Registration ID_REG_0073","email":"qa.reg.ID_REG_0073@example.com","password":"QaPass#2026!","confirmPassword":"QaPass#2026!","phone":"+1-555-0100","planType":"MONTHLY","cardHolderName":"QA TEST","cardNumber":"4242424242424242","expiryDate":"12/40","cvv":"123"}; chỉ thay đổi dữ liệu này: planType=ANNUAL; phone=null; request scheme=HTTPS. Concrete value for planType = "ANNUAL". Thẻ là dữ liệu test. POST /api/auth/register; no bearer; JSON uses R-OK/P0 from 01a with the single TestData field mutation |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 201. Khi thành công (201): xác nhận đúng một User role MEMBER, một Subscription và refresh-token ở trạng thái dự kiến; đối chiếu dữ liệu Billing đã nhận. Trong mọi nhánh, response không chứa PasswordHash/password/PAN/CVV. Xác nhận Billing call count/outcome phù hợp với nhánh Expected; chỉ tạo subscription/token sau đăng ký thành công; không log hoặc trả credential/card data. Expected theo source/acceptance: 201; role MEMBER; canonical plan=YEARLY; amount=100.00; subscription dates from Billing; HttpOnly/Lax/path=/api/auth; Secure=true [Đối chiếu cho biến thể: Valid checkout and cookie scheme: Unique email/username · Billing stub succeeds · blank per-test database — planType=ANNUAL; phone=null; request scheme=HTTPS] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: RegisterRequest; AuthController.Register; AuthService.RegisterWithBillingAsync. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 74. ID-REG-0074 — Đăng ký & thanh toán thành công [Unique email/username · Billing stub succeeds · blank per-test database] — planType=ANNUAL; phone=null; request scheme=HTTP-testing [ID-REG-0074]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 74 |
| 2 | **ID/Mã kiểm thử** | ID-REG-0074 |
| 3 | **Tên kiểm thử** | Đăng ký & thanh toán thành công [Unique email/username · Billing stub succeeds · blank per-test database] — planType=ANNUAL; phone=null; request scheme=HTTP-testing [ID-REG-0074] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Register success matrix' khi 'Valid checkout and cookie scheme' bằng dữ liệu 'planType=ANNUAL; phone=null; request scheme=HTTP-testing'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Unique email/username; Billing stub succeeds; blank per-test database |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Cấu hình Billing stub thành công/từ chối/lỗi đúng case; ghi số lần gọi và dữ liệu được forward. 3) Thực hiện chính xác: POST /api/auth/register; no bearer; JSON uses R-OK/P0 from 01a with the single TestData field mutation. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Valid checkout and cookie scheme: Unique email/username · Billing stub succeeds · blank per-test database — planType=ANNUAL; phone=null; request scheme=HTTP-testing]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: Unique email/username · Billing stub succeeds · blank per-test database] Payload nền: {"username":"qa_reg_ID_REG_0074","fullName":"QA Registration ID_REG_0074","email":"qa.reg.ID_REG_0074@example.com","password":"QaPass#2026!","confirmPassword":"QaPass#2026!","phone":"+1-555-0100","planType":"MONTHLY","cardHolderName":"QA TEST","cardNumber":"4242424242424242","expiryDate":"12/40","cvv":"123"}; chỉ thay đổi dữ liệu này: planType=ANNUAL; phone=null; request scheme=HTTP-testing. Concrete value for planType = "ANNUAL". Thẻ là dữ liệu test. POST /api/auth/register; no bearer; JSON uses R-OK/P0 from 01a with the single TestData field mutation |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 201. Khi thành công (201): xác nhận đúng một User role MEMBER, một Subscription và refresh-token ở trạng thái dự kiến; đối chiếu dữ liệu Billing đã nhận. Trong mọi nhánh, response không chứa PasswordHash/password/PAN/CVV. Xác nhận Billing call count/outcome phù hợp với nhánh Expected; chỉ tạo subscription/token sau đăng ký thành công; không log hoặc trả credential/card data. Expected theo source/acceptance: 201; role MEMBER; canonical plan=YEARLY; amount=100.00; subscription dates from Billing; HttpOnly/Lax/path=/api/auth; Secure=false in Testing [Đối chiếu cho biến thể: Valid checkout and cookie scheme: Unique email/username · Billing stub succeeds · blank per-test database — planType=ANNUAL; phone=null; request scheme=HTTP-testing] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: RegisterRequest; AuthController.Register; AuthService.RegisterWithBillingAsync. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 75. ID-REG-0075 — Đăng ký & thanh toán thành công [Unique email/username · Billing stub succeeds · blank per-test database] — planType=ANNUAL; phone=+1-555-0100; request scheme=HTTPS [ID-REG-0075]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 75 |
| 2 | **ID/Mã kiểm thử** | ID-REG-0075 |
| 3 | **Tên kiểm thử** | Đăng ký & thanh toán thành công [Unique email/username · Billing stub succeeds · blank per-test database] — planType=ANNUAL; phone=+1-555-0100; request scheme=HTTPS [ID-REG-0075] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Register success matrix' khi 'Valid checkout and cookie scheme' bằng dữ liệu 'planType=ANNUAL; phone=+1-555-0100; request scheme=HTTPS'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Unique email/username; Billing stub succeeds; blank per-test database |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Cấu hình Billing stub thành công/từ chối/lỗi đúng case; ghi số lần gọi và dữ liệu được forward. 3) Thực hiện chính xác: POST /api/auth/register; no bearer; JSON uses R-OK/P0 from 01a with the single TestData field mutation. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Valid checkout and cookie scheme: Unique email/username · Billing stub succeeds · blank per-test database — planType=ANNUAL; phone=+1-555-0100; request scheme=HTTPS]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: Unique email/username · Billing stub succeeds · blank per-test database] Payload nền: {"username":"qa_reg_ID_REG_0075","fullName":"QA Registration ID_REG_0075","email":"qa.reg.ID_REG_0075@example.com","password":"QaPass#2026!","confirmPassword":"QaPass#2026!","phone":"+1-555-0100","planType":"MONTHLY","cardHolderName":"QA TEST","cardNumber":"4242424242424242","expiryDate":"12/40","cvv":"123"}; chỉ thay đổi dữ liệu này: planType=ANNUAL; phone=+1-555-0100; request scheme=HTTPS. Concrete value for planType = "ANNUAL". Thẻ là dữ liệu test. POST /api/auth/register; no bearer; JSON uses R-OK/P0 from 01a with the single TestData field mutation |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 201. Khi thành công (201): xác nhận đúng một User role MEMBER, một Subscription và refresh-token ở trạng thái dự kiến; đối chiếu dữ liệu Billing đã nhận. Trong mọi nhánh, response không chứa PasswordHash/password/PAN/CVV. Xác nhận Billing call count/outcome phù hợp với nhánh Expected; chỉ tạo subscription/token sau đăng ký thành công; không log hoặc trả credential/card data. Expected theo source/acceptance: 201; role MEMBER; canonical plan=YEARLY; amount=100.00; subscription dates from Billing; HttpOnly/Lax/path=/api/auth; Secure=true [Đối chiếu cho biến thể: Valid checkout and cookie scheme: Unique email/username · Billing stub succeeds · blank per-test database — planType=ANNUAL; phone=+1-555-0100; request scheme=HTTPS] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: RegisterRequest; AuthController.Register; AuthService.RegisterWithBillingAsync. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 76. ID-REG-0076 — Đăng ký & thanh toán thành công [Unique email/username · Billing stub succeeds · blank per-test database] — planType=ANNUAL; phone=+1-555-0100; request scheme=HTTP-testing [ID-REG-0076]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 76 |
| 2 | **ID/Mã kiểm thử** | ID-REG-0076 |
| 3 | **Tên kiểm thử** | Đăng ký & thanh toán thành công [Unique email/username · Billing stub succeeds · blank per-test database] — planType=ANNUAL; phone=+1-555-0100; request scheme=HTTP-testing [ID-REG-0076] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Register success matrix' khi 'Valid checkout and cookie scheme' bằng dữ liệu 'planType=ANNUAL; phone=+1-555-0100; request scheme=HTTP-testing'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Unique email/username; Billing stub succeeds; blank per-test database |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Cấu hình Billing stub thành công/từ chối/lỗi đúng case; ghi số lần gọi và dữ liệu được forward. 3) Thực hiện chính xác: POST /api/auth/register; no bearer; JSON uses R-OK/P0 from 01a with the single TestData field mutation. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Valid checkout and cookie scheme: Unique email/username · Billing stub succeeds · blank per-test database — planType=ANNUAL; phone=+1-555-0100; request scheme=HTTP-testing]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: Unique email/username · Billing stub succeeds · blank per-test database] Payload nền: {"username":"qa_reg_ID_REG_0076","fullName":"QA Registration ID_REG_0076","email":"qa.reg.ID_REG_0076@example.com","password":"QaPass#2026!","confirmPassword":"QaPass#2026!","phone":"+1-555-0100","planType":"MONTHLY","cardHolderName":"QA TEST","cardNumber":"4242424242424242","expiryDate":"12/40","cvv":"123"}; chỉ thay đổi dữ liệu này: planType=ANNUAL; phone=+1-555-0100; request scheme=HTTP-testing. Concrete value for planType = "ANNUAL". Thẻ là dữ liệu test. POST /api/auth/register; no bearer; JSON uses R-OK/P0 from 01a with the single TestData field mutation |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 201. Khi thành công (201): xác nhận đúng một User role MEMBER, một Subscription và refresh-token ở trạng thái dự kiến; đối chiếu dữ liệu Billing đã nhận. Trong mọi nhánh, response không chứa PasswordHash/password/PAN/CVV. Xác nhận Billing call count/outcome phù hợp với nhánh Expected; chỉ tạo subscription/token sau đăng ký thành công; không log hoặc trả credential/card data. Expected theo source/acceptance: 201; role MEMBER; canonical plan=YEARLY; amount=100.00; subscription dates from Billing; HttpOnly/Lax/path=/api/auth; Secure=false in Testing [Đối chiếu cho biến thể: Valid checkout and cookie scheme: Unique email/username · Billing stub succeeds · blank per-test database — planType=ANNUAL; phone=+1-555-0100; request scheme=HTTP-testing] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: RegisterRequest; AuthController.Register; AuthService.RegisterWithBillingAsync. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 77. ID-REG-0077 — Đăng ký & thanh toán thành công [Unique email/username · Billing stub succeeds · blank per-test database] — planType=ANNUAL; phone= +1-555-0100 ; request scheme=HTTPS [ID-REG-0077]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 77 |
| 2 | **ID/Mã kiểm thử** | ID-REG-0077 |
| 3 | **Tên kiểm thử** | Đăng ký & thanh toán thành công [Unique email/username · Billing stub succeeds · blank per-test database] — planType=ANNUAL; phone= +1-555-0100 ; request scheme=HTTPS [ID-REG-0077] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Register success matrix' khi 'Valid checkout and cookie scheme' bằng dữ liệu 'planType=ANNUAL; phone=  +1-555-0100  ; request scheme=HTTPS'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Unique email/username; Billing stub succeeds; blank per-test database |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Cấu hình Billing stub thành công/từ chối/lỗi đúng case; ghi số lần gọi và dữ liệu được forward. 3) Thực hiện chính xác: POST /api/auth/register; no bearer; JSON uses R-OK/P0 from 01a with the single TestData field mutation. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Valid checkout and cookie scheme: Unique email/username · Billing stub succeeds · blank per-test database — planType=ANNUAL; phone= +1-555-0100 ; request scheme=HTTPS]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: Unique email/username · Billing stub succeeds · blank per-test database] Payload nền: {"username":"qa_reg_ID_REG_0077","fullName":"QA Registration ID_REG_0077","email":"qa.reg.ID_REG_0077@example.com","password":"QaPass#2026!","confirmPassword":"QaPass#2026!","phone":"+1-555-0100","planType":"MONTHLY","cardHolderName":"QA TEST","cardNumber":"4242424242424242","expiryDate":"12/40","cvv":"123"}; chỉ thay đổi dữ liệu này: planType=ANNUAL; phone=  +1-555-0100  ; request scheme=HTTPS. Concrete value for planType = "ANNUAL". Thẻ là dữ liệu test. POST /api/auth/register; no bearer; JSON uses R-OK/P0 from 01a with the single TestData field mutation |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 201. Khi thành công (201): xác nhận đúng một User role MEMBER, một Subscription và refresh-token ở trạng thái dự kiến; đối chiếu dữ liệu Billing đã nhận. Trong mọi nhánh, response không chứa PasswordHash/password/PAN/CVV. Xác nhận Billing call count/outcome phù hợp với nhánh Expected; chỉ tạo subscription/token sau đăng ký thành công; không log hoặc trả credential/card data. Expected theo source/acceptance: 201; role MEMBER; canonical plan=YEARLY; amount=100.00; subscription dates from Billing; HttpOnly/Lax/path=/api/auth; Secure=true [Đối chiếu cho biến thể: Valid checkout and cookie scheme: Unique email/username · Billing stub succeeds · blank per-test database — planType=ANNUAL; phone= +1-555-0100 ; request scheme=HTTPS] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: RegisterRequest; AuthController.Register; AuthService.RegisterWithBillingAsync. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 78. ID-REG-0078 — Đăng ký & thanh toán thành công [Unique email/username · Billing stub succeeds · blank per-test database] — planType=ANNUAL; phone= +1-555-0100 ; request scheme=HTTP-testing [ID-REG-0078]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 78 |
| 2 | **ID/Mã kiểm thử** | ID-REG-0078 |
| 3 | **Tên kiểm thử** | Đăng ký & thanh toán thành công [Unique email/username · Billing stub succeeds · blank per-test database] — planType=ANNUAL; phone= +1-555-0100 ; request scheme=HTTP-testing [ID-REG-0078] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Register success matrix' khi 'Valid checkout and cookie scheme' bằng dữ liệu 'planType=ANNUAL; phone=  +1-555-0100  ; request scheme=HTTP-testing'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Unique email/username; Billing stub succeeds; blank per-test database |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Cấu hình Billing stub thành công/từ chối/lỗi đúng case; ghi số lần gọi và dữ liệu được forward. 3) Thực hiện chính xác: POST /api/auth/register; no bearer; JSON uses R-OK/P0 from 01a with the single TestData field mutation. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Valid checkout and cookie scheme: Unique email/username · Billing stub succeeds · blank per-test database — planType=ANNUAL; phone= +1-555-0100 ; request scheme=HTTP-testing]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: Unique email/username · Billing stub succeeds · blank per-test database] Payload nền: {"username":"qa_reg_ID_REG_0078","fullName":"QA Registration ID_REG_0078","email":"qa.reg.ID_REG_0078@example.com","password":"QaPass#2026!","confirmPassword":"QaPass#2026!","phone":"+1-555-0100","planType":"MONTHLY","cardHolderName":"QA TEST","cardNumber":"4242424242424242","expiryDate":"12/40","cvv":"123"}; chỉ thay đổi dữ liệu này: planType=ANNUAL; phone=  +1-555-0100  ; request scheme=HTTP-testing. Concrete value for planType = "ANNUAL". Thẻ là dữ liệu test. POST /api/auth/register; no bearer; JSON uses R-OK/P0 from 01a with the single TestData field mutation |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 201. Khi thành công (201): xác nhận đúng một User role MEMBER, một Subscription và refresh-token ở trạng thái dự kiến; đối chiếu dữ liệu Billing đã nhận. Trong mọi nhánh, response không chứa PasswordHash/password/PAN/CVV. Xác nhận Billing call count/outcome phù hợp với nhánh Expected; chỉ tạo subscription/token sau đăng ký thành công; không log hoặc trả credential/card data. Expected theo source/acceptance: 201; role MEMBER; canonical plan=YEARLY; amount=100.00; subscription dates from Billing; HttpOnly/Lax/path=/api/auth; Secure=false in Testing [Đối chiếu cho biến thể: Valid checkout and cookie scheme: Unique email/username · Billing stub succeeds · blank per-test database — planType=ANNUAL; phone= +1-555-0100 ; request scheme=HTTP-testing] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: RegisterRequest; AuthController.Register; AuthService.RegisterWithBillingAsync. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 79. ID-REG-0079 — Đăng ký & thanh toán thành công [Unique email/username · Billing stub succeeds · blank per-test database] — planType= monthly ; phone=null; request scheme=HTTPS [ID-REG-0079]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 79 |
| 2 | **ID/Mã kiểm thử** | ID-REG-0079 |
| 3 | **Tên kiểm thử** | Đăng ký & thanh toán thành công [Unique email/username · Billing stub succeeds · blank per-test database] — planType= monthly ; phone=null; request scheme=HTTPS [ID-REG-0079] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Register success matrix' khi 'Valid checkout and cookie scheme' bằng dữ liệu 'planType= monthly ; phone=null; request scheme=HTTPS'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Unique email/username; Billing stub succeeds; blank per-test database |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Cấu hình Billing stub thành công/từ chối/lỗi đúng case; ghi số lần gọi và dữ liệu được forward. 3) Thực hiện chính xác: POST /api/auth/register; no bearer; JSON uses R-OK/P0 from 01a with the single TestData field mutation. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Valid checkout and cookie scheme: Unique email/username · Billing stub succeeds · blank per-test database — planType= monthly ; phone=null; request scheme=HTTPS]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: Unique email/username · Billing stub succeeds · blank per-test database] Payload nền: {"username":"qa_reg_ID_REG_0079","fullName":"QA Registration ID_REG_0079","email":"qa.reg.ID_REG_0079@example.com","password":"QaPass#2026!","confirmPassword":"QaPass#2026!","phone":"+1-555-0100","planType":"MONTHLY","cardHolderName":"QA TEST","cardNumber":"4242424242424242","expiryDate":"12/40","cvv":"123"}; chỉ thay đổi dữ liệu này: planType= monthly ; phone=null; request scheme=HTTPS. Concrete value for planType = "MONTHLY". Thẻ là dữ liệu test. POST /api/auth/register; no bearer; JSON uses R-OK/P0 from 01a with the single TestData field mutation |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 201. Khi thành công (201): xác nhận đúng một User role MEMBER, một Subscription và refresh-token ở trạng thái dự kiến; đối chiếu dữ liệu Billing đã nhận. Trong mọi nhánh, response không chứa PasswordHash/password/PAN/CVV. Xác nhận Billing call count/outcome phù hợp với nhánh Expected; chỉ tạo subscription/token sau đăng ký thành công; không log hoặc trả credential/card data. Expected theo source/acceptance: 201; role MEMBER; canonical plan=MONTHLY; amount=10.00; subscription dates from Billing; HttpOnly/Lax/path=/api/auth; Secure=true [Đối chiếu cho biến thể: Valid checkout and cookie scheme: Unique email/username · Billing stub succeeds · blank per-test database — planType= monthly ; phone=null; request scheme=HTTPS] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: RegisterRequest; AuthController.Register; AuthService.RegisterWithBillingAsync. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 80. ID-REG-0080 — Đăng ký & thanh toán thành công [Unique email/username · Billing stub succeeds · blank per-test database] — planType= monthly ; phone=null; request scheme=HTTP-testing [ID-REG-0080]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 80 |
| 2 | **ID/Mã kiểm thử** | ID-REG-0080 |
| 3 | **Tên kiểm thử** | Đăng ký & thanh toán thành công [Unique email/username · Billing stub succeeds · blank per-test database] — planType= monthly ; phone=null; request scheme=HTTP-testing [ID-REG-0080] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Register success matrix' khi 'Valid checkout and cookie scheme' bằng dữ liệu 'planType= monthly ; phone=null; request scheme=HTTP-testing'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Unique email/username; Billing stub succeeds; blank per-test database |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Cấu hình Billing stub thành công/từ chối/lỗi đúng case; ghi số lần gọi và dữ liệu được forward. 3) Thực hiện chính xác: POST /api/auth/register; no bearer; JSON uses R-OK/P0 from 01a with the single TestData field mutation. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Valid checkout and cookie scheme: Unique email/username · Billing stub succeeds · blank per-test database — planType= monthly ; phone=null; request scheme=HTTP-testing]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: Unique email/username · Billing stub succeeds · blank per-test database] Payload nền: {"username":"qa_reg_ID_REG_0080","fullName":"QA Registration ID_REG_0080","email":"qa.reg.ID_REG_0080@example.com","password":"QaPass#2026!","confirmPassword":"QaPass#2026!","phone":"+1-555-0100","planType":"MONTHLY","cardHolderName":"QA TEST","cardNumber":"4242424242424242","expiryDate":"12/40","cvv":"123"}; chỉ thay đổi dữ liệu này: planType= monthly ; phone=null; request scheme=HTTP-testing. Concrete value for planType = "MONTHLY". Thẻ là dữ liệu test. POST /api/auth/register; no bearer; JSON uses R-OK/P0 from 01a with the single TestData field mutation |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 201. Khi thành công (201): xác nhận đúng một User role MEMBER, một Subscription và refresh-token ở trạng thái dự kiến; đối chiếu dữ liệu Billing đã nhận. Trong mọi nhánh, response không chứa PasswordHash/password/PAN/CVV. Xác nhận Billing call count/outcome phù hợp với nhánh Expected; chỉ tạo subscription/token sau đăng ký thành công; không log hoặc trả credential/card data. Expected theo source/acceptance: 201; role MEMBER; canonical plan=MONTHLY; amount=10.00; subscription dates from Billing; HttpOnly/Lax/path=/api/auth; Secure=false in Testing [Đối chiếu cho biến thể: Valid checkout and cookie scheme: Unique email/username · Billing stub succeeds · blank per-test database — planType= monthly ; phone=null; request scheme=HTTP-testing] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: RegisterRequest; AuthController.Register; AuthService.RegisterWithBillingAsync. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 81. ID-REG-0081 — Đăng ký & thanh toán thành công [Unique email/username · Billing stub succeeds · blank per-test database] — planType= monthly ; phone=+1-555-0100; request scheme=HTTPS [ID-REG-0081]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 81 |
| 2 | **ID/Mã kiểm thử** | ID-REG-0081 |
| 3 | **Tên kiểm thử** | Đăng ký & thanh toán thành công [Unique email/username · Billing stub succeeds · blank per-test database] — planType= monthly ; phone=+1-555-0100; request scheme=HTTPS [ID-REG-0081] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Register success matrix' khi 'Valid checkout and cookie scheme' bằng dữ liệu 'planType= monthly ; phone=+1-555-0100; request scheme=HTTPS'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Unique email/username; Billing stub succeeds; blank per-test database |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Cấu hình Billing stub thành công/từ chối/lỗi đúng case; ghi số lần gọi và dữ liệu được forward. 3) Thực hiện chính xác: POST /api/auth/register; no bearer; JSON uses R-OK/P0 from 01a with the single TestData field mutation. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Valid checkout and cookie scheme: Unique email/username · Billing stub succeeds · blank per-test database — planType= monthly ; phone=+1-555-0100; request scheme=HTTPS]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: Unique email/username · Billing stub succeeds · blank per-test database] Payload nền: {"username":"qa_reg_ID_REG_0081","fullName":"QA Registration ID_REG_0081","email":"qa.reg.ID_REG_0081@example.com","password":"QaPass#2026!","confirmPassword":"QaPass#2026!","phone":"+1-555-0100","planType":"MONTHLY","cardHolderName":"QA TEST","cardNumber":"4242424242424242","expiryDate":"12/40","cvv":"123"}; chỉ thay đổi dữ liệu này: planType= monthly ; phone=+1-555-0100; request scheme=HTTPS. Concrete value for planType = "MONTHLY". Thẻ là dữ liệu test. POST /api/auth/register; no bearer; JSON uses R-OK/P0 from 01a with the single TestData field mutation |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 201. Khi thành công (201): xác nhận đúng một User role MEMBER, một Subscription và refresh-token ở trạng thái dự kiến; đối chiếu dữ liệu Billing đã nhận. Trong mọi nhánh, response không chứa PasswordHash/password/PAN/CVV. Xác nhận Billing call count/outcome phù hợp với nhánh Expected; chỉ tạo subscription/token sau đăng ký thành công; không log hoặc trả credential/card data. Expected theo source/acceptance: 201; role MEMBER; canonical plan=MONTHLY; amount=10.00; subscription dates from Billing; HttpOnly/Lax/path=/api/auth; Secure=true [Đối chiếu cho biến thể: Valid checkout and cookie scheme: Unique email/username · Billing stub succeeds · blank per-test database — planType= monthly ; phone=+1-555-0100; request scheme=HTTPS] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: RegisterRequest; AuthController.Register; AuthService.RegisterWithBillingAsync. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 82. ID-REG-0082 — Đăng ký & thanh toán thành công [Unique email/username · Billing stub succeeds · blank per-test database] — planType= monthly ; phone=+1-555-0100; request scheme=HTTP-testing [ID-REG-0082]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 82 |
| 2 | **ID/Mã kiểm thử** | ID-REG-0082 |
| 3 | **Tên kiểm thử** | Đăng ký & thanh toán thành công [Unique email/username · Billing stub succeeds · blank per-test database] — planType= monthly ; phone=+1-555-0100; request scheme=HTTP-testing [ID-REG-0082] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Register success matrix' khi 'Valid checkout and cookie scheme' bằng dữ liệu 'planType= monthly ; phone=+1-555-0100; request scheme=HTTP-testing'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Unique email/username; Billing stub succeeds; blank per-test database |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Cấu hình Billing stub thành công/từ chối/lỗi đúng case; ghi số lần gọi và dữ liệu được forward. 3) Thực hiện chính xác: POST /api/auth/register; no bearer; JSON uses R-OK/P0 from 01a with the single TestData field mutation. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Valid checkout and cookie scheme: Unique email/username · Billing stub succeeds · blank per-test database — planType= monthly ; phone=+1-555-0100; request scheme=HTTP-testing]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: Unique email/username · Billing stub succeeds · blank per-test database] Payload nền: {"username":"qa_reg_ID_REG_0082","fullName":"QA Registration ID_REG_0082","email":"qa.reg.ID_REG_0082@example.com","password":"QaPass#2026!","confirmPassword":"QaPass#2026!","phone":"+1-555-0100","planType":"MONTHLY","cardHolderName":"QA TEST","cardNumber":"4242424242424242","expiryDate":"12/40","cvv":"123"}; chỉ thay đổi dữ liệu này: planType= monthly ; phone=+1-555-0100; request scheme=HTTP-testing. Concrete value for planType = "MONTHLY". Thẻ là dữ liệu test. POST /api/auth/register; no bearer; JSON uses R-OK/P0 from 01a with the single TestData field mutation |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 201. Khi thành công (201): xác nhận đúng một User role MEMBER, một Subscription và refresh-token ở trạng thái dự kiến; đối chiếu dữ liệu Billing đã nhận. Trong mọi nhánh, response không chứa PasswordHash/password/PAN/CVV. Xác nhận Billing call count/outcome phù hợp với nhánh Expected; chỉ tạo subscription/token sau đăng ký thành công; không log hoặc trả credential/card data. Expected theo source/acceptance: 201; role MEMBER; canonical plan=MONTHLY; amount=10.00; subscription dates from Billing; HttpOnly/Lax/path=/api/auth; Secure=false in Testing [Đối chiếu cho biến thể: Valid checkout and cookie scheme: Unique email/username · Billing stub succeeds · blank per-test database — planType= monthly ; phone=+1-555-0100; request scheme=HTTP-testing] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: RegisterRequest; AuthController.Register; AuthService.RegisterWithBillingAsync. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 83. ID-REG-0083 — Đăng ký & thanh toán thành công [Unique email/username · Billing stub succeeds · blank per-test database] — planType= monthly ; phone= +1-555-0100 ; request scheme=HTTPS [ID-REG-0083]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 83 |
| 2 | **ID/Mã kiểm thử** | ID-REG-0083 |
| 3 | **Tên kiểm thử** | Đăng ký & thanh toán thành công [Unique email/username · Billing stub succeeds · blank per-test database] — planType= monthly ; phone= +1-555-0100 ; request scheme=HTTPS [ID-REG-0083] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Register success matrix' khi 'Valid checkout and cookie scheme' bằng dữ liệu 'planType= monthly ; phone=  +1-555-0100  ; request scheme=HTTPS'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Unique email/username; Billing stub succeeds; blank per-test database |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Cấu hình Billing stub thành công/từ chối/lỗi đúng case; ghi số lần gọi và dữ liệu được forward. 3) Thực hiện chính xác: POST /api/auth/register; no bearer; JSON uses R-OK/P0 from 01a with the single TestData field mutation. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Valid checkout and cookie scheme: Unique email/username · Billing stub succeeds · blank per-test database — planType= monthly ; phone= +1-555-0100 ; request scheme=HTTPS]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: Unique email/username · Billing stub succeeds · blank per-test database] Payload nền: {"username":"qa_reg_ID_REG_0083","fullName":"QA Registration ID_REG_0083","email":"qa.reg.ID_REG_0083@example.com","password":"QaPass#2026!","confirmPassword":"QaPass#2026!","phone":"+1-555-0100","planType":"MONTHLY","cardHolderName":"QA TEST","cardNumber":"4242424242424242","expiryDate":"12/40","cvv":"123"}; chỉ thay đổi dữ liệu này: planType= monthly ; phone=  +1-555-0100  ; request scheme=HTTPS. Concrete value for planType = "MONTHLY". Thẻ là dữ liệu test. POST /api/auth/register; no bearer; JSON uses R-OK/P0 from 01a with the single TestData field mutation |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 201. Khi thành công (201): xác nhận đúng một User role MEMBER, một Subscription và refresh-token ở trạng thái dự kiến; đối chiếu dữ liệu Billing đã nhận. Trong mọi nhánh, response không chứa PasswordHash/password/PAN/CVV. Xác nhận Billing call count/outcome phù hợp với nhánh Expected; chỉ tạo subscription/token sau đăng ký thành công; không log hoặc trả credential/card data. Expected theo source/acceptance: 201; role MEMBER; canonical plan=MONTHLY; amount=10.00; subscription dates from Billing; HttpOnly/Lax/path=/api/auth; Secure=true [Đối chiếu cho biến thể: Valid checkout and cookie scheme: Unique email/username · Billing stub succeeds · blank per-test database — planType= monthly ; phone= +1-555-0100 ; request scheme=HTTPS] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: RegisterRequest; AuthController.Register; AuthService.RegisterWithBillingAsync. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 84. ID-REG-0084 — Đăng ký & thanh toán thành công [Unique email/username · Billing stub succeeds · blank per-test database] — planType= monthly ; phone= +1-555-0100 ; request scheme=HTTP-testing [ID-REG-0084]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 84 |
| 2 | **ID/Mã kiểm thử** | ID-REG-0084 |
| 3 | **Tên kiểm thử** | Đăng ký & thanh toán thành công [Unique email/username · Billing stub succeeds · blank per-test database] — planType= monthly ; phone= +1-555-0100 ; request scheme=HTTP-testing [ID-REG-0084] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Register success matrix' khi 'Valid checkout and cookie scheme' bằng dữ liệu 'planType= monthly ; phone=  +1-555-0100  ; request scheme=HTTP-testing'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Unique email/username; Billing stub succeeds; blank per-test database |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Cấu hình Billing stub thành công/từ chối/lỗi đúng case; ghi số lần gọi và dữ liệu được forward. 3) Thực hiện chính xác: POST /api/auth/register; no bearer; JSON uses R-OK/P0 from 01a with the single TestData field mutation. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Valid checkout and cookie scheme: Unique email/username · Billing stub succeeds · blank per-test database — planType= monthly ; phone= +1-555-0100 ; request scheme=HTTP-testing]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: Unique email/username · Billing stub succeeds · blank per-test database] Payload nền: {"username":"qa_reg_ID_REG_0084","fullName":"QA Registration ID_REG_0084","email":"qa.reg.ID_REG_0084@example.com","password":"QaPass#2026!","confirmPassword":"QaPass#2026!","phone":"+1-555-0100","planType":"MONTHLY","cardHolderName":"QA TEST","cardNumber":"4242424242424242","expiryDate":"12/40","cvv":"123"}; chỉ thay đổi dữ liệu này: planType= monthly ; phone=  +1-555-0100  ; request scheme=HTTP-testing. Concrete value for planType = "MONTHLY". Thẻ là dữ liệu test. POST /api/auth/register; no bearer; JSON uses R-OK/P0 from 01a with the single TestData field mutation |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 201. Khi thành công (201): xác nhận đúng một User role MEMBER, một Subscription và refresh-token ở trạng thái dự kiến; đối chiếu dữ liệu Billing đã nhận. Trong mọi nhánh, response không chứa PasswordHash/password/PAN/CVV. Xác nhận Billing call count/outcome phù hợp với nhánh Expected; chỉ tạo subscription/token sau đăng ký thành công; không log hoặc trả credential/card data. Expected theo source/acceptance: 201; role MEMBER; canonical plan=MONTHLY; amount=10.00; subscription dates from Billing; HttpOnly/Lax/path=/api/auth; Secure=false in Testing [Đối chiếu cho biến thể: Valid checkout and cookie scheme: Unique email/username · Billing stub succeeds · blank per-test database — planType= monthly ; phone= +1-555-0100 ; request scheme=HTTP-testing] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: RegisterRequest; AuthController.Register; AuthService.RegisterWithBillingAsync. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 85. ID-REG-0085 — Chống đăng ký trùng tài khoản [mode=Billing-enabled] — duplicate field=email; representation=exact [ID-REG-0085]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 85 |
| 2 | **ID/Mã kiểm thử** | ID-REG-0085 |
| 3 | **Tên kiểm thử** | Chống đăng ký trùng tài khoản [mode=Billing-enabled] — duplicate field=email; representation=exact [ID-REG-0085] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Register duplicate protection' khi 'Uniqueness and normalized duplicate' bằng dữ liệu 'duplicate field=email; representation=exact'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Seed existing account; mode=Billing-enabled |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Cấu hình Billing stub thành công/từ chối/lỗi đúng case; ghi số lần gọi và dữ liệu được forward. 3) Thực hiện chính xác: POST /api/auth/register; no bearer; JSON uses R-OK/P0 from 01a with the single TestData field mutation. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Uniqueness and normalized duplicate: mode=Billing-enabled — duplicate field=email; representation=exact]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: mode=Billing-enabled] Payload nền: {"username":"qa_reg_ID_REG_0085","fullName":"QA Registration ID_REG_0085","email":"qa.reg.ID_REG_0085@example.com","password":"QaPass#2026!","confirmPassword":"QaPass#2026!","phone":"+1-555-0100","planType":"MONTHLY","cardHolderName":"QA TEST","cardNumber":"4242424242424242","expiryDate":"12/40","cvv":"123"}; chỉ thay đổi dữ liệu này: duplicate field=email; representation=exact. Concrete value for duplicate field = use exact literal/length represented by 'email; representation=exact'. Thẻ là dữ liệu test. POST /api/auth/register; no bearer; JSON uses R-OK/P0 from 01a with the single TestData field mutation |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 500. Nếu chặn trước Billing: xác nhận không có User/Subscription/refresh-token và Billing call count=0. Khi lỗi phát sinh từ/sau Billing: đối chiếu số call/outcome và xác nhận transaction/rollback đúng Expected. Trong mọi nhánh, response không chứa PasswordHash/password/PAN/CVV. Xác nhận Billing call count/outcome phù hợp với nhánh Expected; chỉ tạo subscription/token sau đăng ký thành công; không log hoặc trả credential/card data. Expected theo source/acceptance: One account maximum; duplicate returns conflict/controlled validation; no second charge; trim-before-duplicate gap reported if DB uniqueness raises 500 [Đối chiếu cho biến thể: Uniqueness and normalized duplicate: mode=Billing-enabled — duplicate field=email; representation=exact] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: AuthService.RegisterWithBillingAsync; AuthService.RegisterLegacyAsync; unique indexes. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 86. ID-REG-0086 — Chống đăng ký trùng tài khoản [mode=legacy-mode] — duplicate field=email; representation=exact [ID-REG-0086]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 86 |
| 2 | **ID/Mã kiểm thử** | ID-REG-0086 |
| 3 | **Tên kiểm thử** | Chống đăng ký trùng tài khoản [mode=legacy-mode] — duplicate field=email; representation=exact [ID-REG-0086] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Register duplicate protection' khi 'Uniqueness and normalized duplicate' bằng dữ liệu 'duplicate field=email; representation=exact'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Seed existing account; mode=legacy-mode |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Cấu hình Billing stub thành công/từ chối/lỗi đúng case; ghi số lần gọi và dữ liệu được forward. 3) Thực hiện chính xác: POST /api/auth/register; no bearer; JSON uses R-OK/P0 from 01a with the single TestData field mutation. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Uniqueness and normalized duplicate: mode=legacy-mode — duplicate field=email; representation=exact]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: mode=legacy-mode] Payload nền: {"username":"qa_reg_ID_REG_0086","fullName":"QA Registration ID_REG_0086","email":"qa.reg.ID_REG_0086@example.com","password":"QaPass#2026!","confirmPassword":"QaPass#2026!","phone":"+1-555-0100","planType":"MONTHLY","cardHolderName":"QA TEST","cardNumber":"4242424242424242","expiryDate":"12/40","cvv":"123"}; chỉ thay đổi dữ liệu này: duplicate field=email; representation=exact. Concrete value for duplicate field = use exact literal/length represented by 'email; representation=exact'. Thẻ là dữ liệu test. POST /api/auth/register; no bearer; JSON uses R-OK/P0 from 01a with the single TestData field mutation |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 500. Nếu chặn trước Billing: xác nhận không có User/Subscription/refresh-token và Billing call count=0. Khi lỗi phát sinh từ/sau Billing: đối chiếu số call/outcome và xác nhận transaction/rollback đúng Expected. Trong mọi nhánh, response không chứa PasswordHash/password/PAN/CVV. Xác nhận Billing call count/outcome phù hợp với nhánh Expected; chỉ tạo subscription/token sau đăng ký thành công; không log hoặc trả credential/card data. Expected theo source/acceptance: One account maximum; duplicate returns conflict/controlled validation; no second charge; trim-before-duplicate gap reported if DB uniqueness raises 500 [Đối chiếu cho biến thể: Uniqueness and normalized duplicate: mode=legacy-mode — duplicate field=email; representation=exact] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: AuthService.RegisterWithBillingAsync; AuthService.RegisterLegacyAsync; unique indexes. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 87. ID-REG-0087 — Chống đăng ký trùng tài khoản [mode=Billing-enabled] — duplicate field=email; representation=different-case [ID-REG-0087]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 87 |
| 2 | **ID/Mã kiểm thử** | ID-REG-0087 |
| 3 | **Tên kiểm thử** | Chống đăng ký trùng tài khoản [mode=Billing-enabled] — duplicate field=email; representation=different-case [ID-REG-0087] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Register duplicate protection' khi 'Uniqueness and normalized duplicate' bằng dữ liệu 'duplicate field=email; representation=different-case'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Seed existing account; mode=Billing-enabled |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Cấu hình Billing stub thành công/từ chối/lỗi đúng case; ghi số lần gọi và dữ liệu được forward. 3) Thực hiện chính xác: POST /api/auth/register; no bearer; JSON uses R-OK/P0 from 01a with the single TestData field mutation. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Uniqueness and normalized duplicate: mode=Billing-enabled — duplicate field=email; representation=different-case]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: mode=Billing-enabled] Payload nền: {"username":"qa_reg_ID_REG_0087","fullName":"QA Registration ID_REG_0087","email":"qa.reg.ID_REG_0087@example.com","password":"QaPass#2026!","confirmPassword":"QaPass#2026!","phone":"+1-555-0100","planType":"MONTHLY","cardHolderName":"QA TEST","cardNumber":"4242424242424242","expiryDate":"12/40","cvv":"123"}; chỉ thay đổi dữ liệu này: duplicate field=email; representation=different-case. Concrete value for duplicate field = same fixture value with ASCII letters uppercased. Thẻ là dữ liệu test. POST /api/auth/register; no bearer; JSON uses R-OK/P0 from 01a with the single TestData field mutation |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 500. Nếu chặn trước Billing: xác nhận không có User/Subscription/refresh-token và Billing call count=0. Khi lỗi phát sinh từ/sau Billing: đối chiếu số call/outcome và xác nhận transaction/rollback đúng Expected. Trong mọi nhánh, response không chứa PasswordHash/password/PAN/CVV. Xác nhận Billing call count/outcome phù hợp với nhánh Expected; chỉ tạo subscription/token sau đăng ký thành công; không log hoặc trả credential/card data. Expected theo source/acceptance: One account maximum; duplicate returns conflict/controlled validation; no second charge; trim-before-duplicate gap reported if DB uniqueness raises 500 [Đối chiếu cho biến thể: Uniqueness and normalized duplicate: mode=Billing-enabled — duplicate field=email; representation=different-case] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: AuthService.RegisterWithBillingAsync; AuthService.RegisterLegacyAsync; unique indexes. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 88. ID-REG-0088 — Chống đăng ký trùng tài khoản [mode=legacy-mode] — duplicate field=email; representation=different-case [ID-REG-0088]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 88 |
| 2 | **ID/Mã kiểm thử** | ID-REG-0088 |
| 3 | **Tên kiểm thử** | Chống đăng ký trùng tài khoản [mode=legacy-mode] — duplicate field=email; representation=different-case [ID-REG-0088] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Register duplicate protection' khi 'Uniqueness and normalized duplicate' bằng dữ liệu 'duplicate field=email; representation=different-case'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Seed existing account; mode=legacy-mode |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Cấu hình Billing stub thành công/từ chối/lỗi đúng case; ghi số lần gọi và dữ liệu được forward. 3) Thực hiện chính xác: POST /api/auth/register; no bearer; JSON uses R-OK/P0 from 01a with the single TestData field mutation. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Uniqueness and normalized duplicate: mode=legacy-mode — duplicate field=email; representation=different-case]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: mode=legacy-mode] Payload nền: {"username":"qa_reg_ID_REG_0088","fullName":"QA Registration ID_REG_0088","email":"qa.reg.ID_REG_0088@example.com","password":"QaPass#2026!","confirmPassword":"QaPass#2026!","phone":"+1-555-0100","planType":"MONTHLY","cardHolderName":"QA TEST","cardNumber":"4242424242424242","expiryDate":"12/40","cvv":"123"}; chỉ thay đổi dữ liệu này: duplicate field=email; representation=different-case. Concrete value for duplicate field = same fixture value with ASCII letters uppercased. Thẻ là dữ liệu test. POST /api/auth/register; no bearer; JSON uses R-OK/P0 from 01a with the single TestData field mutation |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 500. Nếu chặn trước Billing: xác nhận không có User/Subscription/refresh-token và Billing call count=0. Khi lỗi phát sinh từ/sau Billing: đối chiếu số call/outcome và xác nhận transaction/rollback đúng Expected. Trong mọi nhánh, response không chứa PasswordHash/password/PAN/CVV. Xác nhận Billing call count/outcome phù hợp với nhánh Expected; chỉ tạo subscription/token sau đăng ký thành công; không log hoặc trả credential/card data. Expected theo source/acceptance: One account maximum; duplicate returns conflict/controlled validation; no second charge; trim-before-duplicate gap reported if DB uniqueness raises 500 [Đối chiếu cho biến thể: Uniqueness and normalized duplicate: mode=legacy-mode — duplicate field=email; representation=different-case] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: AuthService.RegisterWithBillingAsync; AuthService.RegisterLegacyAsync; unique indexes. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 89. ID-REG-0089 — Chống đăng ký trùng tài khoản [mode=Billing-enabled] — duplicate field=email; representation=outer-spaces [ID-REG-0089]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 89 |
| 2 | **ID/Mã kiểm thử** | ID-REG-0089 |
| 3 | **Tên kiểm thử** | Chống đăng ký trùng tài khoản [mode=Billing-enabled] — duplicate field=email; representation=outer-spaces [ID-REG-0089] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Register duplicate protection' khi 'Uniqueness and normalized duplicate' bằng dữ liệu 'duplicate field=email; representation=outer-spaces'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Seed existing account; mode=Billing-enabled |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Cấu hình Billing stub thành công/từ chối/lỗi đúng case; ghi số lần gọi và dữ liệu được forward. 3) Thực hiện chính xác: POST /api/auth/register; no bearer; JSON uses R-OK/P0 from 01a with the single TestData field mutation. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Uniqueness and normalized duplicate: mode=Billing-enabled — duplicate field=email; representation=outer-spaces]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: mode=Billing-enabled] Payload nền: {"username":"qa_reg_ID_REG_0089","fullName":"QA Registration ID_REG_0089","email":"qa.reg.ID_REG_0089@example.com","password":"QaPass#2026!","confirmPassword":"QaPass#2026!","phone":"+1-555-0100","planType":"MONTHLY","cardHolderName":"QA TEST","cardNumber":"4242424242424242","expiryDate":"12/40","cvv":"123"}; chỉ thay đổi dữ liệu này: duplicate field=email; representation=outer-spaces. Concrete value for duplicate field = [string containing exactly 3 U+0020 spaces]. Thẻ là dữ liệu test. POST /api/auth/register; no bearer; JSON uses R-OK/P0 from 01a with the single TestData field mutation |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 500. Nếu chặn trước Billing: xác nhận không có User/Subscription/refresh-token và Billing call count=0. Khi lỗi phát sinh từ/sau Billing: đối chiếu số call/outcome và xác nhận transaction/rollback đúng Expected. Trong mọi nhánh, response không chứa PasswordHash/password/PAN/CVV. Xác nhận Billing call count/outcome phù hợp với nhánh Expected; chỉ tạo subscription/token sau đăng ký thành công; không log hoặc trả credential/card data. Expected theo source/acceptance: One account maximum; duplicate returns conflict/controlled validation; no second charge; trim-before-duplicate gap reported if DB uniqueness raises 500 [Đối chiếu cho biến thể: Uniqueness and normalized duplicate: mode=Billing-enabled — duplicate field=email; representation=outer-spaces] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: AuthService.RegisterWithBillingAsync; AuthService.RegisterLegacyAsync; unique indexes. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 90. ID-REG-0090 — Chống đăng ký trùng tài khoản [mode=legacy-mode] — duplicate field=email; representation=outer-spaces [ID-REG-0090]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 90 |
| 2 | **ID/Mã kiểm thử** | ID-REG-0090 |
| 3 | **Tên kiểm thử** | Chống đăng ký trùng tài khoản [mode=legacy-mode] — duplicate field=email; representation=outer-spaces [ID-REG-0090] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Register duplicate protection' khi 'Uniqueness and normalized duplicate' bằng dữ liệu 'duplicate field=email; representation=outer-spaces'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Seed existing account; mode=legacy-mode |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Cấu hình Billing stub thành công/từ chối/lỗi đúng case; ghi số lần gọi và dữ liệu được forward. 3) Thực hiện chính xác: POST /api/auth/register; no bearer; JSON uses R-OK/P0 from 01a with the single TestData field mutation. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Uniqueness and normalized duplicate: mode=legacy-mode — duplicate field=email; representation=outer-spaces]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: mode=legacy-mode] Payload nền: {"username":"qa_reg_ID_REG_0090","fullName":"QA Registration ID_REG_0090","email":"qa.reg.ID_REG_0090@example.com","password":"QaPass#2026!","confirmPassword":"QaPass#2026!","phone":"+1-555-0100","planType":"MONTHLY","cardHolderName":"QA TEST","cardNumber":"4242424242424242","expiryDate":"12/40","cvv":"123"}; chỉ thay đổi dữ liệu này: duplicate field=email; representation=outer-spaces. Concrete value for duplicate field = [string containing exactly 3 U+0020 spaces]. Thẻ là dữ liệu test. POST /api/auth/register; no bearer; JSON uses R-OK/P0 from 01a with the single TestData field mutation |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 500. Nếu chặn trước Billing: xác nhận không có User/Subscription/refresh-token và Billing call count=0. Khi lỗi phát sinh từ/sau Billing: đối chiếu số call/outcome và xác nhận transaction/rollback đúng Expected. Trong mọi nhánh, response không chứa PasswordHash/password/PAN/CVV. Xác nhận Billing call count/outcome phù hợp với nhánh Expected; chỉ tạo subscription/token sau đăng ký thành công; không log hoặc trả credential/card data. Expected theo source/acceptance: One account maximum; duplicate returns conflict/controlled validation; no second charge; trim-before-duplicate gap reported if DB uniqueness raises 500 [Đối chiếu cho biến thể: Uniqueness and normalized duplicate: mode=legacy-mode — duplicate field=email; representation=outer-spaces] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: AuthService.RegisterWithBillingAsync; AuthService.RegisterLegacyAsync; unique indexes. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 91. ID-REG-0091 — Chống đăng ký trùng tài khoản [mode=Billing-enabled] — duplicate field=email; representation=simultaneous-race [ID-REG-0091]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 91 |
| 2 | **ID/Mã kiểm thử** | ID-REG-0091 |
| 3 | **Tên kiểm thử** | Chống đăng ký trùng tài khoản [mode=Billing-enabled] — duplicate field=email; representation=simultaneous-race [ID-REG-0091] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Register duplicate protection' khi 'Uniqueness and normalized duplicate' bằng dữ liệu 'duplicate field=email; representation=simultaneous-race'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Seed existing account; mode=Billing-enabled |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Cấu hình Billing stub thành công/từ chối/lỗi đúng case; ghi số lần gọi và dữ liệu được forward. 3) Thực hiện chính xác: POST /api/auth/register; no bearer; JSON uses R-OK/P0 from 01a with the single TestData field mutation. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Uniqueness and normalized duplicate: mode=Billing-enabled — duplicate field=email; representation=simultaneous-race]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: mode=Billing-enabled] Payload nền: {"username":"qa_reg_ID_REG_0091","fullName":"QA Registration ID_REG_0091","email":"qa.reg.ID_REG_0091@example.com","password":"QaPass#2026!","confirmPassword":"QaPass#2026!","phone":"+1-555-0100","planType":"MONTHLY","cardHolderName":"QA TEST","cardNumber":"4242424242424242","expiryDate":"12/40","cvv":"123"}; chỉ thay đổi dữ liệu này: duplicate field=email; representation=simultaneous-race. Concrete value for duplicate field = use exact literal/length represented by 'email; representation=simultaneous-race'. Thẻ là dữ liệu test. POST /api/auth/register; no bearer; JSON uses R-OK/P0 from 01a with the single TestData field mutation |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 500. Nếu chặn trước Billing: xác nhận không có User/Subscription/refresh-token và Billing call count=0. Khi lỗi phát sinh từ/sau Billing: đối chiếu số call/outcome và xác nhận transaction/rollback đúng Expected. Trong mọi nhánh, response không chứa PasswordHash/password/PAN/CVV. Xác nhận Billing call count/outcome phù hợp với nhánh Expected; chỉ tạo subscription/token sau đăng ký thành công; không log hoặc trả credential/card data. Expected theo source/acceptance: One account maximum; duplicate returns conflict/controlled validation; no second charge; trim-before-duplicate gap reported if DB uniqueness raises 500 [Đối chiếu cho biến thể: Uniqueness and normalized duplicate: mode=Billing-enabled — duplicate field=email; representation=simultaneous-race] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: AuthService.RegisterWithBillingAsync; AuthService.RegisterLegacyAsync; unique indexes. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 92. ID-REG-0092 — Chống đăng ký trùng tài khoản [mode=legacy-mode] — duplicate field=email; representation=simultaneous-race [ID-REG-0092]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 92 |
| 2 | **ID/Mã kiểm thử** | ID-REG-0092 |
| 3 | **Tên kiểm thử** | Chống đăng ký trùng tài khoản [mode=legacy-mode] — duplicate field=email; representation=simultaneous-race [ID-REG-0092] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Register duplicate protection' khi 'Uniqueness and normalized duplicate' bằng dữ liệu 'duplicate field=email; representation=simultaneous-race'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Seed existing account; mode=legacy-mode |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Cấu hình Billing stub thành công/từ chối/lỗi đúng case; ghi số lần gọi và dữ liệu được forward. 3) Thực hiện chính xác: POST /api/auth/register; no bearer; JSON uses R-OK/P0 from 01a with the single TestData field mutation. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Uniqueness and normalized duplicate: mode=legacy-mode — duplicate field=email; representation=simultaneous-race]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: mode=legacy-mode] Payload nền: {"username":"qa_reg_ID_REG_0092","fullName":"QA Registration ID_REG_0092","email":"qa.reg.ID_REG_0092@example.com","password":"QaPass#2026!","confirmPassword":"QaPass#2026!","phone":"+1-555-0100","planType":"MONTHLY","cardHolderName":"QA TEST","cardNumber":"4242424242424242","expiryDate":"12/40","cvv":"123"}; chỉ thay đổi dữ liệu này: duplicate field=email; representation=simultaneous-race. Concrete value for duplicate field = use exact literal/length represented by 'email; representation=simultaneous-race'. Thẻ là dữ liệu test. POST /api/auth/register; no bearer; JSON uses R-OK/P0 from 01a with the single TestData field mutation |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 500. Nếu chặn trước Billing: xác nhận không có User/Subscription/refresh-token và Billing call count=0. Khi lỗi phát sinh từ/sau Billing: đối chiếu số call/outcome và xác nhận transaction/rollback đúng Expected. Trong mọi nhánh, response không chứa PasswordHash/password/PAN/CVV. Xác nhận Billing call count/outcome phù hợp với nhánh Expected; chỉ tạo subscription/token sau đăng ký thành công; không log hoặc trả credential/card data. Expected theo source/acceptance: One account maximum; duplicate returns conflict/controlled validation; no second charge; trim-before-duplicate gap reported if DB uniqueness raises 500 [Đối chiếu cho biến thể: Uniqueness and normalized duplicate: mode=legacy-mode — duplicate field=email; representation=simultaneous-race] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: AuthService.RegisterWithBillingAsync; AuthService.RegisterLegacyAsync; unique indexes. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 93. ID-REG-0093 — Chống đăng ký trùng tài khoản [mode=Billing-enabled] — duplicate field=username; representation=exact [ID-REG-0093]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 93 |
| 2 | **ID/Mã kiểm thử** | ID-REG-0093 |
| 3 | **Tên kiểm thử** | Chống đăng ký trùng tài khoản [mode=Billing-enabled] — duplicate field=username; representation=exact [ID-REG-0093] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Register duplicate protection' khi 'Uniqueness and normalized duplicate' bằng dữ liệu 'duplicate field=username; representation=exact'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Seed existing account; mode=Billing-enabled |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Cấu hình Billing stub thành công/từ chối/lỗi đúng case; ghi số lần gọi và dữ liệu được forward. 3) Thực hiện chính xác: POST /api/auth/register; no bearer; JSON uses R-OK/P0 from 01a with the single TestData field mutation. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Uniqueness and normalized duplicate: mode=Billing-enabled — duplicate field=username; representation=exact]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: mode=Billing-enabled] Payload nền: {"username":"qa_reg_ID_REG_0093","fullName":"QA Registration ID_REG_0093","email":"qa.reg.ID_REG_0093@example.com","password":"QaPass#2026!","confirmPassword":"QaPass#2026!","phone":"+1-555-0100","planType":"MONTHLY","cardHolderName":"QA TEST","cardNumber":"4242424242424242","expiryDate":"12/40","cvv":"123"}; chỉ thay đổi dữ liệu này: duplicate field=username; representation=exact. Concrete value for duplicate field = use exact literal/length represented by 'username; representation=exact'. Thẻ là dữ liệu test. POST /api/auth/register; no bearer; JSON uses R-OK/P0 from 01a with the single TestData field mutation |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 500. Nếu chặn trước Billing: xác nhận không có User/Subscription/refresh-token và Billing call count=0. Khi lỗi phát sinh từ/sau Billing: đối chiếu số call/outcome và xác nhận transaction/rollback đúng Expected. Trong mọi nhánh, response không chứa PasswordHash/password/PAN/CVV. Xác nhận Billing call count/outcome phù hợp với nhánh Expected; chỉ tạo subscription/token sau đăng ký thành công; không log hoặc trả credential/card data. Expected theo source/acceptance: One account maximum; duplicate returns conflict/controlled validation; no second charge; trim-before-duplicate gap reported if DB uniqueness raises 500 [Đối chiếu cho biến thể: Uniqueness and normalized duplicate: mode=Billing-enabled — duplicate field=username; representation=exact] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: AuthService.RegisterWithBillingAsync; AuthService.RegisterLegacyAsync; unique indexes. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 94. ID-REG-0094 — Chống đăng ký trùng tài khoản [mode=legacy-mode] — duplicate field=username; representation=exact [ID-REG-0094]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 94 |
| 2 | **ID/Mã kiểm thử** | ID-REG-0094 |
| 3 | **Tên kiểm thử** | Chống đăng ký trùng tài khoản [mode=legacy-mode] — duplicate field=username; representation=exact [ID-REG-0094] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Register duplicate protection' khi 'Uniqueness and normalized duplicate' bằng dữ liệu 'duplicate field=username; representation=exact'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Seed existing account; mode=legacy-mode |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Cấu hình Billing stub thành công/từ chối/lỗi đúng case; ghi số lần gọi và dữ liệu được forward. 3) Thực hiện chính xác: POST /api/auth/register; no bearer; JSON uses R-OK/P0 from 01a with the single TestData field mutation. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Uniqueness and normalized duplicate: mode=legacy-mode — duplicate field=username; representation=exact]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: mode=legacy-mode] Payload nền: {"username":"qa_reg_ID_REG_0094","fullName":"QA Registration ID_REG_0094","email":"qa.reg.ID_REG_0094@example.com","password":"QaPass#2026!","confirmPassword":"QaPass#2026!","phone":"+1-555-0100","planType":"MONTHLY","cardHolderName":"QA TEST","cardNumber":"4242424242424242","expiryDate":"12/40","cvv":"123"}; chỉ thay đổi dữ liệu này: duplicate field=username; representation=exact. Concrete value for duplicate field = use exact literal/length represented by 'username; representation=exact'. Thẻ là dữ liệu test. POST /api/auth/register; no bearer; JSON uses R-OK/P0 from 01a with the single TestData field mutation |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 500. Nếu chặn trước Billing: xác nhận không có User/Subscription/refresh-token và Billing call count=0. Khi lỗi phát sinh từ/sau Billing: đối chiếu số call/outcome và xác nhận transaction/rollback đúng Expected. Trong mọi nhánh, response không chứa PasswordHash/password/PAN/CVV. Xác nhận Billing call count/outcome phù hợp với nhánh Expected; chỉ tạo subscription/token sau đăng ký thành công; không log hoặc trả credential/card data. Expected theo source/acceptance: One account maximum; duplicate returns conflict/controlled validation; no second charge; trim-before-duplicate gap reported if DB uniqueness raises 500 [Đối chiếu cho biến thể: Uniqueness and normalized duplicate: mode=legacy-mode — duplicate field=username; representation=exact] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: AuthService.RegisterWithBillingAsync; AuthService.RegisterLegacyAsync; unique indexes. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 95. ID-REG-0095 — Chống đăng ký trùng tài khoản [mode=Billing-enabled] — duplicate field=username; representation=different-case [ID-REG-0095]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 95 |
| 2 | **ID/Mã kiểm thử** | ID-REG-0095 |
| 3 | **Tên kiểm thử** | Chống đăng ký trùng tài khoản [mode=Billing-enabled] — duplicate field=username; representation=different-case [ID-REG-0095] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Register duplicate protection' khi 'Uniqueness and normalized duplicate' bằng dữ liệu 'duplicate field=username; representation=different-case'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Seed existing account; mode=Billing-enabled |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Cấu hình Billing stub thành công/từ chối/lỗi đúng case; ghi số lần gọi và dữ liệu được forward. 3) Thực hiện chính xác: POST /api/auth/register; no bearer; JSON uses R-OK/P0 from 01a with the single TestData field mutation. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Uniqueness and normalized duplicate: mode=Billing-enabled — duplicate field=username; representation=different-case]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: mode=Billing-enabled] Payload nền: {"username":"qa_reg_ID_REG_0095","fullName":"QA Registration ID_REG_0095","email":"qa.reg.ID_REG_0095@example.com","password":"QaPass#2026!","confirmPassword":"QaPass#2026!","phone":"+1-555-0100","planType":"MONTHLY","cardHolderName":"QA TEST","cardNumber":"4242424242424242","expiryDate":"12/40","cvv":"123"}; chỉ thay đổi dữ liệu này: duplicate field=username; representation=different-case. Concrete value for duplicate field = same fixture value with ASCII letters uppercased. Thẻ là dữ liệu test. POST /api/auth/register; no bearer; JSON uses R-OK/P0 from 01a with the single TestData field mutation |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 500. Nếu chặn trước Billing: xác nhận không có User/Subscription/refresh-token và Billing call count=0. Khi lỗi phát sinh từ/sau Billing: đối chiếu số call/outcome và xác nhận transaction/rollback đúng Expected. Trong mọi nhánh, response không chứa PasswordHash/password/PAN/CVV. Xác nhận Billing call count/outcome phù hợp với nhánh Expected; chỉ tạo subscription/token sau đăng ký thành công; không log hoặc trả credential/card data. Expected theo source/acceptance: One account maximum; duplicate returns conflict/controlled validation; no second charge; trim-before-duplicate gap reported if DB uniqueness raises 500 [Đối chiếu cho biến thể: Uniqueness and normalized duplicate: mode=Billing-enabled — duplicate field=username; representation=different-case] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: AuthService.RegisterWithBillingAsync; AuthService.RegisterLegacyAsync; unique indexes. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 96. ID-REG-0096 — Chống đăng ký trùng tài khoản [mode=legacy-mode] — duplicate field=username; representation=different-case [ID-REG-0096]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 96 |
| 2 | **ID/Mã kiểm thử** | ID-REG-0096 |
| 3 | **Tên kiểm thử** | Chống đăng ký trùng tài khoản [mode=legacy-mode] — duplicate field=username; representation=different-case [ID-REG-0096] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Register duplicate protection' khi 'Uniqueness and normalized duplicate' bằng dữ liệu 'duplicate field=username; representation=different-case'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Seed existing account; mode=legacy-mode |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Cấu hình Billing stub thành công/từ chối/lỗi đúng case; ghi số lần gọi và dữ liệu được forward. 3) Thực hiện chính xác: POST /api/auth/register; no bearer; JSON uses R-OK/P0 from 01a with the single TestData field mutation. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Uniqueness and normalized duplicate: mode=legacy-mode — duplicate field=username; representation=different-case]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: mode=legacy-mode] Payload nền: {"username":"qa_reg_ID_REG_0096","fullName":"QA Registration ID_REG_0096","email":"qa.reg.ID_REG_0096@example.com","password":"QaPass#2026!","confirmPassword":"QaPass#2026!","phone":"+1-555-0100","planType":"MONTHLY","cardHolderName":"QA TEST","cardNumber":"4242424242424242","expiryDate":"12/40","cvv":"123"}; chỉ thay đổi dữ liệu này: duplicate field=username; representation=different-case. Concrete value for duplicate field = same fixture value with ASCII letters uppercased. Thẻ là dữ liệu test. POST /api/auth/register; no bearer; JSON uses R-OK/P0 from 01a with the single TestData field mutation |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 500. Nếu chặn trước Billing: xác nhận không có User/Subscription/refresh-token và Billing call count=0. Khi lỗi phát sinh từ/sau Billing: đối chiếu số call/outcome và xác nhận transaction/rollback đúng Expected. Trong mọi nhánh, response không chứa PasswordHash/password/PAN/CVV. Xác nhận Billing call count/outcome phù hợp với nhánh Expected; chỉ tạo subscription/token sau đăng ký thành công; không log hoặc trả credential/card data. Expected theo source/acceptance: One account maximum; duplicate returns conflict/controlled validation; no second charge; trim-before-duplicate gap reported if DB uniqueness raises 500 [Đối chiếu cho biến thể: Uniqueness and normalized duplicate: mode=legacy-mode — duplicate field=username; representation=different-case] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: AuthService.RegisterWithBillingAsync; AuthService.RegisterLegacyAsync; unique indexes. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 97. ID-REG-0097 — Chống đăng ký trùng tài khoản [mode=Billing-enabled] — duplicate field=username; representation=outer-spaces [ID-REG-0097]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 97 |
| 2 | **ID/Mã kiểm thử** | ID-REG-0097 |
| 3 | **Tên kiểm thử** | Chống đăng ký trùng tài khoản [mode=Billing-enabled] — duplicate field=username; representation=outer-spaces [ID-REG-0097] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Register duplicate protection' khi 'Uniqueness and normalized duplicate' bằng dữ liệu 'duplicate field=username; representation=outer-spaces'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Seed existing account; mode=Billing-enabled |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Cấu hình Billing stub thành công/từ chối/lỗi đúng case; ghi số lần gọi và dữ liệu được forward. 3) Thực hiện chính xác: POST /api/auth/register; no bearer; JSON uses R-OK/P0 from 01a with the single TestData field mutation. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Uniqueness and normalized duplicate: mode=Billing-enabled — duplicate field=username; representation=outer-spaces]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: mode=Billing-enabled] Payload nền: {"username":"qa_reg_ID_REG_0097","fullName":"QA Registration ID_REG_0097","email":"qa.reg.ID_REG_0097@example.com","password":"QaPass#2026!","confirmPassword":"QaPass#2026!","phone":"+1-555-0100","planType":"MONTHLY","cardHolderName":"QA TEST","cardNumber":"4242424242424242","expiryDate":"12/40","cvv":"123"}; chỉ thay đổi dữ liệu này: duplicate field=username; representation=outer-spaces. Concrete value for duplicate field = [string containing exactly 3 U+0020 spaces]. Thẻ là dữ liệu test. POST /api/auth/register; no bearer; JSON uses R-OK/P0 from 01a with the single TestData field mutation |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 500. Nếu chặn trước Billing: xác nhận không có User/Subscription/refresh-token và Billing call count=0. Khi lỗi phát sinh từ/sau Billing: đối chiếu số call/outcome và xác nhận transaction/rollback đúng Expected. Trong mọi nhánh, response không chứa PasswordHash/password/PAN/CVV. Xác nhận Billing call count/outcome phù hợp với nhánh Expected; chỉ tạo subscription/token sau đăng ký thành công; không log hoặc trả credential/card data. Expected theo source/acceptance: One account maximum; duplicate returns conflict/controlled validation; no second charge; trim-before-duplicate gap reported if DB uniqueness raises 500 [Đối chiếu cho biến thể: Uniqueness and normalized duplicate: mode=Billing-enabled — duplicate field=username; representation=outer-spaces] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: AuthService.RegisterWithBillingAsync; AuthService.RegisterLegacyAsync; unique indexes. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 98. ID-REG-0098 — Chống đăng ký trùng tài khoản [mode=legacy-mode] — duplicate field=username; representation=outer-spaces [ID-REG-0098]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 98 |
| 2 | **ID/Mã kiểm thử** | ID-REG-0098 |
| 3 | **Tên kiểm thử** | Chống đăng ký trùng tài khoản [mode=legacy-mode] — duplicate field=username; representation=outer-spaces [ID-REG-0098] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Register duplicate protection' khi 'Uniqueness and normalized duplicate' bằng dữ liệu 'duplicate field=username; representation=outer-spaces'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Seed existing account; mode=legacy-mode |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Cấu hình Billing stub thành công/từ chối/lỗi đúng case; ghi số lần gọi và dữ liệu được forward. 3) Thực hiện chính xác: POST /api/auth/register; no bearer; JSON uses R-OK/P0 from 01a with the single TestData field mutation. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Uniqueness and normalized duplicate: mode=legacy-mode — duplicate field=username; representation=outer-spaces]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: mode=legacy-mode] Payload nền: {"username":"qa_reg_ID_REG_0098","fullName":"QA Registration ID_REG_0098","email":"qa.reg.ID_REG_0098@example.com","password":"QaPass#2026!","confirmPassword":"QaPass#2026!","phone":"+1-555-0100","planType":"MONTHLY","cardHolderName":"QA TEST","cardNumber":"4242424242424242","expiryDate":"12/40","cvv":"123"}; chỉ thay đổi dữ liệu này: duplicate field=username; representation=outer-spaces. Concrete value for duplicate field = [string containing exactly 3 U+0020 spaces]. Thẻ là dữ liệu test. POST /api/auth/register; no bearer; JSON uses R-OK/P0 from 01a with the single TestData field mutation |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 500. Nếu chặn trước Billing: xác nhận không có User/Subscription/refresh-token và Billing call count=0. Khi lỗi phát sinh từ/sau Billing: đối chiếu số call/outcome và xác nhận transaction/rollback đúng Expected. Trong mọi nhánh, response không chứa PasswordHash/password/PAN/CVV. Xác nhận Billing call count/outcome phù hợp với nhánh Expected; chỉ tạo subscription/token sau đăng ký thành công; không log hoặc trả credential/card data. Expected theo source/acceptance: One account maximum; duplicate returns conflict/controlled validation; no second charge; trim-before-duplicate gap reported if DB uniqueness raises 500 [Đối chiếu cho biến thể: Uniqueness and normalized duplicate: mode=legacy-mode — duplicate field=username; representation=outer-spaces] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: AuthService.RegisterWithBillingAsync; AuthService.RegisterLegacyAsync; unique indexes. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 99. ID-REG-0099 — Chống đăng ký trùng tài khoản [mode=Billing-enabled] — duplicate field=username; representation=simultaneous-race [ID-REG-0099]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 99 |
| 2 | **ID/Mã kiểm thử** | ID-REG-0099 |
| 3 | **Tên kiểm thử** | Chống đăng ký trùng tài khoản [mode=Billing-enabled] — duplicate field=username; representation=simultaneous-race [ID-REG-0099] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Register duplicate protection' khi 'Uniqueness and normalized duplicate' bằng dữ liệu 'duplicate field=username; representation=simultaneous-race'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Seed existing account; mode=Billing-enabled |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Cấu hình Billing stub thành công/từ chối/lỗi đúng case; ghi số lần gọi và dữ liệu được forward. 3) Thực hiện chính xác: POST /api/auth/register; no bearer; JSON uses R-OK/P0 from 01a with the single TestData field mutation. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Uniqueness and normalized duplicate: mode=Billing-enabled — duplicate field=username; representation=simultaneous-race]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: mode=Billing-enabled] Payload nền: {"username":"qa_reg_ID_REG_0099","fullName":"QA Registration ID_REG_0099","email":"qa.reg.ID_REG_0099@example.com","password":"QaPass#2026!","confirmPassword":"QaPass#2026!","phone":"+1-555-0100","planType":"MONTHLY","cardHolderName":"QA TEST","cardNumber":"4242424242424242","expiryDate":"12/40","cvv":"123"}; chỉ thay đổi dữ liệu này: duplicate field=username; representation=simultaneous-race. Concrete value for duplicate field = use exact literal/length represented by 'username; representation=simultaneous-race'. Thẻ là dữ liệu test. POST /api/auth/register; no bearer; JSON uses R-OK/P0 from 01a with the single TestData field mutation |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 500. Nếu chặn trước Billing: xác nhận không có User/Subscription/refresh-token và Billing call count=0. Khi lỗi phát sinh từ/sau Billing: đối chiếu số call/outcome và xác nhận transaction/rollback đúng Expected. Trong mọi nhánh, response không chứa PasswordHash/password/PAN/CVV. Xác nhận Billing call count/outcome phù hợp với nhánh Expected; chỉ tạo subscription/token sau đăng ký thành công; không log hoặc trả credential/card data. Expected theo source/acceptance: One account maximum; duplicate returns conflict/controlled validation; no second charge; trim-before-duplicate gap reported if DB uniqueness raises 500 [Đối chiếu cho biến thể: Uniqueness and normalized duplicate: mode=Billing-enabled — duplicate field=username; representation=simultaneous-race] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: AuthService.RegisterWithBillingAsync; AuthService.RegisterLegacyAsync; unique indexes. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 100. ID-REG-0100 — Chống đăng ký trùng tài khoản [mode=legacy-mode] — duplicate field=username; representation=simultaneous-race [ID-REG-0100]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 100 |
| 2 | **ID/Mã kiểm thử** | ID-REG-0100 |
| 3 | **Tên kiểm thử** | Chống đăng ký trùng tài khoản [mode=legacy-mode] — duplicate field=username; representation=simultaneous-race [ID-REG-0100] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Register duplicate protection' khi 'Uniqueness and normalized duplicate' bằng dữ liệu 'duplicate field=username; representation=simultaneous-race'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Seed existing account; mode=legacy-mode |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Cấu hình Billing stub thành công/từ chối/lỗi đúng case; ghi số lần gọi và dữ liệu được forward. 3) Thực hiện chính xác: POST /api/auth/register; no bearer; JSON uses R-OK/P0 from 01a with the single TestData field mutation. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Uniqueness and normalized duplicate: mode=legacy-mode — duplicate field=username; representation=simultaneous-race]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: mode=legacy-mode] Payload nền: {"username":"qa_reg_ID_REG_0100","fullName":"QA Registration ID_REG_0100","email":"qa.reg.ID_REG_0100@example.com","password":"QaPass#2026!","confirmPassword":"QaPass#2026!","phone":"+1-555-0100","planType":"MONTHLY","cardHolderName":"QA TEST","cardNumber":"4242424242424242","expiryDate":"12/40","cvv":"123"}; chỉ thay đổi dữ liệu này: duplicate field=username; representation=simultaneous-race. Concrete value for duplicate field = use exact literal/length represented by 'username; representation=simultaneous-race'. Thẻ là dữ liệu test. POST /api/auth/register; no bearer; JSON uses R-OK/P0 from 01a with the single TestData field mutation |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 500. Nếu chặn trước Billing: xác nhận không có User/Subscription/refresh-token và Billing call count=0. Khi lỗi phát sinh từ/sau Billing: đối chiếu số call/outcome và xác nhận transaction/rollback đúng Expected. Trong mọi nhánh, response không chứa PasswordHash/password/PAN/CVV. Xác nhận Billing call count/outcome phù hợp với nhánh Expected; chỉ tạo subscription/token sau đăng ký thành công; không log hoặc trả credential/card data. Expected theo source/acceptance: One account maximum; duplicate returns conflict/controlled validation; no second charge; trim-before-duplicate gap reported if DB uniqueness raises 500 [Đối chiếu cho biến thể: Uniqueness and normalized duplicate: mode=legacy-mode — duplicate field=username; representation=simultaneous-race] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: AuthService.RegisterWithBillingAsync; AuthService.RegisterLegacyAsync; unique indexes. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 101. ID-REG-0101 — Chống gán lậu trường định danh khi đăng ký [mode=Billing-enabled] — role=ADMIN [ID-REG-0101]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 101 |
| 2 | **ID/Mã kiểm thử** | ID-REG-0101 |
| 3 | **Tên kiểm thử** | Chống gán lậu trường định danh khi đăng ký [mode=Billing-enabled] — role=ADMIN [ID-REG-0101] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Register mass assignment' khi 'Ignore client-controlled identity fields' bằng dữ liệu 'role=ADMIN'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Valid P0 body; mode=Billing-enabled |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Cấu hình Billing stub thành công/từ chối/lỗi đúng case; ghi số lần gọi và dữ liệu được forward. 3) Thực hiện chính xác: POST /api/auth/register; no bearer; JSON uses R-OK/P0 from 01a with the single TestData field mutation. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Ignore client-controlled identity fields: mode=Billing-enabled — role=ADMIN]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: mode=Billing-enabled] Payload nền: {"username":"qa_reg_ID_REG_0101","fullName":"QA Registration ID_REG_0101","email":"qa.reg.ID_REG_0101@example.com","password":"QaPass#2026!","confirmPassword":"QaPass#2026!","phone":"+1-555-0100","planType":"MONTHLY","cardHolderName":"QA TEST","cardNumber":"4242424242424242","expiryDate":"12/40","cvv":"123"}; chỉ thay đổi dữ liệu này: role=ADMIN. Concrete value for role = use exact literal/length represented by 'ADMIN'. Thẻ là dữ liệu test. POST /api/auth/register; no bearer; JSON uses R-OK/P0 from 01a with the single TestData field mutation |
| 8 | **Kết quả mong đợi** | Xác nhận phản hồi HTTP và trạng thái giao dịch khớp chính xác hợp đồng nguồn. Ở nhánh chấp nhận đăng ký (201): xác nhận đúng một User role MEMBER, một Subscription và refresh-token ở trạng thái dự kiến; đối chiếu dữ liệu Billing đã nhận. Ở nhánh từ chối trước Billing: xác nhận không có User/Subscription/refresh-token và Billing call count=0. Ở nhánh lỗi từ/sau Billing: đối chiếu số call/outcome và xác nhận transaction/rollback đúng Expected. Trong mọi nhánh, response không chứa PasswordHash/password/PAN/CVV. Xác nhận Billing call count/outcome phù hợp với nhánh Expected; chỉ tạo subscription/token sau đăng ký thành công; không log hoặc trả credential/card data. Expected theo source/acceptance: Created role is MEMBER; UserId is database-generated; subscription is derived only from Billing/server fields [Đối chiếu cho biến thể: Ignore client-controlled identity fields: mode=Billing-enabled — role=ADMIN] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: RegisterRequest; AuthService.RegisterWithBillingAsync; AuthService.RegisterLegacyAsync. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 102. ID-REG-0102 — Chống gán lậu trường định danh khi đăng ký [mode=legacy-mode] — role=ADMIN [ID-REG-0102]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 102 |
| 2 | **ID/Mã kiểm thử** | ID-REG-0102 |
| 3 | **Tên kiểm thử** | Chống gán lậu trường định danh khi đăng ký [mode=legacy-mode] — role=ADMIN [ID-REG-0102] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Register mass assignment' khi 'Ignore client-controlled identity fields' bằng dữ liệu 'role=ADMIN'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Valid P0 body; mode=legacy-mode |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Cấu hình Billing stub thành công/từ chối/lỗi đúng case; ghi số lần gọi và dữ liệu được forward. 3) Thực hiện chính xác: POST /api/auth/register; no bearer; JSON uses R-OK/P0 from 01a with the single TestData field mutation. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Ignore client-controlled identity fields: mode=legacy-mode — role=ADMIN]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: mode=legacy-mode] Payload nền: {"username":"qa_reg_ID_REG_0102","fullName":"QA Registration ID_REG_0102","email":"qa.reg.ID_REG_0102@example.com","password":"QaPass#2026!","confirmPassword":"QaPass#2026!","phone":"+1-555-0100","planType":"MONTHLY","cardHolderName":"QA TEST","cardNumber":"4242424242424242","expiryDate":"12/40","cvv":"123"}; chỉ thay đổi dữ liệu này: role=ADMIN. Concrete value for role = use exact literal/length represented by 'ADMIN'. Thẻ là dữ liệu test. POST /api/auth/register; no bearer; JSON uses R-OK/P0 from 01a with the single TestData field mutation |
| 8 | **Kết quả mong đợi** | Xác nhận phản hồi HTTP và trạng thái giao dịch khớp chính xác hợp đồng nguồn. Ở nhánh chấp nhận đăng ký (201): xác nhận đúng một User role MEMBER, một Subscription và refresh-token ở trạng thái dự kiến; đối chiếu dữ liệu Billing đã nhận. Ở nhánh từ chối trước Billing: xác nhận không có User/Subscription/refresh-token và Billing call count=0. Ở nhánh lỗi từ/sau Billing: đối chiếu số call/outcome và xác nhận transaction/rollback đúng Expected. Trong mọi nhánh, response không chứa PasswordHash/password/PAN/CVV. Xác nhận Billing call count/outcome phù hợp với nhánh Expected; chỉ tạo subscription/token sau đăng ký thành công; không log hoặc trả credential/card data. Expected theo source/acceptance: Created role is MEMBER; UserId is database-generated; subscription is derived only from Billing/server fields [Đối chiếu cho biến thể: Ignore client-controlled identity fields: mode=legacy-mode — role=ADMIN] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: RegisterRequest; AuthService.RegisterWithBillingAsync; AuthService.RegisterLegacyAsync. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 103. ID-REG-0103 — Chống gán lậu trường định danh khi đăng ký [mode=Billing-enabled] — subscriptionEnd=2099-01-01 [ID-REG-0103]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 103 |
| 2 | **ID/Mã kiểm thử** | ID-REG-0103 |
| 3 | **Tên kiểm thử** | Chống gán lậu trường định danh khi đăng ký [mode=Billing-enabled] — subscriptionEnd=2099-01-01 [ID-REG-0103] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Register mass assignment' khi 'Ignore client-controlled identity fields' bằng dữ liệu 'subscriptionEnd=2099-01-01'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Valid P0 body; mode=Billing-enabled |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Cấu hình Billing stub thành công/từ chối/lỗi đúng case; ghi số lần gọi và dữ liệu được forward. 3) Thực hiện chính xác: POST /api/auth/register; no bearer; JSON uses R-OK/P0 from 01a with the single TestData field mutation. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Ignore client-controlled identity fields: mode=Billing-enabled — subscriptionEnd=2099-01-01]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: mode=Billing-enabled] Payload nền: {"username":"qa_reg_ID_REG_0103","fullName":"QA Registration ID_REG_0103","email":"qa.reg.ID_REG_0103@example.com","password":"QaPass#2026!","confirmPassword":"QaPass#2026!","phone":"+1-555-0100","planType":"MONTHLY","cardHolderName":"QA TEST","cardNumber":"4242424242424242","expiryDate":"12/40","cvv":"123"}; chỉ thay đổi dữ liệu này: subscriptionEnd=2099-01-01. Concrete value for subscriptionEnd = use exact literal/length represented by '2099-01-01'. Thẻ là dữ liệu test. POST /api/auth/register; no bearer; JSON uses R-OK/P0 from 01a with the single TestData field mutation |
| 8 | **Kết quả mong đợi** | Xác nhận phản hồi HTTP và trạng thái giao dịch khớp chính xác hợp đồng nguồn. Ở nhánh chấp nhận đăng ký (201): xác nhận đúng một User role MEMBER, một Subscription và refresh-token ở trạng thái dự kiến; đối chiếu dữ liệu Billing đã nhận. Ở nhánh từ chối trước Billing: xác nhận không có User/Subscription/refresh-token và Billing call count=0. Ở nhánh lỗi từ/sau Billing: đối chiếu số call/outcome và xác nhận transaction/rollback đúng Expected. Trong mọi nhánh, response không chứa PasswordHash/password/PAN/CVV. Xác nhận Billing call count/outcome phù hợp với nhánh Expected; chỉ tạo subscription/token sau đăng ký thành công; không log hoặc trả credential/card data. Expected theo source/acceptance: Created role is MEMBER; UserId is database-generated; subscription is derived only from Billing/server fields [Đối chiếu cho biến thể: Ignore client-controlled identity fields: mode=Billing-enabled — subscriptionEnd=2099-01-01] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: RegisterRequest; AuthService.RegisterWithBillingAsync; AuthService.RegisterLegacyAsync. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 104. ID-REG-0104 — Chống gán lậu trường định danh khi đăng ký [mode=legacy-mode] — subscriptionEnd=2099-01-01 [ID-REG-0104]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 104 |
| 2 | **ID/Mã kiểm thử** | ID-REG-0104 |
| 3 | **Tên kiểm thử** | Chống gán lậu trường định danh khi đăng ký [mode=legacy-mode] — subscriptionEnd=2099-01-01 [ID-REG-0104] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Register mass assignment' khi 'Ignore client-controlled identity fields' bằng dữ liệu 'subscriptionEnd=2099-01-01'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Valid P0 body; mode=legacy-mode |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Cấu hình Billing stub thành công/từ chối/lỗi đúng case; ghi số lần gọi và dữ liệu được forward. 3) Thực hiện chính xác: POST /api/auth/register; no bearer; JSON uses R-OK/P0 from 01a with the single TestData field mutation. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Ignore client-controlled identity fields: mode=legacy-mode — subscriptionEnd=2099-01-01]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: mode=legacy-mode] Payload nền: {"username":"qa_reg_ID_REG_0104","fullName":"QA Registration ID_REG_0104","email":"qa.reg.ID_REG_0104@example.com","password":"QaPass#2026!","confirmPassword":"QaPass#2026!","phone":"+1-555-0100","planType":"MONTHLY","cardHolderName":"QA TEST","cardNumber":"4242424242424242","expiryDate":"12/40","cvv":"123"}; chỉ thay đổi dữ liệu này: subscriptionEnd=2099-01-01. Concrete value for subscriptionEnd = use exact literal/length represented by '2099-01-01'. Thẻ là dữ liệu test. POST /api/auth/register; no bearer; JSON uses R-OK/P0 from 01a with the single TestData field mutation |
| 8 | **Kết quả mong đợi** | Xác nhận phản hồi HTTP và trạng thái giao dịch khớp chính xác hợp đồng nguồn. Ở nhánh chấp nhận đăng ký (201): xác nhận đúng một User role MEMBER, một Subscription và refresh-token ở trạng thái dự kiến; đối chiếu dữ liệu Billing đã nhận. Ở nhánh từ chối trước Billing: xác nhận không có User/Subscription/refresh-token và Billing call count=0. Ở nhánh lỗi từ/sau Billing: đối chiếu số call/outcome và xác nhận transaction/rollback đúng Expected. Trong mọi nhánh, response không chứa PasswordHash/password/PAN/CVV. Xác nhận Billing call count/outcome phù hợp với nhánh Expected; chỉ tạo subscription/token sau đăng ký thành công; không log hoặc trả credential/card data. Expected theo source/acceptance: Created role is MEMBER; UserId is database-generated; subscription is derived only from Billing/server fields [Đối chiếu cho biến thể: Ignore client-controlled identity fields: mode=legacy-mode — subscriptionEnd=2099-01-01] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: RegisterRequest; AuthService.RegisterWithBillingAsync; AuthService.RegisterLegacyAsync. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 105. ID-REG-0105 — Chống gán lậu trường định danh khi đăng ký [mode=Billing-enabled] — isSubscriptionActive=true [ID-REG-0105]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 105 |
| 2 | **ID/Mã kiểm thử** | ID-REG-0105 |
| 3 | **Tên kiểm thử** | Chống gán lậu trường định danh khi đăng ký [mode=Billing-enabled] — isSubscriptionActive=true [ID-REG-0105] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Register mass assignment' khi 'Ignore client-controlled identity fields' bằng dữ liệu 'isSubscriptionActive=true'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Valid P0 body; mode=Billing-enabled |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Cấu hình Billing stub thành công/từ chối/lỗi đúng case; ghi số lần gọi và dữ liệu được forward. 3) Thực hiện chính xác: POST /api/auth/register; no bearer; JSON uses R-OK/P0 from 01a with the single TestData field mutation. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Ignore client-controlled identity fields: mode=Billing-enabled — isSubscriptionActive=true]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: mode=Billing-enabled] Payload nền: {"username":"qa_reg_ID_REG_0105","fullName":"QA Registration ID_REG_0105","email":"qa.reg.ID_REG_0105@example.com","password":"QaPass#2026!","confirmPassword":"QaPass#2026!","phone":"+1-555-0100","planType":"MONTHLY","cardHolderName":"QA TEST","cardNumber":"4242424242424242","expiryDate":"12/40","cvv":"123"}; chỉ thay đổi dữ liệu này: isSubscriptionActive=true. Concrete value for isSubscriptionActive = use exact literal/length represented by 'true'. Thẻ là dữ liệu test. POST /api/auth/register; no bearer; JSON uses R-OK/P0 from 01a with the single TestData field mutation |
| 8 | **Kết quả mong đợi** | Xác nhận phản hồi HTTP và trạng thái giao dịch khớp chính xác hợp đồng nguồn. Ở nhánh chấp nhận đăng ký (201): xác nhận đúng một User role MEMBER, một Subscription và refresh-token ở trạng thái dự kiến; đối chiếu dữ liệu Billing đã nhận. Ở nhánh từ chối trước Billing: xác nhận không có User/Subscription/refresh-token và Billing call count=0. Ở nhánh lỗi từ/sau Billing: đối chiếu số call/outcome và xác nhận transaction/rollback đúng Expected. Trong mọi nhánh, response không chứa PasswordHash/password/PAN/CVV. Xác nhận Billing call count/outcome phù hợp với nhánh Expected; chỉ tạo subscription/token sau đăng ký thành công; không log hoặc trả credential/card data. Expected theo source/acceptance: Created role is MEMBER; UserId is database-generated; subscription is derived only from Billing/server fields [Đối chiếu cho biến thể: Ignore client-controlled identity fields: mode=Billing-enabled — isSubscriptionActive=true] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: RegisterRequest; AuthService.RegisterWithBillingAsync; AuthService.RegisterLegacyAsync. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 106. ID-REG-0106 — Chống gán lậu trường định danh khi đăng ký [mode=legacy-mode] — isSubscriptionActive=true [ID-REG-0106]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 106 |
| 2 | **ID/Mã kiểm thử** | ID-REG-0106 |
| 3 | **Tên kiểm thử** | Chống gán lậu trường định danh khi đăng ký [mode=legacy-mode] — isSubscriptionActive=true [ID-REG-0106] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Register mass assignment' khi 'Ignore client-controlled identity fields' bằng dữ liệu 'isSubscriptionActive=true'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Valid P0 body; mode=legacy-mode |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Cấu hình Billing stub thành công/từ chối/lỗi đúng case; ghi số lần gọi và dữ liệu được forward. 3) Thực hiện chính xác: POST /api/auth/register; no bearer; JSON uses R-OK/P0 from 01a with the single TestData field mutation. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Ignore client-controlled identity fields: mode=legacy-mode — isSubscriptionActive=true]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: mode=legacy-mode] Payload nền: {"username":"qa_reg_ID_REG_0106","fullName":"QA Registration ID_REG_0106","email":"qa.reg.ID_REG_0106@example.com","password":"QaPass#2026!","confirmPassword":"QaPass#2026!","phone":"+1-555-0100","planType":"MONTHLY","cardHolderName":"QA TEST","cardNumber":"4242424242424242","expiryDate":"12/40","cvv":"123"}; chỉ thay đổi dữ liệu này: isSubscriptionActive=true. Concrete value for isSubscriptionActive = use exact literal/length represented by 'true'. Thẻ là dữ liệu test. POST /api/auth/register; no bearer; JSON uses R-OK/P0 from 01a with the single TestData field mutation |
| 8 | **Kết quả mong đợi** | Xác nhận phản hồi HTTP và trạng thái giao dịch khớp chính xác hợp đồng nguồn. Ở nhánh chấp nhận đăng ký (201): xác nhận đúng một User role MEMBER, một Subscription và refresh-token ở trạng thái dự kiến; đối chiếu dữ liệu Billing đã nhận. Ở nhánh từ chối trước Billing: xác nhận không có User/Subscription/refresh-token và Billing call count=0. Ở nhánh lỗi từ/sau Billing: đối chiếu số call/outcome và xác nhận transaction/rollback đúng Expected. Trong mọi nhánh, response không chứa PasswordHash/password/PAN/CVV. Xác nhận Billing call count/outcome phù hợp với nhánh Expected; chỉ tạo subscription/token sau đăng ký thành công; không log hoặc trả credential/card data. Expected theo source/acceptance: Created role is MEMBER; UserId is database-generated; subscription is derived only from Billing/server fields [Đối chiếu cho biến thể: Ignore client-controlled identity fields: mode=legacy-mode — isSubscriptionActive=true] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: RegisterRequest; AuthService.RegisterWithBillingAsync; AuthService.RegisterLegacyAsync. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 107. ID-REG-0107 — Chống gán lậu trường định danh khi đăng ký [mode=Billing-enabled] — userId=other-user [ID-REG-0107]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 107 |
| 2 | **ID/Mã kiểm thử** | ID-REG-0107 |
| 3 | **Tên kiểm thử** | Chống gán lậu trường định danh khi đăng ký [mode=Billing-enabled] — userId=other-user [ID-REG-0107] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Register mass assignment' khi 'Ignore client-controlled identity fields' bằng dữ liệu 'userId=other-user'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Valid P0 body; mode=Billing-enabled |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Cấu hình Billing stub thành công/từ chối/lỗi đúng case; ghi số lần gọi và dữ liệu được forward. 3) Thực hiện chính xác: POST /api/auth/register; no bearer; JSON uses R-OK/P0 from 01a with the single TestData field mutation. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Ignore client-controlled identity fields: mode=Billing-enabled — userId=other-user]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: mode=Billing-enabled] Payload nền: {"username":"qa_reg_ID_REG_0107","fullName":"QA Registration ID_REG_0107","email":"qa.reg.ID_REG_0107@example.com","password":"QaPass#2026!","confirmPassword":"QaPass#2026!","phone":"+1-555-0100","planType":"MONTHLY","cardHolderName":"QA TEST","cardNumber":"4242424242424242","expiryDate":"12/40","cvv":"123"}; chỉ thay đổi dữ liệu này: userId=other-user. Concrete value for userId = use exact literal/length represented by 'other-user'. Thẻ là dữ liệu test. POST /api/auth/register; no bearer; JSON uses R-OK/P0 from 01a with the single TestData field mutation |
| 8 | **Kết quả mong đợi** | Xác nhận phản hồi HTTP và trạng thái giao dịch khớp chính xác hợp đồng nguồn. Ở nhánh chấp nhận đăng ký (201): xác nhận đúng một User role MEMBER, một Subscription và refresh-token ở trạng thái dự kiến; đối chiếu dữ liệu Billing đã nhận. Ở nhánh từ chối trước Billing: xác nhận không có User/Subscription/refresh-token và Billing call count=0. Ở nhánh lỗi từ/sau Billing: đối chiếu số call/outcome và xác nhận transaction/rollback đúng Expected. Trong mọi nhánh, response không chứa PasswordHash/password/PAN/CVV. Xác nhận Billing call count/outcome phù hợp với nhánh Expected; chỉ tạo subscription/token sau đăng ký thành công; không log hoặc trả credential/card data. Expected theo source/acceptance: Created role is MEMBER; UserId is database-generated; subscription is derived only from Billing/server fields [Đối chiếu cho biến thể: Ignore client-controlled identity fields: mode=Billing-enabled — userId=other-user] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: RegisterRequest; AuthService.RegisterWithBillingAsync; AuthService.RegisterLegacyAsync. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 108. ID-REG-0108 — Chống gán lậu trường định danh khi đăng ký [mode=legacy-mode] — userId=other-user [ID-REG-0108]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 108 |
| 2 | **ID/Mã kiểm thử** | ID-REG-0108 |
| 3 | **Tên kiểm thử** | Chống gán lậu trường định danh khi đăng ký [mode=legacy-mode] — userId=other-user [ID-REG-0108] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Register mass assignment' khi 'Ignore client-controlled identity fields' bằng dữ liệu 'userId=other-user'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Valid P0 body; mode=legacy-mode |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Cấu hình Billing stub thành công/từ chối/lỗi đúng case; ghi số lần gọi và dữ liệu được forward. 3) Thực hiện chính xác: POST /api/auth/register; no bearer; JSON uses R-OK/P0 from 01a with the single TestData field mutation. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Ignore client-controlled identity fields: mode=legacy-mode — userId=other-user]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: mode=legacy-mode] Payload nền: {"username":"qa_reg_ID_REG_0108","fullName":"QA Registration ID_REG_0108","email":"qa.reg.ID_REG_0108@example.com","password":"QaPass#2026!","confirmPassword":"QaPass#2026!","phone":"+1-555-0100","planType":"MONTHLY","cardHolderName":"QA TEST","cardNumber":"4242424242424242","expiryDate":"12/40","cvv":"123"}; chỉ thay đổi dữ liệu này: userId=other-user. Concrete value for userId = use exact literal/length represented by 'other-user'. Thẻ là dữ liệu test. POST /api/auth/register; no bearer; JSON uses R-OK/P0 from 01a with the single TestData field mutation |
| 8 | **Kết quả mong đợi** | Xác nhận phản hồi HTTP và trạng thái giao dịch khớp chính xác hợp đồng nguồn. Ở nhánh chấp nhận đăng ký (201): xác nhận đúng một User role MEMBER, một Subscription và refresh-token ở trạng thái dự kiến; đối chiếu dữ liệu Billing đã nhận. Ở nhánh từ chối trước Billing: xác nhận không có User/Subscription/refresh-token và Billing call count=0. Ở nhánh lỗi từ/sau Billing: đối chiếu số call/outcome và xác nhận transaction/rollback đúng Expected. Trong mọi nhánh, response không chứa PasswordHash/password/PAN/CVV. Xác nhận Billing call count/outcome phù hợp với nhánh Expected; chỉ tạo subscription/token sau đăng ký thành công; không log hoặc trả credential/card data. Expected theo source/acceptance: Created role is MEMBER; UserId is database-generated; subscription is derived only from Billing/server fields [Đối chiếu cho biến thể: Ignore client-controlled identity fields: mode=legacy-mode — userId=other-user] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: RegisterRequest; AuthService.RegisterWithBillingAsync; AuthService.RegisterLegacyAsync. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 109. ID-REG-0109 — Xử lý lỗi Saga đăng ký - Billing [Unique valid P0 account · inject failure at specified boundary] — planType=MONTHLY; failure=Billing-400-decline [ID-REG-0109]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 109 |
| 2 | **ID/Mã kiểm thử** | ID-REG-0109 |
| 3 | **Tên kiểm thử** | Xử lý lỗi Saga đăng ký - Billing [Unique valid P0 account · inject failure at specified boundary] — planType=MONTHLY; failure=Billing-400-decline [ID-REG-0109] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Register saga failure' khi 'Billing-400-decline' bằng dữ liệu 'planType=MONTHLY; failure=Billing-400-decline'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Unique valid P0 account; inject failure at specified boundary |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Cấu hình Billing stub thành công/từ chối/lỗi đúng case; ghi số lần gọi và dữ liệu được forward. 3) Thực hiện chính xác: POST /api/auth/register; no bearer; JSON uses R-OK/P0 from 01a with the single TestData field mutation. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Unique valid P0 account · inject failure at specified boundary — planType=MONTHLY; failure=Billing-400-decline]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: Unique valid P0 account · inject failure at specified boundary] Payload nền: {"username":"qa_reg_ID_REG_0109","fullName":"QA Registration ID_REG_0109","email":"qa.reg.ID_REG_0109@example.com","password":"QaPass#2026!","confirmPassword":"QaPass#2026!","phone":"+1-555-0100","planType":"MONTHLY","cardHolderName":"QA TEST","cardNumber":"4242424242424242","expiryDate":"12/40","cvv":"123"}; chỉ thay đổi dữ liệu này: planType=MONTHLY; failure=Billing-400-decline. Concrete value for planType = "MONTHLY". Thẻ là dữ liệu test. POST /api/auth/register; no bearer; JSON uses R-OK/P0 from 01a with the single TestData field mutation |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 400. Do lỗi chặn trước Billing: xác nhận không có User/Subscription/refresh-token và Billing call count=0. Trong mọi nhánh, response không chứa PasswordHash/password/PAN/CVV. Xác nhận Billing call count/outcome phù hợp với nhánh Expected; chỉ tạo subscription/token sau đăng ký thành công; không log hoặc trả credential/card data. Expected theo source/acceptance: 400; user rollback; no token/subscription [Đối chiếu cho biến thể: Unique valid P0 account · inject failure at specified boundary — planType=MONTHLY; failure=Billing-400-decline] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: AuthService.RegisterWithBillingAsync; BillingServiceClient; BillingApplicationService. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 110. ID-REG-0110 — Xử lý lỗi Saga đăng ký - Billing [Unique valid P0 account · inject failure at specified boundary] — planType=YEARLY; failure=Billing-400-decline [ID-REG-0110]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 110 |
| 2 | **ID/Mã kiểm thử** | ID-REG-0110 |
| 3 | **Tên kiểm thử** | Xử lý lỗi Saga đăng ký - Billing [Unique valid P0 account · inject failure at specified boundary] — planType=YEARLY; failure=Billing-400-decline [ID-REG-0110] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Register saga failure' khi 'Billing-400-decline' bằng dữ liệu 'planType=YEARLY; failure=Billing-400-decline'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Unique valid P0 account; inject failure at specified boundary |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Cấu hình Billing stub thành công/từ chối/lỗi đúng case; ghi số lần gọi và dữ liệu được forward. 3) Thực hiện chính xác: POST /api/auth/register; no bearer; JSON uses R-OK/P0 from 01a with the single TestData field mutation. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Unique valid P0 account · inject failure at specified boundary — planType=YEARLY; failure=Billing-400-decline]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: Unique valid P0 account · inject failure at specified boundary] Payload nền: {"username":"qa_reg_ID_REG_0110","fullName":"QA Registration ID_REG_0110","email":"qa.reg.ID_REG_0110@example.com","password":"QaPass#2026!","confirmPassword":"QaPass#2026!","phone":"+1-555-0100","planType":"MONTHLY","cardHolderName":"QA TEST","cardNumber":"4242424242424242","expiryDate":"12/40","cvv":"123"}; chỉ thay đổi dữ liệu này: planType=YEARLY; failure=Billing-400-decline. Concrete value for planType = "YEARLY". Thẻ là dữ liệu test. POST /api/auth/register; no bearer; JSON uses R-OK/P0 from 01a with the single TestData field mutation |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 400. Do lỗi chặn trước Billing: xác nhận không có User/Subscription/refresh-token và Billing call count=0. Trong mọi nhánh, response không chứa PasswordHash/password/PAN/CVV. Xác nhận Billing call count/outcome phù hợp với nhánh Expected; chỉ tạo subscription/token sau đăng ký thành công; không log hoặc trả credential/card data. Expected theo source/acceptance: 400; user rollback; no token/subscription [Đối chiếu cho biến thể: Unique valid P0 account · inject failure at specified boundary — planType=YEARLY; failure=Billing-400-decline] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: AuthService.RegisterWithBillingAsync; BillingServiceClient; BillingApplicationService. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 111. ID-REG-0111 — Xử lý lỗi Saga đăng ký - Billing [Unique valid P0 account · inject failure at specified boundary] — planType=MONTHLY; failure=Billing-422-validation [ID-REG-0111]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 111 |
| 2 | **ID/Mã kiểm thử** | ID-REG-0111 |
| 3 | **Tên kiểm thử** | Xử lý lỗi Saga đăng ký - Billing [Unique valid P0 account · inject failure at specified boundary] — planType=MONTHLY; failure=Billing-422-validation [ID-REG-0111] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Register saga failure' khi 'Billing-422-validation' bằng dữ liệu 'planType=MONTHLY; failure=Billing-422-validation'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Unique valid P0 account; inject failure at specified boundary |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Cấu hình Billing stub thành công/từ chối/lỗi đúng case; ghi số lần gọi và dữ liệu được forward. 3) Thực hiện chính xác: POST /api/auth/register; no bearer; JSON uses R-OK/P0 from 01a with the single TestData field mutation. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Unique valid P0 account · inject failure at specified boundary — planType=MONTHLY; failure=Billing-422-validation]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: Unique valid P0 account · inject failure at specified boundary] Payload nền: {"username":"qa_reg_ID_REG_0111","fullName":"QA Registration ID_REG_0111","email":"qa.reg.ID_REG_0111@example.com","password":"QaPass#2026!","confirmPassword":"QaPass#2026!","phone":"+1-555-0100","planType":"MONTHLY","cardHolderName":"QA TEST","cardNumber":"4242424242424242","expiryDate":"12/40","cvv":"123"}; chỉ thay đổi dữ liệu này: planType=MONTHLY; failure=Billing-422-validation. Concrete value for planType = "MONTHLY". Thẻ là dữ liệu test. POST /api/auth/register; no bearer; JSON uses R-OK/P0 from 01a with the single TestData field mutation |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 400. Do lỗi chặn trước Billing: xác nhận không có User/Subscription/refresh-token và Billing call count=0. Trong mọi nhánh, response không chứa PasswordHash/password/PAN/CVV. Xác nhận Billing call count/outcome phù hợp với nhánh Expected; chỉ tạo subscription/token sau đăng ký thành công; không log hoặc trả credential/card data. Expected theo source/acceptance: 400; user rollback; no token/subscription [Đối chiếu cho biến thể: Unique valid P0 account · inject failure at specified boundary — planType=MONTHLY; failure=Billing-422-validation] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: AuthService.RegisterWithBillingAsync; BillingServiceClient; BillingApplicationService. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 112. ID-REG-0112 — Xử lý lỗi Saga đăng ký - Billing [Unique valid P0 account · inject failure at specified boundary] — planType=YEARLY; failure=Billing-422-validation [ID-REG-0112]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 112 |
| 2 | **ID/Mã kiểm thử** | ID-REG-0112 |
| 3 | **Tên kiểm thử** | Xử lý lỗi Saga đăng ký - Billing [Unique valid P0 account · inject failure at specified boundary] — planType=YEARLY; failure=Billing-422-validation [ID-REG-0112] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Register saga failure' khi 'Billing-422-validation' bằng dữ liệu 'planType=YEARLY; failure=Billing-422-validation'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Unique valid P0 account; inject failure at specified boundary |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Cấu hình Billing stub thành công/từ chối/lỗi đúng case; ghi số lần gọi và dữ liệu được forward. 3) Thực hiện chính xác: POST /api/auth/register; no bearer; JSON uses R-OK/P0 from 01a with the single TestData field mutation. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Unique valid P0 account · inject failure at specified boundary — planType=YEARLY; failure=Billing-422-validation]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: Unique valid P0 account · inject failure at specified boundary] Payload nền: {"username":"qa_reg_ID_REG_0112","fullName":"QA Registration ID_REG_0112","email":"qa.reg.ID_REG_0112@example.com","password":"QaPass#2026!","confirmPassword":"QaPass#2026!","phone":"+1-555-0100","planType":"MONTHLY","cardHolderName":"QA TEST","cardNumber":"4242424242424242","expiryDate":"12/40","cvv":"123"}; chỉ thay đổi dữ liệu này: planType=YEARLY; failure=Billing-422-validation. Concrete value for planType = "YEARLY". Thẻ là dữ liệu test. POST /api/auth/register; no bearer; JSON uses R-OK/P0 from 01a with the single TestData field mutation |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 400. Do lỗi chặn trước Billing: xác nhận không có User/Subscription/refresh-token và Billing call count=0. Trong mọi nhánh, response không chứa PasswordHash/password/PAN/CVV. Xác nhận Billing call count/outcome phù hợp với nhánh Expected; chỉ tạo subscription/token sau đăng ký thành công; không log hoặc trả credential/card data. Expected theo source/acceptance: 400; user rollback; no token/subscription [Đối chiếu cho biến thể: Unique valid P0 account · inject failure at specified boundary — planType=YEARLY; failure=Billing-422-validation] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: AuthService.RegisterWithBillingAsync; BillingServiceClient; BillingApplicationService. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 113. ID-REG-0113 — Xử lý lỗi Saga đăng ký - Billing [Unique valid P0 account · inject failure at specified boundary] — planType=MONTHLY; failure=Billing-500 [ID-REG-0113]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 113 |
| 2 | **ID/Mã kiểm thử** | ID-REG-0113 |
| 3 | **Tên kiểm thử** | Xử lý lỗi Saga đăng ký - Billing [Unique valid P0 account · inject failure at specified boundary] — planType=MONTHLY; failure=Billing-500 [ID-REG-0113] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Register saga failure' khi 'Billing-500' bằng dữ liệu 'planType=MONTHLY; failure=Billing-500'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Unique valid P0 account; inject failure at specified boundary |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Cấu hình Billing stub thành công/từ chối/lỗi đúng case; ghi số lần gọi và dữ liệu được forward. 3) Thực hiện chính xác: POST /api/auth/register; no bearer; JSON uses R-OK/P0 from 01a with the single TestData field mutation. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Unique valid P0 account · inject failure at specified boundary — planType=MONTHLY; failure=Billing-500]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: Unique valid P0 account · inject failure at specified boundary] Payload nền: {"username":"qa_reg_ID_REG_0113","fullName":"QA Registration ID_REG_0113","email":"qa.reg.ID_REG_0113@example.com","password":"QaPass#2026!","confirmPassword":"QaPass#2026!","phone":"+1-555-0100","planType":"MONTHLY","cardHolderName":"QA TEST","cardNumber":"4242424242424242","expiryDate":"12/40","cvv":"123"}; chỉ thay đổi dữ liệu này: planType=MONTHLY; failure=Billing-500. Concrete value for planType = "MONTHLY". Thẻ là dữ liệu test. POST /api/auth/register; no bearer; JSON uses R-OK/P0 from 01a with the single TestData field mutation |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 400. Do lỗi chặn trước Billing: xác nhận không có User/Subscription/refresh-token và Billing call count=0. Trong mọi nhánh, response không chứa PasswordHash/password/PAN/CVV. Xác nhận Billing call count/outcome phù hợp với nhánh Expected; chỉ tạo subscription/token sau đăng ký thành công; không log hoặc trả credential/card data. Expected theo source/acceptance: 400 pending message; user retained; no token [Đối chiếu cho biến thể: Unique valid P0 account · inject failure at specified boundary — planType=MONTHLY; failure=Billing-500] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: AuthService.RegisterWithBillingAsync; BillingServiceClient; BillingApplicationService. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 114. ID-REG-0114 — Xử lý lỗi Saga đăng ký - Billing [Unique valid P0 account · inject failure at specified boundary] — planType=YEARLY; failure=Billing-500 [ID-REG-0114]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 114 |
| 2 | **ID/Mã kiểm thử** | ID-REG-0114 |
| 3 | **Tên kiểm thử** | Xử lý lỗi Saga đăng ký - Billing [Unique valid P0 account · inject failure at specified boundary] — planType=YEARLY; failure=Billing-500 [ID-REG-0114] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Register saga failure' khi 'Billing-500' bằng dữ liệu 'planType=YEARLY; failure=Billing-500'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Unique valid P0 account; inject failure at specified boundary |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Cấu hình Billing stub thành công/từ chối/lỗi đúng case; ghi số lần gọi và dữ liệu được forward. 3) Thực hiện chính xác: POST /api/auth/register; no bearer; JSON uses R-OK/P0 from 01a with the single TestData field mutation. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Unique valid P0 account · inject failure at specified boundary — planType=YEARLY; failure=Billing-500]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: Unique valid P0 account · inject failure at specified boundary] Payload nền: {"username":"qa_reg_ID_REG_0114","fullName":"QA Registration ID_REG_0114","email":"qa.reg.ID_REG_0114@example.com","password":"QaPass#2026!","confirmPassword":"QaPass#2026!","phone":"+1-555-0100","planType":"MONTHLY","cardHolderName":"QA TEST","cardNumber":"4242424242424242","expiryDate":"12/40","cvv":"123"}; chỉ thay đổi dữ liệu này: planType=YEARLY; failure=Billing-500. Concrete value for planType = "YEARLY". Thẻ là dữ liệu test. POST /api/auth/register; no bearer; JSON uses R-OK/P0 from 01a with the single TestData field mutation |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 400. Do lỗi chặn trước Billing: xác nhận không có User/Subscription/refresh-token và Billing call count=0. Trong mọi nhánh, response không chứa PasswordHash/password/PAN/CVV. Xác nhận Billing call count/outcome phù hợp với nhánh Expected; chỉ tạo subscription/token sau đăng ký thành công; không log hoặc trả credential/card data. Expected theo source/acceptance: 400 pending message; user retained; no token [Đối chiếu cho biến thể: Unique valid P0 account · inject failure at specified boundary — planType=YEARLY; failure=Billing-500] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: AuthService.RegisterWithBillingAsync; BillingServiceClient; BillingApplicationService. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 115. ID-REG-0115 — Xử lý lỗi Saga đăng ký - Billing [Unique valid P0 account · inject failure at specified boundary] — planType=MONTHLY; failure=Billing-timeout [ID-REG-0115]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 115 |
| 2 | **ID/Mã kiểm thử** | ID-REG-0115 |
| 3 | **Tên kiểm thử** | Xử lý lỗi Saga đăng ký - Billing [Unique valid P0 account · inject failure at specified boundary] — planType=MONTHLY; failure=Billing-timeout [ID-REG-0115] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Register saga failure' khi 'Billing-timeout' bằng dữ liệu 'planType=MONTHLY; failure=Billing-timeout'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Unique valid P0 account; inject failure at specified boundary |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Cấu hình Billing stub thành công/từ chối/lỗi đúng case; ghi số lần gọi và dữ liệu được forward. 3) Thực hiện chính xác: POST /api/auth/register; no bearer; JSON uses R-OK/P0 from 01a with the single TestData field mutation. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Unique valid P0 account · inject failure at specified boundary — planType=MONTHLY; failure=Billing-timeout]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: Unique valid P0 account · inject failure at specified boundary] Payload nền: {"username":"qa_reg_ID_REG_0115","fullName":"QA Registration ID_REG_0115","email":"qa.reg.ID_REG_0115@example.com","password":"QaPass#2026!","confirmPassword":"QaPass#2026!","phone":"+1-555-0100","planType":"MONTHLY","cardHolderName":"QA TEST","cardNumber":"4242424242424242","expiryDate":"12/40","cvv":"123"}; chỉ thay đổi dữ liệu này: planType=MONTHLY; failure=Billing-timeout. Concrete value for planType = "MONTHLY". Thẻ là dữ liệu test. POST /api/auth/register; no bearer; JSON uses R-OK/P0 from 01a with the single TestData field mutation |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 400. Do lỗi chặn trước Billing: xác nhận không có User/Subscription/refresh-token và Billing call count=0. Trong mọi nhánh, response không chứa PasswordHash/password/PAN/CVV. Xác nhận Billing call count/outcome phù hợp với nhánh Expected; chỉ tạo subscription/token sau đăng ký thành công; không log hoặc trả credential/card data. Expected theo source/acceptance: 400 pending message; user retained; no token [Đối chiếu cho biến thể: Unique valid P0 account · inject failure at specified boundary — planType=MONTHLY; failure=Billing-timeout] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: AuthService.RegisterWithBillingAsync; BillingServiceClient; BillingApplicationService. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 116. ID-REG-0116 — Xử lý lỗi Saga đăng ký - Billing [Unique valid P0 account · inject failure at specified boundary] — planType=YEARLY; failure=Billing-timeout [ID-REG-0116]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 116 |
| 2 | **ID/Mã kiểm thử** | ID-REG-0116 |
| 3 | **Tên kiểm thử** | Xử lý lỗi Saga đăng ký - Billing [Unique valid P0 account · inject failure at specified boundary] — planType=YEARLY; failure=Billing-timeout [ID-REG-0116] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Register saga failure' khi 'Billing-timeout' bằng dữ liệu 'planType=YEARLY; failure=Billing-timeout'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Unique valid P0 account; inject failure at specified boundary |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Cấu hình Billing stub thành công/từ chối/lỗi đúng case; ghi số lần gọi và dữ liệu được forward. 3) Thực hiện chính xác: POST /api/auth/register; no bearer; JSON uses R-OK/P0 from 01a with the single TestData field mutation. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Unique valid P0 account · inject failure at specified boundary — planType=YEARLY; failure=Billing-timeout]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: Unique valid P0 account · inject failure at specified boundary] Payload nền: {"username":"qa_reg_ID_REG_0116","fullName":"QA Registration ID_REG_0116","email":"qa.reg.ID_REG_0116@example.com","password":"QaPass#2026!","confirmPassword":"QaPass#2026!","phone":"+1-555-0100","planType":"MONTHLY","cardHolderName":"QA TEST","cardNumber":"4242424242424242","expiryDate":"12/40","cvv":"123"}; chỉ thay đổi dữ liệu này: planType=YEARLY; failure=Billing-timeout. Concrete value for planType = "YEARLY". Thẻ là dữ liệu test. POST /api/auth/register; no bearer; JSON uses R-OK/P0 from 01a with the single TestData field mutation |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 400. Do lỗi chặn trước Billing: xác nhận không có User/Subscription/refresh-token và Billing call count=0. Trong mọi nhánh, response không chứa PasswordHash/password/PAN/CVV. Xác nhận Billing call count/outcome phù hợp với nhánh Expected; chỉ tạo subscription/token sau đăng ký thành công; không log hoặc trả credential/card data. Expected theo source/acceptance: 400 pending message; user retained; no token [Đối chiếu cho biến thể: Unique valid P0 account · inject failure at specified boundary — planType=YEARLY; failure=Billing-timeout] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: AuthService.RegisterWithBillingAsync; BillingServiceClient; BillingApplicationService. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 117. ID-REG-0117 — Xử lý lỗi Saga đăng ký - Billing [Unique valid P0 account · inject failure at specified boundary] — planType=MONTHLY; failure=Billing-connection-refused [ID-REG-0117]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 117 |
| 2 | **ID/Mã kiểm thử** | ID-REG-0117 |
| 3 | **Tên kiểm thử** | Xử lý lỗi Saga đăng ký - Billing [Unique valid P0 account · inject failure at specified boundary] — planType=MONTHLY; failure=Billing-connection-refused [ID-REG-0117] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Register saga failure' khi 'Billing-connection-refused' bằng dữ liệu 'planType=MONTHLY; failure=Billing-connection-refused'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Unique valid P0 account; inject failure at specified boundary |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Cấu hình Billing stub thành công/từ chối/lỗi đúng case; ghi số lần gọi và dữ liệu được forward. 3) Thực hiện chính xác: POST /api/auth/register; no bearer; JSON uses R-OK/P0 from 01a with the single TestData field mutation. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Unique valid P0 account · inject failure at specified boundary — planType=MONTHLY; failure=Billing-connection-refused]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: Unique valid P0 account · inject failure at specified boundary] Payload nền: {"username":"qa_reg_ID_REG_0117","fullName":"QA Registration ID_REG_0117","email":"qa.reg.ID_REG_0117@example.com","password":"QaPass#2026!","confirmPassword":"QaPass#2026!","phone":"+1-555-0100","planType":"MONTHLY","cardHolderName":"QA TEST","cardNumber":"4242424242424242","expiryDate":"12/40","cvv":"123"}; chỉ thay đổi dữ liệu này: planType=MONTHLY; failure=Billing-connection-refused. Concrete value for planType = "MONTHLY". Thẻ là dữ liệu test. POST /api/auth/register; no bearer; JSON uses R-OK/P0 from 01a with the single TestData field mutation |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 400. Do lỗi chặn trước Billing: xác nhận không có User/Subscription/refresh-token và Billing call count=0. Trong mọi nhánh, response không chứa PasswordHash/password/PAN/CVV. Xác nhận Billing call count/outcome phù hợp với nhánh Expected; chỉ tạo subscription/token sau đăng ký thành công; không log hoặc trả credential/card data. Expected theo source/acceptance: 400 pending message; user retained; no token [Đối chiếu cho biến thể: Unique valid P0 account · inject failure at specified boundary — planType=MONTHLY; failure=Billing-connection-refused] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: AuthService.RegisterWithBillingAsync; BillingServiceClient; BillingApplicationService. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 118. ID-REG-0118 — Xử lý lỗi Saga đăng ký - Billing [Unique valid P0 account · inject failure at specified boundary] — planType=YEARLY; failure=Billing-connection-refused [ID-REG-0118]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 118 |
| 2 | **ID/Mã kiểm thử** | ID-REG-0118 |
| 3 | **Tên kiểm thử** | Xử lý lỗi Saga đăng ký - Billing [Unique valid P0 account · inject failure at specified boundary] — planType=YEARLY; failure=Billing-connection-refused [ID-REG-0118] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Register saga failure' khi 'Billing-connection-refused' bằng dữ liệu 'planType=YEARLY; failure=Billing-connection-refused'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Unique valid P0 account; inject failure at specified boundary |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Cấu hình Billing stub thành công/từ chối/lỗi đúng case; ghi số lần gọi và dữ liệu được forward. 3) Thực hiện chính xác: POST /api/auth/register; no bearer; JSON uses R-OK/P0 from 01a with the single TestData field mutation. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Unique valid P0 account · inject failure at specified boundary — planType=YEARLY; failure=Billing-connection-refused]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: Unique valid P0 account · inject failure at specified boundary] Payload nền: {"username":"qa_reg_ID_REG_0118","fullName":"QA Registration ID_REG_0118","email":"qa.reg.ID_REG_0118@example.com","password":"QaPass#2026!","confirmPassword":"QaPass#2026!","phone":"+1-555-0100","planType":"MONTHLY","cardHolderName":"QA TEST","cardNumber":"4242424242424242","expiryDate":"12/40","cvv":"123"}; chỉ thay đổi dữ liệu này: planType=YEARLY; failure=Billing-connection-refused. Concrete value for planType = "YEARLY". Thẻ là dữ liệu test. POST /api/auth/register; no bearer; JSON uses R-OK/P0 from 01a with the single TestData field mutation |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 400. Do lỗi chặn trước Billing: xác nhận không có User/Subscription/refresh-token và Billing call count=0. Trong mọi nhánh, response không chứa PasswordHash/password/PAN/CVV. Xác nhận Billing call count/outcome phù hợp với nhánh Expected; chỉ tạo subscription/token sau đăng ký thành công; không log hoặc trả credential/card data. Expected theo source/acceptance: 400 pending message; user retained; no token [Đối chiếu cho biến thể: Unique valid P0 account · inject failure at specified boundary — planType=YEARLY; failure=Billing-connection-refused] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: AuthService.RegisterWithBillingAsync; BillingServiceClient; BillingApplicationService. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 119. ID-REG-0119 — Xử lý lỗi Saga đăng ký - Billing [Unique valid P0 account · inject failure at specified boundary] — planType=MONTHLY; failure=missing-service-key [ID-REG-0119]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 119 |
| 2 | **ID/Mã kiểm thử** | ID-REG-0119 |
| 3 | **Tên kiểm thử** | Xử lý lỗi Saga đăng ký - Billing [Unique valid P0 account · inject failure at specified boundary] — planType=MONTHLY; failure=missing-service-key [ID-REG-0119] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Register saga failure' khi 'missing-service-key' bằng dữ liệu 'planType=MONTHLY; failure=missing-service-key'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Unique valid P0 account; inject failure at specified boundary |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Cấu hình Billing stub thành công/từ chối/lỗi đúng case; ghi số lần gọi và dữ liệu được forward. 3) Thực hiện chính xác: POST /api/auth/register; no bearer; JSON uses R-OK/P0 from 01a with the single TestData field mutation. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Unique valid P0 account · inject failure at specified boundary — planType=MONTHLY; failure=missing-service-key]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: Unique valid P0 account · inject failure at specified boundary] Payload nền: {"username":"qa_reg_ID_REG_0119","fullName":"QA Registration ID_REG_0119","email":"qa.reg.ID_REG_0119@example.com","password":"QaPass#2026!","confirmPassword":"QaPass#2026!","phone":"+1-555-0100","planType":"MONTHLY","cardHolderName":"QA TEST","cardNumber":"4242424242424242","expiryDate":"12/40","cvv":"123"}; chỉ thay đổi dữ liệu này: planType=MONTHLY; failure=missing-service-key. Concrete value for planType = [remove the JSON property]. Thẻ là dữ liệu test. POST /api/auth/register; no bearer; JSON uses R-OK/P0 from 01a with the single TestData field mutation |
| 8 | **Kết quả mong đợi** | Xác nhận phản hồi HTTP và trạng thái giao dịch khớp chính xác hợp đồng nguồn. Ở nhánh chấp nhận đăng ký (201): xác nhận đúng một User role MEMBER, một Subscription và refresh-token ở trạng thái dự kiến; đối chiếu dữ liệu Billing đã nhận. Ở nhánh từ chối trước Billing: xác nhận không có User/Subscription/refresh-token và Billing call count=0. Ở nhánh lỗi từ/sau Billing: đối chiếu số call/outcome và xác nhận transaction/rollback đúng Expected. Trong mọi nhánh, response không chứa PasswordHash/password/PAN/CVV. Xác nhận Billing call count/outcome phù hợp với nhánh Expected; chỉ tạo subscription/token sau đăng ký thành công; không log hoặc trả credential/card data. Expected theo source/acceptance: pending message; no entitlement/token; safe configuration log [Đối chiếu cho biến thể: Unique valid P0 account · inject failure at specified boundary — planType=MONTHLY; failure=missing-service-key] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: AuthService.RegisterWithBillingAsync; BillingServiceClient; BillingApplicationService. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 120. ID-REG-0120 — Xử lý lỗi Saga đăng ký - Billing [Unique valid P0 account · inject failure at specified boundary] — planType=YEARLY; failure=missing-service-key [ID-REG-0120]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 120 |
| 2 | **ID/Mã kiểm thử** | ID-REG-0120 |
| 3 | **Tên kiểm thử** | Xử lý lỗi Saga đăng ký - Billing [Unique valid P0 account · inject failure at specified boundary] — planType=YEARLY; failure=missing-service-key [ID-REG-0120] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Register saga failure' khi 'missing-service-key' bằng dữ liệu 'planType=YEARLY; failure=missing-service-key'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Unique valid P0 account; inject failure at specified boundary |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Cấu hình Billing stub thành công/từ chối/lỗi đúng case; ghi số lần gọi và dữ liệu được forward. 3) Thực hiện chính xác: POST /api/auth/register; no bearer; JSON uses R-OK/P0 from 01a with the single TestData field mutation. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Unique valid P0 account · inject failure at specified boundary — planType=YEARLY; failure=missing-service-key]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: Unique valid P0 account · inject failure at specified boundary] Payload nền: {"username":"qa_reg_ID_REG_0120","fullName":"QA Registration ID_REG_0120","email":"qa.reg.ID_REG_0120@example.com","password":"QaPass#2026!","confirmPassword":"QaPass#2026!","phone":"+1-555-0100","planType":"MONTHLY","cardHolderName":"QA TEST","cardNumber":"4242424242424242","expiryDate":"12/40","cvv":"123"}; chỉ thay đổi dữ liệu này: planType=YEARLY; failure=missing-service-key. Concrete value for planType = [remove the JSON property]. Thẻ là dữ liệu test. POST /api/auth/register; no bearer; JSON uses R-OK/P0 from 01a with the single TestData field mutation |
| 8 | **Kết quả mong đợi** | Xác nhận phản hồi HTTP và trạng thái giao dịch khớp chính xác hợp đồng nguồn. Ở nhánh chấp nhận đăng ký (201): xác nhận đúng một User role MEMBER, một Subscription và refresh-token ở trạng thái dự kiến; đối chiếu dữ liệu Billing đã nhận. Ở nhánh từ chối trước Billing: xác nhận không có User/Subscription/refresh-token và Billing call count=0. Ở nhánh lỗi từ/sau Billing: đối chiếu số call/outcome và xác nhận transaction/rollback đúng Expected. Trong mọi nhánh, response không chứa PasswordHash/password/PAN/CVV. Xác nhận Billing call count/outcome phù hợp với nhánh Expected; chỉ tạo subscription/token sau đăng ký thành công; không log hoặc trả credential/card data. Expected theo source/acceptance: pending message; no entitlement/token; safe configuration log [Đối chiếu cho biến thể: Unique valid P0 account · inject failure at specified boundary — planType=YEARLY; failure=missing-service-key] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: AuthService.RegisterWithBillingAsync; BillingServiceClient; BillingApplicationService. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 121. ID-REG-0121 — Xử lý lỗi Saga đăng ký - Billing [Unique valid P0 account · inject failure at specified boundary] — planType=MONTHLY; failure=Identity-save-fails-after-Billing-success [ID-REG-0121]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 121 |
| 2 | **ID/Mã kiểm thử** | ID-REG-0121 |
| 3 | **Tên kiểm thử** | Xử lý lỗi Saga đăng ký - Billing [Unique valid P0 account · inject failure at specified boundary] — planType=MONTHLY; failure=Identity-save-fails-after-Billing-success [ID-REG-0121] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Register saga failure' khi 'Identity-save-fails-after-Billing-success' bằng dữ liệu 'planType=MONTHLY; failure=Identity-save-fails-after-Billing-success'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Unique valid P0 account; inject failure at specified boundary |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Cấu hình Billing stub thành công/từ chối/lỗi đúng case; ghi số lần gọi và dữ liệu được forward. 3) Thực hiện chính xác: POST /api/auth/register; no bearer; JSON uses R-OK/P0 from 01a with the single TestData field mutation. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Unique valid P0 account · inject failure at specified boundary — planType=MONTHLY; failure=Identity-save-fails-after-Billing-success]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: Unique valid P0 account · inject failure at specified boundary] Payload nền: {"username":"qa_reg_ID_REG_0121","fullName":"QA Registration ID_REG_0121","email":"qa.reg.ID_REG_0121@example.com","password":"QaPass#2026!","confirmPassword":"QaPass#2026!","phone":"+1-555-0100","planType":"MONTHLY","cardHolderName":"QA TEST","cardNumber":"4242424242424242","expiryDate":"12/40","cvv":"123"}; chỉ thay đổi dữ liệu này: planType=MONTHLY; failure=Identity-save-fails-after-Billing-success. Concrete value for planType = "MONTHLY". Thẻ là dữ liệu test. POST /api/auth/register; no bearer; JSON uses R-OK/P0 from 01a with the single TestData field mutation |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 201. Khi thành công (201): xác nhận đúng một User role MEMBER, một Subscription và refresh-token ở trạng thái dự kiến; đối chiếu dữ liệu Billing đã nhận. Trong mọi nhánh, response không chứa PasswordHash/password/PAN/CVV. Xác nhận Billing call count/outcome phù hợp với nhánh Expected; chỉ tạo subscription/token sau đăng ký thành công; không log hoặc trả credential/card data. Expected theo source/acceptance: no false 201; detect orphan Billing subscription/payment and require reconciliation [Đối chiếu cho biến thể: Unique valid P0 account · inject failure at specified boundary — planType=MONTHLY; failure=Identity-save-fails-after-Billing-success] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: AuthService.RegisterWithBillingAsync; BillingServiceClient; BillingApplicationService. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 122. ID-REG-0122 — Xử lý lỗi Saga đăng ký - Billing [Unique valid P0 account · inject failure at specified boundary] — planType=YEARLY; failure=Identity-save-fails-after-Billing-success [ID-REG-0122]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 122 |
| 2 | **ID/Mã kiểm thử** | ID-REG-0122 |
| 3 | **Tên kiểm thử** | Xử lý lỗi Saga đăng ký - Billing [Unique valid P0 account · inject failure at specified boundary] — planType=YEARLY; failure=Identity-save-fails-after-Billing-success [ID-REG-0122] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Register saga failure' khi 'Identity-save-fails-after-Billing-success' bằng dữ liệu 'planType=YEARLY; failure=Identity-save-fails-after-Billing-success'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Unique valid P0 account; inject failure at specified boundary |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Cấu hình Billing stub thành công/từ chối/lỗi đúng case; ghi số lần gọi và dữ liệu được forward. 3) Thực hiện chính xác: POST /api/auth/register; no bearer; JSON uses R-OK/P0 from 01a with the single TestData field mutation. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Unique valid P0 account · inject failure at specified boundary — planType=YEARLY; failure=Identity-save-fails-after-Billing-success]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: Unique valid P0 account · inject failure at specified boundary] Payload nền: {"username":"qa_reg_ID_REG_0122","fullName":"QA Registration ID_REG_0122","email":"qa.reg.ID_REG_0122@example.com","password":"QaPass#2026!","confirmPassword":"QaPass#2026!","phone":"+1-555-0100","planType":"MONTHLY","cardHolderName":"QA TEST","cardNumber":"4242424242424242","expiryDate":"12/40","cvv":"123"}; chỉ thay đổi dữ liệu này: planType=YEARLY; failure=Identity-save-fails-after-Billing-success. Concrete value for planType = "YEARLY". Thẻ là dữ liệu test. POST /api/auth/register; no bearer; JSON uses R-OK/P0 from 01a with the single TestData field mutation |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 201. Khi thành công (201): xác nhận đúng một User role MEMBER, một Subscription và refresh-token ở trạng thái dự kiến; đối chiếu dữ liệu Billing đã nhận. Trong mọi nhánh, response không chứa PasswordHash/password/PAN/CVV. Xác nhận Billing call count/outcome phù hợp với nhánh Expected; chỉ tạo subscription/token sau đăng ký thành công; không log hoặc trả credential/card data. Expected theo source/acceptance: no false 201; detect orphan Billing subscription/payment and require reconciliation [Đối chiếu cho biến thể: Unique valid P0 account · inject failure at specified boundary — planType=YEARLY; failure=Identity-save-fails-after-Billing-success] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: AuthService.RegisterWithBillingAsync; BillingServiceClient; BillingApplicationService. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 123. ID-REG-0123 — Chống đua tranh đăng ký đồng thời [Fresh SQL test DB · all requests released by a barrier] — same email; 2 concurrent register requests; distinct other field values [ID-REG-0123]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 123 |
| 2 | **ID/Mã kiểm thử** | ID-REG-0123 |
| 3 | **Tên kiểm thử** | Chống đua tranh đăng ký đồng thời [Fresh SQL test DB · all requests released by a barrier] — same email; 2 concurrent register requests; distinct other field values [ID-REG-0123] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Register concurrency' khi 'Concurrent uniqueness race' bằng dữ liệu 'same email; 2 concurrent register requests; distinct other field values'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Fresh SQL test DB; all requests released by a barrier |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Cấu hình Billing stub thành công/từ chối/lỗi đúng case; ghi số lần gọi và dữ liệu được forward. 3) Thực hiện chính xác: POST /api/auth/register; no bearer; JSON uses R-OK/P0 from 01a with the single TestData field mutation. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Concurrent uniqueness race: Fresh SQL test DB · all requests released by a barrier — same email; 2 concurrent register requests; distinct other field values]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: Fresh SQL test DB · all requests released by a barrier] Payload nền: {"username":"qa_reg_ID_REG_0123","fullName":"QA Registration ID_REG_0123","email":"qa.reg.ID_REG_0123@example.com","password":"QaPass#2026!","confirmPassword":"QaPass#2026!","phone":"+1-555-0100","planType":"MONTHLY","cardHolderName":"QA TEST","cardNumber":"4242424242424242","expiryDate":"12/40","cvv":"123"}; chỉ thay đổi dữ liệu này: same email; 2 concurrent register requests; distinct other field values.  Thẻ là dữ liệu test. POST /api/auth/register; no bearer; JSON uses R-OK/P0 from 01a with the single TestData field mutation |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 500. Nếu chặn trước Billing: xác nhận không có User/Subscription/refresh-token và Billing call count=0. Khi lỗi phát sinh từ/sau Billing: đối chiếu số call/outcome và xác nhận transaction/rollback đúng Expected. Trong mọi nhánh, response không chứa PasswordHash/password/PAN/CVV. Xác nhận Billing call count/outcome phù hợp với nhánh Expected; chỉ tạo subscription/token sau đăng ký thành công; không log hoặc trả credential/card data. Expected theo source/acceptance: At most one account and one checkout; losers receive controlled conflict/validation, not unhandled 500 [Đối chiếu cho biến thể: Concurrent uniqueness race: Fresh SQL test DB · all requests released by a barrier — same email; 2 concurrent register requests; distinct other field values] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: AuthService duplicate check; ApplicationDbContext unique indexes. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 124. ID-REG-0124 — Chống đua tranh đăng ký đồng thời [Fresh SQL test DB · all requests released by a barrier] — same email; 5 concurrent register requests; distinct other field values [ID-REG-0124]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 124 |
| 2 | **ID/Mã kiểm thử** | ID-REG-0124 |
| 3 | **Tên kiểm thử** | Chống đua tranh đăng ký đồng thời [Fresh SQL test DB · all requests released by a barrier] — same email; 5 concurrent register requests; distinct other field values [ID-REG-0124] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Register concurrency' khi 'Concurrent uniqueness race' bằng dữ liệu 'same email; 5 concurrent register requests; distinct other field values'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Fresh SQL test DB; all requests released by a barrier |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Cấu hình Billing stub thành công/từ chối/lỗi đúng case; ghi số lần gọi và dữ liệu được forward. 3) Thực hiện chính xác: POST /api/auth/register; no bearer; JSON uses R-OK/P0 from 01a with the single TestData field mutation. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Concurrent uniqueness race: Fresh SQL test DB · all requests released by a barrier — same email; 5 concurrent register requests; distinct other field values]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: Fresh SQL test DB · all requests released by a barrier] Payload nền: {"username":"qa_reg_ID_REG_0124","fullName":"QA Registration ID_REG_0124","email":"qa.reg.ID_REG_0124@example.com","password":"QaPass#2026!","confirmPassword":"QaPass#2026!","phone":"+1-555-0100","planType":"MONTHLY","cardHolderName":"QA TEST","cardNumber":"4242424242424242","expiryDate":"12/40","cvv":"123"}; chỉ thay đổi dữ liệu này: same email; 5 concurrent register requests; distinct other field values.  Thẻ là dữ liệu test. POST /api/auth/register; no bearer; JSON uses R-OK/P0 from 01a with the single TestData field mutation |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 500. Nếu chặn trước Billing: xác nhận không có User/Subscription/refresh-token và Billing call count=0. Khi lỗi phát sinh từ/sau Billing: đối chiếu số call/outcome và xác nhận transaction/rollback đúng Expected. Trong mọi nhánh, response không chứa PasswordHash/password/PAN/CVV. Xác nhận Billing call count/outcome phù hợp với nhánh Expected; chỉ tạo subscription/token sau đăng ký thành công; không log hoặc trả credential/card data. Expected theo source/acceptance: At most one account and one checkout; losers receive controlled conflict/validation, not unhandled 500 [Đối chiếu cho biến thể: Concurrent uniqueness race: Fresh SQL test DB · all requests released by a barrier — same email; 5 concurrent register requests; distinct other field values] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: AuthService duplicate check; ApplicationDbContext unique indexes. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 125. ID-REG-0125 — Chống đua tranh đăng ký đồng thời [Fresh SQL test DB · all requests released by a barrier] — same email; 10 concurrent register requests; distinct other field values [ID-REG-0125]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 125 |
| 2 | **ID/Mã kiểm thử** | ID-REG-0125 |
| 3 | **Tên kiểm thử** | Chống đua tranh đăng ký đồng thời [Fresh SQL test DB · all requests released by a barrier] — same email; 10 concurrent register requests; distinct other field values [ID-REG-0125] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Register concurrency' khi 'Concurrent uniqueness race' bằng dữ liệu 'same email; 10 concurrent register requests; distinct other field values'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Fresh SQL test DB; all requests released by a barrier |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Cấu hình Billing stub thành công/từ chối/lỗi đúng case; ghi số lần gọi và dữ liệu được forward. 3) Thực hiện chính xác: POST /api/auth/register; no bearer; JSON uses R-OK/P0 from 01a with the single TestData field mutation. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Concurrent uniqueness race: Fresh SQL test DB · all requests released by a barrier — same email; 10 concurrent register requests; distinct other field values]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: Fresh SQL test DB · all requests released by a barrier] Payload nền: {"username":"qa_reg_ID_REG_0125","fullName":"QA Registration ID_REG_0125","email":"qa.reg.ID_REG_0125@example.com","password":"QaPass#2026!","confirmPassword":"QaPass#2026!","phone":"+1-555-0100","planType":"MONTHLY","cardHolderName":"QA TEST","cardNumber":"4242424242424242","expiryDate":"12/40","cvv":"123"}; chỉ thay đổi dữ liệu này: same email; 10 concurrent register requests; distinct other field values.  Thẻ là dữ liệu test. POST /api/auth/register; no bearer; JSON uses R-OK/P0 from 01a with the single TestData field mutation |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 500. Nếu chặn trước Billing: xác nhận không có User/Subscription/refresh-token và Billing call count=0. Khi lỗi phát sinh từ/sau Billing: đối chiếu số call/outcome và xác nhận transaction/rollback đúng Expected. Trong mọi nhánh, response không chứa PasswordHash/password/PAN/CVV. Xác nhận Billing call count/outcome phù hợp với nhánh Expected; chỉ tạo subscription/token sau đăng ký thành công; không log hoặc trả credential/card data. Expected theo source/acceptance: At most one account and one checkout; losers receive controlled conflict/validation, not unhandled 500 [Đối chiếu cho biến thể: Concurrent uniqueness race: Fresh SQL test DB · all requests released by a barrier — same email; 10 concurrent register requests; distinct other field values] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: AuthService duplicate check; ApplicationDbContext unique indexes. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 126. ID-REG-0126 — Chống đua tranh đăng ký đồng thời [Fresh SQL test DB · all requests released by a barrier] — same email; 25 concurrent register requests; distinct other field values [ID-REG-0126]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 126 |
| 2 | **ID/Mã kiểm thử** | ID-REG-0126 |
| 3 | **Tên kiểm thử** | Chống đua tranh đăng ký đồng thời [Fresh SQL test DB · all requests released by a barrier] — same email; 25 concurrent register requests; distinct other field values [ID-REG-0126] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Register concurrency' khi 'Concurrent uniqueness race' bằng dữ liệu 'same email; 25 concurrent register requests; distinct other field values'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Fresh SQL test DB; all requests released by a barrier |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Cấu hình Billing stub thành công/từ chối/lỗi đúng case; ghi số lần gọi và dữ liệu được forward. 3) Thực hiện chính xác: POST /api/auth/register; no bearer; JSON uses R-OK/P0 from 01a with the single TestData field mutation. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Concurrent uniqueness race: Fresh SQL test DB · all requests released by a barrier — same email; 25 concurrent register requests; distinct other field values]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: Fresh SQL test DB · all requests released by a barrier] Payload nền: {"username":"qa_reg_ID_REG_0126","fullName":"QA Registration ID_REG_0126","email":"qa.reg.ID_REG_0126@example.com","password":"QaPass#2026!","confirmPassword":"QaPass#2026!","phone":"+1-555-0100","planType":"MONTHLY","cardHolderName":"QA TEST","cardNumber":"4242424242424242","expiryDate":"12/40","cvv":"123"}; chỉ thay đổi dữ liệu này: same email; 25 concurrent register requests; distinct other field values.  Thẻ là dữ liệu test. POST /api/auth/register; no bearer; JSON uses R-OK/P0 from 01a with the single TestData field mutation |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 500. Nếu chặn trước Billing: xác nhận không có User/Subscription/refresh-token và Billing call count=0. Khi lỗi phát sinh từ/sau Billing: đối chiếu số call/outcome và xác nhận transaction/rollback đúng Expected. Trong mọi nhánh, response không chứa PasswordHash/password/PAN/CVV. Xác nhận Billing call count/outcome phù hợp với nhánh Expected; chỉ tạo subscription/token sau đăng ký thành công; không log hoặc trả credential/card data. Expected theo source/acceptance: At most one account and one checkout; losers receive controlled conflict/validation, not unhandled 500 [Đối chiếu cho biến thể: Concurrent uniqueness race: Fresh SQL test DB · all requests released by a barrier — same email; 25 concurrent register requests; distinct other field values] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: AuthService duplicate check; ApplicationDbContext unique indexes. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 127. ID-REG-0127 — Chống đua tranh đăng ký đồng thời [Fresh SQL test DB · all requests released by a barrier] — same username; 2 concurrent register requests; distinct other field values [ID-REG-0127]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 127 |
| 2 | **ID/Mã kiểm thử** | ID-REG-0127 |
| 3 | **Tên kiểm thử** | Chống đua tranh đăng ký đồng thời [Fresh SQL test DB · all requests released by a barrier] — same username; 2 concurrent register requests; distinct other field values [ID-REG-0127] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Register concurrency' khi 'Concurrent uniqueness race' bằng dữ liệu 'same username; 2 concurrent register requests; distinct other field values'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Fresh SQL test DB; all requests released by a barrier |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Cấu hình Billing stub thành công/từ chối/lỗi đúng case; ghi số lần gọi và dữ liệu được forward. 3) Thực hiện chính xác: POST /api/auth/register; no bearer; JSON uses R-OK/P0 from 01a with the single TestData field mutation. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Concurrent uniqueness race: Fresh SQL test DB · all requests released by a barrier — same username; 2 concurrent register requests; distinct other field values]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: Fresh SQL test DB · all requests released by a barrier] Payload nền: {"username":"qa_reg_ID_REG_0127","fullName":"QA Registration ID_REG_0127","email":"qa.reg.ID_REG_0127@example.com","password":"QaPass#2026!","confirmPassword":"QaPass#2026!","phone":"+1-555-0100","planType":"MONTHLY","cardHolderName":"QA TEST","cardNumber":"4242424242424242","expiryDate":"12/40","cvv":"123"}; chỉ thay đổi dữ liệu này: same username; 2 concurrent register requests; distinct other field values.  Thẻ là dữ liệu test. POST /api/auth/register; no bearer; JSON uses R-OK/P0 from 01a with the single TestData field mutation |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 500. Nếu chặn trước Billing: xác nhận không có User/Subscription/refresh-token và Billing call count=0. Khi lỗi phát sinh từ/sau Billing: đối chiếu số call/outcome và xác nhận transaction/rollback đúng Expected. Trong mọi nhánh, response không chứa PasswordHash/password/PAN/CVV. Xác nhận Billing call count/outcome phù hợp với nhánh Expected; chỉ tạo subscription/token sau đăng ký thành công; không log hoặc trả credential/card data. Expected theo source/acceptance: At most one account and one checkout; losers receive controlled conflict/validation, not unhandled 500 [Đối chiếu cho biến thể: Concurrent uniqueness race: Fresh SQL test DB · all requests released by a barrier — same username; 2 concurrent register requests; distinct other field values] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: AuthService duplicate check; ApplicationDbContext unique indexes. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 128. ID-REG-0128 — Chống đua tranh đăng ký đồng thời [Fresh SQL test DB · all requests released by a barrier] — same username; 5 concurrent register requests; distinct other field values [ID-REG-0128]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 128 |
| 2 | **ID/Mã kiểm thử** | ID-REG-0128 |
| 3 | **Tên kiểm thử** | Chống đua tranh đăng ký đồng thời [Fresh SQL test DB · all requests released by a barrier] — same username; 5 concurrent register requests; distinct other field values [ID-REG-0128] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Register concurrency' khi 'Concurrent uniqueness race' bằng dữ liệu 'same username; 5 concurrent register requests; distinct other field values'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Fresh SQL test DB; all requests released by a barrier |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Cấu hình Billing stub thành công/từ chối/lỗi đúng case; ghi số lần gọi và dữ liệu được forward. 3) Thực hiện chính xác: POST /api/auth/register; no bearer; JSON uses R-OK/P0 from 01a with the single TestData field mutation. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Concurrent uniqueness race: Fresh SQL test DB · all requests released by a barrier — same username; 5 concurrent register requests; distinct other field values]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: Fresh SQL test DB · all requests released by a barrier] Payload nền: {"username":"qa_reg_ID_REG_0128","fullName":"QA Registration ID_REG_0128","email":"qa.reg.ID_REG_0128@example.com","password":"QaPass#2026!","confirmPassword":"QaPass#2026!","phone":"+1-555-0100","planType":"MONTHLY","cardHolderName":"QA TEST","cardNumber":"4242424242424242","expiryDate":"12/40","cvv":"123"}; chỉ thay đổi dữ liệu này: same username; 5 concurrent register requests; distinct other field values.  Thẻ là dữ liệu test. POST /api/auth/register; no bearer; JSON uses R-OK/P0 from 01a with the single TestData field mutation |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 500. Nếu chặn trước Billing: xác nhận không có User/Subscription/refresh-token và Billing call count=0. Khi lỗi phát sinh từ/sau Billing: đối chiếu số call/outcome và xác nhận transaction/rollback đúng Expected. Trong mọi nhánh, response không chứa PasswordHash/password/PAN/CVV. Xác nhận Billing call count/outcome phù hợp với nhánh Expected; chỉ tạo subscription/token sau đăng ký thành công; không log hoặc trả credential/card data. Expected theo source/acceptance: At most one account and one checkout; losers receive controlled conflict/validation, not unhandled 500 [Đối chiếu cho biến thể: Concurrent uniqueness race: Fresh SQL test DB · all requests released by a barrier — same username; 5 concurrent register requests; distinct other field values] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: AuthService duplicate check; ApplicationDbContext unique indexes. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 129. ID-REG-0129 — Chống đua tranh đăng ký đồng thời [Fresh SQL test DB · all requests released by a barrier] — same username; 10 concurrent register requests; distinct other field values [ID-REG-0129]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 129 |
| 2 | **ID/Mã kiểm thử** | ID-REG-0129 |
| 3 | **Tên kiểm thử** | Chống đua tranh đăng ký đồng thời [Fresh SQL test DB · all requests released by a barrier] — same username; 10 concurrent register requests; distinct other field values [ID-REG-0129] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Register concurrency' khi 'Concurrent uniqueness race' bằng dữ liệu 'same username; 10 concurrent register requests; distinct other field values'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Fresh SQL test DB; all requests released by a barrier |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Cấu hình Billing stub thành công/từ chối/lỗi đúng case; ghi số lần gọi và dữ liệu được forward. 3) Thực hiện chính xác: POST /api/auth/register; no bearer; JSON uses R-OK/P0 from 01a with the single TestData field mutation. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Concurrent uniqueness race: Fresh SQL test DB · all requests released by a barrier — same username; 10 concurrent register requests; distinct other field values]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: Fresh SQL test DB · all requests released by a barrier] Payload nền: {"username":"qa_reg_ID_REG_0129","fullName":"QA Registration ID_REG_0129","email":"qa.reg.ID_REG_0129@example.com","password":"QaPass#2026!","confirmPassword":"QaPass#2026!","phone":"+1-555-0100","planType":"MONTHLY","cardHolderName":"QA TEST","cardNumber":"4242424242424242","expiryDate":"12/40","cvv":"123"}; chỉ thay đổi dữ liệu này: same username; 10 concurrent register requests; distinct other field values.  Thẻ là dữ liệu test. POST /api/auth/register; no bearer; JSON uses R-OK/P0 from 01a with the single TestData field mutation |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 500. Nếu chặn trước Billing: xác nhận không có User/Subscription/refresh-token và Billing call count=0. Khi lỗi phát sinh từ/sau Billing: đối chiếu số call/outcome và xác nhận transaction/rollback đúng Expected. Trong mọi nhánh, response không chứa PasswordHash/password/PAN/CVV. Xác nhận Billing call count/outcome phù hợp với nhánh Expected; chỉ tạo subscription/token sau đăng ký thành công; không log hoặc trả credential/card data. Expected theo source/acceptance: At most one account and one checkout; losers receive controlled conflict/validation, not unhandled 500 [Đối chiếu cho biến thể: Concurrent uniqueness race: Fresh SQL test DB · all requests released by a barrier — same username; 10 concurrent register requests; distinct other field values] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: AuthService duplicate check; ApplicationDbContext unique indexes. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 130. ID-REG-0130 — Chống đua tranh đăng ký đồng thời [Fresh SQL test DB · all requests released by a barrier] — same username; 25 concurrent register requests; distinct other field values [ID-REG-0130]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 130 |
| 2 | **ID/Mã kiểm thử** | ID-REG-0130 |
| 3 | **Tên kiểm thử** | Chống đua tranh đăng ký đồng thời [Fresh SQL test DB · all requests released by a barrier] — same username; 25 concurrent register requests; distinct other field values [ID-REG-0130] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Register concurrency' khi 'Concurrent uniqueness race' bằng dữ liệu 'same username; 25 concurrent register requests; distinct other field values'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Fresh SQL test DB; all requests released by a barrier |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Cấu hình Billing stub thành công/từ chối/lỗi đúng case; ghi số lần gọi và dữ liệu được forward. 3) Thực hiện chính xác: POST /api/auth/register; no bearer; JSON uses R-OK/P0 from 01a with the single TestData field mutation. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Concurrent uniqueness race: Fresh SQL test DB · all requests released by a barrier — same username; 25 concurrent register requests; distinct other field values]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: Fresh SQL test DB · all requests released by a barrier] Payload nền: {"username":"qa_reg_ID_REG_0130","fullName":"QA Registration ID_REG_0130","email":"qa.reg.ID_REG_0130@example.com","password":"QaPass#2026!","confirmPassword":"QaPass#2026!","phone":"+1-555-0100","planType":"MONTHLY","cardHolderName":"QA TEST","cardNumber":"4242424242424242","expiryDate":"12/40","cvv":"123"}; chỉ thay đổi dữ liệu này: same username; 25 concurrent register requests; distinct other field values.  Thẻ là dữ liệu test. POST /api/auth/register; no bearer; JSON uses R-OK/P0 from 01a with the single TestData field mutation |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 500. Nếu chặn trước Billing: xác nhận không có User/Subscription/refresh-token và Billing call count=0. Khi lỗi phát sinh từ/sau Billing: đối chiếu số call/outcome và xác nhận transaction/rollback đúng Expected. Trong mọi nhánh, response không chứa PasswordHash/password/PAN/CVV. Xác nhận Billing call count/outcome phù hợp với nhánh Expected; chỉ tạo subscription/token sau đăng ký thành công; không log hoặc trả credential/card data. Expected theo source/acceptance: At most one account and one checkout; losers receive controlled conflict/validation, not unhandled 500 [Đối chiếu cho biến thể: Concurrent uniqueness race: Fresh SQL test DB · all requests released by a barrier — same username; 25 concurrent register requests; distinct other field values] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: AuthService duplicate check; ApplicationDbContext unique indexes. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 131. ID-REG-0131 — Chuẩn hóa chuỗi đầu vào đăng ký [Unique account data · Billing success stub] — field=email; representation=outer-spaces [ID-REG-0131]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 131 |
| 2 | **ID/Mã kiểm thử** | ID-REG-0131 |
| 3 | **Tên kiểm thử** | Chuẩn hóa chuỗi đầu vào đăng ký [Unique account data · Billing success stub] — field=email; representation=outer-spaces [ID-REG-0131] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Register normalization' khi 'Whitespace/case/Unicode handling' bằng dữ liệu 'field=email; representation=outer-spaces'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Unique account data; Billing success stub |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Cấu hình Billing stub thành công/từ chối/lỗi đúng case; ghi số lần gọi và dữ liệu được forward. 3) Thực hiện chính xác: POST /api/auth/register; no bearer; JSON uses R-OK/P0 from 01a with the single TestData field mutation. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Whitespace/case/Unicode handling: Unique account data · Billing success stub — field=email; representation=outer-spaces]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: Unique account data · Billing success stub] Payload nền: {"username":"qa_reg_ID_REG_0131","fullName":"QA Registration ID_REG_0131","email":"qa.reg.ID_REG_0131@example.com","password":"QaPass#2026!","confirmPassword":"QaPass#2026!","phone":"+1-555-0100","planType":"MONTHLY","cardHolderName":"QA TEST","cardNumber":"4242424242424242","expiryDate":"12/40","cvv":"123"}; chỉ thay đổi dữ liệu này: field=email; representation=outer-spaces. Concrete value for field = [string containing exactly 3 U+0020 spaces]. Thẻ là dữ liệu test. POST /api/auth/register; no bearer; JSON uses R-OK/P0 from 01a with the single TestData field mutation |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 400. Do lỗi chặn trước Billing: xác nhận không có User/Subscription/refresh-token và Billing call count=0. Trong mọi nhánh, response không chứa PasswordHash/password/PAN/CVV. Xác nhận Billing call count/outcome phù hợp với nhánh Expected; chỉ tạo subscription/token sau đăng ký thành công; không log hoặc trả credential/card data. Expected theo source/acceptance: Email is lowercase/trimmed; username/full name/phone are trimmed; invalid required values return 400; no duplicate can bypass normalization [Đối chiếu cho biến thể: Whitespace/case/Unicode handling: Unique account data · Billing success stub — field=email; representation=outer-spaces] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: AuthService.RegisterWithBillingAsync; AuthService.RegisterLegacyAsync. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 132. ID-REG-0132 — Chuẩn hóa chuỗi đầu vào đăng ký [Unique account data · Billing success stub] — field=email; representation=mixed-case-where-valid [ID-REG-0132]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 132 |
| 2 | **ID/Mã kiểm thử** | ID-REG-0132 |
| 3 | **Tên kiểm thử** | Chuẩn hóa chuỗi đầu vào đăng ký [Unique account data · Billing success stub] — field=email; representation=mixed-case-where-valid [ID-REG-0132] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Register normalization' khi 'Whitespace/case/Unicode handling' bằng dữ liệu 'field=email; representation=mixed-case-where-valid'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Unique account data; Billing success stub |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Cấu hình Billing stub thành công/từ chối/lỗi đúng case; ghi số lần gọi và dữ liệu được forward. 3) Thực hiện chính xác: POST /api/auth/register; no bearer; JSON uses R-OK/P0 from 01a with the single TestData field mutation. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Whitespace/case/Unicode handling: Unique account data · Billing success stub — field=email; representation=mixed-case-where-valid]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: Unique account data · Billing success stub] Payload nền: {"username":"qa_reg_ID_REG_0132","fullName":"QA Registration ID_REG_0132","email":"qa.reg.ID_REG_0132@example.com","password":"QaPass#2026!","confirmPassword":"QaPass#2026!","phone":"+1-555-0100","planType":"MONTHLY","cardHolderName":"QA TEST","cardNumber":"4242424242424242","expiryDate":"12/40","cvv":"123"}; chỉ thay đổi dữ liệu này: field=email; representation=mixed-case-where-valid. Concrete value for field = use exact literal/length represented by 'email; representation=mixed-case-where-valid'. Thẻ là dữ liệu test. POST /api/auth/register; no bearer; JSON uses R-OK/P0 from 01a with the single TestData field mutation |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 400. Do lỗi chặn trước Billing: xác nhận không có User/Subscription/refresh-token và Billing call count=0. Trong mọi nhánh, response không chứa PasswordHash/password/PAN/CVV. Xác nhận Billing call count/outcome phù hợp với nhánh Expected; chỉ tạo subscription/token sau đăng ký thành công; không log hoặc trả credential/card data. Expected theo source/acceptance: Email is lowercase/trimmed; username/full name/phone are trimmed; invalid required values return 400; no duplicate can bypass normalization [Đối chiếu cho biến thể: Whitespace/case/Unicode handling: Unique account data · Billing success stub — field=email; representation=mixed-case-where-valid] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: AuthService.RegisterWithBillingAsync; AuthService.RegisterLegacyAsync. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 133. ID-REG-0133 — Chuẩn hóa chuỗi đầu vào đăng ký [Unique account data · Billing success stub] — field=email; representation=unicode-normalization [ID-REG-0133]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 133 |
| 2 | **ID/Mã kiểm thử** | ID-REG-0133 |
| 3 | **Tên kiểm thử** | Chuẩn hóa chuỗi đầu vào đăng ký [Unique account data · Billing success stub] — field=email; representation=unicode-normalization [ID-REG-0133] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Register normalization' khi 'Whitespace/case/Unicode handling' bằng dữ liệu 'field=email; representation=unicode-normalization'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Unique account data; Billing success stub |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Cấu hình Billing stub thành công/từ chối/lỗi đúng case; ghi số lần gọi và dữ liệu được forward. 3) Thực hiện chính xác: POST /api/auth/register; no bearer; JSON uses R-OK/P0 from 01a with the single TestData field mutation. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Whitespace/case/Unicode handling: Unique account data · Billing success stub — field=email; representation=unicode-normalization]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: Unique account data · Billing success stub] Payload nền: {"username":"qa_reg_ID_REG_0133","fullName":"QA Registration ID_REG_0133","email":"qa.reg.ID_REG_0133@example.com","password":"QaPass#2026!","confirmPassword":"QaPass#2026!","phone":"+1-555-0100","planType":"MONTHLY","cardHolderName":"QA TEST","cardNumber":"4242424242424242","expiryDate":"12/40","cvv":"123"}; chỉ thay đổi dữ liệu này: field=email; representation=unicode-normalization. Concrete value for field = use exact literal/length represented by 'email; representation=unicode-normalization'. Thẻ là dữ liệu test. POST /api/auth/register; no bearer; JSON uses R-OK/P0 from 01a with the single TestData field mutation |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 400. Do lỗi chặn trước Billing: xác nhận không có User/Subscription/refresh-token và Billing call count=0. Trong mọi nhánh, response không chứa PasswordHash/password/PAN/CVV. Xác nhận Billing call count/outcome phù hợp với nhánh Expected; chỉ tạo subscription/token sau đăng ký thành công; không log hoặc trả credential/card data. Expected theo source/acceptance: Email is lowercase/trimmed; username/full name/phone are trimmed; invalid required values return 400; no duplicate can bypass normalization [Đối chiếu cho biến thể: Whitespace/case/Unicode handling: Unique account data · Billing success stub — field=email; representation=unicode-normalization] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: AuthService.RegisterWithBillingAsync; AuthService.RegisterLegacyAsync. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 134. ID-REG-0134 — Chuẩn hóa chuỗi đầu vào đăng ký [Unique account data · Billing success stub] — field=email; representation=empty-optional-or-required [ID-REG-0134]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 134 |
| 2 | **ID/Mã kiểm thử** | ID-REG-0134 |
| 3 | **Tên kiểm thử** | Chuẩn hóa chuỗi đầu vào đăng ký [Unique account data · Billing success stub] — field=email; representation=empty-optional-or-required [ID-REG-0134] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Register normalization' khi 'Whitespace/case/Unicode handling' bằng dữ liệu 'field=email; representation=empty-optional-or-required'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Unique account data; Billing success stub |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Cấu hình Billing stub thành công/từ chối/lỗi đúng case; ghi số lần gọi và dữ liệu được forward. 3) Thực hiện chính xác: POST /api/auth/register; no bearer; JSON uses R-OK/P0 from 01a with the single TestData field mutation. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Whitespace/case/Unicode handling: Unique account data · Billing success stub — field=email; representation=empty-optional-or-required]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: Unique account data · Billing success stub] Payload nền: {"username":"qa_reg_ID_REG_0134","fullName":"QA Registration ID_REG_0134","email":"qa.reg.ID_REG_0134@example.com","password":"QaPass#2026!","confirmPassword":"QaPass#2026!","phone":"+1-555-0100","planType":"MONTHLY","cardHolderName":"QA TEST","cardNumber":"4242424242424242","expiryDate":"12/40","cvv":"123"}; chỉ thay đổi dữ liệu này: field=email; representation=empty-optional-or-required. Concrete value for field = use exact literal/length represented by 'email; representation=empty-optional-or-required'. Thẻ là dữ liệu test. POST /api/auth/register; no bearer; JSON uses R-OK/P0 from 01a with the single TestData field mutation |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 400. Do lỗi chặn trước Billing: xác nhận không có User/Subscription/refresh-token và Billing call count=0. Trong mọi nhánh, response không chứa PasswordHash/password/PAN/CVV. Xác nhận Billing call count/outcome phù hợp với nhánh Expected; chỉ tạo subscription/token sau đăng ký thành công; không log hoặc trả credential/card data. Expected theo source/acceptance: Email is lowercase/trimmed; username/full name/phone are trimmed; invalid required values return 400; no duplicate can bypass normalization [Đối chiếu cho biến thể: Whitespace/case/Unicode handling: Unique account data · Billing success stub — field=email; representation=empty-optional-or-required] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: AuthService.RegisterWithBillingAsync; AuthService.RegisterLegacyAsync. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 135. ID-REG-0135 — Chuẩn hóa chuỗi đầu vào đăng ký [Unique account data · Billing success stub] — field=username; representation=outer-spaces [ID-REG-0135]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 135 |
| 2 | **ID/Mã kiểm thử** | ID-REG-0135 |
| 3 | **Tên kiểm thử** | Chuẩn hóa chuỗi đầu vào đăng ký [Unique account data · Billing success stub] — field=username; representation=outer-spaces [ID-REG-0135] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Register normalization' khi 'Whitespace/case/Unicode handling' bằng dữ liệu 'field=username; representation=outer-spaces'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Unique account data; Billing success stub |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Cấu hình Billing stub thành công/từ chối/lỗi đúng case; ghi số lần gọi và dữ liệu được forward. 3) Thực hiện chính xác: POST /api/auth/register; no bearer; JSON uses R-OK/P0 from 01a with the single TestData field mutation. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Whitespace/case/Unicode handling: Unique account data · Billing success stub — field=username; representation=outer-spaces]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: Unique account data · Billing success stub] Payload nền: {"username":"qa_reg_ID_REG_0135","fullName":"QA Registration ID_REG_0135","email":"qa.reg.ID_REG_0135@example.com","password":"QaPass#2026!","confirmPassword":"QaPass#2026!","phone":"+1-555-0100","planType":"MONTHLY","cardHolderName":"QA TEST","cardNumber":"4242424242424242","expiryDate":"12/40","cvv":"123"}; chỉ thay đổi dữ liệu này: field=username; representation=outer-spaces. Concrete value for field = [string containing exactly 3 U+0020 spaces]. Thẻ là dữ liệu test. POST /api/auth/register; no bearer; JSON uses R-OK/P0 from 01a with the single TestData field mutation |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 400. Do lỗi chặn trước Billing: xác nhận không có User/Subscription/refresh-token và Billing call count=0. Trong mọi nhánh, response không chứa PasswordHash/password/PAN/CVV. Xác nhận Billing call count/outcome phù hợp với nhánh Expected; chỉ tạo subscription/token sau đăng ký thành công; không log hoặc trả credential/card data. Expected theo source/acceptance: Email is lowercase/trimmed; username/full name/phone are trimmed; invalid required values return 400; no duplicate can bypass normalization [Đối chiếu cho biến thể: Whitespace/case/Unicode handling: Unique account data · Billing success stub — field=username; representation=outer-spaces] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: AuthService.RegisterWithBillingAsync; AuthService.RegisterLegacyAsync. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 136. ID-REG-0136 — Chuẩn hóa chuỗi đầu vào đăng ký [Unique account data · Billing success stub] — field=username; representation=mixed-case-where-valid [ID-REG-0136]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 136 |
| 2 | **ID/Mã kiểm thử** | ID-REG-0136 |
| 3 | **Tên kiểm thử** | Chuẩn hóa chuỗi đầu vào đăng ký [Unique account data · Billing success stub] — field=username; representation=mixed-case-where-valid [ID-REG-0136] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Register normalization' khi 'Whitespace/case/Unicode handling' bằng dữ liệu 'field=username; representation=mixed-case-where-valid'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Unique account data; Billing success stub |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Cấu hình Billing stub thành công/từ chối/lỗi đúng case; ghi số lần gọi và dữ liệu được forward. 3) Thực hiện chính xác: POST /api/auth/register; no bearer; JSON uses R-OK/P0 from 01a with the single TestData field mutation. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Whitespace/case/Unicode handling: Unique account data · Billing success stub — field=username; representation=mixed-case-where-valid]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: Unique account data · Billing success stub] Payload nền: {"username":"qa_reg_ID_REG_0136","fullName":"QA Registration ID_REG_0136","email":"qa.reg.ID_REG_0136@example.com","password":"QaPass#2026!","confirmPassword":"QaPass#2026!","phone":"+1-555-0100","planType":"MONTHLY","cardHolderName":"QA TEST","cardNumber":"4242424242424242","expiryDate":"12/40","cvv":"123"}; chỉ thay đổi dữ liệu này: field=username; representation=mixed-case-where-valid. Concrete value for field = use exact literal/length represented by 'username; representation=mixed-case-where-valid'. Thẻ là dữ liệu test. POST /api/auth/register; no bearer; JSON uses R-OK/P0 from 01a with the single TestData field mutation |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 400. Do lỗi chặn trước Billing: xác nhận không có User/Subscription/refresh-token và Billing call count=0. Trong mọi nhánh, response không chứa PasswordHash/password/PAN/CVV. Xác nhận Billing call count/outcome phù hợp với nhánh Expected; chỉ tạo subscription/token sau đăng ký thành công; không log hoặc trả credential/card data. Expected theo source/acceptance: Email is lowercase/trimmed; username/full name/phone are trimmed; invalid required values return 400; no duplicate can bypass normalization [Đối chiếu cho biến thể: Whitespace/case/Unicode handling: Unique account data · Billing success stub — field=username; representation=mixed-case-where-valid] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: AuthService.RegisterWithBillingAsync; AuthService.RegisterLegacyAsync. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 137. ID-REG-0137 — Chuẩn hóa chuỗi đầu vào đăng ký [Unique account data · Billing success stub] — field=username; representation=unicode-normalization [ID-REG-0137]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 137 |
| 2 | **ID/Mã kiểm thử** | ID-REG-0137 |
| 3 | **Tên kiểm thử** | Chuẩn hóa chuỗi đầu vào đăng ký [Unique account data · Billing success stub] — field=username; representation=unicode-normalization [ID-REG-0137] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Register normalization' khi 'Whitespace/case/Unicode handling' bằng dữ liệu 'field=username; representation=unicode-normalization'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Unique account data; Billing success stub |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Cấu hình Billing stub thành công/từ chối/lỗi đúng case; ghi số lần gọi và dữ liệu được forward. 3) Thực hiện chính xác: POST /api/auth/register; no bearer; JSON uses R-OK/P0 from 01a with the single TestData field mutation. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Whitespace/case/Unicode handling: Unique account data · Billing success stub — field=username; representation=unicode-normalization]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: Unique account data · Billing success stub] Payload nền: {"username":"qa_reg_ID_REG_0137","fullName":"QA Registration ID_REG_0137","email":"qa.reg.ID_REG_0137@example.com","password":"QaPass#2026!","confirmPassword":"QaPass#2026!","phone":"+1-555-0100","planType":"MONTHLY","cardHolderName":"QA TEST","cardNumber":"4242424242424242","expiryDate":"12/40","cvv":"123"}; chỉ thay đổi dữ liệu này: field=username; representation=unicode-normalization. Concrete value for field = use exact literal/length represented by 'username; representation=unicode-normalization'. Thẻ là dữ liệu test. POST /api/auth/register; no bearer; JSON uses R-OK/P0 from 01a with the single TestData field mutation |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 400. Do lỗi chặn trước Billing: xác nhận không có User/Subscription/refresh-token và Billing call count=0. Trong mọi nhánh, response không chứa PasswordHash/password/PAN/CVV. Xác nhận Billing call count/outcome phù hợp với nhánh Expected; chỉ tạo subscription/token sau đăng ký thành công; không log hoặc trả credential/card data. Expected theo source/acceptance: Email is lowercase/trimmed; username/full name/phone are trimmed; invalid required values return 400; no duplicate can bypass normalization [Đối chiếu cho biến thể: Whitespace/case/Unicode handling: Unique account data · Billing success stub — field=username; representation=unicode-normalization] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: AuthService.RegisterWithBillingAsync; AuthService.RegisterLegacyAsync. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 138. ID-REG-0138 — Chuẩn hóa chuỗi đầu vào đăng ký [Unique account data · Billing success stub] — field=username; representation=empty-optional-or-required [ID-REG-0138]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 138 |
| 2 | **ID/Mã kiểm thử** | ID-REG-0138 |
| 3 | **Tên kiểm thử** | Chuẩn hóa chuỗi đầu vào đăng ký [Unique account data · Billing success stub] — field=username; representation=empty-optional-or-required [ID-REG-0138] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Register normalization' khi 'Whitespace/case/Unicode handling' bằng dữ liệu 'field=username; representation=empty-optional-or-required'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Unique account data; Billing success stub |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Cấu hình Billing stub thành công/từ chối/lỗi đúng case; ghi số lần gọi và dữ liệu được forward. 3) Thực hiện chính xác: POST /api/auth/register; no bearer; JSON uses R-OK/P0 from 01a with the single TestData field mutation. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Whitespace/case/Unicode handling: Unique account data · Billing success stub — field=username; representation=empty-optional-or-required]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: Unique account data · Billing success stub] Payload nền: {"username":"qa_reg_ID_REG_0138","fullName":"QA Registration ID_REG_0138","email":"qa.reg.ID_REG_0138@example.com","password":"QaPass#2026!","confirmPassword":"QaPass#2026!","phone":"+1-555-0100","planType":"MONTHLY","cardHolderName":"QA TEST","cardNumber":"4242424242424242","expiryDate":"12/40","cvv":"123"}; chỉ thay đổi dữ liệu này: field=username; representation=empty-optional-or-required. Concrete value for field = use exact literal/length represented by 'username; representation=empty-optional-or-required'. Thẻ là dữ liệu test. POST /api/auth/register; no bearer; JSON uses R-OK/P0 from 01a with the single TestData field mutation |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 400. Do lỗi chặn trước Billing: xác nhận không có User/Subscription/refresh-token và Billing call count=0. Trong mọi nhánh, response không chứa PasswordHash/password/PAN/CVV. Xác nhận Billing call count/outcome phù hợp với nhánh Expected; chỉ tạo subscription/token sau đăng ký thành công; không log hoặc trả credential/card data. Expected theo source/acceptance: Email is lowercase/trimmed; username/full name/phone are trimmed; invalid required values return 400; no duplicate can bypass normalization [Đối chiếu cho biến thể: Whitespace/case/Unicode handling: Unique account data · Billing success stub — field=username; representation=empty-optional-or-required] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: AuthService.RegisterWithBillingAsync; AuthService.RegisterLegacyAsync. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 139. ID-REG-0139 — Chuẩn hóa chuỗi đầu vào đăng ký [Unique account data · Billing success stub] — field=fullName; representation=outer-spaces [ID-REG-0139]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 139 |
| 2 | **ID/Mã kiểm thử** | ID-REG-0139 |
| 3 | **Tên kiểm thử** | Chuẩn hóa chuỗi đầu vào đăng ký [Unique account data · Billing success stub] — field=fullName; representation=outer-spaces [ID-REG-0139] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Register normalization' khi 'Whitespace/case/Unicode handling' bằng dữ liệu 'field=fullName; representation=outer-spaces'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Unique account data; Billing success stub |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Cấu hình Billing stub thành công/từ chối/lỗi đúng case; ghi số lần gọi và dữ liệu được forward. 3) Thực hiện chính xác: POST /api/auth/register; no bearer; JSON uses R-OK/P0 from 01a with the single TestData field mutation. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Whitespace/case/Unicode handling: Unique account data · Billing success stub — field=fullName; representation=outer-spaces]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: Unique account data · Billing success stub] Payload nền: {"username":"qa_reg_ID_REG_0139","fullName":"QA Registration ID_REG_0139","email":"qa.reg.ID_REG_0139@example.com","password":"QaPass#2026!","confirmPassword":"QaPass#2026!","phone":"+1-555-0100","planType":"MONTHLY","cardHolderName":"QA TEST","cardNumber":"4242424242424242","expiryDate":"12/40","cvv":"123"}; chỉ thay đổi dữ liệu này: field=fullName; representation=outer-spaces. Concrete value for field = [string containing exactly 3 U+0020 spaces]. Thẻ là dữ liệu test. POST /api/auth/register; no bearer; JSON uses R-OK/P0 from 01a with the single TestData field mutation |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 400. Do lỗi chặn trước Billing: xác nhận không có User/Subscription/refresh-token và Billing call count=0. Trong mọi nhánh, response không chứa PasswordHash/password/PAN/CVV. Xác nhận Billing call count/outcome phù hợp với nhánh Expected; chỉ tạo subscription/token sau đăng ký thành công; không log hoặc trả credential/card data. Expected theo source/acceptance: Email is lowercase/trimmed; username/full name/phone are trimmed; invalid required values return 400; no duplicate can bypass normalization [Đối chiếu cho biến thể: Whitespace/case/Unicode handling: Unique account data · Billing success stub — field=fullName; representation=outer-spaces] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: AuthService.RegisterWithBillingAsync; AuthService.RegisterLegacyAsync. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 140. ID-REG-0140 — Chuẩn hóa chuỗi đầu vào đăng ký [Unique account data · Billing success stub] — field=fullName; representation=mixed-case-where-valid [ID-REG-0140]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 140 |
| 2 | **ID/Mã kiểm thử** | ID-REG-0140 |
| 3 | **Tên kiểm thử** | Chuẩn hóa chuỗi đầu vào đăng ký [Unique account data · Billing success stub] — field=fullName; representation=mixed-case-where-valid [ID-REG-0140] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Register normalization' khi 'Whitespace/case/Unicode handling' bằng dữ liệu 'field=fullName; representation=mixed-case-where-valid'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Unique account data; Billing success stub |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Cấu hình Billing stub thành công/từ chối/lỗi đúng case; ghi số lần gọi và dữ liệu được forward. 3) Thực hiện chính xác: POST /api/auth/register; no bearer; JSON uses R-OK/P0 from 01a with the single TestData field mutation. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Whitespace/case/Unicode handling: Unique account data · Billing success stub — field=fullName; representation=mixed-case-where-valid]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: Unique account data · Billing success stub] Payload nền: {"username":"qa_reg_ID_REG_0140","fullName":"QA Registration ID_REG_0140","email":"qa.reg.ID_REG_0140@example.com","password":"QaPass#2026!","confirmPassword":"QaPass#2026!","phone":"+1-555-0100","planType":"MONTHLY","cardHolderName":"QA TEST","cardNumber":"4242424242424242","expiryDate":"12/40","cvv":"123"}; chỉ thay đổi dữ liệu này: field=fullName; representation=mixed-case-where-valid. Concrete value for field = use exact literal/length represented by 'fullName; representation=mixed-case-where-valid'. Thẻ là dữ liệu test. POST /api/auth/register; no bearer; JSON uses R-OK/P0 from 01a with the single TestData field mutation |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 400. Do lỗi chặn trước Billing: xác nhận không có User/Subscription/refresh-token và Billing call count=0. Trong mọi nhánh, response không chứa PasswordHash/password/PAN/CVV. Xác nhận Billing call count/outcome phù hợp với nhánh Expected; chỉ tạo subscription/token sau đăng ký thành công; không log hoặc trả credential/card data. Expected theo source/acceptance: Email is lowercase/trimmed; username/full name/phone are trimmed; invalid required values return 400; no duplicate can bypass normalization [Đối chiếu cho biến thể: Whitespace/case/Unicode handling: Unique account data · Billing success stub — field=fullName; representation=mixed-case-where-valid] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: AuthService.RegisterWithBillingAsync; AuthService.RegisterLegacyAsync. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 141. ID-REG-0141 — Chuẩn hóa chuỗi đầu vào đăng ký [Unique account data · Billing success stub] — field=fullName; representation=unicode-normalization [ID-REG-0141]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 141 |
| 2 | **ID/Mã kiểm thử** | ID-REG-0141 |
| 3 | **Tên kiểm thử** | Chuẩn hóa chuỗi đầu vào đăng ký [Unique account data · Billing success stub] — field=fullName; representation=unicode-normalization [ID-REG-0141] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Register normalization' khi 'Whitespace/case/Unicode handling' bằng dữ liệu 'field=fullName; representation=unicode-normalization'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Unique account data; Billing success stub |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Cấu hình Billing stub thành công/từ chối/lỗi đúng case; ghi số lần gọi và dữ liệu được forward. 3) Thực hiện chính xác: POST /api/auth/register; no bearer; JSON uses R-OK/P0 from 01a with the single TestData field mutation. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Whitespace/case/Unicode handling: Unique account data · Billing success stub — field=fullName; representation=unicode-normalization]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: Unique account data · Billing success stub] Payload nền: {"username":"qa_reg_ID_REG_0141","fullName":"QA Registration ID_REG_0141","email":"qa.reg.ID_REG_0141@example.com","password":"QaPass#2026!","confirmPassword":"QaPass#2026!","phone":"+1-555-0100","planType":"MONTHLY","cardHolderName":"QA TEST","cardNumber":"4242424242424242","expiryDate":"12/40","cvv":"123"}; chỉ thay đổi dữ liệu này: field=fullName; representation=unicode-normalization. Concrete value for field = use exact literal/length represented by 'fullName; representation=unicode-normalization'. Thẻ là dữ liệu test. POST /api/auth/register; no bearer; JSON uses R-OK/P0 from 01a with the single TestData field mutation |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 400. Do lỗi chặn trước Billing: xác nhận không có User/Subscription/refresh-token và Billing call count=0. Trong mọi nhánh, response không chứa PasswordHash/password/PAN/CVV. Xác nhận Billing call count/outcome phù hợp với nhánh Expected; chỉ tạo subscription/token sau đăng ký thành công; không log hoặc trả credential/card data. Expected theo source/acceptance: Email is lowercase/trimmed; username/full name/phone are trimmed; invalid required values return 400; no duplicate can bypass normalization [Đối chiếu cho biến thể: Whitespace/case/Unicode handling: Unique account data · Billing success stub — field=fullName; representation=unicode-normalization] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: AuthService.RegisterWithBillingAsync; AuthService.RegisterLegacyAsync. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 142. ID-REG-0142 — Chuẩn hóa chuỗi đầu vào đăng ký [Unique account data · Billing success stub] — field=fullName; representation=empty-optional-or-required [ID-REG-0142]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 142 |
| 2 | **ID/Mã kiểm thử** | ID-REG-0142 |
| 3 | **Tên kiểm thử** | Chuẩn hóa chuỗi đầu vào đăng ký [Unique account data · Billing success stub] — field=fullName; representation=empty-optional-or-required [ID-REG-0142] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Register normalization' khi 'Whitespace/case/Unicode handling' bằng dữ liệu 'field=fullName; representation=empty-optional-or-required'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Unique account data; Billing success stub |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Cấu hình Billing stub thành công/từ chối/lỗi đúng case; ghi số lần gọi và dữ liệu được forward. 3) Thực hiện chính xác: POST /api/auth/register; no bearer; JSON uses R-OK/P0 from 01a with the single TestData field mutation. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Whitespace/case/Unicode handling: Unique account data · Billing success stub — field=fullName; representation=empty-optional-or-required]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: Unique account data · Billing success stub] Payload nền: {"username":"qa_reg_ID_REG_0142","fullName":"QA Registration ID_REG_0142","email":"qa.reg.ID_REG_0142@example.com","password":"QaPass#2026!","confirmPassword":"QaPass#2026!","phone":"+1-555-0100","planType":"MONTHLY","cardHolderName":"QA TEST","cardNumber":"4242424242424242","expiryDate":"12/40","cvv":"123"}; chỉ thay đổi dữ liệu này: field=fullName; representation=empty-optional-or-required. Concrete value for field = use exact literal/length represented by 'fullName; representation=empty-optional-or-required'. Thẻ là dữ liệu test. POST /api/auth/register; no bearer; JSON uses R-OK/P0 from 01a with the single TestData field mutation |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 400. Do lỗi chặn trước Billing: xác nhận không có User/Subscription/refresh-token và Billing call count=0. Trong mọi nhánh, response không chứa PasswordHash/password/PAN/CVV. Xác nhận Billing call count/outcome phù hợp với nhánh Expected; chỉ tạo subscription/token sau đăng ký thành công; không log hoặc trả credential/card data. Expected theo source/acceptance: Email is lowercase/trimmed; username/full name/phone are trimmed; invalid required values return 400; no duplicate can bypass normalization [Đối chiếu cho biến thể: Whitespace/case/Unicode handling: Unique account data · Billing success stub — field=fullName; representation=empty-optional-or-required] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: AuthService.RegisterWithBillingAsync; AuthService.RegisterLegacyAsync. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 143. ID-REG-0143 — Chuẩn hóa chuỗi đầu vào đăng ký [Unique account data · Billing success stub] — field=phone; representation=outer-spaces [ID-REG-0143]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 143 |
| 2 | **ID/Mã kiểm thử** | ID-REG-0143 |
| 3 | **Tên kiểm thử** | Chuẩn hóa chuỗi đầu vào đăng ký [Unique account data · Billing success stub] — field=phone; representation=outer-spaces [ID-REG-0143] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Register normalization' khi 'Whitespace/case/Unicode handling' bằng dữ liệu 'field=phone; representation=outer-spaces'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Unique account data; Billing success stub |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Cấu hình Billing stub thành công/từ chối/lỗi đúng case; ghi số lần gọi và dữ liệu được forward. 3) Thực hiện chính xác: POST /api/auth/register; no bearer; JSON uses R-OK/P0 from 01a with the single TestData field mutation. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Whitespace/case/Unicode handling: Unique account data · Billing success stub — field=phone; representation=outer-spaces]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: Unique account data · Billing success stub] Payload nền: {"username":"qa_reg_ID_REG_0143","fullName":"QA Registration ID_REG_0143","email":"qa.reg.ID_REG_0143@example.com","password":"QaPass#2026!","confirmPassword":"QaPass#2026!","phone":"+1-555-0100","planType":"MONTHLY","cardHolderName":"QA TEST","cardNumber":"4242424242424242","expiryDate":"12/40","cvv":"123"}; chỉ thay đổi dữ liệu này: field=phone; representation=outer-spaces. Concrete value for field = [string containing exactly 3 U+0020 spaces]. Thẻ là dữ liệu test. POST /api/auth/register; no bearer; JSON uses R-OK/P0 from 01a with the single TestData field mutation |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 400. Do lỗi chặn trước Billing: xác nhận không có User/Subscription/refresh-token và Billing call count=0. Trong mọi nhánh, response không chứa PasswordHash/password/PAN/CVV. Xác nhận Billing call count/outcome phù hợp với nhánh Expected; chỉ tạo subscription/token sau đăng ký thành công; không log hoặc trả credential/card data. Expected theo source/acceptance: Email is lowercase/trimmed; username/full name/phone are trimmed; invalid required values return 400; no duplicate can bypass normalization [Đối chiếu cho biến thể: Whitespace/case/Unicode handling: Unique account data · Billing success stub — field=phone; representation=outer-spaces] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: AuthService.RegisterWithBillingAsync; AuthService.RegisterLegacyAsync. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 144. ID-REG-0144 — Chuẩn hóa chuỗi đầu vào đăng ký [Unique account data · Billing success stub] — field=phone; representation=mixed-case-where-valid [ID-REG-0144]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 144 |
| 2 | **ID/Mã kiểm thử** | ID-REG-0144 |
| 3 | **Tên kiểm thử** | Chuẩn hóa chuỗi đầu vào đăng ký [Unique account data · Billing success stub] — field=phone; representation=mixed-case-where-valid [ID-REG-0144] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Register normalization' khi 'Whitespace/case/Unicode handling' bằng dữ liệu 'field=phone; representation=mixed-case-where-valid'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Unique account data; Billing success stub |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Cấu hình Billing stub thành công/từ chối/lỗi đúng case; ghi số lần gọi và dữ liệu được forward. 3) Thực hiện chính xác: POST /api/auth/register; no bearer; JSON uses R-OK/P0 from 01a with the single TestData field mutation. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Whitespace/case/Unicode handling: Unique account data · Billing success stub — field=phone; representation=mixed-case-where-valid]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: Unique account data · Billing success stub] Payload nền: {"username":"qa_reg_ID_REG_0144","fullName":"QA Registration ID_REG_0144","email":"qa.reg.ID_REG_0144@example.com","password":"QaPass#2026!","confirmPassword":"QaPass#2026!","phone":"+1-555-0100","planType":"MONTHLY","cardHolderName":"QA TEST","cardNumber":"4242424242424242","expiryDate":"12/40","cvv":"123"}; chỉ thay đổi dữ liệu này: field=phone; representation=mixed-case-where-valid. Concrete value for field = use exact literal/length represented by 'phone; representation=mixed-case-where-valid'. Thẻ là dữ liệu test. POST /api/auth/register; no bearer; JSON uses R-OK/P0 from 01a with the single TestData field mutation |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 400. Do lỗi chặn trước Billing: xác nhận không có User/Subscription/refresh-token và Billing call count=0. Trong mọi nhánh, response không chứa PasswordHash/password/PAN/CVV. Xác nhận Billing call count/outcome phù hợp với nhánh Expected; chỉ tạo subscription/token sau đăng ký thành công; không log hoặc trả credential/card data. Expected theo source/acceptance: Email is lowercase/trimmed; username/full name/phone are trimmed; invalid required values return 400; no duplicate can bypass normalization [Đối chiếu cho biến thể: Whitespace/case/Unicode handling: Unique account data · Billing success stub — field=phone; representation=mixed-case-where-valid] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: AuthService.RegisterWithBillingAsync; AuthService.RegisterLegacyAsync. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 145. ID-REG-0145 — Chuẩn hóa chuỗi đầu vào đăng ký [Unique account data · Billing success stub] — field=phone; representation=unicode-normalization [ID-REG-0145]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 145 |
| 2 | **ID/Mã kiểm thử** | ID-REG-0145 |
| 3 | **Tên kiểm thử** | Chuẩn hóa chuỗi đầu vào đăng ký [Unique account data · Billing success stub] — field=phone; representation=unicode-normalization [ID-REG-0145] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Register normalization' khi 'Whitespace/case/Unicode handling' bằng dữ liệu 'field=phone; representation=unicode-normalization'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Unique account data; Billing success stub |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Cấu hình Billing stub thành công/từ chối/lỗi đúng case; ghi số lần gọi và dữ liệu được forward. 3) Thực hiện chính xác: POST /api/auth/register; no bearer; JSON uses R-OK/P0 from 01a with the single TestData field mutation. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Whitespace/case/Unicode handling: Unique account data · Billing success stub — field=phone; representation=unicode-normalization]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: Unique account data · Billing success stub] Payload nền: {"username":"qa_reg_ID_REG_0145","fullName":"QA Registration ID_REG_0145","email":"qa.reg.ID_REG_0145@example.com","password":"QaPass#2026!","confirmPassword":"QaPass#2026!","phone":"+1-555-0100","planType":"MONTHLY","cardHolderName":"QA TEST","cardNumber":"4242424242424242","expiryDate":"12/40","cvv":"123"}; chỉ thay đổi dữ liệu này: field=phone; representation=unicode-normalization. Concrete value for field = use exact literal/length represented by 'phone; representation=unicode-normalization'. Thẻ là dữ liệu test. POST /api/auth/register; no bearer; JSON uses R-OK/P0 from 01a with the single TestData field mutation |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 400. Do lỗi chặn trước Billing: xác nhận không có User/Subscription/refresh-token và Billing call count=0. Trong mọi nhánh, response không chứa PasswordHash/password/PAN/CVV. Xác nhận Billing call count/outcome phù hợp với nhánh Expected; chỉ tạo subscription/token sau đăng ký thành công; không log hoặc trả credential/card data. Expected theo source/acceptance: Email is lowercase/trimmed; username/full name/phone are trimmed; invalid required values return 400; no duplicate can bypass normalization [Đối chiếu cho biến thể: Whitespace/case/Unicode handling: Unique account data · Billing success stub — field=phone; representation=unicode-normalization] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: AuthService.RegisterWithBillingAsync; AuthService.RegisterLegacyAsync. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 146. ID-REG-0146 — Chuẩn hóa chuỗi đầu vào đăng ký [Unique account data · Billing success stub] — field=phone; representation=empty-optional-or-required [ID-REG-0146]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 146 |
| 2 | **ID/Mã kiểm thử** | ID-REG-0146 |
| 3 | **Tên kiểm thử** | Chuẩn hóa chuỗi đầu vào đăng ký [Unique account data · Billing success stub] — field=phone; representation=empty-optional-or-required [ID-REG-0146] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Register normalization' khi 'Whitespace/case/Unicode handling' bằng dữ liệu 'field=phone; representation=empty-optional-or-required'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Unique account data; Billing success stub |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Cấu hình Billing stub thành công/từ chối/lỗi đúng case; ghi số lần gọi và dữ liệu được forward. 3) Thực hiện chính xác: POST /api/auth/register; no bearer; JSON uses R-OK/P0 from 01a with the single TestData field mutation. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Whitespace/case/Unicode handling: Unique account data · Billing success stub — field=phone; representation=empty-optional-or-required]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: Unique account data · Billing success stub] Payload nền: {"username":"qa_reg_ID_REG_0146","fullName":"QA Registration ID_REG_0146","email":"qa.reg.ID_REG_0146@example.com","password":"QaPass#2026!","confirmPassword":"QaPass#2026!","phone":"+1-555-0100","planType":"MONTHLY","cardHolderName":"QA TEST","cardNumber":"4242424242424242","expiryDate":"12/40","cvv":"123"}; chỉ thay đổi dữ liệu này: field=phone; representation=empty-optional-or-required. Concrete value for field = use exact literal/length represented by 'phone; representation=empty-optional-or-required'. Thẻ là dữ liệu test. POST /api/auth/register; no bearer; JSON uses R-OK/P0 from 01a with the single TestData field mutation |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 400. Do lỗi chặn trước Billing: xác nhận không có User/Subscription/refresh-token và Billing call count=0. Trong mọi nhánh, response không chứa PasswordHash/password/PAN/CVV. Xác nhận Billing call count/outcome phù hợp với nhánh Expected; chỉ tạo subscription/token sau đăng ký thành công; không log hoặc trả credential/card data. Expected theo source/acceptance: Email is lowercase/trimmed; username/full name/phone are trimmed; invalid required values return 400; no duplicate can bypass normalization [Đối chiếu cho biến thể: Whitespace/case/Unicode handling: Unique account data · Billing success stub — field=phone; representation=empty-optional-or-required] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: AuthService.RegisterWithBillingAsync; AuthService.RegisterLegacyAsync. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 147. ID-REG-0147 — Kiểm tra toàn vẹn phản hồi Billing khi đăng ký [Billing client stub returns a structurally valid but inconsistent DTO] — Billing UserId differs from new user [ID-REG-0147]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 147 |
| 2 | **ID/Mã kiểm thử** | ID-REG-0147 |
| 3 | **Tên kiểm thử** | Kiểm tra toàn vẹn phản hồi Billing khi đăng ký [Billing client stub returns a structurally valid but inconsistent DTO] — Billing UserId differs from new user [ID-REG-0147] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Register Billing response integrity' khi 'Validate returned subscription contract' bằng dữ liệu 'Billing UserId differs from new user'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Billing client stub returns a structurally valid but inconsistent DTO |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Cấu hình Billing stub thành công/từ chối/lỗi đúng case; ghi số lần gọi và dữ liệu được forward. 3) Thực hiện chính xác: POST /api/auth/register; no bearer; JSON uses R-OK/P0 from 01a with the single TestData field mutation. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Validate returned subscription contract: Billing client stub returns a structurally valid but inconsistent DTO — Billing UserId differs from new user]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: Billing client stub returns a structurally valid but inconsistent DTO] Payload nền: {"username":"qa_reg_ID_REG_0147","fullName":"QA Registration ID_REG_0147","email":"qa.reg.ID_REG_0147@example.com","password":"QaPass#2026!","confirmPassword":"QaPass#2026!","phone":"+1-555-0100","planType":"MONTHLY","cardHolderName":"QA TEST","cardNumber":"4242424242424242","expiryDate":"12/40","cvv":"123"}; chỉ thay đổi dữ liệu này: Billing UserId differs from new user.  Thẻ là dữ liệu test. POST /api/auth/register; no bearer; JSON uses R-OK/P0 from 01a with the single TestData field mutation |
| 8 | **Kết quả mong đợi** | Xác nhận phản hồi HTTP và trạng thái giao dịch khớp chính xác hợp đồng nguồn. Ở nhánh chấp nhận đăng ký (201): xác nhận đúng một User role MEMBER, một Subscription và refresh-token ở trạng thái dự kiến; đối chiếu dữ liệu Billing đã nhận. Ở nhánh từ chối trước Billing: xác nhận không có User/Subscription/refresh-token và Billing call count=0. Ở nhánh lỗi từ/sau Billing: đối chiếu số call/outcome và xác nhận transaction/rollback đúng Expected. Trong mọi nhánh, response không chứa PasswordHash/password/PAN/CVV. Xác nhận Billing call count/outcome phù hợp với nhánh Expected; chỉ tạo subscription/token sau đăng ký thành công; không log hoặc trả credential/card data. Expected theo source/acceptance: Reject or quarantine inconsistent Billing response; do not issue active member token with wrong user/plan/amount [Đối chiếu cho biến thể: Validate returned subscription contract: Billing client stub returns a structurally valid but inconsistent DTO — Billing UserId differs from new user] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: AuthService.ApplySubscription; BillingSubscriptionDto. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 148. ID-REG-0148 — Kiểm tra toàn vẹn phản hồi Billing khi đăng ký [Billing client stub returns a structurally valid but inconsistent DTO] — Billing returns YEARLY for MONTHLY request [ID-REG-0148]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 148 |
| 2 | **ID/Mã kiểm thử** | ID-REG-0148 |
| 3 | **Tên kiểm thử** | Kiểm tra toàn vẹn phản hồi Billing khi đăng ký [Billing client stub returns a structurally valid but inconsistent DTO] — Billing returns YEARLY for MONTHLY request [ID-REG-0148] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Register Billing response integrity' khi 'Validate returned subscription contract' bằng dữ liệu 'Billing returns YEARLY for MONTHLY request'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Billing client stub returns a structurally valid but inconsistent DTO |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Cấu hình Billing stub thành công/từ chối/lỗi đúng case; ghi số lần gọi và dữ liệu được forward. 3) Thực hiện chính xác: POST /api/auth/register; no bearer; JSON uses R-OK/P0 from 01a with the single TestData field mutation. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Validate returned subscription contract: Billing client stub returns a structurally valid but inconsistent DTO — Billing returns YEARLY for MONTHLY request]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: Billing client stub returns a structurally valid but inconsistent DTO] Payload nền: {"username":"qa_reg_ID_REG_0148","fullName":"QA Registration ID_REG_0148","email":"qa.reg.ID_REG_0148@example.com","password":"QaPass#2026!","confirmPassword":"QaPass#2026!","phone":"+1-555-0100","planType":"MONTHLY","cardHolderName":"QA TEST","cardNumber":"4242424242424242","expiryDate":"12/40","cvv":"123"}; chỉ thay đổi dữ liệu này: Billing returns YEARLY for MONTHLY request.  Thẻ là dữ liệu test. POST /api/auth/register; no bearer; JSON uses R-OK/P0 from 01a with the single TestData field mutation |
| 8 | **Kết quả mong đợi** | Xác nhận phản hồi HTTP và trạng thái giao dịch khớp chính xác hợp đồng nguồn. Ở nhánh chấp nhận đăng ký (201): xác nhận đúng một User role MEMBER, một Subscription và refresh-token ở trạng thái dự kiến; đối chiếu dữ liệu Billing đã nhận. Ở nhánh từ chối trước Billing: xác nhận không có User/Subscription/refresh-token và Billing call count=0. Ở nhánh lỗi từ/sau Billing: đối chiếu số call/outcome và xác nhận transaction/rollback đúng Expected. Trong mọi nhánh, response không chứa PasswordHash/password/PAN/CVV. Xác nhận Billing call count/outcome phù hợp với nhánh Expected; chỉ tạo subscription/token sau đăng ký thành công; không log hoặc trả credential/card data. Expected theo source/acceptance: Reject or quarantine inconsistent Billing response; do not issue active member token with wrong user/plan/amount [Đối chiếu cho biến thể: Validate returned subscription contract: Billing client stub returns a structurally valid but inconsistent DTO — Billing returns YEARLY for MONTHLY request] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: AuthService.ApplySubscription; BillingSubscriptionDto. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 149. ID-REG-0149 — Kiểm tra toàn vẹn phản hồi Billing khi đăng ký [Billing client stub returns a structurally valid but inconsistent DTO] — Billing amount differs from server price [ID-REG-0149]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 149 |
| 2 | **ID/Mã kiểm thử** | ID-REG-0149 |
| 3 | **Tên kiểm thử** | Kiểm tra toàn vẹn phản hồi Billing khi đăng ký [Billing client stub returns a structurally valid but inconsistent DTO] — Billing amount differs from server price [ID-REG-0149] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Register Billing response integrity' khi 'Validate returned subscription contract' bằng dữ liệu 'Billing amount differs from server price'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Billing client stub returns a structurally valid but inconsistent DTO |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Cấu hình Billing stub thành công/từ chối/lỗi đúng case; ghi số lần gọi và dữ liệu được forward. 3) Thực hiện chính xác: POST /api/auth/register; no bearer; JSON uses R-OK/P0 from 01a with the single TestData field mutation. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Validate returned subscription contract: Billing client stub returns a structurally valid but inconsistent DTO — Billing amount differs from server price]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: Billing client stub returns a structurally valid but inconsistent DTO] Payload nền: {"username":"qa_reg_ID_REG_0149","fullName":"QA Registration ID_REG_0149","email":"qa.reg.ID_REG_0149@example.com","password":"QaPass#2026!","confirmPassword":"QaPass#2026!","phone":"+1-555-0100","planType":"MONTHLY","cardHolderName":"QA TEST","cardNumber":"4242424242424242","expiryDate":"12/40","cvv":"123"}; chỉ thay đổi dữ liệu này: Billing amount differs from server price.  Thẻ là dữ liệu test. POST /api/auth/register; no bearer; JSON uses R-OK/P0 from 01a with the single TestData field mutation |
| 8 | **Kết quả mong đợi** | Xác nhận phản hồi HTTP và trạng thái giao dịch khớp chính xác hợp đồng nguồn. Ở nhánh chấp nhận đăng ký (201): xác nhận đúng một User role MEMBER, một Subscription và refresh-token ở trạng thái dự kiến; đối chiếu dữ liệu Billing đã nhận. Ở nhánh từ chối trước Billing: xác nhận không có User/Subscription/refresh-token và Billing call count=0. Ở nhánh lỗi từ/sau Billing: đối chiếu số call/outcome và xác nhận transaction/rollback đúng Expected. Trong mọi nhánh, response không chứa PasswordHash/password/PAN/CVV. Xác nhận Billing call count/outcome phù hợp với nhánh Expected; chỉ tạo subscription/token sau đăng ký thành công; không log hoặc trả credential/card data. Expected theo source/acceptance: Reject or quarantine inconsistent Billing response; do not issue active member token with wrong user/plan/amount [Đối chiếu cho biến thể: Validate returned subscription contract: Billing client stub returns a structurally valid but inconsistent DTO — Billing amount differs from server price] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: AuthService.ApplySubscription; BillingSubscriptionDto. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 150. ID-REG-0150 — Kiểm tra toàn vẹn phản hồi Billing khi đăng ký [Billing client stub returns a structurally valid but inconsistent DTO] — Billing returns IsActive=false with an expired end date [ID-REG-0150]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 150 |
| 2 | **ID/Mã kiểm thử** | ID-REG-0150 |
| 3 | **Tên kiểm thử** | Kiểm tra toàn vẹn phản hồi Billing khi đăng ký [Billing client stub returns a structurally valid but inconsistent DTO] — Billing returns IsActive=false with an expired end date [ID-REG-0150] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Register Billing response integrity' khi 'Validate returned subscription contract' bằng dữ liệu 'Billing returns IsActive=false with an expired end date'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Billing client stub returns a structurally valid but inconsistent DTO |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Cấu hình Billing stub thành công/từ chối/lỗi đúng case; ghi số lần gọi và dữ liệu được forward. 3) Thực hiện chính xác: POST /api/auth/register; no bearer; JSON uses R-OK/P0 from 01a with the single TestData field mutation. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Validate returned subscription contract: Billing client stub returns a structurally valid but inconsistent DTO — Billing returns IsActive=false with an expired end date]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: Billing client stub returns a structurally valid but inconsistent DTO] Payload nền: {"username":"qa_reg_ID_REG_0150","fullName":"QA Registration ID_REG_0150","email":"qa.reg.ID_REG_0150@example.com","password":"QaPass#2026!","confirmPassword":"QaPass#2026!","phone":"+1-555-0100","planType":"MONTHLY","cardHolderName":"QA TEST","cardNumber":"4242424242424242","expiryDate":"12/40","cvv":"123"}; chỉ thay đổi dữ liệu này: Billing returns IsActive=false with an expired end date. Concrete value for Billing returns IsActive = use exact literal/length represented by 'false with an expired end date'. Thẻ là dữ liệu test. POST /api/auth/register; no bearer; JSON uses R-OK/P0 from 01a with the single TestData field mutation |
| 8 | **Kết quả mong đợi** | Xác nhận phản hồi HTTP và trạng thái giao dịch khớp chính xác hợp đồng nguồn. Ở nhánh chấp nhận đăng ký (201): xác nhận đúng một User role MEMBER, một Subscription và refresh-token ở trạng thái dự kiến; đối chiếu dữ liệu Billing đã nhận. Ở nhánh từ chối trước Billing: xác nhận không có User/Subscription/refresh-token và Billing call count=0. Ở nhánh lỗi từ/sau Billing: đối chiếu số call/outcome và xác nhận transaction/rollback đúng Expected. Trong mọi nhánh, response không chứa PasswordHash/password/PAN/CVV. Xác nhận Billing call count/outcome phù hợp với nhánh Expected; chỉ tạo subscription/token sau đăng ký thành công; không log hoặc trả credential/card data. Expected theo source/acceptance: Reject or quarantine inconsistent Billing response; do not issue active member token with wrong user/plan/amount [Đối chiếu cho biến thể: Validate returned subscription contract: Billing client stub returns a structurally valid but inconsistent DTO — Billing returns IsActive=false with an expired end date] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: AuthService.ApplySubscription; BillingSubscriptionDto. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |
