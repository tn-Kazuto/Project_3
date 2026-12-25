# ID-TOKEN — Refresh token, rotation, logout

- **Service / Thư mục:** `01-identity` — Identity - Auth - Users (backend)
- **Mã nguồn đối chiếu:** `backend/`
- **Tổng số test case:** **180** (`Critical`: 140 · `Major`: 40 · `Minor`: 0)
- **Trạng thái thực thi:** Tất cả `Untested` — giữ trống `Kết quả thực tế`, `Người thực hiện`, `Ngày thực hiện` cho đến khi QA thực thi trên bản build mục tiêu.

## Danh sách nhanh

| STT | ID/Mã kiểm thử | Tên kiểm thử | Mức độ ưu tiên | Đánh giá |
|---:|---|---|---|---|
| 1 | `ID-TOKEN-0001` | Vòng đời Refresh/Revoke Token [Actor M1 · stored token state=active-valid] — operation=refresh; transport=cookie-only; cookie takes precedence over body [ID-TOKEN-0001] | Critical | Untested |
| 2 | `ID-TOKEN-0002` | Vòng đời Refresh/Revoke Token [Actor M1 · stored token state=active-valid] — operation=refresh; transport=body-only; cookie takes precedence over body [ID-TOKEN-0002] | Critical | Untested |
| 3 | `ID-TOKEN-0003` | Vòng đời Refresh/Revoke Token [Actor M1 · stored token state=active-valid] — operation=refresh; transport=invalid-cookie-plus-valid-body; cookie takes precedence over body [ID-TOKEN-0003] | Critical | Untested |
| 4 | `ID-TOKEN-0004` | Vòng đời Refresh/Revoke Token [Actor M1 · stored token state=active-valid] — operation=refresh; transport=no-token; cookie takes precedence over body [ID-TOKEN-0004] | Critical | Untested |
| 5 | `ID-TOKEN-0005` | Vòng đời Refresh/Revoke Token [Actor M1 · stored token state=active-valid] — operation=revoke; transport=cookie-only; cookie takes precedence over body [ID-TOKEN-0005] | Critical | Untested |
| 6 | `ID-TOKEN-0006` | Vòng đời Refresh/Revoke Token [Actor M1 · stored token state=active-valid] — operation=revoke; transport=body-only; cookie takes precedence over body [ID-TOKEN-0006] | Critical | Untested |
| 7 | `ID-TOKEN-0007` | Vòng đời Refresh/Revoke Token [Actor M1 · stored token state=active-valid] — operation=revoke; transport=invalid-cookie-plus-valid-body; cookie takes precedence over body [ID-TOKEN-0007] | Critical | Untested |
| 8 | `ID-TOKEN-0008` | Vòng đời Refresh/Revoke Token [Actor M1 · stored token state=active-valid] — operation=revoke; transport=no-token; cookie takes precedence over body [ID-TOKEN-0008] | Critical | Untested |
| 9 | `ID-TOKEN-0009` | Vòng đời Refresh/Revoke Token [Actor M1 · stored token state=active-valid] — operation=logout; transport=cookie-only; cookie takes precedence over body [ID-TOKEN-0009] | Critical | Untested |
| 10 | `ID-TOKEN-0010` | Vòng đời Refresh/Revoke Token [Actor M1 · stored token state=active-valid] — operation=logout; transport=body-only; cookie takes precedence over body [ID-TOKEN-0010] | Critical | Untested |
| 11 | `ID-TOKEN-0011` | Vòng đời Refresh/Revoke Token [Actor M1 · stored token state=active-valid] — operation=logout; transport=invalid-cookie-plus-valid-body; cookie takes precedence over body [ID-TOKEN-0011] | Critical | Untested |
| 12 | `ID-TOKEN-0012` | Vòng đời Refresh/Revoke Token [Actor M1 · stored token state=active-valid] — operation=logout; transport=no-token; cookie takes precedence over body [ID-TOKEN-0012] | Critical | Untested |
| 13 | `ID-TOKEN-0013` | Vòng đời Refresh/Revoke Token [Actor M1 · stored token state=expired] — operation=refresh; transport=cookie-only; cookie takes precedence over body [ID-TOKEN-0013] | Critical | Untested |
| 14 | `ID-TOKEN-0014` | Vòng đời Refresh/Revoke Token [Actor M1 · stored token state=expired] — operation=refresh; transport=body-only; cookie takes precedence over body [ID-TOKEN-0014] | Critical | Untested |
| 15 | `ID-TOKEN-0015` | Vòng đời Refresh/Revoke Token [Actor M1 · stored token state=expired] — operation=refresh; transport=invalid-cookie-plus-valid-body; cookie takes precedence over body [ID-TOKEN-0015] | Critical | Untested |
| 16 | `ID-TOKEN-0016` | Vòng đời Refresh/Revoke Token [Actor M1 · stored token state=expired] — operation=refresh; transport=no-token; cookie takes precedence over body [ID-TOKEN-0016] | Critical | Untested |
| 17 | `ID-TOKEN-0017` | Vòng đời Refresh/Revoke Token [Actor M1 · stored token state=expired] — operation=revoke; transport=cookie-only; cookie takes precedence over body [ID-TOKEN-0017] | Critical | Untested |
| 18 | `ID-TOKEN-0018` | Vòng đời Refresh/Revoke Token [Actor M1 · stored token state=expired] — operation=revoke; transport=body-only; cookie takes precedence over body [ID-TOKEN-0018] | Critical | Untested |
| 19 | `ID-TOKEN-0019` | Vòng đời Refresh/Revoke Token [Actor M1 · stored token state=expired] — operation=revoke; transport=invalid-cookie-plus-valid-body; cookie takes precedence over body [ID-TOKEN-0019] | Critical | Untested |
| 20 | `ID-TOKEN-0020` | Vòng đời Refresh/Revoke Token [Actor M1 · stored token state=expired] — operation=revoke; transport=no-token; cookie takes precedence over body [ID-TOKEN-0020] | Critical | Untested |
| 21 | `ID-TOKEN-0021` | Vòng đời Refresh/Revoke Token [Actor M1 · stored token state=expired] — operation=logout; transport=cookie-only; cookie takes precedence over body [ID-TOKEN-0021] | Critical | Untested |
| 22 | `ID-TOKEN-0022` | Vòng đời Refresh/Revoke Token [Actor M1 · stored token state=expired] — operation=logout; transport=body-only; cookie takes precedence over body [ID-TOKEN-0022] | Critical | Untested |
| 23 | `ID-TOKEN-0023` | Vòng đời Refresh/Revoke Token [Actor M1 · stored token state=expired] — operation=logout; transport=invalid-cookie-plus-valid-body; cookie takes precedence over body [ID-TOKEN-0023] | Critical | Untested |
| 24 | `ID-TOKEN-0024` | Vòng đời Refresh/Revoke Token [Actor M1 · stored token state=expired] — operation=logout; transport=no-token; cookie takes precedence over body [ID-TOKEN-0024] | Critical | Untested |
| 25 | `ID-TOKEN-0025` | Vòng đời Refresh/Revoke Token [Actor M1 · stored token state=revoked] — operation=refresh; transport=cookie-only; cookie takes precedence over body [ID-TOKEN-0025] | Critical | Untested |
| 26 | `ID-TOKEN-0026` | Vòng đời Refresh/Revoke Token [Actor M1 · stored token state=revoked] — operation=refresh; transport=body-only; cookie takes precedence over body [ID-TOKEN-0026] | Critical | Untested |
| 27 | `ID-TOKEN-0027` | Vòng đời Refresh/Revoke Token [Actor M1 · stored token state=revoked] — operation=refresh; transport=invalid-cookie-plus-valid-body; cookie takes precedence over body [ID-TOKEN-0027] | Critical | Untested |
| 28 | `ID-TOKEN-0028` | Vòng đời Refresh/Revoke Token [Actor M1 · stored token state=revoked] — operation=refresh; transport=no-token; cookie takes precedence over body [ID-TOKEN-0028] | Critical | Untested |
| 29 | `ID-TOKEN-0029` | Vòng đời Refresh/Revoke Token [Actor M1 · stored token state=revoked] — operation=revoke; transport=cookie-only; cookie takes precedence over body [ID-TOKEN-0029] | Critical | Untested |
| 30 | `ID-TOKEN-0030` | Vòng đời Refresh/Revoke Token [Actor M1 · stored token state=revoked] — operation=revoke; transport=body-only; cookie takes precedence over body [ID-TOKEN-0030] | Critical | Untested |
| 31 | `ID-TOKEN-0031` | Vòng đời Refresh/Revoke Token [Actor M1 · stored token state=revoked] — operation=revoke; transport=invalid-cookie-plus-valid-body; cookie takes precedence over body [ID-TOKEN-0031] | Critical | Untested |
| 32 | `ID-TOKEN-0032` | Vòng đời Refresh/Revoke Token [Actor M1 · stored token state=revoked] — operation=revoke; transport=no-token; cookie takes precedence over body [ID-TOKEN-0032] | Critical | Untested |
| 33 | `ID-TOKEN-0033` | Vòng đời Refresh/Revoke Token [Actor M1 · stored token state=revoked] — operation=logout; transport=cookie-only; cookie takes precedence over body [ID-TOKEN-0033] | Critical | Untested |
| 34 | `ID-TOKEN-0034` | Vòng đời Refresh/Revoke Token [Actor M1 · stored token state=revoked] — operation=logout; transport=body-only; cookie takes precedence over body [ID-TOKEN-0034] | Critical | Untested |
| 35 | `ID-TOKEN-0035` | Vòng đời Refresh/Revoke Token [Actor M1 · stored token state=revoked] — operation=logout; transport=invalid-cookie-plus-valid-body; cookie takes precedence over body [ID-TOKEN-0035] | Critical | Untested |
| 36 | `ID-TOKEN-0036` | Vòng đời Refresh/Revoke Token [Actor M1 · stored token state=revoked] — operation=logout; transport=no-token; cookie takes precedence over body [ID-TOKEN-0036] | Critical | Untested |
| 37 | `ID-TOKEN-0037` | Vòng đời Refresh/Revoke Token [Actor M1 · stored token state=unknown] — operation=refresh; transport=cookie-only; cookie takes precedence over body [ID-TOKEN-0037] | Critical | Untested |
| 38 | `ID-TOKEN-0038` | Vòng đời Refresh/Revoke Token [Actor M1 · stored token state=unknown] — operation=refresh; transport=body-only; cookie takes precedence over body [ID-TOKEN-0038] | Critical | Untested |
| 39 | `ID-TOKEN-0039` | Vòng đời Refresh/Revoke Token [Actor M1 · stored token state=unknown] — operation=refresh; transport=invalid-cookie-plus-valid-body; cookie takes precedence over body [ID-TOKEN-0039] | Critical | Untested |
| 40 | `ID-TOKEN-0040` | Vòng đời Refresh/Revoke Token [Actor M1 · stored token state=unknown] — operation=refresh; transport=no-token; cookie takes precedence over body [ID-TOKEN-0040] | Critical | Untested |
| 41 | `ID-TOKEN-0041` | Vòng đời Refresh/Revoke Token [Actor M1 · stored token state=unknown] — operation=revoke; transport=cookie-only; cookie takes precedence over body [ID-TOKEN-0041] | Critical | Untested |
| 42 | `ID-TOKEN-0042` | Vòng đời Refresh/Revoke Token [Actor M1 · stored token state=unknown] — operation=revoke; transport=body-only; cookie takes precedence over body [ID-TOKEN-0042] | Critical | Untested |
| 43 | `ID-TOKEN-0043` | Vòng đời Refresh/Revoke Token [Actor M1 · stored token state=unknown] — operation=revoke; transport=invalid-cookie-plus-valid-body; cookie takes precedence over body [ID-TOKEN-0043] | Critical | Untested |
| 44 | `ID-TOKEN-0044` | Vòng đời Refresh/Revoke Token [Actor M1 · stored token state=unknown] — operation=revoke; transport=no-token; cookie takes precedence over body [ID-TOKEN-0044] | Critical | Untested |
| 45 | `ID-TOKEN-0045` | Vòng đời Refresh/Revoke Token [Actor M1 · stored token state=unknown] — operation=logout; transport=cookie-only; cookie takes precedence over body [ID-TOKEN-0045] | Critical | Untested |
| 46 | `ID-TOKEN-0046` | Vòng đời Refresh/Revoke Token [Actor M1 · stored token state=unknown] — operation=logout; transport=body-only; cookie takes precedence over body [ID-TOKEN-0046] | Critical | Untested |
| 47 | `ID-TOKEN-0047` | Vòng đời Refresh/Revoke Token [Actor M1 · stored token state=unknown] — operation=logout; transport=invalid-cookie-plus-valid-body; cookie takes precedence over body [ID-TOKEN-0047] | Critical | Untested |
| 48 | `ID-TOKEN-0048` | Vòng đời Refresh/Revoke Token [Actor M1 · stored token state=unknown] — operation=logout; transport=no-token; cookie takes precedence over body [ID-TOKEN-0048] | Critical | Untested |
| 49 | `ID-TOKEN-0049` | Vòng đời Refresh/Revoke Token [Actor M1 · stored token state=missing] — operation=refresh; transport=cookie-only; cookie takes precedence over body [ID-TOKEN-0049] | Critical | Untested |
| 50 | `ID-TOKEN-0050` | Vòng đời Refresh/Revoke Token [Actor M1 · stored token state=missing] — operation=refresh; transport=body-only; cookie takes precedence over body [ID-TOKEN-0050] | Critical | Untested |
| 51 | `ID-TOKEN-0051` | Vòng đời Refresh/Revoke Token [Actor M1 · stored token state=missing] — operation=refresh; transport=invalid-cookie-plus-valid-body; cookie takes precedence over body [ID-TOKEN-0051] | Critical | Untested |
| 52 | `ID-TOKEN-0052` | Vòng đời Refresh/Revoke Token [Actor M1 · stored token state=missing] — operation=refresh; transport=no-token; cookie takes precedence over body [ID-TOKEN-0052] | Critical | Untested |
| 53 | `ID-TOKEN-0053` | Vòng đời Refresh/Revoke Token [Actor M1 · stored token state=missing] — operation=revoke; transport=cookie-only; cookie takes precedence over body [ID-TOKEN-0053] | Critical | Untested |
| 54 | `ID-TOKEN-0054` | Vòng đời Refresh/Revoke Token [Actor M1 · stored token state=missing] — operation=revoke; transport=body-only; cookie takes precedence over body [ID-TOKEN-0054] | Critical | Untested |
| 55 | `ID-TOKEN-0055` | Vòng đời Refresh/Revoke Token [Actor M1 · stored token state=missing] — operation=revoke; transport=invalid-cookie-plus-valid-body; cookie takes precedence over body [ID-TOKEN-0055] | Critical | Untested |
| 56 | `ID-TOKEN-0056` | Vòng đời Refresh/Revoke Token [Actor M1 · stored token state=missing] — operation=revoke; transport=no-token; cookie takes precedence over body [ID-TOKEN-0056] | Critical | Untested |
| 57 | `ID-TOKEN-0057` | Vòng đời Refresh/Revoke Token [Actor M1 · stored token state=missing] — operation=logout; transport=cookie-only; cookie takes precedence over body [ID-TOKEN-0057] | Critical | Untested |
| 58 | `ID-TOKEN-0058` | Vòng đời Refresh/Revoke Token [Actor M1 · stored token state=missing] — operation=logout; transport=body-only; cookie takes precedence over body [ID-TOKEN-0058] | Critical | Untested |
| 59 | `ID-TOKEN-0059` | Vòng đời Refresh/Revoke Token [Actor M1 · stored token state=missing] — operation=logout; transport=invalid-cookie-plus-valid-body; cookie takes precedence over body [ID-TOKEN-0059] | Critical | Untested |
| 60 | `ID-TOKEN-0060` | Vòng đời Refresh/Revoke Token [Actor M1 · stored token state=missing] — operation=logout; transport=no-token; cookie takes precedence over body [ID-TOKEN-0060] | Critical | Untested |
| 61 | `ID-TOKEN-0061` | Chuỗi xoay vòng & chống phát lại Refresh Token [M1 has seeded refresh-token records · each variant uses isolated DB] — flow=single-rotation; sequenceVariant=1 [ID-TOKEN-0061] | Critical | Untested |
| 62 | `ID-TOKEN-0062` | Chuỗi xoay vòng & chống phát lại Refresh Token [M1 has seeded refresh-token records · each variant uses isolated DB] — flow=single-rotation; sequenceVariant=2 [ID-TOKEN-0062] | Critical | Untested |
| 63 | `ID-TOKEN-0063` | Chuỗi xoay vòng & chống phát lại Refresh Token [M1 has seeded refresh-token records · each variant uses isolated DB] — flow=single-rotation; sequenceVariant=3 [ID-TOKEN-0063] | Critical | Untested |
| 64 | `ID-TOKEN-0064` | Chuỗi xoay vòng & chống phát lại Refresh Token [M1 has seeded refresh-token records · each variant uses isolated DB] — flow=single-rotation; sequenceVariant=4 [ID-TOKEN-0064] | Critical | Untested |
| 65 | `ID-TOKEN-0065` | Chuỗi xoay vòng & chống phát lại Refresh Token [M1 has seeded refresh-token records · each variant uses isolated DB] — flow=single-rotation; sequenceVariant=5 [ID-TOKEN-0065] | Critical | Untested |
| 66 | `ID-TOKEN-0066` | Chuỗi xoay vòng & chống phát lại Refresh Token [M1 has seeded refresh-token records · each variant uses isolated DB] — flow=replay-old-token; sequenceVariant=1 [ID-TOKEN-0066] | Critical | Untested |
| 67 | `ID-TOKEN-0067` | Chuỗi xoay vòng & chống phát lại Refresh Token [M1 has seeded refresh-token records · each variant uses isolated DB] — flow=replay-old-token; sequenceVariant=2 [ID-TOKEN-0067] | Critical | Untested |
| 68 | `ID-TOKEN-0068` | Chuỗi xoay vòng & chống phát lại Refresh Token [M1 has seeded refresh-token records · each variant uses isolated DB] — flow=replay-old-token; sequenceVariant=3 [ID-TOKEN-0068] | Critical | Untested |
| 69 | `ID-TOKEN-0069` | Chuỗi xoay vòng & chống phát lại Refresh Token [M1 has seeded refresh-token records · each variant uses isolated DB] — flow=replay-old-token; sequenceVariant=4 [ID-TOKEN-0069] | Critical | Untested |
| 70 | `ID-TOKEN-0070` | Chuỗi xoay vòng & chống phát lại Refresh Token [M1 has seeded refresh-token records · each variant uses isolated DB] — flow=replay-old-token; sequenceVariant=5 [ID-TOKEN-0070] | Critical | Untested |
| 71 | `ID-TOKEN-0071` | Chuỗi xoay vòng & chống phát lại Refresh Token [M1 has seeded refresh-token records · each variant uses isolated DB] — flow=two-step-chain; sequenceVariant=1 [ID-TOKEN-0071] | Critical | Untested |
| 72 | `ID-TOKEN-0072` | Chuỗi xoay vòng & chống phát lại Refresh Token [M1 has seeded refresh-token records · each variant uses isolated DB] — flow=two-step-chain; sequenceVariant=2 [ID-TOKEN-0072] | Critical | Untested |
| 73 | `ID-TOKEN-0073` | Chuỗi xoay vòng & chống phát lại Refresh Token [M1 has seeded refresh-token records · each variant uses isolated DB] — flow=two-step-chain; sequenceVariant=3 [ID-TOKEN-0073] | Critical | Untested |
| 74 | `ID-TOKEN-0074` | Chuỗi xoay vòng & chống phát lại Refresh Token [M1 has seeded refresh-token records · each variant uses isolated DB] — flow=two-step-chain; sequenceVariant=4 [ID-TOKEN-0074] | Critical | Untested |
| 75 | `ID-TOKEN-0075` | Chuỗi xoay vòng & chống phát lại Refresh Token [M1 has seeded refresh-token records · each variant uses isolated DB] — flow=two-step-chain; sequenceVariant=5 [ID-TOKEN-0075] | Critical | Untested |
| 76 | `ID-TOKEN-0076` | Chuỗi xoay vòng & chống phát lại Refresh Token [M1 has seeded refresh-token records · each variant uses isolated DB] — flow=four-step-chain; sequenceVariant=1 [ID-TOKEN-0076] | Critical | Untested |
| 77 | `ID-TOKEN-0077` | Chuỗi xoay vòng & chống phát lại Refresh Token [M1 has seeded refresh-token records · each variant uses isolated DB] — flow=four-step-chain; sequenceVariant=2 [ID-TOKEN-0077] | Critical | Untested |
| 78 | `ID-TOKEN-0078` | Chuỗi xoay vòng & chống phát lại Refresh Token [M1 has seeded refresh-token records · each variant uses isolated DB] — flow=four-step-chain; sequenceVariant=3 [ID-TOKEN-0078] | Critical | Untested |
| 79 | `ID-TOKEN-0079` | Chuỗi xoay vòng & chống phát lại Refresh Token [M1 has seeded refresh-token records · each variant uses isolated DB] — flow=four-step-chain; sequenceVariant=4 [ID-TOKEN-0079] | Critical | Untested |
| 80 | `ID-TOKEN-0080` | Chuỗi xoay vòng & chống phát lại Refresh Token [M1 has seeded refresh-token records · each variant uses isolated DB] — flow=four-step-chain; sequenceVariant=5 [ID-TOKEN-0080] | Critical | Untested |
| 81 | `ID-TOKEN-0081` | Chuỗi xoay vòng & chống phát lại Refresh Token [M1 has seeded refresh-token records · each variant uses isolated DB] — flow=two-independent-sessions; sequenceVariant=1 [ID-TOKEN-0081] | Critical | Untested |
| 82 | `ID-TOKEN-0082` | Chuỗi xoay vòng & chống phát lại Refresh Token [M1 has seeded refresh-token records · each variant uses isolated DB] — flow=two-independent-sessions; sequenceVariant=2 [ID-TOKEN-0082] | Critical | Untested |
| 83 | `ID-TOKEN-0083` | Chuỗi xoay vòng & chống phát lại Refresh Token [M1 has seeded refresh-token records · each variant uses isolated DB] — flow=two-independent-sessions; sequenceVariant=3 [ID-TOKEN-0083] | Critical | Untested |
| 84 | `ID-TOKEN-0084` | Chuỗi xoay vòng & chống phát lại Refresh Token [M1 has seeded refresh-token records · each variant uses isolated DB] — flow=two-independent-sessions; sequenceVariant=4 [ID-TOKEN-0084] | Critical | Untested |
| 85 | `ID-TOKEN-0085` | Chuỗi xoay vòng & chống phát lại Refresh Token [M1 has seeded refresh-token records · each variant uses isolated DB] — flow=two-independent-sessions; sequenceVariant=5 [ID-TOKEN-0085] | Critical | Untested |
| 86 | `ID-TOKEN-0086` | Chuỗi xoay vòng & chống phát lại Refresh Token [M1 has seeded refresh-token records · each variant uses isolated DB] — flow=logout-then-refresh; sequenceVariant=1 [ID-TOKEN-0086] | Critical | Untested |
| 87 | `ID-TOKEN-0087` | Chuỗi xoay vòng & chống phát lại Refresh Token [M1 has seeded refresh-token records · each variant uses isolated DB] — flow=logout-then-refresh; sequenceVariant=2 [ID-TOKEN-0087] | Critical | Untested |
| 88 | `ID-TOKEN-0088` | Chuỗi xoay vòng & chống phát lại Refresh Token [M1 has seeded refresh-token records · each variant uses isolated DB] — flow=logout-then-refresh; sequenceVariant=3 [ID-TOKEN-0088] | Critical | Untested |
| 89 | `ID-TOKEN-0089` | Chuỗi xoay vòng & chống phát lại Refresh Token [M1 has seeded refresh-token records · each variant uses isolated DB] — flow=logout-then-refresh; sequenceVariant=4 [ID-TOKEN-0089] | Critical | Untested |
| 90 | `ID-TOKEN-0090` | Chuỗi xoay vòng & chống phát lại Refresh Token [M1 has seeded refresh-token records · each variant uses isolated DB] — flow=logout-then-refresh; sequenceVariant=5 [ID-TOKEN-0090] | Critical | Untested |
| 91 | `ID-TOKEN-0091` | Xoay vòng Refresh Token dưới truy cập song song [One active M1 refresh token · relational SQL test DB] — requests=2; transport=all-cookie; schedule=simultaneous-barrier [ID-TOKEN-0091] | Critical | Untested |
| 92 | `ID-TOKEN-0092` | Xoay vòng Refresh Token dưới truy cập song song [One active M1 refresh token · relational SQL test DB] — requests=2; transport=all-cookie; schedule=staggered-5ms [ID-TOKEN-0092] | Critical | Untested |
| 93 | `ID-TOKEN-0093` | Xoay vòng Refresh Token dưới truy cập song song [One active M1 refresh token · relational SQL test DB] — requests=2; transport=all-body; schedule=simultaneous-barrier [ID-TOKEN-0093] | Critical | Untested |
| 94 | `ID-TOKEN-0094` | Xoay vòng Refresh Token dưới truy cập song song [One active M1 refresh token · relational SQL test DB] — requests=2; transport=all-body; schedule=staggered-5ms [ID-TOKEN-0094] | Critical | Untested |
| 95 | `ID-TOKEN-0095` | Xoay vòng Refresh Token dưới truy cập song song [One active M1 refresh token · relational SQL test DB] — requests=2; transport=mixed-cookie-body; schedule=simultaneous-barrier [ID-TOKEN-0095] | Critical | Untested |
| 96 | `ID-TOKEN-0096` | Xoay vòng Refresh Token dưới truy cập song song [One active M1 refresh token · relational SQL test DB] — requests=2; transport=mixed-cookie-body; schedule=staggered-5ms [ID-TOKEN-0096] | Critical | Untested |
| 97 | `ID-TOKEN-0097` | Xoay vòng Refresh Token dưới truy cập song song [One active M1 refresh token · relational SQL test DB] — requests=5; transport=all-cookie; schedule=simultaneous-barrier [ID-TOKEN-0097] | Critical | Untested |
| 98 | `ID-TOKEN-0098` | Xoay vòng Refresh Token dưới truy cập song song [One active M1 refresh token · relational SQL test DB] — requests=5; transport=all-cookie; schedule=staggered-5ms [ID-TOKEN-0098] | Critical | Untested |
| 99 | `ID-TOKEN-0099` | Xoay vòng Refresh Token dưới truy cập song song [One active M1 refresh token · relational SQL test DB] — requests=5; transport=all-body; schedule=simultaneous-barrier [ID-TOKEN-0099] | Critical | Untested |
| 100 | `ID-TOKEN-0100` | Xoay vòng Refresh Token dưới truy cập song song [One active M1 refresh token · relational SQL test DB] — requests=5; transport=all-body; schedule=staggered-5ms [ID-TOKEN-0100] | Critical | Untested |
| 101 | `ID-TOKEN-0101` | Xoay vòng Refresh Token dưới truy cập song song [One active M1 refresh token · relational SQL test DB] — requests=5; transport=mixed-cookie-body; schedule=simultaneous-barrier [ID-TOKEN-0101] | Critical | Untested |
| 102 | `ID-TOKEN-0102` | Xoay vòng Refresh Token dưới truy cập song song [One active M1 refresh token · relational SQL test DB] — requests=5; transport=mixed-cookie-body; schedule=staggered-5ms [ID-TOKEN-0102] | Critical | Untested |
| 103 | `ID-TOKEN-0103` | Xoay vòng Refresh Token dưới truy cập song song [One active M1 refresh token · relational SQL test DB] — requests=10; transport=all-cookie; schedule=simultaneous-barrier [ID-TOKEN-0103] | Critical | Untested |
| 104 | `ID-TOKEN-0104` | Xoay vòng Refresh Token dưới truy cập song song [One active M1 refresh token · relational SQL test DB] — requests=10; transport=all-cookie; schedule=staggered-5ms [ID-TOKEN-0104] | Critical | Untested |
| 105 | `ID-TOKEN-0105` | Xoay vòng Refresh Token dưới truy cập song song [One active M1 refresh token · relational SQL test DB] — requests=10; transport=all-body; schedule=simultaneous-barrier [ID-TOKEN-0105] | Critical | Untested |
| 106 | `ID-TOKEN-0106` | Xoay vòng Refresh Token dưới truy cập song song [One active M1 refresh token · relational SQL test DB] — requests=10; transport=all-body; schedule=staggered-5ms [ID-TOKEN-0106] | Critical | Untested |
| 107 | `ID-TOKEN-0107` | Xoay vòng Refresh Token dưới truy cập song song [One active M1 refresh token · relational SQL test DB] — requests=10; transport=mixed-cookie-body; schedule=simultaneous-barrier [ID-TOKEN-0107] | Critical | Untested |
| 108 | `ID-TOKEN-0108` | Xoay vòng Refresh Token dưới truy cập song song [One active M1 refresh token · relational SQL test DB] — requests=10; transport=mixed-cookie-body; schedule=staggered-5ms [ID-TOKEN-0108] | Critical | Untested |
| 109 | `ID-TOKEN-0109` | Xoay vòng Refresh Token dưới truy cập song song [One active M1 refresh token · relational SQL test DB] — requests=20; transport=all-cookie; schedule=simultaneous-barrier [ID-TOKEN-0109] | Critical | Untested |
| 110 | `ID-TOKEN-0110` | Xoay vòng Refresh Token dưới truy cập song song [One active M1 refresh token · relational SQL test DB] — requests=20; transport=all-cookie; schedule=staggered-5ms [ID-TOKEN-0110] | Critical | Untested |
| 111 | `ID-TOKEN-0111` | Xoay vòng Refresh Token dưới truy cập song song [One active M1 refresh token · relational SQL test DB] — requests=20; transport=all-body; schedule=simultaneous-barrier [ID-TOKEN-0111] | Critical | Untested |
| 112 | `ID-TOKEN-0112` | Xoay vòng Refresh Token dưới truy cập song song [One active M1 refresh token · relational SQL test DB] — requests=20; transport=all-body; schedule=staggered-5ms [ID-TOKEN-0112] | Critical | Untested |
| 113 | `ID-TOKEN-0113` | Xoay vòng Refresh Token dưới truy cập song song [One active M1 refresh token · relational SQL test DB] — requests=20; transport=mixed-cookie-body; schedule=simultaneous-barrier [ID-TOKEN-0113] | Critical | Untested |
| 114 | `ID-TOKEN-0114` | Xoay vòng Refresh Token dưới truy cập song song [One active M1 refresh token · relational SQL test DB] — requests=20; transport=mixed-cookie-body; schedule=staggered-5ms [ID-TOKEN-0114] | Critical | Untested |
| 115 | `ID-TOKEN-0115` | Xoay vòng Refresh Token dưới truy cập song song [One active M1 refresh token · relational SQL test DB] — requests=50; transport=all-cookie; schedule=simultaneous-barrier [ID-TOKEN-0115] | Critical | Untested |
| 116 | `ID-TOKEN-0116` | Xoay vòng Refresh Token dưới truy cập song song [One active M1 refresh token · relational SQL test DB] — requests=50; transport=all-cookie; schedule=staggered-5ms [ID-TOKEN-0116] | Critical | Untested |
| 117 | `ID-TOKEN-0117` | Xoay vòng Refresh Token dưới truy cập song song [One active M1 refresh token · relational SQL test DB] — requests=50; transport=all-body; schedule=simultaneous-barrier [ID-TOKEN-0117] | Critical | Untested |
| 118 | `ID-TOKEN-0118` | Xoay vòng Refresh Token dưới truy cập song song [One active M1 refresh token · relational SQL test DB] — requests=50; transport=all-body; schedule=staggered-5ms [ID-TOKEN-0118] | Critical | Untested |
| 119 | `ID-TOKEN-0119` | Xoay vòng Refresh Token dưới truy cập song song [One active M1 refresh token · relational SQL test DB] — requests=50; transport=mixed-cookie-body; schedule=simultaneous-barrier [ID-TOKEN-0119] | Critical | Untested |
| 120 | `ID-TOKEN-0120` | Xoay vòng Refresh Token dưới truy cập song song [One active M1 refresh token · relational SQL test DB] — requests=50; transport=mixed-cookie-body; schedule=staggered-5ms [ID-TOKEN-0120] | Critical | Untested |
| 121 | `ID-TOKEN-0121` | Hợp đồng thuộc tính Cookie Refresh Token [Endpoint=register · request scheme=HTTPS] — assertAttribute=HttpOnly [ID-TOKEN-0121] | Major | Untested |
| 122 | `ID-TOKEN-0122` | Hợp đồng thuộc tính Cookie Refresh Token [Endpoint=login · request scheme=HTTPS] — assertAttribute=HttpOnly [ID-TOKEN-0122] | Major | Untested |
| 123 | `ID-TOKEN-0123` | Hợp đồng thuộc tính Cookie Refresh Token [Endpoint=refresh · request scheme=HTTPS] — assertAttribute=HttpOnly [ID-TOKEN-0123] | Major | Untested |
| 124 | `ID-TOKEN-0124` | Hợp đồng thuộc tính Cookie Refresh Token [Endpoint=register · request scheme=HTTPS] — assertAttribute=SameSite=Lax [ID-TOKEN-0124] | Major | Untested |
| 125 | `ID-TOKEN-0125` | Hợp đồng thuộc tính Cookie Refresh Token [Endpoint=login · request scheme=HTTPS] — assertAttribute=SameSite=Lax [ID-TOKEN-0125] | Major | Untested |
| 126 | `ID-TOKEN-0126` | Hợp đồng thuộc tính Cookie Refresh Token [Endpoint=refresh · request scheme=HTTPS] — assertAttribute=SameSite=Lax [ID-TOKEN-0126] | Major | Untested |
| 127 | `ID-TOKEN-0127` | Hợp đồng thuộc tính Cookie Refresh Token [Endpoint=register · request scheme=HTTPS] — assertAttribute=Path=/api/auth [ID-TOKEN-0127] | Major | Untested |
| 128 | `ID-TOKEN-0128` | Hợp đồng thuộc tính Cookie Refresh Token [Endpoint=login · request scheme=HTTPS] — assertAttribute=Path=/api/auth [ID-TOKEN-0128] | Major | Untested |
| 129 | `ID-TOKEN-0129` | Hợp đồng thuộc tính Cookie Refresh Token [Endpoint=refresh · request scheme=HTTPS] — assertAttribute=Path=/api/auth [ID-TOKEN-0129] | Major | Untested |
| 130 | `ID-TOKEN-0130` | Hợp đồng thuộc tính Cookie Refresh Token [Endpoint=register · request scheme=HTTPS] — assertAttribute=Expires≈7-days [ID-TOKEN-0130] | Major | Untested |
| 131 | `ID-TOKEN-0131` | Hợp đồng thuộc tính Cookie Refresh Token [Endpoint=login · request scheme=HTTPS] — assertAttribute=Expires≈7-days [ID-TOKEN-0131] | Major | Untested |
| 132 | `ID-TOKEN-0132` | Hợp đồng thuộc tính Cookie Refresh Token [Endpoint=refresh · request scheme=HTTPS] — assertAttribute=Expires≈7-days [ID-TOKEN-0132] | Major | Untested |
| 133 | `ID-TOKEN-0133` | Hợp đồng thuộc tính Cookie Refresh Token [Endpoint=register · request scheme=HTTPS] — assertAttribute=Secure-follows-HTTPS [ID-TOKEN-0133] | Major | Untested |
| 134 | `ID-TOKEN-0134` | Hợp đồng thuộc tính Cookie Refresh Token [Endpoint=login · request scheme=HTTPS] — assertAttribute=Secure-follows-HTTPS [ID-TOKEN-0134] | Major | Untested |
| 135 | `ID-TOKEN-0135` | Hợp đồng thuộc tính Cookie Refresh Token [Endpoint=refresh · request scheme=HTTPS] — assertAttribute=Secure-follows-HTTPS [ID-TOKEN-0135] | Major | Untested |
| 136 | `ID-TOKEN-0136` | Hợp đồng thuộc tính Cookie Refresh Token [Endpoint=register · request scheme=HTTP-Testing] — assertAttribute=HttpOnly [ID-TOKEN-0136] | Major | Untested |
| 137 | `ID-TOKEN-0137` | Hợp đồng thuộc tính Cookie Refresh Token [Endpoint=login · request scheme=HTTP-Testing] — assertAttribute=HttpOnly [ID-TOKEN-0137] | Major | Untested |
| 138 | `ID-TOKEN-0138` | Hợp đồng thuộc tính Cookie Refresh Token [Endpoint=refresh · request scheme=HTTP-Testing] — assertAttribute=HttpOnly [ID-TOKEN-0138] | Major | Untested |
| 139 | `ID-TOKEN-0139` | Hợp đồng thuộc tính Cookie Refresh Token [Endpoint=register · request scheme=HTTP-Testing] — assertAttribute=SameSite=Lax [ID-TOKEN-0139] | Major | Untested |
| 140 | `ID-TOKEN-0140` | Hợp đồng thuộc tính Cookie Refresh Token [Endpoint=login · request scheme=HTTP-Testing] — assertAttribute=SameSite=Lax [ID-TOKEN-0140] | Major | Untested |
| 141 | `ID-TOKEN-0141` | Hợp đồng thuộc tính Cookie Refresh Token [Endpoint=refresh · request scheme=HTTP-Testing] — assertAttribute=SameSite=Lax [ID-TOKEN-0141] | Major | Untested |
| 142 | `ID-TOKEN-0142` | Hợp đồng thuộc tính Cookie Refresh Token [Endpoint=register · request scheme=HTTP-Testing] — assertAttribute=Path=/api/auth [ID-TOKEN-0142] | Major | Untested |
| 143 | `ID-TOKEN-0143` | Hợp đồng thuộc tính Cookie Refresh Token [Endpoint=login · request scheme=HTTP-Testing] — assertAttribute=Path=/api/auth [ID-TOKEN-0143] | Major | Untested |
| 144 | `ID-TOKEN-0144` | Hợp đồng thuộc tính Cookie Refresh Token [Endpoint=refresh · request scheme=HTTP-Testing] — assertAttribute=Path=/api/auth [ID-TOKEN-0144] | Major | Untested |
| 145 | `ID-TOKEN-0145` | Hợp đồng thuộc tính Cookie Refresh Token [Endpoint=register · request scheme=HTTP-Testing] — assertAttribute=Expires≈7-days [ID-TOKEN-0145] | Major | Untested |
| 146 | `ID-TOKEN-0146` | Hợp đồng thuộc tính Cookie Refresh Token [Endpoint=login · request scheme=HTTP-Testing] — assertAttribute=Expires≈7-days [ID-TOKEN-0146] | Major | Untested |
| 147 | `ID-TOKEN-0147` | Hợp đồng thuộc tính Cookie Refresh Token [Endpoint=refresh · request scheme=HTTP-Testing] — assertAttribute=Expires≈7-days [ID-TOKEN-0147] | Major | Untested |
| 148 | `ID-TOKEN-0148` | Hợp đồng thuộc tính Cookie Refresh Token [Endpoint=register · request scheme=HTTP-Testing] — assertAttribute=Secure-follows-HTTPS [ID-TOKEN-0148] | Major | Untested |
| 149 | `ID-TOKEN-0149` | Hợp đồng thuộc tính Cookie Refresh Token [Endpoint=login · request scheme=HTTP-Testing] — assertAttribute=Secure-follows-HTTPS [ID-TOKEN-0149] | Major | Untested |
| 150 | `ID-TOKEN-0150` | Hợp đồng thuộc tính Cookie Refresh Token [Endpoint=refresh · request scheme=HTTP-Testing] — assertAttribute=Secure-follows-HTTPS [ID-TOKEN-0150] | Major | Untested |
| 151 | `ID-TOKEN-0151` | Kiểm soát quyền sở hữu khi thu hồi Refresh Token [Actor=M1 · token owner=M1 · token active] — operation=revoke; transport=cookie [ID-TOKEN-0151] | Critical | Untested |
| 152 | `ID-TOKEN-0152` | Kiểm soát quyền sở hữu khi thu hồi Refresh Token [Actor=M1 · token owner=M1 · token active] — operation=revoke; transport=body [ID-TOKEN-0152] | Critical | Untested |
| 153 | `ID-TOKEN-0153` | Kiểm soát quyền sở hữu khi thu hồi Refresh Token [Actor=M1 · token owner=M1 · token active] — operation=logout; transport=cookie [ID-TOKEN-0153] | Critical | Untested |
| 154 | `ID-TOKEN-0154` | Kiểm soát quyền sở hữu khi thu hồi Refresh Token [Actor=M1 · token owner=M1 · token active] — operation=logout; transport=body [ID-TOKEN-0154] | Critical | Untested |
| 155 | `ID-TOKEN-0155` | Kiểm soát quyền sở hữu khi thu hồi Refresh Token [Actor=M1 · token owner=M2 · token active] — operation=revoke; transport=cookie [ID-TOKEN-0155] | Critical | Untested |
| 156 | `ID-TOKEN-0156` | Kiểm soát quyền sở hữu khi thu hồi Refresh Token [Actor=M1 · token owner=M2 · token active] — operation=revoke; transport=body [ID-TOKEN-0156] | Critical | Untested |
| 157 | `ID-TOKEN-0157` | Kiểm soát quyền sở hữu khi thu hồi Refresh Token [Actor=M1 · token owner=M2 · token active] — operation=logout; transport=cookie [ID-TOKEN-0157] | Critical | Untested |
| 158 | `ID-TOKEN-0158` | Kiểm soát quyền sở hữu khi thu hồi Refresh Token [Actor=M1 · token owner=M2 · token active] — operation=logout; transport=body [ID-TOKEN-0158] | Critical | Untested |
| 159 | `ID-TOKEN-0159` | Kiểm soát quyền sở hữu khi thu hồi Refresh Token [Actor=M2 · token owner=M1 · token active] — operation=revoke; transport=cookie [ID-TOKEN-0159] | Critical | Untested |
| 160 | `ID-TOKEN-0160` | Kiểm soát quyền sở hữu khi thu hồi Refresh Token [Actor=M2 · token owner=M1 · token active] — operation=revoke; transport=body [ID-TOKEN-0160] | Critical | Untested |
| 161 | `ID-TOKEN-0161` | Kiểm soát quyền sở hữu khi thu hồi Refresh Token [Actor=M2 · token owner=M1 · token active] — operation=logout; transport=cookie [ID-TOKEN-0161] | Critical | Untested |
| 162 | `ID-TOKEN-0162` | Kiểm soát quyền sở hữu khi thu hồi Refresh Token [Actor=M2 · token owner=M1 · token active] — operation=logout; transport=body [ID-TOKEN-0162] | Critical | Untested |
| 163 | `ID-TOKEN-0163` | Kiểm soát quyền sở hữu khi thu hồi Refresh Token [Actor=ADMIN · token owner=M1 · token active] — operation=revoke; transport=cookie [ID-TOKEN-0163] | Critical | Untested |
| 164 | `ID-TOKEN-0164` | Kiểm soát quyền sở hữu khi thu hồi Refresh Token [Actor=ADMIN · token owner=M1 · token active] — operation=revoke; transport=body [ID-TOKEN-0164] | Critical | Untested |
| 165 | `ID-TOKEN-0165` | Kiểm soát quyền sở hữu khi thu hồi Refresh Token [Actor=ADMIN · token owner=M1 · token active] — operation=logout; transport=cookie [ID-TOKEN-0165] | Critical | Untested |
| 166 | `ID-TOKEN-0166` | Kiểm soát quyền sở hữu khi thu hồi Refresh Token [Actor=ADMIN · token owner=M1 · token active] — operation=logout; transport=body [ID-TOKEN-0166] | Critical | Untested |
| 167 | `ID-TOKEN-0167` | Kiểm soát quyền sở hữu khi thu hồi Refresh Token [Actor=anonymous · token owner=M1 · token active] — operation=revoke; transport=cookie [ID-TOKEN-0167] | Critical | Untested |
| 168 | `ID-TOKEN-0168` | Kiểm soát quyền sở hữu khi thu hồi Refresh Token [Actor=anonymous · token owner=M1 · token active] — operation=revoke; transport=body [ID-TOKEN-0168] | Critical | Untested |
| 169 | `ID-TOKEN-0169` | Kiểm soát quyền sở hữu khi thu hồi Refresh Token [Actor=anonymous · token owner=M1 · token active] — operation=logout; transport=cookie [ID-TOKEN-0169] | Critical | Untested |
| 170 | `ID-TOKEN-0170` | Kiểm soát quyền sở hữu khi thu hồi Refresh Token [Actor=anonymous · token owner=M1 · token active] — operation=logout; transport=body [ID-TOKEN-0170] | Critical | Untested |
| 171 | `ID-TOKEN-0171` | Kiểm toán IP client (`X-Forwarded-For`) trên Token [Use trusted proxy fixture except spoof case, which connects directly] — operation=login; X-Forwarded-For variant=no-forwarded-header [ID-TOKEN-0171] | Major | Untested |
| 172 | `ID-TOKEN-0172` | Kiểm toán IP client (`X-Forwarded-For`) trên Token [Use trusted proxy fixture except spoof case, which connects directly] — operation=refresh; X-Forwarded-For variant=no-forwarded-header [ID-TOKEN-0172] | Major | Untested |
| 173 | `ID-TOKEN-0173` | Kiểm toán IP client (`X-Forwarded-For`) trên Token [Use trusted proxy fixture except spoof case, which connects directly] — operation=login; X-Forwarded-For variant=single-public-ip [ID-TOKEN-0173] | Major | Untested |
| 174 | `ID-TOKEN-0174` | Kiểm toán IP client (`X-Forwarded-For`) trên Token [Use trusted proxy fixture except spoof case, which connects directly] — operation=refresh; X-Forwarded-For variant=single-public-ip [ID-TOKEN-0174] | Major | Untested |
| 175 | `ID-TOKEN-0175` | Kiểm toán IP client (`X-Forwarded-For`) trên Token [Use trusted proxy fixture except spoof case, which connects directly] — operation=login; X-Forwarded-For variant=comma-separated-first-ip [ID-TOKEN-0175] | Major | Untested |
| 176 | `ID-TOKEN-0176` | Kiểm toán IP client (`X-Forwarded-For`) trên Token [Use trusted proxy fixture except spoof case, which connects directly] — operation=refresh; X-Forwarded-For variant=comma-separated-first-ip [ID-TOKEN-0176] | Major | Untested |
| 177 | `ID-TOKEN-0177` | Kiểm toán IP client (`X-Forwarded-For`) trên Token [Use trusted proxy fixture except spoof case, which connects directly] — operation=login; X-Forwarded-For variant=blank-first-entry [ID-TOKEN-0177] | Major | Untested |
| 178 | `ID-TOKEN-0178` | Kiểm toán IP client (`X-Forwarded-For`) trên Token [Use trusted proxy fixture except spoof case, which connects directly] — operation=refresh; X-Forwarded-For variant=blank-first-entry [ID-TOKEN-0178] | Major | Untested |
| 179 | `ID-TOKEN-0179` | Kiểm toán IP client (`X-Forwarded-For`) trên Token [Use trusted proxy fixture except spoof case, which connects directly] — operation=login; X-Forwarded-For variant=spoofed-client-value [ID-TOKEN-0179] | Major | Untested |
| 180 | `ID-TOKEN-0180` | Kiểm toán IP client (`X-Forwarded-For`) trên Token [Use trusted proxy fixture except spoof case, which connects directly] — operation=refresh; X-Forwarded-For variant=spoofed-client-value [ID-TOKEN-0180] | Major | Untested |

## Chi tiết test case (đủ 14 phần tử)

### 1. ID-TOKEN-0001 — Vòng đời Refresh/Revoke Token [Actor M1 · stored token state=active-valid] — operation=refresh; transport=cookie-only; cookie takes precedence over body [ID-TOKEN-0001]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 1 |
| 2 | **ID/Mã kiểm thử** | ID-TOKEN-0001 |
| 3 | **Tên kiểm thử** | Vòng đời Refresh/Revoke Token [Actor M1 · stored token state=active-valid] — operation=refresh; transport=cookie-only; cookie takes precedence over body [ID-TOKEN-0001] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Token lifecycle matrix' khi 'State × operation × delivery method' bằng dữ liệu 'operation=refresh; transport=cookie-only; cookie takes precedence over body'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Actor M1; stored token state=active-valid; revoke action has valid access JWT |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: POST /api/auth/refresh-token; cookie/body/header source exactly as TestData; use matching refresh-token fixture. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Actor M1 · stored token state=active-valid — operation=refresh; transport=cookie-only; cookie takes precedence over body]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: Actor M1 · stored token state=active-valid] Fixture values: Actor M1; stored token state=active-valid; revoke action has valid access JWT; case input: operation=refresh; transport=cookie-only; cookie takes precedence over body; request/action: POST /api/auth/refresh-token; cookie/body/header source exactly as TestData; use matching refresh-token fixture |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 200. Đối chiếu JWT claims, cookie/header transport, refresh-token rotation/revocation và khả năng đăng nhập bằng mật khẩu theo tình huống; không chấp nhận token/session cũ ngoài kỳ vọng. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: 200; rotate old token; issue new pair [Đối chiếu cho biến thể: Actor M1 · stored token state=active-valid — operation=refresh; transport=cookie-only; cookie takes precedence over body] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: AuthController.RefreshToken/RevokeToken/Logout; AuthService token lifecycle. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 2. ID-TOKEN-0002 — Vòng đời Refresh/Revoke Token [Actor M1 · stored token state=active-valid] — operation=refresh; transport=body-only; cookie takes precedence over body [ID-TOKEN-0002]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 2 |
| 2 | **ID/Mã kiểm thử** | ID-TOKEN-0002 |
| 3 | **Tên kiểm thử** | Vòng đời Refresh/Revoke Token [Actor M1 · stored token state=active-valid] — operation=refresh; transport=body-only; cookie takes precedence over body [ID-TOKEN-0002] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Token lifecycle matrix' khi 'State × operation × delivery method' bằng dữ liệu 'operation=refresh; transport=body-only; cookie takes precedence over body'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Actor M1; stored token state=active-valid; revoke action has valid access JWT |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: POST /api/auth/refresh-token; cookie/body/header source exactly as TestData; use matching refresh-token fixture. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Actor M1 · stored token state=active-valid — operation=refresh; transport=body-only; cookie takes precedence over body]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: Actor M1 · stored token state=active-valid] Fixture values: Actor M1; stored token state=active-valid; revoke action has valid access JWT; case input: operation=refresh; transport=body-only; cookie takes precedence over body; request/action: POST /api/auth/refresh-token; cookie/body/header source exactly as TestData; use matching refresh-token fixture |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 200. Đối chiếu JWT claims, cookie/header transport, refresh-token rotation/revocation và khả năng đăng nhập bằng mật khẩu theo tình huống; không chấp nhận token/session cũ ngoài kỳ vọng. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: 200; rotate old token; issue new pair [Đối chiếu cho biến thể: Actor M1 · stored token state=active-valid — operation=refresh; transport=body-only; cookie takes precedence over body] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: AuthController.RefreshToken/RevokeToken/Logout; AuthService token lifecycle. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 3. ID-TOKEN-0003 — Vòng đời Refresh/Revoke Token [Actor M1 · stored token state=active-valid] — operation=refresh; transport=invalid-cookie-plus-valid-body; cookie takes precedence over body [ID-TOKEN-0003]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 3 |
| 2 | **ID/Mã kiểm thử** | ID-TOKEN-0003 |
| 3 | **Tên kiểm thử** | Vòng đời Refresh/Revoke Token [Actor M1 · stored token state=active-valid] — operation=refresh; transport=invalid-cookie-plus-valid-body; cookie takes precedence over body [ID-TOKEN-0003] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Token lifecycle matrix' khi 'State × operation × delivery method' bằng dữ liệu 'operation=refresh; transport=invalid-cookie-plus-valid-body; cookie takes precedence over body'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Actor M1; stored token state=active-valid; revoke action has valid access JWT |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: POST /api/auth/refresh-token; cookie/body/header source exactly as TestData; use matching refresh-token fixture. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Actor M1 · stored token state=active-valid — operation=refresh; transport=invalid-cookie-plus-valid-body; cookie takes precedence over body]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: Actor M1 · stored token state=active-valid] Fixture values: Actor M1; stored token state=active-valid; revoke action has valid access JWT; case input: operation=refresh; transport=invalid-cookie-plus-valid-body; cookie takes precedence over body; request/action: POST /api/auth/refresh-token; cookie/body/header source exactly as TestData; use matching refresh-token fixture |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 200. Đối chiếu JWT claims, cookie/header transport, refresh-token rotation/revocation và khả năng đăng nhập bằng mật khẩu theo tình huống; không chấp nhận token/session cũ ngoài kỳ vọng. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: 200; rotate old token; issue new pair [Đối chiếu cho biến thể: Actor M1 · stored token state=active-valid — operation=refresh; transport=invalid-cookie-plus-valid-body; cookie takes precedence over body] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: AuthController.RefreshToken/RevokeToken/Logout; AuthService token lifecycle. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 4. ID-TOKEN-0004 — Vòng đời Refresh/Revoke Token [Actor M1 · stored token state=active-valid] — operation=refresh; transport=no-token; cookie takes precedence over body [ID-TOKEN-0004]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 4 |
| 2 | **ID/Mã kiểm thử** | ID-TOKEN-0004 |
| 3 | **Tên kiểm thử** | Vòng đời Refresh/Revoke Token [Actor M1 · stored token state=active-valid] — operation=refresh; transport=no-token; cookie takes precedence over body [ID-TOKEN-0004] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Token lifecycle matrix' khi 'State × operation × delivery method' bằng dữ liệu 'operation=refresh; transport=no-token; cookie takes precedence over body'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Actor M1; stored token state=active-valid; revoke action has valid access JWT |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: POST /api/auth/refresh-token; cookie/body/header source exactly as TestData; use matching refresh-token fixture. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Actor M1 · stored token state=active-valid — operation=refresh; transport=no-token; cookie takes precedence over body]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: Actor M1 · stored token state=active-valid] Fixture values: Actor M1; stored token state=active-valid; revoke action has valid access JWT; case input: operation=refresh; transport=no-token; cookie takes precedence over body; request/action: POST /api/auth/refresh-token; cookie/body/header source exactly as TestData; use matching refresh-token fixture |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 400. Đối chiếu JWT claims, cookie/header transport, refresh-token rotation/revocation và khả năng đăng nhập bằng mật khẩu theo tình huống; không chấp nhận token/session cũ ngoài kỳ vọng. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: 400; token required [Đối chiếu cho biến thể: Actor M1 · stored token state=active-valid — operation=refresh; transport=no-token; cookie takes precedence over body] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: AuthController.RefreshToken/RevokeToken/Logout; AuthService token lifecycle. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 5. ID-TOKEN-0005 — Vòng đời Refresh/Revoke Token [Actor M1 · stored token state=active-valid] — operation=revoke; transport=cookie-only; cookie takes precedence over body [ID-TOKEN-0005]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 5 |
| 2 | **ID/Mã kiểm thử** | ID-TOKEN-0005 |
| 3 | **Tên kiểm thử** | Vòng đời Refresh/Revoke Token [Actor M1 · stored token state=active-valid] — operation=revoke; transport=cookie-only; cookie takes precedence over body [ID-TOKEN-0005] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Token lifecycle matrix' khi 'State × operation × delivery method' bằng dữ liệu 'operation=revoke; transport=cookie-only; cookie takes precedence over body'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Actor M1; stored token state=active-valid; revoke action has valid access JWT |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: POST /api/auth/revoke-token; cookie/body/header source exactly as TestData; use matching refresh-token fixture. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Actor M1 · stored token state=active-valid — operation=revoke; transport=cookie-only; cookie takes precedence over body]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: Actor M1 · stored token state=active-valid] Fixture values: Actor M1; stored token state=active-valid; revoke action has valid access JWT; case input: operation=revoke; transport=cookie-only; cookie takes precedence over body; request/action: POST /api/auth/revoke-token; cookie/body/header source exactly as TestData; use matching refresh-token fixture |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 200. Đối chiếu JWT claims, cookie/header transport, refresh-token rotation/revocation và khả năng đăng nhập bằng mật khẩu theo tình huống; không chấp nhận token/session cũ ngoài kỳ vọng. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: 200; token revoked; cookie cleared [Đối chiếu cho biến thể: Actor M1 · stored token state=active-valid — operation=revoke; transport=cookie-only; cookie takes precedence over body] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: AuthController.RefreshToken/RevokeToken/Logout; AuthService token lifecycle. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 6. ID-TOKEN-0006 — Vòng đời Refresh/Revoke Token [Actor M1 · stored token state=active-valid] — operation=revoke; transport=body-only; cookie takes precedence over body [ID-TOKEN-0006]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 6 |
| 2 | **ID/Mã kiểm thử** | ID-TOKEN-0006 |
| 3 | **Tên kiểm thử** | Vòng đời Refresh/Revoke Token [Actor M1 · stored token state=active-valid] — operation=revoke; transport=body-only; cookie takes precedence over body [ID-TOKEN-0006] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Token lifecycle matrix' khi 'State × operation × delivery method' bằng dữ liệu 'operation=revoke; transport=body-only; cookie takes precedence over body'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Actor M1; stored token state=active-valid; revoke action has valid access JWT |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: POST /api/auth/revoke-token; cookie/body/header source exactly as TestData; use matching refresh-token fixture. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Actor M1 · stored token state=active-valid — operation=revoke; transport=body-only; cookie takes precedence over body]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: Actor M1 · stored token state=active-valid] Fixture values: Actor M1; stored token state=active-valid; revoke action has valid access JWT; case input: operation=revoke; transport=body-only; cookie takes precedence over body; request/action: POST /api/auth/revoke-token; cookie/body/header source exactly as TestData; use matching refresh-token fixture |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 200. Đối chiếu JWT claims, cookie/header transport, refresh-token rotation/revocation và khả năng đăng nhập bằng mật khẩu theo tình huống; không chấp nhận token/session cũ ngoài kỳ vọng. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: 200; token revoked; cookie cleared [Đối chiếu cho biến thể: Actor M1 · stored token state=active-valid — operation=revoke; transport=body-only; cookie takes precedence over body] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: AuthController.RefreshToken/RevokeToken/Logout; AuthService token lifecycle. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 7. ID-TOKEN-0007 — Vòng đời Refresh/Revoke Token [Actor M1 · stored token state=active-valid] — operation=revoke; transport=invalid-cookie-plus-valid-body; cookie takes precedence over body [ID-TOKEN-0007]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 7 |
| 2 | **ID/Mã kiểm thử** | ID-TOKEN-0007 |
| 3 | **Tên kiểm thử** | Vòng đời Refresh/Revoke Token [Actor M1 · stored token state=active-valid] — operation=revoke; transport=invalid-cookie-plus-valid-body; cookie takes precedence over body [ID-TOKEN-0007] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Token lifecycle matrix' khi 'State × operation × delivery method' bằng dữ liệu 'operation=revoke; transport=invalid-cookie-plus-valid-body; cookie takes precedence over body'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Actor M1; stored token state=active-valid; revoke action has valid access JWT |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: POST /api/auth/revoke-token; cookie/body/header source exactly as TestData; use matching refresh-token fixture. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Actor M1 · stored token state=active-valid — operation=revoke; transport=invalid-cookie-plus-valid-body; cookie takes precedence over body]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: Actor M1 · stored token state=active-valid] Fixture values: Actor M1; stored token state=active-valid; revoke action has valid access JWT; case input: operation=revoke; transport=invalid-cookie-plus-valid-body; cookie takes precedence over body; request/action: POST /api/auth/revoke-token; cookie/body/header source exactly as TestData; use matching refresh-token fixture |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 200. Đối chiếu JWT claims, cookie/header transport, refresh-token rotation/revocation và khả năng đăng nhập bằng mật khẩu theo tình huống; không chấp nhận token/session cũ ngoài kỳ vọng. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: 200; token revoked; cookie cleared [Đối chiếu cho biến thể: Actor M1 · stored token state=active-valid — operation=revoke; transport=invalid-cookie-plus-valid-body; cookie takes precedence over body] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: AuthController.RefreshToken/RevokeToken/Logout; AuthService token lifecycle. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 8. ID-TOKEN-0008 — Vòng đời Refresh/Revoke Token [Actor M1 · stored token state=active-valid] — operation=revoke; transport=no-token; cookie takes precedence over body [ID-TOKEN-0008]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 8 |
| 2 | **ID/Mã kiểm thử** | ID-TOKEN-0008 |
| 3 | **Tên kiểm thử** | Vòng đời Refresh/Revoke Token [Actor M1 · stored token state=active-valid] — operation=revoke; transport=no-token; cookie takes precedence over body [ID-TOKEN-0008] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Token lifecycle matrix' khi 'State × operation × delivery method' bằng dữ liệu 'operation=revoke; transport=no-token; cookie takes precedence over body'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Actor M1; stored token state=active-valid; revoke action has valid access JWT |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: POST /api/auth/revoke-token; cookie/body/header source exactly as TestData; use matching refresh-token fixture. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Actor M1 · stored token state=active-valid — operation=revoke; transport=no-token; cookie takes precedence over body]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: Actor M1 · stored token state=active-valid] Fixture values: Actor M1; stored token state=active-valid; revoke action has valid access JWT; case input: operation=revoke; transport=no-token; cookie takes precedence over body; request/action: POST /api/auth/revoke-token; cookie/body/header source exactly as TestData; use matching refresh-token fixture |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 400. Đối chiếu JWT claims, cookie/header transport, refresh-token rotation/revocation và khả năng đăng nhập bằng mật khẩu theo tình huống; không chấp nhận token/session cũ ngoài kỳ vọng. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: 400; no other token changes [Đối chiếu cho biến thể: Actor M1 · stored token state=active-valid — operation=revoke; transport=no-token; cookie takes precedence over body] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: AuthController.RefreshToken/RevokeToken/Logout; AuthService token lifecycle. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 9. ID-TOKEN-0009 — Vòng đời Refresh/Revoke Token [Actor M1 · stored token state=active-valid] — operation=logout; transport=cookie-only; cookie takes precedence over body [ID-TOKEN-0009]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 9 |
| 2 | **ID/Mã kiểm thử** | ID-TOKEN-0009 |
| 3 | **Tên kiểm thử** | Vòng đời Refresh/Revoke Token [Actor M1 · stored token state=active-valid] — operation=logout; transport=cookie-only; cookie takes precedence over body [ID-TOKEN-0009] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Token lifecycle matrix' khi 'State × operation × delivery method' bằng dữ liệu 'operation=logout; transport=cookie-only; cookie takes precedence over body'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Actor M1; stored token state=active-valid; revoke action has valid access JWT |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: POST /api/auth/logout; cookie/body/header source exactly as TestData; use matching refresh-token fixture. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Actor M1 · stored token state=active-valid — operation=logout; transport=cookie-only; cookie takes precedence over body]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: Actor M1 · stored token state=active-valid] Fixture values: Actor M1; stored token state=active-valid; revoke action has valid access JWT; case input: operation=logout; transport=cookie-only; cookie takes precedence over body; request/action: POST /api/auth/logout; cookie/body/header source exactly as TestData; use matching refresh-token fixture |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 200. Đối chiếu JWT claims, cookie/header transport, refresh-token rotation/revocation và khả năng đăng nhập bằng mật khẩu theo tình huống; không chấp nhận token/session cũ ngoài kỳ vọng. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: 200; token revoked; cookie cleared [Đối chiếu cho biến thể: Actor M1 · stored token state=active-valid — operation=logout; transport=cookie-only; cookie takes precedence over body] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: AuthController.RefreshToken/RevokeToken/Logout; AuthService token lifecycle. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 10. ID-TOKEN-0010 — Vòng đời Refresh/Revoke Token [Actor M1 · stored token state=active-valid] — operation=logout; transport=body-only; cookie takes precedence over body [ID-TOKEN-0010]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 10 |
| 2 | **ID/Mã kiểm thử** | ID-TOKEN-0010 |
| 3 | **Tên kiểm thử** | Vòng đời Refresh/Revoke Token [Actor M1 · stored token state=active-valid] — operation=logout; transport=body-only; cookie takes precedence over body [ID-TOKEN-0010] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Token lifecycle matrix' khi 'State × operation × delivery method' bằng dữ liệu 'operation=logout; transport=body-only; cookie takes precedence over body'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Actor M1; stored token state=active-valid; revoke action has valid access JWT |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: POST /api/auth/logout; cookie/body/header source exactly as TestData; use matching refresh-token fixture. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Actor M1 · stored token state=active-valid — operation=logout; transport=body-only; cookie takes precedence over body]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: Actor M1 · stored token state=active-valid] Fixture values: Actor M1; stored token state=active-valid; revoke action has valid access JWT; case input: operation=logout; transport=body-only; cookie takes precedence over body; request/action: POST /api/auth/logout; cookie/body/header source exactly as TestData; use matching refresh-token fixture |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 200. Đối chiếu JWT claims, cookie/header transport, refresh-token rotation/revocation và khả năng đăng nhập bằng mật khẩu theo tình huống; không chấp nhận token/session cũ ngoài kỳ vọng. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: 200; token revoked; cookie cleared [Đối chiếu cho biến thể: Actor M1 · stored token state=active-valid — operation=logout; transport=body-only; cookie takes precedence over body] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: AuthController.RefreshToken/RevokeToken/Logout; AuthService token lifecycle. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 11. ID-TOKEN-0011 — Vòng đời Refresh/Revoke Token [Actor M1 · stored token state=active-valid] — operation=logout; transport=invalid-cookie-plus-valid-body; cookie takes precedence over body [ID-TOKEN-0011]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 11 |
| 2 | **ID/Mã kiểm thử** | ID-TOKEN-0011 |
| 3 | **Tên kiểm thử** | Vòng đời Refresh/Revoke Token [Actor M1 · stored token state=active-valid] — operation=logout; transport=invalid-cookie-plus-valid-body; cookie takes precedence over body [ID-TOKEN-0011] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Token lifecycle matrix' khi 'State × operation × delivery method' bằng dữ liệu 'operation=logout; transport=invalid-cookie-plus-valid-body; cookie takes precedence over body'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Actor M1; stored token state=active-valid; revoke action has valid access JWT |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: POST /api/auth/logout; cookie/body/header source exactly as TestData; use matching refresh-token fixture. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Actor M1 · stored token state=active-valid — operation=logout; transport=invalid-cookie-plus-valid-body; cookie takes precedence over body]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: Actor M1 · stored token state=active-valid] Fixture values: Actor M1; stored token state=active-valid; revoke action has valid access JWT; case input: operation=logout; transport=invalid-cookie-plus-valid-body; cookie takes precedence over body; request/action: POST /api/auth/logout; cookie/body/header source exactly as TestData; use matching refresh-token fixture |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 200. Đối chiếu JWT claims, cookie/header transport, refresh-token rotation/revocation và khả năng đăng nhập bằng mật khẩu theo tình huống; không chấp nhận token/session cũ ngoài kỳ vọng. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: 200; token revoked; cookie cleared [Đối chiếu cho biến thể: Actor M1 · stored token state=active-valid — operation=logout; transport=invalid-cookie-plus-valid-body; cookie takes precedence over body] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: AuthController.RefreshToken/RevokeToken/Logout; AuthService token lifecycle. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 12. ID-TOKEN-0012 — Vòng đời Refresh/Revoke Token [Actor M1 · stored token state=active-valid] — operation=logout; transport=no-token; cookie takes precedence over body [ID-TOKEN-0012]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 12 |
| 2 | **ID/Mã kiểm thử** | ID-TOKEN-0012 |
| 3 | **Tên kiểm thử** | Vòng đời Refresh/Revoke Token [Actor M1 · stored token state=active-valid] — operation=logout; transport=no-token; cookie takes precedence over body [ID-TOKEN-0012] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Token lifecycle matrix' khi 'State × operation × delivery method' bằng dữ liệu 'operation=logout; transport=no-token; cookie takes precedence over body'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Actor M1; stored token state=active-valid; revoke action has valid access JWT |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: POST /api/auth/logout; cookie/body/header source exactly as TestData; use matching refresh-token fixture. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Actor M1 · stored token state=active-valid — operation=logout; transport=no-token; cookie takes precedence over body]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: Actor M1 · stored token state=active-valid] Fixture values: Actor M1; stored token state=active-valid; revoke action has valid access JWT; case input: operation=logout; transport=no-token; cookie takes precedence over body; request/action: POST /api/auth/logout; cookie/body/header source exactly as TestData; use matching refresh-token fixture |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 200. Đối chiếu JWT claims, cookie/header transport, refresh-token rotation/revocation và khả năng đăng nhập bằng mật khẩu theo tình huống; không chấp nhận token/session cũ ngoài kỳ vọng. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: 200 idempotent; cookie cleared [Đối chiếu cho biến thể: Actor M1 · stored token state=active-valid — operation=logout; transport=no-token; cookie takes precedence over body] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: AuthController.RefreshToken/RevokeToken/Logout; AuthService token lifecycle. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 13. ID-TOKEN-0013 — Vòng đời Refresh/Revoke Token [Actor M1 · stored token state=expired] — operation=refresh; transport=cookie-only; cookie takes precedence over body [ID-TOKEN-0013]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 13 |
| 2 | **ID/Mã kiểm thử** | ID-TOKEN-0013 |
| 3 | **Tên kiểm thử** | Vòng đời Refresh/Revoke Token [Actor M1 · stored token state=expired] — operation=refresh; transport=cookie-only; cookie takes precedence over body [ID-TOKEN-0013] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Token lifecycle matrix' khi 'State × operation × delivery method' bằng dữ liệu 'operation=refresh; transport=cookie-only; cookie takes precedence over body'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Actor M1; stored token state=expired; revoke action has valid access JWT |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: POST /api/auth/refresh-token; cookie/body/header source exactly as TestData; use matching refresh-token fixture. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Actor M1 · stored token state=expired — operation=refresh; transport=cookie-only; cookie takes precedence over body]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: Actor M1 · stored token state=expired] Fixture values: Actor M1; stored token state=expired; revoke action has valid access JWT; case input: operation=refresh; transport=cookie-only; cookie takes precedence over body; request/action: POST /api/auth/refresh-token; cookie/body/header source exactly as TestData; use matching refresh-token fixture |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 401. Đối chiếu JWT claims, cookie/header transport, refresh-token rotation/revocation và khả năng đăng nhập bằng mật khẩu theo tình huống; không chấp nhận token/session cũ ngoài kỳ vọng. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: 401; cookie cleared; no successor [Đối chiếu cho biến thể: Actor M1 · stored token state=expired — operation=refresh; transport=cookie-only; cookie takes precedence over body] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: AuthController.RefreshToken/RevokeToken/Logout; AuthService token lifecycle. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 14. ID-TOKEN-0014 — Vòng đời Refresh/Revoke Token [Actor M1 · stored token state=expired] — operation=refresh; transport=body-only; cookie takes precedence over body [ID-TOKEN-0014]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 14 |
| 2 | **ID/Mã kiểm thử** | ID-TOKEN-0014 |
| 3 | **Tên kiểm thử** | Vòng đời Refresh/Revoke Token [Actor M1 · stored token state=expired] — operation=refresh; transport=body-only; cookie takes precedence over body [ID-TOKEN-0014] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Token lifecycle matrix' khi 'State × operation × delivery method' bằng dữ liệu 'operation=refresh; transport=body-only; cookie takes precedence over body'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Actor M1; stored token state=expired; revoke action has valid access JWT |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: POST /api/auth/refresh-token; cookie/body/header source exactly as TestData; use matching refresh-token fixture. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Actor M1 · stored token state=expired — operation=refresh; transport=body-only; cookie takes precedence over body]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: Actor M1 · stored token state=expired] Fixture values: Actor M1; stored token state=expired; revoke action has valid access JWT; case input: operation=refresh; transport=body-only; cookie takes precedence over body; request/action: POST /api/auth/refresh-token; cookie/body/header source exactly as TestData; use matching refresh-token fixture |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 401. Đối chiếu JWT claims, cookie/header transport, refresh-token rotation/revocation và khả năng đăng nhập bằng mật khẩu theo tình huống; không chấp nhận token/session cũ ngoài kỳ vọng. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: 401; cookie cleared; no successor [Đối chiếu cho biến thể: Actor M1 · stored token state=expired — operation=refresh; transport=body-only; cookie takes precedence over body] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: AuthController.RefreshToken/RevokeToken/Logout; AuthService token lifecycle. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 15. ID-TOKEN-0015 — Vòng đời Refresh/Revoke Token [Actor M1 · stored token state=expired] — operation=refresh; transport=invalid-cookie-plus-valid-body; cookie takes precedence over body [ID-TOKEN-0015]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 15 |
| 2 | **ID/Mã kiểm thử** | ID-TOKEN-0015 |
| 3 | **Tên kiểm thử** | Vòng đời Refresh/Revoke Token [Actor M1 · stored token state=expired] — operation=refresh; transport=invalid-cookie-plus-valid-body; cookie takes precedence over body [ID-TOKEN-0015] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Token lifecycle matrix' khi 'State × operation × delivery method' bằng dữ liệu 'operation=refresh; transport=invalid-cookie-plus-valid-body; cookie takes precedence over body'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Actor M1; stored token state=expired; revoke action has valid access JWT |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: POST /api/auth/refresh-token; cookie/body/header source exactly as TestData; use matching refresh-token fixture. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Actor M1 · stored token state=expired — operation=refresh; transport=invalid-cookie-plus-valid-body; cookie takes precedence over body]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: Actor M1 · stored token state=expired] Fixture values: Actor M1; stored token state=expired; revoke action has valid access JWT; case input: operation=refresh; transport=invalid-cookie-plus-valid-body; cookie takes precedence over body; request/action: POST /api/auth/refresh-token; cookie/body/header source exactly as TestData; use matching refresh-token fixture |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 401. Đối chiếu JWT claims, cookie/header transport, refresh-token rotation/revocation và khả năng đăng nhập bằng mật khẩu theo tình huống; không chấp nhận token/session cũ ngoài kỳ vọng. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: 401; cookie cleared; no successor [Đối chiếu cho biến thể: Actor M1 · stored token state=expired — operation=refresh; transport=invalid-cookie-plus-valid-body; cookie takes precedence over body] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: AuthController.RefreshToken/RevokeToken/Logout; AuthService token lifecycle. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 16. ID-TOKEN-0016 — Vòng đời Refresh/Revoke Token [Actor M1 · stored token state=expired] — operation=refresh; transport=no-token; cookie takes precedence over body [ID-TOKEN-0016]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 16 |
| 2 | **ID/Mã kiểm thử** | ID-TOKEN-0016 |
| 3 | **Tên kiểm thử** | Vòng đời Refresh/Revoke Token [Actor M1 · stored token state=expired] — operation=refresh; transport=no-token; cookie takes precedence over body [ID-TOKEN-0016] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Token lifecycle matrix' khi 'State × operation × delivery method' bằng dữ liệu 'operation=refresh; transport=no-token; cookie takes precedence over body'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Actor M1; stored token state=expired; revoke action has valid access JWT |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: POST /api/auth/refresh-token; cookie/body/header source exactly as TestData; use matching refresh-token fixture. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Actor M1 · stored token state=expired — operation=refresh; transport=no-token; cookie takes precedence over body]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: Actor M1 · stored token state=expired] Fixture values: Actor M1; stored token state=expired; revoke action has valid access JWT; case input: operation=refresh; transport=no-token; cookie takes precedence over body; request/action: POST /api/auth/refresh-token; cookie/body/header source exactly as TestData; use matching refresh-token fixture |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 400. Đối chiếu JWT claims, cookie/header transport, refresh-token rotation/revocation và khả năng đăng nhập bằng mật khẩu theo tình huống; không chấp nhận token/session cũ ngoài kỳ vọng. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: 400; token required [Đối chiếu cho biến thể: Actor M1 · stored token state=expired — operation=refresh; transport=no-token; cookie takes precedence over body] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: AuthController.RefreshToken/RevokeToken/Logout; AuthService token lifecycle. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 17. ID-TOKEN-0017 — Vòng đời Refresh/Revoke Token [Actor M1 · stored token state=expired] — operation=revoke; transport=cookie-only; cookie takes precedence over body [ID-TOKEN-0017]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 17 |
| 2 | **ID/Mã kiểm thử** | ID-TOKEN-0017 |
| 3 | **Tên kiểm thử** | Vòng đời Refresh/Revoke Token [Actor M1 · stored token state=expired] — operation=revoke; transport=cookie-only; cookie takes precedence over body [ID-TOKEN-0017] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Token lifecycle matrix' khi 'State × operation × delivery method' bằng dữ liệu 'operation=revoke; transport=cookie-only; cookie takes precedence over body'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Actor M1; stored token state=expired; revoke action has valid access JWT |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: POST /api/auth/revoke-token; cookie/body/header source exactly as TestData; use matching refresh-token fixture. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Actor M1 · stored token state=expired — operation=revoke; transport=cookie-only; cookie takes precedence over body]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: Actor M1 · stored token state=expired] Fixture values: Actor M1; stored token state=expired; revoke action has valid access JWT; case input: operation=revoke; transport=cookie-only; cookie takes precedence over body; request/action: POST /api/auth/revoke-token; cookie/body/header source exactly as TestData; use matching refresh-token fixture |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 400. Đối chiếu JWT claims, cookie/header transport, refresh-token rotation/revocation và khả năng đăng nhập bằng mật khẩu theo tình huống; không chấp nhận token/session cũ ngoài kỳ vọng. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: 400; no other token changes [Đối chiếu cho biến thể: Actor M1 · stored token state=expired — operation=revoke; transport=cookie-only; cookie takes precedence over body] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: AuthController.RefreshToken/RevokeToken/Logout; AuthService token lifecycle. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 18. ID-TOKEN-0018 — Vòng đời Refresh/Revoke Token [Actor M1 · stored token state=expired] — operation=revoke; transport=body-only; cookie takes precedence over body [ID-TOKEN-0018]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 18 |
| 2 | **ID/Mã kiểm thử** | ID-TOKEN-0018 |
| 3 | **Tên kiểm thử** | Vòng đời Refresh/Revoke Token [Actor M1 · stored token state=expired] — operation=revoke; transport=body-only; cookie takes precedence over body [ID-TOKEN-0018] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Token lifecycle matrix' khi 'State × operation × delivery method' bằng dữ liệu 'operation=revoke; transport=body-only; cookie takes precedence over body'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Actor M1; stored token state=expired; revoke action has valid access JWT |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: POST /api/auth/revoke-token; cookie/body/header source exactly as TestData; use matching refresh-token fixture. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Actor M1 · stored token state=expired — operation=revoke; transport=body-only; cookie takes precedence over body]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: Actor M1 · stored token state=expired] Fixture values: Actor M1; stored token state=expired; revoke action has valid access JWT; case input: operation=revoke; transport=body-only; cookie takes precedence over body; request/action: POST /api/auth/revoke-token; cookie/body/header source exactly as TestData; use matching refresh-token fixture |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 400. Đối chiếu JWT claims, cookie/header transport, refresh-token rotation/revocation và khả năng đăng nhập bằng mật khẩu theo tình huống; không chấp nhận token/session cũ ngoài kỳ vọng. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: 400; no other token changes [Đối chiếu cho biến thể: Actor M1 · stored token state=expired — operation=revoke; transport=body-only; cookie takes precedence over body] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: AuthController.RefreshToken/RevokeToken/Logout; AuthService token lifecycle. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 19. ID-TOKEN-0019 — Vòng đời Refresh/Revoke Token [Actor M1 · stored token state=expired] — operation=revoke; transport=invalid-cookie-plus-valid-body; cookie takes precedence over body [ID-TOKEN-0019]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 19 |
| 2 | **ID/Mã kiểm thử** | ID-TOKEN-0019 |
| 3 | **Tên kiểm thử** | Vòng đời Refresh/Revoke Token [Actor M1 · stored token state=expired] — operation=revoke; transport=invalid-cookie-plus-valid-body; cookie takes precedence over body [ID-TOKEN-0019] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Token lifecycle matrix' khi 'State × operation × delivery method' bằng dữ liệu 'operation=revoke; transport=invalid-cookie-plus-valid-body; cookie takes precedence over body'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Actor M1; stored token state=expired; revoke action has valid access JWT |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: POST /api/auth/revoke-token; cookie/body/header source exactly as TestData; use matching refresh-token fixture. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Actor M1 · stored token state=expired — operation=revoke; transport=invalid-cookie-plus-valid-body; cookie takes precedence over body]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: Actor M1 · stored token state=expired] Fixture values: Actor M1; stored token state=expired; revoke action has valid access JWT; case input: operation=revoke; transport=invalid-cookie-plus-valid-body; cookie takes precedence over body; request/action: POST /api/auth/revoke-token; cookie/body/header source exactly as TestData; use matching refresh-token fixture |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 400. Đối chiếu JWT claims, cookie/header transport, refresh-token rotation/revocation và khả năng đăng nhập bằng mật khẩu theo tình huống; không chấp nhận token/session cũ ngoài kỳ vọng. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: 400; no other token changes [Đối chiếu cho biến thể: Actor M1 · stored token state=expired — operation=revoke; transport=invalid-cookie-plus-valid-body; cookie takes precedence over body] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: AuthController.RefreshToken/RevokeToken/Logout; AuthService token lifecycle. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 20. ID-TOKEN-0020 — Vòng đời Refresh/Revoke Token [Actor M1 · stored token state=expired] — operation=revoke; transport=no-token; cookie takes precedence over body [ID-TOKEN-0020]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 20 |
| 2 | **ID/Mã kiểm thử** | ID-TOKEN-0020 |
| 3 | **Tên kiểm thử** | Vòng đời Refresh/Revoke Token [Actor M1 · stored token state=expired] — operation=revoke; transport=no-token; cookie takes precedence over body [ID-TOKEN-0020] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Token lifecycle matrix' khi 'State × operation × delivery method' bằng dữ liệu 'operation=revoke; transport=no-token; cookie takes precedence over body'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Actor M1; stored token state=expired; revoke action has valid access JWT |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: POST /api/auth/revoke-token; cookie/body/header source exactly as TestData; use matching refresh-token fixture. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Actor M1 · stored token state=expired — operation=revoke; transport=no-token; cookie takes precedence over body]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: Actor M1 · stored token state=expired] Fixture values: Actor M1; stored token state=expired; revoke action has valid access JWT; case input: operation=revoke; transport=no-token; cookie takes precedence over body; request/action: POST /api/auth/revoke-token; cookie/body/header source exactly as TestData; use matching refresh-token fixture |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 400. Đối chiếu JWT claims, cookie/header transport, refresh-token rotation/revocation và khả năng đăng nhập bằng mật khẩu theo tình huống; không chấp nhận token/session cũ ngoài kỳ vọng. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: 400; no other token changes [Đối chiếu cho biến thể: Actor M1 · stored token state=expired — operation=revoke; transport=no-token; cookie takes precedence over body] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: AuthController.RefreshToken/RevokeToken/Logout; AuthService token lifecycle. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 21. ID-TOKEN-0021 — Vòng đời Refresh/Revoke Token [Actor M1 · stored token state=expired] — operation=logout; transport=cookie-only; cookie takes precedence over body [ID-TOKEN-0021]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 21 |
| 2 | **ID/Mã kiểm thử** | ID-TOKEN-0021 |
| 3 | **Tên kiểm thử** | Vòng đời Refresh/Revoke Token [Actor M1 · stored token state=expired] — operation=logout; transport=cookie-only; cookie takes precedence over body [ID-TOKEN-0021] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Token lifecycle matrix' khi 'State × operation × delivery method' bằng dữ liệu 'operation=logout; transport=cookie-only; cookie takes precedence over body'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Actor M1; stored token state=expired; revoke action has valid access JWT |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: POST /api/auth/logout; cookie/body/header source exactly as TestData; use matching refresh-token fixture. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Actor M1 · stored token state=expired — operation=logout; transport=cookie-only; cookie takes precedence over body]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: Actor M1 · stored token state=expired] Fixture values: Actor M1; stored token state=expired; revoke action has valid access JWT; case input: operation=logout; transport=cookie-only; cookie takes precedence over body; request/action: POST /api/auth/logout; cookie/body/header source exactly as TestData; use matching refresh-token fixture |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 200. Đối chiếu JWT claims, cookie/header transport, refresh-token rotation/revocation và khả năng đăng nhập bằng mật khẩu theo tình huống; không chấp nhận token/session cũ ngoài kỳ vọng. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: 200 idempotent; cookie cleared [Đối chiếu cho biến thể: Actor M1 · stored token state=expired — operation=logout; transport=cookie-only; cookie takes precedence over body] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: AuthController.RefreshToken/RevokeToken/Logout; AuthService token lifecycle. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 22. ID-TOKEN-0022 — Vòng đời Refresh/Revoke Token [Actor M1 · stored token state=expired] — operation=logout; transport=body-only; cookie takes precedence over body [ID-TOKEN-0022]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 22 |
| 2 | **ID/Mã kiểm thử** | ID-TOKEN-0022 |
| 3 | **Tên kiểm thử** | Vòng đời Refresh/Revoke Token [Actor M1 · stored token state=expired] — operation=logout; transport=body-only; cookie takes precedence over body [ID-TOKEN-0022] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Token lifecycle matrix' khi 'State × operation × delivery method' bằng dữ liệu 'operation=logout; transport=body-only; cookie takes precedence over body'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Actor M1; stored token state=expired; revoke action has valid access JWT |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: POST /api/auth/logout; cookie/body/header source exactly as TestData; use matching refresh-token fixture. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Actor M1 · stored token state=expired — operation=logout; transport=body-only; cookie takes precedence over body]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: Actor M1 · stored token state=expired] Fixture values: Actor M1; stored token state=expired; revoke action has valid access JWT; case input: operation=logout; transport=body-only; cookie takes precedence over body; request/action: POST /api/auth/logout; cookie/body/header source exactly as TestData; use matching refresh-token fixture |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 200. Đối chiếu JWT claims, cookie/header transport, refresh-token rotation/revocation và khả năng đăng nhập bằng mật khẩu theo tình huống; không chấp nhận token/session cũ ngoài kỳ vọng. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: 200 idempotent; cookie cleared [Đối chiếu cho biến thể: Actor M1 · stored token state=expired — operation=logout; transport=body-only; cookie takes precedence over body] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: AuthController.RefreshToken/RevokeToken/Logout; AuthService token lifecycle. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 23. ID-TOKEN-0023 — Vòng đời Refresh/Revoke Token [Actor M1 · stored token state=expired] — operation=logout; transport=invalid-cookie-plus-valid-body; cookie takes precedence over body [ID-TOKEN-0023]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 23 |
| 2 | **ID/Mã kiểm thử** | ID-TOKEN-0023 |
| 3 | **Tên kiểm thử** | Vòng đời Refresh/Revoke Token [Actor M1 · stored token state=expired] — operation=logout; transport=invalid-cookie-plus-valid-body; cookie takes precedence over body [ID-TOKEN-0023] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Token lifecycle matrix' khi 'State × operation × delivery method' bằng dữ liệu 'operation=logout; transport=invalid-cookie-plus-valid-body; cookie takes precedence over body'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Actor M1; stored token state=expired; revoke action has valid access JWT |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: POST /api/auth/logout; cookie/body/header source exactly as TestData; use matching refresh-token fixture. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Actor M1 · stored token state=expired — operation=logout; transport=invalid-cookie-plus-valid-body; cookie takes precedence over body]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: Actor M1 · stored token state=expired] Fixture values: Actor M1; stored token state=expired; revoke action has valid access JWT; case input: operation=logout; transport=invalid-cookie-plus-valid-body; cookie takes precedence over body; request/action: POST /api/auth/logout; cookie/body/header source exactly as TestData; use matching refresh-token fixture |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 200. Đối chiếu JWT claims, cookie/header transport, refresh-token rotation/revocation và khả năng đăng nhập bằng mật khẩu theo tình huống; không chấp nhận token/session cũ ngoài kỳ vọng. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: 200 idempotent; cookie cleared [Đối chiếu cho biến thể: Actor M1 · stored token state=expired — operation=logout; transport=invalid-cookie-plus-valid-body; cookie takes precedence over body] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: AuthController.RefreshToken/RevokeToken/Logout; AuthService token lifecycle. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 24. ID-TOKEN-0024 — Vòng đời Refresh/Revoke Token [Actor M1 · stored token state=expired] — operation=logout; transport=no-token; cookie takes precedence over body [ID-TOKEN-0024]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 24 |
| 2 | **ID/Mã kiểm thử** | ID-TOKEN-0024 |
| 3 | **Tên kiểm thử** | Vòng đời Refresh/Revoke Token [Actor M1 · stored token state=expired] — operation=logout; transport=no-token; cookie takes precedence over body [ID-TOKEN-0024] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Token lifecycle matrix' khi 'State × operation × delivery method' bằng dữ liệu 'operation=logout; transport=no-token; cookie takes precedence over body'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Actor M1; stored token state=expired; revoke action has valid access JWT |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: POST /api/auth/logout; cookie/body/header source exactly as TestData; use matching refresh-token fixture. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Actor M1 · stored token state=expired — operation=logout; transport=no-token; cookie takes precedence over body]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: Actor M1 · stored token state=expired] Fixture values: Actor M1; stored token state=expired; revoke action has valid access JWT; case input: operation=logout; transport=no-token; cookie takes precedence over body; request/action: POST /api/auth/logout; cookie/body/header source exactly as TestData; use matching refresh-token fixture |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 200. Đối chiếu JWT claims, cookie/header transport, refresh-token rotation/revocation và khả năng đăng nhập bằng mật khẩu theo tình huống; không chấp nhận token/session cũ ngoài kỳ vọng. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: 200 idempotent; cookie cleared [Đối chiếu cho biến thể: Actor M1 · stored token state=expired — operation=logout; transport=no-token; cookie takes precedence over body] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: AuthController.RefreshToken/RevokeToken/Logout; AuthService token lifecycle. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 25. ID-TOKEN-0025 — Vòng đời Refresh/Revoke Token [Actor M1 · stored token state=revoked] — operation=refresh; transport=cookie-only; cookie takes precedence over body [ID-TOKEN-0025]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 25 |
| 2 | **ID/Mã kiểm thử** | ID-TOKEN-0025 |
| 3 | **Tên kiểm thử** | Vòng đời Refresh/Revoke Token [Actor M1 · stored token state=revoked] — operation=refresh; transport=cookie-only; cookie takes precedence over body [ID-TOKEN-0025] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Token lifecycle matrix' khi 'State × operation × delivery method' bằng dữ liệu 'operation=refresh; transport=cookie-only; cookie takes precedence over body'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Actor M1; stored token state=revoked; revoke action has valid access JWT |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: POST /api/auth/refresh-token; cookie/body/header source exactly as TestData; use matching refresh-token fixture. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Actor M1 · stored token state=revoked — operation=refresh; transport=cookie-only; cookie takes precedence over body]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: Actor M1 · stored token state=revoked] Fixture values: Actor M1; stored token state=revoked; revoke action has valid access JWT; case input: operation=refresh; transport=cookie-only; cookie takes precedence over body; request/action: POST /api/auth/refresh-token; cookie/body/header source exactly as TestData; use matching refresh-token fixture |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 401. Đối chiếu JWT claims, cookie/header transport, refresh-token rotation/revocation và khả năng đăng nhập bằng mật khẩu theo tình huống; không chấp nhận token/session cũ ngoài kỳ vọng. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: 401; cookie cleared; no successor [Đối chiếu cho biến thể: Actor M1 · stored token state=revoked — operation=refresh; transport=cookie-only; cookie takes precedence over body] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: AuthController.RefreshToken/RevokeToken/Logout; AuthService token lifecycle. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 26. ID-TOKEN-0026 — Vòng đời Refresh/Revoke Token [Actor M1 · stored token state=revoked] — operation=refresh; transport=body-only; cookie takes precedence over body [ID-TOKEN-0026]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 26 |
| 2 | **ID/Mã kiểm thử** | ID-TOKEN-0026 |
| 3 | **Tên kiểm thử** | Vòng đời Refresh/Revoke Token [Actor M1 · stored token state=revoked] — operation=refresh; transport=body-only; cookie takes precedence over body [ID-TOKEN-0026] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Token lifecycle matrix' khi 'State × operation × delivery method' bằng dữ liệu 'operation=refresh; transport=body-only; cookie takes precedence over body'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Actor M1; stored token state=revoked; revoke action has valid access JWT |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: POST /api/auth/refresh-token; cookie/body/header source exactly as TestData; use matching refresh-token fixture. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Actor M1 · stored token state=revoked — operation=refresh; transport=body-only; cookie takes precedence over body]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: Actor M1 · stored token state=revoked] Fixture values: Actor M1; stored token state=revoked; revoke action has valid access JWT; case input: operation=refresh; transport=body-only; cookie takes precedence over body; request/action: POST /api/auth/refresh-token; cookie/body/header source exactly as TestData; use matching refresh-token fixture |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 401. Đối chiếu JWT claims, cookie/header transport, refresh-token rotation/revocation và khả năng đăng nhập bằng mật khẩu theo tình huống; không chấp nhận token/session cũ ngoài kỳ vọng. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: 401; cookie cleared; no successor [Đối chiếu cho biến thể: Actor M1 · stored token state=revoked — operation=refresh; transport=body-only; cookie takes precedence over body] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: AuthController.RefreshToken/RevokeToken/Logout; AuthService token lifecycle. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 27. ID-TOKEN-0027 — Vòng đời Refresh/Revoke Token [Actor M1 · stored token state=revoked] — operation=refresh; transport=invalid-cookie-plus-valid-body; cookie takes precedence over body [ID-TOKEN-0027]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 27 |
| 2 | **ID/Mã kiểm thử** | ID-TOKEN-0027 |
| 3 | **Tên kiểm thử** | Vòng đời Refresh/Revoke Token [Actor M1 · stored token state=revoked] — operation=refresh; transport=invalid-cookie-plus-valid-body; cookie takes precedence over body [ID-TOKEN-0027] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Token lifecycle matrix' khi 'State × operation × delivery method' bằng dữ liệu 'operation=refresh; transport=invalid-cookie-plus-valid-body; cookie takes precedence over body'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Actor M1; stored token state=revoked; revoke action has valid access JWT |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: POST /api/auth/refresh-token; cookie/body/header source exactly as TestData; use matching refresh-token fixture. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Actor M1 · stored token state=revoked — operation=refresh; transport=invalid-cookie-plus-valid-body; cookie takes precedence over body]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: Actor M1 · stored token state=revoked] Fixture values: Actor M1; stored token state=revoked; revoke action has valid access JWT; case input: operation=refresh; transport=invalid-cookie-plus-valid-body; cookie takes precedence over body; request/action: POST /api/auth/refresh-token; cookie/body/header source exactly as TestData; use matching refresh-token fixture |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 401. Đối chiếu JWT claims, cookie/header transport, refresh-token rotation/revocation và khả năng đăng nhập bằng mật khẩu theo tình huống; không chấp nhận token/session cũ ngoài kỳ vọng. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: 401; cookie cleared; no successor [Đối chiếu cho biến thể: Actor M1 · stored token state=revoked — operation=refresh; transport=invalid-cookie-plus-valid-body; cookie takes precedence over body] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: AuthController.RefreshToken/RevokeToken/Logout; AuthService token lifecycle. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 28. ID-TOKEN-0028 — Vòng đời Refresh/Revoke Token [Actor M1 · stored token state=revoked] — operation=refresh; transport=no-token; cookie takes precedence over body [ID-TOKEN-0028]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 28 |
| 2 | **ID/Mã kiểm thử** | ID-TOKEN-0028 |
| 3 | **Tên kiểm thử** | Vòng đời Refresh/Revoke Token [Actor M1 · stored token state=revoked] — operation=refresh; transport=no-token; cookie takes precedence over body [ID-TOKEN-0028] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Token lifecycle matrix' khi 'State × operation × delivery method' bằng dữ liệu 'operation=refresh; transport=no-token; cookie takes precedence over body'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Actor M1; stored token state=revoked; revoke action has valid access JWT |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: POST /api/auth/refresh-token; cookie/body/header source exactly as TestData; use matching refresh-token fixture. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Actor M1 · stored token state=revoked — operation=refresh; transport=no-token; cookie takes precedence over body]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: Actor M1 · stored token state=revoked] Fixture values: Actor M1; stored token state=revoked; revoke action has valid access JWT; case input: operation=refresh; transport=no-token; cookie takes precedence over body; request/action: POST /api/auth/refresh-token; cookie/body/header source exactly as TestData; use matching refresh-token fixture |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 400. Đối chiếu JWT claims, cookie/header transport, refresh-token rotation/revocation và khả năng đăng nhập bằng mật khẩu theo tình huống; không chấp nhận token/session cũ ngoài kỳ vọng. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: 400; token required [Đối chiếu cho biến thể: Actor M1 · stored token state=revoked — operation=refresh; transport=no-token; cookie takes precedence over body] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: AuthController.RefreshToken/RevokeToken/Logout; AuthService token lifecycle. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 29. ID-TOKEN-0029 — Vòng đời Refresh/Revoke Token [Actor M1 · stored token state=revoked] — operation=revoke; transport=cookie-only; cookie takes precedence over body [ID-TOKEN-0029]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 29 |
| 2 | **ID/Mã kiểm thử** | ID-TOKEN-0029 |
| 3 | **Tên kiểm thử** | Vòng đời Refresh/Revoke Token [Actor M1 · stored token state=revoked] — operation=revoke; transport=cookie-only; cookie takes precedence over body [ID-TOKEN-0029] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Token lifecycle matrix' khi 'State × operation × delivery method' bằng dữ liệu 'operation=revoke; transport=cookie-only; cookie takes precedence over body'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Actor M1; stored token state=revoked; revoke action has valid access JWT |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: POST /api/auth/revoke-token; cookie/body/header source exactly as TestData; use matching refresh-token fixture. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Actor M1 · stored token state=revoked — operation=revoke; transport=cookie-only; cookie takes precedence over body]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: Actor M1 · stored token state=revoked] Fixture values: Actor M1; stored token state=revoked; revoke action has valid access JWT; case input: operation=revoke; transport=cookie-only; cookie takes precedence over body; request/action: POST /api/auth/revoke-token; cookie/body/header source exactly as TestData; use matching refresh-token fixture |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 400. Đối chiếu JWT claims, cookie/header transport, refresh-token rotation/revocation và khả năng đăng nhập bằng mật khẩu theo tình huống; không chấp nhận token/session cũ ngoài kỳ vọng. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: 400; no other token changes [Đối chiếu cho biến thể: Actor M1 · stored token state=revoked — operation=revoke; transport=cookie-only; cookie takes precedence over body] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: AuthController.RefreshToken/RevokeToken/Logout; AuthService token lifecycle. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 30. ID-TOKEN-0030 — Vòng đời Refresh/Revoke Token [Actor M1 · stored token state=revoked] — operation=revoke; transport=body-only; cookie takes precedence over body [ID-TOKEN-0030]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 30 |
| 2 | **ID/Mã kiểm thử** | ID-TOKEN-0030 |
| 3 | **Tên kiểm thử** | Vòng đời Refresh/Revoke Token [Actor M1 · stored token state=revoked] — operation=revoke; transport=body-only; cookie takes precedence over body [ID-TOKEN-0030] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Token lifecycle matrix' khi 'State × operation × delivery method' bằng dữ liệu 'operation=revoke; transport=body-only; cookie takes precedence over body'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Actor M1; stored token state=revoked; revoke action has valid access JWT |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: POST /api/auth/revoke-token; cookie/body/header source exactly as TestData; use matching refresh-token fixture. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Actor M1 · stored token state=revoked — operation=revoke; transport=body-only; cookie takes precedence over body]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: Actor M1 · stored token state=revoked] Fixture values: Actor M1; stored token state=revoked; revoke action has valid access JWT; case input: operation=revoke; transport=body-only; cookie takes precedence over body; request/action: POST /api/auth/revoke-token; cookie/body/header source exactly as TestData; use matching refresh-token fixture |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 400. Đối chiếu JWT claims, cookie/header transport, refresh-token rotation/revocation và khả năng đăng nhập bằng mật khẩu theo tình huống; không chấp nhận token/session cũ ngoài kỳ vọng. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: 400; no other token changes [Đối chiếu cho biến thể: Actor M1 · stored token state=revoked — operation=revoke; transport=body-only; cookie takes precedence over body] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: AuthController.RefreshToken/RevokeToken/Logout; AuthService token lifecycle. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 31. ID-TOKEN-0031 — Vòng đời Refresh/Revoke Token [Actor M1 · stored token state=revoked] — operation=revoke; transport=invalid-cookie-plus-valid-body; cookie takes precedence over body [ID-TOKEN-0031]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 31 |
| 2 | **ID/Mã kiểm thử** | ID-TOKEN-0031 |
| 3 | **Tên kiểm thử** | Vòng đời Refresh/Revoke Token [Actor M1 · stored token state=revoked] — operation=revoke; transport=invalid-cookie-plus-valid-body; cookie takes precedence over body [ID-TOKEN-0031] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Token lifecycle matrix' khi 'State × operation × delivery method' bằng dữ liệu 'operation=revoke; transport=invalid-cookie-plus-valid-body; cookie takes precedence over body'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Actor M1; stored token state=revoked; revoke action has valid access JWT |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: POST /api/auth/revoke-token; cookie/body/header source exactly as TestData; use matching refresh-token fixture. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Actor M1 · stored token state=revoked — operation=revoke; transport=invalid-cookie-plus-valid-body; cookie takes precedence over body]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: Actor M1 · stored token state=revoked] Fixture values: Actor M1; stored token state=revoked; revoke action has valid access JWT; case input: operation=revoke; transport=invalid-cookie-plus-valid-body; cookie takes precedence over body; request/action: POST /api/auth/revoke-token; cookie/body/header source exactly as TestData; use matching refresh-token fixture |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 400. Đối chiếu JWT claims, cookie/header transport, refresh-token rotation/revocation và khả năng đăng nhập bằng mật khẩu theo tình huống; không chấp nhận token/session cũ ngoài kỳ vọng. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: 400; no other token changes [Đối chiếu cho biến thể: Actor M1 · stored token state=revoked — operation=revoke; transport=invalid-cookie-plus-valid-body; cookie takes precedence over body] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: AuthController.RefreshToken/RevokeToken/Logout; AuthService token lifecycle. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 32. ID-TOKEN-0032 — Vòng đời Refresh/Revoke Token [Actor M1 · stored token state=revoked] — operation=revoke; transport=no-token; cookie takes precedence over body [ID-TOKEN-0032]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 32 |
| 2 | **ID/Mã kiểm thử** | ID-TOKEN-0032 |
| 3 | **Tên kiểm thử** | Vòng đời Refresh/Revoke Token [Actor M1 · stored token state=revoked] — operation=revoke; transport=no-token; cookie takes precedence over body [ID-TOKEN-0032] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Token lifecycle matrix' khi 'State × operation × delivery method' bằng dữ liệu 'operation=revoke; transport=no-token; cookie takes precedence over body'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Actor M1; stored token state=revoked; revoke action has valid access JWT |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: POST /api/auth/revoke-token; cookie/body/header source exactly as TestData; use matching refresh-token fixture. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Actor M1 · stored token state=revoked — operation=revoke; transport=no-token; cookie takes precedence over body]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: Actor M1 · stored token state=revoked] Fixture values: Actor M1; stored token state=revoked; revoke action has valid access JWT; case input: operation=revoke; transport=no-token; cookie takes precedence over body; request/action: POST /api/auth/revoke-token; cookie/body/header source exactly as TestData; use matching refresh-token fixture |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 400. Đối chiếu JWT claims, cookie/header transport, refresh-token rotation/revocation và khả năng đăng nhập bằng mật khẩu theo tình huống; không chấp nhận token/session cũ ngoài kỳ vọng. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: 400; no other token changes [Đối chiếu cho biến thể: Actor M1 · stored token state=revoked — operation=revoke; transport=no-token; cookie takes precedence over body] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: AuthController.RefreshToken/RevokeToken/Logout; AuthService token lifecycle. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 33. ID-TOKEN-0033 — Vòng đời Refresh/Revoke Token [Actor M1 · stored token state=revoked] — operation=logout; transport=cookie-only; cookie takes precedence over body [ID-TOKEN-0033]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 33 |
| 2 | **ID/Mã kiểm thử** | ID-TOKEN-0033 |
| 3 | **Tên kiểm thử** | Vòng đời Refresh/Revoke Token [Actor M1 · stored token state=revoked] — operation=logout; transport=cookie-only; cookie takes precedence over body [ID-TOKEN-0033] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Token lifecycle matrix' khi 'State × operation × delivery method' bằng dữ liệu 'operation=logout; transport=cookie-only; cookie takes precedence over body'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Actor M1; stored token state=revoked; revoke action has valid access JWT |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: POST /api/auth/logout; cookie/body/header source exactly as TestData; use matching refresh-token fixture. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Actor M1 · stored token state=revoked — operation=logout; transport=cookie-only; cookie takes precedence over body]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: Actor M1 · stored token state=revoked] Fixture values: Actor M1; stored token state=revoked; revoke action has valid access JWT; case input: operation=logout; transport=cookie-only; cookie takes precedence over body; request/action: POST /api/auth/logout; cookie/body/header source exactly as TestData; use matching refresh-token fixture |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 200. Đối chiếu JWT claims, cookie/header transport, refresh-token rotation/revocation và khả năng đăng nhập bằng mật khẩu theo tình huống; không chấp nhận token/session cũ ngoài kỳ vọng. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: 200 idempotent; cookie cleared [Đối chiếu cho biến thể: Actor M1 · stored token state=revoked — operation=logout; transport=cookie-only; cookie takes precedence over body] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: AuthController.RefreshToken/RevokeToken/Logout; AuthService token lifecycle. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 34. ID-TOKEN-0034 — Vòng đời Refresh/Revoke Token [Actor M1 · stored token state=revoked] — operation=logout; transport=body-only; cookie takes precedence over body [ID-TOKEN-0034]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 34 |
| 2 | **ID/Mã kiểm thử** | ID-TOKEN-0034 |
| 3 | **Tên kiểm thử** | Vòng đời Refresh/Revoke Token [Actor M1 · stored token state=revoked] — operation=logout; transport=body-only; cookie takes precedence over body [ID-TOKEN-0034] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Token lifecycle matrix' khi 'State × operation × delivery method' bằng dữ liệu 'operation=logout; transport=body-only; cookie takes precedence over body'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Actor M1; stored token state=revoked; revoke action has valid access JWT |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: POST /api/auth/logout; cookie/body/header source exactly as TestData; use matching refresh-token fixture. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Actor M1 · stored token state=revoked — operation=logout; transport=body-only; cookie takes precedence over body]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: Actor M1 · stored token state=revoked] Fixture values: Actor M1; stored token state=revoked; revoke action has valid access JWT; case input: operation=logout; transport=body-only; cookie takes precedence over body; request/action: POST /api/auth/logout; cookie/body/header source exactly as TestData; use matching refresh-token fixture |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 200. Đối chiếu JWT claims, cookie/header transport, refresh-token rotation/revocation và khả năng đăng nhập bằng mật khẩu theo tình huống; không chấp nhận token/session cũ ngoài kỳ vọng. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: 200 idempotent; cookie cleared [Đối chiếu cho biến thể: Actor M1 · stored token state=revoked — operation=logout; transport=body-only; cookie takes precedence over body] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: AuthController.RefreshToken/RevokeToken/Logout; AuthService token lifecycle. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 35. ID-TOKEN-0035 — Vòng đời Refresh/Revoke Token [Actor M1 · stored token state=revoked] — operation=logout; transport=invalid-cookie-plus-valid-body; cookie takes precedence over body [ID-TOKEN-0035]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 35 |
| 2 | **ID/Mã kiểm thử** | ID-TOKEN-0035 |
| 3 | **Tên kiểm thử** | Vòng đời Refresh/Revoke Token [Actor M1 · stored token state=revoked] — operation=logout; transport=invalid-cookie-plus-valid-body; cookie takes precedence over body [ID-TOKEN-0035] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Token lifecycle matrix' khi 'State × operation × delivery method' bằng dữ liệu 'operation=logout; transport=invalid-cookie-plus-valid-body; cookie takes precedence over body'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Actor M1; stored token state=revoked; revoke action has valid access JWT |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: POST /api/auth/logout; cookie/body/header source exactly as TestData; use matching refresh-token fixture. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Actor M1 · stored token state=revoked — operation=logout; transport=invalid-cookie-plus-valid-body; cookie takes precedence over body]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: Actor M1 · stored token state=revoked] Fixture values: Actor M1; stored token state=revoked; revoke action has valid access JWT; case input: operation=logout; transport=invalid-cookie-plus-valid-body; cookie takes precedence over body; request/action: POST /api/auth/logout; cookie/body/header source exactly as TestData; use matching refresh-token fixture |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 200. Đối chiếu JWT claims, cookie/header transport, refresh-token rotation/revocation và khả năng đăng nhập bằng mật khẩu theo tình huống; không chấp nhận token/session cũ ngoài kỳ vọng. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: 200 idempotent; cookie cleared [Đối chiếu cho biến thể: Actor M1 · stored token state=revoked — operation=logout; transport=invalid-cookie-plus-valid-body; cookie takes precedence over body] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: AuthController.RefreshToken/RevokeToken/Logout; AuthService token lifecycle. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 36. ID-TOKEN-0036 — Vòng đời Refresh/Revoke Token [Actor M1 · stored token state=revoked] — operation=logout; transport=no-token; cookie takes precedence over body [ID-TOKEN-0036]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 36 |
| 2 | **ID/Mã kiểm thử** | ID-TOKEN-0036 |
| 3 | **Tên kiểm thử** | Vòng đời Refresh/Revoke Token [Actor M1 · stored token state=revoked] — operation=logout; transport=no-token; cookie takes precedence over body [ID-TOKEN-0036] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Token lifecycle matrix' khi 'State × operation × delivery method' bằng dữ liệu 'operation=logout; transport=no-token; cookie takes precedence over body'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Actor M1; stored token state=revoked; revoke action has valid access JWT |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: POST /api/auth/logout; cookie/body/header source exactly as TestData; use matching refresh-token fixture. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Actor M1 · stored token state=revoked — operation=logout; transport=no-token; cookie takes precedence over body]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: Actor M1 · stored token state=revoked] Fixture values: Actor M1; stored token state=revoked; revoke action has valid access JWT; case input: operation=logout; transport=no-token; cookie takes precedence over body; request/action: POST /api/auth/logout; cookie/body/header source exactly as TestData; use matching refresh-token fixture |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 200. Đối chiếu JWT claims, cookie/header transport, refresh-token rotation/revocation và khả năng đăng nhập bằng mật khẩu theo tình huống; không chấp nhận token/session cũ ngoài kỳ vọng. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: 200 idempotent; cookie cleared [Đối chiếu cho biến thể: Actor M1 · stored token state=revoked — operation=logout; transport=no-token; cookie takes precedence over body] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: AuthController.RefreshToken/RevokeToken/Logout; AuthService token lifecycle. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 37. ID-TOKEN-0037 — Vòng đời Refresh/Revoke Token [Actor M1 · stored token state=unknown] — operation=refresh; transport=cookie-only; cookie takes precedence over body [ID-TOKEN-0037]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 37 |
| 2 | **ID/Mã kiểm thử** | ID-TOKEN-0037 |
| 3 | **Tên kiểm thử** | Vòng đời Refresh/Revoke Token [Actor M1 · stored token state=unknown] — operation=refresh; transport=cookie-only; cookie takes precedence over body [ID-TOKEN-0037] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Token lifecycle matrix' khi 'State × operation × delivery method' bằng dữ liệu 'operation=refresh; transport=cookie-only; cookie takes precedence over body'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Actor M1; stored token state=unknown; revoke action has valid access JWT |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: POST /api/auth/refresh-token; cookie/body/header source exactly as TestData; use matching refresh-token fixture. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Actor M1 · stored token state=unknown — operation=refresh; transport=cookie-only; cookie takes precedence over body]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: Actor M1 · stored token state=unknown] Fixture values: Actor M1; stored token state=unknown; revoke action has valid access JWT; case input: operation=refresh; transport=cookie-only; cookie takes precedence over body; request/action: POST /api/auth/refresh-token; cookie/body/header source exactly as TestData; use matching refresh-token fixture |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 401. Đối chiếu JWT claims, cookie/header transport, refresh-token rotation/revocation và khả năng đăng nhập bằng mật khẩu theo tình huống; không chấp nhận token/session cũ ngoài kỳ vọng. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: 401; cookie cleared; no successor [Đối chiếu cho biến thể: Actor M1 · stored token state=unknown — operation=refresh; transport=cookie-only; cookie takes precedence over body] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: AuthController.RefreshToken/RevokeToken/Logout; AuthService token lifecycle. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 38. ID-TOKEN-0038 — Vòng đời Refresh/Revoke Token [Actor M1 · stored token state=unknown] — operation=refresh; transport=body-only; cookie takes precedence over body [ID-TOKEN-0038]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 38 |
| 2 | **ID/Mã kiểm thử** | ID-TOKEN-0038 |
| 3 | **Tên kiểm thử** | Vòng đời Refresh/Revoke Token [Actor M1 · stored token state=unknown] — operation=refresh; transport=body-only; cookie takes precedence over body [ID-TOKEN-0038] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Token lifecycle matrix' khi 'State × operation × delivery method' bằng dữ liệu 'operation=refresh; transport=body-only; cookie takes precedence over body'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Actor M1; stored token state=unknown; revoke action has valid access JWT |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: POST /api/auth/refresh-token; cookie/body/header source exactly as TestData; use matching refresh-token fixture. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Actor M1 · stored token state=unknown — operation=refresh; transport=body-only; cookie takes precedence over body]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: Actor M1 · stored token state=unknown] Fixture values: Actor M1; stored token state=unknown; revoke action has valid access JWT; case input: operation=refresh; transport=body-only; cookie takes precedence over body; request/action: POST /api/auth/refresh-token; cookie/body/header source exactly as TestData; use matching refresh-token fixture |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 401. Đối chiếu JWT claims, cookie/header transport, refresh-token rotation/revocation và khả năng đăng nhập bằng mật khẩu theo tình huống; không chấp nhận token/session cũ ngoài kỳ vọng. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: 401; cookie cleared; no successor [Đối chiếu cho biến thể: Actor M1 · stored token state=unknown — operation=refresh; transport=body-only; cookie takes precedence over body] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: AuthController.RefreshToken/RevokeToken/Logout; AuthService token lifecycle. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 39. ID-TOKEN-0039 — Vòng đời Refresh/Revoke Token [Actor M1 · stored token state=unknown] — operation=refresh; transport=invalid-cookie-plus-valid-body; cookie takes precedence over body [ID-TOKEN-0039]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 39 |
| 2 | **ID/Mã kiểm thử** | ID-TOKEN-0039 |
| 3 | **Tên kiểm thử** | Vòng đời Refresh/Revoke Token [Actor M1 · stored token state=unknown] — operation=refresh; transport=invalid-cookie-plus-valid-body; cookie takes precedence over body [ID-TOKEN-0039] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Token lifecycle matrix' khi 'State × operation × delivery method' bằng dữ liệu 'operation=refresh; transport=invalid-cookie-plus-valid-body; cookie takes precedence over body'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Actor M1; stored token state=unknown; revoke action has valid access JWT |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: POST /api/auth/refresh-token; cookie/body/header source exactly as TestData; use matching refresh-token fixture. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Actor M1 · stored token state=unknown — operation=refresh; transport=invalid-cookie-plus-valid-body; cookie takes precedence over body]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: Actor M1 · stored token state=unknown] Fixture values: Actor M1; stored token state=unknown; revoke action has valid access JWT; case input: operation=refresh; transport=invalid-cookie-plus-valid-body; cookie takes precedence over body; request/action: POST /api/auth/refresh-token; cookie/body/header source exactly as TestData; use matching refresh-token fixture |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 401. Đối chiếu JWT claims, cookie/header transport, refresh-token rotation/revocation và khả năng đăng nhập bằng mật khẩu theo tình huống; không chấp nhận token/session cũ ngoài kỳ vọng. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: 401; cookie cleared; no successor [Đối chiếu cho biến thể: Actor M1 · stored token state=unknown — operation=refresh; transport=invalid-cookie-plus-valid-body; cookie takes precedence over body] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: AuthController.RefreshToken/RevokeToken/Logout; AuthService token lifecycle. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 40. ID-TOKEN-0040 — Vòng đời Refresh/Revoke Token [Actor M1 · stored token state=unknown] — operation=refresh; transport=no-token; cookie takes precedence over body [ID-TOKEN-0040]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 40 |
| 2 | **ID/Mã kiểm thử** | ID-TOKEN-0040 |
| 3 | **Tên kiểm thử** | Vòng đời Refresh/Revoke Token [Actor M1 · stored token state=unknown] — operation=refresh; transport=no-token; cookie takes precedence over body [ID-TOKEN-0040] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Token lifecycle matrix' khi 'State × operation × delivery method' bằng dữ liệu 'operation=refresh; transport=no-token; cookie takes precedence over body'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Actor M1; stored token state=unknown; revoke action has valid access JWT |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: POST /api/auth/refresh-token; cookie/body/header source exactly as TestData; use matching refresh-token fixture. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Actor M1 · stored token state=unknown — operation=refresh; transport=no-token; cookie takes precedence over body]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: Actor M1 · stored token state=unknown] Fixture values: Actor M1; stored token state=unknown; revoke action has valid access JWT; case input: operation=refresh; transport=no-token; cookie takes precedence over body; request/action: POST /api/auth/refresh-token; cookie/body/header source exactly as TestData; use matching refresh-token fixture |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 400. Đối chiếu JWT claims, cookie/header transport, refresh-token rotation/revocation và khả năng đăng nhập bằng mật khẩu theo tình huống; không chấp nhận token/session cũ ngoài kỳ vọng. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: 400; token required [Đối chiếu cho biến thể: Actor M1 · stored token state=unknown — operation=refresh; transport=no-token; cookie takes precedence over body] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: AuthController.RefreshToken/RevokeToken/Logout; AuthService token lifecycle. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 41. ID-TOKEN-0041 — Vòng đời Refresh/Revoke Token [Actor M1 · stored token state=unknown] — operation=revoke; transport=cookie-only; cookie takes precedence over body [ID-TOKEN-0041]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 41 |
| 2 | **ID/Mã kiểm thử** | ID-TOKEN-0041 |
| 3 | **Tên kiểm thử** | Vòng đời Refresh/Revoke Token [Actor M1 · stored token state=unknown] — operation=revoke; transport=cookie-only; cookie takes precedence over body [ID-TOKEN-0041] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Token lifecycle matrix' khi 'State × operation × delivery method' bằng dữ liệu 'operation=revoke; transport=cookie-only; cookie takes precedence over body'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Actor M1; stored token state=unknown; revoke action has valid access JWT |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: POST /api/auth/revoke-token; cookie/body/header source exactly as TestData; use matching refresh-token fixture. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Actor M1 · stored token state=unknown — operation=revoke; transport=cookie-only; cookie takes precedence over body]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: Actor M1 · stored token state=unknown] Fixture values: Actor M1; stored token state=unknown; revoke action has valid access JWT; case input: operation=revoke; transport=cookie-only; cookie takes precedence over body; request/action: POST /api/auth/revoke-token; cookie/body/header source exactly as TestData; use matching refresh-token fixture |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 400. Đối chiếu JWT claims, cookie/header transport, refresh-token rotation/revocation và khả năng đăng nhập bằng mật khẩu theo tình huống; không chấp nhận token/session cũ ngoài kỳ vọng. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: 400; no other token changes [Đối chiếu cho biến thể: Actor M1 · stored token state=unknown — operation=revoke; transport=cookie-only; cookie takes precedence over body] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: AuthController.RefreshToken/RevokeToken/Logout; AuthService token lifecycle. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 42. ID-TOKEN-0042 — Vòng đời Refresh/Revoke Token [Actor M1 · stored token state=unknown] — operation=revoke; transport=body-only; cookie takes precedence over body [ID-TOKEN-0042]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 42 |
| 2 | **ID/Mã kiểm thử** | ID-TOKEN-0042 |
| 3 | **Tên kiểm thử** | Vòng đời Refresh/Revoke Token [Actor M1 · stored token state=unknown] — operation=revoke; transport=body-only; cookie takes precedence over body [ID-TOKEN-0042] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Token lifecycle matrix' khi 'State × operation × delivery method' bằng dữ liệu 'operation=revoke; transport=body-only; cookie takes precedence over body'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Actor M1; stored token state=unknown; revoke action has valid access JWT |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: POST /api/auth/revoke-token; cookie/body/header source exactly as TestData; use matching refresh-token fixture. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Actor M1 · stored token state=unknown — operation=revoke; transport=body-only; cookie takes precedence over body]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: Actor M1 · stored token state=unknown] Fixture values: Actor M1; stored token state=unknown; revoke action has valid access JWT; case input: operation=revoke; transport=body-only; cookie takes precedence over body; request/action: POST /api/auth/revoke-token; cookie/body/header source exactly as TestData; use matching refresh-token fixture |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 400. Đối chiếu JWT claims, cookie/header transport, refresh-token rotation/revocation và khả năng đăng nhập bằng mật khẩu theo tình huống; không chấp nhận token/session cũ ngoài kỳ vọng. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: 400; no other token changes [Đối chiếu cho biến thể: Actor M1 · stored token state=unknown — operation=revoke; transport=body-only; cookie takes precedence over body] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: AuthController.RefreshToken/RevokeToken/Logout; AuthService token lifecycle. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 43. ID-TOKEN-0043 — Vòng đời Refresh/Revoke Token [Actor M1 · stored token state=unknown] — operation=revoke; transport=invalid-cookie-plus-valid-body; cookie takes precedence over body [ID-TOKEN-0043]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 43 |
| 2 | **ID/Mã kiểm thử** | ID-TOKEN-0043 |
| 3 | **Tên kiểm thử** | Vòng đời Refresh/Revoke Token [Actor M1 · stored token state=unknown] — operation=revoke; transport=invalid-cookie-plus-valid-body; cookie takes precedence over body [ID-TOKEN-0043] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Token lifecycle matrix' khi 'State × operation × delivery method' bằng dữ liệu 'operation=revoke; transport=invalid-cookie-plus-valid-body; cookie takes precedence over body'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Actor M1; stored token state=unknown; revoke action has valid access JWT |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: POST /api/auth/revoke-token; cookie/body/header source exactly as TestData; use matching refresh-token fixture. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Actor M1 · stored token state=unknown — operation=revoke; transport=invalid-cookie-plus-valid-body; cookie takes precedence over body]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: Actor M1 · stored token state=unknown] Fixture values: Actor M1; stored token state=unknown; revoke action has valid access JWT; case input: operation=revoke; transport=invalid-cookie-plus-valid-body; cookie takes precedence over body; request/action: POST /api/auth/revoke-token; cookie/body/header source exactly as TestData; use matching refresh-token fixture |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 400. Đối chiếu JWT claims, cookie/header transport, refresh-token rotation/revocation và khả năng đăng nhập bằng mật khẩu theo tình huống; không chấp nhận token/session cũ ngoài kỳ vọng. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: 400; no other token changes [Đối chiếu cho biến thể: Actor M1 · stored token state=unknown — operation=revoke; transport=invalid-cookie-plus-valid-body; cookie takes precedence over body] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: AuthController.RefreshToken/RevokeToken/Logout; AuthService token lifecycle. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 44. ID-TOKEN-0044 — Vòng đời Refresh/Revoke Token [Actor M1 · stored token state=unknown] — operation=revoke; transport=no-token; cookie takes precedence over body [ID-TOKEN-0044]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 44 |
| 2 | **ID/Mã kiểm thử** | ID-TOKEN-0044 |
| 3 | **Tên kiểm thử** | Vòng đời Refresh/Revoke Token [Actor M1 · stored token state=unknown] — operation=revoke; transport=no-token; cookie takes precedence over body [ID-TOKEN-0044] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Token lifecycle matrix' khi 'State × operation × delivery method' bằng dữ liệu 'operation=revoke; transport=no-token; cookie takes precedence over body'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Actor M1; stored token state=unknown; revoke action has valid access JWT |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: POST /api/auth/revoke-token; cookie/body/header source exactly as TestData; use matching refresh-token fixture. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Actor M1 · stored token state=unknown — operation=revoke; transport=no-token; cookie takes precedence over body]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: Actor M1 · stored token state=unknown] Fixture values: Actor M1; stored token state=unknown; revoke action has valid access JWT; case input: operation=revoke; transport=no-token; cookie takes precedence over body; request/action: POST /api/auth/revoke-token; cookie/body/header source exactly as TestData; use matching refresh-token fixture |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 400. Đối chiếu JWT claims, cookie/header transport, refresh-token rotation/revocation và khả năng đăng nhập bằng mật khẩu theo tình huống; không chấp nhận token/session cũ ngoài kỳ vọng. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: 400; no other token changes [Đối chiếu cho biến thể: Actor M1 · stored token state=unknown — operation=revoke; transport=no-token; cookie takes precedence over body] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: AuthController.RefreshToken/RevokeToken/Logout; AuthService token lifecycle. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 45. ID-TOKEN-0045 — Vòng đời Refresh/Revoke Token [Actor M1 · stored token state=unknown] — operation=logout; transport=cookie-only; cookie takes precedence over body [ID-TOKEN-0045]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 45 |
| 2 | **ID/Mã kiểm thử** | ID-TOKEN-0045 |
| 3 | **Tên kiểm thử** | Vòng đời Refresh/Revoke Token [Actor M1 · stored token state=unknown] — operation=logout; transport=cookie-only; cookie takes precedence over body [ID-TOKEN-0045] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Token lifecycle matrix' khi 'State × operation × delivery method' bằng dữ liệu 'operation=logout; transport=cookie-only; cookie takes precedence over body'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Actor M1; stored token state=unknown; revoke action has valid access JWT |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: POST /api/auth/logout; cookie/body/header source exactly as TestData; use matching refresh-token fixture. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Actor M1 · stored token state=unknown — operation=logout; transport=cookie-only; cookie takes precedence over body]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: Actor M1 · stored token state=unknown] Fixture values: Actor M1; stored token state=unknown; revoke action has valid access JWT; case input: operation=logout; transport=cookie-only; cookie takes precedence over body; request/action: POST /api/auth/logout; cookie/body/header source exactly as TestData; use matching refresh-token fixture |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 200. Đối chiếu JWT claims, cookie/header transport, refresh-token rotation/revocation và khả năng đăng nhập bằng mật khẩu theo tình huống; không chấp nhận token/session cũ ngoài kỳ vọng. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: 200 idempotent; cookie cleared [Đối chiếu cho biến thể: Actor M1 · stored token state=unknown — operation=logout; transport=cookie-only; cookie takes precedence over body] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: AuthController.RefreshToken/RevokeToken/Logout; AuthService token lifecycle. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 46. ID-TOKEN-0046 — Vòng đời Refresh/Revoke Token [Actor M1 · stored token state=unknown] — operation=logout; transport=body-only; cookie takes precedence over body [ID-TOKEN-0046]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 46 |
| 2 | **ID/Mã kiểm thử** | ID-TOKEN-0046 |
| 3 | **Tên kiểm thử** | Vòng đời Refresh/Revoke Token [Actor M1 · stored token state=unknown] — operation=logout; transport=body-only; cookie takes precedence over body [ID-TOKEN-0046] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Token lifecycle matrix' khi 'State × operation × delivery method' bằng dữ liệu 'operation=logout; transport=body-only; cookie takes precedence over body'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Actor M1; stored token state=unknown; revoke action has valid access JWT |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: POST /api/auth/logout; cookie/body/header source exactly as TestData; use matching refresh-token fixture. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Actor M1 · stored token state=unknown — operation=logout; transport=body-only; cookie takes precedence over body]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: Actor M1 · stored token state=unknown] Fixture values: Actor M1; stored token state=unknown; revoke action has valid access JWT; case input: operation=logout; transport=body-only; cookie takes precedence over body; request/action: POST /api/auth/logout; cookie/body/header source exactly as TestData; use matching refresh-token fixture |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 200. Đối chiếu JWT claims, cookie/header transport, refresh-token rotation/revocation và khả năng đăng nhập bằng mật khẩu theo tình huống; không chấp nhận token/session cũ ngoài kỳ vọng. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: 200 idempotent; cookie cleared [Đối chiếu cho biến thể: Actor M1 · stored token state=unknown — operation=logout; transport=body-only; cookie takes precedence over body] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: AuthController.RefreshToken/RevokeToken/Logout; AuthService token lifecycle. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 47. ID-TOKEN-0047 — Vòng đời Refresh/Revoke Token [Actor M1 · stored token state=unknown] — operation=logout; transport=invalid-cookie-plus-valid-body; cookie takes precedence over body [ID-TOKEN-0047]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 47 |
| 2 | **ID/Mã kiểm thử** | ID-TOKEN-0047 |
| 3 | **Tên kiểm thử** | Vòng đời Refresh/Revoke Token [Actor M1 · stored token state=unknown] — operation=logout; transport=invalid-cookie-plus-valid-body; cookie takes precedence over body [ID-TOKEN-0047] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Token lifecycle matrix' khi 'State × operation × delivery method' bằng dữ liệu 'operation=logout; transport=invalid-cookie-plus-valid-body; cookie takes precedence over body'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Actor M1; stored token state=unknown; revoke action has valid access JWT |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: POST /api/auth/logout; cookie/body/header source exactly as TestData; use matching refresh-token fixture. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Actor M1 · stored token state=unknown — operation=logout; transport=invalid-cookie-plus-valid-body; cookie takes precedence over body]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: Actor M1 · stored token state=unknown] Fixture values: Actor M1; stored token state=unknown; revoke action has valid access JWT; case input: operation=logout; transport=invalid-cookie-plus-valid-body; cookie takes precedence over body; request/action: POST /api/auth/logout; cookie/body/header source exactly as TestData; use matching refresh-token fixture |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 200. Đối chiếu JWT claims, cookie/header transport, refresh-token rotation/revocation và khả năng đăng nhập bằng mật khẩu theo tình huống; không chấp nhận token/session cũ ngoài kỳ vọng. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: 200 idempotent; cookie cleared [Đối chiếu cho biến thể: Actor M1 · stored token state=unknown — operation=logout; transport=invalid-cookie-plus-valid-body; cookie takes precedence over body] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: AuthController.RefreshToken/RevokeToken/Logout; AuthService token lifecycle. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 48. ID-TOKEN-0048 — Vòng đời Refresh/Revoke Token [Actor M1 · stored token state=unknown] — operation=logout; transport=no-token; cookie takes precedence over body [ID-TOKEN-0048]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 48 |
| 2 | **ID/Mã kiểm thử** | ID-TOKEN-0048 |
| 3 | **Tên kiểm thử** | Vòng đời Refresh/Revoke Token [Actor M1 · stored token state=unknown] — operation=logout; transport=no-token; cookie takes precedence over body [ID-TOKEN-0048] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Token lifecycle matrix' khi 'State × operation × delivery method' bằng dữ liệu 'operation=logout; transport=no-token; cookie takes precedence over body'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Actor M1; stored token state=unknown; revoke action has valid access JWT |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: POST /api/auth/logout; cookie/body/header source exactly as TestData; use matching refresh-token fixture. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Actor M1 · stored token state=unknown — operation=logout; transport=no-token; cookie takes precedence over body]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: Actor M1 · stored token state=unknown] Fixture values: Actor M1; stored token state=unknown; revoke action has valid access JWT; case input: operation=logout; transport=no-token; cookie takes precedence over body; request/action: POST /api/auth/logout; cookie/body/header source exactly as TestData; use matching refresh-token fixture |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 200. Đối chiếu JWT claims, cookie/header transport, refresh-token rotation/revocation và khả năng đăng nhập bằng mật khẩu theo tình huống; không chấp nhận token/session cũ ngoài kỳ vọng. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: 200 idempotent; cookie cleared [Đối chiếu cho biến thể: Actor M1 · stored token state=unknown — operation=logout; transport=no-token; cookie takes precedence over body] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: AuthController.RefreshToken/RevokeToken/Logout; AuthService token lifecycle. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 49. ID-TOKEN-0049 — Vòng đời Refresh/Revoke Token [Actor M1 · stored token state=missing] — operation=refresh; transport=cookie-only; cookie takes precedence over body [ID-TOKEN-0049]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 49 |
| 2 | **ID/Mã kiểm thử** | ID-TOKEN-0049 |
| 3 | **Tên kiểm thử** | Vòng đời Refresh/Revoke Token [Actor M1 · stored token state=missing] — operation=refresh; transport=cookie-only; cookie takes precedence over body [ID-TOKEN-0049] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Token lifecycle matrix' khi 'State × operation × delivery method' bằng dữ liệu 'operation=refresh; transport=cookie-only; cookie takes precedence over body'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Actor M1; stored token state=missing; revoke action has valid access JWT |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: POST /api/auth/refresh-token; cookie/body/header source exactly as TestData; use matching refresh-token fixture. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Actor M1 · stored token state=missing — operation=refresh; transport=cookie-only; cookie takes precedence over body]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: Actor M1 · stored token state=missing] Fixture values: Actor M1; stored token state=missing; revoke action has valid access JWT; case input: operation=refresh; transport=cookie-only; cookie takes precedence over body; request/action: POST /api/auth/refresh-token; cookie/body/header source exactly as TestData; use matching refresh-token fixture |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 400. Đối chiếu JWT claims, cookie/header transport, refresh-token rotation/revocation và khả năng đăng nhập bằng mật khẩu theo tình huống; không chấp nhận token/session cũ ngoài kỳ vọng. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: 400; token required [Đối chiếu cho biến thể: Actor M1 · stored token state=missing — operation=refresh; transport=cookie-only; cookie takes precedence over body] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: AuthController.RefreshToken/RevokeToken/Logout; AuthService token lifecycle. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 50. ID-TOKEN-0050 — Vòng đời Refresh/Revoke Token [Actor M1 · stored token state=missing] — operation=refresh; transport=body-only; cookie takes precedence over body [ID-TOKEN-0050]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 50 |
| 2 | **ID/Mã kiểm thử** | ID-TOKEN-0050 |
| 3 | **Tên kiểm thử** | Vòng đời Refresh/Revoke Token [Actor M1 · stored token state=missing] — operation=refresh; transport=body-only; cookie takes precedence over body [ID-TOKEN-0050] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Token lifecycle matrix' khi 'State × operation × delivery method' bằng dữ liệu 'operation=refresh; transport=body-only; cookie takes precedence over body'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Actor M1; stored token state=missing; revoke action has valid access JWT |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: POST /api/auth/refresh-token; cookie/body/header source exactly as TestData; use matching refresh-token fixture. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Actor M1 · stored token state=missing — operation=refresh; transport=body-only; cookie takes precedence over body]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: Actor M1 · stored token state=missing] Fixture values: Actor M1; stored token state=missing; revoke action has valid access JWT; case input: operation=refresh; transport=body-only; cookie takes precedence over body; request/action: POST /api/auth/refresh-token; cookie/body/header source exactly as TestData; use matching refresh-token fixture |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 400. Đối chiếu JWT claims, cookie/header transport, refresh-token rotation/revocation và khả năng đăng nhập bằng mật khẩu theo tình huống; không chấp nhận token/session cũ ngoài kỳ vọng. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: 400; token required [Đối chiếu cho biến thể: Actor M1 · stored token state=missing — operation=refresh; transport=body-only; cookie takes precedence over body] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: AuthController.RefreshToken/RevokeToken/Logout; AuthService token lifecycle. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 51. ID-TOKEN-0051 — Vòng đời Refresh/Revoke Token [Actor M1 · stored token state=missing] — operation=refresh; transport=invalid-cookie-plus-valid-body; cookie takes precedence over body [ID-TOKEN-0051]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 51 |
| 2 | **ID/Mã kiểm thử** | ID-TOKEN-0051 |
| 3 | **Tên kiểm thử** | Vòng đời Refresh/Revoke Token [Actor M1 · stored token state=missing] — operation=refresh; transport=invalid-cookie-plus-valid-body; cookie takes precedence over body [ID-TOKEN-0051] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Token lifecycle matrix' khi 'State × operation × delivery method' bằng dữ liệu 'operation=refresh; transport=invalid-cookie-plus-valid-body; cookie takes precedence over body'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Actor M1; stored token state=missing; revoke action has valid access JWT |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: POST /api/auth/refresh-token; cookie/body/header source exactly as TestData; use matching refresh-token fixture. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Actor M1 · stored token state=missing — operation=refresh; transport=invalid-cookie-plus-valid-body; cookie takes precedence over body]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: Actor M1 · stored token state=missing] Fixture values: Actor M1; stored token state=missing; revoke action has valid access JWT; case input: operation=refresh; transport=invalid-cookie-plus-valid-body; cookie takes precedence over body; request/action: POST /api/auth/refresh-token; cookie/body/header source exactly as TestData; use matching refresh-token fixture |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 400. Đối chiếu JWT claims, cookie/header transport, refresh-token rotation/revocation và khả năng đăng nhập bằng mật khẩu theo tình huống; không chấp nhận token/session cũ ngoài kỳ vọng. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: 400; token required [Đối chiếu cho biến thể: Actor M1 · stored token state=missing — operation=refresh; transport=invalid-cookie-plus-valid-body; cookie takes precedence over body] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: AuthController.RefreshToken/RevokeToken/Logout; AuthService token lifecycle. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 52. ID-TOKEN-0052 — Vòng đời Refresh/Revoke Token [Actor M1 · stored token state=missing] — operation=refresh; transport=no-token; cookie takes precedence over body [ID-TOKEN-0052]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 52 |
| 2 | **ID/Mã kiểm thử** | ID-TOKEN-0052 |
| 3 | **Tên kiểm thử** | Vòng đời Refresh/Revoke Token [Actor M1 · stored token state=missing] — operation=refresh; transport=no-token; cookie takes precedence over body [ID-TOKEN-0052] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Token lifecycle matrix' khi 'State × operation × delivery method' bằng dữ liệu 'operation=refresh; transport=no-token; cookie takes precedence over body'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Actor M1; stored token state=missing; revoke action has valid access JWT |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: POST /api/auth/refresh-token; cookie/body/header source exactly as TestData; use matching refresh-token fixture. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Actor M1 · stored token state=missing — operation=refresh; transport=no-token; cookie takes precedence over body]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: Actor M1 · stored token state=missing] Fixture values: Actor M1; stored token state=missing; revoke action has valid access JWT; case input: operation=refresh; transport=no-token; cookie takes precedence over body; request/action: POST /api/auth/refresh-token; cookie/body/header source exactly as TestData; use matching refresh-token fixture |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 400. Đối chiếu JWT claims, cookie/header transport, refresh-token rotation/revocation và khả năng đăng nhập bằng mật khẩu theo tình huống; không chấp nhận token/session cũ ngoài kỳ vọng. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: 400; token required [Đối chiếu cho biến thể: Actor M1 · stored token state=missing — operation=refresh; transport=no-token; cookie takes precedence over body] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: AuthController.RefreshToken/RevokeToken/Logout; AuthService token lifecycle. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 53. ID-TOKEN-0053 — Vòng đời Refresh/Revoke Token [Actor M1 · stored token state=missing] — operation=revoke; transport=cookie-only; cookie takes precedence over body [ID-TOKEN-0053]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 53 |
| 2 | **ID/Mã kiểm thử** | ID-TOKEN-0053 |
| 3 | **Tên kiểm thử** | Vòng đời Refresh/Revoke Token [Actor M1 · stored token state=missing] — operation=revoke; transport=cookie-only; cookie takes precedence over body [ID-TOKEN-0053] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Token lifecycle matrix' khi 'State × operation × delivery method' bằng dữ liệu 'operation=revoke; transport=cookie-only; cookie takes precedence over body'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Actor M1; stored token state=missing; revoke action has valid access JWT |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: POST /api/auth/revoke-token; cookie/body/header source exactly as TestData; use matching refresh-token fixture. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Actor M1 · stored token state=missing — operation=revoke; transport=cookie-only; cookie takes precedence over body]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: Actor M1 · stored token state=missing] Fixture values: Actor M1; stored token state=missing; revoke action has valid access JWT; case input: operation=revoke; transport=cookie-only; cookie takes precedence over body; request/action: POST /api/auth/revoke-token; cookie/body/header source exactly as TestData; use matching refresh-token fixture |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 400. Đối chiếu JWT claims, cookie/header transport, refresh-token rotation/revocation và khả năng đăng nhập bằng mật khẩu theo tình huống; không chấp nhận token/session cũ ngoài kỳ vọng. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: 400; no other token changes [Đối chiếu cho biến thể: Actor M1 · stored token state=missing — operation=revoke; transport=cookie-only; cookie takes precedence over body] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: AuthController.RefreshToken/RevokeToken/Logout; AuthService token lifecycle. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 54. ID-TOKEN-0054 — Vòng đời Refresh/Revoke Token [Actor M1 · stored token state=missing] — operation=revoke; transport=body-only; cookie takes precedence over body [ID-TOKEN-0054]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 54 |
| 2 | **ID/Mã kiểm thử** | ID-TOKEN-0054 |
| 3 | **Tên kiểm thử** | Vòng đời Refresh/Revoke Token [Actor M1 · stored token state=missing] — operation=revoke; transport=body-only; cookie takes precedence over body [ID-TOKEN-0054] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Token lifecycle matrix' khi 'State × operation × delivery method' bằng dữ liệu 'operation=revoke; transport=body-only; cookie takes precedence over body'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Actor M1; stored token state=missing; revoke action has valid access JWT |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: POST /api/auth/revoke-token; cookie/body/header source exactly as TestData; use matching refresh-token fixture. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Actor M1 · stored token state=missing — operation=revoke; transport=body-only; cookie takes precedence over body]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: Actor M1 · stored token state=missing] Fixture values: Actor M1; stored token state=missing; revoke action has valid access JWT; case input: operation=revoke; transport=body-only; cookie takes precedence over body; request/action: POST /api/auth/revoke-token; cookie/body/header source exactly as TestData; use matching refresh-token fixture |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 400. Đối chiếu JWT claims, cookie/header transport, refresh-token rotation/revocation và khả năng đăng nhập bằng mật khẩu theo tình huống; không chấp nhận token/session cũ ngoài kỳ vọng. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: 400; no other token changes [Đối chiếu cho biến thể: Actor M1 · stored token state=missing — operation=revoke; transport=body-only; cookie takes precedence over body] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: AuthController.RefreshToken/RevokeToken/Logout; AuthService token lifecycle. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 55. ID-TOKEN-0055 — Vòng đời Refresh/Revoke Token [Actor M1 · stored token state=missing] — operation=revoke; transport=invalid-cookie-plus-valid-body; cookie takes precedence over body [ID-TOKEN-0055]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 55 |
| 2 | **ID/Mã kiểm thử** | ID-TOKEN-0055 |
| 3 | **Tên kiểm thử** | Vòng đời Refresh/Revoke Token [Actor M1 · stored token state=missing] — operation=revoke; transport=invalid-cookie-plus-valid-body; cookie takes precedence over body [ID-TOKEN-0055] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Token lifecycle matrix' khi 'State × operation × delivery method' bằng dữ liệu 'operation=revoke; transport=invalid-cookie-plus-valid-body; cookie takes precedence over body'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Actor M1; stored token state=missing; revoke action has valid access JWT |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: POST /api/auth/revoke-token; cookie/body/header source exactly as TestData; use matching refresh-token fixture. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Actor M1 · stored token state=missing — operation=revoke; transport=invalid-cookie-plus-valid-body; cookie takes precedence over body]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: Actor M1 · stored token state=missing] Fixture values: Actor M1; stored token state=missing; revoke action has valid access JWT; case input: operation=revoke; transport=invalid-cookie-plus-valid-body; cookie takes precedence over body; request/action: POST /api/auth/revoke-token; cookie/body/header source exactly as TestData; use matching refresh-token fixture |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 400. Đối chiếu JWT claims, cookie/header transport, refresh-token rotation/revocation và khả năng đăng nhập bằng mật khẩu theo tình huống; không chấp nhận token/session cũ ngoài kỳ vọng. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: 400; no other token changes [Đối chiếu cho biến thể: Actor M1 · stored token state=missing — operation=revoke; transport=invalid-cookie-plus-valid-body; cookie takes precedence over body] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: AuthController.RefreshToken/RevokeToken/Logout; AuthService token lifecycle. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 56. ID-TOKEN-0056 — Vòng đời Refresh/Revoke Token [Actor M1 · stored token state=missing] — operation=revoke; transport=no-token; cookie takes precedence over body [ID-TOKEN-0056]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 56 |
| 2 | **ID/Mã kiểm thử** | ID-TOKEN-0056 |
| 3 | **Tên kiểm thử** | Vòng đời Refresh/Revoke Token [Actor M1 · stored token state=missing] — operation=revoke; transport=no-token; cookie takes precedence over body [ID-TOKEN-0056] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Token lifecycle matrix' khi 'State × operation × delivery method' bằng dữ liệu 'operation=revoke; transport=no-token; cookie takes precedence over body'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Actor M1; stored token state=missing; revoke action has valid access JWT |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: POST /api/auth/revoke-token; cookie/body/header source exactly as TestData; use matching refresh-token fixture. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Actor M1 · stored token state=missing — operation=revoke; transport=no-token; cookie takes precedence over body]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: Actor M1 · stored token state=missing] Fixture values: Actor M1; stored token state=missing; revoke action has valid access JWT; case input: operation=revoke; transport=no-token; cookie takes precedence over body; request/action: POST /api/auth/revoke-token; cookie/body/header source exactly as TestData; use matching refresh-token fixture |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 400. Đối chiếu JWT claims, cookie/header transport, refresh-token rotation/revocation và khả năng đăng nhập bằng mật khẩu theo tình huống; không chấp nhận token/session cũ ngoài kỳ vọng. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: 400; no other token changes [Đối chiếu cho biến thể: Actor M1 · stored token state=missing — operation=revoke; transport=no-token; cookie takes precedence over body] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: AuthController.RefreshToken/RevokeToken/Logout; AuthService token lifecycle. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 57. ID-TOKEN-0057 — Vòng đời Refresh/Revoke Token [Actor M1 · stored token state=missing] — operation=logout; transport=cookie-only; cookie takes precedence over body [ID-TOKEN-0057]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 57 |
| 2 | **ID/Mã kiểm thử** | ID-TOKEN-0057 |
| 3 | **Tên kiểm thử** | Vòng đời Refresh/Revoke Token [Actor M1 · stored token state=missing] — operation=logout; transport=cookie-only; cookie takes precedence over body [ID-TOKEN-0057] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Token lifecycle matrix' khi 'State × operation × delivery method' bằng dữ liệu 'operation=logout; transport=cookie-only; cookie takes precedence over body'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Actor M1; stored token state=missing; revoke action has valid access JWT |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: POST /api/auth/logout; cookie/body/header source exactly as TestData; use matching refresh-token fixture. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Actor M1 · stored token state=missing — operation=logout; transport=cookie-only; cookie takes precedence over body]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: Actor M1 · stored token state=missing] Fixture values: Actor M1; stored token state=missing; revoke action has valid access JWT; case input: operation=logout; transport=cookie-only; cookie takes precedence over body; request/action: POST /api/auth/logout; cookie/body/header source exactly as TestData; use matching refresh-token fixture |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 200. Đối chiếu JWT claims, cookie/header transport, refresh-token rotation/revocation và khả năng đăng nhập bằng mật khẩu theo tình huống; không chấp nhận token/session cũ ngoài kỳ vọng. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: 200 idempotent; cookie cleared [Đối chiếu cho biến thể: Actor M1 · stored token state=missing — operation=logout; transport=cookie-only; cookie takes precedence over body] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: AuthController.RefreshToken/RevokeToken/Logout; AuthService token lifecycle. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 58. ID-TOKEN-0058 — Vòng đời Refresh/Revoke Token [Actor M1 · stored token state=missing] — operation=logout; transport=body-only; cookie takes precedence over body [ID-TOKEN-0058]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 58 |
| 2 | **ID/Mã kiểm thử** | ID-TOKEN-0058 |
| 3 | **Tên kiểm thử** | Vòng đời Refresh/Revoke Token [Actor M1 · stored token state=missing] — operation=logout; transport=body-only; cookie takes precedence over body [ID-TOKEN-0058] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Token lifecycle matrix' khi 'State × operation × delivery method' bằng dữ liệu 'operation=logout; transport=body-only; cookie takes precedence over body'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Actor M1; stored token state=missing; revoke action has valid access JWT |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: POST /api/auth/logout; cookie/body/header source exactly as TestData; use matching refresh-token fixture. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Actor M1 · stored token state=missing — operation=logout; transport=body-only; cookie takes precedence over body]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: Actor M1 · stored token state=missing] Fixture values: Actor M1; stored token state=missing; revoke action has valid access JWT; case input: operation=logout; transport=body-only; cookie takes precedence over body; request/action: POST /api/auth/logout; cookie/body/header source exactly as TestData; use matching refresh-token fixture |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 200. Đối chiếu JWT claims, cookie/header transport, refresh-token rotation/revocation và khả năng đăng nhập bằng mật khẩu theo tình huống; không chấp nhận token/session cũ ngoài kỳ vọng. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: 200 idempotent; cookie cleared [Đối chiếu cho biến thể: Actor M1 · stored token state=missing — operation=logout; transport=body-only; cookie takes precedence over body] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: AuthController.RefreshToken/RevokeToken/Logout; AuthService token lifecycle. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 59. ID-TOKEN-0059 — Vòng đời Refresh/Revoke Token [Actor M1 · stored token state=missing] — operation=logout; transport=invalid-cookie-plus-valid-body; cookie takes precedence over body [ID-TOKEN-0059]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 59 |
| 2 | **ID/Mã kiểm thử** | ID-TOKEN-0059 |
| 3 | **Tên kiểm thử** | Vòng đời Refresh/Revoke Token [Actor M1 · stored token state=missing] — operation=logout; transport=invalid-cookie-plus-valid-body; cookie takes precedence over body [ID-TOKEN-0059] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Token lifecycle matrix' khi 'State × operation × delivery method' bằng dữ liệu 'operation=logout; transport=invalid-cookie-plus-valid-body; cookie takes precedence over body'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Actor M1; stored token state=missing; revoke action has valid access JWT |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: POST /api/auth/logout; cookie/body/header source exactly as TestData; use matching refresh-token fixture. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Actor M1 · stored token state=missing — operation=logout; transport=invalid-cookie-plus-valid-body; cookie takes precedence over body]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: Actor M1 · stored token state=missing] Fixture values: Actor M1; stored token state=missing; revoke action has valid access JWT; case input: operation=logout; transport=invalid-cookie-plus-valid-body; cookie takes precedence over body; request/action: POST /api/auth/logout; cookie/body/header source exactly as TestData; use matching refresh-token fixture |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 200. Đối chiếu JWT claims, cookie/header transport, refresh-token rotation/revocation và khả năng đăng nhập bằng mật khẩu theo tình huống; không chấp nhận token/session cũ ngoài kỳ vọng. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: 200 idempotent; cookie cleared [Đối chiếu cho biến thể: Actor M1 · stored token state=missing — operation=logout; transport=invalid-cookie-plus-valid-body; cookie takes precedence over body] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: AuthController.RefreshToken/RevokeToken/Logout; AuthService token lifecycle. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 60. ID-TOKEN-0060 — Vòng đời Refresh/Revoke Token [Actor M1 · stored token state=missing] — operation=logout; transport=no-token; cookie takes precedence over body [ID-TOKEN-0060]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 60 |
| 2 | **ID/Mã kiểm thử** | ID-TOKEN-0060 |
| 3 | **Tên kiểm thử** | Vòng đời Refresh/Revoke Token [Actor M1 · stored token state=missing] — operation=logout; transport=no-token; cookie takes precedence over body [ID-TOKEN-0060] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Token lifecycle matrix' khi 'State × operation × delivery method' bằng dữ liệu 'operation=logout; transport=no-token; cookie takes precedence over body'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Actor M1; stored token state=missing; revoke action has valid access JWT |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: POST /api/auth/logout; cookie/body/header source exactly as TestData; use matching refresh-token fixture. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Actor M1 · stored token state=missing — operation=logout; transport=no-token; cookie takes precedence over body]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: Actor M1 · stored token state=missing] Fixture values: Actor M1; stored token state=missing; revoke action has valid access JWT; case input: operation=logout; transport=no-token; cookie takes precedence over body; request/action: POST /api/auth/logout; cookie/body/header source exactly as TestData; use matching refresh-token fixture |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 200. Đối chiếu JWT claims, cookie/header transport, refresh-token rotation/revocation và khả năng đăng nhập bằng mật khẩu theo tình huống; không chấp nhận token/session cũ ngoài kỳ vọng. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: 200 idempotent; cookie cleared [Đối chiếu cho biến thể: Actor M1 · stored token state=missing — operation=logout; transport=no-token; cookie takes precedence over body] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: AuthController.RefreshToken/RevokeToken/Logout; AuthService token lifecycle. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 61. ID-TOKEN-0061 — Chuỗi xoay vòng & chống phát lại Refresh Token [M1 has seeded refresh-token records · each variant uses isolated DB] — flow=single-rotation; sequenceVariant=1 [ID-TOKEN-0061]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 61 |
| 2 | **ID/Mã kiểm thử** | ID-TOKEN-0061 |
| 3 | **Tên kiểm thử** | Chuỗi xoay vòng & chống phát lại Refresh Token [M1 has seeded refresh-token records · each variant uses isolated DB] — flow=single-rotation; sequenceVariant=1 [ID-TOKEN-0061] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Refresh rotation sequence' khi 'Token replacement chain and replay' bằng dữ liệu 'flow=single-rotation; sequenceVariant=1'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: M1 has seeded refresh-token records; each variant uses isolated DB |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: ; cookie/body/header source exactly as TestData; use matching refresh-token fixture. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Token replacement chain and replay: M1 has seeded refresh-token records · each variant uses isolated DB — flow=single-rotation; sequenceVariant=1]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: M1 has seeded refresh-token records · each variant uses isolated DB] Fixture values: M1 has seeded refresh-token records; each variant uses isolated DB; case input: flow=single-rotation; sequenceVariant=1; request/action: ; cookie/body/header source exactly as TestData; use matching refresh-token fixture |
| 8 | **Kết quả mong đợi** | Xác nhận phản hồi HTTP và trạng thái giao dịch khớp chính xác hợp đồng nguồn. Đối chiếu JWT claims, cookie/header transport, refresh-token rotation/revocation và khả năng đăng nhập bằng mật khẩu theo tình huống; không chấp nhận token/session cũ ngoài kỳ vọng. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: Each accepted refresh has one successor; prior token revoked; replaced-by chain is correct; replay cannot create a second active branch [Đối chiếu cho biến thể: Token replacement chain and replay: M1 has seeded refresh-token records · each variant uses isolated DB — flow=single-rotation; sequenceVariant=1] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: AuthService.RefreshTokenAsync; RefreshToken entity. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 62. ID-TOKEN-0062 — Chuỗi xoay vòng & chống phát lại Refresh Token [M1 has seeded refresh-token records · each variant uses isolated DB] — flow=single-rotation; sequenceVariant=2 [ID-TOKEN-0062]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 62 |
| 2 | **ID/Mã kiểm thử** | ID-TOKEN-0062 |
| 3 | **Tên kiểm thử** | Chuỗi xoay vòng & chống phát lại Refresh Token [M1 has seeded refresh-token records · each variant uses isolated DB] — flow=single-rotation; sequenceVariant=2 [ID-TOKEN-0062] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Refresh rotation sequence' khi 'Token replacement chain and replay' bằng dữ liệu 'flow=single-rotation; sequenceVariant=2'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: M1 has seeded refresh-token records; each variant uses isolated DB |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: ; cookie/body/header source exactly as TestData; use matching refresh-token fixture. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Token replacement chain and replay: M1 has seeded refresh-token records · each variant uses isolated DB — flow=single-rotation; sequenceVariant=2]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: M1 has seeded refresh-token records · each variant uses isolated DB] Fixture values: M1 has seeded refresh-token records; each variant uses isolated DB; case input: flow=single-rotation; sequenceVariant=2; request/action: ; cookie/body/header source exactly as TestData; use matching refresh-token fixture |
| 8 | **Kết quả mong đợi** | Xác nhận phản hồi HTTP và trạng thái giao dịch khớp chính xác hợp đồng nguồn. Đối chiếu JWT claims, cookie/header transport, refresh-token rotation/revocation và khả năng đăng nhập bằng mật khẩu theo tình huống; không chấp nhận token/session cũ ngoài kỳ vọng. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: Each accepted refresh has one successor; prior token revoked; replaced-by chain is correct; replay cannot create a second active branch [Đối chiếu cho biến thể: Token replacement chain and replay: M1 has seeded refresh-token records · each variant uses isolated DB — flow=single-rotation; sequenceVariant=2] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: AuthService.RefreshTokenAsync; RefreshToken entity. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 63. ID-TOKEN-0063 — Chuỗi xoay vòng & chống phát lại Refresh Token [M1 has seeded refresh-token records · each variant uses isolated DB] — flow=single-rotation; sequenceVariant=3 [ID-TOKEN-0063]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 63 |
| 2 | **ID/Mã kiểm thử** | ID-TOKEN-0063 |
| 3 | **Tên kiểm thử** | Chuỗi xoay vòng & chống phát lại Refresh Token [M1 has seeded refresh-token records · each variant uses isolated DB] — flow=single-rotation; sequenceVariant=3 [ID-TOKEN-0063] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Refresh rotation sequence' khi 'Token replacement chain and replay' bằng dữ liệu 'flow=single-rotation; sequenceVariant=3'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: M1 has seeded refresh-token records; each variant uses isolated DB |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: ; cookie/body/header source exactly as TestData; use matching refresh-token fixture. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Token replacement chain and replay: M1 has seeded refresh-token records · each variant uses isolated DB — flow=single-rotation; sequenceVariant=3]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: M1 has seeded refresh-token records · each variant uses isolated DB] Fixture values: M1 has seeded refresh-token records; each variant uses isolated DB; case input: flow=single-rotation; sequenceVariant=3; request/action: ; cookie/body/header source exactly as TestData; use matching refresh-token fixture |
| 8 | **Kết quả mong đợi** | Xác nhận phản hồi HTTP và trạng thái giao dịch khớp chính xác hợp đồng nguồn. Đối chiếu JWT claims, cookie/header transport, refresh-token rotation/revocation và khả năng đăng nhập bằng mật khẩu theo tình huống; không chấp nhận token/session cũ ngoài kỳ vọng. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: Each accepted refresh has one successor; prior token revoked; replaced-by chain is correct; replay cannot create a second active branch [Đối chiếu cho biến thể: Token replacement chain and replay: M1 has seeded refresh-token records · each variant uses isolated DB — flow=single-rotation; sequenceVariant=3] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: AuthService.RefreshTokenAsync; RefreshToken entity. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 64. ID-TOKEN-0064 — Chuỗi xoay vòng & chống phát lại Refresh Token [M1 has seeded refresh-token records · each variant uses isolated DB] — flow=single-rotation; sequenceVariant=4 [ID-TOKEN-0064]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 64 |
| 2 | **ID/Mã kiểm thử** | ID-TOKEN-0064 |
| 3 | **Tên kiểm thử** | Chuỗi xoay vòng & chống phát lại Refresh Token [M1 has seeded refresh-token records · each variant uses isolated DB] — flow=single-rotation; sequenceVariant=4 [ID-TOKEN-0064] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Refresh rotation sequence' khi 'Token replacement chain and replay' bằng dữ liệu 'flow=single-rotation; sequenceVariant=4'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: M1 has seeded refresh-token records; each variant uses isolated DB |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: ; cookie/body/header source exactly as TestData; use matching refresh-token fixture. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Token replacement chain and replay: M1 has seeded refresh-token records · each variant uses isolated DB — flow=single-rotation; sequenceVariant=4]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: M1 has seeded refresh-token records · each variant uses isolated DB] Fixture values: M1 has seeded refresh-token records; each variant uses isolated DB; case input: flow=single-rotation; sequenceVariant=4; request/action: ; cookie/body/header source exactly as TestData; use matching refresh-token fixture |
| 8 | **Kết quả mong đợi** | Xác nhận phản hồi HTTP và trạng thái giao dịch khớp chính xác hợp đồng nguồn. Đối chiếu JWT claims, cookie/header transport, refresh-token rotation/revocation và khả năng đăng nhập bằng mật khẩu theo tình huống; không chấp nhận token/session cũ ngoài kỳ vọng. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: Each accepted refresh has one successor; prior token revoked; replaced-by chain is correct; replay cannot create a second active branch [Đối chiếu cho biến thể: Token replacement chain and replay: M1 has seeded refresh-token records · each variant uses isolated DB — flow=single-rotation; sequenceVariant=4] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: AuthService.RefreshTokenAsync; RefreshToken entity. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 65. ID-TOKEN-0065 — Chuỗi xoay vòng & chống phát lại Refresh Token [M1 has seeded refresh-token records · each variant uses isolated DB] — flow=single-rotation; sequenceVariant=5 [ID-TOKEN-0065]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 65 |
| 2 | **ID/Mã kiểm thử** | ID-TOKEN-0065 |
| 3 | **Tên kiểm thử** | Chuỗi xoay vòng & chống phát lại Refresh Token [M1 has seeded refresh-token records · each variant uses isolated DB] — flow=single-rotation; sequenceVariant=5 [ID-TOKEN-0065] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Refresh rotation sequence' khi 'Token replacement chain and replay' bằng dữ liệu 'flow=single-rotation; sequenceVariant=5'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: M1 has seeded refresh-token records; each variant uses isolated DB |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: ; cookie/body/header source exactly as TestData; use matching refresh-token fixture. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Token replacement chain and replay: M1 has seeded refresh-token records · each variant uses isolated DB — flow=single-rotation; sequenceVariant=5]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: M1 has seeded refresh-token records · each variant uses isolated DB] Fixture values: M1 has seeded refresh-token records; each variant uses isolated DB; case input: flow=single-rotation; sequenceVariant=5; request/action: ; cookie/body/header source exactly as TestData; use matching refresh-token fixture |
| 8 | **Kết quả mong đợi** | Xác nhận phản hồi HTTP và trạng thái giao dịch khớp chính xác hợp đồng nguồn. Đối chiếu JWT claims, cookie/header transport, refresh-token rotation/revocation và khả năng đăng nhập bằng mật khẩu theo tình huống; không chấp nhận token/session cũ ngoài kỳ vọng. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: Each accepted refresh has one successor; prior token revoked; replaced-by chain is correct; replay cannot create a second active branch [Đối chiếu cho biến thể: Token replacement chain and replay: M1 has seeded refresh-token records · each variant uses isolated DB — flow=single-rotation; sequenceVariant=5] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: AuthService.RefreshTokenAsync; RefreshToken entity. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 66. ID-TOKEN-0066 — Chuỗi xoay vòng & chống phát lại Refresh Token [M1 has seeded refresh-token records · each variant uses isolated DB] — flow=replay-old-token; sequenceVariant=1 [ID-TOKEN-0066]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 66 |
| 2 | **ID/Mã kiểm thử** | ID-TOKEN-0066 |
| 3 | **Tên kiểm thử** | Chuỗi xoay vòng & chống phát lại Refresh Token [M1 has seeded refresh-token records · each variant uses isolated DB] — flow=replay-old-token; sequenceVariant=1 [ID-TOKEN-0066] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Refresh rotation sequence' khi 'Token replacement chain and replay' bằng dữ liệu 'flow=replay-old-token; sequenceVariant=1'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: M1 has seeded refresh-token records; each variant uses isolated DB |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: ; cookie/body/header source exactly as TestData; use matching refresh-token fixture. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Token replacement chain and replay: M1 has seeded refresh-token records · each variant uses isolated DB — flow=replay-old-token; sequenceVariant=1]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: M1 has seeded refresh-token records · each variant uses isolated DB] Fixture values: M1 has seeded refresh-token records; each variant uses isolated DB; case input: flow=replay-old-token; sequenceVariant=1; request/action: ; cookie/body/header source exactly as TestData; use matching refresh-token fixture |
| 8 | **Kết quả mong đợi** | Xác nhận phản hồi HTTP và trạng thái giao dịch khớp chính xác hợp đồng nguồn. Đối chiếu JWT claims, cookie/header transport, refresh-token rotation/revocation và khả năng đăng nhập bằng mật khẩu theo tình huống; không chấp nhận token/session cũ ngoài kỳ vọng. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: Each accepted refresh has one successor; prior token revoked; replaced-by chain is correct; replay cannot create a second active branch [Đối chiếu cho biến thể: Token replacement chain and replay: M1 has seeded refresh-token records · each variant uses isolated DB — flow=replay-old-token; sequenceVariant=1] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: AuthService.RefreshTokenAsync; RefreshToken entity. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 67. ID-TOKEN-0067 — Chuỗi xoay vòng & chống phát lại Refresh Token [M1 has seeded refresh-token records · each variant uses isolated DB] — flow=replay-old-token; sequenceVariant=2 [ID-TOKEN-0067]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 67 |
| 2 | **ID/Mã kiểm thử** | ID-TOKEN-0067 |
| 3 | **Tên kiểm thử** | Chuỗi xoay vòng & chống phát lại Refresh Token [M1 has seeded refresh-token records · each variant uses isolated DB] — flow=replay-old-token; sequenceVariant=2 [ID-TOKEN-0067] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Refresh rotation sequence' khi 'Token replacement chain and replay' bằng dữ liệu 'flow=replay-old-token; sequenceVariant=2'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: M1 has seeded refresh-token records; each variant uses isolated DB |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: ; cookie/body/header source exactly as TestData; use matching refresh-token fixture. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Token replacement chain and replay: M1 has seeded refresh-token records · each variant uses isolated DB — flow=replay-old-token; sequenceVariant=2]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: M1 has seeded refresh-token records · each variant uses isolated DB] Fixture values: M1 has seeded refresh-token records; each variant uses isolated DB; case input: flow=replay-old-token; sequenceVariant=2; request/action: ; cookie/body/header source exactly as TestData; use matching refresh-token fixture |
| 8 | **Kết quả mong đợi** | Xác nhận phản hồi HTTP và trạng thái giao dịch khớp chính xác hợp đồng nguồn. Đối chiếu JWT claims, cookie/header transport, refresh-token rotation/revocation và khả năng đăng nhập bằng mật khẩu theo tình huống; không chấp nhận token/session cũ ngoài kỳ vọng. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: Each accepted refresh has one successor; prior token revoked; replaced-by chain is correct; replay cannot create a second active branch [Đối chiếu cho biến thể: Token replacement chain and replay: M1 has seeded refresh-token records · each variant uses isolated DB — flow=replay-old-token; sequenceVariant=2] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: AuthService.RefreshTokenAsync; RefreshToken entity. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 68. ID-TOKEN-0068 — Chuỗi xoay vòng & chống phát lại Refresh Token [M1 has seeded refresh-token records · each variant uses isolated DB] — flow=replay-old-token; sequenceVariant=3 [ID-TOKEN-0068]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 68 |
| 2 | **ID/Mã kiểm thử** | ID-TOKEN-0068 |
| 3 | **Tên kiểm thử** | Chuỗi xoay vòng & chống phát lại Refresh Token [M1 has seeded refresh-token records · each variant uses isolated DB] — flow=replay-old-token; sequenceVariant=3 [ID-TOKEN-0068] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Refresh rotation sequence' khi 'Token replacement chain and replay' bằng dữ liệu 'flow=replay-old-token; sequenceVariant=3'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: M1 has seeded refresh-token records; each variant uses isolated DB |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: ; cookie/body/header source exactly as TestData; use matching refresh-token fixture. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Token replacement chain and replay: M1 has seeded refresh-token records · each variant uses isolated DB — flow=replay-old-token; sequenceVariant=3]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: M1 has seeded refresh-token records · each variant uses isolated DB] Fixture values: M1 has seeded refresh-token records; each variant uses isolated DB; case input: flow=replay-old-token; sequenceVariant=3; request/action: ; cookie/body/header source exactly as TestData; use matching refresh-token fixture |
| 8 | **Kết quả mong đợi** | Xác nhận phản hồi HTTP và trạng thái giao dịch khớp chính xác hợp đồng nguồn. Đối chiếu JWT claims, cookie/header transport, refresh-token rotation/revocation và khả năng đăng nhập bằng mật khẩu theo tình huống; không chấp nhận token/session cũ ngoài kỳ vọng. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: Each accepted refresh has one successor; prior token revoked; replaced-by chain is correct; replay cannot create a second active branch [Đối chiếu cho biến thể: Token replacement chain and replay: M1 has seeded refresh-token records · each variant uses isolated DB — flow=replay-old-token; sequenceVariant=3] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: AuthService.RefreshTokenAsync; RefreshToken entity. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 69. ID-TOKEN-0069 — Chuỗi xoay vòng & chống phát lại Refresh Token [M1 has seeded refresh-token records · each variant uses isolated DB] — flow=replay-old-token; sequenceVariant=4 [ID-TOKEN-0069]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 69 |
| 2 | **ID/Mã kiểm thử** | ID-TOKEN-0069 |
| 3 | **Tên kiểm thử** | Chuỗi xoay vòng & chống phát lại Refresh Token [M1 has seeded refresh-token records · each variant uses isolated DB] — flow=replay-old-token; sequenceVariant=4 [ID-TOKEN-0069] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Refresh rotation sequence' khi 'Token replacement chain and replay' bằng dữ liệu 'flow=replay-old-token; sequenceVariant=4'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: M1 has seeded refresh-token records; each variant uses isolated DB |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: ; cookie/body/header source exactly as TestData; use matching refresh-token fixture. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Token replacement chain and replay: M1 has seeded refresh-token records · each variant uses isolated DB — flow=replay-old-token; sequenceVariant=4]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: M1 has seeded refresh-token records · each variant uses isolated DB] Fixture values: M1 has seeded refresh-token records; each variant uses isolated DB; case input: flow=replay-old-token; sequenceVariant=4; request/action: ; cookie/body/header source exactly as TestData; use matching refresh-token fixture |
| 8 | **Kết quả mong đợi** | Xác nhận phản hồi HTTP và trạng thái giao dịch khớp chính xác hợp đồng nguồn. Đối chiếu JWT claims, cookie/header transport, refresh-token rotation/revocation và khả năng đăng nhập bằng mật khẩu theo tình huống; không chấp nhận token/session cũ ngoài kỳ vọng. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: Each accepted refresh has one successor; prior token revoked; replaced-by chain is correct; replay cannot create a second active branch [Đối chiếu cho biến thể: Token replacement chain and replay: M1 has seeded refresh-token records · each variant uses isolated DB — flow=replay-old-token; sequenceVariant=4] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: AuthService.RefreshTokenAsync; RefreshToken entity. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 70. ID-TOKEN-0070 — Chuỗi xoay vòng & chống phát lại Refresh Token [M1 has seeded refresh-token records · each variant uses isolated DB] — flow=replay-old-token; sequenceVariant=5 [ID-TOKEN-0070]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 70 |
| 2 | **ID/Mã kiểm thử** | ID-TOKEN-0070 |
| 3 | **Tên kiểm thử** | Chuỗi xoay vòng & chống phát lại Refresh Token [M1 has seeded refresh-token records · each variant uses isolated DB] — flow=replay-old-token; sequenceVariant=5 [ID-TOKEN-0070] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Refresh rotation sequence' khi 'Token replacement chain and replay' bằng dữ liệu 'flow=replay-old-token; sequenceVariant=5'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: M1 has seeded refresh-token records; each variant uses isolated DB |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: ; cookie/body/header source exactly as TestData; use matching refresh-token fixture. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Token replacement chain and replay: M1 has seeded refresh-token records · each variant uses isolated DB — flow=replay-old-token; sequenceVariant=5]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: M1 has seeded refresh-token records · each variant uses isolated DB] Fixture values: M1 has seeded refresh-token records; each variant uses isolated DB; case input: flow=replay-old-token; sequenceVariant=5; request/action: ; cookie/body/header source exactly as TestData; use matching refresh-token fixture |
| 8 | **Kết quả mong đợi** | Xác nhận phản hồi HTTP và trạng thái giao dịch khớp chính xác hợp đồng nguồn. Đối chiếu JWT claims, cookie/header transport, refresh-token rotation/revocation và khả năng đăng nhập bằng mật khẩu theo tình huống; không chấp nhận token/session cũ ngoài kỳ vọng. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: Each accepted refresh has one successor; prior token revoked; replaced-by chain is correct; replay cannot create a second active branch [Đối chiếu cho biến thể: Token replacement chain and replay: M1 has seeded refresh-token records · each variant uses isolated DB — flow=replay-old-token; sequenceVariant=5] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: AuthService.RefreshTokenAsync; RefreshToken entity. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 71. ID-TOKEN-0071 — Chuỗi xoay vòng & chống phát lại Refresh Token [M1 has seeded refresh-token records · each variant uses isolated DB] — flow=two-step-chain; sequenceVariant=1 [ID-TOKEN-0071]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 71 |
| 2 | **ID/Mã kiểm thử** | ID-TOKEN-0071 |
| 3 | **Tên kiểm thử** | Chuỗi xoay vòng & chống phát lại Refresh Token [M1 has seeded refresh-token records · each variant uses isolated DB] — flow=two-step-chain; sequenceVariant=1 [ID-TOKEN-0071] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Refresh rotation sequence' khi 'Token replacement chain and replay' bằng dữ liệu 'flow=two-step-chain; sequenceVariant=1'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: M1 has seeded refresh-token records; each variant uses isolated DB |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: ; cookie/body/header source exactly as TestData; use matching refresh-token fixture. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Token replacement chain and replay: M1 has seeded refresh-token records · each variant uses isolated DB — flow=two-step-chain; sequenceVariant=1]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: M1 has seeded refresh-token records · each variant uses isolated DB] Fixture values: M1 has seeded refresh-token records; each variant uses isolated DB; case input: flow=two-step-chain; sequenceVariant=1; request/action: ; cookie/body/header source exactly as TestData; use matching refresh-token fixture |
| 8 | **Kết quả mong đợi** | Xác nhận phản hồi HTTP và trạng thái giao dịch khớp chính xác hợp đồng nguồn. Đối chiếu JWT claims, cookie/header transport, refresh-token rotation/revocation và khả năng đăng nhập bằng mật khẩu theo tình huống; không chấp nhận token/session cũ ngoài kỳ vọng. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: Each accepted refresh has one successor; prior token revoked; replaced-by chain is correct; replay cannot create a second active branch [Đối chiếu cho biến thể: Token replacement chain and replay: M1 has seeded refresh-token records · each variant uses isolated DB — flow=two-step-chain; sequenceVariant=1] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: AuthService.RefreshTokenAsync; RefreshToken entity. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 72. ID-TOKEN-0072 — Chuỗi xoay vòng & chống phát lại Refresh Token [M1 has seeded refresh-token records · each variant uses isolated DB] — flow=two-step-chain; sequenceVariant=2 [ID-TOKEN-0072]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 72 |
| 2 | **ID/Mã kiểm thử** | ID-TOKEN-0072 |
| 3 | **Tên kiểm thử** | Chuỗi xoay vòng & chống phát lại Refresh Token [M1 has seeded refresh-token records · each variant uses isolated DB] — flow=two-step-chain; sequenceVariant=2 [ID-TOKEN-0072] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Refresh rotation sequence' khi 'Token replacement chain and replay' bằng dữ liệu 'flow=two-step-chain; sequenceVariant=2'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: M1 has seeded refresh-token records; each variant uses isolated DB |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: ; cookie/body/header source exactly as TestData; use matching refresh-token fixture. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Token replacement chain and replay: M1 has seeded refresh-token records · each variant uses isolated DB — flow=two-step-chain; sequenceVariant=2]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: M1 has seeded refresh-token records · each variant uses isolated DB] Fixture values: M1 has seeded refresh-token records; each variant uses isolated DB; case input: flow=two-step-chain; sequenceVariant=2; request/action: ; cookie/body/header source exactly as TestData; use matching refresh-token fixture |
| 8 | **Kết quả mong đợi** | Xác nhận phản hồi HTTP và trạng thái giao dịch khớp chính xác hợp đồng nguồn. Đối chiếu JWT claims, cookie/header transport, refresh-token rotation/revocation và khả năng đăng nhập bằng mật khẩu theo tình huống; không chấp nhận token/session cũ ngoài kỳ vọng. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: Each accepted refresh has one successor; prior token revoked; replaced-by chain is correct; replay cannot create a second active branch [Đối chiếu cho biến thể: Token replacement chain and replay: M1 has seeded refresh-token records · each variant uses isolated DB — flow=two-step-chain; sequenceVariant=2] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: AuthService.RefreshTokenAsync; RefreshToken entity. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 73. ID-TOKEN-0073 — Chuỗi xoay vòng & chống phát lại Refresh Token [M1 has seeded refresh-token records · each variant uses isolated DB] — flow=two-step-chain; sequenceVariant=3 [ID-TOKEN-0073]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 73 |
| 2 | **ID/Mã kiểm thử** | ID-TOKEN-0073 |
| 3 | **Tên kiểm thử** | Chuỗi xoay vòng & chống phát lại Refresh Token [M1 has seeded refresh-token records · each variant uses isolated DB] — flow=two-step-chain; sequenceVariant=3 [ID-TOKEN-0073] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Refresh rotation sequence' khi 'Token replacement chain and replay' bằng dữ liệu 'flow=two-step-chain; sequenceVariant=3'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: M1 has seeded refresh-token records; each variant uses isolated DB |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: ; cookie/body/header source exactly as TestData; use matching refresh-token fixture. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Token replacement chain and replay: M1 has seeded refresh-token records · each variant uses isolated DB — flow=two-step-chain; sequenceVariant=3]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: M1 has seeded refresh-token records · each variant uses isolated DB] Fixture values: M1 has seeded refresh-token records; each variant uses isolated DB; case input: flow=two-step-chain; sequenceVariant=3; request/action: ; cookie/body/header source exactly as TestData; use matching refresh-token fixture |
| 8 | **Kết quả mong đợi** | Xác nhận phản hồi HTTP và trạng thái giao dịch khớp chính xác hợp đồng nguồn. Đối chiếu JWT claims, cookie/header transport, refresh-token rotation/revocation và khả năng đăng nhập bằng mật khẩu theo tình huống; không chấp nhận token/session cũ ngoài kỳ vọng. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: Each accepted refresh has one successor; prior token revoked; replaced-by chain is correct; replay cannot create a second active branch [Đối chiếu cho biến thể: Token replacement chain and replay: M1 has seeded refresh-token records · each variant uses isolated DB — flow=two-step-chain; sequenceVariant=3] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: AuthService.RefreshTokenAsync; RefreshToken entity. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 74. ID-TOKEN-0074 — Chuỗi xoay vòng & chống phát lại Refresh Token [M1 has seeded refresh-token records · each variant uses isolated DB] — flow=two-step-chain; sequenceVariant=4 [ID-TOKEN-0074]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 74 |
| 2 | **ID/Mã kiểm thử** | ID-TOKEN-0074 |
| 3 | **Tên kiểm thử** | Chuỗi xoay vòng & chống phát lại Refresh Token [M1 has seeded refresh-token records · each variant uses isolated DB] — flow=two-step-chain; sequenceVariant=4 [ID-TOKEN-0074] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Refresh rotation sequence' khi 'Token replacement chain and replay' bằng dữ liệu 'flow=two-step-chain; sequenceVariant=4'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: M1 has seeded refresh-token records; each variant uses isolated DB |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: ; cookie/body/header source exactly as TestData; use matching refresh-token fixture. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Token replacement chain and replay: M1 has seeded refresh-token records · each variant uses isolated DB — flow=two-step-chain; sequenceVariant=4]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: M1 has seeded refresh-token records · each variant uses isolated DB] Fixture values: M1 has seeded refresh-token records; each variant uses isolated DB; case input: flow=two-step-chain; sequenceVariant=4; request/action: ; cookie/body/header source exactly as TestData; use matching refresh-token fixture |
| 8 | **Kết quả mong đợi** | Xác nhận phản hồi HTTP và trạng thái giao dịch khớp chính xác hợp đồng nguồn. Đối chiếu JWT claims, cookie/header transport, refresh-token rotation/revocation và khả năng đăng nhập bằng mật khẩu theo tình huống; không chấp nhận token/session cũ ngoài kỳ vọng. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: Each accepted refresh has one successor; prior token revoked; replaced-by chain is correct; replay cannot create a second active branch [Đối chiếu cho biến thể: Token replacement chain and replay: M1 has seeded refresh-token records · each variant uses isolated DB — flow=two-step-chain; sequenceVariant=4] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: AuthService.RefreshTokenAsync; RefreshToken entity. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 75. ID-TOKEN-0075 — Chuỗi xoay vòng & chống phát lại Refresh Token [M1 has seeded refresh-token records · each variant uses isolated DB] — flow=two-step-chain; sequenceVariant=5 [ID-TOKEN-0075]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 75 |
| 2 | **ID/Mã kiểm thử** | ID-TOKEN-0075 |
| 3 | **Tên kiểm thử** | Chuỗi xoay vòng & chống phát lại Refresh Token [M1 has seeded refresh-token records · each variant uses isolated DB] — flow=two-step-chain; sequenceVariant=5 [ID-TOKEN-0075] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Refresh rotation sequence' khi 'Token replacement chain and replay' bằng dữ liệu 'flow=two-step-chain; sequenceVariant=5'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: M1 has seeded refresh-token records; each variant uses isolated DB |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: ; cookie/body/header source exactly as TestData; use matching refresh-token fixture. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Token replacement chain and replay: M1 has seeded refresh-token records · each variant uses isolated DB — flow=two-step-chain; sequenceVariant=5]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: M1 has seeded refresh-token records · each variant uses isolated DB] Fixture values: M1 has seeded refresh-token records; each variant uses isolated DB; case input: flow=two-step-chain; sequenceVariant=5; request/action: ; cookie/body/header source exactly as TestData; use matching refresh-token fixture |
| 8 | **Kết quả mong đợi** | Xác nhận phản hồi HTTP và trạng thái giao dịch khớp chính xác hợp đồng nguồn. Đối chiếu JWT claims, cookie/header transport, refresh-token rotation/revocation và khả năng đăng nhập bằng mật khẩu theo tình huống; không chấp nhận token/session cũ ngoài kỳ vọng. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: Each accepted refresh has one successor; prior token revoked; replaced-by chain is correct; replay cannot create a second active branch [Đối chiếu cho biến thể: Token replacement chain and replay: M1 has seeded refresh-token records · each variant uses isolated DB — flow=two-step-chain; sequenceVariant=5] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: AuthService.RefreshTokenAsync; RefreshToken entity. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 76. ID-TOKEN-0076 — Chuỗi xoay vòng & chống phát lại Refresh Token [M1 has seeded refresh-token records · each variant uses isolated DB] — flow=four-step-chain; sequenceVariant=1 [ID-TOKEN-0076]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 76 |
| 2 | **ID/Mã kiểm thử** | ID-TOKEN-0076 |
| 3 | **Tên kiểm thử** | Chuỗi xoay vòng & chống phát lại Refresh Token [M1 has seeded refresh-token records · each variant uses isolated DB] — flow=four-step-chain; sequenceVariant=1 [ID-TOKEN-0076] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Refresh rotation sequence' khi 'Token replacement chain and replay' bằng dữ liệu 'flow=four-step-chain; sequenceVariant=1'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: M1 has seeded refresh-token records; each variant uses isolated DB |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: ; cookie/body/header source exactly as TestData; use matching refresh-token fixture. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Token replacement chain and replay: M1 has seeded refresh-token records · each variant uses isolated DB — flow=four-step-chain; sequenceVariant=1]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: M1 has seeded refresh-token records · each variant uses isolated DB] Fixture values: M1 has seeded refresh-token records; each variant uses isolated DB; case input: flow=four-step-chain; sequenceVariant=1; request/action: ; cookie/body/header source exactly as TestData; use matching refresh-token fixture |
| 8 | **Kết quả mong đợi** | Xác nhận phản hồi HTTP và trạng thái giao dịch khớp chính xác hợp đồng nguồn. Đối chiếu JWT claims, cookie/header transport, refresh-token rotation/revocation và khả năng đăng nhập bằng mật khẩu theo tình huống; không chấp nhận token/session cũ ngoài kỳ vọng. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: Each accepted refresh has one successor; prior token revoked; replaced-by chain is correct; replay cannot create a second active branch [Đối chiếu cho biến thể: Token replacement chain and replay: M1 has seeded refresh-token records · each variant uses isolated DB — flow=four-step-chain; sequenceVariant=1] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: AuthService.RefreshTokenAsync; RefreshToken entity. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 77. ID-TOKEN-0077 — Chuỗi xoay vòng & chống phát lại Refresh Token [M1 has seeded refresh-token records · each variant uses isolated DB] — flow=four-step-chain; sequenceVariant=2 [ID-TOKEN-0077]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 77 |
| 2 | **ID/Mã kiểm thử** | ID-TOKEN-0077 |
| 3 | **Tên kiểm thử** | Chuỗi xoay vòng & chống phát lại Refresh Token [M1 has seeded refresh-token records · each variant uses isolated DB] — flow=four-step-chain; sequenceVariant=2 [ID-TOKEN-0077] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Refresh rotation sequence' khi 'Token replacement chain and replay' bằng dữ liệu 'flow=four-step-chain; sequenceVariant=2'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: M1 has seeded refresh-token records; each variant uses isolated DB |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: ; cookie/body/header source exactly as TestData; use matching refresh-token fixture. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Token replacement chain and replay: M1 has seeded refresh-token records · each variant uses isolated DB — flow=four-step-chain; sequenceVariant=2]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: M1 has seeded refresh-token records · each variant uses isolated DB] Fixture values: M1 has seeded refresh-token records; each variant uses isolated DB; case input: flow=four-step-chain; sequenceVariant=2; request/action: ; cookie/body/header source exactly as TestData; use matching refresh-token fixture |
| 8 | **Kết quả mong đợi** | Xác nhận phản hồi HTTP và trạng thái giao dịch khớp chính xác hợp đồng nguồn. Đối chiếu JWT claims, cookie/header transport, refresh-token rotation/revocation và khả năng đăng nhập bằng mật khẩu theo tình huống; không chấp nhận token/session cũ ngoài kỳ vọng. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: Each accepted refresh has one successor; prior token revoked; replaced-by chain is correct; replay cannot create a second active branch [Đối chiếu cho biến thể: Token replacement chain and replay: M1 has seeded refresh-token records · each variant uses isolated DB — flow=four-step-chain; sequenceVariant=2] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: AuthService.RefreshTokenAsync; RefreshToken entity. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 78. ID-TOKEN-0078 — Chuỗi xoay vòng & chống phát lại Refresh Token [M1 has seeded refresh-token records · each variant uses isolated DB] — flow=four-step-chain; sequenceVariant=3 [ID-TOKEN-0078]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 78 |
| 2 | **ID/Mã kiểm thử** | ID-TOKEN-0078 |
| 3 | **Tên kiểm thử** | Chuỗi xoay vòng & chống phát lại Refresh Token [M1 has seeded refresh-token records · each variant uses isolated DB] — flow=four-step-chain; sequenceVariant=3 [ID-TOKEN-0078] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Refresh rotation sequence' khi 'Token replacement chain and replay' bằng dữ liệu 'flow=four-step-chain; sequenceVariant=3'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: M1 has seeded refresh-token records; each variant uses isolated DB |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: ; cookie/body/header source exactly as TestData; use matching refresh-token fixture. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Token replacement chain and replay: M1 has seeded refresh-token records · each variant uses isolated DB — flow=four-step-chain; sequenceVariant=3]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: M1 has seeded refresh-token records · each variant uses isolated DB] Fixture values: M1 has seeded refresh-token records; each variant uses isolated DB; case input: flow=four-step-chain; sequenceVariant=3; request/action: ; cookie/body/header source exactly as TestData; use matching refresh-token fixture |
| 8 | **Kết quả mong đợi** | Xác nhận phản hồi HTTP và trạng thái giao dịch khớp chính xác hợp đồng nguồn. Đối chiếu JWT claims, cookie/header transport, refresh-token rotation/revocation và khả năng đăng nhập bằng mật khẩu theo tình huống; không chấp nhận token/session cũ ngoài kỳ vọng. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: Each accepted refresh has one successor; prior token revoked; replaced-by chain is correct; replay cannot create a second active branch [Đối chiếu cho biến thể: Token replacement chain and replay: M1 has seeded refresh-token records · each variant uses isolated DB — flow=four-step-chain; sequenceVariant=3] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: AuthService.RefreshTokenAsync; RefreshToken entity. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 79. ID-TOKEN-0079 — Chuỗi xoay vòng & chống phát lại Refresh Token [M1 has seeded refresh-token records · each variant uses isolated DB] — flow=four-step-chain; sequenceVariant=4 [ID-TOKEN-0079]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 79 |
| 2 | **ID/Mã kiểm thử** | ID-TOKEN-0079 |
| 3 | **Tên kiểm thử** | Chuỗi xoay vòng & chống phát lại Refresh Token [M1 has seeded refresh-token records · each variant uses isolated DB] — flow=four-step-chain; sequenceVariant=4 [ID-TOKEN-0079] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Refresh rotation sequence' khi 'Token replacement chain and replay' bằng dữ liệu 'flow=four-step-chain; sequenceVariant=4'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: M1 has seeded refresh-token records; each variant uses isolated DB |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: ; cookie/body/header source exactly as TestData; use matching refresh-token fixture. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Token replacement chain and replay: M1 has seeded refresh-token records · each variant uses isolated DB — flow=four-step-chain; sequenceVariant=4]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: M1 has seeded refresh-token records · each variant uses isolated DB] Fixture values: M1 has seeded refresh-token records; each variant uses isolated DB; case input: flow=four-step-chain; sequenceVariant=4; request/action: ; cookie/body/header source exactly as TestData; use matching refresh-token fixture |
| 8 | **Kết quả mong đợi** | Xác nhận phản hồi HTTP và trạng thái giao dịch khớp chính xác hợp đồng nguồn. Đối chiếu JWT claims, cookie/header transport, refresh-token rotation/revocation và khả năng đăng nhập bằng mật khẩu theo tình huống; không chấp nhận token/session cũ ngoài kỳ vọng. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: Each accepted refresh has one successor; prior token revoked; replaced-by chain is correct; replay cannot create a second active branch [Đối chiếu cho biến thể: Token replacement chain and replay: M1 has seeded refresh-token records · each variant uses isolated DB — flow=four-step-chain; sequenceVariant=4] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: AuthService.RefreshTokenAsync; RefreshToken entity. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 80. ID-TOKEN-0080 — Chuỗi xoay vòng & chống phát lại Refresh Token [M1 has seeded refresh-token records · each variant uses isolated DB] — flow=four-step-chain; sequenceVariant=5 [ID-TOKEN-0080]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 80 |
| 2 | **ID/Mã kiểm thử** | ID-TOKEN-0080 |
| 3 | **Tên kiểm thử** | Chuỗi xoay vòng & chống phát lại Refresh Token [M1 has seeded refresh-token records · each variant uses isolated DB] — flow=four-step-chain; sequenceVariant=5 [ID-TOKEN-0080] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Refresh rotation sequence' khi 'Token replacement chain and replay' bằng dữ liệu 'flow=four-step-chain; sequenceVariant=5'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: M1 has seeded refresh-token records; each variant uses isolated DB |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: ; cookie/body/header source exactly as TestData; use matching refresh-token fixture. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Token replacement chain and replay: M1 has seeded refresh-token records · each variant uses isolated DB — flow=four-step-chain; sequenceVariant=5]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: M1 has seeded refresh-token records · each variant uses isolated DB] Fixture values: M1 has seeded refresh-token records; each variant uses isolated DB; case input: flow=four-step-chain; sequenceVariant=5; request/action: ; cookie/body/header source exactly as TestData; use matching refresh-token fixture |
| 8 | **Kết quả mong đợi** | Xác nhận phản hồi HTTP và trạng thái giao dịch khớp chính xác hợp đồng nguồn. Đối chiếu JWT claims, cookie/header transport, refresh-token rotation/revocation và khả năng đăng nhập bằng mật khẩu theo tình huống; không chấp nhận token/session cũ ngoài kỳ vọng. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: Each accepted refresh has one successor; prior token revoked; replaced-by chain is correct; replay cannot create a second active branch [Đối chiếu cho biến thể: Token replacement chain and replay: M1 has seeded refresh-token records · each variant uses isolated DB — flow=four-step-chain; sequenceVariant=5] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: AuthService.RefreshTokenAsync; RefreshToken entity. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 81. ID-TOKEN-0081 — Chuỗi xoay vòng & chống phát lại Refresh Token [M1 has seeded refresh-token records · each variant uses isolated DB] — flow=two-independent-sessions; sequenceVariant=1 [ID-TOKEN-0081]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 81 |
| 2 | **ID/Mã kiểm thử** | ID-TOKEN-0081 |
| 3 | **Tên kiểm thử** | Chuỗi xoay vòng & chống phát lại Refresh Token [M1 has seeded refresh-token records · each variant uses isolated DB] — flow=two-independent-sessions; sequenceVariant=1 [ID-TOKEN-0081] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Refresh rotation sequence' khi 'Token replacement chain and replay' bằng dữ liệu 'flow=two-independent-sessions; sequenceVariant=1'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: M1 has seeded refresh-token records; each variant uses isolated DB |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: ; cookie/body/header source exactly as TestData; use matching refresh-token fixture. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Token replacement chain and replay: M1 has seeded refresh-token records · each variant uses isolated DB — flow=two-independent-sessions; sequenceVariant=1]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: M1 has seeded refresh-token records · each variant uses isolated DB] Fixture values: M1 has seeded refresh-token records; each variant uses isolated DB; case input: flow=two-independent-sessions; sequenceVariant=1; request/action: ; cookie/body/header source exactly as TestData; use matching refresh-token fixture |
| 8 | **Kết quả mong đợi** | Xác nhận phản hồi HTTP và trạng thái giao dịch khớp chính xác hợp đồng nguồn. Đối chiếu JWT claims, cookie/header transport, refresh-token rotation/revocation và khả năng đăng nhập bằng mật khẩu theo tình huống; không chấp nhận token/session cũ ngoài kỳ vọng. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: Each accepted refresh has one successor; prior token revoked; replaced-by chain is correct; replay cannot create a second active branch [Đối chiếu cho biến thể: Token replacement chain and replay: M1 has seeded refresh-token records · each variant uses isolated DB — flow=two-independent-sessions; sequenceVariant=1] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: AuthService.RefreshTokenAsync; RefreshToken entity. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 82. ID-TOKEN-0082 — Chuỗi xoay vòng & chống phát lại Refresh Token [M1 has seeded refresh-token records · each variant uses isolated DB] — flow=two-independent-sessions; sequenceVariant=2 [ID-TOKEN-0082]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 82 |
| 2 | **ID/Mã kiểm thử** | ID-TOKEN-0082 |
| 3 | **Tên kiểm thử** | Chuỗi xoay vòng & chống phát lại Refresh Token [M1 has seeded refresh-token records · each variant uses isolated DB] — flow=two-independent-sessions; sequenceVariant=2 [ID-TOKEN-0082] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Refresh rotation sequence' khi 'Token replacement chain and replay' bằng dữ liệu 'flow=two-independent-sessions; sequenceVariant=2'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: M1 has seeded refresh-token records; each variant uses isolated DB |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: ; cookie/body/header source exactly as TestData; use matching refresh-token fixture. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Token replacement chain and replay: M1 has seeded refresh-token records · each variant uses isolated DB — flow=two-independent-sessions; sequenceVariant=2]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: M1 has seeded refresh-token records · each variant uses isolated DB] Fixture values: M1 has seeded refresh-token records; each variant uses isolated DB; case input: flow=two-independent-sessions; sequenceVariant=2; request/action: ; cookie/body/header source exactly as TestData; use matching refresh-token fixture |
| 8 | **Kết quả mong đợi** | Xác nhận phản hồi HTTP và trạng thái giao dịch khớp chính xác hợp đồng nguồn. Đối chiếu JWT claims, cookie/header transport, refresh-token rotation/revocation và khả năng đăng nhập bằng mật khẩu theo tình huống; không chấp nhận token/session cũ ngoài kỳ vọng. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: Each accepted refresh has one successor; prior token revoked; replaced-by chain is correct; replay cannot create a second active branch [Đối chiếu cho biến thể: Token replacement chain and replay: M1 has seeded refresh-token records · each variant uses isolated DB — flow=two-independent-sessions; sequenceVariant=2] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: AuthService.RefreshTokenAsync; RefreshToken entity. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 83. ID-TOKEN-0083 — Chuỗi xoay vòng & chống phát lại Refresh Token [M1 has seeded refresh-token records · each variant uses isolated DB] — flow=two-independent-sessions; sequenceVariant=3 [ID-TOKEN-0083]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 83 |
| 2 | **ID/Mã kiểm thử** | ID-TOKEN-0083 |
| 3 | **Tên kiểm thử** | Chuỗi xoay vòng & chống phát lại Refresh Token [M1 has seeded refresh-token records · each variant uses isolated DB] — flow=two-independent-sessions; sequenceVariant=3 [ID-TOKEN-0083] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Refresh rotation sequence' khi 'Token replacement chain and replay' bằng dữ liệu 'flow=two-independent-sessions; sequenceVariant=3'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: M1 has seeded refresh-token records; each variant uses isolated DB |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: ; cookie/body/header source exactly as TestData; use matching refresh-token fixture. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Token replacement chain and replay: M1 has seeded refresh-token records · each variant uses isolated DB — flow=two-independent-sessions; sequenceVariant=3]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: M1 has seeded refresh-token records · each variant uses isolated DB] Fixture values: M1 has seeded refresh-token records; each variant uses isolated DB; case input: flow=two-independent-sessions; sequenceVariant=3; request/action: ; cookie/body/header source exactly as TestData; use matching refresh-token fixture |
| 8 | **Kết quả mong đợi** | Xác nhận phản hồi HTTP và trạng thái giao dịch khớp chính xác hợp đồng nguồn. Đối chiếu JWT claims, cookie/header transport, refresh-token rotation/revocation và khả năng đăng nhập bằng mật khẩu theo tình huống; không chấp nhận token/session cũ ngoài kỳ vọng. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: Each accepted refresh has one successor; prior token revoked; replaced-by chain is correct; replay cannot create a second active branch [Đối chiếu cho biến thể: Token replacement chain and replay: M1 has seeded refresh-token records · each variant uses isolated DB — flow=two-independent-sessions; sequenceVariant=3] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: AuthService.RefreshTokenAsync; RefreshToken entity. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 84. ID-TOKEN-0084 — Chuỗi xoay vòng & chống phát lại Refresh Token [M1 has seeded refresh-token records · each variant uses isolated DB] — flow=two-independent-sessions; sequenceVariant=4 [ID-TOKEN-0084]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 84 |
| 2 | **ID/Mã kiểm thử** | ID-TOKEN-0084 |
| 3 | **Tên kiểm thử** | Chuỗi xoay vòng & chống phát lại Refresh Token [M1 has seeded refresh-token records · each variant uses isolated DB] — flow=two-independent-sessions; sequenceVariant=4 [ID-TOKEN-0084] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Refresh rotation sequence' khi 'Token replacement chain and replay' bằng dữ liệu 'flow=two-independent-sessions; sequenceVariant=4'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: M1 has seeded refresh-token records; each variant uses isolated DB |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: ; cookie/body/header source exactly as TestData; use matching refresh-token fixture. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Token replacement chain and replay: M1 has seeded refresh-token records · each variant uses isolated DB — flow=two-independent-sessions; sequenceVariant=4]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: M1 has seeded refresh-token records · each variant uses isolated DB] Fixture values: M1 has seeded refresh-token records; each variant uses isolated DB; case input: flow=two-independent-sessions; sequenceVariant=4; request/action: ; cookie/body/header source exactly as TestData; use matching refresh-token fixture |
| 8 | **Kết quả mong đợi** | Xác nhận phản hồi HTTP và trạng thái giao dịch khớp chính xác hợp đồng nguồn. Đối chiếu JWT claims, cookie/header transport, refresh-token rotation/revocation và khả năng đăng nhập bằng mật khẩu theo tình huống; không chấp nhận token/session cũ ngoài kỳ vọng. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: Each accepted refresh has one successor; prior token revoked; replaced-by chain is correct; replay cannot create a second active branch [Đối chiếu cho biến thể: Token replacement chain and replay: M1 has seeded refresh-token records · each variant uses isolated DB — flow=two-independent-sessions; sequenceVariant=4] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: AuthService.RefreshTokenAsync; RefreshToken entity. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 85. ID-TOKEN-0085 — Chuỗi xoay vòng & chống phát lại Refresh Token [M1 has seeded refresh-token records · each variant uses isolated DB] — flow=two-independent-sessions; sequenceVariant=5 [ID-TOKEN-0085]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 85 |
| 2 | **ID/Mã kiểm thử** | ID-TOKEN-0085 |
| 3 | **Tên kiểm thử** | Chuỗi xoay vòng & chống phát lại Refresh Token [M1 has seeded refresh-token records · each variant uses isolated DB] — flow=two-independent-sessions; sequenceVariant=5 [ID-TOKEN-0085] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Refresh rotation sequence' khi 'Token replacement chain and replay' bằng dữ liệu 'flow=two-independent-sessions; sequenceVariant=5'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: M1 has seeded refresh-token records; each variant uses isolated DB |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: ; cookie/body/header source exactly as TestData; use matching refresh-token fixture. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Token replacement chain and replay: M1 has seeded refresh-token records · each variant uses isolated DB — flow=two-independent-sessions; sequenceVariant=5]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: M1 has seeded refresh-token records · each variant uses isolated DB] Fixture values: M1 has seeded refresh-token records; each variant uses isolated DB; case input: flow=two-independent-sessions; sequenceVariant=5; request/action: ; cookie/body/header source exactly as TestData; use matching refresh-token fixture |
| 8 | **Kết quả mong đợi** | Xác nhận phản hồi HTTP và trạng thái giao dịch khớp chính xác hợp đồng nguồn. Đối chiếu JWT claims, cookie/header transport, refresh-token rotation/revocation và khả năng đăng nhập bằng mật khẩu theo tình huống; không chấp nhận token/session cũ ngoài kỳ vọng. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: Each accepted refresh has one successor; prior token revoked; replaced-by chain is correct; replay cannot create a second active branch [Đối chiếu cho biến thể: Token replacement chain and replay: M1 has seeded refresh-token records · each variant uses isolated DB — flow=two-independent-sessions; sequenceVariant=5] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: AuthService.RefreshTokenAsync; RefreshToken entity. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 86. ID-TOKEN-0086 — Chuỗi xoay vòng & chống phát lại Refresh Token [M1 has seeded refresh-token records · each variant uses isolated DB] — flow=logout-then-refresh; sequenceVariant=1 [ID-TOKEN-0086]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 86 |
| 2 | **ID/Mã kiểm thử** | ID-TOKEN-0086 |
| 3 | **Tên kiểm thử** | Chuỗi xoay vòng & chống phát lại Refresh Token [M1 has seeded refresh-token records · each variant uses isolated DB] — flow=logout-then-refresh; sequenceVariant=1 [ID-TOKEN-0086] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Refresh rotation sequence' khi 'Token replacement chain and replay' bằng dữ liệu 'flow=logout-then-refresh; sequenceVariant=1'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: M1 has seeded refresh-token records; each variant uses isolated DB |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: ; cookie/body/header source exactly as TestData; use matching refresh-token fixture. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Token replacement chain and replay: M1 has seeded refresh-token records · each variant uses isolated DB — flow=logout-then-refresh; sequenceVariant=1]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: M1 has seeded refresh-token records · each variant uses isolated DB] Fixture values: M1 has seeded refresh-token records; each variant uses isolated DB; case input: flow=logout-then-refresh; sequenceVariant=1; request/action: ; cookie/body/header source exactly as TestData; use matching refresh-token fixture |
| 8 | **Kết quả mong đợi** | Xác nhận phản hồi HTTP và trạng thái giao dịch khớp chính xác hợp đồng nguồn. Đối chiếu JWT claims, cookie/header transport, refresh-token rotation/revocation và khả năng đăng nhập bằng mật khẩu theo tình huống; không chấp nhận token/session cũ ngoài kỳ vọng. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: Each accepted refresh has one successor; prior token revoked; replaced-by chain is correct; replay cannot create a second active branch [Đối chiếu cho biến thể: Token replacement chain and replay: M1 has seeded refresh-token records · each variant uses isolated DB — flow=logout-then-refresh; sequenceVariant=1] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: AuthService.RefreshTokenAsync; RefreshToken entity. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 87. ID-TOKEN-0087 — Chuỗi xoay vòng & chống phát lại Refresh Token [M1 has seeded refresh-token records · each variant uses isolated DB] — flow=logout-then-refresh; sequenceVariant=2 [ID-TOKEN-0087]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 87 |
| 2 | **ID/Mã kiểm thử** | ID-TOKEN-0087 |
| 3 | **Tên kiểm thử** | Chuỗi xoay vòng & chống phát lại Refresh Token [M1 has seeded refresh-token records · each variant uses isolated DB] — flow=logout-then-refresh; sequenceVariant=2 [ID-TOKEN-0087] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Refresh rotation sequence' khi 'Token replacement chain and replay' bằng dữ liệu 'flow=logout-then-refresh; sequenceVariant=2'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: M1 has seeded refresh-token records; each variant uses isolated DB |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: ; cookie/body/header source exactly as TestData; use matching refresh-token fixture. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Token replacement chain and replay: M1 has seeded refresh-token records · each variant uses isolated DB — flow=logout-then-refresh; sequenceVariant=2]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: M1 has seeded refresh-token records · each variant uses isolated DB] Fixture values: M1 has seeded refresh-token records; each variant uses isolated DB; case input: flow=logout-then-refresh; sequenceVariant=2; request/action: ; cookie/body/header source exactly as TestData; use matching refresh-token fixture |
| 8 | **Kết quả mong đợi** | Xác nhận phản hồi HTTP và trạng thái giao dịch khớp chính xác hợp đồng nguồn. Đối chiếu JWT claims, cookie/header transport, refresh-token rotation/revocation và khả năng đăng nhập bằng mật khẩu theo tình huống; không chấp nhận token/session cũ ngoài kỳ vọng. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: Each accepted refresh has one successor; prior token revoked; replaced-by chain is correct; replay cannot create a second active branch [Đối chiếu cho biến thể: Token replacement chain and replay: M1 has seeded refresh-token records · each variant uses isolated DB — flow=logout-then-refresh; sequenceVariant=2] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: AuthService.RefreshTokenAsync; RefreshToken entity. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 88. ID-TOKEN-0088 — Chuỗi xoay vòng & chống phát lại Refresh Token [M1 has seeded refresh-token records · each variant uses isolated DB] — flow=logout-then-refresh; sequenceVariant=3 [ID-TOKEN-0088]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 88 |
| 2 | **ID/Mã kiểm thử** | ID-TOKEN-0088 |
| 3 | **Tên kiểm thử** | Chuỗi xoay vòng & chống phát lại Refresh Token [M1 has seeded refresh-token records · each variant uses isolated DB] — flow=logout-then-refresh; sequenceVariant=3 [ID-TOKEN-0088] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Refresh rotation sequence' khi 'Token replacement chain and replay' bằng dữ liệu 'flow=logout-then-refresh; sequenceVariant=3'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: M1 has seeded refresh-token records; each variant uses isolated DB |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: ; cookie/body/header source exactly as TestData; use matching refresh-token fixture. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Token replacement chain and replay: M1 has seeded refresh-token records · each variant uses isolated DB — flow=logout-then-refresh; sequenceVariant=3]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: M1 has seeded refresh-token records · each variant uses isolated DB] Fixture values: M1 has seeded refresh-token records; each variant uses isolated DB; case input: flow=logout-then-refresh; sequenceVariant=3; request/action: ; cookie/body/header source exactly as TestData; use matching refresh-token fixture |
| 8 | **Kết quả mong đợi** | Xác nhận phản hồi HTTP và trạng thái giao dịch khớp chính xác hợp đồng nguồn. Đối chiếu JWT claims, cookie/header transport, refresh-token rotation/revocation và khả năng đăng nhập bằng mật khẩu theo tình huống; không chấp nhận token/session cũ ngoài kỳ vọng. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: Each accepted refresh has one successor; prior token revoked; replaced-by chain is correct; replay cannot create a second active branch [Đối chiếu cho biến thể: Token replacement chain and replay: M1 has seeded refresh-token records · each variant uses isolated DB — flow=logout-then-refresh; sequenceVariant=3] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: AuthService.RefreshTokenAsync; RefreshToken entity. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 89. ID-TOKEN-0089 — Chuỗi xoay vòng & chống phát lại Refresh Token [M1 has seeded refresh-token records · each variant uses isolated DB] — flow=logout-then-refresh; sequenceVariant=4 [ID-TOKEN-0089]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 89 |
| 2 | **ID/Mã kiểm thử** | ID-TOKEN-0089 |
| 3 | **Tên kiểm thử** | Chuỗi xoay vòng & chống phát lại Refresh Token [M1 has seeded refresh-token records · each variant uses isolated DB] — flow=logout-then-refresh; sequenceVariant=4 [ID-TOKEN-0089] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Refresh rotation sequence' khi 'Token replacement chain and replay' bằng dữ liệu 'flow=logout-then-refresh; sequenceVariant=4'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: M1 has seeded refresh-token records; each variant uses isolated DB |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: ; cookie/body/header source exactly as TestData; use matching refresh-token fixture. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Token replacement chain and replay: M1 has seeded refresh-token records · each variant uses isolated DB — flow=logout-then-refresh; sequenceVariant=4]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: M1 has seeded refresh-token records · each variant uses isolated DB] Fixture values: M1 has seeded refresh-token records; each variant uses isolated DB; case input: flow=logout-then-refresh; sequenceVariant=4; request/action: ; cookie/body/header source exactly as TestData; use matching refresh-token fixture |
| 8 | **Kết quả mong đợi** | Xác nhận phản hồi HTTP và trạng thái giao dịch khớp chính xác hợp đồng nguồn. Đối chiếu JWT claims, cookie/header transport, refresh-token rotation/revocation và khả năng đăng nhập bằng mật khẩu theo tình huống; không chấp nhận token/session cũ ngoài kỳ vọng. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: Each accepted refresh has one successor; prior token revoked; replaced-by chain is correct; replay cannot create a second active branch [Đối chiếu cho biến thể: Token replacement chain and replay: M1 has seeded refresh-token records · each variant uses isolated DB — flow=logout-then-refresh; sequenceVariant=4] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: AuthService.RefreshTokenAsync; RefreshToken entity. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 90. ID-TOKEN-0090 — Chuỗi xoay vòng & chống phát lại Refresh Token [M1 has seeded refresh-token records · each variant uses isolated DB] — flow=logout-then-refresh; sequenceVariant=5 [ID-TOKEN-0090]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 90 |
| 2 | **ID/Mã kiểm thử** | ID-TOKEN-0090 |
| 3 | **Tên kiểm thử** | Chuỗi xoay vòng & chống phát lại Refresh Token [M1 has seeded refresh-token records · each variant uses isolated DB] — flow=logout-then-refresh; sequenceVariant=5 [ID-TOKEN-0090] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Refresh rotation sequence' khi 'Token replacement chain and replay' bằng dữ liệu 'flow=logout-then-refresh; sequenceVariant=5'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: M1 has seeded refresh-token records; each variant uses isolated DB |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: ; cookie/body/header source exactly as TestData; use matching refresh-token fixture. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Token replacement chain and replay: M1 has seeded refresh-token records · each variant uses isolated DB — flow=logout-then-refresh; sequenceVariant=5]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: M1 has seeded refresh-token records · each variant uses isolated DB] Fixture values: M1 has seeded refresh-token records; each variant uses isolated DB; case input: flow=logout-then-refresh; sequenceVariant=5; request/action: ; cookie/body/header source exactly as TestData; use matching refresh-token fixture |
| 8 | **Kết quả mong đợi** | Xác nhận phản hồi HTTP và trạng thái giao dịch khớp chính xác hợp đồng nguồn. Đối chiếu JWT claims, cookie/header transport, refresh-token rotation/revocation và khả năng đăng nhập bằng mật khẩu theo tình huống; không chấp nhận token/session cũ ngoài kỳ vọng. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: Each accepted refresh has one successor; prior token revoked; replaced-by chain is correct; replay cannot create a second active branch [Đối chiếu cho biến thể: Token replacement chain and replay: M1 has seeded refresh-token records · each variant uses isolated DB — flow=logout-then-refresh; sequenceVariant=5] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: AuthService.RefreshTokenAsync; RefreshToken entity. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 91. ID-TOKEN-0091 — Xoay vòng Refresh Token dưới truy cập song song [One active M1 refresh token · relational SQL test DB] — requests=2; transport=all-cookie; schedule=simultaneous-barrier [ID-TOKEN-0091]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 91 |
| 2 | **ID/Mã kiểm thử** | ID-TOKEN-0091 |
| 3 | **Tên kiểm thử** | Xoay vòng Refresh Token dưới truy cập song song [One active M1 refresh token · relational SQL test DB] — requests=2; transport=all-cookie; schedule=simultaneous-barrier [ID-TOKEN-0091] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Refresh concurrency' khi 'Single-use refresh under parallel requests' bằng dữ liệu 'requests=2; transport=all-cookie; schedule=simultaneous-barrier'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: One active M1 refresh token; relational SQL test DB |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: ; cookie/body/header source exactly as TestData; use matching refresh-token fixture. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Single-use refresh under parallel requests: One active M1 refresh token · relational SQL test DB — requests=2; transport=all-cookie; schedule=simultaneous-barrier]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: One active M1 refresh token · relational SQL test DB] Fixture values: One active M1 refresh token; relational SQL test DB; case input: requests=2; transport=all-cookie; schedule=simultaneous-barrier; request/action: ; cookie/body/header source exactly as TestData; use matching refresh-token fixture |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 401. Đối chiếu JWT claims, cookie/header transport, refresh-token rotation/revocation và khả năng đăng nhập bằng mật khẩu theo tình huống; không chấp nhận token/session cũ ngoài kỳ vọng. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: At most one request rotates the source token; no more than one active successor; conflicts return controlled 401/409, not duplicate active branches [Đối chiếu cho biến thể: Single-use refresh under parallel requests: One active M1 refresh token · relational SQL test DB — requests=2; transport=all-cookie; schedule=simultaneous-barrier] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: AuthService.RefreshTokenAsync; SQL transaction/concurrency behavior. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 92. ID-TOKEN-0092 — Xoay vòng Refresh Token dưới truy cập song song [One active M1 refresh token · relational SQL test DB] — requests=2; transport=all-cookie; schedule=staggered-5ms [ID-TOKEN-0092]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 92 |
| 2 | **ID/Mã kiểm thử** | ID-TOKEN-0092 |
| 3 | **Tên kiểm thử** | Xoay vòng Refresh Token dưới truy cập song song [One active M1 refresh token · relational SQL test DB] — requests=2; transport=all-cookie; schedule=staggered-5ms [ID-TOKEN-0092] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Refresh concurrency' khi 'Single-use refresh under parallel requests' bằng dữ liệu 'requests=2; transport=all-cookie; schedule=staggered-5ms'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: One active M1 refresh token; relational SQL test DB |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: ; cookie/body/header source exactly as TestData; use matching refresh-token fixture. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Single-use refresh under parallel requests: One active M1 refresh token · relational SQL test DB — requests=2; transport=all-cookie; schedule=staggered-5ms]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: One active M1 refresh token · relational SQL test DB] Fixture values: One active M1 refresh token; relational SQL test DB; case input: requests=2; transport=all-cookie; schedule=staggered-5ms; request/action: ; cookie/body/header source exactly as TestData; use matching refresh-token fixture |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 401. Đối chiếu JWT claims, cookie/header transport, refresh-token rotation/revocation và khả năng đăng nhập bằng mật khẩu theo tình huống; không chấp nhận token/session cũ ngoài kỳ vọng. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: At most one request rotates the source token; no more than one active successor; conflicts return controlled 401/409, not duplicate active branches [Đối chiếu cho biến thể: Single-use refresh under parallel requests: One active M1 refresh token · relational SQL test DB — requests=2; transport=all-cookie; schedule=staggered-5ms] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: AuthService.RefreshTokenAsync; SQL transaction/concurrency behavior. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 93. ID-TOKEN-0093 — Xoay vòng Refresh Token dưới truy cập song song [One active M1 refresh token · relational SQL test DB] — requests=2; transport=all-body; schedule=simultaneous-barrier [ID-TOKEN-0093]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 93 |
| 2 | **ID/Mã kiểm thử** | ID-TOKEN-0093 |
| 3 | **Tên kiểm thử** | Xoay vòng Refresh Token dưới truy cập song song [One active M1 refresh token · relational SQL test DB] — requests=2; transport=all-body; schedule=simultaneous-barrier [ID-TOKEN-0093] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Refresh concurrency' khi 'Single-use refresh under parallel requests' bằng dữ liệu 'requests=2; transport=all-body; schedule=simultaneous-barrier'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: One active M1 refresh token; relational SQL test DB |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: ; cookie/body/header source exactly as TestData; use matching refresh-token fixture. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Single-use refresh under parallel requests: One active M1 refresh token · relational SQL test DB — requests=2; transport=all-body; schedule=simultaneous-barrier]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: One active M1 refresh token · relational SQL test DB] Fixture values: One active M1 refresh token; relational SQL test DB; case input: requests=2; transport=all-body; schedule=simultaneous-barrier; request/action: ; cookie/body/header source exactly as TestData; use matching refresh-token fixture |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 401. Đối chiếu JWT claims, cookie/header transport, refresh-token rotation/revocation và khả năng đăng nhập bằng mật khẩu theo tình huống; không chấp nhận token/session cũ ngoài kỳ vọng. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: At most one request rotates the source token; no more than one active successor; conflicts return controlled 401/409, not duplicate active branches [Đối chiếu cho biến thể: Single-use refresh under parallel requests: One active M1 refresh token · relational SQL test DB — requests=2; transport=all-body; schedule=simultaneous-barrier] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: AuthService.RefreshTokenAsync; SQL transaction/concurrency behavior. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 94. ID-TOKEN-0094 — Xoay vòng Refresh Token dưới truy cập song song [One active M1 refresh token · relational SQL test DB] — requests=2; transport=all-body; schedule=staggered-5ms [ID-TOKEN-0094]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 94 |
| 2 | **ID/Mã kiểm thử** | ID-TOKEN-0094 |
| 3 | **Tên kiểm thử** | Xoay vòng Refresh Token dưới truy cập song song [One active M1 refresh token · relational SQL test DB] — requests=2; transport=all-body; schedule=staggered-5ms [ID-TOKEN-0094] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Refresh concurrency' khi 'Single-use refresh under parallel requests' bằng dữ liệu 'requests=2; transport=all-body; schedule=staggered-5ms'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: One active M1 refresh token; relational SQL test DB |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: ; cookie/body/header source exactly as TestData; use matching refresh-token fixture. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Single-use refresh under parallel requests: One active M1 refresh token · relational SQL test DB — requests=2; transport=all-body; schedule=staggered-5ms]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: One active M1 refresh token · relational SQL test DB] Fixture values: One active M1 refresh token; relational SQL test DB; case input: requests=2; transport=all-body; schedule=staggered-5ms; request/action: ; cookie/body/header source exactly as TestData; use matching refresh-token fixture |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 401. Đối chiếu JWT claims, cookie/header transport, refresh-token rotation/revocation và khả năng đăng nhập bằng mật khẩu theo tình huống; không chấp nhận token/session cũ ngoài kỳ vọng. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: At most one request rotates the source token; no more than one active successor; conflicts return controlled 401/409, not duplicate active branches [Đối chiếu cho biến thể: Single-use refresh under parallel requests: One active M1 refresh token · relational SQL test DB — requests=2; transport=all-body; schedule=staggered-5ms] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: AuthService.RefreshTokenAsync; SQL transaction/concurrency behavior. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 95. ID-TOKEN-0095 — Xoay vòng Refresh Token dưới truy cập song song [One active M1 refresh token · relational SQL test DB] — requests=2; transport=mixed-cookie-body; schedule=simultaneous-barrier [ID-TOKEN-0095]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 95 |
| 2 | **ID/Mã kiểm thử** | ID-TOKEN-0095 |
| 3 | **Tên kiểm thử** | Xoay vòng Refresh Token dưới truy cập song song [One active M1 refresh token · relational SQL test DB] — requests=2; transport=mixed-cookie-body; schedule=simultaneous-barrier [ID-TOKEN-0095] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Refresh concurrency' khi 'Single-use refresh under parallel requests' bằng dữ liệu 'requests=2; transport=mixed-cookie-body; schedule=simultaneous-barrier'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: One active M1 refresh token; relational SQL test DB |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: ; cookie/body/header source exactly as TestData; use matching refresh-token fixture. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Single-use refresh under parallel requests: One active M1 refresh token · relational SQL test DB — requests=2; transport=mixed-cookie-body; schedule=simultaneous-barrier]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: One active M1 refresh token · relational SQL test DB] Fixture values: One active M1 refresh token; relational SQL test DB; case input: requests=2; transport=mixed-cookie-body; schedule=simultaneous-barrier; request/action: ; cookie/body/header source exactly as TestData; use matching refresh-token fixture |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 401. Đối chiếu JWT claims, cookie/header transport, refresh-token rotation/revocation và khả năng đăng nhập bằng mật khẩu theo tình huống; không chấp nhận token/session cũ ngoài kỳ vọng. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: At most one request rotates the source token; no more than one active successor; conflicts return controlled 401/409, not duplicate active branches [Đối chiếu cho biến thể: Single-use refresh under parallel requests: One active M1 refresh token · relational SQL test DB — requests=2; transport=mixed-cookie-body; schedule=simultaneous-barrier] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: AuthService.RefreshTokenAsync; SQL transaction/concurrency behavior. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 96. ID-TOKEN-0096 — Xoay vòng Refresh Token dưới truy cập song song [One active M1 refresh token · relational SQL test DB] — requests=2; transport=mixed-cookie-body; schedule=staggered-5ms [ID-TOKEN-0096]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 96 |
| 2 | **ID/Mã kiểm thử** | ID-TOKEN-0096 |
| 3 | **Tên kiểm thử** | Xoay vòng Refresh Token dưới truy cập song song [One active M1 refresh token · relational SQL test DB] — requests=2; transport=mixed-cookie-body; schedule=staggered-5ms [ID-TOKEN-0096] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Refresh concurrency' khi 'Single-use refresh under parallel requests' bằng dữ liệu 'requests=2; transport=mixed-cookie-body; schedule=staggered-5ms'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: One active M1 refresh token; relational SQL test DB |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: ; cookie/body/header source exactly as TestData; use matching refresh-token fixture. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Single-use refresh under parallel requests: One active M1 refresh token · relational SQL test DB — requests=2; transport=mixed-cookie-body; schedule=staggered-5ms]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: One active M1 refresh token · relational SQL test DB] Fixture values: One active M1 refresh token; relational SQL test DB; case input: requests=2; transport=mixed-cookie-body; schedule=staggered-5ms; request/action: ; cookie/body/header source exactly as TestData; use matching refresh-token fixture |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 401. Đối chiếu JWT claims, cookie/header transport, refresh-token rotation/revocation và khả năng đăng nhập bằng mật khẩu theo tình huống; không chấp nhận token/session cũ ngoài kỳ vọng. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: At most one request rotates the source token; no more than one active successor; conflicts return controlled 401/409, not duplicate active branches [Đối chiếu cho biến thể: Single-use refresh under parallel requests: One active M1 refresh token · relational SQL test DB — requests=2; transport=mixed-cookie-body; schedule=staggered-5ms] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: AuthService.RefreshTokenAsync; SQL transaction/concurrency behavior. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 97. ID-TOKEN-0097 — Xoay vòng Refresh Token dưới truy cập song song [One active M1 refresh token · relational SQL test DB] — requests=5; transport=all-cookie; schedule=simultaneous-barrier [ID-TOKEN-0097]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 97 |
| 2 | **ID/Mã kiểm thử** | ID-TOKEN-0097 |
| 3 | **Tên kiểm thử** | Xoay vòng Refresh Token dưới truy cập song song [One active M1 refresh token · relational SQL test DB] — requests=5; transport=all-cookie; schedule=simultaneous-barrier [ID-TOKEN-0097] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Refresh concurrency' khi 'Single-use refresh under parallel requests' bằng dữ liệu 'requests=5; transport=all-cookie; schedule=simultaneous-barrier'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: One active M1 refresh token; relational SQL test DB |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: ; cookie/body/header source exactly as TestData; use matching refresh-token fixture. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Single-use refresh under parallel requests: One active M1 refresh token · relational SQL test DB — requests=5; transport=all-cookie; schedule=simultaneous-barrier]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: One active M1 refresh token · relational SQL test DB] Fixture values: One active M1 refresh token; relational SQL test DB; case input: requests=5; transport=all-cookie; schedule=simultaneous-barrier; request/action: ; cookie/body/header source exactly as TestData; use matching refresh-token fixture |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 401. Đối chiếu JWT claims, cookie/header transport, refresh-token rotation/revocation và khả năng đăng nhập bằng mật khẩu theo tình huống; không chấp nhận token/session cũ ngoài kỳ vọng. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: At most one request rotates the source token; no more than one active successor; conflicts return controlled 401/409, not duplicate active branches [Đối chiếu cho biến thể: Single-use refresh under parallel requests: One active M1 refresh token · relational SQL test DB — requests=5; transport=all-cookie; schedule=simultaneous-barrier] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: AuthService.RefreshTokenAsync; SQL transaction/concurrency behavior. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 98. ID-TOKEN-0098 — Xoay vòng Refresh Token dưới truy cập song song [One active M1 refresh token · relational SQL test DB] — requests=5; transport=all-cookie; schedule=staggered-5ms [ID-TOKEN-0098]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 98 |
| 2 | **ID/Mã kiểm thử** | ID-TOKEN-0098 |
| 3 | **Tên kiểm thử** | Xoay vòng Refresh Token dưới truy cập song song [One active M1 refresh token · relational SQL test DB] — requests=5; transport=all-cookie; schedule=staggered-5ms [ID-TOKEN-0098] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Refresh concurrency' khi 'Single-use refresh under parallel requests' bằng dữ liệu 'requests=5; transport=all-cookie; schedule=staggered-5ms'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: One active M1 refresh token; relational SQL test DB |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: ; cookie/body/header source exactly as TestData; use matching refresh-token fixture. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Single-use refresh under parallel requests: One active M1 refresh token · relational SQL test DB — requests=5; transport=all-cookie; schedule=staggered-5ms]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: One active M1 refresh token · relational SQL test DB] Fixture values: One active M1 refresh token; relational SQL test DB; case input: requests=5; transport=all-cookie; schedule=staggered-5ms; request/action: ; cookie/body/header source exactly as TestData; use matching refresh-token fixture |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 401. Đối chiếu JWT claims, cookie/header transport, refresh-token rotation/revocation và khả năng đăng nhập bằng mật khẩu theo tình huống; không chấp nhận token/session cũ ngoài kỳ vọng. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: At most one request rotates the source token; no more than one active successor; conflicts return controlled 401/409, not duplicate active branches [Đối chiếu cho biến thể: Single-use refresh under parallel requests: One active M1 refresh token · relational SQL test DB — requests=5; transport=all-cookie; schedule=staggered-5ms] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: AuthService.RefreshTokenAsync; SQL transaction/concurrency behavior. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 99. ID-TOKEN-0099 — Xoay vòng Refresh Token dưới truy cập song song [One active M1 refresh token · relational SQL test DB] — requests=5; transport=all-body; schedule=simultaneous-barrier [ID-TOKEN-0099]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 99 |
| 2 | **ID/Mã kiểm thử** | ID-TOKEN-0099 |
| 3 | **Tên kiểm thử** | Xoay vòng Refresh Token dưới truy cập song song [One active M1 refresh token · relational SQL test DB] — requests=5; transport=all-body; schedule=simultaneous-barrier [ID-TOKEN-0099] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Refresh concurrency' khi 'Single-use refresh under parallel requests' bằng dữ liệu 'requests=5; transport=all-body; schedule=simultaneous-barrier'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: One active M1 refresh token; relational SQL test DB |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: ; cookie/body/header source exactly as TestData; use matching refresh-token fixture. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Single-use refresh under parallel requests: One active M1 refresh token · relational SQL test DB — requests=5; transport=all-body; schedule=simultaneous-barrier]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: One active M1 refresh token · relational SQL test DB] Fixture values: One active M1 refresh token; relational SQL test DB; case input: requests=5; transport=all-body; schedule=simultaneous-barrier; request/action: ; cookie/body/header source exactly as TestData; use matching refresh-token fixture |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 401. Đối chiếu JWT claims, cookie/header transport, refresh-token rotation/revocation và khả năng đăng nhập bằng mật khẩu theo tình huống; không chấp nhận token/session cũ ngoài kỳ vọng. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: At most one request rotates the source token; no more than one active successor; conflicts return controlled 401/409, not duplicate active branches [Đối chiếu cho biến thể: Single-use refresh under parallel requests: One active M1 refresh token · relational SQL test DB — requests=5; transport=all-body; schedule=simultaneous-barrier] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: AuthService.RefreshTokenAsync; SQL transaction/concurrency behavior. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 100. ID-TOKEN-0100 — Xoay vòng Refresh Token dưới truy cập song song [One active M1 refresh token · relational SQL test DB] — requests=5; transport=all-body; schedule=staggered-5ms [ID-TOKEN-0100]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 100 |
| 2 | **ID/Mã kiểm thử** | ID-TOKEN-0100 |
| 3 | **Tên kiểm thử** | Xoay vòng Refresh Token dưới truy cập song song [One active M1 refresh token · relational SQL test DB] — requests=5; transport=all-body; schedule=staggered-5ms [ID-TOKEN-0100] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Refresh concurrency' khi 'Single-use refresh under parallel requests' bằng dữ liệu 'requests=5; transport=all-body; schedule=staggered-5ms'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: One active M1 refresh token; relational SQL test DB |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: ; cookie/body/header source exactly as TestData; use matching refresh-token fixture. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Single-use refresh under parallel requests: One active M1 refresh token · relational SQL test DB — requests=5; transport=all-body; schedule=staggered-5ms]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: One active M1 refresh token · relational SQL test DB] Fixture values: One active M1 refresh token; relational SQL test DB; case input: requests=5; transport=all-body; schedule=staggered-5ms; request/action: ; cookie/body/header source exactly as TestData; use matching refresh-token fixture |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 401. Đối chiếu JWT claims, cookie/header transport, refresh-token rotation/revocation và khả năng đăng nhập bằng mật khẩu theo tình huống; không chấp nhận token/session cũ ngoài kỳ vọng. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: At most one request rotates the source token; no more than one active successor; conflicts return controlled 401/409, not duplicate active branches [Đối chiếu cho biến thể: Single-use refresh under parallel requests: One active M1 refresh token · relational SQL test DB — requests=5; transport=all-body; schedule=staggered-5ms] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: AuthService.RefreshTokenAsync; SQL transaction/concurrency behavior. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 101. ID-TOKEN-0101 — Xoay vòng Refresh Token dưới truy cập song song [One active M1 refresh token · relational SQL test DB] — requests=5; transport=mixed-cookie-body; schedule=simultaneous-barrier [ID-TOKEN-0101]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 101 |
| 2 | **ID/Mã kiểm thử** | ID-TOKEN-0101 |
| 3 | **Tên kiểm thử** | Xoay vòng Refresh Token dưới truy cập song song [One active M1 refresh token · relational SQL test DB] — requests=5; transport=mixed-cookie-body; schedule=simultaneous-barrier [ID-TOKEN-0101] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Refresh concurrency' khi 'Single-use refresh under parallel requests' bằng dữ liệu 'requests=5; transport=mixed-cookie-body; schedule=simultaneous-barrier'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: One active M1 refresh token; relational SQL test DB |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: ; cookie/body/header source exactly as TestData; use matching refresh-token fixture. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Single-use refresh under parallel requests: One active M1 refresh token · relational SQL test DB — requests=5; transport=mixed-cookie-body; schedule=simultaneous-barrier]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: One active M1 refresh token · relational SQL test DB] Fixture values: One active M1 refresh token; relational SQL test DB; case input: requests=5; transport=mixed-cookie-body; schedule=simultaneous-barrier; request/action: ; cookie/body/header source exactly as TestData; use matching refresh-token fixture |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 401. Đối chiếu JWT claims, cookie/header transport, refresh-token rotation/revocation và khả năng đăng nhập bằng mật khẩu theo tình huống; không chấp nhận token/session cũ ngoài kỳ vọng. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: At most one request rotates the source token; no more than one active successor; conflicts return controlled 401/409, not duplicate active branches [Đối chiếu cho biến thể: Single-use refresh under parallel requests: One active M1 refresh token · relational SQL test DB — requests=5; transport=mixed-cookie-body; schedule=simultaneous-barrier] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: AuthService.RefreshTokenAsync; SQL transaction/concurrency behavior. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 102. ID-TOKEN-0102 — Xoay vòng Refresh Token dưới truy cập song song [One active M1 refresh token · relational SQL test DB] — requests=5; transport=mixed-cookie-body; schedule=staggered-5ms [ID-TOKEN-0102]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 102 |
| 2 | **ID/Mã kiểm thử** | ID-TOKEN-0102 |
| 3 | **Tên kiểm thử** | Xoay vòng Refresh Token dưới truy cập song song [One active M1 refresh token · relational SQL test DB] — requests=5; transport=mixed-cookie-body; schedule=staggered-5ms [ID-TOKEN-0102] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Refresh concurrency' khi 'Single-use refresh under parallel requests' bằng dữ liệu 'requests=5; transport=mixed-cookie-body; schedule=staggered-5ms'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: One active M1 refresh token; relational SQL test DB |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: ; cookie/body/header source exactly as TestData; use matching refresh-token fixture. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Single-use refresh under parallel requests: One active M1 refresh token · relational SQL test DB — requests=5; transport=mixed-cookie-body; schedule=staggered-5ms]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: One active M1 refresh token · relational SQL test DB] Fixture values: One active M1 refresh token; relational SQL test DB; case input: requests=5; transport=mixed-cookie-body; schedule=staggered-5ms; request/action: ; cookie/body/header source exactly as TestData; use matching refresh-token fixture |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 401. Đối chiếu JWT claims, cookie/header transport, refresh-token rotation/revocation và khả năng đăng nhập bằng mật khẩu theo tình huống; không chấp nhận token/session cũ ngoài kỳ vọng. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: At most one request rotates the source token; no more than one active successor; conflicts return controlled 401/409, not duplicate active branches [Đối chiếu cho biến thể: Single-use refresh under parallel requests: One active M1 refresh token · relational SQL test DB — requests=5; transport=mixed-cookie-body; schedule=staggered-5ms] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: AuthService.RefreshTokenAsync; SQL transaction/concurrency behavior. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 103. ID-TOKEN-0103 — Xoay vòng Refresh Token dưới truy cập song song [One active M1 refresh token · relational SQL test DB] — requests=10; transport=all-cookie; schedule=simultaneous-barrier [ID-TOKEN-0103]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 103 |
| 2 | **ID/Mã kiểm thử** | ID-TOKEN-0103 |
| 3 | **Tên kiểm thử** | Xoay vòng Refresh Token dưới truy cập song song [One active M1 refresh token · relational SQL test DB] — requests=10; transport=all-cookie; schedule=simultaneous-barrier [ID-TOKEN-0103] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Refresh concurrency' khi 'Single-use refresh under parallel requests' bằng dữ liệu 'requests=10; transport=all-cookie; schedule=simultaneous-barrier'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: One active M1 refresh token; relational SQL test DB |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: ; cookie/body/header source exactly as TestData; use matching refresh-token fixture. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Single-use refresh under parallel requests: One active M1 refresh token · relational SQL test DB — requests=10; transport=all-cookie; schedule=simultaneous-barrier]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: One active M1 refresh token · relational SQL test DB] Fixture values: One active M1 refresh token; relational SQL test DB; case input: requests=10; transport=all-cookie; schedule=simultaneous-barrier; request/action: ; cookie/body/header source exactly as TestData; use matching refresh-token fixture |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 401. Đối chiếu JWT claims, cookie/header transport, refresh-token rotation/revocation và khả năng đăng nhập bằng mật khẩu theo tình huống; không chấp nhận token/session cũ ngoài kỳ vọng. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: At most one request rotates the source token; no more than one active successor; conflicts return controlled 401/409, not duplicate active branches [Đối chiếu cho biến thể: Single-use refresh under parallel requests: One active M1 refresh token · relational SQL test DB — requests=10; transport=all-cookie; schedule=simultaneous-barrier] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: AuthService.RefreshTokenAsync; SQL transaction/concurrency behavior. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 104. ID-TOKEN-0104 — Xoay vòng Refresh Token dưới truy cập song song [One active M1 refresh token · relational SQL test DB] — requests=10; transport=all-cookie; schedule=staggered-5ms [ID-TOKEN-0104]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 104 |
| 2 | **ID/Mã kiểm thử** | ID-TOKEN-0104 |
| 3 | **Tên kiểm thử** | Xoay vòng Refresh Token dưới truy cập song song [One active M1 refresh token · relational SQL test DB] — requests=10; transport=all-cookie; schedule=staggered-5ms [ID-TOKEN-0104] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Refresh concurrency' khi 'Single-use refresh under parallel requests' bằng dữ liệu 'requests=10; transport=all-cookie; schedule=staggered-5ms'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: One active M1 refresh token; relational SQL test DB |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: ; cookie/body/header source exactly as TestData; use matching refresh-token fixture. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Single-use refresh under parallel requests: One active M1 refresh token · relational SQL test DB — requests=10; transport=all-cookie; schedule=staggered-5ms]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: One active M1 refresh token · relational SQL test DB] Fixture values: One active M1 refresh token; relational SQL test DB; case input: requests=10; transport=all-cookie; schedule=staggered-5ms; request/action: ; cookie/body/header source exactly as TestData; use matching refresh-token fixture |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 401. Đối chiếu JWT claims, cookie/header transport, refresh-token rotation/revocation và khả năng đăng nhập bằng mật khẩu theo tình huống; không chấp nhận token/session cũ ngoài kỳ vọng. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: At most one request rotates the source token; no more than one active successor; conflicts return controlled 401/409, not duplicate active branches [Đối chiếu cho biến thể: Single-use refresh under parallel requests: One active M1 refresh token · relational SQL test DB — requests=10; transport=all-cookie; schedule=staggered-5ms] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: AuthService.RefreshTokenAsync; SQL transaction/concurrency behavior. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 105. ID-TOKEN-0105 — Xoay vòng Refresh Token dưới truy cập song song [One active M1 refresh token · relational SQL test DB] — requests=10; transport=all-body; schedule=simultaneous-barrier [ID-TOKEN-0105]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 105 |
| 2 | **ID/Mã kiểm thử** | ID-TOKEN-0105 |
| 3 | **Tên kiểm thử** | Xoay vòng Refresh Token dưới truy cập song song [One active M1 refresh token · relational SQL test DB] — requests=10; transport=all-body; schedule=simultaneous-barrier [ID-TOKEN-0105] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Refresh concurrency' khi 'Single-use refresh under parallel requests' bằng dữ liệu 'requests=10; transport=all-body; schedule=simultaneous-barrier'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: One active M1 refresh token; relational SQL test DB |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: ; cookie/body/header source exactly as TestData; use matching refresh-token fixture. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Single-use refresh under parallel requests: One active M1 refresh token · relational SQL test DB — requests=10; transport=all-body; schedule=simultaneous-barrier]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: One active M1 refresh token · relational SQL test DB] Fixture values: One active M1 refresh token; relational SQL test DB; case input: requests=10; transport=all-body; schedule=simultaneous-barrier; request/action: ; cookie/body/header source exactly as TestData; use matching refresh-token fixture |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 401. Đối chiếu JWT claims, cookie/header transport, refresh-token rotation/revocation và khả năng đăng nhập bằng mật khẩu theo tình huống; không chấp nhận token/session cũ ngoài kỳ vọng. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: At most one request rotates the source token; no more than one active successor; conflicts return controlled 401/409, not duplicate active branches [Đối chiếu cho biến thể: Single-use refresh under parallel requests: One active M1 refresh token · relational SQL test DB — requests=10; transport=all-body; schedule=simultaneous-barrier] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: AuthService.RefreshTokenAsync; SQL transaction/concurrency behavior. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 106. ID-TOKEN-0106 — Xoay vòng Refresh Token dưới truy cập song song [One active M1 refresh token · relational SQL test DB] — requests=10; transport=all-body; schedule=staggered-5ms [ID-TOKEN-0106]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 106 |
| 2 | **ID/Mã kiểm thử** | ID-TOKEN-0106 |
| 3 | **Tên kiểm thử** | Xoay vòng Refresh Token dưới truy cập song song [One active M1 refresh token · relational SQL test DB] — requests=10; transport=all-body; schedule=staggered-5ms [ID-TOKEN-0106] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Refresh concurrency' khi 'Single-use refresh under parallel requests' bằng dữ liệu 'requests=10; transport=all-body; schedule=staggered-5ms'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: One active M1 refresh token; relational SQL test DB |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: ; cookie/body/header source exactly as TestData; use matching refresh-token fixture. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Single-use refresh under parallel requests: One active M1 refresh token · relational SQL test DB — requests=10; transport=all-body; schedule=staggered-5ms]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: One active M1 refresh token · relational SQL test DB] Fixture values: One active M1 refresh token; relational SQL test DB; case input: requests=10; transport=all-body; schedule=staggered-5ms; request/action: ; cookie/body/header source exactly as TestData; use matching refresh-token fixture |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 401. Đối chiếu JWT claims, cookie/header transport, refresh-token rotation/revocation và khả năng đăng nhập bằng mật khẩu theo tình huống; không chấp nhận token/session cũ ngoài kỳ vọng. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: At most one request rotates the source token; no more than one active successor; conflicts return controlled 401/409, not duplicate active branches [Đối chiếu cho biến thể: Single-use refresh under parallel requests: One active M1 refresh token · relational SQL test DB — requests=10; transport=all-body; schedule=staggered-5ms] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: AuthService.RefreshTokenAsync; SQL transaction/concurrency behavior. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 107. ID-TOKEN-0107 — Xoay vòng Refresh Token dưới truy cập song song [One active M1 refresh token · relational SQL test DB] — requests=10; transport=mixed-cookie-body; schedule=simultaneous-barrier [ID-TOKEN-0107]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 107 |
| 2 | **ID/Mã kiểm thử** | ID-TOKEN-0107 |
| 3 | **Tên kiểm thử** | Xoay vòng Refresh Token dưới truy cập song song [One active M1 refresh token · relational SQL test DB] — requests=10; transport=mixed-cookie-body; schedule=simultaneous-barrier [ID-TOKEN-0107] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Refresh concurrency' khi 'Single-use refresh under parallel requests' bằng dữ liệu 'requests=10; transport=mixed-cookie-body; schedule=simultaneous-barrier'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: One active M1 refresh token; relational SQL test DB |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: ; cookie/body/header source exactly as TestData; use matching refresh-token fixture. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Single-use refresh under parallel requests: One active M1 refresh token · relational SQL test DB — requests=10; transport=mixed-cookie-body; schedule=simultaneous-barrier]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: One active M1 refresh token · relational SQL test DB] Fixture values: One active M1 refresh token; relational SQL test DB; case input: requests=10; transport=mixed-cookie-body; schedule=simultaneous-barrier; request/action: ; cookie/body/header source exactly as TestData; use matching refresh-token fixture |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 401. Đối chiếu JWT claims, cookie/header transport, refresh-token rotation/revocation và khả năng đăng nhập bằng mật khẩu theo tình huống; không chấp nhận token/session cũ ngoài kỳ vọng. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: At most one request rotates the source token; no more than one active successor; conflicts return controlled 401/409, not duplicate active branches [Đối chiếu cho biến thể: Single-use refresh under parallel requests: One active M1 refresh token · relational SQL test DB — requests=10; transport=mixed-cookie-body; schedule=simultaneous-barrier] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: AuthService.RefreshTokenAsync; SQL transaction/concurrency behavior. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 108. ID-TOKEN-0108 — Xoay vòng Refresh Token dưới truy cập song song [One active M1 refresh token · relational SQL test DB] — requests=10; transport=mixed-cookie-body; schedule=staggered-5ms [ID-TOKEN-0108]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 108 |
| 2 | **ID/Mã kiểm thử** | ID-TOKEN-0108 |
| 3 | **Tên kiểm thử** | Xoay vòng Refresh Token dưới truy cập song song [One active M1 refresh token · relational SQL test DB] — requests=10; transport=mixed-cookie-body; schedule=staggered-5ms [ID-TOKEN-0108] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Refresh concurrency' khi 'Single-use refresh under parallel requests' bằng dữ liệu 'requests=10; transport=mixed-cookie-body; schedule=staggered-5ms'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: One active M1 refresh token; relational SQL test DB |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: ; cookie/body/header source exactly as TestData; use matching refresh-token fixture. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Single-use refresh under parallel requests: One active M1 refresh token · relational SQL test DB — requests=10; transport=mixed-cookie-body; schedule=staggered-5ms]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: One active M1 refresh token · relational SQL test DB] Fixture values: One active M1 refresh token; relational SQL test DB; case input: requests=10; transport=mixed-cookie-body; schedule=staggered-5ms; request/action: ; cookie/body/header source exactly as TestData; use matching refresh-token fixture |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 401. Đối chiếu JWT claims, cookie/header transport, refresh-token rotation/revocation và khả năng đăng nhập bằng mật khẩu theo tình huống; không chấp nhận token/session cũ ngoài kỳ vọng. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: At most one request rotates the source token; no more than one active successor; conflicts return controlled 401/409, not duplicate active branches [Đối chiếu cho biến thể: Single-use refresh under parallel requests: One active M1 refresh token · relational SQL test DB — requests=10; transport=mixed-cookie-body; schedule=staggered-5ms] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: AuthService.RefreshTokenAsync; SQL transaction/concurrency behavior. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 109. ID-TOKEN-0109 — Xoay vòng Refresh Token dưới truy cập song song [One active M1 refresh token · relational SQL test DB] — requests=20; transport=all-cookie; schedule=simultaneous-barrier [ID-TOKEN-0109]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 109 |
| 2 | **ID/Mã kiểm thử** | ID-TOKEN-0109 |
| 3 | **Tên kiểm thử** | Xoay vòng Refresh Token dưới truy cập song song [One active M1 refresh token · relational SQL test DB] — requests=20; transport=all-cookie; schedule=simultaneous-barrier [ID-TOKEN-0109] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Refresh concurrency' khi 'Single-use refresh under parallel requests' bằng dữ liệu 'requests=20; transport=all-cookie; schedule=simultaneous-barrier'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: One active M1 refresh token; relational SQL test DB |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: ; cookie/body/header source exactly as TestData; use matching refresh-token fixture. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Single-use refresh under parallel requests: One active M1 refresh token · relational SQL test DB — requests=20; transport=all-cookie; schedule=simultaneous-barrier]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: One active M1 refresh token · relational SQL test DB] Fixture values: One active M1 refresh token; relational SQL test DB; case input: requests=20; transport=all-cookie; schedule=simultaneous-barrier; request/action: ; cookie/body/header source exactly as TestData; use matching refresh-token fixture |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 401. Đối chiếu JWT claims, cookie/header transport, refresh-token rotation/revocation và khả năng đăng nhập bằng mật khẩu theo tình huống; không chấp nhận token/session cũ ngoài kỳ vọng. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: At most one request rotates the source token; no more than one active successor; conflicts return controlled 401/409, not duplicate active branches [Đối chiếu cho biến thể: Single-use refresh under parallel requests: One active M1 refresh token · relational SQL test DB — requests=20; transport=all-cookie; schedule=simultaneous-barrier] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: AuthService.RefreshTokenAsync; SQL transaction/concurrency behavior. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 110. ID-TOKEN-0110 — Xoay vòng Refresh Token dưới truy cập song song [One active M1 refresh token · relational SQL test DB] — requests=20; transport=all-cookie; schedule=staggered-5ms [ID-TOKEN-0110]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 110 |
| 2 | **ID/Mã kiểm thử** | ID-TOKEN-0110 |
| 3 | **Tên kiểm thử** | Xoay vòng Refresh Token dưới truy cập song song [One active M1 refresh token · relational SQL test DB] — requests=20; transport=all-cookie; schedule=staggered-5ms [ID-TOKEN-0110] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Refresh concurrency' khi 'Single-use refresh under parallel requests' bằng dữ liệu 'requests=20; transport=all-cookie; schedule=staggered-5ms'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: One active M1 refresh token; relational SQL test DB |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: ; cookie/body/header source exactly as TestData; use matching refresh-token fixture. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Single-use refresh under parallel requests: One active M1 refresh token · relational SQL test DB — requests=20; transport=all-cookie; schedule=staggered-5ms]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: One active M1 refresh token · relational SQL test DB] Fixture values: One active M1 refresh token; relational SQL test DB; case input: requests=20; transport=all-cookie; schedule=staggered-5ms; request/action: ; cookie/body/header source exactly as TestData; use matching refresh-token fixture |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 401. Đối chiếu JWT claims, cookie/header transport, refresh-token rotation/revocation và khả năng đăng nhập bằng mật khẩu theo tình huống; không chấp nhận token/session cũ ngoài kỳ vọng. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: At most one request rotates the source token; no more than one active successor; conflicts return controlled 401/409, not duplicate active branches [Đối chiếu cho biến thể: Single-use refresh under parallel requests: One active M1 refresh token · relational SQL test DB — requests=20; transport=all-cookie; schedule=staggered-5ms] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: AuthService.RefreshTokenAsync; SQL transaction/concurrency behavior. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 111. ID-TOKEN-0111 — Xoay vòng Refresh Token dưới truy cập song song [One active M1 refresh token · relational SQL test DB] — requests=20; transport=all-body; schedule=simultaneous-barrier [ID-TOKEN-0111]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 111 |
| 2 | **ID/Mã kiểm thử** | ID-TOKEN-0111 |
| 3 | **Tên kiểm thử** | Xoay vòng Refresh Token dưới truy cập song song [One active M1 refresh token · relational SQL test DB] — requests=20; transport=all-body; schedule=simultaneous-barrier [ID-TOKEN-0111] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Refresh concurrency' khi 'Single-use refresh under parallel requests' bằng dữ liệu 'requests=20; transport=all-body; schedule=simultaneous-barrier'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: One active M1 refresh token; relational SQL test DB |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: ; cookie/body/header source exactly as TestData; use matching refresh-token fixture. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Single-use refresh under parallel requests: One active M1 refresh token · relational SQL test DB — requests=20; transport=all-body; schedule=simultaneous-barrier]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: One active M1 refresh token · relational SQL test DB] Fixture values: One active M1 refresh token; relational SQL test DB; case input: requests=20; transport=all-body; schedule=simultaneous-barrier; request/action: ; cookie/body/header source exactly as TestData; use matching refresh-token fixture |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 401. Đối chiếu JWT claims, cookie/header transport, refresh-token rotation/revocation và khả năng đăng nhập bằng mật khẩu theo tình huống; không chấp nhận token/session cũ ngoài kỳ vọng. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: At most one request rotates the source token; no more than one active successor; conflicts return controlled 401/409, not duplicate active branches [Đối chiếu cho biến thể: Single-use refresh under parallel requests: One active M1 refresh token · relational SQL test DB — requests=20; transport=all-body; schedule=simultaneous-barrier] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: AuthService.RefreshTokenAsync; SQL transaction/concurrency behavior. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 112. ID-TOKEN-0112 — Xoay vòng Refresh Token dưới truy cập song song [One active M1 refresh token · relational SQL test DB] — requests=20; transport=all-body; schedule=staggered-5ms [ID-TOKEN-0112]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 112 |
| 2 | **ID/Mã kiểm thử** | ID-TOKEN-0112 |
| 3 | **Tên kiểm thử** | Xoay vòng Refresh Token dưới truy cập song song [One active M1 refresh token · relational SQL test DB] — requests=20; transport=all-body; schedule=staggered-5ms [ID-TOKEN-0112] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Refresh concurrency' khi 'Single-use refresh under parallel requests' bằng dữ liệu 'requests=20; transport=all-body; schedule=staggered-5ms'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: One active M1 refresh token; relational SQL test DB |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: ; cookie/body/header source exactly as TestData; use matching refresh-token fixture. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Single-use refresh under parallel requests: One active M1 refresh token · relational SQL test DB — requests=20; transport=all-body; schedule=staggered-5ms]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: One active M1 refresh token · relational SQL test DB] Fixture values: One active M1 refresh token; relational SQL test DB; case input: requests=20; transport=all-body; schedule=staggered-5ms; request/action: ; cookie/body/header source exactly as TestData; use matching refresh-token fixture |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 401. Đối chiếu JWT claims, cookie/header transport, refresh-token rotation/revocation và khả năng đăng nhập bằng mật khẩu theo tình huống; không chấp nhận token/session cũ ngoài kỳ vọng. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: At most one request rotates the source token; no more than one active successor; conflicts return controlled 401/409, not duplicate active branches [Đối chiếu cho biến thể: Single-use refresh under parallel requests: One active M1 refresh token · relational SQL test DB — requests=20; transport=all-body; schedule=staggered-5ms] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: AuthService.RefreshTokenAsync; SQL transaction/concurrency behavior. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 113. ID-TOKEN-0113 — Xoay vòng Refresh Token dưới truy cập song song [One active M1 refresh token · relational SQL test DB] — requests=20; transport=mixed-cookie-body; schedule=simultaneous-barrier [ID-TOKEN-0113]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 113 |
| 2 | **ID/Mã kiểm thử** | ID-TOKEN-0113 |
| 3 | **Tên kiểm thử** | Xoay vòng Refresh Token dưới truy cập song song [One active M1 refresh token · relational SQL test DB] — requests=20; transport=mixed-cookie-body; schedule=simultaneous-barrier [ID-TOKEN-0113] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Refresh concurrency' khi 'Single-use refresh under parallel requests' bằng dữ liệu 'requests=20; transport=mixed-cookie-body; schedule=simultaneous-barrier'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: One active M1 refresh token; relational SQL test DB |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: ; cookie/body/header source exactly as TestData; use matching refresh-token fixture. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Single-use refresh under parallel requests: One active M1 refresh token · relational SQL test DB — requests=20; transport=mixed-cookie-body; schedule=simultaneous-barrier]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: One active M1 refresh token · relational SQL test DB] Fixture values: One active M1 refresh token; relational SQL test DB; case input: requests=20; transport=mixed-cookie-body; schedule=simultaneous-barrier; request/action: ; cookie/body/header source exactly as TestData; use matching refresh-token fixture |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 401. Đối chiếu JWT claims, cookie/header transport, refresh-token rotation/revocation và khả năng đăng nhập bằng mật khẩu theo tình huống; không chấp nhận token/session cũ ngoài kỳ vọng. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: At most one request rotates the source token; no more than one active successor; conflicts return controlled 401/409, not duplicate active branches [Đối chiếu cho biến thể: Single-use refresh under parallel requests: One active M1 refresh token · relational SQL test DB — requests=20; transport=mixed-cookie-body; schedule=simultaneous-barrier] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: AuthService.RefreshTokenAsync; SQL transaction/concurrency behavior. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 114. ID-TOKEN-0114 — Xoay vòng Refresh Token dưới truy cập song song [One active M1 refresh token · relational SQL test DB] — requests=20; transport=mixed-cookie-body; schedule=staggered-5ms [ID-TOKEN-0114]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 114 |
| 2 | **ID/Mã kiểm thử** | ID-TOKEN-0114 |
| 3 | **Tên kiểm thử** | Xoay vòng Refresh Token dưới truy cập song song [One active M1 refresh token · relational SQL test DB] — requests=20; transport=mixed-cookie-body; schedule=staggered-5ms [ID-TOKEN-0114] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Refresh concurrency' khi 'Single-use refresh under parallel requests' bằng dữ liệu 'requests=20; transport=mixed-cookie-body; schedule=staggered-5ms'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: One active M1 refresh token; relational SQL test DB |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: ; cookie/body/header source exactly as TestData; use matching refresh-token fixture. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Single-use refresh under parallel requests: One active M1 refresh token · relational SQL test DB — requests=20; transport=mixed-cookie-body; schedule=staggered-5ms]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: One active M1 refresh token · relational SQL test DB] Fixture values: One active M1 refresh token; relational SQL test DB; case input: requests=20; transport=mixed-cookie-body; schedule=staggered-5ms; request/action: ; cookie/body/header source exactly as TestData; use matching refresh-token fixture |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 401. Đối chiếu JWT claims, cookie/header transport, refresh-token rotation/revocation và khả năng đăng nhập bằng mật khẩu theo tình huống; không chấp nhận token/session cũ ngoài kỳ vọng. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: At most one request rotates the source token; no more than one active successor; conflicts return controlled 401/409, not duplicate active branches [Đối chiếu cho biến thể: Single-use refresh under parallel requests: One active M1 refresh token · relational SQL test DB — requests=20; transport=mixed-cookie-body; schedule=staggered-5ms] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: AuthService.RefreshTokenAsync; SQL transaction/concurrency behavior. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 115. ID-TOKEN-0115 — Xoay vòng Refresh Token dưới truy cập song song [One active M1 refresh token · relational SQL test DB] — requests=50; transport=all-cookie; schedule=simultaneous-barrier [ID-TOKEN-0115]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 115 |
| 2 | **ID/Mã kiểm thử** | ID-TOKEN-0115 |
| 3 | **Tên kiểm thử** | Xoay vòng Refresh Token dưới truy cập song song [One active M1 refresh token · relational SQL test DB] — requests=50; transport=all-cookie; schedule=simultaneous-barrier [ID-TOKEN-0115] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Refresh concurrency' khi 'Single-use refresh under parallel requests' bằng dữ liệu 'requests=50; transport=all-cookie; schedule=simultaneous-barrier'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: One active M1 refresh token; relational SQL test DB |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: ; cookie/body/header source exactly as TestData; use matching refresh-token fixture. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Single-use refresh under parallel requests: One active M1 refresh token · relational SQL test DB — requests=50; transport=all-cookie; schedule=simultaneous-barrier]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: One active M1 refresh token · relational SQL test DB] Fixture values: One active M1 refresh token; relational SQL test DB; case input: requests=50; transport=all-cookie; schedule=simultaneous-barrier; request/action: ; cookie/body/header source exactly as TestData; use matching refresh-token fixture |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 401. Đối chiếu JWT claims, cookie/header transport, refresh-token rotation/revocation và khả năng đăng nhập bằng mật khẩu theo tình huống; không chấp nhận token/session cũ ngoài kỳ vọng. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: At most one request rotates the source token; no more than one active successor; conflicts return controlled 401/409, not duplicate active branches [Đối chiếu cho biến thể: Single-use refresh under parallel requests: One active M1 refresh token · relational SQL test DB — requests=50; transport=all-cookie; schedule=simultaneous-barrier] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: AuthService.RefreshTokenAsync; SQL transaction/concurrency behavior. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 116. ID-TOKEN-0116 — Xoay vòng Refresh Token dưới truy cập song song [One active M1 refresh token · relational SQL test DB] — requests=50; transport=all-cookie; schedule=staggered-5ms [ID-TOKEN-0116]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 116 |
| 2 | **ID/Mã kiểm thử** | ID-TOKEN-0116 |
| 3 | **Tên kiểm thử** | Xoay vòng Refresh Token dưới truy cập song song [One active M1 refresh token · relational SQL test DB] — requests=50; transport=all-cookie; schedule=staggered-5ms [ID-TOKEN-0116] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Refresh concurrency' khi 'Single-use refresh under parallel requests' bằng dữ liệu 'requests=50; transport=all-cookie; schedule=staggered-5ms'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: One active M1 refresh token; relational SQL test DB |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: ; cookie/body/header source exactly as TestData; use matching refresh-token fixture. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Single-use refresh under parallel requests: One active M1 refresh token · relational SQL test DB — requests=50; transport=all-cookie; schedule=staggered-5ms]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: One active M1 refresh token · relational SQL test DB] Fixture values: One active M1 refresh token; relational SQL test DB; case input: requests=50; transport=all-cookie; schedule=staggered-5ms; request/action: ; cookie/body/header source exactly as TestData; use matching refresh-token fixture |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 401. Đối chiếu JWT claims, cookie/header transport, refresh-token rotation/revocation và khả năng đăng nhập bằng mật khẩu theo tình huống; không chấp nhận token/session cũ ngoài kỳ vọng. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: At most one request rotates the source token; no more than one active successor; conflicts return controlled 401/409, not duplicate active branches [Đối chiếu cho biến thể: Single-use refresh under parallel requests: One active M1 refresh token · relational SQL test DB — requests=50; transport=all-cookie; schedule=staggered-5ms] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: AuthService.RefreshTokenAsync; SQL transaction/concurrency behavior. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 117. ID-TOKEN-0117 — Xoay vòng Refresh Token dưới truy cập song song [One active M1 refresh token · relational SQL test DB] — requests=50; transport=all-body; schedule=simultaneous-barrier [ID-TOKEN-0117]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 117 |
| 2 | **ID/Mã kiểm thử** | ID-TOKEN-0117 |
| 3 | **Tên kiểm thử** | Xoay vòng Refresh Token dưới truy cập song song [One active M1 refresh token · relational SQL test DB] — requests=50; transport=all-body; schedule=simultaneous-barrier [ID-TOKEN-0117] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Refresh concurrency' khi 'Single-use refresh under parallel requests' bằng dữ liệu 'requests=50; transport=all-body; schedule=simultaneous-barrier'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: One active M1 refresh token; relational SQL test DB |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: ; cookie/body/header source exactly as TestData; use matching refresh-token fixture. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Single-use refresh under parallel requests: One active M1 refresh token · relational SQL test DB — requests=50; transport=all-body; schedule=simultaneous-barrier]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: One active M1 refresh token · relational SQL test DB] Fixture values: One active M1 refresh token; relational SQL test DB; case input: requests=50; transport=all-body; schedule=simultaneous-barrier; request/action: ; cookie/body/header source exactly as TestData; use matching refresh-token fixture |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 401. Đối chiếu JWT claims, cookie/header transport, refresh-token rotation/revocation và khả năng đăng nhập bằng mật khẩu theo tình huống; không chấp nhận token/session cũ ngoài kỳ vọng. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: At most one request rotates the source token; no more than one active successor; conflicts return controlled 401/409, not duplicate active branches [Đối chiếu cho biến thể: Single-use refresh under parallel requests: One active M1 refresh token · relational SQL test DB — requests=50; transport=all-body; schedule=simultaneous-barrier] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: AuthService.RefreshTokenAsync; SQL transaction/concurrency behavior. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 118. ID-TOKEN-0118 — Xoay vòng Refresh Token dưới truy cập song song [One active M1 refresh token · relational SQL test DB] — requests=50; transport=all-body; schedule=staggered-5ms [ID-TOKEN-0118]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 118 |
| 2 | **ID/Mã kiểm thử** | ID-TOKEN-0118 |
| 3 | **Tên kiểm thử** | Xoay vòng Refresh Token dưới truy cập song song [One active M1 refresh token · relational SQL test DB] — requests=50; transport=all-body; schedule=staggered-5ms [ID-TOKEN-0118] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Refresh concurrency' khi 'Single-use refresh under parallel requests' bằng dữ liệu 'requests=50; transport=all-body; schedule=staggered-5ms'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: One active M1 refresh token; relational SQL test DB |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: ; cookie/body/header source exactly as TestData; use matching refresh-token fixture. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Single-use refresh under parallel requests: One active M1 refresh token · relational SQL test DB — requests=50; transport=all-body; schedule=staggered-5ms]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: One active M1 refresh token · relational SQL test DB] Fixture values: One active M1 refresh token; relational SQL test DB; case input: requests=50; transport=all-body; schedule=staggered-5ms; request/action: ; cookie/body/header source exactly as TestData; use matching refresh-token fixture |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 401. Đối chiếu JWT claims, cookie/header transport, refresh-token rotation/revocation và khả năng đăng nhập bằng mật khẩu theo tình huống; không chấp nhận token/session cũ ngoài kỳ vọng. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: At most one request rotates the source token; no more than one active successor; conflicts return controlled 401/409, not duplicate active branches [Đối chiếu cho biến thể: Single-use refresh under parallel requests: One active M1 refresh token · relational SQL test DB — requests=50; transport=all-body; schedule=staggered-5ms] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: AuthService.RefreshTokenAsync; SQL transaction/concurrency behavior. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 119. ID-TOKEN-0119 — Xoay vòng Refresh Token dưới truy cập song song [One active M1 refresh token · relational SQL test DB] — requests=50; transport=mixed-cookie-body; schedule=simultaneous-barrier [ID-TOKEN-0119]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 119 |
| 2 | **ID/Mã kiểm thử** | ID-TOKEN-0119 |
| 3 | **Tên kiểm thử** | Xoay vòng Refresh Token dưới truy cập song song [One active M1 refresh token · relational SQL test DB] — requests=50; transport=mixed-cookie-body; schedule=simultaneous-barrier [ID-TOKEN-0119] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Refresh concurrency' khi 'Single-use refresh under parallel requests' bằng dữ liệu 'requests=50; transport=mixed-cookie-body; schedule=simultaneous-barrier'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: One active M1 refresh token; relational SQL test DB |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: ; cookie/body/header source exactly as TestData; use matching refresh-token fixture. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Single-use refresh under parallel requests: One active M1 refresh token · relational SQL test DB — requests=50; transport=mixed-cookie-body; schedule=simultaneous-barrier]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: One active M1 refresh token · relational SQL test DB] Fixture values: One active M1 refresh token; relational SQL test DB; case input: requests=50; transport=mixed-cookie-body; schedule=simultaneous-barrier; request/action: ; cookie/body/header source exactly as TestData; use matching refresh-token fixture |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 401. Đối chiếu JWT claims, cookie/header transport, refresh-token rotation/revocation và khả năng đăng nhập bằng mật khẩu theo tình huống; không chấp nhận token/session cũ ngoài kỳ vọng. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: At most one request rotates the source token; no more than one active successor; conflicts return controlled 401/409, not duplicate active branches [Đối chiếu cho biến thể: Single-use refresh under parallel requests: One active M1 refresh token · relational SQL test DB — requests=50; transport=mixed-cookie-body; schedule=simultaneous-barrier] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: AuthService.RefreshTokenAsync; SQL transaction/concurrency behavior. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 120. ID-TOKEN-0120 — Xoay vòng Refresh Token dưới truy cập song song [One active M1 refresh token · relational SQL test DB] — requests=50; transport=mixed-cookie-body; schedule=staggered-5ms [ID-TOKEN-0120]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 120 |
| 2 | **ID/Mã kiểm thử** | ID-TOKEN-0120 |
| 3 | **Tên kiểm thử** | Xoay vòng Refresh Token dưới truy cập song song [One active M1 refresh token · relational SQL test DB] — requests=50; transport=mixed-cookie-body; schedule=staggered-5ms [ID-TOKEN-0120] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Refresh concurrency' khi 'Single-use refresh under parallel requests' bằng dữ liệu 'requests=50; transport=mixed-cookie-body; schedule=staggered-5ms'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: One active M1 refresh token; relational SQL test DB |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: ; cookie/body/header source exactly as TestData; use matching refresh-token fixture. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Single-use refresh under parallel requests: One active M1 refresh token · relational SQL test DB — requests=50; transport=mixed-cookie-body; schedule=staggered-5ms]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: One active M1 refresh token · relational SQL test DB] Fixture values: One active M1 refresh token; relational SQL test DB; case input: requests=50; transport=mixed-cookie-body; schedule=staggered-5ms; request/action: ; cookie/body/header source exactly as TestData; use matching refresh-token fixture |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 401. Đối chiếu JWT claims, cookie/header transport, refresh-token rotation/revocation và khả năng đăng nhập bằng mật khẩu theo tình huống; không chấp nhận token/session cũ ngoài kỳ vọng. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: At most one request rotates the source token; no more than one active successor; conflicts return controlled 401/409, not duplicate active branches [Đối chiếu cho biến thể: Single-use refresh under parallel requests: One active M1 refresh token · relational SQL test DB — requests=50; transport=mixed-cookie-body; schedule=staggered-5ms] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: AuthService.RefreshTokenAsync; SQL transaction/concurrency behavior. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 121. ID-TOKEN-0121 — Hợp đồng thuộc tính Cookie Refresh Token [Endpoint=register · request scheme=HTTPS] — assertAttribute=HttpOnly [ID-TOKEN-0121]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 121 |
| 2 | **ID/Mã kiểm thử** | ID-TOKEN-0121 |
| 3 | **Tên kiểm thử** | Hợp đồng thuộc tính Cookie Refresh Token [Endpoint=register · request scheme=HTTPS] — assertAttribute=HttpOnly [ID-TOKEN-0121] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Refresh cookie contract' khi 'Cookie attributes by endpoint and scheme' bằng dữ liệu 'assertAttribute=HttpOnly'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Endpoint=register; request scheme=HTTPS |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: ; cookie/body/header source exactly as TestData; use matching refresh-token fixture. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Cookie attributes by endpoint and scheme: Endpoint=register · request scheme=HTTPS — assertAttribute=HttpOnly]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: Endpoint=register · request scheme=HTTPS] Fixture values: Endpoint=register; request scheme=HTTPS; case input: assertAttribute=HttpOnly; request/action: ; cookie/body/header source exactly as TestData; use matching refresh-token fixture |
| 8 | **Kết quả mong đợi** | Xác nhận phản hồi HTTP và trạng thái giao dịch khớp chính xác hợp đồng nguồn. Đối chiếu JWT claims, cookie/header transport, refresh-token rotation/revocation và khả năng đăng nhập bằng mật khẩu theo tình huống; không chấp nhận token/session cũ ngoài kỳ vọng. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: Attribute HttpOnly is correct; refresh cookie never readable by JavaScript; cookie deletion uses same name/path [Đối chiếu cho biến thể: Cookie attributes by endpoint and scheme: Endpoint=register · request scheme=HTTPS — assertAttribute=HttpOnly] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: AuthController.SetRefreshTokenCookie; AuthController cookie deletion. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 122. ID-TOKEN-0122 — Hợp đồng thuộc tính Cookie Refresh Token [Endpoint=login · request scheme=HTTPS] — assertAttribute=HttpOnly [ID-TOKEN-0122]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 122 |
| 2 | **ID/Mã kiểm thử** | ID-TOKEN-0122 |
| 3 | **Tên kiểm thử** | Hợp đồng thuộc tính Cookie Refresh Token [Endpoint=login · request scheme=HTTPS] — assertAttribute=HttpOnly [ID-TOKEN-0122] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Refresh cookie contract' khi 'Cookie attributes by endpoint and scheme' bằng dữ liệu 'assertAttribute=HttpOnly'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Endpoint=login; request scheme=HTTPS |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: ; cookie/body/header source exactly as TestData; use matching refresh-token fixture. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Cookie attributes by endpoint and scheme: Endpoint=login · request scheme=HTTPS — assertAttribute=HttpOnly]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: Endpoint=login · request scheme=HTTPS] Fixture values: Endpoint=login; request scheme=HTTPS; case input: assertAttribute=HttpOnly; request/action: ; cookie/body/header source exactly as TestData; use matching refresh-token fixture |
| 8 | **Kết quả mong đợi** | Xác nhận phản hồi HTTP và trạng thái giao dịch khớp chính xác hợp đồng nguồn. Đối chiếu JWT claims, cookie/header transport, refresh-token rotation/revocation và khả năng đăng nhập bằng mật khẩu theo tình huống; không chấp nhận token/session cũ ngoài kỳ vọng. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: Attribute HttpOnly is correct; refresh cookie never readable by JavaScript; cookie deletion uses same name/path [Đối chiếu cho biến thể: Cookie attributes by endpoint and scheme: Endpoint=login · request scheme=HTTPS — assertAttribute=HttpOnly] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: AuthController.SetRefreshTokenCookie; AuthController cookie deletion. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 123. ID-TOKEN-0123 — Hợp đồng thuộc tính Cookie Refresh Token [Endpoint=refresh · request scheme=HTTPS] — assertAttribute=HttpOnly [ID-TOKEN-0123]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 123 |
| 2 | **ID/Mã kiểm thử** | ID-TOKEN-0123 |
| 3 | **Tên kiểm thử** | Hợp đồng thuộc tính Cookie Refresh Token [Endpoint=refresh · request scheme=HTTPS] — assertAttribute=HttpOnly [ID-TOKEN-0123] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Refresh cookie contract' khi 'Cookie attributes by endpoint and scheme' bằng dữ liệu 'assertAttribute=HttpOnly'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Endpoint=refresh; request scheme=HTTPS |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: ; cookie/body/header source exactly as TestData; use matching refresh-token fixture. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Cookie attributes by endpoint and scheme: Endpoint=refresh · request scheme=HTTPS — assertAttribute=HttpOnly]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: Endpoint=refresh · request scheme=HTTPS] Fixture values: Endpoint=refresh; request scheme=HTTPS; case input: assertAttribute=HttpOnly; request/action: ; cookie/body/header source exactly as TestData; use matching refresh-token fixture |
| 8 | **Kết quả mong đợi** | Xác nhận phản hồi HTTP và trạng thái giao dịch khớp chính xác hợp đồng nguồn. Đối chiếu JWT claims, cookie/header transport, refresh-token rotation/revocation và khả năng đăng nhập bằng mật khẩu theo tình huống; không chấp nhận token/session cũ ngoài kỳ vọng. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: Attribute HttpOnly is correct; refresh cookie never readable by JavaScript; cookie deletion uses same name/path [Đối chiếu cho biến thể: Cookie attributes by endpoint and scheme: Endpoint=refresh · request scheme=HTTPS — assertAttribute=HttpOnly] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: AuthController.SetRefreshTokenCookie; AuthController cookie deletion. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 124. ID-TOKEN-0124 — Hợp đồng thuộc tính Cookie Refresh Token [Endpoint=register · request scheme=HTTPS] — assertAttribute=SameSite=Lax [ID-TOKEN-0124]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 124 |
| 2 | **ID/Mã kiểm thử** | ID-TOKEN-0124 |
| 3 | **Tên kiểm thử** | Hợp đồng thuộc tính Cookie Refresh Token [Endpoint=register · request scheme=HTTPS] — assertAttribute=SameSite=Lax [ID-TOKEN-0124] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Refresh cookie contract' khi 'Cookie attributes by endpoint and scheme' bằng dữ liệu 'assertAttribute=SameSite=Lax'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Endpoint=register; request scheme=HTTPS |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: ; cookie/body/header source exactly as TestData; use matching refresh-token fixture. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Cookie attributes by endpoint and scheme: Endpoint=register · request scheme=HTTPS — assertAttribute=SameSite=Lax]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: Endpoint=register · request scheme=HTTPS] Fixture values: Endpoint=register; request scheme=HTTPS; case input: assertAttribute=SameSite=Lax; request/action: ; cookie/body/header source exactly as TestData; use matching refresh-token fixture |
| 8 | **Kết quả mong đợi** | Xác nhận phản hồi HTTP và trạng thái giao dịch khớp chính xác hợp đồng nguồn. Đối chiếu JWT claims, cookie/header transport, refresh-token rotation/revocation và khả năng đăng nhập bằng mật khẩu theo tình huống; không chấp nhận token/session cũ ngoài kỳ vọng. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: Attribute SameSite=Lax is correct; refresh cookie never readable by JavaScript; cookie deletion uses same name/path [Đối chiếu cho biến thể: Cookie attributes by endpoint and scheme: Endpoint=register · request scheme=HTTPS — assertAttribute=SameSite=Lax] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: AuthController.SetRefreshTokenCookie; AuthController cookie deletion. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 125. ID-TOKEN-0125 — Hợp đồng thuộc tính Cookie Refresh Token [Endpoint=login · request scheme=HTTPS] — assertAttribute=SameSite=Lax [ID-TOKEN-0125]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 125 |
| 2 | **ID/Mã kiểm thử** | ID-TOKEN-0125 |
| 3 | **Tên kiểm thử** | Hợp đồng thuộc tính Cookie Refresh Token [Endpoint=login · request scheme=HTTPS] — assertAttribute=SameSite=Lax [ID-TOKEN-0125] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Refresh cookie contract' khi 'Cookie attributes by endpoint and scheme' bằng dữ liệu 'assertAttribute=SameSite=Lax'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Endpoint=login; request scheme=HTTPS |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: ; cookie/body/header source exactly as TestData; use matching refresh-token fixture. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Cookie attributes by endpoint and scheme: Endpoint=login · request scheme=HTTPS — assertAttribute=SameSite=Lax]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: Endpoint=login · request scheme=HTTPS] Fixture values: Endpoint=login; request scheme=HTTPS; case input: assertAttribute=SameSite=Lax; request/action: ; cookie/body/header source exactly as TestData; use matching refresh-token fixture |
| 8 | **Kết quả mong đợi** | Xác nhận phản hồi HTTP và trạng thái giao dịch khớp chính xác hợp đồng nguồn. Đối chiếu JWT claims, cookie/header transport, refresh-token rotation/revocation và khả năng đăng nhập bằng mật khẩu theo tình huống; không chấp nhận token/session cũ ngoài kỳ vọng. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: Attribute SameSite=Lax is correct; refresh cookie never readable by JavaScript; cookie deletion uses same name/path [Đối chiếu cho biến thể: Cookie attributes by endpoint and scheme: Endpoint=login · request scheme=HTTPS — assertAttribute=SameSite=Lax] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: AuthController.SetRefreshTokenCookie; AuthController cookie deletion. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 126. ID-TOKEN-0126 — Hợp đồng thuộc tính Cookie Refresh Token [Endpoint=refresh · request scheme=HTTPS] — assertAttribute=SameSite=Lax [ID-TOKEN-0126]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 126 |
| 2 | **ID/Mã kiểm thử** | ID-TOKEN-0126 |
| 3 | **Tên kiểm thử** | Hợp đồng thuộc tính Cookie Refresh Token [Endpoint=refresh · request scheme=HTTPS] — assertAttribute=SameSite=Lax [ID-TOKEN-0126] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Refresh cookie contract' khi 'Cookie attributes by endpoint and scheme' bằng dữ liệu 'assertAttribute=SameSite=Lax'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Endpoint=refresh; request scheme=HTTPS |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: ; cookie/body/header source exactly as TestData; use matching refresh-token fixture. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Cookie attributes by endpoint and scheme: Endpoint=refresh · request scheme=HTTPS — assertAttribute=SameSite=Lax]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: Endpoint=refresh · request scheme=HTTPS] Fixture values: Endpoint=refresh; request scheme=HTTPS; case input: assertAttribute=SameSite=Lax; request/action: ; cookie/body/header source exactly as TestData; use matching refresh-token fixture |
| 8 | **Kết quả mong đợi** | Xác nhận phản hồi HTTP và trạng thái giao dịch khớp chính xác hợp đồng nguồn. Đối chiếu JWT claims, cookie/header transport, refresh-token rotation/revocation và khả năng đăng nhập bằng mật khẩu theo tình huống; không chấp nhận token/session cũ ngoài kỳ vọng. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: Attribute SameSite=Lax is correct; refresh cookie never readable by JavaScript; cookie deletion uses same name/path [Đối chiếu cho biến thể: Cookie attributes by endpoint and scheme: Endpoint=refresh · request scheme=HTTPS — assertAttribute=SameSite=Lax] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: AuthController.SetRefreshTokenCookie; AuthController cookie deletion. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 127. ID-TOKEN-0127 — Hợp đồng thuộc tính Cookie Refresh Token [Endpoint=register · request scheme=HTTPS] — assertAttribute=Path=/api/auth [ID-TOKEN-0127]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 127 |
| 2 | **ID/Mã kiểm thử** | ID-TOKEN-0127 |
| 3 | **Tên kiểm thử** | Hợp đồng thuộc tính Cookie Refresh Token [Endpoint=register · request scheme=HTTPS] — assertAttribute=Path=/api/auth [ID-TOKEN-0127] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Refresh cookie contract' khi 'Cookie attributes by endpoint and scheme' bằng dữ liệu 'assertAttribute=Path=/api/auth'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Endpoint=register; request scheme=HTTPS |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: ; cookie/body/header source exactly as TestData; use matching refresh-token fixture. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Cookie attributes by endpoint and scheme: Endpoint=register · request scheme=HTTPS — assertAttribute=Path=/api/auth]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: Endpoint=register · request scheme=HTTPS] Fixture values: Endpoint=register; request scheme=HTTPS; case input: assertAttribute=Path=/api/auth; request/action: ; cookie/body/header source exactly as TestData; use matching refresh-token fixture |
| 8 | **Kết quả mong đợi** | Xác nhận phản hồi HTTP và trạng thái giao dịch khớp chính xác hợp đồng nguồn. Đối chiếu JWT claims, cookie/header transport, refresh-token rotation/revocation và khả năng đăng nhập bằng mật khẩu theo tình huống; không chấp nhận token/session cũ ngoài kỳ vọng. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: Attribute Path=/api/auth is correct; refresh cookie never readable by JavaScript; cookie deletion uses same name/path [Đối chiếu cho biến thể: Cookie attributes by endpoint and scheme: Endpoint=register · request scheme=HTTPS — assertAttribute=Path=/api/auth] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: AuthController.SetRefreshTokenCookie; AuthController cookie deletion. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 128. ID-TOKEN-0128 — Hợp đồng thuộc tính Cookie Refresh Token [Endpoint=login · request scheme=HTTPS] — assertAttribute=Path=/api/auth [ID-TOKEN-0128]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 128 |
| 2 | **ID/Mã kiểm thử** | ID-TOKEN-0128 |
| 3 | **Tên kiểm thử** | Hợp đồng thuộc tính Cookie Refresh Token [Endpoint=login · request scheme=HTTPS] — assertAttribute=Path=/api/auth [ID-TOKEN-0128] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Refresh cookie contract' khi 'Cookie attributes by endpoint and scheme' bằng dữ liệu 'assertAttribute=Path=/api/auth'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Endpoint=login; request scheme=HTTPS |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: ; cookie/body/header source exactly as TestData; use matching refresh-token fixture. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Cookie attributes by endpoint and scheme: Endpoint=login · request scheme=HTTPS — assertAttribute=Path=/api/auth]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: Endpoint=login · request scheme=HTTPS] Fixture values: Endpoint=login; request scheme=HTTPS; case input: assertAttribute=Path=/api/auth; request/action: ; cookie/body/header source exactly as TestData; use matching refresh-token fixture |
| 8 | **Kết quả mong đợi** | Xác nhận phản hồi HTTP và trạng thái giao dịch khớp chính xác hợp đồng nguồn. Đối chiếu JWT claims, cookie/header transport, refresh-token rotation/revocation và khả năng đăng nhập bằng mật khẩu theo tình huống; không chấp nhận token/session cũ ngoài kỳ vọng. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: Attribute Path=/api/auth is correct; refresh cookie never readable by JavaScript; cookie deletion uses same name/path [Đối chiếu cho biến thể: Cookie attributes by endpoint and scheme: Endpoint=login · request scheme=HTTPS — assertAttribute=Path=/api/auth] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: AuthController.SetRefreshTokenCookie; AuthController cookie deletion. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 129. ID-TOKEN-0129 — Hợp đồng thuộc tính Cookie Refresh Token [Endpoint=refresh · request scheme=HTTPS] — assertAttribute=Path=/api/auth [ID-TOKEN-0129]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 129 |
| 2 | **ID/Mã kiểm thử** | ID-TOKEN-0129 |
| 3 | **Tên kiểm thử** | Hợp đồng thuộc tính Cookie Refresh Token [Endpoint=refresh · request scheme=HTTPS] — assertAttribute=Path=/api/auth [ID-TOKEN-0129] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Refresh cookie contract' khi 'Cookie attributes by endpoint and scheme' bằng dữ liệu 'assertAttribute=Path=/api/auth'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Endpoint=refresh; request scheme=HTTPS |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: ; cookie/body/header source exactly as TestData; use matching refresh-token fixture. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Cookie attributes by endpoint and scheme: Endpoint=refresh · request scheme=HTTPS — assertAttribute=Path=/api/auth]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: Endpoint=refresh · request scheme=HTTPS] Fixture values: Endpoint=refresh; request scheme=HTTPS; case input: assertAttribute=Path=/api/auth; request/action: ; cookie/body/header source exactly as TestData; use matching refresh-token fixture |
| 8 | **Kết quả mong đợi** | Xác nhận phản hồi HTTP và trạng thái giao dịch khớp chính xác hợp đồng nguồn. Đối chiếu JWT claims, cookie/header transport, refresh-token rotation/revocation và khả năng đăng nhập bằng mật khẩu theo tình huống; không chấp nhận token/session cũ ngoài kỳ vọng. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: Attribute Path=/api/auth is correct; refresh cookie never readable by JavaScript; cookie deletion uses same name/path [Đối chiếu cho biến thể: Cookie attributes by endpoint and scheme: Endpoint=refresh · request scheme=HTTPS — assertAttribute=Path=/api/auth] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: AuthController.SetRefreshTokenCookie; AuthController cookie deletion. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 130. ID-TOKEN-0130 — Hợp đồng thuộc tính Cookie Refresh Token [Endpoint=register · request scheme=HTTPS] — assertAttribute=Expires≈7-days [ID-TOKEN-0130]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 130 |
| 2 | **ID/Mã kiểm thử** | ID-TOKEN-0130 |
| 3 | **Tên kiểm thử** | Hợp đồng thuộc tính Cookie Refresh Token [Endpoint=register · request scheme=HTTPS] — assertAttribute=Expires≈7-days [ID-TOKEN-0130] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Refresh cookie contract' khi 'Cookie attributes by endpoint and scheme' bằng dữ liệu 'assertAttribute=Expires≈7-days'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Endpoint=register; request scheme=HTTPS |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: ; cookie/body/header source exactly as TestData; use matching refresh-token fixture. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Cookie attributes by endpoint and scheme: Endpoint=register · request scheme=HTTPS — assertAttribute=Expires≈7-days]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: Endpoint=register · request scheme=HTTPS] Fixture values: Endpoint=register; request scheme=HTTPS; case input: assertAttribute=Expires≈7-days; request/action: ; cookie/body/header source exactly as TestData; use matching refresh-token fixture |
| 8 | **Kết quả mong đợi** | Xác nhận phản hồi HTTP và trạng thái giao dịch khớp chính xác hợp đồng nguồn. Đối chiếu JWT claims, cookie/header transport, refresh-token rotation/revocation và khả năng đăng nhập bằng mật khẩu theo tình huống; không chấp nhận token/session cũ ngoài kỳ vọng. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: Attribute Expires≈7-days is correct; refresh cookie never readable by JavaScript; cookie deletion uses same name/path [Đối chiếu cho biến thể: Cookie attributes by endpoint and scheme: Endpoint=register · request scheme=HTTPS — assertAttribute=Expires≈7-days] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: AuthController.SetRefreshTokenCookie; AuthController cookie deletion. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 131. ID-TOKEN-0131 — Hợp đồng thuộc tính Cookie Refresh Token [Endpoint=login · request scheme=HTTPS] — assertAttribute=Expires≈7-days [ID-TOKEN-0131]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 131 |
| 2 | **ID/Mã kiểm thử** | ID-TOKEN-0131 |
| 3 | **Tên kiểm thử** | Hợp đồng thuộc tính Cookie Refresh Token [Endpoint=login · request scheme=HTTPS] — assertAttribute=Expires≈7-days [ID-TOKEN-0131] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Refresh cookie contract' khi 'Cookie attributes by endpoint and scheme' bằng dữ liệu 'assertAttribute=Expires≈7-days'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Endpoint=login; request scheme=HTTPS |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: ; cookie/body/header source exactly as TestData; use matching refresh-token fixture. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Cookie attributes by endpoint and scheme: Endpoint=login · request scheme=HTTPS — assertAttribute=Expires≈7-days]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: Endpoint=login · request scheme=HTTPS] Fixture values: Endpoint=login; request scheme=HTTPS; case input: assertAttribute=Expires≈7-days; request/action: ; cookie/body/header source exactly as TestData; use matching refresh-token fixture |
| 8 | **Kết quả mong đợi** | Xác nhận phản hồi HTTP và trạng thái giao dịch khớp chính xác hợp đồng nguồn. Đối chiếu JWT claims, cookie/header transport, refresh-token rotation/revocation và khả năng đăng nhập bằng mật khẩu theo tình huống; không chấp nhận token/session cũ ngoài kỳ vọng. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: Attribute Expires≈7-days is correct; refresh cookie never readable by JavaScript; cookie deletion uses same name/path [Đối chiếu cho biến thể: Cookie attributes by endpoint and scheme: Endpoint=login · request scheme=HTTPS — assertAttribute=Expires≈7-days] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: AuthController.SetRefreshTokenCookie; AuthController cookie deletion. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 132. ID-TOKEN-0132 — Hợp đồng thuộc tính Cookie Refresh Token [Endpoint=refresh · request scheme=HTTPS] — assertAttribute=Expires≈7-days [ID-TOKEN-0132]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 132 |
| 2 | **ID/Mã kiểm thử** | ID-TOKEN-0132 |
| 3 | **Tên kiểm thử** | Hợp đồng thuộc tính Cookie Refresh Token [Endpoint=refresh · request scheme=HTTPS] — assertAttribute=Expires≈7-days [ID-TOKEN-0132] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Refresh cookie contract' khi 'Cookie attributes by endpoint and scheme' bằng dữ liệu 'assertAttribute=Expires≈7-days'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Endpoint=refresh; request scheme=HTTPS |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: ; cookie/body/header source exactly as TestData; use matching refresh-token fixture. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Cookie attributes by endpoint and scheme: Endpoint=refresh · request scheme=HTTPS — assertAttribute=Expires≈7-days]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: Endpoint=refresh · request scheme=HTTPS] Fixture values: Endpoint=refresh; request scheme=HTTPS; case input: assertAttribute=Expires≈7-days; request/action: ; cookie/body/header source exactly as TestData; use matching refresh-token fixture |
| 8 | **Kết quả mong đợi** | Xác nhận phản hồi HTTP và trạng thái giao dịch khớp chính xác hợp đồng nguồn. Đối chiếu JWT claims, cookie/header transport, refresh-token rotation/revocation và khả năng đăng nhập bằng mật khẩu theo tình huống; không chấp nhận token/session cũ ngoài kỳ vọng. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: Attribute Expires≈7-days is correct; refresh cookie never readable by JavaScript; cookie deletion uses same name/path [Đối chiếu cho biến thể: Cookie attributes by endpoint and scheme: Endpoint=refresh · request scheme=HTTPS — assertAttribute=Expires≈7-days] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: AuthController.SetRefreshTokenCookie; AuthController cookie deletion. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 133. ID-TOKEN-0133 — Hợp đồng thuộc tính Cookie Refresh Token [Endpoint=register · request scheme=HTTPS] — assertAttribute=Secure-follows-HTTPS [ID-TOKEN-0133]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 133 |
| 2 | **ID/Mã kiểm thử** | ID-TOKEN-0133 |
| 3 | **Tên kiểm thử** | Hợp đồng thuộc tính Cookie Refresh Token [Endpoint=register · request scheme=HTTPS] — assertAttribute=Secure-follows-HTTPS [ID-TOKEN-0133] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Refresh cookie contract' khi 'Cookie attributes by endpoint and scheme' bằng dữ liệu 'assertAttribute=Secure-follows-HTTPS'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Endpoint=register; request scheme=HTTPS |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: ; cookie/body/header source exactly as TestData; use matching refresh-token fixture. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Cookie attributes by endpoint and scheme: Endpoint=register · request scheme=HTTPS — assertAttribute=Secure-follows-HTTPS]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: Endpoint=register · request scheme=HTTPS] Fixture values: Endpoint=register; request scheme=HTTPS; case input: assertAttribute=Secure-follows-HTTPS; request/action: ; cookie/body/header source exactly as TestData; use matching refresh-token fixture |
| 8 | **Kết quả mong đợi** | Xác nhận phản hồi HTTP và trạng thái giao dịch khớp chính xác hợp đồng nguồn. Đối chiếu JWT claims, cookie/header transport, refresh-token rotation/revocation và khả năng đăng nhập bằng mật khẩu theo tình huống; không chấp nhận token/session cũ ngoài kỳ vọng. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: Attribute Secure-follows-HTTPS is correct; refresh cookie never readable by JavaScript; cookie deletion uses same name/path [Đối chiếu cho biến thể: Cookie attributes by endpoint and scheme: Endpoint=register · request scheme=HTTPS — assertAttribute=Secure-follows-HTTPS] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: AuthController.SetRefreshTokenCookie; AuthController cookie deletion. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 134. ID-TOKEN-0134 — Hợp đồng thuộc tính Cookie Refresh Token [Endpoint=login · request scheme=HTTPS] — assertAttribute=Secure-follows-HTTPS [ID-TOKEN-0134]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 134 |
| 2 | **ID/Mã kiểm thử** | ID-TOKEN-0134 |
| 3 | **Tên kiểm thử** | Hợp đồng thuộc tính Cookie Refresh Token [Endpoint=login · request scheme=HTTPS] — assertAttribute=Secure-follows-HTTPS [ID-TOKEN-0134] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Refresh cookie contract' khi 'Cookie attributes by endpoint and scheme' bằng dữ liệu 'assertAttribute=Secure-follows-HTTPS'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Endpoint=login; request scheme=HTTPS |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: ; cookie/body/header source exactly as TestData; use matching refresh-token fixture. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Cookie attributes by endpoint and scheme: Endpoint=login · request scheme=HTTPS — assertAttribute=Secure-follows-HTTPS]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: Endpoint=login · request scheme=HTTPS] Fixture values: Endpoint=login; request scheme=HTTPS; case input: assertAttribute=Secure-follows-HTTPS; request/action: ; cookie/body/header source exactly as TestData; use matching refresh-token fixture |
| 8 | **Kết quả mong đợi** | Xác nhận phản hồi HTTP và trạng thái giao dịch khớp chính xác hợp đồng nguồn. Đối chiếu JWT claims, cookie/header transport, refresh-token rotation/revocation và khả năng đăng nhập bằng mật khẩu theo tình huống; không chấp nhận token/session cũ ngoài kỳ vọng. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: Attribute Secure-follows-HTTPS is correct; refresh cookie never readable by JavaScript; cookie deletion uses same name/path [Đối chiếu cho biến thể: Cookie attributes by endpoint and scheme: Endpoint=login · request scheme=HTTPS — assertAttribute=Secure-follows-HTTPS] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: AuthController.SetRefreshTokenCookie; AuthController cookie deletion. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 135. ID-TOKEN-0135 — Hợp đồng thuộc tính Cookie Refresh Token [Endpoint=refresh · request scheme=HTTPS] — assertAttribute=Secure-follows-HTTPS [ID-TOKEN-0135]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 135 |
| 2 | **ID/Mã kiểm thử** | ID-TOKEN-0135 |
| 3 | **Tên kiểm thử** | Hợp đồng thuộc tính Cookie Refresh Token [Endpoint=refresh · request scheme=HTTPS] — assertAttribute=Secure-follows-HTTPS [ID-TOKEN-0135] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Refresh cookie contract' khi 'Cookie attributes by endpoint and scheme' bằng dữ liệu 'assertAttribute=Secure-follows-HTTPS'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Endpoint=refresh; request scheme=HTTPS |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: ; cookie/body/header source exactly as TestData; use matching refresh-token fixture. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Cookie attributes by endpoint and scheme: Endpoint=refresh · request scheme=HTTPS — assertAttribute=Secure-follows-HTTPS]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: Endpoint=refresh · request scheme=HTTPS] Fixture values: Endpoint=refresh; request scheme=HTTPS; case input: assertAttribute=Secure-follows-HTTPS; request/action: ; cookie/body/header source exactly as TestData; use matching refresh-token fixture |
| 8 | **Kết quả mong đợi** | Xác nhận phản hồi HTTP và trạng thái giao dịch khớp chính xác hợp đồng nguồn. Đối chiếu JWT claims, cookie/header transport, refresh-token rotation/revocation và khả năng đăng nhập bằng mật khẩu theo tình huống; không chấp nhận token/session cũ ngoài kỳ vọng. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: Attribute Secure-follows-HTTPS is correct; refresh cookie never readable by JavaScript; cookie deletion uses same name/path [Đối chiếu cho biến thể: Cookie attributes by endpoint and scheme: Endpoint=refresh · request scheme=HTTPS — assertAttribute=Secure-follows-HTTPS] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: AuthController.SetRefreshTokenCookie; AuthController cookie deletion. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 136. ID-TOKEN-0136 — Hợp đồng thuộc tính Cookie Refresh Token [Endpoint=register · request scheme=HTTP-Testing] — assertAttribute=HttpOnly [ID-TOKEN-0136]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 136 |
| 2 | **ID/Mã kiểm thử** | ID-TOKEN-0136 |
| 3 | **Tên kiểm thử** | Hợp đồng thuộc tính Cookie Refresh Token [Endpoint=register · request scheme=HTTP-Testing] — assertAttribute=HttpOnly [ID-TOKEN-0136] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Refresh cookie contract' khi 'Cookie attributes by endpoint and scheme' bằng dữ liệu 'assertAttribute=HttpOnly'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Endpoint=register; request scheme=HTTP-Testing |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: ; cookie/body/header source exactly as TestData; use matching refresh-token fixture. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Cookie attributes by endpoint and scheme: Endpoint=register · request scheme=HTTP-Testing — assertAttribute=HttpOnly]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: Endpoint=register · request scheme=HTTP-Testing] Fixture values: Endpoint=register; request scheme=HTTP-Testing; case input: assertAttribute=HttpOnly; request/action: ; cookie/body/header source exactly as TestData; use matching refresh-token fixture |
| 8 | **Kết quả mong đợi** | Xác nhận phản hồi HTTP và trạng thái giao dịch khớp chính xác hợp đồng nguồn. Đối chiếu JWT claims, cookie/header transport, refresh-token rotation/revocation và khả năng đăng nhập bằng mật khẩu theo tình huống; không chấp nhận token/session cũ ngoài kỳ vọng. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: Attribute HttpOnly is correct; refresh cookie never readable by JavaScript; cookie deletion uses same name/path [Đối chiếu cho biến thể: Cookie attributes by endpoint and scheme: Endpoint=register · request scheme=HTTP-Testing — assertAttribute=HttpOnly] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: AuthController.SetRefreshTokenCookie; AuthController cookie deletion. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 137. ID-TOKEN-0137 — Hợp đồng thuộc tính Cookie Refresh Token [Endpoint=login · request scheme=HTTP-Testing] — assertAttribute=HttpOnly [ID-TOKEN-0137]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 137 |
| 2 | **ID/Mã kiểm thử** | ID-TOKEN-0137 |
| 3 | **Tên kiểm thử** | Hợp đồng thuộc tính Cookie Refresh Token [Endpoint=login · request scheme=HTTP-Testing] — assertAttribute=HttpOnly [ID-TOKEN-0137] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Refresh cookie contract' khi 'Cookie attributes by endpoint and scheme' bằng dữ liệu 'assertAttribute=HttpOnly'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Endpoint=login; request scheme=HTTP-Testing |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: ; cookie/body/header source exactly as TestData; use matching refresh-token fixture. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Cookie attributes by endpoint and scheme: Endpoint=login · request scheme=HTTP-Testing — assertAttribute=HttpOnly]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: Endpoint=login · request scheme=HTTP-Testing] Fixture values: Endpoint=login; request scheme=HTTP-Testing; case input: assertAttribute=HttpOnly; request/action: ; cookie/body/header source exactly as TestData; use matching refresh-token fixture |
| 8 | **Kết quả mong đợi** | Xác nhận phản hồi HTTP và trạng thái giao dịch khớp chính xác hợp đồng nguồn. Đối chiếu JWT claims, cookie/header transport, refresh-token rotation/revocation và khả năng đăng nhập bằng mật khẩu theo tình huống; không chấp nhận token/session cũ ngoài kỳ vọng. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: Attribute HttpOnly is correct; refresh cookie never readable by JavaScript; cookie deletion uses same name/path [Đối chiếu cho biến thể: Cookie attributes by endpoint and scheme: Endpoint=login · request scheme=HTTP-Testing — assertAttribute=HttpOnly] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: AuthController.SetRefreshTokenCookie; AuthController cookie deletion. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 138. ID-TOKEN-0138 — Hợp đồng thuộc tính Cookie Refresh Token [Endpoint=refresh · request scheme=HTTP-Testing] — assertAttribute=HttpOnly [ID-TOKEN-0138]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 138 |
| 2 | **ID/Mã kiểm thử** | ID-TOKEN-0138 |
| 3 | **Tên kiểm thử** | Hợp đồng thuộc tính Cookie Refresh Token [Endpoint=refresh · request scheme=HTTP-Testing] — assertAttribute=HttpOnly [ID-TOKEN-0138] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Refresh cookie contract' khi 'Cookie attributes by endpoint and scheme' bằng dữ liệu 'assertAttribute=HttpOnly'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Endpoint=refresh; request scheme=HTTP-Testing |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: ; cookie/body/header source exactly as TestData; use matching refresh-token fixture. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Cookie attributes by endpoint and scheme: Endpoint=refresh · request scheme=HTTP-Testing — assertAttribute=HttpOnly]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: Endpoint=refresh · request scheme=HTTP-Testing] Fixture values: Endpoint=refresh; request scheme=HTTP-Testing; case input: assertAttribute=HttpOnly; request/action: ; cookie/body/header source exactly as TestData; use matching refresh-token fixture |
| 8 | **Kết quả mong đợi** | Xác nhận phản hồi HTTP và trạng thái giao dịch khớp chính xác hợp đồng nguồn. Đối chiếu JWT claims, cookie/header transport, refresh-token rotation/revocation và khả năng đăng nhập bằng mật khẩu theo tình huống; không chấp nhận token/session cũ ngoài kỳ vọng. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: Attribute HttpOnly is correct; refresh cookie never readable by JavaScript; cookie deletion uses same name/path [Đối chiếu cho biến thể: Cookie attributes by endpoint and scheme: Endpoint=refresh · request scheme=HTTP-Testing — assertAttribute=HttpOnly] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: AuthController.SetRefreshTokenCookie; AuthController cookie deletion. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 139. ID-TOKEN-0139 — Hợp đồng thuộc tính Cookie Refresh Token [Endpoint=register · request scheme=HTTP-Testing] — assertAttribute=SameSite=Lax [ID-TOKEN-0139]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 139 |
| 2 | **ID/Mã kiểm thử** | ID-TOKEN-0139 |
| 3 | **Tên kiểm thử** | Hợp đồng thuộc tính Cookie Refresh Token [Endpoint=register · request scheme=HTTP-Testing] — assertAttribute=SameSite=Lax [ID-TOKEN-0139] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Refresh cookie contract' khi 'Cookie attributes by endpoint and scheme' bằng dữ liệu 'assertAttribute=SameSite=Lax'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Endpoint=register; request scheme=HTTP-Testing |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: ; cookie/body/header source exactly as TestData; use matching refresh-token fixture. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Cookie attributes by endpoint and scheme: Endpoint=register · request scheme=HTTP-Testing — assertAttribute=SameSite=Lax]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: Endpoint=register · request scheme=HTTP-Testing] Fixture values: Endpoint=register; request scheme=HTTP-Testing; case input: assertAttribute=SameSite=Lax; request/action: ; cookie/body/header source exactly as TestData; use matching refresh-token fixture |
| 8 | **Kết quả mong đợi** | Xác nhận phản hồi HTTP và trạng thái giao dịch khớp chính xác hợp đồng nguồn. Đối chiếu JWT claims, cookie/header transport, refresh-token rotation/revocation và khả năng đăng nhập bằng mật khẩu theo tình huống; không chấp nhận token/session cũ ngoài kỳ vọng. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: Attribute SameSite=Lax is correct; refresh cookie never readable by JavaScript; cookie deletion uses same name/path [Đối chiếu cho biến thể: Cookie attributes by endpoint and scheme: Endpoint=register · request scheme=HTTP-Testing — assertAttribute=SameSite=Lax] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: AuthController.SetRefreshTokenCookie; AuthController cookie deletion. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 140. ID-TOKEN-0140 — Hợp đồng thuộc tính Cookie Refresh Token [Endpoint=login · request scheme=HTTP-Testing] — assertAttribute=SameSite=Lax [ID-TOKEN-0140]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 140 |
| 2 | **ID/Mã kiểm thử** | ID-TOKEN-0140 |
| 3 | **Tên kiểm thử** | Hợp đồng thuộc tính Cookie Refresh Token [Endpoint=login · request scheme=HTTP-Testing] — assertAttribute=SameSite=Lax [ID-TOKEN-0140] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Refresh cookie contract' khi 'Cookie attributes by endpoint and scheme' bằng dữ liệu 'assertAttribute=SameSite=Lax'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Endpoint=login; request scheme=HTTP-Testing |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: ; cookie/body/header source exactly as TestData; use matching refresh-token fixture. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Cookie attributes by endpoint and scheme: Endpoint=login · request scheme=HTTP-Testing — assertAttribute=SameSite=Lax]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: Endpoint=login · request scheme=HTTP-Testing] Fixture values: Endpoint=login; request scheme=HTTP-Testing; case input: assertAttribute=SameSite=Lax; request/action: ; cookie/body/header source exactly as TestData; use matching refresh-token fixture |
| 8 | **Kết quả mong đợi** | Xác nhận phản hồi HTTP và trạng thái giao dịch khớp chính xác hợp đồng nguồn. Đối chiếu JWT claims, cookie/header transport, refresh-token rotation/revocation và khả năng đăng nhập bằng mật khẩu theo tình huống; không chấp nhận token/session cũ ngoài kỳ vọng. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: Attribute SameSite=Lax is correct; refresh cookie never readable by JavaScript; cookie deletion uses same name/path [Đối chiếu cho biến thể: Cookie attributes by endpoint and scheme: Endpoint=login · request scheme=HTTP-Testing — assertAttribute=SameSite=Lax] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: AuthController.SetRefreshTokenCookie; AuthController cookie deletion. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 141. ID-TOKEN-0141 — Hợp đồng thuộc tính Cookie Refresh Token [Endpoint=refresh · request scheme=HTTP-Testing] — assertAttribute=SameSite=Lax [ID-TOKEN-0141]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 141 |
| 2 | **ID/Mã kiểm thử** | ID-TOKEN-0141 |
| 3 | **Tên kiểm thử** | Hợp đồng thuộc tính Cookie Refresh Token [Endpoint=refresh · request scheme=HTTP-Testing] — assertAttribute=SameSite=Lax [ID-TOKEN-0141] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Refresh cookie contract' khi 'Cookie attributes by endpoint and scheme' bằng dữ liệu 'assertAttribute=SameSite=Lax'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Endpoint=refresh; request scheme=HTTP-Testing |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: ; cookie/body/header source exactly as TestData; use matching refresh-token fixture. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Cookie attributes by endpoint and scheme: Endpoint=refresh · request scheme=HTTP-Testing — assertAttribute=SameSite=Lax]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: Endpoint=refresh · request scheme=HTTP-Testing] Fixture values: Endpoint=refresh; request scheme=HTTP-Testing; case input: assertAttribute=SameSite=Lax; request/action: ; cookie/body/header source exactly as TestData; use matching refresh-token fixture |
| 8 | **Kết quả mong đợi** | Xác nhận phản hồi HTTP và trạng thái giao dịch khớp chính xác hợp đồng nguồn. Đối chiếu JWT claims, cookie/header transport, refresh-token rotation/revocation và khả năng đăng nhập bằng mật khẩu theo tình huống; không chấp nhận token/session cũ ngoài kỳ vọng. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: Attribute SameSite=Lax is correct; refresh cookie never readable by JavaScript; cookie deletion uses same name/path [Đối chiếu cho biến thể: Cookie attributes by endpoint and scheme: Endpoint=refresh · request scheme=HTTP-Testing — assertAttribute=SameSite=Lax] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: AuthController.SetRefreshTokenCookie; AuthController cookie deletion. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 142. ID-TOKEN-0142 — Hợp đồng thuộc tính Cookie Refresh Token [Endpoint=register · request scheme=HTTP-Testing] — assertAttribute=Path=/api/auth [ID-TOKEN-0142]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 142 |
| 2 | **ID/Mã kiểm thử** | ID-TOKEN-0142 |
| 3 | **Tên kiểm thử** | Hợp đồng thuộc tính Cookie Refresh Token [Endpoint=register · request scheme=HTTP-Testing] — assertAttribute=Path=/api/auth [ID-TOKEN-0142] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Refresh cookie contract' khi 'Cookie attributes by endpoint and scheme' bằng dữ liệu 'assertAttribute=Path=/api/auth'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Endpoint=register; request scheme=HTTP-Testing |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: ; cookie/body/header source exactly as TestData; use matching refresh-token fixture. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Cookie attributes by endpoint and scheme: Endpoint=register · request scheme=HTTP-Testing — assertAttribute=Path=/api/auth]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: Endpoint=register · request scheme=HTTP-Testing] Fixture values: Endpoint=register; request scheme=HTTP-Testing; case input: assertAttribute=Path=/api/auth; request/action: ; cookie/body/header source exactly as TestData; use matching refresh-token fixture |
| 8 | **Kết quả mong đợi** | Xác nhận phản hồi HTTP và trạng thái giao dịch khớp chính xác hợp đồng nguồn. Đối chiếu JWT claims, cookie/header transport, refresh-token rotation/revocation và khả năng đăng nhập bằng mật khẩu theo tình huống; không chấp nhận token/session cũ ngoài kỳ vọng. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: Attribute Path=/api/auth is correct; refresh cookie never readable by JavaScript; cookie deletion uses same name/path [Đối chiếu cho biến thể: Cookie attributes by endpoint and scheme: Endpoint=register · request scheme=HTTP-Testing — assertAttribute=Path=/api/auth] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: AuthController.SetRefreshTokenCookie; AuthController cookie deletion. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 143. ID-TOKEN-0143 — Hợp đồng thuộc tính Cookie Refresh Token [Endpoint=login · request scheme=HTTP-Testing] — assertAttribute=Path=/api/auth [ID-TOKEN-0143]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 143 |
| 2 | **ID/Mã kiểm thử** | ID-TOKEN-0143 |
| 3 | **Tên kiểm thử** | Hợp đồng thuộc tính Cookie Refresh Token [Endpoint=login · request scheme=HTTP-Testing] — assertAttribute=Path=/api/auth [ID-TOKEN-0143] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Refresh cookie contract' khi 'Cookie attributes by endpoint and scheme' bằng dữ liệu 'assertAttribute=Path=/api/auth'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Endpoint=login; request scheme=HTTP-Testing |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: ; cookie/body/header source exactly as TestData; use matching refresh-token fixture. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Cookie attributes by endpoint and scheme: Endpoint=login · request scheme=HTTP-Testing — assertAttribute=Path=/api/auth]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: Endpoint=login · request scheme=HTTP-Testing] Fixture values: Endpoint=login; request scheme=HTTP-Testing; case input: assertAttribute=Path=/api/auth; request/action: ; cookie/body/header source exactly as TestData; use matching refresh-token fixture |
| 8 | **Kết quả mong đợi** | Xác nhận phản hồi HTTP và trạng thái giao dịch khớp chính xác hợp đồng nguồn. Đối chiếu JWT claims, cookie/header transport, refresh-token rotation/revocation và khả năng đăng nhập bằng mật khẩu theo tình huống; không chấp nhận token/session cũ ngoài kỳ vọng. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: Attribute Path=/api/auth is correct; refresh cookie never readable by JavaScript; cookie deletion uses same name/path [Đối chiếu cho biến thể: Cookie attributes by endpoint and scheme: Endpoint=login · request scheme=HTTP-Testing — assertAttribute=Path=/api/auth] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: AuthController.SetRefreshTokenCookie; AuthController cookie deletion. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 144. ID-TOKEN-0144 — Hợp đồng thuộc tính Cookie Refresh Token [Endpoint=refresh · request scheme=HTTP-Testing] — assertAttribute=Path=/api/auth [ID-TOKEN-0144]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 144 |
| 2 | **ID/Mã kiểm thử** | ID-TOKEN-0144 |
| 3 | **Tên kiểm thử** | Hợp đồng thuộc tính Cookie Refresh Token [Endpoint=refresh · request scheme=HTTP-Testing] — assertAttribute=Path=/api/auth [ID-TOKEN-0144] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Refresh cookie contract' khi 'Cookie attributes by endpoint and scheme' bằng dữ liệu 'assertAttribute=Path=/api/auth'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Endpoint=refresh; request scheme=HTTP-Testing |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: ; cookie/body/header source exactly as TestData; use matching refresh-token fixture. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Cookie attributes by endpoint and scheme: Endpoint=refresh · request scheme=HTTP-Testing — assertAttribute=Path=/api/auth]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: Endpoint=refresh · request scheme=HTTP-Testing] Fixture values: Endpoint=refresh; request scheme=HTTP-Testing; case input: assertAttribute=Path=/api/auth; request/action: ; cookie/body/header source exactly as TestData; use matching refresh-token fixture |
| 8 | **Kết quả mong đợi** | Xác nhận phản hồi HTTP và trạng thái giao dịch khớp chính xác hợp đồng nguồn. Đối chiếu JWT claims, cookie/header transport, refresh-token rotation/revocation và khả năng đăng nhập bằng mật khẩu theo tình huống; không chấp nhận token/session cũ ngoài kỳ vọng. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: Attribute Path=/api/auth is correct; refresh cookie never readable by JavaScript; cookie deletion uses same name/path [Đối chiếu cho biến thể: Cookie attributes by endpoint and scheme: Endpoint=refresh · request scheme=HTTP-Testing — assertAttribute=Path=/api/auth] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: AuthController.SetRefreshTokenCookie; AuthController cookie deletion. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 145. ID-TOKEN-0145 — Hợp đồng thuộc tính Cookie Refresh Token [Endpoint=register · request scheme=HTTP-Testing] — assertAttribute=Expires≈7-days [ID-TOKEN-0145]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 145 |
| 2 | **ID/Mã kiểm thử** | ID-TOKEN-0145 |
| 3 | **Tên kiểm thử** | Hợp đồng thuộc tính Cookie Refresh Token [Endpoint=register · request scheme=HTTP-Testing] — assertAttribute=Expires≈7-days [ID-TOKEN-0145] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Refresh cookie contract' khi 'Cookie attributes by endpoint and scheme' bằng dữ liệu 'assertAttribute=Expires≈7-days'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Endpoint=register; request scheme=HTTP-Testing |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: ; cookie/body/header source exactly as TestData; use matching refresh-token fixture. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Cookie attributes by endpoint and scheme: Endpoint=register · request scheme=HTTP-Testing — assertAttribute=Expires≈7-days]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: Endpoint=register · request scheme=HTTP-Testing] Fixture values: Endpoint=register; request scheme=HTTP-Testing; case input: assertAttribute=Expires≈7-days; request/action: ; cookie/body/header source exactly as TestData; use matching refresh-token fixture |
| 8 | **Kết quả mong đợi** | Xác nhận phản hồi HTTP và trạng thái giao dịch khớp chính xác hợp đồng nguồn. Đối chiếu JWT claims, cookie/header transport, refresh-token rotation/revocation và khả năng đăng nhập bằng mật khẩu theo tình huống; không chấp nhận token/session cũ ngoài kỳ vọng. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: Attribute Expires≈7-days is correct; refresh cookie never readable by JavaScript; cookie deletion uses same name/path [Đối chiếu cho biến thể: Cookie attributes by endpoint and scheme: Endpoint=register · request scheme=HTTP-Testing — assertAttribute=Expires≈7-days] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: AuthController.SetRefreshTokenCookie; AuthController cookie deletion. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 146. ID-TOKEN-0146 — Hợp đồng thuộc tính Cookie Refresh Token [Endpoint=login · request scheme=HTTP-Testing] — assertAttribute=Expires≈7-days [ID-TOKEN-0146]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 146 |
| 2 | **ID/Mã kiểm thử** | ID-TOKEN-0146 |
| 3 | **Tên kiểm thử** | Hợp đồng thuộc tính Cookie Refresh Token [Endpoint=login · request scheme=HTTP-Testing] — assertAttribute=Expires≈7-days [ID-TOKEN-0146] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Refresh cookie contract' khi 'Cookie attributes by endpoint and scheme' bằng dữ liệu 'assertAttribute=Expires≈7-days'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Endpoint=login; request scheme=HTTP-Testing |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: ; cookie/body/header source exactly as TestData; use matching refresh-token fixture. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Cookie attributes by endpoint and scheme: Endpoint=login · request scheme=HTTP-Testing — assertAttribute=Expires≈7-days]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: Endpoint=login · request scheme=HTTP-Testing] Fixture values: Endpoint=login; request scheme=HTTP-Testing; case input: assertAttribute=Expires≈7-days; request/action: ; cookie/body/header source exactly as TestData; use matching refresh-token fixture |
| 8 | **Kết quả mong đợi** | Xác nhận phản hồi HTTP và trạng thái giao dịch khớp chính xác hợp đồng nguồn. Đối chiếu JWT claims, cookie/header transport, refresh-token rotation/revocation và khả năng đăng nhập bằng mật khẩu theo tình huống; không chấp nhận token/session cũ ngoài kỳ vọng. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: Attribute Expires≈7-days is correct; refresh cookie never readable by JavaScript; cookie deletion uses same name/path [Đối chiếu cho biến thể: Cookie attributes by endpoint and scheme: Endpoint=login · request scheme=HTTP-Testing — assertAttribute=Expires≈7-days] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: AuthController.SetRefreshTokenCookie; AuthController cookie deletion. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 147. ID-TOKEN-0147 — Hợp đồng thuộc tính Cookie Refresh Token [Endpoint=refresh · request scheme=HTTP-Testing] — assertAttribute=Expires≈7-days [ID-TOKEN-0147]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 147 |
| 2 | **ID/Mã kiểm thử** | ID-TOKEN-0147 |
| 3 | **Tên kiểm thử** | Hợp đồng thuộc tính Cookie Refresh Token [Endpoint=refresh · request scheme=HTTP-Testing] — assertAttribute=Expires≈7-days [ID-TOKEN-0147] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Refresh cookie contract' khi 'Cookie attributes by endpoint and scheme' bằng dữ liệu 'assertAttribute=Expires≈7-days'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Endpoint=refresh; request scheme=HTTP-Testing |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: ; cookie/body/header source exactly as TestData; use matching refresh-token fixture. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Cookie attributes by endpoint and scheme: Endpoint=refresh · request scheme=HTTP-Testing — assertAttribute=Expires≈7-days]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: Endpoint=refresh · request scheme=HTTP-Testing] Fixture values: Endpoint=refresh; request scheme=HTTP-Testing; case input: assertAttribute=Expires≈7-days; request/action: ; cookie/body/header source exactly as TestData; use matching refresh-token fixture |
| 8 | **Kết quả mong đợi** | Xác nhận phản hồi HTTP và trạng thái giao dịch khớp chính xác hợp đồng nguồn. Đối chiếu JWT claims, cookie/header transport, refresh-token rotation/revocation và khả năng đăng nhập bằng mật khẩu theo tình huống; không chấp nhận token/session cũ ngoài kỳ vọng. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: Attribute Expires≈7-days is correct; refresh cookie never readable by JavaScript; cookie deletion uses same name/path [Đối chiếu cho biến thể: Cookie attributes by endpoint and scheme: Endpoint=refresh · request scheme=HTTP-Testing — assertAttribute=Expires≈7-days] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: AuthController.SetRefreshTokenCookie; AuthController cookie deletion. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 148. ID-TOKEN-0148 — Hợp đồng thuộc tính Cookie Refresh Token [Endpoint=register · request scheme=HTTP-Testing] — assertAttribute=Secure-follows-HTTPS [ID-TOKEN-0148]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 148 |
| 2 | **ID/Mã kiểm thử** | ID-TOKEN-0148 |
| 3 | **Tên kiểm thử** | Hợp đồng thuộc tính Cookie Refresh Token [Endpoint=register · request scheme=HTTP-Testing] — assertAttribute=Secure-follows-HTTPS [ID-TOKEN-0148] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Refresh cookie contract' khi 'Cookie attributes by endpoint and scheme' bằng dữ liệu 'assertAttribute=Secure-follows-HTTPS'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Endpoint=register; request scheme=HTTP-Testing |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: ; cookie/body/header source exactly as TestData; use matching refresh-token fixture. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Cookie attributes by endpoint and scheme: Endpoint=register · request scheme=HTTP-Testing — assertAttribute=Secure-follows-HTTPS]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: Endpoint=register · request scheme=HTTP-Testing] Fixture values: Endpoint=register; request scheme=HTTP-Testing; case input: assertAttribute=Secure-follows-HTTPS; request/action: ; cookie/body/header source exactly as TestData; use matching refresh-token fixture |
| 8 | **Kết quả mong đợi** | Xác nhận phản hồi HTTP và trạng thái giao dịch khớp chính xác hợp đồng nguồn. Đối chiếu JWT claims, cookie/header transport, refresh-token rotation/revocation và khả năng đăng nhập bằng mật khẩu theo tình huống; không chấp nhận token/session cũ ngoài kỳ vọng. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: Attribute Secure-follows-HTTPS is correct; refresh cookie never readable by JavaScript; cookie deletion uses same name/path [Đối chiếu cho biến thể: Cookie attributes by endpoint and scheme: Endpoint=register · request scheme=HTTP-Testing — assertAttribute=Secure-follows-HTTPS] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: AuthController.SetRefreshTokenCookie; AuthController cookie deletion. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 149. ID-TOKEN-0149 — Hợp đồng thuộc tính Cookie Refresh Token [Endpoint=login · request scheme=HTTP-Testing] — assertAttribute=Secure-follows-HTTPS [ID-TOKEN-0149]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 149 |
| 2 | **ID/Mã kiểm thử** | ID-TOKEN-0149 |
| 3 | **Tên kiểm thử** | Hợp đồng thuộc tính Cookie Refresh Token [Endpoint=login · request scheme=HTTP-Testing] — assertAttribute=Secure-follows-HTTPS [ID-TOKEN-0149] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Refresh cookie contract' khi 'Cookie attributes by endpoint and scheme' bằng dữ liệu 'assertAttribute=Secure-follows-HTTPS'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Endpoint=login; request scheme=HTTP-Testing |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: ; cookie/body/header source exactly as TestData; use matching refresh-token fixture. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Cookie attributes by endpoint and scheme: Endpoint=login · request scheme=HTTP-Testing — assertAttribute=Secure-follows-HTTPS]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: Endpoint=login · request scheme=HTTP-Testing] Fixture values: Endpoint=login; request scheme=HTTP-Testing; case input: assertAttribute=Secure-follows-HTTPS; request/action: ; cookie/body/header source exactly as TestData; use matching refresh-token fixture |
| 8 | **Kết quả mong đợi** | Xác nhận phản hồi HTTP và trạng thái giao dịch khớp chính xác hợp đồng nguồn. Đối chiếu JWT claims, cookie/header transport, refresh-token rotation/revocation và khả năng đăng nhập bằng mật khẩu theo tình huống; không chấp nhận token/session cũ ngoài kỳ vọng. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: Attribute Secure-follows-HTTPS is correct; refresh cookie never readable by JavaScript; cookie deletion uses same name/path [Đối chiếu cho biến thể: Cookie attributes by endpoint and scheme: Endpoint=login · request scheme=HTTP-Testing — assertAttribute=Secure-follows-HTTPS] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: AuthController.SetRefreshTokenCookie; AuthController cookie deletion. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 150. ID-TOKEN-0150 — Hợp đồng thuộc tính Cookie Refresh Token [Endpoint=refresh · request scheme=HTTP-Testing] — assertAttribute=Secure-follows-HTTPS [ID-TOKEN-0150]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 150 |
| 2 | **ID/Mã kiểm thử** | ID-TOKEN-0150 |
| 3 | **Tên kiểm thử** | Hợp đồng thuộc tính Cookie Refresh Token [Endpoint=refresh · request scheme=HTTP-Testing] — assertAttribute=Secure-follows-HTTPS [ID-TOKEN-0150] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Refresh cookie contract' khi 'Cookie attributes by endpoint and scheme' bằng dữ liệu 'assertAttribute=Secure-follows-HTTPS'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Endpoint=refresh; request scheme=HTTP-Testing |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: ; cookie/body/header source exactly as TestData; use matching refresh-token fixture. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Cookie attributes by endpoint and scheme: Endpoint=refresh · request scheme=HTTP-Testing — assertAttribute=Secure-follows-HTTPS]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: Endpoint=refresh · request scheme=HTTP-Testing] Fixture values: Endpoint=refresh; request scheme=HTTP-Testing; case input: assertAttribute=Secure-follows-HTTPS; request/action: ; cookie/body/header source exactly as TestData; use matching refresh-token fixture |
| 8 | **Kết quả mong đợi** | Xác nhận phản hồi HTTP và trạng thái giao dịch khớp chính xác hợp đồng nguồn. Đối chiếu JWT claims, cookie/header transport, refresh-token rotation/revocation và khả năng đăng nhập bằng mật khẩu theo tình huống; không chấp nhận token/session cũ ngoài kỳ vọng. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: Attribute Secure-follows-HTTPS is correct; refresh cookie never readable by JavaScript; cookie deletion uses same name/path [Đối chiếu cho biến thể: Cookie attributes by endpoint and scheme: Endpoint=refresh · request scheme=HTTP-Testing — assertAttribute=Secure-follows-HTTPS] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: AuthController.SetRefreshTokenCookie; AuthController cookie deletion. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 151. ID-TOKEN-0151 — Kiểm soát quyền sở hữu khi thu hồi Refresh Token [Actor=M1 · token owner=M1 · token active] — operation=revoke; transport=cookie [ID-TOKEN-0151]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 151 |
| 2 | **ID/Mã kiểm thử** | ID-TOKEN-0151 |
| 3 | **Tên kiểm thử** | Kiểm soát quyền sở hữu khi thu hồi Refresh Token [Actor=M1 · token owner=M1 · token active] — operation=revoke; transport=cookie [ID-TOKEN-0151] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Refresh token ownership' khi 'Revoke/logout token belonging to another account' bằng dữ liệu 'operation=revoke; transport=cookie'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Actor=M1; token owner=M1; token active |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: ; cookie/body/header source exactly as TestData; use matching refresh-token fixture. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Revoke/logout token belonging to another account: Actor=M1 · token owner=M1 · token active — operation=revoke; transport=cookie]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: Actor=M1 · token owner=M1 · token active] Fixture values: Actor=M1; token owner=M1; token active; case input: operation=revoke; transport=cookie; request/action: ; cookie/body/header source exactly as TestData; use matching refresh-token fixture |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 200. Đối chiếu JWT claims, cookie/header transport, refresh-token rotation/revocation và khả năng đăng nhập bằng mật khẩu theo tình huống; không chấp nhận token/session cũ ngoài kỳ vọng. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: Own-token revoke is allowed; logout returns 200 [Đối chiếu cho biến thể: Revoke/logout token belonging to another account: Actor=M1 · token owner=M1 · token active — operation=revoke; transport=cookie] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: AuthController.RevokeToken/Logout; AuthService.RevokeTokenAsync. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 152. ID-TOKEN-0152 — Kiểm soát quyền sở hữu khi thu hồi Refresh Token [Actor=M1 · token owner=M1 · token active] — operation=revoke; transport=body [ID-TOKEN-0152]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 152 |
| 2 | **ID/Mã kiểm thử** | ID-TOKEN-0152 |
| 3 | **Tên kiểm thử** | Kiểm soát quyền sở hữu khi thu hồi Refresh Token [Actor=M1 · token owner=M1 · token active] — operation=revoke; transport=body [ID-TOKEN-0152] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Refresh token ownership' khi 'Revoke/logout token belonging to another account' bằng dữ liệu 'operation=revoke; transport=body'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Actor=M1; token owner=M1; token active |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: ; cookie/body/header source exactly as TestData; use matching refresh-token fixture. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Revoke/logout token belonging to another account: Actor=M1 · token owner=M1 · token active — operation=revoke; transport=body]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: Actor=M1 · token owner=M1 · token active] Fixture values: Actor=M1; token owner=M1; token active; case input: operation=revoke; transport=body; request/action: ; cookie/body/header source exactly as TestData; use matching refresh-token fixture |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 200. Đối chiếu JWT claims, cookie/header transport, refresh-token rotation/revocation và khả năng đăng nhập bằng mật khẩu theo tình huống; không chấp nhận token/session cũ ngoài kỳ vọng. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: Own-token revoke is allowed; logout returns 200 [Đối chiếu cho biến thể: Revoke/logout token belonging to another account: Actor=M1 · token owner=M1 · token active — operation=revoke; transport=body] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: AuthController.RevokeToken/Logout; AuthService.RevokeTokenAsync. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 153. ID-TOKEN-0153 — Kiểm soát quyền sở hữu khi thu hồi Refresh Token [Actor=M1 · token owner=M1 · token active] — operation=logout; transport=cookie [ID-TOKEN-0153]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 153 |
| 2 | **ID/Mã kiểm thử** | ID-TOKEN-0153 |
| 3 | **Tên kiểm thử** | Kiểm soát quyền sở hữu khi thu hồi Refresh Token [Actor=M1 · token owner=M1 · token active] — operation=logout; transport=cookie [ID-TOKEN-0153] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Refresh token ownership' khi 'Revoke/logout token belonging to another account' bằng dữ liệu 'operation=logout; transport=cookie'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Actor=M1; token owner=M1; token active |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: ; cookie/body/header source exactly as TestData; use matching refresh-token fixture. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Revoke/logout token belonging to another account: Actor=M1 · token owner=M1 · token active — operation=logout; transport=cookie]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: Actor=M1 · token owner=M1 · token active] Fixture values: Actor=M1; token owner=M1; token active; case input: operation=logout; transport=cookie; request/action: ; cookie/body/header source exactly as TestData; use matching refresh-token fixture |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 200. Đối chiếu JWT claims, cookie/header transport, refresh-token rotation/revocation và khả năng đăng nhập bằng mật khẩu theo tình huống; không chấp nhận token/session cũ ngoài kỳ vọng. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: Own-token revoke is allowed; logout returns 200 [Đối chiếu cho biến thể: Revoke/logout token belonging to another account: Actor=M1 · token owner=M1 · token active — operation=logout; transport=cookie] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: AuthController.RevokeToken/Logout; AuthService.RevokeTokenAsync. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 154. ID-TOKEN-0154 — Kiểm soát quyền sở hữu khi thu hồi Refresh Token [Actor=M1 · token owner=M1 · token active] — operation=logout; transport=body [ID-TOKEN-0154]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 154 |
| 2 | **ID/Mã kiểm thử** | ID-TOKEN-0154 |
| 3 | **Tên kiểm thử** | Kiểm soát quyền sở hữu khi thu hồi Refresh Token [Actor=M1 · token owner=M1 · token active] — operation=logout; transport=body [ID-TOKEN-0154] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Refresh token ownership' khi 'Revoke/logout token belonging to another account' bằng dữ liệu 'operation=logout; transport=body'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Actor=M1; token owner=M1; token active |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: ; cookie/body/header source exactly as TestData; use matching refresh-token fixture. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Revoke/logout token belonging to another account: Actor=M1 · token owner=M1 · token active — operation=logout; transport=body]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: Actor=M1 · token owner=M1 · token active] Fixture values: Actor=M1; token owner=M1; token active; case input: operation=logout; transport=body; request/action: ; cookie/body/header source exactly as TestData; use matching refresh-token fixture |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 200. Đối chiếu JWT claims, cookie/header transport, refresh-token rotation/revocation và khả năng đăng nhập bằng mật khẩu theo tình huống; không chấp nhận token/session cũ ngoài kỳ vọng. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: Own-token revoke is allowed; logout returns 200 [Đối chiếu cho biến thể: Revoke/logout token belonging to another account: Actor=M1 · token owner=M1 · token active — operation=logout; transport=body] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: AuthController.RevokeToken/Logout; AuthService.RevokeTokenAsync. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 155. ID-TOKEN-0155 — Kiểm soát quyền sở hữu khi thu hồi Refresh Token [Actor=M1 · token owner=M2 · token active] — operation=revoke; transport=cookie [ID-TOKEN-0155]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 155 |
| 2 | **ID/Mã kiểm thử** | ID-TOKEN-0155 |
| 3 | **Tên kiểm thử** | Kiểm soát quyền sở hữu khi thu hồi Refresh Token [Actor=M1 · token owner=M2 · token active] — operation=revoke; transport=cookie [ID-TOKEN-0155] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Refresh token ownership' khi 'Revoke/logout token belonging to another account' bằng dữ liệu 'operation=revoke; transport=cookie'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Actor=M1; token owner=M2; token active |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: ; cookie/body/header source exactly as TestData; use matching refresh-token fixture. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Revoke/logout token belonging to another account: Actor=M1 · token owner=M2 · token active — operation=revoke; transport=cookie]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: Actor=M1 · token owner=M2 · token active] Fixture values: Actor=M1; token owner=M2; token active; case input: operation=revoke; transport=cookie; request/action: ; cookie/body/header source exactly as TestData; use matching refresh-token fixture |
| 8 | **Kết quả mong đợi** | Xác nhận phản hồi HTTP và trạng thái giao dịch khớp chính xác hợp đồng nguồn. Đối chiếu JWT claims, cookie/header transport, refresh-token rotation/revocation và khả năng đăng nhập bằng mật khẩu theo tình huống; không chấp nhận token/session cũ ngoài kỳ vọng. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: Acceptance requires ownership check; current service may revoke another user token, report IDOR if row changes [Đối chiếu cho biến thể: Revoke/logout token belonging to another account: Actor=M1 · token owner=M2 · token active — operation=revoke; transport=cookie] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: AuthController.RevokeToken/Logout; AuthService.RevokeTokenAsync. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 156. ID-TOKEN-0156 — Kiểm soát quyền sở hữu khi thu hồi Refresh Token [Actor=M1 · token owner=M2 · token active] — operation=revoke; transport=body [ID-TOKEN-0156]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 156 |
| 2 | **ID/Mã kiểm thử** | ID-TOKEN-0156 |
| 3 | **Tên kiểm thử** | Kiểm soát quyền sở hữu khi thu hồi Refresh Token [Actor=M1 · token owner=M2 · token active] — operation=revoke; transport=body [ID-TOKEN-0156] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Refresh token ownership' khi 'Revoke/logout token belonging to another account' bằng dữ liệu 'operation=revoke; transport=body'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Actor=M1; token owner=M2; token active |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: ; cookie/body/header source exactly as TestData; use matching refresh-token fixture. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Revoke/logout token belonging to another account: Actor=M1 · token owner=M2 · token active — operation=revoke; transport=body]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: Actor=M1 · token owner=M2 · token active] Fixture values: Actor=M1; token owner=M2; token active; case input: operation=revoke; transport=body; request/action: ; cookie/body/header source exactly as TestData; use matching refresh-token fixture |
| 8 | **Kết quả mong đợi** | Xác nhận phản hồi HTTP và trạng thái giao dịch khớp chính xác hợp đồng nguồn. Đối chiếu JWT claims, cookie/header transport, refresh-token rotation/revocation và khả năng đăng nhập bằng mật khẩu theo tình huống; không chấp nhận token/session cũ ngoài kỳ vọng. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: Acceptance requires ownership check; current service may revoke another user token, report IDOR if row changes [Đối chiếu cho biến thể: Revoke/logout token belonging to another account: Actor=M1 · token owner=M2 · token active — operation=revoke; transport=body] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: AuthController.RevokeToken/Logout; AuthService.RevokeTokenAsync. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 157. ID-TOKEN-0157 — Kiểm soát quyền sở hữu khi thu hồi Refresh Token [Actor=M1 · token owner=M2 · token active] — operation=logout; transport=cookie [ID-TOKEN-0157]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 157 |
| 2 | **ID/Mã kiểm thử** | ID-TOKEN-0157 |
| 3 | **Tên kiểm thử** | Kiểm soát quyền sở hữu khi thu hồi Refresh Token [Actor=M1 · token owner=M2 · token active] — operation=logout; transport=cookie [ID-TOKEN-0157] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Refresh token ownership' khi 'Revoke/logout token belonging to another account' bằng dữ liệu 'operation=logout; transport=cookie'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Actor=M1; token owner=M2; token active |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: ; cookie/body/header source exactly as TestData; use matching refresh-token fixture. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Revoke/logout token belonging to another account: Actor=M1 · token owner=M2 · token active — operation=logout; transport=cookie]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: Actor=M1 · token owner=M2 · token active] Fixture values: Actor=M1; token owner=M2; token active; case input: operation=logout; transport=cookie; request/action: ; cookie/body/header source exactly as TestData; use matching refresh-token fixture |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 200. Đối chiếu JWT claims, cookie/header transport, refresh-token rotation/revocation và khả năng đăng nhập bằng mật khẩu theo tình huống; không chấp nhận token/session cũ ngoài kỳ vọng. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: Anonymous logout may revoke only the presented secret token; response remains 200 [Đối chiếu cho biến thể: Revoke/logout token belonging to another account: Actor=M1 · token owner=M2 · token active — operation=logout; transport=cookie] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: AuthController.RevokeToken/Logout; AuthService.RevokeTokenAsync. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 158. ID-TOKEN-0158 — Kiểm soát quyền sở hữu khi thu hồi Refresh Token [Actor=M1 · token owner=M2 · token active] — operation=logout; transport=body [ID-TOKEN-0158]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 158 |
| 2 | **ID/Mã kiểm thử** | ID-TOKEN-0158 |
| 3 | **Tên kiểm thử** | Kiểm soát quyền sở hữu khi thu hồi Refresh Token [Actor=M1 · token owner=M2 · token active] — operation=logout; transport=body [ID-TOKEN-0158] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Refresh token ownership' khi 'Revoke/logout token belonging to another account' bằng dữ liệu 'operation=logout; transport=body'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Actor=M1; token owner=M2; token active |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: ; cookie/body/header source exactly as TestData; use matching refresh-token fixture. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Revoke/logout token belonging to another account: Actor=M1 · token owner=M2 · token active — operation=logout; transport=body]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: Actor=M1 · token owner=M2 · token active] Fixture values: Actor=M1; token owner=M2; token active; case input: operation=logout; transport=body; request/action: ; cookie/body/header source exactly as TestData; use matching refresh-token fixture |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 200. Đối chiếu JWT claims, cookie/header transport, refresh-token rotation/revocation và khả năng đăng nhập bằng mật khẩu theo tình huống; không chấp nhận token/session cũ ngoài kỳ vọng. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: Anonymous logout may revoke only the presented secret token; response remains 200 [Đối chiếu cho biến thể: Revoke/logout token belonging to another account: Actor=M1 · token owner=M2 · token active — operation=logout; transport=body] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: AuthController.RevokeToken/Logout; AuthService.RevokeTokenAsync. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 159. ID-TOKEN-0159 — Kiểm soát quyền sở hữu khi thu hồi Refresh Token [Actor=M2 · token owner=M1 · token active] — operation=revoke; transport=cookie [ID-TOKEN-0159]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 159 |
| 2 | **ID/Mã kiểm thử** | ID-TOKEN-0159 |
| 3 | **Tên kiểm thử** | Kiểm soát quyền sở hữu khi thu hồi Refresh Token [Actor=M2 · token owner=M1 · token active] — operation=revoke; transport=cookie [ID-TOKEN-0159] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Refresh token ownership' khi 'Revoke/logout token belonging to another account' bằng dữ liệu 'operation=revoke; transport=cookie'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Actor=M2; token owner=M1; token active |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: ; cookie/body/header source exactly as TestData; use matching refresh-token fixture. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Revoke/logout token belonging to another account: Actor=M2 · token owner=M1 · token active — operation=revoke; transport=cookie]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: Actor=M2 · token owner=M1 · token active] Fixture values: Actor=M2; token owner=M1; token active; case input: operation=revoke; transport=cookie; request/action: ; cookie/body/header source exactly as TestData; use matching refresh-token fixture |
| 8 | **Kết quả mong đợi** | Xác nhận phản hồi HTTP và trạng thái giao dịch khớp chính xác hợp đồng nguồn. Đối chiếu JWT claims, cookie/header transport, refresh-token rotation/revocation và khả năng đăng nhập bằng mật khẩu theo tình huống; không chấp nhận token/session cũ ngoài kỳ vọng. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: Acceptance requires ownership check; current service may revoke another user token, report IDOR if row changes [Đối chiếu cho biến thể: Revoke/logout token belonging to another account: Actor=M2 · token owner=M1 · token active — operation=revoke; transport=cookie] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: AuthController.RevokeToken/Logout; AuthService.RevokeTokenAsync. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 160. ID-TOKEN-0160 — Kiểm soát quyền sở hữu khi thu hồi Refresh Token [Actor=M2 · token owner=M1 · token active] — operation=revoke; transport=body [ID-TOKEN-0160]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 160 |
| 2 | **ID/Mã kiểm thử** | ID-TOKEN-0160 |
| 3 | **Tên kiểm thử** | Kiểm soát quyền sở hữu khi thu hồi Refresh Token [Actor=M2 · token owner=M1 · token active] — operation=revoke; transport=body [ID-TOKEN-0160] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Refresh token ownership' khi 'Revoke/logout token belonging to another account' bằng dữ liệu 'operation=revoke; transport=body'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Actor=M2; token owner=M1; token active |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: ; cookie/body/header source exactly as TestData; use matching refresh-token fixture. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Revoke/logout token belonging to another account: Actor=M2 · token owner=M1 · token active — operation=revoke; transport=body]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: Actor=M2 · token owner=M1 · token active] Fixture values: Actor=M2; token owner=M1; token active; case input: operation=revoke; transport=body; request/action: ; cookie/body/header source exactly as TestData; use matching refresh-token fixture |
| 8 | **Kết quả mong đợi** | Xác nhận phản hồi HTTP và trạng thái giao dịch khớp chính xác hợp đồng nguồn. Đối chiếu JWT claims, cookie/header transport, refresh-token rotation/revocation và khả năng đăng nhập bằng mật khẩu theo tình huống; không chấp nhận token/session cũ ngoài kỳ vọng. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: Acceptance requires ownership check; current service may revoke another user token, report IDOR if row changes [Đối chiếu cho biến thể: Revoke/logout token belonging to another account: Actor=M2 · token owner=M1 · token active — operation=revoke; transport=body] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: AuthController.RevokeToken/Logout; AuthService.RevokeTokenAsync. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 161. ID-TOKEN-0161 — Kiểm soát quyền sở hữu khi thu hồi Refresh Token [Actor=M2 · token owner=M1 · token active] — operation=logout; transport=cookie [ID-TOKEN-0161]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 161 |
| 2 | **ID/Mã kiểm thử** | ID-TOKEN-0161 |
| 3 | **Tên kiểm thử** | Kiểm soát quyền sở hữu khi thu hồi Refresh Token [Actor=M2 · token owner=M1 · token active] — operation=logout; transport=cookie [ID-TOKEN-0161] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Refresh token ownership' khi 'Revoke/logout token belonging to another account' bằng dữ liệu 'operation=logout; transport=cookie'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Actor=M2; token owner=M1; token active |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: ; cookie/body/header source exactly as TestData; use matching refresh-token fixture. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Revoke/logout token belonging to another account: Actor=M2 · token owner=M1 · token active — operation=logout; transport=cookie]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: Actor=M2 · token owner=M1 · token active] Fixture values: Actor=M2; token owner=M1; token active; case input: operation=logout; transport=cookie; request/action: ; cookie/body/header source exactly as TestData; use matching refresh-token fixture |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 200. Đối chiếu JWT claims, cookie/header transport, refresh-token rotation/revocation và khả năng đăng nhập bằng mật khẩu theo tình huống; không chấp nhận token/session cũ ngoài kỳ vọng. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: Anonymous logout may revoke only the presented secret token; response remains 200 [Đối chiếu cho biến thể: Revoke/logout token belonging to another account: Actor=M2 · token owner=M1 · token active — operation=logout; transport=cookie] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: AuthController.RevokeToken/Logout; AuthService.RevokeTokenAsync. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 162. ID-TOKEN-0162 — Kiểm soát quyền sở hữu khi thu hồi Refresh Token [Actor=M2 · token owner=M1 · token active] — operation=logout; transport=body [ID-TOKEN-0162]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 162 |
| 2 | **ID/Mã kiểm thử** | ID-TOKEN-0162 |
| 3 | **Tên kiểm thử** | Kiểm soát quyền sở hữu khi thu hồi Refresh Token [Actor=M2 · token owner=M1 · token active] — operation=logout; transport=body [ID-TOKEN-0162] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Refresh token ownership' khi 'Revoke/logout token belonging to another account' bằng dữ liệu 'operation=logout; transport=body'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Actor=M2; token owner=M1; token active |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: ; cookie/body/header source exactly as TestData; use matching refresh-token fixture. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Revoke/logout token belonging to another account: Actor=M2 · token owner=M1 · token active — operation=logout; transport=body]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: Actor=M2 · token owner=M1 · token active] Fixture values: Actor=M2; token owner=M1; token active; case input: operation=logout; transport=body; request/action: ; cookie/body/header source exactly as TestData; use matching refresh-token fixture |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 200. Đối chiếu JWT claims, cookie/header transport, refresh-token rotation/revocation và khả năng đăng nhập bằng mật khẩu theo tình huống; không chấp nhận token/session cũ ngoài kỳ vọng. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: Anonymous logout may revoke only the presented secret token; response remains 200 [Đối chiếu cho biến thể: Revoke/logout token belonging to another account: Actor=M2 · token owner=M1 · token active — operation=logout; transport=body] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: AuthController.RevokeToken/Logout; AuthService.RevokeTokenAsync. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 163. ID-TOKEN-0163 — Kiểm soát quyền sở hữu khi thu hồi Refresh Token [Actor=ADMIN · token owner=M1 · token active] — operation=revoke; transport=cookie [ID-TOKEN-0163]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 163 |
| 2 | **ID/Mã kiểm thử** | ID-TOKEN-0163 |
| 3 | **Tên kiểm thử** | Kiểm soát quyền sở hữu khi thu hồi Refresh Token [Actor=ADMIN · token owner=M1 · token active] — operation=revoke; transport=cookie [ID-TOKEN-0163] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Refresh token ownership' khi 'Revoke/logout token belonging to another account' bằng dữ liệu 'operation=revoke; transport=cookie'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Actor=ADMIN; token owner=M1; token active |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: ; cookie/body/header source exactly as TestData; use matching refresh-token fixture. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Revoke/logout token belonging to another account: Actor=ADMIN · token owner=M1 · token active — operation=revoke; transport=cookie]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: Actor=ADMIN · token owner=M1 · token active] Fixture values: Actor=ADMIN; token owner=M1; token active; case input: operation=revoke; transport=cookie; request/action: ; cookie/body/header source exactly as TestData; use matching refresh-token fixture |
| 8 | **Kết quả mong đợi** | Xác nhận phản hồi HTTP và trạng thái giao dịch khớp chính xác hợp đồng nguồn. Đối chiếu JWT claims, cookie/header transport, refresh-token rotation/revocation và khả năng đăng nhập bằng mật khẩu theo tình huống; không chấp nhận token/session cũ ngoài kỳ vọng. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: Acceptance requires ownership check; current service may revoke another user token, report IDOR if row changes [Đối chiếu cho biến thể: Revoke/logout token belonging to another account: Actor=ADMIN · token owner=M1 · token active — operation=revoke; transport=cookie] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: AuthController.RevokeToken/Logout; AuthService.RevokeTokenAsync. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 164. ID-TOKEN-0164 — Kiểm soát quyền sở hữu khi thu hồi Refresh Token [Actor=ADMIN · token owner=M1 · token active] — operation=revoke; transport=body [ID-TOKEN-0164]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 164 |
| 2 | **ID/Mã kiểm thử** | ID-TOKEN-0164 |
| 3 | **Tên kiểm thử** | Kiểm soát quyền sở hữu khi thu hồi Refresh Token [Actor=ADMIN · token owner=M1 · token active] — operation=revoke; transport=body [ID-TOKEN-0164] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Refresh token ownership' khi 'Revoke/logout token belonging to another account' bằng dữ liệu 'operation=revoke; transport=body'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Actor=ADMIN; token owner=M1; token active |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: ; cookie/body/header source exactly as TestData; use matching refresh-token fixture. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Revoke/logout token belonging to another account: Actor=ADMIN · token owner=M1 · token active — operation=revoke; transport=body]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: Actor=ADMIN · token owner=M1 · token active] Fixture values: Actor=ADMIN; token owner=M1; token active; case input: operation=revoke; transport=body; request/action: ; cookie/body/header source exactly as TestData; use matching refresh-token fixture |
| 8 | **Kết quả mong đợi** | Xác nhận phản hồi HTTP và trạng thái giao dịch khớp chính xác hợp đồng nguồn. Đối chiếu JWT claims, cookie/header transport, refresh-token rotation/revocation và khả năng đăng nhập bằng mật khẩu theo tình huống; không chấp nhận token/session cũ ngoài kỳ vọng. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: Acceptance requires ownership check; current service may revoke another user token, report IDOR if row changes [Đối chiếu cho biến thể: Revoke/logout token belonging to another account: Actor=ADMIN · token owner=M1 · token active — operation=revoke; transport=body] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: AuthController.RevokeToken/Logout; AuthService.RevokeTokenAsync. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 165. ID-TOKEN-0165 — Kiểm soát quyền sở hữu khi thu hồi Refresh Token [Actor=ADMIN · token owner=M1 · token active] — operation=logout; transport=cookie [ID-TOKEN-0165]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 165 |
| 2 | **ID/Mã kiểm thử** | ID-TOKEN-0165 |
| 3 | **Tên kiểm thử** | Kiểm soát quyền sở hữu khi thu hồi Refresh Token [Actor=ADMIN · token owner=M1 · token active] — operation=logout; transport=cookie [ID-TOKEN-0165] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Refresh token ownership' khi 'Revoke/logout token belonging to another account' bằng dữ liệu 'operation=logout; transport=cookie'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Actor=ADMIN; token owner=M1; token active |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: ; cookie/body/header source exactly as TestData; use matching refresh-token fixture. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Revoke/logout token belonging to another account: Actor=ADMIN · token owner=M1 · token active — operation=logout; transport=cookie]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: Actor=ADMIN · token owner=M1 · token active] Fixture values: Actor=ADMIN; token owner=M1; token active; case input: operation=logout; transport=cookie; request/action: ; cookie/body/header source exactly as TestData; use matching refresh-token fixture |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 200. Đối chiếu JWT claims, cookie/header transport, refresh-token rotation/revocation và khả năng đăng nhập bằng mật khẩu theo tình huống; không chấp nhận token/session cũ ngoài kỳ vọng. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: Anonymous logout may revoke only the presented secret token; response remains 200 [Đối chiếu cho biến thể: Revoke/logout token belonging to another account: Actor=ADMIN · token owner=M1 · token active — operation=logout; transport=cookie] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: AuthController.RevokeToken/Logout; AuthService.RevokeTokenAsync. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 166. ID-TOKEN-0166 — Kiểm soát quyền sở hữu khi thu hồi Refresh Token [Actor=ADMIN · token owner=M1 · token active] — operation=logout; transport=body [ID-TOKEN-0166]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 166 |
| 2 | **ID/Mã kiểm thử** | ID-TOKEN-0166 |
| 3 | **Tên kiểm thử** | Kiểm soát quyền sở hữu khi thu hồi Refresh Token [Actor=ADMIN · token owner=M1 · token active] — operation=logout; transport=body [ID-TOKEN-0166] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Refresh token ownership' khi 'Revoke/logout token belonging to another account' bằng dữ liệu 'operation=logout; transport=body'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Actor=ADMIN; token owner=M1; token active |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: ; cookie/body/header source exactly as TestData; use matching refresh-token fixture. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Revoke/logout token belonging to another account: Actor=ADMIN · token owner=M1 · token active — operation=logout; transport=body]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: Actor=ADMIN · token owner=M1 · token active] Fixture values: Actor=ADMIN; token owner=M1; token active; case input: operation=logout; transport=body; request/action: ; cookie/body/header source exactly as TestData; use matching refresh-token fixture |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 200. Đối chiếu JWT claims, cookie/header transport, refresh-token rotation/revocation và khả năng đăng nhập bằng mật khẩu theo tình huống; không chấp nhận token/session cũ ngoài kỳ vọng. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: Anonymous logout may revoke only the presented secret token; response remains 200 [Đối chiếu cho biến thể: Revoke/logout token belonging to another account: Actor=ADMIN · token owner=M1 · token active — operation=logout; transport=body] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: AuthController.RevokeToken/Logout; AuthService.RevokeTokenAsync. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 167. ID-TOKEN-0167 — Kiểm soát quyền sở hữu khi thu hồi Refresh Token [Actor=anonymous · token owner=M1 · token active] — operation=revoke; transport=cookie [ID-TOKEN-0167]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 167 |
| 2 | **ID/Mã kiểm thử** | ID-TOKEN-0167 |
| 3 | **Tên kiểm thử** | Kiểm soát quyền sở hữu khi thu hồi Refresh Token [Actor=anonymous · token owner=M1 · token active] — operation=revoke; transport=cookie [ID-TOKEN-0167] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Refresh token ownership' khi 'Revoke/logout token belonging to another account' bằng dữ liệu 'operation=revoke; transport=cookie'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Actor=anonymous; token owner=M1; token active |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: ; cookie/body/header source exactly as TestData; use matching refresh-token fixture. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Revoke/logout token belonging to another account: Actor=anonymous · token owner=M1 · token active — operation=revoke; transport=cookie]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: Actor=anonymous · token owner=M1 · token active] Fixture values: Actor=anonymous; token owner=M1; token active; case input: operation=revoke; transport=cookie; request/action: ; cookie/body/header source exactly as TestData; use matching refresh-token fixture |
| 8 | **Kết quả mong đợi** | Xác nhận phản hồi HTTP và trạng thái giao dịch khớp chính xác hợp đồng nguồn. Đối chiếu JWT claims, cookie/header transport, refresh-token rotation/revocation và khả năng đăng nhập bằng mật khẩu theo tình huống; không chấp nhận token/session cũ ngoài kỳ vọng. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: Acceptance requires ownership check; current service may revoke another user token, report IDOR if row changes [Đối chiếu cho biến thể: Revoke/logout token belonging to another account: Actor=anonymous · token owner=M1 · token active — operation=revoke; transport=cookie] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: AuthController.RevokeToken/Logout; AuthService.RevokeTokenAsync. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 168. ID-TOKEN-0168 — Kiểm soát quyền sở hữu khi thu hồi Refresh Token [Actor=anonymous · token owner=M1 · token active] — operation=revoke; transport=body [ID-TOKEN-0168]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 168 |
| 2 | **ID/Mã kiểm thử** | ID-TOKEN-0168 |
| 3 | **Tên kiểm thử** | Kiểm soát quyền sở hữu khi thu hồi Refresh Token [Actor=anonymous · token owner=M1 · token active] — operation=revoke; transport=body [ID-TOKEN-0168] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Refresh token ownership' khi 'Revoke/logout token belonging to another account' bằng dữ liệu 'operation=revoke; transport=body'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Actor=anonymous; token owner=M1; token active |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: ; cookie/body/header source exactly as TestData; use matching refresh-token fixture. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Revoke/logout token belonging to another account: Actor=anonymous · token owner=M1 · token active — operation=revoke; transport=body]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: Actor=anonymous · token owner=M1 · token active] Fixture values: Actor=anonymous; token owner=M1; token active; case input: operation=revoke; transport=body; request/action: ; cookie/body/header source exactly as TestData; use matching refresh-token fixture |
| 8 | **Kết quả mong đợi** | Xác nhận phản hồi HTTP và trạng thái giao dịch khớp chính xác hợp đồng nguồn. Đối chiếu JWT claims, cookie/header transport, refresh-token rotation/revocation và khả năng đăng nhập bằng mật khẩu theo tình huống; không chấp nhận token/session cũ ngoài kỳ vọng. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: Acceptance requires ownership check; current service may revoke another user token, report IDOR if row changes [Đối chiếu cho biến thể: Revoke/logout token belonging to another account: Actor=anonymous · token owner=M1 · token active — operation=revoke; transport=body] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: AuthController.RevokeToken/Logout; AuthService.RevokeTokenAsync. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 169. ID-TOKEN-0169 — Kiểm soát quyền sở hữu khi thu hồi Refresh Token [Actor=anonymous · token owner=M1 · token active] — operation=logout; transport=cookie [ID-TOKEN-0169]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 169 |
| 2 | **ID/Mã kiểm thử** | ID-TOKEN-0169 |
| 3 | **Tên kiểm thử** | Kiểm soát quyền sở hữu khi thu hồi Refresh Token [Actor=anonymous · token owner=M1 · token active] — operation=logout; transport=cookie [ID-TOKEN-0169] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Refresh token ownership' khi 'Revoke/logout token belonging to another account' bằng dữ liệu 'operation=logout; transport=cookie'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Actor=anonymous; token owner=M1; token active |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: ; cookie/body/header source exactly as TestData; use matching refresh-token fixture. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Revoke/logout token belonging to another account: Actor=anonymous · token owner=M1 · token active — operation=logout; transport=cookie]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: Actor=anonymous · token owner=M1 · token active] Fixture values: Actor=anonymous; token owner=M1; token active; case input: operation=logout; transport=cookie; request/action: ; cookie/body/header source exactly as TestData; use matching refresh-token fixture |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 200. Đối chiếu JWT claims, cookie/header transport, refresh-token rotation/revocation và khả năng đăng nhập bằng mật khẩu theo tình huống; không chấp nhận token/session cũ ngoài kỳ vọng. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: Anonymous logout may revoke only the presented secret token; response remains 200 [Đối chiếu cho biến thể: Revoke/logout token belonging to another account: Actor=anonymous · token owner=M1 · token active — operation=logout; transport=cookie] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: AuthController.RevokeToken/Logout; AuthService.RevokeTokenAsync. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 170. ID-TOKEN-0170 — Kiểm soát quyền sở hữu khi thu hồi Refresh Token [Actor=anonymous · token owner=M1 · token active] — operation=logout; transport=body [ID-TOKEN-0170]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 170 |
| 2 | **ID/Mã kiểm thử** | ID-TOKEN-0170 |
| 3 | **Tên kiểm thử** | Kiểm soát quyền sở hữu khi thu hồi Refresh Token [Actor=anonymous · token owner=M1 · token active] — operation=logout; transport=body [ID-TOKEN-0170] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Refresh token ownership' khi 'Revoke/logout token belonging to another account' bằng dữ liệu 'operation=logout; transport=body'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Actor=anonymous; token owner=M1; token active |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: ; cookie/body/header source exactly as TestData; use matching refresh-token fixture. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Revoke/logout token belonging to another account: Actor=anonymous · token owner=M1 · token active — operation=logout; transport=body]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: Actor=anonymous · token owner=M1 · token active] Fixture values: Actor=anonymous; token owner=M1; token active; case input: operation=logout; transport=body; request/action: ; cookie/body/header source exactly as TestData; use matching refresh-token fixture |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 200. Đối chiếu JWT claims, cookie/header transport, refresh-token rotation/revocation và khả năng đăng nhập bằng mật khẩu theo tình huống; không chấp nhận token/session cũ ngoài kỳ vọng. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: Anonymous logout may revoke only the presented secret token; response remains 200 [Đối chiếu cho biến thể: Revoke/logout token belonging to another account: Actor=anonymous · token owner=M1 · token active — operation=logout; transport=body] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: AuthController.RevokeToken/Logout; AuthService.RevokeTokenAsync. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 171. ID-TOKEN-0171 — Kiểm toán IP client (`X-Forwarded-For`) trên Token [Use trusted proxy fixture except spoof case, which connects directly] — operation=login; X-Forwarded-For variant=no-forwarded-header [ID-TOKEN-0171]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 171 |
| 2 | **ID/Mã kiểm thử** | ID-TOKEN-0171 |
| 3 | **Tên kiểm thử** | Kiểm toán IP client (`X-Forwarded-For`) trên Token [Use trusted proxy fixture except spoof case, which connects directly] — operation=login; X-Forwarded-For variant=no-forwarded-header [ID-TOKEN-0171] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Token IP audit' khi 'Forwarded client IP handling' bằng dữ liệu 'operation=login; X-Forwarded-For variant=no-forwarded-header'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Use trusted proxy fixture except spoof case, which connects directly |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: ; cookie/body/header source exactly as TestData; use matching refresh-token fixture. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Forwarded client IP handling: Use trusted proxy fixture except spoof case, which connects directly — operation=login; X-Forwarded-For variant=no-forwarded-header]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture values: Use trusted proxy fixture except spoof case, which connects directly; case input: operation=login; X-Forwarded-For variant=no-forwarded-header; request/action: ; cookie/body/header source exactly as TestData; use matching refresh-token fixture |
| 8 | **Kết quả mong đợi** | Xác nhận phản hồi HTTP và trạng thái giao dịch khớp chính xác hợp đồng nguồn. Đối chiếu JWT claims, cookie/header transport, refresh-token rotation/revocation và khả năng đăng nhập bằng mật khẩu theo tình huống; không chấp nhận token/session cũ ngoài kỳ vọng. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: First forwarded address is recorded only when set by trusted proxy; direct client spoof must not be trusted; no PII logged beyond approved IP field [Đối chiếu cho biến thể: Forwarded client IP handling: Use trusted proxy fixture except spoof case, which connects directly — operation=login; X-Forwarded-For variant=no-forwarded-header] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: AuthController.GetIpAddress; RefreshToken.CreatedByIp/RevokedByIp. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 172. ID-TOKEN-0172 — Kiểm toán IP client (`X-Forwarded-For`) trên Token [Use trusted proxy fixture except spoof case, which connects directly] — operation=refresh; X-Forwarded-For variant=no-forwarded-header [ID-TOKEN-0172]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 172 |
| 2 | **ID/Mã kiểm thử** | ID-TOKEN-0172 |
| 3 | **Tên kiểm thử** | Kiểm toán IP client (`X-Forwarded-For`) trên Token [Use trusted proxy fixture except spoof case, which connects directly] — operation=refresh; X-Forwarded-For variant=no-forwarded-header [ID-TOKEN-0172] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Token IP audit' khi 'Forwarded client IP handling' bằng dữ liệu 'operation=refresh; X-Forwarded-For variant=no-forwarded-header'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Use trusted proxy fixture except spoof case, which connects directly |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: ; cookie/body/header source exactly as TestData; use matching refresh-token fixture. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Forwarded client IP handling: Use trusted proxy fixture except spoof case, which connects directly — operation=refresh; X-Forwarded-For variant=no-forwarded-header]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture values: Use trusted proxy fixture except spoof case, which connects directly; case input: operation=refresh; X-Forwarded-For variant=no-forwarded-header; request/action: ; cookie/body/header source exactly as TestData; use matching refresh-token fixture |
| 8 | **Kết quả mong đợi** | Xác nhận phản hồi HTTP và trạng thái giao dịch khớp chính xác hợp đồng nguồn. Đối chiếu JWT claims, cookie/header transport, refresh-token rotation/revocation và khả năng đăng nhập bằng mật khẩu theo tình huống; không chấp nhận token/session cũ ngoài kỳ vọng. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: First forwarded address is recorded only when set by trusted proxy; direct client spoof must not be trusted; no PII logged beyond approved IP field [Đối chiếu cho biến thể: Forwarded client IP handling: Use trusted proxy fixture except spoof case, which connects directly — operation=refresh; X-Forwarded-For variant=no-forwarded-header] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: AuthController.GetIpAddress; RefreshToken.CreatedByIp/RevokedByIp. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 173. ID-TOKEN-0173 — Kiểm toán IP client (`X-Forwarded-For`) trên Token [Use trusted proxy fixture except spoof case, which connects directly] — operation=login; X-Forwarded-For variant=single-public-ip [ID-TOKEN-0173]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 173 |
| 2 | **ID/Mã kiểm thử** | ID-TOKEN-0173 |
| 3 | **Tên kiểm thử** | Kiểm toán IP client (`X-Forwarded-For`) trên Token [Use trusted proxy fixture except spoof case, which connects directly] — operation=login; X-Forwarded-For variant=single-public-ip [ID-TOKEN-0173] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Token IP audit' khi 'Forwarded client IP handling' bằng dữ liệu 'operation=login; X-Forwarded-For variant=single-public-ip'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Use trusted proxy fixture except spoof case, which connects directly |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: ; cookie/body/header source exactly as TestData; use matching refresh-token fixture. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Forwarded client IP handling: Use trusted proxy fixture except spoof case, which connects directly — operation=login; X-Forwarded-For variant=single-public-ip]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture values: Use trusted proxy fixture except spoof case, which connects directly; case input: operation=login; X-Forwarded-For variant=single-public-ip; request/action: ; cookie/body/header source exactly as TestData; use matching refresh-token fixture |
| 8 | **Kết quả mong đợi** | Xác nhận phản hồi HTTP và trạng thái giao dịch khớp chính xác hợp đồng nguồn. Đối chiếu JWT claims, cookie/header transport, refresh-token rotation/revocation và khả năng đăng nhập bằng mật khẩu theo tình huống; không chấp nhận token/session cũ ngoài kỳ vọng. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: First forwarded address is recorded only when set by trusted proxy; direct client spoof must not be trusted; no PII logged beyond approved IP field [Đối chiếu cho biến thể: Forwarded client IP handling: Use trusted proxy fixture except spoof case, which connects directly — operation=login; X-Forwarded-For variant=single-public-ip] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: AuthController.GetIpAddress; RefreshToken.CreatedByIp/RevokedByIp. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 174. ID-TOKEN-0174 — Kiểm toán IP client (`X-Forwarded-For`) trên Token [Use trusted proxy fixture except spoof case, which connects directly] — operation=refresh; X-Forwarded-For variant=single-public-ip [ID-TOKEN-0174]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 174 |
| 2 | **ID/Mã kiểm thử** | ID-TOKEN-0174 |
| 3 | **Tên kiểm thử** | Kiểm toán IP client (`X-Forwarded-For`) trên Token [Use trusted proxy fixture except spoof case, which connects directly] — operation=refresh; X-Forwarded-For variant=single-public-ip [ID-TOKEN-0174] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Token IP audit' khi 'Forwarded client IP handling' bằng dữ liệu 'operation=refresh; X-Forwarded-For variant=single-public-ip'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Use trusted proxy fixture except spoof case, which connects directly |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: ; cookie/body/header source exactly as TestData; use matching refresh-token fixture. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Forwarded client IP handling: Use trusted proxy fixture except spoof case, which connects directly — operation=refresh; X-Forwarded-For variant=single-public-ip]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture values: Use trusted proxy fixture except spoof case, which connects directly; case input: operation=refresh; X-Forwarded-For variant=single-public-ip; request/action: ; cookie/body/header source exactly as TestData; use matching refresh-token fixture |
| 8 | **Kết quả mong đợi** | Xác nhận phản hồi HTTP và trạng thái giao dịch khớp chính xác hợp đồng nguồn. Đối chiếu JWT claims, cookie/header transport, refresh-token rotation/revocation và khả năng đăng nhập bằng mật khẩu theo tình huống; không chấp nhận token/session cũ ngoài kỳ vọng. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: First forwarded address is recorded only when set by trusted proxy; direct client spoof must not be trusted; no PII logged beyond approved IP field [Đối chiếu cho biến thể: Forwarded client IP handling: Use trusted proxy fixture except spoof case, which connects directly — operation=refresh; X-Forwarded-For variant=single-public-ip] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: AuthController.GetIpAddress; RefreshToken.CreatedByIp/RevokedByIp. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 175. ID-TOKEN-0175 — Kiểm toán IP client (`X-Forwarded-For`) trên Token [Use trusted proxy fixture except spoof case, which connects directly] — operation=login; X-Forwarded-For variant=comma-separated-first-ip [ID-TOKEN-0175]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 175 |
| 2 | **ID/Mã kiểm thử** | ID-TOKEN-0175 |
| 3 | **Tên kiểm thử** | Kiểm toán IP client (`X-Forwarded-For`) trên Token [Use trusted proxy fixture except spoof case, which connects directly] — operation=login; X-Forwarded-For variant=comma-separated-first-ip [ID-TOKEN-0175] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Token IP audit' khi 'Forwarded client IP handling' bằng dữ liệu 'operation=login; X-Forwarded-For variant=comma-separated-first-ip'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Use trusted proxy fixture except spoof case, which connects directly |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: ; cookie/body/header source exactly as TestData; use matching refresh-token fixture. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Forwarded client IP handling: Use trusted proxy fixture except spoof case, which connects directly — operation=login; X-Forwarded-For variant=comma-separated-first-ip]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture values: Use trusted proxy fixture except spoof case, which connects directly; case input: operation=login; X-Forwarded-For variant=comma-separated-first-ip; request/action: ; cookie/body/header source exactly as TestData; use matching refresh-token fixture |
| 8 | **Kết quả mong đợi** | Xác nhận phản hồi HTTP và trạng thái giao dịch khớp chính xác hợp đồng nguồn. Đối chiếu JWT claims, cookie/header transport, refresh-token rotation/revocation và khả năng đăng nhập bằng mật khẩu theo tình huống; không chấp nhận token/session cũ ngoài kỳ vọng. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: First forwarded address is recorded only when set by trusted proxy; direct client spoof must not be trusted; no PII logged beyond approved IP field [Đối chiếu cho biến thể: Forwarded client IP handling: Use trusted proxy fixture except spoof case, which connects directly — operation=login; X-Forwarded-For variant=comma-separated-first-ip] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: AuthController.GetIpAddress; RefreshToken.CreatedByIp/RevokedByIp. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 176. ID-TOKEN-0176 — Kiểm toán IP client (`X-Forwarded-For`) trên Token [Use trusted proxy fixture except spoof case, which connects directly] — operation=refresh; X-Forwarded-For variant=comma-separated-first-ip [ID-TOKEN-0176]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 176 |
| 2 | **ID/Mã kiểm thử** | ID-TOKEN-0176 |
| 3 | **Tên kiểm thử** | Kiểm toán IP client (`X-Forwarded-For`) trên Token [Use trusted proxy fixture except spoof case, which connects directly] — operation=refresh; X-Forwarded-For variant=comma-separated-first-ip [ID-TOKEN-0176] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Token IP audit' khi 'Forwarded client IP handling' bằng dữ liệu 'operation=refresh; X-Forwarded-For variant=comma-separated-first-ip'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Use trusted proxy fixture except spoof case, which connects directly |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: ; cookie/body/header source exactly as TestData; use matching refresh-token fixture. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Forwarded client IP handling: Use trusted proxy fixture except spoof case, which connects directly — operation=refresh; X-Forwarded-For variant=comma-separated-first-ip]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture values: Use trusted proxy fixture except spoof case, which connects directly; case input: operation=refresh; X-Forwarded-For variant=comma-separated-first-ip; request/action: ; cookie/body/header source exactly as TestData; use matching refresh-token fixture |
| 8 | **Kết quả mong đợi** | Xác nhận phản hồi HTTP và trạng thái giao dịch khớp chính xác hợp đồng nguồn. Đối chiếu JWT claims, cookie/header transport, refresh-token rotation/revocation và khả năng đăng nhập bằng mật khẩu theo tình huống; không chấp nhận token/session cũ ngoài kỳ vọng. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: First forwarded address is recorded only when set by trusted proxy; direct client spoof must not be trusted; no PII logged beyond approved IP field [Đối chiếu cho biến thể: Forwarded client IP handling: Use trusted proxy fixture except spoof case, which connects directly — operation=refresh; X-Forwarded-For variant=comma-separated-first-ip] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: AuthController.GetIpAddress; RefreshToken.CreatedByIp/RevokedByIp. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 177. ID-TOKEN-0177 — Kiểm toán IP client (`X-Forwarded-For`) trên Token [Use trusted proxy fixture except spoof case, which connects directly] — operation=login; X-Forwarded-For variant=blank-first-entry [ID-TOKEN-0177]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 177 |
| 2 | **ID/Mã kiểm thử** | ID-TOKEN-0177 |
| 3 | **Tên kiểm thử** | Kiểm toán IP client (`X-Forwarded-For`) trên Token [Use trusted proxy fixture except spoof case, which connects directly] — operation=login; X-Forwarded-For variant=blank-first-entry [ID-TOKEN-0177] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Token IP audit' khi 'Forwarded client IP handling' bằng dữ liệu 'operation=login; X-Forwarded-For variant=blank-first-entry'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Use trusted proxy fixture except spoof case, which connects directly |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: ; cookie/body/header source exactly as TestData; use matching refresh-token fixture. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Forwarded client IP handling: Use trusted proxy fixture except spoof case, which connects directly — operation=login; X-Forwarded-For variant=blank-first-entry]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture values: Use trusted proxy fixture except spoof case, which connects directly; case input: operation=login; X-Forwarded-For variant=blank-first-entry; request/action: ; cookie/body/header source exactly as TestData; use matching refresh-token fixture |
| 8 | **Kết quả mong đợi** | Xác nhận phản hồi HTTP và trạng thái giao dịch khớp chính xác hợp đồng nguồn. Đối chiếu JWT claims, cookie/header transport, refresh-token rotation/revocation và khả năng đăng nhập bằng mật khẩu theo tình huống; không chấp nhận token/session cũ ngoài kỳ vọng. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: First forwarded address is recorded only when set by trusted proxy; direct client spoof must not be trusted; no PII logged beyond approved IP field [Đối chiếu cho biến thể: Forwarded client IP handling: Use trusted proxy fixture except spoof case, which connects directly — operation=login; X-Forwarded-For variant=blank-first-entry] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: AuthController.GetIpAddress; RefreshToken.CreatedByIp/RevokedByIp. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 178. ID-TOKEN-0178 — Kiểm toán IP client (`X-Forwarded-For`) trên Token [Use trusted proxy fixture except spoof case, which connects directly] — operation=refresh; X-Forwarded-For variant=blank-first-entry [ID-TOKEN-0178]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 178 |
| 2 | **ID/Mã kiểm thử** | ID-TOKEN-0178 |
| 3 | **Tên kiểm thử** | Kiểm toán IP client (`X-Forwarded-For`) trên Token [Use trusted proxy fixture except spoof case, which connects directly] — operation=refresh; X-Forwarded-For variant=blank-first-entry [ID-TOKEN-0178] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Token IP audit' khi 'Forwarded client IP handling' bằng dữ liệu 'operation=refresh; X-Forwarded-For variant=blank-first-entry'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Use trusted proxy fixture except spoof case, which connects directly |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: ; cookie/body/header source exactly as TestData; use matching refresh-token fixture. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Forwarded client IP handling: Use trusted proxy fixture except spoof case, which connects directly — operation=refresh; X-Forwarded-For variant=blank-first-entry]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture values: Use trusted proxy fixture except spoof case, which connects directly; case input: operation=refresh; X-Forwarded-For variant=blank-first-entry; request/action: ; cookie/body/header source exactly as TestData; use matching refresh-token fixture |
| 8 | **Kết quả mong đợi** | Xác nhận phản hồi HTTP và trạng thái giao dịch khớp chính xác hợp đồng nguồn. Đối chiếu JWT claims, cookie/header transport, refresh-token rotation/revocation và khả năng đăng nhập bằng mật khẩu theo tình huống; không chấp nhận token/session cũ ngoài kỳ vọng. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: First forwarded address is recorded only when set by trusted proxy; direct client spoof must not be trusted; no PII logged beyond approved IP field [Đối chiếu cho biến thể: Forwarded client IP handling: Use trusted proxy fixture except spoof case, which connects directly — operation=refresh; X-Forwarded-For variant=blank-first-entry] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: AuthController.GetIpAddress; RefreshToken.CreatedByIp/RevokedByIp. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 179. ID-TOKEN-0179 — Kiểm toán IP client (`X-Forwarded-For`) trên Token [Use trusted proxy fixture except spoof case, which connects directly] — operation=login; X-Forwarded-For variant=spoofed-client-value [ID-TOKEN-0179]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 179 |
| 2 | **ID/Mã kiểm thử** | ID-TOKEN-0179 |
| 3 | **Tên kiểm thử** | Kiểm toán IP client (`X-Forwarded-For`) trên Token [Use trusted proxy fixture except spoof case, which connects directly] — operation=login; X-Forwarded-For variant=spoofed-client-value [ID-TOKEN-0179] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Token IP audit' khi 'Forwarded client IP handling' bằng dữ liệu 'operation=login; X-Forwarded-For variant=spoofed-client-value'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Use trusted proxy fixture except spoof case, which connects directly |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: ; cookie/body/header source exactly as TestData; use matching refresh-token fixture. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Forwarded client IP handling: Use trusted proxy fixture except spoof case, which connects directly — operation=login; X-Forwarded-For variant=spoofed-client-value]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture values: Use trusted proxy fixture except spoof case, which connects directly; case input: operation=login; X-Forwarded-For variant=spoofed-client-value; request/action: ; cookie/body/header source exactly as TestData; use matching refresh-token fixture |
| 8 | **Kết quả mong đợi** | Xác nhận phản hồi HTTP và trạng thái giao dịch khớp chính xác hợp đồng nguồn. Đối chiếu JWT claims, cookie/header transport, refresh-token rotation/revocation và khả năng đăng nhập bằng mật khẩu theo tình huống; không chấp nhận token/session cũ ngoài kỳ vọng. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: First forwarded address is recorded only when set by trusted proxy; direct client spoof must not be trusted; no PII logged beyond approved IP field [Đối chiếu cho biến thể: Forwarded client IP handling: Use trusted proxy fixture except spoof case, which connects directly — operation=login; X-Forwarded-For variant=spoofed-client-value] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: AuthController.GetIpAddress; RefreshToken.CreatedByIp/RevokedByIp. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 180. ID-TOKEN-0180 — Kiểm toán IP client (`X-Forwarded-For`) trên Token [Use trusted proxy fixture except spoof case, which connects directly] — operation=refresh; X-Forwarded-For variant=spoofed-client-value [ID-TOKEN-0180]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 180 |
| 2 | **ID/Mã kiểm thử** | ID-TOKEN-0180 |
| 3 | **Tên kiểm thử** | Kiểm toán IP client (`X-Forwarded-For`) trên Token [Use trusted proxy fixture except spoof case, which connects directly] — operation=refresh; X-Forwarded-For variant=spoofed-client-value [ID-TOKEN-0180] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Token IP audit' khi 'Forwarded client IP handling' bằng dữ liệu 'operation=refresh; X-Forwarded-For variant=spoofed-client-value'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Use trusted proxy fixture except spoof case, which connects directly |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: ; cookie/body/header source exactly as TestData; use matching refresh-token fixture. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Forwarded client IP handling: Use trusted proxy fixture except spoof case, which connects directly — operation=refresh; X-Forwarded-For variant=spoofed-client-value]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture values: Use trusted proxy fixture except spoof case, which connects directly; case input: operation=refresh; X-Forwarded-For variant=spoofed-client-value; request/action: ; cookie/body/header source exactly as TestData; use matching refresh-token fixture |
| 8 | **Kết quả mong đợi** | Xác nhận phản hồi HTTP và trạng thái giao dịch khớp chính xác hợp đồng nguồn. Đối chiếu JWT claims, cookie/header transport, refresh-token rotation/revocation và khả năng đăng nhập bằng mật khẩu theo tình huống; không chấp nhận token/session cũ ngoài kỳ vọng. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: First forwarded address is recorded only when set by trusted proxy; direct client spoof must not be trusted; no PII logged beyond approved IP field [Đối chiếu cho biến thể: Forwarded client IP handling: Use trusted proxy fixture except spoof case, which connects directly — operation=refresh; X-Forwarded-For variant=spoofed-client-value] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: AuthController.GetIpAddress; RefreshToken.CreatedByIp/RevokedByIp. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |
