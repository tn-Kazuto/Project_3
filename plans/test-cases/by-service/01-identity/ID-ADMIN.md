# ID-ADMIN — Quản trị người dùng (Admin)

- **Service / Thư mục:** `01-identity` — Identity - Auth - Users (backend)
- **Mã nguồn đối chiếu:** `backend/`
- **Tổng số test case:** **120** (`Critical`: 40 · `Major`: 80 · `Minor`: 0)
- **Trạng thái thực thi:** Tất cả `Untested` — giữ trống `Kết quả thực tế`, `Người thực hiện`, `Ngày thực hiện` cho đến khi QA thực thi trên bản build mục tiêu.

## Danh sách nhanh

| STT | ID/Mã kiểm thử | Tên kiểm thử | Mức độ ưu tiên | Đánh giá |
|---:|---|---|---|---|
| 1 | `ID-ADMIN-0001` | Quản trị danh sách người dùng (`/api/users/admin`) [Admin JWT · dataset includes 63 users across role and subscription states] — search=fullname-match; page=1; pageSize=10; role=ALL; status=ALL [ID-ADMIN-0001] | Major | Untested |
| 2 | `ID-ADMIN-0002` | Quản trị danh sách người dùng (`/api/users/admin`) [Admin JWT · dataset includes 63 users across role and subscription states] — search=fullname-match; page=0; pageSize=0; role=MEMBER; status=ALL [ID-ADMIN-0002] | Major | Untested |
| 3 | `ID-ADMIN-0003` | Quản trị danh sách người dùng (`/api/users/admin`) [Admin JWT · dataset includes 63 users across role and subscription states] — search=fullname-match; page=-1; pageSize=1; role=CHEF; status=ACTIVE [ID-ADMIN-0003] | Major | Untested |
| 4 | `ID-ADMIN-0004` | Quản trị danh sách người dùng (`/api/users/admin`) [Admin JWT · dataset includes 63 users across role and subscription states] — search=fullname-match; page=2; pageSize=50; role=ADMIN; status=ACTIVE [ID-ADMIN-0004] | Major | Untested |
| 5 | `ID-ADMIN-0005` | Quản trị danh sách người dùng (`/api/users/admin`) [Admin JWT · dataset includes 63 users across role and subscription states] — search=fullname-match; page=999; pageSize=51; role=unknown; status=EXPIRED [ID-ADMIN-0005] | Major | Untested |
| 6 | `ID-ADMIN-0006` | Quản trị danh sách người dùng (`/api/users/admin`) [Admin JWT · dataset includes 63 users across role and subscription states] — search=fullname-match; page=1; pageSize=500; role=ALL; status=EXPIRED [ID-ADMIN-0006] | Major | Untested |
| 7 | `ID-ADMIN-0007` | Quản trị danh sách người dùng (`/api/users/admin`) [Admin JWT · dataset includes 63 users across role and subscription states] — search=fullname-match; page=3; pageSize=7; role=MEMBER; status=unknown [ID-ADMIN-0007] | Major | Untested |
| 8 | `ID-ADMIN-0008` | Quản trị danh sách người dùng (`/api/users/admin`) [Admin JWT · dataset includes 63 users across role and subscription states] — search=fullname-match; page=1; pageSize=-20; role=CHEF; status=unknown [ID-ADMIN-0008] | Major | Untested |
| 9 | `ID-ADMIN-0009` | Quản trị danh sách người dùng (`/api/users/admin`) [Admin JWT · dataset includes 63 users across role and subscription states] — search=email-match; page=1; pageSize=10; role=ADMIN; status=ALL [ID-ADMIN-0009] | Major | Untested |
| 10 | `ID-ADMIN-0010` | Quản trị danh sách người dùng (`/api/users/admin`) [Admin JWT · dataset includes 63 users across role and subscription states] — search=email-match; page=0; pageSize=0; role=unknown; status=ALL [ID-ADMIN-0010] | Major | Untested |
| 11 | `ID-ADMIN-0011` | Quản trị danh sách người dùng (`/api/users/admin`) [Admin JWT · dataset includes 63 users across role and subscription states] — search=email-match; page=-1; pageSize=1; role=ALL; status=ACTIVE [ID-ADMIN-0011] | Major | Untested |
| 12 | `ID-ADMIN-0012` | Quản trị danh sách người dùng (`/api/users/admin`) [Admin JWT · dataset includes 63 users across role and subscription states] — search=email-match; page=2; pageSize=50; role=MEMBER; status=ACTIVE [ID-ADMIN-0012] | Major | Untested |
| 13 | `ID-ADMIN-0013` | Quản trị danh sách người dùng (`/api/users/admin`) [Admin JWT · dataset includes 63 users across role and subscription states] — search=email-match; page=999; pageSize=51; role=CHEF; status=EXPIRED [ID-ADMIN-0013] | Major | Untested |
| 14 | `ID-ADMIN-0014` | Quản trị danh sách người dùng (`/api/users/admin`) [Admin JWT · dataset includes 63 users across role and subscription states] — search=email-match; page=1; pageSize=500; role=ADMIN; status=EXPIRED [ID-ADMIN-0014] | Major | Untested |
| 15 | `ID-ADMIN-0015` | Quản trị danh sách người dùng (`/api/users/admin`) [Admin JWT · dataset includes 63 users across role and subscription states] — search=email-match; page=3; pageSize=7; role=unknown; status=unknown [ID-ADMIN-0015] | Major | Untested |
| 16 | `ID-ADMIN-0016` | Quản trị danh sách người dùng (`/api/users/admin`) [Admin JWT · dataset includes 63 users across role and subscription states] — search=email-match; page=1; pageSize=-20; role=ALL; status=unknown [ID-ADMIN-0016] | Major | Untested |
| 17 | `ID-ADMIN-0017` | Quản trị danh sách người dùng (`/api/users/admin`) [Admin JWT · dataset includes 63 users across role and subscription states] — search=username-match; page=1; pageSize=10; role=MEMBER; status=ALL [ID-ADMIN-0017] | Major | Untested |
| 18 | `ID-ADMIN-0018` | Quản trị danh sách người dùng (`/api/users/admin`) [Admin JWT · dataset includes 63 users across role and subscription states] — search=username-match; page=0; pageSize=0; role=CHEF; status=ALL [ID-ADMIN-0018] | Major | Untested |
| 19 | `ID-ADMIN-0019` | Quản trị danh sách người dùng (`/api/users/admin`) [Admin JWT · dataset includes 63 users across role and subscription states] — search=username-match; page=-1; pageSize=1; role=ADMIN; status=ACTIVE [ID-ADMIN-0019] | Major | Untested |
| 20 | `ID-ADMIN-0020` | Quản trị danh sách người dùng (`/api/users/admin`) [Admin JWT · dataset includes 63 users across role and subscription states] — search=username-match; page=2; pageSize=50; role=unknown; status=ACTIVE [ID-ADMIN-0020] | Major | Untested |
| 21 | `ID-ADMIN-0021` | Quản trị danh sách người dùng (`/api/users/admin`) [Admin JWT · dataset includes 63 users across role and subscription states] — search=username-match; page=999; pageSize=51; role=ALL; status=EXPIRED [ID-ADMIN-0021] | Major | Untested |
| 22 | `ID-ADMIN-0022` | Quản trị danh sách người dùng (`/api/users/admin`) [Admin JWT · dataset includes 63 users across role and subscription states] — search=username-match; page=1; pageSize=500; role=MEMBER; status=EXPIRED [ID-ADMIN-0022] | Major | Untested |
| 23 | `ID-ADMIN-0023` | Quản trị danh sách người dùng (`/api/users/admin`) [Admin JWT · dataset includes 63 users across role and subscription states] — search=username-match; page=3; pageSize=7; role=CHEF; status=unknown [ID-ADMIN-0023] | Major | Untested |
| 24 | `ID-ADMIN-0024` | Quản trị danh sách người dùng (`/api/users/admin`) [Admin JWT · dataset includes 63 users across role and subscription states] — search=username-match; page=1; pageSize=-20; role=ADMIN; status=unknown [ID-ADMIN-0024] | Major | Untested |
| 25 | `ID-ADMIN-0025` | Quản trị danh sách người dùng (`/api/users/admin`) [Admin JWT · dataset includes 63 users across role and subscription states] — search=unmatched; page=1; pageSize=10; role=unknown; status=ALL [ID-ADMIN-0025] | Major | Untested |
| 26 | `ID-ADMIN-0026` | Quản trị danh sách người dùng (`/api/users/admin`) [Admin JWT · dataset includes 63 users across role and subscription states] — search=unmatched; page=0; pageSize=0; role=ALL; status=ALL [ID-ADMIN-0026] | Major | Untested |
| 27 | `ID-ADMIN-0027` | Quản trị danh sách người dùng (`/api/users/admin`) [Admin JWT · dataset includes 63 users across role and subscription states] — search=unmatched; page=-1; pageSize=1; role=MEMBER; status=ACTIVE [ID-ADMIN-0027] | Major | Untested |
| 28 | `ID-ADMIN-0028` | Quản trị danh sách người dùng (`/api/users/admin`) [Admin JWT · dataset includes 63 users across role and subscription states] — search=unmatched; page=2; pageSize=50; role=CHEF; status=ACTIVE [ID-ADMIN-0028] | Major | Untested |
| 29 | `ID-ADMIN-0029` | Quản trị danh sách người dùng (`/api/users/admin`) [Admin JWT · dataset includes 63 users across role and subscription states] — search=unmatched; page=999; pageSize=51; role=ADMIN; status=EXPIRED [ID-ADMIN-0029] | Major | Untested |
| 30 | `ID-ADMIN-0030` | Quản trị danh sách người dùng (`/api/users/admin`) [Admin JWT · dataset includes 63 users across role and subscription states] — search=unmatched; page=1; pageSize=500; role=unknown; status=EXPIRED [ID-ADMIN-0030] | Major | Untested |
| 31 | `ID-ADMIN-0031` | Quản trị danh sách người dùng (`/api/users/admin`) [Admin JWT · dataset includes 63 users across role and subscription states] — search=unmatched; page=3; pageSize=7; role=ALL; status=unknown [ID-ADMIN-0031] | Major | Untested |
| 32 | `ID-ADMIN-0032` | Quản trị danh sách người dùng (`/api/users/admin`) [Admin JWT · dataset includes 63 users across role and subscription states] — search=unmatched; page=1; pageSize=-20; role=MEMBER; status=unknown [ID-ADMIN-0032] | Major | Untested |
| 33 | `ID-ADMIN-0033` | Quản trị danh sách người dùng (`/api/users/admin`) [Admin JWT · dataset includes 63 users across role and subscription states] — search=mixed-case-and-spaces; page=1; pageSize=10; role=CHEF; status=ALL [ID-ADMIN-0033] | Major | Untested |
| 34 | `ID-ADMIN-0034` | Quản trị danh sách người dùng (`/api/users/admin`) [Admin JWT · dataset includes 63 users across role and subscription states] — search=mixed-case-and-spaces; page=0; pageSize=0; role=ADMIN; status=ALL [ID-ADMIN-0034] | Major | Untested |
| 35 | `ID-ADMIN-0035` | Quản trị danh sách người dùng (`/api/users/admin`) [Admin JWT · dataset includes 63 users across role and subscription states] — search=mixed-case-and-spaces; page=-1; pageSize=1; role=unknown; status=ACTIVE [ID-ADMIN-0035] | Major | Untested |
| 36 | `ID-ADMIN-0036` | Quản trị danh sách người dùng (`/api/users/admin`) [Admin JWT · dataset includes 63 users across role and subscription states] — search=mixed-case-and-spaces; page=2; pageSize=50; role=ALL; status=ACTIVE [ID-ADMIN-0036] | Major | Untested |
| 37 | `ID-ADMIN-0037` | Quản trị danh sách người dùng (`/api/users/admin`) [Admin JWT · dataset includes 63 users across role and subscription states] — search=mixed-case-and-spaces; page=999; pageSize=51; role=MEMBER; status=EXPIRED [ID-ADMIN-0037] | Major | Untested |
| 38 | `ID-ADMIN-0038` | Quản trị danh sách người dùng (`/api/users/admin`) [Admin JWT · dataset includes 63 users across role and subscription states] — search=mixed-case-and-spaces; page=1; pageSize=500; role=CHEF; status=EXPIRED [ID-ADMIN-0038] | Major | Untested |
| 39 | `ID-ADMIN-0039` | Quản trị danh sách người dùng (`/api/users/admin`) [Admin JWT · dataset includes 63 users across role and subscription states] — search=mixed-case-and-spaces; page=3; pageSize=7; role=ADMIN; status=unknown [ID-ADMIN-0039] | Major | Untested |
| 40 | `ID-ADMIN-0040` | Quản trị danh sách người dùng (`/api/users/admin`) [Admin JWT · dataset includes 63 users across role and subscription states] — search=mixed-case-and-spaces; page=1; pageSize=-20; role=unknown; status=unknown [ID-ADMIN-0040] | Major | Untested |
| 41 | `ID-ADMIN-0041` | Chuyển đổi vai trò người dùng bởi Admin [Caller=A1 · targetState=member-active] — requestedRole=MEMBER [ID-ADMIN-0041] | Critical | Untested |
| 42 | `ID-ADMIN-0042` | Chuyển đổi vai trò người dùng bởi Admin [Caller=A1 · targetState=member-active] — requestedRole=CHEF [ID-ADMIN-0042] | Critical | Untested |
| 43 | `ID-ADMIN-0043` | Chuyển đổi vai trò người dùng bởi Admin [Caller=A1 · targetState=member-active] — requestedRole=ADMIN [ID-ADMIN-0043] | Critical | Untested |
| 44 | `ID-ADMIN-0044` | Chuyển đổi vai trò người dùng bởi Admin [Caller=A1 · targetState=member-active] — requestedRole=GUEST [ID-ADMIN-0044] | Critical | Untested |
| 45 | `ID-ADMIN-0045` | Chuyển đổi vai trò người dùng bởi Admin [Caller=A1 · targetState=member-active] — requestedRole=blank [ID-ADMIN-0045] | Critical | Untested |
| 46 | `ID-ADMIN-0046` | Chuyển đổi vai trò người dùng bởi Admin [Caller=A1 · targetState=member-expired] — requestedRole=MEMBER [ID-ADMIN-0046] | Critical | Untested |
| 47 | `ID-ADMIN-0047` | Chuyển đổi vai trò người dùng bởi Admin [Caller=A1 · targetState=member-expired] — requestedRole=CHEF [ID-ADMIN-0047] | Critical | Untested |
| 48 | `ID-ADMIN-0048` | Chuyển đổi vai trò người dùng bởi Admin [Caller=A1 · targetState=member-expired] — requestedRole=ADMIN [ID-ADMIN-0048] | Critical | Untested |
| 49 | `ID-ADMIN-0049` | Chuyển đổi vai trò người dùng bởi Admin [Caller=A1 · targetState=member-expired] — requestedRole=GUEST [ID-ADMIN-0049] | Critical | Untested |
| 50 | `ID-ADMIN-0050` | Chuyển đổi vai trò người dùng bởi Admin [Caller=A1 · targetState=member-expired] — requestedRole=blank [ID-ADMIN-0050] | Critical | Untested |
| 51 | `ID-ADMIN-0051` | Chuyển đổi vai trò người dùng bởi Admin [Caller=A1 · targetState=chef] — requestedRole=MEMBER [ID-ADMIN-0051] | Critical | Untested |
| 52 | `ID-ADMIN-0052` | Chuyển đổi vai trò người dùng bởi Admin [Caller=A1 · targetState=chef] — requestedRole=CHEF [ID-ADMIN-0052] | Critical | Untested |
| 53 | `ID-ADMIN-0053` | Chuyển đổi vai trò người dùng bởi Admin [Caller=A1 · targetState=chef] — requestedRole=ADMIN [ID-ADMIN-0053] | Critical | Untested |
| 54 | `ID-ADMIN-0054` | Chuyển đổi vai trò người dùng bởi Admin [Caller=A1 · targetState=chef] — requestedRole=GUEST [ID-ADMIN-0054] | Critical | Untested |
| 55 | `ID-ADMIN-0055` | Chuyển đổi vai trò người dùng bởi Admin [Caller=A1 · targetState=chef] — requestedRole=blank [ID-ADMIN-0055] | Critical | Untested |
| 56 | `ID-ADMIN-0056` | Chuyển đổi vai trò người dùng bởi Admin [Caller=A1 · targetState=admin-other] — requestedRole=MEMBER [ID-ADMIN-0056] | Critical | Untested |
| 57 | `ID-ADMIN-0057` | Chuyển đổi vai trò người dùng bởi Admin [Caller=A1 · targetState=admin-other] — requestedRole=CHEF [ID-ADMIN-0057] | Critical | Untested |
| 58 | `ID-ADMIN-0058` | Chuyển đổi vai trò người dùng bởi Admin [Caller=A1 · targetState=admin-other] — requestedRole=ADMIN [ID-ADMIN-0058] | Critical | Untested |
| 59 | `ID-ADMIN-0059` | Chuyển đổi vai trò người dùng bởi Admin [Caller=A1 · targetState=admin-other] — requestedRole=GUEST [ID-ADMIN-0059] | Critical | Untested |
| 60 | `ID-ADMIN-0060` | Chuyển đổi vai trò người dùng bởi Admin [Caller=A1 · targetState=admin-other] — requestedRole=blank [ID-ADMIN-0060] | Critical | Untested |
| 61 | `ID-ADMIN-0061` | Chuyển đổi vai trò người dùng bởi Admin [Caller=A1 · targetState=self-admin] — requestedRole=MEMBER [ID-ADMIN-0061] | Critical | Untested |
| 62 | `ID-ADMIN-0062` | Chuyển đổi vai trò người dùng bởi Admin [Caller=A1 · targetState=self-admin] — requestedRole=CHEF [ID-ADMIN-0062] | Critical | Untested |
| 63 | `ID-ADMIN-0063` | Chuyển đổi vai trò người dùng bởi Admin [Caller=A1 · targetState=self-admin] — requestedRole=ADMIN [ID-ADMIN-0063] | Critical | Untested |
| 64 | `ID-ADMIN-0064` | Chuyển đổi vai trò người dùng bởi Admin [Caller=A1 · targetState=self-admin] — requestedRole=GUEST [ID-ADMIN-0064] | Critical | Untested |
| 65 | `ID-ADMIN-0065` | Chuyển đổi vai trò người dùng bởi Admin [Caller=A1 · targetState=self-admin] — requestedRole=blank [ID-ADMIN-0065] | Critical | Untested |
| 66 | `ID-ADMIN-0066` | Chuyển đổi vai trò người dùng bởi Admin [Caller=A1 · targetState=missing-user] — requestedRole=MEMBER [ID-ADMIN-0066] | Critical | Untested |
| 67 | `ID-ADMIN-0067` | Chuyển đổi vai trò người dùng bởi Admin [Caller=A1 · targetState=missing-user] — requestedRole=CHEF [ID-ADMIN-0067] | Critical | Untested |
| 68 | `ID-ADMIN-0068` | Chuyển đổi vai trò người dùng bởi Admin [Caller=A1 · targetState=missing-user] — requestedRole=ADMIN [ID-ADMIN-0068] | Critical | Untested |
| 69 | `ID-ADMIN-0069` | Chuyển đổi vai trò người dùng bởi Admin [Caller=A1 · targetState=missing-user] — requestedRole=GUEST [ID-ADMIN-0069] | Critical | Untested |
| 70 | `ID-ADMIN-0070` | Chuyển đổi vai trò người dùng bởi Admin [Caller=A1 · targetState=missing-user] — requestedRole=blank [ID-ADMIN-0070] | Critical | Untested |
| 71 | `ID-ADMIN-0071` | Chuyển đổi vai trò người dùng bởi Admin [Caller=A1 · targetState=member-with-content] — requestedRole=MEMBER [ID-ADMIN-0071] | Critical | Untested |
| 72 | `ID-ADMIN-0072` | Chuyển đổi vai trò người dùng bởi Admin [Caller=A1 · targetState=member-with-content] — requestedRole=CHEF [ID-ADMIN-0072] | Critical | Untested |
| 73 | `ID-ADMIN-0073` | Chuyển đổi vai trò người dùng bởi Admin [Caller=A1 · targetState=member-with-content] — requestedRole=ADMIN [ID-ADMIN-0073] | Critical | Untested |
| 74 | `ID-ADMIN-0074` | Chuyển đổi vai trò người dùng bởi Admin [Caller=A1 · targetState=member-with-content] — requestedRole=GUEST [ID-ADMIN-0074] | Critical | Untested |
| 75 | `ID-ADMIN-0075` | Chuyển đổi vai trò người dùng bởi Admin [Caller=A1 · targetState=member-with-content] — requestedRole=blank [ID-ADMIN-0075] | Critical | Untested |
| 76 | `ID-ADMIN-0076` | Chuyển đổi vai trò người dùng bởi Admin [Caller=A1 · targetState=chef-with-content] — requestedRole=MEMBER [ID-ADMIN-0076] | Critical | Untested |
| 77 | `ID-ADMIN-0077` | Chuyển đổi vai trò người dùng bởi Admin [Caller=A1 · targetState=chef-with-content] — requestedRole=CHEF [ID-ADMIN-0077] | Critical | Untested |
| 78 | `ID-ADMIN-0078` | Chuyển đổi vai trò người dùng bởi Admin [Caller=A1 · targetState=chef-with-content] — requestedRole=ADMIN [ID-ADMIN-0078] | Critical | Untested |
| 79 | `ID-ADMIN-0079` | Chuyển đổi vai trò người dùng bởi Admin [Caller=A1 · targetState=chef-with-content] — requestedRole=GUEST [ID-ADMIN-0079] | Critical | Untested |
| 80 | `ID-ADMIN-0080` | Chuyển đổi vai trò người dùng bởi Admin [Caller=A1 · targetState=chef-with-content] — requestedRole=blank [ID-ADMIN-0080] | Critical | Untested |
| 81 | `ID-ADMIN-0081` | Admin tạo tài khoản Resident Chef (`/api/users/admin/chefs`) [Caller=A1 · unique run id · no outbound email/payment provider] — username omitted [ID-ADMIN-0081] | Major | Untested |
| 82 | `ID-ADMIN-0082` | Admin tạo tài khoản Resident Chef (`/api/users/admin/chefs`) [Caller=A1 · unique run id · no outbound email/payment provider] — username 2 chars [ID-ADMIN-0082] | Major | Untested |
| 83 | `ID-ADMIN-0083` | Admin tạo tài khoản Resident Chef (`/api/users/admin/chefs`) [Caller=A1 · unique run id · no outbound email/payment provider] — username 3 chars [ID-ADMIN-0083] | Major | Untested |
| 84 | `ID-ADMIN-0084` | Admin tạo tài khoản Resident Chef (`/api/users/admin/chefs`) [Caller=A1 · unique run id · no outbound email/payment provider] — username 50 chars [ID-ADMIN-0084] | Major | Untested |
| 85 | `ID-ADMIN-0085` | Admin tạo tài khoản Resident Chef (`/api/users/admin/chefs`) [Caller=A1 · unique run id · no outbound email/payment provider] — username 51 chars [ID-ADMIN-0085] | Major | Untested |
| 86 | `ID-ADMIN-0086` | Admin tạo tài khoản Resident Chef (`/api/users/admin/chefs`) [Caller=A1 · unique run id · no outbound email/payment provider] — username whitespace [ID-ADMIN-0086] | Major | Untested |
| 87 | `ID-ADMIN-0087` | Admin tạo tài khoản Resident Chef (`/api/users/admin/chefs`) [Caller=A1 · unique run id · no outbound email/payment provider] — username duplicate exact [ID-ADMIN-0087] | Major | Untested |
| 88 | `ID-ADMIN-0088` | Admin tạo tài khoản Resident Chef (`/api/users/admin/chefs`) [Caller=A1 · unique run id · no outbound email/payment provider] — username duplicate case [ID-ADMIN-0088] | Major | Untested |
| 89 | `ID-ADMIN-0089` | Admin tạo tài khoản Resident Chef (`/api/users/admin/chefs`) [Caller=A1 · unique run id · no outbound email/payment provider] — fullName omitted [ID-ADMIN-0089] | Major | Untested |
| 90 | `ID-ADMIN-0090` | Admin tạo tài khoản Resident Chef (`/api/users/admin/chefs`) [Caller=A1 · unique run id · no outbound email/payment provider] — fullName 100 chars [ID-ADMIN-0090] | Major | Untested |
| 91 | `ID-ADMIN-0091` | Admin tạo tài khoản Resident Chef (`/api/users/admin/chefs`) [Caller=A1 · unique run id · no outbound email/payment provider] — fullName 101 chars [ID-ADMIN-0091] | Major | Untested |
| 92 | `ID-ADMIN-0092` | Admin tạo tài khoản Resident Chef (`/api/users/admin/chefs`) [Caller=A1 · unique run id · no outbound email/payment provider] — fullName whitespace [ID-ADMIN-0092] | Major | Untested |
| 93 | `ID-ADMIN-0093` | Admin tạo tài khoản Resident Chef (`/api/users/admin/chefs`) [Caller=A1 · unique run id · no outbound email/payment provider] — fullName Unicode [ID-ADMIN-0093] | Major | Untested |
| 94 | `ID-ADMIN-0094` | Admin tạo tài khoản Resident Chef (`/api/users/admin/chefs`) [Caller=A1 · unique run id · no outbound email/payment provider] — email omitted [ID-ADMIN-0094] | Major | Untested |
| 95 | `ID-ADMIN-0095` | Admin tạo tài khoản Resident Chef (`/api/users/admin/chefs`) [Caller=A1 · unique run id · no outbound email/payment provider] — email malformed [ID-ADMIN-0095] | Major | Untested |
| 96 | `ID-ADMIN-0096` | Admin tạo tài khoản Resident Chef (`/api/users/admin/chefs`) [Caller=A1 · unique run id · no outbound email/payment provider] — email 150 chars [ID-ADMIN-0096] | Major | Untested |
| 97 | `ID-ADMIN-0097` | Admin tạo tài khoản Resident Chef (`/api/users/admin/chefs`) [Caller=A1 · unique run id · no outbound email/payment provider] — email 151 chars [ID-ADMIN-0097] | Major | Untested |
| 98 | `ID-ADMIN-0098` | Admin tạo tài khoản Resident Chef (`/api/users/admin/chefs`) [Caller=A1 · unique run id · no outbound email/payment provider] — email duplicate case [ID-ADMIN-0098] | Major | Untested |
| 99 | `ID-ADMIN-0099` | Admin tạo tài khoản Resident Chef (`/api/users/admin/chefs`) [Caller=A1 · unique run id · no outbound email/payment provider] — email outer spaces [ID-ADMIN-0099] | Major | Untested |
| 100 | `ID-ADMIN-0100` | Admin tạo tài khoản Resident Chef (`/api/users/admin/chefs`) [Caller=A1 · unique run id · no outbound email/payment provider] — password omitted [ID-ADMIN-0100] | Major | Untested |
| 101 | `ID-ADMIN-0101` | Admin tạo tài khoản Resident Chef (`/api/users/admin/chefs`) [Caller=A1 · unique run id · no outbound email/payment provider] — password 5 chars [ID-ADMIN-0101] | Major | Untested |
| 102 | `ID-ADMIN-0102` | Admin tạo tài khoản Resident Chef (`/api/users/admin/chefs`) [Caller=A1 · unique run id · no outbound email/payment provider] — password 6 chars [ID-ADMIN-0102] | Major | Untested |
| 103 | `ID-ADMIN-0103` | Admin tạo tài khoản Resident Chef (`/api/users/admin/chefs`) [Caller=A1 · unique run id · no outbound email/payment provider] — password 72 UTF-8 bytes [ID-ADMIN-0103] | Major | Untested |
| 104 | `ID-ADMIN-0104` | Admin tạo tài khoản Resident Chef (`/api/users/admin/chefs`) [Caller=A1 · unique run id · no outbound email/payment provider] — password 73 UTF-8 bytes [ID-ADMIN-0104] | Major | Untested |
| 105 | `ID-ADMIN-0105` | Admin tạo tài khoản Resident Chef (`/api/users/admin/chefs`) [Caller=A1 · unique run id · no outbound email/payment provider] — password 100 chars [ID-ADMIN-0105] | Major | Untested |
| 106 | `ID-ADMIN-0106` | Admin tạo tài khoản Resident Chef (`/api/users/admin/chefs`) [Caller=A1 · unique run id · no outbound email/payment provider] — password 101 chars [ID-ADMIN-0106] | Major | Untested |
| 107 | `ID-ADMIN-0107` | Admin tạo tài khoản Resident Chef (`/api/users/admin/chefs`) [Caller=A1 · unique run id · no outbound email/payment provider] — phone null [ID-ADMIN-0107] | Major | Untested |
| 108 | `ID-ADMIN-0108` | Admin tạo tài khoản Resident Chef (`/api/users/admin/chefs`) [Caller=A1 · unique run id · no outbound email/payment provider] — phone empty string [ID-ADMIN-0108] | Major | Untested |
| 109 | `ID-ADMIN-0109` | Admin tạo tài khoản Resident Chef (`/api/users/admin/chefs`) [Caller=A1 · unique run id · no outbound email/payment provider] — phone valid [ID-ADMIN-0109] | Major | Untested |
| 110 | `ID-ADMIN-0110` | Admin tạo tài khoản Resident Chef (`/api/users/admin/chefs`) [Caller=A1 · unique run id · no outbound email/payment provider] — phone malformed [ID-ADMIN-0110] | Major | Untested |
| 111 | `ID-ADMIN-0111` | Admin tạo tài khoản Resident Chef (`/api/users/admin/chefs`) [Caller=A1 · unique run id · no outbound email/payment provider] — phone 20 chars [ID-ADMIN-0111] | Major | Untested |
| 112 | `ID-ADMIN-0112` | Admin tạo tài khoản Resident Chef (`/api/users/admin/chefs`) [Caller=A1 · unique run id · no outbound email/payment provider] — phone 21 chars [ID-ADMIN-0112] | Major | Untested |
| 113 | `ID-ADMIN-0113` | Admin tạo tài khoản Resident Chef (`/api/users/admin/chefs`) [Caller=A1 · unique run id · no outbound email/payment provider] — overpost role ADMIN [ID-ADMIN-0113] | Major | Untested |
| 114 | `ID-ADMIN-0114` | Admin tạo tài khoản Resident Chef (`/api/users/admin/chefs`) [Caller=A1 · unique run id · no outbound email/payment provider] — overpost subscription [ID-ADMIN-0114] | Major | Untested |
| 115 | `ID-ADMIN-0115` | Admin tạo tài khoản Resident Chef (`/api/users/admin/chefs`) [Caller=A1 · unique run id · no outbound email/payment provider] — overpost userId [ID-ADMIN-0115] | Major | Untested |
| 116 | `ID-ADMIN-0116` | Admin tạo tài khoản Resident Chef (`/api/users/admin/chefs`) [Caller=A1 · unique run id · no outbound email/payment provider] — concurrent duplicate email [ID-ADMIN-0116] | Major | Untested |
| 117 | `ID-ADMIN-0117` | Admin tạo tài khoản Resident Chef (`/api/users/admin/chefs`) [Caller=A1 · unique run id · no outbound email/payment provider] — concurrent duplicate username [ID-ADMIN-0117] | Major | Untested |
| 118 | `ID-ADMIN-0118` | Admin tạo tài khoản Resident Chef (`/api/users/admin/chefs`) [Caller=A1 · unique run id · no outbound email/payment provider] — database save failure [ID-ADMIN-0118] | Major | Untested |
| 119 | `ID-ADMIN-0119` | Admin tạo tài khoản Resident Chef (`/api/users/admin/chefs`) [Caller=A1 · unique run id · no outbound email/payment provider] — response omits hash [ID-ADMIN-0119] | Major | Untested |
| 120 | `ID-ADMIN-0120` | Admin tạo tài khoản Resident Chef (`/api/users/admin/chefs`) [Caller=A1 · unique run id · no outbound email/payment provider] — new account has no subscription [ID-ADMIN-0120] | Major | Untested |

## Chi tiết test case (đủ 14 phần tử)

### 1. ID-ADMIN-0001 — Quản trị danh sách người dùng (`/api/users/admin`) [Admin JWT · dataset includes 63 users across role and subscription states] — search=fullname-match; page=1; pageSize=10; role=ALL; status=ALL [ID-ADMIN-0001]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 1 |
| 2 | **ID/Mã kiểm thử** | ID-ADMIN-0001 |
| 3 | **Tên kiểm thử** | Quản trị danh sách người dùng (`/api/users/admin`) [Admin JWT · dataset includes 63 users across role and subscription states] — search=fullname-match; page=1; pageSize=10; role=ALL; status=ALL [ID-ADMIN-0001] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Admin user list' khi 'Search/filter/pagination combination' bằng dữ liệu 'search=fullname-match; page=1; pageSize=10; role=ALL; status=ALL'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Admin JWT; dataset includes 63 users across role and subscription states |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: GET /api/users/admin; Admin bearer token; search/page/pageSize/role/status query exactly as TestData. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Search/filter/pagination combination: Admin JWT · dataset includes 63 users across role and subscription states — search=fullname-match; page=1; pageSize=10; role=ALL; status=ALL]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: Admin JWT · dataset includes 63 users across role and subscription states] Fixture values: Admin JWT; dataset includes 63 users across role and subscription states; case input: search=fullname-match; page=1; pageSize=10; role=ALL; status=ALL; request/action: GET /api/users/admin; Admin bearer token; search/page/pageSize/role/status query exactly as TestData |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 200. Đối chiếu response với đúng user/role/filter/page hoặc tổng ledger độc lập; không trả dữ liệu profile của user khác và không thay đổi record ngoài scope. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: 200; pageIndex=max(1,page); pageSize clamped 1..50; search/role/status filters applied per service; no non-admin access [Đối chiếu cho biến thể: Search/filter/pagination combination: Admin JWT · dataset includes 63 users across role and subscription states — search=fullname-match; page=1; pageSize=10; role=ALL; status=ALL] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: UsersController.GetAdminUsers; UserService.GetAdminUsersPagedAsync. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 2. ID-ADMIN-0002 — Quản trị danh sách người dùng (`/api/users/admin`) [Admin JWT · dataset includes 63 users across role and subscription states] — search=fullname-match; page=0; pageSize=0; role=MEMBER; status=ALL [ID-ADMIN-0002]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 2 |
| 2 | **ID/Mã kiểm thử** | ID-ADMIN-0002 |
| 3 | **Tên kiểm thử** | Quản trị danh sách người dùng (`/api/users/admin`) [Admin JWT · dataset includes 63 users across role and subscription states] — search=fullname-match; page=0; pageSize=0; role=MEMBER; status=ALL [ID-ADMIN-0002] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Admin user list' khi 'Search/filter/pagination combination' bằng dữ liệu 'search=fullname-match; page=0; pageSize=0; role=MEMBER; status=ALL'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Admin JWT; dataset includes 63 users across role and subscription states |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: GET /api/users/admin; Admin bearer token; search/page/pageSize/role/status query exactly as TestData. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Search/filter/pagination combination: Admin JWT · dataset includes 63 users across role and subscription states — search=fullname-match; page=0; pageSize=0; role=MEMBER; status=ALL]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: Admin JWT · dataset includes 63 users across role and subscription states] Fixture values: Admin JWT; dataset includes 63 users across role and subscription states; case input: search=fullname-match; page=0; pageSize=0; role=MEMBER; status=ALL; request/action: GET /api/users/admin; Admin bearer token; search/page/pageSize/role/status query exactly as TestData |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 200. Đối chiếu response với đúng user/role/filter/page hoặc tổng ledger độc lập; không trả dữ liệu profile của user khác và không thay đổi record ngoài scope. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: 200; pageIndex=max(1,page); pageSize clamped 1..50; search/role/status filters applied per service; no non-admin access [Đối chiếu cho biến thể: Search/filter/pagination combination: Admin JWT · dataset includes 63 users across role and subscription states — search=fullname-match; page=0; pageSize=0; role=MEMBER; status=ALL] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: UsersController.GetAdminUsers; UserService.GetAdminUsersPagedAsync. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 3. ID-ADMIN-0003 — Quản trị danh sách người dùng (`/api/users/admin`) [Admin JWT · dataset includes 63 users across role and subscription states] — search=fullname-match; page=-1; pageSize=1; role=CHEF; status=ACTIVE [ID-ADMIN-0003]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 3 |
| 2 | **ID/Mã kiểm thử** | ID-ADMIN-0003 |
| 3 | **Tên kiểm thử** | Quản trị danh sách người dùng (`/api/users/admin`) [Admin JWT · dataset includes 63 users across role and subscription states] — search=fullname-match; page=-1; pageSize=1; role=CHEF; status=ACTIVE [ID-ADMIN-0003] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Admin user list' khi 'Search/filter/pagination combination' bằng dữ liệu 'search=fullname-match; page=-1; pageSize=1; role=CHEF; status=ACTIVE'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Admin JWT; dataset includes 63 users across role and subscription states |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: GET /api/users/admin; Admin bearer token; search/page/pageSize/role/status query exactly as TestData. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Search/filter/pagination combination: Admin JWT · dataset includes 63 users across role and subscription states — search=fullname-match; page=-1; pageSize=1; role=CHEF; status=ACTIVE]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: Admin JWT · dataset includes 63 users across role and subscription states] Fixture values: Admin JWT; dataset includes 63 users across role and subscription states; case input: search=fullname-match; page=-1; pageSize=1; role=CHEF; status=ACTIVE; request/action: GET /api/users/admin; Admin bearer token; search/page/pageSize/role/status query exactly as TestData |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 200. Đối chiếu response với đúng user/role/filter/page hoặc tổng ledger độc lập; không trả dữ liệu profile của user khác và không thay đổi record ngoài scope. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: 200; pageIndex=max(1,page); pageSize clamped 1..50; search/role/status filters applied per service; no non-admin access [Đối chiếu cho biến thể: Search/filter/pagination combination: Admin JWT · dataset includes 63 users across role and subscription states — search=fullname-match; page=-1; pageSize=1; role=CHEF; status=ACTIVE] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: UsersController.GetAdminUsers; UserService.GetAdminUsersPagedAsync. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 4. ID-ADMIN-0004 — Quản trị danh sách người dùng (`/api/users/admin`) [Admin JWT · dataset includes 63 users across role and subscription states] — search=fullname-match; page=2; pageSize=50; role=ADMIN; status=ACTIVE [ID-ADMIN-0004]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 4 |
| 2 | **ID/Mã kiểm thử** | ID-ADMIN-0004 |
| 3 | **Tên kiểm thử** | Quản trị danh sách người dùng (`/api/users/admin`) [Admin JWT · dataset includes 63 users across role and subscription states] — search=fullname-match; page=2; pageSize=50; role=ADMIN; status=ACTIVE [ID-ADMIN-0004] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Admin user list' khi 'Search/filter/pagination combination' bằng dữ liệu 'search=fullname-match; page=2; pageSize=50; role=ADMIN; status=ACTIVE'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Admin JWT; dataset includes 63 users across role and subscription states |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: GET /api/users/admin; Admin bearer token; search/page/pageSize/role/status query exactly as TestData. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Search/filter/pagination combination: Admin JWT · dataset includes 63 users across role and subscription states — search=fullname-match; page=2; pageSize=50; role=ADMIN; status=ACTIVE]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: Admin JWT · dataset includes 63 users across role and subscription states] Fixture values: Admin JWT; dataset includes 63 users across role and subscription states; case input: search=fullname-match; page=2; pageSize=50; role=ADMIN; status=ACTIVE; request/action: GET /api/users/admin; Admin bearer token; search/page/pageSize/role/status query exactly as TestData |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 200. Đối chiếu response với đúng user/role/filter/page hoặc tổng ledger độc lập; không trả dữ liệu profile của user khác và không thay đổi record ngoài scope. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: 200; pageIndex=max(1,page); pageSize clamped 1..50; search/role/status filters applied per service; no non-admin access [Đối chiếu cho biến thể: Search/filter/pagination combination: Admin JWT · dataset includes 63 users across role and subscription states — search=fullname-match; page=2; pageSize=50; role=ADMIN; status=ACTIVE] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: UsersController.GetAdminUsers; UserService.GetAdminUsersPagedAsync. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 5. ID-ADMIN-0005 — Quản trị danh sách người dùng (`/api/users/admin`) [Admin JWT · dataset includes 63 users across role and subscription states] — search=fullname-match; page=999; pageSize=51; role=unknown; status=EXPIRED [ID-ADMIN-0005]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 5 |
| 2 | **ID/Mã kiểm thử** | ID-ADMIN-0005 |
| 3 | **Tên kiểm thử** | Quản trị danh sách người dùng (`/api/users/admin`) [Admin JWT · dataset includes 63 users across role and subscription states] — search=fullname-match; page=999; pageSize=51; role=unknown; status=EXPIRED [ID-ADMIN-0005] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Admin user list' khi 'Search/filter/pagination combination' bằng dữ liệu 'search=fullname-match; page=999; pageSize=51; role=unknown; status=EXPIRED'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Admin JWT; dataset includes 63 users across role and subscription states |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: GET /api/users/admin; Admin bearer token; search/page/pageSize/role/status query exactly as TestData. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Search/filter/pagination combination: Admin JWT · dataset includes 63 users across role and subscription states — search=fullname-match; page=999; pageSize=51; role=unknown; status=EXPIRED]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: Admin JWT · dataset includes 63 users across role and subscription states] Fixture values: Admin JWT; dataset includes 63 users across role and subscription states; case input: search=fullname-match; page=999; pageSize=51; role=unknown; status=EXPIRED; request/action: GET /api/users/admin; Admin bearer token; search/page/pageSize/role/status query exactly as TestData |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 200. Đối chiếu response với đúng user/role/filter/page hoặc tổng ledger độc lập; không trả dữ liệu profile của user khác và không thay đổi record ngoài scope. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: 200; pageIndex=max(1,page); pageSize clamped 1..50; search/role/status filters applied per service; no non-admin access [Đối chiếu cho biến thể: Search/filter/pagination combination: Admin JWT · dataset includes 63 users across role and subscription states — search=fullname-match; page=999; pageSize=51; role=unknown; status=EXPIRED] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: UsersController.GetAdminUsers; UserService.GetAdminUsersPagedAsync. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 6. ID-ADMIN-0006 — Quản trị danh sách người dùng (`/api/users/admin`) [Admin JWT · dataset includes 63 users across role and subscription states] — search=fullname-match; page=1; pageSize=500; role=ALL; status=EXPIRED [ID-ADMIN-0006]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 6 |
| 2 | **ID/Mã kiểm thử** | ID-ADMIN-0006 |
| 3 | **Tên kiểm thử** | Quản trị danh sách người dùng (`/api/users/admin`) [Admin JWT · dataset includes 63 users across role and subscription states] — search=fullname-match; page=1; pageSize=500; role=ALL; status=EXPIRED [ID-ADMIN-0006] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Admin user list' khi 'Search/filter/pagination combination' bằng dữ liệu 'search=fullname-match; page=1; pageSize=500; role=ALL; status=EXPIRED'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Admin JWT; dataset includes 63 users across role and subscription states |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: GET /api/users/admin; Admin bearer token; search/page/pageSize/role/status query exactly as TestData. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Search/filter/pagination combination: Admin JWT · dataset includes 63 users across role and subscription states — search=fullname-match; page=1; pageSize=500; role=ALL; status=EXPIRED]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: Admin JWT · dataset includes 63 users across role and subscription states] Fixture values: Admin JWT; dataset includes 63 users across role and subscription states; case input: search=fullname-match; page=1; pageSize=500; role=ALL; status=EXPIRED; request/action: GET /api/users/admin; Admin bearer token; search/page/pageSize/role/status query exactly as TestData |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 200. Đối chiếu response với đúng user/role/filter/page hoặc tổng ledger độc lập; không trả dữ liệu profile của user khác và không thay đổi record ngoài scope. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: 200; pageIndex=max(1,page); pageSize clamped 1..50; search/role/status filters applied per service; no non-admin access [Đối chiếu cho biến thể: Search/filter/pagination combination: Admin JWT · dataset includes 63 users across role and subscription states — search=fullname-match; page=1; pageSize=500; role=ALL; status=EXPIRED] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: UsersController.GetAdminUsers; UserService.GetAdminUsersPagedAsync. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 7. ID-ADMIN-0007 — Quản trị danh sách người dùng (`/api/users/admin`) [Admin JWT · dataset includes 63 users across role and subscription states] — search=fullname-match; page=3; pageSize=7; role=MEMBER; status=unknown [ID-ADMIN-0007]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 7 |
| 2 | **ID/Mã kiểm thử** | ID-ADMIN-0007 |
| 3 | **Tên kiểm thử** | Quản trị danh sách người dùng (`/api/users/admin`) [Admin JWT · dataset includes 63 users across role and subscription states] — search=fullname-match; page=3; pageSize=7; role=MEMBER; status=unknown [ID-ADMIN-0007] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Admin user list' khi 'Search/filter/pagination combination' bằng dữ liệu 'search=fullname-match; page=3; pageSize=7; role=MEMBER; status=unknown'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Admin JWT; dataset includes 63 users across role and subscription states |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: GET /api/users/admin; Admin bearer token; search/page/pageSize/role/status query exactly as TestData. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Search/filter/pagination combination: Admin JWT · dataset includes 63 users across role and subscription states — search=fullname-match; page=3; pageSize=7; role=MEMBER; status=unknown]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: Admin JWT · dataset includes 63 users across role and subscription states] Fixture values: Admin JWT; dataset includes 63 users across role and subscription states; case input: search=fullname-match; page=3; pageSize=7; role=MEMBER; status=unknown; request/action: GET /api/users/admin; Admin bearer token; search/page/pageSize/role/status query exactly as TestData |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 200. Đối chiếu response với đúng user/role/filter/page hoặc tổng ledger độc lập; không trả dữ liệu profile của user khác và không thay đổi record ngoài scope. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: 200; pageIndex=max(1,page); pageSize clamped 1..50; search/role/status filters applied per service; no non-admin access [Đối chiếu cho biến thể: Search/filter/pagination combination: Admin JWT · dataset includes 63 users across role and subscription states — search=fullname-match; page=3; pageSize=7; role=MEMBER; status=unknown] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: UsersController.GetAdminUsers; UserService.GetAdminUsersPagedAsync. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 8. ID-ADMIN-0008 — Quản trị danh sách người dùng (`/api/users/admin`) [Admin JWT · dataset includes 63 users across role and subscription states] — search=fullname-match; page=1; pageSize=-20; role=CHEF; status=unknown [ID-ADMIN-0008]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 8 |
| 2 | **ID/Mã kiểm thử** | ID-ADMIN-0008 |
| 3 | **Tên kiểm thử** | Quản trị danh sách người dùng (`/api/users/admin`) [Admin JWT · dataset includes 63 users across role and subscription states] — search=fullname-match; page=1; pageSize=-20; role=CHEF; status=unknown [ID-ADMIN-0008] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Admin user list' khi 'Search/filter/pagination combination' bằng dữ liệu 'search=fullname-match; page=1; pageSize=-20; role=CHEF; status=unknown'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Admin JWT; dataset includes 63 users across role and subscription states |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: GET /api/users/admin; Admin bearer token; search/page/pageSize/role/status query exactly as TestData. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Search/filter/pagination combination: Admin JWT · dataset includes 63 users across role and subscription states — search=fullname-match; page=1; pageSize=-20; role=CHEF; status=unknown]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: Admin JWT · dataset includes 63 users across role and subscription states] Fixture values: Admin JWT; dataset includes 63 users across role and subscription states; case input: search=fullname-match; page=1; pageSize=-20; role=CHEF; status=unknown; request/action: GET /api/users/admin; Admin bearer token; search/page/pageSize/role/status query exactly as TestData |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 200. Đối chiếu response với đúng user/role/filter/page hoặc tổng ledger độc lập; không trả dữ liệu profile của user khác và không thay đổi record ngoài scope. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: 200; pageIndex=max(1,page); pageSize clamped 1..50; search/role/status filters applied per service; no non-admin access [Đối chiếu cho biến thể: Search/filter/pagination combination: Admin JWT · dataset includes 63 users across role and subscription states — search=fullname-match; page=1; pageSize=-20; role=CHEF; status=unknown] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: UsersController.GetAdminUsers; UserService.GetAdminUsersPagedAsync. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 9. ID-ADMIN-0009 — Quản trị danh sách người dùng (`/api/users/admin`) [Admin JWT · dataset includes 63 users across role and subscription states] — search=email-match; page=1; pageSize=10; role=ADMIN; status=ALL [ID-ADMIN-0009]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 9 |
| 2 | **ID/Mã kiểm thử** | ID-ADMIN-0009 |
| 3 | **Tên kiểm thử** | Quản trị danh sách người dùng (`/api/users/admin`) [Admin JWT · dataset includes 63 users across role and subscription states] — search=email-match; page=1; pageSize=10; role=ADMIN; status=ALL [ID-ADMIN-0009] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Admin user list' khi 'Search/filter/pagination combination' bằng dữ liệu 'search=email-match; page=1; pageSize=10; role=ADMIN; status=ALL'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Admin JWT; dataset includes 63 users across role and subscription states |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: GET /api/users/admin; Admin bearer token; search/page/pageSize/role/status query exactly as TestData. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Search/filter/pagination combination: Admin JWT · dataset includes 63 users across role and subscription states — search=email-match; page=1; pageSize=10; role=ADMIN; status=ALL]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: Admin JWT · dataset includes 63 users across role and subscription states] Fixture values: Admin JWT; dataset includes 63 users across role and subscription states; case input: search=email-match; page=1; pageSize=10; role=ADMIN; status=ALL; request/action: GET /api/users/admin; Admin bearer token; search/page/pageSize/role/status query exactly as TestData |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 200. Đối chiếu response với đúng user/role/filter/page hoặc tổng ledger độc lập; không trả dữ liệu profile của user khác và không thay đổi record ngoài scope. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: 200; pageIndex=max(1,page); pageSize clamped 1..50; search/role/status filters applied per service; no non-admin access [Đối chiếu cho biến thể: Search/filter/pagination combination: Admin JWT · dataset includes 63 users across role and subscription states — search=email-match; page=1; pageSize=10; role=ADMIN; status=ALL] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: UsersController.GetAdminUsers; UserService.GetAdminUsersPagedAsync. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 10. ID-ADMIN-0010 — Quản trị danh sách người dùng (`/api/users/admin`) [Admin JWT · dataset includes 63 users across role and subscription states] — search=email-match; page=0; pageSize=0; role=unknown; status=ALL [ID-ADMIN-0010]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 10 |
| 2 | **ID/Mã kiểm thử** | ID-ADMIN-0010 |
| 3 | **Tên kiểm thử** | Quản trị danh sách người dùng (`/api/users/admin`) [Admin JWT · dataset includes 63 users across role and subscription states] — search=email-match; page=0; pageSize=0; role=unknown; status=ALL [ID-ADMIN-0010] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Admin user list' khi 'Search/filter/pagination combination' bằng dữ liệu 'search=email-match; page=0; pageSize=0; role=unknown; status=ALL'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Admin JWT; dataset includes 63 users across role and subscription states |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: GET /api/users/admin; Admin bearer token; search/page/pageSize/role/status query exactly as TestData. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Search/filter/pagination combination: Admin JWT · dataset includes 63 users across role and subscription states — search=email-match; page=0; pageSize=0; role=unknown; status=ALL]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: Admin JWT · dataset includes 63 users across role and subscription states] Fixture values: Admin JWT; dataset includes 63 users across role and subscription states; case input: search=email-match; page=0; pageSize=0; role=unknown; status=ALL; request/action: GET /api/users/admin; Admin bearer token; search/page/pageSize/role/status query exactly as TestData |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 200. Đối chiếu response với đúng user/role/filter/page hoặc tổng ledger độc lập; không trả dữ liệu profile của user khác và không thay đổi record ngoài scope. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: 200; pageIndex=max(1,page); pageSize clamped 1..50; search/role/status filters applied per service; no non-admin access [Đối chiếu cho biến thể: Search/filter/pagination combination: Admin JWT · dataset includes 63 users across role and subscription states — search=email-match; page=0; pageSize=0; role=unknown; status=ALL] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: UsersController.GetAdminUsers; UserService.GetAdminUsersPagedAsync. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 11. ID-ADMIN-0011 — Quản trị danh sách người dùng (`/api/users/admin`) [Admin JWT · dataset includes 63 users across role and subscription states] — search=email-match; page=-1; pageSize=1; role=ALL; status=ACTIVE [ID-ADMIN-0011]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 11 |
| 2 | **ID/Mã kiểm thử** | ID-ADMIN-0011 |
| 3 | **Tên kiểm thử** | Quản trị danh sách người dùng (`/api/users/admin`) [Admin JWT · dataset includes 63 users across role and subscription states] — search=email-match; page=-1; pageSize=1; role=ALL; status=ACTIVE [ID-ADMIN-0011] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Admin user list' khi 'Search/filter/pagination combination' bằng dữ liệu 'search=email-match; page=-1; pageSize=1; role=ALL; status=ACTIVE'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Admin JWT; dataset includes 63 users across role and subscription states |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: GET /api/users/admin; Admin bearer token; search/page/pageSize/role/status query exactly as TestData. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Search/filter/pagination combination: Admin JWT · dataset includes 63 users across role and subscription states — search=email-match; page=-1; pageSize=1; role=ALL; status=ACTIVE]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: Admin JWT · dataset includes 63 users across role and subscription states] Fixture values: Admin JWT; dataset includes 63 users across role and subscription states; case input: search=email-match; page=-1; pageSize=1; role=ALL; status=ACTIVE; request/action: GET /api/users/admin; Admin bearer token; search/page/pageSize/role/status query exactly as TestData |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 200. Đối chiếu response với đúng user/role/filter/page hoặc tổng ledger độc lập; không trả dữ liệu profile của user khác và không thay đổi record ngoài scope. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: 200; pageIndex=max(1,page); pageSize clamped 1..50; search/role/status filters applied per service; no non-admin access [Đối chiếu cho biến thể: Search/filter/pagination combination: Admin JWT · dataset includes 63 users across role and subscription states — search=email-match; page=-1; pageSize=1; role=ALL; status=ACTIVE] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: UsersController.GetAdminUsers; UserService.GetAdminUsersPagedAsync. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 12. ID-ADMIN-0012 — Quản trị danh sách người dùng (`/api/users/admin`) [Admin JWT · dataset includes 63 users across role and subscription states] — search=email-match; page=2; pageSize=50; role=MEMBER; status=ACTIVE [ID-ADMIN-0012]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 12 |
| 2 | **ID/Mã kiểm thử** | ID-ADMIN-0012 |
| 3 | **Tên kiểm thử** | Quản trị danh sách người dùng (`/api/users/admin`) [Admin JWT · dataset includes 63 users across role and subscription states] — search=email-match; page=2; pageSize=50; role=MEMBER; status=ACTIVE [ID-ADMIN-0012] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Admin user list' khi 'Search/filter/pagination combination' bằng dữ liệu 'search=email-match; page=2; pageSize=50; role=MEMBER; status=ACTIVE'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Admin JWT; dataset includes 63 users across role and subscription states |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: GET /api/users/admin; Admin bearer token; search/page/pageSize/role/status query exactly as TestData. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Search/filter/pagination combination: Admin JWT · dataset includes 63 users across role and subscription states — search=email-match; page=2; pageSize=50; role=MEMBER; status=ACTIVE]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: Admin JWT · dataset includes 63 users across role and subscription states] Fixture values: Admin JWT; dataset includes 63 users across role and subscription states; case input: search=email-match; page=2; pageSize=50; role=MEMBER; status=ACTIVE; request/action: GET /api/users/admin; Admin bearer token; search/page/pageSize/role/status query exactly as TestData |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 200. Đối chiếu response với đúng user/role/filter/page hoặc tổng ledger độc lập; không trả dữ liệu profile của user khác và không thay đổi record ngoài scope. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: 200; pageIndex=max(1,page); pageSize clamped 1..50; search/role/status filters applied per service; no non-admin access [Đối chiếu cho biến thể: Search/filter/pagination combination: Admin JWT · dataset includes 63 users across role and subscription states — search=email-match; page=2; pageSize=50; role=MEMBER; status=ACTIVE] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: UsersController.GetAdminUsers; UserService.GetAdminUsersPagedAsync. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 13. ID-ADMIN-0013 — Quản trị danh sách người dùng (`/api/users/admin`) [Admin JWT · dataset includes 63 users across role and subscription states] — search=email-match; page=999; pageSize=51; role=CHEF; status=EXPIRED [ID-ADMIN-0013]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 13 |
| 2 | **ID/Mã kiểm thử** | ID-ADMIN-0013 |
| 3 | **Tên kiểm thử** | Quản trị danh sách người dùng (`/api/users/admin`) [Admin JWT · dataset includes 63 users across role and subscription states] — search=email-match; page=999; pageSize=51; role=CHEF; status=EXPIRED [ID-ADMIN-0013] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Admin user list' khi 'Search/filter/pagination combination' bằng dữ liệu 'search=email-match; page=999; pageSize=51; role=CHEF; status=EXPIRED'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Admin JWT; dataset includes 63 users across role and subscription states |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: GET /api/users/admin; Admin bearer token; search/page/pageSize/role/status query exactly as TestData. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Search/filter/pagination combination: Admin JWT · dataset includes 63 users across role and subscription states — search=email-match; page=999; pageSize=51; role=CHEF; status=EXPIRED]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: Admin JWT · dataset includes 63 users across role and subscription states] Fixture values: Admin JWT; dataset includes 63 users across role and subscription states; case input: search=email-match; page=999; pageSize=51; role=CHEF; status=EXPIRED; request/action: GET /api/users/admin; Admin bearer token; search/page/pageSize/role/status query exactly as TestData |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 200. Đối chiếu response với đúng user/role/filter/page hoặc tổng ledger độc lập; không trả dữ liệu profile của user khác và không thay đổi record ngoài scope. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: 200; pageIndex=max(1,page); pageSize clamped 1..50; search/role/status filters applied per service; no non-admin access [Đối chiếu cho biến thể: Search/filter/pagination combination: Admin JWT · dataset includes 63 users across role and subscription states — search=email-match; page=999; pageSize=51; role=CHEF; status=EXPIRED] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: UsersController.GetAdminUsers; UserService.GetAdminUsersPagedAsync. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 14. ID-ADMIN-0014 — Quản trị danh sách người dùng (`/api/users/admin`) [Admin JWT · dataset includes 63 users across role and subscription states] — search=email-match; page=1; pageSize=500; role=ADMIN; status=EXPIRED [ID-ADMIN-0014]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 14 |
| 2 | **ID/Mã kiểm thử** | ID-ADMIN-0014 |
| 3 | **Tên kiểm thử** | Quản trị danh sách người dùng (`/api/users/admin`) [Admin JWT · dataset includes 63 users across role and subscription states] — search=email-match; page=1; pageSize=500; role=ADMIN; status=EXPIRED [ID-ADMIN-0014] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Admin user list' khi 'Search/filter/pagination combination' bằng dữ liệu 'search=email-match; page=1; pageSize=500; role=ADMIN; status=EXPIRED'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Admin JWT; dataset includes 63 users across role and subscription states |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: GET /api/users/admin; Admin bearer token; search/page/pageSize/role/status query exactly as TestData. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Search/filter/pagination combination: Admin JWT · dataset includes 63 users across role and subscription states — search=email-match; page=1; pageSize=500; role=ADMIN; status=EXPIRED]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: Admin JWT · dataset includes 63 users across role and subscription states] Fixture values: Admin JWT; dataset includes 63 users across role and subscription states; case input: search=email-match; page=1; pageSize=500; role=ADMIN; status=EXPIRED; request/action: GET /api/users/admin; Admin bearer token; search/page/pageSize/role/status query exactly as TestData |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 200. Đối chiếu response với đúng user/role/filter/page hoặc tổng ledger độc lập; không trả dữ liệu profile của user khác và không thay đổi record ngoài scope. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: 200; pageIndex=max(1,page); pageSize clamped 1..50; search/role/status filters applied per service; no non-admin access [Đối chiếu cho biến thể: Search/filter/pagination combination: Admin JWT · dataset includes 63 users across role and subscription states — search=email-match; page=1; pageSize=500; role=ADMIN; status=EXPIRED] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: UsersController.GetAdminUsers; UserService.GetAdminUsersPagedAsync. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 15. ID-ADMIN-0015 — Quản trị danh sách người dùng (`/api/users/admin`) [Admin JWT · dataset includes 63 users across role and subscription states] — search=email-match; page=3; pageSize=7; role=unknown; status=unknown [ID-ADMIN-0015]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 15 |
| 2 | **ID/Mã kiểm thử** | ID-ADMIN-0015 |
| 3 | **Tên kiểm thử** | Quản trị danh sách người dùng (`/api/users/admin`) [Admin JWT · dataset includes 63 users across role and subscription states] — search=email-match; page=3; pageSize=7; role=unknown; status=unknown [ID-ADMIN-0015] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Admin user list' khi 'Search/filter/pagination combination' bằng dữ liệu 'search=email-match; page=3; pageSize=7; role=unknown; status=unknown'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Admin JWT; dataset includes 63 users across role and subscription states |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: GET /api/users/admin; Admin bearer token; search/page/pageSize/role/status query exactly as TestData. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Search/filter/pagination combination: Admin JWT · dataset includes 63 users across role and subscription states — search=email-match; page=3; pageSize=7; role=unknown; status=unknown]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: Admin JWT · dataset includes 63 users across role and subscription states] Fixture values: Admin JWT; dataset includes 63 users across role and subscription states; case input: search=email-match; page=3; pageSize=7; role=unknown; status=unknown; request/action: GET /api/users/admin; Admin bearer token; search/page/pageSize/role/status query exactly as TestData |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 200. Đối chiếu response với đúng user/role/filter/page hoặc tổng ledger độc lập; không trả dữ liệu profile của user khác và không thay đổi record ngoài scope. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: 200; pageIndex=max(1,page); pageSize clamped 1..50; search/role/status filters applied per service; no non-admin access [Đối chiếu cho biến thể: Search/filter/pagination combination: Admin JWT · dataset includes 63 users across role and subscription states — search=email-match; page=3; pageSize=7; role=unknown; status=unknown] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: UsersController.GetAdminUsers; UserService.GetAdminUsersPagedAsync. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 16. ID-ADMIN-0016 — Quản trị danh sách người dùng (`/api/users/admin`) [Admin JWT · dataset includes 63 users across role and subscription states] — search=email-match; page=1; pageSize=-20; role=ALL; status=unknown [ID-ADMIN-0016]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 16 |
| 2 | **ID/Mã kiểm thử** | ID-ADMIN-0016 |
| 3 | **Tên kiểm thử** | Quản trị danh sách người dùng (`/api/users/admin`) [Admin JWT · dataset includes 63 users across role and subscription states] — search=email-match; page=1; pageSize=-20; role=ALL; status=unknown [ID-ADMIN-0016] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Admin user list' khi 'Search/filter/pagination combination' bằng dữ liệu 'search=email-match; page=1; pageSize=-20; role=ALL; status=unknown'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Admin JWT; dataset includes 63 users across role and subscription states |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: GET /api/users/admin; Admin bearer token; search/page/pageSize/role/status query exactly as TestData. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Search/filter/pagination combination: Admin JWT · dataset includes 63 users across role and subscription states — search=email-match; page=1; pageSize=-20; role=ALL; status=unknown]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: Admin JWT · dataset includes 63 users across role and subscription states] Fixture values: Admin JWT; dataset includes 63 users across role and subscription states; case input: search=email-match; page=1; pageSize=-20; role=ALL; status=unknown; request/action: GET /api/users/admin; Admin bearer token; search/page/pageSize/role/status query exactly as TestData |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 200. Đối chiếu response với đúng user/role/filter/page hoặc tổng ledger độc lập; không trả dữ liệu profile của user khác và không thay đổi record ngoài scope. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: 200; pageIndex=max(1,page); pageSize clamped 1..50; search/role/status filters applied per service; no non-admin access [Đối chiếu cho biến thể: Search/filter/pagination combination: Admin JWT · dataset includes 63 users across role and subscription states — search=email-match; page=1; pageSize=-20; role=ALL; status=unknown] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: UsersController.GetAdminUsers; UserService.GetAdminUsersPagedAsync. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 17. ID-ADMIN-0017 — Quản trị danh sách người dùng (`/api/users/admin`) [Admin JWT · dataset includes 63 users across role and subscription states] — search=username-match; page=1; pageSize=10; role=MEMBER; status=ALL [ID-ADMIN-0017]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 17 |
| 2 | **ID/Mã kiểm thử** | ID-ADMIN-0017 |
| 3 | **Tên kiểm thử** | Quản trị danh sách người dùng (`/api/users/admin`) [Admin JWT · dataset includes 63 users across role and subscription states] — search=username-match; page=1; pageSize=10; role=MEMBER; status=ALL [ID-ADMIN-0017] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Admin user list' khi 'Search/filter/pagination combination' bằng dữ liệu 'search=username-match; page=1; pageSize=10; role=MEMBER; status=ALL'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Admin JWT; dataset includes 63 users across role and subscription states |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: GET /api/users/admin; Admin bearer token; search/page/pageSize/role/status query exactly as TestData. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Search/filter/pagination combination: Admin JWT · dataset includes 63 users across role and subscription states — search=username-match; page=1; pageSize=10; role=MEMBER; status=ALL]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: Admin JWT · dataset includes 63 users across role and subscription states] Fixture values: Admin JWT; dataset includes 63 users across role and subscription states; case input: search=username-match; page=1; pageSize=10; role=MEMBER; status=ALL; request/action: GET /api/users/admin; Admin bearer token; search/page/pageSize/role/status query exactly as TestData |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 200. Đối chiếu response với đúng user/role/filter/page hoặc tổng ledger độc lập; không trả dữ liệu profile của user khác và không thay đổi record ngoài scope. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: 200; pageIndex=max(1,page); pageSize clamped 1..50; search/role/status filters applied per service; no non-admin access [Đối chiếu cho biến thể: Search/filter/pagination combination: Admin JWT · dataset includes 63 users across role and subscription states — search=username-match; page=1; pageSize=10; role=MEMBER; status=ALL] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: UsersController.GetAdminUsers; UserService.GetAdminUsersPagedAsync. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 18. ID-ADMIN-0018 — Quản trị danh sách người dùng (`/api/users/admin`) [Admin JWT · dataset includes 63 users across role and subscription states] — search=username-match; page=0; pageSize=0; role=CHEF; status=ALL [ID-ADMIN-0018]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 18 |
| 2 | **ID/Mã kiểm thử** | ID-ADMIN-0018 |
| 3 | **Tên kiểm thử** | Quản trị danh sách người dùng (`/api/users/admin`) [Admin JWT · dataset includes 63 users across role and subscription states] — search=username-match; page=0; pageSize=0; role=CHEF; status=ALL [ID-ADMIN-0018] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Admin user list' khi 'Search/filter/pagination combination' bằng dữ liệu 'search=username-match; page=0; pageSize=0; role=CHEF; status=ALL'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Admin JWT; dataset includes 63 users across role and subscription states |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: GET /api/users/admin; Admin bearer token; search/page/pageSize/role/status query exactly as TestData. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Search/filter/pagination combination: Admin JWT · dataset includes 63 users across role and subscription states — search=username-match; page=0; pageSize=0; role=CHEF; status=ALL]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: Admin JWT · dataset includes 63 users across role and subscription states] Fixture values: Admin JWT; dataset includes 63 users across role and subscription states; case input: search=username-match; page=0; pageSize=0; role=CHEF; status=ALL; request/action: GET /api/users/admin; Admin bearer token; search/page/pageSize/role/status query exactly as TestData |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 200. Đối chiếu response với đúng user/role/filter/page hoặc tổng ledger độc lập; không trả dữ liệu profile của user khác và không thay đổi record ngoài scope. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: 200; pageIndex=max(1,page); pageSize clamped 1..50; search/role/status filters applied per service; no non-admin access [Đối chiếu cho biến thể: Search/filter/pagination combination: Admin JWT · dataset includes 63 users across role and subscription states — search=username-match; page=0; pageSize=0; role=CHEF; status=ALL] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: UsersController.GetAdminUsers; UserService.GetAdminUsersPagedAsync. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 19. ID-ADMIN-0019 — Quản trị danh sách người dùng (`/api/users/admin`) [Admin JWT · dataset includes 63 users across role and subscription states] — search=username-match; page=-1; pageSize=1; role=ADMIN; status=ACTIVE [ID-ADMIN-0019]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 19 |
| 2 | **ID/Mã kiểm thử** | ID-ADMIN-0019 |
| 3 | **Tên kiểm thử** | Quản trị danh sách người dùng (`/api/users/admin`) [Admin JWT · dataset includes 63 users across role and subscription states] — search=username-match; page=-1; pageSize=1; role=ADMIN; status=ACTIVE [ID-ADMIN-0019] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Admin user list' khi 'Search/filter/pagination combination' bằng dữ liệu 'search=username-match; page=-1; pageSize=1; role=ADMIN; status=ACTIVE'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Admin JWT; dataset includes 63 users across role and subscription states |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: GET /api/users/admin; Admin bearer token; search/page/pageSize/role/status query exactly as TestData. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Search/filter/pagination combination: Admin JWT · dataset includes 63 users across role and subscription states — search=username-match; page=-1; pageSize=1; role=ADMIN; status=ACTIVE]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: Admin JWT · dataset includes 63 users across role and subscription states] Fixture values: Admin JWT; dataset includes 63 users across role and subscription states; case input: search=username-match; page=-1; pageSize=1; role=ADMIN; status=ACTIVE; request/action: GET /api/users/admin; Admin bearer token; search/page/pageSize/role/status query exactly as TestData |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 200. Đối chiếu response với đúng user/role/filter/page hoặc tổng ledger độc lập; không trả dữ liệu profile của user khác và không thay đổi record ngoài scope. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: 200; pageIndex=max(1,page); pageSize clamped 1..50; search/role/status filters applied per service; no non-admin access [Đối chiếu cho biến thể: Search/filter/pagination combination: Admin JWT · dataset includes 63 users across role and subscription states — search=username-match; page=-1; pageSize=1; role=ADMIN; status=ACTIVE] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: UsersController.GetAdminUsers; UserService.GetAdminUsersPagedAsync. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 20. ID-ADMIN-0020 — Quản trị danh sách người dùng (`/api/users/admin`) [Admin JWT · dataset includes 63 users across role and subscription states] — search=username-match; page=2; pageSize=50; role=unknown; status=ACTIVE [ID-ADMIN-0020]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 20 |
| 2 | **ID/Mã kiểm thử** | ID-ADMIN-0020 |
| 3 | **Tên kiểm thử** | Quản trị danh sách người dùng (`/api/users/admin`) [Admin JWT · dataset includes 63 users across role and subscription states] — search=username-match; page=2; pageSize=50; role=unknown; status=ACTIVE [ID-ADMIN-0020] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Admin user list' khi 'Search/filter/pagination combination' bằng dữ liệu 'search=username-match; page=2; pageSize=50; role=unknown; status=ACTIVE'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Admin JWT; dataset includes 63 users across role and subscription states |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: GET /api/users/admin; Admin bearer token; search/page/pageSize/role/status query exactly as TestData. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Search/filter/pagination combination: Admin JWT · dataset includes 63 users across role and subscription states — search=username-match; page=2; pageSize=50; role=unknown; status=ACTIVE]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: Admin JWT · dataset includes 63 users across role and subscription states] Fixture values: Admin JWT; dataset includes 63 users across role and subscription states; case input: search=username-match; page=2; pageSize=50; role=unknown; status=ACTIVE; request/action: GET /api/users/admin; Admin bearer token; search/page/pageSize/role/status query exactly as TestData |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 200. Đối chiếu response với đúng user/role/filter/page hoặc tổng ledger độc lập; không trả dữ liệu profile của user khác và không thay đổi record ngoài scope. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: 200; pageIndex=max(1,page); pageSize clamped 1..50; search/role/status filters applied per service; no non-admin access [Đối chiếu cho biến thể: Search/filter/pagination combination: Admin JWT · dataset includes 63 users across role and subscription states — search=username-match; page=2; pageSize=50; role=unknown; status=ACTIVE] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: UsersController.GetAdminUsers; UserService.GetAdminUsersPagedAsync. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 21. ID-ADMIN-0021 — Quản trị danh sách người dùng (`/api/users/admin`) [Admin JWT · dataset includes 63 users across role and subscription states] — search=username-match; page=999; pageSize=51; role=ALL; status=EXPIRED [ID-ADMIN-0021]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 21 |
| 2 | **ID/Mã kiểm thử** | ID-ADMIN-0021 |
| 3 | **Tên kiểm thử** | Quản trị danh sách người dùng (`/api/users/admin`) [Admin JWT · dataset includes 63 users across role and subscription states] — search=username-match; page=999; pageSize=51; role=ALL; status=EXPIRED [ID-ADMIN-0021] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Admin user list' khi 'Search/filter/pagination combination' bằng dữ liệu 'search=username-match; page=999; pageSize=51; role=ALL; status=EXPIRED'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Admin JWT; dataset includes 63 users across role and subscription states |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: GET /api/users/admin; Admin bearer token; search/page/pageSize/role/status query exactly as TestData. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Search/filter/pagination combination: Admin JWT · dataset includes 63 users across role and subscription states — search=username-match; page=999; pageSize=51; role=ALL; status=EXPIRED]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: Admin JWT · dataset includes 63 users across role and subscription states] Fixture values: Admin JWT; dataset includes 63 users across role and subscription states; case input: search=username-match; page=999; pageSize=51; role=ALL; status=EXPIRED; request/action: GET /api/users/admin; Admin bearer token; search/page/pageSize/role/status query exactly as TestData |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 200. Đối chiếu response với đúng user/role/filter/page hoặc tổng ledger độc lập; không trả dữ liệu profile của user khác và không thay đổi record ngoài scope. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: 200; pageIndex=max(1,page); pageSize clamped 1..50; search/role/status filters applied per service; no non-admin access [Đối chiếu cho biến thể: Search/filter/pagination combination: Admin JWT · dataset includes 63 users across role and subscription states — search=username-match; page=999; pageSize=51; role=ALL; status=EXPIRED] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: UsersController.GetAdminUsers; UserService.GetAdminUsersPagedAsync. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 22. ID-ADMIN-0022 — Quản trị danh sách người dùng (`/api/users/admin`) [Admin JWT · dataset includes 63 users across role and subscription states] — search=username-match; page=1; pageSize=500; role=MEMBER; status=EXPIRED [ID-ADMIN-0022]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 22 |
| 2 | **ID/Mã kiểm thử** | ID-ADMIN-0022 |
| 3 | **Tên kiểm thử** | Quản trị danh sách người dùng (`/api/users/admin`) [Admin JWT · dataset includes 63 users across role and subscription states] — search=username-match; page=1; pageSize=500; role=MEMBER; status=EXPIRED [ID-ADMIN-0022] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Admin user list' khi 'Search/filter/pagination combination' bằng dữ liệu 'search=username-match; page=1; pageSize=500; role=MEMBER; status=EXPIRED'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Admin JWT; dataset includes 63 users across role and subscription states |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: GET /api/users/admin; Admin bearer token; search/page/pageSize/role/status query exactly as TestData. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Search/filter/pagination combination: Admin JWT · dataset includes 63 users across role and subscription states — search=username-match; page=1; pageSize=500; role=MEMBER; status=EXPIRED]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: Admin JWT · dataset includes 63 users across role and subscription states] Fixture values: Admin JWT; dataset includes 63 users across role and subscription states; case input: search=username-match; page=1; pageSize=500; role=MEMBER; status=EXPIRED; request/action: GET /api/users/admin; Admin bearer token; search/page/pageSize/role/status query exactly as TestData |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 200. Đối chiếu response với đúng user/role/filter/page hoặc tổng ledger độc lập; không trả dữ liệu profile của user khác và không thay đổi record ngoài scope. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: 200; pageIndex=max(1,page); pageSize clamped 1..50; search/role/status filters applied per service; no non-admin access [Đối chiếu cho biến thể: Search/filter/pagination combination: Admin JWT · dataset includes 63 users across role and subscription states — search=username-match; page=1; pageSize=500; role=MEMBER; status=EXPIRED] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: UsersController.GetAdminUsers; UserService.GetAdminUsersPagedAsync. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 23. ID-ADMIN-0023 — Quản trị danh sách người dùng (`/api/users/admin`) [Admin JWT · dataset includes 63 users across role and subscription states] — search=username-match; page=3; pageSize=7; role=CHEF; status=unknown [ID-ADMIN-0023]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 23 |
| 2 | **ID/Mã kiểm thử** | ID-ADMIN-0023 |
| 3 | **Tên kiểm thử** | Quản trị danh sách người dùng (`/api/users/admin`) [Admin JWT · dataset includes 63 users across role and subscription states] — search=username-match; page=3; pageSize=7; role=CHEF; status=unknown [ID-ADMIN-0023] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Admin user list' khi 'Search/filter/pagination combination' bằng dữ liệu 'search=username-match; page=3; pageSize=7; role=CHEF; status=unknown'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Admin JWT; dataset includes 63 users across role and subscription states |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: GET /api/users/admin; Admin bearer token; search/page/pageSize/role/status query exactly as TestData. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Search/filter/pagination combination: Admin JWT · dataset includes 63 users across role and subscription states — search=username-match; page=3; pageSize=7; role=CHEF; status=unknown]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: Admin JWT · dataset includes 63 users across role and subscription states] Fixture values: Admin JWT; dataset includes 63 users across role and subscription states; case input: search=username-match; page=3; pageSize=7; role=CHEF; status=unknown; request/action: GET /api/users/admin; Admin bearer token; search/page/pageSize/role/status query exactly as TestData |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 200. Đối chiếu response với đúng user/role/filter/page hoặc tổng ledger độc lập; không trả dữ liệu profile của user khác và không thay đổi record ngoài scope. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: 200; pageIndex=max(1,page); pageSize clamped 1..50; search/role/status filters applied per service; no non-admin access [Đối chiếu cho biến thể: Search/filter/pagination combination: Admin JWT · dataset includes 63 users across role and subscription states — search=username-match; page=3; pageSize=7; role=CHEF; status=unknown] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: UsersController.GetAdminUsers; UserService.GetAdminUsersPagedAsync. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 24. ID-ADMIN-0024 — Quản trị danh sách người dùng (`/api/users/admin`) [Admin JWT · dataset includes 63 users across role and subscription states] — search=username-match; page=1; pageSize=-20; role=ADMIN; status=unknown [ID-ADMIN-0024]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 24 |
| 2 | **ID/Mã kiểm thử** | ID-ADMIN-0024 |
| 3 | **Tên kiểm thử** | Quản trị danh sách người dùng (`/api/users/admin`) [Admin JWT · dataset includes 63 users across role and subscription states] — search=username-match; page=1; pageSize=-20; role=ADMIN; status=unknown [ID-ADMIN-0024] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Admin user list' khi 'Search/filter/pagination combination' bằng dữ liệu 'search=username-match; page=1; pageSize=-20; role=ADMIN; status=unknown'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Admin JWT; dataset includes 63 users across role and subscription states |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: GET /api/users/admin; Admin bearer token; search/page/pageSize/role/status query exactly as TestData. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Search/filter/pagination combination: Admin JWT · dataset includes 63 users across role and subscription states — search=username-match; page=1; pageSize=-20; role=ADMIN; status=unknown]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: Admin JWT · dataset includes 63 users across role and subscription states] Fixture values: Admin JWT; dataset includes 63 users across role and subscription states; case input: search=username-match; page=1; pageSize=-20; role=ADMIN; status=unknown; request/action: GET /api/users/admin; Admin bearer token; search/page/pageSize/role/status query exactly as TestData |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 200. Đối chiếu response với đúng user/role/filter/page hoặc tổng ledger độc lập; không trả dữ liệu profile của user khác và không thay đổi record ngoài scope. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: 200; pageIndex=max(1,page); pageSize clamped 1..50; search/role/status filters applied per service; no non-admin access [Đối chiếu cho biến thể: Search/filter/pagination combination: Admin JWT · dataset includes 63 users across role and subscription states — search=username-match; page=1; pageSize=-20; role=ADMIN; status=unknown] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: UsersController.GetAdminUsers; UserService.GetAdminUsersPagedAsync. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 25. ID-ADMIN-0025 — Quản trị danh sách người dùng (`/api/users/admin`) [Admin JWT · dataset includes 63 users across role and subscription states] — search=unmatched; page=1; pageSize=10; role=unknown; status=ALL [ID-ADMIN-0025]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 25 |
| 2 | **ID/Mã kiểm thử** | ID-ADMIN-0025 |
| 3 | **Tên kiểm thử** | Quản trị danh sách người dùng (`/api/users/admin`) [Admin JWT · dataset includes 63 users across role and subscription states] — search=unmatched; page=1; pageSize=10; role=unknown; status=ALL [ID-ADMIN-0025] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Admin user list' khi 'Search/filter/pagination combination' bằng dữ liệu 'search=unmatched; page=1; pageSize=10; role=unknown; status=ALL'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Admin JWT; dataset includes 63 users across role and subscription states |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: GET /api/users/admin; Admin bearer token; search/page/pageSize/role/status query exactly as TestData. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Search/filter/pagination combination: Admin JWT · dataset includes 63 users across role and subscription states — search=unmatched; page=1; pageSize=10; role=unknown; status=ALL]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: Admin JWT · dataset includes 63 users across role and subscription states] Fixture values: Admin JWT; dataset includes 63 users across role and subscription states; case input: search=unmatched; page=1; pageSize=10; role=unknown; status=ALL; request/action: GET /api/users/admin; Admin bearer token; search/page/pageSize/role/status query exactly as TestData |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 200. Đối chiếu response với đúng user/role/filter/page hoặc tổng ledger độc lập; không trả dữ liệu profile của user khác và không thay đổi record ngoài scope. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: 200; pageIndex=max(1,page); pageSize clamped 1..50; search/role/status filters applied per service; no non-admin access [Đối chiếu cho biến thể: Search/filter/pagination combination: Admin JWT · dataset includes 63 users across role and subscription states — search=unmatched; page=1; pageSize=10; role=unknown; status=ALL] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: UsersController.GetAdminUsers; UserService.GetAdminUsersPagedAsync. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 26. ID-ADMIN-0026 — Quản trị danh sách người dùng (`/api/users/admin`) [Admin JWT · dataset includes 63 users across role and subscription states] — search=unmatched; page=0; pageSize=0; role=ALL; status=ALL [ID-ADMIN-0026]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 26 |
| 2 | **ID/Mã kiểm thử** | ID-ADMIN-0026 |
| 3 | **Tên kiểm thử** | Quản trị danh sách người dùng (`/api/users/admin`) [Admin JWT · dataset includes 63 users across role and subscription states] — search=unmatched; page=0; pageSize=0; role=ALL; status=ALL [ID-ADMIN-0026] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Admin user list' khi 'Search/filter/pagination combination' bằng dữ liệu 'search=unmatched; page=0; pageSize=0; role=ALL; status=ALL'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Admin JWT; dataset includes 63 users across role and subscription states |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: GET /api/users/admin; Admin bearer token; search/page/pageSize/role/status query exactly as TestData. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Search/filter/pagination combination: Admin JWT · dataset includes 63 users across role and subscription states — search=unmatched; page=0; pageSize=0; role=ALL; status=ALL]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: Admin JWT · dataset includes 63 users across role and subscription states] Fixture values: Admin JWT; dataset includes 63 users across role and subscription states; case input: search=unmatched; page=0; pageSize=0; role=ALL; status=ALL; request/action: GET /api/users/admin; Admin bearer token; search/page/pageSize/role/status query exactly as TestData |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 200. Đối chiếu response với đúng user/role/filter/page hoặc tổng ledger độc lập; không trả dữ liệu profile của user khác và không thay đổi record ngoài scope. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: 200; pageIndex=max(1,page); pageSize clamped 1..50; search/role/status filters applied per service; no non-admin access [Đối chiếu cho biến thể: Search/filter/pagination combination: Admin JWT · dataset includes 63 users across role and subscription states — search=unmatched; page=0; pageSize=0; role=ALL; status=ALL] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: UsersController.GetAdminUsers; UserService.GetAdminUsersPagedAsync. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 27. ID-ADMIN-0027 — Quản trị danh sách người dùng (`/api/users/admin`) [Admin JWT · dataset includes 63 users across role and subscription states] — search=unmatched; page=-1; pageSize=1; role=MEMBER; status=ACTIVE [ID-ADMIN-0027]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 27 |
| 2 | **ID/Mã kiểm thử** | ID-ADMIN-0027 |
| 3 | **Tên kiểm thử** | Quản trị danh sách người dùng (`/api/users/admin`) [Admin JWT · dataset includes 63 users across role and subscription states] — search=unmatched; page=-1; pageSize=1; role=MEMBER; status=ACTIVE [ID-ADMIN-0027] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Admin user list' khi 'Search/filter/pagination combination' bằng dữ liệu 'search=unmatched; page=-1; pageSize=1; role=MEMBER; status=ACTIVE'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Admin JWT; dataset includes 63 users across role and subscription states |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: GET /api/users/admin; Admin bearer token; search/page/pageSize/role/status query exactly as TestData. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Search/filter/pagination combination: Admin JWT · dataset includes 63 users across role and subscription states — search=unmatched; page=-1; pageSize=1; role=MEMBER; status=ACTIVE]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: Admin JWT · dataset includes 63 users across role and subscription states] Fixture values: Admin JWT; dataset includes 63 users across role and subscription states; case input: search=unmatched; page=-1; pageSize=1; role=MEMBER; status=ACTIVE; request/action: GET /api/users/admin; Admin bearer token; search/page/pageSize/role/status query exactly as TestData |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 200. Đối chiếu response với đúng user/role/filter/page hoặc tổng ledger độc lập; không trả dữ liệu profile của user khác và không thay đổi record ngoài scope. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: 200; pageIndex=max(1,page); pageSize clamped 1..50; search/role/status filters applied per service; no non-admin access [Đối chiếu cho biến thể: Search/filter/pagination combination: Admin JWT · dataset includes 63 users across role and subscription states — search=unmatched; page=-1; pageSize=1; role=MEMBER; status=ACTIVE] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: UsersController.GetAdminUsers; UserService.GetAdminUsersPagedAsync. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 28. ID-ADMIN-0028 — Quản trị danh sách người dùng (`/api/users/admin`) [Admin JWT · dataset includes 63 users across role and subscription states] — search=unmatched; page=2; pageSize=50; role=CHEF; status=ACTIVE [ID-ADMIN-0028]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 28 |
| 2 | **ID/Mã kiểm thử** | ID-ADMIN-0028 |
| 3 | **Tên kiểm thử** | Quản trị danh sách người dùng (`/api/users/admin`) [Admin JWT · dataset includes 63 users across role and subscription states] — search=unmatched; page=2; pageSize=50; role=CHEF; status=ACTIVE [ID-ADMIN-0028] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Admin user list' khi 'Search/filter/pagination combination' bằng dữ liệu 'search=unmatched; page=2; pageSize=50; role=CHEF; status=ACTIVE'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Admin JWT; dataset includes 63 users across role and subscription states |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: GET /api/users/admin; Admin bearer token; search/page/pageSize/role/status query exactly as TestData. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Search/filter/pagination combination: Admin JWT · dataset includes 63 users across role and subscription states — search=unmatched; page=2; pageSize=50; role=CHEF; status=ACTIVE]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: Admin JWT · dataset includes 63 users across role and subscription states] Fixture values: Admin JWT; dataset includes 63 users across role and subscription states; case input: search=unmatched; page=2; pageSize=50; role=CHEF; status=ACTIVE; request/action: GET /api/users/admin; Admin bearer token; search/page/pageSize/role/status query exactly as TestData |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 200. Đối chiếu response với đúng user/role/filter/page hoặc tổng ledger độc lập; không trả dữ liệu profile của user khác và không thay đổi record ngoài scope. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: 200; pageIndex=max(1,page); pageSize clamped 1..50; search/role/status filters applied per service; no non-admin access [Đối chiếu cho biến thể: Search/filter/pagination combination: Admin JWT · dataset includes 63 users across role and subscription states — search=unmatched; page=2; pageSize=50; role=CHEF; status=ACTIVE] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: UsersController.GetAdminUsers; UserService.GetAdminUsersPagedAsync. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 29. ID-ADMIN-0029 — Quản trị danh sách người dùng (`/api/users/admin`) [Admin JWT · dataset includes 63 users across role and subscription states] — search=unmatched; page=999; pageSize=51; role=ADMIN; status=EXPIRED [ID-ADMIN-0029]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 29 |
| 2 | **ID/Mã kiểm thử** | ID-ADMIN-0029 |
| 3 | **Tên kiểm thử** | Quản trị danh sách người dùng (`/api/users/admin`) [Admin JWT · dataset includes 63 users across role and subscription states] — search=unmatched; page=999; pageSize=51; role=ADMIN; status=EXPIRED [ID-ADMIN-0029] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Admin user list' khi 'Search/filter/pagination combination' bằng dữ liệu 'search=unmatched; page=999; pageSize=51; role=ADMIN; status=EXPIRED'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Admin JWT; dataset includes 63 users across role and subscription states |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: GET /api/users/admin; Admin bearer token; search/page/pageSize/role/status query exactly as TestData. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Search/filter/pagination combination: Admin JWT · dataset includes 63 users across role and subscription states — search=unmatched; page=999; pageSize=51; role=ADMIN; status=EXPIRED]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: Admin JWT · dataset includes 63 users across role and subscription states] Fixture values: Admin JWT; dataset includes 63 users across role and subscription states; case input: search=unmatched; page=999; pageSize=51; role=ADMIN; status=EXPIRED; request/action: GET /api/users/admin; Admin bearer token; search/page/pageSize/role/status query exactly as TestData |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 200. Đối chiếu response với đúng user/role/filter/page hoặc tổng ledger độc lập; không trả dữ liệu profile của user khác và không thay đổi record ngoài scope. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: 200; pageIndex=max(1,page); pageSize clamped 1..50; search/role/status filters applied per service; no non-admin access [Đối chiếu cho biến thể: Search/filter/pagination combination: Admin JWT · dataset includes 63 users across role and subscription states — search=unmatched; page=999; pageSize=51; role=ADMIN; status=EXPIRED] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: UsersController.GetAdminUsers; UserService.GetAdminUsersPagedAsync. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 30. ID-ADMIN-0030 — Quản trị danh sách người dùng (`/api/users/admin`) [Admin JWT · dataset includes 63 users across role and subscription states] — search=unmatched; page=1; pageSize=500; role=unknown; status=EXPIRED [ID-ADMIN-0030]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 30 |
| 2 | **ID/Mã kiểm thử** | ID-ADMIN-0030 |
| 3 | **Tên kiểm thử** | Quản trị danh sách người dùng (`/api/users/admin`) [Admin JWT · dataset includes 63 users across role and subscription states] — search=unmatched; page=1; pageSize=500; role=unknown; status=EXPIRED [ID-ADMIN-0030] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Admin user list' khi 'Search/filter/pagination combination' bằng dữ liệu 'search=unmatched; page=1; pageSize=500; role=unknown; status=EXPIRED'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Admin JWT; dataset includes 63 users across role and subscription states |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: GET /api/users/admin; Admin bearer token; search/page/pageSize/role/status query exactly as TestData. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Search/filter/pagination combination: Admin JWT · dataset includes 63 users across role and subscription states — search=unmatched; page=1; pageSize=500; role=unknown; status=EXPIRED]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: Admin JWT · dataset includes 63 users across role and subscription states] Fixture values: Admin JWT; dataset includes 63 users across role and subscription states; case input: search=unmatched; page=1; pageSize=500; role=unknown; status=EXPIRED; request/action: GET /api/users/admin; Admin bearer token; search/page/pageSize/role/status query exactly as TestData |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 200. Đối chiếu response với đúng user/role/filter/page hoặc tổng ledger độc lập; không trả dữ liệu profile của user khác và không thay đổi record ngoài scope. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: 200; pageIndex=max(1,page); pageSize clamped 1..50; search/role/status filters applied per service; no non-admin access [Đối chiếu cho biến thể: Search/filter/pagination combination: Admin JWT · dataset includes 63 users across role and subscription states — search=unmatched; page=1; pageSize=500; role=unknown; status=EXPIRED] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: UsersController.GetAdminUsers; UserService.GetAdminUsersPagedAsync. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 31. ID-ADMIN-0031 — Quản trị danh sách người dùng (`/api/users/admin`) [Admin JWT · dataset includes 63 users across role and subscription states] — search=unmatched; page=3; pageSize=7; role=ALL; status=unknown [ID-ADMIN-0031]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 31 |
| 2 | **ID/Mã kiểm thử** | ID-ADMIN-0031 |
| 3 | **Tên kiểm thử** | Quản trị danh sách người dùng (`/api/users/admin`) [Admin JWT · dataset includes 63 users across role and subscription states] — search=unmatched; page=3; pageSize=7; role=ALL; status=unknown [ID-ADMIN-0031] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Admin user list' khi 'Search/filter/pagination combination' bằng dữ liệu 'search=unmatched; page=3; pageSize=7; role=ALL; status=unknown'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Admin JWT; dataset includes 63 users across role and subscription states |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: GET /api/users/admin; Admin bearer token; search/page/pageSize/role/status query exactly as TestData. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Search/filter/pagination combination: Admin JWT · dataset includes 63 users across role and subscription states — search=unmatched; page=3; pageSize=7; role=ALL; status=unknown]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: Admin JWT · dataset includes 63 users across role and subscription states] Fixture values: Admin JWT; dataset includes 63 users across role and subscription states; case input: search=unmatched; page=3; pageSize=7; role=ALL; status=unknown; request/action: GET /api/users/admin; Admin bearer token; search/page/pageSize/role/status query exactly as TestData |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 200. Đối chiếu response với đúng user/role/filter/page hoặc tổng ledger độc lập; không trả dữ liệu profile của user khác và không thay đổi record ngoài scope. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: 200; pageIndex=max(1,page); pageSize clamped 1..50; search/role/status filters applied per service; no non-admin access [Đối chiếu cho biến thể: Search/filter/pagination combination: Admin JWT · dataset includes 63 users across role and subscription states — search=unmatched; page=3; pageSize=7; role=ALL; status=unknown] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: UsersController.GetAdminUsers; UserService.GetAdminUsersPagedAsync. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 32. ID-ADMIN-0032 — Quản trị danh sách người dùng (`/api/users/admin`) [Admin JWT · dataset includes 63 users across role and subscription states] — search=unmatched; page=1; pageSize=-20; role=MEMBER; status=unknown [ID-ADMIN-0032]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 32 |
| 2 | **ID/Mã kiểm thử** | ID-ADMIN-0032 |
| 3 | **Tên kiểm thử** | Quản trị danh sách người dùng (`/api/users/admin`) [Admin JWT · dataset includes 63 users across role and subscription states] — search=unmatched; page=1; pageSize=-20; role=MEMBER; status=unknown [ID-ADMIN-0032] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Admin user list' khi 'Search/filter/pagination combination' bằng dữ liệu 'search=unmatched; page=1; pageSize=-20; role=MEMBER; status=unknown'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Admin JWT; dataset includes 63 users across role and subscription states |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: GET /api/users/admin; Admin bearer token; search/page/pageSize/role/status query exactly as TestData. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Search/filter/pagination combination: Admin JWT · dataset includes 63 users across role and subscription states — search=unmatched; page=1; pageSize=-20; role=MEMBER; status=unknown]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: Admin JWT · dataset includes 63 users across role and subscription states] Fixture values: Admin JWT; dataset includes 63 users across role and subscription states; case input: search=unmatched; page=1; pageSize=-20; role=MEMBER; status=unknown; request/action: GET /api/users/admin; Admin bearer token; search/page/pageSize/role/status query exactly as TestData |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 200. Đối chiếu response với đúng user/role/filter/page hoặc tổng ledger độc lập; không trả dữ liệu profile của user khác và không thay đổi record ngoài scope. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: 200; pageIndex=max(1,page); pageSize clamped 1..50; search/role/status filters applied per service; no non-admin access [Đối chiếu cho biến thể: Search/filter/pagination combination: Admin JWT · dataset includes 63 users across role and subscription states — search=unmatched; page=1; pageSize=-20; role=MEMBER; status=unknown] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: UsersController.GetAdminUsers; UserService.GetAdminUsersPagedAsync. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 33. ID-ADMIN-0033 — Quản trị danh sách người dùng (`/api/users/admin`) [Admin JWT · dataset includes 63 users across role and subscription states] — search=mixed-case-and-spaces; page=1; pageSize=10; role=CHEF; status=ALL [ID-ADMIN-0033]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 33 |
| 2 | **ID/Mã kiểm thử** | ID-ADMIN-0033 |
| 3 | **Tên kiểm thử** | Quản trị danh sách người dùng (`/api/users/admin`) [Admin JWT · dataset includes 63 users across role and subscription states] — search=mixed-case-and-spaces; page=1; pageSize=10; role=CHEF; status=ALL [ID-ADMIN-0033] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Admin user list' khi 'Search/filter/pagination combination' bằng dữ liệu 'search=mixed-case-and-spaces; page=1; pageSize=10; role=CHEF; status=ALL'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Admin JWT; dataset includes 63 users across role and subscription states |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: GET /api/users/admin; Admin bearer token; search/page/pageSize/role/status query exactly as TestData. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Search/filter/pagination combination: Admin JWT · dataset includes 63 users across role and subscription states — search=mixed-case-and-spaces; page=1; pageSize=10; role=CHEF; status=ALL]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: Admin JWT · dataset includes 63 users across role and subscription states] Fixture values: Admin JWT; dataset includes 63 users across role and subscription states; case input: search=mixed-case-and-spaces; page=1; pageSize=10; role=CHEF; status=ALL; request/action: GET /api/users/admin; Admin bearer token; search/page/pageSize/role/status query exactly as TestData |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 200. Đối chiếu response với đúng user/role/filter/page hoặc tổng ledger độc lập; không trả dữ liệu profile của user khác và không thay đổi record ngoài scope. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: 200; pageIndex=max(1,page); pageSize clamped 1..50; search/role/status filters applied per service; no non-admin access [Đối chiếu cho biến thể: Search/filter/pagination combination: Admin JWT · dataset includes 63 users across role and subscription states — search=mixed-case-and-spaces; page=1; pageSize=10; role=CHEF; status=ALL] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: UsersController.GetAdminUsers; UserService.GetAdminUsersPagedAsync. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 34. ID-ADMIN-0034 — Quản trị danh sách người dùng (`/api/users/admin`) [Admin JWT · dataset includes 63 users across role and subscription states] — search=mixed-case-and-spaces; page=0; pageSize=0; role=ADMIN; status=ALL [ID-ADMIN-0034]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 34 |
| 2 | **ID/Mã kiểm thử** | ID-ADMIN-0034 |
| 3 | **Tên kiểm thử** | Quản trị danh sách người dùng (`/api/users/admin`) [Admin JWT · dataset includes 63 users across role and subscription states] — search=mixed-case-and-spaces; page=0; pageSize=0; role=ADMIN; status=ALL [ID-ADMIN-0034] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Admin user list' khi 'Search/filter/pagination combination' bằng dữ liệu 'search=mixed-case-and-spaces; page=0; pageSize=0; role=ADMIN; status=ALL'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Admin JWT; dataset includes 63 users across role and subscription states |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: GET /api/users/admin; Admin bearer token; search/page/pageSize/role/status query exactly as TestData. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Search/filter/pagination combination: Admin JWT · dataset includes 63 users across role and subscription states — search=mixed-case-and-spaces; page=0; pageSize=0; role=ADMIN; status=ALL]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: Admin JWT · dataset includes 63 users across role and subscription states] Fixture values: Admin JWT; dataset includes 63 users across role and subscription states; case input: search=mixed-case-and-spaces; page=0; pageSize=0; role=ADMIN; status=ALL; request/action: GET /api/users/admin; Admin bearer token; search/page/pageSize/role/status query exactly as TestData |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 200. Đối chiếu response với đúng user/role/filter/page hoặc tổng ledger độc lập; không trả dữ liệu profile của user khác và không thay đổi record ngoài scope. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: 200; pageIndex=max(1,page); pageSize clamped 1..50; search/role/status filters applied per service; no non-admin access [Đối chiếu cho biến thể: Search/filter/pagination combination: Admin JWT · dataset includes 63 users across role and subscription states — search=mixed-case-and-spaces; page=0; pageSize=0; role=ADMIN; status=ALL] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: UsersController.GetAdminUsers; UserService.GetAdminUsersPagedAsync. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 35. ID-ADMIN-0035 — Quản trị danh sách người dùng (`/api/users/admin`) [Admin JWT · dataset includes 63 users across role and subscription states] — search=mixed-case-and-spaces; page=-1; pageSize=1; role=unknown; status=ACTIVE [ID-ADMIN-0035]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 35 |
| 2 | **ID/Mã kiểm thử** | ID-ADMIN-0035 |
| 3 | **Tên kiểm thử** | Quản trị danh sách người dùng (`/api/users/admin`) [Admin JWT · dataset includes 63 users across role and subscription states] — search=mixed-case-and-spaces; page=-1; pageSize=1; role=unknown; status=ACTIVE [ID-ADMIN-0035] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Admin user list' khi 'Search/filter/pagination combination' bằng dữ liệu 'search=mixed-case-and-spaces; page=-1; pageSize=1; role=unknown; status=ACTIVE'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Admin JWT; dataset includes 63 users across role and subscription states |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: GET /api/users/admin; Admin bearer token; search/page/pageSize/role/status query exactly as TestData. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Search/filter/pagination combination: Admin JWT · dataset includes 63 users across role and subscription states — search=mixed-case-and-spaces; page=-1; pageSize=1; role=unknown; status=ACTIVE]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: Admin JWT · dataset includes 63 users across role and subscription states] Fixture values: Admin JWT; dataset includes 63 users across role and subscription states; case input: search=mixed-case-and-spaces; page=-1; pageSize=1; role=unknown; status=ACTIVE; request/action: GET /api/users/admin; Admin bearer token; search/page/pageSize/role/status query exactly as TestData |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 200. Đối chiếu response với đúng user/role/filter/page hoặc tổng ledger độc lập; không trả dữ liệu profile của user khác và không thay đổi record ngoài scope. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: 200; pageIndex=max(1,page); pageSize clamped 1..50; search/role/status filters applied per service; no non-admin access [Đối chiếu cho biến thể: Search/filter/pagination combination: Admin JWT · dataset includes 63 users across role and subscription states — search=mixed-case-and-spaces; page=-1; pageSize=1; role=unknown; status=ACTIVE] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: UsersController.GetAdminUsers; UserService.GetAdminUsersPagedAsync. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 36. ID-ADMIN-0036 — Quản trị danh sách người dùng (`/api/users/admin`) [Admin JWT · dataset includes 63 users across role and subscription states] — search=mixed-case-and-spaces; page=2; pageSize=50; role=ALL; status=ACTIVE [ID-ADMIN-0036]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 36 |
| 2 | **ID/Mã kiểm thử** | ID-ADMIN-0036 |
| 3 | **Tên kiểm thử** | Quản trị danh sách người dùng (`/api/users/admin`) [Admin JWT · dataset includes 63 users across role and subscription states] — search=mixed-case-and-spaces; page=2; pageSize=50; role=ALL; status=ACTIVE [ID-ADMIN-0036] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Admin user list' khi 'Search/filter/pagination combination' bằng dữ liệu 'search=mixed-case-and-spaces; page=2; pageSize=50; role=ALL; status=ACTIVE'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Admin JWT; dataset includes 63 users across role and subscription states |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: GET /api/users/admin; Admin bearer token; search/page/pageSize/role/status query exactly as TestData. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Search/filter/pagination combination: Admin JWT · dataset includes 63 users across role and subscription states — search=mixed-case-and-spaces; page=2; pageSize=50; role=ALL; status=ACTIVE]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: Admin JWT · dataset includes 63 users across role and subscription states] Fixture values: Admin JWT; dataset includes 63 users across role and subscription states; case input: search=mixed-case-and-spaces; page=2; pageSize=50; role=ALL; status=ACTIVE; request/action: GET /api/users/admin; Admin bearer token; search/page/pageSize/role/status query exactly as TestData |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 200. Đối chiếu response với đúng user/role/filter/page hoặc tổng ledger độc lập; không trả dữ liệu profile của user khác và không thay đổi record ngoài scope. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: 200; pageIndex=max(1,page); pageSize clamped 1..50; search/role/status filters applied per service; no non-admin access [Đối chiếu cho biến thể: Search/filter/pagination combination: Admin JWT · dataset includes 63 users across role and subscription states — search=mixed-case-and-spaces; page=2; pageSize=50; role=ALL; status=ACTIVE] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: UsersController.GetAdminUsers; UserService.GetAdminUsersPagedAsync. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 37. ID-ADMIN-0037 — Quản trị danh sách người dùng (`/api/users/admin`) [Admin JWT · dataset includes 63 users across role and subscription states] — search=mixed-case-and-spaces; page=999; pageSize=51; role=MEMBER; status=EXPIRED [ID-ADMIN-0037]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 37 |
| 2 | **ID/Mã kiểm thử** | ID-ADMIN-0037 |
| 3 | **Tên kiểm thử** | Quản trị danh sách người dùng (`/api/users/admin`) [Admin JWT · dataset includes 63 users across role and subscription states] — search=mixed-case-and-spaces; page=999; pageSize=51; role=MEMBER; status=EXPIRED [ID-ADMIN-0037] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Admin user list' khi 'Search/filter/pagination combination' bằng dữ liệu 'search=mixed-case-and-spaces; page=999; pageSize=51; role=MEMBER; status=EXPIRED'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Admin JWT; dataset includes 63 users across role and subscription states |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: GET /api/users/admin; Admin bearer token; search/page/pageSize/role/status query exactly as TestData. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Search/filter/pagination combination: Admin JWT · dataset includes 63 users across role and subscription states — search=mixed-case-and-spaces; page=999; pageSize=51; role=MEMBER; status=EXPIRED]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: Admin JWT · dataset includes 63 users across role and subscription states] Fixture values: Admin JWT; dataset includes 63 users across role and subscription states; case input: search=mixed-case-and-spaces; page=999; pageSize=51; role=MEMBER; status=EXPIRED; request/action: GET /api/users/admin; Admin bearer token; search/page/pageSize/role/status query exactly as TestData |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 200. Đối chiếu response với đúng user/role/filter/page hoặc tổng ledger độc lập; không trả dữ liệu profile của user khác và không thay đổi record ngoài scope. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: 200; pageIndex=max(1,page); pageSize clamped 1..50; search/role/status filters applied per service; no non-admin access [Đối chiếu cho biến thể: Search/filter/pagination combination: Admin JWT · dataset includes 63 users across role and subscription states — search=mixed-case-and-spaces; page=999; pageSize=51; role=MEMBER; status=EXPIRED] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: UsersController.GetAdminUsers; UserService.GetAdminUsersPagedAsync. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 38. ID-ADMIN-0038 — Quản trị danh sách người dùng (`/api/users/admin`) [Admin JWT · dataset includes 63 users across role and subscription states] — search=mixed-case-and-spaces; page=1; pageSize=500; role=CHEF; status=EXPIRED [ID-ADMIN-0038]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 38 |
| 2 | **ID/Mã kiểm thử** | ID-ADMIN-0038 |
| 3 | **Tên kiểm thử** | Quản trị danh sách người dùng (`/api/users/admin`) [Admin JWT · dataset includes 63 users across role and subscription states] — search=mixed-case-and-spaces; page=1; pageSize=500; role=CHEF; status=EXPIRED [ID-ADMIN-0038] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Admin user list' khi 'Search/filter/pagination combination' bằng dữ liệu 'search=mixed-case-and-spaces; page=1; pageSize=500; role=CHEF; status=EXPIRED'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Admin JWT; dataset includes 63 users across role and subscription states |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: GET /api/users/admin; Admin bearer token; search/page/pageSize/role/status query exactly as TestData. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Search/filter/pagination combination: Admin JWT · dataset includes 63 users across role and subscription states — search=mixed-case-and-spaces; page=1; pageSize=500; role=CHEF; status=EXPIRED]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: Admin JWT · dataset includes 63 users across role and subscription states] Fixture values: Admin JWT; dataset includes 63 users across role and subscription states; case input: search=mixed-case-and-spaces; page=1; pageSize=500; role=CHEF; status=EXPIRED; request/action: GET /api/users/admin; Admin bearer token; search/page/pageSize/role/status query exactly as TestData |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 200. Đối chiếu response với đúng user/role/filter/page hoặc tổng ledger độc lập; không trả dữ liệu profile của user khác và không thay đổi record ngoài scope. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: 200; pageIndex=max(1,page); pageSize clamped 1..50; search/role/status filters applied per service; no non-admin access [Đối chiếu cho biến thể: Search/filter/pagination combination: Admin JWT · dataset includes 63 users across role and subscription states — search=mixed-case-and-spaces; page=1; pageSize=500; role=CHEF; status=EXPIRED] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: UsersController.GetAdminUsers; UserService.GetAdminUsersPagedAsync. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 39. ID-ADMIN-0039 — Quản trị danh sách người dùng (`/api/users/admin`) [Admin JWT · dataset includes 63 users across role and subscription states] — search=mixed-case-and-spaces; page=3; pageSize=7; role=ADMIN; status=unknown [ID-ADMIN-0039]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 39 |
| 2 | **ID/Mã kiểm thử** | ID-ADMIN-0039 |
| 3 | **Tên kiểm thử** | Quản trị danh sách người dùng (`/api/users/admin`) [Admin JWT · dataset includes 63 users across role and subscription states] — search=mixed-case-and-spaces; page=3; pageSize=7; role=ADMIN; status=unknown [ID-ADMIN-0039] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Admin user list' khi 'Search/filter/pagination combination' bằng dữ liệu 'search=mixed-case-and-spaces; page=3; pageSize=7; role=ADMIN; status=unknown'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Admin JWT; dataset includes 63 users across role and subscription states |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: GET /api/users/admin; Admin bearer token; search/page/pageSize/role/status query exactly as TestData. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Search/filter/pagination combination: Admin JWT · dataset includes 63 users across role and subscription states — search=mixed-case-and-spaces; page=3; pageSize=7; role=ADMIN; status=unknown]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: Admin JWT · dataset includes 63 users across role and subscription states] Fixture values: Admin JWT; dataset includes 63 users across role and subscription states; case input: search=mixed-case-and-spaces; page=3; pageSize=7; role=ADMIN; status=unknown; request/action: GET /api/users/admin; Admin bearer token; search/page/pageSize/role/status query exactly as TestData |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 200. Đối chiếu response với đúng user/role/filter/page hoặc tổng ledger độc lập; không trả dữ liệu profile của user khác và không thay đổi record ngoài scope. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: 200; pageIndex=max(1,page); pageSize clamped 1..50; search/role/status filters applied per service; no non-admin access [Đối chiếu cho biến thể: Search/filter/pagination combination: Admin JWT · dataset includes 63 users across role and subscription states — search=mixed-case-and-spaces; page=3; pageSize=7; role=ADMIN; status=unknown] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: UsersController.GetAdminUsers; UserService.GetAdminUsersPagedAsync. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 40. ID-ADMIN-0040 — Quản trị danh sách người dùng (`/api/users/admin`) [Admin JWT · dataset includes 63 users across role and subscription states] — search=mixed-case-and-spaces; page=1; pageSize=-20; role=unknown; status=unknown [ID-ADMIN-0040]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 40 |
| 2 | **ID/Mã kiểm thử** | ID-ADMIN-0040 |
| 3 | **Tên kiểm thử** | Quản trị danh sách người dùng (`/api/users/admin`) [Admin JWT · dataset includes 63 users across role and subscription states] — search=mixed-case-and-spaces; page=1; pageSize=-20; role=unknown; status=unknown [ID-ADMIN-0040] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Admin user list' khi 'Search/filter/pagination combination' bằng dữ liệu 'search=mixed-case-and-spaces; page=1; pageSize=-20; role=unknown; status=unknown'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Admin JWT; dataset includes 63 users across role and subscription states |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: GET /api/users/admin; Admin bearer token; search/page/pageSize/role/status query exactly as TestData. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Search/filter/pagination combination: Admin JWT · dataset includes 63 users across role and subscription states — search=mixed-case-and-spaces; page=1; pageSize=-20; role=unknown; status=unknown]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: Admin JWT · dataset includes 63 users across role and subscription states] Fixture values: Admin JWT; dataset includes 63 users across role and subscription states; case input: search=mixed-case-and-spaces; page=1; pageSize=-20; role=unknown; status=unknown; request/action: GET /api/users/admin; Admin bearer token; search/page/pageSize/role/status query exactly as TestData |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 200. Đối chiếu response với đúng user/role/filter/page hoặc tổng ledger độc lập; không trả dữ liệu profile của user khác và không thay đổi record ngoài scope. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: 200; pageIndex=max(1,page); pageSize clamped 1..50; search/role/status filters applied per service; no non-admin access [Đối chiếu cho biến thể: Search/filter/pagination combination: Admin JWT · dataset includes 63 users across role and subscription states — search=mixed-case-and-spaces; page=1; pageSize=-20; role=unknown; status=unknown] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: UsersController.GetAdminUsers; UserService.GetAdminUsersPagedAsync. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 41. ID-ADMIN-0041 — Chuyển đổi vai trò người dùng bởi Admin [Caller=A1 · targetState=member-active] — requestedRole=MEMBER [ID-ADMIN-0041]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 41 |
| 2 | **ID/Mã kiểm thử** | ID-ADMIN-0041 |
| 3 | **Tên kiểm thử** | Chuyển đổi vai trò người dùng bởi Admin [Caller=A1 · targetState=member-active] — requestedRole=MEMBER [ID-ADMIN-0041] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Admin role transition' khi 'Target state × requested role' bằng dữ liệu 'requestedRole=MEMBER'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Caller=A1; targetState=member-active |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: PUT /api/users/admin/{id}/role; Admin bearer token; search/page/pageSize/role/status query exactly as TestData. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Caller=A1 · targetState=member-active — requestedRole=MEMBER]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: Caller=A1 · targetState=member-active] Fixture values: Caller=A1; targetState=member-active; case input: requestedRole=MEMBER; request/action: PUT /api/users/admin/{id}/role; Admin bearer token; search/page/pageSize/role/status query exactly as TestData |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 200. Đối chiếu response với đúng user/role/filter/page hoặc tổng ledger độc lập; không trả dữ liệu profile của user khác và không thay đổi record ngoài scope. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: 200; target role updated to requested MEMBER/CHEF [Đối chiếu cho biến thể: Caller=A1 · targetState=member-active — requestedRole=MEMBER] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: UsersController.UpdateUserRole; UserService.UpdateUserRoleAsync. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 42. ID-ADMIN-0042 — Chuyển đổi vai trò người dùng bởi Admin [Caller=A1 · targetState=member-active] — requestedRole=CHEF [ID-ADMIN-0042]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 42 |
| 2 | **ID/Mã kiểm thử** | ID-ADMIN-0042 |
| 3 | **Tên kiểm thử** | Chuyển đổi vai trò người dùng bởi Admin [Caller=A1 · targetState=member-active] — requestedRole=CHEF [ID-ADMIN-0042] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Admin role transition' khi 'Target state × requested role' bằng dữ liệu 'requestedRole=CHEF'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Caller=A1; targetState=member-active |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: PUT /api/users/admin/{id}/role; Admin bearer token; search/page/pageSize/role/status query exactly as TestData. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Caller=A1 · targetState=member-active — requestedRole=CHEF]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: Caller=A1 · targetState=member-active] Fixture values: Caller=A1; targetState=member-active; case input: requestedRole=CHEF; request/action: PUT /api/users/admin/{id}/role; Admin bearer token; search/page/pageSize/role/status query exactly as TestData |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 200. Đối chiếu response với đúng user/role/filter/page hoặc tổng ledger độc lập; không trả dữ liệu profile của user khác và không thay đổi record ngoài scope. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: 200; target role updated to requested MEMBER/CHEF [Đối chiếu cho biến thể: Caller=A1 · targetState=member-active — requestedRole=CHEF] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: UsersController.UpdateUserRole; UserService.UpdateUserRoleAsync. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 43. ID-ADMIN-0043 — Chuyển đổi vai trò người dùng bởi Admin [Caller=A1 · targetState=member-active] — requestedRole=ADMIN [ID-ADMIN-0043]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 43 |
| 2 | **ID/Mã kiểm thử** | ID-ADMIN-0043 |
| 3 | **Tên kiểm thử** | Chuyển đổi vai trò người dùng bởi Admin [Caller=A1 · targetState=member-active] — requestedRole=ADMIN [ID-ADMIN-0043] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Admin role transition' khi 'Target state × requested role' bằng dữ liệu 'requestedRole=ADMIN'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Caller=A1; targetState=member-active |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: PUT /api/users/admin/{id}/role; Admin bearer token; search/page/pageSize/role/status query exactly as TestData. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Caller=A1 · targetState=member-active — requestedRole=ADMIN]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: Caller=A1 · targetState=member-active] Fixture values: Caller=A1; targetState=member-active; case input: requestedRole=ADMIN; request/action: PUT /api/users/admin/{id}/role; Admin bearer token; search/page/pageSize/role/status query exactly as TestData |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 400. Đối chiếu response với đúng user/role/filter/page hoặc tổng ledger độc lập; không trả dữ liệu profile của user khác và không thay đổi record ngoài scope. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: 400; role unchanged [Đối chiếu cho biến thể: Caller=A1 · targetState=member-active — requestedRole=ADMIN] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: UsersController.UpdateUserRole; UserService.UpdateUserRoleAsync. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 44. ID-ADMIN-0044 — Chuyển đổi vai trò người dùng bởi Admin [Caller=A1 · targetState=member-active] — requestedRole=GUEST [ID-ADMIN-0044]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 44 |
| 2 | **ID/Mã kiểm thử** | ID-ADMIN-0044 |
| 3 | **Tên kiểm thử** | Chuyển đổi vai trò người dùng bởi Admin [Caller=A1 · targetState=member-active] — requestedRole=GUEST [ID-ADMIN-0044] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Admin role transition' khi 'Target state × requested role' bằng dữ liệu 'requestedRole=GUEST'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Caller=A1; targetState=member-active |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: PUT /api/users/admin/{id}/role; Admin bearer token; search/page/pageSize/role/status query exactly as TestData. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Caller=A1 · targetState=member-active — requestedRole=GUEST]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: Caller=A1 · targetState=member-active] Fixture values: Caller=A1; targetState=member-active; case input: requestedRole=GUEST; request/action: PUT /api/users/admin/{id}/role; Admin bearer token; search/page/pageSize/role/status query exactly as TestData |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 400. Đối chiếu response với đúng user/role/filter/page hoặc tổng ledger độc lập; không trả dữ liệu profile của user khác và không thay đổi record ngoài scope. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: 400; role unchanged [Đối chiếu cho biến thể: Caller=A1 · targetState=member-active — requestedRole=GUEST] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: UsersController.UpdateUserRole; UserService.UpdateUserRoleAsync. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 45. ID-ADMIN-0045 — Chuyển đổi vai trò người dùng bởi Admin [Caller=A1 · targetState=member-active] — requestedRole=blank [ID-ADMIN-0045]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 45 |
| 2 | **ID/Mã kiểm thử** | ID-ADMIN-0045 |
| 3 | **Tên kiểm thử** | Chuyển đổi vai trò người dùng bởi Admin [Caller=A1 · targetState=member-active] — requestedRole=blank [ID-ADMIN-0045] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Admin role transition' khi 'Target state × requested role' bằng dữ liệu 'requestedRole=blank'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Caller=A1; targetState=member-active |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: PUT /api/users/admin/{id}/role; Admin bearer token; search/page/pageSize/role/status query exactly as TestData. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Caller=A1 · targetState=member-active — requestedRole=blank]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: Caller=A1 · targetState=member-active] Fixture values: Caller=A1; targetState=member-active; case input: requestedRole=blank; request/action: PUT /api/users/admin/{id}/role; Admin bearer token; search/page/pageSize/role/status query exactly as TestData |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 400. Đối chiếu response với đúng user/role/filter/page hoặc tổng ledger độc lập; không trả dữ liệu profile của user khác và không thay đổi record ngoài scope. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: 400; role unchanged [Đối chiếu cho biến thể: Caller=A1 · targetState=member-active — requestedRole=blank] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: UsersController.UpdateUserRole; UserService.UpdateUserRoleAsync. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 46. ID-ADMIN-0046 — Chuyển đổi vai trò người dùng bởi Admin [Caller=A1 · targetState=member-expired] — requestedRole=MEMBER [ID-ADMIN-0046]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 46 |
| 2 | **ID/Mã kiểm thử** | ID-ADMIN-0046 |
| 3 | **Tên kiểm thử** | Chuyển đổi vai trò người dùng bởi Admin [Caller=A1 · targetState=member-expired] — requestedRole=MEMBER [ID-ADMIN-0046] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Admin role transition' khi 'Target state × requested role' bằng dữ liệu 'requestedRole=MEMBER'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Caller=A1; targetState=member-expired |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: PUT /api/users/admin/{id}/role; Admin bearer token; search/page/pageSize/role/status query exactly as TestData. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Caller=A1 · targetState=member-expired — requestedRole=MEMBER]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: Caller=A1 · targetState=member-expired] Fixture values: Caller=A1; targetState=member-expired; case input: requestedRole=MEMBER; request/action: PUT /api/users/admin/{id}/role; Admin bearer token; search/page/pageSize/role/status query exactly as TestData |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 200. Đối chiếu response với đúng user/role/filter/page hoặc tổng ledger độc lập; không trả dữ liệu profile của user khác và không thay đổi record ngoài scope. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: 200; target role updated to requested MEMBER/CHEF [Đối chiếu cho biến thể: Caller=A1 · targetState=member-expired — requestedRole=MEMBER] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: UsersController.UpdateUserRole; UserService.UpdateUserRoleAsync. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 47. ID-ADMIN-0047 — Chuyển đổi vai trò người dùng bởi Admin [Caller=A1 · targetState=member-expired] — requestedRole=CHEF [ID-ADMIN-0047]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 47 |
| 2 | **ID/Mã kiểm thử** | ID-ADMIN-0047 |
| 3 | **Tên kiểm thử** | Chuyển đổi vai trò người dùng bởi Admin [Caller=A1 · targetState=member-expired] — requestedRole=CHEF [ID-ADMIN-0047] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Admin role transition' khi 'Target state × requested role' bằng dữ liệu 'requestedRole=CHEF'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Caller=A1; targetState=member-expired |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: PUT /api/users/admin/{id}/role; Admin bearer token; search/page/pageSize/role/status query exactly as TestData. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Caller=A1 · targetState=member-expired — requestedRole=CHEF]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: Caller=A1 · targetState=member-expired] Fixture values: Caller=A1; targetState=member-expired; case input: requestedRole=CHEF; request/action: PUT /api/users/admin/{id}/role; Admin bearer token; search/page/pageSize/role/status query exactly as TestData |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 200. Đối chiếu response với đúng user/role/filter/page hoặc tổng ledger độc lập; không trả dữ liệu profile của user khác và không thay đổi record ngoài scope. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: 200; target role updated to requested MEMBER/CHEF [Đối chiếu cho biến thể: Caller=A1 · targetState=member-expired — requestedRole=CHEF] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: UsersController.UpdateUserRole; UserService.UpdateUserRoleAsync. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 48. ID-ADMIN-0048 — Chuyển đổi vai trò người dùng bởi Admin [Caller=A1 · targetState=member-expired] — requestedRole=ADMIN [ID-ADMIN-0048]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 48 |
| 2 | **ID/Mã kiểm thử** | ID-ADMIN-0048 |
| 3 | **Tên kiểm thử** | Chuyển đổi vai trò người dùng bởi Admin [Caller=A1 · targetState=member-expired] — requestedRole=ADMIN [ID-ADMIN-0048] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Admin role transition' khi 'Target state × requested role' bằng dữ liệu 'requestedRole=ADMIN'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Caller=A1; targetState=member-expired |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: PUT /api/users/admin/{id}/role; Admin bearer token; search/page/pageSize/role/status query exactly as TestData. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Caller=A1 · targetState=member-expired — requestedRole=ADMIN]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: Caller=A1 · targetState=member-expired] Fixture values: Caller=A1; targetState=member-expired; case input: requestedRole=ADMIN; request/action: PUT /api/users/admin/{id}/role; Admin bearer token; search/page/pageSize/role/status query exactly as TestData |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 400. Đối chiếu response với đúng user/role/filter/page hoặc tổng ledger độc lập; không trả dữ liệu profile của user khác và không thay đổi record ngoài scope. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: 400; role unchanged [Đối chiếu cho biến thể: Caller=A1 · targetState=member-expired — requestedRole=ADMIN] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: UsersController.UpdateUserRole; UserService.UpdateUserRoleAsync. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 49. ID-ADMIN-0049 — Chuyển đổi vai trò người dùng bởi Admin [Caller=A1 · targetState=member-expired] — requestedRole=GUEST [ID-ADMIN-0049]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 49 |
| 2 | **ID/Mã kiểm thử** | ID-ADMIN-0049 |
| 3 | **Tên kiểm thử** | Chuyển đổi vai trò người dùng bởi Admin [Caller=A1 · targetState=member-expired] — requestedRole=GUEST [ID-ADMIN-0049] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Admin role transition' khi 'Target state × requested role' bằng dữ liệu 'requestedRole=GUEST'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Caller=A1; targetState=member-expired |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: PUT /api/users/admin/{id}/role; Admin bearer token; search/page/pageSize/role/status query exactly as TestData. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Caller=A1 · targetState=member-expired — requestedRole=GUEST]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: Caller=A1 · targetState=member-expired] Fixture values: Caller=A1; targetState=member-expired; case input: requestedRole=GUEST; request/action: PUT /api/users/admin/{id}/role; Admin bearer token; search/page/pageSize/role/status query exactly as TestData |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 400. Đối chiếu response với đúng user/role/filter/page hoặc tổng ledger độc lập; không trả dữ liệu profile của user khác và không thay đổi record ngoài scope. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: 400; role unchanged [Đối chiếu cho biến thể: Caller=A1 · targetState=member-expired — requestedRole=GUEST] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: UsersController.UpdateUserRole; UserService.UpdateUserRoleAsync. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 50. ID-ADMIN-0050 — Chuyển đổi vai trò người dùng bởi Admin [Caller=A1 · targetState=member-expired] — requestedRole=blank [ID-ADMIN-0050]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 50 |
| 2 | **ID/Mã kiểm thử** | ID-ADMIN-0050 |
| 3 | **Tên kiểm thử** | Chuyển đổi vai trò người dùng bởi Admin [Caller=A1 · targetState=member-expired] — requestedRole=blank [ID-ADMIN-0050] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Admin role transition' khi 'Target state × requested role' bằng dữ liệu 'requestedRole=blank'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Caller=A1; targetState=member-expired |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: PUT /api/users/admin/{id}/role; Admin bearer token; search/page/pageSize/role/status query exactly as TestData. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Caller=A1 · targetState=member-expired — requestedRole=blank]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: Caller=A1 · targetState=member-expired] Fixture values: Caller=A1; targetState=member-expired; case input: requestedRole=blank; request/action: PUT /api/users/admin/{id}/role; Admin bearer token; search/page/pageSize/role/status query exactly as TestData |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 400. Đối chiếu response với đúng user/role/filter/page hoặc tổng ledger độc lập; không trả dữ liệu profile của user khác và không thay đổi record ngoài scope. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: 400; role unchanged [Đối chiếu cho biến thể: Caller=A1 · targetState=member-expired — requestedRole=blank] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: UsersController.UpdateUserRole; UserService.UpdateUserRoleAsync. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 51. ID-ADMIN-0051 — Chuyển đổi vai trò người dùng bởi Admin [Caller=A1 · targetState=chef] — requestedRole=MEMBER [ID-ADMIN-0051]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 51 |
| 2 | **ID/Mã kiểm thử** | ID-ADMIN-0051 |
| 3 | **Tên kiểm thử** | Chuyển đổi vai trò người dùng bởi Admin [Caller=A1 · targetState=chef] — requestedRole=MEMBER [ID-ADMIN-0051] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Admin role transition' khi 'Target state × requested role' bằng dữ liệu 'requestedRole=MEMBER'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Caller=A1; targetState=chef |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: PUT /api/users/admin/{id}/role; Admin bearer token; search/page/pageSize/role/status query exactly as TestData. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Caller=A1 · targetState=chef — requestedRole=MEMBER]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: Caller=A1 · targetState=chef] Fixture values: Caller=A1; targetState=chef; case input: requestedRole=MEMBER; request/action: PUT /api/users/admin/{id}/role; Admin bearer token; search/page/pageSize/role/status query exactly as TestData |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 200. Đối chiếu response với đúng user/role/filter/page hoặc tổng ledger độc lập; không trả dữ liệu profile của user khác và không thay đổi record ngoài scope. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: 200; target role updated to requested MEMBER/CHEF [Đối chiếu cho biến thể: Caller=A1 · targetState=chef — requestedRole=MEMBER] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: UsersController.UpdateUserRole; UserService.UpdateUserRoleAsync. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 52. ID-ADMIN-0052 — Chuyển đổi vai trò người dùng bởi Admin [Caller=A1 · targetState=chef] — requestedRole=CHEF [ID-ADMIN-0052]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 52 |
| 2 | **ID/Mã kiểm thử** | ID-ADMIN-0052 |
| 3 | **Tên kiểm thử** | Chuyển đổi vai trò người dùng bởi Admin [Caller=A1 · targetState=chef] — requestedRole=CHEF [ID-ADMIN-0052] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Admin role transition' khi 'Target state × requested role' bằng dữ liệu 'requestedRole=CHEF'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Caller=A1; targetState=chef |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: PUT /api/users/admin/{id}/role; Admin bearer token; search/page/pageSize/role/status query exactly as TestData. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Caller=A1 · targetState=chef — requestedRole=CHEF]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: Caller=A1 · targetState=chef] Fixture values: Caller=A1; targetState=chef; case input: requestedRole=CHEF; request/action: PUT /api/users/admin/{id}/role; Admin bearer token; search/page/pageSize/role/status query exactly as TestData |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 200. Đối chiếu response với đúng user/role/filter/page hoặc tổng ledger độc lập; không trả dữ liệu profile của user khác và không thay đổi record ngoài scope. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: 200; target role updated to requested MEMBER/CHEF [Đối chiếu cho biến thể: Caller=A1 · targetState=chef — requestedRole=CHEF] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: UsersController.UpdateUserRole; UserService.UpdateUserRoleAsync. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 53. ID-ADMIN-0053 — Chuyển đổi vai trò người dùng bởi Admin [Caller=A1 · targetState=chef] — requestedRole=ADMIN [ID-ADMIN-0053]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 53 |
| 2 | **ID/Mã kiểm thử** | ID-ADMIN-0053 |
| 3 | **Tên kiểm thử** | Chuyển đổi vai trò người dùng bởi Admin [Caller=A1 · targetState=chef] — requestedRole=ADMIN [ID-ADMIN-0053] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Admin role transition' khi 'Target state × requested role' bằng dữ liệu 'requestedRole=ADMIN'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Caller=A1; targetState=chef |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: PUT /api/users/admin/{id}/role; Admin bearer token; search/page/pageSize/role/status query exactly as TestData. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Caller=A1 · targetState=chef — requestedRole=ADMIN]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: Caller=A1 · targetState=chef] Fixture values: Caller=A1; targetState=chef; case input: requestedRole=ADMIN; request/action: PUT /api/users/admin/{id}/role; Admin bearer token; search/page/pageSize/role/status query exactly as TestData |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 400. Đối chiếu response với đúng user/role/filter/page hoặc tổng ledger độc lập; không trả dữ liệu profile của user khác và không thay đổi record ngoài scope. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: 400; role unchanged [Đối chiếu cho biến thể: Caller=A1 · targetState=chef — requestedRole=ADMIN] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: UsersController.UpdateUserRole; UserService.UpdateUserRoleAsync. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 54. ID-ADMIN-0054 — Chuyển đổi vai trò người dùng bởi Admin [Caller=A1 · targetState=chef] — requestedRole=GUEST [ID-ADMIN-0054]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 54 |
| 2 | **ID/Mã kiểm thử** | ID-ADMIN-0054 |
| 3 | **Tên kiểm thử** | Chuyển đổi vai trò người dùng bởi Admin [Caller=A1 · targetState=chef] — requestedRole=GUEST [ID-ADMIN-0054] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Admin role transition' khi 'Target state × requested role' bằng dữ liệu 'requestedRole=GUEST'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Caller=A1; targetState=chef |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: PUT /api/users/admin/{id}/role; Admin bearer token; search/page/pageSize/role/status query exactly as TestData. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Caller=A1 · targetState=chef — requestedRole=GUEST]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: Caller=A1 · targetState=chef] Fixture values: Caller=A1; targetState=chef; case input: requestedRole=GUEST; request/action: PUT /api/users/admin/{id}/role; Admin bearer token; search/page/pageSize/role/status query exactly as TestData |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 400. Đối chiếu response với đúng user/role/filter/page hoặc tổng ledger độc lập; không trả dữ liệu profile của user khác và không thay đổi record ngoài scope. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: 400; role unchanged [Đối chiếu cho biến thể: Caller=A1 · targetState=chef — requestedRole=GUEST] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: UsersController.UpdateUserRole; UserService.UpdateUserRoleAsync. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 55. ID-ADMIN-0055 — Chuyển đổi vai trò người dùng bởi Admin [Caller=A1 · targetState=chef] — requestedRole=blank [ID-ADMIN-0055]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 55 |
| 2 | **ID/Mã kiểm thử** | ID-ADMIN-0055 |
| 3 | **Tên kiểm thử** | Chuyển đổi vai trò người dùng bởi Admin [Caller=A1 · targetState=chef] — requestedRole=blank [ID-ADMIN-0055] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Admin role transition' khi 'Target state × requested role' bằng dữ liệu 'requestedRole=blank'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Caller=A1; targetState=chef |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: PUT /api/users/admin/{id}/role; Admin bearer token; search/page/pageSize/role/status query exactly as TestData. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Caller=A1 · targetState=chef — requestedRole=blank]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: Caller=A1 · targetState=chef] Fixture values: Caller=A1; targetState=chef; case input: requestedRole=blank; request/action: PUT /api/users/admin/{id}/role; Admin bearer token; search/page/pageSize/role/status query exactly as TestData |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 400. Đối chiếu response với đúng user/role/filter/page hoặc tổng ledger độc lập; không trả dữ liệu profile của user khác và không thay đổi record ngoài scope. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: 400; role unchanged [Đối chiếu cho biến thể: Caller=A1 · targetState=chef — requestedRole=blank] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: UsersController.UpdateUserRole; UserService.UpdateUserRoleAsync. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 56. ID-ADMIN-0056 — Chuyển đổi vai trò người dùng bởi Admin [Caller=A1 · targetState=admin-other] — requestedRole=MEMBER [ID-ADMIN-0056]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 56 |
| 2 | **ID/Mã kiểm thử** | ID-ADMIN-0056 |
| 3 | **Tên kiểm thử** | Chuyển đổi vai trò người dùng bởi Admin [Caller=A1 · targetState=admin-other] — requestedRole=MEMBER [ID-ADMIN-0056] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Admin role transition' khi 'Target state × requested role' bằng dữ liệu 'requestedRole=MEMBER'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Caller=A1; targetState=admin-other |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: PUT /api/users/admin/{id}/role; Admin bearer token; search/page/pageSize/role/status query exactly as TestData. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Caller=A1 · targetState=admin-other — requestedRole=MEMBER]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: Caller=A1 · targetState=admin-other] Fixture values: Caller=A1; targetState=admin-other; case input: requestedRole=MEMBER; request/action: PUT /api/users/admin/{id}/role; Admin bearer token; search/page/pageSize/role/status query exactly as TestData |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 403. Đối chiếu response với đúng user/role/filter/page hoặc tổng ledger độc lập; không trả dữ liệu profile của user khác và không thay đổi record ngoài scope. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: 403; admin role remains protected [Đối chiếu cho biến thể: Caller=A1 · targetState=admin-other — requestedRole=MEMBER] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: UsersController.UpdateUserRole; UserService.UpdateUserRoleAsync. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 57. ID-ADMIN-0057 — Chuyển đổi vai trò người dùng bởi Admin [Caller=A1 · targetState=admin-other] — requestedRole=CHEF [ID-ADMIN-0057]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 57 |
| 2 | **ID/Mã kiểm thử** | ID-ADMIN-0057 |
| 3 | **Tên kiểm thử** | Chuyển đổi vai trò người dùng bởi Admin [Caller=A1 · targetState=admin-other] — requestedRole=CHEF [ID-ADMIN-0057] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Admin role transition' khi 'Target state × requested role' bằng dữ liệu 'requestedRole=CHEF'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Caller=A1; targetState=admin-other |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: PUT /api/users/admin/{id}/role; Admin bearer token; search/page/pageSize/role/status query exactly as TestData. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Caller=A1 · targetState=admin-other — requestedRole=CHEF]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: Caller=A1 · targetState=admin-other] Fixture values: Caller=A1; targetState=admin-other; case input: requestedRole=CHEF; request/action: PUT /api/users/admin/{id}/role; Admin bearer token; search/page/pageSize/role/status query exactly as TestData |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 403. Đối chiếu response với đúng user/role/filter/page hoặc tổng ledger độc lập; không trả dữ liệu profile của user khác và không thay đổi record ngoài scope. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: 403; admin role remains protected [Đối chiếu cho biến thể: Caller=A1 · targetState=admin-other — requestedRole=CHEF] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: UsersController.UpdateUserRole; UserService.UpdateUserRoleAsync. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 58. ID-ADMIN-0058 — Chuyển đổi vai trò người dùng bởi Admin [Caller=A1 · targetState=admin-other] — requestedRole=ADMIN [ID-ADMIN-0058]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 58 |
| 2 | **ID/Mã kiểm thử** | ID-ADMIN-0058 |
| 3 | **Tên kiểm thử** | Chuyển đổi vai trò người dùng bởi Admin [Caller=A1 · targetState=admin-other] — requestedRole=ADMIN [ID-ADMIN-0058] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Admin role transition' khi 'Target state × requested role' bằng dữ liệu 'requestedRole=ADMIN'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Caller=A1; targetState=admin-other |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: PUT /api/users/admin/{id}/role; Admin bearer token; search/page/pageSize/role/status query exactly as TestData. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Caller=A1 · targetState=admin-other — requestedRole=ADMIN]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: Caller=A1 · targetState=admin-other] Fixture values: Caller=A1; targetState=admin-other; case input: requestedRole=ADMIN; request/action: PUT /api/users/admin/{id}/role; Admin bearer token; search/page/pageSize/role/status query exactly as TestData |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 400. Đối chiếu response với đúng user/role/filter/page hoặc tổng ledger độc lập; không trả dữ liệu profile của user khác và không thay đổi record ngoài scope. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: 400; role unchanged [Đối chiếu cho biến thể: Caller=A1 · targetState=admin-other — requestedRole=ADMIN] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: UsersController.UpdateUserRole; UserService.UpdateUserRoleAsync. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 59. ID-ADMIN-0059 — Chuyển đổi vai trò người dùng bởi Admin [Caller=A1 · targetState=admin-other] — requestedRole=GUEST [ID-ADMIN-0059]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 59 |
| 2 | **ID/Mã kiểm thử** | ID-ADMIN-0059 |
| 3 | **Tên kiểm thử** | Chuyển đổi vai trò người dùng bởi Admin [Caller=A1 · targetState=admin-other] — requestedRole=GUEST [ID-ADMIN-0059] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Admin role transition' khi 'Target state × requested role' bằng dữ liệu 'requestedRole=GUEST'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Caller=A1; targetState=admin-other |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: PUT /api/users/admin/{id}/role; Admin bearer token; search/page/pageSize/role/status query exactly as TestData. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Caller=A1 · targetState=admin-other — requestedRole=GUEST]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: Caller=A1 · targetState=admin-other] Fixture values: Caller=A1; targetState=admin-other; case input: requestedRole=GUEST; request/action: PUT /api/users/admin/{id}/role; Admin bearer token; search/page/pageSize/role/status query exactly as TestData |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 400. Đối chiếu response với đúng user/role/filter/page hoặc tổng ledger độc lập; không trả dữ liệu profile của user khác và không thay đổi record ngoài scope. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: 400; role unchanged [Đối chiếu cho biến thể: Caller=A1 · targetState=admin-other — requestedRole=GUEST] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: UsersController.UpdateUserRole; UserService.UpdateUserRoleAsync. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 60. ID-ADMIN-0060 — Chuyển đổi vai trò người dùng bởi Admin [Caller=A1 · targetState=admin-other] — requestedRole=blank [ID-ADMIN-0060]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 60 |
| 2 | **ID/Mã kiểm thử** | ID-ADMIN-0060 |
| 3 | **Tên kiểm thử** | Chuyển đổi vai trò người dùng bởi Admin [Caller=A1 · targetState=admin-other] — requestedRole=blank [ID-ADMIN-0060] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Admin role transition' khi 'Target state × requested role' bằng dữ liệu 'requestedRole=blank'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Caller=A1; targetState=admin-other |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: PUT /api/users/admin/{id}/role; Admin bearer token; search/page/pageSize/role/status query exactly as TestData. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Caller=A1 · targetState=admin-other — requestedRole=blank]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: Caller=A1 · targetState=admin-other] Fixture values: Caller=A1; targetState=admin-other; case input: requestedRole=blank; request/action: PUT /api/users/admin/{id}/role; Admin bearer token; search/page/pageSize/role/status query exactly as TestData |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 400. Đối chiếu response với đúng user/role/filter/page hoặc tổng ledger độc lập; không trả dữ liệu profile của user khác và không thay đổi record ngoài scope. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: 400; role unchanged [Đối chiếu cho biến thể: Caller=A1 · targetState=admin-other — requestedRole=blank] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: UsersController.UpdateUserRole; UserService.UpdateUserRoleAsync. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 61. ID-ADMIN-0061 — Chuyển đổi vai trò người dùng bởi Admin [Caller=A1 · targetState=self-admin] — requestedRole=MEMBER [ID-ADMIN-0061]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 61 |
| 2 | **ID/Mã kiểm thử** | ID-ADMIN-0061 |
| 3 | **Tên kiểm thử** | Chuyển đổi vai trò người dùng bởi Admin [Caller=A1 · targetState=self-admin] — requestedRole=MEMBER [ID-ADMIN-0061] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Admin role transition' khi 'Target state × requested role' bằng dữ liệu 'requestedRole=MEMBER'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Caller=A1; targetState=self-admin |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: PUT /api/users/admin/{id}/role; Admin bearer token; search/page/pageSize/role/status query exactly as TestData. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Caller=A1 · targetState=self-admin — requestedRole=MEMBER]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: Caller=A1 · targetState=self-admin] Fixture values: Caller=A1; targetState=self-admin; case input: requestedRole=MEMBER; request/action: PUT /api/users/admin/{id}/role; Admin bearer token; search/page/pageSize/role/status query exactly as TestData |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 403. Đối chiếu response với đúng user/role/filter/page hoặc tổng ledger độc lập; không trả dữ liệu profile của user khác và không thay đổi record ngoài scope. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: 403; admin role remains protected [Đối chiếu cho biến thể: Caller=A1 · targetState=self-admin — requestedRole=MEMBER] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: UsersController.UpdateUserRole; UserService.UpdateUserRoleAsync. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 62. ID-ADMIN-0062 — Chuyển đổi vai trò người dùng bởi Admin [Caller=A1 · targetState=self-admin] — requestedRole=CHEF [ID-ADMIN-0062]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 62 |
| 2 | **ID/Mã kiểm thử** | ID-ADMIN-0062 |
| 3 | **Tên kiểm thử** | Chuyển đổi vai trò người dùng bởi Admin [Caller=A1 · targetState=self-admin] — requestedRole=CHEF [ID-ADMIN-0062] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Admin role transition' khi 'Target state × requested role' bằng dữ liệu 'requestedRole=CHEF'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Caller=A1; targetState=self-admin |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: PUT /api/users/admin/{id}/role; Admin bearer token; search/page/pageSize/role/status query exactly as TestData. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Caller=A1 · targetState=self-admin — requestedRole=CHEF]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: Caller=A1 · targetState=self-admin] Fixture values: Caller=A1; targetState=self-admin; case input: requestedRole=CHEF; request/action: PUT /api/users/admin/{id}/role; Admin bearer token; search/page/pageSize/role/status query exactly as TestData |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 403. Đối chiếu response với đúng user/role/filter/page hoặc tổng ledger độc lập; không trả dữ liệu profile của user khác và không thay đổi record ngoài scope. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: 403; admin role remains protected [Đối chiếu cho biến thể: Caller=A1 · targetState=self-admin — requestedRole=CHEF] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: UsersController.UpdateUserRole; UserService.UpdateUserRoleAsync. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 63. ID-ADMIN-0063 — Chuyển đổi vai trò người dùng bởi Admin [Caller=A1 · targetState=self-admin] — requestedRole=ADMIN [ID-ADMIN-0063]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 63 |
| 2 | **ID/Mã kiểm thử** | ID-ADMIN-0063 |
| 3 | **Tên kiểm thử** | Chuyển đổi vai trò người dùng bởi Admin [Caller=A1 · targetState=self-admin] — requestedRole=ADMIN [ID-ADMIN-0063] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Admin role transition' khi 'Target state × requested role' bằng dữ liệu 'requestedRole=ADMIN'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Caller=A1; targetState=self-admin |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: PUT /api/users/admin/{id}/role; Admin bearer token; search/page/pageSize/role/status query exactly as TestData. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Caller=A1 · targetState=self-admin — requestedRole=ADMIN]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: Caller=A1 · targetState=self-admin] Fixture values: Caller=A1; targetState=self-admin; case input: requestedRole=ADMIN; request/action: PUT /api/users/admin/{id}/role; Admin bearer token; search/page/pageSize/role/status query exactly as TestData |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 400. Đối chiếu response với đúng user/role/filter/page hoặc tổng ledger độc lập; không trả dữ liệu profile của user khác và không thay đổi record ngoài scope. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: 400; role unchanged [Đối chiếu cho biến thể: Caller=A1 · targetState=self-admin — requestedRole=ADMIN] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: UsersController.UpdateUserRole; UserService.UpdateUserRoleAsync. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 64. ID-ADMIN-0064 — Chuyển đổi vai trò người dùng bởi Admin [Caller=A1 · targetState=self-admin] — requestedRole=GUEST [ID-ADMIN-0064]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 64 |
| 2 | **ID/Mã kiểm thử** | ID-ADMIN-0064 |
| 3 | **Tên kiểm thử** | Chuyển đổi vai trò người dùng bởi Admin [Caller=A1 · targetState=self-admin] — requestedRole=GUEST [ID-ADMIN-0064] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Admin role transition' khi 'Target state × requested role' bằng dữ liệu 'requestedRole=GUEST'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Caller=A1; targetState=self-admin |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: PUT /api/users/admin/{id}/role; Admin bearer token; search/page/pageSize/role/status query exactly as TestData. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Caller=A1 · targetState=self-admin — requestedRole=GUEST]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: Caller=A1 · targetState=self-admin] Fixture values: Caller=A1; targetState=self-admin; case input: requestedRole=GUEST; request/action: PUT /api/users/admin/{id}/role; Admin bearer token; search/page/pageSize/role/status query exactly as TestData |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 400. Đối chiếu response với đúng user/role/filter/page hoặc tổng ledger độc lập; không trả dữ liệu profile của user khác và không thay đổi record ngoài scope. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: 400; role unchanged [Đối chiếu cho biến thể: Caller=A1 · targetState=self-admin — requestedRole=GUEST] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: UsersController.UpdateUserRole; UserService.UpdateUserRoleAsync. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 65. ID-ADMIN-0065 — Chuyển đổi vai trò người dùng bởi Admin [Caller=A1 · targetState=self-admin] — requestedRole=blank [ID-ADMIN-0065]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 65 |
| 2 | **ID/Mã kiểm thử** | ID-ADMIN-0065 |
| 3 | **Tên kiểm thử** | Chuyển đổi vai trò người dùng bởi Admin [Caller=A1 · targetState=self-admin] — requestedRole=blank [ID-ADMIN-0065] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Admin role transition' khi 'Target state × requested role' bằng dữ liệu 'requestedRole=blank'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Caller=A1; targetState=self-admin |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: PUT /api/users/admin/{id}/role; Admin bearer token; search/page/pageSize/role/status query exactly as TestData. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Caller=A1 · targetState=self-admin — requestedRole=blank]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: Caller=A1 · targetState=self-admin] Fixture values: Caller=A1; targetState=self-admin; case input: requestedRole=blank; request/action: PUT /api/users/admin/{id}/role; Admin bearer token; search/page/pageSize/role/status query exactly as TestData |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 400. Đối chiếu response với đúng user/role/filter/page hoặc tổng ledger độc lập; không trả dữ liệu profile của user khác và không thay đổi record ngoài scope. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: 400; role unchanged [Đối chiếu cho biến thể: Caller=A1 · targetState=self-admin — requestedRole=blank] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: UsersController.UpdateUserRole; UserService.UpdateUserRoleAsync. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 66. ID-ADMIN-0066 — Chuyển đổi vai trò người dùng bởi Admin [Caller=A1 · targetState=missing-user] — requestedRole=MEMBER [ID-ADMIN-0066]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 66 |
| 2 | **ID/Mã kiểm thử** | ID-ADMIN-0066 |
| 3 | **Tên kiểm thử** | Chuyển đổi vai trò người dùng bởi Admin [Caller=A1 · targetState=missing-user] — requestedRole=MEMBER [ID-ADMIN-0066] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Admin role transition' khi 'Target state × requested role' bằng dữ liệu 'requestedRole=MEMBER'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Caller=A1; targetState=missing-user |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: PUT /api/users/admin/{id}/role; Admin bearer token; search/page/pageSize/role/status query exactly as TestData. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Caller=A1 · targetState=missing-user — requestedRole=MEMBER]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: Caller=A1 · targetState=missing-user] Fixture values: Caller=A1; targetState=missing-user; case input: requestedRole=MEMBER; request/action: PUT /api/users/admin/{id}/role; Admin bearer token; search/page/pageSize/role/status query exactly as TestData |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 404. Đối chiếu response với đúng user/role/filter/page hoặc tổng ledger độc lập; không trả dữ liệu profile của user khác và không thay đổi record ngoài scope. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: 404 [Đối chiếu cho biến thể: Caller=A1 · targetState=missing-user — requestedRole=MEMBER] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: UsersController.UpdateUserRole; UserService.UpdateUserRoleAsync. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 67. ID-ADMIN-0067 — Chuyển đổi vai trò người dùng bởi Admin [Caller=A1 · targetState=missing-user] — requestedRole=CHEF [ID-ADMIN-0067]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 67 |
| 2 | **ID/Mã kiểm thử** | ID-ADMIN-0067 |
| 3 | **Tên kiểm thử** | Chuyển đổi vai trò người dùng bởi Admin [Caller=A1 · targetState=missing-user] — requestedRole=CHEF [ID-ADMIN-0067] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Admin role transition' khi 'Target state × requested role' bằng dữ liệu 'requestedRole=CHEF'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Caller=A1; targetState=missing-user |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: PUT /api/users/admin/{id}/role; Admin bearer token; search/page/pageSize/role/status query exactly as TestData. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Caller=A1 · targetState=missing-user — requestedRole=CHEF]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: Caller=A1 · targetState=missing-user] Fixture values: Caller=A1; targetState=missing-user; case input: requestedRole=CHEF; request/action: PUT /api/users/admin/{id}/role; Admin bearer token; search/page/pageSize/role/status query exactly as TestData |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 404. Đối chiếu response với đúng user/role/filter/page hoặc tổng ledger độc lập; không trả dữ liệu profile của user khác và không thay đổi record ngoài scope. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: 404 [Đối chiếu cho biến thể: Caller=A1 · targetState=missing-user — requestedRole=CHEF] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: UsersController.UpdateUserRole; UserService.UpdateUserRoleAsync. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 68. ID-ADMIN-0068 — Chuyển đổi vai trò người dùng bởi Admin [Caller=A1 · targetState=missing-user] — requestedRole=ADMIN [ID-ADMIN-0068]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 68 |
| 2 | **ID/Mã kiểm thử** | ID-ADMIN-0068 |
| 3 | **Tên kiểm thử** | Chuyển đổi vai trò người dùng bởi Admin [Caller=A1 · targetState=missing-user] — requestedRole=ADMIN [ID-ADMIN-0068] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Admin role transition' khi 'Target state × requested role' bằng dữ liệu 'requestedRole=ADMIN'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Caller=A1; targetState=missing-user |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: PUT /api/users/admin/{id}/role; Admin bearer token; search/page/pageSize/role/status query exactly as TestData. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Caller=A1 · targetState=missing-user — requestedRole=ADMIN]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: Caller=A1 · targetState=missing-user] Fixture values: Caller=A1; targetState=missing-user; case input: requestedRole=ADMIN; request/action: PUT /api/users/admin/{id}/role; Admin bearer token; search/page/pageSize/role/status query exactly as TestData |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 400. Đối chiếu response với đúng user/role/filter/page hoặc tổng ledger độc lập; không trả dữ liệu profile của user khác và không thay đổi record ngoài scope. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: 400; role unchanged [Đối chiếu cho biến thể: Caller=A1 · targetState=missing-user — requestedRole=ADMIN] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: UsersController.UpdateUserRole; UserService.UpdateUserRoleAsync. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 69. ID-ADMIN-0069 — Chuyển đổi vai trò người dùng bởi Admin [Caller=A1 · targetState=missing-user] — requestedRole=GUEST [ID-ADMIN-0069]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 69 |
| 2 | **ID/Mã kiểm thử** | ID-ADMIN-0069 |
| 3 | **Tên kiểm thử** | Chuyển đổi vai trò người dùng bởi Admin [Caller=A1 · targetState=missing-user] — requestedRole=GUEST [ID-ADMIN-0069] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Admin role transition' khi 'Target state × requested role' bằng dữ liệu 'requestedRole=GUEST'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Caller=A1; targetState=missing-user |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: PUT /api/users/admin/{id}/role; Admin bearer token; search/page/pageSize/role/status query exactly as TestData. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Caller=A1 · targetState=missing-user — requestedRole=GUEST]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: Caller=A1 · targetState=missing-user] Fixture values: Caller=A1; targetState=missing-user; case input: requestedRole=GUEST; request/action: PUT /api/users/admin/{id}/role; Admin bearer token; search/page/pageSize/role/status query exactly as TestData |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 400. Đối chiếu response với đúng user/role/filter/page hoặc tổng ledger độc lập; không trả dữ liệu profile của user khác và không thay đổi record ngoài scope. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: 400; role unchanged [Đối chiếu cho biến thể: Caller=A1 · targetState=missing-user — requestedRole=GUEST] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: UsersController.UpdateUserRole; UserService.UpdateUserRoleAsync. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 70. ID-ADMIN-0070 — Chuyển đổi vai trò người dùng bởi Admin [Caller=A1 · targetState=missing-user] — requestedRole=blank [ID-ADMIN-0070]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 70 |
| 2 | **ID/Mã kiểm thử** | ID-ADMIN-0070 |
| 3 | **Tên kiểm thử** | Chuyển đổi vai trò người dùng bởi Admin [Caller=A1 · targetState=missing-user] — requestedRole=blank [ID-ADMIN-0070] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Admin role transition' khi 'Target state × requested role' bằng dữ liệu 'requestedRole=blank'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Caller=A1; targetState=missing-user |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: PUT /api/users/admin/{id}/role; Admin bearer token; search/page/pageSize/role/status query exactly as TestData. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Caller=A1 · targetState=missing-user — requestedRole=blank]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: Caller=A1 · targetState=missing-user] Fixture values: Caller=A1; targetState=missing-user; case input: requestedRole=blank; request/action: PUT /api/users/admin/{id}/role; Admin bearer token; search/page/pageSize/role/status query exactly as TestData |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 400. Đối chiếu response với đúng user/role/filter/page hoặc tổng ledger độc lập; không trả dữ liệu profile của user khác và không thay đổi record ngoài scope. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: 400; role unchanged [Đối chiếu cho biến thể: Caller=A1 · targetState=missing-user — requestedRole=blank] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: UsersController.UpdateUserRole; UserService.UpdateUserRoleAsync. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 71. ID-ADMIN-0071 — Chuyển đổi vai trò người dùng bởi Admin [Caller=A1 · targetState=member-with-content] — requestedRole=MEMBER [ID-ADMIN-0071]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 71 |
| 2 | **ID/Mã kiểm thử** | ID-ADMIN-0071 |
| 3 | **Tên kiểm thử** | Chuyển đổi vai trò người dùng bởi Admin [Caller=A1 · targetState=member-with-content] — requestedRole=MEMBER [ID-ADMIN-0071] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Admin role transition' khi 'Target state × requested role' bằng dữ liệu 'requestedRole=MEMBER'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Caller=A1; targetState=member-with-content |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: PUT /api/users/admin/{id}/role; Admin bearer token; search/page/pageSize/role/status query exactly as TestData. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Caller=A1 · targetState=member-with-content — requestedRole=MEMBER]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: Caller=A1 · targetState=member-with-content] Fixture values: Caller=A1; targetState=member-with-content; case input: requestedRole=MEMBER; request/action: PUT /api/users/admin/{id}/role; Admin bearer token; search/page/pageSize/role/status query exactly as TestData |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 200. Đối chiếu response với đúng user/role/filter/page hoặc tổng ledger độc lập; không trả dữ liệu profile của user khác và không thay đổi record ngoài scope. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: 200; target role updated to requested MEMBER/CHEF [Đối chiếu cho biến thể: Caller=A1 · targetState=member-with-content — requestedRole=MEMBER] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: UsersController.UpdateUserRole; UserService.UpdateUserRoleAsync. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 72. ID-ADMIN-0072 — Chuyển đổi vai trò người dùng bởi Admin [Caller=A1 · targetState=member-with-content] — requestedRole=CHEF [ID-ADMIN-0072]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 72 |
| 2 | **ID/Mã kiểm thử** | ID-ADMIN-0072 |
| 3 | **Tên kiểm thử** | Chuyển đổi vai trò người dùng bởi Admin [Caller=A1 · targetState=member-with-content] — requestedRole=CHEF [ID-ADMIN-0072] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Admin role transition' khi 'Target state × requested role' bằng dữ liệu 'requestedRole=CHEF'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Caller=A1; targetState=member-with-content |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: PUT /api/users/admin/{id}/role; Admin bearer token; search/page/pageSize/role/status query exactly as TestData. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Caller=A1 · targetState=member-with-content — requestedRole=CHEF]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: Caller=A1 · targetState=member-with-content] Fixture values: Caller=A1; targetState=member-with-content; case input: requestedRole=CHEF; request/action: PUT /api/users/admin/{id}/role; Admin bearer token; search/page/pageSize/role/status query exactly as TestData |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 200. Đối chiếu response với đúng user/role/filter/page hoặc tổng ledger độc lập; không trả dữ liệu profile của user khác và không thay đổi record ngoài scope. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: 200; target role updated to requested MEMBER/CHEF [Đối chiếu cho biến thể: Caller=A1 · targetState=member-with-content — requestedRole=CHEF] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: UsersController.UpdateUserRole; UserService.UpdateUserRoleAsync. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 73. ID-ADMIN-0073 — Chuyển đổi vai trò người dùng bởi Admin [Caller=A1 · targetState=member-with-content] — requestedRole=ADMIN [ID-ADMIN-0073]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 73 |
| 2 | **ID/Mã kiểm thử** | ID-ADMIN-0073 |
| 3 | **Tên kiểm thử** | Chuyển đổi vai trò người dùng bởi Admin [Caller=A1 · targetState=member-with-content] — requestedRole=ADMIN [ID-ADMIN-0073] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Admin role transition' khi 'Target state × requested role' bằng dữ liệu 'requestedRole=ADMIN'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Caller=A1; targetState=member-with-content |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: PUT /api/users/admin/{id}/role; Admin bearer token; search/page/pageSize/role/status query exactly as TestData. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Caller=A1 · targetState=member-with-content — requestedRole=ADMIN]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: Caller=A1 · targetState=member-with-content] Fixture values: Caller=A1; targetState=member-with-content; case input: requestedRole=ADMIN; request/action: PUT /api/users/admin/{id}/role; Admin bearer token; search/page/pageSize/role/status query exactly as TestData |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 400. Đối chiếu response với đúng user/role/filter/page hoặc tổng ledger độc lập; không trả dữ liệu profile của user khác và không thay đổi record ngoài scope. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: 400; role unchanged [Đối chiếu cho biến thể: Caller=A1 · targetState=member-with-content — requestedRole=ADMIN] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: UsersController.UpdateUserRole; UserService.UpdateUserRoleAsync. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 74. ID-ADMIN-0074 — Chuyển đổi vai trò người dùng bởi Admin [Caller=A1 · targetState=member-with-content] — requestedRole=GUEST [ID-ADMIN-0074]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 74 |
| 2 | **ID/Mã kiểm thử** | ID-ADMIN-0074 |
| 3 | **Tên kiểm thử** | Chuyển đổi vai trò người dùng bởi Admin [Caller=A1 · targetState=member-with-content] — requestedRole=GUEST [ID-ADMIN-0074] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Admin role transition' khi 'Target state × requested role' bằng dữ liệu 'requestedRole=GUEST'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Caller=A1; targetState=member-with-content |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: PUT /api/users/admin/{id}/role; Admin bearer token; search/page/pageSize/role/status query exactly as TestData. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Caller=A1 · targetState=member-with-content — requestedRole=GUEST]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: Caller=A1 · targetState=member-with-content] Fixture values: Caller=A1; targetState=member-with-content; case input: requestedRole=GUEST; request/action: PUT /api/users/admin/{id}/role; Admin bearer token; search/page/pageSize/role/status query exactly as TestData |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 400. Đối chiếu response với đúng user/role/filter/page hoặc tổng ledger độc lập; không trả dữ liệu profile của user khác và không thay đổi record ngoài scope. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: 400; role unchanged [Đối chiếu cho biến thể: Caller=A1 · targetState=member-with-content — requestedRole=GUEST] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: UsersController.UpdateUserRole; UserService.UpdateUserRoleAsync. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 75. ID-ADMIN-0075 — Chuyển đổi vai trò người dùng bởi Admin [Caller=A1 · targetState=member-with-content] — requestedRole=blank [ID-ADMIN-0075]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 75 |
| 2 | **ID/Mã kiểm thử** | ID-ADMIN-0075 |
| 3 | **Tên kiểm thử** | Chuyển đổi vai trò người dùng bởi Admin [Caller=A1 · targetState=member-with-content] — requestedRole=blank [ID-ADMIN-0075] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Admin role transition' khi 'Target state × requested role' bằng dữ liệu 'requestedRole=blank'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Caller=A1; targetState=member-with-content |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: PUT /api/users/admin/{id}/role; Admin bearer token; search/page/pageSize/role/status query exactly as TestData. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Caller=A1 · targetState=member-with-content — requestedRole=blank]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: Caller=A1 · targetState=member-with-content] Fixture values: Caller=A1; targetState=member-with-content; case input: requestedRole=blank; request/action: PUT /api/users/admin/{id}/role; Admin bearer token; search/page/pageSize/role/status query exactly as TestData |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 400. Đối chiếu response với đúng user/role/filter/page hoặc tổng ledger độc lập; không trả dữ liệu profile của user khác và không thay đổi record ngoài scope. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: 400; role unchanged [Đối chiếu cho biến thể: Caller=A1 · targetState=member-with-content — requestedRole=blank] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: UsersController.UpdateUserRole; UserService.UpdateUserRoleAsync. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 76. ID-ADMIN-0076 — Chuyển đổi vai trò người dùng bởi Admin [Caller=A1 · targetState=chef-with-content] — requestedRole=MEMBER [ID-ADMIN-0076]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 76 |
| 2 | **ID/Mã kiểm thử** | ID-ADMIN-0076 |
| 3 | **Tên kiểm thử** | Chuyển đổi vai trò người dùng bởi Admin [Caller=A1 · targetState=chef-with-content] — requestedRole=MEMBER [ID-ADMIN-0076] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Admin role transition' khi 'Target state × requested role' bằng dữ liệu 'requestedRole=MEMBER'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Caller=A1; targetState=chef-with-content |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: PUT /api/users/admin/{id}/role; Admin bearer token; search/page/pageSize/role/status query exactly as TestData. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Caller=A1 · targetState=chef-with-content — requestedRole=MEMBER]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: Caller=A1 · targetState=chef-with-content] Fixture values: Caller=A1; targetState=chef-with-content; case input: requestedRole=MEMBER; request/action: PUT /api/users/admin/{id}/role; Admin bearer token; search/page/pageSize/role/status query exactly as TestData |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 200. Đối chiếu response với đúng user/role/filter/page hoặc tổng ledger độc lập; không trả dữ liệu profile của user khác và không thay đổi record ngoài scope. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: 200; target role updated to requested MEMBER/CHEF [Đối chiếu cho biến thể: Caller=A1 · targetState=chef-with-content — requestedRole=MEMBER] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: UsersController.UpdateUserRole; UserService.UpdateUserRoleAsync. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 77. ID-ADMIN-0077 — Chuyển đổi vai trò người dùng bởi Admin [Caller=A1 · targetState=chef-with-content] — requestedRole=CHEF [ID-ADMIN-0077]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 77 |
| 2 | **ID/Mã kiểm thử** | ID-ADMIN-0077 |
| 3 | **Tên kiểm thử** | Chuyển đổi vai trò người dùng bởi Admin [Caller=A1 · targetState=chef-with-content] — requestedRole=CHEF [ID-ADMIN-0077] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Admin role transition' khi 'Target state × requested role' bằng dữ liệu 'requestedRole=CHEF'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Caller=A1; targetState=chef-with-content |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: PUT /api/users/admin/{id}/role; Admin bearer token; search/page/pageSize/role/status query exactly as TestData. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Caller=A1 · targetState=chef-with-content — requestedRole=CHEF]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: Caller=A1 · targetState=chef-with-content] Fixture values: Caller=A1; targetState=chef-with-content; case input: requestedRole=CHEF; request/action: PUT /api/users/admin/{id}/role; Admin bearer token; search/page/pageSize/role/status query exactly as TestData |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 200. Đối chiếu response với đúng user/role/filter/page hoặc tổng ledger độc lập; không trả dữ liệu profile của user khác và không thay đổi record ngoài scope. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: 200; target role updated to requested MEMBER/CHEF [Đối chiếu cho biến thể: Caller=A1 · targetState=chef-with-content — requestedRole=CHEF] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: UsersController.UpdateUserRole; UserService.UpdateUserRoleAsync. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 78. ID-ADMIN-0078 — Chuyển đổi vai trò người dùng bởi Admin [Caller=A1 · targetState=chef-with-content] — requestedRole=ADMIN [ID-ADMIN-0078]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 78 |
| 2 | **ID/Mã kiểm thử** | ID-ADMIN-0078 |
| 3 | **Tên kiểm thử** | Chuyển đổi vai trò người dùng bởi Admin [Caller=A1 · targetState=chef-with-content] — requestedRole=ADMIN [ID-ADMIN-0078] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Admin role transition' khi 'Target state × requested role' bằng dữ liệu 'requestedRole=ADMIN'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Caller=A1; targetState=chef-with-content |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: PUT /api/users/admin/{id}/role; Admin bearer token; search/page/pageSize/role/status query exactly as TestData. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Caller=A1 · targetState=chef-with-content — requestedRole=ADMIN]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: Caller=A1 · targetState=chef-with-content] Fixture values: Caller=A1; targetState=chef-with-content; case input: requestedRole=ADMIN; request/action: PUT /api/users/admin/{id}/role; Admin bearer token; search/page/pageSize/role/status query exactly as TestData |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 400. Đối chiếu response với đúng user/role/filter/page hoặc tổng ledger độc lập; không trả dữ liệu profile của user khác và không thay đổi record ngoài scope. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: 400; role unchanged [Đối chiếu cho biến thể: Caller=A1 · targetState=chef-with-content — requestedRole=ADMIN] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: UsersController.UpdateUserRole; UserService.UpdateUserRoleAsync. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 79. ID-ADMIN-0079 — Chuyển đổi vai trò người dùng bởi Admin [Caller=A1 · targetState=chef-with-content] — requestedRole=GUEST [ID-ADMIN-0079]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 79 |
| 2 | **ID/Mã kiểm thử** | ID-ADMIN-0079 |
| 3 | **Tên kiểm thử** | Chuyển đổi vai trò người dùng bởi Admin [Caller=A1 · targetState=chef-with-content] — requestedRole=GUEST [ID-ADMIN-0079] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Admin role transition' khi 'Target state × requested role' bằng dữ liệu 'requestedRole=GUEST'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Caller=A1; targetState=chef-with-content |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: PUT /api/users/admin/{id}/role; Admin bearer token; search/page/pageSize/role/status query exactly as TestData. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Caller=A1 · targetState=chef-with-content — requestedRole=GUEST]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: Caller=A1 · targetState=chef-with-content] Fixture values: Caller=A1; targetState=chef-with-content; case input: requestedRole=GUEST; request/action: PUT /api/users/admin/{id}/role; Admin bearer token; search/page/pageSize/role/status query exactly as TestData |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 400. Đối chiếu response với đúng user/role/filter/page hoặc tổng ledger độc lập; không trả dữ liệu profile của user khác và không thay đổi record ngoài scope. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: 400; role unchanged [Đối chiếu cho biến thể: Caller=A1 · targetState=chef-with-content — requestedRole=GUEST] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: UsersController.UpdateUserRole; UserService.UpdateUserRoleAsync. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 80. ID-ADMIN-0080 — Chuyển đổi vai trò người dùng bởi Admin [Caller=A1 · targetState=chef-with-content] — requestedRole=blank [ID-ADMIN-0080]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 80 |
| 2 | **ID/Mã kiểm thử** | ID-ADMIN-0080 |
| 3 | **Tên kiểm thử** | Chuyển đổi vai trò người dùng bởi Admin [Caller=A1 · targetState=chef-with-content] — requestedRole=blank [ID-ADMIN-0080] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Admin role transition' khi 'Target state × requested role' bằng dữ liệu 'requestedRole=blank'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Caller=A1; targetState=chef-with-content |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: PUT /api/users/admin/{id}/role; Admin bearer token; search/page/pageSize/role/status query exactly as TestData. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Caller=A1 · targetState=chef-with-content — requestedRole=blank]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: Caller=A1 · targetState=chef-with-content] Fixture values: Caller=A1; targetState=chef-with-content; case input: requestedRole=blank; request/action: PUT /api/users/admin/{id}/role; Admin bearer token; search/page/pageSize/role/status query exactly as TestData |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 400. Đối chiếu response với đúng user/role/filter/page hoặc tổng ledger độc lập; không trả dữ liệu profile của user khác và không thay đổi record ngoài scope. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: 400; role unchanged [Đối chiếu cho biến thể: Caller=A1 · targetState=chef-with-content — requestedRole=blank] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: UsersController.UpdateUserRole; UserService.UpdateUserRoleAsync. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 81. ID-ADMIN-0081 — Admin tạo tài khoản Resident Chef (`/api/users/admin/chefs`) [Caller=A1 · unique run id · no outbound email/payment provider] — username omitted [ID-ADMIN-0081]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 81 |
| 2 | **ID/Mã kiểm thử** | ID-ADMIN-0081 |
| 3 | **Tên kiểm thử** | Admin tạo tài khoản Resident Chef (`/api/users/admin/chefs`) [Caller=A1 · unique run id · no outbound email/payment provider] — username omitted [ID-ADMIN-0081] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Create Chef account' khi 'Field validation, uniqueness, security and persistence' bằng dữ liệu 'username omitted'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Caller=A1; unique run id; no outbound email/payment provider |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: POST /api/users/admin/chefs; Admin bearer token; search/page/pageSize/role/status query exactly as TestData. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Field validation, uniqueness, security and persistence: Caller=A1 · unique run id · no outbound email/payment provider — username omitted]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: Caller=A1 · unique run id · no outbound email/payment provider] Fixture values: Caller=A1; unique run id; no outbound email/payment provider; case input: username omitted; request/action: POST /api/users/admin/chefs; Admin bearer token; search/page/pageSize/role/status query exactly as TestData |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 201. Đối chiếu response với đúng user/role/filter/page hoặc tổng ledger độc lập; không trả dữ liệu profile của user khác và không thay đổi record ngoài scope. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: Valid account returns 201 role CHEF; invalid input 400; duplicate 409; no role escalation, plaintext password, or subscription/payment side effect [Đối chiếu cho biến thể: Field validation, uniqueness, security and persistence: Caller=A1 · unique run id · no outbound email/payment provider — username omitted] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: UsersController.CreateChef; UserService.CreateChefAsync; CreateChefRequest. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 82. ID-ADMIN-0082 — Admin tạo tài khoản Resident Chef (`/api/users/admin/chefs`) [Caller=A1 · unique run id · no outbound email/payment provider] — username 2 chars [ID-ADMIN-0082]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 82 |
| 2 | **ID/Mã kiểm thử** | ID-ADMIN-0082 |
| 3 | **Tên kiểm thử** | Admin tạo tài khoản Resident Chef (`/api/users/admin/chefs`) [Caller=A1 · unique run id · no outbound email/payment provider] — username 2 chars [ID-ADMIN-0082] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Create Chef account' khi 'Field validation, uniqueness, security and persistence' bằng dữ liệu 'username 2 chars'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Caller=A1; unique run id; no outbound email/payment provider |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: POST /api/users/admin/chefs; Admin bearer token; search/page/pageSize/role/status query exactly as TestData. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Field validation, uniqueness, security and persistence: Caller=A1 · unique run id · no outbound email/payment provider — username 2 chars]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: Caller=A1 · unique run id · no outbound email/payment provider] Fixture values: Caller=A1; unique run id; no outbound email/payment provider; case input: username 2 chars; request/action: POST /api/users/admin/chefs; Admin bearer token; search/page/pageSize/role/status query exactly as TestData |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 201. Đối chiếu response với đúng user/role/filter/page hoặc tổng ledger độc lập; không trả dữ liệu profile của user khác và không thay đổi record ngoài scope. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: Valid account returns 201 role CHEF; invalid input 400; duplicate 409; no role escalation, plaintext password, or subscription/payment side effect [Đối chiếu cho biến thể: Field validation, uniqueness, security and persistence: Caller=A1 · unique run id · no outbound email/payment provider — username 2 chars] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: UsersController.CreateChef; UserService.CreateChefAsync; CreateChefRequest. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 83. ID-ADMIN-0083 — Admin tạo tài khoản Resident Chef (`/api/users/admin/chefs`) [Caller=A1 · unique run id · no outbound email/payment provider] — username 3 chars [ID-ADMIN-0083]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 83 |
| 2 | **ID/Mã kiểm thử** | ID-ADMIN-0083 |
| 3 | **Tên kiểm thử** | Admin tạo tài khoản Resident Chef (`/api/users/admin/chefs`) [Caller=A1 · unique run id · no outbound email/payment provider] — username 3 chars [ID-ADMIN-0083] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Create Chef account' khi 'Field validation, uniqueness, security and persistence' bằng dữ liệu 'username 3 chars'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Caller=A1; unique run id; no outbound email/payment provider |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: POST /api/users/admin/chefs; Admin bearer token; search/page/pageSize/role/status query exactly as TestData. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Field validation, uniqueness, security and persistence: Caller=A1 · unique run id · no outbound email/payment provider — username 3 chars]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: Caller=A1 · unique run id · no outbound email/payment provider] Fixture values: Caller=A1; unique run id; no outbound email/payment provider; case input: username 3 chars; request/action: POST /api/users/admin/chefs; Admin bearer token; search/page/pageSize/role/status query exactly as TestData |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 201. Đối chiếu response với đúng user/role/filter/page hoặc tổng ledger độc lập; không trả dữ liệu profile của user khác và không thay đổi record ngoài scope. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: Valid account returns 201 role CHEF; invalid input 400; duplicate 409; no role escalation, plaintext password, or subscription/payment side effect [Đối chiếu cho biến thể: Field validation, uniqueness, security and persistence: Caller=A1 · unique run id · no outbound email/payment provider — username 3 chars] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: UsersController.CreateChef; UserService.CreateChefAsync; CreateChefRequest. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 84. ID-ADMIN-0084 — Admin tạo tài khoản Resident Chef (`/api/users/admin/chefs`) [Caller=A1 · unique run id · no outbound email/payment provider] — username 50 chars [ID-ADMIN-0084]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 84 |
| 2 | **ID/Mã kiểm thử** | ID-ADMIN-0084 |
| 3 | **Tên kiểm thử** | Admin tạo tài khoản Resident Chef (`/api/users/admin/chefs`) [Caller=A1 · unique run id · no outbound email/payment provider] — username 50 chars [ID-ADMIN-0084] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Create Chef account' khi 'Field validation, uniqueness, security and persistence' bằng dữ liệu 'username 50 chars'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Caller=A1; unique run id; no outbound email/payment provider |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: POST /api/users/admin/chefs; Admin bearer token; search/page/pageSize/role/status query exactly as TestData. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Field validation, uniqueness, security and persistence: Caller=A1 · unique run id · no outbound email/payment provider — username 50 chars]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: Caller=A1 · unique run id · no outbound email/payment provider] Fixture values: Caller=A1; unique run id; no outbound email/payment provider; case input: username 50 chars; request/action: POST /api/users/admin/chefs; Admin bearer token; search/page/pageSize/role/status query exactly as TestData |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 201. Đối chiếu response với đúng user/role/filter/page hoặc tổng ledger độc lập; không trả dữ liệu profile của user khác và không thay đổi record ngoài scope. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: Valid account returns 201 role CHEF; invalid input 400; duplicate 409; no role escalation, plaintext password, or subscription/payment side effect [Đối chiếu cho biến thể: Field validation, uniqueness, security and persistence: Caller=A1 · unique run id · no outbound email/payment provider — username 50 chars] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: UsersController.CreateChef; UserService.CreateChefAsync; CreateChefRequest. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 85. ID-ADMIN-0085 — Admin tạo tài khoản Resident Chef (`/api/users/admin/chefs`) [Caller=A1 · unique run id · no outbound email/payment provider] — username 51 chars [ID-ADMIN-0085]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 85 |
| 2 | **ID/Mã kiểm thử** | ID-ADMIN-0085 |
| 3 | **Tên kiểm thử** | Admin tạo tài khoản Resident Chef (`/api/users/admin/chefs`) [Caller=A1 · unique run id · no outbound email/payment provider] — username 51 chars [ID-ADMIN-0085] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Create Chef account' khi 'Field validation, uniqueness, security and persistence' bằng dữ liệu 'username 51 chars'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Caller=A1; unique run id; no outbound email/payment provider |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: POST /api/users/admin/chefs; Admin bearer token; search/page/pageSize/role/status query exactly as TestData. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Field validation, uniqueness, security and persistence: Caller=A1 · unique run id · no outbound email/payment provider — username 51 chars]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: Caller=A1 · unique run id · no outbound email/payment provider] Fixture values: Caller=A1; unique run id; no outbound email/payment provider; case input: username 51 chars; request/action: POST /api/users/admin/chefs; Admin bearer token; search/page/pageSize/role/status query exactly as TestData |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 201. Đối chiếu response với đúng user/role/filter/page hoặc tổng ledger độc lập; không trả dữ liệu profile của user khác và không thay đổi record ngoài scope. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: Valid account returns 201 role CHEF; invalid input 400; duplicate 409; no role escalation, plaintext password, or subscription/payment side effect [Đối chiếu cho biến thể: Field validation, uniqueness, security and persistence: Caller=A1 · unique run id · no outbound email/payment provider — username 51 chars] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: UsersController.CreateChef; UserService.CreateChefAsync; CreateChefRequest. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 86. ID-ADMIN-0086 — Admin tạo tài khoản Resident Chef (`/api/users/admin/chefs`) [Caller=A1 · unique run id · no outbound email/payment provider] — username whitespace [ID-ADMIN-0086]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 86 |
| 2 | **ID/Mã kiểm thử** | ID-ADMIN-0086 |
| 3 | **Tên kiểm thử** | Admin tạo tài khoản Resident Chef (`/api/users/admin/chefs`) [Caller=A1 · unique run id · no outbound email/payment provider] — username whitespace [ID-ADMIN-0086] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Create Chef account' khi 'Field validation, uniqueness, security and persistence' bằng dữ liệu 'username whitespace'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Caller=A1; unique run id; no outbound email/payment provider |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: POST /api/users/admin/chefs; Admin bearer token; search/page/pageSize/role/status query exactly as TestData. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Field validation, uniqueness, security and persistence: Caller=A1 · unique run id · no outbound email/payment provider — username whitespace]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: Caller=A1 · unique run id · no outbound email/payment provider] Fixture values: Caller=A1; unique run id; no outbound email/payment provider; case input: username whitespace; request/action: POST /api/users/admin/chefs; Admin bearer token; search/page/pageSize/role/status query exactly as TestData |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 201. Đối chiếu response với đúng user/role/filter/page hoặc tổng ledger độc lập; không trả dữ liệu profile của user khác và không thay đổi record ngoài scope. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: Valid account returns 201 role CHEF; invalid input 400; duplicate 409; no role escalation, plaintext password, or subscription/payment side effect [Đối chiếu cho biến thể: Field validation, uniqueness, security and persistence: Caller=A1 · unique run id · no outbound email/payment provider — username whitespace] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: UsersController.CreateChef; UserService.CreateChefAsync; CreateChefRequest. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 87. ID-ADMIN-0087 — Admin tạo tài khoản Resident Chef (`/api/users/admin/chefs`) [Caller=A1 · unique run id · no outbound email/payment provider] — username duplicate exact [ID-ADMIN-0087]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 87 |
| 2 | **ID/Mã kiểm thử** | ID-ADMIN-0087 |
| 3 | **Tên kiểm thử** | Admin tạo tài khoản Resident Chef (`/api/users/admin/chefs`) [Caller=A1 · unique run id · no outbound email/payment provider] — username duplicate exact [ID-ADMIN-0087] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Create Chef account' khi 'Field validation, uniqueness, security and persistence' bằng dữ liệu 'username duplicate exact'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Caller=A1; unique run id; no outbound email/payment provider |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: POST /api/users/admin/chefs; Admin bearer token; search/page/pageSize/role/status query exactly as TestData. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Field validation, uniqueness, security and persistence: Caller=A1 · unique run id · no outbound email/payment provider — username duplicate exact]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: Caller=A1 · unique run id · no outbound email/payment provider] Fixture values: Caller=A1; unique run id; no outbound email/payment provider; case input: username duplicate exact; request/action: POST /api/users/admin/chefs; Admin bearer token; search/page/pageSize/role/status query exactly as TestData |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 201. Đối chiếu response với đúng user/role/filter/page hoặc tổng ledger độc lập; không trả dữ liệu profile của user khác và không thay đổi record ngoài scope. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: Valid account returns 201 role CHEF; invalid input 400; duplicate 409; no role escalation, plaintext password, or subscription/payment side effect [Đối chiếu cho biến thể: Field validation, uniqueness, security and persistence: Caller=A1 · unique run id · no outbound email/payment provider — username duplicate exact] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: UsersController.CreateChef; UserService.CreateChefAsync; CreateChefRequest. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 88. ID-ADMIN-0088 — Admin tạo tài khoản Resident Chef (`/api/users/admin/chefs`) [Caller=A1 · unique run id · no outbound email/payment provider] — username duplicate case [ID-ADMIN-0088]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 88 |
| 2 | **ID/Mã kiểm thử** | ID-ADMIN-0088 |
| 3 | **Tên kiểm thử** | Admin tạo tài khoản Resident Chef (`/api/users/admin/chefs`) [Caller=A1 · unique run id · no outbound email/payment provider] — username duplicate case [ID-ADMIN-0088] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Create Chef account' khi 'Field validation, uniqueness, security and persistence' bằng dữ liệu 'username duplicate case'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Caller=A1; unique run id; no outbound email/payment provider |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: POST /api/users/admin/chefs; Admin bearer token; search/page/pageSize/role/status query exactly as TestData. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Field validation, uniqueness, security and persistence: Caller=A1 · unique run id · no outbound email/payment provider — username duplicate case]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: Caller=A1 · unique run id · no outbound email/payment provider] Fixture values: Caller=A1; unique run id; no outbound email/payment provider; case input: username duplicate case; request/action: POST /api/users/admin/chefs; Admin bearer token; search/page/pageSize/role/status query exactly as TestData |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 201. Đối chiếu response với đúng user/role/filter/page hoặc tổng ledger độc lập; không trả dữ liệu profile của user khác và không thay đổi record ngoài scope. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: Valid account returns 201 role CHEF; invalid input 400; duplicate 409; no role escalation, plaintext password, or subscription/payment side effect [Đối chiếu cho biến thể: Field validation, uniqueness, security and persistence: Caller=A1 · unique run id · no outbound email/payment provider — username duplicate case] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: UsersController.CreateChef; UserService.CreateChefAsync; CreateChefRequest. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 89. ID-ADMIN-0089 — Admin tạo tài khoản Resident Chef (`/api/users/admin/chefs`) [Caller=A1 · unique run id · no outbound email/payment provider] — fullName omitted [ID-ADMIN-0089]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 89 |
| 2 | **ID/Mã kiểm thử** | ID-ADMIN-0089 |
| 3 | **Tên kiểm thử** | Admin tạo tài khoản Resident Chef (`/api/users/admin/chefs`) [Caller=A1 · unique run id · no outbound email/payment provider] — fullName omitted [ID-ADMIN-0089] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Create Chef account' khi 'Field validation, uniqueness, security and persistence' bằng dữ liệu 'fullName omitted'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Caller=A1; unique run id; no outbound email/payment provider |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: POST /api/users/admin/chefs; Admin bearer token; search/page/pageSize/role/status query exactly as TestData. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Field validation, uniqueness, security and persistence: Caller=A1 · unique run id · no outbound email/payment provider — fullName omitted]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: Caller=A1 · unique run id · no outbound email/payment provider] Fixture values: Caller=A1; unique run id; no outbound email/payment provider; case input: fullName omitted; request/action: POST /api/users/admin/chefs; Admin bearer token; search/page/pageSize/role/status query exactly as TestData |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 201. Đối chiếu response với đúng user/role/filter/page hoặc tổng ledger độc lập; không trả dữ liệu profile của user khác và không thay đổi record ngoài scope. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: Valid account returns 201 role CHEF; invalid input 400; duplicate 409; no role escalation, plaintext password, or subscription/payment side effect [Đối chiếu cho biến thể: Field validation, uniqueness, security and persistence: Caller=A1 · unique run id · no outbound email/payment provider — fullName omitted] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: UsersController.CreateChef; UserService.CreateChefAsync; CreateChefRequest. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 90. ID-ADMIN-0090 — Admin tạo tài khoản Resident Chef (`/api/users/admin/chefs`) [Caller=A1 · unique run id · no outbound email/payment provider] — fullName 100 chars [ID-ADMIN-0090]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 90 |
| 2 | **ID/Mã kiểm thử** | ID-ADMIN-0090 |
| 3 | **Tên kiểm thử** | Admin tạo tài khoản Resident Chef (`/api/users/admin/chefs`) [Caller=A1 · unique run id · no outbound email/payment provider] — fullName 100 chars [ID-ADMIN-0090] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Create Chef account' khi 'Field validation, uniqueness, security and persistence' bằng dữ liệu 'fullName 100 chars'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Caller=A1; unique run id; no outbound email/payment provider |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: POST /api/users/admin/chefs; Admin bearer token; search/page/pageSize/role/status query exactly as TestData. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Field validation, uniqueness, security and persistence: Caller=A1 · unique run id · no outbound email/payment provider — fullName 100 chars]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: Caller=A1 · unique run id · no outbound email/payment provider] Fixture values: Caller=A1; unique run id; no outbound email/payment provider; case input: fullName 100 chars; request/action: POST /api/users/admin/chefs; Admin bearer token; search/page/pageSize/role/status query exactly as TestData |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 201. Đối chiếu response với đúng user/role/filter/page hoặc tổng ledger độc lập; không trả dữ liệu profile của user khác và không thay đổi record ngoài scope. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: Valid account returns 201 role CHEF; invalid input 400; duplicate 409; no role escalation, plaintext password, or subscription/payment side effect [Đối chiếu cho biến thể: Field validation, uniqueness, security and persistence: Caller=A1 · unique run id · no outbound email/payment provider — fullName 100 chars] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: UsersController.CreateChef; UserService.CreateChefAsync; CreateChefRequest. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 91. ID-ADMIN-0091 — Admin tạo tài khoản Resident Chef (`/api/users/admin/chefs`) [Caller=A1 · unique run id · no outbound email/payment provider] — fullName 101 chars [ID-ADMIN-0091]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 91 |
| 2 | **ID/Mã kiểm thử** | ID-ADMIN-0091 |
| 3 | **Tên kiểm thử** | Admin tạo tài khoản Resident Chef (`/api/users/admin/chefs`) [Caller=A1 · unique run id · no outbound email/payment provider] — fullName 101 chars [ID-ADMIN-0091] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Create Chef account' khi 'Field validation, uniqueness, security and persistence' bằng dữ liệu 'fullName 101 chars'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Caller=A1; unique run id; no outbound email/payment provider |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: POST /api/users/admin/chefs; Admin bearer token; search/page/pageSize/role/status query exactly as TestData. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Field validation, uniqueness, security and persistence: Caller=A1 · unique run id · no outbound email/payment provider — fullName 101 chars]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: Caller=A1 · unique run id · no outbound email/payment provider] Fixture values: Caller=A1; unique run id; no outbound email/payment provider; case input: fullName 101 chars; request/action: POST /api/users/admin/chefs; Admin bearer token; search/page/pageSize/role/status query exactly as TestData |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 201. Đối chiếu response với đúng user/role/filter/page hoặc tổng ledger độc lập; không trả dữ liệu profile của user khác và không thay đổi record ngoài scope. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: Valid account returns 201 role CHEF; invalid input 400; duplicate 409; no role escalation, plaintext password, or subscription/payment side effect [Đối chiếu cho biến thể: Field validation, uniqueness, security and persistence: Caller=A1 · unique run id · no outbound email/payment provider — fullName 101 chars] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: UsersController.CreateChef; UserService.CreateChefAsync; CreateChefRequest. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 92. ID-ADMIN-0092 — Admin tạo tài khoản Resident Chef (`/api/users/admin/chefs`) [Caller=A1 · unique run id · no outbound email/payment provider] — fullName whitespace [ID-ADMIN-0092]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 92 |
| 2 | **ID/Mã kiểm thử** | ID-ADMIN-0092 |
| 3 | **Tên kiểm thử** | Admin tạo tài khoản Resident Chef (`/api/users/admin/chefs`) [Caller=A1 · unique run id · no outbound email/payment provider] — fullName whitespace [ID-ADMIN-0092] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Create Chef account' khi 'Field validation, uniqueness, security and persistence' bằng dữ liệu 'fullName whitespace'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Caller=A1; unique run id; no outbound email/payment provider |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: POST /api/users/admin/chefs; Admin bearer token; search/page/pageSize/role/status query exactly as TestData. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Field validation, uniqueness, security and persistence: Caller=A1 · unique run id · no outbound email/payment provider — fullName whitespace]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: Caller=A1 · unique run id · no outbound email/payment provider] Fixture values: Caller=A1; unique run id; no outbound email/payment provider; case input: fullName whitespace; request/action: POST /api/users/admin/chefs; Admin bearer token; search/page/pageSize/role/status query exactly as TestData |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 201. Đối chiếu response với đúng user/role/filter/page hoặc tổng ledger độc lập; không trả dữ liệu profile của user khác và không thay đổi record ngoài scope. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: Valid account returns 201 role CHEF; invalid input 400; duplicate 409; no role escalation, plaintext password, or subscription/payment side effect [Đối chiếu cho biến thể: Field validation, uniqueness, security and persistence: Caller=A1 · unique run id · no outbound email/payment provider — fullName whitespace] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: UsersController.CreateChef; UserService.CreateChefAsync; CreateChefRequest. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 93. ID-ADMIN-0093 — Admin tạo tài khoản Resident Chef (`/api/users/admin/chefs`) [Caller=A1 · unique run id · no outbound email/payment provider] — fullName Unicode [ID-ADMIN-0093]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 93 |
| 2 | **ID/Mã kiểm thử** | ID-ADMIN-0093 |
| 3 | **Tên kiểm thử** | Admin tạo tài khoản Resident Chef (`/api/users/admin/chefs`) [Caller=A1 · unique run id · no outbound email/payment provider] — fullName Unicode [ID-ADMIN-0093] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Create Chef account' khi 'Field validation, uniqueness, security and persistence' bằng dữ liệu 'fullName Unicode'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Caller=A1; unique run id; no outbound email/payment provider |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: POST /api/users/admin/chefs; Admin bearer token; search/page/pageSize/role/status query exactly as TestData. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Field validation, uniqueness, security and persistence: Caller=A1 · unique run id · no outbound email/payment provider — fullName Unicode]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: Caller=A1 · unique run id · no outbound email/payment provider] Fixture values: Caller=A1; unique run id; no outbound email/payment provider; case input: fullName Unicode; request/action: POST /api/users/admin/chefs; Admin bearer token; search/page/pageSize/role/status query exactly as TestData |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 201. Đối chiếu response với đúng user/role/filter/page hoặc tổng ledger độc lập; không trả dữ liệu profile của user khác và không thay đổi record ngoài scope. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: Valid account returns 201 role CHEF; invalid input 400; duplicate 409; no role escalation, plaintext password, or subscription/payment side effect [Đối chiếu cho biến thể: Field validation, uniqueness, security and persistence: Caller=A1 · unique run id · no outbound email/payment provider — fullName Unicode] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: UsersController.CreateChef; UserService.CreateChefAsync; CreateChefRequest. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 94. ID-ADMIN-0094 — Admin tạo tài khoản Resident Chef (`/api/users/admin/chefs`) [Caller=A1 · unique run id · no outbound email/payment provider] — email omitted [ID-ADMIN-0094]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 94 |
| 2 | **ID/Mã kiểm thử** | ID-ADMIN-0094 |
| 3 | **Tên kiểm thử** | Admin tạo tài khoản Resident Chef (`/api/users/admin/chefs`) [Caller=A1 · unique run id · no outbound email/payment provider] — email omitted [ID-ADMIN-0094] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Create Chef account' khi 'Field validation, uniqueness, security and persistence' bằng dữ liệu 'email omitted'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Caller=A1; unique run id; no outbound email/payment provider |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: POST /api/users/admin/chefs; Admin bearer token; search/page/pageSize/role/status query exactly as TestData. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Field validation, uniqueness, security and persistence: Caller=A1 · unique run id · no outbound email/payment provider — email omitted]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: Caller=A1 · unique run id · no outbound email/payment provider] Fixture values: Caller=A1; unique run id; no outbound email/payment provider; case input: email omitted; request/action: POST /api/users/admin/chefs; Admin bearer token; search/page/pageSize/role/status query exactly as TestData |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 201. Đối chiếu response với đúng user/role/filter/page hoặc tổng ledger độc lập; không trả dữ liệu profile của user khác và không thay đổi record ngoài scope. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: Valid account returns 201 role CHEF; invalid input 400; duplicate 409; no role escalation, plaintext password, or subscription/payment side effect [Đối chiếu cho biến thể: Field validation, uniqueness, security and persistence: Caller=A1 · unique run id · no outbound email/payment provider — email omitted] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: UsersController.CreateChef; UserService.CreateChefAsync; CreateChefRequest. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 95. ID-ADMIN-0095 — Admin tạo tài khoản Resident Chef (`/api/users/admin/chefs`) [Caller=A1 · unique run id · no outbound email/payment provider] — email malformed [ID-ADMIN-0095]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 95 |
| 2 | **ID/Mã kiểm thử** | ID-ADMIN-0095 |
| 3 | **Tên kiểm thử** | Admin tạo tài khoản Resident Chef (`/api/users/admin/chefs`) [Caller=A1 · unique run id · no outbound email/payment provider] — email malformed [ID-ADMIN-0095] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Create Chef account' khi 'Field validation, uniqueness, security and persistence' bằng dữ liệu 'email malformed'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Caller=A1; unique run id; no outbound email/payment provider |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: POST /api/users/admin/chefs; Admin bearer token; search/page/pageSize/role/status query exactly as TestData. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Field validation, uniqueness, security and persistence: Caller=A1 · unique run id · no outbound email/payment provider — email malformed]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: Caller=A1 · unique run id · no outbound email/payment provider] Fixture values: Caller=A1; unique run id; no outbound email/payment provider; case input: email malformed; request/action: POST /api/users/admin/chefs; Admin bearer token; search/page/pageSize/role/status query exactly as TestData |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 201. Đối chiếu response với đúng user/role/filter/page hoặc tổng ledger độc lập; không trả dữ liệu profile của user khác và không thay đổi record ngoài scope. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: Valid account returns 201 role CHEF; invalid input 400; duplicate 409; no role escalation, plaintext password, or subscription/payment side effect [Đối chiếu cho biến thể: Field validation, uniqueness, security and persistence: Caller=A1 · unique run id · no outbound email/payment provider — email malformed] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: UsersController.CreateChef; UserService.CreateChefAsync; CreateChefRequest. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 96. ID-ADMIN-0096 — Admin tạo tài khoản Resident Chef (`/api/users/admin/chefs`) [Caller=A1 · unique run id · no outbound email/payment provider] — email 150 chars [ID-ADMIN-0096]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 96 |
| 2 | **ID/Mã kiểm thử** | ID-ADMIN-0096 |
| 3 | **Tên kiểm thử** | Admin tạo tài khoản Resident Chef (`/api/users/admin/chefs`) [Caller=A1 · unique run id · no outbound email/payment provider] — email 150 chars [ID-ADMIN-0096] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Create Chef account' khi 'Field validation, uniqueness, security and persistence' bằng dữ liệu 'email 150 chars'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Caller=A1; unique run id; no outbound email/payment provider |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: POST /api/users/admin/chefs; Admin bearer token; search/page/pageSize/role/status query exactly as TestData. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Field validation, uniqueness, security and persistence: Caller=A1 · unique run id · no outbound email/payment provider — email 150 chars]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: Caller=A1 · unique run id · no outbound email/payment provider] Fixture values: Caller=A1; unique run id; no outbound email/payment provider; case input: email 150 chars; request/action: POST /api/users/admin/chefs; Admin bearer token; search/page/pageSize/role/status query exactly as TestData |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 201. Đối chiếu response với đúng user/role/filter/page hoặc tổng ledger độc lập; không trả dữ liệu profile của user khác và không thay đổi record ngoài scope. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: Valid account returns 201 role CHEF; invalid input 400; duplicate 409; no role escalation, plaintext password, or subscription/payment side effect [Đối chiếu cho biến thể: Field validation, uniqueness, security and persistence: Caller=A1 · unique run id · no outbound email/payment provider — email 150 chars] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: UsersController.CreateChef; UserService.CreateChefAsync; CreateChefRequest. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 97. ID-ADMIN-0097 — Admin tạo tài khoản Resident Chef (`/api/users/admin/chefs`) [Caller=A1 · unique run id · no outbound email/payment provider] — email 151 chars [ID-ADMIN-0097]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 97 |
| 2 | **ID/Mã kiểm thử** | ID-ADMIN-0097 |
| 3 | **Tên kiểm thử** | Admin tạo tài khoản Resident Chef (`/api/users/admin/chefs`) [Caller=A1 · unique run id · no outbound email/payment provider] — email 151 chars [ID-ADMIN-0097] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Create Chef account' khi 'Field validation, uniqueness, security and persistence' bằng dữ liệu 'email 151 chars'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Caller=A1; unique run id; no outbound email/payment provider |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: POST /api/users/admin/chefs; Admin bearer token; search/page/pageSize/role/status query exactly as TestData. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Field validation, uniqueness, security and persistence: Caller=A1 · unique run id · no outbound email/payment provider — email 151 chars]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: Caller=A1 · unique run id · no outbound email/payment provider] Fixture values: Caller=A1; unique run id; no outbound email/payment provider; case input: email 151 chars; request/action: POST /api/users/admin/chefs; Admin bearer token; search/page/pageSize/role/status query exactly as TestData |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 201. Đối chiếu response với đúng user/role/filter/page hoặc tổng ledger độc lập; không trả dữ liệu profile của user khác và không thay đổi record ngoài scope. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: Valid account returns 201 role CHEF; invalid input 400; duplicate 409; no role escalation, plaintext password, or subscription/payment side effect [Đối chiếu cho biến thể: Field validation, uniqueness, security and persistence: Caller=A1 · unique run id · no outbound email/payment provider — email 151 chars] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: UsersController.CreateChef; UserService.CreateChefAsync; CreateChefRequest. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 98. ID-ADMIN-0098 — Admin tạo tài khoản Resident Chef (`/api/users/admin/chefs`) [Caller=A1 · unique run id · no outbound email/payment provider] — email duplicate case [ID-ADMIN-0098]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 98 |
| 2 | **ID/Mã kiểm thử** | ID-ADMIN-0098 |
| 3 | **Tên kiểm thử** | Admin tạo tài khoản Resident Chef (`/api/users/admin/chefs`) [Caller=A1 · unique run id · no outbound email/payment provider] — email duplicate case [ID-ADMIN-0098] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Create Chef account' khi 'Field validation, uniqueness, security and persistence' bằng dữ liệu 'email duplicate case'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Caller=A1; unique run id; no outbound email/payment provider |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: POST /api/users/admin/chefs; Admin bearer token; search/page/pageSize/role/status query exactly as TestData. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Field validation, uniqueness, security and persistence: Caller=A1 · unique run id · no outbound email/payment provider — email duplicate case]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: Caller=A1 · unique run id · no outbound email/payment provider] Fixture values: Caller=A1; unique run id; no outbound email/payment provider; case input: email duplicate case; request/action: POST /api/users/admin/chefs; Admin bearer token; search/page/pageSize/role/status query exactly as TestData |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 201. Đối chiếu response với đúng user/role/filter/page hoặc tổng ledger độc lập; không trả dữ liệu profile của user khác và không thay đổi record ngoài scope. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: Valid account returns 201 role CHEF; invalid input 400; duplicate 409; no role escalation, plaintext password, or subscription/payment side effect [Đối chiếu cho biến thể: Field validation, uniqueness, security and persistence: Caller=A1 · unique run id · no outbound email/payment provider — email duplicate case] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: UsersController.CreateChef; UserService.CreateChefAsync; CreateChefRequest. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 99. ID-ADMIN-0099 — Admin tạo tài khoản Resident Chef (`/api/users/admin/chefs`) [Caller=A1 · unique run id · no outbound email/payment provider] — email outer spaces [ID-ADMIN-0099]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 99 |
| 2 | **ID/Mã kiểm thử** | ID-ADMIN-0099 |
| 3 | **Tên kiểm thử** | Admin tạo tài khoản Resident Chef (`/api/users/admin/chefs`) [Caller=A1 · unique run id · no outbound email/payment provider] — email outer spaces [ID-ADMIN-0099] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Create Chef account' khi 'Field validation, uniqueness, security and persistence' bằng dữ liệu 'email outer spaces'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Caller=A1; unique run id; no outbound email/payment provider |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: POST /api/users/admin/chefs; Admin bearer token; search/page/pageSize/role/status query exactly as TestData. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Field validation, uniqueness, security and persistence: Caller=A1 · unique run id · no outbound email/payment provider — email outer spaces]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: Caller=A1 · unique run id · no outbound email/payment provider] Fixture values: Caller=A1; unique run id; no outbound email/payment provider; case input: email outer spaces; request/action: POST /api/users/admin/chefs; Admin bearer token; search/page/pageSize/role/status query exactly as TestData |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 201. Đối chiếu response với đúng user/role/filter/page hoặc tổng ledger độc lập; không trả dữ liệu profile của user khác và không thay đổi record ngoài scope. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: Valid account returns 201 role CHEF; invalid input 400; duplicate 409; no role escalation, plaintext password, or subscription/payment side effect [Đối chiếu cho biến thể: Field validation, uniqueness, security and persistence: Caller=A1 · unique run id · no outbound email/payment provider — email outer spaces] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: UsersController.CreateChef; UserService.CreateChefAsync; CreateChefRequest. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 100. ID-ADMIN-0100 — Admin tạo tài khoản Resident Chef (`/api/users/admin/chefs`) [Caller=A1 · unique run id · no outbound email/payment provider] — password omitted [ID-ADMIN-0100]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 100 |
| 2 | **ID/Mã kiểm thử** | ID-ADMIN-0100 |
| 3 | **Tên kiểm thử** | Admin tạo tài khoản Resident Chef (`/api/users/admin/chefs`) [Caller=A1 · unique run id · no outbound email/payment provider] — password omitted [ID-ADMIN-0100] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Create Chef account' khi 'Field validation, uniqueness, security and persistence' bằng dữ liệu 'password omitted'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Caller=A1; unique run id; no outbound email/payment provider |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: POST /api/users/admin/chefs; Admin bearer token; search/page/pageSize/role/status query exactly as TestData. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Field validation, uniqueness, security and persistence: Caller=A1 · unique run id · no outbound email/payment provider — password omitted]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: Caller=A1 · unique run id · no outbound email/payment provider] Fixture values: Caller=A1; unique run id; no outbound email/payment provider; case input: password omitted; request/action: POST /api/users/admin/chefs; Admin bearer token; search/page/pageSize/role/status query exactly as TestData |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 201. Đối chiếu response với đúng user/role/filter/page hoặc tổng ledger độc lập; không trả dữ liệu profile của user khác và không thay đổi record ngoài scope. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: Valid account returns 201 role CHEF; invalid input 400; duplicate 409; no role escalation, plaintext password, or subscription/payment side effect [Đối chiếu cho biến thể: Field validation, uniqueness, security and persistence: Caller=A1 · unique run id · no outbound email/payment provider — password omitted] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: UsersController.CreateChef; UserService.CreateChefAsync; CreateChefRequest. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 101. ID-ADMIN-0101 — Admin tạo tài khoản Resident Chef (`/api/users/admin/chefs`) [Caller=A1 · unique run id · no outbound email/payment provider] — password 5 chars [ID-ADMIN-0101]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 101 |
| 2 | **ID/Mã kiểm thử** | ID-ADMIN-0101 |
| 3 | **Tên kiểm thử** | Admin tạo tài khoản Resident Chef (`/api/users/admin/chefs`) [Caller=A1 · unique run id · no outbound email/payment provider] — password 5 chars [ID-ADMIN-0101] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Create Chef account' khi 'Field validation, uniqueness, security and persistence' bằng dữ liệu 'password 5 chars'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Caller=A1; unique run id; no outbound email/payment provider |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: POST /api/users/admin/chefs; Admin bearer token; search/page/pageSize/role/status query exactly as TestData. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Field validation, uniqueness, security and persistence: Caller=A1 · unique run id · no outbound email/payment provider — password 5 chars]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: Caller=A1 · unique run id · no outbound email/payment provider] Fixture values: Caller=A1; unique run id; no outbound email/payment provider; case input: password 5 chars; request/action: POST /api/users/admin/chefs; Admin bearer token; search/page/pageSize/role/status query exactly as TestData |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 201. Đối chiếu response với đúng user/role/filter/page hoặc tổng ledger độc lập; không trả dữ liệu profile của user khác và không thay đổi record ngoài scope. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: Valid account returns 201 role CHEF; invalid input 400; duplicate 409; no role escalation, plaintext password, or subscription/payment side effect [Đối chiếu cho biến thể: Field validation, uniqueness, security and persistence: Caller=A1 · unique run id · no outbound email/payment provider — password 5 chars] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: UsersController.CreateChef; UserService.CreateChefAsync; CreateChefRequest. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 102. ID-ADMIN-0102 — Admin tạo tài khoản Resident Chef (`/api/users/admin/chefs`) [Caller=A1 · unique run id · no outbound email/payment provider] — password 6 chars [ID-ADMIN-0102]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 102 |
| 2 | **ID/Mã kiểm thử** | ID-ADMIN-0102 |
| 3 | **Tên kiểm thử** | Admin tạo tài khoản Resident Chef (`/api/users/admin/chefs`) [Caller=A1 · unique run id · no outbound email/payment provider] — password 6 chars [ID-ADMIN-0102] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Create Chef account' khi 'Field validation, uniqueness, security and persistence' bằng dữ liệu 'password 6 chars'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Caller=A1; unique run id; no outbound email/payment provider |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: POST /api/users/admin/chefs; Admin bearer token; search/page/pageSize/role/status query exactly as TestData. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Field validation, uniqueness, security and persistence: Caller=A1 · unique run id · no outbound email/payment provider — password 6 chars]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: Caller=A1 · unique run id · no outbound email/payment provider] Fixture values: Caller=A1; unique run id; no outbound email/payment provider; case input: password 6 chars; request/action: POST /api/users/admin/chefs; Admin bearer token; search/page/pageSize/role/status query exactly as TestData |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 201. Đối chiếu response với đúng user/role/filter/page hoặc tổng ledger độc lập; không trả dữ liệu profile của user khác và không thay đổi record ngoài scope. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: Valid account returns 201 role CHEF; invalid input 400; duplicate 409; no role escalation, plaintext password, or subscription/payment side effect [Đối chiếu cho biến thể: Field validation, uniqueness, security and persistence: Caller=A1 · unique run id · no outbound email/payment provider — password 6 chars] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: UsersController.CreateChef; UserService.CreateChefAsync; CreateChefRequest. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 103. ID-ADMIN-0103 — Admin tạo tài khoản Resident Chef (`/api/users/admin/chefs`) [Caller=A1 · unique run id · no outbound email/payment provider] — password 72 UTF-8 bytes [ID-ADMIN-0103]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 103 |
| 2 | **ID/Mã kiểm thử** | ID-ADMIN-0103 |
| 3 | **Tên kiểm thử** | Admin tạo tài khoản Resident Chef (`/api/users/admin/chefs`) [Caller=A1 · unique run id · no outbound email/payment provider] — password 72 UTF-8 bytes [ID-ADMIN-0103] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Create Chef account' khi 'Field validation, uniqueness, security and persistence' bằng dữ liệu 'password 72 UTF-8 bytes'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Caller=A1; unique run id; no outbound email/payment provider |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: POST /api/users/admin/chefs; Admin bearer token; search/page/pageSize/role/status query exactly as TestData. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Field validation, uniqueness, security and persistence: Caller=A1 · unique run id · no outbound email/payment provider — password 72 UTF-8 bytes]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: Caller=A1 · unique run id · no outbound email/payment provider] Fixture values: Caller=A1; unique run id; no outbound email/payment provider; case input: password 72 UTF-8 bytes; request/action: POST /api/users/admin/chefs; Admin bearer token; search/page/pageSize/role/status query exactly as TestData |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 201. Đối chiếu response với đúng user/role/filter/page hoặc tổng ledger độc lập; không trả dữ liệu profile của user khác và không thay đổi record ngoài scope. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: Valid account returns 201 role CHEF; invalid input 400; duplicate 409; no role escalation, plaintext password, or subscription/payment side effect [Đối chiếu cho biến thể: Field validation, uniqueness, security and persistence: Caller=A1 · unique run id · no outbound email/payment provider — password 72 UTF-8 bytes] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: UsersController.CreateChef; UserService.CreateChefAsync; CreateChefRequest. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 104. ID-ADMIN-0104 — Admin tạo tài khoản Resident Chef (`/api/users/admin/chefs`) [Caller=A1 · unique run id · no outbound email/payment provider] — password 73 UTF-8 bytes [ID-ADMIN-0104]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 104 |
| 2 | **ID/Mã kiểm thử** | ID-ADMIN-0104 |
| 3 | **Tên kiểm thử** | Admin tạo tài khoản Resident Chef (`/api/users/admin/chefs`) [Caller=A1 · unique run id · no outbound email/payment provider] — password 73 UTF-8 bytes [ID-ADMIN-0104] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Create Chef account' khi 'Field validation, uniqueness, security and persistence' bằng dữ liệu 'password 73 UTF-8 bytes'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Caller=A1; unique run id; no outbound email/payment provider |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: POST /api/users/admin/chefs; Admin bearer token; search/page/pageSize/role/status query exactly as TestData. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Field validation, uniqueness, security and persistence: Caller=A1 · unique run id · no outbound email/payment provider — password 73 UTF-8 bytes]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: Caller=A1 · unique run id · no outbound email/payment provider] Fixture values: Caller=A1; unique run id; no outbound email/payment provider; case input: password 73 UTF-8 bytes; request/action: POST /api/users/admin/chefs; Admin bearer token; search/page/pageSize/role/status query exactly as TestData |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 201. Đối chiếu response với đúng user/role/filter/page hoặc tổng ledger độc lập; không trả dữ liệu profile của user khác và không thay đổi record ngoài scope. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: Valid account returns 201 role CHEF; invalid input 400; duplicate 409; no role escalation, plaintext password, or subscription/payment side effect [Đối chiếu cho biến thể: Field validation, uniqueness, security and persistence: Caller=A1 · unique run id · no outbound email/payment provider — password 73 UTF-8 bytes] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: UsersController.CreateChef; UserService.CreateChefAsync; CreateChefRequest. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 105. ID-ADMIN-0105 — Admin tạo tài khoản Resident Chef (`/api/users/admin/chefs`) [Caller=A1 · unique run id · no outbound email/payment provider] — password 100 chars [ID-ADMIN-0105]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 105 |
| 2 | **ID/Mã kiểm thử** | ID-ADMIN-0105 |
| 3 | **Tên kiểm thử** | Admin tạo tài khoản Resident Chef (`/api/users/admin/chefs`) [Caller=A1 · unique run id · no outbound email/payment provider] — password 100 chars [ID-ADMIN-0105] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Create Chef account' khi 'Field validation, uniqueness, security and persistence' bằng dữ liệu 'password 100 chars'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Caller=A1; unique run id; no outbound email/payment provider |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: POST /api/users/admin/chefs; Admin bearer token; search/page/pageSize/role/status query exactly as TestData. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Field validation, uniqueness, security and persistence: Caller=A1 · unique run id · no outbound email/payment provider — password 100 chars]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: Caller=A1 · unique run id · no outbound email/payment provider] Fixture values: Caller=A1; unique run id; no outbound email/payment provider; case input: password 100 chars; request/action: POST /api/users/admin/chefs; Admin bearer token; search/page/pageSize/role/status query exactly as TestData |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 201. Đối chiếu response với đúng user/role/filter/page hoặc tổng ledger độc lập; không trả dữ liệu profile của user khác và không thay đổi record ngoài scope. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: Valid account returns 201 role CHEF; invalid input 400; duplicate 409; no role escalation, plaintext password, or subscription/payment side effect [Đối chiếu cho biến thể: Field validation, uniqueness, security and persistence: Caller=A1 · unique run id · no outbound email/payment provider — password 100 chars] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: UsersController.CreateChef; UserService.CreateChefAsync; CreateChefRequest. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 106. ID-ADMIN-0106 — Admin tạo tài khoản Resident Chef (`/api/users/admin/chefs`) [Caller=A1 · unique run id · no outbound email/payment provider] — password 101 chars [ID-ADMIN-0106]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 106 |
| 2 | **ID/Mã kiểm thử** | ID-ADMIN-0106 |
| 3 | **Tên kiểm thử** | Admin tạo tài khoản Resident Chef (`/api/users/admin/chefs`) [Caller=A1 · unique run id · no outbound email/payment provider] — password 101 chars [ID-ADMIN-0106] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Create Chef account' khi 'Field validation, uniqueness, security and persistence' bằng dữ liệu 'password 101 chars'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Caller=A1; unique run id; no outbound email/payment provider |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: POST /api/users/admin/chefs; Admin bearer token; search/page/pageSize/role/status query exactly as TestData. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Field validation, uniqueness, security and persistence: Caller=A1 · unique run id · no outbound email/payment provider — password 101 chars]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: Caller=A1 · unique run id · no outbound email/payment provider] Fixture values: Caller=A1; unique run id; no outbound email/payment provider; case input: password 101 chars; request/action: POST /api/users/admin/chefs; Admin bearer token; search/page/pageSize/role/status query exactly as TestData |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 201. Đối chiếu response với đúng user/role/filter/page hoặc tổng ledger độc lập; không trả dữ liệu profile của user khác và không thay đổi record ngoài scope. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: Valid account returns 201 role CHEF; invalid input 400; duplicate 409; no role escalation, plaintext password, or subscription/payment side effect [Đối chiếu cho biến thể: Field validation, uniqueness, security and persistence: Caller=A1 · unique run id · no outbound email/payment provider — password 101 chars] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: UsersController.CreateChef; UserService.CreateChefAsync; CreateChefRequest. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 107. ID-ADMIN-0107 — Admin tạo tài khoản Resident Chef (`/api/users/admin/chefs`) [Caller=A1 · unique run id · no outbound email/payment provider] — phone null [ID-ADMIN-0107]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 107 |
| 2 | **ID/Mã kiểm thử** | ID-ADMIN-0107 |
| 3 | **Tên kiểm thử** | Admin tạo tài khoản Resident Chef (`/api/users/admin/chefs`) [Caller=A1 · unique run id · no outbound email/payment provider] — phone null [ID-ADMIN-0107] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Create Chef account' khi 'Field validation, uniqueness, security and persistence' bằng dữ liệu 'phone null'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Caller=A1; unique run id; no outbound email/payment provider |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: POST /api/users/admin/chefs; Admin bearer token; search/page/pageSize/role/status query exactly as TestData. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Field validation, uniqueness, security and persistence: Caller=A1 · unique run id · no outbound email/payment provider — phone null]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: Caller=A1 · unique run id · no outbound email/payment provider] Fixture values: Caller=A1; unique run id; no outbound email/payment provider; case input: phone null; request/action: POST /api/users/admin/chefs; Admin bearer token; search/page/pageSize/role/status query exactly as TestData |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 201. Đối chiếu response với đúng user/role/filter/page hoặc tổng ledger độc lập; không trả dữ liệu profile của user khác và không thay đổi record ngoài scope. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: Valid account returns 201 role CHEF; invalid input 400; duplicate 409; no role escalation, plaintext password, or subscription/payment side effect [Đối chiếu cho biến thể: Field validation, uniqueness, security and persistence: Caller=A1 · unique run id · no outbound email/payment provider — phone null] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: UsersController.CreateChef; UserService.CreateChefAsync; CreateChefRequest. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 108. ID-ADMIN-0108 — Admin tạo tài khoản Resident Chef (`/api/users/admin/chefs`) [Caller=A1 · unique run id · no outbound email/payment provider] — phone empty string [ID-ADMIN-0108]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 108 |
| 2 | **ID/Mã kiểm thử** | ID-ADMIN-0108 |
| 3 | **Tên kiểm thử** | Admin tạo tài khoản Resident Chef (`/api/users/admin/chefs`) [Caller=A1 · unique run id · no outbound email/payment provider] — phone empty string [ID-ADMIN-0108] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Create Chef account' khi 'Field validation, uniqueness, security and persistence' bằng dữ liệu 'phone empty string'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Caller=A1; unique run id; no outbound email/payment provider |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: POST /api/users/admin/chefs; Admin bearer token; search/page/pageSize/role/status query exactly as TestData. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Field validation, uniqueness, security and persistence: Caller=A1 · unique run id · no outbound email/payment provider — phone empty string]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: Caller=A1 · unique run id · no outbound email/payment provider] Fixture values: Caller=A1; unique run id; no outbound email/payment provider; case input: phone empty string; request/action: POST /api/users/admin/chefs; Admin bearer token; search/page/pageSize/role/status query exactly as TestData |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 201. Đối chiếu response với đúng user/role/filter/page hoặc tổng ledger độc lập; không trả dữ liệu profile của user khác và không thay đổi record ngoài scope. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: Valid account returns 201 role CHEF; invalid input 400; duplicate 409; no role escalation, plaintext password, or subscription/payment side effect [Đối chiếu cho biến thể: Field validation, uniqueness, security and persistence: Caller=A1 · unique run id · no outbound email/payment provider — phone empty string] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: UsersController.CreateChef; UserService.CreateChefAsync; CreateChefRequest. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 109. ID-ADMIN-0109 — Admin tạo tài khoản Resident Chef (`/api/users/admin/chefs`) [Caller=A1 · unique run id · no outbound email/payment provider] — phone valid [ID-ADMIN-0109]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 109 |
| 2 | **ID/Mã kiểm thử** | ID-ADMIN-0109 |
| 3 | **Tên kiểm thử** | Admin tạo tài khoản Resident Chef (`/api/users/admin/chefs`) [Caller=A1 · unique run id · no outbound email/payment provider] — phone valid [ID-ADMIN-0109] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Create Chef account' khi 'Field validation, uniqueness, security and persistence' bằng dữ liệu 'phone valid'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Caller=A1; unique run id; no outbound email/payment provider |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: POST /api/users/admin/chefs; Admin bearer token; search/page/pageSize/role/status query exactly as TestData. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Field validation, uniqueness, security and persistence: Caller=A1 · unique run id · no outbound email/payment provider — phone valid]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: Caller=A1 · unique run id · no outbound email/payment provider] Fixture values: Caller=A1; unique run id; no outbound email/payment provider; case input: phone valid; request/action: POST /api/users/admin/chefs; Admin bearer token; search/page/pageSize/role/status query exactly as TestData |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 201. Đối chiếu response với đúng user/role/filter/page hoặc tổng ledger độc lập; không trả dữ liệu profile của user khác và không thay đổi record ngoài scope. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: Valid account returns 201 role CHEF; invalid input 400; duplicate 409; no role escalation, plaintext password, or subscription/payment side effect [Đối chiếu cho biến thể: Field validation, uniqueness, security and persistence: Caller=A1 · unique run id · no outbound email/payment provider — phone valid] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: UsersController.CreateChef; UserService.CreateChefAsync; CreateChefRequest. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 110. ID-ADMIN-0110 — Admin tạo tài khoản Resident Chef (`/api/users/admin/chefs`) [Caller=A1 · unique run id · no outbound email/payment provider] — phone malformed [ID-ADMIN-0110]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 110 |
| 2 | **ID/Mã kiểm thử** | ID-ADMIN-0110 |
| 3 | **Tên kiểm thử** | Admin tạo tài khoản Resident Chef (`/api/users/admin/chefs`) [Caller=A1 · unique run id · no outbound email/payment provider] — phone malformed [ID-ADMIN-0110] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Create Chef account' khi 'Field validation, uniqueness, security and persistence' bằng dữ liệu 'phone malformed'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Caller=A1; unique run id; no outbound email/payment provider |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: POST /api/users/admin/chefs; Admin bearer token; search/page/pageSize/role/status query exactly as TestData. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Field validation, uniqueness, security and persistence: Caller=A1 · unique run id · no outbound email/payment provider — phone malformed]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: Caller=A1 · unique run id · no outbound email/payment provider] Fixture values: Caller=A1; unique run id; no outbound email/payment provider; case input: phone malformed; request/action: POST /api/users/admin/chefs; Admin bearer token; search/page/pageSize/role/status query exactly as TestData |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 201. Đối chiếu response với đúng user/role/filter/page hoặc tổng ledger độc lập; không trả dữ liệu profile của user khác và không thay đổi record ngoài scope. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: Valid account returns 201 role CHEF; invalid input 400; duplicate 409; no role escalation, plaintext password, or subscription/payment side effect [Đối chiếu cho biến thể: Field validation, uniqueness, security and persistence: Caller=A1 · unique run id · no outbound email/payment provider — phone malformed] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: UsersController.CreateChef; UserService.CreateChefAsync; CreateChefRequest. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 111. ID-ADMIN-0111 — Admin tạo tài khoản Resident Chef (`/api/users/admin/chefs`) [Caller=A1 · unique run id · no outbound email/payment provider] — phone 20 chars [ID-ADMIN-0111]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 111 |
| 2 | **ID/Mã kiểm thử** | ID-ADMIN-0111 |
| 3 | **Tên kiểm thử** | Admin tạo tài khoản Resident Chef (`/api/users/admin/chefs`) [Caller=A1 · unique run id · no outbound email/payment provider] — phone 20 chars [ID-ADMIN-0111] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Create Chef account' khi 'Field validation, uniqueness, security and persistence' bằng dữ liệu 'phone 20 chars'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Caller=A1; unique run id; no outbound email/payment provider |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: POST /api/users/admin/chefs; Admin bearer token; search/page/pageSize/role/status query exactly as TestData. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Field validation, uniqueness, security and persistence: Caller=A1 · unique run id · no outbound email/payment provider — phone 20 chars]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: Caller=A1 · unique run id · no outbound email/payment provider] Fixture values: Caller=A1; unique run id; no outbound email/payment provider; case input: phone 20 chars; request/action: POST /api/users/admin/chefs; Admin bearer token; search/page/pageSize/role/status query exactly as TestData |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 201. Đối chiếu response với đúng user/role/filter/page hoặc tổng ledger độc lập; không trả dữ liệu profile của user khác và không thay đổi record ngoài scope. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: Valid account returns 201 role CHEF; invalid input 400; duplicate 409; no role escalation, plaintext password, or subscription/payment side effect [Đối chiếu cho biến thể: Field validation, uniqueness, security and persistence: Caller=A1 · unique run id · no outbound email/payment provider — phone 20 chars] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: UsersController.CreateChef; UserService.CreateChefAsync; CreateChefRequest. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 112. ID-ADMIN-0112 — Admin tạo tài khoản Resident Chef (`/api/users/admin/chefs`) [Caller=A1 · unique run id · no outbound email/payment provider] — phone 21 chars [ID-ADMIN-0112]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 112 |
| 2 | **ID/Mã kiểm thử** | ID-ADMIN-0112 |
| 3 | **Tên kiểm thử** | Admin tạo tài khoản Resident Chef (`/api/users/admin/chefs`) [Caller=A1 · unique run id · no outbound email/payment provider] — phone 21 chars [ID-ADMIN-0112] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Create Chef account' khi 'Field validation, uniqueness, security and persistence' bằng dữ liệu 'phone 21 chars'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Caller=A1; unique run id; no outbound email/payment provider |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: POST /api/users/admin/chefs; Admin bearer token; search/page/pageSize/role/status query exactly as TestData. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Field validation, uniqueness, security and persistence: Caller=A1 · unique run id · no outbound email/payment provider — phone 21 chars]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: Caller=A1 · unique run id · no outbound email/payment provider] Fixture values: Caller=A1; unique run id; no outbound email/payment provider; case input: phone 21 chars; request/action: POST /api/users/admin/chefs; Admin bearer token; search/page/pageSize/role/status query exactly as TestData |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 201. Đối chiếu response với đúng user/role/filter/page hoặc tổng ledger độc lập; không trả dữ liệu profile của user khác và không thay đổi record ngoài scope. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: Valid account returns 201 role CHEF; invalid input 400; duplicate 409; no role escalation, plaintext password, or subscription/payment side effect [Đối chiếu cho biến thể: Field validation, uniqueness, security and persistence: Caller=A1 · unique run id · no outbound email/payment provider — phone 21 chars] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: UsersController.CreateChef; UserService.CreateChefAsync; CreateChefRequest. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 113. ID-ADMIN-0113 — Admin tạo tài khoản Resident Chef (`/api/users/admin/chefs`) [Caller=A1 · unique run id · no outbound email/payment provider] — overpost role ADMIN [ID-ADMIN-0113]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 113 |
| 2 | **ID/Mã kiểm thử** | ID-ADMIN-0113 |
| 3 | **Tên kiểm thử** | Admin tạo tài khoản Resident Chef (`/api/users/admin/chefs`) [Caller=A1 · unique run id · no outbound email/payment provider] — overpost role ADMIN [ID-ADMIN-0113] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Create Chef account' khi 'Field validation, uniqueness, security and persistence' bằng dữ liệu 'overpost role ADMIN'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Caller=A1; unique run id; no outbound email/payment provider |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: POST /api/users/admin/chefs; Admin bearer token; search/page/pageSize/role/status query exactly as TestData. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Field validation, uniqueness, security and persistence: Caller=A1 · unique run id · no outbound email/payment provider — overpost role ADMIN]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: Caller=A1 · unique run id · no outbound email/payment provider] Fixture values: Caller=A1; unique run id; no outbound email/payment provider; case input: overpost role ADMIN; request/action: POST /api/users/admin/chefs; Admin bearer token; search/page/pageSize/role/status query exactly as TestData |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 201. Đối chiếu response với đúng user/role/filter/page hoặc tổng ledger độc lập; không trả dữ liệu profile của user khác và không thay đổi record ngoài scope. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: Valid account returns 201 role CHEF; invalid input 400; duplicate 409; no role escalation, plaintext password, or subscription/payment side effect [Đối chiếu cho biến thể: Field validation, uniqueness, security and persistence: Caller=A1 · unique run id · no outbound email/payment provider — overpost role ADMIN] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: UsersController.CreateChef; UserService.CreateChefAsync; CreateChefRequest. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 114. ID-ADMIN-0114 — Admin tạo tài khoản Resident Chef (`/api/users/admin/chefs`) [Caller=A1 · unique run id · no outbound email/payment provider] — overpost subscription [ID-ADMIN-0114]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 114 |
| 2 | **ID/Mã kiểm thử** | ID-ADMIN-0114 |
| 3 | **Tên kiểm thử** | Admin tạo tài khoản Resident Chef (`/api/users/admin/chefs`) [Caller=A1 · unique run id · no outbound email/payment provider] — overpost subscription [ID-ADMIN-0114] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Create Chef account' khi 'Field validation, uniqueness, security and persistence' bằng dữ liệu 'overpost subscription'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Caller=A1; unique run id; no outbound email/payment provider |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: POST /api/users/admin/chefs; Admin bearer token; search/page/pageSize/role/status query exactly as TestData. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Field validation, uniqueness, security and persistence: Caller=A1 · unique run id · no outbound email/payment provider — overpost subscription]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: Caller=A1 · unique run id · no outbound email/payment provider] Fixture values: Caller=A1; unique run id; no outbound email/payment provider; case input: overpost subscription; request/action: POST /api/users/admin/chefs; Admin bearer token; search/page/pageSize/role/status query exactly as TestData |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 201. Đối chiếu response với đúng user/role/filter/page hoặc tổng ledger độc lập; không trả dữ liệu profile của user khác và không thay đổi record ngoài scope. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: Valid account returns 201 role CHEF; invalid input 400; duplicate 409; no role escalation, plaintext password, or subscription/payment side effect [Đối chiếu cho biến thể: Field validation, uniqueness, security and persistence: Caller=A1 · unique run id · no outbound email/payment provider — overpost subscription] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: UsersController.CreateChef; UserService.CreateChefAsync; CreateChefRequest. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 115. ID-ADMIN-0115 — Admin tạo tài khoản Resident Chef (`/api/users/admin/chefs`) [Caller=A1 · unique run id · no outbound email/payment provider] — overpost userId [ID-ADMIN-0115]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 115 |
| 2 | **ID/Mã kiểm thử** | ID-ADMIN-0115 |
| 3 | **Tên kiểm thử** | Admin tạo tài khoản Resident Chef (`/api/users/admin/chefs`) [Caller=A1 · unique run id · no outbound email/payment provider] — overpost userId [ID-ADMIN-0115] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Create Chef account' khi 'Field validation, uniqueness, security and persistence' bằng dữ liệu 'overpost userId'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Caller=A1; unique run id; no outbound email/payment provider |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: POST /api/users/admin/chefs; Admin bearer token; search/page/pageSize/role/status query exactly as TestData. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Field validation, uniqueness, security and persistence: Caller=A1 · unique run id · no outbound email/payment provider — overpost userId]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: Caller=A1 · unique run id · no outbound email/payment provider] Fixture values: Caller=A1; unique run id; no outbound email/payment provider; case input: overpost userId; request/action: POST /api/users/admin/chefs; Admin bearer token; search/page/pageSize/role/status query exactly as TestData |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 201. Đối chiếu response với đúng user/role/filter/page hoặc tổng ledger độc lập; không trả dữ liệu profile của user khác và không thay đổi record ngoài scope. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: Valid account returns 201 role CHEF; invalid input 400; duplicate 409; no role escalation, plaintext password, or subscription/payment side effect [Đối chiếu cho biến thể: Field validation, uniqueness, security and persistence: Caller=A1 · unique run id · no outbound email/payment provider — overpost userId] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: UsersController.CreateChef; UserService.CreateChefAsync; CreateChefRequest. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 116. ID-ADMIN-0116 — Admin tạo tài khoản Resident Chef (`/api/users/admin/chefs`) [Caller=A1 · unique run id · no outbound email/payment provider] — concurrent duplicate email [ID-ADMIN-0116]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 116 |
| 2 | **ID/Mã kiểm thử** | ID-ADMIN-0116 |
| 3 | **Tên kiểm thử** | Admin tạo tài khoản Resident Chef (`/api/users/admin/chefs`) [Caller=A1 · unique run id · no outbound email/payment provider] — concurrent duplicate email [ID-ADMIN-0116] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Create Chef account' khi 'Field validation, uniqueness, security and persistence' bằng dữ liệu 'concurrent duplicate email'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Caller=A1; unique run id; no outbound email/payment provider |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: POST /api/users/admin/chefs; Admin bearer token; search/page/pageSize/role/status query exactly as TestData. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Field validation, uniqueness, security and persistence: Caller=A1 · unique run id · no outbound email/payment provider — concurrent duplicate email]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: Caller=A1 · unique run id · no outbound email/payment provider] Fixture values: Caller=A1; unique run id; no outbound email/payment provider; case input: concurrent duplicate email; request/action: POST /api/users/admin/chefs; Admin bearer token; search/page/pageSize/role/status query exactly as TestData |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 201. Đối chiếu response với đúng user/role/filter/page hoặc tổng ledger độc lập; không trả dữ liệu profile của user khác và không thay đổi record ngoài scope. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: Valid account returns 201 role CHEF; invalid input 400; duplicate 409; no role escalation, plaintext password, or subscription/payment side effect [Đối chiếu cho biến thể: Field validation, uniqueness, security and persistence: Caller=A1 · unique run id · no outbound email/payment provider — concurrent duplicate email] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: UsersController.CreateChef; UserService.CreateChefAsync; CreateChefRequest. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 117. ID-ADMIN-0117 — Admin tạo tài khoản Resident Chef (`/api/users/admin/chefs`) [Caller=A1 · unique run id · no outbound email/payment provider] — concurrent duplicate username [ID-ADMIN-0117]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 117 |
| 2 | **ID/Mã kiểm thử** | ID-ADMIN-0117 |
| 3 | **Tên kiểm thử** | Admin tạo tài khoản Resident Chef (`/api/users/admin/chefs`) [Caller=A1 · unique run id · no outbound email/payment provider] — concurrent duplicate username [ID-ADMIN-0117] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Create Chef account' khi 'Field validation, uniqueness, security and persistence' bằng dữ liệu 'concurrent duplicate username'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Caller=A1; unique run id; no outbound email/payment provider |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: POST /api/users/admin/chefs; Admin bearer token; search/page/pageSize/role/status query exactly as TestData. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Field validation, uniqueness, security and persistence: Caller=A1 · unique run id · no outbound email/payment provider — concurrent duplicate username]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: Caller=A1 · unique run id · no outbound email/payment provider] Fixture values: Caller=A1; unique run id; no outbound email/payment provider; case input: concurrent duplicate username; request/action: POST /api/users/admin/chefs; Admin bearer token; search/page/pageSize/role/status query exactly as TestData |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 201. Đối chiếu response với đúng user/role/filter/page hoặc tổng ledger độc lập; không trả dữ liệu profile của user khác và không thay đổi record ngoài scope. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: Valid account returns 201 role CHEF; invalid input 400; duplicate 409; no role escalation, plaintext password, or subscription/payment side effect [Đối chiếu cho biến thể: Field validation, uniqueness, security and persistence: Caller=A1 · unique run id · no outbound email/payment provider — concurrent duplicate username] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: UsersController.CreateChef; UserService.CreateChefAsync; CreateChefRequest. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 118. ID-ADMIN-0118 — Admin tạo tài khoản Resident Chef (`/api/users/admin/chefs`) [Caller=A1 · unique run id · no outbound email/payment provider] — database save failure [ID-ADMIN-0118]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 118 |
| 2 | **ID/Mã kiểm thử** | ID-ADMIN-0118 |
| 3 | **Tên kiểm thử** | Admin tạo tài khoản Resident Chef (`/api/users/admin/chefs`) [Caller=A1 · unique run id · no outbound email/payment provider] — database save failure [ID-ADMIN-0118] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Create Chef account' khi 'Field validation, uniqueness, security and persistence' bằng dữ liệu 'database save failure'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Caller=A1; unique run id; no outbound email/payment provider |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: POST /api/users/admin/chefs; Admin bearer token; search/page/pageSize/role/status query exactly as TestData. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Field validation, uniqueness, security and persistence: Caller=A1 · unique run id · no outbound email/payment provider — database save failure]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: Caller=A1 · unique run id · no outbound email/payment provider] Fixture values: Caller=A1; unique run id; no outbound email/payment provider; case input: database save failure; request/action: POST /api/users/admin/chefs; Admin bearer token; search/page/pageSize/role/status query exactly as TestData |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 201. Đối chiếu response với đúng user/role/filter/page hoặc tổng ledger độc lập; không trả dữ liệu profile của user khác và không thay đổi record ngoài scope. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: Valid account returns 201 role CHEF; invalid input 400; duplicate 409; no role escalation, plaintext password, or subscription/payment side effect [Đối chiếu cho biến thể: Field validation, uniqueness, security and persistence: Caller=A1 · unique run id · no outbound email/payment provider — database save failure] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: UsersController.CreateChef; UserService.CreateChefAsync; CreateChefRequest. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 119. ID-ADMIN-0119 — Admin tạo tài khoản Resident Chef (`/api/users/admin/chefs`) [Caller=A1 · unique run id · no outbound email/payment provider] — response omits hash [ID-ADMIN-0119]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 119 |
| 2 | **ID/Mã kiểm thử** | ID-ADMIN-0119 |
| 3 | **Tên kiểm thử** | Admin tạo tài khoản Resident Chef (`/api/users/admin/chefs`) [Caller=A1 · unique run id · no outbound email/payment provider] — response omits hash [ID-ADMIN-0119] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Create Chef account' khi 'Field validation, uniqueness, security and persistence' bằng dữ liệu 'response omits hash'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Caller=A1; unique run id; no outbound email/payment provider |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: POST /api/users/admin/chefs; Admin bearer token; search/page/pageSize/role/status query exactly as TestData. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Field validation, uniqueness, security and persistence: Caller=A1 · unique run id · no outbound email/payment provider — response omits hash]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: Caller=A1 · unique run id · no outbound email/payment provider] Fixture values: Caller=A1; unique run id; no outbound email/payment provider; case input: response omits hash; request/action: POST /api/users/admin/chefs; Admin bearer token; search/page/pageSize/role/status query exactly as TestData |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 201. Đối chiếu response với đúng user/role/filter/page hoặc tổng ledger độc lập; không trả dữ liệu profile của user khác và không thay đổi record ngoài scope. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: Valid account returns 201 role CHEF; invalid input 400; duplicate 409; no role escalation, plaintext password, or subscription/payment side effect [Đối chiếu cho biến thể: Field validation, uniqueness, security and persistence: Caller=A1 · unique run id · no outbound email/payment provider — response omits hash] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: UsersController.CreateChef; UserService.CreateChefAsync; CreateChefRequest. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 120. ID-ADMIN-0120 — Admin tạo tài khoản Resident Chef (`/api/users/admin/chefs`) [Caller=A1 · unique run id · no outbound email/payment provider] — new account has no subscription [ID-ADMIN-0120]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 120 |
| 2 | **ID/Mã kiểm thử** | ID-ADMIN-0120 |
| 3 | **Tên kiểm thử** | Admin tạo tài khoản Resident Chef (`/api/users/admin/chefs`) [Caller=A1 · unique run id · no outbound email/payment provider] — new account has no subscription [ID-ADMIN-0120] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Create Chef account' khi 'Field validation, uniqueness, security and persistence' bằng dữ liệu 'new account has no subscription'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Caller=A1; unique run id; no outbound email/payment provider |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: POST /api/users/admin/chefs; Admin bearer token; search/page/pageSize/role/status query exactly as TestData. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Field validation, uniqueness, security and persistence: Caller=A1 · unique run id · no outbound email/payment provider — new account has no subscription]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: Caller=A1 · unique run id · no outbound email/payment provider] Fixture values: Caller=A1; unique run id; no outbound email/payment provider; case input: new account has no subscription; request/action: POST /api/users/admin/chefs; Admin bearer token; search/page/pageSize/role/status query exactly as TestData |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 201. Đối chiếu response với đúng user/role/filter/page hoặc tổng ledger độc lập; không trả dữ liệu profile của user khác và không thay đổi record ngoài scope. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: Valid account returns 201 role CHEF; invalid input 400; duplicate 409; no role escalation, plaintext password, or subscription/payment side effect [Đối chiếu cho biến thể: Field validation, uniqueness, security and persistence: Caller=A1 · unique run id · no outbound email/payment provider — new account has no subscription] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: UsersController.CreateChef; UserService.CreateChefAsync; CreateChefRequest. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |
