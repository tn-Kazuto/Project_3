# ID-RENEW — Gia hạn gói thành viên

- **Service / Thư mục:** `01-identity` — Identity - Auth - Users (backend)
- **Mã nguồn đối chiếu:** `backend/`
- **Tổng số test case:** **120** (`Critical`: 0 · `Major`: 120 · `Minor`: 0)
- **Trạng thái thực thi:** Tất cả `Untested` — giữ trống `Kết quả thực tế`, `Người thực hiện`, `Ngày thực hiện` cho đến khi QA thực thi trên bản build mục tiêu.

## Danh sách nhanh

| STT | ID/Mã kiểm thử | Tên kiểm thử | Mức độ ưu tiên | Đánh giá |
|---:|---|---|---|---|
| 1 | `ID-RENEW-0001` | Gia hạn gói thành viên (`/api/users/subscription/renew`) (monthly-billing-active) [Actor=MEMBER_ACTIVE] — MONTHLY; active member; Billing enabled; key unique [ID-RENEW-0001] | Major | Untested |
| 2 | `ID-RENEW-0002` | Gia hạn gói thành viên (`/api/users/subscription/renew`) (yearly-billing-active) [Actor=MEMBER_ACTIVE] — YEARLY; active member; Billing enabled; key unique [ID-RENEW-0002] | Major | Untested |
| 3 | `ID-RENEW-0003` | Gia hạn gói thành viên (`/api/users/subscription/renew`) (annual-alias) [Actor=MEMBER_ACTIVE] — ANNUAL; Billing enabled [ID-RENEW-0003] | Major | Untested |
| 4 | `ID-RENEW-0004` | Gia hạn gói thành viên (`/api/users/subscription/renew`) (invalid-plan) [Actor=MEMBER_ACTIVE] — WEEKLY [ID-RENEW-0004] | Major | Untested |
| 5 | `ID-RENEW-0005` | Gia hạn gói thành viên (`/api/users/subscription/renew`) (missing-plan) [Actor=MEMBER_ACTIVE] — omit PlanType [ID-RENEW-0005] | Major | Untested |
| 6 | `ID-RENEW-0006` | Gia hạn gói thành viên (`/api/users/subscription/renew`) (missing-cardholder) [Actor=MEMBER_ACTIVE] — omit CardHolderName [ID-RENEW-0006] | Major | Untested |
| 7 | `ID-RENEW-0007` | Gia hạn gói thành viên (`/api/users/subscription/renew`) (missing-card) [Actor=MEMBER_ACTIVE] — omit CardNumber [ID-RENEW-0007] | Major | Untested |
| 8 | `ID-RENEW-0008` | Gia hạn gói thành viên (`/api/users/subscription/renew`) (missing-expiry) [Actor=MEMBER_ACTIVE] — omit ExpiryDate [ID-RENEW-0008] | Major | Untested |
| 9 | `ID-RENEW-0009` | Gia hạn gói thành viên (`/api/users/subscription/renew`) (missing-cvv) [Actor=MEMBER_ACTIVE] — omit Cvv [ID-RENEW-0009] | Major | Untested |
| 10 | `ID-RENEW-0010` | Gia hạn gói thành viên (`/api/users/subscription/renew`) (header-absent) [Actor=MEMBER_ACTIVE] — no Idempotency-Key [ID-RENEW-0010] | Major | Untested |
| 11 | `ID-RENEW-0011` | Gia hạn gói thành viên (`/api/users/subscription/renew`) (same-key-replay) [Actor=MEMBER_ACTIVE] — same body and key twice [ID-RENEW-0011] | Major | Untested |
| 12 | `ID-RENEW-0012` | Gia hạn gói thành viên (`/api/users/subscription/renew`) (same-key-different-plan) [Actor=MEMBER_ACTIVE] — reuse key MONTHLY then YEARLY [ID-RENEW-0012] | Major | Untested |
| 13 | `ID-RENEW-0013` | Gia hạn gói thành viên (`/api/users/subscription/renew`) (payment-decline) [Actor=MEMBER_ACTIVE] — Billing throws 400 decline [ID-RENEW-0013] | Major | Untested |
| 14 | `ID-RENEW-0014` | Gia hạn gói thành viên (`/api/users/subscription/renew`) (payment-timeout) [Actor=MEMBER_ACTIVE] — Billing timeout [ID-RENEW-0014] | Major | Untested |
| 15 | `ID-RENEW-0015` | Gia hạn gói thành viên (`/api/users/subscription/renew`) (amount-overpost) [Actor=MEMBER_ACTIVE] — extra amount=0.01 [ID-RENEW-0015] | Major | Untested |
| 16 | `ID-RENEW-0016` | Gia hạn gói thành viên (`/api/users/subscription/renew`) (active-end-future) [Actor=MEMBER_ACTIVE] — old end +10 days [ID-RENEW-0016] | Major | Untested |
| 17 | `ID-RENEW-0017` | Gia hạn gói thành viên (`/api/users/subscription/renew`) (expired-end-past) [Actor=MEMBER_ACTIVE] — end yesterday [ID-RENEW-0017] | Major | Untested |
| 18 | `ID-RENEW-0018` | Gia hạn gói thành viên (`/api/users/subscription/renew`) (no-existing-plan) [Actor=MEMBER_ACTIVE] — subscription dates null [ID-RENEW-0018] | Major | Untested |
| 19 | `ID-RENEW-0019` | Gia hạn gói thành viên (`/api/users/subscription/renew`) (legacy-monthly) [Actor=MEMBER_ACTIVE] — Billing disabled; MONTHLY; valid 12-digit card [ID-RENEW-0019] | Major | Untested |
| 20 | `ID-RENEW-0020` | Gia hạn gói thành viên (`/api/users/subscription/renew`) (legacy-yearly) [Actor=MEMBER_ACTIVE] — Billing disabled; YEARLY [ID-RENEW-0020] | Major | Untested |
| 21 | `ID-RENEW-0021` | Gia hạn gói thành viên (`/api/users/subscription/renew`) (legacy-invalid-card-length) [Actor=MEMBER_ACTIVE] — Billing disabled; 11-digit card [ID-RENEW-0021] | Major | Untested |
| 22 | `ID-RENEW-0022` | Gia hạn gói thành viên (`/api/users/subscription/renew`) (legacy-expired-card) [Actor=MEMBER_ACTIVE] — Billing disabled; expired card date [ID-RENEW-0022] | Major | Untested |
| 23 | `ID-RENEW-0023` | Gia hạn gói thành viên (`/api/users/subscription/renew`) (new-plan-does-not-match-user) [Actor=MEMBER_ACTIVE] — M0 monthly becomes annual [ID-RENEW-0023] | Major | Untested |
| 24 | `ID-RENEW-0024` | Gia hạn gói thành viên (`/api/users/subscription/renew`) (authenticated-role-policy) [Actor=MEMBER_ACTIVE] — caller role checked for renewal [ID-RENEW-0024] | Major | Untested |
| 25 | `ID-RENEW-0025` | Gia hạn gói thành viên (`/api/users/subscription/renew`) (monthly-billing-active) [Actor=MEMBER_EXPIRED] — MONTHLY; active member; Billing enabled; key unique [ID-RENEW-0025] | Major | Untested |
| 26 | `ID-RENEW-0026` | Gia hạn gói thành viên (`/api/users/subscription/renew`) (yearly-billing-active) [Actor=MEMBER_EXPIRED] — YEARLY; active member; Billing enabled; key unique [ID-RENEW-0026] | Major | Untested |
| 27 | `ID-RENEW-0027` | Gia hạn gói thành viên (`/api/users/subscription/renew`) (annual-alias) [Actor=MEMBER_EXPIRED] — ANNUAL; Billing enabled [ID-RENEW-0027] | Major | Untested |
| 28 | `ID-RENEW-0028` | Gia hạn gói thành viên (`/api/users/subscription/renew`) (invalid-plan) [Actor=MEMBER_EXPIRED] — WEEKLY [ID-RENEW-0028] | Major | Untested |
| 29 | `ID-RENEW-0029` | Gia hạn gói thành viên (`/api/users/subscription/renew`) (missing-plan) [Actor=MEMBER_EXPIRED] — omit PlanType [ID-RENEW-0029] | Major | Untested |
| 30 | `ID-RENEW-0030` | Gia hạn gói thành viên (`/api/users/subscription/renew`) (missing-cardholder) [Actor=MEMBER_EXPIRED] — omit CardHolderName [ID-RENEW-0030] | Major | Untested |
| 31 | `ID-RENEW-0031` | Gia hạn gói thành viên (`/api/users/subscription/renew`) (missing-card) [Actor=MEMBER_EXPIRED] — omit CardNumber [ID-RENEW-0031] | Major | Untested |
| 32 | `ID-RENEW-0032` | Gia hạn gói thành viên (`/api/users/subscription/renew`) (missing-expiry) [Actor=MEMBER_EXPIRED] — omit ExpiryDate [ID-RENEW-0032] | Major | Untested |
| 33 | `ID-RENEW-0033` | Gia hạn gói thành viên (`/api/users/subscription/renew`) (missing-cvv) [Actor=MEMBER_EXPIRED] — omit Cvv [ID-RENEW-0033] | Major | Untested |
| 34 | `ID-RENEW-0034` | Gia hạn gói thành viên (`/api/users/subscription/renew`) (header-absent) [Actor=MEMBER_EXPIRED] — no Idempotency-Key [ID-RENEW-0034] | Major | Untested |
| 35 | `ID-RENEW-0035` | Gia hạn gói thành viên (`/api/users/subscription/renew`) (same-key-replay) [Actor=MEMBER_EXPIRED] — same body and key twice [ID-RENEW-0035] | Major | Untested |
| 36 | `ID-RENEW-0036` | Gia hạn gói thành viên (`/api/users/subscription/renew`) (same-key-different-plan) [Actor=MEMBER_EXPIRED] — reuse key MONTHLY then YEARLY [ID-RENEW-0036] | Major | Untested |
| 37 | `ID-RENEW-0037` | Gia hạn gói thành viên (`/api/users/subscription/renew`) (payment-decline) [Actor=MEMBER_EXPIRED] — Billing throws 400 decline [ID-RENEW-0037] | Major | Untested |
| 38 | `ID-RENEW-0038` | Gia hạn gói thành viên (`/api/users/subscription/renew`) (payment-timeout) [Actor=MEMBER_EXPIRED] — Billing timeout [ID-RENEW-0038] | Major | Untested |
| 39 | `ID-RENEW-0039` | Gia hạn gói thành viên (`/api/users/subscription/renew`) (amount-overpost) [Actor=MEMBER_EXPIRED] — extra amount=0.01 [ID-RENEW-0039] | Major | Untested |
| 40 | `ID-RENEW-0040` | Gia hạn gói thành viên (`/api/users/subscription/renew`) (active-end-future) [Actor=MEMBER_EXPIRED] — old end +10 days [ID-RENEW-0040] | Major | Untested |
| 41 | `ID-RENEW-0041` | Gia hạn gói thành viên (`/api/users/subscription/renew`) (expired-end-past) [Actor=MEMBER_EXPIRED] — end yesterday [ID-RENEW-0041] | Major | Untested |
| 42 | `ID-RENEW-0042` | Gia hạn gói thành viên (`/api/users/subscription/renew`) (no-existing-plan) [Actor=MEMBER_EXPIRED] — subscription dates null [ID-RENEW-0042] | Major | Untested |
| 43 | `ID-RENEW-0043` | Gia hạn gói thành viên (`/api/users/subscription/renew`) (legacy-monthly) [Actor=MEMBER_EXPIRED] — Billing disabled; MONTHLY; valid 12-digit card [ID-RENEW-0043] | Major | Untested |
| 44 | `ID-RENEW-0044` | Gia hạn gói thành viên (`/api/users/subscription/renew`) (legacy-yearly) [Actor=MEMBER_EXPIRED] — Billing disabled; YEARLY [ID-RENEW-0044] | Major | Untested |
| 45 | `ID-RENEW-0045` | Gia hạn gói thành viên (`/api/users/subscription/renew`) (legacy-invalid-card-length) [Actor=MEMBER_EXPIRED] — Billing disabled; 11-digit card [ID-RENEW-0045] | Major | Untested |
| 46 | `ID-RENEW-0046` | Gia hạn gói thành viên (`/api/users/subscription/renew`) (legacy-expired-card) [Actor=MEMBER_EXPIRED] — Billing disabled; expired card date [ID-RENEW-0046] | Major | Untested |
| 47 | `ID-RENEW-0047` | Gia hạn gói thành viên (`/api/users/subscription/renew`) (new-plan-does-not-match-user) [Actor=MEMBER_EXPIRED] — M0 monthly becomes annual [ID-RENEW-0047] | Major | Untested |
| 48 | `ID-RENEW-0048` | Gia hạn gói thành viên (`/api/users/subscription/renew`) (authenticated-role-policy) [Actor=MEMBER_EXPIRED] — caller role checked for renewal [ID-RENEW-0048] | Major | Untested |
| 49 | `ID-RENEW-0049` | Gia hạn gói thành viên (`/api/users/subscription/renew`) (monthly-billing-active) [Actor=CHEF] — MONTHLY; active member; Billing enabled; key unique [ID-RENEW-0049] | Major | Untested |
| 50 | `ID-RENEW-0050` | Gia hạn gói thành viên (`/api/users/subscription/renew`) (yearly-billing-active) [Actor=CHEF] — YEARLY; active member; Billing enabled; key unique [ID-RENEW-0050] | Major | Untested |
| 51 | `ID-RENEW-0051` | Gia hạn gói thành viên (`/api/users/subscription/renew`) (annual-alias) [Actor=CHEF] — ANNUAL; Billing enabled [ID-RENEW-0051] | Major | Untested |
| 52 | `ID-RENEW-0052` | Gia hạn gói thành viên (`/api/users/subscription/renew`) (invalid-plan) [Actor=CHEF] — WEEKLY [ID-RENEW-0052] | Major | Untested |
| 53 | `ID-RENEW-0053` | Gia hạn gói thành viên (`/api/users/subscription/renew`) (missing-plan) [Actor=CHEF] — omit PlanType [ID-RENEW-0053] | Major | Untested |
| 54 | `ID-RENEW-0054` | Gia hạn gói thành viên (`/api/users/subscription/renew`) (missing-cardholder) [Actor=CHEF] — omit CardHolderName [ID-RENEW-0054] | Major | Untested |
| 55 | `ID-RENEW-0055` | Gia hạn gói thành viên (`/api/users/subscription/renew`) (missing-card) [Actor=CHEF] — omit CardNumber [ID-RENEW-0055] | Major | Untested |
| 56 | `ID-RENEW-0056` | Gia hạn gói thành viên (`/api/users/subscription/renew`) (missing-expiry) [Actor=CHEF] — omit ExpiryDate [ID-RENEW-0056] | Major | Untested |
| 57 | `ID-RENEW-0057` | Gia hạn gói thành viên (`/api/users/subscription/renew`) (missing-cvv) [Actor=CHEF] — omit Cvv [ID-RENEW-0057] | Major | Untested |
| 58 | `ID-RENEW-0058` | Gia hạn gói thành viên (`/api/users/subscription/renew`) (header-absent) [Actor=CHEF] — no Idempotency-Key [ID-RENEW-0058] | Major | Untested |
| 59 | `ID-RENEW-0059` | Gia hạn gói thành viên (`/api/users/subscription/renew`) (same-key-replay) [Actor=CHEF] — same body and key twice [ID-RENEW-0059] | Major | Untested |
| 60 | `ID-RENEW-0060` | Gia hạn gói thành viên (`/api/users/subscription/renew`) (same-key-different-plan) [Actor=CHEF] — reuse key MONTHLY then YEARLY [ID-RENEW-0060] | Major | Untested |
| 61 | `ID-RENEW-0061` | Gia hạn gói thành viên (`/api/users/subscription/renew`) (payment-decline) [Actor=CHEF] — Billing throws 400 decline [ID-RENEW-0061] | Major | Untested |
| 62 | `ID-RENEW-0062` | Gia hạn gói thành viên (`/api/users/subscription/renew`) (payment-timeout) [Actor=CHEF] — Billing timeout [ID-RENEW-0062] | Major | Untested |
| 63 | `ID-RENEW-0063` | Gia hạn gói thành viên (`/api/users/subscription/renew`) (amount-overpost) [Actor=CHEF] — extra amount=0.01 [ID-RENEW-0063] | Major | Untested |
| 64 | `ID-RENEW-0064` | Gia hạn gói thành viên (`/api/users/subscription/renew`) (active-end-future) [Actor=CHEF] — old end +10 days [ID-RENEW-0064] | Major | Untested |
| 65 | `ID-RENEW-0065` | Gia hạn gói thành viên (`/api/users/subscription/renew`) (expired-end-past) [Actor=CHEF] — end yesterday [ID-RENEW-0065] | Major | Untested |
| 66 | `ID-RENEW-0066` | Gia hạn gói thành viên (`/api/users/subscription/renew`) (no-existing-plan) [Actor=CHEF] — subscription dates null [ID-RENEW-0066] | Major | Untested |
| 67 | `ID-RENEW-0067` | Gia hạn gói thành viên (`/api/users/subscription/renew`) (legacy-monthly) [Actor=CHEF] — Billing disabled; MONTHLY; valid 12-digit card [ID-RENEW-0067] | Major | Untested |
| 68 | `ID-RENEW-0068` | Gia hạn gói thành viên (`/api/users/subscription/renew`) (legacy-yearly) [Actor=CHEF] — Billing disabled; YEARLY [ID-RENEW-0068] | Major | Untested |
| 69 | `ID-RENEW-0069` | Gia hạn gói thành viên (`/api/users/subscription/renew`) (legacy-invalid-card-length) [Actor=CHEF] — Billing disabled; 11-digit card [ID-RENEW-0069] | Major | Untested |
| 70 | `ID-RENEW-0070` | Gia hạn gói thành viên (`/api/users/subscription/renew`) (legacy-expired-card) [Actor=CHEF] — Billing disabled; expired card date [ID-RENEW-0070] | Major | Untested |
| 71 | `ID-RENEW-0071` | Gia hạn gói thành viên (`/api/users/subscription/renew`) (new-plan-does-not-match-user) [Actor=CHEF] — M0 monthly becomes annual [ID-RENEW-0071] | Major | Untested |
| 72 | `ID-RENEW-0072` | Gia hạn gói thành viên (`/api/users/subscription/renew`) (authenticated-role-policy) [Actor=CHEF] — caller role checked for renewal [ID-RENEW-0072] | Major | Untested |
| 73 | `ID-RENEW-0073` | Gia hạn gói thành viên (`/api/users/subscription/renew`) (monthly-billing-active) [Actor=ADMIN] — MONTHLY; active member; Billing enabled; key unique [ID-RENEW-0073] | Major | Untested |
| 74 | `ID-RENEW-0074` | Gia hạn gói thành viên (`/api/users/subscription/renew`) (yearly-billing-active) [Actor=ADMIN] — YEARLY; active member; Billing enabled; key unique [ID-RENEW-0074] | Major | Untested |
| 75 | `ID-RENEW-0075` | Gia hạn gói thành viên (`/api/users/subscription/renew`) (annual-alias) [Actor=ADMIN] — ANNUAL; Billing enabled [ID-RENEW-0075] | Major | Untested |
| 76 | `ID-RENEW-0076` | Gia hạn gói thành viên (`/api/users/subscription/renew`) (invalid-plan) [Actor=ADMIN] — WEEKLY [ID-RENEW-0076] | Major | Untested |
| 77 | `ID-RENEW-0077` | Gia hạn gói thành viên (`/api/users/subscription/renew`) (missing-plan) [Actor=ADMIN] — omit PlanType [ID-RENEW-0077] | Major | Untested |
| 78 | `ID-RENEW-0078` | Gia hạn gói thành viên (`/api/users/subscription/renew`) (missing-cardholder) [Actor=ADMIN] — omit CardHolderName [ID-RENEW-0078] | Major | Untested |
| 79 | `ID-RENEW-0079` | Gia hạn gói thành viên (`/api/users/subscription/renew`) (missing-card) [Actor=ADMIN] — omit CardNumber [ID-RENEW-0079] | Major | Untested |
| 80 | `ID-RENEW-0080` | Gia hạn gói thành viên (`/api/users/subscription/renew`) (missing-expiry) [Actor=ADMIN] — omit ExpiryDate [ID-RENEW-0080] | Major | Untested |
| 81 | `ID-RENEW-0081` | Gia hạn gói thành viên (`/api/users/subscription/renew`) (missing-cvv) [Actor=ADMIN] — omit Cvv [ID-RENEW-0081] | Major | Untested |
| 82 | `ID-RENEW-0082` | Gia hạn gói thành viên (`/api/users/subscription/renew`) (header-absent) [Actor=ADMIN] — no Idempotency-Key [ID-RENEW-0082] | Major | Untested |
| 83 | `ID-RENEW-0083` | Gia hạn gói thành viên (`/api/users/subscription/renew`) (same-key-replay) [Actor=ADMIN] — same body and key twice [ID-RENEW-0083] | Major | Untested |
| 84 | `ID-RENEW-0084` | Gia hạn gói thành viên (`/api/users/subscription/renew`) (same-key-different-plan) [Actor=ADMIN] — reuse key MONTHLY then YEARLY [ID-RENEW-0084] | Major | Untested |
| 85 | `ID-RENEW-0085` | Gia hạn gói thành viên (`/api/users/subscription/renew`) (payment-decline) [Actor=ADMIN] — Billing throws 400 decline [ID-RENEW-0085] | Major | Untested |
| 86 | `ID-RENEW-0086` | Gia hạn gói thành viên (`/api/users/subscription/renew`) (payment-timeout) [Actor=ADMIN] — Billing timeout [ID-RENEW-0086] | Major | Untested |
| 87 | `ID-RENEW-0087` | Gia hạn gói thành viên (`/api/users/subscription/renew`) (amount-overpost) [Actor=ADMIN] — extra amount=0.01 [ID-RENEW-0087] | Major | Untested |
| 88 | `ID-RENEW-0088` | Gia hạn gói thành viên (`/api/users/subscription/renew`) (active-end-future) [Actor=ADMIN] — old end +10 days [ID-RENEW-0088] | Major | Untested |
| 89 | `ID-RENEW-0089` | Gia hạn gói thành viên (`/api/users/subscription/renew`) (expired-end-past) [Actor=ADMIN] — end yesterday [ID-RENEW-0089] | Major | Untested |
| 90 | `ID-RENEW-0090` | Gia hạn gói thành viên (`/api/users/subscription/renew`) (no-existing-plan) [Actor=ADMIN] — subscription dates null [ID-RENEW-0090] | Major | Untested |
| 91 | `ID-RENEW-0091` | Gia hạn gói thành viên (`/api/users/subscription/renew`) (legacy-monthly) [Actor=ADMIN] — Billing disabled; MONTHLY; valid 12-digit card [ID-RENEW-0091] | Major | Untested |
| 92 | `ID-RENEW-0092` | Gia hạn gói thành viên (`/api/users/subscription/renew`) (legacy-yearly) [Actor=ADMIN] — Billing disabled; YEARLY [ID-RENEW-0092] | Major | Untested |
| 93 | `ID-RENEW-0093` | Gia hạn gói thành viên (`/api/users/subscription/renew`) (legacy-invalid-card-length) [Actor=ADMIN] — Billing disabled; 11-digit card [ID-RENEW-0093] | Major | Untested |
| 94 | `ID-RENEW-0094` | Gia hạn gói thành viên (`/api/users/subscription/renew`) (legacy-expired-card) [Actor=ADMIN] — Billing disabled; expired card date [ID-RENEW-0094] | Major | Untested |
| 95 | `ID-RENEW-0095` | Gia hạn gói thành viên (`/api/users/subscription/renew`) (new-plan-does-not-match-user) [Actor=ADMIN] — M0 monthly becomes annual [ID-RENEW-0095] | Major | Untested |
| 96 | `ID-RENEW-0096` | Gia hạn gói thành viên (`/api/users/subscription/renew`) (authenticated-role-policy) [Actor=ADMIN] — caller role checked for renewal [ID-RENEW-0096] | Major | Untested |
| 97 | `ID-RENEW-0097` | Gia hạn gói thành viên (`/api/users/subscription/renew`) (monthly-billing-active) [Actor=MEMBER_OTHER] — MONTHLY; active member; Billing enabled; key unique [ID-RENEW-0097] | Major | Untested |
| 98 | `ID-RENEW-0098` | Gia hạn gói thành viên (`/api/users/subscription/renew`) (yearly-billing-active) [Actor=MEMBER_OTHER] — YEARLY; active member; Billing enabled; key unique [ID-RENEW-0098] | Major | Untested |
| 99 | `ID-RENEW-0099` | Gia hạn gói thành viên (`/api/users/subscription/renew`) (annual-alias) [Actor=MEMBER_OTHER] — ANNUAL; Billing enabled [ID-RENEW-0099] | Major | Untested |
| 100 | `ID-RENEW-0100` | Gia hạn gói thành viên (`/api/users/subscription/renew`) (invalid-plan) [Actor=MEMBER_OTHER] — WEEKLY [ID-RENEW-0100] | Major | Untested |
| 101 | `ID-RENEW-0101` | Gia hạn gói thành viên (`/api/users/subscription/renew`) (missing-plan) [Actor=MEMBER_OTHER] — omit PlanType [ID-RENEW-0101] | Major | Untested |
| 102 | `ID-RENEW-0102` | Gia hạn gói thành viên (`/api/users/subscription/renew`) (missing-cardholder) [Actor=MEMBER_OTHER] — omit CardHolderName [ID-RENEW-0102] | Major | Untested |
| 103 | `ID-RENEW-0103` | Gia hạn gói thành viên (`/api/users/subscription/renew`) (missing-card) [Actor=MEMBER_OTHER] — omit CardNumber [ID-RENEW-0103] | Major | Untested |
| 104 | `ID-RENEW-0104` | Gia hạn gói thành viên (`/api/users/subscription/renew`) (missing-expiry) [Actor=MEMBER_OTHER] — omit ExpiryDate [ID-RENEW-0104] | Major | Untested |
| 105 | `ID-RENEW-0105` | Gia hạn gói thành viên (`/api/users/subscription/renew`) (missing-cvv) [Actor=MEMBER_OTHER] — omit Cvv [ID-RENEW-0105] | Major | Untested |
| 106 | `ID-RENEW-0106` | Gia hạn gói thành viên (`/api/users/subscription/renew`) (header-absent) [Actor=MEMBER_OTHER] — no Idempotency-Key [ID-RENEW-0106] | Major | Untested |
| 107 | `ID-RENEW-0107` | Gia hạn gói thành viên (`/api/users/subscription/renew`) (same-key-replay) [Actor=MEMBER_OTHER] — same body and key twice [ID-RENEW-0107] | Major | Untested |
| 108 | `ID-RENEW-0108` | Gia hạn gói thành viên (`/api/users/subscription/renew`) (same-key-different-plan) [Actor=MEMBER_OTHER] — reuse key MONTHLY then YEARLY [ID-RENEW-0108] | Major | Untested |
| 109 | `ID-RENEW-0109` | Gia hạn gói thành viên (`/api/users/subscription/renew`) (payment-decline) [Actor=MEMBER_OTHER] — Billing throws 400 decline [ID-RENEW-0109] | Major | Untested |
| 110 | `ID-RENEW-0110` | Gia hạn gói thành viên (`/api/users/subscription/renew`) (payment-timeout) [Actor=MEMBER_OTHER] — Billing timeout [ID-RENEW-0110] | Major | Untested |
| 111 | `ID-RENEW-0111` | Gia hạn gói thành viên (`/api/users/subscription/renew`) (amount-overpost) [Actor=MEMBER_OTHER] — extra amount=0.01 [ID-RENEW-0111] | Major | Untested |
| 112 | `ID-RENEW-0112` | Gia hạn gói thành viên (`/api/users/subscription/renew`) (active-end-future) [Actor=MEMBER_OTHER] — old end +10 days [ID-RENEW-0112] | Major | Untested |
| 113 | `ID-RENEW-0113` | Gia hạn gói thành viên (`/api/users/subscription/renew`) (expired-end-past) [Actor=MEMBER_OTHER] — end yesterday [ID-RENEW-0113] | Major | Untested |
| 114 | `ID-RENEW-0114` | Gia hạn gói thành viên (`/api/users/subscription/renew`) (no-existing-plan) [Actor=MEMBER_OTHER] — subscription dates null [ID-RENEW-0114] | Major | Untested |
| 115 | `ID-RENEW-0115` | Gia hạn gói thành viên (`/api/users/subscription/renew`) (legacy-monthly) [Actor=MEMBER_OTHER] — Billing disabled; MONTHLY; valid 12-digit card [ID-RENEW-0115] | Major | Untested |
| 116 | `ID-RENEW-0116` | Gia hạn gói thành viên (`/api/users/subscription/renew`) (legacy-yearly) [Actor=MEMBER_OTHER] — Billing disabled; YEARLY [ID-RENEW-0116] | Major | Untested |
| 117 | `ID-RENEW-0117` | Gia hạn gói thành viên (`/api/users/subscription/renew`) (legacy-invalid-card-length) [Actor=MEMBER_OTHER] — Billing disabled; 11-digit card [ID-RENEW-0117] | Major | Untested |
| 118 | `ID-RENEW-0118` | Gia hạn gói thành viên (`/api/users/subscription/renew`) (legacy-expired-card) [Actor=MEMBER_OTHER] — Billing disabled; expired card date [ID-RENEW-0118] | Major | Untested |
| 119 | `ID-RENEW-0119` | Gia hạn gói thành viên (`/api/users/subscription/renew`) (new-plan-does-not-match-user) [Actor=MEMBER_OTHER] — M0 monthly becomes annual [ID-RENEW-0119] | Major | Untested |
| 120 | `ID-RENEW-0120` | Gia hạn gói thành viên (`/api/users/subscription/renew`) (authenticated-role-policy) [Actor=MEMBER_OTHER] — caller role checked for renewal [ID-RENEW-0120] | Major | Untested |

## Chi tiết test case (đủ 14 phần tử)

### 1. ID-RENEW-0001 — Gia hạn gói thành viên (`/api/users/subscription/renew`) (monthly-billing-active) [Actor=MEMBER_ACTIVE] — MONTHLY; active member; Billing enabled; key unique [ID-RENEW-0001]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 1 |
| 2 | **ID/Mã kiểm thử** | ID-RENEW-0001 |
| 3 | **Tên kiểm thử** | Gia hạn gói thành viên (`/api/users/subscription/renew`) (monthly-billing-active) [Actor=MEMBER_ACTIVE] — MONTHLY; active member; Billing enabled; key unique [ID-RENEW-0001] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Subscription renewal' khi 'monthly-billing-active' bằng dữ liệu 'MONTHLY; active member; Billing enabled; key unique'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Actor=MEMBER_ACTIVE; subscription state assigned by scenario; billing mode assigned by scenario |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Cấu hình Billing stub thành công/từ chối/lỗi đúng case; ghi số lần gọi và dữ liệu được forward. 3) Thực hiện chính xác: POST /api/users/subscription/renew; Member bearer; plan and Idempotency-Key from TestData; use test-only payment fields from 01a. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: monthly-billing-active: Actor=MEMBER_ACTIVE — MONTHLY; active member; Billing enabled; key unique]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture values: Actor=MEMBER_ACTIVE; subscription state assigned by scenario; billing mode assigned by scenario; case input: MONTHLY; active member; Billing enabled; key unique; request/action: POST /api/users/subscription/renew; Member bearer; plan and Idempotency-Key from TestData; use test-only payment fields from 01a |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 200. Đối chiếu subscription, payment, idempotency và quyền sau gia hạn; lỗi Billing không được cấp quyền hoặc tạo session sai. Xác nhận đúng số Billing calls, payment outcome, subscription/outbox/token và cookie; không log hoặc trả credential/card data. Expected theo source/acceptance: 200; amount/dates from Billing; member updated [Đối chiếu cho biến thể: monthly-billing-active: Actor=MEMBER_ACTIVE — MONTHLY; active member; Billing enabled; key unique] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: UsersController.RenewSubscription; UserService.RenewSubscriptionAsync; BillingServiceClient. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 2. ID-RENEW-0002 — Gia hạn gói thành viên (`/api/users/subscription/renew`) (yearly-billing-active) [Actor=MEMBER_ACTIVE] — YEARLY; active member; Billing enabled; key unique [ID-RENEW-0002]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 2 |
| 2 | **ID/Mã kiểm thử** | ID-RENEW-0002 |
| 3 | **Tên kiểm thử** | Gia hạn gói thành viên (`/api/users/subscription/renew`) (yearly-billing-active) [Actor=MEMBER_ACTIVE] — YEARLY; active member; Billing enabled; key unique [ID-RENEW-0002] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Subscription renewal' khi 'yearly-billing-active' bằng dữ liệu 'YEARLY; active member; Billing enabled; key unique'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Actor=MEMBER_ACTIVE; subscription state assigned by scenario; billing mode assigned by scenario |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Cấu hình Billing stub thành công/từ chối/lỗi đúng case; ghi số lần gọi và dữ liệu được forward. 3) Thực hiện chính xác: POST /api/users/subscription/renew; Member bearer; plan and Idempotency-Key from TestData; use test-only payment fields from 01a. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: yearly-billing-active: Actor=MEMBER_ACTIVE — YEARLY; active member; Billing enabled; key unique]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture values: Actor=MEMBER_ACTIVE; subscription state assigned by scenario; billing mode assigned by scenario; case input: YEARLY; active member; Billing enabled; key unique; request/action: POST /api/users/subscription/renew; Member bearer; plan and Idempotency-Key from TestData; use test-only payment fields from 01a |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 200. Đối chiếu subscription, payment, idempotency và quyền sau gia hạn; lỗi Billing không được cấp quyền hoặc tạo session sai. Xác nhận đúng số Billing calls, payment outcome, subscription/outbox/token và cookie; không log hoặc trả credential/card data. Expected theo source/acceptance: 200; amount 100; dates from Billing [Đối chiếu cho biến thể: yearly-billing-active: Actor=MEMBER_ACTIVE — YEARLY; active member; Billing enabled; key unique] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: UsersController.RenewSubscription; UserService.RenewSubscriptionAsync; BillingServiceClient. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 3. ID-RENEW-0003 — Gia hạn gói thành viên (`/api/users/subscription/renew`) (annual-alias) [Actor=MEMBER_ACTIVE] — ANNUAL; Billing enabled [ID-RENEW-0003]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 3 |
| 2 | **ID/Mã kiểm thử** | ID-RENEW-0003 |
| 3 | **Tên kiểm thử** | Gia hạn gói thành viên (`/api/users/subscription/renew`) (annual-alias) [Actor=MEMBER_ACTIVE] — ANNUAL; Billing enabled [ID-RENEW-0003] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Subscription renewal' khi 'annual-alias' bằng dữ liệu 'ANNUAL; Billing enabled'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Actor=MEMBER_ACTIVE; subscription state assigned by scenario; billing mode assigned by scenario |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Cấu hình Billing stub thành công/từ chối/lỗi đúng case; ghi số lần gọi và dữ liệu được forward. 3) Thực hiện chính xác: POST /api/users/subscription/renew; Member bearer; plan and Idempotency-Key from TestData; use test-only payment fields from 01a. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: annual-alias: Actor=MEMBER_ACTIVE — ANNUAL; Billing enabled]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture values: Actor=MEMBER_ACTIVE; subscription state assigned by scenario; billing mode assigned by scenario; case input: ANNUAL; Billing enabled; request/action: POST /api/users/subscription/renew; Member bearer; plan and Idempotency-Key from TestData; use test-only payment fields from 01a |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 200. Đối chiếu subscription, payment, idempotency và quyền sau gia hạn; lỗi Billing không được cấp quyền hoặc tạo session sai. Xác nhận đúng số Billing calls, payment outcome, subscription/outbox/token và cookie; không log hoặc trả credential/card data. Expected theo source/acceptance: 200; normalized YEARLY [Đối chiếu cho biến thể: annual-alias: Actor=MEMBER_ACTIVE — ANNUAL; Billing enabled] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: UsersController.RenewSubscription; UserService.RenewSubscriptionAsync; BillingServiceClient. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 4. ID-RENEW-0004 — Gia hạn gói thành viên (`/api/users/subscription/renew`) (invalid-plan) [Actor=MEMBER_ACTIVE] — WEEKLY [ID-RENEW-0004]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 4 |
| 2 | **ID/Mã kiểm thử** | ID-RENEW-0004 |
| 3 | **Tên kiểm thử** | Gia hạn gói thành viên (`/api/users/subscription/renew`) (invalid-plan) [Actor=MEMBER_ACTIVE] — WEEKLY [ID-RENEW-0004] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Subscription renewal' khi 'invalid-plan' bằng dữ liệu 'WEEKLY'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Actor=MEMBER_ACTIVE; subscription state assigned by scenario; billing mode assigned by scenario |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Cấu hình Billing stub thành công/từ chối/lỗi đúng case; ghi số lần gọi và dữ liệu được forward. 3) Thực hiện chính xác: POST /api/users/subscription/renew; Member bearer; plan and Idempotency-Key from TestData; use test-only payment fields from 01a. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: invalid-plan: Actor=MEMBER_ACTIVE — WEEKLY]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture values: Actor=MEMBER_ACTIVE; subscription state assigned by scenario; billing mode assigned by scenario; case input: WEEKLY; request/action: POST /api/users/subscription/renew; Member bearer; plan and Idempotency-Key from TestData; use test-only payment fields from 01a |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 400. Đối chiếu subscription, payment, idempotency và quyền sau gia hạn; lỗi Billing không được cấp quyền hoặc tạo session sai. Xác nhận đúng số Billing calls, payment outcome, subscription/outbox/token và cookie; không log hoặc trả credential/card data. Expected theo source/acceptance: 400/no Billing transaction [Đối chiếu cho biến thể: invalid-plan: Actor=MEMBER_ACTIVE — WEEKLY] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: UsersController.RenewSubscription; UserService.RenewSubscriptionAsync; BillingServiceClient. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 5. ID-RENEW-0005 — Gia hạn gói thành viên (`/api/users/subscription/renew`) (missing-plan) [Actor=MEMBER_ACTIVE] — omit PlanType [ID-RENEW-0005]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 5 |
| 2 | **ID/Mã kiểm thử** | ID-RENEW-0005 |
| 3 | **Tên kiểm thử** | Gia hạn gói thành viên (`/api/users/subscription/renew`) (missing-plan) [Actor=MEMBER_ACTIVE] — omit PlanType [ID-RENEW-0005] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Subscription renewal' khi 'missing-plan' bằng dữ liệu 'omit PlanType'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Actor=MEMBER_ACTIVE; subscription state assigned by scenario; billing mode assigned by scenario |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Cấu hình Billing stub thành công/từ chối/lỗi đúng case; ghi số lần gọi và dữ liệu được forward. 3) Thực hiện chính xác: POST /api/users/subscription/renew; Member bearer; plan and Idempotency-Key from TestData; use test-only payment fields from 01a. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: missing-plan: Actor=MEMBER_ACTIVE — omit PlanType]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture values: Actor=MEMBER_ACTIVE; subscription state assigned by scenario; billing mode assigned by scenario; case input: omit PlanType; request/action: POST /api/users/subscription/renew; Member bearer; plan and Idempotency-Key from TestData; use test-only payment fields from 01a |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 400. Đối chiếu subscription, payment, idempotency và quyền sau gia hạn; lỗi Billing không được cấp quyền hoặc tạo session sai. Xác nhận đúng số Billing calls, payment outcome, subscription/outbox/token và cookie; không log hoặc trả credential/card data. Expected theo source/acceptance: 400 model validation [Đối chiếu cho biến thể: missing-plan: Actor=MEMBER_ACTIVE — omit PlanType] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: UsersController.RenewSubscription; UserService.RenewSubscriptionAsync; BillingServiceClient. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 6. ID-RENEW-0006 — Gia hạn gói thành viên (`/api/users/subscription/renew`) (missing-cardholder) [Actor=MEMBER_ACTIVE] — omit CardHolderName [ID-RENEW-0006]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 6 |
| 2 | **ID/Mã kiểm thử** | ID-RENEW-0006 |
| 3 | **Tên kiểm thử** | Gia hạn gói thành viên (`/api/users/subscription/renew`) (missing-cardholder) [Actor=MEMBER_ACTIVE] — omit CardHolderName [ID-RENEW-0006] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Subscription renewal' khi 'missing-cardholder' bằng dữ liệu 'omit CardHolderName'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Actor=MEMBER_ACTIVE; subscription state assigned by scenario; billing mode assigned by scenario |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Cấu hình Billing stub thành công/từ chối/lỗi đúng case; ghi số lần gọi và dữ liệu được forward. 3) Thực hiện chính xác: POST /api/users/subscription/renew; Member bearer; plan and Idempotency-Key from TestData; use test-only payment fields from 01a. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: missing-cardholder: Actor=MEMBER_ACTIVE — omit CardHolderName]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture values: Actor=MEMBER_ACTIVE; subscription state assigned by scenario; billing mode assigned by scenario; case input: omit CardHolderName; request/action: POST /api/users/subscription/renew; Member bearer; plan and Idempotency-Key from TestData; use test-only payment fields from 01a |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 400. Đối chiếu subscription, payment, idempotency và quyền sau gia hạn; lỗi Billing không được cấp quyền hoặc tạo session sai. Xác nhận đúng số Billing calls, payment outcome, subscription/outbox/token và cookie; không log hoặc trả credential/card data. Expected theo source/acceptance: 400 model validation [Đối chiếu cho biến thể: missing-cardholder: Actor=MEMBER_ACTIVE — omit CardHolderName] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: UsersController.RenewSubscription; UserService.RenewSubscriptionAsync; BillingServiceClient. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 7. ID-RENEW-0007 — Gia hạn gói thành viên (`/api/users/subscription/renew`) (missing-card) [Actor=MEMBER_ACTIVE] — omit CardNumber [ID-RENEW-0007]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 7 |
| 2 | **ID/Mã kiểm thử** | ID-RENEW-0007 |
| 3 | **Tên kiểm thử** | Gia hạn gói thành viên (`/api/users/subscription/renew`) (missing-card) [Actor=MEMBER_ACTIVE] — omit CardNumber [ID-RENEW-0007] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Subscription renewal' khi 'missing-card' bằng dữ liệu 'omit CardNumber'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Actor=MEMBER_ACTIVE; subscription state assigned by scenario; billing mode assigned by scenario |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Cấu hình Billing stub thành công/từ chối/lỗi đúng case; ghi số lần gọi và dữ liệu được forward. 3) Thực hiện chính xác: POST /api/users/subscription/renew; Member bearer; plan and Idempotency-Key from TestData; use test-only payment fields from 01a. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: missing-card: Actor=MEMBER_ACTIVE — omit CardNumber]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture values: Actor=MEMBER_ACTIVE; subscription state assigned by scenario; billing mode assigned by scenario; case input: omit CardNumber; request/action: POST /api/users/subscription/renew; Member bearer; plan and Idempotency-Key from TestData; use test-only payment fields from 01a |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 400. Đối chiếu subscription, payment, idempotency và quyền sau gia hạn; lỗi Billing không được cấp quyền hoặc tạo session sai. Xác nhận đúng số Billing calls, payment outcome, subscription/outbox/token và cookie; không log hoặc trả credential/card data. Expected theo source/acceptance: 400 model validation [Đối chiếu cho biến thể: missing-card: Actor=MEMBER_ACTIVE — omit CardNumber] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: UsersController.RenewSubscription; UserService.RenewSubscriptionAsync; BillingServiceClient. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 8. ID-RENEW-0008 — Gia hạn gói thành viên (`/api/users/subscription/renew`) (missing-expiry) [Actor=MEMBER_ACTIVE] — omit ExpiryDate [ID-RENEW-0008]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 8 |
| 2 | **ID/Mã kiểm thử** | ID-RENEW-0008 |
| 3 | **Tên kiểm thử** | Gia hạn gói thành viên (`/api/users/subscription/renew`) (missing-expiry) [Actor=MEMBER_ACTIVE] — omit ExpiryDate [ID-RENEW-0008] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Subscription renewal' khi 'missing-expiry' bằng dữ liệu 'omit ExpiryDate'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Actor=MEMBER_ACTIVE; subscription state assigned by scenario; billing mode assigned by scenario |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Cấu hình Billing stub thành công/từ chối/lỗi đúng case; ghi số lần gọi và dữ liệu được forward. 3) Thực hiện chính xác: POST /api/users/subscription/renew; Member bearer; plan and Idempotency-Key from TestData; use test-only payment fields from 01a. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: missing-expiry: Actor=MEMBER_ACTIVE — omit ExpiryDate]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture values: Actor=MEMBER_ACTIVE; subscription state assigned by scenario; billing mode assigned by scenario; case input: omit ExpiryDate; request/action: POST /api/users/subscription/renew; Member bearer; plan and Idempotency-Key from TestData; use test-only payment fields from 01a |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 400. Đối chiếu subscription, payment, idempotency và quyền sau gia hạn; lỗi Billing không được cấp quyền hoặc tạo session sai. Xác nhận đúng số Billing calls, payment outcome, subscription/outbox/token và cookie; không log hoặc trả credential/card data. Expected theo source/acceptance: 400 model validation [Đối chiếu cho biến thể: missing-expiry: Actor=MEMBER_ACTIVE — omit ExpiryDate] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: UsersController.RenewSubscription; UserService.RenewSubscriptionAsync; BillingServiceClient. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 9. ID-RENEW-0009 — Gia hạn gói thành viên (`/api/users/subscription/renew`) (missing-cvv) [Actor=MEMBER_ACTIVE] — omit Cvv [ID-RENEW-0009]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 9 |
| 2 | **ID/Mã kiểm thử** | ID-RENEW-0009 |
| 3 | **Tên kiểm thử** | Gia hạn gói thành viên (`/api/users/subscription/renew`) (missing-cvv) [Actor=MEMBER_ACTIVE] — omit Cvv [ID-RENEW-0009] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Subscription renewal' khi 'missing-cvv' bằng dữ liệu 'omit Cvv'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Actor=MEMBER_ACTIVE; subscription state assigned by scenario; billing mode assigned by scenario |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Cấu hình Billing stub thành công/từ chối/lỗi đúng case; ghi số lần gọi và dữ liệu được forward. 3) Thực hiện chính xác: POST /api/users/subscription/renew; Member bearer; plan and Idempotency-Key from TestData; use test-only payment fields from 01a. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: missing-cvv: Actor=MEMBER_ACTIVE — omit Cvv]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture values: Actor=MEMBER_ACTIVE; subscription state assigned by scenario; billing mode assigned by scenario; case input: omit Cvv; request/action: POST /api/users/subscription/renew; Member bearer; plan and Idempotency-Key from TestData; use test-only payment fields from 01a |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 400. Đối chiếu subscription, payment, idempotency và quyền sau gia hạn; lỗi Billing không được cấp quyền hoặc tạo session sai. Xác nhận đúng số Billing calls, payment outcome, subscription/outbox/token và cookie; không log hoặc trả credential/card data. Expected theo source/acceptance: 400 model validation [Đối chiếu cho biến thể: missing-cvv: Actor=MEMBER_ACTIVE — omit Cvv] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: UsersController.RenewSubscription; UserService.RenewSubscriptionAsync; BillingServiceClient. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 10. ID-RENEW-0010 — Gia hạn gói thành viên (`/api/users/subscription/renew`) (header-absent) [Actor=MEMBER_ACTIVE] — no Idempotency-Key [ID-RENEW-0010]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 10 |
| 2 | **ID/Mã kiểm thử** | ID-RENEW-0010 |
| 3 | **Tên kiểm thử** | Gia hạn gói thành viên (`/api/users/subscription/renew`) (header-absent) [Actor=MEMBER_ACTIVE] — no Idempotency-Key [ID-RENEW-0010] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Subscription renewal' khi 'header-absent' bằng dữ liệu 'no Idempotency-Key'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Actor=MEMBER_ACTIVE; subscription state assigned by scenario; billing mode assigned by scenario |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Cấu hình Billing stub thành công/từ chối/lỗi đúng case; ghi số lần gọi và dữ liệu được forward. 3) Thực hiện chính xác: POST /api/users/subscription/renew; Member bearer; plan and Idempotency-Key from TestData; use test-only payment fields from 01a. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: header-absent: Actor=MEMBER_ACTIVE — no Idempotency-Key]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture values: Actor=MEMBER_ACTIVE; subscription state assigned by scenario; billing mode assigned by scenario; case input: no Idempotency-Key; request/action: POST /api/users/subscription/renew; Member bearer; plan and Idempotency-Key from TestData; use test-only payment fields from 01a |
| 8 | **Kết quả mong đợi** | Xác nhận phản hồi HTTP và trạng thái giao dịch khớp chính xác hợp đồng nguồn. Đối chiếu subscription, payment, idempotency và quyền sau gia hạn; lỗi Billing không được cấp quyền hoặc tạo session sai. Xác nhận đúng số Billing calls, payment outcome, subscription/outbox/token và cookie; không log hoặc trả credential/card data. Expected theo source/acceptance: source generates GUID; confirm contract says required [Đối chiếu cho biến thể: header-absent: Actor=MEMBER_ACTIVE — no Idempotency-Key] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: UsersController.RenewSubscription; UserService.RenewSubscriptionAsync; BillingServiceClient. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 11. ID-RENEW-0011 — Gia hạn gói thành viên (`/api/users/subscription/renew`) (same-key-replay) [Actor=MEMBER_ACTIVE] — same body and key twice [ID-RENEW-0011]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 11 |
| 2 | **ID/Mã kiểm thử** | ID-RENEW-0011 |
| 3 | **Tên kiểm thử** | Gia hạn gói thành viên (`/api/users/subscription/renew`) (same-key-replay) [Actor=MEMBER_ACTIVE] — same body and key twice [ID-RENEW-0011] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Subscription renewal' khi 'same-key-replay' bằng dữ liệu 'same body and key twice'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Actor=MEMBER_ACTIVE; subscription state assigned by scenario; billing mode assigned by scenario |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Cấu hình Billing stub thành công/từ chối/lỗi đúng case; ghi số lần gọi và dữ liệu được forward. 3) Thực hiện chính xác: POST /api/users/subscription/renew; Member bearer; plan and Idempotency-Key from TestData; use test-only payment fields from 01a. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: same-key-replay: Actor=MEMBER_ACTIVE — same body and key twice]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture values: Actor=MEMBER_ACTIVE; subscription state assigned by scenario; billing mode assigned by scenario; case input: same body and key twice; request/action: POST /api/users/subscription/renew; Member bearer; plan and Idempotency-Key from TestData; use test-only payment fields from 01a |
| 8 | **Kết quả mong đợi** | Xác nhận phản hồi HTTP và trạng thái giao dịch khớp chính xác hợp đồng nguồn. Đối chiếu subscription, payment, idempotency và quyền sau gia hạn; lỗi Billing không được cấp quyền hoặc tạo session sai. Xác nhận đúng số Billing calls, payment outcome, subscription/outbox/token và cookie; không log hoặc trả credential/card data. Expected theo source/acceptance: one logical checkout if downstream idempotency works [Đối chiếu cho biến thể: same-key-replay: Actor=MEMBER_ACTIVE — same body and key twice] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: UsersController.RenewSubscription; UserService.RenewSubscriptionAsync; BillingServiceClient. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 12. ID-RENEW-0012 — Gia hạn gói thành viên (`/api/users/subscription/renew`) (same-key-different-plan) [Actor=MEMBER_ACTIVE] — reuse key MONTHLY then YEARLY [ID-RENEW-0012]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 12 |
| 2 | **ID/Mã kiểm thử** | ID-RENEW-0012 |
| 3 | **Tên kiểm thử** | Gia hạn gói thành viên (`/api/users/subscription/renew`) (same-key-different-plan) [Actor=MEMBER_ACTIVE] — reuse key MONTHLY then YEARLY [ID-RENEW-0012] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Subscription renewal' khi 'same-key-different-plan' bằng dữ liệu 'reuse key MONTHLY then YEARLY'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Actor=MEMBER_ACTIVE; subscription state assigned by scenario; billing mode assigned by scenario |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Cấu hình Billing stub thành công/từ chối/lỗi đúng case; ghi số lần gọi và dữ liệu được forward. 3) Thực hiện chính xác: POST /api/users/subscription/renew; Member bearer; plan and Idempotency-Key from TestData; use test-only payment fields from 01a. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: same-key-different-plan: Actor=MEMBER_ACTIVE — reuse key MONTHLY then YEARLY]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture values: Actor=MEMBER_ACTIVE; subscription state assigned by scenario; billing mode assigned by scenario; case input: reuse key MONTHLY then YEARLY; request/action: POST /api/users/subscription/renew; Member bearer; plan and Idempotency-Key from TestData; use test-only payment fields from 01a |
| 8 | **Kết quả mong đợi** | Xác nhận phản hồi HTTP và trạng thái giao dịch khớp chính xác hợp đồng nguồn. Đối chiếu subscription, payment, idempotency và quyền sau gia hạn; lỗi Billing không được cấp quyền hoặc tạo session sai. Xác nhận đúng số Billing calls, payment outcome, subscription/outbox/token và cookie; không log hoặc trả credential/card data. Expected theo source/acceptance: Billing returns original subscription; no second charge; fingerprint gap [Đối chiếu cho biến thể: same-key-different-plan: Actor=MEMBER_ACTIVE — reuse key MONTHLY then YEARLY] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: UsersController.RenewSubscription; UserService.RenewSubscriptionAsync; BillingServiceClient. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 13. ID-RENEW-0013 — Gia hạn gói thành viên (`/api/users/subscription/renew`) (payment-decline) [Actor=MEMBER_ACTIVE] — Billing throws 400 decline [ID-RENEW-0013]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 13 |
| 2 | **ID/Mã kiểm thử** | ID-RENEW-0013 |
| 3 | **Tên kiểm thử** | Gia hạn gói thành viên (`/api/users/subscription/renew`) (payment-decline) [Actor=MEMBER_ACTIVE] — Billing throws 400 decline [ID-RENEW-0013] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Subscription renewal' khi 'payment-decline' bằng dữ liệu 'Billing throws 400 decline'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Actor=MEMBER_ACTIVE; subscription state assigned by scenario; billing mode assigned by scenario |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Cấu hình Billing stub thành công/từ chối/lỗi đúng case; ghi số lần gọi và dữ liệu được forward. 3) Thực hiện chính xác: POST /api/users/subscription/renew; Member bearer; plan and Idempotency-Key from TestData; use test-only payment fields from 01a. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: payment-decline: Actor=MEMBER_ACTIVE — Billing throws 400 decline]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture values: Actor=MEMBER_ACTIVE; subscription state assigned by scenario; billing mode assigned by scenario; case input: Billing throws 400 decline; request/action: POST /api/users/subscription/renew; Member bearer; plan and Idempotency-Key from TestData; use test-only payment fields from 01a |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 400. Đối chiếu subscription, payment, idempotency và quyền sau gia hạn; lỗi Billing không được cấp quyền hoặc tạo session sai. Xác nhận đúng số Billing calls, payment outcome, subscription/outbox/token và cookie; không log hoặc trả credential/card data. Expected theo source/acceptance: 400; user subscription unchanged [Đối chiếu cho biến thể: payment-decline: Actor=MEMBER_ACTIVE — Billing throws 400 decline] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: UsersController.RenewSubscription; UserService.RenewSubscriptionAsync; BillingServiceClient. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 14. ID-RENEW-0014 — Gia hạn gói thành viên (`/api/users/subscription/renew`) (payment-timeout) [Actor=MEMBER_ACTIVE] — Billing timeout [ID-RENEW-0014]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 14 |
| 2 | **ID/Mã kiểm thử** | ID-RENEW-0014 |
| 3 | **Tên kiểm thử** | Gia hạn gói thành viên (`/api/users/subscription/renew`) (payment-timeout) [Actor=MEMBER_ACTIVE] — Billing timeout [ID-RENEW-0014] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Subscription renewal' khi 'payment-timeout' bằng dữ liệu 'Billing timeout'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Actor=MEMBER_ACTIVE; subscription state assigned by scenario; billing mode assigned by scenario |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Cấu hình Billing stub thành công/từ chối/lỗi đúng case; ghi số lần gọi và dữ liệu được forward. 3) Thực hiện chính xác: POST /api/users/subscription/renew; Member bearer; plan and Idempotency-Key from TestData; use test-only payment fields from 01a. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: payment-timeout: Actor=MEMBER_ACTIVE — Billing timeout]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture values: Actor=MEMBER_ACTIVE; subscription state assigned by scenario; billing mode assigned by scenario; case input: Billing timeout; request/action: POST /api/users/subscription/renew; Member bearer; plan and Idempotency-Key from TestData; use test-only payment fields from 01a |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 400. Đối chiếu subscription, payment, idempotency và quyền sau gia hạn; lỗi Billing không được cấp quyền hoặc tạo session sai. Xác nhận đúng số Billing calls, payment outcome, subscription/outbox/token và cookie; không log hoặc trả credential/card data. Expected theo source/acceptance: 400 pending/error; no active update [Đối chiếu cho biến thể: payment-timeout: Actor=MEMBER_ACTIVE — Billing timeout] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: UsersController.RenewSubscription; UserService.RenewSubscriptionAsync; BillingServiceClient. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 15. ID-RENEW-0015 — Gia hạn gói thành viên (`/api/users/subscription/renew`) (amount-overpost) [Actor=MEMBER_ACTIVE] — extra amount=0.01 [ID-RENEW-0015]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 15 |
| 2 | **ID/Mã kiểm thử** | ID-RENEW-0015 |
| 3 | **Tên kiểm thử** | Gia hạn gói thành viên (`/api/users/subscription/renew`) (amount-overpost) [Actor=MEMBER_ACTIVE] — extra amount=0.01 [ID-RENEW-0015] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Subscription renewal' khi 'amount-overpost' bằng dữ liệu 'extra amount=0.01'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Actor=MEMBER_ACTIVE; subscription state assigned by scenario; billing mode assigned by scenario |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Cấu hình Billing stub thành công/từ chối/lỗi đúng case; ghi số lần gọi và dữ liệu được forward. 3) Thực hiện chính xác: POST /api/users/subscription/renew; Member bearer; plan and Idempotency-Key from TestData; use test-only payment fields from 01a. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: amount-overpost: Actor=MEMBER_ACTIVE — extra amount=0.01]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture values: Actor=MEMBER_ACTIVE; subscription state assigned by scenario; billing mode assigned by scenario; case input: extra amount=0.01; request/action: POST /api/users/subscription/renew; Member bearer; plan and Idempotency-Key from TestData; use test-only payment fields from 01a |
| 8 | **Kết quả mong đợi** | Xác nhận phản hồi HTTP và trạng thái giao dịch khớp chính xác hợp đồng nguồn. Đối chiếu subscription, payment, idempotency và quyền sau gia hạn; lỗi Billing không được cấp quyền hoặc tạo session sai. Xác nhận đúng số Billing calls, payment outcome, subscription/outbox/token và cookie; không log hoặc trả credential/card data. Expected theo source/acceptance: server calculates plan amount [Đối chiếu cho biến thể: amount-overpost: Actor=MEMBER_ACTIVE — extra amount=0.01] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: UsersController.RenewSubscription; UserService.RenewSubscriptionAsync; BillingServiceClient. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 16. ID-RENEW-0016 — Gia hạn gói thành viên (`/api/users/subscription/renew`) (active-end-future) [Actor=MEMBER_ACTIVE] — old end +10 days [ID-RENEW-0016]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 16 |
| 2 | **ID/Mã kiểm thử** | ID-RENEW-0016 |
| 3 | **Tên kiểm thử** | Gia hạn gói thành viên (`/api/users/subscription/renew`) (active-end-future) [Actor=MEMBER_ACTIVE] — old end +10 days [ID-RENEW-0016] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Subscription renewal' khi 'active-end-future' bằng dữ liệu 'old end +10 days'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Actor=MEMBER_ACTIVE; subscription state assigned by scenario; billing mode assigned by scenario |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Cấu hình Billing stub thành công/từ chối/lỗi đúng case; ghi số lần gọi và dữ liệu được forward. 3) Thực hiện chính xác: POST /api/users/subscription/renew; Member bearer; plan and Idempotency-Key from TestData; use test-only payment fields from 01a. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: active-end-future: Actor=MEMBER_ACTIVE — old end +10 days]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture values: Actor=MEMBER_ACTIVE; subscription state assigned by scenario; billing mode assigned by scenario; case input: old end +10 days; request/action: POST /api/users/subscription/renew; Member bearer; plan and Idempotency-Key from TestData; use test-only payment fields from 01a |
| 8 | **Kết quả mong đợi** | Xác nhận phản hồi HTTP và trạng thái giao dịch khớp chính xác hợp đồng nguồn. Đối chiếu subscription, payment, idempotency và quyền sau gia hạn; lỗi Billing không được cấp quyền hoặc tạo session sai. Xác nhận đúng số Billing calls, payment outcome, subscription/outbox/token và cookie; không log hoặc trả credential/card data. Expected theo source/acceptance: extension starts at old end in Billing [Đối chiếu cho biến thể: active-end-future: Actor=MEMBER_ACTIVE — old end +10 days] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: UsersController.RenewSubscription; UserService.RenewSubscriptionAsync; BillingServiceClient. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 17. ID-RENEW-0017 — Gia hạn gói thành viên (`/api/users/subscription/renew`) (expired-end-past) [Actor=MEMBER_ACTIVE] — end yesterday [ID-RENEW-0017]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 17 |
| 2 | **ID/Mã kiểm thử** | ID-RENEW-0017 |
| 3 | **Tên kiểm thử** | Gia hạn gói thành viên (`/api/users/subscription/renew`) (expired-end-past) [Actor=MEMBER_ACTIVE] — end yesterday [ID-RENEW-0017] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Subscription renewal' khi 'expired-end-past' bằng dữ liệu 'end yesterday'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Actor=MEMBER_ACTIVE; subscription state assigned by scenario; billing mode assigned by scenario |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Cấu hình Billing stub thành công/từ chối/lỗi đúng case; ghi số lần gọi và dữ liệu được forward. 3) Thực hiện chính xác: POST /api/users/subscription/renew; Member bearer; plan and Idempotency-Key from TestData; use test-only payment fields from 01a. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: expired-end-past: Actor=MEMBER_ACTIVE — end yesterday]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture values: Actor=MEMBER_ACTIVE; subscription state assigned by scenario; billing mode assigned by scenario; case input: end yesterday; request/action: POST /api/users/subscription/renew; Member bearer; plan and Idempotency-Key from TestData; use test-only payment fields from 01a |
| 8 | **Kết quả mong đợi** | Xác nhận phản hồi HTTP và trạng thái giao dịch khớp chính xác hợp đồng nguồn. Đối chiếu subscription, payment, idempotency và quyền sau gia hạn; lỗi Billing không được cấp quyền hoặc tạo session sai. Xác nhận đúng số Billing calls, payment outcome, subscription/outbox/token và cookie; không log hoặc trả credential/card data. Expected theo source/acceptance: new period starts now [Đối chiếu cho biến thể: expired-end-past: Actor=MEMBER_ACTIVE — end yesterday] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: UsersController.RenewSubscription; UserService.RenewSubscriptionAsync; BillingServiceClient. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 18. ID-RENEW-0018 — Gia hạn gói thành viên (`/api/users/subscription/renew`) (no-existing-plan) [Actor=MEMBER_ACTIVE] — subscription dates null [ID-RENEW-0018]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 18 |
| 2 | **ID/Mã kiểm thử** | ID-RENEW-0018 |
| 3 | **Tên kiểm thử** | Gia hạn gói thành viên (`/api/users/subscription/renew`) (no-existing-plan) [Actor=MEMBER_ACTIVE] — subscription dates null [ID-RENEW-0018] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Subscription renewal' khi 'no-existing-plan' bằng dữ liệu 'subscription dates null'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Actor=MEMBER_ACTIVE; subscription state assigned by scenario; billing mode assigned by scenario |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Cấu hình Billing stub thành công/từ chối/lỗi đúng case; ghi số lần gọi và dữ liệu được forward. 3) Thực hiện chính xác: POST /api/users/subscription/renew; Member bearer; plan and Idempotency-Key from TestData; use test-only payment fields from 01a. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: no-existing-plan: Actor=MEMBER_ACTIVE — subscription dates null]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture values: Actor=MEMBER_ACTIVE; subscription state assigned by scenario; billing mode assigned by scenario; case input: subscription dates null; request/action: POST /api/users/subscription/renew; Member bearer; plan and Idempotency-Key from TestData; use test-only payment fields from 01a |
| 8 | **Kết quả mong đợi** | Xác nhận phản hồi HTTP và trạng thái giao dịch khớp chính xác hợp đồng nguồn. Đối chiếu subscription, payment, idempotency và quyền sau gia hạn; lỗi Billing không được cấp quyền hoặc tạo session sai. Xác nhận đúng số Billing calls, payment outcome, subscription/outbox/token và cookie; không log hoặc trả credential/card data. Expected theo source/acceptance: new period starts now [Đối chiếu cho biến thể: no-existing-plan: Actor=MEMBER_ACTIVE — subscription dates null] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: UsersController.RenewSubscription; UserService.RenewSubscriptionAsync; BillingServiceClient. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 19. ID-RENEW-0019 — Gia hạn gói thành viên (`/api/users/subscription/renew`) (legacy-monthly) [Actor=MEMBER_ACTIVE] — Billing disabled; MONTHLY; valid 12-digit card [ID-RENEW-0019]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 19 |
| 2 | **ID/Mã kiểm thử** | ID-RENEW-0019 |
| 3 | **Tên kiểm thử** | Gia hạn gói thành viên (`/api/users/subscription/renew`) (legacy-monthly) [Actor=MEMBER_ACTIVE] — Billing disabled; MONTHLY; valid 12-digit card [ID-RENEW-0019] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Subscription renewal' khi 'legacy-monthly' bằng dữ liệu 'Billing disabled; MONTHLY; valid 12-digit card'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Actor=MEMBER_ACTIVE; subscription state assigned by scenario; billing mode assigned by scenario |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Cấu hình Billing stub thành công/từ chối/lỗi đúng case; ghi số lần gọi và dữ liệu được forward. 3) Thực hiện chính xác: POST /api/users/subscription/renew; Member bearer; plan and Idempotency-Key from TestData; use test-only payment fields from 01a. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: legacy-monthly: Actor=MEMBER_ACTIVE — Billing disabled; MONTHLY; valid 12-digit card]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture values: Actor=MEMBER_ACTIVE; subscription state assigned by scenario; billing mode assigned by scenario; case input: Billing disabled; MONTHLY; valid 12-digit card; request/action: POST /api/users/subscription/renew; Member bearer; plan and Idempotency-Key from TestData; use test-only payment fields from 01a |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 200. Đối chiếu subscription, payment, idempotency và quyền sau gia hạn; lỗi Billing không được cấp quyền hoặc tạo session sai. Xác nhận đúng số Billing calls, payment outcome, subscription/outbox/token và cookie; không log hoặc trả credential/card data. Expected theo source/acceptance: 200; legacy period +30 days [Đối chiếu cho biến thể: legacy-monthly: Actor=MEMBER_ACTIVE — Billing disabled; MONTHLY; valid 12-digit card] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: UsersController.RenewSubscription; UserService.RenewSubscriptionAsync; BillingServiceClient. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 20. ID-RENEW-0020 — Gia hạn gói thành viên (`/api/users/subscription/renew`) (legacy-yearly) [Actor=MEMBER_ACTIVE] — Billing disabled; YEARLY [ID-RENEW-0020]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 20 |
| 2 | **ID/Mã kiểm thử** | ID-RENEW-0020 |
| 3 | **Tên kiểm thử** | Gia hạn gói thành viên (`/api/users/subscription/renew`) (legacy-yearly) [Actor=MEMBER_ACTIVE] — Billing disabled; YEARLY [ID-RENEW-0020] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Subscription renewal' khi 'legacy-yearly' bằng dữ liệu 'Billing disabled; YEARLY'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Actor=MEMBER_ACTIVE; subscription state assigned by scenario; billing mode assigned by scenario |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Cấu hình Billing stub thành công/từ chối/lỗi đúng case; ghi số lần gọi và dữ liệu được forward. 3) Thực hiện chính xác: POST /api/users/subscription/renew; Member bearer; plan and Idempotency-Key from TestData; use test-only payment fields from 01a. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: legacy-yearly: Actor=MEMBER_ACTIVE — Billing disabled; YEARLY]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture values: Actor=MEMBER_ACTIVE; subscription state assigned by scenario; billing mode assigned by scenario; case input: Billing disabled; YEARLY; request/action: POST /api/users/subscription/renew; Member bearer; plan and Idempotency-Key from TestData; use test-only payment fields from 01a |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 200. Đối chiếu subscription, payment, idempotency và quyền sau gia hạn; lỗi Billing không được cấp quyền hoặc tạo session sai. Xác nhận đúng số Billing calls, payment outcome, subscription/outbox/token và cookie; không log hoặc trả credential/card data. Expected theo source/acceptance: 200; legacy period +1 calendar year [Đối chiếu cho biến thể: legacy-yearly: Actor=MEMBER_ACTIVE — Billing disabled; YEARLY] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: UsersController.RenewSubscription; UserService.RenewSubscriptionAsync; BillingServiceClient. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 21. ID-RENEW-0021 — Gia hạn gói thành viên (`/api/users/subscription/renew`) (legacy-invalid-card-length) [Actor=MEMBER_ACTIVE] — Billing disabled; 11-digit card [ID-RENEW-0021]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 21 |
| 2 | **ID/Mã kiểm thử** | ID-RENEW-0021 |
| 3 | **Tên kiểm thử** | Gia hạn gói thành viên (`/api/users/subscription/renew`) (legacy-invalid-card-length) [Actor=MEMBER_ACTIVE] — Billing disabled; 11-digit card [ID-RENEW-0021] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Subscription renewal' khi 'legacy-invalid-card-length' bằng dữ liệu 'Billing disabled; 11-digit card'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Actor=MEMBER_ACTIVE; subscription state assigned by scenario; billing mode assigned by scenario |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Cấu hình Billing stub thành công/từ chối/lỗi đúng case; ghi số lần gọi và dữ liệu được forward. 3) Thực hiện chính xác: POST /api/users/subscription/renew; Member bearer; plan and Idempotency-Key from TestData; use test-only payment fields from 01a. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: legacy-invalid-card-length: Actor=MEMBER_ACTIVE — Billing disabled; 11-digit card]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture values: Actor=MEMBER_ACTIVE; subscription state assigned by scenario; billing mode assigned by scenario; case input: Billing disabled; 11-digit card; request/action: POST /api/users/subscription/renew; Member bearer; plan and Idempotency-Key from TestData; use test-only payment fields from 01a |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 400. Đối chiếu subscription, payment, idempotency và quyền sau gia hạn; lỗi Billing không được cấp quyền hoặc tạo session sai. Xác nhận đúng số Billing calls, payment outcome, subscription/outbox/token và cookie; không log hoặc trả credential/card data. Expected theo source/acceptance: 400; no payment row [Đối chiếu cho biến thể: legacy-invalid-card-length: Actor=MEMBER_ACTIVE — Billing disabled; 11-digit card] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: UsersController.RenewSubscription; UserService.RenewSubscriptionAsync; BillingServiceClient. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 22. ID-RENEW-0022 — Gia hạn gói thành viên (`/api/users/subscription/renew`) (legacy-expired-card) [Actor=MEMBER_ACTIVE] — Billing disabled; expired card date [ID-RENEW-0022]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 22 |
| 2 | **ID/Mã kiểm thử** | ID-RENEW-0022 |
| 3 | **Tên kiểm thử** | Gia hạn gói thành viên (`/api/users/subscription/renew`) (legacy-expired-card) [Actor=MEMBER_ACTIVE] — Billing disabled; expired card date [ID-RENEW-0022] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Subscription renewal' khi 'legacy-expired-card' bằng dữ liệu 'Billing disabled; expired card date'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Actor=MEMBER_ACTIVE; subscription state assigned by scenario; billing mode assigned by scenario |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Cấu hình Billing stub thành công/từ chối/lỗi đúng case; ghi số lần gọi và dữ liệu được forward. 3) Thực hiện chính xác: POST /api/users/subscription/renew; Member bearer; plan and Idempotency-Key from TestData; use test-only payment fields from 01a. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: legacy-expired-card: Actor=MEMBER_ACTIVE — Billing disabled; expired card date]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture values: Actor=MEMBER_ACTIVE; subscription state assigned by scenario; billing mode assigned by scenario; case input: Billing disabled; expired card date; request/action: POST /api/users/subscription/renew; Member bearer; plan and Idempotency-Key from TestData; use test-only payment fields from 01a |
| 8 | **Kết quả mong đợi** | Xác nhận phản hồi HTTP và trạng thái giao dịch khớp chính xác hợp đồng nguồn. Đối chiếu subscription, payment, idempotency và quyền sau gia hạn; lỗi Billing không được cấp quyền hoặc tạo session sai. Xác nhận đúng số Billing calls, payment outcome, subscription/outbox/token và cookie; không log hoặc trả credential/card data. Expected theo source/acceptance: legacy path currently does not validate expiry; record gap [Đối chiếu cho biến thể: legacy-expired-card: Actor=MEMBER_ACTIVE — Billing disabled; expired card date] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: UsersController.RenewSubscription; UserService.RenewSubscriptionAsync; BillingServiceClient. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 23. ID-RENEW-0023 — Gia hạn gói thành viên (`/api/users/subscription/renew`) (new-plan-does-not-match-user) [Actor=MEMBER_ACTIVE] — M0 monthly becomes annual [ID-RENEW-0023]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 23 |
| 2 | **ID/Mã kiểm thử** | ID-RENEW-0023 |
| 3 | **Tên kiểm thử** | Gia hạn gói thành viên (`/api/users/subscription/renew`) (new-plan-does-not-match-user) [Actor=MEMBER_ACTIVE] — M0 monthly becomes annual [ID-RENEW-0023] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Subscription renewal' khi 'new-plan-does-not-match-user' bằng dữ liệu 'M0 monthly becomes annual'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Actor=MEMBER_ACTIVE; subscription state assigned by scenario; billing mode assigned by scenario |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Cấu hình Billing stub thành công/từ chối/lỗi đúng case; ghi số lần gọi và dữ liệu được forward. 3) Thực hiện chính xác: POST /api/users/subscription/renew; Member bearer; plan and Idempotency-Key from TestData; use test-only payment fields from 01a. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: new-plan-does-not-match-user: Actor=MEMBER_ACTIVE — M0 monthly becomes annual]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture values: Actor=MEMBER_ACTIVE; subscription state assigned by scenario; billing mode assigned by scenario; case input: M0 monthly becomes annual; request/action: POST /api/users/subscription/renew; Member bearer; plan and Idempotency-Key from TestData; use test-only payment fields from 01a |
| 8 | **Kết quả mong đợi** | Xác nhận phản hồi HTTP và trạng thái giao dịch khớp chính xác hợp đồng nguồn. Đối chiếu subscription, payment, idempotency và quyền sau gia hạn; lỗi Billing không được cấp quyền hoặc tạo session sai. Xác nhận đúng số Billing calls, payment outcome, subscription/outbox/token và cookie; không log hoặc trả credential/card data. Expected theo source/acceptance: server uses request plan; old end policy verified [Đối chiếu cho biến thể: new-plan-does-not-match-user: Actor=MEMBER_ACTIVE — M0 monthly becomes annual] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: UsersController.RenewSubscription; UserService.RenewSubscriptionAsync; BillingServiceClient. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 24. ID-RENEW-0024 — Gia hạn gói thành viên (`/api/users/subscription/renew`) (authenticated-role-policy) [Actor=MEMBER_ACTIVE] — caller role checked for renewal [ID-RENEW-0024]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 24 |
| 2 | **ID/Mã kiểm thử** | ID-RENEW-0024 |
| 3 | **Tên kiểm thử** | Gia hạn gói thành viên (`/api/users/subscription/renew`) (authenticated-role-policy) [Actor=MEMBER_ACTIVE] — caller role checked for renewal [ID-RENEW-0024] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Subscription renewal' khi 'authenticated-role-policy' bằng dữ liệu 'caller role checked for renewal'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Actor=MEMBER_ACTIVE; subscription state assigned by scenario; billing mode assigned by scenario |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Cấu hình Billing stub thành công/từ chối/lỗi đúng case; ghi số lần gọi và dữ liệu được forward. 3) Thực hiện chính xác: POST /api/users/subscription/renew; Member bearer; plan and Idempotency-Key from TestData; use test-only payment fields from 01a. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: authenticated-role-policy: Actor=MEMBER_ACTIVE — caller role checked for renewal]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture values: Actor=MEMBER_ACTIVE; subscription state assigned by scenario; billing mode assigned by scenario; case input: caller role checked for renewal; request/action: POST /api/users/subscription/renew; Member bearer; plan and Idempotency-Key from TestData; use test-only payment fields from 01a |
| 8 | **Kết quả mong đợi** | Xác nhận phản hồi HTTP và trạng thái giao dịch khớp chính xác hợp đồng nguồn. Đối chiếu subscription, payment, idempotency và quyền sau gia hạn; lỗi Billing không được cấp quyền hoặc tạo session sai. Xác nhận đúng số Billing calls, payment outcome, subscription/outbox/token và cookie; không log hoặc trả credential/card data. Expected theo source/acceptance: controller currently authorizes any authenticated role; confirm allowed roles [Đối chiếu cho biến thể: authenticated-role-policy: Actor=MEMBER_ACTIVE — caller role checked for renewal] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: UsersController.RenewSubscription; UserService.RenewSubscriptionAsync; BillingServiceClient. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 25. ID-RENEW-0025 — Gia hạn gói thành viên (`/api/users/subscription/renew`) (monthly-billing-active) [Actor=MEMBER_EXPIRED] — MONTHLY; active member; Billing enabled; key unique [ID-RENEW-0025]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 25 |
| 2 | **ID/Mã kiểm thử** | ID-RENEW-0025 |
| 3 | **Tên kiểm thử** | Gia hạn gói thành viên (`/api/users/subscription/renew`) (monthly-billing-active) [Actor=MEMBER_EXPIRED] — MONTHLY; active member; Billing enabled; key unique [ID-RENEW-0025] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Subscription renewal' khi 'monthly-billing-active' bằng dữ liệu 'MONTHLY; active member; Billing enabled; key unique'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Actor=MEMBER_EXPIRED; subscription state assigned by scenario; billing mode assigned by scenario |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Cấu hình Billing stub thành công/từ chối/lỗi đúng case; ghi số lần gọi và dữ liệu được forward. 3) Thực hiện chính xác: POST /api/users/subscription/renew; Member bearer; plan and Idempotency-Key from TestData; use test-only payment fields from 01a. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: monthly-billing-active: Actor=MEMBER_EXPIRED — MONTHLY; active member; Billing enabled; key unique]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture values: Actor=MEMBER_EXPIRED; subscription state assigned by scenario; billing mode assigned by scenario; case input: MONTHLY; active member; Billing enabled; key unique; request/action: POST /api/users/subscription/renew; Member bearer; plan and Idempotency-Key from TestData; use test-only payment fields from 01a |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 200. Đối chiếu subscription, payment, idempotency và quyền sau gia hạn; lỗi Billing không được cấp quyền hoặc tạo session sai. Xác nhận đúng số Billing calls, payment outcome, subscription/outbox/token và cookie; không log hoặc trả credential/card data. Expected theo source/acceptance: 200; amount/dates from Billing; member updated [Đối chiếu cho biến thể: monthly-billing-active: Actor=MEMBER_EXPIRED — MONTHLY; active member; Billing enabled; key unique] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: UsersController.RenewSubscription; UserService.RenewSubscriptionAsync; BillingServiceClient. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 26. ID-RENEW-0026 — Gia hạn gói thành viên (`/api/users/subscription/renew`) (yearly-billing-active) [Actor=MEMBER_EXPIRED] — YEARLY; active member; Billing enabled; key unique [ID-RENEW-0026]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 26 |
| 2 | **ID/Mã kiểm thử** | ID-RENEW-0026 |
| 3 | **Tên kiểm thử** | Gia hạn gói thành viên (`/api/users/subscription/renew`) (yearly-billing-active) [Actor=MEMBER_EXPIRED] — YEARLY; active member; Billing enabled; key unique [ID-RENEW-0026] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Subscription renewal' khi 'yearly-billing-active' bằng dữ liệu 'YEARLY; active member; Billing enabled; key unique'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Actor=MEMBER_EXPIRED; subscription state assigned by scenario; billing mode assigned by scenario |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Cấu hình Billing stub thành công/từ chối/lỗi đúng case; ghi số lần gọi và dữ liệu được forward. 3) Thực hiện chính xác: POST /api/users/subscription/renew; Member bearer; plan and Idempotency-Key from TestData; use test-only payment fields from 01a. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: yearly-billing-active: Actor=MEMBER_EXPIRED — YEARLY; active member; Billing enabled; key unique]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture values: Actor=MEMBER_EXPIRED; subscription state assigned by scenario; billing mode assigned by scenario; case input: YEARLY; active member; Billing enabled; key unique; request/action: POST /api/users/subscription/renew; Member bearer; plan and Idempotency-Key from TestData; use test-only payment fields from 01a |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 200. Đối chiếu subscription, payment, idempotency và quyền sau gia hạn; lỗi Billing không được cấp quyền hoặc tạo session sai. Xác nhận đúng số Billing calls, payment outcome, subscription/outbox/token và cookie; không log hoặc trả credential/card data. Expected theo source/acceptance: 200; amount 100; dates from Billing [Đối chiếu cho biến thể: yearly-billing-active: Actor=MEMBER_EXPIRED — YEARLY; active member; Billing enabled; key unique] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: UsersController.RenewSubscription; UserService.RenewSubscriptionAsync; BillingServiceClient. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 27. ID-RENEW-0027 — Gia hạn gói thành viên (`/api/users/subscription/renew`) (annual-alias) [Actor=MEMBER_EXPIRED] — ANNUAL; Billing enabled [ID-RENEW-0027]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 27 |
| 2 | **ID/Mã kiểm thử** | ID-RENEW-0027 |
| 3 | **Tên kiểm thử** | Gia hạn gói thành viên (`/api/users/subscription/renew`) (annual-alias) [Actor=MEMBER_EXPIRED] — ANNUAL; Billing enabled [ID-RENEW-0027] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Subscription renewal' khi 'annual-alias' bằng dữ liệu 'ANNUAL; Billing enabled'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Actor=MEMBER_EXPIRED; subscription state assigned by scenario; billing mode assigned by scenario |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Cấu hình Billing stub thành công/từ chối/lỗi đúng case; ghi số lần gọi và dữ liệu được forward. 3) Thực hiện chính xác: POST /api/users/subscription/renew; Member bearer; plan and Idempotency-Key from TestData; use test-only payment fields from 01a. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: annual-alias: Actor=MEMBER_EXPIRED — ANNUAL; Billing enabled]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture values: Actor=MEMBER_EXPIRED; subscription state assigned by scenario; billing mode assigned by scenario; case input: ANNUAL; Billing enabled; request/action: POST /api/users/subscription/renew; Member bearer; plan and Idempotency-Key from TestData; use test-only payment fields from 01a |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 200. Đối chiếu subscription, payment, idempotency và quyền sau gia hạn; lỗi Billing không được cấp quyền hoặc tạo session sai. Xác nhận đúng số Billing calls, payment outcome, subscription/outbox/token và cookie; không log hoặc trả credential/card data. Expected theo source/acceptance: 200; normalized YEARLY [Đối chiếu cho biến thể: annual-alias: Actor=MEMBER_EXPIRED — ANNUAL; Billing enabled] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: UsersController.RenewSubscription; UserService.RenewSubscriptionAsync; BillingServiceClient. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 28. ID-RENEW-0028 — Gia hạn gói thành viên (`/api/users/subscription/renew`) (invalid-plan) [Actor=MEMBER_EXPIRED] — WEEKLY [ID-RENEW-0028]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 28 |
| 2 | **ID/Mã kiểm thử** | ID-RENEW-0028 |
| 3 | **Tên kiểm thử** | Gia hạn gói thành viên (`/api/users/subscription/renew`) (invalid-plan) [Actor=MEMBER_EXPIRED] — WEEKLY [ID-RENEW-0028] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Subscription renewal' khi 'invalid-plan' bằng dữ liệu 'WEEKLY'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Actor=MEMBER_EXPIRED; subscription state assigned by scenario; billing mode assigned by scenario |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Cấu hình Billing stub thành công/từ chối/lỗi đúng case; ghi số lần gọi và dữ liệu được forward. 3) Thực hiện chính xác: POST /api/users/subscription/renew; Member bearer; plan and Idempotency-Key from TestData; use test-only payment fields from 01a. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: invalid-plan: Actor=MEMBER_EXPIRED — WEEKLY]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture values: Actor=MEMBER_EXPIRED; subscription state assigned by scenario; billing mode assigned by scenario; case input: WEEKLY; request/action: POST /api/users/subscription/renew; Member bearer; plan and Idempotency-Key from TestData; use test-only payment fields from 01a |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 400. Đối chiếu subscription, payment, idempotency và quyền sau gia hạn; lỗi Billing không được cấp quyền hoặc tạo session sai. Xác nhận đúng số Billing calls, payment outcome, subscription/outbox/token và cookie; không log hoặc trả credential/card data. Expected theo source/acceptance: 400/no Billing transaction [Đối chiếu cho biến thể: invalid-plan: Actor=MEMBER_EXPIRED — WEEKLY] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: UsersController.RenewSubscription; UserService.RenewSubscriptionAsync; BillingServiceClient. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 29. ID-RENEW-0029 — Gia hạn gói thành viên (`/api/users/subscription/renew`) (missing-plan) [Actor=MEMBER_EXPIRED] — omit PlanType [ID-RENEW-0029]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 29 |
| 2 | **ID/Mã kiểm thử** | ID-RENEW-0029 |
| 3 | **Tên kiểm thử** | Gia hạn gói thành viên (`/api/users/subscription/renew`) (missing-plan) [Actor=MEMBER_EXPIRED] — omit PlanType [ID-RENEW-0029] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Subscription renewal' khi 'missing-plan' bằng dữ liệu 'omit PlanType'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Actor=MEMBER_EXPIRED; subscription state assigned by scenario; billing mode assigned by scenario |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Cấu hình Billing stub thành công/từ chối/lỗi đúng case; ghi số lần gọi và dữ liệu được forward. 3) Thực hiện chính xác: POST /api/users/subscription/renew; Member bearer; plan and Idempotency-Key from TestData; use test-only payment fields from 01a. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: missing-plan: Actor=MEMBER_EXPIRED — omit PlanType]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture values: Actor=MEMBER_EXPIRED; subscription state assigned by scenario; billing mode assigned by scenario; case input: omit PlanType; request/action: POST /api/users/subscription/renew; Member bearer; plan and Idempotency-Key from TestData; use test-only payment fields from 01a |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 400. Đối chiếu subscription, payment, idempotency và quyền sau gia hạn; lỗi Billing không được cấp quyền hoặc tạo session sai. Xác nhận đúng số Billing calls, payment outcome, subscription/outbox/token và cookie; không log hoặc trả credential/card data. Expected theo source/acceptance: 400 model validation [Đối chiếu cho biến thể: missing-plan: Actor=MEMBER_EXPIRED — omit PlanType] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: UsersController.RenewSubscription; UserService.RenewSubscriptionAsync; BillingServiceClient. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 30. ID-RENEW-0030 — Gia hạn gói thành viên (`/api/users/subscription/renew`) (missing-cardholder) [Actor=MEMBER_EXPIRED] — omit CardHolderName [ID-RENEW-0030]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 30 |
| 2 | **ID/Mã kiểm thử** | ID-RENEW-0030 |
| 3 | **Tên kiểm thử** | Gia hạn gói thành viên (`/api/users/subscription/renew`) (missing-cardholder) [Actor=MEMBER_EXPIRED] — omit CardHolderName [ID-RENEW-0030] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Subscription renewal' khi 'missing-cardholder' bằng dữ liệu 'omit CardHolderName'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Actor=MEMBER_EXPIRED; subscription state assigned by scenario; billing mode assigned by scenario |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Cấu hình Billing stub thành công/từ chối/lỗi đúng case; ghi số lần gọi và dữ liệu được forward. 3) Thực hiện chính xác: POST /api/users/subscription/renew; Member bearer; plan and Idempotency-Key from TestData; use test-only payment fields from 01a. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: missing-cardholder: Actor=MEMBER_EXPIRED — omit CardHolderName]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture values: Actor=MEMBER_EXPIRED; subscription state assigned by scenario; billing mode assigned by scenario; case input: omit CardHolderName; request/action: POST /api/users/subscription/renew; Member bearer; plan and Idempotency-Key from TestData; use test-only payment fields from 01a |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 400. Đối chiếu subscription, payment, idempotency và quyền sau gia hạn; lỗi Billing không được cấp quyền hoặc tạo session sai. Xác nhận đúng số Billing calls, payment outcome, subscription/outbox/token và cookie; không log hoặc trả credential/card data. Expected theo source/acceptance: 400 model validation [Đối chiếu cho biến thể: missing-cardholder: Actor=MEMBER_EXPIRED — omit CardHolderName] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: UsersController.RenewSubscription; UserService.RenewSubscriptionAsync; BillingServiceClient. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 31. ID-RENEW-0031 — Gia hạn gói thành viên (`/api/users/subscription/renew`) (missing-card) [Actor=MEMBER_EXPIRED] — omit CardNumber [ID-RENEW-0031]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 31 |
| 2 | **ID/Mã kiểm thử** | ID-RENEW-0031 |
| 3 | **Tên kiểm thử** | Gia hạn gói thành viên (`/api/users/subscription/renew`) (missing-card) [Actor=MEMBER_EXPIRED] — omit CardNumber [ID-RENEW-0031] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Subscription renewal' khi 'missing-card' bằng dữ liệu 'omit CardNumber'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Actor=MEMBER_EXPIRED; subscription state assigned by scenario; billing mode assigned by scenario |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Cấu hình Billing stub thành công/từ chối/lỗi đúng case; ghi số lần gọi và dữ liệu được forward. 3) Thực hiện chính xác: POST /api/users/subscription/renew; Member bearer; plan and Idempotency-Key from TestData; use test-only payment fields from 01a. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: missing-card: Actor=MEMBER_EXPIRED — omit CardNumber]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture values: Actor=MEMBER_EXPIRED; subscription state assigned by scenario; billing mode assigned by scenario; case input: omit CardNumber; request/action: POST /api/users/subscription/renew; Member bearer; plan and Idempotency-Key from TestData; use test-only payment fields from 01a |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 400. Đối chiếu subscription, payment, idempotency và quyền sau gia hạn; lỗi Billing không được cấp quyền hoặc tạo session sai. Xác nhận đúng số Billing calls, payment outcome, subscription/outbox/token và cookie; không log hoặc trả credential/card data. Expected theo source/acceptance: 400 model validation [Đối chiếu cho biến thể: missing-card: Actor=MEMBER_EXPIRED — omit CardNumber] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: UsersController.RenewSubscription; UserService.RenewSubscriptionAsync; BillingServiceClient. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 32. ID-RENEW-0032 — Gia hạn gói thành viên (`/api/users/subscription/renew`) (missing-expiry) [Actor=MEMBER_EXPIRED] — omit ExpiryDate [ID-RENEW-0032]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 32 |
| 2 | **ID/Mã kiểm thử** | ID-RENEW-0032 |
| 3 | **Tên kiểm thử** | Gia hạn gói thành viên (`/api/users/subscription/renew`) (missing-expiry) [Actor=MEMBER_EXPIRED] — omit ExpiryDate [ID-RENEW-0032] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Subscription renewal' khi 'missing-expiry' bằng dữ liệu 'omit ExpiryDate'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Actor=MEMBER_EXPIRED; subscription state assigned by scenario; billing mode assigned by scenario |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Cấu hình Billing stub thành công/từ chối/lỗi đúng case; ghi số lần gọi và dữ liệu được forward. 3) Thực hiện chính xác: POST /api/users/subscription/renew; Member bearer; plan and Idempotency-Key from TestData; use test-only payment fields from 01a. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: missing-expiry: Actor=MEMBER_EXPIRED — omit ExpiryDate]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture values: Actor=MEMBER_EXPIRED; subscription state assigned by scenario; billing mode assigned by scenario; case input: omit ExpiryDate; request/action: POST /api/users/subscription/renew; Member bearer; plan and Idempotency-Key from TestData; use test-only payment fields from 01a |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 400. Đối chiếu subscription, payment, idempotency và quyền sau gia hạn; lỗi Billing không được cấp quyền hoặc tạo session sai. Xác nhận đúng số Billing calls, payment outcome, subscription/outbox/token và cookie; không log hoặc trả credential/card data. Expected theo source/acceptance: 400 model validation [Đối chiếu cho biến thể: missing-expiry: Actor=MEMBER_EXPIRED — omit ExpiryDate] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: UsersController.RenewSubscription; UserService.RenewSubscriptionAsync; BillingServiceClient. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 33. ID-RENEW-0033 — Gia hạn gói thành viên (`/api/users/subscription/renew`) (missing-cvv) [Actor=MEMBER_EXPIRED] — omit Cvv [ID-RENEW-0033]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 33 |
| 2 | **ID/Mã kiểm thử** | ID-RENEW-0033 |
| 3 | **Tên kiểm thử** | Gia hạn gói thành viên (`/api/users/subscription/renew`) (missing-cvv) [Actor=MEMBER_EXPIRED] — omit Cvv [ID-RENEW-0033] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Subscription renewal' khi 'missing-cvv' bằng dữ liệu 'omit Cvv'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Actor=MEMBER_EXPIRED; subscription state assigned by scenario; billing mode assigned by scenario |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Cấu hình Billing stub thành công/từ chối/lỗi đúng case; ghi số lần gọi và dữ liệu được forward. 3) Thực hiện chính xác: POST /api/users/subscription/renew; Member bearer; plan and Idempotency-Key from TestData; use test-only payment fields from 01a. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: missing-cvv: Actor=MEMBER_EXPIRED — omit Cvv]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture values: Actor=MEMBER_EXPIRED; subscription state assigned by scenario; billing mode assigned by scenario; case input: omit Cvv; request/action: POST /api/users/subscription/renew; Member bearer; plan and Idempotency-Key from TestData; use test-only payment fields from 01a |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 400. Đối chiếu subscription, payment, idempotency và quyền sau gia hạn; lỗi Billing không được cấp quyền hoặc tạo session sai. Xác nhận đúng số Billing calls, payment outcome, subscription/outbox/token và cookie; không log hoặc trả credential/card data. Expected theo source/acceptance: 400 model validation [Đối chiếu cho biến thể: missing-cvv: Actor=MEMBER_EXPIRED — omit Cvv] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: UsersController.RenewSubscription; UserService.RenewSubscriptionAsync; BillingServiceClient. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 34. ID-RENEW-0034 — Gia hạn gói thành viên (`/api/users/subscription/renew`) (header-absent) [Actor=MEMBER_EXPIRED] — no Idempotency-Key [ID-RENEW-0034]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 34 |
| 2 | **ID/Mã kiểm thử** | ID-RENEW-0034 |
| 3 | **Tên kiểm thử** | Gia hạn gói thành viên (`/api/users/subscription/renew`) (header-absent) [Actor=MEMBER_EXPIRED] — no Idempotency-Key [ID-RENEW-0034] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Subscription renewal' khi 'header-absent' bằng dữ liệu 'no Idempotency-Key'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Actor=MEMBER_EXPIRED; subscription state assigned by scenario; billing mode assigned by scenario |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Cấu hình Billing stub thành công/từ chối/lỗi đúng case; ghi số lần gọi và dữ liệu được forward. 3) Thực hiện chính xác: POST /api/users/subscription/renew; Member bearer; plan and Idempotency-Key from TestData; use test-only payment fields from 01a. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: header-absent: Actor=MEMBER_EXPIRED — no Idempotency-Key]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture values: Actor=MEMBER_EXPIRED; subscription state assigned by scenario; billing mode assigned by scenario; case input: no Idempotency-Key; request/action: POST /api/users/subscription/renew; Member bearer; plan and Idempotency-Key from TestData; use test-only payment fields from 01a |
| 8 | **Kết quả mong đợi** | Xác nhận phản hồi HTTP và trạng thái giao dịch khớp chính xác hợp đồng nguồn. Đối chiếu subscription, payment, idempotency và quyền sau gia hạn; lỗi Billing không được cấp quyền hoặc tạo session sai. Xác nhận đúng số Billing calls, payment outcome, subscription/outbox/token và cookie; không log hoặc trả credential/card data. Expected theo source/acceptance: source generates GUID; confirm contract says required [Đối chiếu cho biến thể: header-absent: Actor=MEMBER_EXPIRED — no Idempotency-Key] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: UsersController.RenewSubscription; UserService.RenewSubscriptionAsync; BillingServiceClient. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 35. ID-RENEW-0035 — Gia hạn gói thành viên (`/api/users/subscription/renew`) (same-key-replay) [Actor=MEMBER_EXPIRED] — same body and key twice [ID-RENEW-0035]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 35 |
| 2 | **ID/Mã kiểm thử** | ID-RENEW-0035 |
| 3 | **Tên kiểm thử** | Gia hạn gói thành viên (`/api/users/subscription/renew`) (same-key-replay) [Actor=MEMBER_EXPIRED] — same body and key twice [ID-RENEW-0035] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Subscription renewal' khi 'same-key-replay' bằng dữ liệu 'same body and key twice'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Actor=MEMBER_EXPIRED; subscription state assigned by scenario; billing mode assigned by scenario |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Cấu hình Billing stub thành công/từ chối/lỗi đúng case; ghi số lần gọi và dữ liệu được forward. 3) Thực hiện chính xác: POST /api/users/subscription/renew; Member bearer; plan and Idempotency-Key from TestData; use test-only payment fields from 01a. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: same-key-replay: Actor=MEMBER_EXPIRED — same body and key twice]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture values: Actor=MEMBER_EXPIRED; subscription state assigned by scenario; billing mode assigned by scenario; case input: same body and key twice; request/action: POST /api/users/subscription/renew; Member bearer; plan and Idempotency-Key from TestData; use test-only payment fields from 01a |
| 8 | **Kết quả mong đợi** | Xác nhận phản hồi HTTP và trạng thái giao dịch khớp chính xác hợp đồng nguồn. Đối chiếu subscription, payment, idempotency và quyền sau gia hạn; lỗi Billing không được cấp quyền hoặc tạo session sai. Xác nhận đúng số Billing calls, payment outcome, subscription/outbox/token và cookie; không log hoặc trả credential/card data. Expected theo source/acceptance: one logical checkout if downstream idempotency works [Đối chiếu cho biến thể: same-key-replay: Actor=MEMBER_EXPIRED — same body and key twice] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: UsersController.RenewSubscription; UserService.RenewSubscriptionAsync; BillingServiceClient. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 36. ID-RENEW-0036 — Gia hạn gói thành viên (`/api/users/subscription/renew`) (same-key-different-plan) [Actor=MEMBER_EXPIRED] — reuse key MONTHLY then YEARLY [ID-RENEW-0036]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 36 |
| 2 | **ID/Mã kiểm thử** | ID-RENEW-0036 |
| 3 | **Tên kiểm thử** | Gia hạn gói thành viên (`/api/users/subscription/renew`) (same-key-different-plan) [Actor=MEMBER_EXPIRED] — reuse key MONTHLY then YEARLY [ID-RENEW-0036] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Subscription renewal' khi 'same-key-different-plan' bằng dữ liệu 'reuse key MONTHLY then YEARLY'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Actor=MEMBER_EXPIRED; subscription state assigned by scenario; billing mode assigned by scenario |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Cấu hình Billing stub thành công/từ chối/lỗi đúng case; ghi số lần gọi và dữ liệu được forward. 3) Thực hiện chính xác: POST /api/users/subscription/renew; Member bearer; plan and Idempotency-Key from TestData; use test-only payment fields from 01a. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: same-key-different-plan: Actor=MEMBER_EXPIRED — reuse key MONTHLY then YEARLY]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture values: Actor=MEMBER_EXPIRED; subscription state assigned by scenario; billing mode assigned by scenario; case input: reuse key MONTHLY then YEARLY; request/action: POST /api/users/subscription/renew; Member bearer; plan and Idempotency-Key from TestData; use test-only payment fields from 01a |
| 8 | **Kết quả mong đợi** | Xác nhận phản hồi HTTP và trạng thái giao dịch khớp chính xác hợp đồng nguồn. Đối chiếu subscription, payment, idempotency và quyền sau gia hạn; lỗi Billing không được cấp quyền hoặc tạo session sai. Xác nhận đúng số Billing calls, payment outcome, subscription/outbox/token và cookie; không log hoặc trả credential/card data. Expected theo source/acceptance: Billing returns original subscription; no second charge; fingerprint gap [Đối chiếu cho biến thể: same-key-different-plan: Actor=MEMBER_EXPIRED — reuse key MONTHLY then YEARLY] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: UsersController.RenewSubscription; UserService.RenewSubscriptionAsync; BillingServiceClient. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 37. ID-RENEW-0037 — Gia hạn gói thành viên (`/api/users/subscription/renew`) (payment-decline) [Actor=MEMBER_EXPIRED] — Billing throws 400 decline [ID-RENEW-0037]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 37 |
| 2 | **ID/Mã kiểm thử** | ID-RENEW-0037 |
| 3 | **Tên kiểm thử** | Gia hạn gói thành viên (`/api/users/subscription/renew`) (payment-decline) [Actor=MEMBER_EXPIRED] — Billing throws 400 decline [ID-RENEW-0037] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Subscription renewal' khi 'payment-decline' bằng dữ liệu 'Billing throws 400 decline'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Actor=MEMBER_EXPIRED; subscription state assigned by scenario; billing mode assigned by scenario |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Cấu hình Billing stub thành công/từ chối/lỗi đúng case; ghi số lần gọi và dữ liệu được forward. 3) Thực hiện chính xác: POST /api/users/subscription/renew; Member bearer; plan and Idempotency-Key from TestData; use test-only payment fields from 01a. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: payment-decline: Actor=MEMBER_EXPIRED — Billing throws 400 decline]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture values: Actor=MEMBER_EXPIRED; subscription state assigned by scenario; billing mode assigned by scenario; case input: Billing throws 400 decline; request/action: POST /api/users/subscription/renew; Member bearer; plan and Idempotency-Key from TestData; use test-only payment fields from 01a |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 400. Đối chiếu subscription, payment, idempotency và quyền sau gia hạn; lỗi Billing không được cấp quyền hoặc tạo session sai. Xác nhận đúng số Billing calls, payment outcome, subscription/outbox/token và cookie; không log hoặc trả credential/card data. Expected theo source/acceptance: 400; user subscription unchanged [Đối chiếu cho biến thể: payment-decline: Actor=MEMBER_EXPIRED — Billing throws 400 decline] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: UsersController.RenewSubscription; UserService.RenewSubscriptionAsync; BillingServiceClient. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 38. ID-RENEW-0038 — Gia hạn gói thành viên (`/api/users/subscription/renew`) (payment-timeout) [Actor=MEMBER_EXPIRED] — Billing timeout [ID-RENEW-0038]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 38 |
| 2 | **ID/Mã kiểm thử** | ID-RENEW-0038 |
| 3 | **Tên kiểm thử** | Gia hạn gói thành viên (`/api/users/subscription/renew`) (payment-timeout) [Actor=MEMBER_EXPIRED] — Billing timeout [ID-RENEW-0038] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Subscription renewal' khi 'payment-timeout' bằng dữ liệu 'Billing timeout'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Actor=MEMBER_EXPIRED; subscription state assigned by scenario; billing mode assigned by scenario |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Cấu hình Billing stub thành công/từ chối/lỗi đúng case; ghi số lần gọi và dữ liệu được forward. 3) Thực hiện chính xác: POST /api/users/subscription/renew; Member bearer; plan and Idempotency-Key from TestData; use test-only payment fields from 01a. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: payment-timeout: Actor=MEMBER_EXPIRED — Billing timeout]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture values: Actor=MEMBER_EXPIRED; subscription state assigned by scenario; billing mode assigned by scenario; case input: Billing timeout; request/action: POST /api/users/subscription/renew; Member bearer; plan and Idempotency-Key from TestData; use test-only payment fields from 01a |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 400. Đối chiếu subscription, payment, idempotency và quyền sau gia hạn; lỗi Billing không được cấp quyền hoặc tạo session sai. Xác nhận đúng số Billing calls, payment outcome, subscription/outbox/token và cookie; không log hoặc trả credential/card data. Expected theo source/acceptance: 400 pending/error; no active update [Đối chiếu cho biến thể: payment-timeout: Actor=MEMBER_EXPIRED — Billing timeout] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: UsersController.RenewSubscription; UserService.RenewSubscriptionAsync; BillingServiceClient. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 39. ID-RENEW-0039 — Gia hạn gói thành viên (`/api/users/subscription/renew`) (amount-overpost) [Actor=MEMBER_EXPIRED] — extra amount=0.01 [ID-RENEW-0039]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 39 |
| 2 | **ID/Mã kiểm thử** | ID-RENEW-0039 |
| 3 | **Tên kiểm thử** | Gia hạn gói thành viên (`/api/users/subscription/renew`) (amount-overpost) [Actor=MEMBER_EXPIRED] — extra amount=0.01 [ID-RENEW-0039] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Subscription renewal' khi 'amount-overpost' bằng dữ liệu 'extra amount=0.01'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Actor=MEMBER_EXPIRED; subscription state assigned by scenario; billing mode assigned by scenario |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Cấu hình Billing stub thành công/từ chối/lỗi đúng case; ghi số lần gọi và dữ liệu được forward. 3) Thực hiện chính xác: POST /api/users/subscription/renew; Member bearer; plan and Idempotency-Key from TestData; use test-only payment fields from 01a. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: amount-overpost: Actor=MEMBER_EXPIRED — extra amount=0.01]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture values: Actor=MEMBER_EXPIRED; subscription state assigned by scenario; billing mode assigned by scenario; case input: extra amount=0.01; request/action: POST /api/users/subscription/renew; Member bearer; plan and Idempotency-Key from TestData; use test-only payment fields from 01a |
| 8 | **Kết quả mong đợi** | Xác nhận phản hồi HTTP và trạng thái giao dịch khớp chính xác hợp đồng nguồn. Đối chiếu subscription, payment, idempotency và quyền sau gia hạn; lỗi Billing không được cấp quyền hoặc tạo session sai. Xác nhận đúng số Billing calls, payment outcome, subscription/outbox/token và cookie; không log hoặc trả credential/card data. Expected theo source/acceptance: server calculates plan amount [Đối chiếu cho biến thể: amount-overpost: Actor=MEMBER_EXPIRED — extra amount=0.01] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: UsersController.RenewSubscription; UserService.RenewSubscriptionAsync; BillingServiceClient. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 40. ID-RENEW-0040 — Gia hạn gói thành viên (`/api/users/subscription/renew`) (active-end-future) [Actor=MEMBER_EXPIRED] — old end +10 days [ID-RENEW-0040]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 40 |
| 2 | **ID/Mã kiểm thử** | ID-RENEW-0040 |
| 3 | **Tên kiểm thử** | Gia hạn gói thành viên (`/api/users/subscription/renew`) (active-end-future) [Actor=MEMBER_EXPIRED] — old end +10 days [ID-RENEW-0040] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Subscription renewal' khi 'active-end-future' bằng dữ liệu 'old end +10 days'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Actor=MEMBER_EXPIRED; subscription state assigned by scenario; billing mode assigned by scenario |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Cấu hình Billing stub thành công/từ chối/lỗi đúng case; ghi số lần gọi và dữ liệu được forward. 3) Thực hiện chính xác: POST /api/users/subscription/renew; Member bearer; plan and Idempotency-Key from TestData; use test-only payment fields from 01a. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: active-end-future: Actor=MEMBER_EXPIRED — old end +10 days]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture values: Actor=MEMBER_EXPIRED; subscription state assigned by scenario; billing mode assigned by scenario; case input: old end +10 days; request/action: POST /api/users/subscription/renew; Member bearer; plan and Idempotency-Key from TestData; use test-only payment fields from 01a |
| 8 | **Kết quả mong đợi** | Xác nhận phản hồi HTTP và trạng thái giao dịch khớp chính xác hợp đồng nguồn. Đối chiếu subscription, payment, idempotency và quyền sau gia hạn; lỗi Billing không được cấp quyền hoặc tạo session sai. Xác nhận đúng số Billing calls, payment outcome, subscription/outbox/token và cookie; không log hoặc trả credential/card data. Expected theo source/acceptance: extension starts at old end in Billing [Đối chiếu cho biến thể: active-end-future: Actor=MEMBER_EXPIRED — old end +10 days] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: UsersController.RenewSubscription; UserService.RenewSubscriptionAsync; BillingServiceClient. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 41. ID-RENEW-0041 — Gia hạn gói thành viên (`/api/users/subscription/renew`) (expired-end-past) [Actor=MEMBER_EXPIRED] — end yesterday [ID-RENEW-0041]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 41 |
| 2 | **ID/Mã kiểm thử** | ID-RENEW-0041 |
| 3 | **Tên kiểm thử** | Gia hạn gói thành viên (`/api/users/subscription/renew`) (expired-end-past) [Actor=MEMBER_EXPIRED] — end yesterday [ID-RENEW-0041] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Subscription renewal' khi 'expired-end-past' bằng dữ liệu 'end yesterday'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Actor=MEMBER_EXPIRED; subscription state assigned by scenario; billing mode assigned by scenario |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Cấu hình Billing stub thành công/từ chối/lỗi đúng case; ghi số lần gọi và dữ liệu được forward. 3) Thực hiện chính xác: POST /api/users/subscription/renew; Member bearer; plan and Idempotency-Key from TestData; use test-only payment fields from 01a. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: expired-end-past: Actor=MEMBER_EXPIRED — end yesterday]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture values: Actor=MEMBER_EXPIRED; subscription state assigned by scenario; billing mode assigned by scenario; case input: end yesterday; request/action: POST /api/users/subscription/renew; Member bearer; plan and Idempotency-Key from TestData; use test-only payment fields from 01a |
| 8 | **Kết quả mong đợi** | Xác nhận phản hồi HTTP và trạng thái giao dịch khớp chính xác hợp đồng nguồn. Đối chiếu subscription, payment, idempotency và quyền sau gia hạn; lỗi Billing không được cấp quyền hoặc tạo session sai. Xác nhận đúng số Billing calls, payment outcome, subscription/outbox/token và cookie; không log hoặc trả credential/card data. Expected theo source/acceptance: new period starts now [Đối chiếu cho biến thể: expired-end-past: Actor=MEMBER_EXPIRED — end yesterday] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: UsersController.RenewSubscription; UserService.RenewSubscriptionAsync; BillingServiceClient. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 42. ID-RENEW-0042 — Gia hạn gói thành viên (`/api/users/subscription/renew`) (no-existing-plan) [Actor=MEMBER_EXPIRED] — subscription dates null [ID-RENEW-0042]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 42 |
| 2 | **ID/Mã kiểm thử** | ID-RENEW-0042 |
| 3 | **Tên kiểm thử** | Gia hạn gói thành viên (`/api/users/subscription/renew`) (no-existing-plan) [Actor=MEMBER_EXPIRED] — subscription dates null [ID-RENEW-0042] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Subscription renewal' khi 'no-existing-plan' bằng dữ liệu 'subscription dates null'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Actor=MEMBER_EXPIRED; subscription state assigned by scenario; billing mode assigned by scenario |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Cấu hình Billing stub thành công/từ chối/lỗi đúng case; ghi số lần gọi và dữ liệu được forward. 3) Thực hiện chính xác: POST /api/users/subscription/renew; Member bearer; plan and Idempotency-Key from TestData; use test-only payment fields from 01a. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: no-existing-plan: Actor=MEMBER_EXPIRED — subscription dates null]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture values: Actor=MEMBER_EXPIRED; subscription state assigned by scenario; billing mode assigned by scenario; case input: subscription dates null; request/action: POST /api/users/subscription/renew; Member bearer; plan and Idempotency-Key from TestData; use test-only payment fields from 01a |
| 8 | **Kết quả mong đợi** | Xác nhận phản hồi HTTP và trạng thái giao dịch khớp chính xác hợp đồng nguồn. Đối chiếu subscription, payment, idempotency và quyền sau gia hạn; lỗi Billing không được cấp quyền hoặc tạo session sai. Xác nhận đúng số Billing calls, payment outcome, subscription/outbox/token và cookie; không log hoặc trả credential/card data. Expected theo source/acceptance: new period starts now [Đối chiếu cho biến thể: no-existing-plan: Actor=MEMBER_EXPIRED — subscription dates null] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: UsersController.RenewSubscription; UserService.RenewSubscriptionAsync; BillingServiceClient. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 43. ID-RENEW-0043 — Gia hạn gói thành viên (`/api/users/subscription/renew`) (legacy-monthly) [Actor=MEMBER_EXPIRED] — Billing disabled; MONTHLY; valid 12-digit card [ID-RENEW-0043]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 43 |
| 2 | **ID/Mã kiểm thử** | ID-RENEW-0043 |
| 3 | **Tên kiểm thử** | Gia hạn gói thành viên (`/api/users/subscription/renew`) (legacy-monthly) [Actor=MEMBER_EXPIRED] — Billing disabled; MONTHLY; valid 12-digit card [ID-RENEW-0043] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Subscription renewal' khi 'legacy-monthly' bằng dữ liệu 'Billing disabled; MONTHLY; valid 12-digit card'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Actor=MEMBER_EXPIRED; subscription state assigned by scenario; billing mode assigned by scenario |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Cấu hình Billing stub thành công/từ chối/lỗi đúng case; ghi số lần gọi và dữ liệu được forward. 3) Thực hiện chính xác: POST /api/users/subscription/renew; Member bearer; plan and Idempotency-Key from TestData; use test-only payment fields from 01a. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: legacy-monthly: Actor=MEMBER_EXPIRED — Billing disabled; MONTHLY; valid 12-digit card]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture values: Actor=MEMBER_EXPIRED; subscription state assigned by scenario; billing mode assigned by scenario; case input: Billing disabled; MONTHLY; valid 12-digit card; request/action: POST /api/users/subscription/renew; Member bearer; plan and Idempotency-Key from TestData; use test-only payment fields from 01a |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 200. Đối chiếu subscription, payment, idempotency và quyền sau gia hạn; lỗi Billing không được cấp quyền hoặc tạo session sai. Xác nhận đúng số Billing calls, payment outcome, subscription/outbox/token và cookie; không log hoặc trả credential/card data. Expected theo source/acceptance: 200; legacy period +30 days [Đối chiếu cho biến thể: legacy-monthly: Actor=MEMBER_EXPIRED — Billing disabled; MONTHLY; valid 12-digit card] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: UsersController.RenewSubscription; UserService.RenewSubscriptionAsync; BillingServiceClient. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 44. ID-RENEW-0044 — Gia hạn gói thành viên (`/api/users/subscription/renew`) (legacy-yearly) [Actor=MEMBER_EXPIRED] — Billing disabled; YEARLY [ID-RENEW-0044]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 44 |
| 2 | **ID/Mã kiểm thử** | ID-RENEW-0044 |
| 3 | **Tên kiểm thử** | Gia hạn gói thành viên (`/api/users/subscription/renew`) (legacy-yearly) [Actor=MEMBER_EXPIRED] — Billing disabled; YEARLY [ID-RENEW-0044] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Subscription renewal' khi 'legacy-yearly' bằng dữ liệu 'Billing disabled; YEARLY'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Actor=MEMBER_EXPIRED; subscription state assigned by scenario; billing mode assigned by scenario |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Cấu hình Billing stub thành công/từ chối/lỗi đúng case; ghi số lần gọi và dữ liệu được forward. 3) Thực hiện chính xác: POST /api/users/subscription/renew; Member bearer; plan and Idempotency-Key from TestData; use test-only payment fields from 01a. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: legacy-yearly: Actor=MEMBER_EXPIRED — Billing disabled; YEARLY]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture values: Actor=MEMBER_EXPIRED; subscription state assigned by scenario; billing mode assigned by scenario; case input: Billing disabled; YEARLY; request/action: POST /api/users/subscription/renew; Member bearer; plan and Idempotency-Key from TestData; use test-only payment fields from 01a |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 200. Đối chiếu subscription, payment, idempotency và quyền sau gia hạn; lỗi Billing không được cấp quyền hoặc tạo session sai. Xác nhận đúng số Billing calls, payment outcome, subscription/outbox/token và cookie; không log hoặc trả credential/card data. Expected theo source/acceptance: 200; legacy period +1 calendar year [Đối chiếu cho biến thể: legacy-yearly: Actor=MEMBER_EXPIRED — Billing disabled; YEARLY] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: UsersController.RenewSubscription; UserService.RenewSubscriptionAsync; BillingServiceClient. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 45. ID-RENEW-0045 — Gia hạn gói thành viên (`/api/users/subscription/renew`) (legacy-invalid-card-length) [Actor=MEMBER_EXPIRED] — Billing disabled; 11-digit card [ID-RENEW-0045]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 45 |
| 2 | **ID/Mã kiểm thử** | ID-RENEW-0045 |
| 3 | **Tên kiểm thử** | Gia hạn gói thành viên (`/api/users/subscription/renew`) (legacy-invalid-card-length) [Actor=MEMBER_EXPIRED] — Billing disabled; 11-digit card [ID-RENEW-0045] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Subscription renewal' khi 'legacy-invalid-card-length' bằng dữ liệu 'Billing disabled; 11-digit card'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Actor=MEMBER_EXPIRED; subscription state assigned by scenario; billing mode assigned by scenario |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Cấu hình Billing stub thành công/từ chối/lỗi đúng case; ghi số lần gọi và dữ liệu được forward. 3) Thực hiện chính xác: POST /api/users/subscription/renew; Member bearer; plan and Idempotency-Key from TestData; use test-only payment fields from 01a. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: legacy-invalid-card-length: Actor=MEMBER_EXPIRED — Billing disabled; 11-digit card]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture values: Actor=MEMBER_EXPIRED; subscription state assigned by scenario; billing mode assigned by scenario; case input: Billing disabled; 11-digit card; request/action: POST /api/users/subscription/renew; Member bearer; plan and Idempotency-Key from TestData; use test-only payment fields from 01a |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 400. Đối chiếu subscription, payment, idempotency và quyền sau gia hạn; lỗi Billing không được cấp quyền hoặc tạo session sai. Xác nhận đúng số Billing calls, payment outcome, subscription/outbox/token và cookie; không log hoặc trả credential/card data. Expected theo source/acceptance: 400; no payment row [Đối chiếu cho biến thể: legacy-invalid-card-length: Actor=MEMBER_EXPIRED — Billing disabled; 11-digit card] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: UsersController.RenewSubscription; UserService.RenewSubscriptionAsync; BillingServiceClient. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 46. ID-RENEW-0046 — Gia hạn gói thành viên (`/api/users/subscription/renew`) (legacy-expired-card) [Actor=MEMBER_EXPIRED] — Billing disabled; expired card date [ID-RENEW-0046]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 46 |
| 2 | **ID/Mã kiểm thử** | ID-RENEW-0046 |
| 3 | **Tên kiểm thử** | Gia hạn gói thành viên (`/api/users/subscription/renew`) (legacy-expired-card) [Actor=MEMBER_EXPIRED] — Billing disabled; expired card date [ID-RENEW-0046] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Subscription renewal' khi 'legacy-expired-card' bằng dữ liệu 'Billing disabled; expired card date'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Actor=MEMBER_EXPIRED; subscription state assigned by scenario; billing mode assigned by scenario |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Cấu hình Billing stub thành công/từ chối/lỗi đúng case; ghi số lần gọi và dữ liệu được forward. 3) Thực hiện chính xác: POST /api/users/subscription/renew; Member bearer; plan and Idempotency-Key from TestData; use test-only payment fields from 01a. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: legacy-expired-card: Actor=MEMBER_EXPIRED — Billing disabled; expired card date]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture values: Actor=MEMBER_EXPIRED; subscription state assigned by scenario; billing mode assigned by scenario; case input: Billing disabled; expired card date; request/action: POST /api/users/subscription/renew; Member bearer; plan and Idempotency-Key from TestData; use test-only payment fields from 01a |
| 8 | **Kết quả mong đợi** | Xác nhận phản hồi HTTP và trạng thái giao dịch khớp chính xác hợp đồng nguồn. Đối chiếu subscription, payment, idempotency và quyền sau gia hạn; lỗi Billing không được cấp quyền hoặc tạo session sai. Xác nhận đúng số Billing calls, payment outcome, subscription/outbox/token và cookie; không log hoặc trả credential/card data. Expected theo source/acceptance: legacy path currently does not validate expiry; record gap [Đối chiếu cho biến thể: legacy-expired-card: Actor=MEMBER_EXPIRED — Billing disabled; expired card date] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: UsersController.RenewSubscription; UserService.RenewSubscriptionAsync; BillingServiceClient. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 47. ID-RENEW-0047 — Gia hạn gói thành viên (`/api/users/subscription/renew`) (new-plan-does-not-match-user) [Actor=MEMBER_EXPIRED] — M0 monthly becomes annual [ID-RENEW-0047]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 47 |
| 2 | **ID/Mã kiểm thử** | ID-RENEW-0047 |
| 3 | **Tên kiểm thử** | Gia hạn gói thành viên (`/api/users/subscription/renew`) (new-plan-does-not-match-user) [Actor=MEMBER_EXPIRED] — M0 monthly becomes annual [ID-RENEW-0047] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Subscription renewal' khi 'new-plan-does-not-match-user' bằng dữ liệu 'M0 monthly becomes annual'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Actor=MEMBER_EXPIRED; subscription state assigned by scenario; billing mode assigned by scenario |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Cấu hình Billing stub thành công/từ chối/lỗi đúng case; ghi số lần gọi và dữ liệu được forward. 3) Thực hiện chính xác: POST /api/users/subscription/renew; Member bearer; plan and Idempotency-Key from TestData; use test-only payment fields from 01a. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: new-plan-does-not-match-user: Actor=MEMBER_EXPIRED — M0 monthly becomes annual]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture values: Actor=MEMBER_EXPIRED; subscription state assigned by scenario; billing mode assigned by scenario; case input: M0 monthly becomes annual; request/action: POST /api/users/subscription/renew; Member bearer; plan and Idempotency-Key from TestData; use test-only payment fields from 01a |
| 8 | **Kết quả mong đợi** | Xác nhận phản hồi HTTP và trạng thái giao dịch khớp chính xác hợp đồng nguồn. Đối chiếu subscription, payment, idempotency và quyền sau gia hạn; lỗi Billing không được cấp quyền hoặc tạo session sai. Xác nhận đúng số Billing calls, payment outcome, subscription/outbox/token và cookie; không log hoặc trả credential/card data. Expected theo source/acceptance: server uses request plan; old end policy verified [Đối chiếu cho biến thể: new-plan-does-not-match-user: Actor=MEMBER_EXPIRED — M0 monthly becomes annual] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: UsersController.RenewSubscription; UserService.RenewSubscriptionAsync; BillingServiceClient. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 48. ID-RENEW-0048 — Gia hạn gói thành viên (`/api/users/subscription/renew`) (authenticated-role-policy) [Actor=MEMBER_EXPIRED] — caller role checked for renewal [ID-RENEW-0048]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 48 |
| 2 | **ID/Mã kiểm thử** | ID-RENEW-0048 |
| 3 | **Tên kiểm thử** | Gia hạn gói thành viên (`/api/users/subscription/renew`) (authenticated-role-policy) [Actor=MEMBER_EXPIRED] — caller role checked for renewal [ID-RENEW-0048] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Subscription renewal' khi 'authenticated-role-policy' bằng dữ liệu 'caller role checked for renewal'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Actor=MEMBER_EXPIRED; subscription state assigned by scenario; billing mode assigned by scenario |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Cấu hình Billing stub thành công/từ chối/lỗi đúng case; ghi số lần gọi và dữ liệu được forward. 3) Thực hiện chính xác: POST /api/users/subscription/renew; Member bearer; plan and Idempotency-Key from TestData; use test-only payment fields from 01a. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: authenticated-role-policy: Actor=MEMBER_EXPIRED — caller role checked for renewal]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture values: Actor=MEMBER_EXPIRED; subscription state assigned by scenario; billing mode assigned by scenario; case input: caller role checked for renewal; request/action: POST /api/users/subscription/renew; Member bearer; plan and Idempotency-Key from TestData; use test-only payment fields from 01a |
| 8 | **Kết quả mong đợi** | Xác nhận phản hồi HTTP và trạng thái giao dịch khớp chính xác hợp đồng nguồn. Đối chiếu subscription, payment, idempotency và quyền sau gia hạn; lỗi Billing không được cấp quyền hoặc tạo session sai. Xác nhận đúng số Billing calls, payment outcome, subscription/outbox/token và cookie; không log hoặc trả credential/card data. Expected theo source/acceptance: controller currently authorizes any authenticated role; confirm allowed roles [Đối chiếu cho biến thể: authenticated-role-policy: Actor=MEMBER_EXPIRED — caller role checked for renewal] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: UsersController.RenewSubscription; UserService.RenewSubscriptionAsync; BillingServiceClient. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 49. ID-RENEW-0049 — Gia hạn gói thành viên (`/api/users/subscription/renew`) (monthly-billing-active) [Actor=CHEF] — MONTHLY; active member; Billing enabled; key unique [ID-RENEW-0049]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 49 |
| 2 | **ID/Mã kiểm thử** | ID-RENEW-0049 |
| 3 | **Tên kiểm thử** | Gia hạn gói thành viên (`/api/users/subscription/renew`) (monthly-billing-active) [Actor=CHEF] — MONTHLY; active member; Billing enabled; key unique [ID-RENEW-0049] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Subscription renewal' khi 'monthly-billing-active' bằng dữ liệu 'MONTHLY; active member; Billing enabled; key unique'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Actor=CHEF; subscription state assigned by scenario; billing mode assigned by scenario |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Cấu hình Billing stub thành công/từ chối/lỗi đúng case; ghi số lần gọi và dữ liệu được forward. 3) Thực hiện chính xác: POST /api/users/subscription/renew; Member bearer; plan and Idempotency-Key from TestData; use test-only payment fields from 01a. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: monthly-billing-active: Actor=CHEF — MONTHLY; active member; Billing enabled; key unique]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture values: Actor=CHEF; subscription state assigned by scenario; billing mode assigned by scenario; case input: MONTHLY; active member; Billing enabled; key unique; request/action: POST /api/users/subscription/renew; Member bearer; plan and Idempotency-Key from TestData; use test-only payment fields from 01a |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 200. Đối chiếu subscription, payment, idempotency và quyền sau gia hạn; lỗi Billing không được cấp quyền hoặc tạo session sai. Xác nhận đúng số Billing calls, payment outcome, subscription/outbox/token và cookie; không log hoặc trả credential/card data. Expected theo source/acceptance: 200; amount/dates from Billing; member updated [Đối chiếu cho biến thể: monthly-billing-active: Actor=CHEF — MONTHLY; active member; Billing enabled; key unique] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: UsersController.RenewSubscription; UserService.RenewSubscriptionAsync; BillingServiceClient. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 50. ID-RENEW-0050 — Gia hạn gói thành viên (`/api/users/subscription/renew`) (yearly-billing-active) [Actor=CHEF] — YEARLY; active member; Billing enabled; key unique [ID-RENEW-0050]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 50 |
| 2 | **ID/Mã kiểm thử** | ID-RENEW-0050 |
| 3 | **Tên kiểm thử** | Gia hạn gói thành viên (`/api/users/subscription/renew`) (yearly-billing-active) [Actor=CHEF] — YEARLY; active member; Billing enabled; key unique [ID-RENEW-0050] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Subscription renewal' khi 'yearly-billing-active' bằng dữ liệu 'YEARLY; active member; Billing enabled; key unique'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Actor=CHEF; subscription state assigned by scenario; billing mode assigned by scenario |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Cấu hình Billing stub thành công/từ chối/lỗi đúng case; ghi số lần gọi và dữ liệu được forward. 3) Thực hiện chính xác: POST /api/users/subscription/renew; Member bearer; plan and Idempotency-Key from TestData; use test-only payment fields from 01a. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: yearly-billing-active: Actor=CHEF — YEARLY; active member; Billing enabled; key unique]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture values: Actor=CHEF; subscription state assigned by scenario; billing mode assigned by scenario; case input: YEARLY; active member; Billing enabled; key unique; request/action: POST /api/users/subscription/renew; Member bearer; plan and Idempotency-Key from TestData; use test-only payment fields from 01a |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 200. Đối chiếu subscription, payment, idempotency và quyền sau gia hạn; lỗi Billing không được cấp quyền hoặc tạo session sai. Xác nhận đúng số Billing calls, payment outcome, subscription/outbox/token và cookie; không log hoặc trả credential/card data. Expected theo source/acceptance: 200; amount 100; dates from Billing [Đối chiếu cho biến thể: yearly-billing-active: Actor=CHEF — YEARLY; active member; Billing enabled; key unique] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: UsersController.RenewSubscription; UserService.RenewSubscriptionAsync; BillingServiceClient. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 51. ID-RENEW-0051 — Gia hạn gói thành viên (`/api/users/subscription/renew`) (annual-alias) [Actor=CHEF] — ANNUAL; Billing enabled [ID-RENEW-0051]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 51 |
| 2 | **ID/Mã kiểm thử** | ID-RENEW-0051 |
| 3 | **Tên kiểm thử** | Gia hạn gói thành viên (`/api/users/subscription/renew`) (annual-alias) [Actor=CHEF] — ANNUAL; Billing enabled [ID-RENEW-0051] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Subscription renewal' khi 'annual-alias' bằng dữ liệu 'ANNUAL; Billing enabled'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Actor=CHEF; subscription state assigned by scenario; billing mode assigned by scenario |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Cấu hình Billing stub thành công/từ chối/lỗi đúng case; ghi số lần gọi và dữ liệu được forward. 3) Thực hiện chính xác: POST /api/users/subscription/renew; Member bearer; plan and Idempotency-Key from TestData; use test-only payment fields from 01a. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: annual-alias: Actor=CHEF — ANNUAL; Billing enabled]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture values: Actor=CHEF; subscription state assigned by scenario; billing mode assigned by scenario; case input: ANNUAL; Billing enabled; request/action: POST /api/users/subscription/renew; Member bearer; plan and Idempotency-Key from TestData; use test-only payment fields from 01a |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 200. Đối chiếu subscription, payment, idempotency và quyền sau gia hạn; lỗi Billing không được cấp quyền hoặc tạo session sai. Xác nhận đúng số Billing calls, payment outcome, subscription/outbox/token và cookie; không log hoặc trả credential/card data. Expected theo source/acceptance: 200; normalized YEARLY [Đối chiếu cho biến thể: annual-alias: Actor=CHEF — ANNUAL; Billing enabled] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: UsersController.RenewSubscription; UserService.RenewSubscriptionAsync; BillingServiceClient. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 52. ID-RENEW-0052 — Gia hạn gói thành viên (`/api/users/subscription/renew`) (invalid-plan) [Actor=CHEF] — WEEKLY [ID-RENEW-0052]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 52 |
| 2 | **ID/Mã kiểm thử** | ID-RENEW-0052 |
| 3 | **Tên kiểm thử** | Gia hạn gói thành viên (`/api/users/subscription/renew`) (invalid-plan) [Actor=CHEF] — WEEKLY [ID-RENEW-0052] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Subscription renewal' khi 'invalid-plan' bằng dữ liệu 'WEEKLY'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Actor=CHEF; subscription state assigned by scenario; billing mode assigned by scenario |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Cấu hình Billing stub thành công/từ chối/lỗi đúng case; ghi số lần gọi và dữ liệu được forward. 3) Thực hiện chính xác: POST /api/users/subscription/renew; Member bearer; plan and Idempotency-Key from TestData; use test-only payment fields from 01a. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: invalid-plan: Actor=CHEF — WEEKLY]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture values: Actor=CHEF; subscription state assigned by scenario; billing mode assigned by scenario; case input: WEEKLY; request/action: POST /api/users/subscription/renew; Member bearer; plan and Idempotency-Key from TestData; use test-only payment fields from 01a |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 400. Đối chiếu subscription, payment, idempotency và quyền sau gia hạn; lỗi Billing không được cấp quyền hoặc tạo session sai. Xác nhận đúng số Billing calls, payment outcome, subscription/outbox/token và cookie; không log hoặc trả credential/card data. Expected theo source/acceptance: 400/no Billing transaction [Đối chiếu cho biến thể: invalid-plan: Actor=CHEF — WEEKLY] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: UsersController.RenewSubscription; UserService.RenewSubscriptionAsync; BillingServiceClient. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 53. ID-RENEW-0053 — Gia hạn gói thành viên (`/api/users/subscription/renew`) (missing-plan) [Actor=CHEF] — omit PlanType [ID-RENEW-0053]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 53 |
| 2 | **ID/Mã kiểm thử** | ID-RENEW-0053 |
| 3 | **Tên kiểm thử** | Gia hạn gói thành viên (`/api/users/subscription/renew`) (missing-plan) [Actor=CHEF] — omit PlanType [ID-RENEW-0053] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Subscription renewal' khi 'missing-plan' bằng dữ liệu 'omit PlanType'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Actor=CHEF; subscription state assigned by scenario; billing mode assigned by scenario |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Cấu hình Billing stub thành công/từ chối/lỗi đúng case; ghi số lần gọi và dữ liệu được forward. 3) Thực hiện chính xác: POST /api/users/subscription/renew; Member bearer; plan and Idempotency-Key from TestData; use test-only payment fields from 01a. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: missing-plan: Actor=CHEF — omit PlanType]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture values: Actor=CHEF; subscription state assigned by scenario; billing mode assigned by scenario; case input: omit PlanType; request/action: POST /api/users/subscription/renew; Member bearer; plan and Idempotency-Key from TestData; use test-only payment fields from 01a |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 400. Đối chiếu subscription, payment, idempotency và quyền sau gia hạn; lỗi Billing không được cấp quyền hoặc tạo session sai. Xác nhận đúng số Billing calls, payment outcome, subscription/outbox/token và cookie; không log hoặc trả credential/card data. Expected theo source/acceptance: 400 model validation [Đối chiếu cho biến thể: missing-plan: Actor=CHEF — omit PlanType] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: UsersController.RenewSubscription; UserService.RenewSubscriptionAsync; BillingServiceClient. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 54. ID-RENEW-0054 — Gia hạn gói thành viên (`/api/users/subscription/renew`) (missing-cardholder) [Actor=CHEF] — omit CardHolderName [ID-RENEW-0054]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 54 |
| 2 | **ID/Mã kiểm thử** | ID-RENEW-0054 |
| 3 | **Tên kiểm thử** | Gia hạn gói thành viên (`/api/users/subscription/renew`) (missing-cardholder) [Actor=CHEF] — omit CardHolderName [ID-RENEW-0054] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Subscription renewal' khi 'missing-cardholder' bằng dữ liệu 'omit CardHolderName'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Actor=CHEF; subscription state assigned by scenario; billing mode assigned by scenario |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Cấu hình Billing stub thành công/từ chối/lỗi đúng case; ghi số lần gọi và dữ liệu được forward. 3) Thực hiện chính xác: POST /api/users/subscription/renew; Member bearer; plan and Idempotency-Key from TestData; use test-only payment fields from 01a. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: missing-cardholder: Actor=CHEF — omit CardHolderName]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture values: Actor=CHEF; subscription state assigned by scenario; billing mode assigned by scenario; case input: omit CardHolderName; request/action: POST /api/users/subscription/renew; Member bearer; plan and Idempotency-Key from TestData; use test-only payment fields from 01a |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 400. Đối chiếu subscription, payment, idempotency và quyền sau gia hạn; lỗi Billing không được cấp quyền hoặc tạo session sai. Xác nhận đúng số Billing calls, payment outcome, subscription/outbox/token và cookie; không log hoặc trả credential/card data. Expected theo source/acceptance: 400 model validation [Đối chiếu cho biến thể: missing-cardholder: Actor=CHEF — omit CardHolderName] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: UsersController.RenewSubscription; UserService.RenewSubscriptionAsync; BillingServiceClient. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 55. ID-RENEW-0055 — Gia hạn gói thành viên (`/api/users/subscription/renew`) (missing-card) [Actor=CHEF] — omit CardNumber [ID-RENEW-0055]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 55 |
| 2 | **ID/Mã kiểm thử** | ID-RENEW-0055 |
| 3 | **Tên kiểm thử** | Gia hạn gói thành viên (`/api/users/subscription/renew`) (missing-card) [Actor=CHEF] — omit CardNumber [ID-RENEW-0055] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Subscription renewal' khi 'missing-card' bằng dữ liệu 'omit CardNumber'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Actor=CHEF; subscription state assigned by scenario; billing mode assigned by scenario |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Cấu hình Billing stub thành công/từ chối/lỗi đúng case; ghi số lần gọi và dữ liệu được forward. 3) Thực hiện chính xác: POST /api/users/subscription/renew; Member bearer; plan and Idempotency-Key from TestData; use test-only payment fields from 01a. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: missing-card: Actor=CHEF — omit CardNumber]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture values: Actor=CHEF; subscription state assigned by scenario; billing mode assigned by scenario; case input: omit CardNumber; request/action: POST /api/users/subscription/renew; Member bearer; plan and Idempotency-Key from TestData; use test-only payment fields from 01a |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 400. Đối chiếu subscription, payment, idempotency và quyền sau gia hạn; lỗi Billing không được cấp quyền hoặc tạo session sai. Xác nhận đúng số Billing calls, payment outcome, subscription/outbox/token và cookie; không log hoặc trả credential/card data. Expected theo source/acceptance: 400 model validation [Đối chiếu cho biến thể: missing-card: Actor=CHEF — omit CardNumber] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: UsersController.RenewSubscription; UserService.RenewSubscriptionAsync; BillingServiceClient. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 56. ID-RENEW-0056 — Gia hạn gói thành viên (`/api/users/subscription/renew`) (missing-expiry) [Actor=CHEF] — omit ExpiryDate [ID-RENEW-0056]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 56 |
| 2 | **ID/Mã kiểm thử** | ID-RENEW-0056 |
| 3 | **Tên kiểm thử** | Gia hạn gói thành viên (`/api/users/subscription/renew`) (missing-expiry) [Actor=CHEF] — omit ExpiryDate [ID-RENEW-0056] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Subscription renewal' khi 'missing-expiry' bằng dữ liệu 'omit ExpiryDate'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Actor=CHEF; subscription state assigned by scenario; billing mode assigned by scenario |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Cấu hình Billing stub thành công/từ chối/lỗi đúng case; ghi số lần gọi và dữ liệu được forward. 3) Thực hiện chính xác: POST /api/users/subscription/renew; Member bearer; plan and Idempotency-Key from TestData; use test-only payment fields from 01a. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: missing-expiry: Actor=CHEF — omit ExpiryDate]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture values: Actor=CHEF; subscription state assigned by scenario; billing mode assigned by scenario; case input: omit ExpiryDate; request/action: POST /api/users/subscription/renew; Member bearer; plan and Idempotency-Key from TestData; use test-only payment fields from 01a |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 400. Đối chiếu subscription, payment, idempotency và quyền sau gia hạn; lỗi Billing không được cấp quyền hoặc tạo session sai. Xác nhận đúng số Billing calls, payment outcome, subscription/outbox/token và cookie; không log hoặc trả credential/card data. Expected theo source/acceptance: 400 model validation [Đối chiếu cho biến thể: missing-expiry: Actor=CHEF — omit ExpiryDate] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: UsersController.RenewSubscription; UserService.RenewSubscriptionAsync; BillingServiceClient. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 57. ID-RENEW-0057 — Gia hạn gói thành viên (`/api/users/subscription/renew`) (missing-cvv) [Actor=CHEF] — omit Cvv [ID-RENEW-0057]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 57 |
| 2 | **ID/Mã kiểm thử** | ID-RENEW-0057 |
| 3 | **Tên kiểm thử** | Gia hạn gói thành viên (`/api/users/subscription/renew`) (missing-cvv) [Actor=CHEF] — omit Cvv [ID-RENEW-0057] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Subscription renewal' khi 'missing-cvv' bằng dữ liệu 'omit Cvv'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Actor=CHEF; subscription state assigned by scenario; billing mode assigned by scenario |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Cấu hình Billing stub thành công/từ chối/lỗi đúng case; ghi số lần gọi và dữ liệu được forward. 3) Thực hiện chính xác: POST /api/users/subscription/renew; Member bearer; plan and Idempotency-Key from TestData; use test-only payment fields from 01a. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: missing-cvv: Actor=CHEF — omit Cvv]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture values: Actor=CHEF; subscription state assigned by scenario; billing mode assigned by scenario; case input: omit Cvv; request/action: POST /api/users/subscription/renew; Member bearer; plan and Idempotency-Key from TestData; use test-only payment fields from 01a |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 400. Đối chiếu subscription, payment, idempotency và quyền sau gia hạn; lỗi Billing không được cấp quyền hoặc tạo session sai. Xác nhận đúng số Billing calls, payment outcome, subscription/outbox/token và cookie; không log hoặc trả credential/card data. Expected theo source/acceptance: 400 model validation [Đối chiếu cho biến thể: missing-cvv: Actor=CHEF — omit Cvv] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: UsersController.RenewSubscription; UserService.RenewSubscriptionAsync; BillingServiceClient. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 58. ID-RENEW-0058 — Gia hạn gói thành viên (`/api/users/subscription/renew`) (header-absent) [Actor=CHEF] — no Idempotency-Key [ID-RENEW-0058]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 58 |
| 2 | **ID/Mã kiểm thử** | ID-RENEW-0058 |
| 3 | **Tên kiểm thử** | Gia hạn gói thành viên (`/api/users/subscription/renew`) (header-absent) [Actor=CHEF] — no Idempotency-Key [ID-RENEW-0058] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Subscription renewal' khi 'header-absent' bằng dữ liệu 'no Idempotency-Key'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Actor=CHEF; subscription state assigned by scenario; billing mode assigned by scenario |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Cấu hình Billing stub thành công/từ chối/lỗi đúng case; ghi số lần gọi và dữ liệu được forward. 3) Thực hiện chính xác: POST /api/users/subscription/renew; Member bearer; plan and Idempotency-Key from TestData; use test-only payment fields from 01a. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: header-absent: Actor=CHEF — no Idempotency-Key]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture values: Actor=CHEF; subscription state assigned by scenario; billing mode assigned by scenario; case input: no Idempotency-Key; request/action: POST /api/users/subscription/renew; Member bearer; plan and Idempotency-Key from TestData; use test-only payment fields from 01a |
| 8 | **Kết quả mong đợi** | Xác nhận phản hồi HTTP và trạng thái giao dịch khớp chính xác hợp đồng nguồn. Đối chiếu subscription, payment, idempotency và quyền sau gia hạn; lỗi Billing không được cấp quyền hoặc tạo session sai. Xác nhận đúng số Billing calls, payment outcome, subscription/outbox/token và cookie; không log hoặc trả credential/card data. Expected theo source/acceptance: source generates GUID; confirm contract says required [Đối chiếu cho biến thể: header-absent: Actor=CHEF — no Idempotency-Key] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: UsersController.RenewSubscription; UserService.RenewSubscriptionAsync; BillingServiceClient. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 59. ID-RENEW-0059 — Gia hạn gói thành viên (`/api/users/subscription/renew`) (same-key-replay) [Actor=CHEF] — same body and key twice [ID-RENEW-0059]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 59 |
| 2 | **ID/Mã kiểm thử** | ID-RENEW-0059 |
| 3 | **Tên kiểm thử** | Gia hạn gói thành viên (`/api/users/subscription/renew`) (same-key-replay) [Actor=CHEF] — same body and key twice [ID-RENEW-0059] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Subscription renewal' khi 'same-key-replay' bằng dữ liệu 'same body and key twice'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Actor=CHEF; subscription state assigned by scenario; billing mode assigned by scenario |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Cấu hình Billing stub thành công/từ chối/lỗi đúng case; ghi số lần gọi và dữ liệu được forward. 3) Thực hiện chính xác: POST /api/users/subscription/renew; Member bearer; plan and Idempotency-Key from TestData; use test-only payment fields from 01a. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: same-key-replay: Actor=CHEF — same body and key twice]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture values: Actor=CHEF; subscription state assigned by scenario; billing mode assigned by scenario; case input: same body and key twice; request/action: POST /api/users/subscription/renew; Member bearer; plan and Idempotency-Key from TestData; use test-only payment fields from 01a |
| 8 | **Kết quả mong đợi** | Xác nhận phản hồi HTTP và trạng thái giao dịch khớp chính xác hợp đồng nguồn. Đối chiếu subscription, payment, idempotency và quyền sau gia hạn; lỗi Billing không được cấp quyền hoặc tạo session sai. Xác nhận đúng số Billing calls, payment outcome, subscription/outbox/token và cookie; không log hoặc trả credential/card data. Expected theo source/acceptance: one logical checkout if downstream idempotency works [Đối chiếu cho biến thể: same-key-replay: Actor=CHEF — same body and key twice] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: UsersController.RenewSubscription; UserService.RenewSubscriptionAsync; BillingServiceClient. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 60. ID-RENEW-0060 — Gia hạn gói thành viên (`/api/users/subscription/renew`) (same-key-different-plan) [Actor=CHEF] — reuse key MONTHLY then YEARLY [ID-RENEW-0060]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 60 |
| 2 | **ID/Mã kiểm thử** | ID-RENEW-0060 |
| 3 | **Tên kiểm thử** | Gia hạn gói thành viên (`/api/users/subscription/renew`) (same-key-different-plan) [Actor=CHEF] — reuse key MONTHLY then YEARLY [ID-RENEW-0060] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Subscription renewal' khi 'same-key-different-plan' bằng dữ liệu 'reuse key MONTHLY then YEARLY'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Actor=CHEF; subscription state assigned by scenario; billing mode assigned by scenario |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Cấu hình Billing stub thành công/từ chối/lỗi đúng case; ghi số lần gọi và dữ liệu được forward. 3) Thực hiện chính xác: POST /api/users/subscription/renew; Member bearer; plan and Idempotency-Key from TestData; use test-only payment fields from 01a. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: same-key-different-plan: Actor=CHEF — reuse key MONTHLY then YEARLY]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture values: Actor=CHEF; subscription state assigned by scenario; billing mode assigned by scenario; case input: reuse key MONTHLY then YEARLY; request/action: POST /api/users/subscription/renew; Member bearer; plan and Idempotency-Key from TestData; use test-only payment fields from 01a |
| 8 | **Kết quả mong đợi** | Xác nhận phản hồi HTTP và trạng thái giao dịch khớp chính xác hợp đồng nguồn. Đối chiếu subscription, payment, idempotency và quyền sau gia hạn; lỗi Billing không được cấp quyền hoặc tạo session sai. Xác nhận đúng số Billing calls, payment outcome, subscription/outbox/token và cookie; không log hoặc trả credential/card data. Expected theo source/acceptance: Billing returns original subscription; no second charge; fingerprint gap [Đối chiếu cho biến thể: same-key-different-plan: Actor=CHEF — reuse key MONTHLY then YEARLY] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: UsersController.RenewSubscription; UserService.RenewSubscriptionAsync; BillingServiceClient. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 61. ID-RENEW-0061 — Gia hạn gói thành viên (`/api/users/subscription/renew`) (payment-decline) [Actor=CHEF] — Billing throws 400 decline [ID-RENEW-0061]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 61 |
| 2 | **ID/Mã kiểm thử** | ID-RENEW-0061 |
| 3 | **Tên kiểm thử** | Gia hạn gói thành viên (`/api/users/subscription/renew`) (payment-decline) [Actor=CHEF] — Billing throws 400 decline [ID-RENEW-0061] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Subscription renewal' khi 'payment-decline' bằng dữ liệu 'Billing throws 400 decline'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Actor=CHEF; subscription state assigned by scenario; billing mode assigned by scenario |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Cấu hình Billing stub thành công/từ chối/lỗi đúng case; ghi số lần gọi và dữ liệu được forward. 3) Thực hiện chính xác: POST /api/users/subscription/renew; Member bearer; plan and Idempotency-Key from TestData; use test-only payment fields from 01a. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: payment-decline: Actor=CHEF — Billing throws 400 decline]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture values: Actor=CHEF; subscription state assigned by scenario; billing mode assigned by scenario; case input: Billing throws 400 decline; request/action: POST /api/users/subscription/renew; Member bearer; plan and Idempotency-Key from TestData; use test-only payment fields from 01a |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 400. Đối chiếu subscription, payment, idempotency và quyền sau gia hạn; lỗi Billing không được cấp quyền hoặc tạo session sai. Xác nhận đúng số Billing calls, payment outcome, subscription/outbox/token và cookie; không log hoặc trả credential/card data. Expected theo source/acceptance: 400; user subscription unchanged [Đối chiếu cho biến thể: payment-decline: Actor=CHEF — Billing throws 400 decline] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: UsersController.RenewSubscription; UserService.RenewSubscriptionAsync; BillingServiceClient. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 62. ID-RENEW-0062 — Gia hạn gói thành viên (`/api/users/subscription/renew`) (payment-timeout) [Actor=CHEF] — Billing timeout [ID-RENEW-0062]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 62 |
| 2 | **ID/Mã kiểm thử** | ID-RENEW-0062 |
| 3 | **Tên kiểm thử** | Gia hạn gói thành viên (`/api/users/subscription/renew`) (payment-timeout) [Actor=CHEF] — Billing timeout [ID-RENEW-0062] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Subscription renewal' khi 'payment-timeout' bằng dữ liệu 'Billing timeout'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Actor=CHEF; subscription state assigned by scenario; billing mode assigned by scenario |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Cấu hình Billing stub thành công/từ chối/lỗi đúng case; ghi số lần gọi và dữ liệu được forward. 3) Thực hiện chính xác: POST /api/users/subscription/renew; Member bearer; plan and Idempotency-Key from TestData; use test-only payment fields from 01a. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: payment-timeout: Actor=CHEF — Billing timeout]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture values: Actor=CHEF; subscription state assigned by scenario; billing mode assigned by scenario; case input: Billing timeout; request/action: POST /api/users/subscription/renew; Member bearer; plan and Idempotency-Key from TestData; use test-only payment fields from 01a |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 400. Đối chiếu subscription, payment, idempotency và quyền sau gia hạn; lỗi Billing không được cấp quyền hoặc tạo session sai. Xác nhận đúng số Billing calls, payment outcome, subscription/outbox/token và cookie; không log hoặc trả credential/card data. Expected theo source/acceptance: 400 pending/error; no active update [Đối chiếu cho biến thể: payment-timeout: Actor=CHEF — Billing timeout] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: UsersController.RenewSubscription; UserService.RenewSubscriptionAsync; BillingServiceClient. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 63. ID-RENEW-0063 — Gia hạn gói thành viên (`/api/users/subscription/renew`) (amount-overpost) [Actor=CHEF] — extra amount=0.01 [ID-RENEW-0063]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 63 |
| 2 | **ID/Mã kiểm thử** | ID-RENEW-0063 |
| 3 | **Tên kiểm thử** | Gia hạn gói thành viên (`/api/users/subscription/renew`) (amount-overpost) [Actor=CHEF] — extra amount=0.01 [ID-RENEW-0063] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Subscription renewal' khi 'amount-overpost' bằng dữ liệu 'extra amount=0.01'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Actor=CHEF; subscription state assigned by scenario; billing mode assigned by scenario |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Cấu hình Billing stub thành công/từ chối/lỗi đúng case; ghi số lần gọi và dữ liệu được forward. 3) Thực hiện chính xác: POST /api/users/subscription/renew; Member bearer; plan and Idempotency-Key from TestData; use test-only payment fields from 01a. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: amount-overpost: Actor=CHEF — extra amount=0.01]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture values: Actor=CHEF; subscription state assigned by scenario; billing mode assigned by scenario; case input: extra amount=0.01; request/action: POST /api/users/subscription/renew; Member bearer; plan and Idempotency-Key from TestData; use test-only payment fields from 01a |
| 8 | **Kết quả mong đợi** | Xác nhận phản hồi HTTP và trạng thái giao dịch khớp chính xác hợp đồng nguồn. Đối chiếu subscription, payment, idempotency và quyền sau gia hạn; lỗi Billing không được cấp quyền hoặc tạo session sai. Xác nhận đúng số Billing calls, payment outcome, subscription/outbox/token và cookie; không log hoặc trả credential/card data. Expected theo source/acceptance: server calculates plan amount [Đối chiếu cho biến thể: amount-overpost: Actor=CHEF — extra amount=0.01] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: UsersController.RenewSubscription; UserService.RenewSubscriptionAsync; BillingServiceClient. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 64. ID-RENEW-0064 — Gia hạn gói thành viên (`/api/users/subscription/renew`) (active-end-future) [Actor=CHEF] — old end +10 days [ID-RENEW-0064]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 64 |
| 2 | **ID/Mã kiểm thử** | ID-RENEW-0064 |
| 3 | **Tên kiểm thử** | Gia hạn gói thành viên (`/api/users/subscription/renew`) (active-end-future) [Actor=CHEF] — old end +10 days [ID-RENEW-0064] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Subscription renewal' khi 'active-end-future' bằng dữ liệu 'old end +10 days'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Actor=CHEF; subscription state assigned by scenario; billing mode assigned by scenario |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Cấu hình Billing stub thành công/từ chối/lỗi đúng case; ghi số lần gọi và dữ liệu được forward. 3) Thực hiện chính xác: POST /api/users/subscription/renew; Member bearer; plan and Idempotency-Key from TestData; use test-only payment fields from 01a. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: active-end-future: Actor=CHEF — old end +10 days]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture values: Actor=CHEF; subscription state assigned by scenario; billing mode assigned by scenario; case input: old end +10 days; request/action: POST /api/users/subscription/renew; Member bearer; plan and Idempotency-Key from TestData; use test-only payment fields from 01a |
| 8 | **Kết quả mong đợi** | Xác nhận phản hồi HTTP và trạng thái giao dịch khớp chính xác hợp đồng nguồn. Đối chiếu subscription, payment, idempotency và quyền sau gia hạn; lỗi Billing không được cấp quyền hoặc tạo session sai. Xác nhận đúng số Billing calls, payment outcome, subscription/outbox/token và cookie; không log hoặc trả credential/card data. Expected theo source/acceptance: extension starts at old end in Billing [Đối chiếu cho biến thể: active-end-future: Actor=CHEF — old end +10 days] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: UsersController.RenewSubscription; UserService.RenewSubscriptionAsync; BillingServiceClient. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 65. ID-RENEW-0065 — Gia hạn gói thành viên (`/api/users/subscription/renew`) (expired-end-past) [Actor=CHEF] — end yesterday [ID-RENEW-0065]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 65 |
| 2 | **ID/Mã kiểm thử** | ID-RENEW-0065 |
| 3 | **Tên kiểm thử** | Gia hạn gói thành viên (`/api/users/subscription/renew`) (expired-end-past) [Actor=CHEF] — end yesterday [ID-RENEW-0065] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Subscription renewal' khi 'expired-end-past' bằng dữ liệu 'end yesterday'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Actor=CHEF; subscription state assigned by scenario; billing mode assigned by scenario |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Cấu hình Billing stub thành công/từ chối/lỗi đúng case; ghi số lần gọi và dữ liệu được forward. 3) Thực hiện chính xác: POST /api/users/subscription/renew; Member bearer; plan and Idempotency-Key from TestData; use test-only payment fields from 01a. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: expired-end-past: Actor=CHEF — end yesterday]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture values: Actor=CHEF; subscription state assigned by scenario; billing mode assigned by scenario; case input: end yesterday; request/action: POST /api/users/subscription/renew; Member bearer; plan and Idempotency-Key from TestData; use test-only payment fields from 01a |
| 8 | **Kết quả mong đợi** | Xác nhận phản hồi HTTP và trạng thái giao dịch khớp chính xác hợp đồng nguồn. Đối chiếu subscription, payment, idempotency và quyền sau gia hạn; lỗi Billing không được cấp quyền hoặc tạo session sai. Xác nhận đúng số Billing calls, payment outcome, subscription/outbox/token và cookie; không log hoặc trả credential/card data. Expected theo source/acceptance: new period starts now [Đối chiếu cho biến thể: expired-end-past: Actor=CHEF — end yesterday] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: UsersController.RenewSubscription; UserService.RenewSubscriptionAsync; BillingServiceClient. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 66. ID-RENEW-0066 — Gia hạn gói thành viên (`/api/users/subscription/renew`) (no-existing-plan) [Actor=CHEF] — subscription dates null [ID-RENEW-0066]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 66 |
| 2 | **ID/Mã kiểm thử** | ID-RENEW-0066 |
| 3 | **Tên kiểm thử** | Gia hạn gói thành viên (`/api/users/subscription/renew`) (no-existing-plan) [Actor=CHEF] — subscription dates null [ID-RENEW-0066] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Subscription renewal' khi 'no-existing-plan' bằng dữ liệu 'subscription dates null'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Actor=CHEF; subscription state assigned by scenario; billing mode assigned by scenario |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Cấu hình Billing stub thành công/từ chối/lỗi đúng case; ghi số lần gọi và dữ liệu được forward. 3) Thực hiện chính xác: POST /api/users/subscription/renew; Member bearer; plan and Idempotency-Key from TestData; use test-only payment fields from 01a. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: no-existing-plan: Actor=CHEF — subscription dates null]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture values: Actor=CHEF; subscription state assigned by scenario; billing mode assigned by scenario; case input: subscription dates null; request/action: POST /api/users/subscription/renew; Member bearer; plan and Idempotency-Key from TestData; use test-only payment fields from 01a |
| 8 | **Kết quả mong đợi** | Xác nhận phản hồi HTTP và trạng thái giao dịch khớp chính xác hợp đồng nguồn. Đối chiếu subscription, payment, idempotency và quyền sau gia hạn; lỗi Billing không được cấp quyền hoặc tạo session sai. Xác nhận đúng số Billing calls, payment outcome, subscription/outbox/token và cookie; không log hoặc trả credential/card data. Expected theo source/acceptance: new period starts now [Đối chiếu cho biến thể: no-existing-plan: Actor=CHEF — subscription dates null] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: UsersController.RenewSubscription; UserService.RenewSubscriptionAsync; BillingServiceClient. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 67. ID-RENEW-0067 — Gia hạn gói thành viên (`/api/users/subscription/renew`) (legacy-monthly) [Actor=CHEF] — Billing disabled; MONTHLY; valid 12-digit card [ID-RENEW-0067]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 67 |
| 2 | **ID/Mã kiểm thử** | ID-RENEW-0067 |
| 3 | **Tên kiểm thử** | Gia hạn gói thành viên (`/api/users/subscription/renew`) (legacy-monthly) [Actor=CHEF] — Billing disabled; MONTHLY; valid 12-digit card [ID-RENEW-0067] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Subscription renewal' khi 'legacy-monthly' bằng dữ liệu 'Billing disabled; MONTHLY; valid 12-digit card'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Actor=CHEF; subscription state assigned by scenario; billing mode assigned by scenario |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Cấu hình Billing stub thành công/từ chối/lỗi đúng case; ghi số lần gọi và dữ liệu được forward. 3) Thực hiện chính xác: POST /api/users/subscription/renew; Member bearer; plan and Idempotency-Key from TestData; use test-only payment fields from 01a. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: legacy-monthly: Actor=CHEF — Billing disabled; MONTHLY; valid 12-digit card]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture values: Actor=CHEF; subscription state assigned by scenario; billing mode assigned by scenario; case input: Billing disabled; MONTHLY; valid 12-digit card; request/action: POST /api/users/subscription/renew; Member bearer; plan and Idempotency-Key from TestData; use test-only payment fields from 01a |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 200. Đối chiếu subscription, payment, idempotency và quyền sau gia hạn; lỗi Billing không được cấp quyền hoặc tạo session sai. Xác nhận đúng số Billing calls, payment outcome, subscription/outbox/token và cookie; không log hoặc trả credential/card data. Expected theo source/acceptance: 200; legacy period +30 days [Đối chiếu cho biến thể: legacy-monthly: Actor=CHEF — Billing disabled; MONTHLY; valid 12-digit card] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: UsersController.RenewSubscription; UserService.RenewSubscriptionAsync; BillingServiceClient. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 68. ID-RENEW-0068 — Gia hạn gói thành viên (`/api/users/subscription/renew`) (legacy-yearly) [Actor=CHEF] — Billing disabled; YEARLY [ID-RENEW-0068]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 68 |
| 2 | **ID/Mã kiểm thử** | ID-RENEW-0068 |
| 3 | **Tên kiểm thử** | Gia hạn gói thành viên (`/api/users/subscription/renew`) (legacy-yearly) [Actor=CHEF] — Billing disabled; YEARLY [ID-RENEW-0068] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Subscription renewal' khi 'legacy-yearly' bằng dữ liệu 'Billing disabled; YEARLY'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Actor=CHEF; subscription state assigned by scenario; billing mode assigned by scenario |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Cấu hình Billing stub thành công/từ chối/lỗi đúng case; ghi số lần gọi và dữ liệu được forward. 3) Thực hiện chính xác: POST /api/users/subscription/renew; Member bearer; plan and Idempotency-Key from TestData; use test-only payment fields from 01a. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: legacy-yearly: Actor=CHEF — Billing disabled; YEARLY]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture values: Actor=CHEF; subscription state assigned by scenario; billing mode assigned by scenario; case input: Billing disabled; YEARLY; request/action: POST /api/users/subscription/renew; Member bearer; plan and Idempotency-Key from TestData; use test-only payment fields from 01a |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 200. Đối chiếu subscription, payment, idempotency và quyền sau gia hạn; lỗi Billing không được cấp quyền hoặc tạo session sai. Xác nhận đúng số Billing calls, payment outcome, subscription/outbox/token và cookie; không log hoặc trả credential/card data. Expected theo source/acceptance: 200; legacy period +1 calendar year [Đối chiếu cho biến thể: legacy-yearly: Actor=CHEF — Billing disabled; YEARLY] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: UsersController.RenewSubscription; UserService.RenewSubscriptionAsync; BillingServiceClient. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 69. ID-RENEW-0069 — Gia hạn gói thành viên (`/api/users/subscription/renew`) (legacy-invalid-card-length) [Actor=CHEF] — Billing disabled; 11-digit card [ID-RENEW-0069]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 69 |
| 2 | **ID/Mã kiểm thử** | ID-RENEW-0069 |
| 3 | **Tên kiểm thử** | Gia hạn gói thành viên (`/api/users/subscription/renew`) (legacy-invalid-card-length) [Actor=CHEF] — Billing disabled; 11-digit card [ID-RENEW-0069] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Subscription renewal' khi 'legacy-invalid-card-length' bằng dữ liệu 'Billing disabled; 11-digit card'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Actor=CHEF; subscription state assigned by scenario; billing mode assigned by scenario |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Cấu hình Billing stub thành công/từ chối/lỗi đúng case; ghi số lần gọi và dữ liệu được forward. 3) Thực hiện chính xác: POST /api/users/subscription/renew; Member bearer; plan and Idempotency-Key from TestData; use test-only payment fields from 01a. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: legacy-invalid-card-length: Actor=CHEF — Billing disabled; 11-digit card]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture values: Actor=CHEF; subscription state assigned by scenario; billing mode assigned by scenario; case input: Billing disabled; 11-digit card; request/action: POST /api/users/subscription/renew; Member bearer; plan and Idempotency-Key from TestData; use test-only payment fields from 01a |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 400. Đối chiếu subscription, payment, idempotency và quyền sau gia hạn; lỗi Billing không được cấp quyền hoặc tạo session sai. Xác nhận đúng số Billing calls, payment outcome, subscription/outbox/token và cookie; không log hoặc trả credential/card data. Expected theo source/acceptance: 400; no payment row [Đối chiếu cho biến thể: legacy-invalid-card-length: Actor=CHEF — Billing disabled; 11-digit card] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: UsersController.RenewSubscription; UserService.RenewSubscriptionAsync; BillingServiceClient. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 70. ID-RENEW-0070 — Gia hạn gói thành viên (`/api/users/subscription/renew`) (legacy-expired-card) [Actor=CHEF] — Billing disabled; expired card date [ID-RENEW-0070]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 70 |
| 2 | **ID/Mã kiểm thử** | ID-RENEW-0070 |
| 3 | **Tên kiểm thử** | Gia hạn gói thành viên (`/api/users/subscription/renew`) (legacy-expired-card) [Actor=CHEF] — Billing disabled; expired card date [ID-RENEW-0070] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Subscription renewal' khi 'legacy-expired-card' bằng dữ liệu 'Billing disabled; expired card date'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Actor=CHEF; subscription state assigned by scenario; billing mode assigned by scenario |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Cấu hình Billing stub thành công/từ chối/lỗi đúng case; ghi số lần gọi và dữ liệu được forward. 3) Thực hiện chính xác: POST /api/users/subscription/renew; Member bearer; plan and Idempotency-Key from TestData; use test-only payment fields from 01a. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: legacy-expired-card: Actor=CHEF — Billing disabled; expired card date]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture values: Actor=CHEF; subscription state assigned by scenario; billing mode assigned by scenario; case input: Billing disabled; expired card date; request/action: POST /api/users/subscription/renew; Member bearer; plan and Idempotency-Key from TestData; use test-only payment fields from 01a |
| 8 | **Kết quả mong đợi** | Xác nhận phản hồi HTTP và trạng thái giao dịch khớp chính xác hợp đồng nguồn. Đối chiếu subscription, payment, idempotency và quyền sau gia hạn; lỗi Billing không được cấp quyền hoặc tạo session sai. Xác nhận đúng số Billing calls, payment outcome, subscription/outbox/token và cookie; không log hoặc trả credential/card data. Expected theo source/acceptance: legacy path currently does not validate expiry; record gap [Đối chiếu cho biến thể: legacy-expired-card: Actor=CHEF — Billing disabled; expired card date] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: UsersController.RenewSubscription; UserService.RenewSubscriptionAsync; BillingServiceClient. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 71. ID-RENEW-0071 — Gia hạn gói thành viên (`/api/users/subscription/renew`) (new-plan-does-not-match-user) [Actor=CHEF] — M0 monthly becomes annual [ID-RENEW-0071]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 71 |
| 2 | **ID/Mã kiểm thử** | ID-RENEW-0071 |
| 3 | **Tên kiểm thử** | Gia hạn gói thành viên (`/api/users/subscription/renew`) (new-plan-does-not-match-user) [Actor=CHEF] — M0 monthly becomes annual [ID-RENEW-0071] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Subscription renewal' khi 'new-plan-does-not-match-user' bằng dữ liệu 'M0 monthly becomes annual'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Actor=CHEF; subscription state assigned by scenario; billing mode assigned by scenario |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Cấu hình Billing stub thành công/từ chối/lỗi đúng case; ghi số lần gọi và dữ liệu được forward. 3) Thực hiện chính xác: POST /api/users/subscription/renew; Member bearer; plan and Idempotency-Key from TestData; use test-only payment fields from 01a. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: new-plan-does-not-match-user: Actor=CHEF — M0 monthly becomes annual]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture values: Actor=CHEF; subscription state assigned by scenario; billing mode assigned by scenario; case input: M0 monthly becomes annual; request/action: POST /api/users/subscription/renew; Member bearer; plan and Idempotency-Key from TestData; use test-only payment fields from 01a |
| 8 | **Kết quả mong đợi** | Xác nhận phản hồi HTTP và trạng thái giao dịch khớp chính xác hợp đồng nguồn. Đối chiếu subscription, payment, idempotency và quyền sau gia hạn; lỗi Billing không được cấp quyền hoặc tạo session sai. Xác nhận đúng số Billing calls, payment outcome, subscription/outbox/token và cookie; không log hoặc trả credential/card data. Expected theo source/acceptance: server uses request plan; old end policy verified [Đối chiếu cho biến thể: new-plan-does-not-match-user: Actor=CHEF — M0 monthly becomes annual] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: UsersController.RenewSubscription; UserService.RenewSubscriptionAsync; BillingServiceClient. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 72. ID-RENEW-0072 — Gia hạn gói thành viên (`/api/users/subscription/renew`) (authenticated-role-policy) [Actor=CHEF] — caller role checked for renewal [ID-RENEW-0072]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 72 |
| 2 | **ID/Mã kiểm thử** | ID-RENEW-0072 |
| 3 | **Tên kiểm thử** | Gia hạn gói thành viên (`/api/users/subscription/renew`) (authenticated-role-policy) [Actor=CHEF] — caller role checked for renewal [ID-RENEW-0072] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Subscription renewal' khi 'authenticated-role-policy' bằng dữ liệu 'caller role checked for renewal'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Actor=CHEF; subscription state assigned by scenario; billing mode assigned by scenario |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Cấu hình Billing stub thành công/từ chối/lỗi đúng case; ghi số lần gọi và dữ liệu được forward. 3) Thực hiện chính xác: POST /api/users/subscription/renew; Member bearer; plan and Idempotency-Key from TestData; use test-only payment fields from 01a. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: authenticated-role-policy: Actor=CHEF — caller role checked for renewal]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture values: Actor=CHEF; subscription state assigned by scenario; billing mode assigned by scenario; case input: caller role checked for renewal; request/action: POST /api/users/subscription/renew; Member bearer; plan and Idempotency-Key from TestData; use test-only payment fields from 01a |
| 8 | **Kết quả mong đợi** | Xác nhận phản hồi HTTP và trạng thái giao dịch khớp chính xác hợp đồng nguồn. Đối chiếu subscription, payment, idempotency và quyền sau gia hạn; lỗi Billing không được cấp quyền hoặc tạo session sai. Xác nhận đúng số Billing calls, payment outcome, subscription/outbox/token và cookie; không log hoặc trả credential/card data. Expected theo source/acceptance: controller currently authorizes any authenticated role; confirm allowed roles [Đối chiếu cho biến thể: authenticated-role-policy: Actor=CHEF — caller role checked for renewal] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: UsersController.RenewSubscription; UserService.RenewSubscriptionAsync; BillingServiceClient. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 73. ID-RENEW-0073 — Gia hạn gói thành viên (`/api/users/subscription/renew`) (monthly-billing-active) [Actor=ADMIN] — MONTHLY; active member; Billing enabled; key unique [ID-RENEW-0073]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 73 |
| 2 | **ID/Mã kiểm thử** | ID-RENEW-0073 |
| 3 | **Tên kiểm thử** | Gia hạn gói thành viên (`/api/users/subscription/renew`) (monthly-billing-active) [Actor=ADMIN] — MONTHLY; active member; Billing enabled; key unique [ID-RENEW-0073] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Subscription renewal' khi 'monthly-billing-active' bằng dữ liệu 'MONTHLY; active member; Billing enabled; key unique'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Actor=ADMIN; subscription state assigned by scenario; billing mode assigned by scenario |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Cấu hình Billing stub thành công/từ chối/lỗi đúng case; ghi số lần gọi và dữ liệu được forward. 3) Thực hiện chính xác: POST /api/users/subscription/renew; Member bearer; plan and Idempotency-Key from TestData; use test-only payment fields from 01a. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: monthly-billing-active: Actor=ADMIN — MONTHLY; active member; Billing enabled; key unique]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture values: Actor=ADMIN; subscription state assigned by scenario; billing mode assigned by scenario; case input: MONTHLY; active member; Billing enabled; key unique; request/action: POST /api/users/subscription/renew; Member bearer; plan and Idempotency-Key from TestData; use test-only payment fields from 01a |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 200. Đối chiếu subscription, payment, idempotency và quyền sau gia hạn; lỗi Billing không được cấp quyền hoặc tạo session sai. Xác nhận đúng số Billing calls, payment outcome, subscription/outbox/token và cookie; không log hoặc trả credential/card data. Expected theo source/acceptance: 200; amount/dates from Billing; member updated [Đối chiếu cho biến thể: monthly-billing-active: Actor=ADMIN — MONTHLY; active member; Billing enabled; key unique] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: UsersController.RenewSubscription; UserService.RenewSubscriptionAsync; BillingServiceClient. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 74. ID-RENEW-0074 — Gia hạn gói thành viên (`/api/users/subscription/renew`) (yearly-billing-active) [Actor=ADMIN] — YEARLY; active member; Billing enabled; key unique [ID-RENEW-0074]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 74 |
| 2 | **ID/Mã kiểm thử** | ID-RENEW-0074 |
| 3 | **Tên kiểm thử** | Gia hạn gói thành viên (`/api/users/subscription/renew`) (yearly-billing-active) [Actor=ADMIN] — YEARLY; active member; Billing enabled; key unique [ID-RENEW-0074] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Subscription renewal' khi 'yearly-billing-active' bằng dữ liệu 'YEARLY; active member; Billing enabled; key unique'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Actor=ADMIN; subscription state assigned by scenario; billing mode assigned by scenario |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Cấu hình Billing stub thành công/từ chối/lỗi đúng case; ghi số lần gọi và dữ liệu được forward. 3) Thực hiện chính xác: POST /api/users/subscription/renew; Member bearer; plan and Idempotency-Key from TestData; use test-only payment fields from 01a. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: yearly-billing-active: Actor=ADMIN — YEARLY; active member; Billing enabled; key unique]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture values: Actor=ADMIN; subscription state assigned by scenario; billing mode assigned by scenario; case input: YEARLY; active member; Billing enabled; key unique; request/action: POST /api/users/subscription/renew; Member bearer; plan and Idempotency-Key from TestData; use test-only payment fields from 01a |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 200. Đối chiếu subscription, payment, idempotency và quyền sau gia hạn; lỗi Billing không được cấp quyền hoặc tạo session sai. Xác nhận đúng số Billing calls, payment outcome, subscription/outbox/token và cookie; không log hoặc trả credential/card data. Expected theo source/acceptance: 200; amount 100; dates from Billing [Đối chiếu cho biến thể: yearly-billing-active: Actor=ADMIN — YEARLY; active member; Billing enabled; key unique] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: UsersController.RenewSubscription; UserService.RenewSubscriptionAsync; BillingServiceClient. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 75. ID-RENEW-0075 — Gia hạn gói thành viên (`/api/users/subscription/renew`) (annual-alias) [Actor=ADMIN] — ANNUAL; Billing enabled [ID-RENEW-0075]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 75 |
| 2 | **ID/Mã kiểm thử** | ID-RENEW-0075 |
| 3 | **Tên kiểm thử** | Gia hạn gói thành viên (`/api/users/subscription/renew`) (annual-alias) [Actor=ADMIN] — ANNUAL; Billing enabled [ID-RENEW-0075] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Subscription renewal' khi 'annual-alias' bằng dữ liệu 'ANNUAL; Billing enabled'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Actor=ADMIN; subscription state assigned by scenario; billing mode assigned by scenario |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Cấu hình Billing stub thành công/từ chối/lỗi đúng case; ghi số lần gọi và dữ liệu được forward. 3) Thực hiện chính xác: POST /api/users/subscription/renew; Member bearer; plan and Idempotency-Key from TestData; use test-only payment fields from 01a. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: annual-alias: Actor=ADMIN — ANNUAL; Billing enabled]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture values: Actor=ADMIN; subscription state assigned by scenario; billing mode assigned by scenario; case input: ANNUAL; Billing enabled; request/action: POST /api/users/subscription/renew; Member bearer; plan and Idempotency-Key from TestData; use test-only payment fields from 01a |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 200. Đối chiếu subscription, payment, idempotency và quyền sau gia hạn; lỗi Billing không được cấp quyền hoặc tạo session sai. Xác nhận đúng số Billing calls, payment outcome, subscription/outbox/token và cookie; không log hoặc trả credential/card data. Expected theo source/acceptance: 200; normalized YEARLY [Đối chiếu cho biến thể: annual-alias: Actor=ADMIN — ANNUAL; Billing enabled] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: UsersController.RenewSubscription; UserService.RenewSubscriptionAsync; BillingServiceClient. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 76. ID-RENEW-0076 — Gia hạn gói thành viên (`/api/users/subscription/renew`) (invalid-plan) [Actor=ADMIN] — WEEKLY [ID-RENEW-0076]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 76 |
| 2 | **ID/Mã kiểm thử** | ID-RENEW-0076 |
| 3 | **Tên kiểm thử** | Gia hạn gói thành viên (`/api/users/subscription/renew`) (invalid-plan) [Actor=ADMIN] — WEEKLY [ID-RENEW-0076] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Subscription renewal' khi 'invalid-plan' bằng dữ liệu 'WEEKLY'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Actor=ADMIN; subscription state assigned by scenario; billing mode assigned by scenario |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Cấu hình Billing stub thành công/từ chối/lỗi đúng case; ghi số lần gọi và dữ liệu được forward. 3) Thực hiện chính xác: POST /api/users/subscription/renew; Member bearer; plan and Idempotency-Key from TestData; use test-only payment fields from 01a. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: invalid-plan: Actor=ADMIN — WEEKLY]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture values: Actor=ADMIN; subscription state assigned by scenario; billing mode assigned by scenario; case input: WEEKLY; request/action: POST /api/users/subscription/renew; Member bearer; plan and Idempotency-Key from TestData; use test-only payment fields from 01a |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 400. Đối chiếu subscription, payment, idempotency và quyền sau gia hạn; lỗi Billing không được cấp quyền hoặc tạo session sai. Xác nhận đúng số Billing calls, payment outcome, subscription/outbox/token và cookie; không log hoặc trả credential/card data. Expected theo source/acceptance: 400/no Billing transaction [Đối chiếu cho biến thể: invalid-plan: Actor=ADMIN — WEEKLY] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: UsersController.RenewSubscription; UserService.RenewSubscriptionAsync; BillingServiceClient. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 77. ID-RENEW-0077 — Gia hạn gói thành viên (`/api/users/subscription/renew`) (missing-plan) [Actor=ADMIN] — omit PlanType [ID-RENEW-0077]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 77 |
| 2 | **ID/Mã kiểm thử** | ID-RENEW-0077 |
| 3 | **Tên kiểm thử** | Gia hạn gói thành viên (`/api/users/subscription/renew`) (missing-plan) [Actor=ADMIN] — omit PlanType [ID-RENEW-0077] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Subscription renewal' khi 'missing-plan' bằng dữ liệu 'omit PlanType'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Actor=ADMIN; subscription state assigned by scenario; billing mode assigned by scenario |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Cấu hình Billing stub thành công/từ chối/lỗi đúng case; ghi số lần gọi và dữ liệu được forward. 3) Thực hiện chính xác: POST /api/users/subscription/renew; Member bearer; plan and Idempotency-Key from TestData; use test-only payment fields from 01a. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: missing-plan: Actor=ADMIN — omit PlanType]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture values: Actor=ADMIN; subscription state assigned by scenario; billing mode assigned by scenario; case input: omit PlanType; request/action: POST /api/users/subscription/renew; Member bearer; plan and Idempotency-Key from TestData; use test-only payment fields from 01a |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 400. Đối chiếu subscription, payment, idempotency và quyền sau gia hạn; lỗi Billing không được cấp quyền hoặc tạo session sai. Xác nhận đúng số Billing calls, payment outcome, subscription/outbox/token và cookie; không log hoặc trả credential/card data. Expected theo source/acceptance: 400 model validation [Đối chiếu cho biến thể: missing-plan: Actor=ADMIN — omit PlanType] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: UsersController.RenewSubscription; UserService.RenewSubscriptionAsync; BillingServiceClient. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 78. ID-RENEW-0078 — Gia hạn gói thành viên (`/api/users/subscription/renew`) (missing-cardholder) [Actor=ADMIN] — omit CardHolderName [ID-RENEW-0078]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 78 |
| 2 | **ID/Mã kiểm thử** | ID-RENEW-0078 |
| 3 | **Tên kiểm thử** | Gia hạn gói thành viên (`/api/users/subscription/renew`) (missing-cardholder) [Actor=ADMIN] — omit CardHolderName [ID-RENEW-0078] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Subscription renewal' khi 'missing-cardholder' bằng dữ liệu 'omit CardHolderName'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Actor=ADMIN; subscription state assigned by scenario; billing mode assigned by scenario |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Cấu hình Billing stub thành công/từ chối/lỗi đúng case; ghi số lần gọi và dữ liệu được forward. 3) Thực hiện chính xác: POST /api/users/subscription/renew; Member bearer; plan and Idempotency-Key from TestData; use test-only payment fields from 01a. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: missing-cardholder: Actor=ADMIN — omit CardHolderName]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture values: Actor=ADMIN; subscription state assigned by scenario; billing mode assigned by scenario; case input: omit CardHolderName; request/action: POST /api/users/subscription/renew; Member bearer; plan and Idempotency-Key from TestData; use test-only payment fields from 01a |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 400. Đối chiếu subscription, payment, idempotency và quyền sau gia hạn; lỗi Billing không được cấp quyền hoặc tạo session sai. Xác nhận đúng số Billing calls, payment outcome, subscription/outbox/token và cookie; không log hoặc trả credential/card data. Expected theo source/acceptance: 400 model validation [Đối chiếu cho biến thể: missing-cardholder: Actor=ADMIN — omit CardHolderName] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: UsersController.RenewSubscription; UserService.RenewSubscriptionAsync; BillingServiceClient. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 79. ID-RENEW-0079 — Gia hạn gói thành viên (`/api/users/subscription/renew`) (missing-card) [Actor=ADMIN] — omit CardNumber [ID-RENEW-0079]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 79 |
| 2 | **ID/Mã kiểm thử** | ID-RENEW-0079 |
| 3 | **Tên kiểm thử** | Gia hạn gói thành viên (`/api/users/subscription/renew`) (missing-card) [Actor=ADMIN] — omit CardNumber [ID-RENEW-0079] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Subscription renewal' khi 'missing-card' bằng dữ liệu 'omit CardNumber'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Actor=ADMIN; subscription state assigned by scenario; billing mode assigned by scenario |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Cấu hình Billing stub thành công/từ chối/lỗi đúng case; ghi số lần gọi và dữ liệu được forward. 3) Thực hiện chính xác: POST /api/users/subscription/renew; Member bearer; plan and Idempotency-Key from TestData; use test-only payment fields from 01a. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: missing-card: Actor=ADMIN — omit CardNumber]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture values: Actor=ADMIN; subscription state assigned by scenario; billing mode assigned by scenario; case input: omit CardNumber; request/action: POST /api/users/subscription/renew; Member bearer; plan and Idempotency-Key from TestData; use test-only payment fields from 01a |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 400. Đối chiếu subscription, payment, idempotency và quyền sau gia hạn; lỗi Billing không được cấp quyền hoặc tạo session sai. Xác nhận đúng số Billing calls, payment outcome, subscription/outbox/token và cookie; không log hoặc trả credential/card data. Expected theo source/acceptance: 400 model validation [Đối chiếu cho biến thể: missing-card: Actor=ADMIN — omit CardNumber] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: UsersController.RenewSubscription; UserService.RenewSubscriptionAsync; BillingServiceClient. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 80. ID-RENEW-0080 — Gia hạn gói thành viên (`/api/users/subscription/renew`) (missing-expiry) [Actor=ADMIN] — omit ExpiryDate [ID-RENEW-0080]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 80 |
| 2 | **ID/Mã kiểm thử** | ID-RENEW-0080 |
| 3 | **Tên kiểm thử** | Gia hạn gói thành viên (`/api/users/subscription/renew`) (missing-expiry) [Actor=ADMIN] — omit ExpiryDate [ID-RENEW-0080] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Subscription renewal' khi 'missing-expiry' bằng dữ liệu 'omit ExpiryDate'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Actor=ADMIN; subscription state assigned by scenario; billing mode assigned by scenario |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Cấu hình Billing stub thành công/từ chối/lỗi đúng case; ghi số lần gọi và dữ liệu được forward. 3) Thực hiện chính xác: POST /api/users/subscription/renew; Member bearer; plan and Idempotency-Key from TestData; use test-only payment fields from 01a. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: missing-expiry: Actor=ADMIN — omit ExpiryDate]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture values: Actor=ADMIN; subscription state assigned by scenario; billing mode assigned by scenario; case input: omit ExpiryDate; request/action: POST /api/users/subscription/renew; Member bearer; plan and Idempotency-Key from TestData; use test-only payment fields from 01a |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 400. Đối chiếu subscription, payment, idempotency và quyền sau gia hạn; lỗi Billing không được cấp quyền hoặc tạo session sai. Xác nhận đúng số Billing calls, payment outcome, subscription/outbox/token và cookie; không log hoặc trả credential/card data. Expected theo source/acceptance: 400 model validation [Đối chiếu cho biến thể: missing-expiry: Actor=ADMIN — omit ExpiryDate] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: UsersController.RenewSubscription; UserService.RenewSubscriptionAsync; BillingServiceClient. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 81. ID-RENEW-0081 — Gia hạn gói thành viên (`/api/users/subscription/renew`) (missing-cvv) [Actor=ADMIN] — omit Cvv [ID-RENEW-0081]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 81 |
| 2 | **ID/Mã kiểm thử** | ID-RENEW-0081 |
| 3 | **Tên kiểm thử** | Gia hạn gói thành viên (`/api/users/subscription/renew`) (missing-cvv) [Actor=ADMIN] — omit Cvv [ID-RENEW-0081] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Subscription renewal' khi 'missing-cvv' bằng dữ liệu 'omit Cvv'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Actor=ADMIN; subscription state assigned by scenario; billing mode assigned by scenario |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Cấu hình Billing stub thành công/từ chối/lỗi đúng case; ghi số lần gọi và dữ liệu được forward. 3) Thực hiện chính xác: POST /api/users/subscription/renew; Member bearer; plan and Idempotency-Key from TestData; use test-only payment fields from 01a. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: missing-cvv: Actor=ADMIN — omit Cvv]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture values: Actor=ADMIN; subscription state assigned by scenario; billing mode assigned by scenario; case input: omit Cvv; request/action: POST /api/users/subscription/renew; Member bearer; plan and Idempotency-Key from TestData; use test-only payment fields from 01a |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 400. Đối chiếu subscription, payment, idempotency và quyền sau gia hạn; lỗi Billing không được cấp quyền hoặc tạo session sai. Xác nhận đúng số Billing calls, payment outcome, subscription/outbox/token và cookie; không log hoặc trả credential/card data. Expected theo source/acceptance: 400 model validation [Đối chiếu cho biến thể: missing-cvv: Actor=ADMIN — omit Cvv] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: UsersController.RenewSubscription; UserService.RenewSubscriptionAsync; BillingServiceClient. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 82. ID-RENEW-0082 — Gia hạn gói thành viên (`/api/users/subscription/renew`) (header-absent) [Actor=ADMIN] — no Idempotency-Key [ID-RENEW-0082]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 82 |
| 2 | **ID/Mã kiểm thử** | ID-RENEW-0082 |
| 3 | **Tên kiểm thử** | Gia hạn gói thành viên (`/api/users/subscription/renew`) (header-absent) [Actor=ADMIN] — no Idempotency-Key [ID-RENEW-0082] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Subscription renewal' khi 'header-absent' bằng dữ liệu 'no Idempotency-Key'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Actor=ADMIN; subscription state assigned by scenario; billing mode assigned by scenario |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Cấu hình Billing stub thành công/từ chối/lỗi đúng case; ghi số lần gọi và dữ liệu được forward. 3) Thực hiện chính xác: POST /api/users/subscription/renew; Member bearer; plan and Idempotency-Key from TestData; use test-only payment fields from 01a. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: header-absent: Actor=ADMIN — no Idempotency-Key]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture values: Actor=ADMIN; subscription state assigned by scenario; billing mode assigned by scenario; case input: no Idempotency-Key; request/action: POST /api/users/subscription/renew; Member bearer; plan and Idempotency-Key from TestData; use test-only payment fields from 01a |
| 8 | **Kết quả mong đợi** | Xác nhận phản hồi HTTP và trạng thái giao dịch khớp chính xác hợp đồng nguồn. Đối chiếu subscription, payment, idempotency và quyền sau gia hạn; lỗi Billing không được cấp quyền hoặc tạo session sai. Xác nhận đúng số Billing calls, payment outcome, subscription/outbox/token và cookie; không log hoặc trả credential/card data. Expected theo source/acceptance: source generates GUID; confirm contract says required [Đối chiếu cho biến thể: header-absent: Actor=ADMIN — no Idempotency-Key] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: UsersController.RenewSubscription; UserService.RenewSubscriptionAsync; BillingServiceClient. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 83. ID-RENEW-0083 — Gia hạn gói thành viên (`/api/users/subscription/renew`) (same-key-replay) [Actor=ADMIN] — same body and key twice [ID-RENEW-0083]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 83 |
| 2 | **ID/Mã kiểm thử** | ID-RENEW-0083 |
| 3 | **Tên kiểm thử** | Gia hạn gói thành viên (`/api/users/subscription/renew`) (same-key-replay) [Actor=ADMIN] — same body and key twice [ID-RENEW-0083] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Subscription renewal' khi 'same-key-replay' bằng dữ liệu 'same body and key twice'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Actor=ADMIN; subscription state assigned by scenario; billing mode assigned by scenario |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Cấu hình Billing stub thành công/từ chối/lỗi đúng case; ghi số lần gọi và dữ liệu được forward. 3) Thực hiện chính xác: POST /api/users/subscription/renew; Member bearer; plan and Idempotency-Key from TestData; use test-only payment fields from 01a. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: same-key-replay: Actor=ADMIN — same body and key twice]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture values: Actor=ADMIN; subscription state assigned by scenario; billing mode assigned by scenario; case input: same body and key twice; request/action: POST /api/users/subscription/renew; Member bearer; plan and Idempotency-Key from TestData; use test-only payment fields from 01a |
| 8 | **Kết quả mong đợi** | Xác nhận phản hồi HTTP và trạng thái giao dịch khớp chính xác hợp đồng nguồn. Đối chiếu subscription, payment, idempotency và quyền sau gia hạn; lỗi Billing không được cấp quyền hoặc tạo session sai. Xác nhận đúng số Billing calls, payment outcome, subscription/outbox/token và cookie; không log hoặc trả credential/card data. Expected theo source/acceptance: one logical checkout if downstream idempotency works [Đối chiếu cho biến thể: same-key-replay: Actor=ADMIN — same body and key twice] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: UsersController.RenewSubscription; UserService.RenewSubscriptionAsync; BillingServiceClient. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 84. ID-RENEW-0084 — Gia hạn gói thành viên (`/api/users/subscription/renew`) (same-key-different-plan) [Actor=ADMIN] — reuse key MONTHLY then YEARLY [ID-RENEW-0084]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 84 |
| 2 | **ID/Mã kiểm thử** | ID-RENEW-0084 |
| 3 | **Tên kiểm thử** | Gia hạn gói thành viên (`/api/users/subscription/renew`) (same-key-different-plan) [Actor=ADMIN] — reuse key MONTHLY then YEARLY [ID-RENEW-0084] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Subscription renewal' khi 'same-key-different-plan' bằng dữ liệu 'reuse key MONTHLY then YEARLY'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Actor=ADMIN; subscription state assigned by scenario; billing mode assigned by scenario |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Cấu hình Billing stub thành công/từ chối/lỗi đúng case; ghi số lần gọi và dữ liệu được forward. 3) Thực hiện chính xác: POST /api/users/subscription/renew; Member bearer; plan and Idempotency-Key from TestData; use test-only payment fields from 01a. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: same-key-different-plan: Actor=ADMIN — reuse key MONTHLY then YEARLY]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture values: Actor=ADMIN; subscription state assigned by scenario; billing mode assigned by scenario; case input: reuse key MONTHLY then YEARLY; request/action: POST /api/users/subscription/renew; Member bearer; plan and Idempotency-Key from TestData; use test-only payment fields from 01a |
| 8 | **Kết quả mong đợi** | Xác nhận phản hồi HTTP và trạng thái giao dịch khớp chính xác hợp đồng nguồn. Đối chiếu subscription, payment, idempotency và quyền sau gia hạn; lỗi Billing không được cấp quyền hoặc tạo session sai. Xác nhận đúng số Billing calls, payment outcome, subscription/outbox/token và cookie; không log hoặc trả credential/card data. Expected theo source/acceptance: Billing returns original subscription; no second charge; fingerprint gap [Đối chiếu cho biến thể: same-key-different-plan: Actor=ADMIN — reuse key MONTHLY then YEARLY] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: UsersController.RenewSubscription; UserService.RenewSubscriptionAsync; BillingServiceClient. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 85. ID-RENEW-0085 — Gia hạn gói thành viên (`/api/users/subscription/renew`) (payment-decline) [Actor=ADMIN] — Billing throws 400 decline [ID-RENEW-0085]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 85 |
| 2 | **ID/Mã kiểm thử** | ID-RENEW-0085 |
| 3 | **Tên kiểm thử** | Gia hạn gói thành viên (`/api/users/subscription/renew`) (payment-decline) [Actor=ADMIN] — Billing throws 400 decline [ID-RENEW-0085] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Subscription renewal' khi 'payment-decline' bằng dữ liệu 'Billing throws 400 decline'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Actor=ADMIN; subscription state assigned by scenario; billing mode assigned by scenario |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Cấu hình Billing stub thành công/từ chối/lỗi đúng case; ghi số lần gọi và dữ liệu được forward. 3) Thực hiện chính xác: POST /api/users/subscription/renew; Member bearer; plan and Idempotency-Key from TestData; use test-only payment fields from 01a. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: payment-decline: Actor=ADMIN — Billing throws 400 decline]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture values: Actor=ADMIN; subscription state assigned by scenario; billing mode assigned by scenario; case input: Billing throws 400 decline; request/action: POST /api/users/subscription/renew; Member bearer; plan and Idempotency-Key from TestData; use test-only payment fields from 01a |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 400. Đối chiếu subscription, payment, idempotency và quyền sau gia hạn; lỗi Billing không được cấp quyền hoặc tạo session sai. Xác nhận đúng số Billing calls, payment outcome, subscription/outbox/token và cookie; không log hoặc trả credential/card data. Expected theo source/acceptance: 400; user subscription unchanged [Đối chiếu cho biến thể: payment-decline: Actor=ADMIN — Billing throws 400 decline] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: UsersController.RenewSubscription; UserService.RenewSubscriptionAsync; BillingServiceClient. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 86. ID-RENEW-0086 — Gia hạn gói thành viên (`/api/users/subscription/renew`) (payment-timeout) [Actor=ADMIN] — Billing timeout [ID-RENEW-0086]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 86 |
| 2 | **ID/Mã kiểm thử** | ID-RENEW-0086 |
| 3 | **Tên kiểm thử** | Gia hạn gói thành viên (`/api/users/subscription/renew`) (payment-timeout) [Actor=ADMIN] — Billing timeout [ID-RENEW-0086] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Subscription renewal' khi 'payment-timeout' bằng dữ liệu 'Billing timeout'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Actor=ADMIN; subscription state assigned by scenario; billing mode assigned by scenario |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Cấu hình Billing stub thành công/từ chối/lỗi đúng case; ghi số lần gọi và dữ liệu được forward. 3) Thực hiện chính xác: POST /api/users/subscription/renew; Member bearer; plan and Idempotency-Key from TestData; use test-only payment fields from 01a. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: payment-timeout: Actor=ADMIN — Billing timeout]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture values: Actor=ADMIN; subscription state assigned by scenario; billing mode assigned by scenario; case input: Billing timeout; request/action: POST /api/users/subscription/renew; Member bearer; plan and Idempotency-Key from TestData; use test-only payment fields from 01a |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 400. Đối chiếu subscription, payment, idempotency và quyền sau gia hạn; lỗi Billing không được cấp quyền hoặc tạo session sai. Xác nhận đúng số Billing calls, payment outcome, subscription/outbox/token và cookie; không log hoặc trả credential/card data. Expected theo source/acceptance: 400 pending/error; no active update [Đối chiếu cho biến thể: payment-timeout: Actor=ADMIN — Billing timeout] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: UsersController.RenewSubscription; UserService.RenewSubscriptionAsync; BillingServiceClient. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 87. ID-RENEW-0087 — Gia hạn gói thành viên (`/api/users/subscription/renew`) (amount-overpost) [Actor=ADMIN] — extra amount=0.01 [ID-RENEW-0087]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 87 |
| 2 | **ID/Mã kiểm thử** | ID-RENEW-0087 |
| 3 | **Tên kiểm thử** | Gia hạn gói thành viên (`/api/users/subscription/renew`) (amount-overpost) [Actor=ADMIN] — extra amount=0.01 [ID-RENEW-0087] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Subscription renewal' khi 'amount-overpost' bằng dữ liệu 'extra amount=0.01'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Actor=ADMIN; subscription state assigned by scenario; billing mode assigned by scenario |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Cấu hình Billing stub thành công/từ chối/lỗi đúng case; ghi số lần gọi và dữ liệu được forward. 3) Thực hiện chính xác: POST /api/users/subscription/renew; Member bearer; plan and Idempotency-Key from TestData; use test-only payment fields from 01a. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: amount-overpost: Actor=ADMIN — extra amount=0.01]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture values: Actor=ADMIN; subscription state assigned by scenario; billing mode assigned by scenario; case input: extra amount=0.01; request/action: POST /api/users/subscription/renew; Member bearer; plan and Idempotency-Key from TestData; use test-only payment fields from 01a |
| 8 | **Kết quả mong đợi** | Xác nhận phản hồi HTTP và trạng thái giao dịch khớp chính xác hợp đồng nguồn. Đối chiếu subscription, payment, idempotency và quyền sau gia hạn; lỗi Billing không được cấp quyền hoặc tạo session sai. Xác nhận đúng số Billing calls, payment outcome, subscription/outbox/token và cookie; không log hoặc trả credential/card data. Expected theo source/acceptance: server calculates plan amount [Đối chiếu cho biến thể: amount-overpost: Actor=ADMIN — extra amount=0.01] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: UsersController.RenewSubscription; UserService.RenewSubscriptionAsync; BillingServiceClient. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 88. ID-RENEW-0088 — Gia hạn gói thành viên (`/api/users/subscription/renew`) (active-end-future) [Actor=ADMIN] — old end +10 days [ID-RENEW-0088]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 88 |
| 2 | **ID/Mã kiểm thử** | ID-RENEW-0088 |
| 3 | **Tên kiểm thử** | Gia hạn gói thành viên (`/api/users/subscription/renew`) (active-end-future) [Actor=ADMIN] — old end +10 days [ID-RENEW-0088] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Subscription renewal' khi 'active-end-future' bằng dữ liệu 'old end +10 days'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Actor=ADMIN; subscription state assigned by scenario; billing mode assigned by scenario |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Cấu hình Billing stub thành công/từ chối/lỗi đúng case; ghi số lần gọi và dữ liệu được forward. 3) Thực hiện chính xác: POST /api/users/subscription/renew; Member bearer; plan and Idempotency-Key from TestData; use test-only payment fields from 01a. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: active-end-future: Actor=ADMIN — old end +10 days]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture values: Actor=ADMIN; subscription state assigned by scenario; billing mode assigned by scenario; case input: old end +10 days; request/action: POST /api/users/subscription/renew; Member bearer; plan and Idempotency-Key from TestData; use test-only payment fields from 01a |
| 8 | **Kết quả mong đợi** | Xác nhận phản hồi HTTP và trạng thái giao dịch khớp chính xác hợp đồng nguồn. Đối chiếu subscription, payment, idempotency và quyền sau gia hạn; lỗi Billing không được cấp quyền hoặc tạo session sai. Xác nhận đúng số Billing calls, payment outcome, subscription/outbox/token và cookie; không log hoặc trả credential/card data. Expected theo source/acceptance: extension starts at old end in Billing [Đối chiếu cho biến thể: active-end-future: Actor=ADMIN — old end +10 days] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: UsersController.RenewSubscription; UserService.RenewSubscriptionAsync; BillingServiceClient. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 89. ID-RENEW-0089 — Gia hạn gói thành viên (`/api/users/subscription/renew`) (expired-end-past) [Actor=ADMIN] — end yesterday [ID-RENEW-0089]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 89 |
| 2 | **ID/Mã kiểm thử** | ID-RENEW-0089 |
| 3 | **Tên kiểm thử** | Gia hạn gói thành viên (`/api/users/subscription/renew`) (expired-end-past) [Actor=ADMIN] — end yesterday [ID-RENEW-0089] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Subscription renewal' khi 'expired-end-past' bằng dữ liệu 'end yesterday'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Actor=ADMIN; subscription state assigned by scenario; billing mode assigned by scenario |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Cấu hình Billing stub thành công/từ chối/lỗi đúng case; ghi số lần gọi và dữ liệu được forward. 3) Thực hiện chính xác: POST /api/users/subscription/renew; Member bearer; plan and Idempotency-Key from TestData; use test-only payment fields from 01a. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: expired-end-past: Actor=ADMIN — end yesterday]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture values: Actor=ADMIN; subscription state assigned by scenario; billing mode assigned by scenario; case input: end yesterday; request/action: POST /api/users/subscription/renew; Member bearer; plan and Idempotency-Key from TestData; use test-only payment fields from 01a |
| 8 | **Kết quả mong đợi** | Xác nhận phản hồi HTTP và trạng thái giao dịch khớp chính xác hợp đồng nguồn. Đối chiếu subscription, payment, idempotency và quyền sau gia hạn; lỗi Billing không được cấp quyền hoặc tạo session sai. Xác nhận đúng số Billing calls, payment outcome, subscription/outbox/token và cookie; không log hoặc trả credential/card data. Expected theo source/acceptance: new period starts now [Đối chiếu cho biến thể: expired-end-past: Actor=ADMIN — end yesterday] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: UsersController.RenewSubscription; UserService.RenewSubscriptionAsync; BillingServiceClient. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 90. ID-RENEW-0090 — Gia hạn gói thành viên (`/api/users/subscription/renew`) (no-existing-plan) [Actor=ADMIN] — subscription dates null [ID-RENEW-0090]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 90 |
| 2 | **ID/Mã kiểm thử** | ID-RENEW-0090 |
| 3 | **Tên kiểm thử** | Gia hạn gói thành viên (`/api/users/subscription/renew`) (no-existing-plan) [Actor=ADMIN] — subscription dates null [ID-RENEW-0090] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Subscription renewal' khi 'no-existing-plan' bằng dữ liệu 'subscription dates null'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Actor=ADMIN; subscription state assigned by scenario; billing mode assigned by scenario |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Cấu hình Billing stub thành công/từ chối/lỗi đúng case; ghi số lần gọi và dữ liệu được forward. 3) Thực hiện chính xác: POST /api/users/subscription/renew; Member bearer; plan and Idempotency-Key from TestData; use test-only payment fields from 01a. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: no-existing-plan: Actor=ADMIN — subscription dates null]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture values: Actor=ADMIN; subscription state assigned by scenario; billing mode assigned by scenario; case input: subscription dates null; request/action: POST /api/users/subscription/renew; Member bearer; plan and Idempotency-Key from TestData; use test-only payment fields from 01a |
| 8 | **Kết quả mong đợi** | Xác nhận phản hồi HTTP và trạng thái giao dịch khớp chính xác hợp đồng nguồn. Đối chiếu subscription, payment, idempotency và quyền sau gia hạn; lỗi Billing không được cấp quyền hoặc tạo session sai. Xác nhận đúng số Billing calls, payment outcome, subscription/outbox/token và cookie; không log hoặc trả credential/card data. Expected theo source/acceptance: new period starts now [Đối chiếu cho biến thể: no-existing-plan: Actor=ADMIN — subscription dates null] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: UsersController.RenewSubscription; UserService.RenewSubscriptionAsync; BillingServiceClient. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 91. ID-RENEW-0091 — Gia hạn gói thành viên (`/api/users/subscription/renew`) (legacy-monthly) [Actor=ADMIN] — Billing disabled; MONTHLY; valid 12-digit card [ID-RENEW-0091]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 91 |
| 2 | **ID/Mã kiểm thử** | ID-RENEW-0091 |
| 3 | **Tên kiểm thử** | Gia hạn gói thành viên (`/api/users/subscription/renew`) (legacy-monthly) [Actor=ADMIN] — Billing disabled; MONTHLY; valid 12-digit card [ID-RENEW-0091] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Subscription renewal' khi 'legacy-monthly' bằng dữ liệu 'Billing disabled; MONTHLY; valid 12-digit card'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Actor=ADMIN; subscription state assigned by scenario; billing mode assigned by scenario |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Cấu hình Billing stub thành công/từ chối/lỗi đúng case; ghi số lần gọi và dữ liệu được forward. 3) Thực hiện chính xác: POST /api/users/subscription/renew; Member bearer; plan and Idempotency-Key from TestData; use test-only payment fields from 01a. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: legacy-monthly: Actor=ADMIN — Billing disabled; MONTHLY; valid 12-digit card]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture values: Actor=ADMIN; subscription state assigned by scenario; billing mode assigned by scenario; case input: Billing disabled; MONTHLY; valid 12-digit card; request/action: POST /api/users/subscription/renew; Member bearer; plan and Idempotency-Key from TestData; use test-only payment fields from 01a |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 200. Đối chiếu subscription, payment, idempotency và quyền sau gia hạn; lỗi Billing không được cấp quyền hoặc tạo session sai. Xác nhận đúng số Billing calls, payment outcome, subscription/outbox/token và cookie; không log hoặc trả credential/card data. Expected theo source/acceptance: 200; legacy period +30 days [Đối chiếu cho biến thể: legacy-monthly: Actor=ADMIN — Billing disabled; MONTHLY; valid 12-digit card] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: UsersController.RenewSubscription; UserService.RenewSubscriptionAsync; BillingServiceClient. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 92. ID-RENEW-0092 — Gia hạn gói thành viên (`/api/users/subscription/renew`) (legacy-yearly) [Actor=ADMIN] — Billing disabled; YEARLY [ID-RENEW-0092]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 92 |
| 2 | **ID/Mã kiểm thử** | ID-RENEW-0092 |
| 3 | **Tên kiểm thử** | Gia hạn gói thành viên (`/api/users/subscription/renew`) (legacy-yearly) [Actor=ADMIN] — Billing disabled; YEARLY [ID-RENEW-0092] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Subscription renewal' khi 'legacy-yearly' bằng dữ liệu 'Billing disabled; YEARLY'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Actor=ADMIN; subscription state assigned by scenario; billing mode assigned by scenario |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Cấu hình Billing stub thành công/từ chối/lỗi đúng case; ghi số lần gọi và dữ liệu được forward. 3) Thực hiện chính xác: POST /api/users/subscription/renew; Member bearer; plan and Idempotency-Key from TestData; use test-only payment fields from 01a. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: legacy-yearly: Actor=ADMIN — Billing disabled; YEARLY]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture values: Actor=ADMIN; subscription state assigned by scenario; billing mode assigned by scenario; case input: Billing disabled; YEARLY; request/action: POST /api/users/subscription/renew; Member bearer; plan and Idempotency-Key from TestData; use test-only payment fields from 01a |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 200. Đối chiếu subscription, payment, idempotency và quyền sau gia hạn; lỗi Billing không được cấp quyền hoặc tạo session sai. Xác nhận đúng số Billing calls, payment outcome, subscription/outbox/token và cookie; không log hoặc trả credential/card data. Expected theo source/acceptance: 200; legacy period +1 calendar year [Đối chiếu cho biến thể: legacy-yearly: Actor=ADMIN — Billing disabled; YEARLY] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: UsersController.RenewSubscription; UserService.RenewSubscriptionAsync; BillingServiceClient. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 93. ID-RENEW-0093 — Gia hạn gói thành viên (`/api/users/subscription/renew`) (legacy-invalid-card-length) [Actor=ADMIN] — Billing disabled; 11-digit card [ID-RENEW-0093]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 93 |
| 2 | **ID/Mã kiểm thử** | ID-RENEW-0093 |
| 3 | **Tên kiểm thử** | Gia hạn gói thành viên (`/api/users/subscription/renew`) (legacy-invalid-card-length) [Actor=ADMIN] — Billing disabled; 11-digit card [ID-RENEW-0093] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Subscription renewal' khi 'legacy-invalid-card-length' bằng dữ liệu 'Billing disabled; 11-digit card'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Actor=ADMIN; subscription state assigned by scenario; billing mode assigned by scenario |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Cấu hình Billing stub thành công/từ chối/lỗi đúng case; ghi số lần gọi và dữ liệu được forward. 3) Thực hiện chính xác: POST /api/users/subscription/renew; Member bearer; plan and Idempotency-Key from TestData; use test-only payment fields from 01a. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: legacy-invalid-card-length: Actor=ADMIN — Billing disabled; 11-digit card]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture values: Actor=ADMIN; subscription state assigned by scenario; billing mode assigned by scenario; case input: Billing disabled; 11-digit card; request/action: POST /api/users/subscription/renew; Member bearer; plan and Idempotency-Key from TestData; use test-only payment fields from 01a |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 400. Đối chiếu subscription, payment, idempotency và quyền sau gia hạn; lỗi Billing không được cấp quyền hoặc tạo session sai. Xác nhận đúng số Billing calls, payment outcome, subscription/outbox/token và cookie; không log hoặc trả credential/card data. Expected theo source/acceptance: 400; no payment row [Đối chiếu cho biến thể: legacy-invalid-card-length: Actor=ADMIN — Billing disabled; 11-digit card] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: UsersController.RenewSubscription; UserService.RenewSubscriptionAsync; BillingServiceClient. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 94. ID-RENEW-0094 — Gia hạn gói thành viên (`/api/users/subscription/renew`) (legacy-expired-card) [Actor=ADMIN] — Billing disabled; expired card date [ID-RENEW-0094]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 94 |
| 2 | **ID/Mã kiểm thử** | ID-RENEW-0094 |
| 3 | **Tên kiểm thử** | Gia hạn gói thành viên (`/api/users/subscription/renew`) (legacy-expired-card) [Actor=ADMIN] — Billing disabled; expired card date [ID-RENEW-0094] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Subscription renewal' khi 'legacy-expired-card' bằng dữ liệu 'Billing disabled; expired card date'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Actor=ADMIN; subscription state assigned by scenario; billing mode assigned by scenario |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Cấu hình Billing stub thành công/từ chối/lỗi đúng case; ghi số lần gọi và dữ liệu được forward. 3) Thực hiện chính xác: POST /api/users/subscription/renew; Member bearer; plan and Idempotency-Key from TestData; use test-only payment fields from 01a. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: legacy-expired-card: Actor=ADMIN — Billing disabled; expired card date]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture values: Actor=ADMIN; subscription state assigned by scenario; billing mode assigned by scenario; case input: Billing disabled; expired card date; request/action: POST /api/users/subscription/renew; Member bearer; plan and Idempotency-Key from TestData; use test-only payment fields from 01a |
| 8 | **Kết quả mong đợi** | Xác nhận phản hồi HTTP và trạng thái giao dịch khớp chính xác hợp đồng nguồn. Đối chiếu subscription, payment, idempotency và quyền sau gia hạn; lỗi Billing không được cấp quyền hoặc tạo session sai. Xác nhận đúng số Billing calls, payment outcome, subscription/outbox/token và cookie; không log hoặc trả credential/card data. Expected theo source/acceptance: legacy path currently does not validate expiry; record gap [Đối chiếu cho biến thể: legacy-expired-card: Actor=ADMIN — Billing disabled; expired card date] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: UsersController.RenewSubscription; UserService.RenewSubscriptionAsync; BillingServiceClient. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 95. ID-RENEW-0095 — Gia hạn gói thành viên (`/api/users/subscription/renew`) (new-plan-does-not-match-user) [Actor=ADMIN] — M0 monthly becomes annual [ID-RENEW-0095]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 95 |
| 2 | **ID/Mã kiểm thử** | ID-RENEW-0095 |
| 3 | **Tên kiểm thử** | Gia hạn gói thành viên (`/api/users/subscription/renew`) (new-plan-does-not-match-user) [Actor=ADMIN] — M0 monthly becomes annual [ID-RENEW-0095] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Subscription renewal' khi 'new-plan-does-not-match-user' bằng dữ liệu 'M0 monthly becomes annual'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Actor=ADMIN; subscription state assigned by scenario; billing mode assigned by scenario |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Cấu hình Billing stub thành công/từ chối/lỗi đúng case; ghi số lần gọi và dữ liệu được forward. 3) Thực hiện chính xác: POST /api/users/subscription/renew; Member bearer; plan and Idempotency-Key from TestData; use test-only payment fields from 01a. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: new-plan-does-not-match-user: Actor=ADMIN — M0 monthly becomes annual]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture values: Actor=ADMIN; subscription state assigned by scenario; billing mode assigned by scenario; case input: M0 monthly becomes annual; request/action: POST /api/users/subscription/renew; Member bearer; plan and Idempotency-Key from TestData; use test-only payment fields from 01a |
| 8 | **Kết quả mong đợi** | Xác nhận phản hồi HTTP và trạng thái giao dịch khớp chính xác hợp đồng nguồn. Đối chiếu subscription, payment, idempotency và quyền sau gia hạn; lỗi Billing không được cấp quyền hoặc tạo session sai. Xác nhận đúng số Billing calls, payment outcome, subscription/outbox/token và cookie; không log hoặc trả credential/card data. Expected theo source/acceptance: server uses request plan; old end policy verified [Đối chiếu cho biến thể: new-plan-does-not-match-user: Actor=ADMIN — M0 monthly becomes annual] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: UsersController.RenewSubscription; UserService.RenewSubscriptionAsync; BillingServiceClient. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 96. ID-RENEW-0096 — Gia hạn gói thành viên (`/api/users/subscription/renew`) (authenticated-role-policy) [Actor=ADMIN] — caller role checked for renewal [ID-RENEW-0096]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 96 |
| 2 | **ID/Mã kiểm thử** | ID-RENEW-0096 |
| 3 | **Tên kiểm thử** | Gia hạn gói thành viên (`/api/users/subscription/renew`) (authenticated-role-policy) [Actor=ADMIN] — caller role checked for renewal [ID-RENEW-0096] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Subscription renewal' khi 'authenticated-role-policy' bằng dữ liệu 'caller role checked for renewal'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Actor=ADMIN; subscription state assigned by scenario; billing mode assigned by scenario |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Cấu hình Billing stub thành công/từ chối/lỗi đúng case; ghi số lần gọi và dữ liệu được forward. 3) Thực hiện chính xác: POST /api/users/subscription/renew; Member bearer; plan and Idempotency-Key from TestData; use test-only payment fields from 01a. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: authenticated-role-policy: Actor=ADMIN — caller role checked for renewal]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture values: Actor=ADMIN; subscription state assigned by scenario; billing mode assigned by scenario; case input: caller role checked for renewal; request/action: POST /api/users/subscription/renew; Member bearer; plan and Idempotency-Key from TestData; use test-only payment fields from 01a |
| 8 | **Kết quả mong đợi** | Xác nhận phản hồi HTTP và trạng thái giao dịch khớp chính xác hợp đồng nguồn. Đối chiếu subscription, payment, idempotency và quyền sau gia hạn; lỗi Billing không được cấp quyền hoặc tạo session sai. Xác nhận đúng số Billing calls, payment outcome, subscription/outbox/token và cookie; không log hoặc trả credential/card data. Expected theo source/acceptance: controller currently authorizes any authenticated role; confirm allowed roles [Đối chiếu cho biến thể: authenticated-role-policy: Actor=ADMIN — caller role checked for renewal] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: UsersController.RenewSubscription; UserService.RenewSubscriptionAsync; BillingServiceClient. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 97. ID-RENEW-0097 — Gia hạn gói thành viên (`/api/users/subscription/renew`) (monthly-billing-active) [Actor=MEMBER_OTHER] — MONTHLY; active member; Billing enabled; key unique [ID-RENEW-0097]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 97 |
| 2 | **ID/Mã kiểm thử** | ID-RENEW-0097 |
| 3 | **Tên kiểm thử** | Gia hạn gói thành viên (`/api/users/subscription/renew`) (monthly-billing-active) [Actor=MEMBER_OTHER] — MONTHLY; active member; Billing enabled; key unique [ID-RENEW-0097] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Subscription renewal' khi 'monthly-billing-active' bằng dữ liệu 'MONTHLY; active member; Billing enabled; key unique'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Actor=MEMBER_OTHER; subscription state assigned by scenario; billing mode assigned by scenario |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Cấu hình Billing stub thành công/từ chối/lỗi đúng case; ghi số lần gọi và dữ liệu được forward. 3) Thực hiện chính xác: POST /api/users/subscription/renew; Member bearer; plan and Idempotency-Key from TestData; use test-only payment fields from 01a. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: monthly-billing-active: Actor=MEMBER_OTHER — MONTHLY; active member; Billing enabled; key unique]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture values: Actor=MEMBER_OTHER; subscription state assigned by scenario; billing mode assigned by scenario; case input: MONTHLY; active member; Billing enabled; key unique; request/action: POST /api/users/subscription/renew; Member bearer; plan and Idempotency-Key from TestData; use test-only payment fields from 01a |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 200. Đối chiếu subscription, payment, idempotency và quyền sau gia hạn; lỗi Billing không được cấp quyền hoặc tạo session sai. Xác nhận đúng số Billing calls, payment outcome, subscription/outbox/token và cookie; không log hoặc trả credential/card data. Expected theo source/acceptance: 200; amount/dates from Billing; member updated [Đối chiếu cho biến thể: monthly-billing-active: Actor=MEMBER_OTHER — MONTHLY; active member; Billing enabled; key unique] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: UsersController.RenewSubscription; UserService.RenewSubscriptionAsync; BillingServiceClient. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 98. ID-RENEW-0098 — Gia hạn gói thành viên (`/api/users/subscription/renew`) (yearly-billing-active) [Actor=MEMBER_OTHER] — YEARLY; active member; Billing enabled; key unique [ID-RENEW-0098]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 98 |
| 2 | **ID/Mã kiểm thử** | ID-RENEW-0098 |
| 3 | **Tên kiểm thử** | Gia hạn gói thành viên (`/api/users/subscription/renew`) (yearly-billing-active) [Actor=MEMBER_OTHER] — YEARLY; active member; Billing enabled; key unique [ID-RENEW-0098] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Subscription renewal' khi 'yearly-billing-active' bằng dữ liệu 'YEARLY; active member; Billing enabled; key unique'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Actor=MEMBER_OTHER; subscription state assigned by scenario; billing mode assigned by scenario |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Cấu hình Billing stub thành công/từ chối/lỗi đúng case; ghi số lần gọi và dữ liệu được forward. 3) Thực hiện chính xác: POST /api/users/subscription/renew; Member bearer; plan and Idempotency-Key from TestData; use test-only payment fields from 01a. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: yearly-billing-active: Actor=MEMBER_OTHER — YEARLY; active member; Billing enabled; key unique]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture values: Actor=MEMBER_OTHER; subscription state assigned by scenario; billing mode assigned by scenario; case input: YEARLY; active member; Billing enabled; key unique; request/action: POST /api/users/subscription/renew; Member bearer; plan and Idempotency-Key from TestData; use test-only payment fields from 01a |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 200. Đối chiếu subscription, payment, idempotency và quyền sau gia hạn; lỗi Billing không được cấp quyền hoặc tạo session sai. Xác nhận đúng số Billing calls, payment outcome, subscription/outbox/token và cookie; không log hoặc trả credential/card data. Expected theo source/acceptance: 200; amount 100; dates from Billing [Đối chiếu cho biến thể: yearly-billing-active: Actor=MEMBER_OTHER — YEARLY; active member; Billing enabled; key unique] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: UsersController.RenewSubscription; UserService.RenewSubscriptionAsync; BillingServiceClient. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 99. ID-RENEW-0099 — Gia hạn gói thành viên (`/api/users/subscription/renew`) (annual-alias) [Actor=MEMBER_OTHER] — ANNUAL; Billing enabled [ID-RENEW-0099]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 99 |
| 2 | **ID/Mã kiểm thử** | ID-RENEW-0099 |
| 3 | **Tên kiểm thử** | Gia hạn gói thành viên (`/api/users/subscription/renew`) (annual-alias) [Actor=MEMBER_OTHER] — ANNUAL; Billing enabled [ID-RENEW-0099] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Subscription renewal' khi 'annual-alias' bằng dữ liệu 'ANNUAL; Billing enabled'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Actor=MEMBER_OTHER; subscription state assigned by scenario; billing mode assigned by scenario |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Cấu hình Billing stub thành công/từ chối/lỗi đúng case; ghi số lần gọi và dữ liệu được forward. 3) Thực hiện chính xác: POST /api/users/subscription/renew; Member bearer; plan and Idempotency-Key from TestData; use test-only payment fields from 01a. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: annual-alias: Actor=MEMBER_OTHER — ANNUAL; Billing enabled]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture values: Actor=MEMBER_OTHER; subscription state assigned by scenario; billing mode assigned by scenario; case input: ANNUAL; Billing enabled; request/action: POST /api/users/subscription/renew; Member bearer; plan and Idempotency-Key from TestData; use test-only payment fields from 01a |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 200. Đối chiếu subscription, payment, idempotency và quyền sau gia hạn; lỗi Billing không được cấp quyền hoặc tạo session sai. Xác nhận đúng số Billing calls, payment outcome, subscription/outbox/token và cookie; không log hoặc trả credential/card data. Expected theo source/acceptance: 200; normalized YEARLY [Đối chiếu cho biến thể: annual-alias: Actor=MEMBER_OTHER — ANNUAL; Billing enabled] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: UsersController.RenewSubscription; UserService.RenewSubscriptionAsync; BillingServiceClient. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 100. ID-RENEW-0100 — Gia hạn gói thành viên (`/api/users/subscription/renew`) (invalid-plan) [Actor=MEMBER_OTHER] — WEEKLY [ID-RENEW-0100]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 100 |
| 2 | **ID/Mã kiểm thử** | ID-RENEW-0100 |
| 3 | **Tên kiểm thử** | Gia hạn gói thành viên (`/api/users/subscription/renew`) (invalid-plan) [Actor=MEMBER_OTHER] — WEEKLY [ID-RENEW-0100] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Subscription renewal' khi 'invalid-plan' bằng dữ liệu 'WEEKLY'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Actor=MEMBER_OTHER; subscription state assigned by scenario; billing mode assigned by scenario |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Cấu hình Billing stub thành công/từ chối/lỗi đúng case; ghi số lần gọi và dữ liệu được forward. 3) Thực hiện chính xác: POST /api/users/subscription/renew; Member bearer; plan and Idempotency-Key from TestData; use test-only payment fields from 01a. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: invalid-plan: Actor=MEMBER_OTHER — WEEKLY]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture values: Actor=MEMBER_OTHER; subscription state assigned by scenario; billing mode assigned by scenario; case input: WEEKLY; request/action: POST /api/users/subscription/renew; Member bearer; plan and Idempotency-Key from TestData; use test-only payment fields from 01a |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 400. Đối chiếu subscription, payment, idempotency và quyền sau gia hạn; lỗi Billing không được cấp quyền hoặc tạo session sai. Xác nhận đúng số Billing calls, payment outcome, subscription/outbox/token và cookie; không log hoặc trả credential/card data. Expected theo source/acceptance: 400/no Billing transaction [Đối chiếu cho biến thể: invalid-plan: Actor=MEMBER_OTHER — WEEKLY] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: UsersController.RenewSubscription; UserService.RenewSubscriptionAsync; BillingServiceClient. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 101. ID-RENEW-0101 — Gia hạn gói thành viên (`/api/users/subscription/renew`) (missing-plan) [Actor=MEMBER_OTHER] — omit PlanType [ID-RENEW-0101]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 101 |
| 2 | **ID/Mã kiểm thử** | ID-RENEW-0101 |
| 3 | **Tên kiểm thử** | Gia hạn gói thành viên (`/api/users/subscription/renew`) (missing-plan) [Actor=MEMBER_OTHER] — omit PlanType [ID-RENEW-0101] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Subscription renewal' khi 'missing-plan' bằng dữ liệu 'omit PlanType'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Actor=MEMBER_OTHER; subscription state assigned by scenario; billing mode assigned by scenario |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Cấu hình Billing stub thành công/từ chối/lỗi đúng case; ghi số lần gọi và dữ liệu được forward. 3) Thực hiện chính xác: POST /api/users/subscription/renew; Member bearer; plan and Idempotency-Key from TestData; use test-only payment fields from 01a. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: missing-plan: Actor=MEMBER_OTHER — omit PlanType]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture values: Actor=MEMBER_OTHER; subscription state assigned by scenario; billing mode assigned by scenario; case input: omit PlanType; request/action: POST /api/users/subscription/renew; Member bearer; plan and Idempotency-Key from TestData; use test-only payment fields from 01a |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 400. Đối chiếu subscription, payment, idempotency và quyền sau gia hạn; lỗi Billing không được cấp quyền hoặc tạo session sai. Xác nhận đúng số Billing calls, payment outcome, subscription/outbox/token và cookie; không log hoặc trả credential/card data. Expected theo source/acceptance: 400 model validation [Đối chiếu cho biến thể: missing-plan: Actor=MEMBER_OTHER — omit PlanType] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: UsersController.RenewSubscription; UserService.RenewSubscriptionAsync; BillingServiceClient. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 102. ID-RENEW-0102 — Gia hạn gói thành viên (`/api/users/subscription/renew`) (missing-cardholder) [Actor=MEMBER_OTHER] — omit CardHolderName [ID-RENEW-0102]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 102 |
| 2 | **ID/Mã kiểm thử** | ID-RENEW-0102 |
| 3 | **Tên kiểm thử** | Gia hạn gói thành viên (`/api/users/subscription/renew`) (missing-cardholder) [Actor=MEMBER_OTHER] — omit CardHolderName [ID-RENEW-0102] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Subscription renewal' khi 'missing-cardholder' bằng dữ liệu 'omit CardHolderName'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Actor=MEMBER_OTHER; subscription state assigned by scenario; billing mode assigned by scenario |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Cấu hình Billing stub thành công/từ chối/lỗi đúng case; ghi số lần gọi và dữ liệu được forward. 3) Thực hiện chính xác: POST /api/users/subscription/renew; Member bearer; plan and Idempotency-Key from TestData; use test-only payment fields from 01a. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: missing-cardholder: Actor=MEMBER_OTHER — omit CardHolderName]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture values: Actor=MEMBER_OTHER; subscription state assigned by scenario; billing mode assigned by scenario; case input: omit CardHolderName; request/action: POST /api/users/subscription/renew; Member bearer; plan and Idempotency-Key from TestData; use test-only payment fields from 01a |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 400. Đối chiếu subscription, payment, idempotency và quyền sau gia hạn; lỗi Billing không được cấp quyền hoặc tạo session sai. Xác nhận đúng số Billing calls, payment outcome, subscription/outbox/token và cookie; không log hoặc trả credential/card data. Expected theo source/acceptance: 400 model validation [Đối chiếu cho biến thể: missing-cardholder: Actor=MEMBER_OTHER — omit CardHolderName] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: UsersController.RenewSubscription; UserService.RenewSubscriptionAsync; BillingServiceClient. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 103. ID-RENEW-0103 — Gia hạn gói thành viên (`/api/users/subscription/renew`) (missing-card) [Actor=MEMBER_OTHER] — omit CardNumber [ID-RENEW-0103]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 103 |
| 2 | **ID/Mã kiểm thử** | ID-RENEW-0103 |
| 3 | **Tên kiểm thử** | Gia hạn gói thành viên (`/api/users/subscription/renew`) (missing-card) [Actor=MEMBER_OTHER] — omit CardNumber [ID-RENEW-0103] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Subscription renewal' khi 'missing-card' bằng dữ liệu 'omit CardNumber'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Actor=MEMBER_OTHER; subscription state assigned by scenario; billing mode assigned by scenario |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Cấu hình Billing stub thành công/từ chối/lỗi đúng case; ghi số lần gọi và dữ liệu được forward. 3) Thực hiện chính xác: POST /api/users/subscription/renew; Member bearer; plan and Idempotency-Key from TestData; use test-only payment fields from 01a. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: missing-card: Actor=MEMBER_OTHER — omit CardNumber]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture values: Actor=MEMBER_OTHER; subscription state assigned by scenario; billing mode assigned by scenario; case input: omit CardNumber; request/action: POST /api/users/subscription/renew; Member bearer; plan and Idempotency-Key from TestData; use test-only payment fields from 01a |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 400. Đối chiếu subscription, payment, idempotency và quyền sau gia hạn; lỗi Billing không được cấp quyền hoặc tạo session sai. Xác nhận đúng số Billing calls, payment outcome, subscription/outbox/token và cookie; không log hoặc trả credential/card data. Expected theo source/acceptance: 400 model validation [Đối chiếu cho biến thể: missing-card: Actor=MEMBER_OTHER — omit CardNumber] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: UsersController.RenewSubscription; UserService.RenewSubscriptionAsync; BillingServiceClient. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 104. ID-RENEW-0104 — Gia hạn gói thành viên (`/api/users/subscription/renew`) (missing-expiry) [Actor=MEMBER_OTHER] — omit ExpiryDate [ID-RENEW-0104]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 104 |
| 2 | **ID/Mã kiểm thử** | ID-RENEW-0104 |
| 3 | **Tên kiểm thử** | Gia hạn gói thành viên (`/api/users/subscription/renew`) (missing-expiry) [Actor=MEMBER_OTHER] — omit ExpiryDate [ID-RENEW-0104] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Subscription renewal' khi 'missing-expiry' bằng dữ liệu 'omit ExpiryDate'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Actor=MEMBER_OTHER; subscription state assigned by scenario; billing mode assigned by scenario |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Cấu hình Billing stub thành công/từ chối/lỗi đúng case; ghi số lần gọi và dữ liệu được forward. 3) Thực hiện chính xác: POST /api/users/subscription/renew; Member bearer; plan and Idempotency-Key from TestData; use test-only payment fields from 01a. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: missing-expiry: Actor=MEMBER_OTHER — omit ExpiryDate]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture values: Actor=MEMBER_OTHER; subscription state assigned by scenario; billing mode assigned by scenario; case input: omit ExpiryDate; request/action: POST /api/users/subscription/renew; Member bearer; plan and Idempotency-Key from TestData; use test-only payment fields from 01a |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 400. Đối chiếu subscription, payment, idempotency và quyền sau gia hạn; lỗi Billing không được cấp quyền hoặc tạo session sai. Xác nhận đúng số Billing calls, payment outcome, subscription/outbox/token và cookie; không log hoặc trả credential/card data. Expected theo source/acceptance: 400 model validation [Đối chiếu cho biến thể: missing-expiry: Actor=MEMBER_OTHER — omit ExpiryDate] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: UsersController.RenewSubscription; UserService.RenewSubscriptionAsync; BillingServiceClient. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 105. ID-RENEW-0105 — Gia hạn gói thành viên (`/api/users/subscription/renew`) (missing-cvv) [Actor=MEMBER_OTHER] — omit Cvv [ID-RENEW-0105]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 105 |
| 2 | **ID/Mã kiểm thử** | ID-RENEW-0105 |
| 3 | **Tên kiểm thử** | Gia hạn gói thành viên (`/api/users/subscription/renew`) (missing-cvv) [Actor=MEMBER_OTHER] — omit Cvv [ID-RENEW-0105] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Subscription renewal' khi 'missing-cvv' bằng dữ liệu 'omit Cvv'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Actor=MEMBER_OTHER; subscription state assigned by scenario; billing mode assigned by scenario |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Cấu hình Billing stub thành công/từ chối/lỗi đúng case; ghi số lần gọi và dữ liệu được forward. 3) Thực hiện chính xác: POST /api/users/subscription/renew; Member bearer; plan and Idempotency-Key from TestData; use test-only payment fields from 01a. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: missing-cvv: Actor=MEMBER_OTHER — omit Cvv]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture values: Actor=MEMBER_OTHER; subscription state assigned by scenario; billing mode assigned by scenario; case input: omit Cvv; request/action: POST /api/users/subscription/renew; Member bearer; plan and Idempotency-Key from TestData; use test-only payment fields from 01a |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 400. Đối chiếu subscription, payment, idempotency và quyền sau gia hạn; lỗi Billing không được cấp quyền hoặc tạo session sai. Xác nhận đúng số Billing calls, payment outcome, subscription/outbox/token và cookie; không log hoặc trả credential/card data. Expected theo source/acceptance: 400 model validation [Đối chiếu cho biến thể: missing-cvv: Actor=MEMBER_OTHER — omit Cvv] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: UsersController.RenewSubscription; UserService.RenewSubscriptionAsync; BillingServiceClient. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 106. ID-RENEW-0106 — Gia hạn gói thành viên (`/api/users/subscription/renew`) (header-absent) [Actor=MEMBER_OTHER] — no Idempotency-Key [ID-RENEW-0106]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 106 |
| 2 | **ID/Mã kiểm thử** | ID-RENEW-0106 |
| 3 | **Tên kiểm thử** | Gia hạn gói thành viên (`/api/users/subscription/renew`) (header-absent) [Actor=MEMBER_OTHER] — no Idempotency-Key [ID-RENEW-0106] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Subscription renewal' khi 'header-absent' bằng dữ liệu 'no Idempotency-Key'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Actor=MEMBER_OTHER; subscription state assigned by scenario; billing mode assigned by scenario |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Cấu hình Billing stub thành công/từ chối/lỗi đúng case; ghi số lần gọi và dữ liệu được forward. 3) Thực hiện chính xác: POST /api/users/subscription/renew; Member bearer; plan and Idempotency-Key from TestData; use test-only payment fields from 01a. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: header-absent: Actor=MEMBER_OTHER — no Idempotency-Key]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture values: Actor=MEMBER_OTHER; subscription state assigned by scenario; billing mode assigned by scenario; case input: no Idempotency-Key; request/action: POST /api/users/subscription/renew; Member bearer; plan and Idempotency-Key from TestData; use test-only payment fields from 01a |
| 8 | **Kết quả mong đợi** | Xác nhận phản hồi HTTP và trạng thái giao dịch khớp chính xác hợp đồng nguồn. Đối chiếu subscription, payment, idempotency và quyền sau gia hạn; lỗi Billing không được cấp quyền hoặc tạo session sai. Xác nhận đúng số Billing calls, payment outcome, subscription/outbox/token và cookie; không log hoặc trả credential/card data. Expected theo source/acceptance: source generates GUID; confirm contract says required [Đối chiếu cho biến thể: header-absent: Actor=MEMBER_OTHER — no Idempotency-Key] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: UsersController.RenewSubscription; UserService.RenewSubscriptionAsync; BillingServiceClient. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 107. ID-RENEW-0107 — Gia hạn gói thành viên (`/api/users/subscription/renew`) (same-key-replay) [Actor=MEMBER_OTHER] — same body and key twice [ID-RENEW-0107]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 107 |
| 2 | **ID/Mã kiểm thử** | ID-RENEW-0107 |
| 3 | **Tên kiểm thử** | Gia hạn gói thành viên (`/api/users/subscription/renew`) (same-key-replay) [Actor=MEMBER_OTHER] — same body and key twice [ID-RENEW-0107] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Subscription renewal' khi 'same-key-replay' bằng dữ liệu 'same body and key twice'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Actor=MEMBER_OTHER; subscription state assigned by scenario; billing mode assigned by scenario |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Cấu hình Billing stub thành công/từ chối/lỗi đúng case; ghi số lần gọi và dữ liệu được forward. 3) Thực hiện chính xác: POST /api/users/subscription/renew; Member bearer; plan and Idempotency-Key from TestData; use test-only payment fields from 01a. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: same-key-replay: Actor=MEMBER_OTHER — same body and key twice]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture values: Actor=MEMBER_OTHER; subscription state assigned by scenario; billing mode assigned by scenario; case input: same body and key twice; request/action: POST /api/users/subscription/renew; Member bearer; plan and Idempotency-Key from TestData; use test-only payment fields from 01a |
| 8 | **Kết quả mong đợi** | Xác nhận phản hồi HTTP và trạng thái giao dịch khớp chính xác hợp đồng nguồn. Đối chiếu subscription, payment, idempotency và quyền sau gia hạn; lỗi Billing không được cấp quyền hoặc tạo session sai. Xác nhận đúng số Billing calls, payment outcome, subscription/outbox/token và cookie; không log hoặc trả credential/card data. Expected theo source/acceptance: one logical checkout if downstream idempotency works [Đối chiếu cho biến thể: same-key-replay: Actor=MEMBER_OTHER — same body and key twice] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: UsersController.RenewSubscription; UserService.RenewSubscriptionAsync; BillingServiceClient. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 108. ID-RENEW-0108 — Gia hạn gói thành viên (`/api/users/subscription/renew`) (same-key-different-plan) [Actor=MEMBER_OTHER] — reuse key MONTHLY then YEARLY [ID-RENEW-0108]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 108 |
| 2 | **ID/Mã kiểm thử** | ID-RENEW-0108 |
| 3 | **Tên kiểm thử** | Gia hạn gói thành viên (`/api/users/subscription/renew`) (same-key-different-plan) [Actor=MEMBER_OTHER] — reuse key MONTHLY then YEARLY [ID-RENEW-0108] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Subscription renewal' khi 'same-key-different-plan' bằng dữ liệu 'reuse key MONTHLY then YEARLY'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Actor=MEMBER_OTHER; subscription state assigned by scenario; billing mode assigned by scenario |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Cấu hình Billing stub thành công/từ chối/lỗi đúng case; ghi số lần gọi và dữ liệu được forward. 3) Thực hiện chính xác: POST /api/users/subscription/renew; Member bearer; plan and Idempotency-Key from TestData; use test-only payment fields from 01a. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: same-key-different-plan: Actor=MEMBER_OTHER — reuse key MONTHLY then YEARLY]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture values: Actor=MEMBER_OTHER; subscription state assigned by scenario; billing mode assigned by scenario; case input: reuse key MONTHLY then YEARLY; request/action: POST /api/users/subscription/renew; Member bearer; plan and Idempotency-Key from TestData; use test-only payment fields from 01a |
| 8 | **Kết quả mong đợi** | Xác nhận phản hồi HTTP và trạng thái giao dịch khớp chính xác hợp đồng nguồn. Đối chiếu subscription, payment, idempotency và quyền sau gia hạn; lỗi Billing không được cấp quyền hoặc tạo session sai. Xác nhận đúng số Billing calls, payment outcome, subscription/outbox/token và cookie; không log hoặc trả credential/card data. Expected theo source/acceptance: Billing returns original subscription; no second charge; fingerprint gap [Đối chiếu cho biến thể: same-key-different-plan: Actor=MEMBER_OTHER — reuse key MONTHLY then YEARLY] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: UsersController.RenewSubscription; UserService.RenewSubscriptionAsync; BillingServiceClient. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 109. ID-RENEW-0109 — Gia hạn gói thành viên (`/api/users/subscription/renew`) (payment-decline) [Actor=MEMBER_OTHER] — Billing throws 400 decline [ID-RENEW-0109]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 109 |
| 2 | **ID/Mã kiểm thử** | ID-RENEW-0109 |
| 3 | **Tên kiểm thử** | Gia hạn gói thành viên (`/api/users/subscription/renew`) (payment-decline) [Actor=MEMBER_OTHER] — Billing throws 400 decline [ID-RENEW-0109] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Subscription renewal' khi 'payment-decline' bằng dữ liệu 'Billing throws 400 decline'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Actor=MEMBER_OTHER; subscription state assigned by scenario; billing mode assigned by scenario |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Cấu hình Billing stub thành công/từ chối/lỗi đúng case; ghi số lần gọi và dữ liệu được forward. 3) Thực hiện chính xác: POST /api/users/subscription/renew; Member bearer; plan and Idempotency-Key from TestData; use test-only payment fields from 01a. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: payment-decline: Actor=MEMBER_OTHER — Billing throws 400 decline]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture values: Actor=MEMBER_OTHER; subscription state assigned by scenario; billing mode assigned by scenario; case input: Billing throws 400 decline; request/action: POST /api/users/subscription/renew; Member bearer; plan and Idempotency-Key from TestData; use test-only payment fields from 01a |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 400. Đối chiếu subscription, payment, idempotency và quyền sau gia hạn; lỗi Billing không được cấp quyền hoặc tạo session sai. Xác nhận đúng số Billing calls, payment outcome, subscription/outbox/token và cookie; không log hoặc trả credential/card data. Expected theo source/acceptance: 400; user subscription unchanged [Đối chiếu cho biến thể: payment-decline: Actor=MEMBER_OTHER — Billing throws 400 decline] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: UsersController.RenewSubscription; UserService.RenewSubscriptionAsync; BillingServiceClient. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 110. ID-RENEW-0110 — Gia hạn gói thành viên (`/api/users/subscription/renew`) (payment-timeout) [Actor=MEMBER_OTHER] — Billing timeout [ID-RENEW-0110]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 110 |
| 2 | **ID/Mã kiểm thử** | ID-RENEW-0110 |
| 3 | **Tên kiểm thử** | Gia hạn gói thành viên (`/api/users/subscription/renew`) (payment-timeout) [Actor=MEMBER_OTHER] — Billing timeout [ID-RENEW-0110] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Subscription renewal' khi 'payment-timeout' bằng dữ liệu 'Billing timeout'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Actor=MEMBER_OTHER; subscription state assigned by scenario; billing mode assigned by scenario |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Cấu hình Billing stub thành công/từ chối/lỗi đúng case; ghi số lần gọi và dữ liệu được forward. 3) Thực hiện chính xác: POST /api/users/subscription/renew; Member bearer; plan and Idempotency-Key from TestData; use test-only payment fields from 01a. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: payment-timeout: Actor=MEMBER_OTHER — Billing timeout]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture values: Actor=MEMBER_OTHER; subscription state assigned by scenario; billing mode assigned by scenario; case input: Billing timeout; request/action: POST /api/users/subscription/renew; Member bearer; plan and Idempotency-Key from TestData; use test-only payment fields from 01a |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 400. Đối chiếu subscription, payment, idempotency và quyền sau gia hạn; lỗi Billing không được cấp quyền hoặc tạo session sai. Xác nhận đúng số Billing calls, payment outcome, subscription/outbox/token và cookie; không log hoặc trả credential/card data. Expected theo source/acceptance: 400 pending/error; no active update [Đối chiếu cho biến thể: payment-timeout: Actor=MEMBER_OTHER — Billing timeout] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: UsersController.RenewSubscription; UserService.RenewSubscriptionAsync; BillingServiceClient. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 111. ID-RENEW-0111 — Gia hạn gói thành viên (`/api/users/subscription/renew`) (amount-overpost) [Actor=MEMBER_OTHER] — extra amount=0.01 [ID-RENEW-0111]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 111 |
| 2 | **ID/Mã kiểm thử** | ID-RENEW-0111 |
| 3 | **Tên kiểm thử** | Gia hạn gói thành viên (`/api/users/subscription/renew`) (amount-overpost) [Actor=MEMBER_OTHER] — extra amount=0.01 [ID-RENEW-0111] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Subscription renewal' khi 'amount-overpost' bằng dữ liệu 'extra amount=0.01'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Actor=MEMBER_OTHER; subscription state assigned by scenario; billing mode assigned by scenario |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Cấu hình Billing stub thành công/từ chối/lỗi đúng case; ghi số lần gọi và dữ liệu được forward. 3) Thực hiện chính xác: POST /api/users/subscription/renew; Member bearer; plan and Idempotency-Key from TestData; use test-only payment fields from 01a. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: amount-overpost: Actor=MEMBER_OTHER — extra amount=0.01]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture values: Actor=MEMBER_OTHER; subscription state assigned by scenario; billing mode assigned by scenario; case input: extra amount=0.01; request/action: POST /api/users/subscription/renew; Member bearer; plan and Idempotency-Key from TestData; use test-only payment fields from 01a |
| 8 | **Kết quả mong đợi** | Xác nhận phản hồi HTTP và trạng thái giao dịch khớp chính xác hợp đồng nguồn. Đối chiếu subscription, payment, idempotency và quyền sau gia hạn; lỗi Billing không được cấp quyền hoặc tạo session sai. Xác nhận đúng số Billing calls, payment outcome, subscription/outbox/token và cookie; không log hoặc trả credential/card data. Expected theo source/acceptance: server calculates plan amount [Đối chiếu cho biến thể: amount-overpost: Actor=MEMBER_OTHER — extra amount=0.01] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: UsersController.RenewSubscription; UserService.RenewSubscriptionAsync; BillingServiceClient. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 112. ID-RENEW-0112 — Gia hạn gói thành viên (`/api/users/subscription/renew`) (active-end-future) [Actor=MEMBER_OTHER] — old end +10 days [ID-RENEW-0112]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 112 |
| 2 | **ID/Mã kiểm thử** | ID-RENEW-0112 |
| 3 | **Tên kiểm thử** | Gia hạn gói thành viên (`/api/users/subscription/renew`) (active-end-future) [Actor=MEMBER_OTHER] — old end +10 days [ID-RENEW-0112] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Subscription renewal' khi 'active-end-future' bằng dữ liệu 'old end +10 days'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Actor=MEMBER_OTHER; subscription state assigned by scenario; billing mode assigned by scenario |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Cấu hình Billing stub thành công/từ chối/lỗi đúng case; ghi số lần gọi và dữ liệu được forward. 3) Thực hiện chính xác: POST /api/users/subscription/renew; Member bearer; plan and Idempotency-Key from TestData; use test-only payment fields from 01a. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: active-end-future: Actor=MEMBER_OTHER — old end +10 days]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture values: Actor=MEMBER_OTHER; subscription state assigned by scenario; billing mode assigned by scenario; case input: old end +10 days; request/action: POST /api/users/subscription/renew; Member bearer; plan and Idempotency-Key from TestData; use test-only payment fields from 01a |
| 8 | **Kết quả mong đợi** | Xác nhận phản hồi HTTP và trạng thái giao dịch khớp chính xác hợp đồng nguồn. Đối chiếu subscription, payment, idempotency và quyền sau gia hạn; lỗi Billing không được cấp quyền hoặc tạo session sai. Xác nhận đúng số Billing calls, payment outcome, subscription/outbox/token và cookie; không log hoặc trả credential/card data. Expected theo source/acceptance: extension starts at old end in Billing [Đối chiếu cho biến thể: active-end-future: Actor=MEMBER_OTHER — old end +10 days] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: UsersController.RenewSubscription; UserService.RenewSubscriptionAsync; BillingServiceClient. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 113. ID-RENEW-0113 — Gia hạn gói thành viên (`/api/users/subscription/renew`) (expired-end-past) [Actor=MEMBER_OTHER] — end yesterday [ID-RENEW-0113]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 113 |
| 2 | **ID/Mã kiểm thử** | ID-RENEW-0113 |
| 3 | **Tên kiểm thử** | Gia hạn gói thành viên (`/api/users/subscription/renew`) (expired-end-past) [Actor=MEMBER_OTHER] — end yesterday [ID-RENEW-0113] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Subscription renewal' khi 'expired-end-past' bằng dữ liệu 'end yesterday'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Actor=MEMBER_OTHER; subscription state assigned by scenario; billing mode assigned by scenario |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Cấu hình Billing stub thành công/từ chối/lỗi đúng case; ghi số lần gọi và dữ liệu được forward. 3) Thực hiện chính xác: POST /api/users/subscription/renew; Member bearer; plan and Idempotency-Key from TestData; use test-only payment fields from 01a. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: expired-end-past: Actor=MEMBER_OTHER — end yesterday]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture values: Actor=MEMBER_OTHER; subscription state assigned by scenario; billing mode assigned by scenario; case input: end yesterday; request/action: POST /api/users/subscription/renew; Member bearer; plan and Idempotency-Key from TestData; use test-only payment fields from 01a |
| 8 | **Kết quả mong đợi** | Xác nhận phản hồi HTTP và trạng thái giao dịch khớp chính xác hợp đồng nguồn. Đối chiếu subscription, payment, idempotency và quyền sau gia hạn; lỗi Billing không được cấp quyền hoặc tạo session sai. Xác nhận đúng số Billing calls, payment outcome, subscription/outbox/token và cookie; không log hoặc trả credential/card data. Expected theo source/acceptance: new period starts now [Đối chiếu cho biến thể: expired-end-past: Actor=MEMBER_OTHER — end yesterday] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: UsersController.RenewSubscription; UserService.RenewSubscriptionAsync; BillingServiceClient. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 114. ID-RENEW-0114 — Gia hạn gói thành viên (`/api/users/subscription/renew`) (no-existing-plan) [Actor=MEMBER_OTHER] — subscription dates null [ID-RENEW-0114]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 114 |
| 2 | **ID/Mã kiểm thử** | ID-RENEW-0114 |
| 3 | **Tên kiểm thử** | Gia hạn gói thành viên (`/api/users/subscription/renew`) (no-existing-plan) [Actor=MEMBER_OTHER] — subscription dates null [ID-RENEW-0114] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Subscription renewal' khi 'no-existing-plan' bằng dữ liệu 'subscription dates null'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Actor=MEMBER_OTHER; subscription state assigned by scenario; billing mode assigned by scenario |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Cấu hình Billing stub thành công/từ chối/lỗi đúng case; ghi số lần gọi và dữ liệu được forward. 3) Thực hiện chính xác: POST /api/users/subscription/renew; Member bearer; plan and Idempotency-Key from TestData; use test-only payment fields from 01a. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: no-existing-plan: Actor=MEMBER_OTHER — subscription dates null]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture values: Actor=MEMBER_OTHER; subscription state assigned by scenario; billing mode assigned by scenario; case input: subscription dates null; request/action: POST /api/users/subscription/renew; Member bearer; plan and Idempotency-Key from TestData; use test-only payment fields from 01a |
| 8 | **Kết quả mong đợi** | Xác nhận phản hồi HTTP và trạng thái giao dịch khớp chính xác hợp đồng nguồn. Đối chiếu subscription, payment, idempotency và quyền sau gia hạn; lỗi Billing không được cấp quyền hoặc tạo session sai. Xác nhận đúng số Billing calls, payment outcome, subscription/outbox/token và cookie; không log hoặc trả credential/card data. Expected theo source/acceptance: new period starts now [Đối chiếu cho biến thể: no-existing-plan: Actor=MEMBER_OTHER — subscription dates null] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: UsersController.RenewSubscription; UserService.RenewSubscriptionAsync; BillingServiceClient. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 115. ID-RENEW-0115 — Gia hạn gói thành viên (`/api/users/subscription/renew`) (legacy-monthly) [Actor=MEMBER_OTHER] — Billing disabled; MONTHLY; valid 12-digit card [ID-RENEW-0115]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 115 |
| 2 | **ID/Mã kiểm thử** | ID-RENEW-0115 |
| 3 | **Tên kiểm thử** | Gia hạn gói thành viên (`/api/users/subscription/renew`) (legacy-monthly) [Actor=MEMBER_OTHER] — Billing disabled; MONTHLY; valid 12-digit card [ID-RENEW-0115] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Subscription renewal' khi 'legacy-monthly' bằng dữ liệu 'Billing disabled; MONTHLY; valid 12-digit card'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Actor=MEMBER_OTHER; subscription state assigned by scenario; billing mode assigned by scenario |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Cấu hình Billing stub thành công/từ chối/lỗi đúng case; ghi số lần gọi và dữ liệu được forward. 3) Thực hiện chính xác: POST /api/users/subscription/renew; Member bearer; plan and Idempotency-Key from TestData; use test-only payment fields from 01a. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: legacy-monthly: Actor=MEMBER_OTHER — Billing disabled; MONTHLY; valid 12-digit card]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture values: Actor=MEMBER_OTHER; subscription state assigned by scenario; billing mode assigned by scenario; case input: Billing disabled; MONTHLY; valid 12-digit card; request/action: POST /api/users/subscription/renew; Member bearer; plan and Idempotency-Key from TestData; use test-only payment fields from 01a |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 200. Đối chiếu subscription, payment, idempotency và quyền sau gia hạn; lỗi Billing không được cấp quyền hoặc tạo session sai. Xác nhận đúng số Billing calls, payment outcome, subscription/outbox/token và cookie; không log hoặc trả credential/card data. Expected theo source/acceptance: 200; legacy period +30 days [Đối chiếu cho biến thể: legacy-monthly: Actor=MEMBER_OTHER — Billing disabled; MONTHLY; valid 12-digit card] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: UsersController.RenewSubscription; UserService.RenewSubscriptionAsync; BillingServiceClient. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 116. ID-RENEW-0116 — Gia hạn gói thành viên (`/api/users/subscription/renew`) (legacy-yearly) [Actor=MEMBER_OTHER] — Billing disabled; YEARLY [ID-RENEW-0116]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 116 |
| 2 | **ID/Mã kiểm thử** | ID-RENEW-0116 |
| 3 | **Tên kiểm thử** | Gia hạn gói thành viên (`/api/users/subscription/renew`) (legacy-yearly) [Actor=MEMBER_OTHER] — Billing disabled; YEARLY [ID-RENEW-0116] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Subscription renewal' khi 'legacy-yearly' bằng dữ liệu 'Billing disabled; YEARLY'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Actor=MEMBER_OTHER; subscription state assigned by scenario; billing mode assigned by scenario |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Cấu hình Billing stub thành công/từ chối/lỗi đúng case; ghi số lần gọi và dữ liệu được forward. 3) Thực hiện chính xác: POST /api/users/subscription/renew; Member bearer; plan and Idempotency-Key from TestData; use test-only payment fields from 01a. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: legacy-yearly: Actor=MEMBER_OTHER — Billing disabled; YEARLY]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture values: Actor=MEMBER_OTHER; subscription state assigned by scenario; billing mode assigned by scenario; case input: Billing disabled; YEARLY; request/action: POST /api/users/subscription/renew; Member bearer; plan and Idempotency-Key from TestData; use test-only payment fields from 01a |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 200. Đối chiếu subscription, payment, idempotency và quyền sau gia hạn; lỗi Billing không được cấp quyền hoặc tạo session sai. Xác nhận đúng số Billing calls, payment outcome, subscription/outbox/token và cookie; không log hoặc trả credential/card data. Expected theo source/acceptance: 200; legacy period +1 calendar year [Đối chiếu cho biến thể: legacy-yearly: Actor=MEMBER_OTHER — Billing disabled; YEARLY] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: UsersController.RenewSubscription; UserService.RenewSubscriptionAsync; BillingServiceClient. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 117. ID-RENEW-0117 — Gia hạn gói thành viên (`/api/users/subscription/renew`) (legacy-invalid-card-length) [Actor=MEMBER_OTHER] — Billing disabled; 11-digit card [ID-RENEW-0117]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 117 |
| 2 | **ID/Mã kiểm thử** | ID-RENEW-0117 |
| 3 | **Tên kiểm thử** | Gia hạn gói thành viên (`/api/users/subscription/renew`) (legacy-invalid-card-length) [Actor=MEMBER_OTHER] — Billing disabled; 11-digit card [ID-RENEW-0117] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Subscription renewal' khi 'legacy-invalid-card-length' bằng dữ liệu 'Billing disabled; 11-digit card'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Actor=MEMBER_OTHER; subscription state assigned by scenario; billing mode assigned by scenario |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Cấu hình Billing stub thành công/từ chối/lỗi đúng case; ghi số lần gọi và dữ liệu được forward. 3) Thực hiện chính xác: POST /api/users/subscription/renew; Member bearer; plan and Idempotency-Key from TestData; use test-only payment fields from 01a. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: legacy-invalid-card-length: Actor=MEMBER_OTHER — Billing disabled; 11-digit card]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture values: Actor=MEMBER_OTHER; subscription state assigned by scenario; billing mode assigned by scenario; case input: Billing disabled; 11-digit card; request/action: POST /api/users/subscription/renew; Member bearer; plan and Idempotency-Key from TestData; use test-only payment fields from 01a |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 400. Đối chiếu subscription, payment, idempotency và quyền sau gia hạn; lỗi Billing không được cấp quyền hoặc tạo session sai. Xác nhận đúng số Billing calls, payment outcome, subscription/outbox/token và cookie; không log hoặc trả credential/card data. Expected theo source/acceptance: 400; no payment row [Đối chiếu cho biến thể: legacy-invalid-card-length: Actor=MEMBER_OTHER — Billing disabled; 11-digit card] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: UsersController.RenewSubscription; UserService.RenewSubscriptionAsync; BillingServiceClient. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 118. ID-RENEW-0118 — Gia hạn gói thành viên (`/api/users/subscription/renew`) (legacy-expired-card) [Actor=MEMBER_OTHER] — Billing disabled; expired card date [ID-RENEW-0118]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 118 |
| 2 | **ID/Mã kiểm thử** | ID-RENEW-0118 |
| 3 | **Tên kiểm thử** | Gia hạn gói thành viên (`/api/users/subscription/renew`) (legacy-expired-card) [Actor=MEMBER_OTHER] — Billing disabled; expired card date [ID-RENEW-0118] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Subscription renewal' khi 'legacy-expired-card' bằng dữ liệu 'Billing disabled; expired card date'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Actor=MEMBER_OTHER; subscription state assigned by scenario; billing mode assigned by scenario |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Cấu hình Billing stub thành công/từ chối/lỗi đúng case; ghi số lần gọi và dữ liệu được forward. 3) Thực hiện chính xác: POST /api/users/subscription/renew; Member bearer; plan and Idempotency-Key from TestData; use test-only payment fields from 01a. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: legacy-expired-card: Actor=MEMBER_OTHER — Billing disabled; expired card date]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture values: Actor=MEMBER_OTHER; subscription state assigned by scenario; billing mode assigned by scenario; case input: Billing disabled; expired card date; request/action: POST /api/users/subscription/renew; Member bearer; plan and Idempotency-Key from TestData; use test-only payment fields from 01a |
| 8 | **Kết quả mong đợi** | Xác nhận phản hồi HTTP và trạng thái giao dịch khớp chính xác hợp đồng nguồn. Đối chiếu subscription, payment, idempotency và quyền sau gia hạn; lỗi Billing không được cấp quyền hoặc tạo session sai. Xác nhận đúng số Billing calls, payment outcome, subscription/outbox/token và cookie; không log hoặc trả credential/card data. Expected theo source/acceptance: legacy path currently does not validate expiry; record gap [Đối chiếu cho biến thể: legacy-expired-card: Actor=MEMBER_OTHER — Billing disabled; expired card date] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: UsersController.RenewSubscription; UserService.RenewSubscriptionAsync; BillingServiceClient. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 119. ID-RENEW-0119 — Gia hạn gói thành viên (`/api/users/subscription/renew`) (new-plan-does-not-match-user) [Actor=MEMBER_OTHER] — M0 monthly becomes annual [ID-RENEW-0119]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 119 |
| 2 | **ID/Mã kiểm thử** | ID-RENEW-0119 |
| 3 | **Tên kiểm thử** | Gia hạn gói thành viên (`/api/users/subscription/renew`) (new-plan-does-not-match-user) [Actor=MEMBER_OTHER] — M0 monthly becomes annual [ID-RENEW-0119] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Subscription renewal' khi 'new-plan-does-not-match-user' bằng dữ liệu 'M0 monthly becomes annual'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Actor=MEMBER_OTHER; subscription state assigned by scenario; billing mode assigned by scenario |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Cấu hình Billing stub thành công/từ chối/lỗi đúng case; ghi số lần gọi và dữ liệu được forward. 3) Thực hiện chính xác: POST /api/users/subscription/renew; Member bearer; plan and Idempotency-Key from TestData; use test-only payment fields from 01a. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: new-plan-does-not-match-user: Actor=MEMBER_OTHER — M0 monthly becomes annual]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture values: Actor=MEMBER_OTHER; subscription state assigned by scenario; billing mode assigned by scenario; case input: M0 monthly becomes annual; request/action: POST /api/users/subscription/renew; Member bearer; plan and Idempotency-Key from TestData; use test-only payment fields from 01a |
| 8 | **Kết quả mong đợi** | Xác nhận phản hồi HTTP và trạng thái giao dịch khớp chính xác hợp đồng nguồn. Đối chiếu subscription, payment, idempotency và quyền sau gia hạn; lỗi Billing không được cấp quyền hoặc tạo session sai. Xác nhận đúng số Billing calls, payment outcome, subscription/outbox/token và cookie; không log hoặc trả credential/card data. Expected theo source/acceptance: server uses request plan; old end policy verified [Đối chiếu cho biến thể: new-plan-does-not-match-user: Actor=MEMBER_OTHER — M0 monthly becomes annual] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: UsersController.RenewSubscription; UserService.RenewSubscriptionAsync; BillingServiceClient. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 120. ID-RENEW-0120 — Gia hạn gói thành viên (`/api/users/subscription/renew`) (authenticated-role-policy) [Actor=MEMBER_OTHER] — caller role checked for renewal [ID-RENEW-0120]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 120 |
| 2 | **ID/Mã kiểm thử** | ID-RENEW-0120 |
| 3 | **Tên kiểm thử** | Gia hạn gói thành viên (`/api/users/subscription/renew`) (authenticated-role-policy) [Actor=MEMBER_OTHER] — caller role checked for renewal [ID-RENEW-0120] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Subscription renewal' khi 'authenticated-role-policy' bằng dữ liệu 'caller role checked for renewal'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Actor=MEMBER_OTHER; subscription state assigned by scenario; billing mode assigned by scenario |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Cấu hình Billing stub thành công/từ chối/lỗi đúng case; ghi số lần gọi và dữ liệu được forward. 3) Thực hiện chính xác: POST /api/users/subscription/renew; Member bearer; plan and Idempotency-Key from TestData; use test-only payment fields from 01a. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: authenticated-role-policy: Actor=MEMBER_OTHER — caller role checked for renewal]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture values: Actor=MEMBER_OTHER; subscription state assigned by scenario; billing mode assigned by scenario; case input: caller role checked for renewal; request/action: POST /api/users/subscription/renew; Member bearer; plan and Idempotency-Key from TestData; use test-only payment fields from 01a |
| 8 | **Kết quả mong đợi** | Xác nhận phản hồi HTTP và trạng thái giao dịch khớp chính xác hợp đồng nguồn. Đối chiếu subscription, payment, idempotency và quyền sau gia hạn; lỗi Billing không được cấp quyền hoặc tạo session sai. Xác nhận đúng số Billing calls, payment outcome, subscription/outbox/token và cookie; không log hoặc trả credential/card data. Expected theo source/acceptance: controller currently authorizes any authenticated role; confirm allowed roles [Đối chiếu cho biến thể: authenticated-role-policy: Actor=MEMBER_OTHER — caller role checked for renewal] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: UsersController.RenewSubscription; UserService.RenewSubscriptionAsync; BillingServiceClient. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |
