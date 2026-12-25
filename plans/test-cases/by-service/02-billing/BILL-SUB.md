# BILL-SUB — Trạng thái subscription

- **Service / Thư mục:** `02-billing` — Billing - Subscription
- **Mã nguồn đối chiếu:** `services/billing/`
- **Tổng số test case:** **80** (`Critical`: 0 · `Major`: 80 · `Minor`: 0)
- **Trạng thái thực thi:** Tất cả `Untested` — giữ trống `Kết quả thực tế`, `Người thực hiện`, `Ngày thực hiện` cho đến khi QA thực thi trên bản build mục tiêu.

## Danh sách nhanh

| STT | ID/Mã kiểm thử | Tên kiểm thử | Mức độ ưu tiên | Đánh giá |
|---:|---|---|---|---|
| 1 | `BILL-SUB-0001` | Tra cứu trạng thái gói hiện tại (`/api/subscriptions/me`) [Database fixture=no subscriptions · token actor=anonymous] — GET /api/subscriptions/me; actorResult=401 [BILL-SUB-0001] | Major | Untested |
| 2 | `BILL-SUB-0002` | Tra cứu trạng thái gói hiện tại (`/api/subscriptions/me`) [Database fixture=no subscriptions · token actor=Guest token] — GET /api/subscriptions/me; actorResult=403 [BILL-SUB-0002] | Major | Untested |
| 3 | `BILL-SUB-0003` | Tra cứu trạng thái gói hiện tại (`/api/subscriptions/me`) [Database fixture=no subscriptions · token actor=authenticated token with missing NameIdentifier] — GET /api/subscriptions/me; actorResult=401 [BILL-SUB-0003] | Major | Untested |
| 4 | `BILL-SUB-0004` | Tra cứu trạng thái gói hiện tại (`/api/subscriptions/me`) [Database fixture=no subscriptions · token actor=authenticated token with nonnumeric subject] — GET /api/subscriptions/me; actorResult=401 [BILL-SUB-0004] | Major | Untested |
| 5 | `BILL-SUB-0005` | Tra cứu trạng thái gói hiện tại (`/api/subscriptions/me`) [Database fixture=no subscriptions · token actor=Member 2001] — GET /api/subscriptions/me; actorResult=query subject 2001 only [BILL-SUB-0005] | Major | Untested |
| 6 | `BILL-SUB-0006` | Tra cứu trạng thái gói hiện tại (`/api/subscriptions/me`) [Database fixture=no subscriptions · token actor=Chef 3001] — GET /api/subscriptions/me; actorResult=query subject 3001 only [BILL-SUB-0006] | Major | Untested |
| 7 | `BILL-SUB-0007` | Tra cứu trạng thái gói hiện tại (`/api/subscriptions/me`) [Database fixture=no subscriptions · token actor=Admin 9001] — GET /api/subscriptions/me; actorResult=query subject 9001 only [BILL-SUB-0007] | Major | Untested |
| 8 | `BILL-SUB-0008` | Tra cứu trạng thái gói hiện tại (`/api/subscriptions/me`) [Database fixture=no subscriptions · token actor=Member 2002 with spoofed query userId=2001] — GET /api/subscriptions/me; actorResult=query subject 2002 only [BILL-SUB-0008] | Major | Untested |
| 9 | `BILL-SUB-0009` | Tra cứu trạng thái gói hiện tại (`/api/subscriptions/me`) [Database fixture=one active future subscription · token actor=anonymous] — GET /api/subscriptions/me; actorResult=401 [BILL-SUB-0009] | Major | Untested |
| 10 | `BILL-SUB-0010` | Tra cứu trạng thái gói hiện tại (`/api/subscriptions/me`) [Database fixture=one active future subscription · token actor=Guest token] — GET /api/subscriptions/me; actorResult=403 [BILL-SUB-0010] | Major | Untested |
| 11 | `BILL-SUB-0011` | Tra cứu trạng thái gói hiện tại (`/api/subscriptions/me`) [Database fixture=one active future subscription · token actor=authenticated token with missing NameIdentifier] — GET /api/subscriptions/me; actorResult=401 [BILL-SUB-0011] | Major | Untested |
| 12 | `BILL-SUB-0012` | Tra cứu trạng thái gói hiện tại (`/api/subscriptions/me`) [Database fixture=one active future subscription · token actor=authenticated token with nonnumeric subject] — GET /api/subscriptions/me; actorResult=401 [BILL-SUB-0012] | Major | Untested |
| 13 | `BILL-SUB-0013` | Tra cứu trạng thái gói hiện tại (`/api/subscriptions/me`) [Database fixture=one active future subscription · token actor=Member 2001] — GET /api/subscriptions/me; actorResult=query subject 2001 only [BILL-SUB-0013] | Major | Untested |
| 14 | `BILL-SUB-0014` | Tra cứu trạng thái gói hiện tại (`/api/subscriptions/me`) [Database fixture=one active future subscription · token actor=Chef 3001] — GET /api/subscriptions/me; actorResult=query subject 3001 only [BILL-SUB-0014] | Major | Untested |
| 15 | `BILL-SUB-0015` | Tra cứu trạng thái gói hiện tại (`/api/subscriptions/me`) [Database fixture=one active future subscription · token actor=Admin 9001] — GET /api/subscriptions/me; actorResult=query subject 9001 only [BILL-SUB-0015] | Major | Untested |
| 16 | `BILL-SUB-0016` | Tra cứu trạng thái gói hiện tại (`/api/subscriptions/me`) [Database fixture=one active future subscription · token actor=Member 2002 with spoofed query userId=2001] — GET /api/subscriptions/me; actorResult=query subject 2002 only [BILL-SUB-0016] | Major | Untested |
| 17 | `BILL-SUB-0017` | Tra cứu trạng thái gói hiện tại (`/api/subscriptions/me`) [Database fixture=EndDate exactly equals captured now · token actor=anonymous] — GET /api/subscriptions/me; actorResult=401 [BILL-SUB-0017] | Major | Untested |
| 18 | `BILL-SUB-0018` | Tra cứu trạng thái gói hiện tại (`/api/subscriptions/me`) [Database fixture=EndDate exactly equals captured now · token actor=Guest token] — GET /api/subscriptions/me; actorResult=403 [BILL-SUB-0018] | Major | Untested |
| 19 | `BILL-SUB-0019` | Tra cứu trạng thái gói hiện tại (`/api/subscriptions/me`) [Database fixture=EndDate exactly equals captured now · token actor=authenticated token with missing NameIdentifier] — GET /api/subscriptions/me; actorResult=401 [BILL-SUB-0019] | Major | Untested |
| 20 | `BILL-SUB-0020` | Tra cứu trạng thái gói hiện tại (`/api/subscriptions/me`) [Database fixture=EndDate exactly equals captured now · token actor=authenticated token with nonnumeric subject] — GET /api/subscriptions/me; actorResult=401 [BILL-SUB-0020] | Major | Untested |
| 21 | `BILL-SUB-0021` | Tra cứu trạng thái gói hiện tại (`/api/subscriptions/me`) [Database fixture=EndDate exactly equals captured now · token actor=Member 2001] — GET /api/subscriptions/me; actorResult=query subject 2001 only [BILL-SUB-0021] | Major | Untested |
| 22 | `BILL-SUB-0022` | Tra cứu trạng thái gói hiện tại (`/api/subscriptions/me`) [Database fixture=EndDate exactly equals captured now · token actor=Chef 3001] — GET /api/subscriptions/me; actorResult=query subject 3001 only [BILL-SUB-0022] | Major | Untested |
| 23 | `BILL-SUB-0023` | Tra cứu trạng thái gói hiện tại (`/api/subscriptions/me`) [Database fixture=EndDate exactly equals captured now · token actor=Admin 9001] — GET /api/subscriptions/me; actorResult=query subject 9001 only [BILL-SUB-0023] | Major | Untested |
| 24 | `BILL-SUB-0024` | Tra cứu trạng thái gói hiện tại (`/api/subscriptions/me`) [Database fixture=EndDate exactly equals captured now · token actor=Member 2002 with spoofed query userId=2001] — GET /api/subscriptions/me; actorResult=query subject 2002 only [BILL-SUB-0024] | Major | Untested |
| 25 | `BILL-SUB-0025` | Tra cứu trạng thái gói hiện tại (`/api/subscriptions/me`) [Database fixture=only expired past subscription · token actor=anonymous] — GET /api/subscriptions/me; actorResult=401 [BILL-SUB-0025] | Major | Untested |
| 26 | `BILL-SUB-0026` | Tra cứu trạng thái gói hiện tại (`/api/subscriptions/me`) [Database fixture=only expired past subscription · token actor=Guest token] — GET /api/subscriptions/me; actorResult=403 [BILL-SUB-0026] | Major | Untested |
| 27 | `BILL-SUB-0027` | Tra cứu trạng thái gói hiện tại (`/api/subscriptions/me`) [Database fixture=only expired past subscription · token actor=authenticated token with missing NameIdentifier] — GET /api/subscriptions/me; actorResult=401 [BILL-SUB-0027] | Major | Untested |
| 28 | `BILL-SUB-0028` | Tra cứu trạng thái gói hiện tại (`/api/subscriptions/me`) [Database fixture=only expired past subscription · token actor=authenticated token with nonnumeric subject] — GET /api/subscriptions/me; actorResult=401 [BILL-SUB-0028] | Major | Untested |
| 29 | `BILL-SUB-0029` | Tra cứu trạng thái gói hiện tại (`/api/subscriptions/me`) [Database fixture=only expired past subscription · token actor=Member 2001] — GET /api/subscriptions/me; actorResult=query subject 2001 only [BILL-SUB-0029] | Major | Untested |
| 30 | `BILL-SUB-0030` | Tra cứu trạng thái gói hiện tại (`/api/subscriptions/me`) [Database fixture=only expired past subscription · token actor=Chef 3001] — GET /api/subscriptions/me; actorResult=query subject 3001 only [BILL-SUB-0030] | Major | Untested |
| 31 | `BILL-SUB-0031` | Tra cứu trạng thái gói hiện tại (`/api/subscriptions/me`) [Database fixture=only expired past subscription · token actor=Admin 9001] — GET /api/subscriptions/me; actorResult=query subject 9001 only [BILL-SUB-0031] | Major | Untested |
| 32 | `BILL-SUB-0032` | Tra cứu trạng thái gói hiện tại (`/api/subscriptions/me`) [Database fixture=only expired past subscription · token actor=Member 2002 with spoofed query userId=2001] — GET /api/subscriptions/me; actorResult=query subject 2002 only [BILL-SUB-0032] | Major | Untested |
| 33 | `BILL-SUB-0033` | Tra cứu trạng thái gói hiện tại (`/api/subscriptions/me`) [Database fixture=Status=EXPIRED but EndDate is future · token actor=anonymous] — GET /api/subscriptions/me; actorResult=401 [BILL-SUB-0033] | Major | Untested |
| 34 | `BILL-SUB-0034` | Tra cứu trạng thái gói hiện tại (`/api/subscriptions/me`) [Database fixture=Status=EXPIRED but EndDate is future · token actor=Guest token] — GET /api/subscriptions/me; actorResult=403 [BILL-SUB-0034] | Major | Untested |
| 35 | `BILL-SUB-0035` | Tra cứu trạng thái gói hiện tại (`/api/subscriptions/me`) [Database fixture=Status=EXPIRED but EndDate is future · token actor=authenticated token with missing NameIdentifier] — GET /api/subscriptions/me; actorResult=401 [BILL-SUB-0035] | Major | Untested |
| 36 | `BILL-SUB-0036` | Tra cứu trạng thái gói hiện tại (`/api/subscriptions/me`) [Database fixture=Status=EXPIRED but EndDate is future · token actor=authenticated token with nonnumeric subject] — GET /api/subscriptions/me; actorResult=401 [BILL-SUB-0036] | Major | Untested |
| 37 | `BILL-SUB-0037` | Tra cứu trạng thái gói hiện tại (`/api/subscriptions/me`) [Database fixture=Status=EXPIRED but EndDate is future · token actor=Member 2001] — GET /api/subscriptions/me; actorResult=query subject 2001 only [BILL-SUB-0037] | Major | Untested |
| 38 | `BILL-SUB-0038` | Tra cứu trạng thái gói hiện tại (`/api/subscriptions/me`) [Database fixture=Status=EXPIRED but EndDate is future · token actor=Chef 3001] — GET /api/subscriptions/me; actorResult=query subject 3001 only [BILL-SUB-0038] | Major | Untested |
| 39 | `BILL-SUB-0039` | Tra cứu trạng thái gói hiện tại (`/api/subscriptions/me`) [Database fixture=Status=EXPIRED but EndDate is future · token actor=Admin 9001] — GET /api/subscriptions/me; actorResult=query subject 9001 only [BILL-SUB-0039] | Major | Untested |
| 40 | `BILL-SUB-0040` | Tra cứu trạng thái gói hiện tại (`/api/subscriptions/me`) [Database fixture=Status=EXPIRED but EndDate is future · token actor=Member 2002 with spoofed query userId=2001] — GET /api/subscriptions/me; actorResult=query subject 2002 only [BILL-SUB-0040] | Major | Untested |
| 41 | `BILL-SUB-0041` | Tra cứu trạng thái gói hiện tại (`/api/subscriptions/me`) [Database fixture=multiple subscriptions, latest end is future · token actor=anonymous] — GET /api/subscriptions/me; actorResult=401 [BILL-SUB-0041] | Major | Untested |
| 42 | `BILL-SUB-0042` | Tra cứu trạng thái gói hiện tại (`/api/subscriptions/me`) [Database fixture=multiple subscriptions, latest end is future · token actor=Guest token] — GET /api/subscriptions/me; actorResult=403 [BILL-SUB-0042] | Major | Untested |
| 43 | `BILL-SUB-0043` | Tra cứu trạng thái gói hiện tại (`/api/subscriptions/me`) [Database fixture=multiple subscriptions, latest end is future · token actor=authenticated token with missing NameIdentifier] — GET /api/subscriptions/me; actorResult=401 [BILL-SUB-0043] | Major | Untested |
| 44 | `BILL-SUB-0044` | Tra cứu trạng thái gói hiện tại (`/api/subscriptions/me`) [Database fixture=multiple subscriptions, latest end is future · token actor=authenticated token with nonnumeric subject] — GET /api/subscriptions/me; actorResult=401 [BILL-SUB-0044] | Major | Untested |
| 45 | `BILL-SUB-0045` | Tra cứu trạng thái gói hiện tại (`/api/subscriptions/me`) [Database fixture=multiple subscriptions, latest end is future · token actor=Member 2001] — GET /api/subscriptions/me; actorResult=query subject 2001 only [BILL-SUB-0045] | Major | Untested |
| 46 | `BILL-SUB-0046` | Tra cứu trạng thái gói hiện tại (`/api/subscriptions/me`) [Database fixture=multiple subscriptions, latest end is future · token actor=Chef 3001] — GET /api/subscriptions/me; actorResult=query subject 3001 only [BILL-SUB-0046] | Major | Untested |
| 47 | `BILL-SUB-0047` | Tra cứu trạng thái gói hiện tại (`/api/subscriptions/me`) [Database fixture=multiple subscriptions, latest end is future · token actor=Admin 9001] — GET /api/subscriptions/me; actorResult=query subject 9001 only [BILL-SUB-0047] | Major | Untested |
| 48 | `BILL-SUB-0048` | Tra cứu trạng thái gói hiện tại (`/api/subscriptions/me`) [Database fixture=multiple subscriptions, latest end is future · token actor=Member 2002 with spoofed query userId=2001] — GET /api/subscriptions/me; actorResult=query subject 2002 only [BILL-SUB-0048] | Major | Untested |
| 49 | `BILL-SUB-0049` | Tra cứu trạng thái gói hiện tại (`/api/subscriptions/me`) [Database fixture=only another user has subscription · token actor=anonymous] — GET /api/subscriptions/me; actorResult=401 [BILL-SUB-0049] | Major | Untested |
| 50 | `BILL-SUB-0050` | Tra cứu trạng thái gói hiện tại (`/api/subscriptions/me`) [Database fixture=only another user has subscription · token actor=Guest token] — GET /api/subscriptions/me; actorResult=403 [BILL-SUB-0050] | Major | Untested |
| 51 | `BILL-SUB-0051` | Tra cứu trạng thái gói hiện tại (`/api/subscriptions/me`) [Database fixture=only another user has subscription · token actor=authenticated token with missing NameIdentifier] — GET /api/subscriptions/me; actorResult=401 [BILL-SUB-0051] | Major | Untested |
| 52 | `BILL-SUB-0052` | Tra cứu trạng thái gói hiện tại (`/api/subscriptions/me`) [Database fixture=only another user has subscription · token actor=authenticated token with nonnumeric subject] — GET /api/subscriptions/me; actorResult=401 [BILL-SUB-0052] | Major | Untested |
| 53 | `BILL-SUB-0053` | Tra cứu trạng thái gói hiện tại (`/api/subscriptions/me`) [Database fixture=only another user has subscription · token actor=Member 2001] — GET /api/subscriptions/me; actorResult=query subject 2001 only [BILL-SUB-0053] | Major | Untested |
| 54 | `BILL-SUB-0054` | Tra cứu trạng thái gói hiện tại (`/api/subscriptions/me`) [Database fixture=only another user has subscription · token actor=Chef 3001] — GET /api/subscriptions/me; actorResult=query subject 3001 only [BILL-SUB-0054] | Major | Untested |
| 55 | `BILL-SUB-0055` | Tra cứu trạng thái gói hiện tại (`/api/subscriptions/me`) [Database fixture=only another user has subscription · token actor=Admin 9001] — GET /api/subscriptions/me; actorResult=query subject 9001 only [BILL-SUB-0055] | Major | Untested |
| 56 | `BILL-SUB-0056` | Tra cứu trạng thái gói hiện tại (`/api/subscriptions/me`) [Database fixture=only another user has subscription · token actor=Member 2002 with spoofed query userId=2001] — GET /api/subscriptions/me; actorResult=query subject 2002 only [BILL-SUB-0056] | Major | Untested |
| 57 | `BILL-SUB-0057` | Tra cứu trạng thái gói hiện tại (`/api/subscriptions/me`) [Database fixture=two future subscriptions, select greatest EndDate · token actor=anonymous] — GET /api/subscriptions/me; actorResult=401 [BILL-SUB-0057] | Major | Untested |
| 58 | `BILL-SUB-0058` | Tra cứu trạng thái gói hiện tại (`/api/subscriptions/me`) [Database fixture=two future subscriptions, select greatest EndDate · token actor=Guest token] — GET /api/subscriptions/me; actorResult=403 [BILL-SUB-0058] | Major | Untested |
| 59 | `BILL-SUB-0059` | Tra cứu trạng thái gói hiện tại (`/api/subscriptions/me`) [Database fixture=two future subscriptions, select greatest EndDate · token actor=authenticated token with missing NameIdentifier] — GET /api/subscriptions/me; actorResult=401 [BILL-SUB-0059] | Major | Untested |
| 60 | `BILL-SUB-0060` | Tra cứu trạng thái gói hiện tại (`/api/subscriptions/me`) [Database fixture=two future subscriptions, select greatest EndDate · token actor=authenticated token with nonnumeric subject] — GET /api/subscriptions/me; actorResult=401 [BILL-SUB-0060] | Major | Untested |
| 61 | `BILL-SUB-0061` | Tra cứu trạng thái gói hiện tại (`/api/subscriptions/me`) [Database fixture=two future subscriptions, select greatest EndDate · token actor=Member 2001] — GET /api/subscriptions/me; actorResult=query subject 2001 only [BILL-SUB-0061] | Major | Untested |
| 62 | `BILL-SUB-0062` | Tra cứu trạng thái gói hiện tại (`/api/subscriptions/me`) [Database fixture=two future subscriptions, select greatest EndDate · token actor=Chef 3001] — GET /api/subscriptions/me; actorResult=query subject 3001 only [BILL-SUB-0062] | Major | Untested |
| 63 | `BILL-SUB-0063` | Tra cứu trạng thái gói hiện tại (`/api/subscriptions/me`) [Database fixture=two future subscriptions, select greatest EndDate · token actor=Admin 9001] — GET /api/subscriptions/me; actorResult=query subject 9001 only [BILL-SUB-0063] | Major | Untested |
| 64 | `BILL-SUB-0064` | Tra cứu trạng thái gói hiện tại (`/api/subscriptions/me`) [Database fixture=two future subscriptions, select greatest EndDate · token actor=Member 2002 with spoofed query userId=2001] — GET /api/subscriptions/me; actorResult=query subject 2002 only [BILL-SUB-0064] | Major | Untested |
| 65 | `BILL-SUB-0065` | Tra cứu trạng thái gói hiện tại (`/api/subscriptions/me`) [Database fixture=UTC and unspecified DateTime storage values · token actor=anonymous] — GET /api/subscriptions/me; actorResult=401 [BILL-SUB-0065] | Major | Untested |
| 66 | `BILL-SUB-0066` | Tra cứu trạng thái gói hiện tại (`/api/subscriptions/me`) [Database fixture=UTC and unspecified DateTime storage values · token actor=Guest token] — GET /api/subscriptions/me; actorResult=403 [BILL-SUB-0066] | Major | Untested |
| 67 | `BILL-SUB-0067` | Tra cứu trạng thái gói hiện tại (`/api/subscriptions/me`) [Database fixture=UTC and unspecified DateTime storage values · token actor=authenticated token with missing NameIdentifier] — GET /api/subscriptions/me; actorResult=401 [BILL-SUB-0067] | Major | Untested |
| 68 | `BILL-SUB-0068` | Tra cứu trạng thái gói hiện tại (`/api/subscriptions/me`) [Database fixture=UTC and unspecified DateTime storage values · token actor=authenticated token with nonnumeric subject] — GET /api/subscriptions/me; actorResult=401 [BILL-SUB-0068] | Major | Untested |
| 69 | `BILL-SUB-0069` | Tra cứu trạng thái gói hiện tại (`/api/subscriptions/me`) [Database fixture=UTC and unspecified DateTime storage values · token actor=Member 2001] — GET /api/subscriptions/me; actorResult=query subject 2001 only [BILL-SUB-0069] | Major | Untested |
| 70 | `BILL-SUB-0070` | Tra cứu trạng thái gói hiện tại (`/api/subscriptions/me`) [Database fixture=UTC and unspecified DateTime storage values · token actor=Chef 3001] — GET /api/subscriptions/me; actorResult=query subject 3001 only [BILL-SUB-0070] | Major | Untested |
| 71 | `BILL-SUB-0071` | Tra cứu trạng thái gói hiện tại (`/api/subscriptions/me`) [Database fixture=UTC and unspecified DateTime storage values · token actor=Admin 9001] — GET /api/subscriptions/me; actorResult=query subject 9001 only [BILL-SUB-0071] | Major | Untested |
| 72 | `BILL-SUB-0072` | Tra cứu trạng thái gói hiện tại (`/api/subscriptions/me`) [Database fixture=UTC and unspecified DateTime storage values · token actor=Member 2002 with spoofed query userId=2001] — GET /api/subscriptions/me; actorResult=query subject 2002 only [BILL-SUB-0072] | Major | Untested |
| 73 | `BILL-SUB-0073` | Tra cứu trạng thái gói hiện tại (`/api/subscriptions/me`) [Database fixture=many mixed users/statuses/dates · token actor=anonymous] — GET /api/subscriptions/me; actorResult=401 [BILL-SUB-0073] | Major | Untested |
| 74 | `BILL-SUB-0074` | Tra cứu trạng thái gói hiện tại (`/api/subscriptions/me`) [Database fixture=many mixed users/statuses/dates · token actor=Guest token] — GET /api/subscriptions/me; actorResult=403 [BILL-SUB-0074] | Major | Untested |
| 75 | `BILL-SUB-0075` | Tra cứu trạng thái gói hiện tại (`/api/subscriptions/me`) [Database fixture=many mixed users/statuses/dates · token actor=authenticated token with missing NameIdentifier] — GET /api/subscriptions/me; actorResult=401 [BILL-SUB-0075] | Major | Untested |
| 76 | `BILL-SUB-0076` | Tra cứu trạng thái gói hiện tại (`/api/subscriptions/me`) [Database fixture=many mixed users/statuses/dates · token actor=authenticated token with nonnumeric subject] — GET /api/subscriptions/me; actorResult=401 [BILL-SUB-0076] | Major | Untested |
| 77 | `BILL-SUB-0077` | Tra cứu trạng thái gói hiện tại (`/api/subscriptions/me`) [Database fixture=many mixed users/statuses/dates · token actor=Member 2001] — GET /api/subscriptions/me; actorResult=query subject 2001 only [BILL-SUB-0077] | Major | Untested |
| 78 | `BILL-SUB-0078` | Tra cứu trạng thái gói hiện tại (`/api/subscriptions/me`) [Database fixture=many mixed users/statuses/dates · token actor=Chef 3001] — GET /api/subscriptions/me; actorResult=query subject 3001 only [BILL-SUB-0078] | Major | Untested |
| 79 | `BILL-SUB-0079` | Tra cứu trạng thái gói hiện tại (`/api/subscriptions/me`) [Database fixture=many mixed users/statuses/dates · token actor=Admin 9001] — GET /api/subscriptions/me; actorResult=query subject 9001 only [BILL-SUB-0079] | Major | Untested |
| 80 | `BILL-SUB-0080` | Tra cứu trạng thái gói hiện tại (`/api/subscriptions/me`) [Database fixture=many mixed users/statuses/dates · token actor=Member 2002 with spoofed query userId=2001] — GET /api/subscriptions/me; actorResult=query subject 2002 only [BILL-SUB-0080] | Major | Untested |

## Chi tiết test case (đủ 14 phần tử)

### 1. BILL-SUB-0001 — Tra cứu trạng thái gói hiện tại (`/api/subscriptions/me`) [Database fixture=no subscriptions · token actor=anonymous] — GET /api/subscriptions/me; actorResult=401 [BILL-SUB-0001]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 1 |
| 2 | **ID/Mã kiểm thử** | BILL-SUB-0001 |
| 3 | **Tên kiểm thử** | Tra cứu trạng thái gói hiện tại (`/api/subscriptions/me`) [Database fixture=no subscriptions · token actor=anonymous] — GET /api/subscriptions/me; actorResult=401 [BILL-SUB-0001] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Current subscription lookup' khi 'Subscription data shape × identity claim' bằng dữ liệu 'GET /api/subscriptions/me; actorResult=401'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Billing; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Database fixture=no subscriptions; token actor=anonymous |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo subscription/payment/user/token fixtures đúng TestData; ghi snapshot SQL trước thao tác. 3) Thực hiện chính xác: GET /api/subscriptions/me; actor/service key/query/body from TestData; SQL and Payment fixtures from 02a. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Database fixture=no subscriptions · token actor=anonymous — GET /api/subscriptions/me; actorResult=401]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: Database fixture=no subscriptions · token actor=anonymous] Fixture: Database fixture=no subscriptions; token actor=anonymous; case input: GET /api/subscriptions/me; actorResult=401; request data/action: GET /api/subscriptions/me; actor/service key/query/body from TestData; SQL and Payment fixtures from 02a |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 401. Đối chiếu quyền/ownership và DTO allowlist; unauthorized không ghi dữ liệu; lịch sử chỉ thuộc user yêu cầu và không chứa PAN/CVV/service key. Xác nhận external service call count và payment/outbox effects đúng theo Expected; không để lộ service key/PAN/CVV. Expected theo source/acceptance: 401; subscription data is not returned [Đối chiếu cho biến thể: Database fixture=no subscriptions · token actor=anonymous — GET /api/subscriptions/me; actorResult=401] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: SubscriptionsController.GetCurrent/TryGetUserId; BillingApplicationService.GetCurrentSubscriptionAsync/ToDto. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 2. BILL-SUB-0002 — Tra cứu trạng thái gói hiện tại (`/api/subscriptions/me`) [Database fixture=no subscriptions · token actor=Guest token] — GET /api/subscriptions/me; actorResult=403 [BILL-SUB-0002]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 2 |
| 2 | **ID/Mã kiểm thử** | BILL-SUB-0002 |
| 3 | **Tên kiểm thử** | Tra cứu trạng thái gói hiện tại (`/api/subscriptions/me`) [Database fixture=no subscriptions · token actor=Guest token] — GET /api/subscriptions/me; actorResult=403 [BILL-SUB-0002] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Current subscription lookup' khi 'Subscription data shape × identity claim' bằng dữ liệu 'GET /api/subscriptions/me; actorResult=403'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Billing; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Database fixture=no subscriptions; token actor=Guest token |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo subscription/payment/user/token fixtures đúng TestData; ghi snapshot SQL trước thao tác. 3) Thực hiện chính xác: GET /api/subscriptions/me; actor/service key/query/body from TestData; SQL and Payment fixtures from 02a. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Database fixture=no subscriptions · token actor=Guest token — GET /api/subscriptions/me; actorResult=403]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: Database fixture=no subscriptions · token actor=Guest token] Fixture: Database fixture=no subscriptions; token actor=Guest token; case input: GET /api/subscriptions/me; actorResult=403; request data/action: GET /api/subscriptions/me; actor/service key/query/body from TestData; SQL and Payment fixtures from 02a |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 403. Đối chiếu quyền/ownership và DTO allowlist; unauthorized không ghi dữ liệu; lịch sử chỉ thuộc user yêu cầu và không chứa PAN/CVV/service key. Xác nhận external service call count và payment/outbox effects đúng theo Expected; không để lộ service key/PAN/CVV. Expected theo source/acceptance: 403; subscription data is not returned [Đối chiếu cho biến thể: Database fixture=no subscriptions · token actor=Guest token — GET /api/subscriptions/me; actorResult=403] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: SubscriptionsController.GetCurrent/TryGetUserId; BillingApplicationService.GetCurrentSubscriptionAsync/ToDto. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 3. BILL-SUB-0003 — Tra cứu trạng thái gói hiện tại (`/api/subscriptions/me`) [Database fixture=no subscriptions · token actor=authenticated token with missing NameIdentifier] — GET /api/subscriptions/me; actorResult=401 [BILL-SUB-0003]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 3 |
| 2 | **ID/Mã kiểm thử** | BILL-SUB-0003 |
| 3 | **Tên kiểm thử** | Tra cứu trạng thái gói hiện tại (`/api/subscriptions/me`) [Database fixture=no subscriptions · token actor=authenticated token with missing NameIdentifier] — GET /api/subscriptions/me; actorResult=401 [BILL-SUB-0003] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Current subscription lookup' khi 'Subscription data shape × identity claim' bằng dữ liệu 'GET /api/subscriptions/me; actorResult=401'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Billing; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Database fixture=no subscriptions; token actor=authenticated token with missing NameIdentifier |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo subscription/payment/user/token fixtures đúng TestData; ghi snapshot SQL trước thao tác. 3) Thực hiện chính xác: GET /api/subscriptions/me; actor/service key/query/body from TestData; SQL and Payment fixtures from 02a. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Database fixture=no subscriptions · token actor=authenticated token with missing NameIdentifier — GET /api/subscriptions/me; actorResult=401]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: Database fixture=no subscriptions · token actor=authenticated token with missing NameIdentifier] Fixture: Database fixture=no subscriptions; token actor=authenticated token with missing NameIdentifier; case input: GET /api/subscriptions/me; actorResult=401; request data/action: GET /api/subscriptions/me; actor/service key/query/body from TestData; SQL and Payment fixtures from 02a |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 401. Đối chiếu quyền/ownership và DTO allowlist; unauthorized không ghi dữ liệu; lịch sử chỉ thuộc user yêu cầu và không chứa PAN/CVV/service key. Xác nhận external service call count và payment/outbox effects đúng theo Expected; không để lộ service key/PAN/CVV. Expected theo source/acceptance: 401; subscription data is not returned [Đối chiếu cho biến thể: Database fixture=no subscriptions · token actor=authenticated token with missing NameIdentifier — GET /api/subscriptions/me; actorResult=401] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: SubscriptionsController.GetCurrent/TryGetUserId; BillingApplicationService.GetCurrentSubscriptionAsync/ToDto. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 4. BILL-SUB-0004 — Tra cứu trạng thái gói hiện tại (`/api/subscriptions/me`) [Database fixture=no subscriptions · token actor=authenticated token with nonnumeric subject] — GET /api/subscriptions/me; actorResult=401 [BILL-SUB-0004]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 4 |
| 2 | **ID/Mã kiểm thử** | BILL-SUB-0004 |
| 3 | **Tên kiểm thử** | Tra cứu trạng thái gói hiện tại (`/api/subscriptions/me`) [Database fixture=no subscriptions · token actor=authenticated token with nonnumeric subject] — GET /api/subscriptions/me; actorResult=401 [BILL-SUB-0004] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Current subscription lookup' khi 'Subscription data shape × identity claim' bằng dữ liệu 'GET /api/subscriptions/me; actorResult=401'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Billing; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Database fixture=no subscriptions; token actor=authenticated token with nonnumeric subject |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo subscription/payment/user/token fixtures đúng TestData; ghi snapshot SQL trước thao tác. 3) Thực hiện chính xác: GET /api/subscriptions/me; actor/service key/query/body from TestData; SQL and Payment fixtures from 02a. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Database fixture=no subscriptions · token actor=authenticated token with nonnumeric subject — GET /api/subscriptions/me; actorResult=401]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: Database fixture=no subscriptions · token actor=authenticated token with nonnumeric subject] Fixture: Database fixture=no subscriptions; token actor=authenticated token with nonnumeric subject; case input: GET /api/subscriptions/me; actorResult=401; request data/action: GET /api/subscriptions/me; actor/service key/query/body from TestData; SQL and Payment fixtures from 02a |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 401. Đối chiếu quyền/ownership và DTO allowlist; unauthorized không ghi dữ liệu; lịch sử chỉ thuộc user yêu cầu và không chứa PAN/CVV/service key. Xác nhận external service call count và payment/outbox effects đúng theo Expected; không để lộ service key/PAN/CVV. Expected theo source/acceptance: 401; subscription data is not returned [Đối chiếu cho biến thể: Database fixture=no subscriptions · token actor=authenticated token with nonnumeric subject — GET /api/subscriptions/me; actorResult=401] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: SubscriptionsController.GetCurrent/TryGetUserId; BillingApplicationService.GetCurrentSubscriptionAsync/ToDto. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 5. BILL-SUB-0005 — Tra cứu trạng thái gói hiện tại (`/api/subscriptions/me`) [Database fixture=no subscriptions · token actor=Member 2001] — GET /api/subscriptions/me; actorResult=query subject 2001 only [BILL-SUB-0005]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 5 |
| 2 | **ID/Mã kiểm thử** | BILL-SUB-0005 |
| 3 | **Tên kiểm thử** | Tra cứu trạng thái gói hiện tại (`/api/subscriptions/me`) [Database fixture=no subscriptions · token actor=Member 2001] — GET /api/subscriptions/me; actorResult=query subject 2001 only [BILL-SUB-0005] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Current subscription lookup' khi 'Subscription data shape × identity claim' bằng dữ liệu 'GET /api/subscriptions/me; actorResult=query subject 2001 only'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Billing; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Database fixture=no subscriptions; token actor=Member 2001 |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo subscription/payment/user/token fixtures đúng TestData; ghi snapshot SQL trước thao tác. 3) Thực hiện chính xác: GET /api/subscriptions/me; actor/service key/query/body from TestData; SQL and Payment fixtures from 02a. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Database fixture=no subscriptions · token actor=Member 2001 — GET /api/subscriptions/me; actorResult=query subject 2001 only]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: Database fixture=no subscriptions · token actor=Member 2001] Fixture: Database fixture=no subscriptions; token actor=Member 2001; case input: GET /api/subscriptions/me; actorResult=query subject 2001 only; request data/action: GET /api/subscriptions/me; actor/service key/query/body from TestData; SQL and Payment fixtures from 02a |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 404. Đối chiếu quyền/ownership và DTO allowlist; unauthorized không ghi dữ liệu; lịch sử chỉ thuộc user yêu cầu và không chứa PAN/CVV/service key. Xác nhận external service call count và payment/outbox effects đúng theo Expected; không để lộ service key/PAN/CVV. Expected theo source/acceptance: 404; no active record for caller; data for another user is not disclosed [Đối chiếu cho biến thể: Database fixture=no subscriptions · token actor=Member 2001 — GET /api/subscriptions/me; actorResult=query subject 2001 only] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: SubscriptionsController.GetCurrent/TryGetUserId; BillingApplicationService.GetCurrentSubscriptionAsync/ToDto. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 6. BILL-SUB-0006 — Tra cứu trạng thái gói hiện tại (`/api/subscriptions/me`) [Database fixture=no subscriptions · token actor=Chef 3001] — GET /api/subscriptions/me; actorResult=query subject 3001 only [BILL-SUB-0006]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 6 |
| 2 | **ID/Mã kiểm thử** | BILL-SUB-0006 |
| 3 | **Tên kiểm thử** | Tra cứu trạng thái gói hiện tại (`/api/subscriptions/me`) [Database fixture=no subscriptions · token actor=Chef 3001] — GET /api/subscriptions/me; actorResult=query subject 3001 only [BILL-SUB-0006] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Current subscription lookup' khi 'Subscription data shape × identity claim' bằng dữ liệu 'GET /api/subscriptions/me; actorResult=query subject 3001 only'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Billing; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Database fixture=no subscriptions; token actor=Chef 3001 |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo subscription/payment/user/token fixtures đúng TestData; ghi snapshot SQL trước thao tác. 3) Thực hiện chính xác: GET /api/subscriptions/me; actor/service key/query/body from TestData; SQL and Payment fixtures from 02a. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Database fixture=no subscriptions · token actor=Chef 3001 — GET /api/subscriptions/me; actorResult=query subject 3001 only]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: Database fixture=no subscriptions · token actor=Chef 3001] Fixture: Database fixture=no subscriptions; token actor=Chef 3001; case input: GET /api/subscriptions/me; actorResult=query subject 3001 only; request data/action: GET /api/subscriptions/me; actor/service key/query/body from TestData; SQL and Payment fixtures from 02a |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 404. Đối chiếu quyền/ownership và DTO allowlist; unauthorized không ghi dữ liệu; lịch sử chỉ thuộc user yêu cầu và không chứa PAN/CVV/service key. Xác nhận external service call count và payment/outbox effects đúng theo Expected; không để lộ service key/PAN/CVV. Expected theo source/acceptance: 404; no active record for caller; data for another user is not disclosed [Đối chiếu cho biến thể: Database fixture=no subscriptions · token actor=Chef 3001 — GET /api/subscriptions/me; actorResult=query subject 3001 only] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: SubscriptionsController.GetCurrent/TryGetUserId; BillingApplicationService.GetCurrentSubscriptionAsync/ToDto. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 7. BILL-SUB-0007 — Tra cứu trạng thái gói hiện tại (`/api/subscriptions/me`) [Database fixture=no subscriptions · token actor=Admin 9001] — GET /api/subscriptions/me; actorResult=query subject 9001 only [BILL-SUB-0007]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 7 |
| 2 | **ID/Mã kiểm thử** | BILL-SUB-0007 |
| 3 | **Tên kiểm thử** | Tra cứu trạng thái gói hiện tại (`/api/subscriptions/me`) [Database fixture=no subscriptions · token actor=Admin 9001] — GET /api/subscriptions/me; actorResult=query subject 9001 only [BILL-SUB-0007] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Current subscription lookup' khi 'Subscription data shape × identity claim' bằng dữ liệu 'GET /api/subscriptions/me; actorResult=query subject 9001 only'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Billing; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Database fixture=no subscriptions; token actor=Admin 9001 |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo subscription/payment/user/token fixtures đúng TestData; ghi snapshot SQL trước thao tác. 3) Thực hiện chính xác: GET /api/subscriptions/me; actor/service key/query/body from TestData; SQL and Payment fixtures from 02a. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Database fixture=no subscriptions · token actor=Admin 9001 — GET /api/subscriptions/me; actorResult=query subject 9001 only]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: Database fixture=no subscriptions · token actor=Admin 9001] Fixture: Database fixture=no subscriptions; token actor=Admin 9001; case input: GET /api/subscriptions/me; actorResult=query subject 9001 only; request data/action: GET /api/subscriptions/me; actor/service key/query/body from TestData; SQL and Payment fixtures from 02a |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 404. Đối chiếu quyền/ownership và DTO allowlist; unauthorized không ghi dữ liệu; lịch sử chỉ thuộc user yêu cầu và không chứa PAN/CVV/service key. Xác nhận external service call count và payment/outbox effects đúng theo Expected; không để lộ service key/PAN/CVV. Expected theo source/acceptance: 404; no active record for caller; data for another user is not disclosed [Đối chiếu cho biến thể: Database fixture=no subscriptions · token actor=Admin 9001 — GET /api/subscriptions/me; actorResult=query subject 9001 only] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: SubscriptionsController.GetCurrent/TryGetUserId; BillingApplicationService.GetCurrentSubscriptionAsync/ToDto. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 8. BILL-SUB-0008 — Tra cứu trạng thái gói hiện tại (`/api/subscriptions/me`) [Database fixture=no subscriptions · token actor=Member 2002 with spoofed query userId=2001] — GET /api/subscriptions/me; actorResult=query subject 2002 only [BILL-SUB-0008]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 8 |
| 2 | **ID/Mã kiểm thử** | BILL-SUB-0008 |
| 3 | **Tên kiểm thử** | Tra cứu trạng thái gói hiện tại (`/api/subscriptions/me`) [Database fixture=no subscriptions · token actor=Member 2002 with spoofed query userId=2001] — GET /api/subscriptions/me; actorResult=query subject 2002 only [BILL-SUB-0008] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Current subscription lookup' khi 'Subscription data shape × identity claim' bằng dữ liệu 'GET /api/subscriptions/me; actorResult=query subject 2002 only'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Billing; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Database fixture=no subscriptions; token actor=Member 2002 with spoofed query userId=2001 |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo subscription/payment/user/token fixtures đúng TestData; ghi snapshot SQL trước thao tác. 3) Thực hiện chính xác: GET /api/subscriptions/me; actor/service key/query/body from TestData; SQL and Payment fixtures from 02a. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Database fixture=no subscriptions · token actor=Member 2002 with spoofed query userId=2001 — GET /api/subscriptions/me; actorResult=query subject 2002 only]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: Database fixture=no subscriptions · token actor=Member 2002 with spoofed query userId=2001] Fixture: Database fixture=no subscriptions; token actor=Member 2002 with spoofed query userId=2001; case input: GET /api/subscriptions/me; actorResult=query subject 2002 only; request data/action: GET /api/subscriptions/me; actor/service key/query/body from TestData; SQL and Payment fixtures from 02a |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 404. Đối chiếu quyền/ownership và DTO allowlist; unauthorized không ghi dữ liệu; lịch sử chỉ thuộc user yêu cầu và không chứa PAN/CVV/service key. Xác nhận external service call count và payment/outbox effects đúng theo Expected; không để lộ service key/PAN/CVV. Expected theo source/acceptance: 404; no active record for caller; data for another user is not disclosed [Đối chiếu cho biến thể: Database fixture=no subscriptions · token actor=Member 2002 with spoofed query userId=2001 — GET /api/subscriptions/me; actorResult=query subject 2002 only] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: SubscriptionsController.GetCurrent/TryGetUserId; BillingApplicationService.GetCurrentSubscriptionAsync/ToDto. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 9. BILL-SUB-0009 — Tra cứu trạng thái gói hiện tại (`/api/subscriptions/me`) [Database fixture=one active future subscription · token actor=anonymous] — GET /api/subscriptions/me; actorResult=401 [BILL-SUB-0009]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 9 |
| 2 | **ID/Mã kiểm thử** | BILL-SUB-0009 |
| 3 | **Tên kiểm thử** | Tra cứu trạng thái gói hiện tại (`/api/subscriptions/me`) [Database fixture=one active future subscription · token actor=anonymous] — GET /api/subscriptions/me; actorResult=401 [BILL-SUB-0009] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Current subscription lookup' khi 'Subscription data shape × identity claim' bằng dữ liệu 'GET /api/subscriptions/me; actorResult=401'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Billing; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Database fixture=one active future subscription; token actor=anonymous |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo subscription/payment/user/token fixtures đúng TestData; ghi snapshot SQL trước thao tác. 3) Thực hiện chính xác: GET /api/subscriptions/me; actor/service key/query/body from TestData; SQL and Payment fixtures from 02a. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Database fixture=one active future subscription · token actor=anonymous — GET /api/subscriptions/me; actorResult=401]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: Database fixture=one active future subscription · token actor=anonymous] Fixture: Database fixture=one active future subscription; token actor=anonymous; case input: GET /api/subscriptions/me; actorResult=401; request data/action: GET /api/subscriptions/me; actor/service key/query/body from TestData; SQL and Payment fixtures from 02a |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 401. Đối chiếu quyền/ownership và DTO allowlist; unauthorized không ghi dữ liệu; lịch sử chỉ thuộc user yêu cầu và không chứa PAN/CVV/service key. Xác nhận external service call count và payment/outbox effects đúng theo Expected; không để lộ service key/PAN/CVV. Expected theo source/acceptance: 401; subscription data is not returned [Đối chiếu cho biến thể: Database fixture=one active future subscription · token actor=anonymous — GET /api/subscriptions/me; actorResult=401] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: SubscriptionsController.GetCurrent/TryGetUserId; BillingApplicationService.GetCurrentSubscriptionAsync/ToDto. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 10. BILL-SUB-0010 — Tra cứu trạng thái gói hiện tại (`/api/subscriptions/me`) [Database fixture=one active future subscription · token actor=Guest token] — GET /api/subscriptions/me; actorResult=403 [BILL-SUB-0010]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 10 |
| 2 | **ID/Mã kiểm thử** | BILL-SUB-0010 |
| 3 | **Tên kiểm thử** | Tra cứu trạng thái gói hiện tại (`/api/subscriptions/me`) [Database fixture=one active future subscription · token actor=Guest token] — GET /api/subscriptions/me; actorResult=403 [BILL-SUB-0010] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Current subscription lookup' khi 'Subscription data shape × identity claim' bằng dữ liệu 'GET /api/subscriptions/me; actorResult=403'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Billing; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Database fixture=one active future subscription; token actor=Guest token |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo subscription/payment/user/token fixtures đúng TestData; ghi snapshot SQL trước thao tác. 3) Thực hiện chính xác: GET /api/subscriptions/me; actor/service key/query/body from TestData; SQL and Payment fixtures from 02a. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Database fixture=one active future subscription · token actor=Guest token — GET /api/subscriptions/me; actorResult=403]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: Database fixture=one active future subscription · token actor=Guest token] Fixture: Database fixture=one active future subscription; token actor=Guest token; case input: GET /api/subscriptions/me; actorResult=403; request data/action: GET /api/subscriptions/me; actor/service key/query/body from TestData; SQL and Payment fixtures from 02a |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 403. Đối chiếu quyền/ownership và DTO allowlist; unauthorized không ghi dữ liệu; lịch sử chỉ thuộc user yêu cầu và không chứa PAN/CVV/service key. Xác nhận external service call count và payment/outbox effects đúng theo Expected; không để lộ service key/PAN/CVV. Expected theo source/acceptance: 403; subscription data is not returned [Đối chiếu cho biến thể: Database fixture=one active future subscription · token actor=Guest token — GET /api/subscriptions/me; actorResult=403] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: SubscriptionsController.GetCurrent/TryGetUserId; BillingApplicationService.GetCurrentSubscriptionAsync/ToDto. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 11. BILL-SUB-0011 — Tra cứu trạng thái gói hiện tại (`/api/subscriptions/me`) [Database fixture=one active future subscription · token actor=authenticated token with missing NameIdentifier] — GET /api/subscriptions/me; actorResult=401 [BILL-SUB-0011]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 11 |
| 2 | **ID/Mã kiểm thử** | BILL-SUB-0011 |
| 3 | **Tên kiểm thử** | Tra cứu trạng thái gói hiện tại (`/api/subscriptions/me`) [Database fixture=one active future subscription · token actor=authenticated token with missing NameIdentifier] — GET /api/subscriptions/me; actorResult=401 [BILL-SUB-0011] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Current subscription lookup' khi 'Subscription data shape × identity claim' bằng dữ liệu 'GET /api/subscriptions/me; actorResult=401'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Billing; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Database fixture=one active future subscription; token actor=authenticated token with missing NameIdentifier |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo subscription/payment/user/token fixtures đúng TestData; ghi snapshot SQL trước thao tác. 3) Thực hiện chính xác: GET /api/subscriptions/me; actor/service key/query/body from TestData; SQL and Payment fixtures from 02a. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Database fixture=one active future subscription · token actor=authenticated token with missing NameIdentifier — GET /api/subscriptions/me; actorResult=401]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: Database fixture=one active future subscription · token actor=authenticated token with missing NameIdentifier] Fixture: Database fixture=one active future subscription; token actor=authenticated token with missing NameIdentifier; case input: GET /api/subscriptions/me; actorResult=401; request data/action: GET /api/subscriptions/me; actor/service key/query/body from TestData; SQL and Payment fixtures from 02a |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 401. Đối chiếu quyền/ownership và DTO allowlist; unauthorized không ghi dữ liệu; lịch sử chỉ thuộc user yêu cầu và không chứa PAN/CVV/service key. Xác nhận external service call count và payment/outbox effects đúng theo Expected; không để lộ service key/PAN/CVV. Expected theo source/acceptance: 401; subscription data is not returned [Đối chiếu cho biến thể: Database fixture=one active future subscription · token actor=authenticated token with missing NameIdentifier — GET /api/subscriptions/me; actorResult=401] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: SubscriptionsController.GetCurrent/TryGetUserId; BillingApplicationService.GetCurrentSubscriptionAsync/ToDto. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 12. BILL-SUB-0012 — Tra cứu trạng thái gói hiện tại (`/api/subscriptions/me`) [Database fixture=one active future subscription · token actor=authenticated token with nonnumeric subject] — GET /api/subscriptions/me; actorResult=401 [BILL-SUB-0012]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 12 |
| 2 | **ID/Mã kiểm thử** | BILL-SUB-0012 |
| 3 | **Tên kiểm thử** | Tra cứu trạng thái gói hiện tại (`/api/subscriptions/me`) [Database fixture=one active future subscription · token actor=authenticated token with nonnumeric subject] — GET /api/subscriptions/me; actorResult=401 [BILL-SUB-0012] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Current subscription lookup' khi 'Subscription data shape × identity claim' bằng dữ liệu 'GET /api/subscriptions/me; actorResult=401'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Billing; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Database fixture=one active future subscription; token actor=authenticated token with nonnumeric subject |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo subscription/payment/user/token fixtures đúng TestData; ghi snapshot SQL trước thao tác. 3) Thực hiện chính xác: GET /api/subscriptions/me; actor/service key/query/body from TestData; SQL and Payment fixtures from 02a. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Database fixture=one active future subscription · token actor=authenticated token with nonnumeric subject — GET /api/subscriptions/me; actorResult=401]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: Database fixture=one active future subscription · token actor=authenticated token with nonnumeric subject] Fixture: Database fixture=one active future subscription; token actor=authenticated token with nonnumeric subject; case input: GET /api/subscriptions/me; actorResult=401; request data/action: GET /api/subscriptions/me; actor/service key/query/body from TestData; SQL and Payment fixtures from 02a |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 401. Đối chiếu quyền/ownership và DTO allowlist; unauthorized không ghi dữ liệu; lịch sử chỉ thuộc user yêu cầu và không chứa PAN/CVV/service key. Xác nhận external service call count và payment/outbox effects đúng theo Expected; không để lộ service key/PAN/CVV. Expected theo source/acceptance: 401; subscription data is not returned [Đối chiếu cho biến thể: Database fixture=one active future subscription · token actor=authenticated token with nonnumeric subject — GET /api/subscriptions/me; actorResult=401] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: SubscriptionsController.GetCurrent/TryGetUserId; BillingApplicationService.GetCurrentSubscriptionAsync/ToDto. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 13. BILL-SUB-0013 — Tra cứu trạng thái gói hiện tại (`/api/subscriptions/me`) [Database fixture=one active future subscription · token actor=Member 2001] — GET /api/subscriptions/me; actorResult=query subject 2001 only [BILL-SUB-0013]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 13 |
| 2 | **ID/Mã kiểm thử** | BILL-SUB-0013 |
| 3 | **Tên kiểm thử** | Tra cứu trạng thái gói hiện tại (`/api/subscriptions/me`) [Database fixture=one active future subscription · token actor=Member 2001] — GET /api/subscriptions/me; actorResult=query subject 2001 only [BILL-SUB-0013] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Current subscription lookup' khi 'Subscription data shape × identity claim' bằng dữ liệu 'GET /api/subscriptions/me; actorResult=query subject 2001 only'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Billing; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Database fixture=one active future subscription; token actor=Member 2001 |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo subscription/payment/user/token fixtures đúng TestData; ghi snapshot SQL trước thao tác. 3) Thực hiện chính xác: GET /api/subscriptions/me; actor/service key/query/body from TestData; SQL and Payment fixtures from 02a. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Database fixture=one active future subscription · token actor=Member 2001 — GET /api/subscriptions/me; actorResult=query subject 2001 only]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: Database fixture=one active future subscription · token actor=Member 2001] Fixture: Database fixture=one active future subscription; token actor=Member 2001; case input: GET /api/subscriptions/me; actorResult=query subject 2001 only; request data/action: GET /api/subscriptions/me; actor/service key/query/body from TestData; SQL and Payment fixtures from 02a |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 200. Đối chiếu quyền/ownership và DTO allowlist; unauthorized không ghi dữ liệu; lịch sử chỉ thuộc user yêu cầu và không chứa PAN/CVV/service key. Xác nhận external service call count và payment/outbox effects đúng theo Expected; không để lộ service key/PAN/CVV. Expected theo source/acceptance: 200; select current caller latest EndDateUtc > now; DTO IsActive reflects end-date comparison; timestamps are UTC [Đối chiếu cho biến thể: Database fixture=one active future subscription · token actor=Member 2001 — GET /api/subscriptions/me; actorResult=query subject 2001 only] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: SubscriptionsController.GetCurrent/TryGetUserId; BillingApplicationService.GetCurrentSubscriptionAsync/ToDto. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 14. BILL-SUB-0014 — Tra cứu trạng thái gói hiện tại (`/api/subscriptions/me`) [Database fixture=one active future subscription · token actor=Chef 3001] — GET /api/subscriptions/me; actorResult=query subject 3001 only [BILL-SUB-0014]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 14 |
| 2 | **ID/Mã kiểm thử** | BILL-SUB-0014 |
| 3 | **Tên kiểm thử** | Tra cứu trạng thái gói hiện tại (`/api/subscriptions/me`) [Database fixture=one active future subscription · token actor=Chef 3001] — GET /api/subscriptions/me; actorResult=query subject 3001 only [BILL-SUB-0014] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Current subscription lookup' khi 'Subscription data shape × identity claim' bằng dữ liệu 'GET /api/subscriptions/me; actorResult=query subject 3001 only'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Billing; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Database fixture=one active future subscription; token actor=Chef 3001 |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo subscription/payment/user/token fixtures đúng TestData; ghi snapshot SQL trước thao tác. 3) Thực hiện chính xác: GET /api/subscriptions/me; actor/service key/query/body from TestData; SQL and Payment fixtures from 02a. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Database fixture=one active future subscription · token actor=Chef 3001 — GET /api/subscriptions/me; actorResult=query subject 3001 only]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: Database fixture=one active future subscription · token actor=Chef 3001] Fixture: Database fixture=one active future subscription; token actor=Chef 3001; case input: GET /api/subscriptions/me; actorResult=query subject 3001 only; request data/action: GET /api/subscriptions/me; actor/service key/query/body from TestData; SQL and Payment fixtures from 02a |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 200. Đối chiếu quyền/ownership và DTO allowlist; unauthorized không ghi dữ liệu; lịch sử chỉ thuộc user yêu cầu và không chứa PAN/CVV/service key. Xác nhận external service call count và payment/outbox effects đúng theo Expected; không để lộ service key/PAN/CVV. Expected theo source/acceptance: 200; select current caller latest EndDateUtc > now; DTO IsActive reflects end-date comparison; timestamps are UTC [Đối chiếu cho biến thể: Database fixture=one active future subscription · token actor=Chef 3001 — GET /api/subscriptions/me; actorResult=query subject 3001 only] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: SubscriptionsController.GetCurrent/TryGetUserId; BillingApplicationService.GetCurrentSubscriptionAsync/ToDto. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 15. BILL-SUB-0015 — Tra cứu trạng thái gói hiện tại (`/api/subscriptions/me`) [Database fixture=one active future subscription · token actor=Admin 9001] — GET /api/subscriptions/me; actorResult=query subject 9001 only [BILL-SUB-0015]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 15 |
| 2 | **ID/Mã kiểm thử** | BILL-SUB-0015 |
| 3 | **Tên kiểm thử** | Tra cứu trạng thái gói hiện tại (`/api/subscriptions/me`) [Database fixture=one active future subscription · token actor=Admin 9001] — GET /api/subscriptions/me; actorResult=query subject 9001 only [BILL-SUB-0015] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Current subscription lookup' khi 'Subscription data shape × identity claim' bằng dữ liệu 'GET /api/subscriptions/me; actorResult=query subject 9001 only'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Billing; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Database fixture=one active future subscription; token actor=Admin 9001 |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo subscription/payment/user/token fixtures đúng TestData; ghi snapshot SQL trước thao tác. 3) Thực hiện chính xác: GET /api/subscriptions/me; actor/service key/query/body from TestData; SQL and Payment fixtures from 02a. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Database fixture=one active future subscription · token actor=Admin 9001 — GET /api/subscriptions/me; actorResult=query subject 9001 only]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: Database fixture=one active future subscription · token actor=Admin 9001] Fixture: Database fixture=one active future subscription; token actor=Admin 9001; case input: GET /api/subscriptions/me; actorResult=query subject 9001 only; request data/action: GET /api/subscriptions/me; actor/service key/query/body from TestData; SQL and Payment fixtures from 02a |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 200. Đối chiếu quyền/ownership và DTO allowlist; unauthorized không ghi dữ liệu; lịch sử chỉ thuộc user yêu cầu và không chứa PAN/CVV/service key. Xác nhận external service call count và payment/outbox effects đúng theo Expected; không để lộ service key/PAN/CVV. Expected theo source/acceptance: 200; select current caller latest EndDateUtc > now; DTO IsActive reflects end-date comparison; timestamps are UTC [Đối chiếu cho biến thể: Database fixture=one active future subscription · token actor=Admin 9001 — GET /api/subscriptions/me; actorResult=query subject 9001 only] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: SubscriptionsController.GetCurrent/TryGetUserId; BillingApplicationService.GetCurrentSubscriptionAsync/ToDto. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 16. BILL-SUB-0016 — Tra cứu trạng thái gói hiện tại (`/api/subscriptions/me`) [Database fixture=one active future subscription · token actor=Member 2002 with spoofed query userId=2001] — GET /api/subscriptions/me; actorResult=query subject 2002 only [BILL-SUB-0016]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 16 |
| 2 | **ID/Mã kiểm thử** | BILL-SUB-0016 |
| 3 | **Tên kiểm thử** | Tra cứu trạng thái gói hiện tại (`/api/subscriptions/me`) [Database fixture=one active future subscription · token actor=Member 2002 with spoofed query userId=2001] — GET /api/subscriptions/me; actorResult=query subject 2002 only [BILL-SUB-0016] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Current subscription lookup' khi 'Subscription data shape × identity claim' bằng dữ liệu 'GET /api/subscriptions/me; actorResult=query subject 2002 only'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Billing; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Database fixture=one active future subscription; token actor=Member 2002 with spoofed query userId=2001 |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo subscription/payment/user/token fixtures đúng TestData; ghi snapshot SQL trước thao tác. 3) Thực hiện chính xác: GET /api/subscriptions/me; actor/service key/query/body from TestData; SQL and Payment fixtures from 02a. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Database fixture=one active future subscription · token actor=Member 2002 with spoofed query userId=2001 — GET /api/subscriptions/me; actorResult=query subject 2002 only]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: Database fixture=one active future subscription · token actor=Member 2002 with spoofed query userId=2001] Fixture: Database fixture=one active future subscription; token actor=Member 2002 with spoofed query userId=2001; case input: GET /api/subscriptions/me; actorResult=query subject 2002 only; request data/action: GET /api/subscriptions/me; actor/service key/query/body from TestData; SQL and Payment fixtures from 02a |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 200. Đối chiếu quyền/ownership và DTO allowlist; unauthorized không ghi dữ liệu; lịch sử chỉ thuộc user yêu cầu và không chứa PAN/CVV/service key. Xác nhận external service call count và payment/outbox effects đúng theo Expected; không để lộ service key/PAN/CVV. Expected theo source/acceptance: 200; select current caller latest EndDateUtc > now; DTO IsActive reflects end-date comparison; timestamps are UTC [Đối chiếu cho biến thể: Database fixture=one active future subscription · token actor=Member 2002 with spoofed query userId=2001 — GET /api/subscriptions/me; actorResult=query subject 2002 only] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: SubscriptionsController.GetCurrent/TryGetUserId; BillingApplicationService.GetCurrentSubscriptionAsync/ToDto. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 17. BILL-SUB-0017 — Tra cứu trạng thái gói hiện tại (`/api/subscriptions/me`) [Database fixture=EndDate exactly equals captured now · token actor=anonymous] — GET /api/subscriptions/me; actorResult=401 [BILL-SUB-0017]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 17 |
| 2 | **ID/Mã kiểm thử** | BILL-SUB-0017 |
| 3 | **Tên kiểm thử** | Tra cứu trạng thái gói hiện tại (`/api/subscriptions/me`) [Database fixture=EndDate exactly equals captured now · token actor=anonymous] — GET /api/subscriptions/me; actorResult=401 [BILL-SUB-0017] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Current subscription lookup' khi 'Subscription data shape × identity claim' bằng dữ liệu 'GET /api/subscriptions/me; actorResult=401'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Billing; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Database fixture=EndDate exactly equals captured now; token actor=anonymous |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo subscription/payment/user/token fixtures đúng TestData; ghi snapshot SQL trước thao tác. 3) Thực hiện chính xác: GET /api/subscriptions/me; actor/service key/query/body from TestData; SQL and Payment fixtures from 02a. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Database fixture=EndDate exactly equals captured now · token actor=anonymous — GET /api/subscriptions/me; actorResult=401]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: Database fixture=EndDate exactly equals captured now · token actor=anonymous] Fixture: Database fixture=EndDate exactly equals captured now; token actor=anonymous; case input: GET /api/subscriptions/me; actorResult=401; request data/action: GET /api/subscriptions/me; actor/service key/query/body from TestData; SQL and Payment fixtures from 02a |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 401. Đối chiếu quyền/ownership và DTO allowlist; unauthorized không ghi dữ liệu; lịch sử chỉ thuộc user yêu cầu và không chứa PAN/CVV/service key. Xác nhận external service call count và payment/outbox effects đúng theo Expected; không để lộ service key/PAN/CVV. Expected theo source/acceptance: 401; subscription data is not returned [Đối chiếu cho biến thể: Database fixture=EndDate exactly equals captured now · token actor=anonymous — GET /api/subscriptions/me; actorResult=401] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: SubscriptionsController.GetCurrent/TryGetUserId; BillingApplicationService.GetCurrentSubscriptionAsync/ToDto. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 18. BILL-SUB-0018 — Tra cứu trạng thái gói hiện tại (`/api/subscriptions/me`) [Database fixture=EndDate exactly equals captured now · token actor=Guest token] — GET /api/subscriptions/me; actorResult=403 [BILL-SUB-0018]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 18 |
| 2 | **ID/Mã kiểm thử** | BILL-SUB-0018 |
| 3 | **Tên kiểm thử** | Tra cứu trạng thái gói hiện tại (`/api/subscriptions/me`) [Database fixture=EndDate exactly equals captured now · token actor=Guest token] — GET /api/subscriptions/me; actorResult=403 [BILL-SUB-0018] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Current subscription lookup' khi 'Subscription data shape × identity claim' bằng dữ liệu 'GET /api/subscriptions/me; actorResult=403'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Billing; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Database fixture=EndDate exactly equals captured now; token actor=Guest token |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo subscription/payment/user/token fixtures đúng TestData; ghi snapshot SQL trước thao tác. 3) Thực hiện chính xác: GET /api/subscriptions/me; actor/service key/query/body from TestData; SQL and Payment fixtures from 02a. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Database fixture=EndDate exactly equals captured now · token actor=Guest token — GET /api/subscriptions/me; actorResult=403]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: Database fixture=EndDate exactly equals captured now · token actor=Guest token] Fixture: Database fixture=EndDate exactly equals captured now; token actor=Guest token; case input: GET /api/subscriptions/me; actorResult=403; request data/action: GET /api/subscriptions/me; actor/service key/query/body from TestData; SQL and Payment fixtures from 02a |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 403. Đối chiếu quyền/ownership và DTO allowlist; unauthorized không ghi dữ liệu; lịch sử chỉ thuộc user yêu cầu và không chứa PAN/CVV/service key. Xác nhận external service call count và payment/outbox effects đúng theo Expected; không để lộ service key/PAN/CVV. Expected theo source/acceptance: 403; subscription data is not returned [Đối chiếu cho biến thể: Database fixture=EndDate exactly equals captured now · token actor=Guest token — GET /api/subscriptions/me; actorResult=403] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: SubscriptionsController.GetCurrent/TryGetUserId; BillingApplicationService.GetCurrentSubscriptionAsync/ToDto. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 19. BILL-SUB-0019 — Tra cứu trạng thái gói hiện tại (`/api/subscriptions/me`) [Database fixture=EndDate exactly equals captured now · token actor=authenticated token with missing NameIdentifier] — GET /api/subscriptions/me; actorResult=401 [BILL-SUB-0019]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 19 |
| 2 | **ID/Mã kiểm thử** | BILL-SUB-0019 |
| 3 | **Tên kiểm thử** | Tra cứu trạng thái gói hiện tại (`/api/subscriptions/me`) [Database fixture=EndDate exactly equals captured now · token actor=authenticated token with missing NameIdentifier] — GET /api/subscriptions/me; actorResult=401 [BILL-SUB-0019] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Current subscription lookup' khi 'Subscription data shape × identity claim' bằng dữ liệu 'GET /api/subscriptions/me; actorResult=401'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Billing; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Database fixture=EndDate exactly equals captured now; token actor=authenticated token with missing NameIdentifier |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo subscription/payment/user/token fixtures đúng TestData; ghi snapshot SQL trước thao tác. 3) Thực hiện chính xác: GET /api/subscriptions/me; actor/service key/query/body from TestData; SQL and Payment fixtures from 02a. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Database fixture=EndDate exactly equals captured now · token actor=authenticated token with missing NameIdentifier — GET /api/subscriptions/me; actorResult=401]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: Database fixture=EndDate exactly equals captured now · token actor=authenticated token with missing NameIdentifier] Fixture: Database fixture=EndDate exactly equals captured now; token actor=authenticated token with missing NameIdentifier; case input: GET /api/subscriptions/me; actorResult=401; request data/action: GET /api/subscriptions/me; actor/service key/query/body from TestData; SQL and Payment fixtures from 02a |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 401. Đối chiếu quyền/ownership và DTO allowlist; unauthorized không ghi dữ liệu; lịch sử chỉ thuộc user yêu cầu và không chứa PAN/CVV/service key. Xác nhận external service call count và payment/outbox effects đúng theo Expected; không để lộ service key/PAN/CVV. Expected theo source/acceptance: 401; subscription data is not returned [Đối chiếu cho biến thể: Database fixture=EndDate exactly equals captured now · token actor=authenticated token with missing NameIdentifier — GET /api/subscriptions/me; actorResult=401] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: SubscriptionsController.GetCurrent/TryGetUserId; BillingApplicationService.GetCurrentSubscriptionAsync/ToDto. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 20. BILL-SUB-0020 — Tra cứu trạng thái gói hiện tại (`/api/subscriptions/me`) [Database fixture=EndDate exactly equals captured now · token actor=authenticated token with nonnumeric subject] — GET /api/subscriptions/me; actorResult=401 [BILL-SUB-0020]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 20 |
| 2 | **ID/Mã kiểm thử** | BILL-SUB-0020 |
| 3 | **Tên kiểm thử** | Tra cứu trạng thái gói hiện tại (`/api/subscriptions/me`) [Database fixture=EndDate exactly equals captured now · token actor=authenticated token with nonnumeric subject] — GET /api/subscriptions/me; actorResult=401 [BILL-SUB-0020] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Current subscription lookup' khi 'Subscription data shape × identity claim' bằng dữ liệu 'GET /api/subscriptions/me; actorResult=401'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Billing; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Database fixture=EndDate exactly equals captured now; token actor=authenticated token with nonnumeric subject |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo subscription/payment/user/token fixtures đúng TestData; ghi snapshot SQL trước thao tác. 3) Thực hiện chính xác: GET /api/subscriptions/me; actor/service key/query/body from TestData; SQL and Payment fixtures from 02a. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Database fixture=EndDate exactly equals captured now · token actor=authenticated token with nonnumeric subject — GET /api/subscriptions/me; actorResult=401]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: Database fixture=EndDate exactly equals captured now · token actor=authenticated token with nonnumeric subject] Fixture: Database fixture=EndDate exactly equals captured now; token actor=authenticated token with nonnumeric subject; case input: GET /api/subscriptions/me; actorResult=401; request data/action: GET /api/subscriptions/me; actor/service key/query/body from TestData; SQL and Payment fixtures from 02a |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 401. Đối chiếu quyền/ownership và DTO allowlist; unauthorized không ghi dữ liệu; lịch sử chỉ thuộc user yêu cầu và không chứa PAN/CVV/service key. Xác nhận external service call count và payment/outbox effects đúng theo Expected; không để lộ service key/PAN/CVV. Expected theo source/acceptance: 401; subscription data is not returned [Đối chiếu cho biến thể: Database fixture=EndDate exactly equals captured now · token actor=authenticated token with nonnumeric subject — GET /api/subscriptions/me; actorResult=401] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: SubscriptionsController.GetCurrent/TryGetUserId; BillingApplicationService.GetCurrentSubscriptionAsync/ToDto. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 21. BILL-SUB-0021 — Tra cứu trạng thái gói hiện tại (`/api/subscriptions/me`) [Database fixture=EndDate exactly equals captured now · token actor=Member 2001] — GET /api/subscriptions/me; actorResult=query subject 2001 only [BILL-SUB-0021]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 21 |
| 2 | **ID/Mã kiểm thử** | BILL-SUB-0021 |
| 3 | **Tên kiểm thử** | Tra cứu trạng thái gói hiện tại (`/api/subscriptions/me`) [Database fixture=EndDate exactly equals captured now · token actor=Member 2001] — GET /api/subscriptions/me; actorResult=query subject 2001 only [BILL-SUB-0021] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Current subscription lookup' khi 'Subscription data shape × identity claim' bằng dữ liệu 'GET /api/subscriptions/me; actorResult=query subject 2001 only'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Billing; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Database fixture=EndDate exactly equals captured now; token actor=Member 2001 |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo subscription/payment/user/token fixtures đúng TestData; ghi snapshot SQL trước thao tác. 3) Thực hiện chính xác: GET /api/subscriptions/me; actor/service key/query/body from TestData; SQL and Payment fixtures from 02a. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Database fixture=EndDate exactly equals captured now · token actor=Member 2001 — GET /api/subscriptions/me; actorResult=query subject 2001 only]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: Database fixture=EndDate exactly equals captured now · token actor=Member 2001] Fixture: Database fixture=EndDate exactly equals captured now; token actor=Member 2001; case input: GET /api/subscriptions/me; actorResult=query subject 2001 only; request data/action: GET /api/subscriptions/me; actor/service key/query/body from TestData; SQL and Payment fixtures from 02a |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 200. Đối chiếu quyền/ownership và DTO allowlist; unauthorized không ghi dữ liệu; lịch sử chỉ thuộc user yêu cầu và không chứa PAN/CVV/service key. Xác nhận external service call count và payment/outbox effects đúng theo Expected; không để lộ service key/PAN/CVV. Expected theo source/acceptance: 200; select current caller latest EndDateUtc > now; DTO IsActive reflects end-date comparison; timestamps are UTC [Đối chiếu cho biến thể: Database fixture=EndDate exactly equals captured now · token actor=Member 2001 — GET /api/subscriptions/me; actorResult=query subject 2001 only] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: SubscriptionsController.GetCurrent/TryGetUserId; BillingApplicationService.GetCurrentSubscriptionAsync/ToDto. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 22. BILL-SUB-0022 — Tra cứu trạng thái gói hiện tại (`/api/subscriptions/me`) [Database fixture=EndDate exactly equals captured now · token actor=Chef 3001] — GET /api/subscriptions/me; actorResult=query subject 3001 only [BILL-SUB-0022]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 22 |
| 2 | **ID/Mã kiểm thử** | BILL-SUB-0022 |
| 3 | **Tên kiểm thử** | Tra cứu trạng thái gói hiện tại (`/api/subscriptions/me`) [Database fixture=EndDate exactly equals captured now · token actor=Chef 3001] — GET /api/subscriptions/me; actorResult=query subject 3001 only [BILL-SUB-0022] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Current subscription lookup' khi 'Subscription data shape × identity claim' bằng dữ liệu 'GET /api/subscriptions/me; actorResult=query subject 3001 only'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Billing; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Database fixture=EndDate exactly equals captured now; token actor=Chef 3001 |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo subscription/payment/user/token fixtures đúng TestData; ghi snapshot SQL trước thao tác. 3) Thực hiện chính xác: GET /api/subscriptions/me; actor/service key/query/body from TestData; SQL and Payment fixtures from 02a. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Database fixture=EndDate exactly equals captured now · token actor=Chef 3001 — GET /api/subscriptions/me; actorResult=query subject 3001 only]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: Database fixture=EndDate exactly equals captured now · token actor=Chef 3001] Fixture: Database fixture=EndDate exactly equals captured now; token actor=Chef 3001; case input: GET /api/subscriptions/me; actorResult=query subject 3001 only; request data/action: GET /api/subscriptions/me; actor/service key/query/body from TestData; SQL and Payment fixtures from 02a |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 200. Đối chiếu quyền/ownership và DTO allowlist; unauthorized không ghi dữ liệu; lịch sử chỉ thuộc user yêu cầu và không chứa PAN/CVV/service key. Xác nhận external service call count và payment/outbox effects đúng theo Expected; không để lộ service key/PAN/CVV. Expected theo source/acceptance: 200; select current caller latest EndDateUtc > now; DTO IsActive reflects end-date comparison; timestamps are UTC [Đối chiếu cho biến thể: Database fixture=EndDate exactly equals captured now · token actor=Chef 3001 — GET /api/subscriptions/me; actorResult=query subject 3001 only] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: SubscriptionsController.GetCurrent/TryGetUserId; BillingApplicationService.GetCurrentSubscriptionAsync/ToDto. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 23. BILL-SUB-0023 — Tra cứu trạng thái gói hiện tại (`/api/subscriptions/me`) [Database fixture=EndDate exactly equals captured now · token actor=Admin 9001] — GET /api/subscriptions/me; actorResult=query subject 9001 only [BILL-SUB-0023]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 23 |
| 2 | **ID/Mã kiểm thử** | BILL-SUB-0023 |
| 3 | **Tên kiểm thử** | Tra cứu trạng thái gói hiện tại (`/api/subscriptions/me`) [Database fixture=EndDate exactly equals captured now · token actor=Admin 9001] — GET /api/subscriptions/me; actorResult=query subject 9001 only [BILL-SUB-0023] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Current subscription lookup' khi 'Subscription data shape × identity claim' bằng dữ liệu 'GET /api/subscriptions/me; actorResult=query subject 9001 only'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Billing; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Database fixture=EndDate exactly equals captured now; token actor=Admin 9001 |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo subscription/payment/user/token fixtures đúng TestData; ghi snapshot SQL trước thao tác. 3) Thực hiện chính xác: GET /api/subscriptions/me; actor/service key/query/body from TestData; SQL and Payment fixtures from 02a. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Database fixture=EndDate exactly equals captured now · token actor=Admin 9001 — GET /api/subscriptions/me; actorResult=query subject 9001 only]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: Database fixture=EndDate exactly equals captured now · token actor=Admin 9001] Fixture: Database fixture=EndDate exactly equals captured now; token actor=Admin 9001; case input: GET /api/subscriptions/me; actorResult=query subject 9001 only; request data/action: GET /api/subscriptions/me; actor/service key/query/body from TestData; SQL and Payment fixtures from 02a |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 200. Đối chiếu quyền/ownership và DTO allowlist; unauthorized không ghi dữ liệu; lịch sử chỉ thuộc user yêu cầu và không chứa PAN/CVV/service key. Xác nhận external service call count và payment/outbox effects đúng theo Expected; không để lộ service key/PAN/CVV. Expected theo source/acceptance: 200; select current caller latest EndDateUtc > now; DTO IsActive reflects end-date comparison; timestamps are UTC [Đối chiếu cho biến thể: Database fixture=EndDate exactly equals captured now · token actor=Admin 9001 — GET /api/subscriptions/me; actorResult=query subject 9001 only] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: SubscriptionsController.GetCurrent/TryGetUserId; BillingApplicationService.GetCurrentSubscriptionAsync/ToDto. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 24. BILL-SUB-0024 — Tra cứu trạng thái gói hiện tại (`/api/subscriptions/me`) [Database fixture=EndDate exactly equals captured now · token actor=Member 2002 with spoofed query userId=2001] — GET /api/subscriptions/me; actorResult=query subject 2002 only [BILL-SUB-0024]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 24 |
| 2 | **ID/Mã kiểm thử** | BILL-SUB-0024 |
| 3 | **Tên kiểm thử** | Tra cứu trạng thái gói hiện tại (`/api/subscriptions/me`) [Database fixture=EndDate exactly equals captured now · token actor=Member 2002 with spoofed query userId=2001] — GET /api/subscriptions/me; actorResult=query subject 2002 only [BILL-SUB-0024] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Current subscription lookup' khi 'Subscription data shape × identity claim' bằng dữ liệu 'GET /api/subscriptions/me; actorResult=query subject 2002 only'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Billing; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Database fixture=EndDate exactly equals captured now; token actor=Member 2002 with spoofed query userId=2001 |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo subscription/payment/user/token fixtures đúng TestData; ghi snapshot SQL trước thao tác. 3) Thực hiện chính xác: GET /api/subscriptions/me; actor/service key/query/body from TestData; SQL and Payment fixtures from 02a. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Database fixture=EndDate exactly equals captured now · token actor=Member 2002 with spoofed query userId=2001 — GET /api/subscriptions/me; actorResult=query subject 2002 only]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: Database fixture=EndDate exactly equals captured now · token actor=Member 2002 with spoofed query userId=2001] Fixture: Database fixture=EndDate exactly equals captured now; token actor=Member 2002 with spoofed query userId=2001; case input: GET /api/subscriptions/me; actorResult=query subject 2002 only; request data/action: GET /api/subscriptions/me; actor/service key/query/body from TestData; SQL and Payment fixtures from 02a |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 200. Đối chiếu quyền/ownership và DTO allowlist; unauthorized không ghi dữ liệu; lịch sử chỉ thuộc user yêu cầu và không chứa PAN/CVV/service key. Xác nhận external service call count và payment/outbox effects đúng theo Expected; không để lộ service key/PAN/CVV. Expected theo source/acceptance: 200; select current caller latest EndDateUtc > now; DTO IsActive reflects end-date comparison; timestamps are UTC [Đối chiếu cho biến thể: Database fixture=EndDate exactly equals captured now · token actor=Member 2002 with spoofed query userId=2001 — GET /api/subscriptions/me; actorResult=query subject 2002 only] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: SubscriptionsController.GetCurrent/TryGetUserId; BillingApplicationService.GetCurrentSubscriptionAsync/ToDto. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 25. BILL-SUB-0025 — Tra cứu trạng thái gói hiện tại (`/api/subscriptions/me`) [Database fixture=only expired past subscription · token actor=anonymous] — GET /api/subscriptions/me; actorResult=401 [BILL-SUB-0025]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 25 |
| 2 | **ID/Mã kiểm thử** | BILL-SUB-0025 |
| 3 | **Tên kiểm thử** | Tra cứu trạng thái gói hiện tại (`/api/subscriptions/me`) [Database fixture=only expired past subscription · token actor=anonymous] — GET /api/subscriptions/me; actorResult=401 [BILL-SUB-0025] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Current subscription lookup' khi 'Subscription data shape × identity claim' bằng dữ liệu 'GET /api/subscriptions/me; actorResult=401'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Billing; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Database fixture=only expired past subscription; token actor=anonymous |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo subscription/payment/user/token fixtures đúng TestData; ghi snapshot SQL trước thao tác. 3) Thực hiện chính xác: GET /api/subscriptions/me; actor/service key/query/body from TestData; SQL and Payment fixtures from 02a. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Database fixture=only expired past subscription · token actor=anonymous — GET /api/subscriptions/me; actorResult=401]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: Database fixture=only expired past subscription · token actor=anonymous] Fixture: Database fixture=only expired past subscription; token actor=anonymous; case input: GET /api/subscriptions/me; actorResult=401; request data/action: GET /api/subscriptions/me; actor/service key/query/body from TestData; SQL and Payment fixtures from 02a |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 401. Đối chiếu quyền/ownership và DTO allowlist; unauthorized không ghi dữ liệu; lịch sử chỉ thuộc user yêu cầu và không chứa PAN/CVV/service key. Xác nhận external service call count và payment/outbox effects đúng theo Expected; không để lộ service key/PAN/CVV. Expected theo source/acceptance: 401; subscription data is not returned [Đối chiếu cho biến thể: Database fixture=only expired past subscription · token actor=anonymous — GET /api/subscriptions/me; actorResult=401] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: SubscriptionsController.GetCurrent/TryGetUserId; BillingApplicationService.GetCurrentSubscriptionAsync/ToDto. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 26. BILL-SUB-0026 — Tra cứu trạng thái gói hiện tại (`/api/subscriptions/me`) [Database fixture=only expired past subscription · token actor=Guest token] — GET /api/subscriptions/me; actorResult=403 [BILL-SUB-0026]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 26 |
| 2 | **ID/Mã kiểm thử** | BILL-SUB-0026 |
| 3 | **Tên kiểm thử** | Tra cứu trạng thái gói hiện tại (`/api/subscriptions/me`) [Database fixture=only expired past subscription · token actor=Guest token] — GET /api/subscriptions/me; actorResult=403 [BILL-SUB-0026] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Current subscription lookup' khi 'Subscription data shape × identity claim' bằng dữ liệu 'GET /api/subscriptions/me; actorResult=403'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Billing; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Database fixture=only expired past subscription; token actor=Guest token |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo subscription/payment/user/token fixtures đúng TestData; ghi snapshot SQL trước thao tác. 3) Thực hiện chính xác: GET /api/subscriptions/me; actor/service key/query/body from TestData; SQL and Payment fixtures from 02a. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Database fixture=only expired past subscription · token actor=Guest token — GET /api/subscriptions/me; actorResult=403]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: Database fixture=only expired past subscription · token actor=Guest token] Fixture: Database fixture=only expired past subscription; token actor=Guest token; case input: GET /api/subscriptions/me; actorResult=403; request data/action: GET /api/subscriptions/me; actor/service key/query/body from TestData; SQL and Payment fixtures from 02a |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 403. Đối chiếu quyền/ownership và DTO allowlist; unauthorized không ghi dữ liệu; lịch sử chỉ thuộc user yêu cầu và không chứa PAN/CVV/service key. Xác nhận external service call count và payment/outbox effects đúng theo Expected; không để lộ service key/PAN/CVV. Expected theo source/acceptance: 403; subscription data is not returned [Đối chiếu cho biến thể: Database fixture=only expired past subscription · token actor=Guest token — GET /api/subscriptions/me; actorResult=403] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: SubscriptionsController.GetCurrent/TryGetUserId; BillingApplicationService.GetCurrentSubscriptionAsync/ToDto. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 27. BILL-SUB-0027 — Tra cứu trạng thái gói hiện tại (`/api/subscriptions/me`) [Database fixture=only expired past subscription · token actor=authenticated token with missing NameIdentifier] — GET /api/subscriptions/me; actorResult=401 [BILL-SUB-0027]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 27 |
| 2 | **ID/Mã kiểm thử** | BILL-SUB-0027 |
| 3 | **Tên kiểm thử** | Tra cứu trạng thái gói hiện tại (`/api/subscriptions/me`) [Database fixture=only expired past subscription · token actor=authenticated token with missing NameIdentifier] — GET /api/subscriptions/me; actorResult=401 [BILL-SUB-0027] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Current subscription lookup' khi 'Subscription data shape × identity claim' bằng dữ liệu 'GET /api/subscriptions/me; actorResult=401'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Billing; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Database fixture=only expired past subscription; token actor=authenticated token with missing NameIdentifier |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo subscription/payment/user/token fixtures đúng TestData; ghi snapshot SQL trước thao tác. 3) Thực hiện chính xác: GET /api/subscriptions/me; actor/service key/query/body from TestData; SQL and Payment fixtures from 02a. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Database fixture=only expired past subscription · token actor=authenticated token with missing NameIdentifier — GET /api/subscriptions/me; actorResult=401]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: Database fixture=only expired past subscription · token actor=authenticated token with missing NameIdentifier] Fixture: Database fixture=only expired past subscription; token actor=authenticated token with missing NameIdentifier; case input: GET /api/subscriptions/me; actorResult=401; request data/action: GET /api/subscriptions/me; actor/service key/query/body from TestData; SQL and Payment fixtures from 02a |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 401. Đối chiếu quyền/ownership và DTO allowlist; unauthorized không ghi dữ liệu; lịch sử chỉ thuộc user yêu cầu và không chứa PAN/CVV/service key. Xác nhận external service call count và payment/outbox effects đúng theo Expected; không để lộ service key/PAN/CVV. Expected theo source/acceptance: 401; subscription data is not returned [Đối chiếu cho biến thể: Database fixture=only expired past subscription · token actor=authenticated token with missing NameIdentifier — GET /api/subscriptions/me; actorResult=401] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: SubscriptionsController.GetCurrent/TryGetUserId; BillingApplicationService.GetCurrentSubscriptionAsync/ToDto. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 28. BILL-SUB-0028 — Tra cứu trạng thái gói hiện tại (`/api/subscriptions/me`) [Database fixture=only expired past subscription · token actor=authenticated token with nonnumeric subject] — GET /api/subscriptions/me; actorResult=401 [BILL-SUB-0028]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 28 |
| 2 | **ID/Mã kiểm thử** | BILL-SUB-0028 |
| 3 | **Tên kiểm thử** | Tra cứu trạng thái gói hiện tại (`/api/subscriptions/me`) [Database fixture=only expired past subscription · token actor=authenticated token with nonnumeric subject] — GET /api/subscriptions/me; actorResult=401 [BILL-SUB-0028] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Current subscription lookup' khi 'Subscription data shape × identity claim' bằng dữ liệu 'GET /api/subscriptions/me; actorResult=401'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Billing; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Database fixture=only expired past subscription; token actor=authenticated token with nonnumeric subject |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo subscription/payment/user/token fixtures đúng TestData; ghi snapshot SQL trước thao tác. 3) Thực hiện chính xác: GET /api/subscriptions/me; actor/service key/query/body from TestData; SQL and Payment fixtures from 02a. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Database fixture=only expired past subscription · token actor=authenticated token with nonnumeric subject — GET /api/subscriptions/me; actorResult=401]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: Database fixture=only expired past subscription · token actor=authenticated token with nonnumeric subject] Fixture: Database fixture=only expired past subscription; token actor=authenticated token with nonnumeric subject; case input: GET /api/subscriptions/me; actorResult=401; request data/action: GET /api/subscriptions/me; actor/service key/query/body from TestData; SQL and Payment fixtures from 02a |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 401. Đối chiếu quyền/ownership và DTO allowlist; unauthorized không ghi dữ liệu; lịch sử chỉ thuộc user yêu cầu và không chứa PAN/CVV/service key. Xác nhận external service call count và payment/outbox effects đúng theo Expected; không để lộ service key/PAN/CVV. Expected theo source/acceptance: 401; subscription data is not returned [Đối chiếu cho biến thể: Database fixture=only expired past subscription · token actor=authenticated token with nonnumeric subject — GET /api/subscriptions/me; actorResult=401] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: SubscriptionsController.GetCurrent/TryGetUserId; BillingApplicationService.GetCurrentSubscriptionAsync/ToDto. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 29. BILL-SUB-0029 — Tra cứu trạng thái gói hiện tại (`/api/subscriptions/me`) [Database fixture=only expired past subscription · token actor=Member 2001] — GET /api/subscriptions/me; actorResult=query subject 2001 only [BILL-SUB-0029]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 29 |
| 2 | **ID/Mã kiểm thử** | BILL-SUB-0029 |
| 3 | **Tên kiểm thử** | Tra cứu trạng thái gói hiện tại (`/api/subscriptions/me`) [Database fixture=only expired past subscription · token actor=Member 2001] — GET /api/subscriptions/me; actorResult=query subject 2001 only [BILL-SUB-0029] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Current subscription lookup' khi 'Subscription data shape × identity claim' bằng dữ liệu 'GET /api/subscriptions/me; actorResult=query subject 2001 only'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Billing; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Database fixture=only expired past subscription; token actor=Member 2001 |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo subscription/payment/user/token fixtures đúng TestData; ghi snapshot SQL trước thao tác. 3) Thực hiện chính xác: GET /api/subscriptions/me; actor/service key/query/body from TestData; SQL and Payment fixtures from 02a. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Database fixture=only expired past subscription · token actor=Member 2001 — GET /api/subscriptions/me; actorResult=query subject 2001 only]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: Database fixture=only expired past subscription · token actor=Member 2001] Fixture: Database fixture=only expired past subscription; token actor=Member 2001; case input: GET /api/subscriptions/me; actorResult=query subject 2001 only; request data/action: GET /api/subscriptions/me; actor/service key/query/body from TestData; SQL and Payment fixtures from 02a |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 404. Đối chiếu quyền/ownership và DTO allowlist; unauthorized không ghi dữ liệu; lịch sử chỉ thuộc user yêu cầu và không chứa PAN/CVV/service key. Xác nhận external service call count và payment/outbox effects đúng theo Expected; không để lộ service key/PAN/CVV. Expected theo source/acceptance: 404; no active record for caller; data for another user is not disclosed [Đối chiếu cho biến thể: Database fixture=only expired past subscription · token actor=Member 2001 — GET /api/subscriptions/me; actorResult=query subject 2001 only] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: SubscriptionsController.GetCurrent/TryGetUserId; BillingApplicationService.GetCurrentSubscriptionAsync/ToDto. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 30. BILL-SUB-0030 — Tra cứu trạng thái gói hiện tại (`/api/subscriptions/me`) [Database fixture=only expired past subscription · token actor=Chef 3001] — GET /api/subscriptions/me; actorResult=query subject 3001 only [BILL-SUB-0030]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 30 |
| 2 | **ID/Mã kiểm thử** | BILL-SUB-0030 |
| 3 | **Tên kiểm thử** | Tra cứu trạng thái gói hiện tại (`/api/subscriptions/me`) [Database fixture=only expired past subscription · token actor=Chef 3001] — GET /api/subscriptions/me; actorResult=query subject 3001 only [BILL-SUB-0030] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Current subscription lookup' khi 'Subscription data shape × identity claim' bằng dữ liệu 'GET /api/subscriptions/me; actorResult=query subject 3001 only'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Billing; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Database fixture=only expired past subscription; token actor=Chef 3001 |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo subscription/payment/user/token fixtures đúng TestData; ghi snapshot SQL trước thao tác. 3) Thực hiện chính xác: GET /api/subscriptions/me; actor/service key/query/body from TestData; SQL and Payment fixtures from 02a. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Database fixture=only expired past subscription · token actor=Chef 3001 — GET /api/subscriptions/me; actorResult=query subject 3001 only]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: Database fixture=only expired past subscription · token actor=Chef 3001] Fixture: Database fixture=only expired past subscription; token actor=Chef 3001; case input: GET /api/subscriptions/me; actorResult=query subject 3001 only; request data/action: GET /api/subscriptions/me; actor/service key/query/body from TestData; SQL and Payment fixtures from 02a |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 404. Đối chiếu quyền/ownership và DTO allowlist; unauthorized không ghi dữ liệu; lịch sử chỉ thuộc user yêu cầu và không chứa PAN/CVV/service key. Xác nhận external service call count và payment/outbox effects đúng theo Expected; không để lộ service key/PAN/CVV. Expected theo source/acceptance: 404; no active record for caller; data for another user is not disclosed [Đối chiếu cho biến thể: Database fixture=only expired past subscription · token actor=Chef 3001 — GET /api/subscriptions/me; actorResult=query subject 3001 only] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: SubscriptionsController.GetCurrent/TryGetUserId; BillingApplicationService.GetCurrentSubscriptionAsync/ToDto. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 31. BILL-SUB-0031 — Tra cứu trạng thái gói hiện tại (`/api/subscriptions/me`) [Database fixture=only expired past subscription · token actor=Admin 9001] — GET /api/subscriptions/me; actorResult=query subject 9001 only [BILL-SUB-0031]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 31 |
| 2 | **ID/Mã kiểm thử** | BILL-SUB-0031 |
| 3 | **Tên kiểm thử** | Tra cứu trạng thái gói hiện tại (`/api/subscriptions/me`) [Database fixture=only expired past subscription · token actor=Admin 9001] — GET /api/subscriptions/me; actorResult=query subject 9001 only [BILL-SUB-0031] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Current subscription lookup' khi 'Subscription data shape × identity claim' bằng dữ liệu 'GET /api/subscriptions/me; actorResult=query subject 9001 only'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Billing; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Database fixture=only expired past subscription; token actor=Admin 9001 |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo subscription/payment/user/token fixtures đúng TestData; ghi snapshot SQL trước thao tác. 3) Thực hiện chính xác: GET /api/subscriptions/me; actor/service key/query/body from TestData; SQL and Payment fixtures from 02a. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Database fixture=only expired past subscription · token actor=Admin 9001 — GET /api/subscriptions/me; actorResult=query subject 9001 only]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: Database fixture=only expired past subscription · token actor=Admin 9001] Fixture: Database fixture=only expired past subscription; token actor=Admin 9001; case input: GET /api/subscriptions/me; actorResult=query subject 9001 only; request data/action: GET /api/subscriptions/me; actor/service key/query/body from TestData; SQL and Payment fixtures from 02a |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 404. Đối chiếu quyền/ownership và DTO allowlist; unauthorized không ghi dữ liệu; lịch sử chỉ thuộc user yêu cầu và không chứa PAN/CVV/service key. Xác nhận external service call count và payment/outbox effects đúng theo Expected; không để lộ service key/PAN/CVV. Expected theo source/acceptance: 404; no active record for caller; data for another user is not disclosed [Đối chiếu cho biến thể: Database fixture=only expired past subscription · token actor=Admin 9001 — GET /api/subscriptions/me; actorResult=query subject 9001 only] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: SubscriptionsController.GetCurrent/TryGetUserId; BillingApplicationService.GetCurrentSubscriptionAsync/ToDto. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 32. BILL-SUB-0032 — Tra cứu trạng thái gói hiện tại (`/api/subscriptions/me`) [Database fixture=only expired past subscription · token actor=Member 2002 with spoofed query userId=2001] — GET /api/subscriptions/me; actorResult=query subject 2002 only [BILL-SUB-0032]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 32 |
| 2 | **ID/Mã kiểm thử** | BILL-SUB-0032 |
| 3 | **Tên kiểm thử** | Tra cứu trạng thái gói hiện tại (`/api/subscriptions/me`) [Database fixture=only expired past subscription · token actor=Member 2002 with spoofed query userId=2001] — GET /api/subscriptions/me; actorResult=query subject 2002 only [BILL-SUB-0032] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Current subscription lookup' khi 'Subscription data shape × identity claim' bằng dữ liệu 'GET /api/subscriptions/me; actorResult=query subject 2002 only'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Billing; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Database fixture=only expired past subscription; token actor=Member 2002 with spoofed query userId=2001 |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo subscription/payment/user/token fixtures đúng TestData; ghi snapshot SQL trước thao tác. 3) Thực hiện chính xác: GET /api/subscriptions/me; actor/service key/query/body from TestData; SQL and Payment fixtures from 02a. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Database fixture=only expired past subscription · token actor=Member 2002 with spoofed query userId=2001 — GET /api/subscriptions/me; actorResult=query subject 2002 only]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: Database fixture=only expired past subscription · token actor=Member 2002 with spoofed query userId=2001] Fixture: Database fixture=only expired past subscription; token actor=Member 2002 with spoofed query userId=2001; case input: GET /api/subscriptions/me; actorResult=query subject 2002 only; request data/action: GET /api/subscriptions/me; actor/service key/query/body from TestData; SQL and Payment fixtures from 02a |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 404. Đối chiếu quyền/ownership và DTO allowlist; unauthorized không ghi dữ liệu; lịch sử chỉ thuộc user yêu cầu và không chứa PAN/CVV/service key. Xác nhận external service call count và payment/outbox effects đúng theo Expected; không để lộ service key/PAN/CVV. Expected theo source/acceptance: 404; no active record for caller; data for another user is not disclosed [Đối chiếu cho biến thể: Database fixture=only expired past subscription · token actor=Member 2002 with spoofed query userId=2001 — GET /api/subscriptions/me; actorResult=query subject 2002 only] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: SubscriptionsController.GetCurrent/TryGetUserId; BillingApplicationService.GetCurrentSubscriptionAsync/ToDto. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 33. BILL-SUB-0033 — Tra cứu trạng thái gói hiện tại (`/api/subscriptions/me`) [Database fixture=Status=EXPIRED but EndDate is future · token actor=anonymous] — GET /api/subscriptions/me; actorResult=401 [BILL-SUB-0033]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 33 |
| 2 | **ID/Mã kiểm thử** | BILL-SUB-0033 |
| 3 | **Tên kiểm thử** | Tra cứu trạng thái gói hiện tại (`/api/subscriptions/me`) [Database fixture=Status=EXPIRED but EndDate is future · token actor=anonymous] — GET /api/subscriptions/me; actorResult=401 [BILL-SUB-0033] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Current subscription lookup' khi 'Subscription data shape × identity claim' bằng dữ liệu 'GET /api/subscriptions/me; actorResult=401'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Billing; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Database fixture=Status=EXPIRED but EndDate is future; token actor=anonymous |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo subscription/payment/user/token fixtures đúng TestData; ghi snapshot SQL trước thao tác. 3) Thực hiện chính xác: GET /api/subscriptions/me; actor/service key/query/body from TestData; SQL and Payment fixtures from 02a. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Database fixture=Status=EXPIRED but EndDate is future · token actor=anonymous — GET /api/subscriptions/me; actorResult=401]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: Database fixture=Status=EXPIRED but EndDate is future · token actor=anonymous] Fixture: Database fixture=Status=EXPIRED but EndDate is future; token actor=anonymous; case input: GET /api/subscriptions/me; actorResult=401; request data/action: GET /api/subscriptions/me; actor/service key/query/body from TestData; SQL and Payment fixtures from 02a |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 401. Đối chiếu quyền/ownership và DTO allowlist; unauthorized không ghi dữ liệu; lịch sử chỉ thuộc user yêu cầu và không chứa PAN/CVV/service key. Xác nhận external service call count và payment/outbox effects đúng theo Expected; không để lộ service key/PAN/CVV. Expected theo source/acceptance: 401; subscription data is not returned [Đối chiếu cho biến thể: Database fixture=Status=EXPIRED but EndDate is future · token actor=anonymous — GET /api/subscriptions/me; actorResult=401] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: SubscriptionsController.GetCurrent/TryGetUserId; BillingApplicationService.GetCurrentSubscriptionAsync/ToDto. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 34. BILL-SUB-0034 — Tra cứu trạng thái gói hiện tại (`/api/subscriptions/me`) [Database fixture=Status=EXPIRED but EndDate is future · token actor=Guest token] — GET /api/subscriptions/me; actorResult=403 [BILL-SUB-0034]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 34 |
| 2 | **ID/Mã kiểm thử** | BILL-SUB-0034 |
| 3 | **Tên kiểm thử** | Tra cứu trạng thái gói hiện tại (`/api/subscriptions/me`) [Database fixture=Status=EXPIRED but EndDate is future · token actor=Guest token] — GET /api/subscriptions/me; actorResult=403 [BILL-SUB-0034] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Current subscription lookup' khi 'Subscription data shape × identity claim' bằng dữ liệu 'GET /api/subscriptions/me; actorResult=403'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Billing; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Database fixture=Status=EXPIRED but EndDate is future; token actor=Guest token |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo subscription/payment/user/token fixtures đúng TestData; ghi snapshot SQL trước thao tác. 3) Thực hiện chính xác: GET /api/subscriptions/me; actor/service key/query/body from TestData; SQL and Payment fixtures from 02a. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Database fixture=Status=EXPIRED but EndDate is future · token actor=Guest token — GET /api/subscriptions/me; actorResult=403]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: Database fixture=Status=EXPIRED but EndDate is future · token actor=Guest token] Fixture: Database fixture=Status=EXPIRED but EndDate is future; token actor=Guest token; case input: GET /api/subscriptions/me; actorResult=403; request data/action: GET /api/subscriptions/me; actor/service key/query/body from TestData; SQL and Payment fixtures from 02a |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 403. Đối chiếu quyền/ownership và DTO allowlist; unauthorized không ghi dữ liệu; lịch sử chỉ thuộc user yêu cầu và không chứa PAN/CVV/service key. Xác nhận external service call count và payment/outbox effects đúng theo Expected; không để lộ service key/PAN/CVV. Expected theo source/acceptance: 403; subscription data is not returned [Đối chiếu cho biến thể: Database fixture=Status=EXPIRED but EndDate is future · token actor=Guest token — GET /api/subscriptions/me; actorResult=403] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: SubscriptionsController.GetCurrent/TryGetUserId; BillingApplicationService.GetCurrentSubscriptionAsync/ToDto. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 35. BILL-SUB-0035 — Tra cứu trạng thái gói hiện tại (`/api/subscriptions/me`) [Database fixture=Status=EXPIRED but EndDate is future · token actor=authenticated token with missing NameIdentifier] — GET /api/subscriptions/me; actorResult=401 [BILL-SUB-0035]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 35 |
| 2 | **ID/Mã kiểm thử** | BILL-SUB-0035 |
| 3 | **Tên kiểm thử** | Tra cứu trạng thái gói hiện tại (`/api/subscriptions/me`) [Database fixture=Status=EXPIRED but EndDate is future · token actor=authenticated token with missing NameIdentifier] — GET /api/subscriptions/me; actorResult=401 [BILL-SUB-0035] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Current subscription lookup' khi 'Subscription data shape × identity claim' bằng dữ liệu 'GET /api/subscriptions/me; actorResult=401'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Billing; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Database fixture=Status=EXPIRED but EndDate is future; token actor=authenticated token with missing NameIdentifier |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo subscription/payment/user/token fixtures đúng TestData; ghi snapshot SQL trước thao tác. 3) Thực hiện chính xác: GET /api/subscriptions/me; actor/service key/query/body from TestData; SQL and Payment fixtures from 02a. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Database fixture=Status=EXPIRED but EndDate is future · token actor=authenticated token with missing NameIdentifier — GET /api/subscriptions/me; actorResult=401]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: Database fixture=Status=EXPIRED but EndDate is future · token actor=authenticated token with missing NameIdentifier] Fixture: Database fixture=Status=EXPIRED but EndDate is future; token actor=authenticated token with missing NameIdentifier; case input: GET /api/subscriptions/me; actorResult=401; request data/action: GET /api/subscriptions/me; actor/service key/query/body from TestData; SQL and Payment fixtures from 02a |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 401. Đối chiếu quyền/ownership và DTO allowlist; unauthorized không ghi dữ liệu; lịch sử chỉ thuộc user yêu cầu và không chứa PAN/CVV/service key. Xác nhận external service call count và payment/outbox effects đúng theo Expected; không để lộ service key/PAN/CVV. Expected theo source/acceptance: 401; subscription data is not returned [Đối chiếu cho biến thể: Database fixture=Status=EXPIRED but EndDate is future · token actor=authenticated token with missing NameIdentifier — GET /api/subscriptions/me; actorResult=401] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: SubscriptionsController.GetCurrent/TryGetUserId; BillingApplicationService.GetCurrentSubscriptionAsync/ToDto. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 36. BILL-SUB-0036 — Tra cứu trạng thái gói hiện tại (`/api/subscriptions/me`) [Database fixture=Status=EXPIRED but EndDate is future · token actor=authenticated token with nonnumeric subject] — GET /api/subscriptions/me; actorResult=401 [BILL-SUB-0036]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 36 |
| 2 | **ID/Mã kiểm thử** | BILL-SUB-0036 |
| 3 | **Tên kiểm thử** | Tra cứu trạng thái gói hiện tại (`/api/subscriptions/me`) [Database fixture=Status=EXPIRED but EndDate is future · token actor=authenticated token with nonnumeric subject] — GET /api/subscriptions/me; actorResult=401 [BILL-SUB-0036] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Current subscription lookup' khi 'Subscription data shape × identity claim' bằng dữ liệu 'GET /api/subscriptions/me; actorResult=401'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Billing; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Database fixture=Status=EXPIRED but EndDate is future; token actor=authenticated token with nonnumeric subject |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo subscription/payment/user/token fixtures đúng TestData; ghi snapshot SQL trước thao tác. 3) Thực hiện chính xác: GET /api/subscriptions/me; actor/service key/query/body from TestData; SQL and Payment fixtures from 02a. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Database fixture=Status=EXPIRED but EndDate is future · token actor=authenticated token with nonnumeric subject — GET /api/subscriptions/me; actorResult=401]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: Database fixture=Status=EXPIRED but EndDate is future · token actor=authenticated token with nonnumeric subject] Fixture: Database fixture=Status=EXPIRED but EndDate is future; token actor=authenticated token with nonnumeric subject; case input: GET /api/subscriptions/me; actorResult=401; request data/action: GET /api/subscriptions/me; actor/service key/query/body from TestData; SQL and Payment fixtures from 02a |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 401. Đối chiếu quyền/ownership và DTO allowlist; unauthorized không ghi dữ liệu; lịch sử chỉ thuộc user yêu cầu và không chứa PAN/CVV/service key. Xác nhận external service call count và payment/outbox effects đúng theo Expected; không để lộ service key/PAN/CVV. Expected theo source/acceptance: 401; subscription data is not returned [Đối chiếu cho biến thể: Database fixture=Status=EXPIRED but EndDate is future · token actor=authenticated token with nonnumeric subject — GET /api/subscriptions/me; actorResult=401] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: SubscriptionsController.GetCurrent/TryGetUserId; BillingApplicationService.GetCurrentSubscriptionAsync/ToDto. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 37. BILL-SUB-0037 — Tra cứu trạng thái gói hiện tại (`/api/subscriptions/me`) [Database fixture=Status=EXPIRED but EndDate is future · token actor=Member 2001] — GET /api/subscriptions/me; actorResult=query subject 2001 only [BILL-SUB-0037]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 37 |
| 2 | **ID/Mã kiểm thử** | BILL-SUB-0037 |
| 3 | **Tên kiểm thử** | Tra cứu trạng thái gói hiện tại (`/api/subscriptions/me`) [Database fixture=Status=EXPIRED but EndDate is future · token actor=Member 2001] — GET /api/subscriptions/me; actorResult=query subject 2001 only [BILL-SUB-0037] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Current subscription lookup' khi 'Subscription data shape × identity claim' bằng dữ liệu 'GET /api/subscriptions/me; actorResult=query subject 2001 only'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Billing; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Database fixture=Status=EXPIRED but EndDate is future; token actor=Member 2001 |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo subscription/payment/user/token fixtures đúng TestData; ghi snapshot SQL trước thao tác. 3) Thực hiện chính xác: GET /api/subscriptions/me; actor/service key/query/body from TestData; SQL and Payment fixtures from 02a. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Database fixture=Status=EXPIRED but EndDate is future · token actor=Member 2001 — GET /api/subscriptions/me; actorResult=query subject 2001 only]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: Database fixture=Status=EXPIRED but EndDate is future · token actor=Member 2001] Fixture: Database fixture=Status=EXPIRED but EndDate is future; token actor=Member 2001; case input: GET /api/subscriptions/me; actorResult=query subject 2001 only; request data/action: GET /api/subscriptions/me; actor/service key/query/body from TestData; SQL and Payment fixtures from 02a |
| 8 | **Kết quả mong đợi** | Xác nhận phản hồi HTTP và trạng thái giao dịch khớp chính xác hợp đồng nguồn. Đối chiếu quyền/ownership và DTO allowlist; unauthorized không ghi dữ liệu; lịch sử chỉ thuộc user yêu cầu và không chứa PAN/CVV/service key. Xác nhận external service call count và payment/outbox effects đúng theo Expected; không để lộ service key/PAN/CVV. Expected theo source/acceptance: Source query filters EndDateUtc only and may return IsActive=true despite EXPIRED status; flag status authority contract gap [Đối chiếu cho biến thể: Database fixture=Status=EXPIRED but EndDate is future · token actor=Member 2001 — GET /api/subscriptions/me; actorResult=query subject 2001 only] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: SubscriptionsController.GetCurrent/TryGetUserId; BillingApplicationService.GetCurrentSubscriptionAsync/ToDto. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 38. BILL-SUB-0038 — Tra cứu trạng thái gói hiện tại (`/api/subscriptions/me`) [Database fixture=Status=EXPIRED but EndDate is future · token actor=Chef 3001] — GET /api/subscriptions/me; actorResult=query subject 3001 only [BILL-SUB-0038]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 38 |
| 2 | **ID/Mã kiểm thử** | BILL-SUB-0038 |
| 3 | **Tên kiểm thử** | Tra cứu trạng thái gói hiện tại (`/api/subscriptions/me`) [Database fixture=Status=EXPIRED but EndDate is future · token actor=Chef 3001] — GET /api/subscriptions/me; actorResult=query subject 3001 only [BILL-SUB-0038] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Current subscription lookup' khi 'Subscription data shape × identity claim' bằng dữ liệu 'GET /api/subscriptions/me; actorResult=query subject 3001 only'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Billing; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Database fixture=Status=EXPIRED but EndDate is future; token actor=Chef 3001 |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo subscription/payment/user/token fixtures đúng TestData; ghi snapshot SQL trước thao tác. 3) Thực hiện chính xác: GET /api/subscriptions/me; actor/service key/query/body from TestData; SQL and Payment fixtures from 02a. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Database fixture=Status=EXPIRED but EndDate is future · token actor=Chef 3001 — GET /api/subscriptions/me; actorResult=query subject 3001 only]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: Database fixture=Status=EXPIRED but EndDate is future · token actor=Chef 3001] Fixture: Database fixture=Status=EXPIRED but EndDate is future; token actor=Chef 3001; case input: GET /api/subscriptions/me; actorResult=query subject 3001 only; request data/action: GET /api/subscriptions/me; actor/service key/query/body from TestData; SQL and Payment fixtures from 02a |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 200. Đối chiếu quyền/ownership và DTO allowlist; unauthorized không ghi dữ liệu; lịch sử chỉ thuộc user yêu cầu và không chứa PAN/CVV/service key. Xác nhận external service call count và payment/outbox effects đúng theo Expected; không để lộ service key/PAN/CVV. Expected theo source/acceptance: 200; select current caller latest EndDateUtc > now; DTO IsActive reflects end-date comparison; timestamps are UTC [Đối chiếu cho biến thể: Database fixture=Status=EXPIRED but EndDate is future · token actor=Chef 3001 — GET /api/subscriptions/me; actorResult=query subject 3001 only] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: SubscriptionsController.GetCurrent/TryGetUserId; BillingApplicationService.GetCurrentSubscriptionAsync/ToDto. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 39. BILL-SUB-0039 — Tra cứu trạng thái gói hiện tại (`/api/subscriptions/me`) [Database fixture=Status=EXPIRED but EndDate is future · token actor=Admin 9001] — GET /api/subscriptions/me; actorResult=query subject 9001 only [BILL-SUB-0039]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 39 |
| 2 | **ID/Mã kiểm thử** | BILL-SUB-0039 |
| 3 | **Tên kiểm thử** | Tra cứu trạng thái gói hiện tại (`/api/subscriptions/me`) [Database fixture=Status=EXPIRED but EndDate is future · token actor=Admin 9001] — GET /api/subscriptions/me; actorResult=query subject 9001 only [BILL-SUB-0039] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Current subscription lookup' khi 'Subscription data shape × identity claim' bằng dữ liệu 'GET /api/subscriptions/me; actorResult=query subject 9001 only'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Billing; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Database fixture=Status=EXPIRED but EndDate is future; token actor=Admin 9001 |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo subscription/payment/user/token fixtures đúng TestData; ghi snapshot SQL trước thao tác. 3) Thực hiện chính xác: GET /api/subscriptions/me; actor/service key/query/body from TestData; SQL and Payment fixtures from 02a. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Database fixture=Status=EXPIRED but EndDate is future · token actor=Admin 9001 — GET /api/subscriptions/me; actorResult=query subject 9001 only]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: Database fixture=Status=EXPIRED but EndDate is future · token actor=Admin 9001] Fixture: Database fixture=Status=EXPIRED but EndDate is future; token actor=Admin 9001; case input: GET /api/subscriptions/me; actorResult=query subject 9001 only; request data/action: GET /api/subscriptions/me; actor/service key/query/body from TestData; SQL and Payment fixtures from 02a |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 200. Đối chiếu quyền/ownership và DTO allowlist; unauthorized không ghi dữ liệu; lịch sử chỉ thuộc user yêu cầu và không chứa PAN/CVV/service key. Xác nhận external service call count và payment/outbox effects đúng theo Expected; không để lộ service key/PAN/CVV. Expected theo source/acceptance: 200; select current caller latest EndDateUtc > now; DTO IsActive reflects end-date comparison; timestamps are UTC [Đối chiếu cho biến thể: Database fixture=Status=EXPIRED but EndDate is future · token actor=Admin 9001 — GET /api/subscriptions/me; actorResult=query subject 9001 only] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: SubscriptionsController.GetCurrent/TryGetUserId; BillingApplicationService.GetCurrentSubscriptionAsync/ToDto. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 40. BILL-SUB-0040 — Tra cứu trạng thái gói hiện tại (`/api/subscriptions/me`) [Database fixture=Status=EXPIRED but EndDate is future · token actor=Member 2002 with spoofed query userId=2001] — GET /api/subscriptions/me; actorResult=query subject 2002 only [BILL-SUB-0040]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 40 |
| 2 | **ID/Mã kiểm thử** | BILL-SUB-0040 |
| 3 | **Tên kiểm thử** | Tra cứu trạng thái gói hiện tại (`/api/subscriptions/me`) [Database fixture=Status=EXPIRED but EndDate is future · token actor=Member 2002 with spoofed query userId=2001] — GET /api/subscriptions/me; actorResult=query subject 2002 only [BILL-SUB-0040] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Current subscription lookup' khi 'Subscription data shape × identity claim' bằng dữ liệu 'GET /api/subscriptions/me; actorResult=query subject 2002 only'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Billing; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Database fixture=Status=EXPIRED but EndDate is future; token actor=Member 2002 with spoofed query userId=2001 |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo subscription/payment/user/token fixtures đúng TestData; ghi snapshot SQL trước thao tác. 3) Thực hiện chính xác: GET /api/subscriptions/me; actor/service key/query/body from TestData; SQL and Payment fixtures from 02a. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Database fixture=Status=EXPIRED but EndDate is future · token actor=Member 2002 with spoofed query userId=2001 — GET /api/subscriptions/me; actorResult=query subject 2002 only]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: Database fixture=Status=EXPIRED but EndDate is future · token actor=Member 2002 with spoofed query userId=2001] Fixture: Database fixture=Status=EXPIRED but EndDate is future; token actor=Member 2002 with spoofed query userId=2001; case input: GET /api/subscriptions/me; actorResult=query subject 2002 only; request data/action: GET /api/subscriptions/me; actor/service key/query/body from TestData; SQL and Payment fixtures from 02a |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 200. Đối chiếu quyền/ownership và DTO allowlist; unauthorized không ghi dữ liệu; lịch sử chỉ thuộc user yêu cầu và không chứa PAN/CVV/service key. Xác nhận external service call count và payment/outbox effects đúng theo Expected; không để lộ service key/PAN/CVV. Expected theo source/acceptance: 200; select current caller latest EndDateUtc > now; DTO IsActive reflects end-date comparison; timestamps are UTC [Đối chiếu cho biến thể: Database fixture=Status=EXPIRED but EndDate is future · token actor=Member 2002 with spoofed query userId=2001 — GET /api/subscriptions/me; actorResult=query subject 2002 only] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: SubscriptionsController.GetCurrent/TryGetUserId; BillingApplicationService.GetCurrentSubscriptionAsync/ToDto. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 41. BILL-SUB-0041 — Tra cứu trạng thái gói hiện tại (`/api/subscriptions/me`) [Database fixture=multiple subscriptions, latest end is future · token actor=anonymous] — GET /api/subscriptions/me; actorResult=401 [BILL-SUB-0041]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 41 |
| 2 | **ID/Mã kiểm thử** | BILL-SUB-0041 |
| 3 | **Tên kiểm thử** | Tra cứu trạng thái gói hiện tại (`/api/subscriptions/me`) [Database fixture=multiple subscriptions, latest end is future · token actor=anonymous] — GET /api/subscriptions/me; actorResult=401 [BILL-SUB-0041] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Current subscription lookup' khi 'Subscription data shape × identity claim' bằng dữ liệu 'GET /api/subscriptions/me; actorResult=401'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Billing; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Database fixture=multiple subscriptions, latest end is future; token actor=anonymous |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo subscription/payment/user/token fixtures đúng TestData; ghi snapshot SQL trước thao tác. 3) Thực hiện chính xác: GET /api/subscriptions/me; actor/service key/query/body from TestData; SQL and Payment fixtures from 02a. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Database fixture=multiple subscriptions, latest end is future · token actor=anonymous — GET /api/subscriptions/me; actorResult=401]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: Database fixture=multiple subscriptions, latest end is future · token actor=anonymous] Fixture: Database fixture=multiple subscriptions, latest end is future; token actor=anonymous; case input: GET /api/subscriptions/me; actorResult=401; request data/action: GET /api/subscriptions/me; actor/service key/query/body from TestData; SQL and Payment fixtures from 02a |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 401. Đối chiếu quyền/ownership và DTO allowlist; unauthorized không ghi dữ liệu; lịch sử chỉ thuộc user yêu cầu và không chứa PAN/CVV/service key. Xác nhận external service call count và payment/outbox effects đúng theo Expected; không để lộ service key/PAN/CVV. Expected theo source/acceptance: 401; subscription data is not returned [Đối chiếu cho biến thể: Database fixture=multiple subscriptions, latest end is future · token actor=anonymous — GET /api/subscriptions/me; actorResult=401] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: SubscriptionsController.GetCurrent/TryGetUserId; BillingApplicationService.GetCurrentSubscriptionAsync/ToDto. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 42. BILL-SUB-0042 — Tra cứu trạng thái gói hiện tại (`/api/subscriptions/me`) [Database fixture=multiple subscriptions, latest end is future · token actor=Guest token] — GET /api/subscriptions/me; actorResult=403 [BILL-SUB-0042]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 42 |
| 2 | **ID/Mã kiểm thử** | BILL-SUB-0042 |
| 3 | **Tên kiểm thử** | Tra cứu trạng thái gói hiện tại (`/api/subscriptions/me`) [Database fixture=multiple subscriptions, latest end is future · token actor=Guest token] — GET /api/subscriptions/me; actorResult=403 [BILL-SUB-0042] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Current subscription lookup' khi 'Subscription data shape × identity claim' bằng dữ liệu 'GET /api/subscriptions/me; actorResult=403'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Billing; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Database fixture=multiple subscriptions, latest end is future; token actor=Guest token |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo subscription/payment/user/token fixtures đúng TestData; ghi snapshot SQL trước thao tác. 3) Thực hiện chính xác: GET /api/subscriptions/me; actor/service key/query/body from TestData; SQL and Payment fixtures from 02a. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Database fixture=multiple subscriptions, latest end is future · token actor=Guest token — GET /api/subscriptions/me; actorResult=403]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: Database fixture=multiple subscriptions, latest end is future · token actor=Guest token] Fixture: Database fixture=multiple subscriptions, latest end is future; token actor=Guest token; case input: GET /api/subscriptions/me; actorResult=403; request data/action: GET /api/subscriptions/me; actor/service key/query/body from TestData; SQL and Payment fixtures from 02a |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 403. Đối chiếu quyền/ownership và DTO allowlist; unauthorized không ghi dữ liệu; lịch sử chỉ thuộc user yêu cầu và không chứa PAN/CVV/service key. Xác nhận external service call count và payment/outbox effects đúng theo Expected; không để lộ service key/PAN/CVV. Expected theo source/acceptance: 403; subscription data is not returned [Đối chiếu cho biến thể: Database fixture=multiple subscriptions, latest end is future · token actor=Guest token — GET /api/subscriptions/me; actorResult=403] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: SubscriptionsController.GetCurrent/TryGetUserId; BillingApplicationService.GetCurrentSubscriptionAsync/ToDto. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 43. BILL-SUB-0043 — Tra cứu trạng thái gói hiện tại (`/api/subscriptions/me`) [Database fixture=multiple subscriptions, latest end is future · token actor=authenticated token with missing NameIdentifier] — GET /api/subscriptions/me; actorResult=401 [BILL-SUB-0043]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 43 |
| 2 | **ID/Mã kiểm thử** | BILL-SUB-0043 |
| 3 | **Tên kiểm thử** | Tra cứu trạng thái gói hiện tại (`/api/subscriptions/me`) [Database fixture=multiple subscriptions, latest end is future · token actor=authenticated token with missing NameIdentifier] — GET /api/subscriptions/me; actorResult=401 [BILL-SUB-0043] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Current subscription lookup' khi 'Subscription data shape × identity claim' bằng dữ liệu 'GET /api/subscriptions/me; actorResult=401'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Billing; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Database fixture=multiple subscriptions, latest end is future; token actor=authenticated token with missing NameIdentifier |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo subscription/payment/user/token fixtures đúng TestData; ghi snapshot SQL trước thao tác. 3) Thực hiện chính xác: GET /api/subscriptions/me; actor/service key/query/body from TestData; SQL and Payment fixtures from 02a. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Database fixture=multiple subscriptions, latest end is future · token actor=authenticated token with missing NameIdentifier — GET /api/subscriptions/me; actorResult=401]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: Database fixture=multiple subscriptions, latest end is future · token actor=authenticated token with missing NameIdentifier] Fixture: Database fixture=multiple subscriptions, latest end is future; token actor=authenticated token with missing NameIdentifier; case input: GET /api/subscriptions/me; actorResult=401; request data/action: GET /api/subscriptions/me; actor/service key/query/body from TestData; SQL and Payment fixtures from 02a |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 401. Đối chiếu quyền/ownership và DTO allowlist; unauthorized không ghi dữ liệu; lịch sử chỉ thuộc user yêu cầu và không chứa PAN/CVV/service key. Xác nhận external service call count và payment/outbox effects đúng theo Expected; không để lộ service key/PAN/CVV. Expected theo source/acceptance: 401; subscription data is not returned [Đối chiếu cho biến thể: Database fixture=multiple subscriptions, latest end is future · token actor=authenticated token with missing NameIdentifier — GET /api/subscriptions/me; actorResult=401] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: SubscriptionsController.GetCurrent/TryGetUserId; BillingApplicationService.GetCurrentSubscriptionAsync/ToDto. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 44. BILL-SUB-0044 — Tra cứu trạng thái gói hiện tại (`/api/subscriptions/me`) [Database fixture=multiple subscriptions, latest end is future · token actor=authenticated token with nonnumeric subject] — GET /api/subscriptions/me; actorResult=401 [BILL-SUB-0044]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 44 |
| 2 | **ID/Mã kiểm thử** | BILL-SUB-0044 |
| 3 | **Tên kiểm thử** | Tra cứu trạng thái gói hiện tại (`/api/subscriptions/me`) [Database fixture=multiple subscriptions, latest end is future · token actor=authenticated token with nonnumeric subject] — GET /api/subscriptions/me; actorResult=401 [BILL-SUB-0044] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Current subscription lookup' khi 'Subscription data shape × identity claim' bằng dữ liệu 'GET /api/subscriptions/me; actorResult=401'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Billing; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Database fixture=multiple subscriptions, latest end is future; token actor=authenticated token with nonnumeric subject |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo subscription/payment/user/token fixtures đúng TestData; ghi snapshot SQL trước thao tác. 3) Thực hiện chính xác: GET /api/subscriptions/me; actor/service key/query/body from TestData; SQL and Payment fixtures from 02a. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Database fixture=multiple subscriptions, latest end is future · token actor=authenticated token with nonnumeric subject — GET /api/subscriptions/me; actorResult=401]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: Database fixture=multiple subscriptions, latest end is future · token actor=authenticated token with nonnumeric subject] Fixture: Database fixture=multiple subscriptions, latest end is future; token actor=authenticated token with nonnumeric subject; case input: GET /api/subscriptions/me; actorResult=401; request data/action: GET /api/subscriptions/me; actor/service key/query/body from TestData; SQL and Payment fixtures from 02a |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 401. Đối chiếu quyền/ownership và DTO allowlist; unauthorized không ghi dữ liệu; lịch sử chỉ thuộc user yêu cầu và không chứa PAN/CVV/service key. Xác nhận external service call count và payment/outbox effects đúng theo Expected; không để lộ service key/PAN/CVV. Expected theo source/acceptance: 401; subscription data is not returned [Đối chiếu cho biến thể: Database fixture=multiple subscriptions, latest end is future · token actor=authenticated token with nonnumeric subject — GET /api/subscriptions/me; actorResult=401] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: SubscriptionsController.GetCurrent/TryGetUserId; BillingApplicationService.GetCurrentSubscriptionAsync/ToDto. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 45. BILL-SUB-0045 — Tra cứu trạng thái gói hiện tại (`/api/subscriptions/me`) [Database fixture=multiple subscriptions, latest end is future · token actor=Member 2001] — GET /api/subscriptions/me; actorResult=query subject 2001 only [BILL-SUB-0045]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 45 |
| 2 | **ID/Mã kiểm thử** | BILL-SUB-0045 |
| 3 | **Tên kiểm thử** | Tra cứu trạng thái gói hiện tại (`/api/subscriptions/me`) [Database fixture=multiple subscriptions, latest end is future · token actor=Member 2001] — GET /api/subscriptions/me; actorResult=query subject 2001 only [BILL-SUB-0045] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Current subscription lookup' khi 'Subscription data shape × identity claim' bằng dữ liệu 'GET /api/subscriptions/me; actorResult=query subject 2001 only'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Billing; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Database fixture=multiple subscriptions, latest end is future; token actor=Member 2001 |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo subscription/payment/user/token fixtures đúng TestData; ghi snapshot SQL trước thao tác. 3) Thực hiện chính xác: GET /api/subscriptions/me; actor/service key/query/body from TestData; SQL and Payment fixtures from 02a. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Database fixture=multiple subscriptions, latest end is future · token actor=Member 2001 — GET /api/subscriptions/me; actorResult=query subject 2001 only]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: Database fixture=multiple subscriptions, latest end is future · token actor=Member 2001] Fixture: Database fixture=multiple subscriptions, latest end is future; token actor=Member 2001; case input: GET /api/subscriptions/me; actorResult=query subject 2001 only; request data/action: GET /api/subscriptions/me; actor/service key/query/body from TestData; SQL and Payment fixtures from 02a |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 200. Đối chiếu quyền/ownership và DTO allowlist; unauthorized không ghi dữ liệu; lịch sử chỉ thuộc user yêu cầu và không chứa PAN/CVV/service key. Xác nhận external service call count và payment/outbox effects đúng theo Expected; không để lộ service key/PAN/CVV. Expected theo source/acceptance: 200; select current caller latest EndDateUtc > now; DTO IsActive reflects end-date comparison; timestamps are UTC [Đối chiếu cho biến thể: Database fixture=multiple subscriptions, latest end is future · token actor=Member 2001 — GET /api/subscriptions/me; actorResult=query subject 2001 only] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: SubscriptionsController.GetCurrent/TryGetUserId; BillingApplicationService.GetCurrentSubscriptionAsync/ToDto. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 46. BILL-SUB-0046 — Tra cứu trạng thái gói hiện tại (`/api/subscriptions/me`) [Database fixture=multiple subscriptions, latest end is future · token actor=Chef 3001] — GET /api/subscriptions/me; actorResult=query subject 3001 only [BILL-SUB-0046]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 46 |
| 2 | **ID/Mã kiểm thử** | BILL-SUB-0046 |
| 3 | **Tên kiểm thử** | Tra cứu trạng thái gói hiện tại (`/api/subscriptions/me`) [Database fixture=multiple subscriptions, latest end is future · token actor=Chef 3001] — GET /api/subscriptions/me; actorResult=query subject 3001 only [BILL-SUB-0046] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Current subscription lookup' khi 'Subscription data shape × identity claim' bằng dữ liệu 'GET /api/subscriptions/me; actorResult=query subject 3001 only'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Billing; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Database fixture=multiple subscriptions, latest end is future; token actor=Chef 3001 |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo subscription/payment/user/token fixtures đúng TestData; ghi snapshot SQL trước thao tác. 3) Thực hiện chính xác: GET /api/subscriptions/me; actor/service key/query/body from TestData; SQL and Payment fixtures from 02a. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Database fixture=multiple subscriptions, latest end is future · token actor=Chef 3001 — GET /api/subscriptions/me; actorResult=query subject 3001 only]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: Database fixture=multiple subscriptions, latest end is future · token actor=Chef 3001] Fixture: Database fixture=multiple subscriptions, latest end is future; token actor=Chef 3001; case input: GET /api/subscriptions/me; actorResult=query subject 3001 only; request data/action: GET /api/subscriptions/me; actor/service key/query/body from TestData; SQL and Payment fixtures from 02a |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 200. Đối chiếu quyền/ownership và DTO allowlist; unauthorized không ghi dữ liệu; lịch sử chỉ thuộc user yêu cầu và không chứa PAN/CVV/service key. Xác nhận external service call count và payment/outbox effects đúng theo Expected; không để lộ service key/PAN/CVV. Expected theo source/acceptance: 200; select current caller latest EndDateUtc > now; DTO IsActive reflects end-date comparison; timestamps are UTC [Đối chiếu cho biến thể: Database fixture=multiple subscriptions, latest end is future · token actor=Chef 3001 — GET /api/subscriptions/me; actorResult=query subject 3001 only] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: SubscriptionsController.GetCurrent/TryGetUserId; BillingApplicationService.GetCurrentSubscriptionAsync/ToDto. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 47. BILL-SUB-0047 — Tra cứu trạng thái gói hiện tại (`/api/subscriptions/me`) [Database fixture=multiple subscriptions, latest end is future · token actor=Admin 9001] — GET /api/subscriptions/me; actorResult=query subject 9001 only [BILL-SUB-0047]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 47 |
| 2 | **ID/Mã kiểm thử** | BILL-SUB-0047 |
| 3 | **Tên kiểm thử** | Tra cứu trạng thái gói hiện tại (`/api/subscriptions/me`) [Database fixture=multiple subscriptions, latest end is future · token actor=Admin 9001] — GET /api/subscriptions/me; actorResult=query subject 9001 only [BILL-SUB-0047] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Current subscription lookup' khi 'Subscription data shape × identity claim' bằng dữ liệu 'GET /api/subscriptions/me; actorResult=query subject 9001 only'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Billing; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Database fixture=multiple subscriptions, latest end is future; token actor=Admin 9001 |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo subscription/payment/user/token fixtures đúng TestData; ghi snapshot SQL trước thao tác. 3) Thực hiện chính xác: GET /api/subscriptions/me; actor/service key/query/body from TestData; SQL and Payment fixtures from 02a. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Database fixture=multiple subscriptions, latest end is future · token actor=Admin 9001 — GET /api/subscriptions/me; actorResult=query subject 9001 only]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: Database fixture=multiple subscriptions, latest end is future · token actor=Admin 9001] Fixture: Database fixture=multiple subscriptions, latest end is future; token actor=Admin 9001; case input: GET /api/subscriptions/me; actorResult=query subject 9001 only; request data/action: GET /api/subscriptions/me; actor/service key/query/body from TestData; SQL and Payment fixtures from 02a |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 200. Đối chiếu quyền/ownership và DTO allowlist; unauthorized không ghi dữ liệu; lịch sử chỉ thuộc user yêu cầu và không chứa PAN/CVV/service key. Xác nhận external service call count và payment/outbox effects đúng theo Expected; không để lộ service key/PAN/CVV. Expected theo source/acceptance: 200; select current caller latest EndDateUtc > now; DTO IsActive reflects end-date comparison; timestamps are UTC [Đối chiếu cho biến thể: Database fixture=multiple subscriptions, latest end is future · token actor=Admin 9001 — GET /api/subscriptions/me; actorResult=query subject 9001 only] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: SubscriptionsController.GetCurrent/TryGetUserId; BillingApplicationService.GetCurrentSubscriptionAsync/ToDto. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 48. BILL-SUB-0048 — Tra cứu trạng thái gói hiện tại (`/api/subscriptions/me`) [Database fixture=multiple subscriptions, latest end is future · token actor=Member 2002 with spoofed query userId=2001] — GET /api/subscriptions/me; actorResult=query subject 2002 only [BILL-SUB-0048]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 48 |
| 2 | **ID/Mã kiểm thử** | BILL-SUB-0048 |
| 3 | **Tên kiểm thử** | Tra cứu trạng thái gói hiện tại (`/api/subscriptions/me`) [Database fixture=multiple subscriptions, latest end is future · token actor=Member 2002 with spoofed query userId=2001] — GET /api/subscriptions/me; actorResult=query subject 2002 only [BILL-SUB-0048] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Current subscription lookup' khi 'Subscription data shape × identity claim' bằng dữ liệu 'GET /api/subscriptions/me; actorResult=query subject 2002 only'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Billing; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Database fixture=multiple subscriptions, latest end is future; token actor=Member 2002 with spoofed query userId=2001 |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo subscription/payment/user/token fixtures đúng TestData; ghi snapshot SQL trước thao tác. 3) Thực hiện chính xác: GET /api/subscriptions/me; actor/service key/query/body from TestData; SQL and Payment fixtures from 02a. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Database fixture=multiple subscriptions, latest end is future · token actor=Member 2002 with spoofed query userId=2001 — GET /api/subscriptions/me; actorResult=query subject 2002 only]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: Database fixture=multiple subscriptions, latest end is future · token actor=Member 2002 with spoofed query userId=2001] Fixture: Database fixture=multiple subscriptions, latest end is future; token actor=Member 2002 with spoofed query userId=2001; case input: GET /api/subscriptions/me; actorResult=query subject 2002 only; request data/action: GET /api/subscriptions/me; actor/service key/query/body from TestData; SQL and Payment fixtures from 02a |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 200. Đối chiếu quyền/ownership và DTO allowlist; unauthorized không ghi dữ liệu; lịch sử chỉ thuộc user yêu cầu và không chứa PAN/CVV/service key. Xác nhận external service call count và payment/outbox effects đúng theo Expected; không để lộ service key/PAN/CVV. Expected theo source/acceptance: 200; select current caller latest EndDateUtc > now; DTO IsActive reflects end-date comparison; timestamps are UTC [Đối chiếu cho biến thể: Database fixture=multiple subscriptions, latest end is future · token actor=Member 2002 with spoofed query userId=2001 — GET /api/subscriptions/me; actorResult=query subject 2002 only] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: SubscriptionsController.GetCurrent/TryGetUserId; BillingApplicationService.GetCurrentSubscriptionAsync/ToDto. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 49. BILL-SUB-0049 — Tra cứu trạng thái gói hiện tại (`/api/subscriptions/me`) [Database fixture=only another user has subscription · token actor=anonymous] — GET /api/subscriptions/me; actorResult=401 [BILL-SUB-0049]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 49 |
| 2 | **ID/Mã kiểm thử** | BILL-SUB-0049 |
| 3 | **Tên kiểm thử** | Tra cứu trạng thái gói hiện tại (`/api/subscriptions/me`) [Database fixture=only another user has subscription · token actor=anonymous] — GET /api/subscriptions/me; actorResult=401 [BILL-SUB-0049] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Current subscription lookup' khi 'Subscription data shape × identity claim' bằng dữ liệu 'GET /api/subscriptions/me; actorResult=401'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Billing; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Database fixture=only another user has subscription; token actor=anonymous |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo subscription/payment/user/token fixtures đúng TestData; ghi snapshot SQL trước thao tác. 3) Thực hiện chính xác: GET /api/subscriptions/me; actor/service key/query/body from TestData; SQL and Payment fixtures from 02a. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Database fixture=only another user has subscription · token actor=anonymous — GET /api/subscriptions/me; actorResult=401]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: Database fixture=only another user has subscription · token actor=anonymous] Fixture: Database fixture=only another user has subscription; token actor=anonymous; case input: GET /api/subscriptions/me; actorResult=401; request data/action: GET /api/subscriptions/me; actor/service key/query/body from TestData; SQL and Payment fixtures from 02a |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 401. Đối chiếu quyền/ownership và DTO allowlist; unauthorized không ghi dữ liệu; lịch sử chỉ thuộc user yêu cầu và không chứa PAN/CVV/service key. Xác nhận external service call count và payment/outbox effects đúng theo Expected; không để lộ service key/PAN/CVV. Expected theo source/acceptance: 401; subscription data is not returned [Đối chiếu cho biến thể: Database fixture=only another user has subscription · token actor=anonymous — GET /api/subscriptions/me; actorResult=401] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: SubscriptionsController.GetCurrent/TryGetUserId; BillingApplicationService.GetCurrentSubscriptionAsync/ToDto. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 50. BILL-SUB-0050 — Tra cứu trạng thái gói hiện tại (`/api/subscriptions/me`) [Database fixture=only another user has subscription · token actor=Guest token] — GET /api/subscriptions/me; actorResult=403 [BILL-SUB-0050]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 50 |
| 2 | **ID/Mã kiểm thử** | BILL-SUB-0050 |
| 3 | **Tên kiểm thử** | Tra cứu trạng thái gói hiện tại (`/api/subscriptions/me`) [Database fixture=only another user has subscription · token actor=Guest token] — GET /api/subscriptions/me; actorResult=403 [BILL-SUB-0050] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Current subscription lookup' khi 'Subscription data shape × identity claim' bằng dữ liệu 'GET /api/subscriptions/me; actorResult=403'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Billing; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Database fixture=only another user has subscription; token actor=Guest token |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo subscription/payment/user/token fixtures đúng TestData; ghi snapshot SQL trước thao tác. 3) Thực hiện chính xác: GET /api/subscriptions/me; actor/service key/query/body from TestData; SQL and Payment fixtures from 02a. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Database fixture=only another user has subscription · token actor=Guest token — GET /api/subscriptions/me; actorResult=403]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: Database fixture=only another user has subscription · token actor=Guest token] Fixture: Database fixture=only another user has subscription; token actor=Guest token; case input: GET /api/subscriptions/me; actorResult=403; request data/action: GET /api/subscriptions/me; actor/service key/query/body from TestData; SQL and Payment fixtures from 02a |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 403. Đối chiếu quyền/ownership và DTO allowlist; unauthorized không ghi dữ liệu; lịch sử chỉ thuộc user yêu cầu và không chứa PAN/CVV/service key. Xác nhận external service call count và payment/outbox effects đúng theo Expected; không để lộ service key/PAN/CVV. Expected theo source/acceptance: 403; subscription data is not returned [Đối chiếu cho biến thể: Database fixture=only another user has subscription · token actor=Guest token — GET /api/subscriptions/me; actorResult=403] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: SubscriptionsController.GetCurrent/TryGetUserId; BillingApplicationService.GetCurrentSubscriptionAsync/ToDto. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 51. BILL-SUB-0051 — Tra cứu trạng thái gói hiện tại (`/api/subscriptions/me`) [Database fixture=only another user has subscription · token actor=authenticated token with missing NameIdentifier] — GET /api/subscriptions/me; actorResult=401 [BILL-SUB-0051]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 51 |
| 2 | **ID/Mã kiểm thử** | BILL-SUB-0051 |
| 3 | **Tên kiểm thử** | Tra cứu trạng thái gói hiện tại (`/api/subscriptions/me`) [Database fixture=only another user has subscription · token actor=authenticated token with missing NameIdentifier] — GET /api/subscriptions/me; actorResult=401 [BILL-SUB-0051] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Current subscription lookup' khi 'Subscription data shape × identity claim' bằng dữ liệu 'GET /api/subscriptions/me; actorResult=401'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Billing; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Database fixture=only another user has subscription; token actor=authenticated token with missing NameIdentifier |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo subscription/payment/user/token fixtures đúng TestData; ghi snapshot SQL trước thao tác. 3) Thực hiện chính xác: GET /api/subscriptions/me; actor/service key/query/body from TestData; SQL and Payment fixtures from 02a. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Database fixture=only another user has subscription · token actor=authenticated token with missing NameIdentifier — GET /api/subscriptions/me; actorResult=401]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: Database fixture=only another user has subscription · token actor=authenticated token with missing NameIdentifier] Fixture: Database fixture=only another user has subscription; token actor=authenticated token with missing NameIdentifier; case input: GET /api/subscriptions/me; actorResult=401; request data/action: GET /api/subscriptions/me; actor/service key/query/body from TestData; SQL and Payment fixtures from 02a |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 401. Đối chiếu quyền/ownership và DTO allowlist; unauthorized không ghi dữ liệu; lịch sử chỉ thuộc user yêu cầu và không chứa PAN/CVV/service key. Xác nhận external service call count và payment/outbox effects đúng theo Expected; không để lộ service key/PAN/CVV. Expected theo source/acceptance: 401; subscription data is not returned [Đối chiếu cho biến thể: Database fixture=only another user has subscription · token actor=authenticated token with missing NameIdentifier — GET /api/subscriptions/me; actorResult=401] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: SubscriptionsController.GetCurrent/TryGetUserId; BillingApplicationService.GetCurrentSubscriptionAsync/ToDto. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 52. BILL-SUB-0052 — Tra cứu trạng thái gói hiện tại (`/api/subscriptions/me`) [Database fixture=only another user has subscription · token actor=authenticated token with nonnumeric subject] — GET /api/subscriptions/me; actorResult=401 [BILL-SUB-0052]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 52 |
| 2 | **ID/Mã kiểm thử** | BILL-SUB-0052 |
| 3 | **Tên kiểm thử** | Tra cứu trạng thái gói hiện tại (`/api/subscriptions/me`) [Database fixture=only another user has subscription · token actor=authenticated token with nonnumeric subject] — GET /api/subscriptions/me; actorResult=401 [BILL-SUB-0052] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Current subscription lookup' khi 'Subscription data shape × identity claim' bằng dữ liệu 'GET /api/subscriptions/me; actorResult=401'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Billing; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Database fixture=only another user has subscription; token actor=authenticated token with nonnumeric subject |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo subscription/payment/user/token fixtures đúng TestData; ghi snapshot SQL trước thao tác. 3) Thực hiện chính xác: GET /api/subscriptions/me; actor/service key/query/body from TestData; SQL and Payment fixtures from 02a. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Database fixture=only another user has subscription · token actor=authenticated token with nonnumeric subject — GET /api/subscriptions/me; actorResult=401]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: Database fixture=only another user has subscription · token actor=authenticated token with nonnumeric subject] Fixture: Database fixture=only another user has subscription; token actor=authenticated token with nonnumeric subject; case input: GET /api/subscriptions/me; actorResult=401; request data/action: GET /api/subscriptions/me; actor/service key/query/body from TestData; SQL and Payment fixtures from 02a |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 401. Đối chiếu quyền/ownership và DTO allowlist; unauthorized không ghi dữ liệu; lịch sử chỉ thuộc user yêu cầu và không chứa PAN/CVV/service key. Xác nhận external service call count và payment/outbox effects đúng theo Expected; không để lộ service key/PAN/CVV. Expected theo source/acceptance: 401; subscription data is not returned [Đối chiếu cho biến thể: Database fixture=only another user has subscription · token actor=authenticated token with nonnumeric subject — GET /api/subscriptions/me; actorResult=401] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: SubscriptionsController.GetCurrent/TryGetUserId; BillingApplicationService.GetCurrentSubscriptionAsync/ToDto. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 53. BILL-SUB-0053 — Tra cứu trạng thái gói hiện tại (`/api/subscriptions/me`) [Database fixture=only another user has subscription · token actor=Member 2001] — GET /api/subscriptions/me; actorResult=query subject 2001 only [BILL-SUB-0053]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 53 |
| 2 | **ID/Mã kiểm thử** | BILL-SUB-0053 |
| 3 | **Tên kiểm thử** | Tra cứu trạng thái gói hiện tại (`/api/subscriptions/me`) [Database fixture=only another user has subscription · token actor=Member 2001] — GET /api/subscriptions/me; actorResult=query subject 2001 only [BILL-SUB-0053] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Current subscription lookup' khi 'Subscription data shape × identity claim' bằng dữ liệu 'GET /api/subscriptions/me; actorResult=query subject 2001 only'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Billing; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Database fixture=only another user has subscription; token actor=Member 2001 |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo subscription/payment/user/token fixtures đúng TestData; ghi snapshot SQL trước thao tác. 3) Thực hiện chính xác: GET /api/subscriptions/me; actor/service key/query/body from TestData; SQL and Payment fixtures from 02a. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Database fixture=only another user has subscription · token actor=Member 2001 — GET /api/subscriptions/me; actorResult=query subject 2001 only]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: Database fixture=only another user has subscription · token actor=Member 2001] Fixture: Database fixture=only another user has subscription; token actor=Member 2001; case input: GET /api/subscriptions/me; actorResult=query subject 2001 only; request data/action: GET /api/subscriptions/me; actor/service key/query/body from TestData; SQL and Payment fixtures from 02a |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 404. Đối chiếu quyền/ownership và DTO allowlist; unauthorized không ghi dữ liệu; lịch sử chỉ thuộc user yêu cầu và không chứa PAN/CVV/service key. Xác nhận external service call count và payment/outbox effects đúng theo Expected; không để lộ service key/PAN/CVV. Expected theo source/acceptance: 404; no active record for caller; data for another user is not disclosed [Đối chiếu cho biến thể: Database fixture=only another user has subscription · token actor=Member 2001 — GET /api/subscriptions/me; actorResult=query subject 2001 only] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: SubscriptionsController.GetCurrent/TryGetUserId; BillingApplicationService.GetCurrentSubscriptionAsync/ToDto. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 54. BILL-SUB-0054 — Tra cứu trạng thái gói hiện tại (`/api/subscriptions/me`) [Database fixture=only another user has subscription · token actor=Chef 3001] — GET /api/subscriptions/me; actorResult=query subject 3001 only [BILL-SUB-0054]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 54 |
| 2 | **ID/Mã kiểm thử** | BILL-SUB-0054 |
| 3 | **Tên kiểm thử** | Tra cứu trạng thái gói hiện tại (`/api/subscriptions/me`) [Database fixture=only another user has subscription · token actor=Chef 3001] — GET /api/subscriptions/me; actorResult=query subject 3001 only [BILL-SUB-0054] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Current subscription lookup' khi 'Subscription data shape × identity claim' bằng dữ liệu 'GET /api/subscriptions/me; actorResult=query subject 3001 only'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Billing; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Database fixture=only another user has subscription; token actor=Chef 3001 |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo subscription/payment/user/token fixtures đúng TestData; ghi snapshot SQL trước thao tác. 3) Thực hiện chính xác: GET /api/subscriptions/me; actor/service key/query/body from TestData; SQL and Payment fixtures from 02a. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Database fixture=only another user has subscription · token actor=Chef 3001 — GET /api/subscriptions/me; actorResult=query subject 3001 only]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: Database fixture=only another user has subscription · token actor=Chef 3001] Fixture: Database fixture=only another user has subscription; token actor=Chef 3001; case input: GET /api/subscriptions/me; actorResult=query subject 3001 only; request data/action: GET /api/subscriptions/me; actor/service key/query/body from TestData; SQL and Payment fixtures from 02a |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 404. Đối chiếu quyền/ownership và DTO allowlist; unauthorized không ghi dữ liệu; lịch sử chỉ thuộc user yêu cầu và không chứa PAN/CVV/service key. Xác nhận external service call count và payment/outbox effects đúng theo Expected; không để lộ service key/PAN/CVV. Expected theo source/acceptance: 404; no active record for caller; data for another user is not disclosed [Đối chiếu cho biến thể: Database fixture=only another user has subscription · token actor=Chef 3001 — GET /api/subscriptions/me; actorResult=query subject 3001 only] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: SubscriptionsController.GetCurrent/TryGetUserId; BillingApplicationService.GetCurrentSubscriptionAsync/ToDto. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 55. BILL-SUB-0055 — Tra cứu trạng thái gói hiện tại (`/api/subscriptions/me`) [Database fixture=only another user has subscription · token actor=Admin 9001] — GET /api/subscriptions/me; actorResult=query subject 9001 only [BILL-SUB-0055]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 55 |
| 2 | **ID/Mã kiểm thử** | BILL-SUB-0055 |
| 3 | **Tên kiểm thử** | Tra cứu trạng thái gói hiện tại (`/api/subscriptions/me`) [Database fixture=only another user has subscription · token actor=Admin 9001] — GET /api/subscriptions/me; actorResult=query subject 9001 only [BILL-SUB-0055] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Current subscription lookup' khi 'Subscription data shape × identity claim' bằng dữ liệu 'GET /api/subscriptions/me; actorResult=query subject 9001 only'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Billing; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Database fixture=only another user has subscription; token actor=Admin 9001 |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo subscription/payment/user/token fixtures đúng TestData; ghi snapshot SQL trước thao tác. 3) Thực hiện chính xác: GET /api/subscriptions/me; actor/service key/query/body from TestData; SQL and Payment fixtures from 02a. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Database fixture=only another user has subscription · token actor=Admin 9001 — GET /api/subscriptions/me; actorResult=query subject 9001 only]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: Database fixture=only another user has subscription · token actor=Admin 9001] Fixture: Database fixture=only another user has subscription; token actor=Admin 9001; case input: GET /api/subscriptions/me; actorResult=query subject 9001 only; request data/action: GET /api/subscriptions/me; actor/service key/query/body from TestData; SQL and Payment fixtures from 02a |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 404. Đối chiếu quyền/ownership và DTO allowlist; unauthorized không ghi dữ liệu; lịch sử chỉ thuộc user yêu cầu và không chứa PAN/CVV/service key. Xác nhận external service call count và payment/outbox effects đúng theo Expected; không để lộ service key/PAN/CVV. Expected theo source/acceptance: 404; no active record for caller; data for another user is not disclosed [Đối chiếu cho biến thể: Database fixture=only another user has subscription · token actor=Admin 9001 — GET /api/subscriptions/me; actorResult=query subject 9001 only] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: SubscriptionsController.GetCurrent/TryGetUserId; BillingApplicationService.GetCurrentSubscriptionAsync/ToDto. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 56. BILL-SUB-0056 — Tra cứu trạng thái gói hiện tại (`/api/subscriptions/me`) [Database fixture=only another user has subscription · token actor=Member 2002 with spoofed query userId=2001] — GET /api/subscriptions/me; actorResult=query subject 2002 only [BILL-SUB-0056]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 56 |
| 2 | **ID/Mã kiểm thử** | BILL-SUB-0056 |
| 3 | **Tên kiểm thử** | Tra cứu trạng thái gói hiện tại (`/api/subscriptions/me`) [Database fixture=only another user has subscription · token actor=Member 2002 with spoofed query userId=2001] — GET /api/subscriptions/me; actorResult=query subject 2002 only [BILL-SUB-0056] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Current subscription lookup' khi 'Subscription data shape × identity claim' bằng dữ liệu 'GET /api/subscriptions/me; actorResult=query subject 2002 only'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Billing; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Database fixture=only another user has subscription; token actor=Member 2002 with spoofed query userId=2001 |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo subscription/payment/user/token fixtures đúng TestData; ghi snapshot SQL trước thao tác. 3) Thực hiện chính xác: GET /api/subscriptions/me; actor/service key/query/body from TestData; SQL and Payment fixtures from 02a. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Database fixture=only another user has subscription · token actor=Member 2002 with spoofed query userId=2001 — GET /api/subscriptions/me; actorResult=query subject 2002 only]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: Database fixture=only another user has subscription · token actor=Member 2002 with spoofed query userId=2001] Fixture: Database fixture=only another user has subscription; token actor=Member 2002 with spoofed query userId=2001; case input: GET /api/subscriptions/me; actorResult=query subject 2002 only; request data/action: GET /api/subscriptions/me; actor/service key/query/body from TestData; SQL and Payment fixtures from 02a |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 404. Đối chiếu quyền/ownership và DTO allowlist; unauthorized không ghi dữ liệu; lịch sử chỉ thuộc user yêu cầu và không chứa PAN/CVV/service key. Xác nhận external service call count và payment/outbox effects đúng theo Expected; không để lộ service key/PAN/CVV. Expected theo source/acceptance: 404; no active record for caller; data for another user is not disclosed [Đối chiếu cho biến thể: Database fixture=only another user has subscription · token actor=Member 2002 with spoofed query userId=2001 — GET /api/subscriptions/me; actorResult=query subject 2002 only] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: SubscriptionsController.GetCurrent/TryGetUserId; BillingApplicationService.GetCurrentSubscriptionAsync/ToDto. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 57. BILL-SUB-0057 — Tra cứu trạng thái gói hiện tại (`/api/subscriptions/me`) [Database fixture=two future subscriptions, select greatest EndDate · token actor=anonymous] — GET /api/subscriptions/me; actorResult=401 [BILL-SUB-0057]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 57 |
| 2 | **ID/Mã kiểm thử** | BILL-SUB-0057 |
| 3 | **Tên kiểm thử** | Tra cứu trạng thái gói hiện tại (`/api/subscriptions/me`) [Database fixture=two future subscriptions, select greatest EndDate · token actor=anonymous] — GET /api/subscriptions/me; actorResult=401 [BILL-SUB-0057] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Current subscription lookup' khi 'Subscription data shape × identity claim' bằng dữ liệu 'GET /api/subscriptions/me; actorResult=401'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Billing; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Database fixture=two future subscriptions, select greatest EndDate; token actor=anonymous |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo subscription/payment/user/token fixtures đúng TestData; ghi snapshot SQL trước thao tác. 3) Thực hiện chính xác: GET /api/subscriptions/me; actor/service key/query/body from TestData; SQL and Payment fixtures from 02a. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Database fixture=two future subscriptions, select greatest EndDate · token actor=anonymous — GET /api/subscriptions/me; actorResult=401]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: Database fixture=two future subscriptions, select greatest EndDate · token actor=anonymous] Fixture: Database fixture=two future subscriptions, select greatest EndDate; token actor=anonymous; case input: GET /api/subscriptions/me; actorResult=401; request data/action: GET /api/subscriptions/me; actor/service key/query/body from TestData; SQL and Payment fixtures from 02a |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 401. Đối chiếu quyền/ownership và DTO allowlist; unauthorized không ghi dữ liệu; lịch sử chỉ thuộc user yêu cầu và không chứa PAN/CVV/service key. Xác nhận external service call count và payment/outbox effects đúng theo Expected; không để lộ service key/PAN/CVV. Expected theo source/acceptance: 401; subscription data is not returned [Đối chiếu cho biến thể: Database fixture=two future subscriptions, select greatest EndDate · token actor=anonymous — GET /api/subscriptions/me; actorResult=401] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: SubscriptionsController.GetCurrent/TryGetUserId; BillingApplicationService.GetCurrentSubscriptionAsync/ToDto. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 58. BILL-SUB-0058 — Tra cứu trạng thái gói hiện tại (`/api/subscriptions/me`) [Database fixture=two future subscriptions, select greatest EndDate · token actor=Guest token] — GET /api/subscriptions/me; actorResult=403 [BILL-SUB-0058]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 58 |
| 2 | **ID/Mã kiểm thử** | BILL-SUB-0058 |
| 3 | **Tên kiểm thử** | Tra cứu trạng thái gói hiện tại (`/api/subscriptions/me`) [Database fixture=two future subscriptions, select greatest EndDate · token actor=Guest token] — GET /api/subscriptions/me; actorResult=403 [BILL-SUB-0058] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Current subscription lookup' khi 'Subscription data shape × identity claim' bằng dữ liệu 'GET /api/subscriptions/me; actorResult=403'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Billing; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Database fixture=two future subscriptions, select greatest EndDate; token actor=Guest token |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo subscription/payment/user/token fixtures đúng TestData; ghi snapshot SQL trước thao tác. 3) Thực hiện chính xác: GET /api/subscriptions/me; actor/service key/query/body from TestData; SQL and Payment fixtures from 02a. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Database fixture=two future subscriptions, select greatest EndDate · token actor=Guest token — GET /api/subscriptions/me; actorResult=403]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: Database fixture=two future subscriptions, select greatest EndDate · token actor=Guest token] Fixture: Database fixture=two future subscriptions, select greatest EndDate; token actor=Guest token; case input: GET /api/subscriptions/me; actorResult=403; request data/action: GET /api/subscriptions/me; actor/service key/query/body from TestData; SQL and Payment fixtures from 02a |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 403. Đối chiếu quyền/ownership và DTO allowlist; unauthorized không ghi dữ liệu; lịch sử chỉ thuộc user yêu cầu và không chứa PAN/CVV/service key. Xác nhận external service call count và payment/outbox effects đúng theo Expected; không để lộ service key/PAN/CVV. Expected theo source/acceptance: 403; subscription data is not returned [Đối chiếu cho biến thể: Database fixture=two future subscriptions, select greatest EndDate · token actor=Guest token — GET /api/subscriptions/me; actorResult=403] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: SubscriptionsController.GetCurrent/TryGetUserId; BillingApplicationService.GetCurrentSubscriptionAsync/ToDto. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 59. BILL-SUB-0059 — Tra cứu trạng thái gói hiện tại (`/api/subscriptions/me`) [Database fixture=two future subscriptions, select greatest EndDate · token actor=authenticated token with missing NameIdentifier] — GET /api/subscriptions/me; actorResult=401 [BILL-SUB-0059]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 59 |
| 2 | **ID/Mã kiểm thử** | BILL-SUB-0059 |
| 3 | **Tên kiểm thử** | Tra cứu trạng thái gói hiện tại (`/api/subscriptions/me`) [Database fixture=two future subscriptions, select greatest EndDate · token actor=authenticated token with missing NameIdentifier] — GET /api/subscriptions/me; actorResult=401 [BILL-SUB-0059] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Current subscription lookup' khi 'Subscription data shape × identity claim' bằng dữ liệu 'GET /api/subscriptions/me; actorResult=401'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Billing; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Database fixture=two future subscriptions, select greatest EndDate; token actor=authenticated token with missing NameIdentifier |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo subscription/payment/user/token fixtures đúng TestData; ghi snapshot SQL trước thao tác. 3) Thực hiện chính xác: GET /api/subscriptions/me; actor/service key/query/body from TestData; SQL and Payment fixtures from 02a. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Database fixture=two future subscriptions, select greatest EndDate · token actor=authenticated token with missing NameIdentifier — GET /api/subscriptions/me; actorResult=401]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: Database fixture=two future subscriptions, select greatest EndDate · token actor=authenticated token with missing NameIdentifier] Fixture: Database fixture=two future subscriptions, select greatest EndDate; token actor=authenticated token with missing NameIdentifier; case input: GET /api/subscriptions/me; actorResult=401; request data/action: GET /api/subscriptions/me; actor/service key/query/body from TestData; SQL and Payment fixtures from 02a |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 401. Đối chiếu quyền/ownership và DTO allowlist; unauthorized không ghi dữ liệu; lịch sử chỉ thuộc user yêu cầu và không chứa PAN/CVV/service key. Xác nhận external service call count và payment/outbox effects đúng theo Expected; không để lộ service key/PAN/CVV. Expected theo source/acceptance: 401; subscription data is not returned [Đối chiếu cho biến thể: Database fixture=two future subscriptions, select greatest EndDate · token actor=authenticated token with missing NameIdentifier — GET /api/subscriptions/me; actorResult=401] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: SubscriptionsController.GetCurrent/TryGetUserId; BillingApplicationService.GetCurrentSubscriptionAsync/ToDto. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 60. BILL-SUB-0060 — Tra cứu trạng thái gói hiện tại (`/api/subscriptions/me`) [Database fixture=two future subscriptions, select greatest EndDate · token actor=authenticated token with nonnumeric subject] — GET /api/subscriptions/me; actorResult=401 [BILL-SUB-0060]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 60 |
| 2 | **ID/Mã kiểm thử** | BILL-SUB-0060 |
| 3 | **Tên kiểm thử** | Tra cứu trạng thái gói hiện tại (`/api/subscriptions/me`) [Database fixture=two future subscriptions, select greatest EndDate · token actor=authenticated token with nonnumeric subject] — GET /api/subscriptions/me; actorResult=401 [BILL-SUB-0060] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Current subscription lookup' khi 'Subscription data shape × identity claim' bằng dữ liệu 'GET /api/subscriptions/me; actorResult=401'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Billing; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Database fixture=two future subscriptions, select greatest EndDate; token actor=authenticated token with nonnumeric subject |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo subscription/payment/user/token fixtures đúng TestData; ghi snapshot SQL trước thao tác. 3) Thực hiện chính xác: GET /api/subscriptions/me; actor/service key/query/body from TestData; SQL and Payment fixtures from 02a. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Database fixture=two future subscriptions, select greatest EndDate · token actor=authenticated token with nonnumeric subject — GET /api/subscriptions/me; actorResult=401]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: Database fixture=two future subscriptions, select greatest EndDate · token actor=authenticated token with nonnumeric subject] Fixture: Database fixture=two future subscriptions, select greatest EndDate; token actor=authenticated token with nonnumeric subject; case input: GET /api/subscriptions/me; actorResult=401; request data/action: GET /api/subscriptions/me; actor/service key/query/body from TestData; SQL and Payment fixtures from 02a |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 401. Đối chiếu quyền/ownership và DTO allowlist; unauthorized không ghi dữ liệu; lịch sử chỉ thuộc user yêu cầu và không chứa PAN/CVV/service key. Xác nhận external service call count và payment/outbox effects đúng theo Expected; không để lộ service key/PAN/CVV. Expected theo source/acceptance: 401; subscription data is not returned [Đối chiếu cho biến thể: Database fixture=two future subscriptions, select greatest EndDate · token actor=authenticated token with nonnumeric subject — GET /api/subscriptions/me; actorResult=401] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: SubscriptionsController.GetCurrent/TryGetUserId; BillingApplicationService.GetCurrentSubscriptionAsync/ToDto. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 61. BILL-SUB-0061 — Tra cứu trạng thái gói hiện tại (`/api/subscriptions/me`) [Database fixture=two future subscriptions, select greatest EndDate · token actor=Member 2001] — GET /api/subscriptions/me; actorResult=query subject 2001 only [BILL-SUB-0061]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 61 |
| 2 | **ID/Mã kiểm thử** | BILL-SUB-0061 |
| 3 | **Tên kiểm thử** | Tra cứu trạng thái gói hiện tại (`/api/subscriptions/me`) [Database fixture=two future subscriptions, select greatest EndDate · token actor=Member 2001] — GET /api/subscriptions/me; actorResult=query subject 2001 only [BILL-SUB-0061] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Current subscription lookup' khi 'Subscription data shape × identity claim' bằng dữ liệu 'GET /api/subscriptions/me; actorResult=query subject 2001 only'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Billing; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Database fixture=two future subscriptions, select greatest EndDate; token actor=Member 2001 |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo subscription/payment/user/token fixtures đúng TestData; ghi snapshot SQL trước thao tác. 3) Thực hiện chính xác: GET /api/subscriptions/me; actor/service key/query/body from TestData; SQL and Payment fixtures from 02a. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Database fixture=two future subscriptions, select greatest EndDate · token actor=Member 2001 — GET /api/subscriptions/me; actorResult=query subject 2001 only]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: Database fixture=two future subscriptions, select greatest EndDate · token actor=Member 2001] Fixture: Database fixture=two future subscriptions, select greatest EndDate; token actor=Member 2001; case input: GET /api/subscriptions/me; actorResult=query subject 2001 only; request data/action: GET /api/subscriptions/me; actor/service key/query/body from TestData; SQL and Payment fixtures from 02a |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 200. Đối chiếu quyền/ownership và DTO allowlist; unauthorized không ghi dữ liệu; lịch sử chỉ thuộc user yêu cầu và không chứa PAN/CVV/service key. Xác nhận external service call count và payment/outbox effects đúng theo Expected; không để lộ service key/PAN/CVV. Expected theo source/acceptance: 200; select current caller latest EndDateUtc > now; DTO IsActive reflects end-date comparison; timestamps are UTC [Đối chiếu cho biến thể: Database fixture=two future subscriptions, select greatest EndDate · token actor=Member 2001 — GET /api/subscriptions/me; actorResult=query subject 2001 only] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: SubscriptionsController.GetCurrent/TryGetUserId; BillingApplicationService.GetCurrentSubscriptionAsync/ToDto. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 62. BILL-SUB-0062 — Tra cứu trạng thái gói hiện tại (`/api/subscriptions/me`) [Database fixture=two future subscriptions, select greatest EndDate · token actor=Chef 3001] — GET /api/subscriptions/me; actorResult=query subject 3001 only [BILL-SUB-0062]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 62 |
| 2 | **ID/Mã kiểm thử** | BILL-SUB-0062 |
| 3 | **Tên kiểm thử** | Tra cứu trạng thái gói hiện tại (`/api/subscriptions/me`) [Database fixture=two future subscriptions, select greatest EndDate · token actor=Chef 3001] — GET /api/subscriptions/me; actorResult=query subject 3001 only [BILL-SUB-0062] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Current subscription lookup' khi 'Subscription data shape × identity claim' bằng dữ liệu 'GET /api/subscriptions/me; actorResult=query subject 3001 only'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Billing; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Database fixture=two future subscriptions, select greatest EndDate; token actor=Chef 3001 |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo subscription/payment/user/token fixtures đúng TestData; ghi snapshot SQL trước thao tác. 3) Thực hiện chính xác: GET /api/subscriptions/me; actor/service key/query/body from TestData; SQL and Payment fixtures from 02a. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Database fixture=two future subscriptions, select greatest EndDate · token actor=Chef 3001 — GET /api/subscriptions/me; actorResult=query subject 3001 only]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: Database fixture=two future subscriptions, select greatest EndDate · token actor=Chef 3001] Fixture: Database fixture=two future subscriptions, select greatest EndDate; token actor=Chef 3001; case input: GET /api/subscriptions/me; actorResult=query subject 3001 only; request data/action: GET /api/subscriptions/me; actor/service key/query/body from TestData; SQL and Payment fixtures from 02a |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 200. Đối chiếu quyền/ownership và DTO allowlist; unauthorized không ghi dữ liệu; lịch sử chỉ thuộc user yêu cầu và không chứa PAN/CVV/service key. Xác nhận external service call count và payment/outbox effects đúng theo Expected; không để lộ service key/PAN/CVV. Expected theo source/acceptance: 200; select current caller latest EndDateUtc > now; DTO IsActive reflects end-date comparison; timestamps are UTC [Đối chiếu cho biến thể: Database fixture=two future subscriptions, select greatest EndDate · token actor=Chef 3001 — GET /api/subscriptions/me; actorResult=query subject 3001 only] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: SubscriptionsController.GetCurrent/TryGetUserId; BillingApplicationService.GetCurrentSubscriptionAsync/ToDto. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 63. BILL-SUB-0063 — Tra cứu trạng thái gói hiện tại (`/api/subscriptions/me`) [Database fixture=two future subscriptions, select greatest EndDate · token actor=Admin 9001] — GET /api/subscriptions/me; actorResult=query subject 9001 only [BILL-SUB-0063]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 63 |
| 2 | **ID/Mã kiểm thử** | BILL-SUB-0063 |
| 3 | **Tên kiểm thử** | Tra cứu trạng thái gói hiện tại (`/api/subscriptions/me`) [Database fixture=two future subscriptions, select greatest EndDate · token actor=Admin 9001] — GET /api/subscriptions/me; actorResult=query subject 9001 only [BILL-SUB-0063] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Current subscription lookup' khi 'Subscription data shape × identity claim' bằng dữ liệu 'GET /api/subscriptions/me; actorResult=query subject 9001 only'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Billing; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Database fixture=two future subscriptions, select greatest EndDate; token actor=Admin 9001 |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo subscription/payment/user/token fixtures đúng TestData; ghi snapshot SQL trước thao tác. 3) Thực hiện chính xác: GET /api/subscriptions/me; actor/service key/query/body from TestData; SQL and Payment fixtures from 02a. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Database fixture=two future subscriptions, select greatest EndDate · token actor=Admin 9001 — GET /api/subscriptions/me; actorResult=query subject 9001 only]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: Database fixture=two future subscriptions, select greatest EndDate · token actor=Admin 9001] Fixture: Database fixture=two future subscriptions, select greatest EndDate; token actor=Admin 9001; case input: GET /api/subscriptions/me; actorResult=query subject 9001 only; request data/action: GET /api/subscriptions/me; actor/service key/query/body from TestData; SQL and Payment fixtures from 02a |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 200. Đối chiếu quyền/ownership và DTO allowlist; unauthorized không ghi dữ liệu; lịch sử chỉ thuộc user yêu cầu và không chứa PAN/CVV/service key. Xác nhận external service call count và payment/outbox effects đúng theo Expected; không để lộ service key/PAN/CVV. Expected theo source/acceptance: 200; select current caller latest EndDateUtc > now; DTO IsActive reflects end-date comparison; timestamps are UTC [Đối chiếu cho biến thể: Database fixture=two future subscriptions, select greatest EndDate · token actor=Admin 9001 — GET /api/subscriptions/me; actorResult=query subject 9001 only] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: SubscriptionsController.GetCurrent/TryGetUserId; BillingApplicationService.GetCurrentSubscriptionAsync/ToDto. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 64. BILL-SUB-0064 — Tra cứu trạng thái gói hiện tại (`/api/subscriptions/me`) [Database fixture=two future subscriptions, select greatest EndDate · token actor=Member 2002 with spoofed query userId=2001] — GET /api/subscriptions/me; actorResult=query subject 2002 only [BILL-SUB-0064]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 64 |
| 2 | **ID/Mã kiểm thử** | BILL-SUB-0064 |
| 3 | **Tên kiểm thử** | Tra cứu trạng thái gói hiện tại (`/api/subscriptions/me`) [Database fixture=two future subscriptions, select greatest EndDate · token actor=Member 2002 with spoofed query userId=2001] — GET /api/subscriptions/me; actorResult=query subject 2002 only [BILL-SUB-0064] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Current subscription lookup' khi 'Subscription data shape × identity claim' bằng dữ liệu 'GET /api/subscriptions/me; actorResult=query subject 2002 only'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Billing; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Database fixture=two future subscriptions, select greatest EndDate; token actor=Member 2002 with spoofed query userId=2001 |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo subscription/payment/user/token fixtures đúng TestData; ghi snapshot SQL trước thao tác. 3) Thực hiện chính xác: GET /api/subscriptions/me; actor/service key/query/body from TestData; SQL and Payment fixtures from 02a. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Database fixture=two future subscriptions, select greatest EndDate · token actor=Member 2002 with spoofed query userId=2001 — GET /api/subscriptions/me; actorResult=query subject 2002 only]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: Database fixture=two future subscriptions, select greatest EndDate · token actor=Member 2002 with spoofed query userId=2001] Fixture: Database fixture=two future subscriptions, select greatest EndDate; token actor=Member 2002 with spoofed query userId=2001; case input: GET /api/subscriptions/me; actorResult=query subject 2002 only; request data/action: GET /api/subscriptions/me; actor/service key/query/body from TestData; SQL and Payment fixtures from 02a |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 200. Đối chiếu quyền/ownership và DTO allowlist; unauthorized không ghi dữ liệu; lịch sử chỉ thuộc user yêu cầu và không chứa PAN/CVV/service key. Xác nhận external service call count và payment/outbox effects đúng theo Expected; không để lộ service key/PAN/CVV. Expected theo source/acceptance: 200; select current caller latest EndDateUtc > now; DTO IsActive reflects end-date comparison; timestamps are UTC [Đối chiếu cho biến thể: Database fixture=two future subscriptions, select greatest EndDate · token actor=Member 2002 with spoofed query userId=2001 — GET /api/subscriptions/me; actorResult=query subject 2002 only] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: SubscriptionsController.GetCurrent/TryGetUserId; BillingApplicationService.GetCurrentSubscriptionAsync/ToDto. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 65. BILL-SUB-0065 — Tra cứu trạng thái gói hiện tại (`/api/subscriptions/me`) [Database fixture=UTC and unspecified DateTime storage values · token actor=anonymous] — GET /api/subscriptions/me; actorResult=401 [BILL-SUB-0065]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 65 |
| 2 | **ID/Mã kiểm thử** | BILL-SUB-0065 |
| 3 | **Tên kiểm thử** | Tra cứu trạng thái gói hiện tại (`/api/subscriptions/me`) [Database fixture=UTC and unspecified DateTime storage values · token actor=anonymous] — GET /api/subscriptions/me; actorResult=401 [BILL-SUB-0065] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Current subscription lookup' khi 'Subscription data shape × identity claim' bằng dữ liệu 'GET /api/subscriptions/me; actorResult=401'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Billing; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Database fixture=UTC and unspecified DateTime storage values; token actor=anonymous |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo subscription/payment/user/token fixtures đúng TestData; ghi snapshot SQL trước thao tác. 3) Thực hiện chính xác: GET /api/subscriptions/me; actor/service key/query/body from TestData; SQL and Payment fixtures from 02a. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Database fixture=UTC and unspecified DateTime storage values · token actor=anonymous — GET /api/subscriptions/me; actorResult=401]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: Database fixture=UTC and unspecified DateTime storage values · token actor=anonymous] Fixture: Database fixture=UTC and unspecified DateTime storage values; token actor=anonymous; case input: GET /api/subscriptions/me; actorResult=401; request data/action: GET /api/subscriptions/me; actor/service key/query/body from TestData; SQL and Payment fixtures from 02a |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 401. Đối chiếu quyền/ownership và DTO allowlist; unauthorized không ghi dữ liệu; lịch sử chỉ thuộc user yêu cầu và không chứa PAN/CVV/service key. Xác nhận external service call count và payment/outbox effects đúng theo Expected; không để lộ service key/PAN/CVV. Expected theo source/acceptance: 401; subscription data is not returned [Đối chiếu cho biến thể: Database fixture=UTC and unspecified DateTime storage values · token actor=anonymous — GET /api/subscriptions/me; actorResult=401] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: SubscriptionsController.GetCurrent/TryGetUserId; BillingApplicationService.GetCurrentSubscriptionAsync/ToDto. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 66. BILL-SUB-0066 — Tra cứu trạng thái gói hiện tại (`/api/subscriptions/me`) [Database fixture=UTC and unspecified DateTime storage values · token actor=Guest token] — GET /api/subscriptions/me; actorResult=403 [BILL-SUB-0066]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 66 |
| 2 | **ID/Mã kiểm thử** | BILL-SUB-0066 |
| 3 | **Tên kiểm thử** | Tra cứu trạng thái gói hiện tại (`/api/subscriptions/me`) [Database fixture=UTC and unspecified DateTime storage values · token actor=Guest token] — GET /api/subscriptions/me; actorResult=403 [BILL-SUB-0066] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Current subscription lookup' khi 'Subscription data shape × identity claim' bằng dữ liệu 'GET /api/subscriptions/me; actorResult=403'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Billing; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Database fixture=UTC and unspecified DateTime storage values; token actor=Guest token |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo subscription/payment/user/token fixtures đúng TestData; ghi snapshot SQL trước thao tác. 3) Thực hiện chính xác: GET /api/subscriptions/me; actor/service key/query/body from TestData; SQL and Payment fixtures from 02a. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Database fixture=UTC and unspecified DateTime storage values · token actor=Guest token — GET /api/subscriptions/me; actorResult=403]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: Database fixture=UTC and unspecified DateTime storage values · token actor=Guest token] Fixture: Database fixture=UTC and unspecified DateTime storage values; token actor=Guest token; case input: GET /api/subscriptions/me; actorResult=403; request data/action: GET /api/subscriptions/me; actor/service key/query/body from TestData; SQL and Payment fixtures from 02a |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 403. Đối chiếu quyền/ownership và DTO allowlist; unauthorized không ghi dữ liệu; lịch sử chỉ thuộc user yêu cầu và không chứa PAN/CVV/service key. Xác nhận external service call count và payment/outbox effects đúng theo Expected; không để lộ service key/PAN/CVV. Expected theo source/acceptance: 403; subscription data is not returned [Đối chiếu cho biến thể: Database fixture=UTC and unspecified DateTime storage values · token actor=Guest token — GET /api/subscriptions/me; actorResult=403] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: SubscriptionsController.GetCurrent/TryGetUserId; BillingApplicationService.GetCurrentSubscriptionAsync/ToDto. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 67. BILL-SUB-0067 — Tra cứu trạng thái gói hiện tại (`/api/subscriptions/me`) [Database fixture=UTC and unspecified DateTime storage values · token actor=authenticated token with missing NameIdentifier] — GET /api/subscriptions/me; actorResult=401 [BILL-SUB-0067]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 67 |
| 2 | **ID/Mã kiểm thử** | BILL-SUB-0067 |
| 3 | **Tên kiểm thử** | Tra cứu trạng thái gói hiện tại (`/api/subscriptions/me`) [Database fixture=UTC and unspecified DateTime storage values · token actor=authenticated token with missing NameIdentifier] — GET /api/subscriptions/me; actorResult=401 [BILL-SUB-0067] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Current subscription lookup' khi 'Subscription data shape × identity claim' bằng dữ liệu 'GET /api/subscriptions/me; actorResult=401'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Billing; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Database fixture=UTC and unspecified DateTime storage values; token actor=authenticated token with missing NameIdentifier |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo subscription/payment/user/token fixtures đúng TestData; ghi snapshot SQL trước thao tác. 3) Thực hiện chính xác: GET /api/subscriptions/me; actor/service key/query/body from TestData; SQL and Payment fixtures from 02a. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Database fixture=UTC and unspecified DateTime storage values · token actor=authenticated token with missing NameIdentifier — GET /api/subscriptions/me; actorResult=401]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: Database fixture=UTC and unspecified DateTime storage values · token actor=authenticated token with missing NameIdentifier] Fixture: Database fixture=UTC and unspecified DateTime storage values; token actor=authenticated token with missing NameIdentifier; case input: GET /api/subscriptions/me; actorResult=401; request data/action: GET /api/subscriptions/me; actor/service key/query/body from TestData; SQL and Payment fixtures from 02a |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 401. Đối chiếu quyền/ownership và DTO allowlist; unauthorized không ghi dữ liệu; lịch sử chỉ thuộc user yêu cầu và không chứa PAN/CVV/service key. Xác nhận external service call count và payment/outbox effects đúng theo Expected; không để lộ service key/PAN/CVV. Expected theo source/acceptance: 401; subscription data is not returned [Đối chiếu cho biến thể: Database fixture=UTC and unspecified DateTime storage values · token actor=authenticated token with missing NameIdentifier — GET /api/subscriptions/me; actorResult=401] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: SubscriptionsController.GetCurrent/TryGetUserId; BillingApplicationService.GetCurrentSubscriptionAsync/ToDto. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 68. BILL-SUB-0068 — Tra cứu trạng thái gói hiện tại (`/api/subscriptions/me`) [Database fixture=UTC and unspecified DateTime storage values · token actor=authenticated token with nonnumeric subject] — GET /api/subscriptions/me; actorResult=401 [BILL-SUB-0068]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 68 |
| 2 | **ID/Mã kiểm thử** | BILL-SUB-0068 |
| 3 | **Tên kiểm thử** | Tra cứu trạng thái gói hiện tại (`/api/subscriptions/me`) [Database fixture=UTC and unspecified DateTime storage values · token actor=authenticated token with nonnumeric subject] — GET /api/subscriptions/me; actorResult=401 [BILL-SUB-0068] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Current subscription lookup' khi 'Subscription data shape × identity claim' bằng dữ liệu 'GET /api/subscriptions/me; actorResult=401'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Billing; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Database fixture=UTC and unspecified DateTime storage values; token actor=authenticated token with nonnumeric subject |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo subscription/payment/user/token fixtures đúng TestData; ghi snapshot SQL trước thao tác. 3) Thực hiện chính xác: GET /api/subscriptions/me; actor/service key/query/body from TestData; SQL and Payment fixtures from 02a. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Database fixture=UTC and unspecified DateTime storage values · token actor=authenticated token with nonnumeric subject — GET /api/subscriptions/me; actorResult=401]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: Database fixture=UTC and unspecified DateTime storage values · token actor=authenticated token with nonnumeric subject] Fixture: Database fixture=UTC and unspecified DateTime storage values; token actor=authenticated token with nonnumeric subject; case input: GET /api/subscriptions/me; actorResult=401; request data/action: GET /api/subscriptions/me; actor/service key/query/body from TestData; SQL and Payment fixtures from 02a |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 401. Đối chiếu quyền/ownership và DTO allowlist; unauthorized không ghi dữ liệu; lịch sử chỉ thuộc user yêu cầu và không chứa PAN/CVV/service key. Xác nhận external service call count và payment/outbox effects đúng theo Expected; không để lộ service key/PAN/CVV. Expected theo source/acceptance: 401; subscription data is not returned [Đối chiếu cho biến thể: Database fixture=UTC and unspecified DateTime storage values · token actor=authenticated token with nonnumeric subject — GET /api/subscriptions/me; actorResult=401] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: SubscriptionsController.GetCurrent/TryGetUserId; BillingApplicationService.GetCurrentSubscriptionAsync/ToDto. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 69. BILL-SUB-0069 — Tra cứu trạng thái gói hiện tại (`/api/subscriptions/me`) [Database fixture=UTC and unspecified DateTime storage values · token actor=Member 2001] — GET /api/subscriptions/me; actorResult=query subject 2001 only [BILL-SUB-0069]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 69 |
| 2 | **ID/Mã kiểm thử** | BILL-SUB-0069 |
| 3 | **Tên kiểm thử** | Tra cứu trạng thái gói hiện tại (`/api/subscriptions/me`) [Database fixture=UTC and unspecified DateTime storage values · token actor=Member 2001] — GET /api/subscriptions/me; actorResult=query subject 2001 only [BILL-SUB-0069] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Current subscription lookup' khi 'Subscription data shape × identity claim' bằng dữ liệu 'GET /api/subscriptions/me; actorResult=query subject 2001 only'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Billing; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Database fixture=UTC and unspecified DateTime storage values; token actor=Member 2001 |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo subscription/payment/user/token fixtures đúng TestData; ghi snapshot SQL trước thao tác. 3) Thực hiện chính xác: GET /api/subscriptions/me; actor/service key/query/body from TestData; SQL and Payment fixtures from 02a. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Database fixture=UTC and unspecified DateTime storage values · token actor=Member 2001 — GET /api/subscriptions/me; actorResult=query subject 2001 only]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: Database fixture=UTC and unspecified DateTime storage values · token actor=Member 2001] Fixture: Database fixture=UTC and unspecified DateTime storage values; token actor=Member 2001; case input: GET /api/subscriptions/me; actorResult=query subject 2001 only; request data/action: GET /api/subscriptions/me; actor/service key/query/body from TestData; SQL and Payment fixtures from 02a |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 200. Đối chiếu quyền/ownership và DTO allowlist; unauthorized không ghi dữ liệu; lịch sử chỉ thuộc user yêu cầu và không chứa PAN/CVV/service key. Xác nhận external service call count và payment/outbox effects đúng theo Expected; không để lộ service key/PAN/CVV. Expected theo source/acceptance: 200; select current caller latest EndDateUtc > now; DTO IsActive reflects end-date comparison; timestamps are UTC [Đối chiếu cho biến thể: Database fixture=UTC and unspecified DateTime storage values · token actor=Member 2001 — GET /api/subscriptions/me; actorResult=query subject 2001 only] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: SubscriptionsController.GetCurrent/TryGetUserId; BillingApplicationService.GetCurrentSubscriptionAsync/ToDto. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 70. BILL-SUB-0070 — Tra cứu trạng thái gói hiện tại (`/api/subscriptions/me`) [Database fixture=UTC and unspecified DateTime storage values · token actor=Chef 3001] — GET /api/subscriptions/me; actorResult=query subject 3001 only [BILL-SUB-0070]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 70 |
| 2 | **ID/Mã kiểm thử** | BILL-SUB-0070 |
| 3 | **Tên kiểm thử** | Tra cứu trạng thái gói hiện tại (`/api/subscriptions/me`) [Database fixture=UTC and unspecified DateTime storage values · token actor=Chef 3001] — GET /api/subscriptions/me; actorResult=query subject 3001 only [BILL-SUB-0070] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Current subscription lookup' khi 'Subscription data shape × identity claim' bằng dữ liệu 'GET /api/subscriptions/me; actorResult=query subject 3001 only'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Billing; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Database fixture=UTC and unspecified DateTime storage values; token actor=Chef 3001 |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo subscription/payment/user/token fixtures đúng TestData; ghi snapshot SQL trước thao tác. 3) Thực hiện chính xác: GET /api/subscriptions/me; actor/service key/query/body from TestData; SQL and Payment fixtures from 02a. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Database fixture=UTC and unspecified DateTime storage values · token actor=Chef 3001 — GET /api/subscriptions/me; actorResult=query subject 3001 only]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: Database fixture=UTC and unspecified DateTime storage values · token actor=Chef 3001] Fixture: Database fixture=UTC and unspecified DateTime storage values; token actor=Chef 3001; case input: GET /api/subscriptions/me; actorResult=query subject 3001 only; request data/action: GET /api/subscriptions/me; actor/service key/query/body from TestData; SQL and Payment fixtures from 02a |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 200. Đối chiếu quyền/ownership và DTO allowlist; unauthorized không ghi dữ liệu; lịch sử chỉ thuộc user yêu cầu và không chứa PAN/CVV/service key. Xác nhận external service call count và payment/outbox effects đúng theo Expected; không để lộ service key/PAN/CVV. Expected theo source/acceptance: 200; select current caller latest EndDateUtc > now; DTO IsActive reflects end-date comparison; timestamps are UTC [Đối chiếu cho biến thể: Database fixture=UTC and unspecified DateTime storage values · token actor=Chef 3001 — GET /api/subscriptions/me; actorResult=query subject 3001 only] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: SubscriptionsController.GetCurrent/TryGetUserId; BillingApplicationService.GetCurrentSubscriptionAsync/ToDto. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 71. BILL-SUB-0071 — Tra cứu trạng thái gói hiện tại (`/api/subscriptions/me`) [Database fixture=UTC and unspecified DateTime storage values · token actor=Admin 9001] — GET /api/subscriptions/me; actorResult=query subject 9001 only [BILL-SUB-0071]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 71 |
| 2 | **ID/Mã kiểm thử** | BILL-SUB-0071 |
| 3 | **Tên kiểm thử** | Tra cứu trạng thái gói hiện tại (`/api/subscriptions/me`) [Database fixture=UTC and unspecified DateTime storage values · token actor=Admin 9001] — GET /api/subscriptions/me; actorResult=query subject 9001 only [BILL-SUB-0071] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Current subscription lookup' khi 'Subscription data shape × identity claim' bằng dữ liệu 'GET /api/subscriptions/me; actorResult=query subject 9001 only'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Billing; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Database fixture=UTC and unspecified DateTime storage values; token actor=Admin 9001 |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo subscription/payment/user/token fixtures đúng TestData; ghi snapshot SQL trước thao tác. 3) Thực hiện chính xác: GET /api/subscriptions/me; actor/service key/query/body from TestData; SQL and Payment fixtures from 02a. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Database fixture=UTC and unspecified DateTime storage values · token actor=Admin 9001 — GET /api/subscriptions/me; actorResult=query subject 9001 only]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: Database fixture=UTC and unspecified DateTime storage values · token actor=Admin 9001] Fixture: Database fixture=UTC and unspecified DateTime storage values; token actor=Admin 9001; case input: GET /api/subscriptions/me; actorResult=query subject 9001 only; request data/action: GET /api/subscriptions/me; actor/service key/query/body from TestData; SQL and Payment fixtures from 02a |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 200. Đối chiếu quyền/ownership và DTO allowlist; unauthorized không ghi dữ liệu; lịch sử chỉ thuộc user yêu cầu và không chứa PAN/CVV/service key. Xác nhận external service call count và payment/outbox effects đúng theo Expected; không để lộ service key/PAN/CVV. Expected theo source/acceptance: 200; select current caller latest EndDateUtc > now; DTO IsActive reflects end-date comparison; timestamps are UTC [Đối chiếu cho biến thể: Database fixture=UTC and unspecified DateTime storage values · token actor=Admin 9001 — GET /api/subscriptions/me; actorResult=query subject 9001 only] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: SubscriptionsController.GetCurrent/TryGetUserId; BillingApplicationService.GetCurrentSubscriptionAsync/ToDto. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 72. BILL-SUB-0072 — Tra cứu trạng thái gói hiện tại (`/api/subscriptions/me`) [Database fixture=UTC and unspecified DateTime storage values · token actor=Member 2002 with spoofed query userId=2001] — GET /api/subscriptions/me; actorResult=query subject 2002 only [BILL-SUB-0072]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 72 |
| 2 | **ID/Mã kiểm thử** | BILL-SUB-0072 |
| 3 | **Tên kiểm thử** | Tra cứu trạng thái gói hiện tại (`/api/subscriptions/me`) [Database fixture=UTC and unspecified DateTime storage values · token actor=Member 2002 with spoofed query userId=2001] — GET /api/subscriptions/me; actorResult=query subject 2002 only [BILL-SUB-0072] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Current subscription lookup' khi 'Subscription data shape × identity claim' bằng dữ liệu 'GET /api/subscriptions/me; actorResult=query subject 2002 only'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Billing; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Database fixture=UTC and unspecified DateTime storage values; token actor=Member 2002 with spoofed query userId=2001 |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo subscription/payment/user/token fixtures đúng TestData; ghi snapshot SQL trước thao tác. 3) Thực hiện chính xác: GET /api/subscriptions/me; actor/service key/query/body from TestData; SQL and Payment fixtures from 02a. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Database fixture=UTC and unspecified DateTime storage values · token actor=Member 2002 with spoofed query userId=2001 — GET /api/subscriptions/me; actorResult=query subject 2002 only]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: Database fixture=UTC and unspecified DateTime storage values · token actor=Member 2002 with spoofed query userId=2001] Fixture: Database fixture=UTC and unspecified DateTime storage values; token actor=Member 2002 with spoofed query userId=2001; case input: GET /api/subscriptions/me; actorResult=query subject 2002 only; request data/action: GET /api/subscriptions/me; actor/service key/query/body from TestData; SQL and Payment fixtures from 02a |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 200. Đối chiếu quyền/ownership và DTO allowlist; unauthorized không ghi dữ liệu; lịch sử chỉ thuộc user yêu cầu và không chứa PAN/CVV/service key. Xác nhận external service call count và payment/outbox effects đúng theo Expected; không để lộ service key/PAN/CVV. Expected theo source/acceptance: 200; select current caller latest EndDateUtc > now; DTO IsActive reflects end-date comparison; timestamps are UTC [Đối chiếu cho biến thể: Database fixture=UTC and unspecified DateTime storage values · token actor=Member 2002 with spoofed query userId=2001 — GET /api/subscriptions/me; actorResult=query subject 2002 only] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: SubscriptionsController.GetCurrent/TryGetUserId; BillingApplicationService.GetCurrentSubscriptionAsync/ToDto. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 73. BILL-SUB-0073 — Tra cứu trạng thái gói hiện tại (`/api/subscriptions/me`) [Database fixture=many mixed users/statuses/dates · token actor=anonymous] — GET /api/subscriptions/me; actorResult=401 [BILL-SUB-0073]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 73 |
| 2 | **ID/Mã kiểm thử** | BILL-SUB-0073 |
| 3 | **Tên kiểm thử** | Tra cứu trạng thái gói hiện tại (`/api/subscriptions/me`) [Database fixture=many mixed users/statuses/dates · token actor=anonymous] — GET /api/subscriptions/me; actorResult=401 [BILL-SUB-0073] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Current subscription lookup' khi 'Subscription data shape × identity claim' bằng dữ liệu 'GET /api/subscriptions/me; actorResult=401'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Billing; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Database fixture=many mixed users/statuses/dates; token actor=anonymous |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo subscription/payment/user/token fixtures đúng TestData; ghi snapshot SQL trước thao tác. 3) Thực hiện chính xác: GET /api/subscriptions/me; actor/service key/query/body from TestData; SQL and Payment fixtures from 02a. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Database fixture=many mixed users/statuses/dates · token actor=anonymous — GET /api/subscriptions/me; actorResult=401]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: Database fixture=many mixed users/statuses/dates · token actor=anonymous] Fixture: Database fixture=many mixed users/statuses/dates; token actor=anonymous; case input: GET /api/subscriptions/me; actorResult=401; request data/action: GET /api/subscriptions/me; actor/service key/query/body from TestData; SQL and Payment fixtures from 02a |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 401. Đối chiếu quyền/ownership và DTO allowlist; unauthorized không ghi dữ liệu; lịch sử chỉ thuộc user yêu cầu và không chứa PAN/CVV/service key. Xác nhận external service call count và payment/outbox effects đúng theo Expected; không để lộ service key/PAN/CVV. Expected theo source/acceptance: 401; subscription data is not returned [Đối chiếu cho biến thể: Database fixture=many mixed users/statuses/dates · token actor=anonymous — GET /api/subscriptions/me; actorResult=401] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: SubscriptionsController.GetCurrent/TryGetUserId; BillingApplicationService.GetCurrentSubscriptionAsync/ToDto. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 74. BILL-SUB-0074 — Tra cứu trạng thái gói hiện tại (`/api/subscriptions/me`) [Database fixture=many mixed users/statuses/dates · token actor=Guest token] — GET /api/subscriptions/me; actorResult=403 [BILL-SUB-0074]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 74 |
| 2 | **ID/Mã kiểm thử** | BILL-SUB-0074 |
| 3 | **Tên kiểm thử** | Tra cứu trạng thái gói hiện tại (`/api/subscriptions/me`) [Database fixture=many mixed users/statuses/dates · token actor=Guest token] — GET /api/subscriptions/me; actorResult=403 [BILL-SUB-0074] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Current subscription lookup' khi 'Subscription data shape × identity claim' bằng dữ liệu 'GET /api/subscriptions/me; actorResult=403'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Billing; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Database fixture=many mixed users/statuses/dates; token actor=Guest token |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo subscription/payment/user/token fixtures đúng TestData; ghi snapshot SQL trước thao tác. 3) Thực hiện chính xác: GET /api/subscriptions/me; actor/service key/query/body from TestData; SQL and Payment fixtures from 02a. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Database fixture=many mixed users/statuses/dates · token actor=Guest token — GET /api/subscriptions/me; actorResult=403]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: Database fixture=many mixed users/statuses/dates · token actor=Guest token] Fixture: Database fixture=many mixed users/statuses/dates; token actor=Guest token; case input: GET /api/subscriptions/me; actorResult=403; request data/action: GET /api/subscriptions/me; actor/service key/query/body from TestData; SQL and Payment fixtures from 02a |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 403. Đối chiếu quyền/ownership và DTO allowlist; unauthorized không ghi dữ liệu; lịch sử chỉ thuộc user yêu cầu và không chứa PAN/CVV/service key. Xác nhận external service call count và payment/outbox effects đúng theo Expected; không để lộ service key/PAN/CVV. Expected theo source/acceptance: 403; subscription data is not returned [Đối chiếu cho biến thể: Database fixture=many mixed users/statuses/dates · token actor=Guest token — GET /api/subscriptions/me; actorResult=403] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: SubscriptionsController.GetCurrent/TryGetUserId; BillingApplicationService.GetCurrentSubscriptionAsync/ToDto. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 75. BILL-SUB-0075 — Tra cứu trạng thái gói hiện tại (`/api/subscriptions/me`) [Database fixture=many mixed users/statuses/dates · token actor=authenticated token with missing NameIdentifier] — GET /api/subscriptions/me; actorResult=401 [BILL-SUB-0075]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 75 |
| 2 | **ID/Mã kiểm thử** | BILL-SUB-0075 |
| 3 | **Tên kiểm thử** | Tra cứu trạng thái gói hiện tại (`/api/subscriptions/me`) [Database fixture=many mixed users/statuses/dates · token actor=authenticated token with missing NameIdentifier] — GET /api/subscriptions/me; actorResult=401 [BILL-SUB-0075] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Current subscription lookup' khi 'Subscription data shape × identity claim' bằng dữ liệu 'GET /api/subscriptions/me; actorResult=401'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Billing; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Database fixture=many mixed users/statuses/dates; token actor=authenticated token with missing NameIdentifier |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo subscription/payment/user/token fixtures đúng TestData; ghi snapshot SQL trước thao tác. 3) Thực hiện chính xác: GET /api/subscriptions/me; actor/service key/query/body from TestData; SQL and Payment fixtures from 02a. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Database fixture=many mixed users/statuses/dates · token actor=authenticated token with missing NameIdentifier — GET /api/subscriptions/me; actorResult=401]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: Database fixture=many mixed users/statuses/dates · token actor=authenticated token with missing NameIdentifier] Fixture: Database fixture=many mixed users/statuses/dates; token actor=authenticated token with missing NameIdentifier; case input: GET /api/subscriptions/me; actorResult=401; request data/action: GET /api/subscriptions/me; actor/service key/query/body from TestData; SQL and Payment fixtures from 02a |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 401. Đối chiếu quyền/ownership và DTO allowlist; unauthorized không ghi dữ liệu; lịch sử chỉ thuộc user yêu cầu và không chứa PAN/CVV/service key. Xác nhận external service call count và payment/outbox effects đúng theo Expected; không để lộ service key/PAN/CVV. Expected theo source/acceptance: 401; subscription data is not returned [Đối chiếu cho biến thể: Database fixture=many mixed users/statuses/dates · token actor=authenticated token with missing NameIdentifier — GET /api/subscriptions/me; actorResult=401] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: SubscriptionsController.GetCurrent/TryGetUserId; BillingApplicationService.GetCurrentSubscriptionAsync/ToDto. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 76. BILL-SUB-0076 — Tra cứu trạng thái gói hiện tại (`/api/subscriptions/me`) [Database fixture=many mixed users/statuses/dates · token actor=authenticated token with nonnumeric subject] — GET /api/subscriptions/me; actorResult=401 [BILL-SUB-0076]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 76 |
| 2 | **ID/Mã kiểm thử** | BILL-SUB-0076 |
| 3 | **Tên kiểm thử** | Tra cứu trạng thái gói hiện tại (`/api/subscriptions/me`) [Database fixture=many mixed users/statuses/dates · token actor=authenticated token with nonnumeric subject] — GET /api/subscriptions/me; actorResult=401 [BILL-SUB-0076] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Current subscription lookup' khi 'Subscription data shape × identity claim' bằng dữ liệu 'GET /api/subscriptions/me; actorResult=401'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Billing; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Database fixture=many mixed users/statuses/dates; token actor=authenticated token with nonnumeric subject |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo subscription/payment/user/token fixtures đúng TestData; ghi snapshot SQL trước thao tác. 3) Thực hiện chính xác: GET /api/subscriptions/me; actor/service key/query/body from TestData; SQL and Payment fixtures from 02a. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Database fixture=many mixed users/statuses/dates · token actor=authenticated token with nonnumeric subject — GET /api/subscriptions/me; actorResult=401]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: Database fixture=many mixed users/statuses/dates · token actor=authenticated token with nonnumeric subject] Fixture: Database fixture=many mixed users/statuses/dates; token actor=authenticated token with nonnumeric subject; case input: GET /api/subscriptions/me; actorResult=401; request data/action: GET /api/subscriptions/me; actor/service key/query/body from TestData; SQL and Payment fixtures from 02a |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 401. Đối chiếu quyền/ownership và DTO allowlist; unauthorized không ghi dữ liệu; lịch sử chỉ thuộc user yêu cầu và không chứa PAN/CVV/service key. Xác nhận external service call count và payment/outbox effects đúng theo Expected; không để lộ service key/PAN/CVV. Expected theo source/acceptance: 401; subscription data is not returned [Đối chiếu cho biến thể: Database fixture=many mixed users/statuses/dates · token actor=authenticated token with nonnumeric subject — GET /api/subscriptions/me; actorResult=401] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: SubscriptionsController.GetCurrent/TryGetUserId; BillingApplicationService.GetCurrentSubscriptionAsync/ToDto. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 77. BILL-SUB-0077 — Tra cứu trạng thái gói hiện tại (`/api/subscriptions/me`) [Database fixture=many mixed users/statuses/dates · token actor=Member 2001] — GET /api/subscriptions/me; actorResult=query subject 2001 only [BILL-SUB-0077]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 77 |
| 2 | **ID/Mã kiểm thử** | BILL-SUB-0077 |
| 3 | **Tên kiểm thử** | Tra cứu trạng thái gói hiện tại (`/api/subscriptions/me`) [Database fixture=many mixed users/statuses/dates · token actor=Member 2001] — GET /api/subscriptions/me; actorResult=query subject 2001 only [BILL-SUB-0077] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Current subscription lookup' khi 'Subscription data shape × identity claim' bằng dữ liệu 'GET /api/subscriptions/me; actorResult=query subject 2001 only'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Billing; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Database fixture=many mixed users/statuses/dates; token actor=Member 2001 |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo subscription/payment/user/token fixtures đúng TestData; ghi snapshot SQL trước thao tác. 3) Thực hiện chính xác: GET /api/subscriptions/me; actor/service key/query/body from TestData; SQL and Payment fixtures from 02a. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Database fixture=many mixed users/statuses/dates · token actor=Member 2001 — GET /api/subscriptions/me; actorResult=query subject 2001 only]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: Database fixture=many mixed users/statuses/dates · token actor=Member 2001] Fixture: Database fixture=many mixed users/statuses/dates; token actor=Member 2001; case input: GET /api/subscriptions/me; actorResult=query subject 2001 only; request data/action: GET /api/subscriptions/me; actor/service key/query/body from TestData; SQL and Payment fixtures from 02a |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 200. Đối chiếu quyền/ownership và DTO allowlist; unauthorized không ghi dữ liệu; lịch sử chỉ thuộc user yêu cầu và không chứa PAN/CVV/service key. Xác nhận external service call count và payment/outbox effects đúng theo Expected; không để lộ service key/PAN/CVV. Expected theo source/acceptance: 200; select current caller latest EndDateUtc > now; DTO IsActive reflects end-date comparison; timestamps are UTC [Đối chiếu cho biến thể: Database fixture=many mixed users/statuses/dates · token actor=Member 2001 — GET /api/subscriptions/me; actorResult=query subject 2001 only] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: SubscriptionsController.GetCurrent/TryGetUserId; BillingApplicationService.GetCurrentSubscriptionAsync/ToDto. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 78. BILL-SUB-0078 — Tra cứu trạng thái gói hiện tại (`/api/subscriptions/me`) [Database fixture=many mixed users/statuses/dates · token actor=Chef 3001] — GET /api/subscriptions/me; actorResult=query subject 3001 only [BILL-SUB-0078]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 78 |
| 2 | **ID/Mã kiểm thử** | BILL-SUB-0078 |
| 3 | **Tên kiểm thử** | Tra cứu trạng thái gói hiện tại (`/api/subscriptions/me`) [Database fixture=many mixed users/statuses/dates · token actor=Chef 3001] — GET /api/subscriptions/me; actorResult=query subject 3001 only [BILL-SUB-0078] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Current subscription lookup' khi 'Subscription data shape × identity claim' bằng dữ liệu 'GET /api/subscriptions/me; actorResult=query subject 3001 only'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Billing; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Database fixture=many mixed users/statuses/dates; token actor=Chef 3001 |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo subscription/payment/user/token fixtures đúng TestData; ghi snapshot SQL trước thao tác. 3) Thực hiện chính xác: GET /api/subscriptions/me; actor/service key/query/body from TestData; SQL and Payment fixtures from 02a. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Database fixture=many mixed users/statuses/dates · token actor=Chef 3001 — GET /api/subscriptions/me; actorResult=query subject 3001 only]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: Database fixture=many mixed users/statuses/dates · token actor=Chef 3001] Fixture: Database fixture=many mixed users/statuses/dates; token actor=Chef 3001; case input: GET /api/subscriptions/me; actorResult=query subject 3001 only; request data/action: GET /api/subscriptions/me; actor/service key/query/body from TestData; SQL and Payment fixtures from 02a |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 200. Đối chiếu quyền/ownership và DTO allowlist; unauthorized không ghi dữ liệu; lịch sử chỉ thuộc user yêu cầu và không chứa PAN/CVV/service key. Xác nhận external service call count và payment/outbox effects đúng theo Expected; không để lộ service key/PAN/CVV. Expected theo source/acceptance: 200; select current caller latest EndDateUtc > now; DTO IsActive reflects end-date comparison; timestamps are UTC [Đối chiếu cho biến thể: Database fixture=many mixed users/statuses/dates · token actor=Chef 3001 — GET /api/subscriptions/me; actorResult=query subject 3001 only] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: SubscriptionsController.GetCurrent/TryGetUserId; BillingApplicationService.GetCurrentSubscriptionAsync/ToDto. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 79. BILL-SUB-0079 — Tra cứu trạng thái gói hiện tại (`/api/subscriptions/me`) [Database fixture=many mixed users/statuses/dates · token actor=Admin 9001] — GET /api/subscriptions/me; actorResult=query subject 9001 only [BILL-SUB-0079]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 79 |
| 2 | **ID/Mã kiểm thử** | BILL-SUB-0079 |
| 3 | **Tên kiểm thử** | Tra cứu trạng thái gói hiện tại (`/api/subscriptions/me`) [Database fixture=many mixed users/statuses/dates · token actor=Admin 9001] — GET /api/subscriptions/me; actorResult=query subject 9001 only [BILL-SUB-0079] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Current subscription lookup' khi 'Subscription data shape × identity claim' bằng dữ liệu 'GET /api/subscriptions/me; actorResult=query subject 9001 only'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Billing; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Database fixture=many mixed users/statuses/dates; token actor=Admin 9001 |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo subscription/payment/user/token fixtures đúng TestData; ghi snapshot SQL trước thao tác. 3) Thực hiện chính xác: GET /api/subscriptions/me; actor/service key/query/body from TestData; SQL and Payment fixtures from 02a. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Database fixture=many mixed users/statuses/dates · token actor=Admin 9001 — GET /api/subscriptions/me; actorResult=query subject 9001 only]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: Database fixture=many mixed users/statuses/dates · token actor=Admin 9001] Fixture: Database fixture=many mixed users/statuses/dates; token actor=Admin 9001; case input: GET /api/subscriptions/me; actorResult=query subject 9001 only; request data/action: GET /api/subscriptions/me; actor/service key/query/body from TestData; SQL and Payment fixtures from 02a |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 200. Đối chiếu quyền/ownership và DTO allowlist; unauthorized không ghi dữ liệu; lịch sử chỉ thuộc user yêu cầu và không chứa PAN/CVV/service key. Xác nhận external service call count và payment/outbox effects đúng theo Expected; không để lộ service key/PAN/CVV. Expected theo source/acceptance: 200; select current caller latest EndDateUtc > now; DTO IsActive reflects end-date comparison; timestamps are UTC [Đối chiếu cho biến thể: Database fixture=many mixed users/statuses/dates · token actor=Admin 9001 — GET /api/subscriptions/me; actorResult=query subject 9001 only] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: SubscriptionsController.GetCurrent/TryGetUserId; BillingApplicationService.GetCurrentSubscriptionAsync/ToDto. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 80. BILL-SUB-0080 — Tra cứu trạng thái gói hiện tại (`/api/subscriptions/me`) [Database fixture=many mixed users/statuses/dates · token actor=Member 2002 with spoofed query userId=2001] — GET /api/subscriptions/me; actorResult=query subject 2002 only [BILL-SUB-0080]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 80 |
| 2 | **ID/Mã kiểm thử** | BILL-SUB-0080 |
| 3 | **Tên kiểm thử** | Tra cứu trạng thái gói hiện tại (`/api/subscriptions/me`) [Database fixture=many mixed users/statuses/dates · token actor=Member 2002 with spoofed query userId=2001] — GET /api/subscriptions/me; actorResult=query subject 2002 only [BILL-SUB-0080] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Current subscription lookup' khi 'Subscription data shape × identity claim' bằng dữ liệu 'GET /api/subscriptions/me; actorResult=query subject 2002 only'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Billing; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Database fixture=many mixed users/statuses/dates; token actor=Member 2002 with spoofed query userId=2001 |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo subscription/payment/user/token fixtures đúng TestData; ghi snapshot SQL trước thao tác. 3) Thực hiện chính xác: GET /api/subscriptions/me; actor/service key/query/body from TestData; SQL and Payment fixtures from 02a. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Database fixture=many mixed users/statuses/dates · token actor=Member 2002 with spoofed query userId=2001 — GET /api/subscriptions/me; actorResult=query subject 2002 only]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: Database fixture=many mixed users/statuses/dates · token actor=Member 2002 with spoofed query userId=2001] Fixture: Database fixture=many mixed users/statuses/dates; token actor=Member 2002 with spoofed query userId=2001; case input: GET /api/subscriptions/me; actorResult=query subject 2002 only; request data/action: GET /api/subscriptions/me; actor/service key/query/body from TestData; SQL and Payment fixtures from 02a |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 200. Đối chiếu quyền/ownership và DTO allowlist; unauthorized không ghi dữ liệu; lịch sử chỉ thuộc user yêu cầu và không chứa PAN/CVV/service key. Xác nhận external service call count và payment/outbox effects đúng theo Expected; không để lộ service key/PAN/CVV. Expected theo source/acceptance: 200; select current caller latest EndDateUtc > now; DTO IsActive reflects end-date comparison; timestamps are UTC [Đối chiếu cho biến thể: Database fixture=many mixed users/statuses/dates · token actor=Member 2002 with spoofed query userId=2001 — GET /api/subscriptions/me; actorResult=query subject 2002 only] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: SubscriptionsController.GetCurrent/TryGetUserId; BillingApplicationService.GetCurrentSubscriptionAsync/ToDto. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |
