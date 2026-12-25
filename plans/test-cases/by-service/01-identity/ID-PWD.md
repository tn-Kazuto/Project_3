# ID-PWD — Đổi mật khẩu

- **Service / Thư mục:** `01-identity` — Identity - Auth - Users (backend)
- **Mã nguồn đối chiếu:** `backend/`
- **Tổng số test case:** **100** (`Critical`: 0 · `Major`: 100 · `Minor`: 0)
- **Trạng thái thực thi:** Tất cả `Untested` — giữ trống `Kết quả thực tế`, `Người thực hiện`, `Ngày thực hiện` cho đến khi QA thực thi trên bản build mục tiêu.

## Danh sách nhanh

| STT | ID/Mã kiểm thử | Tên kiểm thử | Mức độ ưu tiên | Đánh giá |
|---:|---|---|---|---|
| 1 | `ID-PWD-0001` | Đổi mật khẩu tài khoản (`/api/users/change-password`) (valid-change) [Actor=MEMBER_ACTIVE] — current correct; new QaNewPass#2026!; confirm matches [ID-PWD-0001] | Major | Untested |
| 2 | `ID-PWD-0002` | Đổi mật khẩu tài khoản (`/api/users/change-password`) (wrong-current) [Actor=MEMBER_ACTIVE] — current wrong [ID-PWD-0002] | Major | Untested |
| 3 | `ID-PWD-0003` | Đổi mật khẩu tài khoản (`/api/users/change-password`) (current-omitted) [Actor=MEMBER_ACTIVE] — omit currentPassword [ID-PWD-0003] | Major | Untested |
| 4 | `ID-PWD-0004` | Đổi mật khẩu tài khoản (`/api/users/change-password`) (new-omitted) [Actor=MEMBER_ACTIVE] — omit newPassword [ID-PWD-0004] | Major | Untested |
| 5 | `ID-PWD-0005` | Đổi mật khẩu tài khoản (`/api/users/change-password`) (new-empty) [Actor=MEMBER_ACTIVE] — newPassword empty [ID-PWD-0005] | Major | Untested |
| 6 | `ID-PWD-0006` | Đổi mật khẩu tài khoản (`/api/users/change-password`) (new-5-char) [Actor=MEMBER_ACTIVE] — newPassword 5 chars [ID-PWD-0006] | Major | Untested |
| 7 | `ID-PWD-0007` | Đổi mật khẩu tài khoản (`/api/users/change-password`) (new-6-char) [Actor=MEMBER_ACTIVE] — newPassword 6 chars [ID-PWD-0007] | Major | Untested |
| 8 | `ID-PWD-0008` | Đổi mật khẩu tài khoản (`/api/users/change-password`) (new-72-byte) [Actor=MEMBER_ACTIVE] — 72 ASCII bytes [ID-PWD-0008] | Major | Untested |
| 9 | `ID-PWD-0009` | Đổi mật khẩu tài khoản (`/api/users/change-password`) (new-73-byte) [Actor=MEMBER_ACTIVE] — 73 ASCII bytes [ID-PWD-0009] | Major | Untested |
| 10 | `ID-PWD-0010` | Đổi mật khẩu tài khoản (`/api/users/change-password`) (new-100-char) [Actor=MEMBER_ACTIVE] — 100 ASCII chars [ID-PWD-0010] | Major | Untested |
| 11 | `ID-PWD-0011` | Đổi mật khẩu tài khoản (`/api/users/change-password`) (new-101-char) [Actor=MEMBER_ACTIVE] — 101 chars [ID-PWD-0011] | Major | Untested |
| 12 | `ID-PWD-0012` | Đổi mật khẩu tài khoản (`/api/users/change-password`) (confirm-mismatch) [Actor=MEMBER_ACTIVE] — confirm differs [ID-PWD-0012] | Major | Untested |
| 13 | `ID-PWD-0013` | Đổi mật khẩu tài khoản (`/api/users/change-password`) (confirm-omitted) [Actor=MEMBER_ACTIVE] — omit confirm [ID-PWD-0013] | Major | Untested |
| 14 | `ID-PWD-0014` | Đổi mật khẩu tài khoản (`/api/users/change-password`) (new-whitespace) [Actor=MEMBER_ACTIVE] — new password spaces [ID-PWD-0014] | Major | Untested |
| 15 | `ID-PWD-0015` | Đổi mật khẩu tài khoản (`/api/users/change-password`) (new-same-as-current) [Actor=MEMBER_ACTIVE] — same old and new [ID-PWD-0015] | Major | Untested |
| 16 | `ID-PWD-0016` | Đổi mật khẩu tài khoản (`/api/users/change-password`) (new-unicode-under-72-bytes) [Actor=MEMBER_ACTIVE] — Unicode new password <=72 UTF-8 bytes [ID-PWD-0016] | Major | Untested |
| 17 | `ID-PWD-0017` | Đổi mật khẩu tài khoản (`/api/users/change-password`) (new-unicode-over-72-bytes) [Actor=MEMBER_ACTIVE] — Unicode new password >72 UTF-8 bytes [ID-PWD-0017] | Major | Untested |
| 18 | `ID-PWD-0018` | Đổi mật khẩu tài khoản (`/api/users/change-password`) (mass-assignment) [Actor=MEMBER_ACTIVE] — extra userId/role/passwordHash [ID-PWD-0018] | Major | Untested |
| 19 | `ID-PWD-0019` | Đổi mật khẩu tài khoản (`/api/users/change-password`) (refresh-session-survival) [Actor=MEMBER_ACTIVE] — valid password change with existing refresh token [ID-PWD-0019] | Major | Untested |
| 20 | `ID-PWD-0020` | Đổi mật khẩu tài khoản (`/api/users/change-password`) (persistence-error) [Actor=MEMBER_ACTIVE] — DB SaveChanges fails after hash change [ID-PWD-0020] | Major | Untested |
| 21 | `ID-PWD-0021` | Đổi mật khẩu tài khoản (`/api/users/change-password`) (valid-change) [Actor=MEMBER_EXPIRED] — current correct; new QaNewPass#2026!; confirm matches [ID-PWD-0021] | Major | Untested |
| 22 | `ID-PWD-0022` | Đổi mật khẩu tài khoản (`/api/users/change-password`) (wrong-current) [Actor=MEMBER_EXPIRED] — current wrong [ID-PWD-0022] | Major | Untested |
| 23 | `ID-PWD-0023` | Đổi mật khẩu tài khoản (`/api/users/change-password`) (current-omitted) [Actor=MEMBER_EXPIRED] — omit currentPassword [ID-PWD-0023] | Major | Untested |
| 24 | `ID-PWD-0024` | Đổi mật khẩu tài khoản (`/api/users/change-password`) (new-omitted) [Actor=MEMBER_EXPIRED] — omit newPassword [ID-PWD-0024] | Major | Untested |
| 25 | `ID-PWD-0025` | Đổi mật khẩu tài khoản (`/api/users/change-password`) (new-empty) [Actor=MEMBER_EXPIRED] — newPassword empty [ID-PWD-0025] | Major | Untested |
| 26 | `ID-PWD-0026` | Đổi mật khẩu tài khoản (`/api/users/change-password`) (new-5-char) [Actor=MEMBER_EXPIRED] — newPassword 5 chars [ID-PWD-0026] | Major | Untested |
| 27 | `ID-PWD-0027` | Đổi mật khẩu tài khoản (`/api/users/change-password`) (new-6-char) [Actor=MEMBER_EXPIRED] — newPassword 6 chars [ID-PWD-0027] | Major | Untested |
| 28 | `ID-PWD-0028` | Đổi mật khẩu tài khoản (`/api/users/change-password`) (new-72-byte) [Actor=MEMBER_EXPIRED] — 72 ASCII bytes [ID-PWD-0028] | Major | Untested |
| 29 | `ID-PWD-0029` | Đổi mật khẩu tài khoản (`/api/users/change-password`) (new-73-byte) [Actor=MEMBER_EXPIRED] — 73 ASCII bytes [ID-PWD-0029] | Major | Untested |
| 30 | `ID-PWD-0030` | Đổi mật khẩu tài khoản (`/api/users/change-password`) (new-100-char) [Actor=MEMBER_EXPIRED] — 100 ASCII chars [ID-PWD-0030] | Major | Untested |
| 31 | `ID-PWD-0031` | Đổi mật khẩu tài khoản (`/api/users/change-password`) (new-101-char) [Actor=MEMBER_EXPIRED] — 101 chars [ID-PWD-0031] | Major | Untested |
| 32 | `ID-PWD-0032` | Đổi mật khẩu tài khoản (`/api/users/change-password`) (confirm-mismatch) [Actor=MEMBER_EXPIRED] — confirm differs [ID-PWD-0032] | Major | Untested |
| 33 | `ID-PWD-0033` | Đổi mật khẩu tài khoản (`/api/users/change-password`) (confirm-omitted) [Actor=MEMBER_EXPIRED] — omit confirm [ID-PWD-0033] | Major | Untested |
| 34 | `ID-PWD-0034` | Đổi mật khẩu tài khoản (`/api/users/change-password`) (new-whitespace) [Actor=MEMBER_EXPIRED] — new password spaces [ID-PWD-0034] | Major | Untested |
| 35 | `ID-PWD-0035` | Đổi mật khẩu tài khoản (`/api/users/change-password`) (new-same-as-current) [Actor=MEMBER_EXPIRED] — same old and new [ID-PWD-0035] | Major | Untested |
| 36 | `ID-PWD-0036` | Đổi mật khẩu tài khoản (`/api/users/change-password`) (new-unicode-under-72-bytes) [Actor=MEMBER_EXPIRED] — Unicode new password <=72 UTF-8 bytes [ID-PWD-0036] | Major | Untested |
| 37 | `ID-PWD-0037` | Đổi mật khẩu tài khoản (`/api/users/change-password`) (new-unicode-over-72-bytes) [Actor=MEMBER_EXPIRED] — Unicode new password >72 UTF-8 bytes [ID-PWD-0037] | Major | Untested |
| 38 | `ID-PWD-0038` | Đổi mật khẩu tài khoản (`/api/users/change-password`) (mass-assignment) [Actor=MEMBER_EXPIRED] — extra userId/role/passwordHash [ID-PWD-0038] | Major | Untested |
| 39 | `ID-PWD-0039` | Đổi mật khẩu tài khoản (`/api/users/change-password`) (refresh-session-survival) [Actor=MEMBER_EXPIRED] — valid password change with existing refresh token [ID-PWD-0039] | Major | Untested |
| 40 | `ID-PWD-0040` | Đổi mật khẩu tài khoản (`/api/users/change-password`) (persistence-error) [Actor=MEMBER_EXPIRED] — DB SaveChanges fails after hash change [ID-PWD-0040] | Major | Untested |
| 41 | `ID-PWD-0041` | Đổi mật khẩu tài khoản (`/api/users/change-password`) (valid-change) [Actor=CHEF] — current correct; new QaNewPass#2026!; confirm matches [ID-PWD-0041] | Major | Untested |
| 42 | `ID-PWD-0042` | Đổi mật khẩu tài khoản (`/api/users/change-password`) (wrong-current) [Actor=CHEF] — current wrong [ID-PWD-0042] | Major | Untested |
| 43 | `ID-PWD-0043` | Đổi mật khẩu tài khoản (`/api/users/change-password`) (current-omitted) [Actor=CHEF] — omit currentPassword [ID-PWD-0043] | Major | Untested |
| 44 | `ID-PWD-0044` | Đổi mật khẩu tài khoản (`/api/users/change-password`) (new-omitted) [Actor=CHEF] — omit newPassword [ID-PWD-0044] | Major | Untested |
| 45 | `ID-PWD-0045` | Đổi mật khẩu tài khoản (`/api/users/change-password`) (new-empty) [Actor=CHEF] — newPassword empty [ID-PWD-0045] | Major | Untested |
| 46 | `ID-PWD-0046` | Đổi mật khẩu tài khoản (`/api/users/change-password`) (new-5-char) [Actor=CHEF] — newPassword 5 chars [ID-PWD-0046] | Major | Untested |
| 47 | `ID-PWD-0047` | Đổi mật khẩu tài khoản (`/api/users/change-password`) (new-6-char) [Actor=CHEF] — newPassword 6 chars [ID-PWD-0047] | Major | Untested |
| 48 | `ID-PWD-0048` | Đổi mật khẩu tài khoản (`/api/users/change-password`) (new-72-byte) [Actor=CHEF] — 72 ASCII bytes [ID-PWD-0048] | Major | Untested |
| 49 | `ID-PWD-0049` | Đổi mật khẩu tài khoản (`/api/users/change-password`) (new-73-byte) [Actor=CHEF] — 73 ASCII bytes [ID-PWD-0049] | Major | Untested |
| 50 | `ID-PWD-0050` | Đổi mật khẩu tài khoản (`/api/users/change-password`) (new-100-char) [Actor=CHEF] — 100 ASCII chars [ID-PWD-0050] | Major | Untested |
| 51 | `ID-PWD-0051` | Đổi mật khẩu tài khoản (`/api/users/change-password`) (new-101-char) [Actor=CHEF] — 101 chars [ID-PWD-0051] | Major | Untested |
| 52 | `ID-PWD-0052` | Đổi mật khẩu tài khoản (`/api/users/change-password`) (confirm-mismatch) [Actor=CHEF] — confirm differs [ID-PWD-0052] | Major | Untested |
| 53 | `ID-PWD-0053` | Đổi mật khẩu tài khoản (`/api/users/change-password`) (confirm-omitted) [Actor=CHEF] — omit confirm [ID-PWD-0053] | Major | Untested |
| 54 | `ID-PWD-0054` | Đổi mật khẩu tài khoản (`/api/users/change-password`) (new-whitespace) [Actor=CHEF] — new password spaces [ID-PWD-0054] | Major | Untested |
| 55 | `ID-PWD-0055` | Đổi mật khẩu tài khoản (`/api/users/change-password`) (new-same-as-current) [Actor=CHEF] — same old and new [ID-PWD-0055] | Major | Untested |
| 56 | `ID-PWD-0056` | Đổi mật khẩu tài khoản (`/api/users/change-password`) (new-unicode-under-72-bytes) [Actor=CHEF] — Unicode new password <=72 UTF-8 bytes [ID-PWD-0056] | Major | Untested |
| 57 | `ID-PWD-0057` | Đổi mật khẩu tài khoản (`/api/users/change-password`) (new-unicode-over-72-bytes) [Actor=CHEF] — Unicode new password >72 UTF-8 bytes [ID-PWD-0057] | Major | Untested |
| 58 | `ID-PWD-0058` | Đổi mật khẩu tài khoản (`/api/users/change-password`) (mass-assignment) [Actor=CHEF] — extra userId/role/passwordHash [ID-PWD-0058] | Major | Untested |
| 59 | `ID-PWD-0059` | Đổi mật khẩu tài khoản (`/api/users/change-password`) (refresh-session-survival) [Actor=CHEF] — valid password change with existing refresh token [ID-PWD-0059] | Major | Untested |
| 60 | `ID-PWD-0060` | Đổi mật khẩu tài khoản (`/api/users/change-password`) (persistence-error) [Actor=CHEF] — DB SaveChanges fails after hash change [ID-PWD-0060] | Major | Untested |
| 61 | `ID-PWD-0061` | Đổi mật khẩu tài khoản (`/api/users/change-password`) (valid-change) [Actor=ADMIN] — current correct; new QaNewPass#2026!; confirm matches [ID-PWD-0061] | Major | Untested |
| 62 | `ID-PWD-0062` | Đổi mật khẩu tài khoản (`/api/users/change-password`) (wrong-current) [Actor=ADMIN] — current wrong [ID-PWD-0062] | Major | Untested |
| 63 | `ID-PWD-0063` | Đổi mật khẩu tài khoản (`/api/users/change-password`) (current-omitted) [Actor=ADMIN] — omit currentPassword [ID-PWD-0063] | Major | Untested |
| 64 | `ID-PWD-0064` | Đổi mật khẩu tài khoản (`/api/users/change-password`) (new-omitted) [Actor=ADMIN] — omit newPassword [ID-PWD-0064] | Major | Untested |
| 65 | `ID-PWD-0065` | Đổi mật khẩu tài khoản (`/api/users/change-password`) (new-empty) [Actor=ADMIN] — newPassword empty [ID-PWD-0065] | Major | Untested |
| 66 | `ID-PWD-0066` | Đổi mật khẩu tài khoản (`/api/users/change-password`) (new-5-char) [Actor=ADMIN] — newPassword 5 chars [ID-PWD-0066] | Major | Untested |
| 67 | `ID-PWD-0067` | Đổi mật khẩu tài khoản (`/api/users/change-password`) (new-6-char) [Actor=ADMIN] — newPassword 6 chars [ID-PWD-0067] | Major | Untested |
| 68 | `ID-PWD-0068` | Đổi mật khẩu tài khoản (`/api/users/change-password`) (new-72-byte) [Actor=ADMIN] — 72 ASCII bytes [ID-PWD-0068] | Major | Untested |
| 69 | `ID-PWD-0069` | Đổi mật khẩu tài khoản (`/api/users/change-password`) (new-73-byte) [Actor=ADMIN] — 73 ASCII bytes [ID-PWD-0069] | Major | Untested |
| 70 | `ID-PWD-0070` | Đổi mật khẩu tài khoản (`/api/users/change-password`) (new-100-char) [Actor=ADMIN] — 100 ASCII chars [ID-PWD-0070] | Major | Untested |
| 71 | `ID-PWD-0071` | Đổi mật khẩu tài khoản (`/api/users/change-password`) (new-101-char) [Actor=ADMIN] — 101 chars [ID-PWD-0071] | Major | Untested |
| 72 | `ID-PWD-0072` | Đổi mật khẩu tài khoản (`/api/users/change-password`) (confirm-mismatch) [Actor=ADMIN] — confirm differs [ID-PWD-0072] | Major | Untested |
| 73 | `ID-PWD-0073` | Đổi mật khẩu tài khoản (`/api/users/change-password`) (confirm-omitted) [Actor=ADMIN] — omit confirm [ID-PWD-0073] | Major | Untested |
| 74 | `ID-PWD-0074` | Đổi mật khẩu tài khoản (`/api/users/change-password`) (new-whitespace) [Actor=ADMIN] — new password spaces [ID-PWD-0074] | Major | Untested |
| 75 | `ID-PWD-0075` | Đổi mật khẩu tài khoản (`/api/users/change-password`) (new-same-as-current) [Actor=ADMIN] — same old and new [ID-PWD-0075] | Major | Untested |
| 76 | `ID-PWD-0076` | Đổi mật khẩu tài khoản (`/api/users/change-password`) (new-unicode-under-72-bytes) [Actor=ADMIN] — Unicode new password <=72 UTF-8 bytes [ID-PWD-0076] | Major | Untested |
| 77 | `ID-PWD-0077` | Đổi mật khẩu tài khoản (`/api/users/change-password`) (new-unicode-over-72-bytes) [Actor=ADMIN] — Unicode new password >72 UTF-8 bytes [ID-PWD-0077] | Major | Untested |
| 78 | `ID-PWD-0078` | Đổi mật khẩu tài khoản (`/api/users/change-password`) (mass-assignment) [Actor=ADMIN] — extra userId/role/passwordHash [ID-PWD-0078] | Major | Untested |
| 79 | `ID-PWD-0079` | Đổi mật khẩu tài khoản (`/api/users/change-password`) (refresh-session-survival) [Actor=ADMIN] — valid password change with existing refresh token [ID-PWD-0079] | Major | Untested |
| 80 | `ID-PWD-0080` | Đổi mật khẩu tài khoản (`/api/users/change-password`) (persistence-error) [Actor=ADMIN] — DB SaveChanges fails after hash change [ID-PWD-0080] | Major | Untested |
| 81 | `ID-PWD-0081` | Đổi mật khẩu tài khoản (`/api/users/change-password`) (valid-change) [Actor=MEMBER_OTHER] — current correct; new QaNewPass#2026!; confirm matches [ID-PWD-0081] | Major | Untested |
| 82 | `ID-PWD-0082` | Đổi mật khẩu tài khoản (`/api/users/change-password`) (wrong-current) [Actor=MEMBER_OTHER] — current wrong [ID-PWD-0082] | Major | Untested |
| 83 | `ID-PWD-0083` | Đổi mật khẩu tài khoản (`/api/users/change-password`) (current-omitted) [Actor=MEMBER_OTHER] — omit currentPassword [ID-PWD-0083] | Major | Untested |
| 84 | `ID-PWD-0084` | Đổi mật khẩu tài khoản (`/api/users/change-password`) (new-omitted) [Actor=MEMBER_OTHER] — omit newPassword [ID-PWD-0084] | Major | Untested |
| 85 | `ID-PWD-0085` | Đổi mật khẩu tài khoản (`/api/users/change-password`) (new-empty) [Actor=MEMBER_OTHER] — newPassword empty [ID-PWD-0085] | Major | Untested |
| 86 | `ID-PWD-0086` | Đổi mật khẩu tài khoản (`/api/users/change-password`) (new-5-char) [Actor=MEMBER_OTHER] — newPassword 5 chars [ID-PWD-0086] | Major | Untested |
| 87 | `ID-PWD-0087` | Đổi mật khẩu tài khoản (`/api/users/change-password`) (new-6-char) [Actor=MEMBER_OTHER] — newPassword 6 chars [ID-PWD-0087] | Major | Untested |
| 88 | `ID-PWD-0088` | Đổi mật khẩu tài khoản (`/api/users/change-password`) (new-72-byte) [Actor=MEMBER_OTHER] — 72 ASCII bytes [ID-PWD-0088] | Major | Untested |
| 89 | `ID-PWD-0089` | Đổi mật khẩu tài khoản (`/api/users/change-password`) (new-73-byte) [Actor=MEMBER_OTHER] — 73 ASCII bytes [ID-PWD-0089] | Major | Untested |
| 90 | `ID-PWD-0090` | Đổi mật khẩu tài khoản (`/api/users/change-password`) (new-100-char) [Actor=MEMBER_OTHER] — 100 ASCII chars [ID-PWD-0090] | Major | Untested |
| 91 | `ID-PWD-0091` | Đổi mật khẩu tài khoản (`/api/users/change-password`) (new-101-char) [Actor=MEMBER_OTHER] — 101 chars [ID-PWD-0091] | Major | Untested |
| 92 | `ID-PWD-0092` | Đổi mật khẩu tài khoản (`/api/users/change-password`) (confirm-mismatch) [Actor=MEMBER_OTHER] — confirm differs [ID-PWD-0092] | Major | Untested |
| 93 | `ID-PWD-0093` | Đổi mật khẩu tài khoản (`/api/users/change-password`) (confirm-omitted) [Actor=MEMBER_OTHER] — omit confirm [ID-PWD-0093] | Major | Untested |
| 94 | `ID-PWD-0094` | Đổi mật khẩu tài khoản (`/api/users/change-password`) (new-whitespace) [Actor=MEMBER_OTHER] — new password spaces [ID-PWD-0094] | Major | Untested |
| 95 | `ID-PWD-0095` | Đổi mật khẩu tài khoản (`/api/users/change-password`) (new-same-as-current) [Actor=MEMBER_OTHER] — same old and new [ID-PWD-0095] | Major | Untested |
| 96 | `ID-PWD-0096` | Đổi mật khẩu tài khoản (`/api/users/change-password`) (new-unicode-under-72-bytes) [Actor=MEMBER_OTHER] — Unicode new password <=72 UTF-8 bytes [ID-PWD-0096] | Major | Untested |
| 97 | `ID-PWD-0097` | Đổi mật khẩu tài khoản (`/api/users/change-password`) (new-unicode-over-72-bytes) [Actor=MEMBER_OTHER] — Unicode new password >72 UTF-8 bytes [ID-PWD-0097] | Major | Untested |
| 98 | `ID-PWD-0098` | Đổi mật khẩu tài khoản (`/api/users/change-password`) (mass-assignment) [Actor=MEMBER_OTHER] — extra userId/role/passwordHash [ID-PWD-0098] | Major | Untested |
| 99 | `ID-PWD-0099` | Đổi mật khẩu tài khoản (`/api/users/change-password`) (refresh-session-survival) [Actor=MEMBER_OTHER] — valid password change with existing refresh token [ID-PWD-0099] | Major | Untested |
| 100 | `ID-PWD-0100` | Đổi mật khẩu tài khoản (`/api/users/change-password`) (persistence-error) [Actor=MEMBER_OTHER] — DB SaveChanges fails after hash change [ID-PWD-0100] | Major | Untested |

## Chi tiết test case (đủ 14 phần tử)

### 1. ID-PWD-0001 — Đổi mật khẩu tài khoản (`/api/users/change-password`) (valid-change) [Actor=MEMBER_ACTIVE] — current correct; new QaNewPass#2026!; confirm matches [ID-PWD-0001]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 1 |
| 2 | **ID/Mã kiểm thử** | ID-PWD-0001 |
| 3 | **Tên kiểm thử** | Đổi mật khẩu tài khoản (`/api/users/change-password`) (valid-change) [Actor=MEMBER_ACTIVE] — current correct; new QaNewPass#2026!; confirm matches [ID-PWD-0001] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Change password' khi 'valid-change' bằng dữ liệu 'current correct; new QaNewPass#2026!; confirm matches'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Actor=MEMBER_ACTIVE; BCrypt hash seeded; capture hash and active refresh tokens |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: POST /api/users/change-password; bearer actor from Preconditions; currentPassword/newPassword/confirmPassword from TestData. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: valid-change: Actor=MEMBER_ACTIVE — current correct; new QaNewPass#2026!; confirm matches]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture values: Actor=MEMBER_ACTIVE; BCrypt hash seeded; capture hash and active refresh tokens; case input: current correct; new QaNewPass#2026!; confirm matches; request/action: POST /api/users/change-password; bearer actor from Preconditions; currentPassword/newPassword/confirmPassword from TestData |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 200. Đối chiếu JWT claims, cookie/header transport, refresh-token rotation/revocation và khả năng đăng nhập bằng mật khẩu theo tình huống; không chấp nhận token/session cũ ngoài kỳ vọng. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: 200; new password verifies [Đối chiếu cho biến thể: valid-change: Actor=MEMBER_ACTIVE — current correct; new QaNewPass#2026!; confirm matches] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: UsersController.ChangePassword; ChangePasswordRequest; UserService.ChangePasswordAsync. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 2. ID-PWD-0002 — Đổi mật khẩu tài khoản (`/api/users/change-password`) (wrong-current) [Actor=MEMBER_ACTIVE] — current wrong [ID-PWD-0002]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 2 |
| 2 | **ID/Mã kiểm thử** | ID-PWD-0002 |
| 3 | **Tên kiểm thử** | Đổi mật khẩu tài khoản (`/api/users/change-password`) (wrong-current) [Actor=MEMBER_ACTIVE] — current wrong [ID-PWD-0002] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Change password' khi 'wrong-current' bằng dữ liệu 'current wrong'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Actor=MEMBER_ACTIVE; BCrypt hash seeded; capture hash and active refresh tokens |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: POST /api/users/change-password; bearer actor from Preconditions; currentPassword/newPassword/confirmPassword from TestData. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: wrong-current: Actor=MEMBER_ACTIVE — current wrong]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture values: Actor=MEMBER_ACTIVE; BCrypt hash seeded; capture hash and active refresh tokens; case input: current wrong; request/action: POST /api/users/change-password; bearer actor from Preconditions; currentPassword/newPassword/confirmPassword from TestData |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 400. Đối chiếu JWT claims, cookie/header transport, refresh-token rotation/revocation và khả năng đăng nhập bằng mật khẩu theo tình huống; không chấp nhận token/session cũ ngoài kỳ vọng. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: 400; hash unchanged [Đối chiếu cho biến thể: wrong-current: Actor=MEMBER_ACTIVE — current wrong] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: UsersController.ChangePassword; ChangePasswordRequest; UserService.ChangePasswordAsync. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 3. ID-PWD-0003 — Đổi mật khẩu tài khoản (`/api/users/change-password`) (current-omitted) [Actor=MEMBER_ACTIVE] — omit currentPassword [ID-PWD-0003]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 3 |
| 2 | **ID/Mã kiểm thử** | ID-PWD-0003 |
| 3 | **Tên kiểm thử** | Đổi mật khẩu tài khoản (`/api/users/change-password`) (current-omitted) [Actor=MEMBER_ACTIVE] — omit currentPassword [ID-PWD-0003] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Change password' khi 'current-omitted' bằng dữ liệu 'omit currentPassword'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Actor=MEMBER_ACTIVE; BCrypt hash seeded; capture hash and active refresh tokens |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: POST /api/users/change-password; bearer actor from Preconditions; currentPassword/newPassword/confirmPassword from TestData. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: current-omitted: Actor=MEMBER_ACTIVE — omit currentPassword]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture values: Actor=MEMBER_ACTIVE; BCrypt hash seeded; capture hash and active refresh tokens; case input: omit currentPassword; request/action: POST /api/users/change-password; bearer actor from Preconditions; currentPassword/newPassword/confirmPassword from TestData |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 400. Đối chiếu JWT claims, cookie/header transport, refresh-token rotation/revocation và khả năng đăng nhập bằng mật khẩu theo tình huống; không chấp nhận token/session cũ ngoài kỳ vọng. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: 400 [Đối chiếu cho biến thể: current-omitted: Actor=MEMBER_ACTIVE — omit currentPassword] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: UsersController.ChangePassword; ChangePasswordRequest; UserService.ChangePasswordAsync. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 4. ID-PWD-0004 — Đổi mật khẩu tài khoản (`/api/users/change-password`) (new-omitted) [Actor=MEMBER_ACTIVE] — omit newPassword [ID-PWD-0004]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 4 |
| 2 | **ID/Mã kiểm thử** | ID-PWD-0004 |
| 3 | **Tên kiểm thử** | Đổi mật khẩu tài khoản (`/api/users/change-password`) (new-omitted) [Actor=MEMBER_ACTIVE] — omit newPassword [ID-PWD-0004] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Change password' khi 'new-omitted' bằng dữ liệu 'omit newPassword'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Actor=MEMBER_ACTIVE; BCrypt hash seeded; capture hash and active refresh tokens |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: POST /api/users/change-password; bearer actor from Preconditions; currentPassword/newPassword/confirmPassword from TestData. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: new-omitted: Actor=MEMBER_ACTIVE — omit newPassword]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture values: Actor=MEMBER_ACTIVE; BCrypt hash seeded; capture hash and active refresh tokens; case input: omit newPassword; request/action: POST /api/users/change-password; bearer actor from Preconditions; currentPassword/newPassword/confirmPassword from TestData |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 400. Đối chiếu JWT claims, cookie/header transport, refresh-token rotation/revocation và khả năng đăng nhập bằng mật khẩu theo tình huống; không chấp nhận token/session cũ ngoài kỳ vọng. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: 400 [Đối chiếu cho biến thể: new-omitted: Actor=MEMBER_ACTIVE — omit newPassword] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: UsersController.ChangePassword; ChangePasswordRequest; UserService.ChangePasswordAsync. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 5. ID-PWD-0005 — Đổi mật khẩu tài khoản (`/api/users/change-password`) (new-empty) [Actor=MEMBER_ACTIVE] — newPassword empty [ID-PWD-0005]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 5 |
| 2 | **ID/Mã kiểm thử** | ID-PWD-0005 |
| 3 | **Tên kiểm thử** | Đổi mật khẩu tài khoản (`/api/users/change-password`) (new-empty) [Actor=MEMBER_ACTIVE] — newPassword empty [ID-PWD-0005] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Change password' khi 'new-empty' bằng dữ liệu 'newPassword empty'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Actor=MEMBER_ACTIVE; BCrypt hash seeded; capture hash and active refresh tokens |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: POST /api/users/change-password; bearer actor from Preconditions; currentPassword/newPassword/confirmPassword from TestData. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: new-empty: Actor=MEMBER_ACTIVE — newPassword empty]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture values: Actor=MEMBER_ACTIVE; BCrypt hash seeded; capture hash and active refresh tokens; case input: newPassword empty; request/action: POST /api/users/change-password; bearer actor from Preconditions; currentPassword/newPassword/confirmPassword from TestData |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 400. Đối chiếu JWT claims, cookie/header transport, refresh-token rotation/revocation và khả năng đăng nhập bằng mật khẩu theo tình huống; không chấp nhận token/session cũ ngoài kỳ vọng. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: 400 [Đối chiếu cho biến thể: new-empty: Actor=MEMBER_ACTIVE — newPassword empty] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: UsersController.ChangePassword; ChangePasswordRequest; UserService.ChangePasswordAsync. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 6. ID-PWD-0006 — Đổi mật khẩu tài khoản (`/api/users/change-password`) (new-5-char) [Actor=MEMBER_ACTIVE] — newPassword 5 chars [ID-PWD-0006]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 6 |
| 2 | **ID/Mã kiểm thử** | ID-PWD-0006 |
| 3 | **Tên kiểm thử** | Đổi mật khẩu tài khoản (`/api/users/change-password`) (new-5-char) [Actor=MEMBER_ACTIVE] — newPassword 5 chars [ID-PWD-0006] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Change password' khi 'new-5-char' bằng dữ liệu 'newPassword 5 chars'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Actor=MEMBER_ACTIVE; BCrypt hash seeded; capture hash and active refresh tokens |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: POST /api/users/change-password; bearer actor from Preconditions; currentPassword/newPassword/confirmPassword from TestData. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: new-5-char: Actor=MEMBER_ACTIVE — newPassword 5 chars]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture values: Actor=MEMBER_ACTIVE; BCrypt hash seeded; capture hash and active refresh tokens; case input: newPassword 5 chars; request/action: POST /api/users/change-password; bearer actor from Preconditions; currentPassword/newPassword/confirmPassword from TestData |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 400. Đối chiếu JWT claims, cookie/header transport, refresh-token rotation/revocation và khả năng đăng nhập bằng mật khẩu theo tình huống; không chấp nhận token/session cũ ngoài kỳ vọng. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: 400 [Đối chiếu cho biến thể: new-5-char: Actor=MEMBER_ACTIVE — newPassword 5 chars] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: UsersController.ChangePassword; ChangePasswordRequest; UserService.ChangePasswordAsync. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 7. ID-PWD-0007 — Đổi mật khẩu tài khoản (`/api/users/change-password`) (new-6-char) [Actor=MEMBER_ACTIVE] — newPassword 6 chars [ID-PWD-0007]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 7 |
| 2 | **ID/Mã kiểm thử** | ID-PWD-0007 |
| 3 | **Tên kiểm thử** | Đổi mật khẩu tài khoản (`/api/users/change-password`) (new-6-char) [Actor=MEMBER_ACTIVE] — newPassword 6 chars [ID-PWD-0007] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Change password' khi 'new-6-char' bằng dữ liệu 'newPassword 6 chars'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Actor=MEMBER_ACTIVE; BCrypt hash seeded; capture hash and active refresh tokens |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: POST /api/users/change-password; bearer actor from Preconditions; currentPassword/newPassword/confirmPassword from TestData. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: new-6-char: Actor=MEMBER_ACTIVE — newPassword 6 chars]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture values: Actor=MEMBER_ACTIVE; BCrypt hash seeded; capture hash and active refresh tokens; case input: newPassword 6 chars; request/action: POST /api/users/change-password; bearer actor from Preconditions; currentPassword/newPassword/confirmPassword from TestData |
| 8 | **Kết quả mong đợi** | Xác nhận phản hồi HTTP và trạng thái giao dịch khớp chính xác hợp đồng nguồn. Đối chiếu JWT claims, cookie/header transport, refresh-token rotation/revocation và khả năng đăng nhập bằng mật khẩu theo tình huống; không chấp nhận token/session cũ ngoài kỳ vọng. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: controlled hash/login behavior [Đối chiếu cho biến thể: new-6-char: Actor=MEMBER_ACTIVE — newPassword 6 chars] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: UsersController.ChangePassword; ChangePasswordRequest; UserService.ChangePasswordAsync. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 8. ID-PWD-0008 — Đổi mật khẩu tài khoản (`/api/users/change-password`) (new-72-byte) [Actor=MEMBER_ACTIVE] — 72 ASCII bytes [ID-PWD-0008]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 8 |
| 2 | **ID/Mã kiểm thử** | ID-PWD-0008 |
| 3 | **Tên kiểm thử** | Đổi mật khẩu tài khoản (`/api/users/change-password`) (new-72-byte) [Actor=MEMBER_ACTIVE] — 72 ASCII bytes [ID-PWD-0008] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Change password' khi 'new-72-byte' bằng dữ liệu '72 ASCII bytes'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Actor=MEMBER_ACTIVE; BCrypt hash seeded; capture hash and active refresh tokens |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: POST /api/users/change-password; bearer actor from Preconditions; currentPassword/newPassword/confirmPassword from TestData. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: new-72-byte: Actor=MEMBER_ACTIVE — 72 ASCII bytes]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture values: Actor=MEMBER_ACTIVE; BCrypt hash seeded; capture hash and active refresh tokens; case input: 72 ASCII bytes; request/action: POST /api/users/change-password; bearer actor from Preconditions; currentPassword/newPassword/confirmPassword from TestData |
| 8 | **Kết quả mong đợi** | Xác nhận đúng kết quả worker/service; nếu không có HTTP response, ghi exception/retry/ACK. Đối chiếu JWT claims, cookie/header transport, refresh-token rotation/revocation và khả năng đăng nhập bằng mật khẩu theo tình huống; không chấp nhận token/session cũ ngoài kỳ vọng. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: hash exact password and login succeeds [Đối chiếu cho biến thể: new-72-byte: Actor=MEMBER_ACTIVE — 72 ASCII bytes] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: UsersController.ChangePassword; ChangePasswordRequest; UserService.ChangePasswordAsync. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 9. ID-PWD-0009 — Đổi mật khẩu tài khoản (`/api/users/change-password`) (new-73-byte) [Actor=MEMBER_ACTIVE] — 73 ASCII bytes [ID-PWD-0009]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 9 |
| 2 | **ID/Mã kiểm thử** | ID-PWD-0009 |
| 3 | **Tên kiểm thử** | Đổi mật khẩu tài khoản (`/api/users/change-password`) (new-73-byte) [Actor=MEMBER_ACTIVE] — 73 ASCII bytes [ID-PWD-0009] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Change password' khi 'new-73-byte' bằng dữ liệu '73 ASCII bytes'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Actor=MEMBER_ACTIVE; BCrypt hash seeded; capture hash and active refresh tokens |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: POST /api/users/change-password; bearer actor from Preconditions; currentPassword/newPassword/confirmPassword from TestData. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: new-73-byte: Actor=MEMBER_ACTIVE — 73 ASCII bytes]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture values: Actor=MEMBER_ACTIVE; BCrypt hash seeded; capture hash and active refresh tokens; case input: 73 ASCII bytes; request/action: POST /api/users/change-password; bearer actor from Preconditions; currentPassword/newPassword/confirmPassword from TestData |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 500. Đối chiếu JWT claims, cookie/header transport, refresh-token rotation/revocation và khả năng đăng nhập bằng mật khẩu theo tình huống; không chấp nhận token/session cũ ngoài kỳ vọng. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: reject or support explicitly; no 500/truncate [Đối chiếu cho biến thể: new-73-byte: Actor=MEMBER_ACTIVE — 73 ASCII bytes] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: UsersController.ChangePassword; ChangePasswordRequest; UserService.ChangePasswordAsync. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 10. ID-PWD-0010 — Đổi mật khẩu tài khoản (`/api/users/change-password`) (new-100-char) [Actor=MEMBER_ACTIVE] — 100 ASCII chars [ID-PWD-0010]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 10 |
| 2 | **ID/Mã kiểm thử** | ID-PWD-0010 |
| 3 | **Tên kiểm thử** | Đổi mật khẩu tài khoản (`/api/users/change-password`) (new-100-char) [Actor=MEMBER_ACTIVE] — 100 ASCII chars [ID-PWD-0010] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Change password' khi 'new-100-char' bằng dữ liệu '100 ASCII chars'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Actor=MEMBER_ACTIVE; BCrypt hash seeded; capture hash and active refresh tokens |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: POST /api/users/change-password; bearer actor from Preconditions; currentPassword/newPassword/confirmPassword from TestData. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: new-100-char: Actor=MEMBER_ACTIVE — 100 ASCII chars]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture values: Actor=MEMBER_ACTIVE; BCrypt hash seeded; capture hash and active refresh tokens; case input: 100 ASCII chars; request/action: POST /api/users/change-password; bearer actor from Preconditions; currentPassword/newPassword/confirmPassword from TestData |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 500. Đối chiếu JWT claims, cookie/header transport, refresh-token rotation/revocation và khả năng đăng nhập bằng mật khẩu theo tình huống; không chấp nhận token/session cũ ngoài kỳ vọng. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: no 500/truncate; login matches accepted value [Đối chiếu cho biến thể: new-100-char: Actor=MEMBER_ACTIVE — 100 ASCII chars] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: UsersController.ChangePassword; ChangePasswordRequest; UserService.ChangePasswordAsync. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 11. ID-PWD-0011 — Đổi mật khẩu tài khoản (`/api/users/change-password`) (new-101-char) [Actor=MEMBER_ACTIVE] — 101 chars [ID-PWD-0011]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 11 |
| 2 | **ID/Mã kiểm thử** | ID-PWD-0011 |
| 3 | **Tên kiểm thử** | Đổi mật khẩu tài khoản (`/api/users/change-password`) (new-101-char) [Actor=MEMBER_ACTIVE] — 101 chars [ID-PWD-0011] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Change password' khi 'new-101-char' bằng dữ liệu '101 chars'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Actor=MEMBER_ACTIVE; BCrypt hash seeded; capture hash and active refresh tokens |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: POST /api/users/change-password; bearer actor from Preconditions; currentPassword/newPassword/confirmPassword from TestData. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: new-101-char: Actor=MEMBER_ACTIVE — 101 chars]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture values: Actor=MEMBER_ACTIVE; BCrypt hash seeded; capture hash and active refresh tokens; case input: 101 chars; request/action: POST /api/users/change-password; bearer actor from Preconditions; currentPassword/newPassword/confirmPassword from TestData |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 400. Đối chiếu JWT claims, cookie/header transport, refresh-token rotation/revocation và khả năng đăng nhập bằng mật khẩu theo tình huống; không chấp nhận token/session cũ ngoài kỳ vọng. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: 400 [Đối chiếu cho biến thể: new-101-char: Actor=MEMBER_ACTIVE — 101 chars] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: UsersController.ChangePassword; ChangePasswordRequest; UserService.ChangePasswordAsync. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 12. ID-PWD-0012 — Đổi mật khẩu tài khoản (`/api/users/change-password`) (confirm-mismatch) [Actor=MEMBER_ACTIVE] — confirm differs [ID-PWD-0012]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 12 |
| 2 | **ID/Mã kiểm thử** | ID-PWD-0012 |
| 3 | **Tên kiểm thử** | Đổi mật khẩu tài khoản (`/api/users/change-password`) (confirm-mismatch) [Actor=MEMBER_ACTIVE] — confirm differs [ID-PWD-0012] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Change password' khi 'confirm-mismatch' bằng dữ liệu 'confirm differs'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Actor=MEMBER_ACTIVE; BCrypt hash seeded; capture hash and active refresh tokens |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: POST /api/users/change-password; bearer actor from Preconditions; currentPassword/newPassword/confirmPassword from TestData. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: confirm-mismatch: Actor=MEMBER_ACTIVE — confirm differs]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture values: Actor=MEMBER_ACTIVE; BCrypt hash seeded; capture hash and active refresh tokens; case input: confirm differs; request/action: POST /api/users/change-password; bearer actor from Preconditions; currentPassword/newPassword/confirmPassword from TestData |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 400. Đối chiếu JWT claims, cookie/header transport, refresh-token rotation/revocation và khả năng đăng nhập bằng mật khẩu theo tình huống; không chấp nhận token/session cũ ngoài kỳ vọng. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: 400 Compare [Đối chiếu cho biến thể: confirm-mismatch: Actor=MEMBER_ACTIVE — confirm differs] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: UsersController.ChangePassword; ChangePasswordRequest; UserService.ChangePasswordAsync. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 13. ID-PWD-0013 — Đổi mật khẩu tài khoản (`/api/users/change-password`) (confirm-omitted) [Actor=MEMBER_ACTIVE] — omit confirm [ID-PWD-0013]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 13 |
| 2 | **ID/Mã kiểm thử** | ID-PWD-0013 |
| 3 | **Tên kiểm thử** | Đổi mật khẩu tài khoản (`/api/users/change-password`) (confirm-omitted) [Actor=MEMBER_ACTIVE] — omit confirm [ID-PWD-0013] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Change password' khi 'confirm-omitted' bằng dữ liệu 'omit confirm'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Actor=MEMBER_ACTIVE; BCrypt hash seeded; capture hash and active refresh tokens |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: POST /api/users/change-password; bearer actor from Preconditions; currentPassword/newPassword/confirmPassword from TestData. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: confirm-omitted: Actor=MEMBER_ACTIVE — omit confirm]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture values: Actor=MEMBER_ACTIVE; BCrypt hash seeded; capture hash and active refresh tokens; case input: omit confirm; request/action: POST /api/users/change-password; bearer actor from Preconditions; currentPassword/newPassword/confirmPassword from TestData |
| 8 | **Kết quả mong đợi** | Xác nhận phản hồi HTTP và trạng thái giao dịch khớp chính xác hợp đồng nguồn. Đối chiếu JWT claims, cookie/header transport, refresh-token rotation/revocation và khả năng đăng nhập bằng mật khẩu theo tình huống; không chấp nhận token/session cũ ngoài kỳ vọng. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: contract decision; currently not Required [Đối chiếu cho biến thể: confirm-omitted: Actor=MEMBER_ACTIVE — omit confirm] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: UsersController.ChangePassword; ChangePasswordRequest; UserService.ChangePasswordAsync. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 14. ID-PWD-0014 — Đổi mật khẩu tài khoản (`/api/users/change-password`) (new-whitespace) [Actor=MEMBER_ACTIVE] — new password spaces [ID-PWD-0014]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 14 |
| 2 | **ID/Mã kiểm thử** | ID-PWD-0014 |
| 3 | **Tên kiểm thử** | Đổi mật khẩu tài khoản (`/api/users/change-password`) (new-whitespace) [Actor=MEMBER_ACTIVE] — new password spaces [ID-PWD-0014] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Change password' khi 'new-whitespace' bằng dữ liệu 'new password spaces'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Actor=MEMBER_ACTIVE; BCrypt hash seeded; capture hash and active refresh tokens |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: POST /api/users/change-password; bearer actor from Preconditions; currentPassword/newPassword/confirmPassword from TestData. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: new-whitespace: Actor=MEMBER_ACTIVE — new password spaces]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture values: Actor=MEMBER_ACTIVE; BCrypt hash seeded; capture hash and active refresh tokens; case input: new password spaces; request/action: POST /api/users/change-password; bearer actor from Preconditions; currentPassword/newPassword/confirmPassword from TestData |
| 8 | **Kết quả mong đợi** | Xác nhận phản hồi HTTP và trạng thái giao dịch khớp chính xác hợp đồng nguồn. Đối chiếu JWT claims, cookie/header transport, refresh-token rotation/revocation và khả năng đăng nhập bằng mật khẩu theo tình huống; không chấp nhận token/session cũ ngoài kỳ vọng. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: validation/hash behavior explicit [Đối chiếu cho biến thể: new-whitespace: Actor=MEMBER_ACTIVE — new password spaces] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: UsersController.ChangePassword; ChangePasswordRequest; UserService.ChangePasswordAsync. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 15. ID-PWD-0015 — Đổi mật khẩu tài khoản (`/api/users/change-password`) (new-same-as-current) [Actor=MEMBER_ACTIVE] — same old and new [ID-PWD-0015]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 15 |
| 2 | **ID/Mã kiểm thử** | ID-PWD-0015 |
| 3 | **Tên kiểm thử** | Đổi mật khẩu tài khoản (`/api/users/change-password`) (new-same-as-current) [Actor=MEMBER_ACTIVE] — same old and new [ID-PWD-0015] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Change password' khi 'new-same-as-current' bằng dữ liệu 'same old and new'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Actor=MEMBER_ACTIVE; BCrypt hash seeded; capture hash and active refresh tokens |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: POST /api/users/change-password; bearer actor from Preconditions; currentPassword/newPassword/confirmPassword from TestData. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: new-same-as-current: Actor=MEMBER_ACTIVE — same old and new]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture values: Actor=MEMBER_ACTIVE; BCrypt hash seeded; capture hash and active refresh tokens; case input: same old and new; request/action: POST /api/users/change-password; bearer actor from Preconditions; currentPassword/newPassword/confirmPassword from TestData |
| 8 | **Kết quả mong đợi** | Xác nhận phản hồi HTTP và trạng thái giao dịch khớp chính xác hợp đồng nguồn. Đối chiếu JWT claims, cookie/header transport, refresh-token rotation/revocation và khả năng đăng nhập bằng mật khẩu theo tình huống; không chấp nhận token/session cũ ngoài kỳ vọng. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: policy decision; never corrupt hash [Đối chiếu cho biến thể: new-same-as-current: Actor=MEMBER_ACTIVE — same old and new] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: UsersController.ChangePassword; ChangePasswordRequest; UserService.ChangePasswordAsync. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 16. ID-PWD-0016 — Đổi mật khẩu tài khoản (`/api/users/change-password`) (new-unicode-under-72-bytes) [Actor=MEMBER_ACTIVE] — Unicode new password <=72 UTF-8 bytes [ID-PWD-0016]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 16 |
| 2 | **ID/Mã kiểm thử** | ID-PWD-0016 |
| 3 | **Tên kiểm thử** | Đổi mật khẩu tài khoản (`/api/users/change-password`) (new-unicode-under-72-bytes) [Actor=MEMBER_ACTIVE] — Unicode new password <=72 UTF-8 bytes [ID-PWD-0016] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Change password' khi 'new-unicode-under-72-bytes' bằng dữ liệu 'Unicode new password <=72 UTF-8 bytes'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Actor=MEMBER_ACTIVE; BCrypt hash seeded; capture hash and active refresh tokens |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: POST /api/users/change-password; bearer actor from Preconditions; currentPassword/newPassword/confirmPassword from TestData. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: new-unicode-under-72-bytes: Actor=MEMBER_ACTIVE — Unicode new password <=72 UTF-8 bytes]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture values: Actor=MEMBER_ACTIVE; BCrypt hash seeded; capture hash and active refresh tokens; case input: Unicode new password <=72 UTF-8 bytes; request/action: POST /api/users/change-password; bearer actor from Preconditions; currentPassword/newPassword/confirmPassword from TestData |
| 8 | **Kết quả mong đợi** | Xác nhận phản hồi HTTP và trạng thái giao dịch khớp chính xác hợp đồng nguồn. Đối chiếu JWT claims, cookie/header transport, refresh-token rotation/revocation và khả năng đăng nhập bằng mật khẩu theo tình huống; không chấp nhận token/session cũ ngoài kỳ vọng. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: hash and verify same UTF-8 value [Đối chiếu cho biến thể: new-unicode-under-72-bytes: Actor=MEMBER_ACTIVE — Unicode new password <=72 UTF-8 bytes] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: UsersController.ChangePassword; ChangePasswordRequest; UserService.ChangePasswordAsync. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 17. ID-PWD-0017 — Đổi mật khẩu tài khoản (`/api/users/change-password`) (new-unicode-over-72-bytes) [Actor=MEMBER_ACTIVE] — Unicode new password >72 UTF-8 bytes [ID-PWD-0017]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 17 |
| 2 | **ID/Mã kiểm thử** | ID-PWD-0017 |
| 3 | **Tên kiểm thử** | Đổi mật khẩu tài khoản (`/api/users/change-password`) (new-unicode-over-72-bytes) [Actor=MEMBER_ACTIVE] — Unicode new password >72 UTF-8 bytes [ID-PWD-0017] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Change password' khi 'new-unicode-over-72-bytes' bằng dữ liệu 'Unicode new password >72 UTF-8 bytes'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Actor=MEMBER_ACTIVE; BCrypt hash seeded; capture hash and active refresh tokens |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: POST /api/users/change-password; bearer actor from Preconditions; currentPassword/newPassword/confirmPassword from TestData. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: new-unicode-over-72-bytes: Actor=MEMBER_ACTIVE — Unicode new password >72 UTF-8 bytes]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture values: Actor=MEMBER_ACTIVE; BCrypt hash seeded; capture hash and active refresh tokens; case input: Unicode new password >72 UTF-8 bytes; request/action: POST /api/users/change-password; bearer actor from Preconditions; currentPassword/newPassword/confirmPassword from TestData |
| 8 | **Kết quả mong đợi** | Xác nhận phản hồi HTTP và trạng thái giao dịch khớp chính xác hợp đồng nguồn. Đối chiếu JWT claims, cookie/header transport, refresh-token rotation/revocation và khả năng đăng nhập bằng mật khẩu theo tình huống; không chấp nhận token/session cũ ngoài kỳ vọng. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: explicit rejection/support; no truncation [Đối chiếu cho biến thể: new-unicode-over-72-bytes: Actor=MEMBER_ACTIVE — Unicode new password >72 UTF-8 bytes] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: UsersController.ChangePassword; ChangePasswordRequest; UserService.ChangePasswordAsync. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 18. ID-PWD-0018 — Đổi mật khẩu tài khoản (`/api/users/change-password`) (mass-assignment) [Actor=MEMBER_ACTIVE] — extra userId/role/passwordHash [ID-PWD-0018]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 18 |
| 2 | **ID/Mã kiểm thử** | ID-PWD-0018 |
| 3 | **Tên kiểm thử** | Đổi mật khẩu tài khoản (`/api/users/change-password`) (mass-assignment) [Actor=MEMBER_ACTIVE] — extra userId/role/passwordHash [ID-PWD-0018] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Change password' khi 'mass-assignment' bằng dữ liệu 'extra userId/role/passwordHash'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Actor=MEMBER_ACTIVE; BCrypt hash seeded; capture hash and active refresh tokens |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: POST /api/users/change-password; bearer actor from Preconditions; currentPassword/newPassword/confirmPassword from TestData. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: mass-assignment: Actor=MEMBER_ACTIVE — extra userId/role/passwordHash]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture values: Actor=MEMBER_ACTIVE; BCrypt hash seeded; capture hash and active refresh tokens; case input: extra userId/role/passwordHash; request/action: POST /api/users/change-password; bearer actor from Preconditions; currentPassword/newPassword/confirmPassword from TestData |
| 8 | **Kết quả mong đợi** | Xác nhận phản hồi HTTP và trạng thái giao dịch khớp chính xác hợp đồng nguồn. Đối chiếu JWT claims, cookie/header transport, refresh-token rotation/revocation và khả năng đăng nhập bằng mật khẩu theo tình huống; không chấp nhận token/session cũ ngoài kỳ vọng. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: only NewPassword changes hash for JWT subject [Đối chiếu cho biến thể: mass-assignment: Actor=MEMBER_ACTIVE — extra userId/role/passwordHash] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: UsersController.ChangePassword; ChangePasswordRequest; UserService.ChangePasswordAsync. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 19. ID-PWD-0019 — Đổi mật khẩu tài khoản (`/api/users/change-password`) (refresh-session-survival) [Actor=MEMBER_ACTIVE] — valid password change with existing refresh token [ID-PWD-0019]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 19 |
| 2 | **ID/Mã kiểm thử** | ID-PWD-0019 |
| 3 | **Tên kiểm thử** | Đổi mật khẩu tài khoản (`/api/users/change-password`) (refresh-session-survival) [Actor=MEMBER_ACTIVE] — valid password change with existing refresh token [ID-PWD-0019] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Change password' khi 'refresh-session-survival' bằng dữ liệu 'valid password change with existing refresh token'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Actor=MEMBER_ACTIVE; BCrypt hash seeded; capture hash and active refresh tokens |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: POST /api/users/change-password; bearer actor from Preconditions; currentPassword/newPassword/confirmPassword from TestData. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: refresh-session-survival: Actor=MEMBER_ACTIVE — valid password change with existing refresh token]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture values: Actor=MEMBER_ACTIVE; BCrypt hash seeded; capture hash and active refresh tokens; case input: valid password change with existing refresh token; request/action: POST /api/users/change-password; bearer actor from Preconditions; currentPassword/newPassword/confirmPassword from TestData |
| 8 | **Kết quả mong đợi** | Xác nhận phản hồi HTTP và trạng thái giao dịch khớp chính xác hợp đồng nguồn. Đối chiếu JWT claims, cookie/header transport, refresh-token rotation/revocation và khả năng đăng nhập bằng mật khẩu theo tình huống; không chấp nhận token/session cũ ngoài kỳ vọng. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: record current behavior; token policy decision [Đối chiếu cho biến thể: refresh-session-survival: Actor=MEMBER_ACTIVE — valid password change with existing refresh token] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: UsersController.ChangePassword; ChangePasswordRequest; UserService.ChangePasswordAsync. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 20. ID-PWD-0020 — Đổi mật khẩu tài khoản (`/api/users/change-password`) (persistence-error) [Actor=MEMBER_ACTIVE] — DB SaveChanges fails after hash change [ID-PWD-0020]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 20 |
| 2 | **ID/Mã kiểm thử** | ID-PWD-0020 |
| 3 | **Tên kiểm thử** | Đổi mật khẩu tài khoản (`/api/users/change-password`) (persistence-error) [Actor=MEMBER_ACTIVE] — DB SaveChanges fails after hash change [ID-PWD-0020] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Change password' khi 'persistence-error' bằng dữ liệu 'DB SaveChanges fails after hash change'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Actor=MEMBER_ACTIVE; BCrypt hash seeded; capture hash and active refresh tokens |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: POST /api/users/change-password; bearer actor from Preconditions; currentPassword/newPassword/confirmPassword from TestData. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: persistence-error: Actor=MEMBER_ACTIVE — DB SaveChanges fails after hash change]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture values: Actor=MEMBER_ACTIVE; BCrypt hash seeded; capture hash and active refresh tokens; case input: DB SaveChanges fails after hash change; request/action: POST /api/users/change-password; bearer actor from Preconditions; currentPassword/newPassword/confirmPassword from TestData |
| 8 | **Kết quả mong đợi** | Xác nhận phản hồi HTTP và trạng thái giao dịch khớp chính xác hợp đồng nguồn. Đối chiếu JWT claims, cookie/header transport, refresh-token rotation/revocation và khả năng đăng nhập bằng mật khẩu theo tình huống; không chấp nhận token/session cũ ngoài kỳ vọng. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: no success response; original hash/data remains transactionally consistent [Đối chiếu cho biến thể: persistence-error: Actor=MEMBER_ACTIVE — DB SaveChanges fails after hash change] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: UsersController.ChangePassword; ChangePasswordRequest; UserService.ChangePasswordAsync. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 21. ID-PWD-0021 — Đổi mật khẩu tài khoản (`/api/users/change-password`) (valid-change) [Actor=MEMBER_EXPIRED] — current correct; new QaNewPass#2026!; confirm matches [ID-PWD-0021]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 21 |
| 2 | **ID/Mã kiểm thử** | ID-PWD-0021 |
| 3 | **Tên kiểm thử** | Đổi mật khẩu tài khoản (`/api/users/change-password`) (valid-change) [Actor=MEMBER_EXPIRED] — current correct; new QaNewPass#2026!; confirm matches [ID-PWD-0021] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Change password' khi 'valid-change' bằng dữ liệu 'current correct; new QaNewPass#2026!; confirm matches'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Actor=MEMBER_EXPIRED; BCrypt hash seeded; capture hash and active refresh tokens |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: POST /api/users/change-password; bearer actor from Preconditions; currentPassword/newPassword/confirmPassword from TestData. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: valid-change: Actor=MEMBER_EXPIRED — current correct; new QaNewPass#2026!; confirm matches]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture values: Actor=MEMBER_EXPIRED; BCrypt hash seeded; capture hash and active refresh tokens; case input: current correct; new QaNewPass#2026!; confirm matches; request/action: POST /api/users/change-password; bearer actor from Preconditions; currentPassword/newPassword/confirmPassword from TestData |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 200. Đối chiếu JWT claims, cookie/header transport, refresh-token rotation/revocation và khả năng đăng nhập bằng mật khẩu theo tình huống; không chấp nhận token/session cũ ngoài kỳ vọng. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: 200; new password verifies [Đối chiếu cho biến thể: valid-change: Actor=MEMBER_EXPIRED — current correct; new QaNewPass#2026!; confirm matches] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: UsersController.ChangePassword; ChangePasswordRequest; UserService.ChangePasswordAsync. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 22. ID-PWD-0022 — Đổi mật khẩu tài khoản (`/api/users/change-password`) (wrong-current) [Actor=MEMBER_EXPIRED] — current wrong [ID-PWD-0022]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 22 |
| 2 | **ID/Mã kiểm thử** | ID-PWD-0022 |
| 3 | **Tên kiểm thử** | Đổi mật khẩu tài khoản (`/api/users/change-password`) (wrong-current) [Actor=MEMBER_EXPIRED] — current wrong [ID-PWD-0022] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Change password' khi 'wrong-current' bằng dữ liệu 'current wrong'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Actor=MEMBER_EXPIRED; BCrypt hash seeded; capture hash and active refresh tokens |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: POST /api/users/change-password; bearer actor from Preconditions; currentPassword/newPassword/confirmPassword from TestData. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: wrong-current: Actor=MEMBER_EXPIRED — current wrong]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture values: Actor=MEMBER_EXPIRED; BCrypt hash seeded; capture hash and active refresh tokens; case input: current wrong; request/action: POST /api/users/change-password; bearer actor from Preconditions; currentPassword/newPassword/confirmPassword from TestData |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 400. Đối chiếu JWT claims, cookie/header transport, refresh-token rotation/revocation và khả năng đăng nhập bằng mật khẩu theo tình huống; không chấp nhận token/session cũ ngoài kỳ vọng. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: 400; hash unchanged [Đối chiếu cho biến thể: wrong-current: Actor=MEMBER_EXPIRED — current wrong] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: UsersController.ChangePassword; ChangePasswordRequest; UserService.ChangePasswordAsync. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 23. ID-PWD-0023 — Đổi mật khẩu tài khoản (`/api/users/change-password`) (current-omitted) [Actor=MEMBER_EXPIRED] — omit currentPassword [ID-PWD-0023]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 23 |
| 2 | **ID/Mã kiểm thử** | ID-PWD-0023 |
| 3 | **Tên kiểm thử** | Đổi mật khẩu tài khoản (`/api/users/change-password`) (current-omitted) [Actor=MEMBER_EXPIRED] — omit currentPassword [ID-PWD-0023] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Change password' khi 'current-omitted' bằng dữ liệu 'omit currentPassword'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Actor=MEMBER_EXPIRED; BCrypt hash seeded; capture hash and active refresh tokens |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: POST /api/users/change-password; bearer actor from Preconditions; currentPassword/newPassword/confirmPassword from TestData. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: current-omitted: Actor=MEMBER_EXPIRED — omit currentPassword]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture values: Actor=MEMBER_EXPIRED; BCrypt hash seeded; capture hash and active refresh tokens; case input: omit currentPassword; request/action: POST /api/users/change-password; bearer actor from Preconditions; currentPassword/newPassword/confirmPassword from TestData |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 400. Đối chiếu JWT claims, cookie/header transport, refresh-token rotation/revocation và khả năng đăng nhập bằng mật khẩu theo tình huống; không chấp nhận token/session cũ ngoài kỳ vọng. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: 400 [Đối chiếu cho biến thể: current-omitted: Actor=MEMBER_EXPIRED — omit currentPassword] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: UsersController.ChangePassword; ChangePasswordRequest; UserService.ChangePasswordAsync. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 24. ID-PWD-0024 — Đổi mật khẩu tài khoản (`/api/users/change-password`) (new-omitted) [Actor=MEMBER_EXPIRED] — omit newPassword [ID-PWD-0024]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 24 |
| 2 | **ID/Mã kiểm thử** | ID-PWD-0024 |
| 3 | **Tên kiểm thử** | Đổi mật khẩu tài khoản (`/api/users/change-password`) (new-omitted) [Actor=MEMBER_EXPIRED] — omit newPassword [ID-PWD-0024] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Change password' khi 'new-omitted' bằng dữ liệu 'omit newPassword'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Actor=MEMBER_EXPIRED; BCrypt hash seeded; capture hash and active refresh tokens |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: POST /api/users/change-password; bearer actor from Preconditions; currentPassword/newPassword/confirmPassword from TestData. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: new-omitted: Actor=MEMBER_EXPIRED — omit newPassword]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture values: Actor=MEMBER_EXPIRED; BCrypt hash seeded; capture hash and active refresh tokens; case input: omit newPassword; request/action: POST /api/users/change-password; bearer actor from Preconditions; currentPassword/newPassword/confirmPassword from TestData |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 400. Đối chiếu JWT claims, cookie/header transport, refresh-token rotation/revocation và khả năng đăng nhập bằng mật khẩu theo tình huống; không chấp nhận token/session cũ ngoài kỳ vọng. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: 400 [Đối chiếu cho biến thể: new-omitted: Actor=MEMBER_EXPIRED — omit newPassword] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: UsersController.ChangePassword; ChangePasswordRequest; UserService.ChangePasswordAsync. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 25. ID-PWD-0025 — Đổi mật khẩu tài khoản (`/api/users/change-password`) (new-empty) [Actor=MEMBER_EXPIRED] — newPassword empty [ID-PWD-0025]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 25 |
| 2 | **ID/Mã kiểm thử** | ID-PWD-0025 |
| 3 | **Tên kiểm thử** | Đổi mật khẩu tài khoản (`/api/users/change-password`) (new-empty) [Actor=MEMBER_EXPIRED] — newPassword empty [ID-PWD-0025] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Change password' khi 'new-empty' bằng dữ liệu 'newPassword empty'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Actor=MEMBER_EXPIRED; BCrypt hash seeded; capture hash and active refresh tokens |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: POST /api/users/change-password; bearer actor from Preconditions; currentPassword/newPassword/confirmPassword from TestData. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: new-empty: Actor=MEMBER_EXPIRED — newPassword empty]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture values: Actor=MEMBER_EXPIRED; BCrypt hash seeded; capture hash and active refresh tokens; case input: newPassword empty; request/action: POST /api/users/change-password; bearer actor from Preconditions; currentPassword/newPassword/confirmPassword from TestData |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 400. Đối chiếu JWT claims, cookie/header transport, refresh-token rotation/revocation và khả năng đăng nhập bằng mật khẩu theo tình huống; không chấp nhận token/session cũ ngoài kỳ vọng. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: 400 [Đối chiếu cho biến thể: new-empty: Actor=MEMBER_EXPIRED — newPassword empty] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: UsersController.ChangePassword; ChangePasswordRequest; UserService.ChangePasswordAsync. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 26. ID-PWD-0026 — Đổi mật khẩu tài khoản (`/api/users/change-password`) (new-5-char) [Actor=MEMBER_EXPIRED] — newPassword 5 chars [ID-PWD-0026]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 26 |
| 2 | **ID/Mã kiểm thử** | ID-PWD-0026 |
| 3 | **Tên kiểm thử** | Đổi mật khẩu tài khoản (`/api/users/change-password`) (new-5-char) [Actor=MEMBER_EXPIRED] — newPassword 5 chars [ID-PWD-0026] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Change password' khi 'new-5-char' bằng dữ liệu 'newPassword 5 chars'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Actor=MEMBER_EXPIRED; BCrypt hash seeded; capture hash and active refresh tokens |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: POST /api/users/change-password; bearer actor from Preconditions; currentPassword/newPassword/confirmPassword from TestData. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: new-5-char: Actor=MEMBER_EXPIRED — newPassword 5 chars]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture values: Actor=MEMBER_EXPIRED; BCrypt hash seeded; capture hash and active refresh tokens; case input: newPassword 5 chars; request/action: POST /api/users/change-password; bearer actor from Preconditions; currentPassword/newPassword/confirmPassword from TestData |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 400. Đối chiếu JWT claims, cookie/header transport, refresh-token rotation/revocation và khả năng đăng nhập bằng mật khẩu theo tình huống; không chấp nhận token/session cũ ngoài kỳ vọng. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: 400 [Đối chiếu cho biến thể: new-5-char: Actor=MEMBER_EXPIRED — newPassword 5 chars] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: UsersController.ChangePassword; ChangePasswordRequest; UserService.ChangePasswordAsync. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 27. ID-PWD-0027 — Đổi mật khẩu tài khoản (`/api/users/change-password`) (new-6-char) [Actor=MEMBER_EXPIRED] — newPassword 6 chars [ID-PWD-0027]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 27 |
| 2 | **ID/Mã kiểm thử** | ID-PWD-0027 |
| 3 | **Tên kiểm thử** | Đổi mật khẩu tài khoản (`/api/users/change-password`) (new-6-char) [Actor=MEMBER_EXPIRED] — newPassword 6 chars [ID-PWD-0027] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Change password' khi 'new-6-char' bằng dữ liệu 'newPassword 6 chars'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Actor=MEMBER_EXPIRED; BCrypt hash seeded; capture hash and active refresh tokens |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: POST /api/users/change-password; bearer actor from Preconditions; currentPassword/newPassword/confirmPassword from TestData. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: new-6-char: Actor=MEMBER_EXPIRED — newPassword 6 chars]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture values: Actor=MEMBER_EXPIRED; BCrypt hash seeded; capture hash and active refresh tokens; case input: newPassword 6 chars; request/action: POST /api/users/change-password; bearer actor from Preconditions; currentPassword/newPassword/confirmPassword from TestData |
| 8 | **Kết quả mong đợi** | Xác nhận phản hồi HTTP và trạng thái giao dịch khớp chính xác hợp đồng nguồn. Đối chiếu JWT claims, cookie/header transport, refresh-token rotation/revocation và khả năng đăng nhập bằng mật khẩu theo tình huống; không chấp nhận token/session cũ ngoài kỳ vọng. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: controlled hash/login behavior [Đối chiếu cho biến thể: new-6-char: Actor=MEMBER_EXPIRED — newPassword 6 chars] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: UsersController.ChangePassword; ChangePasswordRequest; UserService.ChangePasswordAsync. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 28. ID-PWD-0028 — Đổi mật khẩu tài khoản (`/api/users/change-password`) (new-72-byte) [Actor=MEMBER_EXPIRED] — 72 ASCII bytes [ID-PWD-0028]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 28 |
| 2 | **ID/Mã kiểm thử** | ID-PWD-0028 |
| 3 | **Tên kiểm thử** | Đổi mật khẩu tài khoản (`/api/users/change-password`) (new-72-byte) [Actor=MEMBER_EXPIRED] — 72 ASCII bytes [ID-PWD-0028] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Change password' khi 'new-72-byte' bằng dữ liệu '72 ASCII bytes'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Actor=MEMBER_EXPIRED; BCrypt hash seeded; capture hash and active refresh tokens |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: POST /api/users/change-password; bearer actor from Preconditions; currentPassword/newPassword/confirmPassword from TestData. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: new-72-byte: Actor=MEMBER_EXPIRED — 72 ASCII bytes]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture values: Actor=MEMBER_EXPIRED; BCrypt hash seeded; capture hash and active refresh tokens; case input: 72 ASCII bytes; request/action: POST /api/users/change-password; bearer actor from Preconditions; currentPassword/newPassword/confirmPassword from TestData |
| 8 | **Kết quả mong đợi** | Xác nhận đúng kết quả worker/service; nếu không có HTTP response, ghi exception/retry/ACK. Đối chiếu JWT claims, cookie/header transport, refresh-token rotation/revocation và khả năng đăng nhập bằng mật khẩu theo tình huống; không chấp nhận token/session cũ ngoài kỳ vọng. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: hash exact password and login succeeds [Đối chiếu cho biến thể: new-72-byte: Actor=MEMBER_EXPIRED — 72 ASCII bytes] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: UsersController.ChangePassword; ChangePasswordRequest; UserService.ChangePasswordAsync. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 29. ID-PWD-0029 — Đổi mật khẩu tài khoản (`/api/users/change-password`) (new-73-byte) [Actor=MEMBER_EXPIRED] — 73 ASCII bytes [ID-PWD-0029]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 29 |
| 2 | **ID/Mã kiểm thử** | ID-PWD-0029 |
| 3 | **Tên kiểm thử** | Đổi mật khẩu tài khoản (`/api/users/change-password`) (new-73-byte) [Actor=MEMBER_EXPIRED] — 73 ASCII bytes [ID-PWD-0029] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Change password' khi 'new-73-byte' bằng dữ liệu '73 ASCII bytes'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Actor=MEMBER_EXPIRED; BCrypt hash seeded; capture hash and active refresh tokens |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: POST /api/users/change-password; bearer actor from Preconditions; currentPassword/newPassword/confirmPassword from TestData. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: new-73-byte: Actor=MEMBER_EXPIRED — 73 ASCII bytes]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture values: Actor=MEMBER_EXPIRED; BCrypt hash seeded; capture hash and active refresh tokens; case input: 73 ASCII bytes; request/action: POST /api/users/change-password; bearer actor from Preconditions; currentPassword/newPassword/confirmPassword from TestData |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 500. Đối chiếu JWT claims, cookie/header transport, refresh-token rotation/revocation và khả năng đăng nhập bằng mật khẩu theo tình huống; không chấp nhận token/session cũ ngoài kỳ vọng. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: reject or support explicitly; no 500/truncate [Đối chiếu cho biến thể: new-73-byte: Actor=MEMBER_EXPIRED — 73 ASCII bytes] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: UsersController.ChangePassword; ChangePasswordRequest; UserService.ChangePasswordAsync. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 30. ID-PWD-0030 — Đổi mật khẩu tài khoản (`/api/users/change-password`) (new-100-char) [Actor=MEMBER_EXPIRED] — 100 ASCII chars [ID-PWD-0030]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 30 |
| 2 | **ID/Mã kiểm thử** | ID-PWD-0030 |
| 3 | **Tên kiểm thử** | Đổi mật khẩu tài khoản (`/api/users/change-password`) (new-100-char) [Actor=MEMBER_EXPIRED] — 100 ASCII chars [ID-PWD-0030] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Change password' khi 'new-100-char' bằng dữ liệu '100 ASCII chars'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Actor=MEMBER_EXPIRED; BCrypt hash seeded; capture hash and active refresh tokens |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: POST /api/users/change-password; bearer actor from Preconditions; currentPassword/newPassword/confirmPassword from TestData. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: new-100-char: Actor=MEMBER_EXPIRED — 100 ASCII chars]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture values: Actor=MEMBER_EXPIRED; BCrypt hash seeded; capture hash and active refresh tokens; case input: 100 ASCII chars; request/action: POST /api/users/change-password; bearer actor from Preconditions; currentPassword/newPassword/confirmPassword from TestData |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 500. Đối chiếu JWT claims, cookie/header transport, refresh-token rotation/revocation và khả năng đăng nhập bằng mật khẩu theo tình huống; không chấp nhận token/session cũ ngoài kỳ vọng. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: no 500/truncate; login matches accepted value [Đối chiếu cho biến thể: new-100-char: Actor=MEMBER_EXPIRED — 100 ASCII chars] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: UsersController.ChangePassword; ChangePasswordRequest; UserService.ChangePasswordAsync. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 31. ID-PWD-0031 — Đổi mật khẩu tài khoản (`/api/users/change-password`) (new-101-char) [Actor=MEMBER_EXPIRED] — 101 chars [ID-PWD-0031]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 31 |
| 2 | **ID/Mã kiểm thử** | ID-PWD-0031 |
| 3 | **Tên kiểm thử** | Đổi mật khẩu tài khoản (`/api/users/change-password`) (new-101-char) [Actor=MEMBER_EXPIRED] — 101 chars [ID-PWD-0031] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Change password' khi 'new-101-char' bằng dữ liệu '101 chars'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Actor=MEMBER_EXPIRED; BCrypt hash seeded; capture hash and active refresh tokens |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: POST /api/users/change-password; bearer actor from Preconditions; currentPassword/newPassword/confirmPassword from TestData. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: new-101-char: Actor=MEMBER_EXPIRED — 101 chars]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture values: Actor=MEMBER_EXPIRED; BCrypt hash seeded; capture hash and active refresh tokens; case input: 101 chars; request/action: POST /api/users/change-password; bearer actor from Preconditions; currentPassword/newPassword/confirmPassword from TestData |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 400. Đối chiếu JWT claims, cookie/header transport, refresh-token rotation/revocation và khả năng đăng nhập bằng mật khẩu theo tình huống; không chấp nhận token/session cũ ngoài kỳ vọng. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: 400 [Đối chiếu cho biến thể: new-101-char: Actor=MEMBER_EXPIRED — 101 chars] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: UsersController.ChangePassword; ChangePasswordRequest; UserService.ChangePasswordAsync. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 32. ID-PWD-0032 — Đổi mật khẩu tài khoản (`/api/users/change-password`) (confirm-mismatch) [Actor=MEMBER_EXPIRED] — confirm differs [ID-PWD-0032]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 32 |
| 2 | **ID/Mã kiểm thử** | ID-PWD-0032 |
| 3 | **Tên kiểm thử** | Đổi mật khẩu tài khoản (`/api/users/change-password`) (confirm-mismatch) [Actor=MEMBER_EXPIRED] — confirm differs [ID-PWD-0032] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Change password' khi 'confirm-mismatch' bằng dữ liệu 'confirm differs'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Actor=MEMBER_EXPIRED; BCrypt hash seeded; capture hash and active refresh tokens |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: POST /api/users/change-password; bearer actor from Preconditions; currentPassword/newPassword/confirmPassword from TestData. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: confirm-mismatch: Actor=MEMBER_EXPIRED — confirm differs]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture values: Actor=MEMBER_EXPIRED; BCrypt hash seeded; capture hash and active refresh tokens; case input: confirm differs; request/action: POST /api/users/change-password; bearer actor from Preconditions; currentPassword/newPassword/confirmPassword from TestData |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 400. Đối chiếu JWT claims, cookie/header transport, refresh-token rotation/revocation và khả năng đăng nhập bằng mật khẩu theo tình huống; không chấp nhận token/session cũ ngoài kỳ vọng. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: 400 Compare [Đối chiếu cho biến thể: confirm-mismatch: Actor=MEMBER_EXPIRED — confirm differs] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: UsersController.ChangePassword; ChangePasswordRequest; UserService.ChangePasswordAsync. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 33. ID-PWD-0033 — Đổi mật khẩu tài khoản (`/api/users/change-password`) (confirm-omitted) [Actor=MEMBER_EXPIRED] — omit confirm [ID-PWD-0033]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 33 |
| 2 | **ID/Mã kiểm thử** | ID-PWD-0033 |
| 3 | **Tên kiểm thử** | Đổi mật khẩu tài khoản (`/api/users/change-password`) (confirm-omitted) [Actor=MEMBER_EXPIRED] — omit confirm [ID-PWD-0033] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Change password' khi 'confirm-omitted' bằng dữ liệu 'omit confirm'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Actor=MEMBER_EXPIRED; BCrypt hash seeded; capture hash and active refresh tokens |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: POST /api/users/change-password; bearer actor from Preconditions; currentPassword/newPassword/confirmPassword from TestData. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: confirm-omitted: Actor=MEMBER_EXPIRED — omit confirm]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture values: Actor=MEMBER_EXPIRED; BCrypt hash seeded; capture hash and active refresh tokens; case input: omit confirm; request/action: POST /api/users/change-password; bearer actor from Preconditions; currentPassword/newPassword/confirmPassword from TestData |
| 8 | **Kết quả mong đợi** | Xác nhận phản hồi HTTP và trạng thái giao dịch khớp chính xác hợp đồng nguồn. Đối chiếu JWT claims, cookie/header transport, refresh-token rotation/revocation và khả năng đăng nhập bằng mật khẩu theo tình huống; không chấp nhận token/session cũ ngoài kỳ vọng. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: contract decision; currently not Required [Đối chiếu cho biến thể: confirm-omitted: Actor=MEMBER_EXPIRED — omit confirm] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: UsersController.ChangePassword; ChangePasswordRequest; UserService.ChangePasswordAsync. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 34. ID-PWD-0034 — Đổi mật khẩu tài khoản (`/api/users/change-password`) (new-whitespace) [Actor=MEMBER_EXPIRED] — new password spaces [ID-PWD-0034]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 34 |
| 2 | **ID/Mã kiểm thử** | ID-PWD-0034 |
| 3 | **Tên kiểm thử** | Đổi mật khẩu tài khoản (`/api/users/change-password`) (new-whitespace) [Actor=MEMBER_EXPIRED] — new password spaces [ID-PWD-0034] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Change password' khi 'new-whitespace' bằng dữ liệu 'new password spaces'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Actor=MEMBER_EXPIRED; BCrypt hash seeded; capture hash and active refresh tokens |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: POST /api/users/change-password; bearer actor from Preconditions; currentPassword/newPassword/confirmPassword from TestData. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: new-whitespace: Actor=MEMBER_EXPIRED — new password spaces]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture values: Actor=MEMBER_EXPIRED; BCrypt hash seeded; capture hash and active refresh tokens; case input: new password spaces; request/action: POST /api/users/change-password; bearer actor from Preconditions; currentPassword/newPassword/confirmPassword from TestData |
| 8 | **Kết quả mong đợi** | Xác nhận phản hồi HTTP và trạng thái giao dịch khớp chính xác hợp đồng nguồn. Đối chiếu JWT claims, cookie/header transport, refresh-token rotation/revocation và khả năng đăng nhập bằng mật khẩu theo tình huống; không chấp nhận token/session cũ ngoài kỳ vọng. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: validation/hash behavior explicit [Đối chiếu cho biến thể: new-whitespace: Actor=MEMBER_EXPIRED — new password spaces] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: UsersController.ChangePassword; ChangePasswordRequest; UserService.ChangePasswordAsync. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 35. ID-PWD-0035 — Đổi mật khẩu tài khoản (`/api/users/change-password`) (new-same-as-current) [Actor=MEMBER_EXPIRED] — same old and new [ID-PWD-0035]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 35 |
| 2 | **ID/Mã kiểm thử** | ID-PWD-0035 |
| 3 | **Tên kiểm thử** | Đổi mật khẩu tài khoản (`/api/users/change-password`) (new-same-as-current) [Actor=MEMBER_EXPIRED] — same old and new [ID-PWD-0035] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Change password' khi 'new-same-as-current' bằng dữ liệu 'same old and new'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Actor=MEMBER_EXPIRED; BCrypt hash seeded; capture hash and active refresh tokens |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: POST /api/users/change-password; bearer actor from Preconditions; currentPassword/newPassword/confirmPassword from TestData. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: new-same-as-current: Actor=MEMBER_EXPIRED — same old and new]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture values: Actor=MEMBER_EXPIRED; BCrypt hash seeded; capture hash and active refresh tokens; case input: same old and new; request/action: POST /api/users/change-password; bearer actor from Preconditions; currentPassword/newPassword/confirmPassword from TestData |
| 8 | **Kết quả mong đợi** | Xác nhận phản hồi HTTP và trạng thái giao dịch khớp chính xác hợp đồng nguồn. Đối chiếu JWT claims, cookie/header transport, refresh-token rotation/revocation và khả năng đăng nhập bằng mật khẩu theo tình huống; không chấp nhận token/session cũ ngoài kỳ vọng. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: policy decision; never corrupt hash [Đối chiếu cho biến thể: new-same-as-current: Actor=MEMBER_EXPIRED — same old and new] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: UsersController.ChangePassword; ChangePasswordRequest; UserService.ChangePasswordAsync. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 36. ID-PWD-0036 — Đổi mật khẩu tài khoản (`/api/users/change-password`) (new-unicode-under-72-bytes) [Actor=MEMBER_EXPIRED] — Unicode new password <=72 UTF-8 bytes [ID-PWD-0036]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 36 |
| 2 | **ID/Mã kiểm thử** | ID-PWD-0036 |
| 3 | **Tên kiểm thử** | Đổi mật khẩu tài khoản (`/api/users/change-password`) (new-unicode-under-72-bytes) [Actor=MEMBER_EXPIRED] — Unicode new password <=72 UTF-8 bytes [ID-PWD-0036] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Change password' khi 'new-unicode-under-72-bytes' bằng dữ liệu 'Unicode new password <=72 UTF-8 bytes'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Actor=MEMBER_EXPIRED; BCrypt hash seeded; capture hash and active refresh tokens |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: POST /api/users/change-password; bearer actor from Preconditions; currentPassword/newPassword/confirmPassword from TestData. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: new-unicode-under-72-bytes: Actor=MEMBER_EXPIRED — Unicode new password <=72 UTF-8 bytes]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture values: Actor=MEMBER_EXPIRED; BCrypt hash seeded; capture hash and active refresh tokens; case input: Unicode new password <=72 UTF-8 bytes; request/action: POST /api/users/change-password; bearer actor from Preconditions; currentPassword/newPassword/confirmPassword from TestData |
| 8 | **Kết quả mong đợi** | Xác nhận phản hồi HTTP và trạng thái giao dịch khớp chính xác hợp đồng nguồn. Đối chiếu JWT claims, cookie/header transport, refresh-token rotation/revocation và khả năng đăng nhập bằng mật khẩu theo tình huống; không chấp nhận token/session cũ ngoài kỳ vọng. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: hash and verify same UTF-8 value [Đối chiếu cho biến thể: new-unicode-under-72-bytes: Actor=MEMBER_EXPIRED — Unicode new password <=72 UTF-8 bytes] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: UsersController.ChangePassword; ChangePasswordRequest; UserService.ChangePasswordAsync. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 37. ID-PWD-0037 — Đổi mật khẩu tài khoản (`/api/users/change-password`) (new-unicode-over-72-bytes) [Actor=MEMBER_EXPIRED] — Unicode new password >72 UTF-8 bytes [ID-PWD-0037]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 37 |
| 2 | **ID/Mã kiểm thử** | ID-PWD-0037 |
| 3 | **Tên kiểm thử** | Đổi mật khẩu tài khoản (`/api/users/change-password`) (new-unicode-over-72-bytes) [Actor=MEMBER_EXPIRED] — Unicode new password >72 UTF-8 bytes [ID-PWD-0037] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Change password' khi 'new-unicode-over-72-bytes' bằng dữ liệu 'Unicode new password >72 UTF-8 bytes'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Actor=MEMBER_EXPIRED; BCrypt hash seeded; capture hash and active refresh tokens |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: POST /api/users/change-password; bearer actor from Preconditions; currentPassword/newPassword/confirmPassword from TestData. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: new-unicode-over-72-bytes: Actor=MEMBER_EXPIRED — Unicode new password >72 UTF-8 bytes]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture values: Actor=MEMBER_EXPIRED; BCrypt hash seeded; capture hash and active refresh tokens; case input: Unicode new password >72 UTF-8 bytes; request/action: POST /api/users/change-password; bearer actor from Preconditions; currentPassword/newPassword/confirmPassword from TestData |
| 8 | **Kết quả mong đợi** | Xác nhận phản hồi HTTP và trạng thái giao dịch khớp chính xác hợp đồng nguồn. Đối chiếu JWT claims, cookie/header transport, refresh-token rotation/revocation và khả năng đăng nhập bằng mật khẩu theo tình huống; không chấp nhận token/session cũ ngoài kỳ vọng. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: explicit rejection/support; no truncation [Đối chiếu cho biến thể: new-unicode-over-72-bytes: Actor=MEMBER_EXPIRED — Unicode new password >72 UTF-8 bytes] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: UsersController.ChangePassword; ChangePasswordRequest; UserService.ChangePasswordAsync. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 38. ID-PWD-0038 — Đổi mật khẩu tài khoản (`/api/users/change-password`) (mass-assignment) [Actor=MEMBER_EXPIRED] — extra userId/role/passwordHash [ID-PWD-0038]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 38 |
| 2 | **ID/Mã kiểm thử** | ID-PWD-0038 |
| 3 | **Tên kiểm thử** | Đổi mật khẩu tài khoản (`/api/users/change-password`) (mass-assignment) [Actor=MEMBER_EXPIRED] — extra userId/role/passwordHash [ID-PWD-0038] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Change password' khi 'mass-assignment' bằng dữ liệu 'extra userId/role/passwordHash'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Actor=MEMBER_EXPIRED; BCrypt hash seeded; capture hash and active refresh tokens |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: POST /api/users/change-password; bearer actor from Preconditions; currentPassword/newPassword/confirmPassword from TestData. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: mass-assignment: Actor=MEMBER_EXPIRED — extra userId/role/passwordHash]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture values: Actor=MEMBER_EXPIRED; BCrypt hash seeded; capture hash and active refresh tokens; case input: extra userId/role/passwordHash; request/action: POST /api/users/change-password; bearer actor from Preconditions; currentPassword/newPassword/confirmPassword from TestData |
| 8 | **Kết quả mong đợi** | Xác nhận phản hồi HTTP và trạng thái giao dịch khớp chính xác hợp đồng nguồn. Đối chiếu JWT claims, cookie/header transport, refresh-token rotation/revocation và khả năng đăng nhập bằng mật khẩu theo tình huống; không chấp nhận token/session cũ ngoài kỳ vọng. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: only NewPassword changes hash for JWT subject [Đối chiếu cho biến thể: mass-assignment: Actor=MEMBER_EXPIRED — extra userId/role/passwordHash] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: UsersController.ChangePassword; ChangePasswordRequest; UserService.ChangePasswordAsync. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 39. ID-PWD-0039 — Đổi mật khẩu tài khoản (`/api/users/change-password`) (refresh-session-survival) [Actor=MEMBER_EXPIRED] — valid password change with existing refresh token [ID-PWD-0039]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 39 |
| 2 | **ID/Mã kiểm thử** | ID-PWD-0039 |
| 3 | **Tên kiểm thử** | Đổi mật khẩu tài khoản (`/api/users/change-password`) (refresh-session-survival) [Actor=MEMBER_EXPIRED] — valid password change with existing refresh token [ID-PWD-0039] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Change password' khi 'refresh-session-survival' bằng dữ liệu 'valid password change with existing refresh token'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Actor=MEMBER_EXPIRED; BCrypt hash seeded; capture hash and active refresh tokens |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: POST /api/users/change-password; bearer actor from Preconditions; currentPassword/newPassword/confirmPassword from TestData. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: refresh-session-survival: Actor=MEMBER_EXPIRED — valid password change with existing refresh token]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture values: Actor=MEMBER_EXPIRED; BCrypt hash seeded; capture hash and active refresh tokens; case input: valid password change with existing refresh token; request/action: POST /api/users/change-password; bearer actor from Preconditions; currentPassword/newPassword/confirmPassword from TestData |
| 8 | **Kết quả mong đợi** | Xác nhận phản hồi HTTP và trạng thái giao dịch khớp chính xác hợp đồng nguồn. Đối chiếu JWT claims, cookie/header transport, refresh-token rotation/revocation và khả năng đăng nhập bằng mật khẩu theo tình huống; không chấp nhận token/session cũ ngoài kỳ vọng. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: record current behavior; token policy decision [Đối chiếu cho biến thể: refresh-session-survival: Actor=MEMBER_EXPIRED — valid password change with existing refresh token] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: UsersController.ChangePassword; ChangePasswordRequest; UserService.ChangePasswordAsync. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 40. ID-PWD-0040 — Đổi mật khẩu tài khoản (`/api/users/change-password`) (persistence-error) [Actor=MEMBER_EXPIRED] — DB SaveChanges fails after hash change [ID-PWD-0040]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 40 |
| 2 | **ID/Mã kiểm thử** | ID-PWD-0040 |
| 3 | **Tên kiểm thử** | Đổi mật khẩu tài khoản (`/api/users/change-password`) (persistence-error) [Actor=MEMBER_EXPIRED] — DB SaveChanges fails after hash change [ID-PWD-0040] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Change password' khi 'persistence-error' bằng dữ liệu 'DB SaveChanges fails after hash change'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Actor=MEMBER_EXPIRED; BCrypt hash seeded; capture hash and active refresh tokens |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: POST /api/users/change-password; bearer actor from Preconditions; currentPassword/newPassword/confirmPassword from TestData. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: persistence-error: Actor=MEMBER_EXPIRED — DB SaveChanges fails after hash change]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture values: Actor=MEMBER_EXPIRED; BCrypt hash seeded; capture hash and active refresh tokens; case input: DB SaveChanges fails after hash change; request/action: POST /api/users/change-password; bearer actor from Preconditions; currentPassword/newPassword/confirmPassword from TestData |
| 8 | **Kết quả mong đợi** | Xác nhận phản hồi HTTP và trạng thái giao dịch khớp chính xác hợp đồng nguồn. Đối chiếu JWT claims, cookie/header transport, refresh-token rotation/revocation và khả năng đăng nhập bằng mật khẩu theo tình huống; không chấp nhận token/session cũ ngoài kỳ vọng. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: no success response; original hash/data remains transactionally consistent [Đối chiếu cho biến thể: persistence-error: Actor=MEMBER_EXPIRED — DB SaveChanges fails after hash change] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: UsersController.ChangePassword; ChangePasswordRequest; UserService.ChangePasswordAsync. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 41. ID-PWD-0041 — Đổi mật khẩu tài khoản (`/api/users/change-password`) (valid-change) [Actor=CHEF] — current correct; new QaNewPass#2026!; confirm matches [ID-PWD-0041]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 41 |
| 2 | **ID/Mã kiểm thử** | ID-PWD-0041 |
| 3 | **Tên kiểm thử** | Đổi mật khẩu tài khoản (`/api/users/change-password`) (valid-change) [Actor=CHEF] — current correct; new QaNewPass#2026!; confirm matches [ID-PWD-0041] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Change password' khi 'valid-change' bằng dữ liệu 'current correct; new QaNewPass#2026!; confirm matches'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Actor=CHEF; BCrypt hash seeded; capture hash and active refresh tokens |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: POST /api/users/change-password; bearer actor from Preconditions; currentPassword/newPassword/confirmPassword from TestData. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: valid-change: Actor=CHEF — current correct; new QaNewPass#2026!; confirm matches]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture values: Actor=CHEF; BCrypt hash seeded; capture hash and active refresh tokens; case input: current correct; new QaNewPass#2026!; confirm matches; request/action: POST /api/users/change-password; bearer actor from Preconditions; currentPassword/newPassword/confirmPassword from TestData |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 200. Đối chiếu JWT claims, cookie/header transport, refresh-token rotation/revocation và khả năng đăng nhập bằng mật khẩu theo tình huống; không chấp nhận token/session cũ ngoài kỳ vọng. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: 200; new password verifies [Đối chiếu cho biến thể: valid-change: Actor=CHEF — current correct; new QaNewPass#2026!; confirm matches] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: UsersController.ChangePassword; ChangePasswordRequest; UserService.ChangePasswordAsync. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 42. ID-PWD-0042 — Đổi mật khẩu tài khoản (`/api/users/change-password`) (wrong-current) [Actor=CHEF] — current wrong [ID-PWD-0042]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 42 |
| 2 | **ID/Mã kiểm thử** | ID-PWD-0042 |
| 3 | **Tên kiểm thử** | Đổi mật khẩu tài khoản (`/api/users/change-password`) (wrong-current) [Actor=CHEF] — current wrong [ID-PWD-0042] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Change password' khi 'wrong-current' bằng dữ liệu 'current wrong'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Actor=CHEF; BCrypt hash seeded; capture hash and active refresh tokens |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: POST /api/users/change-password; bearer actor from Preconditions; currentPassword/newPassword/confirmPassword from TestData. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: wrong-current: Actor=CHEF — current wrong]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture values: Actor=CHEF; BCrypt hash seeded; capture hash and active refresh tokens; case input: current wrong; request/action: POST /api/users/change-password; bearer actor from Preconditions; currentPassword/newPassword/confirmPassword from TestData |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 400. Đối chiếu JWT claims, cookie/header transport, refresh-token rotation/revocation và khả năng đăng nhập bằng mật khẩu theo tình huống; không chấp nhận token/session cũ ngoài kỳ vọng. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: 400; hash unchanged [Đối chiếu cho biến thể: wrong-current: Actor=CHEF — current wrong] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: UsersController.ChangePassword; ChangePasswordRequest; UserService.ChangePasswordAsync. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 43. ID-PWD-0043 — Đổi mật khẩu tài khoản (`/api/users/change-password`) (current-omitted) [Actor=CHEF] — omit currentPassword [ID-PWD-0043]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 43 |
| 2 | **ID/Mã kiểm thử** | ID-PWD-0043 |
| 3 | **Tên kiểm thử** | Đổi mật khẩu tài khoản (`/api/users/change-password`) (current-omitted) [Actor=CHEF] — omit currentPassword [ID-PWD-0043] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Change password' khi 'current-omitted' bằng dữ liệu 'omit currentPassword'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Actor=CHEF; BCrypt hash seeded; capture hash and active refresh tokens |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: POST /api/users/change-password; bearer actor from Preconditions; currentPassword/newPassword/confirmPassword from TestData. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: current-omitted: Actor=CHEF — omit currentPassword]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture values: Actor=CHEF; BCrypt hash seeded; capture hash and active refresh tokens; case input: omit currentPassword; request/action: POST /api/users/change-password; bearer actor from Preconditions; currentPassword/newPassword/confirmPassword from TestData |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 400. Đối chiếu JWT claims, cookie/header transport, refresh-token rotation/revocation và khả năng đăng nhập bằng mật khẩu theo tình huống; không chấp nhận token/session cũ ngoài kỳ vọng. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: 400 [Đối chiếu cho biến thể: current-omitted: Actor=CHEF — omit currentPassword] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: UsersController.ChangePassword; ChangePasswordRequest; UserService.ChangePasswordAsync. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 44. ID-PWD-0044 — Đổi mật khẩu tài khoản (`/api/users/change-password`) (new-omitted) [Actor=CHEF] — omit newPassword [ID-PWD-0044]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 44 |
| 2 | **ID/Mã kiểm thử** | ID-PWD-0044 |
| 3 | **Tên kiểm thử** | Đổi mật khẩu tài khoản (`/api/users/change-password`) (new-omitted) [Actor=CHEF] — omit newPassword [ID-PWD-0044] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Change password' khi 'new-omitted' bằng dữ liệu 'omit newPassword'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Actor=CHEF; BCrypt hash seeded; capture hash and active refresh tokens |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: POST /api/users/change-password; bearer actor from Preconditions; currentPassword/newPassword/confirmPassword from TestData. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: new-omitted: Actor=CHEF — omit newPassword]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture values: Actor=CHEF; BCrypt hash seeded; capture hash and active refresh tokens; case input: omit newPassword; request/action: POST /api/users/change-password; bearer actor from Preconditions; currentPassword/newPassword/confirmPassword from TestData |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 400. Đối chiếu JWT claims, cookie/header transport, refresh-token rotation/revocation và khả năng đăng nhập bằng mật khẩu theo tình huống; không chấp nhận token/session cũ ngoài kỳ vọng. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: 400 [Đối chiếu cho biến thể: new-omitted: Actor=CHEF — omit newPassword] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: UsersController.ChangePassword; ChangePasswordRequest; UserService.ChangePasswordAsync. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 45. ID-PWD-0045 — Đổi mật khẩu tài khoản (`/api/users/change-password`) (new-empty) [Actor=CHEF] — newPassword empty [ID-PWD-0045]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 45 |
| 2 | **ID/Mã kiểm thử** | ID-PWD-0045 |
| 3 | **Tên kiểm thử** | Đổi mật khẩu tài khoản (`/api/users/change-password`) (new-empty) [Actor=CHEF] — newPassword empty [ID-PWD-0045] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Change password' khi 'new-empty' bằng dữ liệu 'newPassword empty'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Actor=CHEF; BCrypt hash seeded; capture hash and active refresh tokens |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: POST /api/users/change-password; bearer actor from Preconditions; currentPassword/newPassword/confirmPassword from TestData. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: new-empty: Actor=CHEF — newPassword empty]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture values: Actor=CHEF; BCrypt hash seeded; capture hash and active refresh tokens; case input: newPassword empty; request/action: POST /api/users/change-password; bearer actor from Preconditions; currentPassword/newPassword/confirmPassword from TestData |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 400. Đối chiếu JWT claims, cookie/header transport, refresh-token rotation/revocation và khả năng đăng nhập bằng mật khẩu theo tình huống; không chấp nhận token/session cũ ngoài kỳ vọng. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: 400 [Đối chiếu cho biến thể: new-empty: Actor=CHEF — newPassword empty] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: UsersController.ChangePassword; ChangePasswordRequest; UserService.ChangePasswordAsync. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 46. ID-PWD-0046 — Đổi mật khẩu tài khoản (`/api/users/change-password`) (new-5-char) [Actor=CHEF] — newPassword 5 chars [ID-PWD-0046]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 46 |
| 2 | **ID/Mã kiểm thử** | ID-PWD-0046 |
| 3 | **Tên kiểm thử** | Đổi mật khẩu tài khoản (`/api/users/change-password`) (new-5-char) [Actor=CHEF] — newPassword 5 chars [ID-PWD-0046] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Change password' khi 'new-5-char' bằng dữ liệu 'newPassword 5 chars'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Actor=CHEF; BCrypt hash seeded; capture hash and active refresh tokens |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: POST /api/users/change-password; bearer actor from Preconditions; currentPassword/newPassword/confirmPassword from TestData. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: new-5-char: Actor=CHEF — newPassword 5 chars]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture values: Actor=CHEF; BCrypt hash seeded; capture hash and active refresh tokens; case input: newPassword 5 chars; request/action: POST /api/users/change-password; bearer actor from Preconditions; currentPassword/newPassword/confirmPassword from TestData |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 400. Đối chiếu JWT claims, cookie/header transport, refresh-token rotation/revocation và khả năng đăng nhập bằng mật khẩu theo tình huống; không chấp nhận token/session cũ ngoài kỳ vọng. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: 400 [Đối chiếu cho biến thể: new-5-char: Actor=CHEF — newPassword 5 chars] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: UsersController.ChangePassword; ChangePasswordRequest; UserService.ChangePasswordAsync. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 47. ID-PWD-0047 — Đổi mật khẩu tài khoản (`/api/users/change-password`) (new-6-char) [Actor=CHEF] — newPassword 6 chars [ID-PWD-0047]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 47 |
| 2 | **ID/Mã kiểm thử** | ID-PWD-0047 |
| 3 | **Tên kiểm thử** | Đổi mật khẩu tài khoản (`/api/users/change-password`) (new-6-char) [Actor=CHEF] — newPassword 6 chars [ID-PWD-0047] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Change password' khi 'new-6-char' bằng dữ liệu 'newPassword 6 chars'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Actor=CHEF; BCrypt hash seeded; capture hash and active refresh tokens |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: POST /api/users/change-password; bearer actor from Preconditions; currentPassword/newPassword/confirmPassword from TestData. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: new-6-char: Actor=CHEF — newPassword 6 chars]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture values: Actor=CHEF; BCrypt hash seeded; capture hash and active refresh tokens; case input: newPassword 6 chars; request/action: POST /api/users/change-password; bearer actor from Preconditions; currentPassword/newPassword/confirmPassword from TestData |
| 8 | **Kết quả mong đợi** | Xác nhận phản hồi HTTP và trạng thái giao dịch khớp chính xác hợp đồng nguồn. Đối chiếu JWT claims, cookie/header transport, refresh-token rotation/revocation và khả năng đăng nhập bằng mật khẩu theo tình huống; không chấp nhận token/session cũ ngoài kỳ vọng. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: controlled hash/login behavior [Đối chiếu cho biến thể: new-6-char: Actor=CHEF — newPassword 6 chars] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: UsersController.ChangePassword; ChangePasswordRequest; UserService.ChangePasswordAsync. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 48. ID-PWD-0048 — Đổi mật khẩu tài khoản (`/api/users/change-password`) (new-72-byte) [Actor=CHEF] — 72 ASCII bytes [ID-PWD-0048]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 48 |
| 2 | **ID/Mã kiểm thử** | ID-PWD-0048 |
| 3 | **Tên kiểm thử** | Đổi mật khẩu tài khoản (`/api/users/change-password`) (new-72-byte) [Actor=CHEF] — 72 ASCII bytes [ID-PWD-0048] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Change password' khi 'new-72-byte' bằng dữ liệu '72 ASCII bytes'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Actor=CHEF; BCrypt hash seeded; capture hash and active refresh tokens |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: POST /api/users/change-password; bearer actor from Preconditions; currentPassword/newPassword/confirmPassword from TestData. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: new-72-byte: Actor=CHEF — 72 ASCII bytes]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture values: Actor=CHEF; BCrypt hash seeded; capture hash and active refresh tokens; case input: 72 ASCII bytes; request/action: POST /api/users/change-password; bearer actor from Preconditions; currentPassword/newPassword/confirmPassword from TestData |
| 8 | **Kết quả mong đợi** | Xác nhận đúng kết quả worker/service; nếu không có HTTP response, ghi exception/retry/ACK. Đối chiếu JWT claims, cookie/header transport, refresh-token rotation/revocation và khả năng đăng nhập bằng mật khẩu theo tình huống; không chấp nhận token/session cũ ngoài kỳ vọng. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: hash exact password and login succeeds [Đối chiếu cho biến thể: new-72-byte: Actor=CHEF — 72 ASCII bytes] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: UsersController.ChangePassword; ChangePasswordRequest; UserService.ChangePasswordAsync. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 49. ID-PWD-0049 — Đổi mật khẩu tài khoản (`/api/users/change-password`) (new-73-byte) [Actor=CHEF] — 73 ASCII bytes [ID-PWD-0049]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 49 |
| 2 | **ID/Mã kiểm thử** | ID-PWD-0049 |
| 3 | **Tên kiểm thử** | Đổi mật khẩu tài khoản (`/api/users/change-password`) (new-73-byte) [Actor=CHEF] — 73 ASCII bytes [ID-PWD-0049] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Change password' khi 'new-73-byte' bằng dữ liệu '73 ASCII bytes'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Actor=CHEF; BCrypt hash seeded; capture hash and active refresh tokens |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: POST /api/users/change-password; bearer actor from Preconditions; currentPassword/newPassword/confirmPassword from TestData. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: new-73-byte: Actor=CHEF — 73 ASCII bytes]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture values: Actor=CHEF; BCrypt hash seeded; capture hash and active refresh tokens; case input: 73 ASCII bytes; request/action: POST /api/users/change-password; bearer actor from Preconditions; currentPassword/newPassword/confirmPassword from TestData |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 500. Đối chiếu JWT claims, cookie/header transport, refresh-token rotation/revocation và khả năng đăng nhập bằng mật khẩu theo tình huống; không chấp nhận token/session cũ ngoài kỳ vọng. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: reject or support explicitly; no 500/truncate [Đối chiếu cho biến thể: new-73-byte: Actor=CHEF — 73 ASCII bytes] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: UsersController.ChangePassword; ChangePasswordRequest; UserService.ChangePasswordAsync. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 50. ID-PWD-0050 — Đổi mật khẩu tài khoản (`/api/users/change-password`) (new-100-char) [Actor=CHEF] — 100 ASCII chars [ID-PWD-0050]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 50 |
| 2 | **ID/Mã kiểm thử** | ID-PWD-0050 |
| 3 | **Tên kiểm thử** | Đổi mật khẩu tài khoản (`/api/users/change-password`) (new-100-char) [Actor=CHEF] — 100 ASCII chars [ID-PWD-0050] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Change password' khi 'new-100-char' bằng dữ liệu '100 ASCII chars'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Actor=CHEF; BCrypt hash seeded; capture hash and active refresh tokens |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: POST /api/users/change-password; bearer actor from Preconditions; currentPassword/newPassword/confirmPassword from TestData. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: new-100-char: Actor=CHEF — 100 ASCII chars]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture values: Actor=CHEF; BCrypt hash seeded; capture hash and active refresh tokens; case input: 100 ASCII chars; request/action: POST /api/users/change-password; bearer actor from Preconditions; currentPassword/newPassword/confirmPassword from TestData |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 500. Đối chiếu JWT claims, cookie/header transport, refresh-token rotation/revocation và khả năng đăng nhập bằng mật khẩu theo tình huống; không chấp nhận token/session cũ ngoài kỳ vọng. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: no 500/truncate; login matches accepted value [Đối chiếu cho biến thể: new-100-char: Actor=CHEF — 100 ASCII chars] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: UsersController.ChangePassword; ChangePasswordRequest; UserService.ChangePasswordAsync. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 51. ID-PWD-0051 — Đổi mật khẩu tài khoản (`/api/users/change-password`) (new-101-char) [Actor=CHEF] — 101 chars [ID-PWD-0051]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 51 |
| 2 | **ID/Mã kiểm thử** | ID-PWD-0051 |
| 3 | **Tên kiểm thử** | Đổi mật khẩu tài khoản (`/api/users/change-password`) (new-101-char) [Actor=CHEF] — 101 chars [ID-PWD-0051] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Change password' khi 'new-101-char' bằng dữ liệu '101 chars'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Actor=CHEF; BCrypt hash seeded; capture hash and active refresh tokens |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: POST /api/users/change-password; bearer actor from Preconditions; currentPassword/newPassword/confirmPassword from TestData. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: new-101-char: Actor=CHEF — 101 chars]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture values: Actor=CHEF; BCrypt hash seeded; capture hash and active refresh tokens; case input: 101 chars; request/action: POST /api/users/change-password; bearer actor from Preconditions; currentPassword/newPassword/confirmPassword from TestData |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 400. Đối chiếu JWT claims, cookie/header transport, refresh-token rotation/revocation và khả năng đăng nhập bằng mật khẩu theo tình huống; không chấp nhận token/session cũ ngoài kỳ vọng. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: 400 [Đối chiếu cho biến thể: new-101-char: Actor=CHEF — 101 chars] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: UsersController.ChangePassword; ChangePasswordRequest; UserService.ChangePasswordAsync. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 52. ID-PWD-0052 — Đổi mật khẩu tài khoản (`/api/users/change-password`) (confirm-mismatch) [Actor=CHEF] — confirm differs [ID-PWD-0052]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 52 |
| 2 | **ID/Mã kiểm thử** | ID-PWD-0052 |
| 3 | **Tên kiểm thử** | Đổi mật khẩu tài khoản (`/api/users/change-password`) (confirm-mismatch) [Actor=CHEF] — confirm differs [ID-PWD-0052] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Change password' khi 'confirm-mismatch' bằng dữ liệu 'confirm differs'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Actor=CHEF; BCrypt hash seeded; capture hash and active refresh tokens |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: POST /api/users/change-password; bearer actor from Preconditions; currentPassword/newPassword/confirmPassword from TestData. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: confirm-mismatch: Actor=CHEF — confirm differs]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture values: Actor=CHEF; BCrypt hash seeded; capture hash and active refresh tokens; case input: confirm differs; request/action: POST /api/users/change-password; bearer actor from Preconditions; currentPassword/newPassword/confirmPassword from TestData |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 400. Đối chiếu JWT claims, cookie/header transport, refresh-token rotation/revocation và khả năng đăng nhập bằng mật khẩu theo tình huống; không chấp nhận token/session cũ ngoài kỳ vọng. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: 400 Compare [Đối chiếu cho biến thể: confirm-mismatch: Actor=CHEF — confirm differs] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: UsersController.ChangePassword; ChangePasswordRequest; UserService.ChangePasswordAsync. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 53. ID-PWD-0053 — Đổi mật khẩu tài khoản (`/api/users/change-password`) (confirm-omitted) [Actor=CHEF] — omit confirm [ID-PWD-0053]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 53 |
| 2 | **ID/Mã kiểm thử** | ID-PWD-0053 |
| 3 | **Tên kiểm thử** | Đổi mật khẩu tài khoản (`/api/users/change-password`) (confirm-omitted) [Actor=CHEF] — omit confirm [ID-PWD-0053] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Change password' khi 'confirm-omitted' bằng dữ liệu 'omit confirm'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Actor=CHEF; BCrypt hash seeded; capture hash and active refresh tokens |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: POST /api/users/change-password; bearer actor from Preconditions; currentPassword/newPassword/confirmPassword from TestData. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: confirm-omitted: Actor=CHEF — omit confirm]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture values: Actor=CHEF; BCrypt hash seeded; capture hash and active refresh tokens; case input: omit confirm; request/action: POST /api/users/change-password; bearer actor from Preconditions; currentPassword/newPassword/confirmPassword from TestData |
| 8 | **Kết quả mong đợi** | Xác nhận phản hồi HTTP và trạng thái giao dịch khớp chính xác hợp đồng nguồn. Đối chiếu JWT claims, cookie/header transport, refresh-token rotation/revocation và khả năng đăng nhập bằng mật khẩu theo tình huống; không chấp nhận token/session cũ ngoài kỳ vọng. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: contract decision; currently not Required [Đối chiếu cho biến thể: confirm-omitted: Actor=CHEF — omit confirm] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: UsersController.ChangePassword; ChangePasswordRequest; UserService.ChangePasswordAsync. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 54. ID-PWD-0054 — Đổi mật khẩu tài khoản (`/api/users/change-password`) (new-whitespace) [Actor=CHEF] — new password spaces [ID-PWD-0054]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 54 |
| 2 | **ID/Mã kiểm thử** | ID-PWD-0054 |
| 3 | **Tên kiểm thử** | Đổi mật khẩu tài khoản (`/api/users/change-password`) (new-whitespace) [Actor=CHEF] — new password spaces [ID-PWD-0054] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Change password' khi 'new-whitespace' bằng dữ liệu 'new password spaces'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Actor=CHEF; BCrypt hash seeded; capture hash and active refresh tokens |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: POST /api/users/change-password; bearer actor from Preconditions; currentPassword/newPassword/confirmPassword from TestData. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: new-whitespace: Actor=CHEF — new password spaces]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture values: Actor=CHEF; BCrypt hash seeded; capture hash and active refresh tokens; case input: new password spaces; request/action: POST /api/users/change-password; bearer actor from Preconditions; currentPassword/newPassword/confirmPassword from TestData |
| 8 | **Kết quả mong đợi** | Xác nhận phản hồi HTTP và trạng thái giao dịch khớp chính xác hợp đồng nguồn. Đối chiếu JWT claims, cookie/header transport, refresh-token rotation/revocation và khả năng đăng nhập bằng mật khẩu theo tình huống; không chấp nhận token/session cũ ngoài kỳ vọng. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: validation/hash behavior explicit [Đối chiếu cho biến thể: new-whitespace: Actor=CHEF — new password spaces] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: UsersController.ChangePassword; ChangePasswordRequest; UserService.ChangePasswordAsync. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 55. ID-PWD-0055 — Đổi mật khẩu tài khoản (`/api/users/change-password`) (new-same-as-current) [Actor=CHEF] — same old and new [ID-PWD-0055]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 55 |
| 2 | **ID/Mã kiểm thử** | ID-PWD-0055 |
| 3 | **Tên kiểm thử** | Đổi mật khẩu tài khoản (`/api/users/change-password`) (new-same-as-current) [Actor=CHEF] — same old and new [ID-PWD-0055] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Change password' khi 'new-same-as-current' bằng dữ liệu 'same old and new'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Actor=CHEF; BCrypt hash seeded; capture hash and active refresh tokens |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: POST /api/users/change-password; bearer actor from Preconditions; currentPassword/newPassword/confirmPassword from TestData. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: new-same-as-current: Actor=CHEF — same old and new]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture values: Actor=CHEF; BCrypt hash seeded; capture hash and active refresh tokens; case input: same old and new; request/action: POST /api/users/change-password; bearer actor from Preconditions; currentPassword/newPassword/confirmPassword from TestData |
| 8 | **Kết quả mong đợi** | Xác nhận phản hồi HTTP và trạng thái giao dịch khớp chính xác hợp đồng nguồn. Đối chiếu JWT claims, cookie/header transport, refresh-token rotation/revocation và khả năng đăng nhập bằng mật khẩu theo tình huống; không chấp nhận token/session cũ ngoài kỳ vọng. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: policy decision; never corrupt hash [Đối chiếu cho biến thể: new-same-as-current: Actor=CHEF — same old and new] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: UsersController.ChangePassword; ChangePasswordRequest; UserService.ChangePasswordAsync. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 56. ID-PWD-0056 — Đổi mật khẩu tài khoản (`/api/users/change-password`) (new-unicode-under-72-bytes) [Actor=CHEF] — Unicode new password <=72 UTF-8 bytes [ID-PWD-0056]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 56 |
| 2 | **ID/Mã kiểm thử** | ID-PWD-0056 |
| 3 | **Tên kiểm thử** | Đổi mật khẩu tài khoản (`/api/users/change-password`) (new-unicode-under-72-bytes) [Actor=CHEF] — Unicode new password <=72 UTF-8 bytes [ID-PWD-0056] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Change password' khi 'new-unicode-under-72-bytes' bằng dữ liệu 'Unicode new password <=72 UTF-8 bytes'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Actor=CHEF; BCrypt hash seeded; capture hash and active refresh tokens |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: POST /api/users/change-password; bearer actor from Preconditions; currentPassword/newPassword/confirmPassword from TestData. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: new-unicode-under-72-bytes: Actor=CHEF — Unicode new password <=72 UTF-8 bytes]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture values: Actor=CHEF; BCrypt hash seeded; capture hash and active refresh tokens; case input: Unicode new password <=72 UTF-8 bytes; request/action: POST /api/users/change-password; bearer actor from Preconditions; currentPassword/newPassword/confirmPassword from TestData |
| 8 | **Kết quả mong đợi** | Xác nhận phản hồi HTTP và trạng thái giao dịch khớp chính xác hợp đồng nguồn. Đối chiếu JWT claims, cookie/header transport, refresh-token rotation/revocation và khả năng đăng nhập bằng mật khẩu theo tình huống; không chấp nhận token/session cũ ngoài kỳ vọng. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: hash and verify same UTF-8 value [Đối chiếu cho biến thể: new-unicode-under-72-bytes: Actor=CHEF — Unicode new password <=72 UTF-8 bytes] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: UsersController.ChangePassword; ChangePasswordRequest; UserService.ChangePasswordAsync. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 57. ID-PWD-0057 — Đổi mật khẩu tài khoản (`/api/users/change-password`) (new-unicode-over-72-bytes) [Actor=CHEF] — Unicode new password >72 UTF-8 bytes [ID-PWD-0057]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 57 |
| 2 | **ID/Mã kiểm thử** | ID-PWD-0057 |
| 3 | **Tên kiểm thử** | Đổi mật khẩu tài khoản (`/api/users/change-password`) (new-unicode-over-72-bytes) [Actor=CHEF] — Unicode new password >72 UTF-8 bytes [ID-PWD-0057] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Change password' khi 'new-unicode-over-72-bytes' bằng dữ liệu 'Unicode new password >72 UTF-8 bytes'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Actor=CHEF; BCrypt hash seeded; capture hash and active refresh tokens |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: POST /api/users/change-password; bearer actor from Preconditions; currentPassword/newPassword/confirmPassword from TestData. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: new-unicode-over-72-bytes: Actor=CHEF — Unicode new password >72 UTF-8 bytes]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture values: Actor=CHEF; BCrypt hash seeded; capture hash and active refresh tokens; case input: Unicode new password >72 UTF-8 bytes; request/action: POST /api/users/change-password; bearer actor from Preconditions; currentPassword/newPassword/confirmPassword from TestData |
| 8 | **Kết quả mong đợi** | Xác nhận phản hồi HTTP và trạng thái giao dịch khớp chính xác hợp đồng nguồn. Đối chiếu JWT claims, cookie/header transport, refresh-token rotation/revocation và khả năng đăng nhập bằng mật khẩu theo tình huống; không chấp nhận token/session cũ ngoài kỳ vọng. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: explicit rejection/support; no truncation [Đối chiếu cho biến thể: new-unicode-over-72-bytes: Actor=CHEF — Unicode new password >72 UTF-8 bytes] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: UsersController.ChangePassword; ChangePasswordRequest; UserService.ChangePasswordAsync. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 58. ID-PWD-0058 — Đổi mật khẩu tài khoản (`/api/users/change-password`) (mass-assignment) [Actor=CHEF] — extra userId/role/passwordHash [ID-PWD-0058]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 58 |
| 2 | **ID/Mã kiểm thử** | ID-PWD-0058 |
| 3 | **Tên kiểm thử** | Đổi mật khẩu tài khoản (`/api/users/change-password`) (mass-assignment) [Actor=CHEF] — extra userId/role/passwordHash [ID-PWD-0058] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Change password' khi 'mass-assignment' bằng dữ liệu 'extra userId/role/passwordHash'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Actor=CHEF; BCrypt hash seeded; capture hash and active refresh tokens |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: POST /api/users/change-password; bearer actor from Preconditions; currentPassword/newPassword/confirmPassword from TestData. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: mass-assignment: Actor=CHEF — extra userId/role/passwordHash]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture values: Actor=CHEF; BCrypt hash seeded; capture hash and active refresh tokens; case input: extra userId/role/passwordHash; request/action: POST /api/users/change-password; bearer actor from Preconditions; currentPassword/newPassword/confirmPassword from TestData |
| 8 | **Kết quả mong đợi** | Xác nhận phản hồi HTTP và trạng thái giao dịch khớp chính xác hợp đồng nguồn. Đối chiếu JWT claims, cookie/header transport, refresh-token rotation/revocation và khả năng đăng nhập bằng mật khẩu theo tình huống; không chấp nhận token/session cũ ngoài kỳ vọng. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: only NewPassword changes hash for JWT subject [Đối chiếu cho biến thể: mass-assignment: Actor=CHEF — extra userId/role/passwordHash] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: UsersController.ChangePassword; ChangePasswordRequest; UserService.ChangePasswordAsync. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 59. ID-PWD-0059 — Đổi mật khẩu tài khoản (`/api/users/change-password`) (refresh-session-survival) [Actor=CHEF] — valid password change with existing refresh token [ID-PWD-0059]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 59 |
| 2 | **ID/Mã kiểm thử** | ID-PWD-0059 |
| 3 | **Tên kiểm thử** | Đổi mật khẩu tài khoản (`/api/users/change-password`) (refresh-session-survival) [Actor=CHEF] — valid password change with existing refresh token [ID-PWD-0059] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Change password' khi 'refresh-session-survival' bằng dữ liệu 'valid password change with existing refresh token'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Actor=CHEF; BCrypt hash seeded; capture hash and active refresh tokens |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: POST /api/users/change-password; bearer actor from Preconditions; currentPassword/newPassword/confirmPassword from TestData. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: refresh-session-survival: Actor=CHEF — valid password change with existing refresh token]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture values: Actor=CHEF; BCrypt hash seeded; capture hash and active refresh tokens; case input: valid password change with existing refresh token; request/action: POST /api/users/change-password; bearer actor from Preconditions; currentPassword/newPassword/confirmPassword from TestData |
| 8 | **Kết quả mong đợi** | Xác nhận phản hồi HTTP và trạng thái giao dịch khớp chính xác hợp đồng nguồn. Đối chiếu JWT claims, cookie/header transport, refresh-token rotation/revocation và khả năng đăng nhập bằng mật khẩu theo tình huống; không chấp nhận token/session cũ ngoài kỳ vọng. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: record current behavior; token policy decision [Đối chiếu cho biến thể: refresh-session-survival: Actor=CHEF — valid password change with existing refresh token] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: UsersController.ChangePassword; ChangePasswordRequest; UserService.ChangePasswordAsync. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 60. ID-PWD-0060 — Đổi mật khẩu tài khoản (`/api/users/change-password`) (persistence-error) [Actor=CHEF] — DB SaveChanges fails after hash change [ID-PWD-0060]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 60 |
| 2 | **ID/Mã kiểm thử** | ID-PWD-0060 |
| 3 | **Tên kiểm thử** | Đổi mật khẩu tài khoản (`/api/users/change-password`) (persistence-error) [Actor=CHEF] — DB SaveChanges fails after hash change [ID-PWD-0060] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Change password' khi 'persistence-error' bằng dữ liệu 'DB SaveChanges fails after hash change'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Actor=CHEF; BCrypt hash seeded; capture hash and active refresh tokens |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: POST /api/users/change-password; bearer actor from Preconditions; currentPassword/newPassword/confirmPassword from TestData. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: persistence-error: Actor=CHEF — DB SaveChanges fails after hash change]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture values: Actor=CHEF; BCrypt hash seeded; capture hash and active refresh tokens; case input: DB SaveChanges fails after hash change; request/action: POST /api/users/change-password; bearer actor from Preconditions; currentPassword/newPassword/confirmPassword from TestData |
| 8 | **Kết quả mong đợi** | Xác nhận phản hồi HTTP và trạng thái giao dịch khớp chính xác hợp đồng nguồn. Đối chiếu JWT claims, cookie/header transport, refresh-token rotation/revocation và khả năng đăng nhập bằng mật khẩu theo tình huống; không chấp nhận token/session cũ ngoài kỳ vọng. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: no success response; original hash/data remains transactionally consistent [Đối chiếu cho biến thể: persistence-error: Actor=CHEF — DB SaveChanges fails after hash change] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: UsersController.ChangePassword; ChangePasswordRequest; UserService.ChangePasswordAsync. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 61. ID-PWD-0061 — Đổi mật khẩu tài khoản (`/api/users/change-password`) (valid-change) [Actor=ADMIN] — current correct; new QaNewPass#2026!; confirm matches [ID-PWD-0061]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 61 |
| 2 | **ID/Mã kiểm thử** | ID-PWD-0061 |
| 3 | **Tên kiểm thử** | Đổi mật khẩu tài khoản (`/api/users/change-password`) (valid-change) [Actor=ADMIN] — current correct; new QaNewPass#2026!; confirm matches [ID-PWD-0061] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Change password' khi 'valid-change' bằng dữ liệu 'current correct; new QaNewPass#2026!; confirm matches'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Actor=ADMIN; BCrypt hash seeded; capture hash and active refresh tokens |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: POST /api/users/change-password; bearer actor from Preconditions; currentPassword/newPassword/confirmPassword from TestData. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: valid-change: Actor=ADMIN — current correct; new QaNewPass#2026!; confirm matches]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture values: Actor=ADMIN; BCrypt hash seeded; capture hash and active refresh tokens; case input: current correct; new QaNewPass#2026!; confirm matches; request/action: POST /api/users/change-password; bearer actor from Preconditions; currentPassword/newPassword/confirmPassword from TestData |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 200. Đối chiếu JWT claims, cookie/header transport, refresh-token rotation/revocation và khả năng đăng nhập bằng mật khẩu theo tình huống; không chấp nhận token/session cũ ngoài kỳ vọng. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: 200; new password verifies [Đối chiếu cho biến thể: valid-change: Actor=ADMIN — current correct; new QaNewPass#2026!; confirm matches] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: UsersController.ChangePassword; ChangePasswordRequest; UserService.ChangePasswordAsync. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 62. ID-PWD-0062 — Đổi mật khẩu tài khoản (`/api/users/change-password`) (wrong-current) [Actor=ADMIN] — current wrong [ID-PWD-0062]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 62 |
| 2 | **ID/Mã kiểm thử** | ID-PWD-0062 |
| 3 | **Tên kiểm thử** | Đổi mật khẩu tài khoản (`/api/users/change-password`) (wrong-current) [Actor=ADMIN] — current wrong [ID-PWD-0062] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Change password' khi 'wrong-current' bằng dữ liệu 'current wrong'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Actor=ADMIN; BCrypt hash seeded; capture hash and active refresh tokens |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: POST /api/users/change-password; bearer actor from Preconditions; currentPassword/newPassword/confirmPassword from TestData. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: wrong-current: Actor=ADMIN — current wrong]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture values: Actor=ADMIN; BCrypt hash seeded; capture hash and active refresh tokens; case input: current wrong; request/action: POST /api/users/change-password; bearer actor from Preconditions; currentPassword/newPassword/confirmPassword from TestData |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 400. Đối chiếu JWT claims, cookie/header transport, refresh-token rotation/revocation và khả năng đăng nhập bằng mật khẩu theo tình huống; không chấp nhận token/session cũ ngoài kỳ vọng. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: 400; hash unchanged [Đối chiếu cho biến thể: wrong-current: Actor=ADMIN — current wrong] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: UsersController.ChangePassword; ChangePasswordRequest; UserService.ChangePasswordAsync. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 63. ID-PWD-0063 — Đổi mật khẩu tài khoản (`/api/users/change-password`) (current-omitted) [Actor=ADMIN] — omit currentPassword [ID-PWD-0063]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 63 |
| 2 | **ID/Mã kiểm thử** | ID-PWD-0063 |
| 3 | **Tên kiểm thử** | Đổi mật khẩu tài khoản (`/api/users/change-password`) (current-omitted) [Actor=ADMIN] — omit currentPassword [ID-PWD-0063] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Change password' khi 'current-omitted' bằng dữ liệu 'omit currentPassword'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Actor=ADMIN; BCrypt hash seeded; capture hash and active refresh tokens |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: POST /api/users/change-password; bearer actor from Preconditions; currentPassword/newPassword/confirmPassword from TestData. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: current-omitted: Actor=ADMIN — omit currentPassword]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture values: Actor=ADMIN; BCrypt hash seeded; capture hash and active refresh tokens; case input: omit currentPassword; request/action: POST /api/users/change-password; bearer actor from Preconditions; currentPassword/newPassword/confirmPassword from TestData |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 400. Đối chiếu JWT claims, cookie/header transport, refresh-token rotation/revocation và khả năng đăng nhập bằng mật khẩu theo tình huống; không chấp nhận token/session cũ ngoài kỳ vọng. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: 400 [Đối chiếu cho biến thể: current-omitted: Actor=ADMIN — omit currentPassword] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: UsersController.ChangePassword; ChangePasswordRequest; UserService.ChangePasswordAsync. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 64. ID-PWD-0064 — Đổi mật khẩu tài khoản (`/api/users/change-password`) (new-omitted) [Actor=ADMIN] — omit newPassword [ID-PWD-0064]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 64 |
| 2 | **ID/Mã kiểm thử** | ID-PWD-0064 |
| 3 | **Tên kiểm thử** | Đổi mật khẩu tài khoản (`/api/users/change-password`) (new-omitted) [Actor=ADMIN] — omit newPassword [ID-PWD-0064] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Change password' khi 'new-omitted' bằng dữ liệu 'omit newPassword'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Actor=ADMIN; BCrypt hash seeded; capture hash and active refresh tokens |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: POST /api/users/change-password; bearer actor from Preconditions; currentPassword/newPassword/confirmPassword from TestData. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: new-omitted: Actor=ADMIN — omit newPassword]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture values: Actor=ADMIN; BCrypt hash seeded; capture hash and active refresh tokens; case input: omit newPassword; request/action: POST /api/users/change-password; bearer actor from Preconditions; currentPassword/newPassword/confirmPassword from TestData |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 400. Đối chiếu JWT claims, cookie/header transport, refresh-token rotation/revocation và khả năng đăng nhập bằng mật khẩu theo tình huống; không chấp nhận token/session cũ ngoài kỳ vọng. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: 400 [Đối chiếu cho biến thể: new-omitted: Actor=ADMIN — omit newPassword] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: UsersController.ChangePassword; ChangePasswordRequest; UserService.ChangePasswordAsync. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 65. ID-PWD-0065 — Đổi mật khẩu tài khoản (`/api/users/change-password`) (new-empty) [Actor=ADMIN] — newPassword empty [ID-PWD-0065]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 65 |
| 2 | **ID/Mã kiểm thử** | ID-PWD-0065 |
| 3 | **Tên kiểm thử** | Đổi mật khẩu tài khoản (`/api/users/change-password`) (new-empty) [Actor=ADMIN] — newPassword empty [ID-PWD-0065] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Change password' khi 'new-empty' bằng dữ liệu 'newPassword empty'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Actor=ADMIN; BCrypt hash seeded; capture hash and active refresh tokens |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: POST /api/users/change-password; bearer actor from Preconditions; currentPassword/newPassword/confirmPassword from TestData. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: new-empty: Actor=ADMIN — newPassword empty]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture values: Actor=ADMIN; BCrypt hash seeded; capture hash and active refresh tokens; case input: newPassword empty; request/action: POST /api/users/change-password; bearer actor from Preconditions; currentPassword/newPassword/confirmPassword from TestData |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 400. Đối chiếu JWT claims, cookie/header transport, refresh-token rotation/revocation và khả năng đăng nhập bằng mật khẩu theo tình huống; không chấp nhận token/session cũ ngoài kỳ vọng. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: 400 [Đối chiếu cho biến thể: new-empty: Actor=ADMIN — newPassword empty] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: UsersController.ChangePassword; ChangePasswordRequest; UserService.ChangePasswordAsync. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 66. ID-PWD-0066 — Đổi mật khẩu tài khoản (`/api/users/change-password`) (new-5-char) [Actor=ADMIN] — newPassword 5 chars [ID-PWD-0066]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 66 |
| 2 | **ID/Mã kiểm thử** | ID-PWD-0066 |
| 3 | **Tên kiểm thử** | Đổi mật khẩu tài khoản (`/api/users/change-password`) (new-5-char) [Actor=ADMIN] — newPassword 5 chars [ID-PWD-0066] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Change password' khi 'new-5-char' bằng dữ liệu 'newPassword 5 chars'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Actor=ADMIN; BCrypt hash seeded; capture hash and active refresh tokens |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: POST /api/users/change-password; bearer actor from Preconditions; currentPassword/newPassword/confirmPassword from TestData. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: new-5-char: Actor=ADMIN — newPassword 5 chars]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture values: Actor=ADMIN; BCrypt hash seeded; capture hash and active refresh tokens; case input: newPassword 5 chars; request/action: POST /api/users/change-password; bearer actor from Preconditions; currentPassword/newPassword/confirmPassword from TestData |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 400. Đối chiếu JWT claims, cookie/header transport, refresh-token rotation/revocation và khả năng đăng nhập bằng mật khẩu theo tình huống; không chấp nhận token/session cũ ngoài kỳ vọng. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: 400 [Đối chiếu cho biến thể: new-5-char: Actor=ADMIN — newPassword 5 chars] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: UsersController.ChangePassword; ChangePasswordRequest; UserService.ChangePasswordAsync. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 67. ID-PWD-0067 — Đổi mật khẩu tài khoản (`/api/users/change-password`) (new-6-char) [Actor=ADMIN] — newPassword 6 chars [ID-PWD-0067]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 67 |
| 2 | **ID/Mã kiểm thử** | ID-PWD-0067 |
| 3 | **Tên kiểm thử** | Đổi mật khẩu tài khoản (`/api/users/change-password`) (new-6-char) [Actor=ADMIN] — newPassword 6 chars [ID-PWD-0067] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Change password' khi 'new-6-char' bằng dữ liệu 'newPassword 6 chars'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Actor=ADMIN; BCrypt hash seeded; capture hash and active refresh tokens |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: POST /api/users/change-password; bearer actor from Preconditions; currentPassword/newPassword/confirmPassword from TestData. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: new-6-char: Actor=ADMIN — newPassword 6 chars]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture values: Actor=ADMIN; BCrypt hash seeded; capture hash and active refresh tokens; case input: newPassword 6 chars; request/action: POST /api/users/change-password; bearer actor from Preconditions; currentPassword/newPassword/confirmPassword from TestData |
| 8 | **Kết quả mong đợi** | Xác nhận phản hồi HTTP và trạng thái giao dịch khớp chính xác hợp đồng nguồn. Đối chiếu JWT claims, cookie/header transport, refresh-token rotation/revocation và khả năng đăng nhập bằng mật khẩu theo tình huống; không chấp nhận token/session cũ ngoài kỳ vọng. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: controlled hash/login behavior [Đối chiếu cho biến thể: new-6-char: Actor=ADMIN — newPassword 6 chars] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: UsersController.ChangePassword; ChangePasswordRequest; UserService.ChangePasswordAsync. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 68. ID-PWD-0068 — Đổi mật khẩu tài khoản (`/api/users/change-password`) (new-72-byte) [Actor=ADMIN] — 72 ASCII bytes [ID-PWD-0068]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 68 |
| 2 | **ID/Mã kiểm thử** | ID-PWD-0068 |
| 3 | **Tên kiểm thử** | Đổi mật khẩu tài khoản (`/api/users/change-password`) (new-72-byte) [Actor=ADMIN] — 72 ASCII bytes [ID-PWD-0068] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Change password' khi 'new-72-byte' bằng dữ liệu '72 ASCII bytes'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Actor=ADMIN; BCrypt hash seeded; capture hash and active refresh tokens |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: POST /api/users/change-password; bearer actor from Preconditions; currentPassword/newPassword/confirmPassword from TestData. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: new-72-byte: Actor=ADMIN — 72 ASCII bytes]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture values: Actor=ADMIN; BCrypt hash seeded; capture hash and active refresh tokens; case input: 72 ASCII bytes; request/action: POST /api/users/change-password; bearer actor from Preconditions; currentPassword/newPassword/confirmPassword from TestData |
| 8 | **Kết quả mong đợi** | Xác nhận đúng kết quả worker/service; nếu không có HTTP response, ghi exception/retry/ACK. Đối chiếu JWT claims, cookie/header transport, refresh-token rotation/revocation và khả năng đăng nhập bằng mật khẩu theo tình huống; không chấp nhận token/session cũ ngoài kỳ vọng. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: hash exact password and login succeeds [Đối chiếu cho biến thể: new-72-byte: Actor=ADMIN — 72 ASCII bytes] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: UsersController.ChangePassword; ChangePasswordRequest; UserService.ChangePasswordAsync. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 69. ID-PWD-0069 — Đổi mật khẩu tài khoản (`/api/users/change-password`) (new-73-byte) [Actor=ADMIN] — 73 ASCII bytes [ID-PWD-0069]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 69 |
| 2 | **ID/Mã kiểm thử** | ID-PWD-0069 |
| 3 | **Tên kiểm thử** | Đổi mật khẩu tài khoản (`/api/users/change-password`) (new-73-byte) [Actor=ADMIN] — 73 ASCII bytes [ID-PWD-0069] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Change password' khi 'new-73-byte' bằng dữ liệu '73 ASCII bytes'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Actor=ADMIN; BCrypt hash seeded; capture hash and active refresh tokens |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: POST /api/users/change-password; bearer actor from Preconditions; currentPassword/newPassword/confirmPassword from TestData. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: new-73-byte: Actor=ADMIN — 73 ASCII bytes]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture values: Actor=ADMIN; BCrypt hash seeded; capture hash and active refresh tokens; case input: 73 ASCII bytes; request/action: POST /api/users/change-password; bearer actor from Preconditions; currentPassword/newPassword/confirmPassword from TestData |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 500. Đối chiếu JWT claims, cookie/header transport, refresh-token rotation/revocation và khả năng đăng nhập bằng mật khẩu theo tình huống; không chấp nhận token/session cũ ngoài kỳ vọng. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: reject or support explicitly; no 500/truncate [Đối chiếu cho biến thể: new-73-byte: Actor=ADMIN — 73 ASCII bytes] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: UsersController.ChangePassword; ChangePasswordRequest; UserService.ChangePasswordAsync. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 70. ID-PWD-0070 — Đổi mật khẩu tài khoản (`/api/users/change-password`) (new-100-char) [Actor=ADMIN] — 100 ASCII chars [ID-PWD-0070]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 70 |
| 2 | **ID/Mã kiểm thử** | ID-PWD-0070 |
| 3 | **Tên kiểm thử** | Đổi mật khẩu tài khoản (`/api/users/change-password`) (new-100-char) [Actor=ADMIN] — 100 ASCII chars [ID-PWD-0070] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Change password' khi 'new-100-char' bằng dữ liệu '100 ASCII chars'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Actor=ADMIN; BCrypt hash seeded; capture hash and active refresh tokens |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: POST /api/users/change-password; bearer actor from Preconditions; currentPassword/newPassword/confirmPassword from TestData. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: new-100-char: Actor=ADMIN — 100 ASCII chars]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture values: Actor=ADMIN; BCrypt hash seeded; capture hash and active refresh tokens; case input: 100 ASCII chars; request/action: POST /api/users/change-password; bearer actor from Preconditions; currentPassword/newPassword/confirmPassword from TestData |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 500. Đối chiếu JWT claims, cookie/header transport, refresh-token rotation/revocation và khả năng đăng nhập bằng mật khẩu theo tình huống; không chấp nhận token/session cũ ngoài kỳ vọng. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: no 500/truncate; login matches accepted value [Đối chiếu cho biến thể: new-100-char: Actor=ADMIN — 100 ASCII chars] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: UsersController.ChangePassword; ChangePasswordRequest; UserService.ChangePasswordAsync. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 71. ID-PWD-0071 — Đổi mật khẩu tài khoản (`/api/users/change-password`) (new-101-char) [Actor=ADMIN] — 101 chars [ID-PWD-0071]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 71 |
| 2 | **ID/Mã kiểm thử** | ID-PWD-0071 |
| 3 | **Tên kiểm thử** | Đổi mật khẩu tài khoản (`/api/users/change-password`) (new-101-char) [Actor=ADMIN] — 101 chars [ID-PWD-0071] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Change password' khi 'new-101-char' bằng dữ liệu '101 chars'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Actor=ADMIN; BCrypt hash seeded; capture hash and active refresh tokens |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: POST /api/users/change-password; bearer actor from Preconditions; currentPassword/newPassword/confirmPassword from TestData. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: new-101-char: Actor=ADMIN — 101 chars]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture values: Actor=ADMIN; BCrypt hash seeded; capture hash and active refresh tokens; case input: 101 chars; request/action: POST /api/users/change-password; bearer actor from Preconditions; currentPassword/newPassword/confirmPassword from TestData |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 400. Đối chiếu JWT claims, cookie/header transport, refresh-token rotation/revocation và khả năng đăng nhập bằng mật khẩu theo tình huống; không chấp nhận token/session cũ ngoài kỳ vọng. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: 400 [Đối chiếu cho biến thể: new-101-char: Actor=ADMIN — 101 chars] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: UsersController.ChangePassword; ChangePasswordRequest; UserService.ChangePasswordAsync. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 72. ID-PWD-0072 — Đổi mật khẩu tài khoản (`/api/users/change-password`) (confirm-mismatch) [Actor=ADMIN] — confirm differs [ID-PWD-0072]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 72 |
| 2 | **ID/Mã kiểm thử** | ID-PWD-0072 |
| 3 | **Tên kiểm thử** | Đổi mật khẩu tài khoản (`/api/users/change-password`) (confirm-mismatch) [Actor=ADMIN] — confirm differs [ID-PWD-0072] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Change password' khi 'confirm-mismatch' bằng dữ liệu 'confirm differs'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Actor=ADMIN; BCrypt hash seeded; capture hash and active refresh tokens |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: POST /api/users/change-password; bearer actor from Preconditions; currentPassword/newPassword/confirmPassword from TestData. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: confirm-mismatch: Actor=ADMIN — confirm differs]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture values: Actor=ADMIN; BCrypt hash seeded; capture hash and active refresh tokens; case input: confirm differs; request/action: POST /api/users/change-password; bearer actor from Preconditions; currentPassword/newPassword/confirmPassword from TestData |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 400. Đối chiếu JWT claims, cookie/header transport, refresh-token rotation/revocation và khả năng đăng nhập bằng mật khẩu theo tình huống; không chấp nhận token/session cũ ngoài kỳ vọng. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: 400 Compare [Đối chiếu cho biến thể: confirm-mismatch: Actor=ADMIN — confirm differs] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: UsersController.ChangePassword; ChangePasswordRequest; UserService.ChangePasswordAsync. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 73. ID-PWD-0073 — Đổi mật khẩu tài khoản (`/api/users/change-password`) (confirm-omitted) [Actor=ADMIN] — omit confirm [ID-PWD-0073]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 73 |
| 2 | **ID/Mã kiểm thử** | ID-PWD-0073 |
| 3 | **Tên kiểm thử** | Đổi mật khẩu tài khoản (`/api/users/change-password`) (confirm-omitted) [Actor=ADMIN] — omit confirm [ID-PWD-0073] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Change password' khi 'confirm-omitted' bằng dữ liệu 'omit confirm'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Actor=ADMIN; BCrypt hash seeded; capture hash and active refresh tokens |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: POST /api/users/change-password; bearer actor from Preconditions; currentPassword/newPassword/confirmPassword from TestData. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: confirm-omitted: Actor=ADMIN — omit confirm]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture values: Actor=ADMIN; BCrypt hash seeded; capture hash and active refresh tokens; case input: omit confirm; request/action: POST /api/users/change-password; bearer actor from Preconditions; currentPassword/newPassword/confirmPassword from TestData |
| 8 | **Kết quả mong đợi** | Xác nhận phản hồi HTTP và trạng thái giao dịch khớp chính xác hợp đồng nguồn. Đối chiếu JWT claims, cookie/header transport, refresh-token rotation/revocation và khả năng đăng nhập bằng mật khẩu theo tình huống; không chấp nhận token/session cũ ngoài kỳ vọng. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: contract decision; currently not Required [Đối chiếu cho biến thể: confirm-omitted: Actor=ADMIN — omit confirm] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: UsersController.ChangePassword; ChangePasswordRequest; UserService.ChangePasswordAsync. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 74. ID-PWD-0074 — Đổi mật khẩu tài khoản (`/api/users/change-password`) (new-whitespace) [Actor=ADMIN] — new password spaces [ID-PWD-0074]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 74 |
| 2 | **ID/Mã kiểm thử** | ID-PWD-0074 |
| 3 | **Tên kiểm thử** | Đổi mật khẩu tài khoản (`/api/users/change-password`) (new-whitespace) [Actor=ADMIN] — new password spaces [ID-PWD-0074] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Change password' khi 'new-whitespace' bằng dữ liệu 'new password spaces'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Actor=ADMIN; BCrypt hash seeded; capture hash and active refresh tokens |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: POST /api/users/change-password; bearer actor from Preconditions; currentPassword/newPassword/confirmPassword from TestData. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: new-whitespace: Actor=ADMIN — new password spaces]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture values: Actor=ADMIN; BCrypt hash seeded; capture hash and active refresh tokens; case input: new password spaces; request/action: POST /api/users/change-password; bearer actor from Preconditions; currentPassword/newPassword/confirmPassword from TestData |
| 8 | **Kết quả mong đợi** | Xác nhận phản hồi HTTP và trạng thái giao dịch khớp chính xác hợp đồng nguồn. Đối chiếu JWT claims, cookie/header transport, refresh-token rotation/revocation và khả năng đăng nhập bằng mật khẩu theo tình huống; không chấp nhận token/session cũ ngoài kỳ vọng. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: validation/hash behavior explicit [Đối chiếu cho biến thể: new-whitespace: Actor=ADMIN — new password spaces] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: UsersController.ChangePassword; ChangePasswordRequest; UserService.ChangePasswordAsync. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 75. ID-PWD-0075 — Đổi mật khẩu tài khoản (`/api/users/change-password`) (new-same-as-current) [Actor=ADMIN] — same old and new [ID-PWD-0075]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 75 |
| 2 | **ID/Mã kiểm thử** | ID-PWD-0075 |
| 3 | **Tên kiểm thử** | Đổi mật khẩu tài khoản (`/api/users/change-password`) (new-same-as-current) [Actor=ADMIN] — same old and new [ID-PWD-0075] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Change password' khi 'new-same-as-current' bằng dữ liệu 'same old and new'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Actor=ADMIN; BCrypt hash seeded; capture hash and active refresh tokens |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: POST /api/users/change-password; bearer actor from Preconditions; currentPassword/newPassword/confirmPassword from TestData. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: new-same-as-current: Actor=ADMIN — same old and new]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture values: Actor=ADMIN; BCrypt hash seeded; capture hash and active refresh tokens; case input: same old and new; request/action: POST /api/users/change-password; bearer actor from Preconditions; currentPassword/newPassword/confirmPassword from TestData |
| 8 | **Kết quả mong đợi** | Xác nhận phản hồi HTTP và trạng thái giao dịch khớp chính xác hợp đồng nguồn. Đối chiếu JWT claims, cookie/header transport, refresh-token rotation/revocation và khả năng đăng nhập bằng mật khẩu theo tình huống; không chấp nhận token/session cũ ngoài kỳ vọng. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: policy decision; never corrupt hash [Đối chiếu cho biến thể: new-same-as-current: Actor=ADMIN — same old and new] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: UsersController.ChangePassword; ChangePasswordRequest; UserService.ChangePasswordAsync. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 76. ID-PWD-0076 — Đổi mật khẩu tài khoản (`/api/users/change-password`) (new-unicode-under-72-bytes) [Actor=ADMIN] — Unicode new password <=72 UTF-8 bytes [ID-PWD-0076]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 76 |
| 2 | **ID/Mã kiểm thử** | ID-PWD-0076 |
| 3 | **Tên kiểm thử** | Đổi mật khẩu tài khoản (`/api/users/change-password`) (new-unicode-under-72-bytes) [Actor=ADMIN] — Unicode new password <=72 UTF-8 bytes [ID-PWD-0076] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Change password' khi 'new-unicode-under-72-bytes' bằng dữ liệu 'Unicode new password <=72 UTF-8 bytes'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Actor=ADMIN; BCrypt hash seeded; capture hash and active refresh tokens |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: POST /api/users/change-password; bearer actor from Preconditions; currentPassword/newPassword/confirmPassword from TestData. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: new-unicode-under-72-bytes: Actor=ADMIN — Unicode new password <=72 UTF-8 bytes]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture values: Actor=ADMIN; BCrypt hash seeded; capture hash and active refresh tokens; case input: Unicode new password <=72 UTF-8 bytes; request/action: POST /api/users/change-password; bearer actor from Preconditions; currentPassword/newPassword/confirmPassword from TestData |
| 8 | **Kết quả mong đợi** | Xác nhận phản hồi HTTP và trạng thái giao dịch khớp chính xác hợp đồng nguồn. Đối chiếu JWT claims, cookie/header transport, refresh-token rotation/revocation và khả năng đăng nhập bằng mật khẩu theo tình huống; không chấp nhận token/session cũ ngoài kỳ vọng. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: hash and verify same UTF-8 value [Đối chiếu cho biến thể: new-unicode-under-72-bytes: Actor=ADMIN — Unicode new password <=72 UTF-8 bytes] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: UsersController.ChangePassword; ChangePasswordRequest; UserService.ChangePasswordAsync. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 77. ID-PWD-0077 — Đổi mật khẩu tài khoản (`/api/users/change-password`) (new-unicode-over-72-bytes) [Actor=ADMIN] — Unicode new password >72 UTF-8 bytes [ID-PWD-0077]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 77 |
| 2 | **ID/Mã kiểm thử** | ID-PWD-0077 |
| 3 | **Tên kiểm thử** | Đổi mật khẩu tài khoản (`/api/users/change-password`) (new-unicode-over-72-bytes) [Actor=ADMIN] — Unicode new password >72 UTF-8 bytes [ID-PWD-0077] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Change password' khi 'new-unicode-over-72-bytes' bằng dữ liệu 'Unicode new password >72 UTF-8 bytes'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Actor=ADMIN; BCrypt hash seeded; capture hash and active refresh tokens |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: POST /api/users/change-password; bearer actor from Preconditions; currentPassword/newPassword/confirmPassword from TestData. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: new-unicode-over-72-bytes: Actor=ADMIN — Unicode new password >72 UTF-8 bytes]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture values: Actor=ADMIN; BCrypt hash seeded; capture hash and active refresh tokens; case input: Unicode new password >72 UTF-8 bytes; request/action: POST /api/users/change-password; bearer actor from Preconditions; currentPassword/newPassword/confirmPassword from TestData |
| 8 | **Kết quả mong đợi** | Xác nhận phản hồi HTTP và trạng thái giao dịch khớp chính xác hợp đồng nguồn. Đối chiếu JWT claims, cookie/header transport, refresh-token rotation/revocation và khả năng đăng nhập bằng mật khẩu theo tình huống; không chấp nhận token/session cũ ngoài kỳ vọng. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: explicit rejection/support; no truncation [Đối chiếu cho biến thể: new-unicode-over-72-bytes: Actor=ADMIN — Unicode new password >72 UTF-8 bytes] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: UsersController.ChangePassword; ChangePasswordRequest; UserService.ChangePasswordAsync. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 78. ID-PWD-0078 — Đổi mật khẩu tài khoản (`/api/users/change-password`) (mass-assignment) [Actor=ADMIN] — extra userId/role/passwordHash [ID-PWD-0078]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 78 |
| 2 | **ID/Mã kiểm thử** | ID-PWD-0078 |
| 3 | **Tên kiểm thử** | Đổi mật khẩu tài khoản (`/api/users/change-password`) (mass-assignment) [Actor=ADMIN] — extra userId/role/passwordHash [ID-PWD-0078] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Change password' khi 'mass-assignment' bằng dữ liệu 'extra userId/role/passwordHash'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Actor=ADMIN; BCrypt hash seeded; capture hash and active refresh tokens |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: POST /api/users/change-password; bearer actor from Preconditions; currentPassword/newPassword/confirmPassword from TestData. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: mass-assignment: Actor=ADMIN — extra userId/role/passwordHash]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture values: Actor=ADMIN; BCrypt hash seeded; capture hash and active refresh tokens; case input: extra userId/role/passwordHash; request/action: POST /api/users/change-password; bearer actor from Preconditions; currentPassword/newPassword/confirmPassword from TestData |
| 8 | **Kết quả mong đợi** | Xác nhận phản hồi HTTP và trạng thái giao dịch khớp chính xác hợp đồng nguồn. Đối chiếu JWT claims, cookie/header transport, refresh-token rotation/revocation và khả năng đăng nhập bằng mật khẩu theo tình huống; không chấp nhận token/session cũ ngoài kỳ vọng. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: only NewPassword changes hash for JWT subject [Đối chiếu cho biến thể: mass-assignment: Actor=ADMIN — extra userId/role/passwordHash] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: UsersController.ChangePassword; ChangePasswordRequest; UserService.ChangePasswordAsync. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 79. ID-PWD-0079 — Đổi mật khẩu tài khoản (`/api/users/change-password`) (refresh-session-survival) [Actor=ADMIN] — valid password change with existing refresh token [ID-PWD-0079]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 79 |
| 2 | **ID/Mã kiểm thử** | ID-PWD-0079 |
| 3 | **Tên kiểm thử** | Đổi mật khẩu tài khoản (`/api/users/change-password`) (refresh-session-survival) [Actor=ADMIN] — valid password change with existing refresh token [ID-PWD-0079] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Change password' khi 'refresh-session-survival' bằng dữ liệu 'valid password change with existing refresh token'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Actor=ADMIN; BCrypt hash seeded; capture hash and active refresh tokens |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: POST /api/users/change-password; bearer actor from Preconditions; currentPassword/newPassword/confirmPassword from TestData. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: refresh-session-survival: Actor=ADMIN — valid password change with existing refresh token]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture values: Actor=ADMIN; BCrypt hash seeded; capture hash and active refresh tokens; case input: valid password change with existing refresh token; request/action: POST /api/users/change-password; bearer actor from Preconditions; currentPassword/newPassword/confirmPassword from TestData |
| 8 | **Kết quả mong đợi** | Xác nhận phản hồi HTTP và trạng thái giao dịch khớp chính xác hợp đồng nguồn. Đối chiếu JWT claims, cookie/header transport, refresh-token rotation/revocation và khả năng đăng nhập bằng mật khẩu theo tình huống; không chấp nhận token/session cũ ngoài kỳ vọng. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: record current behavior; token policy decision [Đối chiếu cho biến thể: refresh-session-survival: Actor=ADMIN — valid password change with existing refresh token] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: UsersController.ChangePassword; ChangePasswordRequest; UserService.ChangePasswordAsync. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 80. ID-PWD-0080 — Đổi mật khẩu tài khoản (`/api/users/change-password`) (persistence-error) [Actor=ADMIN] — DB SaveChanges fails after hash change [ID-PWD-0080]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 80 |
| 2 | **ID/Mã kiểm thử** | ID-PWD-0080 |
| 3 | **Tên kiểm thử** | Đổi mật khẩu tài khoản (`/api/users/change-password`) (persistence-error) [Actor=ADMIN] — DB SaveChanges fails after hash change [ID-PWD-0080] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Change password' khi 'persistence-error' bằng dữ liệu 'DB SaveChanges fails after hash change'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Actor=ADMIN; BCrypt hash seeded; capture hash and active refresh tokens |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: POST /api/users/change-password; bearer actor from Preconditions; currentPassword/newPassword/confirmPassword from TestData. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: persistence-error: Actor=ADMIN — DB SaveChanges fails after hash change]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture values: Actor=ADMIN; BCrypt hash seeded; capture hash and active refresh tokens; case input: DB SaveChanges fails after hash change; request/action: POST /api/users/change-password; bearer actor from Preconditions; currentPassword/newPassword/confirmPassword from TestData |
| 8 | **Kết quả mong đợi** | Xác nhận phản hồi HTTP và trạng thái giao dịch khớp chính xác hợp đồng nguồn. Đối chiếu JWT claims, cookie/header transport, refresh-token rotation/revocation và khả năng đăng nhập bằng mật khẩu theo tình huống; không chấp nhận token/session cũ ngoài kỳ vọng. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: no success response; original hash/data remains transactionally consistent [Đối chiếu cho biến thể: persistence-error: Actor=ADMIN — DB SaveChanges fails after hash change] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: UsersController.ChangePassword; ChangePasswordRequest; UserService.ChangePasswordAsync. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 81. ID-PWD-0081 — Đổi mật khẩu tài khoản (`/api/users/change-password`) (valid-change) [Actor=MEMBER_OTHER] — current correct; new QaNewPass#2026!; confirm matches [ID-PWD-0081]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 81 |
| 2 | **ID/Mã kiểm thử** | ID-PWD-0081 |
| 3 | **Tên kiểm thử** | Đổi mật khẩu tài khoản (`/api/users/change-password`) (valid-change) [Actor=MEMBER_OTHER] — current correct; new QaNewPass#2026!; confirm matches [ID-PWD-0081] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Change password' khi 'valid-change' bằng dữ liệu 'current correct; new QaNewPass#2026!; confirm matches'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Actor=MEMBER_OTHER; BCrypt hash seeded; capture hash and active refresh tokens |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: POST /api/users/change-password; bearer actor from Preconditions; currentPassword/newPassword/confirmPassword from TestData. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: valid-change: Actor=MEMBER_OTHER — current correct; new QaNewPass#2026!; confirm matches]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture values: Actor=MEMBER_OTHER; BCrypt hash seeded; capture hash and active refresh tokens; case input: current correct; new QaNewPass#2026!; confirm matches; request/action: POST /api/users/change-password; bearer actor from Preconditions; currentPassword/newPassword/confirmPassword from TestData |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 200. Đối chiếu JWT claims, cookie/header transport, refresh-token rotation/revocation và khả năng đăng nhập bằng mật khẩu theo tình huống; không chấp nhận token/session cũ ngoài kỳ vọng. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: 200; new password verifies [Đối chiếu cho biến thể: valid-change: Actor=MEMBER_OTHER — current correct; new QaNewPass#2026!; confirm matches] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: UsersController.ChangePassword; ChangePasswordRequest; UserService.ChangePasswordAsync. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 82. ID-PWD-0082 — Đổi mật khẩu tài khoản (`/api/users/change-password`) (wrong-current) [Actor=MEMBER_OTHER] — current wrong [ID-PWD-0082]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 82 |
| 2 | **ID/Mã kiểm thử** | ID-PWD-0082 |
| 3 | **Tên kiểm thử** | Đổi mật khẩu tài khoản (`/api/users/change-password`) (wrong-current) [Actor=MEMBER_OTHER] — current wrong [ID-PWD-0082] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Change password' khi 'wrong-current' bằng dữ liệu 'current wrong'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Actor=MEMBER_OTHER; BCrypt hash seeded; capture hash and active refresh tokens |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: POST /api/users/change-password; bearer actor from Preconditions; currentPassword/newPassword/confirmPassword from TestData. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: wrong-current: Actor=MEMBER_OTHER — current wrong]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture values: Actor=MEMBER_OTHER; BCrypt hash seeded; capture hash and active refresh tokens; case input: current wrong; request/action: POST /api/users/change-password; bearer actor from Preconditions; currentPassword/newPassword/confirmPassword from TestData |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 400. Đối chiếu JWT claims, cookie/header transport, refresh-token rotation/revocation và khả năng đăng nhập bằng mật khẩu theo tình huống; không chấp nhận token/session cũ ngoài kỳ vọng. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: 400; hash unchanged [Đối chiếu cho biến thể: wrong-current: Actor=MEMBER_OTHER — current wrong] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: UsersController.ChangePassword; ChangePasswordRequest; UserService.ChangePasswordAsync. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 83. ID-PWD-0083 — Đổi mật khẩu tài khoản (`/api/users/change-password`) (current-omitted) [Actor=MEMBER_OTHER] — omit currentPassword [ID-PWD-0083]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 83 |
| 2 | **ID/Mã kiểm thử** | ID-PWD-0083 |
| 3 | **Tên kiểm thử** | Đổi mật khẩu tài khoản (`/api/users/change-password`) (current-omitted) [Actor=MEMBER_OTHER] — omit currentPassword [ID-PWD-0083] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Change password' khi 'current-omitted' bằng dữ liệu 'omit currentPassword'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Actor=MEMBER_OTHER; BCrypt hash seeded; capture hash and active refresh tokens |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: POST /api/users/change-password; bearer actor from Preconditions; currentPassword/newPassword/confirmPassword from TestData. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: current-omitted: Actor=MEMBER_OTHER — omit currentPassword]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture values: Actor=MEMBER_OTHER; BCrypt hash seeded; capture hash and active refresh tokens; case input: omit currentPassword; request/action: POST /api/users/change-password; bearer actor from Preconditions; currentPassword/newPassword/confirmPassword from TestData |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 400. Đối chiếu JWT claims, cookie/header transport, refresh-token rotation/revocation và khả năng đăng nhập bằng mật khẩu theo tình huống; không chấp nhận token/session cũ ngoài kỳ vọng. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: 400 [Đối chiếu cho biến thể: current-omitted: Actor=MEMBER_OTHER — omit currentPassword] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: UsersController.ChangePassword; ChangePasswordRequest; UserService.ChangePasswordAsync. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 84. ID-PWD-0084 — Đổi mật khẩu tài khoản (`/api/users/change-password`) (new-omitted) [Actor=MEMBER_OTHER] — omit newPassword [ID-PWD-0084]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 84 |
| 2 | **ID/Mã kiểm thử** | ID-PWD-0084 |
| 3 | **Tên kiểm thử** | Đổi mật khẩu tài khoản (`/api/users/change-password`) (new-omitted) [Actor=MEMBER_OTHER] — omit newPassword [ID-PWD-0084] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Change password' khi 'new-omitted' bằng dữ liệu 'omit newPassword'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Actor=MEMBER_OTHER; BCrypt hash seeded; capture hash and active refresh tokens |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: POST /api/users/change-password; bearer actor from Preconditions; currentPassword/newPassword/confirmPassword from TestData. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: new-omitted: Actor=MEMBER_OTHER — omit newPassword]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture values: Actor=MEMBER_OTHER; BCrypt hash seeded; capture hash and active refresh tokens; case input: omit newPassword; request/action: POST /api/users/change-password; bearer actor from Preconditions; currentPassword/newPassword/confirmPassword from TestData |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 400. Đối chiếu JWT claims, cookie/header transport, refresh-token rotation/revocation và khả năng đăng nhập bằng mật khẩu theo tình huống; không chấp nhận token/session cũ ngoài kỳ vọng. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: 400 [Đối chiếu cho biến thể: new-omitted: Actor=MEMBER_OTHER — omit newPassword] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: UsersController.ChangePassword; ChangePasswordRequest; UserService.ChangePasswordAsync. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 85. ID-PWD-0085 — Đổi mật khẩu tài khoản (`/api/users/change-password`) (new-empty) [Actor=MEMBER_OTHER] — newPassword empty [ID-PWD-0085]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 85 |
| 2 | **ID/Mã kiểm thử** | ID-PWD-0085 |
| 3 | **Tên kiểm thử** | Đổi mật khẩu tài khoản (`/api/users/change-password`) (new-empty) [Actor=MEMBER_OTHER] — newPassword empty [ID-PWD-0085] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Change password' khi 'new-empty' bằng dữ liệu 'newPassword empty'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Actor=MEMBER_OTHER; BCrypt hash seeded; capture hash and active refresh tokens |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: POST /api/users/change-password; bearer actor from Preconditions; currentPassword/newPassword/confirmPassword from TestData. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: new-empty: Actor=MEMBER_OTHER — newPassword empty]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture values: Actor=MEMBER_OTHER; BCrypt hash seeded; capture hash and active refresh tokens; case input: newPassword empty; request/action: POST /api/users/change-password; bearer actor from Preconditions; currentPassword/newPassword/confirmPassword from TestData |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 400. Đối chiếu JWT claims, cookie/header transport, refresh-token rotation/revocation và khả năng đăng nhập bằng mật khẩu theo tình huống; không chấp nhận token/session cũ ngoài kỳ vọng. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: 400 [Đối chiếu cho biến thể: new-empty: Actor=MEMBER_OTHER — newPassword empty] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: UsersController.ChangePassword; ChangePasswordRequest; UserService.ChangePasswordAsync. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 86. ID-PWD-0086 — Đổi mật khẩu tài khoản (`/api/users/change-password`) (new-5-char) [Actor=MEMBER_OTHER] — newPassword 5 chars [ID-PWD-0086]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 86 |
| 2 | **ID/Mã kiểm thử** | ID-PWD-0086 |
| 3 | **Tên kiểm thử** | Đổi mật khẩu tài khoản (`/api/users/change-password`) (new-5-char) [Actor=MEMBER_OTHER] — newPassword 5 chars [ID-PWD-0086] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Change password' khi 'new-5-char' bằng dữ liệu 'newPassword 5 chars'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Actor=MEMBER_OTHER; BCrypt hash seeded; capture hash and active refresh tokens |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: POST /api/users/change-password; bearer actor from Preconditions; currentPassword/newPassword/confirmPassword from TestData. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: new-5-char: Actor=MEMBER_OTHER — newPassword 5 chars]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture values: Actor=MEMBER_OTHER; BCrypt hash seeded; capture hash and active refresh tokens; case input: newPassword 5 chars; request/action: POST /api/users/change-password; bearer actor from Preconditions; currentPassword/newPassword/confirmPassword from TestData |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 400. Đối chiếu JWT claims, cookie/header transport, refresh-token rotation/revocation và khả năng đăng nhập bằng mật khẩu theo tình huống; không chấp nhận token/session cũ ngoài kỳ vọng. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: 400 [Đối chiếu cho biến thể: new-5-char: Actor=MEMBER_OTHER — newPassword 5 chars] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: UsersController.ChangePassword; ChangePasswordRequest; UserService.ChangePasswordAsync. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 87. ID-PWD-0087 — Đổi mật khẩu tài khoản (`/api/users/change-password`) (new-6-char) [Actor=MEMBER_OTHER] — newPassword 6 chars [ID-PWD-0087]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 87 |
| 2 | **ID/Mã kiểm thử** | ID-PWD-0087 |
| 3 | **Tên kiểm thử** | Đổi mật khẩu tài khoản (`/api/users/change-password`) (new-6-char) [Actor=MEMBER_OTHER] — newPassword 6 chars [ID-PWD-0087] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Change password' khi 'new-6-char' bằng dữ liệu 'newPassword 6 chars'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Actor=MEMBER_OTHER; BCrypt hash seeded; capture hash and active refresh tokens |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: POST /api/users/change-password; bearer actor from Preconditions; currentPassword/newPassword/confirmPassword from TestData. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: new-6-char: Actor=MEMBER_OTHER — newPassword 6 chars]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture values: Actor=MEMBER_OTHER; BCrypt hash seeded; capture hash and active refresh tokens; case input: newPassword 6 chars; request/action: POST /api/users/change-password; bearer actor from Preconditions; currentPassword/newPassword/confirmPassword from TestData |
| 8 | **Kết quả mong đợi** | Xác nhận phản hồi HTTP và trạng thái giao dịch khớp chính xác hợp đồng nguồn. Đối chiếu JWT claims, cookie/header transport, refresh-token rotation/revocation và khả năng đăng nhập bằng mật khẩu theo tình huống; không chấp nhận token/session cũ ngoài kỳ vọng. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: controlled hash/login behavior [Đối chiếu cho biến thể: new-6-char: Actor=MEMBER_OTHER — newPassword 6 chars] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: UsersController.ChangePassword; ChangePasswordRequest; UserService.ChangePasswordAsync. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 88. ID-PWD-0088 — Đổi mật khẩu tài khoản (`/api/users/change-password`) (new-72-byte) [Actor=MEMBER_OTHER] — 72 ASCII bytes [ID-PWD-0088]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 88 |
| 2 | **ID/Mã kiểm thử** | ID-PWD-0088 |
| 3 | **Tên kiểm thử** | Đổi mật khẩu tài khoản (`/api/users/change-password`) (new-72-byte) [Actor=MEMBER_OTHER] — 72 ASCII bytes [ID-PWD-0088] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Change password' khi 'new-72-byte' bằng dữ liệu '72 ASCII bytes'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Actor=MEMBER_OTHER; BCrypt hash seeded; capture hash and active refresh tokens |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: POST /api/users/change-password; bearer actor from Preconditions; currentPassword/newPassword/confirmPassword from TestData. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: new-72-byte: Actor=MEMBER_OTHER — 72 ASCII bytes]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture values: Actor=MEMBER_OTHER; BCrypt hash seeded; capture hash and active refresh tokens; case input: 72 ASCII bytes; request/action: POST /api/users/change-password; bearer actor from Preconditions; currentPassword/newPassword/confirmPassword from TestData |
| 8 | **Kết quả mong đợi** | Xác nhận đúng kết quả worker/service; nếu không có HTTP response, ghi exception/retry/ACK. Đối chiếu JWT claims, cookie/header transport, refresh-token rotation/revocation và khả năng đăng nhập bằng mật khẩu theo tình huống; không chấp nhận token/session cũ ngoài kỳ vọng. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: hash exact password and login succeeds [Đối chiếu cho biến thể: new-72-byte: Actor=MEMBER_OTHER — 72 ASCII bytes] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: UsersController.ChangePassword; ChangePasswordRequest; UserService.ChangePasswordAsync. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 89. ID-PWD-0089 — Đổi mật khẩu tài khoản (`/api/users/change-password`) (new-73-byte) [Actor=MEMBER_OTHER] — 73 ASCII bytes [ID-PWD-0089]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 89 |
| 2 | **ID/Mã kiểm thử** | ID-PWD-0089 |
| 3 | **Tên kiểm thử** | Đổi mật khẩu tài khoản (`/api/users/change-password`) (new-73-byte) [Actor=MEMBER_OTHER] — 73 ASCII bytes [ID-PWD-0089] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Change password' khi 'new-73-byte' bằng dữ liệu '73 ASCII bytes'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Actor=MEMBER_OTHER; BCrypt hash seeded; capture hash and active refresh tokens |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: POST /api/users/change-password; bearer actor from Preconditions; currentPassword/newPassword/confirmPassword from TestData. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: new-73-byte: Actor=MEMBER_OTHER — 73 ASCII bytes]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture values: Actor=MEMBER_OTHER; BCrypt hash seeded; capture hash and active refresh tokens; case input: 73 ASCII bytes; request/action: POST /api/users/change-password; bearer actor from Preconditions; currentPassword/newPassword/confirmPassword from TestData |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 500. Đối chiếu JWT claims, cookie/header transport, refresh-token rotation/revocation và khả năng đăng nhập bằng mật khẩu theo tình huống; không chấp nhận token/session cũ ngoài kỳ vọng. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: reject or support explicitly; no 500/truncate [Đối chiếu cho biến thể: new-73-byte: Actor=MEMBER_OTHER — 73 ASCII bytes] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: UsersController.ChangePassword; ChangePasswordRequest; UserService.ChangePasswordAsync. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 90. ID-PWD-0090 — Đổi mật khẩu tài khoản (`/api/users/change-password`) (new-100-char) [Actor=MEMBER_OTHER] — 100 ASCII chars [ID-PWD-0090]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 90 |
| 2 | **ID/Mã kiểm thử** | ID-PWD-0090 |
| 3 | **Tên kiểm thử** | Đổi mật khẩu tài khoản (`/api/users/change-password`) (new-100-char) [Actor=MEMBER_OTHER] — 100 ASCII chars [ID-PWD-0090] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Change password' khi 'new-100-char' bằng dữ liệu '100 ASCII chars'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Actor=MEMBER_OTHER; BCrypt hash seeded; capture hash and active refresh tokens |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: POST /api/users/change-password; bearer actor from Preconditions; currentPassword/newPassword/confirmPassword from TestData. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: new-100-char: Actor=MEMBER_OTHER — 100 ASCII chars]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture values: Actor=MEMBER_OTHER; BCrypt hash seeded; capture hash and active refresh tokens; case input: 100 ASCII chars; request/action: POST /api/users/change-password; bearer actor from Preconditions; currentPassword/newPassword/confirmPassword from TestData |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 500. Đối chiếu JWT claims, cookie/header transport, refresh-token rotation/revocation và khả năng đăng nhập bằng mật khẩu theo tình huống; không chấp nhận token/session cũ ngoài kỳ vọng. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: no 500/truncate; login matches accepted value [Đối chiếu cho biến thể: new-100-char: Actor=MEMBER_OTHER — 100 ASCII chars] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: UsersController.ChangePassword; ChangePasswordRequest; UserService.ChangePasswordAsync. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 91. ID-PWD-0091 — Đổi mật khẩu tài khoản (`/api/users/change-password`) (new-101-char) [Actor=MEMBER_OTHER] — 101 chars [ID-PWD-0091]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 91 |
| 2 | **ID/Mã kiểm thử** | ID-PWD-0091 |
| 3 | **Tên kiểm thử** | Đổi mật khẩu tài khoản (`/api/users/change-password`) (new-101-char) [Actor=MEMBER_OTHER] — 101 chars [ID-PWD-0091] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Change password' khi 'new-101-char' bằng dữ liệu '101 chars'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Actor=MEMBER_OTHER; BCrypt hash seeded; capture hash and active refresh tokens |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: POST /api/users/change-password; bearer actor from Preconditions; currentPassword/newPassword/confirmPassword from TestData. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: new-101-char: Actor=MEMBER_OTHER — 101 chars]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture values: Actor=MEMBER_OTHER; BCrypt hash seeded; capture hash and active refresh tokens; case input: 101 chars; request/action: POST /api/users/change-password; bearer actor from Preconditions; currentPassword/newPassword/confirmPassword from TestData |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 400. Đối chiếu JWT claims, cookie/header transport, refresh-token rotation/revocation và khả năng đăng nhập bằng mật khẩu theo tình huống; không chấp nhận token/session cũ ngoài kỳ vọng. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: 400 [Đối chiếu cho biến thể: new-101-char: Actor=MEMBER_OTHER — 101 chars] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: UsersController.ChangePassword; ChangePasswordRequest; UserService.ChangePasswordAsync. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 92. ID-PWD-0092 — Đổi mật khẩu tài khoản (`/api/users/change-password`) (confirm-mismatch) [Actor=MEMBER_OTHER] — confirm differs [ID-PWD-0092]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 92 |
| 2 | **ID/Mã kiểm thử** | ID-PWD-0092 |
| 3 | **Tên kiểm thử** | Đổi mật khẩu tài khoản (`/api/users/change-password`) (confirm-mismatch) [Actor=MEMBER_OTHER] — confirm differs [ID-PWD-0092] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Change password' khi 'confirm-mismatch' bằng dữ liệu 'confirm differs'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Actor=MEMBER_OTHER; BCrypt hash seeded; capture hash and active refresh tokens |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: POST /api/users/change-password; bearer actor from Preconditions; currentPassword/newPassword/confirmPassword from TestData. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: confirm-mismatch: Actor=MEMBER_OTHER — confirm differs]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture values: Actor=MEMBER_OTHER; BCrypt hash seeded; capture hash and active refresh tokens; case input: confirm differs; request/action: POST /api/users/change-password; bearer actor from Preconditions; currentPassword/newPassword/confirmPassword from TestData |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 400. Đối chiếu JWT claims, cookie/header transport, refresh-token rotation/revocation và khả năng đăng nhập bằng mật khẩu theo tình huống; không chấp nhận token/session cũ ngoài kỳ vọng. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: 400 Compare [Đối chiếu cho biến thể: confirm-mismatch: Actor=MEMBER_OTHER — confirm differs] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: UsersController.ChangePassword; ChangePasswordRequest; UserService.ChangePasswordAsync. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 93. ID-PWD-0093 — Đổi mật khẩu tài khoản (`/api/users/change-password`) (confirm-omitted) [Actor=MEMBER_OTHER] — omit confirm [ID-PWD-0093]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 93 |
| 2 | **ID/Mã kiểm thử** | ID-PWD-0093 |
| 3 | **Tên kiểm thử** | Đổi mật khẩu tài khoản (`/api/users/change-password`) (confirm-omitted) [Actor=MEMBER_OTHER] — omit confirm [ID-PWD-0093] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Change password' khi 'confirm-omitted' bằng dữ liệu 'omit confirm'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Actor=MEMBER_OTHER; BCrypt hash seeded; capture hash and active refresh tokens |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: POST /api/users/change-password; bearer actor from Preconditions; currentPassword/newPassword/confirmPassword from TestData. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: confirm-omitted: Actor=MEMBER_OTHER — omit confirm]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture values: Actor=MEMBER_OTHER; BCrypt hash seeded; capture hash and active refresh tokens; case input: omit confirm; request/action: POST /api/users/change-password; bearer actor from Preconditions; currentPassword/newPassword/confirmPassword from TestData |
| 8 | **Kết quả mong đợi** | Xác nhận phản hồi HTTP và trạng thái giao dịch khớp chính xác hợp đồng nguồn. Đối chiếu JWT claims, cookie/header transport, refresh-token rotation/revocation và khả năng đăng nhập bằng mật khẩu theo tình huống; không chấp nhận token/session cũ ngoài kỳ vọng. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: contract decision; currently not Required [Đối chiếu cho biến thể: confirm-omitted: Actor=MEMBER_OTHER — omit confirm] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: UsersController.ChangePassword; ChangePasswordRequest; UserService.ChangePasswordAsync. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 94. ID-PWD-0094 — Đổi mật khẩu tài khoản (`/api/users/change-password`) (new-whitespace) [Actor=MEMBER_OTHER] — new password spaces [ID-PWD-0094]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 94 |
| 2 | **ID/Mã kiểm thử** | ID-PWD-0094 |
| 3 | **Tên kiểm thử** | Đổi mật khẩu tài khoản (`/api/users/change-password`) (new-whitespace) [Actor=MEMBER_OTHER] — new password spaces [ID-PWD-0094] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Change password' khi 'new-whitespace' bằng dữ liệu 'new password spaces'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Actor=MEMBER_OTHER; BCrypt hash seeded; capture hash and active refresh tokens |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: POST /api/users/change-password; bearer actor from Preconditions; currentPassword/newPassword/confirmPassword from TestData. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: new-whitespace: Actor=MEMBER_OTHER — new password spaces]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture values: Actor=MEMBER_OTHER; BCrypt hash seeded; capture hash and active refresh tokens; case input: new password spaces; request/action: POST /api/users/change-password; bearer actor from Preconditions; currentPassword/newPassword/confirmPassword from TestData |
| 8 | **Kết quả mong đợi** | Xác nhận phản hồi HTTP và trạng thái giao dịch khớp chính xác hợp đồng nguồn. Đối chiếu JWT claims, cookie/header transport, refresh-token rotation/revocation và khả năng đăng nhập bằng mật khẩu theo tình huống; không chấp nhận token/session cũ ngoài kỳ vọng. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: validation/hash behavior explicit [Đối chiếu cho biến thể: new-whitespace: Actor=MEMBER_OTHER — new password spaces] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: UsersController.ChangePassword; ChangePasswordRequest; UserService.ChangePasswordAsync. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 95. ID-PWD-0095 — Đổi mật khẩu tài khoản (`/api/users/change-password`) (new-same-as-current) [Actor=MEMBER_OTHER] — same old and new [ID-PWD-0095]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 95 |
| 2 | **ID/Mã kiểm thử** | ID-PWD-0095 |
| 3 | **Tên kiểm thử** | Đổi mật khẩu tài khoản (`/api/users/change-password`) (new-same-as-current) [Actor=MEMBER_OTHER] — same old and new [ID-PWD-0095] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Change password' khi 'new-same-as-current' bằng dữ liệu 'same old and new'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Actor=MEMBER_OTHER; BCrypt hash seeded; capture hash and active refresh tokens |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: POST /api/users/change-password; bearer actor from Preconditions; currentPassword/newPassword/confirmPassword from TestData. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: new-same-as-current: Actor=MEMBER_OTHER — same old and new]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture values: Actor=MEMBER_OTHER; BCrypt hash seeded; capture hash and active refresh tokens; case input: same old and new; request/action: POST /api/users/change-password; bearer actor from Preconditions; currentPassword/newPassword/confirmPassword from TestData |
| 8 | **Kết quả mong đợi** | Xác nhận phản hồi HTTP và trạng thái giao dịch khớp chính xác hợp đồng nguồn. Đối chiếu JWT claims, cookie/header transport, refresh-token rotation/revocation và khả năng đăng nhập bằng mật khẩu theo tình huống; không chấp nhận token/session cũ ngoài kỳ vọng. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: policy decision; never corrupt hash [Đối chiếu cho biến thể: new-same-as-current: Actor=MEMBER_OTHER — same old and new] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: UsersController.ChangePassword; ChangePasswordRequest; UserService.ChangePasswordAsync. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 96. ID-PWD-0096 — Đổi mật khẩu tài khoản (`/api/users/change-password`) (new-unicode-under-72-bytes) [Actor=MEMBER_OTHER] — Unicode new password <=72 UTF-8 bytes [ID-PWD-0096]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 96 |
| 2 | **ID/Mã kiểm thử** | ID-PWD-0096 |
| 3 | **Tên kiểm thử** | Đổi mật khẩu tài khoản (`/api/users/change-password`) (new-unicode-under-72-bytes) [Actor=MEMBER_OTHER] — Unicode new password <=72 UTF-8 bytes [ID-PWD-0096] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Change password' khi 'new-unicode-under-72-bytes' bằng dữ liệu 'Unicode new password <=72 UTF-8 bytes'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Actor=MEMBER_OTHER; BCrypt hash seeded; capture hash and active refresh tokens |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: POST /api/users/change-password; bearer actor from Preconditions; currentPassword/newPassword/confirmPassword from TestData. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: new-unicode-under-72-bytes: Actor=MEMBER_OTHER — Unicode new password <=72 UTF-8 bytes]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture values: Actor=MEMBER_OTHER; BCrypt hash seeded; capture hash and active refresh tokens; case input: Unicode new password <=72 UTF-8 bytes; request/action: POST /api/users/change-password; bearer actor from Preconditions; currentPassword/newPassword/confirmPassword from TestData |
| 8 | **Kết quả mong đợi** | Xác nhận phản hồi HTTP và trạng thái giao dịch khớp chính xác hợp đồng nguồn. Đối chiếu JWT claims, cookie/header transport, refresh-token rotation/revocation và khả năng đăng nhập bằng mật khẩu theo tình huống; không chấp nhận token/session cũ ngoài kỳ vọng. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: hash and verify same UTF-8 value [Đối chiếu cho biến thể: new-unicode-under-72-bytes: Actor=MEMBER_OTHER — Unicode new password <=72 UTF-8 bytes] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: UsersController.ChangePassword; ChangePasswordRequest; UserService.ChangePasswordAsync. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 97. ID-PWD-0097 — Đổi mật khẩu tài khoản (`/api/users/change-password`) (new-unicode-over-72-bytes) [Actor=MEMBER_OTHER] — Unicode new password >72 UTF-8 bytes [ID-PWD-0097]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 97 |
| 2 | **ID/Mã kiểm thử** | ID-PWD-0097 |
| 3 | **Tên kiểm thử** | Đổi mật khẩu tài khoản (`/api/users/change-password`) (new-unicode-over-72-bytes) [Actor=MEMBER_OTHER] — Unicode new password >72 UTF-8 bytes [ID-PWD-0097] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Change password' khi 'new-unicode-over-72-bytes' bằng dữ liệu 'Unicode new password >72 UTF-8 bytes'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Actor=MEMBER_OTHER; BCrypt hash seeded; capture hash and active refresh tokens |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: POST /api/users/change-password; bearer actor from Preconditions; currentPassword/newPassword/confirmPassword from TestData. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: new-unicode-over-72-bytes: Actor=MEMBER_OTHER — Unicode new password >72 UTF-8 bytes]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture values: Actor=MEMBER_OTHER; BCrypt hash seeded; capture hash and active refresh tokens; case input: Unicode new password >72 UTF-8 bytes; request/action: POST /api/users/change-password; bearer actor from Preconditions; currentPassword/newPassword/confirmPassword from TestData |
| 8 | **Kết quả mong đợi** | Xác nhận phản hồi HTTP và trạng thái giao dịch khớp chính xác hợp đồng nguồn. Đối chiếu JWT claims, cookie/header transport, refresh-token rotation/revocation và khả năng đăng nhập bằng mật khẩu theo tình huống; không chấp nhận token/session cũ ngoài kỳ vọng. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: explicit rejection/support; no truncation [Đối chiếu cho biến thể: new-unicode-over-72-bytes: Actor=MEMBER_OTHER — Unicode new password >72 UTF-8 bytes] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: UsersController.ChangePassword; ChangePasswordRequest; UserService.ChangePasswordAsync. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 98. ID-PWD-0098 — Đổi mật khẩu tài khoản (`/api/users/change-password`) (mass-assignment) [Actor=MEMBER_OTHER] — extra userId/role/passwordHash [ID-PWD-0098]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 98 |
| 2 | **ID/Mã kiểm thử** | ID-PWD-0098 |
| 3 | **Tên kiểm thử** | Đổi mật khẩu tài khoản (`/api/users/change-password`) (mass-assignment) [Actor=MEMBER_OTHER] — extra userId/role/passwordHash [ID-PWD-0098] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Change password' khi 'mass-assignment' bằng dữ liệu 'extra userId/role/passwordHash'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Actor=MEMBER_OTHER; BCrypt hash seeded; capture hash and active refresh tokens |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: POST /api/users/change-password; bearer actor from Preconditions; currentPassword/newPassword/confirmPassword from TestData. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: mass-assignment: Actor=MEMBER_OTHER — extra userId/role/passwordHash]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture values: Actor=MEMBER_OTHER; BCrypt hash seeded; capture hash and active refresh tokens; case input: extra userId/role/passwordHash; request/action: POST /api/users/change-password; bearer actor from Preconditions; currentPassword/newPassword/confirmPassword from TestData |
| 8 | **Kết quả mong đợi** | Xác nhận phản hồi HTTP và trạng thái giao dịch khớp chính xác hợp đồng nguồn. Đối chiếu JWT claims, cookie/header transport, refresh-token rotation/revocation và khả năng đăng nhập bằng mật khẩu theo tình huống; không chấp nhận token/session cũ ngoài kỳ vọng. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: only NewPassword changes hash for JWT subject [Đối chiếu cho biến thể: mass-assignment: Actor=MEMBER_OTHER — extra userId/role/passwordHash] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: UsersController.ChangePassword; ChangePasswordRequest; UserService.ChangePasswordAsync. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 99. ID-PWD-0099 — Đổi mật khẩu tài khoản (`/api/users/change-password`) (refresh-session-survival) [Actor=MEMBER_OTHER] — valid password change with existing refresh token [ID-PWD-0099]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 99 |
| 2 | **ID/Mã kiểm thử** | ID-PWD-0099 |
| 3 | **Tên kiểm thử** | Đổi mật khẩu tài khoản (`/api/users/change-password`) (refresh-session-survival) [Actor=MEMBER_OTHER] — valid password change with existing refresh token [ID-PWD-0099] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Change password' khi 'refresh-session-survival' bằng dữ liệu 'valid password change with existing refresh token'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Actor=MEMBER_OTHER; BCrypt hash seeded; capture hash and active refresh tokens |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: POST /api/users/change-password; bearer actor from Preconditions; currentPassword/newPassword/confirmPassword from TestData. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: refresh-session-survival: Actor=MEMBER_OTHER — valid password change with existing refresh token]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture values: Actor=MEMBER_OTHER; BCrypt hash seeded; capture hash and active refresh tokens; case input: valid password change with existing refresh token; request/action: POST /api/users/change-password; bearer actor from Preconditions; currentPassword/newPassword/confirmPassword from TestData |
| 8 | **Kết quả mong đợi** | Xác nhận phản hồi HTTP và trạng thái giao dịch khớp chính xác hợp đồng nguồn. Đối chiếu JWT claims, cookie/header transport, refresh-token rotation/revocation và khả năng đăng nhập bằng mật khẩu theo tình huống; không chấp nhận token/session cũ ngoài kỳ vọng. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: record current behavior; token policy decision [Đối chiếu cho biến thể: refresh-session-survival: Actor=MEMBER_OTHER — valid password change with existing refresh token] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: UsersController.ChangePassword; ChangePasswordRequest; UserService.ChangePasswordAsync. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 100. ID-PWD-0100 — Đổi mật khẩu tài khoản (`/api/users/change-password`) (persistence-error) [Actor=MEMBER_OTHER] — DB SaveChanges fails after hash change [ID-PWD-0100]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 100 |
| 2 | **ID/Mã kiểm thử** | ID-PWD-0100 |
| 3 | **Tên kiểm thử** | Đổi mật khẩu tài khoản (`/api/users/change-password`) (persistence-error) [Actor=MEMBER_OTHER] — DB SaveChanges fails after hash change [ID-PWD-0100] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Change password' khi 'persistence-error' bằng dữ liệu 'DB SaveChanges fails after hash change'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Actor=MEMBER_OTHER; BCrypt hash seeded; capture hash and active refresh tokens |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: POST /api/users/change-password; bearer actor from Preconditions; currentPassword/newPassword/confirmPassword from TestData. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: persistence-error: Actor=MEMBER_OTHER — DB SaveChanges fails after hash change]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture values: Actor=MEMBER_OTHER; BCrypt hash seeded; capture hash and active refresh tokens; case input: DB SaveChanges fails after hash change; request/action: POST /api/users/change-password; bearer actor from Preconditions; currentPassword/newPassword/confirmPassword from TestData |
| 8 | **Kết quả mong đợi** | Xác nhận phản hồi HTTP và trạng thái giao dịch khớp chính xác hợp đồng nguồn. Đối chiếu JWT claims, cookie/header transport, refresh-token rotation/revocation và khả năng đăng nhập bằng mật khẩu theo tình huống; không chấp nhận token/session cũ ngoài kỳ vọng. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: no success response; original hash/data remains transactionally consistent [Đối chiếu cho biến thể: persistence-error: Actor=MEMBER_OTHER — DB SaveChanges fails after hash change] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: UsersController.ChangePassword; ChangePasswordRequest; UserService.ChangePasswordAsync. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |
