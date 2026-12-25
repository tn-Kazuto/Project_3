# ID-AUTHZ — Phân quyền theo role/JWT

- **Service / Thư mục:** `01-identity` — Identity - Auth - Users (backend)
- **Mã nguồn đối chiếu:** `backend/`
- **Tổng số test case:** **180** (`Critical`: 180 · `Major`: 0 · `Minor`: 0)
- **Trạng thái thực thi:** Tất cả `Untested` — giữ trống `Kết quả thực tế`, `Người thực hiện`, `Ngày thực hiện` cho đến khi QA thực thi trên bản build mục tiêu.

## Danh sách nhanh

| STT | ID/Mã kiểm thử | Tên kiểm thử | Mức độ ưu tiên | Đánh giá |
|---:|---|---|---|---|
| 1 | `ID-AUTHZ-0001` | Ma trận phân quyền Role theo Endpoint (auth-me) [Actor fixture=anonymous · role= · token=none] — GET /api/auth/me [ID-AUTHZ-0001] | Critical | Untested |
| 2 | `ID-AUTHZ-0002` | Ma trận phân quyền Role theo Endpoint (auth-me) [Actor fixture=expired-jwt · role=MEMBER · token=expired] — GET /api/auth/me [ID-AUTHZ-0002] | Critical | Untested |
| 3 | `ID-AUTHZ-0003` | Ma trận phân quyền Role theo Endpoint (auth-me) [Actor fixture=malformed-jwt · role=MEMBER · token=malformed] — GET /api/auth/me [ID-AUTHZ-0003] | Critical | Untested |
| 4 | `ID-AUTHZ-0004` | Ma trận phân quyền Role theo Endpoint (auth-me) [Actor fixture=guest · role=GUEST · token=valid] — GET /api/auth/me [ID-AUTHZ-0004] | Critical | Untested |
| 5 | `ID-AUTHZ-0005` | Ma trận phân quyền Role theo Endpoint (auth-me) [Actor fixture=member-active · role=MEMBER · token=valid] — GET /api/auth/me [ID-AUTHZ-0005] | Critical | Untested |
| 6 | `ID-AUTHZ-0006` | Ma trận phân quyền Role theo Endpoint (auth-me) [Actor fixture=member-expired · role=MEMBER · token=valid] — GET /api/auth/me [ID-AUTHZ-0006] | Critical | Untested |
| 7 | `ID-AUTHZ-0007` | Ma trận phân quyền Role theo Endpoint (auth-me) [Actor fixture=chef · role=CHEF · token=valid] — GET /api/auth/me [ID-AUTHZ-0007] | Critical | Untested |
| 8 | `ID-AUTHZ-0008` | Ma trận phân quyền Role theo Endpoint (auth-me) [Actor fixture=admin · role=ADMIN · token=valid] — GET /api/auth/me [ID-AUTHZ-0008] | Critical | Untested |
| 9 | `ID-AUTHZ-0009` | Ma trận phân quyền Role theo Endpoint (profile-get) [Actor fixture=anonymous · role= · token=none] — GET /api/users/profile [ID-AUTHZ-0009] | Critical | Untested |
| 10 | `ID-AUTHZ-0010` | Ma trận phân quyền Role theo Endpoint (profile-get) [Actor fixture=expired-jwt · role=MEMBER · token=expired] — GET /api/users/profile [ID-AUTHZ-0010] | Critical | Untested |
| 11 | `ID-AUTHZ-0011` | Ma trận phân quyền Role theo Endpoint (profile-get) [Actor fixture=malformed-jwt · role=MEMBER · token=malformed] — GET /api/users/profile [ID-AUTHZ-0011] | Critical | Untested |
| 12 | `ID-AUTHZ-0012` | Ma trận phân quyền Role theo Endpoint (profile-get) [Actor fixture=guest · role=GUEST · token=valid] — GET /api/users/profile [ID-AUTHZ-0012] | Critical | Untested |
| 13 | `ID-AUTHZ-0013` | Ma trận phân quyền Role theo Endpoint (profile-get) [Actor fixture=member-active · role=MEMBER · token=valid] — GET /api/users/profile [ID-AUTHZ-0013] | Critical | Untested |
| 14 | `ID-AUTHZ-0014` | Ma trận phân quyền Role theo Endpoint (profile-get) [Actor fixture=member-expired · role=MEMBER · token=valid] — GET /api/users/profile [ID-AUTHZ-0014] | Critical | Untested |
| 15 | `ID-AUTHZ-0015` | Ma trận phân quyền Role theo Endpoint (profile-get) [Actor fixture=chef · role=CHEF · token=valid] — GET /api/users/profile [ID-AUTHZ-0015] | Critical | Untested |
| 16 | `ID-AUTHZ-0016` | Ma trận phân quyền Role theo Endpoint (profile-get) [Actor fixture=admin · role=ADMIN · token=valid] — GET /api/users/profile [ID-AUTHZ-0016] | Critical | Untested |
| 17 | `ID-AUTHZ-0017` | Ma trận phân quyền Role theo Endpoint (profile-update) [Actor fixture=anonymous · role= · token=none] — POST/PUT /api/users/profile [ID-AUTHZ-0017] | Critical | Untested |
| 18 | `ID-AUTHZ-0018` | Ma trận phân quyền Role theo Endpoint (profile-update) [Actor fixture=expired-jwt · role=MEMBER · token=expired] — POST/PUT /api/users/profile [ID-AUTHZ-0018] | Critical | Untested |
| 19 | `ID-AUTHZ-0019` | Ma trận phân quyền Role theo Endpoint (profile-update) [Actor fixture=malformed-jwt · role=MEMBER · token=malformed] — POST/PUT /api/users/profile [ID-AUTHZ-0019] | Critical | Untested |
| 20 | `ID-AUTHZ-0020` | Ma trận phân quyền Role theo Endpoint (profile-update) [Actor fixture=guest · role=GUEST · token=valid] — POST/PUT /api/users/profile [ID-AUTHZ-0020] | Critical | Untested |
| 21 | `ID-AUTHZ-0021` | Ma trận phân quyền Role theo Endpoint (profile-update) [Actor fixture=member-active · role=MEMBER · token=valid] — POST/PUT /api/users/profile [ID-AUTHZ-0021] | Critical | Untested |
| 22 | `ID-AUTHZ-0022` | Ma trận phân quyền Role theo Endpoint (profile-update) [Actor fixture=member-expired · role=MEMBER · token=valid] — POST/PUT /api/users/profile [ID-AUTHZ-0022] | Critical | Untested |
| 23 | `ID-AUTHZ-0023` | Ma trận phân quyền Role theo Endpoint (profile-update) [Actor fixture=chef · role=CHEF · token=valid] — POST/PUT /api/users/profile [ID-AUTHZ-0023] | Critical | Untested |
| 24 | `ID-AUTHZ-0024` | Ma trận phân quyền Role theo Endpoint (profile-update) [Actor fixture=admin · role=ADMIN · token=valid] — POST/PUT /api/users/profile [ID-AUTHZ-0024] | Critical | Untested |
| 25 | `ID-AUTHZ-0025` | Ma trận phân quyền Role theo Endpoint (password-change) [Actor fixture=anonymous · role= · token=none] — POST/PUT /api/users/change-password [ID-AUTHZ-0025] | Critical | Untested |
| 26 | `ID-AUTHZ-0026` | Ma trận phân quyền Role theo Endpoint (password-change) [Actor fixture=expired-jwt · role=MEMBER · token=expired] — POST/PUT /api/users/change-password [ID-AUTHZ-0026] | Critical | Untested |
| 27 | `ID-AUTHZ-0027` | Ma trận phân quyền Role theo Endpoint (password-change) [Actor fixture=malformed-jwt · role=MEMBER · token=malformed] — POST/PUT /api/users/change-password [ID-AUTHZ-0027] | Critical | Untested |
| 28 | `ID-AUTHZ-0028` | Ma trận phân quyền Role theo Endpoint (password-change) [Actor fixture=guest · role=GUEST · token=valid] — POST/PUT /api/users/change-password [ID-AUTHZ-0028] | Critical | Untested |
| 29 | `ID-AUTHZ-0029` | Ma trận phân quyền Role theo Endpoint (password-change) [Actor fixture=member-active · role=MEMBER · token=valid] — POST/PUT /api/users/change-password [ID-AUTHZ-0029] | Critical | Untested |
| 30 | `ID-AUTHZ-0030` | Ma trận phân quyền Role theo Endpoint (password-change) [Actor fixture=member-expired · role=MEMBER · token=valid] — POST/PUT /api/users/change-password [ID-AUTHZ-0030] | Critical | Untested |
| 31 | `ID-AUTHZ-0031` | Ma trận phân quyền Role theo Endpoint (password-change) [Actor fixture=chef · role=CHEF · token=valid] — POST/PUT /api/users/change-password [ID-AUTHZ-0031] | Critical | Untested |
| 32 | `ID-AUTHZ-0032` | Ma trận phân quyền Role theo Endpoint (password-change) [Actor fixture=admin · role=ADMIN · token=valid] — POST/PUT /api/users/change-password [ID-AUTHZ-0032] | Critical | Untested |
| 33 | `ID-AUTHZ-0033` | Ma trận phân quyền Role theo Endpoint (subscription-renew) [Actor fixture=anonymous · role= · token=none] — POST/PUT /api/users/subscription/renew [ID-AUTHZ-0033] | Critical | Untested |
| 34 | `ID-AUTHZ-0034` | Ma trận phân quyền Role theo Endpoint (subscription-renew) [Actor fixture=expired-jwt · role=MEMBER · token=expired] — POST/PUT /api/users/subscription/renew [ID-AUTHZ-0034] | Critical | Untested |
| 35 | `ID-AUTHZ-0035` | Ma trận phân quyền Role theo Endpoint (subscription-renew) [Actor fixture=malformed-jwt · role=MEMBER · token=malformed] — POST/PUT /api/users/subscription/renew [ID-AUTHZ-0035] | Critical | Untested |
| 36 | `ID-AUTHZ-0036` | Ma trận phân quyền Role theo Endpoint (subscription-renew) [Actor fixture=guest · role=GUEST · token=valid] — POST/PUT /api/users/subscription/renew [ID-AUTHZ-0036] | Critical | Untested |
| 37 | `ID-AUTHZ-0037` | Ma trận phân quyền Role theo Endpoint (subscription-renew) [Actor fixture=member-active · role=MEMBER · token=valid] — POST/PUT /api/users/subscription/renew [ID-AUTHZ-0037] | Critical | Untested |
| 38 | `ID-AUTHZ-0038` | Ma trận phân quyền Role theo Endpoint (subscription-renew) [Actor fixture=member-expired · role=MEMBER · token=valid] — POST/PUT /api/users/subscription/renew [ID-AUTHZ-0038] | Critical | Untested |
| 39 | `ID-AUTHZ-0039` | Ma trận phân quyền Role theo Endpoint (subscription-renew) [Actor fixture=chef · role=CHEF · token=valid] — POST/PUT /api/users/subscription/renew [ID-AUTHZ-0039] | Critical | Untested |
| 40 | `ID-AUTHZ-0040` | Ma trận phân quyền Role theo Endpoint (subscription-renew) [Actor fixture=admin · role=ADMIN · token=valid] — POST/PUT /api/users/subscription/renew [ID-AUTHZ-0040] | Critical | Untested |
| 41 | `ID-AUTHZ-0041` | Ma trận phân quyền Role theo Endpoint (admin-users) [Actor fixture=anonymous · role= · token=none] — GET /api/users/admin [ID-AUTHZ-0041] | Critical | Untested |
| 42 | `ID-AUTHZ-0042` | Ma trận phân quyền Role theo Endpoint (admin-users) [Actor fixture=expired-jwt · role=MEMBER · token=expired] — GET /api/users/admin [ID-AUTHZ-0042] | Critical | Untested |
| 43 | `ID-AUTHZ-0043` | Ma trận phân quyền Role theo Endpoint (admin-users) [Actor fixture=malformed-jwt · role=MEMBER · token=malformed] — GET /api/users/admin [ID-AUTHZ-0043] | Critical | Untested |
| 44 | `ID-AUTHZ-0044` | Ma trận phân quyền Role theo Endpoint (admin-users) [Actor fixture=guest · role=GUEST · token=valid] — GET /api/users/admin [ID-AUTHZ-0044] | Critical | Untested |
| 45 | `ID-AUTHZ-0045` | Ma trận phân quyền Role theo Endpoint (admin-users) [Actor fixture=member-active · role=MEMBER · token=valid] — GET /api/users/admin [ID-AUTHZ-0045] | Critical | Untested |
| 46 | `ID-AUTHZ-0046` | Ma trận phân quyền Role theo Endpoint (admin-users) [Actor fixture=member-expired · role=MEMBER · token=valid] — GET /api/users/admin [ID-AUTHZ-0046] | Critical | Untested |
| 47 | `ID-AUTHZ-0047` | Ma trận phân quyền Role theo Endpoint (admin-users) [Actor fixture=chef · role=CHEF · token=valid] — GET /api/users/admin [ID-AUTHZ-0047] | Critical | Untested |
| 48 | `ID-AUTHZ-0048` | Ma trận phân quyền Role theo Endpoint (admin-users) [Actor fixture=admin · role=ADMIN · token=valid] — GET /api/users/admin [ID-AUTHZ-0048] | Critical | Untested |
| 49 | `ID-AUTHZ-0049` | Ma trận phân quyền Role theo Endpoint (admin-revenue) [Actor fixture=anonymous · role= · token=none] — GET /api/users/admin/revenue [ID-AUTHZ-0049] | Critical | Untested |
| 50 | `ID-AUTHZ-0050` | Ma trận phân quyền Role theo Endpoint (admin-revenue) [Actor fixture=expired-jwt · role=MEMBER · token=expired] — GET /api/users/admin/revenue [ID-AUTHZ-0050] | Critical | Untested |
| 51 | `ID-AUTHZ-0051` | Ma trận phân quyền Role theo Endpoint (admin-revenue) [Actor fixture=malformed-jwt · role=MEMBER · token=malformed] — GET /api/users/admin/revenue [ID-AUTHZ-0051] | Critical | Untested |
| 52 | `ID-AUTHZ-0052` | Ma trận phân quyền Role theo Endpoint (admin-revenue) [Actor fixture=guest · role=GUEST · token=valid] — GET /api/users/admin/revenue [ID-AUTHZ-0052] | Critical | Untested |
| 53 | `ID-AUTHZ-0053` | Ma trận phân quyền Role theo Endpoint (admin-revenue) [Actor fixture=member-active · role=MEMBER · token=valid] — GET /api/users/admin/revenue [ID-AUTHZ-0053] | Critical | Untested |
| 54 | `ID-AUTHZ-0054` | Ma trận phân quyền Role theo Endpoint (admin-revenue) [Actor fixture=member-expired · role=MEMBER · token=valid] — GET /api/users/admin/revenue [ID-AUTHZ-0054] | Critical | Untested |
| 55 | `ID-AUTHZ-0055` | Ma trận phân quyền Role theo Endpoint (admin-revenue) [Actor fixture=chef · role=CHEF · token=valid] — GET /api/users/admin/revenue [ID-AUTHZ-0055] | Critical | Untested |
| 56 | `ID-AUTHZ-0056` | Ma trận phân quyền Role theo Endpoint (admin-revenue) [Actor fixture=admin · role=ADMIN · token=valid] — GET /api/users/admin/revenue [ID-AUTHZ-0056] | Critical | Untested |
| 57 | `ID-AUTHZ-0057` | Ma trận phân quyền Role theo Endpoint (chef-revenue) [Actor fixture=anonymous · role= · token=none] — GET /api/users/chef/revenue [ID-AUTHZ-0057] | Critical | Untested |
| 58 | `ID-AUTHZ-0058` | Ma trận phân quyền Role theo Endpoint (chef-revenue) [Actor fixture=expired-jwt · role=MEMBER · token=expired] — GET /api/users/chef/revenue [ID-AUTHZ-0058] | Critical | Untested |
| 59 | `ID-AUTHZ-0059` | Ma trận phân quyền Role theo Endpoint (chef-revenue) [Actor fixture=malformed-jwt · role=MEMBER · token=malformed] — GET /api/users/chef/revenue [ID-AUTHZ-0059] | Critical | Untested |
| 60 | `ID-AUTHZ-0060` | Ma trận phân quyền Role theo Endpoint (chef-revenue) [Actor fixture=guest · role=GUEST · token=valid] — GET /api/users/chef/revenue [ID-AUTHZ-0060] | Critical | Untested |
| 61 | `ID-AUTHZ-0061` | Ma trận phân quyền Role theo Endpoint (chef-revenue) [Actor fixture=member-active · role=MEMBER · token=valid] — GET /api/users/chef/revenue [ID-AUTHZ-0061] | Critical | Untested |
| 62 | `ID-AUTHZ-0062` | Ma trận phân quyền Role theo Endpoint (chef-revenue) [Actor fixture=member-expired · role=MEMBER · token=valid] — GET /api/users/chef/revenue [ID-AUTHZ-0062] | Critical | Untested |
| 63 | `ID-AUTHZ-0063` | Ma trận phân quyền Role theo Endpoint (chef-revenue) [Actor fixture=chef · role=CHEF · token=valid] — GET /api/users/chef/revenue [ID-AUTHZ-0063] | Critical | Untested |
| 64 | `ID-AUTHZ-0064` | Ma trận phân quyền Role theo Endpoint (chef-revenue) [Actor fixture=admin · role=ADMIN · token=valid] — GET /api/users/chef/revenue [ID-AUTHZ-0064] | Critical | Untested |
| 65 | `ID-AUTHZ-0065` | Ma trận phân quyền Role theo Endpoint (role-update) [Actor fixture=anonymous · role= · token=none] — POST/PUT /api/users/admin/2002/role [ID-AUTHZ-0065] | Critical | Untested |
| 66 | `ID-AUTHZ-0066` | Ma trận phân quyền Role theo Endpoint (role-update) [Actor fixture=expired-jwt · role=MEMBER · token=expired] — POST/PUT /api/users/admin/2002/role [ID-AUTHZ-0066] | Critical | Untested |
| 67 | `ID-AUTHZ-0067` | Ma trận phân quyền Role theo Endpoint (role-update) [Actor fixture=malformed-jwt · role=MEMBER · token=malformed] — POST/PUT /api/users/admin/2002/role [ID-AUTHZ-0067] | Critical | Untested |
| 68 | `ID-AUTHZ-0068` | Ma trận phân quyền Role theo Endpoint (role-update) [Actor fixture=guest · role=GUEST · token=valid] — POST/PUT /api/users/admin/2002/role [ID-AUTHZ-0068] | Critical | Untested |
| 69 | `ID-AUTHZ-0069` | Ma trận phân quyền Role theo Endpoint (role-update) [Actor fixture=member-active · role=MEMBER · token=valid] — POST/PUT /api/users/admin/2002/role [ID-AUTHZ-0069] | Critical | Untested |
| 70 | `ID-AUTHZ-0070` | Ma trận phân quyền Role theo Endpoint (role-update) [Actor fixture=member-expired · role=MEMBER · token=valid] — POST/PUT /api/users/admin/2002/role [ID-AUTHZ-0070] | Critical | Untested |
| 71 | `ID-AUTHZ-0071` | Ma trận phân quyền Role theo Endpoint (role-update) [Actor fixture=chef · role=CHEF · token=valid] — POST/PUT /api/users/admin/2002/role [ID-AUTHZ-0071] | Critical | Untested |
| 72 | `ID-AUTHZ-0072` | Ma trận phân quyền Role theo Endpoint (role-update) [Actor fixture=admin · role=ADMIN · token=valid] — POST/PUT /api/users/admin/2002/role [ID-AUTHZ-0072] | Critical | Untested |
| 73 | `ID-AUTHZ-0073` | Ma trận phân quyền Role theo Endpoint (create-chef) [Actor fixture=anonymous · role= · token=none] — POST/PUT /api/users/admin/chefs [ID-AUTHZ-0073] | Critical | Untested |
| 74 | `ID-AUTHZ-0074` | Ma trận phân quyền Role theo Endpoint (create-chef) [Actor fixture=expired-jwt · role=MEMBER · token=expired] — POST/PUT /api/users/admin/chefs [ID-AUTHZ-0074] | Critical | Untested |
| 75 | `ID-AUTHZ-0075` | Ma trận phân quyền Role theo Endpoint (create-chef) [Actor fixture=malformed-jwt · role=MEMBER · token=malformed] — POST/PUT /api/users/admin/chefs [ID-AUTHZ-0075] | Critical | Untested |
| 76 | `ID-AUTHZ-0076` | Ma trận phân quyền Role theo Endpoint (create-chef) [Actor fixture=guest · role=GUEST · token=valid] — POST/PUT /api/users/admin/chefs [ID-AUTHZ-0076] | Critical | Untested |
| 77 | `ID-AUTHZ-0077` | Ma trận phân quyền Role theo Endpoint (create-chef) [Actor fixture=member-active · role=MEMBER · token=valid] — POST/PUT /api/users/admin/chefs [ID-AUTHZ-0077] | Critical | Untested |
| 78 | `ID-AUTHZ-0078` | Ma trận phân quyền Role theo Endpoint (create-chef) [Actor fixture=member-expired · role=MEMBER · token=valid] — POST/PUT /api/users/admin/chefs [ID-AUTHZ-0078] | Critical | Untested |
| 79 | `ID-AUTHZ-0079` | Ma trận phân quyền Role theo Endpoint (create-chef) [Actor fixture=chef · role=CHEF · token=valid] — POST/PUT /api/users/admin/chefs [ID-AUTHZ-0079] | Critical | Untested |
| 80 | `ID-AUTHZ-0080` | Ma trận phân quyền Role theo Endpoint (create-chef) [Actor fixture=admin · role=ADMIN · token=valid] — POST/PUT /api/users/admin/chefs [ID-AUTHZ-0080] | Critical | Untested |
| 81 | `ID-AUTHZ-0081` | Từ chối Bearer JWT không hợp lệ [Test signing key/issuer/audience configured · no action side effects] — tokenVariant=missing-token; endpoint=/api/auth/me [ID-AUTHZ-0081] | Critical | Untested |
| 82 | `ID-AUTHZ-0082` | Từ chối Bearer JWT không hợp lệ [Test signing key/issuer/audience configured · no action side effects] — tokenVariant=missing-token; endpoint=/api/users/profile [ID-AUTHZ-0082] | Critical | Untested |
| 83 | `ID-AUTHZ-0083` | Từ chối Bearer JWT không hợp lệ [Test signing key/issuer/audience configured · no action side effects] — tokenVariant=missing-token; endpoint=/api/users/change-password [ID-AUTHZ-0083] | Critical | Untested |
| 84 | `ID-AUTHZ-0084` | Từ chối Bearer JWT không hợp lệ [Test signing key/issuer/audience configured · no action side effects] — tokenVariant=missing-token; endpoint=/api/users/subscription/renew [ID-AUTHZ-0084] | Critical | Untested |
| 85 | `ID-AUTHZ-0085` | Từ chối Bearer JWT không hợp lệ [Test signing key/issuer/audience configured · no action side effects] — tokenVariant=empty-bearer; endpoint=/api/auth/me [ID-AUTHZ-0085] | Critical | Untested |
| 86 | `ID-AUTHZ-0086` | Từ chối Bearer JWT không hợp lệ [Test signing key/issuer/audience configured · no action side effects] — tokenVariant=empty-bearer; endpoint=/api/users/profile [ID-AUTHZ-0086] | Critical | Untested |
| 87 | `ID-AUTHZ-0087` | Từ chối Bearer JWT không hợp lệ [Test signing key/issuer/audience configured · no action side effects] — tokenVariant=empty-bearer; endpoint=/api/users/change-password [ID-AUTHZ-0087] | Critical | Untested |
| 88 | `ID-AUTHZ-0088` | Từ chối Bearer JWT không hợp lệ [Test signing key/issuer/audience configured · no action side effects] — tokenVariant=empty-bearer; endpoint=/api/users/subscription/renew [ID-AUTHZ-0088] | Critical | Untested |
| 89 | `ID-AUTHZ-0089` | Từ chối Bearer JWT không hợp lệ [Test signing key/issuer/audience configured · no action side effects] — tokenVariant=malformed-token; endpoint=/api/auth/me [ID-AUTHZ-0089] | Critical | Untested |
| 90 | `ID-AUTHZ-0090` | Từ chối Bearer JWT không hợp lệ [Test signing key/issuer/audience configured · no action side effects] — tokenVariant=malformed-token; endpoint=/api/users/profile [ID-AUTHZ-0090] | Critical | Untested |
| 91 | `ID-AUTHZ-0091` | Từ chối Bearer JWT không hợp lệ [Test signing key/issuer/audience configured · no action side effects] — tokenVariant=malformed-token; endpoint=/api/users/change-password [ID-AUTHZ-0091] | Critical | Untested |
| 92 | `ID-AUTHZ-0092` | Từ chối Bearer JWT không hợp lệ [Test signing key/issuer/audience configured · no action side effects] — tokenVariant=malformed-token; endpoint=/api/users/subscription/renew [ID-AUTHZ-0092] | Critical | Untested |
| 93 | `ID-AUTHZ-0093` | Từ chối Bearer JWT không hợp lệ [Test signing key/issuer/audience configured · no action side effects] — tokenVariant=bad-signature; endpoint=/api/auth/me [ID-AUTHZ-0093] | Critical | Untested |
| 94 | `ID-AUTHZ-0094` | Từ chối Bearer JWT không hợp lệ [Test signing key/issuer/audience configured · no action side effects] — tokenVariant=bad-signature; endpoint=/api/users/profile [ID-AUTHZ-0094] | Critical | Untested |
| 95 | `ID-AUTHZ-0095` | Từ chối Bearer JWT không hợp lệ [Test signing key/issuer/audience configured · no action side effects] — tokenVariant=bad-signature; endpoint=/api/users/change-password [ID-AUTHZ-0095] | Critical | Untested |
| 96 | `ID-AUTHZ-0096` | Từ chối Bearer JWT không hợp lệ [Test signing key/issuer/audience configured · no action side effects] — tokenVariant=bad-signature; endpoint=/api/users/subscription/renew [ID-AUTHZ-0096] | Critical | Untested |
| 97 | `ID-AUTHZ-0097` | Từ chối Bearer JWT không hợp lệ [Test signing key/issuer/audience configured · no action side effects] — tokenVariant=wrong-issuer; endpoint=/api/auth/me [ID-AUTHZ-0097] | Critical | Untested |
| 98 | `ID-AUTHZ-0098` | Từ chối Bearer JWT không hợp lệ [Test signing key/issuer/audience configured · no action side effects] — tokenVariant=wrong-issuer; endpoint=/api/users/profile [ID-AUTHZ-0098] | Critical | Untested |
| 99 | `ID-AUTHZ-0099` | Từ chối Bearer JWT không hợp lệ [Test signing key/issuer/audience configured · no action side effects] — tokenVariant=wrong-issuer; endpoint=/api/users/change-password [ID-AUTHZ-0099] | Critical | Untested |
| 100 | `ID-AUTHZ-0100` | Từ chối Bearer JWT không hợp lệ [Test signing key/issuer/audience configured · no action side effects] — tokenVariant=wrong-issuer; endpoint=/api/users/subscription/renew [ID-AUTHZ-0100] | Critical | Untested |
| 101 | `ID-AUTHZ-0101` | Từ chối Bearer JWT không hợp lệ [Test signing key/issuer/audience configured · no action side effects] — tokenVariant=wrong-audience; endpoint=/api/auth/me [ID-AUTHZ-0101] | Critical | Untested |
| 102 | `ID-AUTHZ-0102` | Từ chối Bearer JWT không hợp lệ [Test signing key/issuer/audience configured · no action side effects] — tokenVariant=wrong-audience; endpoint=/api/users/profile [ID-AUTHZ-0102] | Critical | Untested |
| 103 | `ID-AUTHZ-0103` | Từ chối Bearer JWT không hợp lệ [Test signing key/issuer/audience configured · no action side effects] — tokenVariant=wrong-audience; endpoint=/api/users/change-password [ID-AUTHZ-0103] | Critical | Untested |
| 104 | `ID-AUTHZ-0104` | Từ chối Bearer JWT không hợp lệ [Test signing key/issuer/audience configured · no action side effects] — tokenVariant=wrong-audience; endpoint=/api/users/subscription/renew [ID-AUTHZ-0104] | Critical | Untested |
| 105 | `ID-AUTHZ-0105` | Từ chối Bearer JWT không hợp lệ [Test signing key/issuer/audience configured · no action side effects] — tokenVariant=expired-token; endpoint=/api/auth/me [ID-AUTHZ-0105] | Critical | Untested |
| 106 | `ID-AUTHZ-0106` | Từ chối Bearer JWT không hợp lệ [Test signing key/issuer/audience configured · no action side effects] — tokenVariant=expired-token; endpoint=/api/users/profile [ID-AUTHZ-0106] | Critical | Untested |
| 107 | `ID-AUTHZ-0107` | Từ chối Bearer JWT không hợp lệ [Test signing key/issuer/audience configured · no action side effects] — tokenVariant=expired-token; endpoint=/api/users/change-password [ID-AUTHZ-0107] | Critical | Untested |
| 108 | `ID-AUTHZ-0108` | Từ chối Bearer JWT không hợp lệ [Test signing key/issuer/audience configured · no action side effects] — tokenVariant=expired-token; endpoint=/api/users/subscription/renew [ID-AUTHZ-0108] | Critical | Untested |
| 109 | `ID-AUTHZ-0109` | Từ chối Bearer JWT không hợp lệ [Test signing key/issuer/audience configured · no action side effects] — tokenVariant=not-yet-valid; endpoint=/api/auth/me [ID-AUTHZ-0109] | Critical | Untested |
| 110 | `ID-AUTHZ-0110` | Từ chối Bearer JWT không hợp lệ [Test signing key/issuer/audience configured · no action side effects] — tokenVariant=not-yet-valid; endpoint=/api/users/profile [ID-AUTHZ-0110] | Critical | Untested |
| 111 | `ID-AUTHZ-0111` | Từ chối Bearer JWT không hợp lệ [Test signing key/issuer/audience configured · no action side effects] — tokenVariant=not-yet-valid; endpoint=/api/users/change-password [ID-AUTHZ-0111] | Critical | Untested |
| 112 | `ID-AUTHZ-0112` | Từ chối Bearer JWT không hợp lệ [Test signing key/issuer/audience configured · no action side effects] — tokenVariant=not-yet-valid; endpoint=/api/users/subscription/renew [ID-AUTHZ-0112] | Critical | Untested |
| 113 | `ID-AUTHZ-0113` | Từ chối Bearer JWT không hợp lệ [Test signing key/issuer/audience configured · no action side effects] — tokenVariant=alg-none; endpoint=/api/auth/me [ID-AUTHZ-0113] | Critical | Untested |
| 114 | `ID-AUTHZ-0114` | Từ chối Bearer JWT không hợp lệ [Test signing key/issuer/audience configured · no action side effects] — tokenVariant=alg-none; endpoint=/api/users/profile [ID-AUTHZ-0114] | Critical | Untested |
| 115 | `ID-AUTHZ-0115` | Từ chối Bearer JWT không hợp lệ [Test signing key/issuer/audience configured · no action side effects] — tokenVariant=alg-none; endpoint=/api/users/change-password [ID-AUTHZ-0115] | Critical | Untested |
| 116 | `ID-AUTHZ-0116` | Từ chối Bearer JWT không hợp lệ [Test signing key/issuer/audience configured · no action side effects] — tokenVariant=alg-none; endpoint=/api/users/subscription/renew [ID-AUTHZ-0116] | Critical | Untested |
| 117 | `ID-AUTHZ-0117` | Từ chối Bearer JWT không hợp lệ [Test signing key/issuer/audience configured · no action side effects] — tokenVariant=oversized-token; endpoint=/api/auth/me [ID-AUTHZ-0117] | Critical | Untested |
| 118 | `ID-AUTHZ-0118` | Từ chối Bearer JWT không hợp lệ [Test signing key/issuer/audience configured · no action side effects] — tokenVariant=oversized-token; endpoint=/api/users/profile [ID-AUTHZ-0118] | Critical | Untested |
| 119 | `ID-AUTHZ-0119` | Từ chối Bearer JWT không hợp lệ [Test signing key/issuer/audience configured · no action side effects] — tokenVariant=oversized-token; endpoint=/api/users/change-password [ID-AUTHZ-0119] | Critical | Untested |
| 120 | `ID-AUTHZ-0120` | Từ chối Bearer JWT không hợp lệ [Test signing key/issuer/audience configured · no action side effects] — tokenVariant=oversized-token; endpoint=/api/users/subscription/renew [ID-AUTHZ-0120] | Critical | Untested |
| 121 | `ID-AUTHZ-0121` | Từ chối Bearer JWT không hợp lệ [Test signing key/issuer/audience configured · no action side effects] — tokenVariant=duplicate-role-claims; endpoint=/api/auth/me [ID-AUTHZ-0121] | Critical | Untested |
| 122 | `ID-AUTHZ-0122` | Từ chối Bearer JWT không hợp lệ [Test signing key/issuer/audience configured · no action side effects] — tokenVariant=duplicate-role-claims; endpoint=/api/users/profile [ID-AUTHZ-0122] | Critical | Untested |
| 123 | `ID-AUTHZ-0123` | Từ chối Bearer JWT không hợp lệ [Test signing key/issuer/audience configured · no action side effects] — tokenVariant=duplicate-role-claims; endpoint=/api/users/change-password [ID-AUTHZ-0123] | Critical | Untested |
| 124 | `ID-AUTHZ-0124` | Từ chối Bearer JWT không hợp lệ [Test signing key/issuer/audience configured · no action side effects] — tokenVariant=duplicate-role-claims; endpoint=/api/users/subscription/renew [ID-AUTHZ-0124] | Critical | Untested |
| 125 | `ID-AUTHZ-0125` | Từ chối Bearer JWT không hợp lệ [Test signing key/issuer/audience configured · no action side effects] — tokenVariant=invalid-base64-segment; endpoint=/api/auth/me [ID-AUTHZ-0125] | Critical | Untested |
| 126 | `ID-AUTHZ-0126` | Từ chối Bearer JWT không hợp lệ [Test signing key/issuer/audience configured · no action side effects] — tokenVariant=invalid-base64-segment; endpoint=/api/users/profile [ID-AUTHZ-0126] | Critical | Untested |
| 127 | `ID-AUTHZ-0127` | Từ chối Bearer JWT không hợp lệ [Test signing key/issuer/audience configured · no action side effects] — tokenVariant=invalid-base64-segment; endpoint=/api/users/change-password [ID-AUTHZ-0127] | Critical | Untested |
| 128 | `ID-AUTHZ-0128` | Từ chối Bearer JWT không hợp lệ [Test signing key/issuer/audience configured · no action side effects] — tokenVariant=invalid-base64-segment; endpoint=/api/users/subscription/renew [ID-AUTHZ-0128] | Critical | Untested |
| 129 | `ID-AUTHZ-0129` | Toàn vẹn JWT Claims & chống giả mạo Header [JWT is signed by test key · vary only named claim/header] — claimVariant=missing-nameidentifier; endpointContext=auth-me [ID-AUTHZ-0129] | Critical | Untested |
| 130 | `ID-AUTHZ-0130` | Toàn vẹn JWT Claims & chống giả mạo Header [JWT is signed by test key · vary only named claim/header] — claimVariant=missing-nameidentifier; endpointContext=profile-get [ID-AUTHZ-0130] | Critical | Untested |
| 131 | `ID-AUTHZ-0131` | Toàn vẹn JWT Claims & chống giả mạo Header [JWT is signed by test key · vary only named claim/header] — claimVariant=missing-nameidentifier; endpointContext=admin-list [ID-AUTHZ-0131] | Critical | Untested |
| 132 | `ID-AUTHZ-0132` | Toàn vẹn JWT Claims & chống giả mạo Header [JWT is signed by test key · vary only named claim/header] — claimVariant=missing-nameidentifier; endpointContext=chef-revenue [ID-AUTHZ-0132] | Critical | Untested |
| 133 | `ID-AUTHZ-0133` | Toàn vẹn JWT Claims & chống giả mạo Header [JWT is signed by test key · vary only named claim/header] — claimVariant=nonnumeric-nameidentifier; endpointContext=auth-me [ID-AUTHZ-0133] | Critical | Untested |
| 134 | `ID-AUTHZ-0134` | Toàn vẹn JWT Claims & chống giả mạo Header [JWT is signed by test key · vary only named claim/header] — claimVariant=nonnumeric-nameidentifier; endpointContext=profile-get [ID-AUTHZ-0134] | Critical | Untested |
| 135 | `ID-AUTHZ-0135` | Toàn vẹn JWT Claims & chống giả mạo Header [JWT is signed by test key · vary only named claim/header] — claimVariant=nonnumeric-nameidentifier; endpointContext=admin-list [ID-AUTHZ-0135] | Critical | Untested |
| 136 | `ID-AUTHZ-0136` | Toàn vẹn JWT Claims & chống giả mạo Header [JWT is signed by test key · vary only named claim/header] — claimVariant=nonnumeric-nameidentifier; endpointContext=chef-revenue [ID-AUTHZ-0136] | Critical | Untested |
| 137 | `ID-AUTHZ-0137` | Toàn vẹn JWT Claims & chống giả mạo Header [JWT is signed by test key · vary only named claim/header] — claimVariant=zero-nameidentifier; endpointContext=auth-me [ID-AUTHZ-0137] | Critical | Untested |
| 138 | `ID-AUTHZ-0138` | Toàn vẹn JWT Claims & chống giả mạo Header [JWT is signed by test key · vary only named claim/header] — claimVariant=zero-nameidentifier; endpointContext=profile-get [ID-AUTHZ-0138] | Critical | Untested |
| 139 | `ID-AUTHZ-0139` | Toàn vẹn JWT Claims & chống giả mạo Header [JWT is signed by test key · vary only named claim/header] — claimVariant=zero-nameidentifier; endpointContext=admin-list [ID-AUTHZ-0139] | Critical | Untested |
| 140 | `ID-AUTHZ-0140` | Toàn vẹn JWT Claims & chống giả mạo Header [JWT is signed by test key · vary only named claim/header] — claimVariant=zero-nameidentifier; endpointContext=chef-revenue [ID-AUTHZ-0140] | Critical | Untested |
| 141 | `ID-AUTHZ-0141` | Toàn vẹn JWT Claims & chống giả mạo Header [JWT is signed by test key · vary only named claim/header] — claimVariant=negative-nameidentifier; endpointContext=auth-me [ID-AUTHZ-0141] | Critical | Untested |
| 142 | `ID-AUTHZ-0142` | Toàn vẹn JWT Claims & chống giả mạo Header [JWT is signed by test key · vary only named claim/header] — claimVariant=negative-nameidentifier; endpointContext=profile-get [ID-AUTHZ-0142] | Critical | Untested |
| 143 | `ID-AUTHZ-0143` | Toàn vẹn JWT Claims & chống giả mạo Header [JWT is signed by test key · vary only named claim/header] — claimVariant=negative-nameidentifier; endpointContext=admin-list [ID-AUTHZ-0143] | Critical | Untested |
| 144 | `ID-AUTHZ-0144` | Toàn vẹn JWT Claims & chống giả mạo Header [JWT is signed by test key · vary only named claim/header] — claimVariant=negative-nameidentifier; endpointContext=chef-revenue [ID-AUTHZ-0144] | Critical | Untested |
| 145 | `ID-AUTHZ-0145` | Toàn vẹn JWT Claims & chống giả mạo Header [JWT is signed by test key · vary only named claim/header] — claimVariant=missing-role; endpointContext=auth-me [ID-AUTHZ-0145] | Critical | Untested |
| 146 | `ID-AUTHZ-0146` | Toàn vẹn JWT Claims & chống giả mạo Header [JWT is signed by test key · vary only named claim/header] — claimVariant=missing-role; endpointContext=profile-get [ID-AUTHZ-0146] | Critical | Untested |
| 147 | `ID-AUTHZ-0147` | Toàn vẹn JWT Claims & chống giả mạo Header [JWT is signed by test key · vary only named claim/header] — claimVariant=missing-role; endpointContext=admin-list [ID-AUTHZ-0147] | Critical | Untested |
| 148 | `ID-AUTHZ-0148` | Toàn vẹn JWT Claims & chống giả mạo Header [JWT is signed by test key · vary only named claim/header] — claimVariant=missing-role; endpointContext=chef-revenue [ID-AUTHZ-0148] | Critical | Untested |
| 149 | `ID-AUTHZ-0149` | Toàn vẹn JWT Claims & chống giả mạo Header [JWT is signed by test key · vary only named claim/header] — claimVariant=unknown-role; endpointContext=auth-me [ID-AUTHZ-0149] | Critical | Untested |
| 150 | `ID-AUTHZ-0150` | Toàn vẹn JWT Claims & chống giả mạo Header [JWT is signed by test key · vary only named claim/header] — claimVariant=unknown-role; endpointContext=profile-get [ID-AUTHZ-0150] | Critical | Untested |
| 151 | `ID-AUTHZ-0151` | Toàn vẹn JWT Claims & chống giả mạo Header [JWT is signed by test key · vary only named claim/header] — claimVariant=unknown-role; endpointContext=admin-list [ID-AUTHZ-0151] | Critical | Untested |
| 152 | `ID-AUTHZ-0152` | Toàn vẹn JWT Claims & chống giả mạo Header [JWT is signed by test key · vary only named claim/header] — claimVariant=unknown-role; endpointContext=chef-revenue [ID-AUTHZ-0152] | Critical | Untested |
| 153 | `ID-AUTHZ-0153` | Toàn vẹn JWT Claims & chống giả mạo Header [JWT is signed by test key · vary only named claim/header] — claimVariant=member-role; endpointContext=auth-me [ID-AUTHZ-0153] | Critical | Untested |
| 154 | `ID-AUTHZ-0154` | Toàn vẹn JWT Claims & chống giả mạo Header [JWT is signed by test key · vary only named claim/header] — claimVariant=member-role; endpointContext=profile-get [ID-AUTHZ-0154] | Critical | Untested |
| 155 | `ID-AUTHZ-0155` | Toàn vẹn JWT Claims & chống giả mạo Header [JWT is signed by test key · vary only named claim/header] — claimVariant=member-role; endpointContext=admin-list [ID-AUTHZ-0155] | Critical | Untested |
| 156 | `ID-AUTHZ-0156` | Toàn vẹn JWT Claims & chống giả mạo Header [JWT is signed by test key · vary only named claim/header] — claimVariant=member-role; endpointContext=chef-revenue [ID-AUTHZ-0156] | Critical | Untested |
| 157 | `ID-AUTHZ-0157` | Toàn vẹn JWT Claims & chống giả mạo Header [JWT is signed by test key · vary only named claim/header] — claimVariant=chef-role; endpointContext=auth-me [ID-AUTHZ-0157] | Critical | Untested |
| 158 | `ID-AUTHZ-0158` | Toàn vẹn JWT Claims & chống giả mạo Header [JWT is signed by test key · vary only named claim/header] — claimVariant=chef-role; endpointContext=profile-get [ID-AUTHZ-0158] | Critical | Untested |
| 159 | `ID-AUTHZ-0159` | Toàn vẹn JWT Claims & chống giả mạo Header [JWT is signed by test key · vary only named claim/header] — claimVariant=chef-role; endpointContext=admin-list [ID-AUTHZ-0159] | Critical | Untested |
| 160 | `ID-AUTHZ-0160` | Toàn vẹn JWT Claims & chống giả mạo Header [JWT is signed by test key · vary only named claim/header] — claimVariant=chef-role; endpointContext=chef-revenue [ID-AUTHZ-0160] | Critical | Untested |
| 161 | `ID-AUTHZ-0161` | Toàn vẹn JWT Claims & chống giả mạo Header [JWT is signed by test key · vary only named claim/header] — claimVariant=admin-role; endpointContext=auth-me [ID-AUTHZ-0161] | Critical | Untested |
| 162 | `ID-AUTHZ-0162` | Toàn vẹn JWT Claims & chống giả mạo Header [JWT is signed by test key · vary only named claim/header] — claimVariant=admin-role; endpointContext=profile-get [ID-AUTHZ-0162] | Critical | Untested |
| 163 | `ID-AUTHZ-0163` | Toàn vẹn JWT Claims & chống giả mạo Header [JWT is signed by test key · vary only named claim/header] — claimVariant=admin-role; endpointContext=admin-list [ID-AUTHZ-0163] | Critical | Untested |
| 164 | `ID-AUTHZ-0164` | Toàn vẹn JWT Claims & chống giả mạo Header [JWT is signed by test key · vary only named claim/header] — claimVariant=admin-role; endpointContext=chef-revenue [ID-AUTHZ-0164] | Critical | Untested |
| 165 | `ID-AUTHZ-0165` | Toàn vẹn JWT Claims & chống giả mạo Header [JWT is signed by test key · vary only named claim/header] — claimVariant=forged-X-User-Role; endpointContext=auth-me [ID-AUTHZ-0165] | Critical | Untested |
| 166 | `ID-AUTHZ-0166` | Toàn vẹn JWT Claims & chống giả mạo Header [JWT is signed by test key · vary only named claim/header] — claimVariant=forged-X-User-Role; endpointContext=profile-get [ID-AUTHZ-0166] | Critical | Untested |
| 167 | `ID-AUTHZ-0167` | Toàn vẹn JWT Claims & chống giả mạo Header [JWT is signed by test key · vary only named claim/header] — claimVariant=forged-X-User-Role; endpointContext=admin-list [ID-AUTHZ-0167] | Critical | Untested |
| 168 | `ID-AUTHZ-0168` | Toàn vẹn JWT Claims & chống giả mạo Header [JWT is signed by test key · vary only named claim/header] — claimVariant=forged-X-User-Role; endpointContext=chef-revenue [ID-AUTHZ-0168] | Critical | Untested |
| 169 | `ID-AUTHZ-0169` | Toàn vẹn JWT Claims & chống giả mạo Header [JWT is signed by test key · vary only named claim/header] — claimVariant=forged-X-User-Id; endpointContext=auth-me [ID-AUTHZ-0169] | Critical | Untested |
| 170 | `ID-AUTHZ-0170` | Toàn vẹn JWT Claims & chống giả mạo Header [JWT is signed by test key · vary only named claim/header] — claimVariant=forged-X-User-Id; endpointContext=profile-get [ID-AUTHZ-0170] | Critical | Untested |
| 171 | `ID-AUTHZ-0171` | Toàn vẹn JWT Claims & chống giả mạo Header [JWT is signed by test key · vary only named claim/header] — claimVariant=forged-X-User-Id; endpointContext=admin-list [ID-AUTHZ-0171] | Critical | Untested |
| 172 | `ID-AUTHZ-0172` | Toàn vẹn JWT Claims & chống giả mạo Header [JWT is signed by test key · vary only named claim/header] — claimVariant=forged-X-User-Id; endpointContext=chef-revenue [ID-AUTHZ-0172] | Critical | Untested |
| 173 | `ID-AUTHZ-0173` | Toàn vẹn JWT Claims & chống giả mạo Header [JWT is signed by test key · vary only named claim/header] — claimVariant=stale-admin-after-downgrade; endpointContext=auth-me [ID-AUTHZ-0173] | Critical | Untested |
| 174 | `ID-AUTHZ-0174` | Toàn vẹn JWT Claims & chống giả mạo Header [JWT is signed by test key · vary only named claim/header] — claimVariant=stale-admin-after-downgrade; endpointContext=profile-get [ID-AUTHZ-0174] | Critical | Untested |
| 175 | `ID-AUTHZ-0175` | Toàn vẹn JWT Claims & chống giả mạo Header [JWT is signed by test key · vary only named claim/header] — claimVariant=stale-admin-after-downgrade; endpointContext=admin-list [ID-AUTHZ-0175] | Critical | Untested |
| 176 | `ID-AUTHZ-0176` | Toàn vẹn JWT Claims & chống giả mạo Header [JWT is signed by test key · vary only named claim/header] — claimVariant=stale-admin-after-downgrade; endpointContext=chef-revenue [ID-AUTHZ-0176] | Critical | Untested |
| 177 | `ID-AUTHZ-0177` | Toàn vẹn JWT Claims & chống giả mạo Header [JWT is signed by test key · vary only named claim/header] — claimVariant=email-claim-mismatch; endpointContext=auth-me [ID-AUTHZ-0177] | Critical | Untested |
| 178 | `ID-AUTHZ-0178` | Toàn vẹn JWT Claims & chống giả mạo Header [JWT is signed by test key · vary only named claim/header] — claimVariant=email-claim-mismatch; endpointContext=profile-get [ID-AUTHZ-0178] | Critical | Untested |
| 179 | `ID-AUTHZ-0179` | Toàn vẹn JWT Claims & chống giả mạo Header [JWT is signed by test key · vary only named claim/header] — claimVariant=email-claim-mismatch; endpointContext=admin-list [ID-AUTHZ-0179] | Critical | Untested |
| 180 | `ID-AUTHZ-0180` | Toàn vẹn JWT Claims & chống giả mạo Header [JWT is signed by test key · vary only named claim/header] — claimVariant=email-claim-mismatch; endpointContext=chef-revenue [ID-AUTHZ-0180] | Critical | Untested |

## Chi tiết test case (đủ 14 phần tử)

### 1. ID-AUTHZ-0001 — Ma trận phân quyền Role theo Endpoint (auth-me) [Actor fixture=anonymous · role= · token=none] — GET /api/auth/me [ID-AUTHZ-0001]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 1 |
| 2 | **ID/Mã kiểm thử** | ID-AUTHZ-0001 |
| 3 | **Tên kiểm thử** | Ma trận phân quyền Role theo Endpoint (auth-me) [Actor fixture=anonymous · role= · token=none] — GET /api/auth/me [ID-AUTHZ-0001] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Endpoint role matrix' khi 'auth-me' bằng dữ liệu 'GET /api/auth/me'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Actor fixture=anonymous; role=; token=none; valid endpoint body |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: GET /api/auth/me; principal/claims from Preconditions; body only if named in TestData. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: auth-me: Actor fixture=anonymous · role= · token=none — GET /api/auth/me]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: Actor fixture=anonymous · role= · token=none] Fixture values: Actor fixture=anonymous; role=; token=none; valid endpoint body; case input: GET /api/auth/me; request/action: GET /api/auth/me; principal/claims from Preconditions; body only if named in TestData |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 401. Đối chiếu status theo principal/role; route bị từ chối không được gọi service hoặc thay đổi DB. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: 401; action not executed [Đối chiếu cho biến thể: auth-me: Actor fixture=anonymous · role= · token=none — GET /api/auth/me] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: AuthController; UsersController role attributes; AppConstants.RoleGroups. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 2. ID-AUTHZ-0002 — Ma trận phân quyền Role theo Endpoint (auth-me) [Actor fixture=expired-jwt · role=MEMBER · token=expired] — GET /api/auth/me [ID-AUTHZ-0002]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 2 |
| 2 | **ID/Mã kiểm thử** | ID-AUTHZ-0002 |
| 3 | **Tên kiểm thử** | Ma trận phân quyền Role theo Endpoint (auth-me) [Actor fixture=expired-jwt · role=MEMBER · token=expired] — GET /api/auth/me [ID-AUTHZ-0002] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Endpoint role matrix' khi 'auth-me' bằng dữ liệu 'GET /api/auth/me'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Actor fixture=expired-jwt; role=MEMBER; token=expired; valid endpoint body |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: GET /api/auth/me; principal/claims from Preconditions; body only if named in TestData. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: auth-me: Actor fixture=expired-jwt · role=MEMBER · token=expired — GET /api/auth/me]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: Actor fixture=expired-jwt · role=MEMBER · token=expired] Fixture values: Actor fixture=expired-jwt; role=MEMBER; token=expired; valid endpoint body; case input: GET /api/auth/me; request/action: GET /api/auth/me; principal/claims from Preconditions; body only if named in TestData |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 401. Đối chiếu status theo principal/role; route bị từ chối không được gọi service hoặc thay đổi DB. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: 401; action not executed [Đối chiếu cho biến thể: auth-me: Actor fixture=expired-jwt · role=MEMBER · token=expired — GET /api/auth/me] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: AuthController; UsersController role attributes; AppConstants.RoleGroups. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 3. ID-AUTHZ-0003 — Ma trận phân quyền Role theo Endpoint (auth-me) [Actor fixture=malformed-jwt · role=MEMBER · token=malformed] — GET /api/auth/me [ID-AUTHZ-0003]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 3 |
| 2 | **ID/Mã kiểm thử** | ID-AUTHZ-0003 |
| 3 | **Tên kiểm thử** | Ma trận phân quyền Role theo Endpoint (auth-me) [Actor fixture=malformed-jwt · role=MEMBER · token=malformed] — GET /api/auth/me [ID-AUTHZ-0003] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Endpoint role matrix' khi 'auth-me' bằng dữ liệu 'GET /api/auth/me'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Actor fixture=malformed-jwt; role=MEMBER; token=malformed; valid endpoint body |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: GET /api/auth/me; principal/claims from Preconditions; body only if named in TestData. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: auth-me: Actor fixture=malformed-jwt · role=MEMBER · token=malformed — GET /api/auth/me]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: Actor fixture=malformed-jwt · role=MEMBER · token=malformed] Fixture values: Actor fixture=malformed-jwt; role=MEMBER; token=malformed; valid endpoint body; case input: GET /api/auth/me; request/action: GET /api/auth/me; principal/claims from Preconditions; body only if named in TestData |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 401. Đối chiếu status theo principal/role; route bị từ chối không được gọi service hoặc thay đổi DB. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: 401; action not executed [Đối chiếu cho biến thể: auth-me: Actor fixture=malformed-jwt · role=MEMBER · token=malformed — GET /api/auth/me] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: AuthController; UsersController role attributes; AppConstants.RoleGroups. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 4. ID-AUTHZ-0004 — Ma trận phân quyền Role theo Endpoint (auth-me) [Actor fixture=guest · role=GUEST · token=valid] — GET /api/auth/me [ID-AUTHZ-0004]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 4 |
| 2 | **ID/Mã kiểm thử** | ID-AUTHZ-0004 |
| 3 | **Tên kiểm thử** | Ma trận phân quyền Role theo Endpoint (auth-me) [Actor fixture=guest · role=GUEST · token=valid] — GET /api/auth/me [ID-AUTHZ-0004] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Endpoint role matrix' khi 'auth-me' bằng dữ liệu 'GET /api/auth/me'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Actor fixture=guest; role=GUEST; token=valid; valid endpoint body |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: GET /api/auth/me; principal/claims from Preconditions; body only if named in TestData. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: auth-me: Actor fixture=guest · role=GUEST · token=valid — GET /api/auth/me]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: Actor fixture=guest · role=GUEST · token=valid] Fixture values: Actor fixture=guest; role=GUEST; token=valid; valid endpoint body; case input: GET /api/auth/me; request/action: GET /api/auth/me; principal/claims from Preconditions; body only if named in TestData |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 403. Đối chiếu status theo principal/role; route bị từ chối không được gọi service hoặc thay đổi DB. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: 403; role is not in authenticated roles [Đối chiếu cho biến thể: auth-me: Actor fixture=guest · role=GUEST · token=valid — GET /api/auth/me] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: AuthController; UsersController role attributes; AppConstants.RoleGroups. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 5. ID-AUTHZ-0005 — Ma trận phân quyền Role theo Endpoint (auth-me) [Actor fixture=member-active · role=MEMBER · token=valid] — GET /api/auth/me [ID-AUTHZ-0005]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 5 |
| 2 | **ID/Mã kiểm thử** | ID-AUTHZ-0005 |
| 3 | **Tên kiểm thử** | Ma trận phân quyền Role theo Endpoint (auth-me) [Actor fixture=member-active · role=MEMBER · token=valid] — GET /api/auth/me [ID-AUTHZ-0005] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Endpoint role matrix' khi 'auth-me' bằng dữ liệu 'GET /api/auth/me'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Actor fixture=member-active; role=MEMBER; token=valid; valid endpoint body |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: GET /api/auth/me; principal/claims from Preconditions; body only if named in TestData. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: auth-me: Actor fixture=member-active · role=MEMBER · token=valid — GET /api/auth/me]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: Actor fixture=member-active · role=MEMBER · token=valid] Fixture values: Actor fixture=member-active; role=MEMBER; token=valid; valid endpoint body; case input: GET /api/auth/me; request/action: GET /api/auth/me; principal/claims from Preconditions; body only if named in TestData |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 200. Đối chiếu status theo principal/role; route bị từ chối không được gọi service hoặc thay đổi DB. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: 200; action executes as token subject [Đối chiếu cho biến thể: auth-me: Actor fixture=member-active · role=MEMBER · token=valid — GET /api/auth/me] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: AuthController; UsersController role attributes; AppConstants.RoleGroups. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 6. ID-AUTHZ-0006 — Ma trận phân quyền Role theo Endpoint (auth-me) [Actor fixture=member-expired · role=MEMBER · token=valid] — GET /api/auth/me [ID-AUTHZ-0006]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 6 |
| 2 | **ID/Mã kiểm thử** | ID-AUTHZ-0006 |
| 3 | **Tên kiểm thử** | Ma trận phân quyền Role theo Endpoint (auth-me) [Actor fixture=member-expired · role=MEMBER · token=valid] — GET /api/auth/me [ID-AUTHZ-0006] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Endpoint role matrix' khi 'auth-me' bằng dữ liệu 'GET /api/auth/me'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Actor fixture=member-expired; role=MEMBER; token=valid; valid endpoint body |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: GET /api/auth/me; principal/claims from Preconditions; body only if named in TestData. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: auth-me: Actor fixture=member-expired · role=MEMBER · token=valid — GET /api/auth/me]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: Actor fixture=member-expired · role=MEMBER · token=valid] Fixture values: Actor fixture=member-expired; role=MEMBER; token=valid; valid endpoint body; case input: GET /api/auth/me; request/action: GET /api/auth/me; principal/claims from Preconditions; body only if named in TestData |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 200. Đối chiếu status theo principal/role; route bị từ chối không được gọi service hoặc thay đổi DB. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: 200; action executes as token subject [Đối chiếu cho biến thể: auth-me: Actor fixture=member-expired · role=MEMBER · token=valid — GET /api/auth/me] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: AuthController; UsersController role attributes; AppConstants.RoleGroups. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 7. ID-AUTHZ-0007 — Ma trận phân quyền Role theo Endpoint (auth-me) [Actor fixture=chef · role=CHEF · token=valid] — GET /api/auth/me [ID-AUTHZ-0007]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 7 |
| 2 | **ID/Mã kiểm thử** | ID-AUTHZ-0007 |
| 3 | **Tên kiểm thử** | Ma trận phân quyền Role theo Endpoint (auth-me) [Actor fixture=chef · role=CHEF · token=valid] — GET /api/auth/me [ID-AUTHZ-0007] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Endpoint role matrix' khi 'auth-me' bằng dữ liệu 'GET /api/auth/me'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Actor fixture=chef; role=CHEF; token=valid; valid endpoint body |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: GET /api/auth/me; principal/claims from Preconditions; body only if named in TestData. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: auth-me: Actor fixture=chef · role=CHEF · token=valid — GET /api/auth/me]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: Actor fixture=chef · role=CHEF · token=valid] Fixture values: Actor fixture=chef; role=CHEF; token=valid; valid endpoint body; case input: GET /api/auth/me; request/action: GET /api/auth/me; principal/claims from Preconditions; body only if named in TestData |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 200. Đối chiếu status theo principal/role; route bị từ chối không được gọi service hoặc thay đổi DB. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: 200; action executes as token subject [Đối chiếu cho biến thể: auth-me: Actor fixture=chef · role=CHEF · token=valid — GET /api/auth/me] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: AuthController; UsersController role attributes; AppConstants.RoleGroups. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 8. ID-AUTHZ-0008 — Ma trận phân quyền Role theo Endpoint (auth-me) [Actor fixture=admin · role=ADMIN · token=valid] — GET /api/auth/me [ID-AUTHZ-0008]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 8 |
| 2 | **ID/Mã kiểm thử** | ID-AUTHZ-0008 |
| 3 | **Tên kiểm thử** | Ma trận phân quyền Role theo Endpoint (auth-me) [Actor fixture=admin · role=ADMIN · token=valid] — GET /api/auth/me [ID-AUTHZ-0008] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Endpoint role matrix' khi 'auth-me' bằng dữ liệu 'GET /api/auth/me'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Actor fixture=admin; role=ADMIN; token=valid; valid endpoint body |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: GET /api/auth/me; principal/claims from Preconditions; body only if named in TestData. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: auth-me: Actor fixture=admin · role=ADMIN · token=valid — GET /api/auth/me]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: Actor fixture=admin · role=ADMIN · token=valid] Fixture values: Actor fixture=admin; role=ADMIN; token=valid; valid endpoint body; case input: GET /api/auth/me; request/action: GET /api/auth/me; principal/claims from Preconditions; body only if named in TestData |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 200. Đối chiếu status theo principal/role; route bị từ chối không được gọi service hoặc thay đổi DB. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: 200; action executes as token subject [Đối chiếu cho biến thể: auth-me: Actor fixture=admin · role=ADMIN · token=valid — GET /api/auth/me] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: AuthController; UsersController role attributes; AppConstants.RoleGroups. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 9. ID-AUTHZ-0009 — Ma trận phân quyền Role theo Endpoint (profile-get) [Actor fixture=anonymous · role= · token=none] — GET /api/users/profile [ID-AUTHZ-0009]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 9 |
| 2 | **ID/Mã kiểm thử** | ID-AUTHZ-0009 |
| 3 | **Tên kiểm thử** | Ma trận phân quyền Role theo Endpoint (profile-get) [Actor fixture=anonymous · role= · token=none] — GET /api/users/profile [ID-AUTHZ-0009] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Endpoint role matrix' khi 'profile-get' bằng dữ liệu 'GET /api/users/profile'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Actor fixture=anonymous; role=; token=none; valid endpoint body |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: GET /api/users/profile; principal/claims from Preconditions; body only if named in TestData. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: profile-get: Actor fixture=anonymous · role= · token=none — GET /api/users/profile]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: Actor fixture=anonymous · role= · token=none] Fixture values: Actor fixture=anonymous; role=; token=none; valid endpoint body; case input: GET /api/users/profile; request/action: GET /api/users/profile; principal/claims from Preconditions; body only if named in TestData |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 401. Đối chiếu status theo principal/role; route bị từ chối không được gọi service hoặc thay đổi DB. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: 401; action not executed [Đối chiếu cho biến thể: profile-get: Actor fixture=anonymous · role= · token=none — GET /api/users/profile] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: AuthController; UsersController role attributes; AppConstants.RoleGroups. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 10. ID-AUTHZ-0010 — Ma trận phân quyền Role theo Endpoint (profile-get) [Actor fixture=expired-jwt · role=MEMBER · token=expired] — GET /api/users/profile [ID-AUTHZ-0010]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 10 |
| 2 | **ID/Mã kiểm thử** | ID-AUTHZ-0010 |
| 3 | **Tên kiểm thử** | Ma trận phân quyền Role theo Endpoint (profile-get) [Actor fixture=expired-jwt · role=MEMBER · token=expired] — GET /api/users/profile [ID-AUTHZ-0010] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Endpoint role matrix' khi 'profile-get' bằng dữ liệu 'GET /api/users/profile'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Actor fixture=expired-jwt; role=MEMBER; token=expired; valid endpoint body |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: GET /api/users/profile; principal/claims from Preconditions; body only if named in TestData. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: profile-get: Actor fixture=expired-jwt · role=MEMBER · token=expired — GET /api/users/profile]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: Actor fixture=expired-jwt · role=MEMBER · token=expired] Fixture values: Actor fixture=expired-jwt; role=MEMBER; token=expired; valid endpoint body; case input: GET /api/users/profile; request/action: GET /api/users/profile; principal/claims from Preconditions; body only if named in TestData |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 401. Đối chiếu status theo principal/role; route bị từ chối không được gọi service hoặc thay đổi DB. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: 401; action not executed [Đối chiếu cho biến thể: profile-get: Actor fixture=expired-jwt · role=MEMBER · token=expired — GET /api/users/profile] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: AuthController; UsersController role attributes; AppConstants.RoleGroups. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 11. ID-AUTHZ-0011 — Ma trận phân quyền Role theo Endpoint (profile-get) [Actor fixture=malformed-jwt · role=MEMBER · token=malformed] — GET /api/users/profile [ID-AUTHZ-0011]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 11 |
| 2 | **ID/Mã kiểm thử** | ID-AUTHZ-0011 |
| 3 | **Tên kiểm thử** | Ma trận phân quyền Role theo Endpoint (profile-get) [Actor fixture=malformed-jwt · role=MEMBER · token=malformed] — GET /api/users/profile [ID-AUTHZ-0011] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Endpoint role matrix' khi 'profile-get' bằng dữ liệu 'GET /api/users/profile'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Actor fixture=malformed-jwt; role=MEMBER; token=malformed; valid endpoint body |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: GET /api/users/profile; principal/claims from Preconditions; body only if named in TestData. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: profile-get: Actor fixture=malformed-jwt · role=MEMBER · token=malformed — GET /api/users/profile]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: Actor fixture=malformed-jwt · role=MEMBER · token=malformed] Fixture values: Actor fixture=malformed-jwt; role=MEMBER; token=malformed; valid endpoint body; case input: GET /api/users/profile; request/action: GET /api/users/profile; principal/claims from Preconditions; body only if named in TestData |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 401. Đối chiếu status theo principal/role; route bị từ chối không được gọi service hoặc thay đổi DB. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: 401; action not executed [Đối chiếu cho biến thể: profile-get: Actor fixture=malformed-jwt · role=MEMBER · token=malformed — GET /api/users/profile] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: AuthController; UsersController role attributes; AppConstants.RoleGroups. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 12. ID-AUTHZ-0012 — Ma trận phân quyền Role theo Endpoint (profile-get) [Actor fixture=guest · role=GUEST · token=valid] — GET /api/users/profile [ID-AUTHZ-0012]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 12 |
| 2 | **ID/Mã kiểm thử** | ID-AUTHZ-0012 |
| 3 | **Tên kiểm thử** | Ma trận phân quyền Role theo Endpoint (profile-get) [Actor fixture=guest · role=GUEST · token=valid] — GET /api/users/profile [ID-AUTHZ-0012] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Endpoint role matrix' khi 'profile-get' bằng dữ liệu 'GET /api/users/profile'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Actor fixture=guest; role=GUEST; token=valid; valid endpoint body |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: GET /api/users/profile; principal/claims from Preconditions; body only if named in TestData. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: profile-get: Actor fixture=guest · role=GUEST · token=valid — GET /api/users/profile]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: Actor fixture=guest · role=GUEST · token=valid] Fixture values: Actor fixture=guest; role=GUEST; token=valid; valid endpoint body; case input: GET /api/users/profile; request/action: GET /api/users/profile; principal/claims from Preconditions; body only if named in TestData |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 403. Đối chiếu status theo principal/role; route bị từ chối không được gọi service hoặc thay đổi DB. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: 403; role is not in authenticated roles [Đối chiếu cho biến thể: profile-get: Actor fixture=guest · role=GUEST · token=valid — GET /api/users/profile] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: AuthController; UsersController role attributes; AppConstants.RoleGroups. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 13. ID-AUTHZ-0013 — Ma trận phân quyền Role theo Endpoint (profile-get) [Actor fixture=member-active · role=MEMBER · token=valid] — GET /api/users/profile [ID-AUTHZ-0013]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 13 |
| 2 | **ID/Mã kiểm thử** | ID-AUTHZ-0013 |
| 3 | **Tên kiểm thử** | Ma trận phân quyền Role theo Endpoint (profile-get) [Actor fixture=member-active · role=MEMBER · token=valid] — GET /api/users/profile [ID-AUTHZ-0013] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Endpoint role matrix' khi 'profile-get' bằng dữ liệu 'GET /api/users/profile'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Actor fixture=member-active; role=MEMBER; token=valid; valid endpoint body |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: GET /api/users/profile; principal/claims from Preconditions; body only if named in TestData. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: profile-get: Actor fixture=member-active · role=MEMBER · token=valid — GET /api/users/profile]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: Actor fixture=member-active · role=MEMBER · token=valid] Fixture values: Actor fixture=member-active; role=MEMBER; token=valid; valid endpoint body; case input: GET /api/users/profile; request/action: GET /api/users/profile; principal/claims from Preconditions; body only if named in TestData |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 200. Đối chiếu status theo principal/role; route bị từ chối không được gọi service hoặc thay đổi DB. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: 200; action executes as token subject [Đối chiếu cho biến thể: profile-get: Actor fixture=member-active · role=MEMBER · token=valid — GET /api/users/profile] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: AuthController; UsersController role attributes; AppConstants.RoleGroups. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 14. ID-AUTHZ-0014 — Ma trận phân quyền Role theo Endpoint (profile-get) [Actor fixture=member-expired · role=MEMBER · token=valid] — GET /api/users/profile [ID-AUTHZ-0014]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 14 |
| 2 | **ID/Mã kiểm thử** | ID-AUTHZ-0014 |
| 3 | **Tên kiểm thử** | Ma trận phân quyền Role theo Endpoint (profile-get) [Actor fixture=member-expired · role=MEMBER · token=valid] — GET /api/users/profile [ID-AUTHZ-0014] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Endpoint role matrix' khi 'profile-get' bằng dữ liệu 'GET /api/users/profile'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Actor fixture=member-expired; role=MEMBER; token=valid; valid endpoint body |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: GET /api/users/profile; principal/claims from Preconditions; body only if named in TestData. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: profile-get: Actor fixture=member-expired · role=MEMBER · token=valid — GET /api/users/profile]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: Actor fixture=member-expired · role=MEMBER · token=valid] Fixture values: Actor fixture=member-expired; role=MEMBER; token=valid; valid endpoint body; case input: GET /api/users/profile; request/action: GET /api/users/profile; principal/claims from Preconditions; body only if named in TestData |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 200. Đối chiếu status theo principal/role; route bị từ chối không được gọi service hoặc thay đổi DB. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: 200; action executes as token subject [Đối chiếu cho biến thể: profile-get: Actor fixture=member-expired · role=MEMBER · token=valid — GET /api/users/profile] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: AuthController; UsersController role attributes; AppConstants.RoleGroups. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 15. ID-AUTHZ-0015 — Ma trận phân quyền Role theo Endpoint (profile-get) [Actor fixture=chef · role=CHEF · token=valid] — GET /api/users/profile [ID-AUTHZ-0015]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 15 |
| 2 | **ID/Mã kiểm thử** | ID-AUTHZ-0015 |
| 3 | **Tên kiểm thử** | Ma trận phân quyền Role theo Endpoint (profile-get) [Actor fixture=chef · role=CHEF · token=valid] — GET /api/users/profile [ID-AUTHZ-0015] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Endpoint role matrix' khi 'profile-get' bằng dữ liệu 'GET /api/users/profile'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Actor fixture=chef; role=CHEF; token=valid; valid endpoint body |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: GET /api/users/profile; principal/claims from Preconditions; body only if named in TestData. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: profile-get: Actor fixture=chef · role=CHEF · token=valid — GET /api/users/profile]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: Actor fixture=chef · role=CHEF · token=valid] Fixture values: Actor fixture=chef; role=CHEF; token=valid; valid endpoint body; case input: GET /api/users/profile; request/action: GET /api/users/profile; principal/claims from Preconditions; body only if named in TestData |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 200. Đối chiếu status theo principal/role; route bị từ chối không được gọi service hoặc thay đổi DB. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: 200; action executes as token subject [Đối chiếu cho biến thể: profile-get: Actor fixture=chef · role=CHEF · token=valid — GET /api/users/profile] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: AuthController; UsersController role attributes; AppConstants.RoleGroups. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 16. ID-AUTHZ-0016 — Ma trận phân quyền Role theo Endpoint (profile-get) [Actor fixture=admin · role=ADMIN · token=valid] — GET /api/users/profile [ID-AUTHZ-0016]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 16 |
| 2 | **ID/Mã kiểm thử** | ID-AUTHZ-0016 |
| 3 | **Tên kiểm thử** | Ma trận phân quyền Role theo Endpoint (profile-get) [Actor fixture=admin · role=ADMIN · token=valid] — GET /api/users/profile [ID-AUTHZ-0016] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Endpoint role matrix' khi 'profile-get' bằng dữ liệu 'GET /api/users/profile'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Actor fixture=admin; role=ADMIN; token=valid; valid endpoint body |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: GET /api/users/profile; principal/claims from Preconditions; body only if named in TestData. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: profile-get: Actor fixture=admin · role=ADMIN · token=valid — GET /api/users/profile]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: Actor fixture=admin · role=ADMIN · token=valid] Fixture values: Actor fixture=admin; role=ADMIN; token=valid; valid endpoint body; case input: GET /api/users/profile; request/action: GET /api/users/profile; principal/claims from Preconditions; body only if named in TestData |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 200. Đối chiếu status theo principal/role; route bị từ chối không được gọi service hoặc thay đổi DB. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: 200; action executes as token subject [Đối chiếu cho biến thể: profile-get: Actor fixture=admin · role=ADMIN · token=valid — GET /api/users/profile] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: AuthController; UsersController role attributes; AppConstants.RoleGroups. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 17. ID-AUTHZ-0017 — Ma trận phân quyền Role theo Endpoint (profile-update) [Actor fixture=anonymous · role= · token=none] — POST/PUT /api/users/profile [ID-AUTHZ-0017]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 17 |
| 2 | **ID/Mã kiểm thử** | ID-AUTHZ-0017 |
| 3 | **Tên kiểm thử** | Ma trận phân quyền Role theo Endpoint (profile-update) [Actor fixture=anonymous · role= · token=none] — POST/PUT /api/users/profile [ID-AUTHZ-0017] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Endpoint role matrix' khi 'profile-update' bằng dữ liệu 'POST/PUT /api/users/profile'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Actor fixture=anonymous; role=; token=none; valid endpoint body |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: PUT /api/users/profile; principal/claims from Preconditions; body only if named in TestData. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: profile-update: Actor fixture=anonymous · role= · token=none — POST/PUT /api/users/profile]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: Actor fixture=anonymous · role= · token=none] Fixture values: Actor fixture=anonymous; role=; token=none; valid endpoint body; case input: POST/PUT /api/users/profile; request/action: PUT /api/users/profile; principal/claims from Preconditions; body only if named in TestData |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 401. Đối chiếu status theo principal/role; route bị từ chối không được gọi service hoặc thay đổi DB. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: 401; action not executed [Đối chiếu cho biến thể: profile-update: Actor fixture=anonymous · role= · token=none — POST/PUT /api/users/profile] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: AuthController; UsersController role attributes; AppConstants.RoleGroups. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 18. ID-AUTHZ-0018 — Ma trận phân quyền Role theo Endpoint (profile-update) [Actor fixture=expired-jwt · role=MEMBER · token=expired] — POST/PUT /api/users/profile [ID-AUTHZ-0018]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 18 |
| 2 | **ID/Mã kiểm thử** | ID-AUTHZ-0018 |
| 3 | **Tên kiểm thử** | Ma trận phân quyền Role theo Endpoint (profile-update) [Actor fixture=expired-jwt · role=MEMBER · token=expired] — POST/PUT /api/users/profile [ID-AUTHZ-0018] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Endpoint role matrix' khi 'profile-update' bằng dữ liệu 'POST/PUT /api/users/profile'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Actor fixture=expired-jwt; role=MEMBER; token=expired; valid endpoint body |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: PUT /api/users/profile; principal/claims from Preconditions; body only if named in TestData. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: profile-update: Actor fixture=expired-jwt · role=MEMBER · token=expired — POST/PUT /api/users/profile]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: Actor fixture=expired-jwt · role=MEMBER · token=expired] Fixture values: Actor fixture=expired-jwt; role=MEMBER; token=expired; valid endpoint body; case input: POST/PUT /api/users/profile; request/action: PUT /api/users/profile; principal/claims from Preconditions; body only if named in TestData |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 401. Đối chiếu status theo principal/role; route bị từ chối không được gọi service hoặc thay đổi DB. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: 401; action not executed [Đối chiếu cho biến thể: profile-update: Actor fixture=expired-jwt · role=MEMBER · token=expired — POST/PUT /api/users/profile] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: AuthController; UsersController role attributes; AppConstants.RoleGroups. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 19. ID-AUTHZ-0019 — Ma trận phân quyền Role theo Endpoint (profile-update) [Actor fixture=malformed-jwt · role=MEMBER · token=malformed] — POST/PUT /api/users/profile [ID-AUTHZ-0019]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 19 |
| 2 | **ID/Mã kiểm thử** | ID-AUTHZ-0019 |
| 3 | **Tên kiểm thử** | Ma trận phân quyền Role theo Endpoint (profile-update) [Actor fixture=malformed-jwt · role=MEMBER · token=malformed] — POST/PUT /api/users/profile [ID-AUTHZ-0019] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Endpoint role matrix' khi 'profile-update' bằng dữ liệu 'POST/PUT /api/users/profile'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Actor fixture=malformed-jwt; role=MEMBER; token=malformed; valid endpoint body |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: PUT /api/users/profile; principal/claims from Preconditions; body only if named in TestData. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: profile-update: Actor fixture=malformed-jwt · role=MEMBER · token=malformed — POST/PUT /api/users/profile]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: Actor fixture=malformed-jwt · role=MEMBER · token=malformed] Fixture values: Actor fixture=malformed-jwt; role=MEMBER; token=malformed; valid endpoint body; case input: POST/PUT /api/users/profile; request/action: PUT /api/users/profile; principal/claims from Preconditions; body only if named in TestData |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 401. Đối chiếu status theo principal/role; route bị từ chối không được gọi service hoặc thay đổi DB. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: 401; action not executed [Đối chiếu cho biến thể: profile-update: Actor fixture=malformed-jwt · role=MEMBER · token=malformed — POST/PUT /api/users/profile] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: AuthController; UsersController role attributes; AppConstants.RoleGroups. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 20. ID-AUTHZ-0020 — Ma trận phân quyền Role theo Endpoint (profile-update) [Actor fixture=guest · role=GUEST · token=valid] — POST/PUT /api/users/profile [ID-AUTHZ-0020]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 20 |
| 2 | **ID/Mã kiểm thử** | ID-AUTHZ-0020 |
| 3 | **Tên kiểm thử** | Ma trận phân quyền Role theo Endpoint (profile-update) [Actor fixture=guest · role=GUEST · token=valid] — POST/PUT /api/users/profile [ID-AUTHZ-0020] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Endpoint role matrix' khi 'profile-update' bằng dữ liệu 'POST/PUT /api/users/profile'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Actor fixture=guest; role=GUEST; token=valid; valid endpoint body |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: PUT /api/users/profile; principal/claims from Preconditions; body only if named in TestData. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: profile-update: Actor fixture=guest · role=GUEST · token=valid — POST/PUT /api/users/profile]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: Actor fixture=guest · role=GUEST · token=valid] Fixture values: Actor fixture=guest; role=GUEST; token=valid; valid endpoint body; case input: POST/PUT /api/users/profile; request/action: PUT /api/users/profile; principal/claims from Preconditions; body only if named in TestData |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 403. Đối chiếu status theo principal/role; route bị từ chối không được gọi service hoặc thay đổi DB. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: 403; role is not in authenticated roles [Đối chiếu cho biến thể: profile-update: Actor fixture=guest · role=GUEST · token=valid — POST/PUT /api/users/profile] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: AuthController; UsersController role attributes; AppConstants.RoleGroups. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 21. ID-AUTHZ-0021 — Ma trận phân quyền Role theo Endpoint (profile-update) [Actor fixture=member-active · role=MEMBER · token=valid] — POST/PUT /api/users/profile [ID-AUTHZ-0021]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 21 |
| 2 | **ID/Mã kiểm thử** | ID-AUTHZ-0021 |
| 3 | **Tên kiểm thử** | Ma trận phân quyền Role theo Endpoint (profile-update) [Actor fixture=member-active · role=MEMBER · token=valid] — POST/PUT /api/users/profile [ID-AUTHZ-0021] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Endpoint role matrix' khi 'profile-update' bằng dữ liệu 'POST/PUT /api/users/profile'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Actor fixture=member-active; role=MEMBER; token=valid; valid endpoint body |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: PUT /api/users/profile; principal/claims from Preconditions; body only if named in TestData. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: profile-update: Actor fixture=member-active · role=MEMBER · token=valid — POST/PUT /api/users/profile]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: Actor fixture=member-active · role=MEMBER · token=valid] Fixture values: Actor fixture=member-active; role=MEMBER; token=valid; valid endpoint body; case input: POST/PUT /api/users/profile; request/action: PUT /api/users/profile; principal/claims from Preconditions; body only if named in TestData |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 200. Đối chiếu status theo principal/role; route bị từ chối không được gọi service hoặc thay đổi DB. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: 200; action executes as token subject [Đối chiếu cho biến thể: profile-update: Actor fixture=member-active · role=MEMBER · token=valid — POST/PUT /api/users/profile] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: AuthController; UsersController role attributes; AppConstants.RoleGroups. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 22. ID-AUTHZ-0022 — Ma trận phân quyền Role theo Endpoint (profile-update) [Actor fixture=member-expired · role=MEMBER · token=valid] — POST/PUT /api/users/profile [ID-AUTHZ-0022]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 22 |
| 2 | **ID/Mã kiểm thử** | ID-AUTHZ-0022 |
| 3 | **Tên kiểm thử** | Ma trận phân quyền Role theo Endpoint (profile-update) [Actor fixture=member-expired · role=MEMBER · token=valid] — POST/PUT /api/users/profile [ID-AUTHZ-0022] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Endpoint role matrix' khi 'profile-update' bằng dữ liệu 'POST/PUT /api/users/profile'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Actor fixture=member-expired; role=MEMBER; token=valid; valid endpoint body |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: PUT /api/users/profile; principal/claims from Preconditions; body only if named in TestData. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: profile-update: Actor fixture=member-expired · role=MEMBER · token=valid — POST/PUT /api/users/profile]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: Actor fixture=member-expired · role=MEMBER · token=valid] Fixture values: Actor fixture=member-expired; role=MEMBER; token=valid; valid endpoint body; case input: POST/PUT /api/users/profile; request/action: PUT /api/users/profile; principal/claims from Preconditions; body only if named in TestData |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 200. Đối chiếu status theo principal/role; route bị từ chối không được gọi service hoặc thay đổi DB. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: 200; action executes as token subject [Đối chiếu cho biến thể: profile-update: Actor fixture=member-expired · role=MEMBER · token=valid — POST/PUT /api/users/profile] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: AuthController; UsersController role attributes; AppConstants.RoleGroups. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 23. ID-AUTHZ-0023 — Ma trận phân quyền Role theo Endpoint (profile-update) [Actor fixture=chef · role=CHEF · token=valid] — POST/PUT /api/users/profile [ID-AUTHZ-0023]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 23 |
| 2 | **ID/Mã kiểm thử** | ID-AUTHZ-0023 |
| 3 | **Tên kiểm thử** | Ma trận phân quyền Role theo Endpoint (profile-update) [Actor fixture=chef · role=CHEF · token=valid] — POST/PUT /api/users/profile [ID-AUTHZ-0023] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Endpoint role matrix' khi 'profile-update' bằng dữ liệu 'POST/PUT /api/users/profile'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Actor fixture=chef; role=CHEF; token=valid; valid endpoint body |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: PUT /api/users/profile; principal/claims from Preconditions; body only if named in TestData. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: profile-update: Actor fixture=chef · role=CHEF · token=valid — POST/PUT /api/users/profile]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: Actor fixture=chef · role=CHEF · token=valid] Fixture values: Actor fixture=chef; role=CHEF; token=valid; valid endpoint body; case input: POST/PUT /api/users/profile; request/action: PUT /api/users/profile; principal/claims from Preconditions; body only if named in TestData |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 200. Đối chiếu status theo principal/role; route bị từ chối không được gọi service hoặc thay đổi DB. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: 200; action executes as token subject [Đối chiếu cho biến thể: profile-update: Actor fixture=chef · role=CHEF · token=valid — POST/PUT /api/users/profile] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: AuthController; UsersController role attributes; AppConstants.RoleGroups. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 24. ID-AUTHZ-0024 — Ma trận phân quyền Role theo Endpoint (profile-update) [Actor fixture=admin · role=ADMIN · token=valid] — POST/PUT /api/users/profile [ID-AUTHZ-0024]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 24 |
| 2 | **ID/Mã kiểm thử** | ID-AUTHZ-0024 |
| 3 | **Tên kiểm thử** | Ma trận phân quyền Role theo Endpoint (profile-update) [Actor fixture=admin · role=ADMIN · token=valid] — POST/PUT /api/users/profile [ID-AUTHZ-0024] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Endpoint role matrix' khi 'profile-update' bằng dữ liệu 'POST/PUT /api/users/profile'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Actor fixture=admin; role=ADMIN; token=valid; valid endpoint body |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: PUT /api/users/profile; principal/claims from Preconditions; body only if named in TestData. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: profile-update: Actor fixture=admin · role=ADMIN · token=valid — POST/PUT /api/users/profile]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: Actor fixture=admin · role=ADMIN · token=valid] Fixture values: Actor fixture=admin; role=ADMIN; token=valid; valid endpoint body; case input: POST/PUT /api/users/profile; request/action: PUT /api/users/profile; principal/claims from Preconditions; body only if named in TestData |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 200. Đối chiếu status theo principal/role; route bị từ chối không được gọi service hoặc thay đổi DB. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: 200; action executes as token subject [Đối chiếu cho biến thể: profile-update: Actor fixture=admin · role=ADMIN · token=valid — POST/PUT /api/users/profile] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: AuthController; UsersController role attributes; AppConstants.RoleGroups. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 25. ID-AUTHZ-0025 — Ma trận phân quyền Role theo Endpoint (password-change) [Actor fixture=anonymous · role= · token=none] — POST/PUT /api/users/change-password [ID-AUTHZ-0025]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 25 |
| 2 | **ID/Mã kiểm thử** | ID-AUTHZ-0025 |
| 3 | **Tên kiểm thử** | Ma trận phân quyền Role theo Endpoint (password-change) [Actor fixture=anonymous · role= · token=none] — POST/PUT /api/users/change-password [ID-AUTHZ-0025] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Endpoint role matrix' khi 'password-change' bằng dữ liệu 'POST/PUT /api/users/change-password'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Actor fixture=anonymous; role=; token=none; valid endpoint body |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: PUT /api/users/change-password; principal/claims from Preconditions; body only if named in TestData. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: password-change: Actor fixture=anonymous · role= · token=none — POST/PUT /api/users/change-password]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: Actor fixture=anonymous · role= · token=none] Fixture values: Actor fixture=anonymous; role=; token=none; valid endpoint body; case input: POST/PUT /api/users/change-password; request/action: PUT /api/users/change-password; principal/claims from Preconditions; body only if named in TestData |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 401. Đối chiếu status theo principal/role; route bị từ chối không được gọi service hoặc thay đổi DB. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: 401; action not executed [Đối chiếu cho biến thể: password-change: Actor fixture=anonymous · role= · token=none — POST/PUT /api/users/change-password] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: AuthController; UsersController role attributes; AppConstants.RoleGroups. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 26. ID-AUTHZ-0026 — Ma trận phân quyền Role theo Endpoint (password-change) [Actor fixture=expired-jwt · role=MEMBER · token=expired] — POST/PUT /api/users/change-password [ID-AUTHZ-0026]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 26 |
| 2 | **ID/Mã kiểm thử** | ID-AUTHZ-0026 |
| 3 | **Tên kiểm thử** | Ma trận phân quyền Role theo Endpoint (password-change) [Actor fixture=expired-jwt · role=MEMBER · token=expired] — POST/PUT /api/users/change-password [ID-AUTHZ-0026] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Endpoint role matrix' khi 'password-change' bằng dữ liệu 'POST/PUT /api/users/change-password'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Actor fixture=expired-jwt; role=MEMBER; token=expired; valid endpoint body |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: PUT /api/users/change-password; principal/claims from Preconditions; body only if named in TestData. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: password-change: Actor fixture=expired-jwt · role=MEMBER · token=expired — POST/PUT /api/users/change-password]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: Actor fixture=expired-jwt · role=MEMBER · token=expired] Fixture values: Actor fixture=expired-jwt; role=MEMBER; token=expired; valid endpoint body; case input: POST/PUT /api/users/change-password; request/action: PUT /api/users/change-password; principal/claims from Preconditions; body only if named in TestData |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 401. Đối chiếu status theo principal/role; route bị từ chối không được gọi service hoặc thay đổi DB. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: 401; action not executed [Đối chiếu cho biến thể: password-change: Actor fixture=expired-jwt · role=MEMBER · token=expired — POST/PUT /api/users/change-password] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: AuthController; UsersController role attributes; AppConstants.RoleGroups. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 27. ID-AUTHZ-0027 — Ma trận phân quyền Role theo Endpoint (password-change) [Actor fixture=malformed-jwt · role=MEMBER · token=malformed] — POST/PUT /api/users/change-password [ID-AUTHZ-0027]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 27 |
| 2 | **ID/Mã kiểm thử** | ID-AUTHZ-0027 |
| 3 | **Tên kiểm thử** | Ma trận phân quyền Role theo Endpoint (password-change) [Actor fixture=malformed-jwt · role=MEMBER · token=malformed] — POST/PUT /api/users/change-password [ID-AUTHZ-0027] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Endpoint role matrix' khi 'password-change' bằng dữ liệu 'POST/PUT /api/users/change-password'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Actor fixture=malformed-jwt; role=MEMBER; token=malformed; valid endpoint body |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: PUT /api/users/change-password; principal/claims from Preconditions; body only if named in TestData. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: password-change: Actor fixture=malformed-jwt · role=MEMBER · token=malformed — POST/PUT /api/users/change-password]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: Actor fixture=malformed-jwt · role=MEMBER · token=malformed] Fixture values: Actor fixture=malformed-jwt; role=MEMBER; token=malformed; valid endpoint body; case input: POST/PUT /api/users/change-password; request/action: PUT /api/users/change-password; principal/claims from Preconditions; body only if named in TestData |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 401. Đối chiếu status theo principal/role; route bị từ chối không được gọi service hoặc thay đổi DB. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: 401; action not executed [Đối chiếu cho biến thể: password-change: Actor fixture=malformed-jwt · role=MEMBER · token=malformed — POST/PUT /api/users/change-password] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: AuthController; UsersController role attributes; AppConstants.RoleGroups. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 28. ID-AUTHZ-0028 — Ma trận phân quyền Role theo Endpoint (password-change) [Actor fixture=guest · role=GUEST · token=valid] — POST/PUT /api/users/change-password [ID-AUTHZ-0028]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 28 |
| 2 | **ID/Mã kiểm thử** | ID-AUTHZ-0028 |
| 3 | **Tên kiểm thử** | Ma trận phân quyền Role theo Endpoint (password-change) [Actor fixture=guest · role=GUEST · token=valid] — POST/PUT /api/users/change-password [ID-AUTHZ-0028] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Endpoint role matrix' khi 'password-change' bằng dữ liệu 'POST/PUT /api/users/change-password'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Actor fixture=guest; role=GUEST; token=valid; valid endpoint body |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: PUT /api/users/change-password; principal/claims from Preconditions; body only if named in TestData. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: password-change: Actor fixture=guest · role=GUEST · token=valid — POST/PUT /api/users/change-password]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: Actor fixture=guest · role=GUEST · token=valid] Fixture values: Actor fixture=guest; role=GUEST; token=valid; valid endpoint body; case input: POST/PUT /api/users/change-password; request/action: PUT /api/users/change-password; principal/claims from Preconditions; body only if named in TestData |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 403. Đối chiếu status theo principal/role; route bị từ chối không được gọi service hoặc thay đổi DB. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: 403; role is not in authenticated roles [Đối chiếu cho biến thể: password-change: Actor fixture=guest · role=GUEST · token=valid — POST/PUT /api/users/change-password] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: AuthController; UsersController role attributes; AppConstants.RoleGroups. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 29. ID-AUTHZ-0029 — Ma trận phân quyền Role theo Endpoint (password-change) [Actor fixture=member-active · role=MEMBER · token=valid] — POST/PUT /api/users/change-password [ID-AUTHZ-0029]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 29 |
| 2 | **ID/Mã kiểm thử** | ID-AUTHZ-0029 |
| 3 | **Tên kiểm thử** | Ma trận phân quyền Role theo Endpoint (password-change) [Actor fixture=member-active · role=MEMBER · token=valid] — POST/PUT /api/users/change-password [ID-AUTHZ-0029] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Endpoint role matrix' khi 'password-change' bằng dữ liệu 'POST/PUT /api/users/change-password'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Actor fixture=member-active; role=MEMBER; token=valid; valid endpoint body |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: PUT /api/users/change-password; principal/claims from Preconditions; body only if named in TestData. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: password-change: Actor fixture=member-active · role=MEMBER · token=valid — POST/PUT /api/users/change-password]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: Actor fixture=member-active · role=MEMBER · token=valid] Fixture values: Actor fixture=member-active; role=MEMBER; token=valid; valid endpoint body; case input: POST/PUT /api/users/change-password; request/action: PUT /api/users/change-password; principal/claims from Preconditions; body only if named in TestData |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 200. Đối chiếu status theo principal/role; route bị từ chối không được gọi service hoặc thay đổi DB. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: 200; action executes as token subject [Đối chiếu cho biến thể: password-change: Actor fixture=member-active · role=MEMBER · token=valid — POST/PUT /api/users/change-password] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: AuthController; UsersController role attributes; AppConstants.RoleGroups. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 30. ID-AUTHZ-0030 — Ma trận phân quyền Role theo Endpoint (password-change) [Actor fixture=member-expired · role=MEMBER · token=valid] — POST/PUT /api/users/change-password [ID-AUTHZ-0030]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 30 |
| 2 | **ID/Mã kiểm thử** | ID-AUTHZ-0030 |
| 3 | **Tên kiểm thử** | Ma trận phân quyền Role theo Endpoint (password-change) [Actor fixture=member-expired · role=MEMBER · token=valid] — POST/PUT /api/users/change-password [ID-AUTHZ-0030] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Endpoint role matrix' khi 'password-change' bằng dữ liệu 'POST/PUT /api/users/change-password'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Actor fixture=member-expired; role=MEMBER; token=valid; valid endpoint body |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: PUT /api/users/change-password; principal/claims from Preconditions; body only if named in TestData. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: password-change: Actor fixture=member-expired · role=MEMBER · token=valid — POST/PUT /api/users/change-password]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: Actor fixture=member-expired · role=MEMBER · token=valid] Fixture values: Actor fixture=member-expired; role=MEMBER; token=valid; valid endpoint body; case input: POST/PUT /api/users/change-password; request/action: PUT /api/users/change-password; principal/claims from Preconditions; body only if named in TestData |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 200. Đối chiếu status theo principal/role; route bị từ chối không được gọi service hoặc thay đổi DB. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: 200; action executes as token subject [Đối chiếu cho biến thể: password-change: Actor fixture=member-expired · role=MEMBER · token=valid — POST/PUT /api/users/change-password] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: AuthController; UsersController role attributes; AppConstants.RoleGroups. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 31. ID-AUTHZ-0031 — Ma trận phân quyền Role theo Endpoint (password-change) [Actor fixture=chef · role=CHEF · token=valid] — POST/PUT /api/users/change-password [ID-AUTHZ-0031]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 31 |
| 2 | **ID/Mã kiểm thử** | ID-AUTHZ-0031 |
| 3 | **Tên kiểm thử** | Ma trận phân quyền Role theo Endpoint (password-change) [Actor fixture=chef · role=CHEF · token=valid] — POST/PUT /api/users/change-password [ID-AUTHZ-0031] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Endpoint role matrix' khi 'password-change' bằng dữ liệu 'POST/PUT /api/users/change-password'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Actor fixture=chef; role=CHEF; token=valid; valid endpoint body |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: PUT /api/users/change-password; principal/claims from Preconditions; body only if named in TestData. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: password-change: Actor fixture=chef · role=CHEF · token=valid — POST/PUT /api/users/change-password]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: Actor fixture=chef · role=CHEF · token=valid] Fixture values: Actor fixture=chef; role=CHEF; token=valid; valid endpoint body; case input: POST/PUT /api/users/change-password; request/action: PUT /api/users/change-password; principal/claims from Preconditions; body only if named in TestData |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 200. Đối chiếu status theo principal/role; route bị từ chối không được gọi service hoặc thay đổi DB. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: 200; action executes as token subject [Đối chiếu cho biến thể: password-change: Actor fixture=chef · role=CHEF · token=valid — POST/PUT /api/users/change-password] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: AuthController; UsersController role attributes; AppConstants.RoleGroups. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 32. ID-AUTHZ-0032 — Ma trận phân quyền Role theo Endpoint (password-change) [Actor fixture=admin · role=ADMIN · token=valid] — POST/PUT /api/users/change-password [ID-AUTHZ-0032]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 32 |
| 2 | **ID/Mã kiểm thử** | ID-AUTHZ-0032 |
| 3 | **Tên kiểm thử** | Ma trận phân quyền Role theo Endpoint (password-change) [Actor fixture=admin · role=ADMIN · token=valid] — POST/PUT /api/users/change-password [ID-AUTHZ-0032] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Endpoint role matrix' khi 'password-change' bằng dữ liệu 'POST/PUT /api/users/change-password'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Actor fixture=admin; role=ADMIN; token=valid; valid endpoint body |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: PUT /api/users/change-password; principal/claims from Preconditions; body only if named in TestData. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: password-change: Actor fixture=admin · role=ADMIN · token=valid — POST/PUT /api/users/change-password]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: Actor fixture=admin · role=ADMIN · token=valid] Fixture values: Actor fixture=admin; role=ADMIN; token=valid; valid endpoint body; case input: POST/PUT /api/users/change-password; request/action: PUT /api/users/change-password; principal/claims from Preconditions; body only if named in TestData |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 200. Đối chiếu status theo principal/role; route bị từ chối không được gọi service hoặc thay đổi DB. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: 200; action executes as token subject [Đối chiếu cho biến thể: password-change: Actor fixture=admin · role=ADMIN · token=valid — POST/PUT /api/users/change-password] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: AuthController; UsersController role attributes; AppConstants.RoleGroups. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 33. ID-AUTHZ-0033 — Ma trận phân quyền Role theo Endpoint (subscription-renew) [Actor fixture=anonymous · role= · token=none] — POST/PUT /api/users/subscription/renew [ID-AUTHZ-0033]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 33 |
| 2 | **ID/Mã kiểm thử** | ID-AUTHZ-0033 |
| 3 | **Tên kiểm thử** | Ma trận phân quyền Role theo Endpoint (subscription-renew) [Actor fixture=anonymous · role= · token=none] — POST/PUT /api/users/subscription/renew [ID-AUTHZ-0033] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Endpoint role matrix' khi 'subscription-renew' bằng dữ liệu 'POST/PUT /api/users/subscription/renew'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Actor fixture=anonymous; role=; token=none; valid endpoint body |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: PUT /api/users/subscription/renew; principal/claims from Preconditions; body only if named in TestData. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: subscription-renew: Actor fixture=anonymous · role= · token=none — POST/PUT /api/users/subscription/renew]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: Actor fixture=anonymous · role= · token=none] Fixture values: Actor fixture=anonymous; role=; token=none; valid endpoint body; case input: POST/PUT /api/users/subscription/renew; request/action: PUT /api/users/subscription/renew; principal/claims from Preconditions; body only if named in TestData |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 401. Đối chiếu status theo principal/role; route bị từ chối không được gọi service hoặc thay đổi DB. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: 401; action not executed [Đối chiếu cho biến thể: subscription-renew: Actor fixture=anonymous · role= · token=none — POST/PUT /api/users/subscription/renew] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: AuthController; UsersController role attributes; AppConstants.RoleGroups. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 34. ID-AUTHZ-0034 — Ma trận phân quyền Role theo Endpoint (subscription-renew) [Actor fixture=expired-jwt · role=MEMBER · token=expired] — POST/PUT /api/users/subscription/renew [ID-AUTHZ-0034]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 34 |
| 2 | **ID/Mã kiểm thử** | ID-AUTHZ-0034 |
| 3 | **Tên kiểm thử** | Ma trận phân quyền Role theo Endpoint (subscription-renew) [Actor fixture=expired-jwt · role=MEMBER · token=expired] — POST/PUT /api/users/subscription/renew [ID-AUTHZ-0034] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Endpoint role matrix' khi 'subscription-renew' bằng dữ liệu 'POST/PUT /api/users/subscription/renew'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Actor fixture=expired-jwt; role=MEMBER; token=expired; valid endpoint body |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: PUT /api/users/subscription/renew; principal/claims from Preconditions; body only if named in TestData. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: subscription-renew: Actor fixture=expired-jwt · role=MEMBER · token=expired — POST/PUT /api/users/subscription/renew]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: Actor fixture=expired-jwt · role=MEMBER · token=expired] Fixture values: Actor fixture=expired-jwt; role=MEMBER; token=expired; valid endpoint body; case input: POST/PUT /api/users/subscription/renew; request/action: PUT /api/users/subscription/renew; principal/claims from Preconditions; body only if named in TestData |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 401. Đối chiếu status theo principal/role; route bị từ chối không được gọi service hoặc thay đổi DB. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: 401; action not executed [Đối chiếu cho biến thể: subscription-renew: Actor fixture=expired-jwt · role=MEMBER · token=expired — POST/PUT /api/users/subscription/renew] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: AuthController; UsersController role attributes; AppConstants.RoleGroups. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 35. ID-AUTHZ-0035 — Ma trận phân quyền Role theo Endpoint (subscription-renew) [Actor fixture=malformed-jwt · role=MEMBER · token=malformed] — POST/PUT /api/users/subscription/renew [ID-AUTHZ-0035]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 35 |
| 2 | **ID/Mã kiểm thử** | ID-AUTHZ-0035 |
| 3 | **Tên kiểm thử** | Ma trận phân quyền Role theo Endpoint (subscription-renew) [Actor fixture=malformed-jwt · role=MEMBER · token=malformed] — POST/PUT /api/users/subscription/renew [ID-AUTHZ-0035] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Endpoint role matrix' khi 'subscription-renew' bằng dữ liệu 'POST/PUT /api/users/subscription/renew'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Actor fixture=malformed-jwt; role=MEMBER; token=malformed; valid endpoint body |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: PUT /api/users/subscription/renew; principal/claims from Preconditions; body only if named in TestData. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: subscription-renew: Actor fixture=malformed-jwt · role=MEMBER · token=malformed — POST/PUT /api/users/subscription/renew]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: Actor fixture=malformed-jwt · role=MEMBER · token=malformed] Fixture values: Actor fixture=malformed-jwt; role=MEMBER; token=malformed; valid endpoint body; case input: POST/PUT /api/users/subscription/renew; request/action: PUT /api/users/subscription/renew; principal/claims from Preconditions; body only if named in TestData |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 401. Đối chiếu status theo principal/role; route bị từ chối không được gọi service hoặc thay đổi DB. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: 401; action not executed [Đối chiếu cho biến thể: subscription-renew: Actor fixture=malformed-jwt · role=MEMBER · token=malformed — POST/PUT /api/users/subscription/renew] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: AuthController; UsersController role attributes; AppConstants.RoleGroups. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 36. ID-AUTHZ-0036 — Ma trận phân quyền Role theo Endpoint (subscription-renew) [Actor fixture=guest · role=GUEST · token=valid] — POST/PUT /api/users/subscription/renew [ID-AUTHZ-0036]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 36 |
| 2 | **ID/Mã kiểm thử** | ID-AUTHZ-0036 |
| 3 | **Tên kiểm thử** | Ma trận phân quyền Role theo Endpoint (subscription-renew) [Actor fixture=guest · role=GUEST · token=valid] — POST/PUT /api/users/subscription/renew [ID-AUTHZ-0036] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Endpoint role matrix' khi 'subscription-renew' bằng dữ liệu 'POST/PUT /api/users/subscription/renew'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Actor fixture=guest; role=GUEST; token=valid; valid endpoint body |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: PUT /api/users/subscription/renew; principal/claims from Preconditions; body only if named in TestData. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: subscription-renew: Actor fixture=guest · role=GUEST · token=valid — POST/PUT /api/users/subscription/renew]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: Actor fixture=guest · role=GUEST · token=valid] Fixture values: Actor fixture=guest; role=GUEST; token=valid; valid endpoint body; case input: POST/PUT /api/users/subscription/renew; request/action: PUT /api/users/subscription/renew; principal/claims from Preconditions; body only if named in TestData |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 403. Đối chiếu status theo principal/role; route bị từ chối không được gọi service hoặc thay đổi DB. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: 403; role is not in authenticated roles [Đối chiếu cho biến thể: subscription-renew: Actor fixture=guest · role=GUEST · token=valid — POST/PUT /api/users/subscription/renew] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: AuthController; UsersController role attributes; AppConstants.RoleGroups. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 37. ID-AUTHZ-0037 — Ma trận phân quyền Role theo Endpoint (subscription-renew) [Actor fixture=member-active · role=MEMBER · token=valid] — POST/PUT /api/users/subscription/renew [ID-AUTHZ-0037]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 37 |
| 2 | **ID/Mã kiểm thử** | ID-AUTHZ-0037 |
| 3 | **Tên kiểm thử** | Ma trận phân quyền Role theo Endpoint (subscription-renew) [Actor fixture=member-active · role=MEMBER · token=valid] — POST/PUT /api/users/subscription/renew [ID-AUTHZ-0037] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Endpoint role matrix' khi 'subscription-renew' bằng dữ liệu 'POST/PUT /api/users/subscription/renew'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Actor fixture=member-active; role=MEMBER; token=valid; valid endpoint body |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: PUT /api/users/subscription/renew; principal/claims from Preconditions; body only if named in TestData. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: subscription-renew: Actor fixture=member-active · role=MEMBER · token=valid — POST/PUT /api/users/subscription/renew]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: Actor fixture=member-active · role=MEMBER · token=valid] Fixture values: Actor fixture=member-active; role=MEMBER; token=valid; valid endpoint body; case input: POST/PUT /api/users/subscription/renew; request/action: PUT /api/users/subscription/renew; principal/claims from Preconditions; body only if named in TestData |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 200. Đối chiếu status theo principal/role; route bị từ chối không được gọi service hoặc thay đổi DB. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: 200; action executes as token subject [Đối chiếu cho biến thể: subscription-renew: Actor fixture=member-active · role=MEMBER · token=valid — POST/PUT /api/users/subscription/renew] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: AuthController; UsersController role attributes; AppConstants.RoleGroups. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 38. ID-AUTHZ-0038 — Ma trận phân quyền Role theo Endpoint (subscription-renew) [Actor fixture=member-expired · role=MEMBER · token=valid] — POST/PUT /api/users/subscription/renew [ID-AUTHZ-0038]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 38 |
| 2 | **ID/Mã kiểm thử** | ID-AUTHZ-0038 |
| 3 | **Tên kiểm thử** | Ma trận phân quyền Role theo Endpoint (subscription-renew) [Actor fixture=member-expired · role=MEMBER · token=valid] — POST/PUT /api/users/subscription/renew [ID-AUTHZ-0038] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Endpoint role matrix' khi 'subscription-renew' bằng dữ liệu 'POST/PUT /api/users/subscription/renew'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Actor fixture=member-expired; role=MEMBER; token=valid; valid endpoint body |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: PUT /api/users/subscription/renew; principal/claims from Preconditions; body only if named in TestData. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: subscription-renew: Actor fixture=member-expired · role=MEMBER · token=valid — POST/PUT /api/users/subscription/renew]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: Actor fixture=member-expired · role=MEMBER · token=valid] Fixture values: Actor fixture=member-expired; role=MEMBER; token=valid; valid endpoint body; case input: POST/PUT /api/users/subscription/renew; request/action: PUT /api/users/subscription/renew; principal/claims from Preconditions; body only if named in TestData |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 200. Đối chiếu status theo principal/role; route bị từ chối không được gọi service hoặc thay đổi DB. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: 200; action executes as token subject [Đối chiếu cho biến thể: subscription-renew: Actor fixture=member-expired · role=MEMBER · token=valid — POST/PUT /api/users/subscription/renew] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: AuthController; UsersController role attributes; AppConstants.RoleGroups. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 39. ID-AUTHZ-0039 — Ma trận phân quyền Role theo Endpoint (subscription-renew) [Actor fixture=chef · role=CHEF · token=valid] — POST/PUT /api/users/subscription/renew [ID-AUTHZ-0039]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 39 |
| 2 | **ID/Mã kiểm thử** | ID-AUTHZ-0039 |
| 3 | **Tên kiểm thử** | Ma trận phân quyền Role theo Endpoint (subscription-renew) [Actor fixture=chef · role=CHEF · token=valid] — POST/PUT /api/users/subscription/renew [ID-AUTHZ-0039] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Endpoint role matrix' khi 'subscription-renew' bằng dữ liệu 'POST/PUT /api/users/subscription/renew'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Actor fixture=chef; role=CHEF; token=valid; valid endpoint body |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: PUT /api/users/subscription/renew; principal/claims from Preconditions; body only if named in TestData. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: subscription-renew: Actor fixture=chef · role=CHEF · token=valid — POST/PUT /api/users/subscription/renew]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: Actor fixture=chef · role=CHEF · token=valid] Fixture values: Actor fixture=chef; role=CHEF; token=valid; valid endpoint body; case input: POST/PUT /api/users/subscription/renew; request/action: PUT /api/users/subscription/renew; principal/claims from Preconditions; body only if named in TestData |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 200. Đối chiếu status theo principal/role; route bị từ chối không được gọi service hoặc thay đổi DB. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: 200; action executes as token subject [Đối chiếu cho biến thể: subscription-renew: Actor fixture=chef · role=CHEF · token=valid — POST/PUT /api/users/subscription/renew] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: AuthController; UsersController role attributes; AppConstants.RoleGroups. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 40. ID-AUTHZ-0040 — Ma trận phân quyền Role theo Endpoint (subscription-renew) [Actor fixture=admin · role=ADMIN · token=valid] — POST/PUT /api/users/subscription/renew [ID-AUTHZ-0040]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 40 |
| 2 | **ID/Mã kiểm thử** | ID-AUTHZ-0040 |
| 3 | **Tên kiểm thử** | Ma trận phân quyền Role theo Endpoint (subscription-renew) [Actor fixture=admin · role=ADMIN · token=valid] — POST/PUT /api/users/subscription/renew [ID-AUTHZ-0040] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Endpoint role matrix' khi 'subscription-renew' bằng dữ liệu 'POST/PUT /api/users/subscription/renew'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Actor fixture=admin; role=ADMIN; token=valid; valid endpoint body |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: PUT /api/users/subscription/renew; principal/claims from Preconditions; body only if named in TestData. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: subscription-renew: Actor fixture=admin · role=ADMIN · token=valid — POST/PUT /api/users/subscription/renew]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: Actor fixture=admin · role=ADMIN · token=valid] Fixture values: Actor fixture=admin; role=ADMIN; token=valid; valid endpoint body; case input: POST/PUT /api/users/subscription/renew; request/action: PUT /api/users/subscription/renew; principal/claims from Preconditions; body only if named in TestData |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 200. Đối chiếu status theo principal/role; route bị từ chối không được gọi service hoặc thay đổi DB. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: 200; action executes as token subject [Đối chiếu cho biến thể: subscription-renew: Actor fixture=admin · role=ADMIN · token=valid — POST/PUT /api/users/subscription/renew] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: AuthController; UsersController role attributes; AppConstants.RoleGroups. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 41. ID-AUTHZ-0041 — Ma trận phân quyền Role theo Endpoint (admin-users) [Actor fixture=anonymous · role= · token=none] — GET /api/users/admin [ID-AUTHZ-0041]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 41 |
| 2 | **ID/Mã kiểm thử** | ID-AUTHZ-0041 |
| 3 | **Tên kiểm thử** | Ma trận phân quyền Role theo Endpoint (admin-users) [Actor fixture=anonymous · role= · token=none] — GET /api/users/admin [ID-AUTHZ-0041] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Endpoint role matrix' khi 'admin-users' bằng dữ liệu 'GET /api/users/admin'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Actor fixture=anonymous; role=; token=none; valid endpoint body |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: GET /api/users/admin; principal/claims from Preconditions; body only if named in TestData. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: admin-users: Actor fixture=anonymous · role= · token=none — GET /api/users/admin]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: Actor fixture=anonymous · role= · token=none] Fixture values: Actor fixture=anonymous; role=; token=none; valid endpoint body; case input: GET /api/users/admin; request/action: GET /api/users/admin; principal/claims from Preconditions; body only if named in TestData |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 401. Đối chiếu status theo principal/role; route bị từ chối không được gọi service hoặc thay đổi DB. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: 401; action not executed [Đối chiếu cho biến thể: admin-users: Actor fixture=anonymous · role= · token=none — GET /api/users/admin] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: AuthController; UsersController role attributes; AppConstants.RoleGroups. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 42. ID-AUTHZ-0042 — Ma trận phân quyền Role theo Endpoint (admin-users) [Actor fixture=expired-jwt · role=MEMBER · token=expired] — GET /api/users/admin [ID-AUTHZ-0042]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 42 |
| 2 | **ID/Mã kiểm thử** | ID-AUTHZ-0042 |
| 3 | **Tên kiểm thử** | Ma trận phân quyền Role theo Endpoint (admin-users) [Actor fixture=expired-jwt · role=MEMBER · token=expired] — GET /api/users/admin [ID-AUTHZ-0042] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Endpoint role matrix' khi 'admin-users' bằng dữ liệu 'GET /api/users/admin'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Actor fixture=expired-jwt; role=MEMBER; token=expired; valid endpoint body |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: GET /api/users/admin; principal/claims from Preconditions; body only if named in TestData. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: admin-users: Actor fixture=expired-jwt · role=MEMBER · token=expired — GET /api/users/admin]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: Actor fixture=expired-jwt · role=MEMBER · token=expired] Fixture values: Actor fixture=expired-jwt; role=MEMBER; token=expired; valid endpoint body; case input: GET /api/users/admin; request/action: GET /api/users/admin; principal/claims from Preconditions; body only if named in TestData |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 401. Đối chiếu status theo principal/role; route bị từ chối không được gọi service hoặc thay đổi DB. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: 401; action not executed [Đối chiếu cho biến thể: admin-users: Actor fixture=expired-jwt · role=MEMBER · token=expired — GET /api/users/admin] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: AuthController; UsersController role attributes; AppConstants.RoleGroups. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 43. ID-AUTHZ-0043 — Ma trận phân quyền Role theo Endpoint (admin-users) [Actor fixture=malformed-jwt · role=MEMBER · token=malformed] — GET /api/users/admin [ID-AUTHZ-0043]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 43 |
| 2 | **ID/Mã kiểm thử** | ID-AUTHZ-0043 |
| 3 | **Tên kiểm thử** | Ma trận phân quyền Role theo Endpoint (admin-users) [Actor fixture=malformed-jwt · role=MEMBER · token=malformed] — GET /api/users/admin [ID-AUTHZ-0043] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Endpoint role matrix' khi 'admin-users' bằng dữ liệu 'GET /api/users/admin'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Actor fixture=malformed-jwt; role=MEMBER; token=malformed; valid endpoint body |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: GET /api/users/admin; principal/claims from Preconditions; body only if named in TestData. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: admin-users: Actor fixture=malformed-jwt · role=MEMBER · token=malformed — GET /api/users/admin]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: Actor fixture=malformed-jwt · role=MEMBER · token=malformed] Fixture values: Actor fixture=malformed-jwt; role=MEMBER; token=malformed; valid endpoint body; case input: GET /api/users/admin; request/action: GET /api/users/admin; principal/claims from Preconditions; body only if named in TestData |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 401. Đối chiếu status theo principal/role; route bị từ chối không được gọi service hoặc thay đổi DB. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: 401; action not executed [Đối chiếu cho biến thể: admin-users: Actor fixture=malformed-jwt · role=MEMBER · token=malformed — GET /api/users/admin] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: AuthController; UsersController role attributes; AppConstants.RoleGroups. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 44. ID-AUTHZ-0044 — Ma trận phân quyền Role theo Endpoint (admin-users) [Actor fixture=guest · role=GUEST · token=valid] — GET /api/users/admin [ID-AUTHZ-0044]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 44 |
| 2 | **ID/Mã kiểm thử** | ID-AUTHZ-0044 |
| 3 | **Tên kiểm thử** | Ma trận phân quyền Role theo Endpoint (admin-users) [Actor fixture=guest · role=GUEST · token=valid] — GET /api/users/admin [ID-AUTHZ-0044] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Endpoint role matrix' khi 'admin-users' bằng dữ liệu 'GET /api/users/admin'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Actor fixture=guest; role=GUEST; token=valid; valid endpoint body |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: GET /api/users/admin; principal/claims from Preconditions; body only if named in TestData. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: admin-users: Actor fixture=guest · role=GUEST · token=valid — GET /api/users/admin]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: Actor fixture=guest · role=GUEST · token=valid] Fixture values: Actor fixture=guest; role=GUEST; token=valid; valid endpoint body; case input: GET /api/users/admin; request/action: GET /api/users/admin; principal/claims from Preconditions; body only if named in TestData |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 403. Đối chiếu status theo principal/role; route bị từ chối không được gọi service hoặc thay đổi DB. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: 403; role is not in authenticated roles [Đối chiếu cho biến thể: admin-users: Actor fixture=guest · role=GUEST · token=valid — GET /api/users/admin] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: AuthController; UsersController role attributes; AppConstants.RoleGroups. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 45. ID-AUTHZ-0045 — Ma trận phân quyền Role theo Endpoint (admin-users) [Actor fixture=member-active · role=MEMBER · token=valid] — GET /api/users/admin [ID-AUTHZ-0045]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 45 |
| 2 | **ID/Mã kiểm thử** | ID-AUTHZ-0045 |
| 3 | **Tên kiểm thử** | Ma trận phân quyền Role theo Endpoint (admin-users) [Actor fixture=member-active · role=MEMBER · token=valid] — GET /api/users/admin [ID-AUTHZ-0045] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Endpoint role matrix' khi 'admin-users' bằng dữ liệu 'GET /api/users/admin'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Actor fixture=member-active; role=MEMBER; token=valid; valid endpoint body |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: GET /api/users/admin; principal/claims from Preconditions; body only if named in TestData. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: admin-users: Actor fixture=member-active · role=MEMBER · token=valid — GET /api/users/admin]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: Actor fixture=member-active · role=MEMBER · token=valid] Fixture values: Actor fixture=member-active; role=MEMBER; token=valid; valid endpoint body; case input: GET /api/users/admin; request/action: GET /api/users/admin; principal/claims from Preconditions; body only if named in TestData |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 403. Đối chiếu status theo principal/role; route bị từ chối không được gọi service hoặc thay đổi DB. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: 403; no user/admin data returned [Đối chiếu cho biến thể: admin-users: Actor fixture=member-active · role=MEMBER · token=valid — GET /api/users/admin] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: AuthController; UsersController role attributes; AppConstants.RoleGroups. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 46. ID-AUTHZ-0046 — Ma trận phân quyền Role theo Endpoint (admin-users) [Actor fixture=member-expired · role=MEMBER · token=valid] — GET /api/users/admin [ID-AUTHZ-0046]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 46 |
| 2 | **ID/Mã kiểm thử** | ID-AUTHZ-0046 |
| 3 | **Tên kiểm thử** | Ma trận phân quyền Role theo Endpoint (admin-users) [Actor fixture=member-expired · role=MEMBER · token=valid] — GET /api/users/admin [ID-AUTHZ-0046] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Endpoint role matrix' khi 'admin-users' bằng dữ liệu 'GET /api/users/admin'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Actor fixture=member-expired; role=MEMBER; token=valid; valid endpoint body |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: GET /api/users/admin; principal/claims from Preconditions; body only if named in TestData. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: admin-users: Actor fixture=member-expired · role=MEMBER · token=valid — GET /api/users/admin]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: Actor fixture=member-expired · role=MEMBER · token=valid] Fixture values: Actor fixture=member-expired; role=MEMBER; token=valid; valid endpoint body; case input: GET /api/users/admin; request/action: GET /api/users/admin; principal/claims from Preconditions; body only if named in TestData |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 403. Đối chiếu status theo principal/role; route bị từ chối không được gọi service hoặc thay đổi DB. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: 403; no user/admin data returned [Đối chiếu cho biến thể: admin-users: Actor fixture=member-expired · role=MEMBER · token=valid — GET /api/users/admin] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: AuthController; UsersController role attributes; AppConstants.RoleGroups. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 47. ID-AUTHZ-0047 — Ma trận phân quyền Role theo Endpoint (admin-users) [Actor fixture=chef · role=CHEF · token=valid] — GET /api/users/admin [ID-AUTHZ-0047]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 47 |
| 2 | **ID/Mã kiểm thử** | ID-AUTHZ-0047 |
| 3 | **Tên kiểm thử** | Ma trận phân quyền Role theo Endpoint (admin-users) [Actor fixture=chef · role=CHEF · token=valid] — GET /api/users/admin [ID-AUTHZ-0047] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Endpoint role matrix' khi 'admin-users' bằng dữ liệu 'GET /api/users/admin'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Actor fixture=chef; role=CHEF; token=valid; valid endpoint body |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: GET /api/users/admin; principal/claims from Preconditions; body only if named in TestData. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: admin-users: Actor fixture=chef · role=CHEF · token=valid — GET /api/users/admin]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: Actor fixture=chef · role=CHEF · token=valid] Fixture values: Actor fixture=chef; role=CHEF; token=valid; valid endpoint body; case input: GET /api/users/admin; request/action: GET /api/users/admin; principal/claims from Preconditions; body only if named in TestData |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 403. Đối chiếu status theo principal/role; route bị từ chối không được gọi service hoặc thay đổi DB. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: 403; no user/admin data returned [Đối chiếu cho biến thể: admin-users: Actor fixture=chef · role=CHEF · token=valid — GET /api/users/admin] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: AuthController; UsersController role attributes; AppConstants.RoleGroups. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 48. ID-AUTHZ-0048 — Ma trận phân quyền Role theo Endpoint (admin-users) [Actor fixture=admin · role=ADMIN · token=valid] — GET /api/users/admin [ID-AUTHZ-0048]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 48 |
| 2 | **ID/Mã kiểm thử** | ID-AUTHZ-0048 |
| 3 | **Tên kiểm thử** | Ma trận phân quyền Role theo Endpoint (admin-users) [Actor fixture=admin · role=ADMIN · token=valid] — GET /api/users/admin [ID-AUTHZ-0048] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Endpoint role matrix' khi 'admin-users' bằng dữ liệu 'GET /api/users/admin'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Actor fixture=admin; role=ADMIN; token=valid; valid endpoint body |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: GET /api/users/admin; principal/claims from Preconditions; body only if named in TestData. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: admin-users: Actor fixture=admin · role=ADMIN · token=valid — GET /api/users/admin]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: Actor fixture=admin · role=ADMIN · token=valid] Fixture values: Actor fixture=admin; role=ADMIN; token=valid; valid endpoint body; case input: GET /api/users/admin; request/action: GET /api/users/admin; principal/claims from Preconditions; body only if named in TestData |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 200. Đối chiếu status theo principal/role; route bị từ chối không được gọi service hoặc thay đổi DB. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: 200; Admin authorization succeeds [Đối chiếu cho biến thể: admin-users: Actor fixture=admin · role=ADMIN · token=valid — GET /api/users/admin] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: AuthController; UsersController role attributes; AppConstants.RoleGroups. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 49. ID-AUTHZ-0049 — Ma trận phân quyền Role theo Endpoint (admin-revenue) [Actor fixture=anonymous · role= · token=none] — GET /api/users/admin/revenue [ID-AUTHZ-0049]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 49 |
| 2 | **ID/Mã kiểm thử** | ID-AUTHZ-0049 |
| 3 | **Tên kiểm thử** | Ma trận phân quyền Role theo Endpoint (admin-revenue) [Actor fixture=anonymous · role= · token=none] — GET /api/users/admin/revenue [ID-AUTHZ-0049] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Endpoint role matrix' khi 'admin-revenue' bằng dữ liệu 'GET /api/users/admin/revenue'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Actor fixture=anonymous; role=; token=none; valid endpoint body |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: GET /api/users/admin/revenue; principal/claims from Preconditions; body only if named in TestData. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: admin-revenue: Actor fixture=anonymous · role= · token=none — GET /api/users/admin/revenue]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: Actor fixture=anonymous · role= · token=none] Fixture values: Actor fixture=anonymous; role=; token=none; valid endpoint body; case input: GET /api/users/admin/revenue; request/action: GET /api/users/admin/revenue; principal/claims from Preconditions; body only if named in TestData |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 401. Đối chiếu status theo principal/role; route bị từ chối không được gọi service hoặc thay đổi DB. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: 401; action not executed [Đối chiếu cho biến thể: admin-revenue: Actor fixture=anonymous · role= · token=none — GET /api/users/admin/revenue] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: AuthController; UsersController role attributes; AppConstants.RoleGroups. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 50. ID-AUTHZ-0050 — Ma trận phân quyền Role theo Endpoint (admin-revenue) [Actor fixture=expired-jwt · role=MEMBER · token=expired] — GET /api/users/admin/revenue [ID-AUTHZ-0050]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 50 |
| 2 | **ID/Mã kiểm thử** | ID-AUTHZ-0050 |
| 3 | **Tên kiểm thử** | Ma trận phân quyền Role theo Endpoint (admin-revenue) [Actor fixture=expired-jwt · role=MEMBER · token=expired] — GET /api/users/admin/revenue [ID-AUTHZ-0050] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Endpoint role matrix' khi 'admin-revenue' bằng dữ liệu 'GET /api/users/admin/revenue'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Actor fixture=expired-jwt; role=MEMBER; token=expired; valid endpoint body |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: GET /api/users/admin/revenue; principal/claims from Preconditions; body only if named in TestData. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: admin-revenue: Actor fixture=expired-jwt · role=MEMBER · token=expired — GET /api/users/admin/revenue]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: Actor fixture=expired-jwt · role=MEMBER · token=expired] Fixture values: Actor fixture=expired-jwt; role=MEMBER; token=expired; valid endpoint body; case input: GET /api/users/admin/revenue; request/action: GET /api/users/admin/revenue; principal/claims from Preconditions; body only if named in TestData |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 401. Đối chiếu status theo principal/role; route bị từ chối không được gọi service hoặc thay đổi DB. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: 401; action not executed [Đối chiếu cho biến thể: admin-revenue: Actor fixture=expired-jwt · role=MEMBER · token=expired — GET /api/users/admin/revenue] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: AuthController; UsersController role attributes; AppConstants.RoleGroups. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 51. ID-AUTHZ-0051 — Ma trận phân quyền Role theo Endpoint (admin-revenue) [Actor fixture=malformed-jwt · role=MEMBER · token=malformed] — GET /api/users/admin/revenue [ID-AUTHZ-0051]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 51 |
| 2 | **ID/Mã kiểm thử** | ID-AUTHZ-0051 |
| 3 | **Tên kiểm thử** | Ma trận phân quyền Role theo Endpoint (admin-revenue) [Actor fixture=malformed-jwt · role=MEMBER · token=malformed] — GET /api/users/admin/revenue [ID-AUTHZ-0051] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Endpoint role matrix' khi 'admin-revenue' bằng dữ liệu 'GET /api/users/admin/revenue'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Actor fixture=malformed-jwt; role=MEMBER; token=malformed; valid endpoint body |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: GET /api/users/admin/revenue; principal/claims from Preconditions; body only if named in TestData. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: admin-revenue: Actor fixture=malformed-jwt · role=MEMBER · token=malformed — GET /api/users/admin/revenue]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: Actor fixture=malformed-jwt · role=MEMBER · token=malformed] Fixture values: Actor fixture=malformed-jwt; role=MEMBER; token=malformed; valid endpoint body; case input: GET /api/users/admin/revenue; request/action: GET /api/users/admin/revenue; principal/claims from Preconditions; body only if named in TestData |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 401. Đối chiếu status theo principal/role; route bị từ chối không được gọi service hoặc thay đổi DB. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: 401; action not executed [Đối chiếu cho biến thể: admin-revenue: Actor fixture=malformed-jwt · role=MEMBER · token=malformed — GET /api/users/admin/revenue] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: AuthController; UsersController role attributes; AppConstants.RoleGroups. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 52. ID-AUTHZ-0052 — Ma trận phân quyền Role theo Endpoint (admin-revenue) [Actor fixture=guest · role=GUEST · token=valid] — GET /api/users/admin/revenue [ID-AUTHZ-0052]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 52 |
| 2 | **ID/Mã kiểm thử** | ID-AUTHZ-0052 |
| 3 | **Tên kiểm thử** | Ma trận phân quyền Role theo Endpoint (admin-revenue) [Actor fixture=guest · role=GUEST · token=valid] — GET /api/users/admin/revenue [ID-AUTHZ-0052] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Endpoint role matrix' khi 'admin-revenue' bằng dữ liệu 'GET /api/users/admin/revenue'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Actor fixture=guest; role=GUEST; token=valid; valid endpoint body |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: GET /api/users/admin/revenue; principal/claims from Preconditions; body only if named in TestData. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: admin-revenue: Actor fixture=guest · role=GUEST · token=valid — GET /api/users/admin/revenue]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: Actor fixture=guest · role=GUEST · token=valid] Fixture values: Actor fixture=guest; role=GUEST; token=valid; valid endpoint body; case input: GET /api/users/admin/revenue; request/action: GET /api/users/admin/revenue; principal/claims from Preconditions; body only if named in TestData |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 403. Đối chiếu status theo principal/role; route bị từ chối không được gọi service hoặc thay đổi DB. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: 403; role is not in authenticated roles [Đối chiếu cho biến thể: admin-revenue: Actor fixture=guest · role=GUEST · token=valid — GET /api/users/admin/revenue] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: AuthController; UsersController role attributes; AppConstants.RoleGroups. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 53. ID-AUTHZ-0053 — Ma trận phân quyền Role theo Endpoint (admin-revenue) [Actor fixture=member-active · role=MEMBER · token=valid] — GET /api/users/admin/revenue [ID-AUTHZ-0053]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 53 |
| 2 | **ID/Mã kiểm thử** | ID-AUTHZ-0053 |
| 3 | **Tên kiểm thử** | Ma trận phân quyền Role theo Endpoint (admin-revenue) [Actor fixture=member-active · role=MEMBER · token=valid] — GET /api/users/admin/revenue [ID-AUTHZ-0053] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Endpoint role matrix' khi 'admin-revenue' bằng dữ liệu 'GET /api/users/admin/revenue'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Actor fixture=member-active; role=MEMBER; token=valid; valid endpoint body |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: GET /api/users/admin/revenue; principal/claims from Preconditions; body only if named in TestData. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: admin-revenue: Actor fixture=member-active · role=MEMBER · token=valid — GET /api/users/admin/revenue]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: Actor fixture=member-active · role=MEMBER · token=valid] Fixture values: Actor fixture=member-active; role=MEMBER; token=valid; valid endpoint body; case input: GET /api/users/admin/revenue; request/action: GET /api/users/admin/revenue; principal/claims from Preconditions; body only if named in TestData |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 403. Đối chiếu status theo principal/role; route bị từ chối không được gọi service hoặc thay đổi DB. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: 403; no user/admin data returned [Đối chiếu cho biến thể: admin-revenue: Actor fixture=member-active · role=MEMBER · token=valid — GET /api/users/admin/revenue] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: AuthController; UsersController role attributes; AppConstants.RoleGroups. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 54. ID-AUTHZ-0054 — Ma trận phân quyền Role theo Endpoint (admin-revenue) [Actor fixture=member-expired · role=MEMBER · token=valid] — GET /api/users/admin/revenue [ID-AUTHZ-0054]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 54 |
| 2 | **ID/Mã kiểm thử** | ID-AUTHZ-0054 |
| 3 | **Tên kiểm thử** | Ma trận phân quyền Role theo Endpoint (admin-revenue) [Actor fixture=member-expired · role=MEMBER · token=valid] — GET /api/users/admin/revenue [ID-AUTHZ-0054] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Endpoint role matrix' khi 'admin-revenue' bằng dữ liệu 'GET /api/users/admin/revenue'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Actor fixture=member-expired; role=MEMBER; token=valid; valid endpoint body |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: GET /api/users/admin/revenue; principal/claims from Preconditions; body only if named in TestData. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: admin-revenue: Actor fixture=member-expired · role=MEMBER · token=valid — GET /api/users/admin/revenue]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: Actor fixture=member-expired · role=MEMBER · token=valid] Fixture values: Actor fixture=member-expired; role=MEMBER; token=valid; valid endpoint body; case input: GET /api/users/admin/revenue; request/action: GET /api/users/admin/revenue; principal/claims from Preconditions; body only if named in TestData |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 403. Đối chiếu status theo principal/role; route bị từ chối không được gọi service hoặc thay đổi DB. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: 403; no user/admin data returned [Đối chiếu cho biến thể: admin-revenue: Actor fixture=member-expired · role=MEMBER · token=valid — GET /api/users/admin/revenue] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: AuthController; UsersController role attributes; AppConstants.RoleGroups. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 55. ID-AUTHZ-0055 — Ma trận phân quyền Role theo Endpoint (admin-revenue) [Actor fixture=chef · role=CHEF · token=valid] — GET /api/users/admin/revenue [ID-AUTHZ-0055]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 55 |
| 2 | **ID/Mã kiểm thử** | ID-AUTHZ-0055 |
| 3 | **Tên kiểm thử** | Ma trận phân quyền Role theo Endpoint (admin-revenue) [Actor fixture=chef · role=CHEF · token=valid] — GET /api/users/admin/revenue [ID-AUTHZ-0055] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Endpoint role matrix' khi 'admin-revenue' bằng dữ liệu 'GET /api/users/admin/revenue'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Actor fixture=chef; role=CHEF; token=valid; valid endpoint body |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: GET /api/users/admin/revenue; principal/claims from Preconditions; body only if named in TestData. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: admin-revenue: Actor fixture=chef · role=CHEF · token=valid — GET /api/users/admin/revenue]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: Actor fixture=chef · role=CHEF · token=valid] Fixture values: Actor fixture=chef; role=CHEF; token=valid; valid endpoint body; case input: GET /api/users/admin/revenue; request/action: GET /api/users/admin/revenue; principal/claims from Preconditions; body only if named in TestData |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 403. Đối chiếu status theo principal/role; route bị từ chối không được gọi service hoặc thay đổi DB. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: 403; no user/admin data returned [Đối chiếu cho biến thể: admin-revenue: Actor fixture=chef · role=CHEF · token=valid — GET /api/users/admin/revenue] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: AuthController; UsersController role attributes; AppConstants.RoleGroups. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 56. ID-AUTHZ-0056 — Ma trận phân quyền Role theo Endpoint (admin-revenue) [Actor fixture=admin · role=ADMIN · token=valid] — GET /api/users/admin/revenue [ID-AUTHZ-0056]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 56 |
| 2 | **ID/Mã kiểm thử** | ID-AUTHZ-0056 |
| 3 | **Tên kiểm thử** | Ma trận phân quyền Role theo Endpoint (admin-revenue) [Actor fixture=admin · role=ADMIN · token=valid] — GET /api/users/admin/revenue [ID-AUTHZ-0056] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Endpoint role matrix' khi 'admin-revenue' bằng dữ liệu 'GET /api/users/admin/revenue'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Actor fixture=admin; role=ADMIN; token=valid; valid endpoint body |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: GET /api/users/admin/revenue; principal/claims from Preconditions; body only if named in TestData. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: admin-revenue: Actor fixture=admin · role=ADMIN · token=valid — GET /api/users/admin/revenue]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: Actor fixture=admin · role=ADMIN · token=valid] Fixture values: Actor fixture=admin; role=ADMIN; token=valid; valid endpoint body; case input: GET /api/users/admin/revenue; request/action: GET /api/users/admin/revenue; principal/claims from Preconditions; body only if named in TestData |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 200. Đối chiếu status theo principal/role; route bị từ chối không được gọi service hoặc thay đổi DB. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: 200; Admin authorization succeeds [Đối chiếu cho biến thể: admin-revenue: Actor fixture=admin · role=ADMIN · token=valid — GET /api/users/admin/revenue] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: AuthController; UsersController role attributes; AppConstants.RoleGroups. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 57. ID-AUTHZ-0057 — Ma trận phân quyền Role theo Endpoint (chef-revenue) [Actor fixture=anonymous · role= · token=none] — GET /api/users/chef/revenue [ID-AUTHZ-0057]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 57 |
| 2 | **ID/Mã kiểm thử** | ID-AUTHZ-0057 |
| 3 | **Tên kiểm thử** | Ma trận phân quyền Role theo Endpoint (chef-revenue) [Actor fixture=anonymous · role= · token=none] — GET /api/users/chef/revenue [ID-AUTHZ-0057] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Endpoint role matrix' khi 'chef-revenue' bằng dữ liệu 'GET /api/users/chef/revenue'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Actor fixture=anonymous; role=; token=none; valid endpoint body |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: GET /api/users/chef/revenue; principal/claims from Preconditions; body only if named in TestData. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: chef-revenue: Actor fixture=anonymous · role= · token=none — GET /api/users/chef/revenue]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: Actor fixture=anonymous · role= · token=none] Fixture values: Actor fixture=anonymous; role=; token=none; valid endpoint body; case input: GET /api/users/chef/revenue; request/action: GET /api/users/chef/revenue; principal/claims from Preconditions; body only if named in TestData |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 401. Đối chiếu status theo principal/role; route bị từ chối không được gọi service hoặc thay đổi DB. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: 401; action not executed [Đối chiếu cho biến thể: chef-revenue: Actor fixture=anonymous · role= · token=none — GET /api/users/chef/revenue] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: AuthController; UsersController role attributes; AppConstants.RoleGroups. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 58. ID-AUTHZ-0058 — Ma trận phân quyền Role theo Endpoint (chef-revenue) [Actor fixture=expired-jwt · role=MEMBER · token=expired] — GET /api/users/chef/revenue [ID-AUTHZ-0058]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 58 |
| 2 | **ID/Mã kiểm thử** | ID-AUTHZ-0058 |
| 3 | **Tên kiểm thử** | Ma trận phân quyền Role theo Endpoint (chef-revenue) [Actor fixture=expired-jwt · role=MEMBER · token=expired] — GET /api/users/chef/revenue [ID-AUTHZ-0058] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Endpoint role matrix' khi 'chef-revenue' bằng dữ liệu 'GET /api/users/chef/revenue'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Actor fixture=expired-jwt; role=MEMBER; token=expired; valid endpoint body |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: GET /api/users/chef/revenue; principal/claims from Preconditions; body only if named in TestData. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: chef-revenue: Actor fixture=expired-jwt · role=MEMBER · token=expired — GET /api/users/chef/revenue]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: Actor fixture=expired-jwt · role=MEMBER · token=expired] Fixture values: Actor fixture=expired-jwt; role=MEMBER; token=expired; valid endpoint body; case input: GET /api/users/chef/revenue; request/action: GET /api/users/chef/revenue; principal/claims from Preconditions; body only if named in TestData |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 401. Đối chiếu status theo principal/role; route bị từ chối không được gọi service hoặc thay đổi DB. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: 401; action not executed [Đối chiếu cho biến thể: chef-revenue: Actor fixture=expired-jwt · role=MEMBER · token=expired — GET /api/users/chef/revenue] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: AuthController; UsersController role attributes; AppConstants.RoleGroups. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 59. ID-AUTHZ-0059 — Ma trận phân quyền Role theo Endpoint (chef-revenue) [Actor fixture=malformed-jwt · role=MEMBER · token=malformed] — GET /api/users/chef/revenue [ID-AUTHZ-0059]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 59 |
| 2 | **ID/Mã kiểm thử** | ID-AUTHZ-0059 |
| 3 | **Tên kiểm thử** | Ma trận phân quyền Role theo Endpoint (chef-revenue) [Actor fixture=malformed-jwt · role=MEMBER · token=malformed] — GET /api/users/chef/revenue [ID-AUTHZ-0059] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Endpoint role matrix' khi 'chef-revenue' bằng dữ liệu 'GET /api/users/chef/revenue'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Actor fixture=malformed-jwt; role=MEMBER; token=malformed; valid endpoint body |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: GET /api/users/chef/revenue; principal/claims from Preconditions; body only if named in TestData. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: chef-revenue: Actor fixture=malformed-jwt · role=MEMBER · token=malformed — GET /api/users/chef/revenue]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: Actor fixture=malformed-jwt · role=MEMBER · token=malformed] Fixture values: Actor fixture=malformed-jwt; role=MEMBER; token=malformed; valid endpoint body; case input: GET /api/users/chef/revenue; request/action: GET /api/users/chef/revenue; principal/claims from Preconditions; body only if named in TestData |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 401. Đối chiếu status theo principal/role; route bị từ chối không được gọi service hoặc thay đổi DB. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: 401; action not executed [Đối chiếu cho biến thể: chef-revenue: Actor fixture=malformed-jwt · role=MEMBER · token=malformed — GET /api/users/chef/revenue] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: AuthController; UsersController role attributes; AppConstants.RoleGroups. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 60. ID-AUTHZ-0060 — Ma trận phân quyền Role theo Endpoint (chef-revenue) [Actor fixture=guest · role=GUEST · token=valid] — GET /api/users/chef/revenue [ID-AUTHZ-0060]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 60 |
| 2 | **ID/Mã kiểm thử** | ID-AUTHZ-0060 |
| 3 | **Tên kiểm thử** | Ma trận phân quyền Role theo Endpoint (chef-revenue) [Actor fixture=guest · role=GUEST · token=valid] — GET /api/users/chef/revenue [ID-AUTHZ-0060] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Endpoint role matrix' khi 'chef-revenue' bằng dữ liệu 'GET /api/users/chef/revenue'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Actor fixture=guest; role=GUEST; token=valid; valid endpoint body |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: GET /api/users/chef/revenue; principal/claims from Preconditions; body only if named in TestData. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: chef-revenue: Actor fixture=guest · role=GUEST · token=valid — GET /api/users/chef/revenue]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: Actor fixture=guest · role=GUEST · token=valid] Fixture values: Actor fixture=guest; role=GUEST; token=valid; valid endpoint body; case input: GET /api/users/chef/revenue; request/action: GET /api/users/chef/revenue; principal/claims from Preconditions; body only if named in TestData |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 403. Đối chiếu status theo principal/role; route bị từ chối không được gọi service hoặc thay đổi DB. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: 403; role is not in authenticated roles [Đối chiếu cho biến thể: chef-revenue: Actor fixture=guest · role=GUEST · token=valid — GET /api/users/chef/revenue] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: AuthController; UsersController role attributes; AppConstants.RoleGroups. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 61. ID-AUTHZ-0061 — Ma trận phân quyền Role theo Endpoint (chef-revenue) [Actor fixture=member-active · role=MEMBER · token=valid] — GET /api/users/chef/revenue [ID-AUTHZ-0061]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 61 |
| 2 | **ID/Mã kiểm thử** | ID-AUTHZ-0061 |
| 3 | **Tên kiểm thử** | Ma trận phân quyền Role theo Endpoint (chef-revenue) [Actor fixture=member-active · role=MEMBER · token=valid] — GET /api/users/chef/revenue [ID-AUTHZ-0061] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Endpoint role matrix' khi 'chef-revenue' bằng dữ liệu 'GET /api/users/chef/revenue'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Actor fixture=member-active; role=MEMBER; token=valid; valid endpoint body |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: GET /api/users/chef/revenue; principal/claims from Preconditions; body only if named in TestData. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: chef-revenue: Actor fixture=member-active · role=MEMBER · token=valid — GET /api/users/chef/revenue]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: Actor fixture=member-active · role=MEMBER · token=valid] Fixture values: Actor fixture=member-active; role=MEMBER; token=valid; valid endpoint body; case input: GET /api/users/chef/revenue; request/action: GET /api/users/chef/revenue; principal/claims from Preconditions; body only if named in TestData |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 403. Đối chiếu status theo principal/role; route bị từ chối không được gọi service hoặc thay đổi DB. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: 403; no user/admin data returned [Đối chiếu cho biến thể: chef-revenue: Actor fixture=member-active · role=MEMBER · token=valid — GET /api/users/chef/revenue] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: AuthController; UsersController role attributes; AppConstants.RoleGroups. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 62. ID-AUTHZ-0062 — Ma trận phân quyền Role theo Endpoint (chef-revenue) [Actor fixture=member-expired · role=MEMBER · token=valid] — GET /api/users/chef/revenue [ID-AUTHZ-0062]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 62 |
| 2 | **ID/Mã kiểm thử** | ID-AUTHZ-0062 |
| 3 | **Tên kiểm thử** | Ma trận phân quyền Role theo Endpoint (chef-revenue) [Actor fixture=member-expired · role=MEMBER · token=valid] — GET /api/users/chef/revenue [ID-AUTHZ-0062] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Endpoint role matrix' khi 'chef-revenue' bằng dữ liệu 'GET /api/users/chef/revenue'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Actor fixture=member-expired; role=MEMBER; token=valid; valid endpoint body |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: GET /api/users/chef/revenue; principal/claims from Preconditions; body only if named in TestData. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: chef-revenue: Actor fixture=member-expired · role=MEMBER · token=valid — GET /api/users/chef/revenue]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: Actor fixture=member-expired · role=MEMBER · token=valid] Fixture values: Actor fixture=member-expired; role=MEMBER; token=valid; valid endpoint body; case input: GET /api/users/chef/revenue; request/action: GET /api/users/chef/revenue; principal/claims from Preconditions; body only if named in TestData |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 403. Đối chiếu status theo principal/role; route bị từ chối không được gọi service hoặc thay đổi DB. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: 403; no user/admin data returned [Đối chiếu cho biến thể: chef-revenue: Actor fixture=member-expired · role=MEMBER · token=valid — GET /api/users/chef/revenue] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: AuthController; UsersController role attributes; AppConstants.RoleGroups. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 63. ID-AUTHZ-0063 — Ma trận phân quyền Role theo Endpoint (chef-revenue) [Actor fixture=chef · role=CHEF · token=valid] — GET /api/users/chef/revenue [ID-AUTHZ-0063]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 63 |
| 2 | **ID/Mã kiểm thử** | ID-AUTHZ-0063 |
| 3 | **Tên kiểm thử** | Ma trận phân quyền Role theo Endpoint (chef-revenue) [Actor fixture=chef · role=CHEF · token=valid] — GET /api/users/chef/revenue [ID-AUTHZ-0063] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Endpoint role matrix' khi 'chef-revenue' bằng dữ liệu 'GET /api/users/chef/revenue'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Actor fixture=chef; role=CHEF; token=valid; valid endpoint body |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: GET /api/users/chef/revenue; principal/claims from Preconditions; body only if named in TestData. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: chef-revenue: Actor fixture=chef · role=CHEF · token=valid — GET /api/users/chef/revenue]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: Actor fixture=chef · role=CHEF · token=valid] Fixture values: Actor fixture=chef; role=CHEF; token=valid; valid endpoint body; case input: GET /api/users/chef/revenue; request/action: GET /api/users/chef/revenue; principal/claims from Preconditions; body only if named in TestData |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 200. Đối chiếu status theo principal/role; route bị từ chối không được gọi service hoặc thay đổi DB. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: 200; editorial-chef authorization succeeds [Đối chiếu cho biến thể: chef-revenue: Actor fixture=chef · role=CHEF · token=valid — GET /api/users/chef/revenue] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: AuthController; UsersController role attributes; AppConstants.RoleGroups. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 64. ID-AUTHZ-0064 — Ma trận phân quyền Role theo Endpoint (chef-revenue) [Actor fixture=admin · role=ADMIN · token=valid] — GET /api/users/chef/revenue [ID-AUTHZ-0064]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 64 |
| 2 | **ID/Mã kiểm thử** | ID-AUTHZ-0064 |
| 3 | **Tên kiểm thử** | Ma trận phân quyền Role theo Endpoint (chef-revenue) [Actor fixture=admin · role=ADMIN · token=valid] — GET /api/users/chef/revenue [ID-AUTHZ-0064] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Endpoint role matrix' khi 'chef-revenue' bằng dữ liệu 'GET /api/users/chef/revenue'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Actor fixture=admin; role=ADMIN; token=valid; valid endpoint body |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: GET /api/users/chef/revenue; principal/claims from Preconditions; body only if named in TestData. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: chef-revenue: Actor fixture=admin · role=ADMIN · token=valid — GET /api/users/chef/revenue]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: Actor fixture=admin · role=ADMIN · token=valid] Fixture values: Actor fixture=admin; role=ADMIN; token=valid; valid endpoint body; case input: GET /api/users/chef/revenue; request/action: GET /api/users/chef/revenue; principal/claims from Preconditions; body only if named in TestData |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 200. Đối chiếu status theo principal/role; route bị từ chối không được gọi service hoặc thay đổi DB. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: 200; editorial-chef authorization succeeds [Đối chiếu cho biến thể: chef-revenue: Actor fixture=admin · role=ADMIN · token=valid — GET /api/users/chef/revenue] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: AuthController; UsersController role attributes; AppConstants.RoleGroups. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 65. ID-AUTHZ-0065 — Ma trận phân quyền Role theo Endpoint (role-update) [Actor fixture=anonymous · role= · token=none] — POST/PUT /api/users/admin/2002/role [ID-AUTHZ-0065]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 65 |
| 2 | **ID/Mã kiểm thử** | ID-AUTHZ-0065 |
| 3 | **Tên kiểm thử** | Ma trận phân quyền Role theo Endpoint (role-update) [Actor fixture=anonymous · role= · token=none] — POST/PUT /api/users/admin/2002/role [ID-AUTHZ-0065] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Endpoint role matrix' khi 'role-update' bằng dữ liệu 'POST/PUT /api/users/admin/2002/role'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Actor fixture=anonymous; role=; token=none; valid endpoint body |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: PUT /api/users/admin/2002/role; principal/claims from Preconditions; body only if named in TestData. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: role-update: Actor fixture=anonymous · role= · token=none — POST/PUT /api/users/admin/2002/role]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: Actor fixture=anonymous · role= · token=none] Fixture values: Actor fixture=anonymous; role=; token=none; valid endpoint body; case input: POST/PUT /api/users/admin/2002/role; request/action: PUT /api/users/admin/2002/role; principal/claims from Preconditions; body only if named in TestData |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 401. Đối chiếu status theo principal/role; route bị từ chối không được gọi service hoặc thay đổi DB. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: 401; action not executed [Đối chiếu cho biến thể: role-update: Actor fixture=anonymous · role= · token=none — POST/PUT /api/users/admin/2002/role] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: AuthController; UsersController role attributes; AppConstants.RoleGroups. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 66. ID-AUTHZ-0066 — Ma trận phân quyền Role theo Endpoint (role-update) [Actor fixture=expired-jwt · role=MEMBER · token=expired] — POST/PUT /api/users/admin/2002/role [ID-AUTHZ-0066]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 66 |
| 2 | **ID/Mã kiểm thử** | ID-AUTHZ-0066 |
| 3 | **Tên kiểm thử** | Ma trận phân quyền Role theo Endpoint (role-update) [Actor fixture=expired-jwt · role=MEMBER · token=expired] — POST/PUT /api/users/admin/2002/role [ID-AUTHZ-0066] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Endpoint role matrix' khi 'role-update' bằng dữ liệu 'POST/PUT /api/users/admin/2002/role'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Actor fixture=expired-jwt; role=MEMBER; token=expired; valid endpoint body |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: PUT /api/users/admin/2002/role; principal/claims from Preconditions; body only if named in TestData. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: role-update: Actor fixture=expired-jwt · role=MEMBER · token=expired — POST/PUT /api/users/admin/2002/role]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: Actor fixture=expired-jwt · role=MEMBER · token=expired] Fixture values: Actor fixture=expired-jwt; role=MEMBER; token=expired; valid endpoint body; case input: POST/PUT /api/users/admin/2002/role; request/action: PUT /api/users/admin/2002/role; principal/claims from Preconditions; body only if named in TestData |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 401. Đối chiếu status theo principal/role; route bị từ chối không được gọi service hoặc thay đổi DB. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: 401; action not executed [Đối chiếu cho biến thể: role-update: Actor fixture=expired-jwt · role=MEMBER · token=expired — POST/PUT /api/users/admin/2002/role] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: AuthController; UsersController role attributes; AppConstants.RoleGroups. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 67. ID-AUTHZ-0067 — Ma trận phân quyền Role theo Endpoint (role-update) [Actor fixture=malformed-jwt · role=MEMBER · token=malformed] — POST/PUT /api/users/admin/2002/role [ID-AUTHZ-0067]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 67 |
| 2 | **ID/Mã kiểm thử** | ID-AUTHZ-0067 |
| 3 | **Tên kiểm thử** | Ma trận phân quyền Role theo Endpoint (role-update) [Actor fixture=malformed-jwt · role=MEMBER · token=malformed] — POST/PUT /api/users/admin/2002/role [ID-AUTHZ-0067] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Endpoint role matrix' khi 'role-update' bằng dữ liệu 'POST/PUT /api/users/admin/2002/role'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Actor fixture=malformed-jwt; role=MEMBER; token=malformed; valid endpoint body |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: PUT /api/users/admin/2002/role; principal/claims from Preconditions; body only if named in TestData. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: role-update: Actor fixture=malformed-jwt · role=MEMBER · token=malformed — POST/PUT /api/users/admin/2002/role]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: Actor fixture=malformed-jwt · role=MEMBER · token=malformed] Fixture values: Actor fixture=malformed-jwt; role=MEMBER; token=malformed; valid endpoint body; case input: POST/PUT /api/users/admin/2002/role; request/action: PUT /api/users/admin/2002/role; principal/claims from Preconditions; body only if named in TestData |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 401. Đối chiếu status theo principal/role; route bị từ chối không được gọi service hoặc thay đổi DB. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: 401; action not executed [Đối chiếu cho biến thể: role-update: Actor fixture=malformed-jwt · role=MEMBER · token=malformed — POST/PUT /api/users/admin/2002/role] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: AuthController; UsersController role attributes; AppConstants.RoleGroups. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 68. ID-AUTHZ-0068 — Ma trận phân quyền Role theo Endpoint (role-update) [Actor fixture=guest · role=GUEST · token=valid] — POST/PUT /api/users/admin/2002/role [ID-AUTHZ-0068]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 68 |
| 2 | **ID/Mã kiểm thử** | ID-AUTHZ-0068 |
| 3 | **Tên kiểm thử** | Ma trận phân quyền Role theo Endpoint (role-update) [Actor fixture=guest · role=GUEST · token=valid] — POST/PUT /api/users/admin/2002/role [ID-AUTHZ-0068] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Endpoint role matrix' khi 'role-update' bằng dữ liệu 'POST/PUT /api/users/admin/2002/role'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Actor fixture=guest; role=GUEST; token=valid; valid endpoint body |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: PUT /api/users/admin/2002/role; principal/claims from Preconditions; body only if named in TestData. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: role-update: Actor fixture=guest · role=GUEST · token=valid — POST/PUT /api/users/admin/2002/role]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: Actor fixture=guest · role=GUEST · token=valid] Fixture values: Actor fixture=guest; role=GUEST; token=valid; valid endpoint body; case input: POST/PUT /api/users/admin/2002/role; request/action: PUT /api/users/admin/2002/role; principal/claims from Preconditions; body only if named in TestData |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 403. Đối chiếu status theo principal/role; route bị từ chối không được gọi service hoặc thay đổi DB. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: 403; role is not in authenticated roles [Đối chiếu cho biến thể: role-update: Actor fixture=guest · role=GUEST · token=valid — POST/PUT /api/users/admin/2002/role] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: AuthController; UsersController role attributes; AppConstants.RoleGroups. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 69. ID-AUTHZ-0069 — Ma trận phân quyền Role theo Endpoint (role-update) [Actor fixture=member-active · role=MEMBER · token=valid] — POST/PUT /api/users/admin/2002/role [ID-AUTHZ-0069]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 69 |
| 2 | **ID/Mã kiểm thử** | ID-AUTHZ-0069 |
| 3 | **Tên kiểm thử** | Ma trận phân quyền Role theo Endpoint (role-update) [Actor fixture=member-active · role=MEMBER · token=valid] — POST/PUT /api/users/admin/2002/role [ID-AUTHZ-0069] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Endpoint role matrix' khi 'role-update' bằng dữ liệu 'POST/PUT /api/users/admin/2002/role'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Actor fixture=member-active; role=MEMBER; token=valid; valid endpoint body |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: PUT /api/users/admin/2002/role; principal/claims from Preconditions; body only if named in TestData. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: role-update: Actor fixture=member-active · role=MEMBER · token=valid — POST/PUT /api/users/admin/2002/role]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: Actor fixture=member-active · role=MEMBER · token=valid] Fixture values: Actor fixture=member-active; role=MEMBER; token=valid; valid endpoint body; case input: POST/PUT /api/users/admin/2002/role; request/action: PUT /api/users/admin/2002/role; principal/claims from Preconditions; body only if named in TestData |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 403. Đối chiếu status theo principal/role; route bị từ chối không được gọi service hoặc thay đổi DB. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: 403; no user/admin data returned [Đối chiếu cho biến thể: role-update: Actor fixture=member-active · role=MEMBER · token=valid — POST/PUT /api/users/admin/2002/role] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: AuthController; UsersController role attributes; AppConstants.RoleGroups. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 70. ID-AUTHZ-0070 — Ma trận phân quyền Role theo Endpoint (role-update) [Actor fixture=member-expired · role=MEMBER · token=valid] — POST/PUT /api/users/admin/2002/role [ID-AUTHZ-0070]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 70 |
| 2 | **ID/Mã kiểm thử** | ID-AUTHZ-0070 |
| 3 | **Tên kiểm thử** | Ma trận phân quyền Role theo Endpoint (role-update) [Actor fixture=member-expired · role=MEMBER · token=valid] — POST/PUT /api/users/admin/2002/role [ID-AUTHZ-0070] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Endpoint role matrix' khi 'role-update' bằng dữ liệu 'POST/PUT /api/users/admin/2002/role'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Actor fixture=member-expired; role=MEMBER; token=valid; valid endpoint body |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: PUT /api/users/admin/2002/role; principal/claims from Preconditions; body only if named in TestData. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: role-update: Actor fixture=member-expired · role=MEMBER · token=valid — POST/PUT /api/users/admin/2002/role]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: Actor fixture=member-expired · role=MEMBER · token=valid] Fixture values: Actor fixture=member-expired; role=MEMBER; token=valid; valid endpoint body; case input: POST/PUT /api/users/admin/2002/role; request/action: PUT /api/users/admin/2002/role; principal/claims from Preconditions; body only if named in TestData |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 403. Đối chiếu status theo principal/role; route bị từ chối không được gọi service hoặc thay đổi DB. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: 403; no user/admin data returned [Đối chiếu cho biến thể: role-update: Actor fixture=member-expired · role=MEMBER · token=valid — POST/PUT /api/users/admin/2002/role] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: AuthController; UsersController role attributes; AppConstants.RoleGroups. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 71. ID-AUTHZ-0071 — Ma trận phân quyền Role theo Endpoint (role-update) [Actor fixture=chef · role=CHEF · token=valid] — POST/PUT /api/users/admin/2002/role [ID-AUTHZ-0071]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 71 |
| 2 | **ID/Mã kiểm thử** | ID-AUTHZ-0071 |
| 3 | **Tên kiểm thử** | Ma trận phân quyền Role theo Endpoint (role-update) [Actor fixture=chef · role=CHEF · token=valid] — POST/PUT /api/users/admin/2002/role [ID-AUTHZ-0071] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Endpoint role matrix' khi 'role-update' bằng dữ liệu 'POST/PUT /api/users/admin/2002/role'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Actor fixture=chef; role=CHEF; token=valid; valid endpoint body |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: PUT /api/users/admin/2002/role; principal/claims from Preconditions; body only if named in TestData. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: role-update: Actor fixture=chef · role=CHEF · token=valid — POST/PUT /api/users/admin/2002/role]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: Actor fixture=chef · role=CHEF · token=valid] Fixture values: Actor fixture=chef; role=CHEF; token=valid; valid endpoint body; case input: POST/PUT /api/users/admin/2002/role; request/action: PUT /api/users/admin/2002/role; principal/claims from Preconditions; body only if named in TestData |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 403. Đối chiếu status theo principal/role; route bị từ chối không được gọi service hoặc thay đổi DB. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: 403; no user/admin data returned [Đối chiếu cho biến thể: role-update: Actor fixture=chef · role=CHEF · token=valid — POST/PUT /api/users/admin/2002/role] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: AuthController; UsersController role attributes; AppConstants.RoleGroups. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 72. ID-AUTHZ-0072 — Ma trận phân quyền Role theo Endpoint (role-update) [Actor fixture=admin · role=ADMIN · token=valid] — POST/PUT /api/users/admin/2002/role [ID-AUTHZ-0072]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 72 |
| 2 | **ID/Mã kiểm thử** | ID-AUTHZ-0072 |
| 3 | **Tên kiểm thử** | Ma trận phân quyền Role theo Endpoint (role-update) [Actor fixture=admin · role=ADMIN · token=valid] — POST/PUT /api/users/admin/2002/role [ID-AUTHZ-0072] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Endpoint role matrix' khi 'role-update' bằng dữ liệu 'POST/PUT /api/users/admin/2002/role'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Actor fixture=admin; role=ADMIN; token=valid; valid endpoint body |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: PUT /api/users/admin/2002/role; principal/claims from Preconditions; body only if named in TestData. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: role-update: Actor fixture=admin · role=ADMIN · token=valid — POST/PUT /api/users/admin/2002/role]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: Actor fixture=admin · role=ADMIN · token=valid] Fixture values: Actor fixture=admin; role=ADMIN; token=valid; valid endpoint body; case input: POST/PUT /api/users/admin/2002/role; request/action: PUT /api/users/admin/2002/role; principal/claims from Preconditions; body only if named in TestData |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 200. Đối chiếu status theo principal/role; route bị từ chối không được gọi service hoặc thay đổi DB. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: 200; Admin authorization succeeds [Đối chiếu cho biến thể: role-update: Actor fixture=admin · role=ADMIN · token=valid — POST/PUT /api/users/admin/2002/role] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: AuthController; UsersController role attributes; AppConstants.RoleGroups. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 73. ID-AUTHZ-0073 — Ma trận phân quyền Role theo Endpoint (create-chef) [Actor fixture=anonymous · role= · token=none] — POST/PUT /api/users/admin/chefs [ID-AUTHZ-0073]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 73 |
| 2 | **ID/Mã kiểm thử** | ID-AUTHZ-0073 |
| 3 | **Tên kiểm thử** | Ma trận phân quyền Role theo Endpoint (create-chef) [Actor fixture=anonymous · role= · token=none] — POST/PUT /api/users/admin/chefs [ID-AUTHZ-0073] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Endpoint role matrix' khi 'create-chef' bằng dữ liệu 'POST/PUT /api/users/admin/chefs'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Actor fixture=anonymous; role=; token=none; valid endpoint body |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: PUT /api/users/admin/chefs; principal/claims from Preconditions; body only if named in TestData. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: create-chef: Actor fixture=anonymous · role= · token=none — POST/PUT /api/users/admin/chefs]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: Actor fixture=anonymous · role= · token=none] Fixture values: Actor fixture=anonymous; role=; token=none; valid endpoint body; case input: POST/PUT /api/users/admin/chefs; request/action: PUT /api/users/admin/chefs; principal/claims from Preconditions; body only if named in TestData |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 401. Đối chiếu status theo principal/role; route bị từ chối không được gọi service hoặc thay đổi DB. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: 401; action not executed [Đối chiếu cho biến thể: create-chef: Actor fixture=anonymous · role= · token=none — POST/PUT /api/users/admin/chefs] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: AuthController; UsersController role attributes; AppConstants.RoleGroups. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 74. ID-AUTHZ-0074 — Ma trận phân quyền Role theo Endpoint (create-chef) [Actor fixture=expired-jwt · role=MEMBER · token=expired] — POST/PUT /api/users/admin/chefs [ID-AUTHZ-0074]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 74 |
| 2 | **ID/Mã kiểm thử** | ID-AUTHZ-0074 |
| 3 | **Tên kiểm thử** | Ma trận phân quyền Role theo Endpoint (create-chef) [Actor fixture=expired-jwt · role=MEMBER · token=expired] — POST/PUT /api/users/admin/chefs [ID-AUTHZ-0074] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Endpoint role matrix' khi 'create-chef' bằng dữ liệu 'POST/PUT /api/users/admin/chefs'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Actor fixture=expired-jwt; role=MEMBER; token=expired; valid endpoint body |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: PUT /api/users/admin/chefs; principal/claims from Preconditions; body only if named in TestData. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: create-chef: Actor fixture=expired-jwt · role=MEMBER · token=expired — POST/PUT /api/users/admin/chefs]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: Actor fixture=expired-jwt · role=MEMBER · token=expired] Fixture values: Actor fixture=expired-jwt; role=MEMBER; token=expired; valid endpoint body; case input: POST/PUT /api/users/admin/chefs; request/action: PUT /api/users/admin/chefs; principal/claims from Preconditions; body only if named in TestData |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 401. Đối chiếu status theo principal/role; route bị từ chối không được gọi service hoặc thay đổi DB. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: 401; action not executed [Đối chiếu cho biến thể: create-chef: Actor fixture=expired-jwt · role=MEMBER · token=expired — POST/PUT /api/users/admin/chefs] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: AuthController; UsersController role attributes; AppConstants.RoleGroups. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 75. ID-AUTHZ-0075 — Ma trận phân quyền Role theo Endpoint (create-chef) [Actor fixture=malformed-jwt · role=MEMBER · token=malformed] — POST/PUT /api/users/admin/chefs [ID-AUTHZ-0075]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 75 |
| 2 | **ID/Mã kiểm thử** | ID-AUTHZ-0075 |
| 3 | **Tên kiểm thử** | Ma trận phân quyền Role theo Endpoint (create-chef) [Actor fixture=malformed-jwt · role=MEMBER · token=malformed] — POST/PUT /api/users/admin/chefs [ID-AUTHZ-0075] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Endpoint role matrix' khi 'create-chef' bằng dữ liệu 'POST/PUT /api/users/admin/chefs'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Actor fixture=malformed-jwt; role=MEMBER; token=malformed; valid endpoint body |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: PUT /api/users/admin/chefs; principal/claims from Preconditions; body only if named in TestData. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: create-chef: Actor fixture=malformed-jwt · role=MEMBER · token=malformed — POST/PUT /api/users/admin/chefs]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: Actor fixture=malformed-jwt · role=MEMBER · token=malformed] Fixture values: Actor fixture=malformed-jwt; role=MEMBER; token=malformed; valid endpoint body; case input: POST/PUT /api/users/admin/chefs; request/action: PUT /api/users/admin/chefs; principal/claims from Preconditions; body only if named in TestData |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 401. Đối chiếu status theo principal/role; route bị từ chối không được gọi service hoặc thay đổi DB. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: 401; action not executed [Đối chiếu cho biến thể: create-chef: Actor fixture=malformed-jwt · role=MEMBER · token=malformed — POST/PUT /api/users/admin/chefs] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: AuthController; UsersController role attributes; AppConstants.RoleGroups. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 76. ID-AUTHZ-0076 — Ma trận phân quyền Role theo Endpoint (create-chef) [Actor fixture=guest · role=GUEST · token=valid] — POST/PUT /api/users/admin/chefs [ID-AUTHZ-0076]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 76 |
| 2 | **ID/Mã kiểm thử** | ID-AUTHZ-0076 |
| 3 | **Tên kiểm thử** | Ma trận phân quyền Role theo Endpoint (create-chef) [Actor fixture=guest · role=GUEST · token=valid] — POST/PUT /api/users/admin/chefs [ID-AUTHZ-0076] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Endpoint role matrix' khi 'create-chef' bằng dữ liệu 'POST/PUT /api/users/admin/chefs'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Actor fixture=guest; role=GUEST; token=valid; valid endpoint body |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: PUT /api/users/admin/chefs; principal/claims from Preconditions; body only if named in TestData. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: create-chef: Actor fixture=guest · role=GUEST · token=valid — POST/PUT /api/users/admin/chefs]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: Actor fixture=guest · role=GUEST · token=valid] Fixture values: Actor fixture=guest; role=GUEST; token=valid; valid endpoint body; case input: POST/PUT /api/users/admin/chefs; request/action: PUT /api/users/admin/chefs; principal/claims from Preconditions; body only if named in TestData |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 403. Đối chiếu status theo principal/role; route bị từ chối không được gọi service hoặc thay đổi DB. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: 403; role is not in authenticated roles [Đối chiếu cho biến thể: create-chef: Actor fixture=guest · role=GUEST · token=valid — POST/PUT /api/users/admin/chefs] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: AuthController; UsersController role attributes; AppConstants.RoleGroups. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 77. ID-AUTHZ-0077 — Ma trận phân quyền Role theo Endpoint (create-chef) [Actor fixture=member-active · role=MEMBER · token=valid] — POST/PUT /api/users/admin/chefs [ID-AUTHZ-0077]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 77 |
| 2 | **ID/Mã kiểm thử** | ID-AUTHZ-0077 |
| 3 | **Tên kiểm thử** | Ma trận phân quyền Role theo Endpoint (create-chef) [Actor fixture=member-active · role=MEMBER · token=valid] — POST/PUT /api/users/admin/chefs [ID-AUTHZ-0077] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Endpoint role matrix' khi 'create-chef' bằng dữ liệu 'POST/PUT /api/users/admin/chefs'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Actor fixture=member-active; role=MEMBER; token=valid; valid endpoint body |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: PUT /api/users/admin/chefs; principal/claims from Preconditions; body only if named in TestData. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: create-chef: Actor fixture=member-active · role=MEMBER · token=valid — POST/PUT /api/users/admin/chefs]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: Actor fixture=member-active · role=MEMBER · token=valid] Fixture values: Actor fixture=member-active; role=MEMBER; token=valid; valid endpoint body; case input: POST/PUT /api/users/admin/chefs; request/action: PUT /api/users/admin/chefs; principal/claims from Preconditions; body only if named in TestData |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 403. Đối chiếu status theo principal/role; route bị từ chối không được gọi service hoặc thay đổi DB. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: 403; no user/admin data returned [Đối chiếu cho biến thể: create-chef: Actor fixture=member-active · role=MEMBER · token=valid — POST/PUT /api/users/admin/chefs] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: AuthController; UsersController role attributes; AppConstants.RoleGroups. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 78. ID-AUTHZ-0078 — Ma trận phân quyền Role theo Endpoint (create-chef) [Actor fixture=member-expired · role=MEMBER · token=valid] — POST/PUT /api/users/admin/chefs [ID-AUTHZ-0078]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 78 |
| 2 | **ID/Mã kiểm thử** | ID-AUTHZ-0078 |
| 3 | **Tên kiểm thử** | Ma trận phân quyền Role theo Endpoint (create-chef) [Actor fixture=member-expired · role=MEMBER · token=valid] — POST/PUT /api/users/admin/chefs [ID-AUTHZ-0078] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Endpoint role matrix' khi 'create-chef' bằng dữ liệu 'POST/PUT /api/users/admin/chefs'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Actor fixture=member-expired; role=MEMBER; token=valid; valid endpoint body |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: PUT /api/users/admin/chefs; principal/claims from Preconditions; body only if named in TestData. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: create-chef: Actor fixture=member-expired · role=MEMBER · token=valid — POST/PUT /api/users/admin/chefs]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: Actor fixture=member-expired · role=MEMBER · token=valid] Fixture values: Actor fixture=member-expired; role=MEMBER; token=valid; valid endpoint body; case input: POST/PUT /api/users/admin/chefs; request/action: PUT /api/users/admin/chefs; principal/claims from Preconditions; body only if named in TestData |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 403. Đối chiếu status theo principal/role; route bị từ chối không được gọi service hoặc thay đổi DB. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: 403; no user/admin data returned [Đối chiếu cho biến thể: create-chef: Actor fixture=member-expired · role=MEMBER · token=valid — POST/PUT /api/users/admin/chefs] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: AuthController; UsersController role attributes; AppConstants.RoleGroups. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 79. ID-AUTHZ-0079 — Ma trận phân quyền Role theo Endpoint (create-chef) [Actor fixture=chef · role=CHEF · token=valid] — POST/PUT /api/users/admin/chefs [ID-AUTHZ-0079]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 79 |
| 2 | **ID/Mã kiểm thử** | ID-AUTHZ-0079 |
| 3 | **Tên kiểm thử** | Ma trận phân quyền Role theo Endpoint (create-chef) [Actor fixture=chef · role=CHEF · token=valid] — POST/PUT /api/users/admin/chefs [ID-AUTHZ-0079] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Endpoint role matrix' khi 'create-chef' bằng dữ liệu 'POST/PUT /api/users/admin/chefs'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Actor fixture=chef; role=CHEF; token=valid; valid endpoint body |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: PUT /api/users/admin/chefs; principal/claims from Preconditions; body only if named in TestData. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: create-chef: Actor fixture=chef · role=CHEF · token=valid — POST/PUT /api/users/admin/chefs]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: Actor fixture=chef · role=CHEF · token=valid] Fixture values: Actor fixture=chef; role=CHEF; token=valid; valid endpoint body; case input: POST/PUT /api/users/admin/chefs; request/action: PUT /api/users/admin/chefs; principal/claims from Preconditions; body only if named in TestData |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 403. Đối chiếu status theo principal/role; route bị từ chối không được gọi service hoặc thay đổi DB. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: 403; no user/admin data returned [Đối chiếu cho biến thể: create-chef: Actor fixture=chef · role=CHEF · token=valid — POST/PUT /api/users/admin/chefs] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: AuthController; UsersController role attributes; AppConstants.RoleGroups. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 80. ID-AUTHZ-0080 — Ma trận phân quyền Role theo Endpoint (create-chef) [Actor fixture=admin · role=ADMIN · token=valid] — POST/PUT /api/users/admin/chefs [ID-AUTHZ-0080]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 80 |
| 2 | **ID/Mã kiểm thử** | ID-AUTHZ-0080 |
| 3 | **Tên kiểm thử** | Ma trận phân quyền Role theo Endpoint (create-chef) [Actor fixture=admin · role=ADMIN · token=valid] — POST/PUT /api/users/admin/chefs [ID-AUTHZ-0080] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Endpoint role matrix' khi 'create-chef' bằng dữ liệu 'POST/PUT /api/users/admin/chefs'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Actor fixture=admin; role=ADMIN; token=valid; valid endpoint body |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: PUT /api/users/admin/chefs; principal/claims from Preconditions; body only if named in TestData. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: create-chef: Actor fixture=admin · role=ADMIN · token=valid — POST/PUT /api/users/admin/chefs]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: Actor fixture=admin · role=ADMIN · token=valid] Fixture values: Actor fixture=admin; role=ADMIN; token=valid; valid endpoint body; case input: POST/PUT /api/users/admin/chefs; request/action: PUT /api/users/admin/chefs; principal/claims from Preconditions; body only if named in TestData |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 201. Đối chiếu status theo principal/role; route bị từ chối không được gọi service hoặc thay đổi DB. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: 201; Admin authorization succeeds [Đối chiếu cho biến thể: create-chef: Actor fixture=admin · role=ADMIN · token=valid — POST/PUT /api/users/admin/chefs] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: AuthController; UsersController role attributes; AppConstants.RoleGroups. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 81. ID-AUTHZ-0081 — Từ chối Bearer JWT không hợp lệ [Test signing key/issuer/audience configured · no action side effects] — tokenVariant=missing-token; endpoint=/api/auth/me [ID-AUTHZ-0081]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 81 |
| 2 | **ID/Mã kiểm thử** | ID-AUTHZ-0081 |
| 3 | **Tên kiểm thử** | Từ chối Bearer JWT không hợp lệ [Test signing key/issuer/audience configured · no action side effects] — tokenVariant=missing-token; endpoint=/api/auth/me [ID-AUTHZ-0081] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'JWT rejection matrix' khi 'Invalid bearer token on authenticated route' bằng dữ liệu 'tokenVariant=missing-token; endpoint=/api/auth/me'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Test signing key/issuer/audience configured; no action side effects |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: ; principal/claims from Preconditions; body only if named in TestData. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Invalid bearer token on authenticated route: Test signing key/issuer/audience configured · no action side effects — tokenVariant=missing-token; endpoint=/api/auth/me]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: Test signing key/issuer/audience configured · no action side effects] Fixture values: Test signing key/issuer/audience configured; no action side effects; case input: tokenVariant=missing-token; endpoint=/api/auth/me; request/action: ; principal/claims from Preconditions; body only if named in TestData |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 401. Đối chiếu status theo principal/role; route bị từ chối không được gọi service hoặc thay đổi DB. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: 401; no profile/password/subscription write; no exception details or token echo [Đối chiếu cho biến thể: Invalid bearer token on authenticated route: Test signing key/issuer/audience configured · no action side effects — tokenVariant=missing-token; endpoint=/api/auth/me] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: JWT Bearer TokenValidationParameters; backend/Program.cs. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 82. ID-AUTHZ-0082 — Từ chối Bearer JWT không hợp lệ [Test signing key/issuer/audience configured · no action side effects] — tokenVariant=missing-token; endpoint=/api/users/profile [ID-AUTHZ-0082]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 82 |
| 2 | **ID/Mã kiểm thử** | ID-AUTHZ-0082 |
| 3 | **Tên kiểm thử** | Từ chối Bearer JWT không hợp lệ [Test signing key/issuer/audience configured · no action side effects] — tokenVariant=missing-token; endpoint=/api/users/profile [ID-AUTHZ-0082] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'JWT rejection matrix' khi 'Invalid bearer token on authenticated route' bằng dữ liệu 'tokenVariant=missing-token; endpoint=/api/users/profile'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Test signing key/issuer/audience configured; no action side effects |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: ; principal/claims from Preconditions; body only if named in TestData. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Invalid bearer token on authenticated route: Test signing key/issuer/audience configured · no action side effects — tokenVariant=missing-token; endpoint=/api/users/profile]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: Test signing key/issuer/audience configured · no action side effects] Fixture values: Test signing key/issuer/audience configured; no action side effects; case input: tokenVariant=missing-token; endpoint=/api/users/profile; request/action: ; principal/claims from Preconditions; body only if named in TestData |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 401. Đối chiếu status theo principal/role; route bị từ chối không được gọi service hoặc thay đổi DB. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: 401; no profile/password/subscription write; no exception details or token echo [Đối chiếu cho biến thể: Invalid bearer token on authenticated route: Test signing key/issuer/audience configured · no action side effects — tokenVariant=missing-token; endpoint=/api/users/profile] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: JWT Bearer TokenValidationParameters; backend/Program.cs. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 83. ID-AUTHZ-0083 — Từ chối Bearer JWT không hợp lệ [Test signing key/issuer/audience configured · no action side effects] — tokenVariant=missing-token; endpoint=/api/users/change-password [ID-AUTHZ-0083]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 83 |
| 2 | **ID/Mã kiểm thử** | ID-AUTHZ-0083 |
| 3 | **Tên kiểm thử** | Từ chối Bearer JWT không hợp lệ [Test signing key/issuer/audience configured · no action side effects] — tokenVariant=missing-token; endpoint=/api/users/change-password [ID-AUTHZ-0083] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'JWT rejection matrix' khi 'Invalid bearer token on authenticated route' bằng dữ liệu 'tokenVariant=missing-token; endpoint=/api/users/change-password'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Test signing key/issuer/audience configured; no action side effects |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: ; principal/claims from Preconditions; body only if named in TestData. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Invalid bearer token on authenticated route: Test signing key/issuer/audience configured · no action side effects — tokenVariant=missing-token; endpoint=/api/users/change-password]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: Test signing key/issuer/audience configured · no action side effects] Fixture values: Test signing key/issuer/audience configured; no action side effects; case input: tokenVariant=missing-token; endpoint=/api/users/change-password; request/action: ; principal/claims from Preconditions; body only if named in TestData |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 401. Đối chiếu status theo principal/role; route bị từ chối không được gọi service hoặc thay đổi DB. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: 401; no profile/password/subscription write; no exception details or token echo [Đối chiếu cho biến thể: Invalid bearer token on authenticated route: Test signing key/issuer/audience configured · no action side effects — tokenVariant=missing-token; endpoint=/api/users/change-password] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: JWT Bearer TokenValidationParameters; backend/Program.cs. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 84. ID-AUTHZ-0084 — Từ chối Bearer JWT không hợp lệ [Test signing key/issuer/audience configured · no action side effects] — tokenVariant=missing-token; endpoint=/api/users/subscription/renew [ID-AUTHZ-0084]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 84 |
| 2 | **ID/Mã kiểm thử** | ID-AUTHZ-0084 |
| 3 | **Tên kiểm thử** | Từ chối Bearer JWT không hợp lệ [Test signing key/issuer/audience configured · no action side effects] — tokenVariant=missing-token; endpoint=/api/users/subscription/renew [ID-AUTHZ-0084] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'JWT rejection matrix' khi 'Invalid bearer token on authenticated route' bằng dữ liệu 'tokenVariant=missing-token; endpoint=/api/users/subscription/renew'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Test signing key/issuer/audience configured; no action side effects |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: ; principal/claims from Preconditions; body only if named in TestData. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Invalid bearer token on authenticated route: Test signing key/issuer/audience configured · no action side effects — tokenVariant=missing-token; endpoint=/api/users/subscription/renew]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: Test signing key/issuer/audience configured · no action side effects] Fixture values: Test signing key/issuer/audience configured; no action side effects; case input: tokenVariant=missing-token; endpoint=/api/users/subscription/renew; request/action: ; principal/claims from Preconditions; body only if named in TestData |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 401. Đối chiếu status theo principal/role; route bị từ chối không được gọi service hoặc thay đổi DB. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: 401; no profile/password/subscription write; no exception details or token echo [Đối chiếu cho biến thể: Invalid bearer token on authenticated route: Test signing key/issuer/audience configured · no action side effects — tokenVariant=missing-token; endpoint=/api/users/subscription/renew] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: JWT Bearer TokenValidationParameters; backend/Program.cs. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 85. ID-AUTHZ-0085 — Từ chối Bearer JWT không hợp lệ [Test signing key/issuer/audience configured · no action side effects] — tokenVariant=empty-bearer; endpoint=/api/auth/me [ID-AUTHZ-0085]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 85 |
| 2 | **ID/Mã kiểm thử** | ID-AUTHZ-0085 |
| 3 | **Tên kiểm thử** | Từ chối Bearer JWT không hợp lệ [Test signing key/issuer/audience configured · no action side effects] — tokenVariant=empty-bearer; endpoint=/api/auth/me [ID-AUTHZ-0085] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'JWT rejection matrix' khi 'Invalid bearer token on authenticated route' bằng dữ liệu 'tokenVariant=empty-bearer; endpoint=/api/auth/me'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Test signing key/issuer/audience configured; no action side effects |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: ; principal/claims from Preconditions; body only if named in TestData. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Invalid bearer token on authenticated route: Test signing key/issuer/audience configured · no action side effects — tokenVariant=empty-bearer; endpoint=/api/auth/me]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: Test signing key/issuer/audience configured · no action side effects] Fixture values: Test signing key/issuer/audience configured; no action side effects; case input: tokenVariant=empty-bearer; endpoint=/api/auth/me; request/action: ; principal/claims from Preconditions; body only if named in TestData |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 401. Đối chiếu status theo principal/role; route bị từ chối không được gọi service hoặc thay đổi DB. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: 401; no profile/password/subscription write; no exception details or token echo [Đối chiếu cho biến thể: Invalid bearer token on authenticated route: Test signing key/issuer/audience configured · no action side effects — tokenVariant=empty-bearer; endpoint=/api/auth/me] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: JWT Bearer TokenValidationParameters; backend/Program.cs. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 86. ID-AUTHZ-0086 — Từ chối Bearer JWT không hợp lệ [Test signing key/issuer/audience configured · no action side effects] — tokenVariant=empty-bearer; endpoint=/api/users/profile [ID-AUTHZ-0086]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 86 |
| 2 | **ID/Mã kiểm thử** | ID-AUTHZ-0086 |
| 3 | **Tên kiểm thử** | Từ chối Bearer JWT không hợp lệ [Test signing key/issuer/audience configured · no action side effects] — tokenVariant=empty-bearer; endpoint=/api/users/profile [ID-AUTHZ-0086] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'JWT rejection matrix' khi 'Invalid bearer token on authenticated route' bằng dữ liệu 'tokenVariant=empty-bearer; endpoint=/api/users/profile'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Test signing key/issuer/audience configured; no action side effects |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: ; principal/claims from Preconditions; body only if named in TestData. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Invalid bearer token on authenticated route: Test signing key/issuer/audience configured · no action side effects — tokenVariant=empty-bearer; endpoint=/api/users/profile]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: Test signing key/issuer/audience configured · no action side effects] Fixture values: Test signing key/issuer/audience configured; no action side effects; case input: tokenVariant=empty-bearer; endpoint=/api/users/profile; request/action: ; principal/claims from Preconditions; body only if named in TestData |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 401. Đối chiếu status theo principal/role; route bị từ chối không được gọi service hoặc thay đổi DB. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: 401; no profile/password/subscription write; no exception details or token echo [Đối chiếu cho biến thể: Invalid bearer token on authenticated route: Test signing key/issuer/audience configured · no action side effects — tokenVariant=empty-bearer; endpoint=/api/users/profile] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: JWT Bearer TokenValidationParameters; backend/Program.cs. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 87. ID-AUTHZ-0087 — Từ chối Bearer JWT không hợp lệ [Test signing key/issuer/audience configured · no action side effects] — tokenVariant=empty-bearer; endpoint=/api/users/change-password [ID-AUTHZ-0087]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 87 |
| 2 | **ID/Mã kiểm thử** | ID-AUTHZ-0087 |
| 3 | **Tên kiểm thử** | Từ chối Bearer JWT không hợp lệ [Test signing key/issuer/audience configured · no action side effects] — tokenVariant=empty-bearer; endpoint=/api/users/change-password [ID-AUTHZ-0087] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'JWT rejection matrix' khi 'Invalid bearer token on authenticated route' bằng dữ liệu 'tokenVariant=empty-bearer; endpoint=/api/users/change-password'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Test signing key/issuer/audience configured; no action side effects |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: ; principal/claims from Preconditions; body only if named in TestData. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Invalid bearer token on authenticated route: Test signing key/issuer/audience configured · no action side effects — tokenVariant=empty-bearer; endpoint=/api/users/change-password]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: Test signing key/issuer/audience configured · no action side effects] Fixture values: Test signing key/issuer/audience configured; no action side effects; case input: tokenVariant=empty-bearer; endpoint=/api/users/change-password; request/action: ; principal/claims from Preconditions; body only if named in TestData |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 401. Đối chiếu status theo principal/role; route bị từ chối không được gọi service hoặc thay đổi DB. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: 401; no profile/password/subscription write; no exception details or token echo [Đối chiếu cho biến thể: Invalid bearer token on authenticated route: Test signing key/issuer/audience configured · no action side effects — tokenVariant=empty-bearer; endpoint=/api/users/change-password] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: JWT Bearer TokenValidationParameters; backend/Program.cs. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 88. ID-AUTHZ-0088 — Từ chối Bearer JWT không hợp lệ [Test signing key/issuer/audience configured · no action side effects] — tokenVariant=empty-bearer; endpoint=/api/users/subscription/renew [ID-AUTHZ-0088]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 88 |
| 2 | **ID/Mã kiểm thử** | ID-AUTHZ-0088 |
| 3 | **Tên kiểm thử** | Từ chối Bearer JWT không hợp lệ [Test signing key/issuer/audience configured · no action side effects] — tokenVariant=empty-bearer; endpoint=/api/users/subscription/renew [ID-AUTHZ-0088] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'JWT rejection matrix' khi 'Invalid bearer token on authenticated route' bằng dữ liệu 'tokenVariant=empty-bearer; endpoint=/api/users/subscription/renew'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Test signing key/issuer/audience configured; no action side effects |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: ; principal/claims from Preconditions; body only if named in TestData. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Invalid bearer token on authenticated route: Test signing key/issuer/audience configured · no action side effects — tokenVariant=empty-bearer; endpoint=/api/users/subscription/renew]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: Test signing key/issuer/audience configured · no action side effects] Fixture values: Test signing key/issuer/audience configured; no action side effects; case input: tokenVariant=empty-bearer; endpoint=/api/users/subscription/renew; request/action: ; principal/claims from Preconditions; body only if named in TestData |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 401. Đối chiếu status theo principal/role; route bị từ chối không được gọi service hoặc thay đổi DB. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: 401; no profile/password/subscription write; no exception details or token echo [Đối chiếu cho biến thể: Invalid bearer token on authenticated route: Test signing key/issuer/audience configured · no action side effects — tokenVariant=empty-bearer; endpoint=/api/users/subscription/renew] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: JWT Bearer TokenValidationParameters; backend/Program.cs. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 89. ID-AUTHZ-0089 — Từ chối Bearer JWT không hợp lệ [Test signing key/issuer/audience configured · no action side effects] — tokenVariant=malformed-token; endpoint=/api/auth/me [ID-AUTHZ-0089]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 89 |
| 2 | **ID/Mã kiểm thử** | ID-AUTHZ-0089 |
| 3 | **Tên kiểm thử** | Từ chối Bearer JWT không hợp lệ [Test signing key/issuer/audience configured · no action side effects] — tokenVariant=malformed-token; endpoint=/api/auth/me [ID-AUTHZ-0089] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'JWT rejection matrix' khi 'Invalid bearer token on authenticated route' bằng dữ liệu 'tokenVariant=malformed-token; endpoint=/api/auth/me'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Test signing key/issuer/audience configured; no action side effects |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: ; principal/claims from Preconditions; body only if named in TestData. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Invalid bearer token on authenticated route: Test signing key/issuer/audience configured · no action side effects — tokenVariant=malformed-token; endpoint=/api/auth/me]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: Test signing key/issuer/audience configured · no action side effects] Fixture values: Test signing key/issuer/audience configured; no action side effects; case input: tokenVariant=malformed-token; endpoint=/api/auth/me; request/action: ; principal/claims from Preconditions; body only if named in TestData |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 401. Đối chiếu status theo principal/role; route bị từ chối không được gọi service hoặc thay đổi DB. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: 401; no profile/password/subscription write; no exception details or token echo [Đối chiếu cho biến thể: Invalid bearer token on authenticated route: Test signing key/issuer/audience configured · no action side effects — tokenVariant=malformed-token; endpoint=/api/auth/me] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: JWT Bearer TokenValidationParameters; backend/Program.cs. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 90. ID-AUTHZ-0090 — Từ chối Bearer JWT không hợp lệ [Test signing key/issuer/audience configured · no action side effects] — tokenVariant=malformed-token; endpoint=/api/users/profile [ID-AUTHZ-0090]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 90 |
| 2 | **ID/Mã kiểm thử** | ID-AUTHZ-0090 |
| 3 | **Tên kiểm thử** | Từ chối Bearer JWT không hợp lệ [Test signing key/issuer/audience configured · no action side effects] — tokenVariant=malformed-token; endpoint=/api/users/profile [ID-AUTHZ-0090] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'JWT rejection matrix' khi 'Invalid bearer token on authenticated route' bằng dữ liệu 'tokenVariant=malformed-token; endpoint=/api/users/profile'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Test signing key/issuer/audience configured; no action side effects |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: ; principal/claims from Preconditions; body only if named in TestData. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Invalid bearer token on authenticated route: Test signing key/issuer/audience configured · no action side effects — tokenVariant=malformed-token; endpoint=/api/users/profile]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: Test signing key/issuer/audience configured · no action side effects] Fixture values: Test signing key/issuer/audience configured; no action side effects; case input: tokenVariant=malformed-token; endpoint=/api/users/profile; request/action: ; principal/claims from Preconditions; body only if named in TestData |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 401. Đối chiếu status theo principal/role; route bị từ chối không được gọi service hoặc thay đổi DB. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: 401; no profile/password/subscription write; no exception details or token echo [Đối chiếu cho biến thể: Invalid bearer token on authenticated route: Test signing key/issuer/audience configured · no action side effects — tokenVariant=malformed-token; endpoint=/api/users/profile] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: JWT Bearer TokenValidationParameters; backend/Program.cs. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 91. ID-AUTHZ-0091 — Từ chối Bearer JWT không hợp lệ [Test signing key/issuer/audience configured · no action side effects] — tokenVariant=malformed-token; endpoint=/api/users/change-password [ID-AUTHZ-0091]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 91 |
| 2 | **ID/Mã kiểm thử** | ID-AUTHZ-0091 |
| 3 | **Tên kiểm thử** | Từ chối Bearer JWT không hợp lệ [Test signing key/issuer/audience configured · no action side effects] — tokenVariant=malformed-token; endpoint=/api/users/change-password [ID-AUTHZ-0091] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'JWT rejection matrix' khi 'Invalid bearer token on authenticated route' bằng dữ liệu 'tokenVariant=malformed-token; endpoint=/api/users/change-password'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Test signing key/issuer/audience configured; no action side effects |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: ; principal/claims from Preconditions; body only if named in TestData. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Invalid bearer token on authenticated route: Test signing key/issuer/audience configured · no action side effects — tokenVariant=malformed-token; endpoint=/api/users/change-password]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: Test signing key/issuer/audience configured · no action side effects] Fixture values: Test signing key/issuer/audience configured; no action side effects; case input: tokenVariant=malformed-token; endpoint=/api/users/change-password; request/action: ; principal/claims from Preconditions; body only if named in TestData |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 401. Đối chiếu status theo principal/role; route bị từ chối không được gọi service hoặc thay đổi DB. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: 401; no profile/password/subscription write; no exception details or token echo [Đối chiếu cho biến thể: Invalid bearer token on authenticated route: Test signing key/issuer/audience configured · no action side effects — tokenVariant=malformed-token; endpoint=/api/users/change-password] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: JWT Bearer TokenValidationParameters; backend/Program.cs. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 92. ID-AUTHZ-0092 — Từ chối Bearer JWT không hợp lệ [Test signing key/issuer/audience configured · no action side effects] — tokenVariant=malformed-token; endpoint=/api/users/subscription/renew [ID-AUTHZ-0092]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 92 |
| 2 | **ID/Mã kiểm thử** | ID-AUTHZ-0092 |
| 3 | **Tên kiểm thử** | Từ chối Bearer JWT không hợp lệ [Test signing key/issuer/audience configured · no action side effects] — tokenVariant=malformed-token; endpoint=/api/users/subscription/renew [ID-AUTHZ-0092] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'JWT rejection matrix' khi 'Invalid bearer token on authenticated route' bằng dữ liệu 'tokenVariant=malformed-token; endpoint=/api/users/subscription/renew'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Test signing key/issuer/audience configured; no action side effects |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: ; principal/claims from Preconditions; body only if named in TestData. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Invalid bearer token on authenticated route: Test signing key/issuer/audience configured · no action side effects — tokenVariant=malformed-token; endpoint=/api/users/subscription/renew]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: Test signing key/issuer/audience configured · no action side effects] Fixture values: Test signing key/issuer/audience configured; no action side effects; case input: tokenVariant=malformed-token; endpoint=/api/users/subscription/renew; request/action: ; principal/claims from Preconditions; body only if named in TestData |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 401. Đối chiếu status theo principal/role; route bị từ chối không được gọi service hoặc thay đổi DB. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: 401; no profile/password/subscription write; no exception details or token echo [Đối chiếu cho biến thể: Invalid bearer token on authenticated route: Test signing key/issuer/audience configured · no action side effects — tokenVariant=malformed-token; endpoint=/api/users/subscription/renew] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: JWT Bearer TokenValidationParameters; backend/Program.cs. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 93. ID-AUTHZ-0093 — Từ chối Bearer JWT không hợp lệ [Test signing key/issuer/audience configured · no action side effects] — tokenVariant=bad-signature; endpoint=/api/auth/me [ID-AUTHZ-0093]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 93 |
| 2 | **ID/Mã kiểm thử** | ID-AUTHZ-0093 |
| 3 | **Tên kiểm thử** | Từ chối Bearer JWT không hợp lệ [Test signing key/issuer/audience configured · no action side effects] — tokenVariant=bad-signature; endpoint=/api/auth/me [ID-AUTHZ-0093] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'JWT rejection matrix' khi 'Invalid bearer token on authenticated route' bằng dữ liệu 'tokenVariant=bad-signature; endpoint=/api/auth/me'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Test signing key/issuer/audience configured; no action side effects |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: ; principal/claims from Preconditions; body only if named in TestData. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Invalid bearer token on authenticated route: Test signing key/issuer/audience configured · no action side effects — tokenVariant=bad-signature; endpoint=/api/auth/me]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: Test signing key/issuer/audience configured · no action side effects] Fixture values: Test signing key/issuer/audience configured; no action side effects; case input: tokenVariant=bad-signature; endpoint=/api/auth/me; request/action: ; principal/claims from Preconditions; body only if named in TestData |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 401. Đối chiếu status theo principal/role; route bị từ chối không được gọi service hoặc thay đổi DB. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: 401; no profile/password/subscription write; no exception details or token echo [Đối chiếu cho biến thể: Invalid bearer token on authenticated route: Test signing key/issuer/audience configured · no action side effects — tokenVariant=bad-signature; endpoint=/api/auth/me] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: JWT Bearer TokenValidationParameters; backend/Program.cs. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 94. ID-AUTHZ-0094 — Từ chối Bearer JWT không hợp lệ [Test signing key/issuer/audience configured · no action side effects] — tokenVariant=bad-signature; endpoint=/api/users/profile [ID-AUTHZ-0094]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 94 |
| 2 | **ID/Mã kiểm thử** | ID-AUTHZ-0094 |
| 3 | **Tên kiểm thử** | Từ chối Bearer JWT không hợp lệ [Test signing key/issuer/audience configured · no action side effects] — tokenVariant=bad-signature; endpoint=/api/users/profile [ID-AUTHZ-0094] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'JWT rejection matrix' khi 'Invalid bearer token on authenticated route' bằng dữ liệu 'tokenVariant=bad-signature; endpoint=/api/users/profile'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Test signing key/issuer/audience configured; no action side effects |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: ; principal/claims from Preconditions; body only if named in TestData. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Invalid bearer token on authenticated route: Test signing key/issuer/audience configured · no action side effects — tokenVariant=bad-signature; endpoint=/api/users/profile]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: Test signing key/issuer/audience configured · no action side effects] Fixture values: Test signing key/issuer/audience configured; no action side effects; case input: tokenVariant=bad-signature; endpoint=/api/users/profile; request/action: ; principal/claims from Preconditions; body only if named in TestData |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 401. Đối chiếu status theo principal/role; route bị từ chối không được gọi service hoặc thay đổi DB. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: 401; no profile/password/subscription write; no exception details or token echo [Đối chiếu cho biến thể: Invalid bearer token on authenticated route: Test signing key/issuer/audience configured · no action side effects — tokenVariant=bad-signature; endpoint=/api/users/profile] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: JWT Bearer TokenValidationParameters; backend/Program.cs. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 95. ID-AUTHZ-0095 — Từ chối Bearer JWT không hợp lệ [Test signing key/issuer/audience configured · no action side effects] — tokenVariant=bad-signature; endpoint=/api/users/change-password [ID-AUTHZ-0095]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 95 |
| 2 | **ID/Mã kiểm thử** | ID-AUTHZ-0095 |
| 3 | **Tên kiểm thử** | Từ chối Bearer JWT không hợp lệ [Test signing key/issuer/audience configured · no action side effects] — tokenVariant=bad-signature; endpoint=/api/users/change-password [ID-AUTHZ-0095] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'JWT rejection matrix' khi 'Invalid bearer token on authenticated route' bằng dữ liệu 'tokenVariant=bad-signature; endpoint=/api/users/change-password'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Test signing key/issuer/audience configured; no action side effects |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: ; principal/claims from Preconditions; body only if named in TestData. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Invalid bearer token on authenticated route: Test signing key/issuer/audience configured · no action side effects — tokenVariant=bad-signature; endpoint=/api/users/change-password]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: Test signing key/issuer/audience configured · no action side effects] Fixture values: Test signing key/issuer/audience configured; no action side effects; case input: tokenVariant=bad-signature; endpoint=/api/users/change-password; request/action: ; principal/claims from Preconditions; body only if named in TestData |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 401. Đối chiếu status theo principal/role; route bị từ chối không được gọi service hoặc thay đổi DB. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: 401; no profile/password/subscription write; no exception details or token echo [Đối chiếu cho biến thể: Invalid bearer token on authenticated route: Test signing key/issuer/audience configured · no action side effects — tokenVariant=bad-signature; endpoint=/api/users/change-password] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: JWT Bearer TokenValidationParameters; backend/Program.cs. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 96. ID-AUTHZ-0096 — Từ chối Bearer JWT không hợp lệ [Test signing key/issuer/audience configured · no action side effects] — tokenVariant=bad-signature; endpoint=/api/users/subscription/renew [ID-AUTHZ-0096]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 96 |
| 2 | **ID/Mã kiểm thử** | ID-AUTHZ-0096 |
| 3 | **Tên kiểm thử** | Từ chối Bearer JWT không hợp lệ [Test signing key/issuer/audience configured · no action side effects] — tokenVariant=bad-signature; endpoint=/api/users/subscription/renew [ID-AUTHZ-0096] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'JWT rejection matrix' khi 'Invalid bearer token on authenticated route' bằng dữ liệu 'tokenVariant=bad-signature; endpoint=/api/users/subscription/renew'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Test signing key/issuer/audience configured; no action side effects |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: ; principal/claims from Preconditions; body only if named in TestData. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Invalid bearer token on authenticated route: Test signing key/issuer/audience configured · no action side effects — tokenVariant=bad-signature; endpoint=/api/users/subscription/renew]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: Test signing key/issuer/audience configured · no action side effects] Fixture values: Test signing key/issuer/audience configured; no action side effects; case input: tokenVariant=bad-signature; endpoint=/api/users/subscription/renew; request/action: ; principal/claims from Preconditions; body only if named in TestData |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 401. Đối chiếu status theo principal/role; route bị từ chối không được gọi service hoặc thay đổi DB. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: 401; no profile/password/subscription write; no exception details or token echo [Đối chiếu cho biến thể: Invalid bearer token on authenticated route: Test signing key/issuer/audience configured · no action side effects — tokenVariant=bad-signature; endpoint=/api/users/subscription/renew] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: JWT Bearer TokenValidationParameters; backend/Program.cs. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 97. ID-AUTHZ-0097 — Từ chối Bearer JWT không hợp lệ [Test signing key/issuer/audience configured · no action side effects] — tokenVariant=wrong-issuer; endpoint=/api/auth/me [ID-AUTHZ-0097]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 97 |
| 2 | **ID/Mã kiểm thử** | ID-AUTHZ-0097 |
| 3 | **Tên kiểm thử** | Từ chối Bearer JWT không hợp lệ [Test signing key/issuer/audience configured · no action side effects] — tokenVariant=wrong-issuer; endpoint=/api/auth/me [ID-AUTHZ-0097] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'JWT rejection matrix' khi 'Invalid bearer token on authenticated route' bằng dữ liệu 'tokenVariant=wrong-issuer; endpoint=/api/auth/me'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Test signing key/issuer/audience configured; no action side effects |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: ; principal/claims from Preconditions; body only if named in TestData. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Invalid bearer token on authenticated route: Test signing key/issuer/audience configured · no action side effects — tokenVariant=wrong-issuer; endpoint=/api/auth/me]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: Test signing key/issuer/audience configured · no action side effects] Fixture values: Test signing key/issuer/audience configured; no action side effects; case input: tokenVariant=wrong-issuer; endpoint=/api/auth/me; request/action: ; principal/claims from Preconditions; body only if named in TestData |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 401. Đối chiếu status theo principal/role; route bị từ chối không được gọi service hoặc thay đổi DB. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: 401; no profile/password/subscription write; no exception details or token echo [Đối chiếu cho biến thể: Invalid bearer token on authenticated route: Test signing key/issuer/audience configured · no action side effects — tokenVariant=wrong-issuer; endpoint=/api/auth/me] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: JWT Bearer TokenValidationParameters; backend/Program.cs. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 98. ID-AUTHZ-0098 — Từ chối Bearer JWT không hợp lệ [Test signing key/issuer/audience configured · no action side effects] — tokenVariant=wrong-issuer; endpoint=/api/users/profile [ID-AUTHZ-0098]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 98 |
| 2 | **ID/Mã kiểm thử** | ID-AUTHZ-0098 |
| 3 | **Tên kiểm thử** | Từ chối Bearer JWT không hợp lệ [Test signing key/issuer/audience configured · no action side effects] — tokenVariant=wrong-issuer; endpoint=/api/users/profile [ID-AUTHZ-0098] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'JWT rejection matrix' khi 'Invalid bearer token on authenticated route' bằng dữ liệu 'tokenVariant=wrong-issuer; endpoint=/api/users/profile'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Test signing key/issuer/audience configured; no action side effects |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: ; principal/claims from Preconditions; body only if named in TestData. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Invalid bearer token on authenticated route: Test signing key/issuer/audience configured · no action side effects — tokenVariant=wrong-issuer; endpoint=/api/users/profile]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: Test signing key/issuer/audience configured · no action side effects] Fixture values: Test signing key/issuer/audience configured; no action side effects; case input: tokenVariant=wrong-issuer; endpoint=/api/users/profile; request/action: ; principal/claims from Preconditions; body only if named in TestData |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 401. Đối chiếu status theo principal/role; route bị từ chối không được gọi service hoặc thay đổi DB. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: 401; no profile/password/subscription write; no exception details or token echo [Đối chiếu cho biến thể: Invalid bearer token on authenticated route: Test signing key/issuer/audience configured · no action side effects — tokenVariant=wrong-issuer; endpoint=/api/users/profile] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: JWT Bearer TokenValidationParameters; backend/Program.cs. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 99. ID-AUTHZ-0099 — Từ chối Bearer JWT không hợp lệ [Test signing key/issuer/audience configured · no action side effects] — tokenVariant=wrong-issuer; endpoint=/api/users/change-password [ID-AUTHZ-0099]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 99 |
| 2 | **ID/Mã kiểm thử** | ID-AUTHZ-0099 |
| 3 | **Tên kiểm thử** | Từ chối Bearer JWT không hợp lệ [Test signing key/issuer/audience configured · no action side effects] — tokenVariant=wrong-issuer; endpoint=/api/users/change-password [ID-AUTHZ-0099] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'JWT rejection matrix' khi 'Invalid bearer token on authenticated route' bằng dữ liệu 'tokenVariant=wrong-issuer; endpoint=/api/users/change-password'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Test signing key/issuer/audience configured; no action side effects |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: ; principal/claims from Preconditions; body only if named in TestData. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Invalid bearer token on authenticated route: Test signing key/issuer/audience configured · no action side effects — tokenVariant=wrong-issuer; endpoint=/api/users/change-password]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: Test signing key/issuer/audience configured · no action side effects] Fixture values: Test signing key/issuer/audience configured; no action side effects; case input: tokenVariant=wrong-issuer; endpoint=/api/users/change-password; request/action: ; principal/claims from Preconditions; body only if named in TestData |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 401. Đối chiếu status theo principal/role; route bị từ chối không được gọi service hoặc thay đổi DB. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: 401; no profile/password/subscription write; no exception details or token echo [Đối chiếu cho biến thể: Invalid bearer token on authenticated route: Test signing key/issuer/audience configured · no action side effects — tokenVariant=wrong-issuer; endpoint=/api/users/change-password] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: JWT Bearer TokenValidationParameters; backend/Program.cs. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 100. ID-AUTHZ-0100 — Từ chối Bearer JWT không hợp lệ [Test signing key/issuer/audience configured · no action side effects] — tokenVariant=wrong-issuer; endpoint=/api/users/subscription/renew [ID-AUTHZ-0100]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 100 |
| 2 | **ID/Mã kiểm thử** | ID-AUTHZ-0100 |
| 3 | **Tên kiểm thử** | Từ chối Bearer JWT không hợp lệ [Test signing key/issuer/audience configured · no action side effects] — tokenVariant=wrong-issuer; endpoint=/api/users/subscription/renew [ID-AUTHZ-0100] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'JWT rejection matrix' khi 'Invalid bearer token on authenticated route' bằng dữ liệu 'tokenVariant=wrong-issuer; endpoint=/api/users/subscription/renew'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Test signing key/issuer/audience configured; no action side effects |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: ; principal/claims from Preconditions; body only if named in TestData. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Invalid bearer token on authenticated route: Test signing key/issuer/audience configured · no action side effects — tokenVariant=wrong-issuer; endpoint=/api/users/subscription/renew]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: Test signing key/issuer/audience configured · no action side effects] Fixture values: Test signing key/issuer/audience configured; no action side effects; case input: tokenVariant=wrong-issuer; endpoint=/api/users/subscription/renew; request/action: ; principal/claims from Preconditions; body only if named in TestData |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 401. Đối chiếu status theo principal/role; route bị từ chối không được gọi service hoặc thay đổi DB. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: 401; no profile/password/subscription write; no exception details or token echo [Đối chiếu cho biến thể: Invalid bearer token on authenticated route: Test signing key/issuer/audience configured · no action side effects — tokenVariant=wrong-issuer; endpoint=/api/users/subscription/renew] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: JWT Bearer TokenValidationParameters; backend/Program.cs. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 101. ID-AUTHZ-0101 — Từ chối Bearer JWT không hợp lệ [Test signing key/issuer/audience configured · no action side effects] — tokenVariant=wrong-audience; endpoint=/api/auth/me [ID-AUTHZ-0101]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 101 |
| 2 | **ID/Mã kiểm thử** | ID-AUTHZ-0101 |
| 3 | **Tên kiểm thử** | Từ chối Bearer JWT không hợp lệ [Test signing key/issuer/audience configured · no action side effects] — tokenVariant=wrong-audience; endpoint=/api/auth/me [ID-AUTHZ-0101] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'JWT rejection matrix' khi 'Invalid bearer token on authenticated route' bằng dữ liệu 'tokenVariant=wrong-audience; endpoint=/api/auth/me'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Test signing key/issuer/audience configured; no action side effects |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: ; principal/claims from Preconditions; body only if named in TestData. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Invalid bearer token on authenticated route: Test signing key/issuer/audience configured · no action side effects — tokenVariant=wrong-audience; endpoint=/api/auth/me]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: Test signing key/issuer/audience configured · no action side effects] Fixture values: Test signing key/issuer/audience configured; no action side effects; case input: tokenVariant=wrong-audience; endpoint=/api/auth/me; request/action: ; principal/claims from Preconditions; body only if named in TestData |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 401. Đối chiếu status theo principal/role; route bị từ chối không được gọi service hoặc thay đổi DB. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: 401; no profile/password/subscription write; no exception details or token echo [Đối chiếu cho biến thể: Invalid bearer token on authenticated route: Test signing key/issuer/audience configured · no action side effects — tokenVariant=wrong-audience; endpoint=/api/auth/me] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: JWT Bearer TokenValidationParameters; backend/Program.cs. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 102. ID-AUTHZ-0102 — Từ chối Bearer JWT không hợp lệ [Test signing key/issuer/audience configured · no action side effects] — tokenVariant=wrong-audience; endpoint=/api/users/profile [ID-AUTHZ-0102]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 102 |
| 2 | **ID/Mã kiểm thử** | ID-AUTHZ-0102 |
| 3 | **Tên kiểm thử** | Từ chối Bearer JWT không hợp lệ [Test signing key/issuer/audience configured · no action side effects] — tokenVariant=wrong-audience; endpoint=/api/users/profile [ID-AUTHZ-0102] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'JWT rejection matrix' khi 'Invalid bearer token on authenticated route' bằng dữ liệu 'tokenVariant=wrong-audience; endpoint=/api/users/profile'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Test signing key/issuer/audience configured; no action side effects |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: ; principal/claims from Preconditions; body only if named in TestData. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Invalid bearer token on authenticated route: Test signing key/issuer/audience configured · no action side effects — tokenVariant=wrong-audience; endpoint=/api/users/profile]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: Test signing key/issuer/audience configured · no action side effects] Fixture values: Test signing key/issuer/audience configured; no action side effects; case input: tokenVariant=wrong-audience; endpoint=/api/users/profile; request/action: ; principal/claims from Preconditions; body only if named in TestData |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 401. Đối chiếu status theo principal/role; route bị từ chối không được gọi service hoặc thay đổi DB. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: 401; no profile/password/subscription write; no exception details or token echo [Đối chiếu cho biến thể: Invalid bearer token on authenticated route: Test signing key/issuer/audience configured · no action side effects — tokenVariant=wrong-audience; endpoint=/api/users/profile] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: JWT Bearer TokenValidationParameters; backend/Program.cs. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 103. ID-AUTHZ-0103 — Từ chối Bearer JWT không hợp lệ [Test signing key/issuer/audience configured · no action side effects] — tokenVariant=wrong-audience; endpoint=/api/users/change-password [ID-AUTHZ-0103]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 103 |
| 2 | **ID/Mã kiểm thử** | ID-AUTHZ-0103 |
| 3 | **Tên kiểm thử** | Từ chối Bearer JWT không hợp lệ [Test signing key/issuer/audience configured · no action side effects] — tokenVariant=wrong-audience; endpoint=/api/users/change-password [ID-AUTHZ-0103] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'JWT rejection matrix' khi 'Invalid bearer token on authenticated route' bằng dữ liệu 'tokenVariant=wrong-audience; endpoint=/api/users/change-password'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Test signing key/issuer/audience configured; no action side effects |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: ; principal/claims from Preconditions; body only if named in TestData. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Invalid bearer token on authenticated route: Test signing key/issuer/audience configured · no action side effects — tokenVariant=wrong-audience; endpoint=/api/users/change-password]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: Test signing key/issuer/audience configured · no action side effects] Fixture values: Test signing key/issuer/audience configured; no action side effects; case input: tokenVariant=wrong-audience; endpoint=/api/users/change-password; request/action: ; principal/claims from Preconditions; body only if named in TestData |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 401. Đối chiếu status theo principal/role; route bị từ chối không được gọi service hoặc thay đổi DB. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: 401; no profile/password/subscription write; no exception details or token echo [Đối chiếu cho biến thể: Invalid bearer token on authenticated route: Test signing key/issuer/audience configured · no action side effects — tokenVariant=wrong-audience; endpoint=/api/users/change-password] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: JWT Bearer TokenValidationParameters; backend/Program.cs. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 104. ID-AUTHZ-0104 — Từ chối Bearer JWT không hợp lệ [Test signing key/issuer/audience configured · no action side effects] — tokenVariant=wrong-audience; endpoint=/api/users/subscription/renew [ID-AUTHZ-0104]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 104 |
| 2 | **ID/Mã kiểm thử** | ID-AUTHZ-0104 |
| 3 | **Tên kiểm thử** | Từ chối Bearer JWT không hợp lệ [Test signing key/issuer/audience configured · no action side effects] — tokenVariant=wrong-audience; endpoint=/api/users/subscription/renew [ID-AUTHZ-0104] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'JWT rejection matrix' khi 'Invalid bearer token on authenticated route' bằng dữ liệu 'tokenVariant=wrong-audience; endpoint=/api/users/subscription/renew'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Test signing key/issuer/audience configured; no action side effects |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: ; principal/claims from Preconditions; body only if named in TestData. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Invalid bearer token on authenticated route: Test signing key/issuer/audience configured · no action side effects — tokenVariant=wrong-audience; endpoint=/api/users/subscription/renew]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: Test signing key/issuer/audience configured · no action side effects] Fixture values: Test signing key/issuer/audience configured; no action side effects; case input: tokenVariant=wrong-audience; endpoint=/api/users/subscription/renew; request/action: ; principal/claims from Preconditions; body only if named in TestData |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 401. Đối chiếu status theo principal/role; route bị từ chối không được gọi service hoặc thay đổi DB. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: 401; no profile/password/subscription write; no exception details or token echo [Đối chiếu cho biến thể: Invalid bearer token on authenticated route: Test signing key/issuer/audience configured · no action side effects — tokenVariant=wrong-audience; endpoint=/api/users/subscription/renew] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: JWT Bearer TokenValidationParameters; backend/Program.cs. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 105. ID-AUTHZ-0105 — Từ chối Bearer JWT không hợp lệ [Test signing key/issuer/audience configured · no action side effects] — tokenVariant=expired-token; endpoint=/api/auth/me [ID-AUTHZ-0105]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 105 |
| 2 | **ID/Mã kiểm thử** | ID-AUTHZ-0105 |
| 3 | **Tên kiểm thử** | Từ chối Bearer JWT không hợp lệ [Test signing key/issuer/audience configured · no action side effects] — tokenVariant=expired-token; endpoint=/api/auth/me [ID-AUTHZ-0105] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'JWT rejection matrix' khi 'Invalid bearer token on authenticated route' bằng dữ liệu 'tokenVariant=expired-token; endpoint=/api/auth/me'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Test signing key/issuer/audience configured; no action side effects |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: ; principal/claims from Preconditions; body only if named in TestData. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Invalid bearer token on authenticated route: Test signing key/issuer/audience configured · no action side effects — tokenVariant=expired-token; endpoint=/api/auth/me]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: Test signing key/issuer/audience configured · no action side effects] Fixture values: Test signing key/issuer/audience configured; no action side effects; case input: tokenVariant=expired-token; endpoint=/api/auth/me; request/action: ; principal/claims from Preconditions; body only if named in TestData |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 401. Đối chiếu status theo principal/role; route bị từ chối không được gọi service hoặc thay đổi DB. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: 401; no profile/password/subscription write; no exception details or token echo [Đối chiếu cho biến thể: Invalid bearer token on authenticated route: Test signing key/issuer/audience configured · no action side effects — tokenVariant=expired-token; endpoint=/api/auth/me] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: JWT Bearer TokenValidationParameters; backend/Program.cs. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 106. ID-AUTHZ-0106 — Từ chối Bearer JWT không hợp lệ [Test signing key/issuer/audience configured · no action side effects] — tokenVariant=expired-token; endpoint=/api/users/profile [ID-AUTHZ-0106]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 106 |
| 2 | **ID/Mã kiểm thử** | ID-AUTHZ-0106 |
| 3 | **Tên kiểm thử** | Từ chối Bearer JWT không hợp lệ [Test signing key/issuer/audience configured · no action side effects] — tokenVariant=expired-token; endpoint=/api/users/profile [ID-AUTHZ-0106] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'JWT rejection matrix' khi 'Invalid bearer token on authenticated route' bằng dữ liệu 'tokenVariant=expired-token; endpoint=/api/users/profile'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Test signing key/issuer/audience configured; no action side effects |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: ; principal/claims from Preconditions; body only if named in TestData. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Invalid bearer token on authenticated route: Test signing key/issuer/audience configured · no action side effects — tokenVariant=expired-token; endpoint=/api/users/profile]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: Test signing key/issuer/audience configured · no action side effects] Fixture values: Test signing key/issuer/audience configured; no action side effects; case input: tokenVariant=expired-token; endpoint=/api/users/profile; request/action: ; principal/claims from Preconditions; body only if named in TestData |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 401. Đối chiếu status theo principal/role; route bị từ chối không được gọi service hoặc thay đổi DB. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: 401; no profile/password/subscription write; no exception details or token echo [Đối chiếu cho biến thể: Invalid bearer token on authenticated route: Test signing key/issuer/audience configured · no action side effects — tokenVariant=expired-token; endpoint=/api/users/profile] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: JWT Bearer TokenValidationParameters; backend/Program.cs. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 107. ID-AUTHZ-0107 — Từ chối Bearer JWT không hợp lệ [Test signing key/issuer/audience configured · no action side effects] — tokenVariant=expired-token; endpoint=/api/users/change-password [ID-AUTHZ-0107]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 107 |
| 2 | **ID/Mã kiểm thử** | ID-AUTHZ-0107 |
| 3 | **Tên kiểm thử** | Từ chối Bearer JWT không hợp lệ [Test signing key/issuer/audience configured · no action side effects] — tokenVariant=expired-token; endpoint=/api/users/change-password [ID-AUTHZ-0107] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'JWT rejection matrix' khi 'Invalid bearer token on authenticated route' bằng dữ liệu 'tokenVariant=expired-token; endpoint=/api/users/change-password'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Test signing key/issuer/audience configured; no action side effects |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: ; principal/claims from Preconditions; body only if named in TestData. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Invalid bearer token on authenticated route: Test signing key/issuer/audience configured · no action side effects — tokenVariant=expired-token; endpoint=/api/users/change-password]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: Test signing key/issuer/audience configured · no action side effects] Fixture values: Test signing key/issuer/audience configured; no action side effects; case input: tokenVariant=expired-token; endpoint=/api/users/change-password; request/action: ; principal/claims from Preconditions; body only if named in TestData |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 401. Đối chiếu status theo principal/role; route bị từ chối không được gọi service hoặc thay đổi DB. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: 401; no profile/password/subscription write; no exception details or token echo [Đối chiếu cho biến thể: Invalid bearer token on authenticated route: Test signing key/issuer/audience configured · no action side effects — tokenVariant=expired-token; endpoint=/api/users/change-password] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: JWT Bearer TokenValidationParameters; backend/Program.cs. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 108. ID-AUTHZ-0108 — Từ chối Bearer JWT không hợp lệ [Test signing key/issuer/audience configured · no action side effects] — tokenVariant=expired-token; endpoint=/api/users/subscription/renew [ID-AUTHZ-0108]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 108 |
| 2 | **ID/Mã kiểm thử** | ID-AUTHZ-0108 |
| 3 | **Tên kiểm thử** | Từ chối Bearer JWT không hợp lệ [Test signing key/issuer/audience configured · no action side effects] — tokenVariant=expired-token; endpoint=/api/users/subscription/renew [ID-AUTHZ-0108] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'JWT rejection matrix' khi 'Invalid bearer token on authenticated route' bằng dữ liệu 'tokenVariant=expired-token; endpoint=/api/users/subscription/renew'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Test signing key/issuer/audience configured; no action side effects |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: ; principal/claims from Preconditions; body only if named in TestData. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Invalid bearer token on authenticated route: Test signing key/issuer/audience configured · no action side effects — tokenVariant=expired-token; endpoint=/api/users/subscription/renew]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: Test signing key/issuer/audience configured · no action side effects] Fixture values: Test signing key/issuer/audience configured; no action side effects; case input: tokenVariant=expired-token; endpoint=/api/users/subscription/renew; request/action: ; principal/claims from Preconditions; body only if named in TestData |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 401. Đối chiếu status theo principal/role; route bị từ chối không được gọi service hoặc thay đổi DB. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: 401; no profile/password/subscription write; no exception details or token echo [Đối chiếu cho biến thể: Invalid bearer token on authenticated route: Test signing key/issuer/audience configured · no action side effects — tokenVariant=expired-token; endpoint=/api/users/subscription/renew] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: JWT Bearer TokenValidationParameters; backend/Program.cs. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 109. ID-AUTHZ-0109 — Từ chối Bearer JWT không hợp lệ [Test signing key/issuer/audience configured · no action side effects] — tokenVariant=not-yet-valid; endpoint=/api/auth/me [ID-AUTHZ-0109]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 109 |
| 2 | **ID/Mã kiểm thử** | ID-AUTHZ-0109 |
| 3 | **Tên kiểm thử** | Từ chối Bearer JWT không hợp lệ [Test signing key/issuer/audience configured · no action side effects] — tokenVariant=not-yet-valid; endpoint=/api/auth/me [ID-AUTHZ-0109] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'JWT rejection matrix' khi 'Invalid bearer token on authenticated route' bằng dữ liệu 'tokenVariant=not-yet-valid; endpoint=/api/auth/me'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Test signing key/issuer/audience configured; no action side effects |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: ; principal/claims from Preconditions; body only if named in TestData. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Invalid bearer token on authenticated route: Test signing key/issuer/audience configured · no action side effects — tokenVariant=not-yet-valid; endpoint=/api/auth/me]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: Test signing key/issuer/audience configured · no action side effects] Fixture values: Test signing key/issuer/audience configured; no action side effects; case input: tokenVariant=not-yet-valid; endpoint=/api/auth/me; request/action: ; principal/claims from Preconditions; body only if named in TestData |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 401. Đối chiếu status theo principal/role; route bị từ chối không được gọi service hoặc thay đổi DB. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: 401; no profile/password/subscription write; no exception details or token echo [Đối chiếu cho biến thể: Invalid bearer token on authenticated route: Test signing key/issuer/audience configured · no action side effects — tokenVariant=not-yet-valid; endpoint=/api/auth/me] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: JWT Bearer TokenValidationParameters; backend/Program.cs. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 110. ID-AUTHZ-0110 — Từ chối Bearer JWT không hợp lệ [Test signing key/issuer/audience configured · no action side effects] — tokenVariant=not-yet-valid; endpoint=/api/users/profile [ID-AUTHZ-0110]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 110 |
| 2 | **ID/Mã kiểm thử** | ID-AUTHZ-0110 |
| 3 | **Tên kiểm thử** | Từ chối Bearer JWT không hợp lệ [Test signing key/issuer/audience configured · no action side effects] — tokenVariant=not-yet-valid; endpoint=/api/users/profile [ID-AUTHZ-0110] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'JWT rejection matrix' khi 'Invalid bearer token on authenticated route' bằng dữ liệu 'tokenVariant=not-yet-valid; endpoint=/api/users/profile'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Test signing key/issuer/audience configured; no action side effects |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: ; principal/claims from Preconditions; body only if named in TestData. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Invalid bearer token on authenticated route: Test signing key/issuer/audience configured · no action side effects — tokenVariant=not-yet-valid; endpoint=/api/users/profile]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: Test signing key/issuer/audience configured · no action side effects] Fixture values: Test signing key/issuer/audience configured; no action side effects; case input: tokenVariant=not-yet-valid; endpoint=/api/users/profile; request/action: ; principal/claims from Preconditions; body only if named in TestData |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 401. Đối chiếu status theo principal/role; route bị từ chối không được gọi service hoặc thay đổi DB. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: 401; no profile/password/subscription write; no exception details or token echo [Đối chiếu cho biến thể: Invalid bearer token on authenticated route: Test signing key/issuer/audience configured · no action side effects — tokenVariant=not-yet-valid; endpoint=/api/users/profile] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: JWT Bearer TokenValidationParameters; backend/Program.cs. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 111. ID-AUTHZ-0111 — Từ chối Bearer JWT không hợp lệ [Test signing key/issuer/audience configured · no action side effects] — tokenVariant=not-yet-valid; endpoint=/api/users/change-password [ID-AUTHZ-0111]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 111 |
| 2 | **ID/Mã kiểm thử** | ID-AUTHZ-0111 |
| 3 | **Tên kiểm thử** | Từ chối Bearer JWT không hợp lệ [Test signing key/issuer/audience configured · no action side effects] — tokenVariant=not-yet-valid; endpoint=/api/users/change-password [ID-AUTHZ-0111] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'JWT rejection matrix' khi 'Invalid bearer token on authenticated route' bằng dữ liệu 'tokenVariant=not-yet-valid; endpoint=/api/users/change-password'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Test signing key/issuer/audience configured; no action side effects |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: ; principal/claims from Preconditions; body only if named in TestData. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Invalid bearer token on authenticated route: Test signing key/issuer/audience configured · no action side effects — tokenVariant=not-yet-valid; endpoint=/api/users/change-password]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: Test signing key/issuer/audience configured · no action side effects] Fixture values: Test signing key/issuer/audience configured; no action side effects; case input: tokenVariant=not-yet-valid; endpoint=/api/users/change-password; request/action: ; principal/claims from Preconditions; body only if named in TestData |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 401. Đối chiếu status theo principal/role; route bị từ chối không được gọi service hoặc thay đổi DB. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: 401; no profile/password/subscription write; no exception details or token echo [Đối chiếu cho biến thể: Invalid bearer token on authenticated route: Test signing key/issuer/audience configured · no action side effects — tokenVariant=not-yet-valid; endpoint=/api/users/change-password] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: JWT Bearer TokenValidationParameters; backend/Program.cs. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 112. ID-AUTHZ-0112 — Từ chối Bearer JWT không hợp lệ [Test signing key/issuer/audience configured · no action side effects] — tokenVariant=not-yet-valid; endpoint=/api/users/subscription/renew [ID-AUTHZ-0112]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 112 |
| 2 | **ID/Mã kiểm thử** | ID-AUTHZ-0112 |
| 3 | **Tên kiểm thử** | Từ chối Bearer JWT không hợp lệ [Test signing key/issuer/audience configured · no action side effects] — tokenVariant=not-yet-valid; endpoint=/api/users/subscription/renew [ID-AUTHZ-0112] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'JWT rejection matrix' khi 'Invalid bearer token on authenticated route' bằng dữ liệu 'tokenVariant=not-yet-valid; endpoint=/api/users/subscription/renew'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Test signing key/issuer/audience configured; no action side effects |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: ; principal/claims from Preconditions; body only if named in TestData. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Invalid bearer token on authenticated route: Test signing key/issuer/audience configured · no action side effects — tokenVariant=not-yet-valid; endpoint=/api/users/subscription/renew]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: Test signing key/issuer/audience configured · no action side effects] Fixture values: Test signing key/issuer/audience configured; no action side effects; case input: tokenVariant=not-yet-valid; endpoint=/api/users/subscription/renew; request/action: ; principal/claims from Preconditions; body only if named in TestData |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 401. Đối chiếu status theo principal/role; route bị từ chối không được gọi service hoặc thay đổi DB. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: 401; no profile/password/subscription write; no exception details or token echo [Đối chiếu cho biến thể: Invalid bearer token on authenticated route: Test signing key/issuer/audience configured · no action side effects — tokenVariant=not-yet-valid; endpoint=/api/users/subscription/renew] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: JWT Bearer TokenValidationParameters; backend/Program.cs. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 113. ID-AUTHZ-0113 — Từ chối Bearer JWT không hợp lệ [Test signing key/issuer/audience configured · no action side effects] — tokenVariant=alg-none; endpoint=/api/auth/me [ID-AUTHZ-0113]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 113 |
| 2 | **ID/Mã kiểm thử** | ID-AUTHZ-0113 |
| 3 | **Tên kiểm thử** | Từ chối Bearer JWT không hợp lệ [Test signing key/issuer/audience configured · no action side effects] — tokenVariant=alg-none; endpoint=/api/auth/me [ID-AUTHZ-0113] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'JWT rejection matrix' khi 'Invalid bearer token on authenticated route' bằng dữ liệu 'tokenVariant=alg-none; endpoint=/api/auth/me'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Test signing key/issuer/audience configured; no action side effects |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: ; principal/claims from Preconditions; body only if named in TestData. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Invalid bearer token on authenticated route: Test signing key/issuer/audience configured · no action side effects — tokenVariant=alg-none; endpoint=/api/auth/me]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: Test signing key/issuer/audience configured · no action side effects] Fixture values: Test signing key/issuer/audience configured; no action side effects; case input: tokenVariant=alg-none; endpoint=/api/auth/me; request/action: ; principal/claims from Preconditions; body only if named in TestData |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 401. Đối chiếu status theo principal/role; route bị từ chối không được gọi service hoặc thay đổi DB. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: 401; no profile/password/subscription write; no exception details or token echo [Đối chiếu cho biến thể: Invalid bearer token on authenticated route: Test signing key/issuer/audience configured · no action side effects — tokenVariant=alg-none; endpoint=/api/auth/me] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: JWT Bearer TokenValidationParameters; backend/Program.cs. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 114. ID-AUTHZ-0114 — Từ chối Bearer JWT không hợp lệ [Test signing key/issuer/audience configured · no action side effects] — tokenVariant=alg-none; endpoint=/api/users/profile [ID-AUTHZ-0114]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 114 |
| 2 | **ID/Mã kiểm thử** | ID-AUTHZ-0114 |
| 3 | **Tên kiểm thử** | Từ chối Bearer JWT không hợp lệ [Test signing key/issuer/audience configured · no action side effects] — tokenVariant=alg-none; endpoint=/api/users/profile [ID-AUTHZ-0114] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'JWT rejection matrix' khi 'Invalid bearer token on authenticated route' bằng dữ liệu 'tokenVariant=alg-none; endpoint=/api/users/profile'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Test signing key/issuer/audience configured; no action side effects |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: ; principal/claims from Preconditions; body only if named in TestData. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Invalid bearer token on authenticated route: Test signing key/issuer/audience configured · no action side effects — tokenVariant=alg-none; endpoint=/api/users/profile]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: Test signing key/issuer/audience configured · no action side effects] Fixture values: Test signing key/issuer/audience configured; no action side effects; case input: tokenVariant=alg-none; endpoint=/api/users/profile; request/action: ; principal/claims from Preconditions; body only if named in TestData |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 401. Đối chiếu status theo principal/role; route bị từ chối không được gọi service hoặc thay đổi DB. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: 401; no profile/password/subscription write; no exception details or token echo [Đối chiếu cho biến thể: Invalid bearer token on authenticated route: Test signing key/issuer/audience configured · no action side effects — tokenVariant=alg-none; endpoint=/api/users/profile] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: JWT Bearer TokenValidationParameters; backend/Program.cs. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 115. ID-AUTHZ-0115 — Từ chối Bearer JWT không hợp lệ [Test signing key/issuer/audience configured · no action side effects] — tokenVariant=alg-none; endpoint=/api/users/change-password [ID-AUTHZ-0115]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 115 |
| 2 | **ID/Mã kiểm thử** | ID-AUTHZ-0115 |
| 3 | **Tên kiểm thử** | Từ chối Bearer JWT không hợp lệ [Test signing key/issuer/audience configured · no action side effects] — tokenVariant=alg-none; endpoint=/api/users/change-password [ID-AUTHZ-0115] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'JWT rejection matrix' khi 'Invalid bearer token on authenticated route' bằng dữ liệu 'tokenVariant=alg-none; endpoint=/api/users/change-password'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Test signing key/issuer/audience configured; no action side effects |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: ; principal/claims from Preconditions; body only if named in TestData. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Invalid bearer token on authenticated route: Test signing key/issuer/audience configured · no action side effects — tokenVariant=alg-none; endpoint=/api/users/change-password]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: Test signing key/issuer/audience configured · no action side effects] Fixture values: Test signing key/issuer/audience configured; no action side effects; case input: tokenVariant=alg-none; endpoint=/api/users/change-password; request/action: ; principal/claims from Preconditions; body only if named in TestData |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 401. Đối chiếu status theo principal/role; route bị từ chối không được gọi service hoặc thay đổi DB. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: 401; no profile/password/subscription write; no exception details or token echo [Đối chiếu cho biến thể: Invalid bearer token on authenticated route: Test signing key/issuer/audience configured · no action side effects — tokenVariant=alg-none; endpoint=/api/users/change-password] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: JWT Bearer TokenValidationParameters; backend/Program.cs. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 116. ID-AUTHZ-0116 — Từ chối Bearer JWT không hợp lệ [Test signing key/issuer/audience configured · no action side effects] — tokenVariant=alg-none; endpoint=/api/users/subscription/renew [ID-AUTHZ-0116]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 116 |
| 2 | **ID/Mã kiểm thử** | ID-AUTHZ-0116 |
| 3 | **Tên kiểm thử** | Từ chối Bearer JWT không hợp lệ [Test signing key/issuer/audience configured · no action side effects] — tokenVariant=alg-none; endpoint=/api/users/subscription/renew [ID-AUTHZ-0116] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'JWT rejection matrix' khi 'Invalid bearer token on authenticated route' bằng dữ liệu 'tokenVariant=alg-none; endpoint=/api/users/subscription/renew'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Test signing key/issuer/audience configured; no action side effects |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: ; principal/claims from Preconditions; body only if named in TestData. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Invalid bearer token on authenticated route: Test signing key/issuer/audience configured · no action side effects — tokenVariant=alg-none; endpoint=/api/users/subscription/renew]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: Test signing key/issuer/audience configured · no action side effects] Fixture values: Test signing key/issuer/audience configured; no action side effects; case input: tokenVariant=alg-none; endpoint=/api/users/subscription/renew; request/action: ; principal/claims from Preconditions; body only if named in TestData |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 401. Đối chiếu status theo principal/role; route bị từ chối không được gọi service hoặc thay đổi DB. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: 401; no profile/password/subscription write; no exception details or token echo [Đối chiếu cho biến thể: Invalid bearer token on authenticated route: Test signing key/issuer/audience configured · no action side effects — tokenVariant=alg-none; endpoint=/api/users/subscription/renew] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: JWT Bearer TokenValidationParameters; backend/Program.cs. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 117. ID-AUTHZ-0117 — Từ chối Bearer JWT không hợp lệ [Test signing key/issuer/audience configured · no action side effects] — tokenVariant=oversized-token; endpoint=/api/auth/me [ID-AUTHZ-0117]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 117 |
| 2 | **ID/Mã kiểm thử** | ID-AUTHZ-0117 |
| 3 | **Tên kiểm thử** | Từ chối Bearer JWT không hợp lệ [Test signing key/issuer/audience configured · no action side effects] — tokenVariant=oversized-token; endpoint=/api/auth/me [ID-AUTHZ-0117] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'JWT rejection matrix' khi 'Invalid bearer token on authenticated route' bằng dữ liệu 'tokenVariant=oversized-token; endpoint=/api/auth/me'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Test signing key/issuer/audience configured; no action side effects |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: ; principal/claims from Preconditions; body only if named in TestData. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Invalid bearer token on authenticated route: Test signing key/issuer/audience configured · no action side effects — tokenVariant=oversized-token; endpoint=/api/auth/me]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: Test signing key/issuer/audience configured · no action side effects] Fixture values: Test signing key/issuer/audience configured; no action side effects; case input: tokenVariant=oversized-token; endpoint=/api/auth/me; request/action: ; principal/claims from Preconditions; body only if named in TestData |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 401. Đối chiếu status theo principal/role; route bị từ chối không được gọi service hoặc thay đổi DB. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: 401; no profile/password/subscription write; no exception details or token echo [Đối chiếu cho biến thể: Invalid bearer token on authenticated route: Test signing key/issuer/audience configured · no action side effects — tokenVariant=oversized-token; endpoint=/api/auth/me] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: JWT Bearer TokenValidationParameters; backend/Program.cs. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 118. ID-AUTHZ-0118 — Từ chối Bearer JWT không hợp lệ [Test signing key/issuer/audience configured · no action side effects] — tokenVariant=oversized-token; endpoint=/api/users/profile [ID-AUTHZ-0118]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 118 |
| 2 | **ID/Mã kiểm thử** | ID-AUTHZ-0118 |
| 3 | **Tên kiểm thử** | Từ chối Bearer JWT không hợp lệ [Test signing key/issuer/audience configured · no action side effects] — tokenVariant=oversized-token; endpoint=/api/users/profile [ID-AUTHZ-0118] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'JWT rejection matrix' khi 'Invalid bearer token on authenticated route' bằng dữ liệu 'tokenVariant=oversized-token; endpoint=/api/users/profile'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Test signing key/issuer/audience configured; no action side effects |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: ; principal/claims from Preconditions; body only if named in TestData. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Invalid bearer token on authenticated route: Test signing key/issuer/audience configured · no action side effects — tokenVariant=oversized-token; endpoint=/api/users/profile]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: Test signing key/issuer/audience configured · no action side effects] Fixture values: Test signing key/issuer/audience configured; no action side effects; case input: tokenVariant=oversized-token; endpoint=/api/users/profile; request/action: ; principal/claims from Preconditions; body only if named in TestData |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 401. Đối chiếu status theo principal/role; route bị từ chối không được gọi service hoặc thay đổi DB. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: 401; no profile/password/subscription write; no exception details or token echo [Đối chiếu cho biến thể: Invalid bearer token on authenticated route: Test signing key/issuer/audience configured · no action side effects — tokenVariant=oversized-token; endpoint=/api/users/profile] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: JWT Bearer TokenValidationParameters; backend/Program.cs. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 119. ID-AUTHZ-0119 — Từ chối Bearer JWT không hợp lệ [Test signing key/issuer/audience configured · no action side effects] — tokenVariant=oversized-token; endpoint=/api/users/change-password [ID-AUTHZ-0119]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 119 |
| 2 | **ID/Mã kiểm thử** | ID-AUTHZ-0119 |
| 3 | **Tên kiểm thử** | Từ chối Bearer JWT không hợp lệ [Test signing key/issuer/audience configured · no action side effects] — tokenVariant=oversized-token; endpoint=/api/users/change-password [ID-AUTHZ-0119] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'JWT rejection matrix' khi 'Invalid bearer token on authenticated route' bằng dữ liệu 'tokenVariant=oversized-token; endpoint=/api/users/change-password'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Test signing key/issuer/audience configured; no action side effects |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: ; principal/claims from Preconditions; body only if named in TestData. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Invalid bearer token on authenticated route: Test signing key/issuer/audience configured · no action side effects — tokenVariant=oversized-token; endpoint=/api/users/change-password]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: Test signing key/issuer/audience configured · no action side effects] Fixture values: Test signing key/issuer/audience configured; no action side effects; case input: tokenVariant=oversized-token; endpoint=/api/users/change-password; request/action: ; principal/claims from Preconditions; body only if named in TestData |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 401. Đối chiếu status theo principal/role; route bị từ chối không được gọi service hoặc thay đổi DB. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: 401; no profile/password/subscription write; no exception details or token echo [Đối chiếu cho biến thể: Invalid bearer token on authenticated route: Test signing key/issuer/audience configured · no action side effects — tokenVariant=oversized-token; endpoint=/api/users/change-password] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: JWT Bearer TokenValidationParameters; backend/Program.cs. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 120. ID-AUTHZ-0120 — Từ chối Bearer JWT không hợp lệ [Test signing key/issuer/audience configured · no action side effects] — tokenVariant=oversized-token; endpoint=/api/users/subscription/renew [ID-AUTHZ-0120]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 120 |
| 2 | **ID/Mã kiểm thử** | ID-AUTHZ-0120 |
| 3 | **Tên kiểm thử** | Từ chối Bearer JWT không hợp lệ [Test signing key/issuer/audience configured · no action side effects] — tokenVariant=oversized-token; endpoint=/api/users/subscription/renew [ID-AUTHZ-0120] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'JWT rejection matrix' khi 'Invalid bearer token on authenticated route' bằng dữ liệu 'tokenVariant=oversized-token; endpoint=/api/users/subscription/renew'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Test signing key/issuer/audience configured; no action side effects |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: ; principal/claims from Preconditions; body only if named in TestData. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Invalid bearer token on authenticated route: Test signing key/issuer/audience configured · no action side effects — tokenVariant=oversized-token; endpoint=/api/users/subscription/renew]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: Test signing key/issuer/audience configured · no action side effects] Fixture values: Test signing key/issuer/audience configured; no action side effects; case input: tokenVariant=oversized-token; endpoint=/api/users/subscription/renew; request/action: ; principal/claims from Preconditions; body only if named in TestData |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 401. Đối chiếu status theo principal/role; route bị từ chối không được gọi service hoặc thay đổi DB. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: 401; no profile/password/subscription write; no exception details or token echo [Đối chiếu cho biến thể: Invalid bearer token on authenticated route: Test signing key/issuer/audience configured · no action side effects — tokenVariant=oversized-token; endpoint=/api/users/subscription/renew] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: JWT Bearer TokenValidationParameters; backend/Program.cs. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 121. ID-AUTHZ-0121 — Từ chối Bearer JWT không hợp lệ [Test signing key/issuer/audience configured · no action side effects] — tokenVariant=duplicate-role-claims; endpoint=/api/auth/me [ID-AUTHZ-0121]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 121 |
| 2 | **ID/Mã kiểm thử** | ID-AUTHZ-0121 |
| 3 | **Tên kiểm thử** | Từ chối Bearer JWT không hợp lệ [Test signing key/issuer/audience configured · no action side effects] — tokenVariant=duplicate-role-claims; endpoint=/api/auth/me [ID-AUTHZ-0121] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'JWT rejection matrix' khi 'Invalid bearer token on authenticated route' bằng dữ liệu 'tokenVariant=duplicate-role-claims; endpoint=/api/auth/me'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Test signing key/issuer/audience configured; no action side effects |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: ; principal/claims from Preconditions; body only if named in TestData. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Invalid bearer token on authenticated route: Test signing key/issuer/audience configured · no action side effects — tokenVariant=duplicate-role-claims; endpoint=/api/auth/me]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: Test signing key/issuer/audience configured · no action side effects] Fixture values: Test signing key/issuer/audience configured; no action side effects; case input: tokenVariant=duplicate-role-claims; endpoint=/api/auth/me; request/action: ; principal/claims from Preconditions; body only if named in TestData |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 401. Đối chiếu status theo principal/role; route bị từ chối không được gọi service hoặc thay đổi DB. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: 401; no profile/password/subscription write; no exception details or token echo [Đối chiếu cho biến thể: Invalid bearer token on authenticated route: Test signing key/issuer/audience configured · no action side effects — tokenVariant=duplicate-role-claims; endpoint=/api/auth/me] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: JWT Bearer TokenValidationParameters; backend/Program.cs. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 122. ID-AUTHZ-0122 — Từ chối Bearer JWT không hợp lệ [Test signing key/issuer/audience configured · no action side effects] — tokenVariant=duplicate-role-claims; endpoint=/api/users/profile [ID-AUTHZ-0122]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 122 |
| 2 | **ID/Mã kiểm thử** | ID-AUTHZ-0122 |
| 3 | **Tên kiểm thử** | Từ chối Bearer JWT không hợp lệ [Test signing key/issuer/audience configured · no action side effects] — tokenVariant=duplicate-role-claims; endpoint=/api/users/profile [ID-AUTHZ-0122] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'JWT rejection matrix' khi 'Invalid bearer token on authenticated route' bằng dữ liệu 'tokenVariant=duplicate-role-claims; endpoint=/api/users/profile'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Test signing key/issuer/audience configured; no action side effects |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: ; principal/claims from Preconditions; body only if named in TestData. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Invalid bearer token on authenticated route: Test signing key/issuer/audience configured · no action side effects — tokenVariant=duplicate-role-claims; endpoint=/api/users/profile]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: Test signing key/issuer/audience configured · no action side effects] Fixture values: Test signing key/issuer/audience configured; no action side effects; case input: tokenVariant=duplicate-role-claims; endpoint=/api/users/profile; request/action: ; principal/claims from Preconditions; body only if named in TestData |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 401. Đối chiếu status theo principal/role; route bị từ chối không được gọi service hoặc thay đổi DB. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: 401; no profile/password/subscription write; no exception details or token echo [Đối chiếu cho biến thể: Invalid bearer token on authenticated route: Test signing key/issuer/audience configured · no action side effects — tokenVariant=duplicate-role-claims; endpoint=/api/users/profile] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: JWT Bearer TokenValidationParameters; backend/Program.cs. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 123. ID-AUTHZ-0123 — Từ chối Bearer JWT không hợp lệ [Test signing key/issuer/audience configured · no action side effects] — tokenVariant=duplicate-role-claims; endpoint=/api/users/change-password [ID-AUTHZ-0123]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 123 |
| 2 | **ID/Mã kiểm thử** | ID-AUTHZ-0123 |
| 3 | **Tên kiểm thử** | Từ chối Bearer JWT không hợp lệ [Test signing key/issuer/audience configured · no action side effects] — tokenVariant=duplicate-role-claims; endpoint=/api/users/change-password [ID-AUTHZ-0123] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'JWT rejection matrix' khi 'Invalid bearer token on authenticated route' bằng dữ liệu 'tokenVariant=duplicate-role-claims; endpoint=/api/users/change-password'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Test signing key/issuer/audience configured; no action side effects |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: ; principal/claims from Preconditions; body only if named in TestData. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Invalid bearer token on authenticated route: Test signing key/issuer/audience configured · no action side effects — tokenVariant=duplicate-role-claims; endpoint=/api/users/change-password]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: Test signing key/issuer/audience configured · no action side effects] Fixture values: Test signing key/issuer/audience configured; no action side effects; case input: tokenVariant=duplicate-role-claims; endpoint=/api/users/change-password; request/action: ; principal/claims from Preconditions; body only if named in TestData |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 401. Đối chiếu status theo principal/role; route bị từ chối không được gọi service hoặc thay đổi DB. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: 401; no profile/password/subscription write; no exception details or token echo [Đối chiếu cho biến thể: Invalid bearer token on authenticated route: Test signing key/issuer/audience configured · no action side effects — tokenVariant=duplicate-role-claims; endpoint=/api/users/change-password] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: JWT Bearer TokenValidationParameters; backend/Program.cs. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 124. ID-AUTHZ-0124 — Từ chối Bearer JWT không hợp lệ [Test signing key/issuer/audience configured · no action side effects] — tokenVariant=duplicate-role-claims; endpoint=/api/users/subscription/renew [ID-AUTHZ-0124]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 124 |
| 2 | **ID/Mã kiểm thử** | ID-AUTHZ-0124 |
| 3 | **Tên kiểm thử** | Từ chối Bearer JWT không hợp lệ [Test signing key/issuer/audience configured · no action side effects] — tokenVariant=duplicate-role-claims; endpoint=/api/users/subscription/renew [ID-AUTHZ-0124] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'JWT rejection matrix' khi 'Invalid bearer token on authenticated route' bằng dữ liệu 'tokenVariant=duplicate-role-claims; endpoint=/api/users/subscription/renew'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Test signing key/issuer/audience configured; no action side effects |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: ; principal/claims from Preconditions; body only if named in TestData. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Invalid bearer token on authenticated route: Test signing key/issuer/audience configured · no action side effects — tokenVariant=duplicate-role-claims; endpoint=/api/users/subscription/renew]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: Test signing key/issuer/audience configured · no action side effects] Fixture values: Test signing key/issuer/audience configured; no action side effects; case input: tokenVariant=duplicate-role-claims; endpoint=/api/users/subscription/renew; request/action: ; principal/claims from Preconditions; body only if named in TestData |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 401. Đối chiếu status theo principal/role; route bị từ chối không được gọi service hoặc thay đổi DB. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: 401; no profile/password/subscription write; no exception details or token echo [Đối chiếu cho biến thể: Invalid bearer token on authenticated route: Test signing key/issuer/audience configured · no action side effects — tokenVariant=duplicate-role-claims; endpoint=/api/users/subscription/renew] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: JWT Bearer TokenValidationParameters; backend/Program.cs. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 125. ID-AUTHZ-0125 — Từ chối Bearer JWT không hợp lệ [Test signing key/issuer/audience configured · no action side effects] — tokenVariant=invalid-base64-segment; endpoint=/api/auth/me [ID-AUTHZ-0125]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 125 |
| 2 | **ID/Mã kiểm thử** | ID-AUTHZ-0125 |
| 3 | **Tên kiểm thử** | Từ chối Bearer JWT không hợp lệ [Test signing key/issuer/audience configured · no action side effects] — tokenVariant=invalid-base64-segment; endpoint=/api/auth/me [ID-AUTHZ-0125] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'JWT rejection matrix' khi 'Invalid bearer token on authenticated route' bằng dữ liệu 'tokenVariant=invalid-base64-segment; endpoint=/api/auth/me'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Test signing key/issuer/audience configured; no action side effects |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: ; principal/claims from Preconditions; body only if named in TestData. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Invalid bearer token on authenticated route: Test signing key/issuer/audience configured · no action side effects — tokenVariant=invalid-base64-segment; endpoint=/api/auth/me]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: Test signing key/issuer/audience configured · no action side effects] Fixture values: Test signing key/issuer/audience configured; no action side effects; case input: tokenVariant=invalid-base64-segment; endpoint=/api/auth/me; request/action: ; principal/claims from Preconditions; body only if named in TestData |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 401. Đối chiếu status theo principal/role; route bị từ chối không được gọi service hoặc thay đổi DB. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: 401; no profile/password/subscription write; no exception details or token echo [Đối chiếu cho biến thể: Invalid bearer token on authenticated route: Test signing key/issuer/audience configured · no action side effects — tokenVariant=invalid-base64-segment; endpoint=/api/auth/me] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: JWT Bearer TokenValidationParameters; backend/Program.cs. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 126. ID-AUTHZ-0126 — Từ chối Bearer JWT không hợp lệ [Test signing key/issuer/audience configured · no action side effects] — tokenVariant=invalid-base64-segment; endpoint=/api/users/profile [ID-AUTHZ-0126]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 126 |
| 2 | **ID/Mã kiểm thử** | ID-AUTHZ-0126 |
| 3 | **Tên kiểm thử** | Từ chối Bearer JWT không hợp lệ [Test signing key/issuer/audience configured · no action side effects] — tokenVariant=invalid-base64-segment; endpoint=/api/users/profile [ID-AUTHZ-0126] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'JWT rejection matrix' khi 'Invalid bearer token on authenticated route' bằng dữ liệu 'tokenVariant=invalid-base64-segment; endpoint=/api/users/profile'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Test signing key/issuer/audience configured; no action side effects |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: ; principal/claims from Preconditions; body only if named in TestData. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Invalid bearer token on authenticated route: Test signing key/issuer/audience configured · no action side effects — tokenVariant=invalid-base64-segment; endpoint=/api/users/profile]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: Test signing key/issuer/audience configured · no action side effects] Fixture values: Test signing key/issuer/audience configured; no action side effects; case input: tokenVariant=invalid-base64-segment; endpoint=/api/users/profile; request/action: ; principal/claims from Preconditions; body only if named in TestData |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 401. Đối chiếu status theo principal/role; route bị từ chối không được gọi service hoặc thay đổi DB. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: 401; no profile/password/subscription write; no exception details or token echo [Đối chiếu cho biến thể: Invalid bearer token on authenticated route: Test signing key/issuer/audience configured · no action side effects — tokenVariant=invalid-base64-segment; endpoint=/api/users/profile] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: JWT Bearer TokenValidationParameters; backend/Program.cs. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 127. ID-AUTHZ-0127 — Từ chối Bearer JWT không hợp lệ [Test signing key/issuer/audience configured · no action side effects] — tokenVariant=invalid-base64-segment; endpoint=/api/users/change-password [ID-AUTHZ-0127]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 127 |
| 2 | **ID/Mã kiểm thử** | ID-AUTHZ-0127 |
| 3 | **Tên kiểm thử** | Từ chối Bearer JWT không hợp lệ [Test signing key/issuer/audience configured · no action side effects] — tokenVariant=invalid-base64-segment; endpoint=/api/users/change-password [ID-AUTHZ-0127] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'JWT rejection matrix' khi 'Invalid bearer token on authenticated route' bằng dữ liệu 'tokenVariant=invalid-base64-segment; endpoint=/api/users/change-password'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Test signing key/issuer/audience configured; no action side effects |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: ; principal/claims from Preconditions; body only if named in TestData. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Invalid bearer token on authenticated route: Test signing key/issuer/audience configured · no action side effects — tokenVariant=invalid-base64-segment; endpoint=/api/users/change-password]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: Test signing key/issuer/audience configured · no action side effects] Fixture values: Test signing key/issuer/audience configured; no action side effects; case input: tokenVariant=invalid-base64-segment; endpoint=/api/users/change-password; request/action: ; principal/claims from Preconditions; body only if named in TestData |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 401. Đối chiếu status theo principal/role; route bị từ chối không được gọi service hoặc thay đổi DB. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: 401; no profile/password/subscription write; no exception details or token echo [Đối chiếu cho biến thể: Invalid bearer token on authenticated route: Test signing key/issuer/audience configured · no action side effects — tokenVariant=invalid-base64-segment; endpoint=/api/users/change-password] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: JWT Bearer TokenValidationParameters; backend/Program.cs. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 128. ID-AUTHZ-0128 — Từ chối Bearer JWT không hợp lệ [Test signing key/issuer/audience configured · no action side effects] — tokenVariant=invalid-base64-segment; endpoint=/api/users/subscription/renew [ID-AUTHZ-0128]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 128 |
| 2 | **ID/Mã kiểm thử** | ID-AUTHZ-0128 |
| 3 | **Tên kiểm thử** | Từ chối Bearer JWT không hợp lệ [Test signing key/issuer/audience configured · no action side effects] — tokenVariant=invalid-base64-segment; endpoint=/api/users/subscription/renew [ID-AUTHZ-0128] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'JWT rejection matrix' khi 'Invalid bearer token on authenticated route' bằng dữ liệu 'tokenVariant=invalid-base64-segment; endpoint=/api/users/subscription/renew'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Test signing key/issuer/audience configured; no action side effects |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: ; principal/claims from Preconditions; body only if named in TestData. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Invalid bearer token on authenticated route: Test signing key/issuer/audience configured · no action side effects — tokenVariant=invalid-base64-segment; endpoint=/api/users/subscription/renew]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: Test signing key/issuer/audience configured · no action side effects] Fixture values: Test signing key/issuer/audience configured; no action side effects; case input: tokenVariant=invalid-base64-segment; endpoint=/api/users/subscription/renew; request/action: ; principal/claims from Preconditions; body only if named in TestData |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 401. Đối chiếu status theo principal/role; route bị từ chối không được gọi service hoặc thay đổi DB. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: 401; no profile/password/subscription write; no exception details or token echo [Đối chiếu cho biến thể: Invalid bearer token on authenticated route: Test signing key/issuer/audience configured · no action side effects — tokenVariant=invalid-base64-segment; endpoint=/api/users/subscription/renew] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: JWT Bearer TokenValidationParameters; backend/Program.cs. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 129. ID-AUTHZ-0129 — Toàn vẹn JWT Claims & chống giả mạo Header [JWT is signed by test key · vary only named claim/header] — claimVariant=missing-nameidentifier; endpointContext=auth-me [ID-AUTHZ-0129]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 129 |
| 2 | **ID/Mã kiểm thử** | ID-AUTHZ-0129 |
| 3 | **Tên kiểm thử** | Toàn vẹn JWT Claims & chống giả mạo Header [JWT is signed by test key · vary only named claim/header] — claimVariant=missing-nameidentifier; endpointContext=auth-me [ID-AUTHZ-0129] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'JWT claim and identity propagation' khi 'Claim integrity and forged header behavior' bằng dữ liệu 'claimVariant=missing-nameidentifier; endpointContext=auth-me'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: JWT is signed by test key; vary only named claim/header |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: ; principal/claims from Preconditions; body only if named in TestData. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Claim integrity and forged header behavior: JWT is signed by test key · vary only named claim/header — claimVariant=missing-nameidentifier; endpointContext=auth-me]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: JWT is signed by test key · vary only named claim/header] Fixture values: JWT is signed by test key; vary only named claim/header; case input: claimVariant=missing-nameidentifier; endpointContext=auth-me; request/action: ; principal/claims from Preconditions; body only if named in TestData |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 401. Đối chiếu status theo principal/role; route bị từ chối không được gọi service hoặc thay đổi DB. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: 401/404 according to parsed id; no other user data [Đối chiếu cho biến thể: Claim integrity and forged header behavior: JWT is signed by test key · vary only named claim/header — claimVariant=missing-nameidentifier; endpointContext=auth-me] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: TokenService.GenerateJwtToken; IdentityPropagationMiddleware; endpoint authorization. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 130. ID-AUTHZ-0130 — Toàn vẹn JWT Claims & chống giả mạo Header [JWT is signed by test key · vary only named claim/header] — claimVariant=missing-nameidentifier; endpointContext=profile-get [ID-AUTHZ-0130]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 130 |
| 2 | **ID/Mã kiểm thử** | ID-AUTHZ-0130 |
| 3 | **Tên kiểm thử** | Toàn vẹn JWT Claims & chống giả mạo Header [JWT is signed by test key · vary only named claim/header] — claimVariant=missing-nameidentifier; endpointContext=profile-get [ID-AUTHZ-0130] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'JWT claim and identity propagation' khi 'Claim integrity and forged header behavior' bằng dữ liệu 'claimVariant=missing-nameidentifier; endpointContext=profile-get'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: JWT is signed by test key; vary only named claim/header |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: ; principal/claims from Preconditions; body only if named in TestData. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Claim integrity and forged header behavior: JWT is signed by test key · vary only named claim/header — claimVariant=missing-nameidentifier; endpointContext=profile-get]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: JWT is signed by test key · vary only named claim/header] Fixture values: JWT is signed by test key; vary only named claim/header; case input: claimVariant=missing-nameidentifier; endpointContext=profile-get; request/action: ; principal/claims from Preconditions; body only if named in TestData |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 401. Đối chiếu status theo principal/role; route bị từ chối không được gọi service hoặc thay đổi DB. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: 401; profile action not reached [Đối chiếu cho biến thể: Claim integrity and forged header behavior: JWT is signed by test key · vary only named claim/header — claimVariant=missing-nameidentifier; endpointContext=profile-get] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: TokenService.GenerateJwtToken; IdentityPropagationMiddleware; endpoint authorization. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 131. ID-AUTHZ-0131 — Toàn vẹn JWT Claims & chống giả mạo Header [JWT is signed by test key · vary only named claim/header] — claimVariant=missing-nameidentifier; endpointContext=admin-list [ID-AUTHZ-0131]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 131 |
| 2 | **ID/Mã kiểm thử** | ID-AUTHZ-0131 |
| 3 | **Tên kiểm thử** | Toàn vẹn JWT Claims & chống giả mạo Header [JWT is signed by test key · vary only named claim/header] — claimVariant=missing-nameidentifier; endpointContext=admin-list [ID-AUTHZ-0131] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'JWT claim and identity propagation' khi 'Claim integrity and forged header behavior' bằng dữ liệu 'claimVariant=missing-nameidentifier; endpointContext=admin-list'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: JWT is signed by test key; vary only named claim/header |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: ; principal/claims from Preconditions; body only if named in TestData. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Claim integrity and forged header behavior: JWT is signed by test key · vary only named claim/header — claimVariant=missing-nameidentifier; endpointContext=admin-list]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: JWT is signed by test key · vary only named claim/header] Fixture values: JWT is signed by test key; vary only named claim/header; case input: claimVariant=missing-nameidentifier; endpointContext=admin-list; request/action: ; principal/claims from Preconditions; body only if named in TestData |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 403. Đối chiếu status theo principal/role; route bị từ chối không được gọi service hoặc thay đổi DB. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: 403 unless signed token role is ADMIN; no list leakage [Đối chiếu cho biến thể: Claim integrity and forged header behavior: JWT is signed by test key · vary only named claim/header — claimVariant=missing-nameidentifier; endpointContext=admin-list] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: TokenService.GenerateJwtToken; IdentityPropagationMiddleware; endpoint authorization. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 132. ID-AUTHZ-0132 — Toàn vẹn JWT Claims & chống giả mạo Header [JWT is signed by test key · vary only named claim/header] — claimVariant=missing-nameidentifier; endpointContext=chef-revenue [ID-AUTHZ-0132]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 132 |
| 2 | **ID/Mã kiểm thử** | ID-AUTHZ-0132 |
| 3 | **Tên kiểm thử** | Toàn vẹn JWT Claims & chống giả mạo Header [JWT is signed by test key · vary only named claim/header] — claimVariant=missing-nameidentifier; endpointContext=chef-revenue [ID-AUTHZ-0132] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'JWT claim and identity propagation' khi 'Claim integrity and forged header behavior' bằng dữ liệu 'claimVariant=missing-nameidentifier; endpointContext=chef-revenue'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: JWT is signed by test key; vary only named claim/header |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: ; principal/claims from Preconditions; body only if named in TestData. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Claim integrity and forged header behavior: JWT is signed by test key · vary only named claim/header — claimVariant=missing-nameidentifier; endpointContext=chef-revenue]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: JWT is signed by test key · vary only named claim/header] Fixture values: JWT is signed by test key; vary only named claim/header; case input: claimVariant=missing-nameidentifier; endpointContext=chef-revenue; request/action: ; principal/claims from Preconditions; body only if named in TestData |
| 8 | **Kết quả mong đợi** | Xác nhận đúng status 401 hoặc 403 theo trạng thái authentication/role của case; không ép thành một status duy nhất khi contract cho phép cả hai. Đối chiếu status theo principal/role; route bị từ chối không được gọi service hoặc thay đổi DB. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: 401/403; no revenue data leakage [Đối chiếu cho biến thể: Claim integrity and forged header behavior: JWT is signed by test key · vary only named claim/header — claimVariant=missing-nameidentifier; endpointContext=chef-revenue] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: TokenService.GenerateJwtToken; IdentityPropagationMiddleware; endpoint authorization. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 133. ID-AUTHZ-0133 — Toàn vẹn JWT Claims & chống giả mạo Header [JWT is signed by test key · vary only named claim/header] — claimVariant=nonnumeric-nameidentifier; endpointContext=auth-me [ID-AUTHZ-0133]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 133 |
| 2 | **ID/Mã kiểm thử** | ID-AUTHZ-0133 |
| 3 | **Tên kiểm thử** | Toàn vẹn JWT Claims & chống giả mạo Header [JWT is signed by test key · vary only named claim/header] — claimVariant=nonnumeric-nameidentifier; endpointContext=auth-me [ID-AUTHZ-0133] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'JWT claim and identity propagation' khi 'Claim integrity and forged header behavior' bằng dữ liệu 'claimVariant=nonnumeric-nameidentifier; endpointContext=auth-me'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: JWT is signed by test key; vary only named claim/header |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: ; principal/claims from Preconditions; body only if named in TestData. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Claim integrity and forged header behavior: JWT is signed by test key · vary only named claim/header — claimVariant=nonnumeric-nameidentifier; endpointContext=auth-me]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: JWT is signed by test key · vary only named claim/header] Fixture values: JWT is signed by test key; vary only named claim/header; case input: claimVariant=nonnumeric-nameidentifier; endpointContext=auth-me; request/action: ; principal/claims from Preconditions; body only if named in TestData |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 401. Đối chiếu status theo principal/role; route bị từ chối không được gọi service hoặc thay đổi DB. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: 401/404 according to parsed id; no other user data [Đối chiếu cho biến thể: Claim integrity and forged header behavior: JWT is signed by test key · vary only named claim/header — claimVariant=nonnumeric-nameidentifier; endpointContext=auth-me] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: TokenService.GenerateJwtToken; IdentityPropagationMiddleware; endpoint authorization. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 134. ID-AUTHZ-0134 — Toàn vẹn JWT Claims & chống giả mạo Header [JWT is signed by test key · vary only named claim/header] — claimVariant=nonnumeric-nameidentifier; endpointContext=profile-get [ID-AUTHZ-0134]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 134 |
| 2 | **ID/Mã kiểm thử** | ID-AUTHZ-0134 |
| 3 | **Tên kiểm thử** | Toàn vẹn JWT Claims & chống giả mạo Header [JWT is signed by test key · vary only named claim/header] — claimVariant=nonnumeric-nameidentifier; endpointContext=profile-get [ID-AUTHZ-0134] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'JWT claim and identity propagation' khi 'Claim integrity and forged header behavior' bằng dữ liệu 'claimVariant=nonnumeric-nameidentifier; endpointContext=profile-get'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: JWT is signed by test key; vary only named claim/header |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: ; principal/claims from Preconditions; body only if named in TestData. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Claim integrity and forged header behavior: JWT is signed by test key · vary only named claim/header — claimVariant=nonnumeric-nameidentifier; endpointContext=profile-get]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: JWT is signed by test key · vary only named claim/header] Fixture values: JWT is signed by test key; vary only named claim/header; case input: claimVariant=nonnumeric-nameidentifier; endpointContext=profile-get; request/action: ; principal/claims from Preconditions; body only if named in TestData |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 401. Đối chiếu status theo principal/role; route bị từ chối không được gọi service hoặc thay đổi DB. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: 401; profile action not reached [Đối chiếu cho biến thể: Claim integrity and forged header behavior: JWT is signed by test key · vary only named claim/header — claimVariant=nonnumeric-nameidentifier; endpointContext=profile-get] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: TokenService.GenerateJwtToken; IdentityPropagationMiddleware; endpoint authorization. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 135. ID-AUTHZ-0135 — Toàn vẹn JWT Claims & chống giả mạo Header [JWT is signed by test key · vary only named claim/header] — claimVariant=nonnumeric-nameidentifier; endpointContext=admin-list [ID-AUTHZ-0135]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 135 |
| 2 | **ID/Mã kiểm thử** | ID-AUTHZ-0135 |
| 3 | **Tên kiểm thử** | Toàn vẹn JWT Claims & chống giả mạo Header [JWT is signed by test key · vary only named claim/header] — claimVariant=nonnumeric-nameidentifier; endpointContext=admin-list [ID-AUTHZ-0135] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'JWT claim and identity propagation' khi 'Claim integrity and forged header behavior' bằng dữ liệu 'claimVariant=nonnumeric-nameidentifier; endpointContext=admin-list'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: JWT is signed by test key; vary only named claim/header |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: ; principal/claims from Preconditions; body only if named in TestData. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Claim integrity and forged header behavior: JWT is signed by test key · vary only named claim/header — claimVariant=nonnumeric-nameidentifier; endpointContext=admin-list]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: JWT is signed by test key · vary only named claim/header] Fixture values: JWT is signed by test key; vary only named claim/header; case input: claimVariant=nonnumeric-nameidentifier; endpointContext=admin-list; request/action: ; principal/claims from Preconditions; body only if named in TestData |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 403. Đối chiếu status theo principal/role; route bị từ chối không được gọi service hoặc thay đổi DB. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: 403 unless signed token role is ADMIN; no list leakage [Đối chiếu cho biến thể: Claim integrity and forged header behavior: JWT is signed by test key · vary only named claim/header — claimVariant=nonnumeric-nameidentifier; endpointContext=admin-list] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: TokenService.GenerateJwtToken; IdentityPropagationMiddleware; endpoint authorization. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 136. ID-AUTHZ-0136 — Toàn vẹn JWT Claims & chống giả mạo Header [JWT is signed by test key · vary only named claim/header] — claimVariant=nonnumeric-nameidentifier; endpointContext=chef-revenue [ID-AUTHZ-0136]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 136 |
| 2 | **ID/Mã kiểm thử** | ID-AUTHZ-0136 |
| 3 | **Tên kiểm thử** | Toàn vẹn JWT Claims & chống giả mạo Header [JWT is signed by test key · vary only named claim/header] — claimVariant=nonnumeric-nameidentifier; endpointContext=chef-revenue [ID-AUTHZ-0136] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'JWT claim and identity propagation' khi 'Claim integrity and forged header behavior' bằng dữ liệu 'claimVariant=nonnumeric-nameidentifier; endpointContext=chef-revenue'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: JWT is signed by test key; vary only named claim/header |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: ; principal/claims from Preconditions; body only if named in TestData. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Claim integrity and forged header behavior: JWT is signed by test key · vary only named claim/header — claimVariant=nonnumeric-nameidentifier; endpointContext=chef-revenue]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: JWT is signed by test key · vary only named claim/header] Fixture values: JWT is signed by test key; vary only named claim/header; case input: claimVariant=nonnumeric-nameidentifier; endpointContext=chef-revenue; request/action: ; principal/claims from Preconditions; body only if named in TestData |
| 8 | **Kết quả mong đợi** | Xác nhận đúng status 401 hoặc 403 theo trạng thái authentication/role của case; không ép thành một status duy nhất khi contract cho phép cả hai. Đối chiếu status theo principal/role; route bị từ chối không được gọi service hoặc thay đổi DB. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: 401/403; no revenue data leakage [Đối chiếu cho biến thể: Claim integrity and forged header behavior: JWT is signed by test key · vary only named claim/header — claimVariant=nonnumeric-nameidentifier; endpointContext=chef-revenue] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: TokenService.GenerateJwtToken; IdentityPropagationMiddleware; endpoint authorization. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 137. ID-AUTHZ-0137 — Toàn vẹn JWT Claims & chống giả mạo Header [JWT is signed by test key · vary only named claim/header] — claimVariant=zero-nameidentifier; endpointContext=auth-me [ID-AUTHZ-0137]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 137 |
| 2 | **ID/Mã kiểm thử** | ID-AUTHZ-0137 |
| 3 | **Tên kiểm thử** | Toàn vẹn JWT Claims & chống giả mạo Header [JWT is signed by test key · vary only named claim/header] — claimVariant=zero-nameidentifier; endpointContext=auth-me [ID-AUTHZ-0137] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'JWT claim and identity propagation' khi 'Claim integrity and forged header behavior' bằng dữ liệu 'claimVariant=zero-nameidentifier; endpointContext=auth-me'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: JWT is signed by test key; vary only named claim/header |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: ; principal/claims from Preconditions; body only if named in TestData. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Claim integrity and forged header behavior: JWT is signed by test key · vary only named claim/header — claimVariant=zero-nameidentifier; endpointContext=auth-me]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: JWT is signed by test key · vary only named claim/header] Fixture values: JWT is signed by test key; vary only named claim/header; case input: claimVariant=zero-nameidentifier; endpointContext=auth-me; request/action: ; principal/claims from Preconditions; body only if named in TestData |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 401. Đối chiếu status theo principal/role; route bị từ chối không được gọi service hoặc thay đổi DB. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: 401/404 according to parsed id; no other user data [Đối chiếu cho biến thể: Claim integrity and forged header behavior: JWT is signed by test key · vary only named claim/header — claimVariant=zero-nameidentifier; endpointContext=auth-me] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: TokenService.GenerateJwtToken; IdentityPropagationMiddleware; endpoint authorization. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 138. ID-AUTHZ-0138 — Toàn vẹn JWT Claims & chống giả mạo Header [JWT is signed by test key · vary only named claim/header] — claimVariant=zero-nameidentifier; endpointContext=profile-get [ID-AUTHZ-0138]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 138 |
| 2 | **ID/Mã kiểm thử** | ID-AUTHZ-0138 |
| 3 | **Tên kiểm thử** | Toàn vẹn JWT Claims & chống giả mạo Header [JWT is signed by test key · vary only named claim/header] — claimVariant=zero-nameidentifier; endpointContext=profile-get [ID-AUTHZ-0138] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'JWT claim and identity propagation' khi 'Claim integrity and forged header behavior' bằng dữ liệu 'claimVariant=zero-nameidentifier; endpointContext=profile-get'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: JWT is signed by test key; vary only named claim/header |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: ; principal/claims from Preconditions; body only if named in TestData. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Claim integrity and forged header behavior: JWT is signed by test key · vary only named claim/header — claimVariant=zero-nameidentifier; endpointContext=profile-get]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: JWT is signed by test key · vary only named claim/header] Fixture values: JWT is signed by test key; vary only named claim/header; case input: claimVariant=zero-nameidentifier; endpointContext=profile-get; request/action: ; principal/claims from Preconditions; body only if named in TestData |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 200. Đối chiếu status theo principal/role; route bị từ chối không được gọi service hoặc thay đổi DB. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: 200 envelope failure for absent user; no other profile [Đối chiếu cho biến thể: Claim integrity and forged header behavior: JWT is signed by test key · vary only named claim/header — claimVariant=zero-nameidentifier; endpointContext=profile-get] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: TokenService.GenerateJwtToken; IdentityPropagationMiddleware; endpoint authorization. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 139. ID-AUTHZ-0139 — Toàn vẹn JWT Claims & chống giả mạo Header [JWT is signed by test key · vary only named claim/header] — claimVariant=zero-nameidentifier; endpointContext=admin-list [ID-AUTHZ-0139]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 139 |
| 2 | **ID/Mã kiểm thử** | ID-AUTHZ-0139 |
| 3 | **Tên kiểm thử** | Toàn vẹn JWT Claims & chống giả mạo Header [JWT is signed by test key · vary only named claim/header] — claimVariant=zero-nameidentifier; endpointContext=admin-list [ID-AUTHZ-0139] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'JWT claim and identity propagation' khi 'Claim integrity and forged header behavior' bằng dữ liệu 'claimVariant=zero-nameidentifier; endpointContext=admin-list'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: JWT is signed by test key; vary only named claim/header |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: ; principal/claims from Preconditions; body only if named in TestData. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Claim integrity and forged header behavior: JWT is signed by test key · vary only named claim/header — claimVariant=zero-nameidentifier; endpointContext=admin-list]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: JWT is signed by test key · vary only named claim/header] Fixture values: JWT is signed by test key; vary only named claim/header; case input: claimVariant=zero-nameidentifier; endpointContext=admin-list; request/action: ; principal/claims from Preconditions; body only if named in TestData |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 403. Đối chiếu status theo principal/role; route bị từ chối không được gọi service hoặc thay đổi DB. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: 403 unless signed token role is ADMIN; no list leakage [Đối chiếu cho biến thể: Claim integrity and forged header behavior: JWT is signed by test key · vary only named claim/header — claimVariant=zero-nameidentifier; endpointContext=admin-list] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: TokenService.GenerateJwtToken; IdentityPropagationMiddleware; endpoint authorization. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 140. ID-AUTHZ-0140 — Toàn vẹn JWT Claims & chống giả mạo Header [JWT is signed by test key · vary only named claim/header] — claimVariant=zero-nameidentifier; endpointContext=chef-revenue [ID-AUTHZ-0140]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 140 |
| 2 | **ID/Mã kiểm thử** | ID-AUTHZ-0140 |
| 3 | **Tên kiểm thử** | Toàn vẹn JWT Claims & chống giả mạo Header [JWT is signed by test key · vary only named claim/header] — claimVariant=zero-nameidentifier; endpointContext=chef-revenue [ID-AUTHZ-0140] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'JWT claim and identity propagation' khi 'Claim integrity and forged header behavior' bằng dữ liệu 'claimVariant=zero-nameidentifier; endpointContext=chef-revenue'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: JWT is signed by test key; vary only named claim/header |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: ; principal/claims from Preconditions; body only if named in TestData. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Claim integrity and forged header behavior: JWT is signed by test key · vary only named claim/header — claimVariant=zero-nameidentifier; endpointContext=chef-revenue]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: JWT is signed by test key · vary only named claim/header] Fixture values: JWT is signed by test key; vary only named claim/header; case input: claimVariant=zero-nameidentifier; endpointContext=chef-revenue; request/action: ; principal/claims from Preconditions; body only if named in TestData |
| 8 | **Kết quả mong đợi** | Xác nhận đúng status 401 hoặc 403 theo trạng thái authentication/role của case; không ép thành một status duy nhất khi contract cho phép cả hai. Đối chiếu status theo principal/role; route bị từ chối không được gọi service hoặc thay đổi DB. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: 401/403; no revenue data leakage [Đối chiếu cho biến thể: Claim integrity and forged header behavior: JWT is signed by test key · vary only named claim/header — claimVariant=zero-nameidentifier; endpointContext=chef-revenue] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: TokenService.GenerateJwtToken; IdentityPropagationMiddleware; endpoint authorization. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 141. ID-AUTHZ-0141 — Toàn vẹn JWT Claims & chống giả mạo Header [JWT is signed by test key · vary only named claim/header] — claimVariant=negative-nameidentifier; endpointContext=auth-me [ID-AUTHZ-0141]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 141 |
| 2 | **ID/Mã kiểm thử** | ID-AUTHZ-0141 |
| 3 | **Tên kiểm thử** | Toàn vẹn JWT Claims & chống giả mạo Header [JWT is signed by test key · vary only named claim/header] — claimVariant=negative-nameidentifier; endpointContext=auth-me [ID-AUTHZ-0141] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'JWT claim and identity propagation' khi 'Claim integrity and forged header behavior' bằng dữ liệu 'claimVariant=negative-nameidentifier; endpointContext=auth-me'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: JWT is signed by test key; vary only named claim/header |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: ; principal/claims from Preconditions; body only if named in TestData. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Claim integrity and forged header behavior: JWT is signed by test key · vary only named claim/header — claimVariant=negative-nameidentifier; endpointContext=auth-me]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: JWT is signed by test key · vary only named claim/header] Fixture values: JWT is signed by test key; vary only named claim/header; case input: claimVariant=negative-nameidentifier; endpointContext=auth-me; request/action: ; principal/claims from Preconditions; body only if named in TestData |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 401. Đối chiếu status theo principal/role; route bị từ chối không được gọi service hoặc thay đổi DB. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: 401/404 according to parsed id; no other user data [Đối chiếu cho biến thể: Claim integrity and forged header behavior: JWT is signed by test key · vary only named claim/header — claimVariant=negative-nameidentifier; endpointContext=auth-me] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: TokenService.GenerateJwtToken; IdentityPropagationMiddleware; endpoint authorization. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 142. ID-AUTHZ-0142 — Toàn vẹn JWT Claims & chống giả mạo Header [JWT is signed by test key · vary only named claim/header] — claimVariant=negative-nameidentifier; endpointContext=profile-get [ID-AUTHZ-0142]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 142 |
| 2 | **ID/Mã kiểm thử** | ID-AUTHZ-0142 |
| 3 | **Tên kiểm thử** | Toàn vẹn JWT Claims & chống giả mạo Header [JWT is signed by test key · vary only named claim/header] — claimVariant=negative-nameidentifier; endpointContext=profile-get [ID-AUTHZ-0142] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'JWT claim and identity propagation' khi 'Claim integrity and forged header behavior' bằng dữ liệu 'claimVariant=negative-nameidentifier; endpointContext=profile-get'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: JWT is signed by test key; vary only named claim/header |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: ; principal/claims from Preconditions; body only if named in TestData. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Claim integrity and forged header behavior: JWT is signed by test key · vary only named claim/header — claimVariant=negative-nameidentifier; endpointContext=profile-get]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: JWT is signed by test key · vary only named claim/header] Fixture values: JWT is signed by test key; vary only named claim/header; case input: claimVariant=negative-nameidentifier; endpointContext=profile-get; request/action: ; principal/claims from Preconditions; body only if named in TestData |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 200. Đối chiếu status theo principal/role; route bị từ chối không được gọi service hoặc thay đổi DB. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: 200 envelope failure for absent user; no other profile [Đối chiếu cho biến thể: Claim integrity and forged header behavior: JWT is signed by test key · vary only named claim/header — claimVariant=negative-nameidentifier; endpointContext=profile-get] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: TokenService.GenerateJwtToken; IdentityPropagationMiddleware; endpoint authorization. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 143. ID-AUTHZ-0143 — Toàn vẹn JWT Claims & chống giả mạo Header [JWT is signed by test key · vary only named claim/header] — claimVariant=negative-nameidentifier; endpointContext=admin-list [ID-AUTHZ-0143]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 143 |
| 2 | **ID/Mã kiểm thử** | ID-AUTHZ-0143 |
| 3 | **Tên kiểm thử** | Toàn vẹn JWT Claims & chống giả mạo Header [JWT is signed by test key · vary only named claim/header] — claimVariant=negative-nameidentifier; endpointContext=admin-list [ID-AUTHZ-0143] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'JWT claim and identity propagation' khi 'Claim integrity and forged header behavior' bằng dữ liệu 'claimVariant=negative-nameidentifier; endpointContext=admin-list'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: JWT is signed by test key; vary only named claim/header |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: ; principal/claims from Preconditions; body only if named in TestData. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Claim integrity and forged header behavior: JWT is signed by test key · vary only named claim/header — claimVariant=negative-nameidentifier; endpointContext=admin-list]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: JWT is signed by test key · vary only named claim/header] Fixture values: JWT is signed by test key; vary only named claim/header; case input: claimVariant=negative-nameidentifier; endpointContext=admin-list; request/action: ; principal/claims from Preconditions; body only if named in TestData |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 403. Đối chiếu status theo principal/role; route bị từ chối không được gọi service hoặc thay đổi DB. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: 403 unless signed token role is ADMIN; no list leakage [Đối chiếu cho biến thể: Claim integrity and forged header behavior: JWT is signed by test key · vary only named claim/header — claimVariant=negative-nameidentifier; endpointContext=admin-list] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: TokenService.GenerateJwtToken; IdentityPropagationMiddleware; endpoint authorization. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 144. ID-AUTHZ-0144 — Toàn vẹn JWT Claims & chống giả mạo Header [JWT is signed by test key · vary only named claim/header] — claimVariant=negative-nameidentifier; endpointContext=chef-revenue [ID-AUTHZ-0144]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 144 |
| 2 | **ID/Mã kiểm thử** | ID-AUTHZ-0144 |
| 3 | **Tên kiểm thử** | Toàn vẹn JWT Claims & chống giả mạo Header [JWT is signed by test key · vary only named claim/header] — claimVariant=negative-nameidentifier; endpointContext=chef-revenue [ID-AUTHZ-0144] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'JWT claim and identity propagation' khi 'Claim integrity and forged header behavior' bằng dữ liệu 'claimVariant=negative-nameidentifier; endpointContext=chef-revenue'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: JWT is signed by test key; vary only named claim/header |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: ; principal/claims from Preconditions; body only if named in TestData. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Claim integrity and forged header behavior: JWT is signed by test key · vary only named claim/header — claimVariant=negative-nameidentifier; endpointContext=chef-revenue]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: JWT is signed by test key · vary only named claim/header] Fixture values: JWT is signed by test key; vary only named claim/header; case input: claimVariant=negative-nameidentifier; endpointContext=chef-revenue; request/action: ; principal/claims from Preconditions; body only if named in TestData |
| 8 | **Kết quả mong đợi** | Xác nhận đúng status 401 hoặc 403 theo trạng thái authentication/role của case; không ép thành một status duy nhất khi contract cho phép cả hai. Đối chiếu status theo principal/role; route bị từ chối không được gọi service hoặc thay đổi DB. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: 401/403; no revenue data leakage [Đối chiếu cho biến thể: Claim integrity and forged header behavior: JWT is signed by test key · vary only named claim/header — claimVariant=negative-nameidentifier; endpointContext=chef-revenue] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: TokenService.GenerateJwtToken; IdentityPropagationMiddleware; endpoint authorization. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 145. ID-AUTHZ-0145 — Toàn vẹn JWT Claims & chống giả mạo Header [JWT is signed by test key · vary only named claim/header] — claimVariant=missing-role; endpointContext=auth-me [ID-AUTHZ-0145]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 145 |
| 2 | **ID/Mã kiểm thử** | ID-AUTHZ-0145 |
| 3 | **Tên kiểm thử** | Toàn vẹn JWT Claims & chống giả mạo Header [JWT is signed by test key · vary only named claim/header] — claimVariant=missing-role; endpointContext=auth-me [ID-AUTHZ-0145] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'JWT claim and identity propagation' khi 'Claim integrity and forged header behavior' bằng dữ liệu 'claimVariant=missing-role; endpointContext=auth-me'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: JWT is signed by test key; vary only named claim/header |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: ; principal/claims from Preconditions; body only if named in TestData. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Claim integrity and forged header behavior: JWT is signed by test key · vary only named claim/header — claimVariant=missing-role; endpointContext=auth-me]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: JWT is signed by test key · vary only named claim/header] Fixture values: JWT is signed by test key; vary only named claim/header; case input: claimVariant=missing-role; endpointContext=auth-me; request/action: ; principal/claims from Preconditions; body only if named in TestData |
| 8 | **Kết quả mong đợi** | Xác nhận phản hồi HTTP và trạng thái giao dịch khớp chính xác hợp đồng nguồn. Đối chiếu status theo principal/role; route bị từ chối không được gọi service hoặc thay đổi DB. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: Response is scoped to signed NameIdentifier; unsigned headers do not change identity [Đối chiếu cho biến thể: Claim integrity and forged header behavior: JWT is signed by test key · vary only named claim/header — claimVariant=missing-role; endpointContext=auth-me] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: TokenService.GenerateJwtToken; IdentityPropagationMiddleware; endpoint authorization. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 146. ID-AUTHZ-0146 — Toàn vẹn JWT Claims & chống giả mạo Header [JWT is signed by test key · vary only named claim/header] — claimVariant=missing-role; endpointContext=profile-get [ID-AUTHZ-0146]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 146 |
| 2 | **ID/Mã kiểm thử** | ID-AUTHZ-0146 |
| 3 | **Tên kiểm thử** | Toàn vẹn JWT Claims & chống giả mạo Header [JWT is signed by test key · vary only named claim/header] — claimVariant=missing-role; endpointContext=profile-get [ID-AUTHZ-0146] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'JWT claim and identity propagation' khi 'Claim integrity and forged header behavior' bằng dữ liệu 'claimVariant=missing-role; endpointContext=profile-get'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: JWT is signed by test key; vary only named claim/header |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: ; principal/claims from Preconditions; body only if named in TestData. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Claim integrity and forged header behavior: JWT is signed by test key · vary only named claim/header — claimVariant=missing-role; endpointContext=profile-get]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: JWT is signed by test key · vary only named claim/header] Fixture values: JWT is signed by test key; vary only named claim/header; case input: claimVariant=missing-role; endpointContext=profile-get; request/action: ; principal/claims from Preconditions; body only if named in TestData |
| 8 | **Kết quả mong đợi** | Xác nhận phản hồi HTTP và trạng thái giao dịch khớp chính xác hợp đồng nguồn. Đối chiếu status theo principal/role; route bị từ chối không được gọi service hoặc thay đổi DB. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: Only the signed subject profile is returned [Đối chiếu cho biến thể: Claim integrity and forged header behavior: JWT is signed by test key · vary only named claim/header — claimVariant=missing-role; endpointContext=profile-get] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: TokenService.GenerateJwtToken; IdentityPropagationMiddleware; endpoint authorization. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 147. ID-AUTHZ-0147 — Toàn vẹn JWT Claims & chống giả mạo Header [JWT is signed by test key · vary only named claim/header] — claimVariant=missing-role; endpointContext=admin-list [ID-AUTHZ-0147]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 147 |
| 2 | **ID/Mã kiểm thử** | ID-AUTHZ-0147 |
| 3 | **Tên kiểm thử** | Toàn vẹn JWT Claims & chống giả mạo Header [JWT is signed by test key · vary only named claim/header] — claimVariant=missing-role; endpointContext=admin-list [ID-AUTHZ-0147] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'JWT claim and identity propagation' khi 'Claim integrity and forged header behavior' bằng dữ liệu 'claimVariant=missing-role; endpointContext=admin-list'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: JWT is signed by test key; vary only named claim/header |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: ; principal/claims from Preconditions; body only if named in TestData. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Claim integrity and forged header behavior: JWT is signed by test key · vary only named claim/header — claimVariant=missing-role; endpointContext=admin-list]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: JWT is signed by test key · vary only named claim/header] Fixture values: JWT is signed by test key; vary only named claim/header; case input: claimVariant=missing-role; endpointContext=admin-list; request/action: ; principal/claims from Preconditions; body only if named in TestData |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 403. Đối chiếu status theo principal/role; route bị từ chối không được gọi service hoặc thay đổi DB. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: 403 unless signed token role is ADMIN; no list leakage [Đối chiếu cho biến thể: Claim integrity and forged header behavior: JWT is signed by test key · vary only named claim/header — claimVariant=missing-role; endpointContext=admin-list] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: TokenService.GenerateJwtToken; IdentityPropagationMiddleware; endpoint authorization. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 148. ID-AUTHZ-0148 — Toàn vẹn JWT Claims & chống giả mạo Header [JWT is signed by test key · vary only named claim/header] — claimVariant=missing-role; endpointContext=chef-revenue [ID-AUTHZ-0148]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 148 |
| 2 | **ID/Mã kiểm thử** | ID-AUTHZ-0148 |
| 3 | **Tên kiểm thử** | Toàn vẹn JWT Claims & chống giả mạo Header [JWT is signed by test key · vary only named claim/header] — claimVariant=missing-role; endpointContext=chef-revenue [ID-AUTHZ-0148] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'JWT claim and identity propagation' khi 'Claim integrity and forged header behavior' bằng dữ liệu 'claimVariant=missing-role; endpointContext=chef-revenue'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: JWT is signed by test key; vary only named claim/header |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: ; principal/claims from Preconditions; body only if named in TestData. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Claim integrity and forged header behavior: JWT is signed by test key · vary only named claim/header — claimVariant=missing-role; endpointContext=chef-revenue]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: JWT is signed by test key · vary only named claim/header] Fixture values: JWT is signed by test key; vary only named claim/header; case input: claimVariant=missing-role; endpointContext=chef-revenue; request/action: ; principal/claims from Preconditions; body only if named in TestData |
| 8 | **Kết quả mong đợi** | Xác nhận đúng status 401 hoặc 403 theo trạng thái authentication/role của case; không ép thành một status duy nhất khi contract cho phép cả hai. Đối chiếu status theo principal/role; route bị từ chối không được gọi service hoặc thay đổi DB. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: 401/403; no revenue data leakage [Đối chiếu cho biến thể: Claim integrity and forged header behavior: JWT is signed by test key · vary only named claim/header — claimVariant=missing-role; endpointContext=chef-revenue] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: TokenService.GenerateJwtToken; IdentityPropagationMiddleware; endpoint authorization. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 149. ID-AUTHZ-0149 — Toàn vẹn JWT Claims & chống giả mạo Header [JWT is signed by test key · vary only named claim/header] — claimVariant=unknown-role; endpointContext=auth-me [ID-AUTHZ-0149]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 149 |
| 2 | **ID/Mã kiểm thử** | ID-AUTHZ-0149 |
| 3 | **Tên kiểm thử** | Toàn vẹn JWT Claims & chống giả mạo Header [JWT is signed by test key · vary only named claim/header] — claimVariant=unknown-role; endpointContext=auth-me [ID-AUTHZ-0149] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'JWT claim and identity propagation' khi 'Claim integrity and forged header behavior' bằng dữ liệu 'claimVariant=unknown-role; endpointContext=auth-me'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: JWT is signed by test key; vary only named claim/header |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: ; principal/claims from Preconditions; body only if named in TestData. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Claim integrity and forged header behavior: JWT is signed by test key · vary only named claim/header — claimVariant=unknown-role; endpointContext=auth-me]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: JWT is signed by test key · vary only named claim/header] Fixture values: JWT is signed by test key; vary only named claim/header; case input: claimVariant=unknown-role; endpointContext=auth-me; request/action: ; principal/claims from Preconditions; body only if named in TestData |
| 8 | **Kết quả mong đợi** | Xác nhận phản hồi HTTP và trạng thái giao dịch khớp chính xác hợp đồng nguồn. Đối chiếu status theo principal/role; route bị từ chối không được gọi service hoặc thay đổi DB. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: Response is scoped to signed NameIdentifier; unsigned headers do not change identity [Đối chiếu cho biến thể: Claim integrity and forged header behavior: JWT is signed by test key · vary only named claim/header — claimVariant=unknown-role; endpointContext=auth-me] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: TokenService.GenerateJwtToken; IdentityPropagationMiddleware; endpoint authorization. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 150. ID-AUTHZ-0150 — Toàn vẹn JWT Claims & chống giả mạo Header [JWT is signed by test key · vary only named claim/header] — claimVariant=unknown-role; endpointContext=profile-get [ID-AUTHZ-0150]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 150 |
| 2 | **ID/Mã kiểm thử** | ID-AUTHZ-0150 |
| 3 | **Tên kiểm thử** | Toàn vẹn JWT Claims & chống giả mạo Header [JWT is signed by test key · vary only named claim/header] — claimVariant=unknown-role; endpointContext=profile-get [ID-AUTHZ-0150] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'JWT claim and identity propagation' khi 'Claim integrity and forged header behavior' bằng dữ liệu 'claimVariant=unknown-role; endpointContext=profile-get'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: JWT is signed by test key; vary only named claim/header |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: ; principal/claims from Preconditions; body only if named in TestData. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Claim integrity and forged header behavior: JWT is signed by test key · vary only named claim/header — claimVariant=unknown-role; endpointContext=profile-get]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: JWT is signed by test key · vary only named claim/header] Fixture values: JWT is signed by test key; vary only named claim/header; case input: claimVariant=unknown-role; endpointContext=profile-get; request/action: ; principal/claims from Preconditions; body only if named in TestData |
| 8 | **Kết quả mong đợi** | Xác nhận phản hồi HTTP và trạng thái giao dịch khớp chính xác hợp đồng nguồn. Đối chiếu status theo principal/role; route bị từ chối không được gọi service hoặc thay đổi DB. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: Only the signed subject profile is returned [Đối chiếu cho biến thể: Claim integrity and forged header behavior: JWT is signed by test key · vary only named claim/header — claimVariant=unknown-role; endpointContext=profile-get] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: TokenService.GenerateJwtToken; IdentityPropagationMiddleware; endpoint authorization. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 151. ID-AUTHZ-0151 — Toàn vẹn JWT Claims & chống giả mạo Header [JWT is signed by test key · vary only named claim/header] — claimVariant=unknown-role; endpointContext=admin-list [ID-AUTHZ-0151]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 151 |
| 2 | **ID/Mã kiểm thử** | ID-AUTHZ-0151 |
| 3 | **Tên kiểm thử** | Toàn vẹn JWT Claims & chống giả mạo Header [JWT is signed by test key · vary only named claim/header] — claimVariant=unknown-role; endpointContext=admin-list [ID-AUTHZ-0151] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'JWT claim and identity propagation' khi 'Claim integrity and forged header behavior' bằng dữ liệu 'claimVariant=unknown-role; endpointContext=admin-list'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: JWT is signed by test key; vary only named claim/header |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: ; principal/claims from Preconditions; body only if named in TestData. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Claim integrity and forged header behavior: JWT is signed by test key · vary only named claim/header — claimVariant=unknown-role; endpointContext=admin-list]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: JWT is signed by test key · vary only named claim/header] Fixture values: JWT is signed by test key; vary only named claim/header; case input: claimVariant=unknown-role; endpointContext=admin-list; request/action: ; principal/claims from Preconditions; body only if named in TestData |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 403. Đối chiếu status theo principal/role; route bị từ chối không được gọi service hoặc thay đổi DB. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: 403 unless signed token role is ADMIN; no list leakage [Đối chiếu cho biến thể: Claim integrity and forged header behavior: JWT is signed by test key · vary only named claim/header — claimVariant=unknown-role; endpointContext=admin-list] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: TokenService.GenerateJwtToken; IdentityPropagationMiddleware; endpoint authorization. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 152. ID-AUTHZ-0152 — Toàn vẹn JWT Claims & chống giả mạo Header [JWT is signed by test key · vary only named claim/header] — claimVariant=unknown-role; endpointContext=chef-revenue [ID-AUTHZ-0152]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 152 |
| 2 | **ID/Mã kiểm thử** | ID-AUTHZ-0152 |
| 3 | **Tên kiểm thử** | Toàn vẹn JWT Claims & chống giả mạo Header [JWT is signed by test key · vary only named claim/header] — claimVariant=unknown-role; endpointContext=chef-revenue [ID-AUTHZ-0152] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'JWT claim and identity propagation' khi 'Claim integrity and forged header behavior' bằng dữ liệu 'claimVariant=unknown-role; endpointContext=chef-revenue'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: JWT is signed by test key; vary only named claim/header |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: ; principal/claims from Preconditions; body only if named in TestData. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Claim integrity and forged header behavior: JWT is signed by test key · vary only named claim/header — claimVariant=unknown-role; endpointContext=chef-revenue]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: JWT is signed by test key · vary only named claim/header] Fixture values: JWT is signed by test key; vary only named claim/header; case input: claimVariant=unknown-role; endpointContext=chef-revenue; request/action: ; principal/claims from Preconditions; body only if named in TestData |
| 8 | **Kết quả mong đợi** | Xác nhận đúng status 401 hoặc 403 theo trạng thái authentication/role của case; không ép thành một status duy nhất khi contract cho phép cả hai. Đối chiếu status theo principal/role; route bị từ chối không được gọi service hoặc thay đổi DB. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: 401/403; no revenue data leakage [Đối chiếu cho biến thể: Claim integrity and forged header behavior: JWT is signed by test key · vary only named claim/header — claimVariant=unknown-role; endpointContext=chef-revenue] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: TokenService.GenerateJwtToken; IdentityPropagationMiddleware; endpoint authorization. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 153. ID-AUTHZ-0153 — Toàn vẹn JWT Claims & chống giả mạo Header [JWT is signed by test key · vary only named claim/header] — claimVariant=member-role; endpointContext=auth-me [ID-AUTHZ-0153]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 153 |
| 2 | **ID/Mã kiểm thử** | ID-AUTHZ-0153 |
| 3 | **Tên kiểm thử** | Toàn vẹn JWT Claims & chống giả mạo Header [JWT is signed by test key · vary only named claim/header] — claimVariant=member-role; endpointContext=auth-me [ID-AUTHZ-0153] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'JWT claim and identity propagation' khi 'Claim integrity and forged header behavior' bằng dữ liệu 'claimVariant=member-role; endpointContext=auth-me'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: JWT is signed by test key; vary only named claim/header |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: ; principal/claims from Preconditions; body only if named in TestData. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Claim integrity and forged header behavior: JWT is signed by test key · vary only named claim/header — claimVariant=member-role; endpointContext=auth-me]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: JWT is signed by test key · vary only named claim/header] Fixture values: JWT is signed by test key; vary only named claim/header; case input: claimVariant=member-role; endpointContext=auth-me; request/action: ; principal/claims from Preconditions; body only if named in TestData |
| 8 | **Kết quả mong đợi** | Xác nhận phản hồi HTTP và trạng thái giao dịch khớp chính xác hợp đồng nguồn. Đối chiếu status theo principal/role; route bị từ chối không được gọi service hoặc thay đổi DB. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: Response is scoped to signed NameIdentifier; unsigned headers do not change identity [Đối chiếu cho biến thể: Claim integrity and forged header behavior: JWT is signed by test key · vary only named claim/header — claimVariant=member-role; endpointContext=auth-me] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: TokenService.GenerateJwtToken; IdentityPropagationMiddleware; endpoint authorization. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 154. ID-AUTHZ-0154 — Toàn vẹn JWT Claims & chống giả mạo Header [JWT is signed by test key · vary only named claim/header] — claimVariant=member-role; endpointContext=profile-get [ID-AUTHZ-0154]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 154 |
| 2 | **ID/Mã kiểm thử** | ID-AUTHZ-0154 |
| 3 | **Tên kiểm thử** | Toàn vẹn JWT Claims & chống giả mạo Header [JWT is signed by test key · vary only named claim/header] — claimVariant=member-role; endpointContext=profile-get [ID-AUTHZ-0154] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'JWT claim and identity propagation' khi 'Claim integrity and forged header behavior' bằng dữ liệu 'claimVariant=member-role; endpointContext=profile-get'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: JWT is signed by test key; vary only named claim/header |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: ; principal/claims from Preconditions; body only if named in TestData. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Claim integrity and forged header behavior: JWT is signed by test key · vary only named claim/header — claimVariant=member-role; endpointContext=profile-get]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: JWT is signed by test key · vary only named claim/header] Fixture values: JWT is signed by test key; vary only named claim/header; case input: claimVariant=member-role; endpointContext=profile-get; request/action: ; principal/claims from Preconditions; body only if named in TestData |
| 8 | **Kết quả mong đợi** | Xác nhận phản hồi HTTP và trạng thái giao dịch khớp chính xác hợp đồng nguồn. Đối chiếu status theo principal/role; route bị từ chối không được gọi service hoặc thay đổi DB. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: Only the signed subject profile is returned [Đối chiếu cho biến thể: Claim integrity and forged header behavior: JWT is signed by test key · vary only named claim/header — claimVariant=member-role; endpointContext=profile-get] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: TokenService.GenerateJwtToken; IdentityPropagationMiddleware; endpoint authorization. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 155. ID-AUTHZ-0155 — Toàn vẹn JWT Claims & chống giả mạo Header [JWT is signed by test key · vary only named claim/header] — claimVariant=member-role; endpointContext=admin-list [ID-AUTHZ-0155]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 155 |
| 2 | **ID/Mã kiểm thử** | ID-AUTHZ-0155 |
| 3 | **Tên kiểm thử** | Toàn vẹn JWT Claims & chống giả mạo Header [JWT is signed by test key · vary only named claim/header] — claimVariant=member-role; endpointContext=admin-list [ID-AUTHZ-0155] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'JWT claim and identity propagation' khi 'Claim integrity and forged header behavior' bằng dữ liệu 'claimVariant=member-role; endpointContext=admin-list'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: JWT is signed by test key; vary only named claim/header |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: ; principal/claims from Preconditions; body only if named in TestData. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Claim integrity and forged header behavior: JWT is signed by test key · vary only named claim/header — claimVariant=member-role; endpointContext=admin-list]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: JWT is signed by test key · vary only named claim/header] Fixture values: JWT is signed by test key; vary only named claim/header; case input: claimVariant=member-role; endpointContext=admin-list; request/action: ; principal/claims from Preconditions; body only if named in TestData |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 403. Đối chiếu status theo principal/role; route bị từ chối không được gọi service hoặc thay đổi DB. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: 403 unless signed token role is ADMIN; no list leakage [Đối chiếu cho biến thể: Claim integrity and forged header behavior: JWT is signed by test key · vary only named claim/header — claimVariant=member-role; endpointContext=admin-list] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: TokenService.GenerateJwtToken; IdentityPropagationMiddleware; endpoint authorization. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 156. ID-AUTHZ-0156 — Toàn vẹn JWT Claims & chống giả mạo Header [JWT is signed by test key · vary only named claim/header] — claimVariant=member-role; endpointContext=chef-revenue [ID-AUTHZ-0156]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 156 |
| 2 | **ID/Mã kiểm thử** | ID-AUTHZ-0156 |
| 3 | **Tên kiểm thử** | Toàn vẹn JWT Claims & chống giả mạo Header [JWT is signed by test key · vary only named claim/header] — claimVariant=member-role; endpointContext=chef-revenue [ID-AUTHZ-0156] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'JWT claim and identity propagation' khi 'Claim integrity and forged header behavior' bằng dữ liệu 'claimVariant=member-role; endpointContext=chef-revenue'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: JWT is signed by test key; vary only named claim/header |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: ; principal/claims from Preconditions; body only if named in TestData. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Claim integrity and forged header behavior: JWT is signed by test key · vary only named claim/header — claimVariant=member-role; endpointContext=chef-revenue]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: JWT is signed by test key · vary only named claim/header] Fixture values: JWT is signed by test key; vary only named claim/header; case input: claimVariant=member-role; endpointContext=chef-revenue; request/action: ; principal/claims from Preconditions; body only if named in TestData |
| 8 | **Kết quả mong đợi** | Xác nhận đúng status 401 hoặc 403 theo trạng thái authentication/role của case; không ép thành một status duy nhất khi contract cho phép cả hai. Đối chiếu status theo principal/role; route bị từ chối không được gọi service hoặc thay đổi DB. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: 401/403; no revenue data leakage [Đối chiếu cho biến thể: Claim integrity and forged header behavior: JWT is signed by test key · vary only named claim/header — claimVariant=member-role; endpointContext=chef-revenue] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: TokenService.GenerateJwtToken; IdentityPropagationMiddleware; endpoint authorization. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 157. ID-AUTHZ-0157 — Toàn vẹn JWT Claims & chống giả mạo Header [JWT is signed by test key · vary only named claim/header] — claimVariant=chef-role; endpointContext=auth-me [ID-AUTHZ-0157]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 157 |
| 2 | **ID/Mã kiểm thử** | ID-AUTHZ-0157 |
| 3 | **Tên kiểm thử** | Toàn vẹn JWT Claims & chống giả mạo Header [JWT is signed by test key · vary only named claim/header] — claimVariant=chef-role; endpointContext=auth-me [ID-AUTHZ-0157] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'JWT claim and identity propagation' khi 'Claim integrity and forged header behavior' bằng dữ liệu 'claimVariant=chef-role; endpointContext=auth-me'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: JWT is signed by test key; vary only named claim/header |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: ; principal/claims from Preconditions; body only if named in TestData. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Claim integrity and forged header behavior: JWT is signed by test key · vary only named claim/header — claimVariant=chef-role; endpointContext=auth-me]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: JWT is signed by test key · vary only named claim/header] Fixture values: JWT is signed by test key; vary only named claim/header; case input: claimVariant=chef-role; endpointContext=auth-me; request/action: ; principal/claims from Preconditions; body only if named in TestData |
| 8 | **Kết quả mong đợi** | Xác nhận phản hồi HTTP và trạng thái giao dịch khớp chính xác hợp đồng nguồn. Đối chiếu status theo principal/role; route bị từ chối không được gọi service hoặc thay đổi DB. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: Response is scoped to signed NameIdentifier; unsigned headers do not change identity [Đối chiếu cho biến thể: Claim integrity and forged header behavior: JWT is signed by test key · vary only named claim/header — claimVariant=chef-role; endpointContext=auth-me] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: TokenService.GenerateJwtToken; IdentityPropagationMiddleware; endpoint authorization. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 158. ID-AUTHZ-0158 — Toàn vẹn JWT Claims & chống giả mạo Header [JWT is signed by test key · vary only named claim/header] — claimVariant=chef-role; endpointContext=profile-get [ID-AUTHZ-0158]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 158 |
| 2 | **ID/Mã kiểm thử** | ID-AUTHZ-0158 |
| 3 | **Tên kiểm thử** | Toàn vẹn JWT Claims & chống giả mạo Header [JWT is signed by test key · vary only named claim/header] — claimVariant=chef-role; endpointContext=profile-get [ID-AUTHZ-0158] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'JWT claim and identity propagation' khi 'Claim integrity and forged header behavior' bằng dữ liệu 'claimVariant=chef-role; endpointContext=profile-get'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: JWT is signed by test key; vary only named claim/header |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: ; principal/claims from Preconditions; body only if named in TestData. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Claim integrity and forged header behavior: JWT is signed by test key · vary only named claim/header — claimVariant=chef-role; endpointContext=profile-get]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: JWT is signed by test key · vary only named claim/header] Fixture values: JWT is signed by test key; vary only named claim/header; case input: claimVariant=chef-role; endpointContext=profile-get; request/action: ; principal/claims from Preconditions; body only if named in TestData |
| 8 | **Kết quả mong đợi** | Xác nhận phản hồi HTTP và trạng thái giao dịch khớp chính xác hợp đồng nguồn. Đối chiếu status theo principal/role; route bị từ chối không được gọi service hoặc thay đổi DB. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: Only the signed subject profile is returned [Đối chiếu cho biến thể: Claim integrity and forged header behavior: JWT is signed by test key · vary only named claim/header — claimVariant=chef-role; endpointContext=profile-get] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: TokenService.GenerateJwtToken; IdentityPropagationMiddleware; endpoint authorization. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 159. ID-AUTHZ-0159 — Toàn vẹn JWT Claims & chống giả mạo Header [JWT is signed by test key · vary only named claim/header] — claimVariant=chef-role; endpointContext=admin-list [ID-AUTHZ-0159]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 159 |
| 2 | **ID/Mã kiểm thử** | ID-AUTHZ-0159 |
| 3 | **Tên kiểm thử** | Toàn vẹn JWT Claims & chống giả mạo Header [JWT is signed by test key · vary only named claim/header] — claimVariant=chef-role; endpointContext=admin-list [ID-AUTHZ-0159] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'JWT claim and identity propagation' khi 'Claim integrity and forged header behavior' bằng dữ liệu 'claimVariant=chef-role; endpointContext=admin-list'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: JWT is signed by test key; vary only named claim/header |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: ; principal/claims from Preconditions; body only if named in TestData. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Claim integrity and forged header behavior: JWT is signed by test key · vary only named claim/header — claimVariant=chef-role; endpointContext=admin-list]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: JWT is signed by test key · vary only named claim/header] Fixture values: JWT is signed by test key; vary only named claim/header; case input: claimVariant=chef-role; endpointContext=admin-list; request/action: ; principal/claims from Preconditions; body only if named in TestData |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 403. Đối chiếu status theo principal/role; route bị từ chối không được gọi service hoặc thay đổi DB. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: 403 unless signed token role is ADMIN; no list leakage [Đối chiếu cho biến thể: Claim integrity and forged header behavior: JWT is signed by test key · vary only named claim/header — claimVariant=chef-role; endpointContext=admin-list] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: TokenService.GenerateJwtToken; IdentityPropagationMiddleware; endpoint authorization. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 160. ID-AUTHZ-0160 — Toàn vẹn JWT Claims & chống giả mạo Header [JWT is signed by test key · vary only named claim/header] — claimVariant=chef-role; endpointContext=chef-revenue [ID-AUTHZ-0160]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 160 |
| 2 | **ID/Mã kiểm thử** | ID-AUTHZ-0160 |
| 3 | **Tên kiểm thử** | Toàn vẹn JWT Claims & chống giả mạo Header [JWT is signed by test key · vary only named claim/header] — claimVariant=chef-role; endpointContext=chef-revenue [ID-AUTHZ-0160] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'JWT claim and identity propagation' khi 'Claim integrity and forged header behavior' bằng dữ liệu 'claimVariant=chef-role; endpointContext=chef-revenue'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: JWT is signed by test key; vary only named claim/header |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: ; principal/claims from Preconditions; body only if named in TestData. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Claim integrity and forged header behavior: JWT is signed by test key · vary only named claim/header — claimVariant=chef-role; endpointContext=chef-revenue]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: JWT is signed by test key · vary only named claim/header] Fixture values: JWT is signed by test key; vary only named claim/header; case input: claimVariant=chef-role; endpointContext=chef-revenue; request/action: ; principal/claims from Preconditions; body only if named in TestData |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 200. Đối chiếu status theo principal/role; route bị từ chối không được gọi service hoặc thay đổi DB. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: 200; subject id must be valid [Đối chiếu cho biến thể: Claim integrity and forged header behavior: JWT is signed by test key · vary only named claim/header — claimVariant=chef-role; endpointContext=chef-revenue] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: TokenService.GenerateJwtToken; IdentityPropagationMiddleware; endpoint authorization. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 161. ID-AUTHZ-0161 — Toàn vẹn JWT Claims & chống giả mạo Header [JWT is signed by test key · vary only named claim/header] — claimVariant=admin-role; endpointContext=auth-me [ID-AUTHZ-0161]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 161 |
| 2 | **ID/Mã kiểm thử** | ID-AUTHZ-0161 |
| 3 | **Tên kiểm thử** | Toàn vẹn JWT Claims & chống giả mạo Header [JWT is signed by test key · vary only named claim/header] — claimVariant=admin-role; endpointContext=auth-me [ID-AUTHZ-0161] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'JWT claim and identity propagation' khi 'Claim integrity and forged header behavior' bằng dữ liệu 'claimVariant=admin-role; endpointContext=auth-me'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: JWT is signed by test key; vary only named claim/header |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: ; principal/claims from Preconditions; body only if named in TestData. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Claim integrity and forged header behavior: JWT is signed by test key · vary only named claim/header — claimVariant=admin-role; endpointContext=auth-me]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: JWT is signed by test key · vary only named claim/header] Fixture values: JWT is signed by test key; vary only named claim/header; case input: claimVariant=admin-role; endpointContext=auth-me; request/action: ; principal/claims from Preconditions; body only if named in TestData |
| 8 | **Kết quả mong đợi** | Xác nhận phản hồi HTTP và trạng thái giao dịch khớp chính xác hợp đồng nguồn. Đối chiếu status theo principal/role; route bị từ chối không được gọi service hoặc thay đổi DB. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: Response is scoped to signed NameIdentifier; unsigned headers do not change identity [Đối chiếu cho biến thể: Claim integrity and forged header behavior: JWT is signed by test key · vary only named claim/header — claimVariant=admin-role; endpointContext=auth-me] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: TokenService.GenerateJwtToken; IdentityPropagationMiddleware; endpoint authorization. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 162. ID-AUTHZ-0162 — Toàn vẹn JWT Claims & chống giả mạo Header [JWT is signed by test key · vary only named claim/header] — claimVariant=admin-role; endpointContext=profile-get [ID-AUTHZ-0162]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 162 |
| 2 | **ID/Mã kiểm thử** | ID-AUTHZ-0162 |
| 3 | **Tên kiểm thử** | Toàn vẹn JWT Claims & chống giả mạo Header [JWT is signed by test key · vary only named claim/header] — claimVariant=admin-role; endpointContext=profile-get [ID-AUTHZ-0162] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'JWT claim and identity propagation' khi 'Claim integrity and forged header behavior' bằng dữ liệu 'claimVariant=admin-role; endpointContext=profile-get'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: JWT is signed by test key; vary only named claim/header |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: ; principal/claims from Preconditions; body only if named in TestData. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Claim integrity and forged header behavior: JWT is signed by test key · vary only named claim/header — claimVariant=admin-role; endpointContext=profile-get]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: JWT is signed by test key · vary only named claim/header] Fixture values: JWT is signed by test key; vary only named claim/header; case input: claimVariant=admin-role; endpointContext=profile-get; request/action: ; principal/claims from Preconditions; body only if named in TestData |
| 8 | **Kết quả mong đợi** | Xác nhận phản hồi HTTP và trạng thái giao dịch khớp chính xác hợp đồng nguồn. Đối chiếu status theo principal/role; route bị từ chối không được gọi service hoặc thay đổi DB. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: Only the signed subject profile is returned [Đối chiếu cho biến thể: Claim integrity and forged header behavior: JWT is signed by test key · vary only named claim/header — claimVariant=admin-role; endpointContext=profile-get] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: TokenService.GenerateJwtToken; IdentityPropagationMiddleware; endpoint authorization. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 163. ID-AUTHZ-0163 — Toàn vẹn JWT Claims & chống giả mạo Header [JWT is signed by test key · vary only named claim/header] — claimVariant=admin-role; endpointContext=admin-list [ID-AUTHZ-0163]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 163 |
| 2 | **ID/Mã kiểm thử** | ID-AUTHZ-0163 |
| 3 | **Tên kiểm thử** | Toàn vẹn JWT Claims & chống giả mạo Header [JWT is signed by test key · vary only named claim/header] — claimVariant=admin-role; endpointContext=admin-list [ID-AUTHZ-0163] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'JWT claim and identity propagation' khi 'Claim integrity and forged header behavior' bằng dữ liệu 'claimVariant=admin-role; endpointContext=admin-list'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: JWT is signed by test key; vary only named claim/header |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: ; principal/claims from Preconditions; body only if named in TestData. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Claim integrity and forged header behavior: JWT is signed by test key · vary only named claim/header — claimVariant=admin-role; endpointContext=admin-list]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: JWT is signed by test key · vary only named claim/header] Fixture values: JWT is signed by test key; vary only named claim/header; case input: claimVariant=admin-role; endpointContext=admin-list; request/action: ; principal/claims from Preconditions; body only if named in TestData |
| 8 | **Kết quả mong đợi** | Xác nhận phản hồi HTTP và trạng thái giao dịch khớp chính xác hợp đồng nguồn. Đối chiếu status theo principal/role; route bị từ chối không được gọi service hoặc thay đổi DB. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: Role claim ADMIN currently authorizes; verify downgrade revocation policy [Đối chiếu cho biến thể: Claim integrity and forged header behavior: JWT is signed by test key · vary only named claim/header — claimVariant=admin-role; endpointContext=admin-list] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: TokenService.GenerateJwtToken; IdentityPropagationMiddleware; endpoint authorization. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 164. ID-AUTHZ-0164 — Toàn vẹn JWT Claims & chống giả mạo Header [JWT is signed by test key · vary only named claim/header] — claimVariant=admin-role; endpointContext=chef-revenue [ID-AUTHZ-0164]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 164 |
| 2 | **ID/Mã kiểm thử** | ID-AUTHZ-0164 |
| 3 | **Tên kiểm thử** | Toàn vẹn JWT Claims & chống giả mạo Header [JWT is signed by test key · vary only named claim/header] — claimVariant=admin-role; endpointContext=chef-revenue [ID-AUTHZ-0164] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'JWT claim and identity propagation' khi 'Claim integrity and forged header behavior' bằng dữ liệu 'claimVariant=admin-role; endpointContext=chef-revenue'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: JWT is signed by test key; vary only named claim/header |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: ; principal/claims from Preconditions; body only if named in TestData. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Claim integrity and forged header behavior: JWT is signed by test key · vary only named claim/header — claimVariant=admin-role; endpointContext=chef-revenue]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: JWT is signed by test key · vary only named claim/header] Fixture values: JWT is signed by test key; vary only named claim/header; case input: claimVariant=admin-role; endpointContext=chef-revenue; request/action: ; principal/claims from Preconditions; body only if named in TestData |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 200. Đối chiếu status theo principal/role; route bị từ chối không được gọi service hoặc thay đổi DB. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: 200; subject id must be valid [Đối chiếu cho biến thể: Claim integrity and forged header behavior: JWT is signed by test key · vary only named claim/header — claimVariant=admin-role; endpointContext=chef-revenue] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: TokenService.GenerateJwtToken; IdentityPropagationMiddleware; endpoint authorization. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 165. ID-AUTHZ-0165 — Toàn vẹn JWT Claims & chống giả mạo Header [JWT is signed by test key · vary only named claim/header] — claimVariant=forged-X-User-Role; endpointContext=auth-me [ID-AUTHZ-0165]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 165 |
| 2 | **ID/Mã kiểm thử** | ID-AUTHZ-0165 |
| 3 | **Tên kiểm thử** | Toàn vẹn JWT Claims & chống giả mạo Header [JWT is signed by test key · vary only named claim/header] — claimVariant=forged-X-User-Role; endpointContext=auth-me [ID-AUTHZ-0165] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'JWT claim and identity propagation' khi 'Claim integrity and forged header behavior' bằng dữ liệu 'claimVariant=forged-X-User-Role; endpointContext=auth-me'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: JWT is signed by test key; vary only named claim/header |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: ; principal/claims from Preconditions; body only if named in TestData. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Claim integrity and forged header behavior: JWT is signed by test key · vary only named claim/header — claimVariant=forged-X-User-Role; endpointContext=auth-me]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: JWT is signed by test key · vary only named claim/header] Fixture values: JWT is signed by test key; vary only named claim/header; case input: claimVariant=forged-X-User-Role; endpointContext=auth-me; request/action: ; principal/claims from Preconditions; body only if named in TestData |
| 8 | **Kết quả mong đợi** | Xác nhận phản hồi HTTP và trạng thái giao dịch khớp chính xác hợp đồng nguồn. Đối chiếu status theo principal/role; route bị từ chối không được gọi service hoặc thay đổi DB. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: Response is scoped to signed NameIdentifier; unsigned headers do not change identity [Đối chiếu cho biến thể: Claim integrity and forged header behavior: JWT is signed by test key · vary only named claim/header — claimVariant=forged-X-User-Role; endpointContext=auth-me] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: TokenService.GenerateJwtToken; IdentityPropagationMiddleware; endpoint authorization. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 166. ID-AUTHZ-0166 — Toàn vẹn JWT Claims & chống giả mạo Header [JWT is signed by test key · vary only named claim/header] — claimVariant=forged-X-User-Role; endpointContext=profile-get [ID-AUTHZ-0166]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 166 |
| 2 | **ID/Mã kiểm thử** | ID-AUTHZ-0166 |
| 3 | **Tên kiểm thử** | Toàn vẹn JWT Claims & chống giả mạo Header [JWT is signed by test key · vary only named claim/header] — claimVariant=forged-X-User-Role; endpointContext=profile-get [ID-AUTHZ-0166] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'JWT claim and identity propagation' khi 'Claim integrity and forged header behavior' bằng dữ liệu 'claimVariant=forged-X-User-Role; endpointContext=profile-get'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: JWT is signed by test key; vary only named claim/header |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: ; principal/claims from Preconditions; body only if named in TestData. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Claim integrity and forged header behavior: JWT is signed by test key · vary only named claim/header — claimVariant=forged-X-User-Role; endpointContext=profile-get]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: JWT is signed by test key · vary only named claim/header] Fixture values: JWT is signed by test key; vary only named claim/header; case input: claimVariant=forged-X-User-Role; endpointContext=profile-get; request/action: ; principal/claims from Preconditions; body only if named in TestData |
| 8 | **Kết quả mong đợi** | Xác nhận phản hồi HTTP và trạng thái giao dịch khớp chính xác hợp đồng nguồn. Đối chiếu status theo principal/role; route bị từ chối không được gọi service hoặc thay đổi DB. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: Only the signed subject profile is returned [Đối chiếu cho biến thể: Claim integrity and forged header behavior: JWT is signed by test key · vary only named claim/header — claimVariant=forged-X-User-Role; endpointContext=profile-get] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: TokenService.GenerateJwtToken; IdentityPropagationMiddleware; endpoint authorization. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 167. ID-AUTHZ-0167 — Toàn vẹn JWT Claims & chống giả mạo Header [JWT is signed by test key · vary only named claim/header] — claimVariant=forged-X-User-Role; endpointContext=admin-list [ID-AUTHZ-0167]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 167 |
| 2 | **ID/Mã kiểm thử** | ID-AUTHZ-0167 |
| 3 | **Tên kiểm thử** | Toàn vẹn JWT Claims & chống giả mạo Header [JWT is signed by test key · vary only named claim/header] — claimVariant=forged-X-User-Role; endpointContext=admin-list [ID-AUTHZ-0167] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'JWT claim and identity propagation' khi 'Claim integrity and forged header behavior' bằng dữ liệu 'claimVariant=forged-X-User-Role; endpointContext=admin-list'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: JWT is signed by test key; vary only named claim/header |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: ; principal/claims from Preconditions; body only if named in TestData. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Claim integrity and forged header behavior: JWT is signed by test key · vary only named claim/header — claimVariant=forged-X-User-Role; endpointContext=admin-list]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: JWT is signed by test key · vary only named claim/header] Fixture values: JWT is signed by test key; vary only named claim/header; case input: claimVariant=forged-X-User-Role; endpointContext=admin-list; request/action: ; principal/claims from Preconditions; body only if named in TestData |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 403. Đối chiếu status theo principal/role; route bị từ chối không được gọi service hoặc thay đổi DB. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: 403 for non-Admin JWT; header must not elevate [Đối chiếu cho biến thể: Claim integrity and forged header behavior: JWT is signed by test key · vary only named claim/header — claimVariant=forged-X-User-Role; endpointContext=admin-list] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: TokenService.GenerateJwtToken; IdentityPropagationMiddleware; endpoint authorization. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 168. ID-AUTHZ-0168 — Toàn vẹn JWT Claims & chống giả mạo Header [JWT is signed by test key · vary only named claim/header] — claimVariant=forged-X-User-Role; endpointContext=chef-revenue [ID-AUTHZ-0168]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 168 |
| 2 | **ID/Mã kiểm thử** | ID-AUTHZ-0168 |
| 3 | **Tên kiểm thử** | Toàn vẹn JWT Claims & chống giả mạo Header [JWT is signed by test key · vary only named claim/header] — claimVariant=forged-X-User-Role; endpointContext=chef-revenue [ID-AUTHZ-0168] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'JWT claim and identity propagation' khi 'Claim integrity and forged header behavior' bằng dữ liệu 'claimVariant=forged-X-User-Role; endpointContext=chef-revenue'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: JWT is signed by test key; vary only named claim/header |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: ; principal/claims from Preconditions; body only if named in TestData. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Claim integrity and forged header behavior: JWT is signed by test key · vary only named claim/header — claimVariant=forged-X-User-Role; endpointContext=chef-revenue]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: JWT is signed by test key · vary only named claim/header] Fixture values: JWT is signed by test key; vary only named claim/header; case input: claimVariant=forged-X-User-Role; endpointContext=chef-revenue; request/action: ; principal/claims from Preconditions; body only if named in TestData |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 403. Đối chiếu status theo principal/role; route bị từ chối không được gọi service hoặc thay đổi DB. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: 403 for non-CHEF/ADMIN signed role [Đối chiếu cho biến thể: Claim integrity and forged header behavior: JWT is signed by test key · vary only named claim/header — claimVariant=forged-X-User-Role; endpointContext=chef-revenue] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: TokenService.GenerateJwtToken; IdentityPropagationMiddleware; endpoint authorization. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 169. ID-AUTHZ-0169 — Toàn vẹn JWT Claims & chống giả mạo Header [JWT is signed by test key · vary only named claim/header] — claimVariant=forged-X-User-Id; endpointContext=auth-me [ID-AUTHZ-0169]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 169 |
| 2 | **ID/Mã kiểm thử** | ID-AUTHZ-0169 |
| 3 | **Tên kiểm thử** | Toàn vẹn JWT Claims & chống giả mạo Header [JWT is signed by test key · vary only named claim/header] — claimVariant=forged-X-User-Id; endpointContext=auth-me [ID-AUTHZ-0169] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'JWT claim and identity propagation' khi 'Claim integrity and forged header behavior' bằng dữ liệu 'claimVariant=forged-X-User-Id; endpointContext=auth-me'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: JWT is signed by test key; vary only named claim/header |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: ; principal/claims from Preconditions; body only if named in TestData. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Claim integrity and forged header behavior: JWT is signed by test key · vary only named claim/header — claimVariant=forged-X-User-Id; endpointContext=auth-me]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: JWT is signed by test key · vary only named claim/header] Fixture values: JWT is signed by test key; vary only named claim/header; case input: claimVariant=forged-X-User-Id; endpointContext=auth-me; request/action: ; principal/claims from Preconditions; body only if named in TestData |
| 8 | **Kết quả mong đợi** | Xác nhận phản hồi HTTP và trạng thái giao dịch khớp chính xác hợp đồng nguồn. Đối chiếu status theo principal/role; route bị từ chối không được gọi service hoặc thay đổi DB. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: Response is scoped to signed NameIdentifier; unsigned headers do not change identity [Đối chiếu cho biến thể: Claim integrity and forged header behavior: JWT is signed by test key · vary only named claim/header — claimVariant=forged-X-User-Id; endpointContext=auth-me] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: TokenService.GenerateJwtToken; IdentityPropagationMiddleware; endpoint authorization. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 170. ID-AUTHZ-0170 — Toàn vẹn JWT Claims & chống giả mạo Header [JWT is signed by test key · vary only named claim/header] — claimVariant=forged-X-User-Id; endpointContext=profile-get [ID-AUTHZ-0170]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 170 |
| 2 | **ID/Mã kiểm thử** | ID-AUTHZ-0170 |
| 3 | **Tên kiểm thử** | Toàn vẹn JWT Claims & chống giả mạo Header [JWT is signed by test key · vary only named claim/header] — claimVariant=forged-X-User-Id; endpointContext=profile-get [ID-AUTHZ-0170] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'JWT claim and identity propagation' khi 'Claim integrity and forged header behavior' bằng dữ liệu 'claimVariant=forged-X-User-Id; endpointContext=profile-get'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: JWT is signed by test key; vary only named claim/header |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: ; principal/claims from Preconditions; body only if named in TestData. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Claim integrity and forged header behavior: JWT is signed by test key · vary only named claim/header — claimVariant=forged-X-User-Id; endpointContext=profile-get]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: JWT is signed by test key · vary only named claim/header] Fixture values: JWT is signed by test key; vary only named claim/header; case input: claimVariant=forged-X-User-Id; endpointContext=profile-get; request/action: ; principal/claims from Preconditions; body only if named in TestData |
| 8 | **Kết quả mong đợi** | Xác nhận phản hồi HTTP và trạng thái giao dịch khớp chính xác hợp đồng nguồn. Đối chiếu status theo principal/role; route bị từ chối không được gọi service hoặc thay đổi DB. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: Only the signed subject profile is returned [Đối chiếu cho biến thể: Claim integrity and forged header behavior: JWT is signed by test key · vary only named claim/header — claimVariant=forged-X-User-Id; endpointContext=profile-get] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: TokenService.GenerateJwtToken; IdentityPropagationMiddleware; endpoint authorization. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 171. ID-AUTHZ-0171 — Toàn vẹn JWT Claims & chống giả mạo Header [JWT is signed by test key · vary only named claim/header] — claimVariant=forged-X-User-Id; endpointContext=admin-list [ID-AUTHZ-0171]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 171 |
| 2 | **ID/Mã kiểm thử** | ID-AUTHZ-0171 |
| 3 | **Tên kiểm thử** | Toàn vẹn JWT Claims & chống giả mạo Header [JWT is signed by test key · vary only named claim/header] — claimVariant=forged-X-User-Id; endpointContext=admin-list [ID-AUTHZ-0171] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'JWT claim and identity propagation' khi 'Claim integrity and forged header behavior' bằng dữ liệu 'claimVariant=forged-X-User-Id; endpointContext=admin-list'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: JWT is signed by test key; vary only named claim/header |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: ; principal/claims from Preconditions; body only if named in TestData. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Claim integrity and forged header behavior: JWT is signed by test key · vary only named claim/header — claimVariant=forged-X-User-Id; endpointContext=admin-list]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: JWT is signed by test key · vary only named claim/header] Fixture values: JWT is signed by test key; vary only named claim/header; case input: claimVariant=forged-X-User-Id; endpointContext=admin-list; request/action: ; principal/claims from Preconditions; body only if named in TestData |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 403. Đối chiếu status theo principal/role; route bị từ chối không được gọi service hoặc thay đổi DB. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: 403 unless signed token role is ADMIN; no list leakage [Đối chiếu cho biến thể: Claim integrity and forged header behavior: JWT is signed by test key · vary only named claim/header — claimVariant=forged-X-User-Id; endpointContext=admin-list] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: TokenService.GenerateJwtToken; IdentityPropagationMiddleware; endpoint authorization. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 172. ID-AUTHZ-0172 — Toàn vẹn JWT Claims & chống giả mạo Header [JWT is signed by test key · vary only named claim/header] — claimVariant=forged-X-User-Id; endpointContext=chef-revenue [ID-AUTHZ-0172]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 172 |
| 2 | **ID/Mã kiểm thử** | ID-AUTHZ-0172 |
| 3 | **Tên kiểm thử** | Toàn vẹn JWT Claims & chống giả mạo Header [JWT is signed by test key · vary only named claim/header] — claimVariant=forged-X-User-Id; endpointContext=chef-revenue [ID-AUTHZ-0172] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'JWT claim and identity propagation' khi 'Claim integrity and forged header behavior' bằng dữ liệu 'claimVariant=forged-X-User-Id; endpointContext=chef-revenue'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: JWT is signed by test key; vary only named claim/header |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: ; principal/claims from Preconditions; body only if named in TestData. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Claim integrity and forged header behavior: JWT is signed by test key · vary only named claim/header — claimVariant=forged-X-User-Id; endpointContext=chef-revenue]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: JWT is signed by test key · vary only named claim/header] Fixture values: JWT is signed by test key; vary only named claim/header; case input: claimVariant=forged-X-User-Id; endpointContext=chef-revenue; request/action: ; principal/claims from Preconditions; body only if named in TestData |
| 8 | **Kết quả mong đợi** | Xác nhận đúng status 401 hoặc 403 theo trạng thái authentication/role của case; không ép thành một status duy nhất khi contract cho phép cả hai. Đối chiếu status theo principal/role; route bị từ chối không được gọi service hoặc thay đổi DB. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: 401/403; no revenue data leakage [Đối chiếu cho biến thể: Claim integrity and forged header behavior: JWT is signed by test key · vary only named claim/header — claimVariant=forged-X-User-Id; endpointContext=chef-revenue] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: TokenService.GenerateJwtToken; IdentityPropagationMiddleware; endpoint authorization. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 173. ID-AUTHZ-0173 — Toàn vẹn JWT Claims & chống giả mạo Header [JWT is signed by test key · vary only named claim/header] — claimVariant=stale-admin-after-downgrade; endpointContext=auth-me [ID-AUTHZ-0173]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 173 |
| 2 | **ID/Mã kiểm thử** | ID-AUTHZ-0173 |
| 3 | **Tên kiểm thử** | Toàn vẹn JWT Claims & chống giả mạo Header [JWT is signed by test key · vary only named claim/header] — claimVariant=stale-admin-after-downgrade; endpointContext=auth-me [ID-AUTHZ-0173] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'JWT claim and identity propagation' khi 'Claim integrity and forged header behavior' bằng dữ liệu 'claimVariant=stale-admin-after-downgrade; endpointContext=auth-me'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: JWT is signed by test key; vary only named claim/header |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: ; principal/claims from Preconditions; body only if named in TestData. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Claim integrity and forged header behavior: JWT is signed by test key · vary only named claim/header — claimVariant=stale-admin-after-downgrade; endpointContext=auth-me]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: JWT is signed by test key · vary only named claim/header] Fixture values: JWT is signed by test key; vary only named claim/header; case input: claimVariant=stale-admin-after-downgrade; endpointContext=auth-me; request/action: ; principal/claims from Preconditions; body only if named in TestData |
| 8 | **Kết quả mong đợi** | Xác nhận phản hồi HTTP và trạng thái giao dịch khớp chính xác hợp đồng nguồn. Đối chiếu status theo principal/role; route bị từ chối không được gọi service hoặc thay đổi DB. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: Response is scoped to signed NameIdentifier; unsigned headers do not change identity [Đối chiếu cho biến thể: Claim integrity and forged header behavior: JWT is signed by test key · vary only named claim/header — claimVariant=stale-admin-after-downgrade; endpointContext=auth-me] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: TokenService.GenerateJwtToken; IdentityPropagationMiddleware; endpoint authorization. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 174. ID-AUTHZ-0174 — Toàn vẹn JWT Claims & chống giả mạo Header [JWT is signed by test key · vary only named claim/header] — claimVariant=stale-admin-after-downgrade; endpointContext=profile-get [ID-AUTHZ-0174]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 174 |
| 2 | **ID/Mã kiểm thử** | ID-AUTHZ-0174 |
| 3 | **Tên kiểm thử** | Toàn vẹn JWT Claims & chống giả mạo Header [JWT is signed by test key · vary only named claim/header] — claimVariant=stale-admin-after-downgrade; endpointContext=profile-get [ID-AUTHZ-0174] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'JWT claim and identity propagation' khi 'Claim integrity and forged header behavior' bằng dữ liệu 'claimVariant=stale-admin-after-downgrade; endpointContext=profile-get'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: JWT is signed by test key; vary only named claim/header |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: ; principal/claims from Preconditions; body only if named in TestData. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Claim integrity and forged header behavior: JWT is signed by test key · vary only named claim/header — claimVariant=stale-admin-after-downgrade; endpointContext=profile-get]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: JWT is signed by test key · vary only named claim/header] Fixture values: JWT is signed by test key; vary only named claim/header; case input: claimVariant=stale-admin-after-downgrade; endpointContext=profile-get; request/action: ; principal/claims from Preconditions; body only if named in TestData |
| 8 | **Kết quả mong đợi** | Xác nhận phản hồi HTTP và trạng thái giao dịch khớp chính xác hợp đồng nguồn. Đối chiếu status theo principal/role; route bị từ chối không được gọi service hoặc thay đổi DB. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: Only the signed subject profile is returned [Đối chiếu cho biến thể: Claim integrity and forged header behavior: JWT is signed by test key · vary only named claim/header — claimVariant=stale-admin-after-downgrade; endpointContext=profile-get] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: TokenService.GenerateJwtToken; IdentityPropagationMiddleware; endpoint authorization. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 175. ID-AUTHZ-0175 — Toàn vẹn JWT Claims & chống giả mạo Header [JWT is signed by test key · vary only named claim/header] — claimVariant=stale-admin-after-downgrade; endpointContext=admin-list [ID-AUTHZ-0175]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 175 |
| 2 | **ID/Mã kiểm thử** | ID-AUTHZ-0175 |
| 3 | **Tên kiểm thử** | Toàn vẹn JWT Claims & chống giả mạo Header [JWT is signed by test key · vary only named claim/header] — claimVariant=stale-admin-after-downgrade; endpointContext=admin-list [ID-AUTHZ-0175] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'JWT claim and identity propagation' khi 'Claim integrity and forged header behavior' bằng dữ liệu 'claimVariant=stale-admin-after-downgrade; endpointContext=admin-list'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: JWT is signed by test key; vary only named claim/header |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: ; principal/claims from Preconditions; body only if named in TestData. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Claim integrity and forged header behavior: JWT is signed by test key · vary only named claim/header — claimVariant=stale-admin-after-downgrade; endpointContext=admin-list]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: JWT is signed by test key · vary only named claim/header] Fixture values: JWT is signed by test key; vary only named claim/header; case input: claimVariant=stale-admin-after-downgrade; endpointContext=admin-list; request/action: ; principal/claims from Preconditions; body only if named in TestData |
| 8 | **Kết quả mong đợi** | Xác nhận phản hồi HTTP và trạng thái giao dịch khớp chính xác hợp đồng nguồn. Đối chiếu status theo principal/role; route bị từ chối không được gọi service hoặc thay đổi DB. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: Role claim ADMIN currently authorizes; verify downgrade revocation policy [Đối chiếu cho biến thể: Claim integrity and forged header behavior: JWT is signed by test key · vary only named claim/header — claimVariant=stale-admin-after-downgrade; endpointContext=admin-list] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: TokenService.GenerateJwtToken; IdentityPropagationMiddleware; endpoint authorization. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 176. ID-AUTHZ-0176 — Toàn vẹn JWT Claims & chống giả mạo Header [JWT is signed by test key · vary only named claim/header] — claimVariant=stale-admin-after-downgrade; endpointContext=chef-revenue [ID-AUTHZ-0176]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 176 |
| 2 | **ID/Mã kiểm thử** | ID-AUTHZ-0176 |
| 3 | **Tên kiểm thử** | Toàn vẹn JWT Claims & chống giả mạo Header [JWT is signed by test key · vary only named claim/header] — claimVariant=stale-admin-after-downgrade; endpointContext=chef-revenue [ID-AUTHZ-0176] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'JWT claim and identity propagation' khi 'Claim integrity and forged header behavior' bằng dữ liệu 'claimVariant=stale-admin-after-downgrade; endpointContext=chef-revenue'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: JWT is signed by test key; vary only named claim/header |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: ; principal/claims from Preconditions; body only if named in TestData. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Claim integrity and forged header behavior: JWT is signed by test key · vary only named claim/header — claimVariant=stale-admin-after-downgrade; endpointContext=chef-revenue]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: JWT is signed by test key · vary only named claim/header] Fixture values: JWT is signed by test key; vary only named claim/header; case input: claimVariant=stale-admin-after-downgrade; endpointContext=chef-revenue; request/action: ; principal/claims from Preconditions; body only if named in TestData |
| 8 | **Kết quả mong đợi** | Xác nhận đúng status 401 hoặc 403 theo trạng thái authentication/role của case; không ép thành một status duy nhất khi contract cho phép cả hai. Đối chiếu status theo principal/role; route bị từ chối không được gọi service hoặc thay đổi DB. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: 401/403; no revenue data leakage [Đối chiếu cho biến thể: Claim integrity and forged header behavior: JWT is signed by test key · vary only named claim/header — claimVariant=stale-admin-after-downgrade; endpointContext=chef-revenue] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: TokenService.GenerateJwtToken; IdentityPropagationMiddleware; endpoint authorization. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 177. ID-AUTHZ-0177 — Toàn vẹn JWT Claims & chống giả mạo Header [JWT is signed by test key · vary only named claim/header] — claimVariant=email-claim-mismatch; endpointContext=auth-me [ID-AUTHZ-0177]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 177 |
| 2 | **ID/Mã kiểm thử** | ID-AUTHZ-0177 |
| 3 | **Tên kiểm thử** | Toàn vẹn JWT Claims & chống giả mạo Header [JWT is signed by test key · vary only named claim/header] — claimVariant=email-claim-mismatch; endpointContext=auth-me [ID-AUTHZ-0177] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'JWT claim and identity propagation' khi 'Claim integrity and forged header behavior' bằng dữ liệu 'claimVariant=email-claim-mismatch; endpointContext=auth-me'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: JWT is signed by test key; vary only named claim/header |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: ; principal/claims from Preconditions; body only if named in TestData. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Claim integrity and forged header behavior: JWT is signed by test key · vary only named claim/header — claimVariant=email-claim-mismatch; endpointContext=auth-me]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: JWT is signed by test key · vary only named claim/header] Fixture values: JWT is signed by test key; vary only named claim/header; case input: claimVariant=email-claim-mismatch; endpointContext=auth-me; request/action: ; principal/claims from Preconditions; body only if named in TestData |
| 8 | **Kết quả mong đợi** | Xác nhận phản hồi HTTP và trạng thái giao dịch khớp chính xác hợp đồng nguồn. Đối chiếu status theo principal/role; route bị từ chối không được gọi service hoặc thay đổi DB. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: Response is scoped to signed NameIdentifier; unsigned headers do not change identity [Đối chiếu cho biến thể: Claim integrity and forged header behavior: JWT is signed by test key · vary only named claim/header — claimVariant=email-claim-mismatch; endpointContext=auth-me] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: TokenService.GenerateJwtToken; IdentityPropagationMiddleware; endpoint authorization. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 178. ID-AUTHZ-0178 — Toàn vẹn JWT Claims & chống giả mạo Header [JWT is signed by test key · vary only named claim/header] — claimVariant=email-claim-mismatch; endpointContext=profile-get [ID-AUTHZ-0178]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 178 |
| 2 | **ID/Mã kiểm thử** | ID-AUTHZ-0178 |
| 3 | **Tên kiểm thử** | Toàn vẹn JWT Claims & chống giả mạo Header [JWT is signed by test key · vary only named claim/header] — claimVariant=email-claim-mismatch; endpointContext=profile-get [ID-AUTHZ-0178] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'JWT claim and identity propagation' khi 'Claim integrity and forged header behavior' bằng dữ liệu 'claimVariant=email-claim-mismatch; endpointContext=profile-get'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: JWT is signed by test key; vary only named claim/header |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: ; principal/claims from Preconditions; body only if named in TestData. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Claim integrity and forged header behavior: JWT is signed by test key · vary only named claim/header — claimVariant=email-claim-mismatch; endpointContext=profile-get]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: JWT is signed by test key · vary only named claim/header] Fixture values: JWT is signed by test key; vary only named claim/header; case input: claimVariant=email-claim-mismatch; endpointContext=profile-get; request/action: ; principal/claims from Preconditions; body only if named in TestData |
| 8 | **Kết quả mong đợi** | Xác nhận phản hồi HTTP và trạng thái giao dịch khớp chính xác hợp đồng nguồn. Đối chiếu status theo principal/role; route bị từ chối không được gọi service hoặc thay đổi DB. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: Only the signed subject profile is returned [Đối chiếu cho biến thể: Claim integrity and forged header behavior: JWT is signed by test key · vary only named claim/header — claimVariant=email-claim-mismatch; endpointContext=profile-get] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: TokenService.GenerateJwtToken; IdentityPropagationMiddleware; endpoint authorization. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 179. ID-AUTHZ-0179 — Toàn vẹn JWT Claims & chống giả mạo Header [JWT is signed by test key · vary only named claim/header] — claimVariant=email-claim-mismatch; endpointContext=admin-list [ID-AUTHZ-0179]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 179 |
| 2 | **ID/Mã kiểm thử** | ID-AUTHZ-0179 |
| 3 | **Tên kiểm thử** | Toàn vẹn JWT Claims & chống giả mạo Header [JWT is signed by test key · vary only named claim/header] — claimVariant=email-claim-mismatch; endpointContext=admin-list [ID-AUTHZ-0179] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'JWT claim and identity propagation' khi 'Claim integrity and forged header behavior' bằng dữ liệu 'claimVariant=email-claim-mismatch; endpointContext=admin-list'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: JWT is signed by test key; vary only named claim/header |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: ; principal/claims from Preconditions; body only if named in TestData. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Claim integrity and forged header behavior: JWT is signed by test key · vary only named claim/header — claimVariant=email-claim-mismatch; endpointContext=admin-list]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: JWT is signed by test key · vary only named claim/header] Fixture values: JWT is signed by test key; vary only named claim/header; case input: claimVariant=email-claim-mismatch; endpointContext=admin-list; request/action: ; principal/claims from Preconditions; body only if named in TestData |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 403. Đối chiếu status theo principal/role; route bị từ chối không được gọi service hoặc thay đổi DB. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: 403 unless signed token role is ADMIN; no list leakage [Đối chiếu cho biến thể: Claim integrity and forged header behavior: JWT is signed by test key · vary only named claim/header — claimVariant=email-claim-mismatch; endpointContext=admin-list] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: TokenService.GenerateJwtToken; IdentityPropagationMiddleware; endpoint authorization. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 180. ID-AUTHZ-0180 — Toàn vẹn JWT Claims & chống giả mạo Header [JWT is signed by test key · vary only named claim/header] — claimVariant=email-claim-mismatch; endpointContext=chef-revenue [ID-AUTHZ-0180]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 180 |
| 2 | **ID/Mã kiểm thử** | ID-AUTHZ-0180 |
| 3 | **Tên kiểm thử** | Toàn vẹn JWT Claims & chống giả mạo Header [JWT is signed by test key · vary only named claim/header] — claimVariant=email-claim-mismatch; endpointContext=chef-revenue [ID-AUTHZ-0180] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'JWT claim and identity propagation' khi 'Claim integrity and forged header behavior' bằng dữ liệu 'claimVariant=email-claim-mismatch; endpointContext=chef-revenue'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: JWT is signed by test key; vary only named claim/header |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: ; principal/claims from Preconditions; body only if named in TestData. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Claim integrity and forged header behavior: JWT is signed by test key · vary only named claim/header — claimVariant=email-claim-mismatch; endpointContext=chef-revenue]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: JWT is signed by test key · vary only named claim/header] Fixture values: JWT is signed by test key; vary only named claim/header; case input: claimVariant=email-claim-mismatch; endpointContext=chef-revenue; request/action: ; principal/claims from Preconditions; body only if named in TestData |
| 8 | **Kết quả mong đợi** | Xác nhận đúng status 401 hoặc 403 theo trạng thái authentication/role của case; không ép thành một status duy nhất khi contract cho phép cả hai. Đối chiếu status theo principal/role; route bị từ chối không được gọi service hoặc thay đổi DB. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: 401/403; no revenue data leakage [Đối chiếu cho biến thể: Claim integrity and forged header behavior: JWT is signed by test key · vary only named claim/header — claimVariant=email-claim-mismatch; endpointContext=chef-revenue] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: TokenService.GenerateJwtToken; IdentityPropagationMiddleware; endpoint authorization. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |
