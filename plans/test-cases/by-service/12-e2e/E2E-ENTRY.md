# E2E-ENTRY — Hành trình nộp bài dự thi (Guest & Member), bình chọn chống trùng `RedisVoteGuard` & cập nhật bảng xếp hạng SignalR Live

- **Service / Tầng tích hợp:** `12-e2e` — Hành trình End-to-End xuyên suốt `Frontend SPA + YARP API Gateway + 8 Microservices + SQL/Redis/RabbitMQ`
- **Chuỗi thành phần tham gia:** `ContestsPage`, `ContestDetailPage` -> Gateway (`/api/contests`, `/hub/contests` `Order: -1/-2`) -> `contest-service:5004` (`ContestApplicationService`, `RedisVoteGuard`) -> RabbitMQ `contest.vote.casted` -> `notification-service:5007` (`ContestLiveHub`)
- **Mã nguồn đối chiếu:** `services/contest/Services/ContestApplicationService.cs`, `services/contest/Services/RedisVoteGuard.cs`, `services/notification/Hubs/ContestLiveHub.cs`, `frontend/src/pages/public/ContestDetailPage.jsx`
- **Fixture & Topo kiểm thử:** Cuộc thi `RECIPE` & `TIP`, Guest nộp bài/vote bằng email vs Member bằng JWT, 20 request vote đồng thời (race condition), fallback SQL khi Redis sập, nhảy số & tự sắp xếp hạng live trên Browser B.
- **Tổng số test case:** **100** (`Critical`: 65 · `Major`: 30 · `Minor`: 5)
- **Trạng thái thực thi:** Tất cả `Untested` — giữ trống `Kết quả thực tế`, `Người thực hiện`, `Ngày thực hiện` cho đến khi QA thực thi trên môi trường Compose tích hợp.

## Danh sách nhanh

| STT | ID/Mã kiểm thử | Tên kiểm thử | Mức độ ưu tiên | Đánh giá |
|---:|---|---|---|---|
| 1 | `E2E-ENTRY-0001` | Hành trình Nộp bài & Vote [Chuẩn Toàn Tuyến (UI -> Gateway -> ContestDb -> RedisVoteGuard -> SignalR)] — Admin tạo cuộc thi mới (`POST /api/contests`) -> phát `contest.created` -> tất cả Member Active nhận thông báo tức thì và mở `/contests/{id}` [E2E-ENTRY-0001] | Critical | Untested |
| 2 | `E2E-ENTRY-0002` | Hành trình Nộp bài & Vote [Ranh giới Định danh (Guest Email vs Member JWT vs Admin Quản trị)] — Admin tạo cuộc thi mới (`POST /api/contests`) -> phát `contest.created` -> tất cả Member Active nhận thông báo tức thì và mở `/contests/{id}` [E2E-ENTRY-0002] | Critical | Untested |
| 3 | `E2E-ENTRY-0003` | Hành trình Nộp bài & Vote [Chịu lỗi Hạ tầng (RedisVoteGuard Fallback SQL / WebSocket Reconnect)] — Admin tạo cuộc thi mới (`POST /api/contests`) -> phát `contest.created` -> tất cả Member Active nhận thông báo tức thì và mở `/contests/{id}` [E2E-ENTRY-0003] | Critical | Untested |
| 4 | `E2E-ENTRY-0004` | Hành trình Nộp bài & Vote [Tương tranh Cao độ & Chống Gian lận Gửi Đúp (Concurrency / Replay)] — Admin tạo cuộc thi mới (`POST /api/contests`) -> phát `contest.created` -> tất cả Member Active nhận thông báo tức thì và mở `/contests/{id}` [E2E-ENTRY-0004] | Critical | Untested |
| 5 | `E2E-ENTRY-0005` | Hành trình Nộp bài & Vote [Mobile 360x800, Tiếng Việt Unicode & Chống XSS Bảng Xếp hạng] — Admin tạo cuộc thi mới (`POST /api/contests`) -> phát `contest.created` -> tất cả Member Active nhận thông báo tức thì và mở `/contests/{id}` [E2E-ENTRY-0005] | Critical | Untested |
| 6 | `E2E-ENTRY-0006` | Hành trình Nộp bài & Vote [Chuẩn Toàn Tuyến (UI -> Gateway -> ContestDb -> RedisVoteGuard -> SignalR)] — Guest ẩn danh nộp bài dự thi loại `RECIPE` (`guestName` + `guestEmail` + `ingredients` + `cookingProcedure`) trên `/contests/3001` [E2E-ENTRY-0006] | Critical | Untested |
| 7 | `E2E-ENTRY-0007` | Hành trình Nộp bài & Vote [Ranh giới Định danh (Guest Email vs Member JWT vs Admin Quản trị)] — Guest ẩn danh nộp bài dự thi loại `RECIPE` (`guestName` + `guestEmail` + `ingredients` + `cookingProcedure`) trên `/contests/3001` [E2E-ENTRY-0007] | Critical | Untested |
| 8 | `E2E-ENTRY-0008` | Hành trình Nộp bài & Vote [Chịu lỗi Hạ tầng (RedisVoteGuard Fallback SQL / WebSocket Reconnect)] — Guest ẩn danh nộp bài dự thi loại `RECIPE` (`guestName` + `guestEmail` + `ingredients` + `cookingProcedure`) trên `/contests/3001` [E2E-ENTRY-0008] | Critical | Untested |
| 9 | `E2E-ENTRY-0009` | Hành trình Nộp bài & Vote [Tương tranh Cao độ & Chống Gian lận Gửi Đúp (Concurrency / Replay)] — Guest ẩn danh nộp bài dự thi loại `RECIPE` (`guestName` + `guestEmail` + `ingredients` + `cookingProcedure`) trên `/contests/3001` [E2E-ENTRY-0009] | Critical | Untested |
| 10 | `E2E-ENTRY-0010` | Hành trình Nộp bài & Vote [Mobile 360x800, Tiếng Việt Unicode & Chống XSS Bảng Xếp hạng] — Guest ẩn danh nộp bài dự thi loại `RECIPE` (`guestName` + `guestEmail` + `ingredients` + `cookingProcedure`) trên `/contests/3001` [E2E-ENTRY-0010] | Critical | Untested |
| 11 | `E2E-ENTRY-0011` | Hành trình Nộp bài & Vote [Chuẩn Toàn Tuyến (UI -> Gateway -> ContestDb -> RedisVoteGuard -> SignalR)] — Member đã đăng nhập nộp bài dự thi loại `TIP` (`tipContent`) trên `/contests/3002` gắn chặt `UserId` từ JWT [E2E-ENTRY-0011] | Critical | Untested |
| 12 | `E2E-ENTRY-0012` | Hành trình Nộp bài & Vote [Ranh giới Định danh (Guest Email vs Member JWT vs Admin Quản trị)] — Member đã đăng nhập nộp bài dự thi loại `TIP` (`tipContent`) trên `/contests/3002` gắn chặt `UserId` từ JWT [E2E-ENTRY-0012] | Critical | Untested |
| 13 | `E2E-ENTRY-0013` | Hành trình Nộp bài & Vote [Chịu lỗi Hạ tầng (RedisVoteGuard Fallback SQL / WebSocket Reconnect)] — Member đã đăng nhập nộp bài dự thi loại `TIP` (`tipContent`) trên `/contests/3002` gắn chặt `UserId` từ JWT [E2E-ENTRY-0013] | Critical | Untested |
| 14 | `E2E-ENTRY-0014` | Hành trình Nộp bài & Vote [Tương tranh Cao độ & Chống Gian lận Gửi Đúp (Concurrency / Replay)] — Member đã đăng nhập nộp bài dự thi loại `TIP` (`tipContent`) trên `/contests/3002` gắn chặt `UserId` từ JWT [E2E-ENTRY-0014] | Critical | Untested |
| 15 | `E2E-ENTRY-0015` | Hành trình Nộp bài & Vote [Mobile 360x800, Tiếng Việt Unicode & Chống XSS Bảng Xếp hạng] — Member đã đăng nhập nộp bài dự thi loại `TIP` (`tipContent`) trên `/contests/3002` gắn chặt `UserId` từ JWT [E2E-ENTRY-0015] | Critical | Untested |
| 16 | `E2E-ENTRY-0016` | Hành trình Nộp bài & Vote [Chuẩn Toàn Tuyến (UI -> Gateway -> ContestDb -> RedisVoteGuard -> SignalR)] — Chặn nộp bài thiếu trường bắt buộc theo loại cuộc thi (`RECIPE` thiếu nguyên liệu/cách nấu; `TIP` thiếu `tipContent`; Guest thiếu tên/email) [E2E-ENTRY-0016] | Major | Untested |
| 17 | `E2E-ENTRY-0017` | Hành trình Nộp bài & Vote [Ranh giới Định danh (Guest Email vs Member JWT vs Admin Quản trị)] — Chặn nộp bài thiếu trường bắt buộc theo loại cuộc thi (`RECIPE` thiếu nguyên liệu/cách nấu; `TIP` thiếu `tipContent`; Guest thiếu tên/email) [E2E-ENTRY-0017] | Major | Untested |
| 18 | `E2E-ENTRY-0018` | Hành trình Nộp bài & Vote [Chịu lỗi Hạ tầng (RedisVoteGuard Fallback SQL / WebSocket Reconnect)] — Chặn nộp bài thiếu trường bắt buộc theo loại cuộc thi (`RECIPE` thiếu nguyên liệu/cách nấu; `TIP` thiếu `tipContent`; Guest thiếu tên/email) [E2E-ENTRY-0018] | Major | Untested |
| 19 | `E2E-ENTRY-0019` | Hành trình Nộp bài & Vote [Tương tranh Cao độ & Chống Gian lận Gửi Đúp (Concurrency / Replay)] — Chặn nộp bài thiếu trường bắt buộc theo loại cuộc thi (`RECIPE` thiếu nguyên liệu/cách nấu; `TIP` thiếu `tipContent`; Guest thiếu tên/email) [E2E-ENTRY-0019] | Major | Untested |
| 20 | `E2E-ENTRY-0020` | Hành trình Nộp bài & Vote [Mobile 360x800, Tiếng Việt Unicode & Chống XSS Bảng Xếp hạng] — Chặn nộp bài thiếu trường bắt buộc theo loại cuộc thi (`RECIPE` thiếu nguyên liệu/cách nấu; `TIP` thiếu `tipContent`; Guest thiếu tên/email) [E2E-ENTRY-0020] | Major | Untested |
| 21 | `E2E-ENTRY-0021` | Hành trình Nộp bài & Vote [Chuẩn Toàn Tuyến (UI -> Gateway -> ContestDb -> RedisVoteGuard -> SignalR)] — Chặn nộp bài vào cuộc thi đã hết hạn (`EndDate < DateTime.UtcNow`) hoặc đã đóng/đã có người thắng (`!contest.IsActive \|\| Entries.Any(IsWinner)`) [E2E-ENTRY-0021] | Critical | Untested |
| 22 | `E2E-ENTRY-0022` | Hành trình Nộp bài & Vote [Ranh giới Định danh (Guest Email vs Member JWT vs Admin Quản trị)] — Chặn nộp bài vào cuộc thi đã hết hạn (`EndDate < DateTime.UtcNow`) hoặc đã đóng/đã có người thắng (`!contest.IsActive \|\| Entries.Any(IsWinner)`) [E2E-ENTRY-0022] | Critical | Untested |
| 23 | `E2E-ENTRY-0023` | Hành trình Nộp bài & Vote [Chịu lỗi Hạ tầng (RedisVoteGuard Fallback SQL / WebSocket Reconnect)] — Chặn nộp bài vào cuộc thi đã hết hạn (`EndDate < DateTime.UtcNow`) hoặc đã đóng/đã có người thắng (`!contest.IsActive \|\| Entries.Any(IsWinner)`) [E2E-ENTRY-0023] | Critical | Untested |
| 24 | `E2E-ENTRY-0024` | Hành trình Nộp bài & Vote [Tương tranh Cao độ & Chống Gian lận Gửi Đúp (Concurrency / Replay)] — Chặn nộp bài vào cuộc thi đã hết hạn (`EndDate < DateTime.UtcNow`) hoặc đã đóng/đã có người thắng (`!contest.IsActive \|\| Entries.Any(IsWinner)`) [E2E-ENTRY-0024] | Critical | Untested |
| 25 | `E2E-ENTRY-0025` | Hành trình Nộp bài & Vote [Mobile 360x800, Tiếng Việt Unicode & Chống XSS Bảng Xếp hạng] — Chặn nộp bài vào cuộc thi đã hết hạn (`EndDate < DateTime.UtcNow`) hoặc đã đóng/đã có người thắng (`!contest.IsActive \|\| Entries.Any(IsWinner)`) [E2E-ENTRY-0025] | Critical | Untested |
| 26 | `E2E-ENTRY-0026` | Hành trình Nộp bài & Vote [Chuẩn Toàn Tuyến (UI -> Gateway -> ContestDb -> RedisVoteGuard -> SignalR)] — Member bình chọn thành công cho bài dự thi (`POST /api/contests/entries/{entryId}/vote`) tăng `VoteCount` lên +1 [E2E-ENTRY-0026] | Critical | Untested |
| 27 | `E2E-ENTRY-0027` | Hành trình Nộp bài & Vote [Ranh giới Định danh (Guest Email vs Member JWT vs Admin Quản trị)] — Member bình chọn thành công cho bài dự thi (`POST /api/contests/entries/{entryId}/vote`) tăng `VoteCount` lên +1 [E2E-ENTRY-0027] | Critical | Untested |
| 28 | `E2E-ENTRY-0028` | Hành trình Nộp bài & Vote [Chịu lỗi Hạ tầng (RedisVoteGuard Fallback SQL / WebSocket Reconnect)] — Member bình chọn thành công cho bài dự thi (`POST /api/contests/entries/{entryId}/vote`) tăng `VoteCount` lên +1 [E2E-ENTRY-0028] | Critical | Untested |
| 29 | `E2E-ENTRY-0029` | Hành trình Nộp bài & Vote [Tương tranh Cao độ & Chống Gian lận Gửi Đúp (Concurrency / Replay)] — Member bình chọn thành công cho bài dự thi (`POST /api/contests/entries/{entryId}/vote`) tăng `VoteCount` lên +1 [E2E-ENTRY-0029] | Critical | Untested |
| 30 | `E2E-ENTRY-0030` | Hành trình Nộp bài & Vote [Mobile 360x800, Tiếng Việt Unicode & Chống XSS Bảng Xếp hạng] — Member bình chọn thành công cho bài dự thi (`POST /api/contests/entries/{entryId}/vote`) tăng `VoteCount` lên +1 [E2E-ENTRY-0030] | Critical | Untested |
| 31 | `E2E-ENTRY-0031` | Hành trình Nộp bài & Vote [Chuẩn Toàn Tuyến (UI -> Gateway -> ContestDb -> RedisVoteGuard -> SignalR)] — Guest bình chọn qua `ContestGuestVoteModal` (nhập email / cookie định danh) thành công ở lần đầu tiên [E2E-ENTRY-0031] | Critical | Untested |
| 32 | `E2E-ENTRY-0032` | Hành trình Nộp bài & Vote [Ranh giới Định danh (Guest Email vs Member JWT vs Admin Quản trị)] — Guest bình chọn qua `ContestGuestVoteModal` (nhập email / cookie định danh) thành công ở lần đầu tiên [E2E-ENTRY-0032] | Critical | Untested |
| 33 | `E2E-ENTRY-0033` | Hành trình Nộp bài & Vote [Chịu lỗi Hạ tầng (RedisVoteGuard Fallback SQL / WebSocket Reconnect)] — Guest bình chọn qua `ContestGuestVoteModal` (nhập email / cookie định danh) thành công ở lần đầu tiên [E2E-ENTRY-0033] | Critical | Untested |
| 34 | `E2E-ENTRY-0034` | Hành trình Nộp bài & Vote [Tương tranh Cao độ & Chống Gian lận Gửi Đúp (Concurrency / Replay)] — Guest bình chọn qua `ContestGuestVoteModal` (nhập email / cookie định danh) thành công ở lần đầu tiên [E2E-ENTRY-0034] | Critical | Untested |
| 35 | `E2E-ENTRY-0035` | Hành trình Nộp bài & Vote [Mobile 360x800, Tiếng Việt Unicode & Chống XSS Bảng Xếp hạng] — Guest bình chọn qua `ContestGuestVoteModal` (nhập email / cookie định danh) thành công ở lần đầu tiên [E2E-ENTRY-0035] | Critical | Untested |
| 36 | `E2E-ENTRY-0036` | Hành trình Nộp bài & Vote [Chuẩn Toàn Tuyến (UI -> Gateway -> ContestDb -> RedisVoteGuard -> SignalR)] — Chống bình chọn trùng 2 lớp (`RedisVoteGuard` + SQL Unique Index) cho Member đã vote [E2E-ENTRY-0036] | Critical | Untested |
| 37 | `E2E-ENTRY-0037` | Hành trình Nộp bài & Vote [Ranh giới Định danh (Guest Email vs Member JWT vs Admin Quản trị)] — Chống bình chọn trùng 2 lớp (`RedisVoteGuard` + SQL Unique Index) cho Member đã vote [E2E-ENTRY-0037] | Critical | Untested |
| 38 | `E2E-ENTRY-0038` | Hành trình Nộp bài & Vote [Chịu lỗi Hạ tầng (RedisVoteGuard Fallback SQL / WebSocket Reconnect)] — Chống bình chọn trùng 2 lớp (`RedisVoteGuard` + SQL Unique Index) cho Member đã vote [E2E-ENTRY-0038] | Critical | Untested |
| 39 | `E2E-ENTRY-0039` | Hành trình Nộp bài & Vote [Tương tranh Cao độ & Chống Gian lận Gửi Đúp (Concurrency / Replay)] — Chống bình chọn trùng 2 lớp (`RedisVoteGuard` + SQL Unique Index) cho Member đã vote [E2E-ENTRY-0039] | Critical | Untested |
| 40 | `E2E-ENTRY-0040` | Hành trình Nộp bài & Vote [Mobile 360x800, Tiếng Việt Unicode & Chống XSS Bảng Xếp hạng] — Chống bình chọn trùng 2 lớp (`RedisVoteGuard` + SQL Unique Index) cho Member đã vote [E2E-ENTRY-0040] | Critical | Untested |
| 41 | `E2E-ENTRY-0041` | Hành trình Nộp bài & Vote [Chuẩn Toàn Tuyến (UI -> Gateway -> ContestDb -> RedisVoteGuard -> SignalR)] — Chống bình chọn trùng cho Guest khi dùng lại cùng email hoặc cookie định danh (kể cả gõ hoa/thường `Voter@QA.local`) [E2E-ENTRY-0041] | Critical | Untested |
| 42 | `E2E-ENTRY-0042` | Hành trình Nộp bài & Vote [Ranh giới Định danh (Guest Email vs Member JWT vs Admin Quản trị)] — Chống bình chọn trùng cho Guest khi dùng lại cùng email hoặc cookie định danh (kể cả gõ hoa/thường `Voter@QA.local`) [E2E-ENTRY-0042] | Critical | Untested |
| 43 | `E2E-ENTRY-0043` | Hành trình Nộp bài & Vote [Chịu lỗi Hạ tầng (RedisVoteGuard Fallback SQL / WebSocket Reconnect)] — Chống bình chọn trùng cho Guest khi dùng lại cùng email hoặc cookie định danh (kể cả gõ hoa/thường `Voter@QA.local`) [E2E-ENTRY-0043] | Critical | Untested |
| 44 | `E2E-ENTRY-0044` | Hành trình Nộp bài & Vote [Tương tranh Cao độ & Chống Gian lận Gửi Đúp (Concurrency / Replay)] — Chống bình chọn trùng cho Guest khi dùng lại cùng email hoặc cookie định danh (kể cả gõ hoa/thường `Voter@QA.local`) [E2E-ENTRY-0044] | Critical | Untested |
| 45 | `E2E-ENTRY-0045` | Hành trình Nộp bài & Vote [Mobile 360x800, Tiếng Việt Unicode & Chống XSS Bảng Xếp hạng] — Chống bình chọn trùng cho Guest khi dùng lại cùng email hoặc cookie định danh (kể cả gõ hoa/thường `Voter@QA.local`) [E2E-ENTRY-0045] | Critical | Untested |
| 46 | `E2E-ENTRY-0046` | Hành trình Nộp bài & Vote [Chuẩn Toàn Tuyến (UI -> Gateway -> ContestDb -> RedisVoteGuard -> SignalR)] — Chống Race Condition bình chọn đồng thời: 20 request Vote song song từ cùng 1 tài khoản vào cùng thời điểm [E2E-ENTRY-0046] | Critical | Untested |
| 47 | `E2E-ENTRY-0047` | Hành trình Nộp bài & Vote [Ranh giới Định danh (Guest Email vs Member JWT vs Admin Quản trị)] — Chống Race Condition bình chọn đồng thời: 20 request Vote song song từ cùng 1 tài khoản vào cùng thời điểm [E2E-ENTRY-0047] | Critical | Untested |
| 48 | `E2E-ENTRY-0048` | Hành trình Nộp bài & Vote [Chịu lỗi Hạ tầng (RedisVoteGuard Fallback SQL / WebSocket Reconnect)] — Chống Race Condition bình chọn đồng thời: 20 request Vote song song từ cùng 1 tài khoản vào cùng thời điểm [E2E-ENTRY-0048] | Critical | Untested |
| 49 | `E2E-ENTRY-0049` | Hành trình Nộp bài & Vote [Tương tranh Cao độ & Chống Gian lận Gửi Đúp (Concurrency / Replay)] — Chống Race Condition bình chọn đồng thời: 20 request Vote song song từ cùng 1 tài khoản vào cùng thời điểm [E2E-ENTRY-0049] | Critical | Untested |
| 50 | `E2E-ENTRY-0050` | Hành trình Nộp bài & Vote [Mobile 360x800, Tiếng Việt Unicode & Chống XSS Bảng Xếp hạng] — Chống Race Condition bình chọn đồng thời: 20 request Vote song song từ cùng 1 tài khoản vào cùng thời điểm [E2E-ENTRY-0050] | Critical | Untested |
| 51 | `E2E-ENTRY-0051` | Hành trình Nộp bài & Vote [Chuẩn Toàn Tuyến (UI -> Gateway -> ContestDb -> RedisVoteGuard -> SignalR)] — Truyền tin Realtime Vote xuyên 4 thành phần: `contest-service` Outbox `contest.vote.casted` -> RabbitMQ -> `notification-service` `ContestLiveHub` (`/hub/contests`) -> Browser B tự nhảy số và sắp xếp lại bảng xếp hạng! [E2E-ENTRY-0051] | Critical | Untested |
| 52 | `E2E-ENTRY-0052` | Hành trình Nộp bài & Vote [Ranh giới Định danh (Guest Email vs Member JWT vs Admin Quản trị)] — Truyền tin Realtime Vote xuyên 4 thành phần: `contest-service` Outbox `contest.vote.casted` -> RabbitMQ -> `notification-service` `ContestLiveHub` (`/hub/contests`) -> Browser B tự nhảy số và sắp xếp lại bảng xếp hạng! [E2E-ENTRY-0052] | Critical | Untested |
| 53 | `E2E-ENTRY-0053` | Hành trình Nộp bài & Vote [Chịu lỗi Hạ tầng (RedisVoteGuard Fallback SQL / WebSocket Reconnect)] — Truyền tin Realtime Vote xuyên 4 thành phần: `contest-service` Outbox `contest.vote.casted` -> RabbitMQ -> `notification-service` `ContestLiveHub` (`/hub/contests`) -> Browser B tự nhảy số và sắp xếp lại bảng xếp hạng! [E2E-ENTRY-0053] | Critical | Untested |
| 54 | `E2E-ENTRY-0054` | Hành trình Nộp bài & Vote [Tương tranh Cao độ & Chống Gian lận Gửi Đúp (Concurrency / Replay)] — Truyền tin Realtime Vote xuyên 4 thành phần: `contest-service` Outbox `contest.vote.casted` -> RabbitMQ -> `notification-service` `ContestLiveHub` (`/hub/contests`) -> Browser B tự nhảy số và sắp xếp lại bảng xếp hạng! [E2E-ENTRY-0054] | Critical | Untested |
| 55 | `E2E-ENTRY-0055` | Hành trình Nộp bài & Vote [Mobile 360x800, Tiếng Việt Unicode & Chống XSS Bảng Xếp hạng] — Truyền tin Realtime Vote xuyên 4 thành phần: `contest-service` Outbox `contest.vote.casted` -> RabbitMQ -> `notification-service` `ContestLiveHub` (`/hub/contests`) -> Browser B tự nhảy số và sắp xếp lại bảng xếp hạng! [E2E-ENTRY-0055] | Critical | Untested |
| 56 | `E2E-ENTRY-0056` | Hành trình Nộp bài & Vote [Chuẩn Toàn Tuyến (UI -> Gateway -> ContestDb -> RedisVoteGuard -> SignalR)] — Cô lập kênh SignalR theo `contestId` (`JoinContestChannel(3001)`): Vote ở cuộc thi `3002` không làm nhảy số hay nhiễu giao diện người đang xem cuộc thi `3001` [E2E-ENTRY-0056] | Major | Untested |
| 57 | `E2E-ENTRY-0057` | Hành trình Nộp bài & Vote [Ranh giới Định danh (Guest Email vs Member JWT vs Admin Quản trị)] — Cô lập kênh SignalR theo `contestId` (`JoinContestChannel(3001)`): Vote ở cuộc thi `3002` không làm nhảy số hay nhiễu giao diện người đang xem cuộc thi `3001` [E2E-ENTRY-0057] | Major | Untested |
| 58 | `E2E-ENTRY-0058` | Hành trình Nộp bài & Vote [Chịu lỗi Hạ tầng (RedisVoteGuard Fallback SQL / WebSocket Reconnect)] — Cô lập kênh SignalR theo `contestId` (`JoinContestChannel(3001)`): Vote ở cuộc thi `3002` không làm nhảy số hay nhiễu giao diện người đang xem cuộc thi `3001` [E2E-ENTRY-0058] | Major | Untested |
| 59 | `E2E-ENTRY-0059` | Hành trình Nộp bài & Vote [Tương tranh Cao độ & Chống Gian lận Gửi Đúp (Concurrency / Replay)] — Cô lập kênh SignalR theo `contestId` (`JoinContestChannel(3001)`): Vote ở cuộc thi `3002` không làm nhảy số hay nhiễu giao diện người đang xem cuộc thi `3001` [E2E-ENTRY-0059] | Major | Untested |
| 60 | `E2E-ENTRY-0060` | Hành trình Nộp bài & Vote [Mobile 360x800, Tiếng Việt Unicode & Chống XSS Bảng Xếp hạng] — Cô lập kênh SignalR theo `contestId` (`JoinContestChannel(3001)`): Vote ở cuộc thi `3002` không làm nhảy số hay nhiễu giao diện người đang xem cuộc thi `3001` [E2E-ENTRY-0060] | Major | Untested |
| 61 | `E2E-ENTRY-0061` | Hành trình Nộp bài & Vote [Chuẩn Toàn Tuyến (UI -> Gateway -> ContestDb -> RedisVoteGuard -> SignalR)] — Tự động Reconnect & Re-join kênh `/hub/contests` khi mạng WebSocket đứt tạm thời [E2E-ENTRY-0061] | Major | Untested |
| 62 | `E2E-ENTRY-0062` | Hành trình Nộp bài & Vote [Ranh giới Định danh (Guest Email vs Member JWT vs Admin Quản trị)] — Tự động Reconnect & Re-join kênh `/hub/contests` khi mạng WebSocket đứt tạm thời [E2E-ENTRY-0062] | Major | Untested |
| 63 | `E2E-ENTRY-0063` | Hành trình Nộp bài & Vote [Chịu lỗi Hạ tầng (RedisVoteGuard Fallback SQL / WebSocket Reconnect)] — Tự động Reconnect & Re-join kênh `/hub/contests` khi mạng WebSocket đứt tạm thời [E2E-ENTRY-0063] | Major | Untested |
| 64 | `E2E-ENTRY-0064` | Hành trình Nộp bài & Vote [Tương tranh Cao độ & Chống Gian lận Gửi Đúp (Concurrency / Replay)] — Tự động Reconnect & Re-join kênh `/hub/contests` khi mạng WebSocket đứt tạm thời [E2E-ENTRY-0064] | Major | Untested |
| 65 | `E2E-ENTRY-0065` | Hành trình Nộp bài & Vote [Mobile 360x800, Tiếng Việt Unicode & Chống XSS Bảng Xếp hạng] — Tự động Reconnect & Re-join kênh `/hub/contests` khi mạng WebSocket đứt tạm thời [E2E-ENTRY-0065] | Major | Untested |
| 66 | `E2E-ENTRY-0066` | Hành trình Nộp bài & Vote [Chuẩn Toàn Tuyến (UI -> Gateway -> ContestDb -> RedisVoteGuard -> SignalR)] — Khả năng chịu lỗi khi Redis sập lúc bình chọn (`RedisVoteGuard` fallback sang SQL Server) [E2E-ENTRY-0066] | Critical | Untested |
| 67 | `E2E-ENTRY-0067` | Hành trình Nộp bài & Vote [Ranh giới Định danh (Guest Email vs Member JWT vs Admin Quản trị)] — Khả năng chịu lỗi khi Redis sập lúc bình chọn (`RedisVoteGuard` fallback sang SQL Server) [E2E-ENTRY-0067] | Critical | Untested |
| 68 | `E2E-ENTRY-0068` | Hành trình Nộp bài & Vote [Chịu lỗi Hạ tầng (RedisVoteGuard Fallback SQL / WebSocket Reconnect)] — Khả năng chịu lỗi khi Redis sập lúc bình chọn (`RedisVoteGuard` fallback sang SQL Server) [E2E-ENTRY-0068] | Critical | Untested |
| 69 | `E2E-ENTRY-0069` | Hành trình Nộp bài & Vote [Tương tranh Cao độ & Chống Gian lận Gửi Đúp (Concurrency / Replay)] — Khả năng chịu lỗi khi Redis sập lúc bình chọn (`RedisVoteGuard` fallback sang SQL Server) [E2E-ENTRY-0069] | Critical | Untested |
| 70 | `E2E-ENTRY-0070` | Hành trình Nộp bài & Vote [Mobile 360x800, Tiếng Việt Unicode & Chống XSS Bảng Xếp hạng] — Khả năng chịu lỗi khi Redis sập lúc bình chọn (`RedisVoteGuard` fallback sang SQL Server) [E2E-ENTRY-0070] | Critical | Untested |
| 71 | `E2E-ENTRY-0071` | Hành trình Nộp bài & Vote [Chuẩn Toàn Tuyến (UI -> Gateway -> ContestDb -> RedisVoteGuard -> SignalR)] — Khả năng chịu lỗi khi RabbitMQ chậm/tạm dừng lúc bình chọn: API Vote vẫn trả thành công ngay, sự kiện live phát bù từ Outbox [E2E-ENTRY-0071] | Major | Untested |
| 72 | `E2E-ENTRY-0072` | Hành trình Nộp bài & Vote [Ranh giới Định danh (Guest Email vs Member JWT vs Admin Quản trị)] — Khả năng chịu lỗi khi RabbitMQ chậm/tạm dừng lúc bình chọn: API Vote vẫn trả thành công ngay, sự kiện live phát bù từ Outbox [E2E-ENTRY-0072] | Major | Untested |
| 73 | `E2E-ENTRY-0073` | Hành trình Nộp bài & Vote [Chịu lỗi Hạ tầng (RedisVoteGuard Fallback SQL / WebSocket Reconnect)] — Khả năng chịu lỗi khi RabbitMQ chậm/tạm dừng lúc bình chọn: API Vote vẫn trả thành công ngay, sự kiện live phát bù từ Outbox [E2E-ENTRY-0073] | Major | Untested |
| 74 | `E2E-ENTRY-0074` | Hành trình Nộp bài & Vote [Tương tranh Cao độ & Chống Gian lận Gửi Đúp (Concurrency / Replay)] — Khả năng chịu lỗi khi RabbitMQ chậm/tạm dừng lúc bình chọn: API Vote vẫn trả thành công ngay, sự kiện live phát bù từ Outbox [E2E-ENTRY-0074] | Major | Untested |
| 75 | `E2E-ENTRY-0075` | Hành trình Nộp bài & Vote [Mobile 360x800, Tiếng Việt Unicode & Chống XSS Bảng Xếp hạng] — Khả năng chịu lỗi khi RabbitMQ chậm/tạm dừng lúc bình chọn: API Vote vẫn trả thành công ngay, sự kiện live phát bù từ Outbox [E2E-ENTRY-0075] | Major | Untested |
| 76 | `E2E-ENTRY-0076` | Hành trình Nộp bài & Vote [Chuẩn Toàn Tuyến (UI -> Gateway -> ContestDb -> RedisVoteGuard -> SignalR)] — Đảo chiều sắp xếp bài dự thi (`GET /api/contests/{id}/community-entries?orderByVotes=true` vs `false`) khớp thứ tự thực tế trong DB [E2E-ENTRY-0076] | Major | Untested |
| 77 | `E2E-ENTRY-0077` | Hành trình Nộp bài & Vote [Ranh giới Định danh (Guest Email vs Member JWT vs Admin Quản trị)] — Đảo chiều sắp xếp bài dự thi (`GET /api/contests/{id}/community-entries?orderByVotes=true` vs `false`) khớp thứ tự thực tế trong DB [E2E-ENTRY-0077] | Major | Untested |
| 78 | `E2E-ENTRY-0078` | Hành trình Nộp bài & Vote [Chịu lỗi Hạ tầng (RedisVoteGuard Fallback SQL / WebSocket Reconnect)] — Đảo chiều sắp xếp bài dự thi (`GET /api/contests/{id}/community-entries?orderByVotes=true` vs `false`) khớp thứ tự thực tế trong DB [E2E-ENTRY-0078] | Major | Untested |
| 79 | `E2E-ENTRY-0079` | Hành trình Nộp bài & Vote [Tương tranh Cao độ & Chống Gian lận Gửi Đúp (Concurrency / Replay)] — Đảo chiều sắp xếp bài dự thi (`GET /api/contests/{id}/community-entries?orderByVotes=true` vs `false`) khớp thứ tự thực tế trong DB [E2E-ENTRY-0079] | Major | Untested |
| 80 | `E2E-ENTRY-0080` | Hành trình Nộp bài & Vote [Mobile 360x800, Tiếng Việt Unicode & Chống XSS Bảng Xếp hạng] — Đảo chiều sắp xếp bài dự thi (`GET /api/contests/{id}/community-entries?orderByVotes=true` vs `false`) khớp thứ tự thực tế trong DB [E2E-ENTRY-0080] | Major | Untested |
| 81 | `E2E-ENTRY-0081` | Hành trình Nộp bài & Vote [Chuẩn Toàn Tuyến (UI -> Gateway -> ContestDb -> RedisVoteGuard -> SignalR)] — Đồng bộ số liệu thống kê cuộc thi (`GET /api/contests/summary` & Admin Overview) sau khi thêm cuộc thi và nộp bài mới [E2E-ENTRY-0081] | Major | Untested |
| 82 | `E2E-ENTRY-0082` | Hành trình Nộp bài & Vote [Ranh giới Định danh (Guest Email vs Member JWT vs Admin Quản trị)] — Đồng bộ số liệu thống kê cuộc thi (`GET /api/contests/summary` & Admin Overview) sau khi thêm cuộc thi và nộp bài mới [E2E-ENTRY-0082] | Major | Untested |
| 83 | `E2E-ENTRY-0083` | Hành trình Nộp bài & Vote [Chịu lỗi Hạ tầng (RedisVoteGuard Fallback SQL / WebSocket Reconnect)] — Đồng bộ số liệu thống kê cuộc thi (`GET /api/contests/summary` & Admin Overview) sau khi thêm cuộc thi và nộp bài mới [E2E-ENTRY-0083] | Major | Untested |
| 84 | `E2E-ENTRY-0084` | Hành trình Nộp bài & Vote [Tương tranh Cao độ & Chống Gian lận Gửi Đúp (Concurrency / Replay)] — Đồng bộ số liệu thống kê cuộc thi (`GET /api/contests/summary` & Admin Overview) sau khi thêm cuộc thi và nộp bài mới [E2E-ENTRY-0084] | Major | Untested |
| 85 | `E2E-ENTRY-0085` | Hành trình Nộp bài & Vote [Mobile 360x800, Tiếng Việt Unicode & Chống XSS Bảng Xếp hạng] — Đồng bộ số liệu thống kê cuộc thi (`GET /api/contests/summary` & Admin Overview) sau khi thêm cuộc thi và nộp bài mới [E2E-ENTRY-0085] | Major | Untested |
| 86 | `E2E-ENTRY-0086` | Hành trình Nộp bài & Vote [Chuẩn Toàn Tuyến (UI -> Gateway -> ContestDb -> RedisVoteGuard -> SignalR)] — Deep-link `/contests?id=3001` từ thông báo đẩy / trang chủ mở thẳng modal nộp bài cho cuộc thi đang mở [E2E-ENTRY-0086] | Minor | Untested |
| 87 | `E2E-ENTRY-0087` | Hành trình Nộp bài & Vote [Ranh giới Định danh (Guest Email vs Member JWT vs Admin Quản trị)] — Deep-link `/contests?id=3001` từ thông báo đẩy / trang chủ mở thẳng modal nộp bài cho cuộc thi đang mở [E2E-ENTRY-0087] | Minor | Untested |
| 88 | `E2E-ENTRY-0088` | Hành trình Nộp bài & Vote [Chịu lỗi Hạ tầng (RedisVoteGuard Fallback SQL / WebSocket Reconnect)] — Deep-link `/contests?id=3001` từ thông báo đẩy / trang chủ mở thẳng modal nộp bài cho cuộc thi đang mở [E2E-ENTRY-0088] | Minor | Untested |
| 89 | `E2E-ENTRY-0089` | Hành trình Nộp bài & Vote [Tương tranh Cao độ & Chống Gian lận Gửi Đúp (Concurrency / Replay)] — Deep-link `/contests?id=3001` từ thông báo đẩy / trang chủ mở thẳng modal nộp bài cho cuộc thi đang mở [E2E-ENTRY-0089] | Minor | Untested |
| 90 | `E2E-ENTRY-0090` | Hành trình Nộp bài & Vote [Mobile 360x800, Tiếng Việt Unicode & Chống XSS Bảng Xếp hạng] — Deep-link `/contests?id=3001` từ thông báo đẩy / trang chủ mở thẳng modal nộp bài cho cuộc thi đang mở [E2E-ENTRY-0090] | Minor | Untested |
| 91 | `E2E-ENTRY-0091` | Hành trình Nộp bài & Vote [Chuẩn Toàn Tuyến (UI -> Gateway -> ContestDb -> RedisVoteGuard -> SignalR)] — Chống bấm đúp nút Submit Entry và nút Vote trên UI kết hợp kiểm tra trùng ở backend [E2E-ENTRY-0091] | Critical | Untested |
| 92 | `E2E-ENTRY-0092` | Hành trình Nộp bài & Vote [Ranh giới Định danh (Guest Email vs Member JWT vs Admin Quản trị)] — Chống bấm đúp nút Submit Entry và nút Vote trên UI kết hợp kiểm tra trùng ở backend [E2E-ENTRY-0092] | Critical | Untested |
| 93 | `E2E-ENTRY-0093` | Hành trình Nộp bài & Vote [Chịu lỗi Hạ tầng (RedisVoteGuard Fallback SQL / WebSocket Reconnect)] — Chống bấm đúp nút Submit Entry và nút Vote trên UI kết hợp kiểm tra trùng ở backend [E2E-ENTRY-0093] | Critical | Untested |
| 94 | `E2E-ENTRY-0094` | Hành trình Nộp bài & Vote [Tương tranh Cao độ & Chống Gian lận Gửi Đúp (Concurrency / Replay)] — Chống bấm đúp nút Submit Entry và nút Vote trên UI kết hợp kiểm tra trùng ở backend [E2E-ENTRY-0094] | Critical | Untested |
| 95 | `E2E-ENTRY-0095` | Hành trình Nộp bài & Vote [Mobile 360x800, Tiếng Việt Unicode & Chống XSS Bảng Xếp hạng] — Chống bấm đúp nút Submit Entry và nút Vote trên UI kết hợp kiểm tra trùng ở backend [E2E-ENTRY-0095] | Critical | Untested |
| 96 | `E2E-ENTRY-0096` | Hành trình Nộp bài & Vote [Chuẩn Toàn Tuyến (UI -> Gateway -> ContestDb -> RedisVoteGuard -> SignalR)] — Bảo vệ XSS trong Tiêu đề bài dự thi, Nguyên liệu, Mẹo và Tên khách (`guestName`) hiển thị trên bảng bình chọn công khai và Admin [E2E-ENTRY-0096] | Critical | Untested |
| 97 | `E2E-ENTRY-0097` | Hành trình Nộp bài & Vote [Ranh giới Định danh (Guest Email vs Member JWT vs Admin Quản trị)] — Bảo vệ XSS trong Tiêu đề bài dự thi, Nguyên liệu, Mẹo và Tên khách (`guestName`) hiển thị trên bảng bình chọn công khai và Admin [E2E-ENTRY-0097] | Critical | Untested |
| 98 | `E2E-ENTRY-0098` | Hành trình Nộp bài & Vote [Chịu lỗi Hạ tầng (RedisVoteGuard Fallback SQL / WebSocket Reconnect)] — Bảo vệ XSS trong Tiêu đề bài dự thi, Nguyên liệu, Mẹo và Tên khách (`guestName`) hiển thị trên bảng bình chọn công khai và Admin [E2E-ENTRY-0098] | Critical | Untested |
| 99 | `E2E-ENTRY-0099` | Hành trình Nộp bài & Vote [Tương tranh Cao độ & Chống Gian lận Gửi Đúp (Concurrency / Replay)] — Bảo vệ XSS trong Tiêu đề bài dự thi, Nguyên liệu, Mẹo và Tên khách (`guestName`) hiển thị trên bảng bình chọn công khai và Admin [E2E-ENTRY-0099] | Critical | Untested |
| 100 | `E2E-ENTRY-0100` | Hành trình Nộp bài & Vote [Mobile 360x800, Tiếng Việt Unicode & Chống XSS Bảng Xếp hạng] — Bảo vệ XSS trong Tiêu đề bài dự thi, Nguyên liệu, Mẹo và Tên khách (`guestName`) hiển thị trên bảng bình chọn công khai và Admin [E2E-ENTRY-0100] | Critical | Untested |

## Chi tiết test case (đủ 14 phần tử)

### 1. E2E-ENTRY-0001 — Hành trình Nộp bài & Vote [Chuẩn Toàn Tuyến (UI -> Gateway -> ContestDb -> RedisVoteGuard -> SignalR)] — Admin tạo cuộc thi mới (`POST /api/contests`) -> phát `contest.created` -> tất cả Member Active nhận thông báo tức thì và mở `/contests/{id}` [E2E-ENTRY-0001]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 1 |
| 2 | **ID/Mã kiểm thử** | E2E-ENTRY-0001 |
| 3 | **Tên kiểm thử** | Hành trình Nộp bài & Vote [Chuẩn Toàn Tuyến (UI -> Gateway -> ContestDb -> RedisVoteGuard -> SignalR)] — Admin tạo cuộc thi mới (`POST /api/contests`) -> phát `contest.created` -> tất cả Member Active nhận thông báo tức thì và mở `/contests/{id}` [E2E-ENTRY-0001] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E nộp bài dự thi & bình chọn realtime ở nhánh 'Chuẩn Toàn Tuyến (UI -> Gateway -> ContestDb -> RedisVoteGuard -> SignalR)': Admin tạo cuộc thi mới (`POST /api/contests`) -> phát `contest.created` -> tất cả Member Active nhận thông báo tức thì và mở `/contests/{id}`. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập nhánh 'Chuẩn Toàn Tuyến (UI -> Gateway -> ContestDb -> RedisVoteGuard -> SignalR)' (Chromium 1280x800; ContestDb + Redis + SignalR /hub/contests live).<br>2. Thực hiện kịch bản: Admin tạo cuộc thi mới (`POST /api/contests`) -> phát `contest.created` -> tất cả Member Active nhận thông báo tức thì và mở `/contests/{id}` (contestType='RECIPE', StartDate=now, EndDate=now+14d) trên `/contests` hoặc `/contests/3001` qua Gateway :8000.<br>3. Kiểm tra SQL ContestDb, RedisVoteGuard, Outbox RabbitMQ và SignalR `/hub/contests`. |
| 7 | **Dữ liệu để kiểm thử** | branch='Chuẩn Toàn Tuyến (UI -> Gateway -> ContestDb -> RedisVoteGuard -> SignalR)' (Chromium 1280x800; ContestDb + Redis + SignalR /hub/contests live); contestType='RECIPE', StartDate=now, EndDate=now+14d |
| 8 | **Kết quả mong đợi** | Contest lưu trong `JamesThewContestDb`; Outbox phát `contest.created` -> `NotificationEventProcessor` gửi thông báo `'New contest: ...'` tới mọi Member Active kèm deep-link `/contests/{id}`. Trạng thái bài dự thi/lượt vote đồng bộ chính xác từ ContestDb qua RabbitMQ sang ContestLiveHub. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: ContestsPage/ContestDetailPage -> Gateway (/api/contests, /hub/contests) -> contest-service:5004 (RedisVoteGuard + Outbox contest.vote.casted) -> notification-service:5007 (ContestLiveHub). |

### 2. E2E-ENTRY-0002 — Hành trình Nộp bài & Vote [Ranh giới Định danh (Guest Email vs Member JWT vs Admin Quản trị)] — Admin tạo cuộc thi mới (`POST /api/contests`) -> phát `contest.created` -> tất cả Member Active nhận thông báo tức thì và mở `/contests/{id}` [E2E-ENTRY-0002]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 2 |
| 2 | **ID/Mã kiểm thử** | E2E-ENTRY-0002 |
| 3 | **Tên kiểm thử** | Hành trình Nộp bài & Vote [Ranh giới Định danh (Guest Email vs Member JWT vs Admin Quản trị)] — Admin tạo cuộc thi mới (`POST /api/contests`) -> phát `contest.created` -> tất cả Member Active nhận thông báo tức thì và mở `/contests/{id}` [E2E-ENTRY-0002] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E nộp bài dự thi & bình chọn realtime ở nhánh 'Ranh giới Định danh (Guest Email vs Member JWT vs Admin Quản trị)': Admin tạo cuộc thi mới (`POST /api/contests`) -> phát `contest.created` -> tất cả Member Active nhận thông báo tức thì và mở `/contests/{id}`. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập nhánh 'Ranh giới Định danh (Guest Email vs Member JWT vs Admin Quản trị)' (Gateway :8000 identity binding & PII protection check).<br>2. Thực hiện kịch bản: Admin tạo cuộc thi mới (`POST /api/contests`) -> phát `contest.created` -> tất cả Member Active nhận thông báo tức thì và mở `/contests/{id}` (contestType='RECIPE', StartDate=now, EndDate=now+14d) trên `/contests` hoặc `/contests/3001` qua Gateway :8000.<br>3. Kiểm tra SQL ContestDb, RedisVoteGuard, Outbox RabbitMQ và SignalR `/hub/contests`. |
| 7 | **Dữ liệu để kiểm thử** | branch='Ranh giới Định danh (Guest Email vs Member JWT vs Admin Quản trị)' (Gateway :8000 identity binding & PII protection check); contestType='RECIPE', StartDate=now, EndDate=now+14d |
| 8 | **Kết quả mong đợi** | Trong kịch bản 'Admin tạo cuộc thi mới (`POST /api/contests`) -> phát `contest.created` -> tất cả Member Active nhận thông báo tức thì và mở `/contests/{id}`': contest-service phân tách chặt chẽ định danh Guest (guestName/guestEmail) với UserId trong JWT và ẩn email cá nhân trên API công khai, bảo đảm: Contest lưu trong `JamesThewContestDb`; Outbox phát `contest.created` -> `NotificationEventProcessor` gửi thông báo `'New contest: ...'` tới mọi Member Active kèm deep-link `/contests/{id}`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: ContestsPage/ContestDetailPage -> Gateway (/api/contests, /hub/contests) -> contest-service:5004 (RedisVoteGuard + Outbox contest.vote.casted) -> notification-service:5007 (ContestLiveHub). |

### 3. E2E-ENTRY-0003 — Hành trình Nộp bài & Vote [Chịu lỗi Hạ tầng (RedisVoteGuard Fallback SQL / WebSocket Reconnect)] — Admin tạo cuộc thi mới (`POST /api/contests`) -> phát `contest.created` -> tất cả Member Active nhận thông báo tức thì và mở `/contests/{id}` [E2E-ENTRY-0003]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 3 |
| 2 | **ID/Mã kiểm thử** | E2E-ENTRY-0003 |
| 3 | **Tên kiểm thử** | Hành trình Nộp bài & Vote [Chịu lỗi Hạ tầng (RedisVoteGuard Fallback SQL / WebSocket Reconnect)] — Admin tạo cuộc thi mới (`POST /api/contests`) -> phát `contest.created` -> tất cả Member Active nhận thông báo tức thì và mở `/contests/{id}` [E2E-ENTRY-0003] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E nộp bài dự thi & bình chọn realtime ở nhánh 'Chịu lỗi Hạ tầng (RedisVoteGuard Fallback SQL / WebSocket Reconnect)': Admin tạo cuộc thi mới (`POST /api/contests`) -> phát `contest.created` -> tất cả Member Active nhận thông báo tức thì và mở `/contests/{id}`. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập nhánh 'Chịu lỗi Hạ tầng (RedisVoteGuard Fallback SQL / WebSocket Reconnect)' (Redis transient drop or WebSocket 3s interruption).<br>2. Thực hiện kịch bản: Admin tạo cuộc thi mới (`POST /api/contests`) -> phát `contest.created` -> tất cả Member Active nhận thông báo tức thì và mở `/contests/{id}` (contestType='RECIPE', StartDate=now, EndDate=now+14d) trên `/contests` hoặc `/contests/3001` qua Gateway :8000.<br>3. Kiểm tra SQL ContestDb, RedisVoteGuard, Outbox RabbitMQ và SignalR `/hub/contests`. |
| 7 | **Dữ liệu để kiểm thử** | branch='Chịu lỗi Hạ tầng (RedisVoteGuard Fallback SQL / WebSocket Reconnect)' (Redis transient drop or WebSocket 3s interruption); contestType='RECIPE', StartDate=now, EndDate=now+14d |
| 8 | **Kết quả mong đợi** | Khi Redis hoặc kết nối WebSocket gián đoạn tạm thời trong lúc chạy 'Admin tạo cuộc thi mới (`POST /api/contests`) -> phát `contest.created` -> tất cả Member Active nhận thông báo tức thì và mở `/contests/{id}`': SQL unique constraint và cơ chế auto-reconnect bảo vệ dữ liệu không lỗi 500, hội tụ đúng: Contest lưu trong `JamesThewContestDb`; Outbox phát `contest.created` -> `NotificationEventProcessor` gửi thông báo `'New contest: ...'` tới mọi Member Active kèm deep-link `/contests/{id}`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: ContestsPage/ContestDetailPage -> Gateway (/api/contests, /hub/contests) -> contest-service:5004 (RedisVoteGuard + Outbox contest.vote.casted) -> notification-service:5007 (ContestLiveHub). |

### 4. E2E-ENTRY-0004 — Hành trình Nộp bài & Vote [Tương tranh Cao độ & Chống Gian lận Gửi Đúp (Concurrency / Replay)] — Admin tạo cuộc thi mới (`POST /api/contests`) -> phát `contest.created` -> tất cả Member Active nhận thông báo tức thì và mở `/contests/{id}` [E2E-ENTRY-0004]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 4 |
| 2 | **ID/Mã kiểm thử** | E2E-ENTRY-0004 |
| 3 | **Tên kiểm thử** | Hành trình Nộp bài & Vote [Tương tranh Cao độ & Chống Gian lận Gửi Đúp (Concurrency / Replay)] — Admin tạo cuộc thi mới (`POST /api/contests`) -> phát `contest.created` -> tất cả Member Active nhận thông báo tức thì và mở `/contests/{id}` [E2E-ENTRY-0004] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E nộp bài dự thi & bình chọn realtime ở nhánh 'Tương tranh Cao độ & Chống Gian lận Gửi Đúp (Concurrency / Replay)': Admin tạo cuộc thi mới (`POST /api/contests`) -> phát `contest.created` -> tất cả Member Active nhận thông báo tức thì và mở `/contests/{id}`. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập nhánh 'Tương tranh Cao độ & Chống Gian lận Gửi Đúp (Concurrency / Replay)' (Parallel burst requests + rapid UI double-click under 400ms RTT).<br>2. Thực hiện kịch bản: Admin tạo cuộc thi mới (`POST /api/contests`) -> phát `contest.created` -> tất cả Member Active nhận thông báo tức thì và mở `/contests/{id}` (contestType='RECIPE', StartDate=now, EndDate=now+14d) trên `/contests` hoặc `/contests/3001` qua Gateway :8000.<br>3. Kiểm tra SQL ContestDb, RedisVoteGuard, Outbox RabbitMQ và SignalR `/hub/contests`. |
| 7 | **Dữ liệu để kiểm thử** | branch='Tương tranh Cao độ & Chống Gian lận Gửi Đúp (Concurrency / Replay)' (Parallel burst requests + rapid UI double-click under 400ms RTT); contestType='RECIPE', StartDate=now, EndDate=now+14d |
| 8 | **Kết quả mong đợi** | Dưới tải tương tranh song song và bấm đúp trên luồng 'Admin tạo cuộc thi mới (`POST /api/contests`) -> phát `contest.created` -> tất cả Member Active nhận thông báo tức thì và mở `/contests/{id}`': khóa nguyên tử Redis + ràng buộc SQL chặn mọi phiếu/bài trùng lặp, giữ chính xác: Contest lưu trong `JamesThewContestDb`; Outbox phát `contest.created` -> `NotificationEventProcessor` gửi thông báo `'New contest: ...'` tới mọi Member Active kèm deep-link `/contests/{id}`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: ContestsPage/ContestDetailPage -> Gateway (/api/contests, /hub/contests) -> contest-service:5004 (RedisVoteGuard + Outbox contest.vote.casted) -> notification-service:5007 (ContestLiveHub). |

### 5. E2E-ENTRY-0005 — Hành trình Nộp bài & Vote [Mobile 360x800, Tiếng Việt Unicode & Chống XSS Bảng Xếp hạng] — Admin tạo cuộc thi mới (`POST /api/contests`) -> phát `contest.created` -> tất cả Member Active nhận thông báo tức thì và mở `/contests/{id}` [E2E-ENTRY-0005]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 5 |
| 2 | **ID/Mã kiểm thử** | E2E-ENTRY-0005 |
| 3 | **Tên kiểm thử** | Hành trình Nộp bài & Vote [Mobile 360x800, Tiếng Việt Unicode & Chống XSS Bảng Xếp hạng] — Admin tạo cuộc thi mới (`POST /api/contests`) -> phát `contest.created` -> tất cả Member Active nhận thông báo tức thì và mở `/contests/{id}` [E2E-ENTRY-0005] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E nộp bài dự thi & bình chọn realtime ở nhánh 'Mobile 360x800, Tiếng Việt Unicode & Chống XSS Bảng Xếp hạng': Admin tạo cuộc thi mới (`POST /api/contests`) -> phát `contest.created` -> tất cả Member Active nhận thông báo tức thì và mở `/contests/{id}`. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập nhánh 'Mobile 360x800, Tiếng Việt Unicode & Chống XSS Bảng Xếp hạng' (Mobile 360x800; UTF-8 Vietnamese + HTML/script sanitization).<br>2. Thực hiện kịch bản: Admin tạo cuộc thi mới (`POST /api/contests`) -> phát `contest.created` -> tất cả Member Active nhận thông báo tức thì và mở `/contests/{id}` (contestType='RECIPE', StartDate=now, EndDate=now+14d) trên `/contests` hoặc `/contests/3001` qua Gateway :8000.<br>3. Kiểm tra SQL ContestDb, RedisVoteGuard, Outbox RabbitMQ và SignalR `/hub/contests`. |
| 7 | **Dữ liệu để kiểm thử** | branch='Mobile 360x800, Tiếng Việt Unicode & Chống XSS Bảng Xếp hạng' (Mobile 360x800; UTF-8 Vietnamese + HTML/script sanitization); contestType='RECIPE', StartDate=now, EndDate=now+14d |
| 8 | **Kết quả mong đợi** | Trên Mobile 360x800 với nội dung tiếng Việt có dấu: modal nộp bài/vote và bảng xếp hạng hiển thị mượt không tràn ngang, escape an toàn mọi chuỗi script và đạt: Contest lưu trong `JamesThewContestDb`; Outbox phát `contest.created` -> `NotificationEventProcessor` gửi thông báo `'New contest: ...'` tới mọi Member Active kèm deep-link `/contests/{id}`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: ContestsPage/ContestDetailPage -> Gateway (/api/contests, /hub/contests) -> contest-service:5004 (RedisVoteGuard + Outbox contest.vote.casted) -> notification-service:5007 (ContestLiveHub). |

### 6. E2E-ENTRY-0006 — Hành trình Nộp bài & Vote [Chuẩn Toàn Tuyến (UI -> Gateway -> ContestDb -> RedisVoteGuard -> SignalR)] — Guest ẩn danh nộp bài dự thi loại `RECIPE` (`guestName` + `guestEmail` + `ingredients` + `cookingProcedure`) trên `/contests/3001` [E2E-ENTRY-0006]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 6 |
| 2 | **ID/Mã kiểm thử** | E2E-ENTRY-0006 |
| 3 | **Tên kiểm thử** | Hành trình Nộp bài & Vote [Chuẩn Toàn Tuyến (UI -> Gateway -> ContestDb -> RedisVoteGuard -> SignalR)] — Guest ẩn danh nộp bài dự thi loại `RECIPE` (`guestName` + `guestEmail` + `ingredients` + `cookingProcedure`) trên `/contests/3001` [E2E-ENTRY-0006] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E nộp bài dự thi & bình chọn realtime ở nhánh 'Chuẩn Toàn Tuyến (UI -> Gateway -> ContestDb -> RedisVoteGuard -> SignalR)': Guest ẩn danh nộp bài dự thi loại `RECIPE` (`guestName` + `guestEmail` + `ingredients` + `cookingProcedure`) trên `/contests/3001`. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập nhánh 'Chuẩn Toàn Tuyến (UI -> Gateway -> ContestDb -> RedisVoteGuard -> SignalR)' (Chromium 1280x800; ContestDb + Redis + SignalR /hub/contests live).<br>2. Thực hiện kịch bản: Guest ẩn danh nộp bài dự thi loại `RECIPE` (`guestName` + `guestEmail` + `ingredients` + `cookingProcedure`) trên `/contests/3001` (isAuthenticated=false; POST `/api/contests/3001/entries`) trên `/contests` hoặc `/contests/3001` qua Gateway :8000.<br>3. Kiểm tra SQL ContestDb, RedisVoteGuard, Outbox RabbitMQ và SignalR `/hub/contests`. |
| 7 | **Dữ liệu để kiểm thử** | branch='Chuẩn Toàn Tuyến (UI -> Gateway -> ContestDb -> RedisVoteGuard -> SignalR)' (Chromium 1280x800; ContestDb + Redis + SignalR /hub/contests live); isAuthenticated=false; POST `/api/contests/3001/entries` |
| 8 | **Kết quả mong đợi** | HTTP 201 Created; bài dự thi xuất hiện ngay trong danh sách cộng đồng với `EntryCount` tăng +1; email cá nhân của Guest không bị lộ công khai cho người xem khác. Trạng thái bài dự thi/lượt vote đồng bộ chính xác từ ContestDb qua RabbitMQ sang ContestLiveHub. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: ContestsPage/ContestDetailPage -> Gateway (/api/contests, /hub/contests) -> contest-service:5004 (RedisVoteGuard + Outbox contest.vote.casted) -> notification-service:5007 (ContestLiveHub). |

### 7. E2E-ENTRY-0007 — Hành trình Nộp bài & Vote [Ranh giới Định danh (Guest Email vs Member JWT vs Admin Quản trị)] — Guest ẩn danh nộp bài dự thi loại `RECIPE` (`guestName` + `guestEmail` + `ingredients` + `cookingProcedure`) trên `/contests/3001` [E2E-ENTRY-0007]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 7 |
| 2 | **ID/Mã kiểm thử** | E2E-ENTRY-0007 |
| 3 | **Tên kiểm thử** | Hành trình Nộp bài & Vote [Ranh giới Định danh (Guest Email vs Member JWT vs Admin Quản trị)] — Guest ẩn danh nộp bài dự thi loại `RECIPE` (`guestName` + `guestEmail` + `ingredients` + `cookingProcedure`) trên `/contests/3001` [E2E-ENTRY-0007] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E nộp bài dự thi & bình chọn realtime ở nhánh 'Ranh giới Định danh (Guest Email vs Member JWT vs Admin Quản trị)': Guest ẩn danh nộp bài dự thi loại `RECIPE` (`guestName` + `guestEmail` + `ingredients` + `cookingProcedure`) trên `/contests/3001`. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập nhánh 'Ranh giới Định danh (Guest Email vs Member JWT vs Admin Quản trị)' (Gateway :8000 identity binding & PII protection check).<br>2. Thực hiện kịch bản: Guest ẩn danh nộp bài dự thi loại `RECIPE` (`guestName` + `guestEmail` + `ingredients` + `cookingProcedure`) trên `/contests/3001` (isAuthenticated=false; POST `/api/contests/3001/entries`) trên `/contests` hoặc `/contests/3001` qua Gateway :8000.<br>3. Kiểm tra SQL ContestDb, RedisVoteGuard, Outbox RabbitMQ và SignalR `/hub/contests`. |
| 7 | **Dữ liệu để kiểm thử** | branch='Ranh giới Định danh (Guest Email vs Member JWT vs Admin Quản trị)' (Gateway :8000 identity binding & PII protection check); isAuthenticated=false; POST `/api/contests/3001/entries` |
| 8 | **Kết quả mong đợi** | Trong kịch bản 'Guest ẩn danh nộp bài dự thi loại `RECIPE` (`guestName` + `guestEmail` + `ingredients` + `cookingProcedure`) trên `/contests/3001`': contest-service phân tách chặt chẽ định danh Guest (guestName/guestEmail) với UserId trong JWT và ẩn email cá nhân trên API công khai, bảo đảm: HTTP 201 Created; bài dự thi xuất hiện ngay trong danh sách cộng đồng với `EntryCount` tăng +1; email cá nhân của Guest không bị lộ công khai cho người xem khác. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: ContestsPage/ContestDetailPage -> Gateway (/api/contests, /hub/contests) -> contest-service:5004 (RedisVoteGuard + Outbox contest.vote.casted) -> notification-service:5007 (ContestLiveHub). |

### 8. E2E-ENTRY-0008 — Hành trình Nộp bài & Vote [Chịu lỗi Hạ tầng (RedisVoteGuard Fallback SQL / WebSocket Reconnect)] — Guest ẩn danh nộp bài dự thi loại `RECIPE` (`guestName` + `guestEmail` + `ingredients` + `cookingProcedure`) trên `/contests/3001` [E2E-ENTRY-0008]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 8 |
| 2 | **ID/Mã kiểm thử** | E2E-ENTRY-0008 |
| 3 | **Tên kiểm thử** | Hành trình Nộp bài & Vote [Chịu lỗi Hạ tầng (RedisVoteGuard Fallback SQL / WebSocket Reconnect)] — Guest ẩn danh nộp bài dự thi loại `RECIPE` (`guestName` + `guestEmail` + `ingredients` + `cookingProcedure`) trên `/contests/3001` [E2E-ENTRY-0008] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E nộp bài dự thi & bình chọn realtime ở nhánh 'Chịu lỗi Hạ tầng (RedisVoteGuard Fallback SQL / WebSocket Reconnect)': Guest ẩn danh nộp bài dự thi loại `RECIPE` (`guestName` + `guestEmail` + `ingredients` + `cookingProcedure`) trên `/contests/3001`. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập nhánh 'Chịu lỗi Hạ tầng (RedisVoteGuard Fallback SQL / WebSocket Reconnect)' (Redis transient drop or WebSocket 3s interruption).<br>2. Thực hiện kịch bản: Guest ẩn danh nộp bài dự thi loại `RECIPE` (`guestName` + `guestEmail` + `ingredients` + `cookingProcedure`) trên `/contests/3001` (isAuthenticated=false; POST `/api/contests/3001/entries`) trên `/contests` hoặc `/contests/3001` qua Gateway :8000.<br>3. Kiểm tra SQL ContestDb, RedisVoteGuard, Outbox RabbitMQ và SignalR `/hub/contests`. |
| 7 | **Dữ liệu để kiểm thử** | branch='Chịu lỗi Hạ tầng (RedisVoteGuard Fallback SQL / WebSocket Reconnect)' (Redis transient drop or WebSocket 3s interruption); isAuthenticated=false; POST `/api/contests/3001/entries` |
| 8 | **Kết quả mong đợi** | Khi Redis hoặc kết nối WebSocket gián đoạn tạm thời trong lúc chạy 'Guest ẩn danh nộp bài dự thi loại `RECIPE` (`guestName` + `guestEmail` + `ingredients` + `cookingProcedure`) trên `/contests/3001`': SQL unique constraint và cơ chế auto-reconnect bảo vệ dữ liệu không lỗi 500, hội tụ đúng: HTTP 201 Created; bài dự thi xuất hiện ngay trong danh sách cộng đồng với `EntryCount` tăng +1; email cá nhân của Guest không bị lộ công khai cho người xem khác. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: ContestsPage/ContestDetailPage -> Gateway (/api/contests, /hub/contests) -> contest-service:5004 (RedisVoteGuard + Outbox contest.vote.casted) -> notification-service:5007 (ContestLiveHub). |

### 9. E2E-ENTRY-0009 — Hành trình Nộp bài & Vote [Tương tranh Cao độ & Chống Gian lận Gửi Đúp (Concurrency / Replay)] — Guest ẩn danh nộp bài dự thi loại `RECIPE` (`guestName` + `guestEmail` + `ingredients` + `cookingProcedure`) trên `/contests/3001` [E2E-ENTRY-0009]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 9 |
| 2 | **ID/Mã kiểm thử** | E2E-ENTRY-0009 |
| 3 | **Tên kiểm thử** | Hành trình Nộp bài & Vote [Tương tranh Cao độ & Chống Gian lận Gửi Đúp (Concurrency / Replay)] — Guest ẩn danh nộp bài dự thi loại `RECIPE` (`guestName` + `guestEmail` + `ingredients` + `cookingProcedure`) trên `/contests/3001` [E2E-ENTRY-0009] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E nộp bài dự thi & bình chọn realtime ở nhánh 'Tương tranh Cao độ & Chống Gian lận Gửi Đúp (Concurrency / Replay)': Guest ẩn danh nộp bài dự thi loại `RECIPE` (`guestName` + `guestEmail` + `ingredients` + `cookingProcedure`) trên `/contests/3001`. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập nhánh 'Tương tranh Cao độ & Chống Gian lận Gửi Đúp (Concurrency / Replay)' (Parallel burst requests + rapid UI double-click under 400ms RTT).<br>2. Thực hiện kịch bản: Guest ẩn danh nộp bài dự thi loại `RECIPE` (`guestName` + `guestEmail` + `ingredients` + `cookingProcedure`) trên `/contests/3001` (isAuthenticated=false; POST `/api/contests/3001/entries`) trên `/contests` hoặc `/contests/3001` qua Gateway :8000.<br>3. Kiểm tra SQL ContestDb, RedisVoteGuard, Outbox RabbitMQ và SignalR `/hub/contests`. |
| 7 | **Dữ liệu để kiểm thử** | branch='Tương tranh Cao độ & Chống Gian lận Gửi Đúp (Concurrency / Replay)' (Parallel burst requests + rapid UI double-click under 400ms RTT); isAuthenticated=false; POST `/api/contests/3001/entries` |
| 8 | **Kết quả mong đợi** | Dưới tải tương tranh song song và bấm đúp trên luồng 'Guest ẩn danh nộp bài dự thi loại `RECIPE` (`guestName` + `guestEmail` + `ingredients` + `cookingProcedure`) trên `/contests/3001`': khóa nguyên tử Redis + ràng buộc SQL chặn mọi phiếu/bài trùng lặp, giữ chính xác: HTTP 201 Created; bài dự thi xuất hiện ngay trong danh sách cộng đồng với `EntryCount` tăng +1; email cá nhân của Guest không bị lộ công khai cho người xem khác. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: ContestsPage/ContestDetailPage -> Gateway (/api/contests, /hub/contests) -> contest-service:5004 (RedisVoteGuard + Outbox contest.vote.casted) -> notification-service:5007 (ContestLiveHub). |

### 10. E2E-ENTRY-0010 — Hành trình Nộp bài & Vote [Mobile 360x800, Tiếng Việt Unicode & Chống XSS Bảng Xếp hạng] — Guest ẩn danh nộp bài dự thi loại `RECIPE` (`guestName` + `guestEmail` + `ingredients` + `cookingProcedure`) trên `/contests/3001` [E2E-ENTRY-0010]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 10 |
| 2 | **ID/Mã kiểm thử** | E2E-ENTRY-0010 |
| 3 | **Tên kiểm thử** | Hành trình Nộp bài & Vote [Mobile 360x800, Tiếng Việt Unicode & Chống XSS Bảng Xếp hạng] — Guest ẩn danh nộp bài dự thi loại `RECIPE` (`guestName` + `guestEmail` + `ingredients` + `cookingProcedure`) trên `/contests/3001` [E2E-ENTRY-0010] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E nộp bài dự thi & bình chọn realtime ở nhánh 'Mobile 360x800, Tiếng Việt Unicode & Chống XSS Bảng Xếp hạng': Guest ẩn danh nộp bài dự thi loại `RECIPE` (`guestName` + `guestEmail` + `ingredients` + `cookingProcedure`) trên `/contests/3001`. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập nhánh 'Mobile 360x800, Tiếng Việt Unicode & Chống XSS Bảng Xếp hạng' (Mobile 360x800; UTF-8 Vietnamese + HTML/script sanitization).<br>2. Thực hiện kịch bản: Guest ẩn danh nộp bài dự thi loại `RECIPE` (`guestName` + `guestEmail` + `ingredients` + `cookingProcedure`) trên `/contests/3001` (isAuthenticated=false; POST `/api/contests/3001/entries`) trên `/contests` hoặc `/contests/3001` qua Gateway :8000.<br>3. Kiểm tra SQL ContestDb, RedisVoteGuard, Outbox RabbitMQ và SignalR `/hub/contests`. |
| 7 | **Dữ liệu để kiểm thử** | branch='Mobile 360x800, Tiếng Việt Unicode & Chống XSS Bảng Xếp hạng' (Mobile 360x800; UTF-8 Vietnamese + HTML/script sanitization); isAuthenticated=false; POST `/api/contests/3001/entries` |
| 8 | **Kết quả mong đợi** | Trên Mobile 360x800 với nội dung tiếng Việt có dấu: modal nộp bài/vote và bảng xếp hạng hiển thị mượt không tràn ngang, escape an toàn mọi chuỗi script và đạt: HTTP 201 Created; bài dự thi xuất hiện ngay trong danh sách cộng đồng với `EntryCount` tăng +1; email cá nhân của Guest không bị lộ công khai cho người xem khác. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: ContestsPage/ContestDetailPage -> Gateway (/api/contests, /hub/contests) -> contest-service:5004 (RedisVoteGuard + Outbox contest.vote.casted) -> notification-service:5007 (ContestLiveHub). |

### 11. E2E-ENTRY-0011 — Hành trình Nộp bài & Vote [Chuẩn Toàn Tuyến (UI -> Gateway -> ContestDb -> RedisVoteGuard -> SignalR)] — Member đã đăng nhập nộp bài dự thi loại `TIP` (`tipContent`) trên `/contests/3002` gắn chặt `UserId` từ JWT [E2E-ENTRY-0011]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 11 |
| 2 | **ID/Mã kiểm thử** | E2E-ENTRY-0011 |
| 3 | **Tên kiểm thử** | Hành trình Nộp bài & Vote [Chuẩn Toàn Tuyến (UI -> Gateway -> ContestDb -> RedisVoteGuard -> SignalR)] — Member đã đăng nhập nộp bài dự thi loại `TIP` (`tipContent`) trên `/contests/3002` gắn chặt `UserId` từ JWT [E2E-ENTRY-0011] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E nộp bài dự thi & bình chọn realtime ở nhánh 'Chuẩn Toàn Tuyến (UI -> Gateway -> ContestDb -> RedisVoteGuard -> SignalR)': Member đã đăng nhập nộp bài dự thi loại `TIP` (`tipContent`) trên `/contests/3002` gắn chặt `UserId` từ JWT. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập nhánh 'Chuẩn Toàn Tuyến (UI -> Gateway -> ContestDb -> RedisVoteGuard -> SignalR)' (Chromium 1280x800; ContestDb + Redis + SignalR /hub/contests live).<br>2. Thực hiện kịch bản: Member đã đăng nhập nộp bài dự thi loại `TIP` (`tipContent`) trên `/contests/3002` gắn chặt `UserId` từ JWT (isAuthenticated=true; contestType='TIP') trên `/contests` hoặc `/contests/3001` qua Gateway :8000.<br>3. Kiểm tra SQL ContestDb, RedisVoteGuard, Outbox RabbitMQ và SignalR `/hub/contests`. |
| 7 | **Dữ liệu để kiểm thử** | branch='Chuẩn Toàn Tuyến (UI -> Gateway -> ContestDb -> RedisVoteGuard -> SignalR)' (Chromium 1280x800; ContestDb + Redis + SignalR /hub/contests live); isAuthenticated=true; contestType='TIP' |
| 8 | **Kết quả mong đợi** | UI gửi `guestName=null, guestEmail=null`; `contest-service` lấy định danh từ JWT claims, tạo đúng 1 bài dự thi gắn với tài khoản Member. Trạng thái bài dự thi/lượt vote đồng bộ chính xác từ ContestDb qua RabbitMQ sang ContestLiveHub. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: ContestsPage/ContestDetailPage -> Gateway (/api/contests, /hub/contests) -> contest-service:5004 (RedisVoteGuard + Outbox contest.vote.casted) -> notification-service:5007 (ContestLiveHub). |

### 12. E2E-ENTRY-0012 — Hành trình Nộp bài & Vote [Ranh giới Định danh (Guest Email vs Member JWT vs Admin Quản trị)] — Member đã đăng nhập nộp bài dự thi loại `TIP` (`tipContent`) trên `/contests/3002` gắn chặt `UserId` từ JWT [E2E-ENTRY-0012]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 12 |
| 2 | **ID/Mã kiểm thử** | E2E-ENTRY-0012 |
| 3 | **Tên kiểm thử** | Hành trình Nộp bài & Vote [Ranh giới Định danh (Guest Email vs Member JWT vs Admin Quản trị)] — Member đã đăng nhập nộp bài dự thi loại `TIP` (`tipContent`) trên `/contests/3002` gắn chặt `UserId` từ JWT [E2E-ENTRY-0012] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E nộp bài dự thi & bình chọn realtime ở nhánh 'Ranh giới Định danh (Guest Email vs Member JWT vs Admin Quản trị)': Member đã đăng nhập nộp bài dự thi loại `TIP` (`tipContent`) trên `/contests/3002` gắn chặt `UserId` từ JWT. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập nhánh 'Ranh giới Định danh (Guest Email vs Member JWT vs Admin Quản trị)' (Gateway :8000 identity binding & PII protection check).<br>2. Thực hiện kịch bản: Member đã đăng nhập nộp bài dự thi loại `TIP` (`tipContent`) trên `/contests/3002` gắn chặt `UserId` từ JWT (isAuthenticated=true; contestType='TIP') trên `/contests` hoặc `/contests/3001` qua Gateway :8000.<br>3. Kiểm tra SQL ContestDb, RedisVoteGuard, Outbox RabbitMQ và SignalR `/hub/contests`. |
| 7 | **Dữ liệu để kiểm thử** | branch='Ranh giới Định danh (Guest Email vs Member JWT vs Admin Quản trị)' (Gateway :8000 identity binding & PII protection check); isAuthenticated=true; contestType='TIP' |
| 8 | **Kết quả mong đợi** | Trong kịch bản 'Member đã đăng nhập nộp bài dự thi loại `TIP` (`tipContent`) trên `/contests/3002` gắn chặt `UserId` từ JWT': contest-service phân tách chặt chẽ định danh Guest (guestName/guestEmail) với UserId trong JWT và ẩn email cá nhân trên API công khai, bảo đảm: UI gửi `guestName=null, guestEmail=null`; `contest-service` lấy định danh từ JWT claims, tạo đúng 1 bài dự thi gắn với tài khoản Member. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: ContestsPage/ContestDetailPage -> Gateway (/api/contests, /hub/contests) -> contest-service:5004 (RedisVoteGuard + Outbox contest.vote.casted) -> notification-service:5007 (ContestLiveHub). |

### 13. E2E-ENTRY-0013 — Hành trình Nộp bài & Vote [Chịu lỗi Hạ tầng (RedisVoteGuard Fallback SQL / WebSocket Reconnect)] — Member đã đăng nhập nộp bài dự thi loại `TIP` (`tipContent`) trên `/contests/3002` gắn chặt `UserId` từ JWT [E2E-ENTRY-0013]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 13 |
| 2 | **ID/Mã kiểm thử** | E2E-ENTRY-0013 |
| 3 | **Tên kiểm thử** | Hành trình Nộp bài & Vote [Chịu lỗi Hạ tầng (RedisVoteGuard Fallback SQL / WebSocket Reconnect)] — Member đã đăng nhập nộp bài dự thi loại `TIP` (`tipContent`) trên `/contests/3002` gắn chặt `UserId` từ JWT [E2E-ENTRY-0013] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E nộp bài dự thi & bình chọn realtime ở nhánh 'Chịu lỗi Hạ tầng (RedisVoteGuard Fallback SQL / WebSocket Reconnect)': Member đã đăng nhập nộp bài dự thi loại `TIP` (`tipContent`) trên `/contests/3002` gắn chặt `UserId` từ JWT. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập nhánh 'Chịu lỗi Hạ tầng (RedisVoteGuard Fallback SQL / WebSocket Reconnect)' (Redis transient drop or WebSocket 3s interruption).<br>2. Thực hiện kịch bản: Member đã đăng nhập nộp bài dự thi loại `TIP` (`tipContent`) trên `/contests/3002` gắn chặt `UserId` từ JWT (isAuthenticated=true; contestType='TIP') trên `/contests` hoặc `/contests/3001` qua Gateway :8000.<br>3. Kiểm tra SQL ContestDb, RedisVoteGuard, Outbox RabbitMQ và SignalR `/hub/contests`. |
| 7 | **Dữ liệu để kiểm thử** | branch='Chịu lỗi Hạ tầng (RedisVoteGuard Fallback SQL / WebSocket Reconnect)' (Redis transient drop or WebSocket 3s interruption); isAuthenticated=true; contestType='TIP' |
| 8 | **Kết quả mong đợi** | Khi Redis hoặc kết nối WebSocket gián đoạn tạm thời trong lúc chạy 'Member đã đăng nhập nộp bài dự thi loại `TIP` (`tipContent`) trên `/contests/3002` gắn chặt `UserId` từ JWT': SQL unique constraint và cơ chế auto-reconnect bảo vệ dữ liệu không lỗi 500, hội tụ đúng: UI gửi `guestName=null, guestEmail=null`; `contest-service` lấy định danh từ JWT claims, tạo đúng 1 bài dự thi gắn với tài khoản Member. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: ContestsPage/ContestDetailPage -> Gateway (/api/contests, /hub/contests) -> contest-service:5004 (RedisVoteGuard + Outbox contest.vote.casted) -> notification-service:5007 (ContestLiveHub). |

### 14. E2E-ENTRY-0014 — Hành trình Nộp bài & Vote [Tương tranh Cao độ & Chống Gian lận Gửi Đúp (Concurrency / Replay)] — Member đã đăng nhập nộp bài dự thi loại `TIP` (`tipContent`) trên `/contests/3002` gắn chặt `UserId` từ JWT [E2E-ENTRY-0014]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 14 |
| 2 | **ID/Mã kiểm thử** | E2E-ENTRY-0014 |
| 3 | **Tên kiểm thử** | Hành trình Nộp bài & Vote [Tương tranh Cao độ & Chống Gian lận Gửi Đúp (Concurrency / Replay)] — Member đã đăng nhập nộp bài dự thi loại `TIP` (`tipContent`) trên `/contests/3002` gắn chặt `UserId` từ JWT [E2E-ENTRY-0014] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E nộp bài dự thi & bình chọn realtime ở nhánh 'Tương tranh Cao độ & Chống Gian lận Gửi Đúp (Concurrency / Replay)': Member đã đăng nhập nộp bài dự thi loại `TIP` (`tipContent`) trên `/contests/3002` gắn chặt `UserId` từ JWT. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập nhánh 'Tương tranh Cao độ & Chống Gian lận Gửi Đúp (Concurrency / Replay)' (Parallel burst requests + rapid UI double-click under 400ms RTT).<br>2. Thực hiện kịch bản: Member đã đăng nhập nộp bài dự thi loại `TIP` (`tipContent`) trên `/contests/3002` gắn chặt `UserId` từ JWT (isAuthenticated=true; contestType='TIP') trên `/contests` hoặc `/contests/3001` qua Gateway :8000.<br>3. Kiểm tra SQL ContestDb, RedisVoteGuard, Outbox RabbitMQ và SignalR `/hub/contests`. |
| 7 | **Dữ liệu để kiểm thử** | branch='Tương tranh Cao độ & Chống Gian lận Gửi Đúp (Concurrency / Replay)' (Parallel burst requests + rapid UI double-click under 400ms RTT); isAuthenticated=true; contestType='TIP' |
| 8 | **Kết quả mong đợi** | Dưới tải tương tranh song song và bấm đúp trên luồng 'Member đã đăng nhập nộp bài dự thi loại `TIP` (`tipContent`) trên `/contests/3002` gắn chặt `UserId` từ JWT': khóa nguyên tử Redis + ràng buộc SQL chặn mọi phiếu/bài trùng lặp, giữ chính xác: UI gửi `guestName=null, guestEmail=null`; `contest-service` lấy định danh từ JWT claims, tạo đúng 1 bài dự thi gắn với tài khoản Member. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: ContestsPage/ContestDetailPage -> Gateway (/api/contests, /hub/contests) -> contest-service:5004 (RedisVoteGuard + Outbox contest.vote.casted) -> notification-service:5007 (ContestLiveHub). |

### 15. E2E-ENTRY-0015 — Hành trình Nộp bài & Vote [Mobile 360x800, Tiếng Việt Unicode & Chống XSS Bảng Xếp hạng] — Member đã đăng nhập nộp bài dự thi loại `TIP` (`tipContent`) trên `/contests/3002` gắn chặt `UserId` từ JWT [E2E-ENTRY-0015]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 15 |
| 2 | **ID/Mã kiểm thử** | E2E-ENTRY-0015 |
| 3 | **Tên kiểm thử** | Hành trình Nộp bài & Vote [Mobile 360x800, Tiếng Việt Unicode & Chống XSS Bảng Xếp hạng] — Member đã đăng nhập nộp bài dự thi loại `TIP` (`tipContent`) trên `/contests/3002` gắn chặt `UserId` từ JWT [E2E-ENTRY-0015] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E nộp bài dự thi & bình chọn realtime ở nhánh 'Mobile 360x800, Tiếng Việt Unicode & Chống XSS Bảng Xếp hạng': Member đã đăng nhập nộp bài dự thi loại `TIP` (`tipContent`) trên `/contests/3002` gắn chặt `UserId` từ JWT. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập nhánh 'Mobile 360x800, Tiếng Việt Unicode & Chống XSS Bảng Xếp hạng' (Mobile 360x800; UTF-8 Vietnamese + HTML/script sanitization).<br>2. Thực hiện kịch bản: Member đã đăng nhập nộp bài dự thi loại `TIP` (`tipContent`) trên `/contests/3002` gắn chặt `UserId` từ JWT (isAuthenticated=true; contestType='TIP') trên `/contests` hoặc `/contests/3001` qua Gateway :8000.<br>3. Kiểm tra SQL ContestDb, RedisVoteGuard, Outbox RabbitMQ và SignalR `/hub/contests`. |
| 7 | **Dữ liệu để kiểm thử** | branch='Mobile 360x800, Tiếng Việt Unicode & Chống XSS Bảng Xếp hạng' (Mobile 360x800; UTF-8 Vietnamese + HTML/script sanitization); isAuthenticated=true; contestType='TIP' |
| 8 | **Kết quả mong đợi** | Trên Mobile 360x800 với nội dung tiếng Việt có dấu: modal nộp bài/vote và bảng xếp hạng hiển thị mượt không tràn ngang, escape an toàn mọi chuỗi script và đạt: UI gửi `guestName=null, guestEmail=null`; `contest-service` lấy định danh từ JWT claims, tạo đúng 1 bài dự thi gắn với tài khoản Member. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: ContestsPage/ContestDetailPage -> Gateway (/api/contests, /hub/contests) -> contest-service:5004 (RedisVoteGuard + Outbox contest.vote.casted) -> notification-service:5007 (ContestLiveHub). |

### 16. E2E-ENTRY-0016 — Hành trình Nộp bài & Vote [Chuẩn Toàn Tuyến (UI -> Gateway -> ContestDb -> RedisVoteGuard -> SignalR)] — Chặn nộp bài thiếu trường bắt buộc theo loại cuộc thi (`RECIPE` thiếu nguyên liệu/cách nấu; `TIP` thiếu `tipContent`; Guest thiếu tên/email) [E2E-ENTRY-0016]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 16 |
| 2 | **ID/Mã kiểm thử** | E2E-ENTRY-0016 |
| 3 | **Tên kiểm thử** | Hành trình Nộp bài & Vote [Chuẩn Toàn Tuyến (UI -> Gateway -> ContestDb -> RedisVoteGuard -> SignalR)] — Chặn nộp bài thiếu trường bắt buộc theo loại cuộc thi (`RECIPE` thiếu nguyên liệu/cách nấu; `TIP` thiếu `tipContent`; Guest thiếu tên/email) [E2E-ENTRY-0016] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E nộp bài dự thi & bình chọn realtime ở nhánh 'Chuẩn Toàn Tuyến (UI -> Gateway -> ContestDb -> RedisVoteGuard -> SignalR)': Chặn nộp bài thiếu trường bắt buộc theo loại cuộc thi (`RECIPE` thiếu nguyên liệu/cách nấu; `TIP` thiếu `tipContent`; Guest thiếu tên/email). |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập nhánh 'Chuẩn Toàn Tuyến (UI -> Gateway -> ContestDb -> RedisVoteGuard -> SignalR)' (Chromium 1280x800; ContestDb + Redis + SignalR /hub/contests live).<br>2. Thực hiện kịch bản: Chặn nộp bài thiếu trường bắt buộc theo loại cuộc thi (`RECIPE` thiếu nguyên liệu/cách nấu; `TIP` thiếu `tipContent`; Guest thiếu tên/email) (Dữ liệu thiếu từng trường tại UI và gọi thẳng API qua Gateway) trên `/contests` hoặc `/contests/3001` qua Gateway :8000.<br>3. Kiểm tra SQL ContestDb, RedisVoteGuard, Outbox RabbitMQ và SignalR `/hub/contests`. |
| 7 | **Dữ liệu để kiểm thử** | branch='Chuẩn Toàn Tuyến (UI -> Gateway -> ContestDb -> RedisVoteGuard -> SignalR)' (Chromium 1280x800; ContestDb + Redis + SignalR /hub/contests live); Dữ liệu thiếu từng trường tại UI và gọi thẳng API qua Gateway |
| 8 | **Kết quả mong đợi** | UI chặn submit kèm thông báo rõ ràng; gọi API trực tiếp nhận `400 Bad Request`, không lưu bài dự thi rác. Trạng thái bài dự thi/lượt vote đồng bộ chính xác từ ContestDb qua RabbitMQ sang ContestLiveHub. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: ContestsPage/ContestDetailPage -> Gateway (/api/contests, /hub/contests) -> contest-service:5004 (RedisVoteGuard + Outbox contest.vote.casted) -> notification-service:5007 (ContestLiveHub). |

### 17. E2E-ENTRY-0017 — Hành trình Nộp bài & Vote [Ranh giới Định danh (Guest Email vs Member JWT vs Admin Quản trị)] — Chặn nộp bài thiếu trường bắt buộc theo loại cuộc thi (`RECIPE` thiếu nguyên liệu/cách nấu; `TIP` thiếu `tipContent`; Guest thiếu tên/email) [E2E-ENTRY-0017]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 17 |
| 2 | **ID/Mã kiểm thử** | E2E-ENTRY-0017 |
| 3 | **Tên kiểm thử** | Hành trình Nộp bài & Vote [Ranh giới Định danh (Guest Email vs Member JWT vs Admin Quản trị)] — Chặn nộp bài thiếu trường bắt buộc theo loại cuộc thi (`RECIPE` thiếu nguyên liệu/cách nấu; `TIP` thiếu `tipContent`; Guest thiếu tên/email) [E2E-ENTRY-0017] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E nộp bài dự thi & bình chọn realtime ở nhánh 'Ranh giới Định danh (Guest Email vs Member JWT vs Admin Quản trị)': Chặn nộp bài thiếu trường bắt buộc theo loại cuộc thi (`RECIPE` thiếu nguyên liệu/cách nấu; `TIP` thiếu `tipContent`; Guest thiếu tên/email). |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập nhánh 'Ranh giới Định danh (Guest Email vs Member JWT vs Admin Quản trị)' (Gateway :8000 identity binding & PII protection check).<br>2. Thực hiện kịch bản: Chặn nộp bài thiếu trường bắt buộc theo loại cuộc thi (`RECIPE` thiếu nguyên liệu/cách nấu; `TIP` thiếu `tipContent`; Guest thiếu tên/email) (Dữ liệu thiếu từng trường tại UI và gọi thẳng API qua Gateway) trên `/contests` hoặc `/contests/3001` qua Gateway :8000.<br>3. Kiểm tra SQL ContestDb, RedisVoteGuard, Outbox RabbitMQ và SignalR `/hub/contests`. |
| 7 | **Dữ liệu để kiểm thử** | branch='Ranh giới Định danh (Guest Email vs Member JWT vs Admin Quản trị)' (Gateway :8000 identity binding & PII protection check); Dữ liệu thiếu từng trường tại UI và gọi thẳng API qua Gateway |
| 8 | **Kết quả mong đợi** | Trong kịch bản 'Chặn nộp bài thiếu trường bắt buộc theo loại cuộc thi (`RECIPE` thiếu nguyên liệu/cách nấu; `TIP` thiếu `tipContent`; Guest thiếu tên/email)': contest-service phân tách chặt chẽ định danh Guest (guestName/guestEmail) với UserId trong JWT và ẩn email cá nhân trên API công khai, bảo đảm: UI chặn submit kèm thông báo rõ ràng; gọi API trực tiếp nhận `400 Bad Request`, không lưu bài dự thi rác. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: ContestsPage/ContestDetailPage -> Gateway (/api/contests, /hub/contests) -> contest-service:5004 (RedisVoteGuard + Outbox contest.vote.casted) -> notification-service:5007 (ContestLiveHub). |

### 18. E2E-ENTRY-0018 — Hành trình Nộp bài & Vote [Chịu lỗi Hạ tầng (RedisVoteGuard Fallback SQL / WebSocket Reconnect)] — Chặn nộp bài thiếu trường bắt buộc theo loại cuộc thi (`RECIPE` thiếu nguyên liệu/cách nấu; `TIP` thiếu `tipContent`; Guest thiếu tên/email) [E2E-ENTRY-0018]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 18 |
| 2 | **ID/Mã kiểm thử** | E2E-ENTRY-0018 |
| 3 | **Tên kiểm thử** | Hành trình Nộp bài & Vote [Chịu lỗi Hạ tầng (RedisVoteGuard Fallback SQL / WebSocket Reconnect)] — Chặn nộp bài thiếu trường bắt buộc theo loại cuộc thi (`RECIPE` thiếu nguyên liệu/cách nấu; `TIP` thiếu `tipContent`; Guest thiếu tên/email) [E2E-ENTRY-0018] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E nộp bài dự thi & bình chọn realtime ở nhánh 'Chịu lỗi Hạ tầng (RedisVoteGuard Fallback SQL / WebSocket Reconnect)': Chặn nộp bài thiếu trường bắt buộc theo loại cuộc thi (`RECIPE` thiếu nguyên liệu/cách nấu; `TIP` thiếu `tipContent`; Guest thiếu tên/email). |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập nhánh 'Chịu lỗi Hạ tầng (RedisVoteGuard Fallback SQL / WebSocket Reconnect)' (Redis transient drop or WebSocket 3s interruption).<br>2. Thực hiện kịch bản: Chặn nộp bài thiếu trường bắt buộc theo loại cuộc thi (`RECIPE` thiếu nguyên liệu/cách nấu; `TIP` thiếu `tipContent`; Guest thiếu tên/email) (Dữ liệu thiếu từng trường tại UI và gọi thẳng API qua Gateway) trên `/contests` hoặc `/contests/3001` qua Gateway :8000.<br>3. Kiểm tra SQL ContestDb, RedisVoteGuard, Outbox RabbitMQ và SignalR `/hub/contests`. |
| 7 | **Dữ liệu để kiểm thử** | branch='Chịu lỗi Hạ tầng (RedisVoteGuard Fallback SQL / WebSocket Reconnect)' (Redis transient drop or WebSocket 3s interruption); Dữ liệu thiếu từng trường tại UI và gọi thẳng API qua Gateway |
| 8 | **Kết quả mong đợi** | Khi Redis hoặc kết nối WebSocket gián đoạn tạm thời trong lúc chạy 'Chặn nộp bài thiếu trường bắt buộc theo loại cuộc thi (`RECIPE` thiếu nguyên liệu/cách nấu; `TIP` thiếu `tipContent`; Guest thiếu tên/email)': SQL unique constraint và cơ chế auto-reconnect bảo vệ dữ liệu không lỗi 500, hội tụ đúng: UI chặn submit kèm thông báo rõ ràng; gọi API trực tiếp nhận `400 Bad Request`, không lưu bài dự thi rác. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: ContestsPage/ContestDetailPage -> Gateway (/api/contests, /hub/contests) -> contest-service:5004 (RedisVoteGuard + Outbox contest.vote.casted) -> notification-service:5007 (ContestLiveHub). |

### 19. E2E-ENTRY-0019 — Hành trình Nộp bài & Vote [Tương tranh Cao độ & Chống Gian lận Gửi Đúp (Concurrency / Replay)] — Chặn nộp bài thiếu trường bắt buộc theo loại cuộc thi (`RECIPE` thiếu nguyên liệu/cách nấu; `TIP` thiếu `tipContent`; Guest thiếu tên/email) [E2E-ENTRY-0019]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 19 |
| 2 | **ID/Mã kiểm thử** | E2E-ENTRY-0019 |
| 3 | **Tên kiểm thử** | Hành trình Nộp bài & Vote [Tương tranh Cao độ & Chống Gian lận Gửi Đúp (Concurrency / Replay)] — Chặn nộp bài thiếu trường bắt buộc theo loại cuộc thi (`RECIPE` thiếu nguyên liệu/cách nấu; `TIP` thiếu `tipContent`; Guest thiếu tên/email) [E2E-ENTRY-0019] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E nộp bài dự thi & bình chọn realtime ở nhánh 'Tương tranh Cao độ & Chống Gian lận Gửi Đúp (Concurrency / Replay)': Chặn nộp bài thiếu trường bắt buộc theo loại cuộc thi (`RECIPE` thiếu nguyên liệu/cách nấu; `TIP` thiếu `tipContent`; Guest thiếu tên/email). |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập nhánh 'Tương tranh Cao độ & Chống Gian lận Gửi Đúp (Concurrency / Replay)' (Parallel burst requests + rapid UI double-click under 400ms RTT).<br>2. Thực hiện kịch bản: Chặn nộp bài thiếu trường bắt buộc theo loại cuộc thi (`RECIPE` thiếu nguyên liệu/cách nấu; `TIP` thiếu `tipContent`; Guest thiếu tên/email) (Dữ liệu thiếu từng trường tại UI và gọi thẳng API qua Gateway) trên `/contests` hoặc `/contests/3001` qua Gateway :8000.<br>3. Kiểm tra SQL ContestDb, RedisVoteGuard, Outbox RabbitMQ và SignalR `/hub/contests`. |
| 7 | **Dữ liệu để kiểm thử** | branch='Tương tranh Cao độ & Chống Gian lận Gửi Đúp (Concurrency / Replay)' (Parallel burst requests + rapid UI double-click under 400ms RTT); Dữ liệu thiếu từng trường tại UI và gọi thẳng API qua Gateway |
| 8 | **Kết quả mong đợi** | Dưới tải tương tranh song song và bấm đúp trên luồng 'Chặn nộp bài thiếu trường bắt buộc theo loại cuộc thi (`RECIPE` thiếu nguyên liệu/cách nấu; `TIP` thiếu `tipContent`; Guest thiếu tên/email)': khóa nguyên tử Redis + ràng buộc SQL chặn mọi phiếu/bài trùng lặp, giữ chính xác: UI chặn submit kèm thông báo rõ ràng; gọi API trực tiếp nhận `400 Bad Request`, không lưu bài dự thi rác. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: ContestsPage/ContestDetailPage -> Gateway (/api/contests, /hub/contests) -> contest-service:5004 (RedisVoteGuard + Outbox contest.vote.casted) -> notification-service:5007 (ContestLiveHub). |

### 20. E2E-ENTRY-0020 — Hành trình Nộp bài & Vote [Mobile 360x800, Tiếng Việt Unicode & Chống XSS Bảng Xếp hạng] — Chặn nộp bài thiếu trường bắt buộc theo loại cuộc thi (`RECIPE` thiếu nguyên liệu/cách nấu; `TIP` thiếu `tipContent`; Guest thiếu tên/email) [E2E-ENTRY-0020]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 20 |
| 2 | **ID/Mã kiểm thử** | E2E-ENTRY-0020 |
| 3 | **Tên kiểm thử** | Hành trình Nộp bài & Vote [Mobile 360x800, Tiếng Việt Unicode & Chống XSS Bảng Xếp hạng] — Chặn nộp bài thiếu trường bắt buộc theo loại cuộc thi (`RECIPE` thiếu nguyên liệu/cách nấu; `TIP` thiếu `tipContent`; Guest thiếu tên/email) [E2E-ENTRY-0020] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E nộp bài dự thi & bình chọn realtime ở nhánh 'Mobile 360x800, Tiếng Việt Unicode & Chống XSS Bảng Xếp hạng': Chặn nộp bài thiếu trường bắt buộc theo loại cuộc thi (`RECIPE` thiếu nguyên liệu/cách nấu; `TIP` thiếu `tipContent`; Guest thiếu tên/email). |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập nhánh 'Mobile 360x800, Tiếng Việt Unicode & Chống XSS Bảng Xếp hạng' (Mobile 360x800; UTF-8 Vietnamese + HTML/script sanitization).<br>2. Thực hiện kịch bản: Chặn nộp bài thiếu trường bắt buộc theo loại cuộc thi (`RECIPE` thiếu nguyên liệu/cách nấu; `TIP` thiếu `tipContent`; Guest thiếu tên/email) (Dữ liệu thiếu từng trường tại UI và gọi thẳng API qua Gateway) trên `/contests` hoặc `/contests/3001` qua Gateway :8000.<br>3. Kiểm tra SQL ContestDb, RedisVoteGuard, Outbox RabbitMQ và SignalR `/hub/contests`. |
| 7 | **Dữ liệu để kiểm thử** | branch='Mobile 360x800, Tiếng Việt Unicode & Chống XSS Bảng Xếp hạng' (Mobile 360x800; UTF-8 Vietnamese + HTML/script sanitization); Dữ liệu thiếu từng trường tại UI và gọi thẳng API qua Gateway |
| 8 | **Kết quả mong đợi** | Trên Mobile 360x800 với nội dung tiếng Việt có dấu: modal nộp bài/vote và bảng xếp hạng hiển thị mượt không tràn ngang, escape an toàn mọi chuỗi script và đạt: UI chặn submit kèm thông báo rõ ràng; gọi API trực tiếp nhận `400 Bad Request`, không lưu bài dự thi rác. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: ContestsPage/ContestDetailPage -> Gateway (/api/contests, /hub/contests) -> contest-service:5004 (RedisVoteGuard + Outbox contest.vote.casted) -> notification-service:5007 (ContestLiveHub). |

### 21. E2E-ENTRY-0021 — Hành trình Nộp bài & Vote [Chuẩn Toàn Tuyến (UI -> Gateway -> ContestDb -> RedisVoteGuard -> SignalR)] — Chặn nộp bài vào cuộc thi đã hết hạn (`EndDate < DateTime.UtcNow`) hoặc đã đóng/đã có người thắng (`!contest.IsActive || Entries.Any(IsWinner)`) [E2E-ENTRY-0021]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 21 |
| 2 | **ID/Mã kiểm thử** | E2E-ENTRY-0021 |
| 3 | **Tên kiểm thử** | Hành trình Nộp bài & Vote [Chuẩn Toàn Tuyến (UI -> Gateway -> ContestDb -> RedisVoteGuard -> SignalR)] — Chặn nộp bài vào cuộc thi đã hết hạn (`EndDate < DateTime.UtcNow`) hoặc đã đóng/đã có người thắng (`!contest.IsActive \|\| Entries.Any(IsWinner)`) [E2E-ENTRY-0021] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E nộp bài dự thi & bình chọn realtime ở nhánh 'Chuẩn Toàn Tuyến (UI -> Gateway -> ContestDb -> RedisVoteGuard -> SignalR)': Chặn nộp bài vào cuộc thi đã hết hạn (`EndDate < DateTime.UtcNow`) hoặc đã đóng/đã có người thắng (`!contest.IsActive \|\| Entries.Any(IsWinner)`). |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập nhánh 'Chuẩn Toàn Tuyến (UI -> Gateway -> ContestDb -> RedisVoteGuard -> SignalR)' (Chromium 1280x800; ContestDb + Redis + SignalR /hub/contests live).<br>2. Thực hiện kịch bản: Chặn nộp bài vào cuộc thi đã hết hạn (`EndDate < DateTime.UtcNow`) hoặc đã đóng/đã có người thắng (`!contest.IsActive \|\| Entries.Any(IsWinner)`) (Contest hết hạn hoặc đã trao giải) trên `/contests` hoặc `/contests/3001` qua Gateway :8000.<br>3. Kiểm tra SQL ContestDb, RedisVoteGuard, Outbox RabbitMQ và SignalR `/hub/contests`. |
| 7 | **Dữ liệu để kiểm thử** | branch='Chuẩn Toàn Tuyến (UI -> Gateway -> ContestDb -> RedisVoteGuard -> SignalR)' (Chromium 1280x800; ContestDb + Redis + SignalR /hub/contests live); Contest hết hạn hoặc đã trao giải |
| 8 | **Kết quả mong đợi** | UI vô hiệu hóa nút nộp bài; gọi thẳng `POST /api/contests/{id}/entries` bị `contest-service` từ chối 400/409. Trạng thái bài dự thi/lượt vote đồng bộ chính xác từ ContestDb qua RabbitMQ sang ContestLiveHub. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: ContestsPage/ContestDetailPage -> Gateway (/api/contests, /hub/contests) -> contest-service:5004 (RedisVoteGuard + Outbox contest.vote.casted) -> notification-service:5007 (ContestLiveHub). |

### 22. E2E-ENTRY-0022 — Hành trình Nộp bài & Vote [Ranh giới Định danh (Guest Email vs Member JWT vs Admin Quản trị)] — Chặn nộp bài vào cuộc thi đã hết hạn (`EndDate < DateTime.UtcNow`) hoặc đã đóng/đã có người thắng (`!contest.IsActive || Entries.Any(IsWinner)`) [E2E-ENTRY-0022]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 22 |
| 2 | **ID/Mã kiểm thử** | E2E-ENTRY-0022 |
| 3 | **Tên kiểm thử** | Hành trình Nộp bài & Vote [Ranh giới Định danh (Guest Email vs Member JWT vs Admin Quản trị)] — Chặn nộp bài vào cuộc thi đã hết hạn (`EndDate < DateTime.UtcNow`) hoặc đã đóng/đã có người thắng (`!contest.IsActive \|\| Entries.Any(IsWinner)`) [E2E-ENTRY-0022] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E nộp bài dự thi & bình chọn realtime ở nhánh 'Ranh giới Định danh (Guest Email vs Member JWT vs Admin Quản trị)': Chặn nộp bài vào cuộc thi đã hết hạn (`EndDate < DateTime.UtcNow`) hoặc đã đóng/đã có người thắng (`!contest.IsActive \|\| Entries.Any(IsWinner)`). |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập nhánh 'Ranh giới Định danh (Guest Email vs Member JWT vs Admin Quản trị)' (Gateway :8000 identity binding & PII protection check).<br>2. Thực hiện kịch bản: Chặn nộp bài vào cuộc thi đã hết hạn (`EndDate < DateTime.UtcNow`) hoặc đã đóng/đã có người thắng (`!contest.IsActive \|\| Entries.Any(IsWinner)`) (Contest hết hạn hoặc đã trao giải) trên `/contests` hoặc `/contests/3001` qua Gateway :8000.<br>3. Kiểm tra SQL ContestDb, RedisVoteGuard, Outbox RabbitMQ và SignalR `/hub/contests`. |
| 7 | **Dữ liệu để kiểm thử** | branch='Ranh giới Định danh (Guest Email vs Member JWT vs Admin Quản trị)' (Gateway :8000 identity binding & PII protection check); Contest hết hạn hoặc đã trao giải |
| 8 | **Kết quả mong đợi** | Trong kịch bản 'Chặn nộp bài vào cuộc thi đã hết hạn (`EndDate < DateTime.UtcNow`) hoặc đã đóng/đã có người thắng (`!contest.IsActive \|\| Entries.Any(IsWinner)`)': contest-service phân tách chặt chẽ định danh Guest (guestName/guestEmail) với UserId trong JWT và ẩn email cá nhân trên API công khai, bảo đảm: UI vô hiệu hóa nút nộp bài; gọi thẳng `POST /api/contests/{id}/entries` bị `contest-service` từ chối 400/409. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: ContestsPage/ContestDetailPage -> Gateway (/api/contests, /hub/contests) -> contest-service:5004 (RedisVoteGuard + Outbox contest.vote.casted) -> notification-service:5007 (ContestLiveHub). |

### 23. E2E-ENTRY-0023 — Hành trình Nộp bài & Vote [Chịu lỗi Hạ tầng (RedisVoteGuard Fallback SQL / WebSocket Reconnect)] — Chặn nộp bài vào cuộc thi đã hết hạn (`EndDate < DateTime.UtcNow`) hoặc đã đóng/đã có người thắng (`!contest.IsActive || Entries.Any(IsWinner)`) [E2E-ENTRY-0023]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 23 |
| 2 | **ID/Mã kiểm thử** | E2E-ENTRY-0023 |
| 3 | **Tên kiểm thử** | Hành trình Nộp bài & Vote [Chịu lỗi Hạ tầng (RedisVoteGuard Fallback SQL / WebSocket Reconnect)] — Chặn nộp bài vào cuộc thi đã hết hạn (`EndDate < DateTime.UtcNow`) hoặc đã đóng/đã có người thắng (`!contest.IsActive \|\| Entries.Any(IsWinner)`) [E2E-ENTRY-0023] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E nộp bài dự thi & bình chọn realtime ở nhánh 'Chịu lỗi Hạ tầng (RedisVoteGuard Fallback SQL / WebSocket Reconnect)': Chặn nộp bài vào cuộc thi đã hết hạn (`EndDate < DateTime.UtcNow`) hoặc đã đóng/đã có người thắng (`!contest.IsActive \|\| Entries.Any(IsWinner)`). |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập nhánh 'Chịu lỗi Hạ tầng (RedisVoteGuard Fallback SQL / WebSocket Reconnect)' (Redis transient drop or WebSocket 3s interruption).<br>2. Thực hiện kịch bản: Chặn nộp bài vào cuộc thi đã hết hạn (`EndDate < DateTime.UtcNow`) hoặc đã đóng/đã có người thắng (`!contest.IsActive \|\| Entries.Any(IsWinner)`) (Contest hết hạn hoặc đã trao giải) trên `/contests` hoặc `/contests/3001` qua Gateway :8000.<br>3. Kiểm tra SQL ContestDb, RedisVoteGuard, Outbox RabbitMQ và SignalR `/hub/contests`. |
| 7 | **Dữ liệu để kiểm thử** | branch='Chịu lỗi Hạ tầng (RedisVoteGuard Fallback SQL / WebSocket Reconnect)' (Redis transient drop or WebSocket 3s interruption); Contest hết hạn hoặc đã trao giải |
| 8 | **Kết quả mong đợi** | Khi Redis hoặc kết nối WebSocket gián đoạn tạm thời trong lúc chạy 'Chặn nộp bài vào cuộc thi đã hết hạn (`EndDate < DateTime.UtcNow`) hoặc đã đóng/đã có người thắng (`!contest.IsActive \|\| Entries.Any(IsWinner)`)': SQL unique constraint và cơ chế auto-reconnect bảo vệ dữ liệu không lỗi 500, hội tụ đúng: UI vô hiệu hóa nút nộp bài; gọi thẳng `POST /api/contests/{id}/entries` bị `contest-service` từ chối 400/409. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: ContestsPage/ContestDetailPage -> Gateway (/api/contests, /hub/contests) -> contest-service:5004 (RedisVoteGuard + Outbox contest.vote.casted) -> notification-service:5007 (ContestLiveHub). |

### 24. E2E-ENTRY-0024 — Hành trình Nộp bài & Vote [Tương tranh Cao độ & Chống Gian lận Gửi Đúp (Concurrency / Replay)] — Chặn nộp bài vào cuộc thi đã hết hạn (`EndDate < DateTime.UtcNow`) hoặc đã đóng/đã có người thắng (`!contest.IsActive || Entries.Any(IsWinner)`) [E2E-ENTRY-0024]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 24 |
| 2 | **ID/Mã kiểm thử** | E2E-ENTRY-0024 |
| 3 | **Tên kiểm thử** | Hành trình Nộp bài & Vote [Tương tranh Cao độ & Chống Gian lận Gửi Đúp (Concurrency / Replay)] — Chặn nộp bài vào cuộc thi đã hết hạn (`EndDate < DateTime.UtcNow`) hoặc đã đóng/đã có người thắng (`!contest.IsActive \|\| Entries.Any(IsWinner)`) [E2E-ENTRY-0024] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E nộp bài dự thi & bình chọn realtime ở nhánh 'Tương tranh Cao độ & Chống Gian lận Gửi Đúp (Concurrency / Replay)': Chặn nộp bài vào cuộc thi đã hết hạn (`EndDate < DateTime.UtcNow`) hoặc đã đóng/đã có người thắng (`!contest.IsActive \|\| Entries.Any(IsWinner)`). |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập nhánh 'Tương tranh Cao độ & Chống Gian lận Gửi Đúp (Concurrency / Replay)' (Parallel burst requests + rapid UI double-click under 400ms RTT).<br>2. Thực hiện kịch bản: Chặn nộp bài vào cuộc thi đã hết hạn (`EndDate < DateTime.UtcNow`) hoặc đã đóng/đã có người thắng (`!contest.IsActive \|\| Entries.Any(IsWinner)`) (Contest hết hạn hoặc đã trao giải) trên `/contests` hoặc `/contests/3001` qua Gateway :8000.<br>3. Kiểm tra SQL ContestDb, RedisVoteGuard, Outbox RabbitMQ và SignalR `/hub/contests`. |
| 7 | **Dữ liệu để kiểm thử** | branch='Tương tranh Cao độ & Chống Gian lận Gửi Đúp (Concurrency / Replay)' (Parallel burst requests + rapid UI double-click under 400ms RTT); Contest hết hạn hoặc đã trao giải |
| 8 | **Kết quả mong đợi** | Dưới tải tương tranh song song và bấm đúp trên luồng 'Chặn nộp bài vào cuộc thi đã hết hạn (`EndDate < DateTime.UtcNow`) hoặc đã đóng/đã có người thắng (`!contest.IsActive \|\| Entries.Any(IsWinner)`)': khóa nguyên tử Redis + ràng buộc SQL chặn mọi phiếu/bài trùng lặp, giữ chính xác: UI vô hiệu hóa nút nộp bài; gọi thẳng `POST /api/contests/{id}/entries` bị `contest-service` từ chối 400/409. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: ContestsPage/ContestDetailPage -> Gateway (/api/contests, /hub/contests) -> contest-service:5004 (RedisVoteGuard + Outbox contest.vote.casted) -> notification-service:5007 (ContestLiveHub). |

### 25. E2E-ENTRY-0025 — Hành trình Nộp bài & Vote [Mobile 360x800, Tiếng Việt Unicode & Chống XSS Bảng Xếp hạng] — Chặn nộp bài vào cuộc thi đã hết hạn (`EndDate < DateTime.UtcNow`) hoặc đã đóng/đã có người thắng (`!contest.IsActive || Entries.Any(IsWinner)`) [E2E-ENTRY-0025]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 25 |
| 2 | **ID/Mã kiểm thử** | E2E-ENTRY-0025 |
| 3 | **Tên kiểm thử** | Hành trình Nộp bài & Vote [Mobile 360x800, Tiếng Việt Unicode & Chống XSS Bảng Xếp hạng] — Chặn nộp bài vào cuộc thi đã hết hạn (`EndDate < DateTime.UtcNow`) hoặc đã đóng/đã có người thắng (`!contest.IsActive \|\| Entries.Any(IsWinner)`) [E2E-ENTRY-0025] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E nộp bài dự thi & bình chọn realtime ở nhánh 'Mobile 360x800, Tiếng Việt Unicode & Chống XSS Bảng Xếp hạng': Chặn nộp bài vào cuộc thi đã hết hạn (`EndDate < DateTime.UtcNow`) hoặc đã đóng/đã có người thắng (`!contest.IsActive \|\| Entries.Any(IsWinner)`). |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập nhánh 'Mobile 360x800, Tiếng Việt Unicode & Chống XSS Bảng Xếp hạng' (Mobile 360x800; UTF-8 Vietnamese + HTML/script sanitization).<br>2. Thực hiện kịch bản: Chặn nộp bài vào cuộc thi đã hết hạn (`EndDate < DateTime.UtcNow`) hoặc đã đóng/đã có người thắng (`!contest.IsActive \|\| Entries.Any(IsWinner)`) (Contest hết hạn hoặc đã trao giải) trên `/contests` hoặc `/contests/3001` qua Gateway :8000.<br>3. Kiểm tra SQL ContestDb, RedisVoteGuard, Outbox RabbitMQ và SignalR `/hub/contests`. |
| 7 | **Dữ liệu để kiểm thử** | branch='Mobile 360x800, Tiếng Việt Unicode & Chống XSS Bảng Xếp hạng' (Mobile 360x800; UTF-8 Vietnamese + HTML/script sanitization); Contest hết hạn hoặc đã trao giải |
| 8 | **Kết quả mong đợi** | Trên Mobile 360x800 với nội dung tiếng Việt có dấu: modal nộp bài/vote và bảng xếp hạng hiển thị mượt không tràn ngang, escape an toàn mọi chuỗi script và đạt: UI vô hiệu hóa nút nộp bài; gọi thẳng `POST /api/contests/{id}/entries` bị `contest-service` từ chối 400/409. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: ContestsPage/ContestDetailPage -> Gateway (/api/contests, /hub/contests) -> contest-service:5004 (RedisVoteGuard + Outbox contest.vote.casted) -> notification-service:5007 (ContestLiveHub). |

### 26. E2E-ENTRY-0026 — Hành trình Nộp bài & Vote [Chuẩn Toàn Tuyến (UI -> Gateway -> ContestDb -> RedisVoteGuard -> SignalR)] — Member bình chọn thành công cho bài dự thi (`POST /api/contests/entries/{entryId}/vote`) tăng `VoteCount` lên +1 [E2E-ENTRY-0026]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 26 |
| 2 | **ID/Mã kiểm thử** | E2E-ENTRY-0026 |
| 3 | **Tên kiểm thử** | Hành trình Nộp bài & Vote [Chuẩn Toàn Tuyến (UI -> Gateway -> ContestDb -> RedisVoteGuard -> SignalR)] — Member bình chọn thành công cho bài dự thi (`POST /api/contests/entries/{entryId}/vote`) tăng `VoteCount` lên +1 [E2E-ENTRY-0026] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E nộp bài dự thi & bình chọn realtime ở nhánh 'Chuẩn Toàn Tuyến (UI -> Gateway -> ContestDb -> RedisVoteGuard -> SignalR)': Member bình chọn thành công cho bài dự thi (`POST /api/contests/entries/{entryId}/vote`) tăng `VoteCount` lên +1. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập nhánh 'Chuẩn Toàn Tuyến (UI -> Gateway -> ContestDb -> RedisVoteGuard -> SignalR)' (Chromium 1280x800; ContestDb + Redis + SignalR /hub/contests live).<br>2. Thực hiện kịch bản: Member bình chọn thành công cho bài dự thi (`POST /api/contests/entries/{entryId}/vote`) tăng `VoteCount` lên +1 (JWT MEMBER -> click Vote trên `/contests/3001`) trên `/contests` hoặc `/contests/3001` qua Gateway :8000.<br>3. Kiểm tra SQL ContestDb, RedisVoteGuard, Outbox RabbitMQ và SignalR `/hub/contests`. |
| 7 | **Dữ liệu để kiểm thử** | branch='Chuẩn Toàn Tuyến (UI -> Gateway -> ContestDb -> RedisVoteGuard -> SignalR)' (Chromium 1280x800; ContestDb + Redis + SignalR /hub/contests live); JWT MEMBER -> click Vote trên `/contests/3001` |
| 8 | **Kết quả mong đợi** | Lưu bản ghi bình chọn trong `ContestDbContext` + ghi dấu vào `RedisVoteGuard`; UI cập nhật số phiếu chính xác. Trạng thái bài dự thi/lượt vote đồng bộ chính xác từ ContestDb qua RabbitMQ sang ContestLiveHub. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: ContestsPage/ContestDetailPage -> Gateway (/api/contests, /hub/contests) -> contest-service:5004 (RedisVoteGuard + Outbox contest.vote.casted) -> notification-service:5007 (ContestLiveHub). |

### 27. E2E-ENTRY-0027 — Hành trình Nộp bài & Vote [Ranh giới Định danh (Guest Email vs Member JWT vs Admin Quản trị)] — Member bình chọn thành công cho bài dự thi (`POST /api/contests/entries/{entryId}/vote`) tăng `VoteCount` lên +1 [E2E-ENTRY-0027]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 27 |
| 2 | **ID/Mã kiểm thử** | E2E-ENTRY-0027 |
| 3 | **Tên kiểm thử** | Hành trình Nộp bài & Vote [Ranh giới Định danh (Guest Email vs Member JWT vs Admin Quản trị)] — Member bình chọn thành công cho bài dự thi (`POST /api/contests/entries/{entryId}/vote`) tăng `VoteCount` lên +1 [E2E-ENTRY-0027] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E nộp bài dự thi & bình chọn realtime ở nhánh 'Ranh giới Định danh (Guest Email vs Member JWT vs Admin Quản trị)': Member bình chọn thành công cho bài dự thi (`POST /api/contests/entries/{entryId}/vote`) tăng `VoteCount` lên +1. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập nhánh 'Ranh giới Định danh (Guest Email vs Member JWT vs Admin Quản trị)' (Gateway :8000 identity binding & PII protection check).<br>2. Thực hiện kịch bản: Member bình chọn thành công cho bài dự thi (`POST /api/contests/entries/{entryId}/vote`) tăng `VoteCount` lên +1 (JWT MEMBER -> click Vote trên `/contests/3001`) trên `/contests` hoặc `/contests/3001` qua Gateway :8000.<br>3. Kiểm tra SQL ContestDb, RedisVoteGuard, Outbox RabbitMQ và SignalR `/hub/contests`. |
| 7 | **Dữ liệu để kiểm thử** | branch='Ranh giới Định danh (Guest Email vs Member JWT vs Admin Quản trị)' (Gateway :8000 identity binding & PII protection check); JWT MEMBER -> click Vote trên `/contests/3001` |
| 8 | **Kết quả mong đợi** | Trong kịch bản 'Member bình chọn thành công cho bài dự thi (`POST /api/contests/entries/{entryId}/vote`) tăng `VoteCount` lên +1': contest-service phân tách chặt chẽ định danh Guest (guestName/guestEmail) với UserId trong JWT và ẩn email cá nhân trên API công khai, bảo đảm: Lưu bản ghi bình chọn trong `ContestDbContext` + ghi dấu vào `RedisVoteGuard`; UI cập nhật số phiếu chính xác. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: ContestsPage/ContestDetailPage -> Gateway (/api/contests, /hub/contests) -> contest-service:5004 (RedisVoteGuard + Outbox contest.vote.casted) -> notification-service:5007 (ContestLiveHub). |

### 28. E2E-ENTRY-0028 — Hành trình Nộp bài & Vote [Chịu lỗi Hạ tầng (RedisVoteGuard Fallback SQL / WebSocket Reconnect)] — Member bình chọn thành công cho bài dự thi (`POST /api/contests/entries/{entryId}/vote`) tăng `VoteCount` lên +1 [E2E-ENTRY-0028]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 28 |
| 2 | **ID/Mã kiểm thử** | E2E-ENTRY-0028 |
| 3 | **Tên kiểm thử** | Hành trình Nộp bài & Vote [Chịu lỗi Hạ tầng (RedisVoteGuard Fallback SQL / WebSocket Reconnect)] — Member bình chọn thành công cho bài dự thi (`POST /api/contests/entries/{entryId}/vote`) tăng `VoteCount` lên +1 [E2E-ENTRY-0028] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E nộp bài dự thi & bình chọn realtime ở nhánh 'Chịu lỗi Hạ tầng (RedisVoteGuard Fallback SQL / WebSocket Reconnect)': Member bình chọn thành công cho bài dự thi (`POST /api/contests/entries/{entryId}/vote`) tăng `VoteCount` lên +1. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập nhánh 'Chịu lỗi Hạ tầng (RedisVoteGuard Fallback SQL / WebSocket Reconnect)' (Redis transient drop or WebSocket 3s interruption).<br>2. Thực hiện kịch bản: Member bình chọn thành công cho bài dự thi (`POST /api/contests/entries/{entryId}/vote`) tăng `VoteCount` lên +1 (JWT MEMBER -> click Vote trên `/contests/3001`) trên `/contests` hoặc `/contests/3001` qua Gateway :8000.<br>3. Kiểm tra SQL ContestDb, RedisVoteGuard, Outbox RabbitMQ và SignalR `/hub/contests`. |
| 7 | **Dữ liệu để kiểm thử** | branch='Chịu lỗi Hạ tầng (RedisVoteGuard Fallback SQL / WebSocket Reconnect)' (Redis transient drop or WebSocket 3s interruption); JWT MEMBER -> click Vote trên `/contests/3001` |
| 8 | **Kết quả mong đợi** | Khi Redis hoặc kết nối WebSocket gián đoạn tạm thời trong lúc chạy 'Member bình chọn thành công cho bài dự thi (`POST /api/contests/entries/{entryId}/vote`) tăng `VoteCount` lên +1': SQL unique constraint và cơ chế auto-reconnect bảo vệ dữ liệu không lỗi 500, hội tụ đúng: Lưu bản ghi bình chọn trong `ContestDbContext` + ghi dấu vào `RedisVoteGuard`; UI cập nhật số phiếu chính xác. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: ContestsPage/ContestDetailPage -> Gateway (/api/contests, /hub/contests) -> contest-service:5004 (RedisVoteGuard + Outbox contest.vote.casted) -> notification-service:5007 (ContestLiveHub). |

### 29. E2E-ENTRY-0029 — Hành trình Nộp bài & Vote [Tương tranh Cao độ & Chống Gian lận Gửi Đúp (Concurrency / Replay)] — Member bình chọn thành công cho bài dự thi (`POST /api/contests/entries/{entryId}/vote`) tăng `VoteCount` lên +1 [E2E-ENTRY-0029]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 29 |
| 2 | **ID/Mã kiểm thử** | E2E-ENTRY-0029 |
| 3 | **Tên kiểm thử** | Hành trình Nộp bài & Vote [Tương tranh Cao độ & Chống Gian lận Gửi Đúp (Concurrency / Replay)] — Member bình chọn thành công cho bài dự thi (`POST /api/contests/entries/{entryId}/vote`) tăng `VoteCount` lên +1 [E2E-ENTRY-0029] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E nộp bài dự thi & bình chọn realtime ở nhánh 'Tương tranh Cao độ & Chống Gian lận Gửi Đúp (Concurrency / Replay)': Member bình chọn thành công cho bài dự thi (`POST /api/contests/entries/{entryId}/vote`) tăng `VoteCount` lên +1. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập nhánh 'Tương tranh Cao độ & Chống Gian lận Gửi Đúp (Concurrency / Replay)' (Parallel burst requests + rapid UI double-click under 400ms RTT).<br>2. Thực hiện kịch bản: Member bình chọn thành công cho bài dự thi (`POST /api/contests/entries/{entryId}/vote`) tăng `VoteCount` lên +1 (JWT MEMBER -> click Vote trên `/contests/3001`) trên `/contests` hoặc `/contests/3001` qua Gateway :8000.<br>3. Kiểm tra SQL ContestDb, RedisVoteGuard, Outbox RabbitMQ và SignalR `/hub/contests`. |
| 7 | **Dữ liệu để kiểm thử** | branch='Tương tranh Cao độ & Chống Gian lận Gửi Đúp (Concurrency / Replay)' (Parallel burst requests + rapid UI double-click under 400ms RTT); JWT MEMBER -> click Vote trên `/contests/3001` |
| 8 | **Kết quả mong đợi** | Dưới tải tương tranh song song và bấm đúp trên luồng 'Member bình chọn thành công cho bài dự thi (`POST /api/contests/entries/{entryId}/vote`) tăng `VoteCount` lên +1': khóa nguyên tử Redis + ràng buộc SQL chặn mọi phiếu/bài trùng lặp, giữ chính xác: Lưu bản ghi bình chọn trong `ContestDbContext` + ghi dấu vào `RedisVoteGuard`; UI cập nhật số phiếu chính xác. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: ContestsPage/ContestDetailPage -> Gateway (/api/contests, /hub/contests) -> contest-service:5004 (RedisVoteGuard + Outbox contest.vote.casted) -> notification-service:5007 (ContestLiveHub). |

### 30. E2E-ENTRY-0030 — Hành trình Nộp bài & Vote [Mobile 360x800, Tiếng Việt Unicode & Chống XSS Bảng Xếp hạng] — Member bình chọn thành công cho bài dự thi (`POST /api/contests/entries/{entryId}/vote`) tăng `VoteCount` lên +1 [E2E-ENTRY-0030]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 30 |
| 2 | **ID/Mã kiểm thử** | E2E-ENTRY-0030 |
| 3 | **Tên kiểm thử** | Hành trình Nộp bài & Vote [Mobile 360x800, Tiếng Việt Unicode & Chống XSS Bảng Xếp hạng] — Member bình chọn thành công cho bài dự thi (`POST /api/contests/entries/{entryId}/vote`) tăng `VoteCount` lên +1 [E2E-ENTRY-0030] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E nộp bài dự thi & bình chọn realtime ở nhánh 'Mobile 360x800, Tiếng Việt Unicode & Chống XSS Bảng Xếp hạng': Member bình chọn thành công cho bài dự thi (`POST /api/contests/entries/{entryId}/vote`) tăng `VoteCount` lên +1. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập nhánh 'Mobile 360x800, Tiếng Việt Unicode & Chống XSS Bảng Xếp hạng' (Mobile 360x800; UTF-8 Vietnamese + HTML/script sanitization).<br>2. Thực hiện kịch bản: Member bình chọn thành công cho bài dự thi (`POST /api/contests/entries/{entryId}/vote`) tăng `VoteCount` lên +1 (JWT MEMBER -> click Vote trên `/contests/3001`) trên `/contests` hoặc `/contests/3001` qua Gateway :8000.<br>3. Kiểm tra SQL ContestDb, RedisVoteGuard, Outbox RabbitMQ và SignalR `/hub/contests`. |
| 7 | **Dữ liệu để kiểm thử** | branch='Mobile 360x800, Tiếng Việt Unicode & Chống XSS Bảng Xếp hạng' (Mobile 360x800; UTF-8 Vietnamese + HTML/script sanitization); JWT MEMBER -> click Vote trên `/contests/3001` |
| 8 | **Kết quả mong đợi** | Trên Mobile 360x800 với nội dung tiếng Việt có dấu: modal nộp bài/vote và bảng xếp hạng hiển thị mượt không tràn ngang, escape an toàn mọi chuỗi script và đạt: Lưu bản ghi bình chọn trong `ContestDbContext` + ghi dấu vào `RedisVoteGuard`; UI cập nhật số phiếu chính xác. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: ContestsPage/ContestDetailPage -> Gateway (/api/contests, /hub/contests) -> contest-service:5004 (RedisVoteGuard + Outbox contest.vote.casted) -> notification-service:5007 (ContestLiveHub). |

### 31. E2E-ENTRY-0031 — Hành trình Nộp bài & Vote [Chuẩn Toàn Tuyến (UI -> Gateway -> ContestDb -> RedisVoteGuard -> SignalR)] — Guest bình chọn qua `ContestGuestVoteModal` (nhập email / cookie định danh) thành công ở lần đầu tiên [E2E-ENTRY-0031]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 31 |
| 2 | **ID/Mã kiểm thử** | E2E-ENTRY-0031 |
| 3 | **Tên kiểm thử** | Hành trình Nộp bài & Vote [Chuẩn Toàn Tuyến (UI -> Gateway -> ContestDb -> RedisVoteGuard -> SignalR)] — Guest bình chọn qua `ContestGuestVoteModal` (nhập email / cookie định danh) thành công ở lần đầu tiên [E2E-ENTRY-0031] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E nộp bài dự thi & bình chọn realtime ở nhánh 'Chuẩn Toàn Tuyến (UI -> Gateway -> ContestDb -> RedisVoteGuard -> SignalR)': Guest bình chọn qua `ContestGuestVoteModal` (nhập email / cookie định danh) thành công ở lần đầu tiên. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập nhánh 'Chuẩn Toàn Tuyến (UI -> Gateway -> ContestDb -> RedisVoteGuard -> SignalR)' (Chromium 1280x800; ContestDb + Redis + SignalR /hub/contests live).<br>2. Thực hiện kịch bản: Guest bình chọn qua `ContestGuestVoteModal` (nhập email / cookie định danh) thành công ở lần đầu tiên (Guest nhập `voter@qa.local` -> POST `/api/contests/entries/{entryId}/vote`) trên `/contests` hoặc `/contests/3001` qua Gateway :8000.<br>3. Kiểm tra SQL ContestDb, RedisVoteGuard, Outbox RabbitMQ và SignalR `/hub/contests`. |
| 7 | **Dữ liệu để kiểm thử** | branch='Chuẩn Toàn Tuyến (UI -> Gateway -> ContestDb -> RedisVoteGuard -> SignalR)' (Chromium 1280x800; ContestDb + Redis + SignalR /hub/contests live); Guest nhập `voter@qa.local` -> POST `/api/contests/entries/{entryId}/vote` |
| 8 | **Kết quả mong đợi** | HTTP 200/201; lượt bình chọn hợp lệ được tính +1 và lưu dấu chống bình chọn lặp. Trạng thái bài dự thi/lượt vote đồng bộ chính xác từ ContestDb qua RabbitMQ sang ContestLiveHub. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: ContestsPage/ContestDetailPage -> Gateway (/api/contests, /hub/contests) -> contest-service:5004 (RedisVoteGuard + Outbox contest.vote.casted) -> notification-service:5007 (ContestLiveHub). |

### 32. E2E-ENTRY-0032 — Hành trình Nộp bài & Vote [Ranh giới Định danh (Guest Email vs Member JWT vs Admin Quản trị)] — Guest bình chọn qua `ContestGuestVoteModal` (nhập email / cookie định danh) thành công ở lần đầu tiên [E2E-ENTRY-0032]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 32 |
| 2 | **ID/Mã kiểm thử** | E2E-ENTRY-0032 |
| 3 | **Tên kiểm thử** | Hành trình Nộp bài & Vote [Ranh giới Định danh (Guest Email vs Member JWT vs Admin Quản trị)] — Guest bình chọn qua `ContestGuestVoteModal` (nhập email / cookie định danh) thành công ở lần đầu tiên [E2E-ENTRY-0032] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E nộp bài dự thi & bình chọn realtime ở nhánh 'Ranh giới Định danh (Guest Email vs Member JWT vs Admin Quản trị)': Guest bình chọn qua `ContestGuestVoteModal` (nhập email / cookie định danh) thành công ở lần đầu tiên. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập nhánh 'Ranh giới Định danh (Guest Email vs Member JWT vs Admin Quản trị)' (Gateway :8000 identity binding & PII protection check).<br>2. Thực hiện kịch bản: Guest bình chọn qua `ContestGuestVoteModal` (nhập email / cookie định danh) thành công ở lần đầu tiên (Guest nhập `voter@qa.local` -> POST `/api/contests/entries/{entryId}/vote`) trên `/contests` hoặc `/contests/3001` qua Gateway :8000.<br>3. Kiểm tra SQL ContestDb, RedisVoteGuard, Outbox RabbitMQ và SignalR `/hub/contests`. |
| 7 | **Dữ liệu để kiểm thử** | branch='Ranh giới Định danh (Guest Email vs Member JWT vs Admin Quản trị)' (Gateway :8000 identity binding & PII protection check); Guest nhập `voter@qa.local` -> POST `/api/contests/entries/{entryId}/vote` |
| 8 | **Kết quả mong đợi** | Trong kịch bản 'Guest bình chọn qua `ContestGuestVoteModal` (nhập email / cookie định danh) thành công ở lần đầu tiên': contest-service phân tách chặt chẽ định danh Guest (guestName/guestEmail) với UserId trong JWT và ẩn email cá nhân trên API công khai, bảo đảm: HTTP 200/201; lượt bình chọn hợp lệ được tính +1 và lưu dấu chống bình chọn lặp. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: ContestsPage/ContestDetailPage -> Gateway (/api/contests, /hub/contests) -> contest-service:5004 (RedisVoteGuard + Outbox contest.vote.casted) -> notification-service:5007 (ContestLiveHub). |

### 33. E2E-ENTRY-0033 — Hành trình Nộp bài & Vote [Chịu lỗi Hạ tầng (RedisVoteGuard Fallback SQL / WebSocket Reconnect)] — Guest bình chọn qua `ContestGuestVoteModal` (nhập email / cookie định danh) thành công ở lần đầu tiên [E2E-ENTRY-0033]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 33 |
| 2 | **ID/Mã kiểm thử** | E2E-ENTRY-0033 |
| 3 | **Tên kiểm thử** | Hành trình Nộp bài & Vote [Chịu lỗi Hạ tầng (RedisVoteGuard Fallback SQL / WebSocket Reconnect)] — Guest bình chọn qua `ContestGuestVoteModal` (nhập email / cookie định danh) thành công ở lần đầu tiên [E2E-ENTRY-0033] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E nộp bài dự thi & bình chọn realtime ở nhánh 'Chịu lỗi Hạ tầng (RedisVoteGuard Fallback SQL / WebSocket Reconnect)': Guest bình chọn qua `ContestGuestVoteModal` (nhập email / cookie định danh) thành công ở lần đầu tiên. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập nhánh 'Chịu lỗi Hạ tầng (RedisVoteGuard Fallback SQL / WebSocket Reconnect)' (Redis transient drop or WebSocket 3s interruption).<br>2. Thực hiện kịch bản: Guest bình chọn qua `ContestGuestVoteModal` (nhập email / cookie định danh) thành công ở lần đầu tiên (Guest nhập `voter@qa.local` -> POST `/api/contests/entries/{entryId}/vote`) trên `/contests` hoặc `/contests/3001` qua Gateway :8000.<br>3. Kiểm tra SQL ContestDb, RedisVoteGuard, Outbox RabbitMQ và SignalR `/hub/contests`. |
| 7 | **Dữ liệu để kiểm thử** | branch='Chịu lỗi Hạ tầng (RedisVoteGuard Fallback SQL / WebSocket Reconnect)' (Redis transient drop or WebSocket 3s interruption); Guest nhập `voter@qa.local` -> POST `/api/contests/entries/{entryId}/vote` |
| 8 | **Kết quả mong đợi** | Khi Redis hoặc kết nối WebSocket gián đoạn tạm thời trong lúc chạy 'Guest bình chọn qua `ContestGuestVoteModal` (nhập email / cookie định danh) thành công ở lần đầu tiên': SQL unique constraint và cơ chế auto-reconnect bảo vệ dữ liệu không lỗi 500, hội tụ đúng: HTTP 200/201; lượt bình chọn hợp lệ được tính +1 và lưu dấu chống bình chọn lặp. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: ContestsPage/ContestDetailPage -> Gateway (/api/contests, /hub/contests) -> contest-service:5004 (RedisVoteGuard + Outbox contest.vote.casted) -> notification-service:5007 (ContestLiveHub). |

### 34. E2E-ENTRY-0034 — Hành trình Nộp bài & Vote [Tương tranh Cao độ & Chống Gian lận Gửi Đúp (Concurrency / Replay)] — Guest bình chọn qua `ContestGuestVoteModal` (nhập email / cookie định danh) thành công ở lần đầu tiên [E2E-ENTRY-0034]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 34 |
| 2 | **ID/Mã kiểm thử** | E2E-ENTRY-0034 |
| 3 | **Tên kiểm thử** | Hành trình Nộp bài & Vote [Tương tranh Cao độ & Chống Gian lận Gửi Đúp (Concurrency / Replay)] — Guest bình chọn qua `ContestGuestVoteModal` (nhập email / cookie định danh) thành công ở lần đầu tiên [E2E-ENTRY-0034] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E nộp bài dự thi & bình chọn realtime ở nhánh 'Tương tranh Cao độ & Chống Gian lận Gửi Đúp (Concurrency / Replay)': Guest bình chọn qua `ContestGuestVoteModal` (nhập email / cookie định danh) thành công ở lần đầu tiên. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập nhánh 'Tương tranh Cao độ & Chống Gian lận Gửi Đúp (Concurrency / Replay)' (Parallel burst requests + rapid UI double-click under 400ms RTT).<br>2. Thực hiện kịch bản: Guest bình chọn qua `ContestGuestVoteModal` (nhập email / cookie định danh) thành công ở lần đầu tiên (Guest nhập `voter@qa.local` -> POST `/api/contests/entries/{entryId}/vote`) trên `/contests` hoặc `/contests/3001` qua Gateway :8000.<br>3. Kiểm tra SQL ContestDb, RedisVoteGuard, Outbox RabbitMQ và SignalR `/hub/contests`. |
| 7 | **Dữ liệu để kiểm thử** | branch='Tương tranh Cao độ & Chống Gian lận Gửi Đúp (Concurrency / Replay)' (Parallel burst requests + rapid UI double-click under 400ms RTT); Guest nhập `voter@qa.local` -> POST `/api/contests/entries/{entryId}/vote` |
| 8 | **Kết quả mong đợi** | Dưới tải tương tranh song song và bấm đúp trên luồng 'Guest bình chọn qua `ContestGuestVoteModal` (nhập email / cookie định danh) thành công ở lần đầu tiên': khóa nguyên tử Redis + ràng buộc SQL chặn mọi phiếu/bài trùng lặp, giữ chính xác: HTTP 200/201; lượt bình chọn hợp lệ được tính +1 và lưu dấu chống bình chọn lặp. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: ContestsPage/ContestDetailPage -> Gateway (/api/contests, /hub/contests) -> contest-service:5004 (RedisVoteGuard + Outbox contest.vote.casted) -> notification-service:5007 (ContestLiveHub). |

### 35. E2E-ENTRY-0035 — Hành trình Nộp bài & Vote [Mobile 360x800, Tiếng Việt Unicode & Chống XSS Bảng Xếp hạng] — Guest bình chọn qua `ContestGuestVoteModal` (nhập email / cookie định danh) thành công ở lần đầu tiên [E2E-ENTRY-0035]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 35 |
| 2 | **ID/Mã kiểm thử** | E2E-ENTRY-0035 |
| 3 | **Tên kiểm thử** | Hành trình Nộp bài & Vote [Mobile 360x800, Tiếng Việt Unicode & Chống XSS Bảng Xếp hạng] — Guest bình chọn qua `ContestGuestVoteModal` (nhập email / cookie định danh) thành công ở lần đầu tiên [E2E-ENTRY-0035] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E nộp bài dự thi & bình chọn realtime ở nhánh 'Mobile 360x800, Tiếng Việt Unicode & Chống XSS Bảng Xếp hạng': Guest bình chọn qua `ContestGuestVoteModal` (nhập email / cookie định danh) thành công ở lần đầu tiên. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập nhánh 'Mobile 360x800, Tiếng Việt Unicode & Chống XSS Bảng Xếp hạng' (Mobile 360x800; UTF-8 Vietnamese + HTML/script sanitization).<br>2. Thực hiện kịch bản: Guest bình chọn qua `ContestGuestVoteModal` (nhập email / cookie định danh) thành công ở lần đầu tiên (Guest nhập `voter@qa.local` -> POST `/api/contests/entries/{entryId}/vote`) trên `/contests` hoặc `/contests/3001` qua Gateway :8000.<br>3. Kiểm tra SQL ContestDb, RedisVoteGuard, Outbox RabbitMQ và SignalR `/hub/contests`. |
| 7 | **Dữ liệu để kiểm thử** | branch='Mobile 360x800, Tiếng Việt Unicode & Chống XSS Bảng Xếp hạng' (Mobile 360x800; UTF-8 Vietnamese + HTML/script sanitization); Guest nhập `voter@qa.local` -> POST `/api/contests/entries/{entryId}/vote` |
| 8 | **Kết quả mong đợi** | Trên Mobile 360x800 với nội dung tiếng Việt có dấu: modal nộp bài/vote và bảng xếp hạng hiển thị mượt không tràn ngang, escape an toàn mọi chuỗi script và đạt: HTTP 200/201; lượt bình chọn hợp lệ được tính +1 và lưu dấu chống bình chọn lặp. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: ContestsPage/ContestDetailPage -> Gateway (/api/contests, /hub/contests) -> contest-service:5004 (RedisVoteGuard + Outbox contest.vote.casted) -> notification-service:5007 (ContestLiveHub). |

### 36. E2E-ENTRY-0036 — Hành trình Nộp bài & Vote [Chuẩn Toàn Tuyến (UI -> Gateway -> ContestDb -> RedisVoteGuard -> SignalR)] — Chống bình chọn trùng 2 lớp (`RedisVoteGuard` + SQL Unique Index) cho Member đã vote [E2E-ENTRY-0036]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 36 |
| 2 | **ID/Mã kiểm thử** | E2E-ENTRY-0036 |
| 3 | **Tên kiểm thử** | Hành trình Nộp bài & Vote [Chuẩn Toàn Tuyến (UI -> Gateway -> ContestDb -> RedisVoteGuard -> SignalR)] — Chống bình chọn trùng 2 lớp (`RedisVoteGuard` + SQL Unique Index) cho Member đã vote [E2E-ENTRY-0036] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E nộp bài dự thi & bình chọn realtime ở nhánh 'Chuẩn Toàn Tuyến (UI -> Gateway -> ContestDb -> RedisVoteGuard -> SignalR)': Chống bình chọn trùng 2 lớp (`RedisVoteGuard` + SQL Unique Index) cho Member đã vote. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập nhánh 'Chuẩn Toàn Tuyến (UI -> Gateway -> ContestDb -> RedisVoteGuard -> SignalR)' (Chromium 1280x800; ContestDb + Redis + SignalR /hub/contests live).<br>2. Thực hiện kịch bản: Chống bình chọn trùng 2 lớp (`RedisVoteGuard` + SQL Unique Index) cho Member đã vote (Member bấm Vote lần 2 cho cùng bài (hoặc trong cùng cuộc thi theo quy tắc service)) trên `/contests` hoặc `/contests/3001` qua Gateway :8000.<br>3. Kiểm tra SQL ContestDb, RedisVoteGuard, Outbox RabbitMQ và SignalR `/hub/contests`. |
| 7 | **Dữ liệu để kiểm thử** | branch='Chuẩn Toàn Tuyến (UI -> Gateway -> ContestDb -> RedisVoteGuard -> SignalR)' (Chromium 1280x800; ContestDb + Redis + SignalR /hub/contests live); Member bấm Vote lần 2 cho cùng bài (hoặc trong cùng cuộc thi theo quy tắc service) |
| 8 | **Kết quả mong đợi** | `RedisVoteGuard` hoặc ràng buộc SQL chặn `409 Conflict` / thông báo đã vote; `VoteCount` giữ nguyên không tăng giả trên UI. Trạng thái bài dự thi/lượt vote đồng bộ chính xác từ ContestDb qua RabbitMQ sang ContestLiveHub. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: ContestsPage/ContestDetailPage -> Gateway (/api/contests, /hub/contests) -> contest-service:5004 (RedisVoteGuard + Outbox contest.vote.casted) -> notification-service:5007 (ContestLiveHub). |

### 37. E2E-ENTRY-0037 — Hành trình Nộp bài & Vote [Ranh giới Định danh (Guest Email vs Member JWT vs Admin Quản trị)] — Chống bình chọn trùng 2 lớp (`RedisVoteGuard` + SQL Unique Index) cho Member đã vote [E2E-ENTRY-0037]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 37 |
| 2 | **ID/Mã kiểm thử** | E2E-ENTRY-0037 |
| 3 | **Tên kiểm thử** | Hành trình Nộp bài & Vote [Ranh giới Định danh (Guest Email vs Member JWT vs Admin Quản trị)] — Chống bình chọn trùng 2 lớp (`RedisVoteGuard` + SQL Unique Index) cho Member đã vote [E2E-ENTRY-0037] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E nộp bài dự thi & bình chọn realtime ở nhánh 'Ranh giới Định danh (Guest Email vs Member JWT vs Admin Quản trị)': Chống bình chọn trùng 2 lớp (`RedisVoteGuard` + SQL Unique Index) cho Member đã vote. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập nhánh 'Ranh giới Định danh (Guest Email vs Member JWT vs Admin Quản trị)' (Gateway :8000 identity binding & PII protection check).<br>2. Thực hiện kịch bản: Chống bình chọn trùng 2 lớp (`RedisVoteGuard` + SQL Unique Index) cho Member đã vote (Member bấm Vote lần 2 cho cùng bài (hoặc trong cùng cuộc thi theo quy tắc service)) trên `/contests` hoặc `/contests/3001` qua Gateway :8000.<br>3. Kiểm tra SQL ContestDb, RedisVoteGuard, Outbox RabbitMQ và SignalR `/hub/contests`. |
| 7 | **Dữ liệu để kiểm thử** | branch='Ranh giới Định danh (Guest Email vs Member JWT vs Admin Quản trị)' (Gateway :8000 identity binding & PII protection check); Member bấm Vote lần 2 cho cùng bài (hoặc trong cùng cuộc thi theo quy tắc service) |
| 8 | **Kết quả mong đợi** | Trong kịch bản 'Chống bình chọn trùng 2 lớp (`RedisVoteGuard` + SQL Unique Index) cho Member đã vote': contest-service phân tách chặt chẽ định danh Guest (guestName/guestEmail) với UserId trong JWT và ẩn email cá nhân trên API công khai, bảo đảm: `RedisVoteGuard` hoặc ràng buộc SQL chặn `409 Conflict` / thông báo đã vote; `VoteCount` giữ nguyên không tăng giả trên UI. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: ContestsPage/ContestDetailPage -> Gateway (/api/contests, /hub/contests) -> contest-service:5004 (RedisVoteGuard + Outbox contest.vote.casted) -> notification-service:5007 (ContestLiveHub). |

### 38. E2E-ENTRY-0038 — Hành trình Nộp bài & Vote [Chịu lỗi Hạ tầng (RedisVoteGuard Fallback SQL / WebSocket Reconnect)] — Chống bình chọn trùng 2 lớp (`RedisVoteGuard` + SQL Unique Index) cho Member đã vote [E2E-ENTRY-0038]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 38 |
| 2 | **ID/Mã kiểm thử** | E2E-ENTRY-0038 |
| 3 | **Tên kiểm thử** | Hành trình Nộp bài & Vote [Chịu lỗi Hạ tầng (RedisVoteGuard Fallback SQL / WebSocket Reconnect)] — Chống bình chọn trùng 2 lớp (`RedisVoteGuard` + SQL Unique Index) cho Member đã vote [E2E-ENTRY-0038] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E nộp bài dự thi & bình chọn realtime ở nhánh 'Chịu lỗi Hạ tầng (RedisVoteGuard Fallback SQL / WebSocket Reconnect)': Chống bình chọn trùng 2 lớp (`RedisVoteGuard` + SQL Unique Index) cho Member đã vote. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập nhánh 'Chịu lỗi Hạ tầng (RedisVoteGuard Fallback SQL / WebSocket Reconnect)' (Redis transient drop or WebSocket 3s interruption).<br>2. Thực hiện kịch bản: Chống bình chọn trùng 2 lớp (`RedisVoteGuard` + SQL Unique Index) cho Member đã vote (Member bấm Vote lần 2 cho cùng bài (hoặc trong cùng cuộc thi theo quy tắc service)) trên `/contests` hoặc `/contests/3001` qua Gateway :8000.<br>3. Kiểm tra SQL ContestDb, RedisVoteGuard, Outbox RabbitMQ và SignalR `/hub/contests`. |
| 7 | **Dữ liệu để kiểm thử** | branch='Chịu lỗi Hạ tầng (RedisVoteGuard Fallback SQL / WebSocket Reconnect)' (Redis transient drop or WebSocket 3s interruption); Member bấm Vote lần 2 cho cùng bài (hoặc trong cùng cuộc thi theo quy tắc service) |
| 8 | **Kết quả mong đợi** | Khi Redis hoặc kết nối WebSocket gián đoạn tạm thời trong lúc chạy 'Chống bình chọn trùng 2 lớp (`RedisVoteGuard` + SQL Unique Index) cho Member đã vote': SQL unique constraint và cơ chế auto-reconnect bảo vệ dữ liệu không lỗi 500, hội tụ đúng: `RedisVoteGuard` hoặc ràng buộc SQL chặn `409 Conflict` / thông báo đã vote; `VoteCount` giữ nguyên không tăng giả trên UI. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: ContestsPage/ContestDetailPage -> Gateway (/api/contests, /hub/contests) -> contest-service:5004 (RedisVoteGuard + Outbox contest.vote.casted) -> notification-service:5007 (ContestLiveHub). |

### 39. E2E-ENTRY-0039 — Hành trình Nộp bài & Vote [Tương tranh Cao độ & Chống Gian lận Gửi Đúp (Concurrency / Replay)] — Chống bình chọn trùng 2 lớp (`RedisVoteGuard` + SQL Unique Index) cho Member đã vote [E2E-ENTRY-0039]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 39 |
| 2 | **ID/Mã kiểm thử** | E2E-ENTRY-0039 |
| 3 | **Tên kiểm thử** | Hành trình Nộp bài & Vote [Tương tranh Cao độ & Chống Gian lận Gửi Đúp (Concurrency / Replay)] — Chống bình chọn trùng 2 lớp (`RedisVoteGuard` + SQL Unique Index) cho Member đã vote [E2E-ENTRY-0039] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E nộp bài dự thi & bình chọn realtime ở nhánh 'Tương tranh Cao độ & Chống Gian lận Gửi Đúp (Concurrency / Replay)': Chống bình chọn trùng 2 lớp (`RedisVoteGuard` + SQL Unique Index) cho Member đã vote. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập nhánh 'Tương tranh Cao độ & Chống Gian lận Gửi Đúp (Concurrency / Replay)' (Parallel burst requests + rapid UI double-click under 400ms RTT).<br>2. Thực hiện kịch bản: Chống bình chọn trùng 2 lớp (`RedisVoteGuard` + SQL Unique Index) cho Member đã vote (Member bấm Vote lần 2 cho cùng bài (hoặc trong cùng cuộc thi theo quy tắc service)) trên `/contests` hoặc `/contests/3001` qua Gateway :8000.<br>3. Kiểm tra SQL ContestDb, RedisVoteGuard, Outbox RabbitMQ và SignalR `/hub/contests`. |
| 7 | **Dữ liệu để kiểm thử** | branch='Tương tranh Cao độ & Chống Gian lận Gửi Đúp (Concurrency / Replay)' (Parallel burst requests + rapid UI double-click under 400ms RTT); Member bấm Vote lần 2 cho cùng bài (hoặc trong cùng cuộc thi theo quy tắc service) |
| 8 | **Kết quả mong đợi** | Dưới tải tương tranh song song và bấm đúp trên luồng 'Chống bình chọn trùng 2 lớp (`RedisVoteGuard` + SQL Unique Index) cho Member đã vote': khóa nguyên tử Redis + ràng buộc SQL chặn mọi phiếu/bài trùng lặp, giữ chính xác: `RedisVoteGuard` hoặc ràng buộc SQL chặn `409 Conflict` / thông báo đã vote; `VoteCount` giữ nguyên không tăng giả trên UI. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: ContestsPage/ContestDetailPage -> Gateway (/api/contests, /hub/contests) -> contest-service:5004 (RedisVoteGuard + Outbox contest.vote.casted) -> notification-service:5007 (ContestLiveHub). |

### 40. E2E-ENTRY-0040 — Hành trình Nộp bài & Vote [Mobile 360x800, Tiếng Việt Unicode & Chống XSS Bảng Xếp hạng] — Chống bình chọn trùng 2 lớp (`RedisVoteGuard` + SQL Unique Index) cho Member đã vote [E2E-ENTRY-0040]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 40 |
| 2 | **ID/Mã kiểm thử** | E2E-ENTRY-0040 |
| 3 | **Tên kiểm thử** | Hành trình Nộp bài & Vote [Mobile 360x800, Tiếng Việt Unicode & Chống XSS Bảng Xếp hạng] — Chống bình chọn trùng 2 lớp (`RedisVoteGuard` + SQL Unique Index) cho Member đã vote [E2E-ENTRY-0040] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E nộp bài dự thi & bình chọn realtime ở nhánh 'Mobile 360x800, Tiếng Việt Unicode & Chống XSS Bảng Xếp hạng': Chống bình chọn trùng 2 lớp (`RedisVoteGuard` + SQL Unique Index) cho Member đã vote. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập nhánh 'Mobile 360x800, Tiếng Việt Unicode & Chống XSS Bảng Xếp hạng' (Mobile 360x800; UTF-8 Vietnamese + HTML/script sanitization).<br>2. Thực hiện kịch bản: Chống bình chọn trùng 2 lớp (`RedisVoteGuard` + SQL Unique Index) cho Member đã vote (Member bấm Vote lần 2 cho cùng bài (hoặc trong cùng cuộc thi theo quy tắc service)) trên `/contests` hoặc `/contests/3001` qua Gateway :8000.<br>3. Kiểm tra SQL ContestDb, RedisVoteGuard, Outbox RabbitMQ và SignalR `/hub/contests`. |
| 7 | **Dữ liệu để kiểm thử** | branch='Mobile 360x800, Tiếng Việt Unicode & Chống XSS Bảng Xếp hạng' (Mobile 360x800; UTF-8 Vietnamese + HTML/script sanitization); Member bấm Vote lần 2 cho cùng bài (hoặc trong cùng cuộc thi theo quy tắc service) |
| 8 | **Kết quả mong đợi** | Trên Mobile 360x800 với nội dung tiếng Việt có dấu: modal nộp bài/vote và bảng xếp hạng hiển thị mượt không tràn ngang, escape an toàn mọi chuỗi script và đạt: `RedisVoteGuard` hoặc ràng buộc SQL chặn `409 Conflict` / thông báo đã vote; `VoteCount` giữ nguyên không tăng giả trên UI. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: ContestsPage/ContestDetailPage -> Gateway (/api/contests, /hub/contests) -> contest-service:5004 (RedisVoteGuard + Outbox contest.vote.casted) -> notification-service:5007 (ContestLiveHub). |

### 41. E2E-ENTRY-0041 — Hành trình Nộp bài & Vote [Chuẩn Toàn Tuyến (UI -> Gateway -> ContestDb -> RedisVoteGuard -> SignalR)] — Chống bình chọn trùng cho Guest khi dùng lại cùng email hoặc cookie định danh (kể cả gõ hoa/thường `Voter@QA.local`) [E2E-ENTRY-0041]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 41 |
| 2 | **ID/Mã kiểm thử** | E2E-ENTRY-0041 |
| 3 | **Tên kiểm thử** | Hành trình Nộp bài & Vote [Chuẩn Toàn Tuyến (UI -> Gateway -> ContestDb -> RedisVoteGuard -> SignalR)] — Chống bình chọn trùng cho Guest khi dùng lại cùng email hoặc cookie định danh (kể cả gõ hoa/thường `Voter@QA.local`) [E2E-ENTRY-0041] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E nộp bài dự thi & bình chọn realtime ở nhánh 'Chuẩn Toàn Tuyến (UI -> Gateway -> ContestDb -> RedisVoteGuard -> SignalR)': Chống bình chọn trùng cho Guest khi dùng lại cùng email hoặc cookie định danh (kể cả gõ hoa/thường `Voter@QA.local`). |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập nhánh 'Chuẩn Toàn Tuyến (UI -> Gateway -> ContestDb -> RedisVoteGuard -> SignalR)' (Chromium 1280x800; ContestDb + Redis + SignalR /hub/contests live).<br>2. Thực hiện kịch bản: Chống bình chọn trùng cho Guest khi dùng lại cùng email hoặc cookie định danh (kể cả gõ hoa/thường `Voter@QA.local`) (Guest vote lần 2 với email khác chữ hoa/thường) trên `/contests` hoặc `/contests/3001` qua Gateway :8000.<br>3. Kiểm tra SQL ContestDb, RedisVoteGuard, Outbox RabbitMQ và SignalR `/hub/contests`. |
| 7 | **Dữ liệu để kiểm thử** | branch='Chuẩn Toàn Tuyến (UI -> Gateway -> ContestDb -> RedisVoteGuard -> SignalR)' (Chromium 1280x800; ContestDb + Redis + SignalR /hub/contests live); Guest vote lần 2 với email khác chữ hoa/thường |
| 8 | **Kết quả mong đợi** | Email chuẩn hóa lowercase nên bị phát hiện trùng lặp, từ chối tăng phiếu. Trạng thái bài dự thi/lượt vote đồng bộ chính xác từ ContestDb qua RabbitMQ sang ContestLiveHub. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: ContestsPage/ContestDetailPage -> Gateway (/api/contests, /hub/contests) -> contest-service:5004 (RedisVoteGuard + Outbox contest.vote.casted) -> notification-service:5007 (ContestLiveHub). |

### 42. E2E-ENTRY-0042 — Hành trình Nộp bài & Vote [Ranh giới Định danh (Guest Email vs Member JWT vs Admin Quản trị)] — Chống bình chọn trùng cho Guest khi dùng lại cùng email hoặc cookie định danh (kể cả gõ hoa/thường `Voter@QA.local`) [E2E-ENTRY-0042]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 42 |
| 2 | **ID/Mã kiểm thử** | E2E-ENTRY-0042 |
| 3 | **Tên kiểm thử** | Hành trình Nộp bài & Vote [Ranh giới Định danh (Guest Email vs Member JWT vs Admin Quản trị)] — Chống bình chọn trùng cho Guest khi dùng lại cùng email hoặc cookie định danh (kể cả gõ hoa/thường `Voter@QA.local`) [E2E-ENTRY-0042] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E nộp bài dự thi & bình chọn realtime ở nhánh 'Ranh giới Định danh (Guest Email vs Member JWT vs Admin Quản trị)': Chống bình chọn trùng cho Guest khi dùng lại cùng email hoặc cookie định danh (kể cả gõ hoa/thường `Voter@QA.local`). |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập nhánh 'Ranh giới Định danh (Guest Email vs Member JWT vs Admin Quản trị)' (Gateway :8000 identity binding & PII protection check).<br>2. Thực hiện kịch bản: Chống bình chọn trùng cho Guest khi dùng lại cùng email hoặc cookie định danh (kể cả gõ hoa/thường `Voter@QA.local`) (Guest vote lần 2 với email khác chữ hoa/thường) trên `/contests` hoặc `/contests/3001` qua Gateway :8000.<br>3. Kiểm tra SQL ContestDb, RedisVoteGuard, Outbox RabbitMQ và SignalR `/hub/contests`. |
| 7 | **Dữ liệu để kiểm thử** | branch='Ranh giới Định danh (Guest Email vs Member JWT vs Admin Quản trị)' (Gateway :8000 identity binding & PII protection check); Guest vote lần 2 với email khác chữ hoa/thường |
| 8 | **Kết quả mong đợi** | Trong kịch bản 'Chống bình chọn trùng cho Guest khi dùng lại cùng email hoặc cookie định danh (kể cả gõ hoa/thường `Voter@QA.local`)': contest-service phân tách chặt chẽ định danh Guest (guestName/guestEmail) với UserId trong JWT và ẩn email cá nhân trên API công khai, bảo đảm: Email chuẩn hóa lowercase nên bị phát hiện trùng lặp, từ chối tăng phiếu. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: ContestsPage/ContestDetailPage -> Gateway (/api/contests, /hub/contests) -> contest-service:5004 (RedisVoteGuard + Outbox contest.vote.casted) -> notification-service:5007 (ContestLiveHub). |

### 43. E2E-ENTRY-0043 — Hành trình Nộp bài & Vote [Chịu lỗi Hạ tầng (RedisVoteGuard Fallback SQL / WebSocket Reconnect)] — Chống bình chọn trùng cho Guest khi dùng lại cùng email hoặc cookie định danh (kể cả gõ hoa/thường `Voter@QA.local`) [E2E-ENTRY-0043]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 43 |
| 2 | **ID/Mã kiểm thử** | E2E-ENTRY-0043 |
| 3 | **Tên kiểm thử** | Hành trình Nộp bài & Vote [Chịu lỗi Hạ tầng (RedisVoteGuard Fallback SQL / WebSocket Reconnect)] — Chống bình chọn trùng cho Guest khi dùng lại cùng email hoặc cookie định danh (kể cả gõ hoa/thường `Voter@QA.local`) [E2E-ENTRY-0043] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E nộp bài dự thi & bình chọn realtime ở nhánh 'Chịu lỗi Hạ tầng (RedisVoteGuard Fallback SQL / WebSocket Reconnect)': Chống bình chọn trùng cho Guest khi dùng lại cùng email hoặc cookie định danh (kể cả gõ hoa/thường `Voter@QA.local`). |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập nhánh 'Chịu lỗi Hạ tầng (RedisVoteGuard Fallback SQL / WebSocket Reconnect)' (Redis transient drop or WebSocket 3s interruption).<br>2. Thực hiện kịch bản: Chống bình chọn trùng cho Guest khi dùng lại cùng email hoặc cookie định danh (kể cả gõ hoa/thường `Voter@QA.local`) (Guest vote lần 2 với email khác chữ hoa/thường) trên `/contests` hoặc `/contests/3001` qua Gateway :8000.<br>3. Kiểm tra SQL ContestDb, RedisVoteGuard, Outbox RabbitMQ và SignalR `/hub/contests`. |
| 7 | **Dữ liệu để kiểm thử** | branch='Chịu lỗi Hạ tầng (RedisVoteGuard Fallback SQL / WebSocket Reconnect)' (Redis transient drop or WebSocket 3s interruption); Guest vote lần 2 với email khác chữ hoa/thường |
| 8 | **Kết quả mong đợi** | Khi Redis hoặc kết nối WebSocket gián đoạn tạm thời trong lúc chạy 'Chống bình chọn trùng cho Guest khi dùng lại cùng email hoặc cookie định danh (kể cả gõ hoa/thường `Voter@QA.local`)': SQL unique constraint và cơ chế auto-reconnect bảo vệ dữ liệu không lỗi 500, hội tụ đúng: Email chuẩn hóa lowercase nên bị phát hiện trùng lặp, từ chối tăng phiếu. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: ContestsPage/ContestDetailPage -> Gateway (/api/contests, /hub/contests) -> contest-service:5004 (RedisVoteGuard + Outbox contest.vote.casted) -> notification-service:5007 (ContestLiveHub). |

### 44. E2E-ENTRY-0044 — Hành trình Nộp bài & Vote [Tương tranh Cao độ & Chống Gian lận Gửi Đúp (Concurrency / Replay)] — Chống bình chọn trùng cho Guest khi dùng lại cùng email hoặc cookie định danh (kể cả gõ hoa/thường `Voter@QA.local`) [E2E-ENTRY-0044]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 44 |
| 2 | **ID/Mã kiểm thử** | E2E-ENTRY-0044 |
| 3 | **Tên kiểm thử** | Hành trình Nộp bài & Vote [Tương tranh Cao độ & Chống Gian lận Gửi Đúp (Concurrency / Replay)] — Chống bình chọn trùng cho Guest khi dùng lại cùng email hoặc cookie định danh (kể cả gõ hoa/thường `Voter@QA.local`) [E2E-ENTRY-0044] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E nộp bài dự thi & bình chọn realtime ở nhánh 'Tương tranh Cao độ & Chống Gian lận Gửi Đúp (Concurrency / Replay)': Chống bình chọn trùng cho Guest khi dùng lại cùng email hoặc cookie định danh (kể cả gõ hoa/thường `Voter@QA.local`). |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập nhánh 'Tương tranh Cao độ & Chống Gian lận Gửi Đúp (Concurrency / Replay)' (Parallel burst requests + rapid UI double-click under 400ms RTT).<br>2. Thực hiện kịch bản: Chống bình chọn trùng cho Guest khi dùng lại cùng email hoặc cookie định danh (kể cả gõ hoa/thường `Voter@QA.local`) (Guest vote lần 2 với email khác chữ hoa/thường) trên `/contests` hoặc `/contests/3001` qua Gateway :8000.<br>3. Kiểm tra SQL ContestDb, RedisVoteGuard, Outbox RabbitMQ và SignalR `/hub/contests`. |
| 7 | **Dữ liệu để kiểm thử** | branch='Tương tranh Cao độ & Chống Gian lận Gửi Đúp (Concurrency / Replay)' (Parallel burst requests + rapid UI double-click under 400ms RTT); Guest vote lần 2 với email khác chữ hoa/thường |
| 8 | **Kết quả mong đợi** | Dưới tải tương tranh song song và bấm đúp trên luồng 'Chống bình chọn trùng cho Guest khi dùng lại cùng email hoặc cookie định danh (kể cả gõ hoa/thường `Voter@QA.local`)': khóa nguyên tử Redis + ràng buộc SQL chặn mọi phiếu/bài trùng lặp, giữ chính xác: Email chuẩn hóa lowercase nên bị phát hiện trùng lặp, từ chối tăng phiếu. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: ContestsPage/ContestDetailPage -> Gateway (/api/contests, /hub/contests) -> contest-service:5004 (RedisVoteGuard + Outbox contest.vote.casted) -> notification-service:5007 (ContestLiveHub). |

### 45. E2E-ENTRY-0045 — Hành trình Nộp bài & Vote [Mobile 360x800, Tiếng Việt Unicode & Chống XSS Bảng Xếp hạng] — Chống bình chọn trùng cho Guest khi dùng lại cùng email hoặc cookie định danh (kể cả gõ hoa/thường `Voter@QA.local`) [E2E-ENTRY-0045]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 45 |
| 2 | **ID/Mã kiểm thử** | E2E-ENTRY-0045 |
| 3 | **Tên kiểm thử** | Hành trình Nộp bài & Vote [Mobile 360x800, Tiếng Việt Unicode & Chống XSS Bảng Xếp hạng] — Chống bình chọn trùng cho Guest khi dùng lại cùng email hoặc cookie định danh (kể cả gõ hoa/thường `Voter@QA.local`) [E2E-ENTRY-0045] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E nộp bài dự thi & bình chọn realtime ở nhánh 'Mobile 360x800, Tiếng Việt Unicode & Chống XSS Bảng Xếp hạng': Chống bình chọn trùng cho Guest khi dùng lại cùng email hoặc cookie định danh (kể cả gõ hoa/thường `Voter@QA.local`). |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập nhánh 'Mobile 360x800, Tiếng Việt Unicode & Chống XSS Bảng Xếp hạng' (Mobile 360x800; UTF-8 Vietnamese + HTML/script sanitization).<br>2. Thực hiện kịch bản: Chống bình chọn trùng cho Guest khi dùng lại cùng email hoặc cookie định danh (kể cả gõ hoa/thường `Voter@QA.local`) (Guest vote lần 2 với email khác chữ hoa/thường) trên `/contests` hoặc `/contests/3001` qua Gateway :8000.<br>3. Kiểm tra SQL ContestDb, RedisVoteGuard, Outbox RabbitMQ và SignalR `/hub/contests`. |
| 7 | **Dữ liệu để kiểm thử** | branch='Mobile 360x800, Tiếng Việt Unicode & Chống XSS Bảng Xếp hạng' (Mobile 360x800; UTF-8 Vietnamese + HTML/script sanitization); Guest vote lần 2 với email khác chữ hoa/thường |
| 8 | **Kết quả mong đợi** | Trên Mobile 360x800 với nội dung tiếng Việt có dấu: modal nộp bài/vote và bảng xếp hạng hiển thị mượt không tràn ngang, escape an toàn mọi chuỗi script và đạt: Email chuẩn hóa lowercase nên bị phát hiện trùng lặp, từ chối tăng phiếu. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: ContestsPage/ContestDetailPage -> Gateway (/api/contests, /hub/contests) -> contest-service:5004 (RedisVoteGuard + Outbox contest.vote.casted) -> notification-service:5007 (ContestLiveHub). |

### 46. E2E-ENTRY-0046 — Hành trình Nộp bài & Vote [Chuẩn Toàn Tuyến (UI -> Gateway -> ContestDb -> RedisVoteGuard -> SignalR)] — Chống Race Condition bình chọn đồng thời: 20 request Vote song song từ cùng 1 tài khoản vào cùng thời điểm [E2E-ENTRY-0046]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 46 |
| 2 | **ID/Mã kiểm thử** | E2E-ENTRY-0046 |
| 3 | **Tên kiểm thử** | Hành trình Nộp bài & Vote [Chuẩn Toàn Tuyến (UI -> Gateway -> ContestDb -> RedisVoteGuard -> SignalR)] — Chống Race Condition bình chọn đồng thời: 20 request Vote song song từ cùng 1 tài khoản vào cùng thời điểm [E2E-ENTRY-0046] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E nộp bài dự thi & bình chọn realtime ở nhánh 'Chuẩn Toàn Tuyến (UI -> Gateway -> ContestDb -> RedisVoteGuard -> SignalR)': Chống Race Condition bình chọn đồng thời: 20 request Vote song song từ cùng 1 tài khoản vào cùng thời điểm. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập nhánh 'Chuẩn Toàn Tuyến (UI -> Gateway -> ContestDb -> RedisVoteGuard -> SignalR)' (Chromium 1280x800; ContestDb + Redis + SignalR /hub/contests live).<br>2. Thực hiện kịch bản: Chống Race Condition bình chọn đồng thời: 20 request Vote song song từ cùng 1 tài khoản vào cùng thời điểm (20 concurrent POST `/api/contests/entries/4001/vote` cùng Bearer token) trên `/contests` hoặc `/contests/3001` qua Gateway :8000.<br>3. Kiểm tra SQL ContestDb, RedisVoteGuard, Outbox RabbitMQ và SignalR `/hub/contests`. |
| 7 | **Dữ liệu để kiểm thử** | branch='Chuẩn Toàn Tuyến (UI -> Gateway -> ContestDb -> RedisVoteGuard -> SignalR)' (Chromium 1280x800; ContestDb + Redis + SignalR /hub/contests live); 20 concurrent POST `/api/contests/entries/4001/vote` cùng Bearer token |
| 8 | **Kết quả mong đợi** | Nhờ khóa nguyên tử Redis + Unique Constraint SQL Server, chỉ ĐÚNG 1 phiếu được ghi nhận (`VoteCount` tăng +1, 19 request còn lại bị từ chối sạch, không văng 500 unhandled). Trạng thái bài dự thi/lượt vote đồng bộ chính xác từ ContestDb qua RabbitMQ sang ContestLiveHub. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: ContestsPage/ContestDetailPage -> Gateway (/api/contests, /hub/contests) -> contest-service:5004 (RedisVoteGuard + Outbox contest.vote.casted) -> notification-service:5007 (ContestLiveHub). |

### 47. E2E-ENTRY-0047 — Hành trình Nộp bài & Vote [Ranh giới Định danh (Guest Email vs Member JWT vs Admin Quản trị)] — Chống Race Condition bình chọn đồng thời: 20 request Vote song song từ cùng 1 tài khoản vào cùng thời điểm [E2E-ENTRY-0047]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 47 |
| 2 | **ID/Mã kiểm thử** | E2E-ENTRY-0047 |
| 3 | **Tên kiểm thử** | Hành trình Nộp bài & Vote [Ranh giới Định danh (Guest Email vs Member JWT vs Admin Quản trị)] — Chống Race Condition bình chọn đồng thời: 20 request Vote song song từ cùng 1 tài khoản vào cùng thời điểm [E2E-ENTRY-0047] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E nộp bài dự thi & bình chọn realtime ở nhánh 'Ranh giới Định danh (Guest Email vs Member JWT vs Admin Quản trị)': Chống Race Condition bình chọn đồng thời: 20 request Vote song song từ cùng 1 tài khoản vào cùng thời điểm. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập nhánh 'Ranh giới Định danh (Guest Email vs Member JWT vs Admin Quản trị)' (Gateway :8000 identity binding & PII protection check).<br>2. Thực hiện kịch bản: Chống Race Condition bình chọn đồng thời: 20 request Vote song song từ cùng 1 tài khoản vào cùng thời điểm (20 concurrent POST `/api/contests/entries/4001/vote` cùng Bearer token) trên `/contests` hoặc `/contests/3001` qua Gateway :8000.<br>3. Kiểm tra SQL ContestDb, RedisVoteGuard, Outbox RabbitMQ và SignalR `/hub/contests`. |
| 7 | **Dữ liệu để kiểm thử** | branch='Ranh giới Định danh (Guest Email vs Member JWT vs Admin Quản trị)' (Gateway :8000 identity binding & PII protection check); 20 concurrent POST `/api/contests/entries/4001/vote` cùng Bearer token |
| 8 | **Kết quả mong đợi** | Trong kịch bản 'Chống Race Condition bình chọn đồng thời: 20 request Vote song song từ cùng 1 tài khoản vào cùng thời điểm': contest-service phân tách chặt chẽ định danh Guest (guestName/guestEmail) với UserId trong JWT và ẩn email cá nhân trên API công khai, bảo đảm: Nhờ khóa nguyên tử Redis + Unique Constraint SQL Server, chỉ ĐÚNG 1 phiếu được ghi nhận (`VoteCount` tăng +1, 19 request còn lại bị từ chối sạch, không văng 500 unhandled). |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: ContestsPage/ContestDetailPage -> Gateway (/api/contests, /hub/contests) -> contest-service:5004 (RedisVoteGuard + Outbox contest.vote.casted) -> notification-service:5007 (ContestLiveHub). |

### 48. E2E-ENTRY-0048 — Hành trình Nộp bài & Vote [Chịu lỗi Hạ tầng (RedisVoteGuard Fallback SQL / WebSocket Reconnect)] — Chống Race Condition bình chọn đồng thời: 20 request Vote song song từ cùng 1 tài khoản vào cùng thời điểm [E2E-ENTRY-0048]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 48 |
| 2 | **ID/Mã kiểm thử** | E2E-ENTRY-0048 |
| 3 | **Tên kiểm thử** | Hành trình Nộp bài & Vote [Chịu lỗi Hạ tầng (RedisVoteGuard Fallback SQL / WebSocket Reconnect)] — Chống Race Condition bình chọn đồng thời: 20 request Vote song song từ cùng 1 tài khoản vào cùng thời điểm [E2E-ENTRY-0048] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E nộp bài dự thi & bình chọn realtime ở nhánh 'Chịu lỗi Hạ tầng (RedisVoteGuard Fallback SQL / WebSocket Reconnect)': Chống Race Condition bình chọn đồng thời: 20 request Vote song song từ cùng 1 tài khoản vào cùng thời điểm. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập nhánh 'Chịu lỗi Hạ tầng (RedisVoteGuard Fallback SQL / WebSocket Reconnect)' (Redis transient drop or WebSocket 3s interruption).<br>2. Thực hiện kịch bản: Chống Race Condition bình chọn đồng thời: 20 request Vote song song từ cùng 1 tài khoản vào cùng thời điểm (20 concurrent POST `/api/contests/entries/4001/vote` cùng Bearer token) trên `/contests` hoặc `/contests/3001` qua Gateway :8000.<br>3. Kiểm tra SQL ContestDb, RedisVoteGuard, Outbox RabbitMQ và SignalR `/hub/contests`. |
| 7 | **Dữ liệu để kiểm thử** | branch='Chịu lỗi Hạ tầng (RedisVoteGuard Fallback SQL / WebSocket Reconnect)' (Redis transient drop or WebSocket 3s interruption); 20 concurrent POST `/api/contests/entries/4001/vote` cùng Bearer token |
| 8 | **Kết quả mong đợi** | Khi Redis hoặc kết nối WebSocket gián đoạn tạm thời trong lúc chạy 'Chống Race Condition bình chọn đồng thời: 20 request Vote song song từ cùng 1 tài khoản vào cùng thời điểm': SQL unique constraint và cơ chế auto-reconnect bảo vệ dữ liệu không lỗi 500, hội tụ đúng: Nhờ khóa nguyên tử Redis + Unique Constraint SQL Server, chỉ ĐÚNG 1 phiếu được ghi nhận (`VoteCount` tăng +1, 19 request còn lại bị từ chối sạch, không văng 500 unhandled). |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: ContestsPage/ContestDetailPage -> Gateway (/api/contests, /hub/contests) -> contest-service:5004 (RedisVoteGuard + Outbox contest.vote.casted) -> notification-service:5007 (ContestLiveHub). |

### 49. E2E-ENTRY-0049 — Hành trình Nộp bài & Vote [Tương tranh Cao độ & Chống Gian lận Gửi Đúp (Concurrency / Replay)] — Chống Race Condition bình chọn đồng thời: 20 request Vote song song từ cùng 1 tài khoản vào cùng thời điểm [E2E-ENTRY-0049]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 49 |
| 2 | **ID/Mã kiểm thử** | E2E-ENTRY-0049 |
| 3 | **Tên kiểm thử** | Hành trình Nộp bài & Vote [Tương tranh Cao độ & Chống Gian lận Gửi Đúp (Concurrency / Replay)] — Chống Race Condition bình chọn đồng thời: 20 request Vote song song từ cùng 1 tài khoản vào cùng thời điểm [E2E-ENTRY-0049] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E nộp bài dự thi & bình chọn realtime ở nhánh 'Tương tranh Cao độ & Chống Gian lận Gửi Đúp (Concurrency / Replay)': Chống Race Condition bình chọn đồng thời: 20 request Vote song song từ cùng 1 tài khoản vào cùng thời điểm. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập nhánh 'Tương tranh Cao độ & Chống Gian lận Gửi Đúp (Concurrency / Replay)' (Parallel burst requests + rapid UI double-click under 400ms RTT).<br>2. Thực hiện kịch bản: Chống Race Condition bình chọn đồng thời: 20 request Vote song song từ cùng 1 tài khoản vào cùng thời điểm (20 concurrent POST `/api/contests/entries/4001/vote` cùng Bearer token) trên `/contests` hoặc `/contests/3001` qua Gateway :8000.<br>3. Kiểm tra SQL ContestDb, RedisVoteGuard, Outbox RabbitMQ và SignalR `/hub/contests`. |
| 7 | **Dữ liệu để kiểm thử** | branch='Tương tranh Cao độ & Chống Gian lận Gửi Đúp (Concurrency / Replay)' (Parallel burst requests + rapid UI double-click under 400ms RTT); 20 concurrent POST `/api/contests/entries/4001/vote` cùng Bearer token |
| 8 | **Kết quả mong đợi** | Dưới tải tương tranh song song và bấm đúp trên luồng 'Chống Race Condition bình chọn đồng thời: 20 request Vote song song từ cùng 1 tài khoản vào cùng thời điểm': khóa nguyên tử Redis + ràng buộc SQL chặn mọi phiếu/bài trùng lặp, giữ chính xác: Nhờ khóa nguyên tử Redis + Unique Constraint SQL Server, chỉ ĐÚNG 1 phiếu được ghi nhận (`VoteCount` tăng +1, 19 request còn lại bị từ chối sạch, không văng 500 unhandled). |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: ContestsPage/ContestDetailPage -> Gateway (/api/contests, /hub/contests) -> contest-service:5004 (RedisVoteGuard + Outbox contest.vote.casted) -> notification-service:5007 (ContestLiveHub). |

### 50. E2E-ENTRY-0050 — Hành trình Nộp bài & Vote [Mobile 360x800, Tiếng Việt Unicode & Chống XSS Bảng Xếp hạng] — Chống Race Condition bình chọn đồng thời: 20 request Vote song song từ cùng 1 tài khoản vào cùng thời điểm [E2E-ENTRY-0050]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 50 |
| 2 | **ID/Mã kiểm thử** | E2E-ENTRY-0050 |
| 3 | **Tên kiểm thử** | Hành trình Nộp bài & Vote [Mobile 360x800, Tiếng Việt Unicode & Chống XSS Bảng Xếp hạng] — Chống Race Condition bình chọn đồng thời: 20 request Vote song song từ cùng 1 tài khoản vào cùng thời điểm [E2E-ENTRY-0050] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E nộp bài dự thi & bình chọn realtime ở nhánh 'Mobile 360x800, Tiếng Việt Unicode & Chống XSS Bảng Xếp hạng': Chống Race Condition bình chọn đồng thời: 20 request Vote song song từ cùng 1 tài khoản vào cùng thời điểm. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập nhánh 'Mobile 360x800, Tiếng Việt Unicode & Chống XSS Bảng Xếp hạng' (Mobile 360x800; UTF-8 Vietnamese + HTML/script sanitization).<br>2. Thực hiện kịch bản: Chống Race Condition bình chọn đồng thời: 20 request Vote song song từ cùng 1 tài khoản vào cùng thời điểm (20 concurrent POST `/api/contests/entries/4001/vote` cùng Bearer token) trên `/contests` hoặc `/contests/3001` qua Gateway :8000.<br>3. Kiểm tra SQL ContestDb, RedisVoteGuard, Outbox RabbitMQ và SignalR `/hub/contests`. |
| 7 | **Dữ liệu để kiểm thử** | branch='Mobile 360x800, Tiếng Việt Unicode & Chống XSS Bảng Xếp hạng' (Mobile 360x800; UTF-8 Vietnamese + HTML/script sanitization); 20 concurrent POST `/api/contests/entries/4001/vote` cùng Bearer token |
| 8 | **Kết quả mong đợi** | Trên Mobile 360x800 với nội dung tiếng Việt có dấu: modal nộp bài/vote và bảng xếp hạng hiển thị mượt không tràn ngang, escape an toàn mọi chuỗi script và đạt: Nhờ khóa nguyên tử Redis + Unique Constraint SQL Server, chỉ ĐÚNG 1 phiếu được ghi nhận (`VoteCount` tăng +1, 19 request còn lại bị từ chối sạch, không văng 500 unhandled). |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: ContestsPage/ContestDetailPage -> Gateway (/api/contests, /hub/contests) -> contest-service:5004 (RedisVoteGuard + Outbox contest.vote.casted) -> notification-service:5007 (ContestLiveHub). |

### 51. E2E-ENTRY-0051 — Hành trình Nộp bài & Vote [Chuẩn Toàn Tuyến (UI -> Gateway -> ContestDb -> RedisVoteGuard -> SignalR)] — Truyền tin Realtime Vote xuyên 4 thành phần: `contest-service` Outbox `contest.vote.casted` -> RabbitMQ -> `notification-service` `ContestLiveHub` (`/hub/contests`) -> Browser B tự nhảy số và sắp xếp lại bảng xếp hạng! [E2E-ENTRY-0051]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 51 |
| 2 | **ID/Mã kiểm thử** | E2E-ENTRY-0051 |
| 3 | **Tên kiểm thử** | Hành trình Nộp bài & Vote [Chuẩn Toàn Tuyến (UI -> Gateway -> ContestDb -> RedisVoteGuard -> SignalR)] — Truyền tin Realtime Vote xuyên 4 thành phần: `contest-service` Outbox `contest.vote.casted` -> RabbitMQ -> `notification-service` `ContestLiveHub` (`/hub/contests`) -> Browser B tự nhảy số và sắp xếp lại bảng xếp hạng! [E2E-ENTRY-0051] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E nộp bài dự thi & bình chọn realtime ở nhánh 'Chuẩn Toàn Tuyến (UI -> Gateway -> ContestDb -> RedisVoteGuard -> SignalR)': Truyền tin Realtime Vote xuyên 4 thành phần: `contest-service` Outbox `contest.vote.casted` -> RabbitMQ -> `notification-service` `ContestLiveHub` (`/hub/contests`) -> Browser B tự nhảy số và sắp xếp lại bảng xếp hạng!. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập nhánh 'Chuẩn Toàn Tuyến (UI -> Gateway -> ContestDb -> RedisVoteGuard -> SignalR)' (Chromium 1280x800; ContestDb + Redis + SignalR /hub/contests live).<br>2. Thực hiện kịch bản: Truyền tin Realtime Vote xuyên 4 thành phần: `contest-service` Outbox `contest.vote.casted` -> RabbitMQ -> `notification-service` `ContestLiveHub` (`/hub/contests`) -> Browser B tự nhảy số và sắp xếp lại bảng xếp hạng! (Browser A và Browser B cùng mở `/contests/3001`; Browser A bấm Vote cho bài đang xếp hạng #2 vượt lên #1) trên `/contests` hoặc `/contests/3001` qua Gateway :8000.<br>3. Kiểm tra SQL ContestDb, RedisVoteGuard, Outbox RabbitMQ và SignalR `/hub/contests`. |
| 7 | **Dữ liệu để kiểm thử** | branch='Chuẩn Toàn Tuyến (UI -> Gateway -> ContestDb -> RedisVoteGuard -> SignalR)' (Chromium 1280x800; ContestDb + Redis + SignalR /hub/contests live); Browser A và Browser B cùng mở `/contests/3001`; Browser A bấm Vote cho bài đang xếp hạng #2 vượt lên #1 |
| 8 | **Kết quả mong đợi** | Gateway định tuyến WebSocket `/hub/contests` (route `contest-hub-route` `Order: -1/-2`) về `notification-cluster:5007`; Browser B nhận event `contestVoteUpdated`, cập nhật `Math.max(voteCount, totalVotes)` và tự động đôn bài lên vị trí #1 không cần F5! Trạng thái bài dự thi/lượt vote đồng bộ chính xác từ ContestDb qua RabbitMQ sang ContestLiveHub. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: ContestsPage/ContestDetailPage -> Gateway (/api/contests, /hub/contests) -> contest-service:5004 (RedisVoteGuard + Outbox contest.vote.casted) -> notification-service:5007 (ContestLiveHub). |

### 52. E2E-ENTRY-0052 — Hành trình Nộp bài & Vote [Ranh giới Định danh (Guest Email vs Member JWT vs Admin Quản trị)] — Truyền tin Realtime Vote xuyên 4 thành phần: `contest-service` Outbox `contest.vote.casted` -> RabbitMQ -> `notification-service` `ContestLiveHub` (`/hub/contests`) -> Browser B tự nhảy số và sắp xếp lại bảng xếp hạng! [E2E-ENTRY-0052]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 52 |
| 2 | **ID/Mã kiểm thử** | E2E-ENTRY-0052 |
| 3 | **Tên kiểm thử** | Hành trình Nộp bài & Vote [Ranh giới Định danh (Guest Email vs Member JWT vs Admin Quản trị)] — Truyền tin Realtime Vote xuyên 4 thành phần: `contest-service` Outbox `contest.vote.casted` -> RabbitMQ -> `notification-service` `ContestLiveHub` (`/hub/contests`) -> Browser B tự nhảy số và sắp xếp lại bảng xếp hạng! [E2E-ENTRY-0052] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E nộp bài dự thi & bình chọn realtime ở nhánh 'Ranh giới Định danh (Guest Email vs Member JWT vs Admin Quản trị)': Truyền tin Realtime Vote xuyên 4 thành phần: `contest-service` Outbox `contest.vote.casted` -> RabbitMQ -> `notification-service` `ContestLiveHub` (`/hub/contests`) -> Browser B tự nhảy số và sắp xếp lại bảng xếp hạng!. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập nhánh 'Ranh giới Định danh (Guest Email vs Member JWT vs Admin Quản trị)' (Gateway :8000 identity binding & PII protection check).<br>2. Thực hiện kịch bản: Truyền tin Realtime Vote xuyên 4 thành phần: `contest-service` Outbox `contest.vote.casted` -> RabbitMQ -> `notification-service` `ContestLiveHub` (`/hub/contests`) -> Browser B tự nhảy số và sắp xếp lại bảng xếp hạng! (Browser A và Browser B cùng mở `/contests/3001`; Browser A bấm Vote cho bài đang xếp hạng #2 vượt lên #1) trên `/contests` hoặc `/contests/3001` qua Gateway :8000.<br>3. Kiểm tra SQL ContestDb, RedisVoteGuard, Outbox RabbitMQ và SignalR `/hub/contests`. |
| 7 | **Dữ liệu để kiểm thử** | branch='Ranh giới Định danh (Guest Email vs Member JWT vs Admin Quản trị)' (Gateway :8000 identity binding & PII protection check); Browser A và Browser B cùng mở `/contests/3001`; Browser A bấm Vote cho bài đang xếp hạng #2 vượt lên #1 |
| 8 | **Kết quả mong đợi** | Trong kịch bản 'Truyền tin Realtime Vote xuyên 4 thành phần: `contest-service` Outbox `contest.vote.casted` -> RabbitMQ -> `notification-service` `ContestLiveHub` (`/hub/contests`) -> Browser B tự nhảy số và sắp xếp lại bảng xếp hạng!': contest-service phân tách chặt chẽ định danh Guest (guestName/guestEmail) với UserId trong JWT và ẩn email cá nhân trên API công khai, bảo đảm: Gateway định tuyến WebSocket `/hub/contests` (route `contest-hub-route` `Order: -1/-2`) về `notification-cluster:5007`; Browser B nhận event `contestVoteUpdated`, cập nhật `Math.max(voteCount, totalVotes)` và tự động đôn bài lên vị trí #1 không cần F5! |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: ContestsPage/ContestDetailPage -> Gateway (/api/contests, /hub/contests) -> contest-service:5004 (RedisVoteGuard + Outbox contest.vote.casted) -> notification-service:5007 (ContestLiveHub). |

### 53. E2E-ENTRY-0053 — Hành trình Nộp bài & Vote [Chịu lỗi Hạ tầng (RedisVoteGuard Fallback SQL / WebSocket Reconnect)] — Truyền tin Realtime Vote xuyên 4 thành phần: `contest-service` Outbox `contest.vote.casted` -> RabbitMQ -> `notification-service` `ContestLiveHub` (`/hub/contests`) -> Browser B tự nhảy số và sắp xếp lại bảng xếp hạng! [E2E-ENTRY-0053]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 53 |
| 2 | **ID/Mã kiểm thử** | E2E-ENTRY-0053 |
| 3 | **Tên kiểm thử** | Hành trình Nộp bài & Vote [Chịu lỗi Hạ tầng (RedisVoteGuard Fallback SQL / WebSocket Reconnect)] — Truyền tin Realtime Vote xuyên 4 thành phần: `contest-service` Outbox `contest.vote.casted` -> RabbitMQ -> `notification-service` `ContestLiveHub` (`/hub/contests`) -> Browser B tự nhảy số và sắp xếp lại bảng xếp hạng! [E2E-ENTRY-0053] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E nộp bài dự thi & bình chọn realtime ở nhánh 'Chịu lỗi Hạ tầng (RedisVoteGuard Fallback SQL / WebSocket Reconnect)': Truyền tin Realtime Vote xuyên 4 thành phần: `contest-service` Outbox `contest.vote.casted` -> RabbitMQ -> `notification-service` `ContestLiveHub` (`/hub/contests`) -> Browser B tự nhảy số và sắp xếp lại bảng xếp hạng!. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập nhánh 'Chịu lỗi Hạ tầng (RedisVoteGuard Fallback SQL / WebSocket Reconnect)' (Redis transient drop or WebSocket 3s interruption).<br>2. Thực hiện kịch bản: Truyền tin Realtime Vote xuyên 4 thành phần: `contest-service` Outbox `contest.vote.casted` -> RabbitMQ -> `notification-service` `ContestLiveHub` (`/hub/contests`) -> Browser B tự nhảy số và sắp xếp lại bảng xếp hạng! (Browser A và Browser B cùng mở `/contests/3001`; Browser A bấm Vote cho bài đang xếp hạng #2 vượt lên #1) trên `/contests` hoặc `/contests/3001` qua Gateway :8000.<br>3. Kiểm tra SQL ContestDb, RedisVoteGuard, Outbox RabbitMQ và SignalR `/hub/contests`. |
| 7 | **Dữ liệu để kiểm thử** | branch='Chịu lỗi Hạ tầng (RedisVoteGuard Fallback SQL / WebSocket Reconnect)' (Redis transient drop or WebSocket 3s interruption); Browser A và Browser B cùng mở `/contests/3001`; Browser A bấm Vote cho bài đang xếp hạng #2 vượt lên #1 |
| 8 | **Kết quả mong đợi** | Khi Redis hoặc kết nối WebSocket gián đoạn tạm thời trong lúc chạy 'Truyền tin Realtime Vote xuyên 4 thành phần: `contest-service` Outbox `contest.vote.casted` -> RabbitMQ -> `notification-service` `ContestLiveHub` (`/hub/contests`) -> Browser B tự nhảy số và sắp xếp lại bảng xếp hạng!': SQL unique constraint và cơ chế auto-reconnect bảo vệ dữ liệu không lỗi 500, hội tụ đúng: Gateway định tuyến WebSocket `/hub/contests` (route `contest-hub-route` `Order: -1/-2`) về `notification-cluster:5007`; Browser B nhận event `contestVoteUpdated`, cập nhật `Math.max(voteCount, totalVotes)` và tự động đôn bài lên vị trí #1 không cần F5! |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: ContestsPage/ContestDetailPage -> Gateway (/api/contests, /hub/contests) -> contest-service:5004 (RedisVoteGuard + Outbox contest.vote.casted) -> notification-service:5007 (ContestLiveHub). |

### 54. E2E-ENTRY-0054 — Hành trình Nộp bài & Vote [Tương tranh Cao độ & Chống Gian lận Gửi Đúp (Concurrency / Replay)] — Truyền tin Realtime Vote xuyên 4 thành phần: `contest-service` Outbox `contest.vote.casted` -> RabbitMQ -> `notification-service` `ContestLiveHub` (`/hub/contests`) -> Browser B tự nhảy số và sắp xếp lại bảng xếp hạng! [E2E-ENTRY-0054]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 54 |
| 2 | **ID/Mã kiểm thử** | E2E-ENTRY-0054 |
| 3 | **Tên kiểm thử** | Hành trình Nộp bài & Vote [Tương tranh Cao độ & Chống Gian lận Gửi Đúp (Concurrency / Replay)] — Truyền tin Realtime Vote xuyên 4 thành phần: `contest-service` Outbox `contest.vote.casted` -> RabbitMQ -> `notification-service` `ContestLiveHub` (`/hub/contests`) -> Browser B tự nhảy số và sắp xếp lại bảng xếp hạng! [E2E-ENTRY-0054] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E nộp bài dự thi & bình chọn realtime ở nhánh 'Tương tranh Cao độ & Chống Gian lận Gửi Đúp (Concurrency / Replay)': Truyền tin Realtime Vote xuyên 4 thành phần: `contest-service` Outbox `contest.vote.casted` -> RabbitMQ -> `notification-service` `ContestLiveHub` (`/hub/contests`) -> Browser B tự nhảy số và sắp xếp lại bảng xếp hạng!. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập nhánh 'Tương tranh Cao độ & Chống Gian lận Gửi Đúp (Concurrency / Replay)' (Parallel burst requests + rapid UI double-click under 400ms RTT).<br>2. Thực hiện kịch bản: Truyền tin Realtime Vote xuyên 4 thành phần: `contest-service` Outbox `contest.vote.casted` -> RabbitMQ -> `notification-service` `ContestLiveHub` (`/hub/contests`) -> Browser B tự nhảy số và sắp xếp lại bảng xếp hạng! (Browser A và Browser B cùng mở `/contests/3001`; Browser A bấm Vote cho bài đang xếp hạng #2 vượt lên #1) trên `/contests` hoặc `/contests/3001` qua Gateway :8000.<br>3. Kiểm tra SQL ContestDb, RedisVoteGuard, Outbox RabbitMQ và SignalR `/hub/contests`. |
| 7 | **Dữ liệu để kiểm thử** | branch='Tương tranh Cao độ & Chống Gian lận Gửi Đúp (Concurrency / Replay)' (Parallel burst requests + rapid UI double-click under 400ms RTT); Browser A và Browser B cùng mở `/contests/3001`; Browser A bấm Vote cho bài đang xếp hạng #2 vượt lên #1 |
| 8 | **Kết quả mong đợi** | Dưới tải tương tranh song song và bấm đúp trên luồng 'Truyền tin Realtime Vote xuyên 4 thành phần: `contest-service` Outbox `contest.vote.casted` -> RabbitMQ -> `notification-service` `ContestLiveHub` (`/hub/contests`) -> Browser B tự nhảy số và sắp xếp lại bảng xếp hạng!': khóa nguyên tử Redis + ràng buộc SQL chặn mọi phiếu/bài trùng lặp, giữ chính xác: Gateway định tuyến WebSocket `/hub/contests` (route `contest-hub-route` `Order: -1/-2`) về `notification-cluster:5007`; Browser B nhận event `contestVoteUpdated`, cập nhật `Math.max(voteCount, totalVotes)` và tự động đôn bài lên vị trí #1 không cần F5! |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: ContestsPage/ContestDetailPage -> Gateway (/api/contests, /hub/contests) -> contest-service:5004 (RedisVoteGuard + Outbox contest.vote.casted) -> notification-service:5007 (ContestLiveHub). |

### 55. E2E-ENTRY-0055 — Hành trình Nộp bài & Vote [Mobile 360x800, Tiếng Việt Unicode & Chống XSS Bảng Xếp hạng] — Truyền tin Realtime Vote xuyên 4 thành phần: `contest-service` Outbox `contest.vote.casted` -> RabbitMQ -> `notification-service` `ContestLiveHub` (`/hub/contests`) -> Browser B tự nhảy số và sắp xếp lại bảng xếp hạng! [E2E-ENTRY-0055]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 55 |
| 2 | **ID/Mã kiểm thử** | E2E-ENTRY-0055 |
| 3 | **Tên kiểm thử** | Hành trình Nộp bài & Vote [Mobile 360x800, Tiếng Việt Unicode & Chống XSS Bảng Xếp hạng] — Truyền tin Realtime Vote xuyên 4 thành phần: `contest-service` Outbox `contest.vote.casted` -> RabbitMQ -> `notification-service` `ContestLiveHub` (`/hub/contests`) -> Browser B tự nhảy số và sắp xếp lại bảng xếp hạng! [E2E-ENTRY-0055] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E nộp bài dự thi & bình chọn realtime ở nhánh 'Mobile 360x800, Tiếng Việt Unicode & Chống XSS Bảng Xếp hạng': Truyền tin Realtime Vote xuyên 4 thành phần: `contest-service` Outbox `contest.vote.casted` -> RabbitMQ -> `notification-service` `ContestLiveHub` (`/hub/contests`) -> Browser B tự nhảy số và sắp xếp lại bảng xếp hạng!. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập nhánh 'Mobile 360x800, Tiếng Việt Unicode & Chống XSS Bảng Xếp hạng' (Mobile 360x800; UTF-8 Vietnamese + HTML/script sanitization).<br>2. Thực hiện kịch bản: Truyền tin Realtime Vote xuyên 4 thành phần: `contest-service` Outbox `contest.vote.casted` -> RabbitMQ -> `notification-service` `ContestLiveHub` (`/hub/contests`) -> Browser B tự nhảy số và sắp xếp lại bảng xếp hạng! (Browser A và Browser B cùng mở `/contests/3001`; Browser A bấm Vote cho bài đang xếp hạng #2 vượt lên #1) trên `/contests` hoặc `/contests/3001` qua Gateway :8000.<br>3. Kiểm tra SQL ContestDb, RedisVoteGuard, Outbox RabbitMQ và SignalR `/hub/contests`. |
| 7 | **Dữ liệu để kiểm thử** | branch='Mobile 360x800, Tiếng Việt Unicode & Chống XSS Bảng Xếp hạng' (Mobile 360x800; UTF-8 Vietnamese + HTML/script sanitization); Browser A và Browser B cùng mở `/contests/3001`; Browser A bấm Vote cho bài đang xếp hạng #2 vượt lên #1 |
| 8 | **Kết quả mong đợi** | Trên Mobile 360x800 với nội dung tiếng Việt có dấu: modal nộp bài/vote và bảng xếp hạng hiển thị mượt không tràn ngang, escape an toàn mọi chuỗi script và đạt: Gateway định tuyến WebSocket `/hub/contests` (route `contest-hub-route` `Order: -1/-2`) về `notification-cluster:5007`; Browser B nhận event `contestVoteUpdated`, cập nhật `Math.max(voteCount, totalVotes)` và tự động đôn bài lên vị trí #1 không cần F5! |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: ContestsPage/ContestDetailPage -> Gateway (/api/contests, /hub/contests) -> contest-service:5004 (RedisVoteGuard + Outbox contest.vote.casted) -> notification-service:5007 (ContestLiveHub). |

### 56. E2E-ENTRY-0056 — Hành trình Nộp bài & Vote [Chuẩn Toàn Tuyến (UI -> Gateway -> ContestDb -> RedisVoteGuard -> SignalR)] — Cô lập kênh SignalR theo `contestId` (`JoinContestChannel(3001)`): Vote ở cuộc thi `3002` không làm nhảy số hay nhiễu giao diện người đang xem cuộc thi `3001` [E2E-ENTRY-0056]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 56 |
| 2 | **ID/Mã kiểm thử** | E2E-ENTRY-0056 |
| 3 | **Tên kiểm thử** | Hành trình Nộp bài & Vote [Chuẩn Toàn Tuyến (UI -> Gateway -> ContestDb -> RedisVoteGuard -> SignalR)] — Cô lập kênh SignalR theo `contestId` (`JoinContestChannel(3001)`): Vote ở cuộc thi `3002` không làm nhảy số hay nhiễu giao diện người đang xem cuộc thi `3001` [E2E-ENTRY-0056] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E nộp bài dự thi & bình chọn realtime ở nhánh 'Chuẩn Toàn Tuyến (UI -> Gateway -> ContestDb -> RedisVoteGuard -> SignalR)': Cô lập kênh SignalR theo `contestId` (`JoinContestChannel(3001)`): Vote ở cuộc thi `3002` không làm nhảy số hay nhiễu giao diện người đang xem cuộc thi `3001`. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập nhánh 'Chuẩn Toàn Tuyến (UI -> Gateway -> ContestDb -> RedisVoteGuard -> SignalR)' (Chromium 1280x800; ContestDb + Redis + SignalR /hub/contests live).<br>2. Thực hiện kịch bản: Cô lập kênh SignalR theo `contestId` (`JoinContestChannel(3001)`): Vote ở cuộc thi `3002` không làm nhảy số hay nhiễu giao diện người đang xem cuộc thi `3001` (Browser A mở `/contests/3001`; Browser C vote ở `/contests/3002`) trên `/contests` hoặc `/contests/3001` qua Gateway :8000.<br>3. Kiểm tra SQL ContestDb, RedisVoteGuard, Outbox RabbitMQ và SignalR `/hub/contests`. |
| 7 | **Dữ liệu để kiểm thử** | branch='Chuẩn Toàn Tuyến (UI -> Gateway -> ContestDb -> RedisVoteGuard -> SignalR)' (Chromium 1280x800; ContestDb + Redis + SignalR /hub/contests live); Browser A mở `/contests/3001`; Browser C vote ở `/contests/3002` |
| 8 | **Kết quả mong đợi** | Group SignalR tách biệt + guard `if (eventContestId !== contestId) return` trên `ContestDetailPage` đảm bảo không nhiễu chéo. Trạng thái bài dự thi/lượt vote đồng bộ chính xác từ ContestDb qua RabbitMQ sang ContestLiveHub. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: ContestsPage/ContestDetailPage -> Gateway (/api/contests, /hub/contests) -> contest-service:5004 (RedisVoteGuard + Outbox contest.vote.casted) -> notification-service:5007 (ContestLiveHub). |

### 57. E2E-ENTRY-0057 — Hành trình Nộp bài & Vote [Ranh giới Định danh (Guest Email vs Member JWT vs Admin Quản trị)] — Cô lập kênh SignalR theo `contestId` (`JoinContestChannel(3001)`): Vote ở cuộc thi `3002` không làm nhảy số hay nhiễu giao diện người đang xem cuộc thi `3001` [E2E-ENTRY-0057]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 57 |
| 2 | **ID/Mã kiểm thử** | E2E-ENTRY-0057 |
| 3 | **Tên kiểm thử** | Hành trình Nộp bài & Vote [Ranh giới Định danh (Guest Email vs Member JWT vs Admin Quản trị)] — Cô lập kênh SignalR theo `contestId` (`JoinContestChannel(3001)`): Vote ở cuộc thi `3002` không làm nhảy số hay nhiễu giao diện người đang xem cuộc thi `3001` [E2E-ENTRY-0057] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E nộp bài dự thi & bình chọn realtime ở nhánh 'Ranh giới Định danh (Guest Email vs Member JWT vs Admin Quản trị)': Cô lập kênh SignalR theo `contestId` (`JoinContestChannel(3001)`): Vote ở cuộc thi `3002` không làm nhảy số hay nhiễu giao diện người đang xem cuộc thi `3001`. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập nhánh 'Ranh giới Định danh (Guest Email vs Member JWT vs Admin Quản trị)' (Gateway :8000 identity binding & PII protection check).<br>2. Thực hiện kịch bản: Cô lập kênh SignalR theo `contestId` (`JoinContestChannel(3001)`): Vote ở cuộc thi `3002` không làm nhảy số hay nhiễu giao diện người đang xem cuộc thi `3001` (Browser A mở `/contests/3001`; Browser C vote ở `/contests/3002`) trên `/contests` hoặc `/contests/3001` qua Gateway :8000.<br>3. Kiểm tra SQL ContestDb, RedisVoteGuard, Outbox RabbitMQ và SignalR `/hub/contests`. |
| 7 | **Dữ liệu để kiểm thử** | branch='Ranh giới Định danh (Guest Email vs Member JWT vs Admin Quản trị)' (Gateway :8000 identity binding & PII protection check); Browser A mở `/contests/3001`; Browser C vote ở `/contests/3002` |
| 8 | **Kết quả mong đợi** | Trong kịch bản 'Cô lập kênh SignalR theo `contestId` (`JoinContestChannel(3001)`): Vote ở cuộc thi `3002` không làm nhảy số hay nhiễu giao diện người đang xem cuộc thi `3001`': contest-service phân tách chặt chẽ định danh Guest (guestName/guestEmail) với UserId trong JWT và ẩn email cá nhân trên API công khai, bảo đảm: Group SignalR tách biệt + guard `if (eventContestId !== contestId) return` trên `ContestDetailPage` đảm bảo không nhiễu chéo. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: ContestsPage/ContestDetailPage -> Gateway (/api/contests, /hub/contests) -> contest-service:5004 (RedisVoteGuard + Outbox contest.vote.casted) -> notification-service:5007 (ContestLiveHub). |

### 58. E2E-ENTRY-0058 — Hành trình Nộp bài & Vote [Chịu lỗi Hạ tầng (RedisVoteGuard Fallback SQL / WebSocket Reconnect)] — Cô lập kênh SignalR theo `contestId` (`JoinContestChannel(3001)`): Vote ở cuộc thi `3002` không làm nhảy số hay nhiễu giao diện người đang xem cuộc thi `3001` [E2E-ENTRY-0058]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 58 |
| 2 | **ID/Mã kiểm thử** | E2E-ENTRY-0058 |
| 3 | **Tên kiểm thử** | Hành trình Nộp bài & Vote [Chịu lỗi Hạ tầng (RedisVoteGuard Fallback SQL / WebSocket Reconnect)] — Cô lập kênh SignalR theo `contestId` (`JoinContestChannel(3001)`): Vote ở cuộc thi `3002` không làm nhảy số hay nhiễu giao diện người đang xem cuộc thi `3001` [E2E-ENTRY-0058] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E nộp bài dự thi & bình chọn realtime ở nhánh 'Chịu lỗi Hạ tầng (RedisVoteGuard Fallback SQL / WebSocket Reconnect)': Cô lập kênh SignalR theo `contestId` (`JoinContestChannel(3001)`): Vote ở cuộc thi `3002` không làm nhảy số hay nhiễu giao diện người đang xem cuộc thi `3001`. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập nhánh 'Chịu lỗi Hạ tầng (RedisVoteGuard Fallback SQL / WebSocket Reconnect)' (Redis transient drop or WebSocket 3s interruption).<br>2. Thực hiện kịch bản: Cô lập kênh SignalR theo `contestId` (`JoinContestChannel(3001)`): Vote ở cuộc thi `3002` không làm nhảy số hay nhiễu giao diện người đang xem cuộc thi `3001` (Browser A mở `/contests/3001`; Browser C vote ở `/contests/3002`) trên `/contests` hoặc `/contests/3001` qua Gateway :8000.<br>3. Kiểm tra SQL ContestDb, RedisVoteGuard, Outbox RabbitMQ và SignalR `/hub/contests`. |
| 7 | **Dữ liệu để kiểm thử** | branch='Chịu lỗi Hạ tầng (RedisVoteGuard Fallback SQL / WebSocket Reconnect)' (Redis transient drop or WebSocket 3s interruption); Browser A mở `/contests/3001`; Browser C vote ở `/contests/3002` |
| 8 | **Kết quả mong đợi** | Khi Redis hoặc kết nối WebSocket gián đoạn tạm thời trong lúc chạy 'Cô lập kênh SignalR theo `contestId` (`JoinContestChannel(3001)`): Vote ở cuộc thi `3002` không làm nhảy số hay nhiễu giao diện người đang xem cuộc thi `3001`': SQL unique constraint và cơ chế auto-reconnect bảo vệ dữ liệu không lỗi 500, hội tụ đúng: Group SignalR tách biệt + guard `if (eventContestId !== contestId) return` trên `ContestDetailPage` đảm bảo không nhiễu chéo. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: ContestsPage/ContestDetailPage -> Gateway (/api/contests, /hub/contests) -> contest-service:5004 (RedisVoteGuard + Outbox contest.vote.casted) -> notification-service:5007 (ContestLiveHub). |

### 59. E2E-ENTRY-0059 — Hành trình Nộp bài & Vote [Tương tranh Cao độ & Chống Gian lận Gửi Đúp (Concurrency / Replay)] — Cô lập kênh SignalR theo `contestId` (`JoinContestChannel(3001)`): Vote ở cuộc thi `3002` không làm nhảy số hay nhiễu giao diện người đang xem cuộc thi `3001` [E2E-ENTRY-0059]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 59 |
| 2 | **ID/Mã kiểm thử** | E2E-ENTRY-0059 |
| 3 | **Tên kiểm thử** | Hành trình Nộp bài & Vote [Tương tranh Cao độ & Chống Gian lận Gửi Đúp (Concurrency / Replay)] — Cô lập kênh SignalR theo `contestId` (`JoinContestChannel(3001)`): Vote ở cuộc thi `3002` không làm nhảy số hay nhiễu giao diện người đang xem cuộc thi `3001` [E2E-ENTRY-0059] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E nộp bài dự thi & bình chọn realtime ở nhánh 'Tương tranh Cao độ & Chống Gian lận Gửi Đúp (Concurrency / Replay)': Cô lập kênh SignalR theo `contestId` (`JoinContestChannel(3001)`): Vote ở cuộc thi `3002` không làm nhảy số hay nhiễu giao diện người đang xem cuộc thi `3001`. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập nhánh 'Tương tranh Cao độ & Chống Gian lận Gửi Đúp (Concurrency / Replay)' (Parallel burst requests + rapid UI double-click under 400ms RTT).<br>2. Thực hiện kịch bản: Cô lập kênh SignalR theo `contestId` (`JoinContestChannel(3001)`): Vote ở cuộc thi `3002` không làm nhảy số hay nhiễu giao diện người đang xem cuộc thi `3001` (Browser A mở `/contests/3001`; Browser C vote ở `/contests/3002`) trên `/contests` hoặc `/contests/3001` qua Gateway :8000.<br>3. Kiểm tra SQL ContestDb, RedisVoteGuard, Outbox RabbitMQ và SignalR `/hub/contests`. |
| 7 | **Dữ liệu để kiểm thử** | branch='Tương tranh Cao độ & Chống Gian lận Gửi Đúp (Concurrency / Replay)' (Parallel burst requests + rapid UI double-click under 400ms RTT); Browser A mở `/contests/3001`; Browser C vote ở `/contests/3002` |
| 8 | **Kết quả mong đợi** | Dưới tải tương tranh song song và bấm đúp trên luồng 'Cô lập kênh SignalR theo `contestId` (`JoinContestChannel(3001)`): Vote ở cuộc thi `3002` không làm nhảy số hay nhiễu giao diện người đang xem cuộc thi `3001`': khóa nguyên tử Redis + ràng buộc SQL chặn mọi phiếu/bài trùng lặp, giữ chính xác: Group SignalR tách biệt + guard `if (eventContestId !== contestId) return` trên `ContestDetailPage` đảm bảo không nhiễu chéo. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: ContestsPage/ContestDetailPage -> Gateway (/api/contests, /hub/contests) -> contest-service:5004 (RedisVoteGuard + Outbox contest.vote.casted) -> notification-service:5007 (ContestLiveHub). |

### 60. E2E-ENTRY-0060 — Hành trình Nộp bài & Vote [Mobile 360x800, Tiếng Việt Unicode & Chống XSS Bảng Xếp hạng] — Cô lập kênh SignalR theo `contestId` (`JoinContestChannel(3001)`): Vote ở cuộc thi `3002` không làm nhảy số hay nhiễu giao diện người đang xem cuộc thi `3001` [E2E-ENTRY-0060]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 60 |
| 2 | **ID/Mã kiểm thử** | E2E-ENTRY-0060 |
| 3 | **Tên kiểm thử** | Hành trình Nộp bài & Vote [Mobile 360x800, Tiếng Việt Unicode & Chống XSS Bảng Xếp hạng] — Cô lập kênh SignalR theo `contestId` (`JoinContestChannel(3001)`): Vote ở cuộc thi `3002` không làm nhảy số hay nhiễu giao diện người đang xem cuộc thi `3001` [E2E-ENTRY-0060] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E nộp bài dự thi & bình chọn realtime ở nhánh 'Mobile 360x800, Tiếng Việt Unicode & Chống XSS Bảng Xếp hạng': Cô lập kênh SignalR theo `contestId` (`JoinContestChannel(3001)`): Vote ở cuộc thi `3002` không làm nhảy số hay nhiễu giao diện người đang xem cuộc thi `3001`. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập nhánh 'Mobile 360x800, Tiếng Việt Unicode & Chống XSS Bảng Xếp hạng' (Mobile 360x800; UTF-8 Vietnamese + HTML/script sanitization).<br>2. Thực hiện kịch bản: Cô lập kênh SignalR theo `contestId` (`JoinContestChannel(3001)`): Vote ở cuộc thi `3002` không làm nhảy số hay nhiễu giao diện người đang xem cuộc thi `3001` (Browser A mở `/contests/3001`; Browser C vote ở `/contests/3002`) trên `/contests` hoặc `/contests/3001` qua Gateway :8000.<br>3. Kiểm tra SQL ContestDb, RedisVoteGuard, Outbox RabbitMQ và SignalR `/hub/contests`. |
| 7 | **Dữ liệu để kiểm thử** | branch='Mobile 360x800, Tiếng Việt Unicode & Chống XSS Bảng Xếp hạng' (Mobile 360x800; UTF-8 Vietnamese + HTML/script sanitization); Browser A mở `/contests/3001`; Browser C vote ở `/contests/3002` |
| 8 | **Kết quả mong đợi** | Trên Mobile 360x800 với nội dung tiếng Việt có dấu: modal nộp bài/vote và bảng xếp hạng hiển thị mượt không tràn ngang, escape an toàn mọi chuỗi script và đạt: Group SignalR tách biệt + guard `if (eventContestId !== contestId) return` trên `ContestDetailPage` đảm bảo không nhiễu chéo. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: ContestsPage/ContestDetailPage -> Gateway (/api/contests, /hub/contests) -> contest-service:5004 (RedisVoteGuard + Outbox contest.vote.casted) -> notification-service:5007 (ContestLiveHub). |

### 61. E2E-ENTRY-0061 — Hành trình Nộp bài & Vote [Chuẩn Toàn Tuyến (UI -> Gateway -> ContestDb -> RedisVoteGuard -> SignalR)] — Tự động Reconnect & Re-join kênh `/hub/contests` khi mạng WebSocket đứt tạm thời [E2E-ENTRY-0061]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 61 |
| 2 | **ID/Mã kiểm thử** | E2E-ENTRY-0061 |
| 3 | **Tên kiểm thử** | Hành trình Nộp bài & Vote [Chuẩn Toàn Tuyến (UI -> Gateway -> ContestDb -> RedisVoteGuard -> SignalR)] — Tự động Reconnect & Re-join kênh `/hub/contests` khi mạng WebSocket đứt tạm thời [E2E-ENTRY-0061] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E nộp bài dự thi & bình chọn realtime ở nhánh 'Chuẩn Toàn Tuyến (UI -> Gateway -> ContestDb -> RedisVoteGuard -> SignalR)': Tự động Reconnect & Re-join kênh `/hub/contests` khi mạng WebSocket đứt tạm thời. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập nhánh 'Chuẩn Toàn Tuyến (UI -> Gateway -> ContestDb -> RedisVoteGuard -> SignalR)' (Chromium 1280x800; ContestDb + Redis + SignalR /hub/contests live).<br>2. Thực hiện kịch bản: Tự động Reconnect & Re-join kênh `/hub/contests` khi mạng WebSocket đứt tạm thời (Ngắt kết nối WebSocket 3s -> kết nối lại -> người khác bấm Vote) trên `/contests` hoặc `/contests/3001` qua Gateway :8000.<br>3. Kiểm tra SQL ContestDb, RedisVoteGuard, Outbox RabbitMQ và SignalR `/hub/contests`. |
| 7 | **Dữ liệu để kiểm thử** | branch='Chuẩn Toàn Tuyến (UI -> Gateway -> ContestDb -> RedisVoteGuard -> SignalR)' (Chromium 1280x800; ContestDb + Redis + SignalR /hub/contests live); Ngắt kết nối WebSocket 3s -> kết nối lại -> người khác bấm Vote |
| 8 | **Kết quả mong đợi** | `realtimeClient.js` tự reconnect, gọi lại `JoinContestChannel(contestId)`, bật `liveVoteFeedActive=true` và tiếp tục nhận số phiếu live. Trạng thái bài dự thi/lượt vote đồng bộ chính xác từ ContestDb qua RabbitMQ sang ContestLiveHub. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: ContestsPage/ContestDetailPage -> Gateway (/api/contests, /hub/contests) -> contest-service:5004 (RedisVoteGuard + Outbox contest.vote.casted) -> notification-service:5007 (ContestLiveHub). |

### 62. E2E-ENTRY-0062 — Hành trình Nộp bài & Vote [Ranh giới Định danh (Guest Email vs Member JWT vs Admin Quản trị)] — Tự động Reconnect & Re-join kênh `/hub/contests` khi mạng WebSocket đứt tạm thời [E2E-ENTRY-0062]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 62 |
| 2 | **ID/Mã kiểm thử** | E2E-ENTRY-0062 |
| 3 | **Tên kiểm thử** | Hành trình Nộp bài & Vote [Ranh giới Định danh (Guest Email vs Member JWT vs Admin Quản trị)] — Tự động Reconnect & Re-join kênh `/hub/contests` khi mạng WebSocket đứt tạm thời [E2E-ENTRY-0062] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E nộp bài dự thi & bình chọn realtime ở nhánh 'Ranh giới Định danh (Guest Email vs Member JWT vs Admin Quản trị)': Tự động Reconnect & Re-join kênh `/hub/contests` khi mạng WebSocket đứt tạm thời. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập nhánh 'Ranh giới Định danh (Guest Email vs Member JWT vs Admin Quản trị)' (Gateway :8000 identity binding & PII protection check).<br>2. Thực hiện kịch bản: Tự động Reconnect & Re-join kênh `/hub/contests` khi mạng WebSocket đứt tạm thời (Ngắt kết nối WebSocket 3s -> kết nối lại -> người khác bấm Vote) trên `/contests` hoặc `/contests/3001` qua Gateway :8000.<br>3. Kiểm tra SQL ContestDb, RedisVoteGuard, Outbox RabbitMQ và SignalR `/hub/contests`. |
| 7 | **Dữ liệu để kiểm thử** | branch='Ranh giới Định danh (Guest Email vs Member JWT vs Admin Quản trị)' (Gateway :8000 identity binding & PII protection check); Ngắt kết nối WebSocket 3s -> kết nối lại -> người khác bấm Vote |
| 8 | **Kết quả mong đợi** | Trong kịch bản 'Tự động Reconnect & Re-join kênh `/hub/contests` khi mạng WebSocket đứt tạm thời': contest-service phân tách chặt chẽ định danh Guest (guestName/guestEmail) với UserId trong JWT và ẩn email cá nhân trên API công khai, bảo đảm: `realtimeClient.js` tự reconnect, gọi lại `JoinContestChannel(contestId)`, bật `liveVoteFeedActive=true` và tiếp tục nhận số phiếu live. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: ContestsPage/ContestDetailPage -> Gateway (/api/contests, /hub/contests) -> contest-service:5004 (RedisVoteGuard + Outbox contest.vote.casted) -> notification-service:5007 (ContestLiveHub). |

### 63. E2E-ENTRY-0063 — Hành trình Nộp bài & Vote [Chịu lỗi Hạ tầng (RedisVoteGuard Fallback SQL / WebSocket Reconnect)] — Tự động Reconnect & Re-join kênh `/hub/contests` khi mạng WebSocket đứt tạm thời [E2E-ENTRY-0063]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 63 |
| 2 | **ID/Mã kiểm thử** | E2E-ENTRY-0063 |
| 3 | **Tên kiểm thử** | Hành trình Nộp bài & Vote [Chịu lỗi Hạ tầng (RedisVoteGuard Fallback SQL / WebSocket Reconnect)] — Tự động Reconnect & Re-join kênh `/hub/contests` khi mạng WebSocket đứt tạm thời [E2E-ENTRY-0063] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E nộp bài dự thi & bình chọn realtime ở nhánh 'Chịu lỗi Hạ tầng (RedisVoteGuard Fallback SQL / WebSocket Reconnect)': Tự động Reconnect & Re-join kênh `/hub/contests` khi mạng WebSocket đứt tạm thời. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập nhánh 'Chịu lỗi Hạ tầng (RedisVoteGuard Fallback SQL / WebSocket Reconnect)' (Redis transient drop or WebSocket 3s interruption).<br>2. Thực hiện kịch bản: Tự động Reconnect & Re-join kênh `/hub/contests` khi mạng WebSocket đứt tạm thời (Ngắt kết nối WebSocket 3s -> kết nối lại -> người khác bấm Vote) trên `/contests` hoặc `/contests/3001` qua Gateway :8000.<br>3. Kiểm tra SQL ContestDb, RedisVoteGuard, Outbox RabbitMQ và SignalR `/hub/contests`. |
| 7 | **Dữ liệu để kiểm thử** | branch='Chịu lỗi Hạ tầng (RedisVoteGuard Fallback SQL / WebSocket Reconnect)' (Redis transient drop or WebSocket 3s interruption); Ngắt kết nối WebSocket 3s -> kết nối lại -> người khác bấm Vote |
| 8 | **Kết quả mong đợi** | Khi Redis hoặc kết nối WebSocket gián đoạn tạm thời trong lúc chạy 'Tự động Reconnect & Re-join kênh `/hub/contests` khi mạng WebSocket đứt tạm thời': SQL unique constraint và cơ chế auto-reconnect bảo vệ dữ liệu không lỗi 500, hội tụ đúng: `realtimeClient.js` tự reconnect, gọi lại `JoinContestChannel(contestId)`, bật `liveVoteFeedActive=true` và tiếp tục nhận số phiếu live. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: ContestsPage/ContestDetailPage -> Gateway (/api/contests, /hub/contests) -> contest-service:5004 (RedisVoteGuard + Outbox contest.vote.casted) -> notification-service:5007 (ContestLiveHub). |

### 64. E2E-ENTRY-0064 — Hành trình Nộp bài & Vote [Tương tranh Cao độ & Chống Gian lận Gửi Đúp (Concurrency / Replay)] — Tự động Reconnect & Re-join kênh `/hub/contests` khi mạng WebSocket đứt tạm thời [E2E-ENTRY-0064]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 64 |
| 2 | **ID/Mã kiểm thử** | E2E-ENTRY-0064 |
| 3 | **Tên kiểm thử** | Hành trình Nộp bài & Vote [Tương tranh Cao độ & Chống Gian lận Gửi Đúp (Concurrency / Replay)] — Tự động Reconnect & Re-join kênh `/hub/contests` khi mạng WebSocket đứt tạm thời [E2E-ENTRY-0064] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E nộp bài dự thi & bình chọn realtime ở nhánh 'Tương tranh Cao độ & Chống Gian lận Gửi Đúp (Concurrency / Replay)': Tự động Reconnect & Re-join kênh `/hub/contests` khi mạng WebSocket đứt tạm thời. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập nhánh 'Tương tranh Cao độ & Chống Gian lận Gửi Đúp (Concurrency / Replay)' (Parallel burst requests + rapid UI double-click under 400ms RTT).<br>2. Thực hiện kịch bản: Tự động Reconnect & Re-join kênh `/hub/contests` khi mạng WebSocket đứt tạm thời (Ngắt kết nối WebSocket 3s -> kết nối lại -> người khác bấm Vote) trên `/contests` hoặc `/contests/3001` qua Gateway :8000.<br>3. Kiểm tra SQL ContestDb, RedisVoteGuard, Outbox RabbitMQ và SignalR `/hub/contests`. |
| 7 | **Dữ liệu để kiểm thử** | branch='Tương tranh Cao độ & Chống Gian lận Gửi Đúp (Concurrency / Replay)' (Parallel burst requests + rapid UI double-click under 400ms RTT); Ngắt kết nối WebSocket 3s -> kết nối lại -> người khác bấm Vote |
| 8 | **Kết quả mong đợi** | Dưới tải tương tranh song song và bấm đúp trên luồng 'Tự động Reconnect & Re-join kênh `/hub/contests` khi mạng WebSocket đứt tạm thời': khóa nguyên tử Redis + ràng buộc SQL chặn mọi phiếu/bài trùng lặp, giữ chính xác: `realtimeClient.js` tự reconnect, gọi lại `JoinContestChannel(contestId)`, bật `liveVoteFeedActive=true` và tiếp tục nhận số phiếu live. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: ContestsPage/ContestDetailPage -> Gateway (/api/contests, /hub/contests) -> contest-service:5004 (RedisVoteGuard + Outbox contest.vote.casted) -> notification-service:5007 (ContestLiveHub). |

### 65. E2E-ENTRY-0065 — Hành trình Nộp bài & Vote [Mobile 360x800, Tiếng Việt Unicode & Chống XSS Bảng Xếp hạng] — Tự động Reconnect & Re-join kênh `/hub/contests` khi mạng WebSocket đứt tạm thời [E2E-ENTRY-0065]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 65 |
| 2 | **ID/Mã kiểm thử** | E2E-ENTRY-0065 |
| 3 | **Tên kiểm thử** | Hành trình Nộp bài & Vote [Mobile 360x800, Tiếng Việt Unicode & Chống XSS Bảng Xếp hạng] — Tự động Reconnect & Re-join kênh `/hub/contests` khi mạng WebSocket đứt tạm thời [E2E-ENTRY-0065] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E nộp bài dự thi & bình chọn realtime ở nhánh 'Mobile 360x800, Tiếng Việt Unicode & Chống XSS Bảng Xếp hạng': Tự động Reconnect & Re-join kênh `/hub/contests` khi mạng WebSocket đứt tạm thời. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập nhánh 'Mobile 360x800, Tiếng Việt Unicode & Chống XSS Bảng Xếp hạng' (Mobile 360x800; UTF-8 Vietnamese + HTML/script sanitization).<br>2. Thực hiện kịch bản: Tự động Reconnect & Re-join kênh `/hub/contests` khi mạng WebSocket đứt tạm thời (Ngắt kết nối WebSocket 3s -> kết nối lại -> người khác bấm Vote) trên `/contests` hoặc `/contests/3001` qua Gateway :8000.<br>3. Kiểm tra SQL ContestDb, RedisVoteGuard, Outbox RabbitMQ và SignalR `/hub/contests`. |
| 7 | **Dữ liệu để kiểm thử** | branch='Mobile 360x800, Tiếng Việt Unicode & Chống XSS Bảng Xếp hạng' (Mobile 360x800; UTF-8 Vietnamese + HTML/script sanitization); Ngắt kết nối WebSocket 3s -> kết nối lại -> người khác bấm Vote |
| 8 | **Kết quả mong đợi** | Trên Mobile 360x800 với nội dung tiếng Việt có dấu: modal nộp bài/vote và bảng xếp hạng hiển thị mượt không tràn ngang, escape an toàn mọi chuỗi script và đạt: `realtimeClient.js` tự reconnect, gọi lại `JoinContestChannel(contestId)`, bật `liveVoteFeedActive=true` và tiếp tục nhận số phiếu live. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: ContestsPage/ContestDetailPage -> Gateway (/api/contests, /hub/contests) -> contest-service:5004 (RedisVoteGuard + Outbox contest.vote.casted) -> notification-service:5007 (ContestLiveHub). |

### 66. E2E-ENTRY-0066 — Hành trình Nộp bài & Vote [Chuẩn Toàn Tuyến (UI -> Gateway -> ContestDb -> RedisVoteGuard -> SignalR)] — Khả năng chịu lỗi khi Redis sập lúc bình chọn (`RedisVoteGuard` fallback sang SQL Server) [E2E-ENTRY-0066]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 66 |
| 2 | **ID/Mã kiểm thử** | E2E-ENTRY-0066 |
| 3 | **Tên kiểm thử** | Hành trình Nộp bài & Vote [Chuẩn Toàn Tuyến (UI -> Gateway -> ContestDb -> RedisVoteGuard -> SignalR)] — Khả năng chịu lỗi khi Redis sập lúc bình chọn (`RedisVoteGuard` fallback sang SQL Server) [E2E-ENTRY-0066] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E nộp bài dự thi & bình chọn realtime ở nhánh 'Chuẩn Toàn Tuyến (UI -> Gateway -> ContestDb -> RedisVoteGuard -> SignalR)': Khả năng chịu lỗi khi Redis sập lúc bình chọn (`RedisVoteGuard` fallback sang SQL Server). |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập nhánh 'Chuẩn Toàn Tuyến (UI -> Gateway -> ContestDb -> RedisVoteGuard -> SignalR)' (Chromium 1280x800; ContestDb + Redis + SignalR /hub/contests live).<br>2. Thực hiện kịch bản: Khả năng chịu lỗi khi Redis sập lúc bình chọn (`RedisVoteGuard` fallback sang SQL Server) (Dừng container `jamesthew-redis` -> thực hiện Vote hợp lệ và Vote trùng) trên `/contests` hoặc `/contests/3001` qua Gateway :8000.<br>3. Kiểm tra SQL ContestDb, RedisVoteGuard, Outbox RabbitMQ và SignalR `/hub/contests`. |
| 7 | **Dữ liệu để kiểm thử** | branch='Chuẩn Toàn Tuyến (UI -> Gateway -> ContestDb -> RedisVoteGuard -> SignalR)' (Chromium 1280x800; ContestDb + Redis + SignalR /hub/contests live); Dừng container `jamesthew-redis` -> thực hiện Vote hợp lệ và Vote trùng |
| 8 | **Kết quả mong đợi** | Hệ thống không sập 500; SQL unique constraint vẫn bảo đảm chống vote trùng chính xác 100%. Trạng thái bài dự thi/lượt vote đồng bộ chính xác từ ContestDb qua RabbitMQ sang ContestLiveHub. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: ContestsPage/ContestDetailPage -> Gateway (/api/contests, /hub/contests) -> contest-service:5004 (RedisVoteGuard + Outbox contest.vote.casted) -> notification-service:5007 (ContestLiveHub). |

### 67. E2E-ENTRY-0067 — Hành trình Nộp bài & Vote [Ranh giới Định danh (Guest Email vs Member JWT vs Admin Quản trị)] — Khả năng chịu lỗi khi Redis sập lúc bình chọn (`RedisVoteGuard` fallback sang SQL Server) [E2E-ENTRY-0067]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 67 |
| 2 | **ID/Mã kiểm thử** | E2E-ENTRY-0067 |
| 3 | **Tên kiểm thử** | Hành trình Nộp bài & Vote [Ranh giới Định danh (Guest Email vs Member JWT vs Admin Quản trị)] — Khả năng chịu lỗi khi Redis sập lúc bình chọn (`RedisVoteGuard` fallback sang SQL Server) [E2E-ENTRY-0067] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E nộp bài dự thi & bình chọn realtime ở nhánh 'Ranh giới Định danh (Guest Email vs Member JWT vs Admin Quản trị)': Khả năng chịu lỗi khi Redis sập lúc bình chọn (`RedisVoteGuard` fallback sang SQL Server). |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập nhánh 'Ranh giới Định danh (Guest Email vs Member JWT vs Admin Quản trị)' (Gateway :8000 identity binding & PII protection check).<br>2. Thực hiện kịch bản: Khả năng chịu lỗi khi Redis sập lúc bình chọn (`RedisVoteGuard` fallback sang SQL Server) (Dừng container `jamesthew-redis` -> thực hiện Vote hợp lệ và Vote trùng) trên `/contests` hoặc `/contests/3001` qua Gateway :8000.<br>3. Kiểm tra SQL ContestDb, RedisVoteGuard, Outbox RabbitMQ và SignalR `/hub/contests`. |
| 7 | **Dữ liệu để kiểm thử** | branch='Ranh giới Định danh (Guest Email vs Member JWT vs Admin Quản trị)' (Gateway :8000 identity binding & PII protection check); Dừng container `jamesthew-redis` -> thực hiện Vote hợp lệ và Vote trùng |
| 8 | **Kết quả mong đợi** | Trong kịch bản 'Khả năng chịu lỗi khi Redis sập lúc bình chọn (`RedisVoteGuard` fallback sang SQL Server)': contest-service phân tách chặt chẽ định danh Guest (guestName/guestEmail) với UserId trong JWT và ẩn email cá nhân trên API công khai, bảo đảm: Hệ thống không sập 500; SQL unique constraint vẫn bảo đảm chống vote trùng chính xác 100%. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: ContestsPage/ContestDetailPage -> Gateway (/api/contests, /hub/contests) -> contest-service:5004 (RedisVoteGuard + Outbox contest.vote.casted) -> notification-service:5007 (ContestLiveHub). |

### 68. E2E-ENTRY-0068 — Hành trình Nộp bài & Vote [Chịu lỗi Hạ tầng (RedisVoteGuard Fallback SQL / WebSocket Reconnect)] — Khả năng chịu lỗi khi Redis sập lúc bình chọn (`RedisVoteGuard` fallback sang SQL Server) [E2E-ENTRY-0068]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 68 |
| 2 | **ID/Mã kiểm thử** | E2E-ENTRY-0068 |
| 3 | **Tên kiểm thử** | Hành trình Nộp bài & Vote [Chịu lỗi Hạ tầng (RedisVoteGuard Fallback SQL / WebSocket Reconnect)] — Khả năng chịu lỗi khi Redis sập lúc bình chọn (`RedisVoteGuard` fallback sang SQL Server) [E2E-ENTRY-0068] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E nộp bài dự thi & bình chọn realtime ở nhánh 'Chịu lỗi Hạ tầng (RedisVoteGuard Fallback SQL / WebSocket Reconnect)': Khả năng chịu lỗi khi Redis sập lúc bình chọn (`RedisVoteGuard` fallback sang SQL Server). |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập nhánh 'Chịu lỗi Hạ tầng (RedisVoteGuard Fallback SQL / WebSocket Reconnect)' (Redis transient drop or WebSocket 3s interruption).<br>2. Thực hiện kịch bản: Khả năng chịu lỗi khi Redis sập lúc bình chọn (`RedisVoteGuard` fallback sang SQL Server) (Dừng container `jamesthew-redis` -> thực hiện Vote hợp lệ và Vote trùng) trên `/contests` hoặc `/contests/3001` qua Gateway :8000.<br>3. Kiểm tra SQL ContestDb, RedisVoteGuard, Outbox RabbitMQ và SignalR `/hub/contests`. |
| 7 | **Dữ liệu để kiểm thử** | branch='Chịu lỗi Hạ tầng (RedisVoteGuard Fallback SQL / WebSocket Reconnect)' (Redis transient drop or WebSocket 3s interruption); Dừng container `jamesthew-redis` -> thực hiện Vote hợp lệ và Vote trùng |
| 8 | **Kết quả mong đợi** | Khi Redis hoặc kết nối WebSocket gián đoạn tạm thời trong lúc chạy 'Khả năng chịu lỗi khi Redis sập lúc bình chọn (`RedisVoteGuard` fallback sang SQL Server)': SQL unique constraint và cơ chế auto-reconnect bảo vệ dữ liệu không lỗi 500, hội tụ đúng: Hệ thống không sập 500; SQL unique constraint vẫn bảo đảm chống vote trùng chính xác 100%. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: ContestsPage/ContestDetailPage -> Gateway (/api/contests, /hub/contests) -> contest-service:5004 (RedisVoteGuard + Outbox contest.vote.casted) -> notification-service:5007 (ContestLiveHub). |

### 69. E2E-ENTRY-0069 — Hành trình Nộp bài & Vote [Tương tranh Cao độ & Chống Gian lận Gửi Đúp (Concurrency / Replay)] — Khả năng chịu lỗi khi Redis sập lúc bình chọn (`RedisVoteGuard` fallback sang SQL Server) [E2E-ENTRY-0069]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 69 |
| 2 | **ID/Mã kiểm thử** | E2E-ENTRY-0069 |
| 3 | **Tên kiểm thử** | Hành trình Nộp bài & Vote [Tương tranh Cao độ & Chống Gian lận Gửi Đúp (Concurrency / Replay)] — Khả năng chịu lỗi khi Redis sập lúc bình chọn (`RedisVoteGuard` fallback sang SQL Server) [E2E-ENTRY-0069] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E nộp bài dự thi & bình chọn realtime ở nhánh 'Tương tranh Cao độ & Chống Gian lận Gửi Đúp (Concurrency / Replay)': Khả năng chịu lỗi khi Redis sập lúc bình chọn (`RedisVoteGuard` fallback sang SQL Server). |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập nhánh 'Tương tranh Cao độ & Chống Gian lận Gửi Đúp (Concurrency / Replay)' (Parallel burst requests + rapid UI double-click under 400ms RTT).<br>2. Thực hiện kịch bản: Khả năng chịu lỗi khi Redis sập lúc bình chọn (`RedisVoteGuard` fallback sang SQL Server) (Dừng container `jamesthew-redis` -> thực hiện Vote hợp lệ và Vote trùng) trên `/contests` hoặc `/contests/3001` qua Gateway :8000.<br>3. Kiểm tra SQL ContestDb, RedisVoteGuard, Outbox RabbitMQ và SignalR `/hub/contests`. |
| 7 | **Dữ liệu để kiểm thử** | branch='Tương tranh Cao độ & Chống Gian lận Gửi Đúp (Concurrency / Replay)' (Parallel burst requests + rapid UI double-click under 400ms RTT); Dừng container `jamesthew-redis` -> thực hiện Vote hợp lệ và Vote trùng |
| 8 | **Kết quả mong đợi** | Dưới tải tương tranh song song và bấm đúp trên luồng 'Khả năng chịu lỗi khi Redis sập lúc bình chọn (`RedisVoteGuard` fallback sang SQL Server)': khóa nguyên tử Redis + ràng buộc SQL chặn mọi phiếu/bài trùng lặp, giữ chính xác: Hệ thống không sập 500; SQL unique constraint vẫn bảo đảm chống vote trùng chính xác 100%. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: ContestsPage/ContestDetailPage -> Gateway (/api/contests, /hub/contests) -> contest-service:5004 (RedisVoteGuard + Outbox contest.vote.casted) -> notification-service:5007 (ContestLiveHub). |

### 70. E2E-ENTRY-0070 — Hành trình Nộp bài & Vote [Mobile 360x800, Tiếng Việt Unicode & Chống XSS Bảng Xếp hạng] — Khả năng chịu lỗi khi Redis sập lúc bình chọn (`RedisVoteGuard` fallback sang SQL Server) [E2E-ENTRY-0070]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 70 |
| 2 | **ID/Mã kiểm thử** | E2E-ENTRY-0070 |
| 3 | **Tên kiểm thử** | Hành trình Nộp bài & Vote [Mobile 360x800, Tiếng Việt Unicode & Chống XSS Bảng Xếp hạng] — Khả năng chịu lỗi khi Redis sập lúc bình chọn (`RedisVoteGuard` fallback sang SQL Server) [E2E-ENTRY-0070] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E nộp bài dự thi & bình chọn realtime ở nhánh 'Mobile 360x800, Tiếng Việt Unicode & Chống XSS Bảng Xếp hạng': Khả năng chịu lỗi khi Redis sập lúc bình chọn (`RedisVoteGuard` fallback sang SQL Server). |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập nhánh 'Mobile 360x800, Tiếng Việt Unicode & Chống XSS Bảng Xếp hạng' (Mobile 360x800; UTF-8 Vietnamese + HTML/script sanitization).<br>2. Thực hiện kịch bản: Khả năng chịu lỗi khi Redis sập lúc bình chọn (`RedisVoteGuard` fallback sang SQL Server) (Dừng container `jamesthew-redis` -> thực hiện Vote hợp lệ và Vote trùng) trên `/contests` hoặc `/contests/3001` qua Gateway :8000.<br>3. Kiểm tra SQL ContestDb, RedisVoteGuard, Outbox RabbitMQ và SignalR `/hub/contests`. |
| 7 | **Dữ liệu để kiểm thử** | branch='Mobile 360x800, Tiếng Việt Unicode & Chống XSS Bảng Xếp hạng' (Mobile 360x800; UTF-8 Vietnamese + HTML/script sanitization); Dừng container `jamesthew-redis` -> thực hiện Vote hợp lệ và Vote trùng |
| 8 | **Kết quả mong đợi** | Trên Mobile 360x800 với nội dung tiếng Việt có dấu: modal nộp bài/vote và bảng xếp hạng hiển thị mượt không tràn ngang, escape an toàn mọi chuỗi script và đạt: Hệ thống không sập 500; SQL unique constraint vẫn bảo đảm chống vote trùng chính xác 100%. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: ContestsPage/ContestDetailPage -> Gateway (/api/contests, /hub/contests) -> contest-service:5004 (RedisVoteGuard + Outbox contest.vote.casted) -> notification-service:5007 (ContestLiveHub). |

### 71. E2E-ENTRY-0071 — Hành trình Nộp bài & Vote [Chuẩn Toàn Tuyến (UI -> Gateway -> ContestDb -> RedisVoteGuard -> SignalR)] — Khả năng chịu lỗi khi RabbitMQ chậm/tạm dừng lúc bình chọn: API Vote vẫn trả thành công ngay, sự kiện live phát bù từ Outbox [E2E-ENTRY-0071]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 71 |
| 2 | **ID/Mã kiểm thử** | E2E-ENTRY-0071 |
| 3 | **Tên kiểm thử** | Hành trình Nộp bài & Vote [Chuẩn Toàn Tuyến (UI -> Gateway -> ContestDb -> RedisVoteGuard -> SignalR)] — Khả năng chịu lỗi khi RabbitMQ chậm/tạm dừng lúc bình chọn: API Vote vẫn trả thành công ngay, sự kiện live phát bù từ Outbox [E2E-ENTRY-0071] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E nộp bài dự thi & bình chọn realtime ở nhánh 'Chuẩn Toàn Tuyến (UI -> Gateway -> ContestDb -> RedisVoteGuard -> SignalR)': Khả năng chịu lỗi khi RabbitMQ chậm/tạm dừng lúc bình chọn: API Vote vẫn trả thành công ngay, sự kiện live phát bù từ Outbox. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập nhánh 'Chuẩn Toàn Tuyến (UI -> Gateway -> ContestDb -> RedisVoteGuard -> SignalR)' (Chromium 1280x800; ContestDb + Redis + SignalR /hub/contests live).<br>2. Thực hiện kịch bản: Khả năng chịu lỗi khi RabbitMQ chậm/tạm dừng lúc bình chọn: API Vote vẫn trả thành công ngay, sự kiện live phát bù từ Outbox (Tạm dừng `rabbitmq` 10s -> bấm Vote -> mở lại `rabbitmq`) trên `/contests` hoặc `/contests/3001` qua Gateway :8000.<br>3. Kiểm tra SQL ContestDb, RedisVoteGuard, Outbox RabbitMQ và SignalR `/hub/contests`. |
| 7 | **Dữ liệu để kiểm thử** | branch='Chuẩn Toàn Tuyến (UI -> Gateway -> ContestDb -> RedisVoteGuard -> SignalR)' (Chromium 1280x800; ContestDb + Redis + SignalR /hub/contests live); Tạm dừng `rabbitmq` 10s -> bấm Vote -> mở lại `rabbitmq` |
| 8 | **Kết quả mong đợi** | Người bấm Vote nhận 200 ngay từ `contest-service`; bảng `ContestOutboxMessages` giữ sự kiện an toàn và phát sau khi broker sống lại. Trạng thái bài dự thi/lượt vote đồng bộ chính xác từ ContestDb qua RabbitMQ sang ContestLiveHub. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: ContestsPage/ContestDetailPage -> Gateway (/api/contests, /hub/contests) -> contest-service:5004 (RedisVoteGuard + Outbox contest.vote.casted) -> notification-service:5007 (ContestLiveHub). |

### 72. E2E-ENTRY-0072 — Hành trình Nộp bài & Vote [Ranh giới Định danh (Guest Email vs Member JWT vs Admin Quản trị)] — Khả năng chịu lỗi khi RabbitMQ chậm/tạm dừng lúc bình chọn: API Vote vẫn trả thành công ngay, sự kiện live phát bù từ Outbox [E2E-ENTRY-0072]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 72 |
| 2 | **ID/Mã kiểm thử** | E2E-ENTRY-0072 |
| 3 | **Tên kiểm thử** | Hành trình Nộp bài & Vote [Ranh giới Định danh (Guest Email vs Member JWT vs Admin Quản trị)] — Khả năng chịu lỗi khi RabbitMQ chậm/tạm dừng lúc bình chọn: API Vote vẫn trả thành công ngay, sự kiện live phát bù từ Outbox [E2E-ENTRY-0072] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E nộp bài dự thi & bình chọn realtime ở nhánh 'Ranh giới Định danh (Guest Email vs Member JWT vs Admin Quản trị)': Khả năng chịu lỗi khi RabbitMQ chậm/tạm dừng lúc bình chọn: API Vote vẫn trả thành công ngay, sự kiện live phát bù từ Outbox. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập nhánh 'Ranh giới Định danh (Guest Email vs Member JWT vs Admin Quản trị)' (Gateway :8000 identity binding & PII protection check).<br>2. Thực hiện kịch bản: Khả năng chịu lỗi khi RabbitMQ chậm/tạm dừng lúc bình chọn: API Vote vẫn trả thành công ngay, sự kiện live phát bù từ Outbox (Tạm dừng `rabbitmq` 10s -> bấm Vote -> mở lại `rabbitmq`) trên `/contests` hoặc `/contests/3001` qua Gateway :8000.<br>3. Kiểm tra SQL ContestDb, RedisVoteGuard, Outbox RabbitMQ và SignalR `/hub/contests`. |
| 7 | **Dữ liệu để kiểm thử** | branch='Ranh giới Định danh (Guest Email vs Member JWT vs Admin Quản trị)' (Gateway :8000 identity binding & PII protection check); Tạm dừng `rabbitmq` 10s -> bấm Vote -> mở lại `rabbitmq` |
| 8 | **Kết quả mong đợi** | Trong kịch bản 'Khả năng chịu lỗi khi RabbitMQ chậm/tạm dừng lúc bình chọn: API Vote vẫn trả thành công ngay, sự kiện live phát bù từ Outbox': contest-service phân tách chặt chẽ định danh Guest (guestName/guestEmail) với UserId trong JWT và ẩn email cá nhân trên API công khai, bảo đảm: Người bấm Vote nhận 200 ngay từ `contest-service`; bảng `ContestOutboxMessages` giữ sự kiện an toàn và phát sau khi broker sống lại. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: ContestsPage/ContestDetailPage -> Gateway (/api/contests, /hub/contests) -> contest-service:5004 (RedisVoteGuard + Outbox contest.vote.casted) -> notification-service:5007 (ContestLiveHub). |

### 73. E2E-ENTRY-0073 — Hành trình Nộp bài & Vote [Chịu lỗi Hạ tầng (RedisVoteGuard Fallback SQL / WebSocket Reconnect)] — Khả năng chịu lỗi khi RabbitMQ chậm/tạm dừng lúc bình chọn: API Vote vẫn trả thành công ngay, sự kiện live phát bù từ Outbox [E2E-ENTRY-0073]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 73 |
| 2 | **ID/Mã kiểm thử** | E2E-ENTRY-0073 |
| 3 | **Tên kiểm thử** | Hành trình Nộp bài & Vote [Chịu lỗi Hạ tầng (RedisVoteGuard Fallback SQL / WebSocket Reconnect)] — Khả năng chịu lỗi khi RabbitMQ chậm/tạm dừng lúc bình chọn: API Vote vẫn trả thành công ngay, sự kiện live phát bù từ Outbox [E2E-ENTRY-0073] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E nộp bài dự thi & bình chọn realtime ở nhánh 'Chịu lỗi Hạ tầng (RedisVoteGuard Fallback SQL / WebSocket Reconnect)': Khả năng chịu lỗi khi RabbitMQ chậm/tạm dừng lúc bình chọn: API Vote vẫn trả thành công ngay, sự kiện live phát bù từ Outbox. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập nhánh 'Chịu lỗi Hạ tầng (RedisVoteGuard Fallback SQL / WebSocket Reconnect)' (Redis transient drop or WebSocket 3s interruption).<br>2. Thực hiện kịch bản: Khả năng chịu lỗi khi RabbitMQ chậm/tạm dừng lúc bình chọn: API Vote vẫn trả thành công ngay, sự kiện live phát bù từ Outbox (Tạm dừng `rabbitmq` 10s -> bấm Vote -> mở lại `rabbitmq`) trên `/contests` hoặc `/contests/3001` qua Gateway :8000.<br>3. Kiểm tra SQL ContestDb, RedisVoteGuard, Outbox RabbitMQ và SignalR `/hub/contests`. |
| 7 | **Dữ liệu để kiểm thử** | branch='Chịu lỗi Hạ tầng (RedisVoteGuard Fallback SQL / WebSocket Reconnect)' (Redis transient drop or WebSocket 3s interruption); Tạm dừng `rabbitmq` 10s -> bấm Vote -> mở lại `rabbitmq` |
| 8 | **Kết quả mong đợi** | Khi Redis hoặc kết nối WebSocket gián đoạn tạm thời trong lúc chạy 'Khả năng chịu lỗi khi RabbitMQ chậm/tạm dừng lúc bình chọn: API Vote vẫn trả thành công ngay, sự kiện live phát bù từ Outbox': SQL unique constraint và cơ chế auto-reconnect bảo vệ dữ liệu không lỗi 500, hội tụ đúng: Người bấm Vote nhận 200 ngay từ `contest-service`; bảng `ContestOutboxMessages` giữ sự kiện an toàn và phát sau khi broker sống lại. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: ContestsPage/ContestDetailPage -> Gateway (/api/contests, /hub/contests) -> contest-service:5004 (RedisVoteGuard + Outbox contest.vote.casted) -> notification-service:5007 (ContestLiveHub). |

### 74. E2E-ENTRY-0074 — Hành trình Nộp bài & Vote [Tương tranh Cao độ & Chống Gian lận Gửi Đúp (Concurrency / Replay)] — Khả năng chịu lỗi khi RabbitMQ chậm/tạm dừng lúc bình chọn: API Vote vẫn trả thành công ngay, sự kiện live phát bù từ Outbox [E2E-ENTRY-0074]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 74 |
| 2 | **ID/Mã kiểm thử** | E2E-ENTRY-0074 |
| 3 | **Tên kiểm thử** | Hành trình Nộp bài & Vote [Tương tranh Cao độ & Chống Gian lận Gửi Đúp (Concurrency / Replay)] — Khả năng chịu lỗi khi RabbitMQ chậm/tạm dừng lúc bình chọn: API Vote vẫn trả thành công ngay, sự kiện live phát bù từ Outbox [E2E-ENTRY-0074] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E nộp bài dự thi & bình chọn realtime ở nhánh 'Tương tranh Cao độ & Chống Gian lận Gửi Đúp (Concurrency / Replay)': Khả năng chịu lỗi khi RabbitMQ chậm/tạm dừng lúc bình chọn: API Vote vẫn trả thành công ngay, sự kiện live phát bù từ Outbox. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập nhánh 'Tương tranh Cao độ & Chống Gian lận Gửi Đúp (Concurrency / Replay)' (Parallel burst requests + rapid UI double-click under 400ms RTT).<br>2. Thực hiện kịch bản: Khả năng chịu lỗi khi RabbitMQ chậm/tạm dừng lúc bình chọn: API Vote vẫn trả thành công ngay, sự kiện live phát bù từ Outbox (Tạm dừng `rabbitmq` 10s -> bấm Vote -> mở lại `rabbitmq`) trên `/contests` hoặc `/contests/3001` qua Gateway :8000.<br>3. Kiểm tra SQL ContestDb, RedisVoteGuard, Outbox RabbitMQ và SignalR `/hub/contests`. |
| 7 | **Dữ liệu để kiểm thử** | branch='Tương tranh Cao độ & Chống Gian lận Gửi Đúp (Concurrency / Replay)' (Parallel burst requests + rapid UI double-click under 400ms RTT); Tạm dừng `rabbitmq` 10s -> bấm Vote -> mở lại `rabbitmq` |
| 8 | **Kết quả mong đợi** | Dưới tải tương tranh song song và bấm đúp trên luồng 'Khả năng chịu lỗi khi RabbitMQ chậm/tạm dừng lúc bình chọn: API Vote vẫn trả thành công ngay, sự kiện live phát bù từ Outbox': khóa nguyên tử Redis + ràng buộc SQL chặn mọi phiếu/bài trùng lặp, giữ chính xác: Người bấm Vote nhận 200 ngay từ `contest-service`; bảng `ContestOutboxMessages` giữ sự kiện an toàn và phát sau khi broker sống lại. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: ContestsPage/ContestDetailPage -> Gateway (/api/contests, /hub/contests) -> contest-service:5004 (RedisVoteGuard + Outbox contest.vote.casted) -> notification-service:5007 (ContestLiveHub). |

### 75. E2E-ENTRY-0075 — Hành trình Nộp bài & Vote [Mobile 360x800, Tiếng Việt Unicode & Chống XSS Bảng Xếp hạng] — Khả năng chịu lỗi khi RabbitMQ chậm/tạm dừng lúc bình chọn: API Vote vẫn trả thành công ngay, sự kiện live phát bù từ Outbox [E2E-ENTRY-0075]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 75 |
| 2 | **ID/Mã kiểm thử** | E2E-ENTRY-0075 |
| 3 | **Tên kiểm thử** | Hành trình Nộp bài & Vote [Mobile 360x800, Tiếng Việt Unicode & Chống XSS Bảng Xếp hạng] — Khả năng chịu lỗi khi RabbitMQ chậm/tạm dừng lúc bình chọn: API Vote vẫn trả thành công ngay, sự kiện live phát bù từ Outbox [E2E-ENTRY-0075] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E nộp bài dự thi & bình chọn realtime ở nhánh 'Mobile 360x800, Tiếng Việt Unicode & Chống XSS Bảng Xếp hạng': Khả năng chịu lỗi khi RabbitMQ chậm/tạm dừng lúc bình chọn: API Vote vẫn trả thành công ngay, sự kiện live phát bù từ Outbox. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập nhánh 'Mobile 360x800, Tiếng Việt Unicode & Chống XSS Bảng Xếp hạng' (Mobile 360x800; UTF-8 Vietnamese + HTML/script sanitization).<br>2. Thực hiện kịch bản: Khả năng chịu lỗi khi RabbitMQ chậm/tạm dừng lúc bình chọn: API Vote vẫn trả thành công ngay, sự kiện live phát bù từ Outbox (Tạm dừng `rabbitmq` 10s -> bấm Vote -> mở lại `rabbitmq`) trên `/contests` hoặc `/contests/3001` qua Gateway :8000.<br>3. Kiểm tra SQL ContestDb, RedisVoteGuard, Outbox RabbitMQ và SignalR `/hub/contests`. |
| 7 | **Dữ liệu để kiểm thử** | branch='Mobile 360x800, Tiếng Việt Unicode & Chống XSS Bảng Xếp hạng' (Mobile 360x800; UTF-8 Vietnamese + HTML/script sanitization); Tạm dừng `rabbitmq` 10s -> bấm Vote -> mở lại `rabbitmq` |
| 8 | **Kết quả mong đợi** | Trên Mobile 360x800 với nội dung tiếng Việt có dấu: modal nộp bài/vote và bảng xếp hạng hiển thị mượt không tràn ngang, escape an toàn mọi chuỗi script và đạt: Người bấm Vote nhận 200 ngay từ `contest-service`; bảng `ContestOutboxMessages` giữ sự kiện an toàn và phát sau khi broker sống lại. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: ContestsPage/ContestDetailPage -> Gateway (/api/contests, /hub/contests) -> contest-service:5004 (RedisVoteGuard + Outbox contest.vote.casted) -> notification-service:5007 (ContestLiveHub). |

### 76. E2E-ENTRY-0076 — Hành trình Nộp bài & Vote [Chuẩn Toàn Tuyến (UI -> Gateway -> ContestDb -> RedisVoteGuard -> SignalR)] — Đảo chiều sắp xếp bài dự thi (`GET /api/contests/{id}/community-entries?orderByVotes=true` vs `false`) khớp thứ tự thực tế trong DB [E2E-ENTRY-0076]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 76 |
| 2 | **ID/Mã kiểm thử** | E2E-ENTRY-0076 |
| 3 | **Tên kiểm thử** | Hành trình Nộp bài & Vote [Chuẩn Toàn Tuyến (UI -> Gateway -> ContestDb -> RedisVoteGuard -> SignalR)] — Đảo chiều sắp xếp bài dự thi (`GET /api/contests/{id}/community-entries?orderByVotes=true` vs `false`) khớp thứ tự thực tế trong DB [E2E-ENTRY-0076] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E nộp bài dự thi & bình chọn realtime ở nhánh 'Chuẩn Toàn Tuyến (UI -> Gateway -> ContestDb -> RedisVoteGuard -> SignalR)': Đảo chiều sắp xếp bài dự thi (`GET /api/contests/{id}/community-entries?orderByVotes=true` vs `false`) khớp thứ tự thực tế trong DB. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập nhánh 'Chuẩn Toàn Tuyến (UI -> Gateway -> ContestDb -> RedisVoteGuard -> SignalR)' (Chromium 1280x800; ContestDb + Redis + SignalR /hub/contests live).<br>2. Thực hiện kịch bản: Đảo chiều sắp xếp bài dự thi (`GET /api/contests/{id}/community-entries?orderByVotes=true` vs `false`) khớp thứ tự thực tế trong DB (5 bài dự thi có số vote lần lượt 10, 2, 18, 0, 7) trên `/contests` hoặc `/contests/3001` qua Gateway :8000.<br>3. Kiểm tra SQL ContestDb, RedisVoteGuard, Outbox RabbitMQ và SignalR `/hub/contests`. |
| 7 | **Dữ liệu để kiểm thử** | branch='Chuẩn Toàn Tuyến (UI -> Gateway -> ContestDb -> RedisVoteGuard -> SignalR)' (Chromium 1280x800; ContestDb + Redis + SignalR /hub/contests live); 5 bài dự thi có số vote lần lượt 10, 2, 18, 0, 7 |
| 8 | **Kết quả mong đợi** | Khi `orderByVotes=true`: thứ tự `18, 10, 7, 2, 0`; khi `false`: sắp theo thời gian nộp mới nhất. Trạng thái bài dự thi/lượt vote đồng bộ chính xác từ ContestDb qua RabbitMQ sang ContestLiveHub. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: ContestsPage/ContestDetailPage -> Gateway (/api/contests, /hub/contests) -> contest-service:5004 (RedisVoteGuard + Outbox contest.vote.casted) -> notification-service:5007 (ContestLiveHub). |

### 77. E2E-ENTRY-0077 — Hành trình Nộp bài & Vote [Ranh giới Định danh (Guest Email vs Member JWT vs Admin Quản trị)] — Đảo chiều sắp xếp bài dự thi (`GET /api/contests/{id}/community-entries?orderByVotes=true` vs `false`) khớp thứ tự thực tế trong DB [E2E-ENTRY-0077]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 77 |
| 2 | **ID/Mã kiểm thử** | E2E-ENTRY-0077 |
| 3 | **Tên kiểm thử** | Hành trình Nộp bài & Vote [Ranh giới Định danh (Guest Email vs Member JWT vs Admin Quản trị)] — Đảo chiều sắp xếp bài dự thi (`GET /api/contests/{id}/community-entries?orderByVotes=true` vs `false`) khớp thứ tự thực tế trong DB [E2E-ENTRY-0077] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E nộp bài dự thi & bình chọn realtime ở nhánh 'Ranh giới Định danh (Guest Email vs Member JWT vs Admin Quản trị)': Đảo chiều sắp xếp bài dự thi (`GET /api/contests/{id}/community-entries?orderByVotes=true` vs `false`) khớp thứ tự thực tế trong DB. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập nhánh 'Ranh giới Định danh (Guest Email vs Member JWT vs Admin Quản trị)' (Gateway :8000 identity binding & PII protection check).<br>2. Thực hiện kịch bản: Đảo chiều sắp xếp bài dự thi (`GET /api/contests/{id}/community-entries?orderByVotes=true` vs `false`) khớp thứ tự thực tế trong DB (5 bài dự thi có số vote lần lượt 10, 2, 18, 0, 7) trên `/contests` hoặc `/contests/3001` qua Gateway :8000.<br>3. Kiểm tra SQL ContestDb, RedisVoteGuard, Outbox RabbitMQ và SignalR `/hub/contests`. |
| 7 | **Dữ liệu để kiểm thử** | branch='Ranh giới Định danh (Guest Email vs Member JWT vs Admin Quản trị)' (Gateway :8000 identity binding & PII protection check); 5 bài dự thi có số vote lần lượt 10, 2, 18, 0, 7 |
| 8 | **Kết quả mong đợi** | Trong kịch bản 'Đảo chiều sắp xếp bài dự thi (`GET /api/contests/{id}/community-entries?orderByVotes=true` vs `false`) khớp thứ tự thực tế trong DB': contest-service phân tách chặt chẽ định danh Guest (guestName/guestEmail) với UserId trong JWT và ẩn email cá nhân trên API công khai, bảo đảm: Khi `orderByVotes=true`: thứ tự `18, 10, 7, 2, 0`; khi `false`: sắp theo thời gian nộp mới nhất. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: ContestsPage/ContestDetailPage -> Gateway (/api/contests, /hub/contests) -> contest-service:5004 (RedisVoteGuard + Outbox contest.vote.casted) -> notification-service:5007 (ContestLiveHub). |

### 78. E2E-ENTRY-0078 — Hành trình Nộp bài & Vote [Chịu lỗi Hạ tầng (RedisVoteGuard Fallback SQL / WebSocket Reconnect)] — Đảo chiều sắp xếp bài dự thi (`GET /api/contests/{id}/community-entries?orderByVotes=true` vs `false`) khớp thứ tự thực tế trong DB [E2E-ENTRY-0078]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 78 |
| 2 | **ID/Mã kiểm thử** | E2E-ENTRY-0078 |
| 3 | **Tên kiểm thử** | Hành trình Nộp bài & Vote [Chịu lỗi Hạ tầng (RedisVoteGuard Fallback SQL / WebSocket Reconnect)] — Đảo chiều sắp xếp bài dự thi (`GET /api/contests/{id}/community-entries?orderByVotes=true` vs `false`) khớp thứ tự thực tế trong DB [E2E-ENTRY-0078] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E nộp bài dự thi & bình chọn realtime ở nhánh 'Chịu lỗi Hạ tầng (RedisVoteGuard Fallback SQL / WebSocket Reconnect)': Đảo chiều sắp xếp bài dự thi (`GET /api/contests/{id}/community-entries?orderByVotes=true` vs `false`) khớp thứ tự thực tế trong DB. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập nhánh 'Chịu lỗi Hạ tầng (RedisVoteGuard Fallback SQL / WebSocket Reconnect)' (Redis transient drop or WebSocket 3s interruption).<br>2. Thực hiện kịch bản: Đảo chiều sắp xếp bài dự thi (`GET /api/contests/{id}/community-entries?orderByVotes=true` vs `false`) khớp thứ tự thực tế trong DB (5 bài dự thi có số vote lần lượt 10, 2, 18, 0, 7) trên `/contests` hoặc `/contests/3001` qua Gateway :8000.<br>3. Kiểm tra SQL ContestDb, RedisVoteGuard, Outbox RabbitMQ và SignalR `/hub/contests`. |
| 7 | **Dữ liệu để kiểm thử** | branch='Chịu lỗi Hạ tầng (RedisVoteGuard Fallback SQL / WebSocket Reconnect)' (Redis transient drop or WebSocket 3s interruption); 5 bài dự thi có số vote lần lượt 10, 2, 18, 0, 7 |
| 8 | **Kết quả mong đợi** | Khi Redis hoặc kết nối WebSocket gián đoạn tạm thời trong lúc chạy 'Đảo chiều sắp xếp bài dự thi (`GET /api/contests/{id}/community-entries?orderByVotes=true` vs `false`) khớp thứ tự thực tế trong DB': SQL unique constraint và cơ chế auto-reconnect bảo vệ dữ liệu không lỗi 500, hội tụ đúng: Khi `orderByVotes=true`: thứ tự `18, 10, 7, 2, 0`; khi `false`: sắp theo thời gian nộp mới nhất. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: ContestsPage/ContestDetailPage -> Gateway (/api/contests, /hub/contests) -> contest-service:5004 (RedisVoteGuard + Outbox contest.vote.casted) -> notification-service:5007 (ContestLiveHub). |

### 79. E2E-ENTRY-0079 — Hành trình Nộp bài & Vote [Tương tranh Cao độ & Chống Gian lận Gửi Đúp (Concurrency / Replay)] — Đảo chiều sắp xếp bài dự thi (`GET /api/contests/{id}/community-entries?orderByVotes=true` vs `false`) khớp thứ tự thực tế trong DB [E2E-ENTRY-0079]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 79 |
| 2 | **ID/Mã kiểm thử** | E2E-ENTRY-0079 |
| 3 | **Tên kiểm thử** | Hành trình Nộp bài & Vote [Tương tranh Cao độ & Chống Gian lận Gửi Đúp (Concurrency / Replay)] — Đảo chiều sắp xếp bài dự thi (`GET /api/contests/{id}/community-entries?orderByVotes=true` vs `false`) khớp thứ tự thực tế trong DB [E2E-ENTRY-0079] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E nộp bài dự thi & bình chọn realtime ở nhánh 'Tương tranh Cao độ & Chống Gian lận Gửi Đúp (Concurrency / Replay)': Đảo chiều sắp xếp bài dự thi (`GET /api/contests/{id}/community-entries?orderByVotes=true` vs `false`) khớp thứ tự thực tế trong DB. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập nhánh 'Tương tranh Cao độ & Chống Gian lận Gửi Đúp (Concurrency / Replay)' (Parallel burst requests + rapid UI double-click under 400ms RTT).<br>2. Thực hiện kịch bản: Đảo chiều sắp xếp bài dự thi (`GET /api/contests/{id}/community-entries?orderByVotes=true` vs `false`) khớp thứ tự thực tế trong DB (5 bài dự thi có số vote lần lượt 10, 2, 18, 0, 7) trên `/contests` hoặc `/contests/3001` qua Gateway :8000.<br>3. Kiểm tra SQL ContestDb, RedisVoteGuard, Outbox RabbitMQ và SignalR `/hub/contests`. |
| 7 | **Dữ liệu để kiểm thử** | branch='Tương tranh Cao độ & Chống Gian lận Gửi Đúp (Concurrency / Replay)' (Parallel burst requests + rapid UI double-click under 400ms RTT); 5 bài dự thi có số vote lần lượt 10, 2, 18, 0, 7 |
| 8 | **Kết quả mong đợi** | Dưới tải tương tranh song song và bấm đúp trên luồng 'Đảo chiều sắp xếp bài dự thi (`GET /api/contests/{id}/community-entries?orderByVotes=true` vs `false`) khớp thứ tự thực tế trong DB': khóa nguyên tử Redis + ràng buộc SQL chặn mọi phiếu/bài trùng lặp, giữ chính xác: Khi `orderByVotes=true`: thứ tự `18, 10, 7, 2, 0`; khi `false`: sắp theo thời gian nộp mới nhất. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: ContestsPage/ContestDetailPage -> Gateway (/api/contests, /hub/contests) -> contest-service:5004 (RedisVoteGuard + Outbox contest.vote.casted) -> notification-service:5007 (ContestLiveHub). |

### 80. E2E-ENTRY-0080 — Hành trình Nộp bài & Vote [Mobile 360x800, Tiếng Việt Unicode & Chống XSS Bảng Xếp hạng] — Đảo chiều sắp xếp bài dự thi (`GET /api/contests/{id}/community-entries?orderByVotes=true` vs `false`) khớp thứ tự thực tế trong DB [E2E-ENTRY-0080]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 80 |
| 2 | **ID/Mã kiểm thử** | E2E-ENTRY-0080 |
| 3 | **Tên kiểm thử** | Hành trình Nộp bài & Vote [Mobile 360x800, Tiếng Việt Unicode & Chống XSS Bảng Xếp hạng] — Đảo chiều sắp xếp bài dự thi (`GET /api/contests/{id}/community-entries?orderByVotes=true` vs `false`) khớp thứ tự thực tế trong DB [E2E-ENTRY-0080] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E nộp bài dự thi & bình chọn realtime ở nhánh 'Mobile 360x800, Tiếng Việt Unicode & Chống XSS Bảng Xếp hạng': Đảo chiều sắp xếp bài dự thi (`GET /api/contests/{id}/community-entries?orderByVotes=true` vs `false`) khớp thứ tự thực tế trong DB. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập nhánh 'Mobile 360x800, Tiếng Việt Unicode & Chống XSS Bảng Xếp hạng' (Mobile 360x800; UTF-8 Vietnamese + HTML/script sanitization).<br>2. Thực hiện kịch bản: Đảo chiều sắp xếp bài dự thi (`GET /api/contests/{id}/community-entries?orderByVotes=true` vs `false`) khớp thứ tự thực tế trong DB (5 bài dự thi có số vote lần lượt 10, 2, 18, 0, 7) trên `/contests` hoặc `/contests/3001` qua Gateway :8000.<br>3. Kiểm tra SQL ContestDb, RedisVoteGuard, Outbox RabbitMQ và SignalR `/hub/contests`. |
| 7 | **Dữ liệu để kiểm thử** | branch='Mobile 360x800, Tiếng Việt Unicode & Chống XSS Bảng Xếp hạng' (Mobile 360x800; UTF-8 Vietnamese + HTML/script sanitization); 5 bài dự thi có số vote lần lượt 10, 2, 18, 0, 7 |
| 8 | **Kết quả mong đợi** | Trên Mobile 360x800 với nội dung tiếng Việt có dấu: modal nộp bài/vote và bảng xếp hạng hiển thị mượt không tràn ngang, escape an toàn mọi chuỗi script và đạt: Khi `orderByVotes=true`: thứ tự `18, 10, 7, 2, 0`; khi `false`: sắp theo thời gian nộp mới nhất. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: ContestsPage/ContestDetailPage -> Gateway (/api/contests, /hub/contests) -> contest-service:5004 (RedisVoteGuard + Outbox contest.vote.casted) -> notification-service:5007 (ContestLiveHub). |

### 81. E2E-ENTRY-0081 — Hành trình Nộp bài & Vote [Chuẩn Toàn Tuyến (UI -> Gateway -> ContestDb -> RedisVoteGuard -> SignalR)] — Đồng bộ số liệu thống kê cuộc thi (`GET /api/contests/summary` & Admin Overview) sau khi thêm cuộc thi và nộp bài mới [E2E-ENTRY-0081]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 81 |
| 2 | **ID/Mã kiểm thử** | E2E-ENTRY-0081 |
| 3 | **Tên kiểm thử** | Hành trình Nộp bài & Vote [Chuẩn Toàn Tuyến (UI -> Gateway -> ContestDb -> RedisVoteGuard -> SignalR)] — Đồng bộ số liệu thống kê cuộc thi (`GET /api/contests/summary` & Admin Overview) sau khi thêm cuộc thi và nộp bài mới [E2E-ENTRY-0081] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E nộp bài dự thi & bình chọn realtime ở nhánh 'Chuẩn Toàn Tuyến (UI -> Gateway -> ContestDb -> RedisVoteGuard -> SignalR)': Đồng bộ số liệu thống kê cuộc thi (`GET /api/contests/summary` & Admin Overview) sau khi thêm cuộc thi và nộp bài mới. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập nhánh 'Chuẩn Toàn Tuyến (UI -> Gateway -> ContestDb -> RedisVoteGuard -> SignalR)' (Chromium 1280x800; ContestDb + Redis + SignalR /hub/contests live).<br>2. Thực hiện kịch bản: Đồng bộ số liệu thống kê cuộc thi (`GET /api/contests/summary` & Admin Overview) sau khi thêm cuộc thi và nộp bài mới (Tạo 1 contest mới + nộp 2 bài dự thi) trên `/contests` hoặc `/contests/3001` qua Gateway :8000.<br>3. Kiểm tra SQL ContestDb, RedisVoteGuard, Outbox RabbitMQ và SignalR `/hub/contests`. |
| 7 | **Dữ liệu để kiểm thử** | branch='Chuẩn Toàn Tuyến (UI -> Gateway -> ContestDb -> RedisVoteGuard -> SignalR)' (Chromium 1280x800; ContestDb + Redis + SignalR /hub/contests live); Tạo 1 contest mới + nộp 2 bài dự thi |
| 8 | **Kết quả mong đợi** | `TotalContests`, `ActiveContests` và `TotalSubmissions` tăng khớp tuyệt đối trên cả API summary lẫn `/admin?tab=overview`. Trạng thái bài dự thi/lượt vote đồng bộ chính xác từ ContestDb qua RabbitMQ sang ContestLiveHub. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: ContestsPage/ContestDetailPage -> Gateway (/api/contests, /hub/contests) -> contest-service:5004 (RedisVoteGuard + Outbox contest.vote.casted) -> notification-service:5007 (ContestLiveHub). |

### 82. E2E-ENTRY-0082 — Hành trình Nộp bài & Vote [Ranh giới Định danh (Guest Email vs Member JWT vs Admin Quản trị)] — Đồng bộ số liệu thống kê cuộc thi (`GET /api/contests/summary` & Admin Overview) sau khi thêm cuộc thi và nộp bài mới [E2E-ENTRY-0082]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 82 |
| 2 | **ID/Mã kiểm thử** | E2E-ENTRY-0082 |
| 3 | **Tên kiểm thử** | Hành trình Nộp bài & Vote [Ranh giới Định danh (Guest Email vs Member JWT vs Admin Quản trị)] — Đồng bộ số liệu thống kê cuộc thi (`GET /api/contests/summary` & Admin Overview) sau khi thêm cuộc thi và nộp bài mới [E2E-ENTRY-0082] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E nộp bài dự thi & bình chọn realtime ở nhánh 'Ranh giới Định danh (Guest Email vs Member JWT vs Admin Quản trị)': Đồng bộ số liệu thống kê cuộc thi (`GET /api/contests/summary` & Admin Overview) sau khi thêm cuộc thi và nộp bài mới. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập nhánh 'Ranh giới Định danh (Guest Email vs Member JWT vs Admin Quản trị)' (Gateway :8000 identity binding & PII protection check).<br>2. Thực hiện kịch bản: Đồng bộ số liệu thống kê cuộc thi (`GET /api/contests/summary` & Admin Overview) sau khi thêm cuộc thi và nộp bài mới (Tạo 1 contest mới + nộp 2 bài dự thi) trên `/contests` hoặc `/contests/3001` qua Gateway :8000.<br>3. Kiểm tra SQL ContestDb, RedisVoteGuard, Outbox RabbitMQ và SignalR `/hub/contests`. |
| 7 | **Dữ liệu để kiểm thử** | branch='Ranh giới Định danh (Guest Email vs Member JWT vs Admin Quản trị)' (Gateway :8000 identity binding & PII protection check); Tạo 1 contest mới + nộp 2 bài dự thi |
| 8 | **Kết quả mong đợi** | Trong kịch bản 'Đồng bộ số liệu thống kê cuộc thi (`GET /api/contests/summary` & Admin Overview) sau khi thêm cuộc thi và nộp bài mới': contest-service phân tách chặt chẽ định danh Guest (guestName/guestEmail) với UserId trong JWT và ẩn email cá nhân trên API công khai, bảo đảm: `TotalContests`, `ActiveContests` và `TotalSubmissions` tăng khớp tuyệt đối trên cả API summary lẫn `/admin?tab=overview`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: ContestsPage/ContestDetailPage -> Gateway (/api/contests, /hub/contests) -> contest-service:5004 (RedisVoteGuard + Outbox contest.vote.casted) -> notification-service:5007 (ContestLiveHub). |

### 83. E2E-ENTRY-0083 — Hành trình Nộp bài & Vote [Chịu lỗi Hạ tầng (RedisVoteGuard Fallback SQL / WebSocket Reconnect)] — Đồng bộ số liệu thống kê cuộc thi (`GET /api/contests/summary` & Admin Overview) sau khi thêm cuộc thi và nộp bài mới [E2E-ENTRY-0083]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 83 |
| 2 | **ID/Mã kiểm thử** | E2E-ENTRY-0083 |
| 3 | **Tên kiểm thử** | Hành trình Nộp bài & Vote [Chịu lỗi Hạ tầng (RedisVoteGuard Fallback SQL / WebSocket Reconnect)] — Đồng bộ số liệu thống kê cuộc thi (`GET /api/contests/summary` & Admin Overview) sau khi thêm cuộc thi và nộp bài mới [E2E-ENTRY-0083] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E nộp bài dự thi & bình chọn realtime ở nhánh 'Chịu lỗi Hạ tầng (RedisVoteGuard Fallback SQL / WebSocket Reconnect)': Đồng bộ số liệu thống kê cuộc thi (`GET /api/contests/summary` & Admin Overview) sau khi thêm cuộc thi và nộp bài mới. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập nhánh 'Chịu lỗi Hạ tầng (RedisVoteGuard Fallback SQL / WebSocket Reconnect)' (Redis transient drop or WebSocket 3s interruption).<br>2. Thực hiện kịch bản: Đồng bộ số liệu thống kê cuộc thi (`GET /api/contests/summary` & Admin Overview) sau khi thêm cuộc thi và nộp bài mới (Tạo 1 contest mới + nộp 2 bài dự thi) trên `/contests` hoặc `/contests/3001` qua Gateway :8000.<br>3. Kiểm tra SQL ContestDb, RedisVoteGuard, Outbox RabbitMQ và SignalR `/hub/contests`. |
| 7 | **Dữ liệu để kiểm thử** | branch='Chịu lỗi Hạ tầng (RedisVoteGuard Fallback SQL / WebSocket Reconnect)' (Redis transient drop or WebSocket 3s interruption); Tạo 1 contest mới + nộp 2 bài dự thi |
| 8 | **Kết quả mong đợi** | Khi Redis hoặc kết nối WebSocket gián đoạn tạm thời trong lúc chạy 'Đồng bộ số liệu thống kê cuộc thi (`GET /api/contests/summary` & Admin Overview) sau khi thêm cuộc thi và nộp bài mới': SQL unique constraint và cơ chế auto-reconnect bảo vệ dữ liệu không lỗi 500, hội tụ đúng: `TotalContests`, `ActiveContests` và `TotalSubmissions` tăng khớp tuyệt đối trên cả API summary lẫn `/admin?tab=overview`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: ContestsPage/ContestDetailPage -> Gateway (/api/contests, /hub/contests) -> contest-service:5004 (RedisVoteGuard + Outbox contest.vote.casted) -> notification-service:5007 (ContestLiveHub). |

### 84. E2E-ENTRY-0084 — Hành trình Nộp bài & Vote [Tương tranh Cao độ & Chống Gian lận Gửi Đúp (Concurrency / Replay)] — Đồng bộ số liệu thống kê cuộc thi (`GET /api/contests/summary` & Admin Overview) sau khi thêm cuộc thi và nộp bài mới [E2E-ENTRY-0084]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 84 |
| 2 | **ID/Mã kiểm thử** | E2E-ENTRY-0084 |
| 3 | **Tên kiểm thử** | Hành trình Nộp bài & Vote [Tương tranh Cao độ & Chống Gian lận Gửi Đúp (Concurrency / Replay)] — Đồng bộ số liệu thống kê cuộc thi (`GET /api/contests/summary` & Admin Overview) sau khi thêm cuộc thi và nộp bài mới [E2E-ENTRY-0084] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E nộp bài dự thi & bình chọn realtime ở nhánh 'Tương tranh Cao độ & Chống Gian lận Gửi Đúp (Concurrency / Replay)': Đồng bộ số liệu thống kê cuộc thi (`GET /api/contests/summary` & Admin Overview) sau khi thêm cuộc thi và nộp bài mới. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập nhánh 'Tương tranh Cao độ & Chống Gian lận Gửi Đúp (Concurrency / Replay)' (Parallel burst requests + rapid UI double-click under 400ms RTT).<br>2. Thực hiện kịch bản: Đồng bộ số liệu thống kê cuộc thi (`GET /api/contests/summary` & Admin Overview) sau khi thêm cuộc thi và nộp bài mới (Tạo 1 contest mới + nộp 2 bài dự thi) trên `/contests` hoặc `/contests/3001` qua Gateway :8000.<br>3. Kiểm tra SQL ContestDb, RedisVoteGuard, Outbox RabbitMQ và SignalR `/hub/contests`. |
| 7 | **Dữ liệu để kiểm thử** | branch='Tương tranh Cao độ & Chống Gian lận Gửi Đúp (Concurrency / Replay)' (Parallel burst requests + rapid UI double-click under 400ms RTT); Tạo 1 contest mới + nộp 2 bài dự thi |
| 8 | **Kết quả mong đợi** | Dưới tải tương tranh song song và bấm đúp trên luồng 'Đồng bộ số liệu thống kê cuộc thi (`GET /api/contests/summary` & Admin Overview) sau khi thêm cuộc thi và nộp bài mới': khóa nguyên tử Redis + ràng buộc SQL chặn mọi phiếu/bài trùng lặp, giữ chính xác: `TotalContests`, `ActiveContests` và `TotalSubmissions` tăng khớp tuyệt đối trên cả API summary lẫn `/admin?tab=overview`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: ContestsPage/ContestDetailPage -> Gateway (/api/contests, /hub/contests) -> contest-service:5004 (RedisVoteGuard + Outbox contest.vote.casted) -> notification-service:5007 (ContestLiveHub). |

### 85. E2E-ENTRY-0085 — Hành trình Nộp bài & Vote [Mobile 360x800, Tiếng Việt Unicode & Chống XSS Bảng Xếp hạng] — Đồng bộ số liệu thống kê cuộc thi (`GET /api/contests/summary` & Admin Overview) sau khi thêm cuộc thi và nộp bài mới [E2E-ENTRY-0085]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 85 |
| 2 | **ID/Mã kiểm thử** | E2E-ENTRY-0085 |
| 3 | **Tên kiểm thử** | Hành trình Nộp bài & Vote [Mobile 360x800, Tiếng Việt Unicode & Chống XSS Bảng Xếp hạng] — Đồng bộ số liệu thống kê cuộc thi (`GET /api/contests/summary` & Admin Overview) sau khi thêm cuộc thi và nộp bài mới [E2E-ENTRY-0085] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E nộp bài dự thi & bình chọn realtime ở nhánh 'Mobile 360x800, Tiếng Việt Unicode & Chống XSS Bảng Xếp hạng': Đồng bộ số liệu thống kê cuộc thi (`GET /api/contests/summary` & Admin Overview) sau khi thêm cuộc thi và nộp bài mới. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập nhánh 'Mobile 360x800, Tiếng Việt Unicode & Chống XSS Bảng Xếp hạng' (Mobile 360x800; UTF-8 Vietnamese + HTML/script sanitization).<br>2. Thực hiện kịch bản: Đồng bộ số liệu thống kê cuộc thi (`GET /api/contests/summary` & Admin Overview) sau khi thêm cuộc thi và nộp bài mới (Tạo 1 contest mới + nộp 2 bài dự thi) trên `/contests` hoặc `/contests/3001` qua Gateway :8000.<br>3. Kiểm tra SQL ContestDb, RedisVoteGuard, Outbox RabbitMQ và SignalR `/hub/contests`. |
| 7 | **Dữ liệu để kiểm thử** | branch='Mobile 360x800, Tiếng Việt Unicode & Chống XSS Bảng Xếp hạng' (Mobile 360x800; UTF-8 Vietnamese + HTML/script sanitization); Tạo 1 contest mới + nộp 2 bài dự thi |
| 8 | **Kết quả mong đợi** | Trên Mobile 360x800 với nội dung tiếng Việt có dấu: modal nộp bài/vote và bảng xếp hạng hiển thị mượt không tràn ngang, escape an toàn mọi chuỗi script và đạt: `TotalContests`, `ActiveContests` và `TotalSubmissions` tăng khớp tuyệt đối trên cả API summary lẫn `/admin?tab=overview`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: ContestsPage/ContestDetailPage -> Gateway (/api/contests, /hub/contests) -> contest-service:5004 (RedisVoteGuard + Outbox contest.vote.casted) -> notification-service:5007 (ContestLiveHub). |

### 86. E2E-ENTRY-0086 — Hành trình Nộp bài & Vote [Chuẩn Toàn Tuyến (UI -> Gateway -> ContestDb -> RedisVoteGuard -> SignalR)] — Deep-link `/contests?id=3001` từ thông báo đẩy / trang chủ mở thẳng modal nộp bài cho cuộc thi đang mở [E2E-ENTRY-0086]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 86 |
| 2 | **ID/Mã kiểm thử** | E2E-ENTRY-0086 |
| 3 | **Tên kiểm thử** | Hành trình Nộp bài & Vote [Chuẩn Toàn Tuyến (UI -> Gateway -> ContestDb -> RedisVoteGuard -> SignalR)] — Deep-link `/contests?id=3001` từ thông báo đẩy / trang chủ mở thẳng modal nộp bài cho cuộc thi đang mở [E2E-ENTRY-0086] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E nộp bài dự thi & bình chọn realtime ở nhánh 'Chuẩn Toàn Tuyến (UI -> Gateway -> ContestDb -> RedisVoteGuard -> SignalR)': Deep-link `/contests?id=3001` từ thông báo đẩy / trang chủ mở thẳng modal nộp bài cho cuộc thi đang mở. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập nhánh 'Chuẩn Toàn Tuyến (UI -> Gateway -> ContestDb -> RedisVoteGuard -> SignalR)' (Chromium 1280x800; ContestDb + Redis + SignalR /hub/contests live).<br>2. Thực hiện kịch bản: Deep-link `/contests?id=3001` từ thông báo đẩy / trang chủ mở thẳng modal nộp bài cho cuộc thi đang mở (Click thông báo `'New contest'` dẫn tới `/contests/3001` hoặc `/contests?id=3001`) trên `/contests` hoặc `/contests/3001` qua Gateway :8000.<br>3. Kiểm tra SQL ContestDb, RedisVoteGuard, Outbox RabbitMQ và SignalR `/hub/contests`. |
| 7 | **Dữ liệu để kiểm thử** | branch='Chuẩn Toàn Tuyến (UI -> Gateway -> ContestDb -> RedisVoteGuard -> SignalR)' (Chromium 1280x800; ContestDb + Redis + SignalR /hub/contests live); Click thông báo `'New contest'` dẫn tới `/contests/3001` hoặc `/contests?id=3001` |
| 8 | **Kết quả mong đợi** | Điều hướng mượt qua React Router và tải đúng dữ liệu cuộc thi 3001 từ `contest-service`. Trạng thái bài dự thi/lượt vote đồng bộ chính xác từ ContestDb qua RabbitMQ sang ContestLiveHub. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: ContestsPage/ContestDetailPage -> Gateway (/api/contests, /hub/contests) -> contest-service:5004 (RedisVoteGuard + Outbox contest.vote.casted) -> notification-service:5007 (ContestLiveHub). |

### 87. E2E-ENTRY-0087 — Hành trình Nộp bài & Vote [Ranh giới Định danh (Guest Email vs Member JWT vs Admin Quản trị)] — Deep-link `/contests?id=3001` từ thông báo đẩy / trang chủ mở thẳng modal nộp bài cho cuộc thi đang mở [E2E-ENTRY-0087]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 87 |
| 2 | **ID/Mã kiểm thử** | E2E-ENTRY-0087 |
| 3 | **Tên kiểm thử** | Hành trình Nộp bài & Vote [Ranh giới Định danh (Guest Email vs Member JWT vs Admin Quản trị)] — Deep-link `/contests?id=3001` từ thông báo đẩy / trang chủ mở thẳng modal nộp bài cho cuộc thi đang mở [E2E-ENTRY-0087] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E nộp bài dự thi & bình chọn realtime ở nhánh 'Ranh giới Định danh (Guest Email vs Member JWT vs Admin Quản trị)': Deep-link `/contests?id=3001` từ thông báo đẩy / trang chủ mở thẳng modal nộp bài cho cuộc thi đang mở. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập nhánh 'Ranh giới Định danh (Guest Email vs Member JWT vs Admin Quản trị)' (Gateway :8000 identity binding & PII protection check).<br>2. Thực hiện kịch bản: Deep-link `/contests?id=3001` từ thông báo đẩy / trang chủ mở thẳng modal nộp bài cho cuộc thi đang mở (Click thông báo `'New contest'` dẫn tới `/contests/3001` hoặc `/contests?id=3001`) trên `/contests` hoặc `/contests/3001` qua Gateway :8000.<br>3. Kiểm tra SQL ContestDb, RedisVoteGuard, Outbox RabbitMQ và SignalR `/hub/contests`. |
| 7 | **Dữ liệu để kiểm thử** | branch='Ranh giới Định danh (Guest Email vs Member JWT vs Admin Quản trị)' (Gateway :8000 identity binding & PII protection check); Click thông báo `'New contest'` dẫn tới `/contests/3001` hoặc `/contests?id=3001` |
| 8 | **Kết quả mong đợi** | Trong kịch bản 'Deep-link `/contests?id=3001` từ thông báo đẩy / trang chủ mở thẳng modal nộp bài cho cuộc thi đang mở': contest-service phân tách chặt chẽ định danh Guest (guestName/guestEmail) với UserId trong JWT và ẩn email cá nhân trên API công khai, bảo đảm: Điều hướng mượt qua React Router và tải đúng dữ liệu cuộc thi 3001 từ `contest-service`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: ContestsPage/ContestDetailPage -> Gateway (/api/contests, /hub/contests) -> contest-service:5004 (RedisVoteGuard + Outbox contest.vote.casted) -> notification-service:5007 (ContestLiveHub). |

### 88. E2E-ENTRY-0088 — Hành trình Nộp bài & Vote [Chịu lỗi Hạ tầng (RedisVoteGuard Fallback SQL / WebSocket Reconnect)] — Deep-link `/contests?id=3001` từ thông báo đẩy / trang chủ mở thẳng modal nộp bài cho cuộc thi đang mở [E2E-ENTRY-0088]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 88 |
| 2 | **ID/Mã kiểm thử** | E2E-ENTRY-0088 |
| 3 | **Tên kiểm thử** | Hành trình Nộp bài & Vote [Chịu lỗi Hạ tầng (RedisVoteGuard Fallback SQL / WebSocket Reconnect)] — Deep-link `/contests?id=3001` từ thông báo đẩy / trang chủ mở thẳng modal nộp bài cho cuộc thi đang mở [E2E-ENTRY-0088] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E nộp bài dự thi & bình chọn realtime ở nhánh 'Chịu lỗi Hạ tầng (RedisVoteGuard Fallback SQL / WebSocket Reconnect)': Deep-link `/contests?id=3001` từ thông báo đẩy / trang chủ mở thẳng modal nộp bài cho cuộc thi đang mở. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập nhánh 'Chịu lỗi Hạ tầng (RedisVoteGuard Fallback SQL / WebSocket Reconnect)' (Redis transient drop or WebSocket 3s interruption).<br>2. Thực hiện kịch bản: Deep-link `/contests?id=3001` từ thông báo đẩy / trang chủ mở thẳng modal nộp bài cho cuộc thi đang mở (Click thông báo `'New contest'` dẫn tới `/contests/3001` hoặc `/contests?id=3001`) trên `/contests` hoặc `/contests/3001` qua Gateway :8000.<br>3. Kiểm tra SQL ContestDb, RedisVoteGuard, Outbox RabbitMQ và SignalR `/hub/contests`. |
| 7 | **Dữ liệu để kiểm thử** | branch='Chịu lỗi Hạ tầng (RedisVoteGuard Fallback SQL / WebSocket Reconnect)' (Redis transient drop or WebSocket 3s interruption); Click thông báo `'New contest'` dẫn tới `/contests/3001` hoặc `/contests?id=3001` |
| 8 | **Kết quả mong đợi** | Khi Redis hoặc kết nối WebSocket gián đoạn tạm thời trong lúc chạy 'Deep-link `/contests?id=3001` từ thông báo đẩy / trang chủ mở thẳng modal nộp bài cho cuộc thi đang mở': SQL unique constraint và cơ chế auto-reconnect bảo vệ dữ liệu không lỗi 500, hội tụ đúng: Điều hướng mượt qua React Router và tải đúng dữ liệu cuộc thi 3001 từ `contest-service`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: ContestsPage/ContestDetailPage -> Gateway (/api/contests, /hub/contests) -> contest-service:5004 (RedisVoteGuard + Outbox contest.vote.casted) -> notification-service:5007 (ContestLiveHub). |

### 89. E2E-ENTRY-0089 — Hành trình Nộp bài & Vote [Tương tranh Cao độ & Chống Gian lận Gửi Đúp (Concurrency / Replay)] — Deep-link `/contests?id=3001` từ thông báo đẩy / trang chủ mở thẳng modal nộp bài cho cuộc thi đang mở [E2E-ENTRY-0089]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 89 |
| 2 | **ID/Mã kiểm thử** | E2E-ENTRY-0089 |
| 3 | **Tên kiểm thử** | Hành trình Nộp bài & Vote [Tương tranh Cao độ & Chống Gian lận Gửi Đúp (Concurrency / Replay)] — Deep-link `/contests?id=3001` từ thông báo đẩy / trang chủ mở thẳng modal nộp bài cho cuộc thi đang mở [E2E-ENTRY-0089] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E nộp bài dự thi & bình chọn realtime ở nhánh 'Tương tranh Cao độ & Chống Gian lận Gửi Đúp (Concurrency / Replay)': Deep-link `/contests?id=3001` từ thông báo đẩy / trang chủ mở thẳng modal nộp bài cho cuộc thi đang mở. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập nhánh 'Tương tranh Cao độ & Chống Gian lận Gửi Đúp (Concurrency / Replay)' (Parallel burst requests + rapid UI double-click under 400ms RTT).<br>2. Thực hiện kịch bản: Deep-link `/contests?id=3001` từ thông báo đẩy / trang chủ mở thẳng modal nộp bài cho cuộc thi đang mở (Click thông báo `'New contest'` dẫn tới `/contests/3001` hoặc `/contests?id=3001`) trên `/contests` hoặc `/contests/3001` qua Gateway :8000.<br>3. Kiểm tra SQL ContestDb, RedisVoteGuard, Outbox RabbitMQ và SignalR `/hub/contests`. |
| 7 | **Dữ liệu để kiểm thử** | branch='Tương tranh Cao độ & Chống Gian lận Gửi Đúp (Concurrency / Replay)' (Parallel burst requests + rapid UI double-click under 400ms RTT); Click thông báo `'New contest'` dẫn tới `/contests/3001` hoặc `/contests?id=3001` |
| 8 | **Kết quả mong đợi** | Dưới tải tương tranh song song và bấm đúp trên luồng 'Deep-link `/contests?id=3001` từ thông báo đẩy / trang chủ mở thẳng modal nộp bài cho cuộc thi đang mở': khóa nguyên tử Redis + ràng buộc SQL chặn mọi phiếu/bài trùng lặp, giữ chính xác: Điều hướng mượt qua React Router và tải đúng dữ liệu cuộc thi 3001 từ `contest-service`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: ContestsPage/ContestDetailPage -> Gateway (/api/contests, /hub/contests) -> contest-service:5004 (RedisVoteGuard + Outbox contest.vote.casted) -> notification-service:5007 (ContestLiveHub). |

### 90. E2E-ENTRY-0090 — Hành trình Nộp bài & Vote [Mobile 360x800, Tiếng Việt Unicode & Chống XSS Bảng Xếp hạng] — Deep-link `/contests?id=3001` từ thông báo đẩy / trang chủ mở thẳng modal nộp bài cho cuộc thi đang mở [E2E-ENTRY-0090]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 90 |
| 2 | **ID/Mã kiểm thử** | E2E-ENTRY-0090 |
| 3 | **Tên kiểm thử** | Hành trình Nộp bài & Vote [Mobile 360x800, Tiếng Việt Unicode & Chống XSS Bảng Xếp hạng] — Deep-link `/contests?id=3001` từ thông báo đẩy / trang chủ mở thẳng modal nộp bài cho cuộc thi đang mở [E2E-ENTRY-0090] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E nộp bài dự thi & bình chọn realtime ở nhánh 'Mobile 360x800, Tiếng Việt Unicode & Chống XSS Bảng Xếp hạng': Deep-link `/contests?id=3001` từ thông báo đẩy / trang chủ mở thẳng modal nộp bài cho cuộc thi đang mở. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập nhánh 'Mobile 360x800, Tiếng Việt Unicode & Chống XSS Bảng Xếp hạng' (Mobile 360x800; UTF-8 Vietnamese + HTML/script sanitization).<br>2. Thực hiện kịch bản: Deep-link `/contests?id=3001` từ thông báo đẩy / trang chủ mở thẳng modal nộp bài cho cuộc thi đang mở (Click thông báo `'New contest'` dẫn tới `/contests/3001` hoặc `/contests?id=3001`) trên `/contests` hoặc `/contests/3001` qua Gateway :8000.<br>3. Kiểm tra SQL ContestDb, RedisVoteGuard, Outbox RabbitMQ và SignalR `/hub/contests`. |
| 7 | **Dữ liệu để kiểm thử** | branch='Mobile 360x800, Tiếng Việt Unicode & Chống XSS Bảng Xếp hạng' (Mobile 360x800; UTF-8 Vietnamese + HTML/script sanitization); Click thông báo `'New contest'` dẫn tới `/contests/3001` hoặc `/contests?id=3001` |
| 8 | **Kết quả mong đợi** | Trên Mobile 360x800 với nội dung tiếng Việt có dấu: modal nộp bài/vote và bảng xếp hạng hiển thị mượt không tràn ngang, escape an toàn mọi chuỗi script và đạt: Điều hướng mượt qua React Router và tải đúng dữ liệu cuộc thi 3001 từ `contest-service`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: ContestsPage/ContestDetailPage -> Gateway (/api/contests, /hub/contests) -> contest-service:5004 (RedisVoteGuard + Outbox contest.vote.casted) -> notification-service:5007 (ContestLiveHub). |

### 91. E2E-ENTRY-0091 — Hành trình Nộp bài & Vote [Chuẩn Toàn Tuyến (UI -> Gateway -> ContestDb -> RedisVoteGuard -> SignalR)] — Chống bấm đúp nút Submit Entry và nút Vote trên UI kết hợp kiểm tra trùng ở backend [E2E-ENTRY-0091]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 91 |
| 2 | **ID/Mã kiểm thử** | E2E-ENTRY-0091 |
| 3 | **Tên kiểm thử** | Hành trình Nộp bài & Vote [Chuẩn Toàn Tuyến (UI -> Gateway -> ContestDb -> RedisVoteGuard -> SignalR)] — Chống bấm đúp nút Submit Entry và nút Vote trên UI kết hợp kiểm tra trùng ở backend [E2E-ENTRY-0091] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E nộp bài dự thi & bình chọn realtime ở nhánh 'Chuẩn Toàn Tuyến (UI -> Gateway -> ContestDb -> RedisVoteGuard -> SignalR)': Chống bấm đúp nút Submit Entry và nút Vote trên UI kết hợp kiểm tra trùng ở backend. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập nhánh 'Chuẩn Toàn Tuyến (UI -> Gateway -> ContestDb -> RedisVoteGuard -> SignalR)' (Chromium 1280x800; ContestDb + Redis + SignalR /hub/contests live).<br>2. Thực hiện kịch bản: Chống bấm đúp nút Submit Entry và nút Vote trên UI kết hợp kiểm tra trùng ở backend (Rapid double-click ở độ trễ mạng 600ms) trên `/contests` hoặc `/contests/3001` qua Gateway :8000.<br>3. Kiểm tra SQL ContestDb, RedisVoteGuard, Outbox RabbitMQ và SignalR `/hub/contests`. |
| 7 | **Dữ liệu để kiểm thử** | branch='Chuẩn Toàn Tuyến (UI -> Gateway -> ContestDb -> RedisVoteGuard -> SignalR)' (Chromium 1280x800; ContestDb + Redis + SignalR /hub/contests live); Rapid double-click ở độ trễ mạng 600ms |
| 8 | **Kết quả mong đợi** | UI disable nút ngay từ click đầu tiên; chỉ 1 bài dự thi / 1 lượt bình chọn được ghi vào `JamesThewContestDb`. Trạng thái bài dự thi/lượt vote đồng bộ chính xác từ ContestDb qua RabbitMQ sang ContestLiveHub. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: ContestsPage/ContestDetailPage -> Gateway (/api/contests, /hub/contests) -> contest-service:5004 (RedisVoteGuard + Outbox contest.vote.casted) -> notification-service:5007 (ContestLiveHub). |

### 92. E2E-ENTRY-0092 — Hành trình Nộp bài & Vote [Ranh giới Định danh (Guest Email vs Member JWT vs Admin Quản trị)] — Chống bấm đúp nút Submit Entry và nút Vote trên UI kết hợp kiểm tra trùng ở backend [E2E-ENTRY-0092]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 92 |
| 2 | **ID/Mã kiểm thử** | E2E-ENTRY-0092 |
| 3 | **Tên kiểm thử** | Hành trình Nộp bài & Vote [Ranh giới Định danh (Guest Email vs Member JWT vs Admin Quản trị)] — Chống bấm đúp nút Submit Entry và nút Vote trên UI kết hợp kiểm tra trùng ở backend [E2E-ENTRY-0092] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E nộp bài dự thi & bình chọn realtime ở nhánh 'Ranh giới Định danh (Guest Email vs Member JWT vs Admin Quản trị)': Chống bấm đúp nút Submit Entry và nút Vote trên UI kết hợp kiểm tra trùng ở backend. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập nhánh 'Ranh giới Định danh (Guest Email vs Member JWT vs Admin Quản trị)' (Gateway :8000 identity binding & PII protection check).<br>2. Thực hiện kịch bản: Chống bấm đúp nút Submit Entry và nút Vote trên UI kết hợp kiểm tra trùng ở backend (Rapid double-click ở độ trễ mạng 600ms) trên `/contests` hoặc `/contests/3001` qua Gateway :8000.<br>3. Kiểm tra SQL ContestDb, RedisVoteGuard, Outbox RabbitMQ và SignalR `/hub/contests`. |
| 7 | **Dữ liệu để kiểm thử** | branch='Ranh giới Định danh (Guest Email vs Member JWT vs Admin Quản trị)' (Gateway :8000 identity binding & PII protection check); Rapid double-click ở độ trễ mạng 600ms |
| 8 | **Kết quả mong đợi** | Trong kịch bản 'Chống bấm đúp nút Submit Entry và nút Vote trên UI kết hợp kiểm tra trùng ở backend': contest-service phân tách chặt chẽ định danh Guest (guestName/guestEmail) với UserId trong JWT và ẩn email cá nhân trên API công khai, bảo đảm: UI disable nút ngay từ click đầu tiên; chỉ 1 bài dự thi / 1 lượt bình chọn được ghi vào `JamesThewContestDb`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: ContestsPage/ContestDetailPage -> Gateway (/api/contests, /hub/contests) -> contest-service:5004 (RedisVoteGuard + Outbox contest.vote.casted) -> notification-service:5007 (ContestLiveHub). |

### 93. E2E-ENTRY-0093 — Hành trình Nộp bài & Vote [Chịu lỗi Hạ tầng (RedisVoteGuard Fallback SQL / WebSocket Reconnect)] — Chống bấm đúp nút Submit Entry và nút Vote trên UI kết hợp kiểm tra trùng ở backend [E2E-ENTRY-0093]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 93 |
| 2 | **ID/Mã kiểm thử** | E2E-ENTRY-0093 |
| 3 | **Tên kiểm thử** | Hành trình Nộp bài & Vote [Chịu lỗi Hạ tầng (RedisVoteGuard Fallback SQL / WebSocket Reconnect)] — Chống bấm đúp nút Submit Entry và nút Vote trên UI kết hợp kiểm tra trùng ở backend [E2E-ENTRY-0093] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E nộp bài dự thi & bình chọn realtime ở nhánh 'Chịu lỗi Hạ tầng (RedisVoteGuard Fallback SQL / WebSocket Reconnect)': Chống bấm đúp nút Submit Entry và nút Vote trên UI kết hợp kiểm tra trùng ở backend. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập nhánh 'Chịu lỗi Hạ tầng (RedisVoteGuard Fallback SQL / WebSocket Reconnect)' (Redis transient drop or WebSocket 3s interruption).<br>2. Thực hiện kịch bản: Chống bấm đúp nút Submit Entry và nút Vote trên UI kết hợp kiểm tra trùng ở backend (Rapid double-click ở độ trễ mạng 600ms) trên `/contests` hoặc `/contests/3001` qua Gateway :8000.<br>3. Kiểm tra SQL ContestDb, RedisVoteGuard, Outbox RabbitMQ và SignalR `/hub/contests`. |
| 7 | **Dữ liệu để kiểm thử** | branch='Chịu lỗi Hạ tầng (RedisVoteGuard Fallback SQL / WebSocket Reconnect)' (Redis transient drop or WebSocket 3s interruption); Rapid double-click ở độ trễ mạng 600ms |
| 8 | **Kết quả mong đợi** | Khi Redis hoặc kết nối WebSocket gián đoạn tạm thời trong lúc chạy 'Chống bấm đúp nút Submit Entry và nút Vote trên UI kết hợp kiểm tra trùng ở backend': SQL unique constraint và cơ chế auto-reconnect bảo vệ dữ liệu không lỗi 500, hội tụ đúng: UI disable nút ngay từ click đầu tiên; chỉ 1 bài dự thi / 1 lượt bình chọn được ghi vào `JamesThewContestDb`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: ContestsPage/ContestDetailPage -> Gateway (/api/contests, /hub/contests) -> contest-service:5004 (RedisVoteGuard + Outbox contest.vote.casted) -> notification-service:5007 (ContestLiveHub). |

### 94. E2E-ENTRY-0094 — Hành trình Nộp bài & Vote [Tương tranh Cao độ & Chống Gian lận Gửi Đúp (Concurrency / Replay)] — Chống bấm đúp nút Submit Entry và nút Vote trên UI kết hợp kiểm tra trùng ở backend [E2E-ENTRY-0094]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 94 |
| 2 | **ID/Mã kiểm thử** | E2E-ENTRY-0094 |
| 3 | **Tên kiểm thử** | Hành trình Nộp bài & Vote [Tương tranh Cao độ & Chống Gian lận Gửi Đúp (Concurrency / Replay)] — Chống bấm đúp nút Submit Entry và nút Vote trên UI kết hợp kiểm tra trùng ở backend [E2E-ENTRY-0094] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E nộp bài dự thi & bình chọn realtime ở nhánh 'Tương tranh Cao độ & Chống Gian lận Gửi Đúp (Concurrency / Replay)': Chống bấm đúp nút Submit Entry và nút Vote trên UI kết hợp kiểm tra trùng ở backend. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập nhánh 'Tương tranh Cao độ & Chống Gian lận Gửi Đúp (Concurrency / Replay)' (Parallel burst requests + rapid UI double-click under 400ms RTT).<br>2. Thực hiện kịch bản: Chống bấm đúp nút Submit Entry và nút Vote trên UI kết hợp kiểm tra trùng ở backend (Rapid double-click ở độ trễ mạng 600ms) trên `/contests` hoặc `/contests/3001` qua Gateway :8000.<br>3. Kiểm tra SQL ContestDb, RedisVoteGuard, Outbox RabbitMQ và SignalR `/hub/contests`. |
| 7 | **Dữ liệu để kiểm thử** | branch='Tương tranh Cao độ & Chống Gian lận Gửi Đúp (Concurrency / Replay)' (Parallel burst requests + rapid UI double-click under 400ms RTT); Rapid double-click ở độ trễ mạng 600ms |
| 8 | **Kết quả mong đợi** | Dưới tải tương tranh song song và bấm đúp trên luồng 'Chống bấm đúp nút Submit Entry và nút Vote trên UI kết hợp kiểm tra trùng ở backend': khóa nguyên tử Redis + ràng buộc SQL chặn mọi phiếu/bài trùng lặp, giữ chính xác: UI disable nút ngay từ click đầu tiên; chỉ 1 bài dự thi / 1 lượt bình chọn được ghi vào `JamesThewContestDb`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: ContestsPage/ContestDetailPage -> Gateway (/api/contests, /hub/contests) -> contest-service:5004 (RedisVoteGuard + Outbox contest.vote.casted) -> notification-service:5007 (ContestLiveHub). |

### 95. E2E-ENTRY-0095 — Hành trình Nộp bài & Vote [Mobile 360x800, Tiếng Việt Unicode & Chống XSS Bảng Xếp hạng] — Chống bấm đúp nút Submit Entry và nút Vote trên UI kết hợp kiểm tra trùng ở backend [E2E-ENTRY-0095]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 95 |
| 2 | **ID/Mã kiểm thử** | E2E-ENTRY-0095 |
| 3 | **Tên kiểm thử** | Hành trình Nộp bài & Vote [Mobile 360x800, Tiếng Việt Unicode & Chống XSS Bảng Xếp hạng] — Chống bấm đúp nút Submit Entry và nút Vote trên UI kết hợp kiểm tra trùng ở backend [E2E-ENTRY-0095] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E nộp bài dự thi & bình chọn realtime ở nhánh 'Mobile 360x800, Tiếng Việt Unicode & Chống XSS Bảng Xếp hạng': Chống bấm đúp nút Submit Entry và nút Vote trên UI kết hợp kiểm tra trùng ở backend. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập nhánh 'Mobile 360x800, Tiếng Việt Unicode & Chống XSS Bảng Xếp hạng' (Mobile 360x800; UTF-8 Vietnamese + HTML/script sanitization).<br>2. Thực hiện kịch bản: Chống bấm đúp nút Submit Entry và nút Vote trên UI kết hợp kiểm tra trùng ở backend (Rapid double-click ở độ trễ mạng 600ms) trên `/contests` hoặc `/contests/3001` qua Gateway :8000.<br>3. Kiểm tra SQL ContestDb, RedisVoteGuard, Outbox RabbitMQ và SignalR `/hub/contests`. |
| 7 | **Dữ liệu để kiểm thử** | branch='Mobile 360x800, Tiếng Việt Unicode & Chống XSS Bảng Xếp hạng' (Mobile 360x800; UTF-8 Vietnamese + HTML/script sanitization); Rapid double-click ở độ trễ mạng 600ms |
| 8 | **Kết quả mong đợi** | Trên Mobile 360x800 với nội dung tiếng Việt có dấu: modal nộp bài/vote và bảng xếp hạng hiển thị mượt không tràn ngang, escape an toàn mọi chuỗi script và đạt: UI disable nút ngay từ click đầu tiên; chỉ 1 bài dự thi / 1 lượt bình chọn được ghi vào `JamesThewContestDb`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: ContestsPage/ContestDetailPage -> Gateway (/api/contests, /hub/contests) -> contest-service:5004 (RedisVoteGuard + Outbox contest.vote.casted) -> notification-service:5007 (ContestLiveHub). |

### 96. E2E-ENTRY-0096 — Hành trình Nộp bài & Vote [Chuẩn Toàn Tuyến (UI -> Gateway -> ContestDb -> RedisVoteGuard -> SignalR)] — Bảo vệ XSS trong Tiêu đề bài dự thi, Nguyên liệu, Mẹo và Tên khách (`guestName`) hiển thị trên bảng bình chọn công khai và Admin [E2E-ENTRY-0096]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 96 |
| 2 | **ID/Mã kiểm thử** | E2E-ENTRY-0096 |
| 3 | **Tên kiểm thử** | Hành trình Nộp bài & Vote [Chuẩn Toàn Tuyến (UI -> Gateway -> ContestDb -> RedisVoteGuard -> SignalR)] — Bảo vệ XSS trong Tiêu đề bài dự thi, Nguyên liệu, Mẹo và Tên khách (`guestName`) hiển thị trên bảng bình chọn công khai và Admin [E2E-ENTRY-0096] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E nộp bài dự thi & bình chọn realtime ở nhánh 'Chuẩn Toàn Tuyến (UI -> Gateway -> ContestDb -> RedisVoteGuard -> SignalR)': Bảo vệ XSS trong Tiêu đề bài dự thi, Nguyên liệu, Mẹo và Tên khách (`guestName`) hiển thị trên bảng bình chọn công khai và Admin. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập nhánh 'Chuẩn Toàn Tuyến (UI -> Gateway -> ContestDb -> RedisVoteGuard -> SignalR)' (Chromium 1280x800; ContestDb + Redis + SignalR /hub/contests live).<br>2. Thực hiện kịch bản: Bảo vệ XSS trong Tiêu đề bài dự thi, Nguyên liệu, Mẹo và Tên khách (`guestName`) hiển thị trên bảng bình chọn công khai và Admin (guestName='<img src=x onerror=alert(1)> Chef'; title='<script>alert(2)</script>') trên `/contests` hoặc `/contests/3001` qua Gateway :8000.<br>3. Kiểm tra SQL ContestDb, RedisVoteGuard, Outbox RabbitMQ và SignalR `/hub/contests`. |
| 7 | **Dữ liệu để kiểm thử** | branch='Chuẩn Toàn Tuyến (UI -> Gateway -> ContestDb -> RedisVoteGuard -> SignalR)' (Chromium 1280x800; ContestDb + Redis + SignalR /hub/contests live); guestName='<img src=x onerror=alert(1)> Chef'; title='<script>alert(2)</script>' |
| 8 | **Kết quả mong đợi** | Toàn bộ màn hình công khai và bảng duyệt bài của Admin hiển thị văn bản thuần, không thực thi mã độc. Trạng thái bài dự thi/lượt vote đồng bộ chính xác từ ContestDb qua RabbitMQ sang ContestLiveHub. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: ContestsPage/ContestDetailPage -> Gateway (/api/contests, /hub/contests) -> contest-service:5004 (RedisVoteGuard + Outbox contest.vote.casted) -> notification-service:5007 (ContestLiveHub). |

### 97. E2E-ENTRY-0097 — Hành trình Nộp bài & Vote [Ranh giới Định danh (Guest Email vs Member JWT vs Admin Quản trị)] — Bảo vệ XSS trong Tiêu đề bài dự thi, Nguyên liệu, Mẹo và Tên khách (`guestName`) hiển thị trên bảng bình chọn công khai và Admin [E2E-ENTRY-0097]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 97 |
| 2 | **ID/Mã kiểm thử** | E2E-ENTRY-0097 |
| 3 | **Tên kiểm thử** | Hành trình Nộp bài & Vote [Ranh giới Định danh (Guest Email vs Member JWT vs Admin Quản trị)] — Bảo vệ XSS trong Tiêu đề bài dự thi, Nguyên liệu, Mẹo và Tên khách (`guestName`) hiển thị trên bảng bình chọn công khai và Admin [E2E-ENTRY-0097] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E nộp bài dự thi & bình chọn realtime ở nhánh 'Ranh giới Định danh (Guest Email vs Member JWT vs Admin Quản trị)': Bảo vệ XSS trong Tiêu đề bài dự thi, Nguyên liệu, Mẹo và Tên khách (`guestName`) hiển thị trên bảng bình chọn công khai và Admin. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập nhánh 'Ranh giới Định danh (Guest Email vs Member JWT vs Admin Quản trị)' (Gateway :8000 identity binding & PII protection check).<br>2. Thực hiện kịch bản: Bảo vệ XSS trong Tiêu đề bài dự thi, Nguyên liệu, Mẹo và Tên khách (`guestName`) hiển thị trên bảng bình chọn công khai và Admin (guestName='<img src=x onerror=alert(1)> Chef'; title='<script>alert(2)</script>') trên `/contests` hoặc `/contests/3001` qua Gateway :8000.<br>3. Kiểm tra SQL ContestDb, RedisVoteGuard, Outbox RabbitMQ và SignalR `/hub/contests`. |
| 7 | **Dữ liệu để kiểm thử** | branch='Ranh giới Định danh (Guest Email vs Member JWT vs Admin Quản trị)' (Gateway :8000 identity binding & PII protection check); guestName='<img src=x onerror=alert(1)> Chef'; title='<script>alert(2)</script>' |
| 8 | **Kết quả mong đợi** | Trong kịch bản 'Bảo vệ XSS trong Tiêu đề bài dự thi, Nguyên liệu, Mẹo và Tên khách (`guestName`) hiển thị trên bảng bình chọn công khai và Admin': contest-service phân tách chặt chẽ định danh Guest (guestName/guestEmail) với UserId trong JWT và ẩn email cá nhân trên API công khai, bảo đảm: Toàn bộ màn hình công khai và bảng duyệt bài của Admin hiển thị văn bản thuần, không thực thi mã độc. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: ContestsPage/ContestDetailPage -> Gateway (/api/contests, /hub/contests) -> contest-service:5004 (RedisVoteGuard + Outbox contest.vote.casted) -> notification-service:5007 (ContestLiveHub). |

### 98. E2E-ENTRY-0098 — Hành trình Nộp bài & Vote [Chịu lỗi Hạ tầng (RedisVoteGuard Fallback SQL / WebSocket Reconnect)] — Bảo vệ XSS trong Tiêu đề bài dự thi, Nguyên liệu, Mẹo và Tên khách (`guestName`) hiển thị trên bảng bình chọn công khai và Admin [E2E-ENTRY-0098]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 98 |
| 2 | **ID/Mã kiểm thử** | E2E-ENTRY-0098 |
| 3 | **Tên kiểm thử** | Hành trình Nộp bài & Vote [Chịu lỗi Hạ tầng (RedisVoteGuard Fallback SQL / WebSocket Reconnect)] — Bảo vệ XSS trong Tiêu đề bài dự thi, Nguyên liệu, Mẹo và Tên khách (`guestName`) hiển thị trên bảng bình chọn công khai và Admin [E2E-ENTRY-0098] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E nộp bài dự thi & bình chọn realtime ở nhánh 'Chịu lỗi Hạ tầng (RedisVoteGuard Fallback SQL / WebSocket Reconnect)': Bảo vệ XSS trong Tiêu đề bài dự thi, Nguyên liệu, Mẹo và Tên khách (`guestName`) hiển thị trên bảng bình chọn công khai và Admin. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập nhánh 'Chịu lỗi Hạ tầng (RedisVoteGuard Fallback SQL / WebSocket Reconnect)' (Redis transient drop or WebSocket 3s interruption).<br>2. Thực hiện kịch bản: Bảo vệ XSS trong Tiêu đề bài dự thi, Nguyên liệu, Mẹo và Tên khách (`guestName`) hiển thị trên bảng bình chọn công khai và Admin (guestName='<img src=x onerror=alert(1)> Chef'; title='<script>alert(2)</script>') trên `/contests` hoặc `/contests/3001` qua Gateway :8000.<br>3. Kiểm tra SQL ContestDb, RedisVoteGuard, Outbox RabbitMQ và SignalR `/hub/contests`. |
| 7 | **Dữ liệu để kiểm thử** | branch='Chịu lỗi Hạ tầng (RedisVoteGuard Fallback SQL / WebSocket Reconnect)' (Redis transient drop or WebSocket 3s interruption); guestName='<img src=x onerror=alert(1)> Chef'; title='<script>alert(2)</script>' |
| 8 | **Kết quả mong đợi** | Khi Redis hoặc kết nối WebSocket gián đoạn tạm thời trong lúc chạy 'Bảo vệ XSS trong Tiêu đề bài dự thi, Nguyên liệu, Mẹo và Tên khách (`guestName`) hiển thị trên bảng bình chọn công khai và Admin': SQL unique constraint và cơ chế auto-reconnect bảo vệ dữ liệu không lỗi 500, hội tụ đúng: Toàn bộ màn hình công khai và bảng duyệt bài của Admin hiển thị văn bản thuần, không thực thi mã độc. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: ContestsPage/ContestDetailPage -> Gateway (/api/contests, /hub/contests) -> contest-service:5004 (RedisVoteGuard + Outbox contest.vote.casted) -> notification-service:5007 (ContestLiveHub). |

### 99. E2E-ENTRY-0099 — Hành trình Nộp bài & Vote [Tương tranh Cao độ & Chống Gian lận Gửi Đúp (Concurrency / Replay)] — Bảo vệ XSS trong Tiêu đề bài dự thi, Nguyên liệu, Mẹo và Tên khách (`guestName`) hiển thị trên bảng bình chọn công khai và Admin [E2E-ENTRY-0099]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 99 |
| 2 | **ID/Mã kiểm thử** | E2E-ENTRY-0099 |
| 3 | **Tên kiểm thử** | Hành trình Nộp bài & Vote [Tương tranh Cao độ & Chống Gian lận Gửi Đúp (Concurrency / Replay)] — Bảo vệ XSS trong Tiêu đề bài dự thi, Nguyên liệu, Mẹo và Tên khách (`guestName`) hiển thị trên bảng bình chọn công khai và Admin [E2E-ENTRY-0099] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E nộp bài dự thi & bình chọn realtime ở nhánh 'Tương tranh Cao độ & Chống Gian lận Gửi Đúp (Concurrency / Replay)': Bảo vệ XSS trong Tiêu đề bài dự thi, Nguyên liệu, Mẹo và Tên khách (`guestName`) hiển thị trên bảng bình chọn công khai và Admin. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập nhánh 'Tương tranh Cao độ & Chống Gian lận Gửi Đúp (Concurrency / Replay)' (Parallel burst requests + rapid UI double-click under 400ms RTT).<br>2. Thực hiện kịch bản: Bảo vệ XSS trong Tiêu đề bài dự thi, Nguyên liệu, Mẹo và Tên khách (`guestName`) hiển thị trên bảng bình chọn công khai và Admin (guestName='<img src=x onerror=alert(1)> Chef'; title='<script>alert(2)</script>') trên `/contests` hoặc `/contests/3001` qua Gateway :8000.<br>3. Kiểm tra SQL ContestDb, RedisVoteGuard, Outbox RabbitMQ và SignalR `/hub/contests`. |
| 7 | **Dữ liệu để kiểm thử** | branch='Tương tranh Cao độ & Chống Gian lận Gửi Đúp (Concurrency / Replay)' (Parallel burst requests + rapid UI double-click under 400ms RTT); guestName='<img src=x onerror=alert(1)> Chef'; title='<script>alert(2)</script>' |
| 8 | **Kết quả mong đợi** | Dưới tải tương tranh song song và bấm đúp trên luồng 'Bảo vệ XSS trong Tiêu đề bài dự thi, Nguyên liệu, Mẹo và Tên khách (`guestName`) hiển thị trên bảng bình chọn công khai và Admin': khóa nguyên tử Redis + ràng buộc SQL chặn mọi phiếu/bài trùng lặp, giữ chính xác: Toàn bộ màn hình công khai và bảng duyệt bài của Admin hiển thị văn bản thuần, không thực thi mã độc. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: ContestsPage/ContestDetailPage -> Gateway (/api/contests, /hub/contests) -> contest-service:5004 (RedisVoteGuard + Outbox contest.vote.casted) -> notification-service:5007 (ContestLiveHub). |

### 100. E2E-ENTRY-0100 — Hành trình Nộp bài & Vote [Mobile 360x800, Tiếng Việt Unicode & Chống XSS Bảng Xếp hạng] — Bảo vệ XSS trong Tiêu đề bài dự thi, Nguyên liệu, Mẹo và Tên khách (`guestName`) hiển thị trên bảng bình chọn công khai và Admin [E2E-ENTRY-0100]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 100 |
| 2 | **ID/Mã kiểm thử** | E2E-ENTRY-0100 |
| 3 | **Tên kiểm thử** | Hành trình Nộp bài & Vote [Mobile 360x800, Tiếng Việt Unicode & Chống XSS Bảng Xếp hạng] — Bảo vệ XSS trong Tiêu đề bài dự thi, Nguyên liệu, Mẹo và Tên khách (`guestName`) hiển thị trên bảng bình chọn công khai và Admin [E2E-ENTRY-0100] |
| 4 | **Mô tả kiểm thử** | Kiểm thử E2E nộp bài dự thi & bình chọn realtime ở nhánh 'Mobile 360x800, Tiếng Việt Unicode & Chống XSS Bảng Xếp hạng': Bảo vệ XSS trong Tiêu đề bài dự thi, Nguyên liệu, Mẹo và Tên khách (`guestName`) hiển thị trên bảng bình chọn công khai và Admin. |
| 5 | **Môi trường kiểm thử** | Stack Docker Compose E2E cô lập (`jamesthew-internal-net`): Frontend SPA (:3000) -> YARP API Gateway (:8000) -> Identity (`backend:5000`), Billing (`:5002`), Payment (`:5005`), Catalog (`:5003`), Contest (`:5004`), Media (`:5006`), Notification (`:5007`), Community (`:5008`) + SQL Server 2022 + Redis 7 + RabbitMQ 3.13; Cloudinary/SMTP/Firebase dùng test double/sandbox; Playwright thu thập network trace, SQL/Redis/RabbitMQ evidence đã scrub PII/PAN/CVV. |
| 6 | **Các bước thực hiện** | 1. Thiết lập nhánh 'Mobile 360x800, Tiếng Việt Unicode & Chống XSS Bảng Xếp hạng' (Mobile 360x800; UTF-8 Vietnamese + HTML/script sanitization).<br>2. Thực hiện kịch bản: Bảo vệ XSS trong Tiêu đề bài dự thi, Nguyên liệu, Mẹo và Tên khách (`guestName`) hiển thị trên bảng bình chọn công khai và Admin (guestName='<img src=x onerror=alert(1)> Chef'; title='<script>alert(2)</script>') trên `/contests` hoặc `/contests/3001` qua Gateway :8000.<br>3. Kiểm tra SQL ContestDb, RedisVoteGuard, Outbox RabbitMQ và SignalR `/hub/contests`. |
| 7 | **Dữ liệu để kiểm thử** | branch='Mobile 360x800, Tiếng Việt Unicode & Chống XSS Bảng Xếp hạng' (Mobile 360x800; UTF-8 Vietnamese + HTML/script sanitization); guestName='<img src=x onerror=alert(1)> Chef'; title='<script>alert(2)</script>' |
| 8 | **Kết quả mong đợi** | Trên Mobile 360x800 với nội dung tiếng Việt có dấu: modal nộp bài/vote và bảng xếp hạng hiển thị mượt không tràn ngang, escape an toàn mọi chuỗi script và đạt: Toàn bộ màn hình công khai và bảng duyệt bài của Admin hiển thị văn bản thuần, không thực thi mã độc. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Trace: ContestsPage/ContestDetailPage -> Gateway (/api/contests, /hub/contests) -> contest-service:5004 (RedisVoteGuard + Outbox contest.vote.casted) -> notification-service:5007 (ContestLiveHub). |
