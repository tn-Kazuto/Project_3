# NOT-HUB — SignalR Hubs (NotificationsHub, ContestLiveHub), JWT Negotiation & /health Readiness

- **Service:** `08-notification` — Notification, Firebase Push, Email SMTP & SignalR
- **Phạm vi API / Worker / Hub:** `/hub/notifications` (`NotificationsHub`), `/hub/contests` (`ContestLiveHub`), `GET /health`, Startup validation & SQL Schema Bootstrap (`Program.cs`)
- **Mã nguồn đối chiếu:** `services/notification/Hubs/NotificationsHub.cs`, `services/notification/Hubs/ContestLiveHub.cs`, `services/notification/Program.cs`, `services/notification/Data/NotificationDbContext.cs`
- **Fixture chuẩn:** SignalR WebSocket / Negotiate client với `Authorization: Bearer` và `?access_token=`; ma trận 8 trạng thái `(workerStatus.IsReady, workerStatus.LegacyImportReady, db.CanConnectAsync)`; kiểm tra fail-fast `JwtKeyValidator` (>= 32 byte) và `NotificationConnection`.
- **Tổng số test case:** **130** (`Critical`: 32 · `Major`: 48 · `Minor`: 50)
- **Trạng thái thực thi:** Tất cả `Untested` — giữ trống `Kết quả thực tế`, `Người thực hiện`, `Ngày thực hiện` cho đến khi QA thực thi trên bản build mục tiêu.

## Danh sách nhanh

| STT | ID/Mã kiểm thử | Tên kiểm thử | Mức độ ưu tiên | Đánh giá |
|---:|---|---|---|---|
| 1 | `NOT-HUB-0001` | SignalR NotificationsHub — Negotiate POST `/hub/notifications/negotiate` không có token -> từ chối 401 Unauthorized [NOT-HUB-0001] | Critical | Untested |
| 2 | `NOT-HUB-0002` | SignalR NotificationsHub — Negotiate với header `Authorization: Bearer <JWT Member 2001>` hợp lệ -> thành công 200 [NOT-HUB-0002] | Critical | Untested |
| 3 | `NOT-HUB-0003` | SignalR NotificationsHub — Kết nối WebSocket `/hub/notifications?access_token=<JWT Member 2001>` qua query string -> thành công và tự join group `'2001'` [NOT-HUB-0003] | Critical | Untested |
| 4 | `NOT-HUB-0004` | SignalR NotificationsHub — Kết nối `NotificationsHub` với JWT chỉ chứa claim OIDC `sub='2001'` (không có NameIdentifier) -> vẫn join đúng group `'2001'` [NOT-HUB-0004] | Critical | Untested |
| 5 | `NOT-HUB-0005` | SignalR NotificationsHub — Kết nối `NotificationsHub` với JWT của Member đã hết hạn VIP -> vẫn kết nối được để nhận thông báo nhắc gia hạn realtime [NOT-HUB-0005] | Major | Untested |
| 6 | `NOT-HUB-0006` | SignalR NotificationsHub — Kết nối `NotificationsHub` với JWT của Admin 9001 -> join group `'9001'` để nhận thông báo feedback realtime [NOT-HUB-0006] | Major | Untested |
| 7 | `NOT-HUB-0007` | SignalR NotificationsHub — Kết nối `NotificationsHub` với JWT của Chef 2004 -> join group `'2004'` [NOT-HUB-0007] | Minor | Untested |
| 8 | `NOT-HUB-0008` | SignalR NotificationsHub — Từ chối kết nối khi `?access_token=` đã hết hạn đúng biên giây (`ClockSkew = TimeSpan.Zero`) [NOT-HUB-0008] | Critical | Untested |
| 9 | `NOT-HUB-0009` | SignalR NotificationsHub — Từ chối kết nối khi `?access_token=` bị sửa chữ ký [NOT-HUB-0009] | Critical | Untested |
| 10 | `NOT-HUB-0010` | SignalR NotificationsHub — Từ chối kết nối khi `?access_token=` sai Issuer [NOT-HUB-0010] | Major | Untested |
| 11 | `NOT-HUB-0011` | SignalR NotificationsHub — Từ chối kết nối khi `?access_token=` sai Audience [NOT-HUB-0011] | Major | Untested |
| 12 | `NOT-HUB-0012` | SignalR NotificationsHub — Bảo mật phạm vi `OnMessageReceived`: truyền `?access_token=` vào `/api/notifications` (ngoài `/hub/notifications`) bị từ chối 401 [NOT-HUB-0012] | Critical | Untested |
| 13 | `NOT-HUB-0013` | SignalR NotificationsHub — Bảo mật phạm vi `OnMessageReceived`: truyền `?access_token=` vào `/hub/notifications-fake` không bị lọt segment prefix [NOT-HUB-0013] | Critical | Untested |
| 14 | `NOT-HUB-0014` | SignalR NotificationsHub — JWT hợp lệ chữ ký nhưng `sub='non-numeric'` -> kết nối không crash `OnConnectedAsync` và không join group nào [NOT-HUB-0014] | Major | Untested |
| 15 | `NOT-HUB-0015` | SignalR NotificationsHub — JWT hợp lệ chữ ký nhưng thiếu cả `NameIdentifier` lẫn `sub` -> không crash và không nhận thông báo của bất kỳ ai [NOT-HUB-0015] | Major | Untested |
| 16 | `NOT-HUB-0016` | SignalR NotificationsHub — Cô lập kênh tuyệt đối: thông báo mới của User 2001 chỉ đẩy tới kết nối của User 2001, kết nối của User 2002 nhận 0 tin [NOT-HUB-0016] | Critical | Untested |
| 17 | `NOT-HUB-0017` | SignalR NotificationsHub — Đồng bộ đa tab/đa thiết bị: User 2001 mở 3 tab trình duyệt cùng lúc đều nhận được `notificationReceived` [NOT-HUB-0017] | Critical | Untested |
| 18 | `NOT-HUB-0018` | SignalR NotificationsHub — Đóng 1 tab của User 2001 không làm mất luồng nhận realtime trên tab thứ 2 đang mở [NOT-HUB-0018] | Major | Untested |
| 19 | `NOT-HUB-0019` | SignalR NotificationsHub — NotificationsHub không phơi bày bất kỳ hub method nào cho phép client tự gọi để join trộm sang group của UserId khác [NOT-HUB-0019] | Critical | Untested |
| 20 | `NOT-HUB-0020` | SignalR NotificationsHub — Cấu trúc payload sự kiện `notificationReceived` khớp 100% với `NotificationDto` (có `NotificationId > 0` và không lộ `EventKey`) [NOT-HUB-0020] | Major | Untested |
| 21 | `NOT-HUB-0021` | SignalR NotificationsHub — Kịch bản đẩy realtime `notificationReceived` #1 từ nguồn sự kiện thứ 2 [NOT-HUB-0021] | Major | Untested |
| 22 | `NOT-HUB-0022` | SignalR NotificationsHub — Kịch bản đẩy realtime `notificationReceived` #2 từ nguồn sự kiện thứ 3 [NOT-HUB-0022] | Major | Untested |
| 23 | `NOT-HUB-0023` | SignalR NotificationsHub — Kịch bản đẩy realtime `notificationReceived` #3 từ nguồn sự kiện thứ 4 [NOT-HUB-0023] | Major | Untested |
| 24 | `NOT-HUB-0024` | SignalR NotificationsHub — Kịch bản đẩy realtime `notificationReceived` #4 từ nguồn sự kiện thứ 5 [NOT-HUB-0024] | Major | Untested |
| 25 | `NOT-HUB-0025` | SignalR NotificationsHub — Kịch bản đẩy realtime `notificationReceived` #5 từ nguồn sự kiện thứ 6 [NOT-HUB-0025] | Major | Untested |
| 26 | `NOT-HUB-0026` | SignalR NotificationsHub — Kịch bản đẩy realtime `notificationReceived` #6 từ nguồn sự kiện thứ 1 [NOT-HUB-0026] | Major | Untested |
| 27 | `NOT-HUB-0027` | SignalR NotificationsHub — Kịch bản đẩy realtime `notificationReceived` #7 từ nguồn sự kiện thứ 2 [NOT-HUB-0027] | Major | Untested |
| 28 | `NOT-HUB-0028` | SignalR NotificationsHub — Kịch bản đẩy realtime `notificationReceived` #8 từ nguồn sự kiện thứ 3 [NOT-HUB-0028] | Major | Untested |
| 29 | `NOT-HUB-0029` | SignalR NotificationsHub — Kịch bản đẩy realtime `notificationReceived` #9 từ nguồn sự kiện thứ 4 [NOT-HUB-0029] | Major | Untested |
| 30 | `NOT-HUB-0030` | SignalR NotificationsHub — Kịch bản đẩy realtime `notificationReceived` #10 từ nguồn sự kiện thứ 5 [NOT-HUB-0030] | Major | Untested |
| 31 | `NOT-HUB-0031` | SignalR NotificationsHub — Kịch bản đẩy realtime `notificationReceived` #11 từ nguồn sự kiện thứ 6 [NOT-HUB-0031] | Major | Untested |
| 32 | `NOT-HUB-0032` | SignalR NotificationsHub — Kịch bản đẩy realtime `notificationReceived` #12 từ nguồn sự kiện thứ 1 [NOT-HUB-0032] | Major | Untested |
| 33 | `NOT-HUB-0033` | SignalR NotificationsHub — Kịch bản đẩy realtime `notificationReceived` #13 từ nguồn sự kiện thứ 2 [NOT-HUB-0033] | Minor | Untested |
| 34 | `NOT-HUB-0034` | SignalR NotificationsHub — Kịch bản đẩy realtime `notificationReceived` #14 từ nguồn sự kiện thứ 3 [NOT-HUB-0034] | Minor | Untested |
| 35 | `NOT-HUB-0035` | SignalR NotificationsHub — Kịch bản đẩy realtime `notificationReceived` #15 từ nguồn sự kiện thứ 4 [NOT-HUB-0035] | Minor | Untested |
| 36 | `NOT-HUB-0036` | SignalR NotificationsHub — Kịch bản đẩy realtime `notificationReceived` #16 từ nguồn sự kiện thứ 5 [NOT-HUB-0036] | Minor | Untested |
| 37 | `NOT-HUB-0037` | SignalR NotificationsHub — Kịch bản đẩy realtime `notificationReceived` #17 từ nguồn sự kiện thứ 6 [NOT-HUB-0037] | Minor | Untested |
| 38 | `NOT-HUB-0038` | SignalR NotificationsHub — Kịch bản đẩy realtime `notificationReceived` #18 từ nguồn sự kiện thứ 1 [NOT-HUB-0038] | Minor | Untested |
| 39 | `NOT-HUB-0039` | SignalR NotificationsHub — Kịch bản đẩy realtime `notificationReceived` #19 từ nguồn sự kiện thứ 2 [NOT-HUB-0039] | Minor | Untested |
| 40 | `NOT-HUB-0040` | SignalR NotificationsHub — Kịch bản đẩy realtime `notificationReceived` #20 từ nguồn sự kiện thứ 3 [NOT-HUB-0040] | Minor | Untested |
| 41 | `NOT-HUB-0041` | SignalR NotificationsHub — Kịch bản đẩy realtime `notificationReceived` #21 từ nguồn sự kiện thứ 4 [NOT-HUB-0041] | Minor | Untested |
| 42 | `NOT-HUB-0042` | SignalR NotificationsHub — Kịch bản đẩy realtime `notificationReceived` #22 từ nguồn sự kiện thứ 5 [NOT-HUB-0042] | Minor | Untested |
| 43 | `NOT-HUB-0043` | SignalR NotificationsHub — Kịch bản đẩy realtime `notificationReceived` #23 từ nguồn sự kiện thứ 6 [NOT-HUB-0043] | Minor | Untested |
| 44 | `NOT-HUB-0044` | SignalR NotificationsHub — Kịch bản đẩy realtime `notificationReceived` #24 từ nguồn sự kiện thứ 1 [NOT-HUB-0044] | Minor | Untested |
| 45 | `NOT-HUB-0045` | SignalR NotificationsHub — Kịch bản đẩy realtime `notificationReceived` #25 từ nguồn sự kiện thứ 2 [NOT-HUB-0045] | Minor | Untested |
| 46 | `NOT-HUB-0046` | SignalR NotificationsHub — Kịch bản đẩy realtime `notificationReceived` #26 từ nguồn sự kiện thứ 3 [NOT-HUB-0046] | Minor | Untested |
| 47 | `NOT-HUB-0047` | SignalR NotificationsHub — Kịch bản đẩy realtime `notificationReceived` #27 từ nguồn sự kiện thứ 4 [NOT-HUB-0047] | Minor | Untested |
| 48 | `NOT-HUB-0048` | SignalR NotificationsHub — Kịch bản đẩy realtime `notificationReceived` #28 từ nguồn sự kiện thứ 5 [NOT-HUB-0048] | Minor | Untested |
| 49 | `NOT-HUB-0049` | SignalR NotificationsHub — Kịch bản đẩy realtime `notificationReceived` #29 từ nguồn sự kiện thứ 6 [NOT-HUB-0049] | Minor | Untested |
| 50 | `NOT-HUB-0050` | SignalR NotificationsHub — Kịch bản đẩy realtime `notificationReceived` #30 từ nguồn sự kiện thứ 1 [NOT-HUB-0050] | Minor | Untested |
| 51 | `NOT-HUB-0051` | SignalR ContestLiveHub — Khách ẩn danh (Guest không có JWT) đàm phán và kết nối `/hub/contests` thành công nhờ `[AllowAnonymous]` [NOT-HUB-0051] | Critical | Untested |
| 52 | `NOT-HUB-0052` | SignalR ContestLiveHub — Hội viên đăng nhập (kèm Bearer JWT) kết nối `/hub/contests` thành công [NOT-HUB-0052] | Major | Untested |
| 53 | `NOT-HUB-0053` | SignalR ContestLiveHub — Admin kết nối `/hub/contests` để giám sát bình chọn trực tiếp [NOT-HUB-0053] | Minor | Untested |
| 54 | `NOT-HUB-0054` | SignalR ContestLiveHub — Gọi `JoinContestChannel(3001)` đăng ký nhận cập nhật phiếu bầu trực tiếp của cuộc thi 3001 [NOT-HUB-0054] | Critical | Untested |
| 55 | `NOT-HUB-0055` | SignalR ContestLiveHub — Cô lập kênh cuộc thi: client join `contest:3001` không nhận sự kiện vote của `contest:3002` [NOT-HUB-0055] | Critical | Untested |
| 56 | `NOT-HUB-0056` | SignalR ContestLiveHub — Một client đăng ký theo dõi đồng thời 2 cuộc thi (`JoinContestChannel(3001)` và `JoinContestChannel(3002)`) [NOT-HUB-0056] | Major | Untested |
| 57 | `NOT-HUB-0057` | SignalR ContestLiveHub — Gọi `LeaveContestChannel(3001)` hủy theo dõi thành công -> không còn nhận sự kiện mới của cuộc thi 3001 [NOT-HUB-0057] | Critical | Untested |
| 58 | `NOT-HUB-0058` | SignalR ContestLiveHub — Gọi `JoinContestChannel(0)` (biên ID = 0) -> bỏ qua an toàn không tạo group `contest:0` [NOT-HUB-0058] | Major | Untested |
| 59 | `NOT-HUB-0059` | SignalR ContestLiveHub — Gọi `JoinContestChannel(-1)` (ID âm) -> bỏ qua an toàn [NOT-HUB-0059] | Major | Untested |
| 60 | `NOT-HUB-0060` | SignalR ContestLiveHub — Gọi `JoinContestChannel(-2147483648)` (`int.MinValue`) -> bỏ qua an toàn [NOT-HUB-0060] | Minor | Untested |
| 61 | `NOT-HUB-0061` | SignalR ContestLiveHub — Gọi `LeaveContestChannel(0)` và `LeaveContestChannel(-5)` -> bỏ qua an toàn không ném lỗi [NOT-HUB-0061] | Major | Untested |
| 62 | `NOT-HUB-0062` | SignalR ContestLiveHub — Gọi `LeaveContestChannel(9999)` trên kênh mà client chưa từng join -> SignalR xử lý lũy đẳng không lỗi [NOT-HUB-0062] | Major | Untested |
| 63 | `NOT-HUB-0063` | SignalR ContestLiveHub — Gọi `JoinContestChannel(3001)` lặp lại 2 lần từ cùng 1 connection -> không bị nhận nhân đôi tin nhắn [NOT-HUB-0063] | Critical | Untested |
| 64 | `NOT-HUB-0064` | SignalR ContestLiveHub — Hàm tĩnh `ContestLiveHub.GroupName(3001)` trả đúng quy ước `'contest:3001'` khớp với `NotificationEventProcessor` [NOT-HUB-0064] | Major | Untested |
| 65 | `NOT-HUB-0065` | SignalR ContestLiveHub — Client kết nối `/hub/contests` nhưng chưa gọi `JoinContestChannel` -> không nhận bất kỳ tin broadcast vote nào [NOT-HUB-0065] | Major | Untested |
| 66 | `NOT-HUB-0066` | SignalR ContestLiveHub — Phát trực tiếp biến động bình chọn cho 3 người xem đồng thời trên kênh `contest:3501` (kịch bản #1) [NOT-HUB-0066] | Major | Untested |
| 67 | `NOT-HUB-0067` | SignalR ContestLiveHub — Phát trực tiếp biến động bình chọn cho 4 người xem đồng thời trên kênh `contest:3502` (kịch bản #2) [NOT-HUB-0067] | Major | Untested |
| 68 | `NOT-HUB-0068` | SignalR ContestLiveHub — Phát trực tiếp biến động bình chọn cho 5 người xem đồng thời trên kênh `contest:3503` (kịch bản #3) [NOT-HUB-0068] | Major | Untested |
| 69 | `NOT-HUB-0069` | SignalR ContestLiveHub — Phát trực tiếp biến động bình chọn cho 6 người xem đồng thời trên kênh `contest:3504` (kịch bản #4) [NOT-HUB-0069] | Major | Untested |
| 70 | `NOT-HUB-0070` | SignalR ContestLiveHub — Phát trực tiếp biến động bình chọn cho 7 người xem đồng thời trên kênh `contest:3505` (kịch bản #5) [NOT-HUB-0070] | Major | Untested |
| 71 | `NOT-HUB-0071` | SignalR ContestLiveHub — Phát trực tiếp biến động bình chọn cho 2 người xem đồng thời trên kênh `contest:3506` (kịch bản #6) [NOT-HUB-0071] | Major | Untested |
| 72 | `NOT-HUB-0072` | SignalR ContestLiveHub — Phát trực tiếp biến động bình chọn cho 3 người xem đồng thời trên kênh `contest:3507` (kịch bản #7) [NOT-HUB-0072] | Major | Untested |
| 73 | `NOT-HUB-0073` | SignalR ContestLiveHub — Phát trực tiếp biến động bình chọn cho 4 người xem đồng thời trên kênh `contest:3508` (kịch bản #8) [NOT-HUB-0073] | Major | Untested |
| 74 | `NOT-HUB-0074` | SignalR ContestLiveHub — Phát trực tiếp biến động bình chọn cho 5 người xem đồng thời trên kênh `contest:3509` (kịch bản #9) [NOT-HUB-0074] | Major | Untested |
| 75 | `NOT-HUB-0075` | SignalR ContestLiveHub — Phát trực tiếp biến động bình chọn cho 6 người xem đồng thời trên kênh `contest:3510` (kịch bản #10) [NOT-HUB-0075] | Major | Untested |
| 76 | `NOT-HUB-0076` | SignalR ContestLiveHub — Phát trực tiếp biến động bình chọn cho 7 người xem đồng thời trên kênh `contest:3511` (kịch bản #11) [NOT-HUB-0076] | Minor | Untested |
| 77 | `NOT-HUB-0077` | SignalR ContestLiveHub — Phát trực tiếp biến động bình chọn cho 2 người xem đồng thời trên kênh `contest:3512` (kịch bản #12) [NOT-HUB-0077] | Minor | Untested |
| 78 | `NOT-HUB-0078` | SignalR ContestLiveHub — Phát trực tiếp biến động bình chọn cho 3 người xem đồng thời trên kênh `contest:3513` (kịch bản #13) [NOT-HUB-0078] | Minor | Untested |
| 79 | `NOT-HUB-0079` | SignalR ContestLiveHub — Phát trực tiếp biến động bình chọn cho 4 người xem đồng thời trên kênh `contest:3514` (kịch bản #14) [NOT-HUB-0079] | Minor | Untested |
| 80 | `NOT-HUB-0080` | SignalR ContestLiveHub — Phát trực tiếp biến động bình chọn cho 5 người xem đồng thời trên kênh `contest:3515` (kịch bản #15) [NOT-HUB-0080] | Minor | Untested |
| 81 | `NOT-HUB-0081` | SignalR ContestLiveHub — Phát trực tiếp biến động bình chọn cho 6 người xem đồng thời trên kênh `contest:3516` (kịch bản #16) [NOT-HUB-0081] | Minor | Untested |
| 82 | `NOT-HUB-0082` | SignalR ContestLiveHub — Phát trực tiếp biến động bình chọn cho 7 người xem đồng thời trên kênh `contest:3517` (kịch bản #17) [NOT-HUB-0082] | Minor | Untested |
| 83 | `NOT-HUB-0083` | SignalR ContestLiveHub — Phát trực tiếp biến động bình chọn cho 2 người xem đồng thời trên kênh `contest:3518` (kịch bản #18) [NOT-HUB-0083] | Minor | Untested |
| 84 | `NOT-HUB-0084` | SignalR ContestLiveHub — Phát trực tiếp biến động bình chọn cho 3 người xem đồng thời trên kênh `contest:3519` (kịch bản #19) [NOT-HUB-0084] | Minor | Untested |
| 85 | `NOT-HUB-0085` | SignalR ContestLiveHub — Phát trực tiếp biến động bình chọn cho 4 người xem đồng thời trên kênh `contest:3520` (kịch bản #20) [NOT-HUB-0085] | Minor | Untested |
| 86 | `NOT-HUB-0086` | SignalR ContestLiveHub — Phát trực tiếp biến động bình chọn cho 5 người xem đồng thời trên kênh `contest:3521` (kịch bản #21) [NOT-HUB-0086] | Minor | Untested |
| 87 | `NOT-HUB-0087` | SignalR ContestLiveHub — Phát trực tiếp biến động bình chọn cho 6 người xem đồng thời trên kênh `contest:3522` (kịch bản #22) [NOT-HUB-0087] | Minor | Untested |
| 88 | `NOT-HUB-0088` | SignalR ContestLiveHub — Phát trực tiếp biến động bình chọn cho 7 người xem đồng thời trên kênh `contest:3523` (kịch bản #23) [NOT-HUB-0088] | Minor | Untested |
| 89 | `NOT-HUB-0089` | SignalR ContestLiveHub — Phát trực tiếp biến động bình chọn cho 2 người xem đồng thời trên kênh `contest:3524` (kịch bản #24) [NOT-HUB-0089] | Minor | Untested |
| 90 | `NOT-HUB-0090` | SignalR ContestLiveHub — Phát trực tiếp biến động bình chọn cho 3 người xem đồng thời trên kênh `contest:3525` (kịch bản #25) [NOT-HUB-0090] | Minor | Untested |
| 91 | `NOT-HUB-0091` | Readiness /health & Startup Bootstrap — Bảng chân trị /health [1/8]: WorkerReady=true, ImportReady=true, SQL=true -> HTTP 200 healthy [NOT-HUB-0091] | Critical | Untested |
| 92 | `NOT-HUB-0092` | Readiness /health & Startup Bootstrap — Bảng chân trị /health [2/8]: WorkerReady=false (RabbitMQ đứt), ImportReady=true, SQL=true -> HTTP 503 [NOT-HUB-0092] | Critical | Untested |
| 93 | `NOT-HUB-0093` | Readiness /health & Startup Bootstrap — Bảng chân trị /health [3/8]: WorkerReady=true, ImportReady=false (chưa import xong), SQL=true -> HTTP 503 [NOT-HUB-0093] | Critical | Untested |
| 94 | `NOT-HUB-0094` | Readiness /health & Startup Bootstrap — Bảng chân trị /health [4/8]: WorkerReady=true, ImportReady=true, SQL=false (mất kết nối DB) -> HTTP 503 [NOT-HUB-0094] | Critical | Untested |
| 95 | `NOT-HUB-0095` | Readiness /health & Startup Bootstrap — Bảng chân trị /health [5/8]: WorkerReady=false, ImportReady=false, SQL=true -> HTTP 503 [NOT-HUB-0095] | Major | Untested |
| 96 | `NOT-HUB-0096` | Readiness /health & Startup Bootstrap — Bảng chân trị /health [6/8]: WorkerReady=false, ImportReady=true, SQL=false -> HTTP 503 [NOT-HUB-0096] | Major | Untested |
| 97 | `NOT-HUB-0097` | Readiness /health & Startup Bootstrap — Bảng chân trị /health [7/8]: WorkerReady=true, ImportReady=false, SQL=false -> HTTP 503 [NOT-HUB-0097] | Major | Untested |
| 98 | `NOT-HUB-0098` | Readiness /health & Startup Bootstrap — Bảng chân trị /health [8/8]: Cả 3 điều kiện đều false -> HTTP 503 [NOT-HUB-0098] | Critical | Untested |
| 99 | `NOT-HUB-0099` | Readiness /health & Startup Bootstrap — Chuyển trạng thái động `/health`: 200 -> RabbitMQ rớt (503) -> RabbitMQ kết nối lại (200) [NOT-HUB-0099] | Critical | Untested |
| 100 | `NOT-HUB-0100` | Readiness /health & Startup Bootstrap — `/health` không yêu cầu xác thực và cũng không lỗi nếu client gửi kèm Bearer token hết hạn/rác [NOT-HUB-0100] | Major | Untested |
| 101 | `NOT-HUB-0101` | Readiness /health & Startup Bootstrap — Phản hồi 503 của `/health` tuân thủ chuẩn RFC 7807 `application/problem+json` và không lộ stack trace [NOT-HUB-0101] | Major | Untested |
| 102 | `NOT-HUB-0102` | Readiness /health & Startup Bootstrap — Ngắn mạch điều kiện `&&`: khi `workerStatus.IsReady == false`, `/health` trả 503 ngay mà không cần gõ `CanConnectAsync` vào SQL đang quá tải [NOT-HUB-0102] | Major | Untested |
| 103 | `NOT-HUB-0103` | Readiness /health & Startup Bootstrap — Startup Fail-Fast: thiếu `ConnectionStrings:NotificationConnection` -> ném `InvalidOperationException` ngay khi khởi động [NOT-HUB-0103] | Critical | Untested |
| 104 | `NOT-HUB-0104` | Readiness /health & Startup Bootstrap — Startup Fail-Fast: thiếu hoàn toàn `Jwt:Key` (null) -> `JwtKeyValidator.GetRequiredKey` chặn khởi động [NOT-HUB-0104] | Critical | Untested |
| 105 | `NOT-HUB-0105` | Readiness /health & Startup Bootstrap — Startup Fail-Fast: `Jwt:Key` chỉ có khoảng trắng -> chặn khởi động [NOT-HUB-0105] | Critical | Untested |
| 106 | `NOT-HUB-0106` | Readiness /health & Startup Bootstrap — Startup Fail-Fast: `Jwt:Key` ngắn 31 byte UTF-8 (dưới ngưỡng tối thiểu 32 byte cho HMAC-SHA256) -> chặn khởi động [NOT-HUB-0106] | Critical | Untested |
| 107 | `NOT-HUB-0107` | Readiness /health & Startup Bootstrap — Startup hợp lệ: `Jwt:Key` đúng biên tối thiểu 32 byte ASCII -> khởi động thành công [NOT-HUB-0107] | Major | Untested |
| 108 | `NOT-HUB-0108` | Readiness /health & Startup Bootstrap — Startup hợp lệ: `Jwt:Key` dài 64 byte -> khởi động thành công [NOT-HUB-0108] | Minor | Untested |
| 109 | `NOT-HUB-0109` | Readiness /health & Startup Bootstrap — Startup fallback: không cấu hình `Jwt:Issuer` và `Jwt:Audience` -> mặc định về `'JamesThewApi'` và `'JamesThewClient'` [NOT-HUB-0109] | Major | Untested |
| 110 | `NOT-HUB-0110` | Readiness /health & Startup Bootstrap — Bootstrap DDL Relational: tự tạo bảng `dbo.NotificationDeviceTokens` kèm unique index `IX_NotificationDeviceTokens_Token` nếu DB cũ chưa có [NOT-HUB-0110] | Critical | Untested |
| 111 | `NOT-HUB-0111` | Readiness /health & Startup Bootstrap — Bootstrap DDL Relational: tự tạo bảng `dbo.NotificationSchedules` kèm index `IX_NotificationSchedules_IsEnabled_Frequency` nếu chưa có [NOT-HUB-0111] | Critical | Untested |
| 112 | `NOT-HUB-0112` | Readiness /health & Startup Bootstrap — Bootstrap DDL Relational: tự bổ sung cột `Role` mặc định `'MEMBER'` vào `dbo.NotificationRecipients` nếu bảng cũ thiếu cột `Role` [NOT-HUB-0112] | Critical | Untested |
| 113 | `NOT-HUB-0113` | Readiness /health & Startup Bootstrap — Bootstrap DDL Idempotent: khởi động lại ứng dụng lần 2 trên DB đã có đủ bảng và index -> không lỗi trùng bảng/index [NOT-HUB-0113] | Critical | Untested |
| 114 | `NOT-HUB-0114` | Readiness /health & Startup Bootstrap — Ràng buộc Unique Index DB: chèn trực tiếp 2 dòng trùng `Token` vào `NotificationDeviceTokens` bị SQL từ chối [NOT-HUB-0114] | Major | Untested |
| 115 | `NOT-HUB-0115` | Readiness /health & Startup Bootstrap — Ràng buộc Filtered Unique Index DB: chèn 2 dòng trùng `EventKey` khác null vào `Notifications` bị chặn, nhưng cho phép nhiều dòng `EventKey = NULL` [NOT-HUB-0115] | Critical | Untested |
| 116 | `NOT-HUB-0116` | Readiness /health & Startup Bootstrap — Đăng ký đủ 3 `BackgroundService` trong DI container (`RabbitMqNotificationWorker`, `SubscriptionReminderWorker`, `RecurringNotificationWorker`) [NOT-HUB-0116] | Major | Untested |
| 117 | `NOT-HUB-0117` | Readiness /health & Startup Bootstrap — Đăng ký `NotificationWorkerStatus`, `IEmailDispatcher`, `IFirebaseMessagingTransport`, `IFirebasePushDispatcher` là Singleton và `NotificationApplicationService`, `NotificationEventProcessor` là Scoped [NOT-HUB-0117] | Critical | Untested |
| 118 | `NOT-HUB-0118` | Readiness /health & Startup Bootstrap — Kiểm tra độ bền probe `/health` dưới tải tuần tự & song song kịch bản #1 [NOT-HUB-0118] | Minor | Untested |
| 119 | `NOT-HUB-0119` | Readiness /health & Startup Bootstrap — Kiểm tra độ bền probe `/health` dưới tải tuần tự & song song kịch bản #2 [NOT-HUB-0119] | Minor | Untested |
| 120 | `NOT-HUB-0120` | Readiness /health & Startup Bootstrap — Kiểm tra độ bền probe `/health` dưới tải tuần tự & song song kịch bản #3 [NOT-HUB-0120] | Minor | Untested |
| 121 | `NOT-HUB-0121` | Readiness /health & Startup Bootstrap — Kiểm tra độ bền probe `/health` dưới tải tuần tự & song song kịch bản #4 [NOT-HUB-0121] | Minor | Untested |
| 122 | `NOT-HUB-0122` | Readiness /health & Startup Bootstrap — Kiểm tra độ bền probe `/health` dưới tải tuần tự & song song kịch bản #5 [NOT-HUB-0122] | Minor | Untested |
| 123 | `NOT-HUB-0123` | Readiness /health & Startup Bootstrap — Kiểm tra độ bền probe `/health` dưới tải tuần tự & song song kịch bản #6 [NOT-HUB-0123] | Minor | Untested |
| 124 | `NOT-HUB-0124` | Readiness /health & Startup Bootstrap — Kiểm tra độ bền probe `/health` dưới tải tuần tự & song song kịch bản #7 [NOT-HUB-0124] | Minor | Untested |
| 125 | `NOT-HUB-0125` | Readiness /health & Startup Bootstrap — Kiểm tra độ bền probe `/health` dưới tải tuần tự & song song kịch bản #8 [NOT-HUB-0125] | Minor | Untested |
| 126 | `NOT-HUB-0126` | Readiness /health & Startup Bootstrap — Kiểm tra độ bền probe `/health` dưới tải tuần tự & song song kịch bản #9 [NOT-HUB-0126] | Minor | Untested |
| 127 | `NOT-HUB-0127` | Readiness /health & Startup Bootstrap — Kiểm tra độ bền probe `/health` dưới tải tuần tự & song song kịch bản #10 [NOT-HUB-0127] | Minor | Untested |
| 128 | `NOT-HUB-0128` | Readiness /health & Startup Bootstrap — Kiểm tra độ bền probe `/health` dưới tải tuần tự & song song kịch bản #11 [NOT-HUB-0128] | Minor | Untested |
| 129 | `NOT-HUB-0129` | Readiness /health & Startup Bootstrap — Kiểm tra độ bền probe `/health` dưới tải tuần tự & song song kịch bản #12 [NOT-HUB-0129] | Minor | Untested |
| 130 | `NOT-HUB-0130` | Readiness /health & Startup Bootstrap — Kiểm tra độ bền probe `/health` dưới tải tuần tự & song song kịch bản #13 [NOT-HUB-0130] | Minor | Untested |

## Chi tiết test case (đủ 14 phần tử)

### 1. NOT-HUB-0001 — SignalR NotificationsHub — Negotiate POST `/hub/notifications/negotiate` không có token -> từ chối 401 Unauthorized [NOT-HUB-0001]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 1 |
| 2 | **ID/Mã kiểm thử** | NOT-HUB-0001 |
| 3 | **Tên kiểm thử** | SignalR NotificationsHub — Negotiate POST `/hub/notifications/negotiate` không có token -> từ chối 401 Unauthorized [NOT-HUB-0001] |
| 4 | **Mô tả kiểm thử** | Xác minh bảo mật kết nối, đàm phán token và phân phối thông báo thời gian thực trên `/hub/notifications`: Negotiate POST `/hub/notifications/negotiate` không có token -> từ chối 401 Unauthorized. |
| 5 | **Môi trường kiểm thử** | Môi trường ASP.NET Core TestServer / WebSocket QA cho SignalR Hubs (`/hub/notifications`, `/hub/contests`) và `/health` probe; cấu hình JwtBearer với `ClockSkew = TimeSpan.Zero` và hook `OnMessageReceived` cho `access_token`; kiểm soát trực tiếp cờ `NotificationWorkerStatus` (`IsReady`, `LegacyImportReady`) và kết nối SQL. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo host NotificationService test với trạng thái phụ thuộc: Host sẵn sàng. 2) Thực hiện kết nối SignalR / gọi hub method / gửi HTTP probe: POST `/hub/notifications/negotiate` không gửi Bearer và không có `access_token`. 3) Ghi nhận kết quả handshake/negotiate, mã HTTP status hoặc ngoại lệ kết nối. 4) Kích hoạt phát sự kiện thử nghiệm và kiểm chứng cô lập kênh/nhóm: Đối chiếu trạng thái kết nối và các thông điệp `notificationReceived` ở từng client. 5) Đóng kết nối sạch sẽ và lưu trace kiểm thử đã loại bỏ JWT. |
| 7 | **Dữ liệu để kiểm thử** | Hub: `/hub/notifications`; Setup: Host sẵn sàng; Thao tác: POST `/hub/notifications/negotiate` không gửi Bearer và không có `access_token`. |
| 8 | **Kết quả mong đợi** | HTTP 401 Unauthorized do `[Authorize]` trên `NotificationsHub`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationsHub.OnConnectedAsync; Program.cs (OnMessageReceived/MapHub); NotificationApplicationService.PersistAndPushAsync. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 2. NOT-HUB-0002 — SignalR NotificationsHub — Negotiate với header `Authorization: Bearer <JWT Member 2001>` hợp lệ -> thành công 200 [NOT-HUB-0002]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 2 |
| 2 | **ID/Mã kiểm thử** | NOT-HUB-0002 |
| 3 | **Tên kiểm thử** | SignalR NotificationsHub — Negotiate với header `Authorization: Bearer <JWT Member 2001>` hợp lệ -> thành công 200 [NOT-HUB-0002] |
| 4 | **Mô tả kiểm thử** | Xác minh bảo mật kết nối, đàm phán token và phân phối thông báo thời gian thực trên `/hub/notifications`: Negotiate với header `Authorization: Bearer <JWT Member 2001>` hợp lệ -> thành công 200. |
| 5 | **Môi trường kiểm thử** | Môi trường ASP.NET Core TestServer / WebSocket QA cho SignalR Hubs (`/hub/notifications`, `/hub/contests`) và `/health` probe; cấu hình JwtBearer với `ClockSkew = TimeSpan.Zero` và hook `OnMessageReceived` cho `access_token`; kiểm soát trực tiếp cờ `NotificationWorkerStatus` (`IsReady`, `LegacyImportReady`) và kết nối SQL. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo host NotificationService test với trạng thái phụ thuộc: Host sẵn sàng. 2) Thực hiện kết nối SignalR / gọi hub method / gửi HTTP probe: POST `/hub/notifications/negotiate?negotiateVersion=1` kèm Bearer JWT User 2001. 3) Ghi nhận kết quả handshake/negotiate, mã HTTP status hoặc ngoại lệ kết nối. 4) Kích hoạt phát sự kiện thử nghiệm và kiểm chứng cô lập kênh/nhóm: Đối chiếu trạng thái kết nối và các thông điệp `notificationReceived` ở từng client. 5) Đóng kết nối sạch sẽ và lưu trace kiểm thử đã loại bỏ JWT. |
| 7 | **Dữ liệu để kiểm thử** | Hub: `/hub/notifications`; Setup: Host sẵn sàng; Thao tác: POST `/hub/notifications/negotiate?negotiateVersion=1` kèm Bearer JWT User 2001. |
| 8 | **Kết quả mong đợi** | HTTP 200 OK trả `connectionId`, `connectionToken` và danh sách transport. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationsHub.OnConnectedAsync; Program.cs (OnMessageReceived/MapHub); NotificationApplicationService.PersistAndPushAsync. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 3. NOT-HUB-0003 — SignalR NotificationsHub — Kết nối WebSocket `/hub/notifications?access_token=<JWT Member 2001>` qua query string -> thành công và tự join group `'2001'` [NOT-HUB-0003]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 3 |
| 2 | **ID/Mã kiểm thử** | NOT-HUB-0003 |
| 3 | **Tên kiểm thử** | SignalR NotificationsHub — Kết nối WebSocket `/hub/notifications?access_token=<JWT Member 2001>` qua query string -> thành công và tự join group `'2001'` [NOT-HUB-0003] |
| 4 | **Mô tả kiểm thử** | Xác minh bảo mật kết nối, đàm phán token và phân phối thông báo thời gian thực trên `/hub/notifications`: Kết nối WebSocket `/hub/notifications?access_token=<JWT Member 2001>` qua query string -> thành công và tự join group `'2001'`. |
| 5 | **Môi trường kiểm thử** | Môi trường ASP.NET Core TestServer / WebSocket QA cho SignalR Hubs (`/hub/notifications`, `/hub/contests`) và `/health` probe; cấu hình JwtBearer với `ClockSkew = TimeSpan.Zero` và hook `OnMessageReceived` cho `access_token`; kiểm soát trực tiếp cờ `NotificationWorkerStatus` (`IsReady`, `LegacyImportReady`) và kết nối SQL. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo host NotificationService test với trạng thái phụ thuộc: Host sẵn sàng. 2) Thực hiện kết nối SignalR / gọi hub method / gửi HTTP probe: Kết nối SignalR dùng `accessTokenFactory` truyền `?access_token=`. 3) Ghi nhận kết quả handshake/negotiate, mã HTTP status hoặc ngoại lệ kết nối. 4) Kích hoạt phát sự kiện thử nghiệm và kiểm chứng cô lập kênh/nhóm: Đối chiếu trạng thái kết nối và các thông điệp `notificationReceived` ở từng client. 5) Đóng kết nối sạch sẽ và lưu trace kiểm thử đã loại bỏ JWT. |
| 7 | **Dữ liệu để kiểm thử** | Hub: `/hub/notifications`; Setup: Host sẵn sàng; Thao tác: Kết nối SignalR dùng `accessTokenFactory` truyền `?access_token=`. |
| 8 | **Kết quả mong đợi** | `JwtBearerEvents.OnMessageReceived` trích xuất token thành công; `OnConnectedAsync` đưa `ConnectionId` vào đúng group `'2001'`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationsHub.OnConnectedAsync; Program.cs (OnMessageReceived/MapHub); NotificationApplicationService.PersistAndPushAsync. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 4. NOT-HUB-0004 — SignalR NotificationsHub — Kết nối `NotificationsHub` với JWT chỉ chứa claim OIDC `sub='2001'` (không có NameIdentifier) -> vẫn join đúng group `'2001'` [NOT-HUB-0004]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 4 |
| 2 | **ID/Mã kiểm thử** | NOT-HUB-0004 |
| 3 | **Tên kiểm thử** | SignalR NotificationsHub — Kết nối `NotificationsHub` với JWT chỉ chứa claim OIDC `sub='2001'` (không có NameIdentifier) -> vẫn join đúng group `'2001'` [NOT-HUB-0004] |
| 4 | **Mô tả kiểm thử** | Xác minh bảo mật kết nối, đàm phán token và phân phối thông báo thời gian thực trên `/hub/notifications`: Kết nối `NotificationsHub` với JWT chỉ chứa claim OIDC `sub='2001'` (không có NameIdentifier) -> vẫn join đúng group `'2001'`. |
| 5 | **Môi trường kiểm thử** | Môi trường ASP.NET Core TestServer / WebSocket QA cho SignalR Hubs (`/hub/notifications`, `/hub/contests`) và `/health` probe; cấu hình JwtBearer với `ClockSkew = TimeSpan.Zero` và hook `OnMessageReceived` cho `access_token`; kiểm soát trực tiếp cờ `NotificationWorkerStatus` (`IsReady`, `LegacyImportReady`) và kết nối SQL. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo host NotificationService test với trạng thái phụ thuộc: Host sẵn sàng. 2) Thực hiện kết nối SignalR / gọi hub method / gửi HTTP probe: Kết nối với JWT `sub='2001'`. 3) Ghi nhận kết quả handshake/negotiate, mã HTTP status hoặc ngoại lệ kết nối. 4) Kích hoạt phát sự kiện thử nghiệm và kiểm chứng cô lập kênh/nhóm: Đối chiếu trạng thái kết nối và các thông điệp `notificationReceived` ở từng client. 5) Đóng kết nối sạch sẽ và lưu trace kiểm thử đã loại bỏ JWT. |
| 7 | **Dữ liệu để kiểm thử** | Hub: `/hub/notifications`; Setup: Host sẵn sàng; Thao tác: Kết nối với JWT `sub='2001'`. |
| 8 | **Kết quả mong đợi** | Fallback `Context.User?.FindFirst("sub")` hoạt động chính xác, client nhận được sự kiện `notificationReceived` của User 2001. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationsHub.OnConnectedAsync; Program.cs (OnMessageReceived/MapHub); NotificationApplicationService.PersistAndPushAsync. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 5. NOT-HUB-0005 — SignalR NotificationsHub — Kết nối `NotificationsHub` với JWT của Member đã hết hạn VIP -> vẫn kết nối được để nhận thông báo nhắc gia hạn realtime [NOT-HUB-0005]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 5 |
| 2 | **ID/Mã kiểm thử** | NOT-HUB-0005 |
| 3 | **Tên kiểm thử** | SignalR NotificationsHub — Kết nối `NotificationsHub` với JWT của Member đã hết hạn VIP -> vẫn kết nối được để nhận thông báo nhắc gia hạn realtime [NOT-HUB-0005] |
| 4 | **Mô tả kiểm thử** | Xác minh bảo mật kết nối, đàm phán token và phân phối thông báo thời gian thực trên `/hub/notifications`: Kết nối `NotificationsHub` với JWT của Member đã hết hạn VIP -> vẫn kết nối được để nhận thông báo nhắc gia hạn realtime. |
| 5 | **Môi trường kiểm thử** | Môi trường ASP.NET Core TestServer / WebSocket QA cho SignalR Hubs (`/hub/notifications`, `/hub/contests`) và `/health` probe; cấu hình JwtBearer với `ClockSkew = TimeSpan.Zero` và hook `OnMessageReceived` cho `access_token`; kiểm soát trực tiếp cờ `NotificationWorkerStatus` (`IsReady`, `LegacyImportReady`) và kết nối SQL. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo host NotificationService test với trạng thái phụ thuộc: Host sẵn sàng. 2) Thực hiện kết nối SignalR / gọi hub method / gửi HTTP probe: Kết nối với JWT User 2003 (expired subscription). 3) Ghi nhận kết quả handshake/negotiate, mã HTTP status hoặc ngoại lệ kết nối. 4) Kích hoạt phát sự kiện thử nghiệm và kiểm chứng cô lập kênh/nhóm: Đối chiếu trạng thái kết nối và các thông điệp `notificationReceived` ở từng client. 5) Đóng kết nối sạch sẽ và lưu trace kiểm thử đã loại bỏ JWT. |
| 7 | **Dữ liệu để kiểm thử** | Hub: `/hub/notifications`; Setup: Host sẵn sàng; Thao tác: Kết nối với JWT User 2003 (expired subscription). |
| 8 | **Kết quả mong đợi** | Handshake thành công, join group `'2003'`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationsHub.OnConnectedAsync; Program.cs (OnMessageReceived/MapHub); NotificationApplicationService.PersistAndPushAsync. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 6. NOT-HUB-0006 — SignalR NotificationsHub — Kết nối `NotificationsHub` với JWT của Admin 9001 -> join group `'9001'` để nhận thông báo feedback realtime [NOT-HUB-0006]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 6 |
| 2 | **ID/Mã kiểm thử** | NOT-HUB-0006 |
| 3 | **Tên kiểm thử** | SignalR NotificationsHub — Kết nối `NotificationsHub` với JWT của Admin 9001 -> join group `'9001'` để nhận thông báo feedback realtime [NOT-HUB-0006] |
| 4 | **Mô tả kiểm thử** | Xác minh bảo mật kết nối, đàm phán token và phân phối thông báo thời gian thực trên `/hub/notifications`: Kết nối `NotificationsHub` với JWT của Admin 9001 -> join group `'9001'` để nhận thông báo feedback realtime. |
| 5 | **Môi trường kiểm thử** | Môi trường ASP.NET Core TestServer / WebSocket QA cho SignalR Hubs (`/hub/notifications`, `/hub/contests`) và `/health` probe; cấu hình JwtBearer với `ClockSkew = TimeSpan.Zero` và hook `OnMessageReceived` cho `access_token`; kiểm soát trực tiếp cờ `NotificationWorkerStatus` (`IsReady`, `LegacyImportReady`) và kết nối SQL. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo host NotificationService test với trạng thái phụ thuộc: Host sẵn sàng. 2) Thực hiện kết nối SignalR / gọi hub method / gửi HTTP probe: Kết nối với JWT Admin 9001. 3) Ghi nhận kết quả handshake/negotiate, mã HTTP status hoặc ngoại lệ kết nối. 4) Kích hoạt phát sự kiện thử nghiệm và kiểm chứng cô lập kênh/nhóm: Đối chiếu trạng thái kết nối và các thông điệp `notificationReceived` ở từng client. 5) Đóng kết nối sạch sẽ và lưu trace kiểm thử đã loại bỏ JWT. |
| 7 | **Dữ liệu để kiểm thử** | Hub: `/hub/notifications`; Setup: Host sẵn sàng; Thao tác: Kết nối với JWT Admin 9001. |
| 8 | **Kết quả mong đợi** | Handshake thành công, join group `'9001'`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationsHub.OnConnectedAsync; Program.cs (OnMessageReceived/MapHub); NotificationApplicationService.PersistAndPushAsync. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 7. NOT-HUB-0007 — SignalR NotificationsHub — Kết nối `NotificationsHub` với JWT của Chef 2004 -> join group `'2004'` [NOT-HUB-0007]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 7 |
| 2 | **ID/Mã kiểm thử** | NOT-HUB-0007 |
| 3 | **Tên kiểm thử** | SignalR NotificationsHub — Kết nối `NotificationsHub` với JWT của Chef 2004 -> join group `'2004'` [NOT-HUB-0007] |
| 4 | **Mô tả kiểm thử** | Xác minh bảo mật kết nối, đàm phán token và phân phối thông báo thời gian thực trên `/hub/notifications`: Kết nối `NotificationsHub` với JWT của Chef 2004 -> join group `'2004'`. |
| 5 | **Môi trường kiểm thử** | Môi trường ASP.NET Core TestServer / WebSocket QA cho SignalR Hubs (`/hub/notifications`, `/hub/contests`) và `/health` probe; cấu hình JwtBearer với `ClockSkew = TimeSpan.Zero` và hook `OnMessageReceived` cho `access_token`; kiểm soát trực tiếp cờ `NotificationWorkerStatus` (`IsReady`, `LegacyImportReady`) và kết nối SQL. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo host NotificationService test với trạng thái phụ thuộc: Host sẵn sàng. 2) Thực hiện kết nối SignalR / gọi hub method / gửi HTTP probe: Kết nối với JWT Chef 2004. 3) Ghi nhận kết quả handshake/negotiate, mã HTTP status hoặc ngoại lệ kết nối. 4) Kích hoạt phát sự kiện thử nghiệm và kiểm chứng cô lập kênh/nhóm: Đối chiếu trạng thái kết nối và các thông điệp `notificationReceived` ở từng client. 5) Đóng kết nối sạch sẽ và lưu trace kiểm thử đã loại bỏ JWT. |
| 7 | **Dữ liệu để kiểm thử** | Hub: `/hub/notifications`; Setup: Host sẵn sàng; Thao tác: Kết nối với JWT Chef 2004. |
| 8 | **Kết quả mong đợi** | Handshake thành công, join group `'2004'`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationsHub.OnConnectedAsync; Program.cs (OnMessageReceived/MapHub); NotificationApplicationService.PersistAndPushAsync. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 8. NOT-HUB-0008 — SignalR NotificationsHub — Từ chối kết nối khi `?access_token=` đã hết hạn đúng biên giây (`ClockSkew = TimeSpan.Zero`) [NOT-HUB-0008]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 8 |
| 2 | **ID/Mã kiểm thử** | NOT-HUB-0008 |
| 3 | **Tên kiểm thử** | SignalR NotificationsHub — Từ chối kết nối khi `?access_token=` đã hết hạn đúng biên giây (`ClockSkew = TimeSpan.Zero`) [NOT-HUB-0008] |
| 4 | **Mô tả kiểm thử** | Xác minh bảo mật kết nối, đàm phán token và phân phối thông báo thời gian thực trên `/hub/notifications`: Từ chối kết nối khi `?access_token=` đã hết hạn đúng biên giây (`ClockSkew = TimeSpan.Zero`). |
| 5 | **Môi trường kiểm thử** | Môi trường ASP.NET Core TestServer / WebSocket QA cho SignalR Hubs (`/hub/notifications`, `/hub/contests`) và `/health` probe; cấu hình JwtBearer với `ClockSkew = TimeSpan.Zero` và hook `OnMessageReceived` cho `access_token`; kiểm soát trực tiếp cờ `NotificationWorkerStatus` (`IsReady`, `LegacyImportReady`) và kết nối SQL. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo host NotificationService test với trạng thái phụ thuộc: Host sẵn sàng. 2) Thực hiện kết nối SignalR / gọi hub method / gửi HTTP probe: Negotiate/Connect với JWT `exp = UtcNow - 1s`. 3) Ghi nhận kết quả handshake/negotiate, mã HTTP status hoặc ngoại lệ kết nối. 4) Kích hoạt phát sự kiện thử nghiệm và kiểm chứng cô lập kênh/nhóm: Đối chiếu trạng thái kết nối và các thông điệp `notificationReceived` ở từng client. 5) Đóng kết nối sạch sẽ và lưu trace kiểm thử đã loại bỏ JWT. |
| 7 | **Dữ liệu để kiểm thử** | Hub: `/hub/notifications`; Setup: Host sẵn sàng; Thao tác: Negotiate/Connect với JWT `exp = UtcNow - 1s`. |
| 8 | **Kết quả mong đợi** | HTTP 401 Unauthorized; không mở được phiên WebSocket. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationsHub.OnConnectedAsync; Program.cs (OnMessageReceived/MapHub); NotificationApplicationService.PersistAndPushAsync. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 9. NOT-HUB-0009 — SignalR NotificationsHub — Từ chối kết nối khi `?access_token=` bị sửa chữ ký [NOT-HUB-0009]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 9 |
| 2 | **ID/Mã kiểm thử** | NOT-HUB-0009 |
| 3 | **Tên kiểm thử** | SignalR NotificationsHub — Từ chối kết nối khi `?access_token=` bị sửa chữ ký [NOT-HUB-0009] |
| 4 | **Mô tả kiểm thử** | Xác minh bảo mật kết nối, đàm phán token và phân phối thông báo thời gian thực trên `/hub/notifications`: Từ chối kết nối khi `?access_token=` bị sửa chữ ký. |
| 5 | **Môi trường kiểm thử** | Môi trường ASP.NET Core TestServer / WebSocket QA cho SignalR Hubs (`/hub/notifications`, `/hub/contests`) và `/health` probe; cấu hình JwtBearer với `ClockSkew = TimeSpan.Zero` và hook `OnMessageReceived` cho `access_token`; kiểm soát trực tiếp cờ `NotificationWorkerStatus` (`IsReady`, `LegacyImportReady`) và kết nối SQL. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo host NotificationService test với trạng thái phụ thuộc: Host sẵn sàng. 2) Thực hiện kết nối SignalR / gọi hub method / gửi HTTP probe: Connect với JWT sai signature. 3) Ghi nhận kết quả handshake/negotiate, mã HTTP status hoặc ngoại lệ kết nối. 4) Kích hoạt phát sự kiện thử nghiệm và kiểm chứng cô lập kênh/nhóm: Đối chiếu trạng thái kết nối và các thông điệp `notificationReceived` ở từng client. 5) Đóng kết nối sạch sẽ và lưu trace kiểm thử đã loại bỏ JWT. |
| 7 | **Dữ liệu để kiểm thử** | Hub: `/hub/notifications`; Setup: Host sẵn sàng; Thao tác: Connect với JWT sai signature. |
| 8 | **Kết quả mong đợi** | HTTP 401 Unauthorized. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationsHub.OnConnectedAsync; Program.cs (OnMessageReceived/MapHub); NotificationApplicationService.PersistAndPushAsync. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 10. NOT-HUB-0010 — SignalR NotificationsHub — Từ chối kết nối khi `?access_token=` sai Issuer [NOT-HUB-0010]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 10 |
| 2 | **ID/Mã kiểm thử** | NOT-HUB-0010 |
| 3 | **Tên kiểm thử** | SignalR NotificationsHub — Từ chối kết nối khi `?access_token=` sai Issuer [NOT-HUB-0010] |
| 4 | **Mô tả kiểm thử** | Xác minh bảo mật kết nối, đàm phán token và phân phối thông báo thời gian thực trên `/hub/notifications`: Từ chối kết nối khi `?access_token=` sai Issuer. |
| 5 | **Môi trường kiểm thử** | Môi trường ASP.NET Core TestServer / WebSocket QA cho SignalR Hubs (`/hub/notifications`, `/hub/contests`) và `/health` probe; cấu hình JwtBearer với `ClockSkew = TimeSpan.Zero` và hook `OnMessageReceived` cho `access_token`; kiểm soát trực tiếp cờ `NotificationWorkerStatus` (`IsReady`, `LegacyImportReady`) và kết nối SQL. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo host NotificationService test với trạng thái phụ thuộc: Host sẵn sàng. 2) Thực hiện kết nối SignalR / gọi hub method / gửi HTTP probe: Connect với JWT `iss='WrongIssuer'`. 3) Ghi nhận kết quả handshake/negotiate, mã HTTP status hoặc ngoại lệ kết nối. 4) Kích hoạt phát sự kiện thử nghiệm và kiểm chứng cô lập kênh/nhóm: Đối chiếu trạng thái kết nối và các thông điệp `notificationReceived` ở từng client. 5) Đóng kết nối sạch sẽ và lưu trace kiểm thử đã loại bỏ JWT. |
| 7 | **Dữ liệu để kiểm thử** | Hub: `/hub/notifications`; Setup: Host sẵn sàng; Thao tác: Connect với JWT `iss='WrongIssuer'`. |
| 8 | **Kết quả mong đợi** | HTTP 401 Unauthorized. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationsHub.OnConnectedAsync; Program.cs (OnMessageReceived/MapHub); NotificationApplicationService.PersistAndPushAsync. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 11. NOT-HUB-0011 — SignalR NotificationsHub — Từ chối kết nối khi `?access_token=` sai Audience [NOT-HUB-0011]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 11 |
| 2 | **ID/Mã kiểm thử** | NOT-HUB-0011 |
| 3 | **Tên kiểm thử** | SignalR NotificationsHub — Từ chối kết nối khi `?access_token=` sai Audience [NOT-HUB-0011] |
| 4 | **Mô tả kiểm thử** | Xác minh bảo mật kết nối, đàm phán token và phân phối thông báo thời gian thực trên `/hub/notifications`: Từ chối kết nối khi `?access_token=` sai Audience. |
| 5 | **Môi trường kiểm thử** | Môi trường ASP.NET Core TestServer / WebSocket QA cho SignalR Hubs (`/hub/notifications`, `/hub/contests`) và `/health` probe; cấu hình JwtBearer với `ClockSkew = TimeSpan.Zero` và hook `OnMessageReceived` cho `access_token`; kiểm soát trực tiếp cờ `NotificationWorkerStatus` (`IsReady`, `LegacyImportReady`) và kết nối SQL. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo host NotificationService test với trạng thái phụ thuộc: Host sẵn sàng. 2) Thực hiện kết nối SignalR / gọi hub method / gửi HTTP probe: Connect với JWT `aud='WrongAudience'`. 3) Ghi nhận kết quả handshake/negotiate, mã HTTP status hoặc ngoại lệ kết nối. 4) Kích hoạt phát sự kiện thử nghiệm và kiểm chứng cô lập kênh/nhóm: Đối chiếu trạng thái kết nối và các thông điệp `notificationReceived` ở từng client. 5) Đóng kết nối sạch sẽ và lưu trace kiểm thử đã loại bỏ JWT. |
| 7 | **Dữ liệu để kiểm thử** | Hub: `/hub/notifications`; Setup: Host sẵn sàng; Thao tác: Connect với JWT `aud='WrongAudience'`. |
| 8 | **Kết quả mong đợi** | HTTP 401 Unauthorized. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationsHub.OnConnectedAsync; Program.cs (OnMessageReceived/MapHub); NotificationApplicationService.PersistAndPushAsync. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 12. NOT-HUB-0012 — SignalR NotificationsHub — Bảo mật phạm vi `OnMessageReceived`: truyền `?access_token=` vào `/api/notifications` (ngoài `/hub/notifications`) bị từ chối 401 [NOT-HUB-0012]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 12 |
| 2 | **ID/Mã kiểm thử** | NOT-HUB-0012 |
| 3 | **Tên kiểm thử** | SignalR NotificationsHub — Bảo mật phạm vi `OnMessageReceived`: truyền `?access_token=` vào `/api/notifications` (ngoài `/hub/notifications`) bị từ chối 401 [NOT-HUB-0012] |
| 4 | **Mô tả kiểm thử** | Xác minh bảo mật kết nối, đàm phán token và phân phối thông báo thời gian thực trên `/hub/notifications`: Bảo mật phạm vi `OnMessageReceived`: truyền `?access_token=` vào `/api/notifications` (ngoài `/hub/notifications`) bị từ chối 401. |
| 5 | **Môi trường kiểm thử** | Môi trường ASP.NET Core TestServer / WebSocket QA cho SignalR Hubs (`/hub/notifications`, `/hub/contests`) và `/health` probe; cấu hình JwtBearer với `ClockSkew = TimeSpan.Zero` và hook `OnMessageReceived` cho `access_token`; kiểm soát trực tiếp cờ `NotificationWorkerStatus` (`IsReady`, `LegacyImportReady`) và kết nối SQL. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo host NotificationService test với trạng thái phụ thuộc: Host sẵn sàng. 2) Thực hiện kết nối SignalR / gọi hub method / gửi HTTP probe: GET `/api/notifications?access_token=<JWT hợp lệ>` không có header Authorization. 3) Ghi nhận kết quả handshake/negotiate, mã HTTP status hoặc ngoại lệ kết nối. 4) Kích hoạt phát sự kiện thử nghiệm và kiểm chứng cô lập kênh/nhóm: Đối chiếu trạng thái kết nối và các thông điệp `notificationReceived` ở từng client. 5) Đóng kết nối sạch sẽ và lưu trace kiểm thử đã loại bỏ JWT. |
| 7 | **Dữ liệu để kiểm thử** | Hub: `/hub/notifications`; Setup: Host sẵn sàng; Thao tác: GET `/api/notifications?access_token=<JWT hợp lệ>` không có header Authorization. |
| 8 | **Kết quả mong đợi** | `StartsWithSegments("/hub/notifications")` trả `false` -> HTTP 401 Unauthorized! |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationsHub.OnConnectedAsync; Program.cs (OnMessageReceived/MapHub); NotificationApplicationService.PersistAndPushAsync. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 13. NOT-HUB-0013 — SignalR NotificationsHub — Bảo mật phạm vi `OnMessageReceived`: truyền `?access_token=` vào `/hub/notifications-fake` không bị lọt segment prefix [NOT-HUB-0013]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 13 |
| 2 | **ID/Mã kiểm thử** | NOT-HUB-0013 |
| 3 | **Tên kiểm thử** | SignalR NotificationsHub — Bảo mật phạm vi `OnMessageReceived`: truyền `?access_token=` vào `/hub/notifications-fake` không bị lọt segment prefix [NOT-HUB-0013] |
| 4 | **Mô tả kiểm thử** | Xác minh bảo mật kết nối, đàm phán token và phân phối thông báo thời gian thực trên `/hub/notifications`: Bảo mật phạm vi `OnMessageReceived`: truyền `?access_token=` vào `/hub/notifications-fake` không bị lọt segment prefix. |
| 5 | **Môi trường kiểm thử** | Môi trường ASP.NET Core TestServer / WebSocket QA cho SignalR Hubs (`/hub/notifications`, `/hub/contests`) và `/health` probe; cấu hình JwtBearer với `ClockSkew = TimeSpan.Zero` và hook `OnMessageReceived` cho `access_token`; kiểm soát trực tiếp cờ `NotificationWorkerStatus` (`IsReady`, `LegacyImportReady`) và kết nối SQL. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo host NotificationService test với trạng thái phụ thuộc: Host sẵn sàng. 2) Thực hiện kết nối SignalR / gọi hub method / gửi HTTP probe: GET `/hub/notifications-fake?access_token=<JWT>`. 3) Ghi nhận kết quả handshake/negotiate, mã HTTP status hoặc ngoại lệ kết nối. 4) Kích hoạt phát sự kiện thử nghiệm và kiểm chứng cô lập kênh/nhóm: Đối chiếu trạng thái kết nối và các thông điệp `notificationReceived` ở từng client. 5) Đóng kết nối sạch sẽ và lưu trace kiểm thử đã loại bỏ JWT. |
| 7 | **Dữ liệu để kiểm thử** | Hub: `/hub/notifications`; Setup: Host sẵn sàng; Thao tác: GET `/hub/notifications-fake?access_token=<JWT>`. |
| 8 | **Kết quả mong đợi** | `PathString.StartsWithSegments` so khớp theo segment nguyên vẹn (khác `string.StartsWith`) nên không nhận nhầm path giả! |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationsHub.OnConnectedAsync; Program.cs (OnMessageReceived/MapHub); NotificationApplicationService.PersistAndPushAsync. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 14. NOT-HUB-0014 — SignalR NotificationsHub — JWT hợp lệ chữ ký nhưng `sub='non-numeric'` -> kết nối không crash `OnConnectedAsync` và không join group nào [NOT-HUB-0014]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 14 |
| 2 | **ID/Mã kiểm thử** | NOT-HUB-0014 |
| 3 | **Tên kiểm thử** | SignalR NotificationsHub — JWT hợp lệ chữ ký nhưng `sub='non-numeric'` -> kết nối không crash `OnConnectedAsync` và không join group nào [NOT-HUB-0014] |
| 4 | **Mô tả kiểm thử** | Xác minh bảo mật kết nối, đàm phán token và phân phối thông báo thời gian thực trên `/hub/notifications`: JWT hợp lệ chữ ký nhưng `sub='non-numeric'` -> kết nối không crash `OnConnectedAsync` và không join group nào. |
| 5 | **Môi trường kiểm thử** | Môi trường ASP.NET Core TestServer / WebSocket QA cho SignalR Hubs (`/hub/notifications`, `/hub/contests`) và `/health` probe; cấu hình JwtBearer với `ClockSkew = TimeSpan.Zero` và hook `OnMessageReceived` cho `access_token`; kiểm soát trực tiếp cờ `NotificationWorkerStatus` (`IsReady`, `LegacyImportReady`) và kết nối SQL. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo host NotificationService test với trạng thái phụ thuộc: Host sẵn sàng. 2) Thực hiện kết nối SignalR / gọi hub method / gửi HTTP probe: Connect `/hub/notifications` với JWT `sub='abc'`. 3) Ghi nhận kết quả handshake/negotiate, mã HTTP status hoặc ngoại lệ kết nối. 4) Kích hoạt phát sự kiện thử nghiệm và kiểm chứng cô lập kênh/nhóm: Đối chiếu trạng thái kết nối và các thông điệp `notificationReceived` ở từng client. 5) Đóng kết nối sạch sẽ và lưu trace kiểm thử đã loại bỏ JWT. |
| 7 | **Dữ liệu để kiểm thử** | Hub: `/hub/notifications`; Setup: Host sẵn sàng; Thao tác: Connect `/hub/notifications` với JWT `sub='abc'`. |
| 8 | **Kết quả mong đợi** | `int.TryParse` trả `false` -> không gọi `Groups.AddToGroupAsync`, không văng ngoại lệ làm đứt tiến trình hub. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationsHub.OnConnectedAsync; Program.cs (OnMessageReceived/MapHub); NotificationApplicationService.PersistAndPushAsync. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 15. NOT-HUB-0015 — SignalR NotificationsHub — JWT hợp lệ chữ ký nhưng thiếu cả `NameIdentifier` lẫn `sub` -> không crash và không nhận thông báo của bất kỳ ai [NOT-HUB-0015]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 15 |
| 2 | **ID/Mã kiểm thử** | NOT-HUB-0015 |
| 3 | **Tên kiểm thử** | SignalR NotificationsHub — JWT hợp lệ chữ ký nhưng thiếu cả `NameIdentifier` lẫn `sub` -> không crash và không nhận thông báo của bất kỳ ai [NOT-HUB-0015] |
| 4 | **Mô tả kiểm thử** | Xác minh bảo mật kết nối, đàm phán token và phân phối thông báo thời gian thực trên `/hub/notifications`: JWT hợp lệ chữ ký nhưng thiếu cả `NameIdentifier` lẫn `sub` -> không crash và không nhận thông báo của bất kỳ ai. |
| 5 | **Môi trường kiểm thử** | Môi trường ASP.NET Core TestServer / WebSocket QA cho SignalR Hubs (`/hub/notifications`, `/hub/contests`) và `/health` probe; cấu hình JwtBearer với `ClockSkew = TimeSpan.Zero` và hook `OnMessageReceived` cho `access_token`; kiểm soát trực tiếp cờ `NotificationWorkerStatus` (`IsReady`, `LegacyImportReady`) và kết nối SQL. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo host NotificationService test với trạng thái phụ thuộc: Host sẵn sàng. 2) Thực hiện kết nối SignalR / gọi hub method / gửi HTTP probe: Connect với JWT chỉ có `role='MEMBER'`. 3) Ghi nhận kết quả handshake/negotiate, mã HTTP status hoặc ngoại lệ kết nối. 4) Kích hoạt phát sự kiện thử nghiệm và kiểm chứng cô lập kênh/nhóm: Đối chiếu trạng thái kết nối và các thông điệp `notificationReceived` ở từng client. 5) Đóng kết nối sạch sẽ và lưu trace kiểm thử đã loại bỏ JWT. |
| 7 | **Dữ liệu để kiểm thử** | Hub: `/hub/notifications`; Setup: Host sẵn sàng; Thao tác: Connect với JWT chỉ có `role='MEMBER'`. |
| 8 | **Kết quả mong đợi** | Kết nối không thuộc group user nào; khi hệ thống bắn thông báo cho User 2001 thì client này nhận 0 tin. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationsHub.OnConnectedAsync; Program.cs (OnMessageReceived/MapHub); NotificationApplicationService.PersistAndPushAsync. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 16. NOT-HUB-0016 — SignalR NotificationsHub — Cô lập kênh tuyệt đối: thông báo mới của User 2001 chỉ đẩy tới kết nối của User 2001, kết nối của User 2002 nhận 0 tin [NOT-HUB-0016]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 16 |
| 2 | **ID/Mã kiểm thử** | NOT-HUB-0016 |
| 3 | **Tên kiểm thử** | SignalR NotificationsHub — Cô lập kênh tuyệt đối: thông báo mới của User 2001 chỉ đẩy tới kết nối của User 2001, kết nối của User 2002 nhận 0 tin [NOT-HUB-0016] |
| 4 | **Mô tả kiểm thử** | Xác minh bảo mật kết nối, đàm phán token và phân phối thông báo thời gian thực trên `/hub/notifications`: Cô lập kênh tuyệt đối: thông báo mới của User 2001 chỉ đẩy tới kết nối của User 2001, kết nối của User 2002 nhận 0 tin. |
| 5 | **Môi trường kiểm thử** | Môi trường ASP.NET Core TestServer / WebSocket QA cho SignalR Hubs (`/hub/notifications`, `/hub/contests`) và `/health` probe; cấu hình JwtBearer với `ClockSkew = TimeSpan.Zero` và hook `OnMessageReceived` cho `access_token`; kiểm soát trực tiếp cờ `NotificationWorkerStatus` (`IsReady`, `LegacyImportReady`) và kết nối SQL. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo host NotificationService test với trạng thái phụ thuộc: User 2001 và User 2002 cùng đang kết nối `/hub/notifications`. 2) Thực hiện kết nối SignalR / gọi hub method / gửi HTTP probe: Gọi `PersistAndPushAsync` tạo 1 thông báo cho `UserId=2001`. 3) Ghi nhận kết quả handshake/negotiate, mã HTTP status hoặc ngoại lệ kết nối. 4) Kích hoạt phát sự kiện thử nghiệm và kiểm chứng cô lập kênh/nhóm: Đối chiếu trạng thái kết nối và các thông điệp `notificationReceived` ở từng client. 5) Đóng kết nối sạch sẽ và lưu trace kiểm thử đã loại bỏ JWT. |
| 7 | **Dữ liệu để kiểm thử** | Hub: `/hub/notifications`; Setup: User 2001 và User 2002 cùng đang kết nối `/hub/notifications`; Thao tác: Gọi `PersistAndPushAsync` tạo 1 thông báo cho `UserId=2001`. |
| 8 | **Kết quả mong đợi** | Client 2001 nhận đúng 1 sự kiện `notificationReceived` (`NotificationDto`); Client 2002 không nhận được gì. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationsHub.OnConnectedAsync; Program.cs (OnMessageReceived/MapHub); NotificationApplicationService.PersistAndPushAsync. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 17. NOT-HUB-0017 — SignalR NotificationsHub — Đồng bộ đa tab/đa thiết bị: User 2001 mở 3 tab trình duyệt cùng lúc đều nhận được `notificationReceived` [NOT-HUB-0017]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 17 |
| 2 | **ID/Mã kiểm thử** | NOT-HUB-0017 |
| 3 | **Tên kiểm thử** | SignalR NotificationsHub — Đồng bộ đa tab/đa thiết bị: User 2001 mở 3 tab trình duyệt cùng lúc đều nhận được `notificationReceived` [NOT-HUB-0017] |
| 4 | **Mô tả kiểm thử** | Xác minh bảo mật kết nối, đàm phán token và phân phối thông báo thời gian thực trên `/hub/notifications`: Đồng bộ đa tab/đa thiết bị: User 2001 mở 3 tab trình duyệt cùng lúc đều nhận được `notificationReceived`. |
| 5 | **Môi trường kiểm thử** | Môi trường ASP.NET Core TestServer / WebSocket QA cho SignalR Hubs (`/hub/notifications`, `/hub/contests`) và `/health` probe; cấu hình JwtBearer với `ClockSkew = TimeSpan.Zero` và hook `OnMessageReceived` cho `access_token`; kiểm soát trực tiếp cờ `NotificationWorkerStatus` (`IsReady`, `LegacyImportReady`) và kết nối SQL. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo host NotificationService test với trạng thái phụ thuộc: 3 kết nối SignalR độc lập cùng mang JWT User 2001. 2) Thực hiện kết nối SignalR / gọi hub method / gửi HTTP probe: Tạo 1 thông báo mới cho User 2001. 3) Ghi nhận kết quả handshake/negotiate, mã HTTP status hoặc ngoại lệ kết nối. 4) Kích hoạt phát sự kiện thử nghiệm và kiểm chứng cô lập kênh/nhóm: Đối chiếu trạng thái kết nối và các thông điệp `notificationReceived` ở từng client. 5) Đóng kết nối sạch sẽ và lưu trace kiểm thử đã loại bỏ JWT. |
| 7 | **Dữ liệu để kiểm thử** | Hub: `/hub/notifications`; Setup: 3 kết nối SignalR độc lập cùng mang JWT User 2001; Thao tác: Tạo 1 thông báo mới cho User 2001. |
| 8 | **Kết quả mong đợi** | Cả 3 kết nối trong group `'2001'` đều nhận đồng thời payload `NotificationDto`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationsHub.OnConnectedAsync; Program.cs (OnMessageReceived/MapHub); NotificationApplicationService.PersistAndPushAsync. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 18. NOT-HUB-0018 — SignalR NotificationsHub — Đóng 1 tab của User 2001 không làm mất luồng nhận realtime trên tab thứ 2 đang mở [NOT-HUB-0018]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 18 |
| 2 | **ID/Mã kiểm thử** | NOT-HUB-0018 |
| 3 | **Tên kiểm thử** | SignalR NotificationsHub — Đóng 1 tab của User 2001 không làm mất luồng nhận realtime trên tab thứ 2 đang mở [NOT-HUB-0018] |
| 4 | **Mô tả kiểm thử** | Xác minh bảo mật kết nối, đàm phán token và phân phối thông báo thời gian thực trên `/hub/notifications`: Đóng 1 tab của User 2001 không làm mất luồng nhận realtime trên tab thứ 2 đang mở. |
| 5 | **Môi trường kiểm thử** | Môi trường ASP.NET Core TestServer / WebSocket QA cho SignalR Hubs (`/hub/notifications`, `/hub/contests`) và `/health` probe; cấu hình JwtBearer với `ClockSkew = TimeSpan.Zero` và hook `OnMessageReceived` cho `access_token`; kiểm soát trực tiếp cờ `NotificationWorkerStatus` (`IsReady`, `LegacyImportReady`) và kết nối SQL. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo host NotificationService test với trạng thái phụ thuộc: User 2001 mở Tab A và Tab B; đóng kết nối Tab A. 2) Thực hiện kết nối SignalR / gọi hub method / gửi HTTP probe: Tạo thông báo mới cho User 2001. 3) Ghi nhận kết quả handshake/negotiate, mã HTTP status hoặc ngoại lệ kết nối. 4) Kích hoạt phát sự kiện thử nghiệm và kiểm chứng cô lập kênh/nhóm: Đối chiếu trạng thái kết nối và các thông điệp `notificationReceived` ở từng client. 5) Đóng kết nối sạch sẽ và lưu trace kiểm thử đã loại bỏ JWT. |
| 7 | **Dữ liệu để kiểm thử** | Hub: `/hub/notifications`; Setup: User 2001 mở Tab A và Tab B; đóng kết nối Tab A; Thao tác: Tạo thông báo mới cho User 2001. |
| 8 | **Kết quả mong đợi** | Tab B vẫn nhận sự kiện `notificationReceived` bình thường. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationsHub.OnConnectedAsync; Program.cs (OnMessageReceived/MapHub); NotificationApplicationService.PersistAndPushAsync. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 19. NOT-HUB-0019 — SignalR NotificationsHub — NotificationsHub không phơi bày bất kỳ hub method nào cho phép client tự gọi để join trộm sang group của UserId khác [NOT-HUB-0019]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 19 |
| 2 | **ID/Mã kiểm thử** | NOT-HUB-0019 |
| 3 | **Tên kiểm thử** | SignalR NotificationsHub — NotificationsHub không phơi bày bất kỳ hub method nào cho phép client tự gọi để join trộm sang group của UserId khác [NOT-HUB-0019] |
| 4 | **Mô tả kiểm thử** | Xác minh bảo mật kết nối, đàm phán token và phân phối thông báo thời gian thực trên `/hub/notifications`: NotificationsHub không phơi bày bất kỳ hub method nào cho phép client tự gọi để join trộm sang group của UserId khác. |
| 5 | **Môi trường kiểm thử** | Môi trường ASP.NET Core TestServer / WebSocket QA cho SignalR Hubs (`/hub/notifications`, `/hub/contests`) và `/health` probe; cấu hình JwtBearer với `ClockSkew = TimeSpan.Zero` và hook `OnMessageReceived` cho `access_token`; kiểm soát trực tiếp cờ `NotificationWorkerStatus` (`IsReady`, `LegacyImportReady`) và kết nối SQL. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo host NotificationService test với trạng thái phụ thuộc: Client User 2001 đã kết nối thành công. 2) Thực hiện kết nối SignalR / gọi hub method / gửi HTTP probe: Thử invoke các tên hàm đoán mò `JoinGroup('2002')` / `JoinUserChannel(2002)`. 3) Ghi nhận kết quả handshake/negotiate, mã HTTP status hoặc ngoại lệ kết nối. 4) Kích hoạt phát sự kiện thử nghiệm và kiểm chứng cô lập kênh/nhóm: Đối chiếu trạng thái kết nối và các thông điệp `notificationReceived` ở từng client. 5) Đóng kết nối sạch sẽ và lưu trace kiểm thử đã loại bỏ JWT. |
| 7 | **Dữ liệu để kiểm thử** | Hub: `/hub/notifications`; Setup: Client User 2001 đã kết nối thành công; Thao tác: Thử invoke các tên hàm đoán mò `JoinGroup('2002')` / `JoinUserChannel(2002)`. |
| 8 | **Kết quả mong đợi** | Hub từ chối với lỗi method does not exist; User 2001 không có cách nào nghe lén group `'2002'`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationsHub.OnConnectedAsync; Program.cs (OnMessageReceived/MapHub); NotificationApplicationService.PersistAndPushAsync. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 20. NOT-HUB-0020 — SignalR NotificationsHub — Cấu trúc payload sự kiện `notificationReceived` khớp 100% với `NotificationDto` (có `NotificationId > 0` và không lộ `EventKey`) [NOT-HUB-0020]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 20 |
| 2 | **ID/Mã kiểm thử** | NOT-HUB-0020 |
| 3 | **Tên kiểm thử** | SignalR NotificationsHub — Cấu trúc payload sự kiện `notificationReceived` khớp 100% với `NotificationDto` (có `NotificationId > 0` và không lộ `EventKey`) [NOT-HUB-0020] |
| 4 | **Mô tả kiểm thử** | Xác minh bảo mật kết nối, đàm phán token và phân phối thông báo thời gian thực trên `/hub/notifications`: Cấu trúc payload sự kiện `notificationReceived` khớp 100% với `NotificationDto` (có `NotificationId > 0` và không lộ `EventKey`). |
| 5 | **Môi trường kiểm thử** | Môi trường ASP.NET Core TestServer / WebSocket QA cho SignalR Hubs (`/hub/notifications`, `/hub/contests`) và `/health` probe; cấu hình JwtBearer với `ClockSkew = TimeSpan.Zero` và hook `OnMessageReceived` cho `access_token`; kiểm soát trực tiếp cờ `NotificationWorkerStatus` (`IsReady`, `LegacyImportReady`) và kết nối SQL. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo host NotificationService test với trạng thái phụ thuộc: User 2001 đang kết nối. 2) Thực hiện kết nối SignalR / gọi hub method / gửi HTTP probe: Admin gửi broadcast tới User 2001. 3) Ghi nhận kết quả handshake/negotiate, mã HTTP status hoặc ngoại lệ kết nối. 4) Kích hoạt phát sự kiện thử nghiệm và kiểm chứng cô lập kênh/nhóm: Đối chiếu trạng thái kết nối và các thông điệp `notificationReceived` ở từng client. 5) Đóng kết nối sạch sẽ và lưu trace kiểm thử đã loại bỏ JWT. |
| 7 | **Dữ liệu để kiểm thử** | Hub: `/hub/notifications`; Setup: User 2001 đang kết nối; Thao tác: Admin gửi broadcast tới User 2001. |
| 8 | **Kết quả mong đợi** | Object nhận trên client có đủ `notificationId`, `userId=2001`, `title`, `message`, `targetUrl`, `isRead=false`, `createdAt` (UTC), không có `eventKey`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationsHub.OnConnectedAsync; Program.cs (OnMessageReceived/MapHub); NotificationApplicationService.PersistAndPushAsync. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 21. NOT-HUB-0021 — SignalR NotificationsHub — Kịch bản đẩy realtime `notificationReceived` #1 từ nguồn sự kiện thứ 2 [NOT-HUB-0021]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 21 |
| 2 | **ID/Mã kiểm thử** | NOT-HUB-0021 |
| 3 | **Tên kiểm thử** | SignalR NotificationsHub — Kịch bản đẩy realtime `notificationReceived` #1 từ nguồn sự kiện thứ 2 [NOT-HUB-0021] |
| 4 | **Mô tả kiểm thử** | Xác minh bảo mật kết nối, đàm phán token và phân phối thông báo thời gian thực trên `/hub/notifications`: Kịch bản đẩy realtime `notificationReceived` #1 từ nguồn sự kiện thứ 2. |
| 5 | **Môi trường kiểm thử** | Môi trường ASP.NET Core TestServer / WebSocket QA cho SignalR Hubs (`/hub/notifications`, `/hub/contests`) và `/health` probe; cấu hình JwtBearer với `ClockSkew = TimeSpan.Zero` và hook `OnMessageReceived` cho `access_token`; kiểm soát trực tiếp cờ `NotificationWorkerStatus` (`IsReady`, `LegacyImportReady`) và kết nối SQL. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo host NotificationService test với trạng thái phụ thuộc: User 2002 đang kết nối qua `?access_token=`. 2) Thực hiện kết nối SignalR / gọi hub method / gửi HTTP probe: Phát sinh thông báo từ nguồn `Recipe Published` cho User 2002. 3) Ghi nhận kết quả handshake/negotiate, mã HTTP status hoặc ngoại lệ kết nối. 4) Kích hoạt phát sự kiện thử nghiệm và kiểm chứng cô lập kênh/nhóm: Đối chiếu trạng thái kết nối và các thông điệp `notificationReceived` ở từng client. 5) Đóng kết nối sạch sẽ và lưu trace kiểm thử đã loại bỏ JWT. |
| 7 | **Dữ liệu để kiểm thử** | Hub: `/hub/notifications`; Setup: User 2002 đang kết nối qua `?access_token=`; Thao tác: Phát sinh thông báo từ nguồn `Recipe Published` cho User 2002. |
| 8 | **Kết quả mong đợi** | Kết nối của User 2002 nhận đúng 1 gói tin `notificationReceived` ngay sau khi bản ghi SQL đã lưu thành công. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationsHub.OnConnectedAsync; Program.cs (OnMessageReceived/MapHub); NotificationApplicationService.PersistAndPushAsync. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 22. NOT-HUB-0022 — SignalR NotificationsHub — Kịch bản đẩy realtime `notificationReceived` #2 từ nguồn sự kiện thứ 3 [NOT-HUB-0022]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 22 |
| 2 | **ID/Mã kiểm thử** | NOT-HUB-0022 |
| 3 | **Tên kiểm thử** | SignalR NotificationsHub — Kịch bản đẩy realtime `notificationReceived` #2 từ nguồn sự kiện thứ 3 [NOT-HUB-0022] |
| 4 | **Mô tả kiểm thử** | Xác minh bảo mật kết nối, đàm phán token và phân phối thông báo thời gian thực trên `/hub/notifications`: Kịch bản đẩy realtime `notificationReceived` #2 từ nguồn sự kiện thứ 3. |
| 5 | **Môi trường kiểm thử** | Môi trường ASP.NET Core TestServer / WebSocket QA cho SignalR Hubs (`/hub/notifications`, `/hub/contests`) và `/health` probe; cấu hình JwtBearer với `ClockSkew = TimeSpan.Zero` và hook `OnMessageReceived` cho `access_token`; kiểm soát trực tiếp cờ `NotificationWorkerStatus` (`IsReady`, `LegacyImportReady`) và kết nối SQL. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo host NotificationService test với trạng thái phụ thuộc: User 2003 đang kết nối qua `Authorization Bearer`. 2) Thực hiện kết nối SignalR / gọi hub method / gửi HTTP probe: Phát sinh thông báo từ nguồn `Subscription Reminder` cho User 2003. 3) Ghi nhận kết quả handshake/negotiate, mã HTTP status hoặc ngoại lệ kết nối. 4) Kích hoạt phát sự kiện thử nghiệm và kiểm chứng cô lập kênh/nhóm: Đối chiếu trạng thái kết nối và các thông điệp `notificationReceived` ở từng client. 5) Đóng kết nối sạch sẽ và lưu trace kiểm thử đã loại bỏ JWT. |
| 7 | **Dữ liệu để kiểm thử** | Hub: `/hub/notifications`; Setup: User 2003 đang kết nối qua `Authorization Bearer`; Thao tác: Phát sinh thông báo từ nguồn `Subscription Reminder` cho User 2003. |
| 8 | **Kết quả mong đợi** | Kết nối của User 2003 nhận đúng 1 gói tin `notificationReceived` ngay sau khi bản ghi SQL đã lưu thành công. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationsHub.OnConnectedAsync; Program.cs (OnMessageReceived/MapHub); NotificationApplicationService.PersistAndPushAsync. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 23. NOT-HUB-0023 — SignalR NotificationsHub — Kịch bản đẩy realtime `notificationReceived` #3 từ nguồn sự kiện thứ 4 [NOT-HUB-0023]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 23 |
| 2 | **ID/Mã kiểm thử** | NOT-HUB-0023 |
| 3 | **Tên kiểm thử** | SignalR NotificationsHub — Kịch bản đẩy realtime `notificationReceived` #3 từ nguồn sự kiện thứ 4 [NOT-HUB-0023] |
| 4 | **Mô tả kiểm thử** | Xác minh bảo mật kết nối, đàm phán token và phân phối thông báo thời gian thực trên `/hub/notifications`: Kịch bản đẩy realtime `notificationReceived` #3 từ nguồn sự kiện thứ 4. |
| 5 | **Môi trường kiểm thử** | Môi trường ASP.NET Core TestServer / WebSocket QA cho SignalR Hubs (`/hub/notifications`, `/hub/contests`) và `/health` probe; cấu hình JwtBearer với `ClockSkew = TimeSpan.Zero` và hook `OnMessageReceived` cho `access_token`; kiểm soát trực tiếp cờ `NotificationWorkerStatus` (`IsReady`, `LegacyImportReady`) và kết nối SQL. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo host NotificationService test với trạng thái phụ thuộc: User 2004 đang kết nối qua `?access_token=`. 2) Thực hiện kết nối SignalR / gọi hub method / gửi HTTP probe: Phát sinh thông báo từ nguồn `Admin Broadcast` cho User 2004. 3) Ghi nhận kết quả handshake/negotiate, mã HTTP status hoặc ngoại lệ kết nối. 4) Kích hoạt phát sự kiện thử nghiệm và kiểm chứng cô lập kênh/nhóm: Đối chiếu trạng thái kết nối và các thông điệp `notificationReceived` ở từng client. 5) Đóng kết nối sạch sẽ và lưu trace kiểm thử đã loại bỏ JWT. |
| 7 | **Dữ liệu để kiểm thử** | Hub: `/hub/notifications`; Setup: User 2004 đang kết nối qua `?access_token=`; Thao tác: Phát sinh thông báo từ nguồn `Admin Broadcast` cho User 2004. |
| 8 | **Kết quả mong đợi** | Kết nối của User 2004 nhận đúng 1 gói tin `notificationReceived` ngay sau khi bản ghi SQL đã lưu thành công. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationsHub.OnConnectedAsync; Program.cs (OnMessageReceived/MapHub); NotificationApplicationService.PersistAndPushAsync. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 24. NOT-HUB-0024 — SignalR NotificationsHub — Kịch bản đẩy realtime `notificationReceived` #4 từ nguồn sự kiện thứ 5 [NOT-HUB-0024]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 24 |
| 2 | **ID/Mã kiểm thử** | NOT-HUB-0024 |
| 3 | **Tên kiểm thử** | SignalR NotificationsHub — Kịch bản đẩy realtime `notificationReceived` #4 từ nguồn sự kiện thứ 5 [NOT-HUB-0024] |
| 4 | **Mô tả kiểm thử** | Xác minh bảo mật kết nối, đàm phán token và phân phối thông báo thời gian thực trên `/hub/notifications`: Kịch bản đẩy realtime `notificationReceived` #4 từ nguồn sự kiện thứ 5. |
| 5 | **Môi trường kiểm thử** | Môi trường ASP.NET Core TestServer / WebSocket QA cho SignalR Hubs (`/hub/notifications`, `/hub/contests`) và `/health` probe; cấu hình JwtBearer với `ClockSkew = TimeSpan.Zero` và hook `OnMessageReceived` cho `access_token`; kiểm soát trực tiếp cờ `NotificationWorkerStatus` (`IsReady`, `LegacyImportReady`) và kết nối SQL. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo host NotificationService test với trạng thái phụ thuộc: User 2005 đang kết nối qua `Authorization Bearer`. 2) Thực hiện kết nối SignalR / gọi hub method / gửi HTTP probe: Phát sinh thông báo từ nguồn `Recipe Published` cho User 2005. 3) Ghi nhận kết quả handshake/negotiate, mã HTTP status hoặc ngoại lệ kết nối. 4) Kích hoạt phát sự kiện thử nghiệm và kiểm chứng cô lập kênh/nhóm: Đối chiếu trạng thái kết nối và các thông điệp `notificationReceived` ở từng client. 5) Đóng kết nối sạch sẽ và lưu trace kiểm thử đã loại bỏ JWT. |
| 7 | **Dữ liệu để kiểm thử** | Hub: `/hub/notifications`; Setup: User 2005 đang kết nối qua `Authorization Bearer`; Thao tác: Phát sinh thông báo từ nguồn `Recipe Published` cho User 2005. |
| 8 | **Kết quả mong đợi** | Kết nối của User 2005 nhận đúng 1 gói tin `notificationReceived` ngay sau khi bản ghi SQL đã lưu thành công. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationsHub.OnConnectedAsync; Program.cs (OnMessageReceived/MapHub); NotificationApplicationService.PersistAndPushAsync. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 25. NOT-HUB-0025 — SignalR NotificationsHub — Kịch bản đẩy realtime `notificationReceived` #5 từ nguồn sự kiện thứ 6 [NOT-HUB-0025]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 25 |
| 2 | **ID/Mã kiểm thử** | NOT-HUB-0025 |
| 3 | **Tên kiểm thử** | SignalR NotificationsHub — Kịch bản đẩy realtime `notificationReceived` #5 từ nguồn sự kiện thứ 6 [NOT-HUB-0025] |
| 4 | **Mô tả kiểm thử** | Xác minh bảo mật kết nối, đàm phán token và phân phối thông báo thời gian thực trên `/hub/notifications`: Kịch bản đẩy realtime `notificationReceived` #5 từ nguồn sự kiện thứ 6. |
| 5 | **Môi trường kiểm thử** | Môi trường ASP.NET Core TestServer / WebSocket QA cho SignalR Hubs (`/hub/notifications`, `/hub/contests`) và `/health` probe; cấu hình JwtBearer với `ClockSkew = TimeSpan.Zero` và hook `OnMessageReceived` cho `access_token`; kiểm soát trực tiếp cờ `NotificationWorkerStatus` (`IsReady`, `LegacyImportReady`) và kết nối SQL. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo host NotificationService test với trạng thái phụ thuộc: User 2001 đang kết nối qua `?access_token=`. 2) Thực hiện kết nối SignalR / gọi hub method / gửi HTTP probe: Phát sinh thông báo từ nguồn `Subscription Reminder` cho User 2001. 3) Ghi nhận kết quả handshake/negotiate, mã HTTP status hoặc ngoại lệ kết nối. 4) Kích hoạt phát sự kiện thử nghiệm và kiểm chứng cô lập kênh/nhóm: Đối chiếu trạng thái kết nối và các thông điệp `notificationReceived` ở từng client. 5) Đóng kết nối sạch sẽ và lưu trace kiểm thử đã loại bỏ JWT. |
| 7 | **Dữ liệu để kiểm thử** | Hub: `/hub/notifications`; Setup: User 2001 đang kết nối qua `?access_token=`; Thao tác: Phát sinh thông báo từ nguồn `Subscription Reminder` cho User 2001. |
| 8 | **Kết quả mong đợi** | Kết nối của User 2001 nhận đúng 1 gói tin `notificationReceived` ngay sau khi bản ghi SQL đã lưu thành công. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationsHub.OnConnectedAsync; Program.cs (OnMessageReceived/MapHub); NotificationApplicationService.PersistAndPushAsync. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 26. NOT-HUB-0026 — SignalR NotificationsHub — Kịch bản đẩy realtime `notificationReceived` #6 từ nguồn sự kiện thứ 1 [NOT-HUB-0026]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 26 |
| 2 | **ID/Mã kiểm thử** | NOT-HUB-0026 |
| 3 | **Tên kiểm thử** | SignalR NotificationsHub — Kịch bản đẩy realtime `notificationReceived` #6 từ nguồn sự kiện thứ 1 [NOT-HUB-0026] |
| 4 | **Mô tả kiểm thử** | Xác minh bảo mật kết nối, đàm phán token và phân phối thông báo thời gian thực trên `/hub/notifications`: Kịch bản đẩy realtime `notificationReceived` #6 từ nguồn sự kiện thứ 1. |
| 5 | **Môi trường kiểm thử** | Môi trường ASP.NET Core TestServer / WebSocket QA cho SignalR Hubs (`/hub/notifications`, `/hub/contests`) và `/health` probe; cấu hình JwtBearer với `ClockSkew = TimeSpan.Zero` và hook `OnMessageReceived` cho `access_token`; kiểm soát trực tiếp cờ `NotificationWorkerStatus` (`IsReady`, `LegacyImportReady`) và kết nối SQL. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo host NotificationService test với trạng thái phụ thuộc: User 2002 đang kết nối qua `Authorization Bearer`. 2) Thực hiện kết nối SignalR / gọi hub method / gửi HTTP probe: Phát sinh thông báo từ nguồn `Admin Broadcast` cho User 2002. 3) Ghi nhận kết quả handshake/negotiate, mã HTTP status hoặc ngoại lệ kết nối. 4) Kích hoạt phát sự kiện thử nghiệm và kiểm chứng cô lập kênh/nhóm: Đối chiếu trạng thái kết nối và các thông điệp `notificationReceived` ở từng client. 5) Đóng kết nối sạch sẽ và lưu trace kiểm thử đã loại bỏ JWT. |
| 7 | **Dữ liệu để kiểm thử** | Hub: `/hub/notifications`; Setup: User 2002 đang kết nối qua `Authorization Bearer`; Thao tác: Phát sinh thông báo từ nguồn `Admin Broadcast` cho User 2002. |
| 8 | **Kết quả mong đợi** | Kết nối của User 2002 nhận đúng 1 gói tin `notificationReceived` ngay sau khi bản ghi SQL đã lưu thành công. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationsHub.OnConnectedAsync; Program.cs (OnMessageReceived/MapHub); NotificationApplicationService.PersistAndPushAsync. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 27. NOT-HUB-0027 — SignalR NotificationsHub — Kịch bản đẩy realtime `notificationReceived` #7 từ nguồn sự kiện thứ 2 [NOT-HUB-0027]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 27 |
| 2 | **ID/Mã kiểm thử** | NOT-HUB-0027 |
| 3 | **Tên kiểm thử** | SignalR NotificationsHub — Kịch bản đẩy realtime `notificationReceived` #7 từ nguồn sự kiện thứ 2 [NOT-HUB-0027] |
| 4 | **Mô tả kiểm thử** | Xác minh bảo mật kết nối, đàm phán token và phân phối thông báo thời gian thực trên `/hub/notifications`: Kịch bản đẩy realtime `notificationReceived` #7 từ nguồn sự kiện thứ 2. |
| 5 | **Môi trường kiểm thử** | Môi trường ASP.NET Core TestServer / WebSocket QA cho SignalR Hubs (`/hub/notifications`, `/hub/contests`) và `/health` probe; cấu hình JwtBearer với `ClockSkew = TimeSpan.Zero` và hook `OnMessageReceived` cho `access_token`; kiểm soát trực tiếp cờ `NotificationWorkerStatus` (`IsReady`, `LegacyImportReady`) và kết nối SQL. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo host NotificationService test với trạng thái phụ thuộc: User 2003 đang kết nối qua `?access_token=`. 2) Thực hiện kết nối SignalR / gọi hub method / gửi HTTP probe: Phát sinh thông báo từ nguồn `Recipe Published` cho User 2003. 3) Ghi nhận kết quả handshake/negotiate, mã HTTP status hoặc ngoại lệ kết nối. 4) Kích hoạt phát sự kiện thử nghiệm và kiểm chứng cô lập kênh/nhóm: Đối chiếu trạng thái kết nối và các thông điệp `notificationReceived` ở từng client. 5) Đóng kết nối sạch sẽ và lưu trace kiểm thử đã loại bỏ JWT. |
| 7 | **Dữ liệu để kiểm thử** | Hub: `/hub/notifications`; Setup: User 2003 đang kết nối qua `?access_token=`; Thao tác: Phát sinh thông báo từ nguồn `Recipe Published` cho User 2003. |
| 8 | **Kết quả mong đợi** | Kết nối của User 2003 nhận đúng 1 gói tin `notificationReceived` ngay sau khi bản ghi SQL đã lưu thành công. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationsHub.OnConnectedAsync; Program.cs (OnMessageReceived/MapHub); NotificationApplicationService.PersistAndPushAsync. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 28. NOT-HUB-0028 — SignalR NotificationsHub — Kịch bản đẩy realtime `notificationReceived` #8 từ nguồn sự kiện thứ 3 [NOT-HUB-0028]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 28 |
| 2 | **ID/Mã kiểm thử** | NOT-HUB-0028 |
| 3 | **Tên kiểm thử** | SignalR NotificationsHub — Kịch bản đẩy realtime `notificationReceived` #8 từ nguồn sự kiện thứ 3 [NOT-HUB-0028] |
| 4 | **Mô tả kiểm thử** | Xác minh bảo mật kết nối, đàm phán token và phân phối thông báo thời gian thực trên `/hub/notifications`: Kịch bản đẩy realtime `notificationReceived` #8 từ nguồn sự kiện thứ 3. |
| 5 | **Môi trường kiểm thử** | Môi trường ASP.NET Core TestServer / WebSocket QA cho SignalR Hubs (`/hub/notifications`, `/hub/contests`) và `/health` probe; cấu hình JwtBearer với `ClockSkew = TimeSpan.Zero` và hook `OnMessageReceived` cho `access_token`; kiểm soát trực tiếp cờ `NotificationWorkerStatus` (`IsReady`, `LegacyImportReady`) và kết nối SQL. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo host NotificationService test với trạng thái phụ thuộc: User 2004 đang kết nối qua `Authorization Bearer`. 2) Thực hiện kết nối SignalR / gọi hub method / gửi HTTP probe: Phát sinh thông báo từ nguồn `Subscription Reminder` cho User 2004. 3) Ghi nhận kết quả handshake/negotiate, mã HTTP status hoặc ngoại lệ kết nối. 4) Kích hoạt phát sự kiện thử nghiệm và kiểm chứng cô lập kênh/nhóm: Đối chiếu trạng thái kết nối và các thông điệp `notificationReceived` ở từng client. 5) Đóng kết nối sạch sẽ và lưu trace kiểm thử đã loại bỏ JWT. |
| 7 | **Dữ liệu để kiểm thử** | Hub: `/hub/notifications`; Setup: User 2004 đang kết nối qua `Authorization Bearer`; Thao tác: Phát sinh thông báo từ nguồn `Subscription Reminder` cho User 2004. |
| 8 | **Kết quả mong đợi** | Kết nối của User 2004 nhận đúng 1 gói tin `notificationReceived` ngay sau khi bản ghi SQL đã lưu thành công. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationsHub.OnConnectedAsync; Program.cs (OnMessageReceived/MapHub); NotificationApplicationService.PersistAndPushAsync. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 29. NOT-HUB-0029 — SignalR NotificationsHub — Kịch bản đẩy realtime `notificationReceived` #9 từ nguồn sự kiện thứ 4 [NOT-HUB-0029]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 29 |
| 2 | **ID/Mã kiểm thử** | NOT-HUB-0029 |
| 3 | **Tên kiểm thử** | SignalR NotificationsHub — Kịch bản đẩy realtime `notificationReceived` #9 từ nguồn sự kiện thứ 4 [NOT-HUB-0029] |
| 4 | **Mô tả kiểm thử** | Xác minh bảo mật kết nối, đàm phán token và phân phối thông báo thời gian thực trên `/hub/notifications`: Kịch bản đẩy realtime `notificationReceived` #9 từ nguồn sự kiện thứ 4. |
| 5 | **Môi trường kiểm thử** | Môi trường ASP.NET Core TestServer / WebSocket QA cho SignalR Hubs (`/hub/notifications`, `/hub/contests`) và `/health` probe; cấu hình JwtBearer với `ClockSkew = TimeSpan.Zero` và hook `OnMessageReceived` cho `access_token`; kiểm soát trực tiếp cờ `NotificationWorkerStatus` (`IsReady`, `LegacyImportReady`) và kết nối SQL. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo host NotificationService test với trạng thái phụ thuộc: User 2005 đang kết nối qua `?access_token=`. 2) Thực hiện kết nối SignalR / gọi hub method / gửi HTTP probe: Phát sinh thông báo từ nguồn `Admin Broadcast` cho User 2005. 3) Ghi nhận kết quả handshake/negotiate, mã HTTP status hoặc ngoại lệ kết nối. 4) Kích hoạt phát sự kiện thử nghiệm và kiểm chứng cô lập kênh/nhóm: Đối chiếu trạng thái kết nối và các thông điệp `notificationReceived` ở từng client. 5) Đóng kết nối sạch sẽ và lưu trace kiểm thử đã loại bỏ JWT. |
| 7 | **Dữ liệu để kiểm thử** | Hub: `/hub/notifications`; Setup: User 2005 đang kết nối qua `?access_token=`; Thao tác: Phát sinh thông báo từ nguồn `Admin Broadcast` cho User 2005. |
| 8 | **Kết quả mong đợi** | Kết nối của User 2005 nhận đúng 1 gói tin `notificationReceived` ngay sau khi bản ghi SQL đã lưu thành công. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationsHub.OnConnectedAsync; Program.cs (OnMessageReceived/MapHub); NotificationApplicationService.PersistAndPushAsync. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 30. NOT-HUB-0030 — SignalR NotificationsHub — Kịch bản đẩy realtime `notificationReceived` #10 từ nguồn sự kiện thứ 5 [NOT-HUB-0030]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 30 |
| 2 | **ID/Mã kiểm thử** | NOT-HUB-0030 |
| 3 | **Tên kiểm thử** | SignalR NotificationsHub — Kịch bản đẩy realtime `notificationReceived` #10 từ nguồn sự kiện thứ 5 [NOT-HUB-0030] |
| 4 | **Mô tả kiểm thử** | Xác minh bảo mật kết nối, đàm phán token và phân phối thông báo thời gian thực trên `/hub/notifications`: Kịch bản đẩy realtime `notificationReceived` #10 từ nguồn sự kiện thứ 5. |
| 5 | **Môi trường kiểm thử** | Môi trường ASP.NET Core TestServer / WebSocket QA cho SignalR Hubs (`/hub/notifications`, `/hub/contests`) và `/health` probe; cấu hình JwtBearer với `ClockSkew = TimeSpan.Zero` và hook `OnMessageReceived` cho `access_token`; kiểm soát trực tiếp cờ `NotificationWorkerStatus` (`IsReady`, `LegacyImportReady`) và kết nối SQL. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo host NotificationService test với trạng thái phụ thuộc: User 2001 đang kết nối qua `Authorization Bearer`. 2) Thực hiện kết nối SignalR / gọi hub method / gửi HTTP probe: Phát sinh thông báo từ nguồn `Recipe Published` cho User 2001. 3) Ghi nhận kết quả handshake/negotiate, mã HTTP status hoặc ngoại lệ kết nối. 4) Kích hoạt phát sự kiện thử nghiệm và kiểm chứng cô lập kênh/nhóm: Đối chiếu trạng thái kết nối và các thông điệp `notificationReceived` ở từng client. 5) Đóng kết nối sạch sẽ và lưu trace kiểm thử đã loại bỏ JWT. |
| 7 | **Dữ liệu để kiểm thử** | Hub: `/hub/notifications`; Setup: User 2001 đang kết nối qua `Authorization Bearer`; Thao tác: Phát sinh thông báo từ nguồn `Recipe Published` cho User 2001. |
| 8 | **Kết quả mong đợi** | Kết nối của User 2001 nhận đúng 1 gói tin `notificationReceived` ngay sau khi bản ghi SQL đã lưu thành công. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationsHub.OnConnectedAsync; Program.cs (OnMessageReceived/MapHub); NotificationApplicationService.PersistAndPushAsync. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 31. NOT-HUB-0031 — SignalR NotificationsHub — Kịch bản đẩy realtime `notificationReceived` #11 từ nguồn sự kiện thứ 6 [NOT-HUB-0031]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 31 |
| 2 | **ID/Mã kiểm thử** | NOT-HUB-0031 |
| 3 | **Tên kiểm thử** | SignalR NotificationsHub — Kịch bản đẩy realtime `notificationReceived` #11 từ nguồn sự kiện thứ 6 [NOT-HUB-0031] |
| 4 | **Mô tả kiểm thử** | Xác minh bảo mật kết nối, đàm phán token và phân phối thông báo thời gian thực trên `/hub/notifications`: Kịch bản đẩy realtime `notificationReceived` #11 từ nguồn sự kiện thứ 6. |
| 5 | **Môi trường kiểm thử** | Môi trường ASP.NET Core TestServer / WebSocket QA cho SignalR Hubs (`/hub/notifications`, `/hub/contests`) và `/health` probe; cấu hình JwtBearer với `ClockSkew = TimeSpan.Zero` và hook `OnMessageReceived` cho `access_token`; kiểm soát trực tiếp cờ `NotificationWorkerStatus` (`IsReady`, `LegacyImportReady`) và kết nối SQL. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo host NotificationService test với trạng thái phụ thuộc: User 2002 đang kết nối qua `?access_token=`. 2) Thực hiện kết nối SignalR / gọi hub method / gửi HTTP probe: Phát sinh thông báo từ nguồn `Subscription Reminder` cho User 2002. 3) Ghi nhận kết quả handshake/negotiate, mã HTTP status hoặc ngoại lệ kết nối. 4) Kích hoạt phát sự kiện thử nghiệm và kiểm chứng cô lập kênh/nhóm: Đối chiếu trạng thái kết nối và các thông điệp `notificationReceived` ở từng client. 5) Đóng kết nối sạch sẽ và lưu trace kiểm thử đã loại bỏ JWT. |
| 7 | **Dữ liệu để kiểm thử** | Hub: `/hub/notifications`; Setup: User 2002 đang kết nối qua `?access_token=`; Thao tác: Phát sinh thông báo từ nguồn `Subscription Reminder` cho User 2002. |
| 8 | **Kết quả mong đợi** | Kết nối của User 2002 nhận đúng 1 gói tin `notificationReceived` ngay sau khi bản ghi SQL đã lưu thành công. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationsHub.OnConnectedAsync; Program.cs (OnMessageReceived/MapHub); NotificationApplicationService.PersistAndPushAsync. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 32. NOT-HUB-0032 — SignalR NotificationsHub — Kịch bản đẩy realtime `notificationReceived` #12 từ nguồn sự kiện thứ 1 [NOT-HUB-0032]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 32 |
| 2 | **ID/Mã kiểm thử** | NOT-HUB-0032 |
| 3 | **Tên kiểm thử** | SignalR NotificationsHub — Kịch bản đẩy realtime `notificationReceived` #12 từ nguồn sự kiện thứ 1 [NOT-HUB-0032] |
| 4 | **Mô tả kiểm thử** | Xác minh bảo mật kết nối, đàm phán token và phân phối thông báo thời gian thực trên `/hub/notifications`: Kịch bản đẩy realtime `notificationReceived` #12 từ nguồn sự kiện thứ 1. |
| 5 | **Môi trường kiểm thử** | Môi trường ASP.NET Core TestServer / WebSocket QA cho SignalR Hubs (`/hub/notifications`, `/hub/contests`) và `/health` probe; cấu hình JwtBearer với `ClockSkew = TimeSpan.Zero` và hook `OnMessageReceived` cho `access_token`; kiểm soát trực tiếp cờ `NotificationWorkerStatus` (`IsReady`, `LegacyImportReady`) và kết nối SQL. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo host NotificationService test với trạng thái phụ thuộc: User 2003 đang kết nối qua `Authorization Bearer`. 2) Thực hiện kết nối SignalR / gọi hub method / gửi HTTP probe: Phát sinh thông báo từ nguồn `Admin Broadcast` cho User 2003. 3) Ghi nhận kết quả handshake/negotiate, mã HTTP status hoặc ngoại lệ kết nối. 4) Kích hoạt phát sự kiện thử nghiệm và kiểm chứng cô lập kênh/nhóm: Đối chiếu trạng thái kết nối và các thông điệp `notificationReceived` ở từng client. 5) Đóng kết nối sạch sẽ và lưu trace kiểm thử đã loại bỏ JWT. |
| 7 | **Dữ liệu để kiểm thử** | Hub: `/hub/notifications`; Setup: User 2003 đang kết nối qua `Authorization Bearer`; Thao tác: Phát sinh thông báo từ nguồn `Admin Broadcast` cho User 2003. |
| 8 | **Kết quả mong đợi** | Kết nối của User 2003 nhận đúng 1 gói tin `notificationReceived` ngay sau khi bản ghi SQL đã lưu thành công. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationsHub.OnConnectedAsync; Program.cs (OnMessageReceived/MapHub); NotificationApplicationService.PersistAndPushAsync. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 33. NOT-HUB-0033 — SignalR NotificationsHub — Kịch bản đẩy realtime `notificationReceived` #13 từ nguồn sự kiện thứ 2 [NOT-HUB-0033]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 33 |
| 2 | **ID/Mã kiểm thử** | NOT-HUB-0033 |
| 3 | **Tên kiểm thử** | SignalR NotificationsHub — Kịch bản đẩy realtime `notificationReceived` #13 từ nguồn sự kiện thứ 2 [NOT-HUB-0033] |
| 4 | **Mô tả kiểm thử** | Xác minh bảo mật kết nối, đàm phán token và phân phối thông báo thời gian thực trên `/hub/notifications`: Kịch bản đẩy realtime `notificationReceived` #13 từ nguồn sự kiện thứ 2. |
| 5 | **Môi trường kiểm thử** | Môi trường ASP.NET Core TestServer / WebSocket QA cho SignalR Hubs (`/hub/notifications`, `/hub/contests`) và `/health` probe; cấu hình JwtBearer với `ClockSkew = TimeSpan.Zero` và hook `OnMessageReceived` cho `access_token`; kiểm soát trực tiếp cờ `NotificationWorkerStatus` (`IsReady`, `LegacyImportReady`) và kết nối SQL. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo host NotificationService test với trạng thái phụ thuộc: User 2004 đang kết nối qua `?access_token=`. 2) Thực hiện kết nối SignalR / gọi hub method / gửi HTTP probe: Phát sinh thông báo từ nguồn `Recipe Published` cho User 2004. 3) Ghi nhận kết quả handshake/negotiate, mã HTTP status hoặc ngoại lệ kết nối. 4) Kích hoạt phát sự kiện thử nghiệm và kiểm chứng cô lập kênh/nhóm: Đối chiếu trạng thái kết nối và các thông điệp `notificationReceived` ở từng client. 5) Đóng kết nối sạch sẽ và lưu trace kiểm thử đã loại bỏ JWT. |
| 7 | **Dữ liệu để kiểm thử** | Hub: `/hub/notifications`; Setup: User 2004 đang kết nối qua `?access_token=`; Thao tác: Phát sinh thông báo từ nguồn `Recipe Published` cho User 2004. |
| 8 | **Kết quả mong đợi** | Kết nối của User 2004 nhận đúng 1 gói tin `notificationReceived` ngay sau khi bản ghi SQL đã lưu thành công. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationsHub.OnConnectedAsync; Program.cs (OnMessageReceived/MapHub); NotificationApplicationService.PersistAndPushAsync. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 34. NOT-HUB-0034 — SignalR NotificationsHub — Kịch bản đẩy realtime `notificationReceived` #14 từ nguồn sự kiện thứ 3 [NOT-HUB-0034]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 34 |
| 2 | **ID/Mã kiểm thử** | NOT-HUB-0034 |
| 3 | **Tên kiểm thử** | SignalR NotificationsHub — Kịch bản đẩy realtime `notificationReceived` #14 từ nguồn sự kiện thứ 3 [NOT-HUB-0034] |
| 4 | **Mô tả kiểm thử** | Xác minh bảo mật kết nối, đàm phán token và phân phối thông báo thời gian thực trên `/hub/notifications`: Kịch bản đẩy realtime `notificationReceived` #14 từ nguồn sự kiện thứ 3. |
| 5 | **Môi trường kiểm thử** | Môi trường ASP.NET Core TestServer / WebSocket QA cho SignalR Hubs (`/hub/notifications`, `/hub/contests`) và `/health` probe; cấu hình JwtBearer với `ClockSkew = TimeSpan.Zero` và hook `OnMessageReceived` cho `access_token`; kiểm soát trực tiếp cờ `NotificationWorkerStatus` (`IsReady`, `LegacyImportReady`) và kết nối SQL. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo host NotificationService test với trạng thái phụ thuộc: User 2005 đang kết nối qua `Authorization Bearer`. 2) Thực hiện kết nối SignalR / gọi hub method / gửi HTTP probe: Phát sinh thông báo từ nguồn `Subscription Reminder` cho User 2005. 3) Ghi nhận kết quả handshake/negotiate, mã HTTP status hoặc ngoại lệ kết nối. 4) Kích hoạt phát sự kiện thử nghiệm và kiểm chứng cô lập kênh/nhóm: Đối chiếu trạng thái kết nối và các thông điệp `notificationReceived` ở từng client. 5) Đóng kết nối sạch sẽ và lưu trace kiểm thử đã loại bỏ JWT. |
| 7 | **Dữ liệu để kiểm thử** | Hub: `/hub/notifications`; Setup: User 2005 đang kết nối qua `Authorization Bearer`; Thao tác: Phát sinh thông báo từ nguồn `Subscription Reminder` cho User 2005. |
| 8 | **Kết quả mong đợi** | Kết nối của User 2005 nhận đúng 1 gói tin `notificationReceived` ngay sau khi bản ghi SQL đã lưu thành công. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationsHub.OnConnectedAsync; Program.cs (OnMessageReceived/MapHub); NotificationApplicationService.PersistAndPushAsync. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 35. NOT-HUB-0035 — SignalR NotificationsHub — Kịch bản đẩy realtime `notificationReceived` #15 từ nguồn sự kiện thứ 4 [NOT-HUB-0035]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 35 |
| 2 | **ID/Mã kiểm thử** | NOT-HUB-0035 |
| 3 | **Tên kiểm thử** | SignalR NotificationsHub — Kịch bản đẩy realtime `notificationReceived` #15 từ nguồn sự kiện thứ 4 [NOT-HUB-0035] |
| 4 | **Mô tả kiểm thử** | Xác minh bảo mật kết nối, đàm phán token và phân phối thông báo thời gian thực trên `/hub/notifications`: Kịch bản đẩy realtime `notificationReceived` #15 từ nguồn sự kiện thứ 4. |
| 5 | **Môi trường kiểm thử** | Môi trường ASP.NET Core TestServer / WebSocket QA cho SignalR Hubs (`/hub/notifications`, `/hub/contests`) và `/health` probe; cấu hình JwtBearer với `ClockSkew = TimeSpan.Zero` và hook `OnMessageReceived` cho `access_token`; kiểm soát trực tiếp cờ `NotificationWorkerStatus` (`IsReady`, `LegacyImportReady`) và kết nối SQL. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo host NotificationService test với trạng thái phụ thuộc: User 2001 đang kết nối qua `?access_token=`. 2) Thực hiện kết nối SignalR / gọi hub method / gửi HTTP probe: Phát sinh thông báo từ nguồn `Admin Broadcast` cho User 2001. 3) Ghi nhận kết quả handshake/negotiate, mã HTTP status hoặc ngoại lệ kết nối. 4) Kích hoạt phát sự kiện thử nghiệm và kiểm chứng cô lập kênh/nhóm: Đối chiếu trạng thái kết nối và các thông điệp `notificationReceived` ở từng client. 5) Đóng kết nối sạch sẽ và lưu trace kiểm thử đã loại bỏ JWT. |
| 7 | **Dữ liệu để kiểm thử** | Hub: `/hub/notifications`; Setup: User 2001 đang kết nối qua `?access_token=`; Thao tác: Phát sinh thông báo từ nguồn `Admin Broadcast` cho User 2001. |
| 8 | **Kết quả mong đợi** | Kết nối của User 2001 nhận đúng 1 gói tin `notificationReceived` ngay sau khi bản ghi SQL đã lưu thành công. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationsHub.OnConnectedAsync; Program.cs (OnMessageReceived/MapHub); NotificationApplicationService.PersistAndPushAsync. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 36. NOT-HUB-0036 — SignalR NotificationsHub — Kịch bản đẩy realtime `notificationReceived` #16 từ nguồn sự kiện thứ 5 [NOT-HUB-0036]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 36 |
| 2 | **ID/Mã kiểm thử** | NOT-HUB-0036 |
| 3 | **Tên kiểm thử** | SignalR NotificationsHub — Kịch bản đẩy realtime `notificationReceived` #16 từ nguồn sự kiện thứ 5 [NOT-HUB-0036] |
| 4 | **Mô tả kiểm thử** | Xác minh bảo mật kết nối, đàm phán token và phân phối thông báo thời gian thực trên `/hub/notifications`: Kịch bản đẩy realtime `notificationReceived` #16 từ nguồn sự kiện thứ 5. |
| 5 | **Môi trường kiểm thử** | Môi trường ASP.NET Core TestServer / WebSocket QA cho SignalR Hubs (`/hub/notifications`, `/hub/contests`) và `/health` probe; cấu hình JwtBearer với `ClockSkew = TimeSpan.Zero` và hook `OnMessageReceived` cho `access_token`; kiểm soát trực tiếp cờ `NotificationWorkerStatus` (`IsReady`, `LegacyImportReady`) và kết nối SQL. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo host NotificationService test với trạng thái phụ thuộc: User 2002 đang kết nối qua `Authorization Bearer`. 2) Thực hiện kết nối SignalR / gọi hub method / gửi HTTP probe: Phát sinh thông báo từ nguồn `Recipe Published` cho User 2002. 3) Ghi nhận kết quả handshake/negotiate, mã HTTP status hoặc ngoại lệ kết nối. 4) Kích hoạt phát sự kiện thử nghiệm và kiểm chứng cô lập kênh/nhóm: Đối chiếu trạng thái kết nối và các thông điệp `notificationReceived` ở từng client. 5) Đóng kết nối sạch sẽ và lưu trace kiểm thử đã loại bỏ JWT. |
| 7 | **Dữ liệu để kiểm thử** | Hub: `/hub/notifications`; Setup: User 2002 đang kết nối qua `Authorization Bearer`; Thao tác: Phát sinh thông báo từ nguồn `Recipe Published` cho User 2002. |
| 8 | **Kết quả mong đợi** | Kết nối của User 2002 nhận đúng 1 gói tin `notificationReceived` ngay sau khi bản ghi SQL đã lưu thành công. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationsHub.OnConnectedAsync; Program.cs (OnMessageReceived/MapHub); NotificationApplicationService.PersistAndPushAsync. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 37. NOT-HUB-0037 — SignalR NotificationsHub — Kịch bản đẩy realtime `notificationReceived` #17 từ nguồn sự kiện thứ 6 [NOT-HUB-0037]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 37 |
| 2 | **ID/Mã kiểm thử** | NOT-HUB-0037 |
| 3 | **Tên kiểm thử** | SignalR NotificationsHub — Kịch bản đẩy realtime `notificationReceived` #17 từ nguồn sự kiện thứ 6 [NOT-HUB-0037] |
| 4 | **Mô tả kiểm thử** | Xác minh bảo mật kết nối, đàm phán token và phân phối thông báo thời gian thực trên `/hub/notifications`: Kịch bản đẩy realtime `notificationReceived` #17 từ nguồn sự kiện thứ 6. |
| 5 | **Môi trường kiểm thử** | Môi trường ASP.NET Core TestServer / WebSocket QA cho SignalR Hubs (`/hub/notifications`, `/hub/contests`) và `/health` probe; cấu hình JwtBearer với `ClockSkew = TimeSpan.Zero` và hook `OnMessageReceived` cho `access_token`; kiểm soát trực tiếp cờ `NotificationWorkerStatus` (`IsReady`, `LegacyImportReady`) và kết nối SQL. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo host NotificationService test với trạng thái phụ thuộc: User 2003 đang kết nối qua `?access_token=`. 2) Thực hiện kết nối SignalR / gọi hub method / gửi HTTP probe: Phát sinh thông báo từ nguồn `Subscription Reminder` cho User 2003. 3) Ghi nhận kết quả handshake/negotiate, mã HTTP status hoặc ngoại lệ kết nối. 4) Kích hoạt phát sự kiện thử nghiệm và kiểm chứng cô lập kênh/nhóm: Đối chiếu trạng thái kết nối và các thông điệp `notificationReceived` ở từng client. 5) Đóng kết nối sạch sẽ và lưu trace kiểm thử đã loại bỏ JWT. |
| 7 | **Dữ liệu để kiểm thử** | Hub: `/hub/notifications`; Setup: User 2003 đang kết nối qua `?access_token=`; Thao tác: Phát sinh thông báo từ nguồn `Subscription Reminder` cho User 2003. |
| 8 | **Kết quả mong đợi** | Kết nối của User 2003 nhận đúng 1 gói tin `notificationReceived` ngay sau khi bản ghi SQL đã lưu thành công. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationsHub.OnConnectedAsync; Program.cs (OnMessageReceived/MapHub); NotificationApplicationService.PersistAndPushAsync. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 38. NOT-HUB-0038 — SignalR NotificationsHub — Kịch bản đẩy realtime `notificationReceived` #18 từ nguồn sự kiện thứ 1 [NOT-HUB-0038]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 38 |
| 2 | **ID/Mã kiểm thử** | NOT-HUB-0038 |
| 3 | **Tên kiểm thử** | SignalR NotificationsHub — Kịch bản đẩy realtime `notificationReceived` #18 từ nguồn sự kiện thứ 1 [NOT-HUB-0038] |
| 4 | **Mô tả kiểm thử** | Xác minh bảo mật kết nối, đàm phán token và phân phối thông báo thời gian thực trên `/hub/notifications`: Kịch bản đẩy realtime `notificationReceived` #18 từ nguồn sự kiện thứ 1. |
| 5 | **Môi trường kiểm thử** | Môi trường ASP.NET Core TestServer / WebSocket QA cho SignalR Hubs (`/hub/notifications`, `/hub/contests`) và `/health` probe; cấu hình JwtBearer với `ClockSkew = TimeSpan.Zero` và hook `OnMessageReceived` cho `access_token`; kiểm soát trực tiếp cờ `NotificationWorkerStatus` (`IsReady`, `LegacyImportReady`) và kết nối SQL. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo host NotificationService test với trạng thái phụ thuộc: User 2004 đang kết nối qua `Authorization Bearer`. 2) Thực hiện kết nối SignalR / gọi hub method / gửi HTTP probe: Phát sinh thông báo từ nguồn `Admin Broadcast` cho User 2004. 3) Ghi nhận kết quả handshake/negotiate, mã HTTP status hoặc ngoại lệ kết nối. 4) Kích hoạt phát sự kiện thử nghiệm và kiểm chứng cô lập kênh/nhóm: Đối chiếu trạng thái kết nối và các thông điệp `notificationReceived` ở từng client. 5) Đóng kết nối sạch sẽ và lưu trace kiểm thử đã loại bỏ JWT. |
| 7 | **Dữ liệu để kiểm thử** | Hub: `/hub/notifications`; Setup: User 2004 đang kết nối qua `Authorization Bearer`; Thao tác: Phát sinh thông báo từ nguồn `Admin Broadcast` cho User 2004. |
| 8 | **Kết quả mong đợi** | Kết nối của User 2004 nhận đúng 1 gói tin `notificationReceived` ngay sau khi bản ghi SQL đã lưu thành công. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationsHub.OnConnectedAsync; Program.cs (OnMessageReceived/MapHub); NotificationApplicationService.PersistAndPushAsync. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 39. NOT-HUB-0039 — SignalR NotificationsHub — Kịch bản đẩy realtime `notificationReceived` #19 từ nguồn sự kiện thứ 2 [NOT-HUB-0039]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 39 |
| 2 | **ID/Mã kiểm thử** | NOT-HUB-0039 |
| 3 | **Tên kiểm thử** | SignalR NotificationsHub — Kịch bản đẩy realtime `notificationReceived` #19 từ nguồn sự kiện thứ 2 [NOT-HUB-0039] |
| 4 | **Mô tả kiểm thử** | Xác minh bảo mật kết nối, đàm phán token và phân phối thông báo thời gian thực trên `/hub/notifications`: Kịch bản đẩy realtime `notificationReceived` #19 từ nguồn sự kiện thứ 2. |
| 5 | **Môi trường kiểm thử** | Môi trường ASP.NET Core TestServer / WebSocket QA cho SignalR Hubs (`/hub/notifications`, `/hub/contests`) và `/health` probe; cấu hình JwtBearer với `ClockSkew = TimeSpan.Zero` và hook `OnMessageReceived` cho `access_token`; kiểm soát trực tiếp cờ `NotificationWorkerStatus` (`IsReady`, `LegacyImportReady`) và kết nối SQL. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo host NotificationService test với trạng thái phụ thuộc: User 2005 đang kết nối qua `?access_token=`. 2) Thực hiện kết nối SignalR / gọi hub method / gửi HTTP probe: Phát sinh thông báo từ nguồn `Recipe Published` cho User 2005. 3) Ghi nhận kết quả handshake/negotiate, mã HTTP status hoặc ngoại lệ kết nối. 4) Kích hoạt phát sự kiện thử nghiệm và kiểm chứng cô lập kênh/nhóm: Đối chiếu trạng thái kết nối và các thông điệp `notificationReceived` ở từng client. 5) Đóng kết nối sạch sẽ và lưu trace kiểm thử đã loại bỏ JWT. |
| 7 | **Dữ liệu để kiểm thử** | Hub: `/hub/notifications`; Setup: User 2005 đang kết nối qua `?access_token=`; Thao tác: Phát sinh thông báo từ nguồn `Recipe Published` cho User 2005. |
| 8 | **Kết quả mong đợi** | Kết nối của User 2005 nhận đúng 1 gói tin `notificationReceived` ngay sau khi bản ghi SQL đã lưu thành công. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationsHub.OnConnectedAsync; Program.cs (OnMessageReceived/MapHub); NotificationApplicationService.PersistAndPushAsync. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 40. NOT-HUB-0040 — SignalR NotificationsHub — Kịch bản đẩy realtime `notificationReceived` #20 từ nguồn sự kiện thứ 3 [NOT-HUB-0040]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 40 |
| 2 | **ID/Mã kiểm thử** | NOT-HUB-0040 |
| 3 | **Tên kiểm thử** | SignalR NotificationsHub — Kịch bản đẩy realtime `notificationReceived` #20 từ nguồn sự kiện thứ 3 [NOT-HUB-0040] |
| 4 | **Mô tả kiểm thử** | Xác minh bảo mật kết nối, đàm phán token và phân phối thông báo thời gian thực trên `/hub/notifications`: Kịch bản đẩy realtime `notificationReceived` #20 từ nguồn sự kiện thứ 3. |
| 5 | **Môi trường kiểm thử** | Môi trường ASP.NET Core TestServer / WebSocket QA cho SignalR Hubs (`/hub/notifications`, `/hub/contests`) và `/health` probe; cấu hình JwtBearer với `ClockSkew = TimeSpan.Zero` và hook `OnMessageReceived` cho `access_token`; kiểm soát trực tiếp cờ `NotificationWorkerStatus` (`IsReady`, `LegacyImportReady`) và kết nối SQL. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo host NotificationService test với trạng thái phụ thuộc: User 2001 đang kết nối qua `Authorization Bearer`. 2) Thực hiện kết nối SignalR / gọi hub method / gửi HTTP probe: Phát sinh thông báo từ nguồn `Subscription Reminder` cho User 2001. 3) Ghi nhận kết quả handshake/negotiate, mã HTTP status hoặc ngoại lệ kết nối. 4) Kích hoạt phát sự kiện thử nghiệm và kiểm chứng cô lập kênh/nhóm: Đối chiếu trạng thái kết nối và các thông điệp `notificationReceived` ở từng client. 5) Đóng kết nối sạch sẽ và lưu trace kiểm thử đã loại bỏ JWT. |
| 7 | **Dữ liệu để kiểm thử** | Hub: `/hub/notifications`; Setup: User 2001 đang kết nối qua `Authorization Bearer`; Thao tác: Phát sinh thông báo từ nguồn `Subscription Reminder` cho User 2001. |
| 8 | **Kết quả mong đợi** | Kết nối của User 2001 nhận đúng 1 gói tin `notificationReceived` ngay sau khi bản ghi SQL đã lưu thành công. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationsHub.OnConnectedAsync; Program.cs (OnMessageReceived/MapHub); NotificationApplicationService.PersistAndPushAsync. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 41. NOT-HUB-0041 — SignalR NotificationsHub — Kịch bản đẩy realtime `notificationReceived` #21 từ nguồn sự kiện thứ 4 [NOT-HUB-0041]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 41 |
| 2 | **ID/Mã kiểm thử** | NOT-HUB-0041 |
| 3 | **Tên kiểm thử** | SignalR NotificationsHub — Kịch bản đẩy realtime `notificationReceived` #21 từ nguồn sự kiện thứ 4 [NOT-HUB-0041] |
| 4 | **Mô tả kiểm thử** | Xác minh bảo mật kết nối, đàm phán token và phân phối thông báo thời gian thực trên `/hub/notifications`: Kịch bản đẩy realtime `notificationReceived` #21 từ nguồn sự kiện thứ 4. |
| 5 | **Môi trường kiểm thử** | Môi trường ASP.NET Core TestServer / WebSocket QA cho SignalR Hubs (`/hub/notifications`, `/hub/contests`) và `/health` probe; cấu hình JwtBearer với `ClockSkew = TimeSpan.Zero` và hook `OnMessageReceived` cho `access_token`; kiểm soát trực tiếp cờ `NotificationWorkerStatus` (`IsReady`, `LegacyImportReady`) và kết nối SQL. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo host NotificationService test với trạng thái phụ thuộc: User 2002 đang kết nối qua `?access_token=`. 2) Thực hiện kết nối SignalR / gọi hub method / gửi HTTP probe: Phát sinh thông báo từ nguồn `Admin Broadcast` cho User 2002. 3) Ghi nhận kết quả handshake/negotiate, mã HTTP status hoặc ngoại lệ kết nối. 4) Kích hoạt phát sự kiện thử nghiệm và kiểm chứng cô lập kênh/nhóm: Đối chiếu trạng thái kết nối và các thông điệp `notificationReceived` ở từng client. 5) Đóng kết nối sạch sẽ và lưu trace kiểm thử đã loại bỏ JWT. |
| 7 | **Dữ liệu để kiểm thử** | Hub: `/hub/notifications`; Setup: User 2002 đang kết nối qua `?access_token=`; Thao tác: Phát sinh thông báo từ nguồn `Admin Broadcast` cho User 2002. |
| 8 | **Kết quả mong đợi** | Kết nối của User 2002 nhận đúng 1 gói tin `notificationReceived` ngay sau khi bản ghi SQL đã lưu thành công. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationsHub.OnConnectedAsync; Program.cs (OnMessageReceived/MapHub); NotificationApplicationService.PersistAndPushAsync. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 42. NOT-HUB-0042 — SignalR NotificationsHub — Kịch bản đẩy realtime `notificationReceived` #22 từ nguồn sự kiện thứ 5 [NOT-HUB-0042]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 42 |
| 2 | **ID/Mã kiểm thử** | NOT-HUB-0042 |
| 3 | **Tên kiểm thử** | SignalR NotificationsHub — Kịch bản đẩy realtime `notificationReceived` #22 từ nguồn sự kiện thứ 5 [NOT-HUB-0042] |
| 4 | **Mô tả kiểm thử** | Xác minh bảo mật kết nối, đàm phán token và phân phối thông báo thời gian thực trên `/hub/notifications`: Kịch bản đẩy realtime `notificationReceived` #22 từ nguồn sự kiện thứ 5. |
| 5 | **Môi trường kiểm thử** | Môi trường ASP.NET Core TestServer / WebSocket QA cho SignalR Hubs (`/hub/notifications`, `/hub/contests`) và `/health` probe; cấu hình JwtBearer với `ClockSkew = TimeSpan.Zero` và hook `OnMessageReceived` cho `access_token`; kiểm soát trực tiếp cờ `NotificationWorkerStatus` (`IsReady`, `LegacyImportReady`) và kết nối SQL. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo host NotificationService test với trạng thái phụ thuộc: User 2003 đang kết nối qua `Authorization Bearer`. 2) Thực hiện kết nối SignalR / gọi hub method / gửi HTTP probe: Phát sinh thông báo từ nguồn `Recipe Published` cho User 2003. 3) Ghi nhận kết quả handshake/negotiate, mã HTTP status hoặc ngoại lệ kết nối. 4) Kích hoạt phát sự kiện thử nghiệm và kiểm chứng cô lập kênh/nhóm: Đối chiếu trạng thái kết nối và các thông điệp `notificationReceived` ở từng client. 5) Đóng kết nối sạch sẽ và lưu trace kiểm thử đã loại bỏ JWT. |
| 7 | **Dữ liệu để kiểm thử** | Hub: `/hub/notifications`; Setup: User 2003 đang kết nối qua `Authorization Bearer`; Thao tác: Phát sinh thông báo từ nguồn `Recipe Published` cho User 2003. |
| 8 | **Kết quả mong đợi** | Kết nối của User 2003 nhận đúng 1 gói tin `notificationReceived` ngay sau khi bản ghi SQL đã lưu thành công. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationsHub.OnConnectedAsync; Program.cs (OnMessageReceived/MapHub); NotificationApplicationService.PersistAndPushAsync. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 43. NOT-HUB-0043 — SignalR NotificationsHub — Kịch bản đẩy realtime `notificationReceived` #23 từ nguồn sự kiện thứ 6 [NOT-HUB-0043]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 43 |
| 2 | **ID/Mã kiểm thử** | NOT-HUB-0043 |
| 3 | **Tên kiểm thử** | SignalR NotificationsHub — Kịch bản đẩy realtime `notificationReceived` #23 từ nguồn sự kiện thứ 6 [NOT-HUB-0043] |
| 4 | **Mô tả kiểm thử** | Xác minh bảo mật kết nối, đàm phán token và phân phối thông báo thời gian thực trên `/hub/notifications`: Kịch bản đẩy realtime `notificationReceived` #23 từ nguồn sự kiện thứ 6. |
| 5 | **Môi trường kiểm thử** | Môi trường ASP.NET Core TestServer / WebSocket QA cho SignalR Hubs (`/hub/notifications`, `/hub/contests`) và `/health` probe; cấu hình JwtBearer với `ClockSkew = TimeSpan.Zero` và hook `OnMessageReceived` cho `access_token`; kiểm soát trực tiếp cờ `NotificationWorkerStatus` (`IsReady`, `LegacyImportReady`) và kết nối SQL. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo host NotificationService test với trạng thái phụ thuộc: User 2004 đang kết nối qua `?access_token=`. 2) Thực hiện kết nối SignalR / gọi hub method / gửi HTTP probe: Phát sinh thông báo từ nguồn `Subscription Reminder` cho User 2004. 3) Ghi nhận kết quả handshake/negotiate, mã HTTP status hoặc ngoại lệ kết nối. 4) Kích hoạt phát sự kiện thử nghiệm và kiểm chứng cô lập kênh/nhóm: Đối chiếu trạng thái kết nối và các thông điệp `notificationReceived` ở từng client. 5) Đóng kết nối sạch sẽ và lưu trace kiểm thử đã loại bỏ JWT. |
| 7 | **Dữ liệu để kiểm thử** | Hub: `/hub/notifications`; Setup: User 2004 đang kết nối qua `?access_token=`; Thao tác: Phát sinh thông báo từ nguồn `Subscription Reminder` cho User 2004. |
| 8 | **Kết quả mong đợi** | Kết nối của User 2004 nhận đúng 1 gói tin `notificationReceived` ngay sau khi bản ghi SQL đã lưu thành công. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationsHub.OnConnectedAsync; Program.cs (OnMessageReceived/MapHub); NotificationApplicationService.PersistAndPushAsync. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 44. NOT-HUB-0044 — SignalR NotificationsHub — Kịch bản đẩy realtime `notificationReceived` #24 từ nguồn sự kiện thứ 1 [NOT-HUB-0044]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 44 |
| 2 | **ID/Mã kiểm thử** | NOT-HUB-0044 |
| 3 | **Tên kiểm thử** | SignalR NotificationsHub — Kịch bản đẩy realtime `notificationReceived` #24 từ nguồn sự kiện thứ 1 [NOT-HUB-0044] |
| 4 | **Mô tả kiểm thử** | Xác minh bảo mật kết nối, đàm phán token và phân phối thông báo thời gian thực trên `/hub/notifications`: Kịch bản đẩy realtime `notificationReceived` #24 từ nguồn sự kiện thứ 1. |
| 5 | **Môi trường kiểm thử** | Môi trường ASP.NET Core TestServer / WebSocket QA cho SignalR Hubs (`/hub/notifications`, `/hub/contests`) và `/health` probe; cấu hình JwtBearer với `ClockSkew = TimeSpan.Zero` và hook `OnMessageReceived` cho `access_token`; kiểm soát trực tiếp cờ `NotificationWorkerStatus` (`IsReady`, `LegacyImportReady`) và kết nối SQL. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo host NotificationService test với trạng thái phụ thuộc: User 2005 đang kết nối qua `Authorization Bearer`. 2) Thực hiện kết nối SignalR / gọi hub method / gửi HTTP probe: Phát sinh thông báo từ nguồn `Admin Broadcast` cho User 2005. 3) Ghi nhận kết quả handshake/negotiate, mã HTTP status hoặc ngoại lệ kết nối. 4) Kích hoạt phát sự kiện thử nghiệm và kiểm chứng cô lập kênh/nhóm: Đối chiếu trạng thái kết nối và các thông điệp `notificationReceived` ở từng client. 5) Đóng kết nối sạch sẽ và lưu trace kiểm thử đã loại bỏ JWT. |
| 7 | **Dữ liệu để kiểm thử** | Hub: `/hub/notifications`; Setup: User 2005 đang kết nối qua `Authorization Bearer`; Thao tác: Phát sinh thông báo từ nguồn `Admin Broadcast` cho User 2005. |
| 8 | **Kết quả mong đợi** | Kết nối của User 2005 nhận đúng 1 gói tin `notificationReceived` ngay sau khi bản ghi SQL đã lưu thành công. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationsHub.OnConnectedAsync; Program.cs (OnMessageReceived/MapHub); NotificationApplicationService.PersistAndPushAsync. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 45. NOT-HUB-0045 — SignalR NotificationsHub — Kịch bản đẩy realtime `notificationReceived` #25 từ nguồn sự kiện thứ 2 [NOT-HUB-0045]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 45 |
| 2 | **ID/Mã kiểm thử** | NOT-HUB-0045 |
| 3 | **Tên kiểm thử** | SignalR NotificationsHub — Kịch bản đẩy realtime `notificationReceived` #25 từ nguồn sự kiện thứ 2 [NOT-HUB-0045] |
| 4 | **Mô tả kiểm thử** | Xác minh bảo mật kết nối, đàm phán token và phân phối thông báo thời gian thực trên `/hub/notifications`: Kịch bản đẩy realtime `notificationReceived` #25 từ nguồn sự kiện thứ 2. |
| 5 | **Môi trường kiểm thử** | Môi trường ASP.NET Core TestServer / WebSocket QA cho SignalR Hubs (`/hub/notifications`, `/hub/contests`) và `/health` probe; cấu hình JwtBearer với `ClockSkew = TimeSpan.Zero` và hook `OnMessageReceived` cho `access_token`; kiểm soát trực tiếp cờ `NotificationWorkerStatus` (`IsReady`, `LegacyImportReady`) và kết nối SQL. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo host NotificationService test với trạng thái phụ thuộc: User 2001 đang kết nối qua `?access_token=`. 2) Thực hiện kết nối SignalR / gọi hub method / gửi HTTP probe: Phát sinh thông báo từ nguồn `Recipe Published` cho User 2001. 3) Ghi nhận kết quả handshake/negotiate, mã HTTP status hoặc ngoại lệ kết nối. 4) Kích hoạt phát sự kiện thử nghiệm và kiểm chứng cô lập kênh/nhóm: Đối chiếu trạng thái kết nối và các thông điệp `notificationReceived` ở từng client. 5) Đóng kết nối sạch sẽ và lưu trace kiểm thử đã loại bỏ JWT. |
| 7 | **Dữ liệu để kiểm thử** | Hub: `/hub/notifications`; Setup: User 2001 đang kết nối qua `?access_token=`; Thao tác: Phát sinh thông báo từ nguồn `Recipe Published` cho User 2001. |
| 8 | **Kết quả mong đợi** | Kết nối của User 2001 nhận đúng 1 gói tin `notificationReceived` ngay sau khi bản ghi SQL đã lưu thành công. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationsHub.OnConnectedAsync; Program.cs (OnMessageReceived/MapHub); NotificationApplicationService.PersistAndPushAsync. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 46. NOT-HUB-0046 — SignalR NotificationsHub — Kịch bản đẩy realtime `notificationReceived` #26 từ nguồn sự kiện thứ 3 [NOT-HUB-0046]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 46 |
| 2 | **ID/Mã kiểm thử** | NOT-HUB-0046 |
| 3 | **Tên kiểm thử** | SignalR NotificationsHub — Kịch bản đẩy realtime `notificationReceived` #26 từ nguồn sự kiện thứ 3 [NOT-HUB-0046] |
| 4 | **Mô tả kiểm thử** | Xác minh bảo mật kết nối, đàm phán token và phân phối thông báo thời gian thực trên `/hub/notifications`: Kịch bản đẩy realtime `notificationReceived` #26 từ nguồn sự kiện thứ 3. |
| 5 | **Môi trường kiểm thử** | Môi trường ASP.NET Core TestServer / WebSocket QA cho SignalR Hubs (`/hub/notifications`, `/hub/contests`) và `/health` probe; cấu hình JwtBearer với `ClockSkew = TimeSpan.Zero` và hook `OnMessageReceived` cho `access_token`; kiểm soát trực tiếp cờ `NotificationWorkerStatus` (`IsReady`, `LegacyImportReady`) và kết nối SQL. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo host NotificationService test với trạng thái phụ thuộc: User 2002 đang kết nối qua `Authorization Bearer`. 2) Thực hiện kết nối SignalR / gọi hub method / gửi HTTP probe: Phát sinh thông báo từ nguồn `Subscription Reminder` cho User 2002. 3) Ghi nhận kết quả handshake/negotiate, mã HTTP status hoặc ngoại lệ kết nối. 4) Kích hoạt phát sự kiện thử nghiệm và kiểm chứng cô lập kênh/nhóm: Đối chiếu trạng thái kết nối và các thông điệp `notificationReceived` ở từng client. 5) Đóng kết nối sạch sẽ và lưu trace kiểm thử đã loại bỏ JWT. |
| 7 | **Dữ liệu để kiểm thử** | Hub: `/hub/notifications`; Setup: User 2002 đang kết nối qua `Authorization Bearer`; Thao tác: Phát sinh thông báo từ nguồn `Subscription Reminder` cho User 2002. |
| 8 | **Kết quả mong đợi** | Kết nối của User 2002 nhận đúng 1 gói tin `notificationReceived` ngay sau khi bản ghi SQL đã lưu thành công. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationsHub.OnConnectedAsync; Program.cs (OnMessageReceived/MapHub); NotificationApplicationService.PersistAndPushAsync. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 47. NOT-HUB-0047 — SignalR NotificationsHub — Kịch bản đẩy realtime `notificationReceived` #27 từ nguồn sự kiện thứ 4 [NOT-HUB-0047]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 47 |
| 2 | **ID/Mã kiểm thử** | NOT-HUB-0047 |
| 3 | **Tên kiểm thử** | SignalR NotificationsHub — Kịch bản đẩy realtime `notificationReceived` #27 từ nguồn sự kiện thứ 4 [NOT-HUB-0047] |
| 4 | **Mô tả kiểm thử** | Xác minh bảo mật kết nối, đàm phán token và phân phối thông báo thời gian thực trên `/hub/notifications`: Kịch bản đẩy realtime `notificationReceived` #27 từ nguồn sự kiện thứ 4. |
| 5 | **Môi trường kiểm thử** | Môi trường ASP.NET Core TestServer / WebSocket QA cho SignalR Hubs (`/hub/notifications`, `/hub/contests`) và `/health` probe; cấu hình JwtBearer với `ClockSkew = TimeSpan.Zero` và hook `OnMessageReceived` cho `access_token`; kiểm soát trực tiếp cờ `NotificationWorkerStatus` (`IsReady`, `LegacyImportReady`) và kết nối SQL. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo host NotificationService test với trạng thái phụ thuộc: User 2003 đang kết nối qua `?access_token=`. 2) Thực hiện kết nối SignalR / gọi hub method / gửi HTTP probe: Phát sinh thông báo từ nguồn `Admin Broadcast` cho User 2003. 3) Ghi nhận kết quả handshake/negotiate, mã HTTP status hoặc ngoại lệ kết nối. 4) Kích hoạt phát sự kiện thử nghiệm và kiểm chứng cô lập kênh/nhóm: Đối chiếu trạng thái kết nối và các thông điệp `notificationReceived` ở từng client. 5) Đóng kết nối sạch sẽ và lưu trace kiểm thử đã loại bỏ JWT. |
| 7 | **Dữ liệu để kiểm thử** | Hub: `/hub/notifications`; Setup: User 2003 đang kết nối qua `?access_token=`; Thao tác: Phát sinh thông báo từ nguồn `Admin Broadcast` cho User 2003. |
| 8 | **Kết quả mong đợi** | Kết nối của User 2003 nhận đúng 1 gói tin `notificationReceived` ngay sau khi bản ghi SQL đã lưu thành công. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationsHub.OnConnectedAsync; Program.cs (OnMessageReceived/MapHub); NotificationApplicationService.PersistAndPushAsync. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 48. NOT-HUB-0048 — SignalR NotificationsHub — Kịch bản đẩy realtime `notificationReceived` #28 từ nguồn sự kiện thứ 5 [NOT-HUB-0048]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 48 |
| 2 | **ID/Mã kiểm thử** | NOT-HUB-0048 |
| 3 | **Tên kiểm thử** | SignalR NotificationsHub — Kịch bản đẩy realtime `notificationReceived` #28 từ nguồn sự kiện thứ 5 [NOT-HUB-0048] |
| 4 | **Mô tả kiểm thử** | Xác minh bảo mật kết nối, đàm phán token và phân phối thông báo thời gian thực trên `/hub/notifications`: Kịch bản đẩy realtime `notificationReceived` #28 từ nguồn sự kiện thứ 5. |
| 5 | **Môi trường kiểm thử** | Môi trường ASP.NET Core TestServer / WebSocket QA cho SignalR Hubs (`/hub/notifications`, `/hub/contests`) và `/health` probe; cấu hình JwtBearer với `ClockSkew = TimeSpan.Zero` và hook `OnMessageReceived` cho `access_token`; kiểm soát trực tiếp cờ `NotificationWorkerStatus` (`IsReady`, `LegacyImportReady`) và kết nối SQL. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo host NotificationService test với trạng thái phụ thuộc: User 2004 đang kết nối qua `Authorization Bearer`. 2) Thực hiện kết nối SignalR / gọi hub method / gửi HTTP probe: Phát sinh thông báo từ nguồn `Recipe Published` cho User 2004. 3) Ghi nhận kết quả handshake/negotiate, mã HTTP status hoặc ngoại lệ kết nối. 4) Kích hoạt phát sự kiện thử nghiệm và kiểm chứng cô lập kênh/nhóm: Đối chiếu trạng thái kết nối và các thông điệp `notificationReceived` ở từng client. 5) Đóng kết nối sạch sẽ và lưu trace kiểm thử đã loại bỏ JWT. |
| 7 | **Dữ liệu để kiểm thử** | Hub: `/hub/notifications`; Setup: User 2004 đang kết nối qua `Authorization Bearer`; Thao tác: Phát sinh thông báo từ nguồn `Recipe Published` cho User 2004. |
| 8 | **Kết quả mong đợi** | Kết nối của User 2004 nhận đúng 1 gói tin `notificationReceived` ngay sau khi bản ghi SQL đã lưu thành công. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationsHub.OnConnectedAsync; Program.cs (OnMessageReceived/MapHub); NotificationApplicationService.PersistAndPushAsync. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 49. NOT-HUB-0049 — SignalR NotificationsHub — Kịch bản đẩy realtime `notificationReceived` #29 từ nguồn sự kiện thứ 6 [NOT-HUB-0049]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 49 |
| 2 | **ID/Mã kiểm thử** | NOT-HUB-0049 |
| 3 | **Tên kiểm thử** | SignalR NotificationsHub — Kịch bản đẩy realtime `notificationReceived` #29 từ nguồn sự kiện thứ 6 [NOT-HUB-0049] |
| 4 | **Mô tả kiểm thử** | Xác minh bảo mật kết nối, đàm phán token và phân phối thông báo thời gian thực trên `/hub/notifications`: Kịch bản đẩy realtime `notificationReceived` #29 từ nguồn sự kiện thứ 6. |
| 5 | **Môi trường kiểm thử** | Môi trường ASP.NET Core TestServer / WebSocket QA cho SignalR Hubs (`/hub/notifications`, `/hub/contests`) và `/health` probe; cấu hình JwtBearer với `ClockSkew = TimeSpan.Zero` và hook `OnMessageReceived` cho `access_token`; kiểm soát trực tiếp cờ `NotificationWorkerStatus` (`IsReady`, `LegacyImportReady`) và kết nối SQL. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo host NotificationService test với trạng thái phụ thuộc: User 2005 đang kết nối qua `?access_token=`. 2) Thực hiện kết nối SignalR / gọi hub method / gửi HTTP probe: Phát sinh thông báo từ nguồn `Subscription Reminder` cho User 2005. 3) Ghi nhận kết quả handshake/negotiate, mã HTTP status hoặc ngoại lệ kết nối. 4) Kích hoạt phát sự kiện thử nghiệm và kiểm chứng cô lập kênh/nhóm: Đối chiếu trạng thái kết nối và các thông điệp `notificationReceived` ở từng client. 5) Đóng kết nối sạch sẽ và lưu trace kiểm thử đã loại bỏ JWT. |
| 7 | **Dữ liệu để kiểm thử** | Hub: `/hub/notifications`; Setup: User 2005 đang kết nối qua `?access_token=`; Thao tác: Phát sinh thông báo từ nguồn `Subscription Reminder` cho User 2005. |
| 8 | **Kết quả mong đợi** | Kết nối của User 2005 nhận đúng 1 gói tin `notificationReceived` ngay sau khi bản ghi SQL đã lưu thành công. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationsHub.OnConnectedAsync; Program.cs (OnMessageReceived/MapHub); NotificationApplicationService.PersistAndPushAsync. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 50. NOT-HUB-0050 — SignalR NotificationsHub — Kịch bản đẩy realtime `notificationReceived` #30 từ nguồn sự kiện thứ 1 [NOT-HUB-0050]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 50 |
| 2 | **ID/Mã kiểm thử** | NOT-HUB-0050 |
| 3 | **Tên kiểm thử** | SignalR NotificationsHub — Kịch bản đẩy realtime `notificationReceived` #30 từ nguồn sự kiện thứ 1 [NOT-HUB-0050] |
| 4 | **Mô tả kiểm thử** | Xác minh bảo mật kết nối, đàm phán token và phân phối thông báo thời gian thực trên `/hub/notifications`: Kịch bản đẩy realtime `notificationReceived` #30 từ nguồn sự kiện thứ 1. |
| 5 | **Môi trường kiểm thử** | Môi trường ASP.NET Core TestServer / WebSocket QA cho SignalR Hubs (`/hub/notifications`, `/hub/contests`) và `/health` probe; cấu hình JwtBearer với `ClockSkew = TimeSpan.Zero` và hook `OnMessageReceived` cho `access_token`; kiểm soát trực tiếp cờ `NotificationWorkerStatus` (`IsReady`, `LegacyImportReady`) và kết nối SQL. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo host NotificationService test với trạng thái phụ thuộc: User 2001 đang kết nối qua `Authorization Bearer`. 2) Thực hiện kết nối SignalR / gọi hub method / gửi HTTP probe: Phát sinh thông báo từ nguồn `Admin Broadcast` cho User 2001. 3) Ghi nhận kết quả handshake/negotiate, mã HTTP status hoặc ngoại lệ kết nối. 4) Kích hoạt phát sự kiện thử nghiệm và kiểm chứng cô lập kênh/nhóm: Đối chiếu trạng thái kết nối và các thông điệp `notificationReceived` ở từng client. 5) Đóng kết nối sạch sẽ và lưu trace kiểm thử đã loại bỏ JWT. |
| 7 | **Dữ liệu để kiểm thử** | Hub: `/hub/notifications`; Setup: User 2001 đang kết nối qua `Authorization Bearer`; Thao tác: Phát sinh thông báo từ nguồn `Admin Broadcast` cho User 2001. |
| 8 | **Kết quả mong đợi** | Kết nối của User 2001 nhận đúng 1 gói tin `notificationReceived` ngay sau khi bản ghi SQL đã lưu thành công. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationsHub.OnConnectedAsync; Program.cs (OnMessageReceived/MapHub); NotificationApplicationService.PersistAndPushAsync. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 51. NOT-HUB-0051 — SignalR ContestLiveHub — Khách ẩn danh (Guest không có JWT) đàm phán và kết nối `/hub/contests` thành công nhờ `[AllowAnonymous]` [NOT-HUB-0051]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 51 |
| 2 | **ID/Mã kiểm thử** | NOT-HUB-0051 |
| 3 | **Tên kiểm thử** | SignalR ContestLiveHub — Khách ẩn danh (Guest không có JWT) đàm phán và kết nối `/hub/contests` thành công nhờ `[AllowAnonymous]` [NOT-HUB-0051] |
| 4 | **Mô tả kiểm thử** | Kiểm tra kênh phát sóng trực tiếp lượt bình chọn cuộc thi công khai trên `/hub/contests`: Khách ẩn danh (Guest không có JWT) đàm phán và kết nối `/hub/contests` thành công nhờ `[AllowAnonymous]`. |
| 5 | **Môi trường kiểm thử** | Môi trường ASP.NET Core TestServer / WebSocket QA cho SignalR Hubs (`/hub/notifications`, `/hub/contests`) và `/health` probe; cấu hình JwtBearer với `ClockSkew = TimeSpan.Zero` và hook `OnMessageReceived` cho `access_token`; kiểm soát trực tiếp cờ `NotificationWorkerStatus` (`IsReady`, `LegacyImportReady`) và kết nối SQL. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo host NotificationService test với trạng thái phụ thuộc: Host sẵn sàng. 2) Thực hiện kết nối SignalR / gọi hub method / gửi HTTP probe: POST `/hub/contests/negotiate` và mở kết nối SignalR không có token. 3) Ghi nhận kết quả handshake/negotiate, mã HTTP status hoặc ngoại lệ kết nối. 4) Kích hoạt phát sự kiện thử nghiệm và kiểm chứng cô lập kênh/nhóm: Kiểm tra gói tin `contestVoteUpdated` nhận được ở từng viewer client. 5) Đóng kết nối sạch sẽ và lưu trace kiểm thử đã loại bỏ JWT. |
| 7 | **Dữ liệu để kiểm thử** | Hub: `/hub/contests`; Setup: Host sẵn sàng; Thao tác: POST `/hub/contests/negotiate` và mở kết nối SignalR không có token. |
| 8 | **Kết quả mong đợi** | Kết nối thành công HTTP 200 / WebSocket 101. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: ContestLiveHub (JoinContestChannel/LeaveContestChannel/GroupName); NotificationEventProcessor.ProcessContestVoteCastedAsync. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 52. NOT-HUB-0052 — SignalR ContestLiveHub — Hội viên đăng nhập (kèm Bearer JWT) kết nối `/hub/contests` thành công [NOT-HUB-0052]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 52 |
| 2 | **ID/Mã kiểm thử** | NOT-HUB-0052 |
| 3 | **Tên kiểm thử** | SignalR ContestLiveHub — Hội viên đăng nhập (kèm Bearer JWT) kết nối `/hub/contests` thành công [NOT-HUB-0052] |
| 4 | **Mô tả kiểm thử** | Kiểm tra kênh phát sóng trực tiếp lượt bình chọn cuộc thi công khai trên `/hub/contests`: Hội viên đăng nhập (kèm Bearer JWT) kết nối `/hub/contests` thành công. |
| 5 | **Môi trường kiểm thử** | Môi trường ASP.NET Core TestServer / WebSocket QA cho SignalR Hubs (`/hub/notifications`, `/hub/contests`) và `/health` probe; cấu hình JwtBearer với `ClockSkew = TimeSpan.Zero` và hook `OnMessageReceived` cho `access_token`; kiểm soát trực tiếp cờ `NotificationWorkerStatus` (`IsReady`, `LegacyImportReady`) và kết nối SQL. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo host NotificationService test với trạng thái phụ thuộc: Host sẵn sàng. 2) Thực hiện kết nối SignalR / gọi hub method / gửi HTTP probe: Kết nối `/hub/contests` kèm Bearer JWT Member 2001. 3) Ghi nhận kết quả handshake/negotiate, mã HTTP status hoặc ngoại lệ kết nối. 4) Kích hoạt phát sự kiện thử nghiệm và kiểm chứng cô lập kênh/nhóm: Kiểm tra gói tin `contestVoteUpdated` nhận được ở từng viewer client. 5) Đóng kết nối sạch sẽ và lưu trace kiểm thử đã loại bỏ JWT. |
| 7 | **Dữ liệu để kiểm thử** | Hub: `/hub/contests`; Setup: Host sẵn sàng; Thao tác: Kết nối `/hub/contests` kèm Bearer JWT Member 2001. |
| 8 | **Kết quả mong đợi** | Kết nối thành công. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: ContestLiveHub (JoinContestChannel/LeaveContestChannel/GroupName); NotificationEventProcessor.ProcessContestVoteCastedAsync. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 53. NOT-HUB-0053 — SignalR ContestLiveHub — Admin kết nối `/hub/contests` để giám sát bình chọn trực tiếp [NOT-HUB-0053]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 53 |
| 2 | **ID/Mã kiểm thử** | NOT-HUB-0053 |
| 3 | **Tên kiểm thử** | SignalR ContestLiveHub — Admin kết nối `/hub/contests` để giám sát bình chọn trực tiếp [NOT-HUB-0053] |
| 4 | **Mô tả kiểm thử** | Kiểm tra kênh phát sóng trực tiếp lượt bình chọn cuộc thi công khai trên `/hub/contests`: Admin kết nối `/hub/contests` để giám sát bình chọn trực tiếp. |
| 5 | **Môi trường kiểm thử** | Môi trường ASP.NET Core TestServer / WebSocket QA cho SignalR Hubs (`/hub/notifications`, `/hub/contests`) và `/health` probe; cấu hình JwtBearer với `ClockSkew = TimeSpan.Zero` và hook `OnMessageReceived` cho `access_token`; kiểm soát trực tiếp cờ `NotificationWorkerStatus` (`IsReady`, `LegacyImportReady`) và kết nối SQL. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo host NotificationService test với trạng thái phụ thuộc: Host sẵn sàng. 2) Thực hiện kết nối SignalR / gọi hub method / gửi HTTP probe: Kết nối `/hub/contests` kèm Bearer JWT Admin 9001. 3) Ghi nhận kết quả handshake/negotiate, mã HTTP status hoặc ngoại lệ kết nối. 4) Kích hoạt phát sự kiện thử nghiệm và kiểm chứng cô lập kênh/nhóm: Kiểm tra gói tin `contestVoteUpdated` nhận được ở từng viewer client. 5) Đóng kết nối sạch sẽ và lưu trace kiểm thử đã loại bỏ JWT. |
| 7 | **Dữ liệu để kiểm thử** | Hub: `/hub/contests`; Setup: Host sẵn sàng; Thao tác: Kết nối `/hub/contests` kèm Bearer JWT Admin 9001. |
| 8 | **Kết quả mong đợi** | Kết nối thành công. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: ContestLiveHub (JoinContestChannel/LeaveContestChannel/GroupName); NotificationEventProcessor.ProcessContestVoteCastedAsync. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 54. NOT-HUB-0054 — SignalR ContestLiveHub — Gọi `JoinContestChannel(3001)` đăng ký nhận cập nhật phiếu bầu trực tiếp của cuộc thi 3001 [NOT-HUB-0054]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 54 |
| 2 | **ID/Mã kiểm thử** | NOT-HUB-0054 |
| 3 | **Tên kiểm thử** | SignalR ContestLiveHub — Gọi `JoinContestChannel(3001)` đăng ký nhận cập nhật phiếu bầu trực tiếp của cuộc thi 3001 [NOT-HUB-0054] |
| 4 | **Mô tả kiểm thử** | Kiểm tra kênh phát sóng trực tiếp lượt bình chọn cuộc thi công khai trên `/hub/contests`: Gọi `JoinContestChannel(3001)` đăng ký nhận cập nhật phiếu bầu trực tiếp của cuộc thi 3001. |
| 5 | **Môi trường kiểm thử** | Môi trường ASP.NET Core TestServer / WebSocket QA cho SignalR Hubs (`/hub/notifications`, `/hub/contests`) và `/health` probe; cấu hình JwtBearer với `ClockSkew = TimeSpan.Zero` và hook `OnMessageReceived` cho `access_token`; kiểm soát trực tiếp cờ `NotificationWorkerStatus` (`IsReady`, `LegacyImportReady`) và kết nối SQL. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo host NotificationService test với trạng thái phụ thuộc: Guest client đang kết nối `/hub/contests`. 2) Thực hiện kết nối SignalR / gọi hub method / gửi HTTP probe: Invoke `JoinContestChannel(3001)`, sau đó phát `ContestVoteCastedEvent(ContestId=3001, EntryId=4001, TotalVotes=10)`. 3) Ghi nhận kết quả handshake/negotiate, mã HTTP status hoặc ngoại lệ kết nối. 4) Kích hoạt phát sự kiện thử nghiệm và kiểm chứng cô lập kênh/nhóm: Kiểm tra gói tin `contestVoteUpdated` nhận được ở từng viewer client. 5) Đóng kết nối sạch sẽ và lưu trace kiểm thử đã loại bỏ JWT. |
| 7 | **Dữ liệu để kiểm thử** | Hub: `/hub/contests`; Setup: Guest client đang kết nối `/hub/contests`; Thao tác: Invoke `JoinContestChannel(3001)`, sau đó phát `ContestVoteCastedEvent(ContestId=3001, EntryId=4001, TotalVotes=10)`. |
| 8 | **Kết quả mong đợi** | Client nhận ngay sự kiện `contestVoteUpdated` với `contestId=3001, entryId=4001, totalVotes=10`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: ContestLiveHub (JoinContestChannel/LeaveContestChannel/GroupName); NotificationEventProcessor.ProcessContestVoteCastedAsync. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 55. NOT-HUB-0055 — SignalR ContestLiveHub — Cô lập kênh cuộc thi: client join `contest:3001` không nhận sự kiện vote của `contest:3002` [NOT-HUB-0055]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 55 |
| 2 | **ID/Mã kiểm thử** | NOT-HUB-0055 |
| 3 | **Tên kiểm thử** | SignalR ContestLiveHub — Cô lập kênh cuộc thi: client join `contest:3001` không nhận sự kiện vote của `contest:3002` [NOT-HUB-0055] |
| 4 | **Mô tả kiểm thử** | Kiểm tra kênh phát sóng trực tiếp lượt bình chọn cuộc thi công khai trên `/hub/contests`: Cô lập kênh cuộc thi: client join `contest:3001` không nhận sự kiện vote của `contest:3002`. |
| 5 | **Môi trường kiểm thử** | Môi trường ASP.NET Core TestServer / WebSocket QA cho SignalR Hubs (`/hub/notifications`, `/hub/contests`) và `/health` probe; cấu hình JwtBearer với `ClockSkew = TimeSpan.Zero` và hook `OnMessageReceived` cho `access_token`; kiểm soát trực tiếp cờ `NotificationWorkerStatus` (`IsReady`, `LegacyImportReady`) và kết nối SQL. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo host NotificationService test với trạng thái phụ thuộc: Client A join 3001; Client B join 3002. 2) Thực hiện kết nối SignalR / gọi hub method / gửi HTTP probe: Phát `ContestVoteCastedEvent` cho `ContestId=3001`. 3) Ghi nhận kết quả handshake/negotiate, mã HTTP status hoặc ngoại lệ kết nối. 4) Kích hoạt phát sự kiện thử nghiệm và kiểm chứng cô lập kênh/nhóm: Kiểm tra gói tin `contestVoteUpdated` nhận được ở từng viewer client. 5) Đóng kết nối sạch sẽ và lưu trace kiểm thử đã loại bỏ JWT. |
| 7 | **Dữ liệu để kiểm thử** | Hub: `/hub/contests`; Setup: Client A join 3001; Client B join 3002; Thao tác: Phát `ContestVoteCastedEvent` cho `ContestId=3001`. |
| 8 | **Kết quả mong đợi** | Chỉ Client A nhận `contestVoteUpdated`; Client B nhận 0 tin. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: ContestLiveHub (JoinContestChannel/LeaveContestChannel/GroupName); NotificationEventProcessor.ProcessContestVoteCastedAsync. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 56. NOT-HUB-0056 — SignalR ContestLiveHub — Một client đăng ký theo dõi đồng thời 2 cuộc thi (`JoinContestChannel(3001)` và `JoinContestChannel(3002)`) [NOT-HUB-0056]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 56 |
| 2 | **ID/Mã kiểm thử** | NOT-HUB-0056 |
| 3 | **Tên kiểm thử** | SignalR ContestLiveHub — Một client đăng ký theo dõi đồng thời 2 cuộc thi (`JoinContestChannel(3001)` và `JoinContestChannel(3002)`) [NOT-HUB-0056] |
| 4 | **Mô tả kiểm thử** | Kiểm tra kênh phát sóng trực tiếp lượt bình chọn cuộc thi công khai trên `/hub/contests`: Một client đăng ký theo dõi đồng thời 2 cuộc thi (`JoinContestChannel(3001)` và `JoinContestChannel(3002)`). |
| 5 | **Môi trường kiểm thử** | Môi trường ASP.NET Core TestServer / WebSocket QA cho SignalR Hubs (`/hub/notifications`, `/hub/contests`) và `/health` probe; cấu hình JwtBearer với `ClockSkew = TimeSpan.Zero` và hook `OnMessageReceived` cho `access_token`; kiểm soát trực tiếp cờ `NotificationWorkerStatus` (`IsReady`, `LegacyImportReady`) và kết nối SQL. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo host NotificationService test với trạng thái phụ thuộc: Client đang mở 2 widget cuộc thi. 2) Thực hiện kết nối SignalR / gọi hub method / gửi HTTP probe: Join cả 3001 và 3002; phát vote cho cả hai. 3) Ghi nhận kết quả handshake/negotiate, mã HTTP status hoặc ngoại lệ kết nối. 4) Kích hoạt phát sự kiện thử nghiệm và kiểm chứng cô lập kênh/nhóm: Kiểm tra gói tin `contestVoteUpdated` nhận được ở từng viewer client. 5) Đóng kết nối sạch sẽ và lưu trace kiểm thử đã loại bỏ JWT. |
| 7 | **Dữ liệu để kiểm thử** | Hub: `/hub/contests`; Setup: Client đang mở 2 widget cuộc thi; Thao tác: Join cả 3001 và 3002; phát vote cho cả hai. |
| 8 | **Kết quả mong đợi** | Client nhận đủ sự kiện cập nhật của cả cuộc thi 3001 lẫn 3002. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: ContestLiveHub (JoinContestChannel/LeaveContestChannel/GroupName); NotificationEventProcessor.ProcessContestVoteCastedAsync. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 57. NOT-HUB-0057 — SignalR ContestLiveHub — Gọi `LeaveContestChannel(3001)` hủy theo dõi thành công -> không còn nhận sự kiện mới của cuộc thi 3001 [NOT-HUB-0057]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 57 |
| 2 | **ID/Mã kiểm thử** | NOT-HUB-0057 |
| 3 | **Tên kiểm thử** | SignalR ContestLiveHub — Gọi `LeaveContestChannel(3001)` hủy theo dõi thành công -> không còn nhận sự kiện mới của cuộc thi 3001 [NOT-HUB-0057] |
| 4 | **Mô tả kiểm thử** | Kiểm tra kênh phát sóng trực tiếp lượt bình chọn cuộc thi công khai trên `/hub/contests`: Gọi `LeaveContestChannel(3001)` hủy theo dõi thành công -> không còn nhận sự kiện mới của cuộc thi 3001. |
| 5 | **Môi trường kiểm thử** | Môi trường ASP.NET Core TestServer / WebSocket QA cho SignalR Hubs (`/hub/notifications`, `/hub/contests`) và `/health` probe; cấu hình JwtBearer với `ClockSkew = TimeSpan.Zero` và hook `OnMessageReceived` cho `access_token`; kiểm soát trực tiếp cờ `NotificationWorkerStatus` (`IsReady`, `LegacyImportReady`) và kết nối SQL. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo host NotificationService test với trạng thái phụ thuộc: Client đã join 3001 và 3002. 2) Thực hiện kết nối SignalR / gọi hub method / gửi HTTP probe: Invoke `LeaveContestChannel(3001)`, sau đó phát vote cho 3001 và 3002. 3) Ghi nhận kết quả handshake/negotiate, mã HTTP status hoặc ngoại lệ kết nối. 4) Kích hoạt phát sự kiện thử nghiệm và kiểm chứng cô lập kênh/nhóm: Kiểm tra gói tin `contestVoteUpdated` nhận được ở từng viewer client. 5) Đóng kết nối sạch sẽ và lưu trace kiểm thử đã loại bỏ JWT. |
| 7 | **Dữ liệu để kiểm thử** | Hub: `/hub/contests`; Setup: Client đã join 3001 và 3002; Thao tác: Invoke `LeaveContestChannel(3001)`, sau đó phát vote cho 3001 và 3002. |
| 8 | **Kết quả mong đợi** | Client ngừng nhận tin của 3001 nhưng vẫn tiếp tục nhận tin của 3002 bình thường. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: ContestLiveHub (JoinContestChannel/LeaveContestChannel/GroupName); NotificationEventProcessor.ProcessContestVoteCastedAsync. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 58. NOT-HUB-0058 — SignalR ContestLiveHub — Gọi `JoinContestChannel(0)` (biên ID = 0) -> bỏ qua an toàn không tạo group `contest:0` [NOT-HUB-0058]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 58 |
| 2 | **ID/Mã kiểm thử** | NOT-HUB-0058 |
| 3 | **Tên kiểm thử** | SignalR ContestLiveHub — Gọi `JoinContestChannel(0)` (biên ID = 0) -> bỏ qua an toàn không tạo group `contest:0` [NOT-HUB-0058] |
| 4 | **Mô tả kiểm thử** | Kiểm tra kênh phát sóng trực tiếp lượt bình chọn cuộc thi công khai trên `/hub/contests`: Gọi `JoinContestChannel(0)` (biên ID = 0) -> bỏ qua an toàn không tạo group `contest:0`. |
| 5 | **Môi trường kiểm thử** | Môi trường ASP.NET Core TestServer / WebSocket QA cho SignalR Hubs (`/hub/notifications`, `/hub/contests`) và `/health` probe; cấu hình JwtBearer với `ClockSkew = TimeSpan.Zero` và hook `OnMessageReceived` cho `access_token`; kiểm soát trực tiếp cờ `NotificationWorkerStatus` (`IsReady`, `LegacyImportReady`) và kết nối SQL. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo host NotificationService test với trạng thái phụ thuộc: Client đang kết nối. 2) Thực hiện kết nối SignalR / gọi hub method / gửi HTTP probe: Invoke `JoinContestChannel(0)`. 3) Ghi nhận kết quả handshake/negotiate, mã HTTP status hoặc ngoại lệ kết nối. 4) Kích hoạt phát sự kiện thử nghiệm và kiểm chứng cô lập kênh/nhóm: Kiểm tra gói tin `contestVoteUpdated` nhận được ở từng viewer client. 5) Đóng kết nối sạch sẽ và lưu trace kiểm thử đã loại bỏ JWT. |
| 7 | **Dữ liệu để kiểm thử** | Hub: `/hub/contests`; Setup: Client đang kết nối; Thao tác: Invoke `JoinContestChannel(0)`. |
| 8 | **Kết quả mong đợi** | Điều kiện `contestId > 0` trả `Task.CompletedTask` êm ái, không lỗi, không join group rác. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: ContestLiveHub (JoinContestChannel/LeaveContestChannel/GroupName); NotificationEventProcessor.ProcessContestVoteCastedAsync. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 59. NOT-HUB-0059 — SignalR ContestLiveHub — Gọi `JoinContestChannel(-1)` (ID âm) -> bỏ qua an toàn [NOT-HUB-0059]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 59 |
| 2 | **ID/Mã kiểm thử** | NOT-HUB-0059 |
| 3 | **Tên kiểm thử** | SignalR ContestLiveHub — Gọi `JoinContestChannel(-1)` (ID âm) -> bỏ qua an toàn [NOT-HUB-0059] |
| 4 | **Mô tả kiểm thử** | Kiểm tra kênh phát sóng trực tiếp lượt bình chọn cuộc thi công khai trên `/hub/contests`: Gọi `JoinContestChannel(-1)` (ID âm) -> bỏ qua an toàn. |
| 5 | **Môi trường kiểm thử** | Môi trường ASP.NET Core TestServer / WebSocket QA cho SignalR Hubs (`/hub/notifications`, `/hub/contests`) và `/health` probe; cấu hình JwtBearer với `ClockSkew = TimeSpan.Zero` và hook `OnMessageReceived` cho `access_token`; kiểm soát trực tiếp cờ `NotificationWorkerStatus` (`IsReady`, `LegacyImportReady`) và kết nối SQL. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo host NotificationService test với trạng thái phụ thuộc: Client đang kết nối. 2) Thực hiện kết nối SignalR / gọi hub method / gửi HTTP probe: Invoke `JoinContestChannel(-1)`. 3) Ghi nhận kết quả handshake/negotiate, mã HTTP status hoặc ngoại lệ kết nối. 4) Kích hoạt phát sự kiện thử nghiệm và kiểm chứng cô lập kênh/nhóm: Kiểm tra gói tin `contestVoteUpdated` nhận được ở từng viewer client. 5) Đóng kết nối sạch sẽ và lưu trace kiểm thử đã loại bỏ JWT. |
| 7 | **Dữ liệu để kiểm thử** | Hub: `/hub/contests`; Setup: Client đang kết nối; Thao tác: Invoke `JoinContestChannel(-1)`. |
| 8 | **Kết quả mong đợi** | Hoàn tất không lỗi, không join group. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: ContestLiveHub (JoinContestChannel/LeaveContestChannel/GroupName); NotificationEventProcessor.ProcessContestVoteCastedAsync. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 60. NOT-HUB-0060 — SignalR ContestLiveHub — Gọi `JoinContestChannel(-2147483648)` (`int.MinValue`) -> bỏ qua an toàn [NOT-HUB-0060]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 60 |
| 2 | **ID/Mã kiểm thử** | NOT-HUB-0060 |
| 3 | **Tên kiểm thử** | SignalR ContestLiveHub — Gọi `JoinContestChannel(-2147483648)` (`int.MinValue`) -> bỏ qua an toàn [NOT-HUB-0060] |
| 4 | **Mô tả kiểm thử** | Kiểm tra kênh phát sóng trực tiếp lượt bình chọn cuộc thi công khai trên `/hub/contests`: Gọi `JoinContestChannel(-2147483648)` (`int.MinValue`) -> bỏ qua an toàn. |
| 5 | **Môi trường kiểm thử** | Môi trường ASP.NET Core TestServer / WebSocket QA cho SignalR Hubs (`/hub/notifications`, `/hub/contests`) và `/health` probe; cấu hình JwtBearer với `ClockSkew = TimeSpan.Zero` và hook `OnMessageReceived` cho `access_token`; kiểm soát trực tiếp cờ `NotificationWorkerStatus` (`IsReady`, `LegacyImportReady`) và kết nối SQL. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo host NotificationService test với trạng thái phụ thuộc: Client đang kết nối. 2) Thực hiện kết nối SignalR / gọi hub method / gửi HTTP probe: Invoke `JoinContestChannel(int.MinValue)`. 3) Ghi nhận kết quả handshake/negotiate, mã HTTP status hoặc ngoại lệ kết nối. 4) Kích hoạt phát sự kiện thử nghiệm và kiểm chứng cô lập kênh/nhóm: Kiểm tra gói tin `contestVoteUpdated` nhận được ở từng viewer client. 5) Đóng kết nối sạch sẽ và lưu trace kiểm thử đã loại bỏ JWT. |
| 7 | **Dữ liệu để kiểm thử** | Hub: `/hub/contests`; Setup: Client đang kết nối; Thao tác: Invoke `JoinContestChannel(int.MinValue)`. |
| 8 | **Kết quả mong đợi** | Hoàn tất không lỗi. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: ContestLiveHub (JoinContestChannel/LeaveContestChannel/GroupName); NotificationEventProcessor.ProcessContestVoteCastedAsync. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 61. NOT-HUB-0061 — SignalR ContestLiveHub — Gọi `LeaveContestChannel(0)` và `LeaveContestChannel(-5)` -> bỏ qua an toàn không ném lỗi [NOT-HUB-0061]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 61 |
| 2 | **ID/Mã kiểm thử** | NOT-HUB-0061 |
| 3 | **Tên kiểm thử** | SignalR ContestLiveHub — Gọi `LeaveContestChannel(0)` và `LeaveContestChannel(-5)` -> bỏ qua an toàn không ném lỗi [NOT-HUB-0061] |
| 4 | **Mô tả kiểm thử** | Kiểm tra kênh phát sóng trực tiếp lượt bình chọn cuộc thi công khai trên `/hub/contests`: Gọi `LeaveContestChannel(0)` và `LeaveContestChannel(-5)` -> bỏ qua an toàn không ném lỗi. |
| 5 | **Môi trường kiểm thử** | Môi trường ASP.NET Core TestServer / WebSocket QA cho SignalR Hubs (`/hub/notifications`, `/hub/contests`) và `/health` probe; cấu hình JwtBearer với `ClockSkew = TimeSpan.Zero` và hook `OnMessageReceived` cho `access_token`; kiểm soát trực tiếp cờ `NotificationWorkerStatus` (`IsReady`, `LegacyImportReady`) và kết nối SQL. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo host NotificationService test với trạng thái phụ thuộc: Client đang kết nối. 2) Thực hiện kết nối SignalR / gọi hub method / gửi HTTP probe: Invoke `LeaveContestChannel(0)` rồi `LeaveContestChannel(-5)`. 3) Ghi nhận kết quả handshake/negotiate, mã HTTP status hoặc ngoại lệ kết nối. 4) Kích hoạt phát sự kiện thử nghiệm và kiểm chứng cô lập kênh/nhóm: Kiểm tra gói tin `contestVoteUpdated` nhận được ở từng viewer client. 5) Đóng kết nối sạch sẽ và lưu trace kiểm thử đã loại bỏ JWT. |
| 7 | **Dữ liệu để kiểm thử** | Hub: `/hub/contests`; Setup: Client đang kết nối; Thao tác: Invoke `LeaveContestChannel(0)` rồi `LeaveContestChannel(-5)`. |
| 8 | **Kết quả mong đợi** | Trả `Task.CompletedTask` sạch sẽ. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: ContestLiveHub (JoinContestChannel/LeaveContestChannel/GroupName); NotificationEventProcessor.ProcessContestVoteCastedAsync. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 62. NOT-HUB-0062 — SignalR ContestLiveHub — Gọi `LeaveContestChannel(9999)` trên kênh mà client chưa từng join -> SignalR xử lý lũy đẳng không lỗi [NOT-HUB-0062]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 62 |
| 2 | **ID/Mã kiểm thử** | NOT-HUB-0062 |
| 3 | **Tên kiểm thử** | SignalR ContestLiveHub — Gọi `LeaveContestChannel(9999)` trên kênh mà client chưa từng join -> SignalR xử lý lũy đẳng không lỗi [NOT-HUB-0062] |
| 4 | **Mô tả kiểm thử** | Kiểm tra kênh phát sóng trực tiếp lượt bình chọn cuộc thi công khai trên `/hub/contests`: Gọi `LeaveContestChannel(9999)` trên kênh mà client chưa từng join -> SignalR xử lý lũy đẳng không lỗi. |
| 5 | **Môi trường kiểm thử** | Môi trường ASP.NET Core TestServer / WebSocket QA cho SignalR Hubs (`/hub/notifications`, `/hub/contests`) và `/health` probe; cấu hình JwtBearer với `ClockSkew = TimeSpan.Zero` và hook `OnMessageReceived` cho `access_token`; kiểm soát trực tiếp cờ `NotificationWorkerStatus` (`IsReady`, `LegacyImportReady`) và kết nối SQL. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo host NotificationService test với trạng thái phụ thuộc: Client mới kết nối chưa join kênh nào. 2) Thực hiện kết nối SignalR / gọi hub method / gửi HTTP probe: Invoke `LeaveContestChannel(9999)`. 3) Ghi nhận kết quả handshake/negotiate, mã HTTP status hoặc ngoại lệ kết nối. 4) Kích hoạt phát sự kiện thử nghiệm và kiểm chứng cô lập kênh/nhóm: Kiểm tra gói tin `contestVoteUpdated` nhận được ở từng viewer client. 5) Đóng kết nối sạch sẽ và lưu trace kiểm thử đã loại bỏ JWT. |
| 7 | **Dữ liệu để kiểm thử** | Hub: `/hub/contests`; Setup: Client mới kết nối chưa join kênh nào; Thao tác: Invoke `LeaveContestChannel(9999)`. |
| 8 | **Kết quả mong đợi** | Hoàn tất thành công không ném ngoại lệ. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: ContestLiveHub (JoinContestChannel/LeaveContestChannel/GroupName); NotificationEventProcessor.ProcessContestVoteCastedAsync. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 63. NOT-HUB-0063 — SignalR ContestLiveHub — Gọi `JoinContestChannel(3001)` lặp lại 2 lần từ cùng 1 connection -> không bị nhận nhân đôi tin nhắn [NOT-HUB-0063]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 63 |
| 2 | **ID/Mã kiểm thử** | NOT-HUB-0063 |
| 3 | **Tên kiểm thử** | SignalR ContestLiveHub — Gọi `JoinContestChannel(3001)` lặp lại 2 lần từ cùng 1 connection -> không bị nhận nhân đôi tin nhắn [NOT-HUB-0063] |
| 4 | **Mô tả kiểm thử** | Kiểm tra kênh phát sóng trực tiếp lượt bình chọn cuộc thi công khai trên `/hub/contests`: Gọi `JoinContestChannel(3001)` lặp lại 2 lần từ cùng 1 connection -> không bị nhận nhân đôi tin nhắn. |
| 5 | **Môi trường kiểm thử** | Môi trường ASP.NET Core TestServer / WebSocket QA cho SignalR Hubs (`/hub/notifications`, `/hub/contests`) và `/health` probe; cấu hình JwtBearer với `ClockSkew = TimeSpan.Zero` và hook `OnMessageReceived` cho `access_token`; kiểm soát trực tiếp cờ `NotificationWorkerStatus` (`IsReady`, `LegacyImportReady`) và kết nối SQL. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo host NotificationService test với trạng thái phụ thuộc: Client gọi `JoinContestChannel(3001)` 2 lần liên tiếp. 2) Thực hiện kết nối SignalR / gọi hub method / gửi HTTP probe: Phát 1 `ContestVoteCastedEvent` cho 3001. 3) Ghi nhận kết quả handshake/negotiate, mã HTTP status hoặc ngoại lệ kết nối. 4) Kích hoạt phát sự kiện thử nghiệm và kiểm chứng cô lập kênh/nhóm: Kiểm tra gói tin `contestVoteUpdated` nhận được ở từng viewer client. 5) Đóng kết nối sạch sẽ và lưu trace kiểm thử đã loại bỏ JWT. |
| 7 | **Dữ liệu để kiểm thử** | Hub: `/hub/contests`; Setup: Client gọi `JoinContestChannel(3001)` 2 lần liên tiếp; Thao tác: Phát 1 `ContestVoteCastedEvent` cho 3001. |
| 8 | **Kết quả mong đợi** | SignalR `IGroupManager` quản lý theo `ConnectionId` duy nhất nên client chỉ nhận đúng 1 tin `contestVoteUpdated`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: ContestLiveHub (JoinContestChannel/LeaveContestChannel/GroupName); NotificationEventProcessor.ProcessContestVoteCastedAsync. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 64. NOT-HUB-0064 — SignalR ContestLiveHub — Hàm tĩnh `ContestLiveHub.GroupName(3001)` trả đúng quy ước `'contest:3001'` khớp với `NotificationEventProcessor` [NOT-HUB-0064]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 64 |
| 2 | **ID/Mã kiểm thử** | NOT-HUB-0064 |
| 3 | **Tên kiểm thử** | SignalR ContestLiveHub — Hàm tĩnh `ContestLiveHub.GroupName(3001)` trả đúng quy ước `'contest:3001'` khớp với `NotificationEventProcessor` [NOT-HUB-0064] |
| 4 | **Mô tả kiểm thử** | Kiểm tra kênh phát sóng trực tiếp lượt bình chọn cuộc thi công khai trên `/hub/contests`: Hàm tĩnh `ContestLiveHub.GroupName(3001)` trả đúng quy ước `'contest:3001'` khớp với `NotificationEventProcessor`. |
| 5 | **Môi trường kiểm thử** | Môi trường ASP.NET Core TestServer / WebSocket QA cho SignalR Hubs (`/hub/notifications`, `/hub/contests`) và `/health` probe; cấu hình JwtBearer với `ClockSkew = TimeSpan.Zero` và hook `OnMessageReceived` cho `access_token`; kiểm soát trực tiếp cờ `NotificationWorkerStatus` (`IsReady`, `LegacyImportReady`) và kết nối SQL. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo host NotificationService test với trạng thái phụ thuộc: Kiểm tra hợp đồng đặt tên group. 2) Thực hiện kết nối SignalR / gọi hub method / gửi HTTP probe: So sánh `ContestLiveHub.GroupName(3001)`. 3) Ghi nhận kết quả handshake/negotiate, mã HTTP status hoặc ngoại lệ kết nối. 4) Kích hoạt phát sự kiện thử nghiệm và kiểm chứng cô lập kênh/nhóm: Kiểm tra gói tin `contestVoteUpdated` nhận được ở từng viewer client. 5) Đóng kết nối sạch sẽ và lưu trace kiểm thử đã loại bỏ JWT. |
| 7 | **Dữ liệu để kiểm thử** | Hub: `/hub/contests`; Setup: Kiểm tra hợp đồng đặt tên group; Thao tác: So sánh `ContestLiveHub.GroupName(3001)`. |
| 8 | **Kết quả mong đợi** | Trả về chính xác `'contest:3001'`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: ContestLiveHub (JoinContestChannel/LeaveContestChannel/GroupName); NotificationEventProcessor.ProcessContestVoteCastedAsync. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 65. NOT-HUB-0065 — SignalR ContestLiveHub — Client kết nối `/hub/contests` nhưng chưa gọi `JoinContestChannel` -> không nhận bất kỳ tin broadcast vote nào [NOT-HUB-0065]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 65 |
| 2 | **ID/Mã kiểm thử** | NOT-HUB-0065 |
| 3 | **Tên kiểm thử** | SignalR ContestLiveHub — Client kết nối `/hub/contests` nhưng chưa gọi `JoinContestChannel` -> không nhận bất kỳ tin broadcast vote nào [NOT-HUB-0065] |
| 4 | **Mô tả kiểm thử** | Kiểm tra kênh phát sóng trực tiếp lượt bình chọn cuộc thi công khai trên `/hub/contests`: Client kết nối `/hub/contests` nhưng chưa gọi `JoinContestChannel` -> không nhận bất kỳ tin broadcast vote nào. |
| 5 | **Môi trường kiểm thử** | Môi trường ASP.NET Core TestServer / WebSocket QA cho SignalR Hubs (`/hub/notifications`, `/hub/contests`) và `/health` probe; cấu hình JwtBearer với `ClockSkew = TimeSpan.Zero` và hook `OnMessageReceived` cho `access_token`; kiểm soát trực tiếp cờ `NotificationWorkerStatus` (`IsReady`, `LegacyImportReady`) và kết nối SQL. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo host NotificationService test với trạng thái phụ thuộc: Client đã connect thành công nhưng chưa invoke join. 2) Thực hiện kết nối SignalR / gọi hub method / gửi HTTP probe: Phát vote cho 3001. 3) Ghi nhận kết quả handshake/negotiate, mã HTTP status hoặc ngoại lệ kết nối. 4) Kích hoạt phát sự kiện thử nghiệm và kiểm chứng cô lập kênh/nhóm: Kiểm tra gói tin `contestVoteUpdated` nhận được ở từng viewer client. 5) Đóng kết nối sạch sẽ và lưu trace kiểm thử đã loại bỏ JWT. |
| 7 | **Dữ liệu để kiểm thử** | Hub: `/hub/contests`; Setup: Client đã connect thành công nhưng chưa invoke join; Thao tác: Phát vote cho 3001. |
| 8 | **Kết quả mong đợi** | Client nhận 0 tin. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: ContestLiveHub (JoinContestChannel/LeaveContestChannel/GroupName); NotificationEventProcessor.ProcessContestVoteCastedAsync. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 66. NOT-HUB-0066 — SignalR ContestLiveHub — Phát trực tiếp biến động bình chọn cho 3 người xem đồng thời trên kênh `contest:3501` (kịch bản #1) [NOT-HUB-0066]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 66 |
| 2 | **ID/Mã kiểm thử** | NOT-HUB-0066 |
| 3 | **Tên kiểm thử** | SignalR ContestLiveHub — Phát trực tiếp biến động bình chọn cho 3 người xem đồng thời trên kênh `contest:3501` (kịch bản #1) [NOT-HUB-0066] |
| 4 | **Mô tả kiểm thử** | Kiểm tra kênh phát sóng trực tiếp lượt bình chọn cuộc thi công khai trên `/hub/contests`: Phát trực tiếp biến động bình chọn cho 3 người xem đồng thời trên kênh `contest:3501` (kịch bản #1). |
| 5 | **Môi trường kiểm thử** | Môi trường ASP.NET Core TestServer / WebSocket QA cho SignalR Hubs (`/hub/notifications`, `/hub/contests`) và `/health` probe; cấu hình JwtBearer với `ClockSkew = TimeSpan.Zero` và hook `OnMessageReceived` cho `access_token`; kiểm soát trực tiếp cờ `NotificationWorkerStatus` (`IsReady`, `LegacyImportReady`) và kết nối SQL. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo host NotificationService test với trạng thái phụ thuộc: 3 Guest/Member clients cùng join `contest:3501`. 2) Thực hiện kết nối SignalR / gọi hub method / gửi HTTP probe: Phát chuỗi 2 sự kiện `ContestVoteCastedEvent` liên tiếp (TotalVotes tăng tới 5) cho `ContestId=3501`. 3) Ghi nhận kết quả handshake/negotiate, mã HTTP status hoặc ngoại lệ kết nối. 4) Kích hoạt phát sự kiện thử nghiệm và kiểm chứng cô lập kênh/nhóm: Kiểm tra gói tin `contestVoteUpdated` nhận được ở từng viewer client. 5) Đóng kết nối sạch sẽ và lưu trace kiểm thử đã loại bỏ JWT. |
| 7 | **Dữ liệu để kiểm thử** | Hub: `/hub/contests`; Setup: 3 Guest/Member clients cùng join `contest:3501`; Thao tác: Phát chuỗi 2 sự kiện `ContestVoteCastedEvent` liên tiếp (TotalVotes tăng tới 5) cho `ContestId=3501`. |
| 8 | **Kết quả mong đợi** | Tất cả `3` người xem trong kênh `contest:3501` đều nhận đủ `2` bản cập nhật (đạt TotalVotes=5) theo đúng thứ tự phát. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: ContestLiveHub (JoinContestChannel/LeaveContestChannel/GroupName); NotificationEventProcessor.ProcessContestVoteCastedAsync. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 67. NOT-HUB-0067 — SignalR ContestLiveHub — Phát trực tiếp biến động bình chọn cho 4 người xem đồng thời trên kênh `contest:3502` (kịch bản #2) [NOT-HUB-0067]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 67 |
| 2 | **ID/Mã kiểm thử** | NOT-HUB-0067 |
| 3 | **Tên kiểm thử** | SignalR ContestLiveHub — Phát trực tiếp biến động bình chọn cho 4 người xem đồng thời trên kênh `contest:3502` (kịch bản #2) [NOT-HUB-0067] |
| 4 | **Mô tả kiểm thử** | Kiểm tra kênh phát sóng trực tiếp lượt bình chọn cuộc thi công khai trên `/hub/contests`: Phát trực tiếp biến động bình chọn cho 4 người xem đồng thời trên kênh `contest:3502` (kịch bản #2). |
| 5 | **Môi trường kiểm thử** | Môi trường ASP.NET Core TestServer / WebSocket QA cho SignalR Hubs (`/hub/notifications`, `/hub/contests`) và `/health` probe; cấu hình JwtBearer với `ClockSkew = TimeSpan.Zero` và hook `OnMessageReceived` cho `access_token`; kiểm soát trực tiếp cờ `NotificationWorkerStatus` (`IsReady`, `LegacyImportReady`) và kết nối SQL. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo host NotificationService test với trạng thái phụ thuộc: 4 Guest/Member clients cùng join `contest:3502`. 2) Thực hiện kết nối SignalR / gọi hub method / gửi HTTP probe: Phát chuỗi 3 sự kiện `ContestVoteCastedEvent` liên tiếp (TotalVotes tăng tới 10) cho `ContestId=3502`. 3) Ghi nhận kết quả handshake/negotiate, mã HTTP status hoặc ngoại lệ kết nối. 4) Kích hoạt phát sự kiện thử nghiệm và kiểm chứng cô lập kênh/nhóm: Kiểm tra gói tin `contestVoteUpdated` nhận được ở từng viewer client. 5) Đóng kết nối sạch sẽ và lưu trace kiểm thử đã loại bỏ JWT. |
| 7 | **Dữ liệu để kiểm thử** | Hub: `/hub/contests`; Setup: 4 Guest/Member clients cùng join `contest:3502`; Thao tác: Phát chuỗi 3 sự kiện `ContestVoteCastedEvent` liên tiếp (TotalVotes tăng tới 10) cho `ContestId=3502`. |
| 8 | **Kết quả mong đợi** | Tất cả `4` người xem trong kênh `contest:3502` đều nhận đủ `3` bản cập nhật (đạt TotalVotes=10) theo đúng thứ tự phát. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: ContestLiveHub (JoinContestChannel/LeaveContestChannel/GroupName); NotificationEventProcessor.ProcessContestVoteCastedAsync. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 68. NOT-HUB-0068 — SignalR ContestLiveHub — Phát trực tiếp biến động bình chọn cho 5 người xem đồng thời trên kênh `contest:3503` (kịch bản #3) [NOT-HUB-0068]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 68 |
| 2 | **ID/Mã kiểm thử** | NOT-HUB-0068 |
| 3 | **Tên kiểm thử** | SignalR ContestLiveHub — Phát trực tiếp biến động bình chọn cho 5 người xem đồng thời trên kênh `contest:3503` (kịch bản #3) [NOT-HUB-0068] |
| 4 | **Mô tả kiểm thử** | Kiểm tra kênh phát sóng trực tiếp lượt bình chọn cuộc thi công khai trên `/hub/contests`: Phát trực tiếp biến động bình chọn cho 5 người xem đồng thời trên kênh `contest:3503` (kịch bản #3). |
| 5 | **Môi trường kiểm thử** | Môi trường ASP.NET Core TestServer / WebSocket QA cho SignalR Hubs (`/hub/notifications`, `/hub/contests`) và `/health` probe; cấu hình JwtBearer với `ClockSkew = TimeSpan.Zero` và hook `OnMessageReceived` cho `access_token`; kiểm soát trực tiếp cờ `NotificationWorkerStatus` (`IsReady`, `LegacyImportReady`) và kết nối SQL. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo host NotificationService test với trạng thái phụ thuộc: 5 Guest/Member clients cùng join `contest:3503`. 2) Thực hiện kết nối SignalR / gọi hub method / gửi HTTP probe: Phát chuỗi 4 sự kiện `ContestVoteCastedEvent` liên tiếp (TotalVotes tăng tới 15) cho `ContestId=3503`. 3) Ghi nhận kết quả handshake/negotiate, mã HTTP status hoặc ngoại lệ kết nối. 4) Kích hoạt phát sự kiện thử nghiệm và kiểm chứng cô lập kênh/nhóm: Kiểm tra gói tin `contestVoteUpdated` nhận được ở từng viewer client. 5) Đóng kết nối sạch sẽ và lưu trace kiểm thử đã loại bỏ JWT. |
| 7 | **Dữ liệu để kiểm thử** | Hub: `/hub/contests`; Setup: 5 Guest/Member clients cùng join `contest:3503`; Thao tác: Phát chuỗi 4 sự kiện `ContestVoteCastedEvent` liên tiếp (TotalVotes tăng tới 15) cho `ContestId=3503`. |
| 8 | **Kết quả mong đợi** | Tất cả `5` người xem trong kênh `contest:3503` đều nhận đủ `4` bản cập nhật (đạt TotalVotes=15) theo đúng thứ tự phát. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: ContestLiveHub (JoinContestChannel/LeaveContestChannel/GroupName); NotificationEventProcessor.ProcessContestVoteCastedAsync. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 69. NOT-HUB-0069 — SignalR ContestLiveHub — Phát trực tiếp biến động bình chọn cho 6 người xem đồng thời trên kênh `contest:3504` (kịch bản #4) [NOT-HUB-0069]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 69 |
| 2 | **ID/Mã kiểm thử** | NOT-HUB-0069 |
| 3 | **Tên kiểm thử** | SignalR ContestLiveHub — Phát trực tiếp biến động bình chọn cho 6 người xem đồng thời trên kênh `contest:3504` (kịch bản #4) [NOT-HUB-0069] |
| 4 | **Mô tả kiểm thử** | Kiểm tra kênh phát sóng trực tiếp lượt bình chọn cuộc thi công khai trên `/hub/contests`: Phát trực tiếp biến động bình chọn cho 6 người xem đồng thời trên kênh `contest:3504` (kịch bản #4). |
| 5 | **Môi trường kiểm thử** | Môi trường ASP.NET Core TestServer / WebSocket QA cho SignalR Hubs (`/hub/notifications`, `/hub/contests`) và `/health` probe; cấu hình JwtBearer với `ClockSkew = TimeSpan.Zero` và hook `OnMessageReceived` cho `access_token`; kiểm soát trực tiếp cờ `NotificationWorkerStatus` (`IsReady`, `LegacyImportReady`) và kết nối SQL. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo host NotificationService test với trạng thái phụ thuộc: 6 Guest/Member clients cùng join `contest:3504`. 2) Thực hiện kết nối SignalR / gọi hub method / gửi HTTP probe: Phát chuỗi 1 sự kiện `ContestVoteCastedEvent` liên tiếp (TotalVotes tăng tới 20) cho `ContestId=3504`. 3) Ghi nhận kết quả handshake/negotiate, mã HTTP status hoặc ngoại lệ kết nối. 4) Kích hoạt phát sự kiện thử nghiệm và kiểm chứng cô lập kênh/nhóm: Kiểm tra gói tin `contestVoteUpdated` nhận được ở từng viewer client. 5) Đóng kết nối sạch sẽ và lưu trace kiểm thử đã loại bỏ JWT. |
| 7 | **Dữ liệu để kiểm thử** | Hub: `/hub/contests`; Setup: 6 Guest/Member clients cùng join `contest:3504`; Thao tác: Phát chuỗi 1 sự kiện `ContestVoteCastedEvent` liên tiếp (TotalVotes tăng tới 20) cho `ContestId=3504`. |
| 8 | **Kết quả mong đợi** | Tất cả `6` người xem trong kênh `contest:3504` đều nhận đủ `1` bản cập nhật (đạt TotalVotes=20) theo đúng thứ tự phát. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: ContestLiveHub (JoinContestChannel/LeaveContestChannel/GroupName); NotificationEventProcessor.ProcessContestVoteCastedAsync. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 70. NOT-HUB-0070 — SignalR ContestLiveHub — Phát trực tiếp biến động bình chọn cho 7 người xem đồng thời trên kênh `contest:3505` (kịch bản #5) [NOT-HUB-0070]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 70 |
| 2 | **ID/Mã kiểm thử** | NOT-HUB-0070 |
| 3 | **Tên kiểm thử** | SignalR ContestLiveHub — Phát trực tiếp biến động bình chọn cho 7 người xem đồng thời trên kênh `contest:3505` (kịch bản #5) [NOT-HUB-0070] |
| 4 | **Mô tả kiểm thử** | Kiểm tra kênh phát sóng trực tiếp lượt bình chọn cuộc thi công khai trên `/hub/contests`: Phát trực tiếp biến động bình chọn cho 7 người xem đồng thời trên kênh `contest:3505` (kịch bản #5). |
| 5 | **Môi trường kiểm thử** | Môi trường ASP.NET Core TestServer / WebSocket QA cho SignalR Hubs (`/hub/notifications`, `/hub/contests`) và `/health` probe; cấu hình JwtBearer với `ClockSkew = TimeSpan.Zero` và hook `OnMessageReceived` cho `access_token`; kiểm soát trực tiếp cờ `NotificationWorkerStatus` (`IsReady`, `LegacyImportReady`) và kết nối SQL. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo host NotificationService test với trạng thái phụ thuộc: 7 Guest/Member clients cùng join `contest:3505`. 2) Thực hiện kết nối SignalR / gọi hub method / gửi HTTP probe: Phát chuỗi 2 sự kiện `ContestVoteCastedEvent` liên tiếp (TotalVotes tăng tới 25) cho `ContestId=3505`. 3) Ghi nhận kết quả handshake/negotiate, mã HTTP status hoặc ngoại lệ kết nối. 4) Kích hoạt phát sự kiện thử nghiệm và kiểm chứng cô lập kênh/nhóm: Kiểm tra gói tin `contestVoteUpdated` nhận được ở từng viewer client. 5) Đóng kết nối sạch sẽ và lưu trace kiểm thử đã loại bỏ JWT. |
| 7 | **Dữ liệu để kiểm thử** | Hub: `/hub/contests`; Setup: 7 Guest/Member clients cùng join `contest:3505`; Thao tác: Phát chuỗi 2 sự kiện `ContestVoteCastedEvent` liên tiếp (TotalVotes tăng tới 25) cho `ContestId=3505`. |
| 8 | **Kết quả mong đợi** | Tất cả `7` người xem trong kênh `contest:3505` đều nhận đủ `2` bản cập nhật (đạt TotalVotes=25) theo đúng thứ tự phát. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: ContestLiveHub (JoinContestChannel/LeaveContestChannel/GroupName); NotificationEventProcessor.ProcessContestVoteCastedAsync. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 71. NOT-HUB-0071 — SignalR ContestLiveHub — Phát trực tiếp biến động bình chọn cho 2 người xem đồng thời trên kênh `contest:3506` (kịch bản #6) [NOT-HUB-0071]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 71 |
| 2 | **ID/Mã kiểm thử** | NOT-HUB-0071 |
| 3 | **Tên kiểm thử** | SignalR ContestLiveHub — Phát trực tiếp biến động bình chọn cho 2 người xem đồng thời trên kênh `contest:3506` (kịch bản #6) [NOT-HUB-0071] |
| 4 | **Mô tả kiểm thử** | Kiểm tra kênh phát sóng trực tiếp lượt bình chọn cuộc thi công khai trên `/hub/contests`: Phát trực tiếp biến động bình chọn cho 2 người xem đồng thời trên kênh `contest:3506` (kịch bản #6). |
| 5 | **Môi trường kiểm thử** | Môi trường ASP.NET Core TestServer / WebSocket QA cho SignalR Hubs (`/hub/notifications`, `/hub/contests`) và `/health` probe; cấu hình JwtBearer với `ClockSkew = TimeSpan.Zero` và hook `OnMessageReceived` cho `access_token`; kiểm soát trực tiếp cờ `NotificationWorkerStatus` (`IsReady`, `LegacyImportReady`) và kết nối SQL. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo host NotificationService test với trạng thái phụ thuộc: 2 Guest/Member clients cùng join `contest:3506`. 2) Thực hiện kết nối SignalR / gọi hub method / gửi HTTP probe: Phát chuỗi 3 sự kiện `ContestVoteCastedEvent` liên tiếp (TotalVotes tăng tới 30) cho `ContestId=3506`. 3) Ghi nhận kết quả handshake/negotiate, mã HTTP status hoặc ngoại lệ kết nối. 4) Kích hoạt phát sự kiện thử nghiệm và kiểm chứng cô lập kênh/nhóm: Kiểm tra gói tin `contestVoteUpdated` nhận được ở từng viewer client. 5) Đóng kết nối sạch sẽ và lưu trace kiểm thử đã loại bỏ JWT. |
| 7 | **Dữ liệu để kiểm thử** | Hub: `/hub/contests`; Setup: 2 Guest/Member clients cùng join `contest:3506`; Thao tác: Phát chuỗi 3 sự kiện `ContestVoteCastedEvent` liên tiếp (TotalVotes tăng tới 30) cho `ContestId=3506`. |
| 8 | **Kết quả mong đợi** | Tất cả `2` người xem trong kênh `contest:3506` đều nhận đủ `3` bản cập nhật (đạt TotalVotes=30) theo đúng thứ tự phát. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: ContestLiveHub (JoinContestChannel/LeaveContestChannel/GroupName); NotificationEventProcessor.ProcessContestVoteCastedAsync. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 72. NOT-HUB-0072 — SignalR ContestLiveHub — Phát trực tiếp biến động bình chọn cho 3 người xem đồng thời trên kênh `contest:3507` (kịch bản #7) [NOT-HUB-0072]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 72 |
| 2 | **ID/Mã kiểm thử** | NOT-HUB-0072 |
| 3 | **Tên kiểm thử** | SignalR ContestLiveHub — Phát trực tiếp biến động bình chọn cho 3 người xem đồng thời trên kênh `contest:3507` (kịch bản #7) [NOT-HUB-0072] |
| 4 | **Mô tả kiểm thử** | Kiểm tra kênh phát sóng trực tiếp lượt bình chọn cuộc thi công khai trên `/hub/contests`: Phát trực tiếp biến động bình chọn cho 3 người xem đồng thời trên kênh `contest:3507` (kịch bản #7). |
| 5 | **Môi trường kiểm thử** | Môi trường ASP.NET Core TestServer / WebSocket QA cho SignalR Hubs (`/hub/notifications`, `/hub/contests`) và `/health` probe; cấu hình JwtBearer với `ClockSkew = TimeSpan.Zero` và hook `OnMessageReceived` cho `access_token`; kiểm soát trực tiếp cờ `NotificationWorkerStatus` (`IsReady`, `LegacyImportReady`) và kết nối SQL. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo host NotificationService test với trạng thái phụ thuộc: 3 Guest/Member clients cùng join `contest:3507`. 2) Thực hiện kết nối SignalR / gọi hub method / gửi HTTP probe: Phát chuỗi 4 sự kiện `ContestVoteCastedEvent` liên tiếp (TotalVotes tăng tới 35) cho `ContestId=3507`. 3) Ghi nhận kết quả handshake/negotiate, mã HTTP status hoặc ngoại lệ kết nối. 4) Kích hoạt phát sự kiện thử nghiệm và kiểm chứng cô lập kênh/nhóm: Kiểm tra gói tin `contestVoteUpdated` nhận được ở từng viewer client. 5) Đóng kết nối sạch sẽ và lưu trace kiểm thử đã loại bỏ JWT. |
| 7 | **Dữ liệu để kiểm thử** | Hub: `/hub/contests`; Setup: 3 Guest/Member clients cùng join `contest:3507`; Thao tác: Phát chuỗi 4 sự kiện `ContestVoteCastedEvent` liên tiếp (TotalVotes tăng tới 35) cho `ContestId=3507`. |
| 8 | **Kết quả mong đợi** | Tất cả `3` người xem trong kênh `contest:3507` đều nhận đủ `4` bản cập nhật (đạt TotalVotes=35) theo đúng thứ tự phát. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: ContestLiveHub (JoinContestChannel/LeaveContestChannel/GroupName); NotificationEventProcessor.ProcessContestVoteCastedAsync. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 73. NOT-HUB-0073 — SignalR ContestLiveHub — Phát trực tiếp biến động bình chọn cho 4 người xem đồng thời trên kênh `contest:3508` (kịch bản #8) [NOT-HUB-0073]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 73 |
| 2 | **ID/Mã kiểm thử** | NOT-HUB-0073 |
| 3 | **Tên kiểm thử** | SignalR ContestLiveHub — Phát trực tiếp biến động bình chọn cho 4 người xem đồng thời trên kênh `contest:3508` (kịch bản #8) [NOT-HUB-0073] |
| 4 | **Mô tả kiểm thử** | Kiểm tra kênh phát sóng trực tiếp lượt bình chọn cuộc thi công khai trên `/hub/contests`: Phát trực tiếp biến động bình chọn cho 4 người xem đồng thời trên kênh `contest:3508` (kịch bản #8). |
| 5 | **Môi trường kiểm thử** | Môi trường ASP.NET Core TestServer / WebSocket QA cho SignalR Hubs (`/hub/notifications`, `/hub/contests`) và `/health` probe; cấu hình JwtBearer với `ClockSkew = TimeSpan.Zero` và hook `OnMessageReceived` cho `access_token`; kiểm soát trực tiếp cờ `NotificationWorkerStatus` (`IsReady`, `LegacyImportReady`) và kết nối SQL. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo host NotificationService test với trạng thái phụ thuộc: 4 Guest/Member clients cùng join `contest:3508`. 2) Thực hiện kết nối SignalR / gọi hub method / gửi HTTP probe: Phát chuỗi 1 sự kiện `ContestVoteCastedEvent` liên tiếp (TotalVotes tăng tới 40) cho `ContestId=3508`. 3) Ghi nhận kết quả handshake/negotiate, mã HTTP status hoặc ngoại lệ kết nối. 4) Kích hoạt phát sự kiện thử nghiệm và kiểm chứng cô lập kênh/nhóm: Kiểm tra gói tin `contestVoteUpdated` nhận được ở từng viewer client. 5) Đóng kết nối sạch sẽ và lưu trace kiểm thử đã loại bỏ JWT. |
| 7 | **Dữ liệu để kiểm thử** | Hub: `/hub/contests`; Setup: 4 Guest/Member clients cùng join `contest:3508`; Thao tác: Phát chuỗi 1 sự kiện `ContestVoteCastedEvent` liên tiếp (TotalVotes tăng tới 40) cho `ContestId=3508`. |
| 8 | **Kết quả mong đợi** | Tất cả `4` người xem trong kênh `contest:3508` đều nhận đủ `1` bản cập nhật (đạt TotalVotes=40) theo đúng thứ tự phát. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: ContestLiveHub (JoinContestChannel/LeaveContestChannel/GroupName); NotificationEventProcessor.ProcessContestVoteCastedAsync. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 74. NOT-HUB-0074 — SignalR ContestLiveHub — Phát trực tiếp biến động bình chọn cho 5 người xem đồng thời trên kênh `contest:3509` (kịch bản #9) [NOT-HUB-0074]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 74 |
| 2 | **ID/Mã kiểm thử** | NOT-HUB-0074 |
| 3 | **Tên kiểm thử** | SignalR ContestLiveHub — Phát trực tiếp biến động bình chọn cho 5 người xem đồng thời trên kênh `contest:3509` (kịch bản #9) [NOT-HUB-0074] |
| 4 | **Mô tả kiểm thử** | Kiểm tra kênh phát sóng trực tiếp lượt bình chọn cuộc thi công khai trên `/hub/contests`: Phát trực tiếp biến động bình chọn cho 5 người xem đồng thời trên kênh `contest:3509` (kịch bản #9). |
| 5 | **Môi trường kiểm thử** | Môi trường ASP.NET Core TestServer / WebSocket QA cho SignalR Hubs (`/hub/notifications`, `/hub/contests`) và `/health` probe; cấu hình JwtBearer với `ClockSkew = TimeSpan.Zero` và hook `OnMessageReceived` cho `access_token`; kiểm soát trực tiếp cờ `NotificationWorkerStatus` (`IsReady`, `LegacyImportReady`) và kết nối SQL. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo host NotificationService test với trạng thái phụ thuộc: 5 Guest/Member clients cùng join `contest:3509`. 2) Thực hiện kết nối SignalR / gọi hub method / gửi HTTP probe: Phát chuỗi 2 sự kiện `ContestVoteCastedEvent` liên tiếp (TotalVotes tăng tới 45) cho `ContestId=3509`. 3) Ghi nhận kết quả handshake/negotiate, mã HTTP status hoặc ngoại lệ kết nối. 4) Kích hoạt phát sự kiện thử nghiệm và kiểm chứng cô lập kênh/nhóm: Kiểm tra gói tin `contestVoteUpdated` nhận được ở từng viewer client. 5) Đóng kết nối sạch sẽ và lưu trace kiểm thử đã loại bỏ JWT. |
| 7 | **Dữ liệu để kiểm thử** | Hub: `/hub/contests`; Setup: 5 Guest/Member clients cùng join `contest:3509`; Thao tác: Phát chuỗi 2 sự kiện `ContestVoteCastedEvent` liên tiếp (TotalVotes tăng tới 45) cho `ContestId=3509`. |
| 8 | **Kết quả mong đợi** | Tất cả `5` người xem trong kênh `contest:3509` đều nhận đủ `2` bản cập nhật (đạt TotalVotes=45) theo đúng thứ tự phát. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: ContestLiveHub (JoinContestChannel/LeaveContestChannel/GroupName); NotificationEventProcessor.ProcessContestVoteCastedAsync. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 75. NOT-HUB-0075 — SignalR ContestLiveHub — Phát trực tiếp biến động bình chọn cho 6 người xem đồng thời trên kênh `contest:3510` (kịch bản #10) [NOT-HUB-0075]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 75 |
| 2 | **ID/Mã kiểm thử** | NOT-HUB-0075 |
| 3 | **Tên kiểm thử** | SignalR ContestLiveHub — Phát trực tiếp biến động bình chọn cho 6 người xem đồng thời trên kênh `contest:3510` (kịch bản #10) [NOT-HUB-0075] |
| 4 | **Mô tả kiểm thử** | Kiểm tra kênh phát sóng trực tiếp lượt bình chọn cuộc thi công khai trên `/hub/contests`: Phát trực tiếp biến động bình chọn cho 6 người xem đồng thời trên kênh `contest:3510` (kịch bản #10). |
| 5 | **Môi trường kiểm thử** | Môi trường ASP.NET Core TestServer / WebSocket QA cho SignalR Hubs (`/hub/notifications`, `/hub/contests`) và `/health` probe; cấu hình JwtBearer với `ClockSkew = TimeSpan.Zero` và hook `OnMessageReceived` cho `access_token`; kiểm soát trực tiếp cờ `NotificationWorkerStatus` (`IsReady`, `LegacyImportReady`) và kết nối SQL. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo host NotificationService test với trạng thái phụ thuộc: 6 Guest/Member clients cùng join `contest:3510`. 2) Thực hiện kết nối SignalR / gọi hub method / gửi HTTP probe: Phát chuỗi 3 sự kiện `ContestVoteCastedEvent` liên tiếp (TotalVotes tăng tới 50) cho `ContestId=3510`. 3) Ghi nhận kết quả handshake/negotiate, mã HTTP status hoặc ngoại lệ kết nối. 4) Kích hoạt phát sự kiện thử nghiệm và kiểm chứng cô lập kênh/nhóm: Kiểm tra gói tin `contestVoteUpdated` nhận được ở từng viewer client. 5) Đóng kết nối sạch sẽ và lưu trace kiểm thử đã loại bỏ JWT. |
| 7 | **Dữ liệu để kiểm thử** | Hub: `/hub/contests`; Setup: 6 Guest/Member clients cùng join `contest:3510`; Thao tác: Phát chuỗi 3 sự kiện `ContestVoteCastedEvent` liên tiếp (TotalVotes tăng tới 50) cho `ContestId=3510`. |
| 8 | **Kết quả mong đợi** | Tất cả `6` người xem trong kênh `contest:3510` đều nhận đủ `3` bản cập nhật (đạt TotalVotes=50) theo đúng thứ tự phát. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: ContestLiveHub (JoinContestChannel/LeaveContestChannel/GroupName); NotificationEventProcessor.ProcessContestVoteCastedAsync. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 76. NOT-HUB-0076 — SignalR ContestLiveHub — Phát trực tiếp biến động bình chọn cho 7 người xem đồng thời trên kênh `contest:3511` (kịch bản #11) [NOT-HUB-0076]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 76 |
| 2 | **ID/Mã kiểm thử** | NOT-HUB-0076 |
| 3 | **Tên kiểm thử** | SignalR ContestLiveHub — Phát trực tiếp biến động bình chọn cho 7 người xem đồng thời trên kênh `contest:3511` (kịch bản #11) [NOT-HUB-0076] |
| 4 | **Mô tả kiểm thử** | Kiểm tra kênh phát sóng trực tiếp lượt bình chọn cuộc thi công khai trên `/hub/contests`: Phát trực tiếp biến động bình chọn cho 7 người xem đồng thời trên kênh `contest:3511` (kịch bản #11). |
| 5 | **Môi trường kiểm thử** | Môi trường ASP.NET Core TestServer / WebSocket QA cho SignalR Hubs (`/hub/notifications`, `/hub/contests`) và `/health` probe; cấu hình JwtBearer với `ClockSkew = TimeSpan.Zero` và hook `OnMessageReceived` cho `access_token`; kiểm soát trực tiếp cờ `NotificationWorkerStatus` (`IsReady`, `LegacyImportReady`) và kết nối SQL. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo host NotificationService test với trạng thái phụ thuộc: 7 Guest/Member clients cùng join `contest:3511`. 2) Thực hiện kết nối SignalR / gọi hub method / gửi HTTP probe: Phát chuỗi 4 sự kiện `ContestVoteCastedEvent` liên tiếp (TotalVotes tăng tới 55) cho `ContestId=3511`. 3) Ghi nhận kết quả handshake/negotiate, mã HTTP status hoặc ngoại lệ kết nối. 4) Kích hoạt phát sự kiện thử nghiệm và kiểm chứng cô lập kênh/nhóm: Kiểm tra gói tin `contestVoteUpdated` nhận được ở từng viewer client. 5) Đóng kết nối sạch sẽ và lưu trace kiểm thử đã loại bỏ JWT. |
| 7 | **Dữ liệu để kiểm thử** | Hub: `/hub/contests`; Setup: 7 Guest/Member clients cùng join `contest:3511`; Thao tác: Phát chuỗi 4 sự kiện `ContestVoteCastedEvent` liên tiếp (TotalVotes tăng tới 55) cho `ContestId=3511`. |
| 8 | **Kết quả mong đợi** | Tất cả `7` người xem trong kênh `contest:3511` đều nhận đủ `4` bản cập nhật (đạt TotalVotes=55) theo đúng thứ tự phát. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: ContestLiveHub (JoinContestChannel/LeaveContestChannel/GroupName); NotificationEventProcessor.ProcessContestVoteCastedAsync. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 77. NOT-HUB-0077 — SignalR ContestLiveHub — Phát trực tiếp biến động bình chọn cho 2 người xem đồng thời trên kênh `contest:3512` (kịch bản #12) [NOT-HUB-0077]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 77 |
| 2 | **ID/Mã kiểm thử** | NOT-HUB-0077 |
| 3 | **Tên kiểm thử** | SignalR ContestLiveHub — Phát trực tiếp biến động bình chọn cho 2 người xem đồng thời trên kênh `contest:3512` (kịch bản #12) [NOT-HUB-0077] |
| 4 | **Mô tả kiểm thử** | Kiểm tra kênh phát sóng trực tiếp lượt bình chọn cuộc thi công khai trên `/hub/contests`: Phát trực tiếp biến động bình chọn cho 2 người xem đồng thời trên kênh `contest:3512` (kịch bản #12). |
| 5 | **Môi trường kiểm thử** | Môi trường ASP.NET Core TestServer / WebSocket QA cho SignalR Hubs (`/hub/notifications`, `/hub/contests`) và `/health` probe; cấu hình JwtBearer với `ClockSkew = TimeSpan.Zero` và hook `OnMessageReceived` cho `access_token`; kiểm soát trực tiếp cờ `NotificationWorkerStatus` (`IsReady`, `LegacyImportReady`) và kết nối SQL. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo host NotificationService test với trạng thái phụ thuộc: 2 Guest/Member clients cùng join `contest:3512`. 2) Thực hiện kết nối SignalR / gọi hub method / gửi HTTP probe: Phát chuỗi 1 sự kiện `ContestVoteCastedEvent` liên tiếp (TotalVotes tăng tới 60) cho `ContestId=3512`. 3) Ghi nhận kết quả handshake/negotiate, mã HTTP status hoặc ngoại lệ kết nối. 4) Kích hoạt phát sự kiện thử nghiệm và kiểm chứng cô lập kênh/nhóm: Kiểm tra gói tin `contestVoteUpdated` nhận được ở từng viewer client. 5) Đóng kết nối sạch sẽ và lưu trace kiểm thử đã loại bỏ JWT. |
| 7 | **Dữ liệu để kiểm thử** | Hub: `/hub/contests`; Setup: 2 Guest/Member clients cùng join `contest:3512`; Thao tác: Phát chuỗi 1 sự kiện `ContestVoteCastedEvent` liên tiếp (TotalVotes tăng tới 60) cho `ContestId=3512`. |
| 8 | **Kết quả mong đợi** | Tất cả `2` người xem trong kênh `contest:3512` đều nhận đủ `1` bản cập nhật (đạt TotalVotes=60) theo đúng thứ tự phát. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: ContestLiveHub (JoinContestChannel/LeaveContestChannel/GroupName); NotificationEventProcessor.ProcessContestVoteCastedAsync. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 78. NOT-HUB-0078 — SignalR ContestLiveHub — Phát trực tiếp biến động bình chọn cho 3 người xem đồng thời trên kênh `contest:3513` (kịch bản #13) [NOT-HUB-0078]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 78 |
| 2 | **ID/Mã kiểm thử** | NOT-HUB-0078 |
| 3 | **Tên kiểm thử** | SignalR ContestLiveHub — Phát trực tiếp biến động bình chọn cho 3 người xem đồng thời trên kênh `contest:3513` (kịch bản #13) [NOT-HUB-0078] |
| 4 | **Mô tả kiểm thử** | Kiểm tra kênh phát sóng trực tiếp lượt bình chọn cuộc thi công khai trên `/hub/contests`: Phát trực tiếp biến động bình chọn cho 3 người xem đồng thời trên kênh `contest:3513` (kịch bản #13). |
| 5 | **Môi trường kiểm thử** | Môi trường ASP.NET Core TestServer / WebSocket QA cho SignalR Hubs (`/hub/notifications`, `/hub/contests`) và `/health` probe; cấu hình JwtBearer với `ClockSkew = TimeSpan.Zero` và hook `OnMessageReceived` cho `access_token`; kiểm soát trực tiếp cờ `NotificationWorkerStatus` (`IsReady`, `LegacyImportReady`) và kết nối SQL. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo host NotificationService test với trạng thái phụ thuộc: 3 Guest/Member clients cùng join `contest:3513`. 2) Thực hiện kết nối SignalR / gọi hub method / gửi HTTP probe: Phát chuỗi 2 sự kiện `ContestVoteCastedEvent` liên tiếp (TotalVotes tăng tới 65) cho `ContestId=3513`. 3) Ghi nhận kết quả handshake/negotiate, mã HTTP status hoặc ngoại lệ kết nối. 4) Kích hoạt phát sự kiện thử nghiệm và kiểm chứng cô lập kênh/nhóm: Kiểm tra gói tin `contestVoteUpdated` nhận được ở từng viewer client. 5) Đóng kết nối sạch sẽ và lưu trace kiểm thử đã loại bỏ JWT. |
| 7 | **Dữ liệu để kiểm thử** | Hub: `/hub/contests`; Setup: 3 Guest/Member clients cùng join `contest:3513`; Thao tác: Phát chuỗi 2 sự kiện `ContestVoteCastedEvent` liên tiếp (TotalVotes tăng tới 65) cho `ContestId=3513`. |
| 8 | **Kết quả mong đợi** | Tất cả `3` người xem trong kênh `contest:3513` đều nhận đủ `2` bản cập nhật (đạt TotalVotes=65) theo đúng thứ tự phát. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: ContestLiveHub (JoinContestChannel/LeaveContestChannel/GroupName); NotificationEventProcessor.ProcessContestVoteCastedAsync. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 79. NOT-HUB-0079 — SignalR ContestLiveHub — Phát trực tiếp biến động bình chọn cho 4 người xem đồng thời trên kênh `contest:3514` (kịch bản #14) [NOT-HUB-0079]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 79 |
| 2 | **ID/Mã kiểm thử** | NOT-HUB-0079 |
| 3 | **Tên kiểm thử** | SignalR ContestLiveHub — Phát trực tiếp biến động bình chọn cho 4 người xem đồng thời trên kênh `contest:3514` (kịch bản #14) [NOT-HUB-0079] |
| 4 | **Mô tả kiểm thử** | Kiểm tra kênh phát sóng trực tiếp lượt bình chọn cuộc thi công khai trên `/hub/contests`: Phát trực tiếp biến động bình chọn cho 4 người xem đồng thời trên kênh `contest:3514` (kịch bản #14). |
| 5 | **Môi trường kiểm thử** | Môi trường ASP.NET Core TestServer / WebSocket QA cho SignalR Hubs (`/hub/notifications`, `/hub/contests`) và `/health` probe; cấu hình JwtBearer với `ClockSkew = TimeSpan.Zero` và hook `OnMessageReceived` cho `access_token`; kiểm soát trực tiếp cờ `NotificationWorkerStatus` (`IsReady`, `LegacyImportReady`) và kết nối SQL. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo host NotificationService test với trạng thái phụ thuộc: 4 Guest/Member clients cùng join `contest:3514`. 2) Thực hiện kết nối SignalR / gọi hub method / gửi HTTP probe: Phát chuỗi 3 sự kiện `ContestVoteCastedEvent` liên tiếp (TotalVotes tăng tới 70) cho `ContestId=3514`. 3) Ghi nhận kết quả handshake/negotiate, mã HTTP status hoặc ngoại lệ kết nối. 4) Kích hoạt phát sự kiện thử nghiệm và kiểm chứng cô lập kênh/nhóm: Kiểm tra gói tin `contestVoteUpdated` nhận được ở từng viewer client. 5) Đóng kết nối sạch sẽ và lưu trace kiểm thử đã loại bỏ JWT. |
| 7 | **Dữ liệu để kiểm thử** | Hub: `/hub/contests`; Setup: 4 Guest/Member clients cùng join `contest:3514`; Thao tác: Phát chuỗi 3 sự kiện `ContestVoteCastedEvent` liên tiếp (TotalVotes tăng tới 70) cho `ContestId=3514`. |
| 8 | **Kết quả mong đợi** | Tất cả `4` người xem trong kênh `contest:3514` đều nhận đủ `3` bản cập nhật (đạt TotalVotes=70) theo đúng thứ tự phát. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: ContestLiveHub (JoinContestChannel/LeaveContestChannel/GroupName); NotificationEventProcessor.ProcessContestVoteCastedAsync. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 80. NOT-HUB-0080 — SignalR ContestLiveHub — Phát trực tiếp biến động bình chọn cho 5 người xem đồng thời trên kênh `contest:3515` (kịch bản #15) [NOT-HUB-0080]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 80 |
| 2 | **ID/Mã kiểm thử** | NOT-HUB-0080 |
| 3 | **Tên kiểm thử** | SignalR ContestLiveHub — Phát trực tiếp biến động bình chọn cho 5 người xem đồng thời trên kênh `contest:3515` (kịch bản #15) [NOT-HUB-0080] |
| 4 | **Mô tả kiểm thử** | Kiểm tra kênh phát sóng trực tiếp lượt bình chọn cuộc thi công khai trên `/hub/contests`: Phát trực tiếp biến động bình chọn cho 5 người xem đồng thời trên kênh `contest:3515` (kịch bản #15). |
| 5 | **Môi trường kiểm thử** | Môi trường ASP.NET Core TestServer / WebSocket QA cho SignalR Hubs (`/hub/notifications`, `/hub/contests`) và `/health` probe; cấu hình JwtBearer với `ClockSkew = TimeSpan.Zero` và hook `OnMessageReceived` cho `access_token`; kiểm soát trực tiếp cờ `NotificationWorkerStatus` (`IsReady`, `LegacyImportReady`) và kết nối SQL. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo host NotificationService test với trạng thái phụ thuộc: 5 Guest/Member clients cùng join `contest:3515`. 2) Thực hiện kết nối SignalR / gọi hub method / gửi HTTP probe: Phát chuỗi 4 sự kiện `ContestVoteCastedEvent` liên tiếp (TotalVotes tăng tới 75) cho `ContestId=3515`. 3) Ghi nhận kết quả handshake/negotiate, mã HTTP status hoặc ngoại lệ kết nối. 4) Kích hoạt phát sự kiện thử nghiệm và kiểm chứng cô lập kênh/nhóm: Kiểm tra gói tin `contestVoteUpdated` nhận được ở từng viewer client. 5) Đóng kết nối sạch sẽ và lưu trace kiểm thử đã loại bỏ JWT. |
| 7 | **Dữ liệu để kiểm thử** | Hub: `/hub/contests`; Setup: 5 Guest/Member clients cùng join `contest:3515`; Thao tác: Phát chuỗi 4 sự kiện `ContestVoteCastedEvent` liên tiếp (TotalVotes tăng tới 75) cho `ContestId=3515`. |
| 8 | **Kết quả mong đợi** | Tất cả `5` người xem trong kênh `contest:3515` đều nhận đủ `4` bản cập nhật (đạt TotalVotes=75) theo đúng thứ tự phát. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: ContestLiveHub (JoinContestChannel/LeaveContestChannel/GroupName); NotificationEventProcessor.ProcessContestVoteCastedAsync. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 81. NOT-HUB-0081 — SignalR ContestLiveHub — Phát trực tiếp biến động bình chọn cho 6 người xem đồng thời trên kênh `contest:3516` (kịch bản #16) [NOT-HUB-0081]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 81 |
| 2 | **ID/Mã kiểm thử** | NOT-HUB-0081 |
| 3 | **Tên kiểm thử** | SignalR ContestLiveHub — Phát trực tiếp biến động bình chọn cho 6 người xem đồng thời trên kênh `contest:3516` (kịch bản #16) [NOT-HUB-0081] |
| 4 | **Mô tả kiểm thử** | Kiểm tra kênh phát sóng trực tiếp lượt bình chọn cuộc thi công khai trên `/hub/contests`: Phát trực tiếp biến động bình chọn cho 6 người xem đồng thời trên kênh `contest:3516` (kịch bản #16). |
| 5 | **Môi trường kiểm thử** | Môi trường ASP.NET Core TestServer / WebSocket QA cho SignalR Hubs (`/hub/notifications`, `/hub/contests`) và `/health` probe; cấu hình JwtBearer với `ClockSkew = TimeSpan.Zero` và hook `OnMessageReceived` cho `access_token`; kiểm soát trực tiếp cờ `NotificationWorkerStatus` (`IsReady`, `LegacyImportReady`) và kết nối SQL. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo host NotificationService test với trạng thái phụ thuộc: 6 Guest/Member clients cùng join `contest:3516`. 2) Thực hiện kết nối SignalR / gọi hub method / gửi HTTP probe: Phát chuỗi 1 sự kiện `ContestVoteCastedEvent` liên tiếp (TotalVotes tăng tới 80) cho `ContestId=3516`. 3) Ghi nhận kết quả handshake/negotiate, mã HTTP status hoặc ngoại lệ kết nối. 4) Kích hoạt phát sự kiện thử nghiệm và kiểm chứng cô lập kênh/nhóm: Kiểm tra gói tin `contestVoteUpdated` nhận được ở từng viewer client. 5) Đóng kết nối sạch sẽ và lưu trace kiểm thử đã loại bỏ JWT. |
| 7 | **Dữ liệu để kiểm thử** | Hub: `/hub/contests`; Setup: 6 Guest/Member clients cùng join `contest:3516`; Thao tác: Phát chuỗi 1 sự kiện `ContestVoteCastedEvent` liên tiếp (TotalVotes tăng tới 80) cho `ContestId=3516`. |
| 8 | **Kết quả mong đợi** | Tất cả `6` người xem trong kênh `contest:3516` đều nhận đủ `1` bản cập nhật (đạt TotalVotes=80) theo đúng thứ tự phát. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: ContestLiveHub (JoinContestChannel/LeaveContestChannel/GroupName); NotificationEventProcessor.ProcessContestVoteCastedAsync. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 82. NOT-HUB-0082 — SignalR ContestLiveHub — Phát trực tiếp biến động bình chọn cho 7 người xem đồng thời trên kênh `contest:3517` (kịch bản #17) [NOT-HUB-0082]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 82 |
| 2 | **ID/Mã kiểm thử** | NOT-HUB-0082 |
| 3 | **Tên kiểm thử** | SignalR ContestLiveHub — Phát trực tiếp biến động bình chọn cho 7 người xem đồng thời trên kênh `contest:3517` (kịch bản #17) [NOT-HUB-0082] |
| 4 | **Mô tả kiểm thử** | Kiểm tra kênh phát sóng trực tiếp lượt bình chọn cuộc thi công khai trên `/hub/contests`: Phát trực tiếp biến động bình chọn cho 7 người xem đồng thời trên kênh `contest:3517` (kịch bản #17). |
| 5 | **Môi trường kiểm thử** | Môi trường ASP.NET Core TestServer / WebSocket QA cho SignalR Hubs (`/hub/notifications`, `/hub/contests`) và `/health` probe; cấu hình JwtBearer với `ClockSkew = TimeSpan.Zero` và hook `OnMessageReceived` cho `access_token`; kiểm soát trực tiếp cờ `NotificationWorkerStatus` (`IsReady`, `LegacyImportReady`) và kết nối SQL. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo host NotificationService test với trạng thái phụ thuộc: 7 Guest/Member clients cùng join `contest:3517`. 2) Thực hiện kết nối SignalR / gọi hub method / gửi HTTP probe: Phát chuỗi 2 sự kiện `ContestVoteCastedEvent` liên tiếp (TotalVotes tăng tới 85) cho `ContestId=3517`. 3) Ghi nhận kết quả handshake/negotiate, mã HTTP status hoặc ngoại lệ kết nối. 4) Kích hoạt phát sự kiện thử nghiệm và kiểm chứng cô lập kênh/nhóm: Kiểm tra gói tin `contestVoteUpdated` nhận được ở từng viewer client. 5) Đóng kết nối sạch sẽ và lưu trace kiểm thử đã loại bỏ JWT. |
| 7 | **Dữ liệu để kiểm thử** | Hub: `/hub/contests`; Setup: 7 Guest/Member clients cùng join `contest:3517`; Thao tác: Phát chuỗi 2 sự kiện `ContestVoteCastedEvent` liên tiếp (TotalVotes tăng tới 85) cho `ContestId=3517`. |
| 8 | **Kết quả mong đợi** | Tất cả `7` người xem trong kênh `contest:3517` đều nhận đủ `2` bản cập nhật (đạt TotalVotes=85) theo đúng thứ tự phát. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: ContestLiveHub (JoinContestChannel/LeaveContestChannel/GroupName); NotificationEventProcessor.ProcessContestVoteCastedAsync. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 83. NOT-HUB-0083 — SignalR ContestLiveHub — Phát trực tiếp biến động bình chọn cho 2 người xem đồng thời trên kênh `contest:3518` (kịch bản #18) [NOT-HUB-0083]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 83 |
| 2 | **ID/Mã kiểm thử** | NOT-HUB-0083 |
| 3 | **Tên kiểm thử** | SignalR ContestLiveHub — Phát trực tiếp biến động bình chọn cho 2 người xem đồng thời trên kênh `contest:3518` (kịch bản #18) [NOT-HUB-0083] |
| 4 | **Mô tả kiểm thử** | Kiểm tra kênh phát sóng trực tiếp lượt bình chọn cuộc thi công khai trên `/hub/contests`: Phát trực tiếp biến động bình chọn cho 2 người xem đồng thời trên kênh `contest:3518` (kịch bản #18). |
| 5 | **Môi trường kiểm thử** | Môi trường ASP.NET Core TestServer / WebSocket QA cho SignalR Hubs (`/hub/notifications`, `/hub/contests`) và `/health` probe; cấu hình JwtBearer với `ClockSkew = TimeSpan.Zero` và hook `OnMessageReceived` cho `access_token`; kiểm soát trực tiếp cờ `NotificationWorkerStatus` (`IsReady`, `LegacyImportReady`) và kết nối SQL. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo host NotificationService test với trạng thái phụ thuộc: 2 Guest/Member clients cùng join `contest:3518`. 2) Thực hiện kết nối SignalR / gọi hub method / gửi HTTP probe: Phát chuỗi 3 sự kiện `ContestVoteCastedEvent` liên tiếp (TotalVotes tăng tới 90) cho `ContestId=3518`. 3) Ghi nhận kết quả handshake/negotiate, mã HTTP status hoặc ngoại lệ kết nối. 4) Kích hoạt phát sự kiện thử nghiệm và kiểm chứng cô lập kênh/nhóm: Kiểm tra gói tin `contestVoteUpdated` nhận được ở từng viewer client. 5) Đóng kết nối sạch sẽ và lưu trace kiểm thử đã loại bỏ JWT. |
| 7 | **Dữ liệu để kiểm thử** | Hub: `/hub/contests`; Setup: 2 Guest/Member clients cùng join `contest:3518`; Thao tác: Phát chuỗi 3 sự kiện `ContestVoteCastedEvent` liên tiếp (TotalVotes tăng tới 90) cho `ContestId=3518`. |
| 8 | **Kết quả mong đợi** | Tất cả `2` người xem trong kênh `contest:3518` đều nhận đủ `3` bản cập nhật (đạt TotalVotes=90) theo đúng thứ tự phát. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: ContestLiveHub (JoinContestChannel/LeaveContestChannel/GroupName); NotificationEventProcessor.ProcessContestVoteCastedAsync. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 84. NOT-HUB-0084 — SignalR ContestLiveHub — Phát trực tiếp biến động bình chọn cho 3 người xem đồng thời trên kênh `contest:3519` (kịch bản #19) [NOT-HUB-0084]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 84 |
| 2 | **ID/Mã kiểm thử** | NOT-HUB-0084 |
| 3 | **Tên kiểm thử** | SignalR ContestLiveHub — Phát trực tiếp biến động bình chọn cho 3 người xem đồng thời trên kênh `contest:3519` (kịch bản #19) [NOT-HUB-0084] |
| 4 | **Mô tả kiểm thử** | Kiểm tra kênh phát sóng trực tiếp lượt bình chọn cuộc thi công khai trên `/hub/contests`: Phát trực tiếp biến động bình chọn cho 3 người xem đồng thời trên kênh `contest:3519` (kịch bản #19). |
| 5 | **Môi trường kiểm thử** | Môi trường ASP.NET Core TestServer / WebSocket QA cho SignalR Hubs (`/hub/notifications`, `/hub/contests`) và `/health` probe; cấu hình JwtBearer với `ClockSkew = TimeSpan.Zero` và hook `OnMessageReceived` cho `access_token`; kiểm soát trực tiếp cờ `NotificationWorkerStatus` (`IsReady`, `LegacyImportReady`) và kết nối SQL. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo host NotificationService test với trạng thái phụ thuộc: 3 Guest/Member clients cùng join `contest:3519`. 2) Thực hiện kết nối SignalR / gọi hub method / gửi HTTP probe: Phát chuỗi 4 sự kiện `ContestVoteCastedEvent` liên tiếp (TotalVotes tăng tới 95) cho `ContestId=3519`. 3) Ghi nhận kết quả handshake/negotiate, mã HTTP status hoặc ngoại lệ kết nối. 4) Kích hoạt phát sự kiện thử nghiệm và kiểm chứng cô lập kênh/nhóm: Kiểm tra gói tin `contestVoteUpdated` nhận được ở từng viewer client. 5) Đóng kết nối sạch sẽ và lưu trace kiểm thử đã loại bỏ JWT. |
| 7 | **Dữ liệu để kiểm thử** | Hub: `/hub/contests`; Setup: 3 Guest/Member clients cùng join `contest:3519`; Thao tác: Phát chuỗi 4 sự kiện `ContestVoteCastedEvent` liên tiếp (TotalVotes tăng tới 95) cho `ContestId=3519`. |
| 8 | **Kết quả mong đợi** | Tất cả `3` người xem trong kênh `contest:3519` đều nhận đủ `4` bản cập nhật (đạt TotalVotes=95) theo đúng thứ tự phát. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: ContestLiveHub (JoinContestChannel/LeaveContestChannel/GroupName); NotificationEventProcessor.ProcessContestVoteCastedAsync. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 85. NOT-HUB-0085 — SignalR ContestLiveHub — Phát trực tiếp biến động bình chọn cho 4 người xem đồng thời trên kênh `contest:3520` (kịch bản #20) [NOT-HUB-0085]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 85 |
| 2 | **ID/Mã kiểm thử** | NOT-HUB-0085 |
| 3 | **Tên kiểm thử** | SignalR ContestLiveHub — Phát trực tiếp biến động bình chọn cho 4 người xem đồng thời trên kênh `contest:3520` (kịch bản #20) [NOT-HUB-0085] |
| 4 | **Mô tả kiểm thử** | Kiểm tra kênh phát sóng trực tiếp lượt bình chọn cuộc thi công khai trên `/hub/contests`: Phát trực tiếp biến động bình chọn cho 4 người xem đồng thời trên kênh `contest:3520` (kịch bản #20). |
| 5 | **Môi trường kiểm thử** | Môi trường ASP.NET Core TestServer / WebSocket QA cho SignalR Hubs (`/hub/notifications`, `/hub/contests`) và `/health` probe; cấu hình JwtBearer với `ClockSkew = TimeSpan.Zero` và hook `OnMessageReceived` cho `access_token`; kiểm soát trực tiếp cờ `NotificationWorkerStatus` (`IsReady`, `LegacyImportReady`) và kết nối SQL. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo host NotificationService test với trạng thái phụ thuộc: 4 Guest/Member clients cùng join `contest:3520`. 2) Thực hiện kết nối SignalR / gọi hub method / gửi HTTP probe: Phát chuỗi 1 sự kiện `ContestVoteCastedEvent` liên tiếp (TotalVotes tăng tới 100) cho `ContestId=3520`. 3) Ghi nhận kết quả handshake/negotiate, mã HTTP status hoặc ngoại lệ kết nối. 4) Kích hoạt phát sự kiện thử nghiệm và kiểm chứng cô lập kênh/nhóm: Kiểm tra gói tin `contestVoteUpdated` nhận được ở từng viewer client. 5) Đóng kết nối sạch sẽ và lưu trace kiểm thử đã loại bỏ JWT. |
| 7 | **Dữ liệu để kiểm thử** | Hub: `/hub/contests`; Setup: 4 Guest/Member clients cùng join `contest:3520`; Thao tác: Phát chuỗi 1 sự kiện `ContestVoteCastedEvent` liên tiếp (TotalVotes tăng tới 100) cho `ContestId=3520`. |
| 8 | **Kết quả mong đợi** | Tất cả `4` người xem trong kênh `contest:3520` đều nhận đủ `1` bản cập nhật (đạt TotalVotes=100) theo đúng thứ tự phát. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: ContestLiveHub (JoinContestChannel/LeaveContestChannel/GroupName); NotificationEventProcessor.ProcessContestVoteCastedAsync. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 86. NOT-HUB-0086 — SignalR ContestLiveHub — Phát trực tiếp biến động bình chọn cho 5 người xem đồng thời trên kênh `contest:3521` (kịch bản #21) [NOT-HUB-0086]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 86 |
| 2 | **ID/Mã kiểm thử** | NOT-HUB-0086 |
| 3 | **Tên kiểm thử** | SignalR ContestLiveHub — Phát trực tiếp biến động bình chọn cho 5 người xem đồng thời trên kênh `contest:3521` (kịch bản #21) [NOT-HUB-0086] |
| 4 | **Mô tả kiểm thử** | Kiểm tra kênh phát sóng trực tiếp lượt bình chọn cuộc thi công khai trên `/hub/contests`: Phát trực tiếp biến động bình chọn cho 5 người xem đồng thời trên kênh `contest:3521` (kịch bản #21). |
| 5 | **Môi trường kiểm thử** | Môi trường ASP.NET Core TestServer / WebSocket QA cho SignalR Hubs (`/hub/notifications`, `/hub/contests`) và `/health` probe; cấu hình JwtBearer với `ClockSkew = TimeSpan.Zero` và hook `OnMessageReceived` cho `access_token`; kiểm soát trực tiếp cờ `NotificationWorkerStatus` (`IsReady`, `LegacyImportReady`) và kết nối SQL. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo host NotificationService test với trạng thái phụ thuộc: 5 Guest/Member clients cùng join `contest:3521`. 2) Thực hiện kết nối SignalR / gọi hub method / gửi HTTP probe: Phát chuỗi 2 sự kiện `ContestVoteCastedEvent` liên tiếp (TotalVotes tăng tới 105) cho `ContestId=3521`. 3) Ghi nhận kết quả handshake/negotiate, mã HTTP status hoặc ngoại lệ kết nối. 4) Kích hoạt phát sự kiện thử nghiệm và kiểm chứng cô lập kênh/nhóm: Kiểm tra gói tin `contestVoteUpdated` nhận được ở từng viewer client. 5) Đóng kết nối sạch sẽ và lưu trace kiểm thử đã loại bỏ JWT. |
| 7 | **Dữ liệu để kiểm thử** | Hub: `/hub/contests`; Setup: 5 Guest/Member clients cùng join `contest:3521`; Thao tác: Phát chuỗi 2 sự kiện `ContestVoteCastedEvent` liên tiếp (TotalVotes tăng tới 105) cho `ContestId=3521`. |
| 8 | **Kết quả mong đợi** | Tất cả `5` người xem trong kênh `contest:3521` đều nhận đủ `2` bản cập nhật (đạt TotalVotes=105) theo đúng thứ tự phát. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: ContestLiveHub (JoinContestChannel/LeaveContestChannel/GroupName); NotificationEventProcessor.ProcessContestVoteCastedAsync. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 87. NOT-HUB-0087 — SignalR ContestLiveHub — Phát trực tiếp biến động bình chọn cho 6 người xem đồng thời trên kênh `contest:3522` (kịch bản #22) [NOT-HUB-0087]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 87 |
| 2 | **ID/Mã kiểm thử** | NOT-HUB-0087 |
| 3 | **Tên kiểm thử** | SignalR ContestLiveHub — Phát trực tiếp biến động bình chọn cho 6 người xem đồng thời trên kênh `contest:3522` (kịch bản #22) [NOT-HUB-0087] |
| 4 | **Mô tả kiểm thử** | Kiểm tra kênh phát sóng trực tiếp lượt bình chọn cuộc thi công khai trên `/hub/contests`: Phát trực tiếp biến động bình chọn cho 6 người xem đồng thời trên kênh `contest:3522` (kịch bản #22). |
| 5 | **Môi trường kiểm thử** | Môi trường ASP.NET Core TestServer / WebSocket QA cho SignalR Hubs (`/hub/notifications`, `/hub/contests`) và `/health` probe; cấu hình JwtBearer với `ClockSkew = TimeSpan.Zero` và hook `OnMessageReceived` cho `access_token`; kiểm soát trực tiếp cờ `NotificationWorkerStatus` (`IsReady`, `LegacyImportReady`) và kết nối SQL. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo host NotificationService test với trạng thái phụ thuộc: 6 Guest/Member clients cùng join `contest:3522`. 2) Thực hiện kết nối SignalR / gọi hub method / gửi HTTP probe: Phát chuỗi 3 sự kiện `ContestVoteCastedEvent` liên tiếp (TotalVotes tăng tới 110) cho `ContestId=3522`. 3) Ghi nhận kết quả handshake/negotiate, mã HTTP status hoặc ngoại lệ kết nối. 4) Kích hoạt phát sự kiện thử nghiệm và kiểm chứng cô lập kênh/nhóm: Kiểm tra gói tin `contestVoteUpdated` nhận được ở từng viewer client. 5) Đóng kết nối sạch sẽ và lưu trace kiểm thử đã loại bỏ JWT. |
| 7 | **Dữ liệu để kiểm thử** | Hub: `/hub/contests`; Setup: 6 Guest/Member clients cùng join `contest:3522`; Thao tác: Phát chuỗi 3 sự kiện `ContestVoteCastedEvent` liên tiếp (TotalVotes tăng tới 110) cho `ContestId=3522`. |
| 8 | **Kết quả mong đợi** | Tất cả `6` người xem trong kênh `contest:3522` đều nhận đủ `3` bản cập nhật (đạt TotalVotes=110) theo đúng thứ tự phát. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: ContestLiveHub (JoinContestChannel/LeaveContestChannel/GroupName); NotificationEventProcessor.ProcessContestVoteCastedAsync. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 88. NOT-HUB-0088 — SignalR ContestLiveHub — Phát trực tiếp biến động bình chọn cho 7 người xem đồng thời trên kênh `contest:3523` (kịch bản #23) [NOT-HUB-0088]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 88 |
| 2 | **ID/Mã kiểm thử** | NOT-HUB-0088 |
| 3 | **Tên kiểm thử** | SignalR ContestLiveHub — Phát trực tiếp biến động bình chọn cho 7 người xem đồng thời trên kênh `contest:3523` (kịch bản #23) [NOT-HUB-0088] |
| 4 | **Mô tả kiểm thử** | Kiểm tra kênh phát sóng trực tiếp lượt bình chọn cuộc thi công khai trên `/hub/contests`: Phát trực tiếp biến động bình chọn cho 7 người xem đồng thời trên kênh `contest:3523` (kịch bản #23). |
| 5 | **Môi trường kiểm thử** | Môi trường ASP.NET Core TestServer / WebSocket QA cho SignalR Hubs (`/hub/notifications`, `/hub/contests`) và `/health` probe; cấu hình JwtBearer với `ClockSkew = TimeSpan.Zero` và hook `OnMessageReceived` cho `access_token`; kiểm soát trực tiếp cờ `NotificationWorkerStatus` (`IsReady`, `LegacyImportReady`) và kết nối SQL. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo host NotificationService test với trạng thái phụ thuộc: 7 Guest/Member clients cùng join `contest:3523`. 2) Thực hiện kết nối SignalR / gọi hub method / gửi HTTP probe: Phát chuỗi 4 sự kiện `ContestVoteCastedEvent` liên tiếp (TotalVotes tăng tới 115) cho `ContestId=3523`. 3) Ghi nhận kết quả handshake/negotiate, mã HTTP status hoặc ngoại lệ kết nối. 4) Kích hoạt phát sự kiện thử nghiệm và kiểm chứng cô lập kênh/nhóm: Kiểm tra gói tin `contestVoteUpdated` nhận được ở từng viewer client. 5) Đóng kết nối sạch sẽ và lưu trace kiểm thử đã loại bỏ JWT. |
| 7 | **Dữ liệu để kiểm thử** | Hub: `/hub/contests`; Setup: 7 Guest/Member clients cùng join `contest:3523`; Thao tác: Phát chuỗi 4 sự kiện `ContestVoteCastedEvent` liên tiếp (TotalVotes tăng tới 115) cho `ContestId=3523`. |
| 8 | **Kết quả mong đợi** | Tất cả `7` người xem trong kênh `contest:3523` đều nhận đủ `4` bản cập nhật (đạt TotalVotes=115) theo đúng thứ tự phát. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: ContestLiveHub (JoinContestChannel/LeaveContestChannel/GroupName); NotificationEventProcessor.ProcessContestVoteCastedAsync. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 89. NOT-HUB-0089 — SignalR ContestLiveHub — Phát trực tiếp biến động bình chọn cho 2 người xem đồng thời trên kênh `contest:3524` (kịch bản #24) [NOT-HUB-0089]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 89 |
| 2 | **ID/Mã kiểm thử** | NOT-HUB-0089 |
| 3 | **Tên kiểm thử** | SignalR ContestLiveHub — Phát trực tiếp biến động bình chọn cho 2 người xem đồng thời trên kênh `contest:3524` (kịch bản #24) [NOT-HUB-0089] |
| 4 | **Mô tả kiểm thử** | Kiểm tra kênh phát sóng trực tiếp lượt bình chọn cuộc thi công khai trên `/hub/contests`: Phát trực tiếp biến động bình chọn cho 2 người xem đồng thời trên kênh `contest:3524` (kịch bản #24). |
| 5 | **Môi trường kiểm thử** | Môi trường ASP.NET Core TestServer / WebSocket QA cho SignalR Hubs (`/hub/notifications`, `/hub/contests`) và `/health` probe; cấu hình JwtBearer với `ClockSkew = TimeSpan.Zero` và hook `OnMessageReceived` cho `access_token`; kiểm soát trực tiếp cờ `NotificationWorkerStatus` (`IsReady`, `LegacyImportReady`) và kết nối SQL. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo host NotificationService test với trạng thái phụ thuộc: 2 Guest/Member clients cùng join `contest:3524`. 2) Thực hiện kết nối SignalR / gọi hub method / gửi HTTP probe: Phát chuỗi 1 sự kiện `ContestVoteCastedEvent` liên tiếp (TotalVotes tăng tới 120) cho `ContestId=3524`. 3) Ghi nhận kết quả handshake/negotiate, mã HTTP status hoặc ngoại lệ kết nối. 4) Kích hoạt phát sự kiện thử nghiệm và kiểm chứng cô lập kênh/nhóm: Kiểm tra gói tin `contestVoteUpdated` nhận được ở từng viewer client. 5) Đóng kết nối sạch sẽ và lưu trace kiểm thử đã loại bỏ JWT. |
| 7 | **Dữ liệu để kiểm thử** | Hub: `/hub/contests`; Setup: 2 Guest/Member clients cùng join `contest:3524`; Thao tác: Phát chuỗi 1 sự kiện `ContestVoteCastedEvent` liên tiếp (TotalVotes tăng tới 120) cho `ContestId=3524`. |
| 8 | **Kết quả mong đợi** | Tất cả `2` người xem trong kênh `contest:3524` đều nhận đủ `1` bản cập nhật (đạt TotalVotes=120) theo đúng thứ tự phát. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: ContestLiveHub (JoinContestChannel/LeaveContestChannel/GroupName); NotificationEventProcessor.ProcessContestVoteCastedAsync. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 90. NOT-HUB-0090 — SignalR ContestLiveHub — Phát trực tiếp biến động bình chọn cho 3 người xem đồng thời trên kênh `contest:3525` (kịch bản #25) [NOT-HUB-0090]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 90 |
| 2 | **ID/Mã kiểm thử** | NOT-HUB-0090 |
| 3 | **Tên kiểm thử** | SignalR ContestLiveHub — Phát trực tiếp biến động bình chọn cho 3 người xem đồng thời trên kênh `contest:3525` (kịch bản #25) [NOT-HUB-0090] |
| 4 | **Mô tả kiểm thử** | Kiểm tra kênh phát sóng trực tiếp lượt bình chọn cuộc thi công khai trên `/hub/contests`: Phát trực tiếp biến động bình chọn cho 3 người xem đồng thời trên kênh `contest:3525` (kịch bản #25). |
| 5 | **Môi trường kiểm thử** | Môi trường ASP.NET Core TestServer / WebSocket QA cho SignalR Hubs (`/hub/notifications`, `/hub/contests`) và `/health` probe; cấu hình JwtBearer với `ClockSkew = TimeSpan.Zero` và hook `OnMessageReceived` cho `access_token`; kiểm soát trực tiếp cờ `NotificationWorkerStatus` (`IsReady`, `LegacyImportReady`) và kết nối SQL. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo host NotificationService test với trạng thái phụ thuộc: 3 Guest/Member clients cùng join `contest:3525`. 2) Thực hiện kết nối SignalR / gọi hub method / gửi HTTP probe: Phát chuỗi 2 sự kiện `ContestVoteCastedEvent` liên tiếp (TotalVotes tăng tới 125) cho `ContestId=3525`. 3) Ghi nhận kết quả handshake/negotiate, mã HTTP status hoặc ngoại lệ kết nối. 4) Kích hoạt phát sự kiện thử nghiệm và kiểm chứng cô lập kênh/nhóm: Kiểm tra gói tin `contestVoteUpdated` nhận được ở từng viewer client. 5) Đóng kết nối sạch sẽ và lưu trace kiểm thử đã loại bỏ JWT. |
| 7 | **Dữ liệu để kiểm thử** | Hub: `/hub/contests`; Setup: 3 Guest/Member clients cùng join `contest:3525`; Thao tác: Phát chuỗi 2 sự kiện `ContestVoteCastedEvent` liên tiếp (TotalVotes tăng tới 125) cho `ContestId=3525`. |
| 8 | **Kết quả mong đợi** | Tất cả `3` người xem trong kênh `contest:3525` đều nhận đủ `2` bản cập nhật (đạt TotalVotes=125) theo đúng thứ tự phát. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: ContestLiveHub (JoinContestChannel/LeaveContestChannel/GroupName); NotificationEventProcessor.ProcessContestVoteCastedAsync. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 91. NOT-HUB-0091 — Readiness /health & Startup Bootstrap — Bảng chân trị /health [1/8]: WorkerReady=true, ImportReady=true, SQL=true -> HTTP 200 healthy [NOT-HUB-0091]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 91 |
| 2 | **ID/Mã kiểm thử** | NOT-HUB-0091 |
| 3 | **Tên kiểm thử** | Readiness /health & Startup Bootstrap — Bảng chân trị /health [1/8]: WorkerReady=true, ImportReady=true, SQL=true -> HTTP 200 healthy [NOT-HUB-0091] |
| 4 | **Mô tả kiểm thử** | Xác minh cơ chế kiểm tra sức khỏe dịch vụ `/health`, ràng buộc cấu hình khởi động và khởi tạo lược đồ SQL trong `Program.cs`: Bảng chân trị /health [1/8]: WorkerReady=true, ImportReady=true, SQL=true -> HTTP 200 healthy. |
| 5 | **Môi trường kiểm thử** | Môi trường ASP.NET Core TestServer / WebSocket QA cho SignalR Hubs (`/hub/notifications`, `/hub/contests`) và `/health` probe; cấu hình JwtBearer với `ClockSkew = TimeSpan.Zero` và hook `OnMessageReceived` cho `access_token`; kiểm soát trực tiếp cờ `NotificationWorkerStatus` (`IsReady`, `LegacyImportReady`) và kết nối SQL. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo host NotificationService test với trạng thái phụ thuộc: IsReady=true, LegacyImportReady=true, SQL CanConnect=true. 2) Thực hiện kết nối SignalR / gọi hub method / gửi HTTP probe: GET `/health` (không gửi token). 3) Ghi nhận kết quả handshake/negotiate, mã HTTP status hoặc ngoại lệ kết nối. 4) Kích hoạt phát sự kiện thử nghiệm và kiểm chứng cô lập kênh/nhóm: Kiểm tra mã HTTP status / ngoại lệ fail-fast / cấu trúc bảng và index trong SQL. 5) Đóng kết nối sạch sẽ và lưu trace kiểm thử đã loại bỏ JWT. |
| 7 | **Dữ liệu để kiểm thử** | Trạng thái hệ thống: IsReady=true, LegacyImportReady=true, SQL CanConnect=true; Thao tác: GET `/health` (không gửi token). |
| 8 | **Kết quả mong đợi** | HTTP 200 OK (`[AllowAnonymous]`); body JSON `{"status":"healthy"}`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: Program.cs (/health, JwtKeyValidator, EnsureCreated, DDL Bootstrap, DI Registration); NotificationDbContext.OnModelCreating. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 92. NOT-HUB-0092 — Readiness /health & Startup Bootstrap — Bảng chân trị /health [2/8]: WorkerReady=false (RabbitMQ đứt), ImportReady=true, SQL=true -> HTTP 503 [NOT-HUB-0092]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 92 |
| 2 | **ID/Mã kiểm thử** | NOT-HUB-0092 |
| 3 | **Tên kiểm thử** | Readiness /health & Startup Bootstrap — Bảng chân trị /health [2/8]: WorkerReady=false (RabbitMQ đứt), ImportReady=true, SQL=true -> HTTP 503 [NOT-HUB-0092] |
| 4 | **Mô tả kiểm thử** | Xác minh cơ chế kiểm tra sức khỏe dịch vụ `/health`, ràng buộc cấu hình khởi động và khởi tạo lược đồ SQL trong `Program.cs`: Bảng chân trị /health [2/8]: WorkerReady=false (RabbitMQ đứt), ImportReady=true, SQL=true -> HTTP 503. |
| 5 | **Môi trường kiểm thử** | Môi trường ASP.NET Core TestServer / WebSocket QA cho SignalR Hubs (`/hub/notifications`, `/hub/contests`) và `/health` probe; cấu hình JwtBearer với `ClockSkew = TimeSpan.Zero` và hook `OnMessageReceived` cho `access_token`; kiểm soát trực tiếp cờ `NotificationWorkerStatus` (`IsReady`, `LegacyImportReady`) và kết nối SQL. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo host NotificationService test với trạng thái phụ thuộc: IsReady=false, LegacyImportReady=true, SQL CanConnect=true. 2) Thực hiện kết nối SignalR / gọi hub method / gửi HTTP probe: GET `/health`. 3) Ghi nhận kết quả handshake/negotiate, mã HTTP status hoặc ngoại lệ kết nối. 4) Kích hoạt phát sự kiện thử nghiệm và kiểm chứng cô lập kênh/nhóm: Kiểm tra mã HTTP status / ngoại lệ fail-fast / cấu trúc bảng và index trong SQL. 5) Đóng kết nối sạch sẽ và lưu trace kiểm thử đã loại bỏ JWT. |
| 7 | **Dữ liệu để kiểm thử** | Trạng thái hệ thống: IsReady=false, LegacyImportReady=true, SQL CanConnect=true; Thao tác: GET `/health`. |
| 8 | **Kết quả mong đợi** | HTTP 503 Service Unavailable; ProblemDetails `'Notification service dependencies are unavailable.'`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: Program.cs (/health, JwtKeyValidator, EnsureCreated, DDL Bootstrap, DI Registration); NotificationDbContext.OnModelCreating. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 93. NOT-HUB-0093 — Readiness /health & Startup Bootstrap — Bảng chân trị /health [3/8]: WorkerReady=true, ImportReady=false (chưa import xong), SQL=true -> HTTP 503 [NOT-HUB-0093]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 93 |
| 2 | **ID/Mã kiểm thử** | NOT-HUB-0093 |
| 3 | **Tên kiểm thử** | Readiness /health & Startup Bootstrap — Bảng chân trị /health [3/8]: WorkerReady=true, ImportReady=false (chưa import xong), SQL=true -> HTTP 503 [NOT-HUB-0093] |
| 4 | **Mô tả kiểm thử** | Xác minh cơ chế kiểm tra sức khỏe dịch vụ `/health`, ràng buộc cấu hình khởi động và khởi tạo lược đồ SQL trong `Program.cs`: Bảng chân trị /health [3/8]: WorkerReady=true, ImportReady=false (chưa import xong), SQL=true -> HTTP 503. |
| 5 | **Môi trường kiểm thử** | Môi trường ASP.NET Core TestServer / WebSocket QA cho SignalR Hubs (`/hub/notifications`, `/hub/contests`) và `/health` probe; cấu hình JwtBearer với `ClockSkew = TimeSpan.Zero` và hook `OnMessageReceived` cho `access_token`; kiểm soát trực tiếp cờ `NotificationWorkerStatus` (`IsReady`, `LegacyImportReady`) và kết nối SQL. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo host NotificationService test với trạng thái phụ thuộc: IsReady=true, LegacyImportReady=false, SQL CanConnect=true. 2) Thực hiện kết nối SignalR / gọi hub method / gửi HTTP probe: GET `/health`. 3) Ghi nhận kết quả handshake/negotiate, mã HTTP status hoặc ngoại lệ kết nối. 4) Kích hoạt phát sự kiện thử nghiệm và kiểm chứng cô lập kênh/nhóm: Kiểm tra mã HTTP status / ngoại lệ fail-fast / cấu trúc bảng và index trong SQL. 5) Đóng kết nối sạch sẽ và lưu trace kiểm thử đã loại bỏ JWT. |
| 7 | **Dữ liệu để kiểm thử** | Trạng thái hệ thống: IsReady=true, LegacyImportReady=false, SQL CanConnect=true; Thao tác: GET `/health`. |
| 8 | **Kết quả mong đợi** | HTTP 503 Service Unavailable. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: Program.cs (/health, JwtKeyValidator, EnsureCreated, DDL Bootstrap, DI Registration); NotificationDbContext.OnModelCreating. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 94. NOT-HUB-0094 — Readiness /health & Startup Bootstrap — Bảng chân trị /health [4/8]: WorkerReady=true, ImportReady=true, SQL=false (mất kết nối DB) -> HTTP 503 [NOT-HUB-0094]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 94 |
| 2 | **ID/Mã kiểm thử** | NOT-HUB-0094 |
| 3 | **Tên kiểm thử** | Readiness /health & Startup Bootstrap — Bảng chân trị /health [4/8]: WorkerReady=true, ImportReady=true, SQL=false (mất kết nối DB) -> HTTP 503 [NOT-HUB-0094] |
| 4 | **Mô tả kiểm thử** | Xác minh cơ chế kiểm tra sức khỏe dịch vụ `/health`, ràng buộc cấu hình khởi động và khởi tạo lược đồ SQL trong `Program.cs`: Bảng chân trị /health [4/8]: WorkerReady=true, ImportReady=true, SQL=false (mất kết nối DB) -> HTTP 503. |
| 5 | **Môi trường kiểm thử** | Môi trường ASP.NET Core TestServer / WebSocket QA cho SignalR Hubs (`/hub/notifications`, `/hub/contests`) và `/health` probe; cấu hình JwtBearer với `ClockSkew = TimeSpan.Zero` và hook `OnMessageReceived` cho `access_token`; kiểm soát trực tiếp cờ `NotificationWorkerStatus` (`IsReady`, `LegacyImportReady`) và kết nối SQL. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo host NotificationService test với trạng thái phụ thuộc: IsReady=true, LegacyImportReady=true, SQL CanConnect=false. 2) Thực hiện kết nối SignalR / gọi hub method / gửi HTTP probe: GET `/health`. 3) Ghi nhận kết quả handshake/negotiate, mã HTTP status hoặc ngoại lệ kết nối. 4) Kích hoạt phát sự kiện thử nghiệm và kiểm chứng cô lập kênh/nhóm: Kiểm tra mã HTTP status / ngoại lệ fail-fast / cấu trúc bảng và index trong SQL. 5) Đóng kết nối sạch sẽ và lưu trace kiểm thử đã loại bỏ JWT. |
| 7 | **Dữ liệu để kiểm thử** | Trạng thái hệ thống: IsReady=true, LegacyImportReady=true, SQL CanConnect=false; Thao tác: GET `/health`. |
| 8 | **Kết quả mong đợi** | HTTP 503 Service Unavailable. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: Program.cs (/health, JwtKeyValidator, EnsureCreated, DDL Bootstrap, DI Registration); NotificationDbContext.OnModelCreating. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 95. NOT-HUB-0095 — Readiness /health & Startup Bootstrap — Bảng chân trị /health [5/8]: WorkerReady=false, ImportReady=false, SQL=true -> HTTP 503 [NOT-HUB-0095]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 95 |
| 2 | **ID/Mã kiểm thử** | NOT-HUB-0095 |
| 3 | **Tên kiểm thử** | Readiness /health & Startup Bootstrap — Bảng chân trị /health [5/8]: WorkerReady=false, ImportReady=false, SQL=true -> HTTP 503 [NOT-HUB-0095] |
| 4 | **Mô tả kiểm thử** | Xác minh cơ chế kiểm tra sức khỏe dịch vụ `/health`, ràng buộc cấu hình khởi động và khởi tạo lược đồ SQL trong `Program.cs`: Bảng chân trị /health [5/8]: WorkerReady=false, ImportReady=false, SQL=true -> HTTP 503. |
| 5 | **Môi trường kiểm thử** | Môi trường ASP.NET Core TestServer / WebSocket QA cho SignalR Hubs (`/hub/notifications`, `/hub/contests`) và `/health` probe; cấu hình JwtBearer với `ClockSkew = TimeSpan.Zero` và hook `OnMessageReceived` cho `access_token`; kiểm soát trực tiếp cờ `NotificationWorkerStatus` (`IsReady`, `LegacyImportReady`) và kết nối SQL. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo host NotificationService test với trạng thái phụ thuộc: IsReady=false, LegacyImportReady=false, SQL CanConnect=true. 2) Thực hiện kết nối SignalR / gọi hub method / gửi HTTP probe: GET `/health`. 3) Ghi nhận kết quả handshake/negotiate, mã HTTP status hoặc ngoại lệ kết nối. 4) Kích hoạt phát sự kiện thử nghiệm và kiểm chứng cô lập kênh/nhóm: Kiểm tra mã HTTP status / ngoại lệ fail-fast / cấu trúc bảng và index trong SQL. 5) Đóng kết nối sạch sẽ và lưu trace kiểm thử đã loại bỏ JWT. |
| 7 | **Dữ liệu để kiểm thử** | Trạng thái hệ thống: IsReady=false, LegacyImportReady=false, SQL CanConnect=true; Thao tác: GET `/health`. |
| 8 | **Kết quả mong đợi** | HTTP 503 Service Unavailable. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: Program.cs (/health, JwtKeyValidator, EnsureCreated, DDL Bootstrap, DI Registration); NotificationDbContext.OnModelCreating. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 96. NOT-HUB-0096 — Readiness /health & Startup Bootstrap — Bảng chân trị /health [6/8]: WorkerReady=false, ImportReady=true, SQL=false -> HTTP 503 [NOT-HUB-0096]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 96 |
| 2 | **ID/Mã kiểm thử** | NOT-HUB-0096 |
| 3 | **Tên kiểm thử** | Readiness /health & Startup Bootstrap — Bảng chân trị /health [6/8]: WorkerReady=false, ImportReady=true, SQL=false -> HTTP 503 [NOT-HUB-0096] |
| 4 | **Mô tả kiểm thử** | Xác minh cơ chế kiểm tra sức khỏe dịch vụ `/health`, ràng buộc cấu hình khởi động và khởi tạo lược đồ SQL trong `Program.cs`: Bảng chân trị /health [6/8]: WorkerReady=false, ImportReady=true, SQL=false -> HTTP 503. |
| 5 | **Môi trường kiểm thử** | Môi trường ASP.NET Core TestServer / WebSocket QA cho SignalR Hubs (`/hub/notifications`, `/hub/contests`) và `/health` probe; cấu hình JwtBearer với `ClockSkew = TimeSpan.Zero` và hook `OnMessageReceived` cho `access_token`; kiểm soát trực tiếp cờ `NotificationWorkerStatus` (`IsReady`, `LegacyImportReady`) và kết nối SQL. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo host NotificationService test với trạng thái phụ thuộc: IsReady=false, LegacyImportReady=true, SQL CanConnect=false. 2) Thực hiện kết nối SignalR / gọi hub method / gửi HTTP probe: GET `/health`. 3) Ghi nhận kết quả handshake/negotiate, mã HTTP status hoặc ngoại lệ kết nối. 4) Kích hoạt phát sự kiện thử nghiệm và kiểm chứng cô lập kênh/nhóm: Kiểm tra mã HTTP status / ngoại lệ fail-fast / cấu trúc bảng và index trong SQL. 5) Đóng kết nối sạch sẽ và lưu trace kiểm thử đã loại bỏ JWT. |
| 7 | **Dữ liệu để kiểm thử** | Trạng thái hệ thống: IsReady=false, LegacyImportReady=true, SQL CanConnect=false; Thao tác: GET `/health`. |
| 8 | **Kết quả mong đợi** | HTTP 503 Service Unavailable. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: Program.cs (/health, JwtKeyValidator, EnsureCreated, DDL Bootstrap, DI Registration); NotificationDbContext.OnModelCreating. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 97. NOT-HUB-0097 — Readiness /health & Startup Bootstrap — Bảng chân trị /health [7/8]: WorkerReady=true, ImportReady=false, SQL=false -> HTTP 503 [NOT-HUB-0097]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 97 |
| 2 | **ID/Mã kiểm thử** | NOT-HUB-0097 |
| 3 | **Tên kiểm thử** | Readiness /health & Startup Bootstrap — Bảng chân trị /health [7/8]: WorkerReady=true, ImportReady=false, SQL=false -> HTTP 503 [NOT-HUB-0097] |
| 4 | **Mô tả kiểm thử** | Xác minh cơ chế kiểm tra sức khỏe dịch vụ `/health`, ràng buộc cấu hình khởi động và khởi tạo lược đồ SQL trong `Program.cs`: Bảng chân trị /health [7/8]: WorkerReady=true, ImportReady=false, SQL=false -> HTTP 503. |
| 5 | **Môi trường kiểm thử** | Môi trường ASP.NET Core TestServer / WebSocket QA cho SignalR Hubs (`/hub/notifications`, `/hub/contests`) và `/health` probe; cấu hình JwtBearer với `ClockSkew = TimeSpan.Zero` và hook `OnMessageReceived` cho `access_token`; kiểm soát trực tiếp cờ `NotificationWorkerStatus` (`IsReady`, `LegacyImportReady`) và kết nối SQL. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo host NotificationService test với trạng thái phụ thuộc: IsReady=true, LegacyImportReady=false, SQL CanConnect=false. 2) Thực hiện kết nối SignalR / gọi hub method / gửi HTTP probe: GET `/health`. 3) Ghi nhận kết quả handshake/negotiate, mã HTTP status hoặc ngoại lệ kết nối. 4) Kích hoạt phát sự kiện thử nghiệm và kiểm chứng cô lập kênh/nhóm: Kiểm tra mã HTTP status / ngoại lệ fail-fast / cấu trúc bảng và index trong SQL. 5) Đóng kết nối sạch sẽ và lưu trace kiểm thử đã loại bỏ JWT. |
| 7 | **Dữ liệu để kiểm thử** | Trạng thái hệ thống: IsReady=true, LegacyImportReady=false, SQL CanConnect=false; Thao tác: GET `/health`. |
| 8 | **Kết quả mong đợi** | HTTP 503 Service Unavailable. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: Program.cs (/health, JwtKeyValidator, EnsureCreated, DDL Bootstrap, DI Registration); NotificationDbContext.OnModelCreating. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 98. NOT-HUB-0098 — Readiness /health & Startup Bootstrap — Bảng chân trị /health [8/8]: Cả 3 điều kiện đều false -> HTTP 503 [NOT-HUB-0098]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 98 |
| 2 | **ID/Mã kiểm thử** | NOT-HUB-0098 |
| 3 | **Tên kiểm thử** | Readiness /health & Startup Bootstrap — Bảng chân trị /health [8/8]: Cả 3 điều kiện đều false -> HTTP 503 [NOT-HUB-0098] |
| 4 | **Mô tả kiểm thử** | Xác minh cơ chế kiểm tra sức khỏe dịch vụ `/health`, ràng buộc cấu hình khởi động và khởi tạo lược đồ SQL trong `Program.cs`: Bảng chân trị /health [8/8]: Cả 3 điều kiện đều false -> HTTP 503. |
| 5 | **Môi trường kiểm thử** | Môi trường ASP.NET Core TestServer / WebSocket QA cho SignalR Hubs (`/hub/notifications`, `/hub/contests`) và `/health` probe; cấu hình JwtBearer với `ClockSkew = TimeSpan.Zero` và hook `OnMessageReceived` cho `access_token`; kiểm soát trực tiếp cờ `NotificationWorkerStatus` (`IsReady`, `LegacyImportReady`) và kết nối SQL. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo host NotificationService test với trạng thái phụ thuộc: IsReady=false, LegacyImportReady=false, SQL CanConnect=false. 2) Thực hiện kết nối SignalR / gọi hub method / gửi HTTP probe: GET `/health`. 3) Ghi nhận kết quả handshake/negotiate, mã HTTP status hoặc ngoại lệ kết nối. 4) Kích hoạt phát sự kiện thử nghiệm và kiểm chứng cô lập kênh/nhóm: Kiểm tra mã HTTP status / ngoại lệ fail-fast / cấu trúc bảng và index trong SQL. 5) Đóng kết nối sạch sẽ và lưu trace kiểm thử đã loại bỏ JWT. |
| 7 | **Dữ liệu để kiểm thử** | Trạng thái hệ thống: IsReady=false, LegacyImportReady=false, SQL CanConnect=false; Thao tác: GET `/health`. |
| 8 | **Kết quả mong đợi** | HTTP 503 Service Unavailable; không rò rỉ chuỗi kết nối SQL trong ProblemDetails. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: Program.cs (/health, JwtKeyValidator, EnsureCreated, DDL Bootstrap, DI Registration); NotificationDbContext.OnModelCreating. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 99. NOT-HUB-0099 — Readiness /health & Startup Bootstrap — Chuyển trạng thái động `/health`: 200 -> RabbitMQ rớt (503) -> RabbitMQ kết nối lại (200) [NOT-HUB-0099]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 99 |
| 2 | **ID/Mã kiểm thử** | NOT-HUB-0099 |
| 3 | **Tên kiểm thử** | Readiness /health & Startup Bootstrap — Chuyển trạng thái động `/health`: 200 -> RabbitMQ rớt (503) -> RabbitMQ kết nối lại (200) [NOT-HUB-0099] |
| 4 | **Mô tả kiểm thử** | Xác minh cơ chế kiểm tra sức khỏe dịch vụ `/health`, ràng buộc cấu hình khởi động và khởi tạo lược đồ SQL trong `Program.cs`: Chuyển trạng thái động `/health`: 200 -> RabbitMQ rớt (503) -> RabbitMQ kết nối lại (200). |
| 5 | **Môi trường kiểm thử** | Môi trường ASP.NET Core TestServer / WebSocket QA cho SignalR Hubs (`/hub/notifications`, `/hub/contests`) và `/health` probe; cấu hình JwtBearer với `ClockSkew = TimeSpan.Zero` và hook `OnMessageReceived` cho `access_token`; kiểm soát trực tiếp cờ `NotificationWorkerStatus` (`IsReady`, `LegacyImportReady`) và kết nối SQL. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo host NotificationService test với trạng thái phụ thuộc: Đang healthy -> giả lập `ConnectionShutdownAsync` -> giả lập reconnect thành công. 2) Thực hiện kết nối SignalR / gọi hub method / gửi HTTP probe: Gọi `GET /health` ở cả 3 pha. 3) Ghi nhận kết quả handshake/negotiate, mã HTTP status hoặc ngoại lệ kết nối. 4) Kích hoạt phát sự kiện thử nghiệm và kiểm chứng cô lập kênh/nhóm: Kiểm tra mã HTTP status / ngoại lệ fail-fast / cấu trúc bảng và index trong SQL. 5) Đóng kết nối sạch sẽ và lưu trace kiểm thử đã loại bỏ JWT. |
| 7 | **Dữ liệu để kiểm thử** | Trạng thái hệ thống: Đang healthy -> giả lập `ConnectionShutdownAsync` -> giả lập reconnect thành công; Thao tác: Gọi `GET /health` ở cả 3 pha. |
| 8 | **Kết quả mong đợi** | Pha 1 trả 200; Pha 2 trả 503 ngay lập tức; Pha 3 tự phục hồi về 200. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: Program.cs (/health, JwtKeyValidator, EnsureCreated, DDL Bootstrap, DI Registration); NotificationDbContext.OnModelCreating. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 100. NOT-HUB-0100 — Readiness /health & Startup Bootstrap — `/health` không yêu cầu xác thực và cũng không lỗi nếu client gửi kèm Bearer token hết hạn/rác [NOT-HUB-0100]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 100 |
| 2 | **ID/Mã kiểm thử** | NOT-HUB-0100 |
| 3 | **Tên kiểm thử** | Readiness /health & Startup Bootstrap — `/health` không yêu cầu xác thực và cũng không lỗi nếu client gửi kèm Bearer token hết hạn/rác [NOT-HUB-0100] |
| 4 | **Mô tả kiểm thử** | Xác minh cơ chế kiểm tra sức khỏe dịch vụ `/health`, ràng buộc cấu hình khởi động và khởi tạo lược đồ SQL trong `Program.cs`: `/health` không yêu cầu xác thực và cũng không lỗi nếu client gửi kèm Bearer token hết hạn/rác. |
| 5 | **Môi trường kiểm thử** | Môi trường ASP.NET Core TestServer / WebSocket QA cho SignalR Hubs (`/hub/notifications`, `/hub/contests`) và `/health` probe; cấu hình JwtBearer với `ClockSkew = TimeSpan.Zero` và hook `OnMessageReceived` cho `access_token`; kiểm soát trực tiếp cờ `NotificationWorkerStatus` (`IsReady`, `LegacyImportReady`) và kết nối SQL. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo host NotificationService test với trạng thái phụ thuộc: Tất cả phụ thuộc sẵn sàng. 2) Thực hiện kết nối SignalR / gọi hub method / gửi HTTP probe: GET `/health` kèm `Authorization: Bearer invalid-token`. 3) Ghi nhận kết quả handshake/negotiate, mã HTTP status hoặc ngoại lệ kết nối. 4) Kích hoạt phát sự kiện thử nghiệm và kiểm chứng cô lập kênh/nhóm: Kiểm tra mã HTTP status / ngoại lệ fail-fast / cấu trúc bảng và index trong SQL. 5) Đóng kết nối sạch sẽ và lưu trace kiểm thử đã loại bỏ JWT. |
| 7 | **Dữ liệu để kiểm thử** | Trạng thái hệ thống: Tất cả phụ thuộc sẵn sàng; Thao tác: GET `/health` kèm `Authorization: Bearer invalid-token`. |
| 8 | **Kết quả mong đợi** | Endpoint `AllowAnonymous()` trả HTTP 200 OK phục vụ Docker/Kubernetes healthcheck ổn định. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: Program.cs (/health, JwtKeyValidator, EnsureCreated, DDL Bootstrap, DI Registration); NotificationDbContext.OnModelCreating. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 101. NOT-HUB-0101 — Readiness /health & Startup Bootstrap — Phản hồi 503 của `/health` tuân thủ chuẩn RFC 7807 `application/problem+json` và không lộ stack trace [NOT-HUB-0101]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 101 |
| 2 | **ID/Mã kiểm thử** | NOT-HUB-0101 |
| 3 | **Tên kiểm thử** | Readiness /health & Startup Bootstrap — Phản hồi 503 của `/health` tuân thủ chuẩn RFC 7807 `application/problem+json` và không lộ stack trace [NOT-HUB-0101] |
| 4 | **Mô tả kiểm thử** | Xác minh cơ chế kiểm tra sức khỏe dịch vụ `/health`, ràng buộc cấu hình khởi động và khởi tạo lược đồ SQL trong `Program.cs`: Phản hồi 503 của `/health` tuân thủ chuẩn RFC 7807 `application/problem+json` và không lộ stack trace. |
| 5 | **Môi trường kiểm thử** | Môi trường ASP.NET Core TestServer / WebSocket QA cho SignalR Hubs (`/hub/notifications`, `/hub/contests`) và `/health` probe; cấu hình JwtBearer với `ClockSkew = TimeSpan.Zero` và hook `OnMessageReceived` cho `access_token`; kiểm soát trực tiếp cờ `NotificationWorkerStatus` (`IsReady`, `LegacyImportReady`) và kết nối SQL. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo host NotificationService test với trạng thái phụ thuộc: IsReady=false. 2) Thực hiện kết nối SignalR / gọi hub method / gửi HTTP probe: GET `/health`. 3) Ghi nhận kết quả handshake/negotiate, mã HTTP status hoặc ngoại lệ kết nối. 4) Kích hoạt phát sự kiện thử nghiệm và kiểm chứng cô lập kênh/nhóm: Kiểm tra mã HTTP status / ngoại lệ fail-fast / cấu trúc bảng và index trong SQL. 5) Đóng kết nối sạch sẽ và lưu trace kiểm thử đã loại bỏ JWT. |
| 7 | **Dữ liệu để kiểm thử** | Trạng thái hệ thống: IsReady=false; Thao tác: GET `/health`. |
| 8 | **Kết quả mong đợi** | Status 503, `detail='Notification service dependencies are unavailable.'`, không lộ tên host nội bộ hay mật khẩu. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: Program.cs (/health, JwtKeyValidator, EnsureCreated, DDL Bootstrap, DI Registration); NotificationDbContext.OnModelCreating. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 102. NOT-HUB-0102 — Readiness /health & Startup Bootstrap — Ngắn mạch điều kiện `&&`: khi `workerStatus.IsReady == false`, `/health` trả 503 ngay mà không cần gõ `CanConnectAsync` vào SQL đang quá tải [NOT-HUB-0102]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 102 |
| 2 | **ID/Mã kiểm thử** | NOT-HUB-0102 |
| 3 | **Tên kiểm thử** | Readiness /health & Startup Bootstrap — Ngắn mạch điều kiện `&&`: khi `workerStatus.IsReady == false`, `/health` trả 503 ngay mà không cần gõ `CanConnectAsync` vào SQL đang quá tải [NOT-HUB-0102] |
| 4 | **Mô tả kiểm thử** | Xác minh cơ chế kiểm tra sức khỏe dịch vụ `/health`, ràng buộc cấu hình khởi động và khởi tạo lược đồ SQL trong `Program.cs`: Ngắn mạch điều kiện `&&`: khi `workerStatus.IsReady == false`, `/health` trả 503 ngay mà không cần gõ `CanConnectAsync` vào SQL đang quá tải. |
| 5 | **Môi trường kiểm thử** | Môi trường ASP.NET Core TestServer / WebSocket QA cho SignalR Hubs (`/hub/notifications`, `/hub/contests`) và `/health` probe; cấu hình JwtBearer với `ClockSkew = TimeSpan.Zero` và hook `OnMessageReceived` cho `access_token`; kiểm soát trực tiếp cờ `NotificationWorkerStatus` (`IsReady`, `LegacyImportReady`) và kết nối SQL. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo host NotificationService test với trạng thái phụ thuộc: IsReady=false, gắn spy theo dõi `CanConnectAsync`. 2) Thực hiện kết nối SignalR / gọi hub method / gửi HTTP probe: GET `/health`. 3) Ghi nhận kết quả handshake/negotiate, mã HTTP status hoặc ngoại lệ kết nối. 4) Kích hoạt phát sự kiện thử nghiệm và kiểm chứng cô lập kênh/nhóm: Kiểm tra mã HTTP status / ngoại lệ fail-fast / cấu trúc bảng và index trong SQL. 5) Đóng kết nối sạch sẽ và lưu trace kiểm thử đã loại bỏ JWT. |
| 7 | **Dữ liệu để kiểm thử** | Trạng thái hệ thống: IsReady=false, gắn spy theo dõi `CanConnectAsync`; Thao tác: GET `/health`. |
| 8 | **Kết quả mong đợi** | Toán tử `&&` trong C# ngắn mạch tại `workerStatus.IsReady`, giảm tải cho SQL Server khi hệ thống chưa sẵn sàng. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: Program.cs (/health, JwtKeyValidator, EnsureCreated, DDL Bootstrap, DI Registration); NotificationDbContext.OnModelCreating. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 103. NOT-HUB-0103 — Readiness /health & Startup Bootstrap — Startup Fail-Fast: thiếu `ConnectionStrings:NotificationConnection` -> ném `InvalidOperationException` ngay khi khởi động [NOT-HUB-0103]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 103 |
| 2 | **ID/Mã kiểm thử** | NOT-HUB-0103 |
| 3 | **Tên kiểm thử** | Readiness /health & Startup Bootstrap — Startup Fail-Fast: thiếu `ConnectionStrings:NotificationConnection` -> ném `InvalidOperationException` ngay khi khởi động [NOT-HUB-0103] |
| 4 | **Mô tả kiểm thử** | Xác minh cơ chế kiểm tra sức khỏe dịch vụ `/health`, ràng buộc cấu hình khởi động và khởi tạo lược đồ SQL trong `Program.cs`: Startup Fail-Fast: thiếu `ConnectionStrings:NotificationConnection` -> ném `InvalidOperationException` ngay khi khởi động. |
| 5 | **Môi trường kiểm thử** | Môi trường ASP.NET Core TestServer / WebSocket QA cho SignalR Hubs (`/hub/notifications`, `/hub/contests`) và `/health` probe; cấu hình JwtBearer với `ClockSkew = TimeSpan.Zero` và hook `OnMessageReceived` cho `access_token`; kiểm soát trực tiếp cờ `NotificationWorkerStatus` (`IsReady`, `LegacyImportReady`) và kết nối SQL. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo host NotificationService test với trạng thái phụ thuộc: Bỏ trống `ConnectionStrings:NotificationConnection`. 2) Thực hiện kết nối SignalR / gọi hub method / gửi HTTP probe: Khởi tạo `WebApplication` trong `Program.cs`. 3) Ghi nhận kết quả handshake/negotiate, mã HTTP status hoặc ngoại lệ kết nối. 4) Kích hoạt phát sự kiện thử nghiệm và kiểm chứng cô lập kênh/nhóm: Kiểm tra mã HTTP status / ngoại lệ fail-fast / cấu trúc bảng và index trong SQL. 5) Đóng kết nối sạch sẽ và lưu trace kiểm thử đã loại bỏ JWT. |
| 7 | **Dữ liệu để kiểm thử** | Trạng thái hệ thống: Bỏ trống `ConnectionStrings:NotificationConnection`; Thao tác: Khởi tạo `WebApplication` trong `Program.cs`. |
| 8 | **Kết quả mong đợi** | Ném `InvalidOperationException("ConnectionStrings:NotificationConnection is required.")` rõ ràng, từ chối chạy với cấu hình lỗi. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: Program.cs (/health, JwtKeyValidator, EnsureCreated, DDL Bootstrap, DI Registration); NotificationDbContext.OnModelCreating. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 104. NOT-HUB-0104 — Readiness /health & Startup Bootstrap — Startup Fail-Fast: thiếu hoàn toàn `Jwt:Key` (null) -> `JwtKeyValidator.GetRequiredKey` chặn khởi động [NOT-HUB-0104]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 104 |
| 2 | **ID/Mã kiểm thử** | NOT-HUB-0104 |
| 3 | **Tên kiểm thử** | Readiness /health & Startup Bootstrap — Startup Fail-Fast: thiếu hoàn toàn `Jwt:Key` (null) -> `JwtKeyValidator.GetRequiredKey` chặn khởi động [NOT-HUB-0104] |
| 4 | **Mô tả kiểm thử** | Xác minh cơ chế kiểm tra sức khỏe dịch vụ `/health`, ràng buộc cấu hình khởi động và khởi tạo lược đồ SQL trong `Program.cs`: Startup Fail-Fast: thiếu hoàn toàn `Jwt:Key` (null) -> `JwtKeyValidator.GetRequiredKey` chặn khởi động. |
| 5 | **Môi trường kiểm thử** | Môi trường ASP.NET Core TestServer / WebSocket QA cho SignalR Hubs (`/hub/notifications`, `/hub/contests`) và `/health` probe; cấu hình JwtBearer với `ClockSkew = TimeSpan.Zero` và hook `OnMessageReceived` cho `access_token`; kiểm soát trực tiếp cờ `NotificationWorkerStatus` (`IsReady`, `LegacyImportReady`) và kết nối SQL. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo host NotificationService test với trạng thái phụ thuộc: Bỏ trống `Jwt:Key`. 2) Thực hiện kết nối SignalR / gọi hub method / gửi HTTP probe: Khởi động host. 3) Ghi nhận kết quả handshake/negotiate, mã HTTP status hoặc ngoại lệ kết nối. 4) Kích hoạt phát sự kiện thử nghiệm và kiểm chứng cô lập kênh/nhóm: Kiểm tra mã HTTP status / ngoại lệ fail-fast / cấu trúc bảng và index trong SQL. 5) Đóng kết nối sạch sẽ và lưu trace kiểm thử đã loại bỏ JWT. |
| 7 | **Dữ liệu để kiểm thử** | Trạng thái hệ thống: Bỏ trống `Jwt:Key`; Thao tác: Khởi động host. |
| 8 | **Kết quả mong đợi** | Ném ngoại lệ cấu hình khóa JWT không hợp lệ, tuyệt đối không dùng khóa rỗng. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: Program.cs (/health, JwtKeyValidator, EnsureCreated, DDL Bootstrap, DI Registration); NotificationDbContext.OnModelCreating. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 105. NOT-HUB-0105 — Readiness /health & Startup Bootstrap — Startup Fail-Fast: `Jwt:Key` chỉ có khoảng trắng -> chặn khởi động [NOT-HUB-0105]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 105 |
| 2 | **ID/Mã kiểm thử** | NOT-HUB-0105 |
| 3 | **Tên kiểm thử** | Readiness /health & Startup Bootstrap — Startup Fail-Fast: `Jwt:Key` chỉ có khoảng trắng -> chặn khởi động [NOT-HUB-0105] |
| 4 | **Mô tả kiểm thử** | Xác minh cơ chế kiểm tra sức khỏe dịch vụ `/health`, ràng buộc cấu hình khởi động và khởi tạo lược đồ SQL trong `Program.cs`: Startup Fail-Fast: `Jwt:Key` chỉ có khoảng trắng -> chặn khởi động. |
| 5 | **Môi trường kiểm thử** | Môi trường ASP.NET Core TestServer / WebSocket QA cho SignalR Hubs (`/hub/notifications`, `/hub/contests`) và `/health` probe; cấu hình JwtBearer với `ClockSkew = TimeSpan.Zero` và hook `OnMessageReceived` cho `access_token`; kiểm soát trực tiếp cờ `NotificationWorkerStatus` (`IsReady`, `LegacyImportReady`) và kết nối SQL. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo host NotificationService test với trạng thái phụ thuộc: `Jwt:Key = '                                '`. 2) Thực hiện kết nối SignalR / gọi hub method / gửi HTTP probe: Khởi động host. 3) Ghi nhận kết quả handshake/negotiate, mã HTTP status hoặc ngoại lệ kết nối. 4) Kích hoạt phát sự kiện thử nghiệm và kiểm chứng cô lập kênh/nhóm: Kiểm tra mã HTTP status / ngoại lệ fail-fast / cấu trúc bảng và index trong SQL. 5) Đóng kết nối sạch sẽ và lưu trace kiểm thử đã loại bỏ JWT. |
| 7 | **Dữ liệu để kiểm thử** | Trạng thái hệ thống: `Jwt:Key = '                                '`; Thao tác: Khởi động host. |
| 8 | **Kết quả mong đợi** | `JwtKeyValidator` từ chối khóa chỉ gồm khoảng trắng. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: Program.cs (/health, JwtKeyValidator, EnsureCreated, DDL Bootstrap, DI Registration); NotificationDbContext.OnModelCreating. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 106. NOT-HUB-0106 — Readiness /health & Startup Bootstrap — Startup Fail-Fast: `Jwt:Key` ngắn 31 byte UTF-8 (dưới ngưỡng tối thiểu 32 byte cho HMAC-SHA256) -> chặn khởi động [NOT-HUB-0106]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 106 |
| 2 | **ID/Mã kiểm thử** | NOT-HUB-0106 |
| 3 | **Tên kiểm thử** | Readiness /health & Startup Bootstrap — Startup Fail-Fast: `Jwt:Key` ngắn 31 byte UTF-8 (dưới ngưỡng tối thiểu 32 byte cho HMAC-SHA256) -> chặn khởi động [NOT-HUB-0106] |
| 4 | **Mô tả kiểm thử** | Xác minh cơ chế kiểm tra sức khỏe dịch vụ `/health`, ràng buộc cấu hình khởi động và khởi tạo lược đồ SQL trong `Program.cs`: Startup Fail-Fast: `Jwt:Key` ngắn 31 byte UTF-8 (dưới ngưỡng tối thiểu 32 byte cho HMAC-SHA256) -> chặn khởi động. |
| 5 | **Môi trường kiểm thử** | Môi trường ASP.NET Core TestServer / WebSocket QA cho SignalR Hubs (`/hub/notifications`, `/hub/contests`) và `/health` probe; cấu hình JwtBearer với `ClockSkew = TimeSpan.Zero` và hook `OnMessageReceived` cho `access_token`; kiểm soát trực tiếp cờ `NotificationWorkerStatus` (`IsReady`, `LegacyImportReady`) và kết nối SQL. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo host NotificationService test với trạng thái phụ thuộc: `Jwt:Key = repeat('k', 31)`. 2) Thực hiện kết nối SignalR / gọi hub method / gửi HTTP probe: Khởi động host. 3) Ghi nhận kết quả handshake/negotiate, mã HTTP status hoặc ngoại lệ kết nối. 4) Kích hoạt phát sự kiện thử nghiệm và kiểm chứng cô lập kênh/nhóm: Kiểm tra mã HTTP status / ngoại lệ fail-fast / cấu trúc bảng và index trong SQL. 5) Đóng kết nối sạch sẽ và lưu trace kiểm thử đã loại bỏ JWT. |
| 7 | **Dữ liệu để kiểm thử** | Trạng thái hệ thống: `Jwt:Key = repeat('k', 31)`; Thao tác: Khởi động host. |
| 8 | **Kết quả mong đợi** | Ném ngoại lệ yêu cầu khóa tối thiểu 32 byte. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: Program.cs (/health, JwtKeyValidator, EnsureCreated, DDL Bootstrap, DI Registration); NotificationDbContext.OnModelCreating. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 107. NOT-HUB-0107 — Readiness /health & Startup Bootstrap — Startup hợp lệ: `Jwt:Key` đúng biên tối thiểu 32 byte ASCII -> khởi động thành công [NOT-HUB-0107]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 107 |
| 2 | **ID/Mã kiểm thử** | NOT-HUB-0107 |
| 3 | **Tên kiểm thử** | Readiness /health & Startup Bootstrap — Startup hợp lệ: `Jwt:Key` đúng biên tối thiểu 32 byte ASCII -> khởi động thành công [NOT-HUB-0107] |
| 4 | **Mô tả kiểm thử** | Xác minh cơ chế kiểm tra sức khỏe dịch vụ `/health`, ràng buộc cấu hình khởi động và khởi tạo lược đồ SQL trong `Program.cs`: Startup hợp lệ: `Jwt:Key` đúng biên tối thiểu 32 byte ASCII -> khởi động thành công. |
| 5 | **Môi trường kiểm thử** | Môi trường ASP.NET Core TestServer / WebSocket QA cho SignalR Hubs (`/hub/notifications`, `/hub/contests`) và `/health` probe; cấu hình JwtBearer với `ClockSkew = TimeSpan.Zero` và hook `OnMessageReceived` cho `access_token`; kiểm soát trực tiếp cờ `NotificationWorkerStatus` (`IsReady`, `LegacyImportReady`) và kết nối SQL. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo host NotificationService test với trạng thái phụ thuộc: `Jwt:Key = repeat('k', 32)`. 2) Thực hiện kết nối SignalR / gọi hub method / gửi HTTP probe: Khởi động host. 3) Ghi nhận kết quả handshake/negotiate, mã HTTP status hoặc ngoại lệ kết nối. 4) Kích hoạt phát sự kiện thử nghiệm và kiểm chứng cô lập kênh/nhóm: Kiểm tra mã HTTP status / ngoại lệ fail-fast / cấu trúc bảng và index trong SQL. 5) Đóng kết nối sạch sẽ và lưu trace kiểm thử đã loại bỏ JWT. |
| 7 | **Dữ liệu để kiểm thử** | Trạng thái hệ thống: `Jwt:Key = repeat('k', 32)`; Thao tác: Khởi động host. |
| 8 | **Kết quả mong đợi** | `JwtKeyValidator.GetRequiredKey` chấp nhận khóa 32 byte. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: Program.cs (/health, JwtKeyValidator, EnsureCreated, DDL Bootstrap, DI Registration); NotificationDbContext.OnModelCreating. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 108. NOT-HUB-0108 — Readiness /health & Startup Bootstrap — Startup hợp lệ: `Jwt:Key` dài 64 byte -> khởi động thành công [NOT-HUB-0108]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 108 |
| 2 | **ID/Mã kiểm thử** | NOT-HUB-0108 |
| 3 | **Tên kiểm thử** | Readiness /health & Startup Bootstrap — Startup hợp lệ: `Jwt:Key` dài 64 byte -> khởi động thành công [NOT-HUB-0108] |
| 4 | **Mô tả kiểm thử** | Xác minh cơ chế kiểm tra sức khỏe dịch vụ `/health`, ràng buộc cấu hình khởi động và khởi tạo lược đồ SQL trong `Program.cs`: Startup hợp lệ: `Jwt:Key` dài 64 byte -> khởi động thành công. |
| 5 | **Môi trường kiểm thử** | Môi trường ASP.NET Core TestServer / WebSocket QA cho SignalR Hubs (`/hub/notifications`, `/hub/contests`) và `/health` probe; cấu hình JwtBearer với `ClockSkew = TimeSpan.Zero` và hook `OnMessageReceived` cho `access_token`; kiểm soát trực tiếp cờ `NotificationWorkerStatus` (`IsReady`, `LegacyImportReady`) và kết nối SQL. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo host NotificationService test với trạng thái phụ thuộc: `Jwt:Key = repeat('k', 64)`. 2) Thực hiện kết nối SignalR / gọi hub method / gửi HTTP probe: Khởi động host. 3) Ghi nhận kết quả handshake/negotiate, mã HTTP status hoặc ngoại lệ kết nối. 4) Kích hoạt phát sự kiện thử nghiệm và kiểm chứng cô lập kênh/nhóm: Kiểm tra mã HTTP status / ngoại lệ fail-fast / cấu trúc bảng và index trong SQL. 5) Đóng kết nối sạch sẽ và lưu trace kiểm thử đã loại bỏ JWT. |
| 7 | **Dữ liệu để kiểm thử** | Trạng thái hệ thống: `Jwt:Key = repeat('k', 64)`; Thao tác: Khởi động host. |
| 8 | **Kết quả mong đợi** | Khởi động thành công. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: Program.cs (/health, JwtKeyValidator, EnsureCreated, DDL Bootstrap, DI Registration); NotificationDbContext.OnModelCreating. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 109. NOT-HUB-0109 — Readiness /health & Startup Bootstrap — Startup fallback: không cấu hình `Jwt:Issuer` và `Jwt:Audience` -> mặc định về `'JamesThewApi'` và `'JamesThewClient'` [NOT-HUB-0109]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 109 |
| 2 | **ID/Mã kiểm thử** | NOT-HUB-0109 |
| 3 | **Tên kiểm thử** | Readiness /health & Startup Bootstrap — Startup fallback: không cấu hình `Jwt:Issuer` và `Jwt:Audience` -> mặc định về `'JamesThewApi'` và `'JamesThewClient'` [NOT-HUB-0109] |
| 4 | **Mô tả kiểm thử** | Xác minh cơ chế kiểm tra sức khỏe dịch vụ `/health`, ràng buộc cấu hình khởi động và khởi tạo lược đồ SQL trong `Program.cs`: Startup fallback: không cấu hình `Jwt:Issuer` và `Jwt:Audience` -> mặc định về `'JamesThewApi'` và `'JamesThewClient'`. |
| 5 | **Môi trường kiểm thử** | Môi trường ASP.NET Core TestServer / WebSocket QA cho SignalR Hubs (`/hub/notifications`, `/hub/contests`) và `/health` probe; cấu hình JwtBearer với `ClockSkew = TimeSpan.Zero` và hook `OnMessageReceived` cho `access_token`; kiểm soát trực tiếp cờ `NotificationWorkerStatus` (`IsReady`, `LegacyImportReady`) và kết nối SQL. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo host NotificationService test với trạng thái phụ thuộc: Bỏ trống `Jwt:Issuer` và `Jwt:Audience`. 2) Thực hiện kết nối SignalR / gọi hub method / gửi HTTP probe: Gửi JWT có `iss='JamesThewApi', aud='JamesThewClient'` vào `/api/notifications`. 3) Ghi nhận kết quả handshake/negotiate, mã HTTP status hoặc ngoại lệ kết nối. 4) Kích hoạt phát sự kiện thử nghiệm và kiểm chứng cô lập kênh/nhóm: Kiểm tra mã HTTP status / ngoại lệ fail-fast / cấu trúc bảng và index trong SQL. 5) Đóng kết nối sạch sẽ và lưu trace kiểm thử đã loại bỏ JWT. |
| 7 | **Dữ liệu để kiểm thử** | Trạng thái hệ thống: Bỏ trống `Jwt:Issuer` và `Jwt:Audience`; Thao tác: Gửi JWT có `iss='JamesThewApi', aud='JamesThewClient'` vào `/api/notifications`. |
| 8 | **Kết quả mong đợi** | Xác thực JWT khớp mặc định thành công HTTP 200 OK. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: Program.cs (/health, JwtKeyValidator, EnsureCreated, DDL Bootstrap, DI Registration); NotificationDbContext.OnModelCreating. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 110. NOT-HUB-0110 — Readiness /health & Startup Bootstrap — Bootstrap DDL Relational: tự tạo bảng `dbo.NotificationDeviceTokens` kèm unique index `IX_NotificationDeviceTokens_Token` nếu DB cũ chưa có [NOT-HUB-0110]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 110 |
| 2 | **ID/Mã kiểm thử** | NOT-HUB-0110 |
| 3 | **Tên kiểm thử** | Readiness /health & Startup Bootstrap — Bootstrap DDL Relational: tự tạo bảng `dbo.NotificationDeviceTokens` kèm unique index `IX_NotificationDeviceTokens_Token` nếu DB cũ chưa có [NOT-HUB-0110] |
| 4 | **Mô tả kiểm thử** | Xác minh cơ chế kiểm tra sức khỏe dịch vụ `/health`, ràng buộc cấu hình khởi động và khởi tạo lược đồ SQL trong `Program.cs`: Bootstrap DDL Relational: tự tạo bảng `dbo.NotificationDeviceTokens` kèm unique index `IX_NotificationDeviceTokens_Token` nếu DB cũ chưa có. |
| 5 | **Môi trường kiểm thử** | Môi trường ASP.NET Core TestServer / WebSocket QA cho SignalR Hubs (`/hub/notifications`, `/hub/contests`) và `/health` probe; cấu hình JwtBearer với `ClockSkew = TimeSpan.Zero` và hook `OnMessageReceived` cho `access_token`; kiểm soát trực tiếp cờ `NotificationWorkerStatus` (`IsReady`, `LegacyImportReady`) và kết nối SQL. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo host NotificationService test với trạng thái phụ thuộc: SQL DB đã có bảng `Notifications` cũ nhưng chưa có bảng `NotificationDeviceTokens`. 2) Thực hiện kết nối SignalR / gọi hub method / gửi HTTP probe: Khởi động `Program.cs`. 3) Ghi nhận kết quả handshake/negotiate, mã HTTP status hoặc ngoại lệ kết nối. 4) Kích hoạt phát sự kiện thử nghiệm và kiểm chứng cô lập kênh/nhóm: Kiểm tra mã HTTP status / ngoại lệ fail-fast / cấu trúc bảng và index trong SQL. 5) Đóng kết nối sạch sẽ và lưu trace kiểm thử đã loại bỏ JWT. |
| 7 | **Dữ liệu để kiểm thử** | Trạng thái hệ thống: SQL DB đã có bảng `Notifications` cũ nhưng chưa có bảng `NotificationDeviceTokens`; Thao tác: Khởi động `Program.cs`. |
| 8 | **Kết quả mong đợi** | Khối SQL `IF OBJECT_ID(N'dbo.NotificationDeviceTokens', N'U') IS NULL` tạo bảng và cả 2 index thành công. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: Program.cs (/health, JwtKeyValidator, EnsureCreated, DDL Bootstrap, DI Registration); NotificationDbContext.OnModelCreating. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 111. NOT-HUB-0111 — Readiness /health & Startup Bootstrap — Bootstrap DDL Relational: tự tạo bảng `dbo.NotificationSchedules` kèm index `IX_NotificationSchedules_IsEnabled_Frequency` nếu chưa có [NOT-HUB-0111]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 111 |
| 2 | **ID/Mã kiểm thử** | NOT-HUB-0111 |
| 3 | **Tên kiểm thử** | Readiness /health & Startup Bootstrap — Bootstrap DDL Relational: tự tạo bảng `dbo.NotificationSchedules` kèm index `IX_NotificationSchedules_IsEnabled_Frequency` nếu chưa có [NOT-HUB-0111] |
| 4 | **Mô tả kiểm thử** | Xác minh cơ chế kiểm tra sức khỏe dịch vụ `/health`, ràng buộc cấu hình khởi động và khởi tạo lược đồ SQL trong `Program.cs`: Bootstrap DDL Relational: tự tạo bảng `dbo.NotificationSchedules` kèm index `IX_NotificationSchedules_IsEnabled_Frequency` nếu chưa có. |
| 5 | **Môi trường kiểm thử** | Môi trường ASP.NET Core TestServer / WebSocket QA cho SignalR Hubs (`/hub/notifications`, `/hub/contests`) và `/health` probe; cấu hình JwtBearer với `ClockSkew = TimeSpan.Zero` và hook `OnMessageReceived` cho `access_token`; kiểm soát trực tiếp cờ `NotificationWorkerStatus` (`IsReady`, `LegacyImportReady`) và kết nối SQL. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo host NotificationService test với trạng thái phụ thuộc: SQL DB chưa có bảng `NotificationSchedules`. 2) Thực hiện kết nối SignalR / gọi hub method / gửi HTTP probe: Khởi động `Program.cs`. 3) Ghi nhận kết quả handshake/negotiate, mã HTTP status hoặc ngoại lệ kết nối. 4) Kích hoạt phát sự kiện thử nghiệm và kiểm chứng cô lập kênh/nhóm: Kiểm tra mã HTTP status / ngoại lệ fail-fast / cấu trúc bảng và index trong SQL. 5) Đóng kết nối sạch sẽ và lưu trace kiểm thử đã loại bỏ JWT. |
| 7 | **Dữ liệu để kiểm thử** | Trạng thái hệ thống: SQL DB chưa có bảng `NotificationSchedules`; Thao tác: Khởi động `Program.cs`. |
| 8 | **Kết quả mong đợi** | Tạo bảng `NotificationSchedules` đầy đủ 15 cột và index thành công. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: Program.cs (/health, JwtKeyValidator, EnsureCreated, DDL Bootstrap, DI Registration); NotificationDbContext.OnModelCreating. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 112. NOT-HUB-0112 — Readiness /health & Startup Bootstrap — Bootstrap DDL Relational: tự bổ sung cột `Role` mặc định `'MEMBER'` vào `dbo.NotificationRecipients` nếu bảng cũ thiếu cột `Role` [NOT-HUB-0112]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 112 |
| 2 | **ID/Mã kiểm thử** | NOT-HUB-0112 |
| 3 | **Tên kiểm thử** | Readiness /health & Startup Bootstrap — Bootstrap DDL Relational: tự bổ sung cột `Role` mặc định `'MEMBER'` vào `dbo.NotificationRecipients` nếu bảng cũ thiếu cột `Role` [NOT-HUB-0112] |
| 4 | **Mô tả kiểm thử** | Xác minh cơ chế kiểm tra sức khỏe dịch vụ `/health`, ràng buộc cấu hình khởi động và khởi tạo lược đồ SQL trong `Program.cs`: Bootstrap DDL Relational: tự bổ sung cột `Role` mặc định `'MEMBER'` vào `dbo.NotificationRecipients` nếu bảng cũ thiếu cột `Role`. |
| 5 | **Môi trường kiểm thử** | Môi trường ASP.NET Core TestServer / WebSocket QA cho SignalR Hubs (`/hub/notifications`, `/hub/contests`) và `/health` probe; cấu hình JwtBearer với `ClockSkew = TimeSpan.Zero` và hook `OnMessageReceived` cho `access_token`; kiểm soát trực tiếp cờ `NotificationWorkerStatus` (`IsReady`, `LegacyImportReady`) và kết nối SQL. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo host NotificationService test với trạng thái phụ thuộc: Bảng `NotificationRecipients` phiên bản cũ chưa có cột `Role`. 2) Thực hiện kết nối SignalR / gọi hub method / gửi HTTP probe: Khởi động `Program.cs`. 3) Ghi nhận kết quả handshake/negotiate, mã HTTP status hoặc ngoại lệ kết nối. 4) Kích hoạt phát sự kiện thử nghiệm và kiểm chứng cô lập kênh/nhóm: Kiểm tra mã HTTP status / ngoại lệ fail-fast / cấu trúc bảng và index trong SQL. 5) Đóng kết nối sạch sẽ và lưu trace kiểm thử đã loại bỏ JWT. |
| 7 | **Dữ liệu để kiểm thử** | Trạng thái hệ thống: Bảng `NotificationRecipients` phiên bản cũ chưa có cột `Role`; Thao tác: Khởi động `Program.cs`. |
| 8 | **Kết quả mong đợi** | `IF COL_LENGTH(...) IS NULL ALTER TABLE` thêm cột `Role` không làm mất dữ liệu người nhận hiện có. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: Program.cs (/health, JwtKeyValidator, EnsureCreated, DDL Bootstrap, DI Registration); NotificationDbContext.OnModelCreating. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 113. NOT-HUB-0113 — Readiness /health & Startup Bootstrap — Bootstrap DDL Idempotent: khởi động lại ứng dụng lần 2 trên DB đã có đủ bảng và index -> không lỗi trùng bảng/index [NOT-HUB-0113]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 113 |
| 2 | **ID/Mã kiểm thử** | NOT-HUB-0113 |
| 3 | **Tên kiểm thử** | Readiness /health & Startup Bootstrap — Bootstrap DDL Idempotent: khởi động lại ứng dụng lần 2 trên DB đã có đủ bảng và index -> không lỗi trùng bảng/index [NOT-HUB-0113] |
| 4 | **Mô tả kiểm thử** | Xác minh cơ chế kiểm tra sức khỏe dịch vụ `/health`, ràng buộc cấu hình khởi động và khởi tạo lược đồ SQL trong `Program.cs`: Bootstrap DDL Idempotent: khởi động lại ứng dụng lần 2 trên DB đã có đủ bảng và index -> không lỗi trùng bảng/index. |
| 5 | **Môi trường kiểm thử** | Môi trường ASP.NET Core TestServer / WebSocket QA cho SignalR Hubs (`/hub/notifications`, `/hub/contests`) và `/health` probe; cấu hình JwtBearer với `ClockSkew = TimeSpan.Zero` và hook `OnMessageReceived` cho `access_token`; kiểm soát trực tiếp cờ `NotificationWorkerStatus` (`IsReady`, `LegacyImportReady`) và kết nối SQL. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo host NotificationService test với trạng thái phụ thuộc: DB đã chạy bootstrap lần 1. 2) Thực hiện kết nối SignalR / gọi hub method / gửi HTTP probe: Khởi động lại host lần 2. 3) Ghi nhận kết quả handshake/negotiate, mã HTTP status hoặc ngoại lệ kết nối. 4) Kích hoạt phát sự kiện thử nghiệm và kiểm chứng cô lập kênh/nhóm: Kiểm tra mã HTTP status / ngoại lệ fail-fast / cấu trúc bảng và index trong SQL. 5) Đóng kết nối sạch sẽ và lưu trace kiểm thử đã loại bỏ JWT. |
| 7 | **Dữ liệu để kiểm thử** | Trạng thái hệ thống: DB đã chạy bootstrap lần 1; Thao tác: Khởi động lại host lần 2. |
| 8 | **Kết quả mong đợi** | Mọi khối `IF OBJECT_ID / COL_LENGTH IS NULL` đều bỏ qua êm ái, dữ liệu cũ giữ nguyên 100%. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: Program.cs (/health, JwtKeyValidator, EnsureCreated, DDL Bootstrap, DI Registration); NotificationDbContext.OnModelCreating. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 114. NOT-HUB-0114 — Readiness /health & Startup Bootstrap — Ràng buộc Unique Index DB: chèn trực tiếp 2 dòng trùng `Token` vào `NotificationDeviceTokens` bị SQL từ chối [NOT-HUB-0114]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 114 |
| 2 | **ID/Mã kiểm thử** | NOT-HUB-0114 |
| 3 | **Tên kiểm thử** | Readiness /health & Startup Bootstrap — Ràng buộc Unique Index DB: chèn trực tiếp 2 dòng trùng `Token` vào `NotificationDeviceTokens` bị SQL từ chối [NOT-HUB-0114] |
| 4 | **Mô tả kiểm thử** | Xác minh cơ chế kiểm tra sức khỏe dịch vụ `/health`, ràng buộc cấu hình khởi động và khởi tạo lược đồ SQL trong `Program.cs`: Ràng buộc Unique Index DB: chèn trực tiếp 2 dòng trùng `Token` vào `NotificationDeviceTokens` bị SQL từ chối. |
| 5 | **Môi trường kiểm thử** | Môi trường ASP.NET Core TestServer / WebSocket QA cho SignalR Hubs (`/hub/notifications`, `/hub/contests`) và `/health` probe; cấu hình JwtBearer với `ClockSkew = TimeSpan.Zero` và hook `OnMessageReceived` cho `access_token`; kiểm soát trực tiếp cờ `NotificationWorkerStatus` (`IsReady`, `LegacyImportReady`) và kết nối SQL. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo host NotificationService test với trạng thái phụ thuộc: DB relational đã khởi tạo. 2) Thực hiện kết nối SignalR / gọi hub method / gửi HTTP probe: Thử insert thô 2 dòng cùng `Token='dup-tok'`. 3) Ghi nhận kết quả handshake/negotiate, mã HTTP status hoặc ngoại lệ kết nối. 4) Kích hoạt phát sự kiện thử nghiệm và kiểm chứng cô lập kênh/nhóm: Kiểm tra mã HTTP status / ngoại lệ fail-fast / cấu trúc bảng và index trong SQL. 5) Đóng kết nối sạch sẽ và lưu trace kiểm thử đã loại bỏ JWT. |
| 7 | **Dữ liệu để kiểm thử** | Trạng thái hệ thống: DB relational đã khởi tạo; Thao tác: Thử insert thô 2 dòng cùng `Token='dup-tok'`. |
| 8 | **Kết quả mong đợi** | `IX_NotificationDeviceTokens_Token` chặn bản ghi trùng ở tầng cơ sở dữ liệu. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: Program.cs (/health, JwtKeyValidator, EnsureCreated, DDL Bootstrap, DI Registration); NotificationDbContext.OnModelCreating. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 115. NOT-HUB-0115 — Readiness /health & Startup Bootstrap — Ràng buộc Filtered Unique Index DB: chèn 2 dòng trùng `EventKey` khác null vào `Notifications` bị chặn, nhưng cho phép nhiều dòng `EventKey = NULL` [NOT-HUB-0115]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 115 |
| 2 | **ID/Mã kiểm thử** | NOT-HUB-0115 |
| 3 | **Tên kiểm thử** | Readiness /health & Startup Bootstrap — Ràng buộc Filtered Unique Index DB: chèn 2 dòng trùng `EventKey` khác null vào `Notifications` bị chặn, nhưng cho phép nhiều dòng `EventKey = NULL` [NOT-HUB-0115] |
| 4 | **Mô tả kiểm thử** | Xác minh cơ chế kiểm tra sức khỏe dịch vụ `/health`, ràng buộc cấu hình khởi động và khởi tạo lược đồ SQL trong `Program.cs`: Ràng buộc Filtered Unique Index DB: chèn 2 dòng trùng `EventKey` khác null vào `Notifications` bị chặn, nhưng cho phép nhiều dòng `EventKey = NULL`. |
| 5 | **Môi trường kiểm thử** | Môi trường ASP.NET Core TestServer / WebSocket QA cho SignalR Hubs (`/hub/notifications`, `/hub/contests`) và `/health` probe; cấu hình JwtBearer với `ClockSkew = TimeSpan.Zero` và hook `OnMessageReceived` cho `access_token`; kiểm soát trực tiếp cờ `NotificationWorkerStatus` (`IsReady`, `LegacyImportReady`) và kết nối SQL. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo host NotificationService test với trạng thái phụ thuộc: DB relational đã khởi tạo. 2) Thực hiện kết nối SignalR / gọi hub method / gửi HTTP probe: Insert 2 dòng `EventKey=NULL` (thành công), sau đó insert 2 dòng cùng `EventKey='k1'` (bị chặn). 3) Ghi nhận kết quả handshake/negotiate, mã HTTP status hoặc ngoại lệ kết nối. 4) Kích hoạt phát sự kiện thử nghiệm và kiểm chứng cô lập kênh/nhóm: Kiểm tra mã HTTP status / ngoại lệ fail-fast / cấu trúc bảng và index trong SQL. 5) Đóng kết nối sạch sẽ và lưu trace kiểm thử đã loại bỏ JWT. |
| 7 | **Dữ liệu để kiểm thử** | Trạng thái hệ thống: DB relational đã khởi tạo; Thao tác: Insert 2 dòng `EventKey=NULL` (thành công), sau đó insert 2 dòng cùng `EventKey='k1'` (bị chặn). |
| 8 | **Kết quả mong đợi** | Filtered index `[EventKey] IS NOT NULL` hoạt động đúng thiết kế trong `NotificationDbContext`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: Program.cs (/health, JwtKeyValidator, EnsureCreated, DDL Bootstrap, DI Registration); NotificationDbContext.OnModelCreating. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 116. NOT-HUB-0116 — Readiness /health & Startup Bootstrap — Đăng ký đủ 3 `BackgroundService` trong DI container (`RabbitMqNotificationWorker`, `SubscriptionReminderWorker`, `RecurringNotificationWorker`) [NOT-HUB-0116]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 116 |
| 2 | **ID/Mã kiểm thử** | NOT-HUB-0116 |
| 3 | **Tên kiểm thử** | Readiness /health & Startup Bootstrap — Đăng ký đủ 3 `BackgroundService` trong DI container (`RabbitMqNotificationWorker`, `SubscriptionReminderWorker`, `RecurringNotificationWorker`) [NOT-HUB-0116] |
| 4 | **Mô tả kiểm thử** | Xác minh cơ chế kiểm tra sức khỏe dịch vụ `/health`, ràng buộc cấu hình khởi động và khởi tạo lược đồ SQL trong `Program.cs`: Đăng ký đủ 3 `BackgroundService` trong DI container (`RabbitMqNotificationWorker`, `SubscriptionReminderWorker`, `RecurringNotificationWorker`). |
| 5 | **Môi trường kiểm thử** | Môi trường ASP.NET Core TestServer / WebSocket QA cho SignalR Hubs (`/hub/notifications`, `/hub/contests`) và `/health` probe; cấu hình JwtBearer với `ClockSkew = TimeSpan.Zero` và hook `OnMessageReceived` cho `access_token`; kiểm soát trực tiếp cờ `NotificationWorkerStatus` (`IsReady`, `LegacyImportReady`) và kết nối SQL. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo host NotificationService test với trạng thái phụ thuộc: Build `WebApplication`. 2) Thực hiện kết nối SignalR / gọi hub method / gửi HTTP probe: Truy vấn `IEnumerable<IHostedService>` từ `app.Services`. 3) Ghi nhận kết quả handshake/negotiate, mã HTTP status hoặc ngoại lệ kết nối. 4) Kích hoạt phát sự kiện thử nghiệm và kiểm chứng cô lập kênh/nhóm: Kiểm tra mã HTTP status / ngoại lệ fail-fast / cấu trúc bảng và index trong SQL. 5) Đóng kết nối sạch sẽ và lưu trace kiểm thử đã loại bỏ JWT. |
| 7 | **Dữ liệu để kiểm thử** | Trạng thái hệ thống: Build `WebApplication`; Thao tác: Truy vấn `IEnumerable<IHostedService>` từ `app.Services`. |
| 8 | **Kết quả mong đợi** | Có mặt đầy đủ cả 3 worker chạy nền. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: Program.cs (/health, JwtKeyValidator, EnsureCreated, DDL Bootstrap, DI Registration); NotificationDbContext.OnModelCreating. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 117. NOT-HUB-0117 — Readiness /health & Startup Bootstrap — Đăng ký `NotificationWorkerStatus`, `IEmailDispatcher`, `IFirebaseMessagingTransport`, `IFirebasePushDispatcher` là Singleton và `NotificationApplicationService`, `NotificationEventProcessor` là Scoped [NOT-HUB-0117]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 117 |
| 2 | **ID/Mã kiểm thử** | NOT-HUB-0117 |
| 3 | **Tên kiểm thử** | Readiness /health & Startup Bootstrap — Đăng ký `NotificationWorkerStatus`, `IEmailDispatcher`, `IFirebaseMessagingTransport`, `IFirebasePushDispatcher` là Singleton và `NotificationApplicationService`, `NotificationEventProcessor` là Scoped [NOT-HUB-0117] |
| 4 | **Mô tả kiểm thử** | Xác minh cơ chế kiểm tra sức khỏe dịch vụ `/health`, ràng buộc cấu hình khởi động và khởi tạo lược đồ SQL trong `Program.cs`: Đăng ký `NotificationWorkerStatus`, `IEmailDispatcher`, `IFirebaseMessagingTransport`, `IFirebasePushDispatcher` là Singleton và `NotificationApplicationService`, `NotificationEventProcessor` là Scoped. |
| 5 | **Môi trường kiểm thử** | Môi trường ASP.NET Core TestServer / WebSocket QA cho SignalR Hubs (`/hub/notifications`, `/hub/contests`) và `/health` probe; cấu hình JwtBearer với `ClockSkew = TimeSpan.Zero` và hook `OnMessageReceived` cho `access_token`; kiểm soát trực tiếp cờ `NotificationWorkerStatus` (`IsReady`, `LegacyImportReady`) và kết nối SQL. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo host NotificationService test với trạng thái phụ thuộc: Kiểm tra `IServiceCollection` descriptors. 2) Thực hiện kết nối SignalR / gọi hub method / gửi HTTP probe: Đối chiếu vòng đời dịch vụ DI. 3) Ghi nhận kết quả handshake/negotiate, mã HTTP status hoặc ngoại lệ kết nối. 4) Kích hoạt phát sự kiện thử nghiệm và kiểm chứng cô lập kênh/nhóm: Kiểm tra mã HTTP status / ngoại lệ fail-fast / cấu trúc bảng và index trong SQL. 5) Đóng kết nối sạch sẽ và lưu trace kiểm thử đã loại bỏ JWT. |
| 7 | **Dữ liệu để kiểm thử** | Trạng thái hệ thống: Kiểm tra `IServiceCollection` descriptors; Thao tác: Đối chiếu vòng đời dịch vụ DI. |
| 8 | **Kết quả mong đợi** | Không có lỗi Captive Dependency (Singleton không giữ trực tiếp Scoped `NotificationDbContext`, mà tạo scope qua `IServiceScopeFactory`). |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: Program.cs (/health, JwtKeyValidator, EnsureCreated, DDL Bootstrap, DI Registration); NotificationDbContext.OnModelCreating. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 118. NOT-HUB-0118 — Readiness /health & Startup Bootstrap — Kiểm tra độ bền probe `/health` dưới tải tuần tự & song song kịch bản #1 [NOT-HUB-0118]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 118 |
| 2 | **ID/Mã kiểm thử** | NOT-HUB-0118 |
| 3 | **Tên kiểm thử** | Readiness /health & Startup Bootstrap — Kiểm tra độ bền probe `/health` dưới tải tuần tự & song song kịch bản #1 [NOT-HUB-0118] |
| 4 | **Mô tả kiểm thử** | Xác minh cơ chế kiểm tra sức khỏe dịch vụ `/health`, ràng buộc cấu hình khởi động và khởi tạo lược đồ SQL trong `Program.cs`: Kiểm tra độ bền probe `/health` dưới tải tuần tự & song song kịch bản #1. |
| 5 | **Môi trường kiểm thử** | Môi trường ASP.NET Core TestServer / WebSocket QA cho SignalR Hubs (`/hub/notifications`, `/hub/contests`) và `/health` probe; cấu hình JwtBearer với `ClockSkew = TimeSpan.Zero` và hook `OnMessageReceived` cho `access_token`; kiểm soát trực tiếp cờ `NotificationWorkerStatus` (`IsReady`, `LegacyImportReady`) và kết nối SQL. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo host NotificationService test với trạng thái phụ thuộc: IsReady=true, LegacyImportReady=true, SQL=true. 2) Thực hiện kết nối SignalR / gọi hub method / gửi HTTP probe: Gửi đồng thời 3 request `GET /health` từ bộ cân bằng tải / Gateway probe. 3) Ghi nhận kết quả handshake/negotiate, mã HTTP status hoặc ngoại lệ kết nối. 4) Kích hoạt phát sự kiện thử nghiệm và kiểm chứng cô lập kênh/nhóm: Kiểm tra mã HTTP status / ngoại lệ fail-fast / cấu trúc bảng và index trong SQL. 5) Đóng kết nối sạch sẽ và lưu trace kiểm thử đã loại bỏ JWT. |
| 7 | **Dữ liệu để kiểm thử** | Trạng thái hệ thống: IsReady=true, LegacyImportReady=true, SQL=true; Thao tác: Gửi đồng thời 3 request `GET /health` từ bộ cân bằng tải / Gateway probe. |
| 8 | **Kết quả mong đợi** | Tất cả `3` request phản hồi nhất quán mã HTTP `200` không gây nghẽn thread pool hay rò rỉ DbContext. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: Program.cs (/health, JwtKeyValidator, EnsureCreated, DDL Bootstrap, DI Registration); NotificationDbContext.OnModelCreating. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 119. NOT-HUB-0119 — Readiness /health & Startup Bootstrap — Kiểm tra độ bền probe `/health` dưới tải tuần tự & song song kịch bản #2 [NOT-HUB-0119]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 119 |
| 2 | **ID/Mã kiểm thử** | NOT-HUB-0119 |
| 3 | **Tên kiểm thử** | Readiness /health & Startup Bootstrap — Kiểm tra độ bền probe `/health` dưới tải tuần tự & song song kịch bản #2 [NOT-HUB-0119] |
| 4 | **Mô tả kiểm thử** | Xác minh cơ chế kiểm tra sức khỏe dịch vụ `/health`, ràng buộc cấu hình khởi động và khởi tạo lược đồ SQL trong `Program.cs`: Kiểm tra độ bền probe `/health` dưới tải tuần tự & song song kịch bản #2. |
| 5 | **Môi trường kiểm thử** | Môi trường ASP.NET Core TestServer / WebSocket QA cho SignalR Hubs (`/hub/notifications`, `/hub/contests`) và `/health` probe; cấu hình JwtBearer với `ClockSkew = TimeSpan.Zero` và hook `OnMessageReceived` cho `access_token`; kiểm soát trực tiếp cờ `NotificationWorkerStatus` (`IsReady`, `LegacyImportReady`) và kết nối SQL. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo host NotificationService test với trạng thái phụ thuộc: IsReady=false, LegacyImportReady=true, SQL=true. 2) Thực hiện kết nối SignalR / gọi hub method / gửi HTTP probe: Gửi đồng thời 4 request `GET /health` từ bộ cân bằng tải / Gateway probe. 3) Ghi nhận kết quả handshake/negotiate, mã HTTP status hoặc ngoại lệ kết nối. 4) Kích hoạt phát sự kiện thử nghiệm và kiểm chứng cô lập kênh/nhóm: Kiểm tra mã HTTP status / ngoại lệ fail-fast / cấu trúc bảng và index trong SQL. 5) Đóng kết nối sạch sẽ và lưu trace kiểm thử đã loại bỏ JWT. |
| 7 | **Dữ liệu để kiểm thử** | Trạng thái hệ thống: IsReady=false, LegacyImportReady=true, SQL=true; Thao tác: Gửi đồng thời 4 request `GET /health` từ bộ cân bằng tải / Gateway probe. |
| 8 | **Kết quả mong đợi** | Tất cả `4` request phản hồi nhất quán mã HTTP `503` không gây nghẽn thread pool hay rò rỉ DbContext. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: Program.cs (/health, JwtKeyValidator, EnsureCreated, DDL Bootstrap, DI Registration); NotificationDbContext.OnModelCreating. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 120. NOT-HUB-0120 — Readiness /health & Startup Bootstrap — Kiểm tra độ bền probe `/health` dưới tải tuần tự & song song kịch bản #3 [NOT-HUB-0120]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 120 |
| 2 | **ID/Mã kiểm thử** | NOT-HUB-0120 |
| 3 | **Tên kiểm thử** | Readiness /health & Startup Bootstrap — Kiểm tra độ bền probe `/health` dưới tải tuần tự & song song kịch bản #3 [NOT-HUB-0120] |
| 4 | **Mô tả kiểm thử** | Xác minh cơ chế kiểm tra sức khỏe dịch vụ `/health`, ràng buộc cấu hình khởi động và khởi tạo lược đồ SQL trong `Program.cs`: Kiểm tra độ bền probe `/health` dưới tải tuần tự & song song kịch bản #3. |
| 5 | **Môi trường kiểm thử** | Môi trường ASP.NET Core TestServer / WebSocket QA cho SignalR Hubs (`/hub/notifications`, `/hub/contests`) và `/health` probe; cấu hình JwtBearer với `ClockSkew = TimeSpan.Zero` và hook `OnMessageReceived` cho `access_token`; kiểm soát trực tiếp cờ `NotificationWorkerStatus` (`IsReady`, `LegacyImportReady`) và kết nối SQL. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo host NotificationService test với trạng thái phụ thuộc: IsReady=true, LegacyImportReady=true, SQL=true. 2) Thực hiện kết nối SignalR / gọi hub method / gửi HTTP probe: Gửi đồng thời 5 request `GET /health` từ bộ cân bằng tải / Gateway probe. 3) Ghi nhận kết quả handshake/negotiate, mã HTTP status hoặc ngoại lệ kết nối. 4) Kích hoạt phát sự kiện thử nghiệm và kiểm chứng cô lập kênh/nhóm: Kiểm tra mã HTTP status / ngoại lệ fail-fast / cấu trúc bảng và index trong SQL. 5) Đóng kết nối sạch sẽ và lưu trace kiểm thử đã loại bỏ JWT. |
| 7 | **Dữ liệu để kiểm thử** | Trạng thái hệ thống: IsReady=true, LegacyImportReady=true, SQL=true; Thao tác: Gửi đồng thời 5 request `GET /health` từ bộ cân bằng tải / Gateway probe. |
| 8 | **Kết quả mong đợi** | Tất cả `5` request phản hồi nhất quán mã HTTP `200` không gây nghẽn thread pool hay rò rỉ DbContext. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: Program.cs (/health, JwtKeyValidator, EnsureCreated, DDL Bootstrap, DI Registration); NotificationDbContext.OnModelCreating. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 121. NOT-HUB-0121 — Readiness /health & Startup Bootstrap — Kiểm tra độ bền probe `/health` dưới tải tuần tự & song song kịch bản #4 [NOT-HUB-0121]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 121 |
| 2 | **ID/Mã kiểm thử** | NOT-HUB-0121 |
| 3 | **Tên kiểm thử** | Readiness /health & Startup Bootstrap — Kiểm tra độ bền probe `/health` dưới tải tuần tự & song song kịch bản #4 [NOT-HUB-0121] |
| 4 | **Mô tả kiểm thử** | Xác minh cơ chế kiểm tra sức khỏe dịch vụ `/health`, ràng buộc cấu hình khởi động và khởi tạo lược đồ SQL trong `Program.cs`: Kiểm tra độ bền probe `/health` dưới tải tuần tự & song song kịch bản #4. |
| 5 | **Môi trường kiểm thử** | Môi trường ASP.NET Core TestServer / WebSocket QA cho SignalR Hubs (`/hub/notifications`, `/hub/contests`) và `/health` probe; cấu hình JwtBearer với `ClockSkew = TimeSpan.Zero` và hook `OnMessageReceived` cho `access_token`; kiểm soát trực tiếp cờ `NotificationWorkerStatus` (`IsReady`, `LegacyImportReady`) và kết nối SQL. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo host NotificationService test với trạng thái phụ thuộc: IsReady=false, LegacyImportReady=true, SQL=true. 2) Thực hiện kết nối SignalR / gọi hub method / gửi HTTP probe: Gửi đồng thời 6 request `GET /health` từ bộ cân bằng tải / Gateway probe. 3) Ghi nhận kết quả handshake/negotiate, mã HTTP status hoặc ngoại lệ kết nối. 4) Kích hoạt phát sự kiện thử nghiệm và kiểm chứng cô lập kênh/nhóm: Kiểm tra mã HTTP status / ngoại lệ fail-fast / cấu trúc bảng và index trong SQL. 5) Đóng kết nối sạch sẽ và lưu trace kiểm thử đã loại bỏ JWT. |
| 7 | **Dữ liệu để kiểm thử** | Trạng thái hệ thống: IsReady=false, LegacyImportReady=true, SQL=true; Thao tác: Gửi đồng thời 6 request `GET /health` từ bộ cân bằng tải / Gateway probe. |
| 8 | **Kết quả mong đợi** | Tất cả `6` request phản hồi nhất quán mã HTTP `503` không gây nghẽn thread pool hay rò rỉ DbContext. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: Program.cs (/health, JwtKeyValidator, EnsureCreated, DDL Bootstrap, DI Registration); NotificationDbContext.OnModelCreating. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 122. NOT-HUB-0122 — Readiness /health & Startup Bootstrap — Kiểm tra độ bền probe `/health` dưới tải tuần tự & song song kịch bản #5 [NOT-HUB-0122]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 122 |
| 2 | **ID/Mã kiểm thử** | NOT-HUB-0122 |
| 3 | **Tên kiểm thử** | Readiness /health & Startup Bootstrap — Kiểm tra độ bền probe `/health` dưới tải tuần tự & song song kịch bản #5 [NOT-HUB-0122] |
| 4 | **Mô tả kiểm thử** | Xác minh cơ chế kiểm tra sức khỏe dịch vụ `/health`, ràng buộc cấu hình khởi động và khởi tạo lược đồ SQL trong `Program.cs`: Kiểm tra độ bền probe `/health` dưới tải tuần tự & song song kịch bản #5. |
| 5 | **Môi trường kiểm thử** | Môi trường ASP.NET Core TestServer / WebSocket QA cho SignalR Hubs (`/hub/notifications`, `/hub/contests`) và `/health` probe; cấu hình JwtBearer với `ClockSkew = TimeSpan.Zero` và hook `OnMessageReceived` cho `access_token`; kiểm soát trực tiếp cờ `NotificationWorkerStatus` (`IsReady`, `LegacyImportReady`) và kết nối SQL. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo host NotificationService test với trạng thái phụ thuộc: IsReady=true, LegacyImportReady=true, SQL=true. 2) Thực hiện kết nối SignalR / gọi hub method / gửi HTTP probe: Gửi đồng thời 7 request `GET /health` từ bộ cân bằng tải / Gateway probe. 3) Ghi nhận kết quả handshake/negotiate, mã HTTP status hoặc ngoại lệ kết nối. 4) Kích hoạt phát sự kiện thử nghiệm và kiểm chứng cô lập kênh/nhóm: Kiểm tra mã HTTP status / ngoại lệ fail-fast / cấu trúc bảng và index trong SQL. 5) Đóng kết nối sạch sẽ và lưu trace kiểm thử đã loại bỏ JWT. |
| 7 | **Dữ liệu để kiểm thử** | Trạng thái hệ thống: IsReady=true, LegacyImportReady=true, SQL=true; Thao tác: Gửi đồng thời 7 request `GET /health` từ bộ cân bằng tải / Gateway probe. |
| 8 | **Kết quả mong đợi** | Tất cả `7` request phản hồi nhất quán mã HTTP `200` không gây nghẽn thread pool hay rò rỉ DbContext. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: Program.cs (/health, JwtKeyValidator, EnsureCreated, DDL Bootstrap, DI Registration); NotificationDbContext.OnModelCreating. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 123. NOT-HUB-0123 — Readiness /health & Startup Bootstrap — Kiểm tra độ bền probe `/health` dưới tải tuần tự & song song kịch bản #6 [NOT-HUB-0123]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 123 |
| 2 | **ID/Mã kiểm thử** | NOT-HUB-0123 |
| 3 | **Tên kiểm thử** | Readiness /health & Startup Bootstrap — Kiểm tra độ bền probe `/health` dưới tải tuần tự & song song kịch bản #6 [NOT-HUB-0123] |
| 4 | **Mô tả kiểm thử** | Xác minh cơ chế kiểm tra sức khỏe dịch vụ `/health`, ràng buộc cấu hình khởi động và khởi tạo lược đồ SQL trong `Program.cs`: Kiểm tra độ bền probe `/health` dưới tải tuần tự & song song kịch bản #6. |
| 5 | **Môi trường kiểm thử** | Môi trường ASP.NET Core TestServer / WebSocket QA cho SignalR Hubs (`/hub/notifications`, `/hub/contests`) và `/health` probe; cấu hình JwtBearer với `ClockSkew = TimeSpan.Zero` và hook `OnMessageReceived` cho `access_token`; kiểm soát trực tiếp cờ `NotificationWorkerStatus` (`IsReady`, `LegacyImportReady`) và kết nối SQL. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo host NotificationService test với trạng thái phụ thuộc: IsReady=false, LegacyImportReady=true, SQL=true. 2) Thực hiện kết nối SignalR / gọi hub method / gửi HTTP probe: Gửi đồng thời 8 request `GET /health` từ bộ cân bằng tải / Gateway probe. 3) Ghi nhận kết quả handshake/negotiate, mã HTTP status hoặc ngoại lệ kết nối. 4) Kích hoạt phát sự kiện thử nghiệm và kiểm chứng cô lập kênh/nhóm: Kiểm tra mã HTTP status / ngoại lệ fail-fast / cấu trúc bảng và index trong SQL. 5) Đóng kết nối sạch sẽ và lưu trace kiểm thử đã loại bỏ JWT. |
| 7 | **Dữ liệu để kiểm thử** | Trạng thái hệ thống: IsReady=false, LegacyImportReady=true, SQL=true; Thao tác: Gửi đồng thời 8 request `GET /health` từ bộ cân bằng tải / Gateway probe. |
| 8 | **Kết quả mong đợi** | Tất cả `8` request phản hồi nhất quán mã HTTP `503` không gây nghẽn thread pool hay rò rỉ DbContext. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: Program.cs (/health, JwtKeyValidator, EnsureCreated, DDL Bootstrap, DI Registration); NotificationDbContext.OnModelCreating. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 124. NOT-HUB-0124 — Readiness /health & Startup Bootstrap — Kiểm tra độ bền probe `/health` dưới tải tuần tự & song song kịch bản #7 [NOT-HUB-0124]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 124 |
| 2 | **ID/Mã kiểm thử** | NOT-HUB-0124 |
| 3 | **Tên kiểm thử** | Readiness /health & Startup Bootstrap — Kiểm tra độ bền probe `/health` dưới tải tuần tự & song song kịch bản #7 [NOT-HUB-0124] |
| 4 | **Mô tả kiểm thử** | Xác minh cơ chế kiểm tra sức khỏe dịch vụ `/health`, ràng buộc cấu hình khởi động và khởi tạo lược đồ SQL trong `Program.cs`: Kiểm tra độ bền probe `/health` dưới tải tuần tự & song song kịch bản #7. |
| 5 | **Môi trường kiểm thử** | Môi trường ASP.NET Core TestServer / WebSocket QA cho SignalR Hubs (`/hub/notifications`, `/hub/contests`) và `/health` probe; cấu hình JwtBearer với `ClockSkew = TimeSpan.Zero` và hook `OnMessageReceived` cho `access_token`; kiểm soát trực tiếp cờ `NotificationWorkerStatus` (`IsReady`, `LegacyImportReady`) và kết nối SQL. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo host NotificationService test với trạng thái phụ thuộc: IsReady=true, LegacyImportReady=true, SQL=true. 2) Thực hiện kết nối SignalR / gọi hub method / gửi HTTP probe: Gửi đồng thời 9 request `GET /health` từ bộ cân bằng tải / Gateway probe. 3) Ghi nhận kết quả handshake/negotiate, mã HTTP status hoặc ngoại lệ kết nối. 4) Kích hoạt phát sự kiện thử nghiệm và kiểm chứng cô lập kênh/nhóm: Kiểm tra mã HTTP status / ngoại lệ fail-fast / cấu trúc bảng và index trong SQL. 5) Đóng kết nối sạch sẽ và lưu trace kiểm thử đã loại bỏ JWT. |
| 7 | **Dữ liệu để kiểm thử** | Trạng thái hệ thống: IsReady=true, LegacyImportReady=true, SQL=true; Thao tác: Gửi đồng thời 9 request `GET /health` từ bộ cân bằng tải / Gateway probe. |
| 8 | **Kết quả mong đợi** | Tất cả `9` request phản hồi nhất quán mã HTTP `200` không gây nghẽn thread pool hay rò rỉ DbContext. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: Program.cs (/health, JwtKeyValidator, EnsureCreated, DDL Bootstrap, DI Registration); NotificationDbContext.OnModelCreating. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 125. NOT-HUB-0125 — Readiness /health & Startup Bootstrap — Kiểm tra độ bền probe `/health` dưới tải tuần tự & song song kịch bản #8 [NOT-HUB-0125]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 125 |
| 2 | **ID/Mã kiểm thử** | NOT-HUB-0125 |
| 3 | **Tên kiểm thử** | Readiness /health & Startup Bootstrap — Kiểm tra độ bền probe `/health` dưới tải tuần tự & song song kịch bản #8 [NOT-HUB-0125] |
| 4 | **Mô tả kiểm thử** | Xác minh cơ chế kiểm tra sức khỏe dịch vụ `/health`, ràng buộc cấu hình khởi động và khởi tạo lược đồ SQL trong `Program.cs`: Kiểm tra độ bền probe `/health` dưới tải tuần tự & song song kịch bản #8. |
| 5 | **Môi trường kiểm thử** | Môi trường ASP.NET Core TestServer / WebSocket QA cho SignalR Hubs (`/hub/notifications`, `/hub/contests`) và `/health` probe; cấu hình JwtBearer với `ClockSkew = TimeSpan.Zero` và hook `OnMessageReceived` cho `access_token`; kiểm soát trực tiếp cờ `NotificationWorkerStatus` (`IsReady`, `LegacyImportReady`) và kết nối SQL. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo host NotificationService test với trạng thái phụ thuộc: IsReady=false, LegacyImportReady=true, SQL=true. 2) Thực hiện kết nối SignalR / gọi hub method / gửi HTTP probe: Gửi đồng thời 10 request `GET /health` từ bộ cân bằng tải / Gateway probe. 3) Ghi nhận kết quả handshake/negotiate, mã HTTP status hoặc ngoại lệ kết nối. 4) Kích hoạt phát sự kiện thử nghiệm và kiểm chứng cô lập kênh/nhóm: Kiểm tra mã HTTP status / ngoại lệ fail-fast / cấu trúc bảng và index trong SQL. 5) Đóng kết nối sạch sẽ và lưu trace kiểm thử đã loại bỏ JWT. |
| 7 | **Dữ liệu để kiểm thử** | Trạng thái hệ thống: IsReady=false, LegacyImportReady=true, SQL=true; Thao tác: Gửi đồng thời 10 request `GET /health` từ bộ cân bằng tải / Gateway probe. |
| 8 | **Kết quả mong đợi** | Tất cả `10` request phản hồi nhất quán mã HTTP `503` không gây nghẽn thread pool hay rò rỉ DbContext. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: Program.cs (/health, JwtKeyValidator, EnsureCreated, DDL Bootstrap, DI Registration); NotificationDbContext.OnModelCreating. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 126. NOT-HUB-0126 — Readiness /health & Startup Bootstrap — Kiểm tra độ bền probe `/health` dưới tải tuần tự & song song kịch bản #9 [NOT-HUB-0126]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 126 |
| 2 | **ID/Mã kiểm thử** | NOT-HUB-0126 |
| 3 | **Tên kiểm thử** | Readiness /health & Startup Bootstrap — Kiểm tra độ bền probe `/health` dưới tải tuần tự & song song kịch bản #9 [NOT-HUB-0126] |
| 4 | **Mô tả kiểm thử** | Xác minh cơ chế kiểm tra sức khỏe dịch vụ `/health`, ràng buộc cấu hình khởi động và khởi tạo lược đồ SQL trong `Program.cs`: Kiểm tra độ bền probe `/health` dưới tải tuần tự & song song kịch bản #9. |
| 5 | **Môi trường kiểm thử** | Môi trường ASP.NET Core TestServer / WebSocket QA cho SignalR Hubs (`/hub/notifications`, `/hub/contests`) và `/health` probe; cấu hình JwtBearer với `ClockSkew = TimeSpan.Zero` và hook `OnMessageReceived` cho `access_token`; kiểm soát trực tiếp cờ `NotificationWorkerStatus` (`IsReady`, `LegacyImportReady`) và kết nối SQL. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo host NotificationService test với trạng thái phụ thuộc: IsReady=true, LegacyImportReady=true, SQL=true. 2) Thực hiện kết nối SignalR / gọi hub method / gửi HTTP probe: Gửi đồng thời 11 request `GET /health` từ bộ cân bằng tải / Gateway probe. 3) Ghi nhận kết quả handshake/negotiate, mã HTTP status hoặc ngoại lệ kết nối. 4) Kích hoạt phát sự kiện thử nghiệm và kiểm chứng cô lập kênh/nhóm: Kiểm tra mã HTTP status / ngoại lệ fail-fast / cấu trúc bảng và index trong SQL. 5) Đóng kết nối sạch sẽ và lưu trace kiểm thử đã loại bỏ JWT. |
| 7 | **Dữ liệu để kiểm thử** | Trạng thái hệ thống: IsReady=true, LegacyImportReady=true, SQL=true; Thao tác: Gửi đồng thời 11 request `GET /health` từ bộ cân bằng tải / Gateway probe. |
| 8 | **Kết quả mong đợi** | Tất cả `11` request phản hồi nhất quán mã HTTP `200` không gây nghẽn thread pool hay rò rỉ DbContext. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: Program.cs (/health, JwtKeyValidator, EnsureCreated, DDL Bootstrap, DI Registration); NotificationDbContext.OnModelCreating. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 127. NOT-HUB-0127 — Readiness /health & Startup Bootstrap — Kiểm tra độ bền probe `/health` dưới tải tuần tự & song song kịch bản #10 [NOT-HUB-0127]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 127 |
| 2 | **ID/Mã kiểm thử** | NOT-HUB-0127 |
| 3 | **Tên kiểm thử** | Readiness /health & Startup Bootstrap — Kiểm tra độ bền probe `/health` dưới tải tuần tự & song song kịch bản #10 [NOT-HUB-0127] |
| 4 | **Mô tả kiểm thử** | Xác minh cơ chế kiểm tra sức khỏe dịch vụ `/health`, ràng buộc cấu hình khởi động và khởi tạo lược đồ SQL trong `Program.cs`: Kiểm tra độ bền probe `/health` dưới tải tuần tự & song song kịch bản #10. |
| 5 | **Môi trường kiểm thử** | Môi trường ASP.NET Core TestServer / WebSocket QA cho SignalR Hubs (`/hub/notifications`, `/hub/contests`) và `/health` probe; cấu hình JwtBearer với `ClockSkew = TimeSpan.Zero` và hook `OnMessageReceived` cho `access_token`; kiểm soát trực tiếp cờ `NotificationWorkerStatus` (`IsReady`, `LegacyImportReady`) và kết nối SQL. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo host NotificationService test với trạng thái phụ thuộc: IsReady=false, LegacyImportReady=true, SQL=true. 2) Thực hiện kết nối SignalR / gọi hub method / gửi HTTP probe: Gửi đồng thời 12 request `GET /health` từ bộ cân bằng tải / Gateway probe. 3) Ghi nhận kết quả handshake/negotiate, mã HTTP status hoặc ngoại lệ kết nối. 4) Kích hoạt phát sự kiện thử nghiệm và kiểm chứng cô lập kênh/nhóm: Kiểm tra mã HTTP status / ngoại lệ fail-fast / cấu trúc bảng và index trong SQL. 5) Đóng kết nối sạch sẽ và lưu trace kiểm thử đã loại bỏ JWT. |
| 7 | **Dữ liệu để kiểm thử** | Trạng thái hệ thống: IsReady=false, LegacyImportReady=true, SQL=true; Thao tác: Gửi đồng thời 12 request `GET /health` từ bộ cân bằng tải / Gateway probe. |
| 8 | **Kết quả mong đợi** | Tất cả `12` request phản hồi nhất quán mã HTTP `503` không gây nghẽn thread pool hay rò rỉ DbContext. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: Program.cs (/health, JwtKeyValidator, EnsureCreated, DDL Bootstrap, DI Registration); NotificationDbContext.OnModelCreating. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 128. NOT-HUB-0128 — Readiness /health & Startup Bootstrap — Kiểm tra độ bền probe `/health` dưới tải tuần tự & song song kịch bản #11 [NOT-HUB-0128]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 128 |
| 2 | **ID/Mã kiểm thử** | NOT-HUB-0128 |
| 3 | **Tên kiểm thử** | Readiness /health & Startup Bootstrap — Kiểm tra độ bền probe `/health` dưới tải tuần tự & song song kịch bản #11 [NOT-HUB-0128] |
| 4 | **Mô tả kiểm thử** | Xác minh cơ chế kiểm tra sức khỏe dịch vụ `/health`, ràng buộc cấu hình khởi động và khởi tạo lược đồ SQL trong `Program.cs`: Kiểm tra độ bền probe `/health` dưới tải tuần tự & song song kịch bản #11. |
| 5 | **Môi trường kiểm thử** | Môi trường ASP.NET Core TestServer / WebSocket QA cho SignalR Hubs (`/hub/notifications`, `/hub/contests`) và `/health` probe; cấu hình JwtBearer với `ClockSkew = TimeSpan.Zero` và hook `OnMessageReceived` cho `access_token`; kiểm soát trực tiếp cờ `NotificationWorkerStatus` (`IsReady`, `LegacyImportReady`) và kết nối SQL. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo host NotificationService test với trạng thái phụ thuộc: IsReady=true, LegacyImportReady=true, SQL=true. 2) Thực hiện kết nối SignalR / gọi hub method / gửi HTTP probe: Gửi đồng thời 13 request `GET /health` từ bộ cân bằng tải / Gateway probe. 3) Ghi nhận kết quả handshake/negotiate, mã HTTP status hoặc ngoại lệ kết nối. 4) Kích hoạt phát sự kiện thử nghiệm và kiểm chứng cô lập kênh/nhóm: Kiểm tra mã HTTP status / ngoại lệ fail-fast / cấu trúc bảng và index trong SQL. 5) Đóng kết nối sạch sẽ và lưu trace kiểm thử đã loại bỏ JWT. |
| 7 | **Dữ liệu để kiểm thử** | Trạng thái hệ thống: IsReady=true, LegacyImportReady=true, SQL=true; Thao tác: Gửi đồng thời 13 request `GET /health` từ bộ cân bằng tải / Gateway probe. |
| 8 | **Kết quả mong đợi** | Tất cả `13` request phản hồi nhất quán mã HTTP `200` không gây nghẽn thread pool hay rò rỉ DbContext. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: Program.cs (/health, JwtKeyValidator, EnsureCreated, DDL Bootstrap, DI Registration); NotificationDbContext.OnModelCreating. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 129. NOT-HUB-0129 — Readiness /health & Startup Bootstrap — Kiểm tra độ bền probe `/health` dưới tải tuần tự & song song kịch bản #12 [NOT-HUB-0129]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 129 |
| 2 | **ID/Mã kiểm thử** | NOT-HUB-0129 |
| 3 | **Tên kiểm thử** | Readiness /health & Startup Bootstrap — Kiểm tra độ bền probe `/health` dưới tải tuần tự & song song kịch bản #12 [NOT-HUB-0129] |
| 4 | **Mô tả kiểm thử** | Xác minh cơ chế kiểm tra sức khỏe dịch vụ `/health`, ràng buộc cấu hình khởi động và khởi tạo lược đồ SQL trong `Program.cs`: Kiểm tra độ bền probe `/health` dưới tải tuần tự & song song kịch bản #12. |
| 5 | **Môi trường kiểm thử** | Môi trường ASP.NET Core TestServer / WebSocket QA cho SignalR Hubs (`/hub/notifications`, `/hub/contests`) và `/health` probe; cấu hình JwtBearer với `ClockSkew = TimeSpan.Zero` và hook `OnMessageReceived` cho `access_token`; kiểm soát trực tiếp cờ `NotificationWorkerStatus` (`IsReady`, `LegacyImportReady`) và kết nối SQL. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo host NotificationService test với trạng thái phụ thuộc: IsReady=false, LegacyImportReady=true, SQL=true. 2) Thực hiện kết nối SignalR / gọi hub method / gửi HTTP probe: Gửi đồng thời 14 request `GET /health` từ bộ cân bằng tải / Gateway probe. 3) Ghi nhận kết quả handshake/negotiate, mã HTTP status hoặc ngoại lệ kết nối. 4) Kích hoạt phát sự kiện thử nghiệm và kiểm chứng cô lập kênh/nhóm: Kiểm tra mã HTTP status / ngoại lệ fail-fast / cấu trúc bảng và index trong SQL. 5) Đóng kết nối sạch sẽ và lưu trace kiểm thử đã loại bỏ JWT. |
| 7 | **Dữ liệu để kiểm thử** | Trạng thái hệ thống: IsReady=false, LegacyImportReady=true, SQL=true; Thao tác: Gửi đồng thời 14 request `GET /health` từ bộ cân bằng tải / Gateway probe. |
| 8 | **Kết quả mong đợi** | Tất cả `14` request phản hồi nhất quán mã HTTP `503` không gây nghẽn thread pool hay rò rỉ DbContext. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: Program.cs (/health, JwtKeyValidator, EnsureCreated, DDL Bootstrap, DI Registration); NotificationDbContext.OnModelCreating. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 130. NOT-HUB-0130 — Readiness /health & Startup Bootstrap — Kiểm tra độ bền probe `/health` dưới tải tuần tự & song song kịch bản #13 [NOT-HUB-0130]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 130 |
| 2 | **ID/Mã kiểm thử** | NOT-HUB-0130 |
| 3 | **Tên kiểm thử** | Readiness /health & Startup Bootstrap — Kiểm tra độ bền probe `/health` dưới tải tuần tự & song song kịch bản #13 [NOT-HUB-0130] |
| 4 | **Mô tả kiểm thử** | Xác minh cơ chế kiểm tra sức khỏe dịch vụ `/health`, ràng buộc cấu hình khởi động và khởi tạo lược đồ SQL trong `Program.cs`: Kiểm tra độ bền probe `/health` dưới tải tuần tự & song song kịch bản #13. |
| 5 | **Môi trường kiểm thử** | Môi trường ASP.NET Core TestServer / WebSocket QA cho SignalR Hubs (`/hub/notifications`, `/hub/contests`) và `/health` probe; cấu hình JwtBearer với `ClockSkew = TimeSpan.Zero` và hook `OnMessageReceived` cho `access_token`; kiểm soát trực tiếp cờ `NotificationWorkerStatus` (`IsReady`, `LegacyImportReady`) và kết nối SQL. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo host NotificationService test với trạng thái phụ thuộc: IsReady=true, LegacyImportReady=true, SQL=true. 2) Thực hiện kết nối SignalR / gọi hub method / gửi HTTP probe: Gửi đồng thời 15 request `GET /health` từ bộ cân bằng tải / Gateway probe. 3) Ghi nhận kết quả handshake/negotiate, mã HTTP status hoặc ngoại lệ kết nối. 4) Kích hoạt phát sự kiện thử nghiệm và kiểm chứng cô lập kênh/nhóm: Kiểm tra mã HTTP status / ngoại lệ fail-fast / cấu trúc bảng và index trong SQL. 5) Đóng kết nối sạch sẽ và lưu trace kiểm thử đã loại bỏ JWT. |
| 7 | **Dữ liệu để kiểm thử** | Trạng thái hệ thống: IsReady=true, LegacyImportReady=true, SQL=true; Thao tác: Gửi đồng thời 15 request `GET /health` từ bộ cân bằng tải / Gateway probe. |
| 8 | **Kết quả mong đợi** | Tất cả `15` request phản hồi nhất quán mã HTTP `200` không gây nghẽn thread pool hay rò rỉ DbContext. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: Program.cs (/health, JwtKeyValidator, EnsureCreated, DDL Bootstrap, DI Registration); NotificationDbContext.OnModelCreating. Thiết kế test case chi tiết; chưa chạy thực tế. |
