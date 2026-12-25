# NOT-INBOX — Hộp thư thông báo cá nhân (Inbox, Summary, Unread Count & Mark Read)

- **Service:** `08-notification` — Notification, Firebase Push, Email SMTP & SignalR
- **Phạm vi API / Worker / Hub:** `GET /api/notifications`, `GET /api/notifications/summary`, `GET /api/notifications/unread-count`, `PUT /api/notifications/{id:int}/read`, `PUT /api/notifications/read-all`
- **Mã nguồn đối chiếu:** `services/notification/Controllers/NotificationsController.cs`, `services/notification/Services/NotificationApplicationService.cs`, `services/notification/DTOs/NotificationDtos.cs`
- **Fixture chuẩn:** User 2001 (Member VIP còn hạn), User 2002 (Member VIP thứ 2 để test IDOR/cô lập), User 2003 (Member đã hết hạn VIP), User 2004 (Chef), User 2005 (Free), Admin 9001; JWT ký bằng khóa test >= 32 byte, `ClockSkew = TimeSpan.Zero`.
- **Tổng số test case:** **180** (`Critical`: 57 · `Major`: 94 · `Minor`: 29)
- **Trạng thái thực thi:** Tất cả `Untested` — giữ trống `Kết quả thực tế`, `Người thực hiện`, `Ngày thực hiện` cho đến khi QA thực thi trên bản build mục tiêu.

## Danh sách nhanh

| STT | ID/Mã kiểm thử | Tên kiểm thử | Mức độ ưu tiên | Đánh giá |
|---:|---|---|---|---|
| 1 | `NOT-INBOX-0001` | Lấy toàn bộ danh sách thông báo — Xác thực JWT: Không gửi header Authorization [NOT-INBOX-0001] | Critical | Untested |
| 2 | `NOT-INBOX-0002` | Lấy toàn bộ danh sách thông báo — Xác thực JWT: Sai scheme Authorization (Basic thay vì Bearer) [NOT-INBOX-0002] | Major | Untested |
| 3 | `NOT-INBOX-0003` | Lấy toàn bộ danh sách thông báo — Xác thực JWT: JWT hết hạn đúng biên giây (ClockSkew = 0) [NOT-INBOX-0003] | Critical | Untested |
| 4 | `NOT-INBOX-0004` | Lấy toàn bộ danh sách thông báo — Xác thực JWT: JWT bị sửa chữ ký HMAC [NOT-INBOX-0004] | Critical | Untested |
| 5 | `NOT-INBOX-0005` | Lấy toàn bộ danh sách thông báo — Xác thực JWT: JWT sai Issuer [NOT-INBOX-0005] | Major | Untested |
| 6 | `NOT-INBOX-0006` | Lấy toàn bộ danh sách thông báo — Xác thực JWT: JWT sai Audience [NOT-INBOX-0006] | Major | Untested |
| 7 | `NOT-INBOX-0007` | Lấy toàn bộ danh sách thông báo — Xác thực JWT: JWT hợp lệ chữ ký nhưng thiếu cả NameIdentifier và sub [NOT-INBOX-0007] | Critical | Untested |
| 8 | `NOT-INBOX-0008` | Lấy toàn bộ danh sách thông báo — Xác thực JWT: JWT có claim sub không phải số nguyên [NOT-INBOX-0008] | Major | Untested |
| 9 | `NOT-INBOX-0009` | Lấy toàn bộ danh sách thông báo — Xác thực JWT: Truyền JWT qua query ?access_token= trên REST endpoint [NOT-INBOX-0009] | Critical | Untested |
| 10 | `NOT-INBOX-0010` | Lấy toàn bộ danh sách thông báo — Xác thực JWT: JWT hợp lệ chỉ dùng claim chuẩn OIDC `sub` (không có ClaimTypes.NameIdentifier) [NOT-INBOX-0010] | Major | Untested |
| 11 | `NOT-INBOX-0011` | Lấy tóm tắt chuông thông báo (summary) — Xác thực JWT: Không gửi header Authorization [NOT-INBOX-0011] | Critical | Untested |
| 12 | `NOT-INBOX-0012` | Lấy tóm tắt chuông thông báo (summary) — Xác thực JWT: Sai scheme Authorization (Basic thay vì Bearer) [NOT-INBOX-0012] | Major | Untested |
| 13 | `NOT-INBOX-0013` | Lấy tóm tắt chuông thông báo (summary) — Xác thực JWT: JWT hết hạn đúng biên giây (ClockSkew = 0) [NOT-INBOX-0013] | Critical | Untested |
| 14 | `NOT-INBOX-0014` | Lấy tóm tắt chuông thông báo (summary) — Xác thực JWT: JWT bị sửa chữ ký HMAC [NOT-INBOX-0014] | Critical | Untested |
| 15 | `NOT-INBOX-0015` | Lấy tóm tắt chuông thông báo (summary) — Xác thực JWT: JWT sai Issuer [NOT-INBOX-0015] | Major | Untested |
| 16 | `NOT-INBOX-0016` | Lấy tóm tắt chuông thông báo (summary) — Xác thực JWT: JWT sai Audience [NOT-INBOX-0016] | Major | Untested |
| 17 | `NOT-INBOX-0017` | Lấy tóm tắt chuông thông báo (summary) — Xác thực JWT: JWT hợp lệ chữ ký nhưng thiếu cả NameIdentifier và sub [NOT-INBOX-0017] | Critical | Untested |
| 18 | `NOT-INBOX-0018` | Lấy tóm tắt chuông thông báo (summary) — Xác thực JWT: JWT có claim sub không phải số nguyên [NOT-INBOX-0018] | Major | Untested |
| 19 | `NOT-INBOX-0019` | Lấy tóm tắt chuông thông báo (summary) — Xác thực JWT: Truyền JWT qua query ?access_token= trên REST endpoint [NOT-INBOX-0019] | Critical | Untested |
| 20 | `NOT-INBOX-0020` | Lấy tóm tắt chuông thông báo (summary) — Xác thực JWT: JWT hợp lệ chỉ dùng claim chuẩn OIDC `sub` (không có ClaimTypes.NameIdentifier) [NOT-INBOX-0020] | Major | Untested |
| 21 | `NOT-INBOX-0021` | Lấy số lượng thông báo chưa đọc — Xác thực JWT: Không gửi header Authorization [NOT-INBOX-0021] | Critical | Untested |
| 22 | `NOT-INBOX-0022` | Lấy số lượng thông báo chưa đọc — Xác thực JWT: Sai scheme Authorization (Basic thay vì Bearer) [NOT-INBOX-0022] | Major | Untested |
| 23 | `NOT-INBOX-0023` | Lấy số lượng thông báo chưa đọc — Xác thực JWT: JWT hết hạn đúng biên giây (ClockSkew = 0) [NOT-INBOX-0023] | Critical | Untested |
| 24 | `NOT-INBOX-0024` | Lấy số lượng thông báo chưa đọc — Xác thực JWT: JWT bị sửa chữ ký HMAC [NOT-INBOX-0024] | Critical | Untested |
| 25 | `NOT-INBOX-0025` | Lấy số lượng thông báo chưa đọc — Xác thực JWT: JWT sai Issuer [NOT-INBOX-0025] | Major | Untested |
| 26 | `NOT-INBOX-0026` | Lấy số lượng thông báo chưa đọc — Xác thực JWT: JWT sai Audience [NOT-INBOX-0026] | Major | Untested |
| 27 | `NOT-INBOX-0027` | Lấy số lượng thông báo chưa đọc — Xác thực JWT: JWT hợp lệ chữ ký nhưng thiếu cả NameIdentifier và sub [NOT-INBOX-0027] | Critical | Untested |
| 28 | `NOT-INBOX-0028` | Lấy số lượng thông báo chưa đọc — Xác thực JWT: JWT có claim sub không phải số nguyên [NOT-INBOX-0028] | Major | Untested |
| 29 | `NOT-INBOX-0029` | Lấy số lượng thông báo chưa đọc — Xác thực JWT: Truyền JWT qua query ?access_token= trên REST endpoint [NOT-INBOX-0029] | Critical | Untested |
| 30 | `NOT-INBOX-0030` | Lấy số lượng thông báo chưa đọc — Xác thực JWT: JWT hợp lệ chỉ dùng claim chuẩn OIDC `sub` (không có ClaimTypes.NameIdentifier) [NOT-INBOX-0030] | Major | Untested |
| 31 | `NOT-INBOX-0031` | Đánh dấu đã đọc một thông báo theo ID — Xác thực JWT: Không gửi header Authorization [NOT-INBOX-0031] | Critical | Untested |
| 32 | `NOT-INBOX-0032` | Đánh dấu đã đọc một thông báo theo ID — Xác thực JWT: Sai scheme Authorization (Basic thay vì Bearer) [NOT-INBOX-0032] | Major | Untested |
| 33 | `NOT-INBOX-0033` | Đánh dấu đã đọc một thông báo theo ID — Xác thực JWT: JWT hết hạn đúng biên giây (ClockSkew = 0) [NOT-INBOX-0033] | Critical | Untested |
| 34 | `NOT-INBOX-0034` | Đánh dấu đã đọc một thông báo theo ID — Xác thực JWT: JWT bị sửa chữ ký HMAC [NOT-INBOX-0034] | Critical | Untested |
| 35 | `NOT-INBOX-0035` | Đánh dấu đã đọc một thông báo theo ID — Xác thực JWT: JWT sai Issuer [NOT-INBOX-0035] | Major | Untested |
| 36 | `NOT-INBOX-0036` | Đánh dấu đã đọc một thông báo theo ID — Xác thực JWT: JWT sai Audience [NOT-INBOX-0036] | Major | Untested |
| 37 | `NOT-INBOX-0037` | Đánh dấu đã đọc một thông báo theo ID — Xác thực JWT: JWT hợp lệ chữ ký nhưng thiếu cả NameIdentifier và sub [NOT-INBOX-0037] | Critical | Untested |
| 38 | `NOT-INBOX-0038` | Đánh dấu đã đọc một thông báo theo ID — Xác thực JWT: JWT có claim sub không phải số nguyên [NOT-INBOX-0038] | Major | Untested |
| 39 | `NOT-INBOX-0039` | Đánh dấu đã đọc một thông báo theo ID — Xác thực JWT: Truyền JWT qua query ?access_token= trên REST endpoint [NOT-INBOX-0039] | Critical | Untested |
| 40 | `NOT-INBOX-0040` | Đánh dấu đã đọc một thông báo theo ID — Xác thực JWT: JWT hợp lệ chỉ dùng claim chuẩn OIDC `sub` (không có ClaimTypes.NameIdentifier) [NOT-INBOX-0040] | Major | Untested |
| 41 | `NOT-INBOX-0041` | Đánh dấu đã đọc toàn bộ thông báo — Xác thực JWT: Không gửi header Authorization [NOT-INBOX-0041] | Critical | Untested |
| 42 | `NOT-INBOX-0042` | Đánh dấu đã đọc toàn bộ thông báo — Xác thực JWT: Sai scheme Authorization (Basic thay vì Bearer) [NOT-INBOX-0042] | Major | Untested |
| 43 | `NOT-INBOX-0043` | Đánh dấu đã đọc toàn bộ thông báo — Xác thực JWT: JWT hết hạn đúng biên giây (ClockSkew = 0) [NOT-INBOX-0043] | Critical | Untested |
| 44 | `NOT-INBOX-0044` | Đánh dấu đã đọc toàn bộ thông báo — Xác thực JWT: JWT bị sửa chữ ký HMAC [NOT-INBOX-0044] | Critical | Untested |
| 45 | `NOT-INBOX-0045` | Đánh dấu đã đọc toàn bộ thông báo — Xác thực JWT: JWT sai Issuer [NOT-INBOX-0045] | Major | Untested |
| 46 | `NOT-INBOX-0046` | Đánh dấu đã đọc toàn bộ thông báo — Xác thực JWT: JWT sai Audience [NOT-INBOX-0046] | Major | Untested |
| 47 | `NOT-INBOX-0047` | Đánh dấu đã đọc toàn bộ thông báo — Xác thực JWT: JWT hợp lệ chữ ký nhưng thiếu cả NameIdentifier và sub [NOT-INBOX-0047] | Critical | Untested |
| 48 | `NOT-INBOX-0048` | Đánh dấu đã đọc toàn bộ thông báo — Xác thực JWT: JWT có claim sub không phải số nguyên [NOT-INBOX-0048] | Major | Untested |
| 49 | `NOT-INBOX-0049` | Đánh dấu đã đọc toàn bộ thông báo — Xác thực JWT: Truyền JWT qua query ?access_token= trên REST endpoint [NOT-INBOX-0049] | Critical | Untested |
| 50 | `NOT-INBOX-0050` | Đánh dấu đã đọc toàn bộ thông báo — Xác thực JWT: JWT hợp lệ chỉ dùng claim chuẩn OIDC `sub` (không có ClaimTypes.NameIdentifier) [NOT-INBOX-0050] | Major | Untested |
| 51 | `NOT-INBOX-0051` | GET /api/notifications — Member còn hạn VIP với hộp thư rỗng (0 bản ghi) [NOT-INBOX-0051] | Major | Untested |
| 52 | `NOT-INBOX-0052` | GET /api/notifications — Member còn hạn VIP với hỗn hợp 3 chưa đọc + 2 đã đọc theo thứ tự thời gian [NOT-INBOX-0052] | Major | Untested |
| 53 | `NOT-INBOX-0053` | GET /api/notifications — Member còn hạn VIP với cô lập dữ liệu đa người dùng [NOT-INBOX-0053] | Critical | Untested |
| 54 | `NOT-INBOX-0054` | GET /api/notifications — Member đã hết hạn VIP với hộp thư rỗng (0 bản ghi) [NOT-INBOX-0054] | Major | Untested |
| 55 | `NOT-INBOX-0055` | GET /api/notifications — Member đã hết hạn VIP với hỗn hợp 3 chưa đọc + 2 đã đọc theo thứ tự thời gian [NOT-INBOX-0055] | Major | Untested |
| 56 | `NOT-INBOX-0056` | GET /api/notifications — Member đã hết hạn VIP với cô lập dữ liệu đa người dùng [NOT-INBOX-0056] | Critical | Untested |
| 57 | `NOT-INBOX-0057` | GET /api/notifications — Chef với hộp thư rỗng (0 bản ghi) [NOT-INBOX-0057] | Major | Untested |
| 58 | `NOT-INBOX-0058` | GET /api/notifications — Chef với hỗn hợp 3 chưa đọc + 2 đã đọc theo thứ tự thời gian [NOT-INBOX-0058] | Major | Untested |
| 59 | `NOT-INBOX-0059` | GET /api/notifications — Chef với cô lập dữ liệu đa người dùng [NOT-INBOX-0059] | Critical | Untested |
| 60 | `NOT-INBOX-0060` | GET /api/notifications — Admin với hộp thư rỗng (0 bản ghi) [NOT-INBOX-0060] | Major | Untested |
| 61 | `NOT-INBOX-0061` | GET /api/notifications — Admin với hỗn hợp 3 chưa đọc + 2 đã đọc theo thứ tự thời gian [NOT-INBOX-0061] | Major | Untested |
| 62 | `NOT-INBOX-0062` | GET /api/notifications — Admin với cô lập dữ liệu đa người dùng [NOT-INBOX-0062] | Critical | Untested |
| 63 | `NOT-INBOX-0063` | GET /api/notifications — Tài khoản Free với hộp thư rỗng (0 bản ghi) [NOT-INBOX-0063] | Major | Untested |
| 64 | `NOT-INBOX-0064` | GET /api/notifications — Tài khoản Free với hỗn hợp 3 chưa đọc + 2 đã đọc theo thứ tự thời gian [NOT-INBOX-0064] | Major | Untested |
| 65 | `NOT-INBOX-0065` | GET /api/notifications — Tài khoản Free với cô lập dữ liệu đa người dùng [NOT-INBOX-0065] | Critical | Untested |
| 66 | `NOT-INBOX-0066` | GET /api/notifications — Kiểm tra cấu trúc DTO và che trường nội bộ EventKey [NOT-INBOX-0066] | Major | Untested |
| 67 | `NOT-INBOX-0067` | GET /api/notifications — Hai thông báo có cùng mốc CreatedAt đến từng tick [NOT-INBOX-0067] | Minor | Untested |
| 68 | `NOT-INBOX-0068` | GET /api/notifications — Thông báo có TargetUrl = null [NOT-INBOX-0068] | Minor | Untested |
| 69 | `NOT-INBOX-0069` | GET /api/notifications — Thông báo chứa cả TargetUrl tương đối và tuyệt đối HTTPS [NOT-INBOX-0069] | Minor | Untested |
| 70 | `NOT-INBOX-0070` | GET /api/notifications — Thông báo chứa tiếng Việt có dấu, ký tự Unicode và độ dài biên DB (Title 200, Message 2000) [NOT-INBOX-0070] | Major | Untested |
| 71 | `NOT-INBOX-0071` | GET /api/notifications — Thông báo chứa chuỗi XSS sentinel trong Title và Message [NOT-INBOX-0071] | Critical | Untested |
| 72 | `NOT-INBOX-0072` | GET /api/notifications — JWT hợp lệ mang biên UserId = 0 [NOT-INBOX-0072] | Minor | Untested |
| 73 | `NOT-INBOX-0073` | GET /api/notifications — JWT hợp lệ mang biên UserId âm (-10) [NOT-INBOX-0073] | Minor | Untested |
| 74 | `NOT-INBOX-0074` | GET /api/notifications — Tải hộp thư lớn (600 thông báo của một người dùng) [NOT-INBOX-0074] | Major | Untested |
| 75 | `NOT-INBOX-0075` | GET /api/notifications — Tính bất biến (read-only idempotency) khi gọi GET lặp lại [NOT-INBOX-0075] | Major | Untested |
| 76 | `NOT-INBOX-0076` | GET /api/notifications/summary — Hộp thư rỗng hoàn toàn [NOT-INBOX-0076] | Major | Untested |
| 77 | `NOT-INBOX-0077` | GET /api/notifications/summary — Có đúng 1 thông báo chưa đọc [NOT-INBOX-0077] | Major | Untested |
| 78 | `NOT-INBOX-0078` | GET /api/notifications/summary — Có đúng 1 thông báo đã đọc [NOT-INBOX-0078] | Major | Untested |
| 79 | `NOT-INBOX-0079` | GET /api/notifications/summary — Biên dưới giới hạn 10: có 9 thông báo chưa đọc [NOT-INBOX-0079] | Major | Untested |
| 80 | `NOT-INBOX-0080` | GET /api/notifications/summary — Đúng biên giới hạn 10: có 10 thông báo chưa đọc [NOT-INBOX-0080] | Major | Untested |
| 81 | `NOT-INBOX-0081` | GET /api/notifications/summary — Vượt biên giới hạn 10: có 11 thông báo chưa đọc [NOT-INBOX-0081] | Critical | Untested |
| 82 | `NOT-INBOX-0082` | GET /api/notifications/summary — Hộp thư lớn hỗn hợp 25 chưa đọc + 15 đã đọc [NOT-INBOX-0082] | Major | Untested |
| 83 | `NOT-INBOX-0083` | GET /api/notifications/summary — 10 thông báo mới nhất đều đã đọc nhưng còn 5 thông báo cũ chưa đọc [NOT-INBOX-0083] | Critical | Untested |
| 84 | `NOT-INBOX-0084` | GET /api/notifications/summary — Toàn bộ 20 thông báo đều đã đọc [NOT-INBOX-0084] | Major | Untested |
| 85 | `NOT-INBOX-0085` | GET /api/notifications/summary — Cô lập dữ liệu summary giữa User 2001 và User 2002 [NOT-INBOX-0085] | Critical | Untested |
| 86 | `NOT-INBOX-0086` | GET /api/notifications/summary — Member đã hết hạn VIP gọi summary trên thanh điều hướng [NOT-INBOX-0086] | Major | Untested |
| 87 | `NOT-INBOX-0087` | GET /api/notifications/summary — Admin gọi summary chỉ thấy hộp thư cá nhân Admin [NOT-INBOX-0087] | Critical | Untested |
| 88 | `NOT-INBOX-0088` | GET /api/notifications/summary — Chef gọi summary hộp thư của mình [NOT-INBOX-0088] | Minor | Untested |
| 89 | `NOT-INBOX-0089` | GET /api/notifications/summary — Kiểm tra chuẩn hóa UTC và ẩn EventKey trong recentNotifications [NOT-INBOX-0089] | Minor | Untested |
| 90 | `NOT-INBOX-0090` | GET /api/notifications/summary — Bao gồm cả thông báo import từ hệ thống cũ (legacy) [NOT-INBOX-0090] | Major | Untested |
| 91 | `NOT-INBOX-0091` | GET /api/notifications/unread-count — DB hoàn toàn rỗng -> trả 0 [NOT-INBOX-0091] | Major | Untested |
| 92 | `NOT-INBOX-0092` | GET /api/notifications/unread-count — Chỉ có 5 thông báo đã đọc -> trả 0 [NOT-INBOX-0092] | Major | Untested |
| 93 | `NOT-INBOX-0093` | GET /api/notifications/unread-count — Có đúng 1 thông báo chưa đọc -> trả 1 [NOT-INBOX-0093] | Major | Untested |
| 94 | `NOT-INBOX-0094` | GET /api/notifications/unread-count — Có 9 thông báo chưa đọc -> trả 9 [NOT-INBOX-0094] | Minor | Untested |
| 95 | `NOT-INBOX-0095` | GET /api/notifications/unread-count — Có 10 thông báo chưa đọc -> trả 10 [NOT-INBOX-0095] | Minor | Untested |
| 96 | `NOT-INBOX-0096` | GET /api/notifications/unread-count — Có 11 thông báo chưa đọc (vượt giới hạn summary 10) -> vẫn đếm đủ 11 [NOT-INBOX-0096] | Major | Untested |
| 97 | `NOT-INBOX-0097` | GET /api/notifications/unread-count — Có 100 thông báo chưa đọc -> trả 100 [NOT-INBOX-0097] | Minor | Untested |
| 98 | `NOT-INBOX-0098` | GET /api/notifications/unread-count — Tải lớn 550 thông báo chưa đọc -> trả 550 [NOT-INBOX-0098] | Major | Untested |
| 99 | `NOT-INBOX-0099` | GET /api/notifications/unread-count — Member còn hạn VIP đọc số chưa đọc của chính mình [NOT-INBOX-0099] | Major | Untested |
| 100 | `NOT-INBOX-0100` | GET /api/notifications/unread-count — Member hết hạn VIP vẫn lấy được unread-count [NOT-INBOX-0100] | Major | Untested |
| 101 | `NOT-INBOX-0101` | GET /api/notifications/unread-count — Chef lấy unread-count của tài khoản Chef [NOT-INBOX-0101] | Minor | Untested |
| 102 | `NOT-INBOX-0102` | GET /api/notifications/unread-count — Admin lấy unread-count chỉ đếm thông báo của Admin [NOT-INBOX-0102] | Critical | Untested |
| 103 | `NOT-INBOX-0103` | GET /api/notifications/unread-count — Cô lập khi User 2002 có 30 unread còn User 2001 có 0 [NOT-INBOX-0103] | Critical | Untested |
| 104 | `NOT-INBOX-0104` | GET /api/notifications/unread-count — Tăng đúng +3 ngay sau khi PersistAndPushAsync thêm 3 thông báo mới [NOT-INBOX-0104] | Major | Untested |
| 105 | `NOT-INBOX-0105` | GET /api/notifications/unread-count — Giảm đúng -1 ngay sau khi đánh dấu đã đọc 1 thông báo chưa đọc [NOT-INBOX-0105] | Major | Untested |
| 106 | `NOT-INBOX-0106` | GET /api/notifications/unread-count — Giữ nguyên không giảm khi PUT read trên thông báo vốn đã đọc [NOT-INBOX-0106] | Major | Untested |
| 107 | `NOT-INBOX-0107` | GET /api/notifications/unread-count — Về đúng 0 ngay sau khi gọi PUT /api/notifications/read-all [NOT-INBOX-0107] | Major | Untested |
| 108 | `NOT-INBOX-0108` | GET /api/notifications/unread-count — Đối chiếu bất biến: unread-count khớp tuyệt đối với summary.unreadCount [NOT-INBOX-0108] | Major | Untested |
| 109 | `NOT-INBOX-0109` | GET /api/notifications/unread-count — Biên JWT claim sub='0' không có dữ liệu [NOT-INBOX-0109] | Minor | Untested |
| 110 | `NOT-INBOX-0110` | GET /api/notifications/unread-count — Endpoint chỉ đọc không làm thay đổi dữ liệu trong DB [NOT-INBOX-0110] | Minor | Untested |
| 111 | `NOT-INBOX-0111` | PUT /api/notifications/{id}/read — Member còn hạn đánh dấu thông báo chưa đọc thuộc sở hữu [NOT-INBOX-0111] | Critical | Untested |
| 112 | `NOT-INBOX-0112` | PUT /api/notifications/{id}/read — Member còn hạn gọi lặp idempotent trên thông báo đã đọc [NOT-INBOX-0112] | Major | Untested |
| 113 | `NOT-INBOX-0113` | PUT /api/notifications/{id}/read — Member hết hạn đánh dấu thông báo chưa đọc thuộc sở hữu [NOT-INBOX-0113] | Critical | Untested |
| 114 | `NOT-INBOX-0114` | PUT /api/notifications/{id}/read — Member hết hạn gọi lặp idempotent trên thông báo đã đọc [NOT-INBOX-0114] | Major | Untested |
| 115 | `NOT-INBOX-0115` | PUT /api/notifications/{id}/read — Chef đánh dấu thông báo chưa đọc thuộc sở hữu [NOT-INBOX-0115] | Critical | Untested |
| 116 | `NOT-INBOX-0116` | PUT /api/notifications/{id}/read — Chef gọi lặp idempotent trên thông báo đã đọc [NOT-INBOX-0116] | Major | Untested |
| 117 | `NOT-INBOX-0117` | PUT /api/notifications/{id}/read — Admin đánh dấu thông báo chưa đọc thuộc sở hữu [NOT-INBOX-0117] | Critical | Untested |
| 118 | `NOT-INBOX-0118` | PUT /api/notifications/{id}/read — Admin gọi lặp idempotent trên thông báo đã đọc [NOT-INBOX-0118] | Major | Untested |
| 119 | `NOT-INBOX-0119` | PUT /api/notifications/{id}/read — IDOR: Member 2001 cố đánh dấu thông báo chưa đọc của Member 2002 [NOT-INBOX-0119] | Critical | Untested |
| 120 | `NOT-INBOX-0120` | PUT /api/notifications/{id}/read — IDOR: Member 2001 cố đánh dấu thông báo đã đọc của Member 2002 [NOT-INBOX-0120] | Critical | Untested |
| 121 | `NOT-INBOX-0121` | PUT /api/notifications/{id}/read — IDOR: Member 2001 cố đánh dấu thông báo hệ thống của Admin 9001 [NOT-INBOX-0121] | Critical | Untested |
| 122 | `NOT-INBOX-0122` | PUT /api/notifications/{id}/read — IDOR: Admin 9001 cố đánh dấu thông báo cá nhân của Member 2001 [NOT-INBOX-0122] | Critical | Untested |
| 123 | `NOT-INBOX-0123` | PUT /api/notifications/{id}/read — IDOR: Chef 2004 cố đánh dấu thông báo của Member 2001 [NOT-INBOX-0123] | Critical | Untested |
| 124 | `NOT-INBOX-0124` | PUT /api/notifications/{id}/read — IDOR: Member hết hạn 2003 cố đánh dấu thông báo của Member 2001 [NOT-INBOX-0124] | Critical | Untested |
| 125 | `NOT-INBOX-0125` | PUT /api/notifications/{id}/read — Chống dò tồn tại ID (Oracle check): thông báo lỗi của ID người khác giống hệt ID không tồn tại [NOT-INBOX-0125] | Critical | Untested |
| 126 | `NOT-INBOX-0126` | PUT /api/notifications/{id}/read — Quét tuần tự nhiều ID của người khác không làm suy giảm unread-count của nạn nhân [NOT-INBOX-0126] | Critical | Untested |
| 127 | `NOT-INBOX-0127` | PUT /api/notifications/{id}/read — Chủ sở hữu thật vẫn đánh dấu đọc bình thường ngay sau khi kẻ tấn công IDOR bị chặn 404 [NOT-INBOX-0127] | Major | Untested |
| 128 | `NOT-INBOX-0128` | PUT /api/notifications/{id}/read — Đánh dấu 1 thông báo ở giữa không ảnh hưởng các thông báo chưa đọc còn lại của cùng user [NOT-INBOX-0128] | Major | Untested |
| 129 | `NOT-INBOX-0129` | PUT /api/notifications/{id}/read — Bảo toàn tính bất biến các trường nội dung và EventKey sau khi đánh dấu đã đọc [NOT-INBOX-0129] | Major | Untested |
| 130 | `NOT-INBOX-0130` | PUT /api/notifications/{id}/read — Bỏ qua JSON body độc hại gửi kèm để chống đảo ngược IsRead=false hoặc chiếm quyền UserId [NOT-INBOX-0130] | Major | Untested |
| 131 | `NOT-INBOX-0131` | PUT /api/notifications/999999/read — Kiểm tra biên định tuyến: ID dương không tồn tại trong DB [NOT-INBOX-0131] | Major | Untested |
| 132 | `NOT-INBOX-0132` | PUT /api/notifications/0/read — Kiểm tra biên định tuyến: Biên ID = 0 [NOT-INBOX-0132] | Minor | Untested |
| 133 | `NOT-INBOX-0133` | PUT /api/notifications/-1/read — Kiểm tra biên định tuyến: Biên ID âm (-1) [NOT-INBOX-0133] | Minor | Untested |
| 134 | `NOT-INBOX-0134` | PUT /api/notifications/-2147483648/read — Kiểm tra biên định tuyến: Biên int.MinValue (-2147483648) [NOT-INBOX-0134] | Minor | Untested |
| 135 | `NOT-INBOX-0135` | PUT /api/notifications/2147483647/read — Kiểm tra biên định tuyến: Biên int.MaxValue (2147483647) chưa có bản ghi [NOT-INBOX-0135] | Minor | Untested |
| 136 | `NOT-INBOX-0136` | PUT /api/notifications/abc/read — Kiểm tra biên định tuyến: ID chuỗi chữ không khớp ràng buộc route {id:int} [NOT-INBOX-0136] | Major | Untested |
| 137 | `NOT-INBOX-0137` | PUT /api/notifications/12.5/read — Kiểm tra biên định tuyến: ID số thực thập phân không khớp {id:int} [NOT-INBOX-0137] | Minor | Untested |
| 138 | `NOT-INBOX-0138` | PUT /api/notifications/999999999999999/read — Kiểm tra biên định tuyến: ID vượt giới hạn Int32 (tràn sang Int64) [NOT-INBOX-0138] | Major | Untested |
| 139 | `NOT-INBOX-0139` | PUT /api/notifications/501a/read — Kiểm tra biên định tuyến: ID pha ký tự chữ ở cuối (`501a`) [NOT-INBOX-0139] | Major | Untested |
| 140 | `NOT-INBOX-0140` | POST /api/notifications/501/read — Kiểm tra biên định tuyến: Sai HTTP method: dùng POST thay vì PUT [NOT-INBOX-0140] | Minor | Untested |
| 141 | `NOT-INBOX-0141` | GET /api/notifications/501/read — Kiểm tra biên định tuyến: Sai HTTP method: dùng GET thay vì PUT [NOT-INBOX-0141] | Minor | Untested |
| 142 | `NOT-INBOX-0142` | DELETE /api/notifications/501/read — Kiểm tra biên định tuyến: Sai HTTP method: dùng DELETE thay vì PUT [NOT-INBOX-0142] | Minor | Untested |
| 143 | `NOT-INBOX-0143` | PUT /api/notifications/{id}/read — Hai request PUT /501/read gửi đồng thời cho cùng 1 thông báo chưa đọc [NOT-INBOX-0143] | Major | Untested |
| 144 | `NOT-INBOX-0144` | PUT /api/notifications/{id}/read — Burst 5 request PUT /501/read đồng thời từ nhiều tab trình duyệt [NOT-INBOX-0144] | Major | Untested |
| 145 | `NOT-INBOX-0145` | PUT /api/notifications/{id}/read — Gửi đồng thời PUT /501/read và GET /summary [NOT-INBOX-0145] | Minor | Untested |
| 146 | `NOT-INBOX-0146` | PUT /api/notifications/{id}/read — Gửi đồng thời PUT /501/read và PUT /read-all trên cùng tài khoản [NOT-INBOX-0146] | Major | Untested |
| 147 | `NOT-INBOX-0147` | PUT /api/notifications/{id}/read — Đánh dấu đã đọc trên thông báo legacy không làm mất khóa chống import trùng [NOT-INBOX-0147] | Major | Untested |
| 148 | `NOT-INBOX-0148` | PUT /api/notifications/{id}/read — Đánh dấu đã đọc trên thông báo Admin Broadcast của User 2001 không ảnh hưởng bản sao của User 2002 [NOT-INBOX-0148] | Major | Untested |
| 149 | `NOT-INBOX-0149` | PUT /api/notifications/{id}/read — Đánh dấu đã đọc thông báo lịch định kỳ không làm worker gửi trùng lại trong cùng kỳ [NOT-INBOX-0149] | Critical | Untested |
| 150 | `NOT-INBOX-0150` | PUT /api/notifications/{id}/read — Đánh dấu đã đọc thông báo nhắc hạn VIP 3 ngày không làm SubscriptionReminderWorker gửi lặp [NOT-INBOX-0150] | Critical | Untested |
| 151 | `NOT-INBOX-0151` | PUT /api/notifications/read-all — Hộp thư hoàn toàn rỗng (0 bản ghi) [NOT-INBOX-0151] | Major | Untested |
| 152 | `NOT-INBOX-0152` | PUT /api/notifications/read-all — Có 5 thông báo nhưng tất cả đều đã đọc sẵn [NOT-INBOX-0152] | Major | Untested |
| 153 | `NOT-INBOX-0153` | PUT /api/notifications/read-all — Có đúng 1 thông báo chưa đọc [NOT-INBOX-0153] | Critical | Untested |
| 154 | `NOT-INBOX-0154` | PUT /api/notifications/read-all — Có 2 thông báo chưa đọc [NOT-INBOX-0154] | Major | Untested |
| 155 | `NOT-INBOX-0155` | PUT /api/notifications/read-all — Hỗn hợp 10 chưa đọc và 5 đã đọc [NOT-INBOX-0155] | Critical | Untested |
| 156 | `NOT-INBOX-0156` | PUT /api/notifications/read-all — 25 thông báo chưa đọc -> kiểm tra đồng bộ với GET /summary sau đó [NOT-INBOX-0156] | Major | Untested |
| 157 | `NOT-INBOX-0157` | PUT /api/notifications/read-all — Khối lượng vừa 500 thông báo chưa đọc [NOT-INBOX-0157] | Major | Untested |
| 158 | `NOT-INBOX-0158` | PUT /api/notifications/read-all — Khối lượng lớn 650 thông báo chưa đọc [NOT-INBOX-0158] | Major | Untested |
| 159 | `NOT-INBOX-0159` | PUT /api/notifications/read-all — Gọi read-all 2 lần liên tiếp (kiểm tra tính lũy đẳng) [NOT-INBOX-0159] | Major | Untested |
| 160 | `NOT-INBOX-0160` | PUT /api/notifications/read-all — Thông báo mới đến sau khi đã read-all [NOT-INBOX-0160] | Major | Untested |
| 161 | `NOT-INBOX-0161` | PUT /api/notifications/read-all — Member còn hạn VIP thực hiện read-all [NOT-INBOX-0161] | Major | Untested |
| 162 | `NOT-INBOX-0162` | PUT /api/notifications/read-all — Member đã hết hạn VIP thực hiện read-all [NOT-INBOX-0162] | Major | Untested |
| 163 | `NOT-INBOX-0163` | PUT /api/notifications/read-all — Chef thực hiện read-all [NOT-INBOX-0163] | Minor | Untested |
| 164 | `NOT-INBOX-0164` | PUT /api/notifications/read-all — Admin thực hiện read-all chỉ cập nhật hộp thư của riêng Admin [NOT-INBOX-0164] | Critical | Untested |
| 165 | `NOT-INBOX-0165` | PUT /api/notifications/read-all — Cô lập giữa hai Member: User 2001 read-all không chạm dữ liệu User 2002 [NOT-INBOX-0165] | Critical | Untested |
| 166 | `NOT-INBOX-0166` | PUT /api/notifications/read-all — Cô lập trên thông báo broadcast chung cho nhiều người nhận [NOT-INBOX-0166] | Major | Untested |
| 167 | `NOT-INBOX-0167` | PUT /api/notifications/read-all — Bảo toàn nội dung Title, Message, TargetUrl, CreatedAt sau khi read-all [NOT-INBOX-0167] | Major | Untested |
| 168 | `NOT-INBOX-0168` | PUT /api/notifications/read-all — Bảo toàn EventKey sau read-all để chống tạo bản sao khi RabbitMQ phát lại sự kiện [NOT-INBOX-0168] | Critical | Untested |
| 169 | `NOT-INBOX-0169` | PUT /api/notifications/read-all — Biên JWT có claim sub='0' gọi read-all [NOT-INBOX-0169] | Minor | Untested |
| 170 | `NOT-INBOX-0170` | PUT /api/notifications/read-all — Gửi kèm JSON body giả mạo userId khác vào read-all [NOT-INBOX-0170] | Critical | Untested |
| 171 | `NOT-INBOX-0171` | PUT /api/notifications/read-all — Hai request PUT /read-all chạy đồng thời trên cùng User 2001 [NOT-INBOX-0171] | Major | Untested |
| 172 | `NOT-INBOX-0172` | PUT /api/notifications/read-all — Hai user khác nhau gọi PUT /read-all đồng thời [NOT-INBOX-0172] | Major | Untested |
| 173 | `NOT-INBOX-0173` | GET /api/notifications/read-all — Sai HTTP method: dùng GET /api/notifications/read-all [NOT-INBOX-0173] | Minor | Untested |
| 174 | `NOT-INBOX-0174` | POST /api/notifications/read-all — Sai HTTP method: dùng POST /api/notifications/read-all [NOT-INBOX-0174] | Minor | Untested |
| 175 | `NOT-INBOX-0175` | DELETE /api/notifications/read-all — Sai HTTP method: dùng DELETE /api/notifications/read-all [NOT-INBOX-0175] | Minor | Untested |
| 176 | `NOT-INBOX-0176` | PATCH /api/notifications/read-all — Sai HTTP method: dùng PATCH /api/notifications/read-all [NOT-INBOX-0176] | Minor | Untested |
| 177 | `NOT-INBOX-0177` | PUT /api/notifications/read-all — Kiểm tra chuỗi chuyển trạng thái unread-count trước và sau read-all [NOT-INBOX-0177] | Major | Untested |
| 178 | `NOT-INBOX-0178` | PUT /api/notifications/read-all — Thứ tự danh sách GET /api/notifications không bị xáo trộn sau read-all [NOT-INBOX-0178] | Minor | Untested |
| 179 | `NOT-INBOX-0179` | PUT /api/notifications/read-all — Cập nhật đồng nhất cả thông báo legacy và thông báo realtime mới trong một lần gọi [NOT-INBOX-0179] | Major | Untested |
| 180 | `NOT-INBOX-0180` | PUT /api/notifications/read-all — Xử lý lỗi khi kết nối SQL bị ngắt đúng lúc SaveChangesAsync trong read-all [NOT-INBOX-0180] | Major | Untested |

## Chi tiết test case (đủ 14 phần tử)

### 1. NOT-INBOX-0001 — Lấy toàn bộ danh sách thông báo — Xác thực JWT: Không gửi header Authorization [NOT-INBOX-0001]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 1 |
| 2 | **ID/Mã kiểm thử** | NOT-INBOX-0001 |
| 3 | **Tên kiểm thử** | Lấy toàn bộ danh sách thông báo — Xác thực JWT: Không gửi header Authorization [NOT-INBOX-0001] |
| 4 | **Mô tả kiểm thử** | Kiểm tra cơ chế xác thực JWT và trích xuất `userId` tại `GET /api/notifications` trong tình huống: Không gửi header Authorization. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho NotificationService (ASP.NET Core 8 TestServer/Kestrel); SQL database riêng (NotificationDbContext) được reset sạch trước mỗi case; JWT Bearer cấu hình Issuer='JamesThewApi-Test', Audience='JamesThewClient-Test', ClockSkew=00:00:00, khóa ký đối xứng >= 32 byte chỉ dùng cho QA; SignalR IHubContext<NotificationsHub>, IFirebaseMessagingTransport và IEmailDispatcher gắn spy/stub kiểm soát được; tuyệt đối không dùng credential production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp dữ liệu nền: Seed NotificationId=501 (UserId=2001, IsRead=false, Title='VIP Alert') và NotificationId=601 (UserId=2002, IsRead=false). 2) Thiết lập header xác thực cho request: Bỏ trống header Authorization; chụp snapshot bảng Notifications/DeviceTokens/Schedules trước thao tác. 3) Gửi HTTP request `GET /api/notifications` với dữ liệu: Không có request body. 4) Thu thập HTTP status code, header phản hồi và parse body JSON theo cấu trúc `ApiResponse<T>` (`success`, `message`, `data`). 5) Truy vấn lại DB và kiểm tra spy SignalR/FCM/SMTP: Đối chiếu trạng thái `IsRead` của NotificationId=501 và 601 với kỳ vọng xác thực. 6) Lưu bằng chứng kiểm thử đã che (mask) chuỗi JWT, device token và địa chỉ email nhạy cảm. |
| 7 | **Dữ liệu để kiểm thử** | Route: `GET /api/notifications`; Auth: `Bỏ trống header Authorization`; Seed DB: User 2001 có NotificationId=501 (`IsRead=false`), User 2002 có NotificationId=601 (`IsRead=false`). |
| 8 | **Kết quả mong đợi** | HTTP 401 Unauthorized từ tầng JwtBearer middleware; không đi vào action controller; bảng Notifications giữ nguyên trạng thái `IsRead=false`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: Program.cs (AddJwtBearer/OnMessageReceived); NotificationsController.TryGetUserId. Kiểm tra chặn truy cập ẩn danh nhờ `[Authorize]` ở cấp `NotificationsController`. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 2. NOT-INBOX-0002 — Lấy toàn bộ danh sách thông báo — Xác thực JWT: Sai scheme Authorization (Basic thay vì Bearer) [NOT-INBOX-0002]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 2 |
| 2 | **ID/Mã kiểm thử** | NOT-INBOX-0002 |
| 3 | **Tên kiểm thử** | Lấy toàn bộ danh sách thông báo — Xác thực JWT: Sai scheme Authorization (Basic thay vì Bearer) [NOT-INBOX-0002] |
| 4 | **Mô tả kiểm thử** | Kiểm tra cơ chế xác thực JWT và trích xuất `userId` tại `GET /api/notifications` trong tình huống: Sai scheme Authorization (Basic thay vì Bearer). |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho NotificationService (ASP.NET Core 8 TestServer/Kestrel); SQL database riêng (NotificationDbContext) được reset sạch trước mỗi case; JWT Bearer cấu hình Issuer='JamesThewApi-Test', Audience='JamesThewClient-Test', ClockSkew=00:00:00, khóa ký đối xứng >= 32 byte chỉ dùng cho QA; SignalR IHubContext<NotificationsHub>, IFirebaseMessagingTransport và IEmailDispatcher gắn spy/stub kiểm soát được; tuyệt đối không dùng credential production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp dữ liệu nền: Seed NotificationId=501 (UserId=2001, IsRead=false, Title='VIP Alert') và NotificationId=601 (UserId=2002, IsRead=false). 2) Thiết lập header xác thực cho request: Authorization: Basic dXNlcjIwMDE6cGFzcw==; chụp snapshot bảng Notifications/DeviceTokens/Schedules trước thao tác. 3) Gửi HTTP request `GET /api/notifications` với dữ liệu: Không có request body. 4) Thu thập HTTP status code, header phản hồi và parse body JSON theo cấu trúc `ApiResponse<T>` (`success`, `message`, `data`). 5) Truy vấn lại DB và kiểm tra spy SignalR/FCM/SMTP: Đối chiếu trạng thái `IsRead` của NotificationId=501 và 601 với kỳ vọng xác thực. 6) Lưu bằng chứng kiểm thử đã che (mask) chuỗi JWT, device token và địa chỉ email nhạy cảm. |
| 7 | **Dữ liệu để kiểm thử** | Route: `GET /api/notifications`; Auth: `Authorization: Basic dXNlcjIwMDE6cGFzcw==`; Seed DB: User 2001 có NotificationId=501 (`IsRead=false`), User 2002 có NotificationId=601 (`IsRead=false`). |
| 8 | **Kết quả mong đợi** | HTTP 401 Unauthorized; không tạo ClaimsPrincipal hợp lệ; dữ liệu thông báo của User 2001 không bị đọc hoặc cập nhật. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: Program.cs (AddJwtBearer/OnMessageReceived); NotificationsController.TryGetUserId. Đảm bảo chỉ `JwtBearerDefaults.AuthenticationScheme` được chấp nhận. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 3. NOT-INBOX-0003 — Lấy toàn bộ danh sách thông báo — Xác thực JWT: JWT hết hạn đúng biên giây (ClockSkew = 0) [NOT-INBOX-0003]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 3 |
| 2 | **ID/Mã kiểm thử** | NOT-INBOX-0003 |
| 3 | **Tên kiểm thử** | Lấy toàn bộ danh sách thông báo — Xác thực JWT: JWT hết hạn đúng biên giây (ClockSkew = 0) [NOT-INBOX-0003] |
| 4 | **Mô tả kiểm thử** | Kiểm tra cơ chế xác thực JWT và trích xuất `userId` tại `GET /api/notifications` trong tình huống: JWT hết hạn đúng biên giây (ClockSkew = 0). |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho NotificationService (ASP.NET Core 8 TestServer/Kestrel); SQL database riêng (NotificationDbContext) được reset sạch trước mỗi case; JWT Bearer cấu hình Issuer='JamesThewApi-Test', Audience='JamesThewClient-Test', ClockSkew=00:00:00, khóa ký đối xứng >= 32 byte chỉ dùng cho QA; SignalR IHubContext<NotificationsHub>, IFirebaseMessagingTransport và IEmailDispatcher gắn spy/stub kiểm soát được; tuyệt đối không dùng credential production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp dữ liệu nền: Seed NotificationId=501 (UserId=2001, IsRead=false, Title='VIP Alert') và NotificationId=601 (UserId=2002, IsRead=false). 2) Thiết lập header xác thực cho request: Authorization: Bearer <JWT của User 2001 có exp = fixedUtcNow - 1s>; chụp snapshot bảng Notifications/DeviceTokens/Schedules trước thao tác. 3) Gửi HTTP request `GET /api/notifications` với dữ liệu: Không có request body. 4) Thu thập HTTP status code, header phản hồi và parse body JSON theo cấu trúc `ApiResponse<T>` (`success`, `message`, `data`). 5) Truy vấn lại DB và kiểm tra spy SignalR/FCM/SMTP: Đối chiếu trạng thái `IsRead` của NotificationId=501 và 601 với kỳ vọng xác thực. 6) Lưu bằng chứng kiểm thử đã che (mask) chuỗi JWT, device token và địa chỉ email nhạy cảm. |
| 7 | **Dữ liệu để kiểm thử** | Route: `GET /api/notifications`; Auth: `Authorization: Bearer <JWT của User 2001 có exp = fixedUtcNow - 1s>`; Seed DB: User 2001 có NotificationId=501 (`IsRead=false`), User 2002 có NotificationId=601 (`IsRead=false`). |
| 8 | **Kết quả mong đợi** | HTTP 401 Unauthorized ngay tại biên hết hạn vì `Program.cs` đặt `ClockSkew = TimeSpan.Zero`; không trả dữ liệu cũ. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: Program.cs (AddJwtBearer/OnMessageReceived); NotificationsController.TryGetUserId. Xác nhận không có cửa sổ ân hạn 5 phút mặc định của ASP.NET Core. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 4. NOT-INBOX-0004 — Lấy toàn bộ danh sách thông báo — Xác thực JWT: JWT bị sửa chữ ký HMAC [NOT-INBOX-0004]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 4 |
| 2 | **ID/Mã kiểm thử** | NOT-INBOX-0004 |
| 3 | **Tên kiểm thử** | Lấy toàn bộ danh sách thông báo — Xác thực JWT: JWT bị sửa chữ ký HMAC [NOT-INBOX-0004] |
| 4 | **Mô tả kiểm thử** | Kiểm tra cơ chế xác thực JWT và trích xuất `userId` tại `GET /api/notifications` trong tình huống: JWT bị sửa chữ ký HMAC. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho NotificationService (ASP.NET Core 8 TestServer/Kestrel); SQL database riêng (NotificationDbContext) được reset sạch trước mỗi case; JWT Bearer cấu hình Issuer='JamesThewApi-Test', Audience='JamesThewClient-Test', ClockSkew=00:00:00, khóa ký đối xứng >= 32 byte chỉ dùng cho QA; SignalR IHubContext<NotificationsHub>, IFirebaseMessagingTransport và IEmailDispatcher gắn spy/stub kiểm soát được; tuyệt đối không dùng credential production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp dữ liệu nền: Seed NotificationId=501 (UserId=2001, IsRead=false, Title='VIP Alert') và NotificationId=601 (UserId=2002, IsRead=false). 2) Thiết lập header xác thực cho request: Authorization: Bearer <JWT User 2001 bị thay đổi ký tự cuối phần signature>; chụp snapshot bảng Notifications/DeviceTokens/Schedules trước thao tác. 3) Gửi HTTP request `GET /api/notifications` với dữ liệu: Không có request body. 4) Thu thập HTTP status code, header phản hồi và parse body JSON theo cấu trúc `ApiResponse<T>` (`success`, `message`, `data`). 5) Truy vấn lại DB và kiểm tra spy SignalR/FCM/SMTP: Đối chiếu trạng thái `IsRead` của NotificationId=501 và 601 với kỳ vọng xác thực. 6) Lưu bằng chứng kiểm thử đã che (mask) chuỗi JWT, device token và địa chỉ email nhạy cảm. |
| 7 | **Dữ liệu để kiểm thử** | Route: `GET /api/notifications`; Auth: `Authorization: Bearer <JWT User 2001 bị thay đổi ký tự cuối phần signature>`; Seed DB: User 2001 có NotificationId=501 (`IsRead=false`), User 2002 có NotificationId=601 (`IsRead=false`). |
| 8 | **Kết quả mong đợi** | HTTP 401 Unauthorized do `ValidateIssuerSigningKey=true`; DB không phát sinh thay đổi. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: Program.cs (AddJwtBearer/OnMessageReceived); NotificationsController.TryGetUserId. Ngăn giả mạo token để đọc trộm hộp thư thông báo người khác. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 5. NOT-INBOX-0005 — Lấy toàn bộ danh sách thông báo — Xác thực JWT: JWT sai Issuer [NOT-INBOX-0005]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 5 |
| 2 | **ID/Mã kiểm thử** | NOT-INBOX-0005 |
| 3 | **Tên kiểm thử** | Lấy toàn bộ danh sách thông báo — Xác thực JWT: JWT sai Issuer [NOT-INBOX-0005] |
| 4 | **Mô tả kiểm thử** | Kiểm tra cơ chế xác thực JWT và trích xuất `userId` tại `GET /api/notifications` trong tình huống: JWT sai Issuer. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho NotificationService (ASP.NET Core 8 TestServer/Kestrel); SQL database riêng (NotificationDbContext) được reset sạch trước mỗi case; JWT Bearer cấu hình Issuer='JamesThewApi-Test', Audience='JamesThewClient-Test', ClockSkew=00:00:00, khóa ký đối xứng >= 32 byte chỉ dùng cho QA; SignalR IHubContext<NotificationsHub>, IFirebaseMessagingTransport và IEmailDispatcher gắn spy/stub kiểm soát được; tuyệt đối không dùng credential production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp dữ liệu nền: Seed NotificationId=501 (UserId=2001, IsRead=false, Title='VIP Alert') và NotificationId=601 (UserId=2002, IsRead=false). 2) Thiết lập header xác thực cho request: Authorization: Bearer <JWT ký đúng key nhưng iss='OtherServiceIssuer'>; chụp snapshot bảng Notifications/DeviceTokens/Schedules trước thao tác. 3) Gửi HTTP request `GET /api/notifications` với dữ liệu: Không có request body. 4) Thu thập HTTP status code, header phản hồi và parse body JSON theo cấu trúc `ApiResponse<T>` (`success`, `message`, `data`). 5) Truy vấn lại DB và kiểm tra spy SignalR/FCM/SMTP: Đối chiếu trạng thái `IsRead` của NotificationId=501 và 601 với kỳ vọng xác thực. 6) Lưu bằng chứng kiểm thử đã che (mask) chuỗi JWT, device token và địa chỉ email nhạy cảm. |
| 7 | **Dữ liệu để kiểm thử** | Route: `GET /api/notifications`; Auth: `Authorization: Bearer <JWT ký đúng key nhưng iss='OtherServiceIssuer'>`; Seed DB: User 2001 có NotificationId=501 (`IsRead=false`), User 2002 có NotificationId=601 (`IsRead=false`). |
| 8 | **Kết quả mong đợi** | HTTP 401 Unauthorized do `ValidateIssuer=true` không khớp `ValidIssuer`; không lộ thông báo. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: Program.cs (AddJwtBearer/OnMessageReceived); NotificationsController.TryGetUserId. Bảo vệ biên xác thực liên dịch vụ. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 6. NOT-INBOX-0006 — Lấy toàn bộ danh sách thông báo — Xác thực JWT: JWT sai Audience [NOT-INBOX-0006]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 6 |
| 2 | **ID/Mã kiểm thử** | NOT-INBOX-0006 |
| 3 | **Tên kiểm thử** | Lấy toàn bộ danh sách thông báo — Xác thực JWT: JWT sai Audience [NOT-INBOX-0006] |
| 4 | **Mô tả kiểm thử** | Kiểm tra cơ chế xác thực JWT và trích xuất `userId` tại `GET /api/notifications` trong tình huống: JWT sai Audience. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho NotificationService (ASP.NET Core 8 TestServer/Kestrel); SQL database riêng (NotificationDbContext) được reset sạch trước mỗi case; JWT Bearer cấu hình Issuer='JamesThewApi-Test', Audience='JamesThewClient-Test', ClockSkew=00:00:00, khóa ký đối xứng >= 32 byte chỉ dùng cho QA; SignalR IHubContext<NotificationsHub>, IFirebaseMessagingTransport và IEmailDispatcher gắn spy/stub kiểm soát được; tuyệt đối không dùng credential production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp dữ liệu nền: Seed NotificationId=501 (UserId=2001, IsRead=false, Title='VIP Alert') và NotificationId=601 (UserId=2002, IsRead=false). 2) Thiết lập header xác thực cho request: Authorization: Bearer <JWT ký đúng key, đúng iss nhưng aud='MobileInternalInvalid'>; chụp snapshot bảng Notifications/DeviceTokens/Schedules trước thao tác. 3) Gửi HTTP request `GET /api/notifications` với dữ liệu: Không có request body. 4) Thu thập HTTP status code, header phản hồi và parse body JSON theo cấu trúc `ApiResponse<T>` (`success`, `message`, `data`). 5) Truy vấn lại DB và kiểm tra spy SignalR/FCM/SMTP: Đối chiếu trạng thái `IsRead` của NotificationId=501 và 601 với kỳ vọng xác thực. 6) Lưu bằng chứng kiểm thử đã che (mask) chuỗi JWT, device token và địa chỉ email nhạy cảm. |
| 7 | **Dữ liệu để kiểm thử** | Route: `GET /api/notifications`; Auth: `Authorization: Bearer <JWT ký đúng key, đúng iss nhưng aud='MobileInternalInvalid'>`; Seed DB: User 2001 có NotificationId=501 (`IsRead=false`), User 2002 có NotificationId=601 (`IsRead=false`). |
| 8 | **Kết quả mong đợi** | HTTP 401 Unauthorized do `ValidateAudience=true`; DB giữ nguyên. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: Program.cs (AddJwtBearer/OnMessageReceived); NotificationsController.TryGetUserId. Đảm bảo token sai đối tượng nhận bị từ chối. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 7. NOT-INBOX-0007 — Lấy toàn bộ danh sách thông báo — Xác thực JWT: JWT hợp lệ chữ ký nhưng thiếu cả NameIdentifier và sub [NOT-INBOX-0007]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 7 |
| 2 | **ID/Mã kiểm thử** | NOT-INBOX-0007 |
| 3 | **Tên kiểm thử** | Lấy toàn bộ danh sách thông báo — Xác thực JWT: JWT hợp lệ chữ ký nhưng thiếu cả NameIdentifier và sub [NOT-INBOX-0007] |
| 4 | **Mô tả kiểm thử** | Kiểm tra cơ chế xác thực JWT và trích xuất `userId` tại `GET /api/notifications` trong tình huống: JWT hợp lệ chữ ký nhưng thiếu cả NameIdentifier và sub. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho NotificationService (ASP.NET Core 8 TestServer/Kestrel); SQL database riêng (NotificationDbContext) được reset sạch trước mỗi case; JWT Bearer cấu hình Issuer='JamesThewApi-Test', Audience='JamesThewClient-Test', ClockSkew=00:00:00, khóa ký đối xứng >= 32 byte chỉ dùng cho QA; SignalR IHubContext<NotificationsHub>, IFirebaseMessagingTransport và IEmailDispatcher gắn spy/stub kiểm soát được; tuyệt đối không dùng credential production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp dữ liệu nền: Seed NotificationId=501 (UserId=2001, IsRead=false, Title='VIP Alert') và NotificationId=601 (UserId=2002, IsRead=false). 2) Thiết lập header xác thực cho request: Authorization: Bearer <JWT chỉ chứa claim role='MEMBER', email='m1@example.test', không có nameid/sub>; chụp snapshot bảng Notifications/DeviceTokens/Schedules trước thao tác. 3) Gửi HTTP request `GET /api/notifications` với dữ liệu: Không có request body. 4) Thu thập HTTP status code, header phản hồi và parse body JSON theo cấu trúc `ApiResponse<T>` (`success`, `message`, `data`). 5) Truy vấn lại DB và kiểm tra spy SignalR/FCM/SMTP: Đối chiếu trạng thái `IsRead` của NotificationId=501 và 601 với kỳ vọng xác thực. 6) Lưu bằng chứng kiểm thử đã che (mask) chuỗi JWT, device token và địa chỉ email nhạy cảm. |
| 7 | **Dữ liệu để kiểm thử** | Route: `GET /api/notifications`; Auth: `Authorization: Bearer <JWT chỉ chứa claim role='MEMBER', email='m1@example.test', không có nameid/sub>`; Seed DB: User 2001 có NotificationId=501 (`IsRead=false`), User 2002 có NotificationId=601 (`IsRead=false`). |
| 8 | **Kết quả mong đợi** | Middleware cho qua nhưng `TryGetUserId` thất bại -> HTTP 401 Unauthorized kèm JSON `{"success":false,"message":"Unauthorized."}`; DB không đổi. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: Program.cs (AddJwtBearer/OnMessageReceived); NotificationsController.TryGetUserId. Kiểm tra nhánh phòng thủ `if (!TryGetUserId(out var userId))` trong `NotificationsController`. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 8. NOT-INBOX-0008 — Lấy toàn bộ danh sách thông báo — Xác thực JWT: JWT có claim sub không phải số nguyên [NOT-INBOX-0008]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 8 |
| 2 | **ID/Mã kiểm thử** | NOT-INBOX-0008 |
| 3 | **Tên kiểm thử** | Lấy toàn bộ danh sách thông báo — Xác thực JWT: JWT có claim sub không phải số nguyên [NOT-INBOX-0008] |
| 4 | **Mô tả kiểm thử** | Kiểm tra cơ chế xác thực JWT và trích xuất `userId` tại `GET /api/notifications` trong tình huống: JWT có claim sub không phải số nguyên. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho NotificationService (ASP.NET Core 8 TestServer/Kestrel); SQL database riêng (NotificationDbContext) được reset sạch trước mỗi case; JWT Bearer cấu hình Issuer='JamesThewApi-Test', Audience='JamesThewClient-Test', ClockSkew=00:00:00, khóa ký đối xứng >= 32 byte chỉ dùng cho QA; SignalR IHubContext<NotificationsHub>, IFirebaseMessagingTransport và IEmailDispatcher gắn spy/stub kiểm soát được; tuyệt đối không dùng credential production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp dữ liệu nền: Seed NotificationId=501 (UserId=2001, IsRead=false, Title='VIP Alert') và NotificationId=601 (UserId=2002, IsRead=false). 2) Thiết lập header xác thực cho request: Authorization: Bearer <JWT có sub='usr-uuid-abc' không parse được sang int32>; chụp snapshot bảng Notifications/DeviceTokens/Schedules trước thao tác. 3) Gửi HTTP request `GET /api/notifications` với dữ liệu: Không có request body. 4) Thu thập HTTP status code, header phản hồi và parse body JSON theo cấu trúc `ApiResponse<T>` (`success`, `message`, `data`). 5) Truy vấn lại DB và kiểm tra spy SignalR/FCM/SMTP: Đối chiếu trạng thái `IsRead` của NotificationId=501 và 601 với kỳ vọng xác thực. 6) Lưu bằng chứng kiểm thử đã che (mask) chuỗi JWT, device token và địa chỉ email nhạy cảm. |
| 7 | **Dữ liệu để kiểm thử** | Route: `GET /api/notifications`; Auth: `Authorization: Bearer <JWT có sub='usr-uuid-abc' không parse được sang int32>`; Seed DB: User 2001 có NotificationId=501 (`IsRead=false`), User 2002 có NotificationId=601 (`IsRead=false`). |
| 8 | **Kết quả mong đợi** | HTTP 401 Unauthorized với body `ApiResponse.Fail("Unauthorized.")` do `int.TryParse` trả `false`; không ném FormatException 500. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: Program.cs (AddJwtBearer/OnMessageReceived); NotificationsController.TryGetUserId. Xác minh an toàn kiểu dữ liệu khi đọc claim định danh. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 9. NOT-INBOX-0009 — Lấy toàn bộ danh sách thông báo — Xác thực JWT: Truyền JWT qua query ?access_token= trên REST endpoint [NOT-INBOX-0009]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 9 |
| 2 | **ID/Mã kiểm thử** | NOT-INBOX-0009 |
| 3 | **Tên kiểm thử** | Lấy toàn bộ danh sách thông báo — Xác thực JWT: Truyền JWT qua query ?access_token= trên REST endpoint [NOT-INBOX-0009] |
| 4 | **Mô tả kiểm thử** | Kiểm tra cơ chế xác thực JWT và trích xuất `userId` tại `GET /api/notifications` trong tình huống: Truyền JWT qua query ?access_token= trên REST endpoint. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho NotificationService (ASP.NET Core 8 TestServer/Kestrel); SQL database riêng (NotificationDbContext) được reset sạch trước mỗi case; JWT Bearer cấu hình Issuer='JamesThewApi-Test', Audience='JamesThewClient-Test', ClockSkew=00:00:00, khóa ký đối xứng >= 32 byte chỉ dùng cho QA; SignalR IHubContext<NotificationsHub>, IFirebaseMessagingTransport và IEmailDispatcher gắn spy/stub kiểm soát được; tuyệt đối không dùng credential production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp dữ liệu nền: Seed NotificationId=501 (UserId=2001, IsRead=false, Title='VIP Alert') và NotificationId=601 (UserId=2002, IsRead=false). 2) Thiết lập header xác thực cho request: Không gửi header Authorization; gắn `?access_token=<JWT hợp lệ User 2001>` vào URL REST `/api/notifications...`; chụp snapshot bảng Notifications/DeviceTokens/Schedules trước thao tác. 3) Gửi HTTP request `GET /api/notifications?access_token=VALID_JWT_2001` với dữ liệu: Không có request body. 4) Thu thập HTTP status code, header phản hồi và parse body JSON theo cấu trúc `ApiResponse<T>` (`success`, `message`, `data`). 5) Truy vấn lại DB và kiểm tra spy SignalR/FCM/SMTP: Đối chiếu trạng thái `IsRead` của NotificationId=501 và 601 với kỳ vọng xác thực. 6) Lưu bằng chứng kiểm thử đã che (mask) chuỗi JWT, device token và địa chỉ email nhạy cảm. |
| 7 | **Dữ liệu để kiểm thử** | Route: `GET /api/notifications`; Auth: `Không gửi header Authorization; gắn `?access_token=<JWT hợp lệ User 2001>` vào URL REST `/api/notifications...``; Seed DB: User 2001 có NotificationId=501 (`IsRead=false`), User 2002 có NotificationId=601 (`IsRead=false`). |
| 8 | **Kết quả mong đợi** | HTTP 401 Unauthorized vì `OnMessageReceived` trong `Program.cs` chỉ đọc `access_token` khi path bắt đầu bằng `/hub/notifications`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: Program.cs (AddJwtBearer/OnMessageReceived); NotificationsController.TryGetUserId. Ngăn rò rỉ token qua URL/access log trên các API REST thông thường. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 10. NOT-INBOX-0010 — Lấy toàn bộ danh sách thông báo — Xác thực JWT: JWT hợp lệ chỉ dùng claim chuẩn OIDC `sub` (không có ClaimTypes.NameIdentifier) [NOT-INBOX-0010]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 10 |
| 2 | **ID/Mã kiểm thử** | NOT-INBOX-0010 |
| 3 | **Tên kiểm thử** | Lấy toàn bộ danh sách thông báo — Xác thực JWT: JWT hợp lệ chỉ dùng claim chuẩn OIDC `sub` (không có ClaimTypes.NameIdentifier) [NOT-INBOX-0010] |
| 4 | **Mô tả kiểm thử** | Kiểm tra cơ chế xác thực JWT và trích xuất `userId` tại `GET /api/notifications` trong tình huống: JWT hợp lệ chỉ dùng claim chuẩn OIDC `sub` (không có ClaimTypes.NameIdentifier). |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho NotificationService (ASP.NET Core 8 TestServer/Kestrel); SQL database riêng (NotificationDbContext) được reset sạch trước mỗi case; JWT Bearer cấu hình Issuer='JamesThewApi-Test', Audience='JamesThewClient-Test', ClockSkew=00:00:00, khóa ký đối xứng >= 32 byte chỉ dùng cho QA; SignalR IHubContext<NotificationsHub>, IFirebaseMessagingTransport và IEmailDispatcher gắn spy/stub kiểm soát được; tuyệt đối không dùng credential production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp dữ liệu nền: Seed NotificationId=501 (UserId=2001, IsRead=false, Title='VIP Alert') và NotificationId=601 (UserId=2002, IsRead=false). 2) Thiết lập header xác thực cho request: Authorization: Bearer <JWT hợp lệ có sub='2001', role='MEMBER', không gắn claim XML NameIdentifier>; chụp snapshot bảng Notifications/DeviceTokens/Schedules trước thao tác. 3) Gửi HTTP request `GET /api/notifications` với dữ liệu: Không có request body. 4) Thu thập HTTP status code, header phản hồi và parse body JSON theo cấu trúc `ApiResponse<T>` (`success`, `message`, `data`). 5) Truy vấn lại DB và kiểm tra spy SignalR/FCM/SMTP: Đối chiếu trạng thái `IsRead` của NotificationId=501 và 601 với kỳ vọng xác thực. 6) Lưu bằng chứng kiểm thử đã che (mask) chuỗi JWT, device token và địa chỉ email nhạy cảm. |
| 7 | **Dữ liệu để kiểm thử** | Route: `GET /api/notifications`; Auth: `Authorization: Bearer <JWT hợp lệ có sub='2001', role='MEMBER', không gắn claim XML NameIdentifier>`; Seed DB: User 2001 có NotificationId=501 (`IsRead=false`), User 2002 có NotificationId=601 (`IsRead=false`). |
| 8 | **Kết quả mong đợi** | HTTP 200 OK; `TryGetUserId` fallback sang `User.FindFirst("sub")` thành công, trả/cập nhật đúng dữ liệu của UserId=2001. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: Program.cs (AddJwtBearer/OnMessageReceived); NotificationsController.TryGetUserId. Đảm bảo tương thích cả token phát hành theo chuẩn OIDC `sub` lẫn .NET `ClaimTypes.NameIdentifier`. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 11. NOT-INBOX-0011 — Lấy tóm tắt chuông thông báo (summary) — Xác thực JWT: Không gửi header Authorization [NOT-INBOX-0011]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 11 |
| 2 | **ID/Mã kiểm thử** | NOT-INBOX-0011 |
| 3 | **Tên kiểm thử** | Lấy tóm tắt chuông thông báo (summary) — Xác thực JWT: Không gửi header Authorization [NOT-INBOX-0011] |
| 4 | **Mô tả kiểm thử** | Kiểm tra cơ chế xác thực JWT và trích xuất `userId` tại `GET /api/notifications/summary` trong tình huống: Không gửi header Authorization. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho NotificationService (ASP.NET Core 8 TestServer/Kestrel); SQL database riêng (NotificationDbContext) được reset sạch trước mỗi case; JWT Bearer cấu hình Issuer='JamesThewApi-Test', Audience='JamesThewClient-Test', ClockSkew=00:00:00, khóa ký đối xứng >= 32 byte chỉ dùng cho QA; SignalR IHubContext<NotificationsHub>, IFirebaseMessagingTransport và IEmailDispatcher gắn spy/stub kiểm soát được; tuyệt đối không dùng credential production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp dữ liệu nền: Seed NotificationId=501 (UserId=2001, IsRead=false, Title='VIP Alert') và NotificationId=601 (UserId=2002, IsRead=false). 2) Thiết lập header xác thực cho request: Bỏ trống header Authorization; chụp snapshot bảng Notifications/DeviceTokens/Schedules trước thao tác. 3) Gửi HTTP request `GET /api/notifications/summary` với dữ liệu: Không có request body. 4) Thu thập HTTP status code, header phản hồi và parse body JSON theo cấu trúc `ApiResponse<T>` (`success`, `message`, `data`). 5) Truy vấn lại DB và kiểm tra spy SignalR/FCM/SMTP: Đối chiếu trạng thái `IsRead` của NotificationId=501 và 601 với kỳ vọng xác thực. 6) Lưu bằng chứng kiểm thử đã che (mask) chuỗi JWT, device token và địa chỉ email nhạy cảm. |
| 7 | **Dữ liệu để kiểm thử** | Route: `GET /api/notifications/summary`; Auth: `Bỏ trống header Authorization`; Seed DB: User 2001 có NotificationId=501 (`IsRead=false`), User 2002 có NotificationId=601 (`IsRead=false`). |
| 8 | **Kết quả mong đợi** | HTTP 401 Unauthorized từ tầng JwtBearer middleware; không đi vào action controller; bảng Notifications giữ nguyên trạng thái `IsRead=false`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: Program.cs (AddJwtBearer/OnMessageReceived); NotificationsController.TryGetUserId. Kiểm tra chặn truy cập ẩn danh nhờ `[Authorize]` ở cấp `NotificationsController`. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 12. NOT-INBOX-0012 — Lấy tóm tắt chuông thông báo (summary) — Xác thực JWT: Sai scheme Authorization (Basic thay vì Bearer) [NOT-INBOX-0012]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 12 |
| 2 | **ID/Mã kiểm thử** | NOT-INBOX-0012 |
| 3 | **Tên kiểm thử** | Lấy tóm tắt chuông thông báo (summary) — Xác thực JWT: Sai scheme Authorization (Basic thay vì Bearer) [NOT-INBOX-0012] |
| 4 | **Mô tả kiểm thử** | Kiểm tra cơ chế xác thực JWT và trích xuất `userId` tại `GET /api/notifications/summary` trong tình huống: Sai scheme Authorization (Basic thay vì Bearer). |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho NotificationService (ASP.NET Core 8 TestServer/Kestrel); SQL database riêng (NotificationDbContext) được reset sạch trước mỗi case; JWT Bearer cấu hình Issuer='JamesThewApi-Test', Audience='JamesThewClient-Test', ClockSkew=00:00:00, khóa ký đối xứng >= 32 byte chỉ dùng cho QA; SignalR IHubContext<NotificationsHub>, IFirebaseMessagingTransport và IEmailDispatcher gắn spy/stub kiểm soát được; tuyệt đối không dùng credential production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp dữ liệu nền: Seed NotificationId=501 (UserId=2001, IsRead=false, Title='VIP Alert') và NotificationId=601 (UserId=2002, IsRead=false). 2) Thiết lập header xác thực cho request: Authorization: Basic dXNlcjIwMDE6cGFzcw==; chụp snapshot bảng Notifications/DeviceTokens/Schedules trước thao tác. 3) Gửi HTTP request `GET /api/notifications/summary` với dữ liệu: Không có request body. 4) Thu thập HTTP status code, header phản hồi và parse body JSON theo cấu trúc `ApiResponse<T>` (`success`, `message`, `data`). 5) Truy vấn lại DB và kiểm tra spy SignalR/FCM/SMTP: Đối chiếu trạng thái `IsRead` của NotificationId=501 và 601 với kỳ vọng xác thực. 6) Lưu bằng chứng kiểm thử đã che (mask) chuỗi JWT, device token và địa chỉ email nhạy cảm. |
| 7 | **Dữ liệu để kiểm thử** | Route: `GET /api/notifications/summary`; Auth: `Authorization: Basic dXNlcjIwMDE6cGFzcw==`; Seed DB: User 2001 có NotificationId=501 (`IsRead=false`), User 2002 có NotificationId=601 (`IsRead=false`). |
| 8 | **Kết quả mong đợi** | HTTP 401 Unauthorized; không tạo ClaimsPrincipal hợp lệ; dữ liệu thông báo của User 2001 không bị đọc hoặc cập nhật. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: Program.cs (AddJwtBearer/OnMessageReceived); NotificationsController.TryGetUserId. Đảm bảo chỉ `JwtBearerDefaults.AuthenticationScheme` được chấp nhận. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 13. NOT-INBOX-0013 — Lấy tóm tắt chuông thông báo (summary) — Xác thực JWT: JWT hết hạn đúng biên giây (ClockSkew = 0) [NOT-INBOX-0013]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 13 |
| 2 | **ID/Mã kiểm thử** | NOT-INBOX-0013 |
| 3 | **Tên kiểm thử** | Lấy tóm tắt chuông thông báo (summary) — Xác thực JWT: JWT hết hạn đúng biên giây (ClockSkew = 0) [NOT-INBOX-0013] |
| 4 | **Mô tả kiểm thử** | Kiểm tra cơ chế xác thực JWT và trích xuất `userId` tại `GET /api/notifications/summary` trong tình huống: JWT hết hạn đúng biên giây (ClockSkew = 0). |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho NotificationService (ASP.NET Core 8 TestServer/Kestrel); SQL database riêng (NotificationDbContext) được reset sạch trước mỗi case; JWT Bearer cấu hình Issuer='JamesThewApi-Test', Audience='JamesThewClient-Test', ClockSkew=00:00:00, khóa ký đối xứng >= 32 byte chỉ dùng cho QA; SignalR IHubContext<NotificationsHub>, IFirebaseMessagingTransport và IEmailDispatcher gắn spy/stub kiểm soát được; tuyệt đối không dùng credential production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp dữ liệu nền: Seed NotificationId=501 (UserId=2001, IsRead=false, Title='VIP Alert') và NotificationId=601 (UserId=2002, IsRead=false). 2) Thiết lập header xác thực cho request: Authorization: Bearer <JWT của User 2001 có exp = fixedUtcNow - 1s>; chụp snapshot bảng Notifications/DeviceTokens/Schedules trước thao tác. 3) Gửi HTTP request `GET /api/notifications/summary` với dữ liệu: Không có request body. 4) Thu thập HTTP status code, header phản hồi và parse body JSON theo cấu trúc `ApiResponse<T>` (`success`, `message`, `data`). 5) Truy vấn lại DB và kiểm tra spy SignalR/FCM/SMTP: Đối chiếu trạng thái `IsRead` của NotificationId=501 và 601 với kỳ vọng xác thực. 6) Lưu bằng chứng kiểm thử đã che (mask) chuỗi JWT, device token và địa chỉ email nhạy cảm. |
| 7 | **Dữ liệu để kiểm thử** | Route: `GET /api/notifications/summary`; Auth: `Authorization: Bearer <JWT của User 2001 có exp = fixedUtcNow - 1s>`; Seed DB: User 2001 có NotificationId=501 (`IsRead=false`), User 2002 có NotificationId=601 (`IsRead=false`). |
| 8 | **Kết quả mong đợi** | HTTP 401 Unauthorized ngay tại biên hết hạn vì `Program.cs` đặt `ClockSkew = TimeSpan.Zero`; không trả dữ liệu cũ. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: Program.cs (AddJwtBearer/OnMessageReceived); NotificationsController.TryGetUserId. Xác nhận không có cửa sổ ân hạn 5 phút mặc định của ASP.NET Core. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 14. NOT-INBOX-0014 — Lấy tóm tắt chuông thông báo (summary) — Xác thực JWT: JWT bị sửa chữ ký HMAC [NOT-INBOX-0014]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 14 |
| 2 | **ID/Mã kiểm thử** | NOT-INBOX-0014 |
| 3 | **Tên kiểm thử** | Lấy tóm tắt chuông thông báo (summary) — Xác thực JWT: JWT bị sửa chữ ký HMAC [NOT-INBOX-0014] |
| 4 | **Mô tả kiểm thử** | Kiểm tra cơ chế xác thực JWT và trích xuất `userId` tại `GET /api/notifications/summary` trong tình huống: JWT bị sửa chữ ký HMAC. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho NotificationService (ASP.NET Core 8 TestServer/Kestrel); SQL database riêng (NotificationDbContext) được reset sạch trước mỗi case; JWT Bearer cấu hình Issuer='JamesThewApi-Test', Audience='JamesThewClient-Test', ClockSkew=00:00:00, khóa ký đối xứng >= 32 byte chỉ dùng cho QA; SignalR IHubContext<NotificationsHub>, IFirebaseMessagingTransport và IEmailDispatcher gắn spy/stub kiểm soát được; tuyệt đối không dùng credential production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp dữ liệu nền: Seed NotificationId=501 (UserId=2001, IsRead=false, Title='VIP Alert') và NotificationId=601 (UserId=2002, IsRead=false). 2) Thiết lập header xác thực cho request: Authorization: Bearer <JWT User 2001 bị thay đổi ký tự cuối phần signature>; chụp snapshot bảng Notifications/DeviceTokens/Schedules trước thao tác. 3) Gửi HTTP request `GET /api/notifications/summary` với dữ liệu: Không có request body. 4) Thu thập HTTP status code, header phản hồi và parse body JSON theo cấu trúc `ApiResponse<T>` (`success`, `message`, `data`). 5) Truy vấn lại DB và kiểm tra spy SignalR/FCM/SMTP: Đối chiếu trạng thái `IsRead` của NotificationId=501 và 601 với kỳ vọng xác thực. 6) Lưu bằng chứng kiểm thử đã che (mask) chuỗi JWT, device token và địa chỉ email nhạy cảm. |
| 7 | **Dữ liệu để kiểm thử** | Route: `GET /api/notifications/summary`; Auth: `Authorization: Bearer <JWT User 2001 bị thay đổi ký tự cuối phần signature>`; Seed DB: User 2001 có NotificationId=501 (`IsRead=false`), User 2002 có NotificationId=601 (`IsRead=false`). |
| 8 | **Kết quả mong đợi** | HTTP 401 Unauthorized do `ValidateIssuerSigningKey=true`; DB không phát sinh thay đổi. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: Program.cs (AddJwtBearer/OnMessageReceived); NotificationsController.TryGetUserId. Ngăn giả mạo token để đọc trộm hộp thư thông báo người khác. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 15. NOT-INBOX-0015 — Lấy tóm tắt chuông thông báo (summary) — Xác thực JWT: JWT sai Issuer [NOT-INBOX-0015]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 15 |
| 2 | **ID/Mã kiểm thử** | NOT-INBOX-0015 |
| 3 | **Tên kiểm thử** | Lấy tóm tắt chuông thông báo (summary) — Xác thực JWT: JWT sai Issuer [NOT-INBOX-0015] |
| 4 | **Mô tả kiểm thử** | Kiểm tra cơ chế xác thực JWT và trích xuất `userId` tại `GET /api/notifications/summary` trong tình huống: JWT sai Issuer. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho NotificationService (ASP.NET Core 8 TestServer/Kestrel); SQL database riêng (NotificationDbContext) được reset sạch trước mỗi case; JWT Bearer cấu hình Issuer='JamesThewApi-Test', Audience='JamesThewClient-Test', ClockSkew=00:00:00, khóa ký đối xứng >= 32 byte chỉ dùng cho QA; SignalR IHubContext<NotificationsHub>, IFirebaseMessagingTransport và IEmailDispatcher gắn spy/stub kiểm soát được; tuyệt đối không dùng credential production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp dữ liệu nền: Seed NotificationId=501 (UserId=2001, IsRead=false, Title='VIP Alert') và NotificationId=601 (UserId=2002, IsRead=false). 2) Thiết lập header xác thực cho request: Authorization: Bearer <JWT ký đúng key nhưng iss='OtherServiceIssuer'>; chụp snapshot bảng Notifications/DeviceTokens/Schedules trước thao tác. 3) Gửi HTTP request `GET /api/notifications/summary` với dữ liệu: Không có request body. 4) Thu thập HTTP status code, header phản hồi và parse body JSON theo cấu trúc `ApiResponse<T>` (`success`, `message`, `data`). 5) Truy vấn lại DB và kiểm tra spy SignalR/FCM/SMTP: Đối chiếu trạng thái `IsRead` của NotificationId=501 và 601 với kỳ vọng xác thực. 6) Lưu bằng chứng kiểm thử đã che (mask) chuỗi JWT, device token và địa chỉ email nhạy cảm. |
| 7 | **Dữ liệu để kiểm thử** | Route: `GET /api/notifications/summary`; Auth: `Authorization: Bearer <JWT ký đúng key nhưng iss='OtherServiceIssuer'>`; Seed DB: User 2001 có NotificationId=501 (`IsRead=false`), User 2002 có NotificationId=601 (`IsRead=false`). |
| 8 | **Kết quả mong đợi** | HTTP 401 Unauthorized do `ValidateIssuer=true` không khớp `ValidIssuer`; không lộ thông báo. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: Program.cs (AddJwtBearer/OnMessageReceived); NotificationsController.TryGetUserId. Bảo vệ biên xác thực liên dịch vụ. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 16. NOT-INBOX-0016 — Lấy tóm tắt chuông thông báo (summary) — Xác thực JWT: JWT sai Audience [NOT-INBOX-0016]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 16 |
| 2 | **ID/Mã kiểm thử** | NOT-INBOX-0016 |
| 3 | **Tên kiểm thử** | Lấy tóm tắt chuông thông báo (summary) — Xác thực JWT: JWT sai Audience [NOT-INBOX-0016] |
| 4 | **Mô tả kiểm thử** | Kiểm tra cơ chế xác thực JWT và trích xuất `userId` tại `GET /api/notifications/summary` trong tình huống: JWT sai Audience. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho NotificationService (ASP.NET Core 8 TestServer/Kestrel); SQL database riêng (NotificationDbContext) được reset sạch trước mỗi case; JWT Bearer cấu hình Issuer='JamesThewApi-Test', Audience='JamesThewClient-Test', ClockSkew=00:00:00, khóa ký đối xứng >= 32 byte chỉ dùng cho QA; SignalR IHubContext<NotificationsHub>, IFirebaseMessagingTransport và IEmailDispatcher gắn spy/stub kiểm soát được; tuyệt đối không dùng credential production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp dữ liệu nền: Seed NotificationId=501 (UserId=2001, IsRead=false, Title='VIP Alert') và NotificationId=601 (UserId=2002, IsRead=false). 2) Thiết lập header xác thực cho request: Authorization: Bearer <JWT ký đúng key, đúng iss nhưng aud='MobileInternalInvalid'>; chụp snapshot bảng Notifications/DeviceTokens/Schedules trước thao tác. 3) Gửi HTTP request `GET /api/notifications/summary` với dữ liệu: Không có request body. 4) Thu thập HTTP status code, header phản hồi và parse body JSON theo cấu trúc `ApiResponse<T>` (`success`, `message`, `data`). 5) Truy vấn lại DB và kiểm tra spy SignalR/FCM/SMTP: Đối chiếu trạng thái `IsRead` của NotificationId=501 và 601 với kỳ vọng xác thực. 6) Lưu bằng chứng kiểm thử đã che (mask) chuỗi JWT, device token và địa chỉ email nhạy cảm. |
| 7 | **Dữ liệu để kiểm thử** | Route: `GET /api/notifications/summary`; Auth: `Authorization: Bearer <JWT ký đúng key, đúng iss nhưng aud='MobileInternalInvalid'>`; Seed DB: User 2001 có NotificationId=501 (`IsRead=false`), User 2002 có NotificationId=601 (`IsRead=false`). |
| 8 | **Kết quả mong đợi** | HTTP 401 Unauthorized do `ValidateAudience=true`; DB giữ nguyên. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: Program.cs (AddJwtBearer/OnMessageReceived); NotificationsController.TryGetUserId. Đảm bảo token sai đối tượng nhận bị từ chối. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 17. NOT-INBOX-0017 — Lấy tóm tắt chuông thông báo (summary) — Xác thực JWT: JWT hợp lệ chữ ký nhưng thiếu cả NameIdentifier và sub [NOT-INBOX-0017]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 17 |
| 2 | **ID/Mã kiểm thử** | NOT-INBOX-0017 |
| 3 | **Tên kiểm thử** | Lấy tóm tắt chuông thông báo (summary) — Xác thực JWT: JWT hợp lệ chữ ký nhưng thiếu cả NameIdentifier và sub [NOT-INBOX-0017] |
| 4 | **Mô tả kiểm thử** | Kiểm tra cơ chế xác thực JWT và trích xuất `userId` tại `GET /api/notifications/summary` trong tình huống: JWT hợp lệ chữ ký nhưng thiếu cả NameIdentifier và sub. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho NotificationService (ASP.NET Core 8 TestServer/Kestrel); SQL database riêng (NotificationDbContext) được reset sạch trước mỗi case; JWT Bearer cấu hình Issuer='JamesThewApi-Test', Audience='JamesThewClient-Test', ClockSkew=00:00:00, khóa ký đối xứng >= 32 byte chỉ dùng cho QA; SignalR IHubContext<NotificationsHub>, IFirebaseMessagingTransport và IEmailDispatcher gắn spy/stub kiểm soát được; tuyệt đối không dùng credential production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp dữ liệu nền: Seed NotificationId=501 (UserId=2001, IsRead=false, Title='VIP Alert') và NotificationId=601 (UserId=2002, IsRead=false). 2) Thiết lập header xác thực cho request: Authorization: Bearer <JWT chỉ chứa claim role='MEMBER', email='m1@example.test', không có nameid/sub>; chụp snapshot bảng Notifications/DeviceTokens/Schedules trước thao tác. 3) Gửi HTTP request `GET /api/notifications/summary` với dữ liệu: Không có request body. 4) Thu thập HTTP status code, header phản hồi và parse body JSON theo cấu trúc `ApiResponse<T>` (`success`, `message`, `data`). 5) Truy vấn lại DB và kiểm tra spy SignalR/FCM/SMTP: Đối chiếu trạng thái `IsRead` của NotificationId=501 và 601 với kỳ vọng xác thực. 6) Lưu bằng chứng kiểm thử đã che (mask) chuỗi JWT, device token và địa chỉ email nhạy cảm. |
| 7 | **Dữ liệu để kiểm thử** | Route: `GET /api/notifications/summary`; Auth: `Authorization: Bearer <JWT chỉ chứa claim role='MEMBER', email='m1@example.test', không có nameid/sub>`; Seed DB: User 2001 có NotificationId=501 (`IsRead=false`), User 2002 có NotificationId=601 (`IsRead=false`). |
| 8 | **Kết quả mong đợi** | Middleware cho qua nhưng `TryGetUserId` thất bại -> HTTP 401 Unauthorized kèm JSON `{"success":false,"message":"Unauthorized."}`; DB không đổi. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: Program.cs (AddJwtBearer/OnMessageReceived); NotificationsController.TryGetUserId. Kiểm tra nhánh phòng thủ `if (!TryGetUserId(out var userId))` trong `NotificationsController`. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 18. NOT-INBOX-0018 — Lấy tóm tắt chuông thông báo (summary) — Xác thực JWT: JWT có claim sub không phải số nguyên [NOT-INBOX-0018]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 18 |
| 2 | **ID/Mã kiểm thử** | NOT-INBOX-0018 |
| 3 | **Tên kiểm thử** | Lấy tóm tắt chuông thông báo (summary) — Xác thực JWT: JWT có claim sub không phải số nguyên [NOT-INBOX-0018] |
| 4 | **Mô tả kiểm thử** | Kiểm tra cơ chế xác thực JWT và trích xuất `userId` tại `GET /api/notifications/summary` trong tình huống: JWT có claim sub không phải số nguyên. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho NotificationService (ASP.NET Core 8 TestServer/Kestrel); SQL database riêng (NotificationDbContext) được reset sạch trước mỗi case; JWT Bearer cấu hình Issuer='JamesThewApi-Test', Audience='JamesThewClient-Test', ClockSkew=00:00:00, khóa ký đối xứng >= 32 byte chỉ dùng cho QA; SignalR IHubContext<NotificationsHub>, IFirebaseMessagingTransport và IEmailDispatcher gắn spy/stub kiểm soát được; tuyệt đối không dùng credential production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp dữ liệu nền: Seed NotificationId=501 (UserId=2001, IsRead=false, Title='VIP Alert') và NotificationId=601 (UserId=2002, IsRead=false). 2) Thiết lập header xác thực cho request: Authorization: Bearer <JWT có sub='usr-uuid-abc' không parse được sang int32>; chụp snapshot bảng Notifications/DeviceTokens/Schedules trước thao tác. 3) Gửi HTTP request `GET /api/notifications/summary` với dữ liệu: Không có request body. 4) Thu thập HTTP status code, header phản hồi và parse body JSON theo cấu trúc `ApiResponse<T>` (`success`, `message`, `data`). 5) Truy vấn lại DB và kiểm tra spy SignalR/FCM/SMTP: Đối chiếu trạng thái `IsRead` của NotificationId=501 và 601 với kỳ vọng xác thực. 6) Lưu bằng chứng kiểm thử đã che (mask) chuỗi JWT, device token và địa chỉ email nhạy cảm. |
| 7 | **Dữ liệu để kiểm thử** | Route: `GET /api/notifications/summary`; Auth: `Authorization: Bearer <JWT có sub='usr-uuid-abc' không parse được sang int32>`; Seed DB: User 2001 có NotificationId=501 (`IsRead=false`), User 2002 có NotificationId=601 (`IsRead=false`). |
| 8 | **Kết quả mong đợi** | HTTP 401 Unauthorized với body `ApiResponse.Fail("Unauthorized.")` do `int.TryParse` trả `false`; không ném FormatException 500. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: Program.cs (AddJwtBearer/OnMessageReceived); NotificationsController.TryGetUserId. Xác minh an toàn kiểu dữ liệu khi đọc claim định danh. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 19. NOT-INBOX-0019 — Lấy tóm tắt chuông thông báo (summary) — Xác thực JWT: Truyền JWT qua query ?access_token= trên REST endpoint [NOT-INBOX-0019]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 19 |
| 2 | **ID/Mã kiểm thử** | NOT-INBOX-0019 |
| 3 | **Tên kiểm thử** | Lấy tóm tắt chuông thông báo (summary) — Xác thực JWT: Truyền JWT qua query ?access_token= trên REST endpoint [NOT-INBOX-0019] |
| 4 | **Mô tả kiểm thử** | Kiểm tra cơ chế xác thực JWT và trích xuất `userId` tại `GET /api/notifications/summary` trong tình huống: Truyền JWT qua query ?access_token= trên REST endpoint. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho NotificationService (ASP.NET Core 8 TestServer/Kestrel); SQL database riêng (NotificationDbContext) được reset sạch trước mỗi case; JWT Bearer cấu hình Issuer='JamesThewApi-Test', Audience='JamesThewClient-Test', ClockSkew=00:00:00, khóa ký đối xứng >= 32 byte chỉ dùng cho QA; SignalR IHubContext<NotificationsHub>, IFirebaseMessagingTransport và IEmailDispatcher gắn spy/stub kiểm soát được; tuyệt đối không dùng credential production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp dữ liệu nền: Seed NotificationId=501 (UserId=2001, IsRead=false, Title='VIP Alert') và NotificationId=601 (UserId=2002, IsRead=false). 2) Thiết lập header xác thực cho request: Không gửi header Authorization; gắn `?access_token=<JWT hợp lệ User 2001>` vào URL REST `/api/notifications...`; chụp snapshot bảng Notifications/DeviceTokens/Schedules trước thao tác. 3) Gửi HTTP request `GET /api/notifications/summary?access_token=VALID_JWT_2001` với dữ liệu: Không có request body. 4) Thu thập HTTP status code, header phản hồi và parse body JSON theo cấu trúc `ApiResponse<T>` (`success`, `message`, `data`). 5) Truy vấn lại DB và kiểm tra spy SignalR/FCM/SMTP: Đối chiếu trạng thái `IsRead` của NotificationId=501 và 601 với kỳ vọng xác thực. 6) Lưu bằng chứng kiểm thử đã che (mask) chuỗi JWT, device token và địa chỉ email nhạy cảm. |
| 7 | **Dữ liệu để kiểm thử** | Route: `GET /api/notifications/summary`; Auth: `Không gửi header Authorization; gắn `?access_token=<JWT hợp lệ User 2001>` vào URL REST `/api/notifications...``; Seed DB: User 2001 có NotificationId=501 (`IsRead=false`), User 2002 có NotificationId=601 (`IsRead=false`). |
| 8 | **Kết quả mong đợi** | HTTP 401 Unauthorized vì `OnMessageReceived` trong `Program.cs` chỉ đọc `access_token` khi path bắt đầu bằng `/hub/notifications`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: Program.cs (AddJwtBearer/OnMessageReceived); NotificationsController.TryGetUserId. Ngăn rò rỉ token qua URL/access log trên các API REST thông thường. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 20. NOT-INBOX-0020 — Lấy tóm tắt chuông thông báo (summary) — Xác thực JWT: JWT hợp lệ chỉ dùng claim chuẩn OIDC `sub` (không có ClaimTypes.NameIdentifier) [NOT-INBOX-0020]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 20 |
| 2 | **ID/Mã kiểm thử** | NOT-INBOX-0020 |
| 3 | **Tên kiểm thử** | Lấy tóm tắt chuông thông báo (summary) — Xác thực JWT: JWT hợp lệ chỉ dùng claim chuẩn OIDC `sub` (không có ClaimTypes.NameIdentifier) [NOT-INBOX-0020] |
| 4 | **Mô tả kiểm thử** | Kiểm tra cơ chế xác thực JWT và trích xuất `userId` tại `GET /api/notifications/summary` trong tình huống: JWT hợp lệ chỉ dùng claim chuẩn OIDC `sub` (không có ClaimTypes.NameIdentifier). |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho NotificationService (ASP.NET Core 8 TestServer/Kestrel); SQL database riêng (NotificationDbContext) được reset sạch trước mỗi case; JWT Bearer cấu hình Issuer='JamesThewApi-Test', Audience='JamesThewClient-Test', ClockSkew=00:00:00, khóa ký đối xứng >= 32 byte chỉ dùng cho QA; SignalR IHubContext<NotificationsHub>, IFirebaseMessagingTransport và IEmailDispatcher gắn spy/stub kiểm soát được; tuyệt đối không dùng credential production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp dữ liệu nền: Seed NotificationId=501 (UserId=2001, IsRead=false, Title='VIP Alert') và NotificationId=601 (UserId=2002, IsRead=false). 2) Thiết lập header xác thực cho request: Authorization: Bearer <JWT hợp lệ có sub='2001', role='MEMBER', không gắn claim XML NameIdentifier>; chụp snapshot bảng Notifications/DeviceTokens/Schedules trước thao tác. 3) Gửi HTTP request `GET /api/notifications/summary` với dữ liệu: Không có request body. 4) Thu thập HTTP status code, header phản hồi và parse body JSON theo cấu trúc `ApiResponse<T>` (`success`, `message`, `data`). 5) Truy vấn lại DB và kiểm tra spy SignalR/FCM/SMTP: Đối chiếu trạng thái `IsRead` của NotificationId=501 và 601 với kỳ vọng xác thực. 6) Lưu bằng chứng kiểm thử đã che (mask) chuỗi JWT, device token và địa chỉ email nhạy cảm. |
| 7 | **Dữ liệu để kiểm thử** | Route: `GET /api/notifications/summary`; Auth: `Authorization: Bearer <JWT hợp lệ có sub='2001', role='MEMBER', không gắn claim XML NameIdentifier>`; Seed DB: User 2001 có NotificationId=501 (`IsRead=false`), User 2002 có NotificationId=601 (`IsRead=false`). |
| 8 | **Kết quả mong đợi** | HTTP 200 OK; `TryGetUserId` fallback sang `User.FindFirst("sub")` thành công, trả/cập nhật đúng dữ liệu của UserId=2001. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: Program.cs (AddJwtBearer/OnMessageReceived); NotificationsController.TryGetUserId. Đảm bảo tương thích cả token phát hành theo chuẩn OIDC `sub` lẫn .NET `ClaimTypes.NameIdentifier`. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 21. NOT-INBOX-0021 — Lấy số lượng thông báo chưa đọc — Xác thực JWT: Không gửi header Authorization [NOT-INBOX-0021]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 21 |
| 2 | **ID/Mã kiểm thử** | NOT-INBOX-0021 |
| 3 | **Tên kiểm thử** | Lấy số lượng thông báo chưa đọc — Xác thực JWT: Không gửi header Authorization [NOT-INBOX-0021] |
| 4 | **Mô tả kiểm thử** | Kiểm tra cơ chế xác thực JWT và trích xuất `userId` tại `GET /api/notifications/unread-count` trong tình huống: Không gửi header Authorization. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho NotificationService (ASP.NET Core 8 TestServer/Kestrel); SQL database riêng (NotificationDbContext) được reset sạch trước mỗi case; JWT Bearer cấu hình Issuer='JamesThewApi-Test', Audience='JamesThewClient-Test', ClockSkew=00:00:00, khóa ký đối xứng >= 32 byte chỉ dùng cho QA; SignalR IHubContext<NotificationsHub>, IFirebaseMessagingTransport và IEmailDispatcher gắn spy/stub kiểm soát được; tuyệt đối không dùng credential production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp dữ liệu nền: Seed NotificationId=501 (UserId=2001, IsRead=false, Title='VIP Alert') và NotificationId=601 (UserId=2002, IsRead=false). 2) Thiết lập header xác thực cho request: Bỏ trống header Authorization; chụp snapshot bảng Notifications/DeviceTokens/Schedules trước thao tác. 3) Gửi HTTP request `GET /api/notifications/unread-count` với dữ liệu: Không có request body. 4) Thu thập HTTP status code, header phản hồi và parse body JSON theo cấu trúc `ApiResponse<T>` (`success`, `message`, `data`). 5) Truy vấn lại DB và kiểm tra spy SignalR/FCM/SMTP: Đối chiếu trạng thái `IsRead` của NotificationId=501 và 601 với kỳ vọng xác thực. 6) Lưu bằng chứng kiểm thử đã che (mask) chuỗi JWT, device token và địa chỉ email nhạy cảm. |
| 7 | **Dữ liệu để kiểm thử** | Route: `GET /api/notifications/unread-count`; Auth: `Bỏ trống header Authorization`; Seed DB: User 2001 có NotificationId=501 (`IsRead=false`), User 2002 có NotificationId=601 (`IsRead=false`). |
| 8 | **Kết quả mong đợi** | HTTP 401 Unauthorized từ tầng JwtBearer middleware; không đi vào action controller; bảng Notifications giữ nguyên trạng thái `IsRead=false`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: Program.cs (AddJwtBearer/OnMessageReceived); NotificationsController.TryGetUserId. Kiểm tra chặn truy cập ẩn danh nhờ `[Authorize]` ở cấp `NotificationsController`. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 22. NOT-INBOX-0022 — Lấy số lượng thông báo chưa đọc — Xác thực JWT: Sai scheme Authorization (Basic thay vì Bearer) [NOT-INBOX-0022]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 22 |
| 2 | **ID/Mã kiểm thử** | NOT-INBOX-0022 |
| 3 | **Tên kiểm thử** | Lấy số lượng thông báo chưa đọc — Xác thực JWT: Sai scheme Authorization (Basic thay vì Bearer) [NOT-INBOX-0022] |
| 4 | **Mô tả kiểm thử** | Kiểm tra cơ chế xác thực JWT và trích xuất `userId` tại `GET /api/notifications/unread-count` trong tình huống: Sai scheme Authorization (Basic thay vì Bearer). |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho NotificationService (ASP.NET Core 8 TestServer/Kestrel); SQL database riêng (NotificationDbContext) được reset sạch trước mỗi case; JWT Bearer cấu hình Issuer='JamesThewApi-Test', Audience='JamesThewClient-Test', ClockSkew=00:00:00, khóa ký đối xứng >= 32 byte chỉ dùng cho QA; SignalR IHubContext<NotificationsHub>, IFirebaseMessagingTransport và IEmailDispatcher gắn spy/stub kiểm soát được; tuyệt đối không dùng credential production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp dữ liệu nền: Seed NotificationId=501 (UserId=2001, IsRead=false, Title='VIP Alert') và NotificationId=601 (UserId=2002, IsRead=false). 2) Thiết lập header xác thực cho request: Authorization: Basic dXNlcjIwMDE6cGFzcw==; chụp snapshot bảng Notifications/DeviceTokens/Schedules trước thao tác. 3) Gửi HTTP request `GET /api/notifications/unread-count` với dữ liệu: Không có request body. 4) Thu thập HTTP status code, header phản hồi và parse body JSON theo cấu trúc `ApiResponse<T>` (`success`, `message`, `data`). 5) Truy vấn lại DB và kiểm tra spy SignalR/FCM/SMTP: Đối chiếu trạng thái `IsRead` của NotificationId=501 và 601 với kỳ vọng xác thực. 6) Lưu bằng chứng kiểm thử đã che (mask) chuỗi JWT, device token và địa chỉ email nhạy cảm. |
| 7 | **Dữ liệu để kiểm thử** | Route: `GET /api/notifications/unread-count`; Auth: `Authorization: Basic dXNlcjIwMDE6cGFzcw==`; Seed DB: User 2001 có NotificationId=501 (`IsRead=false`), User 2002 có NotificationId=601 (`IsRead=false`). |
| 8 | **Kết quả mong đợi** | HTTP 401 Unauthorized; không tạo ClaimsPrincipal hợp lệ; dữ liệu thông báo của User 2001 không bị đọc hoặc cập nhật. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: Program.cs (AddJwtBearer/OnMessageReceived); NotificationsController.TryGetUserId. Đảm bảo chỉ `JwtBearerDefaults.AuthenticationScheme` được chấp nhận. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 23. NOT-INBOX-0023 — Lấy số lượng thông báo chưa đọc — Xác thực JWT: JWT hết hạn đúng biên giây (ClockSkew = 0) [NOT-INBOX-0023]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 23 |
| 2 | **ID/Mã kiểm thử** | NOT-INBOX-0023 |
| 3 | **Tên kiểm thử** | Lấy số lượng thông báo chưa đọc — Xác thực JWT: JWT hết hạn đúng biên giây (ClockSkew = 0) [NOT-INBOX-0023] |
| 4 | **Mô tả kiểm thử** | Kiểm tra cơ chế xác thực JWT và trích xuất `userId` tại `GET /api/notifications/unread-count` trong tình huống: JWT hết hạn đúng biên giây (ClockSkew = 0). |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho NotificationService (ASP.NET Core 8 TestServer/Kestrel); SQL database riêng (NotificationDbContext) được reset sạch trước mỗi case; JWT Bearer cấu hình Issuer='JamesThewApi-Test', Audience='JamesThewClient-Test', ClockSkew=00:00:00, khóa ký đối xứng >= 32 byte chỉ dùng cho QA; SignalR IHubContext<NotificationsHub>, IFirebaseMessagingTransport và IEmailDispatcher gắn spy/stub kiểm soát được; tuyệt đối không dùng credential production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp dữ liệu nền: Seed NotificationId=501 (UserId=2001, IsRead=false, Title='VIP Alert') và NotificationId=601 (UserId=2002, IsRead=false). 2) Thiết lập header xác thực cho request: Authorization: Bearer <JWT của User 2001 có exp = fixedUtcNow - 1s>; chụp snapshot bảng Notifications/DeviceTokens/Schedules trước thao tác. 3) Gửi HTTP request `GET /api/notifications/unread-count` với dữ liệu: Không có request body. 4) Thu thập HTTP status code, header phản hồi và parse body JSON theo cấu trúc `ApiResponse<T>` (`success`, `message`, `data`). 5) Truy vấn lại DB và kiểm tra spy SignalR/FCM/SMTP: Đối chiếu trạng thái `IsRead` của NotificationId=501 và 601 với kỳ vọng xác thực. 6) Lưu bằng chứng kiểm thử đã che (mask) chuỗi JWT, device token và địa chỉ email nhạy cảm. |
| 7 | **Dữ liệu để kiểm thử** | Route: `GET /api/notifications/unread-count`; Auth: `Authorization: Bearer <JWT của User 2001 có exp = fixedUtcNow - 1s>`; Seed DB: User 2001 có NotificationId=501 (`IsRead=false`), User 2002 có NotificationId=601 (`IsRead=false`). |
| 8 | **Kết quả mong đợi** | HTTP 401 Unauthorized ngay tại biên hết hạn vì `Program.cs` đặt `ClockSkew = TimeSpan.Zero`; không trả dữ liệu cũ. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: Program.cs (AddJwtBearer/OnMessageReceived); NotificationsController.TryGetUserId. Xác nhận không có cửa sổ ân hạn 5 phút mặc định của ASP.NET Core. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 24. NOT-INBOX-0024 — Lấy số lượng thông báo chưa đọc — Xác thực JWT: JWT bị sửa chữ ký HMAC [NOT-INBOX-0024]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 24 |
| 2 | **ID/Mã kiểm thử** | NOT-INBOX-0024 |
| 3 | **Tên kiểm thử** | Lấy số lượng thông báo chưa đọc — Xác thực JWT: JWT bị sửa chữ ký HMAC [NOT-INBOX-0024] |
| 4 | **Mô tả kiểm thử** | Kiểm tra cơ chế xác thực JWT và trích xuất `userId` tại `GET /api/notifications/unread-count` trong tình huống: JWT bị sửa chữ ký HMAC. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho NotificationService (ASP.NET Core 8 TestServer/Kestrel); SQL database riêng (NotificationDbContext) được reset sạch trước mỗi case; JWT Bearer cấu hình Issuer='JamesThewApi-Test', Audience='JamesThewClient-Test', ClockSkew=00:00:00, khóa ký đối xứng >= 32 byte chỉ dùng cho QA; SignalR IHubContext<NotificationsHub>, IFirebaseMessagingTransport và IEmailDispatcher gắn spy/stub kiểm soát được; tuyệt đối không dùng credential production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp dữ liệu nền: Seed NotificationId=501 (UserId=2001, IsRead=false, Title='VIP Alert') và NotificationId=601 (UserId=2002, IsRead=false). 2) Thiết lập header xác thực cho request: Authorization: Bearer <JWT User 2001 bị thay đổi ký tự cuối phần signature>; chụp snapshot bảng Notifications/DeviceTokens/Schedules trước thao tác. 3) Gửi HTTP request `GET /api/notifications/unread-count` với dữ liệu: Không có request body. 4) Thu thập HTTP status code, header phản hồi và parse body JSON theo cấu trúc `ApiResponse<T>` (`success`, `message`, `data`). 5) Truy vấn lại DB và kiểm tra spy SignalR/FCM/SMTP: Đối chiếu trạng thái `IsRead` của NotificationId=501 và 601 với kỳ vọng xác thực. 6) Lưu bằng chứng kiểm thử đã che (mask) chuỗi JWT, device token và địa chỉ email nhạy cảm. |
| 7 | **Dữ liệu để kiểm thử** | Route: `GET /api/notifications/unread-count`; Auth: `Authorization: Bearer <JWT User 2001 bị thay đổi ký tự cuối phần signature>`; Seed DB: User 2001 có NotificationId=501 (`IsRead=false`), User 2002 có NotificationId=601 (`IsRead=false`). |
| 8 | **Kết quả mong đợi** | HTTP 401 Unauthorized do `ValidateIssuerSigningKey=true`; DB không phát sinh thay đổi. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: Program.cs (AddJwtBearer/OnMessageReceived); NotificationsController.TryGetUserId. Ngăn giả mạo token để đọc trộm hộp thư thông báo người khác. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 25. NOT-INBOX-0025 — Lấy số lượng thông báo chưa đọc — Xác thực JWT: JWT sai Issuer [NOT-INBOX-0025]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 25 |
| 2 | **ID/Mã kiểm thử** | NOT-INBOX-0025 |
| 3 | **Tên kiểm thử** | Lấy số lượng thông báo chưa đọc — Xác thực JWT: JWT sai Issuer [NOT-INBOX-0025] |
| 4 | **Mô tả kiểm thử** | Kiểm tra cơ chế xác thực JWT và trích xuất `userId` tại `GET /api/notifications/unread-count` trong tình huống: JWT sai Issuer. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho NotificationService (ASP.NET Core 8 TestServer/Kestrel); SQL database riêng (NotificationDbContext) được reset sạch trước mỗi case; JWT Bearer cấu hình Issuer='JamesThewApi-Test', Audience='JamesThewClient-Test', ClockSkew=00:00:00, khóa ký đối xứng >= 32 byte chỉ dùng cho QA; SignalR IHubContext<NotificationsHub>, IFirebaseMessagingTransport và IEmailDispatcher gắn spy/stub kiểm soát được; tuyệt đối không dùng credential production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp dữ liệu nền: Seed NotificationId=501 (UserId=2001, IsRead=false, Title='VIP Alert') và NotificationId=601 (UserId=2002, IsRead=false). 2) Thiết lập header xác thực cho request: Authorization: Bearer <JWT ký đúng key nhưng iss='OtherServiceIssuer'>; chụp snapshot bảng Notifications/DeviceTokens/Schedules trước thao tác. 3) Gửi HTTP request `GET /api/notifications/unread-count` với dữ liệu: Không có request body. 4) Thu thập HTTP status code, header phản hồi và parse body JSON theo cấu trúc `ApiResponse<T>` (`success`, `message`, `data`). 5) Truy vấn lại DB và kiểm tra spy SignalR/FCM/SMTP: Đối chiếu trạng thái `IsRead` của NotificationId=501 và 601 với kỳ vọng xác thực. 6) Lưu bằng chứng kiểm thử đã che (mask) chuỗi JWT, device token và địa chỉ email nhạy cảm. |
| 7 | **Dữ liệu để kiểm thử** | Route: `GET /api/notifications/unread-count`; Auth: `Authorization: Bearer <JWT ký đúng key nhưng iss='OtherServiceIssuer'>`; Seed DB: User 2001 có NotificationId=501 (`IsRead=false`), User 2002 có NotificationId=601 (`IsRead=false`). |
| 8 | **Kết quả mong đợi** | HTTP 401 Unauthorized do `ValidateIssuer=true` không khớp `ValidIssuer`; không lộ thông báo. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: Program.cs (AddJwtBearer/OnMessageReceived); NotificationsController.TryGetUserId. Bảo vệ biên xác thực liên dịch vụ. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 26. NOT-INBOX-0026 — Lấy số lượng thông báo chưa đọc — Xác thực JWT: JWT sai Audience [NOT-INBOX-0026]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 26 |
| 2 | **ID/Mã kiểm thử** | NOT-INBOX-0026 |
| 3 | **Tên kiểm thử** | Lấy số lượng thông báo chưa đọc — Xác thực JWT: JWT sai Audience [NOT-INBOX-0026] |
| 4 | **Mô tả kiểm thử** | Kiểm tra cơ chế xác thực JWT và trích xuất `userId` tại `GET /api/notifications/unread-count` trong tình huống: JWT sai Audience. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho NotificationService (ASP.NET Core 8 TestServer/Kestrel); SQL database riêng (NotificationDbContext) được reset sạch trước mỗi case; JWT Bearer cấu hình Issuer='JamesThewApi-Test', Audience='JamesThewClient-Test', ClockSkew=00:00:00, khóa ký đối xứng >= 32 byte chỉ dùng cho QA; SignalR IHubContext<NotificationsHub>, IFirebaseMessagingTransport và IEmailDispatcher gắn spy/stub kiểm soát được; tuyệt đối không dùng credential production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp dữ liệu nền: Seed NotificationId=501 (UserId=2001, IsRead=false, Title='VIP Alert') và NotificationId=601 (UserId=2002, IsRead=false). 2) Thiết lập header xác thực cho request: Authorization: Bearer <JWT ký đúng key, đúng iss nhưng aud='MobileInternalInvalid'>; chụp snapshot bảng Notifications/DeviceTokens/Schedules trước thao tác. 3) Gửi HTTP request `GET /api/notifications/unread-count` với dữ liệu: Không có request body. 4) Thu thập HTTP status code, header phản hồi và parse body JSON theo cấu trúc `ApiResponse<T>` (`success`, `message`, `data`). 5) Truy vấn lại DB và kiểm tra spy SignalR/FCM/SMTP: Đối chiếu trạng thái `IsRead` của NotificationId=501 và 601 với kỳ vọng xác thực. 6) Lưu bằng chứng kiểm thử đã che (mask) chuỗi JWT, device token và địa chỉ email nhạy cảm. |
| 7 | **Dữ liệu để kiểm thử** | Route: `GET /api/notifications/unread-count`; Auth: `Authorization: Bearer <JWT ký đúng key, đúng iss nhưng aud='MobileInternalInvalid'>`; Seed DB: User 2001 có NotificationId=501 (`IsRead=false`), User 2002 có NotificationId=601 (`IsRead=false`). |
| 8 | **Kết quả mong đợi** | HTTP 401 Unauthorized do `ValidateAudience=true`; DB giữ nguyên. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: Program.cs (AddJwtBearer/OnMessageReceived); NotificationsController.TryGetUserId. Đảm bảo token sai đối tượng nhận bị từ chối. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 27. NOT-INBOX-0027 — Lấy số lượng thông báo chưa đọc — Xác thực JWT: JWT hợp lệ chữ ký nhưng thiếu cả NameIdentifier và sub [NOT-INBOX-0027]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 27 |
| 2 | **ID/Mã kiểm thử** | NOT-INBOX-0027 |
| 3 | **Tên kiểm thử** | Lấy số lượng thông báo chưa đọc — Xác thực JWT: JWT hợp lệ chữ ký nhưng thiếu cả NameIdentifier và sub [NOT-INBOX-0027] |
| 4 | **Mô tả kiểm thử** | Kiểm tra cơ chế xác thực JWT và trích xuất `userId` tại `GET /api/notifications/unread-count` trong tình huống: JWT hợp lệ chữ ký nhưng thiếu cả NameIdentifier và sub. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho NotificationService (ASP.NET Core 8 TestServer/Kestrel); SQL database riêng (NotificationDbContext) được reset sạch trước mỗi case; JWT Bearer cấu hình Issuer='JamesThewApi-Test', Audience='JamesThewClient-Test', ClockSkew=00:00:00, khóa ký đối xứng >= 32 byte chỉ dùng cho QA; SignalR IHubContext<NotificationsHub>, IFirebaseMessagingTransport và IEmailDispatcher gắn spy/stub kiểm soát được; tuyệt đối không dùng credential production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp dữ liệu nền: Seed NotificationId=501 (UserId=2001, IsRead=false, Title='VIP Alert') và NotificationId=601 (UserId=2002, IsRead=false). 2) Thiết lập header xác thực cho request: Authorization: Bearer <JWT chỉ chứa claim role='MEMBER', email='m1@example.test', không có nameid/sub>; chụp snapshot bảng Notifications/DeviceTokens/Schedules trước thao tác. 3) Gửi HTTP request `GET /api/notifications/unread-count` với dữ liệu: Không có request body. 4) Thu thập HTTP status code, header phản hồi và parse body JSON theo cấu trúc `ApiResponse<T>` (`success`, `message`, `data`). 5) Truy vấn lại DB và kiểm tra spy SignalR/FCM/SMTP: Đối chiếu trạng thái `IsRead` của NotificationId=501 và 601 với kỳ vọng xác thực. 6) Lưu bằng chứng kiểm thử đã che (mask) chuỗi JWT, device token và địa chỉ email nhạy cảm. |
| 7 | **Dữ liệu để kiểm thử** | Route: `GET /api/notifications/unread-count`; Auth: `Authorization: Bearer <JWT chỉ chứa claim role='MEMBER', email='m1@example.test', không có nameid/sub>`; Seed DB: User 2001 có NotificationId=501 (`IsRead=false`), User 2002 có NotificationId=601 (`IsRead=false`). |
| 8 | **Kết quả mong đợi** | Middleware cho qua nhưng `TryGetUserId` thất bại -> HTTP 401 Unauthorized kèm JSON `{"success":false,"message":"Unauthorized."}`; DB không đổi. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: Program.cs (AddJwtBearer/OnMessageReceived); NotificationsController.TryGetUserId. Kiểm tra nhánh phòng thủ `if (!TryGetUserId(out var userId))` trong `NotificationsController`. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 28. NOT-INBOX-0028 — Lấy số lượng thông báo chưa đọc — Xác thực JWT: JWT có claim sub không phải số nguyên [NOT-INBOX-0028]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 28 |
| 2 | **ID/Mã kiểm thử** | NOT-INBOX-0028 |
| 3 | **Tên kiểm thử** | Lấy số lượng thông báo chưa đọc — Xác thực JWT: JWT có claim sub không phải số nguyên [NOT-INBOX-0028] |
| 4 | **Mô tả kiểm thử** | Kiểm tra cơ chế xác thực JWT và trích xuất `userId` tại `GET /api/notifications/unread-count` trong tình huống: JWT có claim sub không phải số nguyên. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho NotificationService (ASP.NET Core 8 TestServer/Kestrel); SQL database riêng (NotificationDbContext) được reset sạch trước mỗi case; JWT Bearer cấu hình Issuer='JamesThewApi-Test', Audience='JamesThewClient-Test', ClockSkew=00:00:00, khóa ký đối xứng >= 32 byte chỉ dùng cho QA; SignalR IHubContext<NotificationsHub>, IFirebaseMessagingTransport và IEmailDispatcher gắn spy/stub kiểm soát được; tuyệt đối không dùng credential production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp dữ liệu nền: Seed NotificationId=501 (UserId=2001, IsRead=false, Title='VIP Alert') và NotificationId=601 (UserId=2002, IsRead=false). 2) Thiết lập header xác thực cho request: Authorization: Bearer <JWT có sub='usr-uuid-abc' không parse được sang int32>; chụp snapshot bảng Notifications/DeviceTokens/Schedules trước thao tác. 3) Gửi HTTP request `GET /api/notifications/unread-count` với dữ liệu: Không có request body. 4) Thu thập HTTP status code, header phản hồi và parse body JSON theo cấu trúc `ApiResponse<T>` (`success`, `message`, `data`). 5) Truy vấn lại DB và kiểm tra spy SignalR/FCM/SMTP: Đối chiếu trạng thái `IsRead` của NotificationId=501 và 601 với kỳ vọng xác thực. 6) Lưu bằng chứng kiểm thử đã che (mask) chuỗi JWT, device token và địa chỉ email nhạy cảm. |
| 7 | **Dữ liệu để kiểm thử** | Route: `GET /api/notifications/unread-count`; Auth: `Authorization: Bearer <JWT có sub='usr-uuid-abc' không parse được sang int32>`; Seed DB: User 2001 có NotificationId=501 (`IsRead=false`), User 2002 có NotificationId=601 (`IsRead=false`). |
| 8 | **Kết quả mong đợi** | HTTP 401 Unauthorized với body `ApiResponse.Fail("Unauthorized.")` do `int.TryParse` trả `false`; không ném FormatException 500. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: Program.cs (AddJwtBearer/OnMessageReceived); NotificationsController.TryGetUserId. Xác minh an toàn kiểu dữ liệu khi đọc claim định danh. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 29. NOT-INBOX-0029 — Lấy số lượng thông báo chưa đọc — Xác thực JWT: Truyền JWT qua query ?access_token= trên REST endpoint [NOT-INBOX-0029]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 29 |
| 2 | **ID/Mã kiểm thử** | NOT-INBOX-0029 |
| 3 | **Tên kiểm thử** | Lấy số lượng thông báo chưa đọc — Xác thực JWT: Truyền JWT qua query ?access_token= trên REST endpoint [NOT-INBOX-0029] |
| 4 | **Mô tả kiểm thử** | Kiểm tra cơ chế xác thực JWT và trích xuất `userId` tại `GET /api/notifications/unread-count` trong tình huống: Truyền JWT qua query ?access_token= trên REST endpoint. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho NotificationService (ASP.NET Core 8 TestServer/Kestrel); SQL database riêng (NotificationDbContext) được reset sạch trước mỗi case; JWT Bearer cấu hình Issuer='JamesThewApi-Test', Audience='JamesThewClient-Test', ClockSkew=00:00:00, khóa ký đối xứng >= 32 byte chỉ dùng cho QA; SignalR IHubContext<NotificationsHub>, IFirebaseMessagingTransport và IEmailDispatcher gắn spy/stub kiểm soát được; tuyệt đối không dùng credential production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp dữ liệu nền: Seed NotificationId=501 (UserId=2001, IsRead=false, Title='VIP Alert') và NotificationId=601 (UserId=2002, IsRead=false). 2) Thiết lập header xác thực cho request: Không gửi header Authorization; gắn `?access_token=<JWT hợp lệ User 2001>` vào URL REST `/api/notifications...`; chụp snapshot bảng Notifications/DeviceTokens/Schedules trước thao tác. 3) Gửi HTTP request `GET /api/notifications/unread-count?access_token=VALID_JWT_2001` với dữ liệu: Không có request body. 4) Thu thập HTTP status code, header phản hồi và parse body JSON theo cấu trúc `ApiResponse<T>` (`success`, `message`, `data`). 5) Truy vấn lại DB và kiểm tra spy SignalR/FCM/SMTP: Đối chiếu trạng thái `IsRead` của NotificationId=501 và 601 với kỳ vọng xác thực. 6) Lưu bằng chứng kiểm thử đã che (mask) chuỗi JWT, device token và địa chỉ email nhạy cảm. |
| 7 | **Dữ liệu để kiểm thử** | Route: `GET /api/notifications/unread-count`; Auth: `Không gửi header Authorization; gắn `?access_token=<JWT hợp lệ User 2001>` vào URL REST `/api/notifications...``; Seed DB: User 2001 có NotificationId=501 (`IsRead=false`), User 2002 có NotificationId=601 (`IsRead=false`). |
| 8 | **Kết quả mong đợi** | HTTP 401 Unauthorized vì `OnMessageReceived` trong `Program.cs` chỉ đọc `access_token` khi path bắt đầu bằng `/hub/notifications`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: Program.cs (AddJwtBearer/OnMessageReceived); NotificationsController.TryGetUserId. Ngăn rò rỉ token qua URL/access log trên các API REST thông thường. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 30. NOT-INBOX-0030 — Lấy số lượng thông báo chưa đọc — Xác thực JWT: JWT hợp lệ chỉ dùng claim chuẩn OIDC `sub` (không có ClaimTypes.NameIdentifier) [NOT-INBOX-0030]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 30 |
| 2 | **ID/Mã kiểm thử** | NOT-INBOX-0030 |
| 3 | **Tên kiểm thử** | Lấy số lượng thông báo chưa đọc — Xác thực JWT: JWT hợp lệ chỉ dùng claim chuẩn OIDC `sub` (không có ClaimTypes.NameIdentifier) [NOT-INBOX-0030] |
| 4 | **Mô tả kiểm thử** | Kiểm tra cơ chế xác thực JWT và trích xuất `userId` tại `GET /api/notifications/unread-count` trong tình huống: JWT hợp lệ chỉ dùng claim chuẩn OIDC `sub` (không có ClaimTypes.NameIdentifier). |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho NotificationService (ASP.NET Core 8 TestServer/Kestrel); SQL database riêng (NotificationDbContext) được reset sạch trước mỗi case; JWT Bearer cấu hình Issuer='JamesThewApi-Test', Audience='JamesThewClient-Test', ClockSkew=00:00:00, khóa ký đối xứng >= 32 byte chỉ dùng cho QA; SignalR IHubContext<NotificationsHub>, IFirebaseMessagingTransport và IEmailDispatcher gắn spy/stub kiểm soát được; tuyệt đối không dùng credential production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp dữ liệu nền: Seed NotificationId=501 (UserId=2001, IsRead=false, Title='VIP Alert') và NotificationId=601 (UserId=2002, IsRead=false). 2) Thiết lập header xác thực cho request: Authorization: Bearer <JWT hợp lệ có sub='2001', role='MEMBER', không gắn claim XML NameIdentifier>; chụp snapshot bảng Notifications/DeviceTokens/Schedules trước thao tác. 3) Gửi HTTP request `GET /api/notifications/unread-count` với dữ liệu: Không có request body. 4) Thu thập HTTP status code, header phản hồi và parse body JSON theo cấu trúc `ApiResponse<T>` (`success`, `message`, `data`). 5) Truy vấn lại DB và kiểm tra spy SignalR/FCM/SMTP: Đối chiếu trạng thái `IsRead` của NotificationId=501 và 601 với kỳ vọng xác thực. 6) Lưu bằng chứng kiểm thử đã che (mask) chuỗi JWT, device token và địa chỉ email nhạy cảm. |
| 7 | **Dữ liệu để kiểm thử** | Route: `GET /api/notifications/unread-count`; Auth: `Authorization: Bearer <JWT hợp lệ có sub='2001', role='MEMBER', không gắn claim XML NameIdentifier>`; Seed DB: User 2001 có NotificationId=501 (`IsRead=false`), User 2002 có NotificationId=601 (`IsRead=false`). |
| 8 | **Kết quả mong đợi** | HTTP 200 OK; `TryGetUserId` fallback sang `User.FindFirst("sub")` thành công, trả/cập nhật đúng dữ liệu của UserId=2001. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: Program.cs (AddJwtBearer/OnMessageReceived); NotificationsController.TryGetUserId. Đảm bảo tương thích cả token phát hành theo chuẩn OIDC `sub` lẫn .NET `ClaimTypes.NameIdentifier`. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 31. NOT-INBOX-0031 — Đánh dấu đã đọc một thông báo theo ID — Xác thực JWT: Không gửi header Authorization [NOT-INBOX-0031]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 31 |
| 2 | **ID/Mã kiểm thử** | NOT-INBOX-0031 |
| 3 | **Tên kiểm thử** | Đánh dấu đã đọc một thông báo theo ID — Xác thực JWT: Không gửi header Authorization [NOT-INBOX-0031] |
| 4 | **Mô tả kiểm thử** | Kiểm tra cơ chế xác thực JWT và trích xuất `userId` tại `PUT /api/notifications/501/read` trong tình huống: Không gửi header Authorization. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho NotificationService (ASP.NET Core 8 TestServer/Kestrel); SQL database riêng (NotificationDbContext) được reset sạch trước mỗi case; JWT Bearer cấu hình Issuer='JamesThewApi-Test', Audience='JamesThewClient-Test', ClockSkew=00:00:00, khóa ký đối xứng >= 32 byte chỉ dùng cho QA; SignalR IHubContext<NotificationsHub>, IFirebaseMessagingTransport và IEmailDispatcher gắn spy/stub kiểm soát được; tuyệt đối không dùng credential production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp dữ liệu nền: Seed NotificationId=501 (UserId=2001, IsRead=false, Title='VIP Alert') và NotificationId=601 (UserId=2002, IsRead=false). 2) Thiết lập header xác thực cho request: Bỏ trống header Authorization; chụp snapshot bảng Notifications/DeviceTokens/Schedules trước thao tác. 3) Gửi HTTP request `PUT /api/notifications/501/read` với dữ liệu: Không có request body. 4) Thu thập HTTP status code, header phản hồi và parse body JSON theo cấu trúc `ApiResponse<T>` (`success`, `message`, `data`). 5) Truy vấn lại DB và kiểm tra spy SignalR/FCM/SMTP: Đối chiếu trạng thái `IsRead` của NotificationId=501 và 601 với kỳ vọng xác thực. 6) Lưu bằng chứng kiểm thử đã che (mask) chuỗi JWT, device token và địa chỉ email nhạy cảm. |
| 7 | **Dữ liệu để kiểm thử** | Route: `PUT /api/notifications/501/read`; Auth: `Bỏ trống header Authorization`; Seed DB: User 2001 có NotificationId=501 (`IsRead=false`), User 2002 có NotificationId=601 (`IsRead=false`). |
| 8 | **Kết quả mong đợi** | HTTP 401 Unauthorized từ tầng JwtBearer middleware; không đi vào action controller; bảng Notifications giữ nguyên trạng thái `IsRead=false`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: Program.cs (AddJwtBearer/OnMessageReceived); NotificationsController.TryGetUserId. Kiểm tra chặn truy cập ẩn danh nhờ `[Authorize]` ở cấp `NotificationsController`. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 32. NOT-INBOX-0032 — Đánh dấu đã đọc một thông báo theo ID — Xác thực JWT: Sai scheme Authorization (Basic thay vì Bearer) [NOT-INBOX-0032]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 32 |
| 2 | **ID/Mã kiểm thử** | NOT-INBOX-0032 |
| 3 | **Tên kiểm thử** | Đánh dấu đã đọc một thông báo theo ID — Xác thực JWT: Sai scheme Authorization (Basic thay vì Bearer) [NOT-INBOX-0032] |
| 4 | **Mô tả kiểm thử** | Kiểm tra cơ chế xác thực JWT và trích xuất `userId` tại `PUT /api/notifications/501/read` trong tình huống: Sai scheme Authorization (Basic thay vì Bearer). |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho NotificationService (ASP.NET Core 8 TestServer/Kestrel); SQL database riêng (NotificationDbContext) được reset sạch trước mỗi case; JWT Bearer cấu hình Issuer='JamesThewApi-Test', Audience='JamesThewClient-Test', ClockSkew=00:00:00, khóa ký đối xứng >= 32 byte chỉ dùng cho QA; SignalR IHubContext<NotificationsHub>, IFirebaseMessagingTransport và IEmailDispatcher gắn spy/stub kiểm soát được; tuyệt đối không dùng credential production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp dữ liệu nền: Seed NotificationId=501 (UserId=2001, IsRead=false, Title='VIP Alert') và NotificationId=601 (UserId=2002, IsRead=false). 2) Thiết lập header xác thực cho request: Authorization: Basic dXNlcjIwMDE6cGFzcw==; chụp snapshot bảng Notifications/DeviceTokens/Schedules trước thao tác. 3) Gửi HTTP request `PUT /api/notifications/501/read` với dữ liệu: Không có request body. 4) Thu thập HTTP status code, header phản hồi và parse body JSON theo cấu trúc `ApiResponse<T>` (`success`, `message`, `data`). 5) Truy vấn lại DB và kiểm tra spy SignalR/FCM/SMTP: Đối chiếu trạng thái `IsRead` của NotificationId=501 và 601 với kỳ vọng xác thực. 6) Lưu bằng chứng kiểm thử đã che (mask) chuỗi JWT, device token và địa chỉ email nhạy cảm. |
| 7 | **Dữ liệu để kiểm thử** | Route: `PUT /api/notifications/501/read`; Auth: `Authorization: Basic dXNlcjIwMDE6cGFzcw==`; Seed DB: User 2001 có NotificationId=501 (`IsRead=false`), User 2002 có NotificationId=601 (`IsRead=false`). |
| 8 | **Kết quả mong đợi** | HTTP 401 Unauthorized; không tạo ClaimsPrincipal hợp lệ; dữ liệu thông báo của User 2001 không bị đọc hoặc cập nhật. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: Program.cs (AddJwtBearer/OnMessageReceived); NotificationsController.TryGetUserId. Đảm bảo chỉ `JwtBearerDefaults.AuthenticationScheme` được chấp nhận. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 33. NOT-INBOX-0033 — Đánh dấu đã đọc một thông báo theo ID — Xác thực JWT: JWT hết hạn đúng biên giây (ClockSkew = 0) [NOT-INBOX-0033]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 33 |
| 2 | **ID/Mã kiểm thử** | NOT-INBOX-0033 |
| 3 | **Tên kiểm thử** | Đánh dấu đã đọc một thông báo theo ID — Xác thực JWT: JWT hết hạn đúng biên giây (ClockSkew = 0) [NOT-INBOX-0033] |
| 4 | **Mô tả kiểm thử** | Kiểm tra cơ chế xác thực JWT và trích xuất `userId` tại `PUT /api/notifications/501/read` trong tình huống: JWT hết hạn đúng biên giây (ClockSkew = 0). |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho NotificationService (ASP.NET Core 8 TestServer/Kestrel); SQL database riêng (NotificationDbContext) được reset sạch trước mỗi case; JWT Bearer cấu hình Issuer='JamesThewApi-Test', Audience='JamesThewClient-Test', ClockSkew=00:00:00, khóa ký đối xứng >= 32 byte chỉ dùng cho QA; SignalR IHubContext<NotificationsHub>, IFirebaseMessagingTransport và IEmailDispatcher gắn spy/stub kiểm soát được; tuyệt đối không dùng credential production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp dữ liệu nền: Seed NotificationId=501 (UserId=2001, IsRead=false, Title='VIP Alert') và NotificationId=601 (UserId=2002, IsRead=false). 2) Thiết lập header xác thực cho request: Authorization: Bearer <JWT của User 2001 có exp = fixedUtcNow - 1s>; chụp snapshot bảng Notifications/DeviceTokens/Schedules trước thao tác. 3) Gửi HTTP request `PUT /api/notifications/501/read` với dữ liệu: Không có request body. 4) Thu thập HTTP status code, header phản hồi và parse body JSON theo cấu trúc `ApiResponse<T>` (`success`, `message`, `data`). 5) Truy vấn lại DB và kiểm tra spy SignalR/FCM/SMTP: Đối chiếu trạng thái `IsRead` của NotificationId=501 và 601 với kỳ vọng xác thực. 6) Lưu bằng chứng kiểm thử đã che (mask) chuỗi JWT, device token và địa chỉ email nhạy cảm. |
| 7 | **Dữ liệu để kiểm thử** | Route: `PUT /api/notifications/501/read`; Auth: `Authorization: Bearer <JWT của User 2001 có exp = fixedUtcNow - 1s>`; Seed DB: User 2001 có NotificationId=501 (`IsRead=false`), User 2002 có NotificationId=601 (`IsRead=false`). |
| 8 | **Kết quả mong đợi** | HTTP 401 Unauthorized ngay tại biên hết hạn vì `Program.cs` đặt `ClockSkew = TimeSpan.Zero`; không trả dữ liệu cũ. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: Program.cs (AddJwtBearer/OnMessageReceived); NotificationsController.TryGetUserId. Xác nhận không có cửa sổ ân hạn 5 phút mặc định của ASP.NET Core. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 34. NOT-INBOX-0034 — Đánh dấu đã đọc một thông báo theo ID — Xác thực JWT: JWT bị sửa chữ ký HMAC [NOT-INBOX-0034]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 34 |
| 2 | **ID/Mã kiểm thử** | NOT-INBOX-0034 |
| 3 | **Tên kiểm thử** | Đánh dấu đã đọc một thông báo theo ID — Xác thực JWT: JWT bị sửa chữ ký HMAC [NOT-INBOX-0034] |
| 4 | **Mô tả kiểm thử** | Kiểm tra cơ chế xác thực JWT và trích xuất `userId` tại `PUT /api/notifications/501/read` trong tình huống: JWT bị sửa chữ ký HMAC. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho NotificationService (ASP.NET Core 8 TestServer/Kestrel); SQL database riêng (NotificationDbContext) được reset sạch trước mỗi case; JWT Bearer cấu hình Issuer='JamesThewApi-Test', Audience='JamesThewClient-Test', ClockSkew=00:00:00, khóa ký đối xứng >= 32 byte chỉ dùng cho QA; SignalR IHubContext<NotificationsHub>, IFirebaseMessagingTransport và IEmailDispatcher gắn spy/stub kiểm soát được; tuyệt đối không dùng credential production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp dữ liệu nền: Seed NotificationId=501 (UserId=2001, IsRead=false, Title='VIP Alert') và NotificationId=601 (UserId=2002, IsRead=false). 2) Thiết lập header xác thực cho request: Authorization: Bearer <JWT User 2001 bị thay đổi ký tự cuối phần signature>; chụp snapshot bảng Notifications/DeviceTokens/Schedules trước thao tác. 3) Gửi HTTP request `PUT /api/notifications/501/read` với dữ liệu: Không có request body. 4) Thu thập HTTP status code, header phản hồi và parse body JSON theo cấu trúc `ApiResponse<T>` (`success`, `message`, `data`). 5) Truy vấn lại DB và kiểm tra spy SignalR/FCM/SMTP: Đối chiếu trạng thái `IsRead` của NotificationId=501 và 601 với kỳ vọng xác thực. 6) Lưu bằng chứng kiểm thử đã che (mask) chuỗi JWT, device token và địa chỉ email nhạy cảm. |
| 7 | **Dữ liệu để kiểm thử** | Route: `PUT /api/notifications/501/read`; Auth: `Authorization: Bearer <JWT User 2001 bị thay đổi ký tự cuối phần signature>`; Seed DB: User 2001 có NotificationId=501 (`IsRead=false`), User 2002 có NotificationId=601 (`IsRead=false`). |
| 8 | **Kết quả mong đợi** | HTTP 401 Unauthorized do `ValidateIssuerSigningKey=true`; DB không phát sinh thay đổi. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: Program.cs (AddJwtBearer/OnMessageReceived); NotificationsController.TryGetUserId. Ngăn giả mạo token để đọc trộm hộp thư thông báo người khác. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 35. NOT-INBOX-0035 — Đánh dấu đã đọc một thông báo theo ID — Xác thực JWT: JWT sai Issuer [NOT-INBOX-0035]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 35 |
| 2 | **ID/Mã kiểm thử** | NOT-INBOX-0035 |
| 3 | **Tên kiểm thử** | Đánh dấu đã đọc một thông báo theo ID — Xác thực JWT: JWT sai Issuer [NOT-INBOX-0035] |
| 4 | **Mô tả kiểm thử** | Kiểm tra cơ chế xác thực JWT và trích xuất `userId` tại `PUT /api/notifications/501/read` trong tình huống: JWT sai Issuer. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho NotificationService (ASP.NET Core 8 TestServer/Kestrel); SQL database riêng (NotificationDbContext) được reset sạch trước mỗi case; JWT Bearer cấu hình Issuer='JamesThewApi-Test', Audience='JamesThewClient-Test', ClockSkew=00:00:00, khóa ký đối xứng >= 32 byte chỉ dùng cho QA; SignalR IHubContext<NotificationsHub>, IFirebaseMessagingTransport và IEmailDispatcher gắn spy/stub kiểm soát được; tuyệt đối không dùng credential production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp dữ liệu nền: Seed NotificationId=501 (UserId=2001, IsRead=false, Title='VIP Alert') và NotificationId=601 (UserId=2002, IsRead=false). 2) Thiết lập header xác thực cho request: Authorization: Bearer <JWT ký đúng key nhưng iss='OtherServiceIssuer'>; chụp snapshot bảng Notifications/DeviceTokens/Schedules trước thao tác. 3) Gửi HTTP request `PUT /api/notifications/501/read` với dữ liệu: Không có request body. 4) Thu thập HTTP status code, header phản hồi và parse body JSON theo cấu trúc `ApiResponse<T>` (`success`, `message`, `data`). 5) Truy vấn lại DB và kiểm tra spy SignalR/FCM/SMTP: Đối chiếu trạng thái `IsRead` của NotificationId=501 và 601 với kỳ vọng xác thực. 6) Lưu bằng chứng kiểm thử đã che (mask) chuỗi JWT, device token và địa chỉ email nhạy cảm. |
| 7 | **Dữ liệu để kiểm thử** | Route: `PUT /api/notifications/501/read`; Auth: `Authorization: Bearer <JWT ký đúng key nhưng iss='OtherServiceIssuer'>`; Seed DB: User 2001 có NotificationId=501 (`IsRead=false`), User 2002 có NotificationId=601 (`IsRead=false`). |
| 8 | **Kết quả mong đợi** | HTTP 401 Unauthorized do `ValidateIssuer=true` không khớp `ValidIssuer`; không lộ thông báo. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: Program.cs (AddJwtBearer/OnMessageReceived); NotificationsController.TryGetUserId. Bảo vệ biên xác thực liên dịch vụ. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 36. NOT-INBOX-0036 — Đánh dấu đã đọc một thông báo theo ID — Xác thực JWT: JWT sai Audience [NOT-INBOX-0036]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 36 |
| 2 | **ID/Mã kiểm thử** | NOT-INBOX-0036 |
| 3 | **Tên kiểm thử** | Đánh dấu đã đọc một thông báo theo ID — Xác thực JWT: JWT sai Audience [NOT-INBOX-0036] |
| 4 | **Mô tả kiểm thử** | Kiểm tra cơ chế xác thực JWT và trích xuất `userId` tại `PUT /api/notifications/501/read` trong tình huống: JWT sai Audience. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho NotificationService (ASP.NET Core 8 TestServer/Kestrel); SQL database riêng (NotificationDbContext) được reset sạch trước mỗi case; JWT Bearer cấu hình Issuer='JamesThewApi-Test', Audience='JamesThewClient-Test', ClockSkew=00:00:00, khóa ký đối xứng >= 32 byte chỉ dùng cho QA; SignalR IHubContext<NotificationsHub>, IFirebaseMessagingTransport và IEmailDispatcher gắn spy/stub kiểm soát được; tuyệt đối không dùng credential production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp dữ liệu nền: Seed NotificationId=501 (UserId=2001, IsRead=false, Title='VIP Alert') và NotificationId=601 (UserId=2002, IsRead=false). 2) Thiết lập header xác thực cho request: Authorization: Bearer <JWT ký đúng key, đúng iss nhưng aud='MobileInternalInvalid'>; chụp snapshot bảng Notifications/DeviceTokens/Schedules trước thao tác. 3) Gửi HTTP request `PUT /api/notifications/501/read` với dữ liệu: Không có request body. 4) Thu thập HTTP status code, header phản hồi và parse body JSON theo cấu trúc `ApiResponse<T>` (`success`, `message`, `data`). 5) Truy vấn lại DB và kiểm tra spy SignalR/FCM/SMTP: Đối chiếu trạng thái `IsRead` của NotificationId=501 và 601 với kỳ vọng xác thực. 6) Lưu bằng chứng kiểm thử đã che (mask) chuỗi JWT, device token và địa chỉ email nhạy cảm. |
| 7 | **Dữ liệu để kiểm thử** | Route: `PUT /api/notifications/501/read`; Auth: `Authorization: Bearer <JWT ký đúng key, đúng iss nhưng aud='MobileInternalInvalid'>`; Seed DB: User 2001 có NotificationId=501 (`IsRead=false`), User 2002 có NotificationId=601 (`IsRead=false`). |
| 8 | **Kết quả mong đợi** | HTTP 401 Unauthorized do `ValidateAudience=true`; DB giữ nguyên. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: Program.cs (AddJwtBearer/OnMessageReceived); NotificationsController.TryGetUserId. Đảm bảo token sai đối tượng nhận bị từ chối. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 37. NOT-INBOX-0037 — Đánh dấu đã đọc một thông báo theo ID — Xác thực JWT: JWT hợp lệ chữ ký nhưng thiếu cả NameIdentifier và sub [NOT-INBOX-0037]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 37 |
| 2 | **ID/Mã kiểm thử** | NOT-INBOX-0037 |
| 3 | **Tên kiểm thử** | Đánh dấu đã đọc một thông báo theo ID — Xác thực JWT: JWT hợp lệ chữ ký nhưng thiếu cả NameIdentifier và sub [NOT-INBOX-0037] |
| 4 | **Mô tả kiểm thử** | Kiểm tra cơ chế xác thực JWT và trích xuất `userId` tại `PUT /api/notifications/501/read` trong tình huống: JWT hợp lệ chữ ký nhưng thiếu cả NameIdentifier và sub. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho NotificationService (ASP.NET Core 8 TestServer/Kestrel); SQL database riêng (NotificationDbContext) được reset sạch trước mỗi case; JWT Bearer cấu hình Issuer='JamesThewApi-Test', Audience='JamesThewClient-Test', ClockSkew=00:00:00, khóa ký đối xứng >= 32 byte chỉ dùng cho QA; SignalR IHubContext<NotificationsHub>, IFirebaseMessagingTransport và IEmailDispatcher gắn spy/stub kiểm soát được; tuyệt đối không dùng credential production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp dữ liệu nền: Seed NotificationId=501 (UserId=2001, IsRead=false, Title='VIP Alert') và NotificationId=601 (UserId=2002, IsRead=false). 2) Thiết lập header xác thực cho request: Authorization: Bearer <JWT chỉ chứa claim role='MEMBER', email='m1@example.test', không có nameid/sub>; chụp snapshot bảng Notifications/DeviceTokens/Schedules trước thao tác. 3) Gửi HTTP request `PUT /api/notifications/501/read` với dữ liệu: Không có request body. 4) Thu thập HTTP status code, header phản hồi và parse body JSON theo cấu trúc `ApiResponse<T>` (`success`, `message`, `data`). 5) Truy vấn lại DB và kiểm tra spy SignalR/FCM/SMTP: Đối chiếu trạng thái `IsRead` của NotificationId=501 và 601 với kỳ vọng xác thực. 6) Lưu bằng chứng kiểm thử đã che (mask) chuỗi JWT, device token và địa chỉ email nhạy cảm. |
| 7 | **Dữ liệu để kiểm thử** | Route: `PUT /api/notifications/501/read`; Auth: `Authorization: Bearer <JWT chỉ chứa claim role='MEMBER', email='m1@example.test', không có nameid/sub>`; Seed DB: User 2001 có NotificationId=501 (`IsRead=false`), User 2002 có NotificationId=601 (`IsRead=false`). |
| 8 | **Kết quả mong đợi** | Middleware cho qua nhưng `TryGetUserId` thất bại -> HTTP 401 Unauthorized kèm JSON `{"success":false,"message":"Unauthorized."}`; DB không đổi. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: Program.cs (AddJwtBearer/OnMessageReceived); NotificationsController.TryGetUserId. Kiểm tra nhánh phòng thủ `if (!TryGetUserId(out var userId))` trong `NotificationsController`. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 38. NOT-INBOX-0038 — Đánh dấu đã đọc một thông báo theo ID — Xác thực JWT: JWT có claim sub không phải số nguyên [NOT-INBOX-0038]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 38 |
| 2 | **ID/Mã kiểm thử** | NOT-INBOX-0038 |
| 3 | **Tên kiểm thử** | Đánh dấu đã đọc một thông báo theo ID — Xác thực JWT: JWT có claim sub không phải số nguyên [NOT-INBOX-0038] |
| 4 | **Mô tả kiểm thử** | Kiểm tra cơ chế xác thực JWT và trích xuất `userId` tại `PUT /api/notifications/501/read` trong tình huống: JWT có claim sub không phải số nguyên. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho NotificationService (ASP.NET Core 8 TestServer/Kestrel); SQL database riêng (NotificationDbContext) được reset sạch trước mỗi case; JWT Bearer cấu hình Issuer='JamesThewApi-Test', Audience='JamesThewClient-Test', ClockSkew=00:00:00, khóa ký đối xứng >= 32 byte chỉ dùng cho QA; SignalR IHubContext<NotificationsHub>, IFirebaseMessagingTransport và IEmailDispatcher gắn spy/stub kiểm soát được; tuyệt đối không dùng credential production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp dữ liệu nền: Seed NotificationId=501 (UserId=2001, IsRead=false, Title='VIP Alert') và NotificationId=601 (UserId=2002, IsRead=false). 2) Thiết lập header xác thực cho request: Authorization: Bearer <JWT có sub='usr-uuid-abc' không parse được sang int32>; chụp snapshot bảng Notifications/DeviceTokens/Schedules trước thao tác. 3) Gửi HTTP request `PUT /api/notifications/501/read` với dữ liệu: Không có request body. 4) Thu thập HTTP status code, header phản hồi và parse body JSON theo cấu trúc `ApiResponse<T>` (`success`, `message`, `data`). 5) Truy vấn lại DB và kiểm tra spy SignalR/FCM/SMTP: Đối chiếu trạng thái `IsRead` của NotificationId=501 và 601 với kỳ vọng xác thực. 6) Lưu bằng chứng kiểm thử đã che (mask) chuỗi JWT, device token và địa chỉ email nhạy cảm. |
| 7 | **Dữ liệu để kiểm thử** | Route: `PUT /api/notifications/501/read`; Auth: `Authorization: Bearer <JWT có sub='usr-uuid-abc' không parse được sang int32>`; Seed DB: User 2001 có NotificationId=501 (`IsRead=false`), User 2002 có NotificationId=601 (`IsRead=false`). |
| 8 | **Kết quả mong đợi** | HTTP 401 Unauthorized với body `ApiResponse.Fail("Unauthorized.")` do `int.TryParse` trả `false`; không ném FormatException 500. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: Program.cs (AddJwtBearer/OnMessageReceived); NotificationsController.TryGetUserId. Xác minh an toàn kiểu dữ liệu khi đọc claim định danh. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 39. NOT-INBOX-0039 — Đánh dấu đã đọc một thông báo theo ID — Xác thực JWT: Truyền JWT qua query ?access_token= trên REST endpoint [NOT-INBOX-0039]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 39 |
| 2 | **ID/Mã kiểm thử** | NOT-INBOX-0039 |
| 3 | **Tên kiểm thử** | Đánh dấu đã đọc một thông báo theo ID — Xác thực JWT: Truyền JWT qua query ?access_token= trên REST endpoint [NOT-INBOX-0039] |
| 4 | **Mô tả kiểm thử** | Kiểm tra cơ chế xác thực JWT và trích xuất `userId` tại `PUT /api/notifications/501/read` trong tình huống: Truyền JWT qua query ?access_token= trên REST endpoint. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho NotificationService (ASP.NET Core 8 TestServer/Kestrel); SQL database riêng (NotificationDbContext) được reset sạch trước mỗi case; JWT Bearer cấu hình Issuer='JamesThewApi-Test', Audience='JamesThewClient-Test', ClockSkew=00:00:00, khóa ký đối xứng >= 32 byte chỉ dùng cho QA; SignalR IHubContext<NotificationsHub>, IFirebaseMessagingTransport và IEmailDispatcher gắn spy/stub kiểm soát được; tuyệt đối không dùng credential production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp dữ liệu nền: Seed NotificationId=501 (UserId=2001, IsRead=false, Title='VIP Alert') và NotificationId=601 (UserId=2002, IsRead=false). 2) Thiết lập header xác thực cho request: Không gửi header Authorization; gắn `?access_token=<JWT hợp lệ User 2001>` vào URL REST `/api/notifications...`; chụp snapshot bảng Notifications/DeviceTokens/Schedules trước thao tác. 3) Gửi HTTP request `PUT /api/notifications/501/read?access_token=VALID_JWT_2001` với dữ liệu: Không có request body. 4) Thu thập HTTP status code, header phản hồi và parse body JSON theo cấu trúc `ApiResponse<T>` (`success`, `message`, `data`). 5) Truy vấn lại DB và kiểm tra spy SignalR/FCM/SMTP: Đối chiếu trạng thái `IsRead` của NotificationId=501 và 601 với kỳ vọng xác thực. 6) Lưu bằng chứng kiểm thử đã che (mask) chuỗi JWT, device token và địa chỉ email nhạy cảm. |
| 7 | **Dữ liệu để kiểm thử** | Route: `PUT /api/notifications/501/read`; Auth: `Không gửi header Authorization; gắn `?access_token=<JWT hợp lệ User 2001>` vào URL REST `/api/notifications...``; Seed DB: User 2001 có NotificationId=501 (`IsRead=false`), User 2002 có NotificationId=601 (`IsRead=false`). |
| 8 | **Kết quả mong đợi** | HTTP 401 Unauthorized vì `OnMessageReceived` trong `Program.cs` chỉ đọc `access_token` khi path bắt đầu bằng `/hub/notifications`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: Program.cs (AddJwtBearer/OnMessageReceived); NotificationsController.TryGetUserId. Ngăn rò rỉ token qua URL/access log trên các API REST thông thường. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 40. NOT-INBOX-0040 — Đánh dấu đã đọc một thông báo theo ID — Xác thực JWT: JWT hợp lệ chỉ dùng claim chuẩn OIDC `sub` (không có ClaimTypes.NameIdentifier) [NOT-INBOX-0040]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 40 |
| 2 | **ID/Mã kiểm thử** | NOT-INBOX-0040 |
| 3 | **Tên kiểm thử** | Đánh dấu đã đọc một thông báo theo ID — Xác thực JWT: JWT hợp lệ chỉ dùng claim chuẩn OIDC `sub` (không có ClaimTypes.NameIdentifier) [NOT-INBOX-0040] |
| 4 | **Mô tả kiểm thử** | Kiểm tra cơ chế xác thực JWT và trích xuất `userId` tại `PUT /api/notifications/501/read` trong tình huống: JWT hợp lệ chỉ dùng claim chuẩn OIDC `sub` (không có ClaimTypes.NameIdentifier). |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho NotificationService (ASP.NET Core 8 TestServer/Kestrel); SQL database riêng (NotificationDbContext) được reset sạch trước mỗi case; JWT Bearer cấu hình Issuer='JamesThewApi-Test', Audience='JamesThewClient-Test', ClockSkew=00:00:00, khóa ký đối xứng >= 32 byte chỉ dùng cho QA; SignalR IHubContext<NotificationsHub>, IFirebaseMessagingTransport và IEmailDispatcher gắn spy/stub kiểm soát được; tuyệt đối không dùng credential production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp dữ liệu nền: Seed NotificationId=501 (UserId=2001, IsRead=false, Title='VIP Alert') và NotificationId=601 (UserId=2002, IsRead=false). 2) Thiết lập header xác thực cho request: Authorization: Bearer <JWT hợp lệ có sub='2001', role='MEMBER', không gắn claim XML NameIdentifier>; chụp snapshot bảng Notifications/DeviceTokens/Schedules trước thao tác. 3) Gửi HTTP request `PUT /api/notifications/501/read` với dữ liệu: Không có request body. 4) Thu thập HTTP status code, header phản hồi và parse body JSON theo cấu trúc `ApiResponse<T>` (`success`, `message`, `data`). 5) Truy vấn lại DB và kiểm tra spy SignalR/FCM/SMTP: Đối chiếu trạng thái `IsRead` của NotificationId=501 và 601 với kỳ vọng xác thực. 6) Lưu bằng chứng kiểm thử đã che (mask) chuỗi JWT, device token và địa chỉ email nhạy cảm. |
| 7 | **Dữ liệu để kiểm thử** | Route: `PUT /api/notifications/501/read`; Auth: `Authorization: Bearer <JWT hợp lệ có sub='2001', role='MEMBER', không gắn claim XML NameIdentifier>`; Seed DB: User 2001 có NotificationId=501 (`IsRead=false`), User 2002 có NotificationId=601 (`IsRead=false`). |
| 8 | **Kết quả mong đợi** | HTTP 200 OK; `TryGetUserId` fallback sang `User.FindFirst("sub")` thành công, trả/cập nhật đúng dữ liệu của UserId=2001. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: Program.cs (AddJwtBearer/OnMessageReceived); NotificationsController.TryGetUserId. Đảm bảo tương thích cả token phát hành theo chuẩn OIDC `sub` lẫn .NET `ClaimTypes.NameIdentifier`. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 41. NOT-INBOX-0041 — Đánh dấu đã đọc toàn bộ thông báo — Xác thực JWT: Không gửi header Authorization [NOT-INBOX-0041]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 41 |
| 2 | **ID/Mã kiểm thử** | NOT-INBOX-0041 |
| 3 | **Tên kiểm thử** | Đánh dấu đã đọc toàn bộ thông báo — Xác thực JWT: Không gửi header Authorization [NOT-INBOX-0041] |
| 4 | **Mô tả kiểm thử** | Kiểm tra cơ chế xác thực JWT và trích xuất `userId` tại `PUT /api/notifications/read-all` trong tình huống: Không gửi header Authorization. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho NotificationService (ASP.NET Core 8 TestServer/Kestrel); SQL database riêng (NotificationDbContext) được reset sạch trước mỗi case; JWT Bearer cấu hình Issuer='JamesThewApi-Test', Audience='JamesThewClient-Test', ClockSkew=00:00:00, khóa ký đối xứng >= 32 byte chỉ dùng cho QA; SignalR IHubContext<NotificationsHub>, IFirebaseMessagingTransport và IEmailDispatcher gắn spy/stub kiểm soát được; tuyệt đối không dùng credential production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp dữ liệu nền: Seed NotificationId=501 (UserId=2001, IsRead=false, Title='VIP Alert') và NotificationId=601 (UserId=2002, IsRead=false). 2) Thiết lập header xác thực cho request: Bỏ trống header Authorization; chụp snapshot bảng Notifications/DeviceTokens/Schedules trước thao tác. 3) Gửi HTTP request `PUT /api/notifications/read-all` với dữ liệu: Không có request body. 4) Thu thập HTTP status code, header phản hồi và parse body JSON theo cấu trúc `ApiResponse<T>` (`success`, `message`, `data`). 5) Truy vấn lại DB và kiểm tra spy SignalR/FCM/SMTP: Đối chiếu trạng thái `IsRead` của NotificationId=501 và 601 với kỳ vọng xác thực. 6) Lưu bằng chứng kiểm thử đã che (mask) chuỗi JWT, device token và địa chỉ email nhạy cảm. |
| 7 | **Dữ liệu để kiểm thử** | Route: `PUT /api/notifications/read-all`; Auth: `Bỏ trống header Authorization`; Seed DB: User 2001 có NotificationId=501 (`IsRead=false`), User 2002 có NotificationId=601 (`IsRead=false`). |
| 8 | **Kết quả mong đợi** | HTTP 401 Unauthorized từ tầng JwtBearer middleware; không đi vào action controller; bảng Notifications giữ nguyên trạng thái `IsRead=false`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: Program.cs (AddJwtBearer/OnMessageReceived); NotificationsController.TryGetUserId. Kiểm tra chặn truy cập ẩn danh nhờ `[Authorize]` ở cấp `NotificationsController`. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 42. NOT-INBOX-0042 — Đánh dấu đã đọc toàn bộ thông báo — Xác thực JWT: Sai scheme Authorization (Basic thay vì Bearer) [NOT-INBOX-0042]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 42 |
| 2 | **ID/Mã kiểm thử** | NOT-INBOX-0042 |
| 3 | **Tên kiểm thử** | Đánh dấu đã đọc toàn bộ thông báo — Xác thực JWT: Sai scheme Authorization (Basic thay vì Bearer) [NOT-INBOX-0042] |
| 4 | **Mô tả kiểm thử** | Kiểm tra cơ chế xác thực JWT và trích xuất `userId` tại `PUT /api/notifications/read-all` trong tình huống: Sai scheme Authorization (Basic thay vì Bearer). |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho NotificationService (ASP.NET Core 8 TestServer/Kestrel); SQL database riêng (NotificationDbContext) được reset sạch trước mỗi case; JWT Bearer cấu hình Issuer='JamesThewApi-Test', Audience='JamesThewClient-Test', ClockSkew=00:00:00, khóa ký đối xứng >= 32 byte chỉ dùng cho QA; SignalR IHubContext<NotificationsHub>, IFirebaseMessagingTransport và IEmailDispatcher gắn spy/stub kiểm soát được; tuyệt đối không dùng credential production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp dữ liệu nền: Seed NotificationId=501 (UserId=2001, IsRead=false, Title='VIP Alert') và NotificationId=601 (UserId=2002, IsRead=false). 2) Thiết lập header xác thực cho request: Authorization: Basic dXNlcjIwMDE6cGFzcw==; chụp snapshot bảng Notifications/DeviceTokens/Schedules trước thao tác. 3) Gửi HTTP request `PUT /api/notifications/read-all` với dữ liệu: Không có request body. 4) Thu thập HTTP status code, header phản hồi và parse body JSON theo cấu trúc `ApiResponse<T>` (`success`, `message`, `data`). 5) Truy vấn lại DB và kiểm tra spy SignalR/FCM/SMTP: Đối chiếu trạng thái `IsRead` của NotificationId=501 và 601 với kỳ vọng xác thực. 6) Lưu bằng chứng kiểm thử đã che (mask) chuỗi JWT, device token và địa chỉ email nhạy cảm. |
| 7 | **Dữ liệu để kiểm thử** | Route: `PUT /api/notifications/read-all`; Auth: `Authorization: Basic dXNlcjIwMDE6cGFzcw==`; Seed DB: User 2001 có NotificationId=501 (`IsRead=false`), User 2002 có NotificationId=601 (`IsRead=false`). |
| 8 | **Kết quả mong đợi** | HTTP 401 Unauthorized; không tạo ClaimsPrincipal hợp lệ; dữ liệu thông báo của User 2001 không bị đọc hoặc cập nhật. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: Program.cs (AddJwtBearer/OnMessageReceived); NotificationsController.TryGetUserId. Đảm bảo chỉ `JwtBearerDefaults.AuthenticationScheme` được chấp nhận. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 43. NOT-INBOX-0043 — Đánh dấu đã đọc toàn bộ thông báo — Xác thực JWT: JWT hết hạn đúng biên giây (ClockSkew = 0) [NOT-INBOX-0043]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 43 |
| 2 | **ID/Mã kiểm thử** | NOT-INBOX-0043 |
| 3 | **Tên kiểm thử** | Đánh dấu đã đọc toàn bộ thông báo — Xác thực JWT: JWT hết hạn đúng biên giây (ClockSkew = 0) [NOT-INBOX-0043] |
| 4 | **Mô tả kiểm thử** | Kiểm tra cơ chế xác thực JWT và trích xuất `userId` tại `PUT /api/notifications/read-all` trong tình huống: JWT hết hạn đúng biên giây (ClockSkew = 0). |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho NotificationService (ASP.NET Core 8 TestServer/Kestrel); SQL database riêng (NotificationDbContext) được reset sạch trước mỗi case; JWT Bearer cấu hình Issuer='JamesThewApi-Test', Audience='JamesThewClient-Test', ClockSkew=00:00:00, khóa ký đối xứng >= 32 byte chỉ dùng cho QA; SignalR IHubContext<NotificationsHub>, IFirebaseMessagingTransport và IEmailDispatcher gắn spy/stub kiểm soát được; tuyệt đối không dùng credential production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp dữ liệu nền: Seed NotificationId=501 (UserId=2001, IsRead=false, Title='VIP Alert') và NotificationId=601 (UserId=2002, IsRead=false). 2) Thiết lập header xác thực cho request: Authorization: Bearer <JWT của User 2001 có exp = fixedUtcNow - 1s>; chụp snapshot bảng Notifications/DeviceTokens/Schedules trước thao tác. 3) Gửi HTTP request `PUT /api/notifications/read-all` với dữ liệu: Không có request body. 4) Thu thập HTTP status code, header phản hồi và parse body JSON theo cấu trúc `ApiResponse<T>` (`success`, `message`, `data`). 5) Truy vấn lại DB và kiểm tra spy SignalR/FCM/SMTP: Đối chiếu trạng thái `IsRead` của NotificationId=501 và 601 với kỳ vọng xác thực. 6) Lưu bằng chứng kiểm thử đã che (mask) chuỗi JWT, device token và địa chỉ email nhạy cảm. |
| 7 | **Dữ liệu để kiểm thử** | Route: `PUT /api/notifications/read-all`; Auth: `Authorization: Bearer <JWT của User 2001 có exp = fixedUtcNow - 1s>`; Seed DB: User 2001 có NotificationId=501 (`IsRead=false`), User 2002 có NotificationId=601 (`IsRead=false`). |
| 8 | **Kết quả mong đợi** | HTTP 401 Unauthorized ngay tại biên hết hạn vì `Program.cs` đặt `ClockSkew = TimeSpan.Zero`; không trả dữ liệu cũ. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: Program.cs (AddJwtBearer/OnMessageReceived); NotificationsController.TryGetUserId. Xác nhận không có cửa sổ ân hạn 5 phút mặc định của ASP.NET Core. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 44. NOT-INBOX-0044 — Đánh dấu đã đọc toàn bộ thông báo — Xác thực JWT: JWT bị sửa chữ ký HMAC [NOT-INBOX-0044]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 44 |
| 2 | **ID/Mã kiểm thử** | NOT-INBOX-0044 |
| 3 | **Tên kiểm thử** | Đánh dấu đã đọc toàn bộ thông báo — Xác thực JWT: JWT bị sửa chữ ký HMAC [NOT-INBOX-0044] |
| 4 | **Mô tả kiểm thử** | Kiểm tra cơ chế xác thực JWT và trích xuất `userId` tại `PUT /api/notifications/read-all` trong tình huống: JWT bị sửa chữ ký HMAC. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho NotificationService (ASP.NET Core 8 TestServer/Kestrel); SQL database riêng (NotificationDbContext) được reset sạch trước mỗi case; JWT Bearer cấu hình Issuer='JamesThewApi-Test', Audience='JamesThewClient-Test', ClockSkew=00:00:00, khóa ký đối xứng >= 32 byte chỉ dùng cho QA; SignalR IHubContext<NotificationsHub>, IFirebaseMessagingTransport và IEmailDispatcher gắn spy/stub kiểm soát được; tuyệt đối không dùng credential production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp dữ liệu nền: Seed NotificationId=501 (UserId=2001, IsRead=false, Title='VIP Alert') và NotificationId=601 (UserId=2002, IsRead=false). 2) Thiết lập header xác thực cho request: Authorization: Bearer <JWT User 2001 bị thay đổi ký tự cuối phần signature>; chụp snapshot bảng Notifications/DeviceTokens/Schedules trước thao tác. 3) Gửi HTTP request `PUT /api/notifications/read-all` với dữ liệu: Không có request body. 4) Thu thập HTTP status code, header phản hồi và parse body JSON theo cấu trúc `ApiResponse<T>` (`success`, `message`, `data`). 5) Truy vấn lại DB và kiểm tra spy SignalR/FCM/SMTP: Đối chiếu trạng thái `IsRead` của NotificationId=501 và 601 với kỳ vọng xác thực. 6) Lưu bằng chứng kiểm thử đã che (mask) chuỗi JWT, device token và địa chỉ email nhạy cảm. |
| 7 | **Dữ liệu để kiểm thử** | Route: `PUT /api/notifications/read-all`; Auth: `Authorization: Bearer <JWT User 2001 bị thay đổi ký tự cuối phần signature>`; Seed DB: User 2001 có NotificationId=501 (`IsRead=false`), User 2002 có NotificationId=601 (`IsRead=false`). |
| 8 | **Kết quả mong đợi** | HTTP 401 Unauthorized do `ValidateIssuerSigningKey=true`; DB không phát sinh thay đổi. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: Program.cs (AddJwtBearer/OnMessageReceived); NotificationsController.TryGetUserId. Ngăn giả mạo token để đọc trộm hộp thư thông báo người khác. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 45. NOT-INBOX-0045 — Đánh dấu đã đọc toàn bộ thông báo — Xác thực JWT: JWT sai Issuer [NOT-INBOX-0045]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 45 |
| 2 | **ID/Mã kiểm thử** | NOT-INBOX-0045 |
| 3 | **Tên kiểm thử** | Đánh dấu đã đọc toàn bộ thông báo — Xác thực JWT: JWT sai Issuer [NOT-INBOX-0045] |
| 4 | **Mô tả kiểm thử** | Kiểm tra cơ chế xác thực JWT và trích xuất `userId` tại `PUT /api/notifications/read-all` trong tình huống: JWT sai Issuer. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho NotificationService (ASP.NET Core 8 TestServer/Kestrel); SQL database riêng (NotificationDbContext) được reset sạch trước mỗi case; JWT Bearer cấu hình Issuer='JamesThewApi-Test', Audience='JamesThewClient-Test', ClockSkew=00:00:00, khóa ký đối xứng >= 32 byte chỉ dùng cho QA; SignalR IHubContext<NotificationsHub>, IFirebaseMessagingTransport và IEmailDispatcher gắn spy/stub kiểm soát được; tuyệt đối không dùng credential production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp dữ liệu nền: Seed NotificationId=501 (UserId=2001, IsRead=false, Title='VIP Alert') và NotificationId=601 (UserId=2002, IsRead=false). 2) Thiết lập header xác thực cho request: Authorization: Bearer <JWT ký đúng key nhưng iss='OtherServiceIssuer'>; chụp snapshot bảng Notifications/DeviceTokens/Schedules trước thao tác. 3) Gửi HTTP request `PUT /api/notifications/read-all` với dữ liệu: Không có request body. 4) Thu thập HTTP status code, header phản hồi và parse body JSON theo cấu trúc `ApiResponse<T>` (`success`, `message`, `data`). 5) Truy vấn lại DB và kiểm tra spy SignalR/FCM/SMTP: Đối chiếu trạng thái `IsRead` của NotificationId=501 và 601 với kỳ vọng xác thực. 6) Lưu bằng chứng kiểm thử đã che (mask) chuỗi JWT, device token và địa chỉ email nhạy cảm. |
| 7 | **Dữ liệu để kiểm thử** | Route: `PUT /api/notifications/read-all`; Auth: `Authorization: Bearer <JWT ký đúng key nhưng iss='OtherServiceIssuer'>`; Seed DB: User 2001 có NotificationId=501 (`IsRead=false`), User 2002 có NotificationId=601 (`IsRead=false`). |
| 8 | **Kết quả mong đợi** | HTTP 401 Unauthorized do `ValidateIssuer=true` không khớp `ValidIssuer`; không lộ thông báo. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: Program.cs (AddJwtBearer/OnMessageReceived); NotificationsController.TryGetUserId. Bảo vệ biên xác thực liên dịch vụ. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 46. NOT-INBOX-0046 — Đánh dấu đã đọc toàn bộ thông báo — Xác thực JWT: JWT sai Audience [NOT-INBOX-0046]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 46 |
| 2 | **ID/Mã kiểm thử** | NOT-INBOX-0046 |
| 3 | **Tên kiểm thử** | Đánh dấu đã đọc toàn bộ thông báo — Xác thực JWT: JWT sai Audience [NOT-INBOX-0046] |
| 4 | **Mô tả kiểm thử** | Kiểm tra cơ chế xác thực JWT và trích xuất `userId` tại `PUT /api/notifications/read-all` trong tình huống: JWT sai Audience. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho NotificationService (ASP.NET Core 8 TestServer/Kestrel); SQL database riêng (NotificationDbContext) được reset sạch trước mỗi case; JWT Bearer cấu hình Issuer='JamesThewApi-Test', Audience='JamesThewClient-Test', ClockSkew=00:00:00, khóa ký đối xứng >= 32 byte chỉ dùng cho QA; SignalR IHubContext<NotificationsHub>, IFirebaseMessagingTransport và IEmailDispatcher gắn spy/stub kiểm soát được; tuyệt đối không dùng credential production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp dữ liệu nền: Seed NotificationId=501 (UserId=2001, IsRead=false, Title='VIP Alert') và NotificationId=601 (UserId=2002, IsRead=false). 2) Thiết lập header xác thực cho request: Authorization: Bearer <JWT ký đúng key, đúng iss nhưng aud='MobileInternalInvalid'>; chụp snapshot bảng Notifications/DeviceTokens/Schedules trước thao tác. 3) Gửi HTTP request `PUT /api/notifications/read-all` với dữ liệu: Không có request body. 4) Thu thập HTTP status code, header phản hồi và parse body JSON theo cấu trúc `ApiResponse<T>` (`success`, `message`, `data`). 5) Truy vấn lại DB và kiểm tra spy SignalR/FCM/SMTP: Đối chiếu trạng thái `IsRead` của NotificationId=501 và 601 với kỳ vọng xác thực. 6) Lưu bằng chứng kiểm thử đã che (mask) chuỗi JWT, device token và địa chỉ email nhạy cảm. |
| 7 | **Dữ liệu để kiểm thử** | Route: `PUT /api/notifications/read-all`; Auth: `Authorization: Bearer <JWT ký đúng key, đúng iss nhưng aud='MobileInternalInvalid'>`; Seed DB: User 2001 có NotificationId=501 (`IsRead=false`), User 2002 có NotificationId=601 (`IsRead=false`). |
| 8 | **Kết quả mong đợi** | HTTP 401 Unauthorized do `ValidateAudience=true`; DB giữ nguyên. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: Program.cs (AddJwtBearer/OnMessageReceived); NotificationsController.TryGetUserId. Đảm bảo token sai đối tượng nhận bị từ chối. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 47. NOT-INBOX-0047 — Đánh dấu đã đọc toàn bộ thông báo — Xác thực JWT: JWT hợp lệ chữ ký nhưng thiếu cả NameIdentifier và sub [NOT-INBOX-0047]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 47 |
| 2 | **ID/Mã kiểm thử** | NOT-INBOX-0047 |
| 3 | **Tên kiểm thử** | Đánh dấu đã đọc toàn bộ thông báo — Xác thực JWT: JWT hợp lệ chữ ký nhưng thiếu cả NameIdentifier và sub [NOT-INBOX-0047] |
| 4 | **Mô tả kiểm thử** | Kiểm tra cơ chế xác thực JWT và trích xuất `userId` tại `PUT /api/notifications/read-all` trong tình huống: JWT hợp lệ chữ ký nhưng thiếu cả NameIdentifier và sub. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho NotificationService (ASP.NET Core 8 TestServer/Kestrel); SQL database riêng (NotificationDbContext) được reset sạch trước mỗi case; JWT Bearer cấu hình Issuer='JamesThewApi-Test', Audience='JamesThewClient-Test', ClockSkew=00:00:00, khóa ký đối xứng >= 32 byte chỉ dùng cho QA; SignalR IHubContext<NotificationsHub>, IFirebaseMessagingTransport và IEmailDispatcher gắn spy/stub kiểm soát được; tuyệt đối không dùng credential production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp dữ liệu nền: Seed NotificationId=501 (UserId=2001, IsRead=false, Title='VIP Alert') và NotificationId=601 (UserId=2002, IsRead=false). 2) Thiết lập header xác thực cho request: Authorization: Bearer <JWT chỉ chứa claim role='MEMBER', email='m1@example.test', không có nameid/sub>; chụp snapshot bảng Notifications/DeviceTokens/Schedules trước thao tác. 3) Gửi HTTP request `PUT /api/notifications/read-all` với dữ liệu: Không có request body. 4) Thu thập HTTP status code, header phản hồi và parse body JSON theo cấu trúc `ApiResponse<T>` (`success`, `message`, `data`). 5) Truy vấn lại DB và kiểm tra spy SignalR/FCM/SMTP: Đối chiếu trạng thái `IsRead` của NotificationId=501 và 601 với kỳ vọng xác thực. 6) Lưu bằng chứng kiểm thử đã che (mask) chuỗi JWT, device token và địa chỉ email nhạy cảm. |
| 7 | **Dữ liệu để kiểm thử** | Route: `PUT /api/notifications/read-all`; Auth: `Authorization: Bearer <JWT chỉ chứa claim role='MEMBER', email='m1@example.test', không có nameid/sub>`; Seed DB: User 2001 có NotificationId=501 (`IsRead=false`), User 2002 có NotificationId=601 (`IsRead=false`). |
| 8 | **Kết quả mong đợi** | Middleware cho qua nhưng `TryGetUserId` thất bại -> HTTP 401 Unauthorized kèm JSON `{"success":false,"message":"Unauthorized."}`; DB không đổi. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: Program.cs (AddJwtBearer/OnMessageReceived); NotificationsController.TryGetUserId. Kiểm tra nhánh phòng thủ `if (!TryGetUserId(out var userId))` trong `NotificationsController`. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 48. NOT-INBOX-0048 — Đánh dấu đã đọc toàn bộ thông báo — Xác thực JWT: JWT có claim sub không phải số nguyên [NOT-INBOX-0048]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 48 |
| 2 | **ID/Mã kiểm thử** | NOT-INBOX-0048 |
| 3 | **Tên kiểm thử** | Đánh dấu đã đọc toàn bộ thông báo — Xác thực JWT: JWT có claim sub không phải số nguyên [NOT-INBOX-0048] |
| 4 | **Mô tả kiểm thử** | Kiểm tra cơ chế xác thực JWT và trích xuất `userId` tại `PUT /api/notifications/read-all` trong tình huống: JWT có claim sub không phải số nguyên. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho NotificationService (ASP.NET Core 8 TestServer/Kestrel); SQL database riêng (NotificationDbContext) được reset sạch trước mỗi case; JWT Bearer cấu hình Issuer='JamesThewApi-Test', Audience='JamesThewClient-Test', ClockSkew=00:00:00, khóa ký đối xứng >= 32 byte chỉ dùng cho QA; SignalR IHubContext<NotificationsHub>, IFirebaseMessagingTransport và IEmailDispatcher gắn spy/stub kiểm soát được; tuyệt đối không dùng credential production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp dữ liệu nền: Seed NotificationId=501 (UserId=2001, IsRead=false, Title='VIP Alert') và NotificationId=601 (UserId=2002, IsRead=false). 2) Thiết lập header xác thực cho request: Authorization: Bearer <JWT có sub='usr-uuid-abc' không parse được sang int32>; chụp snapshot bảng Notifications/DeviceTokens/Schedules trước thao tác. 3) Gửi HTTP request `PUT /api/notifications/read-all` với dữ liệu: Không có request body. 4) Thu thập HTTP status code, header phản hồi và parse body JSON theo cấu trúc `ApiResponse<T>` (`success`, `message`, `data`). 5) Truy vấn lại DB và kiểm tra spy SignalR/FCM/SMTP: Đối chiếu trạng thái `IsRead` của NotificationId=501 và 601 với kỳ vọng xác thực. 6) Lưu bằng chứng kiểm thử đã che (mask) chuỗi JWT, device token và địa chỉ email nhạy cảm. |
| 7 | **Dữ liệu để kiểm thử** | Route: `PUT /api/notifications/read-all`; Auth: `Authorization: Bearer <JWT có sub='usr-uuid-abc' không parse được sang int32>`; Seed DB: User 2001 có NotificationId=501 (`IsRead=false`), User 2002 có NotificationId=601 (`IsRead=false`). |
| 8 | **Kết quả mong đợi** | HTTP 401 Unauthorized với body `ApiResponse.Fail("Unauthorized.")` do `int.TryParse` trả `false`; không ném FormatException 500. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: Program.cs (AddJwtBearer/OnMessageReceived); NotificationsController.TryGetUserId. Xác minh an toàn kiểu dữ liệu khi đọc claim định danh. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 49. NOT-INBOX-0049 — Đánh dấu đã đọc toàn bộ thông báo — Xác thực JWT: Truyền JWT qua query ?access_token= trên REST endpoint [NOT-INBOX-0049]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 49 |
| 2 | **ID/Mã kiểm thử** | NOT-INBOX-0049 |
| 3 | **Tên kiểm thử** | Đánh dấu đã đọc toàn bộ thông báo — Xác thực JWT: Truyền JWT qua query ?access_token= trên REST endpoint [NOT-INBOX-0049] |
| 4 | **Mô tả kiểm thử** | Kiểm tra cơ chế xác thực JWT và trích xuất `userId` tại `PUT /api/notifications/read-all` trong tình huống: Truyền JWT qua query ?access_token= trên REST endpoint. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho NotificationService (ASP.NET Core 8 TestServer/Kestrel); SQL database riêng (NotificationDbContext) được reset sạch trước mỗi case; JWT Bearer cấu hình Issuer='JamesThewApi-Test', Audience='JamesThewClient-Test', ClockSkew=00:00:00, khóa ký đối xứng >= 32 byte chỉ dùng cho QA; SignalR IHubContext<NotificationsHub>, IFirebaseMessagingTransport và IEmailDispatcher gắn spy/stub kiểm soát được; tuyệt đối không dùng credential production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp dữ liệu nền: Seed NotificationId=501 (UserId=2001, IsRead=false, Title='VIP Alert') và NotificationId=601 (UserId=2002, IsRead=false). 2) Thiết lập header xác thực cho request: Không gửi header Authorization; gắn `?access_token=<JWT hợp lệ User 2001>` vào URL REST `/api/notifications...`; chụp snapshot bảng Notifications/DeviceTokens/Schedules trước thao tác. 3) Gửi HTTP request `PUT /api/notifications/read-all?access_token=VALID_JWT_2001` với dữ liệu: Không có request body. 4) Thu thập HTTP status code, header phản hồi và parse body JSON theo cấu trúc `ApiResponse<T>` (`success`, `message`, `data`). 5) Truy vấn lại DB và kiểm tra spy SignalR/FCM/SMTP: Đối chiếu trạng thái `IsRead` của NotificationId=501 và 601 với kỳ vọng xác thực. 6) Lưu bằng chứng kiểm thử đã che (mask) chuỗi JWT, device token và địa chỉ email nhạy cảm. |
| 7 | **Dữ liệu để kiểm thử** | Route: `PUT /api/notifications/read-all`; Auth: `Không gửi header Authorization; gắn `?access_token=<JWT hợp lệ User 2001>` vào URL REST `/api/notifications...``; Seed DB: User 2001 có NotificationId=501 (`IsRead=false`), User 2002 có NotificationId=601 (`IsRead=false`). |
| 8 | **Kết quả mong đợi** | HTTP 401 Unauthorized vì `OnMessageReceived` trong `Program.cs` chỉ đọc `access_token` khi path bắt đầu bằng `/hub/notifications`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: Program.cs (AddJwtBearer/OnMessageReceived); NotificationsController.TryGetUserId. Ngăn rò rỉ token qua URL/access log trên các API REST thông thường. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 50. NOT-INBOX-0050 — Đánh dấu đã đọc toàn bộ thông báo — Xác thực JWT: JWT hợp lệ chỉ dùng claim chuẩn OIDC `sub` (không có ClaimTypes.NameIdentifier) [NOT-INBOX-0050]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 50 |
| 2 | **ID/Mã kiểm thử** | NOT-INBOX-0050 |
| 3 | **Tên kiểm thử** | Đánh dấu đã đọc toàn bộ thông báo — Xác thực JWT: JWT hợp lệ chỉ dùng claim chuẩn OIDC `sub` (không có ClaimTypes.NameIdentifier) [NOT-INBOX-0050] |
| 4 | **Mô tả kiểm thử** | Kiểm tra cơ chế xác thực JWT và trích xuất `userId` tại `PUT /api/notifications/read-all` trong tình huống: JWT hợp lệ chỉ dùng claim chuẩn OIDC `sub` (không có ClaimTypes.NameIdentifier). |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho NotificationService (ASP.NET Core 8 TestServer/Kestrel); SQL database riêng (NotificationDbContext) được reset sạch trước mỗi case; JWT Bearer cấu hình Issuer='JamesThewApi-Test', Audience='JamesThewClient-Test', ClockSkew=00:00:00, khóa ký đối xứng >= 32 byte chỉ dùng cho QA; SignalR IHubContext<NotificationsHub>, IFirebaseMessagingTransport và IEmailDispatcher gắn spy/stub kiểm soát được; tuyệt đối không dùng credential production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp dữ liệu nền: Seed NotificationId=501 (UserId=2001, IsRead=false, Title='VIP Alert') và NotificationId=601 (UserId=2002, IsRead=false). 2) Thiết lập header xác thực cho request: Authorization: Bearer <JWT hợp lệ có sub='2001', role='MEMBER', không gắn claim XML NameIdentifier>; chụp snapshot bảng Notifications/DeviceTokens/Schedules trước thao tác. 3) Gửi HTTP request `PUT /api/notifications/read-all` với dữ liệu: Không có request body. 4) Thu thập HTTP status code, header phản hồi và parse body JSON theo cấu trúc `ApiResponse<T>` (`success`, `message`, `data`). 5) Truy vấn lại DB và kiểm tra spy SignalR/FCM/SMTP: Đối chiếu trạng thái `IsRead` của NotificationId=501 và 601 với kỳ vọng xác thực. 6) Lưu bằng chứng kiểm thử đã che (mask) chuỗi JWT, device token và địa chỉ email nhạy cảm. |
| 7 | **Dữ liệu để kiểm thử** | Route: `PUT /api/notifications/read-all`; Auth: `Authorization: Bearer <JWT hợp lệ có sub='2001', role='MEMBER', không gắn claim XML NameIdentifier>`; Seed DB: User 2001 có NotificationId=501 (`IsRead=false`), User 2002 có NotificationId=601 (`IsRead=false`). |
| 8 | **Kết quả mong đợi** | HTTP 200 OK; `TryGetUserId` fallback sang `User.FindFirst("sub")` thành công, trả/cập nhật đúng dữ liệu của UserId=2001. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: Program.cs (AddJwtBearer/OnMessageReceived); NotificationsController.TryGetUserId. Đảm bảo tương thích cả token phát hành theo chuẩn OIDC `sub` lẫn .NET `ClaimTypes.NameIdentifier`. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 51. NOT-INBOX-0051 — GET /api/notifications — Member còn hạn VIP với hộp thư rỗng (0 bản ghi) [NOT-INBOX-0051]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 51 |
| 2 | **ID/Mã kiểm thử** | NOT-INBOX-0051 |
| 3 | **Tên kiểm thử** | GET /api/notifications — Member còn hạn VIP với hộp thư rỗng (0 bản ghi) [NOT-INBOX-0051] |
| 4 | **Mô tả kiểm thử** | Xác minh `GetAllAsync` cho `Member còn hạn VIP` (còn hạn +30 ngày) khi hộp thư rỗng (0 bản ghi). |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho NotificationService (ASP.NET Core 8 TestServer/Kestrel); SQL database riêng (NotificationDbContext) được reset sạch trước mỗi case; JWT Bearer cấu hình Issuer='JamesThewApi-Test', Audience='JamesThewClient-Test', ClockSkew=00:00:00, khóa ký đối xứng >= 32 byte chỉ dùng cho QA; SignalR IHubContext<NotificationsHub>, IFirebaseMessagingTransport và IEmailDispatcher gắn spy/stub kiểm soát được; tuyệt đối không dùng credential production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp dữ liệu nền: DB không có bản ghi nào của user đang gọi (nhưng có 4 bản ghi của UserId=9999). 2) Thiết lập header xác thực cho request: Authorization: Bearer <JWT hợp lệ NameIdentifier='2001', role='MEMBER'>; chụp snapshot bảng Notifications/DeviceTokens/Schedules trước thao tác. 3) Gửi HTTP request `GET /api/notifications` với dữ liệu: Không có body. 4) Thu thập HTTP status code, header phản hồi và parse body JSON theo cấu trúc `ApiResponse<T>` (`success`, `message`, `data`). 5) Truy vấn lại DB và kiểm tra spy SignalR/FCM/SMTP: Đếm số phần tử `data`, kiểm tra thứ tự `createdAt` giảm dần và tất cả `item.userId == 2001`. 6) Lưu bằng chứng kiểm thử đã che (mask) chuỗi JWT, device token và địa chỉ email nhạy cảm. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member còn hạn VIP (`UserId=2001`, `Role=MEMBER`); Route: `GET /api/notifications`; Seed: DB không có bản ghi nào của user đang gọi (nhưng có 4 bản ghi của UserId=9999). |
| 8 | **Kết quả mong đợi** | HTTP 200 OK; `success=true`, `data=[]` (mảng rỗng), không lẫn bất kỳ bản ghi nào của UserId=9999. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationsController.GetAll; NotificationApplicationService.GetAllAsync. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 52. NOT-INBOX-0052 — GET /api/notifications — Member còn hạn VIP với hỗn hợp 3 chưa đọc + 2 đã đọc theo thứ tự thời gian [NOT-INBOX-0052]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 52 |
| 2 | **ID/Mã kiểm thử** | NOT-INBOX-0052 |
| 3 | **Tên kiểm thử** | GET /api/notifications — Member còn hạn VIP với hỗn hợp 3 chưa đọc + 2 đã đọc theo thứ tự thời gian [NOT-INBOX-0052] |
| 4 | **Mô tả kiểm thử** | Xác minh `GetAllAsync` cho `Member còn hạn VIP` (còn hạn +30 ngày) khi hỗn hợp 3 chưa đọc + 2 đã đọc theo thứ tự thời gian. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho NotificationService (ASP.NET Core 8 TestServer/Kestrel); SQL database riêng (NotificationDbContext) được reset sạch trước mỗi case; JWT Bearer cấu hình Issuer='JamesThewApi-Test', Audience='JamesThewClient-Test', ClockSkew=00:00:00, khóa ký đối xứng >= 32 byte chỉ dùng cho QA; SignalR IHubContext<NotificationsHub>, IFirebaseMessagingTransport và IEmailDispatcher gắn spy/stub kiểm soát được; tuyệt đối không dùng credential production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp dữ liệu nền: Seed 5 thông báo của actor với CreatedAt lần lượt T-50m (read), T-40m (unread), T-30m (read), T-20m (unread), T-5m (unread). 2) Thiết lập header xác thực cho request: Authorization: Bearer <JWT hợp lệ NameIdentifier='2001', role='MEMBER'>; chụp snapshot bảng Notifications/DeviceTokens/Schedules trước thao tác. 3) Gửi HTTP request `GET /api/notifications` với dữ liệu: Không có body. 4) Thu thập HTTP status code, header phản hồi và parse body JSON theo cấu trúc `ApiResponse<T>` (`success`, `message`, `data`). 5) Truy vấn lại DB và kiểm tra spy SignalR/FCM/SMTP: Đếm số phần tử `data`, kiểm tra thứ tự `createdAt` giảm dần và tất cả `item.userId == 2001`. 6) Lưu bằng chứng kiểm thử đã che (mask) chuỗi JWT, device token và địa chỉ email nhạy cảm. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member còn hạn VIP (`UserId=2001`, `Role=MEMBER`); Route: `GET /api/notifications`; Seed: Seed 5 thông báo của actor với CreatedAt lần lượt T-50m (read), T-40m (unread), T-30m (read), T-20m (unread), T-5m (unread). |
| 8 | **Kết quả mong đợi** | HTTP 200 OK; `data` trả đủ 5 phần tử sắp xếp giảm dần theo `CreatedAt` (`T-5m` đứng đầu, `T-50m` đứng cuối), giữ đúng cờ `isRead` từng dòng. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationsController.GetAll; NotificationApplicationService.GetAllAsync. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 53. NOT-INBOX-0053 — GET /api/notifications — Member còn hạn VIP với cô lập dữ liệu đa người dùng [NOT-INBOX-0053]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 53 |
| 2 | **ID/Mã kiểm thử** | NOT-INBOX-0053 |
| 3 | **Tên kiểm thử** | GET /api/notifications — Member còn hạn VIP với cô lập dữ liệu đa người dùng [NOT-INBOX-0053] |
| 4 | **Mô tả kiểm thử** | Xác minh `GetAllAsync` cho `Member còn hạn VIP` (còn hạn +30 ngày) khi cô lập dữ liệu đa người dùng. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho NotificationService (ASP.NET Core 8 TestServer/Kestrel); SQL database riêng (NotificationDbContext) được reset sạch trước mỗi case; JWT Bearer cấu hình Issuer='JamesThewApi-Test', Audience='JamesThewClient-Test', ClockSkew=00:00:00, khóa ký đối xứng >= 32 byte chỉ dùng cho QA; SignalR IHubContext<NotificationsHub>, IFirebaseMessagingTransport và IEmailDispatcher gắn spy/stub kiểm soát được; tuyệt đối không dùng credential production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp dữ liệu nền: Seed 2 thông báo cho actor hiện tại và 10 thông báo (chứa nội dung riêng tư) cho UserId=2002. 2) Thiết lập header xác thực cho request: Authorization: Bearer <JWT hợp lệ NameIdentifier='2001', role='MEMBER'>; chụp snapshot bảng Notifications/DeviceTokens/Schedules trước thao tác. 3) Gửi HTTP request `GET /api/notifications` với dữ liệu: Không có body. 4) Thu thập HTTP status code, header phản hồi và parse body JSON theo cấu trúc `ApiResponse<T>` (`success`, `message`, `data`). 5) Truy vấn lại DB và kiểm tra spy SignalR/FCM/SMTP: Đếm số phần tử `data`, kiểm tra thứ tự `createdAt` giảm dần và tất cả `item.userId == 2001`. 6) Lưu bằng chứng kiểm thử đã che (mask) chuỗi JWT, device token và địa chỉ email nhạy cảm. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member còn hạn VIP (`UserId=2001`, `Role=MEMBER`); Route: `GET /api/notifications`; Seed: Seed 2 thông báo cho actor hiện tại và 10 thông báo (chứa nội dung riêng tư) cho UserId=2002. |
| 8 | **Kết quả mong đợi** | HTTP 200 OK; `data` chỉ chứa đúng 2 bản ghi có `userId` khớp JWT của actor; tuyệt đối không lộ 10 bản ghi của UserId=2002. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationsController.GetAll; NotificationApplicationService.GetAllAsync. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 54. NOT-INBOX-0054 — GET /api/notifications — Member đã hết hạn VIP với hộp thư rỗng (0 bản ghi) [NOT-INBOX-0054]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 54 |
| 2 | **ID/Mã kiểm thử** | NOT-INBOX-0054 |
| 3 | **Tên kiểm thử** | GET /api/notifications — Member đã hết hạn VIP với hộp thư rỗng (0 bản ghi) [NOT-INBOX-0054] |
| 4 | **Mô tả kiểm thử** | Xác minh `GetAllAsync` cho `Member đã hết hạn VIP` (đã hết hạn -5 ngày (vẫn được xem hộp thư cá nhân)) khi hộp thư rỗng (0 bản ghi). |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho NotificationService (ASP.NET Core 8 TestServer/Kestrel); SQL database riêng (NotificationDbContext) được reset sạch trước mỗi case; JWT Bearer cấu hình Issuer='JamesThewApi-Test', Audience='JamesThewClient-Test', ClockSkew=00:00:00, khóa ký đối xứng >= 32 byte chỉ dùng cho QA; SignalR IHubContext<NotificationsHub>, IFirebaseMessagingTransport và IEmailDispatcher gắn spy/stub kiểm soát được; tuyệt đối không dùng credential production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp dữ liệu nền: DB không có bản ghi nào của user đang gọi (nhưng có 4 bản ghi của UserId=9999). 2) Thiết lập header xác thực cho request: Authorization: Bearer <JWT hợp lệ NameIdentifier='2003', role='MEMBER'>; chụp snapshot bảng Notifications/DeviceTokens/Schedules trước thao tác. 3) Gửi HTTP request `GET /api/notifications` với dữ liệu: Không có body. 4) Thu thập HTTP status code, header phản hồi và parse body JSON theo cấu trúc `ApiResponse<T>` (`success`, `message`, `data`). 5) Truy vấn lại DB và kiểm tra spy SignalR/FCM/SMTP: Đếm số phần tử `data`, kiểm tra thứ tự `createdAt` giảm dần và tất cả `item.userId == 2003`. 6) Lưu bằng chứng kiểm thử đã che (mask) chuỗi JWT, device token và địa chỉ email nhạy cảm. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member đã hết hạn VIP (`UserId=2003`, `Role=MEMBER`); Route: `GET /api/notifications`; Seed: DB không có bản ghi nào của user đang gọi (nhưng có 4 bản ghi của UserId=9999). |
| 8 | **Kết quả mong đợi** | HTTP 200 OK; `success=true`, `data=[]` (mảng rỗng), không lẫn bất kỳ bản ghi nào của UserId=9999. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationsController.GetAll; NotificationApplicationService.GetAllAsync. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 55. NOT-INBOX-0055 — GET /api/notifications — Member đã hết hạn VIP với hỗn hợp 3 chưa đọc + 2 đã đọc theo thứ tự thời gian [NOT-INBOX-0055]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 55 |
| 2 | **ID/Mã kiểm thử** | NOT-INBOX-0055 |
| 3 | **Tên kiểm thử** | GET /api/notifications — Member đã hết hạn VIP với hỗn hợp 3 chưa đọc + 2 đã đọc theo thứ tự thời gian [NOT-INBOX-0055] |
| 4 | **Mô tả kiểm thử** | Xác minh `GetAllAsync` cho `Member đã hết hạn VIP` (đã hết hạn -5 ngày (vẫn được xem hộp thư cá nhân)) khi hỗn hợp 3 chưa đọc + 2 đã đọc theo thứ tự thời gian. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho NotificationService (ASP.NET Core 8 TestServer/Kestrel); SQL database riêng (NotificationDbContext) được reset sạch trước mỗi case; JWT Bearer cấu hình Issuer='JamesThewApi-Test', Audience='JamesThewClient-Test', ClockSkew=00:00:00, khóa ký đối xứng >= 32 byte chỉ dùng cho QA; SignalR IHubContext<NotificationsHub>, IFirebaseMessagingTransport và IEmailDispatcher gắn spy/stub kiểm soát được; tuyệt đối không dùng credential production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp dữ liệu nền: Seed 5 thông báo của actor với CreatedAt lần lượt T-50m (read), T-40m (unread), T-30m (read), T-20m (unread), T-5m (unread). 2) Thiết lập header xác thực cho request: Authorization: Bearer <JWT hợp lệ NameIdentifier='2003', role='MEMBER'>; chụp snapshot bảng Notifications/DeviceTokens/Schedules trước thao tác. 3) Gửi HTTP request `GET /api/notifications` với dữ liệu: Không có body. 4) Thu thập HTTP status code, header phản hồi và parse body JSON theo cấu trúc `ApiResponse<T>` (`success`, `message`, `data`). 5) Truy vấn lại DB và kiểm tra spy SignalR/FCM/SMTP: Đếm số phần tử `data`, kiểm tra thứ tự `createdAt` giảm dần và tất cả `item.userId == 2003`. 6) Lưu bằng chứng kiểm thử đã che (mask) chuỗi JWT, device token và địa chỉ email nhạy cảm. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member đã hết hạn VIP (`UserId=2003`, `Role=MEMBER`); Route: `GET /api/notifications`; Seed: Seed 5 thông báo của actor với CreatedAt lần lượt T-50m (read), T-40m (unread), T-30m (read), T-20m (unread), T-5m (unread). |
| 8 | **Kết quả mong đợi** | HTTP 200 OK; `data` trả đủ 5 phần tử sắp xếp giảm dần theo `CreatedAt` (`T-5m` đứng đầu, `T-50m` đứng cuối), giữ đúng cờ `isRead` từng dòng. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationsController.GetAll; NotificationApplicationService.GetAllAsync. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 56. NOT-INBOX-0056 — GET /api/notifications — Member đã hết hạn VIP với cô lập dữ liệu đa người dùng [NOT-INBOX-0056]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 56 |
| 2 | **ID/Mã kiểm thử** | NOT-INBOX-0056 |
| 3 | **Tên kiểm thử** | GET /api/notifications — Member đã hết hạn VIP với cô lập dữ liệu đa người dùng [NOT-INBOX-0056] |
| 4 | **Mô tả kiểm thử** | Xác minh `GetAllAsync` cho `Member đã hết hạn VIP` (đã hết hạn -5 ngày (vẫn được xem hộp thư cá nhân)) khi cô lập dữ liệu đa người dùng. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho NotificationService (ASP.NET Core 8 TestServer/Kestrel); SQL database riêng (NotificationDbContext) được reset sạch trước mỗi case; JWT Bearer cấu hình Issuer='JamesThewApi-Test', Audience='JamesThewClient-Test', ClockSkew=00:00:00, khóa ký đối xứng >= 32 byte chỉ dùng cho QA; SignalR IHubContext<NotificationsHub>, IFirebaseMessagingTransport và IEmailDispatcher gắn spy/stub kiểm soát được; tuyệt đối không dùng credential production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp dữ liệu nền: Seed 2 thông báo cho actor hiện tại và 10 thông báo (chứa nội dung riêng tư) cho UserId=2002. 2) Thiết lập header xác thực cho request: Authorization: Bearer <JWT hợp lệ NameIdentifier='2003', role='MEMBER'>; chụp snapshot bảng Notifications/DeviceTokens/Schedules trước thao tác. 3) Gửi HTTP request `GET /api/notifications` với dữ liệu: Không có body. 4) Thu thập HTTP status code, header phản hồi và parse body JSON theo cấu trúc `ApiResponse<T>` (`success`, `message`, `data`). 5) Truy vấn lại DB và kiểm tra spy SignalR/FCM/SMTP: Đếm số phần tử `data`, kiểm tra thứ tự `createdAt` giảm dần và tất cả `item.userId == 2003`. 6) Lưu bằng chứng kiểm thử đã che (mask) chuỗi JWT, device token và địa chỉ email nhạy cảm. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member đã hết hạn VIP (`UserId=2003`, `Role=MEMBER`); Route: `GET /api/notifications`; Seed: Seed 2 thông báo cho actor hiện tại và 10 thông báo (chứa nội dung riêng tư) cho UserId=2002. |
| 8 | **Kết quả mong đợi** | HTTP 200 OK; `data` chỉ chứa đúng 2 bản ghi có `userId` khớp JWT của actor; tuyệt đối không lộ 10 bản ghi của UserId=2002. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationsController.GetAll; NotificationApplicationService.GetAllAsync. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 57. NOT-INBOX-0057 — GET /api/notifications — Chef với hộp thư rỗng (0 bản ghi) [NOT-INBOX-0057]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 57 |
| 2 | **ID/Mã kiểm thử** | NOT-INBOX-0057 |
| 3 | **Tên kiểm thử** | GET /api/notifications — Chef với hộp thư rỗng (0 bản ghi) [NOT-INBOX-0057] |
| 4 | **Mô tả kiểm thử** | Xác minh `GetAllAsync` cho `Chef` (tài khoản đầu bếp) khi hộp thư rỗng (0 bản ghi). |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho NotificationService (ASP.NET Core 8 TestServer/Kestrel); SQL database riêng (NotificationDbContext) được reset sạch trước mỗi case; JWT Bearer cấu hình Issuer='JamesThewApi-Test', Audience='JamesThewClient-Test', ClockSkew=00:00:00, khóa ký đối xứng >= 32 byte chỉ dùng cho QA; SignalR IHubContext<NotificationsHub>, IFirebaseMessagingTransport và IEmailDispatcher gắn spy/stub kiểm soát được; tuyệt đối không dùng credential production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp dữ liệu nền: DB không có bản ghi nào của user đang gọi (nhưng có 4 bản ghi của UserId=9999). 2) Thiết lập header xác thực cho request: Authorization: Bearer <JWT hợp lệ NameIdentifier='2004', role='CHEF'>; chụp snapshot bảng Notifications/DeviceTokens/Schedules trước thao tác. 3) Gửi HTTP request `GET /api/notifications` với dữ liệu: Không có body. 4) Thu thập HTTP status code, header phản hồi và parse body JSON theo cấu trúc `ApiResponse<T>` (`success`, `message`, `data`). 5) Truy vấn lại DB và kiểm tra spy SignalR/FCM/SMTP: Đếm số phần tử `data`, kiểm tra thứ tự `createdAt` giảm dần và tất cả `item.userId == 2004`. 6) Lưu bằng chứng kiểm thử đã che (mask) chuỗi JWT, device token và địa chỉ email nhạy cảm. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Chef (`UserId=2004`, `Role=CHEF`); Route: `GET /api/notifications`; Seed: DB không có bản ghi nào của user đang gọi (nhưng có 4 bản ghi của UserId=9999). |
| 8 | **Kết quả mong đợi** | HTTP 200 OK; `success=true`, `data=[]` (mảng rỗng), không lẫn bất kỳ bản ghi nào của UserId=9999. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationsController.GetAll; NotificationApplicationService.GetAllAsync. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 58. NOT-INBOX-0058 — GET /api/notifications — Chef với hỗn hợp 3 chưa đọc + 2 đã đọc theo thứ tự thời gian [NOT-INBOX-0058]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 58 |
| 2 | **ID/Mã kiểm thử** | NOT-INBOX-0058 |
| 3 | **Tên kiểm thử** | GET /api/notifications — Chef với hỗn hợp 3 chưa đọc + 2 đã đọc theo thứ tự thời gian [NOT-INBOX-0058] |
| 4 | **Mô tả kiểm thử** | Xác minh `GetAllAsync` cho `Chef` (tài khoản đầu bếp) khi hỗn hợp 3 chưa đọc + 2 đã đọc theo thứ tự thời gian. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho NotificationService (ASP.NET Core 8 TestServer/Kestrel); SQL database riêng (NotificationDbContext) được reset sạch trước mỗi case; JWT Bearer cấu hình Issuer='JamesThewApi-Test', Audience='JamesThewClient-Test', ClockSkew=00:00:00, khóa ký đối xứng >= 32 byte chỉ dùng cho QA; SignalR IHubContext<NotificationsHub>, IFirebaseMessagingTransport và IEmailDispatcher gắn spy/stub kiểm soát được; tuyệt đối không dùng credential production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp dữ liệu nền: Seed 5 thông báo của actor với CreatedAt lần lượt T-50m (read), T-40m (unread), T-30m (read), T-20m (unread), T-5m (unread). 2) Thiết lập header xác thực cho request: Authorization: Bearer <JWT hợp lệ NameIdentifier='2004', role='CHEF'>; chụp snapshot bảng Notifications/DeviceTokens/Schedules trước thao tác. 3) Gửi HTTP request `GET /api/notifications` với dữ liệu: Không có body. 4) Thu thập HTTP status code, header phản hồi và parse body JSON theo cấu trúc `ApiResponse<T>` (`success`, `message`, `data`). 5) Truy vấn lại DB và kiểm tra spy SignalR/FCM/SMTP: Đếm số phần tử `data`, kiểm tra thứ tự `createdAt` giảm dần và tất cả `item.userId == 2004`. 6) Lưu bằng chứng kiểm thử đã che (mask) chuỗi JWT, device token và địa chỉ email nhạy cảm. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Chef (`UserId=2004`, `Role=CHEF`); Route: `GET /api/notifications`; Seed: Seed 5 thông báo của actor với CreatedAt lần lượt T-50m (read), T-40m (unread), T-30m (read), T-20m (unread), T-5m (unread). |
| 8 | **Kết quả mong đợi** | HTTP 200 OK; `data` trả đủ 5 phần tử sắp xếp giảm dần theo `CreatedAt` (`T-5m` đứng đầu, `T-50m` đứng cuối), giữ đúng cờ `isRead` từng dòng. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationsController.GetAll; NotificationApplicationService.GetAllAsync. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 59. NOT-INBOX-0059 — GET /api/notifications — Chef với cô lập dữ liệu đa người dùng [NOT-INBOX-0059]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 59 |
| 2 | **ID/Mã kiểm thử** | NOT-INBOX-0059 |
| 3 | **Tên kiểm thử** | GET /api/notifications — Chef với cô lập dữ liệu đa người dùng [NOT-INBOX-0059] |
| 4 | **Mô tả kiểm thử** | Xác minh `GetAllAsync` cho `Chef` (tài khoản đầu bếp) khi cô lập dữ liệu đa người dùng. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho NotificationService (ASP.NET Core 8 TestServer/Kestrel); SQL database riêng (NotificationDbContext) được reset sạch trước mỗi case; JWT Bearer cấu hình Issuer='JamesThewApi-Test', Audience='JamesThewClient-Test', ClockSkew=00:00:00, khóa ký đối xứng >= 32 byte chỉ dùng cho QA; SignalR IHubContext<NotificationsHub>, IFirebaseMessagingTransport và IEmailDispatcher gắn spy/stub kiểm soát được; tuyệt đối không dùng credential production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp dữ liệu nền: Seed 2 thông báo cho actor hiện tại và 10 thông báo (chứa nội dung riêng tư) cho UserId=2002. 2) Thiết lập header xác thực cho request: Authorization: Bearer <JWT hợp lệ NameIdentifier='2004', role='CHEF'>; chụp snapshot bảng Notifications/DeviceTokens/Schedules trước thao tác. 3) Gửi HTTP request `GET /api/notifications` với dữ liệu: Không có body. 4) Thu thập HTTP status code, header phản hồi và parse body JSON theo cấu trúc `ApiResponse<T>` (`success`, `message`, `data`). 5) Truy vấn lại DB và kiểm tra spy SignalR/FCM/SMTP: Đếm số phần tử `data`, kiểm tra thứ tự `createdAt` giảm dần và tất cả `item.userId == 2004`. 6) Lưu bằng chứng kiểm thử đã che (mask) chuỗi JWT, device token và địa chỉ email nhạy cảm. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Chef (`UserId=2004`, `Role=CHEF`); Route: `GET /api/notifications`; Seed: Seed 2 thông báo cho actor hiện tại và 10 thông báo (chứa nội dung riêng tư) cho UserId=2002. |
| 8 | **Kết quả mong đợi** | HTTP 200 OK; `data` chỉ chứa đúng 2 bản ghi có `userId` khớp JWT của actor; tuyệt đối không lộ 10 bản ghi của UserId=2002. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationsController.GetAll; NotificationApplicationService.GetAllAsync. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 60. NOT-INBOX-0060 — GET /api/notifications — Admin với hộp thư rỗng (0 bản ghi) [NOT-INBOX-0060]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 60 |
| 2 | **ID/Mã kiểm thử** | NOT-INBOX-0060 |
| 3 | **Tên kiểm thử** | GET /api/notifications — Admin với hộp thư rỗng (0 bản ghi) [NOT-INBOX-0060] |
| 4 | **Mô tả kiểm thử** | Xác minh `GetAllAsync` cho `Admin` (tài khoản quản trị viên) khi hộp thư rỗng (0 bản ghi). |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho NotificationService (ASP.NET Core 8 TestServer/Kestrel); SQL database riêng (NotificationDbContext) được reset sạch trước mỗi case; JWT Bearer cấu hình Issuer='JamesThewApi-Test', Audience='JamesThewClient-Test', ClockSkew=00:00:00, khóa ký đối xứng >= 32 byte chỉ dùng cho QA; SignalR IHubContext<NotificationsHub>, IFirebaseMessagingTransport và IEmailDispatcher gắn spy/stub kiểm soát được; tuyệt đối không dùng credential production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp dữ liệu nền: DB không có bản ghi nào của user đang gọi (nhưng có 4 bản ghi của UserId=9999). 2) Thiết lập header xác thực cho request: Authorization: Bearer <JWT hợp lệ NameIdentifier='9001', role='ADMIN'>; chụp snapshot bảng Notifications/DeviceTokens/Schedules trước thao tác. 3) Gửi HTTP request `GET /api/notifications` với dữ liệu: Không có body. 4) Thu thập HTTP status code, header phản hồi và parse body JSON theo cấu trúc `ApiResponse<T>` (`success`, `message`, `data`). 5) Truy vấn lại DB và kiểm tra spy SignalR/FCM/SMTP: Đếm số phần tử `data`, kiểm tra thứ tự `createdAt` giảm dần và tất cả `item.userId == 9001`. 6) Lưu bằng chứng kiểm thử đã che (mask) chuỗi JWT, device token và địa chỉ email nhạy cảm. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin (`UserId=9001`, `Role=ADMIN`); Route: `GET /api/notifications`; Seed: DB không có bản ghi nào của user đang gọi (nhưng có 4 bản ghi của UserId=9999). |
| 8 | **Kết quả mong đợi** | HTTP 200 OK; `success=true`, `data=[]` (mảng rỗng), không lẫn bất kỳ bản ghi nào của UserId=9999. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationsController.GetAll; NotificationApplicationService.GetAllAsync. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 61. NOT-INBOX-0061 — GET /api/notifications — Admin với hỗn hợp 3 chưa đọc + 2 đã đọc theo thứ tự thời gian [NOT-INBOX-0061]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 61 |
| 2 | **ID/Mã kiểm thử** | NOT-INBOX-0061 |
| 3 | **Tên kiểm thử** | GET /api/notifications — Admin với hỗn hợp 3 chưa đọc + 2 đã đọc theo thứ tự thời gian [NOT-INBOX-0061] |
| 4 | **Mô tả kiểm thử** | Xác minh `GetAllAsync` cho `Admin` (tài khoản quản trị viên) khi hỗn hợp 3 chưa đọc + 2 đã đọc theo thứ tự thời gian. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho NotificationService (ASP.NET Core 8 TestServer/Kestrel); SQL database riêng (NotificationDbContext) được reset sạch trước mỗi case; JWT Bearer cấu hình Issuer='JamesThewApi-Test', Audience='JamesThewClient-Test', ClockSkew=00:00:00, khóa ký đối xứng >= 32 byte chỉ dùng cho QA; SignalR IHubContext<NotificationsHub>, IFirebaseMessagingTransport và IEmailDispatcher gắn spy/stub kiểm soát được; tuyệt đối không dùng credential production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp dữ liệu nền: Seed 5 thông báo của actor với CreatedAt lần lượt T-50m (read), T-40m (unread), T-30m (read), T-20m (unread), T-5m (unread). 2) Thiết lập header xác thực cho request: Authorization: Bearer <JWT hợp lệ NameIdentifier='9001', role='ADMIN'>; chụp snapshot bảng Notifications/DeviceTokens/Schedules trước thao tác. 3) Gửi HTTP request `GET /api/notifications` với dữ liệu: Không có body. 4) Thu thập HTTP status code, header phản hồi và parse body JSON theo cấu trúc `ApiResponse<T>` (`success`, `message`, `data`). 5) Truy vấn lại DB và kiểm tra spy SignalR/FCM/SMTP: Đếm số phần tử `data`, kiểm tra thứ tự `createdAt` giảm dần và tất cả `item.userId == 9001`. 6) Lưu bằng chứng kiểm thử đã che (mask) chuỗi JWT, device token và địa chỉ email nhạy cảm. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin (`UserId=9001`, `Role=ADMIN`); Route: `GET /api/notifications`; Seed: Seed 5 thông báo của actor với CreatedAt lần lượt T-50m (read), T-40m (unread), T-30m (read), T-20m (unread), T-5m (unread). |
| 8 | **Kết quả mong đợi** | HTTP 200 OK; `data` trả đủ 5 phần tử sắp xếp giảm dần theo `CreatedAt` (`T-5m` đứng đầu, `T-50m` đứng cuối), giữ đúng cờ `isRead` từng dòng. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationsController.GetAll; NotificationApplicationService.GetAllAsync. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 62. NOT-INBOX-0062 — GET /api/notifications — Admin với cô lập dữ liệu đa người dùng [NOT-INBOX-0062]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 62 |
| 2 | **ID/Mã kiểm thử** | NOT-INBOX-0062 |
| 3 | **Tên kiểm thử** | GET /api/notifications — Admin với cô lập dữ liệu đa người dùng [NOT-INBOX-0062] |
| 4 | **Mô tả kiểm thử** | Xác minh `GetAllAsync` cho `Admin` (tài khoản quản trị viên) khi cô lập dữ liệu đa người dùng. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho NotificationService (ASP.NET Core 8 TestServer/Kestrel); SQL database riêng (NotificationDbContext) được reset sạch trước mỗi case; JWT Bearer cấu hình Issuer='JamesThewApi-Test', Audience='JamesThewClient-Test', ClockSkew=00:00:00, khóa ký đối xứng >= 32 byte chỉ dùng cho QA; SignalR IHubContext<NotificationsHub>, IFirebaseMessagingTransport và IEmailDispatcher gắn spy/stub kiểm soát được; tuyệt đối không dùng credential production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp dữ liệu nền: Seed 2 thông báo cho actor hiện tại và 10 thông báo (chứa nội dung riêng tư) cho UserId=2002. 2) Thiết lập header xác thực cho request: Authorization: Bearer <JWT hợp lệ NameIdentifier='9001', role='ADMIN'>; chụp snapshot bảng Notifications/DeviceTokens/Schedules trước thao tác. 3) Gửi HTTP request `GET /api/notifications` với dữ liệu: Không có body. 4) Thu thập HTTP status code, header phản hồi và parse body JSON theo cấu trúc `ApiResponse<T>` (`success`, `message`, `data`). 5) Truy vấn lại DB và kiểm tra spy SignalR/FCM/SMTP: Đếm số phần tử `data`, kiểm tra thứ tự `createdAt` giảm dần và tất cả `item.userId == 9001`. 6) Lưu bằng chứng kiểm thử đã che (mask) chuỗi JWT, device token và địa chỉ email nhạy cảm. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin (`UserId=9001`, `Role=ADMIN`); Route: `GET /api/notifications`; Seed: Seed 2 thông báo cho actor hiện tại và 10 thông báo (chứa nội dung riêng tư) cho UserId=2002. |
| 8 | **Kết quả mong đợi** | HTTP 200 OK; `data` chỉ chứa đúng 2 bản ghi có `userId` khớp JWT của actor; tuyệt đối không lộ 10 bản ghi của UserId=2002. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationsController.GetAll; NotificationApplicationService.GetAllAsync. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 63. NOT-INBOX-0063 — GET /api/notifications — Tài khoản Free với hộp thư rỗng (0 bản ghi) [NOT-INBOX-0063]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 63 |
| 2 | **ID/Mã kiểm thử** | NOT-INBOX-0063 |
| 3 | **Tên kiểm thử** | GET /api/notifications — Tài khoản Free với hộp thư rỗng (0 bản ghi) [NOT-INBOX-0063] |
| 4 | **Mô tả kiểm thử** | Xác minh `GetAllAsync` cho `Tài khoản Free` (chưa mua gói VIP) khi hộp thư rỗng (0 bản ghi). |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho NotificationService (ASP.NET Core 8 TestServer/Kestrel); SQL database riêng (NotificationDbContext) được reset sạch trước mỗi case; JWT Bearer cấu hình Issuer='JamesThewApi-Test', Audience='JamesThewClient-Test', ClockSkew=00:00:00, khóa ký đối xứng >= 32 byte chỉ dùng cho QA; SignalR IHubContext<NotificationsHub>, IFirebaseMessagingTransport và IEmailDispatcher gắn spy/stub kiểm soát được; tuyệt đối không dùng credential production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp dữ liệu nền: DB không có bản ghi nào của user đang gọi (nhưng có 4 bản ghi của UserId=9999). 2) Thiết lập header xác thực cho request: Authorization: Bearer <JWT hợp lệ NameIdentifier='2005', role='FREE'>; chụp snapshot bảng Notifications/DeviceTokens/Schedules trước thao tác. 3) Gửi HTTP request `GET /api/notifications` với dữ liệu: Không có body. 4) Thu thập HTTP status code, header phản hồi và parse body JSON theo cấu trúc `ApiResponse<T>` (`success`, `message`, `data`). 5) Truy vấn lại DB và kiểm tra spy SignalR/FCM/SMTP: Đếm số phần tử `data`, kiểm tra thứ tự `createdAt` giảm dần và tất cả `item.userId == 2005`. 6) Lưu bằng chứng kiểm thử đã che (mask) chuỗi JWT, device token và địa chỉ email nhạy cảm. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Tài khoản Free (`UserId=2005`, `Role=FREE`); Route: `GET /api/notifications`; Seed: DB không có bản ghi nào của user đang gọi (nhưng có 4 bản ghi của UserId=9999). |
| 8 | **Kết quả mong đợi** | HTTP 200 OK; `success=true`, `data=[]` (mảng rỗng), không lẫn bất kỳ bản ghi nào của UserId=9999. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationsController.GetAll; NotificationApplicationService.GetAllAsync. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 64. NOT-INBOX-0064 — GET /api/notifications — Tài khoản Free với hỗn hợp 3 chưa đọc + 2 đã đọc theo thứ tự thời gian [NOT-INBOX-0064]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 64 |
| 2 | **ID/Mã kiểm thử** | NOT-INBOX-0064 |
| 3 | **Tên kiểm thử** | GET /api/notifications — Tài khoản Free với hỗn hợp 3 chưa đọc + 2 đã đọc theo thứ tự thời gian [NOT-INBOX-0064] |
| 4 | **Mô tả kiểm thử** | Xác minh `GetAllAsync` cho `Tài khoản Free` (chưa mua gói VIP) khi hỗn hợp 3 chưa đọc + 2 đã đọc theo thứ tự thời gian. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho NotificationService (ASP.NET Core 8 TestServer/Kestrel); SQL database riêng (NotificationDbContext) được reset sạch trước mỗi case; JWT Bearer cấu hình Issuer='JamesThewApi-Test', Audience='JamesThewClient-Test', ClockSkew=00:00:00, khóa ký đối xứng >= 32 byte chỉ dùng cho QA; SignalR IHubContext<NotificationsHub>, IFirebaseMessagingTransport và IEmailDispatcher gắn spy/stub kiểm soát được; tuyệt đối không dùng credential production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp dữ liệu nền: Seed 5 thông báo của actor với CreatedAt lần lượt T-50m (read), T-40m (unread), T-30m (read), T-20m (unread), T-5m (unread). 2) Thiết lập header xác thực cho request: Authorization: Bearer <JWT hợp lệ NameIdentifier='2005', role='FREE'>; chụp snapshot bảng Notifications/DeviceTokens/Schedules trước thao tác. 3) Gửi HTTP request `GET /api/notifications` với dữ liệu: Không có body. 4) Thu thập HTTP status code, header phản hồi và parse body JSON theo cấu trúc `ApiResponse<T>` (`success`, `message`, `data`). 5) Truy vấn lại DB và kiểm tra spy SignalR/FCM/SMTP: Đếm số phần tử `data`, kiểm tra thứ tự `createdAt` giảm dần và tất cả `item.userId == 2005`. 6) Lưu bằng chứng kiểm thử đã che (mask) chuỗi JWT, device token và địa chỉ email nhạy cảm. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Tài khoản Free (`UserId=2005`, `Role=FREE`); Route: `GET /api/notifications`; Seed: Seed 5 thông báo của actor với CreatedAt lần lượt T-50m (read), T-40m (unread), T-30m (read), T-20m (unread), T-5m (unread). |
| 8 | **Kết quả mong đợi** | HTTP 200 OK; `data` trả đủ 5 phần tử sắp xếp giảm dần theo `CreatedAt` (`T-5m` đứng đầu, `T-50m` đứng cuối), giữ đúng cờ `isRead` từng dòng. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationsController.GetAll; NotificationApplicationService.GetAllAsync. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 65. NOT-INBOX-0065 — GET /api/notifications — Tài khoản Free với cô lập dữ liệu đa người dùng [NOT-INBOX-0065]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 65 |
| 2 | **ID/Mã kiểm thử** | NOT-INBOX-0065 |
| 3 | **Tên kiểm thử** | GET /api/notifications — Tài khoản Free với cô lập dữ liệu đa người dùng [NOT-INBOX-0065] |
| 4 | **Mô tả kiểm thử** | Xác minh `GetAllAsync` cho `Tài khoản Free` (chưa mua gói VIP) khi cô lập dữ liệu đa người dùng. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho NotificationService (ASP.NET Core 8 TestServer/Kestrel); SQL database riêng (NotificationDbContext) được reset sạch trước mỗi case; JWT Bearer cấu hình Issuer='JamesThewApi-Test', Audience='JamesThewClient-Test', ClockSkew=00:00:00, khóa ký đối xứng >= 32 byte chỉ dùng cho QA; SignalR IHubContext<NotificationsHub>, IFirebaseMessagingTransport và IEmailDispatcher gắn spy/stub kiểm soát được; tuyệt đối không dùng credential production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp dữ liệu nền: Seed 2 thông báo cho actor hiện tại và 10 thông báo (chứa nội dung riêng tư) cho UserId=2002. 2) Thiết lập header xác thực cho request: Authorization: Bearer <JWT hợp lệ NameIdentifier='2005', role='FREE'>; chụp snapshot bảng Notifications/DeviceTokens/Schedules trước thao tác. 3) Gửi HTTP request `GET /api/notifications` với dữ liệu: Không có body. 4) Thu thập HTTP status code, header phản hồi và parse body JSON theo cấu trúc `ApiResponse<T>` (`success`, `message`, `data`). 5) Truy vấn lại DB và kiểm tra spy SignalR/FCM/SMTP: Đếm số phần tử `data`, kiểm tra thứ tự `createdAt` giảm dần và tất cả `item.userId == 2005`. 6) Lưu bằng chứng kiểm thử đã che (mask) chuỗi JWT, device token và địa chỉ email nhạy cảm. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Tài khoản Free (`UserId=2005`, `Role=FREE`); Route: `GET /api/notifications`; Seed: Seed 2 thông báo cho actor hiện tại và 10 thông báo (chứa nội dung riêng tư) cho UserId=2002. |
| 8 | **Kết quả mong đợi** | HTTP 200 OK; `data` chỉ chứa đúng 2 bản ghi có `userId` khớp JWT của actor; tuyệt đối không lộ 10 bản ghi của UserId=2002. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationsController.GetAll; NotificationApplicationService.GetAllAsync. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 66. NOT-INBOX-0066 — GET /api/notifications — Kiểm tra cấu trúc DTO và che trường nội bộ EventKey [NOT-INBOX-0066]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 66 |
| 2 | **ID/Mã kiểm thử** | NOT-INBOX-0066 |
| 3 | **Tên kiểm thử** | GET /api/notifications — Kiểm tra cấu trúc DTO và che trường nội bộ EventKey [NOT-INBOX-0066] |
| 4 | **Mô tả kiểm thử** | Kiểm tra hành vi `GET /api/notifications` trong kịch bản: Kiểm tra cấu trúc DTO và che trường nội bộ EventKey. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho NotificationService (ASP.NET Core 8 TestServer/Kestrel); SQL database riêng (NotificationDbContext) được reset sạch trước mỗi case; JWT Bearer cấu hình Issuer='JamesThewApi-Test', Audience='JamesThewClient-Test', ClockSkew=00:00:00, khóa ký đối xứng >= 32 byte chỉ dùng cho QA; SignalR IHubContext<NotificationsHub>, IFirebaseMessagingTransport và IEmailDispatcher gắn spy/stub kiểm soát được; tuyệt đối không dùng credential production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp dữ liệu nền: Seed 1 bản ghi của User 2001 có `EventKey='recipe.published:42:user:2001'`, `TargetUrl='/recipes/42'`, `CreatedAt=2026-12-19T02:00:00` (Unspecified). 2) Thiết lập header xác thực cho request: Authorization: Bearer <JWT hợp lệ NameIdentifier='2001', role='MEMBER'>; chụp snapshot bảng Notifications/DeviceTokens/Schedules trước thao tác. 3) Gửi HTTP request `GET /api/notifications` với dữ liệu: Không có body. 4) Thu thập HTTP status code, header phản hồi và parse body JSON theo cấu trúc `ApiResponse<T>` (`success`, `message`, `data`). 5) Truy vấn lại DB và kiểm tra spy SignalR/FCM/SMTP: Xác nhận cấu trúc JSON, thứ tự bản ghi và trạng thái DB không bị ghi ngoài ý muốn. 6) Lưu bằng chứng kiểm thử đã che (mask) chuỗi JWT, device token và địa chỉ email nhạy cảm. |
| 7 | **Dữ liệu để kiểm thử** | Actor: UserId=2001; Route: `GET /api/notifications`; Seed: Seed 1 bản ghi của User 2001 có `EventKey='recipe.published:42:user:2001'`, `TargetUrl='/recipes/42'`, `CreatedAt=2026-12-19T02:00:00` (Unspecified). |
| 8 | **Kết quả mong đợi** | HTTP 200 OK; phần tử JSON có đủ `notificationId`, `userId`, `title`, `message`, `targetUrl`, `isRead`, `createdAt` chuẩn UTC (`Z`); không serialize trường nội bộ `eventKey`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationsController.GetAll; NotificationApplicationService.GetAllAsync/ToDto. Đối chiếu `NotificationApplicationService.ToDto` và `NotificationDto`. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 67. NOT-INBOX-0067 — GET /api/notifications — Hai thông báo có cùng mốc CreatedAt đến từng tick [NOT-INBOX-0067]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 67 |
| 2 | **ID/Mã kiểm thử** | NOT-INBOX-0067 |
| 3 | **Tên kiểm thử** | GET /api/notifications — Hai thông báo có cùng mốc CreatedAt đến từng tick [NOT-INBOX-0067] |
| 4 | **Mô tả kiểm thử** | Kiểm tra hành vi `GET /api/notifications` trong kịch bản: Hai thông báo có cùng mốc CreatedAt đến từng tick. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho NotificationService (ASP.NET Core 8 TestServer/Kestrel); SQL database riêng (NotificationDbContext) được reset sạch trước mỗi case; JWT Bearer cấu hình Issuer='JamesThewApi-Test', Audience='JamesThewClient-Test', ClockSkew=00:00:00, khóa ký đối xứng >= 32 byte chỉ dùng cho QA; SignalR IHubContext<NotificationsHub>, IFirebaseMessagingTransport và IEmailDispatcher gắn spy/stub kiểm soát được; tuyệt đối không dùng credential production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp dữ liệu nền: Seed 2 bản ghi NotificationId=701 và 702 cho User 2001 có cùng `CreatedAt=2026-12-19T08:00:00Z`. 2) Thiết lập header xác thực cho request: Authorization: Bearer <JWT hợp lệ NameIdentifier='2001', role='MEMBER'>; chụp snapshot bảng Notifications/DeviceTokens/Schedules trước thao tác. 3) Gửi HTTP request `GET /api/notifications` với dữ liệu: Không có body. 4) Thu thập HTTP status code, header phản hồi và parse body JSON theo cấu trúc `ApiResponse<T>` (`success`, `message`, `data`). 5) Truy vấn lại DB và kiểm tra spy SignalR/FCM/SMTP: Xác nhận cấu trúc JSON, thứ tự bản ghi và trạng thái DB không bị ghi ngoài ý muốn. 6) Lưu bằng chứng kiểm thử đã che (mask) chuỗi JWT, device token và địa chỉ email nhạy cảm. |
| 7 | **Dữ liệu để kiểm thử** | Actor: UserId=2001; Route: `GET /api/notifications`; Seed: Seed 2 bản ghi NotificationId=701 và 702 cho User 2001 có cùng `CreatedAt=2026-12-19T08:00:00Z`. |
| 8 | **Kết quả mong đợi** | HTTP 200 OK; trả đủ cả 2 bản ghi 701 và 702, không bị rơi hay gộp bản ghi khi trùng khóa sắp xếp `CreatedAt`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationsController.GetAll; NotificationApplicationService.GetAllAsync/ToDto. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 68. NOT-INBOX-0068 — GET /api/notifications — Thông báo có TargetUrl = null [NOT-INBOX-0068]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 68 |
| 2 | **ID/Mã kiểm thử** | NOT-INBOX-0068 |
| 3 | **Tên kiểm thử** | GET /api/notifications — Thông báo có TargetUrl = null [NOT-INBOX-0068] |
| 4 | **Mô tả kiểm thử** | Kiểm tra hành vi `GET /api/notifications` trong kịch bản: Thông báo có TargetUrl = null. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho NotificationService (ASP.NET Core 8 TestServer/Kestrel); SQL database riêng (NotificationDbContext) được reset sạch trước mỗi case; JWT Bearer cấu hình Issuer='JamesThewApi-Test', Audience='JamesThewClient-Test', ClockSkew=00:00:00, khóa ký đối xứng >= 32 byte chỉ dùng cho QA; SignalR IHubContext<NotificationsHub>, IFirebaseMessagingTransport và IEmailDispatcher gắn spy/stub kiểm soát được; tuyệt đối không dùng credential production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp dữ liệu nền: Seed bản ghi User 2001 có `TargetUrl=null`. 2) Thiết lập header xác thực cho request: Authorization: Bearer <JWT hợp lệ NameIdentifier='2001', role='MEMBER'>; chụp snapshot bảng Notifications/DeviceTokens/Schedules trước thao tác. 3) Gửi HTTP request `GET /api/notifications` với dữ liệu: Không có body. 4) Thu thập HTTP status code, header phản hồi và parse body JSON theo cấu trúc `ApiResponse<T>` (`success`, `message`, `data`). 5) Truy vấn lại DB và kiểm tra spy SignalR/FCM/SMTP: Xác nhận cấu trúc JSON, thứ tự bản ghi và trạng thái DB không bị ghi ngoài ý muốn. 6) Lưu bằng chứng kiểm thử đã che (mask) chuỗi JWT, device token và địa chỉ email nhạy cảm. |
| 7 | **Dữ liệu để kiểm thử** | Actor: UserId=2001; Route: `GET /api/notifications`; Seed: Seed bản ghi User 2001 có `TargetUrl=null`. |
| 8 | **Kết quả mong đợi** | HTTP 200 OK; `targetUrl` trả về `null` hợp lệ trong JSON, không phát sinh NullReferenceException. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationsController.GetAll; NotificationApplicationService.GetAllAsync/ToDto. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 69. NOT-INBOX-0069 — GET /api/notifications — Thông báo chứa cả TargetUrl tương đối và tuyệt đối HTTPS [NOT-INBOX-0069]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 69 |
| 2 | **ID/Mã kiểm thử** | NOT-INBOX-0069 |
| 3 | **Tên kiểm thử** | GET /api/notifications — Thông báo chứa cả TargetUrl tương đối và tuyệt đối HTTPS [NOT-INBOX-0069] |
| 4 | **Mô tả kiểm thử** | Kiểm tra hành vi `GET /api/notifications` trong kịch bản: Thông báo chứa cả TargetUrl tương đối và tuyệt đối HTTPS. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho NotificationService (ASP.NET Core 8 TestServer/Kestrel); SQL database riêng (NotificationDbContext) được reset sạch trước mỗi case; JWT Bearer cấu hình Issuer='JamesThewApi-Test', Audience='JamesThewClient-Test', ClockSkew=00:00:00, khóa ký đối xứng >= 32 byte chỉ dùng cho QA; SignalR IHubContext<NotificationsHub>, IFirebaseMessagingTransport và IEmailDispatcher gắn spy/stub kiểm soát được; tuyệt đối không dùng credential production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp dữ liệu nền: Seed 2 bản ghi User 2001: một dòng `TargetUrl='/contests/3001'`, một dòng `TargetUrl='https://jamesthew.example.com/masterclass'`. 2) Thiết lập header xác thực cho request: Authorization: Bearer <JWT hợp lệ NameIdentifier='2001', role='MEMBER'>; chụp snapshot bảng Notifications/DeviceTokens/Schedules trước thao tác. 3) Gửi HTTP request `GET /api/notifications` với dữ liệu: Không có body. 4) Thu thập HTTP status code, header phản hồi và parse body JSON theo cấu trúc `ApiResponse<T>` (`success`, `message`, `data`). 5) Truy vấn lại DB và kiểm tra spy SignalR/FCM/SMTP: Xác nhận cấu trúc JSON, thứ tự bản ghi và trạng thái DB không bị ghi ngoài ý muốn. 6) Lưu bằng chứng kiểm thử đã che (mask) chuỗi JWT, device token và địa chỉ email nhạy cảm. |
| 7 | **Dữ liệu để kiểm thử** | Actor: UserId=2001; Route: `GET /api/notifications`; Seed: Seed 2 bản ghi User 2001: một dòng `TargetUrl='/contests/3001'`, một dòng `TargetUrl='https://jamesthew.example.com/masterclass'`. |
| 8 | **Kết quả mong đợi** | HTTP 200 OK; cả hai giá trị `targetUrl` được giữ nguyên chính xác không bị biến đổi sai. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationsController.GetAll; NotificationApplicationService.GetAllAsync/ToDto. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 70. NOT-INBOX-0070 — GET /api/notifications — Thông báo chứa tiếng Việt có dấu, ký tự Unicode và độ dài biên DB (Title 200, Message 2000) [NOT-INBOX-0070]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 70 |
| 2 | **ID/Mã kiểm thử** | NOT-INBOX-0070 |
| 3 | **Tên kiểm thử** | GET /api/notifications — Thông báo chứa tiếng Việt có dấu, ký tự Unicode và độ dài biên DB (Title 200, Message 2000) [NOT-INBOX-0070] |
| 4 | **Mô tả kiểm thử** | Kiểm tra hành vi `GET /api/notifications` trong kịch bản: Thông báo chứa tiếng Việt có dấu, ký tự Unicode và độ dài biên DB (Title 200, Message 2000). |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho NotificationService (ASP.NET Core 8 TestServer/Kestrel); SQL database riêng (NotificationDbContext) được reset sạch trước mỗi case; JWT Bearer cấu hình Issuer='JamesThewApi-Test', Audience='JamesThewClient-Test', ClockSkew=00:00:00, khóa ký đối xứng >= 32 byte chỉ dùng cho QA; SignalR IHubContext<NotificationsHub>, IFirebaseMessagingTransport và IEmailDispatcher gắn spy/stub kiểm soát được; tuyệt đối không dùng credential production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp dữ liệu nền: Seed bản ghi User 2001 có `Title` dài đúng 200 ký tự tiếng Việt có dấu và `Message` dài đúng 2000 ký tự kèm emoji ẩm thực. 2) Thiết lập header xác thực cho request: Authorization: Bearer <JWT hợp lệ NameIdentifier='2001', role='MEMBER'>; chụp snapshot bảng Notifications/DeviceTokens/Schedules trước thao tác. 3) Gửi HTTP request `GET /api/notifications` với dữ liệu: Không có body. 4) Thu thập HTTP status code, header phản hồi và parse body JSON theo cấu trúc `ApiResponse<T>` (`success`, `message`, `data`). 5) Truy vấn lại DB và kiểm tra spy SignalR/FCM/SMTP: Xác nhận cấu trúc JSON, thứ tự bản ghi và trạng thái DB không bị ghi ngoài ý muốn. 6) Lưu bằng chứng kiểm thử đã che (mask) chuỗi JWT, device token và địa chỉ email nhạy cảm. |
| 7 | **Dữ liệu để kiểm thử** | Actor: UserId=2001; Route: `GET /api/notifications`; Seed: Seed bản ghi User 2001 có `Title` dài đúng 200 ký tự tiếng Việt có dấu và `Message` dài đúng 2000 ký tự kèm emoji ẩm thực. |
| 8 | **Kết quả mong đợi** | HTTP 200 OK; chuỗi UTF-8 trả về nguyên vẹn đủ 200 và 2000 ký tự, không lỗi mã hóa hoặc cắt cụt. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationsController.GetAll; NotificationApplicationService.GetAllAsync/ToDto. Khớp cấu hình `HasMaxLength(200)` và `HasMaxLength(2000)` trong `NotificationDbContext`. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 71. NOT-INBOX-0071 — GET /api/notifications — Thông báo chứa chuỗi XSS sentinel trong Title và Message [NOT-INBOX-0071]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 71 |
| 2 | **ID/Mã kiểm thử** | NOT-INBOX-0071 |
| 3 | **Tên kiểm thử** | GET /api/notifications — Thông báo chứa chuỗi XSS sentinel trong Title và Message [NOT-INBOX-0071] |
| 4 | **Mô tả kiểm thử** | Kiểm tra hành vi `GET /api/notifications` trong kịch bản: Thông báo chứa chuỗi XSS sentinel trong Title và Message. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho NotificationService (ASP.NET Core 8 TestServer/Kestrel); SQL database riêng (NotificationDbContext) được reset sạch trước mỗi case; JWT Bearer cấu hình Issuer='JamesThewApi-Test', Audience='JamesThewClient-Test', ClockSkew=00:00:00, khóa ký đối xứng >= 32 byte chỉ dùng cho QA; SignalR IHubContext<NotificationsHub>, IFirebaseMessagingTransport và IEmailDispatcher gắn spy/stub kiểm soát được; tuyệt đối không dùng credential production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp dữ liệu nền: Seed bản ghi User 2001 có `Title='<script>alert(1)</script>'`, `Message='<img src=x onerror=alert(2)>'`. 2) Thiết lập header xác thực cho request: Authorization: Bearer <JWT hợp lệ NameIdentifier='2001', role='MEMBER'>; chụp snapshot bảng Notifications/DeviceTokens/Schedules trước thao tác. 3) Gửi HTTP request `GET /api/notifications` với dữ liệu: Không có body. 4) Thu thập HTTP status code, header phản hồi và parse body JSON theo cấu trúc `ApiResponse<T>` (`success`, `message`, `data`). 5) Truy vấn lại DB và kiểm tra spy SignalR/FCM/SMTP: Xác nhận cấu trúc JSON, thứ tự bản ghi và trạng thái DB không bị ghi ngoài ý muốn. 6) Lưu bằng chứng kiểm thử đã che (mask) chuỗi JWT, device token và địa chỉ email nhạy cảm. |
| 7 | **Dữ liệu để kiểm thử** | Actor: UserId=2001; Route: `GET /api/notifications`; Seed: Seed bản ghi User 2001 có `Title='<script>alert(1)</script>'`, `Message='<img src=x onerror=alert(2)>'`. |
| 8 | **Kết quả mong đợi** | HTTP 200 OK với `Content-Type: application/json; charset=utf-8`; payload được serialize dạng chuỗi JSON an toàn, không trả `text/html`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationsController.GetAll; NotificationApplicationService.GetAllAsync/ToDto. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 72. NOT-INBOX-0072 — GET /api/notifications — JWT hợp lệ mang biên UserId = 0 [NOT-INBOX-0072]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 72 |
| 2 | **ID/Mã kiểm thử** | NOT-INBOX-0072 |
| 3 | **Tên kiểm thử** | GET /api/notifications — JWT hợp lệ mang biên UserId = 0 [NOT-INBOX-0072] |
| 4 | **Mô tả kiểm thử** | Kiểm tra hành vi `GET /api/notifications` trong kịch bản: JWT hợp lệ mang biên UserId = 0. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho NotificationService (ASP.NET Core 8 TestServer/Kestrel); SQL database riêng (NotificationDbContext) được reset sạch trước mỗi case; JWT Bearer cấu hình Issuer='JamesThewApi-Test', Audience='JamesThewClient-Test', ClockSkew=00:00:00, khóa ký đối xứng >= 32 byte chỉ dùng cho QA; SignalR IHubContext<NotificationsHub>, IFirebaseMessagingTransport và IEmailDispatcher gắn spy/stub kiểm soát được; tuyệt đối không dùng credential production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp dữ liệu nền: JWT có `NameIdentifier='0'`; DB có dữ liệu của User 1 và User 2001. 2) Thiết lập header xác thực cho request: Authorization: Bearer <JWT hợp lệ NameIdentifier='0', role='MEMBER'>; chụp snapshot bảng Notifications/DeviceTokens/Schedules trước thao tác. 3) Gửi HTTP request `GET /api/notifications` với dữ liệu: Không có body. 4) Thu thập HTTP status code, header phản hồi và parse body JSON theo cấu trúc `ApiResponse<T>` (`success`, `message`, `data`). 5) Truy vấn lại DB và kiểm tra spy SignalR/FCM/SMTP: Xác nhận cấu trúc JSON, thứ tự bản ghi và trạng thái DB không bị ghi ngoài ý muốn. 6) Lưu bằng chứng kiểm thử đã che (mask) chuỗi JWT, device token và địa chỉ email nhạy cảm. |
| 7 | **Dữ liệu để kiểm thử** | Actor: UserId=0; Route: `GET /api/notifications`; Seed: JWT có `NameIdentifier='0'`; DB có dữ liệu của User 1 và User 2001. |
| 8 | **Kết quả mong đợi** | HTTP 200 OK; `int.TryParse('0')` hợp lệ và truy vấn `UserId == 0` trả về mảng rỗng `[]`, không lộ dữ liệu user khác. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationsController.GetAll; NotificationApplicationService.GetAllAsync/ToDto. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 73. NOT-INBOX-0073 — GET /api/notifications — JWT hợp lệ mang biên UserId âm (-10) [NOT-INBOX-0073]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 73 |
| 2 | **ID/Mã kiểm thử** | NOT-INBOX-0073 |
| 3 | **Tên kiểm thử** | GET /api/notifications — JWT hợp lệ mang biên UserId âm (-10) [NOT-INBOX-0073] |
| 4 | **Mô tả kiểm thử** | Kiểm tra hành vi `GET /api/notifications` trong kịch bản: JWT hợp lệ mang biên UserId âm (-10). |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho NotificationService (ASP.NET Core 8 TestServer/Kestrel); SQL database riêng (NotificationDbContext) được reset sạch trước mỗi case; JWT Bearer cấu hình Issuer='JamesThewApi-Test', Audience='JamesThewClient-Test', ClockSkew=00:00:00, khóa ký đối xứng >= 32 byte chỉ dùng cho QA; SignalR IHubContext<NotificationsHub>, IFirebaseMessagingTransport và IEmailDispatcher gắn spy/stub kiểm soát được; tuyệt đối không dùng credential production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp dữ liệu nền: JWT có `NameIdentifier='-10'`; DB có dữ liệu của User 2001. 2) Thiết lập header xác thực cho request: Authorization: Bearer <JWT hợp lệ NameIdentifier='-10', role='MEMBER'>; chụp snapshot bảng Notifications/DeviceTokens/Schedules trước thao tác. 3) Gửi HTTP request `GET /api/notifications` với dữ liệu: Không có body. 4) Thu thập HTTP status code, header phản hồi và parse body JSON theo cấu trúc `ApiResponse<T>` (`success`, `message`, `data`). 5) Truy vấn lại DB và kiểm tra spy SignalR/FCM/SMTP: Xác nhận cấu trúc JSON, thứ tự bản ghi và trạng thái DB không bị ghi ngoài ý muốn. 6) Lưu bằng chứng kiểm thử đã che (mask) chuỗi JWT, device token và địa chỉ email nhạy cảm. |
| 7 | **Dữ liệu để kiểm thử** | Actor: UserId=-10; Route: `GET /api/notifications`; Seed: JWT có `NameIdentifier='-10'`; DB có dữ liệu của User 2001. |
| 8 | **Kết quả mong đợi** | HTTP 200 OK; trả `data=[]`, không gây lỗi SQL và không rò rỉ bản ghi nào. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationsController.GetAll; NotificationApplicationService.GetAllAsync/ToDto. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 74. NOT-INBOX-0074 — GET /api/notifications — Tải hộp thư lớn (600 thông báo của một người dùng) [NOT-INBOX-0074]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 74 |
| 2 | **ID/Mã kiểm thử** | NOT-INBOX-0074 |
| 3 | **Tên kiểm thử** | GET /api/notifications — Tải hộp thư lớn (600 thông báo của một người dùng) [NOT-INBOX-0074] |
| 4 | **Mô tả kiểm thử** | Kiểm tra hành vi `GET /api/notifications` trong kịch bản: Tải hộp thư lớn (600 thông báo của một người dùng). |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho NotificationService (ASP.NET Core 8 TestServer/Kestrel); SQL database riêng (NotificationDbContext) được reset sạch trước mỗi case; JWT Bearer cấu hình Issuer='JamesThewApi-Test', Audience='JamesThewClient-Test', ClockSkew=00:00:00, khóa ký đối xứng >= 32 byte chỉ dùng cho QA; SignalR IHubContext<NotificationsHub>, IFirebaseMessagingTransport và IEmailDispatcher gắn spy/stub kiểm soát được; tuyệt đối không dùng credential production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp dữ liệu nền: Seed 600 thông báo cho User 2001 với mốc thời gian tăng dần từng phút. 2) Thiết lập header xác thực cho request: Authorization: Bearer <JWT hợp lệ NameIdentifier='2001', role='MEMBER'>; chụp snapshot bảng Notifications/DeviceTokens/Schedules trước thao tác. 3) Gửi HTTP request `GET /api/notifications` với dữ liệu: Không có body. 4) Thu thập HTTP status code, header phản hồi và parse body JSON theo cấu trúc `ApiResponse<T>` (`success`, `message`, `data`). 5) Truy vấn lại DB và kiểm tra spy SignalR/FCM/SMTP: Xác nhận cấu trúc JSON, thứ tự bản ghi và trạng thái DB không bị ghi ngoài ý muốn. 6) Lưu bằng chứng kiểm thử đã che (mask) chuỗi JWT, device token và địa chỉ email nhạy cảm. |
| 7 | **Dữ liệu để kiểm thử** | Actor: UserId=2001; Route: `GET /api/notifications`; Seed: Seed 600 thông báo cho User 2001 với mốc thời gian tăng dần từng phút. |
| 8 | **Kết quả mong đợi** | HTTP 200 OK; trả đủ 600 thông báo theo thứ tự mới nhất trước mà không timeout hoặc lỗi bộ nhớ. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationsController.GetAll; NotificationApplicationService.GetAllAsync/ToDto. Lưu ý kiến trúc: `GetAllAsync` hiện chưa phân trang; cần theo dõi hiệu năng khi hộp thư lớn. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 75. NOT-INBOX-0075 — GET /api/notifications — Tính bất biến (read-only idempotency) khi gọi GET lặp lại [NOT-INBOX-0075]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 75 |
| 2 | **ID/Mã kiểm thử** | NOT-INBOX-0075 |
| 3 | **Tên kiểm thử** | GET /api/notifications — Tính bất biến (read-only idempotency) khi gọi GET lặp lại [NOT-INBOX-0075] |
| 4 | **Mô tả kiểm thử** | Kiểm tra hành vi `GET /api/notifications` trong kịch bản: Tính bất biến (read-only idempotency) khi gọi GET lặp lại. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho NotificationService (ASP.NET Core 8 TestServer/Kestrel); SQL database riêng (NotificationDbContext) được reset sạch trước mỗi case; JWT Bearer cấu hình Issuer='JamesThewApi-Test', Audience='JamesThewClient-Test', ClockSkew=00:00:00, khóa ký đối xứng >= 32 byte chỉ dùng cho QA; SignalR IHubContext<NotificationsHub>, IFirebaseMessagingTransport và IEmailDispatcher gắn spy/stub kiểm soát được; tuyệt đối không dùng credential production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp dữ liệu nền: Seed 3 thông báo `IsRead=false` cho User 2001; gọi `GET /api/notifications` 3 lần liên tiếp. 2) Thiết lập header xác thực cho request: Authorization: Bearer <JWT hợp lệ NameIdentifier='2001', role='MEMBER'>; chụp snapshot bảng Notifications/DeviceTokens/Schedules trước thao tác. 3) Gửi HTTP request `GET /api/notifications` với dữ liệu: Không có body. 4) Thu thập HTTP status code, header phản hồi và parse body JSON theo cấu trúc `ApiResponse<T>` (`success`, `message`, `data`). 5) Truy vấn lại DB và kiểm tra spy SignalR/FCM/SMTP: Xác nhận cấu trúc JSON, thứ tự bản ghi và trạng thái DB không bị ghi ngoài ý muốn. 6) Lưu bằng chứng kiểm thử đã che (mask) chuỗi JWT, device token và địa chỉ email nhạy cảm. |
| 7 | **Dữ liệu để kiểm thử** | Actor: UserId=2001; Route: `GET /api/notifications`; Seed: Seed 3 thông báo `IsRead=false` cho User 2001; gọi `GET /api/notifications` 3 lần liên tiếp. |
| 8 | **Kết quả mong đợi** | Cả 3 lần đều trả HTTP 200 OK với cùng kết quả; việc đọc danh sách dùng `AsNoTracking()` và không tự động đổi `IsRead` sang `true`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationsController.GetAll; NotificationApplicationService.GetAllAsync/ToDto. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 76. NOT-INBOX-0076 — GET /api/notifications/summary — Hộp thư rỗng hoàn toàn [NOT-INBOX-0076]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 76 |
| 2 | **ID/Mã kiểm thử** | NOT-INBOX-0076 |
| 3 | **Tên kiểm thử** | GET /api/notifications/summary — Hộp thư rỗng hoàn toàn [NOT-INBOX-0076] |
| 4 | **Mô tả kiểm thử** | Xác minh logic tổng hợp chuông thông báo (`GetSummaryAsync`: `UnreadCount` + `Take(10)`) khi: Hộp thư rỗng hoàn toàn. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho NotificationService (ASP.NET Core 8 TestServer/Kestrel); SQL database riêng (NotificationDbContext) được reset sạch trước mỗi case; JWT Bearer cấu hình Issuer='JamesThewApi-Test', Audience='JamesThewClient-Test', ClockSkew=00:00:00, khóa ký đối xứng >= 32 byte chỉ dùng cho QA; SignalR IHubContext<NotificationsHub>, IFirebaseMessagingTransport và IEmailDispatcher gắn spy/stub kiểm soát được; tuyệt đối không dùng credential production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp dữ liệu nền: 0 bản ghi cho User 2001. 2) Thiết lập header xác thực cho request: Authorization: Bearer <JWT UserId=2001, Role=MEMBER>; chụp snapshot bảng Notifications/DeviceTokens/Schedules trước thao tác. 3) Gửi HTTP request `GET /api/notifications/summary` với dữ liệu: Không có body. 4) Thu thập HTTP status code, header phản hồi và parse body JSON theo cấu trúc `ApiResponse<T>` (`success`, `message`, `data`). 5) Truy vấn lại DB và kiểm tra spy SignalR/FCM/SMTP: Kiểm tra `data.unreadCount`, độ dài `data.recentNotifications` (<=10) và thứ tự giảm dần `createdAt`. 6) Lưu bằng chứng kiểm thử đã che (mask) chuỗi JWT, device token và địa chỉ email nhạy cảm. |
| 7 | **Dữ liệu để kiểm thử** | Actor: UserId=2001 (MEMBER); Route: `GET /api/notifications/summary`; Seed: 0 bản ghi cho User 2001. |
| 8 | **Kết quả mong đợi** | HTTP 200 OK; `unreadCount=0`, `recentNotifications=[]`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationsController.GetSummary; NotificationApplicationService.GetSummaryAsync. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 77. NOT-INBOX-0077 — GET /api/notifications/summary — Có đúng 1 thông báo chưa đọc [NOT-INBOX-0077]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 77 |
| 2 | **ID/Mã kiểm thử** | NOT-INBOX-0077 |
| 3 | **Tên kiểm thử** | GET /api/notifications/summary — Có đúng 1 thông báo chưa đọc [NOT-INBOX-0077] |
| 4 | **Mô tả kiểm thử** | Xác minh logic tổng hợp chuông thông báo (`GetSummaryAsync`: `UnreadCount` + `Take(10)`) khi: Có đúng 1 thông báo chưa đọc. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho NotificationService (ASP.NET Core 8 TestServer/Kestrel); SQL database riêng (NotificationDbContext) được reset sạch trước mỗi case; JWT Bearer cấu hình Issuer='JamesThewApi-Test', Audience='JamesThewClient-Test', ClockSkew=00:00:00, khóa ký đối xứng >= 32 byte chỉ dùng cho QA; SignalR IHubContext<NotificationsHub>, IFirebaseMessagingTransport và IEmailDispatcher gắn spy/stub kiểm soát được; tuyệt đối không dùng credential production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp dữ liệu nền: 1 bản ghi `IsRead=false` cho User 2001. 2) Thiết lập header xác thực cho request: Authorization: Bearer <JWT UserId=2001, Role=MEMBER>; chụp snapshot bảng Notifications/DeviceTokens/Schedules trước thao tác. 3) Gửi HTTP request `GET /api/notifications/summary` với dữ liệu: Không có body. 4) Thu thập HTTP status code, header phản hồi và parse body JSON theo cấu trúc `ApiResponse<T>` (`success`, `message`, `data`). 5) Truy vấn lại DB và kiểm tra spy SignalR/FCM/SMTP: Kiểm tra `data.unreadCount`, độ dài `data.recentNotifications` (<=10) và thứ tự giảm dần `createdAt`. 6) Lưu bằng chứng kiểm thử đã che (mask) chuỗi JWT, device token và địa chỉ email nhạy cảm. |
| 7 | **Dữ liệu để kiểm thử** | Actor: UserId=2001 (MEMBER); Route: `GET /api/notifications/summary`; Seed: 1 bản ghi `IsRead=false` cho User 2001. |
| 8 | **Kết quả mong đợi** | HTTP 200 OK; `unreadCount=1`, `recentNotifications` có 1 phần tử `isRead=false`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationsController.GetSummary; NotificationApplicationService.GetSummaryAsync. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 78. NOT-INBOX-0078 — GET /api/notifications/summary — Có đúng 1 thông báo đã đọc [NOT-INBOX-0078]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 78 |
| 2 | **ID/Mã kiểm thử** | NOT-INBOX-0078 |
| 3 | **Tên kiểm thử** | GET /api/notifications/summary — Có đúng 1 thông báo đã đọc [NOT-INBOX-0078] |
| 4 | **Mô tả kiểm thử** | Xác minh logic tổng hợp chuông thông báo (`GetSummaryAsync`: `UnreadCount` + `Take(10)`) khi: Có đúng 1 thông báo đã đọc. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho NotificationService (ASP.NET Core 8 TestServer/Kestrel); SQL database riêng (NotificationDbContext) được reset sạch trước mỗi case; JWT Bearer cấu hình Issuer='JamesThewApi-Test', Audience='JamesThewClient-Test', ClockSkew=00:00:00, khóa ký đối xứng >= 32 byte chỉ dùng cho QA; SignalR IHubContext<NotificationsHub>, IFirebaseMessagingTransport và IEmailDispatcher gắn spy/stub kiểm soát được; tuyệt đối không dùng credential production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp dữ liệu nền: 1 bản ghi `IsRead=true` cho User 2001. 2) Thiết lập header xác thực cho request: Authorization: Bearer <JWT UserId=2001, Role=MEMBER>; chụp snapshot bảng Notifications/DeviceTokens/Schedules trước thao tác. 3) Gửi HTTP request `GET /api/notifications/summary` với dữ liệu: Không có body. 4) Thu thập HTTP status code, header phản hồi và parse body JSON theo cấu trúc `ApiResponse<T>` (`success`, `message`, `data`). 5) Truy vấn lại DB và kiểm tra spy SignalR/FCM/SMTP: Kiểm tra `data.unreadCount`, độ dài `data.recentNotifications` (<=10) và thứ tự giảm dần `createdAt`. 6) Lưu bằng chứng kiểm thử đã che (mask) chuỗi JWT, device token và địa chỉ email nhạy cảm. |
| 7 | **Dữ liệu để kiểm thử** | Actor: UserId=2001 (MEMBER); Route: `GET /api/notifications/summary`; Seed: 1 bản ghi `IsRead=true` cho User 2001. |
| 8 | **Kết quả mong đợi** | HTTP 200 OK; `unreadCount=0`, `recentNotifications` vẫn hiển thị 1 phần tử `isRead=true`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationsController.GetSummary; NotificationApplicationService.GetSummaryAsync. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 79. NOT-INBOX-0079 — GET /api/notifications/summary — Biên dưới giới hạn 10: có 9 thông báo chưa đọc [NOT-INBOX-0079]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 79 |
| 2 | **ID/Mã kiểm thử** | NOT-INBOX-0079 |
| 3 | **Tên kiểm thử** | GET /api/notifications/summary — Biên dưới giới hạn 10: có 9 thông báo chưa đọc [NOT-INBOX-0079] |
| 4 | **Mô tả kiểm thử** | Xác minh logic tổng hợp chuông thông báo (`GetSummaryAsync`: `UnreadCount` + `Take(10)`) khi: Biên dưới giới hạn 10: có 9 thông báo chưa đọc. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho NotificationService (ASP.NET Core 8 TestServer/Kestrel); SQL database riêng (NotificationDbContext) được reset sạch trước mỗi case; JWT Bearer cấu hình Issuer='JamesThewApi-Test', Audience='JamesThewClient-Test', ClockSkew=00:00:00, khóa ký đối xứng >= 32 byte chỉ dùng cho QA; SignalR IHubContext<NotificationsHub>, IFirebaseMessagingTransport và IEmailDispatcher gắn spy/stub kiểm soát được; tuyệt đối không dùng credential production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp dữ liệu nền: 9 bản ghi `IsRead=false`. 2) Thiết lập header xác thực cho request: Authorization: Bearer <JWT UserId=2001, Role=MEMBER>; chụp snapshot bảng Notifications/DeviceTokens/Schedules trước thao tác. 3) Gửi HTTP request `GET /api/notifications/summary` với dữ liệu: Không có body. 4) Thu thập HTTP status code, header phản hồi và parse body JSON theo cấu trúc `ApiResponse<T>` (`success`, `message`, `data`). 5) Truy vấn lại DB và kiểm tra spy SignalR/FCM/SMTP: Kiểm tra `data.unreadCount`, độ dài `data.recentNotifications` (<=10) và thứ tự giảm dần `createdAt`. 6) Lưu bằng chứng kiểm thử đã che (mask) chuỗi JWT, device token và địa chỉ email nhạy cảm. |
| 7 | **Dữ liệu để kiểm thử** | Actor: UserId=2001 (MEMBER); Route: `GET /api/notifications/summary`; Seed: 9 bản ghi `IsRead=false`. |
| 8 | **Kết quả mong đợi** | HTTP 200 OK; `unreadCount=9`, `recentNotifications` trả đủ 9 bản ghi mới nhất. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationsController.GetSummary; NotificationApplicationService.GetSummaryAsync. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 80. NOT-INBOX-0080 — GET /api/notifications/summary — Đúng biên giới hạn 10: có 10 thông báo chưa đọc [NOT-INBOX-0080]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 80 |
| 2 | **ID/Mã kiểm thử** | NOT-INBOX-0080 |
| 3 | **Tên kiểm thử** | GET /api/notifications/summary — Đúng biên giới hạn 10: có 10 thông báo chưa đọc [NOT-INBOX-0080] |
| 4 | **Mô tả kiểm thử** | Xác minh logic tổng hợp chuông thông báo (`GetSummaryAsync`: `UnreadCount` + `Take(10)`) khi: Đúng biên giới hạn 10: có 10 thông báo chưa đọc. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho NotificationService (ASP.NET Core 8 TestServer/Kestrel); SQL database riêng (NotificationDbContext) được reset sạch trước mỗi case; JWT Bearer cấu hình Issuer='JamesThewApi-Test', Audience='JamesThewClient-Test', ClockSkew=00:00:00, khóa ký đối xứng >= 32 byte chỉ dùng cho QA; SignalR IHubContext<NotificationsHub>, IFirebaseMessagingTransport và IEmailDispatcher gắn spy/stub kiểm soát được; tuyệt đối không dùng credential production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp dữ liệu nền: 10 bản ghi `IsRead=false`. 2) Thiết lập header xác thực cho request: Authorization: Bearer <JWT UserId=2001, Role=MEMBER>; chụp snapshot bảng Notifications/DeviceTokens/Schedules trước thao tác. 3) Gửi HTTP request `GET /api/notifications/summary` với dữ liệu: Không có body. 4) Thu thập HTTP status code, header phản hồi và parse body JSON theo cấu trúc `ApiResponse<T>` (`success`, `message`, `data`). 5) Truy vấn lại DB và kiểm tra spy SignalR/FCM/SMTP: Kiểm tra `data.unreadCount`, độ dài `data.recentNotifications` (<=10) và thứ tự giảm dần `createdAt`. 6) Lưu bằng chứng kiểm thử đã che (mask) chuỗi JWT, device token và địa chỉ email nhạy cảm. |
| 7 | **Dữ liệu để kiểm thử** | Actor: UserId=2001 (MEMBER); Route: `GET /api/notifications/summary`; Seed: 10 bản ghi `IsRead=false`. |
| 8 | **Kết quả mong đợi** | HTTP 200 OK; `unreadCount=10`, `recentNotifications` trả đúng 10 bản ghi. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationsController.GetSummary; NotificationApplicationService.GetSummaryAsync. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 81. NOT-INBOX-0081 — GET /api/notifications/summary — Vượt biên giới hạn 10: có 11 thông báo chưa đọc [NOT-INBOX-0081]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 81 |
| 2 | **ID/Mã kiểm thử** | NOT-INBOX-0081 |
| 3 | **Tên kiểm thử** | GET /api/notifications/summary — Vượt biên giới hạn 10: có 11 thông báo chưa đọc [NOT-INBOX-0081] |
| 4 | **Mô tả kiểm thử** | Xác minh logic tổng hợp chuông thông báo (`GetSummaryAsync`: `UnreadCount` + `Take(10)`) khi: Vượt biên giới hạn 10: có 11 thông báo chưa đọc. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho NotificationService (ASP.NET Core 8 TestServer/Kestrel); SQL database riêng (NotificationDbContext) được reset sạch trước mỗi case; JWT Bearer cấu hình Issuer='JamesThewApi-Test', Audience='JamesThewClient-Test', ClockSkew=00:00:00, khóa ký đối xứng >= 32 byte chỉ dùng cho QA; SignalR IHubContext<NotificationsHub>, IFirebaseMessagingTransport và IEmailDispatcher gắn spy/stub kiểm soát được; tuyệt đối không dùng credential production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp dữ liệu nền: 11 bản ghi `IsRead=false` đánh mốc T-11m..T-1m. 2) Thiết lập header xác thực cho request: Authorization: Bearer <JWT UserId=2001, Role=MEMBER>; chụp snapshot bảng Notifications/DeviceTokens/Schedules trước thao tác. 3) Gửi HTTP request `GET /api/notifications/summary` với dữ liệu: Không có body. 4) Thu thập HTTP status code, header phản hồi và parse body JSON theo cấu trúc `ApiResponse<T>` (`success`, `message`, `data`). 5) Truy vấn lại DB và kiểm tra spy SignalR/FCM/SMTP: Kiểm tra `data.unreadCount`, độ dài `data.recentNotifications` (<=10) và thứ tự giảm dần `createdAt`. 6) Lưu bằng chứng kiểm thử đã che (mask) chuỗi JWT, device token và địa chỉ email nhạy cảm. |
| 7 | **Dữ liệu để kiểm thử** | Actor: UserId=2001 (MEMBER); Route: `GET /api/notifications/summary`; Seed: 11 bản ghi `IsRead=false` đánh mốc T-11m..T-1m. |
| 8 | **Kết quả mong đợi** | HTTP 200 OK; `unreadCount=11` (đếm toàn bộ), nhưng `recentNotifications` chỉ lấy đúng 10 bản ghi mới nhất (`Take(10)` loại bản ghi T-11m). |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationsController.GetSummary; NotificationApplicationService.GetSummaryAsync. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 82. NOT-INBOX-0082 — GET /api/notifications/summary — Hộp thư lớn hỗn hợp 25 chưa đọc + 15 đã đọc [NOT-INBOX-0082]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 82 |
| 2 | **ID/Mã kiểm thử** | NOT-INBOX-0082 |
| 3 | **Tên kiểm thử** | GET /api/notifications/summary — Hộp thư lớn hỗn hợp 25 chưa đọc + 15 đã đọc [NOT-INBOX-0082] |
| 4 | **Mô tả kiểm thử** | Xác minh logic tổng hợp chuông thông báo (`GetSummaryAsync`: `UnreadCount` + `Take(10)`) khi: Hộp thư lớn hỗn hợp 25 chưa đọc + 15 đã đọc. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho NotificationService (ASP.NET Core 8 TestServer/Kestrel); SQL database riêng (NotificationDbContext) được reset sạch trước mỗi case; JWT Bearer cấu hình Issuer='JamesThewApi-Test', Audience='JamesThewClient-Test', ClockSkew=00:00:00, khóa ký đối xứng >= 32 byte chỉ dùng cho QA; SignalR IHubContext<NotificationsHub>, IFirebaseMessagingTransport và IEmailDispatcher gắn spy/stub kiểm soát được; tuyệt đối không dùng credential production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp dữ liệu nền: 40 bản ghi (25 unread, 15 read) xen kẽ thời gian. 2) Thiết lập header xác thực cho request: Authorization: Bearer <JWT UserId=2001, Role=MEMBER>; chụp snapshot bảng Notifications/DeviceTokens/Schedules trước thao tác. 3) Gửi HTTP request `GET /api/notifications/summary` với dữ liệu: Không có body. 4) Thu thập HTTP status code, header phản hồi và parse body JSON theo cấu trúc `ApiResponse<T>` (`success`, `message`, `data`). 5) Truy vấn lại DB và kiểm tra spy SignalR/FCM/SMTP: Kiểm tra `data.unreadCount`, độ dài `data.recentNotifications` (<=10) và thứ tự giảm dần `createdAt`. 6) Lưu bằng chứng kiểm thử đã che (mask) chuỗi JWT, device token và địa chỉ email nhạy cảm. |
| 7 | **Dữ liệu để kiểm thử** | Actor: UserId=2001 (MEMBER); Route: `GET /api/notifications/summary`; Seed: 40 bản ghi (25 unread, 15 read) xen kẽ thời gian. |
| 8 | **Kết quả mong đợi** | HTTP 200 OK; `unreadCount=25`, `recentNotifications` có đúng 10 bản ghi mới nhất theo `CreatedAt DESC`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationsController.GetSummary; NotificationApplicationService.GetSummaryAsync. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 83. NOT-INBOX-0083 — GET /api/notifications/summary — 10 thông báo mới nhất đều đã đọc nhưng còn 5 thông báo cũ chưa đọc [NOT-INBOX-0083]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 83 |
| 2 | **ID/Mã kiểm thử** | NOT-INBOX-0083 |
| 3 | **Tên kiểm thử** | GET /api/notifications/summary — 10 thông báo mới nhất đều đã đọc nhưng còn 5 thông báo cũ chưa đọc [NOT-INBOX-0083] |
| 4 | **Mô tả kiểm thử** | Xác minh logic tổng hợp chuông thông báo (`GetSummaryAsync`: `UnreadCount` + `Take(10)`) khi: 10 thông báo mới nhất đều đã đọc nhưng còn 5 thông báo cũ chưa đọc. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho NotificationService (ASP.NET Core 8 TestServer/Kestrel); SQL database riêng (NotificationDbContext) được reset sạch trước mỗi case; JWT Bearer cấu hình Issuer='JamesThewApi-Test', Audience='JamesThewClient-Test', ClockSkew=00:00:00, khóa ký đối xứng >= 32 byte chỉ dùng cho QA; SignalR IHubContext<NotificationsHub>, IFirebaseMessagingTransport và IEmailDispatcher gắn spy/stub kiểm soát được; tuyệt đối không dùng credential production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp dữ liệu nền: 5 bản ghi cũ `IsRead=false` (T-60m..T-56m) và 10 bản ghi mới `IsRead=true` (T-10m..T-1m). 2) Thiết lập header xác thực cho request: Authorization: Bearer <JWT UserId=2001, Role=MEMBER>; chụp snapshot bảng Notifications/DeviceTokens/Schedules trước thao tác. 3) Gửi HTTP request `GET /api/notifications/summary` với dữ liệu: Không có body. 4) Thu thập HTTP status code, header phản hồi và parse body JSON theo cấu trúc `ApiResponse<T>` (`success`, `message`, `data`). 5) Truy vấn lại DB và kiểm tra spy SignalR/FCM/SMTP: Kiểm tra `data.unreadCount`, độ dài `data.recentNotifications` (<=10) và thứ tự giảm dần `createdAt`. 6) Lưu bằng chứng kiểm thử đã che (mask) chuỗi JWT, device token và địa chỉ email nhạy cảm. |
| 7 | **Dữ liệu để kiểm thử** | Actor: UserId=2001 (MEMBER); Route: `GET /api/notifications/summary`; Seed: 5 bản ghi cũ `IsRead=false` (T-60m..T-56m) và 10 bản ghi mới `IsRead=true` (T-10m..T-1m). |
| 8 | **Kết quả mong đợi** | HTTP 200 OK; `unreadCount=5` vẫn phản ánh đúng 5 thông báo cũ chưa đọc, trong khi `recentNotifications` hiển thị 10 thông báo mới nhất. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationsController.GetSummary; NotificationApplicationService.GetSummaryAsync. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 84. NOT-INBOX-0084 — GET /api/notifications/summary — Toàn bộ 20 thông báo đều đã đọc [NOT-INBOX-0084]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 84 |
| 2 | **ID/Mã kiểm thử** | NOT-INBOX-0084 |
| 3 | **Tên kiểm thử** | GET /api/notifications/summary — Toàn bộ 20 thông báo đều đã đọc [NOT-INBOX-0084] |
| 4 | **Mô tả kiểm thử** | Xác minh logic tổng hợp chuông thông báo (`GetSummaryAsync`: `UnreadCount` + `Take(10)`) khi: Toàn bộ 20 thông báo đều đã đọc. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho NotificationService (ASP.NET Core 8 TestServer/Kestrel); SQL database riêng (NotificationDbContext) được reset sạch trước mỗi case; JWT Bearer cấu hình Issuer='JamesThewApi-Test', Audience='JamesThewClient-Test', ClockSkew=00:00:00, khóa ký đối xứng >= 32 byte chỉ dùng cho QA; SignalR IHubContext<NotificationsHub>, IFirebaseMessagingTransport và IEmailDispatcher gắn spy/stub kiểm soát được; tuyệt đối không dùng credential production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp dữ liệu nền: 20 bản ghi `IsRead=true`. 2) Thiết lập header xác thực cho request: Authorization: Bearer <JWT UserId=2001, Role=MEMBER>; chụp snapshot bảng Notifications/DeviceTokens/Schedules trước thao tác. 3) Gửi HTTP request `GET /api/notifications/summary` với dữ liệu: Không có body. 4) Thu thập HTTP status code, header phản hồi và parse body JSON theo cấu trúc `ApiResponse<T>` (`success`, `message`, `data`). 5) Truy vấn lại DB và kiểm tra spy SignalR/FCM/SMTP: Kiểm tra `data.unreadCount`, độ dài `data.recentNotifications` (<=10) và thứ tự giảm dần `createdAt`. 6) Lưu bằng chứng kiểm thử đã che (mask) chuỗi JWT, device token và địa chỉ email nhạy cảm. |
| 7 | **Dữ liệu để kiểm thử** | Actor: UserId=2001 (MEMBER); Route: `GET /api/notifications/summary`; Seed: 20 bản ghi `IsRead=true`. |
| 8 | **Kết quả mong đợi** | HTTP 200 OK; `unreadCount=0`, `recentNotifications` có 10 bản ghi mới nhất với `isRead=true`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationsController.GetSummary; NotificationApplicationService.GetSummaryAsync. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 85. NOT-INBOX-0085 — GET /api/notifications/summary — Cô lập dữ liệu summary giữa User 2001 và User 2002 [NOT-INBOX-0085]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 85 |
| 2 | **ID/Mã kiểm thử** | NOT-INBOX-0085 |
| 3 | **Tên kiểm thử** | GET /api/notifications/summary — Cô lập dữ liệu summary giữa User 2001 và User 2002 [NOT-INBOX-0085] |
| 4 | **Mô tả kiểm thử** | Xác minh logic tổng hợp chuông thông báo (`GetSummaryAsync`: `UnreadCount` + `Take(10)`) khi: Cô lập dữ liệu summary giữa User 2001 và User 2002. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho NotificationService (ASP.NET Core 8 TestServer/Kestrel); SQL database riêng (NotificationDbContext) được reset sạch trước mỗi case; JWT Bearer cấu hình Issuer='JamesThewApi-Test', Audience='JamesThewClient-Test', ClockSkew=00:00:00, khóa ký đối xứng >= 32 byte chỉ dùng cho QA; SignalR IHubContext<NotificationsHub>, IFirebaseMessagingTransport và IEmailDispatcher gắn spy/stub kiểm soát được; tuyệt đối không dùng credential production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp dữ liệu nền: User 2001 có 2 unread; User 2002 có 50 unread. 2) Thiết lập header xác thực cho request: Authorization: Bearer <JWT UserId=2001, Role=MEMBER>; chụp snapshot bảng Notifications/DeviceTokens/Schedules trước thao tác. 3) Gửi HTTP request `GET /api/notifications/summary` với dữ liệu: Không có body. 4) Thu thập HTTP status code, header phản hồi và parse body JSON theo cấu trúc `ApiResponse<T>` (`success`, `message`, `data`). 5) Truy vấn lại DB và kiểm tra spy SignalR/FCM/SMTP: Kiểm tra `data.unreadCount`, độ dài `data.recentNotifications` (<=10) và thứ tự giảm dần `createdAt`. 6) Lưu bằng chứng kiểm thử đã che (mask) chuỗi JWT, device token và địa chỉ email nhạy cảm. |
| 7 | **Dữ liệu để kiểm thử** | Actor: UserId=2001 (MEMBER); Route: `GET /api/notifications/summary`; Seed: User 2001 có 2 unread; User 2002 có 50 unread. |
| 8 | **Kết quả mong đợi** | HTTP 200 OK cho User 2001 với `unreadCount=2` và `recentNotifications.length=2`; không cộng nhầm số chưa đọc của User 2002. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationsController.GetSummary; NotificationApplicationService.GetSummaryAsync. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 86. NOT-INBOX-0086 — GET /api/notifications/summary — Member đã hết hạn VIP gọi summary trên thanh điều hướng [NOT-INBOX-0086]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 86 |
| 2 | **ID/Mã kiểm thử** | NOT-INBOX-0086 |
| 3 | **Tên kiểm thử** | GET /api/notifications/summary — Member đã hết hạn VIP gọi summary trên thanh điều hướng [NOT-INBOX-0086] |
| 4 | **Mô tả kiểm thử** | Xác minh logic tổng hợp chuông thông báo (`GetSummaryAsync`: `UnreadCount` + `Take(10)`) khi: Member đã hết hạn VIP gọi summary trên thanh điều hướng. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho NotificationService (ASP.NET Core 8 TestServer/Kestrel); SQL database riêng (NotificationDbContext) được reset sạch trước mỗi case; JWT Bearer cấu hình Issuer='JamesThewApi-Test', Audience='JamesThewClient-Test', ClockSkew=00:00:00, khóa ký đối xứng >= 32 byte chỉ dùng cho QA; SignalR IHubContext<NotificationsHub>, IFirebaseMessagingTransport và IEmailDispatcher gắn spy/stub kiểm soát được; tuyệt đối không dùng credential production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp dữ liệu nền: Actor User 2003 (subscription đã hết hạn) có 3 unread. 2) Thiết lập header xác thực cho request: Authorization: Bearer <JWT UserId=2003, Role=MEMBER>; chụp snapshot bảng Notifications/DeviceTokens/Schedules trước thao tác. 3) Gửi HTTP request `GET /api/notifications/summary` với dữ liệu: Không có body. 4) Thu thập HTTP status code, header phản hồi và parse body JSON theo cấu trúc `ApiResponse<T>` (`success`, `message`, `data`). 5) Truy vấn lại DB và kiểm tra spy SignalR/FCM/SMTP: Kiểm tra `data.unreadCount`, độ dài `data.recentNotifications` (<=10) và thứ tự giảm dần `createdAt`. 6) Lưu bằng chứng kiểm thử đã che (mask) chuỗi JWT, device token và địa chỉ email nhạy cảm. |
| 7 | **Dữ liệu để kiểm thử** | Actor: UserId=2003 (MEMBER); Route: `GET /api/notifications/summary`; Seed: Actor User 2003 (subscription đã hết hạn) có 3 unread. |
| 8 | **Kết quả mong đợi** | HTTP 200 OK; trả đúng `unreadCount=3` và 3 thông báo (ví dụ thông báo nhắc gia hạn gói VIP). |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationsController.GetSummary; NotificationApplicationService.GetSummaryAsync. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 87. NOT-INBOX-0087 — GET /api/notifications/summary — Admin gọi summary chỉ thấy hộp thư cá nhân Admin [NOT-INBOX-0087]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 87 |
| 2 | **ID/Mã kiểm thử** | NOT-INBOX-0087 |
| 3 | **Tên kiểm thử** | GET /api/notifications/summary — Admin gọi summary chỉ thấy hộp thư cá nhân Admin [NOT-INBOX-0087] |
| 4 | **Mô tả kiểm thử** | Xác minh logic tổng hợp chuông thông báo (`GetSummaryAsync`: `UnreadCount` + `Take(10)`) khi: Admin gọi summary chỉ thấy hộp thư cá nhân Admin. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho NotificationService (ASP.NET Core 8 TestServer/Kestrel); SQL database riêng (NotificationDbContext) được reset sạch trước mỗi case; JWT Bearer cấu hình Issuer='JamesThewApi-Test', Audience='JamesThewClient-Test', ClockSkew=00:00:00, khóa ký đối xứng >= 32 byte chỉ dùng cho QA; SignalR IHubContext<NotificationsHub>, IFirebaseMessagingTransport và IEmailDispatcher gắn spy/stub kiểm soát được; tuyệt đối không dùng credential production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp dữ liệu nền: Actor Admin 9001 có 2 thông báo feedback; hệ thống có 100 thông báo của Member khác. 2) Thiết lập header xác thực cho request: Authorization: Bearer <JWT UserId=9001, Role=ADMIN>; chụp snapshot bảng Notifications/DeviceTokens/Schedules trước thao tác. 3) Gửi HTTP request `GET /api/notifications/summary` với dữ liệu: Không có body. 4) Thu thập HTTP status code, header phản hồi và parse body JSON theo cấu trúc `ApiResponse<T>` (`success`, `message`, `data`). 5) Truy vấn lại DB và kiểm tra spy SignalR/FCM/SMTP: Kiểm tra `data.unreadCount`, độ dài `data.recentNotifications` (<=10) và thứ tự giảm dần `createdAt`. 6) Lưu bằng chứng kiểm thử đã che (mask) chuỗi JWT, device token và địa chỉ email nhạy cảm. |
| 7 | **Dữ liệu để kiểm thử** | Actor: UserId=9001 (ADMIN); Route: `GET /api/notifications/summary`; Seed: Actor Admin 9001 có 2 thông báo feedback; hệ thống có 100 thông báo của Member khác. |
| 8 | **Kết quả mong đợi** | HTTP 200 OK; `unreadCount=2`, chỉ trả thông báo có `UserId=9001`, không gộp thông báo toàn hệ thống. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationsController.GetSummary; NotificationApplicationService.GetSummaryAsync. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 88. NOT-INBOX-0088 — GET /api/notifications/summary — Chef gọi summary hộp thư của mình [NOT-INBOX-0088]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 88 |
| 2 | **ID/Mã kiểm thử** | NOT-INBOX-0088 |
| 3 | **Tên kiểm thử** | GET /api/notifications/summary — Chef gọi summary hộp thư của mình [NOT-INBOX-0088] |
| 4 | **Mô tả kiểm thử** | Xác minh logic tổng hợp chuông thông báo (`GetSummaryAsync`: `UnreadCount` + `Take(10)`) khi: Chef gọi summary hộp thư của mình. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho NotificationService (ASP.NET Core 8 TestServer/Kestrel); SQL database riêng (NotificationDbContext) được reset sạch trước mỗi case; JWT Bearer cấu hình Issuer='JamesThewApi-Test', Audience='JamesThewClient-Test', ClockSkew=00:00:00, khóa ký đối xứng >= 32 byte chỉ dùng cho QA; SignalR IHubContext<NotificationsHub>, IFirebaseMessagingTransport và IEmailDispatcher gắn spy/stub kiểm soát được; tuyệt đối không dùng credential production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp dữ liệu nền: Actor Chef 2004 có 4 thông báo (1 unread, 3 read). 2) Thiết lập header xác thực cho request: Authorization: Bearer <JWT UserId=2004, Role=CHEF>; chụp snapshot bảng Notifications/DeviceTokens/Schedules trước thao tác. 3) Gửi HTTP request `GET /api/notifications/summary` với dữ liệu: Không có body. 4) Thu thập HTTP status code, header phản hồi và parse body JSON theo cấu trúc `ApiResponse<T>` (`success`, `message`, `data`). 5) Truy vấn lại DB và kiểm tra spy SignalR/FCM/SMTP: Kiểm tra `data.unreadCount`, độ dài `data.recentNotifications` (<=10) và thứ tự giảm dần `createdAt`. 6) Lưu bằng chứng kiểm thử đã che (mask) chuỗi JWT, device token và địa chỉ email nhạy cảm. |
| 7 | **Dữ liệu để kiểm thử** | Actor: UserId=2004 (CHEF); Route: `GET /api/notifications/summary`; Seed: Actor Chef 2004 có 4 thông báo (1 unread, 3 read). |
| 8 | **Kết quả mong đợi** | HTTP 200 OK; `unreadCount=1`, `recentNotifications` có 4 phần tử. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationsController.GetSummary; NotificationApplicationService.GetSummaryAsync. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 89. NOT-INBOX-0089 — GET /api/notifications/summary — Kiểm tra chuẩn hóa UTC và ẩn EventKey trong recentNotifications [NOT-INBOX-0089]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 89 |
| 2 | **ID/Mã kiểm thử** | NOT-INBOX-0089 |
| 3 | **Tên kiểm thử** | GET /api/notifications/summary — Kiểm tra chuẩn hóa UTC và ẩn EventKey trong recentNotifications [NOT-INBOX-0089] |
| 4 | **Mô tả kiểm thử** | Xác minh logic tổng hợp chuông thông báo (`GetSummaryAsync`: `UnreadCount` + `Take(10)`) khi: Kiểm tra chuẩn hóa UTC và ẩn EventKey trong recentNotifications. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho NotificationService (ASP.NET Core 8 TestServer/Kestrel); SQL database riêng (NotificationDbContext) được reset sạch trước mỗi case; JWT Bearer cấu hình Issuer='JamesThewApi-Test', Audience='JamesThewClient-Test', ClockSkew=00:00:00, khóa ký đối xứng >= 32 byte chỉ dùng cho QA; SignalR IHubContext<NotificationsHub>, IFirebaseMessagingTransport và IEmailDispatcher gắn spy/stub kiểm soát được; tuyệt đối không dùng credential production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp dữ liệu nền: 1 bản ghi User 2001 có `EventKey='contest.created:9:user:2001'`. 2) Thiết lập header xác thực cho request: Authorization: Bearer <JWT UserId=2001, Role=MEMBER>; chụp snapshot bảng Notifications/DeviceTokens/Schedules trước thao tác. 3) Gửi HTTP request `GET /api/notifications/summary` với dữ liệu: Không có body. 4) Thu thập HTTP status code, header phản hồi và parse body JSON theo cấu trúc `ApiResponse<T>` (`success`, `message`, `data`). 5) Truy vấn lại DB và kiểm tra spy SignalR/FCM/SMTP: Kiểm tra `data.unreadCount`, độ dài `data.recentNotifications` (<=10) và thứ tự giảm dần `createdAt`. 6) Lưu bằng chứng kiểm thử đã che (mask) chuỗi JWT, device token và địa chỉ email nhạy cảm. |
| 7 | **Dữ liệu để kiểm thử** | Actor: UserId=2001 (MEMBER); Route: `GET /api/notifications/summary`; Seed: 1 bản ghi User 2001 có `EventKey='contest.created:9:user:2001'`. |
| 8 | **Kết quả mong đợi** | HTTP 200 OK; phần tử trong `recentNotifications` có `createdAt` dạng UTC và không lộ thuộc tính `eventKey`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationsController.GetSummary; NotificationApplicationService.GetSummaryAsync. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 90. NOT-INBOX-0090 — GET /api/notifications/summary — Bao gồm cả thông báo import từ hệ thống cũ (legacy) [NOT-INBOX-0090]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 90 |
| 2 | **ID/Mã kiểm thử** | NOT-INBOX-0090 |
| 3 | **Tên kiểm thử** | GET /api/notifications/summary — Bao gồm cả thông báo import từ hệ thống cũ (legacy) [NOT-INBOX-0090] |
| 4 | **Mô tả kiểm thử** | Xác minh logic tổng hợp chuông thông báo (`GetSummaryAsync`: `UnreadCount` + `Take(10)`) khi: Bao gồm cả thông báo import từ hệ thống cũ (legacy). |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho NotificationService (ASP.NET Core 8 TestServer/Kestrel); SQL database riêng (NotificationDbContext) được reset sạch trước mỗi case; JWT Bearer cấu hình Issuer='JamesThewApi-Test', Audience='JamesThewClient-Test', ClockSkew=00:00:00, khóa ký đối xứng >= 32 byte chỉ dùng cho QA; SignalR IHubContext<NotificationsHub>, IFirebaseMessagingTransport và IEmailDispatcher gắn spy/stub kiểm soát được; tuyệt đối không dùng credential production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp dữ liệu nền: Seed 2 thông báo `EventKey='legacy:10'` (unread) và 1 thông báo mới (unread). 2) Thiết lập header xác thực cho request: Authorization: Bearer <JWT UserId=2001, Role=MEMBER>; chụp snapshot bảng Notifications/DeviceTokens/Schedules trước thao tác. 3) Gửi HTTP request `GET /api/notifications/summary` với dữ liệu: Không có body. 4) Thu thập HTTP status code, header phản hồi và parse body JSON theo cấu trúc `ApiResponse<T>` (`success`, `message`, `data`). 5) Truy vấn lại DB và kiểm tra spy SignalR/FCM/SMTP: Kiểm tra `data.unreadCount`, độ dài `data.recentNotifications` (<=10) và thứ tự giảm dần `createdAt`. 6) Lưu bằng chứng kiểm thử đã che (mask) chuỗi JWT, device token và địa chỉ email nhạy cảm. |
| 7 | **Dữ liệu để kiểm thử** | Actor: UserId=2001 (MEMBER); Route: `GET /api/notifications/summary`; Seed: Seed 2 thông báo `EventKey='legacy:10'` (unread) và 1 thông báo mới (unread). |
| 8 | **Kết quả mong đợi** | HTTP 200 OK; `unreadCount=3`, hiển thị liền mạch cả dữ liệu legacy và mới theo `CreatedAt DESC`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationsController.GetSummary; NotificationApplicationService.GetSummaryAsync. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 91. NOT-INBOX-0091 — GET /api/notifications/unread-count — DB hoàn toàn rỗng -> trả 0 [NOT-INBOX-0091]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 91 |
| 2 | **ID/Mã kiểm thử** | NOT-INBOX-0091 |
| 3 | **Tên kiểm thử** | GET /api/notifications/unread-count — DB hoàn toàn rỗng -> trả 0 [NOT-INBOX-0091] |
| 4 | **Mô tả kiểm thử** | Kiểm tra bộ đếm thông báo chưa đọc (`GetUnreadCountAsync`) trong tình huống: DB hoàn toàn rỗng -> trả 0. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho NotificationService (ASP.NET Core 8 TestServer/Kestrel); SQL database riêng (NotificationDbContext) được reset sạch trước mỗi case; JWT Bearer cấu hình Issuer='JamesThewApi-Test', Audience='JamesThewClient-Test', ClockSkew=00:00:00, khóa ký đối xứng >= 32 byte chỉ dùng cho QA; SignalR IHubContext<NotificationsHub>, IFirebaseMessagingTransport và IEmailDispatcher gắn spy/stub kiểm soát được; tuyệt đối không dùng credential production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp dữ liệu nền: 0 bản ghi. 2) Thiết lập header xác thực cho request: Authorization: Bearer <JWT UserId=2001, Role=MEMBER>; chụp snapshot bảng Notifications/DeviceTokens/Schedules trước thao tác. 3) Gửi HTTP request `GET /api/notifications/unread-count` với dữ liệu: Không có body. 4) Thu thập HTTP status code, header phản hồi và parse body JSON theo cấu trúc `ApiResponse<T>` (`success`, `message`, `data`). 5) Truy vấn lại DB và kiểm tra spy SignalR/FCM/SMTP: Xác nhận giá trị số nguyên `data` và đối chiếu `COUNT(*)` thực tế trong bảng `Notifications`. 6) Lưu bằng chứng kiểm thử đã che (mask) chuỗi JWT, device token và địa chỉ email nhạy cảm. |
| 7 | **Dữ liệu để kiểm thử** | Actor: UserId=2001 (MEMBER); Route: `GET /api/notifications/unread-count`; Seed: 0 bản ghi. |
| 8 | **Kết quả mong đợi** | HTTP 200 OK; `data=0`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationsController.GetUnreadCount; NotificationApplicationService.GetUnreadCountAsync. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 92. NOT-INBOX-0092 — GET /api/notifications/unread-count — Chỉ có 5 thông báo đã đọc -> trả 0 [NOT-INBOX-0092]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 92 |
| 2 | **ID/Mã kiểm thử** | NOT-INBOX-0092 |
| 3 | **Tên kiểm thử** | GET /api/notifications/unread-count — Chỉ có 5 thông báo đã đọc -> trả 0 [NOT-INBOX-0092] |
| 4 | **Mô tả kiểm thử** | Kiểm tra bộ đếm thông báo chưa đọc (`GetUnreadCountAsync`) trong tình huống: Chỉ có 5 thông báo đã đọc -> trả 0. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho NotificationService (ASP.NET Core 8 TestServer/Kestrel); SQL database riêng (NotificationDbContext) được reset sạch trước mỗi case; JWT Bearer cấu hình Issuer='JamesThewApi-Test', Audience='JamesThewClient-Test', ClockSkew=00:00:00, khóa ký đối xứng >= 32 byte chỉ dùng cho QA; SignalR IHubContext<NotificationsHub>, IFirebaseMessagingTransport và IEmailDispatcher gắn spy/stub kiểm soát được; tuyệt đối không dùng credential production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp dữ liệu nền: 5 bản ghi `IsRead=true`. 2) Thiết lập header xác thực cho request: Authorization: Bearer <JWT UserId=2001, Role=MEMBER>; chụp snapshot bảng Notifications/DeviceTokens/Schedules trước thao tác. 3) Gửi HTTP request `GET /api/notifications/unread-count` với dữ liệu: Không có body. 4) Thu thập HTTP status code, header phản hồi và parse body JSON theo cấu trúc `ApiResponse<T>` (`success`, `message`, `data`). 5) Truy vấn lại DB và kiểm tra spy SignalR/FCM/SMTP: Xác nhận giá trị số nguyên `data` và đối chiếu `COUNT(*)` thực tế trong bảng `Notifications`. 6) Lưu bằng chứng kiểm thử đã che (mask) chuỗi JWT, device token và địa chỉ email nhạy cảm. |
| 7 | **Dữ liệu để kiểm thử** | Actor: UserId=2001 (MEMBER); Route: `GET /api/notifications/unread-count`; Seed: 5 bản ghi `IsRead=true`. |
| 8 | **Kết quả mong đợi** | HTTP 200 OK; `data=0`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationsController.GetUnreadCount; NotificationApplicationService.GetUnreadCountAsync. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 93. NOT-INBOX-0093 — GET /api/notifications/unread-count — Có đúng 1 thông báo chưa đọc -> trả 1 [NOT-INBOX-0093]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 93 |
| 2 | **ID/Mã kiểm thử** | NOT-INBOX-0093 |
| 3 | **Tên kiểm thử** | GET /api/notifications/unread-count — Có đúng 1 thông báo chưa đọc -> trả 1 [NOT-INBOX-0093] |
| 4 | **Mô tả kiểm thử** | Kiểm tra bộ đếm thông báo chưa đọc (`GetUnreadCountAsync`) trong tình huống: Có đúng 1 thông báo chưa đọc -> trả 1. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho NotificationService (ASP.NET Core 8 TestServer/Kestrel); SQL database riêng (NotificationDbContext) được reset sạch trước mỗi case; JWT Bearer cấu hình Issuer='JamesThewApi-Test', Audience='JamesThewClient-Test', ClockSkew=00:00:00, khóa ký đối xứng >= 32 byte chỉ dùng cho QA; SignalR IHubContext<NotificationsHub>, IFirebaseMessagingTransport và IEmailDispatcher gắn spy/stub kiểm soát được; tuyệt đối không dùng credential production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp dữ liệu nền: 1 unread + 3 read. 2) Thiết lập header xác thực cho request: Authorization: Bearer <JWT UserId=2001, Role=MEMBER>; chụp snapshot bảng Notifications/DeviceTokens/Schedules trước thao tác. 3) Gửi HTTP request `GET /api/notifications/unread-count` với dữ liệu: Không có body. 4) Thu thập HTTP status code, header phản hồi và parse body JSON theo cấu trúc `ApiResponse<T>` (`success`, `message`, `data`). 5) Truy vấn lại DB và kiểm tra spy SignalR/FCM/SMTP: Xác nhận giá trị số nguyên `data` và đối chiếu `COUNT(*)` thực tế trong bảng `Notifications`. 6) Lưu bằng chứng kiểm thử đã che (mask) chuỗi JWT, device token và địa chỉ email nhạy cảm. |
| 7 | **Dữ liệu để kiểm thử** | Actor: UserId=2001 (MEMBER); Route: `GET /api/notifications/unread-count`; Seed: 1 unread + 3 read. |
| 8 | **Kết quả mong đợi** | HTTP 200 OK; `data=1`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationsController.GetUnreadCount; NotificationApplicationService.GetUnreadCountAsync. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 94. NOT-INBOX-0094 — GET /api/notifications/unread-count — Có 9 thông báo chưa đọc -> trả 9 [NOT-INBOX-0094]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 94 |
| 2 | **ID/Mã kiểm thử** | NOT-INBOX-0094 |
| 3 | **Tên kiểm thử** | GET /api/notifications/unread-count — Có 9 thông báo chưa đọc -> trả 9 [NOT-INBOX-0094] |
| 4 | **Mô tả kiểm thử** | Kiểm tra bộ đếm thông báo chưa đọc (`GetUnreadCountAsync`) trong tình huống: Có 9 thông báo chưa đọc -> trả 9. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho NotificationService (ASP.NET Core 8 TestServer/Kestrel); SQL database riêng (NotificationDbContext) được reset sạch trước mỗi case; JWT Bearer cấu hình Issuer='JamesThewApi-Test', Audience='JamesThewClient-Test', ClockSkew=00:00:00, khóa ký đối xứng >= 32 byte chỉ dùng cho QA; SignalR IHubContext<NotificationsHub>, IFirebaseMessagingTransport và IEmailDispatcher gắn spy/stub kiểm soát được; tuyệt đối không dùng credential production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp dữ liệu nền: 9 unread. 2) Thiết lập header xác thực cho request: Authorization: Bearer <JWT UserId=2001, Role=MEMBER>; chụp snapshot bảng Notifications/DeviceTokens/Schedules trước thao tác. 3) Gửi HTTP request `GET /api/notifications/unread-count` với dữ liệu: Không có body. 4) Thu thập HTTP status code, header phản hồi và parse body JSON theo cấu trúc `ApiResponse<T>` (`success`, `message`, `data`). 5) Truy vấn lại DB và kiểm tra spy SignalR/FCM/SMTP: Xác nhận giá trị số nguyên `data` và đối chiếu `COUNT(*)` thực tế trong bảng `Notifications`. 6) Lưu bằng chứng kiểm thử đã che (mask) chuỗi JWT, device token và địa chỉ email nhạy cảm. |
| 7 | **Dữ liệu để kiểm thử** | Actor: UserId=2001 (MEMBER); Route: `GET /api/notifications/unread-count`; Seed: 9 unread. |
| 8 | **Kết quả mong đợi** | HTTP 200 OK; `data=9`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationsController.GetUnreadCount; NotificationApplicationService.GetUnreadCountAsync. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 95. NOT-INBOX-0095 — GET /api/notifications/unread-count — Có 10 thông báo chưa đọc -> trả 10 [NOT-INBOX-0095]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 95 |
| 2 | **ID/Mã kiểm thử** | NOT-INBOX-0095 |
| 3 | **Tên kiểm thử** | GET /api/notifications/unread-count — Có 10 thông báo chưa đọc -> trả 10 [NOT-INBOX-0095] |
| 4 | **Mô tả kiểm thử** | Kiểm tra bộ đếm thông báo chưa đọc (`GetUnreadCountAsync`) trong tình huống: Có 10 thông báo chưa đọc -> trả 10. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho NotificationService (ASP.NET Core 8 TestServer/Kestrel); SQL database riêng (NotificationDbContext) được reset sạch trước mỗi case; JWT Bearer cấu hình Issuer='JamesThewApi-Test', Audience='JamesThewClient-Test', ClockSkew=00:00:00, khóa ký đối xứng >= 32 byte chỉ dùng cho QA; SignalR IHubContext<NotificationsHub>, IFirebaseMessagingTransport và IEmailDispatcher gắn spy/stub kiểm soát được; tuyệt đối không dùng credential production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp dữ liệu nền: 10 unread. 2) Thiết lập header xác thực cho request: Authorization: Bearer <JWT UserId=2001, Role=MEMBER>; chụp snapshot bảng Notifications/DeviceTokens/Schedules trước thao tác. 3) Gửi HTTP request `GET /api/notifications/unread-count` với dữ liệu: Không có body. 4) Thu thập HTTP status code, header phản hồi và parse body JSON theo cấu trúc `ApiResponse<T>` (`success`, `message`, `data`). 5) Truy vấn lại DB và kiểm tra spy SignalR/FCM/SMTP: Xác nhận giá trị số nguyên `data` và đối chiếu `COUNT(*)` thực tế trong bảng `Notifications`. 6) Lưu bằng chứng kiểm thử đã che (mask) chuỗi JWT, device token và địa chỉ email nhạy cảm. |
| 7 | **Dữ liệu để kiểm thử** | Actor: UserId=2001 (MEMBER); Route: `GET /api/notifications/unread-count`; Seed: 10 unread. |
| 8 | **Kết quả mong đợi** | HTTP 200 OK; `data=10`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationsController.GetUnreadCount; NotificationApplicationService.GetUnreadCountAsync. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 96. NOT-INBOX-0096 — GET /api/notifications/unread-count — Có 11 thông báo chưa đọc (vượt giới hạn summary 10) -> vẫn đếm đủ 11 [NOT-INBOX-0096]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 96 |
| 2 | **ID/Mã kiểm thử** | NOT-INBOX-0096 |
| 3 | **Tên kiểm thử** | GET /api/notifications/unread-count — Có 11 thông báo chưa đọc (vượt giới hạn summary 10) -> vẫn đếm đủ 11 [NOT-INBOX-0096] |
| 4 | **Mô tả kiểm thử** | Kiểm tra bộ đếm thông báo chưa đọc (`GetUnreadCountAsync`) trong tình huống: Có 11 thông báo chưa đọc (vượt giới hạn summary 10) -> vẫn đếm đủ 11. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho NotificationService (ASP.NET Core 8 TestServer/Kestrel); SQL database riêng (NotificationDbContext) được reset sạch trước mỗi case; JWT Bearer cấu hình Issuer='JamesThewApi-Test', Audience='JamesThewClient-Test', ClockSkew=00:00:00, khóa ký đối xứng >= 32 byte chỉ dùng cho QA; SignalR IHubContext<NotificationsHub>, IFirebaseMessagingTransport và IEmailDispatcher gắn spy/stub kiểm soát được; tuyệt đối không dùng credential production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp dữ liệu nền: 11 unread. 2) Thiết lập header xác thực cho request: Authorization: Bearer <JWT UserId=2001, Role=MEMBER>; chụp snapshot bảng Notifications/DeviceTokens/Schedules trước thao tác. 3) Gửi HTTP request `GET /api/notifications/unread-count` với dữ liệu: Không có body. 4) Thu thập HTTP status code, header phản hồi và parse body JSON theo cấu trúc `ApiResponse<T>` (`success`, `message`, `data`). 5) Truy vấn lại DB và kiểm tra spy SignalR/FCM/SMTP: Xác nhận giá trị số nguyên `data` và đối chiếu `COUNT(*)` thực tế trong bảng `Notifications`. 6) Lưu bằng chứng kiểm thử đã che (mask) chuỗi JWT, device token và địa chỉ email nhạy cảm. |
| 7 | **Dữ liệu để kiểm thử** | Actor: UserId=2001 (MEMBER); Route: `GET /api/notifications/unread-count`; Seed: 11 unread. |
| 8 | **Kết quả mong đợi** | HTTP 200 OK; `data=11` (không bị cắt ở 10 như danh sách recent). |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationsController.GetUnreadCount; NotificationApplicationService.GetUnreadCountAsync. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 97. NOT-INBOX-0097 — GET /api/notifications/unread-count — Có 100 thông báo chưa đọc -> trả 100 [NOT-INBOX-0097]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 97 |
| 2 | **ID/Mã kiểm thử** | NOT-INBOX-0097 |
| 3 | **Tên kiểm thử** | GET /api/notifications/unread-count — Có 100 thông báo chưa đọc -> trả 100 [NOT-INBOX-0097] |
| 4 | **Mô tả kiểm thử** | Kiểm tra bộ đếm thông báo chưa đọc (`GetUnreadCountAsync`) trong tình huống: Có 100 thông báo chưa đọc -> trả 100. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho NotificationService (ASP.NET Core 8 TestServer/Kestrel); SQL database riêng (NotificationDbContext) được reset sạch trước mỗi case; JWT Bearer cấu hình Issuer='JamesThewApi-Test', Audience='JamesThewClient-Test', ClockSkew=00:00:00, khóa ký đối xứng >= 32 byte chỉ dùng cho QA; SignalR IHubContext<NotificationsHub>, IFirebaseMessagingTransport và IEmailDispatcher gắn spy/stub kiểm soát được; tuyệt đối không dùng credential production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp dữ liệu nền: 100 unread + 50 read. 2) Thiết lập header xác thực cho request: Authorization: Bearer <JWT UserId=2001, Role=MEMBER>; chụp snapshot bảng Notifications/DeviceTokens/Schedules trước thao tác. 3) Gửi HTTP request `GET /api/notifications/unread-count` với dữ liệu: Không có body. 4) Thu thập HTTP status code, header phản hồi và parse body JSON theo cấu trúc `ApiResponse<T>` (`success`, `message`, `data`). 5) Truy vấn lại DB và kiểm tra spy SignalR/FCM/SMTP: Xác nhận giá trị số nguyên `data` và đối chiếu `COUNT(*)` thực tế trong bảng `Notifications`. 6) Lưu bằng chứng kiểm thử đã che (mask) chuỗi JWT, device token và địa chỉ email nhạy cảm. |
| 7 | **Dữ liệu để kiểm thử** | Actor: UserId=2001 (MEMBER); Route: `GET /api/notifications/unread-count`; Seed: 100 unread + 50 read. |
| 8 | **Kết quả mong đợi** | HTTP 200 OK; `data=100`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationsController.GetUnreadCount; NotificationApplicationService.GetUnreadCountAsync. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 98. NOT-INBOX-0098 — GET /api/notifications/unread-count — Tải lớn 550 thông báo chưa đọc -> trả 550 [NOT-INBOX-0098]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 98 |
| 2 | **ID/Mã kiểm thử** | NOT-INBOX-0098 |
| 3 | **Tên kiểm thử** | GET /api/notifications/unread-count — Tải lớn 550 thông báo chưa đọc -> trả 550 [NOT-INBOX-0098] |
| 4 | **Mô tả kiểm thử** | Kiểm tra bộ đếm thông báo chưa đọc (`GetUnreadCountAsync`) trong tình huống: Tải lớn 550 thông báo chưa đọc -> trả 550. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho NotificationService (ASP.NET Core 8 TestServer/Kestrel); SQL database riêng (NotificationDbContext) được reset sạch trước mỗi case; JWT Bearer cấu hình Issuer='JamesThewApi-Test', Audience='JamesThewClient-Test', ClockSkew=00:00:00, khóa ký đối xứng >= 32 byte chỉ dùng cho QA; SignalR IHubContext<NotificationsHub>, IFirebaseMessagingTransport và IEmailDispatcher gắn spy/stub kiểm soát được; tuyệt đối không dùng credential production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp dữ liệu nền: 550 unread. 2) Thiết lập header xác thực cho request: Authorization: Bearer <JWT UserId=2001, Role=MEMBER>; chụp snapshot bảng Notifications/DeviceTokens/Schedules trước thao tác. 3) Gửi HTTP request `GET /api/notifications/unread-count` với dữ liệu: Không có body. 4) Thu thập HTTP status code, header phản hồi và parse body JSON theo cấu trúc `ApiResponse<T>` (`success`, `message`, `data`). 5) Truy vấn lại DB và kiểm tra spy SignalR/FCM/SMTP: Xác nhận giá trị số nguyên `data` và đối chiếu `COUNT(*)` thực tế trong bảng `Notifications`. 6) Lưu bằng chứng kiểm thử đã che (mask) chuỗi JWT, device token và địa chỉ email nhạy cảm. |
| 7 | **Dữ liệu để kiểm thử** | Actor: UserId=2001 (MEMBER); Route: `GET /api/notifications/unread-count`; Seed: 550 unread. |
| 8 | **Kết quả mong đợi** | HTTP 200 OK; `data=550`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationsController.GetUnreadCount; NotificationApplicationService.GetUnreadCountAsync. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 99. NOT-INBOX-0099 — GET /api/notifications/unread-count — Member còn hạn VIP đọc số chưa đọc của chính mình [NOT-INBOX-0099]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 99 |
| 2 | **ID/Mã kiểm thử** | NOT-INBOX-0099 |
| 3 | **Tên kiểm thử** | GET /api/notifications/unread-count — Member còn hạn VIP đọc số chưa đọc của chính mình [NOT-INBOX-0099] |
| 4 | **Mô tả kiểm thử** | Kiểm tra bộ đếm thông báo chưa đọc (`GetUnreadCountAsync`) trong tình huống: Member còn hạn VIP đọc số chưa đọc của chính mình. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho NotificationService (ASP.NET Core 8 TestServer/Kestrel); SQL database riêng (NotificationDbContext) được reset sạch trước mỗi case; JWT Bearer cấu hình Issuer='JamesThewApi-Test', Audience='JamesThewClient-Test', ClockSkew=00:00:00, khóa ký đối xứng >= 32 byte chỉ dùng cho QA; SignalR IHubContext<NotificationsHub>, IFirebaseMessagingTransport và IEmailDispatcher gắn spy/stub kiểm soát được; tuyệt đối không dùng credential production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp dữ liệu nền: 4 unread của 2001. 2) Thiết lập header xác thực cho request: Authorization: Bearer <JWT UserId=2001, Role=MEMBER>; chụp snapshot bảng Notifications/DeviceTokens/Schedules trước thao tác. 3) Gửi HTTP request `GET /api/notifications/unread-count` với dữ liệu: Không có body. 4) Thu thập HTTP status code, header phản hồi và parse body JSON theo cấu trúc `ApiResponse<T>` (`success`, `message`, `data`). 5) Truy vấn lại DB và kiểm tra spy SignalR/FCM/SMTP: Xác nhận giá trị số nguyên `data` và đối chiếu `COUNT(*)` thực tế trong bảng `Notifications`. 6) Lưu bằng chứng kiểm thử đã che (mask) chuỗi JWT, device token và địa chỉ email nhạy cảm. |
| 7 | **Dữ liệu để kiểm thử** | Actor: UserId=2001 (MEMBER); Route: `GET /api/notifications/unread-count`; Seed: 4 unread của 2001. |
| 8 | **Kết quả mong đợi** | HTTP 200 OK; `data=4`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationsController.GetUnreadCount; NotificationApplicationService.GetUnreadCountAsync. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 100. NOT-INBOX-0100 — GET /api/notifications/unread-count — Member hết hạn VIP vẫn lấy được unread-count [NOT-INBOX-0100]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 100 |
| 2 | **ID/Mã kiểm thử** | NOT-INBOX-0100 |
| 3 | **Tên kiểm thử** | GET /api/notifications/unread-count — Member hết hạn VIP vẫn lấy được unread-count [NOT-INBOX-0100] |
| 4 | **Mô tả kiểm thử** | Kiểm tra bộ đếm thông báo chưa đọc (`GetUnreadCountAsync`) trong tình huống: Member hết hạn VIP vẫn lấy được unread-count. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho NotificationService (ASP.NET Core 8 TestServer/Kestrel); SQL database riêng (NotificationDbContext) được reset sạch trước mỗi case; JWT Bearer cấu hình Issuer='JamesThewApi-Test', Audience='JamesThewClient-Test', ClockSkew=00:00:00, khóa ký đối xứng >= 32 byte chỉ dùng cho QA; SignalR IHubContext<NotificationsHub>, IFirebaseMessagingTransport và IEmailDispatcher gắn spy/stub kiểm soát được; tuyệt đối không dùng credential production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp dữ liệu nền: 2 unread của 2003. 2) Thiết lập header xác thực cho request: Authorization: Bearer <JWT UserId=2003, Role=MEMBER>; chụp snapshot bảng Notifications/DeviceTokens/Schedules trước thao tác. 3) Gửi HTTP request `GET /api/notifications/unread-count` với dữ liệu: Không có body. 4) Thu thập HTTP status code, header phản hồi và parse body JSON theo cấu trúc `ApiResponse<T>` (`success`, `message`, `data`). 5) Truy vấn lại DB và kiểm tra spy SignalR/FCM/SMTP: Xác nhận giá trị số nguyên `data` và đối chiếu `COUNT(*)` thực tế trong bảng `Notifications`. 6) Lưu bằng chứng kiểm thử đã che (mask) chuỗi JWT, device token và địa chỉ email nhạy cảm. |
| 7 | **Dữ liệu để kiểm thử** | Actor: UserId=2003 (MEMBER); Route: `GET /api/notifications/unread-count`; Seed: 2 unread của 2003. |
| 8 | **Kết quả mong đợi** | HTTP 200 OK; `data=2`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationsController.GetUnreadCount; NotificationApplicationService.GetUnreadCountAsync. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 101. NOT-INBOX-0101 — GET /api/notifications/unread-count — Chef lấy unread-count của tài khoản Chef [NOT-INBOX-0101]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 101 |
| 2 | **ID/Mã kiểm thử** | NOT-INBOX-0101 |
| 3 | **Tên kiểm thử** | GET /api/notifications/unread-count — Chef lấy unread-count của tài khoản Chef [NOT-INBOX-0101] |
| 4 | **Mô tả kiểm thử** | Kiểm tra bộ đếm thông báo chưa đọc (`GetUnreadCountAsync`) trong tình huống: Chef lấy unread-count của tài khoản Chef. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho NotificationService (ASP.NET Core 8 TestServer/Kestrel); SQL database riêng (NotificationDbContext) được reset sạch trước mỗi case; JWT Bearer cấu hình Issuer='JamesThewApi-Test', Audience='JamesThewClient-Test', ClockSkew=00:00:00, khóa ký đối xứng >= 32 byte chỉ dùng cho QA; SignalR IHubContext<NotificationsHub>, IFirebaseMessagingTransport và IEmailDispatcher gắn spy/stub kiểm soát được; tuyệt đối không dùng credential production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp dữ liệu nền: 3 unread của 2004. 2) Thiết lập header xác thực cho request: Authorization: Bearer <JWT UserId=2004, Role=CHEF>; chụp snapshot bảng Notifications/DeviceTokens/Schedules trước thao tác. 3) Gửi HTTP request `GET /api/notifications/unread-count` với dữ liệu: Không có body. 4) Thu thập HTTP status code, header phản hồi và parse body JSON theo cấu trúc `ApiResponse<T>` (`success`, `message`, `data`). 5) Truy vấn lại DB và kiểm tra spy SignalR/FCM/SMTP: Xác nhận giá trị số nguyên `data` và đối chiếu `COUNT(*)` thực tế trong bảng `Notifications`. 6) Lưu bằng chứng kiểm thử đã che (mask) chuỗi JWT, device token và địa chỉ email nhạy cảm. |
| 7 | **Dữ liệu để kiểm thử** | Actor: UserId=2004 (CHEF); Route: `GET /api/notifications/unread-count`; Seed: 3 unread của 2004. |
| 8 | **Kết quả mong đợi** | HTTP 200 OK; `data=3`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationsController.GetUnreadCount; NotificationApplicationService.GetUnreadCountAsync. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 102. NOT-INBOX-0102 — GET /api/notifications/unread-count — Admin lấy unread-count chỉ đếm thông báo của Admin [NOT-INBOX-0102]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 102 |
| 2 | **ID/Mã kiểm thử** | NOT-INBOX-0102 |
| 3 | **Tên kiểm thử** | GET /api/notifications/unread-count — Admin lấy unread-count chỉ đếm thông báo của Admin [NOT-INBOX-0102] |
| 4 | **Mô tả kiểm thử** | Kiểm tra bộ đếm thông báo chưa đọc (`GetUnreadCountAsync`) trong tình huống: Admin lấy unread-count chỉ đếm thông báo của Admin. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho NotificationService (ASP.NET Core 8 TestServer/Kestrel); SQL database riêng (NotificationDbContext) được reset sạch trước mỗi case; JWT Bearer cấu hình Issuer='JamesThewApi-Test', Audience='JamesThewClient-Test', ClockSkew=00:00:00, khóa ký đối xứng >= 32 byte chỉ dùng cho QA; SignalR IHubContext<NotificationsHub>, IFirebaseMessagingTransport và IEmailDispatcher gắn spy/stub kiểm soát được; tuyệt đối không dùng credential production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp dữ liệu nền: 6 unread của 9001 + 40 unread của Member. 2) Thiết lập header xác thực cho request: Authorization: Bearer <JWT UserId=9001, Role=ADMIN>; chụp snapshot bảng Notifications/DeviceTokens/Schedules trước thao tác. 3) Gửi HTTP request `GET /api/notifications/unread-count` với dữ liệu: Không có body. 4) Thu thập HTTP status code, header phản hồi và parse body JSON theo cấu trúc `ApiResponse<T>` (`success`, `message`, `data`). 5) Truy vấn lại DB và kiểm tra spy SignalR/FCM/SMTP: Xác nhận giá trị số nguyên `data` và đối chiếu `COUNT(*)` thực tế trong bảng `Notifications`. 6) Lưu bằng chứng kiểm thử đã che (mask) chuỗi JWT, device token và địa chỉ email nhạy cảm. |
| 7 | **Dữ liệu để kiểm thử** | Actor: UserId=9001 (ADMIN); Route: `GET /api/notifications/unread-count`; Seed: 6 unread của 9001 + 40 unread của Member. |
| 8 | **Kết quả mong đợi** | HTTP 200 OK; `data=6`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationsController.GetUnreadCount; NotificationApplicationService.GetUnreadCountAsync. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 103. NOT-INBOX-0103 — GET /api/notifications/unread-count — Cô lập khi User 2002 có 30 unread còn User 2001 có 0 [NOT-INBOX-0103]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 103 |
| 2 | **ID/Mã kiểm thử** | NOT-INBOX-0103 |
| 3 | **Tên kiểm thử** | GET /api/notifications/unread-count — Cô lập khi User 2002 có 30 unread còn User 2001 có 0 [NOT-INBOX-0103] |
| 4 | **Mô tả kiểm thử** | Kiểm tra bộ đếm thông báo chưa đọc (`GetUnreadCountAsync`) trong tình huống: Cô lập khi User 2002 có 30 unread còn User 2001 có 0. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho NotificationService (ASP.NET Core 8 TestServer/Kestrel); SQL database riêng (NotificationDbContext) được reset sạch trước mỗi case; JWT Bearer cấu hình Issuer='JamesThewApi-Test', Audience='JamesThewClient-Test', ClockSkew=00:00:00, khóa ký đối xứng >= 32 byte chỉ dùng cho QA; SignalR IHubContext<NotificationsHub>, IFirebaseMessagingTransport và IEmailDispatcher gắn spy/stub kiểm soát được; tuyệt đối không dùng credential production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp dữ liệu nền: 0 dòng của 2001; 30 unread của 2002. 2) Thiết lập header xác thực cho request: Authorization: Bearer <JWT UserId=2001, Role=MEMBER>; chụp snapshot bảng Notifications/DeviceTokens/Schedules trước thao tác. 3) Gửi HTTP request `GET /api/notifications/unread-count` với dữ liệu: Không có body. 4) Thu thập HTTP status code, header phản hồi và parse body JSON theo cấu trúc `ApiResponse<T>` (`success`, `message`, `data`). 5) Truy vấn lại DB và kiểm tra spy SignalR/FCM/SMTP: Xác nhận giá trị số nguyên `data` và đối chiếu `COUNT(*)` thực tế trong bảng `Notifications`. 6) Lưu bằng chứng kiểm thử đã che (mask) chuỗi JWT, device token và địa chỉ email nhạy cảm. |
| 7 | **Dữ liệu để kiểm thử** | Actor: UserId=2001 (MEMBER); Route: `GET /api/notifications/unread-count`; Seed: 0 dòng của 2001; 30 unread của 2002. |
| 8 | **Kết quả mong đợi** | HTTP 200 OK; `data=0`, không lộ số lượng của User 2002. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationsController.GetUnreadCount; NotificationApplicationService.GetUnreadCountAsync. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 104. NOT-INBOX-0104 — GET /api/notifications/unread-count — Tăng đúng +3 ngay sau khi PersistAndPushAsync thêm 3 thông báo mới [NOT-INBOX-0104]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 104 |
| 2 | **ID/Mã kiểm thử** | NOT-INBOX-0104 |
| 3 | **Tên kiểm thử** | GET /api/notifications/unread-count — Tăng đúng +3 ngay sau khi PersistAndPushAsync thêm 3 thông báo mới [NOT-INBOX-0104] |
| 4 | **Mô tả kiểm thử** | Kiểm tra bộ đếm thông báo chưa đọc (`GetUnreadCountAsync`) trong tình huống: Tăng đúng +3 ngay sau khi PersistAndPushAsync thêm 3 thông báo mới. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho NotificationService (ASP.NET Core 8 TestServer/Kestrel); SQL database riêng (NotificationDbContext) được reset sạch trước mỗi case; JWT Bearer cấu hình Issuer='JamesThewApi-Test', Audience='JamesThewClient-Test', ClockSkew=00:00:00, khóa ký đối xứng >= 32 byte chỉ dùng cho QA; SignalR IHubContext<NotificationsHub>, IFirebaseMessagingTransport và IEmailDispatcher gắn spy/stub kiểm soát được; tuyệt đối không dùng credential production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp dữ liệu nền: Ban đầu 2 unread -> gọi PersistAndPushAsync thêm 3 dòng mới cho 2001. 2) Thiết lập header xác thực cho request: Authorization: Bearer <JWT UserId=2001, Role=MEMBER>; chụp snapshot bảng Notifications/DeviceTokens/Schedules trước thao tác. 3) Gửi HTTP request `GET /api/notifications/unread-count` với dữ liệu: Không có body. 4) Thu thập HTTP status code, header phản hồi và parse body JSON theo cấu trúc `ApiResponse<T>` (`success`, `message`, `data`). 5) Truy vấn lại DB và kiểm tra spy SignalR/FCM/SMTP: Xác nhận giá trị số nguyên `data` và đối chiếu `COUNT(*)` thực tế trong bảng `Notifications`. 6) Lưu bằng chứng kiểm thử đã che (mask) chuỗi JWT, device token và địa chỉ email nhạy cảm. |
| 7 | **Dữ liệu để kiểm thử** | Actor: UserId=2001 (MEMBER); Route: `GET /api/notifications/unread-count`; Seed: Ban đầu 2 unread -> gọi PersistAndPushAsync thêm 3 dòng mới cho 2001. |
| 8 | **Kết quả mong đợi** | HTTP 200 OK; `data` tăng từ `2` lên `5`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationsController.GetUnreadCount; NotificationApplicationService.GetUnreadCountAsync. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 105. NOT-INBOX-0105 — GET /api/notifications/unread-count — Giảm đúng -1 ngay sau khi đánh dấu đã đọc 1 thông báo chưa đọc [NOT-INBOX-0105]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 105 |
| 2 | **ID/Mã kiểm thử** | NOT-INBOX-0105 |
| 3 | **Tên kiểm thử** | GET /api/notifications/unread-count — Giảm đúng -1 ngay sau khi đánh dấu đã đọc 1 thông báo chưa đọc [NOT-INBOX-0105] |
| 4 | **Mô tả kiểm thử** | Kiểm tra bộ đếm thông báo chưa đọc (`GetUnreadCountAsync`) trong tình huống: Giảm đúng -1 ngay sau khi đánh dấu đã đọc 1 thông báo chưa đọc. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho NotificationService (ASP.NET Core 8 TestServer/Kestrel); SQL database riêng (NotificationDbContext) được reset sạch trước mỗi case; JWT Bearer cấu hình Issuer='JamesThewApi-Test', Audience='JamesThewClient-Test', ClockSkew=00:00:00, khóa ký đối xứng >= 32 byte chỉ dùng cho QA; SignalR IHubContext<NotificationsHub>, IFirebaseMessagingTransport và IEmailDispatcher gắn spy/stub kiểm soát được; tuyệt đối không dùng credential production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp dữ liệu nền: Ban đầu 5 unread -> PUT `/api/notifications/501/read` thành công -> GET `/unread-count`. 2) Thiết lập header xác thực cho request: Authorization: Bearer <JWT UserId=2001, Role=MEMBER>; chụp snapshot bảng Notifications/DeviceTokens/Schedules trước thao tác. 3) Gửi HTTP request `GET /api/notifications/unread-count` với dữ liệu: Không có body. 4) Thu thập HTTP status code, header phản hồi và parse body JSON theo cấu trúc `ApiResponse<T>` (`success`, `message`, `data`). 5) Truy vấn lại DB và kiểm tra spy SignalR/FCM/SMTP: Xác nhận giá trị số nguyên `data` và đối chiếu `COUNT(*)` thực tế trong bảng `Notifications`. 6) Lưu bằng chứng kiểm thử đã che (mask) chuỗi JWT, device token và địa chỉ email nhạy cảm. |
| 7 | **Dữ liệu để kiểm thử** | Actor: UserId=2001 (MEMBER); Route: `GET /api/notifications/unread-count`; Seed: Ban đầu 5 unread -> PUT `/api/notifications/501/read` thành công -> GET `/unread-count`. |
| 8 | **Kết quả mong đợi** | HTTP 200 OK; `data` giảm từ `5` xuống `4`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationsController.GetUnreadCount; NotificationApplicationService.GetUnreadCountAsync. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 106. NOT-INBOX-0106 — GET /api/notifications/unread-count — Giữ nguyên không giảm khi PUT read trên thông báo vốn đã đọc [NOT-INBOX-0106]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 106 |
| 2 | **ID/Mã kiểm thử** | NOT-INBOX-0106 |
| 3 | **Tên kiểm thử** | GET /api/notifications/unread-count — Giữ nguyên không giảm khi PUT read trên thông báo vốn đã đọc [NOT-INBOX-0106] |
| 4 | **Mô tả kiểm thử** | Kiểm tra bộ đếm thông báo chưa đọc (`GetUnreadCountAsync`) trong tình huống: Giữ nguyên không giảm khi PUT read trên thông báo vốn đã đọc. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho NotificationService (ASP.NET Core 8 TestServer/Kestrel); SQL database riêng (NotificationDbContext) được reset sạch trước mỗi case; JWT Bearer cấu hình Issuer='JamesThewApi-Test', Audience='JamesThewClient-Test', ClockSkew=00:00:00, khóa ký đối xứng >= 32 byte chỉ dùng cho QA; SignalR IHubContext<NotificationsHub>, IFirebaseMessagingTransport và IEmailDispatcher gắn spy/stub kiểm soát được; tuyệt đối không dùng credential production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp dữ liệu nền: 4 unread + 1 read (ID=502) -> PUT `/502/read` -> GET `/unread-count`. 2) Thiết lập header xác thực cho request: Authorization: Bearer <JWT UserId=2001, Role=MEMBER>; chụp snapshot bảng Notifications/DeviceTokens/Schedules trước thao tác. 3) Gửi HTTP request `GET /api/notifications/unread-count` với dữ liệu: Không có body. 4) Thu thập HTTP status code, header phản hồi và parse body JSON theo cấu trúc `ApiResponse<T>` (`success`, `message`, `data`). 5) Truy vấn lại DB và kiểm tra spy SignalR/FCM/SMTP: Xác nhận giá trị số nguyên `data` và đối chiếu `COUNT(*)` thực tế trong bảng `Notifications`. 6) Lưu bằng chứng kiểm thử đã che (mask) chuỗi JWT, device token và địa chỉ email nhạy cảm. |
| 7 | **Dữ liệu để kiểm thử** | Actor: UserId=2001 (MEMBER); Route: `GET /api/notifications/unread-count`; Seed: 4 unread + 1 read (ID=502) -> PUT `/502/read` -> GET `/unread-count`. |
| 8 | **Kết quả mong đợi** | HTTP 200 OK; `data` vẫn bằng `4`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationsController.GetUnreadCount; NotificationApplicationService.GetUnreadCountAsync. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 107. NOT-INBOX-0107 — GET /api/notifications/unread-count — Về đúng 0 ngay sau khi gọi PUT /api/notifications/read-all [NOT-INBOX-0107]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 107 |
| 2 | **ID/Mã kiểm thử** | NOT-INBOX-0107 |
| 3 | **Tên kiểm thử** | GET /api/notifications/unread-count — Về đúng 0 ngay sau khi gọi PUT /api/notifications/read-all [NOT-INBOX-0107] |
| 4 | **Mô tả kiểm thử** | Kiểm tra bộ đếm thông báo chưa đọc (`GetUnreadCountAsync`) trong tình huống: Về đúng 0 ngay sau khi gọi PUT /api/notifications/read-all. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho NotificationService (ASP.NET Core 8 TestServer/Kestrel); SQL database riêng (NotificationDbContext) được reset sạch trước mỗi case; JWT Bearer cấu hình Issuer='JamesThewApi-Test', Audience='JamesThewClient-Test', ClockSkew=00:00:00, khóa ký đối xứng >= 32 byte chỉ dùng cho QA; SignalR IHubContext<NotificationsHub>, IFirebaseMessagingTransport và IEmailDispatcher gắn spy/stub kiểm soát được; tuyệt đối không dùng credential production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp dữ liệu nền: 12 unread -> PUT `/read-all` -> GET `/unread-count`. 2) Thiết lập header xác thực cho request: Authorization: Bearer <JWT UserId=2001, Role=MEMBER>; chụp snapshot bảng Notifications/DeviceTokens/Schedules trước thao tác. 3) Gửi HTTP request `GET /api/notifications/unread-count` với dữ liệu: Không có body. 4) Thu thập HTTP status code, header phản hồi và parse body JSON theo cấu trúc `ApiResponse<T>` (`success`, `message`, `data`). 5) Truy vấn lại DB và kiểm tra spy SignalR/FCM/SMTP: Xác nhận giá trị số nguyên `data` và đối chiếu `COUNT(*)` thực tế trong bảng `Notifications`. 6) Lưu bằng chứng kiểm thử đã che (mask) chuỗi JWT, device token và địa chỉ email nhạy cảm. |
| 7 | **Dữ liệu để kiểm thử** | Actor: UserId=2001 (MEMBER); Route: `GET /api/notifications/unread-count`; Seed: 12 unread -> PUT `/read-all` -> GET `/unread-count`. |
| 8 | **Kết quả mong đợi** | HTTP 200 OK; `data=0`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationsController.GetUnreadCount; NotificationApplicationService.GetUnreadCountAsync. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 108. NOT-INBOX-0108 — GET /api/notifications/unread-count — Đối chiếu bất biến: unread-count khớp tuyệt đối với summary.unreadCount [NOT-INBOX-0108]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 108 |
| 2 | **ID/Mã kiểm thử** | NOT-INBOX-0108 |
| 3 | **Tên kiểm thử** | GET /api/notifications/unread-count — Đối chiếu bất biến: unread-count khớp tuyệt đối với summary.unreadCount [NOT-INBOX-0108] |
| 4 | **Mô tả kiểm thử** | Kiểm tra bộ đếm thông báo chưa đọc (`GetUnreadCountAsync`) trong tình huống: Đối chiếu bất biến: unread-count khớp tuyệt đối với summary.unreadCount. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho NotificationService (ASP.NET Core 8 TestServer/Kestrel); SQL database riêng (NotificationDbContext) được reset sạch trước mỗi case; JWT Bearer cấu hình Issuer='JamesThewApi-Test', Audience='JamesThewClient-Test', ClockSkew=00:00:00, khóa ký đối xứng >= 32 byte chỉ dùng cho QA; SignalR IHubContext<NotificationsHub>, IFirebaseMessagingTransport và IEmailDispatcher gắn spy/stub kiểm soát được; tuyệt đối không dùng credential production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp dữ liệu nền: 17 unread + 8 read; gọi song song `/unread-count` và `/summary`. 2) Thiết lập header xác thực cho request: Authorization: Bearer <JWT UserId=2001, Role=MEMBER>; chụp snapshot bảng Notifications/DeviceTokens/Schedules trước thao tác. 3) Gửi HTTP request `GET /api/notifications/unread-count` với dữ liệu: Không có body. 4) Thu thập HTTP status code, header phản hồi và parse body JSON theo cấu trúc `ApiResponse<T>` (`success`, `message`, `data`). 5) Truy vấn lại DB và kiểm tra spy SignalR/FCM/SMTP: Xác nhận giá trị số nguyên `data` và đối chiếu `COUNT(*)` thực tế trong bảng `Notifications`. 6) Lưu bằng chứng kiểm thử đã che (mask) chuỗi JWT, device token và địa chỉ email nhạy cảm. |
| 7 | **Dữ liệu để kiểm thử** | Actor: UserId=2001 (MEMBER); Route: `GET /api/notifications/unread-count`; Seed: 17 unread + 8 read; gọi song song `/unread-count` và `/summary`. |
| 8 | **Kết quả mong đợi** | Cả hai trả HTTP 200 OK và `unreadCount == 17` đồng nhất. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationsController.GetUnreadCount; NotificationApplicationService.GetUnreadCountAsync. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 109. NOT-INBOX-0109 — GET /api/notifications/unread-count — Biên JWT claim sub='0' không có dữ liệu [NOT-INBOX-0109]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 109 |
| 2 | **ID/Mã kiểm thử** | NOT-INBOX-0109 |
| 3 | **Tên kiểm thử** | GET /api/notifications/unread-count — Biên JWT claim sub='0' không có dữ liệu [NOT-INBOX-0109] |
| 4 | **Mô tả kiểm thử** | Kiểm tra bộ đếm thông báo chưa đọc (`GetUnreadCountAsync`) trong tình huống: Biên JWT claim sub='0' không có dữ liệu. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho NotificationService (ASP.NET Core 8 TestServer/Kestrel); SQL database riêng (NotificationDbContext) được reset sạch trước mỗi case; JWT Bearer cấu hình Issuer='JamesThewApi-Test', Audience='JamesThewClient-Test', ClockSkew=00:00:00, khóa ký đối xứng >= 32 byte chỉ dùng cho QA; SignalR IHubContext<NotificationsHub>, IFirebaseMessagingTransport và IEmailDispatcher gắn spy/stub kiểm soát được; tuyệt đối không dùng credential production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp dữ liệu nền: Seed dữ liệu cho User 2001. 2) Thiết lập header xác thực cho request: Authorization: Bearer <JWT UserId=0, Role=MEMBER>; chụp snapshot bảng Notifications/DeviceTokens/Schedules trước thao tác. 3) Gửi HTTP request `GET /api/notifications/unread-count` với dữ liệu: Không có body. 4) Thu thập HTTP status code, header phản hồi và parse body JSON theo cấu trúc `ApiResponse<T>` (`success`, `message`, `data`). 5) Truy vấn lại DB và kiểm tra spy SignalR/FCM/SMTP: Xác nhận giá trị số nguyên `data` và đối chiếu `COUNT(*)` thực tế trong bảng `Notifications`. 6) Lưu bằng chứng kiểm thử đã che (mask) chuỗi JWT, device token và địa chỉ email nhạy cảm. |
| 7 | **Dữ liệu để kiểm thử** | Actor: UserId=0 (MEMBER); Route: `GET /api/notifications/unread-count`; Seed: Seed dữ liệu cho User 2001. |
| 8 | **Kết quả mong đợi** | HTTP 200 OK; `data=0`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationsController.GetUnreadCount; NotificationApplicationService.GetUnreadCountAsync. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 110. NOT-INBOX-0110 — GET /api/notifications/unread-count — Endpoint chỉ đọc không làm thay đổi dữ liệu trong DB [NOT-INBOX-0110]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 110 |
| 2 | **ID/Mã kiểm thử** | NOT-INBOX-0110 |
| 3 | **Tên kiểm thử** | GET /api/notifications/unread-count — Endpoint chỉ đọc không làm thay đổi dữ liệu trong DB [NOT-INBOX-0110] |
| 4 | **Mô tả kiểm thử** | Kiểm tra bộ đếm thông báo chưa đọc (`GetUnreadCountAsync`) trong tình huống: Endpoint chỉ đọc không làm thay đổi dữ liệu trong DB. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho NotificationService (ASP.NET Core 8 TestServer/Kestrel); SQL database riêng (NotificationDbContext) được reset sạch trước mỗi case; JWT Bearer cấu hình Issuer='JamesThewApi-Test', Audience='JamesThewClient-Test', ClockSkew=00:00:00, khóa ký đối xứng >= 32 byte chỉ dùng cho QA; SignalR IHubContext<NotificationsHub>, IFirebaseMessagingTransport và IEmailDispatcher gắn spy/stub kiểm soát được; tuyệt đối không dùng credential production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp dữ liệu nền: 3 unread; gọi `/unread-count` 5 lần liên tiếp. 2) Thiết lập header xác thực cho request: Authorization: Bearer <JWT UserId=2001, Role=MEMBER>; chụp snapshot bảng Notifications/DeviceTokens/Schedules trước thao tác. 3) Gửi HTTP request `GET /api/notifications/unread-count` với dữ liệu: Không có body. 4) Thu thập HTTP status code, header phản hồi và parse body JSON theo cấu trúc `ApiResponse<T>` (`success`, `message`, `data`). 5) Truy vấn lại DB và kiểm tra spy SignalR/FCM/SMTP: Xác nhận giá trị số nguyên `data` và đối chiếu `COUNT(*)` thực tế trong bảng `Notifications`. 6) Lưu bằng chứng kiểm thử đã che (mask) chuỗi JWT, device token và địa chỉ email nhạy cảm. |
| 7 | **Dữ liệu để kiểm thử** | Actor: UserId=2001 (MEMBER); Route: `GET /api/notifications/unread-count`; Seed: 3 unread; gọi `/unread-count` 5 lần liên tiếp. |
| 8 | **Kết quả mong đợi** | Cả 5 lần trả `data=3`; cờ `IsRead` trong DB không đổi. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationsController.GetUnreadCount; NotificationApplicationService.GetUnreadCountAsync. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 111. NOT-INBOX-0111 — PUT /api/notifications/{id}/read — Member còn hạn đánh dấu thông báo chưa đọc thuộc sở hữu [NOT-INBOX-0111]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 111 |
| 2 | **ID/Mã kiểm thử** | NOT-INBOX-0111 |
| 3 | **Tên kiểm thử** | PUT /api/notifications/{id}/read — Member còn hạn đánh dấu thông báo chưa đọc thuộc sở hữu [NOT-INBOX-0111] |
| 4 | **Mô tả kiểm thử** | Xác minh `Member còn hạn` đánh dấu thành công thông báo `IsRead=false` của chính mình sang `IsRead=true`. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho NotificationService (ASP.NET Core 8 TestServer/Kestrel); SQL database riêng (NotificationDbContext) được reset sạch trước mỗi case; JWT Bearer cấu hình Issuer='JamesThewApi-Test', Audience='JamesThewClient-Test', ClockSkew=00:00:00, khóa ký đối xứng >= 32 byte chỉ dùng cho QA; SignalR IHubContext<NotificationsHub>, IFirebaseMessagingTransport và IEmailDispatcher gắn spy/stub kiểm soát được; tuyệt đối không dùng credential production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp dữ liệu nền: Seed NotificationId=501 với `UserId=2001`, `IsRead=false`. 2) Thiết lập header xác thực cho request: Authorization: Bearer <JWT UserId=2001, Role=MEMBER>; chụp snapshot bảng Notifications/DeviceTokens/Schedules trước thao tác. 3) Gửi HTTP request `PUT /api/notifications/501/read` với dữ liệu: Không có body. 4) Thu thập HTTP status code, header phản hồi và parse body JSON theo cấu trúc `ApiResponse<T>` (`success`, `message`, `data`). 5) Truy vấn lại DB và kiểm tra spy SignalR/FCM/SMTP: Kiểm tra `Notifications.Find(501).IsRead == true` trong SQL. 6) Lưu bằng chứng kiểm thử đã che (mask) chuỗi JWT, device token và địa chỉ email nhạy cảm. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member còn hạn (`UserId=2001`); Route: `PUT /api/notifications/501/read`; Seed: NotificationId=501 (`UserId=2001`, `IsRead=false`). |
| 8 | **Kết quả mong đợi** | HTTP 200 OK; JSON `{"success":true,"message":"Notification marked as read.","data":true}`; bản ghi 501 trong DB chuyển sang `IsRead=true`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationsController.MarkAsRead; NotificationApplicationService.MarkAsReadAsync. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 112. NOT-INBOX-0112 — PUT /api/notifications/{id}/read — Member còn hạn gọi lặp idempotent trên thông báo đã đọc [NOT-INBOX-0112]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 112 |
| 2 | **ID/Mã kiểm thử** | NOT-INBOX-0112 |
| 3 | **Tên kiểm thử** | PUT /api/notifications/{id}/read — Member còn hạn gọi lặp idempotent trên thông báo đã đọc [NOT-INBOX-0112] |
| 4 | **Mô tả kiểm thử** | Xác minh tính lũy đẳng (idempotent) khi `Member còn hạn` gửi lại `PUT /read` cho thông báo vốn đã `IsRead=true`. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho NotificationService (ASP.NET Core 8 TestServer/Kestrel); SQL database riêng (NotificationDbContext) được reset sạch trước mỗi case; JWT Bearer cấu hình Issuer='JamesThewApi-Test', Audience='JamesThewClient-Test', ClockSkew=00:00:00, khóa ký đối xứng >= 32 byte chỉ dùng cho QA; SignalR IHubContext<NotificationsHub>, IFirebaseMessagingTransport và IEmailDispatcher gắn spy/stub kiểm soát được; tuyệt đối không dùng credential production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp dữ liệu nền: Seed NotificationId=501 với `UserId=2001`, `IsRead=true`. 2) Thiết lập header xác thực cho request: Authorization: Bearer <JWT UserId=2001, Role=MEMBER>; chụp snapshot bảng Notifications/DeviceTokens/Schedules trước thao tác. 3) Gửi HTTP request `PUT /api/notifications/501/read` với dữ liệu: Không có body. 4) Thu thập HTTP status code, header phản hồi và parse body JSON theo cấu trúc `ApiResponse<T>` (`success`, `message`, `data`). 5) Truy vấn lại DB và kiểm tra spy SignalR/FCM/SMTP: Xác nhận `IsRead` giữ nguyên `true` và không phát sinh ghi DB dư thừa. 6) Lưu bằng chứng kiểm thử đã che (mask) chuỗi JWT, device token và địa chỉ email nhạy cảm. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member còn hạn (`UserId=2001`); Route: `PUT /api/notifications/501/read`; Seed: NotificationId=501 (`UserId=2001`, `IsRead=true`). |
| 8 | **Kết quả mong đợi** | HTTP 200 OK; `success=true`, `data=true`, `message='Notification marked as read.'`; không báo lỗi 400/409. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationApplicationService.MarkAsReadAsync (`if (!notification.IsRead)`). Thiết kế test case chi tiết; chưa chạy thực tế. |

### 113. NOT-INBOX-0113 — PUT /api/notifications/{id}/read — Member hết hạn đánh dấu thông báo chưa đọc thuộc sở hữu [NOT-INBOX-0113]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 113 |
| 2 | **ID/Mã kiểm thử** | NOT-INBOX-0113 |
| 3 | **Tên kiểm thử** | PUT /api/notifications/{id}/read — Member hết hạn đánh dấu thông báo chưa đọc thuộc sở hữu [NOT-INBOX-0113] |
| 4 | **Mô tả kiểm thử** | Xác minh `Member hết hạn` đánh dấu thành công thông báo `IsRead=false` của chính mình sang `IsRead=true`. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho NotificationService (ASP.NET Core 8 TestServer/Kestrel); SQL database riêng (NotificationDbContext) được reset sạch trước mỗi case; JWT Bearer cấu hình Issuer='JamesThewApi-Test', Audience='JamesThewClient-Test', ClockSkew=00:00:00, khóa ký đối xứng >= 32 byte chỉ dùng cho QA; SignalR IHubContext<NotificationsHub>, IFirebaseMessagingTransport và IEmailDispatcher gắn spy/stub kiểm soát được; tuyệt đối không dùng credential production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp dữ liệu nền: Seed NotificationId=501 với `UserId=2003`, `IsRead=false`. 2) Thiết lập header xác thực cho request: Authorization: Bearer <JWT UserId=2003, Role=MEMBER>; chụp snapshot bảng Notifications/DeviceTokens/Schedules trước thao tác. 3) Gửi HTTP request `PUT /api/notifications/501/read` với dữ liệu: Không có body. 4) Thu thập HTTP status code, header phản hồi và parse body JSON theo cấu trúc `ApiResponse<T>` (`success`, `message`, `data`). 5) Truy vấn lại DB và kiểm tra spy SignalR/FCM/SMTP: Kiểm tra `Notifications.Find(501).IsRead == true` trong SQL. 6) Lưu bằng chứng kiểm thử đã che (mask) chuỗi JWT, device token và địa chỉ email nhạy cảm. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member hết hạn (`UserId=2003`); Route: `PUT /api/notifications/501/read`; Seed: NotificationId=501 (`UserId=2003`, `IsRead=false`). |
| 8 | **Kết quả mong đợi** | HTTP 200 OK; JSON `{"success":true,"message":"Notification marked as read.","data":true}`; bản ghi 501 trong DB chuyển sang `IsRead=true`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationsController.MarkAsRead; NotificationApplicationService.MarkAsReadAsync. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 114. NOT-INBOX-0114 — PUT /api/notifications/{id}/read — Member hết hạn gọi lặp idempotent trên thông báo đã đọc [NOT-INBOX-0114]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 114 |
| 2 | **ID/Mã kiểm thử** | NOT-INBOX-0114 |
| 3 | **Tên kiểm thử** | PUT /api/notifications/{id}/read — Member hết hạn gọi lặp idempotent trên thông báo đã đọc [NOT-INBOX-0114] |
| 4 | **Mô tả kiểm thử** | Xác minh tính lũy đẳng (idempotent) khi `Member hết hạn` gửi lại `PUT /read` cho thông báo vốn đã `IsRead=true`. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho NotificationService (ASP.NET Core 8 TestServer/Kestrel); SQL database riêng (NotificationDbContext) được reset sạch trước mỗi case; JWT Bearer cấu hình Issuer='JamesThewApi-Test', Audience='JamesThewClient-Test', ClockSkew=00:00:00, khóa ký đối xứng >= 32 byte chỉ dùng cho QA; SignalR IHubContext<NotificationsHub>, IFirebaseMessagingTransport và IEmailDispatcher gắn spy/stub kiểm soát được; tuyệt đối không dùng credential production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp dữ liệu nền: Seed NotificationId=501 với `UserId=2003`, `IsRead=true`. 2) Thiết lập header xác thực cho request: Authorization: Bearer <JWT UserId=2003, Role=MEMBER>; chụp snapshot bảng Notifications/DeviceTokens/Schedules trước thao tác. 3) Gửi HTTP request `PUT /api/notifications/501/read` với dữ liệu: Không có body. 4) Thu thập HTTP status code, header phản hồi và parse body JSON theo cấu trúc `ApiResponse<T>` (`success`, `message`, `data`). 5) Truy vấn lại DB và kiểm tra spy SignalR/FCM/SMTP: Xác nhận `IsRead` giữ nguyên `true` và không phát sinh ghi DB dư thừa. 6) Lưu bằng chứng kiểm thử đã che (mask) chuỗi JWT, device token và địa chỉ email nhạy cảm. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Member hết hạn (`UserId=2003`); Route: `PUT /api/notifications/501/read`; Seed: NotificationId=501 (`UserId=2003`, `IsRead=true`). |
| 8 | **Kết quả mong đợi** | HTTP 200 OK; `success=true`, `data=true`, `message='Notification marked as read.'`; không báo lỗi 400/409. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationApplicationService.MarkAsReadAsync (`if (!notification.IsRead)`). Thiết kế test case chi tiết; chưa chạy thực tế. |

### 115. NOT-INBOX-0115 — PUT /api/notifications/{id}/read — Chef đánh dấu thông báo chưa đọc thuộc sở hữu [NOT-INBOX-0115]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 115 |
| 2 | **ID/Mã kiểm thử** | NOT-INBOX-0115 |
| 3 | **Tên kiểm thử** | PUT /api/notifications/{id}/read — Chef đánh dấu thông báo chưa đọc thuộc sở hữu [NOT-INBOX-0115] |
| 4 | **Mô tả kiểm thử** | Xác minh `Chef` đánh dấu thành công thông báo `IsRead=false` của chính mình sang `IsRead=true`. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho NotificationService (ASP.NET Core 8 TestServer/Kestrel); SQL database riêng (NotificationDbContext) được reset sạch trước mỗi case; JWT Bearer cấu hình Issuer='JamesThewApi-Test', Audience='JamesThewClient-Test', ClockSkew=00:00:00, khóa ký đối xứng >= 32 byte chỉ dùng cho QA; SignalR IHubContext<NotificationsHub>, IFirebaseMessagingTransport và IEmailDispatcher gắn spy/stub kiểm soát được; tuyệt đối không dùng credential production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp dữ liệu nền: Seed NotificationId=501 với `UserId=2004`, `IsRead=false`. 2) Thiết lập header xác thực cho request: Authorization: Bearer <JWT UserId=2004, Role=CHEF>; chụp snapshot bảng Notifications/DeviceTokens/Schedules trước thao tác. 3) Gửi HTTP request `PUT /api/notifications/501/read` với dữ liệu: Không có body. 4) Thu thập HTTP status code, header phản hồi và parse body JSON theo cấu trúc `ApiResponse<T>` (`success`, `message`, `data`). 5) Truy vấn lại DB và kiểm tra spy SignalR/FCM/SMTP: Kiểm tra `Notifications.Find(501).IsRead == true` trong SQL. 6) Lưu bằng chứng kiểm thử đã che (mask) chuỗi JWT, device token và địa chỉ email nhạy cảm. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Chef (`UserId=2004`); Route: `PUT /api/notifications/501/read`; Seed: NotificationId=501 (`UserId=2004`, `IsRead=false`). |
| 8 | **Kết quả mong đợi** | HTTP 200 OK; JSON `{"success":true,"message":"Notification marked as read.","data":true}`; bản ghi 501 trong DB chuyển sang `IsRead=true`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationsController.MarkAsRead; NotificationApplicationService.MarkAsReadAsync. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 116. NOT-INBOX-0116 — PUT /api/notifications/{id}/read — Chef gọi lặp idempotent trên thông báo đã đọc [NOT-INBOX-0116]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 116 |
| 2 | **ID/Mã kiểm thử** | NOT-INBOX-0116 |
| 3 | **Tên kiểm thử** | PUT /api/notifications/{id}/read — Chef gọi lặp idempotent trên thông báo đã đọc [NOT-INBOX-0116] |
| 4 | **Mô tả kiểm thử** | Xác minh tính lũy đẳng (idempotent) khi `Chef` gửi lại `PUT /read` cho thông báo vốn đã `IsRead=true`. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho NotificationService (ASP.NET Core 8 TestServer/Kestrel); SQL database riêng (NotificationDbContext) được reset sạch trước mỗi case; JWT Bearer cấu hình Issuer='JamesThewApi-Test', Audience='JamesThewClient-Test', ClockSkew=00:00:00, khóa ký đối xứng >= 32 byte chỉ dùng cho QA; SignalR IHubContext<NotificationsHub>, IFirebaseMessagingTransport và IEmailDispatcher gắn spy/stub kiểm soát được; tuyệt đối không dùng credential production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp dữ liệu nền: Seed NotificationId=501 với `UserId=2004`, `IsRead=true`. 2) Thiết lập header xác thực cho request: Authorization: Bearer <JWT UserId=2004, Role=CHEF>; chụp snapshot bảng Notifications/DeviceTokens/Schedules trước thao tác. 3) Gửi HTTP request `PUT /api/notifications/501/read` với dữ liệu: Không có body. 4) Thu thập HTTP status code, header phản hồi và parse body JSON theo cấu trúc `ApiResponse<T>` (`success`, `message`, `data`). 5) Truy vấn lại DB và kiểm tra spy SignalR/FCM/SMTP: Xác nhận `IsRead` giữ nguyên `true` và không phát sinh ghi DB dư thừa. 6) Lưu bằng chứng kiểm thử đã che (mask) chuỗi JWT, device token và địa chỉ email nhạy cảm. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Chef (`UserId=2004`); Route: `PUT /api/notifications/501/read`; Seed: NotificationId=501 (`UserId=2004`, `IsRead=true`). |
| 8 | **Kết quả mong đợi** | HTTP 200 OK; `success=true`, `data=true`, `message='Notification marked as read.'`; không báo lỗi 400/409. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationApplicationService.MarkAsReadAsync (`if (!notification.IsRead)`). Thiết kế test case chi tiết; chưa chạy thực tế. |

### 117. NOT-INBOX-0117 — PUT /api/notifications/{id}/read — Admin đánh dấu thông báo chưa đọc thuộc sở hữu [NOT-INBOX-0117]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 117 |
| 2 | **ID/Mã kiểm thử** | NOT-INBOX-0117 |
| 3 | **Tên kiểm thử** | PUT /api/notifications/{id}/read — Admin đánh dấu thông báo chưa đọc thuộc sở hữu [NOT-INBOX-0117] |
| 4 | **Mô tả kiểm thử** | Xác minh `Admin` đánh dấu thành công thông báo `IsRead=false` của chính mình sang `IsRead=true`. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho NotificationService (ASP.NET Core 8 TestServer/Kestrel); SQL database riêng (NotificationDbContext) được reset sạch trước mỗi case; JWT Bearer cấu hình Issuer='JamesThewApi-Test', Audience='JamesThewClient-Test', ClockSkew=00:00:00, khóa ký đối xứng >= 32 byte chỉ dùng cho QA; SignalR IHubContext<NotificationsHub>, IFirebaseMessagingTransport và IEmailDispatcher gắn spy/stub kiểm soát được; tuyệt đối không dùng credential production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp dữ liệu nền: Seed NotificationId=501 với `UserId=9001`, `IsRead=false`. 2) Thiết lập header xác thực cho request: Authorization: Bearer <JWT UserId=9001, Role=ADMIN>; chụp snapshot bảng Notifications/DeviceTokens/Schedules trước thao tác. 3) Gửi HTTP request `PUT /api/notifications/501/read` với dữ liệu: Không có body. 4) Thu thập HTTP status code, header phản hồi và parse body JSON theo cấu trúc `ApiResponse<T>` (`success`, `message`, `data`). 5) Truy vấn lại DB và kiểm tra spy SignalR/FCM/SMTP: Kiểm tra `Notifications.Find(501).IsRead == true` trong SQL. 6) Lưu bằng chứng kiểm thử đã che (mask) chuỗi JWT, device token và địa chỉ email nhạy cảm. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin (`UserId=9001`); Route: `PUT /api/notifications/501/read`; Seed: NotificationId=501 (`UserId=9001`, `IsRead=false`). |
| 8 | **Kết quả mong đợi** | HTTP 200 OK; JSON `{"success":true,"message":"Notification marked as read.","data":true}`; bản ghi 501 trong DB chuyển sang `IsRead=true`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationsController.MarkAsRead; NotificationApplicationService.MarkAsReadAsync. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 118. NOT-INBOX-0118 — PUT /api/notifications/{id}/read — Admin gọi lặp idempotent trên thông báo đã đọc [NOT-INBOX-0118]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 118 |
| 2 | **ID/Mã kiểm thử** | NOT-INBOX-0118 |
| 3 | **Tên kiểm thử** | PUT /api/notifications/{id}/read — Admin gọi lặp idempotent trên thông báo đã đọc [NOT-INBOX-0118] |
| 4 | **Mô tả kiểm thử** | Xác minh tính lũy đẳng (idempotent) khi `Admin` gửi lại `PUT /read` cho thông báo vốn đã `IsRead=true`. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho NotificationService (ASP.NET Core 8 TestServer/Kestrel); SQL database riêng (NotificationDbContext) được reset sạch trước mỗi case; JWT Bearer cấu hình Issuer='JamesThewApi-Test', Audience='JamesThewClient-Test', ClockSkew=00:00:00, khóa ký đối xứng >= 32 byte chỉ dùng cho QA; SignalR IHubContext<NotificationsHub>, IFirebaseMessagingTransport và IEmailDispatcher gắn spy/stub kiểm soát được; tuyệt đối không dùng credential production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp dữ liệu nền: Seed NotificationId=501 với `UserId=9001`, `IsRead=true`. 2) Thiết lập header xác thực cho request: Authorization: Bearer <JWT UserId=9001, Role=ADMIN>; chụp snapshot bảng Notifications/DeviceTokens/Schedules trước thao tác. 3) Gửi HTTP request `PUT /api/notifications/501/read` với dữ liệu: Không có body. 4) Thu thập HTTP status code, header phản hồi và parse body JSON theo cấu trúc `ApiResponse<T>` (`success`, `message`, `data`). 5) Truy vấn lại DB và kiểm tra spy SignalR/FCM/SMTP: Xác nhận `IsRead` giữ nguyên `true` và không phát sinh ghi DB dư thừa. 6) Lưu bằng chứng kiểm thử đã che (mask) chuỗi JWT, device token và địa chỉ email nhạy cảm. |
| 7 | **Dữ liệu để kiểm thử** | Actor: Admin (`UserId=9001`); Route: `PUT /api/notifications/501/read`; Seed: NotificationId=501 (`UserId=9001`, `IsRead=true`). |
| 8 | **Kết quả mong đợi** | HTTP 200 OK; `success=true`, `data=true`, `message='Notification marked as read.'`; không báo lỗi 400/409. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationApplicationService.MarkAsReadAsync (`if (!notification.IsRead)`). Thiết kế test case chi tiết; chưa chạy thực tế. |

### 119. NOT-INBOX-0119 — PUT /api/notifications/{id}/read — IDOR: Member 2001 cố đánh dấu thông báo chưa đọc của Member 2002 [NOT-INBOX-0119]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 119 |
| 2 | **ID/Mã kiểm thử** | NOT-INBOX-0119 |
| 3 | **Tên kiểm thử** | PUT /api/notifications/{id}/read — IDOR: Member 2001 cố đánh dấu thông báo chưa đọc của Member 2002 [NOT-INBOX-0119] |
| 4 | **Mô tả kiểm thử** | Kiểm tra chống truy cập chéo tài khoản (IDOR) khi User 2001 (MEMBER) gọi `PUT /api/notifications/601/read` thuộc User 2002. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho NotificationService (ASP.NET Core 8 TestServer/Kestrel); SQL database riêng (NotificationDbContext) được reset sạch trước mỗi case; JWT Bearer cấu hình Issuer='JamesThewApi-Test', Audience='JamesThewClient-Test', ClockSkew=00:00:00, khóa ký đối xứng >= 32 byte chỉ dùng cho QA; SignalR IHubContext<NotificationsHub>, IFirebaseMessagingTransport và IEmailDispatcher gắn spy/stub kiểm soát được; tuyệt đối không dùng credential production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp dữ liệu nền: Seed NotificationId=601 thuộc `UserId=2002`, `IsRead=false`. 2) Thiết lập header xác thực cho request: Authorization: Bearer <JWT UserId=2001, Role=MEMBER>; chụp snapshot bảng Notifications/DeviceTokens/Schedules trước thao tác. 3) Gửi HTTP request `PUT /api/notifications/601/read` với dữ liệu: Không có body. 4) Thu thập HTTP status code, header phản hồi và parse body JSON theo cấu trúc `ApiResponse<T>` (`success`, `message`, `data`). 5) Truy vấn lại DB và kiểm tra spy SignalR/FCM/SMTP: Xác nhận bản ghi 601 của User 2002 giữ nguyên `IsRead=false`. 6) Lưu bằng chứng kiểm thử đã che (mask) chuỗi JWT, device token và địa chỉ email nhạy cảm. |
| 7 | **Dữ liệu để kiểm thử** | Caller: `UserId=2001` (MEMBER); Target: `NotificationId=601` thuộc `UserId=2002` (`IsRead=False`). |
| 8 | **Kết quả mong đợi** | HTTP 404 Not Found; JSON `ApiResponse<bool>.Fail("Notification not found.")`; không tiết lộ ID thuộc người khác; `IsRead` của User 2002 không đổi. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationsController.MarkAsRead; NotificationApplicationService.MarkAsReadAsync. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 120. NOT-INBOX-0120 — PUT /api/notifications/{id}/read — IDOR: Member 2001 cố đánh dấu thông báo đã đọc của Member 2002 [NOT-INBOX-0120]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 120 |
| 2 | **ID/Mã kiểm thử** | NOT-INBOX-0120 |
| 3 | **Tên kiểm thử** | PUT /api/notifications/{id}/read — IDOR: Member 2001 cố đánh dấu thông báo đã đọc của Member 2002 [NOT-INBOX-0120] |
| 4 | **Mô tả kiểm thử** | Kiểm tra chống truy cập chéo tài khoản (IDOR) khi User 2001 (MEMBER) gọi `PUT /api/notifications/602/read` thuộc User 2002. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho NotificationService (ASP.NET Core 8 TestServer/Kestrel); SQL database riêng (NotificationDbContext) được reset sạch trước mỗi case; JWT Bearer cấu hình Issuer='JamesThewApi-Test', Audience='JamesThewClient-Test', ClockSkew=00:00:00, khóa ký đối xứng >= 32 byte chỉ dùng cho QA; SignalR IHubContext<NotificationsHub>, IFirebaseMessagingTransport và IEmailDispatcher gắn spy/stub kiểm soát được; tuyệt đối không dùng credential production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp dữ liệu nền: Seed NotificationId=602 thuộc `UserId=2002`, `IsRead=true`. 2) Thiết lập header xác thực cho request: Authorization: Bearer <JWT UserId=2001, Role=MEMBER>; chụp snapshot bảng Notifications/DeviceTokens/Schedules trước thao tác. 3) Gửi HTTP request `PUT /api/notifications/602/read` với dữ liệu: Không có body. 4) Thu thập HTTP status code, header phản hồi và parse body JSON theo cấu trúc `ApiResponse<T>` (`success`, `message`, `data`). 5) Truy vấn lại DB và kiểm tra spy SignalR/FCM/SMTP: Xác nhận bản ghi 602 của User 2002 giữ nguyên `IsRead=true`. 6) Lưu bằng chứng kiểm thử đã che (mask) chuỗi JWT, device token và địa chỉ email nhạy cảm. |
| 7 | **Dữ liệu để kiểm thử** | Caller: `UserId=2001` (MEMBER); Target: `NotificationId=602` thuộc `UserId=2002` (`IsRead=True`). |
| 8 | **Kết quả mong đợi** | HTTP 404 Not Found; JSON `ApiResponse<bool>.Fail("Notification not found.")`; không tiết lộ ID thuộc người khác; `IsRead` của User 2002 không đổi. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationsController.MarkAsRead; NotificationApplicationService.MarkAsReadAsync. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 121. NOT-INBOX-0121 — PUT /api/notifications/{id}/read — IDOR: Member 2001 cố đánh dấu thông báo hệ thống của Admin 9001 [NOT-INBOX-0121]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 121 |
| 2 | **ID/Mã kiểm thử** | NOT-INBOX-0121 |
| 3 | **Tên kiểm thử** | PUT /api/notifications/{id}/read — IDOR: Member 2001 cố đánh dấu thông báo hệ thống của Admin 9001 [NOT-INBOX-0121] |
| 4 | **Mô tả kiểm thử** | Kiểm tra chống truy cập chéo tài khoản (IDOR) khi User 2001 (MEMBER) gọi `PUT /api/notifications/901/read` thuộc User 9001. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho NotificationService (ASP.NET Core 8 TestServer/Kestrel); SQL database riêng (NotificationDbContext) được reset sạch trước mỗi case; JWT Bearer cấu hình Issuer='JamesThewApi-Test', Audience='JamesThewClient-Test', ClockSkew=00:00:00, khóa ký đối xứng >= 32 byte chỉ dùng cho QA; SignalR IHubContext<NotificationsHub>, IFirebaseMessagingTransport và IEmailDispatcher gắn spy/stub kiểm soát được; tuyệt đối không dùng credential production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp dữ liệu nền: Seed NotificationId=901 thuộc `UserId=9001`, `IsRead=false`. 2) Thiết lập header xác thực cho request: Authorization: Bearer <JWT UserId=2001, Role=MEMBER>; chụp snapshot bảng Notifications/DeviceTokens/Schedules trước thao tác. 3) Gửi HTTP request `PUT /api/notifications/901/read` với dữ liệu: Không có body. 4) Thu thập HTTP status code, header phản hồi và parse body JSON theo cấu trúc `ApiResponse<T>` (`success`, `message`, `data`). 5) Truy vấn lại DB và kiểm tra spy SignalR/FCM/SMTP: Xác nhận bản ghi 901 của User 9001 giữ nguyên `IsRead=false`. 6) Lưu bằng chứng kiểm thử đã che (mask) chuỗi JWT, device token và địa chỉ email nhạy cảm. |
| 7 | **Dữ liệu để kiểm thử** | Caller: `UserId=2001` (MEMBER); Target: `NotificationId=901` thuộc `UserId=9001` (`IsRead=False`). |
| 8 | **Kết quả mong đợi** | HTTP 404 Not Found; JSON `ApiResponse<bool>.Fail("Notification not found.")`; không tiết lộ ID thuộc người khác; `IsRead` của User 9001 không đổi. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationsController.MarkAsRead; NotificationApplicationService.MarkAsReadAsync. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 122. NOT-INBOX-0122 — PUT /api/notifications/{id}/read — IDOR: Admin 9001 cố đánh dấu thông báo cá nhân của Member 2001 [NOT-INBOX-0122]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 122 |
| 2 | **ID/Mã kiểm thử** | NOT-INBOX-0122 |
| 3 | **Tên kiểm thử** | PUT /api/notifications/{id}/read — IDOR: Admin 9001 cố đánh dấu thông báo cá nhân của Member 2001 [NOT-INBOX-0122] |
| 4 | **Mô tả kiểm thử** | Kiểm tra chống truy cập chéo tài khoản (IDOR) khi User 9001 (ADMIN) gọi `PUT /api/notifications/501/read` thuộc User 2001. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho NotificationService (ASP.NET Core 8 TestServer/Kestrel); SQL database riêng (NotificationDbContext) được reset sạch trước mỗi case; JWT Bearer cấu hình Issuer='JamesThewApi-Test', Audience='JamesThewClient-Test', ClockSkew=00:00:00, khóa ký đối xứng >= 32 byte chỉ dùng cho QA; SignalR IHubContext<NotificationsHub>, IFirebaseMessagingTransport và IEmailDispatcher gắn spy/stub kiểm soát được; tuyệt đối không dùng credential production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp dữ liệu nền: Seed NotificationId=501 thuộc `UserId=2001`, `IsRead=false`. 2) Thiết lập header xác thực cho request: Authorization: Bearer <JWT UserId=9001, Role=ADMIN>; chụp snapshot bảng Notifications/DeviceTokens/Schedules trước thao tác. 3) Gửi HTTP request `PUT /api/notifications/501/read` với dữ liệu: Không có body. 4) Thu thập HTTP status code, header phản hồi và parse body JSON theo cấu trúc `ApiResponse<T>` (`success`, `message`, `data`). 5) Truy vấn lại DB và kiểm tra spy SignalR/FCM/SMTP: Xác nhận bản ghi 501 của User 2001 giữ nguyên `IsRead=false`. 6) Lưu bằng chứng kiểm thử đã che (mask) chuỗi JWT, device token và địa chỉ email nhạy cảm. |
| 7 | **Dữ liệu để kiểm thử** | Caller: `UserId=9001` (ADMIN); Target: `NotificationId=501` thuộc `UserId=2001` (`IsRead=False`). |
| 8 | **Kết quả mong đợi** | HTTP 404 Not Found; JSON `ApiResponse<bool>.Fail("Notification not found.")`; không tiết lộ ID thuộc người khác; `IsRead` của User 2001 không đổi. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationsController.MarkAsRead; NotificationApplicationService.MarkAsReadAsync. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 123. NOT-INBOX-0123 — PUT /api/notifications/{id}/read — IDOR: Chef 2004 cố đánh dấu thông báo của Member 2001 [NOT-INBOX-0123]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 123 |
| 2 | **ID/Mã kiểm thử** | NOT-INBOX-0123 |
| 3 | **Tên kiểm thử** | PUT /api/notifications/{id}/read — IDOR: Chef 2004 cố đánh dấu thông báo của Member 2001 [NOT-INBOX-0123] |
| 4 | **Mô tả kiểm thử** | Kiểm tra chống truy cập chéo tài khoản (IDOR) khi User 2004 (CHEF) gọi `PUT /api/notifications/501/read` thuộc User 2001. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho NotificationService (ASP.NET Core 8 TestServer/Kestrel); SQL database riêng (NotificationDbContext) được reset sạch trước mỗi case; JWT Bearer cấu hình Issuer='JamesThewApi-Test', Audience='JamesThewClient-Test', ClockSkew=00:00:00, khóa ký đối xứng >= 32 byte chỉ dùng cho QA; SignalR IHubContext<NotificationsHub>, IFirebaseMessagingTransport và IEmailDispatcher gắn spy/stub kiểm soát được; tuyệt đối không dùng credential production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp dữ liệu nền: Seed NotificationId=501 thuộc `UserId=2001`, `IsRead=false`. 2) Thiết lập header xác thực cho request: Authorization: Bearer <JWT UserId=2004, Role=CHEF>; chụp snapshot bảng Notifications/DeviceTokens/Schedules trước thao tác. 3) Gửi HTTP request `PUT /api/notifications/501/read` với dữ liệu: Không có body. 4) Thu thập HTTP status code, header phản hồi và parse body JSON theo cấu trúc `ApiResponse<T>` (`success`, `message`, `data`). 5) Truy vấn lại DB và kiểm tra spy SignalR/FCM/SMTP: Xác nhận bản ghi 501 của User 2001 giữ nguyên `IsRead=false`. 6) Lưu bằng chứng kiểm thử đã che (mask) chuỗi JWT, device token và địa chỉ email nhạy cảm. |
| 7 | **Dữ liệu để kiểm thử** | Caller: `UserId=2004` (CHEF); Target: `NotificationId=501` thuộc `UserId=2001` (`IsRead=False`). |
| 8 | **Kết quả mong đợi** | HTTP 404 Not Found; JSON `ApiResponse<bool>.Fail("Notification not found.")`; không tiết lộ ID thuộc người khác; `IsRead` của User 2001 không đổi. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationsController.MarkAsRead; NotificationApplicationService.MarkAsReadAsync. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 124. NOT-INBOX-0124 — PUT /api/notifications/{id}/read — IDOR: Member hết hạn 2003 cố đánh dấu thông báo của Member 2001 [NOT-INBOX-0124]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 124 |
| 2 | **ID/Mã kiểm thử** | NOT-INBOX-0124 |
| 3 | **Tên kiểm thử** | PUT /api/notifications/{id}/read — IDOR: Member hết hạn 2003 cố đánh dấu thông báo của Member 2001 [NOT-INBOX-0124] |
| 4 | **Mô tả kiểm thử** | Kiểm tra chống truy cập chéo tài khoản (IDOR) khi User 2003 (MEMBER) gọi `PUT /api/notifications/501/read` thuộc User 2001. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho NotificationService (ASP.NET Core 8 TestServer/Kestrel); SQL database riêng (NotificationDbContext) được reset sạch trước mỗi case; JWT Bearer cấu hình Issuer='JamesThewApi-Test', Audience='JamesThewClient-Test', ClockSkew=00:00:00, khóa ký đối xứng >= 32 byte chỉ dùng cho QA; SignalR IHubContext<NotificationsHub>, IFirebaseMessagingTransport và IEmailDispatcher gắn spy/stub kiểm soát được; tuyệt đối không dùng credential production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp dữ liệu nền: Seed NotificationId=501 thuộc `UserId=2001`, `IsRead=false`. 2) Thiết lập header xác thực cho request: Authorization: Bearer <JWT UserId=2003, Role=MEMBER>; chụp snapshot bảng Notifications/DeviceTokens/Schedules trước thao tác. 3) Gửi HTTP request `PUT /api/notifications/501/read` với dữ liệu: Không có body. 4) Thu thập HTTP status code, header phản hồi và parse body JSON theo cấu trúc `ApiResponse<T>` (`success`, `message`, `data`). 5) Truy vấn lại DB và kiểm tra spy SignalR/FCM/SMTP: Xác nhận bản ghi 501 của User 2001 giữ nguyên `IsRead=false`. 6) Lưu bằng chứng kiểm thử đã che (mask) chuỗi JWT, device token và địa chỉ email nhạy cảm. |
| 7 | **Dữ liệu để kiểm thử** | Caller: `UserId=2003` (MEMBER); Target: `NotificationId=501` thuộc `UserId=2001` (`IsRead=False`). |
| 8 | **Kết quả mong đợi** | HTTP 404 Not Found; JSON `ApiResponse<bool>.Fail("Notification not found.")`; không tiết lộ ID thuộc người khác; `IsRead` của User 2001 không đổi. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationsController.MarkAsRead; NotificationApplicationService.MarkAsReadAsync. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 125. NOT-INBOX-0125 — PUT /api/notifications/{id}/read — Chống dò tồn tại ID (Oracle check): thông báo lỗi của ID người khác giống hệt ID không tồn tại [NOT-INBOX-0125]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 125 |
| 2 | **ID/Mã kiểm thử** | NOT-INBOX-0125 |
| 3 | **Tên kiểm thử** | PUT /api/notifications/{id}/read — Chống dò tồn tại ID (Oracle check): thông báo lỗi của ID người khác giống hệt ID không tồn tại [NOT-INBOX-0125] |
| 4 | **Mô tả kiểm thử** | Kiểm tra toàn vẹn quyền sở hữu và dữ liệu của `MarkAsRead` khi: Chống dò tồn tại ID (Oracle check): thông báo lỗi của ID người khác giống hệt ID không tồn tại. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho NotificationService (ASP.NET Core 8 TestServer/Kestrel); SQL database riêng (NotificationDbContext) được reset sạch trước mỗi case; JWT Bearer cấu hình Issuer='JamesThewApi-Test', Audience='JamesThewClient-Test', ClockSkew=00:00:00, khóa ký đối xứng >= 32 byte chỉ dùng cho QA; SignalR IHubContext<NotificationsHub>, IFirebaseMessagingTransport và IEmailDispatcher gắn spy/stub kiểm soát được; tuyệt đối không dùng credential production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp dữ liệu nền: Seed NotificationId=601 cho User 2002; User 2001 gọi lần lượt `PUT /601/read` và `PUT /999999/read`. 2) Thiết lập header xác thực cho request: Authorization: Bearer <JWT UserId=2001, Role=MEMBER>; chụp snapshot bảng Notifications/DeviceTokens/Schedules trước thao tác. 3) Gửi HTTP request `PUT /api/notifications/501/read` với dữ liệu: Theo kịch bản mô tả. 4) Thu thập HTTP status code, header phản hồi và parse body JSON theo cấu trúc `ApiResponse<T>` (`success`, `message`, `data`). 5) Truy vấn lại DB và kiểm tra spy SignalR/FCM/SMTP: Đối chiếu toàn bộ cột của bản ghi mục tiêu và các bản ghi lân cận trong DB. 6) Lưu bằng chứng kiểm thử đã che (mask) chuỗi JWT, device token và địa chỉ email nhạy cảm. |
| 7 | **Dữ liệu để kiểm thử** | Route: `PUT /api/notifications/{id}/read`; Kịch bản dữ liệu: Seed NotificationId=601 cho User 2002; User 2001 gọi lần lượt `PUT /601/read` và `PUT /999999/read`. |
| 8 | **Kết quả mong đợi** | Cả hai request đều trả HTTP 404 với cùng cấu trúc JSON `{"success":false,"message":"Notification not found.","data":false}`, không cho phép phân biệt ID đã cấp hay chưa. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationsController.MarkAsRead; NotificationApplicationService.MarkAsReadAsync. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 126. NOT-INBOX-0126 — PUT /api/notifications/{id}/read — Quét tuần tự nhiều ID của người khác không làm suy giảm unread-count của nạn nhân [NOT-INBOX-0126]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 126 |
| 2 | **ID/Mã kiểm thử** | NOT-INBOX-0126 |
| 3 | **Tên kiểm thử** | PUT /api/notifications/{id}/read — Quét tuần tự nhiều ID của người khác không làm suy giảm unread-count của nạn nhân [NOT-INBOX-0126] |
| 4 | **Mô tả kiểm thử** | Kiểm tra toàn vẹn quyền sở hữu và dữ liệu của `MarkAsRead` khi: Quét tuần tự nhiều ID của người khác không làm suy giảm unread-count của nạn nhân. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho NotificationService (ASP.NET Core 8 TestServer/Kestrel); SQL database riêng (NotificationDbContext) được reset sạch trước mỗi case; JWT Bearer cấu hình Issuer='JamesThewApi-Test', Audience='JamesThewClient-Test', ClockSkew=00:00:00, khóa ký đối xứng >= 32 byte chỉ dùng cho QA; SignalR IHubContext<NotificationsHub>, IFirebaseMessagingTransport và IEmailDispatcher gắn spy/stub kiểm soát được; tuyệt đối không dùng credential production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp dữ liệu nền: Seed 3 thông báo unread (601, 602, 603) cho User 2002; User 2001 gửi PUT `/read` vào cả 3 ID. 2) Thiết lập header xác thực cho request: Authorization: Bearer <JWT UserId=2001, Role=MEMBER>; chụp snapshot bảng Notifications/DeviceTokens/Schedules trước thao tác. 3) Gửi HTTP request `PUT /api/notifications/501/read` với dữ liệu: Theo kịch bản mô tả. 4) Thu thập HTTP status code, header phản hồi và parse body JSON theo cấu trúc `ApiResponse<T>` (`success`, `message`, `data`). 5) Truy vấn lại DB và kiểm tra spy SignalR/FCM/SMTP: Đối chiếu toàn bộ cột của bản ghi mục tiêu và các bản ghi lân cận trong DB. 6) Lưu bằng chứng kiểm thử đã che (mask) chuỗi JWT, device token và địa chỉ email nhạy cảm. |
| 7 | **Dữ liệu để kiểm thử** | Route: `PUT /api/notifications/{id}/read`; Kịch bản dữ liệu: Seed 3 thông báo unread (601, 602, 603) cho User 2002; User 2001 gửi PUT `/read` vào cả 3 ID. |
| 8 | **Kết quả mong đợi** | Cả 3 lần trả HTTP 404; khi User 2002 gọi `GET /unread-count` vẫn nhận đúng `data=3`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationsController.MarkAsRead; NotificationApplicationService.MarkAsReadAsync. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 127. NOT-INBOX-0127 — PUT /api/notifications/{id}/read — Chủ sở hữu thật vẫn đánh dấu đọc bình thường ngay sau khi kẻ tấn công IDOR bị chặn 404 [NOT-INBOX-0127]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 127 |
| 2 | **ID/Mã kiểm thử** | NOT-INBOX-0127 |
| 3 | **Tên kiểm thử** | PUT /api/notifications/{id}/read — Chủ sở hữu thật vẫn đánh dấu đọc bình thường ngay sau khi kẻ tấn công IDOR bị chặn 404 [NOT-INBOX-0127] |
| 4 | **Mô tả kiểm thử** | Kiểm tra toàn vẹn quyền sở hữu và dữ liệu của `MarkAsRead` khi: Chủ sở hữu thật vẫn đánh dấu đọc bình thường ngay sau khi kẻ tấn công IDOR bị chặn 404. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho NotificationService (ASP.NET Core 8 TestServer/Kestrel); SQL database riêng (NotificationDbContext) được reset sạch trước mỗi case; JWT Bearer cấu hình Issuer='JamesThewApi-Test', Audience='JamesThewClient-Test', ClockSkew=00:00:00, khóa ký đối xứng >= 32 byte chỉ dùng cho QA; SignalR IHubContext<NotificationsHub>, IFirebaseMessagingTransport và IEmailDispatcher gắn spy/stub kiểm soát được; tuyệt đối không dùng credential production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp dữ liệu nền: Seed NotificationId=601 unread cho User 2002; User 2001 gọi PUT `/601/read` (404), ngay sau đó User 2002 gọi PUT `/601/read`. 2) Thiết lập header xác thực cho request: Authorization: Bearer <JWT UserId=2001, Role=MEMBER>; chụp snapshot bảng Notifications/DeviceTokens/Schedules trước thao tác. 3) Gửi HTTP request `PUT /api/notifications/501/read` với dữ liệu: Theo kịch bản mô tả. 4) Thu thập HTTP status code, header phản hồi và parse body JSON theo cấu trúc `ApiResponse<T>` (`success`, `message`, `data`). 5) Truy vấn lại DB và kiểm tra spy SignalR/FCM/SMTP: Đối chiếu toàn bộ cột của bản ghi mục tiêu và các bản ghi lân cận trong DB. 6) Lưu bằng chứng kiểm thử đã che (mask) chuỗi JWT, device token và địa chỉ email nhạy cảm. |
| 7 | **Dữ liệu để kiểm thử** | Route: `PUT /api/notifications/{id}/read`; Kịch bản dữ liệu: Seed NotificationId=601 unread cho User 2002; User 2001 gọi PUT `/601/read` (404), ngay sau đó User 2002 gọi PUT `/601/read`. |
| 8 | **Kết quả mong đợi** | Request của User 2001 trả 404; request tiếp theo của User 2002 trả HTTP 200 OK và `IsRead` chuyển sang `true`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationsController.MarkAsRead; NotificationApplicationService.MarkAsReadAsync. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 128. NOT-INBOX-0128 — PUT /api/notifications/{id}/read — Đánh dấu 1 thông báo ở giữa không ảnh hưởng các thông báo chưa đọc còn lại của cùng user [NOT-INBOX-0128]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 128 |
| 2 | **ID/Mã kiểm thử** | NOT-INBOX-0128 |
| 3 | **Tên kiểm thử** | PUT /api/notifications/{id}/read — Đánh dấu 1 thông báo ở giữa không ảnh hưởng các thông báo chưa đọc còn lại của cùng user [NOT-INBOX-0128] |
| 4 | **Mô tả kiểm thử** | Kiểm tra toàn vẹn quyền sở hữu và dữ liệu của `MarkAsRead` khi: Đánh dấu 1 thông báo ở giữa không ảnh hưởng các thông báo chưa đọc còn lại của cùng user. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho NotificationService (ASP.NET Core 8 TestServer/Kestrel); SQL database riêng (NotificationDbContext) được reset sạch trước mỗi case; JWT Bearer cấu hình Issuer='JamesThewApi-Test', Audience='JamesThewClient-Test', ClockSkew=00:00:00, khóa ký đối xứng >= 32 byte chỉ dùng cho QA; SignalR IHubContext<NotificationsHub>, IFirebaseMessagingTransport và IEmailDispatcher gắn spy/stub kiểm soát được; tuyệt đối không dùng credential production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp dữ liệu nền: Seed 3 thông báo unread 501, 502, 503 cho User 2001; chỉ gọi `PUT /api/notifications/502/read`. 2) Thiết lập header xác thực cho request: Authorization: Bearer <JWT UserId=2001, Role=MEMBER>; chụp snapshot bảng Notifications/DeviceTokens/Schedules trước thao tác. 3) Gửi HTTP request `PUT /api/notifications/501/read` với dữ liệu: Theo kịch bản mô tả. 4) Thu thập HTTP status code, header phản hồi và parse body JSON theo cấu trúc `ApiResponse<T>` (`success`, `message`, `data`). 5) Truy vấn lại DB và kiểm tra spy SignalR/FCM/SMTP: Đối chiếu toàn bộ cột của bản ghi mục tiêu và các bản ghi lân cận trong DB. 6) Lưu bằng chứng kiểm thử đã che (mask) chuỗi JWT, device token và địa chỉ email nhạy cảm. |
| 7 | **Dữ liệu để kiểm thử** | Route: `PUT /api/notifications/{id}/read`; Kịch bản dữ liệu: Seed 3 thông báo unread 501, 502, 503 cho User 2001; chỉ gọi `PUT /api/notifications/502/read`. |
| 8 | **Kết quả mong đợi** | HTTP 200 OK; chỉ `502.IsRead == true`, còn `501` và `503` vẫn giữ `IsRead == false` (`unread-count == 2`). |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationsController.MarkAsRead; NotificationApplicationService.MarkAsReadAsync. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 129. NOT-INBOX-0129 — PUT /api/notifications/{id}/read — Bảo toàn tính bất biến các trường nội dung và EventKey sau khi đánh dấu đã đọc [NOT-INBOX-0129]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 129 |
| 2 | **ID/Mã kiểm thử** | NOT-INBOX-0129 |
| 3 | **Tên kiểm thử** | PUT /api/notifications/{id}/read — Bảo toàn tính bất biến các trường nội dung và EventKey sau khi đánh dấu đã đọc [NOT-INBOX-0129] |
| 4 | **Mô tả kiểm thử** | Kiểm tra toàn vẹn quyền sở hữu và dữ liệu của `MarkAsRead` khi: Bảo toàn tính bất biến các trường nội dung và EventKey sau khi đánh dấu đã đọc. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho NotificationService (ASP.NET Core 8 TestServer/Kestrel); SQL database riêng (NotificationDbContext) được reset sạch trước mỗi case; JWT Bearer cấu hình Issuer='JamesThewApi-Test', Audience='JamesThewClient-Test', ClockSkew=00:00:00, khóa ký đối xứng >= 32 byte chỉ dùng cho QA; SignalR IHubContext<NotificationsHub>, IFirebaseMessagingTransport và IEmailDispatcher gắn spy/stub kiểm soát được; tuyệt đối không dùng credential production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp dữ liệu nền: Seed NotificationId=501 (`Title='Chef Tip'`, `Message='Use sea salt'`, `TargetUrl='/tips'`, `EventKey='tip.published:9:user:2001'`, `CreatedAt=T0`). 2) Thiết lập header xác thực cho request: Authorization: Bearer <JWT UserId=2001, Role=MEMBER>; chụp snapshot bảng Notifications/DeviceTokens/Schedules trước thao tác. 3) Gửi HTTP request `PUT /api/notifications/501/read` với dữ liệu: Theo kịch bản mô tả. 4) Thu thập HTTP status code, header phản hồi và parse body JSON theo cấu trúc `ApiResponse<T>` (`success`, `message`, `data`). 5) Truy vấn lại DB và kiểm tra spy SignalR/FCM/SMTP: Đối chiếu toàn bộ cột của bản ghi mục tiêu và các bản ghi lân cận trong DB. 6) Lưu bằng chứng kiểm thử đã che (mask) chuỗi JWT, device token và địa chỉ email nhạy cảm. |
| 7 | **Dữ liệu để kiểm thử** | Route: `PUT /api/notifications/{id}/read`; Kịch bản dữ liệu: Seed NotificationId=501 (`Title='Chef Tip'`, `Message='Use sea salt'`, `TargetUrl='/tips'`, `EventKey='tip.published:9:user:2001'`, `CreatedAt=T0`). |
| 8 | **Kết quả mong đợi** | HTTP 200 OK; sau khi `IsRead=true`, các cột `Title`, `Message`, `TargetUrl`, `EventKey`, `CreatedAt`, `UserId` giữ nguyên 100%. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationsController.MarkAsRead; NotificationApplicationService.MarkAsReadAsync. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 130. NOT-INBOX-0130 — PUT /api/notifications/{id}/read — Bỏ qua JSON body độc hại gửi kèm để chống đảo ngược IsRead=false hoặc chiếm quyền UserId [NOT-INBOX-0130]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 130 |
| 2 | **ID/Mã kiểm thử** | NOT-INBOX-0130 |
| 3 | **Tên kiểm thử** | PUT /api/notifications/{id}/read — Bỏ qua JSON body độc hại gửi kèm để chống đảo ngược IsRead=false hoặc chiếm quyền UserId [NOT-INBOX-0130] |
| 4 | **Mô tả kiểm thử** | Kiểm tra toàn vẹn quyền sở hữu và dữ liệu của `MarkAsRead` khi: Bỏ qua JSON body độc hại gửi kèm để chống đảo ngược IsRead=false hoặc chiếm quyền UserId. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho NotificationService (ASP.NET Core 8 TestServer/Kestrel); SQL database riêng (NotificationDbContext) được reset sạch trước mỗi case; JWT Bearer cấu hình Issuer='JamesThewApi-Test', Audience='JamesThewClient-Test', ClockSkew=00:00:00, khóa ký đối xứng >= 32 byte chỉ dùng cho QA; SignalR IHubContext<NotificationsHub>, IFirebaseMessagingTransport và IEmailDispatcher gắn spy/stub kiểm soát được; tuyệt đối không dùng credential production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp dữ liệu nền: Seed NotificationId=501 (`UserId=2001`, `IsRead=false`); gửi `PUT /api/notifications/501/read` kèm body `{"isRead":false,"userId":2002}`. 2) Thiết lập header xác thực cho request: Authorization: Bearer <JWT UserId=2001, Role=MEMBER>; chụp snapshot bảng Notifications/DeviceTokens/Schedules trước thao tác. 3) Gửi HTTP request `PUT /api/notifications/501/read` với dữ liệu: Theo kịch bản mô tả. 4) Thu thập HTTP status code, header phản hồi và parse body JSON theo cấu trúc `ApiResponse<T>` (`success`, `message`, `data`). 5) Truy vấn lại DB và kiểm tra spy SignalR/FCM/SMTP: Đối chiếu toàn bộ cột của bản ghi mục tiêu và các bản ghi lân cận trong DB. 6) Lưu bằng chứng kiểm thử đã che (mask) chuỗi JWT, device token và địa chỉ email nhạy cảm. |
| 7 | **Dữ liệu để kiểm thử** | Route: `PUT /api/notifications/{id}/read`; Kịch bản dữ liệu: Seed NotificationId=501 (`UserId=2001`, `IsRead=false`); gửi `PUT /api/notifications/501/read` kèm body `{"isRead":false,"userId":2002}`. |
| 8 | **Kết quả mong đợi** | HTTP 200 OK; endpoint không bind body, bản ghi 501 vẫn thuộc `UserId=2001` và `IsRead=true`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationsController.MarkAsRead; NotificationApplicationService.MarkAsReadAsync. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 131. NOT-INBOX-0131 — PUT /api/notifications/999999/read — Kiểm tra biên định tuyến: ID dương không tồn tại trong DB [NOT-INBOX-0131]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 131 |
| 2 | **ID/Mã kiểm thử** | NOT-INBOX-0131 |
| 3 | **Tên kiểm thử** | PUT /api/notifications/999999/read — Kiểm tra biên định tuyến: ID dương không tồn tại trong DB [NOT-INBOX-0131] |
| 4 | **Mô tả kiểm thử** | Xác minh xử lý ràng buộc route `{id:int}` và HTTP verb trên `PUT /api/notifications/999999/read` (ID dương không tồn tại trong DB). |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho NotificationService (ASP.NET Core 8 TestServer/Kestrel); SQL database riêng (NotificationDbContext) được reset sạch trước mỗi case; JWT Bearer cấu hình Issuer='JamesThewApi-Test', Audience='JamesThewClient-Test', ClockSkew=00:00:00, khóa ký đối xứng >= 32 byte chỉ dùng cho QA; SignalR IHubContext<NotificationsHub>, IFirebaseMessagingTransport và IEmailDispatcher gắn spy/stub kiểm soát được; tuyệt đối không dùng credential production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp dữ liệu nền: Seed NotificationId=501 (`UserId=2001`, `IsRead=false`). 2) Thiết lập header xác thực cho request: Authorization: Bearer <JWT UserId=2001, Role=MEMBER>; chụp snapshot bảng Notifications/DeviceTokens/Schedules trước thao tác. 3) Gửi HTTP request `PUT /api/notifications/999999/read` với dữ liệu: Không có body. 4) Thu thập HTTP status code, header phản hồi và parse body JSON theo cấu trúc `ApiResponse<T>` (`success`, `message`, `data`). 5) Truy vấn lại DB và kiểm tra spy SignalR/FCM/SMTP: Đảm bảo NotificationId=501 vẫn còn nguyên trong DB với `IsRead=false`. 6) Lưu bằng chứng kiểm thử đã che (mask) chuỗi JWT, device token và địa chỉ email nhạy cảm. |
| 7 | **Dữ liệu để kiểm thử** | Actor: UserId=2001; Request: `PUT /api/notifications/999999/read`; Seed: NotificationId=501 (`IsRead=false`). |
| 8 | **Kết quả mong đợi** | HTTP 404 Not Found kèm JSON `ApiResponse.Fail("Notification not found.")`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationsController.MarkAsRead (`[HttpPut("{id:int}/read")]`). Thiết kế test case chi tiết; chưa chạy thực tế. |

### 132. NOT-INBOX-0132 — PUT /api/notifications/0/read — Kiểm tra biên định tuyến: Biên ID = 0 [NOT-INBOX-0132]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 132 |
| 2 | **ID/Mã kiểm thử** | NOT-INBOX-0132 |
| 3 | **Tên kiểm thử** | PUT /api/notifications/0/read — Kiểm tra biên định tuyến: Biên ID = 0 [NOT-INBOX-0132] |
| 4 | **Mô tả kiểm thử** | Xác minh xử lý ràng buộc route `{id:int}` và HTTP verb trên `PUT /api/notifications/0/read` (Biên ID = 0). |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho NotificationService (ASP.NET Core 8 TestServer/Kestrel); SQL database riêng (NotificationDbContext) được reset sạch trước mỗi case; JWT Bearer cấu hình Issuer='JamesThewApi-Test', Audience='JamesThewClient-Test', ClockSkew=00:00:00, khóa ký đối xứng >= 32 byte chỉ dùng cho QA; SignalR IHubContext<NotificationsHub>, IFirebaseMessagingTransport và IEmailDispatcher gắn spy/stub kiểm soát được; tuyệt đối không dùng credential production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp dữ liệu nền: Seed NotificationId=501 (`UserId=2001`, `IsRead=false`). 2) Thiết lập header xác thực cho request: Authorization: Bearer <JWT UserId=2001, Role=MEMBER>; chụp snapshot bảng Notifications/DeviceTokens/Schedules trước thao tác. 3) Gửi HTTP request `PUT /api/notifications/0/read` với dữ liệu: Không có body. 4) Thu thập HTTP status code, header phản hồi và parse body JSON theo cấu trúc `ApiResponse<T>` (`success`, `message`, `data`). 5) Truy vấn lại DB và kiểm tra spy SignalR/FCM/SMTP: Đảm bảo NotificationId=501 vẫn còn nguyên trong DB với `IsRead=false`. 6) Lưu bằng chứng kiểm thử đã che (mask) chuỗi JWT, device token và địa chỉ email nhạy cảm. |
| 7 | **Dữ liệu để kiểm thử** | Actor: UserId=2001; Request: `PUT /api/notifications/0/read`; Seed: NotificationId=501 (`IsRead=false`). |
| 8 | **Kết quả mong đợi** | HTTP 404 Not Found kèm JSON `ApiResponse.Fail("Notification not found.")`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationsController.MarkAsRead (`[HttpPut("{id:int}/read")]`). Thiết kế test case chi tiết; chưa chạy thực tế. |

### 133. NOT-INBOX-0133 — PUT /api/notifications/-1/read — Kiểm tra biên định tuyến: Biên ID âm (-1) [NOT-INBOX-0133]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 133 |
| 2 | **ID/Mã kiểm thử** | NOT-INBOX-0133 |
| 3 | **Tên kiểm thử** | PUT /api/notifications/-1/read — Kiểm tra biên định tuyến: Biên ID âm (-1) [NOT-INBOX-0133] |
| 4 | **Mô tả kiểm thử** | Xác minh xử lý ràng buộc route `{id:int}` và HTTP verb trên `PUT /api/notifications/-1/read` (Biên ID âm (-1)). |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho NotificationService (ASP.NET Core 8 TestServer/Kestrel); SQL database riêng (NotificationDbContext) được reset sạch trước mỗi case; JWT Bearer cấu hình Issuer='JamesThewApi-Test', Audience='JamesThewClient-Test', ClockSkew=00:00:00, khóa ký đối xứng >= 32 byte chỉ dùng cho QA; SignalR IHubContext<NotificationsHub>, IFirebaseMessagingTransport và IEmailDispatcher gắn spy/stub kiểm soát được; tuyệt đối không dùng credential production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp dữ liệu nền: Seed NotificationId=501 (`UserId=2001`, `IsRead=false`). 2) Thiết lập header xác thực cho request: Authorization: Bearer <JWT UserId=2001, Role=MEMBER>; chụp snapshot bảng Notifications/DeviceTokens/Schedules trước thao tác. 3) Gửi HTTP request `PUT /api/notifications/-1/read` với dữ liệu: Không có body. 4) Thu thập HTTP status code, header phản hồi và parse body JSON theo cấu trúc `ApiResponse<T>` (`success`, `message`, `data`). 5) Truy vấn lại DB và kiểm tra spy SignalR/FCM/SMTP: Đảm bảo NotificationId=501 vẫn còn nguyên trong DB với `IsRead=false`. 6) Lưu bằng chứng kiểm thử đã che (mask) chuỗi JWT, device token và địa chỉ email nhạy cảm. |
| 7 | **Dữ liệu để kiểm thử** | Actor: UserId=2001; Request: `PUT /api/notifications/-1/read`; Seed: NotificationId=501 (`IsRead=false`). |
| 8 | **Kết quả mong đợi** | HTTP 404 Not Found kèm JSON `ApiResponse.Fail("Notification not found.")`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationsController.MarkAsRead (`[HttpPut("{id:int}/read")]`). Thiết kế test case chi tiết; chưa chạy thực tế. |

### 134. NOT-INBOX-0134 — PUT /api/notifications/-2147483648/read — Kiểm tra biên định tuyến: Biên int.MinValue (-2147483648) [NOT-INBOX-0134]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 134 |
| 2 | **ID/Mã kiểm thử** | NOT-INBOX-0134 |
| 3 | **Tên kiểm thử** | PUT /api/notifications/-2147483648/read — Kiểm tra biên định tuyến: Biên int.MinValue (-2147483648) [NOT-INBOX-0134] |
| 4 | **Mô tả kiểm thử** | Xác minh xử lý ràng buộc route `{id:int}` và HTTP verb trên `PUT /api/notifications/-2147483648/read` (Biên int.MinValue (-2147483648)). |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho NotificationService (ASP.NET Core 8 TestServer/Kestrel); SQL database riêng (NotificationDbContext) được reset sạch trước mỗi case; JWT Bearer cấu hình Issuer='JamesThewApi-Test', Audience='JamesThewClient-Test', ClockSkew=00:00:00, khóa ký đối xứng >= 32 byte chỉ dùng cho QA; SignalR IHubContext<NotificationsHub>, IFirebaseMessagingTransport và IEmailDispatcher gắn spy/stub kiểm soát được; tuyệt đối không dùng credential production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp dữ liệu nền: Seed NotificationId=501 (`UserId=2001`, `IsRead=false`). 2) Thiết lập header xác thực cho request: Authorization: Bearer <JWT UserId=2001, Role=MEMBER>; chụp snapshot bảng Notifications/DeviceTokens/Schedules trước thao tác. 3) Gửi HTTP request `PUT /api/notifications/-2147483648/read` với dữ liệu: Không có body. 4) Thu thập HTTP status code, header phản hồi và parse body JSON theo cấu trúc `ApiResponse<T>` (`success`, `message`, `data`). 5) Truy vấn lại DB và kiểm tra spy SignalR/FCM/SMTP: Đảm bảo NotificationId=501 vẫn còn nguyên trong DB với `IsRead=false`. 6) Lưu bằng chứng kiểm thử đã che (mask) chuỗi JWT, device token và địa chỉ email nhạy cảm. |
| 7 | **Dữ liệu để kiểm thử** | Actor: UserId=2001; Request: `PUT /api/notifications/-2147483648/read`; Seed: NotificationId=501 (`IsRead=false`). |
| 8 | **Kết quả mong đợi** | HTTP 404 Not Found; không lỗi tràn số nguyên. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationsController.MarkAsRead (`[HttpPut("{id:int}/read")]`). Thiết kế test case chi tiết; chưa chạy thực tế. |

### 135. NOT-INBOX-0135 — PUT /api/notifications/2147483647/read — Kiểm tra biên định tuyến: Biên int.MaxValue (2147483647) chưa có bản ghi [NOT-INBOX-0135]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 135 |
| 2 | **ID/Mã kiểm thử** | NOT-INBOX-0135 |
| 3 | **Tên kiểm thử** | PUT /api/notifications/2147483647/read — Kiểm tra biên định tuyến: Biên int.MaxValue (2147483647) chưa có bản ghi [NOT-INBOX-0135] |
| 4 | **Mô tả kiểm thử** | Xác minh xử lý ràng buộc route `{id:int}` và HTTP verb trên `PUT /api/notifications/2147483647/read` (Biên int.MaxValue (2147483647) chưa có bản ghi). |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho NotificationService (ASP.NET Core 8 TestServer/Kestrel); SQL database riêng (NotificationDbContext) được reset sạch trước mỗi case; JWT Bearer cấu hình Issuer='JamesThewApi-Test', Audience='JamesThewClient-Test', ClockSkew=00:00:00, khóa ký đối xứng >= 32 byte chỉ dùng cho QA; SignalR IHubContext<NotificationsHub>, IFirebaseMessagingTransport và IEmailDispatcher gắn spy/stub kiểm soát được; tuyệt đối không dùng credential production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp dữ liệu nền: Seed NotificationId=501 (`UserId=2001`, `IsRead=false`). 2) Thiết lập header xác thực cho request: Authorization: Bearer <JWT UserId=2001, Role=MEMBER>; chụp snapshot bảng Notifications/DeviceTokens/Schedules trước thao tác. 3) Gửi HTTP request `PUT /api/notifications/2147483647/read` với dữ liệu: Không có body. 4) Thu thập HTTP status code, header phản hồi và parse body JSON theo cấu trúc `ApiResponse<T>` (`success`, `message`, `data`). 5) Truy vấn lại DB và kiểm tra spy SignalR/FCM/SMTP: Đảm bảo NotificationId=501 vẫn còn nguyên trong DB với `IsRead=false`. 6) Lưu bằng chứng kiểm thử đã che (mask) chuỗi JWT, device token và địa chỉ email nhạy cảm. |
| 7 | **Dữ liệu để kiểm thử** | Actor: UserId=2001; Request: `PUT /api/notifications/2147483647/read`; Seed: NotificationId=501 (`IsRead=false`). |
| 8 | **Kết quả mong đợi** | HTTP 404 Not Found; xử lý an toàn. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationsController.MarkAsRead (`[HttpPut("{id:int}/read")]`). Thiết kế test case chi tiết; chưa chạy thực tế. |

### 136. NOT-INBOX-0136 — PUT /api/notifications/abc/read — Kiểm tra biên định tuyến: ID chuỗi chữ không khớp ràng buộc route {id:int} [NOT-INBOX-0136]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 136 |
| 2 | **ID/Mã kiểm thử** | NOT-INBOX-0136 |
| 3 | **Tên kiểm thử** | PUT /api/notifications/abc/read — Kiểm tra biên định tuyến: ID chuỗi chữ không khớp ràng buộc route {id:int} [NOT-INBOX-0136] |
| 4 | **Mô tả kiểm thử** | Xác minh xử lý ràng buộc route `{id:int}` và HTTP verb trên `PUT /api/notifications/abc/read` (ID chuỗi chữ không khớp ràng buộc route {id:int}). |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho NotificationService (ASP.NET Core 8 TestServer/Kestrel); SQL database riêng (NotificationDbContext) được reset sạch trước mỗi case; JWT Bearer cấu hình Issuer='JamesThewApi-Test', Audience='JamesThewClient-Test', ClockSkew=00:00:00, khóa ký đối xứng >= 32 byte chỉ dùng cho QA; SignalR IHubContext<NotificationsHub>, IFirebaseMessagingTransport và IEmailDispatcher gắn spy/stub kiểm soát được; tuyệt đối không dùng credential production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp dữ liệu nền: Seed NotificationId=501 (`UserId=2001`, `IsRead=false`). 2) Thiết lập header xác thực cho request: Authorization: Bearer <JWT UserId=2001, Role=MEMBER>; chụp snapshot bảng Notifications/DeviceTokens/Schedules trước thao tác. 3) Gửi HTTP request `PUT /api/notifications/abc/read` với dữ liệu: Không có body. 4) Thu thập HTTP status code, header phản hồi và parse body JSON theo cấu trúc `ApiResponse<T>` (`success`, `message`, `data`). 5) Truy vấn lại DB và kiểm tra spy SignalR/FCM/SMTP: Đảm bảo NotificationId=501 vẫn còn nguyên trong DB với `IsRead=false`. 6) Lưu bằng chứng kiểm thử đã che (mask) chuỗi JWT, device token và địa chỉ email nhạy cảm. |
| 7 | **Dữ liệu để kiểm thử** | Actor: UserId=2001; Request: `PUT /api/notifications/abc/read`; Seed: NotificationId=501 (`IsRead=false`). |
| 8 | **Kết quả mong đợi** | HTTP 404 Not Found do route constraint `{id:int}` từ chối khớp trước khi vào action. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationsController.MarkAsRead (`[HttpPut("{id:int}/read")]`). Thiết kế test case chi tiết; chưa chạy thực tế. |

### 137. NOT-INBOX-0137 — PUT /api/notifications/12.5/read — Kiểm tra biên định tuyến: ID số thực thập phân không khớp {id:int} [NOT-INBOX-0137]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 137 |
| 2 | **ID/Mã kiểm thử** | NOT-INBOX-0137 |
| 3 | **Tên kiểm thử** | PUT /api/notifications/12.5/read — Kiểm tra biên định tuyến: ID số thực thập phân không khớp {id:int} [NOT-INBOX-0137] |
| 4 | **Mô tả kiểm thử** | Xác minh xử lý ràng buộc route `{id:int}` và HTTP verb trên `PUT /api/notifications/12.5/read` (ID số thực thập phân không khớp {id:int}). |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho NotificationService (ASP.NET Core 8 TestServer/Kestrel); SQL database riêng (NotificationDbContext) được reset sạch trước mỗi case; JWT Bearer cấu hình Issuer='JamesThewApi-Test', Audience='JamesThewClient-Test', ClockSkew=00:00:00, khóa ký đối xứng >= 32 byte chỉ dùng cho QA; SignalR IHubContext<NotificationsHub>, IFirebaseMessagingTransport và IEmailDispatcher gắn spy/stub kiểm soát được; tuyệt đối không dùng credential production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp dữ liệu nền: Seed NotificationId=501 (`UserId=2001`, `IsRead=false`). 2) Thiết lập header xác thực cho request: Authorization: Bearer <JWT UserId=2001, Role=MEMBER>; chụp snapshot bảng Notifications/DeviceTokens/Schedules trước thao tác. 3) Gửi HTTP request `PUT /api/notifications/12.5/read` với dữ liệu: Không có body. 4) Thu thập HTTP status code, header phản hồi và parse body JSON theo cấu trúc `ApiResponse<T>` (`success`, `message`, `data`). 5) Truy vấn lại DB và kiểm tra spy SignalR/FCM/SMTP: Đảm bảo NotificationId=501 vẫn còn nguyên trong DB với `IsRead=false`. 6) Lưu bằng chứng kiểm thử đã che (mask) chuỗi JWT, device token và địa chỉ email nhạy cảm. |
| 7 | **Dữ liệu để kiểm thử** | Actor: UserId=2001; Request: `PUT /api/notifications/12.5/read`; Seed: NotificationId=501 (`IsRead=false`). |
| 8 | **Kết quả mong đợi** | HTTP 404 Not Found từ bộ định tuyến ASP.NET Core. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationsController.MarkAsRead (`[HttpPut("{id:int}/read")]`). Thiết kế test case chi tiết; chưa chạy thực tế. |

### 138. NOT-INBOX-0138 — PUT /api/notifications/999999999999999/read — Kiểm tra biên định tuyến: ID vượt giới hạn Int32 (tràn sang Int64) [NOT-INBOX-0138]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 138 |
| 2 | **ID/Mã kiểm thử** | NOT-INBOX-0138 |
| 3 | **Tên kiểm thử** | PUT /api/notifications/999999999999999/read — Kiểm tra biên định tuyến: ID vượt giới hạn Int32 (tràn sang Int64) [NOT-INBOX-0138] |
| 4 | **Mô tả kiểm thử** | Xác minh xử lý ràng buộc route `{id:int}` và HTTP verb trên `PUT /api/notifications/999999999999999/read` (ID vượt giới hạn Int32 (tràn sang Int64)). |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho NotificationService (ASP.NET Core 8 TestServer/Kestrel); SQL database riêng (NotificationDbContext) được reset sạch trước mỗi case; JWT Bearer cấu hình Issuer='JamesThewApi-Test', Audience='JamesThewClient-Test', ClockSkew=00:00:00, khóa ký đối xứng >= 32 byte chỉ dùng cho QA; SignalR IHubContext<NotificationsHub>, IFirebaseMessagingTransport và IEmailDispatcher gắn spy/stub kiểm soát được; tuyệt đối không dùng credential production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp dữ liệu nền: Seed NotificationId=501 (`UserId=2001`, `IsRead=false`). 2) Thiết lập header xác thực cho request: Authorization: Bearer <JWT UserId=2001, Role=MEMBER>; chụp snapshot bảng Notifications/DeviceTokens/Schedules trước thao tác. 3) Gửi HTTP request `PUT /api/notifications/999999999999999/read` với dữ liệu: Không có body. 4) Thu thập HTTP status code, header phản hồi và parse body JSON theo cấu trúc `ApiResponse<T>` (`success`, `message`, `data`). 5) Truy vấn lại DB và kiểm tra spy SignalR/FCM/SMTP: Đảm bảo NotificationId=501 vẫn còn nguyên trong DB với `IsRead=false`. 6) Lưu bằng chứng kiểm thử đã che (mask) chuỗi JWT, device token và địa chỉ email nhạy cảm. |
| 7 | **Dữ liệu để kiểm thử** | Actor: UserId=2001; Request: `PUT /api/notifications/999999999999999/read`; Seed: NotificationId=501 (`IsRead=false`). |
| 8 | **Kết quả mong đợi** | HTTP 404 Not Found do `{id:int}` không khớp giá trị vượt Int32; không gây lỗi 500. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationsController.MarkAsRead (`[HttpPut("{id:int}/read")]`). Thiết kế test case chi tiết; chưa chạy thực tế. |

### 139. NOT-INBOX-0139 — PUT /api/notifications/501a/read — Kiểm tra biên định tuyến: ID pha ký tự chữ ở cuối (`501a`) [NOT-INBOX-0139]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 139 |
| 2 | **ID/Mã kiểm thử** | NOT-INBOX-0139 |
| 3 | **Tên kiểm thử** | PUT /api/notifications/501a/read — Kiểm tra biên định tuyến: ID pha ký tự chữ ở cuối (`501a`) [NOT-INBOX-0139] |
| 4 | **Mô tả kiểm thử** | Xác minh xử lý ràng buộc route `{id:int}` và HTTP verb trên `PUT /api/notifications/501a/read` (ID pha ký tự chữ ở cuối (`501a`)). |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho NotificationService (ASP.NET Core 8 TestServer/Kestrel); SQL database riêng (NotificationDbContext) được reset sạch trước mỗi case; JWT Bearer cấu hình Issuer='JamesThewApi-Test', Audience='JamesThewClient-Test', ClockSkew=00:00:00, khóa ký đối xứng >= 32 byte chỉ dùng cho QA; SignalR IHubContext<NotificationsHub>, IFirebaseMessagingTransport và IEmailDispatcher gắn spy/stub kiểm soát được; tuyệt đối không dùng credential production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp dữ liệu nền: Seed NotificationId=501 (`UserId=2001`, `IsRead=false`). 2) Thiết lập header xác thực cho request: Authorization: Bearer <JWT UserId=2001, Role=MEMBER>; chụp snapshot bảng Notifications/DeviceTokens/Schedules trước thao tác. 3) Gửi HTTP request `PUT /api/notifications/501a/read` với dữ liệu: Không có body. 4) Thu thập HTTP status code, header phản hồi và parse body JSON theo cấu trúc `ApiResponse<T>` (`success`, `message`, `data`). 5) Truy vấn lại DB và kiểm tra spy SignalR/FCM/SMTP: Đảm bảo NotificationId=501 vẫn còn nguyên trong DB với `IsRead=false`. 6) Lưu bằng chứng kiểm thử đã che (mask) chuỗi JWT, device token và địa chỉ email nhạy cảm. |
| 7 | **Dữ liệu để kiểm thử** | Actor: UserId=2001; Request: `PUT /api/notifications/501a/read`; Seed: NotificationId=501 (`IsRead=false`). |
| 8 | **Kết quả mong đợi** | HTTP 404 Not Found; bản ghi 501 thật không bị đánh dấu nhầm. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationsController.MarkAsRead (`[HttpPut("{id:int}/read")]`). Thiết kế test case chi tiết; chưa chạy thực tế. |

### 140. NOT-INBOX-0140 — POST /api/notifications/501/read — Kiểm tra biên định tuyến: Sai HTTP method: dùng POST thay vì PUT [NOT-INBOX-0140]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 140 |
| 2 | **ID/Mã kiểm thử** | NOT-INBOX-0140 |
| 3 | **Tên kiểm thử** | POST /api/notifications/501/read — Kiểm tra biên định tuyến: Sai HTTP method: dùng POST thay vì PUT [NOT-INBOX-0140] |
| 4 | **Mô tả kiểm thử** | Xác minh xử lý ràng buộc route `{id:int}` và HTTP verb trên `POST /api/notifications/501/read` (Sai HTTP method: dùng POST thay vì PUT). |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho NotificationService (ASP.NET Core 8 TestServer/Kestrel); SQL database riêng (NotificationDbContext) được reset sạch trước mỗi case; JWT Bearer cấu hình Issuer='JamesThewApi-Test', Audience='JamesThewClient-Test', ClockSkew=00:00:00, khóa ký đối xứng >= 32 byte chỉ dùng cho QA; SignalR IHubContext<NotificationsHub>, IFirebaseMessagingTransport và IEmailDispatcher gắn spy/stub kiểm soát được; tuyệt đối không dùng credential production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp dữ liệu nền: Seed NotificationId=501 (`UserId=2001`, `IsRead=false`). 2) Thiết lập header xác thực cho request: Authorization: Bearer <JWT UserId=2001, Role=MEMBER>; chụp snapshot bảng Notifications/DeviceTokens/Schedules trước thao tác. 3) Gửi HTTP request `POST /api/notifications/501/read` với dữ liệu: Không có body. 4) Thu thập HTTP status code, header phản hồi và parse body JSON theo cấu trúc `ApiResponse<T>` (`success`, `message`, `data`). 5) Truy vấn lại DB và kiểm tra spy SignalR/FCM/SMTP: Đảm bảo NotificationId=501 vẫn còn nguyên trong DB với `IsRead=false`. 6) Lưu bằng chứng kiểm thử đã che (mask) chuỗi JWT, device token và địa chỉ email nhạy cảm. |
| 7 | **Dữ liệu để kiểm thử** | Actor: UserId=2001; Request: `POST /api/notifications/501/read`; Seed: NotificationId=501 (`IsRead=false`). |
| 8 | **Kết quả mong đợi** | HTTP 405 Method Not Allowed; `501.IsRead` vẫn giữ `false`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationsController.MarkAsRead (`[HttpPut("{id:int}/read")]`). Thiết kế test case chi tiết; chưa chạy thực tế. |

### 141. NOT-INBOX-0141 — GET /api/notifications/501/read — Kiểm tra biên định tuyến: Sai HTTP method: dùng GET thay vì PUT [NOT-INBOX-0141]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 141 |
| 2 | **ID/Mã kiểm thử** | NOT-INBOX-0141 |
| 3 | **Tên kiểm thử** | GET /api/notifications/501/read — Kiểm tra biên định tuyến: Sai HTTP method: dùng GET thay vì PUT [NOT-INBOX-0141] |
| 4 | **Mô tả kiểm thử** | Xác minh xử lý ràng buộc route `{id:int}` và HTTP verb trên `GET /api/notifications/501/read` (Sai HTTP method: dùng GET thay vì PUT). |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho NotificationService (ASP.NET Core 8 TestServer/Kestrel); SQL database riêng (NotificationDbContext) được reset sạch trước mỗi case; JWT Bearer cấu hình Issuer='JamesThewApi-Test', Audience='JamesThewClient-Test', ClockSkew=00:00:00, khóa ký đối xứng >= 32 byte chỉ dùng cho QA; SignalR IHubContext<NotificationsHub>, IFirebaseMessagingTransport và IEmailDispatcher gắn spy/stub kiểm soát được; tuyệt đối không dùng credential production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp dữ liệu nền: Seed NotificationId=501 (`UserId=2001`, `IsRead=false`). 2) Thiết lập header xác thực cho request: Authorization: Bearer <JWT UserId=2001, Role=MEMBER>; chụp snapshot bảng Notifications/DeviceTokens/Schedules trước thao tác. 3) Gửi HTTP request `GET /api/notifications/501/read` với dữ liệu: Không có body. 4) Thu thập HTTP status code, header phản hồi và parse body JSON theo cấu trúc `ApiResponse<T>` (`success`, `message`, `data`). 5) Truy vấn lại DB và kiểm tra spy SignalR/FCM/SMTP: Đảm bảo NotificationId=501 vẫn còn nguyên trong DB với `IsRead=false`. 6) Lưu bằng chứng kiểm thử đã che (mask) chuỗi JWT, device token và địa chỉ email nhạy cảm. |
| 7 | **Dữ liệu để kiểm thử** | Actor: UserId=2001; Request: `GET /api/notifications/501/read`; Seed: NotificationId=501 (`IsRead=false`). |
| 8 | **Kết quả mong đợi** | HTTP 405 Method Not Allowed; dữ liệu không đổi. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationsController.MarkAsRead (`[HttpPut("{id:int}/read")]`). Thiết kế test case chi tiết; chưa chạy thực tế. |

### 142. NOT-INBOX-0142 — DELETE /api/notifications/501/read — Kiểm tra biên định tuyến: Sai HTTP method: dùng DELETE thay vì PUT [NOT-INBOX-0142]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 142 |
| 2 | **ID/Mã kiểm thử** | NOT-INBOX-0142 |
| 3 | **Tên kiểm thử** | DELETE /api/notifications/501/read — Kiểm tra biên định tuyến: Sai HTTP method: dùng DELETE thay vì PUT [NOT-INBOX-0142] |
| 4 | **Mô tả kiểm thử** | Xác minh xử lý ràng buộc route `{id:int}` và HTTP verb trên `DELETE /api/notifications/501/read` (Sai HTTP method: dùng DELETE thay vì PUT). |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho NotificationService (ASP.NET Core 8 TestServer/Kestrel); SQL database riêng (NotificationDbContext) được reset sạch trước mỗi case; JWT Bearer cấu hình Issuer='JamesThewApi-Test', Audience='JamesThewClient-Test', ClockSkew=00:00:00, khóa ký đối xứng >= 32 byte chỉ dùng cho QA; SignalR IHubContext<NotificationsHub>, IFirebaseMessagingTransport và IEmailDispatcher gắn spy/stub kiểm soát được; tuyệt đối không dùng credential production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp dữ liệu nền: Seed NotificationId=501 (`UserId=2001`, `IsRead=false`). 2) Thiết lập header xác thực cho request: Authorization: Bearer <JWT UserId=2001, Role=MEMBER>; chụp snapshot bảng Notifications/DeviceTokens/Schedules trước thao tác. 3) Gửi HTTP request `DELETE /api/notifications/501/read` với dữ liệu: Không có body. 4) Thu thập HTTP status code, header phản hồi và parse body JSON theo cấu trúc `ApiResponse<T>` (`success`, `message`, `data`). 5) Truy vấn lại DB và kiểm tra spy SignalR/FCM/SMTP: Đảm bảo NotificationId=501 vẫn còn nguyên trong DB với `IsRead=false`. 6) Lưu bằng chứng kiểm thử đã che (mask) chuỗi JWT, device token và địa chỉ email nhạy cảm. |
| 7 | **Dữ liệu để kiểm thử** | Actor: UserId=2001; Request: `DELETE /api/notifications/501/read`; Seed: NotificationId=501 (`IsRead=false`). |
| 8 | **Kết quả mong đợi** | HTTP 405 Method Not Allowed; bản ghi 501 không bị xóa hay đổi trạng thái. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationsController.MarkAsRead (`[HttpPut("{id:int}/read")]`). Thiết kế test case chi tiết; chưa chạy thực tế. |

### 143. NOT-INBOX-0143 — PUT /api/notifications/{id}/read — Hai request PUT /501/read gửi đồng thời cho cùng 1 thông báo chưa đọc [NOT-INBOX-0143]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 143 |
| 2 | **ID/Mã kiểm thử** | NOT-INBOX-0143 |
| 3 | **Tên kiểm thử** | PUT /api/notifications/{id}/read — Hai request PUT /501/read gửi đồng thời cho cùng 1 thông báo chưa đọc [NOT-INBOX-0143] |
| 4 | **Mô tả kiểm thử** | Kiểm tra tương tác đồng thời và bảo toàn khóa nghiệp vụ `EventKey` khi đánh dấu đã đọc: Hai request PUT /501/read gửi đồng thời cho cùng 1 thông báo chưa đọc. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho NotificationService (ASP.NET Core 8 TestServer/Kestrel); SQL database riêng (NotificationDbContext) được reset sạch trước mỗi case; JWT Bearer cấu hình Issuer='JamesThewApi-Test', Audience='JamesThewClient-Test', ClockSkew=00:00:00, khóa ký đối xứng >= 32 byte chỉ dùng cho QA; SignalR IHubContext<NotificationsHub>, IFirebaseMessagingTransport và IEmailDispatcher gắn spy/stub kiểm soát được; tuyệt đối không dùng credential production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp dữ liệu nền: Gửi song song 2 request `PUT /api/notifications/501/read` của User 2001 trên bản ghi 501 (`IsRead=false`). 2) Thiết lập header xác thực cho request: Authorization: Bearer <JWT UserId=2001, Role=MEMBER>; chụp snapshot bảng Notifications/DeviceTokens/Schedules trước thao tác. 3) Gửi HTTP request `PUT /api/notifications/501/read` với dữ liệu: Không có body. 4) Thu thập HTTP status code, header phản hồi và parse body JSON theo cấu trúc `ApiResponse<T>` (`success`, `message`, `data`). 5) Truy vấn lại DB và kiểm tra spy SignalR/FCM/SMTP: Xác minh trạng thái `IsRead`, cột `EventKey` và hành vi dedupe của thành phần liên quan. 6) Lưu bằng chứng kiểm thử đã che (mask) chuỗi JWT, device token và địa chỉ email nhạy cảm. |
| 7 | **Dữ liệu để kiểm thử** | Actor: UserId=2001; Route: `PUT /api/notifications/501/read`; Kịch bản: Gửi song song 2 request `PUT /api/notifications/501/read` của User 2001 trên bản ghi 501 (`IsRead=false`). |
| 8 | **Kết quả mong đợi** | Cả hai request trả HTTP 200 OK ( không phát sinh lỗi 500); bản ghi 501 kết thúc ở `IsRead=true` và `unread-count` chỉ giảm đúng 1. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationApplicationService.MarkAsReadAsync; DispatchScheduleAsync; SubscriptionReminderWorker. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 144. NOT-INBOX-0144 — PUT /api/notifications/{id}/read — Burst 5 request PUT /501/read đồng thời từ nhiều tab trình duyệt [NOT-INBOX-0144]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 144 |
| 2 | **ID/Mã kiểm thử** | NOT-INBOX-0144 |
| 3 | **Tên kiểm thử** | PUT /api/notifications/{id}/read — Burst 5 request PUT /501/read đồng thời từ nhiều tab trình duyệt [NOT-INBOX-0144] |
| 4 | **Mô tả kiểm thử** | Kiểm tra tương tác đồng thời và bảo toàn khóa nghiệp vụ `EventKey` khi đánh dấu đã đọc: Burst 5 request PUT /501/read đồng thời từ nhiều tab trình duyệt. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho NotificationService (ASP.NET Core 8 TestServer/Kestrel); SQL database riêng (NotificationDbContext) được reset sạch trước mỗi case; JWT Bearer cấu hình Issuer='JamesThewApi-Test', Audience='JamesThewClient-Test', ClockSkew=00:00:00, khóa ký đối xứng >= 32 byte chỉ dùng cho QA; SignalR IHubContext<NotificationsHub>, IFirebaseMessagingTransport và IEmailDispatcher gắn spy/stub kiểm soát được; tuyệt đối không dùng credential production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp dữ liệu nền: Bắn đồng thời 5 request `PUT /api/notifications/501/read` cùng JWT User 2001. 2) Thiết lập header xác thực cho request: Authorization: Bearer <JWT UserId=2001, Role=MEMBER>; chụp snapshot bảng Notifications/DeviceTokens/Schedules trước thao tác. 3) Gửi HTTP request `PUT /api/notifications/501/read` với dữ liệu: Không có body. 4) Thu thập HTTP status code, header phản hồi và parse body JSON theo cấu trúc `ApiResponse<T>` (`success`, `message`, `data`). 5) Truy vấn lại DB và kiểm tra spy SignalR/FCM/SMTP: Xác minh trạng thái `IsRead`, cột `EventKey` và hành vi dedupe của thành phần liên quan. 6) Lưu bằng chứng kiểm thử đã che (mask) chuỗi JWT, device token và địa chỉ email nhạy cảm. |
| 7 | **Dữ liệu để kiểm thử** | Actor: UserId=2001; Route: `PUT /api/notifications/501/read`; Kịch bản: Bắn đồng thời 5 request `PUT /api/notifications/501/read` cùng JWT User 2001. |
| 8 | **Kết quả mong đợi** | Tất cả 5 kết nối nhận HTTP 200 OK ổn định; trạng thái cuối cùng nhất quán `IsRead=true`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationApplicationService.MarkAsReadAsync; DispatchScheduleAsync; SubscriptionReminderWorker. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 145. NOT-INBOX-0145 — PUT /api/notifications/{id}/read — Gửi đồng thời PUT /501/read và GET /summary [NOT-INBOX-0145]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 145 |
| 2 | **ID/Mã kiểm thử** | NOT-INBOX-0145 |
| 3 | **Tên kiểm thử** | PUT /api/notifications/{id}/read — Gửi đồng thời PUT /501/read và GET /summary [NOT-INBOX-0145] |
| 4 | **Mô tả kiểm thử** | Kiểm tra tương tác đồng thời và bảo toàn khóa nghiệp vụ `EventKey` khi đánh dấu đã đọc: Gửi đồng thời PUT /501/read và GET /summary. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho NotificationService (ASP.NET Core 8 TestServer/Kestrel); SQL database riêng (NotificationDbContext) được reset sạch trước mỗi case; JWT Bearer cấu hình Issuer='JamesThewApi-Test', Audience='JamesThewClient-Test', ClockSkew=00:00:00, khóa ký đối xứng >= 32 byte chỉ dùng cho QA; SignalR IHubContext<NotificationsHub>, IFirebaseMessagingTransport và IEmailDispatcher gắn spy/stub kiểm soát được; tuyệt đối không dùng credential production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp dữ liệu nền: Seed 3 unread (501, 502, 503); thực thi đồng thời `PUT /501/read` và `GET /summary`, sau đó gọi lại `GET /summary`. 2) Thiết lập header xác thực cho request: Authorization: Bearer <JWT UserId=2001, Role=MEMBER>; chụp snapshot bảng Notifications/DeviceTokens/Schedules trước thao tác. 3) Gửi HTTP request `PUT /api/notifications/501/read` với dữ liệu: Không có body. 4) Thu thập HTTP status code, header phản hồi và parse body JSON theo cấu trúc `ApiResponse<T>` (`success`, `message`, `data`). 5) Truy vấn lại DB và kiểm tra spy SignalR/FCM/SMTP: Xác minh trạng thái `IsRead`, cột `EventKey` và hành vi dedupe của thành phần liên quan. 6) Lưu bằng chứng kiểm thử đã che (mask) chuỗi JWT, device token và địa chỉ email nhạy cảm. |
| 7 | **Dữ liệu để kiểm thử** | Actor: UserId=2001; Route: `PUT /api/notifications/501/read`; Kịch bản: Seed 3 unread (501, 502, 503); thực thi đồng thời `PUT /501/read` và `GET /summary`, sau đó gọi lại `GET /summary`. |
| 8 | **Kết quả mong đợi** | Không xảy ra lỗi đọc bẩn hay exception; lần gọi `GET /summary` kế tiếp hội tụ chính xác ở `unreadCount=2`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationApplicationService.MarkAsReadAsync; DispatchScheduleAsync; SubscriptionReminderWorker. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 146. NOT-INBOX-0146 — PUT /api/notifications/{id}/read — Gửi đồng thời PUT /501/read và PUT /read-all trên cùng tài khoản [NOT-INBOX-0146]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 146 |
| 2 | **ID/Mã kiểm thử** | NOT-INBOX-0146 |
| 3 | **Tên kiểm thử** | PUT /api/notifications/{id}/read — Gửi đồng thời PUT /501/read và PUT /read-all trên cùng tài khoản [NOT-INBOX-0146] |
| 4 | **Mô tả kiểm thử** | Kiểm tra tương tác đồng thời và bảo toàn khóa nghiệp vụ `EventKey` khi đánh dấu đã đọc: Gửi đồng thời PUT /501/read và PUT /read-all trên cùng tài khoản. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho NotificationService (ASP.NET Core 8 TestServer/Kestrel); SQL database riêng (NotificationDbContext) được reset sạch trước mỗi case; JWT Bearer cấu hình Issuer='JamesThewApi-Test', Audience='JamesThewClient-Test', ClockSkew=00:00:00, khóa ký đối xứng >= 32 byte chỉ dùng cho QA; SignalR IHubContext<NotificationsHub>, IFirebaseMessagingTransport và IEmailDispatcher gắn spy/stub kiểm soát được; tuyệt đối không dùng credential production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp dữ liệu nền: Seed 4 unread cho User 2001; gọi song song `PUT /501/read` và `PUT /read-all`. 2) Thiết lập header xác thực cho request: Authorization: Bearer <JWT UserId=2001, Role=MEMBER>; chụp snapshot bảng Notifications/DeviceTokens/Schedules trước thao tác. 3) Gửi HTTP request `PUT /api/notifications/501/read` với dữ liệu: Không có body. 4) Thu thập HTTP status code, header phản hồi và parse body JSON theo cấu trúc `ApiResponse<T>` (`success`, `message`, `data`). 5) Truy vấn lại DB và kiểm tra spy SignalR/FCM/SMTP: Xác minh trạng thái `IsRead`, cột `EventKey` và hành vi dedupe của thành phần liên quan. 6) Lưu bằng chứng kiểm thử đã che (mask) chuỗi JWT, device token và địa chỉ email nhạy cảm. |
| 7 | **Dữ liệu để kiểm thử** | Actor: UserId=2001; Route: `PUT /api/notifications/501/read`; Kịch bản: Seed 4 unread cho User 2001; gọi song song `PUT /501/read` và `PUT /read-all`. |
| 8 | **Kết quả mong đợi** | Không văng lỗi 500; toàn bộ 4 bản ghi đều chuyển sang `IsRead=true` và `unread-count == 0`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationApplicationService.MarkAsReadAsync; DispatchScheduleAsync; SubscriptionReminderWorker. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 147. NOT-INBOX-0147 — PUT /api/notifications/{id}/read — Đánh dấu đã đọc trên thông báo legacy không làm mất khóa chống import trùng [NOT-INBOX-0147]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 147 |
| 2 | **ID/Mã kiểm thử** | NOT-INBOX-0147 |
| 3 | **Tên kiểm thử** | PUT /api/notifications/{id}/read — Đánh dấu đã đọc trên thông báo legacy không làm mất khóa chống import trùng [NOT-INBOX-0147] |
| 4 | **Mô tả kiểm thử** | Kiểm tra tương tác đồng thời và bảo toàn khóa nghiệp vụ `EventKey` khi đánh dấu đã đọc: Đánh dấu đã đọc trên thông báo legacy không làm mất khóa chống import trùng. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho NotificationService (ASP.NET Core 8 TestServer/Kestrel); SQL database riêng (NotificationDbContext) được reset sạch trước mỗi case; JWT Bearer cấu hình Issuer='JamesThewApi-Test', Audience='JamesThewClient-Test', ClockSkew=00:00:00, khóa ký đối xứng >= 32 byte chỉ dùng cho QA; SignalR IHubContext<NotificationsHub>, IFirebaseMessagingTransport và IEmailDispatcher gắn spy/stub kiểm soát được; tuyệt đối không dùng credential production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp dữ liệu nền: Seed bản ghi `NotificationId=501, EventKey='legacy:42', IsRead=false`; đánh dấu đã đọc rồi chạy lại `LegacyNotificationImporter`. 2) Thiết lập header xác thực cho request: Authorization: Bearer <JWT UserId=2001, Role=MEMBER>; chụp snapshot bảng Notifications/DeviceTokens/Schedules trước thao tác. 3) Gửi HTTP request `PUT /api/notifications/501/read` với dữ liệu: Không có body. 4) Thu thập HTTP status code, header phản hồi và parse body JSON theo cấu trúc `ApiResponse<T>` (`success`, `message`, `data`). 5) Truy vấn lại DB và kiểm tra spy SignalR/FCM/SMTP: Xác minh trạng thái `IsRead`, cột `EventKey` và hành vi dedupe của thành phần liên quan. 6) Lưu bằng chứng kiểm thử đã che (mask) chuỗi JWT, device token và địa chỉ email nhạy cảm. |
| 7 | **Dữ liệu để kiểm thử** | Actor: UserId=2001; Route: `PUT /api/notifications/501/read`; Kịch bản: Seed bản ghi `NotificationId=501, EventKey='legacy:42', IsRead=false`; đánh dấu đã đọc rồi chạy lại `LegacyNotificationImporter`. |
| 8 | **Kết quả mong đợi** | PUT trả HTTP 200 OK; `EventKey='legacy:42'` vẫn được giữ nên lần chạy importer sau không chèn lại bản sao chưa đọc. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationApplicationService.MarkAsReadAsync; DispatchScheduleAsync; SubscriptionReminderWorker. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 148. NOT-INBOX-0148 — PUT /api/notifications/{id}/read — Đánh dấu đã đọc trên thông báo Admin Broadcast của User 2001 không ảnh hưởng bản sao của User 2002 [NOT-INBOX-0148]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 148 |
| 2 | **ID/Mã kiểm thử** | NOT-INBOX-0148 |
| 3 | **Tên kiểm thử** | PUT /api/notifications/{id}/read — Đánh dấu đã đọc trên thông báo Admin Broadcast của User 2001 không ảnh hưởng bản sao của User 2002 [NOT-INBOX-0148] |
| 4 | **Mô tả kiểm thử** | Kiểm tra tương tác đồng thời và bảo toàn khóa nghiệp vụ `EventKey` khi đánh dấu đã đọc: Đánh dấu đã đọc trên thông báo Admin Broadcast của User 2001 không ảnh hưởng bản sao của User 2002. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho NotificationService (ASP.NET Core 8 TestServer/Kestrel); SQL database riêng (NotificationDbContext) được reset sạch trước mỗi case; JWT Bearer cấu hình Issuer='JamesThewApi-Test', Audience='JamesThewClient-Test', ClockSkew=00:00:00, khóa ký đối xứng >= 32 byte chỉ dùng cho QA; SignalR IHubContext<NotificationsHub>, IFirebaseMessagingTransport và IEmailDispatcher gắn spy/stub kiểm soát được; tuyệt đối không dùng credential production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp dữ liệu nền: Admin broadcast tạo 2 bản ghi cùng đợt cho User 2001 (ID=501) và User 2002 (ID=502); User 2001 gọi `PUT /501/read`. 2) Thiết lập header xác thực cho request: Authorization: Bearer <JWT UserId=2001, Role=MEMBER>; chụp snapshot bảng Notifications/DeviceTokens/Schedules trước thao tác. 3) Gửi HTTP request `PUT /api/notifications/501/read` với dữ liệu: Không có body. 4) Thu thập HTTP status code, header phản hồi và parse body JSON theo cấu trúc `ApiResponse<T>` (`success`, `message`, `data`). 5) Truy vấn lại DB và kiểm tra spy SignalR/FCM/SMTP: Xác minh trạng thái `IsRead`, cột `EventKey` và hành vi dedupe của thành phần liên quan. 6) Lưu bằng chứng kiểm thử đã che (mask) chuỗi JWT, device token và địa chỉ email nhạy cảm. |
| 7 | **Dữ liệu để kiểm thử** | Actor: UserId=2001; Route: `PUT /api/notifications/501/read`; Kịch bản: Admin broadcast tạo 2 bản ghi cùng đợt cho User 2001 (ID=501) và User 2002 (ID=502); User 2001 gọi `PUT /501/read`. |
| 8 | **Kết quả mong đợi** | HTTP 200 OK; `501.IsRead=true` trong khi bản ghi `502` của User 2002 vẫn giữ `IsRead=false`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationApplicationService.MarkAsReadAsync; DispatchScheduleAsync; SubscriptionReminderWorker. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 149. NOT-INBOX-0149 — PUT /api/notifications/{id}/read — Đánh dấu đã đọc thông báo lịch định kỳ không làm worker gửi trùng lại trong cùng kỳ [NOT-INBOX-0149]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 149 |
| 2 | **ID/Mã kiểm thử** | NOT-INBOX-0149 |
| 3 | **Tên kiểm thử** | PUT /api/notifications/{id}/read — Đánh dấu đã đọc thông báo lịch định kỳ không làm worker gửi trùng lại trong cùng kỳ [NOT-INBOX-0149] |
| 4 | **Mô tả kiểm thử** | Kiểm tra tương tác đồng thời và bảo toàn khóa nghiệp vụ `EventKey` khi đánh dấu đã đọc: Đánh dấu đã đọc thông báo lịch định kỳ không làm worker gửi trùng lại trong cùng kỳ. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho NotificationService (ASP.NET Core 8 TestServer/Kestrel); SQL database riêng (NotificationDbContext) được reset sạch trước mỗi case; JWT Bearer cấu hình Issuer='JamesThewApi-Test', Audience='JamesThewClient-Test', ClockSkew=00:00:00, khóa ký đối xứng >= 32 byte chỉ dùng cho QA; SignalR IHubContext<NotificationsHub>, IFirebaseMessagingTransport và IEmailDispatcher gắn spy/stub kiểm soát được; tuyệt đối không dùng credential production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp dữ liệu nền: Schedule ID=1 kỳ `20261219` đã gửi tạo NotificationId=501 (`EventKey='admin.schedule:1:20261219:user:2001'`); User 2001 đánh dấu đọc rồi gọi `DispatchScheduleAsync` cùng `periodKey`. 2) Thiết lập header xác thực cho request: Authorization: Bearer <JWT UserId=2001, Role=MEMBER>; chụp snapshot bảng Notifications/DeviceTokens/Schedules trước thao tác. 3) Gửi HTTP request `PUT /api/notifications/501/read` với dữ liệu: Không có body. 4) Thu thập HTTP status code, header phản hồi và parse body JSON theo cấu trúc `ApiResponse<T>` (`success`, `message`, `data`). 5) Truy vấn lại DB và kiểm tra spy SignalR/FCM/SMTP: Xác minh trạng thái `IsRead`, cột `EventKey` và hành vi dedupe của thành phần liên quan. 6) Lưu bằng chứng kiểm thử đã che (mask) chuỗi JWT, device token và địa chỉ email nhạy cảm. |
| 7 | **Dữ liệu để kiểm thử** | Actor: UserId=2001; Route: `PUT /api/notifications/501/read`; Kịch bản: Schedule ID=1 kỳ `20261219` đã gửi tạo NotificationId=501 (`EventKey='admin.schedule:1:20261219:user:2001'`); User 2001 đánh dấu đọc rồi gọi `DispatchScheduleAsync` cùng `periodKey`. |
| 8 | **Kết quả mong đợi** | PUT trả 200 OK; lần gọi `DispatchScheduleAsync` cùng kỳ nhận diện `EventKey` đã tồn tại nên không tạo bản ghi thứ hai. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationApplicationService.MarkAsReadAsync; DispatchScheduleAsync; SubscriptionReminderWorker. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 150. NOT-INBOX-0150 — PUT /api/notifications/{id}/read — Đánh dấu đã đọc thông báo nhắc hạn VIP 3 ngày không làm SubscriptionReminderWorker gửi lặp [NOT-INBOX-0150]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 150 |
| 2 | **ID/Mã kiểm thử** | NOT-INBOX-0150 |
| 3 | **Tên kiểm thử** | PUT /api/notifications/{id}/read — Đánh dấu đã đọc thông báo nhắc hạn VIP 3 ngày không làm SubscriptionReminderWorker gửi lặp [NOT-INBOX-0150] |
| 4 | **Mô tả kiểm thử** | Kiểm tra tương tác đồng thời và bảo toàn khóa nghiệp vụ `EventKey` khi đánh dấu đã đọc: Đánh dấu đã đọc thông báo nhắc hạn VIP 3 ngày không làm SubscriptionReminderWorker gửi lặp. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho NotificationService (ASP.NET Core 8 TestServer/Kestrel); SQL database riêng (NotificationDbContext) được reset sạch trước mỗi case; JWT Bearer cấu hình Issuer='JamesThewApi-Test', Audience='JamesThewClient-Test', ClockSkew=00:00:00, khóa ký đối xứng >= 32 byte chỉ dùng cho QA; SignalR IHubContext<NotificationsHub>, IFirebaseMessagingTransport và IEmailDispatcher gắn spy/stub kiểm soát được; tuyệt đối không dùng credential production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp dữ liệu nền: Worker nhắc hạn đã tạo NotificationId=501 (`EventKey='subscription.expiring.3d:2001:20261221'`); User 2001 đánh dấu đọc, sau đó worker quét lại sau 1 giờ. 2) Thiết lập header xác thực cho request: Authorization: Bearer <JWT UserId=2001, Role=MEMBER>; chụp snapshot bảng Notifications/DeviceTokens/Schedules trước thao tác. 3) Gửi HTTP request `PUT /api/notifications/501/read` với dữ liệu: Không có body. 4) Thu thập HTTP status code, header phản hồi và parse body JSON theo cấu trúc `ApiResponse<T>` (`success`, `message`, `data`). 5) Truy vấn lại DB và kiểm tra spy SignalR/FCM/SMTP: Xác minh trạng thái `IsRead`, cột `EventKey` và hành vi dedupe của thành phần liên quan. 6) Lưu bằng chứng kiểm thử đã che (mask) chuỗi JWT, device token và địa chỉ email nhạy cảm. |
| 7 | **Dữ liệu để kiểm thử** | Actor: UserId=2001; Route: `PUT /api/notifications/501/read`; Kịch bản: Worker nhắc hạn đã tạo NotificationId=501 (`EventKey='subscription.expiring.3d:2001:20261221'`); User 2001 đánh dấu đọc, sau đó worker quét lại sau 1 giờ. |
| 8 | **Kết quả mong đợi** | PUT trả 200 OK; worker quét lại trả `0` thông báo mới vì `EventKey` vẫn còn trong bảng `Notifications`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationApplicationService.MarkAsReadAsync; DispatchScheduleAsync; SubscriptionReminderWorker. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 151. NOT-INBOX-0151 — PUT /api/notifications/read-all — Hộp thư hoàn toàn rỗng (0 bản ghi) [NOT-INBOX-0151]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 151 |
| 2 | **ID/Mã kiểm thử** | NOT-INBOX-0151 |
| 3 | **Tên kiểm thử** | PUT /api/notifications/read-all — Hộp thư hoàn toàn rỗng (0 bản ghi) [NOT-INBOX-0151] |
| 4 | **Mô tả kiểm thử** | Xác minh hành vi đánh dấu đọc hàng loạt (`MarkAllAsReadAsync`) khi: Hộp thư hoàn toàn rỗng (0 bản ghi). |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho NotificationService (ASP.NET Core 8 TestServer/Kestrel); SQL database riêng (NotificationDbContext) được reset sạch trước mỗi case; JWT Bearer cấu hình Issuer='JamesThewApi-Test', Audience='JamesThewClient-Test', ClockSkew=00:00:00, khóa ký đối xứng >= 32 byte chỉ dùng cho QA; SignalR IHubContext<NotificationsHub>, IFirebaseMessagingTransport và IEmailDispatcher gắn spy/stub kiểm soát được; tuyệt đối không dùng credential production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp dữ liệu nền: 0 bản ghi trong DB. 2) Thiết lập header xác thực cho request: Authorization: Bearer <JWT UserId=2001, Role=MEMBER>; chụp snapshot bảng Notifications/DeviceTokens/Schedules trước thao tác. 3) Gửi HTTP request `PUT /api/notifications/read-all` với dữ liệu: Không có body. 4) Thu thập HTTP status code, header phản hồi và parse body JSON theo cấu trúc `ApiResponse<T>` (`success`, `message`, `data`). 5) Truy vấn lại DB và kiểm tra spy SignalR/FCM/SMTP: Kiểm tra số dòng `IsRead=false` còn lại của từng UserId trong bảng `Notifications`. 6) Lưu bằng chứng kiểm thử đã che (mask) chuỗi JWT, device token và địa chỉ email nhạy cảm. |
| 7 | **Dữ liệu để kiểm thử** | Actor: UserId=2001 (MEMBER); Request: `PUT /api/notifications/read-all`; Seed: 0 bản ghi trong DB. |
| 8 | **Kết quả mong đợi** | HTTP 200 OK; `data=0`, `message='All notifications are already read.'`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationsController.MarkAllAsRead; NotificationApplicationService.MarkAllAsReadAsync. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 152. NOT-INBOX-0152 — PUT /api/notifications/read-all — Có 5 thông báo nhưng tất cả đều đã đọc sẵn [NOT-INBOX-0152]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 152 |
| 2 | **ID/Mã kiểm thử** | NOT-INBOX-0152 |
| 3 | **Tên kiểm thử** | PUT /api/notifications/read-all — Có 5 thông báo nhưng tất cả đều đã đọc sẵn [NOT-INBOX-0152] |
| 4 | **Mô tả kiểm thử** | Xác minh hành vi đánh dấu đọc hàng loạt (`MarkAllAsReadAsync`) khi: Có 5 thông báo nhưng tất cả đều đã đọc sẵn. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho NotificationService (ASP.NET Core 8 TestServer/Kestrel); SQL database riêng (NotificationDbContext) được reset sạch trước mỗi case; JWT Bearer cấu hình Issuer='JamesThewApi-Test', Audience='JamesThewClient-Test', ClockSkew=00:00:00, khóa ký đối xứng >= 32 byte chỉ dùng cho QA; SignalR IHubContext<NotificationsHub>, IFirebaseMessagingTransport và IEmailDispatcher gắn spy/stub kiểm soát được; tuyệt đối không dùng credential production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp dữ liệu nền: 5 bản ghi `IsRead=true`. 2) Thiết lập header xác thực cho request: Authorization: Bearer <JWT UserId=2001, Role=MEMBER>; chụp snapshot bảng Notifications/DeviceTokens/Schedules trước thao tác. 3) Gửi HTTP request `PUT /api/notifications/read-all` với dữ liệu: Không có body. 4) Thu thập HTTP status code, header phản hồi và parse body JSON theo cấu trúc `ApiResponse<T>` (`success`, `message`, `data`). 5) Truy vấn lại DB và kiểm tra spy SignalR/FCM/SMTP: Kiểm tra số dòng `IsRead=false` còn lại của từng UserId trong bảng `Notifications`. 6) Lưu bằng chứng kiểm thử đã che (mask) chuỗi JWT, device token và địa chỉ email nhạy cảm. |
| 7 | **Dữ liệu để kiểm thử** | Actor: UserId=2001 (MEMBER); Request: `PUT /api/notifications/read-all`; Seed: 5 bản ghi `IsRead=true`. |
| 8 | **Kết quả mong đợi** | HTTP 200 OK; `data=0`, `message='All notifications are already read.'`, không gọi `SaveChangesAsync` thừa. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationsController.MarkAllAsRead; NotificationApplicationService.MarkAllAsReadAsync. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 153. NOT-INBOX-0153 — PUT /api/notifications/read-all — Có đúng 1 thông báo chưa đọc [NOT-INBOX-0153]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 153 |
| 2 | **ID/Mã kiểm thử** | NOT-INBOX-0153 |
| 3 | **Tên kiểm thử** | PUT /api/notifications/read-all — Có đúng 1 thông báo chưa đọc [NOT-INBOX-0153] |
| 4 | **Mô tả kiểm thử** | Xác minh hành vi đánh dấu đọc hàng loạt (`MarkAllAsReadAsync`) khi: Có đúng 1 thông báo chưa đọc. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho NotificationService (ASP.NET Core 8 TestServer/Kestrel); SQL database riêng (NotificationDbContext) được reset sạch trước mỗi case; JWT Bearer cấu hình Issuer='JamesThewApi-Test', Audience='JamesThewClient-Test', ClockSkew=00:00:00, khóa ký đối xứng >= 32 byte chỉ dùng cho QA; SignalR IHubContext<NotificationsHub>, IFirebaseMessagingTransport và IEmailDispatcher gắn spy/stub kiểm soát được; tuyệt đối không dùng credential production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp dữ liệu nền: 1 bản ghi `IsRead=false`. 2) Thiết lập header xác thực cho request: Authorization: Bearer <JWT UserId=2001, Role=MEMBER>; chụp snapshot bảng Notifications/DeviceTokens/Schedules trước thao tác. 3) Gửi HTTP request `PUT /api/notifications/read-all` với dữ liệu: Không có body. 4) Thu thập HTTP status code, header phản hồi và parse body JSON theo cấu trúc `ApiResponse<T>` (`success`, `message`, `data`). 5) Truy vấn lại DB và kiểm tra spy SignalR/FCM/SMTP: Kiểm tra số dòng `IsRead=false` còn lại của từng UserId trong bảng `Notifications`. 6) Lưu bằng chứng kiểm thử đã che (mask) chuỗi JWT, device token và địa chỉ email nhạy cảm. |
| 7 | **Dữ liệu để kiểm thử** | Actor: UserId=2001 (MEMBER); Request: `PUT /api/notifications/read-all`; Seed: 1 bản ghi `IsRead=false`. |
| 8 | **Kết quả mong đợi** | HTTP 200 OK; `data=1`, `message='1 notifications marked as read.'`, bản ghi chuyển `IsRead=true`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationsController.MarkAllAsRead; NotificationApplicationService.MarkAllAsReadAsync. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 154. NOT-INBOX-0154 — PUT /api/notifications/read-all — Có 2 thông báo chưa đọc [NOT-INBOX-0154]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 154 |
| 2 | **ID/Mã kiểm thử** | NOT-INBOX-0154 |
| 3 | **Tên kiểm thử** | PUT /api/notifications/read-all — Có 2 thông báo chưa đọc [NOT-INBOX-0154] |
| 4 | **Mô tả kiểm thử** | Xác minh hành vi đánh dấu đọc hàng loạt (`MarkAllAsReadAsync`) khi: Có 2 thông báo chưa đọc. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho NotificationService (ASP.NET Core 8 TestServer/Kestrel); SQL database riêng (NotificationDbContext) được reset sạch trước mỗi case; JWT Bearer cấu hình Issuer='JamesThewApi-Test', Audience='JamesThewClient-Test', ClockSkew=00:00:00, khóa ký đối xứng >= 32 byte chỉ dùng cho QA; SignalR IHubContext<NotificationsHub>, IFirebaseMessagingTransport và IEmailDispatcher gắn spy/stub kiểm soát được; tuyệt đối không dùng credential production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp dữ liệu nền: 2 bản ghi `IsRead=false`. 2) Thiết lập header xác thực cho request: Authorization: Bearer <JWT UserId=2001, Role=MEMBER>; chụp snapshot bảng Notifications/DeviceTokens/Schedules trước thao tác. 3) Gửi HTTP request `PUT /api/notifications/read-all` với dữ liệu: Không có body. 4) Thu thập HTTP status code, header phản hồi và parse body JSON theo cấu trúc `ApiResponse<T>` (`success`, `message`, `data`). 5) Truy vấn lại DB và kiểm tra spy SignalR/FCM/SMTP: Kiểm tra số dòng `IsRead=false` còn lại của từng UserId trong bảng `Notifications`. 6) Lưu bằng chứng kiểm thử đã che (mask) chuỗi JWT, device token và địa chỉ email nhạy cảm. |
| 7 | **Dữ liệu để kiểm thử** | Actor: UserId=2001 (MEMBER); Request: `PUT /api/notifications/read-all`; Seed: 2 bản ghi `IsRead=false`. |
| 8 | **Kết quả mong đợi** | HTTP 200 OK; `data=2`, `message='2 notifications marked as read.'`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationsController.MarkAllAsRead; NotificationApplicationService.MarkAllAsReadAsync. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 155. NOT-INBOX-0155 — PUT /api/notifications/read-all — Hỗn hợp 10 chưa đọc và 5 đã đọc [NOT-INBOX-0155]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 155 |
| 2 | **ID/Mã kiểm thử** | NOT-INBOX-0155 |
| 3 | **Tên kiểm thử** | PUT /api/notifications/read-all — Hỗn hợp 10 chưa đọc và 5 đã đọc [NOT-INBOX-0155] |
| 4 | **Mô tả kiểm thử** | Xác minh hành vi đánh dấu đọc hàng loạt (`MarkAllAsReadAsync`) khi: Hỗn hợp 10 chưa đọc và 5 đã đọc. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho NotificationService (ASP.NET Core 8 TestServer/Kestrel); SQL database riêng (NotificationDbContext) được reset sạch trước mỗi case; JWT Bearer cấu hình Issuer='JamesThewApi-Test', Audience='JamesThewClient-Test', ClockSkew=00:00:00, khóa ký đối xứng >= 32 byte chỉ dùng cho QA; SignalR IHubContext<NotificationsHub>, IFirebaseMessagingTransport và IEmailDispatcher gắn spy/stub kiểm soát được; tuyệt đối không dùng credential production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp dữ liệu nền: 10 unread + 5 read. 2) Thiết lập header xác thực cho request: Authorization: Bearer <JWT UserId=2001, Role=MEMBER>; chụp snapshot bảng Notifications/DeviceTokens/Schedules trước thao tác. 3) Gửi HTTP request `PUT /api/notifications/read-all` với dữ liệu: Không có body. 4) Thu thập HTTP status code, header phản hồi và parse body JSON theo cấu trúc `ApiResponse<T>` (`success`, `message`, `data`). 5) Truy vấn lại DB và kiểm tra spy SignalR/FCM/SMTP: Kiểm tra số dòng `IsRead=false` còn lại của từng UserId trong bảng `Notifications`. 6) Lưu bằng chứng kiểm thử đã che (mask) chuỗi JWT, device token và địa chỉ email nhạy cảm. |
| 7 | **Dữ liệu để kiểm thử** | Actor: UserId=2001 (MEMBER); Request: `PUT /api/notifications/read-all`; Seed: 10 unread + 5 read. |
| 8 | **Kết quả mong đợi** | HTTP 200 OK; `data=10` (chỉ đếm số dòng thực sự chuyển trạng thái), tất cả 15 dòng sau đó đều `IsRead=true`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationsController.MarkAllAsRead; NotificationApplicationService.MarkAllAsReadAsync. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 156. NOT-INBOX-0156 — PUT /api/notifications/read-all — 25 thông báo chưa đọc -> kiểm tra đồng bộ với GET /summary sau đó [NOT-INBOX-0156]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 156 |
| 2 | **ID/Mã kiểm thử** | NOT-INBOX-0156 |
| 3 | **Tên kiểm thử** | PUT /api/notifications/read-all — 25 thông báo chưa đọc -> kiểm tra đồng bộ với GET /summary sau đó [NOT-INBOX-0156] |
| 4 | **Mô tả kiểm thử** | Xác minh hành vi đánh dấu đọc hàng loạt (`MarkAllAsReadAsync`) khi: 25 thông báo chưa đọc -> kiểm tra đồng bộ với GET /summary sau đó. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho NotificationService (ASP.NET Core 8 TestServer/Kestrel); SQL database riêng (NotificationDbContext) được reset sạch trước mỗi case; JWT Bearer cấu hình Issuer='JamesThewApi-Test', Audience='JamesThewClient-Test', ClockSkew=00:00:00, khóa ký đối xứng >= 32 byte chỉ dùng cho QA; SignalR IHubContext<NotificationsHub>, IFirebaseMessagingTransport và IEmailDispatcher gắn spy/stub kiểm soát được; tuyệt đối không dùng credential production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp dữ liệu nền: 25 unread. 2) Thiết lập header xác thực cho request: Authorization: Bearer <JWT UserId=2001, Role=MEMBER>; chụp snapshot bảng Notifications/DeviceTokens/Schedules trước thao tác. 3) Gửi HTTP request `PUT /api/notifications/read-all` với dữ liệu: Không có body. 4) Thu thập HTTP status code, header phản hồi và parse body JSON theo cấu trúc `ApiResponse<T>` (`success`, `message`, `data`). 5) Truy vấn lại DB và kiểm tra spy SignalR/FCM/SMTP: Kiểm tra số dòng `IsRead=false` còn lại của từng UserId trong bảng `Notifications`. 6) Lưu bằng chứng kiểm thử đã che (mask) chuỗi JWT, device token và địa chỉ email nhạy cảm. |
| 7 | **Dữ liệu để kiểm thử** | Actor: UserId=2001 (MEMBER); Request: `PUT /api/notifications/read-all`; Seed: 25 unread. |
| 8 | **Kết quả mong đợi** | HTTP 200 OK (`data=25`); gọi tiếp `GET /summary` trả `unreadCount=0` và cả 10 mục recent có `isRead=true`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationsController.MarkAllAsRead; NotificationApplicationService.MarkAllAsReadAsync. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 157. NOT-INBOX-0157 — PUT /api/notifications/read-all — Khối lượng vừa 500 thông báo chưa đọc [NOT-INBOX-0157]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 157 |
| 2 | **ID/Mã kiểm thử** | NOT-INBOX-0157 |
| 3 | **Tên kiểm thử** | PUT /api/notifications/read-all — Khối lượng vừa 500 thông báo chưa đọc [NOT-INBOX-0157] |
| 4 | **Mô tả kiểm thử** | Xác minh hành vi đánh dấu đọc hàng loạt (`MarkAllAsReadAsync`) khi: Khối lượng vừa 500 thông báo chưa đọc. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho NotificationService (ASP.NET Core 8 TestServer/Kestrel); SQL database riêng (NotificationDbContext) được reset sạch trước mỗi case; JWT Bearer cấu hình Issuer='JamesThewApi-Test', Audience='JamesThewClient-Test', ClockSkew=00:00:00, khóa ký đối xứng >= 32 byte chỉ dùng cho QA; SignalR IHubContext<NotificationsHub>, IFirebaseMessagingTransport và IEmailDispatcher gắn spy/stub kiểm soát được; tuyệt đối không dùng credential production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp dữ liệu nền: 500 unread cho User 2001. 2) Thiết lập header xác thực cho request: Authorization: Bearer <JWT UserId=2001, Role=MEMBER>; chụp snapshot bảng Notifications/DeviceTokens/Schedules trước thao tác. 3) Gửi HTTP request `PUT /api/notifications/read-all` với dữ liệu: Không có body. 4) Thu thập HTTP status code, header phản hồi và parse body JSON theo cấu trúc `ApiResponse<T>` (`success`, `message`, `data`). 5) Truy vấn lại DB và kiểm tra spy SignalR/FCM/SMTP: Kiểm tra số dòng `IsRead=false` còn lại của từng UserId trong bảng `Notifications`. 6) Lưu bằng chứng kiểm thử đã che (mask) chuỗi JWT, device token và địa chỉ email nhạy cảm. |
| 7 | **Dữ liệu để kiểm thử** | Actor: UserId=2001 (MEMBER); Request: `PUT /api/notifications/read-all`; Seed: 500 unread cho User 2001. |
| 8 | **Kết quả mong đợi** | HTTP 200 OK; `data=500`, toàn bộ 500 bản ghi cập nhật thành công. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationsController.MarkAllAsRead; NotificationApplicationService.MarkAllAsReadAsync. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 158. NOT-INBOX-0158 — PUT /api/notifications/read-all — Khối lượng lớn 650 thông báo chưa đọc [NOT-INBOX-0158]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 158 |
| 2 | **ID/Mã kiểm thử** | NOT-INBOX-0158 |
| 3 | **Tên kiểm thử** | PUT /api/notifications/read-all — Khối lượng lớn 650 thông báo chưa đọc [NOT-INBOX-0158] |
| 4 | **Mô tả kiểm thử** | Xác minh hành vi đánh dấu đọc hàng loạt (`MarkAllAsReadAsync`) khi: Khối lượng lớn 650 thông báo chưa đọc. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho NotificationService (ASP.NET Core 8 TestServer/Kestrel); SQL database riêng (NotificationDbContext) được reset sạch trước mỗi case; JWT Bearer cấu hình Issuer='JamesThewApi-Test', Audience='JamesThewClient-Test', ClockSkew=00:00:00, khóa ký đối xứng >= 32 byte chỉ dùng cho QA; SignalR IHubContext<NotificationsHub>, IFirebaseMessagingTransport và IEmailDispatcher gắn spy/stub kiểm soát được; tuyệt đối không dùng credential production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp dữ liệu nền: 650 unread cho User 2001. 2) Thiết lập header xác thực cho request: Authorization: Bearer <JWT UserId=2001, Role=MEMBER>; chụp snapshot bảng Notifications/DeviceTokens/Schedules trước thao tác. 3) Gửi HTTP request `PUT /api/notifications/read-all` với dữ liệu: Không có body. 4) Thu thập HTTP status code, header phản hồi và parse body JSON theo cấu trúc `ApiResponse<T>` (`success`, `message`, `data`). 5) Truy vấn lại DB và kiểm tra spy SignalR/FCM/SMTP: Kiểm tra số dòng `IsRead=false` còn lại của từng UserId trong bảng `Notifications`. 6) Lưu bằng chứng kiểm thử đã che (mask) chuỗi JWT, device token và địa chỉ email nhạy cảm. |
| 7 | **Dữ liệu để kiểm thử** | Actor: UserId=2001 (MEMBER); Request: `PUT /api/notifications/read-all`; Seed: 650 unread cho User 2001. |
| 8 | **Kết quả mong đợi** | HTTP 200 OK; `data=650`, không bị sót bản ghi. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationsController.MarkAllAsRead; NotificationApplicationService.MarkAllAsReadAsync. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 159. NOT-INBOX-0159 — PUT /api/notifications/read-all — Gọi read-all 2 lần liên tiếp (kiểm tra tính lũy đẳng) [NOT-INBOX-0159]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 159 |
| 2 | **ID/Mã kiểm thử** | NOT-INBOX-0159 |
| 3 | **Tên kiểm thử** | PUT /api/notifications/read-all — Gọi read-all 2 lần liên tiếp (kiểm tra tính lũy đẳng) [NOT-INBOX-0159] |
| 4 | **Mô tả kiểm thử** | Xác minh hành vi đánh dấu đọc hàng loạt (`MarkAllAsReadAsync`) khi: Gọi read-all 2 lần liên tiếp (kiểm tra tính lũy đẳng). |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho NotificationService (ASP.NET Core 8 TestServer/Kestrel); SQL database riêng (NotificationDbContext) được reset sạch trước mỗi case; JWT Bearer cấu hình Issuer='JamesThewApi-Test', Audience='JamesThewClient-Test', ClockSkew=00:00:00, khóa ký đối xứng >= 32 byte chỉ dùng cho QA; SignalR IHubContext<NotificationsHub>, IFirebaseMessagingTransport và IEmailDispatcher gắn spy/stub kiểm soát được; tuyệt đối không dùng credential production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp dữ liệu nền: 8 unread; gọi PUT `/read-all` lần 1 rồi gọi ngay lần 2. 2) Thiết lập header xác thực cho request: Authorization: Bearer <JWT UserId=2001, Role=MEMBER>; chụp snapshot bảng Notifications/DeviceTokens/Schedules trước thao tác. 3) Gửi HTTP request `PUT /api/notifications/read-all` với dữ liệu: Không có body. 4) Thu thập HTTP status code, header phản hồi và parse body JSON theo cấu trúc `ApiResponse<T>` (`success`, `message`, `data`). 5) Truy vấn lại DB và kiểm tra spy SignalR/FCM/SMTP: Kiểm tra số dòng `IsRead=false` còn lại của từng UserId trong bảng `Notifications`. 6) Lưu bằng chứng kiểm thử đã che (mask) chuỗi JWT, device token và địa chỉ email nhạy cảm. |
| 7 | **Dữ liệu để kiểm thử** | Actor: UserId=2001 (MEMBER); Request: `PUT /api/notifications/read-all`; Seed: 8 unread; gọi PUT `/read-all` lần 1 rồi gọi ngay lần 2. |
| 8 | **Kết quả mong đợi** | Lần 1 trả `data=8` (`'8 notifications marked as read.'`); lần 2 trả `data=0` (`'All notifications are already read.'`). |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationsController.MarkAllAsRead; NotificationApplicationService.MarkAllAsReadAsync. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 160. NOT-INBOX-0160 — PUT /api/notifications/read-all — Thông báo mới đến sau khi đã read-all [NOT-INBOX-0160]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 160 |
| 2 | **ID/Mã kiểm thử** | NOT-INBOX-0160 |
| 3 | **Tên kiểm thử** | PUT /api/notifications/read-all — Thông báo mới đến sau khi đã read-all [NOT-INBOX-0160] |
| 4 | **Mô tả kiểm thử** | Xác minh hành vi đánh dấu đọc hàng loạt (`MarkAllAsReadAsync`) khi: Thông báo mới đến sau khi đã read-all. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho NotificationService (ASP.NET Core 8 TestServer/Kestrel); SQL database riêng (NotificationDbContext) được reset sạch trước mỗi case; JWT Bearer cấu hình Issuer='JamesThewApi-Test', Audience='JamesThewClient-Test', ClockSkew=00:00:00, khóa ký đối xứng >= 32 byte chỉ dùng cho QA; SignalR IHubContext<NotificationsHub>, IFirebaseMessagingTransport và IEmailDispatcher gắn spy/stub kiểm soát được; tuyệt đối không dùng credential production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp dữ liệu nền: 5 unread -> `read-all` (`5`) -> chèn thêm 1 thông báo mới -> `read-all` lần nữa. 2) Thiết lập header xác thực cho request: Authorization: Bearer <JWT UserId=2001, Role=MEMBER>; chụp snapshot bảng Notifications/DeviceTokens/Schedules trước thao tác. 3) Gửi HTTP request `PUT /api/notifications/read-all` với dữ liệu: Không có body. 4) Thu thập HTTP status code, header phản hồi và parse body JSON theo cấu trúc `ApiResponse<T>` (`success`, `message`, `data`). 5) Truy vấn lại DB và kiểm tra spy SignalR/FCM/SMTP: Kiểm tra số dòng `IsRead=false` còn lại của từng UserId trong bảng `Notifications`. 6) Lưu bằng chứng kiểm thử đã che (mask) chuỗi JWT, device token và địa chỉ email nhạy cảm. |
| 7 | **Dữ liệu để kiểm thử** | Actor: UserId=2001 (MEMBER); Request: `PUT /api/notifications/read-all`; Seed: 5 unread -> `read-all` (`5`) -> chèn thêm 1 thông báo mới -> `read-all` lần nữa. |
| 8 | **Kết quả mong đợi** | Lần `read-all` sau chỉ trả `data=1`, không đếm lại 5 dòng cũ. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationsController.MarkAllAsRead; NotificationApplicationService.MarkAllAsReadAsync. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 161. NOT-INBOX-0161 — PUT /api/notifications/read-all — Member còn hạn VIP thực hiện read-all [NOT-INBOX-0161]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 161 |
| 2 | **ID/Mã kiểm thử** | NOT-INBOX-0161 |
| 3 | **Tên kiểm thử** | PUT /api/notifications/read-all — Member còn hạn VIP thực hiện read-all [NOT-INBOX-0161] |
| 4 | **Mô tả kiểm thử** | Xác minh hành vi đánh dấu đọc hàng loạt (`MarkAllAsReadAsync`) khi: Member còn hạn VIP thực hiện read-all. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho NotificationService (ASP.NET Core 8 TestServer/Kestrel); SQL database riêng (NotificationDbContext) được reset sạch trước mỗi case; JWT Bearer cấu hình Issuer='JamesThewApi-Test', Audience='JamesThewClient-Test', ClockSkew=00:00:00, khóa ký đối xứng >= 32 byte chỉ dùng cho QA; SignalR IHubContext<NotificationsHub>, IFirebaseMessagingTransport và IEmailDispatcher gắn spy/stub kiểm soát được; tuyệt đối không dùng credential production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp dữ liệu nền: 3 unread của 2001. 2) Thiết lập header xác thực cho request: Authorization: Bearer <JWT UserId=2001, Role=MEMBER>; chụp snapshot bảng Notifications/DeviceTokens/Schedules trước thao tác. 3) Gửi HTTP request `PUT /api/notifications/read-all` với dữ liệu: Không có body. 4) Thu thập HTTP status code, header phản hồi và parse body JSON theo cấu trúc `ApiResponse<T>` (`success`, `message`, `data`). 5) Truy vấn lại DB và kiểm tra spy SignalR/FCM/SMTP: Kiểm tra số dòng `IsRead=false` còn lại của từng UserId trong bảng `Notifications`. 6) Lưu bằng chứng kiểm thử đã che (mask) chuỗi JWT, device token và địa chỉ email nhạy cảm. |
| 7 | **Dữ liệu để kiểm thử** | Actor: UserId=2001 (MEMBER); Request: `PUT /api/notifications/read-all`; Seed: 3 unread của 2001. |
| 8 | **Kết quả mong đợi** | HTTP 200 OK; `data=3`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationsController.MarkAllAsRead; NotificationApplicationService.MarkAllAsReadAsync. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 162. NOT-INBOX-0162 — PUT /api/notifications/read-all — Member đã hết hạn VIP thực hiện read-all [NOT-INBOX-0162]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 162 |
| 2 | **ID/Mã kiểm thử** | NOT-INBOX-0162 |
| 3 | **Tên kiểm thử** | PUT /api/notifications/read-all — Member đã hết hạn VIP thực hiện read-all [NOT-INBOX-0162] |
| 4 | **Mô tả kiểm thử** | Xác minh hành vi đánh dấu đọc hàng loạt (`MarkAllAsReadAsync`) khi: Member đã hết hạn VIP thực hiện read-all. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho NotificationService (ASP.NET Core 8 TestServer/Kestrel); SQL database riêng (NotificationDbContext) được reset sạch trước mỗi case; JWT Bearer cấu hình Issuer='JamesThewApi-Test', Audience='JamesThewClient-Test', ClockSkew=00:00:00, khóa ký đối xứng >= 32 byte chỉ dùng cho QA; SignalR IHubContext<NotificationsHub>, IFirebaseMessagingTransport và IEmailDispatcher gắn spy/stub kiểm soát được; tuyệt đối không dùng credential production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp dữ liệu nền: 4 unread của 2003. 2) Thiết lập header xác thực cho request: Authorization: Bearer <JWT UserId=2003, Role=MEMBER>; chụp snapshot bảng Notifications/DeviceTokens/Schedules trước thao tác. 3) Gửi HTTP request `PUT /api/notifications/read-all` với dữ liệu: Không có body. 4) Thu thập HTTP status code, header phản hồi và parse body JSON theo cấu trúc `ApiResponse<T>` (`success`, `message`, `data`). 5) Truy vấn lại DB và kiểm tra spy SignalR/FCM/SMTP: Kiểm tra số dòng `IsRead=false` còn lại của từng UserId trong bảng `Notifications`. 6) Lưu bằng chứng kiểm thử đã che (mask) chuỗi JWT, device token và địa chỉ email nhạy cảm. |
| 7 | **Dữ liệu để kiểm thử** | Actor: UserId=2003 (MEMBER); Request: `PUT /api/notifications/read-all`; Seed: 4 unread của 2003. |
| 8 | **Kết quả mong đợi** | HTTP 200 OK; `data=4`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationsController.MarkAllAsRead; NotificationApplicationService.MarkAllAsReadAsync. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 163. NOT-INBOX-0163 — PUT /api/notifications/read-all — Chef thực hiện read-all [NOT-INBOX-0163]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 163 |
| 2 | **ID/Mã kiểm thử** | NOT-INBOX-0163 |
| 3 | **Tên kiểm thử** | PUT /api/notifications/read-all — Chef thực hiện read-all [NOT-INBOX-0163] |
| 4 | **Mô tả kiểm thử** | Xác minh hành vi đánh dấu đọc hàng loạt (`MarkAllAsReadAsync`) khi: Chef thực hiện read-all. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho NotificationService (ASP.NET Core 8 TestServer/Kestrel); SQL database riêng (NotificationDbContext) được reset sạch trước mỗi case; JWT Bearer cấu hình Issuer='JamesThewApi-Test', Audience='JamesThewClient-Test', ClockSkew=00:00:00, khóa ký đối xứng >= 32 byte chỉ dùng cho QA; SignalR IHubContext<NotificationsHub>, IFirebaseMessagingTransport và IEmailDispatcher gắn spy/stub kiểm soát được; tuyệt đối không dùng credential production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp dữ liệu nền: 2 unread của 2004. 2) Thiết lập header xác thực cho request: Authorization: Bearer <JWT UserId=2004, Role=CHEF>; chụp snapshot bảng Notifications/DeviceTokens/Schedules trước thao tác. 3) Gửi HTTP request `PUT /api/notifications/read-all` với dữ liệu: Không có body. 4) Thu thập HTTP status code, header phản hồi và parse body JSON theo cấu trúc `ApiResponse<T>` (`success`, `message`, `data`). 5) Truy vấn lại DB và kiểm tra spy SignalR/FCM/SMTP: Kiểm tra số dòng `IsRead=false` còn lại của từng UserId trong bảng `Notifications`. 6) Lưu bằng chứng kiểm thử đã che (mask) chuỗi JWT, device token và địa chỉ email nhạy cảm. |
| 7 | **Dữ liệu để kiểm thử** | Actor: UserId=2004 (CHEF); Request: `PUT /api/notifications/read-all`; Seed: 2 unread của 2004. |
| 8 | **Kết quả mong đợi** | HTTP 200 OK; `data=2`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationsController.MarkAllAsRead; NotificationApplicationService.MarkAllAsReadAsync. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 164. NOT-INBOX-0164 — PUT /api/notifications/read-all — Admin thực hiện read-all chỉ cập nhật hộp thư của riêng Admin [NOT-INBOX-0164]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 164 |
| 2 | **ID/Mã kiểm thử** | NOT-INBOX-0164 |
| 3 | **Tên kiểm thử** | PUT /api/notifications/read-all — Admin thực hiện read-all chỉ cập nhật hộp thư của riêng Admin [NOT-INBOX-0164] |
| 4 | **Mô tả kiểm thử** | Xác minh hành vi đánh dấu đọc hàng loạt (`MarkAllAsReadAsync`) khi: Admin thực hiện read-all chỉ cập nhật hộp thư của riêng Admin. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho NotificationService (ASP.NET Core 8 TestServer/Kestrel); SQL database riêng (NotificationDbContext) được reset sạch trước mỗi case; JWT Bearer cấu hình Issuer='JamesThewApi-Test', Audience='JamesThewClient-Test', ClockSkew=00:00:00, khóa ký đối xứng >= 32 byte chỉ dùng cho QA; SignalR IHubContext<NotificationsHub>, IFirebaseMessagingTransport và IEmailDispatcher gắn spy/stub kiểm soát được; tuyệt đối không dùng credential production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp dữ liệu nền: 3 unread của Admin 9001 + 15 unread của Member 2001. 2) Thiết lập header xác thực cho request: Authorization: Bearer <JWT UserId=9001, Role=ADMIN>; chụp snapshot bảng Notifications/DeviceTokens/Schedules trước thao tác. 3) Gửi HTTP request `PUT /api/notifications/read-all` với dữ liệu: Không có body. 4) Thu thập HTTP status code, header phản hồi và parse body JSON theo cấu trúc `ApiResponse<T>` (`success`, `message`, `data`). 5) Truy vấn lại DB và kiểm tra spy SignalR/FCM/SMTP: Kiểm tra số dòng `IsRead=false` còn lại của từng UserId trong bảng `Notifications`. 6) Lưu bằng chứng kiểm thử đã che (mask) chuỗi JWT, device token và địa chỉ email nhạy cảm. |
| 7 | **Dữ liệu để kiểm thử** | Actor: UserId=9001 (ADMIN); Request: `PUT /api/notifications/read-all`; Seed: 3 unread của Admin 9001 + 15 unread của Member 2001. |
| 8 | **Kết quả mong đợi** | HTTP 200 OK; `data=3`; 15 thông báo chưa đọc của Member 2001 vẫn giữ nguyên `IsRead=false`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationsController.MarkAllAsRead; NotificationApplicationService.MarkAllAsReadAsync. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 165. NOT-INBOX-0165 — PUT /api/notifications/read-all — Cô lập giữa hai Member: User 2001 read-all không chạm dữ liệu User 2002 [NOT-INBOX-0165]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 165 |
| 2 | **ID/Mã kiểm thử** | NOT-INBOX-0165 |
| 3 | **Tên kiểm thử** | PUT /api/notifications/read-all — Cô lập giữa hai Member: User 2001 read-all không chạm dữ liệu User 2002 [NOT-INBOX-0165] |
| 4 | **Mô tả kiểm thử** | Xác minh hành vi đánh dấu đọc hàng loạt (`MarkAllAsReadAsync`) khi: Cô lập giữa hai Member: User 2001 read-all không chạm dữ liệu User 2002. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho NotificationService (ASP.NET Core 8 TestServer/Kestrel); SQL database riêng (NotificationDbContext) được reset sạch trước mỗi case; JWT Bearer cấu hình Issuer='JamesThewApi-Test', Audience='JamesThewClient-Test', ClockSkew=00:00:00, khóa ký đối xứng >= 32 byte chỉ dùng cho QA; SignalR IHubContext<NotificationsHub>, IFirebaseMessagingTransport và IEmailDispatcher gắn spy/stub kiểm soát được; tuyệt đối không dùng credential production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp dữ liệu nền: User 2001 có 4 unread; User 2002 có 7 unread. 2) Thiết lập header xác thực cho request: Authorization: Bearer <JWT UserId=2001, Role=MEMBER>; chụp snapshot bảng Notifications/DeviceTokens/Schedules trước thao tác. 3) Gửi HTTP request `PUT /api/notifications/read-all` với dữ liệu: Không có body. 4) Thu thập HTTP status code, header phản hồi và parse body JSON theo cấu trúc `ApiResponse<T>` (`success`, `message`, `data`). 5) Truy vấn lại DB và kiểm tra spy SignalR/FCM/SMTP: Kiểm tra số dòng `IsRead=false` còn lại của từng UserId trong bảng `Notifications`. 6) Lưu bằng chứng kiểm thử đã che (mask) chuỗi JWT, device token và địa chỉ email nhạy cảm. |
| 7 | **Dữ liệu để kiểm thử** | Actor: UserId=2001 (MEMBER); Request: `PUT /api/notifications/read-all`; Seed: User 2001 có 4 unread; User 2002 có 7 unread. |
| 8 | **Kết quả mong đợi** | HTTP 200 OK (`data=4`); hộp thư của User 2002 vẫn còn nguyên 7 thông báo `IsRead=false`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationsController.MarkAllAsRead; NotificationApplicationService.MarkAllAsReadAsync. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 166. NOT-INBOX-0166 — PUT /api/notifications/read-all — Cô lập trên thông báo broadcast chung cho nhiều người nhận [NOT-INBOX-0166]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 166 |
| 2 | **ID/Mã kiểm thử** | NOT-INBOX-0166 |
| 3 | **Tên kiểm thử** | PUT /api/notifications/read-all — Cô lập trên thông báo broadcast chung cho nhiều người nhận [NOT-INBOX-0166] |
| 4 | **Mô tả kiểm thử** | Xác minh hành vi đánh dấu đọc hàng loạt (`MarkAllAsReadAsync`) khi: Cô lập trên thông báo broadcast chung cho nhiều người nhận. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho NotificationService (ASP.NET Core 8 TestServer/Kestrel); SQL database riêng (NotificationDbContext) được reset sạch trước mỗi case; JWT Bearer cấu hình Issuer='JamesThewApi-Test', Audience='JamesThewClient-Test', ClockSkew=00:00:00, khóa ký đối xứng >= 32 byte chỉ dùng cho QA; SignalR IHubContext<NotificationsHub>, IFirebaseMessagingTransport và IEmailDispatcher gắn spy/stub kiểm soát được; tuyệt đối không dùng credential production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp dữ liệu nền: Cùng 1 đợt broadcast gửi cho User 2001, 2002, 2003; chỉ User 2001 gọi `read-all`. 2) Thiết lập header xác thực cho request: Authorization: Bearer <JWT UserId=2001, Role=MEMBER>; chụp snapshot bảng Notifications/DeviceTokens/Schedules trước thao tác. 3) Gửi HTTP request `PUT /api/notifications/read-all` với dữ liệu: Không có body. 4) Thu thập HTTP status code, header phản hồi và parse body JSON theo cấu trúc `ApiResponse<T>` (`success`, `message`, `data`). 5) Truy vấn lại DB và kiểm tra spy SignalR/FCM/SMTP: Kiểm tra số dòng `IsRead=false` còn lại của từng UserId trong bảng `Notifications`. 6) Lưu bằng chứng kiểm thử đã che (mask) chuỗi JWT, device token và địa chỉ email nhạy cảm. |
| 7 | **Dữ liệu để kiểm thử** | Actor: UserId=2001 (MEMBER); Request: `PUT /api/notifications/read-all`; Seed: Cùng 1 đợt broadcast gửi cho User 2001, 2002, 2003; chỉ User 2001 gọi `read-all`. |
| 8 | **Kết quả mong đợi** | Chỉ bản ghi của User 2001 chuyển `IsRead=true`; bản ghi của 2002 và 2003 vẫn `IsRead=false`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationsController.MarkAllAsRead; NotificationApplicationService.MarkAllAsReadAsync. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 167. NOT-INBOX-0167 — PUT /api/notifications/read-all — Bảo toàn nội dung Title, Message, TargetUrl, CreatedAt sau khi read-all [NOT-INBOX-0167]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 167 |
| 2 | **ID/Mã kiểm thử** | NOT-INBOX-0167 |
| 3 | **Tên kiểm thử** | PUT /api/notifications/read-all — Bảo toàn nội dung Title, Message, TargetUrl, CreatedAt sau khi read-all [NOT-INBOX-0167] |
| 4 | **Mô tả kiểm thử** | Xác minh hành vi đánh dấu đọc hàng loạt (`MarkAllAsReadAsync`) khi: Bảo toàn nội dung Title, Message, TargetUrl, CreatedAt sau khi read-all. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho NotificationService (ASP.NET Core 8 TestServer/Kestrel); SQL database riêng (NotificationDbContext) được reset sạch trước mỗi case; JWT Bearer cấu hình Issuer='JamesThewApi-Test', Audience='JamesThewClient-Test', ClockSkew=00:00:00, khóa ký đối xứng >= 32 byte chỉ dùng cho QA; SignalR IHubContext<NotificationsHub>, IFirebaseMessagingTransport và IEmailDispatcher gắn spy/stub kiểm soát được; tuyệt đối không dùng credential production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp dữ liệu nền: 3 unread với nội dung và mốc `CreatedAt` khác nhau. 2) Thiết lập header xác thực cho request: Authorization: Bearer <JWT UserId=2001, Role=MEMBER>; chụp snapshot bảng Notifications/DeviceTokens/Schedules trước thao tác. 3) Gửi HTTP request `PUT /api/notifications/read-all` với dữ liệu: Không có body. 4) Thu thập HTTP status code, header phản hồi và parse body JSON theo cấu trúc `ApiResponse<T>` (`success`, `message`, `data`). 5) Truy vấn lại DB và kiểm tra spy SignalR/FCM/SMTP: Kiểm tra số dòng `IsRead=false` còn lại của từng UserId trong bảng `Notifications`. 6) Lưu bằng chứng kiểm thử đã che (mask) chuỗi JWT, device token và địa chỉ email nhạy cảm. |
| 7 | **Dữ liệu để kiểm thử** | Actor: UserId=2001 (MEMBER); Request: `PUT /api/notifications/read-all`; Seed: 3 unread với nội dung và mốc `CreatedAt` khác nhau. |
| 8 | **Kết quả mong đợi** | HTTP 200 OK; mọi cột ngoại trừ `IsRead` giữ nguyên tuyệt đối. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationsController.MarkAllAsRead; NotificationApplicationService.MarkAllAsReadAsync. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 168. NOT-INBOX-0168 — PUT /api/notifications/read-all — Bảo toàn EventKey sau read-all để chống tạo bản sao khi RabbitMQ phát lại sự kiện [NOT-INBOX-0168]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 168 |
| 2 | **ID/Mã kiểm thử** | NOT-INBOX-0168 |
| 3 | **Tên kiểm thử** | PUT /api/notifications/read-all — Bảo toàn EventKey sau read-all để chống tạo bản sao khi RabbitMQ phát lại sự kiện [NOT-INBOX-0168] |
| 4 | **Mô tả kiểm thử** | Xác minh hành vi đánh dấu đọc hàng loạt (`MarkAllAsReadAsync`) khi: Bảo toàn EventKey sau read-all để chống tạo bản sao khi RabbitMQ phát lại sự kiện. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho NotificationService (ASP.NET Core 8 TestServer/Kestrel); SQL database riêng (NotificationDbContext) được reset sạch trước mỗi case; JWT Bearer cấu hình Issuer='JamesThewApi-Test', Audience='JamesThewClient-Test', ClockSkew=00:00:00, khóa ký đối xứng >= 32 byte chỉ dùng cho QA; SignalR IHubContext<NotificationsHub>, IFirebaseMessagingTransport và IEmailDispatcher gắn spy/stub kiểm soát được; tuyệt đối không dùng credential production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp dữ liệu nền: 2 unread từ `recipe.published:42` và `tip.published:7` -> `read-all` -> replay cùng event. 2) Thiết lập header xác thực cho request: Authorization: Bearer <JWT UserId=2001, Role=MEMBER>; chụp snapshot bảng Notifications/DeviceTokens/Schedules trước thao tác. 3) Gửi HTTP request `PUT /api/notifications/read-all` với dữ liệu: Không có body. 4) Thu thập HTTP status code, header phản hồi và parse body JSON theo cấu trúc `ApiResponse<T>` (`success`, `message`, `data`). 5) Truy vấn lại DB và kiểm tra spy SignalR/FCM/SMTP: Kiểm tra số dòng `IsRead=false` còn lại của từng UserId trong bảng `Notifications`. 6) Lưu bằng chứng kiểm thử đã che (mask) chuỗi JWT, device token và địa chỉ email nhạy cảm. |
| 7 | **Dữ liệu để kiểm thử** | Actor: UserId=2001 (MEMBER); Request: `PUT /api/notifications/read-all`; Seed: 2 unread từ `recipe.published:42` và `tip.published:7` -> `read-all` -> replay cùng event. |
| 8 | **Kết quả mong đợi** | Sau `read-all`, `EventKey` vẫn còn trong DB nên consumer bỏ qua event trùng, không tạo dòng unread mới. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationsController.MarkAllAsRead; NotificationApplicationService.MarkAllAsReadAsync. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 169. NOT-INBOX-0169 — PUT /api/notifications/read-all — Biên JWT có claim sub='0' gọi read-all [NOT-INBOX-0169]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 169 |
| 2 | **ID/Mã kiểm thử** | NOT-INBOX-0169 |
| 3 | **Tên kiểm thử** | PUT /api/notifications/read-all — Biên JWT có claim sub='0' gọi read-all [NOT-INBOX-0169] |
| 4 | **Mô tả kiểm thử** | Xác minh hành vi đánh dấu đọc hàng loạt (`MarkAllAsReadAsync`) khi: Biên JWT có claim sub='0' gọi read-all. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho NotificationService (ASP.NET Core 8 TestServer/Kestrel); SQL database riêng (NotificationDbContext) được reset sạch trước mỗi case; JWT Bearer cấu hình Issuer='JamesThewApi-Test', Audience='JamesThewClient-Test', ClockSkew=00:00:00, khóa ký đối xứng >= 32 byte chỉ dùng cho QA; SignalR IHubContext<NotificationsHub>, IFirebaseMessagingTransport và IEmailDispatcher gắn spy/stub kiểm soát được; tuyệt đối không dùng credential production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp dữ liệu nền: DB chỉ có dữ liệu của User 2001. 2) Thiết lập header xác thực cho request: Authorization: Bearer <JWT UserId=0, Role=MEMBER>; chụp snapshot bảng Notifications/DeviceTokens/Schedules trước thao tác. 3) Gửi HTTP request `PUT /api/notifications/read-all` với dữ liệu: Không có body. 4) Thu thập HTTP status code, header phản hồi và parse body JSON theo cấu trúc `ApiResponse<T>` (`success`, `message`, `data`). 5) Truy vấn lại DB và kiểm tra spy SignalR/FCM/SMTP: Kiểm tra số dòng `IsRead=false` còn lại của từng UserId trong bảng `Notifications`. 6) Lưu bằng chứng kiểm thử đã che (mask) chuỗi JWT, device token và địa chỉ email nhạy cảm. |
| 7 | **Dữ liệu để kiểm thử** | Actor: UserId=0 (MEMBER); Request: `PUT /api/notifications/read-all`; Seed: DB chỉ có dữ liệu của User 2001. |
| 8 | **Kết quả mong đợi** | HTTP 200 OK; `data=0`, không ảnh hưởng dữ liệu User 2001. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationsController.MarkAllAsRead; NotificationApplicationService.MarkAllAsReadAsync. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 170. NOT-INBOX-0170 — PUT /api/notifications/read-all — Gửi kèm JSON body giả mạo userId khác vào read-all [NOT-INBOX-0170]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 170 |
| 2 | **ID/Mã kiểm thử** | NOT-INBOX-0170 |
| 3 | **Tên kiểm thử** | PUT /api/notifications/read-all — Gửi kèm JSON body giả mạo userId khác vào read-all [NOT-INBOX-0170] |
| 4 | **Mô tả kiểm thử** | Xác minh hành vi đánh dấu đọc hàng loạt (`MarkAllAsReadAsync`) khi: Gửi kèm JSON body giả mạo userId khác vào read-all. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho NotificationService (ASP.NET Core 8 TestServer/Kestrel); SQL database riêng (NotificationDbContext) được reset sạch trước mỗi case; JWT Bearer cấu hình Issuer='JamesThewApi-Test', Audience='JamesThewClient-Test', ClockSkew=00:00:00, khóa ký đối xứng >= 32 byte chỉ dùng cho QA; SignalR IHubContext<NotificationsHub>, IFirebaseMessagingTransport và IEmailDispatcher gắn spy/stub kiểm soát được; tuyệt đối không dùng credential production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp dữ liệu nền: User 2001 (1 unread), User 2002 (5 unread); gửi body `{"userId":2002}`. 2) Thiết lập header xác thực cho request: Authorization: Bearer <JWT UserId=2001, Role=MEMBER>; chụp snapshot bảng Notifications/DeviceTokens/Schedules trước thao tác. 3) Gửi HTTP request `PUT /api/notifications/read-all` với dữ liệu: Body `{"userId":2002}`. 4) Thu thập HTTP status code, header phản hồi và parse body JSON theo cấu trúc `ApiResponse<T>` (`success`, `message`, `data`). 5) Truy vấn lại DB và kiểm tra spy SignalR/FCM/SMTP: Kiểm tra số dòng `IsRead=false` còn lại của từng UserId trong bảng `Notifications`. 6) Lưu bằng chứng kiểm thử đã che (mask) chuỗi JWT, device token và địa chỉ email nhạy cảm. |
| 7 | **Dữ liệu để kiểm thử** | Actor: UserId=2001 (MEMBER); Request: `PUT /api/notifications/read-all`; Seed: User 2001 (1 unread), User 2002 (5 unread); gửi body `{"userId":2002}`. |
| 8 | **Kết quả mong đợi** | HTTP 200 OK (`data=1`); server chỉ lấy `userId` từ JWT (2001), 5 dòng của User 2002 không bị sửa. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationsController.MarkAllAsRead; NotificationApplicationService.MarkAllAsReadAsync. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 171. NOT-INBOX-0171 — PUT /api/notifications/read-all — Hai request PUT /read-all chạy đồng thời trên cùng User 2001 [NOT-INBOX-0171]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 171 |
| 2 | **ID/Mã kiểm thử** | NOT-INBOX-0171 |
| 3 | **Tên kiểm thử** | PUT /api/notifications/read-all — Hai request PUT /read-all chạy đồng thời trên cùng User 2001 [NOT-INBOX-0171] |
| 4 | **Mô tả kiểm thử** | Xác minh hành vi đánh dấu đọc hàng loạt (`MarkAllAsReadAsync`) khi: Hai request PUT /read-all chạy đồng thời trên cùng User 2001. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho NotificationService (ASP.NET Core 8 TestServer/Kestrel); SQL database riêng (NotificationDbContext) được reset sạch trước mỗi case; JWT Bearer cấu hình Issuer='JamesThewApi-Test', Audience='JamesThewClient-Test', ClockSkew=00:00:00, khóa ký đối xứng >= 32 byte chỉ dùng cho QA; SignalR IHubContext<NotificationsHub>, IFirebaseMessagingTransport và IEmailDispatcher gắn spy/stub kiểm soát được; tuyệt đối không dùng credential production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp dữ liệu nền: 10 unread; bắn 2 request `PUT /read-all` song song. 2) Thiết lập header xác thực cho request: Authorization: Bearer <JWT UserId=2001, Role=MEMBER>; chụp snapshot bảng Notifications/DeviceTokens/Schedules trước thao tác. 3) Gửi HTTP request `PUT /api/notifications/read-all` với dữ liệu: Không có body. 4) Thu thập HTTP status code, header phản hồi và parse body JSON theo cấu trúc `ApiResponse<T>` (`success`, `message`, `data`). 5) Truy vấn lại DB và kiểm tra spy SignalR/FCM/SMTP: Kiểm tra số dòng `IsRead=false` còn lại của từng UserId trong bảng `Notifications`. 6) Lưu bằng chứng kiểm thử đã che (mask) chuỗi JWT, device token và địa chỉ email nhạy cảm. |
| 7 | **Dữ liệu để kiểm thử** | Actor: UserId=2001 (MEMBER); Request: `PUT /api/notifications/read-all`; Seed: 10 unread; bắn 2 request `PUT /read-all` song song. |
| 8 | **Kết quả mong đợi** | Cả hai request hoàn tất HTTP 200 OK không lỗi 500; trạng thái cuối cùng toàn bộ 10 dòng `IsRead=true`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationsController.MarkAllAsRead; NotificationApplicationService.MarkAllAsReadAsync. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 172. NOT-INBOX-0172 — PUT /api/notifications/read-all — Hai user khác nhau gọi PUT /read-all đồng thời [NOT-INBOX-0172]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 172 |
| 2 | **ID/Mã kiểm thử** | NOT-INBOX-0172 |
| 3 | **Tên kiểm thử** | PUT /api/notifications/read-all — Hai user khác nhau gọi PUT /read-all đồng thời [NOT-INBOX-0172] |
| 4 | **Mô tả kiểm thử** | Xác minh hành vi đánh dấu đọc hàng loạt (`MarkAllAsReadAsync`) khi: Hai user khác nhau gọi PUT /read-all đồng thời. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho NotificationService (ASP.NET Core 8 TestServer/Kestrel); SQL database riêng (NotificationDbContext) được reset sạch trước mỗi case; JWT Bearer cấu hình Issuer='JamesThewApi-Test', Audience='JamesThewClient-Test', ClockSkew=00:00:00, khóa ký đối xứng >= 32 byte chỉ dùng cho QA; SignalR IHubContext<NotificationsHub>, IFirebaseMessagingTransport và IEmailDispatcher gắn spy/stub kiểm soát được; tuyệt đối không dùng credential production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp dữ liệu nền: User 2001 (6 unread) và User 2002 (9 unread) gọi song song. 2) Thiết lập header xác thực cho request: Authorization: Bearer <JWT UserId=2001, Role=MEMBER>; chụp snapshot bảng Notifications/DeviceTokens/Schedules trước thao tác. 3) Gửi HTTP request `PUT /api/notifications/read-all` với dữ liệu: Không có body. 4) Thu thập HTTP status code, header phản hồi và parse body JSON theo cấu trúc `ApiResponse<T>` (`success`, `message`, `data`). 5) Truy vấn lại DB và kiểm tra spy SignalR/FCM/SMTP: Kiểm tra số dòng `IsRead=false` còn lại của từng UserId trong bảng `Notifications`. 6) Lưu bằng chứng kiểm thử đã che (mask) chuỗi JWT, device token và địa chỉ email nhạy cảm. |
| 7 | **Dữ liệu để kiểm thử** | Actor: UserId=2001 (MEMBER); Request: `PUT /api/notifications/read-all`; Seed: User 2001 (6 unread) và User 2002 (9 unread) gọi song song. |
| 8 | **Kết quả mong đợi** | User 2001 nhận `data=6`, User 2002 nhận `data=9`; cả hai hộp thư về `0` unread chính xác. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationsController.MarkAllAsRead; NotificationApplicationService.MarkAllAsReadAsync. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 173. NOT-INBOX-0173 — GET /api/notifications/read-all — Sai HTTP method: dùng GET /api/notifications/read-all [NOT-INBOX-0173]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 173 |
| 2 | **ID/Mã kiểm thử** | NOT-INBOX-0173 |
| 3 | **Tên kiểm thử** | GET /api/notifications/read-all — Sai HTTP method: dùng GET /api/notifications/read-all [NOT-INBOX-0173] |
| 4 | **Mô tả kiểm thử** | Xác minh hành vi đánh dấu đọc hàng loạt (`MarkAllAsReadAsync`) khi: Sai HTTP method: dùng GET /api/notifications/read-all. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho NotificationService (ASP.NET Core 8 TestServer/Kestrel); SQL database riêng (NotificationDbContext) được reset sạch trước mỗi case; JWT Bearer cấu hình Issuer='JamesThewApi-Test', Audience='JamesThewClient-Test', ClockSkew=00:00:00, khóa ký đối xứng >= 32 byte chỉ dùng cho QA; SignalR IHubContext<NotificationsHub>, IFirebaseMessagingTransport và IEmailDispatcher gắn spy/stub kiểm soát được; tuyệt đối không dùng credential production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp dữ liệu nền: 3 unread. 2) Thiết lập header xác thực cho request: Authorization: Bearer <JWT UserId=2001, Role=MEMBER>; chụp snapshot bảng Notifications/DeviceTokens/Schedules trước thao tác. 3) Gửi HTTP request `GET /api/notifications/read-all` với dữ liệu: Không có body. 4) Thu thập HTTP status code, header phản hồi và parse body JSON theo cấu trúc `ApiResponse<T>` (`success`, `message`, `data`). 5) Truy vấn lại DB và kiểm tra spy SignalR/FCM/SMTP: Kiểm tra số dòng `IsRead=false` còn lại của từng UserId trong bảng `Notifications`. 6) Lưu bằng chứng kiểm thử đã che (mask) chuỗi JWT, device token và địa chỉ email nhạy cảm. |
| 7 | **Dữ liệu để kiểm thử** | Actor: UserId=2001 (MEMBER); Request: `GET /api/notifications/read-all`; Seed: 3 unread. |
| 8 | **Kết quả mong đợi** | HTTP 405 Method Not Allowed (hoặc không khớp route `{id:int}`); dữ liệu giữ `IsRead=false`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationsController.MarkAllAsRead; NotificationApplicationService.MarkAllAsReadAsync. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 174. NOT-INBOX-0174 — POST /api/notifications/read-all — Sai HTTP method: dùng POST /api/notifications/read-all [NOT-INBOX-0174]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 174 |
| 2 | **ID/Mã kiểm thử** | NOT-INBOX-0174 |
| 3 | **Tên kiểm thử** | POST /api/notifications/read-all — Sai HTTP method: dùng POST /api/notifications/read-all [NOT-INBOX-0174] |
| 4 | **Mô tả kiểm thử** | Xác minh hành vi đánh dấu đọc hàng loạt (`MarkAllAsReadAsync`) khi: Sai HTTP method: dùng POST /api/notifications/read-all. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho NotificationService (ASP.NET Core 8 TestServer/Kestrel); SQL database riêng (NotificationDbContext) được reset sạch trước mỗi case; JWT Bearer cấu hình Issuer='JamesThewApi-Test', Audience='JamesThewClient-Test', ClockSkew=00:00:00, khóa ký đối xứng >= 32 byte chỉ dùng cho QA; SignalR IHubContext<NotificationsHub>, IFirebaseMessagingTransport và IEmailDispatcher gắn spy/stub kiểm soát được; tuyệt đối không dùng credential production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp dữ liệu nền: 3 unread. 2) Thiết lập header xác thực cho request: Authorization: Bearer <JWT UserId=2001, Role=MEMBER>; chụp snapshot bảng Notifications/DeviceTokens/Schedules trước thao tác. 3) Gửi HTTP request `POST /api/notifications/read-all` với dữ liệu: Không có body. 4) Thu thập HTTP status code, header phản hồi và parse body JSON theo cấu trúc `ApiResponse<T>` (`success`, `message`, `data`). 5) Truy vấn lại DB và kiểm tra spy SignalR/FCM/SMTP: Kiểm tra số dòng `IsRead=false` còn lại của từng UserId trong bảng `Notifications`. 6) Lưu bằng chứng kiểm thử đã che (mask) chuỗi JWT, device token và địa chỉ email nhạy cảm. |
| 7 | **Dữ liệu để kiểm thử** | Actor: UserId=2001 (MEMBER); Request: `POST /api/notifications/read-all`; Seed: 3 unread. |
| 8 | **Kết quả mong đợi** | HTTP 405 Method Not Allowed; dữ liệu giữ `IsRead=false`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationsController.MarkAllAsRead; NotificationApplicationService.MarkAllAsReadAsync. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 175. NOT-INBOX-0175 — DELETE /api/notifications/read-all — Sai HTTP method: dùng DELETE /api/notifications/read-all [NOT-INBOX-0175]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 175 |
| 2 | **ID/Mã kiểm thử** | NOT-INBOX-0175 |
| 3 | **Tên kiểm thử** | DELETE /api/notifications/read-all — Sai HTTP method: dùng DELETE /api/notifications/read-all [NOT-INBOX-0175] |
| 4 | **Mô tả kiểm thử** | Xác minh hành vi đánh dấu đọc hàng loạt (`MarkAllAsReadAsync`) khi: Sai HTTP method: dùng DELETE /api/notifications/read-all. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho NotificationService (ASP.NET Core 8 TestServer/Kestrel); SQL database riêng (NotificationDbContext) được reset sạch trước mỗi case; JWT Bearer cấu hình Issuer='JamesThewApi-Test', Audience='JamesThewClient-Test', ClockSkew=00:00:00, khóa ký đối xứng >= 32 byte chỉ dùng cho QA; SignalR IHubContext<NotificationsHub>, IFirebaseMessagingTransport và IEmailDispatcher gắn spy/stub kiểm soát được; tuyệt đối không dùng credential production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp dữ liệu nền: 3 unread. 2) Thiết lập header xác thực cho request: Authorization: Bearer <JWT UserId=2001, Role=MEMBER>; chụp snapshot bảng Notifications/DeviceTokens/Schedules trước thao tác. 3) Gửi HTTP request `DELETE /api/notifications/read-all` với dữ liệu: Không có body. 4) Thu thập HTTP status code, header phản hồi và parse body JSON theo cấu trúc `ApiResponse<T>` (`success`, `message`, `data`). 5) Truy vấn lại DB và kiểm tra spy SignalR/FCM/SMTP: Kiểm tra số dòng `IsRead=false` còn lại của từng UserId trong bảng `Notifications`. 6) Lưu bằng chứng kiểm thử đã che (mask) chuỗi JWT, device token và địa chỉ email nhạy cảm. |
| 7 | **Dữ liệu để kiểm thử** | Actor: UserId=2001 (MEMBER); Request: `DELETE /api/notifications/read-all`; Seed: 3 unread. |
| 8 | **Kết quả mong đợi** | HTTP 405 Method Not Allowed; không xóa bản ghi nào. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationsController.MarkAllAsRead; NotificationApplicationService.MarkAllAsReadAsync. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 176. NOT-INBOX-0176 — PATCH /api/notifications/read-all — Sai HTTP method: dùng PATCH /api/notifications/read-all [NOT-INBOX-0176]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 176 |
| 2 | **ID/Mã kiểm thử** | NOT-INBOX-0176 |
| 3 | **Tên kiểm thử** | PATCH /api/notifications/read-all — Sai HTTP method: dùng PATCH /api/notifications/read-all [NOT-INBOX-0176] |
| 4 | **Mô tả kiểm thử** | Xác minh hành vi đánh dấu đọc hàng loạt (`MarkAllAsReadAsync`) khi: Sai HTTP method: dùng PATCH /api/notifications/read-all. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho NotificationService (ASP.NET Core 8 TestServer/Kestrel); SQL database riêng (NotificationDbContext) được reset sạch trước mỗi case; JWT Bearer cấu hình Issuer='JamesThewApi-Test', Audience='JamesThewClient-Test', ClockSkew=00:00:00, khóa ký đối xứng >= 32 byte chỉ dùng cho QA; SignalR IHubContext<NotificationsHub>, IFirebaseMessagingTransport và IEmailDispatcher gắn spy/stub kiểm soát được; tuyệt đối không dùng credential production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp dữ liệu nền: 3 unread. 2) Thiết lập header xác thực cho request: Authorization: Bearer <JWT UserId=2001, Role=MEMBER>; chụp snapshot bảng Notifications/DeviceTokens/Schedules trước thao tác. 3) Gửi HTTP request `PATCH /api/notifications/read-all` với dữ liệu: Không có body. 4) Thu thập HTTP status code, header phản hồi và parse body JSON theo cấu trúc `ApiResponse<T>` (`success`, `message`, `data`). 5) Truy vấn lại DB và kiểm tra spy SignalR/FCM/SMTP: Kiểm tra số dòng `IsRead=false` còn lại của từng UserId trong bảng `Notifications`. 6) Lưu bằng chứng kiểm thử đã che (mask) chuỗi JWT, device token và địa chỉ email nhạy cảm. |
| 7 | **Dữ liệu để kiểm thử** | Actor: UserId=2001 (MEMBER); Request: `PATCH /api/notifications/read-all`; Seed: 3 unread. |
| 8 | **Kết quả mong đợi** | HTTP 405 Method Not Allowed; dữ liệu không đổi. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationsController.MarkAllAsRead; NotificationApplicationService.MarkAllAsReadAsync. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 177. NOT-INBOX-0177 — PUT /api/notifications/read-all — Kiểm tra chuỗi chuyển trạng thái unread-count trước và sau read-all [NOT-INBOX-0177]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 177 |
| 2 | **ID/Mã kiểm thử** | NOT-INBOX-0177 |
| 3 | **Tên kiểm thử** | PUT /api/notifications/read-all — Kiểm tra chuỗi chuyển trạng thái unread-count trước và sau read-all [NOT-INBOX-0177] |
| 4 | **Mô tả kiểm thử** | Xác minh hành vi đánh dấu đọc hàng loạt (`MarkAllAsReadAsync`) khi: Kiểm tra chuỗi chuyển trạng thái unread-count trước và sau read-all. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho NotificationService (ASP.NET Core 8 TestServer/Kestrel); SQL database riêng (NotificationDbContext) được reset sạch trước mỗi case; JWT Bearer cấu hình Issuer='JamesThewApi-Test', Audience='JamesThewClient-Test', ClockSkew=00:00:00, khóa ký đối xứng >= 32 byte chỉ dùng cho QA; SignalR IHubContext<NotificationsHub>, IFirebaseMessagingTransport và IEmailDispatcher gắn spy/stub kiểm soát được; tuyệt đối không dùng credential production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp dữ liệu nền: 9 unread -> GET `/unread-count` (`9`) -> PUT `/read-all` (`9`) -> GET `/unread-count` (`0`). 2) Thiết lập header xác thực cho request: Authorization: Bearer <JWT UserId=2001, Role=MEMBER>; chụp snapshot bảng Notifications/DeviceTokens/Schedules trước thao tác. 3) Gửi HTTP request `PUT /api/notifications/read-all` với dữ liệu: Không có body. 4) Thu thập HTTP status code, header phản hồi và parse body JSON theo cấu trúc `ApiResponse<T>` (`success`, `message`, `data`). 5) Truy vấn lại DB và kiểm tra spy SignalR/FCM/SMTP: Kiểm tra số dòng `IsRead=false` còn lại của từng UserId trong bảng `Notifications`. 6) Lưu bằng chứng kiểm thử đã che (mask) chuỗi JWT, device token và địa chỉ email nhạy cảm. |
| 7 | **Dữ liệu để kiểm thử** | Actor: UserId=2001 (MEMBER); Request: `PUT /api/notifications/read-all`; Seed: 9 unread -> GET `/unread-count` (`9`) -> PUT `/read-all` (`9`) -> GET `/unread-count` (`0`). |
| 8 | **Kết quả mong đợi** | Chuỗi trạng thái chuyển tiếp chính xác `9 -> 0`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationsController.MarkAllAsRead; NotificationApplicationService.MarkAllAsReadAsync. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 178. NOT-INBOX-0178 — PUT /api/notifications/read-all — Thứ tự danh sách GET /api/notifications không bị xáo trộn sau read-all [NOT-INBOX-0178]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 178 |
| 2 | **ID/Mã kiểm thử** | NOT-INBOX-0178 |
| 3 | **Tên kiểm thử** | PUT /api/notifications/read-all — Thứ tự danh sách GET /api/notifications không bị xáo trộn sau read-all [NOT-INBOX-0178] |
| 4 | **Mô tả kiểm thử** | Xác minh hành vi đánh dấu đọc hàng loạt (`MarkAllAsReadAsync`) khi: Thứ tự danh sách GET /api/notifications không bị xáo trộn sau read-all. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho NotificationService (ASP.NET Core 8 TestServer/Kestrel); SQL database riêng (NotificationDbContext) được reset sạch trước mỗi case; JWT Bearer cấu hình Issuer='JamesThewApi-Test', Audience='JamesThewClient-Test', ClockSkew=00:00:00, khóa ký đối xứng >= 32 byte chỉ dùng cho QA; SignalR IHubContext<NotificationsHub>, IFirebaseMessagingTransport và IEmailDispatcher gắn spy/stub kiểm soát được; tuyệt đối không dùng credential production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp dữ liệu nền: 5 unread theo thứ tự T1..T5 -> `read-all` -> `GET /api/notifications`. 2) Thiết lập header xác thực cho request: Authorization: Bearer <JWT UserId=2001, Role=MEMBER>; chụp snapshot bảng Notifications/DeviceTokens/Schedules trước thao tác. 3) Gửi HTTP request `PUT /api/notifications/read-all` với dữ liệu: Không có body. 4) Thu thập HTTP status code, header phản hồi và parse body JSON theo cấu trúc `ApiResponse<T>` (`success`, `message`, `data`). 5) Truy vấn lại DB và kiểm tra spy SignalR/FCM/SMTP: Kiểm tra số dòng `IsRead=false` còn lại của từng UserId trong bảng `Notifications`. 6) Lưu bằng chứng kiểm thử đã che (mask) chuỗi JWT, device token và địa chỉ email nhạy cảm. |
| 7 | **Dữ liệu để kiểm thử** | Actor: UserId=2001 (MEMBER); Request: `PUT /api/notifications/read-all`; Seed: 5 unread theo thứ tự T1..T5 -> `read-all` -> `GET /api/notifications`. |
| 8 | **Kết quả mong đợi** | Danh sách trả đủ 5 mục vẫn giữ nguyên thứ tự `T5..T1` với `isRead=true`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationsController.MarkAllAsRead; NotificationApplicationService.MarkAllAsReadAsync. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 179. NOT-INBOX-0179 — PUT /api/notifications/read-all — Cập nhật đồng nhất cả thông báo legacy và thông báo realtime mới trong một lần gọi [NOT-INBOX-0179]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 179 |
| 2 | **ID/Mã kiểm thử** | NOT-INBOX-0179 |
| 3 | **Tên kiểm thử** | PUT /api/notifications/read-all — Cập nhật đồng nhất cả thông báo legacy và thông báo realtime mới trong một lần gọi [NOT-INBOX-0179] |
| 4 | **Mô tả kiểm thử** | Xác minh hành vi đánh dấu đọc hàng loạt (`MarkAllAsReadAsync`) khi: Cập nhật đồng nhất cả thông báo legacy và thông báo realtime mới trong một lần gọi. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho NotificationService (ASP.NET Core 8 TestServer/Kestrel); SQL database riêng (NotificationDbContext) được reset sạch trước mỗi case; JWT Bearer cấu hình Issuer='JamesThewApi-Test', Audience='JamesThewClient-Test', ClockSkew=00:00:00, khóa ký đối xứng >= 32 byte chỉ dùng cho QA; SignalR IHubContext<NotificationsHub>, IFirebaseMessagingTransport và IEmailDispatcher gắn spy/stub kiểm soát được; tuyệt đối không dùng credential production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp dữ liệu nền: 2 unread `legacy:*` + 3 unread `recipe.published:*`. 2) Thiết lập header xác thực cho request: Authorization: Bearer <JWT UserId=2001, Role=MEMBER>; chụp snapshot bảng Notifications/DeviceTokens/Schedules trước thao tác. 3) Gửi HTTP request `PUT /api/notifications/read-all` với dữ liệu: Không có body. 4) Thu thập HTTP status code, header phản hồi và parse body JSON theo cấu trúc `ApiResponse<T>` (`success`, `message`, `data`). 5) Truy vấn lại DB và kiểm tra spy SignalR/FCM/SMTP: Kiểm tra số dòng `IsRead=false` còn lại của từng UserId trong bảng `Notifications`. 6) Lưu bằng chứng kiểm thử đã che (mask) chuỗi JWT, device token và địa chỉ email nhạy cảm. |
| 7 | **Dữ liệu để kiểm thử** | Actor: UserId=2001 (MEMBER); Request: `PUT /api/notifications/read-all`; Seed: 2 unread `legacy:*` + 3 unread `recipe.published:*`. |
| 8 | **Kết quả mong đợi** | HTTP 200 OK; `data=5`, cả 5 dòng chuyển `IsRead=true`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationsController.MarkAllAsRead; NotificationApplicationService.MarkAllAsReadAsync. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 180. NOT-INBOX-0180 — PUT /api/notifications/read-all — Xử lý lỗi khi kết nối SQL bị ngắt đúng lúc SaveChangesAsync trong read-all [NOT-INBOX-0180]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 180 |
| 2 | **ID/Mã kiểm thử** | NOT-INBOX-0180 |
| 3 | **Tên kiểm thử** | PUT /api/notifications/read-all — Xử lý lỗi khi kết nối SQL bị ngắt đúng lúc SaveChangesAsync trong read-all [NOT-INBOX-0180] |
| 4 | **Mô tả kiểm thử** | Xác minh hành vi đánh dấu đọc hàng loạt (`MarkAllAsReadAsync`) khi: Xử lý lỗi khi kết nối SQL bị ngắt đúng lúc SaveChangesAsync trong read-all. |
| 5 | **Môi trường kiểm thử** | Môi trường QA tích hợp cô lập cho NotificationService (ASP.NET Core 8 TestServer/Kestrel); SQL database riêng (NotificationDbContext) được reset sạch trước mỗi case; JWT Bearer cấu hình Issuer='JamesThewApi-Test', Audience='JamesThewClient-Test', ClockSkew=00:00:00, khóa ký đối xứng >= 32 byte chỉ dùng cho QA; SignalR IHubContext<NotificationsHub>, IFirebaseMessagingTransport và IEmailDispatcher gắn spy/stub kiểm soát được; tuyệt đối không dùng credential production. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp dữ liệu nền: 4 unread; giả lập lỗi DbContext.SaveChangesAsync ném DbUpdateException. 2) Thiết lập header xác thực cho request: Authorization: Bearer <JWT UserId=2001, Role=MEMBER>; chụp snapshot bảng Notifications/DeviceTokens/Schedules trước thao tác. 3) Gửi HTTP request `PUT /api/notifications/read-all` với dữ liệu: Không có body. 4) Thu thập HTTP status code, header phản hồi và parse body JSON theo cấu trúc `ApiResponse<T>` (`success`, `message`, `data`). 5) Truy vấn lại DB và kiểm tra spy SignalR/FCM/SMTP: Kiểm tra số dòng `IsRead=false` còn lại của từng UserId trong bảng `Notifications`. 6) Lưu bằng chứng kiểm thử đã che (mask) chuỗi JWT, device token và địa chỉ email nhạy cảm. |
| 7 | **Dữ liệu để kiểm thử** | Actor: UserId=2001 (MEMBER); Request: `PUT /api/notifications/read-all`; Seed: 4 unread; giả lập lỗi DbContext.SaveChangesAsync ném DbUpdateException. |
| 8 | **Kết quả mong đợi** | Không trả HTTP 200 thành công giả; transaction không ghi nhận trạng thái sai lệch một phần. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationsController.MarkAllAsRead; NotificationApplicationService.MarkAllAsReadAsync. Thiết kế test case chi tiết; chưa chạy thực tế. |
