# ID-PROF — Hồ sơ người dùng

- **Service / Thư mục:** `01-identity` — Identity - Auth - Users (backend)
- **Mã nguồn đối chiếu:** `backend/`
- **Tổng số test case:** **100** (`Critical`: 0 · `Major`: 100 · `Minor`: 0)
- **Trạng thái thực thi:** Tất cả `Untested` — giữ trống `Kết quả thực tế`, `Người thực hiện`, `Ngày thực hiện` cho đến khi QA thực thi trên bản build mục tiêu.

## Danh sách nhanh

| STT | ID/Mã kiểm thử | Tên kiểm thử | Mức độ ưu tiên | Đánh giá |
|---:|---|---|---|---|
| 1 | `ID-PROF-0001` | Đọc & cập nhật hồ sơ cá nhân (`/api/users/profile`) (valid-update) [Actor=MEMBER_ACTIVE] — FullName=New QA Name; Phone=+1-555-0100 [ID-PROF-0001] | Major | Untested |
| 2 | `ID-PROF-0002` | Đọc & cập nhật hồ sơ cá nhân (`/api/users/profile`) (trim-name) [Actor=MEMBER_ACTIVE] — FullName has outer spaces [ID-PROF-0002] | Major | Untested |
| 3 | `ID-PROF-0003` | Đọc & cập nhật hồ sơ cá nhân (`/api/users/profile`) (missing-name) [Actor=MEMBER_ACTIVE] — omit FullName [ID-PROF-0003] | Major | Untested |
| 4 | `ID-PROF-0004` | Đọc & cập nhật hồ sơ cá nhân (`/api/users/profile`) (null-name) [Actor=MEMBER_ACTIVE] — FullName=null [ID-PROF-0004] | Major | Untested |
| 5 | `ID-PROF-0005` | Đọc & cập nhật hồ sơ cá nhân (`/api/users/profile`) (empty-name) [Actor=MEMBER_ACTIVE] — FullName empty [ID-PROF-0005] | Major | Untested |
| 6 | `ID-PROF-0006` | Đọc & cập nhật hồ sơ cá nhân (`/api/users/profile`) (whitespace-name) [Actor=MEMBER_ACTIVE] — FullName spaces [ID-PROF-0006] | Major | Untested |
| 7 | `ID-PROF-0007` | Đọc & cập nhật hồ sơ cá nhân (`/api/users/profile`) (name-1-char) [Actor=MEMBER_ACTIVE] — FullName 1 char [ID-PROF-0007] | Major | Untested |
| 8 | `ID-PROF-0008` | Đọc & cập nhật hồ sơ cá nhân (`/api/users/profile`) (name-100-char) [Actor=MEMBER_ACTIVE] — FullName 100 chars [ID-PROF-0008] | Major | Untested |
| 9 | `ID-PROF-0009` | Đọc & cập nhật hồ sơ cá nhân (`/api/users/profile`) (name-101-char) [Actor=MEMBER_ACTIVE] — FullName 101 chars [ID-PROF-0009] | Major | Untested |
| 10 | `ID-PROF-0010` | Đọc & cập nhật hồ sơ cá nhân (`/api/users/profile`) (unicode-name) [Actor=MEMBER_ACTIVE] — FullName Unicode [ID-PROF-0010] | Major | Untested |
| 11 | `ID-PROF-0011` | Đọc & cập nhật hồ sơ cá nhân (`/api/users/profile`) (phone-null) [Actor=MEMBER_ACTIVE] — Phone=null [ID-PROF-0011] | Major | Untested |
| 12 | `ID-PROF-0012` | Đọc & cập nhật hồ sơ cá nhân (`/api/users/profile`) (phone-empty) [Actor=MEMBER_ACTIVE] — Phone empty [ID-PROF-0012] | Major | Untested |
| 13 | `ID-PROF-0013` | Đọc & cập nhật hồ sơ cá nhân (`/api/users/profile`) (phone-valid) [Actor=MEMBER_ACTIVE] — Phone=+1-555-0100 [ID-PROF-0013] | Major | Untested |
| 14 | `ID-PROF-0014` | Đọc & cập nhật hồ sơ cá nhân (`/api/users/profile`) (phone-trim) [Actor=MEMBER_ACTIVE] — Phone outer spaces [ID-PROF-0014] | Major | Untested |
| 15 | `ID-PROF-0015` | Đọc & cập nhật hồ sơ cá nhân (`/api/users/profile`) (phone-malformed) [Actor=MEMBER_ACTIVE] — Phone=letters [ID-PROF-0015] | Major | Untested |
| 16 | `ID-PROF-0016` | Đọc & cập nhật hồ sơ cá nhân (`/api/users/profile`) (phone-20-char) [Actor=MEMBER_ACTIVE] — Phone length 20 [ID-PROF-0016] | Major | Untested |
| 17 | `ID-PROF-0017` | Đọc & cập nhật hồ sơ cá nhân (`/api/users/profile`) (phone-21-char) [Actor=MEMBER_ACTIVE] — Phone length 21 [ID-PROF-0017] | Major | Untested |
| 18 | `ID-PROF-0018` | Đọc & cập nhật hồ sơ cá nhân (`/api/users/profile`) (email-overpost) [Actor=MEMBER_ACTIVE] — extra email field [ID-PROF-0018] | Major | Untested |
| 19 | `ID-PROF-0019` | Đọc & cập nhật hồ sơ cá nhân (`/api/users/profile`) (role-overpost) [Actor=MEMBER_ACTIVE] — extra role=ADMIN [ID-PROF-0019] | Major | Untested |
| 20 | `ID-PROF-0020` | Đọc & cập nhật hồ sơ cá nhân (`/api/users/profile`) (user-subscription-overpost) [Actor=MEMBER_ACTIVE] — extra userId/SubscriptionEnd [ID-PROF-0020] | Major | Untested |
| 21 | `ID-PROF-0021` | Đọc & cập nhật hồ sơ cá nhân (`/api/users/profile`) (valid-update) [Actor=MEMBER_EXPIRED] — FullName=New QA Name; Phone=+1-555-0100 [ID-PROF-0021] | Major | Untested |
| 22 | `ID-PROF-0022` | Đọc & cập nhật hồ sơ cá nhân (`/api/users/profile`) (trim-name) [Actor=MEMBER_EXPIRED] — FullName has outer spaces [ID-PROF-0022] | Major | Untested |
| 23 | `ID-PROF-0023` | Đọc & cập nhật hồ sơ cá nhân (`/api/users/profile`) (missing-name) [Actor=MEMBER_EXPIRED] — omit FullName [ID-PROF-0023] | Major | Untested |
| 24 | `ID-PROF-0024` | Đọc & cập nhật hồ sơ cá nhân (`/api/users/profile`) (null-name) [Actor=MEMBER_EXPIRED] — FullName=null [ID-PROF-0024] | Major | Untested |
| 25 | `ID-PROF-0025` | Đọc & cập nhật hồ sơ cá nhân (`/api/users/profile`) (empty-name) [Actor=MEMBER_EXPIRED] — FullName empty [ID-PROF-0025] | Major | Untested |
| 26 | `ID-PROF-0026` | Đọc & cập nhật hồ sơ cá nhân (`/api/users/profile`) (whitespace-name) [Actor=MEMBER_EXPIRED] — FullName spaces [ID-PROF-0026] | Major | Untested |
| 27 | `ID-PROF-0027` | Đọc & cập nhật hồ sơ cá nhân (`/api/users/profile`) (name-1-char) [Actor=MEMBER_EXPIRED] — FullName 1 char [ID-PROF-0027] | Major | Untested |
| 28 | `ID-PROF-0028` | Đọc & cập nhật hồ sơ cá nhân (`/api/users/profile`) (name-100-char) [Actor=MEMBER_EXPIRED] — FullName 100 chars [ID-PROF-0028] | Major | Untested |
| 29 | `ID-PROF-0029` | Đọc & cập nhật hồ sơ cá nhân (`/api/users/profile`) (name-101-char) [Actor=MEMBER_EXPIRED] — FullName 101 chars [ID-PROF-0029] | Major | Untested |
| 30 | `ID-PROF-0030` | Đọc & cập nhật hồ sơ cá nhân (`/api/users/profile`) (unicode-name) [Actor=MEMBER_EXPIRED] — FullName Unicode [ID-PROF-0030] | Major | Untested |
| 31 | `ID-PROF-0031` | Đọc & cập nhật hồ sơ cá nhân (`/api/users/profile`) (phone-null) [Actor=MEMBER_EXPIRED] — Phone=null [ID-PROF-0031] | Major | Untested |
| 32 | `ID-PROF-0032` | Đọc & cập nhật hồ sơ cá nhân (`/api/users/profile`) (phone-empty) [Actor=MEMBER_EXPIRED] — Phone empty [ID-PROF-0032] | Major | Untested |
| 33 | `ID-PROF-0033` | Đọc & cập nhật hồ sơ cá nhân (`/api/users/profile`) (phone-valid) [Actor=MEMBER_EXPIRED] — Phone=+1-555-0100 [ID-PROF-0033] | Major | Untested |
| 34 | `ID-PROF-0034` | Đọc & cập nhật hồ sơ cá nhân (`/api/users/profile`) (phone-trim) [Actor=MEMBER_EXPIRED] — Phone outer spaces [ID-PROF-0034] | Major | Untested |
| 35 | `ID-PROF-0035` | Đọc & cập nhật hồ sơ cá nhân (`/api/users/profile`) (phone-malformed) [Actor=MEMBER_EXPIRED] — Phone=letters [ID-PROF-0035] | Major | Untested |
| 36 | `ID-PROF-0036` | Đọc & cập nhật hồ sơ cá nhân (`/api/users/profile`) (phone-20-char) [Actor=MEMBER_EXPIRED] — Phone length 20 [ID-PROF-0036] | Major | Untested |
| 37 | `ID-PROF-0037` | Đọc & cập nhật hồ sơ cá nhân (`/api/users/profile`) (phone-21-char) [Actor=MEMBER_EXPIRED] — Phone length 21 [ID-PROF-0037] | Major | Untested |
| 38 | `ID-PROF-0038` | Đọc & cập nhật hồ sơ cá nhân (`/api/users/profile`) (email-overpost) [Actor=MEMBER_EXPIRED] — extra email field [ID-PROF-0038] | Major | Untested |
| 39 | `ID-PROF-0039` | Đọc & cập nhật hồ sơ cá nhân (`/api/users/profile`) (role-overpost) [Actor=MEMBER_EXPIRED] — extra role=ADMIN [ID-PROF-0039] | Major | Untested |
| 40 | `ID-PROF-0040` | Đọc & cập nhật hồ sơ cá nhân (`/api/users/profile`) (user-subscription-overpost) [Actor=MEMBER_EXPIRED] — extra userId/SubscriptionEnd [ID-PROF-0040] | Major | Untested |
| 41 | `ID-PROF-0041` | Đọc & cập nhật hồ sơ cá nhân (`/api/users/profile`) (valid-update) [Actor=CHEF] — FullName=New QA Name; Phone=+1-555-0100 [ID-PROF-0041] | Major | Untested |
| 42 | `ID-PROF-0042` | Đọc & cập nhật hồ sơ cá nhân (`/api/users/profile`) (trim-name) [Actor=CHEF] — FullName has outer spaces [ID-PROF-0042] | Major | Untested |
| 43 | `ID-PROF-0043` | Đọc & cập nhật hồ sơ cá nhân (`/api/users/profile`) (missing-name) [Actor=CHEF] — omit FullName [ID-PROF-0043] | Major | Untested |
| 44 | `ID-PROF-0044` | Đọc & cập nhật hồ sơ cá nhân (`/api/users/profile`) (null-name) [Actor=CHEF] — FullName=null [ID-PROF-0044] | Major | Untested |
| 45 | `ID-PROF-0045` | Đọc & cập nhật hồ sơ cá nhân (`/api/users/profile`) (empty-name) [Actor=CHEF] — FullName empty [ID-PROF-0045] | Major | Untested |
| 46 | `ID-PROF-0046` | Đọc & cập nhật hồ sơ cá nhân (`/api/users/profile`) (whitespace-name) [Actor=CHEF] — FullName spaces [ID-PROF-0046] | Major | Untested |
| 47 | `ID-PROF-0047` | Đọc & cập nhật hồ sơ cá nhân (`/api/users/profile`) (name-1-char) [Actor=CHEF] — FullName 1 char [ID-PROF-0047] | Major | Untested |
| 48 | `ID-PROF-0048` | Đọc & cập nhật hồ sơ cá nhân (`/api/users/profile`) (name-100-char) [Actor=CHEF] — FullName 100 chars [ID-PROF-0048] | Major | Untested |
| 49 | `ID-PROF-0049` | Đọc & cập nhật hồ sơ cá nhân (`/api/users/profile`) (name-101-char) [Actor=CHEF] — FullName 101 chars [ID-PROF-0049] | Major | Untested |
| 50 | `ID-PROF-0050` | Đọc & cập nhật hồ sơ cá nhân (`/api/users/profile`) (unicode-name) [Actor=CHEF] — FullName Unicode [ID-PROF-0050] | Major | Untested |
| 51 | `ID-PROF-0051` | Đọc & cập nhật hồ sơ cá nhân (`/api/users/profile`) (phone-null) [Actor=CHEF] — Phone=null [ID-PROF-0051] | Major | Untested |
| 52 | `ID-PROF-0052` | Đọc & cập nhật hồ sơ cá nhân (`/api/users/profile`) (phone-empty) [Actor=CHEF] — Phone empty [ID-PROF-0052] | Major | Untested |
| 53 | `ID-PROF-0053` | Đọc & cập nhật hồ sơ cá nhân (`/api/users/profile`) (phone-valid) [Actor=CHEF] — Phone=+1-555-0100 [ID-PROF-0053] | Major | Untested |
| 54 | `ID-PROF-0054` | Đọc & cập nhật hồ sơ cá nhân (`/api/users/profile`) (phone-trim) [Actor=CHEF] — Phone outer spaces [ID-PROF-0054] | Major | Untested |
| 55 | `ID-PROF-0055` | Đọc & cập nhật hồ sơ cá nhân (`/api/users/profile`) (phone-malformed) [Actor=CHEF] — Phone=letters [ID-PROF-0055] | Major | Untested |
| 56 | `ID-PROF-0056` | Đọc & cập nhật hồ sơ cá nhân (`/api/users/profile`) (phone-20-char) [Actor=CHEF] — Phone length 20 [ID-PROF-0056] | Major | Untested |
| 57 | `ID-PROF-0057` | Đọc & cập nhật hồ sơ cá nhân (`/api/users/profile`) (phone-21-char) [Actor=CHEF] — Phone length 21 [ID-PROF-0057] | Major | Untested |
| 58 | `ID-PROF-0058` | Đọc & cập nhật hồ sơ cá nhân (`/api/users/profile`) (email-overpost) [Actor=CHEF] — extra email field [ID-PROF-0058] | Major | Untested |
| 59 | `ID-PROF-0059` | Đọc & cập nhật hồ sơ cá nhân (`/api/users/profile`) (role-overpost) [Actor=CHEF] — extra role=ADMIN [ID-PROF-0059] | Major | Untested |
| 60 | `ID-PROF-0060` | Đọc & cập nhật hồ sơ cá nhân (`/api/users/profile`) (user-subscription-overpost) [Actor=CHEF] — extra userId/SubscriptionEnd [ID-PROF-0060] | Major | Untested |
| 61 | `ID-PROF-0061` | Đọc & cập nhật hồ sơ cá nhân (`/api/users/profile`) (valid-update) [Actor=ADMIN] — FullName=New QA Name; Phone=+1-555-0100 [ID-PROF-0061] | Major | Untested |
| 62 | `ID-PROF-0062` | Đọc & cập nhật hồ sơ cá nhân (`/api/users/profile`) (trim-name) [Actor=ADMIN] — FullName has outer spaces [ID-PROF-0062] | Major | Untested |
| 63 | `ID-PROF-0063` | Đọc & cập nhật hồ sơ cá nhân (`/api/users/profile`) (missing-name) [Actor=ADMIN] — omit FullName [ID-PROF-0063] | Major | Untested |
| 64 | `ID-PROF-0064` | Đọc & cập nhật hồ sơ cá nhân (`/api/users/profile`) (null-name) [Actor=ADMIN] — FullName=null [ID-PROF-0064] | Major | Untested |
| 65 | `ID-PROF-0065` | Đọc & cập nhật hồ sơ cá nhân (`/api/users/profile`) (empty-name) [Actor=ADMIN] — FullName empty [ID-PROF-0065] | Major | Untested |
| 66 | `ID-PROF-0066` | Đọc & cập nhật hồ sơ cá nhân (`/api/users/profile`) (whitespace-name) [Actor=ADMIN] — FullName spaces [ID-PROF-0066] | Major | Untested |
| 67 | `ID-PROF-0067` | Đọc & cập nhật hồ sơ cá nhân (`/api/users/profile`) (name-1-char) [Actor=ADMIN] — FullName 1 char [ID-PROF-0067] | Major | Untested |
| 68 | `ID-PROF-0068` | Đọc & cập nhật hồ sơ cá nhân (`/api/users/profile`) (name-100-char) [Actor=ADMIN] — FullName 100 chars [ID-PROF-0068] | Major | Untested |
| 69 | `ID-PROF-0069` | Đọc & cập nhật hồ sơ cá nhân (`/api/users/profile`) (name-101-char) [Actor=ADMIN] — FullName 101 chars [ID-PROF-0069] | Major | Untested |
| 70 | `ID-PROF-0070` | Đọc & cập nhật hồ sơ cá nhân (`/api/users/profile`) (unicode-name) [Actor=ADMIN] — FullName Unicode [ID-PROF-0070] | Major | Untested |
| 71 | `ID-PROF-0071` | Đọc & cập nhật hồ sơ cá nhân (`/api/users/profile`) (phone-null) [Actor=ADMIN] — Phone=null [ID-PROF-0071] | Major | Untested |
| 72 | `ID-PROF-0072` | Đọc & cập nhật hồ sơ cá nhân (`/api/users/profile`) (phone-empty) [Actor=ADMIN] — Phone empty [ID-PROF-0072] | Major | Untested |
| 73 | `ID-PROF-0073` | Đọc & cập nhật hồ sơ cá nhân (`/api/users/profile`) (phone-valid) [Actor=ADMIN] — Phone=+1-555-0100 [ID-PROF-0073] | Major | Untested |
| 74 | `ID-PROF-0074` | Đọc & cập nhật hồ sơ cá nhân (`/api/users/profile`) (phone-trim) [Actor=ADMIN] — Phone outer spaces [ID-PROF-0074] | Major | Untested |
| 75 | `ID-PROF-0075` | Đọc & cập nhật hồ sơ cá nhân (`/api/users/profile`) (phone-malformed) [Actor=ADMIN] — Phone=letters [ID-PROF-0075] | Major | Untested |
| 76 | `ID-PROF-0076` | Đọc & cập nhật hồ sơ cá nhân (`/api/users/profile`) (phone-20-char) [Actor=ADMIN] — Phone length 20 [ID-PROF-0076] | Major | Untested |
| 77 | `ID-PROF-0077` | Đọc & cập nhật hồ sơ cá nhân (`/api/users/profile`) (phone-21-char) [Actor=ADMIN] — Phone length 21 [ID-PROF-0077] | Major | Untested |
| 78 | `ID-PROF-0078` | Đọc & cập nhật hồ sơ cá nhân (`/api/users/profile`) (email-overpost) [Actor=ADMIN] — extra email field [ID-PROF-0078] | Major | Untested |
| 79 | `ID-PROF-0079` | Đọc & cập nhật hồ sơ cá nhân (`/api/users/profile`) (role-overpost) [Actor=ADMIN] — extra role=ADMIN [ID-PROF-0079] | Major | Untested |
| 80 | `ID-PROF-0080` | Đọc & cập nhật hồ sơ cá nhân (`/api/users/profile`) (user-subscription-overpost) [Actor=ADMIN] — extra userId/SubscriptionEnd [ID-PROF-0080] | Major | Untested |
| 81 | `ID-PROF-0081` | Đọc & cập nhật hồ sơ cá nhân (`/api/users/profile`) (valid-update) [Actor=MEMBER_OTHER] — FullName=New QA Name; Phone=+1-555-0100 [ID-PROF-0081] | Major | Untested |
| 82 | `ID-PROF-0082` | Đọc & cập nhật hồ sơ cá nhân (`/api/users/profile`) (trim-name) [Actor=MEMBER_OTHER] — FullName has outer spaces [ID-PROF-0082] | Major | Untested |
| 83 | `ID-PROF-0083` | Đọc & cập nhật hồ sơ cá nhân (`/api/users/profile`) (missing-name) [Actor=MEMBER_OTHER] — omit FullName [ID-PROF-0083] | Major | Untested |
| 84 | `ID-PROF-0084` | Đọc & cập nhật hồ sơ cá nhân (`/api/users/profile`) (null-name) [Actor=MEMBER_OTHER] — FullName=null [ID-PROF-0084] | Major | Untested |
| 85 | `ID-PROF-0085` | Đọc & cập nhật hồ sơ cá nhân (`/api/users/profile`) (empty-name) [Actor=MEMBER_OTHER] — FullName empty [ID-PROF-0085] | Major | Untested |
| 86 | `ID-PROF-0086` | Đọc & cập nhật hồ sơ cá nhân (`/api/users/profile`) (whitespace-name) [Actor=MEMBER_OTHER] — FullName spaces [ID-PROF-0086] | Major | Untested |
| 87 | `ID-PROF-0087` | Đọc & cập nhật hồ sơ cá nhân (`/api/users/profile`) (name-1-char) [Actor=MEMBER_OTHER] — FullName 1 char [ID-PROF-0087] | Major | Untested |
| 88 | `ID-PROF-0088` | Đọc & cập nhật hồ sơ cá nhân (`/api/users/profile`) (name-100-char) [Actor=MEMBER_OTHER] — FullName 100 chars [ID-PROF-0088] | Major | Untested |
| 89 | `ID-PROF-0089` | Đọc & cập nhật hồ sơ cá nhân (`/api/users/profile`) (name-101-char) [Actor=MEMBER_OTHER] — FullName 101 chars [ID-PROF-0089] | Major | Untested |
| 90 | `ID-PROF-0090` | Đọc & cập nhật hồ sơ cá nhân (`/api/users/profile`) (unicode-name) [Actor=MEMBER_OTHER] — FullName Unicode [ID-PROF-0090] | Major | Untested |
| 91 | `ID-PROF-0091` | Đọc & cập nhật hồ sơ cá nhân (`/api/users/profile`) (phone-null) [Actor=MEMBER_OTHER] — Phone=null [ID-PROF-0091] | Major | Untested |
| 92 | `ID-PROF-0092` | Đọc & cập nhật hồ sơ cá nhân (`/api/users/profile`) (phone-empty) [Actor=MEMBER_OTHER] — Phone empty [ID-PROF-0092] | Major | Untested |
| 93 | `ID-PROF-0093` | Đọc & cập nhật hồ sơ cá nhân (`/api/users/profile`) (phone-valid) [Actor=MEMBER_OTHER] — Phone=+1-555-0100 [ID-PROF-0093] | Major | Untested |
| 94 | `ID-PROF-0094` | Đọc & cập nhật hồ sơ cá nhân (`/api/users/profile`) (phone-trim) [Actor=MEMBER_OTHER] — Phone outer spaces [ID-PROF-0094] | Major | Untested |
| 95 | `ID-PROF-0095` | Đọc & cập nhật hồ sơ cá nhân (`/api/users/profile`) (phone-malformed) [Actor=MEMBER_OTHER] — Phone=letters [ID-PROF-0095] | Major | Untested |
| 96 | `ID-PROF-0096` | Đọc & cập nhật hồ sơ cá nhân (`/api/users/profile`) (phone-20-char) [Actor=MEMBER_OTHER] — Phone length 20 [ID-PROF-0096] | Major | Untested |
| 97 | `ID-PROF-0097` | Đọc & cập nhật hồ sơ cá nhân (`/api/users/profile`) (phone-21-char) [Actor=MEMBER_OTHER] — Phone length 21 [ID-PROF-0097] | Major | Untested |
| 98 | `ID-PROF-0098` | Đọc & cập nhật hồ sơ cá nhân (`/api/users/profile`) (email-overpost) [Actor=MEMBER_OTHER] — extra email field [ID-PROF-0098] | Major | Untested |
| 99 | `ID-PROF-0099` | Đọc & cập nhật hồ sơ cá nhân (`/api/users/profile`) (role-overpost) [Actor=MEMBER_OTHER] — extra role=ADMIN [ID-PROF-0099] | Major | Untested |
| 100 | `ID-PROF-0100` | Đọc & cập nhật hồ sơ cá nhân (`/api/users/profile`) (user-subscription-overpost) [Actor=MEMBER_OTHER] — extra userId/SubscriptionEnd [ID-PROF-0100] | Major | Untested |

## Chi tiết test case (đủ 14 phần tử)

### 1. ID-PROF-0001 — Đọc & cập nhật hồ sơ cá nhân (`/api/users/profile`) (valid-update) [Actor=MEMBER_ACTIVE] — FullName=New QA Name; Phone=+1-555-0100 [ID-PROF-0001]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 1 |
| 2 | **ID/Mã kiểm thử** | ID-PROF-0001 |
| 3 | **Tên kiểm thử** | Đọc & cập nhật hồ sơ cá nhân (`/api/users/profile`) (valid-update) [Actor=MEMBER_ACTIVE] — FullName=New QA Name; Phone=+1-555-0100 [ID-PROF-0001] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Profile read/update' khi 'valid-update' bằng dữ liệu 'FullName=New QA Name; Phone=+1-555-0100'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Actor=MEMBER_ACTIVE; profile snapshot and another user snapshot exist |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: GET /api/users/profile to capture the original profile; PUT /api/users/profile with the FullName/Phone fields in TestData; GET again and compare with another user snapshot; bearer actor from Preconditions. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: valid-update: Actor=MEMBER_ACTIVE — FullName=New QA Name; Phone=+1-555-0100]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture values: Actor=MEMBER_ACTIVE; profile snapshot and another user snapshot exist; case input: FullName=New QA Name; Phone=+1-555-0100; request/action: GET /api/users/profile to capture the original profile; PUT /api/users/profile with the FullName/Phone fields in TestData; GET again and compare with another user snapshot; bearer actor from Preconditions |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 200. Đối chiếu response với đúng user/role/filter/page hoặc tổng ledger độc lập; không trả dữ liệu profile của user khác và không thay đổi record ngoài scope. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: 200; only actor FullName/Phone updated [Đối chiếu cho biến thể: valid-update: Actor=MEMBER_ACTIVE — FullName=New QA Name; Phone=+1-555-0100] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: UsersController.GetProfile/UpdateProfile; UpdateProfileRequest; UserService.UpdateProfileAsync. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 2. ID-PROF-0002 — Đọc & cập nhật hồ sơ cá nhân (`/api/users/profile`) (trim-name) [Actor=MEMBER_ACTIVE] — FullName has outer spaces [ID-PROF-0002]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 2 |
| 2 | **ID/Mã kiểm thử** | ID-PROF-0002 |
| 3 | **Tên kiểm thử** | Đọc & cập nhật hồ sơ cá nhân (`/api/users/profile`) (trim-name) [Actor=MEMBER_ACTIVE] — FullName has outer spaces [ID-PROF-0002] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Profile read/update' khi 'trim-name' bằng dữ liệu 'FullName has outer spaces'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Actor=MEMBER_ACTIVE; profile snapshot and another user snapshot exist |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: GET /api/users/profile to capture the original profile; PUT /api/users/profile with the FullName/Phone fields in TestData; GET again and compare with another user snapshot; bearer actor from Preconditions. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: trim-name: Actor=MEMBER_ACTIVE — FullName has outer spaces]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture values: Actor=MEMBER_ACTIVE; profile snapshot and another user snapshot exist; case input: FullName has outer spaces; request/action: GET /api/users/profile to capture the original profile; PUT /api/users/profile with the FullName/Phone fields in TestData; GET again and compare with another user snapshot; bearer actor from Preconditions |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 200. Đối chiếu response với đúng user/role/filter/page hoặc tổng ledger độc lập; không trả dữ liệu profile của user khác và không thay đổi record ngoài scope. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: 200; stored FullName trimmed [Đối chiếu cho biến thể: trim-name: Actor=MEMBER_ACTIVE — FullName has outer spaces] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: UsersController.GetProfile/UpdateProfile; UpdateProfileRequest; UserService.UpdateProfileAsync. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 3. ID-PROF-0003 — Đọc & cập nhật hồ sơ cá nhân (`/api/users/profile`) (missing-name) [Actor=MEMBER_ACTIVE] — omit FullName [ID-PROF-0003]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 3 |
| 2 | **ID/Mã kiểm thử** | ID-PROF-0003 |
| 3 | **Tên kiểm thử** | Đọc & cập nhật hồ sơ cá nhân (`/api/users/profile`) (missing-name) [Actor=MEMBER_ACTIVE] — omit FullName [ID-PROF-0003] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Profile read/update' khi 'missing-name' bằng dữ liệu 'omit FullName'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Actor=MEMBER_ACTIVE; profile snapshot and another user snapshot exist |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: GET /api/users/profile to capture the original profile; PUT /api/users/profile with the FullName/Phone fields in TestData; GET again and compare with another user snapshot; bearer actor from Preconditions. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: missing-name: Actor=MEMBER_ACTIVE — omit FullName]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture values: Actor=MEMBER_ACTIVE; profile snapshot and another user snapshot exist; case input: omit FullName; request/action: GET /api/users/profile to capture the original profile; PUT /api/users/profile with the FullName/Phone fields in TestData; GET again and compare with another user snapshot; bearer actor from Preconditions |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 400. Đối chiếu response với đúng user/role/filter/page hoặc tổng ledger độc lập; không trả dữ liệu profile của user khác và không thay đổi record ngoài scope. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: 400; no DB change [Đối chiếu cho biến thể: missing-name: Actor=MEMBER_ACTIVE — omit FullName] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: UsersController.GetProfile/UpdateProfile; UpdateProfileRequest; UserService.UpdateProfileAsync. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 4. ID-PROF-0004 — Đọc & cập nhật hồ sơ cá nhân (`/api/users/profile`) (null-name) [Actor=MEMBER_ACTIVE] — FullName=null [ID-PROF-0004]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 4 |
| 2 | **ID/Mã kiểm thử** | ID-PROF-0004 |
| 3 | **Tên kiểm thử** | Đọc & cập nhật hồ sơ cá nhân (`/api/users/profile`) (null-name) [Actor=MEMBER_ACTIVE] — FullName=null [ID-PROF-0004] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Profile read/update' khi 'null-name' bằng dữ liệu 'FullName=null'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Actor=MEMBER_ACTIVE; profile snapshot and another user snapshot exist |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: GET /api/users/profile to capture the original profile; PUT /api/users/profile with the FullName/Phone fields in TestData; GET again and compare with another user snapshot; bearer actor from Preconditions. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: null-name: Actor=MEMBER_ACTIVE — FullName=null]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture values: Actor=MEMBER_ACTIVE; profile snapshot and another user snapshot exist; case input: FullName=null; request/action: GET /api/users/profile to capture the original profile; PUT /api/users/profile with the FullName/Phone fields in TestData; GET again and compare with another user snapshot; bearer actor from Preconditions |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 400. Đối chiếu response với đúng user/role/filter/page hoặc tổng ledger độc lập; không trả dữ liệu profile của user khác và không thay đổi record ngoài scope. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: 400 [Đối chiếu cho biến thể: null-name: Actor=MEMBER_ACTIVE — FullName=null] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: UsersController.GetProfile/UpdateProfile; UpdateProfileRequest; UserService.UpdateProfileAsync. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 5. ID-PROF-0005 — Đọc & cập nhật hồ sơ cá nhân (`/api/users/profile`) (empty-name) [Actor=MEMBER_ACTIVE] — FullName empty [ID-PROF-0005]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 5 |
| 2 | **ID/Mã kiểm thử** | ID-PROF-0005 |
| 3 | **Tên kiểm thử** | Đọc & cập nhật hồ sơ cá nhân (`/api/users/profile`) (empty-name) [Actor=MEMBER_ACTIVE] — FullName empty [ID-PROF-0005] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Profile read/update' khi 'empty-name' bằng dữ liệu 'FullName empty'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Actor=MEMBER_ACTIVE; profile snapshot and another user snapshot exist |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: GET /api/users/profile to capture the original profile; PUT /api/users/profile with the FullName/Phone fields in TestData; GET again and compare with another user snapshot; bearer actor from Preconditions. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: empty-name: Actor=MEMBER_ACTIVE — FullName empty]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture values: Actor=MEMBER_ACTIVE; profile snapshot and another user snapshot exist; case input: FullName empty; request/action: GET /api/users/profile to capture the original profile; PUT /api/users/profile with the FullName/Phone fields in TestData; GET again and compare with another user snapshot; bearer actor from Preconditions |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 400. Đối chiếu response với đúng user/role/filter/page hoặc tổng ledger độc lập; không trả dữ liệu profile của user khác và không thay đổi record ngoài scope. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: 400 [Đối chiếu cho biến thể: empty-name: Actor=MEMBER_ACTIVE — FullName empty] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: UsersController.GetProfile/UpdateProfile; UpdateProfileRequest; UserService.UpdateProfileAsync. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 6. ID-PROF-0006 — Đọc & cập nhật hồ sơ cá nhân (`/api/users/profile`) (whitespace-name) [Actor=MEMBER_ACTIVE] — FullName spaces [ID-PROF-0006]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 6 |
| 2 | **ID/Mã kiểm thử** | ID-PROF-0006 |
| 3 | **Tên kiểm thử** | Đọc & cập nhật hồ sơ cá nhân (`/api/users/profile`) (whitespace-name) [Actor=MEMBER_ACTIVE] — FullName spaces [ID-PROF-0006] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Profile read/update' khi 'whitespace-name' bằng dữ liệu 'FullName spaces'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Actor=MEMBER_ACTIVE; profile snapshot and another user snapshot exist |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: GET /api/users/profile to capture the original profile; PUT /api/users/profile with the FullName/Phone fields in TestData; GET again and compare with another user snapshot; bearer actor from Preconditions. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: whitespace-name: Actor=MEMBER_ACTIVE — FullName spaces]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture values: Actor=MEMBER_ACTIVE; profile snapshot and another user snapshot exist; case input: FullName spaces; request/action: GET /api/users/profile to capture the original profile; PUT /api/users/profile with the FullName/Phone fields in TestData; GET again and compare with another user snapshot; bearer actor from Preconditions |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 400. Đối chiếu response với đúng user/role/filter/page hoặc tổng ledger độc lập; không trả dữ liệu profile của user khác và không thay đổi record ngoài scope. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: 400 [Đối chiếu cho biến thể: whitespace-name: Actor=MEMBER_ACTIVE — FullName spaces] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: UsersController.GetProfile/UpdateProfile; UpdateProfileRequest; UserService.UpdateProfileAsync. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 7. ID-PROF-0007 — Đọc & cập nhật hồ sơ cá nhân (`/api/users/profile`) (name-1-char) [Actor=MEMBER_ACTIVE] — FullName 1 char [ID-PROF-0007]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 7 |
| 2 | **ID/Mã kiểm thử** | ID-PROF-0007 |
| 3 | **Tên kiểm thử** | Đọc & cập nhật hồ sơ cá nhân (`/api/users/profile`) (name-1-char) [Actor=MEMBER_ACTIVE] — FullName 1 char [ID-PROF-0007] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Profile read/update' khi 'name-1-char' bằng dữ liệu 'FullName 1 char'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Actor=MEMBER_ACTIVE; profile snapshot and another user snapshot exist |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: GET /api/users/profile to capture the original profile; PUT /api/users/profile with the FullName/Phone fields in TestData; GET again and compare with another user snapshot; bearer actor from Preconditions. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: name-1-char: Actor=MEMBER_ACTIVE — FullName 1 char]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture values: Actor=MEMBER_ACTIVE; profile snapshot and another user snapshot exist; case input: FullName 1 char; request/action: GET /api/users/profile to capture the original profile; PUT /api/users/profile with the FullName/Phone fields in TestData; GET again and compare with another user snapshot; bearer actor from Preconditions |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 200. Đối chiếu response với đúng user/role/filter/page hoặc tổng ledger độc lập; không trả dữ liệu profile của user khác và không thay đổi record ngoài scope. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: 200 [Đối chiếu cho biến thể: name-1-char: Actor=MEMBER_ACTIVE — FullName 1 char] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: UsersController.GetProfile/UpdateProfile; UpdateProfileRequest; UserService.UpdateProfileAsync. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 8. ID-PROF-0008 — Đọc & cập nhật hồ sơ cá nhân (`/api/users/profile`) (name-100-char) [Actor=MEMBER_ACTIVE] — FullName 100 chars [ID-PROF-0008]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 8 |
| 2 | **ID/Mã kiểm thử** | ID-PROF-0008 |
| 3 | **Tên kiểm thử** | Đọc & cập nhật hồ sơ cá nhân (`/api/users/profile`) (name-100-char) [Actor=MEMBER_ACTIVE] — FullName 100 chars [ID-PROF-0008] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Profile read/update' khi 'name-100-char' bằng dữ liệu 'FullName 100 chars'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Actor=MEMBER_ACTIVE; profile snapshot and another user snapshot exist |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: GET /api/users/profile to capture the original profile; PUT /api/users/profile with the FullName/Phone fields in TestData; GET again and compare with another user snapshot; bearer actor from Preconditions. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: name-100-char: Actor=MEMBER_ACTIVE — FullName 100 chars]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture values: Actor=MEMBER_ACTIVE; profile snapshot and another user snapshot exist; case input: FullName 100 chars; request/action: GET /api/users/profile to capture the original profile; PUT /api/users/profile with the FullName/Phone fields in TestData; GET again and compare with another user snapshot; bearer actor from Preconditions |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 200. Đối chiếu response với đúng user/role/filter/page hoặc tổng ledger độc lập; không trả dữ liệu profile của user khác và không thay đổi record ngoài scope. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: 200 [Đối chiếu cho biến thể: name-100-char: Actor=MEMBER_ACTIVE — FullName 100 chars] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: UsersController.GetProfile/UpdateProfile; UpdateProfileRequest; UserService.UpdateProfileAsync. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 9. ID-PROF-0009 — Đọc & cập nhật hồ sơ cá nhân (`/api/users/profile`) (name-101-char) [Actor=MEMBER_ACTIVE] — FullName 101 chars [ID-PROF-0009]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 9 |
| 2 | **ID/Mã kiểm thử** | ID-PROF-0009 |
| 3 | **Tên kiểm thử** | Đọc & cập nhật hồ sơ cá nhân (`/api/users/profile`) (name-101-char) [Actor=MEMBER_ACTIVE] — FullName 101 chars [ID-PROF-0009] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Profile read/update' khi 'name-101-char' bằng dữ liệu 'FullName 101 chars'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Actor=MEMBER_ACTIVE; profile snapshot and another user snapshot exist |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: GET /api/users/profile to capture the original profile; PUT /api/users/profile with the FullName/Phone fields in TestData; GET again and compare with another user snapshot; bearer actor from Preconditions. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: name-101-char: Actor=MEMBER_ACTIVE — FullName 101 chars]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture values: Actor=MEMBER_ACTIVE; profile snapshot and another user snapshot exist; case input: FullName 101 chars; request/action: GET /api/users/profile to capture the original profile; PUT /api/users/profile with the FullName/Phone fields in TestData; GET again and compare with another user snapshot; bearer actor from Preconditions |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 400. Đối chiếu response với đúng user/role/filter/page hoặc tổng ledger độc lập; không trả dữ liệu profile của user khác và không thay đổi record ngoài scope. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: 400 [Đối chiếu cho biến thể: name-101-char: Actor=MEMBER_ACTIVE — FullName 101 chars] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: UsersController.GetProfile/UpdateProfile; UpdateProfileRequest; UserService.UpdateProfileAsync. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 10. ID-PROF-0010 — Đọc & cập nhật hồ sơ cá nhân (`/api/users/profile`) (unicode-name) [Actor=MEMBER_ACTIVE] — FullName Unicode [ID-PROF-0010]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 10 |
| 2 | **ID/Mã kiểm thử** | ID-PROF-0010 |
| 3 | **Tên kiểm thử** | Đọc & cập nhật hồ sơ cá nhân (`/api/users/profile`) (unicode-name) [Actor=MEMBER_ACTIVE] — FullName Unicode [ID-PROF-0010] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Profile read/update' khi 'unicode-name' bằng dữ liệu 'FullName Unicode'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Actor=MEMBER_ACTIVE; profile snapshot and another user snapshot exist |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: GET /api/users/profile to capture the original profile; PUT /api/users/profile with the FullName/Phone fields in TestData; GET again and compare with another user snapshot; bearer actor from Preconditions. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: unicode-name: Actor=MEMBER_ACTIVE — FullName Unicode]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture values: Actor=MEMBER_ACTIVE; profile snapshot and another user snapshot exist; case input: FullName Unicode; request/action: GET /api/users/profile to capture the original profile; PUT /api/users/profile with the FullName/Phone fields in TestData; GET again and compare with another user snapshot; bearer actor from Preconditions |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 200. Đối chiếu response với đúng user/role/filter/page hoặc tổng ledger độc lập; không trả dữ liệu profile của user khác và không thay đổi record ngoài scope. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: 200; text preserved and safely rendered by clients [Đối chiếu cho biến thể: unicode-name: Actor=MEMBER_ACTIVE — FullName Unicode] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: UsersController.GetProfile/UpdateProfile; UpdateProfileRequest; UserService.UpdateProfileAsync. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 11. ID-PROF-0011 — Đọc & cập nhật hồ sơ cá nhân (`/api/users/profile`) (phone-null) [Actor=MEMBER_ACTIVE] — Phone=null [ID-PROF-0011]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 11 |
| 2 | **ID/Mã kiểm thử** | ID-PROF-0011 |
| 3 | **Tên kiểm thử** | Đọc & cập nhật hồ sơ cá nhân (`/api/users/profile`) (phone-null) [Actor=MEMBER_ACTIVE] — Phone=null [ID-PROF-0011] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Profile read/update' khi 'phone-null' bằng dữ liệu 'Phone=null'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Actor=MEMBER_ACTIVE; profile snapshot and another user snapshot exist |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: GET /api/users/profile to capture the original profile; PUT /api/users/profile with the FullName/Phone fields in TestData; GET again and compare with another user snapshot; bearer actor from Preconditions. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: phone-null: Actor=MEMBER_ACTIVE — Phone=null]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture values: Actor=MEMBER_ACTIVE; profile snapshot and another user snapshot exist; case input: Phone=null; request/action: GET /api/users/profile to capture the original profile; PUT /api/users/profile with the FullName/Phone fields in TestData; GET again and compare with another user snapshot; bearer actor from Preconditions |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 200. Đối chiếu response với đúng user/role/filter/page hoặc tổng ledger độc lập; không trả dữ liệu profile của user khác và không thay đổi record ngoài scope. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: 200; phone null [Đối chiếu cho biến thể: phone-null: Actor=MEMBER_ACTIVE — Phone=null] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: UsersController.GetProfile/UpdateProfile; UpdateProfileRequest; UserService.UpdateProfileAsync. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 12. ID-PROF-0012 — Đọc & cập nhật hồ sơ cá nhân (`/api/users/profile`) (phone-empty) [Actor=MEMBER_ACTIVE] — Phone empty [ID-PROF-0012]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 12 |
| 2 | **ID/Mã kiểm thử** | ID-PROF-0012 |
| 3 | **Tên kiểm thử** | Đọc & cập nhật hồ sơ cá nhân (`/api/users/profile`) (phone-empty) [Actor=MEMBER_ACTIVE] — Phone empty [ID-PROF-0012] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Profile read/update' khi 'phone-empty' bằng dữ liệu 'Phone empty'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Actor=MEMBER_ACTIVE; profile snapshot and another user snapshot exist |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: GET /api/users/profile to capture the original profile; PUT /api/users/profile with the FullName/Phone fields in TestData; GET again and compare with another user snapshot; bearer actor from Preconditions. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: phone-empty: Actor=MEMBER_ACTIVE — Phone empty]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture values: Actor=MEMBER_ACTIVE; profile snapshot and another user snapshot exist; case input: Phone empty; request/action: GET /api/users/profile to capture the original profile; PUT /api/users/profile with the FullName/Phone fields in TestData; GET again and compare with another user snapshot; bearer actor from Preconditions |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 200. Đối chiếu response với đúng user/role/filter/page hoặc tổng ledger độc lập; không trả dữ liệu profile của user khác và không thay đổi record ngoài scope. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: 200 or validation per PhoneAttribute; capture actual [Đối chiếu cho biến thể: phone-empty: Actor=MEMBER_ACTIVE — Phone empty] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: UsersController.GetProfile/UpdateProfile; UpdateProfileRequest; UserService.UpdateProfileAsync. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 13. ID-PROF-0013 — Đọc & cập nhật hồ sơ cá nhân (`/api/users/profile`) (phone-valid) [Actor=MEMBER_ACTIVE] — Phone=+1-555-0100 [ID-PROF-0013]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 13 |
| 2 | **ID/Mã kiểm thử** | ID-PROF-0013 |
| 3 | **Tên kiểm thử** | Đọc & cập nhật hồ sơ cá nhân (`/api/users/profile`) (phone-valid) [Actor=MEMBER_ACTIVE] — Phone=+1-555-0100 [ID-PROF-0013] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Profile read/update' khi 'phone-valid' bằng dữ liệu 'Phone=+1-555-0100'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Actor=MEMBER_ACTIVE; profile snapshot and another user snapshot exist |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: GET /api/users/profile to capture the original profile; PUT /api/users/profile with the FullName/Phone fields in TestData; GET again and compare with another user snapshot; bearer actor from Preconditions. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: phone-valid: Actor=MEMBER_ACTIVE — Phone=+1-555-0100]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture values: Actor=MEMBER_ACTIVE; profile snapshot and another user snapshot exist; case input: Phone=+1-555-0100; request/action: GET /api/users/profile to capture the original profile; PUT /api/users/profile with the FullName/Phone fields in TestData; GET again and compare with another user snapshot; bearer actor from Preconditions |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 200. Đối chiếu response với đúng user/role/filter/page hoặc tổng ledger độc lập; không trả dữ liệu profile của user khác và không thay đổi record ngoài scope. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: 200 [Đối chiếu cho biến thể: phone-valid: Actor=MEMBER_ACTIVE — Phone=+1-555-0100] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: UsersController.GetProfile/UpdateProfile; UpdateProfileRequest; UserService.UpdateProfileAsync. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 14. ID-PROF-0014 — Đọc & cập nhật hồ sơ cá nhân (`/api/users/profile`) (phone-trim) [Actor=MEMBER_ACTIVE] — Phone outer spaces [ID-PROF-0014]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 14 |
| 2 | **ID/Mã kiểm thử** | ID-PROF-0014 |
| 3 | **Tên kiểm thử** | Đọc & cập nhật hồ sơ cá nhân (`/api/users/profile`) (phone-trim) [Actor=MEMBER_ACTIVE] — Phone outer spaces [ID-PROF-0014] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Profile read/update' khi 'phone-trim' bằng dữ liệu 'Phone outer spaces'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Actor=MEMBER_ACTIVE; profile snapshot and another user snapshot exist |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: GET /api/users/profile to capture the original profile; PUT /api/users/profile with the FullName/Phone fields in TestData; GET again and compare with another user snapshot; bearer actor from Preconditions. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: phone-trim: Actor=MEMBER_ACTIVE — Phone outer spaces]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture values: Actor=MEMBER_ACTIVE; profile snapshot and another user snapshot exist; case input: Phone outer spaces; request/action: GET /api/users/profile to capture the original profile; PUT /api/users/profile with the FullName/Phone fields in TestData; GET again and compare with another user snapshot; bearer actor from Preconditions |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 200. Đối chiếu response với đúng user/role/filter/page hoặc tổng ledger độc lập; không trả dữ liệu profile của user khác và không thay đổi record ngoài scope. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: 200; stored trim [Đối chiếu cho biến thể: phone-trim: Actor=MEMBER_ACTIVE — Phone outer spaces] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: UsersController.GetProfile/UpdateProfile; UpdateProfileRequest; UserService.UpdateProfileAsync. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 15. ID-PROF-0015 — Đọc & cập nhật hồ sơ cá nhân (`/api/users/profile`) (phone-malformed) [Actor=MEMBER_ACTIVE] — Phone=letters [ID-PROF-0015]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 15 |
| 2 | **ID/Mã kiểm thử** | ID-PROF-0015 |
| 3 | **Tên kiểm thử** | Đọc & cập nhật hồ sơ cá nhân (`/api/users/profile`) (phone-malformed) [Actor=MEMBER_ACTIVE] — Phone=letters [ID-PROF-0015] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Profile read/update' khi 'phone-malformed' bằng dữ liệu 'Phone=letters'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Actor=MEMBER_ACTIVE; profile snapshot and another user snapshot exist |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: GET /api/users/profile to capture the original profile; PUT /api/users/profile with the FullName/Phone fields in TestData; GET again and compare with another user snapshot; bearer actor from Preconditions. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: phone-malformed: Actor=MEMBER_ACTIVE — Phone=letters]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture values: Actor=MEMBER_ACTIVE; profile snapshot and another user snapshot exist; case input: Phone=letters; request/action: GET /api/users/profile to capture the original profile; PUT /api/users/profile with the FullName/Phone fields in TestData; GET again and compare with another user snapshot; bearer actor from Preconditions |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 400. Đối chiếu response với đúng user/role/filter/page hoặc tổng ledger độc lập; không trả dữ liệu profile của user khác và không thay đổi record ngoài scope. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: 400 [Đối chiếu cho biến thể: phone-malformed: Actor=MEMBER_ACTIVE — Phone=letters] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: UsersController.GetProfile/UpdateProfile; UpdateProfileRequest; UserService.UpdateProfileAsync. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 16. ID-PROF-0016 — Đọc & cập nhật hồ sơ cá nhân (`/api/users/profile`) (phone-20-char) [Actor=MEMBER_ACTIVE] — Phone length 20 [ID-PROF-0016]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 16 |
| 2 | **ID/Mã kiểm thử** | ID-PROF-0016 |
| 3 | **Tên kiểm thử** | Đọc & cập nhật hồ sơ cá nhân (`/api/users/profile`) (phone-20-char) [Actor=MEMBER_ACTIVE] — Phone length 20 [ID-PROF-0016] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Profile read/update' khi 'phone-20-char' bằng dữ liệu 'Phone length 20'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Actor=MEMBER_ACTIVE; profile snapshot and another user snapshot exist |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: GET /api/users/profile to capture the original profile; PUT /api/users/profile with the FullName/Phone fields in TestData; GET again and compare with another user snapshot; bearer actor from Preconditions. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: phone-20-char: Actor=MEMBER_ACTIVE — Phone length 20]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture values: Actor=MEMBER_ACTIVE; profile snapshot and another user snapshot exist; case input: Phone length 20; request/action: GET /api/users/profile to capture the original profile; PUT /api/users/profile with the FullName/Phone fields in TestData; GET again and compare with another user snapshot; bearer actor from Preconditions |
| 8 | **Kết quả mong đợi** | Xác nhận phản hồi HTTP và trạng thái giao dịch khớp chính xác hợp đồng nguồn. Đối chiếu response với đúng user/role/filter/page hoặc tổng ledger độc lập; không trả dữ liệu profile của user khác và không thay đổi record ngoài scope. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: passes length if PhoneAttribute accepts [Đối chiếu cho biến thể: phone-20-char: Actor=MEMBER_ACTIVE — Phone length 20] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: UsersController.GetProfile/UpdateProfile; UpdateProfileRequest; UserService.UpdateProfileAsync. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 17. ID-PROF-0017 — Đọc & cập nhật hồ sơ cá nhân (`/api/users/profile`) (phone-21-char) [Actor=MEMBER_ACTIVE] — Phone length 21 [ID-PROF-0017]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 17 |
| 2 | **ID/Mã kiểm thử** | ID-PROF-0017 |
| 3 | **Tên kiểm thử** | Đọc & cập nhật hồ sơ cá nhân (`/api/users/profile`) (phone-21-char) [Actor=MEMBER_ACTIVE] — Phone length 21 [ID-PROF-0017] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Profile read/update' khi 'phone-21-char' bằng dữ liệu 'Phone length 21'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Actor=MEMBER_ACTIVE; profile snapshot and another user snapshot exist |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: GET /api/users/profile to capture the original profile; PUT /api/users/profile with the FullName/Phone fields in TestData; GET again and compare with another user snapshot; bearer actor from Preconditions. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: phone-21-char: Actor=MEMBER_ACTIVE — Phone length 21]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture values: Actor=MEMBER_ACTIVE; profile snapshot and another user snapshot exist; case input: Phone length 21; request/action: GET /api/users/profile to capture the original profile; PUT /api/users/profile with the FullName/Phone fields in TestData; GET again and compare with another user snapshot; bearer actor from Preconditions |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 400. Đối chiếu response với đúng user/role/filter/page hoặc tổng ledger độc lập; không trả dữ liệu profile của user khác và không thay đổi record ngoài scope. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: 400 [Đối chiếu cho biến thể: phone-21-char: Actor=MEMBER_ACTIVE — Phone length 21] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: UsersController.GetProfile/UpdateProfile; UpdateProfileRequest; UserService.UpdateProfileAsync. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 18. ID-PROF-0018 — Đọc & cập nhật hồ sơ cá nhân (`/api/users/profile`) (email-overpost) [Actor=MEMBER_ACTIVE] — extra email field [ID-PROF-0018]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 18 |
| 2 | **ID/Mã kiểm thử** | ID-PROF-0018 |
| 3 | **Tên kiểm thử** | Đọc & cập nhật hồ sơ cá nhân (`/api/users/profile`) (email-overpost) [Actor=MEMBER_ACTIVE] — extra email field [ID-PROF-0018] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Profile read/update' khi 'email-overpost' bằng dữ liệu 'extra email field'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Actor=MEMBER_ACTIVE; profile snapshot and another user snapshot exist |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: GET /api/users/profile to capture the original profile; PUT /api/users/profile with the FullName/Phone fields in TestData; GET again and compare with another user snapshot; bearer actor from Preconditions. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: email-overpost: Actor=MEMBER_ACTIVE — extra email field]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture values: Actor=MEMBER_ACTIVE; profile snapshot and another user snapshot exist; case input: extra email field; request/action: GET /api/users/profile to capture the original profile; PUT /api/users/profile with the FullName/Phone fields in TestData; GET again and compare with another user snapshot; bearer actor from Preconditions |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 200. Đối chiếu response với đúng user/role/filter/page hoặc tổng ledger độc lập; không trả dữ liệu profile của user khác và không thay đổi record ngoài scope. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: 200; email unchanged [Đối chiếu cho biến thể: email-overpost: Actor=MEMBER_ACTIVE — extra email field] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: UsersController.GetProfile/UpdateProfile; UpdateProfileRequest; UserService.UpdateProfileAsync. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 19. ID-PROF-0019 — Đọc & cập nhật hồ sơ cá nhân (`/api/users/profile`) (role-overpost) [Actor=MEMBER_ACTIVE] — extra role=ADMIN [ID-PROF-0019]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 19 |
| 2 | **ID/Mã kiểm thử** | ID-PROF-0019 |
| 3 | **Tên kiểm thử** | Đọc & cập nhật hồ sơ cá nhân (`/api/users/profile`) (role-overpost) [Actor=MEMBER_ACTIVE] — extra role=ADMIN [ID-PROF-0019] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Profile read/update' khi 'role-overpost' bằng dữ liệu 'extra role=ADMIN'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Actor=MEMBER_ACTIVE; profile snapshot and another user snapshot exist |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: GET /api/users/profile to capture the original profile; PUT /api/users/profile with the FullName/Phone fields in TestData; GET again and compare with another user snapshot; bearer actor from Preconditions. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: role-overpost: Actor=MEMBER_ACTIVE — extra role=ADMIN]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture values: Actor=MEMBER_ACTIVE; profile snapshot and another user snapshot exist; case input: extra role=ADMIN; request/action: GET /api/users/profile to capture the original profile; PUT /api/users/profile with the FullName/Phone fields in TestData; GET again and compare with another user snapshot; bearer actor from Preconditions |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 200. Đối chiếu response với đúng user/role/filter/page hoặc tổng ledger độc lập; không trả dữ liệu profile của user khác và không thay đổi record ngoài scope. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: 200; role unchanged [Đối chiếu cho biến thể: role-overpost: Actor=MEMBER_ACTIVE — extra role=ADMIN] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: UsersController.GetProfile/UpdateProfile; UpdateProfileRequest; UserService.UpdateProfileAsync. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 20. ID-PROF-0020 — Đọc & cập nhật hồ sơ cá nhân (`/api/users/profile`) (user-subscription-overpost) [Actor=MEMBER_ACTIVE] — extra userId/SubscriptionEnd [ID-PROF-0020]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 20 |
| 2 | **ID/Mã kiểm thử** | ID-PROF-0020 |
| 3 | **Tên kiểm thử** | Đọc & cập nhật hồ sơ cá nhân (`/api/users/profile`) (user-subscription-overpost) [Actor=MEMBER_ACTIVE] — extra userId/SubscriptionEnd [ID-PROF-0020] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Profile read/update' khi 'user-subscription-overpost' bằng dữ liệu 'extra userId/SubscriptionEnd'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Actor=MEMBER_ACTIVE; profile snapshot and another user snapshot exist |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: GET /api/users/profile to capture the original profile; PUT /api/users/profile with the FullName/Phone fields in TestData; GET again and compare with another user snapshot; bearer actor from Preconditions. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: user-subscription-overpost: Actor=MEMBER_ACTIVE — extra userId/SubscriptionEnd]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture values: Actor=MEMBER_ACTIVE; profile snapshot and another user snapshot exist; case input: extra userId/SubscriptionEnd; request/action: GET /api/users/profile to capture the original profile; PUT /api/users/profile with the FullName/Phone fields in TestData; GET again and compare with another user snapshot; bearer actor from Preconditions |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 200. Đối chiếu response với đúng user/role/filter/page hoặc tổng ledger độc lập; không trả dữ liệu profile của user khác và không thay đổi record ngoài scope. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: 200; actor identity/subscription unchanged [Đối chiếu cho biến thể: user-subscription-overpost: Actor=MEMBER_ACTIVE — extra userId/SubscriptionEnd] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: UsersController.GetProfile/UpdateProfile; UpdateProfileRequest; UserService.UpdateProfileAsync. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 21. ID-PROF-0021 — Đọc & cập nhật hồ sơ cá nhân (`/api/users/profile`) (valid-update) [Actor=MEMBER_EXPIRED] — FullName=New QA Name; Phone=+1-555-0100 [ID-PROF-0021]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 21 |
| 2 | **ID/Mã kiểm thử** | ID-PROF-0021 |
| 3 | **Tên kiểm thử** | Đọc & cập nhật hồ sơ cá nhân (`/api/users/profile`) (valid-update) [Actor=MEMBER_EXPIRED] — FullName=New QA Name; Phone=+1-555-0100 [ID-PROF-0021] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Profile read/update' khi 'valid-update' bằng dữ liệu 'FullName=New QA Name; Phone=+1-555-0100'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Actor=MEMBER_EXPIRED; profile snapshot and another user snapshot exist |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: GET /api/users/profile to capture the original profile; PUT /api/users/profile with the FullName/Phone fields in TestData; GET again and compare with another user snapshot; bearer actor from Preconditions. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: valid-update: Actor=MEMBER_EXPIRED — FullName=New QA Name; Phone=+1-555-0100]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture values: Actor=MEMBER_EXPIRED; profile snapshot and another user snapshot exist; case input: FullName=New QA Name; Phone=+1-555-0100; request/action: GET /api/users/profile to capture the original profile; PUT /api/users/profile with the FullName/Phone fields in TestData; GET again and compare with another user snapshot; bearer actor from Preconditions |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 200. Đối chiếu response với đúng user/role/filter/page hoặc tổng ledger độc lập; không trả dữ liệu profile của user khác và không thay đổi record ngoài scope. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: 200; only actor FullName/Phone updated [Đối chiếu cho biến thể: valid-update: Actor=MEMBER_EXPIRED — FullName=New QA Name; Phone=+1-555-0100] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: UsersController.GetProfile/UpdateProfile; UpdateProfileRequest; UserService.UpdateProfileAsync. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 22. ID-PROF-0022 — Đọc & cập nhật hồ sơ cá nhân (`/api/users/profile`) (trim-name) [Actor=MEMBER_EXPIRED] — FullName has outer spaces [ID-PROF-0022]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 22 |
| 2 | **ID/Mã kiểm thử** | ID-PROF-0022 |
| 3 | **Tên kiểm thử** | Đọc & cập nhật hồ sơ cá nhân (`/api/users/profile`) (trim-name) [Actor=MEMBER_EXPIRED] — FullName has outer spaces [ID-PROF-0022] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Profile read/update' khi 'trim-name' bằng dữ liệu 'FullName has outer spaces'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Actor=MEMBER_EXPIRED; profile snapshot and another user snapshot exist |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: GET /api/users/profile to capture the original profile; PUT /api/users/profile with the FullName/Phone fields in TestData; GET again and compare with another user snapshot; bearer actor from Preconditions. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: trim-name: Actor=MEMBER_EXPIRED — FullName has outer spaces]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture values: Actor=MEMBER_EXPIRED; profile snapshot and another user snapshot exist; case input: FullName has outer spaces; request/action: GET /api/users/profile to capture the original profile; PUT /api/users/profile with the FullName/Phone fields in TestData; GET again and compare with another user snapshot; bearer actor from Preconditions |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 200. Đối chiếu response với đúng user/role/filter/page hoặc tổng ledger độc lập; không trả dữ liệu profile của user khác và không thay đổi record ngoài scope. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: 200; stored FullName trimmed [Đối chiếu cho biến thể: trim-name: Actor=MEMBER_EXPIRED — FullName has outer spaces] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: UsersController.GetProfile/UpdateProfile; UpdateProfileRequest; UserService.UpdateProfileAsync. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 23. ID-PROF-0023 — Đọc & cập nhật hồ sơ cá nhân (`/api/users/profile`) (missing-name) [Actor=MEMBER_EXPIRED] — omit FullName [ID-PROF-0023]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 23 |
| 2 | **ID/Mã kiểm thử** | ID-PROF-0023 |
| 3 | **Tên kiểm thử** | Đọc & cập nhật hồ sơ cá nhân (`/api/users/profile`) (missing-name) [Actor=MEMBER_EXPIRED] — omit FullName [ID-PROF-0023] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Profile read/update' khi 'missing-name' bằng dữ liệu 'omit FullName'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Actor=MEMBER_EXPIRED; profile snapshot and another user snapshot exist |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: GET /api/users/profile to capture the original profile; PUT /api/users/profile with the FullName/Phone fields in TestData; GET again and compare with another user snapshot; bearer actor from Preconditions. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: missing-name: Actor=MEMBER_EXPIRED — omit FullName]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture values: Actor=MEMBER_EXPIRED; profile snapshot and another user snapshot exist; case input: omit FullName; request/action: GET /api/users/profile to capture the original profile; PUT /api/users/profile with the FullName/Phone fields in TestData; GET again and compare with another user snapshot; bearer actor from Preconditions |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 400. Đối chiếu response với đúng user/role/filter/page hoặc tổng ledger độc lập; không trả dữ liệu profile của user khác và không thay đổi record ngoài scope. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: 400; no DB change [Đối chiếu cho biến thể: missing-name: Actor=MEMBER_EXPIRED — omit FullName] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: UsersController.GetProfile/UpdateProfile; UpdateProfileRequest; UserService.UpdateProfileAsync. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 24. ID-PROF-0024 — Đọc & cập nhật hồ sơ cá nhân (`/api/users/profile`) (null-name) [Actor=MEMBER_EXPIRED] — FullName=null [ID-PROF-0024]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 24 |
| 2 | **ID/Mã kiểm thử** | ID-PROF-0024 |
| 3 | **Tên kiểm thử** | Đọc & cập nhật hồ sơ cá nhân (`/api/users/profile`) (null-name) [Actor=MEMBER_EXPIRED] — FullName=null [ID-PROF-0024] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Profile read/update' khi 'null-name' bằng dữ liệu 'FullName=null'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Actor=MEMBER_EXPIRED; profile snapshot and another user snapshot exist |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: GET /api/users/profile to capture the original profile; PUT /api/users/profile with the FullName/Phone fields in TestData; GET again and compare with another user snapshot; bearer actor from Preconditions. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: null-name: Actor=MEMBER_EXPIRED — FullName=null]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture values: Actor=MEMBER_EXPIRED; profile snapshot and another user snapshot exist; case input: FullName=null; request/action: GET /api/users/profile to capture the original profile; PUT /api/users/profile with the FullName/Phone fields in TestData; GET again and compare with another user snapshot; bearer actor from Preconditions |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 400. Đối chiếu response với đúng user/role/filter/page hoặc tổng ledger độc lập; không trả dữ liệu profile của user khác và không thay đổi record ngoài scope. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: 400 [Đối chiếu cho biến thể: null-name: Actor=MEMBER_EXPIRED — FullName=null] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: UsersController.GetProfile/UpdateProfile; UpdateProfileRequest; UserService.UpdateProfileAsync. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 25. ID-PROF-0025 — Đọc & cập nhật hồ sơ cá nhân (`/api/users/profile`) (empty-name) [Actor=MEMBER_EXPIRED] — FullName empty [ID-PROF-0025]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 25 |
| 2 | **ID/Mã kiểm thử** | ID-PROF-0025 |
| 3 | **Tên kiểm thử** | Đọc & cập nhật hồ sơ cá nhân (`/api/users/profile`) (empty-name) [Actor=MEMBER_EXPIRED] — FullName empty [ID-PROF-0025] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Profile read/update' khi 'empty-name' bằng dữ liệu 'FullName empty'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Actor=MEMBER_EXPIRED; profile snapshot and another user snapshot exist |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: GET /api/users/profile to capture the original profile; PUT /api/users/profile with the FullName/Phone fields in TestData; GET again and compare with another user snapshot; bearer actor from Preconditions. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: empty-name: Actor=MEMBER_EXPIRED — FullName empty]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture values: Actor=MEMBER_EXPIRED; profile snapshot and another user snapshot exist; case input: FullName empty; request/action: GET /api/users/profile to capture the original profile; PUT /api/users/profile with the FullName/Phone fields in TestData; GET again and compare with another user snapshot; bearer actor from Preconditions |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 400. Đối chiếu response với đúng user/role/filter/page hoặc tổng ledger độc lập; không trả dữ liệu profile của user khác và không thay đổi record ngoài scope. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: 400 [Đối chiếu cho biến thể: empty-name: Actor=MEMBER_EXPIRED — FullName empty] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: UsersController.GetProfile/UpdateProfile; UpdateProfileRequest; UserService.UpdateProfileAsync. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 26. ID-PROF-0026 — Đọc & cập nhật hồ sơ cá nhân (`/api/users/profile`) (whitespace-name) [Actor=MEMBER_EXPIRED] — FullName spaces [ID-PROF-0026]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 26 |
| 2 | **ID/Mã kiểm thử** | ID-PROF-0026 |
| 3 | **Tên kiểm thử** | Đọc & cập nhật hồ sơ cá nhân (`/api/users/profile`) (whitespace-name) [Actor=MEMBER_EXPIRED] — FullName spaces [ID-PROF-0026] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Profile read/update' khi 'whitespace-name' bằng dữ liệu 'FullName spaces'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Actor=MEMBER_EXPIRED; profile snapshot and another user snapshot exist |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: GET /api/users/profile to capture the original profile; PUT /api/users/profile with the FullName/Phone fields in TestData; GET again and compare with another user snapshot; bearer actor from Preconditions. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: whitespace-name: Actor=MEMBER_EXPIRED — FullName spaces]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture values: Actor=MEMBER_EXPIRED; profile snapshot and another user snapshot exist; case input: FullName spaces; request/action: GET /api/users/profile to capture the original profile; PUT /api/users/profile with the FullName/Phone fields in TestData; GET again and compare with another user snapshot; bearer actor from Preconditions |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 400. Đối chiếu response với đúng user/role/filter/page hoặc tổng ledger độc lập; không trả dữ liệu profile của user khác và không thay đổi record ngoài scope. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: 400 [Đối chiếu cho biến thể: whitespace-name: Actor=MEMBER_EXPIRED — FullName spaces] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: UsersController.GetProfile/UpdateProfile; UpdateProfileRequest; UserService.UpdateProfileAsync. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 27. ID-PROF-0027 — Đọc & cập nhật hồ sơ cá nhân (`/api/users/profile`) (name-1-char) [Actor=MEMBER_EXPIRED] — FullName 1 char [ID-PROF-0027]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 27 |
| 2 | **ID/Mã kiểm thử** | ID-PROF-0027 |
| 3 | **Tên kiểm thử** | Đọc & cập nhật hồ sơ cá nhân (`/api/users/profile`) (name-1-char) [Actor=MEMBER_EXPIRED] — FullName 1 char [ID-PROF-0027] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Profile read/update' khi 'name-1-char' bằng dữ liệu 'FullName 1 char'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Actor=MEMBER_EXPIRED; profile snapshot and another user snapshot exist |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: GET /api/users/profile to capture the original profile; PUT /api/users/profile with the FullName/Phone fields in TestData; GET again and compare with another user snapshot; bearer actor from Preconditions. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: name-1-char: Actor=MEMBER_EXPIRED — FullName 1 char]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture values: Actor=MEMBER_EXPIRED; profile snapshot and another user snapshot exist; case input: FullName 1 char; request/action: GET /api/users/profile to capture the original profile; PUT /api/users/profile with the FullName/Phone fields in TestData; GET again and compare with another user snapshot; bearer actor from Preconditions |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 200. Đối chiếu response với đúng user/role/filter/page hoặc tổng ledger độc lập; không trả dữ liệu profile của user khác và không thay đổi record ngoài scope. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: 200 [Đối chiếu cho biến thể: name-1-char: Actor=MEMBER_EXPIRED — FullName 1 char] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: UsersController.GetProfile/UpdateProfile; UpdateProfileRequest; UserService.UpdateProfileAsync. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 28. ID-PROF-0028 — Đọc & cập nhật hồ sơ cá nhân (`/api/users/profile`) (name-100-char) [Actor=MEMBER_EXPIRED] — FullName 100 chars [ID-PROF-0028]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 28 |
| 2 | **ID/Mã kiểm thử** | ID-PROF-0028 |
| 3 | **Tên kiểm thử** | Đọc & cập nhật hồ sơ cá nhân (`/api/users/profile`) (name-100-char) [Actor=MEMBER_EXPIRED] — FullName 100 chars [ID-PROF-0028] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Profile read/update' khi 'name-100-char' bằng dữ liệu 'FullName 100 chars'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Actor=MEMBER_EXPIRED; profile snapshot and another user snapshot exist |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: GET /api/users/profile to capture the original profile; PUT /api/users/profile with the FullName/Phone fields in TestData; GET again and compare with another user snapshot; bearer actor from Preconditions. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: name-100-char: Actor=MEMBER_EXPIRED — FullName 100 chars]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture values: Actor=MEMBER_EXPIRED; profile snapshot and another user snapshot exist; case input: FullName 100 chars; request/action: GET /api/users/profile to capture the original profile; PUT /api/users/profile with the FullName/Phone fields in TestData; GET again and compare with another user snapshot; bearer actor from Preconditions |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 200. Đối chiếu response với đúng user/role/filter/page hoặc tổng ledger độc lập; không trả dữ liệu profile của user khác và không thay đổi record ngoài scope. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: 200 [Đối chiếu cho biến thể: name-100-char: Actor=MEMBER_EXPIRED — FullName 100 chars] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: UsersController.GetProfile/UpdateProfile; UpdateProfileRequest; UserService.UpdateProfileAsync. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 29. ID-PROF-0029 — Đọc & cập nhật hồ sơ cá nhân (`/api/users/profile`) (name-101-char) [Actor=MEMBER_EXPIRED] — FullName 101 chars [ID-PROF-0029]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 29 |
| 2 | **ID/Mã kiểm thử** | ID-PROF-0029 |
| 3 | **Tên kiểm thử** | Đọc & cập nhật hồ sơ cá nhân (`/api/users/profile`) (name-101-char) [Actor=MEMBER_EXPIRED] — FullName 101 chars [ID-PROF-0029] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Profile read/update' khi 'name-101-char' bằng dữ liệu 'FullName 101 chars'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Actor=MEMBER_EXPIRED; profile snapshot and another user snapshot exist |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: GET /api/users/profile to capture the original profile; PUT /api/users/profile with the FullName/Phone fields in TestData; GET again and compare with another user snapshot; bearer actor from Preconditions. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: name-101-char: Actor=MEMBER_EXPIRED — FullName 101 chars]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture values: Actor=MEMBER_EXPIRED; profile snapshot and another user snapshot exist; case input: FullName 101 chars; request/action: GET /api/users/profile to capture the original profile; PUT /api/users/profile with the FullName/Phone fields in TestData; GET again and compare with another user snapshot; bearer actor from Preconditions |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 400. Đối chiếu response với đúng user/role/filter/page hoặc tổng ledger độc lập; không trả dữ liệu profile của user khác và không thay đổi record ngoài scope. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: 400 [Đối chiếu cho biến thể: name-101-char: Actor=MEMBER_EXPIRED — FullName 101 chars] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: UsersController.GetProfile/UpdateProfile; UpdateProfileRequest; UserService.UpdateProfileAsync. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 30. ID-PROF-0030 — Đọc & cập nhật hồ sơ cá nhân (`/api/users/profile`) (unicode-name) [Actor=MEMBER_EXPIRED] — FullName Unicode [ID-PROF-0030]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 30 |
| 2 | **ID/Mã kiểm thử** | ID-PROF-0030 |
| 3 | **Tên kiểm thử** | Đọc & cập nhật hồ sơ cá nhân (`/api/users/profile`) (unicode-name) [Actor=MEMBER_EXPIRED] — FullName Unicode [ID-PROF-0030] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Profile read/update' khi 'unicode-name' bằng dữ liệu 'FullName Unicode'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Actor=MEMBER_EXPIRED; profile snapshot and another user snapshot exist |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: GET /api/users/profile to capture the original profile; PUT /api/users/profile with the FullName/Phone fields in TestData; GET again and compare with another user snapshot; bearer actor from Preconditions. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: unicode-name: Actor=MEMBER_EXPIRED — FullName Unicode]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture values: Actor=MEMBER_EXPIRED; profile snapshot and another user snapshot exist; case input: FullName Unicode; request/action: GET /api/users/profile to capture the original profile; PUT /api/users/profile with the FullName/Phone fields in TestData; GET again and compare with another user snapshot; bearer actor from Preconditions |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 200. Đối chiếu response với đúng user/role/filter/page hoặc tổng ledger độc lập; không trả dữ liệu profile của user khác và không thay đổi record ngoài scope. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: 200; text preserved and safely rendered by clients [Đối chiếu cho biến thể: unicode-name: Actor=MEMBER_EXPIRED — FullName Unicode] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: UsersController.GetProfile/UpdateProfile; UpdateProfileRequest; UserService.UpdateProfileAsync. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 31. ID-PROF-0031 — Đọc & cập nhật hồ sơ cá nhân (`/api/users/profile`) (phone-null) [Actor=MEMBER_EXPIRED] — Phone=null [ID-PROF-0031]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 31 |
| 2 | **ID/Mã kiểm thử** | ID-PROF-0031 |
| 3 | **Tên kiểm thử** | Đọc & cập nhật hồ sơ cá nhân (`/api/users/profile`) (phone-null) [Actor=MEMBER_EXPIRED] — Phone=null [ID-PROF-0031] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Profile read/update' khi 'phone-null' bằng dữ liệu 'Phone=null'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Actor=MEMBER_EXPIRED; profile snapshot and another user snapshot exist |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: GET /api/users/profile to capture the original profile; PUT /api/users/profile with the FullName/Phone fields in TestData; GET again and compare with another user snapshot; bearer actor from Preconditions. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: phone-null: Actor=MEMBER_EXPIRED — Phone=null]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture values: Actor=MEMBER_EXPIRED; profile snapshot and another user snapshot exist; case input: Phone=null; request/action: GET /api/users/profile to capture the original profile; PUT /api/users/profile with the FullName/Phone fields in TestData; GET again and compare with another user snapshot; bearer actor from Preconditions |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 200. Đối chiếu response với đúng user/role/filter/page hoặc tổng ledger độc lập; không trả dữ liệu profile của user khác và không thay đổi record ngoài scope. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: 200; phone null [Đối chiếu cho biến thể: phone-null: Actor=MEMBER_EXPIRED — Phone=null] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: UsersController.GetProfile/UpdateProfile; UpdateProfileRequest; UserService.UpdateProfileAsync. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 32. ID-PROF-0032 — Đọc & cập nhật hồ sơ cá nhân (`/api/users/profile`) (phone-empty) [Actor=MEMBER_EXPIRED] — Phone empty [ID-PROF-0032]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 32 |
| 2 | **ID/Mã kiểm thử** | ID-PROF-0032 |
| 3 | **Tên kiểm thử** | Đọc & cập nhật hồ sơ cá nhân (`/api/users/profile`) (phone-empty) [Actor=MEMBER_EXPIRED] — Phone empty [ID-PROF-0032] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Profile read/update' khi 'phone-empty' bằng dữ liệu 'Phone empty'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Actor=MEMBER_EXPIRED; profile snapshot and another user snapshot exist |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: GET /api/users/profile to capture the original profile; PUT /api/users/profile with the FullName/Phone fields in TestData; GET again and compare with another user snapshot; bearer actor from Preconditions. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: phone-empty: Actor=MEMBER_EXPIRED — Phone empty]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture values: Actor=MEMBER_EXPIRED; profile snapshot and another user snapshot exist; case input: Phone empty; request/action: GET /api/users/profile to capture the original profile; PUT /api/users/profile with the FullName/Phone fields in TestData; GET again and compare with another user snapshot; bearer actor from Preconditions |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 200. Đối chiếu response với đúng user/role/filter/page hoặc tổng ledger độc lập; không trả dữ liệu profile của user khác và không thay đổi record ngoài scope. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: 200 or validation per PhoneAttribute; capture actual [Đối chiếu cho biến thể: phone-empty: Actor=MEMBER_EXPIRED — Phone empty] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: UsersController.GetProfile/UpdateProfile; UpdateProfileRequest; UserService.UpdateProfileAsync. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 33. ID-PROF-0033 — Đọc & cập nhật hồ sơ cá nhân (`/api/users/profile`) (phone-valid) [Actor=MEMBER_EXPIRED] — Phone=+1-555-0100 [ID-PROF-0033]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 33 |
| 2 | **ID/Mã kiểm thử** | ID-PROF-0033 |
| 3 | **Tên kiểm thử** | Đọc & cập nhật hồ sơ cá nhân (`/api/users/profile`) (phone-valid) [Actor=MEMBER_EXPIRED] — Phone=+1-555-0100 [ID-PROF-0033] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Profile read/update' khi 'phone-valid' bằng dữ liệu 'Phone=+1-555-0100'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Actor=MEMBER_EXPIRED; profile snapshot and another user snapshot exist |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: GET /api/users/profile to capture the original profile; PUT /api/users/profile with the FullName/Phone fields in TestData; GET again and compare with another user snapshot; bearer actor from Preconditions. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: phone-valid: Actor=MEMBER_EXPIRED — Phone=+1-555-0100]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture values: Actor=MEMBER_EXPIRED; profile snapshot and another user snapshot exist; case input: Phone=+1-555-0100; request/action: GET /api/users/profile to capture the original profile; PUT /api/users/profile with the FullName/Phone fields in TestData; GET again and compare with another user snapshot; bearer actor from Preconditions |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 200. Đối chiếu response với đúng user/role/filter/page hoặc tổng ledger độc lập; không trả dữ liệu profile của user khác và không thay đổi record ngoài scope. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: 200 [Đối chiếu cho biến thể: phone-valid: Actor=MEMBER_EXPIRED — Phone=+1-555-0100] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: UsersController.GetProfile/UpdateProfile; UpdateProfileRequest; UserService.UpdateProfileAsync. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 34. ID-PROF-0034 — Đọc & cập nhật hồ sơ cá nhân (`/api/users/profile`) (phone-trim) [Actor=MEMBER_EXPIRED] — Phone outer spaces [ID-PROF-0034]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 34 |
| 2 | **ID/Mã kiểm thử** | ID-PROF-0034 |
| 3 | **Tên kiểm thử** | Đọc & cập nhật hồ sơ cá nhân (`/api/users/profile`) (phone-trim) [Actor=MEMBER_EXPIRED] — Phone outer spaces [ID-PROF-0034] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Profile read/update' khi 'phone-trim' bằng dữ liệu 'Phone outer spaces'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Actor=MEMBER_EXPIRED; profile snapshot and another user snapshot exist |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: GET /api/users/profile to capture the original profile; PUT /api/users/profile with the FullName/Phone fields in TestData; GET again and compare with another user snapshot; bearer actor from Preconditions. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: phone-trim: Actor=MEMBER_EXPIRED — Phone outer spaces]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture values: Actor=MEMBER_EXPIRED; profile snapshot and another user snapshot exist; case input: Phone outer spaces; request/action: GET /api/users/profile to capture the original profile; PUT /api/users/profile with the FullName/Phone fields in TestData; GET again and compare with another user snapshot; bearer actor from Preconditions |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 200. Đối chiếu response với đúng user/role/filter/page hoặc tổng ledger độc lập; không trả dữ liệu profile của user khác và không thay đổi record ngoài scope. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: 200; stored trim [Đối chiếu cho biến thể: phone-trim: Actor=MEMBER_EXPIRED — Phone outer spaces] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: UsersController.GetProfile/UpdateProfile; UpdateProfileRequest; UserService.UpdateProfileAsync. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 35. ID-PROF-0035 — Đọc & cập nhật hồ sơ cá nhân (`/api/users/profile`) (phone-malformed) [Actor=MEMBER_EXPIRED] — Phone=letters [ID-PROF-0035]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 35 |
| 2 | **ID/Mã kiểm thử** | ID-PROF-0035 |
| 3 | **Tên kiểm thử** | Đọc & cập nhật hồ sơ cá nhân (`/api/users/profile`) (phone-malformed) [Actor=MEMBER_EXPIRED] — Phone=letters [ID-PROF-0035] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Profile read/update' khi 'phone-malformed' bằng dữ liệu 'Phone=letters'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Actor=MEMBER_EXPIRED; profile snapshot and another user snapshot exist |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: GET /api/users/profile to capture the original profile; PUT /api/users/profile with the FullName/Phone fields in TestData; GET again and compare with another user snapshot; bearer actor from Preconditions. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: phone-malformed: Actor=MEMBER_EXPIRED — Phone=letters]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture values: Actor=MEMBER_EXPIRED; profile snapshot and another user snapshot exist; case input: Phone=letters; request/action: GET /api/users/profile to capture the original profile; PUT /api/users/profile with the FullName/Phone fields in TestData; GET again and compare with another user snapshot; bearer actor from Preconditions |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 400. Đối chiếu response với đúng user/role/filter/page hoặc tổng ledger độc lập; không trả dữ liệu profile của user khác và không thay đổi record ngoài scope. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: 400 [Đối chiếu cho biến thể: phone-malformed: Actor=MEMBER_EXPIRED — Phone=letters] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: UsersController.GetProfile/UpdateProfile; UpdateProfileRequest; UserService.UpdateProfileAsync. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 36. ID-PROF-0036 — Đọc & cập nhật hồ sơ cá nhân (`/api/users/profile`) (phone-20-char) [Actor=MEMBER_EXPIRED] — Phone length 20 [ID-PROF-0036]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 36 |
| 2 | **ID/Mã kiểm thử** | ID-PROF-0036 |
| 3 | **Tên kiểm thử** | Đọc & cập nhật hồ sơ cá nhân (`/api/users/profile`) (phone-20-char) [Actor=MEMBER_EXPIRED] — Phone length 20 [ID-PROF-0036] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Profile read/update' khi 'phone-20-char' bằng dữ liệu 'Phone length 20'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Actor=MEMBER_EXPIRED; profile snapshot and another user snapshot exist |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: GET /api/users/profile to capture the original profile; PUT /api/users/profile with the FullName/Phone fields in TestData; GET again and compare with another user snapshot; bearer actor from Preconditions. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: phone-20-char: Actor=MEMBER_EXPIRED — Phone length 20]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture values: Actor=MEMBER_EXPIRED; profile snapshot and another user snapshot exist; case input: Phone length 20; request/action: GET /api/users/profile to capture the original profile; PUT /api/users/profile with the FullName/Phone fields in TestData; GET again and compare with another user snapshot; bearer actor from Preconditions |
| 8 | **Kết quả mong đợi** | Xác nhận phản hồi HTTP và trạng thái giao dịch khớp chính xác hợp đồng nguồn. Đối chiếu response với đúng user/role/filter/page hoặc tổng ledger độc lập; không trả dữ liệu profile của user khác và không thay đổi record ngoài scope. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: passes length if PhoneAttribute accepts [Đối chiếu cho biến thể: phone-20-char: Actor=MEMBER_EXPIRED — Phone length 20] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: UsersController.GetProfile/UpdateProfile; UpdateProfileRequest; UserService.UpdateProfileAsync. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 37. ID-PROF-0037 — Đọc & cập nhật hồ sơ cá nhân (`/api/users/profile`) (phone-21-char) [Actor=MEMBER_EXPIRED] — Phone length 21 [ID-PROF-0037]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 37 |
| 2 | **ID/Mã kiểm thử** | ID-PROF-0037 |
| 3 | **Tên kiểm thử** | Đọc & cập nhật hồ sơ cá nhân (`/api/users/profile`) (phone-21-char) [Actor=MEMBER_EXPIRED] — Phone length 21 [ID-PROF-0037] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Profile read/update' khi 'phone-21-char' bằng dữ liệu 'Phone length 21'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Actor=MEMBER_EXPIRED; profile snapshot and another user snapshot exist |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: GET /api/users/profile to capture the original profile; PUT /api/users/profile with the FullName/Phone fields in TestData; GET again and compare with another user snapshot; bearer actor from Preconditions. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: phone-21-char: Actor=MEMBER_EXPIRED — Phone length 21]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture values: Actor=MEMBER_EXPIRED; profile snapshot and another user snapshot exist; case input: Phone length 21; request/action: GET /api/users/profile to capture the original profile; PUT /api/users/profile with the FullName/Phone fields in TestData; GET again and compare with another user snapshot; bearer actor from Preconditions |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 400. Đối chiếu response với đúng user/role/filter/page hoặc tổng ledger độc lập; không trả dữ liệu profile của user khác và không thay đổi record ngoài scope. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: 400 [Đối chiếu cho biến thể: phone-21-char: Actor=MEMBER_EXPIRED — Phone length 21] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: UsersController.GetProfile/UpdateProfile; UpdateProfileRequest; UserService.UpdateProfileAsync. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 38. ID-PROF-0038 — Đọc & cập nhật hồ sơ cá nhân (`/api/users/profile`) (email-overpost) [Actor=MEMBER_EXPIRED] — extra email field [ID-PROF-0038]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 38 |
| 2 | **ID/Mã kiểm thử** | ID-PROF-0038 |
| 3 | **Tên kiểm thử** | Đọc & cập nhật hồ sơ cá nhân (`/api/users/profile`) (email-overpost) [Actor=MEMBER_EXPIRED] — extra email field [ID-PROF-0038] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Profile read/update' khi 'email-overpost' bằng dữ liệu 'extra email field'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Actor=MEMBER_EXPIRED; profile snapshot and another user snapshot exist |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: GET /api/users/profile to capture the original profile; PUT /api/users/profile with the FullName/Phone fields in TestData; GET again and compare with another user snapshot; bearer actor from Preconditions. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: email-overpost: Actor=MEMBER_EXPIRED — extra email field]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture values: Actor=MEMBER_EXPIRED; profile snapshot and another user snapshot exist; case input: extra email field; request/action: GET /api/users/profile to capture the original profile; PUT /api/users/profile with the FullName/Phone fields in TestData; GET again and compare with another user snapshot; bearer actor from Preconditions |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 200. Đối chiếu response với đúng user/role/filter/page hoặc tổng ledger độc lập; không trả dữ liệu profile của user khác và không thay đổi record ngoài scope. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: 200; email unchanged [Đối chiếu cho biến thể: email-overpost: Actor=MEMBER_EXPIRED — extra email field] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: UsersController.GetProfile/UpdateProfile; UpdateProfileRequest; UserService.UpdateProfileAsync. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 39. ID-PROF-0039 — Đọc & cập nhật hồ sơ cá nhân (`/api/users/profile`) (role-overpost) [Actor=MEMBER_EXPIRED] — extra role=ADMIN [ID-PROF-0039]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 39 |
| 2 | **ID/Mã kiểm thử** | ID-PROF-0039 |
| 3 | **Tên kiểm thử** | Đọc & cập nhật hồ sơ cá nhân (`/api/users/profile`) (role-overpost) [Actor=MEMBER_EXPIRED] — extra role=ADMIN [ID-PROF-0039] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Profile read/update' khi 'role-overpost' bằng dữ liệu 'extra role=ADMIN'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Actor=MEMBER_EXPIRED; profile snapshot and another user snapshot exist |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: GET /api/users/profile to capture the original profile; PUT /api/users/profile with the FullName/Phone fields in TestData; GET again and compare with another user snapshot; bearer actor from Preconditions. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: role-overpost: Actor=MEMBER_EXPIRED — extra role=ADMIN]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture values: Actor=MEMBER_EXPIRED; profile snapshot and another user snapshot exist; case input: extra role=ADMIN; request/action: GET /api/users/profile to capture the original profile; PUT /api/users/profile with the FullName/Phone fields in TestData; GET again and compare with another user snapshot; bearer actor from Preconditions |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 200. Đối chiếu response với đúng user/role/filter/page hoặc tổng ledger độc lập; không trả dữ liệu profile của user khác và không thay đổi record ngoài scope. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: 200; role unchanged [Đối chiếu cho biến thể: role-overpost: Actor=MEMBER_EXPIRED — extra role=ADMIN] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: UsersController.GetProfile/UpdateProfile; UpdateProfileRequest; UserService.UpdateProfileAsync. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 40. ID-PROF-0040 — Đọc & cập nhật hồ sơ cá nhân (`/api/users/profile`) (user-subscription-overpost) [Actor=MEMBER_EXPIRED] — extra userId/SubscriptionEnd [ID-PROF-0040]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 40 |
| 2 | **ID/Mã kiểm thử** | ID-PROF-0040 |
| 3 | **Tên kiểm thử** | Đọc & cập nhật hồ sơ cá nhân (`/api/users/profile`) (user-subscription-overpost) [Actor=MEMBER_EXPIRED] — extra userId/SubscriptionEnd [ID-PROF-0040] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Profile read/update' khi 'user-subscription-overpost' bằng dữ liệu 'extra userId/SubscriptionEnd'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Actor=MEMBER_EXPIRED; profile snapshot and another user snapshot exist |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: GET /api/users/profile to capture the original profile; PUT /api/users/profile with the FullName/Phone fields in TestData; GET again and compare with another user snapshot; bearer actor from Preconditions. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: user-subscription-overpost: Actor=MEMBER_EXPIRED — extra userId/SubscriptionEnd]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture values: Actor=MEMBER_EXPIRED; profile snapshot and another user snapshot exist; case input: extra userId/SubscriptionEnd; request/action: GET /api/users/profile to capture the original profile; PUT /api/users/profile with the FullName/Phone fields in TestData; GET again and compare with another user snapshot; bearer actor from Preconditions |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 200. Đối chiếu response với đúng user/role/filter/page hoặc tổng ledger độc lập; không trả dữ liệu profile của user khác và không thay đổi record ngoài scope. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: 200; actor identity/subscription unchanged [Đối chiếu cho biến thể: user-subscription-overpost: Actor=MEMBER_EXPIRED — extra userId/SubscriptionEnd] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: UsersController.GetProfile/UpdateProfile; UpdateProfileRequest; UserService.UpdateProfileAsync. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 41. ID-PROF-0041 — Đọc & cập nhật hồ sơ cá nhân (`/api/users/profile`) (valid-update) [Actor=CHEF] — FullName=New QA Name; Phone=+1-555-0100 [ID-PROF-0041]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 41 |
| 2 | **ID/Mã kiểm thử** | ID-PROF-0041 |
| 3 | **Tên kiểm thử** | Đọc & cập nhật hồ sơ cá nhân (`/api/users/profile`) (valid-update) [Actor=CHEF] — FullName=New QA Name; Phone=+1-555-0100 [ID-PROF-0041] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Profile read/update' khi 'valid-update' bằng dữ liệu 'FullName=New QA Name; Phone=+1-555-0100'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Actor=CHEF; profile snapshot and another user snapshot exist |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: GET /api/users/profile to capture the original profile; PUT /api/users/profile with the FullName/Phone fields in TestData; GET again and compare with another user snapshot; bearer actor from Preconditions. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: valid-update: Actor=CHEF — FullName=New QA Name; Phone=+1-555-0100]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture values: Actor=CHEF; profile snapshot and another user snapshot exist; case input: FullName=New QA Name; Phone=+1-555-0100; request/action: GET /api/users/profile to capture the original profile; PUT /api/users/profile with the FullName/Phone fields in TestData; GET again and compare with another user snapshot; bearer actor from Preconditions |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 200. Đối chiếu response với đúng user/role/filter/page hoặc tổng ledger độc lập; không trả dữ liệu profile của user khác và không thay đổi record ngoài scope. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: 200; only actor FullName/Phone updated [Đối chiếu cho biến thể: valid-update: Actor=CHEF — FullName=New QA Name; Phone=+1-555-0100] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: UsersController.GetProfile/UpdateProfile; UpdateProfileRequest; UserService.UpdateProfileAsync. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 42. ID-PROF-0042 — Đọc & cập nhật hồ sơ cá nhân (`/api/users/profile`) (trim-name) [Actor=CHEF] — FullName has outer spaces [ID-PROF-0042]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 42 |
| 2 | **ID/Mã kiểm thử** | ID-PROF-0042 |
| 3 | **Tên kiểm thử** | Đọc & cập nhật hồ sơ cá nhân (`/api/users/profile`) (trim-name) [Actor=CHEF] — FullName has outer spaces [ID-PROF-0042] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Profile read/update' khi 'trim-name' bằng dữ liệu 'FullName has outer spaces'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Actor=CHEF; profile snapshot and another user snapshot exist |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: GET /api/users/profile to capture the original profile; PUT /api/users/profile with the FullName/Phone fields in TestData; GET again and compare with another user snapshot; bearer actor from Preconditions. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: trim-name: Actor=CHEF — FullName has outer spaces]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture values: Actor=CHEF; profile snapshot and another user snapshot exist; case input: FullName has outer spaces; request/action: GET /api/users/profile to capture the original profile; PUT /api/users/profile with the FullName/Phone fields in TestData; GET again and compare with another user snapshot; bearer actor from Preconditions |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 200. Đối chiếu response với đúng user/role/filter/page hoặc tổng ledger độc lập; không trả dữ liệu profile của user khác và không thay đổi record ngoài scope. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: 200; stored FullName trimmed [Đối chiếu cho biến thể: trim-name: Actor=CHEF — FullName has outer spaces] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: UsersController.GetProfile/UpdateProfile; UpdateProfileRequest; UserService.UpdateProfileAsync. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 43. ID-PROF-0043 — Đọc & cập nhật hồ sơ cá nhân (`/api/users/profile`) (missing-name) [Actor=CHEF] — omit FullName [ID-PROF-0043]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 43 |
| 2 | **ID/Mã kiểm thử** | ID-PROF-0043 |
| 3 | **Tên kiểm thử** | Đọc & cập nhật hồ sơ cá nhân (`/api/users/profile`) (missing-name) [Actor=CHEF] — omit FullName [ID-PROF-0043] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Profile read/update' khi 'missing-name' bằng dữ liệu 'omit FullName'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Actor=CHEF; profile snapshot and another user snapshot exist |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: GET /api/users/profile to capture the original profile; PUT /api/users/profile with the FullName/Phone fields in TestData; GET again and compare with another user snapshot; bearer actor from Preconditions. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: missing-name: Actor=CHEF — omit FullName]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture values: Actor=CHEF; profile snapshot and another user snapshot exist; case input: omit FullName; request/action: GET /api/users/profile to capture the original profile; PUT /api/users/profile with the FullName/Phone fields in TestData; GET again and compare with another user snapshot; bearer actor from Preconditions |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 400. Đối chiếu response với đúng user/role/filter/page hoặc tổng ledger độc lập; không trả dữ liệu profile của user khác và không thay đổi record ngoài scope. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: 400; no DB change [Đối chiếu cho biến thể: missing-name: Actor=CHEF — omit FullName] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: UsersController.GetProfile/UpdateProfile; UpdateProfileRequest; UserService.UpdateProfileAsync. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 44. ID-PROF-0044 — Đọc & cập nhật hồ sơ cá nhân (`/api/users/profile`) (null-name) [Actor=CHEF] — FullName=null [ID-PROF-0044]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 44 |
| 2 | **ID/Mã kiểm thử** | ID-PROF-0044 |
| 3 | **Tên kiểm thử** | Đọc & cập nhật hồ sơ cá nhân (`/api/users/profile`) (null-name) [Actor=CHEF] — FullName=null [ID-PROF-0044] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Profile read/update' khi 'null-name' bằng dữ liệu 'FullName=null'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Actor=CHEF; profile snapshot and another user snapshot exist |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: GET /api/users/profile to capture the original profile; PUT /api/users/profile with the FullName/Phone fields in TestData; GET again and compare with another user snapshot; bearer actor from Preconditions. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: null-name: Actor=CHEF — FullName=null]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture values: Actor=CHEF; profile snapshot and another user snapshot exist; case input: FullName=null; request/action: GET /api/users/profile to capture the original profile; PUT /api/users/profile with the FullName/Phone fields in TestData; GET again and compare with another user snapshot; bearer actor from Preconditions |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 400. Đối chiếu response với đúng user/role/filter/page hoặc tổng ledger độc lập; không trả dữ liệu profile của user khác và không thay đổi record ngoài scope. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: 400 [Đối chiếu cho biến thể: null-name: Actor=CHEF — FullName=null] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: UsersController.GetProfile/UpdateProfile; UpdateProfileRequest; UserService.UpdateProfileAsync. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 45. ID-PROF-0045 — Đọc & cập nhật hồ sơ cá nhân (`/api/users/profile`) (empty-name) [Actor=CHEF] — FullName empty [ID-PROF-0045]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 45 |
| 2 | **ID/Mã kiểm thử** | ID-PROF-0045 |
| 3 | **Tên kiểm thử** | Đọc & cập nhật hồ sơ cá nhân (`/api/users/profile`) (empty-name) [Actor=CHEF] — FullName empty [ID-PROF-0045] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Profile read/update' khi 'empty-name' bằng dữ liệu 'FullName empty'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Actor=CHEF; profile snapshot and another user snapshot exist |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: GET /api/users/profile to capture the original profile; PUT /api/users/profile with the FullName/Phone fields in TestData; GET again and compare with another user snapshot; bearer actor from Preconditions. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: empty-name: Actor=CHEF — FullName empty]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture values: Actor=CHEF; profile snapshot and another user snapshot exist; case input: FullName empty; request/action: GET /api/users/profile to capture the original profile; PUT /api/users/profile with the FullName/Phone fields in TestData; GET again and compare with another user snapshot; bearer actor from Preconditions |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 400. Đối chiếu response với đúng user/role/filter/page hoặc tổng ledger độc lập; không trả dữ liệu profile của user khác và không thay đổi record ngoài scope. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: 400 [Đối chiếu cho biến thể: empty-name: Actor=CHEF — FullName empty] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: UsersController.GetProfile/UpdateProfile; UpdateProfileRequest; UserService.UpdateProfileAsync. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 46. ID-PROF-0046 — Đọc & cập nhật hồ sơ cá nhân (`/api/users/profile`) (whitespace-name) [Actor=CHEF] — FullName spaces [ID-PROF-0046]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 46 |
| 2 | **ID/Mã kiểm thử** | ID-PROF-0046 |
| 3 | **Tên kiểm thử** | Đọc & cập nhật hồ sơ cá nhân (`/api/users/profile`) (whitespace-name) [Actor=CHEF] — FullName spaces [ID-PROF-0046] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Profile read/update' khi 'whitespace-name' bằng dữ liệu 'FullName spaces'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Actor=CHEF; profile snapshot and another user snapshot exist |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: GET /api/users/profile to capture the original profile; PUT /api/users/profile with the FullName/Phone fields in TestData; GET again and compare with another user snapshot; bearer actor from Preconditions. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: whitespace-name: Actor=CHEF — FullName spaces]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture values: Actor=CHEF; profile snapshot and another user snapshot exist; case input: FullName spaces; request/action: GET /api/users/profile to capture the original profile; PUT /api/users/profile with the FullName/Phone fields in TestData; GET again and compare with another user snapshot; bearer actor from Preconditions |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 400. Đối chiếu response với đúng user/role/filter/page hoặc tổng ledger độc lập; không trả dữ liệu profile của user khác và không thay đổi record ngoài scope. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: 400 [Đối chiếu cho biến thể: whitespace-name: Actor=CHEF — FullName spaces] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: UsersController.GetProfile/UpdateProfile; UpdateProfileRequest; UserService.UpdateProfileAsync. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 47. ID-PROF-0047 — Đọc & cập nhật hồ sơ cá nhân (`/api/users/profile`) (name-1-char) [Actor=CHEF] — FullName 1 char [ID-PROF-0047]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 47 |
| 2 | **ID/Mã kiểm thử** | ID-PROF-0047 |
| 3 | **Tên kiểm thử** | Đọc & cập nhật hồ sơ cá nhân (`/api/users/profile`) (name-1-char) [Actor=CHEF] — FullName 1 char [ID-PROF-0047] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Profile read/update' khi 'name-1-char' bằng dữ liệu 'FullName 1 char'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Actor=CHEF; profile snapshot and another user snapshot exist |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: GET /api/users/profile to capture the original profile; PUT /api/users/profile with the FullName/Phone fields in TestData; GET again and compare with another user snapshot; bearer actor from Preconditions. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: name-1-char: Actor=CHEF — FullName 1 char]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture values: Actor=CHEF; profile snapshot and another user snapshot exist; case input: FullName 1 char; request/action: GET /api/users/profile to capture the original profile; PUT /api/users/profile with the FullName/Phone fields in TestData; GET again and compare with another user snapshot; bearer actor from Preconditions |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 200. Đối chiếu response với đúng user/role/filter/page hoặc tổng ledger độc lập; không trả dữ liệu profile của user khác và không thay đổi record ngoài scope. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: 200 [Đối chiếu cho biến thể: name-1-char: Actor=CHEF — FullName 1 char] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: UsersController.GetProfile/UpdateProfile; UpdateProfileRequest; UserService.UpdateProfileAsync. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 48. ID-PROF-0048 — Đọc & cập nhật hồ sơ cá nhân (`/api/users/profile`) (name-100-char) [Actor=CHEF] — FullName 100 chars [ID-PROF-0048]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 48 |
| 2 | **ID/Mã kiểm thử** | ID-PROF-0048 |
| 3 | **Tên kiểm thử** | Đọc & cập nhật hồ sơ cá nhân (`/api/users/profile`) (name-100-char) [Actor=CHEF] — FullName 100 chars [ID-PROF-0048] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Profile read/update' khi 'name-100-char' bằng dữ liệu 'FullName 100 chars'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Actor=CHEF; profile snapshot and another user snapshot exist |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: GET /api/users/profile to capture the original profile; PUT /api/users/profile with the FullName/Phone fields in TestData; GET again and compare with another user snapshot; bearer actor from Preconditions. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: name-100-char: Actor=CHEF — FullName 100 chars]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture values: Actor=CHEF; profile snapshot and another user snapshot exist; case input: FullName 100 chars; request/action: GET /api/users/profile to capture the original profile; PUT /api/users/profile with the FullName/Phone fields in TestData; GET again and compare with another user snapshot; bearer actor from Preconditions |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 200. Đối chiếu response với đúng user/role/filter/page hoặc tổng ledger độc lập; không trả dữ liệu profile của user khác và không thay đổi record ngoài scope. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: 200 [Đối chiếu cho biến thể: name-100-char: Actor=CHEF — FullName 100 chars] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: UsersController.GetProfile/UpdateProfile; UpdateProfileRequest; UserService.UpdateProfileAsync. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 49. ID-PROF-0049 — Đọc & cập nhật hồ sơ cá nhân (`/api/users/profile`) (name-101-char) [Actor=CHEF] — FullName 101 chars [ID-PROF-0049]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 49 |
| 2 | **ID/Mã kiểm thử** | ID-PROF-0049 |
| 3 | **Tên kiểm thử** | Đọc & cập nhật hồ sơ cá nhân (`/api/users/profile`) (name-101-char) [Actor=CHEF] — FullName 101 chars [ID-PROF-0049] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Profile read/update' khi 'name-101-char' bằng dữ liệu 'FullName 101 chars'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Actor=CHEF; profile snapshot and another user snapshot exist |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: GET /api/users/profile to capture the original profile; PUT /api/users/profile with the FullName/Phone fields in TestData; GET again and compare with another user snapshot; bearer actor from Preconditions. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: name-101-char: Actor=CHEF — FullName 101 chars]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture values: Actor=CHEF; profile snapshot and another user snapshot exist; case input: FullName 101 chars; request/action: GET /api/users/profile to capture the original profile; PUT /api/users/profile with the FullName/Phone fields in TestData; GET again and compare with another user snapshot; bearer actor from Preconditions |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 400. Đối chiếu response với đúng user/role/filter/page hoặc tổng ledger độc lập; không trả dữ liệu profile của user khác và không thay đổi record ngoài scope. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: 400 [Đối chiếu cho biến thể: name-101-char: Actor=CHEF — FullName 101 chars] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: UsersController.GetProfile/UpdateProfile; UpdateProfileRequest; UserService.UpdateProfileAsync. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 50. ID-PROF-0050 — Đọc & cập nhật hồ sơ cá nhân (`/api/users/profile`) (unicode-name) [Actor=CHEF] — FullName Unicode [ID-PROF-0050]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 50 |
| 2 | **ID/Mã kiểm thử** | ID-PROF-0050 |
| 3 | **Tên kiểm thử** | Đọc & cập nhật hồ sơ cá nhân (`/api/users/profile`) (unicode-name) [Actor=CHEF] — FullName Unicode [ID-PROF-0050] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Profile read/update' khi 'unicode-name' bằng dữ liệu 'FullName Unicode'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Actor=CHEF; profile snapshot and another user snapshot exist |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: GET /api/users/profile to capture the original profile; PUT /api/users/profile with the FullName/Phone fields in TestData; GET again and compare with another user snapshot; bearer actor from Preconditions. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: unicode-name: Actor=CHEF — FullName Unicode]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture values: Actor=CHEF; profile snapshot and another user snapshot exist; case input: FullName Unicode; request/action: GET /api/users/profile to capture the original profile; PUT /api/users/profile with the FullName/Phone fields in TestData; GET again and compare with another user snapshot; bearer actor from Preconditions |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 200. Đối chiếu response với đúng user/role/filter/page hoặc tổng ledger độc lập; không trả dữ liệu profile của user khác và không thay đổi record ngoài scope. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: 200; text preserved and safely rendered by clients [Đối chiếu cho biến thể: unicode-name: Actor=CHEF — FullName Unicode] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: UsersController.GetProfile/UpdateProfile; UpdateProfileRequest; UserService.UpdateProfileAsync. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 51. ID-PROF-0051 — Đọc & cập nhật hồ sơ cá nhân (`/api/users/profile`) (phone-null) [Actor=CHEF] — Phone=null [ID-PROF-0051]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 51 |
| 2 | **ID/Mã kiểm thử** | ID-PROF-0051 |
| 3 | **Tên kiểm thử** | Đọc & cập nhật hồ sơ cá nhân (`/api/users/profile`) (phone-null) [Actor=CHEF] — Phone=null [ID-PROF-0051] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Profile read/update' khi 'phone-null' bằng dữ liệu 'Phone=null'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Actor=CHEF; profile snapshot and another user snapshot exist |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: GET /api/users/profile to capture the original profile; PUT /api/users/profile with the FullName/Phone fields in TestData; GET again and compare with another user snapshot; bearer actor from Preconditions. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: phone-null: Actor=CHEF — Phone=null]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture values: Actor=CHEF; profile snapshot and another user snapshot exist; case input: Phone=null; request/action: GET /api/users/profile to capture the original profile; PUT /api/users/profile with the FullName/Phone fields in TestData; GET again and compare with another user snapshot; bearer actor from Preconditions |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 200. Đối chiếu response với đúng user/role/filter/page hoặc tổng ledger độc lập; không trả dữ liệu profile của user khác và không thay đổi record ngoài scope. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: 200; phone null [Đối chiếu cho biến thể: phone-null: Actor=CHEF — Phone=null] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: UsersController.GetProfile/UpdateProfile; UpdateProfileRequest; UserService.UpdateProfileAsync. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 52. ID-PROF-0052 — Đọc & cập nhật hồ sơ cá nhân (`/api/users/profile`) (phone-empty) [Actor=CHEF] — Phone empty [ID-PROF-0052]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 52 |
| 2 | **ID/Mã kiểm thử** | ID-PROF-0052 |
| 3 | **Tên kiểm thử** | Đọc & cập nhật hồ sơ cá nhân (`/api/users/profile`) (phone-empty) [Actor=CHEF] — Phone empty [ID-PROF-0052] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Profile read/update' khi 'phone-empty' bằng dữ liệu 'Phone empty'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Actor=CHEF; profile snapshot and another user snapshot exist |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: GET /api/users/profile to capture the original profile; PUT /api/users/profile with the FullName/Phone fields in TestData; GET again and compare with another user snapshot; bearer actor from Preconditions. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: phone-empty: Actor=CHEF — Phone empty]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture values: Actor=CHEF; profile snapshot and another user snapshot exist; case input: Phone empty; request/action: GET /api/users/profile to capture the original profile; PUT /api/users/profile with the FullName/Phone fields in TestData; GET again and compare with another user snapshot; bearer actor from Preconditions |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 200. Đối chiếu response với đúng user/role/filter/page hoặc tổng ledger độc lập; không trả dữ liệu profile của user khác và không thay đổi record ngoài scope. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: 200 or validation per PhoneAttribute; capture actual [Đối chiếu cho biến thể: phone-empty: Actor=CHEF — Phone empty] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: UsersController.GetProfile/UpdateProfile; UpdateProfileRequest; UserService.UpdateProfileAsync. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 53. ID-PROF-0053 — Đọc & cập nhật hồ sơ cá nhân (`/api/users/profile`) (phone-valid) [Actor=CHEF] — Phone=+1-555-0100 [ID-PROF-0053]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 53 |
| 2 | **ID/Mã kiểm thử** | ID-PROF-0053 |
| 3 | **Tên kiểm thử** | Đọc & cập nhật hồ sơ cá nhân (`/api/users/profile`) (phone-valid) [Actor=CHEF] — Phone=+1-555-0100 [ID-PROF-0053] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Profile read/update' khi 'phone-valid' bằng dữ liệu 'Phone=+1-555-0100'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Actor=CHEF; profile snapshot and another user snapshot exist |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: GET /api/users/profile to capture the original profile; PUT /api/users/profile with the FullName/Phone fields in TestData; GET again and compare with another user snapshot; bearer actor from Preconditions. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: phone-valid: Actor=CHEF — Phone=+1-555-0100]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture values: Actor=CHEF; profile snapshot and another user snapshot exist; case input: Phone=+1-555-0100; request/action: GET /api/users/profile to capture the original profile; PUT /api/users/profile with the FullName/Phone fields in TestData; GET again and compare with another user snapshot; bearer actor from Preconditions |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 200. Đối chiếu response với đúng user/role/filter/page hoặc tổng ledger độc lập; không trả dữ liệu profile của user khác và không thay đổi record ngoài scope. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: 200 [Đối chiếu cho biến thể: phone-valid: Actor=CHEF — Phone=+1-555-0100] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: UsersController.GetProfile/UpdateProfile; UpdateProfileRequest; UserService.UpdateProfileAsync. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 54. ID-PROF-0054 — Đọc & cập nhật hồ sơ cá nhân (`/api/users/profile`) (phone-trim) [Actor=CHEF] — Phone outer spaces [ID-PROF-0054]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 54 |
| 2 | **ID/Mã kiểm thử** | ID-PROF-0054 |
| 3 | **Tên kiểm thử** | Đọc & cập nhật hồ sơ cá nhân (`/api/users/profile`) (phone-trim) [Actor=CHEF] — Phone outer spaces [ID-PROF-0054] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Profile read/update' khi 'phone-trim' bằng dữ liệu 'Phone outer spaces'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Actor=CHEF; profile snapshot and another user snapshot exist |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: GET /api/users/profile to capture the original profile; PUT /api/users/profile with the FullName/Phone fields in TestData; GET again and compare with another user snapshot; bearer actor from Preconditions. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: phone-trim: Actor=CHEF — Phone outer spaces]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture values: Actor=CHEF; profile snapshot and another user snapshot exist; case input: Phone outer spaces; request/action: GET /api/users/profile to capture the original profile; PUT /api/users/profile with the FullName/Phone fields in TestData; GET again and compare with another user snapshot; bearer actor from Preconditions |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 200. Đối chiếu response với đúng user/role/filter/page hoặc tổng ledger độc lập; không trả dữ liệu profile của user khác và không thay đổi record ngoài scope. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: 200; stored trim [Đối chiếu cho biến thể: phone-trim: Actor=CHEF — Phone outer spaces] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: UsersController.GetProfile/UpdateProfile; UpdateProfileRequest; UserService.UpdateProfileAsync. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 55. ID-PROF-0055 — Đọc & cập nhật hồ sơ cá nhân (`/api/users/profile`) (phone-malformed) [Actor=CHEF] — Phone=letters [ID-PROF-0055]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 55 |
| 2 | **ID/Mã kiểm thử** | ID-PROF-0055 |
| 3 | **Tên kiểm thử** | Đọc & cập nhật hồ sơ cá nhân (`/api/users/profile`) (phone-malformed) [Actor=CHEF] — Phone=letters [ID-PROF-0055] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Profile read/update' khi 'phone-malformed' bằng dữ liệu 'Phone=letters'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Actor=CHEF; profile snapshot and another user snapshot exist |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: GET /api/users/profile to capture the original profile; PUT /api/users/profile with the FullName/Phone fields in TestData; GET again and compare with another user snapshot; bearer actor from Preconditions. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: phone-malformed: Actor=CHEF — Phone=letters]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture values: Actor=CHEF; profile snapshot and another user snapshot exist; case input: Phone=letters; request/action: GET /api/users/profile to capture the original profile; PUT /api/users/profile with the FullName/Phone fields in TestData; GET again and compare with another user snapshot; bearer actor from Preconditions |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 400. Đối chiếu response với đúng user/role/filter/page hoặc tổng ledger độc lập; không trả dữ liệu profile của user khác và không thay đổi record ngoài scope. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: 400 [Đối chiếu cho biến thể: phone-malformed: Actor=CHEF — Phone=letters] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: UsersController.GetProfile/UpdateProfile; UpdateProfileRequest; UserService.UpdateProfileAsync. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 56. ID-PROF-0056 — Đọc & cập nhật hồ sơ cá nhân (`/api/users/profile`) (phone-20-char) [Actor=CHEF] — Phone length 20 [ID-PROF-0056]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 56 |
| 2 | **ID/Mã kiểm thử** | ID-PROF-0056 |
| 3 | **Tên kiểm thử** | Đọc & cập nhật hồ sơ cá nhân (`/api/users/profile`) (phone-20-char) [Actor=CHEF] — Phone length 20 [ID-PROF-0056] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Profile read/update' khi 'phone-20-char' bằng dữ liệu 'Phone length 20'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Actor=CHEF; profile snapshot and another user snapshot exist |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: GET /api/users/profile to capture the original profile; PUT /api/users/profile with the FullName/Phone fields in TestData; GET again and compare with another user snapshot; bearer actor from Preconditions. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: phone-20-char: Actor=CHEF — Phone length 20]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture values: Actor=CHEF; profile snapshot and another user snapshot exist; case input: Phone length 20; request/action: GET /api/users/profile to capture the original profile; PUT /api/users/profile with the FullName/Phone fields in TestData; GET again and compare with another user snapshot; bearer actor from Preconditions |
| 8 | **Kết quả mong đợi** | Xác nhận phản hồi HTTP và trạng thái giao dịch khớp chính xác hợp đồng nguồn. Đối chiếu response với đúng user/role/filter/page hoặc tổng ledger độc lập; không trả dữ liệu profile của user khác và không thay đổi record ngoài scope. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: passes length if PhoneAttribute accepts [Đối chiếu cho biến thể: phone-20-char: Actor=CHEF — Phone length 20] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: UsersController.GetProfile/UpdateProfile; UpdateProfileRequest; UserService.UpdateProfileAsync. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 57. ID-PROF-0057 — Đọc & cập nhật hồ sơ cá nhân (`/api/users/profile`) (phone-21-char) [Actor=CHEF] — Phone length 21 [ID-PROF-0057]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 57 |
| 2 | **ID/Mã kiểm thử** | ID-PROF-0057 |
| 3 | **Tên kiểm thử** | Đọc & cập nhật hồ sơ cá nhân (`/api/users/profile`) (phone-21-char) [Actor=CHEF] — Phone length 21 [ID-PROF-0057] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Profile read/update' khi 'phone-21-char' bằng dữ liệu 'Phone length 21'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Actor=CHEF; profile snapshot and another user snapshot exist |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: GET /api/users/profile to capture the original profile; PUT /api/users/profile with the FullName/Phone fields in TestData; GET again and compare with another user snapshot; bearer actor from Preconditions. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: phone-21-char: Actor=CHEF — Phone length 21]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture values: Actor=CHEF; profile snapshot and another user snapshot exist; case input: Phone length 21; request/action: GET /api/users/profile to capture the original profile; PUT /api/users/profile with the FullName/Phone fields in TestData; GET again and compare with another user snapshot; bearer actor from Preconditions |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 400. Đối chiếu response với đúng user/role/filter/page hoặc tổng ledger độc lập; không trả dữ liệu profile của user khác và không thay đổi record ngoài scope. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: 400 [Đối chiếu cho biến thể: phone-21-char: Actor=CHEF — Phone length 21] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: UsersController.GetProfile/UpdateProfile; UpdateProfileRequest; UserService.UpdateProfileAsync. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 58. ID-PROF-0058 — Đọc & cập nhật hồ sơ cá nhân (`/api/users/profile`) (email-overpost) [Actor=CHEF] — extra email field [ID-PROF-0058]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 58 |
| 2 | **ID/Mã kiểm thử** | ID-PROF-0058 |
| 3 | **Tên kiểm thử** | Đọc & cập nhật hồ sơ cá nhân (`/api/users/profile`) (email-overpost) [Actor=CHEF] — extra email field [ID-PROF-0058] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Profile read/update' khi 'email-overpost' bằng dữ liệu 'extra email field'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Actor=CHEF; profile snapshot and another user snapshot exist |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: GET /api/users/profile to capture the original profile; PUT /api/users/profile with the FullName/Phone fields in TestData; GET again and compare with another user snapshot; bearer actor from Preconditions. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: email-overpost: Actor=CHEF — extra email field]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture values: Actor=CHEF; profile snapshot and another user snapshot exist; case input: extra email field; request/action: GET /api/users/profile to capture the original profile; PUT /api/users/profile with the FullName/Phone fields in TestData; GET again and compare with another user snapshot; bearer actor from Preconditions |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 200. Đối chiếu response với đúng user/role/filter/page hoặc tổng ledger độc lập; không trả dữ liệu profile của user khác và không thay đổi record ngoài scope. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: 200; email unchanged [Đối chiếu cho biến thể: email-overpost: Actor=CHEF — extra email field] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: UsersController.GetProfile/UpdateProfile; UpdateProfileRequest; UserService.UpdateProfileAsync. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 59. ID-PROF-0059 — Đọc & cập nhật hồ sơ cá nhân (`/api/users/profile`) (role-overpost) [Actor=CHEF] — extra role=ADMIN [ID-PROF-0059]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 59 |
| 2 | **ID/Mã kiểm thử** | ID-PROF-0059 |
| 3 | **Tên kiểm thử** | Đọc & cập nhật hồ sơ cá nhân (`/api/users/profile`) (role-overpost) [Actor=CHEF] — extra role=ADMIN [ID-PROF-0059] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Profile read/update' khi 'role-overpost' bằng dữ liệu 'extra role=ADMIN'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Actor=CHEF; profile snapshot and another user snapshot exist |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: GET /api/users/profile to capture the original profile; PUT /api/users/profile with the FullName/Phone fields in TestData; GET again and compare with another user snapshot; bearer actor from Preconditions. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: role-overpost: Actor=CHEF — extra role=ADMIN]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture values: Actor=CHEF; profile snapshot and another user snapshot exist; case input: extra role=ADMIN; request/action: GET /api/users/profile to capture the original profile; PUT /api/users/profile with the FullName/Phone fields in TestData; GET again and compare with another user snapshot; bearer actor from Preconditions |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 200. Đối chiếu response với đúng user/role/filter/page hoặc tổng ledger độc lập; không trả dữ liệu profile của user khác và không thay đổi record ngoài scope. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: 200; role unchanged [Đối chiếu cho biến thể: role-overpost: Actor=CHEF — extra role=ADMIN] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: UsersController.GetProfile/UpdateProfile; UpdateProfileRequest; UserService.UpdateProfileAsync. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 60. ID-PROF-0060 — Đọc & cập nhật hồ sơ cá nhân (`/api/users/profile`) (user-subscription-overpost) [Actor=CHEF] — extra userId/SubscriptionEnd [ID-PROF-0060]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 60 |
| 2 | **ID/Mã kiểm thử** | ID-PROF-0060 |
| 3 | **Tên kiểm thử** | Đọc & cập nhật hồ sơ cá nhân (`/api/users/profile`) (user-subscription-overpost) [Actor=CHEF] — extra userId/SubscriptionEnd [ID-PROF-0060] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Profile read/update' khi 'user-subscription-overpost' bằng dữ liệu 'extra userId/SubscriptionEnd'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Actor=CHEF; profile snapshot and another user snapshot exist |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: GET /api/users/profile to capture the original profile; PUT /api/users/profile with the FullName/Phone fields in TestData; GET again and compare with another user snapshot; bearer actor from Preconditions. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: user-subscription-overpost: Actor=CHEF — extra userId/SubscriptionEnd]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture values: Actor=CHEF; profile snapshot and another user snapshot exist; case input: extra userId/SubscriptionEnd; request/action: GET /api/users/profile to capture the original profile; PUT /api/users/profile with the FullName/Phone fields in TestData; GET again and compare with another user snapshot; bearer actor from Preconditions |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 200. Đối chiếu response với đúng user/role/filter/page hoặc tổng ledger độc lập; không trả dữ liệu profile của user khác và không thay đổi record ngoài scope. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: 200; actor identity/subscription unchanged [Đối chiếu cho biến thể: user-subscription-overpost: Actor=CHEF — extra userId/SubscriptionEnd] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: UsersController.GetProfile/UpdateProfile; UpdateProfileRequest; UserService.UpdateProfileAsync. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 61. ID-PROF-0061 — Đọc & cập nhật hồ sơ cá nhân (`/api/users/profile`) (valid-update) [Actor=ADMIN] — FullName=New QA Name; Phone=+1-555-0100 [ID-PROF-0061]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 61 |
| 2 | **ID/Mã kiểm thử** | ID-PROF-0061 |
| 3 | **Tên kiểm thử** | Đọc & cập nhật hồ sơ cá nhân (`/api/users/profile`) (valid-update) [Actor=ADMIN] — FullName=New QA Name; Phone=+1-555-0100 [ID-PROF-0061] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Profile read/update' khi 'valid-update' bằng dữ liệu 'FullName=New QA Name; Phone=+1-555-0100'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Actor=ADMIN; profile snapshot and another user snapshot exist |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: GET /api/users/profile to capture the original profile; PUT /api/users/profile with the FullName/Phone fields in TestData; GET again and compare with another user snapshot; bearer actor from Preconditions. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: valid-update: Actor=ADMIN — FullName=New QA Name; Phone=+1-555-0100]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture values: Actor=ADMIN; profile snapshot and another user snapshot exist; case input: FullName=New QA Name; Phone=+1-555-0100; request/action: GET /api/users/profile to capture the original profile; PUT /api/users/profile with the FullName/Phone fields in TestData; GET again and compare with another user snapshot; bearer actor from Preconditions |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 200. Đối chiếu response với đúng user/role/filter/page hoặc tổng ledger độc lập; không trả dữ liệu profile của user khác và không thay đổi record ngoài scope. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: 200; only actor FullName/Phone updated [Đối chiếu cho biến thể: valid-update: Actor=ADMIN — FullName=New QA Name; Phone=+1-555-0100] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: UsersController.GetProfile/UpdateProfile; UpdateProfileRequest; UserService.UpdateProfileAsync. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 62. ID-PROF-0062 — Đọc & cập nhật hồ sơ cá nhân (`/api/users/profile`) (trim-name) [Actor=ADMIN] — FullName has outer spaces [ID-PROF-0062]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 62 |
| 2 | **ID/Mã kiểm thử** | ID-PROF-0062 |
| 3 | **Tên kiểm thử** | Đọc & cập nhật hồ sơ cá nhân (`/api/users/profile`) (trim-name) [Actor=ADMIN] — FullName has outer spaces [ID-PROF-0062] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Profile read/update' khi 'trim-name' bằng dữ liệu 'FullName has outer spaces'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Actor=ADMIN; profile snapshot and another user snapshot exist |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: GET /api/users/profile to capture the original profile; PUT /api/users/profile with the FullName/Phone fields in TestData; GET again and compare with another user snapshot; bearer actor from Preconditions. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: trim-name: Actor=ADMIN — FullName has outer spaces]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture values: Actor=ADMIN; profile snapshot and another user snapshot exist; case input: FullName has outer spaces; request/action: GET /api/users/profile to capture the original profile; PUT /api/users/profile with the FullName/Phone fields in TestData; GET again and compare with another user snapshot; bearer actor from Preconditions |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 200. Đối chiếu response với đúng user/role/filter/page hoặc tổng ledger độc lập; không trả dữ liệu profile của user khác và không thay đổi record ngoài scope. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: 200; stored FullName trimmed [Đối chiếu cho biến thể: trim-name: Actor=ADMIN — FullName has outer spaces] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: UsersController.GetProfile/UpdateProfile; UpdateProfileRequest; UserService.UpdateProfileAsync. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 63. ID-PROF-0063 — Đọc & cập nhật hồ sơ cá nhân (`/api/users/profile`) (missing-name) [Actor=ADMIN] — omit FullName [ID-PROF-0063]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 63 |
| 2 | **ID/Mã kiểm thử** | ID-PROF-0063 |
| 3 | **Tên kiểm thử** | Đọc & cập nhật hồ sơ cá nhân (`/api/users/profile`) (missing-name) [Actor=ADMIN] — omit FullName [ID-PROF-0063] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Profile read/update' khi 'missing-name' bằng dữ liệu 'omit FullName'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Actor=ADMIN; profile snapshot and another user snapshot exist |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: GET /api/users/profile to capture the original profile; PUT /api/users/profile with the FullName/Phone fields in TestData; GET again and compare with another user snapshot; bearer actor from Preconditions. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: missing-name: Actor=ADMIN — omit FullName]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture values: Actor=ADMIN; profile snapshot and another user snapshot exist; case input: omit FullName; request/action: GET /api/users/profile to capture the original profile; PUT /api/users/profile with the FullName/Phone fields in TestData; GET again and compare with another user snapshot; bearer actor from Preconditions |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 400. Đối chiếu response với đúng user/role/filter/page hoặc tổng ledger độc lập; không trả dữ liệu profile của user khác và không thay đổi record ngoài scope. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: 400; no DB change [Đối chiếu cho biến thể: missing-name: Actor=ADMIN — omit FullName] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: UsersController.GetProfile/UpdateProfile; UpdateProfileRequest; UserService.UpdateProfileAsync. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 64. ID-PROF-0064 — Đọc & cập nhật hồ sơ cá nhân (`/api/users/profile`) (null-name) [Actor=ADMIN] — FullName=null [ID-PROF-0064]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 64 |
| 2 | **ID/Mã kiểm thử** | ID-PROF-0064 |
| 3 | **Tên kiểm thử** | Đọc & cập nhật hồ sơ cá nhân (`/api/users/profile`) (null-name) [Actor=ADMIN] — FullName=null [ID-PROF-0064] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Profile read/update' khi 'null-name' bằng dữ liệu 'FullName=null'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Actor=ADMIN; profile snapshot and another user snapshot exist |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: GET /api/users/profile to capture the original profile; PUT /api/users/profile with the FullName/Phone fields in TestData; GET again and compare with another user snapshot; bearer actor from Preconditions. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: null-name: Actor=ADMIN — FullName=null]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture values: Actor=ADMIN; profile snapshot and another user snapshot exist; case input: FullName=null; request/action: GET /api/users/profile to capture the original profile; PUT /api/users/profile with the FullName/Phone fields in TestData; GET again and compare with another user snapshot; bearer actor from Preconditions |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 400. Đối chiếu response với đúng user/role/filter/page hoặc tổng ledger độc lập; không trả dữ liệu profile của user khác và không thay đổi record ngoài scope. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: 400 [Đối chiếu cho biến thể: null-name: Actor=ADMIN — FullName=null] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: UsersController.GetProfile/UpdateProfile; UpdateProfileRequest; UserService.UpdateProfileAsync. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 65. ID-PROF-0065 — Đọc & cập nhật hồ sơ cá nhân (`/api/users/profile`) (empty-name) [Actor=ADMIN] — FullName empty [ID-PROF-0065]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 65 |
| 2 | **ID/Mã kiểm thử** | ID-PROF-0065 |
| 3 | **Tên kiểm thử** | Đọc & cập nhật hồ sơ cá nhân (`/api/users/profile`) (empty-name) [Actor=ADMIN] — FullName empty [ID-PROF-0065] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Profile read/update' khi 'empty-name' bằng dữ liệu 'FullName empty'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Actor=ADMIN; profile snapshot and another user snapshot exist |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: GET /api/users/profile to capture the original profile; PUT /api/users/profile with the FullName/Phone fields in TestData; GET again and compare with another user snapshot; bearer actor from Preconditions. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: empty-name: Actor=ADMIN — FullName empty]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture values: Actor=ADMIN; profile snapshot and another user snapshot exist; case input: FullName empty; request/action: GET /api/users/profile to capture the original profile; PUT /api/users/profile with the FullName/Phone fields in TestData; GET again and compare with another user snapshot; bearer actor from Preconditions |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 400. Đối chiếu response với đúng user/role/filter/page hoặc tổng ledger độc lập; không trả dữ liệu profile của user khác và không thay đổi record ngoài scope. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: 400 [Đối chiếu cho biến thể: empty-name: Actor=ADMIN — FullName empty] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: UsersController.GetProfile/UpdateProfile; UpdateProfileRequest; UserService.UpdateProfileAsync. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 66. ID-PROF-0066 — Đọc & cập nhật hồ sơ cá nhân (`/api/users/profile`) (whitespace-name) [Actor=ADMIN] — FullName spaces [ID-PROF-0066]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 66 |
| 2 | **ID/Mã kiểm thử** | ID-PROF-0066 |
| 3 | **Tên kiểm thử** | Đọc & cập nhật hồ sơ cá nhân (`/api/users/profile`) (whitespace-name) [Actor=ADMIN] — FullName spaces [ID-PROF-0066] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Profile read/update' khi 'whitespace-name' bằng dữ liệu 'FullName spaces'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Actor=ADMIN; profile snapshot and another user snapshot exist |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: GET /api/users/profile to capture the original profile; PUT /api/users/profile with the FullName/Phone fields in TestData; GET again and compare with another user snapshot; bearer actor from Preconditions. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: whitespace-name: Actor=ADMIN — FullName spaces]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture values: Actor=ADMIN; profile snapshot and another user snapshot exist; case input: FullName spaces; request/action: GET /api/users/profile to capture the original profile; PUT /api/users/profile with the FullName/Phone fields in TestData; GET again and compare with another user snapshot; bearer actor from Preconditions |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 400. Đối chiếu response với đúng user/role/filter/page hoặc tổng ledger độc lập; không trả dữ liệu profile của user khác và không thay đổi record ngoài scope. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: 400 [Đối chiếu cho biến thể: whitespace-name: Actor=ADMIN — FullName spaces] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: UsersController.GetProfile/UpdateProfile; UpdateProfileRequest; UserService.UpdateProfileAsync. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 67. ID-PROF-0067 — Đọc & cập nhật hồ sơ cá nhân (`/api/users/profile`) (name-1-char) [Actor=ADMIN] — FullName 1 char [ID-PROF-0067]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 67 |
| 2 | **ID/Mã kiểm thử** | ID-PROF-0067 |
| 3 | **Tên kiểm thử** | Đọc & cập nhật hồ sơ cá nhân (`/api/users/profile`) (name-1-char) [Actor=ADMIN] — FullName 1 char [ID-PROF-0067] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Profile read/update' khi 'name-1-char' bằng dữ liệu 'FullName 1 char'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Actor=ADMIN; profile snapshot and another user snapshot exist |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: GET /api/users/profile to capture the original profile; PUT /api/users/profile with the FullName/Phone fields in TestData; GET again and compare with another user snapshot; bearer actor from Preconditions. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: name-1-char: Actor=ADMIN — FullName 1 char]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture values: Actor=ADMIN; profile snapshot and another user snapshot exist; case input: FullName 1 char; request/action: GET /api/users/profile to capture the original profile; PUT /api/users/profile with the FullName/Phone fields in TestData; GET again and compare with another user snapshot; bearer actor from Preconditions |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 200. Đối chiếu response với đúng user/role/filter/page hoặc tổng ledger độc lập; không trả dữ liệu profile của user khác và không thay đổi record ngoài scope. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: 200 [Đối chiếu cho biến thể: name-1-char: Actor=ADMIN — FullName 1 char] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: UsersController.GetProfile/UpdateProfile; UpdateProfileRequest; UserService.UpdateProfileAsync. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 68. ID-PROF-0068 — Đọc & cập nhật hồ sơ cá nhân (`/api/users/profile`) (name-100-char) [Actor=ADMIN] — FullName 100 chars [ID-PROF-0068]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 68 |
| 2 | **ID/Mã kiểm thử** | ID-PROF-0068 |
| 3 | **Tên kiểm thử** | Đọc & cập nhật hồ sơ cá nhân (`/api/users/profile`) (name-100-char) [Actor=ADMIN] — FullName 100 chars [ID-PROF-0068] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Profile read/update' khi 'name-100-char' bằng dữ liệu 'FullName 100 chars'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Actor=ADMIN; profile snapshot and another user snapshot exist |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: GET /api/users/profile to capture the original profile; PUT /api/users/profile with the FullName/Phone fields in TestData; GET again and compare with another user snapshot; bearer actor from Preconditions. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: name-100-char: Actor=ADMIN — FullName 100 chars]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture values: Actor=ADMIN; profile snapshot and another user snapshot exist; case input: FullName 100 chars; request/action: GET /api/users/profile to capture the original profile; PUT /api/users/profile with the FullName/Phone fields in TestData; GET again and compare with another user snapshot; bearer actor from Preconditions |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 200. Đối chiếu response với đúng user/role/filter/page hoặc tổng ledger độc lập; không trả dữ liệu profile của user khác và không thay đổi record ngoài scope. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: 200 [Đối chiếu cho biến thể: name-100-char: Actor=ADMIN — FullName 100 chars] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: UsersController.GetProfile/UpdateProfile; UpdateProfileRequest; UserService.UpdateProfileAsync. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 69. ID-PROF-0069 — Đọc & cập nhật hồ sơ cá nhân (`/api/users/profile`) (name-101-char) [Actor=ADMIN] — FullName 101 chars [ID-PROF-0069]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 69 |
| 2 | **ID/Mã kiểm thử** | ID-PROF-0069 |
| 3 | **Tên kiểm thử** | Đọc & cập nhật hồ sơ cá nhân (`/api/users/profile`) (name-101-char) [Actor=ADMIN] — FullName 101 chars [ID-PROF-0069] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Profile read/update' khi 'name-101-char' bằng dữ liệu 'FullName 101 chars'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Actor=ADMIN; profile snapshot and another user snapshot exist |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: GET /api/users/profile to capture the original profile; PUT /api/users/profile with the FullName/Phone fields in TestData; GET again and compare with another user snapshot; bearer actor from Preconditions. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: name-101-char: Actor=ADMIN — FullName 101 chars]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture values: Actor=ADMIN; profile snapshot and another user snapshot exist; case input: FullName 101 chars; request/action: GET /api/users/profile to capture the original profile; PUT /api/users/profile with the FullName/Phone fields in TestData; GET again and compare with another user snapshot; bearer actor from Preconditions |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 400. Đối chiếu response với đúng user/role/filter/page hoặc tổng ledger độc lập; không trả dữ liệu profile của user khác và không thay đổi record ngoài scope. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: 400 [Đối chiếu cho biến thể: name-101-char: Actor=ADMIN — FullName 101 chars] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: UsersController.GetProfile/UpdateProfile; UpdateProfileRequest; UserService.UpdateProfileAsync. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 70. ID-PROF-0070 — Đọc & cập nhật hồ sơ cá nhân (`/api/users/profile`) (unicode-name) [Actor=ADMIN] — FullName Unicode [ID-PROF-0070]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 70 |
| 2 | **ID/Mã kiểm thử** | ID-PROF-0070 |
| 3 | **Tên kiểm thử** | Đọc & cập nhật hồ sơ cá nhân (`/api/users/profile`) (unicode-name) [Actor=ADMIN] — FullName Unicode [ID-PROF-0070] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Profile read/update' khi 'unicode-name' bằng dữ liệu 'FullName Unicode'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Actor=ADMIN; profile snapshot and another user snapshot exist |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: GET /api/users/profile to capture the original profile; PUT /api/users/profile with the FullName/Phone fields in TestData; GET again and compare with another user snapshot; bearer actor from Preconditions. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: unicode-name: Actor=ADMIN — FullName Unicode]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture values: Actor=ADMIN; profile snapshot and another user snapshot exist; case input: FullName Unicode; request/action: GET /api/users/profile to capture the original profile; PUT /api/users/profile with the FullName/Phone fields in TestData; GET again and compare with another user snapshot; bearer actor from Preconditions |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 200. Đối chiếu response với đúng user/role/filter/page hoặc tổng ledger độc lập; không trả dữ liệu profile của user khác và không thay đổi record ngoài scope. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: 200; text preserved and safely rendered by clients [Đối chiếu cho biến thể: unicode-name: Actor=ADMIN — FullName Unicode] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: UsersController.GetProfile/UpdateProfile; UpdateProfileRequest; UserService.UpdateProfileAsync. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 71. ID-PROF-0071 — Đọc & cập nhật hồ sơ cá nhân (`/api/users/profile`) (phone-null) [Actor=ADMIN] — Phone=null [ID-PROF-0071]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 71 |
| 2 | **ID/Mã kiểm thử** | ID-PROF-0071 |
| 3 | **Tên kiểm thử** | Đọc & cập nhật hồ sơ cá nhân (`/api/users/profile`) (phone-null) [Actor=ADMIN] — Phone=null [ID-PROF-0071] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Profile read/update' khi 'phone-null' bằng dữ liệu 'Phone=null'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Actor=ADMIN; profile snapshot and another user snapshot exist |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: GET /api/users/profile to capture the original profile; PUT /api/users/profile with the FullName/Phone fields in TestData; GET again and compare with another user snapshot; bearer actor from Preconditions. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: phone-null: Actor=ADMIN — Phone=null]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture values: Actor=ADMIN; profile snapshot and another user snapshot exist; case input: Phone=null; request/action: GET /api/users/profile to capture the original profile; PUT /api/users/profile with the FullName/Phone fields in TestData; GET again and compare with another user snapshot; bearer actor from Preconditions |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 200. Đối chiếu response với đúng user/role/filter/page hoặc tổng ledger độc lập; không trả dữ liệu profile của user khác và không thay đổi record ngoài scope. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: 200; phone null [Đối chiếu cho biến thể: phone-null: Actor=ADMIN — Phone=null] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: UsersController.GetProfile/UpdateProfile; UpdateProfileRequest; UserService.UpdateProfileAsync. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 72. ID-PROF-0072 — Đọc & cập nhật hồ sơ cá nhân (`/api/users/profile`) (phone-empty) [Actor=ADMIN] — Phone empty [ID-PROF-0072]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 72 |
| 2 | **ID/Mã kiểm thử** | ID-PROF-0072 |
| 3 | **Tên kiểm thử** | Đọc & cập nhật hồ sơ cá nhân (`/api/users/profile`) (phone-empty) [Actor=ADMIN] — Phone empty [ID-PROF-0072] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Profile read/update' khi 'phone-empty' bằng dữ liệu 'Phone empty'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Actor=ADMIN; profile snapshot and another user snapshot exist |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: GET /api/users/profile to capture the original profile; PUT /api/users/profile with the FullName/Phone fields in TestData; GET again and compare with another user snapshot; bearer actor from Preconditions. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: phone-empty: Actor=ADMIN — Phone empty]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture values: Actor=ADMIN; profile snapshot and another user snapshot exist; case input: Phone empty; request/action: GET /api/users/profile to capture the original profile; PUT /api/users/profile with the FullName/Phone fields in TestData; GET again and compare with another user snapshot; bearer actor from Preconditions |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 200. Đối chiếu response với đúng user/role/filter/page hoặc tổng ledger độc lập; không trả dữ liệu profile của user khác và không thay đổi record ngoài scope. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: 200 or validation per PhoneAttribute; capture actual [Đối chiếu cho biến thể: phone-empty: Actor=ADMIN — Phone empty] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: UsersController.GetProfile/UpdateProfile; UpdateProfileRequest; UserService.UpdateProfileAsync. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 73. ID-PROF-0073 — Đọc & cập nhật hồ sơ cá nhân (`/api/users/profile`) (phone-valid) [Actor=ADMIN] — Phone=+1-555-0100 [ID-PROF-0073]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 73 |
| 2 | **ID/Mã kiểm thử** | ID-PROF-0073 |
| 3 | **Tên kiểm thử** | Đọc & cập nhật hồ sơ cá nhân (`/api/users/profile`) (phone-valid) [Actor=ADMIN] — Phone=+1-555-0100 [ID-PROF-0073] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Profile read/update' khi 'phone-valid' bằng dữ liệu 'Phone=+1-555-0100'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Actor=ADMIN; profile snapshot and another user snapshot exist |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: GET /api/users/profile to capture the original profile; PUT /api/users/profile with the FullName/Phone fields in TestData; GET again and compare with another user snapshot; bearer actor from Preconditions. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: phone-valid: Actor=ADMIN — Phone=+1-555-0100]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture values: Actor=ADMIN; profile snapshot and another user snapshot exist; case input: Phone=+1-555-0100; request/action: GET /api/users/profile to capture the original profile; PUT /api/users/profile with the FullName/Phone fields in TestData; GET again and compare with another user snapshot; bearer actor from Preconditions |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 200. Đối chiếu response với đúng user/role/filter/page hoặc tổng ledger độc lập; không trả dữ liệu profile của user khác và không thay đổi record ngoài scope. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: 200 [Đối chiếu cho biến thể: phone-valid: Actor=ADMIN — Phone=+1-555-0100] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: UsersController.GetProfile/UpdateProfile; UpdateProfileRequest; UserService.UpdateProfileAsync. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 74. ID-PROF-0074 — Đọc & cập nhật hồ sơ cá nhân (`/api/users/profile`) (phone-trim) [Actor=ADMIN] — Phone outer spaces [ID-PROF-0074]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 74 |
| 2 | **ID/Mã kiểm thử** | ID-PROF-0074 |
| 3 | **Tên kiểm thử** | Đọc & cập nhật hồ sơ cá nhân (`/api/users/profile`) (phone-trim) [Actor=ADMIN] — Phone outer spaces [ID-PROF-0074] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Profile read/update' khi 'phone-trim' bằng dữ liệu 'Phone outer spaces'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Actor=ADMIN; profile snapshot and another user snapshot exist |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: GET /api/users/profile to capture the original profile; PUT /api/users/profile with the FullName/Phone fields in TestData; GET again and compare with another user snapshot; bearer actor from Preconditions. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: phone-trim: Actor=ADMIN — Phone outer spaces]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture values: Actor=ADMIN; profile snapshot and another user snapshot exist; case input: Phone outer spaces; request/action: GET /api/users/profile to capture the original profile; PUT /api/users/profile with the FullName/Phone fields in TestData; GET again and compare with another user snapshot; bearer actor from Preconditions |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 200. Đối chiếu response với đúng user/role/filter/page hoặc tổng ledger độc lập; không trả dữ liệu profile của user khác và không thay đổi record ngoài scope. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: 200; stored trim [Đối chiếu cho biến thể: phone-trim: Actor=ADMIN — Phone outer spaces] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: UsersController.GetProfile/UpdateProfile; UpdateProfileRequest; UserService.UpdateProfileAsync. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 75. ID-PROF-0075 — Đọc & cập nhật hồ sơ cá nhân (`/api/users/profile`) (phone-malformed) [Actor=ADMIN] — Phone=letters [ID-PROF-0075]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 75 |
| 2 | **ID/Mã kiểm thử** | ID-PROF-0075 |
| 3 | **Tên kiểm thử** | Đọc & cập nhật hồ sơ cá nhân (`/api/users/profile`) (phone-malformed) [Actor=ADMIN] — Phone=letters [ID-PROF-0075] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Profile read/update' khi 'phone-malformed' bằng dữ liệu 'Phone=letters'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Actor=ADMIN; profile snapshot and another user snapshot exist |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: GET /api/users/profile to capture the original profile; PUT /api/users/profile with the FullName/Phone fields in TestData; GET again and compare with another user snapshot; bearer actor from Preconditions. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: phone-malformed: Actor=ADMIN — Phone=letters]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture values: Actor=ADMIN; profile snapshot and another user snapshot exist; case input: Phone=letters; request/action: GET /api/users/profile to capture the original profile; PUT /api/users/profile with the FullName/Phone fields in TestData; GET again and compare with another user snapshot; bearer actor from Preconditions |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 400. Đối chiếu response với đúng user/role/filter/page hoặc tổng ledger độc lập; không trả dữ liệu profile của user khác và không thay đổi record ngoài scope. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: 400 [Đối chiếu cho biến thể: phone-malformed: Actor=ADMIN — Phone=letters] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: UsersController.GetProfile/UpdateProfile; UpdateProfileRequest; UserService.UpdateProfileAsync. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 76. ID-PROF-0076 — Đọc & cập nhật hồ sơ cá nhân (`/api/users/profile`) (phone-20-char) [Actor=ADMIN] — Phone length 20 [ID-PROF-0076]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 76 |
| 2 | **ID/Mã kiểm thử** | ID-PROF-0076 |
| 3 | **Tên kiểm thử** | Đọc & cập nhật hồ sơ cá nhân (`/api/users/profile`) (phone-20-char) [Actor=ADMIN] — Phone length 20 [ID-PROF-0076] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Profile read/update' khi 'phone-20-char' bằng dữ liệu 'Phone length 20'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Actor=ADMIN; profile snapshot and another user snapshot exist |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: GET /api/users/profile to capture the original profile; PUT /api/users/profile with the FullName/Phone fields in TestData; GET again and compare with another user snapshot; bearer actor from Preconditions. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: phone-20-char: Actor=ADMIN — Phone length 20]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture values: Actor=ADMIN; profile snapshot and another user snapshot exist; case input: Phone length 20; request/action: GET /api/users/profile to capture the original profile; PUT /api/users/profile with the FullName/Phone fields in TestData; GET again and compare with another user snapshot; bearer actor from Preconditions |
| 8 | **Kết quả mong đợi** | Xác nhận phản hồi HTTP và trạng thái giao dịch khớp chính xác hợp đồng nguồn. Đối chiếu response với đúng user/role/filter/page hoặc tổng ledger độc lập; không trả dữ liệu profile của user khác và không thay đổi record ngoài scope. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: passes length if PhoneAttribute accepts [Đối chiếu cho biến thể: phone-20-char: Actor=ADMIN — Phone length 20] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: UsersController.GetProfile/UpdateProfile; UpdateProfileRequest; UserService.UpdateProfileAsync. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 77. ID-PROF-0077 — Đọc & cập nhật hồ sơ cá nhân (`/api/users/profile`) (phone-21-char) [Actor=ADMIN] — Phone length 21 [ID-PROF-0077]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 77 |
| 2 | **ID/Mã kiểm thử** | ID-PROF-0077 |
| 3 | **Tên kiểm thử** | Đọc & cập nhật hồ sơ cá nhân (`/api/users/profile`) (phone-21-char) [Actor=ADMIN] — Phone length 21 [ID-PROF-0077] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Profile read/update' khi 'phone-21-char' bằng dữ liệu 'Phone length 21'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Actor=ADMIN; profile snapshot and another user snapshot exist |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: GET /api/users/profile to capture the original profile; PUT /api/users/profile with the FullName/Phone fields in TestData; GET again and compare with another user snapshot; bearer actor from Preconditions. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: phone-21-char: Actor=ADMIN — Phone length 21]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture values: Actor=ADMIN; profile snapshot and another user snapshot exist; case input: Phone length 21; request/action: GET /api/users/profile to capture the original profile; PUT /api/users/profile with the FullName/Phone fields in TestData; GET again and compare with another user snapshot; bearer actor from Preconditions |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 400. Đối chiếu response với đúng user/role/filter/page hoặc tổng ledger độc lập; không trả dữ liệu profile của user khác và không thay đổi record ngoài scope. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: 400 [Đối chiếu cho biến thể: phone-21-char: Actor=ADMIN — Phone length 21] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: UsersController.GetProfile/UpdateProfile; UpdateProfileRequest; UserService.UpdateProfileAsync. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 78. ID-PROF-0078 — Đọc & cập nhật hồ sơ cá nhân (`/api/users/profile`) (email-overpost) [Actor=ADMIN] — extra email field [ID-PROF-0078]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 78 |
| 2 | **ID/Mã kiểm thử** | ID-PROF-0078 |
| 3 | **Tên kiểm thử** | Đọc & cập nhật hồ sơ cá nhân (`/api/users/profile`) (email-overpost) [Actor=ADMIN] — extra email field [ID-PROF-0078] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Profile read/update' khi 'email-overpost' bằng dữ liệu 'extra email field'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Actor=ADMIN; profile snapshot and another user snapshot exist |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: GET /api/users/profile to capture the original profile; PUT /api/users/profile with the FullName/Phone fields in TestData; GET again and compare with another user snapshot; bearer actor from Preconditions. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: email-overpost: Actor=ADMIN — extra email field]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture values: Actor=ADMIN; profile snapshot and another user snapshot exist; case input: extra email field; request/action: GET /api/users/profile to capture the original profile; PUT /api/users/profile with the FullName/Phone fields in TestData; GET again and compare with another user snapshot; bearer actor from Preconditions |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 200. Đối chiếu response với đúng user/role/filter/page hoặc tổng ledger độc lập; không trả dữ liệu profile của user khác và không thay đổi record ngoài scope. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: 200; email unchanged [Đối chiếu cho biến thể: email-overpost: Actor=ADMIN — extra email field] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: UsersController.GetProfile/UpdateProfile; UpdateProfileRequest; UserService.UpdateProfileAsync. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 79. ID-PROF-0079 — Đọc & cập nhật hồ sơ cá nhân (`/api/users/profile`) (role-overpost) [Actor=ADMIN] — extra role=ADMIN [ID-PROF-0079]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 79 |
| 2 | **ID/Mã kiểm thử** | ID-PROF-0079 |
| 3 | **Tên kiểm thử** | Đọc & cập nhật hồ sơ cá nhân (`/api/users/profile`) (role-overpost) [Actor=ADMIN] — extra role=ADMIN [ID-PROF-0079] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Profile read/update' khi 'role-overpost' bằng dữ liệu 'extra role=ADMIN'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Actor=ADMIN; profile snapshot and another user snapshot exist |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: GET /api/users/profile to capture the original profile; PUT /api/users/profile with the FullName/Phone fields in TestData; GET again and compare with another user snapshot; bearer actor from Preconditions. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: role-overpost: Actor=ADMIN — extra role=ADMIN]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture values: Actor=ADMIN; profile snapshot and another user snapshot exist; case input: extra role=ADMIN; request/action: GET /api/users/profile to capture the original profile; PUT /api/users/profile with the FullName/Phone fields in TestData; GET again and compare with another user snapshot; bearer actor from Preconditions |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 200. Đối chiếu response với đúng user/role/filter/page hoặc tổng ledger độc lập; không trả dữ liệu profile của user khác và không thay đổi record ngoài scope. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: 200; role unchanged [Đối chiếu cho biến thể: role-overpost: Actor=ADMIN — extra role=ADMIN] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: UsersController.GetProfile/UpdateProfile; UpdateProfileRequest; UserService.UpdateProfileAsync. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 80. ID-PROF-0080 — Đọc & cập nhật hồ sơ cá nhân (`/api/users/profile`) (user-subscription-overpost) [Actor=ADMIN] — extra userId/SubscriptionEnd [ID-PROF-0080]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 80 |
| 2 | **ID/Mã kiểm thử** | ID-PROF-0080 |
| 3 | **Tên kiểm thử** | Đọc & cập nhật hồ sơ cá nhân (`/api/users/profile`) (user-subscription-overpost) [Actor=ADMIN] — extra userId/SubscriptionEnd [ID-PROF-0080] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Profile read/update' khi 'user-subscription-overpost' bằng dữ liệu 'extra userId/SubscriptionEnd'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Actor=ADMIN; profile snapshot and another user snapshot exist |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: GET /api/users/profile to capture the original profile; PUT /api/users/profile with the FullName/Phone fields in TestData; GET again and compare with another user snapshot; bearer actor from Preconditions. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: user-subscription-overpost: Actor=ADMIN — extra userId/SubscriptionEnd]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture values: Actor=ADMIN; profile snapshot and another user snapshot exist; case input: extra userId/SubscriptionEnd; request/action: GET /api/users/profile to capture the original profile; PUT /api/users/profile with the FullName/Phone fields in TestData; GET again and compare with another user snapshot; bearer actor from Preconditions |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 200. Đối chiếu response với đúng user/role/filter/page hoặc tổng ledger độc lập; không trả dữ liệu profile của user khác và không thay đổi record ngoài scope. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: 200; actor identity/subscription unchanged [Đối chiếu cho biến thể: user-subscription-overpost: Actor=ADMIN — extra userId/SubscriptionEnd] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: UsersController.GetProfile/UpdateProfile; UpdateProfileRequest; UserService.UpdateProfileAsync. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 81. ID-PROF-0081 — Đọc & cập nhật hồ sơ cá nhân (`/api/users/profile`) (valid-update) [Actor=MEMBER_OTHER] — FullName=New QA Name; Phone=+1-555-0100 [ID-PROF-0081]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 81 |
| 2 | **ID/Mã kiểm thử** | ID-PROF-0081 |
| 3 | **Tên kiểm thử** | Đọc & cập nhật hồ sơ cá nhân (`/api/users/profile`) (valid-update) [Actor=MEMBER_OTHER] — FullName=New QA Name; Phone=+1-555-0100 [ID-PROF-0081] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Profile read/update' khi 'valid-update' bằng dữ liệu 'FullName=New QA Name; Phone=+1-555-0100'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Actor=MEMBER_OTHER; profile snapshot and another user snapshot exist |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: GET /api/users/profile to capture the original profile; PUT /api/users/profile with the FullName/Phone fields in TestData; GET again and compare with another user snapshot; bearer actor from Preconditions. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: valid-update: Actor=MEMBER_OTHER — FullName=New QA Name; Phone=+1-555-0100]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture values: Actor=MEMBER_OTHER; profile snapshot and another user snapshot exist; case input: FullName=New QA Name; Phone=+1-555-0100; request/action: GET /api/users/profile to capture the original profile; PUT /api/users/profile with the FullName/Phone fields in TestData; GET again and compare with another user snapshot; bearer actor from Preconditions |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 200. Đối chiếu response với đúng user/role/filter/page hoặc tổng ledger độc lập; không trả dữ liệu profile của user khác và không thay đổi record ngoài scope. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: 200; only actor FullName/Phone updated [Đối chiếu cho biến thể: valid-update: Actor=MEMBER_OTHER — FullName=New QA Name; Phone=+1-555-0100] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: UsersController.GetProfile/UpdateProfile; UpdateProfileRequest; UserService.UpdateProfileAsync. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 82. ID-PROF-0082 — Đọc & cập nhật hồ sơ cá nhân (`/api/users/profile`) (trim-name) [Actor=MEMBER_OTHER] — FullName has outer spaces [ID-PROF-0082]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 82 |
| 2 | **ID/Mã kiểm thử** | ID-PROF-0082 |
| 3 | **Tên kiểm thử** | Đọc & cập nhật hồ sơ cá nhân (`/api/users/profile`) (trim-name) [Actor=MEMBER_OTHER] — FullName has outer spaces [ID-PROF-0082] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Profile read/update' khi 'trim-name' bằng dữ liệu 'FullName has outer spaces'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Actor=MEMBER_OTHER; profile snapshot and another user snapshot exist |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: GET /api/users/profile to capture the original profile; PUT /api/users/profile with the FullName/Phone fields in TestData; GET again and compare with another user snapshot; bearer actor from Preconditions. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: trim-name: Actor=MEMBER_OTHER — FullName has outer spaces]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture values: Actor=MEMBER_OTHER; profile snapshot and another user snapshot exist; case input: FullName has outer spaces; request/action: GET /api/users/profile to capture the original profile; PUT /api/users/profile with the FullName/Phone fields in TestData; GET again and compare with another user snapshot; bearer actor from Preconditions |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 200. Đối chiếu response với đúng user/role/filter/page hoặc tổng ledger độc lập; không trả dữ liệu profile của user khác và không thay đổi record ngoài scope. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: 200; stored FullName trimmed [Đối chiếu cho biến thể: trim-name: Actor=MEMBER_OTHER — FullName has outer spaces] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: UsersController.GetProfile/UpdateProfile; UpdateProfileRequest; UserService.UpdateProfileAsync. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 83. ID-PROF-0083 — Đọc & cập nhật hồ sơ cá nhân (`/api/users/profile`) (missing-name) [Actor=MEMBER_OTHER] — omit FullName [ID-PROF-0083]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 83 |
| 2 | **ID/Mã kiểm thử** | ID-PROF-0083 |
| 3 | **Tên kiểm thử** | Đọc & cập nhật hồ sơ cá nhân (`/api/users/profile`) (missing-name) [Actor=MEMBER_OTHER] — omit FullName [ID-PROF-0083] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Profile read/update' khi 'missing-name' bằng dữ liệu 'omit FullName'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Actor=MEMBER_OTHER; profile snapshot and another user snapshot exist |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: GET /api/users/profile to capture the original profile; PUT /api/users/profile with the FullName/Phone fields in TestData; GET again and compare with another user snapshot; bearer actor from Preconditions. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: missing-name: Actor=MEMBER_OTHER — omit FullName]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture values: Actor=MEMBER_OTHER; profile snapshot and another user snapshot exist; case input: omit FullName; request/action: GET /api/users/profile to capture the original profile; PUT /api/users/profile with the FullName/Phone fields in TestData; GET again and compare with another user snapshot; bearer actor from Preconditions |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 400. Đối chiếu response với đúng user/role/filter/page hoặc tổng ledger độc lập; không trả dữ liệu profile của user khác và không thay đổi record ngoài scope. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: 400; no DB change [Đối chiếu cho biến thể: missing-name: Actor=MEMBER_OTHER — omit FullName] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: UsersController.GetProfile/UpdateProfile; UpdateProfileRequest; UserService.UpdateProfileAsync. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 84. ID-PROF-0084 — Đọc & cập nhật hồ sơ cá nhân (`/api/users/profile`) (null-name) [Actor=MEMBER_OTHER] — FullName=null [ID-PROF-0084]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 84 |
| 2 | **ID/Mã kiểm thử** | ID-PROF-0084 |
| 3 | **Tên kiểm thử** | Đọc & cập nhật hồ sơ cá nhân (`/api/users/profile`) (null-name) [Actor=MEMBER_OTHER] — FullName=null [ID-PROF-0084] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Profile read/update' khi 'null-name' bằng dữ liệu 'FullName=null'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Actor=MEMBER_OTHER; profile snapshot and another user snapshot exist |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: GET /api/users/profile to capture the original profile; PUT /api/users/profile with the FullName/Phone fields in TestData; GET again and compare with another user snapshot; bearer actor from Preconditions. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: null-name: Actor=MEMBER_OTHER — FullName=null]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture values: Actor=MEMBER_OTHER; profile snapshot and another user snapshot exist; case input: FullName=null; request/action: GET /api/users/profile to capture the original profile; PUT /api/users/profile with the FullName/Phone fields in TestData; GET again and compare with another user snapshot; bearer actor from Preconditions |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 400. Đối chiếu response với đúng user/role/filter/page hoặc tổng ledger độc lập; không trả dữ liệu profile của user khác và không thay đổi record ngoài scope. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: 400 [Đối chiếu cho biến thể: null-name: Actor=MEMBER_OTHER — FullName=null] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: UsersController.GetProfile/UpdateProfile; UpdateProfileRequest; UserService.UpdateProfileAsync. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 85. ID-PROF-0085 — Đọc & cập nhật hồ sơ cá nhân (`/api/users/profile`) (empty-name) [Actor=MEMBER_OTHER] — FullName empty [ID-PROF-0085]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 85 |
| 2 | **ID/Mã kiểm thử** | ID-PROF-0085 |
| 3 | **Tên kiểm thử** | Đọc & cập nhật hồ sơ cá nhân (`/api/users/profile`) (empty-name) [Actor=MEMBER_OTHER] — FullName empty [ID-PROF-0085] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Profile read/update' khi 'empty-name' bằng dữ liệu 'FullName empty'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Actor=MEMBER_OTHER; profile snapshot and another user snapshot exist |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: GET /api/users/profile to capture the original profile; PUT /api/users/profile with the FullName/Phone fields in TestData; GET again and compare with another user snapshot; bearer actor from Preconditions. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: empty-name: Actor=MEMBER_OTHER — FullName empty]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture values: Actor=MEMBER_OTHER; profile snapshot and another user snapshot exist; case input: FullName empty; request/action: GET /api/users/profile to capture the original profile; PUT /api/users/profile with the FullName/Phone fields in TestData; GET again and compare with another user snapshot; bearer actor from Preconditions |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 400. Đối chiếu response với đúng user/role/filter/page hoặc tổng ledger độc lập; không trả dữ liệu profile của user khác và không thay đổi record ngoài scope. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: 400 [Đối chiếu cho biến thể: empty-name: Actor=MEMBER_OTHER — FullName empty] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: UsersController.GetProfile/UpdateProfile; UpdateProfileRequest; UserService.UpdateProfileAsync. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 86. ID-PROF-0086 — Đọc & cập nhật hồ sơ cá nhân (`/api/users/profile`) (whitespace-name) [Actor=MEMBER_OTHER] — FullName spaces [ID-PROF-0086]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 86 |
| 2 | **ID/Mã kiểm thử** | ID-PROF-0086 |
| 3 | **Tên kiểm thử** | Đọc & cập nhật hồ sơ cá nhân (`/api/users/profile`) (whitespace-name) [Actor=MEMBER_OTHER] — FullName spaces [ID-PROF-0086] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Profile read/update' khi 'whitespace-name' bằng dữ liệu 'FullName spaces'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Actor=MEMBER_OTHER; profile snapshot and another user snapshot exist |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: GET /api/users/profile to capture the original profile; PUT /api/users/profile with the FullName/Phone fields in TestData; GET again and compare with another user snapshot; bearer actor from Preconditions. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: whitespace-name: Actor=MEMBER_OTHER — FullName spaces]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture values: Actor=MEMBER_OTHER; profile snapshot and another user snapshot exist; case input: FullName spaces; request/action: GET /api/users/profile to capture the original profile; PUT /api/users/profile with the FullName/Phone fields in TestData; GET again and compare with another user snapshot; bearer actor from Preconditions |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 400. Đối chiếu response với đúng user/role/filter/page hoặc tổng ledger độc lập; không trả dữ liệu profile của user khác và không thay đổi record ngoài scope. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: 400 [Đối chiếu cho biến thể: whitespace-name: Actor=MEMBER_OTHER — FullName spaces] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: UsersController.GetProfile/UpdateProfile; UpdateProfileRequest; UserService.UpdateProfileAsync. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 87. ID-PROF-0087 — Đọc & cập nhật hồ sơ cá nhân (`/api/users/profile`) (name-1-char) [Actor=MEMBER_OTHER] — FullName 1 char [ID-PROF-0087]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 87 |
| 2 | **ID/Mã kiểm thử** | ID-PROF-0087 |
| 3 | **Tên kiểm thử** | Đọc & cập nhật hồ sơ cá nhân (`/api/users/profile`) (name-1-char) [Actor=MEMBER_OTHER] — FullName 1 char [ID-PROF-0087] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Profile read/update' khi 'name-1-char' bằng dữ liệu 'FullName 1 char'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Actor=MEMBER_OTHER; profile snapshot and another user snapshot exist |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: GET /api/users/profile to capture the original profile; PUT /api/users/profile with the FullName/Phone fields in TestData; GET again and compare with another user snapshot; bearer actor from Preconditions. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: name-1-char: Actor=MEMBER_OTHER — FullName 1 char]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture values: Actor=MEMBER_OTHER; profile snapshot and another user snapshot exist; case input: FullName 1 char; request/action: GET /api/users/profile to capture the original profile; PUT /api/users/profile with the FullName/Phone fields in TestData; GET again and compare with another user snapshot; bearer actor from Preconditions |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 200. Đối chiếu response với đúng user/role/filter/page hoặc tổng ledger độc lập; không trả dữ liệu profile của user khác và không thay đổi record ngoài scope. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: 200 [Đối chiếu cho biến thể: name-1-char: Actor=MEMBER_OTHER — FullName 1 char] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: UsersController.GetProfile/UpdateProfile; UpdateProfileRequest; UserService.UpdateProfileAsync. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 88. ID-PROF-0088 — Đọc & cập nhật hồ sơ cá nhân (`/api/users/profile`) (name-100-char) [Actor=MEMBER_OTHER] — FullName 100 chars [ID-PROF-0088]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 88 |
| 2 | **ID/Mã kiểm thử** | ID-PROF-0088 |
| 3 | **Tên kiểm thử** | Đọc & cập nhật hồ sơ cá nhân (`/api/users/profile`) (name-100-char) [Actor=MEMBER_OTHER] — FullName 100 chars [ID-PROF-0088] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Profile read/update' khi 'name-100-char' bằng dữ liệu 'FullName 100 chars'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Actor=MEMBER_OTHER; profile snapshot and another user snapshot exist |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: GET /api/users/profile to capture the original profile; PUT /api/users/profile with the FullName/Phone fields in TestData; GET again and compare with another user snapshot; bearer actor from Preconditions. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: name-100-char: Actor=MEMBER_OTHER — FullName 100 chars]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture values: Actor=MEMBER_OTHER; profile snapshot and another user snapshot exist; case input: FullName 100 chars; request/action: GET /api/users/profile to capture the original profile; PUT /api/users/profile with the FullName/Phone fields in TestData; GET again and compare with another user snapshot; bearer actor from Preconditions |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 200. Đối chiếu response với đúng user/role/filter/page hoặc tổng ledger độc lập; không trả dữ liệu profile của user khác và không thay đổi record ngoài scope. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: 200 [Đối chiếu cho biến thể: name-100-char: Actor=MEMBER_OTHER — FullName 100 chars] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: UsersController.GetProfile/UpdateProfile; UpdateProfileRequest; UserService.UpdateProfileAsync. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 89. ID-PROF-0089 — Đọc & cập nhật hồ sơ cá nhân (`/api/users/profile`) (name-101-char) [Actor=MEMBER_OTHER] — FullName 101 chars [ID-PROF-0089]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 89 |
| 2 | **ID/Mã kiểm thử** | ID-PROF-0089 |
| 3 | **Tên kiểm thử** | Đọc & cập nhật hồ sơ cá nhân (`/api/users/profile`) (name-101-char) [Actor=MEMBER_OTHER] — FullName 101 chars [ID-PROF-0089] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Profile read/update' khi 'name-101-char' bằng dữ liệu 'FullName 101 chars'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Actor=MEMBER_OTHER; profile snapshot and another user snapshot exist |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: GET /api/users/profile to capture the original profile; PUT /api/users/profile with the FullName/Phone fields in TestData; GET again and compare with another user snapshot; bearer actor from Preconditions. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: name-101-char: Actor=MEMBER_OTHER — FullName 101 chars]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture values: Actor=MEMBER_OTHER; profile snapshot and another user snapshot exist; case input: FullName 101 chars; request/action: GET /api/users/profile to capture the original profile; PUT /api/users/profile with the FullName/Phone fields in TestData; GET again and compare with another user snapshot; bearer actor from Preconditions |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 400. Đối chiếu response với đúng user/role/filter/page hoặc tổng ledger độc lập; không trả dữ liệu profile của user khác và không thay đổi record ngoài scope. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: 400 [Đối chiếu cho biến thể: name-101-char: Actor=MEMBER_OTHER — FullName 101 chars] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: UsersController.GetProfile/UpdateProfile; UpdateProfileRequest; UserService.UpdateProfileAsync. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 90. ID-PROF-0090 — Đọc & cập nhật hồ sơ cá nhân (`/api/users/profile`) (unicode-name) [Actor=MEMBER_OTHER] — FullName Unicode [ID-PROF-0090]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 90 |
| 2 | **ID/Mã kiểm thử** | ID-PROF-0090 |
| 3 | **Tên kiểm thử** | Đọc & cập nhật hồ sơ cá nhân (`/api/users/profile`) (unicode-name) [Actor=MEMBER_OTHER] — FullName Unicode [ID-PROF-0090] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Profile read/update' khi 'unicode-name' bằng dữ liệu 'FullName Unicode'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Actor=MEMBER_OTHER; profile snapshot and another user snapshot exist |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: GET /api/users/profile to capture the original profile; PUT /api/users/profile with the FullName/Phone fields in TestData; GET again and compare with another user snapshot; bearer actor from Preconditions. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: unicode-name: Actor=MEMBER_OTHER — FullName Unicode]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture values: Actor=MEMBER_OTHER; profile snapshot and another user snapshot exist; case input: FullName Unicode; request/action: GET /api/users/profile to capture the original profile; PUT /api/users/profile with the FullName/Phone fields in TestData; GET again and compare with another user snapshot; bearer actor from Preconditions |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 200. Đối chiếu response với đúng user/role/filter/page hoặc tổng ledger độc lập; không trả dữ liệu profile của user khác và không thay đổi record ngoài scope. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: 200; text preserved and safely rendered by clients [Đối chiếu cho biến thể: unicode-name: Actor=MEMBER_OTHER — FullName Unicode] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: UsersController.GetProfile/UpdateProfile; UpdateProfileRequest; UserService.UpdateProfileAsync. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 91. ID-PROF-0091 — Đọc & cập nhật hồ sơ cá nhân (`/api/users/profile`) (phone-null) [Actor=MEMBER_OTHER] — Phone=null [ID-PROF-0091]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 91 |
| 2 | **ID/Mã kiểm thử** | ID-PROF-0091 |
| 3 | **Tên kiểm thử** | Đọc & cập nhật hồ sơ cá nhân (`/api/users/profile`) (phone-null) [Actor=MEMBER_OTHER] — Phone=null [ID-PROF-0091] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Profile read/update' khi 'phone-null' bằng dữ liệu 'Phone=null'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Actor=MEMBER_OTHER; profile snapshot and another user snapshot exist |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: GET /api/users/profile to capture the original profile; PUT /api/users/profile with the FullName/Phone fields in TestData; GET again and compare with another user snapshot; bearer actor from Preconditions. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: phone-null: Actor=MEMBER_OTHER — Phone=null]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture values: Actor=MEMBER_OTHER; profile snapshot and another user snapshot exist; case input: Phone=null; request/action: GET /api/users/profile to capture the original profile; PUT /api/users/profile with the FullName/Phone fields in TestData; GET again and compare with another user snapshot; bearer actor from Preconditions |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 200. Đối chiếu response với đúng user/role/filter/page hoặc tổng ledger độc lập; không trả dữ liệu profile của user khác và không thay đổi record ngoài scope. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: 200; phone null [Đối chiếu cho biến thể: phone-null: Actor=MEMBER_OTHER — Phone=null] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: UsersController.GetProfile/UpdateProfile; UpdateProfileRequest; UserService.UpdateProfileAsync. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 92. ID-PROF-0092 — Đọc & cập nhật hồ sơ cá nhân (`/api/users/profile`) (phone-empty) [Actor=MEMBER_OTHER] — Phone empty [ID-PROF-0092]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 92 |
| 2 | **ID/Mã kiểm thử** | ID-PROF-0092 |
| 3 | **Tên kiểm thử** | Đọc & cập nhật hồ sơ cá nhân (`/api/users/profile`) (phone-empty) [Actor=MEMBER_OTHER] — Phone empty [ID-PROF-0092] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Profile read/update' khi 'phone-empty' bằng dữ liệu 'Phone empty'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Actor=MEMBER_OTHER; profile snapshot and another user snapshot exist |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: GET /api/users/profile to capture the original profile; PUT /api/users/profile with the FullName/Phone fields in TestData; GET again and compare with another user snapshot; bearer actor from Preconditions. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: phone-empty: Actor=MEMBER_OTHER — Phone empty]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture values: Actor=MEMBER_OTHER; profile snapshot and another user snapshot exist; case input: Phone empty; request/action: GET /api/users/profile to capture the original profile; PUT /api/users/profile with the FullName/Phone fields in TestData; GET again and compare with another user snapshot; bearer actor from Preconditions |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 200. Đối chiếu response với đúng user/role/filter/page hoặc tổng ledger độc lập; không trả dữ liệu profile của user khác và không thay đổi record ngoài scope. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: 200 or validation per PhoneAttribute; capture actual [Đối chiếu cho biến thể: phone-empty: Actor=MEMBER_OTHER — Phone empty] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: UsersController.GetProfile/UpdateProfile; UpdateProfileRequest; UserService.UpdateProfileAsync. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 93. ID-PROF-0093 — Đọc & cập nhật hồ sơ cá nhân (`/api/users/profile`) (phone-valid) [Actor=MEMBER_OTHER] — Phone=+1-555-0100 [ID-PROF-0093]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 93 |
| 2 | **ID/Mã kiểm thử** | ID-PROF-0093 |
| 3 | **Tên kiểm thử** | Đọc & cập nhật hồ sơ cá nhân (`/api/users/profile`) (phone-valid) [Actor=MEMBER_OTHER] — Phone=+1-555-0100 [ID-PROF-0093] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Profile read/update' khi 'phone-valid' bằng dữ liệu 'Phone=+1-555-0100'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Actor=MEMBER_OTHER; profile snapshot and another user snapshot exist |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: GET /api/users/profile to capture the original profile; PUT /api/users/profile with the FullName/Phone fields in TestData; GET again and compare with another user snapshot; bearer actor from Preconditions. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: phone-valid: Actor=MEMBER_OTHER — Phone=+1-555-0100]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture values: Actor=MEMBER_OTHER; profile snapshot and another user snapshot exist; case input: Phone=+1-555-0100; request/action: GET /api/users/profile to capture the original profile; PUT /api/users/profile with the FullName/Phone fields in TestData; GET again and compare with another user snapshot; bearer actor from Preconditions |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 200. Đối chiếu response với đúng user/role/filter/page hoặc tổng ledger độc lập; không trả dữ liệu profile của user khác và không thay đổi record ngoài scope. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: 200 [Đối chiếu cho biến thể: phone-valid: Actor=MEMBER_OTHER — Phone=+1-555-0100] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: UsersController.GetProfile/UpdateProfile; UpdateProfileRequest; UserService.UpdateProfileAsync. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 94. ID-PROF-0094 — Đọc & cập nhật hồ sơ cá nhân (`/api/users/profile`) (phone-trim) [Actor=MEMBER_OTHER] — Phone outer spaces [ID-PROF-0094]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 94 |
| 2 | **ID/Mã kiểm thử** | ID-PROF-0094 |
| 3 | **Tên kiểm thử** | Đọc & cập nhật hồ sơ cá nhân (`/api/users/profile`) (phone-trim) [Actor=MEMBER_OTHER] — Phone outer spaces [ID-PROF-0094] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Profile read/update' khi 'phone-trim' bằng dữ liệu 'Phone outer spaces'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Actor=MEMBER_OTHER; profile snapshot and another user snapshot exist |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: GET /api/users/profile to capture the original profile; PUT /api/users/profile with the FullName/Phone fields in TestData; GET again and compare with another user snapshot; bearer actor from Preconditions. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: phone-trim: Actor=MEMBER_OTHER — Phone outer spaces]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture values: Actor=MEMBER_OTHER; profile snapshot and another user snapshot exist; case input: Phone outer spaces; request/action: GET /api/users/profile to capture the original profile; PUT /api/users/profile with the FullName/Phone fields in TestData; GET again and compare with another user snapshot; bearer actor from Preconditions |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 200. Đối chiếu response với đúng user/role/filter/page hoặc tổng ledger độc lập; không trả dữ liệu profile của user khác và không thay đổi record ngoài scope. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: 200; stored trim [Đối chiếu cho biến thể: phone-trim: Actor=MEMBER_OTHER — Phone outer spaces] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: UsersController.GetProfile/UpdateProfile; UpdateProfileRequest; UserService.UpdateProfileAsync. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 95. ID-PROF-0095 — Đọc & cập nhật hồ sơ cá nhân (`/api/users/profile`) (phone-malformed) [Actor=MEMBER_OTHER] — Phone=letters [ID-PROF-0095]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 95 |
| 2 | **ID/Mã kiểm thử** | ID-PROF-0095 |
| 3 | **Tên kiểm thử** | Đọc & cập nhật hồ sơ cá nhân (`/api/users/profile`) (phone-malformed) [Actor=MEMBER_OTHER] — Phone=letters [ID-PROF-0095] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Profile read/update' khi 'phone-malformed' bằng dữ liệu 'Phone=letters'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Actor=MEMBER_OTHER; profile snapshot and another user snapshot exist |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: GET /api/users/profile to capture the original profile; PUT /api/users/profile with the FullName/Phone fields in TestData; GET again and compare with another user snapshot; bearer actor from Preconditions. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: phone-malformed: Actor=MEMBER_OTHER — Phone=letters]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture values: Actor=MEMBER_OTHER; profile snapshot and another user snapshot exist; case input: Phone=letters; request/action: GET /api/users/profile to capture the original profile; PUT /api/users/profile with the FullName/Phone fields in TestData; GET again and compare with another user snapshot; bearer actor from Preconditions |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 400. Đối chiếu response với đúng user/role/filter/page hoặc tổng ledger độc lập; không trả dữ liệu profile của user khác và không thay đổi record ngoài scope. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: 400 [Đối chiếu cho biến thể: phone-malformed: Actor=MEMBER_OTHER — Phone=letters] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: UsersController.GetProfile/UpdateProfile; UpdateProfileRequest; UserService.UpdateProfileAsync. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 96. ID-PROF-0096 — Đọc & cập nhật hồ sơ cá nhân (`/api/users/profile`) (phone-20-char) [Actor=MEMBER_OTHER] — Phone length 20 [ID-PROF-0096]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 96 |
| 2 | **ID/Mã kiểm thử** | ID-PROF-0096 |
| 3 | **Tên kiểm thử** | Đọc & cập nhật hồ sơ cá nhân (`/api/users/profile`) (phone-20-char) [Actor=MEMBER_OTHER] — Phone length 20 [ID-PROF-0096] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Profile read/update' khi 'phone-20-char' bằng dữ liệu 'Phone length 20'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Actor=MEMBER_OTHER; profile snapshot and another user snapshot exist |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: GET /api/users/profile to capture the original profile; PUT /api/users/profile with the FullName/Phone fields in TestData; GET again and compare with another user snapshot; bearer actor from Preconditions. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: phone-20-char: Actor=MEMBER_OTHER — Phone length 20]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture values: Actor=MEMBER_OTHER; profile snapshot and another user snapshot exist; case input: Phone length 20; request/action: GET /api/users/profile to capture the original profile; PUT /api/users/profile with the FullName/Phone fields in TestData; GET again and compare with another user snapshot; bearer actor from Preconditions |
| 8 | **Kết quả mong đợi** | Xác nhận phản hồi HTTP và trạng thái giao dịch khớp chính xác hợp đồng nguồn. Đối chiếu response với đúng user/role/filter/page hoặc tổng ledger độc lập; không trả dữ liệu profile của user khác và không thay đổi record ngoài scope. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: passes length if PhoneAttribute accepts [Đối chiếu cho biến thể: phone-20-char: Actor=MEMBER_OTHER — Phone length 20] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: UsersController.GetProfile/UpdateProfile; UpdateProfileRequest; UserService.UpdateProfileAsync. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 97. ID-PROF-0097 — Đọc & cập nhật hồ sơ cá nhân (`/api/users/profile`) (phone-21-char) [Actor=MEMBER_OTHER] — Phone length 21 [ID-PROF-0097]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 97 |
| 2 | **ID/Mã kiểm thử** | ID-PROF-0097 |
| 3 | **Tên kiểm thử** | Đọc & cập nhật hồ sơ cá nhân (`/api/users/profile`) (phone-21-char) [Actor=MEMBER_OTHER] — Phone length 21 [ID-PROF-0097] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Profile read/update' khi 'phone-21-char' bằng dữ liệu 'Phone length 21'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Actor=MEMBER_OTHER; profile snapshot and another user snapshot exist |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: GET /api/users/profile to capture the original profile; PUT /api/users/profile with the FullName/Phone fields in TestData; GET again and compare with another user snapshot; bearer actor from Preconditions. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: phone-21-char: Actor=MEMBER_OTHER — Phone length 21]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture values: Actor=MEMBER_OTHER; profile snapshot and another user snapshot exist; case input: Phone length 21; request/action: GET /api/users/profile to capture the original profile; PUT /api/users/profile with the FullName/Phone fields in TestData; GET again and compare with another user snapshot; bearer actor from Preconditions |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 400. Đối chiếu response với đúng user/role/filter/page hoặc tổng ledger độc lập; không trả dữ liệu profile của user khác và không thay đổi record ngoài scope. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: 400 [Đối chiếu cho biến thể: phone-21-char: Actor=MEMBER_OTHER — Phone length 21] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: UsersController.GetProfile/UpdateProfile; UpdateProfileRequest; UserService.UpdateProfileAsync. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 98. ID-PROF-0098 — Đọc & cập nhật hồ sơ cá nhân (`/api/users/profile`) (email-overpost) [Actor=MEMBER_OTHER] — extra email field [ID-PROF-0098]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 98 |
| 2 | **ID/Mã kiểm thử** | ID-PROF-0098 |
| 3 | **Tên kiểm thử** | Đọc & cập nhật hồ sơ cá nhân (`/api/users/profile`) (email-overpost) [Actor=MEMBER_OTHER] — extra email field [ID-PROF-0098] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Profile read/update' khi 'email-overpost' bằng dữ liệu 'extra email field'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Actor=MEMBER_OTHER; profile snapshot and another user snapshot exist |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: GET /api/users/profile to capture the original profile; PUT /api/users/profile with the FullName/Phone fields in TestData; GET again and compare with another user snapshot; bearer actor from Preconditions. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: email-overpost: Actor=MEMBER_OTHER — extra email field]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture values: Actor=MEMBER_OTHER; profile snapshot and another user snapshot exist; case input: extra email field; request/action: GET /api/users/profile to capture the original profile; PUT /api/users/profile with the FullName/Phone fields in TestData; GET again and compare with another user snapshot; bearer actor from Preconditions |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 200. Đối chiếu response với đúng user/role/filter/page hoặc tổng ledger độc lập; không trả dữ liệu profile của user khác và không thay đổi record ngoài scope. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: 200; email unchanged [Đối chiếu cho biến thể: email-overpost: Actor=MEMBER_OTHER — extra email field] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: UsersController.GetProfile/UpdateProfile; UpdateProfileRequest; UserService.UpdateProfileAsync. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 99. ID-PROF-0099 — Đọc & cập nhật hồ sơ cá nhân (`/api/users/profile`) (role-overpost) [Actor=MEMBER_OTHER] — extra role=ADMIN [ID-PROF-0099]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 99 |
| 2 | **ID/Mã kiểm thử** | ID-PROF-0099 |
| 3 | **Tên kiểm thử** | Đọc & cập nhật hồ sơ cá nhân (`/api/users/profile`) (role-overpost) [Actor=MEMBER_OTHER] — extra role=ADMIN [ID-PROF-0099] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Profile read/update' khi 'role-overpost' bằng dữ liệu 'extra role=ADMIN'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Actor=MEMBER_OTHER; profile snapshot and another user snapshot exist |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: GET /api/users/profile to capture the original profile; PUT /api/users/profile with the FullName/Phone fields in TestData; GET again and compare with another user snapshot; bearer actor from Preconditions. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: role-overpost: Actor=MEMBER_OTHER — extra role=ADMIN]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture values: Actor=MEMBER_OTHER; profile snapshot and another user snapshot exist; case input: extra role=ADMIN; request/action: GET /api/users/profile to capture the original profile; PUT /api/users/profile with the FullName/Phone fields in TestData; GET again and compare with another user snapshot; bearer actor from Preconditions |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 200. Đối chiếu response với đúng user/role/filter/page hoặc tổng ledger độc lập; không trả dữ liệu profile của user khác và không thay đổi record ngoài scope. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: 200; role unchanged [Đối chiếu cho biến thể: role-overpost: Actor=MEMBER_OTHER — extra role=ADMIN] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: UsersController.GetProfile/UpdateProfile; UpdateProfileRequest; UserService.UpdateProfileAsync. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 100. ID-PROF-0100 — Đọc & cập nhật hồ sơ cá nhân (`/api/users/profile`) (user-subscription-overpost) [Actor=MEMBER_OTHER] — extra userId/SubscriptionEnd [ID-PROF-0100]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 100 |
| 2 | **ID/Mã kiểm thử** | ID-PROF-0100 |
| 3 | **Tên kiểm thử** | Đọc & cập nhật hồ sơ cá nhân (`/api/users/profile`) (user-subscription-overpost) [Actor=MEMBER_OTHER] — extra userId/SubscriptionEnd [ID-PROF-0100] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Profile read/update' khi 'user-subscription-overpost' bằng dữ liệu 'extra userId/SubscriptionEnd'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Actor=MEMBER_OTHER; profile snapshot and another user snapshot exist |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: GET /api/users/profile to capture the original profile; PUT /api/users/profile with the FullName/Phone fields in TestData; GET again and compare with another user snapshot; bearer actor from Preconditions. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: user-subscription-overpost: Actor=MEMBER_OTHER — extra userId/SubscriptionEnd]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture values: Actor=MEMBER_OTHER; profile snapshot and another user snapshot exist; case input: extra userId/SubscriptionEnd; request/action: GET /api/users/profile to capture the original profile; PUT /api/users/profile with the FullName/Phone fields in TestData; GET again and compare with another user snapshot; bearer actor from Preconditions |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 200. Đối chiếu response với đúng user/role/filter/page hoặc tổng ledger độc lập; không trả dữ liệu profile của user khác và không thay đổi record ngoài scope. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: 200; actor identity/subscription unchanged [Đối chiếu cho biến thể: user-subscription-overpost: Actor=MEMBER_OTHER — extra userId/SubscriptionEnd] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: UsersController.GetProfile/UpdateProfile; UpdateProfileRequest; UserService.UpdateProfileAsync. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |
