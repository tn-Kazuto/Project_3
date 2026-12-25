# BILL-EXPIRY — Hết hạn subscription

- **Service / Thư mục:** `02-billing` — Billing - Subscription
- **Mã nguồn đối chiếu:** `services/billing/`
- **Tổng số test case:** **100** (`Critical`: 100 · `Major`: 0 · `Minor`: 0)
- **Trạng thái thực thi:** Tất cả `Untested` — giữ trống `Kết quả thực tế`, `Người thực hiện`, `Ngày thực hiện` cho đến khi QA thực thi trên bản build mục tiêu.

## Danh sách nhanh

| STT | ID/Mã kiểm thử | Tên kiểm thử | Mức độ ưu tiên | Đánh giá |
|---:|---|---|---|---|
| 1 | `BILL-EXPIRY-0001` | Worker quét hết hạn gói hội viên (`SubscriptionExpiry`) [SQL fixture=ACTIVE EndDate one tick before now] — eligible=True; laterRenewal=False; schedule=single first scan [BILL-EXPIRY-0001] | Critical | Untested |
| 2 | `BILL-EXPIRY-0002` | Worker quét hết hạn gói hội viên (`SubscriptionExpiry`) [SQL fixture=ACTIVE EndDate one tick before now] — eligible=True; laterRenewal=False; schedule=repeat same clock [BILL-EXPIRY-0002] | Critical | Untested |
| 3 | `BILL-EXPIRY-0003` | Worker quét hết hạn gói hội viên (`SubscriptionExpiry`) [SQL fixture=ACTIVE EndDate one tick before now] — eligible=True; laterRenewal=False; schedule=repeat later clock [BILL-EXPIRY-0003] | Critical | Untested |
| 4 | `BILL-EXPIRY-0004` | Worker quét hết hạn gói hội viên (`SubscriptionExpiry`) [SQL fixture=ACTIVE EndDate one tick before now] — eligible=True; laterRenewal=False; schedule=host restart after commit [BILL-EXPIRY-0004] | Critical | Untested |
| 5 | `BILL-EXPIRY-0005` | Worker quét hết hạn gói hội viên (`SubscriptionExpiry`) [SQL fixture=ACTIVE EndDate one tick before now] — eligible=True; laterRenewal=False; schedule=cancel before save [BILL-EXPIRY-0005] | Critical | Untested |
| 6 | `BILL-EXPIRY-0006` | Worker quét hết hạn gói hội viên (`SubscriptionExpiry`) [SQL fixture=ACTIVE EndDate one tick before now] — eligible=True; laterRenewal=False; schedule=SQL save failure [BILL-EXPIRY-0006] | Critical | Untested |
| 7 | `BILL-EXPIRY-0007` | Worker quét hết hạn gói hội viên (`SubscriptionExpiry`) [SQL fixture=ACTIVE EndDate one tick before now] — eligible=True; laterRenewal=False; schedule=two workers start together [BILL-EXPIRY-0007] | Critical | Untested |
| 8 | `BILL-EXPIRY-0008` | Worker quét hết hạn gói hội viên (`SubscriptionExpiry`) [SQL fixture=ACTIVE EndDate one tick before now] — eligible=True; laterRenewal=False; schedule=new renewal exists before scan [BILL-EXPIRY-0008] | Critical | Untested |
| 9 | `BILL-EXPIRY-0009` | Worker quét hết hạn gói hội viên (`SubscriptionExpiry`) [SQL fixture=ACTIVE EndDate one tick before now] — eligible=True; laterRenewal=False; schedule=renewal added after scan prefetch [BILL-EXPIRY-0009] | Critical | Untested |
| 10 | `BILL-EXPIRY-0010` | Worker quét hết hạn gói hội viên (`SubscriptionExpiry`) [SQL fixture=ACTIVE EndDate one tick before now] — eligible=True; laterRenewal=False; schedule=drain next batch after 50-row limit [BILL-EXPIRY-0010] | Critical | Untested |
| 11 | `BILL-EXPIRY-0011` | Worker quét hết hạn gói hội viên (`SubscriptionExpiry`) [SQL fixture=ACTIVE EndDate exactly now] — eligible=True; laterRenewal=False; schedule=single first scan [BILL-EXPIRY-0011] | Critical | Untested |
| 12 | `BILL-EXPIRY-0012` | Worker quét hết hạn gói hội viên (`SubscriptionExpiry`) [SQL fixture=ACTIVE EndDate exactly now] — eligible=True; laterRenewal=False; schedule=repeat same clock [BILL-EXPIRY-0012] | Critical | Untested |
| 13 | `BILL-EXPIRY-0013` | Worker quét hết hạn gói hội viên (`SubscriptionExpiry`) [SQL fixture=ACTIVE EndDate exactly now] — eligible=True; laterRenewal=False; schedule=repeat later clock [BILL-EXPIRY-0013] | Critical | Untested |
| 14 | `BILL-EXPIRY-0014` | Worker quét hết hạn gói hội viên (`SubscriptionExpiry`) [SQL fixture=ACTIVE EndDate exactly now] — eligible=True; laterRenewal=False; schedule=host restart after commit [BILL-EXPIRY-0014] | Critical | Untested |
| 15 | `BILL-EXPIRY-0015` | Worker quét hết hạn gói hội viên (`SubscriptionExpiry`) [SQL fixture=ACTIVE EndDate exactly now] — eligible=True; laterRenewal=False; schedule=cancel before save [BILL-EXPIRY-0015] | Critical | Untested |
| 16 | `BILL-EXPIRY-0016` | Worker quét hết hạn gói hội viên (`SubscriptionExpiry`) [SQL fixture=ACTIVE EndDate exactly now] — eligible=True; laterRenewal=False; schedule=SQL save failure [BILL-EXPIRY-0016] | Critical | Untested |
| 17 | `BILL-EXPIRY-0017` | Worker quét hết hạn gói hội viên (`SubscriptionExpiry`) [SQL fixture=ACTIVE EndDate exactly now] — eligible=True; laterRenewal=False; schedule=two workers start together [BILL-EXPIRY-0017] | Critical | Untested |
| 18 | `BILL-EXPIRY-0018` | Worker quét hết hạn gói hội viên (`SubscriptionExpiry`) [SQL fixture=ACTIVE EndDate exactly now] — eligible=True; laterRenewal=False; schedule=new renewal exists before scan [BILL-EXPIRY-0018] | Critical | Untested |
| 19 | `BILL-EXPIRY-0019` | Worker quét hết hạn gói hội viên (`SubscriptionExpiry`) [SQL fixture=ACTIVE EndDate exactly now] — eligible=True; laterRenewal=False; schedule=renewal added after scan prefetch [BILL-EXPIRY-0019] | Critical | Untested |
| 20 | `BILL-EXPIRY-0020` | Worker quét hết hạn gói hội viên (`SubscriptionExpiry`) [SQL fixture=ACTIVE EndDate exactly now] — eligible=True; laterRenewal=False; schedule=drain next batch after 50-row limit [BILL-EXPIRY-0020] | Critical | Untested |
| 21 | `BILL-EXPIRY-0021` | Worker quét hết hạn gói hội viên (`SubscriptionExpiry`) [SQL fixture=ACTIVE EndDate one tick after now] — eligible=False; laterRenewal=False; schedule=single first scan [BILL-EXPIRY-0021] | Critical | Untested |
| 22 | `BILL-EXPIRY-0022` | Worker quét hết hạn gói hội viên (`SubscriptionExpiry`) [SQL fixture=ACTIVE EndDate one tick after now] — eligible=False; laterRenewal=False; schedule=repeat same clock [BILL-EXPIRY-0022] | Critical | Untested |
| 23 | `BILL-EXPIRY-0023` | Worker quét hết hạn gói hội viên (`SubscriptionExpiry`) [SQL fixture=ACTIVE EndDate one tick after now] — eligible=False; laterRenewal=False; schedule=repeat later clock [BILL-EXPIRY-0023] | Critical | Untested |
| 24 | `BILL-EXPIRY-0024` | Worker quét hết hạn gói hội viên (`SubscriptionExpiry`) [SQL fixture=ACTIVE EndDate one tick after now] — eligible=False; laterRenewal=False; schedule=host restart after commit [BILL-EXPIRY-0024] | Critical | Untested |
| 25 | `BILL-EXPIRY-0025` | Worker quét hết hạn gói hội viên (`SubscriptionExpiry`) [SQL fixture=ACTIVE EndDate one tick after now] — eligible=False; laterRenewal=False; schedule=cancel before save [BILL-EXPIRY-0025] | Critical | Untested |
| 26 | `BILL-EXPIRY-0026` | Worker quét hết hạn gói hội viên (`SubscriptionExpiry`) [SQL fixture=ACTIVE EndDate one tick after now] — eligible=False; laterRenewal=False; schedule=SQL save failure [BILL-EXPIRY-0026] | Critical | Untested |
| 27 | `BILL-EXPIRY-0027` | Worker quét hết hạn gói hội viên (`SubscriptionExpiry`) [SQL fixture=ACTIVE EndDate one tick after now] — eligible=False; laterRenewal=False; schedule=two workers start together [BILL-EXPIRY-0027] | Critical | Untested |
| 28 | `BILL-EXPIRY-0028` | Worker quét hết hạn gói hội viên (`SubscriptionExpiry`) [SQL fixture=ACTIVE EndDate one tick after now] — eligible=False; laterRenewal=False; schedule=new renewal exists before scan [BILL-EXPIRY-0028] | Critical | Untested |
| 29 | `BILL-EXPIRY-0029` | Worker quét hết hạn gói hội viên (`SubscriptionExpiry`) [SQL fixture=ACTIVE EndDate one tick after now] — eligible=False; laterRenewal=False; schedule=renewal added after scan prefetch [BILL-EXPIRY-0029] | Critical | Untested |
| 30 | `BILL-EXPIRY-0030` | Worker quét hết hạn gói hội viên (`SubscriptionExpiry`) [SQL fixture=ACTIVE EndDate one tick after now] — eligible=False; laterRenewal=False; schedule=drain next batch after 50-row limit [BILL-EXPIRY-0030] | Critical | Untested |
| 31 | `BILL-EXPIRY-0031` | Worker quét hết hạn gói hội viên (`SubscriptionExpiry`) [SQL fixture=EXPIRED status and past EndDate] — eligible=False; laterRenewal=False; schedule=single first scan [BILL-EXPIRY-0031] | Critical | Untested |
| 32 | `BILL-EXPIRY-0032` | Worker quét hết hạn gói hội viên (`SubscriptionExpiry`) [SQL fixture=EXPIRED status and past EndDate] — eligible=False; laterRenewal=False; schedule=repeat same clock [BILL-EXPIRY-0032] | Critical | Untested |
| 33 | `BILL-EXPIRY-0033` | Worker quét hết hạn gói hội viên (`SubscriptionExpiry`) [SQL fixture=EXPIRED status and past EndDate] — eligible=False; laterRenewal=False; schedule=repeat later clock [BILL-EXPIRY-0033] | Critical | Untested |
| 34 | `BILL-EXPIRY-0034` | Worker quét hết hạn gói hội viên (`SubscriptionExpiry`) [SQL fixture=EXPIRED status and past EndDate] — eligible=False; laterRenewal=False; schedule=host restart after commit [BILL-EXPIRY-0034] | Critical | Untested |
| 35 | `BILL-EXPIRY-0035` | Worker quét hết hạn gói hội viên (`SubscriptionExpiry`) [SQL fixture=EXPIRED status and past EndDate] — eligible=False; laterRenewal=False; schedule=cancel before save [BILL-EXPIRY-0035] | Critical | Untested |
| 36 | `BILL-EXPIRY-0036` | Worker quét hết hạn gói hội viên (`SubscriptionExpiry`) [SQL fixture=EXPIRED status and past EndDate] — eligible=False; laterRenewal=False; schedule=SQL save failure [BILL-EXPIRY-0036] | Critical | Untested |
| 37 | `BILL-EXPIRY-0037` | Worker quét hết hạn gói hội viên (`SubscriptionExpiry`) [SQL fixture=EXPIRED status and past EndDate] — eligible=False; laterRenewal=False; schedule=two workers start together [BILL-EXPIRY-0037] | Critical | Untested |
| 38 | `BILL-EXPIRY-0038` | Worker quét hết hạn gói hội viên (`SubscriptionExpiry`) [SQL fixture=EXPIRED status and past EndDate] — eligible=False; laterRenewal=False; schedule=new renewal exists before scan [BILL-EXPIRY-0038] | Critical | Untested |
| 39 | `BILL-EXPIRY-0039` | Worker quét hết hạn gói hội viên (`SubscriptionExpiry`) [SQL fixture=EXPIRED status and past EndDate] — eligible=False; laterRenewal=False; schedule=renewal added after scan prefetch [BILL-EXPIRY-0039] | Critical | Untested |
| 40 | `BILL-EXPIRY-0040` | Worker quét hết hạn gói hội viên (`SubscriptionExpiry`) [SQL fixture=EXPIRED status and past EndDate] — eligible=False; laterRenewal=False; schedule=drain next batch after 50-row limit [BILL-EXPIRY-0040] | Critical | Untested |
| 41 | `BILL-EXPIRY-0041` | Worker quét hết hạn gói hội viên (`SubscriptionExpiry`) [SQL fixture=ACTIVE expired with existing marker] — eligible=False; laterRenewal=False; schedule=single first scan [BILL-EXPIRY-0041] | Critical | Untested |
| 42 | `BILL-EXPIRY-0042` | Worker quét hết hạn gói hội viên (`SubscriptionExpiry`) [SQL fixture=ACTIVE expired with existing marker] — eligible=False; laterRenewal=False; schedule=repeat same clock [BILL-EXPIRY-0042] | Critical | Untested |
| 43 | `BILL-EXPIRY-0043` | Worker quét hết hạn gói hội viên (`SubscriptionExpiry`) [SQL fixture=ACTIVE expired with existing marker] — eligible=False; laterRenewal=False; schedule=repeat later clock [BILL-EXPIRY-0043] | Critical | Untested |
| 44 | `BILL-EXPIRY-0044` | Worker quét hết hạn gói hội viên (`SubscriptionExpiry`) [SQL fixture=ACTIVE expired with existing marker] — eligible=False; laterRenewal=False; schedule=host restart after commit [BILL-EXPIRY-0044] | Critical | Untested |
| 45 | `BILL-EXPIRY-0045` | Worker quét hết hạn gói hội viên (`SubscriptionExpiry`) [SQL fixture=ACTIVE expired with existing marker] — eligible=False; laterRenewal=False; schedule=cancel before save [BILL-EXPIRY-0045] | Critical | Untested |
| 46 | `BILL-EXPIRY-0046` | Worker quét hết hạn gói hội viên (`SubscriptionExpiry`) [SQL fixture=ACTIVE expired with existing marker] — eligible=False; laterRenewal=False; schedule=SQL save failure [BILL-EXPIRY-0046] | Critical | Untested |
| 47 | `BILL-EXPIRY-0047` | Worker quét hết hạn gói hội viên (`SubscriptionExpiry`) [SQL fixture=ACTIVE expired with existing marker] — eligible=False; laterRenewal=False; schedule=two workers start together [BILL-EXPIRY-0047] | Critical | Untested |
| 48 | `BILL-EXPIRY-0048` | Worker quét hết hạn gói hội viên (`SubscriptionExpiry`) [SQL fixture=ACTIVE expired with existing marker] — eligible=False; laterRenewal=False; schedule=new renewal exists before scan [BILL-EXPIRY-0048] | Critical | Untested |
| 49 | `BILL-EXPIRY-0049` | Worker quét hết hạn gói hội viên (`SubscriptionExpiry`) [SQL fixture=ACTIVE expired with existing marker] — eligible=False; laterRenewal=False; schedule=renewal added after scan prefetch [BILL-EXPIRY-0049] | Critical | Untested |
| 50 | `BILL-EXPIRY-0050` | Worker quét hết hạn gói hội viên (`SubscriptionExpiry`) [SQL fixture=ACTIVE expired with existing marker] — eligible=False; laterRenewal=False; schedule=drain next batch after 50-row limit [BILL-EXPIRY-0050] | Critical | Untested |
| 51 | `BILL-EXPIRY-0051` | Worker quét hết hạn gói hội viên (`SubscriptionExpiry`) [SQL fixture=expired record plus later active renewal] — eligible=True; laterRenewal=True; schedule=single first scan [BILL-EXPIRY-0051] | Critical | Untested |
| 52 | `BILL-EXPIRY-0052` | Worker quét hết hạn gói hội viên (`SubscriptionExpiry`) [SQL fixture=expired record plus later active renewal] — eligible=True; laterRenewal=True; schedule=repeat same clock [BILL-EXPIRY-0052] | Critical | Untested |
| 53 | `BILL-EXPIRY-0053` | Worker quét hết hạn gói hội viên (`SubscriptionExpiry`) [SQL fixture=expired record plus later active renewal] — eligible=True; laterRenewal=True; schedule=repeat later clock [BILL-EXPIRY-0053] | Critical | Untested |
| 54 | `BILL-EXPIRY-0054` | Worker quét hết hạn gói hội viên (`SubscriptionExpiry`) [SQL fixture=expired record plus later active renewal] — eligible=True; laterRenewal=True; schedule=host restart after commit [BILL-EXPIRY-0054] | Critical | Untested |
| 55 | `BILL-EXPIRY-0055` | Worker quét hết hạn gói hội viên (`SubscriptionExpiry`) [SQL fixture=expired record plus later active renewal] — eligible=True; laterRenewal=True; schedule=cancel before save [BILL-EXPIRY-0055] | Critical | Untested |
| 56 | `BILL-EXPIRY-0056` | Worker quét hết hạn gói hội viên (`SubscriptionExpiry`) [SQL fixture=expired record plus later active renewal] — eligible=True; laterRenewal=True; schedule=SQL save failure [BILL-EXPIRY-0056] | Critical | Untested |
| 57 | `BILL-EXPIRY-0057` | Worker quét hết hạn gói hội viên (`SubscriptionExpiry`) [SQL fixture=expired record plus later active renewal] — eligible=True; laterRenewal=True; schedule=two workers start together [BILL-EXPIRY-0057] | Critical | Untested |
| 58 | `BILL-EXPIRY-0058` | Worker quét hết hạn gói hội viên (`SubscriptionExpiry`) [SQL fixture=expired record plus later active renewal] — eligible=True; laterRenewal=True; schedule=new renewal exists before scan [BILL-EXPIRY-0058] | Critical | Untested |
| 59 | `BILL-EXPIRY-0059` | Worker quét hết hạn gói hội viên (`SubscriptionExpiry`) [SQL fixture=expired record plus later active renewal] — eligible=True; laterRenewal=True; schedule=renewal added after scan prefetch [BILL-EXPIRY-0059] | Critical | Untested |
| 60 | `BILL-EXPIRY-0060` | Worker quét hết hạn gói hội viên (`SubscriptionExpiry`) [SQL fixture=expired record plus later active renewal] — eligible=True; laterRenewal=True; schedule=drain next batch after 50-row limit [BILL-EXPIRY-0060] | Critical | Untested |
| 61 | `BILL-EXPIRY-0061` | Worker quét hết hạn gói hội viên (`SubscriptionExpiry`) [SQL fixture=two expired subscriptions for same user] — eligible=True; laterRenewal=False; schedule=single first scan [BILL-EXPIRY-0061] | Critical | Untested |
| 62 | `BILL-EXPIRY-0062` | Worker quét hết hạn gói hội viên (`SubscriptionExpiry`) [SQL fixture=two expired subscriptions for same user] — eligible=True; laterRenewal=False; schedule=repeat same clock [BILL-EXPIRY-0062] | Critical | Untested |
| 63 | `BILL-EXPIRY-0063` | Worker quét hết hạn gói hội viên (`SubscriptionExpiry`) [SQL fixture=two expired subscriptions for same user] — eligible=True; laterRenewal=False; schedule=repeat later clock [BILL-EXPIRY-0063] | Critical | Untested |
| 64 | `BILL-EXPIRY-0064` | Worker quét hết hạn gói hội viên (`SubscriptionExpiry`) [SQL fixture=two expired subscriptions for same user] — eligible=True; laterRenewal=False; schedule=host restart after commit [BILL-EXPIRY-0064] | Critical | Untested |
| 65 | `BILL-EXPIRY-0065` | Worker quét hết hạn gói hội viên (`SubscriptionExpiry`) [SQL fixture=two expired subscriptions for same user] — eligible=True; laterRenewal=False; schedule=cancel before save [BILL-EXPIRY-0065] | Critical | Untested |
| 66 | `BILL-EXPIRY-0066` | Worker quét hết hạn gói hội viên (`SubscriptionExpiry`) [SQL fixture=two expired subscriptions for same user] — eligible=True; laterRenewal=False; schedule=SQL save failure [BILL-EXPIRY-0066] | Critical | Untested |
| 67 | `BILL-EXPIRY-0067` | Worker quét hết hạn gói hội viên (`SubscriptionExpiry`) [SQL fixture=two expired subscriptions for same user] — eligible=True; laterRenewal=False; schedule=two workers start together [BILL-EXPIRY-0067] | Critical | Untested |
| 68 | `BILL-EXPIRY-0068` | Worker quét hết hạn gói hội viên (`SubscriptionExpiry`) [SQL fixture=two expired subscriptions for same user] — eligible=True; laterRenewal=False; schedule=new renewal exists before scan [BILL-EXPIRY-0068] | Critical | Untested |
| 69 | `BILL-EXPIRY-0069` | Worker quét hết hạn gói hội viên (`SubscriptionExpiry`) [SQL fixture=two expired subscriptions for same user] — eligible=True; laterRenewal=False; schedule=renewal added after scan prefetch [BILL-EXPIRY-0069] | Critical | Untested |
| 70 | `BILL-EXPIRY-0070` | Worker quét hết hạn gói hội viên (`SubscriptionExpiry`) [SQL fixture=two expired subscriptions for same user] — eligible=True; laterRenewal=False; schedule=drain next batch after 50-row limit [BILL-EXPIRY-0070] | Critical | Untested |
| 71 | `BILL-EXPIRY-0071` | Worker quét hết hạn gói hội viên (`SubscriptionExpiry`) [SQL fixture=51 expired subscriptions for one user] — eligible=True; laterRenewal=False; schedule=single first scan [BILL-EXPIRY-0071] | Critical | Untested |
| 72 | `BILL-EXPIRY-0072` | Worker quét hết hạn gói hội viên (`SubscriptionExpiry`) [SQL fixture=51 expired subscriptions for one user] — eligible=True; laterRenewal=False; schedule=repeat same clock [BILL-EXPIRY-0072] | Critical | Untested |
| 73 | `BILL-EXPIRY-0073` | Worker quét hết hạn gói hội viên (`SubscriptionExpiry`) [SQL fixture=51 expired subscriptions for one user] — eligible=True; laterRenewal=False; schedule=repeat later clock [BILL-EXPIRY-0073] | Critical | Untested |
| 74 | `BILL-EXPIRY-0074` | Worker quét hết hạn gói hội viên (`SubscriptionExpiry`) [SQL fixture=51 expired subscriptions for one user] — eligible=True; laterRenewal=False; schedule=host restart after commit [BILL-EXPIRY-0074] | Critical | Untested |
| 75 | `BILL-EXPIRY-0075` | Worker quét hết hạn gói hội viên (`SubscriptionExpiry`) [SQL fixture=51 expired subscriptions for one user] — eligible=True; laterRenewal=False; schedule=cancel before save [BILL-EXPIRY-0075] | Critical | Untested |
| 76 | `BILL-EXPIRY-0076` | Worker quét hết hạn gói hội viên (`SubscriptionExpiry`) [SQL fixture=51 expired subscriptions for one user] — eligible=True; laterRenewal=False; schedule=SQL save failure [BILL-EXPIRY-0076] | Critical | Untested |
| 77 | `BILL-EXPIRY-0077` | Worker quét hết hạn gói hội viên (`SubscriptionExpiry`) [SQL fixture=51 expired subscriptions for one user] — eligible=True; laterRenewal=False; schedule=two workers start together [BILL-EXPIRY-0077] | Critical | Untested |
| 78 | `BILL-EXPIRY-0078` | Worker quét hết hạn gói hội viên (`SubscriptionExpiry`) [SQL fixture=51 expired subscriptions for one user] — eligible=True; laterRenewal=False; schedule=new renewal exists before scan [BILL-EXPIRY-0078] | Critical | Untested |
| 79 | `BILL-EXPIRY-0079` | Worker quét hết hạn gói hội viên (`SubscriptionExpiry`) [SQL fixture=51 expired subscriptions for one user] — eligible=True; laterRenewal=False; schedule=renewal added after scan prefetch [BILL-EXPIRY-0079] | Critical | Untested |
| 80 | `BILL-EXPIRY-0080` | Worker quét hết hạn gói hội viên (`SubscriptionExpiry`) [SQL fixture=51 expired subscriptions for one user] — eligible=True; laterRenewal=False; schedule=drain next batch after 50-row limit [BILL-EXPIRY-0080] | Critical | Untested |
| 81 | `BILL-EXPIRY-0081` | Worker quét hết hạn gói hội viên (`SubscriptionExpiry`) [SQL fixture=51 expired subscriptions across users] — eligible=True; laterRenewal=False; schedule=single first scan [BILL-EXPIRY-0081] | Critical | Untested |
| 82 | `BILL-EXPIRY-0082` | Worker quét hết hạn gói hội viên (`SubscriptionExpiry`) [SQL fixture=51 expired subscriptions across users] — eligible=True; laterRenewal=False; schedule=repeat same clock [BILL-EXPIRY-0082] | Critical | Untested |
| 83 | `BILL-EXPIRY-0083` | Worker quét hết hạn gói hội viên (`SubscriptionExpiry`) [SQL fixture=51 expired subscriptions across users] — eligible=True; laterRenewal=False; schedule=repeat later clock [BILL-EXPIRY-0083] | Critical | Untested |
| 84 | `BILL-EXPIRY-0084` | Worker quét hết hạn gói hội viên (`SubscriptionExpiry`) [SQL fixture=51 expired subscriptions across users] — eligible=True; laterRenewal=False; schedule=host restart after commit [BILL-EXPIRY-0084] | Critical | Untested |
| 85 | `BILL-EXPIRY-0085` | Worker quét hết hạn gói hội viên (`SubscriptionExpiry`) [SQL fixture=51 expired subscriptions across users] — eligible=True; laterRenewal=False; schedule=cancel before save [BILL-EXPIRY-0085] | Critical | Untested |
| 86 | `BILL-EXPIRY-0086` | Worker quét hết hạn gói hội viên (`SubscriptionExpiry`) [SQL fixture=51 expired subscriptions across users] — eligible=True; laterRenewal=False; schedule=SQL save failure [BILL-EXPIRY-0086] | Critical | Untested |
| 87 | `BILL-EXPIRY-0087` | Worker quét hết hạn gói hội viên (`SubscriptionExpiry`) [SQL fixture=51 expired subscriptions across users] — eligible=True; laterRenewal=False; schedule=two workers start together [BILL-EXPIRY-0087] | Critical | Untested |
| 88 | `BILL-EXPIRY-0088` | Worker quét hết hạn gói hội viên (`SubscriptionExpiry`) [SQL fixture=51 expired subscriptions across users] — eligible=True; laterRenewal=False; schedule=new renewal exists before scan [BILL-EXPIRY-0088] | Critical | Untested |
| 89 | `BILL-EXPIRY-0089` | Worker quét hết hạn gói hội viên (`SubscriptionExpiry`) [SQL fixture=51 expired subscriptions across users] — eligible=True; laterRenewal=False; schedule=renewal added after scan prefetch [BILL-EXPIRY-0089] | Critical | Untested |
| 90 | `BILL-EXPIRY-0090` | Worker quét hết hạn gói hội viên (`SubscriptionExpiry`) [SQL fixture=51 expired subscriptions across users] — eligible=True; laterRenewal=False; schedule=drain next batch after 50-row limit [BILL-EXPIRY-0090] | Critical | Untested |
| 91 | `BILL-EXPIRY-0091` | Worker quét hết hạn gói hội viên (`SubscriptionExpiry`) [SQL fixture=expired subscription without subscriber contact] — eligible=True; laterRenewal=False; schedule=single first scan [BILL-EXPIRY-0091] | Critical | Untested |
| 92 | `BILL-EXPIRY-0092` | Worker quét hết hạn gói hội viên (`SubscriptionExpiry`) [SQL fixture=expired subscription without subscriber contact] — eligible=True; laterRenewal=False; schedule=repeat same clock [BILL-EXPIRY-0092] | Critical | Untested |
| 93 | `BILL-EXPIRY-0093` | Worker quét hết hạn gói hội viên (`SubscriptionExpiry`) [SQL fixture=expired subscription without subscriber contact] — eligible=True; laterRenewal=False; schedule=repeat later clock [BILL-EXPIRY-0093] | Critical | Untested |
| 94 | `BILL-EXPIRY-0094` | Worker quét hết hạn gói hội viên (`SubscriptionExpiry`) [SQL fixture=expired subscription without subscriber contact] — eligible=True; laterRenewal=False; schedule=host restart after commit [BILL-EXPIRY-0094] | Critical | Untested |
| 95 | `BILL-EXPIRY-0095` | Worker quét hết hạn gói hội viên (`SubscriptionExpiry`) [SQL fixture=expired subscription without subscriber contact] — eligible=True; laterRenewal=False; schedule=cancel before save [BILL-EXPIRY-0095] | Critical | Untested |
| 96 | `BILL-EXPIRY-0096` | Worker quét hết hạn gói hội viên (`SubscriptionExpiry`) [SQL fixture=expired subscription without subscriber contact] — eligible=True; laterRenewal=False; schedule=SQL save failure [BILL-EXPIRY-0096] | Critical | Untested |
| 97 | `BILL-EXPIRY-0097` | Worker quét hết hạn gói hội viên (`SubscriptionExpiry`) [SQL fixture=expired subscription without subscriber contact] — eligible=True; laterRenewal=False; schedule=two workers start together [BILL-EXPIRY-0097] | Critical | Untested |
| 98 | `BILL-EXPIRY-0098` | Worker quét hết hạn gói hội viên (`SubscriptionExpiry`) [SQL fixture=expired subscription without subscriber contact] — eligible=True; laterRenewal=False; schedule=new renewal exists before scan [BILL-EXPIRY-0098] | Critical | Untested |
| 99 | `BILL-EXPIRY-0099` | Worker quét hết hạn gói hội viên (`SubscriptionExpiry`) [SQL fixture=expired subscription without subscriber contact] — eligible=True; laterRenewal=False; schedule=renewal added after scan prefetch [BILL-EXPIRY-0099] | Critical | Untested |
| 100 | `BILL-EXPIRY-0100` | Worker quét hết hạn gói hội viên (`SubscriptionExpiry`) [SQL fixture=expired subscription without subscriber contact] — eligible=True; laterRenewal=False; schedule=drain next batch after 50-row limit [BILL-EXPIRY-0100] | Critical | Untested |

## Chi tiết test case (đủ 14 phần tử)

### 1. BILL-EXPIRY-0001 — Worker quét hết hạn gói hội viên (`SubscriptionExpiry`) [SQL fixture=ACTIVE EndDate one tick before now] — eligible=True; laterRenewal=False; schedule=single first scan [BILL-EXPIRY-0001]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 1 |
| 2 | **ID/Mã kiểm thử** | BILL-EXPIRY-0001 |
| 3 | **Tên kiểm thử** | Worker quét hết hạn gói hội viên (`SubscriptionExpiry`) [SQL fixture=ACTIVE EndDate one tick before now] — eligible=True; laterRenewal=False; schedule=single first scan [BILL-EXPIRY-0001] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Subscription expiration worker' khi 'Time/state fixture × worker recovery schedule' bằng dữ liệu 'eligible=True; laterRenewal=False; schedule=single first scan'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Billing; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Frozen utcNow; SQL fixture=ACTIVE EndDate one tick before now |
| 6 | **Các bước thực hiện** | 1) Khởi tạo service/worker/importer hoặc message harness theo trạng thái ở Môi trường kiểm thử; ghi lại số dòng, marker, cache key và queue trước thao tác. 2) Cấu hình RabbitMQ, clock, source database hoặc marker theo case; ghi message/table count ban đầu. 3) Thực hiện chính xác: Call ProcessExpiredSubscriptionsAsync or run worker harness; assert status, marker, outbox payload, emitted count and transaction state. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: SQL fixture=ACTIVE EndDate one tick before now — eligible=True; laterRenewal=False; schedule=single first scan]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture: Frozen utcNow; SQL fixture=ACTIVE EndDate one tick before now; case input: eligible=True; laterRenewal=False; schedule=single first scan; request data/action: Call ProcessExpiredSubscriptionsAsync or run worker harness; assert status, marker, outbox payload, emitted count and transaction state |
| 8 | **Kết quả mong đợi** | Xác nhận phản hồi HTTP và trạng thái giao dịch khớp chính xác hợp đồng nguồn. Đối chiếu subscription state, marker, expired event/outbox và số item xử lý; không expire user đã được gia hạn mới hơn. Xác nhận external service call count và payment/outbox effects đúng theo Expected; không để lộ service key/PAN/CVV. Expected theo source/acceptance: Set Status=EXPIRED and insert one marker plus one subscription.expired outbox event atomically [Đối chiếu cho biến thể: SQL fixture=ACTIVE EndDate one tick before now — eligible=True; laterRenewal=False; schedule=single first scan] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: SubscriptionExpirationService.ProcessExpiredSubscriptionsAsync; SubscriptionExpirationWorker. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 2. BILL-EXPIRY-0002 — Worker quét hết hạn gói hội viên (`SubscriptionExpiry`) [SQL fixture=ACTIVE EndDate one tick before now] — eligible=True; laterRenewal=False; schedule=repeat same clock [BILL-EXPIRY-0002]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 2 |
| 2 | **ID/Mã kiểm thử** | BILL-EXPIRY-0002 |
| 3 | **Tên kiểm thử** | Worker quét hết hạn gói hội viên (`SubscriptionExpiry`) [SQL fixture=ACTIVE EndDate one tick before now] — eligible=True; laterRenewal=False; schedule=repeat same clock [BILL-EXPIRY-0002] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Subscription expiration worker' khi 'Time/state fixture × worker recovery schedule' bằng dữ liệu 'eligible=True; laterRenewal=False; schedule=repeat same clock'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Billing; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Frozen utcNow; SQL fixture=ACTIVE EndDate one tick before now |
| 6 | **Các bước thực hiện** | 1) Khởi tạo service/worker/importer hoặc message harness theo trạng thái ở Môi trường kiểm thử; ghi lại số dòng, marker, cache key và queue trước thao tác. 2) Cấu hình RabbitMQ, clock, source database hoặc marker theo case; ghi message/table count ban đầu. 3) Thực hiện chính xác: Call ProcessExpiredSubscriptionsAsync or run worker harness; assert status, marker, outbox payload, emitted count and transaction state. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: SQL fixture=ACTIVE EndDate one tick before now — eligible=True; laterRenewal=False; schedule=repeat same clock]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture: Frozen utcNow; SQL fixture=ACTIVE EndDate one tick before now; case input: eligible=True; laterRenewal=False; schedule=repeat same clock; request data/action: Call ProcessExpiredSubscriptionsAsync or run worker harness; assert status, marker, outbox payload, emitted count and transaction state |
| 8 | **Kết quả mong đợi** | Xác nhận đúng kết quả worker/service; nếu không có HTTP response, ghi exception/retry/ACK. Đối chiếu subscription state, marker, expired event/outbox và số item xử lý; không expire user đã được gia hạn mới hơn. Xác nhận external service call count và payment/outbox effects đúng theo Expected; không để lộ service key/PAN/CVV. Expected theo source/acceptance: First committed scan creates marker and at most one user event; repeated scan emits 0 for already marked records [Đối chiếu cho biến thể: SQL fixture=ACTIVE EndDate one tick before now — eligible=True; laterRenewal=False; schedule=repeat same clock] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: SubscriptionExpirationService.ProcessExpiredSubscriptionsAsync; SubscriptionExpirationWorker. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 3. BILL-EXPIRY-0003 — Worker quét hết hạn gói hội viên (`SubscriptionExpiry`) [SQL fixture=ACTIVE EndDate one tick before now] — eligible=True; laterRenewal=False; schedule=repeat later clock [BILL-EXPIRY-0003]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 3 |
| 2 | **ID/Mã kiểm thử** | BILL-EXPIRY-0003 |
| 3 | **Tên kiểm thử** | Worker quét hết hạn gói hội viên (`SubscriptionExpiry`) [SQL fixture=ACTIVE EndDate one tick before now] — eligible=True; laterRenewal=False; schedule=repeat later clock [BILL-EXPIRY-0003] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Subscription expiration worker' khi 'Time/state fixture × worker recovery schedule' bằng dữ liệu 'eligible=True; laterRenewal=False; schedule=repeat later clock'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Billing; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Frozen utcNow; SQL fixture=ACTIVE EndDate one tick before now |
| 6 | **Các bước thực hiện** | 1) Khởi tạo service/worker/importer hoặc message harness theo trạng thái ở Môi trường kiểm thử; ghi lại số dòng, marker, cache key và queue trước thao tác. 2) Cấu hình RabbitMQ, clock, source database hoặc marker theo case; ghi message/table count ban đầu. 3) Thực hiện chính xác: Call ProcessExpiredSubscriptionsAsync or run worker harness; assert status, marker, outbox payload, emitted count and transaction state. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: SQL fixture=ACTIVE EndDate one tick before now — eligible=True; laterRenewal=False; schedule=repeat later clock]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture: Frozen utcNow; SQL fixture=ACTIVE EndDate one tick before now; case input: eligible=True; laterRenewal=False; schedule=repeat later clock; request data/action: Call ProcessExpiredSubscriptionsAsync or run worker harness; assert status, marker, outbox payload, emitted count and transaction state |
| 8 | **Kết quả mong đợi** | Xác nhận đúng kết quả worker/service; nếu không có HTTP response, ghi exception/retry/ACK. Đối chiếu subscription state, marker, expired event/outbox và số item xử lý; không expire user đã được gia hạn mới hơn. Xác nhận external service call count và payment/outbox effects đúng theo Expected; không để lộ service key/PAN/CVV. Expected theo source/acceptance: First committed scan creates marker and at most one user event; repeated scan emits 0 for already marked records [Đối chiếu cho biến thể: SQL fixture=ACTIVE EndDate one tick before now — eligible=True; laterRenewal=False; schedule=repeat later clock] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: SubscriptionExpirationService.ProcessExpiredSubscriptionsAsync; SubscriptionExpirationWorker. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 4. BILL-EXPIRY-0004 — Worker quét hết hạn gói hội viên (`SubscriptionExpiry`) [SQL fixture=ACTIVE EndDate one tick before now] — eligible=True; laterRenewal=False; schedule=host restart after commit [BILL-EXPIRY-0004]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 4 |
| 2 | **ID/Mã kiểm thử** | BILL-EXPIRY-0004 |
| 3 | **Tên kiểm thử** | Worker quét hết hạn gói hội viên (`SubscriptionExpiry`) [SQL fixture=ACTIVE EndDate one tick before now] — eligible=True; laterRenewal=False; schedule=host restart after commit [BILL-EXPIRY-0004] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Subscription expiration worker' khi 'Time/state fixture × worker recovery schedule' bằng dữ liệu 'eligible=True; laterRenewal=False; schedule=host restart after commit'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Billing; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Frozen utcNow; SQL fixture=ACTIVE EndDate one tick before now |
| 6 | **Các bước thực hiện** | 1) Khởi tạo service/worker/importer hoặc message harness theo trạng thái ở Môi trường kiểm thử; ghi lại số dòng, marker, cache key và queue trước thao tác. 2) Cấu hình RabbitMQ, clock, source database hoặc marker theo case; ghi message/table count ban đầu. 3) Thực hiện chính xác: Call ProcessExpiredSubscriptionsAsync or run worker harness; assert status, marker, outbox payload, emitted count and transaction state. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: SQL fixture=ACTIVE EndDate one tick before now — eligible=True; laterRenewal=False; schedule=host restart after commit]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture: Frozen utcNow; SQL fixture=ACTIVE EndDate one tick before now; case input: eligible=True; laterRenewal=False; schedule=host restart after commit; request data/action: Call ProcessExpiredSubscriptionsAsync or run worker harness; assert status, marker, outbox payload, emitted count and transaction state |
| 8 | **Kết quả mong đợi** | Xác nhận phản hồi HTTP và trạng thái giao dịch khớp chính xác hợp đồng nguồn. Đối chiếu subscription state, marker, expired event/outbox và số item xử lý; không expire user đã được gia hạn mới hơn. Xác nhận external service call count và payment/outbox effects đúng theo Expected; không để lộ service key/PAN/CVV. Expected theo source/acceptance: Set Status=EXPIRED and insert one marker plus one subscription.expired outbox event atomically [Đối chiếu cho biến thể: SQL fixture=ACTIVE EndDate one tick before now — eligible=True; laterRenewal=False; schedule=host restart after commit] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: SubscriptionExpirationService.ProcessExpiredSubscriptionsAsync; SubscriptionExpirationWorker. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 5. BILL-EXPIRY-0005 — Worker quét hết hạn gói hội viên (`SubscriptionExpiry`) [SQL fixture=ACTIVE EndDate one tick before now] — eligible=True; laterRenewal=False; schedule=cancel before save [BILL-EXPIRY-0005]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 5 |
| 2 | **ID/Mã kiểm thử** | BILL-EXPIRY-0005 |
| 3 | **Tên kiểm thử** | Worker quét hết hạn gói hội viên (`SubscriptionExpiry`) [SQL fixture=ACTIVE EndDate one tick before now] — eligible=True; laterRenewal=False; schedule=cancel before save [BILL-EXPIRY-0005] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Subscription expiration worker' khi 'Time/state fixture × worker recovery schedule' bằng dữ liệu 'eligible=True; laterRenewal=False; schedule=cancel before save'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Billing; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Frozen utcNow; SQL fixture=ACTIVE EndDate one tick before now |
| 6 | **Các bước thực hiện** | 1) Khởi tạo service/worker/importer hoặc message harness theo trạng thái ở Môi trường kiểm thử; ghi lại số dòng, marker, cache key và queue trước thao tác. 2) Cấu hình RabbitMQ, clock, source database hoặc marker theo case; ghi message/table count ban đầu. 3) Thực hiện chính xác: Call ProcessExpiredSubscriptionsAsync or run worker harness; assert status, marker, outbox payload, emitted count and transaction state. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: SQL fixture=ACTIVE EndDate one tick before now — eligible=True; laterRenewal=False; schedule=cancel before save]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture: Frozen utcNow; SQL fixture=ACTIVE EndDate one tick before now; case input: eligible=True; laterRenewal=False; schedule=cancel before save; request data/action: Call ProcessExpiredSubscriptionsAsync or run worker harness; assert status, marker, outbox payload, emitted count and transaction state |
| 8 | **Kết quả mong đợi** | Xác nhận phản hồi HTTP và trạng thái giao dịch khớp chính xác hợp đồng nguồn. Đối chiếu subscription state, marker, expired event/outbox và số item xử lý; không expire user đã được gia hạn mới hơn. Xác nhận external service call count và payment/outbox effects đúng theo Expected; không để lộ service key/PAN/CVV. Expected theo source/acceptance: Transaction/save failure does not leave a partial EXPIRED status, marker, or expiration outbox event [Đối chiếu cho biến thể: SQL fixture=ACTIVE EndDate one tick before now — eligible=True; laterRenewal=False; schedule=cancel before save] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: SubscriptionExpirationService.ProcessExpiredSubscriptionsAsync; SubscriptionExpirationWorker. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 6. BILL-EXPIRY-0006 — Worker quét hết hạn gói hội viên (`SubscriptionExpiry`) [SQL fixture=ACTIVE EndDate one tick before now] — eligible=True; laterRenewal=False; schedule=SQL save failure [BILL-EXPIRY-0006]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 6 |
| 2 | **ID/Mã kiểm thử** | BILL-EXPIRY-0006 |
| 3 | **Tên kiểm thử** | Worker quét hết hạn gói hội viên (`SubscriptionExpiry`) [SQL fixture=ACTIVE EndDate one tick before now] — eligible=True; laterRenewal=False; schedule=SQL save failure [BILL-EXPIRY-0006] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Subscription expiration worker' khi 'Time/state fixture × worker recovery schedule' bằng dữ liệu 'eligible=True; laterRenewal=False; schedule=SQL save failure'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Billing; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Frozen utcNow; SQL fixture=ACTIVE EndDate one tick before now |
| 6 | **Các bước thực hiện** | 1) Khởi tạo service/worker/importer hoặc message harness theo trạng thái ở Môi trường kiểm thử; ghi lại số dòng, marker, cache key và queue trước thao tác. 2) Cấu hình RabbitMQ, clock, source database hoặc marker theo case; ghi message/table count ban đầu. 3) Thực hiện chính xác: Call ProcessExpiredSubscriptionsAsync or run worker harness; assert status, marker, outbox payload, emitted count and transaction state. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: SQL fixture=ACTIVE EndDate one tick before now — eligible=True; laterRenewal=False; schedule=SQL save failure]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture: Frozen utcNow; SQL fixture=ACTIVE EndDate one tick before now; case input: eligible=True; laterRenewal=False; schedule=SQL save failure; request data/action: Call ProcessExpiredSubscriptionsAsync or run worker harness; assert status, marker, outbox payload, emitted count and transaction state |
| 8 | **Kết quả mong đợi** | Xác nhận phản hồi HTTP và trạng thái giao dịch khớp chính xác hợp đồng nguồn. Đối chiếu subscription state, marker, expired event/outbox và số item xử lý; không expire user đã được gia hạn mới hơn. Xác nhận external service call count và payment/outbox effects đúng theo Expected; không để lộ service key/PAN/CVV. Expected theo source/acceptance: Transaction/save failure does not leave a partial EXPIRED status, marker, or expiration outbox event [Đối chiếu cho biến thể: SQL fixture=ACTIVE EndDate one tick before now — eligible=True; laterRenewal=False; schedule=SQL save failure] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: SubscriptionExpirationService.ProcessExpiredSubscriptionsAsync; SubscriptionExpirationWorker. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 7. BILL-EXPIRY-0007 — Worker quét hết hạn gói hội viên (`SubscriptionExpiry`) [SQL fixture=ACTIVE EndDate one tick before now] — eligible=True; laterRenewal=False; schedule=two workers start together [BILL-EXPIRY-0007]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 7 |
| 2 | **ID/Mã kiểm thử** | BILL-EXPIRY-0007 |
| 3 | **Tên kiểm thử** | Worker quét hết hạn gói hội viên (`SubscriptionExpiry`) [SQL fixture=ACTIVE EndDate one tick before now] — eligible=True; laterRenewal=False; schedule=two workers start together [BILL-EXPIRY-0007] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Subscription expiration worker' khi 'Time/state fixture × worker recovery schedule' bằng dữ liệu 'eligible=True; laterRenewal=False; schedule=two workers start together'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Billing; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Frozen utcNow; SQL fixture=ACTIVE EndDate one tick before now |
| 6 | **Các bước thực hiện** | 1) Khởi tạo service/worker/importer hoặc message harness theo trạng thái ở Môi trường kiểm thử; ghi lại số dòng, marker, cache key và queue trước thao tác. 2) Cấu hình RabbitMQ, clock, source database hoặc marker theo case; ghi message/table count ban đầu. 3) Thực hiện chính xác: Call ProcessExpiredSubscriptionsAsync or run worker harness; assert status, marker, outbox payload, emitted count and transaction state. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: SQL fixture=ACTIVE EndDate one tick before now — eligible=True; laterRenewal=False; schedule=two workers start together]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture: Frozen utcNow; SQL fixture=ACTIVE EndDate one tick before now; case input: eligible=True; laterRenewal=False; schedule=two workers start together; request data/action: Call ProcessExpiredSubscriptionsAsync or run worker harness; assert status, marker, outbox payload, emitted count and transaction state |
| 8 | **Kết quả mong đợi** | Xác nhận phản hồi HTTP và trạng thái giao dịch khớp chính xác hợp đồng nguồn. Đối chiếu subscription state, marker, expired event/outbox và số item xử lý; không expire user đã được gia hạn mới hơn. Xác nhận external service call count và payment/outbox effects đúng theo Expected; không để lộ service key/PAN/CVV. Expected theo source/acceptance: No duplicate marker/event under concurrent processing; renewal race is detected or serialized; report unique-key race if one worker fails [Đối chiếu cho biến thể: SQL fixture=ACTIVE EndDate one tick before now — eligible=True; laterRenewal=False; schedule=two workers start together] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: SubscriptionExpirationService.ProcessExpiredSubscriptionsAsync; SubscriptionExpirationWorker. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 8. BILL-EXPIRY-0008 — Worker quét hết hạn gói hội viên (`SubscriptionExpiry`) [SQL fixture=ACTIVE EndDate one tick before now] — eligible=True; laterRenewal=False; schedule=new renewal exists before scan [BILL-EXPIRY-0008]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 8 |
| 2 | **ID/Mã kiểm thử** | BILL-EXPIRY-0008 |
| 3 | **Tên kiểm thử** | Worker quét hết hạn gói hội viên (`SubscriptionExpiry`) [SQL fixture=ACTIVE EndDate one tick before now] — eligible=True; laterRenewal=False; schedule=new renewal exists before scan [BILL-EXPIRY-0008] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Subscription expiration worker' khi 'Time/state fixture × worker recovery schedule' bằng dữ liệu 'eligible=True; laterRenewal=False; schedule=new renewal exists before scan'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Billing; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Frozen utcNow; SQL fixture=ACTIVE EndDate one tick before now |
| 6 | **Các bước thực hiện** | 1) Khởi tạo service/worker/importer hoặc message harness theo trạng thái ở Môi trường kiểm thử; ghi lại số dòng, marker, cache key và queue trước thao tác. 2) Cấu hình RabbitMQ, clock, source database hoặc marker theo case; ghi message/table count ban đầu. 3) Thực hiện chính xác: Call ProcessExpiredSubscriptionsAsync or run worker harness; assert status, marker, outbox payload, emitted count and transaction state. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: SQL fixture=ACTIVE EndDate one tick before now — eligible=True; laterRenewal=False; schedule=new renewal exists before scan]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture: Frozen utcNow; SQL fixture=ACTIVE EndDate one tick before now; case input: eligible=True; laterRenewal=False; schedule=new renewal exists before scan; request data/action: Call ProcessExpiredSubscriptionsAsync or run worker harness; assert status, marker, outbox payload, emitted count and transaction state |
| 8 | **Kết quả mong đợi** | Xác nhận phản hồi HTTP và trạng thái giao dịch khớp chính xác hợp đồng nguồn. Đối chiếu subscription state, marker, expired event/outbox và số item xử lý; không expire user đã được gia hạn mới hơn. Xác nhận external service call count và payment/outbox effects đúng theo Expected; không để lộ service key/PAN/CVV. Expected theo source/acceptance: Set Status=EXPIRED and insert one marker plus one subscription.expired outbox event atomically [Đối chiếu cho biến thể: SQL fixture=ACTIVE EndDate one tick before now — eligible=True; laterRenewal=False; schedule=new renewal exists before scan] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: SubscriptionExpirationService.ProcessExpiredSubscriptionsAsync; SubscriptionExpirationWorker. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 9. BILL-EXPIRY-0009 — Worker quét hết hạn gói hội viên (`SubscriptionExpiry`) [SQL fixture=ACTIVE EndDate one tick before now] — eligible=True; laterRenewal=False; schedule=renewal added after scan prefetch [BILL-EXPIRY-0009]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 9 |
| 2 | **ID/Mã kiểm thử** | BILL-EXPIRY-0009 |
| 3 | **Tên kiểm thử** | Worker quét hết hạn gói hội viên (`SubscriptionExpiry`) [SQL fixture=ACTIVE EndDate one tick before now] — eligible=True; laterRenewal=False; schedule=renewal added after scan prefetch [BILL-EXPIRY-0009] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Subscription expiration worker' khi 'Time/state fixture × worker recovery schedule' bằng dữ liệu 'eligible=True; laterRenewal=False; schedule=renewal added after scan prefetch'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Billing; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Frozen utcNow; SQL fixture=ACTIVE EndDate one tick before now |
| 6 | **Các bước thực hiện** | 1) Khởi tạo service/worker/importer hoặc message harness theo trạng thái ở Môi trường kiểm thử; ghi lại số dòng, marker, cache key và queue trước thao tác. 2) Cấu hình RabbitMQ, clock, source database hoặc marker theo case; ghi message/table count ban đầu. 3) Thực hiện chính xác: Call ProcessExpiredSubscriptionsAsync or run worker harness; assert status, marker, outbox payload, emitted count and transaction state. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: SQL fixture=ACTIVE EndDate one tick before now — eligible=True; laterRenewal=False; schedule=renewal added after scan prefetch]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture: Frozen utcNow; SQL fixture=ACTIVE EndDate one tick before now; case input: eligible=True; laterRenewal=False; schedule=renewal added after scan prefetch; request data/action: Call ProcessExpiredSubscriptionsAsync or run worker harness; assert status, marker, outbox payload, emitted count and transaction state |
| 8 | **Kết quả mong đợi** | Xác nhận phản hồi HTTP và trạng thái giao dịch khớp chính xác hợp đồng nguồn. Đối chiếu subscription state, marker, expired event/outbox và số item xử lý; không expire user đã được gia hạn mới hơn. Xác nhận external service call count và payment/outbox effects đúng theo Expected; không để lộ service key/PAN/CVV. Expected theo source/acceptance: No duplicate marker/event under concurrent processing; renewal race is detected or serialized; report unique-key race if one worker fails [Đối chiếu cho biến thể: SQL fixture=ACTIVE EndDate one tick before now — eligible=True; laterRenewal=False; schedule=renewal added after scan prefetch] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: SubscriptionExpirationService.ProcessExpiredSubscriptionsAsync; SubscriptionExpirationWorker. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 10. BILL-EXPIRY-0010 — Worker quét hết hạn gói hội viên (`SubscriptionExpiry`) [SQL fixture=ACTIVE EndDate one tick before now] — eligible=True; laterRenewal=False; schedule=drain next batch after 50-row limit [BILL-EXPIRY-0010]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 10 |
| 2 | **ID/Mã kiểm thử** | BILL-EXPIRY-0010 |
| 3 | **Tên kiểm thử** | Worker quét hết hạn gói hội viên (`SubscriptionExpiry`) [SQL fixture=ACTIVE EndDate one tick before now] — eligible=True; laterRenewal=False; schedule=drain next batch after 50-row limit [BILL-EXPIRY-0010] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Subscription expiration worker' khi 'Time/state fixture × worker recovery schedule' bằng dữ liệu 'eligible=True; laterRenewal=False; schedule=drain next batch after 50-row limit'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Billing; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Frozen utcNow; SQL fixture=ACTIVE EndDate one tick before now |
| 6 | **Các bước thực hiện** | 1) Khởi tạo service/worker/importer hoặc message harness theo trạng thái ở Môi trường kiểm thử; ghi lại số dòng, marker, cache key và queue trước thao tác. 2) Cấu hình RabbitMQ, clock, source database hoặc marker theo case; ghi message/table count ban đầu. 3) Thực hiện chính xác: Call ProcessExpiredSubscriptionsAsync or run worker harness; assert status, marker, outbox payload, emitted count and transaction state. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: SQL fixture=ACTIVE EndDate one tick before now — eligible=True; laterRenewal=False; schedule=drain next batch after 50-row limit]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture: Frozen utcNow; SQL fixture=ACTIVE EndDate one tick before now; case input: eligible=True; laterRenewal=False; schedule=drain next batch after 50-row limit; request data/action: Call ProcessExpiredSubscriptionsAsync or run worker harness; assert status, marker, outbox payload, emitted count and transaction state |
| 8 | **Kết quả mong đợi** | Xác nhận phản hồi HTTP và trạng thái giao dịch khớp chính xác hợp đồng nguồn. Đối chiếu subscription state, marker, expired event/outbox và số item xử lý; không expire user đã được gia hạn mới hơn. Xác nhận external service call count và payment/outbox effects đúng theo Expected; không để lộ service key/PAN/CVV. Expected theo source/acceptance: Process no more than 50 eligible rows per invocation; next invocation processes remaining rows without event duplication [Đối chiếu cho biến thể: SQL fixture=ACTIVE EndDate one tick before now — eligible=True; laterRenewal=False; schedule=drain next batch after 50-row limit] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: SubscriptionExpirationService.ProcessExpiredSubscriptionsAsync; SubscriptionExpirationWorker. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 11. BILL-EXPIRY-0011 — Worker quét hết hạn gói hội viên (`SubscriptionExpiry`) [SQL fixture=ACTIVE EndDate exactly now] — eligible=True; laterRenewal=False; schedule=single first scan [BILL-EXPIRY-0011]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 11 |
| 2 | **ID/Mã kiểm thử** | BILL-EXPIRY-0011 |
| 3 | **Tên kiểm thử** | Worker quét hết hạn gói hội viên (`SubscriptionExpiry`) [SQL fixture=ACTIVE EndDate exactly now] — eligible=True; laterRenewal=False; schedule=single first scan [BILL-EXPIRY-0011] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Subscription expiration worker' khi 'Time/state fixture × worker recovery schedule' bằng dữ liệu 'eligible=True; laterRenewal=False; schedule=single first scan'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Billing; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Frozen utcNow; SQL fixture=ACTIVE EndDate exactly now |
| 6 | **Các bước thực hiện** | 1) Khởi tạo service/worker/importer hoặc message harness theo trạng thái ở Môi trường kiểm thử; ghi lại số dòng, marker, cache key và queue trước thao tác. 2) Cấu hình RabbitMQ, clock, source database hoặc marker theo case; ghi message/table count ban đầu. 3) Thực hiện chính xác: Call ProcessExpiredSubscriptionsAsync or run worker harness; assert status, marker, outbox payload, emitted count and transaction state. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: SQL fixture=ACTIVE EndDate exactly now — eligible=True; laterRenewal=False; schedule=single first scan]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture: Frozen utcNow; SQL fixture=ACTIVE EndDate exactly now; case input: eligible=True; laterRenewal=False; schedule=single first scan; request data/action: Call ProcessExpiredSubscriptionsAsync or run worker harness; assert status, marker, outbox payload, emitted count and transaction state |
| 8 | **Kết quả mong đợi** | Xác nhận phản hồi HTTP và trạng thái giao dịch khớp chính xác hợp đồng nguồn. Đối chiếu subscription state, marker, expired event/outbox và số item xử lý; không expire user đã được gia hạn mới hơn. Xác nhận external service call count và payment/outbox effects đúng theo Expected; không để lộ service key/PAN/CVV. Expected theo source/acceptance: Set Status=EXPIRED and insert one marker plus one subscription.expired outbox event atomically [Đối chiếu cho biến thể: SQL fixture=ACTIVE EndDate exactly now — eligible=True; laterRenewal=False; schedule=single first scan] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: SubscriptionExpirationService.ProcessExpiredSubscriptionsAsync; SubscriptionExpirationWorker. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 12. BILL-EXPIRY-0012 — Worker quét hết hạn gói hội viên (`SubscriptionExpiry`) [SQL fixture=ACTIVE EndDate exactly now] — eligible=True; laterRenewal=False; schedule=repeat same clock [BILL-EXPIRY-0012]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 12 |
| 2 | **ID/Mã kiểm thử** | BILL-EXPIRY-0012 |
| 3 | **Tên kiểm thử** | Worker quét hết hạn gói hội viên (`SubscriptionExpiry`) [SQL fixture=ACTIVE EndDate exactly now] — eligible=True; laterRenewal=False; schedule=repeat same clock [BILL-EXPIRY-0012] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Subscription expiration worker' khi 'Time/state fixture × worker recovery schedule' bằng dữ liệu 'eligible=True; laterRenewal=False; schedule=repeat same clock'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Billing; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Frozen utcNow; SQL fixture=ACTIVE EndDate exactly now |
| 6 | **Các bước thực hiện** | 1) Khởi tạo service/worker/importer hoặc message harness theo trạng thái ở Môi trường kiểm thử; ghi lại số dòng, marker, cache key và queue trước thao tác. 2) Cấu hình RabbitMQ, clock, source database hoặc marker theo case; ghi message/table count ban đầu. 3) Thực hiện chính xác: Call ProcessExpiredSubscriptionsAsync or run worker harness; assert status, marker, outbox payload, emitted count and transaction state. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: SQL fixture=ACTIVE EndDate exactly now — eligible=True; laterRenewal=False; schedule=repeat same clock]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture: Frozen utcNow; SQL fixture=ACTIVE EndDate exactly now; case input: eligible=True; laterRenewal=False; schedule=repeat same clock; request data/action: Call ProcessExpiredSubscriptionsAsync or run worker harness; assert status, marker, outbox payload, emitted count and transaction state |
| 8 | **Kết quả mong đợi** | Xác nhận đúng kết quả worker/service; nếu không có HTTP response, ghi exception/retry/ACK. Đối chiếu subscription state, marker, expired event/outbox và số item xử lý; không expire user đã được gia hạn mới hơn. Xác nhận external service call count và payment/outbox effects đúng theo Expected; không để lộ service key/PAN/CVV. Expected theo source/acceptance: First committed scan creates marker and at most one user event; repeated scan emits 0 for already marked records [Đối chiếu cho biến thể: SQL fixture=ACTIVE EndDate exactly now — eligible=True; laterRenewal=False; schedule=repeat same clock] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: SubscriptionExpirationService.ProcessExpiredSubscriptionsAsync; SubscriptionExpirationWorker. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 13. BILL-EXPIRY-0013 — Worker quét hết hạn gói hội viên (`SubscriptionExpiry`) [SQL fixture=ACTIVE EndDate exactly now] — eligible=True; laterRenewal=False; schedule=repeat later clock [BILL-EXPIRY-0013]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 13 |
| 2 | **ID/Mã kiểm thử** | BILL-EXPIRY-0013 |
| 3 | **Tên kiểm thử** | Worker quét hết hạn gói hội viên (`SubscriptionExpiry`) [SQL fixture=ACTIVE EndDate exactly now] — eligible=True; laterRenewal=False; schedule=repeat later clock [BILL-EXPIRY-0013] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Subscription expiration worker' khi 'Time/state fixture × worker recovery schedule' bằng dữ liệu 'eligible=True; laterRenewal=False; schedule=repeat later clock'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Billing; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Frozen utcNow; SQL fixture=ACTIVE EndDate exactly now |
| 6 | **Các bước thực hiện** | 1) Khởi tạo service/worker/importer hoặc message harness theo trạng thái ở Môi trường kiểm thử; ghi lại số dòng, marker, cache key và queue trước thao tác. 2) Cấu hình RabbitMQ, clock, source database hoặc marker theo case; ghi message/table count ban đầu. 3) Thực hiện chính xác: Call ProcessExpiredSubscriptionsAsync or run worker harness; assert status, marker, outbox payload, emitted count and transaction state. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: SQL fixture=ACTIVE EndDate exactly now — eligible=True; laterRenewal=False; schedule=repeat later clock]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture: Frozen utcNow; SQL fixture=ACTIVE EndDate exactly now; case input: eligible=True; laterRenewal=False; schedule=repeat later clock; request data/action: Call ProcessExpiredSubscriptionsAsync or run worker harness; assert status, marker, outbox payload, emitted count and transaction state |
| 8 | **Kết quả mong đợi** | Xác nhận đúng kết quả worker/service; nếu không có HTTP response, ghi exception/retry/ACK. Đối chiếu subscription state, marker, expired event/outbox và số item xử lý; không expire user đã được gia hạn mới hơn. Xác nhận external service call count và payment/outbox effects đúng theo Expected; không để lộ service key/PAN/CVV. Expected theo source/acceptance: First committed scan creates marker and at most one user event; repeated scan emits 0 for already marked records [Đối chiếu cho biến thể: SQL fixture=ACTIVE EndDate exactly now — eligible=True; laterRenewal=False; schedule=repeat later clock] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: SubscriptionExpirationService.ProcessExpiredSubscriptionsAsync; SubscriptionExpirationWorker. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 14. BILL-EXPIRY-0014 — Worker quét hết hạn gói hội viên (`SubscriptionExpiry`) [SQL fixture=ACTIVE EndDate exactly now] — eligible=True; laterRenewal=False; schedule=host restart after commit [BILL-EXPIRY-0014]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 14 |
| 2 | **ID/Mã kiểm thử** | BILL-EXPIRY-0014 |
| 3 | **Tên kiểm thử** | Worker quét hết hạn gói hội viên (`SubscriptionExpiry`) [SQL fixture=ACTIVE EndDate exactly now] — eligible=True; laterRenewal=False; schedule=host restart after commit [BILL-EXPIRY-0014] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Subscription expiration worker' khi 'Time/state fixture × worker recovery schedule' bằng dữ liệu 'eligible=True; laterRenewal=False; schedule=host restart after commit'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Billing; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Frozen utcNow; SQL fixture=ACTIVE EndDate exactly now |
| 6 | **Các bước thực hiện** | 1) Khởi tạo service/worker/importer hoặc message harness theo trạng thái ở Môi trường kiểm thử; ghi lại số dòng, marker, cache key và queue trước thao tác. 2) Cấu hình RabbitMQ, clock, source database hoặc marker theo case; ghi message/table count ban đầu. 3) Thực hiện chính xác: Call ProcessExpiredSubscriptionsAsync or run worker harness; assert status, marker, outbox payload, emitted count and transaction state. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: SQL fixture=ACTIVE EndDate exactly now — eligible=True; laterRenewal=False; schedule=host restart after commit]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture: Frozen utcNow; SQL fixture=ACTIVE EndDate exactly now; case input: eligible=True; laterRenewal=False; schedule=host restart after commit; request data/action: Call ProcessExpiredSubscriptionsAsync or run worker harness; assert status, marker, outbox payload, emitted count and transaction state |
| 8 | **Kết quả mong đợi** | Xác nhận phản hồi HTTP và trạng thái giao dịch khớp chính xác hợp đồng nguồn. Đối chiếu subscription state, marker, expired event/outbox và số item xử lý; không expire user đã được gia hạn mới hơn. Xác nhận external service call count và payment/outbox effects đúng theo Expected; không để lộ service key/PAN/CVV. Expected theo source/acceptance: Set Status=EXPIRED and insert one marker plus one subscription.expired outbox event atomically [Đối chiếu cho biến thể: SQL fixture=ACTIVE EndDate exactly now — eligible=True; laterRenewal=False; schedule=host restart after commit] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: SubscriptionExpirationService.ProcessExpiredSubscriptionsAsync; SubscriptionExpirationWorker. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 15. BILL-EXPIRY-0015 — Worker quét hết hạn gói hội viên (`SubscriptionExpiry`) [SQL fixture=ACTIVE EndDate exactly now] — eligible=True; laterRenewal=False; schedule=cancel before save [BILL-EXPIRY-0015]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 15 |
| 2 | **ID/Mã kiểm thử** | BILL-EXPIRY-0015 |
| 3 | **Tên kiểm thử** | Worker quét hết hạn gói hội viên (`SubscriptionExpiry`) [SQL fixture=ACTIVE EndDate exactly now] — eligible=True; laterRenewal=False; schedule=cancel before save [BILL-EXPIRY-0015] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Subscription expiration worker' khi 'Time/state fixture × worker recovery schedule' bằng dữ liệu 'eligible=True; laterRenewal=False; schedule=cancel before save'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Billing; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Frozen utcNow; SQL fixture=ACTIVE EndDate exactly now |
| 6 | **Các bước thực hiện** | 1) Khởi tạo service/worker/importer hoặc message harness theo trạng thái ở Môi trường kiểm thử; ghi lại số dòng, marker, cache key và queue trước thao tác. 2) Cấu hình RabbitMQ, clock, source database hoặc marker theo case; ghi message/table count ban đầu. 3) Thực hiện chính xác: Call ProcessExpiredSubscriptionsAsync or run worker harness; assert status, marker, outbox payload, emitted count and transaction state. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: SQL fixture=ACTIVE EndDate exactly now — eligible=True; laterRenewal=False; schedule=cancel before save]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture: Frozen utcNow; SQL fixture=ACTIVE EndDate exactly now; case input: eligible=True; laterRenewal=False; schedule=cancel before save; request data/action: Call ProcessExpiredSubscriptionsAsync or run worker harness; assert status, marker, outbox payload, emitted count and transaction state |
| 8 | **Kết quả mong đợi** | Xác nhận phản hồi HTTP và trạng thái giao dịch khớp chính xác hợp đồng nguồn. Đối chiếu subscription state, marker, expired event/outbox và số item xử lý; không expire user đã được gia hạn mới hơn. Xác nhận external service call count và payment/outbox effects đúng theo Expected; không để lộ service key/PAN/CVV. Expected theo source/acceptance: Transaction/save failure does not leave a partial EXPIRED status, marker, or expiration outbox event [Đối chiếu cho biến thể: SQL fixture=ACTIVE EndDate exactly now — eligible=True; laterRenewal=False; schedule=cancel before save] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: SubscriptionExpirationService.ProcessExpiredSubscriptionsAsync; SubscriptionExpirationWorker. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 16. BILL-EXPIRY-0016 — Worker quét hết hạn gói hội viên (`SubscriptionExpiry`) [SQL fixture=ACTIVE EndDate exactly now] — eligible=True; laterRenewal=False; schedule=SQL save failure [BILL-EXPIRY-0016]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 16 |
| 2 | **ID/Mã kiểm thử** | BILL-EXPIRY-0016 |
| 3 | **Tên kiểm thử** | Worker quét hết hạn gói hội viên (`SubscriptionExpiry`) [SQL fixture=ACTIVE EndDate exactly now] — eligible=True; laterRenewal=False; schedule=SQL save failure [BILL-EXPIRY-0016] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Subscription expiration worker' khi 'Time/state fixture × worker recovery schedule' bằng dữ liệu 'eligible=True; laterRenewal=False; schedule=SQL save failure'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Billing; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Frozen utcNow; SQL fixture=ACTIVE EndDate exactly now |
| 6 | **Các bước thực hiện** | 1) Khởi tạo service/worker/importer hoặc message harness theo trạng thái ở Môi trường kiểm thử; ghi lại số dòng, marker, cache key và queue trước thao tác. 2) Cấu hình RabbitMQ, clock, source database hoặc marker theo case; ghi message/table count ban đầu. 3) Thực hiện chính xác: Call ProcessExpiredSubscriptionsAsync or run worker harness; assert status, marker, outbox payload, emitted count and transaction state. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: SQL fixture=ACTIVE EndDate exactly now — eligible=True; laterRenewal=False; schedule=SQL save failure]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture: Frozen utcNow; SQL fixture=ACTIVE EndDate exactly now; case input: eligible=True; laterRenewal=False; schedule=SQL save failure; request data/action: Call ProcessExpiredSubscriptionsAsync or run worker harness; assert status, marker, outbox payload, emitted count and transaction state |
| 8 | **Kết quả mong đợi** | Xác nhận phản hồi HTTP và trạng thái giao dịch khớp chính xác hợp đồng nguồn. Đối chiếu subscription state, marker, expired event/outbox và số item xử lý; không expire user đã được gia hạn mới hơn. Xác nhận external service call count và payment/outbox effects đúng theo Expected; không để lộ service key/PAN/CVV. Expected theo source/acceptance: Transaction/save failure does not leave a partial EXPIRED status, marker, or expiration outbox event [Đối chiếu cho biến thể: SQL fixture=ACTIVE EndDate exactly now — eligible=True; laterRenewal=False; schedule=SQL save failure] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: SubscriptionExpirationService.ProcessExpiredSubscriptionsAsync; SubscriptionExpirationWorker. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 17. BILL-EXPIRY-0017 — Worker quét hết hạn gói hội viên (`SubscriptionExpiry`) [SQL fixture=ACTIVE EndDate exactly now] — eligible=True; laterRenewal=False; schedule=two workers start together [BILL-EXPIRY-0017]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 17 |
| 2 | **ID/Mã kiểm thử** | BILL-EXPIRY-0017 |
| 3 | **Tên kiểm thử** | Worker quét hết hạn gói hội viên (`SubscriptionExpiry`) [SQL fixture=ACTIVE EndDate exactly now] — eligible=True; laterRenewal=False; schedule=two workers start together [BILL-EXPIRY-0017] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Subscription expiration worker' khi 'Time/state fixture × worker recovery schedule' bằng dữ liệu 'eligible=True; laterRenewal=False; schedule=two workers start together'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Billing; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Frozen utcNow; SQL fixture=ACTIVE EndDate exactly now |
| 6 | **Các bước thực hiện** | 1) Khởi tạo service/worker/importer hoặc message harness theo trạng thái ở Môi trường kiểm thử; ghi lại số dòng, marker, cache key và queue trước thao tác. 2) Cấu hình RabbitMQ, clock, source database hoặc marker theo case; ghi message/table count ban đầu. 3) Thực hiện chính xác: Call ProcessExpiredSubscriptionsAsync or run worker harness; assert status, marker, outbox payload, emitted count and transaction state. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: SQL fixture=ACTIVE EndDate exactly now — eligible=True; laterRenewal=False; schedule=two workers start together]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture: Frozen utcNow; SQL fixture=ACTIVE EndDate exactly now; case input: eligible=True; laterRenewal=False; schedule=two workers start together; request data/action: Call ProcessExpiredSubscriptionsAsync or run worker harness; assert status, marker, outbox payload, emitted count and transaction state |
| 8 | **Kết quả mong đợi** | Xác nhận phản hồi HTTP và trạng thái giao dịch khớp chính xác hợp đồng nguồn. Đối chiếu subscription state, marker, expired event/outbox và số item xử lý; không expire user đã được gia hạn mới hơn. Xác nhận external service call count và payment/outbox effects đúng theo Expected; không để lộ service key/PAN/CVV. Expected theo source/acceptance: No duplicate marker/event under concurrent processing; renewal race is detected or serialized; report unique-key race if one worker fails [Đối chiếu cho biến thể: SQL fixture=ACTIVE EndDate exactly now — eligible=True; laterRenewal=False; schedule=two workers start together] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: SubscriptionExpirationService.ProcessExpiredSubscriptionsAsync; SubscriptionExpirationWorker. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 18. BILL-EXPIRY-0018 — Worker quét hết hạn gói hội viên (`SubscriptionExpiry`) [SQL fixture=ACTIVE EndDate exactly now] — eligible=True; laterRenewal=False; schedule=new renewal exists before scan [BILL-EXPIRY-0018]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 18 |
| 2 | **ID/Mã kiểm thử** | BILL-EXPIRY-0018 |
| 3 | **Tên kiểm thử** | Worker quét hết hạn gói hội viên (`SubscriptionExpiry`) [SQL fixture=ACTIVE EndDate exactly now] — eligible=True; laterRenewal=False; schedule=new renewal exists before scan [BILL-EXPIRY-0018] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Subscription expiration worker' khi 'Time/state fixture × worker recovery schedule' bằng dữ liệu 'eligible=True; laterRenewal=False; schedule=new renewal exists before scan'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Billing; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Frozen utcNow; SQL fixture=ACTIVE EndDate exactly now |
| 6 | **Các bước thực hiện** | 1) Khởi tạo service/worker/importer hoặc message harness theo trạng thái ở Môi trường kiểm thử; ghi lại số dòng, marker, cache key và queue trước thao tác. 2) Cấu hình RabbitMQ, clock, source database hoặc marker theo case; ghi message/table count ban đầu. 3) Thực hiện chính xác: Call ProcessExpiredSubscriptionsAsync or run worker harness; assert status, marker, outbox payload, emitted count and transaction state. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: SQL fixture=ACTIVE EndDate exactly now — eligible=True; laterRenewal=False; schedule=new renewal exists before scan]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture: Frozen utcNow; SQL fixture=ACTIVE EndDate exactly now; case input: eligible=True; laterRenewal=False; schedule=new renewal exists before scan; request data/action: Call ProcessExpiredSubscriptionsAsync or run worker harness; assert status, marker, outbox payload, emitted count and transaction state |
| 8 | **Kết quả mong đợi** | Xác nhận phản hồi HTTP và trạng thái giao dịch khớp chính xác hợp đồng nguồn. Đối chiếu subscription state, marker, expired event/outbox và số item xử lý; không expire user đã được gia hạn mới hơn. Xác nhận external service call count và payment/outbox effects đúng theo Expected; không để lộ service key/PAN/CVV. Expected theo source/acceptance: Set Status=EXPIRED and insert one marker plus one subscription.expired outbox event atomically [Đối chiếu cho biến thể: SQL fixture=ACTIVE EndDate exactly now — eligible=True; laterRenewal=False; schedule=new renewal exists before scan] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: SubscriptionExpirationService.ProcessExpiredSubscriptionsAsync; SubscriptionExpirationWorker. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 19. BILL-EXPIRY-0019 — Worker quét hết hạn gói hội viên (`SubscriptionExpiry`) [SQL fixture=ACTIVE EndDate exactly now] — eligible=True; laterRenewal=False; schedule=renewal added after scan prefetch [BILL-EXPIRY-0019]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 19 |
| 2 | **ID/Mã kiểm thử** | BILL-EXPIRY-0019 |
| 3 | **Tên kiểm thử** | Worker quét hết hạn gói hội viên (`SubscriptionExpiry`) [SQL fixture=ACTIVE EndDate exactly now] — eligible=True; laterRenewal=False; schedule=renewal added after scan prefetch [BILL-EXPIRY-0019] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Subscription expiration worker' khi 'Time/state fixture × worker recovery schedule' bằng dữ liệu 'eligible=True; laterRenewal=False; schedule=renewal added after scan prefetch'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Billing; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Frozen utcNow; SQL fixture=ACTIVE EndDate exactly now |
| 6 | **Các bước thực hiện** | 1) Khởi tạo service/worker/importer hoặc message harness theo trạng thái ở Môi trường kiểm thử; ghi lại số dòng, marker, cache key và queue trước thao tác. 2) Cấu hình RabbitMQ, clock, source database hoặc marker theo case; ghi message/table count ban đầu. 3) Thực hiện chính xác: Call ProcessExpiredSubscriptionsAsync or run worker harness; assert status, marker, outbox payload, emitted count and transaction state. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: SQL fixture=ACTIVE EndDate exactly now — eligible=True; laterRenewal=False; schedule=renewal added after scan prefetch]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture: Frozen utcNow; SQL fixture=ACTIVE EndDate exactly now; case input: eligible=True; laterRenewal=False; schedule=renewal added after scan prefetch; request data/action: Call ProcessExpiredSubscriptionsAsync or run worker harness; assert status, marker, outbox payload, emitted count and transaction state |
| 8 | **Kết quả mong đợi** | Xác nhận phản hồi HTTP và trạng thái giao dịch khớp chính xác hợp đồng nguồn. Đối chiếu subscription state, marker, expired event/outbox và số item xử lý; không expire user đã được gia hạn mới hơn. Xác nhận external service call count và payment/outbox effects đúng theo Expected; không để lộ service key/PAN/CVV. Expected theo source/acceptance: No duplicate marker/event under concurrent processing; renewal race is detected or serialized; report unique-key race if one worker fails [Đối chiếu cho biến thể: SQL fixture=ACTIVE EndDate exactly now — eligible=True; laterRenewal=False; schedule=renewal added after scan prefetch] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: SubscriptionExpirationService.ProcessExpiredSubscriptionsAsync; SubscriptionExpirationWorker. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 20. BILL-EXPIRY-0020 — Worker quét hết hạn gói hội viên (`SubscriptionExpiry`) [SQL fixture=ACTIVE EndDate exactly now] — eligible=True; laterRenewal=False; schedule=drain next batch after 50-row limit [BILL-EXPIRY-0020]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 20 |
| 2 | **ID/Mã kiểm thử** | BILL-EXPIRY-0020 |
| 3 | **Tên kiểm thử** | Worker quét hết hạn gói hội viên (`SubscriptionExpiry`) [SQL fixture=ACTIVE EndDate exactly now] — eligible=True; laterRenewal=False; schedule=drain next batch after 50-row limit [BILL-EXPIRY-0020] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Subscription expiration worker' khi 'Time/state fixture × worker recovery schedule' bằng dữ liệu 'eligible=True; laterRenewal=False; schedule=drain next batch after 50-row limit'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Billing; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Frozen utcNow; SQL fixture=ACTIVE EndDate exactly now |
| 6 | **Các bước thực hiện** | 1) Khởi tạo service/worker/importer hoặc message harness theo trạng thái ở Môi trường kiểm thử; ghi lại số dòng, marker, cache key và queue trước thao tác. 2) Cấu hình RabbitMQ, clock, source database hoặc marker theo case; ghi message/table count ban đầu. 3) Thực hiện chính xác: Call ProcessExpiredSubscriptionsAsync or run worker harness; assert status, marker, outbox payload, emitted count and transaction state. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: SQL fixture=ACTIVE EndDate exactly now — eligible=True; laterRenewal=False; schedule=drain next batch after 50-row limit]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture: Frozen utcNow; SQL fixture=ACTIVE EndDate exactly now; case input: eligible=True; laterRenewal=False; schedule=drain next batch after 50-row limit; request data/action: Call ProcessExpiredSubscriptionsAsync or run worker harness; assert status, marker, outbox payload, emitted count and transaction state |
| 8 | **Kết quả mong đợi** | Xác nhận phản hồi HTTP và trạng thái giao dịch khớp chính xác hợp đồng nguồn. Đối chiếu subscription state, marker, expired event/outbox và số item xử lý; không expire user đã được gia hạn mới hơn. Xác nhận external service call count và payment/outbox effects đúng theo Expected; không để lộ service key/PAN/CVV. Expected theo source/acceptance: Process no more than 50 eligible rows per invocation; next invocation processes remaining rows without event duplication [Đối chiếu cho biến thể: SQL fixture=ACTIVE EndDate exactly now — eligible=True; laterRenewal=False; schedule=drain next batch after 50-row limit] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: SubscriptionExpirationService.ProcessExpiredSubscriptionsAsync; SubscriptionExpirationWorker. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 21. BILL-EXPIRY-0021 — Worker quét hết hạn gói hội viên (`SubscriptionExpiry`) [SQL fixture=ACTIVE EndDate one tick after now] — eligible=False; laterRenewal=False; schedule=single first scan [BILL-EXPIRY-0021]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 21 |
| 2 | **ID/Mã kiểm thử** | BILL-EXPIRY-0021 |
| 3 | **Tên kiểm thử** | Worker quét hết hạn gói hội viên (`SubscriptionExpiry`) [SQL fixture=ACTIVE EndDate one tick after now] — eligible=False; laterRenewal=False; schedule=single first scan [BILL-EXPIRY-0021] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Subscription expiration worker' khi 'Time/state fixture × worker recovery schedule' bằng dữ liệu 'eligible=False; laterRenewal=False; schedule=single first scan'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Billing; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Frozen utcNow; SQL fixture=ACTIVE EndDate one tick after now |
| 6 | **Các bước thực hiện** | 1) Khởi tạo service/worker/importer hoặc message harness theo trạng thái ở Môi trường kiểm thử; ghi lại số dòng, marker, cache key và queue trước thao tác. 2) Cấu hình RabbitMQ, clock, source database hoặc marker theo case; ghi message/table count ban đầu. 3) Thực hiện chính xác: Call ProcessExpiredSubscriptionsAsync or run worker harness; assert status, marker, outbox payload, emitted count and transaction state. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: SQL fixture=ACTIVE EndDate one tick after now — eligible=False; laterRenewal=False; schedule=single first scan]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture: Frozen utcNow; SQL fixture=ACTIVE EndDate one tick after now; case input: eligible=False; laterRenewal=False; schedule=single first scan; request data/action: Call ProcessExpiredSubscriptionsAsync or run worker harness; assert status, marker, outbox payload, emitted count and transaction state |
| 8 | **Kết quả mong đợi** | Xác nhận phản hồi HTTP và trạng thái giao dịch khớp chính xác hợp đồng nguồn. Đối chiếu subscription state, marker, expired event/outbox và số item xử lý; không expire user đã được gia hạn mới hơn. Xác nhận external service call count và payment/outbox effects đúng theo Expected; không để lộ service key/PAN/CVV. Expected theo source/acceptance: No status/marker/outbox changes; emitted count is 0 for this fixture [Đối chiếu cho biến thể: SQL fixture=ACTIVE EndDate one tick after now — eligible=False; laterRenewal=False; schedule=single first scan] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: SubscriptionExpirationService.ProcessExpiredSubscriptionsAsync; SubscriptionExpirationWorker. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 22. BILL-EXPIRY-0022 — Worker quét hết hạn gói hội viên (`SubscriptionExpiry`) [SQL fixture=ACTIVE EndDate one tick after now] — eligible=False; laterRenewal=False; schedule=repeat same clock [BILL-EXPIRY-0022]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 22 |
| 2 | **ID/Mã kiểm thử** | BILL-EXPIRY-0022 |
| 3 | **Tên kiểm thử** | Worker quét hết hạn gói hội viên (`SubscriptionExpiry`) [SQL fixture=ACTIVE EndDate one tick after now] — eligible=False; laterRenewal=False; schedule=repeat same clock [BILL-EXPIRY-0022] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Subscription expiration worker' khi 'Time/state fixture × worker recovery schedule' bằng dữ liệu 'eligible=False; laterRenewal=False; schedule=repeat same clock'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Billing; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Frozen utcNow; SQL fixture=ACTIVE EndDate one tick after now |
| 6 | **Các bước thực hiện** | 1) Khởi tạo service/worker/importer hoặc message harness theo trạng thái ở Môi trường kiểm thử; ghi lại số dòng, marker, cache key và queue trước thao tác. 2) Cấu hình RabbitMQ, clock, source database hoặc marker theo case; ghi message/table count ban đầu. 3) Thực hiện chính xác: Call ProcessExpiredSubscriptionsAsync or run worker harness; assert status, marker, outbox payload, emitted count and transaction state. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: SQL fixture=ACTIVE EndDate one tick after now — eligible=False; laterRenewal=False; schedule=repeat same clock]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture: Frozen utcNow; SQL fixture=ACTIVE EndDate one tick after now; case input: eligible=False; laterRenewal=False; schedule=repeat same clock; request data/action: Call ProcessExpiredSubscriptionsAsync or run worker harness; assert status, marker, outbox payload, emitted count and transaction state |
| 8 | **Kết quả mong đợi** | Xác nhận phản hồi HTTP và trạng thái giao dịch khớp chính xác hợp đồng nguồn. Đối chiếu subscription state, marker, expired event/outbox và số item xử lý; không expire user đã được gia hạn mới hơn. Xác nhận external service call count và payment/outbox effects đúng theo Expected; không để lộ service key/PAN/CVV. Expected theo source/acceptance: No status/marker/outbox changes; emitted count is 0 for this fixture [Đối chiếu cho biến thể: SQL fixture=ACTIVE EndDate one tick after now — eligible=False; laterRenewal=False; schedule=repeat same clock] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: SubscriptionExpirationService.ProcessExpiredSubscriptionsAsync; SubscriptionExpirationWorker. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 23. BILL-EXPIRY-0023 — Worker quét hết hạn gói hội viên (`SubscriptionExpiry`) [SQL fixture=ACTIVE EndDate one tick after now] — eligible=False; laterRenewal=False; schedule=repeat later clock [BILL-EXPIRY-0023]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 23 |
| 2 | **ID/Mã kiểm thử** | BILL-EXPIRY-0023 |
| 3 | **Tên kiểm thử** | Worker quét hết hạn gói hội viên (`SubscriptionExpiry`) [SQL fixture=ACTIVE EndDate one tick after now] — eligible=False; laterRenewal=False; schedule=repeat later clock [BILL-EXPIRY-0023] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Subscription expiration worker' khi 'Time/state fixture × worker recovery schedule' bằng dữ liệu 'eligible=False; laterRenewal=False; schedule=repeat later clock'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Billing; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Frozen utcNow; SQL fixture=ACTIVE EndDate one tick after now |
| 6 | **Các bước thực hiện** | 1) Khởi tạo service/worker/importer hoặc message harness theo trạng thái ở Môi trường kiểm thử; ghi lại số dòng, marker, cache key và queue trước thao tác. 2) Cấu hình RabbitMQ, clock, source database hoặc marker theo case; ghi message/table count ban đầu. 3) Thực hiện chính xác: Call ProcessExpiredSubscriptionsAsync or run worker harness; assert status, marker, outbox payload, emitted count and transaction state. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: SQL fixture=ACTIVE EndDate one tick after now — eligible=False; laterRenewal=False; schedule=repeat later clock]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture: Frozen utcNow; SQL fixture=ACTIVE EndDate one tick after now; case input: eligible=False; laterRenewal=False; schedule=repeat later clock; request data/action: Call ProcessExpiredSubscriptionsAsync or run worker harness; assert status, marker, outbox payload, emitted count and transaction state |
| 8 | **Kết quả mong đợi** | Xác nhận phản hồi HTTP và trạng thái giao dịch khớp chính xác hợp đồng nguồn. Đối chiếu subscription state, marker, expired event/outbox và số item xử lý; không expire user đã được gia hạn mới hơn. Xác nhận external service call count và payment/outbox effects đúng theo Expected; không để lộ service key/PAN/CVV. Expected theo source/acceptance: No status/marker/outbox changes; emitted count is 0 for this fixture [Đối chiếu cho biến thể: SQL fixture=ACTIVE EndDate one tick after now — eligible=False; laterRenewal=False; schedule=repeat later clock] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: SubscriptionExpirationService.ProcessExpiredSubscriptionsAsync; SubscriptionExpirationWorker. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 24. BILL-EXPIRY-0024 — Worker quét hết hạn gói hội viên (`SubscriptionExpiry`) [SQL fixture=ACTIVE EndDate one tick after now] — eligible=False; laterRenewal=False; schedule=host restart after commit [BILL-EXPIRY-0024]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 24 |
| 2 | **ID/Mã kiểm thử** | BILL-EXPIRY-0024 |
| 3 | **Tên kiểm thử** | Worker quét hết hạn gói hội viên (`SubscriptionExpiry`) [SQL fixture=ACTIVE EndDate one tick after now] — eligible=False; laterRenewal=False; schedule=host restart after commit [BILL-EXPIRY-0024] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Subscription expiration worker' khi 'Time/state fixture × worker recovery schedule' bằng dữ liệu 'eligible=False; laterRenewal=False; schedule=host restart after commit'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Billing; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Frozen utcNow; SQL fixture=ACTIVE EndDate one tick after now |
| 6 | **Các bước thực hiện** | 1) Khởi tạo service/worker/importer hoặc message harness theo trạng thái ở Môi trường kiểm thử; ghi lại số dòng, marker, cache key và queue trước thao tác. 2) Cấu hình RabbitMQ, clock, source database hoặc marker theo case; ghi message/table count ban đầu. 3) Thực hiện chính xác: Call ProcessExpiredSubscriptionsAsync or run worker harness; assert status, marker, outbox payload, emitted count and transaction state. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: SQL fixture=ACTIVE EndDate one tick after now — eligible=False; laterRenewal=False; schedule=host restart after commit]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture: Frozen utcNow; SQL fixture=ACTIVE EndDate one tick after now; case input: eligible=False; laterRenewal=False; schedule=host restart after commit; request data/action: Call ProcessExpiredSubscriptionsAsync or run worker harness; assert status, marker, outbox payload, emitted count and transaction state |
| 8 | **Kết quả mong đợi** | Xác nhận phản hồi HTTP và trạng thái giao dịch khớp chính xác hợp đồng nguồn. Đối chiếu subscription state, marker, expired event/outbox và số item xử lý; không expire user đã được gia hạn mới hơn. Xác nhận external service call count và payment/outbox effects đúng theo Expected; không để lộ service key/PAN/CVV. Expected theo source/acceptance: No status/marker/outbox changes; emitted count is 0 for this fixture [Đối chiếu cho biến thể: SQL fixture=ACTIVE EndDate one tick after now — eligible=False; laterRenewal=False; schedule=host restart after commit] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: SubscriptionExpirationService.ProcessExpiredSubscriptionsAsync; SubscriptionExpirationWorker. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 25. BILL-EXPIRY-0025 — Worker quét hết hạn gói hội viên (`SubscriptionExpiry`) [SQL fixture=ACTIVE EndDate one tick after now] — eligible=False; laterRenewal=False; schedule=cancel before save [BILL-EXPIRY-0025]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 25 |
| 2 | **ID/Mã kiểm thử** | BILL-EXPIRY-0025 |
| 3 | **Tên kiểm thử** | Worker quét hết hạn gói hội viên (`SubscriptionExpiry`) [SQL fixture=ACTIVE EndDate one tick after now] — eligible=False; laterRenewal=False; schedule=cancel before save [BILL-EXPIRY-0025] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Subscription expiration worker' khi 'Time/state fixture × worker recovery schedule' bằng dữ liệu 'eligible=False; laterRenewal=False; schedule=cancel before save'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Billing; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Frozen utcNow; SQL fixture=ACTIVE EndDate one tick after now |
| 6 | **Các bước thực hiện** | 1) Khởi tạo service/worker/importer hoặc message harness theo trạng thái ở Môi trường kiểm thử; ghi lại số dòng, marker, cache key và queue trước thao tác. 2) Cấu hình RabbitMQ, clock, source database hoặc marker theo case; ghi message/table count ban đầu. 3) Thực hiện chính xác: Call ProcessExpiredSubscriptionsAsync or run worker harness; assert status, marker, outbox payload, emitted count and transaction state. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: SQL fixture=ACTIVE EndDate one tick after now — eligible=False; laterRenewal=False; schedule=cancel before save]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture: Frozen utcNow; SQL fixture=ACTIVE EndDate one tick after now; case input: eligible=False; laterRenewal=False; schedule=cancel before save; request data/action: Call ProcessExpiredSubscriptionsAsync or run worker harness; assert status, marker, outbox payload, emitted count and transaction state |
| 8 | **Kết quả mong đợi** | Xác nhận phản hồi HTTP và trạng thái giao dịch khớp chính xác hợp đồng nguồn. Đối chiếu subscription state, marker, expired event/outbox và số item xử lý; không expire user đã được gia hạn mới hơn. Xác nhận external service call count và payment/outbox effects đúng theo Expected; không để lộ service key/PAN/CVV. Expected theo source/acceptance: No status/marker/outbox changes; emitted count is 0 for this fixture [Đối chiếu cho biến thể: SQL fixture=ACTIVE EndDate one tick after now — eligible=False; laterRenewal=False; schedule=cancel before save] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: SubscriptionExpirationService.ProcessExpiredSubscriptionsAsync; SubscriptionExpirationWorker. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 26. BILL-EXPIRY-0026 — Worker quét hết hạn gói hội viên (`SubscriptionExpiry`) [SQL fixture=ACTIVE EndDate one tick after now] — eligible=False; laterRenewal=False; schedule=SQL save failure [BILL-EXPIRY-0026]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 26 |
| 2 | **ID/Mã kiểm thử** | BILL-EXPIRY-0026 |
| 3 | **Tên kiểm thử** | Worker quét hết hạn gói hội viên (`SubscriptionExpiry`) [SQL fixture=ACTIVE EndDate one tick after now] — eligible=False; laterRenewal=False; schedule=SQL save failure [BILL-EXPIRY-0026] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Subscription expiration worker' khi 'Time/state fixture × worker recovery schedule' bằng dữ liệu 'eligible=False; laterRenewal=False; schedule=SQL save failure'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Billing; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Frozen utcNow; SQL fixture=ACTIVE EndDate one tick after now |
| 6 | **Các bước thực hiện** | 1) Khởi tạo service/worker/importer hoặc message harness theo trạng thái ở Môi trường kiểm thử; ghi lại số dòng, marker, cache key và queue trước thao tác. 2) Cấu hình RabbitMQ, clock, source database hoặc marker theo case; ghi message/table count ban đầu. 3) Thực hiện chính xác: Call ProcessExpiredSubscriptionsAsync or run worker harness; assert status, marker, outbox payload, emitted count and transaction state. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: SQL fixture=ACTIVE EndDate one tick after now — eligible=False; laterRenewal=False; schedule=SQL save failure]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture: Frozen utcNow; SQL fixture=ACTIVE EndDate one tick after now; case input: eligible=False; laterRenewal=False; schedule=SQL save failure; request data/action: Call ProcessExpiredSubscriptionsAsync or run worker harness; assert status, marker, outbox payload, emitted count and transaction state |
| 8 | **Kết quả mong đợi** | Xác nhận phản hồi HTTP và trạng thái giao dịch khớp chính xác hợp đồng nguồn. Đối chiếu subscription state, marker, expired event/outbox và số item xử lý; không expire user đã được gia hạn mới hơn. Xác nhận external service call count và payment/outbox effects đúng theo Expected; không để lộ service key/PAN/CVV. Expected theo source/acceptance: No status/marker/outbox changes; emitted count is 0 for this fixture [Đối chiếu cho biến thể: SQL fixture=ACTIVE EndDate one tick after now — eligible=False; laterRenewal=False; schedule=SQL save failure] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: SubscriptionExpirationService.ProcessExpiredSubscriptionsAsync; SubscriptionExpirationWorker. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 27. BILL-EXPIRY-0027 — Worker quét hết hạn gói hội viên (`SubscriptionExpiry`) [SQL fixture=ACTIVE EndDate one tick after now] — eligible=False; laterRenewal=False; schedule=two workers start together [BILL-EXPIRY-0027]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 27 |
| 2 | **ID/Mã kiểm thử** | BILL-EXPIRY-0027 |
| 3 | **Tên kiểm thử** | Worker quét hết hạn gói hội viên (`SubscriptionExpiry`) [SQL fixture=ACTIVE EndDate one tick after now] — eligible=False; laterRenewal=False; schedule=two workers start together [BILL-EXPIRY-0027] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Subscription expiration worker' khi 'Time/state fixture × worker recovery schedule' bằng dữ liệu 'eligible=False; laterRenewal=False; schedule=two workers start together'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Billing; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Frozen utcNow; SQL fixture=ACTIVE EndDate one tick after now |
| 6 | **Các bước thực hiện** | 1) Khởi tạo service/worker/importer hoặc message harness theo trạng thái ở Môi trường kiểm thử; ghi lại số dòng, marker, cache key và queue trước thao tác. 2) Cấu hình RabbitMQ, clock, source database hoặc marker theo case; ghi message/table count ban đầu. 3) Thực hiện chính xác: Call ProcessExpiredSubscriptionsAsync or run worker harness; assert status, marker, outbox payload, emitted count and transaction state. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: SQL fixture=ACTIVE EndDate one tick after now — eligible=False; laterRenewal=False; schedule=two workers start together]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture: Frozen utcNow; SQL fixture=ACTIVE EndDate one tick after now; case input: eligible=False; laterRenewal=False; schedule=two workers start together; request data/action: Call ProcessExpiredSubscriptionsAsync or run worker harness; assert status, marker, outbox payload, emitted count and transaction state |
| 8 | **Kết quả mong đợi** | Xác nhận phản hồi HTTP và trạng thái giao dịch khớp chính xác hợp đồng nguồn. Đối chiếu subscription state, marker, expired event/outbox và số item xử lý; không expire user đã được gia hạn mới hơn. Xác nhận external service call count và payment/outbox effects đúng theo Expected; không để lộ service key/PAN/CVV. Expected theo source/acceptance: No status/marker/outbox changes; emitted count is 0 for this fixture [Đối chiếu cho biến thể: SQL fixture=ACTIVE EndDate one tick after now — eligible=False; laterRenewal=False; schedule=two workers start together] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: SubscriptionExpirationService.ProcessExpiredSubscriptionsAsync; SubscriptionExpirationWorker. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 28. BILL-EXPIRY-0028 — Worker quét hết hạn gói hội viên (`SubscriptionExpiry`) [SQL fixture=ACTIVE EndDate one tick after now] — eligible=False; laterRenewal=False; schedule=new renewal exists before scan [BILL-EXPIRY-0028]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 28 |
| 2 | **ID/Mã kiểm thử** | BILL-EXPIRY-0028 |
| 3 | **Tên kiểm thử** | Worker quét hết hạn gói hội viên (`SubscriptionExpiry`) [SQL fixture=ACTIVE EndDate one tick after now] — eligible=False; laterRenewal=False; schedule=new renewal exists before scan [BILL-EXPIRY-0028] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Subscription expiration worker' khi 'Time/state fixture × worker recovery schedule' bằng dữ liệu 'eligible=False; laterRenewal=False; schedule=new renewal exists before scan'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Billing; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Frozen utcNow; SQL fixture=ACTIVE EndDate one tick after now |
| 6 | **Các bước thực hiện** | 1) Khởi tạo service/worker/importer hoặc message harness theo trạng thái ở Môi trường kiểm thử; ghi lại số dòng, marker, cache key và queue trước thao tác. 2) Cấu hình RabbitMQ, clock, source database hoặc marker theo case; ghi message/table count ban đầu. 3) Thực hiện chính xác: Call ProcessExpiredSubscriptionsAsync or run worker harness; assert status, marker, outbox payload, emitted count and transaction state. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: SQL fixture=ACTIVE EndDate one tick after now — eligible=False; laterRenewal=False; schedule=new renewal exists before scan]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture: Frozen utcNow; SQL fixture=ACTIVE EndDate one tick after now; case input: eligible=False; laterRenewal=False; schedule=new renewal exists before scan; request data/action: Call ProcessExpiredSubscriptionsAsync or run worker harness; assert status, marker, outbox payload, emitted count and transaction state |
| 8 | **Kết quả mong đợi** | Xác nhận phản hồi HTTP và trạng thái giao dịch khớp chính xác hợp đồng nguồn. Đối chiếu subscription state, marker, expired event/outbox và số item xử lý; không expire user đã được gia hạn mới hơn. Xác nhận external service call count và payment/outbox effects đúng theo Expected; không để lộ service key/PAN/CVV. Expected theo source/acceptance: No status/marker/outbox changes; emitted count is 0 for this fixture [Đối chiếu cho biến thể: SQL fixture=ACTIVE EndDate one tick after now — eligible=False; laterRenewal=False; schedule=new renewal exists before scan] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: SubscriptionExpirationService.ProcessExpiredSubscriptionsAsync; SubscriptionExpirationWorker. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 29. BILL-EXPIRY-0029 — Worker quét hết hạn gói hội viên (`SubscriptionExpiry`) [SQL fixture=ACTIVE EndDate one tick after now] — eligible=False; laterRenewal=False; schedule=renewal added after scan prefetch [BILL-EXPIRY-0029]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 29 |
| 2 | **ID/Mã kiểm thử** | BILL-EXPIRY-0029 |
| 3 | **Tên kiểm thử** | Worker quét hết hạn gói hội viên (`SubscriptionExpiry`) [SQL fixture=ACTIVE EndDate one tick after now] — eligible=False; laterRenewal=False; schedule=renewal added after scan prefetch [BILL-EXPIRY-0029] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Subscription expiration worker' khi 'Time/state fixture × worker recovery schedule' bằng dữ liệu 'eligible=False; laterRenewal=False; schedule=renewal added after scan prefetch'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Billing; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Frozen utcNow; SQL fixture=ACTIVE EndDate one tick after now |
| 6 | **Các bước thực hiện** | 1) Khởi tạo service/worker/importer hoặc message harness theo trạng thái ở Môi trường kiểm thử; ghi lại số dòng, marker, cache key và queue trước thao tác. 2) Cấu hình RabbitMQ, clock, source database hoặc marker theo case; ghi message/table count ban đầu. 3) Thực hiện chính xác: Call ProcessExpiredSubscriptionsAsync or run worker harness; assert status, marker, outbox payload, emitted count and transaction state. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: SQL fixture=ACTIVE EndDate one tick after now — eligible=False; laterRenewal=False; schedule=renewal added after scan prefetch]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture: Frozen utcNow; SQL fixture=ACTIVE EndDate one tick after now; case input: eligible=False; laterRenewal=False; schedule=renewal added after scan prefetch; request data/action: Call ProcessExpiredSubscriptionsAsync or run worker harness; assert status, marker, outbox payload, emitted count and transaction state |
| 8 | **Kết quả mong đợi** | Xác nhận phản hồi HTTP và trạng thái giao dịch khớp chính xác hợp đồng nguồn. Đối chiếu subscription state, marker, expired event/outbox và số item xử lý; không expire user đã được gia hạn mới hơn. Xác nhận external service call count và payment/outbox effects đúng theo Expected; không để lộ service key/PAN/CVV. Expected theo source/acceptance: No status/marker/outbox changes; emitted count is 0 for this fixture [Đối chiếu cho biến thể: SQL fixture=ACTIVE EndDate one tick after now — eligible=False; laterRenewal=False; schedule=renewal added after scan prefetch] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: SubscriptionExpirationService.ProcessExpiredSubscriptionsAsync; SubscriptionExpirationWorker. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 30. BILL-EXPIRY-0030 — Worker quét hết hạn gói hội viên (`SubscriptionExpiry`) [SQL fixture=ACTIVE EndDate one tick after now] — eligible=False; laterRenewal=False; schedule=drain next batch after 50-row limit [BILL-EXPIRY-0030]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 30 |
| 2 | **ID/Mã kiểm thử** | BILL-EXPIRY-0030 |
| 3 | **Tên kiểm thử** | Worker quét hết hạn gói hội viên (`SubscriptionExpiry`) [SQL fixture=ACTIVE EndDate one tick after now] — eligible=False; laterRenewal=False; schedule=drain next batch after 50-row limit [BILL-EXPIRY-0030] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Subscription expiration worker' khi 'Time/state fixture × worker recovery schedule' bằng dữ liệu 'eligible=False; laterRenewal=False; schedule=drain next batch after 50-row limit'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Billing; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Frozen utcNow; SQL fixture=ACTIVE EndDate one tick after now |
| 6 | **Các bước thực hiện** | 1) Khởi tạo service/worker/importer hoặc message harness theo trạng thái ở Môi trường kiểm thử; ghi lại số dòng, marker, cache key và queue trước thao tác. 2) Cấu hình RabbitMQ, clock, source database hoặc marker theo case; ghi message/table count ban đầu. 3) Thực hiện chính xác: Call ProcessExpiredSubscriptionsAsync or run worker harness; assert status, marker, outbox payload, emitted count and transaction state. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: SQL fixture=ACTIVE EndDate one tick after now — eligible=False; laterRenewal=False; schedule=drain next batch after 50-row limit]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture: Frozen utcNow; SQL fixture=ACTIVE EndDate one tick after now; case input: eligible=False; laterRenewal=False; schedule=drain next batch after 50-row limit; request data/action: Call ProcessExpiredSubscriptionsAsync or run worker harness; assert status, marker, outbox payload, emitted count and transaction state |
| 8 | **Kết quả mong đợi** | Xác nhận phản hồi HTTP và trạng thái giao dịch khớp chính xác hợp đồng nguồn. Đối chiếu subscription state, marker, expired event/outbox và số item xử lý; không expire user đã được gia hạn mới hơn. Xác nhận external service call count và payment/outbox effects đúng theo Expected; không để lộ service key/PAN/CVV. Expected theo source/acceptance: No status/marker/outbox changes; emitted count is 0 for this fixture [Đối chiếu cho biến thể: SQL fixture=ACTIVE EndDate one tick after now — eligible=False; laterRenewal=False; schedule=drain next batch after 50-row limit] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: SubscriptionExpirationService.ProcessExpiredSubscriptionsAsync; SubscriptionExpirationWorker. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 31. BILL-EXPIRY-0031 — Worker quét hết hạn gói hội viên (`SubscriptionExpiry`) [SQL fixture=EXPIRED status and past EndDate] — eligible=False; laterRenewal=False; schedule=single first scan [BILL-EXPIRY-0031]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 31 |
| 2 | **ID/Mã kiểm thử** | BILL-EXPIRY-0031 |
| 3 | **Tên kiểm thử** | Worker quét hết hạn gói hội viên (`SubscriptionExpiry`) [SQL fixture=EXPIRED status and past EndDate] — eligible=False; laterRenewal=False; schedule=single first scan [BILL-EXPIRY-0031] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Subscription expiration worker' khi 'Time/state fixture × worker recovery schedule' bằng dữ liệu 'eligible=False; laterRenewal=False; schedule=single first scan'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Billing; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Frozen utcNow; SQL fixture=EXPIRED status and past EndDate |
| 6 | **Các bước thực hiện** | 1) Khởi tạo service/worker/importer hoặc message harness theo trạng thái ở Môi trường kiểm thử; ghi lại số dòng, marker, cache key và queue trước thao tác. 2) Cấu hình RabbitMQ, clock, source database hoặc marker theo case; ghi message/table count ban đầu. 3) Thực hiện chính xác: Call ProcessExpiredSubscriptionsAsync or run worker harness; assert status, marker, outbox payload, emitted count and transaction state. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: SQL fixture=EXPIRED status and past EndDate — eligible=False; laterRenewal=False; schedule=single first scan]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture: Frozen utcNow; SQL fixture=EXPIRED status and past EndDate; case input: eligible=False; laterRenewal=False; schedule=single first scan; request data/action: Call ProcessExpiredSubscriptionsAsync or run worker harness; assert status, marker, outbox payload, emitted count and transaction state |
| 8 | **Kết quả mong đợi** | Xác nhận phản hồi HTTP và trạng thái giao dịch khớp chính xác hợp đồng nguồn. Đối chiếu subscription state, marker, expired event/outbox và số item xử lý; không expire user đã được gia hạn mới hơn. Xác nhận external service call count và payment/outbox effects đúng theo Expected; không để lộ service key/PAN/CVV. Expected theo source/acceptance: No status/marker/outbox changes; emitted count is 0 for this fixture [Đối chiếu cho biến thể: SQL fixture=EXPIRED status and past EndDate — eligible=False; laterRenewal=False; schedule=single first scan] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: SubscriptionExpirationService.ProcessExpiredSubscriptionsAsync; SubscriptionExpirationWorker. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 32. BILL-EXPIRY-0032 — Worker quét hết hạn gói hội viên (`SubscriptionExpiry`) [SQL fixture=EXPIRED status and past EndDate] — eligible=False; laterRenewal=False; schedule=repeat same clock [BILL-EXPIRY-0032]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 32 |
| 2 | **ID/Mã kiểm thử** | BILL-EXPIRY-0032 |
| 3 | **Tên kiểm thử** | Worker quét hết hạn gói hội viên (`SubscriptionExpiry`) [SQL fixture=EXPIRED status and past EndDate] — eligible=False; laterRenewal=False; schedule=repeat same clock [BILL-EXPIRY-0032] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Subscription expiration worker' khi 'Time/state fixture × worker recovery schedule' bằng dữ liệu 'eligible=False; laterRenewal=False; schedule=repeat same clock'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Billing; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Frozen utcNow; SQL fixture=EXPIRED status and past EndDate |
| 6 | **Các bước thực hiện** | 1) Khởi tạo service/worker/importer hoặc message harness theo trạng thái ở Môi trường kiểm thử; ghi lại số dòng, marker, cache key và queue trước thao tác. 2) Cấu hình RabbitMQ, clock, source database hoặc marker theo case; ghi message/table count ban đầu. 3) Thực hiện chính xác: Call ProcessExpiredSubscriptionsAsync or run worker harness; assert status, marker, outbox payload, emitted count and transaction state. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: SQL fixture=EXPIRED status and past EndDate — eligible=False; laterRenewal=False; schedule=repeat same clock]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture: Frozen utcNow; SQL fixture=EXPIRED status and past EndDate; case input: eligible=False; laterRenewal=False; schedule=repeat same clock; request data/action: Call ProcessExpiredSubscriptionsAsync or run worker harness; assert status, marker, outbox payload, emitted count and transaction state |
| 8 | **Kết quả mong đợi** | Xác nhận phản hồi HTTP và trạng thái giao dịch khớp chính xác hợp đồng nguồn. Đối chiếu subscription state, marker, expired event/outbox và số item xử lý; không expire user đã được gia hạn mới hơn. Xác nhận external service call count và payment/outbox effects đúng theo Expected; không để lộ service key/PAN/CVV. Expected theo source/acceptance: No status/marker/outbox changes; emitted count is 0 for this fixture [Đối chiếu cho biến thể: SQL fixture=EXPIRED status and past EndDate — eligible=False; laterRenewal=False; schedule=repeat same clock] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: SubscriptionExpirationService.ProcessExpiredSubscriptionsAsync; SubscriptionExpirationWorker. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 33. BILL-EXPIRY-0033 — Worker quét hết hạn gói hội viên (`SubscriptionExpiry`) [SQL fixture=EXPIRED status and past EndDate] — eligible=False; laterRenewal=False; schedule=repeat later clock [BILL-EXPIRY-0033]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 33 |
| 2 | **ID/Mã kiểm thử** | BILL-EXPIRY-0033 |
| 3 | **Tên kiểm thử** | Worker quét hết hạn gói hội viên (`SubscriptionExpiry`) [SQL fixture=EXPIRED status and past EndDate] — eligible=False; laterRenewal=False; schedule=repeat later clock [BILL-EXPIRY-0033] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Subscription expiration worker' khi 'Time/state fixture × worker recovery schedule' bằng dữ liệu 'eligible=False; laterRenewal=False; schedule=repeat later clock'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Billing; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Frozen utcNow; SQL fixture=EXPIRED status and past EndDate |
| 6 | **Các bước thực hiện** | 1) Khởi tạo service/worker/importer hoặc message harness theo trạng thái ở Môi trường kiểm thử; ghi lại số dòng, marker, cache key và queue trước thao tác. 2) Cấu hình RabbitMQ, clock, source database hoặc marker theo case; ghi message/table count ban đầu. 3) Thực hiện chính xác: Call ProcessExpiredSubscriptionsAsync or run worker harness; assert status, marker, outbox payload, emitted count and transaction state. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: SQL fixture=EXPIRED status and past EndDate — eligible=False; laterRenewal=False; schedule=repeat later clock]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture: Frozen utcNow; SQL fixture=EXPIRED status and past EndDate; case input: eligible=False; laterRenewal=False; schedule=repeat later clock; request data/action: Call ProcessExpiredSubscriptionsAsync or run worker harness; assert status, marker, outbox payload, emitted count and transaction state |
| 8 | **Kết quả mong đợi** | Xác nhận phản hồi HTTP và trạng thái giao dịch khớp chính xác hợp đồng nguồn. Đối chiếu subscription state, marker, expired event/outbox và số item xử lý; không expire user đã được gia hạn mới hơn. Xác nhận external service call count và payment/outbox effects đúng theo Expected; không để lộ service key/PAN/CVV. Expected theo source/acceptance: No status/marker/outbox changes; emitted count is 0 for this fixture [Đối chiếu cho biến thể: SQL fixture=EXPIRED status and past EndDate — eligible=False; laterRenewal=False; schedule=repeat later clock] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: SubscriptionExpirationService.ProcessExpiredSubscriptionsAsync; SubscriptionExpirationWorker. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 34. BILL-EXPIRY-0034 — Worker quét hết hạn gói hội viên (`SubscriptionExpiry`) [SQL fixture=EXPIRED status and past EndDate] — eligible=False; laterRenewal=False; schedule=host restart after commit [BILL-EXPIRY-0034]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 34 |
| 2 | **ID/Mã kiểm thử** | BILL-EXPIRY-0034 |
| 3 | **Tên kiểm thử** | Worker quét hết hạn gói hội viên (`SubscriptionExpiry`) [SQL fixture=EXPIRED status and past EndDate] — eligible=False; laterRenewal=False; schedule=host restart after commit [BILL-EXPIRY-0034] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Subscription expiration worker' khi 'Time/state fixture × worker recovery schedule' bằng dữ liệu 'eligible=False; laterRenewal=False; schedule=host restart after commit'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Billing; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Frozen utcNow; SQL fixture=EXPIRED status and past EndDate |
| 6 | **Các bước thực hiện** | 1) Khởi tạo service/worker/importer hoặc message harness theo trạng thái ở Môi trường kiểm thử; ghi lại số dòng, marker, cache key và queue trước thao tác. 2) Cấu hình RabbitMQ, clock, source database hoặc marker theo case; ghi message/table count ban đầu. 3) Thực hiện chính xác: Call ProcessExpiredSubscriptionsAsync or run worker harness; assert status, marker, outbox payload, emitted count and transaction state. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: SQL fixture=EXPIRED status and past EndDate — eligible=False; laterRenewal=False; schedule=host restart after commit]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture: Frozen utcNow; SQL fixture=EXPIRED status and past EndDate; case input: eligible=False; laterRenewal=False; schedule=host restart after commit; request data/action: Call ProcessExpiredSubscriptionsAsync or run worker harness; assert status, marker, outbox payload, emitted count and transaction state |
| 8 | **Kết quả mong đợi** | Xác nhận phản hồi HTTP và trạng thái giao dịch khớp chính xác hợp đồng nguồn. Đối chiếu subscription state, marker, expired event/outbox và số item xử lý; không expire user đã được gia hạn mới hơn. Xác nhận external service call count và payment/outbox effects đúng theo Expected; không để lộ service key/PAN/CVV. Expected theo source/acceptance: No status/marker/outbox changes; emitted count is 0 for this fixture [Đối chiếu cho biến thể: SQL fixture=EXPIRED status and past EndDate — eligible=False; laterRenewal=False; schedule=host restart after commit] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: SubscriptionExpirationService.ProcessExpiredSubscriptionsAsync; SubscriptionExpirationWorker. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 35. BILL-EXPIRY-0035 — Worker quét hết hạn gói hội viên (`SubscriptionExpiry`) [SQL fixture=EXPIRED status and past EndDate] — eligible=False; laterRenewal=False; schedule=cancel before save [BILL-EXPIRY-0035]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 35 |
| 2 | **ID/Mã kiểm thử** | BILL-EXPIRY-0035 |
| 3 | **Tên kiểm thử** | Worker quét hết hạn gói hội viên (`SubscriptionExpiry`) [SQL fixture=EXPIRED status and past EndDate] — eligible=False; laterRenewal=False; schedule=cancel before save [BILL-EXPIRY-0035] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Subscription expiration worker' khi 'Time/state fixture × worker recovery schedule' bằng dữ liệu 'eligible=False; laterRenewal=False; schedule=cancel before save'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Billing; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Frozen utcNow; SQL fixture=EXPIRED status and past EndDate |
| 6 | **Các bước thực hiện** | 1) Khởi tạo service/worker/importer hoặc message harness theo trạng thái ở Môi trường kiểm thử; ghi lại số dòng, marker, cache key và queue trước thao tác. 2) Cấu hình RabbitMQ, clock, source database hoặc marker theo case; ghi message/table count ban đầu. 3) Thực hiện chính xác: Call ProcessExpiredSubscriptionsAsync or run worker harness; assert status, marker, outbox payload, emitted count and transaction state. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: SQL fixture=EXPIRED status and past EndDate — eligible=False; laterRenewal=False; schedule=cancel before save]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture: Frozen utcNow; SQL fixture=EXPIRED status and past EndDate; case input: eligible=False; laterRenewal=False; schedule=cancel before save; request data/action: Call ProcessExpiredSubscriptionsAsync or run worker harness; assert status, marker, outbox payload, emitted count and transaction state |
| 8 | **Kết quả mong đợi** | Xác nhận phản hồi HTTP và trạng thái giao dịch khớp chính xác hợp đồng nguồn. Đối chiếu subscription state, marker, expired event/outbox và số item xử lý; không expire user đã được gia hạn mới hơn. Xác nhận external service call count và payment/outbox effects đúng theo Expected; không để lộ service key/PAN/CVV. Expected theo source/acceptance: No status/marker/outbox changes; emitted count is 0 for this fixture [Đối chiếu cho biến thể: SQL fixture=EXPIRED status and past EndDate — eligible=False; laterRenewal=False; schedule=cancel before save] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: SubscriptionExpirationService.ProcessExpiredSubscriptionsAsync; SubscriptionExpirationWorker. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 36. BILL-EXPIRY-0036 — Worker quét hết hạn gói hội viên (`SubscriptionExpiry`) [SQL fixture=EXPIRED status and past EndDate] — eligible=False; laterRenewal=False; schedule=SQL save failure [BILL-EXPIRY-0036]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 36 |
| 2 | **ID/Mã kiểm thử** | BILL-EXPIRY-0036 |
| 3 | **Tên kiểm thử** | Worker quét hết hạn gói hội viên (`SubscriptionExpiry`) [SQL fixture=EXPIRED status and past EndDate] — eligible=False; laterRenewal=False; schedule=SQL save failure [BILL-EXPIRY-0036] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Subscription expiration worker' khi 'Time/state fixture × worker recovery schedule' bằng dữ liệu 'eligible=False; laterRenewal=False; schedule=SQL save failure'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Billing; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Frozen utcNow; SQL fixture=EXPIRED status and past EndDate |
| 6 | **Các bước thực hiện** | 1) Khởi tạo service/worker/importer hoặc message harness theo trạng thái ở Môi trường kiểm thử; ghi lại số dòng, marker, cache key và queue trước thao tác. 2) Cấu hình RabbitMQ, clock, source database hoặc marker theo case; ghi message/table count ban đầu. 3) Thực hiện chính xác: Call ProcessExpiredSubscriptionsAsync or run worker harness; assert status, marker, outbox payload, emitted count and transaction state. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: SQL fixture=EXPIRED status and past EndDate — eligible=False; laterRenewal=False; schedule=SQL save failure]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture: Frozen utcNow; SQL fixture=EXPIRED status and past EndDate; case input: eligible=False; laterRenewal=False; schedule=SQL save failure; request data/action: Call ProcessExpiredSubscriptionsAsync or run worker harness; assert status, marker, outbox payload, emitted count and transaction state |
| 8 | **Kết quả mong đợi** | Xác nhận phản hồi HTTP và trạng thái giao dịch khớp chính xác hợp đồng nguồn. Đối chiếu subscription state, marker, expired event/outbox và số item xử lý; không expire user đã được gia hạn mới hơn. Xác nhận external service call count và payment/outbox effects đúng theo Expected; không để lộ service key/PAN/CVV. Expected theo source/acceptance: No status/marker/outbox changes; emitted count is 0 for this fixture [Đối chiếu cho biến thể: SQL fixture=EXPIRED status and past EndDate — eligible=False; laterRenewal=False; schedule=SQL save failure] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: SubscriptionExpirationService.ProcessExpiredSubscriptionsAsync; SubscriptionExpirationWorker. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 37. BILL-EXPIRY-0037 — Worker quét hết hạn gói hội viên (`SubscriptionExpiry`) [SQL fixture=EXPIRED status and past EndDate] — eligible=False; laterRenewal=False; schedule=two workers start together [BILL-EXPIRY-0037]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 37 |
| 2 | **ID/Mã kiểm thử** | BILL-EXPIRY-0037 |
| 3 | **Tên kiểm thử** | Worker quét hết hạn gói hội viên (`SubscriptionExpiry`) [SQL fixture=EXPIRED status and past EndDate] — eligible=False; laterRenewal=False; schedule=two workers start together [BILL-EXPIRY-0037] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Subscription expiration worker' khi 'Time/state fixture × worker recovery schedule' bằng dữ liệu 'eligible=False; laterRenewal=False; schedule=two workers start together'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Billing; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Frozen utcNow; SQL fixture=EXPIRED status and past EndDate |
| 6 | **Các bước thực hiện** | 1) Khởi tạo service/worker/importer hoặc message harness theo trạng thái ở Môi trường kiểm thử; ghi lại số dòng, marker, cache key và queue trước thao tác. 2) Cấu hình RabbitMQ, clock, source database hoặc marker theo case; ghi message/table count ban đầu. 3) Thực hiện chính xác: Call ProcessExpiredSubscriptionsAsync or run worker harness; assert status, marker, outbox payload, emitted count and transaction state. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: SQL fixture=EXPIRED status and past EndDate — eligible=False; laterRenewal=False; schedule=two workers start together]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture: Frozen utcNow; SQL fixture=EXPIRED status and past EndDate; case input: eligible=False; laterRenewal=False; schedule=two workers start together; request data/action: Call ProcessExpiredSubscriptionsAsync or run worker harness; assert status, marker, outbox payload, emitted count and transaction state |
| 8 | **Kết quả mong đợi** | Xác nhận phản hồi HTTP và trạng thái giao dịch khớp chính xác hợp đồng nguồn. Đối chiếu subscription state, marker, expired event/outbox và số item xử lý; không expire user đã được gia hạn mới hơn. Xác nhận external service call count và payment/outbox effects đúng theo Expected; không để lộ service key/PAN/CVV. Expected theo source/acceptance: No status/marker/outbox changes; emitted count is 0 for this fixture [Đối chiếu cho biến thể: SQL fixture=EXPIRED status and past EndDate — eligible=False; laterRenewal=False; schedule=two workers start together] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: SubscriptionExpirationService.ProcessExpiredSubscriptionsAsync; SubscriptionExpirationWorker. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 38. BILL-EXPIRY-0038 — Worker quét hết hạn gói hội viên (`SubscriptionExpiry`) [SQL fixture=EXPIRED status and past EndDate] — eligible=False; laterRenewal=False; schedule=new renewal exists before scan [BILL-EXPIRY-0038]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 38 |
| 2 | **ID/Mã kiểm thử** | BILL-EXPIRY-0038 |
| 3 | **Tên kiểm thử** | Worker quét hết hạn gói hội viên (`SubscriptionExpiry`) [SQL fixture=EXPIRED status and past EndDate] — eligible=False; laterRenewal=False; schedule=new renewal exists before scan [BILL-EXPIRY-0038] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Subscription expiration worker' khi 'Time/state fixture × worker recovery schedule' bằng dữ liệu 'eligible=False; laterRenewal=False; schedule=new renewal exists before scan'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Billing; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Frozen utcNow; SQL fixture=EXPIRED status and past EndDate |
| 6 | **Các bước thực hiện** | 1) Khởi tạo service/worker/importer hoặc message harness theo trạng thái ở Môi trường kiểm thử; ghi lại số dòng, marker, cache key và queue trước thao tác. 2) Cấu hình RabbitMQ, clock, source database hoặc marker theo case; ghi message/table count ban đầu. 3) Thực hiện chính xác: Call ProcessExpiredSubscriptionsAsync or run worker harness; assert status, marker, outbox payload, emitted count and transaction state. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: SQL fixture=EXPIRED status and past EndDate — eligible=False; laterRenewal=False; schedule=new renewal exists before scan]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture: Frozen utcNow; SQL fixture=EXPIRED status and past EndDate; case input: eligible=False; laterRenewal=False; schedule=new renewal exists before scan; request data/action: Call ProcessExpiredSubscriptionsAsync or run worker harness; assert status, marker, outbox payload, emitted count and transaction state |
| 8 | **Kết quả mong đợi** | Xác nhận phản hồi HTTP và trạng thái giao dịch khớp chính xác hợp đồng nguồn. Đối chiếu subscription state, marker, expired event/outbox và số item xử lý; không expire user đã được gia hạn mới hơn. Xác nhận external service call count và payment/outbox effects đúng theo Expected; không để lộ service key/PAN/CVV. Expected theo source/acceptance: No status/marker/outbox changes; emitted count is 0 for this fixture [Đối chiếu cho biến thể: SQL fixture=EXPIRED status and past EndDate — eligible=False; laterRenewal=False; schedule=new renewal exists before scan] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: SubscriptionExpirationService.ProcessExpiredSubscriptionsAsync; SubscriptionExpirationWorker. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 39. BILL-EXPIRY-0039 — Worker quét hết hạn gói hội viên (`SubscriptionExpiry`) [SQL fixture=EXPIRED status and past EndDate] — eligible=False; laterRenewal=False; schedule=renewal added after scan prefetch [BILL-EXPIRY-0039]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 39 |
| 2 | **ID/Mã kiểm thử** | BILL-EXPIRY-0039 |
| 3 | **Tên kiểm thử** | Worker quét hết hạn gói hội viên (`SubscriptionExpiry`) [SQL fixture=EXPIRED status and past EndDate] — eligible=False; laterRenewal=False; schedule=renewal added after scan prefetch [BILL-EXPIRY-0039] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Subscription expiration worker' khi 'Time/state fixture × worker recovery schedule' bằng dữ liệu 'eligible=False; laterRenewal=False; schedule=renewal added after scan prefetch'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Billing; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Frozen utcNow; SQL fixture=EXPIRED status and past EndDate |
| 6 | **Các bước thực hiện** | 1) Khởi tạo service/worker/importer hoặc message harness theo trạng thái ở Môi trường kiểm thử; ghi lại số dòng, marker, cache key và queue trước thao tác. 2) Cấu hình RabbitMQ, clock, source database hoặc marker theo case; ghi message/table count ban đầu. 3) Thực hiện chính xác: Call ProcessExpiredSubscriptionsAsync or run worker harness; assert status, marker, outbox payload, emitted count and transaction state. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: SQL fixture=EXPIRED status and past EndDate — eligible=False; laterRenewal=False; schedule=renewal added after scan prefetch]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture: Frozen utcNow; SQL fixture=EXPIRED status and past EndDate; case input: eligible=False; laterRenewal=False; schedule=renewal added after scan prefetch; request data/action: Call ProcessExpiredSubscriptionsAsync or run worker harness; assert status, marker, outbox payload, emitted count and transaction state |
| 8 | **Kết quả mong đợi** | Xác nhận phản hồi HTTP và trạng thái giao dịch khớp chính xác hợp đồng nguồn. Đối chiếu subscription state, marker, expired event/outbox và số item xử lý; không expire user đã được gia hạn mới hơn. Xác nhận external service call count và payment/outbox effects đúng theo Expected; không để lộ service key/PAN/CVV. Expected theo source/acceptance: No status/marker/outbox changes; emitted count is 0 for this fixture [Đối chiếu cho biến thể: SQL fixture=EXPIRED status and past EndDate — eligible=False; laterRenewal=False; schedule=renewal added after scan prefetch] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: SubscriptionExpirationService.ProcessExpiredSubscriptionsAsync; SubscriptionExpirationWorker. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 40. BILL-EXPIRY-0040 — Worker quét hết hạn gói hội viên (`SubscriptionExpiry`) [SQL fixture=EXPIRED status and past EndDate] — eligible=False; laterRenewal=False; schedule=drain next batch after 50-row limit [BILL-EXPIRY-0040]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 40 |
| 2 | **ID/Mã kiểm thử** | BILL-EXPIRY-0040 |
| 3 | **Tên kiểm thử** | Worker quét hết hạn gói hội viên (`SubscriptionExpiry`) [SQL fixture=EXPIRED status and past EndDate] — eligible=False; laterRenewal=False; schedule=drain next batch after 50-row limit [BILL-EXPIRY-0040] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Subscription expiration worker' khi 'Time/state fixture × worker recovery schedule' bằng dữ liệu 'eligible=False; laterRenewal=False; schedule=drain next batch after 50-row limit'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Billing; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Frozen utcNow; SQL fixture=EXPIRED status and past EndDate |
| 6 | **Các bước thực hiện** | 1) Khởi tạo service/worker/importer hoặc message harness theo trạng thái ở Môi trường kiểm thử; ghi lại số dòng, marker, cache key và queue trước thao tác. 2) Cấu hình RabbitMQ, clock, source database hoặc marker theo case; ghi message/table count ban đầu. 3) Thực hiện chính xác: Call ProcessExpiredSubscriptionsAsync or run worker harness; assert status, marker, outbox payload, emitted count and transaction state. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: SQL fixture=EXPIRED status and past EndDate — eligible=False; laterRenewal=False; schedule=drain next batch after 50-row limit]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture: Frozen utcNow; SQL fixture=EXPIRED status and past EndDate; case input: eligible=False; laterRenewal=False; schedule=drain next batch after 50-row limit; request data/action: Call ProcessExpiredSubscriptionsAsync or run worker harness; assert status, marker, outbox payload, emitted count and transaction state |
| 8 | **Kết quả mong đợi** | Xác nhận phản hồi HTTP và trạng thái giao dịch khớp chính xác hợp đồng nguồn. Đối chiếu subscription state, marker, expired event/outbox và số item xử lý; không expire user đã được gia hạn mới hơn. Xác nhận external service call count và payment/outbox effects đúng theo Expected; không để lộ service key/PAN/CVV. Expected theo source/acceptance: No status/marker/outbox changes; emitted count is 0 for this fixture [Đối chiếu cho biến thể: SQL fixture=EXPIRED status and past EndDate — eligible=False; laterRenewal=False; schedule=drain next batch after 50-row limit] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: SubscriptionExpirationService.ProcessExpiredSubscriptionsAsync; SubscriptionExpirationWorker. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 41. BILL-EXPIRY-0041 — Worker quét hết hạn gói hội viên (`SubscriptionExpiry`) [SQL fixture=ACTIVE expired with existing marker] — eligible=False; laterRenewal=False; schedule=single first scan [BILL-EXPIRY-0041]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 41 |
| 2 | **ID/Mã kiểm thử** | BILL-EXPIRY-0041 |
| 3 | **Tên kiểm thử** | Worker quét hết hạn gói hội viên (`SubscriptionExpiry`) [SQL fixture=ACTIVE expired with existing marker] — eligible=False; laterRenewal=False; schedule=single first scan [BILL-EXPIRY-0041] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Subscription expiration worker' khi 'Time/state fixture × worker recovery schedule' bằng dữ liệu 'eligible=False; laterRenewal=False; schedule=single first scan'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Billing; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Frozen utcNow; SQL fixture=ACTIVE expired with existing marker |
| 6 | **Các bước thực hiện** | 1) Khởi tạo service/worker/importer hoặc message harness theo trạng thái ở Môi trường kiểm thử; ghi lại số dòng, marker, cache key và queue trước thao tác. 2) Cấu hình RabbitMQ, clock, source database hoặc marker theo case; ghi message/table count ban đầu. 3) Thực hiện chính xác: Call ProcessExpiredSubscriptionsAsync or run worker harness; assert status, marker, outbox payload, emitted count and transaction state. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: SQL fixture=ACTIVE expired with existing marker — eligible=False; laterRenewal=False; schedule=single first scan]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture: Frozen utcNow; SQL fixture=ACTIVE expired with existing marker; case input: eligible=False; laterRenewal=False; schedule=single first scan; request data/action: Call ProcessExpiredSubscriptionsAsync or run worker harness; assert status, marker, outbox payload, emitted count and transaction state |
| 8 | **Kết quả mong đợi** | Xác nhận phản hồi HTTP và trạng thái giao dịch khớp chính xác hợp đồng nguồn. Đối chiếu subscription state, marker, expired event/outbox và số item xử lý; không expire user đã được gia hạn mới hơn. Xác nhận external service call count và payment/outbox effects đúng theo Expected; không để lộ service key/PAN/CVV. Expected theo source/acceptance: No status/marker/outbox changes; emitted count is 0 for this fixture [Đối chiếu cho biến thể: SQL fixture=ACTIVE expired with existing marker — eligible=False; laterRenewal=False; schedule=single first scan] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: SubscriptionExpirationService.ProcessExpiredSubscriptionsAsync; SubscriptionExpirationWorker. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 42. BILL-EXPIRY-0042 — Worker quét hết hạn gói hội viên (`SubscriptionExpiry`) [SQL fixture=ACTIVE expired with existing marker] — eligible=False; laterRenewal=False; schedule=repeat same clock [BILL-EXPIRY-0042]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 42 |
| 2 | **ID/Mã kiểm thử** | BILL-EXPIRY-0042 |
| 3 | **Tên kiểm thử** | Worker quét hết hạn gói hội viên (`SubscriptionExpiry`) [SQL fixture=ACTIVE expired with existing marker] — eligible=False; laterRenewal=False; schedule=repeat same clock [BILL-EXPIRY-0042] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Subscription expiration worker' khi 'Time/state fixture × worker recovery schedule' bằng dữ liệu 'eligible=False; laterRenewal=False; schedule=repeat same clock'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Billing; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Frozen utcNow; SQL fixture=ACTIVE expired with existing marker |
| 6 | **Các bước thực hiện** | 1) Khởi tạo service/worker/importer hoặc message harness theo trạng thái ở Môi trường kiểm thử; ghi lại số dòng, marker, cache key và queue trước thao tác. 2) Cấu hình RabbitMQ, clock, source database hoặc marker theo case; ghi message/table count ban đầu. 3) Thực hiện chính xác: Call ProcessExpiredSubscriptionsAsync or run worker harness; assert status, marker, outbox payload, emitted count and transaction state. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: SQL fixture=ACTIVE expired with existing marker — eligible=False; laterRenewal=False; schedule=repeat same clock]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture: Frozen utcNow; SQL fixture=ACTIVE expired with existing marker; case input: eligible=False; laterRenewal=False; schedule=repeat same clock; request data/action: Call ProcessExpiredSubscriptionsAsync or run worker harness; assert status, marker, outbox payload, emitted count and transaction state |
| 8 | **Kết quả mong đợi** | Xác nhận phản hồi HTTP và trạng thái giao dịch khớp chính xác hợp đồng nguồn. Đối chiếu subscription state, marker, expired event/outbox và số item xử lý; không expire user đã được gia hạn mới hơn. Xác nhận external service call count và payment/outbox effects đúng theo Expected; không để lộ service key/PAN/CVV. Expected theo source/acceptance: No status/marker/outbox changes; emitted count is 0 for this fixture [Đối chiếu cho biến thể: SQL fixture=ACTIVE expired with existing marker — eligible=False; laterRenewal=False; schedule=repeat same clock] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: SubscriptionExpirationService.ProcessExpiredSubscriptionsAsync; SubscriptionExpirationWorker. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 43. BILL-EXPIRY-0043 — Worker quét hết hạn gói hội viên (`SubscriptionExpiry`) [SQL fixture=ACTIVE expired with existing marker] — eligible=False; laterRenewal=False; schedule=repeat later clock [BILL-EXPIRY-0043]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 43 |
| 2 | **ID/Mã kiểm thử** | BILL-EXPIRY-0043 |
| 3 | **Tên kiểm thử** | Worker quét hết hạn gói hội viên (`SubscriptionExpiry`) [SQL fixture=ACTIVE expired with existing marker] — eligible=False; laterRenewal=False; schedule=repeat later clock [BILL-EXPIRY-0043] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Subscription expiration worker' khi 'Time/state fixture × worker recovery schedule' bằng dữ liệu 'eligible=False; laterRenewal=False; schedule=repeat later clock'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Billing; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Frozen utcNow; SQL fixture=ACTIVE expired with existing marker |
| 6 | **Các bước thực hiện** | 1) Khởi tạo service/worker/importer hoặc message harness theo trạng thái ở Môi trường kiểm thử; ghi lại số dòng, marker, cache key và queue trước thao tác. 2) Cấu hình RabbitMQ, clock, source database hoặc marker theo case; ghi message/table count ban đầu. 3) Thực hiện chính xác: Call ProcessExpiredSubscriptionsAsync or run worker harness; assert status, marker, outbox payload, emitted count and transaction state. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: SQL fixture=ACTIVE expired with existing marker — eligible=False; laterRenewal=False; schedule=repeat later clock]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture: Frozen utcNow; SQL fixture=ACTIVE expired with existing marker; case input: eligible=False; laterRenewal=False; schedule=repeat later clock; request data/action: Call ProcessExpiredSubscriptionsAsync or run worker harness; assert status, marker, outbox payload, emitted count and transaction state |
| 8 | **Kết quả mong đợi** | Xác nhận phản hồi HTTP và trạng thái giao dịch khớp chính xác hợp đồng nguồn. Đối chiếu subscription state, marker, expired event/outbox và số item xử lý; không expire user đã được gia hạn mới hơn. Xác nhận external service call count và payment/outbox effects đúng theo Expected; không để lộ service key/PAN/CVV. Expected theo source/acceptance: No status/marker/outbox changes; emitted count is 0 for this fixture [Đối chiếu cho biến thể: SQL fixture=ACTIVE expired with existing marker — eligible=False; laterRenewal=False; schedule=repeat later clock] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: SubscriptionExpirationService.ProcessExpiredSubscriptionsAsync; SubscriptionExpirationWorker. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 44. BILL-EXPIRY-0044 — Worker quét hết hạn gói hội viên (`SubscriptionExpiry`) [SQL fixture=ACTIVE expired with existing marker] — eligible=False; laterRenewal=False; schedule=host restart after commit [BILL-EXPIRY-0044]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 44 |
| 2 | **ID/Mã kiểm thử** | BILL-EXPIRY-0044 |
| 3 | **Tên kiểm thử** | Worker quét hết hạn gói hội viên (`SubscriptionExpiry`) [SQL fixture=ACTIVE expired with existing marker] — eligible=False; laterRenewal=False; schedule=host restart after commit [BILL-EXPIRY-0044] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Subscription expiration worker' khi 'Time/state fixture × worker recovery schedule' bằng dữ liệu 'eligible=False; laterRenewal=False; schedule=host restart after commit'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Billing; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Frozen utcNow; SQL fixture=ACTIVE expired with existing marker |
| 6 | **Các bước thực hiện** | 1) Khởi tạo service/worker/importer hoặc message harness theo trạng thái ở Môi trường kiểm thử; ghi lại số dòng, marker, cache key và queue trước thao tác. 2) Cấu hình RabbitMQ, clock, source database hoặc marker theo case; ghi message/table count ban đầu. 3) Thực hiện chính xác: Call ProcessExpiredSubscriptionsAsync or run worker harness; assert status, marker, outbox payload, emitted count and transaction state. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: SQL fixture=ACTIVE expired with existing marker — eligible=False; laterRenewal=False; schedule=host restart after commit]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture: Frozen utcNow; SQL fixture=ACTIVE expired with existing marker; case input: eligible=False; laterRenewal=False; schedule=host restart after commit; request data/action: Call ProcessExpiredSubscriptionsAsync or run worker harness; assert status, marker, outbox payload, emitted count and transaction state |
| 8 | **Kết quả mong đợi** | Xác nhận phản hồi HTTP và trạng thái giao dịch khớp chính xác hợp đồng nguồn. Đối chiếu subscription state, marker, expired event/outbox và số item xử lý; không expire user đã được gia hạn mới hơn. Xác nhận external service call count và payment/outbox effects đúng theo Expected; không để lộ service key/PAN/CVV. Expected theo source/acceptance: No status/marker/outbox changes; emitted count is 0 for this fixture [Đối chiếu cho biến thể: SQL fixture=ACTIVE expired with existing marker — eligible=False; laterRenewal=False; schedule=host restart after commit] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: SubscriptionExpirationService.ProcessExpiredSubscriptionsAsync; SubscriptionExpirationWorker. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 45. BILL-EXPIRY-0045 — Worker quét hết hạn gói hội viên (`SubscriptionExpiry`) [SQL fixture=ACTIVE expired with existing marker] — eligible=False; laterRenewal=False; schedule=cancel before save [BILL-EXPIRY-0045]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 45 |
| 2 | **ID/Mã kiểm thử** | BILL-EXPIRY-0045 |
| 3 | **Tên kiểm thử** | Worker quét hết hạn gói hội viên (`SubscriptionExpiry`) [SQL fixture=ACTIVE expired with existing marker] — eligible=False; laterRenewal=False; schedule=cancel before save [BILL-EXPIRY-0045] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Subscription expiration worker' khi 'Time/state fixture × worker recovery schedule' bằng dữ liệu 'eligible=False; laterRenewal=False; schedule=cancel before save'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Billing; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Frozen utcNow; SQL fixture=ACTIVE expired with existing marker |
| 6 | **Các bước thực hiện** | 1) Khởi tạo service/worker/importer hoặc message harness theo trạng thái ở Môi trường kiểm thử; ghi lại số dòng, marker, cache key và queue trước thao tác. 2) Cấu hình RabbitMQ, clock, source database hoặc marker theo case; ghi message/table count ban đầu. 3) Thực hiện chính xác: Call ProcessExpiredSubscriptionsAsync or run worker harness; assert status, marker, outbox payload, emitted count and transaction state. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: SQL fixture=ACTIVE expired with existing marker — eligible=False; laterRenewal=False; schedule=cancel before save]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture: Frozen utcNow; SQL fixture=ACTIVE expired with existing marker; case input: eligible=False; laterRenewal=False; schedule=cancel before save; request data/action: Call ProcessExpiredSubscriptionsAsync or run worker harness; assert status, marker, outbox payload, emitted count and transaction state |
| 8 | **Kết quả mong đợi** | Xác nhận phản hồi HTTP và trạng thái giao dịch khớp chính xác hợp đồng nguồn. Đối chiếu subscription state, marker, expired event/outbox và số item xử lý; không expire user đã được gia hạn mới hơn. Xác nhận external service call count và payment/outbox effects đúng theo Expected; không để lộ service key/PAN/CVV. Expected theo source/acceptance: No status/marker/outbox changes; emitted count is 0 for this fixture [Đối chiếu cho biến thể: SQL fixture=ACTIVE expired with existing marker — eligible=False; laterRenewal=False; schedule=cancel before save] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: SubscriptionExpirationService.ProcessExpiredSubscriptionsAsync; SubscriptionExpirationWorker. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 46. BILL-EXPIRY-0046 — Worker quét hết hạn gói hội viên (`SubscriptionExpiry`) [SQL fixture=ACTIVE expired with existing marker] — eligible=False; laterRenewal=False; schedule=SQL save failure [BILL-EXPIRY-0046]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 46 |
| 2 | **ID/Mã kiểm thử** | BILL-EXPIRY-0046 |
| 3 | **Tên kiểm thử** | Worker quét hết hạn gói hội viên (`SubscriptionExpiry`) [SQL fixture=ACTIVE expired with existing marker] — eligible=False; laterRenewal=False; schedule=SQL save failure [BILL-EXPIRY-0046] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Subscription expiration worker' khi 'Time/state fixture × worker recovery schedule' bằng dữ liệu 'eligible=False; laterRenewal=False; schedule=SQL save failure'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Billing; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Frozen utcNow; SQL fixture=ACTIVE expired with existing marker |
| 6 | **Các bước thực hiện** | 1) Khởi tạo service/worker/importer hoặc message harness theo trạng thái ở Môi trường kiểm thử; ghi lại số dòng, marker, cache key và queue trước thao tác. 2) Cấu hình RabbitMQ, clock, source database hoặc marker theo case; ghi message/table count ban đầu. 3) Thực hiện chính xác: Call ProcessExpiredSubscriptionsAsync or run worker harness; assert status, marker, outbox payload, emitted count and transaction state. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: SQL fixture=ACTIVE expired with existing marker — eligible=False; laterRenewal=False; schedule=SQL save failure]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture: Frozen utcNow; SQL fixture=ACTIVE expired with existing marker; case input: eligible=False; laterRenewal=False; schedule=SQL save failure; request data/action: Call ProcessExpiredSubscriptionsAsync or run worker harness; assert status, marker, outbox payload, emitted count and transaction state |
| 8 | **Kết quả mong đợi** | Xác nhận phản hồi HTTP và trạng thái giao dịch khớp chính xác hợp đồng nguồn. Đối chiếu subscription state, marker, expired event/outbox và số item xử lý; không expire user đã được gia hạn mới hơn. Xác nhận external service call count và payment/outbox effects đúng theo Expected; không để lộ service key/PAN/CVV. Expected theo source/acceptance: No status/marker/outbox changes; emitted count is 0 for this fixture [Đối chiếu cho biến thể: SQL fixture=ACTIVE expired with existing marker — eligible=False; laterRenewal=False; schedule=SQL save failure] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: SubscriptionExpirationService.ProcessExpiredSubscriptionsAsync; SubscriptionExpirationWorker. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 47. BILL-EXPIRY-0047 — Worker quét hết hạn gói hội viên (`SubscriptionExpiry`) [SQL fixture=ACTIVE expired with existing marker] — eligible=False; laterRenewal=False; schedule=two workers start together [BILL-EXPIRY-0047]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 47 |
| 2 | **ID/Mã kiểm thử** | BILL-EXPIRY-0047 |
| 3 | **Tên kiểm thử** | Worker quét hết hạn gói hội viên (`SubscriptionExpiry`) [SQL fixture=ACTIVE expired with existing marker] — eligible=False; laterRenewal=False; schedule=two workers start together [BILL-EXPIRY-0047] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Subscription expiration worker' khi 'Time/state fixture × worker recovery schedule' bằng dữ liệu 'eligible=False; laterRenewal=False; schedule=two workers start together'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Billing; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Frozen utcNow; SQL fixture=ACTIVE expired with existing marker |
| 6 | **Các bước thực hiện** | 1) Khởi tạo service/worker/importer hoặc message harness theo trạng thái ở Môi trường kiểm thử; ghi lại số dòng, marker, cache key và queue trước thao tác. 2) Cấu hình RabbitMQ, clock, source database hoặc marker theo case; ghi message/table count ban đầu. 3) Thực hiện chính xác: Call ProcessExpiredSubscriptionsAsync or run worker harness; assert status, marker, outbox payload, emitted count and transaction state. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: SQL fixture=ACTIVE expired with existing marker — eligible=False; laterRenewal=False; schedule=two workers start together]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture: Frozen utcNow; SQL fixture=ACTIVE expired with existing marker; case input: eligible=False; laterRenewal=False; schedule=two workers start together; request data/action: Call ProcessExpiredSubscriptionsAsync or run worker harness; assert status, marker, outbox payload, emitted count and transaction state |
| 8 | **Kết quả mong đợi** | Xác nhận phản hồi HTTP và trạng thái giao dịch khớp chính xác hợp đồng nguồn. Đối chiếu subscription state, marker, expired event/outbox và số item xử lý; không expire user đã được gia hạn mới hơn. Xác nhận external service call count và payment/outbox effects đúng theo Expected; không để lộ service key/PAN/CVV. Expected theo source/acceptance: No status/marker/outbox changes; emitted count is 0 for this fixture [Đối chiếu cho biến thể: SQL fixture=ACTIVE expired with existing marker — eligible=False; laterRenewal=False; schedule=two workers start together] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: SubscriptionExpirationService.ProcessExpiredSubscriptionsAsync; SubscriptionExpirationWorker. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 48. BILL-EXPIRY-0048 — Worker quét hết hạn gói hội viên (`SubscriptionExpiry`) [SQL fixture=ACTIVE expired with existing marker] — eligible=False; laterRenewal=False; schedule=new renewal exists before scan [BILL-EXPIRY-0048]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 48 |
| 2 | **ID/Mã kiểm thử** | BILL-EXPIRY-0048 |
| 3 | **Tên kiểm thử** | Worker quét hết hạn gói hội viên (`SubscriptionExpiry`) [SQL fixture=ACTIVE expired with existing marker] — eligible=False; laterRenewal=False; schedule=new renewal exists before scan [BILL-EXPIRY-0048] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Subscription expiration worker' khi 'Time/state fixture × worker recovery schedule' bằng dữ liệu 'eligible=False; laterRenewal=False; schedule=new renewal exists before scan'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Billing; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Frozen utcNow; SQL fixture=ACTIVE expired with existing marker |
| 6 | **Các bước thực hiện** | 1) Khởi tạo service/worker/importer hoặc message harness theo trạng thái ở Môi trường kiểm thử; ghi lại số dòng, marker, cache key và queue trước thao tác. 2) Cấu hình RabbitMQ, clock, source database hoặc marker theo case; ghi message/table count ban đầu. 3) Thực hiện chính xác: Call ProcessExpiredSubscriptionsAsync or run worker harness; assert status, marker, outbox payload, emitted count and transaction state. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: SQL fixture=ACTIVE expired with existing marker — eligible=False; laterRenewal=False; schedule=new renewal exists before scan]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture: Frozen utcNow; SQL fixture=ACTIVE expired with existing marker; case input: eligible=False; laterRenewal=False; schedule=new renewal exists before scan; request data/action: Call ProcessExpiredSubscriptionsAsync or run worker harness; assert status, marker, outbox payload, emitted count and transaction state |
| 8 | **Kết quả mong đợi** | Xác nhận phản hồi HTTP và trạng thái giao dịch khớp chính xác hợp đồng nguồn. Đối chiếu subscription state, marker, expired event/outbox và số item xử lý; không expire user đã được gia hạn mới hơn. Xác nhận external service call count và payment/outbox effects đúng theo Expected; không để lộ service key/PAN/CVV. Expected theo source/acceptance: No status/marker/outbox changes; emitted count is 0 for this fixture [Đối chiếu cho biến thể: SQL fixture=ACTIVE expired with existing marker — eligible=False; laterRenewal=False; schedule=new renewal exists before scan] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: SubscriptionExpirationService.ProcessExpiredSubscriptionsAsync; SubscriptionExpirationWorker. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 49. BILL-EXPIRY-0049 — Worker quét hết hạn gói hội viên (`SubscriptionExpiry`) [SQL fixture=ACTIVE expired with existing marker] — eligible=False; laterRenewal=False; schedule=renewal added after scan prefetch [BILL-EXPIRY-0049]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 49 |
| 2 | **ID/Mã kiểm thử** | BILL-EXPIRY-0049 |
| 3 | **Tên kiểm thử** | Worker quét hết hạn gói hội viên (`SubscriptionExpiry`) [SQL fixture=ACTIVE expired with existing marker] — eligible=False; laterRenewal=False; schedule=renewal added after scan prefetch [BILL-EXPIRY-0049] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Subscription expiration worker' khi 'Time/state fixture × worker recovery schedule' bằng dữ liệu 'eligible=False; laterRenewal=False; schedule=renewal added after scan prefetch'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Billing; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Frozen utcNow; SQL fixture=ACTIVE expired with existing marker |
| 6 | **Các bước thực hiện** | 1) Khởi tạo service/worker/importer hoặc message harness theo trạng thái ở Môi trường kiểm thử; ghi lại số dòng, marker, cache key và queue trước thao tác. 2) Cấu hình RabbitMQ, clock, source database hoặc marker theo case; ghi message/table count ban đầu. 3) Thực hiện chính xác: Call ProcessExpiredSubscriptionsAsync or run worker harness; assert status, marker, outbox payload, emitted count and transaction state. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: SQL fixture=ACTIVE expired with existing marker — eligible=False; laterRenewal=False; schedule=renewal added after scan prefetch]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture: Frozen utcNow; SQL fixture=ACTIVE expired with existing marker; case input: eligible=False; laterRenewal=False; schedule=renewal added after scan prefetch; request data/action: Call ProcessExpiredSubscriptionsAsync or run worker harness; assert status, marker, outbox payload, emitted count and transaction state |
| 8 | **Kết quả mong đợi** | Xác nhận phản hồi HTTP và trạng thái giao dịch khớp chính xác hợp đồng nguồn. Đối chiếu subscription state, marker, expired event/outbox và số item xử lý; không expire user đã được gia hạn mới hơn. Xác nhận external service call count và payment/outbox effects đúng theo Expected; không để lộ service key/PAN/CVV. Expected theo source/acceptance: No status/marker/outbox changes; emitted count is 0 for this fixture [Đối chiếu cho biến thể: SQL fixture=ACTIVE expired with existing marker — eligible=False; laterRenewal=False; schedule=renewal added after scan prefetch] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: SubscriptionExpirationService.ProcessExpiredSubscriptionsAsync; SubscriptionExpirationWorker. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 50. BILL-EXPIRY-0050 — Worker quét hết hạn gói hội viên (`SubscriptionExpiry`) [SQL fixture=ACTIVE expired with existing marker] — eligible=False; laterRenewal=False; schedule=drain next batch after 50-row limit [BILL-EXPIRY-0050]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 50 |
| 2 | **ID/Mã kiểm thử** | BILL-EXPIRY-0050 |
| 3 | **Tên kiểm thử** | Worker quét hết hạn gói hội viên (`SubscriptionExpiry`) [SQL fixture=ACTIVE expired with existing marker] — eligible=False; laterRenewal=False; schedule=drain next batch after 50-row limit [BILL-EXPIRY-0050] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Subscription expiration worker' khi 'Time/state fixture × worker recovery schedule' bằng dữ liệu 'eligible=False; laterRenewal=False; schedule=drain next batch after 50-row limit'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Billing; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Frozen utcNow; SQL fixture=ACTIVE expired with existing marker |
| 6 | **Các bước thực hiện** | 1) Khởi tạo service/worker/importer hoặc message harness theo trạng thái ở Môi trường kiểm thử; ghi lại số dòng, marker, cache key và queue trước thao tác. 2) Cấu hình RabbitMQ, clock, source database hoặc marker theo case; ghi message/table count ban đầu. 3) Thực hiện chính xác: Call ProcessExpiredSubscriptionsAsync or run worker harness; assert status, marker, outbox payload, emitted count and transaction state. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: SQL fixture=ACTIVE expired with existing marker — eligible=False; laterRenewal=False; schedule=drain next batch after 50-row limit]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture: Frozen utcNow; SQL fixture=ACTIVE expired with existing marker; case input: eligible=False; laterRenewal=False; schedule=drain next batch after 50-row limit; request data/action: Call ProcessExpiredSubscriptionsAsync or run worker harness; assert status, marker, outbox payload, emitted count and transaction state |
| 8 | **Kết quả mong đợi** | Xác nhận phản hồi HTTP và trạng thái giao dịch khớp chính xác hợp đồng nguồn. Đối chiếu subscription state, marker, expired event/outbox và số item xử lý; không expire user đã được gia hạn mới hơn. Xác nhận external service call count và payment/outbox effects đúng theo Expected; không để lộ service key/PAN/CVV. Expected theo source/acceptance: No status/marker/outbox changes; emitted count is 0 for this fixture [Đối chiếu cho biến thể: SQL fixture=ACTIVE expired with existing marker — eligible=False; laterRenewal=False; schedule=drain next batch after 50-row limit] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: SubscriptionExpirationService.ProcessExpiredSubscriptionsAsync; SubscriptionExpirationWorker. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 51. BILL-EXPIRY-0051 — Worker quét hết hạn gói hội viên (`SubscriptionExpiry`) [SQL fixture=expired record plus later active renewal] — eligible=True; laterRenewal=True; schedule=single first scan [BILL-EXPIRY-0051]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 51 |
| 2 | **ID/Mã kiểm thử** | BILL-EXPIRY-0051 |
| 3 | **Tên kiểm thử** | Worker quét hết hạn gói hội viên (`SubscriptionExpiry`) [SQL fixture=expired record plus later active renewal] — eligible=True; laterRenewal=True; schedule=single first scan [BILL-EXPIRY-0051] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Subscription expiration worker' khi 'Time/state fixture × worker recovery schedule' bằng dữ liệu 'eligible=True; laterRenewal=True; schedule=single first scan'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Billing; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Frozen utcNow; SQL fixture=expired record plus later active renewal |
| 6 | **Các bước thực hiện** | 1) Khởi tạo service/worker/importer hoặc message harness theo trạng thái ở Môi trường kiểm thử; ghi lại số dòng, marker, cache key và queue trước thao tác. 2) Cấu hình RabbitMQ, clock, source database hoặc marker theo case; ghi message/table count ban đầu. 3) Thực hiện chính xác: Call ProcessExpiredSubscriptionsAsync or run worker harness; assert status, marker, outbox payload, emitted count and transaction state. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: SQL fixture=expired record plus later active renewal — eligible=True; laterRenewal=True; schedule=single first scan]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture: Frozen utcNow; SQL fixture=expired record plus later active renewal; case input: eligible=True; laterRenewal=True; schedule=single first scan; request data/action: Call ProcessExpiredSubscriptionsAsync or run worker harness; assert status, marker, outbox payload, emitted count and transaction state |
| 8 | **Kết quả mong đợi** | Xác nhận phản hồi HTTP và trạng thái giao dịch khớp chính xác hợp đồng nguồn. Đối chiếu subscription state, marker, expired event/outbox và số item xử lý; không expire user đã được gia hạn mới hơn. Xác nhận external service call count và payment/outbox effects đúng theo Expected; không để lộ service key/PAN/CVV. Expected theo source/acceptance: Mark elapsed subscription EXPIRED and create marker; suppress user expiration event when a later active renewal exists [Đối chiếu cho biến thể: SQL fixture=expired record plus later active renewal — eligible=True; laterRenewal=True; schedule=single first scan] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: SubscriptionExpirationService.ProcessExpiredSubscriptionsAsync; SubscriptionExpirationWorker. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 52. BILL-EXPIRY-0052 — Worker quét hết hạn gói hội viên (`SubscriptionExpiry`) [SQL fixture=expired record plus later active renewal] — eligible=True; laterRenewal=True; schedule=repeat same clock [BILL-EXPIRY-0052]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 52 |
| 2 | **ID/Mã kiểm thử** | BILL-EXPIRY-0052 |
| 3 | **Tên kiểm thử** | Worker quét hết hạn gói hội viên (`SubscriptionExpiry`) [SQL fixture=expired record plus later active renewal] — eligible=True; laterRenewal=True; schedule=repeat same clock [BILL-EXPIRY-0052] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Subscription expiration worker' khi 'Time/state fixture × worker recovery schedule' bằng dữ liệu 'eligible=True; laterRenewal=True; schedule=repeat same clock'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Billing; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Frozen utcNow; SQL fixture=expired record plus later active renewal |
| 6 | **Các bước thực hiện** | 1) Khởi tạo service/worker/importer hoặc message harness theo trạng thái ở Môi trường kiểm thử; ghi lại số dòng, marker, cache key và queue trước thao tác. 2) Cấu hình RabbitMQ, clock, source database hoặc marker theo case; ghi message/table count ban đầu. 3) Thực hiện chính xác: Call ProcessExpiredSubscriptionsAsync or run worker harness; assert status, marker, outbox payload, emitted count and transaction state. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: SQL fixture=expired record plus later active renewal — eligible=True; laterRenewal=True; schedule=repeat same clock]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture: Frozen utcNow; SQL fixture=expired record plus later active renewal; case input: eligible=True; laterRenewal=True; schedule=repeat same clock; request data/action: Call ProcessExpiredSubscriptionsAsync or run worker harness; assert status, marker, outbox payload, emitted count and transaction state |
| 8 | **Kết quả mong đợi** | Xác nhận phản hồi HTTP và trạng thái giao dịch khớp chính xác hợp đồng nguồn. Đối chiếu subscription state, marker, expired event/outbox và số item xử lý; không expire user đã được gia hạn mới hơn. Xác nhận external service call count và payment/outbox effects đúng theo Expected; không để lộ service key/PAN/CVV. Expected theo source/acceptance: Mark elapsed subscription EXPIRED and create marker; suppress user expiration event when a later active renewal exists [Đối chiếu cho biến thể: SQL fixture=expired record plus later active renewal — eligible=True; laterRenewal=True; schedule=repeat same clock] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: SubscriptionExpirationService.ProcessExpiredSubscriptionsAsync; SubscriptionExpirationWorker. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 53. BILL-EXPIRY-0053 — Worker quét hết hạn gói hội viên (`SubscriptionExpiry`) [SQL fixture=expired record plus later active renewal] — eligible=True; laterRenewal=True; schedule=repeat later clock [BILL-EXPIRY-0053]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 53 |
| 2 | **ID/Mã kiểm thử** | BILL-EXPIRY-0053 |
| 3 | **Tên kiểm thử** | Worker quét hết hạn gói hội viên (`SubscriptionExpiry`) [SQL fixture=expired record plus later active renewal] — eligible=True; laterRenewal=True; schedule=repeat later clock [BILL-EXPIRY-0053] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Subscription expiration worker' khi 'Time/state fixture × worker recovery schedule' bằng dữ liệu 'eligible=True; laterRenewal=True; schedule=repeat later clock'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Billing; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Frozen utcNow; SQL fixture=expired record plus later active renewal |
| 6 | **Các bước thực hiện** | 1) Khởi tạo service/worker/importer hoặc message harness theo trạng thái ở Môi trường kiểm thử; ghi lại số dòng, marker, cache key và queue trước thao tác. 2) Cấu hình RabbitMQ, clock, source database hoặc marker theo case; ghi message/table count ban đầu. 3) Thực hiện chính xác: Call ProcessExpiredSubscriptionsAsync or run worker harness; assert status, marker, outbox payload, emitted count and transaction state. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: SQL fixture=expired record plus later active renewal — eligible=True; laterRenewal=True; schedule=repeat later clock]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture: Frozen utcNow; SQL fixture=expired record plus later active renewal; case input: eligible=True; laterRenewal=True; schedule=repeat later clock; request data/action: Call ProcessExpiredSubscriptionsAsync or run worker harness; assert status, marker, outbox payload, emitted count and transaction state |
| 8 | **Kết quả mong đợi** | Xác nhận phản hồi HTTP và trạng thái giao dịch khớp chính xác hợp đồng nguồn. Đối chiếu subscription state, marker, expired event/outbox và số item xử lý; không expire user đã được gia hạn mới hơn. Xác nhận external service call count và payment/outbox effects đúng theo Expected; không để lộ service key/PAN/CVV. Expected theo source/acceptance: Mark elapsed subscription EXPIRED and create marker; suppress user expiration event when a later active renewal exists [Đối chiếu cho biến thể: SQL fixture=expired record plus later active renewal — eligible=True; laterRenewal=True; schedule=repeat later clock] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: SubscriptionExpirationService.ProcessExpiredSubscriptionsAsync; SubscriptionExpirationWorker. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 54. BILL-EXPIRY-0054 — Worker quét hết hạn gói hội viên (`SubscriptionExpiry`) [SQL fixture=expired record plus later active renewal] — eligible=True; laterRenewal=True; schedule=host restart after commit [BILL-EXPIRY-0054]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 54 |
| 2 | **ID/Mã kiểm thử** | BILL-EXPIRY-0054 |
| 3 | **Tên kiểm thử** | Worker quét hết hạn gói hội viên (`SubscriptionExpiry`) [SQL fixture=expired record plus later active renewal] — eligible=True; laterRenewal=True; schedule=host restart after commit [BILL-EXPIRY-0054] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Subscription expiration worker' khi 'Time/state fixture × worker recovery schedule' bằng dữ liệu 'eligible=True; laterRenewal=True; schedule=host restart after commit'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Billing; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Frozen utcNow; SQL fixture=expired record plus later active renewal |
| 6 | **Các bước thực hiện** | 1) Khởi tạo service/worker/importer hoặc message harness theo trạng thái ở Môi trường kiểm thử; ghi lại số dòng, marker, cache key và queue trước thao tác. 2) Cấu hình RabbitMQ, clock, source database hoặc marker theo case; ghi message/table count ban đầu. 3) Thực hiện chính xác: Call ProcessExpiredSubscriptionsAsync or run worker harness; assert status, marker, outbox payload, emitted count and transaction state. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: SQL fixture=expired record plus later active renewal — eligible=True; laterRenewal=True; schedule=host restart after commit]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture: Frozen utcNow; SQL fixture=expired record plus later active renewal; case input: eligible=True; laterRenewal=True; schedule=host restart after commit; request data/action: Call ProcessExpiredSubscriptionsAsync or run worker harness; assert status, marker, outbox payload, emitted count and transaction state |
| 8 | **Kết quả mong đợi** | Xác nhận phản hồi HTTP và trạng thái giao dịch khớp chính xác hợp đồng nguồn. Đối chiếu subscription state, marker, expired event/outbox và số item xử lý; không expire user đã được gia hạn mới hơn. Xác nhận external service call count và payment/outbox effects đúng theo Expected; không để lộ service key/PAN/CVV. Expected theo source/acceptance: Mark elapsed subscription EXPIRED and create marker; suppress user expiration event when a later active renewal exists [Đối chiếu cho biến thể: SQL fixture=expired record plus later active renewal — eligible=True; laterRenewal=True; schedule=host restart after commit] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: SubscriptionExpirationService.ProcessExpiredSubscriptionsAsync; SubscriptionExpirationWorker. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 55. BILL-EXPIRY-0055 — Worker quét hết hạn gói hội viên (`SubscriptionExpiry`) [SQL fixture=expired record plus later active renewal] — eligible=True; laterRenewal=True; schedule=cancel before save [BILL-EXPIRY-0055]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 55 |
| 2 | **ID/Mã kiểm thử** | BILL-EXPIRY-0055 |
| 3 | **Tên kiểm thử** | Worker quét hết hạn gói hội viên (`SubscriptionExpiry`) [SQL fixture=expired record plus later active renewal] — eligible=True; laterRenewal=True; schedule=cancel before save [BILL-EXPIRY-0055] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Subscription expiration worker' khi 'Time/state fixture × worker recovery schedule' bằng dữ liệu 'eligible=True; laterRenewal=True; schedule=cancel before save'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Billing; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Frozen utcNow; SQL fixture=expired record plus later active renewal |
| 6 | **Các bước thực hiện** | 1) Khởi tạo service/worker/importer hoặc message harness theo trạng thái ở Môi trường kiểm thử; ghi lại số dòng, marker, cache key và queue trước thao tác. 2) Cấu hình RabbitMQ, clock, source database hoặc marker theo case; ghi message/table count ban đầu. 3) Thực hiện chính xác: Call ProcessExpiredSubscriptionsAsync or run worker harness; assert status, marker, outbox payload, emitted count and transaction state. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: SQL fixture=expired record plus later active renewal — eligible=True; laterRenewal=True; schedule=cancel before save]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture: Frozen utcNow; SQL fixture=expired record plus later active renewal; case input: eligible=True; laterRenewal=True; schedule=cancel before save; request data/action: Call ProcessExpiredSubscriptionsAsync or run worker harness; assert status, marker, outbox payload, emitted count and transaction state |
| 8 | **Kết quả mong đợi** | Xác nhận phản hồi HTTP và trạng thái giao dịch khớp chính xác hợp đồng nguồn. Đối chiếu subscription state, marker, expired event/outbox và số item xử lý; không expire user đã được gia hạn mới hơn. Xác nhận external service call count và payment/outbox effects đúng theo Expected; không để lộ service key/PAN/CVV. Expected theo source/acceptance: Transaction/save failure does not leave a partial EXPIRED status, marker, or expiration outbox event [Đối chiếu cho biến thể: SQL fixture=expired record plus later active renewal — eligible=True; laterRenewal=True; schedule=cancel before save] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: SubscriptionExpirationService.ProcessExpiredSubscriptionsAsync; SubscriptionExpirationWorker. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 56. BILL-EXPIRY-0056 — Worker quét hết hạn gói hội viên (`SubscriptionExpiry`) [SQL fixture=expired record plus later active renewal] — eligible=True; laterRenewal=True; schedule=SQL save failure [BILL-EXPIRY-0056]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 56 |
| 2 | **ID/Mã kiểm thử** | BILL-EXPIRY-0056 |
| 3 | **Tên kiểm thử** | Worker quét hết hạn gói hội viên (`SubscriptionExpiry`) [SQL fixture=expired record plus later active renewal] — eligible=True; laterRenewal=True; schedule=SQL save failure [BILL-EXPIRY-0056] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Subscription expiration worker' khi 'Time/state fixture × worker recovery schedule' bằng dữ liệu 'eligible=True; laterRenewal=True; schedule=SQL save failure'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Billing; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Frozen utcNow; SQL fixture=expired record plus later active renewal |
| 6 | **Các bước thực hiện** | 1) Khởi tạo service/worker/importer hoặc message harness theo trạng thái ở Môi trường kiểm thử; ghi lại số dòng, marker, cache key và queue trước thao tác. 2) Cấu hình RabbitMQ, clock, source database hoặc marker theo case; ghi message/table count ban đầu. 3) Thực hiện chính xác: Call ProcessExpiredSubscriptionsAsync or run worker harness; assert status, marker, outbox payload, emitted count and transaction state. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: SQL fixture=expired record plus later active renewal — eligible=True; laterRenewal=True; schedule=SQL save failure]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture: Frozen utcNow; SQL fixture=expired record plus later active renewal; case input: eligible=True; laterRenewal=True; schedule=SQL save failure; request data/action: Call ProcessExpiredSubscriptionsAsync or run worker harness; assert status, marker, outbox payload, emitted count and transaction state |
| 8 | **Kết quả mong đợi** | Xác nhận phản hồi HTTP và trạng thái giao dịch khớp chính xác hợp đồng nguồn. Đối chiếu subscription state, marker, expired event/outbox và số item xử lý; không expire user đã được gia hạn mới hơn. Xác nhận external service call count và payment/outbox effects đúng theo Expected; không để lộ service key/PAN/CVV. Expected theo source/acceptance: Transaction/save failure does not leave a partial EXPIRED status, marker, or expiration outbox event [Đối chiếu cho biến thể: SQL fixture=expired record plus later active renewal — eligible=True; laterRenewal=True; schedule=SQL save failure] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: SubscriptionExpirationService.ProcessExpiredSubscriptionsAsync; SubscriptionExpirationWorker. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 57. BILL-EXPIRY-0057 — Worker quét hết hạn gói hội viên (`SubscriptionExpiry`) [SQL fixture=expired record plus later active renewal] — eligible=True; laterRenewal=True; schedule=two workers start together [BILL-EXPIRY-0057]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 57 |
| 2 | **ID/Mã kiểm thử** | BILL-EXPIRY-0057 |
| 3 | **Tên kiểm thử** | Worker quét hết hạn gói hội viên (`SubscriptionExpiry`) [SQL fixture=expired record plus later active renewal] — eligible=True; laterRenewal=True; schedule=two workers start together [BILL-EXPIRY-0057] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Subscription expiration worker' khi 'Time/state fixture × worker recovery schedule' bằng dữ liệu 'eligible=True; laterRenewal=True; schedule=two workers start together'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Billing; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Frozen utcNow; SQL fixture=expired record plus later active renewal |
| 6 | **Các bước thực hiện** | 1) Khởi tạo service/worker/importer hoặc message harness theo trạng thái ở Môi trường kiểm thử; ghi lại số dòng, marker, cache key và queue trước thao tác. 2) Cấu hình RabbitMQ, clock, source database hoặc marker theo case; ghi message/table count ban đầu. 3) Thực hiện chính xác: Call ProcessExpiredSubscriptionsAsync or run worker harness; assert status, marker, outbox payload, emitted count and transaction state. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: SQL fixture=expired record plus later active renewal — eligible=True; laterRenewal=True; schedule=two workers start together]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture: Frozen utcNow; SQL fixture=expired record plus later active renewal; case input: eligible=True; laterRenewal=True; schedule=two workers start together; request data/action: Call ProcessExpiredSubscriptionsAsync or run worker harness; assert status, marker, outbox payload, emitted count and transaction state |
| 8 | **Kết quả mong đợi** | Xác nhận phản hồi HTTP và trạng thái giao dịch khớp chính xác hợp đồng nguồn. Đối chiếu subscription state, marker, expired event/outbox và số item xử lý; không expire user đã được gia hạn mới hơn. Xác nhận external service call count và payment/outbox effects đúng theo Expected; không để lộ service key/PAN/CVV. Expected theo source/acceptance: No duplicate marker/event under concurrent processing; renewal race is detected or serialized; report unique-key race if one worker fails [Đối chiếu cho biến thể: SQL fixture=expired record plus later active renewal — eligible=True; laterRenewal=True; schedule=two workers start together] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: SubscriptionExpirationService.ProcessExpiredSubscriptionsAsync; SubscriptionExpirationWorker. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 58. BILL-EXPIRY-0058 — Worker quét hết hạn gói hội viên (`SubscriptionExpiry`) [SQL fixture=expired record plus later active renewal] — eligible=True; laterRenewal=True; schedule=new renewal exists before scan [BILL-EXPIRY-0058]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 58 |
| 2 | **ID/Mã kiểm thử** | BILL-EXPIRY-0058 |
| 3 | **Tên kiểm thử** | Worker quét hết hạn gói hội viên (`SubscriptionExpiry`) [SQL fixture=expired record plus later active renewal] — eligible=True; laterRenewal=True; schedule=new renewal exists before scan [BILL-EXPIRY-0058] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Subscription expiration worker' khi 'Time/state fixture × worker recovery schedule' bằng dữ liệu 'eligible=True; laterRenewal=True; schedule=new renewal exists before scan'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Billing; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Frozen utcNow; SQL fixture=expired record plus later active renewal |
| 6 | **Các bước thực hiện** | 1) Khởi tạo service/worker/importer hoặc message harness theo trạng thái ở Môi trường kiểm thử; ghi lại số dòng, marker, cache key và queue trước thao tác. 2) Cấu hình RabbitMQ, clock, source database hoặc marker theo case; ghi message/table count ban đầu. 3) Thực hiện chính xác: Call ProcessExpiredSubscriptionsAsync or run worker harness; assert status, marker, outbox payload, emitted count and transaction state. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: SQL fixture=expired record plus later active renewal — eligible=True; laterRenewal=True; schedule=new renewal exists before scan]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture: Frozen utcNow; SQL fixture=expired record plus later active renewal; case input: eligible=True; laterRenewal=True; schedule=new renewal exists before scan; request data/action: Call ProcessExpiredSubscriptionsAsync or run worker harness; assert status, marker, outbox payload, emitted count and transaction state |
| 8 | **Kết quả mong đợi** | Xác nhận phản hồi HTTP và trạng thái giao dịch khớp chính xác hợp đồng nguồn. Đối chiếu subscription state, marker, expired event/outbox và số item xử lý; không expire user đã được gia hạn mới hơn. Xác nhận external service call count và payment/outbox effects đúng theo Expected; không để lộ service key/PAN/CVV. Expected theo source/acceptance: Mark elapsed subscription EXPIRED and create marker; suppress user expiration event when a later active renewal exists [Đối chiếu cho biến thể: SQL fixture=expired record plus later active renewal — eligible=True; laterRenewal=True; schedule=new renewal exists before scan] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: SubscriptionExpirationService.ProcessExpiredSubscriptionsAsync; SubscriptionExpirationWorker. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 59. BILL-EXPIRY-0059 — Worker quét hết hạn gói hội viên (`SubscriptionExpiry`) [SQL fixture=expired record plus later active renewal] — eligible=True; laterRenewal=True; schedule=renewal added after scan prefetch [BILL-EXPIRY-0059]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 59 |
| 2 | **ID/Mã kiểm thử** | BILL-EXPIRY-0059 |
| 3 | **Tên kiểm thử** | Worker quét hết hạn gói hội viên (`SubscriptionExpiry`) [SQL fixture=expired record plus later active renewal] — eligible=True; laterRenewal=True; schedule=renewal added after scan prefetch [BILL-EXPIRY-0059] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Subscription expiration worker' khi 'Time/state fixture × worker recovery schedule' bằng dữ liệu 'eligible=True; laterRenewal=True; schedule=renewal added after scan prefetch'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Billing; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Frozen utcNow; SQL fixture=expired record plus later active renewal |
| 6 | **Các bước thực hiện** | 1) Khởi tạo service/worker/importer hoặc message harness theo trạng thái ở Môi trường kiểm thử; ghi lại số dòng, marker, cache key và queue trước thao tác. 2) Cấu hình RabbitMQ, clock, source database hoặc marker theo case; ghi message/table count ban đầu. 3) Thực hiện chính xác: Call ProcessExpiredSubscriptionsAsync or run worker harness; assert status, marker, outbox payload, emitted count and transaction state. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: SQL fixture=expired record plus later active renewal — eligible=True; laterRenewal=True; schedule=renewal added after scan prefetch]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture: Frozen utcNow; SQL fixture=expired record plus later active renewal; case input: eligible=True; laterRenewal=True; schedule=renewal added after scan prefetch; request data/action: Call ProcessExpiredSubscriptionsAsync or run worker harness; assert status, marker, outbox payload, emitted count and transaction state |
| 8 | **Kết quả mong đợi** | Xác nhận phản hồi HTTP và trạng thái giao dịch khớp chính xác hợp đồng nguồn. Đối chiếu subscription state, marker, expired event/outbox và số item xử lý; không expire user đã được gia hạn mới hơn. Xác nhận external service call count và payment/outbox effects đúng theo Expected; không để lộ service key/PAN/CVV. Expected theo source/acceptance: No duplicate marker/event under concurrent processing; renewal race is detected or serialized; report unique-key race if one worker fails [Đối chiếu cho biến thể: SQL fixture=expired record plus later active renewal — eligible=True; laterRenewal=True; schedule=renewal added after scan prefetch] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: SubscriptionExpirationService.ProcessExpiredSubscriptionsAsync; SubscriptionExpirationWorker. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 60. BILL-EXPIRY-0060 — Worker quét hết hạn gói hội viên (`SubscriptionExpiry`) [SQL fixture=expired record plus later active renewal] — eligible=True; laterRenewal=True; schedule=drain next batch after 50-row limit [BILL-EXPIRY-0060]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 60 |
| 2 | **ID/Mã kiểm thử** | BILL-EXPIRY-0060 |
| 3 | **Tên kiểm thử** | Worker quét hết hạn gói hội viên (`SubscriptionExpiry`) [SQL fixture=expired record plus later active renewal] — eligible=True; laterRenewal=True; schedule=drain next batch after 50-row limit [BILL-EXPIRY-0060] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Subscription expiration worker' khi 'Time/state fixture × worker recovery schedule' bằng dữ liệu 'eligible=True; laterRenewal=True; schedule=drain next batch after 50-row limit'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Billing; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Frozen utcNow; SQL fixture=expired record plus later active renewal |
| 6 | **Các bước thực hiện** | 1) Khởi tạo service/worker/importer hoặc message harness theo trạng thái ở Môi trường kiểm thử; ghi lại số dòng, marker, cache key và queue trước thao tác. 2) Cấu hình RabbitMQ, clock, source database hoặc marker theo case; ghi message/table count ban đầu. 3) Thực hiện chính xác: Call ProcessExpiredSubscriptionsAsync or run worker harness; assert status, marker, outbox payload, emitted count and transaction state. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: SQL fixture=expired record plus later active renewal — eligible=True; laterRenewal=True; schedule=drain next batch after 50-row limit]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture: Frozen utcNow; SQL fixture=expired record plus later active renewal; case input: eligible=True; laterRenewal=True; schedule=drain next batch after 50-row limit; request data/action: Call ProcessExpiredSubscriptionsAsync or run worker harness; assert status, marker, outbox payload, emitted count and transaction state |
| 8 | **Kết quả mong đợi** | Xác nhận phản hồi HTTP và trạng thái giao dịch khớp chính xác hợp đồng nguồn. Đối chiếu subscription state, marker, expired event/outbox và số item xử lý; không expire user đã được gia hạn mới hơn. Xác nhận external service call count và payment/outbox effects đúng theo Expected; không để lộ service key/PAN/CVV. Expected theo source/acceptance: Mark elapsed subscription EXPIRED and create marker; suppress user expiration event when a later active renewal exists [Đối chiếu cho biến thể: SQL fixture=expired record plus later active renewal — eligible=True; laterRenewal=True; schedule=drain next batch after 50-row limit] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: SubscriptionExpirationService.ProcessExpiredSubscriptionsAsync; SubscriptionExpirationWorker. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 61. BILL-EXPIRY-0061 — Worker quét hết hạn gói hội viên (`SubscriptionExpiry`) [SQL fixture=two expired subscriptions for same user] — eligible=True; laterRenewal=False; schedule=single first scan [BILL-EXPIRY-0061]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 61 |
| 2 | **ID/Mã kiểm thử** | BILL-EXPIRY-0061 |
| 3 | **Tên kiểm thử** | Worker quét hết hạn gói hội viên (`SubscriptionExpiry`) [SQL fixture=two expired subscriptions for same user] — eligible=True; laterRenewal=False; schedule=single first scan [BILL-EXPIRY-0061] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Subscription expiration worker' khi 'Time/state fixture × worker recovery schedule' bằng dữ liệu 'eligible=True; laterRenewal=False; schedule=single first scan'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Billing; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Frozen utcNow; SQL fixture=two expired subscriptions for same user |
| 6 | **Các bước thực hiện** | 1) Khởi tạo service/worker/importer hoặc message harness theo trạng thái ở Môi trường kiểm thử; ghi lại số dòng, marker, cache key và queue trước thao tác. 2) Cấu hình RabbitMQ, clock, source database hoặc marker theo case; ghi message/table count ban đầu. 3) Thực hiện chính xác: Call ProcessExpiredSubscriptionsAsync or run worker harness; assert status, marker, outbox payload, emitted count and transaction state. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: SQL fixture=two expired subscriptions for same user — eligible=True; laterRenewal=False; schedule=single first scan]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture: Frozen utcNow; SQL fixture=two expired subscriptions for same user; case input: eligible=True; laterRenewal=False; schedule=single first scan; request data/action: Call ProcessExpiredSubscriptionsAsync or run worker harness; assert status, marker, outbox payload, emitted count and transaction state |
| 8 | **Kết quả mong đợi** | Xác nhận phản hồi HTTP và trạng thái giao dịch khớp chính xác hợp đồng nguồn. Đối chiếu subscription state, marker, expired event/outbox và số item xử lý; không expire user đã được gia hạn mới hơn. Xác nhận external service call count và payment/outbox effects đúng theo Expected; không để lộ service key/PAN/CVV. Expected theo source/acceptance: Every processed subscription gets EXPIRED status/marker; at most one expiration event per user in each batch [Đối chiếu cho biến thể: SQL fixture=two expired subscriptions for same user — eligible=True; laterRenewal=False; schedule=single first scan] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: SubscriptionExpirationService.ProcessExpiredSubscriptionsAsync; SubscriptionExpirationWorker. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 62. BILL-EXPIRY-0062 — Worker quét hết hạn gói hội viên (`SubscriptionExpiry`) [SQL fixture=two expired subscriptions for same user] — eligible=True; laterRenewal=False; schedule=repeat same clock [BILL-EXPIRY-0062]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 62 |
| 2 | **ID/Mã kiểm thử** | BILL-EXPIRY-0062 |
| 3 | **Tên kiểm thử** | Worker quét hết hạn gói hội viên (`SubscriptionExpiry`) [SQL fixture=two expired subscriptions for same user] — eligible=True; laterRenewal=False; schedule=repeat same clock [BILL-EXPIRY-0062] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Subscription expiration worker' khi 'Time/state fixture × worker recovery schedule' bằng dữ liệu 'eligible=True; laterRenewal=False; schedule=repeat same clock'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Billing; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Frozen utcNow; SQL fixture=two expired subscriptions for same user |
| 6 | **Các bước thực hiện** | 1) Khởi tạo service/worker/importer hoặc message harness theo trạng thái ở Môi trường kiểm thử; ghi lại số dòng, marker, cache key và queue trước thao tác. 2) Cấu hình RabbitMQ, clock, source database hoặc marker theo case; ghi message/table count ban đầu. 3) Thực hiện chính xác: Call ProcessExpiredSubscriptionsAsync or run worker harness; assert status, marker, outbox payload, emitted count and transaction state. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: SQL fixture=two expired subscriptions for same user — eligible=True; laterRenewal=False; schedule=repeat same clock]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture: Frozen utcNow; SQL fixture=two expired subscriptions for same user; case input: eligible=True; laterRenewal=False; schedule=repeat same clock; request data/action: Call ProcessExpiredSubscriptionsAsync or run worker harness; assert status, marker, outbox payload, emitted count and transaction state |
| 8 | **Kết quả mong đợi** | Xác nhận đúng kết quả worker/service; nếu không có HTTP response, ghi exception/retry/ACK. Đối chiếu subscription state, marker, expired event/outbox và số item xử lý; không expire user đã được gia hạn mới hơn. Xác nhận external service call count và payment/outbox effects đúng theo Expected; không để lộ service key/PAN/CVV. Expected theo source/acceptance: First committed scan creates marker and at most one user event; repeated scan emits 0 for already marked records [Đối chiếu cho biến thể: SQL fixture=two expired subscriptions for same user — eligible=True; laterRenewal=False; schedule=repeat same clock] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: SubscriptionExpirationService.ProcessExpiredSubscriptionsAsync; SubscriptionExpirationWorker. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 63. BILL-EXPIRY-0063 — Worker quét hết hạn gói hội viên (`SubscriptionExpiry`) [SQL fixture=two expired subscriptions for same user] — eligible=True; laterRenewal=False; schedule=repeat later clock [BILL-EXPIRY-0063]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 63 |
| 2 | **ID/Mã kiểm thử** | BILL-EXPIRY-0063 |
| 3 | **Tên kiểm thử** | Worker quét hết hạn gói hội viên (`SubscriptionExpiry`) [SQL fixture=two expired subscriptions for same user] — eligible=True; laterRenewal=False; schedule=repeat later clock [BILL-EXPIRY-0063] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Subscription expiration worker' khi 'Time/state fixture × worker recovery schedule' bằng dữ liệu 'eligible=True; laterRenewal=False; schedule=repeat later clock'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Billing; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Frozen utcNow; SQL fixture=two expired subscriptions for same user |
| 6 | **Các bước thực hiện** | 1) Khởi tạo service/worker/importer hoặc message harness theo trạng thái ở Môi trường kiểm thử; ghi lại số dòng, marker, cache key và queue trước thao tác. 2) Cấu hình RabbitMQ, clock, source database hoặc marker theo case; ghi message/table count ban đầu. 3) Thực hiện chính xác: Call ProcessExpiredSubscriptionsAsync or run worker harness; assert status, marker, outbox payload, emitted count and transaction state. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: SQL fixture=two expired subscriptions for same user — eligible=True; laterRenewal=False; schedule=repeat later clock]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture: Frozen utcNow; SQL fixture=two expired subscriptions for same user; case input: eligible=True; laterRenewal=False; schedule=repeat later clock; request data/action: Call ProcessExpiredSubscriptionsAsync or run worker harness; assert status, marker, outbox payload, emitted count and transaction state |
| 8 | **Kết quả mong đợi** | Xác nhận đúng kết quả worker/service; nếu không có HTTP response, ghi exception/retry/ACK. Đối chiếu subscription state, marker, expired event/outbox và số item xử lý; không expire user đã được gia hạn mới hơn. Xác nhận external service call count và payment/outbox effects đúng theo Expected; không để lộ service key/PAN/CVV. Expected theo source/acceptance: First committed scan creates marker and at most one user event; repeated scan emits 0 for already marked records [Đối chiếu cho biến thể: SQL fixture=two expired subscriptions for same user — eligible=True; laterRenewal=False; schedule=repeat later clock] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: SubscriptionExpirationService.ProcessExpiredSubscriptionsAsync; SubscriptionExpirationWorker. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 64. BILL-EXPIRY-0064 — Worker quét hết hạn gói hội viên (`SubscriptionExpiry`) [SQL fixture=two expired subscriptions for same user] — eligible=True; laterRenewal=False; schedule=host restart after commit [BILL-EXPIRY-0064]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 64 |
| 2 | **ID/Mã kiểm thử** | BILL-EXPIRY-0064 |
| 3 | **Tên kiểm thử** | Worker quét hết hạn gói hội viên (`SubscriptionExpiry`) [SQL fixture=two expired subscriptions for same user] — eligible=True; laterRenewal=False; schedule=host restart after commit [BILL-EXPIRY-0064] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Subscription expiration worker' khi 'Time/state fixture × worker recovery schedule' bằng dữ liệu 'eligible=True; laterRenewal=False; schedule=host restart after commit'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Billing; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Frozen utcNow; SQL fixture=two expired subscriptions for same user |
| 6 | **Các bước thực hiện** | 1) Khởi tạo service/worker/importer hoặc message harness theo trạng thái ở Môi trường kiểm thử; ghi lại số dòng, marker, cache key và queue trước thao tác. 2) Cấu hình RabbitMQ, clock, source database hoặc marker theo case; ghi message/table count ban đầu. 3) Thực hiện chính xác: Call ProcessExpiredSubscriptionsAsync or run worker harness; assert status, marker, outbox payload, emitted count and transaction state. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: SQL fixture=two expired subscriptions for same user — eligible=True; laterRenewal=False; schedule=host restart after commit]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture: Frozen utcNow; SQL fixture=two expired subscriptions for same user; case input: eligible=True; laterRenewal=False; schedule=host restart after commit; request data/action: Call ProcessExpiredSubscriptionsAsync or run worker harness; assert status, marker, outbox payload, emitted count and transaction state |
| 8 | **Kết quả mong đợi** | Xác nhận phản hồi HTTP và trạng thái giao dịch khớp chính xác hợp đồng nguồn. Đối chiếu subscription state, marker, expired event/outbox và số item xử lý; không expire user đã được gia hạn mới hơn. Xác nhận external service call count và payment/outbox effects đúng theo Expected; không để lộ service key/PAN/CVV. Expected theo source/acceptance: Every processed subscription gets EXPIRED status/marker; at most one expiration event per user in each batch [Đối chiếu cho biến thể: SQL fixture=two expired subscriptions for same user — eligible=True; laterRenewal=False; schedule=host restart after commit] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: SubscriptionExpirationService.ProcessExpiredSubscriptionsAsync; SubscriptionExpirationWorker. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 65. BILL-EXPIRY-0065 — Worker quét hết hạn gói hội viên (`SubscriptionExpiry`) [SQL fixture=two expired subscriptions for same user] — eligible=True; laterRenewal=False; schedule=cancel before save [BILL-EXPIRY-0065]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 65 |
| 2 | **ID/Mã kiểm thử** | BILL-EXPIRY-0065 |
| 3 | **Tên kiểm thử** | Worker quét hết hạn gói hội viên (`SubscriptionExpiry`) [SQL fixture=two expired subscriptions for same user] — eligible=True; laterRenewal=False; schedule=cancel before save [BILL-EXPIRY-0065] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Subscription expiration worker' khi 'Time/state fixture × worker recovery schedule' bằng dữ liệu 'eligible=True; laterRenewal=False; schedule=cancel before save'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Billing; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Frozen utcNow; SQL fixture=two expired subscriptions for same user |
| 6 | **Các bước thực hiện** | 1) Khởi tạo service/worker/importer hoặc message harness theo trạng thái ở Môi trường kiểm thử; ghi lại số dòng, marker, cache key và queue trước thao tác. 2) Cấu hình RabbitMQ, clock, source database hoặc marker theo case; ghi message/table count ban đầu. 3) Thực hiện chính xác: Call ProcessExpiredSubscriptionsAsync or run worker harness; assert status, marker, outbox payload, emitted count and transaction state. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: SQL fixture=two expired subscriptions for same user — eligible=True; laterRenewal=False; schedule=cancel before save]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture: Frozen utcNow; SQL fixture=two expired subscriptions for same user; case input: eligible=True; laterRenewal=False; schedule=cancel before save; request data/action: Call ProcessExpiredSubscriptionsAsync or run worker harness; assert status, marker, outbox payload, emitted count and transaction state |
| 8 | **Kết quả mong đợi** | Xác nhận phản hồi HTTP và trạng thái giao dịch khớp chính xác hợp đồng nguồn. Đối chiếu subscription state, marker, expired event/outbox và số item xử lý; không expire user đã được gia hạn mới hơn. Xác nhận external service call count và payment/outbox effects đúng theo Expected; không để lộ service key/PAN/CVV. Expected theo source/acceptance: Transaction/save failure does not leave a partial EXPIRED status, marker, or expiration outbox event [Đối chiếu cho biến thể: SQL fixture=two expired subscriptions for same user — eligible=True; laterRenewal=False; schedule=cancel before save] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: SubscriptionExpirationService.ProcessExpiredSubscriptionsAsync; SubscriptionExpirationWorker. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 66. BILL-EXPIRY-0066 — Worker quét hết hạn gói hội viên (`SubscriptionExpiry`) [SQL fixture=two expired subscriptions for same user] — eligible=True; laterRenewal=False; schedule=SQL save failure [BILL-EXPIRY-0066]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 66 |
| 2 | **ID/Mã kiểm thử** | BILL-EXPIRY-0066 |
| 3 | **Tên kiểm thử** | Worker quét hết hạn gói hội viên (`SubscriptionExpiry`) [SQL fixture=two expired subscriptions for same user] — eligible=True; laterRenewal=False; schedule=SQL save failure [BILL-EXPIRY-0066] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Subscription expiration worker' khi 'Time/state fixture × worker recovery schedule' bằng dữ liệu 'eligible=True; laterRenewal=False; schedule=SQL save failure'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Billing; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Frozen utcNow; SQL fixture=two expired subscriptions for same user |
| 6 | **Các bước thực hiện** | 1) Khởi tạo service/worker/importer hoặc message harness theo trạng thái ở Môi trường kiểm thử; ghi lại số dòng, marker, cache key và queue trước thao tác. 2) Cấu hình RabbitMQ, clock, source database hoặc marker theo case; ghi message/table count ban đầu. 3) Thực hiện chính xác: Call ProcessExpiredSubscriptionsAsync or run worker harness; assert status, marker, outbox payload, emitted count and transaction state. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: SQL fixture=two expired subscriptions for same user — eligible=True; laterRenewal=False; schedule=SQL save failure]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture: Frozen utcNow; SQL fixture=two expired subscriptions for same user; case input: eligible=True; laterRenewal=False; schedule=SQL save failure; request data/action: Call ProcessExpiredSubscriptionsAsync or run worker harness; assert status, marker, outbox payload, emitted count and transaction state |
| 8 | **Kết quả mong đợi** | Xác nhận phản hồi HTTP và trạng thái giao dịch khớp chính xác hợp đồng nguồn. Đối chiếu subscription state, marker, expired event/outbox và số item xử lý; không expire user đã được gia hạn mới hơn. Xác nhận external service call count và payment/outbox effects đúng theo Expected; không để lộ service key/PAN/CVV. Expected theo source/acceptance: Transaction/save failure does not leave a partial EXPIRED status, marker, or expiration outbox event [Đối chiếu cho biến thể: SQL fixture=two expired subscriptions for same user — eligible=True; laterRenewal=False; schedule=SQL save failure] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: SubscriptionExpirationService.ProcessExpiredSubscriptionsAsync; SubscriptionExpirationWorker. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 67. BILL-EXPIRY-0067 — Worker quét hết hạn gói hội viên (`SubscriptionExpiry`) [SQL fixture=two expired subscriptions for same user] — eligible=True; laterRenewal=False; schedule=two workers start together [BILL-EXPIRY-0067]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 67 |
| 2 | **ID/Mã kiểm thử** | BILL-EXPIRY-0067 |
| 3 | **Tên kiểm thử** | Worker quét hết hạn gói hội viên (`SubscriptionExpiry`) [SQL fixture=two expired subscriptions for same user] — eligible=True; laterRenewal=False; schedule=two workers start together [BILL-EXPIRY-0067] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Subscription expiration worker' khi 'Time/state fixture × worker recovery schedule' bằng dữ liệu 'eligible=True; laterRenewal=False; schedule=two workers start together'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Billing; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Frozen utcNow; SQL fixture=two expired subscriptions for same user |
| 6 | **Các bước thực hiện** | 1) Khởi tạo service/worker/importer hoặc message harness theo trạng thái ở Môi trường kiểm thử; ghi lại số dòng, marker, cache key và queue trước thao tác. 2) Cấu hình RabbitMQ, clock, source database hoặc marker theo case; ghi message/table count ban đầu. 3) Thực hiện chính xác: Call ProcessExpiredSubscriptionsAsync or run worker harness; assert status, marker, outbox payload, emitted count and transaction state. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: SQL fixture=two expired subscriptions for same user — eligible=True; laterRenewal=False; schedule=two workers start together]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture: Frozen utcNow; SQL fixture=two expired subscriptions for same user; case input: eligible=True; laterRenewal=False; schedule=two workers start together; request data/action: Call ProcessExpiredSubscriptionsAsync or run worker harness; assert status, marker, outbox payload, emitted count and transaction state |
| 8 | **Kết quả mong đợi** | Xác nhận phản hồi HTTP và trạng thái giao dịch khớp chính xác hợp đồng nguồn. Đối chiếu subscription state, marker, expired event/outbox và số item xử lý; không expire user đã được gia hạn mới hơn. Xác nhận external service call count và payment/outbox effects đúng theo Expected; không để lộ service key/PAN/CVV. Expected theo source/acceptance: No duplicate marker/event under concurrent processing; renewal race is detected or serialized; report unique-key race if one worker fails [Đối chiếu cho biến thể: SQL fixture=two expired subscriptions for same user — eligible=True; laterRenewal=False; schedule=two workers start together] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: SubscriptionExpirationService.ProcessExpiredSubscriptionsAsync; SubscriptionExpirationWorker. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 68. BILL-EXPIRY-0068 — Worker quét hết hạn gói hội viên (`SubscriptionExpiry`) [SQL fixture=two expired subscriptions for same user] — eligible=True; laterRenewal=False; schedule=new renewal exists before scan [BILL-EXPIRY-0068]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 68 |
| 2 | **ID/Mã kiểm thử** | BILL-EXPIRY-0068 |
| 3 | **Tên kiểm thử** | Worker quét hết hạn gói hội viên (`SubscriptionExpiry`) [SQL fixture=two expired subscriptions for same user] — eligible=True; laterRenewal=False; schedule=new renewal exists before scan [BILL-EXPIRY-0068] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Subscription expiration worker' khi 'Time/state fixture × worker recovery schedule' bằng dữ liệu 'eligible=True; laterRenewal=False; schedule=new renewal exists before scan'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Billing; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Frozen utcNow; SQL fixture=two expired subscriptions for same user |
| 6 | **Các bước thực hiện** | 1) Khởi tạo service/worker/importer hoặc message harness theo trạng thái ở Môi trường kiểm thử; ghi lại số dòng, marker, cache key và queue trước thao tác. 2) Cấu hình RabbitMQ, clock, source database hoặc marker theo case; ghi message/table count ban đầu. 3) Thực hiện chính xác: Call ProcessExpiredSubscriptionsAsync or run worker harness; assert status, marker, outbox payload, emitted count and transaction state. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: SQL fixture=two expired subscriptions for same user — eligible=True; laterRenewal=False; schedule=new renewal exists before scan]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture: Frozen utcNow; SQL fixture=two expired subscriptions for same user; case input: eligible=True; laterRenewal=False; schedule=new renewal exists before scan; request data/action: Call ProcessExpiredSubscriptionsAsync or run worker harness; assert status, marker, outbox payload, emitted count and transaction state |
| 8 | **Kết quả mong đợi** | Xác nhận phản hồi HTTP và trạng thái giao dịch khớp chính xác hợp đồng nguồn. Đối chiếu subscription state, marker, expired event/outbox và số item xử lý; không expire user đã được gia hạn mới hơn. Xác nhận external service call count và payment/outbox effects đúng theo Expected; không để lộ service key/PAN/CVV. Expected theo source/acceptance: Every processed subscription gets EXPIRED status/marker; at most one expiration event per user in each batch [Đối chiếu cho biến thể: SQL fixture=two expired subscriptions for same user — eligible=True; laterRenewal=False; schedule=new renewal exists before scan] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: SubscriptionExpirationService.ProcessExpiredSubscriptionsAsync; SubscriptionExpirationWorker. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 69. BILL-EXPIRY-0069 — Worker quét hết hạn gói hội viên (`SubscriptionExpiry`) [SQL fixture=two expired subscriptions for same user] — eligible=True; laterRenewal=False; schedule=renewal added after scan prefetch [BILL-EXPIRY-0069]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 69 |
| 2 | **ID/Mã kiểm thử** | BILL-EXPIRY-0069 |
| 3 | **Tên kiểm thử** | Worker quét hết hạn gói hội viên (`SubscriptionExpiry`) [SQL fixture=two expired subscriptions for same user] — eligible=True; laterRenewal=False; schedule=renewal added after scan prefetch [BILL-EXPIRY-0069] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Subscription expiration worker' khi 'Time/state fixture × worker recovery schedule' bằng dữ liệu 'eligible=True; laterRenewal=False; schedule=renewal added after scan prefetch'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Billing; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Frozen utcNow; SQL fixture=two expired subscriptions for same user |
| 6 | **Các bước thực hiện** | 1) Khởi tạo service/worker/importer hoặc message harness theo trạng thái ở Môi trường kiểm thử; ghi lại số dòng, marker, cache key và queue trước thao tác. 2) Cấu hình RabbitMQ, clock, source database hoặc marker theo case; ghi message/table count ban đầu. 3) Thực hiện chính xác: Call ProcessExpiredSubscriptionsAsync or run worker harness; assert status, marker, outbox payload, emitted count and transaction state. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: SQL fixture=two expired subscriptions for same user — eligible=True; laterRenewal=False; schedule=renewal added after scan prefetch]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture: Frozen utcNow; SQL fixture=two expired subscriptions for same user; case input: eligible=True; laterRenewal=False; schedule=renewal added after scan prefetch; request data/action: Call ProcessExpiredSubscriptionsAsync or run worker harness; assert status, marker, outbox payload, emitted count and transaction state |
| 8 | **Kết quả mong đợi** | Xác nhận phản hồi HTTP và trạng thái giao dịch khớp chính xác hợp đồng nguồn. Đối chiếu subscription state, marker, expired event/outbox và số item xử lý; không expire user đã được gia hạn mới hơn. Xác nhận external service call count và payment/outbox effects đúng theo Expected; không để lộ service key/PAN/CVV. Expected theo source/acceptance: No duplicate marker/event under concurrent processing; renewal race is detected or serialized; report unique-key race if one worker fails [Đối chiếu cho biến thể: SQL fixture=two expired subscriptions for same user — eligible=True; laterRenewal=False; schedule=renewal added after scan prefetch] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: SubscriptionExpirationService.ProcessExpiredSubscriptionsAsync; SubscriptionExpirationWorker. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 70. BILL-EXPIRY-0070 — Worker quét hết hạn gói hội viên (`SubscriptionExpiry`) [SQL fixture=two expired subscriptions for same user] — eligible=True; laterRenewal=False; schedule=drain next batch after 50-row limit [BILL-EXPIRY-0070]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 70 |
| 2 | **ID/Mã kiểm thử** | BILL-EXPIRY-0070 |
| 3 | **Tên kiểm thử** | Worker quét hết hạn gói hội viên (`SubscriptionExpiry`) [SQL fixture=two expired subscriptions for same user] — eligible=True; laterRenewal=False; schedule=drain next batch after 50-row limit [BILL-EXPIRY-0070] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Subscription expiration worker' khi 'Time/state fixture × worker recovery schedule' bằng dữ liệu 'eligible=True; laterRenewal=False; schedule=drain next batch after 50-row limit'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Billing; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Frozen utcNow; SQL fixture=two expired subscriptions for same user |
| 6 | **Các bước thực hiện** | 1) Khởi tạo service/worker/importer hoặc message harness theo trạng thái ở Môi trường kiểm thử; ghi lại số dòng, marker, cache key và queue trước thao tác. 2) Cấu hình RabbitMQ, clock, source database hoặc marker theo case; ghi message/table count ban đầu. 3) Thực hiện chính xác: Call ProcessExpiredSubscriptionsAsync or run worker harness; assert status, marker, outbox payload, emitted count and transaction state. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: SQL fixture=two expired subscriptions for same user — eligible=True; laterRenewal=False; schedule=drain next batch after 50-row limit]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture: Frozen utcNow; SQL fixture=two expired subscriptions for same user; case input: eligible=True; laterRenewal=False; schedule=drain next batch after 50-row limit; request data/action: Call ProcessExpiredSubscriptionsAsync or run worker harness; assert status, marker, outbox payload, emitted count and transaction state |
| 8 | **Kết quả mong đợi** | Xác nhận phản hồi HTTP và trạng thái giao dịch khớp chính xác hợp đồng nguồn. Đối chiếu subscription state, marker, expired event/outbox và số item xử lý; không expire user đã được gia hạn mới hơn. Xác nhận external service call count và payment/outbox effects đúng theo Expected; không để lộ service key/PAN/CVV. Expected theo source/acceptance: Process no more than 50 eligible rows per invocation; next invocation processes remaining rows without event duplication [Đối chiếu cho biến thể: SQL fixture=two expired subscriptions for same user — eligible=True; laterRenewal=False; schedule=drain next batch after 50-row limit] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: SubscriptionExpirationService.ProcessExpiredSubscriptionsAsync; SubscriptionExpirationWorker. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 71. BILL-EXPIRY-0071 — Worker quét hết hạn gói hội viên (`SubscriptionExpiry`) [SQL fixture=51 expired subscriptions for one user] — eligible=True; laterRenewal=False; schedule=single first scan [BILL-EXPIRY-0071]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 71 |
| 2 | **ID/Mã kiểm thử** | BILL-EXPIRY-0071 |
| 3 | **Tên kiểm thử** | Worker quét hết hạn gói hội viên (`SubscriptionExpiry`) [SQL fixture=51 expired subscriptions for one user] — eligible=True; laterRenewal=False; schedule=single first scan [BILL-EXPIRY-0071] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Subscription expiration worker' khi 'Time/state fixture × worker recovery schedule' bằng dữ liệu 'eligible=True; laterRenewal=False; schedule=single first scan'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Billing; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Frozen utcNow; SQL fixture=51 expired subscriptions for one user |
| 6 | **Các bước thực hiện** | 1) Khởi tạo service/worker/importer hoặc message harness theo trạng thái ở Môi trường kiểm thử; ghi lại số dòng, marker, cache key và queue trước thao tác. 2) Cấu hình RabbitMQ, clock, source database hoặc marker theo case; ghi message/table count ban đầu. 3) Thực hiện chính xác: Call ProcessExpiredSubscriptionsAsync or run worker harness; assert status, marker, outbox payload, emitted count and transaction state. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: SQL fixture=51 expired subscriptions for one user — eligible=True; laterRenewal=False; schedule=single first scan]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture: Frozen utcNow; SQL fixture=51 expired subscriptions for one user; case input: eligible=True; laterRenewal=False; schedule=single first scan; request data/action: Call ProcessExpiredSubscriptionsAsync or run worker harness; assert status, marker, outbox payload, emitted count and transaction state |
| 8 | **Kết quả mong đợi** | Xác nhận phản hồi HTTP và trạng thái giao dịch khớp chính xác hợp đồng nguồn. Đối chiếu subscription state, marker, expired event/outbox và số item xử lý; không expire user đã được gia hạn mới hơn. Xác nhận external service call count và payment/outbox effects đúng theo Expected; không để lộ service key/PAN/CVV. Expected theo source/acceptance: Every processed subscription gets EXPIRED status/marker; at most one expiration event per user in each batch [Đối chiếu cho biến thể: SQL fixture=51 expired subscriptions for one user — eligible=True; laterRenewal=False; schedule=single first scan] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: SubscriptionExpirationService.ProcessExpiredSubscriptionsAsync; SubscriptionExpirationWorker. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 72. BILL-EXPIRY-0072 — Worker quét hết hạn gói hội viên (`SubscriptionExpiry`) [SQL fixture=51 expired subscriptions for one user] — eligible=True; laterRenewal=False; schedule=repeat same clock [BILL-EXPIRY-0072]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 72 |
| 2 | **ID/Mã kiểm thử** | BILL-EXPIRY-0072 |
| 3 | **Tên kiểm thử** | Worker quét hết hạn gói hội viên (`SubscriptionExpiry`) [SQL fixture=51 expired subscriptions for one user] — eligible=True; laterRenewal=False; schedule=repeat same clock [BILL-EXPIRY-0072] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Subscription expiration worker' khi 'Time/state fixture × worker recovery schedule' bằng dữ liệu 'eligible=True; laterRenewal=False; schedule=repeat same clock'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Billing; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Frozen utcNow; SQL fixture=51 expired subscriptions for one user |
| 6 | **Các bước thực hiện** | 1) Khởi tạo service/worker/importer hoặc message harness theo trạng thái ở Môi trường kiểm thử; ghi lại số dòng, marker, cache key và queue trước thao tác. 2) Cấu hình RabbitMQ, clock, source database hoặc marker theo case; ghi message/table count ban đầu. 3) Thực hiện chính xác: Call ProcessExpiredSubscriptionsAsync or run worker harness; assert status, marker, outbox payload, emitted count and transaction state. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: SQL fixture=51 expired subscriptions for one user — eligible=True; laterRenewal=False; schedule=repeat same clock]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture: Frozen utcNow; SQL fixture=51 expired subscriptions for one user; case input: eligible=True; laterRenewal=False; schedule=repeat same clock; request data/action: Call ProcessExpiredSubscriptionsAsync or run worker harness; assert status, marker, outbox payload, emitted count and transaction state |
| 8 | **Kết quả mong đợi** | Xác nhận đúng kết quả worker/service; nếu không có HTTP response, ghi exception/retry/ACK. Đối chiếu subscription state, marker, expired event/outbox và số item xử lý; không expire user đã được gia hạn mới hơn. Xác nhận external service call count và payment/outbox effects đúng theo Expected; không để lộ service key/PAN/CVV. Expected theo source/acceptance: First committed scan creates marker and at most one user event; repeated scan emits 0 for already marked records [Đối chiếu cho biến thể: SQL fixture=51 expired subscriptions for one user — eligible=True; laterRenewal=False; schedule=repeat same clock] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: SubscriptionExpirationService.ProcessExpiredSubscriptionsAsync; SubscriptionExpirationWorker. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 73. BILL-EXPIRY-0073 — Worker quét hết hạn gói hội viên (`SubscriptionExpiry`) [SQL fixture=51 expired subscriptions for one user] — eligible=True; laterRenewal=False; schedule=repeat later clock [BILL-EXPIRY-0073]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 73 |
| 2 | **ID/Mã kiểm thử** | BILL-EXPIRY-0073 |
| 3 | **Tên kiểm thử** | Worker quét hết hạn gói hội viên (`SubscriptionExpiry`) [SQL fixture=51 expired subscriptions for one user] — eligible=True; laterRenewal=False; schedule=repeat later clock [BILL-EXPIRY-0073] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Subscription expiration worker' khi 'Time/state fixture × worker recovery schedule' bằng dữ liệu 'eligible=True; laterRenewal=False; schedule=repeat later clock'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Billing; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Frozen utcNow; SQL fixture=51 expired subscriptions for one user |
| 6 | **Các bước thực hiện** | 1) Khởi tạo service/worker/importer hoặc message harness theo trạng thái ở Môi trường kiểm thử; ghi lại số dòng, marker, cache key và queue trước thao tác. 2) Cấu hình RabbitMQ, clock, source database hoặc marker theo case; ghi message/table count ban đầu. 3) Thực hiện chính xác: Call ProcessExpiredSubscriptionsAsync or run worker harness; assert status, marker, outbox payload, emitted count and transaction state. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: SQL fixture=51 expired subscriptions for one user — eligible=True; laterRenewal=False; schedule=repeat later clock]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture: Frozen utcNow; SQL fixture=51 expired subscriptions for one user; case input: eligible=True; laterRenewal=False; schedule=repeat later clock; request data/action: Call ProcessExpiredSubscriptionsAsync or run worker harness; assert status, marker, outbox payload, emitted count and transaction state |
| 8 | **Kết quả mong đợi** | Xác nhận đúng kết quả worker/service; nếu không có HTTP response, ghi exception/retry/ACK. Đối chiếu subscription state, marker, expired event/outbox và số item xử lý; không expire user đã được gia hạn mới hơn. Xác nhận external service call count và payment/outbox effects đúng theo Expected; không để lộ service key/PAN/CVV. Expected theo source/acceptance: First committed scan creates marker and at most one user event; repeated scan emits 0 for already marked records [Đối chiếu cho biến thể: SQL fixture=51 expired subscriptions for one user — eligible=True; laterRenewal=False; schedule=repeat later clock] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: SubscriptionExpirationService.ProcessExpiredSubscriptionsAsync; SubscriptionExpirationWorker. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 74. BILL-EXPIRY-0074 — Worker quét hết hạn gói hội viên (`SubscriptionExpiry`) [SQL fixture=51 expired subscriptions for one user] — eligible=True; laterRenewal=False; schedule=host restart after commit [BILL-EXPIRY-0074]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 74 |
| 2 | **ID/Mã kiểm thử** | BILL-EXPIRY-0074 |
| 3 | **Tên kiểm thử** | Worker quét hết hạn gói hội viên (`SubscriptionExpiry`) [SQL fixture=51 expired subscriptions for one user] — eligible=True; laterRenewal=False; schedule=host restart after commit [BILL-EXPIRY-0074] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Subscription expiration worker' khi 'Time/state fixture × worker recovery schedule' bằng dữ liệu 'eligible=True; laterRenewal=False; schedule=host restart after commit'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Billing; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Frozen utcNow; SQL fixture=51 expired subscriptions for one user |
| 6 | **Các bước thực hiện** | 1) Khởi tạo service/worker/importer hoặc message harness theo trạng thái ở Môi trường kiểm thử; ghi lại số dòng, marker, cache key và queue trước thao tác. 2) Cấu hình RabbitMQ, clock, source database hoặc marker theo case; ghi message/table count ban đầu. 3) Thực hiện chính xác: Call ProcessExpiredSubscriptionsAsync or run worker harness; assert status, marker, outbox payload, emitted count and transaction state. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: SQL fixture=51 expired subscriptions for one user — eligible=True; laterRenewal=False; schedule=host restart after commit]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture: Frozen utcNow; SQL fixture=51 expired subscriptions for one user; case input: eligible=True; laterRenewal=False; schedule=host restart after commit; request data/action: Call ProcessExpiredSubscriptionsAsync or run worker harness; assert status, marker, outbox payload, emitted count and transaction state |
| 8 | **Kết quả mong đợi** | Xác nhận phản hồi HTTP và trạng thái giao dịch khớp chính xác hợp đồng nguồn. Đối chiếu subscription state, marker, expired event/outbox và số item xử lý; không expire user đã được gia hạn mới hơn. Xác nhận external service call count và payment/outbox effects đúng theo Expected; không để lộ service key/PAN/CVV. Expected theo source/acceptance: Every processed subscription gets EXPIRED status/marker; at most one expiration event per user in each batch [Đối chiếu cho biến thể: SQL fixture=51 expired subscriptions for one user — eligible=True; laterRenewal=False; schedule=host restart after commit] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: SubscriptionExpirationService.ProcessExpiredSubscriptionsAsync; SubscriptionExpirationWorker. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 75. BILL-EXPIRY-0075 — Worker quét hết hạn gói hội viên (`SubscriptionExpiry`) [SQL fixture=51 expired subscriptions for one user] — eligible=True; laterRenewal=False; schedule=cancel before save [BILL-EXPIRY-0075]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 75 |
| 2 | **ID/Mã kiểm thử** | BILL-EXPIRY-0075 |
| 3 | **Tên kiểm thử** | Worker quét hết hạn gói hội viên (`SubscriptionExpiry`) [SQL fixture=51 expired subscriptions for one user] — eligible=True; laterRenewal=False; schedule=cancel before save [BILL-EXPIRY-0075] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Subscription expiration worker' khi 'Time/state fixture × worker recovery schedule' bằng dữ liệu 'eligible=True; laterRenewal=False; schedule=cancel before save'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Billing; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Frozen utcNow; SQL fixture=51 expired subscriptions for one user |
| 6 | **Các bước thực hiện** | 1) Khởi tạo service/worker/importer hoặc message harness theo trạng thái ở Môi trường kiểm thử; ghi lại số dòng, marker, cache key và queue trước thao tác. 2) Cấu hình RabbitMQ, clock, source database hoặc marker theo case; ghi message/table count ban đầu. 3) Thực hiện chính xác: Call ProcessExpiredSubscriptionsAsync or run worker harness; assert status, marker, outbox payload, emitted count and transaction state. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: SQL fixture=51 expired subscriptions for one user — eligible=True; laterRenewal=False; schedule=cancel before save]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture: Frozen utcNow; SQL fixture=51 expired subscriptions for one user; case input: eligible=True; laterRenewal=False; schedule=cancel before save; request data/action: Call ProcessExpiredSubscriptionsAsync or run worker harness; assert status, marker, outbox payload, emitted count and transaction state |
| 8 | **Kết quả mong đợi** | Xác nhận phản hồi HTTP và trạng thái giao dịch khớp chính xác hợp đồng nguồn. Đối chiếu subscription state, marker, expired event/outbox và số item xử lý; không expire user đã được gia hạn mới hơn. Xác nhận external service call count và payment/outbox effects đúng theo Expected; không để lộ service key/PAN/CVV. Expected theo source/acceptance: Transaction/save failure does not leave a partial EXPIRED status, marker, or expiration outbox event [Đối chiếu cho biến thể: SQL fixture=51 expired subscriptions for one user — eligible=True; laterRenewal=False; schedule=cancel before save] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: SubscriptionExpirationService.ProcessExpiredSubscriptionsAsync; SubscriptionExpirationWorker. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 76. BILL-EXPIRY-0076 — Worker quét hết hạn gói hội viên (`SubscriptionExpiry`) [SQL fixture=51 expired subscriptions for one user] — eligible=True; laterRenewal=False; schedule=SQL save failure [BILL-EXPIRY-0076]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 76 |
| 2 | **ID/Mã kiểm thử** | BILL-EXPIRY-0076 |
| 3 | **Tên kiểm thử** | Worker quét hết hạn gói hội viên (`SubscriptionExpiry`) [SQL fixture=51 expired subscriptions for one user] — eligible=True; laterRenewal=False; schedule=SQL save failure [BILL-EXPIRY-0076] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Subscription expiration worker' khi 'Time/state fixture × worker recovery schedule' bằng dữ liệu 'eligible=True; laterRenewal=False; schedule=SQL save failure'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Billing; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Frozen utcNow; SQL fixture=51 expired subscriptions for one user |
| 6 | **Các bước thực hiện** | 1) Khởi tạo service/worker/importer hoặc message harness theo trạng thái ở Môi trường kiểm thử; ghi lại số dòng, marker, cache key và queue trước thao tác. 2) Cấu hình RabbitMQ, clock, source database hoặc marker theo case; ghi message/table count ban đầu. 3) Thực hiện chính xác: Call ProcessExpiredSubscriptionsAsync or run worker harness; assert status, marker, outbox payload, emitted count and transaction state. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: SQL fixture=51 expired subscriptions for one user — eligible=True; laterRenewal=False; schedule=SQL save failure]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture: Frozen utcNow; SQL fixture=51 expired subscriptions for one user; case input: eligible=True; laterRenewal=False; schedule=SQL save failure; request data/action: Call ProcessExpiredSubscriptionsAsync or run worker harness; assert status, marker, outbox payload, emitted count and transaction state |
| 8 | **Kết quả mong đợi** | Xác nhận phản hồi HTTP và trạng thái giao dịch khớp chính xác hợp đồng nguồn. Đối chiếu subscription state, marker, expired event/outbox và số item xử lý; không expire user đã được gia hạn mới hơn. Xác nhận external service call count và payment/outbox effects đúng theo Expected; không để lộ service key/PAN/CVV. Expected theo source/acceptance: Transaction/save failure does not leave a partial EXPIRED status, marker, or expiration outbox event [Đối chiếu cho biến thể: SQL fixture=51 expired subscriptions for one user — eligible=True; laterRenewal=False; schedule=SQL save failure] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: SubscriptionExpirationService.ProcessExpiredSubscriptionsAsync; SubscriptionExpirationWorker. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 77. BILL-EXPIRY-0077 — Worker quét hết hạn gói hội viên (`SubscriptionExpiry`) [SQL fixture=51 expired subscriptions for one user] — eligible=True; laterRenewal=False; schedule=two workers start together [BILL-EXPIRY-0077]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 77 |
| 2 | **ID/Mã kiểm thử** | BILL-EXPIRY-0077 |
| 3 | **Tên kiểm thử** | Worker quét hết hạn gói hội viên (`SubscriptionExpiry`) [SQL fixture=51 expired subscriptions for one user] — eligible=True; laterRenewal=False; schedule=two workers start together [BILL-EXPIRY-0077] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Subscription expiration worker' khi 'Time/state fixture × worker recovery schedule' bằng dữ liệu 'eligible=True; laterRenewal=False; schedule=two workers start together'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Billing; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Frozen utcNow; SQL fixture=51 expired subscriptions for one user |
| 6 | **Các bước thực hiện** | 1) Khởi tạo service/worker/importer hoặc message harness theo trạng thái ở Môi trường kiểm thử; ghi lại số dòng, marker, cache key và queue trước thao tác. 2) Cấu hình RabbitMQ, clock, source database hoặc marker theo case; ghi message/table count ban đầu. 3) Thực hiện chính xác: Call ProcessExpiredSubscriptionsAsync or run worker harness; assert status, marker, outbox payload, emitted count and transaction state. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: SQL fixture=51 expired subscriptions for one user — eligible=True; laterRenewal=False; schedule=two workers start together]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture: Frozen utcNow; SQL fixture=51 expired subscriptions for one user; case input: eligible=True; laterRenewal=False; schedule=two workers start together; request data/action: Call ProcessExpiredSubscriptionsAsync or run worker harness; assert status, marker, outbox payload, emitted count and transaction state |
| 8 | **Kết quả mong đợi** | Xác nhận phản hồi HTTP và trạng thái giao dịch khớp chính xác hợp đồng nguồn. Đối chiếu subscription state, marker, expired event/outbox và số item xử lý; không expire user đã được gia hạn mới hơn. Xác nhận external service call count và payment/outbox effects đúng theo Expected; không để lộ service key/PAN/CVV. Expected theo source/acceptance: No duplicate marker/event under concurrent processing; renewal race is detected or serialized; report unique-key race if one worker fails [Đối chiếu cho biến thể: SQL fixture=51 expired subscriptions for one user — eligible=True; laterRenewal=False; schedule=two workers start together] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: SubscriptionExpirationService.ProcessExpiredSubscriptionsAsync; SubscriptionExpirationWorker. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 78. BILL-EXPIRY-0078 — Worker quét hết hạn gói hội viên (`SubscriptionExpiry`) [SQL fixture=51 expired subscriptions for one user] — eligible=True; laterRenewal=False; schedule=new renewal exists before scan [BILL-EXPIRY-0078]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 78 |
| 2 | **ID/Mã kiểm thử** | BILL-EXPIRY-0078 |
| 3 | **Tên kiểm thử** | Worker quét hết hạn gói hội viên (`SubscriptionExpiry`) [SQL fixture=51 expired subscriptions for one user] — eligible=True; laterRenewal=False; schedule=new renewal exists before scan [BILL-EXPIRY-0078] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Subscription expiration worker' khi 'Time/state fixture × worker recovery schedule' bằng dữ liệu 'eligible=True; laterRenewal=False; schedule=new renewal exists before scan'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Billing; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Frozen utcNow; SQL fixture=51 expired subscriptions for one user |
| 6 | **Các bước thực hiện** | 1) Khởi tạo service/worker/importer hoặc message harness theo trạng thái ở Môi trường kiểm thử; ghi lại số dòng, marker, cache key và queue trước thao tác. 2) Cấu hình RabbitMQ, clock, source database hoặc marker theo case; ghi message/table count ban đầu. 3) Thực hiện chính xác: Call ProcessExpiredSubscriptionsAsync or run worker harness; assert status, marker, outbox payload, emitted count and transaction state. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: SQL fixture=51 expired subscriptions for one user — eligible=True; laterRenewal=False; schedule=new renewal exists before scan]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture: Frozen utcNow; SQL fixture=51 expired subscriptions for one user; case input: eligible=True; laterRenewal=False; schedule=new renewal exists before scan; request data/action: Call ProcessExpiredSubscriptionsAsync or run worker harness; assert status, marker, outbox payload, emitted count and transaction state |
| 8 | **Kết quả mong đợi** | Xác nhận phản hồi HTTP và trạng thái giao dịch khớp chính xác hợp đồng nguồn. Đối chiếu subscription state, marker, expired event/outbox và số item xử lý; không expire user đã được gia hạn mới hơn. Xác nhận external service call count và payment/outbox effects đúng theo Expected; không để lộ service key/PAN/CVV. Expected theo source/acceptance: Every processed subscription gets EXPIRED status/marker; at most one expiration event per user in each batch [Đối chiếu cho biến thể: SQL fixture=51 expired subscriptions for one user — eligible=True; laterRenewal=False; schedule=new renewal exists before scan] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: SubscriptionExpirationService.ProcessExpiredSubscriptionsAsync; SubscriptionExpirationWorker. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 79. BILL-EXPIRY-0079 — Worker quét hết hạn gói hội viên (`SubscriptionExpiry`) [SQL fixture=51 expired subscriptions for one user] — eligible=True; laterRenewal=False; schedule=renewal added after scan prefetch [BILL-EXPIRY-0079]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 79 |
| 2 | **ID/Mã kiểm thử** | BILL-EXPIRY-0079 |
| 3 | **Tên kiểm thử** | Worker quét hết hạn gói hội viên (`SubscriptionExpiry`) [SQL fixture=51 expired subscriptions for one user] — eligible=True; laterRenewal=False; schedule=renewal added after scan prefetch [BILL-EXPIRY-0079] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Subscription expiration worker' khi 'Time/state fixture × worker recovery schedule' bằng dữ liệu 'eligible=True; laterRenewal=False; schedule=renewal added after scan prefetch'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Billing; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Frozen utcNow; SQL fixture=51 expired subscriptions for one user |
| 6 | **Các bước thực hiện** | 1) Khởi tạo service/worker/importer hoặc message harness theo trạng thái ở Môi trường kiểm thử; ghi lại số dòng, marker, cache key và queue trước thao tác. 2) Cấu hình RabbitMQ, clock, source database hoặc marker theo case; ghi message/table count ban đầu. 3) Thực hiện chính xác: Call ProcessExpiredSubscriptionsAsync or run worker harness; assert status, marker, outbox payload, emitted count and transaction state. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: SQL fixture=51 expired subscriptions for one user — eligible=True; laterRenewal=False; schedule=renewal added after scan prefetch]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture: Frozen utcNow; SQL fixture=51 expired subscriptions for one user; case input: eligible=True; laterRenewal=False; schedule=renewal added after scan prefetch; request data/action: Call ProcessExpiredSubscriptionsAsync or run worker harness; assert status, marker, outbox payload, emitted count and transaction state |
| 8 | **Kết quả mong đợi** | Xác nhận phản hồi HTTP và trạng thái giao dịch khớp chính xác hợp đồng nguồn. Đối chiếu subscription state, marker, expired event/outbox và số item xử lý; không expire user đã được gia hạn mới hơn. Xác nhận external service call count và payment/outbox effects đúng theo Expected; không để lộ service key/PAN/CVV. Expected theo source/acceptance: No duplicate marker/event under concurrent processing; renewal race is detected or serialized; report unique-key race if one worker fails [Đối chiếu cho biến thể: SQL fixture=51 expired subscriptions for one user — eligible=True; laterRenewal=False; schedule=renewal added after scan prefetch] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: SubscriptionExpirationService.ProcessExpiredSubscriptionsAsync; SubscriptionExpirationWorker. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 80. BILL-EXPIRY-0080 — Worker quét hết hạn gói hội viên (`SubscriptionExpiry`) [SQL fixture=51 expired subscriptions for one user] — eligible=True; laterRenewal=False; schedule=drain next batch after 50-row limit [BILL-EXPIRY-0080]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 80 |
| 2 | **ID/Mã kiểm thử** | BILL-EXPIRY-0080 |
| 3 | **Tên kiểm thử** | Worker quét hết hạn gói hội viên (`SubscriptionExpiry`) [SQL fixture=51 expired subscriptions for one user] — eligible=True; laterRenewal=False; schedule=drain next batch after 50-row limit [BILL-EXPIRY-0080] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Subscription expiration worker' khi 'Time/state fixture × worker recovery schedule' bằng dữ liệu 'eligible=True; laterRenewal=False; schedule=drain next batch after 50-row limit'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Billing; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Frozen utcNow; SQL fixture=51 expired subscriptions for one user |
| 6 | **Các bước thực hiện** | 1) Khởi tạo service/worker/importer hoặc message harness theo trạng thái ở Môi trường kiểm thử; ghi lại số dòng, marker, cache key và queue trước thao tác. 2) Cấu hình RabbitMQ, clock, source database hoặc marker theo case; ghi message/table count ban đầu. 3) Thực hiện chính xác: Call ProcessExpiredSubscriptionsAsync or run worker harness; assert status, marker, outbox payload, emitted count and transaction state. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: SQL fixture=51 expired subscriptions for one user — eligible=True; laterRenewal=False; schedule=drain next batch after 50-row limit]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture: Frozen utcNow; SQL fixture=51 expired subscriptions for one user; case input: eligible=True; laterRenewal=False; schedule=drain next batch after 50-row limit; request data/action: Call ProcessExpiredSubscriptionsAsync or run worker harness; assert status, marker, outbox payload, emitted count and transaction state |
| 8 | **Kết quả mong đợi** | Xác nhận phản hồi HTTP và trạng thái giao dịch khớp chính xác hợp đồng nguồn. Đối chiếu subscription state, marker, expired event/outbox và số item xử lý; không expire user đã được gia hạn mới hơn. Xác nhận external service call count và payment/outbox effects đúng theo Expected; không để lộ service key/PAN/CVV. Expected theo source/acceptance: Process no more than 50 eligible rows per invocation; next invocation processes remaining rows without event duplication [Đối chiếu cho biến thể: SQL fixture=51 expired subscriptions for one user — eligible=True; laterRenewal=False; schedule=drain next batch after 50-row limit] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: SubscriptionExpirationService.ProcessExpiredSubscriptionsAsync; SubscriptionExpirationWorker. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 81. BILL-EXPIRY-0081 — Worker quét hết hạn gói hội viên (`SubscriptionExpiry`) [SQL fixture=51 expired subscriptions across users] — eligible=True; laterRenewal=False; schedule=single first scan [BILL-EXPIRY-0081]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 81 |
| 2 | **ID/Mã kiểm thử** | BILL-EXPIRY-0081 |
| 3 | **Tên kiểm thử** | Worker quét hết hạn gói hội viên (`SubscriptionExpiry`) [SQL fixture=51 expired subscriptions across users] — eligible=True; laterRenewal=False; schedule=single first scan [BILL-EXPIRY-0081] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Subscription expiration worker' khi 'Time/state fixture × worker recovery schedule' bằng dữ liệu 'eligible=True; laterRenewal=False; schedule=single first scan'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Billing; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Frozen utcNow; SQL fixture=51 expired subscriptions across users |
| 6 | **Các bước thực hiện** | 1) Khởi tạo service/worker/importer hoặc message harness theo trạng thái ở Môi trường kiểm thử; ghi lại số dòng, marker, cache key và queue trước thao tác. 2) Cấu hình RabbitMQ, clock, source database hoặc marker theo case; ghi message/table count ban đầu. 3) Thực hiện chính xác: Call ProcessExpiredSubscriptionsAsync or run worker harness; assert status, marker, outbox payload, emitted count and transaction state. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: SQL fixture=51 expired subscriptions across users — eligible=True; laterRenewal=False; schedule=single first scan]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture: Frozen utcNow; SQL fixture=51 expired subscriptions across users; case input: eligible=True; laterRenewal=False; schedule=single first scan; request data/action: Call ProcessExpiredSubscriptionsAsync or run worker harness; assert status, marker, outbox payload, emitted count and transaction state |
| 8 | **Kết quả mong đợi** | Xác nhận phản hồi HTTP và trạng thái giao dịch khớp chính xác hợp đồng nguồn. Đối chiếu subscription state, marker, expired event/outbox và số item xử lý; không expire user đã được gia hạn mới hơn. Xác nhận external service call count và payment/outbox effects đúng theo Expected; không để lộ service key/PAN/CVV. Expected theo source/acceptance: Every processed subscription gets EXPIRED status/marker; at most one expiration event per user in each batch [Đối chiếu cho biến thể: SQL fixture=51 expired subscriptions across users — eligible=True; laterRenewal=False; schedule=single first scan] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: SubscriptionExpirationService.ProcessExpiredSubscriptionsAsync; SubscriptionExpirationWorker. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 82. BILL-EXPIRY-0082 — Worker quét hết hạn gói hội viên (`SubscriptionExpiry`) [SQL fixture=51 expired subscriptions across users] — eligible=True; laterRenewal=False; schedule=repeat same clock [BILL-EXPIRY-0082]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 82 |
| 2 | **ID/Mã kiểm thử** | BILL-EXPIRY-0082 |
| 3 | **Tên kiểm thử** | Worker quét hết hạn gói hội viên (`SubscriptionExpiry`) [SQL fixture=51 expired subscriptions across users] — eligible=True; laterRenewal=False; schedule=repeat same clock [BILL-EXPIRY-0082] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Subscription expiration worker' khi 'Time/state fixture × worker recovery schedule' bằng dữ liệu 'eligible=True; laterRenewal=False; schedule=repeat same clock'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Billing; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Frozen utcNow; SQL fixture=51 expired subscriptions across users |
| 6 | **Các bước thực hiện** | 1) Khởi tạo service/worker/importer hoặc message harness theo trạng thái ở Môi trường kiểm thử; ghi lại số dòng, marker, cache key và queue trước thao tác. 2) Cấu hình RabbitMQ, clock, source database hoặc marker theo case; ghi message/table count ban đầu. 3) Thực hiện chính xác: Call ProcessExpiredSubscriptionsAsync or run worker harness; assert status, marker, outbox payload, emitted count and transaction state. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: SQL fixture=51 expired subscriptions across users — eligible=True; laterRenewal=False; schedule=repeat same clock]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture: Frozen utcNow; SQL fixture=51 expired subscriptions across users; case input: eligible=True; laterRenewal=False; schedule=repeat same clock; request data/action: Call ProcessExpiredSubscriptionsAsync or run worker harness; assert status, marker, outbox payload, emitted count and transaction state |
| 8 | **Kết quả mong đợi** | Xác nhận đúng kết quả worker/service; nếu không có HTTP response, ghi exception/retry/ACK. Đối chiếu subscription state, marker, expired event/outbox và số item xử lý; không expire user đã được gia hạn mới hơn. Xác nhận external service call count và payment/outbox effects đúng theo Expected; không để lộ service key/PAN/CVV. Expected theo source/acceptance: First committed scan creates marker and at most one user event; repeated scan emits 0 for already marked records [Đối chiếu cho biến thể: SQL fixture=51 expired subscriptions across users — eligible=True; laterRenewal=False; schedule=repeat same clock] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: SubscriptionExpirationService.ProcessExpiredSubscriptionsAsync; SubscriptionExpirationWorker. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 83. BILL-EXPIRY-0083 — Worker quét hết hạn gói hội viên (`SubscriptionExpiry`) [SQL fixture=51 expired subscriptions across users] — eligible=True; laterRenewal=False; schedule=repeat later clock [BILL-EXPIRY-0083]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 83 |
| 2 | **ID/Mã kiểm thử** | BILL-EXPIRY-0083 |
| 3 | **Tên kiểm thử** | Worker quét hết hạn gói hội viên (`SubscriptionExpiry`) [SQL fixture=51 expired subscriptions across users] — eligible=True; laterRenewal=False; schedule=repeat later clock [BILL-EXPIRY-0083] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Subscription expiration worker' khi 'Time/state fixture × worker recovery schedule' bằng dữ liệu 'eligible=True; laterRenewal=False; schedule=repeat later clock'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Billing; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Frozen utcNow; SQL fixture=51 expired subscriptions across users |
| 6 | **Các bước thực hiện** | 1) Khởi tạo service/worker/importer hoặc message harness theo trạng thái ở Môi trường kiểm thử; ghi lại số dòng, marker, cache key và queue trước thao tác. 2) Cấu hình RabbitMQ, clock, source database hoặc marker theo case; ghi message/table count ban đầu. 3) Thực hiện chính xác: Call ProcessExpiredSubscriptionsAsync or run worker harness; assert status, marker, outbox payload, emitted count and transaction state. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: SQL fixture=51 expired subscriptions across users — eligible=True; laterRenewal=False; schedule=repeat later clock]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture: Frozen utcNow; SQL fixture=51 expired subscriptions across users; case input: eligible=True; laterRenewal=False; schedule=repeat later clock; request data/action: Call ProcessExpiredSubscriptionsAsync or run worker harness; assert status, marker, outbox payload, emitted count and transaction state |
| 8 | **Kết quả mong đợi** | Xác nhận đúng kết quả worker/service; nếu không có HTTP response, ghi exception/retry/ACK. Đối chiếu subscription state, marker, expired event/outbox và số item xử lý; không expire user đã được gia hạn mới hơn. Xác nhận external service call count và payment/outbox effects đúng theo Expected; không để lộ service key/PAN/CVV. Expected theo source/acceptance: First committed scan creates marker and at most one user event; repeated scan emits 0 for already marked records [Đối chiếu cho biến thể: SQL fixture=51 expired subscriptions across users — eligible=True; laterRenewal=False; schedule=repeat later clock] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: SubscriptionExpirationService.ProcessExpiredSubscriptionsAsync; SubscriptionExpirationWorker. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 84. BILL-EXPIRY-0084 — Worker quét hết hạn gói hội viên (`SubscriptionExpiry`) [SQL fixture=51 expired subscriptions across users] — eligible=True; laterRenewal=False; schedule=host restart after commit [BILL-EXPIRY-0084]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 84 |
| 2 | **ID/Mã kiểm thử** | BILL-EXPIRY-0084 |
| 3 | **Tên kiểm thử** | Worker quét hết hạn gói hội viên (`SubscriptionExpiry`) [SQL fixture=51 expired subscriptions across users] — eligible=True; laterRenewal=False; schedule=host restart after commit [BILL-EXPIRY-0084] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Subscription expiration worker' khi 'Time/state fixture × worker recovery schedule' bằng dữ liệu 'eligible=True; laterRenewal=False; schedule=host restart after commit'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Billing; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Frozen utcNow; SQL fixture=51 expired subscriptions across users |
| 6 | **Các bước thực hiện** | 1) Khởi tạo service/worker/importer hoặc message harness theo trạng thái ở Môi trường kiểm thử; ghi lại số dòng, marker, cache key và queue trước thao tác. 2) Cấu hình RabbitMQ, clock, source database hoặc marker theo case; ghi message/table count ban đầu. 3) Thực hiện chính xác: Call ProcessExpiredSubscriptionsAsync or run worker harness; assert status, marker, outbox payload, emitted count and transaction state. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: SQL fixture=51 expired subscriptions across users — eligible=True; laterRenewal=False; schedule=host restart after commit]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture: Frozen utcNow; SQL fixture=51 expired subscriptions across users; case input: eligible=True; laterRenewal=False; schedule=host restart after commit; request data/action: Call ProcessExpiredSubscriptionsAsync or run worker harness; assert status, marker, outbox payload, emitted count and transaction state |
| 8 | **Kết quả mong đợi** | Xác nhận phản hồi HTTP và trạng thái giao dịch khớp chính xác hợp đồng nguồn. Đối chiếu subscription state, marker, expired event/outbox và số item xử lý; không expire user đã được gia hạn mới hơn. Xác nhận external service call count và payment/outbox effects đúng theo Expected; không để lộ service key/PAN/CVV. Expected theo source/acceptance: Every processed subscription gets EXPIRED status/marker; at most one expiration event per user in each batch [Đối chiếu cho biến thể: SQL fixture=51 expired subscriptions across users — eligible=True; laterRenewal=False; schedule=host restart after commit] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: SubscriptionExpirationService.ProcessExpiredSubscriptionsAsync; SubscriptionExpirationWorker. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 85. BILL-EXPIRY-0085 — Worker quét hết hạn gói hội viên (`SubscriptionExpiry`) [SQL fixture=51 expired subscriptions across users] — eligible=True; laterRenewal=False; schedule=cancel before save [BILL-EXPIRY-0085]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 85 |
| 2 | **ID/Mã kiểm thử** | BILL-EXPIRY-0085 |
| 3 | **Tên kiểm thử** | Worker quét hết hạn gói hội viên (`SubscriptionExpiry`) [SQL fixture=51 expired subscriptions across users] — eligible=True; laterRenewal=False; schedule=cancel before save [BILL-EXPIRY-0085] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Subscription expiration worker' khi 'Time/state fixture × worker recovery schedule' bằng dữ liệu 'eligible=True; laterRenewal=False; schedule=cancel before save'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Billing; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Frozen utcNow; SQL fixture=51 expired subscriptions across users |
| 6 | **Các bước thực hiện** | 1) Khởi tạo service/worker/importer hoặc message harness theo trạng thái ở Môi trường kiểm thử; ghi lại số dòng, marker, cache key và queue trước thao tác. 2) Cấu hình RabbitMQ, clock, source database hoặc marker theo case; ghi message/table count ban đầu. 3) Thực hiện chính xác: Call ProcessExpiredSubscriptionsAsync or run worker harness; assert status, marker, outbox payload, emitted count and transaction state. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: SQL fixture=51 expired subscriptions across users — eligible=True; laterRenewal=False; schedule=cancel before save]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture: Frozen utcNow; SQL fixture=51 expired subscriptions across users; case input: eligible=True; laterRenewal=False; schedule=cancel before save; request data/action: Call ProcessExpiredSubscriptionsAsync or run worker harness; assert status, marker, outbox payload, emitted count and transaction state |
| 8 | **Kết quả mong đợi** | Xác nhận phản hồi HTTP và trạng thái giao dịch khớp chính xác hợp đồng nguồn. Đối chiếu subscription state, marker, expired event/outbox và số item xử lý; không expire user đã được gia hạn mới hơn. Xác nhận external service call count và payment/outbox effects đúng theo Expected; không để lộ service key/PAN/CVV. Expected theo source/acceptance: Transaction/save failure does not leave a partial EXPIRED status, marker, or expiration outbox event [Đối chiếu cho biến thể: SQL fixture=51 expired subscriptions across users — eligible=True; laterRenewal=False; schedule=cancel before save] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: SubscriptionExpirationService.ProcessExpiredSubscriptionsAsync; SubscriptionExpirationWorker. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 86. BILL-EXPIRY-0086 — Worker quét hết hạn gói hội viên (`SubscriptionExpiry`) [SQL fixture=51 expired subscriptions across users] — eligible=True; laterRenewal=False; schedule=SQL save failure [BILL-EXPIRY-0086]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 86 |
| 2 | **ID/Mã kiểm thử** | BILL-EXPIRY-0086 |
| 3 | **Tên kiểm thử** | Worker quét hết hạn gói hội viên (`SubscriptionExpiry`) [SQL fixture=51 expired subscriptions across users] — eligible=True; laterRenewal=False; schedule=SQL save failure [BILL-EXPIRY-0086] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Subscription expiration worker' khi 'Time/state fixture × worker recovery schedule' bằng dữ liệu 'eligible=True; laterRenewal=False; schedule=SQL save failure'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Billing; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Frozen utcNow; SQL fixture=51 expired subscriptions across users |
| 6 | **Các bước thực hiện** | 1) Khởi tạo service/worker/importer hoặc message harness theo trạng thái ở Môi trường kiểm thử; ghi lại số dòng, marker, cache key và queue trước thao tác. 2) Cấu hình RabbitMQ, clock, source database hoặc marker theo case; ghi message/table count ban đầu. 3) Thực hiện chính xác: Call ProcessExpiredSubscriptionsAsync or run worker harness; assert status, marker, outbox payload, emitted count and transaction state. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: SQL fixture=51 expired subscriptions across users — eligible=True; laterRenewal=False; schedule=SQL save failure]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture: Frozen utcNow; SQL fixture=51 expired subscriptions across users; case input: eligible=True; laterRenewal=False; schedule=SQL save failure; request data/action: Call ProcessExpiredSubscriptionsAsync or run worker harness; assert status, marker, outbox payload, emitted count and transaction state |
| 8 | **Kết quả mong đợi** | Xác nhận phản hồi HTTP và trạng thái giao dịch khớp chính xác hợp đồng nguồn. Đối chiếu subscription state, marker, expired event/outbox và số item xử lý; không expire user đã được gia hạn mới hơn. Xác nhận external service call count và payment/outbox effects đúng theo Expected; không để lộ service key/PAN/CVV. Expected theo source/acceptance: Transaction/save failure does not leave a partial EXPIRED status, marker, or expiration outbox event [Đối chiếu cho biến thể: SQL fixture=51 expired subscriptions across users — eligible=True; laterRenewal=False; schedule=SQL save failure] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: SubscriptionExpirationService.ProcessExpiredSubscriptionsAsync; SubscriptionExpirationWorker. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 87. BILL-EXPIRY-0087 — Worker quét hết hạn gói hội viên (`SubscriptionExpiry`) [SQL fixture=51 expired subscriptions across users] — eligible=True; laterRenewal=False; schedule=two workers start together [BILL-EXPIRY-0087]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 87 |
| 2 | **ID/Mã kiểm thử** | BILL-EXPIRY-0087 |
| 3 | **Tên kiểm thử** | Worker quét hết hạn gói hội viên (`SubscriptionExpiry`) [SQL fixture=51 expired subscriptions across users] — eligible=True; laterRenewal=False; schedule=two workers start together [BILL-EXPIRY-0087] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Subscription expiration worker' khi 'Time/state fixture × worker recovery schedule' bằng dữ liệu 'eligible=True; laterRenewal=False; schedule=two workers start together'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Billing; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Frozen utcNow; SQL fixture=51 expired subscriptions across users |
| 6 | **Các bước thực hiện** | 1) Khởi tạo service/worker/importer hoặc message harness theo trạng thái ở Môi trường kiểm thử; ghi lại số dòng, marker, cache key và queue trước thao tác. 2) Cấu hình RabbitMQ, clock, source database hoặc marker theo case; ghi message/table count ban đầu. 3) Thực hiện chính xác: Call ProcessExpiredSubscriptionsAsync or run worker harness; assert status, marker, outbox payload, emitted count and transaction state. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: SQL fixture=51 expired subscriptions across users — eligible=True; laterRenewal=False; schedule=two workers start together]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture: Frozen utcNow; SQL fixture=51 expired subscriptions across users; case input: eligible=True; laterRenewal=False; schedule=two workers start together; request data/action: Call ProcessExpiredSubscriptionsAsync or run worker harness; assert status, marker, outbox payload, emitted count and transaction state |
| 8 | **Kết quả mong đợi** | Xác nhận phản hồi HTTP và trạng thái giao dịch khớp chính xác hợp đồng nguồn. Đối chiếu subscription state, marker, expired event/outbox và số item xử lý; không expire user đã được gia hạn mới hơn. Xác nhận external service call count và payment/outbox effects đúng theo Expected; không để lộ service key/PAN/CVV. Expected theo source/acceptance: No duplicate marker/event under concurrent processing; renewal race is detected or serialized; report unique-key race if one worker fails [Đối chiếu cho biến thể: SQL fixture=51 expired subscriptions across users — eligible=True; laterRenewal=False; schedule=two workers start together] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: SubscriptionExpirationService.ProcessExpiredSubscriptionsAsync; SubscriptionExpirationWorker. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 88. BILL-EXPIRY-0088 — Worker quét hết hạn gói hội viên (`SubscriptionExpiry`) [SQL fixture=51 expired subscriptions across users] — eligible=True; laterRenewal=False; schedule=new renewal exists before scan [BILL-EXPIRY-0088]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 88 |
| 2 | **ID/Mã kiểm thử** | BILL-EXPIRY-0088 |
| 3 | **Tên kiểm thử** | Worker quét hết hạn gói hội viên (`SubscriptionExpiry`) [SQL fixture=51 expired subscriptions across users] — eligible=True; laterRenewal=False; schedule=new renewal exists before scan [BILL-EXPIRY-0088] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Subscription expiration worker' khi 'Time/state fixture × worker recovery schedule' bằng dữ liệu 'eligible=True; laterRenewal=False; schedule=new renewal exists before scan'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Billing; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Frozen utcNow; SQL fixture=51 expired subscriptions across users |
| 6 | **Các bước thực hiện** | 1) Khởi tạo service/worker/importer hoặc message harness theo trạng thái ở Môi trường kiểm thử; ghi lại số dòng, marker, cache key và queue trước thao tác. 2) Cấu hình RabbitMQ, clock, source database hoặc marker theo case; ghi message/table count ban đầu. 3) Thực hiện chính xác: Call ProcessExpiredSubscriptionsAsync or run worker harness; assert status, marker, outbox payload, emitted count and transaction state. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: SQL fixture=51 expired subscriptions across users — eligible=True; laterRenewal=False; schedule=new renewal exists before scan]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture: Frozen utcNow; SQL fixture=51 expired subscriptions across users; case input: eligible=True; laterRenewal=False; schedule=new renewal exists before scan; request data/action: Call ProcessExpiredSubscriptionsAsync or run worker harness; assert status, marker, outbox payload, emitted count and transaction state |
| 8 | **Kết quả mong đợi** | Xác nhận phản hồi HTTP và trạng thái giao dịch khớp chính xác hợp đồng nguồn. Đối chiếu subscription state, marker, expired event/outbox và số item xử lý; không expire user đã được gia hạn mới hơn. Xác nhận external service call count và payment/outbox effects đúng theo Expected; không để lộ service key/PAN/CVV. Expected theo source/acceptance: Every processed subscription gets EXPIRED status/marker; at most one expiration event per user in each batch [Đối chiếu cho biến thể: SQL fixture=51 expired subscriptions across users — eligible=True; laterRenewal=False; schedule=new renewal exists before scan] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: SubscriptionExpirationService.ProcessExpiredSubscriptionsAsync; SubscriptionExpirationWorker. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 89. BILL-EXPIRY-0089 — Worker quét hết hạn gói hội viên (`SubscriptionExpiry`) [SQL fixture=51 expired subscriptions across users] — eligible=True; laterRenewal=False; schedule=renewal added after scan prefetch [BILL-EXPIRY-0089]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 89 |
| 2 | **ID/Mã kiểm thử** | BILL-EXPIRY-0089 |
| 3 | **Tên kiểm thử** | Worker quét hết hạn gói hội viên (`SubscriptionExpiry`) [SQL fixture=51 expired subscriptions across users] — eligible=True; laterRenewal=False; schedule=renewal added after scan prefetch [BILL-EXPIRY-0089] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Subscription expiration worker' khi 'Time/state fixture × worker recovery schedule' bằng dữ liệu 'eligible=True; laterRenewal=False; schedule=renewal added after scan prefetch'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Billing; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Frozen utcNow; SQL fixture=51 expired subscriptions across users |
| 6 | **Các bước thực hiện** | 1) Khởi tạo service/worker/importer hoặc message harness theo trạng thái ở Môi trường kiểm thử; ghi lại số dòng, marker, cache key và queue trước thao tác. 2) Cấu hình RabbitMQ, clock, source database hoặc marker theo case; ghi message/table count ban đầu. 3) Thực hiện chính xác: Call ProcessExpiredSubscriptionsAsync or run worker harness; assert status, marker, outbox payload, emitted count and transaction state. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: SQL fixture=51 expired subscriptions across users — eligible=True; laterRenewal=False; schedule=renewal added after scan prefetch]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture: Frozen utcNow; SQL fixture=51 expired subscriptions across users; case input: eligible=True; laterRenewal=False; schedule=renewal added after scan prefetch; request data/action: Call ProcessExpiredSubscriptionsAsync or run worker harness; assert status, marker, outbox payload, emitted count and transaction state |
| 8 | **Kết quả mong đợi** | Xác nhận phản hồi HTTP và trạng thái giao dịch khớp chính xác hợp đồng nguồn. Đối chiếu subscription state, marker, expired event/outbox và số item xử lý; không expire user đã được gia hạn mới hơn. Xác nhận external service call count và payment/outbox effects đúng theo Expected; không để lộ service key/PAN/CVV. Expected theo source/acceptance: No duplicate marker/event under concurrent processing; renewal race is detected or serialized; report unique-key race if one worker fails [Đối chiếu cho biến thể: SQL fixture=51 expired subscriptions across users — eligible=True; laterRenewal=False; schedule=renewal added after scan prefetch] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: SubscriptionExpirationService.ProcessExpiredSubscriptionsAsync; SubscriptionExpirationWorker. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 90. BILL-EXPIRY-0090 — Worker quét hết hạn gói hội viên (`SubscriptionExpiry`) [SQL fixture=51 expired subscriptions across users] — eligible=True; laterRenewal=False; schedule=drain next batch after 50-row limit [BILL-EXPIRY-0090]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 90 |
| 2 | **ID/Mã kiểm thử** | BILL-EXPIRY-0090 |
| 3 | **Tên kiểm thử** | Worker quét hết hạn gói hội viên (`SubscriptionExpiry`) [SQL fixture=51 expired subscriptions across users] — eligible=True; laterRenewal=False; schedule=drain next batch after 50-row limit [BILL-EXPIRY-0090] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Subscription expiration worker' khi 'Time/state fixture × worker recovery schedule' bằng dữ liệu 'eligible=True; laterRenewal=False; schedule=drain next batch after 50-row limit'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Billing; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Frozen utcNow; SQL fixture=51 expired subscriptions across users |
| 6 | **Các bước thực hiện** | 1) Khởi tạo service/worker/importer hoặc message harness theo trạng thái ở Môi trường kiểm thử; ghi lại số dòng, marker, cache key và queue trước thao tác. 2) Cấu hình RabbitMQ, clock, source database hoặc marker theo case; ghi message/table count ban đầu. 3) Thực hiện chính xác: Call ProcessExpiredSubscriptionsAsync or run worker harness; assert status, marker, outbox payload, emitted count and transaction state. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: SQL fixture=51 expired subscriptions across users — eligible=True; laterRenewal=False; schedule=drain next batch after 50-row limit]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture: Frozen utcNow; SQL fixture=51 expired subscriptions across users; case input: eligible=True; laterRenewal=False; schedule=drain next batch after 50-row limit; request data/action: Call ProcessExpiredSubscriptionsAsync or run worker harness; assert status, marker, outbox payload, emitted count and transaction state |
| 8 | **Kết quả mong đợi** | Xác nhận phản hồi HTTP và trạng thái giao dịch khớp chính xác hợp đồng nguồn. Đối chiếu subscription state, marker, expired event/outbox và số item xử lý; không expire user đã được gia hạn mới hơn. Xác nhận external service call count và payment/outbox effects đúng theo Expected; không để lộ service key/PAN/CVV. Expected theo source/acceptance: Process no more than 50 eligible rows per invocation; next invocation processes remaining rows without event duplication [Đối chiếu cho biến thể: SQL fixture=51 expired subscriptions across users — eligible=True; laterRenewal=False; schedule=drain next batch after 50-row limit] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: SubscriptionExpirationService.ProcessExpiredSubscriptionsAsync; SubscriptionExpirationWorker. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 91. BILL-EXPIRY-0091 — Worker quét hết hạn gói hội viên (`SubscriptionExpiry`) [SQL fixture=expired subscription without subscriber contact] — eligible=True; laterRenewal=False; schedule=single first scan [BILL-EXPIRY-0091]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 91 |
| 2 | **ID/Mã kiểm thử** | BILL-EXPIRY-0091 |
| 3 | **Tên kiểm thử** | Worker quét hết hạn gói hội viên (`SubscriptionExpiry`) [SQL fixture=expired subscription without subscriber contact] — eligible=True; laterRenewal=False; schedule=single first scan [BILL-EXPIRY-0091] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Subscription expiration worker' khi 'Time/state fixture × worker recovery schedule' bằng dữ liệu 'eligible=True; laterRenewal=False; schedule=single first scan'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Billing; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Frozen utcNow; SQL fixture=expired subscription without subscriber contact |
| 6 | **Các bước thực hiện** | 1) Khởi tạo service/worker/importer hoặc message harness theo trạng thái ở Môi trường kiểm thử; ghi lại số dòng, marker, cache key và queue trước thao tác. 2) Cấu hình RabbitMQ, clock, source database hoặc marker theo case; ghi message/table count ban đầu. 3) Thực hiện chính xác: Call ProcessExpiredSubscriptionsAsync or run worker harness; assert status, marker, outbox payload, emitted count and transaction state. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: SQL fixture=expired subscription without subscriber contact — eligible=True; laterRenewal=False; schedule=single first scan]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture: Frozen utcNow; SQL fixture=expired subscription without subscriber contact; case input: eligible=True; laterRenewal=False; schedule=single first scan; request data/action: Call ProcessExpiredSubscriptionsAsync or run worker harness; assert status, marker, outbox payload, emitted count and transaction state |
| 8 | **Kết quả mong đợi** | Xác nhận đúng kết quả worker/service; nếu không có HTTP response, ghi exception/retry/ACK. Đối chiếu subscription state, marker, expired event/outbox và số item xử lý; không expire user đã được gia hạn mới hơn. Xác nhận external service call count và payment/outbox effects đúng theo Expected; không để lộ service key/PAN/CVV. Expected theo source/acceptance: Expiration is committed; event uses empty email and does not crash or expose unrelated contact data [Đối chiếu cho biến thể: SQL fixture=expired subscription without subscriber contact — eligible=True; laterRenewal=False; schedule=single first scan] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: SubscriptionExpirationService.ProcessExpiredSubscriptionsAsync; SubscriptionExpirationWorker. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 92. BILL-EXPIRY-0092 — Worker quét hết hạn gói hội viên (`SubscriptionExpiry`) [SQL fixture=expired subscription without subscriber contact] — eligible=True; laterRenewal=False; schedule=repeat same clock [BILL-EXPIRY-0092]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 92 |
| 2 | **ID/Mã kiểm thử** | BILL-EXPIRY-0092 |
| 3 | **Tên kiểm thử** | Worker quét hết hạn gói hội viên (`SubscriptionExpiry`) [SQL fixture=expired subscription without subscriber contact] — eligible=True; laterRenewal=False; schedule=repeat same clock [BILL-EXPIRY-0092] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Subscription expiration worker' khi 'Time/state fixture × worker recovery schedule' bằng dữ liệu 'eligible=True; laterRenewal=False; schedule=repeat same clock'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Billing; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Frozen utcNow; SQL fixture=expired subscription without subscriber contact |
| 6 | **Các bước thực hiện** | 1) Khởi tạo service/worker/importer hoặc message harness theo trạng thái ở Môi trường kiểm thử; ghi lại số dòng, marker, cache key và queue trước thao tác. 2) Cấu hình RabbitMQ, clock, source database hoặc marker theo case; ghi message/table count ban đầu. 3) Thực hiện chính xác: Call ProcessExpiredSubscriptionsAsync or run worker harness; assert status, marker, outbox payload, emitted count and transaction state. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: SQL fixture=expired subscription without subscriber contact — eligible=True; laterRenewal=False; schedule=repeat same clock]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture: Frozen utcNow; SQL fixture=expired subscription without subscriber contact; case input: eligible=True; laterRenewal=False; schedule=repeat same clock; request data/action: Call ProcessExpiredSubscriptionsAsync or run worker harness; assert status, marker, outbox payload, emitted count and transaction state |
| 8 | **Kết quả mong đợi** | Xác nhận đúng kết quả worker/service; nếu không có HTTP response, ghi exception/retry/ACK. Đối chiếu subscription state, marker, expired event/outbox và số item xử lý; không expire user đã được gia hạn mới hơn. Xác nhận external service call count và payment/outbox effects đúng theo Expected; không để lộ service key/PAN/CVV. Expected theo source/acceptance: First committed scan creates marker and at most one user event; repeated scan emits 0 for already marked records [Đối chiếu cho biến thể: SQL fixture=expired subscription without subscriber contact — eligible=True; laterRenewal=False; schedule=repeat same clock] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: SubscriptionExpirationService.ProcessExpiredSubscriptionsAsync; SubscriptionExpirationWorker. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 93. BILL-EXPIRY-0093 — Worker quét hết hạn gói hội viên (`SubscriptionExpiry`) [SQL fixture=expired subscription without subscriber contact] — eligible=True; laterRenewal=False; schedule=repeat later clock [BILL-EXPIRY-0093]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 93 |
| 2 | **ID/Mã kiểm thử** | BILL-EXPIRY-0093 |
| 3 | **Tên kiểm thử** | Worker quét hết hạn gói hội viên (`SubscriptionExpiry`) [SQL fixture=expired subscription without subscriber contact] — eligible=True; laterRenewal=False; schedule=repeat later clock [BILL-EXPIRY-0093] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Subscription expiration worker' khi 'Time/state fixture × worker recovery schedule' bằng dữ liệu 'eligible=True; laterRenewal=False; schedule=repeat later clock'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Billing; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Frozen utcNow; SQL fixture=expired subscription without subscriber contact |
| 6 | **Các bước thực hiện** | 1) Khởi tạo service/worker/importer hoặc message harness theo trạng thái ở Môi trường kiểm thử; ghi lại số dòng, marker, cache key và queue trước thao tác. 2) Cấu hình RabbitMQ, clock, source database hoặc marker theo case; ghi message/table count ban đầu. 3) Thực hiện chính xác: Call ProcessExpiredSubscriptionsAsync or run worker harness; assert status, marker, outbox payload, emitted count and transaction state. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: SQL fixture=expired subscription without subscriber contact — eligible=True; laterRenewal=False; schedule=repeat later clock]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture: Frozen utcNow; SQL fixture=expired subscription without subscriber contact; case input: eligible=True; laterRenewal=False; schedule=repeat later clock; request data/action: Call ProcessExpiredSubscriptionsAsync or run worker harness; assert status, marker, outbox payload, emitted count and transaction state |
| 8 | **Kết quả mong đợi** | Xác nhận đúng kết quả worker/service; nếu không có HTTP response, ghi exception/retry/ACK. Đối chiếu subscription state, marker, expired event/outbox và số item xử lý; không expire user đã được gia hạn mới hơn. Xác nhận external service call count và payment/outbox effects đúng theo Expected; không để lộ service key/PAN/CVV. Expected theo source/acceptance: First committed scan creates marker and at most one user event; repeated scan emits 0 for already marked records [Đối chiếu cho biến thể: SQL fixture=expired subscription without subscriber contact — eligible=True; laterRenewal=False; schedule=repeat later clock] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: SubscriptionExpirationService.ProcessExpiredSubscriptionsAsync; SubscriptionExpirationWorker. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 94. BILL-EXPIRY-0094 — Worker quét hết hạn gói hội viên (`SubscriptionExpiry`) [SQL fixture=expired subscription without subscriber contact] — eligible=True; laterRenewal=False; schedule=host restart after commit [BILL-EXPIRY-0094]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 94 |
| 2 | **ID/Mã kiểm thử** | BILL-EXPIRY-0094 |
| 3 | **Tên kiểm thử** | Worker quét hết hạn gói hội viên (`SubscriptionExpiry`) [SQL fixture=expired subscription without subscriber contact] — eligible=True; laterRenewal=False; schedule=host restart after commit [BILL-EXPIRY-0094] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Subscription expiration worker' khi 'Time/state fixture × worker recovery schedule' bằng dữ liệu 'eligible=True; laterRenewal=False; schedule=host restart after commit'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Billing; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Frozen utcNow; SQL fixture=expired subscription without subscriber contact |
| 6 | **Các bước thực hiện** | 1) Khởi tạo service/worker/importer hoặc message harness theo trạng thái ở Môi trường kiểm thử; ghi lại số dòng, marker, cache key và queue trước thao tác. 2) Cấu hình RabbitMQ, clock, source database hoặc marker theo case; ghi message/table count ban đầu. 3) Thực hiện chính xác: Call ProcessExpiredSubscriptionsAsync or run worker harness; assert status, marker, outbox payload, emitted count and transaction state. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: SQL fixture=expired subscription without subscriber contact — eligible=True; laterRenewal=False; schedule=host restart after commit]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture: Frozen utcNow; SQL fixture=expired subscription without subscriber contact; case input: eligible=True; laterRenewal=False; schedule=host restart after commit; request data/action: Call ProcessExpiredSubscriptionsAsync or run worker harness; assert status, marker, outbox payload, emitted count and transaction state |
| 8 | **Kết quả mong đợi** | Xác nhận đúng kết quả worker/service; nếu không có HTTP response, ghi exception/retry/ACK. Đối chiếu subscription state, marker, expired event/outbox và số item xử lý; không expire user đã được gia hạn mới hơn. Xác nhận external service call count và payment/outbox effects đúng theo Expected; không để lộ service key/PAN/CVV. Expected theo source/acceptance: Expiration is committed; event uses empty email and does not crash or expose unrelated contact data [Đối chiếu cho biến thể: SQL fixture=expired subscription without subscriber contact — eligible=True; laterRenewal=False; schedule=host restart after commit] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: SubscriptionExpirationService.ProcessExpiredSubscriptionsAsync; SubscriptionExpirationWorker. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 95. BILL-EXPIRY-0095 — Worker quét hết hạn gói hội viên (`SubscriptionExpiry`) [SQL fixture=expired subscription without subscriber contact] — eligible=True; laterRenewal=False; schedule=cancel before save [BILL-EXPIRY-0095]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 95 |
| 2 | **ID/Mã kiểm thử** | BILL-EXPIRY-0095 |
| 3 | **Tên kiểm thử** | Worker quét hết hạn gói hội viên (`SubscriptionExpiry`) [SQL fixture=expired subscription without subscriber contact] — eligible=True; laterRenewal=False; schedule=cancel before save [BILL-EXPIRY-0095] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Subscription expiration worker' khi 'Time/state fixture × worker recovery schedule' bằng dữ liệu 'eligible=True; laterRenewal=False; schedule=cancel before save'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Billing; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Frozen utcNow; SQL fixture=expired subscription without subscriber contact |
| 6 | **Các bước thực hiện** | 1) Khởi tạo service/worker/importer hoặc message harness theo trạng thái ở Môi trường kiểm thử; ghi lại số dòng, marker, cache key và queue trước thao tác. 2) Cấu hình RabbitMQ, clock, source database hoặc marker theo case; ghi message/table count ban đầu. 3) Thực hiện chính xác: Call ProcessExpiredSubscriptionsAsync or run worker harness; assert status, marker, outbox payload, emitted count and transaction state. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: SQL fixture=expired subscription without subscriber contact — eligible=True; laterRenewal=False; schedule=cancel before save]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture: Frozen utcNow; SQL fixture=expired subscription without subscriber contact; case input: eligible=True; laterRenewal=False; schedule=cancel before save; request data/action: Call ProcessExpiredSubscriptionsAsync or run worker harness; assert status, marker, outbox payload, emitted count and transaction state |
| 8 | **Kết quả mong đợi** | Xác nhận phản hồi HTTP và trạng thái giao dịch khớp chính xác hợp đồng nguồn. Đối chiếu subscription state, marker, expired event/outbox và số item xử lý; không expire user đã được gia hạn mới hơn. Xác nhận external service call count và payment/outbox effects đúng theo Expected; không để lộ service key/PAN/CVV. Expected theo source/acceptance: Transaction/save failure does not leave a partial EXPIRED status, marker, or expiration outbox event [Đối chiếu cho biến thể: SQL fixture=expired subscription without subscriber contact — eligible=True; laterRenewal=False; schedule=cancel before save] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: SubscriptionExpirationService.ProcessExpiredSubscriptionsAsync; SubscriptionExpirationWorker. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 96. BILL-EXPIRY-0096 — Worker quét hết hạn gói hội viên (`SubscriptionExpiry`) [SQL fixture=expired subscription without subscriber contact] — eligible=True; laterRenewal=False; schedule=SQL save failure [BILL-EXPIRY-0096]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 96 |
| 2 | **ID/Mã kiểm thử** | BILL-EXPIRY-0096 |
| 3 | **Tên kiểm thử** | Worker quét hết hạn gói hội viên (`SubscriptionExpiry`) [SQL fixture=expired subscription without subscriber contact] — eligible=True; laterRenewal=False; schedule=SQL save failure [BILL-EXPIRY-0096] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Subscription expiration worker' khi 'Time/state fixture × worker recovery schedule' bằng dữ liệu 'eligible=True; laterRenewal=False; schedule=SQL save failure'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Billing; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Frozen utcNow; SQL fixture=expired subscription without subscriber contact |
| 6 | **Các bước thực hiện** | 1) Khởi tạo service/worker/importer hoặc message harness theo trạng thái ở Môi trường kiểm thử; ghi lại số dòng, marker, cache key và queue trước thao tác. 2) Cấu hình RabbitMQ, clock, source database hoặc marker theo case; ghi message/table count ban đầu. 3) Thực hiện chính xác: Call ProcessExpiredSubscriptionsAsync or run worker harness; assert status, marker, outbox payload, emitted count and transaction state. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: SQL fixture=expired subscription without subscriber contact — eligible=True; laterRenewal=False; schedule=SQL save failure]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture: Frozen utcNow; SQL fixture=expired subscription without subscriber contact; case input: eligible=True; laterRenewal=False; schedule=SQL save failure; request data/action: Call ProcessExpiredSubscriptionsAsync or run worker harness; assert status, marker, outbox payload, emitted count and transaction state |
| 8 | **Kết quả mong đợi** | Xác nhận phản hồi HTTP và trạng thái giao dịch khớp chính xác hợp đồng nguồn. Đối chiếu subscription state, marker, expired event/outbox và số item xử lý; không expire user đã được gia hạn mới hơn. Xác nhận external service call count và payment/outbox effects đúng theo Expected; không để lộ service key/PAN/CVV. Expected theo source/acceptance: Transaction/save failure does not leave a partial EXPIRED status, marker, or expiration outbox event [Đối chiếu cho biến thể: SQL fixture=expired subscription without subscriber contact — eligible=True; laterRenewal=False; schedule=SQL save failure] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: SubscriptionExpirationService.ProcessExpiredSubscriptionsAsync; SubscriptionExpirationWorker. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 97. BILL-EXPIRY-0097 — Worker quét hết hạn gói hội viên (`SubscriptionExpiry`) [SQL fixture=expired subscription without subscriber contact] — eligible=True; laterRenewal=False; schedule=two workers start together [BILL-EXPIRY-0097]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 97 |
| 2 | **ID/Mã kiểm thử** | BILL-EXPIRY-0097 |
| 3 | **Tên kiểm thử** | Worker quét hết hạn gói hội viên (`SubscriptionExpiry`) [SQL fixture=expired subscription without subscriber contact] — eligible=True; laterRenewal=False; schedule=two workers start together [BILL-EXPIRY-0097] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Subscription expiration worker' khi 'Time/state fixture × worker recovery schedule' bằng dữ liệu 'eligible=True; laterRenewal=False; schedule=two workers start together'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Billing; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Frozen utcNow; SQL fixture=expired subscription without subscriber contact |
| 6 | **Các bước thực hiện** | 1) Khởi tạo service/worker/importer hoặc message harness theo trạng thái ở Môi trường kiểm thử; ghi lại số dòng, marker, cache key và queue trước thao tác. 2) Cấu hình RabbitMQ, clock, source database hoặc marker theo case; ghi message/table count ban đầu. 3) Thực hiện chính xác: Call ProcessExpiredSubscriptionsAsync or run worker harness; assert status, marker, outbox payload, emitted count and transaction state. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: SQL fixture=expired subscription without subscriber contact — eligible=True; laterRenewal=False; schedule=two workers start together]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture: Frozen utcNow; SQL fixture=expired subscription without subscriber contact; case input: eligible=True; laterRenewal=False; schedule=two workers start together; request data/action: Call ProcessExpiredSubscriptionsAsync or run worker harness; assert status, marker, outbox payload, emitted count and transaction state |
| 8 | **Kết quả mong đợi** | Xác nhận phản hồi HTTP và trạng thái giao dịch khớp chính xác hợp đồng nguồn. Đối chiếu subscription state, marker, expired event/outbox và số item xử lý; không expire user đã được gia hạn mới hơn. Xác nhận external service call count và payment/outbox effects đúng theo Expected; không để lộ service key/PAN/CVV. Expected theo source/acceptance: No duplicate marker/event under concurrent processing; renewal race is detected or serialized; report unique-key race if one worker fails [Đối chiếu cho biến thể: SQL fixture=expired subscription without subscriber contact — eligible=True; laterRenewal=False; schedule=two workers start together] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: SubscriptionExpirationService.ProcessExpiredSubscriptionsAsync; SubscriptionExpirationWorker. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 98. BILL-EXPIRY-0098 — Worker quét hết hạn gói hội viên (`SubscriptionExpiry`) [SQL fixture=expired subscription without subscriber contact] — eligible=True; laterRenewal=False; schedule=new renewal exists before scan [BILL-EXPIRY-0098]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 98 |
| 2 | **ID/Mã kiểm thử** | BILL-EXPIRY-0098 |
| 3 | **Tên kiểm thử** | Worker quét hết hạn gói hội viên (`SubscriptionExpiry`) [SQL fixture=expired subscription without subscriber contact] — eligible=True; laterRenewal=False; schedule=new renewal exists before scan [BILL-EXPIRY-0098] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Subscription expiration worker' khi 'Time/state fixture × worker recovery schedule' bằng dữ liệu 'eligible=True; laterRenewal=False; schedule=new renewal exists before scan'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Billing; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Frozen utcNow; SQL fixture=expired subscription without subscriber contact |
| 6 | **Các bước thực hiện** | 1) Khởi tạo service/worker/importer hoặc message harness theo trạng thái ở Môi trường kiểm thử; ghi lại số dòng, marker, cache key và queue trước thao tác. 2) Cấu hình RabbitMQ, clock, source database hoặc marker theo case; ghi message/table count ban đầu. 3) Thực hiện chính xác: Call ProcessExpiredSubscriptionsAsync or run worker harness; assert status, marker, outbox payload, emitted count and transaction state. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: SQL fixture=expired subscription without subscriber contact — eligible=True; laterRenewal=False; schedule=new renewal exists before scan]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture: Frozen utcNow; SQL fixture=expired subscription without subscriber contact; case input: eligible=True; laterRenewal=False; schedule=new renewal exists before scan; request data/action: Call ProcessExpiredSubscriptionsAsync or run worker harness; assert status, marker, outbox payload, emitted count and transaction state |
| 8 | **Kết quả mong đợi** | Xác nhận đúng kết quả worker/service; nếu không có HTTP response, ghi exception/retry/ACK. Đối chiếu subscription state, marker, expired event/outbox và số item xử lý; không expire user đã được gia hạn mới hơn. Xác nhận external service call count và payment/outbox effects đúng theo Expected; không để lộ service key/PAN/CVV. Expected theo source/acceptance: Expiration is committed; event uses empty email and does not crash or expose unrelated contact data [Đối chiếu cho biến thể: SQL fixture=expired subscription without subscriber contact — eligible=True; laterRenewal=False; schedule=new renewal exists before scan] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: SubscriptionExpirationService.ProcessExpiredSubscriptionsAsync; SubscriptionExpirationWorker. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 99. BILL-EXPIRY-0099 — Worker quét hết hạn gói hội viên (`SubscriptionExpiry`) [SQL fixture=expired subscription without subscriber contact] — eligible=True; laterRenewal=False; schedule=renewal added after scan prefetch [BILL-EXPIRY-0099]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 99 |
| 2 | **ID/Mã kiểm thử** | BILL-EXPIRY-0099 |
| 3 | **Tên kiểm thử** | Worker quét hết hạn gói hội viên (`SubscriptionExpiry`) [SQL fixture=expired subscription without subscriber contact] — eligible=True; laterRenewal=False; schedule=renewal added after scan prefetch [BILL-EXPIRY-0099] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Subscription expiration worker' khi 'Time/state fixture × worker recovery schedule' bằng dữ liệu 'eligible=True; laterRenewal=False; schedule=renewal added after scan prefetch'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Billing; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Frozen utcNow; SQL fixture=expired subscription without subscriber contact |
| 6 | **Các bước thực hiện** | 1) Khởi tạo service/worker/importer hoặc message harness theo trạng thái ở Môi trường kiểm thử; ghi lại số dòng, marker, cache key và queue trước thao tác. 2) Cấu hình RabbitMQ, clock, source database hoặc marker theo case; ghi message/table count ban đầu. 3) Thực hiện chính xác: Call ProcessExpiredSubscriptionsAsync or run worker harness; assert status, marker, outbox payload, emitted count and transaction state. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: SQL fixture=expired subscription without subscriber contact — eligible=True; laterRenewal=False; schedule=renewal added after scan prefetch]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture: Frozen utcNow; SQL fixture=expired subscription without subscriber contact; case input: eligible=True; laterRenewal=False; schedule=renewal added after scan prefetch; request data/action: Call ProcessExpiredSubscriptionsAsync or run worker harness; assert status, marker, outbox payload, emitted count and transaction state |
| 8 | **Kết quả mong đợi** | Xác nhận phản hồi HTTP và trạng thái giao dịch khớp chính xác hợp đồng nguồn. Đối chiếu subscription state, marker, expired event/outbox và số item xử lý; không expire user đã được gia hạn mới hơn. Xác nhận external service call count và payment/outbox effects đúng theo Expected; không để lộ service key/PAN/CVV. Expected theo source/acceptance: No duplicate marker/event under concurrent processing; renewal race is detected or serialized; report unique-key race if one worker fails [Đối chiếu cho biến thể: SQL fixture=expired subscription without subscriber contact — eligible=True; laterRenewal=False; schedule=renewal added after scan prefetch] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: SubscriptionExpirationService.ProcessExpiredSubscriptionsAsync; SubscriptionExpirationWorker. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 100. BILL-EXPIRY-0100 — Worker quét hết hạn gói hội viên (`SubscriptionExpiry`) [SQL fixture=expired subscription without subscriber contact] — eligible=True; laterRenewal=False; schedule=drain next batch after 50-row limit [BILL-EXPIRY-0100]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 100 |
| 2 | **ID/Mã kiểm thử** | BILL-EXPIRY-0100 |
| 3 | **Tên kiểm thử** | Worker quét hết hạn gói hội viên (`SubscriptionExpiry`) [SQL fixture=expired subscription without subscriber contact] — eligible=True; laterRenewal=False; schedule=drain next batch after 50-row limit [BILL-EXPIRY-0100] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Subscription expiration worker' khi 'Time/state fixture × worker recovery schedule' bằng dữ liệu 'eligible=True; laterRenewal=False; schedule=drain next batch after 50-row limit'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Billing; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Frozen utcNow; SQL fixture=expired subscription without subscriber contact |
| 6 | **Các bước thực hiện** | 1) Khởi tạo service/worker/importer hoặc message harness theo trạng thái ở Môi trường kiểm thử; ghi lại số dòng, marker, cache key và queue trước thao tác. 2) Cấu hình RabbitMQ, clock, source database hoặc marker theo case; ghi message/table count ban đầu. 3) Thực hiện chính xác: Call ProcessExpiredSubscriptionsAsync or run worker harness; assert status, marker, outbox payload, emitted count and transaction state. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: SQL fixture=expired subscription without subscriber contact — eligible=True; laterRenewal=False; schedule=drain next batch after 50-row limit]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture: Frozen utcNow; SQL fixture=expired subscription without subscriber contact; case input: eligible=True; laterRenewal=False; schedule=drain next batch after 50-row limit; request data/action: Call ProcessExpiredSubscriptionsAsync or run worker harness; assert status, marker, outbox payload, emitted count and transaction state |
| 8 | **Kết quả mong đợi** | Xác nhận phản hồi HTTP và trạng thái giao dịch khớp chính xác hợp đồng nguồn. Đối chiếu subscription state, marker, expired event/outbox và số item xử lý; không expire user đã được gia hạn mới hơn. Xác nhận external service call count và payment/outbox effects đúng theo Expected; không để lộ service key/PAN/CVV. Expected theo source/acceptance: Process no more than 50 eligible rows per invocation; next invocation processes remaining rows without event duplication [Đối chiếu cho biến thể: SQL fixture=expired subscription without subscriber contact — eligible=True; laterRenewal=False; schedule=drain next batch after 50-row limit] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: SubscriptionExpirationService.ProcessExpiredSubscriptionsAsync; SubscriptionExpirationWorker. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |
