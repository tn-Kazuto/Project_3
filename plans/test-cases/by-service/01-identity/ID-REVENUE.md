# ID-REVENUE — Báo cáo doanh thu

- **Service / Thư mục:** `01-identity` — Identity - Auth - Users (backend)
- **Mã nguồn đối chiếu:** `backend/`
- **Tổng số test case:** **70** (`Critical`: 0 · `Major`: 70 · `Minor`: 0)
- **Trạng thái thực thi:** Tất cả `Untested` — giữ trống `Kết quả thực tế`, `Người thực hiện`, `Ngày thực hiện` cho đến khi QA thực thi trên bản build mục tiêu.

## Danh sách nhanh

| STT | ID/Mã kiểm thử | Tên kiểm thử | Mức độ ưu tiên | Đánh giá |
|---:|---|---|---|---|
| 1 | `ID-REVENUE-0001` | Báo cáo chia sẻ doanh thu 10/90 [Ledger fixture=empty-ledger · identity fixture=ADMIN] — endpoint=admin-revenue; dataset=empty-ledger [ID-REVENUE-0001] | Major | Untested |
| 2 | `ID-REVENUE-0002` | Báo cáo chia sẻ doanh thu 10/90 [Ledger fixture=empty-ledger · identity fixture=CHEF] — endpoint=admin-revenue; dataset=empty-ledger [ID-REVENUE-0002] | Major | Untested |
| 3 | `ID-REVENUE-0003` | Báo cáo chia sẻ doanh thu 10/90 [Ledger fixture=empty-ledger · identity fixture=MEMBER] — endpoint=admin-revenue; dataset=empty-ledger [ID-REVENUE-0003] | Major | Untested |
| 4 | `ID-REVENUE-0004` | Báo cáo chia sẻ doanh thu 10/90 [Ledger fixture=empty-ledger · identity fixture=GUEST] — endpoint=admin-revenue; dataset=empty-ledger [ID-REVENUE-0004] | Major | Untested |
| 5 | `ID-REVENUE-0005` | Báo cáo chia sẻ doanh thu 10/90 [Ledger fixture=empty-ledger · identity fixture=anonymous] — endpoint=admin-revenue; dataset=empty-ledger [ID-REVENUE-0005] | Major | Untested |
| 6 | `ID-REVENUE-0006` | Báo cáo chia sẻ doanh thu 10/90 [Ledger fixture=empty-ledger · identity fixture=ADMIN] — endpoint=chef-revenue; dataset=empty-ledger [ID-REVENUE-0006] | Major | Untested |
| 7 | `ID-REVENUE-0007` | Báo cáo chia sẻ doanh thu 10/90 [Ledger fixture=empty-ledger · identity fixture=CHEF] — endpoint=chef-revenue; dataset=empty-ledger [ID-REVENUE-0007] | Major | Untested |
| 8 | `ID-REVENUE-0008` | Báo cáo chia sẻ doanh thu 10/90 [Ledger fixture=empty-ledger · identity fixture=MEMBER] — endpoint=chef-revenue; dataset=empty-ledger [ID-REVENUE-0008] | Major | Untested |
| 9 | `ID-REVENUE-0009` | Báo cáo chia sẻ doanh thu 10/90 [Ledger fixture=empty-ledger · identity fixture=GUEST] — endpoint=chef-revenue; dataset=empty-ledger [ID-REVENUE-0009] | Major | Untested |
| 10 | `ID-REVENUE-0010` | Báo cáo chia sẻ doanh thu 10/90 [Ledger fixture=empty-ledger · identity fixture=anonymous] — endpoint=chef-revenue; dataset=empty-ledger [ID-REVENUE-0010] | Major | Untested |
| 11 | `ID-REVENUE-0011` | Báo cáo chia sẻ doanh thu 10/90 [Ledger fixture=monthly-only · identity fixture=ADMIN] — endpoint=admin-revenue; dataset=monthly-only [ID-REVENUE-0011] | Major | Untested |
| 12 | `ID-REVENUE-0012` | Báo cáo chia sẻ doanh thu 10/90 [Ledger fixture=monthly-only · identity fixture=CHEF] — endpoint=admin-revenue; dataset=monthly-only [ID-REVENUE-0012] | Major | Untested |
| 13 | `ID-REVENUE-0013` | Báo cáo chia sẻ doanh thu 10/90 [Ledger fixture=monthly-only · identity fixture=MEMBER] — endpoint=admin-revenue; dataset=monthly-only [ID-REVENUE-0013] | Major | Untested |
| 14 | `ID-REVENUE-0014` | Báo cáo chia sẻ doanh thu 10/90 [Ledger fixture=monthly-only · identity fixture=GUEST] — endpoint=admin-revenue; dataset=monthly-only [ID-REVENUE-0014] | Major | Untested |
| 15 | `ID-REVENUE-0015` | Báo cáo chia sẻ doanh thu 10/90 [Ledger fixture=monthly-only · identity fixture=anonymous] — endpoint=admin-revenue; dataset=monthly-only [ID-REVENUE-0015] | Major | Untested |
| 16 | `ID-REVENUE-0016` | Báo cáo chia sẻ doanh thu 10/90 [Ledger fixture=monthly-only · identity fixture=ADMIN] — endpoint=chef-revenue; dataset=monthly-only [ID-REVENUE-0016] | Major | Untested |
| 17 | `ID-REVENUE-0017` | Báo cáo chia sẻ doanh thu 10/90 [Ledger fixture=monthly-only · identity fixture=CHEF] — endpoint=chef-revenue; dataset=monthly-only [ID-REVENUE-0017] | Major | Untested |
| 18 | `ID-REVENUE-0018` | Báo cáo chia sẻ doanh thu 10/90 [Ledger fixture=monthly-only · identity fixture=MEMBER] — endpoint=chef-revenue; dataset=monthly-only [ID-REVENUE-0018] | Major | Untested |
| 19 | `ID-REVENUE-0019` | Báo cáo chia sẻ doanh thu 10/90 [Ledger fixture=monthly-only · identity fixture=GUEST] — endpoint=chef-revenue; dataset=monthly-only [ID-REVENUE-0019] | Major | Untested |
| 20 | `ID-REVENUE-0020` | Báo cáo chia sẻ doanh thu 10/90 [Ledger fixture=monthly-only · identity fixture=anonymous] — endpoint=chef-revenue; dataset=monthly-only [ID-REVENUE-0020] | Major | Untested |
| 21 | `ID-REVENUE-0021` | Báo cáo chia sẻ doanh thu 10/90 [Ledger fixture=yearly-only · identity fixture=ADMIN] — endpoint=admin-revenue; dataset=yearly-only [ID-REVENUE-0021] | Major | Untested |
| 22 | `ID-REVENUE-0022` | Báo cáo chia sẻ doanh thu 10/90 [Ledger fixture=yearly-only · identity fixture=CHEF] — endpoint=admin-revenue; dataset=yearly-only [ID-REVENUE-0022] | Major | Untested |
| 23 | `ID-REVENUE-0023` | Báo cáo chia sẻ doanh thu 10/90 [Ledger fixture=yearly-only · identity fixture=MEMBER] — endpoint=admin-revenue; dataset=yearly-only [ID-REVENUE-0023] | Major | Untested |
| 24 | `ID-REVENUE-0024` | Báo cáo chia sẻ doanh thu 10/90 [Ledger fixture=yearly-only · identity fixture=GUEST] — endpoint=admin-revenue; dataset=yearly-only [ID-REVENUE-0024] | Major | Untested |
| 25 | `ID-REVENUE-0025` | Báo cáo chia sẻ doanh thu 10/90 [Ledger fixture=yearly-only · identity fixture=anonymous] — endpoint=admin-revenue; dataset=yearly-only [ID-REVENUE-0025] | Major | Untested |
| 26 | `ID-REVENUE-0026` | Báo cáo chia sẻ doanh thu 10/90 [Ledger fixture=yearly-only · identity fixture=ADMIN] — endpoint=chef-revenue; dataset=yearly-only [ID-REVENUE-0026] | Major | Untested |
| 27 | `ID-REVENUE-0027` | Báo cáo chia sẻ doanh thu 10/90 [Ledger fixture=yearly-only · identity fixture=CHEF] — endpoint=chef-revenue; dataset=yearly-only [ID-REVENUE-0027] | Major | Untested |
| 28 | `ID-REVENUE-0028` | Báo cáo chia sẻ doanh thu 10/90 [Ledger fixture=yearly-only · identity fixture=MEMBER] — endpoint=chef-revenue; dataset=yearly-only [ID-REVENUE-0028] | Major | Untested |
| 29 | `ID-REVENUE-0029` | Báo cáo chia sẻ doanh thu 10/90 [Ledger fixture=yearly-only · identity fixture=GUEST] — endpoint=chef-revenue; dataset=yearly-only [ID-REVENUE-0029] | Major | Untested |
| 30 | `ID-REVENUE-0030` | Báo cáo chia sẻ doanh thu 10/90 [Ledger fixture=yearly-only · identity fixture=anonymous] — endpoint=chef-revenue; dataset=yearly-only [ID-REVENUE-0030] | Major | Untested |
| 31 | `ID-REVENUE-0031` | Báo cáo chia sẻ doanh thu 10/90 [identity fixture=ADMIN] — endpoint=admin-revenue; dataset=mixed-success-failed [ID-REVENUE-0031] | Major | Untested |
| 32 | `ID-REVENUE-0032` | Báo cáo chia sẻ doanh thu 10/90 [identity fixture=CHEF] — endpoint=admin-revenue; dataset=mixed-success-failed [ID-REVENUE-0032] | Major | Untested |
| 33 | `ID-REVENUE-0033` | Báo cáo chia sẻ doanh thu 10/90 [identity fixture=MEMBER] — endpoint=admin-revenue; dataset=mixed-success-failed [ID-REVENUE-0033] | Major | Untested |
| 34 | `ID-REVENUE-0034` | Báo cáo chia sẻ doanh thu 10/90 [identity fixture=GUEST] — endpoint=admin-revenue; dataset=mixed-success-failed [ID-REVENUE-0034] | Major | Untested |
| 35 | `ID-REVENUE-0035` | Báo cáo chia sẻ doanh thu 10/90 [identity fixture=anonymous] — endpoint=admin-revenue; dataset=mixed-success-failed [ID-REVENUE-0035] | Major | Untested |
| 36 | `ID-REVENUE-0036` | Báo cáo chia sẻ doanh thu 10/90 [identity fixture=ADMIN] — endpoint=chef-revenue; dataset=mixed-success-failed [ID-REVENUE-0036] | Major | Untested |
| 37 | `ID-REVENUE-0037` | Báo cáo chia sẻ doanh thu 10/90 [identity fixture=CHEF] — endpoint=chef-revenue; dataset=mixed-success-failed [ID-REVENUE-0037] | Major | Untested |
| 38 | `ID-REVENUE-0038` | Báo cáo chia sẻ doanh thu 10/90 [identity fixture=MEMBER] — endpoint=chef-revenue; dataset=mixed-success-failed [ID-REVENUE-0038] | Major | Untested |
| 39 | `ID-REVENUE-0039` | Báo cáo chia sẻ doanh thu 10/90 [identity fixture=GUEST] — endpoint=chef-revenue; dataset=mixed-success-failed [ID-REVENUE-0039] | Major | Untested |
| 40 | `ID-REVENUE-0040` | Báo cáo chia sẻ doanh thu 10/90 [identity fixture=anonymous] — endpoint=chef-revenue; dataset=mixed-success-failed [ID-REVENUE-0040] | Major | Untested |
| 41 | `ID-REVENUE-0041` | Báo cáo chia sẻ doanh thu 10/90 [identity fixture=ADMIN] — endpoint=admin-revenue; dataset=active-and-expired-members [ID-REVENUE-0041] | Major | Untested |
| 42 | `ID-REVENUE-0042` | Báo cáo chia sẻ doanh thu 10/90 [identity fixture=CHEF] — endpoint=admin-revenue; dataset=active-and-expired-members [ID-REVENUE-0042] | Major | Untested |
| 43 | `ID-REVENUE-0043` | Báo cáo chia sẻ doanh thu 10/90 [identity fixture=MEMBER] — endpoint=admin-revenue; dataset=active-and-expired-members [ID-REVENUE-0043] | Major | Untested |
| 44 | `ID-REVENUE-0044` | Báo cáo chia sẻ doanh thu 10/90 [identity fixture=GUEST] — endpoint=admin-revenue; dataset=active-and-expired-members [ID-REVENUE-0044] | Major | Untested |
| 45 | `ID-REVENUE-0045` | Báo cáo chia sẻ doanh thu 10/90 [identity fixture=anonymous] — endpoint=admin-revenue; dataset=active-and-expired-members [ID-REVENUE-0045] | Major | Untested |
| 46 | `ID-REVENUE-0046` | Báo cáo chia sẻ doanh thu 10/90 [identity fixture=ADMIN] — endpoint=chef-revenue; dataset=active-and-expired-members [ID-REVENUE-0046] | Major | Untested |
| 47 | `ID-REVENUE-0047` | Báo cáo chia sẻ doanh thu 10/90 [identity fixture=CHEF] — endpoint=chef-revenue; dataset=active-and-expired-members [ID-REVENUE-0047] | Major | Untested |
| 48 | `ID-REVENUE-0048` | Báo cáo chia sẻ doanh thu 10/90 [identity fixture=MEMBER] — endpoint=chef-revenue; dataset=active-and-expired-members [ID-REVENUE-0048] | Major | Untested |
| 49 | `ID-REVENUE-0049` | Báo cáo chia sẻ doanh thu 10/90 [identity fixture=GUEST] — endpoint=chef-revenue; dataset=active-and-expired-members [ID-REVENUE-0049] | Major | Untested |
| 50 | `ID-REVENUE-0050` | Báo cáo chia sẻ doanh thu 10/90 [identity fixture=anonymous] — endpoint=chef-revenue; dataset=active-and-expired-members [ID-REVENUE-0050] | Major | Untested |
| 51 | `ID-REVENUE-0051` | Báo cáo chia sẻ doanh thu 10/90 [identity fixture=ADMIN] — endpoint=admin-revenue; dataset=25-recent-transactions [ID-REVENUE-0051] | Major | Untested |
| 52 | `ID-REVENUE-0052` | Báo cáo chia sẻ doanh thu 10/90 [identity fixture=CHEF] — endpoint=admin-revenue; dataset=25-recent-transactions [ID-REVENUE-0052] | Major | Untested |
| 53 | `ID-REVENUE-0053` | Báo cáo chia sẻ doanh thu 10/90 [identity fixture=MEMBER] — endpoint=admin-revenue; dataset=25-recent-transactions [ID-REVENUE-0053] | Major | Untested |
| 54 | `ID-REVENUE-0054` | Báo cáo chia sẻ doanh thu 10/90 [identity fixture=GUEST] — endpoint=admin-revenue; dataset=25-recent-transactions [ID-REVENUE-0054] | Major | Untested |
| 55 | `ID-REVENUE-0055` | Báo cáo chia sẻ doanh thu 10/90 [identity fixture=anonymous] — endpoint=admin-revenue; dataset=25-recent-transactions [ID-REVENUE-0055] | Major | Untested |
| 56 | `ID-REVENUE-0056` | Báo cáo chia sẻ doanh thu 10/90 [identity fixture=ADMIN] — endpoint=chef-revenue; dataset=25-recent-transactions [ID-REVENUE-0056] | Major | Untested |
| 57 | `ID-REVENUE-0057` | Báo cáo chia sẻ doanh thu 10/90 [identity fixture=CHEF] — endpoint=chef-revenue; dataset=25-recent-transactions [ID-REVENUE-0057] | Major | Untested |
| 58 | `ID-REVENUE-0058` | Báo cáo chia sẻ doanh thu 10/90 [identity fixture=MEMBER] — endpoint=chef-revenue; dataset=25-recent-transactions [ID-REVENUE-0058] | Major | Untested |
| 59 | `ID-REVENUE-0059` | Báo cáo chia sẻ doanh thu 10/90 [identity fixture=GUEST] — endpoint=chef-revenue; dataset=25-recent-transactions [ID-REVENUE-0059] | Major | Untested |
| 60 | `ID-REVENUE-0060` | Báo cáo chia sẻ doanh thu 10/90 [identity fixture=anonymous] — endpoint=chef-revenue; dataset=25-recent-transactions [ID-REVENUE-0060] | Major | Untested |
| 61 | `ID-REVENUE-0061` | Báo cáo chia sẻ doanh thu 10/90 [identity fixture=ADMIN] — endpoint=admin-revenue; dataset=remote-missing-splits-and-users [ID-REVENUE-0061] | Major | Untested |
| 62 | `ID-REVENUE-0062` | Báo cáo chia sẻ doanh thu 10/90 [identity fixture=CHEF] — endpoint=admin-revenue; dataset=remote-missing-splits-and-users [ID-REVENUE-0062] | Major | Untested |
| 63 | `ID-REVENUE-0063` | Báo cáo chia sẻ doanh thu 10/90 [identity fixture=MEMBER] — endpoint=admin-revenue; dataset=remote-missing-splits-and-users [ID-REVENUE-0063] | Major | Untested |
| 64 | `ID-REVENUE-0064` | Báo cáo chia sẻ doanh thu 10/90 [identity fixture=GUEST] — endpoint=admin-revenue; dataset=remote-missing-splits-and-users [ID-REVENUE-0064] | Major | Untested |
| 65 | `ID-REVENUE-0065` | Báo cáo chia sẻ doanh thu 10/90 [identity fixture=anonymous] — endpoint=admin-revenue; dataset=remote-missing-splits-and-users [ID-REVENUE-0065] | Major | Untested |
| 66 | `ID-REVENUE-0066` | Báo cáo chia sẻ doanh thu 10/90 [identity fixture=ADMIN] — endpoint=chef-revenue; dataset=remote-missing-splits-and-users [ID-REVENUE-0066] | Major | Untested |
| 67 | `ID-REVENUE-0067` | Báo cáo chia sẻ doanh thu 10/90 [identity fixture=CHEF] — endpoint=chef-revenue; dataset=remote-missing-splits-and-users [ID-REVENUE-0067] | Major | Untested |
| 68 | `ID-REVENUE-0068` | Báo cáo chia sẻ doanh thu 10/90 [identity fixture=MEMBER] — endpoint=chef-revenue; dataset=remote-missing-splits-and-users [ID-REVENUE-0068] | Major | Untested |
| 69 | `ID-REVENUE-0069` | Báo cáo chia sẻ doanh thu 10/90 [identity fixture=GUEST] — endpoint=chef-revenue; dataset=remote-missing-splits-and-users [ID-REVENUE-0069] | Major | Untested |
| 70 | `ID-REVENUE-0070` | Báo cáo chia sẻ doanh thu 10/90 [identity fixture=anonymous] — endpoint=chef-revenue; dataset=remote-missing-splits-and-users [ID-REVENUE-0070] | Major | Untested |

## Chi tiết test case (đủ 14 phần tử)

### 1. ID-REVENUE-0001 — Báo cáo chia sẻ doanh thu 10/90 [Ledger fixture=empty-ledger · identity fixture=ADMIN] — endpoint=admin-revenue; dataset=empty-ledger [ID-REVENUE-0001]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 1 |
| 2 | **ID/Mã kiểm thử** | ID-REVENUE-0001 |
| 3 | **Tên kiểm thử** | Báo cáo chia sẻ doanh thu 10/90 [Ledger fixture=empty-ledger · identity fixture=ADMIN] — endpoint=admin-revenue; dataset=empty-ledger [ID-REVENUE-0001] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Revenue reporting' khi 'Ledger dataset × endpoint/actor' bằng dữ liệu 'endpoint=admin-revenue; dataset=empty-ledger'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Ledger fixture=empty-ledger; identity fixture=ADMIN |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: GET /api/users/admin-revenue; Admin bearer token; ledger fixture exactly as TestData. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Ledger fixture=empty-ledger · identity fixture=ADMIN — endpoint=admin-revenue; dataset=empty-ledger]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: Ledger fixture=empty-ledger · identity fixture=ADMIN] Fixture values: Ledger fixture=empty-ledger; identity fixture=ADMIN; case input: endpoint=admin-revenue; dataset=empty-ledger; request/action: GET /api/users/admin-revenue; Admin bearer token; ledger fixture exactly as TestData |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 200. Đối chiếu response với đúng user/role/filter/page hoặc tổng ledger độc lập; không trả dữ liệu profile của user khác và không thay đổi record ngoài scope. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: 200; complete financial summary; include only COMPLETED/SUCCESS; 10/90 split; recent rows sorted/capped at 20; no PAN/CVV [Đối chiếu cho biến thể: Ledger fixture=empty-ledger · identity fixture=ADMIN — endpoint=admin-revenue; dataset=empty-ledger] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: UsersController.GetAdminRevenueStats/GetChefRevenueStats; UserService.LoadCompletedLedgerSnapshotAsync. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 2. ID-REVENUE-0002 — Báo cáo chia sẻ doanh thu 10/90 [Ledger fixture=empty-ledger · identity fixture=CHEF] — endpoint=admin-revenue; dataset=empty-ledger [ID-REVENUE-0002]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 2 |
| 2 | **ID/Mã kiểm thử** | ID-REVENUE-0002 |
| 3 | **Tên kiểm thử** | Báo cáo chia sẻ doanh thu 10/90 [Ledger fixture=empty-ledger · identity fixture=CHEF] — endpoint=admin-revenue; dataset=empty-ledger [ID-REVENUE-0002] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Revenue reporting' khi 'Ledger dataset × endpoint/actor' bằng dữ liệu 'endpoint=admin-revenue; dataset=empty-ledger'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Ledger fixture=empty-ledger; identity fixture=CHEF |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: GET /api/users/admin-revenue; Admin bearer token; ledger fixture exactly as TestData. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Ledger fixture=empty-ledger · identity fixture=CHEF — endpoint=admin-revenue; dataset=empty-ledger]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: Ledger fixture=empty-ledger · identity fixture=CHEF] Fixture values: Ledger fixture=empty-ledger; identity fixture=CHEF; case input: endpoint=admin-revenue; dataset=empty-ledger; request/action: GET /api/users/admin-revenue; Admin bearer token; ledger fixture exactly as TestData |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 403. Đối chiếu response với đúng user/role/filter/page hoặc tổng ledger độc lập; không trả dữ liệu profile của user khác và không thay đổi record ngoài scope. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: 403; include only COMPLETED/SUCCESS; 10/90 split; recent rows sorted/capped at 20; no PAN/CVV [Đối chiếu cho biến thể: Ledger fixture=empty-ledger · identity fixture=CHEF — endpoint=admin-revenue; dataset=empty-ledger] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: UsersController.GetAdminRevenueStats/GetChefRevenueStats; UserService.LoadCompletedLedgerSnapshotAsync. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 3. ID-REVENUE-0003 — Báo cáo chia sẻ doanh thu 10/90 [Ledger fixture=empty-ledger · identity fixture=MEMBER] — endpoint=admin-revenue; dataset=empty-ledger [ID-REVENUE-0003]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 3 |
| 2 | **ID/Mã kiểm thử** | ID-REVENUE-0003 |
| 3 | **Tên kiểm thử** | Báo cáo chia sẻ doanh thu 10/90 [Ledger fixture=empty-ledger · identity fixture=MEMBER] — endpoint=admin-revenue; dataset=empty-ledger [ID-REVENUE-0003] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Revenue reporting' khi 'Ledger dataset × endpoint/actor' bằng dữ liệu 'endpoint=admin-revenue; dataset=empty-ledger'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Ledger fixture=empty-ledger; identity fixture=MEMBER |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: GET /api/users/admin-revenue; Admin bearer token; ledger fixture exactly as TestData. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Ledger fixture=empty-ledger · identity fixture=MEMBER — endpoint=admin-revenue; dataset=empty-ledger]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: Ledger fixture=empty-ledger · identity fixture=MEMBER] Fixture values: Ledger fixture=empty-ledger; identity fixture=MEMBER; case input: endpoint=admin-revenue; dataset=empty-ledger; request/action: GET /api/users/admin-revenue; Admin bearer token; ledger fixture exactly as TestData |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 403. Đối chiếu response với đúng user/role/filter/page hoặc tổng ledger độc lập; không trả dữ liệu profile của user khác và không thay đổi record ngoài scope. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: 403; include only COMPLETED/SUCCESS; 10/90 split; recent rows sorted/capped at 20; no PAN/CVV [Đối chiếu cho biến thể: Ledger fixture=empty-ledger · identity fixture=MEMBER — endpoint=admin-revenue; dataset=empty-ledger] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: UsersController.GetAdminRevenueStats/GetChefRevenueStats; UserService.LoadCompletedLedgerSnapshotAsync. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 4. ID-REVENUE-0004 — Báo cáo chia sẻ doanh thu 10/90 [Ledger fixture=empty-ledger · identity fixture=GUEST] — endpoint=admin-revenue; dataset=empty-ledger [ID-REVENUE-0004]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 4 |
| 2 | **ID/Mã kiểm thử** | ID-REVENUE-0004 |
| 3 | **Tên kiểm thử** | Báo cáo chia sẻ doanh thu 10/90 [Ledger fixture=empty-ledger · identity fixture=GUEST] — endpoint=admin-revenue; dataset=empty-ledger [ID-REVENUE-0004] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Revenue reporting' khi 'Ledger dataset × endpoint/actor' bằng dữ liệu 'endpoint=admin-revenue; dataset=empty-ledger'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Ledger fixture=empty-ledger; identity fixture=GUEST |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: GET /api/users/admin-revenue; Admin bearer token; ledger fixture exactly as TestData. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Ledger fixture=empty-ledger · identity fixture=GUEST — endpoint=admin-revenue; dataset=empty-ledger]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: Ledger fixture=empty-ledger · identity fixture=GUEST] Fixture values: Ledger fixture=empty-ledger; identity fixture=GUEST; case input: endpoint=admin-revenue; dataset=empty-ledger; request/action: GET /api/users/admin-revenue; Admin bearer token; ledger fixture exactly as TestData |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 403. Đối chiếu response với đúng user/role/filter/page hoặc tổng ledger độc lập; không trả dữ liệu profile của user khác và không thay đổi record ngoài scope. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: 403; include only COMPLETED/SUCCESS; 10/90 split; recent rows sorted/capped at 20; no PAN/CVV [Đối chiếu cho biến thể: Ledger fixture=empty-ledger · identity fixture=GUEST — endpoint=admin-revenue; dataset=empty-ledger] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: UsersController.GetAdminRevenueStats/GetChefRevenueStats; UserService.LoadCompletedLedgerSnapshotAsync. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 5. ID-REVENUE-0005 — Báo cáo chia sẻ doanh thu 10/90 [Ledger fixture=empty-ledger · identity fixture=anonymous] — endpoint=admin-revenue; dataset=empty-ledger [ID-REVENUE-0005]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 5 |
| 2 | **ID/Mã kiểm thử** | ID-REVENUE-0005 |
| 3 | **Tên kiểm thử** | Báo cáo chia sẻ doanh thu 10/90 [Ledger fixture=empty-ledger · identity fixture=anonymous] — endpoint=admin-revenue; dataset=empty-ledger [ID-REVENUE-0005] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Revenue reporting' khi 'Ledger dataset × endpoint/actor' bằng dữ liệu 'endpoint=admin-revenue; dataset=empty-ledger'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Ledger fixture=empty-ledger; identity fixture=anonymous |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: GET /api/users/admin-revenue; Admin bearer token; ledger fixture exactly as TestData. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Ledger fixture=empty-ledger · identity fixture=anonymous — endpoint=admin-revenue; dataset=empty-ledger]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: Ledger fixture=empty-ledger · identity fixture=anonymous] Fixture values: Ledger fixture=empty-ledger; identity fixture=anonymous; case input: endpoint=admin-revenue; dataset=empty-ledger; request/action: GET /api/users/admin-revenue; Admin bearer token; ledger fixture exactly as TestData |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 401. Đối chiếu response với đúng user/role/filter/page hoặc tổng ledger độc lập; không trả dữ liệu profile của user khác và không thay đổi record ngoài scope. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: 401; include only COMPLETED/SUCCESS; 10/90 split; recent rows sorted/capped at 20; no PAN/CVV [Đối chiếu cho biến thể: Ledger fixture=empty-ledger · identity fixture=anonymous — endpoint=admin-revenue; dataset=empty-ledger] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: UsersController.GetAdminRevenueStats/GetChefRevenueStats; UserService.LoadCompletedLedgerSnapshotAsync. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 6. ID-REVENUE-0006 — Báo cáo chia sẻ doanh thu 10/90 [Ledger fixture=empty-ledger · identity fixture=ADMIN] — endpoint=chef-revenue; dataset=empty-ledger [ID-REVENUE-0006]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 6 |
| 2 | **ID/Mã kiểm thử** | ID-REVENUE-0006 |
| 3 | **Tên kiểm thử** | Báo cáo chia sẻ doanh thu 10/90 [Ledger fixture=empty-ledger · identity fixture=ADMIN] — endpoint=chef-revenue; dataset=empty-ledger [ID-REVENUE-0006] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Revenue reporting' khi 'Ledger dataset × endpoint/actor' bằng dữ liệu 'endpoint=chef-revenue; dataset=empty-ledger'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Ledger fixture=empty-ledger; identity fixture=ADMIN |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: GET /api/users/admin-revenue; Admin bearer token; ledger fixture exactly as TestData. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Ledger fixture=empty-ledger · identity fixture=ADMIN — endpoint=chef-revenue; dataset=empty-ledger]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: Ledger fixture=empty-ledger · identity fixture=ADMIN] Fixture values: Ledger fixture=empty-ledger; identity fixture=ADMIN; case input: endpoint=chef-revenue; dataset=empty-ledger; request/action: GET /api/users/admin-revenue; Admin bearer token; ledger fixture exactly as TestData |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 200. Đối chiếu response với đúng user/role/filter/page hoặc tổng ledger độc lập; không trả dữ liệu profile của user khác và không thay đổi record ngoài scope. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: 200; platform ledger scope reviewed; include only COMPLETED/SUCCESS; 10/90 split; recent rows sorted/capped at 20; no PAN/CVV [Đối chiếu cho biến thể: Ledger fixture=empty-ledger · identity fixture=ADMIN — endpoint=chef-revenue; dataset=empty-ledger] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: UsersController.GetAdminRevenueStats/GetChefRevenueStats; UserService.LoadCompletedLedgerSnapshotAsync. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 7. ID-REVENUE-0007 — Báo cáo chia sẻ doanh thu 10/90 [Ledger fixture=empty-ledger · identity fixture=CHEF] — endpoint=chef-revenue; dataset=empty-ledger [ID-REVENUE-0007]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 7 |
| 2 | **ID/Mã kiểm thử** | ID-REVENUE-0007 |
| 3 | **Tên kiểm thử** | Báo cáo chia sẻ doanh thu 10/90 [Ledger fixture=empty-ledger · identity fixture=CHEF] — endpoint=chef-revenue; dataset=empty-ledger [ID-REVENUE-0007] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Revenue reporting' khi 'Ledger dataset × endpoint/actor' bằng dữ liệu 'endpoint=chef-revenue; dataset=empty-ledger'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Ledger fixture=empty-ledger; identity fixture=CHEF |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: GET /api/users/admin-revenue; Admin bearer token; ledger fixture exactly as TestData. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Ledger fixture=empty-ledger · identity fixture=CHEF — endpoint=chef-revenue; dataset=empty-ledger]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: Ledger fixture=empty-ledger · identity fixture=CHEF] Fixture values: Ledger fixture=empty-ledger; identity fixture=CHEF; case input: endpoint=chef-revenue; dataset=empty-ledger; request/action: GET /api/users/admin-revenue; Admin bearer token; ledger fixture exactly as TestData |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 200. Đối chiếu response với đúng user/role/filter/page hoặc tổng ledger độc lập; không trả dữ liệu profile của user khác và không thay đổi record ngoài scope. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: 200; platform ledger scope reviewed; include only COMPLETED/SUCCESS; 10/90 split; recent rows sorted/capped at 20; no PAN/CVV [Đối chiếu cho biến thể: Ledger fixture=empty-ledger · identity fixture=CHEF — endpoint=chef-revenue; dataset=empty-ledger] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: UsersController.GetAdminRevenueStats/GetChefRevenueStats; UserService.LoadCompletedLedgerSnapshotAsync. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 8. ID-REVENUE-0008 — Báo cáo chia sẻ doanh thu 10/90 [Ledger fixture=empty-ledger · identity fixture=MEMBER] — endpoint=chef-revenue; dataset=empty-ledger [ID-REVENUE-0008]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 8 |
| 2 | **ID/Mã kiểm thử** | ID-REVENUE-0008 |
| 3 | **Tên kiểm thử** | Báo cáo chia sẻ doanh thu 10/90 [Ledger fixture=empty-ledger · identity fixture=MEMBER] — endpoint=chef-revenue; dataset=empty-ledger [ID-REVENUE-0008] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Revenue reporting' khi 'Ledger dataset × endpoint/actor' bằng dữ liệu 'endpoint=chef-revenue; dataset=empty-ledger'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Ledger fixture=empty-ledger; identity fixture=MEMBER |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: GET /api/users/admin-revenue; Admin bearer token; ledger fixture exactly as TestData. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Ledger fixture=empty-ledger · identity fixture=MEMBER — endpoint=chef-revenue; dataset=empty-ledger]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: Ledger fixture=empty-ledger · identity fixture=MEMBER] Fixture values: Ledger fixture=empty-ledger; identity fixture=MEMBER; case input: endpoint=chef-revenue; dataset=empty-ledger; request/action: GET /api/users/admin-revenue; Admin bearer token; ledger fixture exactly as TestData |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 403. Đối chiếu response với đúng user/role/filter/page hoặc tổng ledger độc lập; không trả dữ liệu profile của user khác và không thay đổi record ngoài scope. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: 403; include only COMPLETED/SUCCESS; 10/90 split; recent rows sorted/capped at 20; no PAN/CVV [Đối chiếu cho biến thể: Ledger fixture=empty-ledger · identity fixture=MEMBER — endpoint=chef-revenue; dataset=empty-ledger] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: UsersController.GetAdminRevenueStats/GetChefRevenueStats; UserService.LoadCompletedLedgerSnapshotAsync. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 9. ID-REVENUE-0009 — Báo cáo chia sẻ doanh thu 10/90 [Ledger fixture=empty-ledger · identity fixture=GUEST] — endpoint=chef-revenue; dataset=empty-ledger [ID-REVENUE-0009]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 9 |
| 2 | **ID/Mã kiểm thử** | ID-REVENUE-0009 |
| 3 | **Tên kiểm thử** | Báo cáo chia sẻ doanh thu 10/90 [Ledger fixture=empty-ledger · identity fixture=GUEST] — endpoint=chef-revenue; dataset=empty-ledger [ID-REVENUE-0009] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Revenue reporting' khi 'Ledger dataset × endpoint/actor' bằng dữ liệu 'endpoint=chef-revenue; dataset=empty-ledger'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Ledger fixture=empty-ledger; identity fixture=GUEST |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: GET /api/users/admin-revenue; Admin bearer token; ledger fixture exactly as TestData. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Ledger fixture=empty-ledger · identity fixture=GUEST — endpoint=chef-revenue; dataset=empty-ledger]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: Ledger fixture=empty-ledger · identity fixture=GUEST] Fixture values: Ledger fixture=empty-ledger; identity fixture=GUEST; case input: endpoint=chef-revenue; dataset=empty-ledger; request/action: GET /api/users/admin-revenue; Admin bearer token; ledger fixture exactly as TestData |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 403. Đối chiếu response với đúng user/role/filter/page hoặc tổng ledger độc lập; không trả dữ liệu profile của user khác và không thay đổi record ngoài scope. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: 403; include only COMPLETED/SUCCESS; 10/90 split; recent rows sorted/capped at 20; no PAN/CVV [Đối chiếu cho biến thể: Ledger fixture=empty-ledger · identity fixture=GUEST — endpoint=chef-revenue; dataset=empty-ledger] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: UsersController.GetAdminRevenueStats/GetChefRevenueStats; UserService.LoadCompletedLedgerSnapshotAsync. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 10. ID-REVENUE-0010 — Báo cáo chia sẻ doanh thu 10/90 [Ledger fixture=empty-ledger · identity fixture=anonymous] — endpoint=chef-revenue; dataset=empty-ledger [ID-REVENUE-0010]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 10 |
| 2 | **ID/Mã kiểm thử** | ID-REVENUE-0010 |
| 3 | **Tên kiểm thử** | Báo cáo chia sẻ doanh thu 10/90 [Ledger fixture=empty-ledger · identity fixture=anonymous] — endpoint=chef-revenue; dataset=empty-ledger [ID-REVENUE-0010] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Revenue reporting' khi 'Ledger dataset × endpoint/actor' bằng dữ liệu 'endpoint=chef-revenue; dataset=empty-ledger'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Ledger fixture=empty-ledger; identity fixture=anonymous |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: GET /api/users/admin-revenue; Admin bearer token; ledger fixture exactly as TestData. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Ledger fixture=empty-ledger · identity fixture=anonymous — endpoint=chef-revenue; dataset=empty-ledger]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: Ledger fixture=empty-ledger · identity fixture=anonymous] Fixture values: Ledger fixture=empty-ledger; identity fixture=anonymous; case input: endpoint=chef-revenue; dataset=empty-ledger; request/action: GET /api/users/admin-revenue; Admin bearer token; ledger fixture exactly as TestData |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 401. Đối chiếu response với đúng user/role/filter/page hoặc tổng ledger độc lập; không trả dữ liệu profile của user khác và không thay đổi record ngoài scope. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: 401; include only COMPLETED/SUCCESS; 10/90 split; recent rows sorted/capped at 20; no PAN/CVV [Đối chiếu cho biến thể: Ledger fixture=empty-ledger · identity fixture=anonymous — endpoint=chef-revenue; dataset=empty-ledger] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: UsersController.GetAdminRevenueStats/GetChefRevenueStats; UserService.LoadCompletedLedgerSnapshotAsync. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 11. ID-REVENUE-0011 — Báo cáo chia sẻ doanh thu 10/90 [Ledger fixture=monthly-only · identity fixture=ADMIN] — endpoint=admin-revenue; dataset=monthly-only [ID-REVENUE-0011]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 11 |
| 2 | **ID/Mã kiểm thử** | ID-REVENUE-0011 |
| 3 | **Tên kiểm thử** | Báo cáo chia sẻ doanh thu 10/90 [Ledger fixture=monthly-only · identity fixture=ADMIN] — endpoint=admin-revenue; dataset=monthly-only [ID-REVENUE-0011] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Revenue reporting' khi 'Ledger dataset × endpoint/actor' bằng dữ liệu 'endpoint=admin-revenue; dataset=monthly-only'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Ledger fixture=monthly-only; identity fixture=ADMIN |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: GET /api/users/admin-revenue; Admin bearer token; ledger fixture exactly as TestData. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Ledger fixture=monthly-only · identity fixture=ADMIN — endpoint=admin-revenue; dataset=monthly-only]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: Ledger fixture=monthly-only · identity fixture=ADMIN] Fixture values: Ledger fixture=monthly-only; identity fixture=ADMIN; case input: endpoint=admin-revenue; dataset=monthly-only; request/action: GET /api/users/admin-revenue; Admin bearer token; ledger fixture exactly as TestData |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 200. Đối chiếu response với đúng user/role/filter/page hoặc tổng ledger độc lập; không trả dữ liệu profile của user khác và không thay đổi record ngoài scope. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: 200; complete financial summary; include only COMPLETED/SUCCESS; 10/90 split; recent rows sorted/capped at 20; no PAN/CVV [Đối chiếu cho biến thể: Ledger fixture=monthly-only · identity fixture=ADMIN — endpoint=admin-revenue; dataset=monthly-only] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: UsersController.GetAdminRevenueStats/GetChefRevenueStats; UserService.LoadCompletedLedgerSnapshotAsync. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 12. ID-REVENUE-0012 — Báo cáo chia sẻ doanh thu 10/90 [Ledger fixture=monthly-only · identity fixture=CHEF] — endpoint=admin-revenue; dataset=monthly-only [ID-REVENUE-0012]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 12 |
| 2 | **ID/Mã kiểm thử** | ID-REVENUE-0012 |
| 3 | **Tên kiểm thử** | Báo cáo chia sẻ doanh thu 10/90 [Ledger fixture=monthly-only · identity fixture=CHEF] — endpoint=admin-revenue; dataset=monthly-only [ID-REVENUE-0012] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Revenue reporting' khi 'Ledger dataset × endpoint/actor' bằng dữ liệu 'endpoint=admin-revenue; dataset=monthly-only'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Ledger fixture=monthly-only; identity fixture=CHEF |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: GET /api/users/admin-revenue; Admin bearer token; ledger fixture exactly as TestData. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Ledger fixture=monthly-only · identity fixture=CHEF — endpoint=admin-revenue; dataset=monthly-only]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: Ledger fixture=monthly-only · identity fixture=CHEF] Fixture values: Ledger fixture=monthly-only; identity fixture=CHEF; case input: endpoint=admin-revenue; dataset=monthly-only; request/action: GET /api/users/admin-revenue; Admin bearer token; ledger fixture exactly as TestData |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 403. Đối chiếu response với đúng user/role/filter/page hoặc tổng ledger độc lập; không trả dữ liệu profile của user khác và không thay đổi record ngoài scope. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: 403; include only COMPLETED/SUCCESS; 10/90 split; recent rows sorted/capped at 20; no PAN/CVV [Đối chiếu cho biến thể: Ledger fixture=monthly-only · identity fixture=CHEF — endpoint=admin-revenue; dataset=monthly-only] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: UsersController.GetAdminRevenueStats/GetChefRevenueStats; UserService.LoadCompletedLedgerSnapshotAsync. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 13. ID-REVENUE-0013 — Báo cáo chia sẻ doanh thu 10/90 [Ledger fixture=monthly-only · identity fixture=MEMBER] — endpoint=admin-revenue; dataset=monthly-only [ID-REVENUE-0013]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 13 |
| 2 | **ID/Mã kiểm thử** | ID-REVENUE-0013 |
| 3 | **Tên kiểm thử** | Báo cáo chia sẻ doanh thu 10/90 [Ledger fixture=monthly-only · identity fixture=MEMBER] — endpoint=admin-revenue; dataset=monthly-only [ID-REVENUE-0013] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Revenue reporting' khi 'Ledger dataset × endpoint/actor' bằng dữ liệu 'endpoint=admin-revenue; dataset=monthly-only'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Ledger fixture=monthly-only; identity fixture=MEMBER |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: GET /api/users/admin-revenue; Admin bearer token; ledger fixture exactly as TestData. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Ledger fixture=monthly-only · identity fixture=MEMBER — endpoint=admin-revenue; dataset=monthly-only]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: Ledger fixture=monthly-only · identity fixture=MEMBER] Fixture values: Ledger fixture=monthly-only; identity fixture=MEMBER; case input: endpoint=admin-revenue; dataset=monthly-only; request/action: GET /api/users/admin-revenue; Admin bearer token; ledger fixture exactly as TestData |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 403. Đối chiếu response với đúng user/role/filter/page hoặc tổng ledger độc lập; không trả dữ liệu profile của user khác và không thay đổi record ngoài scope. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: 403; include only COMPLETED/SUCCESS; 10/90 split; recent rows sorted/capped at 20; no PAN/CVV [Đối chiếu cho biến thể: Ledger fixture=monthly-only · identity fixture=MEMBER — endpoint=admin-revenue; dataset=monthly-only] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: UsersController.GetAdminRevenueStats/GetChefRevenueStats; UserService.LoadCompletedLedgerSnapshotAsync. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 14. ID-REVENUE-0014 — Báo cáo chia sẻ doanh thu 10/90 [Ledger fixture=monthly-only · identity fixture=GUEST] — endpoint=admin-revenue; dataset=monthly-only [ID-REVENUE-0014]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 14 |
| 2 | **ID/Mã kiểm thử** | ID-REVENUE-0014 |
| 3 | **Tên kiểm thử** | Báo cáo chia sẻ doanh thu 10/90 [Ledger fixture=monthly-only · identity fixture=GUEST] — endpoint=admin-revenue; dataset=monthly-only [ID-REVENUE-0014] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Revenue reporting' khi 'Ledger dataset × endpoint/actor' bằng dữ liệu 'endpoint=admin-revenue; dataset=monthly-only'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Ledger fixture=monthly-only; identity fixture=GUEST |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: GET /api/users/admin-revenue; Admin bearer token; ledger fixture exactly as TestData. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Ledger fixture=monthly-only · identity fixture=GUEST — endpoint=admin-revenue; dataset=monthly-only]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: Ledger fixture=monthly-only · identity fixture=GUEST] Fixture values: Ledger fixture=monthly-only; identity fixture=GUEST; case input: endpoint=admin-revenue; dataset=monthly-only; request/action: GET /api/users/admin-revenue; Admin bearer token; ledger fixture exactly as TestData |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 403. Đối chiếu response với đúng user/role/filter/page hoặc tổng ledger độc lập; không trả dữ liệu profile của user khác và không thay đổi record ngoài scope. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: 403; include only COMPLETED/SUCCESS; 10/90 split; recent rows sorted/capped at 20; no PAN/CVV [Đối chiếu cho biến thể: Ledger fixture=monthly-only · identity fixture=GUEST — endpoint=admin-revenue; dataset=monthly-only] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: UsersController.GetAdminRevenueStats/GetChefRevenueStats; UserService.LoadCompletedLedgerSnapshotAsync. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 15. ID-REVENUE-0015 — Báo cáo chia sẻ doanh thu 10/90 [Ledger fixture=monthly-only · identity fixture=anonymous] — endpoint=admin-revenue; dataset=monthly-only [ID-REVENUE-0015]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 15 |
| 2 | **ID/Mã kiểm thử** | ID-REVENUE-0015 |
| 3 | **Tên kiểm thử** | Báo cáo chia sẻ doanh thu 10/90 [Ledger fixture=monthly-only · identity fixture=anonymous] — endpoint=admin-revenue; dataset=monthly-only [ID-REVENUE-0015] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Revenue reporting' khi 'Ledger dataset × endpoint/actor' bằng dữ liệu 'endpoint=admin-revenue; dataset=monthly-only'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Ledger fixture=monthly-only; identity fixture=anonymous |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: GET /api/users/admin-revenue; Admin bearer token; ledger fixture exactly as TestData. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Ledger fixture=monthly-only · identity fixture=anonymous — endpoint=admin-revenue; dataset=monthly-only]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: Ledger fixture=monthly-only · identity fixture=anonymous] Fixture values: Ledger fixture=monthly-only; identity fixture=anonymous; case input: endpoint=admin-revenue; dataset=monthly-only; request/action: GET /api/users/admin-revenue; Admin bearer token; ledger fixture exactly as TestData |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 401. Đối chiếu response với đúng user/role/filter/page hoặc tổng ledger độc lập; không trả dữ liệu profile của user khác và không thay đổi record ngoài scope. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: 401; include only COMPLETED/SUCCESS; 10/90 split; recent rows sorted/capped at 20; no PAN/CVV [Đối chiếu cho biến thể: Ledger fixture=monthly-only · identity fixture=anonymous — endpoint=admin-revenue; dataset=monthly-only] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: UsersController.GetAdminRevenueStats/GetChefRevenueStats; UserService.LoadCompletedLedgerSnapshotAsync. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 16. ID-REVENUE-0016 — Báo cáo chia sẻ doanh thu 10/90 [Ledger fixture=monthly-only · identity fixture=ADMIN] — endpoint=chef-revenue; dataset=monthly-only [ID-REVENUE-0016]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 16 |
| 2 | **ID/Mã kiểm thử** | ID-REVENUE-0016 |
| 3 | **Tên kiểm thử** | Báo cáo chia sẻ doanh thu 10/90 [Ledger fixture=monthly-only · identity fixture=ADMIN] — endpoint=chef-revenue; dataset=monthly-only [ID-REVENUE-0016] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Revenue reporting' khi 'Ledger dataset × endpoint/actor' bằng dữ liệu 'endpoint=chef-revenue; dataset=monthly-only'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Ledger fixture=monthly-only; identity fixture=ADMIN |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: GET /api/users/admin-revenue; Admin bearer token; ledger fixture exactly as TestData. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Ledger fixture=monthly-only · identity fixture=ADMIN — endpoint=chef-revenue; dataset=monthly-only]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: Ledger fixture=monthly-only · identity fixture=ADMIN] Fixture values: Ledger fixture=monthly-only; identity fixture=ADMIN; case input: endpoint=chef-revenue; dataset=monthly-only; request/action: GET /api/users/admin-revenue; Admin bearer token; ledger fixture exactly as TestData |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 200. Đối chiếu response với đúng user/role/filter/page hoặc tổng ledger độc lập; không trả dữ liệu profile của user khác và không thay đổi record ngoài scope. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: 200; platform ledger scope reviewed; include only COMPLETED/SUCCESS; 10/90 split; recent rows sorted/capped at 20; no PAN/CVV [Đối chiếu cho biến thể: Ledger fixture=monthly-only · identity fixture=ADMIN — endpoint=chef-revenue; dataset=monthly-only] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: UsersController.GetAdminRevenueStats/GetChefRevenueStats; UserService.LoadCompletedLedgerSnapshotAsync. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 17. ID-REVENUE-0017 — Báo cáo chia sẻ doanh thu 10/90 [Ledger fixture=monthly-only · identity fixture=CHEF] — endpoint=chef-revenue; dataset=monthly-only [ID-REVENUE-0017]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 17 |
| 2 | **ID/Mã kiểm thử** | ID-REVENUE-0017 |
| 3 | **Tên kiểm thử** | Báo cáo chia sẻ doanh thu 10/90 [Ledger fixture=monthly-only · identity fixture=CHEF] — endpoint=chef-revenue; dataset=monthly-only [ID-REVENUE-0017] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Revenue reporting' khi 'Ledger dataset × endpoint/actor' bằng dữ liệu 'endpoint=chef-revenue; dataset=monthly-only'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Ledger fixture=monthly-only; identity fixture=CHEF |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: GET /api/users/admin-revenue; Admin bearer token; ledger fixture exactly as TestData. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Ledger fixture=monthly-only · identity fixture=CHEF — endpoint=chef-revenue; dataset=monthly-only]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: Ledger fixture=monthly-only · identity fixture=CHEF] Fixture values: Ledger fixture=monthly-only; identity fixture=CHEF; case input: endpoint=chef-revenue; dataset=monthly-only; request/action: GET /api/users/admin-revenue; Admin bearer token; ledger fixture exactly as TestData |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 200. Đối chiếu response với đúng user/role/filter/page hoặc tổng ledger độc lập; không trả dữ liệu profile của user khác và không thay đổi record ngoài scope. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: 200; platform ledger scope reviewed; include only COMPLETED/SUCCESS; 10/90 split; recent rows sorted/capped at 20; no PAN/CVV [Đối chiếu cho biến thể: Ledger fixture=monthly-only · identity fixture=CHEF — endpoint=chef-revenue; dataset=monthly-only] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: UsersController.GetAdminRevenueStats/GetChefRevenueStats; UserService.LoadCompletedLedgerSnapshotAsync. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 18. ID-REVENUE-0018 — Báo cáo chia sẻ doanh thu 10/90 [Ledger fixture=monthly-only · identity fixture=MEMBER] — endpoint=chef-revenue; dataset=monthly-only [ID-REVENUE-0018]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 18 |
| 2 | **ID/Mã kiểm thử** | ID-REVENUE-0018 |
| 3 | **Tên kiểm thử** | Báo cáo chia sẻ doanh thu 10/90 [Ledger fixture=monthly-only · identity fixture=MEMBER] — endpoint=chef-revenue; dataset=monthly-only [ID-REVENUE-0018] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Revenue reporting' khi 'Ledger dataset × endpoint/actor' bằng dữ liệu 'endpoint=chef-revenue; dataset=monthly-only'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Ledger fixture=monthly-only; identity fixture=MEMBER |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: GET /api/users/admin-revenue; Admin bearer token; ledger fixture exactly as TestData. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Ledger fixture=monthly-only · identity fixture=MEMBER — endpoint=chef-revenue; dataset=monthly-only]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: Ledger fixture=monthly-only · identity fixture=MEMBER] Fixture values: Ledger fixture=monthly-only; identity fixture=MEMBER; case input: endpoint=chef-revenue; dataset=monthly-only; request/action: GET /api/users/admin-revenue; Admin bearer token; ledger fixture exactly as TestData |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 403. Đối chiếu response với đúng user/role/filter/page hoặc tổng ledger độc lập; không trả dữ liệu profile của user khác và không thay đổi record ngoài scope. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: 403; include only COMPLETED/SUCCESS; 10/90 split; recent rows sorted/capped at 20; no PAN/CVV [Đối chiếu cho biến thể: Ledger fixture=monthly-only · identity fixture=MEMBER — endpoint=chef-revenue; dataset=monthly-only] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: UsersController.GetAdminRevenueStats/GetChefRevenueStats; UserService.LoadCompletedLedgerSnapshotAsync. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 19. ID-REVENUE-0019 — Báo cáo chia sẻ doanh thu 10/90 [Ledger fixture=monthly-only · identity fixture=GUEST] — endpoint=chef-revenue; dataset=monthly-only [ID-REVENUE-0019]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 19 |
| 2 | **ID/Mã kiểm thử** | ID-REVENUE-0019 |
| 3 | **Tên kiểm thử** | Báo cáo chia sẻ doanh thu 10/90 [Ledger fixture=monthly-only · identity fixture=GUEST] — endpoint=chef-revenue; dataset=monthly-only [ID-REVENUE-0019] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Revenue reporting' khi 'Ledger dataset × endpoint/actor' bằng dữ liệu 'endpoint=chef-revenue; dataset=monthly-only'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Ledger fixture=monthly-only; identity fixture=GUEST |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: GET /api/users/admin-revenue; Admin bearer token; ledger fixture exactly as TestData. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Ledger fixture=monthly-only · identity fixture=GUEST — endpoint=chef-revenue; dataset=monthly-only]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: Ledger fixture=monthly-only · identity fixture=GUEST] Fixture values: Ledger fixture=monthly-only; identity fixture=GUEST; case input: endpoint=chef-revenue; dataset=monthly-only; request/action: GET /api/users/admin-revenue; Admin bearer token; ledger fixture exactly as TestData |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 403. Đối chiếu response với đúng user/role/filter/page hoặc tổng ledger độc lập; không trả dữ liệu profile của user khác và không thay đổi record ngoài scope. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: 403; include only COMPLETED/SUCCESS; 10/90 split; recent rows sorted/capped at 20; no PAN/CVV [Đối chiếu cho biến thể: Ledger fixture=monthly-only · identity fixture=GUEST — endpoint=chef-revenue; dataset=monthly-only] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: UsersController.GetAdminRevenueStats/GetChefRevenueStats; UserService.LoadCompletedLedgerSnapshotAsync. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 20. ID-REVENUE-0020 — Báo cáo chia sẻ doanh thu 10/90 [Ledger fixture=monthly-only · identity fixture=anonymous] — endpoint=chef-revenue; dataset=monthly-only [ID-REVENUE-0020]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 20 |
| 2 | **ID/Mã kiểm thử** | ID-REVENUE-0020 |
| 3 | **Tên kiểm thử** | Báo cáo chia sẻ doanh thu 10/90 [Ledger fixture=monthly-only · identity fixture=anonymous] — endpoint=chef-revenue; dataset=monthly-only [ID-REVENUE-0020] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Revenue reporting' khi 'Ledger dataset × endpoint/actor' bằng dữ liệu 'endpoint=chef-revenue; dataset=monthly-only'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Ledger fixture=monthly-only; identity fixture=anonymous |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: GET /api/users/admin-revenue; Admin bearer token; ledger fixture exactly as TestData. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Ledger fixture=monthly-only · identity fixture=anonymous — endpoint=chef-revenue; dataset=monthly-only]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: Ledger fixture=monthly-only · identity fixture=anonymous] Fixture values: Ledger fixture=monthly-only; identity fixture=anonymous; case input: endpoint=chef-revenue; dataset=monthly-only; request/action: GET /api/users/admin-revenue; Admin bearer token; ledger fixture exactly as TestData |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 401. Đối chiếu response với đúng user/role/filter/page hoặc tổng ledger độc lập; không trả dữ liệu profile của user khác và không thay đổi record ngoài scope. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: 401; include only COMPLETED/SUCCESS; 10/90 split; recent rows sorted/capped at 20; no PAN/CVV [Đối chiếu cho biến thể: Ledger fixture=monthly-only · identity fixture=anonymous — endpoint=chef-revenue; dataset=monthly-only] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: UsersController.GetAdminRevenueStats/GetChefRevenueStats; UserService.LoadCompletedLedgerSnapshotAsync. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 21. ID-REVENUE-0021 — Báo cáo chia sẻ doanh thu 10/90 [Ledger fixture=yearly-only · identity fixture=ADMIN] — endpoint=admin-revenue; dataset=yearly-only [ID-REVENUE-0021]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 21 |
| 2 | **ID/Mã kiểm thử** | ID-REVENUE-0021 |
| 3 | **Tên kiểm thử** | Báo cáo chia sẻ doanh thu 10/90 [Ledger fixture=yearly-only · identity fixture=ADMIN] — endpoint=admin-revenue; dataset=yearly-only [ID-REVENUE-0021] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Revenue reporting' khi 'Ledger dataset × endpoint/actor' bằng dữ liệu 'endpoint=admin-revenue; dataset=yearly-only'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Ledger fixture=yearly-only; identity fixture=ADMIN |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: GET /api/users/admin-revenue; Admin bearer token; ledger fixture exactly as TestData. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Ledger fixture=yearly-only · identity fixture=ADMIN — endpoint=admin-revenue; dataset=yearly-only]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: Ledger fixture=yearly-only · identity fixture=ADMIN] Fixture values: Ledger fixture=yearly-only; identity fixture=ADMIN; case input: endpoint=admin-revenue; dataset=yearly-only; request/action: GET /api/users/admin-revenue; Admin bearer token; ledger fixture exactly as TestData |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 200. Đối chiếu response với đúng user/role/filter/page hoặc tổng ledger độc lập; không trả dữ liệu profile của user khác và không thay đổi record ngoài scope. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: 200; complete financial summary; include only COMPLETED/SUCCESS; 10/90 split; recent rows sorted/capped at 20; no PAN/CVV [Đối chiếu cho biến thể: Ledger fixture=yearly-only · identity fixture=ADMIN — endpoint=admin-revenue; dataset=yearly-only] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: UsersController.GetAdminRevenueStats/GetChefRevenueStats; UserService.LoadCompletedLedgerSnapshotAsync. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 22. ID-REVENUE-0022 — Báo cáo chia sẻ doanh thu 10/90 [Ledger fixture=yearly-only · identity fixture=CHEF] — endpoint=admin-revenue; dataset=yearly-only [ID-REVENUE-0022]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 22 |
| 2 | **ID/Mã kiểm thử** | ID-REVENUE-0022 |
| 3 | **Tên kiểm thử** | Báo cáo chia sẻ doanh thu 10/90 [Ledger fixture=yearly-only · identity fixture=CHEF] — endpoint=admin-revenue; dataset=yearly-only [ID-REVENUE-0022] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Revenue reporting' khi 'Ledger dataset × endpoint/actor' bằng dữ liệu 'endpoint=admin-revenue; dataset=yearly-only'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Ledger fixture=yearly-only; identity fixture=CHEF |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: GET /api/users/admin-revenue; Admin bearer token; ledger fixture exactly as TestData. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Ledger fixture=yearly-only · identity fixture=CHEF — endpoint=admin-revenue; dataset=yearly-only]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: Ledger fixture=yearly-only · identity fixture=CHEF] Fixture values: Ledger fixture=yearly-only; identity fixture=CHEF; case input: endpoint=admin-revenue; dataset=yearly-only; request/action: GET /api/users/admin-revenue; Admin bearer token; ledger fixture exactly as TestData |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 403. Đối chiếu response với đúng user/role/filter/page hoặc tổng ledger độc lập; không trả dữ liệu profile của user khác và không thay đổi record ngoài scope. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: 403; include only COMPLETED/SUCCESS; 10/90 split; recent rows sorted/capped at 20; no PAN/CVV [Đối chiếu cho biến thể: Ledger fixture=yearly-only · identity fixture=CHEF — endpoint=admin-revenue; dataset=yearly-only] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: UsersController.GetAdminRevenueStats/GetChefRevenueStats; UserService.LoadCompletedLedgerSnapshotAsync. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 23. ID-REVENUE-0023 — Báo cáo chia sẻ doanh thu 10/90 [Ledger fixture=yearly-only · identity fixture=MEMBER] — endpoint=admin-revenue; dataset=yearly-only [ID-REVENUE-0023]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 23 |
| 2 | **ID/Mã kiểm thử** | ID-REVENUE-0023 |
| 3 | **Tên kiểm thử** | Báo cáo chia sẻ doanh thu 10/90 [Ledger fixture=yearly-only · identity fixture=MEMBER] — endpoint=admin-revenue; dataset=yearly-only [ID-REVENUE-0023] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Revenue reporting' khi 'Ledger dataset × endpoint/actor' bằng dữ liệu 'endpoint=admin-revenue; dataset=yearly-only'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Ledger fixture=yearly-only; identity fixture=MEMBER |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: GET /api/users/admin-revenue; Admin bearer token; ledger fixture exactly as TestData. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Ledger fixture=yearly-only · identity fixture=MEMBER — endpoint=admin-revenue; dataset=yearly-only]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: Ledger fixture=yearly-only · identity fixture=MEMBER] Fixture values: Ledger fixture=yearly-only; identity fixture=MEMBER; case input: endpoint=admin-revenue; dataset=yearly-only; request/action: GET /api/users/admin-revenue; Admin bearer token; ledger fixture exactly as TestData |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 403. Đối chiếu response với đúng user/role/filter/page hoặc tổng ledger độc lập; không trả dữ liệu profile của user khác và không thay đổi record ngoài scope. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: 403; include only COMPLETED/SUCCESS; 10/90 split; recent rows sorted/capped at 20; no PAN/CVV [Đối chiếu cho biến thể: Ledger fixture=yearly-only · identity fixture=MEMBER — endpoint=admin-revenue; dataset=yearly-only] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: UsersController.GetAdminRevenueStats/GetChefRevenueStats; UserService.LoadCompletedLedgerSnapshotAsync. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 24. ID-REVENUE-0024 — Báo cáo chia sẻ doanh thu 10/90 [Ledger fixture=yearly-only · identity fixture=GUEST] — endpoint=admin-revenue; dataset=yearly-only [ID-REVENUE-0024]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 24 |
| 2 | **ID/Mã kiểm thử** | ID-REVENUE-0024 |
| 3 | **Tên kiểm thử** | Báo cáo chia sẻ doanh thu 10/90 [Ledger fixture=yearly-only · identity fixture=GUEST] — endpoint=admin-revenue; dataset=yearly-only [ID-REVENUE-0024] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Revenue reporting' khi 'Ledger dataset × endpoint/actor' bằng dữ liệu 'endpoint=admin-revenue; dataset=yearly-only'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Ledger fixture=yearly-only; identity fixture=GUEST |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: GET /api/users/admin-revenue; Admin bearer token; ledger fixture exactly as TestData. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Ledger fixture=yearly-only · identity fixture=GUEST — endpoint=admin-revenue; dataset=yearly-only]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: Ledger fixture=yearly-only · identity fixture=GUEST] Fixture values: Ledger fixture=yearly-only; identity fixture=GUEST; case input: endpoint=admin-revenue; dataset=yearly-only; request/action: GET /api/users/admin-revenue; Admin bearer token; ledger fixture exactly as TestData |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 403. Đối chiếu response với đúng user/role/filter/page hoặc tổng ledger độc lập; không trả dữ liệu profile của user khác và không thay đổi record ngoài scope. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: 403; include only COMPLETED/SUCCESS; 10/90 split; recent rows sorted/capped at 20; no PAN/CVV [Đối chiếu cho biến thể: Ledger fixture=yearly-only · identity fixture=GUEST — endpoint=admin-revenue; dataset=yearly-only] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: UsersController.GetAdminRevenueStats/GetChefRevenueStats; UserService.LoadCompletedLedgerSnapshotAsync. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 25. ID-REVENUE-0025 — Báo cáo chia sẻ doanh thu 10/90 [Ledger fixture=yearly-only · identity fixture=anonymous] — endpoint=admin-revenue; dataset=yearly-only [ID-REVENUE-0025]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 25 |
| 2 | **ID/Mã kiểm thử** | ID-REVENUE-0025 |
| 3 | **Tên kiểm thử** | Báo cáo chia sẻ doanh thu 10/90 [Ledger fixture=yearly-only · identity fixture=anonymous] — endpoint=admin-revenue; dataset=yearly-only [ID-REVENUE-0025] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Revenue reporting' khi 'Ledger dataset × endpoint/actor' bằng dữ liệu 'endpoint=admin-revenue; dataset=yearly-only'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Ledger fixture=yearly-only; identity fixture=anonymous |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: GET /api/users/admin-revenue; Admin bearer token; ledger fixture exactly as TestData. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Ledger fixture=yearly-only · identity fixture=anonymous — endpoint=admin-revenue; dataset=yearly-only]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: Ledger fixture=yearly-only · identity fixture=anonymous] Fixture values: Ledger fixture=yearly-only; identity fixture=anonymous; case input: endpoint=admin-revenue; dataset=yearly-only; request/action: GET /api/users/admin-revenue; Admin bearer token; ledger fixture exactly as TestData |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 401. Đối chiếu response với đúng user/role/filter/page hoặc tổng ledger độc lập; không trả dữ liệu profile của user khác và không thay đổi record ngoài scope. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: 401; include only COMPLETED/SUCCESS; 10/90 split; recent rows sorted/capped at 20; no PAN/CVV [Đối chiếu cho biến thể: Ledger fixture=yearly-only · identity fixture=anonymous — endpoint=admin-revenue; dataset=yearly-only] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: UsersController.GetAdminRevenueStats/GetChefRevenueStats; UserService.LoadCompletedLedgerSnapshotAsync. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 26. ID-REVENUE-0026 — Báo cáo chia sẻ doanh thu 10/90 [Ledger fixture=yearly-only · identity fixture=ADMIN] — endpoint=chef-revenue; dataset=yearly-only [ID-REVENUE-0026]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 26 |
| 2 | **ID/Mã kiểm thử** | ID-REVENUE-0026 |
| 3 | **Tên kiểm thử** | Báo cáo chia sẻ doanh thu 10/90 [Ledger fixture=yearly-only · identity fixture=ADMIN] — endpoint=chef-revenue; dataset=yearly-only [ID-REVENUE-0026] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Revenue reporting' khi 'Ledger dataset × endpoint/actor' bằng dữ liệu 'endpoint=chef-revenue; dataset=yearly-only'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Ledger fixture=yearly-only; identity fixture=ADMIN |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: GET /api/users/admin-revenue; Admin bearer token; ledger fixture exactly as TestData. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Ledger fixture=yearly-only · identity fixture=ADMIN — endpoint=chef-revenue; dataset=yearly-only]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: Ledger fixture=yearly-only · identity fixture=ADMIN] Fixture values: Ledger fixture=yearly-only; identity fixture=ADMIN; case input: endpoint=chef-revenue; dataset=yearly-only; request/action: GET /api/users/admin-revenue; Admin bearer token; ledger fixture exactly as TestData |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 200. Đối chiếu response với đúng user/role/filter/page hoặc tổng ledger độc lập; không trả dữ liệu profile của user khác và không thay đổi record ngoài scope. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: 200; platform ledger scope reviewed; include only COMPLETED/SUCCESS; 10/90 split; recent rows sorted/capped at 20; no PAN/CVV [Đối chiếu cho biến thể: Ledger fixture=yearly-only · identity fixture=ADMIN — endpoint=chef-revenue; dataset=yearly-only] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: UsersController.GetAdminRevenueStats/GetChefRevenueStats; UserService.LoadCompletedLedgerSnapshotAsync. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 27. ID-REVENUE-0027 — Báo cáo chia sẻ doanh thu 10/90 [Ledger fixture=yearly-only · identity fixture=CHEF] — endpoint=chef-revenue; dataset=yearly-only [ID-REVENUE-0027]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 27 |
| 2 | **ID/Mã kiểm thử** | ID-REVENUE-0027 |
| 3 | **Tên kiểm thử** | Báo cáo chia sẻ doanh thu 10/90 [Ledger fixture=yearly-only · identity fixture=CHEF] — endpoint=chef-revenue; dataset=yearly-only [ID-REVENUE-0027] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Revenue reporting' khi 'Ledger dataset × endpoint/actor' bằng dữ liệu 'endpoint=chef-revenue; dataset=yearly-only'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Ledger fixture=yearly-only; identity fixture=CHEF |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: GET /api/users/admin-revenue; Admin bearer token; ledger fixture exactly as TestData. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Ledger fixture=yearly-only · identity fixture=CHEF — endpoint=chef-revenue; dataset=yearly-only]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: Ledger fixture=yearly-only · identity fixture=CHEF] Fixture values: Ledger fixture=yearly-only; identity fixture=CHEF; case input: endpoint=chef-revenue; dataset=yearly-only; request/action: GET /api/users/admin-revenue; Admin bearer token; ledger fixture exactly as TestData |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 200. Đối chiếu response với đúng user/role/filter/page hoặc tổng ledger độc lập; không trả dữ liệu profile của user khác và không thay đổi record ngoài scope. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: 200; platform ledger scope reviewed; include only COMPLETED/SUCCESS; 10/90 split; recent rows sorted/capped at 20; no PAN/CVV [Đối chiếu cho biến thể: Ledger fixture=yearly-only · identity fixture=CHEF — endpoint=chef-revenue; dataset=yearly-only] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: UsersController.GetAdminRevenueStats/GetChefRevenueStats; UserService.LoadCompletedLedgerSnapshotAsync. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 28. ID-REVENUE-0028 — Báo cáo chia sẻ doanh thu 10/90 [Ledger fixture=yearly-only · identity fixture=MEMBER] — endpoint=chef-revenue; dataset=yearly-only [ID-REVENUE-0028]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 28 |
| 2 | **ID/Mã kiểm thử** | ID-REVENUE-0028 |
| 3 | **Tên kiểm thử** | Báo cáo chia sẻ doanh thu 10/90 [Ledger fixture=yearly-only · identity fixture=MEMBER] — endpoint=chef-revenue; dataset=yearly-only [ID-REVENUE-0028] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Revenue reporting' khi 'Ledger dataset × endpoint/actor' bằng dữ liệu 'endpoint=chef-revenue; dataset=yearly-only'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Ledger fixture=yearly-only; identity fixture=MEMBER |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: GET /api/users/admin-revenue; Admin bearer token; ledger fixture exactly as TestData. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Ledger fixture=yearly-only · identity fixture=MEMBER — endpoint=chef-revenue; dataset=yearly-only]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: Ledger fixture=yearly-only · identity fixture=MEMBER] Fixture values: Ledger fixture=yearly-only; identity fixture=MEMBER; case input: endpoint=chef-revenue; dataset=yearly-only; request/action: GET /api/users/admin-revenue; Admin bearer token; ledger fixture exactly as TestData |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 403. Đối chiếu response với đúng user/role/filter/page hoặc tổng ledger độc lập; không trả dữ liệu profile của user khác và không thay đổi record ngoài scope. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: 403; include only COMPLETED/SUCCESS; 10/90 split; recent rows sorted/capped at 20; no PAN/CVV [Đối chiếu cho biến thể: Ledger fixture=yearly-only · identity fixture=MEMBER — endpoint=chef-revenue; dataset=yearly-only] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: UsersController.GetAdminRevenueStats/GetChefRevenueStats; UserService.LoadCompletedLedgerSnapshotAsync. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 29. ID-REVENUE-0029 — Báo cáo chia sẻ doanh thu 10/90 [Ledger fixture=yearly-only · identity fixture=GUEST] — endpoint=chef-revenue; dataset=yearly-only [ID-REVENUE-0029]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 29 |
| 2 | **ID/Mã kiểm thử** | ID-REVENUE-0029 |
| 3 | **Tên kiểm thử** | Báo cáo chia sẻ doanh thu 10/90 [Ledger fixture=yearly-only · identity fixture=GUEST] — endpoint=chef-revenue; dataset=yearly-only [ID-REVENUE-0029] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Revenue reporting' khi 'Ledger dataset × endpoint/actor' bằng dữ liệu 'endpoint=chef-revenue; dataset=yearly-only'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Ledger fixture=yearly-only; identity fixture=GUEST |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: GET /api/users/admin-revenue; Admin bearer token; ledger fixture exactly as TestData. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Ledger fixture=yearly-only · identity fixture=GUEST — endpoint=chef-revenue; dataset=yearly-only]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: Ledger fixture=yearly-only · identity fixture=GUEST] Fixture values: Ledger fixture=yearly-only; identity fixture=GUEST; case input: endpoint=chef-revenue; dataset=yearly-only; request/action: GET /api/users/admin-revenue; Admin bearer token; ledger fixture exactly as TestData |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 403. Đối chiếu response với đúng user/role/filter/page hoặc tổng ledger độc lập; không trả dữ liệu profile của user khác và không thay đổi record ngoài scope. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: 403; include only COMPLETED/SUCCESS; 10/90 split; recent rows sorted/capped at 20; no PAN/CVV [Đối chiếu cho biến thể: Ledger fixture=yearly-only · identity fixture=GUEST — endpoint=chef-revenue; dataset=yearly-only] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: UsersController.GetAdminRevenueStats/GetChefRevenueStats; UserService.LoadCompletedLedgerSnapshotAsync. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 30. ID-REVENUE-0030 — Báo cáo chia sẻ doanh thu 10/90 [Ledger fixture=yearly-only · identity fixture=anonymous] — endpoint=chef-revenue; dataset=yearly-only [ID-REVENUE-0030]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 30 |
| 2 | **ID/Mã kiểm thử** | ID-REVENUE-0030 |
| 3 | **Tên kiểm thử** | Báo cáo chia sẻ doanh thu 10/90 [Ledger fixture=yearly-only · identity fixture=anonymous] — endpoint=chef-revenue; dataset=yearly-only [ID-REVENUE-0030] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Revenue reporting' khi 'Ledger dataset × endpoint/actor' bằng dữ liệu 'endpoint=chef-revenue; dataset=yearly-only'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Ledger fixture=yearly-only; identity fixture=anonymous |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: GET /api/users/admin-revenue; Admin bearer token; ledger fixture exactly as TestData. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Ledger fixture=yearly-only · identity fixture=anonymous — endpoint=chef-revenue; dataset=yearly-only]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: Ledger fixture=yearly-only · identity fixture=anonymous] Fixture values: Ledger fixture=yearly-only; identity fixture=anonymous; case input: endpoint=chef-revenue; dataset=yearly-only; request/action: GET /api/users/admin-revenue; Admin bearer token; ledger fixture exactly as TestData |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 401. Đối chiếu response với đúng user/role/filter/page hoặc tổng ledger độc lập; không trả dữ liệu profile của user khác và không thay đổi record ngoài scope. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: 401; include only COMPLETED/SUCCESS; 10/90 split; recent rows sorted/capped at 20; no PAN/CVV [Đối chiếu cho biến thể: Ledger fixture=yearly-only · identity fixture=anonymous — endpoint=chef-revenue; dataset=yearly-only] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: UsersController.GetAdminRevenueStats/GetChefRevenueStats; UserService.LoadCompletedLedgerSnapshotAsync. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 31. ID-REVENUE-0031 — Báo cáo chia sẻ doanh thu 10/90 [identity fixture=ADMIN] — endpoint=admin-revenue; dataset=mixed-success-failed [ID-REVENUE-0031]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 31 |
| 2 | **ID/Mã kiểm thử** | ID-REVENUE-0031 |
| 3 | **Tên kiểm thử** | Báo cáo chia sẻ doanh thu 10/90 [identity fixture=ADMIN] — endpoint=admin-revenue; dataset=mixed-success-failed [ID-REVENUE-0031] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Revenue reporting' khi 'Ledger dataset × endpoint/actor' bằng dữ liệu 'endpoint=admin-revenue; dataset=mixed-success-failed'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Ledger fixture=mixed-success-failed; identity fixture=ADMIN |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: GET /api/users/admin-revenue; Admin bearer token; ledger fixture exactly as TestData. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: identity fixture=ADMIN — endpoint=admin-revenue; dataset=mixed-success-failed]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture values: Ledger fixture=mixed-success-failed; identity fixture=ADMIN; case input: endpoint=admin-revenue; dataset=mixed-success-failed; request/action: GET /api/users/admin-revenue; Admin bearer token; ledger fixture exactly as TestData |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 200. Đối chiếu response với đúng user/role/filter/page hoặc tổng ledger độc lập; không trả dữ liệu profile của user khác và không thay đổi record ngoài scope. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: 200; complete financial summary; include only COMPLETED/SUCCESS; 10/90 split; recent rows sorted/capped at 20; no PAN/CVV [Đối chiếu cho biến thể: identity fixture=ADMIN — endpoint=admin-revenue; dataset=mixed-success-failed] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: UsersController.GetAdminRevenueStats/GetChefRevenueStats; UserService.LoadCompletedLedgerSnapshotAsync. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 32. ID-REVENUE-0032 — Báo cáo chia sẻ doanh thu 10/90 [identity fixture=CHEF] — endpoint=admin-revenue; dataset=mixed-success-failed [ID-REVENUE-0032]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 32 |
| 2 | **ID/Mã kiểm thử** | ID-REVENUE-0032 |
| 3 | **Tên kiểm thử** | Báo cáo chia sẻ doanh thu 10/90 [identity fixture=CHEF] — endpoint=admin-revenue; dataset=mixed-success-failed [ID-REVENUE-0032] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Revenue reporting' khi 'Ledger dataset × endpoint/actor' bằng dữ liệu 'endpoint=admin-revenue; dataset=mixed-success-failed'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Ledger fixture=mixed-success-failed; identity fixture=CHEF |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: GET /api/users/admin-revenue; Admin bearer token; ledger fixture exactly as TestData. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: identity fixture=CHEF — endpoint=admin-revenue; dataset=mixed-success-failed]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture values: Ledger fixture=mixed-success-failed; identity fixture=CHEF; case input: endpoint=admin-revenue; dataset=mixed-success-failed; request/action: GET /api/users/admin-revenue; Admin bearer token; ledger fixture exactly as TestData |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 403. Đối chiếu response với đúng user/role/filter/page hoặc tổng ledger độc lập; không trả dữ liệu profile của user khác và không thay đổi record ngoài scope. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: 403; include only COMPLETED/SUCCESS; 10/90 split; recent rows sorted/capped at 20; no PAN/CVV [Đối chiếu cho biến thể: identity fixture=CHEF — endpoint=admin-revenue; dataset=mixed-success-failed] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: UsersController.GetAdminRevenueStats/GetChefRevenueStats; UserService.LoadCompletedLedgerSnapshotAsync. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 33. ID-REVENUE-0033 — Báo cáo chia sẻ doanh thu 10/90 [identity fixture=MEMBER] — endpoint=admin-revenue; dataset=mixed-success-failed [ID-REVENUE-0033]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 33 |
| 2 | **ID/Mã kiểm thử** | ID-REVENUE-0033 |
| 3 | **Tên kiểm thử** | Báo cáo chia sẻ doanh thu 10/90 [identity fixture=MEMBER] — endpoint=admin-revenue; dataset=mixed-success-failed [ID-REVENUE-0033] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Revenue reporting' khi 'Ledger dataset × endpoint/actor' bằng dữ liệu 'endpoint=admin-revenue; dataset=mixed-success-failed'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Ledger fixture=mixed-success-failed; identity fixture=MEMBER |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: GET /api/users/admin-revenue; Admin bearer token; ledger fixture exactly as TestData. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: identity fixture=MEMBER — endpoint=admin-revenue; dataset=mixed-success-failed]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture values: Ledger fixture=mixed-success-failed; identity fixture=MEMBER; case input: endpoint=admin-revenue; dataset=mixed-success-failed; request/action: GET /api/users/admin-revenue; Admin bearer token; ledger fixture exactly as TestData |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 403. Đối chiếu response với đúng user/role/filter/page hoặc tổng ledger độc lập; không trả dữ liệu profile của user khác và không thay đổi record ngoài scope. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: 403; include only COMPLETED/SUCCESS; 10/90 split; recent rows sorted/capped at 20; no PAN/CVV [Đối chiếu cho biến thể: identity fixture=MEMBER — endpoint=admin-revenue; dataset=mixed-success-failed] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: UsersController.GetAdminRevenueStats/GetChefRevenueStats; UserService.LoadCompletedLedgerSnapshotAsync. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 34. ID-REVENUE-0034 — Báo cáo chia sẻ doanh thu 10/90 [identity fixture=GUEST] — endpoint=admin-revenue; dataset=mixed-success-failed [ID-REVENUE-0034]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 34 |
| 2 | **ID/Mã kiểm thử** | ID-REVENUE-0034 |
| 3 | **Tên kiểm thử** | Báo cáo chia sẻ doanh thu 10/90 [identity fixture=GUEST] — endpoint=admin-revenue; dataset=mixed-success-failed [ID-REVENUE-0034] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Revenue reporting' khi 'Ledger dataset × endpoint/actor' bằng dữ liệu 'endpoint=admin-revenue; dataset=mixed-success-failed'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Ledger fixture=mixed-success-failed; identity fixture=GUEST |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: GET /api/users/admin-revenue; Admin bearer token; ledger fixture exactly as TestData. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: identity fixture=GUEST — endpoint=admin-revenue; dataset=mixed-success-failed]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture values: Ledger fixture=mixed-success-failed; identity fixture=GUEST; case input: endpoint=admin-revenue; dataset=mixed-success-failed; request/action: GET /api/users/admin-revenue; Admin bearer token; ledger fixture exactly as TestData |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 403. Đối chiếu response với đúng user/role/filter/page hoặc tổng ledger độc lập; không trả dữ liệu profile của user khác và không thay đổi record ngoài scope. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: 403; include only COMPLETED/SUCCESS; 10/90 split; recent rows sorted/capped at 20; no PAN/CVV [Đối chiếu cho biến thể: identity fixture=GUEST — endpoint=admin-revenue; dataset=mixed-success-failed] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: UsersController.GetAdminRevenueStats/GetChefRevenueStats; UserService.LoadCompletedLedgerSnapshotAsync. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 35. ID-REVENUE-0035 — Báo cáo chia sẻ doanh thu 10/90 [identity fixture=anonymous] — endpoint=admin-revenue; dataset=mixed-success-failed [ID-REVENUE-0035]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 35 |
| 2 | **ID/Mã kiểm thử** | ID-REVENUE-0035 |
| 3 | **Tên kiểm thử** | Báo cáo chia sẻ doanh thu 10/90 [identity fixture=anonymous] — endpoint=admin-revenue; dataset=mixed-success-failed [ID-REVENUE-0035] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Revenue reporting' khi 'Ledger dataset × endpoint/actor' bằng dữ liệu 'endpoint=admin-revenue; dataset=mixed-success-failed'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Ledger fixture=mixed-success-failed; identity fixture=anonymous |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: GET /api/users/admin-revenue; Admin bearer token; ledger fixture exactly as TestData. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: identity fixture=anonymous — endpoint=admin-revenue; dataset=mixed-success-failed]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture values: Ledger fixture=mixed-success-failed; identity fixture=anonymous; case input: endpoint=admin-revenue; dataset=mixed-success-failed; request/action: GET /api/users/admin-revenue; Admin bearer token; ledger fixture exactly as TestData |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 401. Đối chiếu response với đúng user/role/filter/page hoặc tổng ledger độc lập; không trả dữ liệu profile của user khác và không thay đổi record ngoài scope. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: 401; include only COMPLETED/SUCCESS; 10/90 split; recent rows sorted/capped at 20; no PAN/CVV [Đối chiếu cho biến thể: identity fixture=anonymous — endpoint=admin-revenue; dataset=mixed-success-failed] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: UsersController.GetAdminRevenueStats/GetChefRevenueStats; UserService.LoadCompletedLedgerSnapshotAsync. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 36. ID-REVENUE-0036 — Báo cáo chia sẻ doanh thu 10/90 [identity fixture=ADMIN] — endpoint=chef-revenue; dataset=mixed-success-failed [ID-REVENUE-0036]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 36 |
| 2 | **ID/Mã kiểm thử** | ID-REVENUE-0036 |
| 3 | **Tên kiểm thử** | Báo cáo chia sẻ doanh thu 10/90 [identity fixture=ADMIN] — endpoint=chef-revenue; dataset=mixed-success-failed [ID-REVENUE-0036] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Revenue reporting' khi 'Ledger dataset × endpoint/actor' bằng dữ liệu 'endpoint=chef-revenue; dataset=mixed-success-failed'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Ledger fixture=mixed-success-failed; identity fixture=ADMIN |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: GET /api/users/admin-revenue; Admin bearer token; ledger fixture exactly as TestData. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: identity fixture=ADMIN — endpoint=chef-revenue; dataset=mixed-success-failed]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture values: Ledger fixture=mixed-success-failed; identity fixture=ADMIN; case input: endpoint=chef-revenue; dataset=mixed-success-failed; request/action: GET /api/users/admin-revenue; Admin bearer token; ledger fixture exactly as TestData |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 200. Đối chiếu response với đúng user/role/filter/page hoặc tổng ledger độc lập; không trả dữ liệu profile của user khác và không thay đổi record ngoài scope. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: 200; platform ledger scope reviewed; include only COMPLETED/SUCCESS; 10/90 split; recent rows sorted/capped at 20; no PAN/CVV [Đối chiếu cho biến thể: identity fixture=ADMIN — endpoint=chef-revenue; dataset=mixed-success-failed] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: UsersController.GetAdminRevenueStats/GetChefRevenueStats; UserService.LoadCompletedLedgerSnapshotAsync. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 37. ID-REVENUE-0037 — Báo cáo chia sẻ doanh thu 10/90 [identity fixture=CHEF] — endpoint=chef-revenue; dataset=mixed-success-failed [ID-REVENUE-0037]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 37 |
| 2 | **ID/Mã kiểm thử** | ID-REVENUE-0037 |
| 3 | **Tên kiểm thử** | Báo cáo chia sẻ doanh thu 10/90 [identity fixture=CHEF] — endpoint=chef-revenue; dataset=mixed-success-failed [ID-REVENUE-0037] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Revenue reporting' khi 'Ledger dataset × endpoint/actor' bằng dữ liệu 'endpoint=chef-revenue; dataset=mixed-success-failed'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Ledger fixture=mixed-success-failed; identity fixture=CHEF |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: GET /api/users/admin-revenue; Admin bearer token; ledger fixture exactly as TestData. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: identity fixture=CHEF — endpoint=chef-revenue; dataset=mixed-success-failed]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture values: Ledger fixture=mixed-success-failed; identity fixture=CHEF; case input: endpoint=chef-revenue; dataset=mixed-success-failed; request/action: GET /api/users/admin-revenue; Admin bearer token; ledger fixture exactly as TestData |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 200. Đối chiếu response với đúng user/role/filter/page hoặc tổng ledger độc lập; không trả dữ liệu profile của user khác và không thay đổi record ngoài scope. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: 200; platform ledger scope reviewed; include only COMPLETED/SUCCESS; 10/90 split; recent rows sorted/capped at 20; no PAN/CVV [Đối chiếu cho biến thể: identity fixture=CHEF — endpoint=chef-revenue; dataset=mixed-success-failed] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: UsersController.GetAdminRevenueStats/GetChefRevenueStats; UserService.LoadCompletedLedgerSnapshotAsync. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 38. ID-REVENUE-0038 — Báo cáo chia sẻ doanh thu 10/90 [identity fixture=MEMBER] — endpoint=chef-revenue; dataset=mixed-success-failed [ID-REVENUE-0038]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 38 |
| 2 | **ID/Mã kiểm thử** | ID-REVENUE-0038 |
| 3 | **Tên kiểm thử** | Báo cáo chia sẻ doanh thu 10/90 [identity fixture=MEMBER] — endpoint=chef-revenue; dataset=mixed-success-failed [ID-REVENUE-0038] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Revenue reporting' khi 'Ledger dataset × endpoint/actor' bằng dữ liệu 'endpoint=chef-revenue; dataset=mixed-success-failed'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Ledger fixture=mixed-success-failed; identity fixture=MEMBER |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: GET /api/users/admin-revenue; Admin bearer token; ledger fixture exactly as TestData. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: identity fixture=MEMBER — endpoint=chef-revenue; dataset=mixed-success-failed]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture values: Ledger fixture=mixed-success-failed; identity fixture=MEMBER; case input: endpoint=chef-revenue; dataset=mixed-success-failed; request/action: GET /api/users/admin-revenue; Admin bearer token; ledger fixture exactly as TestData |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 403. Đối chiếu response với đúng user/role/filter/page hoặc tổng ledger độc lập; không trả dữ liệu profile của user khác và không thay đổi record ngoài scope. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: 403; include only COMPLETED/SUCCESS; 10/90 split; recent rows sorted/capped at 20; no PAN/CVV [Đối chiếu cho biến thể: identity fixture=MEMBER — endpoint=chef-revenue; dataset=mixed-success-failed] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: UsersController.GetAdminRevenueStats/GetChefRevenueStats; UserService.LoadCompletedLedgerSnapshotAsync. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 39. ID-REVENUE-0039 — Báo cáo chia sẻ doanh thu 10/90 [identity fixture=GUEST] — endpoint=chef-revenue; dataset=mixed-success-failed [ID-REVENUE-0039]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 39 |
| 2 | **ID/Mã kiểm thử** | ID-REVENUE-0039 |
| 3 | **Tên kiểm thử** | Báo cáo chia sẻ doanh thu 10/90 [identity fixture=GUEST] — endpoint=chef-revenue; dataset=mixed-success-failed [ID-REVENUE-0039] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Revenue reporting' khi 'Ledger dataset × endpoint/actor' bằng dữ liệu 'endpoint=chef-revenue; dataset=mixed-success-failed'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Ledger fixture=mixed-success-failed; identity fixture=GUEST |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: GET /api/users/admin-revenue; Admin bearer token; ledger fixture exactly as TestData. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: identity fixture=GUEST — endpoint=chef-revenue; dataset=mixed-success-failed]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture values: Ledger fixture=mixed-success-failed; identity fixture=GUEST; case input: endpoint=chef-revenue; dataset=mixed-success-failed; request/action: GET /api/users/admin-revenue; Admin bearer token; ledger fixture exactly as TestData |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 403. Đối chiếu response với đúng user/role/filter/page hoặc tổng ledger độc lập; không trả dữ liệu profile của user khác và không thay đổi record ngoài scope. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: 403; include only COMPLETED/SUCCESS; 10/90 split; recent rows sorted/capped at 20; no PAN/CVV [Đối chiếu cho biến thể: identity fixture=GUEST — endpoint=chef-revenue; dataset=mixed-success-failed] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: UsersController.GetAdminRevenueStats/GetChefRevenueStats; UserService.LoadCompletedLedgerSnapshotAsync. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 40. ID-REVENUE-0040 — Báo cáo chia sẻ doanh thu 10/90 [identity fixture=anonymous] — endpoint=chef-revenue; dataset=mixed-success-failed [ID-REVENUE-0040]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 40 |
| 2 | **ID/Mã kiểm thử** | ID-REVENUE-0040 |
| 3 | **Tên kiểm thử** | Báo cáo chia sẻ doanh thu 10/90 [identity fixture=anonymous] — endpoint=chef-revenue; dataset=mixed-success-failed [ID-REVENUE-0040] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Revenue reporting' khi 'Ledger dataset × endpoint/actor' bằng dữ liệu 'endpoint=chef-revenue; dataset=mixed-success-failed'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Ledger fixture=mixed-success-failed; identity fixture=anonymous |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: GET /api/users/admin-revenue; Admin bearer token; ledger fixture exactly as TestData. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: identity fixture=anonymous — endpoint=chef-revenue; dataset=mixed-success-failed]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture values: Ledger fixture=mixed-success-failed; identity fixture=anonymous; case input: endpoint=chef-revenue; dataset=mixed-success-failed; request/action: GET /api/users/admin-revenue; Admin bearer token; ledger fixture exactly as TestData |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 401. Đối chiếu response với đúng user/role/filter/page hoặc tổng ledger độc lập; không trả dữ liệu profile của user khác và không thay đổi record ngoài scope. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: 401; include only COMPLETED/SUCCESS; 10/90 split; recent rows sorted/capped at 20; no PAN/CVV [Đối chiếu cho biến thể: identity fixture=anonymous — endpoint=chef-revenue; dataset=mixed-success-failed] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: UsersController.GetAdminRevenueStats/GetChefRevenueStats; UserService.LoadCompletedLedgerSnapshotAsync. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 41. ID-REVENUE-0041 — Báo cáo chia sẻ doanh thu 10/90 [identity fixture=ADMIN] — endpoint=admin-revenue; dataset=active-and-expired-members [ID-REVENUE-0041]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 41 |
| 2 | **ID/Mã kiểm thử** | ID-REVENUE-0041 |
| 3 | **Tên kiểm thử** | Báo cáo chia sẻ doanh thu 10/90 [identity fixture=ADMIN] — endpoint=admin-revenue; dataset=active-and-expired-members [ID-REVENUE-0041] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Revenue reporting' khi 'Ledger dataset × endpoint/actor' bằng dữ liệu 'endpoint=admin-revenue; dataset=active-and-expired-members'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Ledger fixture=active-and-expired-members; identity fixture=ADMIN |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: GET /api/users/admin-revenue; Admin bearer token; ledger fixture exactly as TestData. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: identity fixture=ADMIN — endpoint=admin-revenue; dataset=active-and-expired-members]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture values: Ledger fixture=active-and-expired-members; identity fixture=ADMIN; case input: endpoint=admin-revenue; dataset=active-and-expired-members; request/action: GET /api/users/admin-revenue; Admin bearer token; ledger fixture exactly as TestData |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 200. Đối chiếu response với đúng user/role/filter/page hoặc tổng ledger độc lập; không trả dữ liệu profile của user khác và không thay đổi record ngoài scope. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: 200; complete financial summary; include only COMPLETED/SUCCESS; 10/90 split; recent rows sorted/capped at 20; no PAN/CVV [Đối chiếu cho biến thể: identity fixture=ADMIN — endpoint=admin-revenue; dataset=active-and-expired-members] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: UsersController.GetAdminRevenueStats/GetChefRevenueStats; UserService.LoadCompletedLedgerSnapshotAsync. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 42. ID-REVENUE-0042 — Báo cáo chia sẻ doanh thu 10/90 [identity fixture=CHEF] — endpoint=admin-revenue; dataset=active-and-expired-members [ID-REVENUE-0042]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 42 |
| 2 | **ID/Mã kiểm thử** | ID-REVENUE-0042 |
| 3 | **Tên kiểm thử** | Báo cáo chia sẻ doanh thu 10/90 [identity fixture=CHEF] — endpoint=admin-revenue; dataset=active-and-expired-members [ID-REVENUE-0042] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Revenue reporting' khi 'Ledger dataset × endpoint/actor' bằng dữ liệu 'endpoint=admin-revenue; dataset=active-and-expired-members'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Ledger fixture=active-and-expired-members; identity fixture=CHEF |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: GET /api/users/admin-revenue; Admin bearer token; ledger fixture exactly as TestData. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: identity fixture=CHEF — endpoint=admin-revenue; dataset=active-and-expired-members]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture values: Ledger fixture=active-and-expired-members; identity fixture=CHEF; case input: endpoint=admin-revenue; dataset=active-and-expired-members; request/action: GET /api/users/admin-revenue; Admin bearer token; ledger fixture exactly as TestData |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 403. Đối chiếu response với đúng user/role/filter/page hoặc tổng ledger độc lập; không trả dữ liệu profile của user khác và không thay đổi record ngoài scope. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: 403; include only COMPLETED/SUCCESS; 10/90 split; recent rows sorted/capped at 20; no PAN/CVV [Đối chiếu cho biến thể: identity fixture=CHEF — endpoint=admin-revenue; dataset=active-and-expired-members] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: UsersController.GetAdminRevenueStats/GetChefRevenueStats; UserService.LoadCompletedLedgerSnapshotAsync. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 43. ID-REVENUE-0043 — Báo cáo chia sẻ doanh thu 10/90 [identity fixture=MEMBER] — endpoint=admin-revenue; dataset=active-and-expired-members [ID-REVENUE-0043]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 43 |
| 2 | **ID/Mã kiểm thử** | ID-REVENUE-0043 |
| 3 | **Tên kiểm thử** | Báo cáo chia sẻ doanh thu 10/90 [identity fixture=MEMBER] — endpoint=admin-revenue; dataset=active-and-expired-members [ID-REVENUE-0043] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Revenue reporting' khi 'Ledger dataset × endpoint/actor' bằng dữ liệu 'endpoint=admin-revenue; dataset=active-and-expired-members'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Ledger fixture=active-and-expired-members; identity fixture=MEMBER |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: GET /api/users/admin-revenue; Admin bearer token; ledger fixture exactly as TestData. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: identity fixture=MEMBER — endpoint=admin-revenue; dataset=active-and-expired-members]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture values: Ledger fixture=active-and-expired-members; identity fixture=MEMBER; case input: endpoint=admin-revenue; dataset=active-and-expired-members; request/action: GET /api/users/admin-revenue; Admin bearer token; ledger fixture exactly as TestData |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 403. Đối chiếu response với đúng user/role/filter/page hoặc tổng ledger độc lập; không trả dữ liệu profile của user khác và không thay đổi record ngoài scope. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: 403; include only COMPLETED/SUCCESS; 10/90 split; recent rows sorted/capped at 20; no PAN/CVV [Đối chiếu cho biến thể: identity fixture=MEMBER — endpoint=admin-revenue; dataset=active-and-expired-members] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: UsersController.GetAdminRevenueStats/GetChefRevenueStats; UserService.LoadCompletedLedgerSnapshotAsync. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 44. ID-REVENUE-0044 — Báo cáo chia sẻ doanh thu 10/90 [identity fixture=GUEST] — endpoint=admin-revenue; dataset=active-and-expired-members [ID-REVENUE-0044]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 44 |
| 2 | **ID/Mã kiểm thử** | ID-REVENUE-0044 |
| 3 | **Tên kiểm thử** | Báo cáo chia sẻ doanh thu 10/90 [identity fixture=GUEST] — endpoint=admin-revenue; dataset=active-and-expired-members [ID-REVENUE-0044] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Revenue reporting' khi 'Ledger dataset × endpoint/actor' bằng dữ liệu 'endpoint=admin-revenue; dataset=active-and-expired-members'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Ledger fixture=active-and-expired-members; identity fixture=GUEST |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: GET /api/users/admin-revenue; Admin bearer token; ledger fixture exactly as TestData. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: identity fixture=GUEST — endpoint=admin-revenue; dataset=active-and-expired-members]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture values: Ledger fixture=active-and-expired-members; identity fixture=GUEST; case input: endpoint=admin-revenue; dataset=active-and-expired-members; request/action: GET /api/users/admin-revenue; Admin bearer token; ledger fixture exactly as TestData |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 403. Đối chiếu response với đúng user/role/filter/page hoặc tổng ledger độc lập; không trả dữ liệu profile của user khác và không thay đổi record ngoài scope. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: 403; include only COMPLETED/SUCCESS; 10/90 split; recent rows sorted/capped at 20; no PAN/CVV [Đối chiếu cho biến thể: identity fixture=GUEST — endpoint=admin-revenue; dataset=active-and-expired-members] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: UsersController.GetAdminRevenueStats/GetChefRevenueStats; UserService.LoadCompletedLedgerSnapshotAsync. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 45. ID-REVENUE-0045 — Báo cáo chia sẻ doanh thu 10/90 [identity fixture=anonymous] — endpoint=admin-revenue; dataset=active-and-expired-members [ID-REVENUE-0045]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 45 |
| 2 | **ID/Mã kiểm thử** | ID-REVENUE-0045 |
| 3 | **Tên kiểm thử** | Báo cáo chia sẻ doanh thu 10/90 [identity fixture=anonymous] — endpoint=admin-revenue; dataset=active-and-expired-members [ID-REVENUE-0045] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Revenue reporting' khi 'Ledger dataset × endpoint/actor' bằng dữ liệu 'endpoint=admin-revenue; dataset=active-and-expired-members'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Ledger fixture=active-and-expired-members; identity fixture=anonymous |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: GET /api/users/admin-revenue; Admin bearer token; ledger fixture exactly as TestData. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: identity fixture=anonymous — endpoint=admin-revenue; dataset=active-and-expired-members]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture values: Ledger fixture=active-and-expired-members; identity fixture=anonymous; case input: endpoint=admin-revenue; dataset=active-and-expired-members; request/action: GET /api/users/admin-revenue; Admin bearer token; ledger fixture exactly as TestData |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 401. Đối chiếu response với đúng user/role/filter/page hoặc tổng ledger độc lập; không trả dữ liệu profile của user khác và không thay đổi record ngoài scope. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: 401; include only COMPLETED/SUCCESS; 10/90 split; recent rows sorted/capped at 20; no PAN/CVV [Đối chiếu cho biến thể: identity fixture=anonymous — endpoint=admin-revenue; dataset=active-and-expired-members] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: UsersController.GetAdminRevenueStats/GetChefRevenueStats; UserService.LoadCompletedLedgerSnapshotAsync. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 46. ID-REVENUE-0046 — Báo cáo chia sẻ doanh thu 10/90 [identity fixture=ADMIN] — endpoint=chef-revenue; dataset=active-and-expired-members [ID-REVENUE-0046]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 46 |
| 2 | **ID/Mã kiểm thử** | ID-REVENUE-0046 |
| 3 | **Tên kiểm thử** | Báo cáo chia sẻ doanh thu 10/90 [identity fixture=ADMIN] — endpoint=chef-revenue; dataset=active-and-expired-members [ID-REVENUE-0046] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Revenue reporting' khi 'Ledger dataset × endpoint/actor' bằng dữ liệu 'endpoint=chef-revenue; dataset=active-and-expired-members'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Ledger fixture=active-and-expired-members; identity fixture=ADMIN |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: GET /api/users/admin-revenue; Admin bearer token; ledger fixture exactly as TestData. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: identity fixture=ADMIN — endpoint=chef-revenue; dataset=active-and-expired-members]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture values: Ledger fixture=active-and-expired-members; identity fixture=ADMIN; case input: endpoint=chef-revenue; dataset=active-and-expired-members; request/action: GET /api/users/admin-revenue; Admin bearer token; ledger fixture exactly as TestData |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 200. Đối chiếu response với đúng user/role/filter/page hoặc tổng ledger độc lập; không trả dữ liệu profile của user khác và không thay đổi record ngoài scope. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: 200; platform ledger scope reviewed; include only COMPLETED/SUCCESS; 10/90 split; recent rows sorted/capped at 20; no PAN/CVV [Đối chiếu cho biến thể: identity fixture=ADMIN — endpoint=chef-revenue; dataset=active-and-expired-members] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: UsersController.GetAdminRevenueStats/GetChefRevenueStats; UserService.LoadCompletedLedgerSnapshotAsync. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 47. ID-REVENUE-0047 — Báo cáo chia sẻ doanh thu 10/90 [identity fixture=CHEF] — endpoint=chef-revenue; dataset=active-and-expired-members [ID-REVENUE-0047]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 47 |
| 2 | **ID/Mã kiểm thử** | ID-REVENUE-0047 |
| 3 | **Tên kiểm thử** | Báo cáo chia sẻ doanh thu 10/90 [identity fixture=CHEF] — endpoint=chef-revenue; dataset=active-and-expired-members [ID-REVENUE-0047] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Revenue reporting' khi 'Ledger dataset × endpoint/actor' bằng dữ liệu 'endpoint=chef-revenue; dataset=active-and-expired-members'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Ledger fixture=active-and-expired-members; identity fixture=CHEF |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: GET /api/users/admin-revenue; Admin bearer token; ledger fixture exactly as TestData. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: identity fixture=CHEF — endpoint=chef-revenue; dataset=active-and-expired-members]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture values: Ledger fixture=active-and-expired-members; identity fixture=CHEF; case input: endpoint=chef-revenue; dataset=active-and-expired-members; request/action: GET /api/users/admin-revenue; Admin bearer token; ledger fixture exactly as TestData |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 200. Đối chiếu response với đúng user/role/filter/page hoặc tổng ledger độc lập; không trả dữ liệu profile của user khác và không thay đổi record ngoài scope. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: 200; platform ledger scope reviewed; include only COMPLETED/SUCCESS; 10/90 split; recent rows sorted/capped at 20; no PAN/CVV [Đối chiếu cho biến thể: identity fixture=CHEF — endpoint=chef-revenue; dataset=active-and-expired-members] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: UsersController.GetAdminRevenueStats/GetChefRevenueStats; UserService.LoadCompletedLedgerSnapshotAsync. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 48. ID-REVENUE-0048 — Báo cáo chia sẻ doanh thu 10/90 [identity fixture=MEMBER] — endpoint=chef-revenue; dataset=active-and-expired-members [ID-REVENUE-0048]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 48 |
| 2 | **ID/Mã kiểm thử** | ID-REVENUE-0048 |
| 3 | **Tên kiểm thử** | Báo cáo chia sẻ doanh thu 10/90 [identity fixture=MEMBER] — endpoint=chef-revenue; dataset=active-and-expired-members [ID-REVENUE-0048] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Revenue reporting' khi 'Ledger dataset × endpoint/actor' bằng dữ liệu 'endpoint=chef-revenue; dataset=active-and-expired-members'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Ledger fixture=active-and-expired-members; identity fixture=MEMBER |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: GET /api/users/admin-revenue; Admin bearer token; ledger fixture exactly as TestData. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: identity fixture=MEMBER — endpoint=chef-revenue; dataset=active-and-expired-members]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture values: Ledger fixture=active-and-expired-members; identity fixture=MEMBER; case input: endpoint=chef-revenue; dataset=active-and-expired-members; request/action: GET /api/users/admin-revenue; Admin bearer token; ledger fixture exactly as TestData |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 403. Đối chiếu response với đúng user/role/filter/page hoặc tổng ledger độc lập; không trả dữ liệu profile của user khác và không thay đổi record ngoài scope. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: 403; include only COMPLETED/SUCCESS; 10/90 split; recent rows sorted/capped at 20; no PAN/CVV [Đối chiếu cho biến thể: identity fixture=MEMBER — endpoint=chef-revenue; dataset=active-and-expired-members] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: UsersController.GetAdminRevenueStats/GetChefRevenueStats; UserService.LoadCompletedLedgerSnapshotAsync. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 49. ID-REVENUE-0049 — Báo cáo chia sẻ doanh thu 10/90 [identity fixture=GUEST] — endpoint=chef-revenue; dataset=active-and-expired-members [ID-REVENUE-0049]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 49 |
| 2 | **ID/Mã kiểm thử** | ID-REVENUE-0049 |
| 3 | **Tên kiểm thử** | Báo cáo chia sẻ doanh thu 10/90 [identity fixture=GUEST] — endpoint=chef-revenue; dataset=active-and-expired-members [ID-REVENUE-0049] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Revenue reporting' khi 'Ledger dataset × endpoint/actor' bằng dữ liệu 'endpoint=chef-revenue; dataset=active-and-expired-members'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Ledger fixture=active-and-expired-members; identity fixture=GUEST |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: GET /api/users/admin-revenue; Admin bearer token; ledger fixture exactly as TestData. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: identity fixture=GUEST — endpoint=chef-revenue; dataset=active-and-expired-members]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture values: Ledger fixture=active-and-expired-members; identity fixture=GUEST; case input: endpoint=chef-revenue; dataset=active-and-expired-members; request/action: GET /api/users/admin-revenue; Admin bearer token; ledger fixture exactly as TestData |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 403. Đối chiếu response với đúng user/role/filter/page hoặc tổng ledger độc lập; không trả dữ liệu profile của user khác và không thay đổi record ngoài scope. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: 403; include only COMPLETED/SUCCESS; 10/90 split; recent rows sorted/capped at 20; no PAN/CVV [Đối chiếu cho biến thể: identity fixture=GUEST — endpoint=chef-revenue; dataset=active-and-expired-members] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: UsersController.GetAdminRevenueStats/GetChefRevenueStats; UserService.LoadCompletedLedgerSnapshotAsync. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 50. ID-REVENUE-0050 — Báo cáo chia sẻ doanh thu 10/90 [identity fixture=anonymous] — endpoint=chef-revenue; dataset=active-and-expired-members [ID-REVENUE-0050]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 50 |
| 2 | **ID/Mã kiểm thử** | ID-REVENUE-0050 |
| 3 | **Tên kiểm thử** | Báo cáo chia sẻ doanh thu 10/90 [identity fixture=anonymous] — endpoint=chef-revenue; dataset=active-and-expired-members [ID-REVENUE-0050] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Revenue reporting' khi 'Ledger dataset × endpoint/actor' bằng dữ liệu 'endpoint=chef-revenue; dataset=active-and-expired-members'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Ledger fixture=active-and-expired-members; identity fixture=anonymous |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: GET /api/users/admin-revenue; Admin bearer token; ledger fixture exactly as TestData. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: identity fixture=anonymous — endpoint=chef-revenue; dataset=active-and-expired-members]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture values: Ledger fixture=active-and-expired-members; identity fixture=anonymous; case input: endpoint=chef-revenue; dataset=active-and-expired-members; request/action: GET /api/users/admin-revenue; Admin bearer token; ledger fixture exactly as TestData |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 401. Đối chiếu response với đúng user/role/filter/page hoặc tổng ledger độc lập; không trả dữ liệu profile của user khác và không thay đổi record ngoài scope. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: 401; include only COMPLETED/SUCCESS; 10/90 split; recent rows sorted/capped at 20; no PAN/CVV [Đối chiếu cho biến thể: identity fixture=anonymous — endpoint=chef-revenue; dataset=active-and-expired-members] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: UsersController.GetAdminRevenueStats/GetChefRevenueStats; UserService.LoadCompletedLedgerSnapshotAsync. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 51. ID-REVENUE-0051 — Báo cáo chia sẻ doanh thu 10/90 [identity fixture=ADMIN] — endpoint=admin-revenue; dataset=25-recent-transactions [ID-REVENUE-0051]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 51 |
| 2 | **ID/Mã kiểm thử** | ID-REVENUE-0051 |
| 3 | **Tên kiểm thử** | Báo cáo chia sẻ doanh thu 10/90 [identity fixture=ADMIN] — endpoint=admin-revenue; dataset=25-recent-transactions [ID-REVENUE-0051] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Revenue reporting' khi 'Ledger dataset × endpoint/actor' bằng dữ liệu 'endpoint=admin-revenue; dataset=25-recent-transactions'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Ledger fixture=25-recent-transactions; identity fixture=ADMIN |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: GET /api/users/admin-revenue; Admin bearer token; ledger fixture exactly as TestData. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: identity fixture=ADMIN — endpoint=admin-revenue; dataset=25-recent-transactions]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture values: Ledger fixture=25-recent-transactions; identity fixture=ADMIN; case input: endpoint=admin-revenue; dataset=25-recent-transactions; request/action: GET /api/users/admin-revenue; Admin bearer token; ledger fixture exactly as TestData |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 200. Đối chiếu response với đúng user/role/filter/page hoặc tổng ledger độc lập; không trả dữ liệu profile của user khác và không thay đổi record ngoài scope. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: 200; complete financial summary; include only COMPLETED/SUCCESS; 10/90 split; recent rows sorted/capped at 20; no PAN/CVV [Đối chiếu cho biến thể: identity fixture=ADMIN — endpoint=admin-revenue; dataset=25-recent-transactions] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: UsersController.GetAdminRevenueStats/GetChefRevenueStats; UserService.LoadCompletedLedgerSnapshotAsync. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 52. ID-REVENUE-0052 — Báo cáo chia sẻ doanh thu 10/90 [identity fixture=CHEF] — endpoint=admin-revenue; dataset=25-recent-transactions [ID-REVENUE-0052]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 52 |
| 2 | **ID/Mã kiểm thử** | ID-REVENUE-0052 |
| 3 | **Tên kiểm thử** | Báo cáo chia sẻ doanh thu 10/90 [identity fixture=CHEF] — endpoint=admin-revenue; dataset=25-recent-transactions [ID-REVENUE-0052] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Revenue reporting' khi 'Ledger dataset × endpoint/actor' bằng dữ liệu 'endpoint=admin-revenue; dataset=25-recent-transactions'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Ledger fixture=25-recent-transactions; identity fixture=CHEF |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: GET /api/users/admin-revenue; Admin bearer token; ledger fixture exactly as TestData. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: identity fixture=CHEF — endpoint=admin-revenue; dataset=25-recent-transactions]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture values: Ledger fixture=25-recent-transactions; identity fixture=CHEF; case input: endpoint=admin-revenue; dataset=25-recent-transactions; request/action: GET /api/users/admin-revenue; Admin bearer token; ledger fixture exactly as TestData |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 403. Đối chiếu response với đúng user/role/filter/page hoặc tổng ledger độc lập; không trả dữ liệu profile của user khác và không thay đổi record ngoài scope. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: 403; include only COMPLETED/SUCCESS; 10/90 split; recent rows sorted/capped at 20; no PAN/CVV [Đối chiếu cho biến thể: identity fixture=CHEF — endpoint=admin-revenue; dataset=25-recent-transactions] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: UsersController.GetAdminRevenueStats/GetChefRevenueStats; UserService.LoadCompletedLedgerSnapshotAsync. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 53. ID-REVENUE-0053 — Báo cáo chia sẻ doanh thu 10/90 [identity fixture=MEMBER] — endpoint=admin-revenue; dataset=25-recent-transactions [ID-REVENUE-0053]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 53 |
| 2 | **ID/Mã kiểm thử** | ID-REVENUE-0053 |
| 3 | **Tên kiểm thử** | Báo cáo chia sẻ doanh thu 10/90 [identity fixture=MEMBER] — endpoint=admin-revenue; dataset=25-recent-transactions [ID-REVENUE-0053] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Revenue reporting' khi 'Ledger dataset × endpoint/actor' bằng dữ liệu 'endpoint=admin-revenue; dataset=25-recent-transactions'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Ledger fixture=25-recent-transactions; identity fixture=MEMBER |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: GET /api/users/admin-revenue; Admin bearer token; ledger fixture exactly as TestData. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: identity fixture=MEMBER — endpoint=admin-revenue; dataset=25-recent-transactions]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture values: Ledger fixture=25-recent-transactions; identity fixture=MEMBER; case input: endpoint=admin-revenue; dataset=25-recent-transactions; request/action: GET /api/users/admin-revenue; Admin bearer token; ledger fixture exactly as TestData |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 403. Đối chiếu response với đúng user/role/filter/page hoặc tổng ledger độc lập; không trả dữ liệu profile của user khác và không thay đổi record ngoài scope. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: 403; include only COMPLETED/SUCCESS; 10/90 split; recent rows sorted/capped at 20; no PAN/CVV [Đối chiếu cho biến thể: identity fixture=MEMBER — endpoint=admin-revenue; dataset=25-recent-transactions] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: UsersController.GetAdminRevenueStats/GetChefRevenueStats; UserService.LoadCompletedLedgerSnapshotAsync. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 54. ID-REVENUE-0054 — Báo cáo chia sẻ doanh thu 10/90 [identity fixture=GUEST] — endpoint=admin-revenue; dataset=25-recent-transactions [ID-REVENUE-0054]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 54 |
| 2 | **ID/Mã kiểm thử** | ID-REVENUE-0054 |
| 3 | **Tên kiểm thử** | Báo cáo chia sẻ doanh thu 10/90 [identity fixture=GUEST] — endpoint=admin-revenue; dataset=25-recent-transactions [ID-REVENUE-0054] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Revenue reporting' khi 'Ledger dataset × endpoint/actor' bằng dữ liệu 'endpoint=admin-revenue; dataset=25-recent-transactions'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Ledger fixture=25-recent-transactions; identity fixture=GUEST |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: GET /api/users/admin-revenue; Admin bearer token; ledger fixture exactly as TestData. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: identity fixture=GUEST — endpoint=admin-revenue; dataset=25-recent-transactions]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture values: Ledger fixture=25-recent-transactions; identity fixture=GUEST; case input: endpoint=admin-revenue; dataset=25-recent-transactions; request/action: GET /api/users/admin-revenue; Admin bearer token; ledger fixture exactly as TestData |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 403. Đối chiếu response với đúng user/role/filter/page hoặc tổng ledger độc lập; không trả dữ liệu profile của user khác và không thay đổi record ngoài scope. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: 403; include only COMPLETED/SUCCESS; 10/90 split; recent rows sorted/capped at 20; no PAN/CVV [Đối chiếu cho biến thể: identity fixture=GUEST — endpoint=admin-revenue; dataset=25-recent-transactions] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: UsersController.GetAdminRevenueStats/GetChefRevenueStats; UserService.LoadCompletedLedgerSnapshotAsync. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 55. ID-REVENUE-0055 — Báo cáo chia sẻ doanh thu 10/90 [identity fixture=anonymous] — endpoint=admin-revenue; dataset=25-recent-transactions [ID-REVENUE-0055]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 55 |
| 2 | **ID/Mã kiểm thử** | ID-REVENUE-0055 |
| 3 | **Tên kiểm thử** | Báo cáo chia sẻ doanh thu 10/90 [identity fixture=anonymous] — endpoint=admin-revenue; dataset=25-recent-transactions [ID-REVENUE-0055] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Revenue reporting' khi 'Ledger dataset × endpoint/actor' bằng dữ liệu 'endpoint=admin-revenue; dataset=25-recent-transactions'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Ledger fixture=25-recent-transactions; identity fixture=anonymous |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: GET /api/users/admin-revenue; Admin bearer token; ledger fixture exactly as TestData. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: identity fixture=anonymous — endpoint=admin-revenue; dataset=25-recent-transactions]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture values: Ledger fixture=25-recent-transactions; identity fixture=anonymous; case input: endpoint=admin-revenue; dataset=25-recent-transactions; request/action: GET /api/users/admin-revenue; Admin bearer token; ledger fixture exactly as TestData |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 401. Đối chiếu response với đúng user/role/filter/page hoặc tổng ledger độc lập; không trả dữ liệu profile của user khác và không thay đổi record ngoài scope. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: 401; include only COMPLETED/SUCCESS; 10/90 split; recent rows sorted/capped at 20; no PAN/CVV [Đối chiếu cho biến thể: identity fixture=anonymous — endpoint=admin-revenue; dataset=25-recent-transactions] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: UsersController.GetAdminRevenueStats/GetChefRevenueStats; UserService.LoadCompletedLedgerSnapshotAsync. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 56. ID-REVENUE-0056 — Báo cáo chia sẻ doanh thu 10/90 [identity fixture=ADMIN] — endpoint=chef-revenue; dataset=25-recent-transactions [ID-REVENUE-0056]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 56 |
| 2 | **ID/Mã kiểm thử** | ID-REVENUE-0056 |
| 3 | **Tên kiểm thử** | Báo cáo chia sẻ doanh thu 10/90 [identity fixture=ADMIN] — endpoint=chef-revenue; dataset=25-recent-transactions [ID-REVENUE-0056] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Revenue reporting' khi 'Ledger dataset × endpoint/actor' bằng dữ liệu 'endpoint=chef-revenue; dataset=25-recent-transactions'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Ledger fixture=25-recent-transactions; identity fixture=ADMIN |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: GET /api/users/admin-revenue; Admin bearer token; ledger fixture exactly as TestData. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: identity fixture=ADMIN — endpoint=chef-revenue; dataset=25-recent-transactions]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture values: Ledger fixture=25-recent-transactions; identity fixture=ADMIN; case input: endpoint=chef-revenue; dataset=25-recent-transactions; request/action: GET /api/users/admin-revenue; Admin bearer token; ledger fixture exactly as TestData |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 200. Đối chiếu response với đúng user/role/filter/page hoặc tổng ledger độc lập; không trả dữ liệu profile của user khác và không thay đổi record ngoài scope. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: 200; platform ledger scope reviewed; include only COMPLETED/SUCCESS; 10/90 split; recent rows sorted/capped at 20; no PAN/CVV [Đối chiếu cho biến thể: identity fixture=ADMIN — endpoint=chef-revenue; dataset=25-recent-transactions] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: UsersController.GetAdminRevenueStats/GetChefRevenueStats; UserService.LoadCompletedLedgerSnapshotAsync. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 57. ID-REVENUE-0057 — Báo cáo chia sẻ doanh thu 10/90 [identity fixture=CHEF] — endpoint=chef-revenue; dataset=25-recent-transactions [ID-REVENUE-0057]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 57 |
| 2 | **ID/Mã kiểm thử** | ID-REVENUE-0057 |
| 3 | **Tên kiểm thử** | Báo cáo chia sẻ doanh thu 10/90 [identity fixture=CHEF] — endpoint=chef-revenue; dataset=25-recent-transactions [ID-REVENUE-0057] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Revenue reporting' khi 'Ledger dataset × endpoint/actor' bằng dữ liệu 'endpoint=chef-revenue; dataset=25-recent-transactions'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Ledger fixture=25-recent-transactions; identity fixture=CHEF |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: GET /api/users/admin-revenue; Admin bearer token; ledger fixture exactly as TestData. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: identity fixture=CHEF — endpoint=chef-revenue; dataset=25-recent-transactions]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture values: Ledger fixture=25-recent-transactions; identity fixture=CHEF; case input: endpoint=chef-revenue; dataset=25-recent-transactions; request/action: GET /api/users/admin-revenue; Admin bearer token; ledger fixture exactly as TestData |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 200. Đối chiếu response với đúng user/role/filter/page hoặc tổng ledger độc lập; không trả dữ liệu profile của user khác và không thay đổi record ngoài scope. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: 200; platform ledger scope reviewed; include only COMPLETED/SUCCESS; 10/90 split; recent rows sorted/capped at 20; no PAN/CVV [Đối chiếu cho biến thể: identity fixture=CHEF — endpoint=chef-revenue; dataset=25-recent-transactions] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: UsersController.GetAdminRevenueStats/GetChefRevenueStats; UserService.LoadCompletedLedgerSnapshotAsync. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 58. ID-REVENUE-0058 — Báo cáo chia sẻ doanh thu 10/90 [identity fixture=MEMBER] — endpoint=chef-revenue; dataset=25-recent-transactions [ID-REVENUE-0058]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 58 |
| 2 | **ID/Mã kiểm thử** | ID-REVENUE-0058 |
| 3 | **Tên kiểm thử** | Báo cáo chia sẻ doanh thu 10/90 [identity fixture=MEMBER] — endpoint=chef-revenue; dataset=25-recent-transactions [ID-REVENUE-0058] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Revenue reporting' khi 'Ledger dataset × endpoint/actor' bằng dữ liệu 'endpoint=chef-revenue; dataset=25-recent-transactions'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Ledger fixture=25-recent-transactions; identity fixture=MEMBER |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: GET /api/users/admin-revenue; Admin bearer token; ledger fixture exactly as TestData. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: identity fixture=MEMBER — endpoint=chef-revenue; dataset=25-recent-transactions]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture values: Ledger fixture=25-recent-transactions; identity fixture=MEMBER; case input: endpoint=chef-revenue; dataset=25-recent-transactions; request/action: GET /api/users/admin-revenue; Admin bearer token; ledger fixture exactly as TestData |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 403. Đối chiếu response với đúng user/role/filter/page hoặc tổng ledger độc lập; không trả dữ liệu profile của user khác và không thay đổi record ngoài scope. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: 403; include only COMPLETED/SUCCESS; 10/90 split; recent rows sorted/capped at 20; no PAN/CVV [Đối chiếu cho biến thể: identity fixture=MEMBER — endpoint=chef-revenue; dataset=25-recent-transactions] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: UsersController.GetAdminRevenueStats/GetChefRevenueStats; UserService.LoadCompletedLedgerSnapshotAsync. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 59. ID-REVENUE-0059 — Báo cáo chia sẻ doanh thu 10/90 [identity fixture=GUEST] — endpoint=chef-revenue; dataset=25-recent-transactions [ID-REVENUE-0059]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 59 |
| 2 | **ID/Mã kiểm thử** | ID-REVENUE-0059 |
| 3 | **Tên kiểm thử** | Báo cáo chia sẻ doanh thu 10/90 [identity fixture=GUEST] — endpoint=chef-revenue; dataset=25-recent-transactions [ID-REVENUE-0059] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Revenue reporting' khi 'Ledger dataset × endpoint/actor' bằng dữ liệu 'endpoint=chef-revenue; dataset=25-recent-transactions'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Ledger fixture=25-recent-transactions; identity fixture=GUEST |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: GET /api/users/admin-revenue; Admin bearer token; ledger fixture exactly as TestData. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: identity fixture=GUEST — endpoint=chef-revenue; dataset=25-recent-transactions]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture values: Ledger fixture=25-recent-transactions; identity fixture=GUEST; case input: endpoint=chef-revenue; dataset=25-recent-transactions; request/action: GET /api/users/admin-revenue; Admin bearer token; ledger fixture exactly as TestData |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 403. Đối chiếu response với đúng user/role/filter/page hoặc tổng ledger độc lập; không trả dữ liệu profile của user khác và không thay đổi record ngoài scope. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: 403; include only COMPLETED/SUCCESS; 10/90 split; recent rows sorted/capped at 20; no PAN/CVV [Đối chiếu cho biến thể: identity fixture=GUEST — endpoint=chef-revenue; dataset=25-recent-transactions] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: UsersController.GetAdminRevenueStats/GetChefRevenueStats; UserService.LoadCompletedLedgerSnapshotAsync. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 60. ID-REVENUE-0060 — Báo cáo chia sẻ doanh thu 10/90 [identity fixture=anonymous] — endpoint=chef-revenue; dataset=25-recent-transactions [ID-REVENUE-0060]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 60 |
| 2 | **ID/Mã kiểm thử** | ID-REVENUE-0060 |
| 3 | **Tên kiểm thử** | Báo cáo chia sẻ doanh thu 10/90 [identity fixture=anonymous] — endpoint=chef-revenue; dataset=25-recent-transactions [ID-REVENUE-0060] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Revenue reporting' khi 'Ledger dataset × endpoint/actor' bằng dữ liệu 'endpoint=chef-revenue; dataset=25-recent-transactions'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Ledger fixture=25-recent-transactions; identity fixture=anonymous |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: GET /api/users/admin-revenue; Admin bearer token; ledger fixture exactly as TestData. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: identity fixture=anonymous — endpoint=chef-revenue; dataset=25-recent-transactions]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture values: Ledger fixture=25-recent-transactions; identity fixture=anonymous; case input: endpoint=chef-revenue; dataset=25-recent-transactions; request/action: GET /api/users/admin-revenue; Admin bearer token; ledger fixture exactly as TestData |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 401. Đối chiếu response với đúng user/role/filter/page hoặc tổng ledger độc lập; không trả dữ liệu profile của user khác và không thay đổi record ngoài scope. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: 401; include only COMPLETED/SUCCESS; 10/90 split; recent rows sorted/capped at 20; no PAN/CVV [Đối chiếu cho biến thể: identity fixture=anonymous — endpoint=chef-revenue; dataset=25-recent-transactions] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: UsersController.GetAdminRevenueStats/GetChefRevenueStats; UserService.LoadCompletedLedgerSnapshotAsync. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 61. ID-REVENUE-0061 — Báo cáo chia sẻ doanh thu 10/90 [identity fixture=ADMIN] — endpoint=admin-revenue; dataset=remote-missing-splits-and-users [ID-REVENUE-0061]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 61 |
| 2 | **ID/Mã kiểm thử** | ID-REVENUE-0061 |
| 3 | **Tên kiểm thử** | Báo cáo chia sẻ doanh thu 10/90 [identity fixture=ADMIN] — endpoint=admin-revenue; dataset=remote-missing-splits-and-users [ID-REVENUE-0061] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Revenue reporting' khi 'Ledger dataset × endpoint/actor' bằng dữ liệu 'endpoint=admin-revenue; dataset=remote-missing-splits-and-users'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Ledger fixture=remote-missing-splits-and-users; identity fixture=ADMIN |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: GET /api/users/admin-revenue; Admin bearer token; ledger fixture exactly as TestData. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: identity fixture=ADMIN — endpoint=admin-revenue; dataset=remote-missing-splits-and-users]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture values: Ledger fixture=remote-missing-splits-and-users; identity fixture=ADMIN; case input: endpoint=admin-revenue; dataset=remote-missing-splits-and-users; request/action: GET /api/users/admin-revenue; Admin bearer token; ledger fixture exactly as TestData |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 200. Đối chiếu response với đúng user/role/filter/page hoặc tổng ledger độc lập; không trả dữ liệu profile của user khác và không thay đổi record ngoài scope. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: 200; complete financial summary; include only COMPLETED/SUCCESS; 10/90 split; recent rows sorted/capped at 20; no PAN/CVV [Đối chiếu cho biến thể: identity fixture=ADMIN — endpoint=admin-revenue; dataset=remote-missing-splits-and-users] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: UsersController.GetAdminRevenueStats/GetChefRevenueStats; UserService.LoadCompletedLedgerSnapshotAsync. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 62. ID-REVENUE-0062 — Báo cáo chia sẻ doanh thu 10/90 [identity fixture=CHEF] — endpoint=admin-revenue; dataset=remote-missing-splits-and-users [ID-REVENUE-0062]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 62 |
| 2 | **ID/Mã kiểm thử** | ID-REVENUE-0062 |
| 3 | **Tên kiểm thử** | Báo cáo chia sẻ doanh thu 10/90 [identity fixture=CHEF] — endpoint=admin-revenue; dataset=remote-missing-splits-and-users [ID-REVENUE-0062] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Revenue reporting' khi 'Ledger dataset × endpoint/actor' bằng dữ liệu 'endpoint=admin-revenue; dataset=remote-missing-splits-and-users'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Ledger fixture=remote-missing-splits-and-users; identity fixture=CHEF |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: GET /api/users/admin-revenue; Admin bearer token; ledger fixture exactly as TestData. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: identity fixture=CHEF — endpoint=admin-revenue; dataset=remote-missing-splits-and-users]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture values: Ledger fixture=remote-missing-splits-and-users; identity fixture=CHEF; case input: endpoint=admin-revenue; dataset=remote-missing-splits-and-users; request/action: GET /api/users/admin-revenue; Admin bearer token; ledger fixture exactly as TestData |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 403. Đối chiếu response với đúng user/role/filter/page hoặc tổng ledger độc lập; không trả dữ liệu profile của user khác và không thay đổi record ngoài scope. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: 403; include only COMPLETED/SUCCESS; 10/90 split; recent rows sorted/capped at 20; no PAN/CVV [Đối chiếu cho biến thể: identity fixture=CHEF — endpoint=admin-revenue; dataset=remote-missing-splits-and-users] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: UsersController.GetAdminRevenueStats/GetChefRevenueStats; UserService.LoadCompletedLedgerSnapshotAsync. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 63. ID-REVENUE-0063 — Báo cáo chia sẻ doanh thu 10/90 [identity fixture=MEMBER] — endpoint=admin-revenue; dataset=remote-missing-splits-and-users [ID-REVENUE-0063]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 63 |
| 2 | **ID/Mã kiểm thử** | ID-REVENUE-0063 |
| 3 | **Tên kiểm thử** | Báo cáo chia sẻ doanh thu 10/90 [identity fixture=MEMBER] — endpoint=admin-revenue; dataset=remote-missing-splits-and-users [ID-REVENUE-0063] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Revenue reporting' khi 'Ledger dataset × endpoint/actor' bằng dữ liệu 'endpoint=admin-revenue; dataset=remote-missing-splits-and-users'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Ledger fixture=remote-missing-splits-and-users; identity fixture=MEMBER |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: GET /api/users/admin-revenue; Admin bearer token; ledger fixture exactly as TestData. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: identity fixture=MEMBER — endpoint=admin-revenue; dataset=remote-missing-splits-and-users]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture values: Ledger fixture=remote-missing-splits-and-users; identity fixture=MEMBER; case input: endpoint=admin-revenue; dataset=remote-missing-splits-and-users; request/action: GET /api/users/admin-revenue; Admin bearer token; ledger fixture exactly as TestData |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 403. Đối chiếu response với đúng user/role/filter/page hoặc tổng ledger độc lập; không trả dữ liệu profile của user khác và không thay đổi record ngoài scope. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: 403; include only COMPLETED/SUCCESS; 10/90 split; recent rows sorted/capped at 20; no PAN/CVV [Đối chiếu cho biến thể: identity fixture=MEMBER — endpoint=admin-revenue; dataset=remote-missing-splits-and-users] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: UsersController.GetAdminRevenueStats/GetChefRevenueStats; UserService.LoadCompletedLedgerSnapshotAsync. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 64. ID-REVENUE-0064 — Báo cáo chia sẻ doanh thu 10/90 [identity fixture=GUEST] — endpoint=admin-revenue; dataset=remote-missing-splits-and-users [ID-REVENUE-0064]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 64 |
| 2 | **ID/Mã kiểm thử** | ID-REVENUE-0064 |
| 3 | **Tên kiểm thử** | Báo cáo chia sẻ doanh thu 10/90 [identity fixture=GUEST] — endpoint=admin-revenue; dataset=remote-missing-splits-and-users [ID-REVENUE-0064] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Revenue reporting' khi 'Ledger dataset × endpoint/actor' bằng dữ liệu 'endpoint=admin-revenue; dataset=remote-missing-splits-and-users'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Ledger fixture=remote-missing-splits-and-users; identity fixture=GUEST |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: GET /api/users/admin-revenue; Admin bearer token; ledger fixture exactly as TestData. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: identity fixture=GUEST — endpoint=admin-revenue; dataset=remote-missing-splits-and-users]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture values: Ledger fixture=remote-missing-splits-and-users; identity fixture=GUEST; case input: endpoint=admin-revenue; dataset=remote-missing-splits-and-users; request/action: GET /api/users/admin-revenue; Admin bearer token; ledger fixture exactly as TestData |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 403. Đối chiếu response với đúng user/role/filter/page hoặc tổng ledger độc lập; không trả dữ liệu profile của user khác và không thay đổi record ngoài scope. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: 403; include only COMPLETED/SUCCESS; 10/90 split; recent rows sorted/capped at 20; no PAN/CVV [Đối chiếu cho biến thể: identity fixture=GUEST — endpoint=admin-revenue; dataset=remote-missing-splits-and-users] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: UsersController.GetAdminRevenueStats/GetChefRevenueStats; UserService.LoadCompletedLedgerSnapshotAsync. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 65. ID-REVENUE-0065 — Báo cáo chia sẻ doanh thu 10/90 [identity fixture=anonymous] — endpoint=admin-revenue; dataset=remote-missing-splits-and-users [ID-REVENUE-0065]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 65 |
| 2 | **ID/Mã kiểm thử** | ID-REVENUE-0065 |
| 3 | **Tên kiểm thử** | Báo cáo chia sẻ doanh thu 10/90 [identity fixture=anonymous] — endpoint=admin-revenue; dataset=remote-missing-splits-and-users [ID-REVENUE-0065] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Revenue reporting' khi 'Ledger dataset × endpoint/actor' bằng dữ liệu 'endpoint=admin-revenue; dataset=remote-missing-splits-and-users'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Ledger fixture=remote-missing-splits-and-users; identity fixture=anonymous |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: GET /api/users/admin-revenue; Admin bearer token; ledger fixture exactly as TestData. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: identity fixture=anonymous — endpoint=admin-revenue; dataset=remote-missing-splits-and-users]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture values: Ledger fixture=remote-missing-splits-and-users; identity fixture=anonymous; case input: endpoint=admin-revenue; dataset=remote-missing-splits-and-users; request/action: GET /api/users/admin-revenue; Admin bearer token; ledger fixture exactly as TestData |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 401. Đối chiếu response với đúng user/role/filter/page hoặc tổng ledger độc lập; không trả dữ liệu profile của user khác và không thay đổi record ngoài scope. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: 401; include only COMPLETED/SUCCESS; 10/90 split; recent rows sorted/capped at 20; no PAN/CVV [Đối chiếu cho biến thể: identity fixture=anonymous — endpoint=admin-revenue; dataset=remote-missing-splits-and-users] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: UsersController.GetAdminRevenueStats/GetChefRevenueStats; UserService.LoadCompletedLedgerSnapshotAsync. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 66. ID-REVENUE-0066 — Báo cáo chia sẻ doanh thu 10/90 [identity fixture=ADMIN] — endpoint=chef-revenue; dataset=remote-missing-splits-and-users [ID-REVENUE-0066]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 66 |
| 2 | **ID/Mã kiểm thử** | ID-REVENUE-0066 |
| 3 | **Tên kiểm thử** | Báo cáo chia sẻ doanh thu 10/90 [identity fixture=ADMIN] — endpoint=chef-revenue; dataset=remote-missing-splits-and-users [ID-REVENUE-0066] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Revenue reporting' khi 'Ledger dataset × endpoint/actor' bằng dữ liệu 'endpoint=chef-revenue; dataset=remote-missing-splits-and-users'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Ledger fixture=remote-missing-splits-and-users; identity fixture=ADMIN |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: GET /api/users/admin-revenue; Admin bearer token; ledger fixture exactly as TestData. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: identity fixture=ADMIN — endpoint=chef-revenue; dataset=remote-missing-splits-and-users]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture values: Ledger fixture=remote-missing-splits-and-users; identity fixture=ADMIN; case input: endpoint=chef-revenue; dataset=remote-missing-splits-and-users; request/action: GET /api/users/admin-revenue; Admin bearer token; ledger fixture exactly as TestData |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 200. Đối chiếu response với đúng user/role/filter/page hoặc tổng ledger độc lập; không trả dữ liệu profile của user khác và không thay đổi record ngoài scope. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: 200; platform ledger scope reviewed; include only COMPLETED/SUCCESS; 10/90 split; recent rows sorted/capped at 20; no PAN/CVV [Đối chiếu cho biến thể: identity fixture=ADMIN — endpoint=chef-revenue; dataset=remote-missing-splits-and-users] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: UsersController.GetAdminRevenueStats/GetChefRevenueStats; UserService.LoadCompletedLedgerSnapshotAsync. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 67. ID-REVENUE-0067 — Báo cáo chia sẻ doanh thu 10/90 [identity fixture=CHEF] — endpoint=chef-revenue; dataset=remote-missing-splits-and-users [ID-REVENUE-0067]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 67 |
| 2 | **ID/Mã kiểm thử** | ID-REVENUE-0067 |
| 3 | **Tên kiểm thử** | Báo cáo chia sẻ doanh thu 10/90 [identity fixture=CHEF] — endpoint=chef-revenue; dataset=remote-missing-splits-and-users [ID-REVENUE-0067] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Revenue reporting' khi 'Ledger dataset × endpoint/actor' bằng dữ liệu 'endpoint=chef-revenue; dataset=remote-missing-splits-and-users'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Ledger fixture=remote-missing-splits-and-users; identity fixture=CHEF |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: GET /api/users/admin-revenue; Admin bearer token; ledger fixture exactly as TestData. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: identity fixture=CHEF — endpoint=chef-revenue; dataset=remote-missing-splits-and-users]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture values: Ledger fixture=remote-missing-splits-and-users; identity fixture=CHEF; case input: endpoint=chef-revenue; dataset=remote-missing-splits-and-users; request/action: GET /api/users/admin-revenue; Admin bearer token; ledger fixture exactly as TestData |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 200. Đối chiếu response với đúng user/role/filter/page hoặc tổng ledger độc lập; không trả dữ liệu profile của user khác và không thay đổi record ngoài scope. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: 200; platform ledger scope reviewed; include only COMPLETED/SUCCESS; 10/90 split; recent rows sorted/capped at 20; no PAN/CVV [Đối chiếu cho biến thể: identity fixture=CHEF — endpoint=chef-revenue; dataset=remote-missing-splits-and-users] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: UsersController.GetAdminRevenueStats/GetChefRevenueStats; UserService.LoadCompletedLedgerSnapshotAsync. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 68. ID-REVENUE-0068 — Báo cáo chia sẻ doanh thu 10/90 [identity fixture=MEMBER] — endpoint=chef-revenue; dataset=remote-missing-splits-and-users [ID-REVENUE-0068]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 68 |
| 2 | **ID/Mã kiểm thử** | ID-REVENUE-0068 |
| 3 | **Tên kiểm thử** | Báo cáo chia sẻ doanh thu 10/90 [identity fixture=MEMBER] — endpoint=chef-revenue; dataset=remote-missing-splits-and-users [ID-REVENUE-0068] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Revenue reporting' khi 'Ledger dataset × endpoint/actor' bằng dữ liệu 'endpoint=chef-revenue; dataset=remote-missing-splits-and-users'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Ledger fixture=remote-missing-splits-and-users; identity fixture=MEMBER |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: GET /api/users/admin-revenue; Admin bearer token; ledger fixture exactly as TestData. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: identity fixture=MEMBER — endpoint=chef-revenue; dataset=remote-missing-splits-and-users]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture values: Ledger fixture=remote-missing-splits-and-users; identity fixture=MEMBER; case input: endpoint=chef-revenue; dataset=remote-missing-splits-and-users; request/action: GET /api/users/admin-revenue; Admin bearer token; ledger fixture exactly as TestData |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 403. Đối chiếu response với đúng user/role/filter/page hoặc tổng ledger độc lập; không trả dữ liệu profile của user khác và không thay đổi record ngoài scope. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: 403; include only COMPLETED/SUCCESS; 10/90 split; recent rows sorted/capped at 20; no PAN/CVV [Đối chiếu cho biến thể: identity fixture=MEMBER — endpoint=chef-revenue; dataset=remote-missing-splits-and-users] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: UsersController.GetAdminRevenueStats/GetChefRevenueStats; UserService.LoadCompletedLedgerSnapshotAsync. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 69. ID-REVENUE-0069 — Báo cáo chia sẻ doanh thu 10/90 [identity fixture=GUEST] — endpoint=chef-revenue; dataset=remote-missing-splits-and-users [ID-REVENUE-0069]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 69 |
| 2 | **ID/Mã kiểm thử** | ID-REVENUE-0069 |
| 3 | **Tên kiểm thử** | Báo cáo chia sẻ doanh thu 10/90 [identity fixture=GUEST] — endpoint=chef-revenue; dataset=remote-missing-splits-and-users [ID-REVENUE-0069] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Revenue reporting' khi 'Ledger dataset × endpoint/actor' bằng dữ liệu 'endpoint=chef-revenue; dataset=remote-missing-splits-and-users'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Ledger fixture=remote-missing-splits-and-users; identity fixture=GUEST |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: GET /api/users/admin-revenue; Admin bearer token; ledger fixture exactly as TestData. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: identity fixture=GUEST — endpoint=chef-revenue; dataset=remote-missing-splits-and-users]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture values: Ledger fixture=remote-missing-splits-and-users; identity fixture=GUEST; case input: endpoint=chef-revenue; dataset=remote-missing-splits-and-users; request/action: GET /api/users/admin-revenue; Admin bearer token; ledger fixture exactly as TestData |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 403. Đối chiếu response với đúng user/role/filter/page hoặc tổng ledger độc lập; không trả dữ liệu profile của user khác và không thay đổi record ngoài scope. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: 403; include only COMPLETED/SUCCESS; 10/90 split; recent rows sorted/capped at 20; no PAN/CVV [Đối chiếu cho biến thể: identity fixture=GUEST — endpoint=chef-revenue; dataset=remote-missing-splits-and-users] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: UsersController.GetAdminRevenueStats/GetChefRevenueStats; UserService.LoadCompletedLedgerSnapshotAsync. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 70. ID-REVENUE-0070 — Báo cáo chia sẻ doanh thu 10/90 [identity fixture=anonymous] — endpoint=chef-revenue; dataset=remote-missing-splits-and-users [ID-REVENUE-0070]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 70 |
| 2 | **ID/Mã kiểm thử** | ID-REVENUE-0070 |
| 3 | **Tên kiểm thử** | Báo cáo chia sẻ doanh thu 10/90 [identity fixture=anonymous] — endpoint=chef-revenue; dataset=remote-missing-splits-and-users [ID-REVENUE-0070] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Revenue reporting' khi 'Ledger dataset × endpoint/actor' bằng dữ liệu 'endpoint=chef-revenue; dataset=remote-missing-splits-and-users'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Ledger fixture=remote-missing-splits-and-users; identity fixture=anonymous |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: GET /api/users/admin-revenue; Admin bearer token; ledger fixture exactly as TestData. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: identity fixture=anonymous — endpoint=chef-revenue; dataset=remote-missing-splits-and-users]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture values: Ledger fixture=remote-missing-splits-and-users; identity fixture=anonymous; case input: endpoint=chef-revenue; dataset=remote-missing-splits-and-users; request/action: GET /api/users/admin-revenue; Admin bearer token; ledger fixture exactly as TestData |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 401. Đối chiếu response với đúng user/role/filter/page hoặc tổng ledger độc lập; không trả dữ liệu profile của user khác và không thay đổi record ngoài scope. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: 401; include only COMPLETED/SUCCESS; 10/90 split; recent rows sorted/capped at 20; no PAN/CVV [Đối chiếu cho biến thể: identity fixture=anonymous — endpoint=chef-revenue; dataset=remote-missing-splits-and-users] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: UsersController.GetAdminRevenueStats/GetChefRevenueStats; UserService.LoadCompletedLedgerSnapshotAsync. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |
