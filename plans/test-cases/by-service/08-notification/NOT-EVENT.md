# NOT-EVENT — Xử lý Integration Events, Fanout Pub/Sub, RabbitMQ ACK/NACK/DLQ, SMTP & Legacy Import

- **Service:** `08-notification` — Notification, Firebase Push, Email SMTP & SignalR
- **Phạm vi API / Worker / Hub:** Topic `jamesthew.events` -> `jamesthew.notification.queue` (8 routing keys: `subscription.activated`, `subscription.expired`, `contest.created`, `contest.announced`, `contest.vote.casted`, `recipe.published`, `tip.published`, `feedback.submitted`); Fanout `jamesthew.chef.recipe.fanout` -> `VipWebNotifQueue` + `VipEmailNotifQueue`; DLX `jamesthew.notification.dead` -> `jamesthew.notification.dead.queue`; `EmailDispatcher`; `LegacyNotificationImporter`
- **Mã nguồn đối chiếu:** `services/notification/Services/NotificationEventProcessor.cs`, `services/notification/Messaging/RabbitMqNotificationWorker.cs`, `services/notification/Services/EmailDispatcher.cs`, `services/notification/Data/LegacyNotificationImporter.cs`
- **Fixture chuẩn:** Envelope v1 (`IntegrationEventEnvelope<T>`) & direct legacy DTO JSON; filtered unique index `[EventKey] IS NOT NULL`; fake RabbitMQ `IChannel` ghi nhận `BasicAckAsync` / `BasicNackAsync(requeue)`; SMTP HTML-encoding spy và Legacy SQL connection fixture.
- **Tổng số test case:** **360** (`Critical`: 65 · `Major`: 172 · `Minor`: 123)
- **Trạng thái thực thi:** Tất cả `Untested` — giữ trống `Kết quả thực tế`, `Người thực hiện`, `Ngày thực hiện` cho đến khi QA thực thi trên bản build mục tiêu.

## Danh sách nhanh

| STT | ID/Mã kiểm thử | Tên kiểm thử | Mức độ ưu tiên | Đánh giá |
|---:|---|---|---|---|
| 1 | `NOT-EVENT-0001` | Event subscription.activated — Tạo mới NotificationRecipient cho User chưa từng có trong DB với gói MONTHLY ($10.00) [NOT-EVENT-0001] | Critical | Untested |
| 2 | `NOT-EVENT-0002` | Event subscription.activated — Tạo mới NotificationRecipient với gói YEARLY ($100.00) hiển thị đúng định dạng tiền tệ [NOT-EVENT-0002] | Critical | Untested |
| 3 | `NOT-EVENT-0003` | Event subscription.activated — Cập nhật lại Recipient đã tồn tại (gia hạn từ FREE/hết hạn lên VIP active) [NOT-EVENT-0003] | Critical | Untested |
| 4 | `NOT-EVENT-0004` | Event subscription.activated — Cập nhật địa chỉ Email mới khi người dùng đổi email trước lúc gia hạn [NOT-EVENT-0004] | Major | Untested |
| 5 | `NOT-EVENT-0005` | Event subscription.activated — Sự kiện có EndDate đã ở quá khứ (sự kiện trễ từ hàng đợi cũ) -> gán IsActive = false [NOT-EVENT-0005] | Major | Untested |
| 6 | `NOT-EVENT-0006` | Event subscription.activated — Sự kiện có EndDate đúng bằng UtcNow -> gán IsActive = false tại biên [NOT-EVENT-0006] | Minor | Untested |
| 7 | `NOT-EVENT-0007` | Event subscription.activated — Chuẩn hóa EndDate có DateTimeKind.Unspecified thành UTC chính xác [NOT-EVENT-0007] | Major | Untested |
| 8 | `NOT-EVENT-0008` | Event subscription.activated — Chuẩn hóa EndDate có DateTimeKind.Local sang UniversalTime [NOT-EVENT-0008] | Major | Untested |
| 9 | `NOT-EVENT-0009` | Event subscription.activated — Định dạng EventKey chuẩn `subscription.activated:{UserId}:{Timestamp.Ticks}` [NOT-EVENT-0009] | Major | Untested |
| 10 | `NOT-EVENT-0010` | Event subscription.activated — Idempotency khi RabbitMQ phát lặp cùng một sự kiện kích hoạt 2 lần [NOT-EVENT-0010] | Critical | Untested |
| 11 | `NOT-EVENT-0011` | Event subscription.activated — Người dùng gia hạn lần 2 ở thời điểm mới (Timestamp.Ticks khác) vẫn nhận thông báo chào mừng mới [NOT-EVENT-0011] | Major | Untested |
| 12 | `NOT-EVENT-0012` | Event subscription.activated — Deserialize thành công định dạng IntegrationEventEnvelope v1 camelCase [NOT-EVENT-0012] | Major | Untested |
| 13 | `NOT-EVENT-0013` | Event subscription.activated — Deserialize thành công định dạng IntegrationEventEnvelope PascalCase Payload [NOT-EVENT-0013] | Major | Untested |
| 14 | `NOT-EVENT-0014` | Event subscription.activated — Deserialize tương thích ngược payload DTO trực tiếp không bọc envelope [NOT-EVENT-0014] | Major | Untested |
| 15 | `NOT-EVENT-0015` | Event subscription.activated — Mã hóa HTML chống XSS trên PlanType trong email kích hoạt [NOT-EVENT-0015] | Critical | Untested |
| 16 | `NOT-EVENT-0016` | Event subscription.activated — Khi SMTP chưa cấu hình -> vẫn lưu Recipient, lưu Notification và bắn SignalR/FCM bình thường [NOT-EVENT-0016] | Major | Untested |
| 17 | `NOT-EVENT-0017` | Event subscription.activated — Khi SMTP ném SmtpException (server mail sập) -> consumer vẫn hoàn tất không làm rơi thông báo in-app [NOT-EVENT-0017] | Critical | Untested |
| 18 | `NOT-EVENT-0018` | Event subscription.activated — Đẩy SignalR `notificationReceived` vào đúng group `'2001'` khi kích hoạt gói [NOT-EVENT-0018] | Major | Untested |
| 19 | `NOT-EVENT-0019` | Event subscription.activated — Đẩy FCM push tới toàn bộ thiết bị đã đăng ký của User 2001 ngay khi lên VIP [NOT-EVENT-0019] | Major | Untested |
| 20 | `NOT-EVENT-0020` | Event subscription.activated — Sau khi nhận `subscription.activated`, User 2001 tự động lọt vào danh sách nhận công thức mới của Chef [NOT-EVENT-0020] | Critical | Untested |
| 21 | `NOT-EVENT-0021` | Event subscription.activated — Biên dữ liệu kích hoạt gói #1: Amount = 0.00 (gói dùng thử miễn phí) [NOT-EVENT-0021] | Major | Untested |
| 22 | `NOT-EVENT-0022` | Event subscription.activated — Biên dữ liệu kích hoạt gói #2: Amount thập phân lẻ 9.99 [NOT-EVENT-0022] | Major | Untested |
| 23 | `NOT-EVENT-0023` | Event subscription.activated — Biên dữ liệu kích hoạt gói #3: Amount hàng nghìn có dấu phẩy `$1,234.50` theo `:N2` [NOT-EVENT-0023] | Major | Untested |
| 24 | `NOT-EVENT-0024` | Event subscription.activated — Biên dữ liệu kích hoạt gói #4: PlanType chữ thường `'monthly'` [NOT-EVENT-0024] | Major | Untested |
| 25 | `NOT-EVENT-0025` | Event subscription.activated — Biên dữ liệu kích hoạt gói #5: PlanType `'ANNUAL'` [NOT-EVENT-0025] | Major | Untested |
| 26 | `NOT-EVENT-0026` | Event subscription.activated — Biên dữ liệu kích hoạt gói #6: Thời hạn ngắn 1 ngày còn hiệu lực [NOT-EVENT-0026] | Major | Untested |
| 27 | `NOT-EVENT-0027` | Event subscription.activated — Biên dữ liệu kích hoạt gói #7: Thời hạn quý 90 ngày [NOT-EVENT-0027] | Major | Untested |
| 28 | `NOT-EVENT-0028` | Event subscription.activated — Biên dữ liệu kích hoạt gói #8: Gia hạn gộp 2 năm (730 ngày) [NOT-EVENT-0028] | Major | Untested |
| 29 | `NOT-EVENT-0029` | Event subscription.activated — Biên dữ liệu kích hoạt gói #9: PlanType chứa ký tự `&` được HTML-encode thành `&amp;` trong email [NOT-EVENT-0029] | Major | Untested |
| 30 | `NOT-EVENT-0030` | Event subscription.activated — Biên dữ liệu kích hoạt gói #10: PlanType chứa dấu ngoặc kép được HTML-encode an toàn [NOT-EVENT-0030] | Major | Untested |
| 31 | `NOT-EVENT-0031` | Event subscription.activated — Biên dữ liệu kích hoạt gói #11: Tài khoản từng là ADMIN trong Recipients khi mua gói chuyển Role projection sang MEMBER [NOT-EVENT-0031] | Major | Untested |
| 32 | `NOT-EVENT-0032` | Event subscription.activated — Biên dữ liệu kích hoạt gói #12: User chưa đăng ký FCM token nào -> FCM bỏ qua êm ái, In-App + SignalR vẫn thành công [NOT-EVENT-0032] | Major | Untested |
| 33 | `NOT-EVENT-0033` | Event subscription.activated — Biên dữ liệu kích hoạt gói #13: Email người nhận rỗng `""` -> SMTP tự bỏ qua không crash MailMessage [NOT-EVENT-0033] | Minor | Untested |
| 34 | `NOT-EVENT-0034` | Event subscription.activated — Biên dữ liệu kích hoạt gói #14: Kiểm tra `UpdatedAt` của NotificationRecipient được gán mốc UtcNow mới nhất [NOT-EVENT-0034] | Minor | Untested |
| 35 | `NOT-EVENT-0035` | Event subscription.activated — Biên dữ liệu kích hoạt gói #15: Kiểm tra `IsRead` của thông báo chào mừng khởi tạo bằng `false` [NOT-EVENT-0035] | Minor | Untested |
| 36 | `NOT-EVENT-0036` | Event subscription.activated — Biên dữ liệu kích hoạt gói #16: Kiểm tra tiêu đề chính xác `'Welcome to Chef James Thew VIP Pass!'` [NOT-EVENT-0036] | Minor | Untested |
| 37 | `NOT-EVENT-0037` | Event subscription.activated — Biên dữ liệu kích hoạt gói #17: Kiểm tra `TargetUrl` chính xác `'/recipes'` [NOT-EVENT-0037] | Minor | Untested |
| 38 | `NOT-EVENT-0038` | Event subscription.activated — Biên dữ liệu kích hoạt gói #18: Hai user khác nhau (2001 và 2002) kích hoạt cùng mốc `Timestamp.Ticks` không xung đột EventKey [NOT-EVENT-0038] | Minor | Untested |
| 39 | `NOT-EVENT-0039` | Event subscription.activated — Biên dữ liệu kích hoạt gói #19: Envelope có thêm trường lạ `extraField` từ phiên bản mới vẫn tương thích đọc bình thường [NOT-EVENT-0039] | Minor | Untested |
| 40 | `NOT-EVENT-0040` | Event subscription.activated — Biên dữ liệu kích hoạt gói #20: Routing key khớp chính xác hằng số `MessagingConstants.RoutingKeys.SubscriptionActivated` [NOT-EVENT-0040] | Minor | Untested |
| 41 | `NOT-EVENT-0041` | Event subscription.expired — Hạ trạng thái IsActive = false cho VIP Member hiện có và tạo thông báo hết hạn [NOT-EVENT-0041] | Critical | Untested |
| 42 | `NOT-EVENT-0042` | Event subscription.expired — UserId chưa tồn tại trong bảng NotificationRecipients -> không văng lỗi, vẫn tạo thông báo hết hạn [NOT-EVENT-0042] | Critical | Untested |
| 43 | `NOT-EVENT-0043` | Event subscription.expired — Sau khi nhận `subscription.expired`, User 2001 không còn nhận thông báo công thức/cuộc thi VIP mới [NOT-EVENT-0043] | Critical | Untested |
| 44 | `NOT-EVENT-0044` | Event subscription.expired — Khử trùng lặp khi phát lại cùng sự kiện `subscription.expired` lần thứ 2 [NOT-EVENT-0044] | Critical | Untested |
| 45 | `NOT-EVENT-0045` | Event subscription.expired — Khử trùng chéo với SubscriptionReminderWorker khi cả hai cùng xử lý một mốc hết hạn [NOT-EVENT-0045] | Critical | Untested |
| 46 | `NOT-EVENT-0046` | Event subscription.expired — Chuẩn hóa ExpiredAt có DateTimeKind.Unspecified thành UTC [NOT-EVENT-0046] | Major | Untested |
| 47 | `NOT-EVENT-0047` | Event subscription.expired — Chuẩn hóa ExpiredAt có DateTimeKind.Local sang UTC [NOT-EVENT-0047] | Major | Untested |
| 48 | `NOT-EVENT-0048` | Event subscription.expired — Đẩy SignalR `notificationReceived` tới group `'2001'` với TargetUrl = '/profile' [NOT-EVENT-0048] | Major | Untested |
| 49 | `NOT-EVENT-0049` | Event subscription.expired — Đẩy FCM push tới thiết bị di động/web của User 2001 khi hết hạn [NOT-EVENT-0049] | Major | Untested |
| 50 | `NOT-EVENT-0050` | Event subscription.expired — Sự kiện `subscription.expired` qua RabbitMQ không tự gọi SMTP gửi trùng email [NOT-EVENT-0050] | Major | Untested |
| 51 | `NOT-EVENT-0051` | Event subscription.expired — Kịch bản hết hạn gói #1 (Envelope v1 camelCase, User 2201) [NOT-EVENT-0051] | Major | Untested |
| 52 | `NOT-EVENT-0052` | Event subscription.expired — Kịch bản hết hạn gói #2 (Envelope PascalCase, User 2202) [NOT-EVENT-0052] | Major | Untested |
| 53 | `NOT-EVENT-0053` | Event subscription.expired — Kịch bản hết hạn gói #3 (Direct legacy JSON DTO, User 2203) [NOT-EVENT-0053] | Major | Untested |
| 54 | `NOT-EVENT-0054` | Event subscription.expired — Kịch bản hết hạn gói #4 (Envelope v1 camelCase, User 2204) [NOT-EVENT-0054] | Major | Untested |
| 55 | `NOT-EVENT-0055` | Event subscription.expired — Kịch bản hết hạn gói #5 (Envelope PascalCase, User 2205) [NOT-EVENT-0055] | Major | Untested |
| 56 | `NOT-EVENT-0056` | Event subscription.expired — Kịch bản hết hạn gói #6 (Direct legacy JSON DTO, User 2206) [NOT-EVENT-0056] | Major | Untested |
| 57 | `NOT-EVENT-0057` | Event subscription.expired — Kịch bản hết hạn gói #7 (Envelope v1 camelCase, User 2207) [NOT-EVENT-0057] | Major | Untested |
| 58 | `NOT-EVENT-0058` | Event subscription.expired — Kịch bản hết hạn gói #8 (Envelope PascalCase, User 2208) [NOT-EVENT-0058] | Major | Untested |
| 59 | `NOT-EVENT-0059` | Event subscription.expired — Kịch bản hết hạn gói #9 (Direct legacy JSON DTO, User 2209) [NOT-EVENT-0059] | Major | Untested |
| 60 | `NOT-EVENT-0060` | Event subscription.expired — Kịch bản hết hạn gói #10 (Envelope v1 camelCase, User 2210) [NOT-EVENT-0060] | Major | Untested |
| 61 | `NOT-EVENT-0061` | Event subscription.expired — Kịch bản hết hạn gói #11 (Envelope PascalCase, User 2211) [NOT-EVENT-0061] | Minor | Untested |
| 62 | `NOT-EVENT-0062` | Event subscription.expired — Kịch bản hết hạn gói #12 (Direct legacy JSON DTO, User 2212) [NOT-EVENT-0062] | Minor | Untested |
| 63 | `NOT-EVENT-0063` | Event subscription.expired — Kịch bản hết hạn gói #13 (Envelope v1 camelCase, User 2213) [NOT-EVENT-0063] | Minor | Untested |
| 64 | `NOT-EVENT-0064` | Event subscription.expired — Kịch bản hết hạn gói #14 (Envelope PascalCase, User 2214) [NOT-EVENT-0064] | Minor | Untested |
| 65 | `NOT-EVENT-0065` | Event subscription.expired — Kịch bản hết hạn gói #15 (Direct legacy JSON DTO, User 2215) [NOT-EVENT-0065] | Minor | Untested |
| 66 | `NOT-EVENT-0066` | Event subscription.expired — Kịch bản hết hạn gói #16 (Envelope v1 camelCase, User 2216) [NOT-EVENT-0066] | Minor | Untested |
| 67 | `NOT-EVENT-0067` | Event subscription.expired — Kịch bản hết hạn gói #17 (Envelope PascalCase, User 2217) [NOT-EVENT-0067] | Minor | Untested |
| 68 | `NOT-EVENT-0068` | Event subscription.expired — Kịch bản hết hạn gói #18 (Direct legacy JSON DTO, User 2218) [NOT-EVENT-0068] | Minor | Untested |
| 69 | `NOT-EVENT-0069` | Event subscription.expired — Kịch bản hết hạn gói #19 (Envelope v1 camelCase, User 2219) [NOT-EVENT-0069] | Minor | Untested |
| 70 | `NOT-EVENT-0070` | Event subscription.expired — Kịch bản hết hạn gói #20 (Envelope PascalCase, User 2220) [NOT-EVENT-0070] | Minor | Untested |
| 71 | `NOT-EVENT-0071` | Event contest.created — Cuộc thi loại RECIPE gửi thông báo 'new recipe contest' tới tất cả VIP còn hạn [NOT-EVENT-0071] | Critical | Untested |
| 72 | `NOT-EVENT-0072` | Event contest.created — Cuộc thi loại TIP (in hoa) hiển thị nhãn 'cooking tip contest' [NOT-EVENT-0072] | Critical | Untested |
| 73 | `NOT-EVENT-0073` | Event contest.created — Cuộc thi loại 'tip' (chữ thường) vẫn nhận diện không phân biệt hoa thường thành 'cooking tip' [NOT-EVENT-0073] | Major | Untested |
| 74 | `NOT-EVENT-0074` | Event contest.created — Cuộc thi loại khác 'TIP' (ví dụ 'MASTERCLASS' / rỗng) fallback an toàn về nhãn 'recipe' [NOT-EVENT-0074] | Minor | Untested |
| 75 | `NOT-EVENT-0075` | Event contest.created — Loại trừ chính người tạo cuộc thi (`CreatedBy`) nếu người tạo cũng nằm trong danh sách VIP active [NOT-EVENT-0075] | Critical | Untested |
| 76 | `NOT-EVENT-0076` | Event contest.created — CreatedBy = null -> gửi cho toàn bộ VIP active không loại trừ ai [NOT-EVENT-0076] | Major | Untested |
| 77 | `NOT-EVENT-0077` | Event contest.created — Không gửi cho tài khoản ADMIN, CHEF, FREE hoặc MEMBER đã hết hạn [NOT-EVENT-0077] | Critical | Untested |
| 78 | `NOT-EVENT-0078` | Event contest.created — Khử trùng lặp khi sự kiện `contest.created` cùng ContestId bị phát lại [NOT-EVENT-0078] | Critical | Untested |
| 79 | `NOT-EVENT-0079` | Event contest.created — Hai cuộc thi khác nhau (ContestId=3009 và 3010) tạo thông báo độc lập cho cùng tập VIP [NOT-EVENT-0079] | Major | Untested |
| 80 | `NOT-EVENT-0080` | Event contest.created — Chia lô dedupe chính xác khi có 550 VIP subscribers (`Chunk(500)`) [NOT-EVENT-0080] | Major | Untested |
| 81 | `NOT-EVENT-0081` | Event contest.created — Biến thể thông báo mở cuộc thi #1 (RECIPE, Envelope v1) [NOT-EVENT-0081] | Major | Untested |
| 82 | `NOT-EVENT-0082` | Event contest.created — Biến thể thông báo mở cuộc thi #2 (TIP, Envelope v1) [NOT-EVENT-0082] | Major | Untested |
| 83 | `NOT-EVENT-0083` | Event contest.created — Biến thể thông báo mở cuộc thi #3 (RECIPE, Envelope v1) [NOT-EVENT-0083] | Major | Untested |
| 84 | `NOT-EVENT-0084` | Event contest.created — Biến thể thông báo mở cuộc thi #4 (TIP, Envelope v1) [NOT-EVENT-0084] | Major | Untested |
| 85 | `NOT-EVENT-0085` | Event contest.created — Biến thể thông báo mở cuộc thi #5 (RECIPE, Envelope v1) [NOT-EVENT-0085] | Major | Untested |
| 86 | `NOT-EVENT-0086` | Event contest.created — Biến thể thông báo mở cuộc thi #6 (TIP, Envelope v1) [NOT-EVENT-0086] | Major | Untested |
| 87 | `NOT-EVENT-0087` | Event contest.created — Biến thể thông báo mở cuộc thi #7 (RECIPE, Envelope v1) [NOT-EVENT-0087] | Major | Untested |
| 88 | `NOT-EVENT-0088` | Event contest.created — Biến thể thông báo mở cuộc thi #8 (TIP, Envelope v1) [NOT-EVENT-0088] | Major | Untested |
| 89 | `NOT-EVENT-0089` | Event contest.created — Biến thể thông báo mở cuộc thi #9 (RECIPE, Envelope v1) [NOT-EVENT-0089] | Major | Untested |
| 90 | `NOT-EVENT-0090` | Event contest.created — Biến thể thông báo mở cuộc thi #10 (TIP, Envelope v1) [NOT-EVENT-0090] | Major | Untested |
| 91 | `NOT-EVENT-0091` | Event contest.created — Biến thể thông báo mở cuộc thi #11 (RECIPE, Envelope v1) [NOT-EVENT-0091] | Major | Untested |
| 92 | `NOT-EVENT-0092` | Event contest.created — Biến thể thông báo mở cuộc thi #12 (TIP, Envelope v1) [NOT-EVENT-0092] | Major | Untested |
| 93 | `NOT-EVENT-0093` | Event contest.created — Biến thể thông báo mở cuộc thi #13 (RECIPE, Envelope v1) [NOT-EVENT-0093] | Minor | Untested |
| 94 | `NOT-EVENT-0094` | Event contest.created — Biến thể thông báo mở cuộc thi #14 (TIP, Envelope v1) [NOT-EVENT-0094] | Minor | Untested |
| 95 | `NOT-EVENT-0095` | Event contest.created — Biến thể thông báo mở cuộc thi #15 (RECIPE, Envelope v1) [NOT-EVENT-0095] | Minor | Untested |
| 96 | `NOT-EVENT-0096` | Event contest.created — Biến thể thông báo mở cuộc thi #16 (TIP, Direct JSON) [NOT-EVENT-0096] | Minor | Untested |
| 97 | `NOT-EVENT-0097` | Event contest.created — Biến thể thông báo mở cuộc thi #17 (RECIPE, Direct JSON) [NOT-EVENT-0097] | Minor | Untested |
| 98 | `NOT-EVENT-0098` | Event contest.created — Biến thể thông báo mở cuộc thi #18 (TIP, Direct JSON) [NOT-EVENT-0098] | Minor | Untested |
| 99 | `NOT-EVENT-0099` | Event contest.created — Biến thể thông báo mở cuộc thi #19 (RECIPE, Direct JSON) [NOT-EVENT-0099] | Minor | Untested |
| 100 | `NOT-EVENT-0100` | Event contest.created — Biến thể thông báo mở cuộc thi #20 (TIP, Direct JSON) [NOT-EVENT-0100] | Minor | Untested |
| 101 | `NOT-EVENT-0101` | Event contest.created — Biến thể thông báo mở cuộc thi #21 (RECIPE, Direct JSON) [NOT-EVENT-0101] | Minor | Untested |
| 102 | `NOT-EVENT-0102` | Event contest.created — Biến thể thông báo mở cuộc thi #22 (TIP, Direct JSON) [NOT-EVENT-0102] | Minor | Untested |
| 103 | `NOT-EVENT-0103` | Event contest.created — Biến thể thông báo mở cuộc thi #23 (RECIPE, Direct JSON) [NOT-EVENT-0103] | Minor | Untested |
| 104 | `NOT-EVENT-0104` | Event contest.created — Biến thể thông báo mở cuộc thi #24 (TIP, Direct JSON) [NOT-EVENT-0104] | Minor | Untested |
| 105 | `NOT-EVENT-0105` | Event contest.created — Biến thể thông báo mở cuộc thi #25 (RECIPE, Direct JSON) [NOT-EVENT-0105] | Minor | Untested |
| 106 | `NOT-EVENT-0106` | Event contest.announced — Người thắng cuộc là VIP còn hạn nhận ĐỒNG THỜI 2 thông báo in-app (thông báo chung + vinh danh riêng) kèm Email [NOT-EVENT-0106] | Critical | Untested |
| 107 | `NOT-EVENT-0107` | Event contest.announced — Người thắng cuộc là Khách vãng lai (WinnerUserId = null) -> VIP nhận thông báo chung, khách nhận Email chúc mừng [NOT-EVENT-0107] | Critical | Untested |
| 108 | `NOT-EVENT-0108` | Event contest.announced — Người thắng cuộc là Member đã hết hạn VIP -> vẫn nhận Email chúc mừng nhưng không sinh dòng `:winner:` theo điều kiện code [NOT-EVENT-0108] | Critical | Untested |
| 109 | `NOT-EVENT-0109` | Event contest.announced — Hệ thống có 0 VIP active khi công bố giải -> 0 thông báo in-app nhưng vẫn gửi Email cho người thắng [NOT-EVENT-0109] | Major | Untested |
| 110 | `NOT-EVENT-0110` | Event contest.announced — WinnerEmail rỗng hoặc khoảng trắng -> bỏ qua gửi email êm ái không ném ngoại lệ [NOT-EVENT-0110] | Major | Untested |
| 111 | `NOT-EVENT-0111` | Event contest.announced — Mã hóa HTML chống XSS trên WinnerName, ContestTitle và PrizeDetails trong email trao giải [NOT-EVENT-0111] | Critical | Untested |
| 112 | `NOT-EVENT-0112` | Event contest.announced — Idempotency khi sự kiện `contest.announced` bị phát lặp 2 lần [NOT-EVENT-0112] | Critical | Untested |
| 113 | `NOT-EVENT-0113` | Event contest.announced — TargetUrl của cả thông báo chung lẫn thông báo vinh danh đều trỏ về `/announcements` [NOT-EVENT-0113] | Major | Untested |
| 114 | `NOT-EVENT-0114` | Event contest.announced — Không loại trừ người thắng khỏi thông báo chung (GetActivePaidSubscriberIdsAsync truyền excludeUserId: null) [NOT-EVENT-0114] | Major | Untested |
| 115 | `NOT-EVENT-0115` | Event contest.announced — Khi SMTP gặp sự cố ném ngoại lệ lúc gửi mail người thắng -> thông báo in-app đã lưu vẫn bảo toàn [NOT-EVENT-0115] | Major | Untested |
| 116 | `NOT-EVENT-0116` | Event contest.announced — Kịch bản công bố nhà vô địch cuộc thi #1 (Winner là VIP) [NOT-EVENT-0116] | Major | Untested |
| 117 | `NOT-EVENT-0117` | Event contest.announced — Kịch bản công bố nhà vô địch cuộc thi #2 (Winner là Guest/Non-VIP) [NOT-EVENT-0117] | Major | Untested |
| 118 | `NOT-EVENT-0118` | Event contest.announced — Kịch bản công bố nhà vô địch cuộc thi #3 (Winner là VIP) [NOT-EVENT-0118] | Major | Untested |
| 119 | `NOT-EVENT-0119` | Event contest.announced — Kịch bản công bố nhà vô địch cuộc thi #4 (Winner là Guest/Non-VIP) [NOT-EVENT-0119] | Major | Untested |
| 120 | `NOT-EVENT-0120` | Event contest.announced — Kịch bản công bố nhà vô địch cuộc thi #5 (Winner là VIP) [NOT-EVENT-0120] | Major | Untested |
| 121 | `NOT-EVENT-0121` | Event contest.announced — Kịch bản công bố nhà vô địch cuộc thi #6 (Winner là Guest/Non-VIP) [NOT-EVENT-0121] | Major | Untested |
| 122 | `NOT-EVENT-0122` | Event contest.announced — Kịch bản công bố nhà vô địch cuộc thi #7 (Winner là VIP) [NOT-EVENT-0122] | Major | Untested |
| 123 | `NOT-EVENT-0123` | Event contest.announced — Kịch bản công bố nhà vô địch cuộc thi #8 (Winner là Guest/Non-VIP) [NOT-EVENT-0123] | Major | Untested |
| 124 | `NOT-EVENT-0124` | Event contest.announced — Kịch bản công bố nhà vô địch cuộc thi #9 (Winner là VIP) [NOT-EVENT-0124] | Major | Untested |
| 125 | `NOT-EVENT-0125` | Event contest.announced — Kịch bản công bố nhà vô địch cuộc thi #10 (Winner là Guest/Non-VIP) [NOT-EVENT-0125] | Major | Untested |
| 126 | `NOT-EVENT-0126` | Event contest.announced — Kịch bản công bố nhà vô địch cuộc thi #11 (Winner là VIP) [NOT-EVENT-0126] | Major | Untested |
| 127 | `NOT-EVENT-0127` | Event contest.announced — Kịch bản công bố nhà vô địch cuộc thi #12 (Winner là Guest/Non-VIP) [NOT-EVENT-0127] | Major | Untested |
| 128 | `NOT-EVENT-0128` | Event contest.announced — Kịch bản công bố nhà vô địch cuộc thi #13 (Winner là VIP) [NOT-EVENT-0128] | Major | Untested |
| 129 | `NOT-EVENT-0129` | Event contest.announced — Kịch bản công bố nhà vô địch cuộc thi #14 (Winner là Guest/Non-VIP) [NOT-EVENT-0129] | Major | Untested |
| 130 | `NOT-EVENT-0130` | Event contest.announced — Kịch bản công bố nhà vô địch cuộc thi #15 (Winner là VIP) [NOT-EVENT-0130] | Major | Untested |
| 131 | `NOT-EVENT-0131` | Event contest.announced — Kịch bản công bố nhà vô địch cuộc thi #16 (Winner là Guest/Non-VIP) [NOT-EVENT-0131] | Minor | Untested |
| 132 | `NOT-EVENT-0132` | Event contest.announced — Kịch bản công bố nhà vô địch cuộc thi #17 (Winner là VIP) [NOT-EVENT-0132] | Minor | Untested |
| 133 | `NOT-EVENT-0133` | Event contest.announced — Kịch bản công bố nhà vô địch cuộc thi #18 (Winner là Guest/Non-VIP) [NOT-EVENT-0133] | Minor | Untested |
| 134 | `NOT-EVENT-0134` | Event contest.announced — Kịch bản công bố nhà vô địch cuộc thi #19 (Winner là VIP) [NOT-EVENT-0134] | Minor | Untested |
| 135 | `NOT-EVENT-0135` | Event contest.announced — Kịch bản công bố nhà vô địch cuộc thi #20 (Winner là Guest/Non-VIP) [NOT-EVENT-0135] | Minor | Untested |
| 136 | `NOT-EVENT-0136` | Event contest.announced — Kịch bản công bố nhà vô địch cuộc thi #21 (Winner là VIP) [NOT-EVENT-0136] | Minor | Untested |
| 137 | `NOT-EVENT-0137` | Event contest.announced — Kịch bản công bố nhà vô địch cuộc thi #22 (Winner là Guest/Non-VIP) [NOT-EVENT-0137] | Minor | Untested |
| 138 | `NOT-EVENT-0138` | Event contest.announced — Kịch bản công bố nhà vô địch cuộc thi #23 (Winner là VIP) [NOT-EVENT-0138] | Minor | Untested |
| 139 | `NOT-EVENT-0139` | Event contest.announced — Kịch bản công bố nhà vô địch cuộc thi #24 (Winner là Guest/Non-VIP) [NOT-EVENT-0139] | Minor | Untested |
| 140 | `NOT-EVENT-0140` | Event contest.announced — Kịch bản công bố nhà vô địch cuộc thi #25 (Winner là VIP) [NOT-EVENT-0140] | Minor | Untested |
| 141 | `NOT-EVENT-0141` | Event contest.announced — Kịch bản công bố nhà vô địch cuộc thi #26 (Winner là Guest/Non-VIP) [NOT-EVENT-0141] | Minor | Untested |
| 142 | `NOT-EVENT-0142` | Event contest.announced — Kịch bản công bố nhà vô địch cuộc thi #27 (Winner là VIP) [NOT-EVENT-0142] | Minor | Untested |
| 143 | `NOT-EVENT-0143` | Event contest.announced — Kịch bản công bố nhà vô địch cuộc thi #28 (Winner là Guest/Non-VIP) [NOT-EVENT-0143] | Minor | Untested |
| 144 | `NOT-EVENT-0144` | Event contest.announced — Kịch bản công bố nhà vô địch cuộc thi #29 (Winner là VIP) [NOT-EVENT-0144] | Minor | Untested |
| 145 | `NOT-EVENT-0145` | Event contest.announced — Kịch bản công bố nhà vô địch cuộc thi #30 (Winner là Guest/Non-VIP) [NOT-EVENT-0145] | Minor | Untested |
| 146 | `NOT-EVENT-0146` | Event contest.vote.casted — Phát sự kiện SignalR `contestVoteUpdated` tới đúng group `contest:{ContestId}` [NOT-EVENT-0146] | Critical | Untested |
| 147 | `NOT-EVENT-0147` | Event contest.vote.casted — KHÔNG ghi bất kỳ bản ghi nào vào bảng SQL `Notifications` khi có lượt bình chọn [NOT-EVENT-0147] | Critical | Untested |
| 148 | `NOT-EVENT-0148` | Event contest.vote.casted — KHÔNG kích hoạt FCM push hay gửi Email SMTP khi có lượt bình chọn [NOT-EVENT-0148] | Critical | Untested |
| 149 | `NOT-EVENT-0149` | Event contest.vote.casted — Cô lập kênh: lượt vote của ContestId=3001 không phát sang group `contest:3002` [NOT-EVENT-0149] | Critical | Untested |
| 150 | `NOT-EVENT-0150` | Event contest.vote.casted — An toàn khi `contestHub` không được inject (`contestHub == null`) -> thoát sớm không lỗi [NOT-EVENT-0150] | Major | Untested |
| 151 | `NOT-EVENT-0151` | Event contest.vote.casted — Cập nhật số phiếu realtime #1 (Envelope v1, TotalVotes=10) [NOT-EVENT-0151] | Major | Untested |
| 152 | `NOT-EVENT-0152` | Event contest.vote.casted — Cập nhật số phiếu realtime #2 (Direct JSON, TotalVotes=20) [NOT-EVENT-0152] | Major | Untested |
| 153 | `NOT-EVENT-0153` | Event contest.vote.casted — Cập nhật số phiếu realtime #3 (Envelope v1, TotalVotes=30) [NOT-EVENT-0153] | Major | Untested |
| 154 | `NOT-EVENT-0154` | Event contest.vote.casted — Cập nhật số phiếu realtime #4 (Direct JSON, TotalVotes=40) [NOT-EVENT-0154] | Major | Untested |
| 155 | `NOT-EVENT-0155` | Event contest.vote.casted — Cập nhật số phiếu realtime #5 (Envelope v1, TotalVotes=50) [NOT-EVENT-0155] | Major | Untested |
| 156 | `NOT-EVENT-0156` | Event contest.vote.casted — Cập nhật số phiếu realtime #6 (Direct JSON, TotalVotes=60) [NOT-EVENT-0156] | Major | Untested |
| 157 | `NOT-EVENT-0157` | Event contest.vote.casted — Cập nhật số phiếu realtime #7 (Envelope v1, TotalVotes=70) [NOT-EVENT-0157] | Major | Untested |
| 158 | `NOT-EVENT-0158` | Event contest.vote.casted — Cập nhật số phiếu realtime #8 (Direct JSON, TotalVotes=80) [NOT-EVENT-0158] | Major | Untested |
| 159 | `NOT-EVENT-0159` | Event contest.vote.casted — Cập nhật số phiếu realtime #9 (Envelope v1, TotalVotes=90) [NOT-EVENT-0159] | Minor | Untested |
| 160 | `NOT-EVENT-0160` | Event contest.vote.casted — Cập nhật số phiếu realtime #10 (Direct JSON, TotalVotes=100) [NOT-EVENT-0160] | Minor | Untested |
| 161 | `NOT-EVENT-0161` | Event contest.vote.casted — Cập nhật số phiếu realtime #11 (Envelope v1, TotalVotes=110) [NOT-EVENT-0161] | Minor | Untested |
| 162 | `NOT-EVENT-0162` | Event contest.vote.casted — Cập nhật số phiếu realtime #12 (Direct JSON, TotalVotes=120) [NOT-EVENT-0162] | Minor | Untested |
| 163 | `NOT-EVENT-0163` | Event contest.vote.casted — Cập nhật số phiếu realtime #13 (Envelope v1, TotalVotes=130) [NOT-EVENT-0163] | Minor | Untested |
| 164 | `NOT-EVENT-0164` | Event contest.vote.casted — Cập nhật số phiếu realtime #14 (Direct JSON, TotalVotes=140) [NOT-EVENT-0164] | Minor | Untested |
| 165 | `NOT-EVENT-0165` | Event contest.vote.casted — Cập nhật số phiếu realtime #15 (Envelope v1, TotalVotes=150) [NOT-EVENT-0165] | Minor | Untested |
| 166 | `NOT-EVENT-0166` | Event contest.vote.casted — Cập nhật số phiếu realtime #16 (Direct JSON, TotalVotes=160) [NOT-EVENT-0166] | Minor | Untested |
| 167 | `NOT-EVENT-0167` | Event contest.vote.casted — Cập nhật số phiếu realtime #17 (Envelope v1, TotalVotes=170) [NOT-EVENT-0167] | Minor | Untested |
| 168 | `NOT-EVENT-0168` | Event contest.vote.casted — Cập nhật số phiếu realtime #18 (Direct JSON, TotalVotes=180) [NOT-EVENT-0168] | Minor | Untested |
| 169 | `NOT-EVENT-0169` | Event contest.vote.casted — Cập nhật số phiếu realtime #19 (Envelope v1, TotalVotes=190) [NOT-EVENT-0169] | Minor | Untested |
| 170 | `NOT-EVENT-0170` | Event contest.vote.casted — Cập nhật số phiếu realtime #20 (Direct JSON, TotalVotes=200) [NOT-EVENT-0170] | Minor | Untested |
| 171 | `NOT-EVENT-0171` | Pub/Sub Công thức & Mẹo bếp — Topic `recipe.published`: gửi thông báo công thức mới tới VIP active và loại trừ tác giả `AuthorId` [NOT-EVENT-0171] | Critical | Untested |
| 172 | `NOT-EVENT-0172` | Pub/Sub Công thức & Mẹo bếp — Topic `recipe.published`: chuyển `ContentType` chữ hoa `'VIDEO'` sang chữ thường `'video'` trong thông điệp [NOT-EVENT-0172] | Major | Untested |
| 173 | `NOT-EVENT-0173` | Pub/Sub Công thức & Mẹo bếp — Topic `recipe.published`: AuthorId = null -> tất cả VIP active đều nhận [NOT-EVENT-0173] | Major | Untested |
| 174 | `NOT-EVENT-0174` | Pub/Sub Công thức & Mẹo bếp — Topic `recipe.published`: không gửi cho Member hết hạn, FREE, ADMIN hay CHEF [NOT-EVENT-0174] | Critical | Untested |
| 175 | `NOT-EVENT-0175` | Pub/Sub Công thức & Mẹo bếp — Topic `recipe.published`: khử trùng lặp khi phát lại cùng RecipeId [NOT-EVENT-0175] | Critical | Untested |
| 176 | `NOT-EVENT-0176` | Pub/Sub Công thức & Mẹo bếp — Topic `recipe.published` kịch bản #1 (RecipeId=511) [NOT-EVENT-0176] | Major | Untested |
| 177 | `NOT-EVENT-0177` | Pub/Sub Công thức & Mẹo bếp — Topic `recipe.published` kịch bản #2 (RecipeId=512) [NOT-EVENT-0177] | Major | Untested |
| 178 | `NOT-EVENT-0178` | Pub/Sub Công thức & Mẹo bếp — Topic `recipe.published` kịch bản #3 (RecipeId=513) [NOT-EVENT-0178] | Major | Untested |
| 179 | `NOT-EVENT-0179` | Pub/Sub Công thức & Mẹo bếp — Topic `recipe.published` kịch bản #4 (RecipeId=514) [NOT-EVENT-0179] | Major | Untested |
| 180 | `NOT-EVENT-0180` | Pub/Sub Công thức & Mẹo bếp — Topic `recipe.published` kịch bản #5 (RecipeId=515) [NOT-EVENT-0180] | Major | Untested |
| 181 | `NOT-EVENT-0181` | Pub/Sub Công thức & Mẹo bếp — Topic `recipe.published` kịch bản #6 (RecipeId=516) [NOT-EVENT-0181] | Major | Untested |
| 182 | `NOT-EVENT-0182` | Pub/Sub Công thức & Mẹo bếp — Topic `recipe.published` kịch bản #7 (RecipeId=517) [NOT-EVENT-0182] | Major | Untested |
| 183 | `NOT-EVENT-0183` | Pub/Sub Công thức & Mẹo bếp — Topic `recipe.published` kịch bản #8 (RecipeId=518) [NOT-EVENT-0183] | Minor | Untested |
| 184 | `NOT-EVENT-0184` | Pub/Sub Công thức & Mẹo bếp — Topic `recipe.published` kịch bản #9 (RecipeId=519) [NOT-EVENT-0184] | Minor | Untested |
| 185 | `NOT-EVENT-0185` | Pub/Sub Công thức & Mẹo bếp — Topic `recipe.published` kịch bản #10 (RecipeId=520) [NOT-EVENT-0185] | Minor | Untested |
| 186 | `NOT-EVENT-0186` | Pub/Sub Công thức & Mẹo bếp — Topic `recipe.published` kịch bản #11 (RecipeId=521) [NOT-EVENT-0186] | Minor | Untested |
| 187 | `NOT-EVENT-0187` | Pub/Sub Công thức & Mẹo bếp — Topic `recipe.published` kịch bản #12 (RecipeId=522) [NOT-EVENT-0187] | Minor | Untested |
| 188 | `NOT-EVENT-0188` | Pub/Sub Công thức & Mẹo bếp — Topic `recipe.published` kịch bản #13 (RecipeId=523) [NOT-EVENT-0188] | Minor | Untested |
| 189 | `NOT-EVENT-0189` | Pub/Sub Công thức & Mẹo bếp — Topic `recipe.published` kịch bản #14 (RecipeId=524) [NOT-EVENT-0189] | Minor | Untested |
| 190 | `NOT-EVENT-0190` | Pub/Sub Công thức & Mẹo bếp — Topic `recipe.published` kịch bản #15 (RecipeId=525) [NOT-EVENT-0190] | Minor | Untested |
| 191 | `NOT-EVENT-0191` | Pub/Sub Công thức & Mẹo bếp — Topic `tip.published`: gửi thông báo mẹo bếp mới tới VIP active, loại trừ `AuthorId`, dẫn về `/tips` [NOT-EVENT-0191] | Critical | Untested |
| 192 | `NOT-EVENT-0192` | Pub/Sub Công thức & Mẹo bếp — Topic `tip.published`: AuthorId = null -> gửi cho toàn bộ VIP active [NOT-EVENT-0192] | Major | Untested |
| 193 | `NOT-EVENT-0193` | Pub/Sub Công thức & Mẹo bếp — Topic `tip.published`: bỏ qua hoàn toàn tài khoản FREE và Member đã hết hạn [NOT-EVENT-0193] | Critical | Untested |
| 194 | `NOT-EVENT-0194` | Pub/Sub Công thức & Mẹo bếp — Topic `tip.published`: khử trùng lặp khi phát lại cùng TipId [NOT-EVENT-0194] | Critical | Untested |
| 195 | `NOT-EVENT-0195` | Pub/Sub Công thức & Mẹo bếp — Topic `tip.published`: chia lô an toàn trên 520 VIP active (`Chunk(500)`) [NOT-EVENT-0195] | Major | Untested |
| 196 | `NOT-EVENT-0196` | Pub/Sub Công thức & Mẹo bếp — Topic `tip.published` kịch bản #1 (TipId=711) [NOT-EVENT-0196] | Major | Untested |
| 197 | `NOT-EVENT-0197` | Pub/Sub Công thức & Mẹo bếp — Topic `tip.published` kịch bản #2 (TipId=712) [NOT-EVENT-0197] | Major | Untested |
| 198 | `NOT-EVENT-0198` | Pub/Sub Công thức & Mẹo bếp — Topic `tip.published` kịch bản #3 (TipId=713) [NOT-EVENT-0198] | Major | Untested |
| 199 | `NOT-EVENT-0199` | Pub/Sub Công thức & Mẹo bếp — Topic `tip.published` kịch bản #4 (TipId=714) [NOT-EVENT-0199] | Major | Untested |
| 200 | `NOT-EVENT-0200` | Pub/Sub Công thức & Mẹo bếp — Topic `tip.published` kịch bản #5 (TipId=715) [NOT-EVENT-0200] | Major | Untested |
| 201 | `NOT-EVENT-0201` | Pub/Sub Công thức & Mẹo bếp — Topic `tip.published` kịch bản #6 (TipId=716) [NOT-EVENT-0201] | Minor | Untested |
| 202 | `NOT-EVENT-0202` | Pub/Sub Công thức & Mẹo bếp — Topic `tip.published` kịch bản #7 (TipId=717) [NOT-EVENT-0202] | Minor | Untested |
| 203 | `NOT-EVENT-0203` | Pub/Sub Công thức & Mẹo bếp — Topic `tip.published` kịch bản #8 (TipId=718) [NOT-EVENT-0203] | Minor | Untested |
| 204 | `NOT-EVENT-0204` | Pub/Sub Công thức & Mẹo bếp — Topic `tip.published` kịch bản #9 (TipId=719) [NOT-EVENT-0204] | Minor | Untested |
| 205 | `NOT-EVENT-0205` | Pub/Sub Công thức & Mẹo bếp — Topic `tip.published` kịch bản #10 (TipId=720) [NOT-EVENT-0205] | Minor | Untested |
| 206 | `NOT-EVENT-0206` | Pub/Sub Công thức & Mẹo bếp — Fanout Web Queue (`VipWebNotifQueue`): công thức trả phí (`IsFree=false`) gắn nhãn `'VIP members-only'` [NOT-EVENT-0206] | Critical | Untested |
| 207 | `NOT-EVENT-0207` | Pub/Sub Công thức & Mẹo bếp — Fanout Web Queue (`VipWebNotifQueue`): công thức miễn phí (`IsFree=true`) gắn nhãn `'complimentary'` [NOT-EVENT-0207] | Critical | Untested |
| 208 | `NOT-EVENT-0208` | Pub/Sub Công thức & Mẹo bếp — Fanout Web Queue: khử trùng chéo với Topic `recipe.published` nhờ dùng chung khóa `recipe.published:{RecipeId}:user:{userId}` [NOT-EVENT-0208] | Critical | Untested |
| 209 | `NOT-EVENT-0209` | Pub/Sub Công thức & Mẹo bếp — Fanout Web Queue: loại trừ `AuthorId` nếu tác giả có mặt trong danh sách VIP [NOT-EVENT-0209] | Major | Untested |
| 210 | `NOT-EVENT-0210` | Pub/Sub Công thức & Mẹo bếp — Fanout Web Queue: không gửi cho tài khoản FREE hoặc Member hết hạn [NOT-EVENT-0210] | Critical | Untested |
| 211 | `NOT-EVENT-0211` | Pub/Sub Công thức & Mẹo bếp — Fanout Web Subscriber 1 kịch bản #1 (RecipeId=811, IsFree=False) [NOT-EVENT-0211] | Major | Untested |
| 212 | `NOT-EVENT-0212` | Pub/Sub Công thức & Mẹo bếp — Fanout Web Subscriber 1 kịch bản #2 (RecipeId=812, IsFree=True) [NOT-EVENT-0212] | Major | Untested |
| 213 | `NOT-EVENT-0213` | Pub/Sub Công thức & Mẹo bếp — Fanout Web Subscriber 1 kịch bản #3 (RecipeId=813, IsFree=False) [NOT-EVENT-0213] | Major | Untested |
| 214 | `NOT-EVENT-0214` | Pub/Sub Công thức & Mẹo bếp — Fanout Web Subscriber 1 kịch bản #4 (RecipeId=814, IsFree=True) [NOT-EVENT-0214] | Major | Untested |
| 215 | `NOT-EVENT-0215` | Pub/Sub Công thức & Mẹo bếp — Fanout Web Subscriber 1 kịch bản #5 (RecipeId=815, IsFree=False) [NOT-EVENT-0215] | Major | Untested |
| 216 | `NOT-EVENT-0216` | Pub/Sub Công thức & Mẹo bếp — Fanout Web Subscriber 1 kịch bản #6 (RecipeId=816, IsFree=True) [NOT-EVENT-0216] | Major | Untested |
| 217 | `NOT-EVENT-0217` | Pub/Sub Công thức & Mẹo bếp — Fanout Web Subscriber 1 kịch bản #7 (RecipeId=817, IsFree=False) [NOT-EVENT-0217] | Major | Untested |
| 218 | `NOT-EVENT-0218` | Pub/Sub Công thức & Mẹo bếp — Fanout Web Subscriber 1 kịch bản #8 (RecipeId=818, IsFree=True) [NOT-EVENT-0218] | Minor | Untested |
| 219 | `NOT-EVENT-0219` | Pub/Sub Công thức & Mẹo bếp — Fanout Web Subscriber 1 kịch bản #9 (RecipeId=819, IsFree=False) [NOT-EVENT-0219] | Minor | Untested |
| 220 | `NOT-EVENT-0220` | Pub/Sub Công thức & Mẹo bếp — Fanout Web Subscriber 1 kịch bản #10 (RecipeId=820, IsFree=True) [NOT-EVENT-0220] | Minor | Untested |
| 221 | `NOT-EVENT-0221` | Pub/Sub Công thức & Mẹo bếp — Fanout Web Subscriber 1 kịch bản #11 (RecipeId=821, IsFree=False) [NOT-EVENT-0221] | Minor | Untested |
| 222 | `NOT-EVENT-0222` | Pub/Sub Công thức & Mẹo bếp — Fanout Web Subscriber 1 kịch bản #12 (RecipeId=822, IsFree=True) [NOT-EVENT-0222] | Minor | Untested |
| 223 | `NOT-EVENT-0223` | Pub/Sub Công thức & Mẹo bếp — Fanout Web Subscriber 1 kịch bản #13 (RecipeId=823, IsFree=False) [NOT-EVENT-0223] | Minor | Untested |
| 224 | `NOT-EVENT-0224` | Pub/Sub Công thức & Mẹo bếp — Fanout Web Subscriber 1 kịch bản #14 (RecipeId=824, IsFree=True) [NOT-EVENT-0224] | Minor | Untested |
| 225 | `NOT-EVENT-0225` | Pub/Sub Công thức & Mẹo bếp — Fanout Web Subscriber 1 kịch bản #15 (RecipeId=825, IsFree=False) [NOT-EVENT-0225] | Minor | Untested |
| 226 | `NOT-EVENT-0226` | Pub/Sub Công thức & Mẹo bếp — Fanout Email Queue (`VipEmailNotifQueue`): gửi email cảnh báo công thức mới cho toàn bộ VIP active (trừ AuthorId) [NOT-EVENT-0226] | Critical | Untested |
| 227 | `NOT-EVENT-0227` | Pub/Sub Công thức & Mẹo bếp — Fanout Email Queue: khử trùng địa chỉ email (`.Distinct()`) khi hai tài khoản VIP dùng chung email [NOT-EVENT-0227] | Major | Untested |
| 228 | `NOT-EVENT-0228` | Pub/Sub Công thức & Mẹo bếp — Fanout Email Queue: mã hóa HTML chống XSS trên ChefName, ContentType, CategoryName và Title [NOT-EVENT-0228] | Critical | Untested |
| 229 | `NOT-EVENT-0229` | Pub/Sub Công thức & Mẹo bếp — Fanout Email Queue: loại trừ VIP đã hết hạn đúng tại thời điểm `SubscriptionEndUtc <= UtcNow` [NOT-EVENT-0229] | Major | Untested |
| 230 | `NOT-EVENT-0230` | Pub/Sub Công thức & Mẹo bếp — Fanout Email Queue: khi SMTP tắt hoặc lỗi mạng vẫn hoàn tất consumer không chặn hàng đợi Web [NOT-EVENT-0230] | Major | Untested |
| 231 | `NOT-EVENT-0231` | Pub/Sub Công thức & Mẹo bếp — Fanout Email Subscriber 2 kịch bản #1 (RecipeId=911) [NOT-EVENT-0231] | Major | Untested |
| 232 | `NOT-EVENT-0232` | Pub/Sub Công thức & Mẹo bếp — Fanout Email Subscriber 2 kịch bản #2 (RecipeId=912) [NOT-EVENT-0232] | Major | Untested |
| 233 | `NOT-EVENT-0233` | Pub/Sub Công thức & Mẹo bếp — Fanout Email Subscriber 2 kịch bản #3 (RecipeId=913) [NOT-EVENT-0233] | Major | Untested |
| 234 | `NOT-EVENT-0234` | Pub/Sub Công thức & Mẹo bếp — Fanout Email Subscriber 2 kịch bản #4 (RecipeId=914) [NOT-EVENT-0234] | Major | Untested |
| 235 | `NOT-EVENT-0235` | Pub/Sub Công thức & Mẹo bếp — Fanout Email Subscriber 2 kịch bản #5 (RecipeId=915) [NOT-EVENT-0235] | Major | Untested |
| 236 | `NOT-EVENT-0236` | Pub/Sub Công thức & Mẹo bếp — Fanout Email Subscriber 2 kịch bản #6 (RecipeId=916) [NOT-EVENT-0236] | Minor | Untested |
| 237 | `NOT-EVENT-0237` | Pub/Sub Công thức & Mẹo bếp — Fanout Email Subscriber 2 kịch bản #7 (RecipeId=917) [NOT-EVENT-0237] | Minor | Untested |
| 238 | `NOT-EVENT-0238` | Pub/Sub Công thức & Mẹo bếp — Fanout Email Subscriber 2 kịch bản #8 (RecipeId=918) [NOT-EVENT-0238] | Minor | Untested |
| 239 | `NOT-EVENT-0239` | Pub/Sub Công thức & Mẹo bếp — Fanout Email Subscriber 2 kịch bản #9 (RecipeId=919) [NOT-EVENT-0239] | Minor | Untested |
| 240 | `NOT-EVENT-0240` | Pub/Sub Công thức & Mẹo bếp — Fanout Email Subscriber 2 kịch bản #10 (RecipeId=920) [NOT-EVENT-0240] | Minor | Untested |
| 241 | `NOT-EVENT-0241` | Event feedback.submitted — Đánh giá công thức (có RecipeId và Rating=5) gửi thông báo cho tất cả Admin với đường dẫn tới công thức [NOT-EVENT-0241] | Critical | Untested |
| 242 | `NOT-EVENT-0242` | Event feedback.submitted — Góp ý chung toàn trang (RecipeId = null, Rating = null) gửi cho Admin với TargetUrl = '/admin' [NOT-EVENT-0242] | Critical | Untested |
| 243 | `NOT-EVENT-0243` | Event feedback.submitted — Admin vẫn nhận thông báo feedback ngay cả khi cột `IsActive` của Admin bằng `false` [NOT-EVENT-0243] | Critical | Untested |
| 244 | `NOT-EVENT-0244` | Event feedback.submitted — Loại trừ chính Admin gửi feedback (`UserId == adminId`) không tự thông báo lại cho chính mình [NOT-EVENT-0244] | Major | Untested |
| 245 | `NOT-EVENT-0245` | Event feedback.submitted — Khi hệ thống chỉ có 1 Admin và chính Admin đó gửi feedback -> 0 thông báo tạo mới [NOT-EVENT-0245] | Minor | Untested |
| 246 | `NOT-EVENT-0246` | Event feedback.submitted — Khi bảng NotificationRecipients chưa có tài khoản Admin nào -> thoát sớm không lỗi [NOT-EVENT-0246] | Major | Untested |
| 247 | `NOT-EVENT-0247` | Event feedback.submitted — Bảo vệ PII: nội dung thông báo phát qua SignalR/FCM không chứa địa chỉ email riêng tư của khách góp ý [NOT-EVENT-0247] | Critical | Untested |
| 248 | `NOT-EVENT-0248` | Event feedback.submitted — Khử trùng lặp khi sự kiện `feedback.submitted` cùng FeedbackId bị phát lại [NOT-EVENT-0248] | Critical | Untested |
| 249 | `NOT-EVENT-0249` | Event feedback.submitted — Đánh giá công thức nhưng không chấm sao (`RecipeId=501, Rating=null`) -> tiêu đề review công thức nhưng không hiển thị `/5 stars` [NOT-EVENT-0249] | Major | Untested |
| 250 | `NOT-EVENT-0250` | Event feedback.submitted — Góp ý chung có chấm sao (`RecipeId=null, Rating=3`) -> tiêu đề site feedback kèm `(3/5 stars)` và dẫn về `/admin` [NOT-EVENT-0250] | Major | Untested |
| 251 | `NOT-EVENT-0251` | Event feedback.submitted — Biến thể sự kiện feedback #1 (RecipeId=501, Rating=2) [NOT-EVENT-0251] | Major | Untested |
| 252 | `NOT-EVENT-0252` | Event feedback.submitted — Biến thể sự kiện feedback #2 (RecipeId=None, Rating=3) [NOT-EVENT-0252] | Major | Untested |
| 253 | `NOT-EVENT-0253` | Event feedback.submitted — Biến thể sự kiện feedback #3 (RecipeId=503, Rating=4) [NOT-EVENT-0253] | Major | Untested |
| 254 | `NOT-EVENT-0254` | Event feedback.submitted — Biến thể sự kiện feedback #4 (RecipeId=None, Rating=5) [NOT-EVENT-0254] | Major | Untested |
| 255 | `NOT-EVENT-0255` | Event feedback.submitted — Biến thể sự kiện feedback #5 (RecipeId=505, Rating=1) [NOT-EVENT-0255] | Major | Untested |
| 256 | `NOT-EVENT-0256` | Event feedback.submitted — Biến thể sự kiện feedback #6 (RecipeId=None, Rating=None) [NOT-EVENT-0256] | Major | Untested |
| 257 | `NOT-EVENT-0257` | Event feedback.submitted — Biến thể sự kiện feedback #7 (RecipeId=507, Rating=3) [NOT-EVENT-0257] | Major | Untested |
| 258 | `NOT-EVENT-0258` | Event feedback.submitted — Biến thể sự kiện feedback #8 (RecipeId=None, Rating=4) [NOT-EVENT-0258] | Major | Untested |
| 259 | `NOT-EVENT-0259` | Event feedback.submitted — Biến thể sự kiện feedback #9 (RecipeId=509, Rating=5) [NOT-EVENT-0259] | Major | Untested |
| 260 | `NOT-EVENT-0260` | Event feedback.submitted — Biến thể sự kiện feedback #10 (RecipeId=None, Rating=1) [NOT-EVENT-0260] | Major | Untested |
| 261 | `NOT-EVENT-0261` | Event feedback.submitted — Biến thể sự kiện feedback #11 (RecipeId=511, Rating=2) [NOT-EVENT-0261] | Minor | Untested |
| 262 | `NOT-EVENT-0262` | Event feedback.submitted — Biến thể sự kiện feedback #12 (RecipeId=None, Rating=None) [NOT-EVENT-0262] | Minor | Untested |
| 263 | `NOT-EVENT-0263` | Event feedback.submitted — Biến thể sự kiện feedback #13 (RecipeId=513, Rating=4) [NOT-EVENT-0263] | Minor | Untested |
| 264 | `NOT-EVENT-0264` | Event feedback.submitted — Biến thể sự kiện feedback #14 (RecipeId=None, Rating=5) [NOT-EVENT-0264] | Minor | Untested |
| 265 | `NOT-EVENT-0265` | Event feedback.submitted — Biến thể sự kiện feedback #15 (RecipeId=515, Rating=1) [NOT-EVENT-0265] | Minor | Untested |
| 266 | `NOT-EVENT-0266` | Event feedback.submitted — Biến thể sự kiện feedback #16 (RecipeId=None, Rating=2) [NOT-EVENT-0266] | Minor | Untested |
| 267 | `NOT-EVENT-0267` | Event feedback.submitted — Biến thể sự kiện feedback #17 (RecipeId=517, Rating=3) [NOT-EVENT-0267] | Minor | Untested |
| 268 | `NOT-EVENT-0268` | Event feedback.submitted — Biến thể sự kiện feedback #18 (RecipeId=None, Rating=None) [NOT-EVENT-0268] | Minor | Untested |
| 269 | `NOT-EVENT-0269` | Event feedback.submitted — Biến thể sự kiện feedback #19 (RecipeId=519, Rating=5) [NOT-EVENT-0269] | Minor | Untested |
| 270 | `NOT-EVENT-0270` | Event feedback.submitted — Biến thể sự kiện feedback #20 (RecipeId=None, Rating=1) [NOT-EVENT-0270] | Minor | Untested |
| 271 | `NOT-EVENT-0271` | Event feedback.submitted — Biến thể sự kiện feedback #21 (RecipeId=521, Rating=2) [NOT-EVENT-0271] | Minor | Untested |
| 272 | `NOT-EVENT-0272` | Event feedback.submitted — Biến thể sự kiện feedback #22 (RecipeId=None, Rating=3) [NOT-EVENT-0272] | Minor | Untested |
| 273 | `NOT-EVENT-0273` | Event feedback.submitted — Biến thể sự kiện feedback #23 (RecipeId=523, Rating=4) [NOT-EVENT-0273] | Minor | Untested |
| 274 | `NOT-EVENT-0274` | Event feedback.submitted — Biến thể sự kiện feedback #24 (RecipeId=None, Rating=None) [NOT-EVENT-0274] | Minor | Untested |
| 275 | `NOT-EVENT-0275` | Event feedback.submitted — Biến thể sự kiện feedback #25 (RecipeId=525, Rating=1) [NOT-EVENT-0275] | Minor | Untested |
| 276 | `NOT-EVENT-0276` | RabbitMQ Consumer Worker — Khởi tạo đầy đủ Topic Exchange `jamesthew.events`, Dead-Letter Exchange `jamesthew.notification.dead` và DLQ durable [NOT-EVENT-0276] | Critical | Untested |
| 277 | `NOT-EVENT-0277` | RabbitMQ Consumer Worker — Khai báo `jamesthew.notification.queue` gắn `x-dead-letter-exchange` và bind đủ 8 routing keys [NOT-EVENT-0277] | Critical | Untested |
| 278 | `NOT-EVENT-0278` | RabbitMQ Consumer Worker — Khai báo Fanout Exchange `jamesthew.chef.recipe.fanout` và 2 hàng đợi độc lập `VipWebNotifQueue`, `VipEmailNotifQueue` có DLX [NOT-EVENT-0278] | Critical | Untested |
| 279 | `NOT-EVENT-0279` | RabbitMQ Consumer Worker — Cấu hình `BasicQos(prefetchSize: 0, prefetchCount: 1, global: false)` để kiểm soát áp lực xử lý tuần tự [NOT-EVENT-0279] | Major | Untested |
| 280 | `NOT-EVENT-0280` | RabbitMQ Consumer Worker — Sự kiện hợp lệ trên Topic Queue xử lý xong -> gọi `BasicAckAsync(deliveryTag, multiple: false)` [NOT-EVENT-0280] | Critical | Untested |
| 281 | `NOT-EVENT-0281` | RabbitMQ Consumer Worker — Sự kiện hợp lệ trên `VipWebNotifQueue` xử lý xong -> gọi `BasicAckAsync` [NOT-EVENT-0281] | Major | Untested |
| 282 | `NOT-EVENT-0282` | RabbitMQ Consumer Worker — Sự kiện hợp lệ trên `VipEmailNotifQueue` xử lý xong -> gọi `BasicAckAsync` [NOT-EVENT-0282] | Major | Untested |
| 283 | `NOT-EVENT-0283` | RabbitMQ Consumer Worker — Routing key lạ không hỗ trợ (ví dụ `catalog.category.deleted`) -> ghi log warning và vẫn `BasicAckAsync` để không kẹt hàng đợi [NOT-EVENT-0283] | Critical | Untested |
| 284 | `NOT-EVENT-0284` | RabbitMQ Consumer Worker — Poison message: JSON cắt cụt `{"payload":` trên Topic Queue -> `BasicNackAsync(requeue: false)` đẩy thẳng sang DLQ [NOT-EVENT-0284] | Critical | Untested |
| 285 | `NOT-EVENT-0285` | RabbitMQ Consumer Worker — Poison message: Envelope có `"payload": null` -> ném `JsonException` -> `BasicNackAsync(requeue: false)` sang DLQ [NOT-EVENT-0285] | Critical | Untested |
| 286 | `NOT-EVENT-0286` | RabbitMQ Consumer Worker — Poison message: JSON lỗi trên `VipWebNotifQueue` -> `BasicNackAsync(requeue: false)` sang DLQ [NOT-EVENT-0286] | Critical | Untested |
| 287 | `NOT-EVENT-0287` | RabbitMQ Consumer Worker — Poison message: JSON lỗi trên `VipEmailNotifQueue` -> `BasicNackAsync(requeue: false)` sang DLQ [NOT-EVENT-0287] | Major | Untested |
| 288 | `NOT-EVENT-0288` | RabbitMQ Consumer Worker — Lỗi hạ tầng tạm thời: SQL Server timeout (`DbUpdateException` / `SqlException`) -> `BasicNackAsync(requeue: true)` để xử lý lại [NOT-EVENT-0288] | Critical | Untested |
| 289 | `NOT-EVENT-0289` | RabbitMQ Consumer Worker — Lỗi tạm thời trên SignalR Hub khi gửi realtime -> `BasicNackAsync(requeue: true)` và khi chạy lại không nhân đôi bản ghi nhờ EventKey [NOT-EVENT-0289] | Critical | Untested |
| 290 | `NOT-EVENT-0290` | RabbitMQ Consumer Worker — Mất kết nối RabbitMQ đột ngột (`ConnectionShutdownAsync`) -> hạ `workerStatus.IsReady = false` và tự kết nối lại sau 5 giây [NOT-EVENT-0290] | Critical | Untested |
| 291 | `NOT-EVENT-0291` | RabbitMQ Consumer Worker — RabbitMQ chưa sẵn sàng lúc khởi động -> worker bắt lỗi, giữ `IsReady = false` và retry mỗi 5 giây không làm sập process [NOT-EVENT-0291] | Critical | Untested |
| 292 | `NOT-EVENT-0292` | RabbitMQ Consumer Worker — Channel đã bị đóng trước thời điểm gửi ACK -> kiểm tra `if (channel.IsOpen)` ngăn văng `AlreadyClosedException` [NOT-EVENT-0292] | Major | Untested |
| 293 | `NOT-EVENT-0293` | RabbitMQ Consumer Worker — Channel đã bị đóng khi vào khối catch lỗi -> kiểm tra `if (channel.IsOpen)` ngăn lỗi chồng lỗi khi NACK [NOT-EVENT-0293] | Major | Untested |
| 294 | `NOT-EVENT-0294` | RabbitMQ Consumer Worker — Mỗi message được xử lý trong một `AsyncServiceScope` độc lập (`CreateAsyncScope`) tránh rò rỉ ChangeTracker EF Core [NOT-EVENT-0294] | Critical | Untested |
| 295 | `NOT-EVENT-0295` | RabbitMQ Consumer Worker — Dừng dịch vụ (`StopAsync` / `stoppingToken` cancel) -> thoát vòng lặp ngay, đóng connection/channel và hạ `IsReady = false` [NOT-EVENT-0295] | Major | Untested |
| 296 | `NOT-EVENT-0296` | RabbitMQ Consumer Worker — Kiểm thử ACK/NACK trên routing key `subscription.activated` khi payload rỗng 0 byte [NOT-EVENT-0296] | Major | Untested |
| 297 | `NOT-EVENT-0297` | RabbitMQ Consumer Worker — Kiểm thử ACK/NACK trên routing key `subscription.activated` khi kiểu dữ liệu sai (chuỗi thay cho số int ID) [NOT-EVENT-0297] | Minor | Untested |
| 298 | `NOT-EVENT-0298` | RabbitMQ Consumer Worker — Kiểm thử ACK/NACK trên routing key `subscription.activated` khi lỗi kết nối SQL tạm thời khi xử lý [NOT-EVENT-0298] | Major | Untested |
| 299 | `NOT-EVENT-0299` | RabbitMQ Consumer Worker — Kiểm thử ACK/NACK trên routing key `subscription.expired` khi payload rỗng 0 byte [NOT-EVENT-0299] | Major | Untested |
| 300 | `NOT-EVENT-0300` | RabbitMQ Consumer Worker — Kiểm thử ACK/NACK trên routing key `subscription.expired` khi kiểu dữ liệu sai (chuỗi thay cho số int ID) [NOT-EVENT-0300] | Minor | Untested |
| 301 | `NOT-EVENT-0301` | RabbitMQ Consumer Worker — Kiểm thử ACK/NACK trên routing key `subscription.expired` khi lỗi kết nối SQL tạm thời khi xử lý [NOT-EVENT-0301] | Major | Untested |
| 302 | `NOT-EVENT-0302` | RabbitMQ Consumer Worker — Kiểm thử ACK/NACK trên routing key `contest.created` khi payload rỗng 0 byte [NOT-EVENT-0302] | Major | Untested |
| 303 | `NOT-EVENT-0303` | RabbitMQ Consumer Worker — Kiểm thử ACK/NACK trên routing key `contest.created` khi kiểu dữ liệu sai (chuỗi thay cho số int ID) [NOT-EVENT-0303] | Minor | Untested |
| 304 | `NOT-EVENT-0304` | RabbitMQ Consumer Worker — Kiểm thử ACK/NACK trên routing key `contest.created` khi lỗi kết nối SQL tạm thời khi xử lý [NOT-EVENT-0304] | Major | Untested |
| 305 | `NOT-EVENT-0305` | RabbitMQ Consumer Worker — Kiểm thử ACK/NACK trên routing key `contest.announced` khi payload rỗng 0 byte [NOT-EVENT-0305] | Major | Untested |
| 306 | `NOT-EVENT-0306` | RabbitMQ Consumer Worker — Kiểm thử ACK/NACK trên routing key `contest.announced` khi kiểu dữ liệu sai (chuỗi thay cho số int ID) [NOT-EVENT-0306] | Minor | Untested |
| 307 | `NOT-EVENT-0307` | RabbitMQ Consumer Worker — Kiểm thử ACK/NACK trên routing key `contest.announced` khi lỗi kết nối SQL tạm thời khi xử lý [NOT-EVENT-0307] | Major | Untested |
| 308 | `NOT-EVENT-0308` | RabbitMQ Consumer Worker — Kiểm thử ACK/NACK trên routing key `contest.vote.casted` khi payload rỗng 0 byte [NOT-EVENT-0308] | Major | Untested |
| 309 | `NOT-EVENT-0309` | RabbitMQ Consumer Worker — Kiểm thử ACK/NACK trên routing key `contest.vote.casted` khi kiểu dữ liệu sai (chuỗi thay cho số int ID) [NOT-EVENT-0309] | Minor | Untested |
| 310 | `NOT-EVENT-0310` | RabbitMQ Consumer Worker — Kiểm thử ACK/NACK trên routing key `contest.vote.casted` khi lỗi kết nối SQL tạm thời khi xử lý [NOT-EVENT-0310] | Major | Untested |
| 311 | `NOT-EVENT-0311` | RabbitMQ Consumer Worker — Kiểm thử ACK/NACK trên routing key `recipe.published` khi payload rỗng 0 byte [NOT-EVENT-0311] | Major | Untested |
| 312 | `NOT-EVENT-0312` | RabbitMQ Consumer Worker — Kiểm thử ACK/NACK trên routing key `recipe.published` khi kiểu dữ liệu sai (chuỗi thay cho số int ID) [NOT-EVENT-0312] | Minor | Untested |
| 313 | `NOT-EVENT-0313` | RabbitMQ Consumer Worker — Kiểm thử ACK/NACK trên routing key `recipe.published` khi lỗi kết nối SQL tạm thời khi xử lý [NOT-EVENT-0313] | Major | Untested |
| 314 | `NOT-EVENT-0314` | RabbitMQ Consumer Worker — Kiểm thử ACK/NACK trên routing key `tip.published` khi payload rỗng 0 byte [NOT-EVENT-0314] | Major | Untested |
| 315 | `NOT-EVENT-0315` | RabbitMQ Consumer Worker — Kiểm thử ACK/NACK trên routing key `tip.published` khi kiểu dữ liệu sai (chuỗi thay cho số int ID) [NOT-EVENT-0315] | Minor | Untested |
| 316 | `NOT-EVENT-0316` | RabbitMQ Consumer Worker — Kiểm thử ACK/NACK trên routing key `tip.published` khi lỗi kết nối SQL tạm thời khi xử lý [NOT-EVENT-0316] | Major | Untested |
| 317 | `NOT-EVENT-0317` | RabbitMQ Consumer Worker — Kiểm thử ACK/NACK trên routing key `feedback.submitted` khi payload rỗng 0 byte [NOT-EVENT-0317] | Major | Untested |
| 318 | `NOT-EVENT-0318` | RabbitMQ Consumer Worker — Kiểm thử ACK/NACK trên routing key `feedback.submitted` khi kiểu dữ liệu sai (chuỗi thay cho số int ID) [NOT-EVENT-0318] | Minor | Untested |
| 319 | `NOT-EVENT-0319` | RabbitMQ Consumer Worker — Kiểm thử ACK/NACK trên routing key `feedback.submitted` khi lỗi kết nối SQL tạm thời khi xử lý [NOT-EVENT-0319] | Major | Untested |
| 320 | `NOT-EVENT-0320` | RabbitMQ Consumer Worker — Cấu hình mặc định `RabbitMQ:HostName='localhost'` và `Port=5672` khi thiếu cấu hình [NOT-EVENT-0320] | Minor | Untested |
| 321 | `NOT-EVENT-0321` | SMTP Email & Legacy Importer — EmailDispatcher.IsConfigured = true khi cả Smtp:Host và Smtp:Port (số nguyên) hợp lệ [NOT-EVENT-0321] | Major | Untested |
| 322 | `NOT-EVENT-0322` | SMTP Email & Legacy Importer — EmailDispatcher.IsConfigured = false khi Smtp:Host trống hoặc chỉ có khoảng trắng [NOT-EVENT-0322] | Major | Untested |
| 323 | `NOT-EVENT-0323` | SMTP Email & Legacy Importer — EmailDispatcher.IsConfigured = false khi Smtp:Port thiếu hoặc không phải số nguyên [NOT-EVENT-0323] | Major | Untested |
| 324 | `NOT-EVENT-0324` | SMTP Email & Legacy Importer — SendGenericNotificationAsync bỏ qua an toàn và trả false khi SMTP chưa cấu hình [NOT-EVENT-0324] | Major | Untested |
| 325 | `NOT-EVENT-0325` | SMTP Email & Legacy Importer — SendGenericNotificationAsync bỏ qua an toàn và trả false khi địa chỉ email người nhận rỗng/khoảng trắng [NOT-EVENT-0325] | Major | Untested |
| 326 | `NOT-EVENT-0326` | SMTP Email & Legacy Importer — SendGenericNotificationAsync mã hóa HTML trên Title, Message, TargetUrl và chuyển `\n` thành `<br/>` [NOT-EVENT-0326] | Critical | Untested |
| 327 | `NOT-EVENT-0327` | SMTP Email & Legacy Importer — SendGenericNotificationAsync dùng fallback `'/announcements'` trong nội dung mail khi TargetUrl = null [NOT-EVENT-0327] | Minor | Untested |
| 328 | `NOT-EVENT-0328` | SMTP Email & Legacy Importer — EmailDispatcher dùng địa chỉ mặc định `concierge@jamesthew-culinary.com` khi không cấu hình Smtp:FromEmail [NOT-EVENT-0328] | Minor | Untested |
| 329 | `NOT-EVENT-0329` | SMTP Email & Legacy Importer — EmailDispatcher gán `NetworkCredential` khi có `Smtp:Username` và bỏ qua khi `Username` trống [NOT-EVENT-0329] | Minor | Untested |
| 330 | `NOT-EVENT-0330` | SMTP Email & Legacy Importer — EmailDispatcher mặc định `EnableSsl = true` và cho phép tắt `Smtp:EnableSsl = false` cho mailhog/papercut QA [NOT-EVENT-0330] | Minor | Untested |
| 331 | `NOT-EVENT-0331` | SMTP Email & Legacy Importer — EmailDispatcher bắt mọi ngoại lệ mạng `SmtpException` và trả `false` thay vì làm gãy luồng nghiệp vụ [NOT-EVENT-0331] | Critical | Untested |
| 332 | `NOT-EVENT-0332` | SMTP Email & Legacy Importer — EmailDispatcher KHÔNG nuốt `OperationCanceledException` khi token hủy được kích hoạt [NOT-EVENT-0332] | Major | Untested |
| 333 | `NOT-EVENT-0333` | SMTP Email & Legacy Importer — SendMembershipActivatedAsync tạo đúng tiêu đề và định dạng số tiền 2 chữ số thập phân [NOT-EVENT-0333] | Major | Untested |
| 334 | `NOT-EVENT-0334` | SMTP Email & Legacy Importer — SendContestWinnerAsync tạo đúng tiêu đề `Congratulations: {ContestTitle}` và nội dung giải thưởng [NOT-EVENT-0334] | Major | Untested |
| 335 | `NOT-EVENT-0335` | SMTP Email & Legacy Importer — SendChefRecipePublishedAsync tạo đúng tiêu đề `New Recipe by {ChefName}: {Title}` và đường dẫn `/recipes/{RecipeId}` [NOT-EVENT-0335] | Major | Untested |
| 336 | `NOT-EVENT-0336` | SMTP Email & Legacy Importer — SendGenericNotificationAsync xử lý chuỗi tiếng Việt Unicode dài 1000 ký tự không lỗi encoding [NOT-EVENT-0336] | Minor | Untested |
| 337 | `NOT-EVENT-0337` | SMTP Email & Legacy Importer — SendMembershipActivatedAsync bỏ qua êm ái khi SMTP chưa cấu hình [NOT-EVENT-0337] | Minor | Untested |
| 338 | `NOT-EVENT-0338` | SMTP Email & Legacy Importer — SendContestWinnerAsync bỏ qua êm ái khi WinnerEmail rỗng [NOT-EVENT-0338] | Minor | Untested |
| 339 | `NOT-EVENT-0339` | SMTP Email & Legacy Importer — SendChefRecipePublishedAsync bỏ qua êm ái khi recipientEmail rỗng [NOT-EVENT-0339] | Minor | Untested |
| 340 | `NOT-EVENT-0340` | SMTP Email & Legacy Importer — Timeout của SmtpClient được giới hạn ở 10.000ms tránh treo worker vô hạn [NOT-EVENT-0340] | Major | Untested |
| 341 | `NOT-EVENT-0341` | SMTP Email & Legacy Importer — Bỏ qua import êm ái khi không cấu hình `ConnectionStrings:LegacyConnection` [NOT-EVENT-0341] | Critical | Untested |
| 342 | `NOT-EVENT-0342` | SMTP Email & Legacy Importer — Lần chạy đầu tiên import toàn bộ lịch sử `dbo.Notifications` với khóa `EventKey = 'legacy:{NotificationId}'` và ghi ImportMarker [NOT-EVENT-0342] | Critical | Untested |
| 343 | `NOT-EVENT-0343` | SMTP Email & Legacy Importer — Lần khởi động thứ hai đã có marker `legacy-notifications-v1` -> KHÔNG đọc/nhân đôi lịch sử thông báo cũ [NOT-EVENT-0343] | Critical | Untested |
| 344 | `NOT-EVENT-0344` | SMTP Email & Legacy Importer — Lần khởi động thứ hai đã có marker NHƯNG VẪN đồng bộ cập nhật danh sách `NotificationRecipients` mới nhất [NOT-EVENT-0344] | Critical | Untested |
| 345 | `NOT-EVENT-0345` | SMTP Email & Legacy Importer — Khử trùng theo `EventKey` ngay cả khi chưa có marker nhưng một số dòng `legacy:{id}` đã tồn tại sẵn [NOT-EVENT-0345] | Major | Untested |
| 346 | `NOT-EVENT-0346` | SMTP Email & Legacy Importer — Đồng bộ Recipient giữ lại `SubscriptionEndUtc` mới hơn nếu DB đích đã nhận sự kiện gia hạn mới hơn DB Legacy [NOT-EVENT-0346] | Critical | Untested |
| 347 | `NOT-EVENT-0347` | SMTP Email & Legacy Importer — Đồng bộ Recipient nâng cấp `SubscriptionEndUtc` nếu DB Legacy/Billing có ngày hết hạn xa hơn DB đích [NOT-EVENT-0347] | Major | Untested |
| 348 | `NOT-EVENT-0348` | SMTP Email & Legacy Importer — Đồng bộ Recipient bảo toàn `PlanType` hiện có khi bản ghi Legacy trả `PlanType = NULL` [NOT-EVENT-0348] | Major | Untested |
| 349 | `NOT-EVENT-0349` | SMTP Email & Legacy Importer — Ưu tiên đọc gói cước từ `JamesThewBillingDb.dbo.Subscriptions` (COALESCE) khi database Billing tồn tại cùng cụm SQL [NOT-EVENT-0349] | Critical | Untested |
| 350 | `NOT-EVENT-0350` | SMTP Email & Legacy Importer — Fallback sang bảng `dbo.Users` (`SubscriptionPlan`, `SubscriptionEnd`) khi không có `JamesThewBillingDb` [NOT-EVENT-0350] | Major | Untested |
| 351 | `NOT-EVENT-0351` | SMTP Email & Legacy Importer — Chuẩn hóa `Role` từ Legacy: `NULL` mặc định thành `'MEMBER'`, chuỗi thường/khoảng trắng `' admin '` thành `'ADMIN'` [NOT-EVENT-0351] | Major | Untested |
| 352 | `NOT-EVENT-0352` | SMTP Email & Legacy Importer — Tính cờ `IsActive` khi import: chỉ `Role == 'MEMBER'` và `SubscriptionEndUtc > UtcNow` mới mang `IsActive = true` [NOT-EVENT-0352] | Major | Untested |
| 353 | `NOT-EVENT-0353` | SMTP Email & Legacy Importer — Bảo toàn trạng thái `IsRead` (true/false), `TargetUrl` (kể cả NULL) và `CreatedAt` gốc của thông báo legacy [NOT-EVENT-0353] | Major | Untested |
| 354 | `NOT-EVENT-0354` | SMTP Email & Legacy Importer — Legacy DB rỗng (0 Users, 0 Notifications) -> vẫn ghi marker `legacy-notifications-v1` thành công [NOT-EVENT-0354] | Minor | Untested |
| 355 | `NOT-EVENT-0355` | SMTP Email & Legacy Importer — Rollback toàn bộ transaction nếu xảy ra lỗi SQL trước khi commit trong `ImportAsync` [NOT-EVENT-0355] | Critical | Untested |
| 356 | `NOT-EVENT-0356` | SMTP Email & Legacy Importer — Tự động nâng cấp schema idempotent (`Role`, `PlanType`, `SubscriptionEndUtc`) trên bảng `NotificationRecipients` cũ [NOT-EVENT-0356] | Major | Untested |
| 357 | `NOT-EVENT-0357` | SMTP Email & Legacy Importer — Chạy DDL nâng cấp schema lặp lại trên bảng đã đủ cột không gây lỗi trùng cột [NOT-EVENT-0357] | Minor | Untested |
| 358 | `NOT-EVENT-0358` | SMTP Email & Legacy Importer — Bỏ qua nâng cấp raw SQL DDL khi chạy trên EF Core InMemory provider (`IsRelational() == false`) [NOT-EVENT-0358] | Minor | Untested |
| 359 | `NOT-EVENT-0359` | SMTP Email & Legacy Importer — Chuẩn hóa `SubscriptionEndUtc` đọc từ SQL `SqlDataReader` sang `DateTimeKind.Utc` [NOT-EVENT-0359] | Minor | Untested |
| 360 | `NOT-EVENT-0360` | SMTP Email & Legacy Importer — Sau khi `ImportAsync` hoàn tất trong `Program.cs`, cờ `workerStatus.LegacyImportReady` được bật lên `true` [NOT-EVENT-0360] | Major | Untested |

## Chi tiết test case (đủ 14 phần tử)

### 1. NOT-EVENT-0001 — Event subscription.activated — Tạo mới NotificationRecipient cho User chưa từng có trong DB với gói MONTHLY ($10.00) [NOT-EVENT-0001]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 1 |
| 2 | **ID/Mã kiểm thử** | NOT-EVENT-0001 |
| 3 | **Tên kiểm thử** | Event subscription.activated — Tạo mới NotificationRecipient cho User chưa từng có trong DB với gói MONTHLY ($10.00) [NOT-EVENT-0001] |
| 4 | **Mô tả kiểm thử** | Kiểm tra `ProcessSubscriptionActivatedAsync` đồng bộ bảng `NotificationRecipients`, tạo thông báo chào mừng và gửi email: Tạo mới NotificationRecipient cho User chưa từng có trong DB với gói MONTHLY ($10.00). |
| 5 | **Môi trường kiểm thử** | Môi trường Integration QA cô lập cho NotificationEventProcessor, RabbitMqNotificationWorker, EmailDispatcher và LegacyNotificationImporter; NotificationDbContext riêng, RabbitMQ broker/channel giả lập theo dõi ExchangeDeclare/QueueDeclare/BasicAck/BasicNack(requeue) và Dead-Letter Queue `jamesthew.notification.dead.queue`; spy cho NotificationsHub, ContestLiveHub, FCM và SMTP; không kết nối dịch vụ ngoài. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và cấu hình dữ liệu nền/stub: DB rỗng. 2) Đóng gói payload sự kiện (IntegrationEventEnvelope v1 hoặc legacy JSON) và kích hoạt: RoutingKey=`subscription.activated`, Payload: UserId=2001, Email='m1@example.test', PlanType='MONTHLY', Amount=10.00, EndDate=UtcNow+30d, Envelope v1. 3) Theo dõi luồng xử lý tại `NotificationEventProcessor` / `RabbitMqNotificationWorker` (hoặc Importer/EmailDispatcher). 4) Truy vấn lại SQL (`Notifications`, `NotificationRecipients`, `ImportMarkers`) và đối chiếu spy: Kiểm tra `NotificationRecipients`, `Notifications`, SignalR, FCM và `SendMembershipActivatedAsync`. 5) Xác nhận hành vi ACK/NACK/DLQ và tính lũy đẳng khi phát lại cùng sự kiện; lưu log đã che PII. |
| 7 | **Dữ liệu để kiểm thử** | RoutingKey: `subscription.activated`; Seed: DB rỗng; Event: UserId=2001, Email='m1@example.test', PlanType='MONTHLY', Amount=10.00, EndDate=UtcNow+30d, Envelope v1. |
| 8 | **Kết quả mong đợi** | Tạo 1 dòng `NotificationRecipients` (`Role='MEMBER', PlanType='MONTHLY', IsActive=true`), 1 thông báo `'Welcome to Chef James Thew VIP Pass!'` (`TargetUrl='/recipes'`), bắn SignalR+FCM và gửi 1 email kích hoạt. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationEventProcessor.ProcessSubscriptionActivatedAsync; EmailDispatcher.SendMembershipActivatedAsync. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 2. NOT-EVENT-0002 — Event subscription.activated — Tạo mới NotificationRecipient với gói YEARLY ($100.00) hiển thị đúng định dạng tiền tệ [NOT-EVENT-0002]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 2 |
| 2 | **ID/Mã kiểm thử** | NOT-EVENT-0002 |
| 3 | **Tên kiểm thử** | Event subscription.activated — Tạo mới NotificationRecipient với gói YEARLY ($100.00) hiển thị đúng định dạng tiền tệ [NOT-EVENT-0002] |
| 4 | **Mô tả kiểm thử** | Kiểm tra `ProcessSubscriptionActivatedAsync` đồng bộ bảng `NotificationRecipients`, tạo thông báo chào mừng và gửi email: Tạo mới NotificationRecipient với gói YEARLY ($100.00) hiển thị đúng định dạng tiền tệ. |
| 5 | **Môi trường kiểm thử** | Môi trường Integration QA cô lập cho NotificationEventProcessor, RabbitMqNotificationWorker, EmailDispatcher và LegacyNotificationImporter; NotificationDbContext riêng, RabbitMQ broker/channel giả lập theo dõi ExchangeDeclare/QueueDeclare/BasicAck/BasicNack(requeue) và Dead-Letter Queue `jamesthew.notification.dead.queue`; spy cho NotificationsHub, ContestLiveHub, FCM và SMTP; không kết nối dịch vụ ngoài. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và cấu hình dữ liệu nền/stub: DB rỗng. 2) Đóng gói payload sự kiện (IntegrationEventEnvelope v1 hoặc legacy JSON) và kích hoạt: RoutingKey=`subscription.activated`, Payload: UserId=2002, PlanType='YEARLY', Amount=100.00, EndDate=UtcNow+365d. 3) Theo dõi luồng xử lý tại `NotificationEventProcessor` / `RabbitMqNotificationWorker` (hoặc Importer/EmailDispatcher). 4) Truy vấn lại SQL (`Notifications`, `NotificationRecipients`, `ImportMarkers`) và đối chiếu spy: Kiểm tra `NotificationRecipients`, `Notifications`, SignalR, FCM và `SendMembershipActivatedAsync`. 5) Xác nhận hành vi ACK/NACK/DLQ và tính lũy đẳng khi phát lại cùng sự kiện; lưu log đã che PII. |
| 7 | **Dữ liệu để kiểm thử** | RoutingKey: `subscription.activated`; Seed: DB rỗng; Event: UserId=2002, PlanType='YEARLY', Amount=100.00, EndDate=UtcNow+365d. |
| 8 | **Kết quả mong đợi** | Thông báo chứa chuỗi `'Your YEARLY pass ($100.00) is activated.'` và email chứa `'$100.00'`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationEventProcessor.ProcessSubscriptionActivatedAsync; EmailDispatcher.SendMembershipActivatedAsync. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 3. NOT-EVENT-0003 — Event subscription.activated — Cập nhật lại Recipient đã tồn tại (gia hạn từ FREE/hết hạn lên VIP active) [NOT-EVENT-0003]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 3 |
| 2 | **ID/Mã kiểm thử** | NOT-EVENT-0003 |
| 3 | **Tên kiểm thử** | Event subscription.activated — Cập nhật lại Recipient đã tồn tại (gia hạn từ FREE/hết hạn lên VIP active) [NOT-EVENT-0003] |
| 4 | **Mô tả kiểm thử** | Kiểm tra `ProcessSubscriptionActivatedAsync` đồng bộ bảng `NotificationRecipients`, tạo thông báo chào mừng và gửi email: Cập nhật lại Recipient đã tồn tại (gia hạn từ FREE/hết hạn lên VIP active). |
| 5 | **Môi trường kiểm thử** | Môi trường Integration QA cô lập cho NotificationEventProcessor, RabbitMqNotificationWorker, EmailDispatcher và LegacyNotificationImporter; NotificationDbContext riêng, RabbitMQ broker/channel giả lập theo dõi ExchangeDeclare/QueueDeclare/BasicAck/BasicNack(requeue) và Dead-Letter Queue `jamesthew.notification.dead.queue`; spy cho NotificationsHub, ContestLiveHub, FCM và SMTP; không kết nối dịch vụ ngoài. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và cấu hình dữ liệu nền/stub: Seed User 2001 (`Role='FREE', IsActive=false, SubscriptionEndUtc=null`). 2) Đóng gói payload sự kiện (IntegrationEventEnvelope v1 hoặc legacy JSON) và kích hoạt: RoutingKey=`subscription.activated`, Payload: UserId=2001, PlanType='MONTHLY', EndDate=UtcNow+30d. 3) Theo dõi luồng xử lý tại `NotificationEventProcessor` / `RabbitMqNotificationWorker` (hoặc Importer/EmailDispatcher). 4) Truy vấn lại SQL (`Notifications`, `NotificationRecipients`, `ImportMarkers`) và đối chiếu spy: Kiểm tra `NotificationRecipients`, `Notifications`, SignalR, FCM và `SendMembershipActivatedAsync`. 5) Xác nhận hành vi ACK/NACK/DLQ và tính lũy đẳng khi phát lại cùng sự kiện; lưu log đã che PII. |
| 7 | **Dữ liệu để kiểm thử** | RoutingKey: `subscription.activated`; Seed: Seed User 2001 (`Role='FREE', IsActive=false, SubscriptionEndUtc=null`); Event: UserId=2001, PlanType='MONTHLY', EndDate=UtcNow+30d. |
| 8 | **Kết quả mong đợi** | Cập nhật dòng `UserId=2001` hiện có sang `Role='MEMBER', PlanType='MONTHLY', IsActive=true`, không tạo dòng Recipient trùng PK. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationEventProcessor.ProcessSubscriptionActivatedAsync; EmailDispatcher.SendMembershipActivatedAsync. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 4. NOT-EVENT-0004 — Event subscription.activated — Cập nhật địa chỉ Email mới khi người dùng đổi email trước lúc gia hạn [NOT-EVENT-0004]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 4 |
| 2 | **ID/Mã kiểm thử** | NOT-EVENT-0004 |
| 3 | **Tên kiểm thử** | Event subscription.activated — Cập nhật địa chỉ Email mới khi người dùng đổi email trước lúc gia hạn [NOT-EVENT-0004] |
| 4 | **Mô tả kiểm thử** | Kiểm tra `ProcessSubscriptionActivatedAsync` đồng bộ bảng `NotificationRecipients`, tạo thông báo chào mừng và gửi email: Cập nhật địa chỉ Email mới khi người dùng đổi email trước lúc gia hạn. |
| 5 | **Môi trường kiểm thử** | Môi trường Integration QA cô lập cho NotificationEventProcessor, RabbitMqNotificationWorker, EmailDispatcher và LegacyNotificationImporter; NotificationDbContext riêng, RabbitMQ broker/channel giả lập theo dõi ExchangeDeclare/QueueDeclare/BasicAck/BasicNack(requeue) và Dead-Letter Queue `jamesthew.notification.dead.queue`; spy cho NotificationsHub, ContestLiveHub, FCM và SMTP; không kết nối dịch vụ ngoài. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và cấu hình dữ liệu nền/stub: Seed User 2001 (`Email='old@example.test'`). 2) Đóng gói payload sự kiện (IntegrationEventEnvelope v1 hoặc legacy JSON) và kích hoạt: RoutingKey=`subscription.activated`, Payload: UserId=2001, Email='new@example.test', EndDate=UtcNow+30d. 3) Theo dõi luồng xử lý tại `NotificationEventProcessor` / `RabbitMqNotificationWorker` (hoặc Importer/EmailDispatcher). 4) Truy vấn lại SQL (`Notifications`, `NotificationRecipients`, `ImportMarkers`) và đối chiếu spy: Kiểm tra `NotificationRecipients`, `Notifications`, SignalR, FCM và `SendMembershipActivatedAsync`. 5) Xác nhận hành vi ACK/NACK/DLQ và tính lũy đẳng khi phát lại cùng sự kiện; lưu log đã che PII. |
| 7 | **Dữ liệu để kiểm thử** | RoutingKey: `subscription.activated`; Seed: Seed User 2001 (`Email='old@example.test'`); Event: UserId=2001, Email='new@example.test', EndDate=UtcNow+30d. |
| 8 | **Kết quả mong đợi** | `Recipients.Find(2001).Email == 'new@example.test'` và email chào mừng gửi tới `'new@example.test'`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationEventProcessor.ProcessSubscriptionActivatedAsync; EmailDispatcher.SendMembershipActivatedAsync. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 5. NOT-EVENT-0005 — Event subscription.activated — Sự kiện có EndDate đã ở quá khứ (sự kiện trễ từ hàng đợi cũ) -> gán IsActive = false [NOT-EVENT-0005]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 5 |
| 2 | **ID/Mã kiểm thử** | NOT-EVENT-0005 |
| 3 | **Tên kiểm thử** | Event subscription.activated — Sự kiện có EndDate đã ở quá khứ (sự kiện trễ từ hàng đợi cũ) -> gán IsActive = false [NOT-EVENT-0005] |
| 4 | **Mô tả kiểm thử** | Kiểm tra `ProcessSubscriptionActivatedAsync` đồng bộ bảng `NotificationRecipients`, tạo thông báo chào mừng và gửi email: Sự kiện có EndDate đã ở quá khứ (sự kiện trễ từ hàng đợi cũ) -> gán IsActive = false. |
| 5 | **Môi trường kiểm thử** | Môi trường Integration QA cô lập cho NotificationEventProcessor, RabbitMqNotificationWorker, EmailDispatcher và LegacyNotificationImporter; NotificationDbContext riêng, RabbitMQ broker/channel giả lập theo dõi ExchangeDeclare/QueueDeclare/BasicAck/BasicNack(requeue) và Dead-Letter Queue `jamesthew.notification.dead.queue`; spy cho NotificationsHub, ContestLiveHub, FCM và SMTP; không kết nối dịch vụ ngoài. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và cấu hình dữ liệu nền/stub: DB rỗng. 2) Đóng gói payload sự kiện (IntegrationEventEnvelope v1 hoặc legacy JSON) và kích hoạt: RoutingKey=`subscription.activated`, Payload: UserId=2001, EndDate=UtcNow-1h. 3) Theo dõi luồng xử lý tại `NotificationEventProcessor` / `RabbitMqNotificationWorker` (hoặc Importer/EmailDispatcher). 4) Truy vấn lại SQL (`Notifications`, `NotificationRecipients`, `ImportMarkers`) và đối chiếu spy: Kiểm tra `NotificationRecipients`, `Notifications`, SignalR, FCM và `SendMembershipActivatedAsync`. 5) Xác nhận hành vi ACK/NACK/DLQ và tính lũy đẳng khi phát lại cùng sự kiện; lưu log đã che PII. |
| 7 | **Dữ liệu để kiểm thử** | RoutingKey: `subscription.activated`; Seed: DB rỗng; Event: UserId=2001, EndDate=UtcNow-1h. |
| 8 | **Kết quả mong đợi** | `recipient.IsActive == false` (do `normalizedEndUtc > DateTime.UtcNow` là `false`), vẫn ghi nhận lịch sử thông báo. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationEventProcessor.ProcessSubscriptionActivatedAsync; EmailDispatcher.SendMembershipActivatedAsync. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 6. NOT-EVENT-0006 — Event subscription.activated — Sự kiện có EndDate đúng bằng UtcNow -> gán IsActive = false tại biên [NOT-EVENT-0006]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 6 |
| 2 | **ID/Mã kiểm thử** | NOT-EVENT-0006 |
| 3 | **Tên kiểm thử** | Event subscription.activated — Sự kiện có EndDate đúng bằng UtcNow -> gán IsActive = false tại biên [NOT-EVENT-0006] |
| 4 | **Mô tả kiểm thử** | Kiểm tra `ProcessSubscriptionActivatedAsync` đồng bộ bảng `NotificationRecipients`, tạo thông báo chào mừng và gửi email: Sự kiện có EndDate đúng bằng UtcNow -> gán IsActive = false tại biên. |
| 5 | **Môi trường kiểm thử** | Môi trường Integration QA cô lập cho NotificationEventProcessor, RabbitMqNotificationWorker, EmailDispatcher và LegacyNotificationImporter; NotificationDbContext riêng, RabbitMQ broker/channel giả lập theo dõi ExchangeDeclare/QueueDeclare/BasicAck/BasicNack(requeue) và Dead-Letter Queue `jamesthew.notification.dead.queue`; spy cho NotificationsHub, ContestLiveHub, FCM và SMTP; không kết nối dịch vụ ngoài. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và cấu hình dữ liệu nền/stub: DB rỗng. 2) Đóng gói payload sự kiện (IntegrationEventEnvelope v1 hoặc legacy JSON) và kích hoạt: RoutingKey=`subscription.activated`, Payload: UserId=2001, EndDate=UtcNow. 3) Theo dõi luồng xử lý tại `NotificationEventProcessor` / `RabbitMqNotificationWorker` (hoặc Importer/EmailDispatcher). 4) Truy vấn lại SQL (`Notifications`, `NotificationRecipients`, `ImportMarkers`) và đối chiếu spy: Kiểm tra `NotificationRecipients`, `Notifications`, SignalR, FCM và `SendMembershipActivatedAsync`. 5) Xác nhận hành vi ACK/NACK/DLQ và tính lũy đẳng khi phát lại cùng sự kiện; lưu log đã che PII. |
| 7 | **Dữ liệu để kiểm thử** | RoutingKey: `subscription.activated`; Seed: DB rỗng; Event: UserId=2001, EndDate=UtcNow. |
| 8 | **Kết quả mong đợi** | `recipient.IsActive == false`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationEventProcessor.ProcessSubscriptionActivatedAsync; EmailDispatcher.SendMembershipActivatedAsync. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 7. NOT-EVENT-0007 — Event subscription.activated — Chuẩn hóa EndDate có DateTimeKind.Unspecified thành UTC chính xác [NOT-EVENT-0007]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 7 |
| 2 | **ID/Mã kiểm thử** | NOT-EVENT-0007 |
| 3 | **Tên kiểm thử** | Event subscription.activated — Chuẩn hóa EndDate có DateTimeKind.Unspecified thành UTC chính xác [NOT-EVENT-0007] |
| 4 | **Mô tả kiểm thử** | Kiểm tra `ProcessSubscriptionActivatedAsync` đồng bộ bảng `NotificationRecipients`, tạo thông báo chào mừng và gửi email: Chuẩn hóa EndDate có DateTimeKind.Unspecified thành UTC chính xác. |
| 5 | **Môi trường kiểm thử** | Môi trường Integration QA cô lập cho NotificationEventProcessor, RabbitMqNotificationWorker, EmailDispatcher và LegacyNotificationImporter; NotificationDbContext riêng, RabbitMQ broker/channel giả lập theo dõi ExchangeDeclare/QueueDeclare/BasicAck/BasicNack(requeue) và Dead-Letter Queue `jamesthew.notification.dead.queue`; spy cho NotificationsHub, ContestLiveHub, FCM và SMTP; không kết nối dịch vụ ngoài. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và cấu hình dữ liệu nền/stub: DB rỗng. 2) Đóng gói payload sự kiện (IntegrationEventEnvelope v1 hoặc legacy JSON) và kích hoạt: RoutingKey=`subscription.activated`, Payload: EndDate = DateTime(2030,1,15,0,0,0, Unspecified). 3) Theo dõi luồng xử lý tại `NotificationEventProcessor` / `RabbitMqNotificationWorker` (hoặc Importer/EmailDispatcher). 4) Truy vấn lại SQL (`Notifications`, `NotificationRecipients`, `ImportMarkers`) và đối chiếu spy: Kiểm tra `NotificationRecipients`, `Notifications`, SignalR, FCM và `SendMembershipActivatedAsync`. 5) Xác nhận hành vi ACK/NACK/DLQ và tính lũy đẳng khi phát lại cùng sự kiện; lưu log đã che PII. |
| 7 | **Dữ liệu để kiểm thử** | RoutingKey: `subscription.activated`; Seed: DB rỗng; Event: EndDate = DateTime(2030,1,15,0,0,0, Unspecified). |
| 8 | **Kết quả mong đợi** | `SubscriptionEndUtc` lưu với `Kind=Utc` đúng mốc `2030-01-15T00:00:00Z`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationEventProcessor.ProcessSubscriptionActivatedAsync; EmailDispatcher.SendMembershipActivatedAsync. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 8. NOT-EVENT-0008 — Event subscription.activated — Chuẩn hóa EndDate có DateTimeKind.Local sang UniversalTime [NOT-EVENT-0008]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 8 |
| 2 | **ID/Mã kiểm thử** | NOT-EVENT-0008 |
| 3 | **Tên kiểm thử** | Event subscription.activated — Chuẩn hóa EndDate có DateTimeKind.Local sang UniversalTime [NOT-EVENT-0008] |
| 4 | **Mô tả kiểm thử** | Kiểm tra `ProcessSubscriptionActivatedAsync` đồng bộ bảng `NotificationRecipients`, tạo thông báo chào mừng và gửi email: Chuẩn hóa EndDate có DateTimeKind.Local sang UniversalTime. |
| 5 | **Môi trường kiểm thử** | Môi trường Integration QA cô lập cho NotificationEventProcessor, RabbitMqNotificationWorker, EmailDispatcher và LegacyNotificationImporter; NotificationDbContext riêng, RabbitMQ broker/channel giả lập theo dõi ExchangeDeclare/QueueDeclare/BasicAck/BasicNack(requeue) và Dead-Letter Queue `jamesthew.notification.dead.queue`; spy cho NotificationsHub, ContestLiveHub, FCM và SMTP; không kết nối dịch vụ ngoài. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và cấu hình dữ liệu nền/stub: DB rỗng. 2) Đóng gói payload sự kiện (IntegrationEventEnvelope v1 hoặc legacy JSON) và kích hoạt: RoutingKey=`subscription.activated`, Payload: EndDate kiểu Local (+07:00). 3) Theo dõi luồng xử lý tại `NotificationEventProcessor` / `RabbitMqNotificationWorker` (hoặc Importer/EmailDispatcher). 4) Truy vấn lại SQL (`Notifications`, `NotificationRecipients`, `ImportMarkers`) và đối chiếu spy: Kiểm tra `NotificationRecipients`, `Notifications`, SignalR, FCM và `SendMembershipActivatedAsync`. 5) Xác nhận hành vi ACK/NACK/DLQ và tính lũy đẳng khi phát lại cùng sự kiện; lưu log đã che PII. |
| 7 | **Dữ liệu để kiểm thử** | RoutingKey: `subscription.activated`; Seed: DB rỗng; Event: EndDate kiểu Local (+07:00). |
| 8 | **Kết quả mong đợi** | Chuyển đổi `.ToUniversalTime()` chính xác trước khi lưu và so sánh `DateTime.UtcNow`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationEventProcessor.ProcessSubscriptionActivatedAsync; EmailDispatcher.SendMembershipActivatedAsync. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 9. NOT-EVENT-0009 — Event subscription.activated — Định dạng EventKey chuẩn `subscription.activated:{UserId}:{Timestamp.Ticks}` [NOT-EVENT-0009]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 9 |
| 2 | **ID/Mã kiểm thử** | NOT-EVENT-0009 |
| 3 | **Tên kiểm thử** | Event subscription.activated — Định dạng EventKey chuẩn `subscription.activated:{UserId}:{Timestamp.Ticks}` [NOT-EVENT-0009] |
| 4 | **Mô tả kiểm thử** | Kiểm tra `ProcessSubscriptionActivatedAsync` đồng bộ bảng `NotificationRecipients`, tạo thông báo chào mừng và gửi email: Định dạng EventKey chuẩn `subscription.activated:{UserId}:{Timestamp.Ticks}`. |
| 5 | **Môi trường kiểm thử** | Môi trường Integration QA cô lập cho NotificationEventProcessor, RabbitMqNotificationWorker, EmailDispatcher và LegacyNotificationImporter; NotificationDbContext riêng, RabbitMQ broker/channel giả lập theo dõi ExchangeDeclare/QueueDeclare/BasicAck/BasicNack(requeue) và Dead-Letter Queue `jamesthew.notification.dead.queue`; spy cho NotificationsHub, ContestLiveHub, FCM và SMTP; không kết nối dịch vụ ngoài. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và cấu hình dữ liệu nền/stub: DB rỗng. 2) Đóng gói payload sự kiện (IntegrationEventEnvelope v1 hoặc legacy JSON) và kích hoạt: RoutingKey=`subscription.activated`, Payload: UserId=2001, Timestamp=2026-12-19T02:00:00Z. 3) Theo dõi luồng xử lý tại `NotificationEventProcessor` / `RabbitMqNotificationWorker` (hoặc Importer/EmailDispatcher). 4) Truy vấn lại SQL (`Notifications`, `NotificationRecipients`, `ImportMarkers`) và đối chiếu spy: Kiểm tra `NotificationRecipients`, `Notifications`, SignalR, FCM và `SendMembershipActivatedAsync`. 5) Xác nhận hành vi ACK/NACK/DLQ và tính lũy đẳng khi phát lại cùng sự kiện; lưu log đã che PII. |
| 7 | **Dữ liệu để kiểm thử** | RoutingKey: `subscription.activated`; Seed: DB rỗng; Event: UserId=2001, Timestamp=2026-12-19T02:00:00Z. |
| 8 | **Kết quả mong đợi** | Bản ghi `Notifications` lưu đúng `EventKey='subscription.activated:2001:' + Timestamp.Ticks`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationEventProcessor.ProcessSubscriptionActivatedAsync; EmailDispatcher.SendMembershipActivatedAsync. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 10. NOT-EVENT-0010 — Event subscription.activated — Idempotency khi RabbitMQ phát lặp cùng một sự kiện kích hoạt 2 lần [NOT-EVENT-0010]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 10 |
| 2 | **ID/Mã kiểm thử** | NOT-EVENT-0010 |
| 3 | **Tên kiểm thử** | Event subscription.activated — Idempotency khi RabbitMQ phát lặp cùng một sự kiện kích hoạt 2 lần [NOT-EVENT-0010] |
| 4 | **Mô tả kiểm thử** | Kiểm tra `ProcessSubscriptionActivatedAsync` đồng bộ bảng `NotificationRecipients`, tạo thông báo chào mừng và gửi email: Idempotency khi RabbitMQ phát lặp cùng một sự kiện kích hoạt 2 lần. |
| 5 | **Môi trường kiểm thử** | Môi trường Integration QA cô lập cho NotificationEventProcessor, RabbitMqNotificationWorker, EmailDispatcher và LegacyNotificationImporter; NotificationDbContext riêng, RabbitMQ broker/channel giả lập theo dõi ExchangeDeclare/QueueDeclare/BasicAck/BasicNack(requeue) và Dead-Letter Queue `jamesthew.notification.dead.queue`; spy cho NotificationsHub, ContestLiveHub, FCM và SMTP; không kết nối dịch vụ ngoài. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và cấu hình dữ liệu nền/stub: DB rỗng. 2) Đóng gói payload sự kiện (IntegrationEventEnvelope v1 hoặc legacy JSON) và kích hoạt: RoutingKey=`subscription.activated`, Payload: Phát 2 lần cùng payload `UserId=2001, Timestamp=T0`. 3) Theo dõi luồng xử lý tại `NotificationEventProcessor` / `RabbitMqNotificationWorker` (hoặc Importer/EmailDispatcher). 4) Truy vấn lại SQL (`Notifications`, `NotificationRecipients`, `ImportMarkers`) và đối chiếu spy: Kiểm tra `NotificationRecipients`, `Notifications`, SignalR, FCM và `SendMembershipActivatedAsync`. 5) Xác nhận hành vi ACK/NACK/DLQ và tính lũy đẳng khi phát lại cùng sự kiện; lưu log đã che PII. |
| 7 | **Dữ liệu để kiểm thử** | RoutingKey: `subscription.activated`; Seed: DB rỗng; Event: Phát 2 lần cùng payload `UserId=2001, Timestamp=T0`. |
| 8 | **Kết quả mong đợi** | Lần 2 thấy `EventKey` đã tồn tại trong `Notifications` nên không chèn thông báo in-app thứ 2 và không bắn SignalR/FCM lặp. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationEventProcessor.ProcessSubscriptionActivatedAsync; EmailDispatcher.SendMembershipActivatedAsync. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 11. NOT-EVENT-0011 — Event subscription.activated — Người dùng gia hạn lần 2 ở thời điểm mới (Timestamp.Ticks khác) vẫn nhận thông báo chào mừng mới [NOT-EVENT-0011]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 11 |
| 2 | **ID/Mã kiểm thử** | NOT-EVENT-0011 |
| 3 | **Tên kiểm thử** | Event subscription.activated — Người dùng gia hạn lần 2 ở thời điểm mới (Timestamp.Ticks khác) vẫn nhận thông báo chào mừng mới [NOT-EVENT-0011] |
| 4 | **Mô tả kiểm thử** | Kiểm tra `ProcessSubscriptionActivatedAsync` đồng bộ bảng `NotificationRecipients`, tạo thông báo chào mừng và gửi email: Người dùng gia hạn lần 2 ở thời điểm mới (Timestamp.Ticks khác) vẫn nhận thông báo chào mừng mới. |
| 5 | **Môi trường kiểm thử** | Môi trường Integration QA cô lập cho NotificationEventProcessor, RabbitMqNotificationWorker, EmailDispatcher và LegacyNotificationImporter; NotificationDbContext riêng, RabbitMQ broker/channel giả lập theo dõi ExchangeDeclare/QueueDeclare/BasicAck/BasicNack(requeue) và Dead-Letter Queue `jamesthew.notification.dead.queue`; spy cho NotificationsHub, ContestLiveHub, FCM và SMTP; không kết nối dịch vụ ngoài. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và cấu hình dữ liệu nền/stub: User 2001 đã có thông báo kích hoạt ở `T0`. 2) Đóng gói payload sự kiện (IntegrationEventEnvelope v1 hoặc legacy JSON) và kích hoạt: RoutingKey=`subscription.activated`, Payload: Phát sự kiện gia hạn mới ở `T1 > T0`. 3) Theo dõi luồng xử lý tại `NotificationEventProcessor` / `RabbitMqNotificationWorker` (hoặc Importer/EmailDispatcher). 4) Truy vấn lại SQL (`Notifications`, `NotificationRecipients`, `ImportMarkers`) và đối chiếu spy: Kiểm tra `NotificationRecipients`, `Notifications`, SignalR, FCM và `SendMembershipActivatedAsync`. 5) Xác nhận hành vi ACK/NACK/DLQ và tính lũy đẳng khi phát lại cùng sự kiện; lưu log đã che PII. |
| 7 | **Dữ liệu để kiểm thử** | RoutingKey: `subscription.activated`; Seed: User 2001 đã có thông báo kích hoạt ở `T0`; Event: Phát sự kiện gia hạn mới ở `T1 > T0`. |
| 8 | **Kết quả mong đợi** | `Timestamp.Ticks` khác nên tạo thông báo thứ 2 hợp lệ và kéo dài `SubscriptionEndUtc`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationEventProcessor.ProcessSubscriptionActivatedAsync; EmailDispatcher.SendMembershipActivatedAsync. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 12. NOT-EVENT-0012 — Event subscription.activated — Deserialize thành công định dạng IntegrationEventEnvelope v1 camelCase [NOT-EVENT-0012]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 12 |
| 2 | **ID/Mã kiểm thử** | NOT-EVENT-0012 |
| 3 | **Tên kiểm thử** | Event subscription.activated — Deserialize thành công định dạng IntegrationEventEnvelope v1 camelCase [NOT-EVENT-0012] |
| 4 | **Mô tả kiểm thử** | Kiểm tra `ProcessSubscriptionActivatedAsync` đồng bộ bảng `NotificationRecipients`, tạo thông báo chào mừng và gửi email: Deserialize thành công định dạng IntegrationEventEnvelope v1 camelCase. |
| 5 | **Môi trường kiểm thử** | Môi trường Integration QA cô lập cho NotificationEventProcessor, RabbitMqNotificationWorker, EmailDispatcher và LegacyNotificationImporter; NotificationDbContext riêng, RabbitMQ broker/channel giả lập theo dõi ExchangeDeclare/QueueDeclare/BasicAck/BasicNack(requeue) và Dead-Letter Queue `jamesthew.notification.dead.queue`; spy cho NotificationsHub, ContestLiveHub, FCM và SMTP; không kết nối dịch vụ ngoài. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và cấu hình dữ liệu nền/stub: DB rỗng. 2) Đóng gói payload sự kiện (IntegrationEventEnvelope v1 hoặc legacy JSON) và kích hoạt: RoutingKey=`subscription.activated`, Payload: `{"eventId":"...","payload":{"userId":2001,...}}`. 3) Theo dõi luồng xử lý tại `NotificationEventProcessor` / `RabbitMqNotificationWorker` (hoặc Importer/EmailDispatcher). 4) Truy vấn lại SQL (`Notifications`, `NotificationRecipients`, `ImportMarkers`) và đối chiếu spy: Kiểm tra `NotificationRecipients`, `Notifications`, SignalR, FCM và `SendMembershipActivatedAsync`. 5) Xác nhận hành vi ACK/NACK/DLQ và tính lũy đẳng khi phát lại cùng sự kiện; lưu log đã che PII. |
| 7 | **Dữ liệu để kiểm thử** | RoutingKey: `subscription.activated`; Seed: DB rỗng; Event: `{"eventId":"...","payload":{"userId":2001,...}}`. |
| 8 | **Kết quả mong đợi** | Xử lý thành công trọn vẹn. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationEventProcessor.ProcessSubscriptionActivatedAsync; EmailDispatcher.SendMembershipActivatedAsync. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 13. NOT-EVENT-0013 — Event subscription.activated — Deserialize thành công định dạng IntegrationEventEnvelope PascalCase Payload [NOT-EVENT-0013]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 13 |
| 2 | **ID/Mã kiểm thử** | NOT-EVENT-0013 |
| 3 | **Tên kiểm thử** | Event subscription.activated — Deserialize thành công định dạng IntegrationEventEnvelope PascalCase Payload [NOT-EVENT-0013] |
| 4 | **Mô tả kiểm thử** | Kiểm tra `ProcessSubscriptionActivatedAsync` đồng bộ bảng `NotificationRecipients`, tạo thông báo chào mừng và gửi email: Deserialize thành công định dạng IntegrationEventEnvelope PascalCase Payload. |
| 5 | **Môi trường kiểm thử** | Môi trường Integration QA cô lập cho NotificationEventProcessor, RabbitMqNotificationWorker, EmailDispatcher và LegacyNotificationImporter; NotificationDbContext riêng, RabbitMQ broker/channel giả lập theo dõi ExchangeDeclare/QueueDeclare/BasicAck/BasicNack(requeue) và Dead-Letter Queue `jamesthew.notification.dead.queue`; spy cho NotificationsHub, ContestLiveHub, FCM và SMTP; không kết nối dịch vụ ngoài. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và cấu hình dữ liệu nền/stub: DB rỗng. 2) Đóng gói payload sự kiện (IntegrationEventEnvelope v1 hoặc legacy JSON) và kích hoạt: RoutingKey=`subscription.activated`, Payload: `{"EventId":"...","Payload":{"UserId":2001,...}}`. 3) Theo dõi luồng xử lý tại `NotificationEventProcessor` / `RabbitMqNotificationWorker` (hoặc Importer/EmailDispatcher). 4) Truy vấn lại SQL (`Notifications`, `NotificationRecipients`, `ImportMarkers`) và đối chiếu spy: Kiểm tra `NotificationRecipients`, `Notifications`, SignalR, FCM và `SendMembershipActivatedAsync`. 5) Xác nhận hành vi ACK/NACK/DLQ và tính lũy đẳng khi phát lại cùng sự kiện; lưu log đã che PII. |
| 7 | **Dữ liệu để kiểm thử** | RoutingKey: `subscription.activated`; Seed: DB rỗng; Event: `{"EventId":"...","Payload":{"UserId":2001,...}}`. |
| 8 | **Kết quả mong đợi** | Bộ đọc JSON không phân biệt hoa thường giải mã chính xác. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationEventProcessor.ProcessSubscriptionActivatedAsync; EmailDispatcher.SendMembershipActivatedAsync. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 14. NOT-EVENT-0014 — Event subscription.activated — Deserialize tương thích ngược payload DTO trực tiếp không bọc envelope [NOT-EVENT-0014]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 14 |
| 2 | **ID/Mã kiểm thử** | NOT-EVENT-0014 |
| 3 | **Tên kiểm thử** | Event subscription.activated — Deserialize tương thích ngược payload DTO trực tiếp không bọc envelope [NOT-EVENT-0014] |
| 4 | **Mô tả kiểm thử** | Kiểm tra `ProcessSubscriptionActivatedAsync` đồng bộ bảng `NotificationRecipients`, tạo thông báo chào mừng và gửi email: Deserialize tương thích ngược payload DTO trực tiếp không bọc envelope. |
| 5 | **Môi trường kiểm thử** | Môi trường Integration QA cô lập cho NotificationEventProcessor, RabbitMqNotificationWorker, EmailDispatcher và LegacyNotificationImporter; NotificationDbContext riêng, RabbitMQ broker/channel giả lập theo dõi ExchangeDeclare/QueueDeclare/BasicAck/BasicNack(requeue) và Dead-Letter Queue `jamesthew.notification.dead.queue`; spy cho NotificationsHub, ContestLiveHub, FCM và SMTP; không kết nối dịch vụ ngoài. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và cấu hình dữ liệu nền/stub: DB rỗng. 2) Đóng gói payload sự kiện (IntegrationEventEnvelope v1 hoặc legacy JSON) và kích hoạt: RoutingKey=`subscription.activated`, Payload: `{"userId":2001,"email":"m1@example.test",...}`. 3) Theo dõi luồng xử lý tại `NotificationEventProcessor` / `RabbitMqNotificationWorker` (hoặc Importer/EmailDispatcher). 4) Truy vấn lại SQL (`Notifications`, `NotificationRecipients`, `ImportMarkers`) và đối chiếu spy: Kiểm tra `NotificationRecipients`, `Notifications`, SignalR, FCM và `SendMembershipActivatedAsync`. 5) Xác nhận hành vi ACK/NACK/DLQ và tính lũy đẳng khi phát lại cùng sự kiện; lưu log đã che PII. |
| 7 | **Dữ liệu để kiểm thử** | RoutingKey: `subscription.activated`; Seed: DB rỗng; Event: `{"userId":2001,"email":"m1@example.test",...}`. |
| 8 | **Kết quả mong đợi** | Xử lý thành công định dạng legacy direct DTO. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationEventProcessor.ProcessSubscriptionActivatedAsync; EmailDispatcher.SendMembershipActivatedAsync. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 15. NOT-EVENT-0015 — Event subscription.activated — Mã hóa HTML chống XSS trên PlanType trong email kích hoạt [NOT-EVENT-0015]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 15 |
| 2 | **ID/Mã kiểm thử** | NOT-EVENT-0015 |
| 3 | **Tên kiểm thử** | Event subscription.activated — Mã hóa HTML chống XSS trên PlanType trong email kích hoạt [NOT-EVENT-0015] |
| 4 | **Mô tả kiểm thử** | Kiểm tra `ProcessSubscriptionActivatedAsync` đồng bộ bảng `NotificationRecipients`, tạo thông báo chào mừng và gửi email: Mã hóa HTML chống XSS trên PlanType trong email kích hoạt. |
| 5 | **Môi trường kiểm thử** | Môi trường Integration QA cô lập cho NotificationEventProcessor, RabbitMqNotificationWorker, EmailDispatcher và LegacyNotificationImporter; NotificationDbContext riêng, RabbitMQ broker/channel giả lập theo dõi ExchangeDeclare/QueueDeclare/BasicAck/BasicNack(requeue) và Dead-Letter Queue `jamesthew.notification.dead.queue`; spy cho NotificationsHub, ContestLiveHub, FCM và SMTP; không kết nối dịch vụ ngoài. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và cấu hình dữ liệu nền/stub: SMTP bật. 2) Đóng gói payload sự kiện (IntegrationEventEnvelope v1 hoặc legacy JSON) và kích hoạt: RoutingKey=`subscription.activated`, Payload: `PlanType='<script>alert(1)</script>'`, Amount=10. 3) Theo dõi luồng xử lý tại `NotificationEventProcessor` / `RabbitMqNotificationWorker` (hoặc Importer/EmailDispatcher). 4) Truy vấn lại SQL (`Notifications`, `NotificationRecipients`, `ImportMarkers`) và đối chiếu spy: Kiểm tra `NotificationRecipients`, `Notifications`, SignalR, FCM và `SendMembershipActivatedAsync`. 5) Xác nhận hành vi ACK/NACK/DLQ và tính lũy đẳng khi phát lại cùng sự kiện; lưu log đã che PII. |
| 7 | **Dữ liệu để kiểm thử** | RoutingKey: `subscription.activated`; Seed: SMTP bật; Event: `PlanType='<script>alert(1)</script>'`, Amount=10. |
| 8 | **Kết quả mong đợi** | `EmailDispatcher.SendMembershipActivatedAsync` gọi `WebUtility.HtmlEncode(message.PlanType)` chặn thực thi mã độc trong mail client. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationEventProcessor.ProcessSubscriptionActivatedAsync; EmailDispatcher.SendMembershipActivatedAsync. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 16. NOT-EVENT-0016 — Event subscription.activated — Khi SMTP chưa cấu hình -> vẫn lưu Recipient, lưu Notification và bắn SignalR/FCM bình thường [NOT-EVENT-0016]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 16 |
| 2 | **ID/Mã kiểm thử** | NOT-EVENT-0016 |
| 3 | **Tên kiểm thử** | Event subscription.activated — Khi SMTP chưa cấu hình -> vẫn lưu Recipient, lưu Notification và bắn SignalR/FCM bình thường [NOT-EVENT-0016] |
| 4 | **Mô tả kiểm thử** | Kiểm tra `ProcessSubscriptionActivatedAsync` đồng bộ bảng `NotificationRecipients`, tạo thông báo chào mừng và gửi email: Khi SMTP chưa cấu hình -> vẫn lưu Recipient, lưu Notification và bắn SignalR/FCM bình thường. |
| 5 | **Môi trường kiểm thử** | Môi trường Integration QA cô lập cho NotificationEventProcessor, RabbitMqNotificationWorker, EmailDispatcher và LegacyNotificationImporter; NotificationDbContext riêng, RabbitMQ broker/channel giả lập theo dõi ExchangeDeclare/QueueDeclare/BasicAck/BasicNack(requeue) và Dead-Letter Queue `jamesthew.notification.dead.queue`; spy cho NotificationsHub, ContestLiveHub, FCM và SMTP; không kết nối dịch vụ ngoài. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và cấu hình dữ liệu nền/stub: SMTP tắt (`Smtp:Host=''`). 2) Đóng gói payload sự kiện (IntegrationEventEnvelope v1 hoặc legacy JSON) và kích hoạt: RoutingKey=`subscription.activated`, Payload: UserId=2001, PlanType='MONTHLY', EndDate=+30d. 3) Theo dõi luồng xử lý tại `NotificationEventProcessor` / `RabbitMqNotificationWorker` (hoặc Importer/EmailDispatcher). 4) Truy vấn lại SQL (`Notifications`, `NotificationRecipients`, `ImportMarkers`) và đối chiếu spy: Kiểm tra `NotificationRecipients`, `Notifications`, SignalR, FCM và `SendMembershipActivatedAsync`. 5) Xác nhận hành vi ACK/NACK/DLQ và tính lũy đẳng khi phát lại cùng sự kiện; lưu log đã che PII. |
| 7 | **Dữ liệu để kiểm thử** | RoutingKey: `subscription.activated`; Seed: SMTP tắt (`Smtp:Host=''`); Event: UserId=2001, PlanType='MONTHLY', EndDate=+30d. |
| 8 | **Kết quả mong đợi** | Không ném lỗi; DB lưu đủ Recipient + Notification, SignalR/FCM chạy bình thường, chỉ bỏ qua gửi mail. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationEventProcessor.ProcessSubscriptionActivatedAsync; EmailDispatcher.SendMembershipActivatedAsync. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 17. NOT-EVENT-0017 — Event subscription.activated — Khi SMTP ném SmtpException (server mail sập) -> consumer vẫn hoàn tất không làm rơi thông báo in-app [NOT-EVENT-0017]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 17 |
| 2 | **ID/Mã kiểm thử** | NOT-EVENT-0017 |
| 3 | **Tên kiểm thử** | Event subscription.activated — Khi SMTP ném SmtpException (server mail sập) -> consumer vẫn hoàn tất không làm rơi thông báo in-app [NOT-EVENT-0017] |
| 4 | **Mô tả kiểm thử** | Kiểm tra `ProcessSubscriptionActivatedAsync` đồng bộ bảng `NotificationRecipients`, tạo thông báo chào mừng và gửi email: Khi SMTP ném SmtpException (server mail sập) -> consumer vẫn hoàn tất không làm rơi thông báo in-app. |
| 5 | **Môi trường kiểm thử** | Môi trường Integration QA cô lập cho NotificationEventProcessor, RabbitMqNotificationWorker, EmailDispatcher và LegacyNotificationImporter; NotificationDbContext riêng, RabbitMQ broker/channel giả lập theo dõi ExchangeDeclare/QueueDeclare/BasicAck/BasicNack(requeue) và Dead-Letter Queue `jamesthew.notification.dead.queue`; spy cho NotificationsHub, ContestLiveHub, FCM và SMTP; không kết nối dịch vụ ngoài. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và cấu hình dữ liệu nền/stub: SMTP ném lỗi kết nối. 2) Đóng gói payload sự kiện (IntegrationEventEnvelope v1 hoặc legacy JSON) và kích hoạt: RoutingKey=`subscription.activated`, Payload: UserId=2001, EndDate=+30d. 3) Theo dõi luồng xử lý tại `NotificationEventProcessor` / `RabbitMqNotificationWorker` (hoặc Importer/EmailDispatcher). 4) Truy vấn lại SQL (`Notifications`, `NotificationRecipients`, `ImportMarkers`) và đối chiếu spy: Kiểm tra `NotificationRecipients`, `Notifications`, SignalR, FCM và `SendMembershipActivatedAsync`. 5) Xác nhận hành vi ACK/NACK/DLQ và tính lũy đẳng khi phát lại cùng sự kiện; lưu log đã che PII. |
| 7 | **Dữ liệu để kiểm thử** | RoutingKey: `subscription.activated`; Seed: SMTP ném lỗi kết nối; Event: UserId=2001, EndDate=+30d. |
| 8 | **Kết quả mong đợi** | `EmailDispatcher` bắt ngoại lệ và trả `false`; consumer vẫn ACK message, không lặp vô hạn. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationEventProcessor.ProcessSubscriptionActivatedAsync; EmailDispatcher.SendMembershipActivatedAsync. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 18. NOT-EVENT-0018 — Event subscription.activated — Đẩy SignalR `notificationReceived` vào đúng group `'2001'` khi kích hoạt gói [NOT-EVENT-0018]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 18 |
| 2 | **ID/Mã kiểm thử** | NOT-EVENT-0018 |
| 3 | **Tên kiểm thử** | Event subscription.activated — Đẩy SignalR `notificationReceived` vào đúng group `'2001'` khi kích hoạt gói [NOT-EVENT-0018] |
| 4 | **Mô tả kiểm thử** | Kiểm tra `ProcessSubscriptionActivatedAsync` đồng bộ bảng `NotificationRecipients`, tạo thông báo chào mừng và gửi email: Đẩy SignalR `notificationReceived` vào đúng group `'2001'` khi kích hoạt gói. |
| 5 | **Môi trường kiểm thử** | Môi trường Integration QA cô lập cho NotificationEventProcessor, RabbitMqNotificationWorker, EmailDispatcher và LegacyNotificationImporter; NotificationDbContext riêng, RabbitMQ broker/channel giả lập theo dõi ExchangeDeclare/QueueDeclare/BasicAck/BasicNack(requeue) và Dead-Letter Queue `jamesthew.notification.dead.queue`; spy cho NotificationsHub, ContestLiveHub, FCM và SMTP; không kết nối dịch vụ ngoài. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và cấu hình dữ liệu nền/stub: User 2001 đang mở kết nối SignalR. 2) Đóng gói payload sự kiện (IntegrationEventEnvelope v1 hoặc legacy JSON) và kích hoạt: RoutingKey=`subscription.activated`, Payload: UserId=2001, EndDate=+30d. 3) Theo dõi luồng xử lý tại `NotificationEventProcessor` / `RabbitMqNotificationWorker` (hoặc Importer/EmailDispatcher). 4) Truy vấn lại SQL (`Notifications`, `NotificationRecipients`, `ImportMarkers`) và đối chiếu spy: Kiểm tra `NotificationRecipients`, `Notifications`, SignalR, FCM và `SendMembershipActivatedAsync`. 5) Xác nhận hành vi ACK/NACK/DLQ và tính lũy đẳng khi phát lại cùng sự kiện; lưu log đã che PII. |
| 7 | **Dữ liệu để kiểm thử** | RoutingKey: `subscription.activated`; Seed: User 2001 đang mở kết nối SignalR; Event: UserId=2001, EndDate=+30d. |
| 8 | **Kết quả mong đợi** | Group `'2001'` nhận ngay `NotificationDto` có `TargetUrl='/recipes'`; group `'2002'` không nhận. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationEventProcessor.ProcessSubscriptionActivatedAsync; EmailDispatcher.SendMembershipActivatedAsync. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 19. NOT-EVENT-0019 — Event subscription.activated — Đẩy FCM push tới toàn bộ thiết bị đã đăng ký của User 2001 ngay khi lên VIP [NOT-EVENT-0019]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 19 |
| 2 | **ID/Mã kiểm thử** | NOT-EVENT-0019 |
| 3 | **Tên kiểm thử** | Event subscription.activated — Đẩy FCM push tới toàn bộ thiết bị đã đăng ký của User 2001 ngay khi lên VIP [NOT-EVENT-0019] |
| 4 | **Mô tả kiểm thử** | Kiểm tra `ProcessSubscriptionActivatedAsync` đồng bộ bảng `NotificationRecipients`, tạo thông báo chào mừng và gửi email: Đẩy FCM push tới toàn bộ thiết bị đã đăng ký của User 2001 ngay khi lên VIP. |
| 5 | **Môi trường kiểm thử** | Môi trường Integration QA cô lập cho NotificationEventProcessor, RabbitMqNotificationWorker, EmailDispatcher và LegacyNotificationImporter; NotificationDbContext riêng, RabbitMQ broker/channel giả lập theo dõi ExchangeDeclare/QueueDeclare/BasicAck/BasicNack(requeue) và Dead-Letter Queue `jamesthew.notification.dead.queue`; spy cho NotificationsHub, ContestLiveHub, FCM và SMTP; không kết nối dịch vụ ngoài. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và cấu hình dữ liệu nền/stub: User 2001 đã đăng ký 1 WEB + 1 ANDROID token. 2) Đóng gói payload sự kiện (IntegrationEventEnvelope v1 hoặc legacy JSON) và kích hoạt: RoutingKey=`subscription.activated`, Payload: UserId=2001, EndDate=+30d. 3) Theo dõi luồng xử lý tại `NotificationEventProcessor` / `RabbitMqNotificationWorker` (hoặc Importer/EmailDispatcher). 4) Truy vấn lại SQL (`Notifications`, `NotificationRecipients`, `ImportMarkers`) và đối chiếu spy: Kiểm tra `NotificationRecipients`, `Notifications`, SignalR, FCM và `SendMembershipActivatedAsync`. 5) Xác nhận hành vi ACK/NACK/DLQ và tính lũy đẳng khi phát lại cùng sự kiện; lưu log đã che PII. |
| 7 | **Dữ liệu để kiểm thử** | RoutingKey: `subscription.activated`; Seed: User 2001 đã đăng ký 1 WEB + 1 ANDROID token; Event: UserId=2001, EndDate=+30d. |
| 8 | **Kết quả mong đợi** | FCM transport gửi tới cả 2 thiết bị của User 2001. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationEventProcessor.ProcessSubscriptionActivatedAsync; EmailDispatcher.SendMembershipActivatedAsync. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 20. NOT-EVENT-0020 — Event subscription.activated — Sau khi nhận `subscription.activated`, User 2001 tự động lọt vào danh sách nhận công thức mới của Chef [NOT-EVENT-0020]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 20 |
| 2 | **ID/Mã kiểm thử** | NOT-EVENT-0020 |
| 3 | **Tên kiểm thử** | Event subscription.activated — Sau khi nhận `subscription.activated`, User 2001 tự động lọt vào danh sách nhận công thức mới của Chef [NOT-EVENT-0020] |
| 4 | **Mô tả kiểm thử** | Kiểm tra `ProcessSubscriptionActivatedAsync` đồng bộ bảng `NotificationRecipients`, tạo thông báo chào mừng và gửi email: Sau khi nhận `subscription.activated`, User 2001 tự động lọt vào danh sách nhận công thức mới của Chef. |
| 5 | **Môi trường kiểm thử** | Môi trường Integration QA cô lập cho NotificationEventProcessor, RabbitMqNotificationWorker, EmailDispatcher và LegacyNotificationImporter; NotificationDbContext riêng, RabbitMQ broker/channel giả lập theo dõi ExchangeDeclare/QueueDeclare/BasicAck/BasicNack(requeue) và Dead-Letter Queue `jamesthew.notification.dead.queue`; spy cho NotificationsHub, ContestLiveHub, FCM và SMTP; không kết nối dịch vụ ngoài. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và cấu hình dữ liệu nền/stub: DB rỗng. 2) Đóng gói payload sự kiện (IntegrationEventEnvelope v1 hoặc legacy JSON) và kích hoạt: RoutingKey=`subscription.activated`, Payload: Bước 1: gửi `subscription.activated` cho User 2001 (+30d); Bước 2: gửi `recipe.published` (AuthorId=99). 3) Theo dõi luồng xử lý tại `NotificationEventProcessor` / `RabbitMqNotificationWorker` (hoặc Importer/EmailDispatcher). 4) Truy vấn lại SQL (`Notifications`, `NotificationRecipients`, `ImportMarkers`) và đối chiếu spy: Kiểm tra `NotificationRecipients`, `Notifications`, SignalR, FCM và `SendMembershipActivatedAsync`. 5) Xác nhận hành vi ACK/NACK/DLQ và tính lũy đẳng khi phát lại cùng sự kiện; lưu log đã che PII. |
| 7 | **Dữ liệu để kiểm thử** | RoutingKey: `subscription.activated`; Seed: DB rỗng; Event: Bước 1: gửi `subscription.activated` cho User 2001 (+30d); Bước 2: gửi `recipe.published` (AuthorId=99). |
| 8 | **Kết quả mong đợi** | Nhờ Bước 1 cập nhật bảng projection `NotificationRecipients`, ở Bước 2 User 2001 nhận được thông báo công thức mới! |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationEventProcessor.ProcessSubscriptionActivatedAsync; EmailDispatcher.SendMembershipActivatedAsync. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 21. NOT-EVENT-0021 — Event subscription.activated — Biên dữ liệu kích hoạt gói #1: Amount = 0.00 (gói dùng thử miễn phí) [NOT-EVENT-0021]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 21 |
| 2 | **ID/Mã kiểm thử** | NOT-EVENT-0021 |
| 3 | **Tên kiểm thử** | Event subscription.activated — Biên dữ liệu kích hoạt gói #1: Amount = 0.00 (gói dùng thử miễn phí) [NOT-EVENT-0021] |
| 4 | **Mô tả kiểm thử** | Kiểm tra `ProcessSubscriptionActivatedAsync` đồng bộ bảng `NotificationRecipients`, tạo thông báo chào mừng và gửi email: Biên dữ liệu kích hoạt gói #1: Amount = 0.00 (gói dùng thử miễn phí). |
| 5 | **Môi trường kiểm thử** | Môi trường Integration QA cô lập cho NotificationEventProcessor, RabbitMqNotificationWorker, EmailDispatcher và LegacyNotificationImporter; NotificationDbContext riêng, RabbitMQ broker/channel giả lập theo dõi ExchangeDeclare/QueueDeclare/BasicAck/BasicNack(requeue) và Dead-Letter Queue `jamesthew.notification.dead.queue`; spy cho NotificationsHub, ContestLiveHub, FCM và SMTP; không kết nối dịch vụ ngoài. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và cấu hình dữ liệu nền/stub: DB sạch, spy đầy đủ. 2) Đóng gói payload sự kiện (IntegrationEventEnvelope v1 hoặc legacy JSON) và kích hoạt: RoutingKey=`subscription.activated`, Payload: UserId=2101, PlanType='TRIAL', Amount=0.00, EndDate=UtcNow+7d. 3) Theo dõi luồng xử lý tại `NotificationEventProcessor` / `RabbitMqNotificationWorker` (hoặc Importer/EmailDispatcher). 4) Truy vấn lại SQL (`Notifications`, `NotificationRecipients`, `ImportMarkers`) và đối chiếu spy: Kiểm tra `NotificationRecipients`, `Notifications`, SignalR, FCM và `SendMembershipActivatedAsync`. 5) Xác nhận hành vi ACK/NACK/DLQ và tính lũy đẳng khi phát lại cùng sự kiện; lưu log đã che PII. |
| 7 | **Dữ liệu để kiểm thử** | RoutingKey: `subscription.activated`; Seed: DB sạch, spy đầy đủ; Event: UserId=2101, PlanType='TRIAL', Amount=0.00, EndDate=UtcNow+7d. |
| 8 | **Kết quả mong đợi** | Xử lý thành công `subscription.activated` cho kịch bản (Amount = 0.00 (gói dùng thử miễn phí)); dữ liệu lưu SQL và thông báo khớp định dạng `$0.00` / `TRIAL`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationEventProcessor.ProcessSubscriptionActivatedAsync; EmailDispatcher.SendMembershipActivatedAsync. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 22. NOT-EVENT-0022 — Event subscription.activated — Biên dữ liệu kích hoạt gói #2: Amount thập phân lẻ 9.99 [NOT-EVENT-0022]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 22 |
| 2 | **ID/Mã kiểm thử** | NOT-EVENT-0022 |
| 3 | **Tên kiểm thử** | Event subscription.activated — Biên dữ liệu kích hoạt gói #2: Amount thập phân lẻ 9.99 [NOT-EVENT-0022] |
| 4 | **Mô tả kiểm thử** | Kiểm tra `ProcessSubscriptionActivatedAsync` đồng bộ bảng `NotificationRecipients`, tạo thông báo chào mừng và gửi email: Biên dữ liệu kích hoạt gói #2: Amount thập phân lẻ 9.99. |
| 5 | **Môi trường kiểm thử** | Môi trường Integration QA cô lập cho NotificationEventProcessor, RabbitMqNotificationWorker, EmailDispatcher và LegacyNotificationImporter; NotificationDbContext riêng, RabbitMQ broker/channel giả lập theo dõi ExchangeDeclare/QueueDeclare/BasicAck/BasicNack(requeue) và Dead-Letter Queue `jamesthew.notification.dead.queue`; spy cho NotificationsHub, ContestLiveHub, FCM và SMTP; không kết nối dịch vụ ngoài. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và cấu hình dữ liệu nền/stub: DB sạch, spy đầy đủ. 2) Đóng gói payload sự kiện (IntegrationEventEnvelope v1 hoặc legacy JSON) và kích hoạt: RoutingKey=`subscription.activated`, Payload: UserId=2102, PlanType='MONTHLY', Amount=9.99, EndDate=UtcNow+30d. 3) Theo dõi luồng xử lý tại `NotificationEventProcessor` / `RabbitMqNotificationWorker` (hoặc Importer/EmailDispatcher). 4) Truy vấn lại SQL (`Notifications`, `NotificationRecipients`, `ImportMarkers`) và đối chiếu spy: Kiểm tra `NotificationRecipients`, `Notifications`, SignalR, FCM và `SendMembershipActivatedAsync`. 5) Xác nhận hành vi ACK/NACK/DLQ và tính lũy đẳng khi phát lại cùng sự kiện; lưu log đã che PII. |
| 7 | **Dữ liệu để kiểm thử** | RoutingKey: `subscription.activated`; Seed: DB sạch, spy đầy đủ; Event: UserId=2102, PlanType='MONTHLY', Amount=9.99, EndDate=UtcNow+30d. |
| 8 | **Kết quả mong đợi** | Xử lý thành công `subscription.activated` cho kịch bản (Amount thập phân lẻ 9.99); dữ liệu lưu SQL và thông báo khớp định dạng `$9.99` / `MONTHLY`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationEventProcessor.ProcessSubscriptionActivatedAsync; EmailDispatcher.SendMembershipActivatedAsync. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 23. NOT-EVENT-0023 — Event subscription.activated — Biên dữ liệu kích hoạt gói #3: Amount hàng nghìn có dấu phẩy `$1,234.50` theo `:N2` [NOT-EVENT-0023]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 23 |
| 2 | **ID/Mã kiểm thử** | NOT-EVENT-0023 |
| 3 | **Tên kiểm thử** | Event subscription.activated — Biên dữ liệu kích hoạt gói #3: Amount hàng nghìn có dấu phẩy `$1,234.50` theo `:N2` [NOT-EVENT-0023] |
| 4 | **Mô tả kiểm thử** | Kiểm tra `ProcessSubscriptionActivatedAsync` đồng bộ bảng `NotificationRecipients`, tạo thông báo chào mừng và gửi email: Biên dữ liệu kích hoạt gói #3: Amount hàng nghìn có dấu phẩy `$1,234.50` theo `:N2`. |
| 5 | **Môi trường kiểm thử** | Môi trường Integration QA cô lập cho NotificationEventProcessor, RabbitMqNotificationWorker, EmailDispatcher và LegacyNotificationImporter; NotificationDbContext riêng, RabbitMQ broker/channel giả lập theo dõi ExchangeDeclare/QueueDeclare/BasicAck/BasicNack(requeue) và Dead-Letter Queue `jamesthew.notification.dead.queue`; spy cho NotificationsHub, ContestLiveHub, FCM và SMTP; không kết nối dịch vụ ngoài. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và cấu hình dữ liệu nền/stub: DB sạch, spy đầy đủ. 2) Đóng gói payload sự kiện (IntegrationEventEnvelope v1 hoặc legacy JSON) và kích hoạt: RoutingKey=`subscription.activated`, Payload: UserId=2103, PlanType='LIFETIME', Amount=1234.50, EndDate=UtcNow+3650d. 3) Theo dõi luồng xử lý tại `NotificationEventProcessor` / `RabbitMqNotificationWorker` (hoặc Importer/EmailDispatcher). 4) Truy vấn lại SQL (`Notifications`, `NotificationRecipients`, `ImportMarkers`) và đối chiếu spy: Kiểm tra `NotificationRecipients`, `Notifications`, SignalR, FCM và `SendMembershipActivatedAsync`. 5) Xác nhận hành vi ACK/NACK/DLQ và tính lũy đẳng khi phát lại cùng sự kiện; lưu log đã che PII. |
| 7 | **Dữ liệu để kiểm thử** | RoutingKey: `subscription.activated`; Seed: DB sạch, spy đầy đủ; Event: UserId=2103, PlanType='LIFETIME', Amount=1234.50, EndDate=UtcNow+3650d. |
| 8 | **Kết quả mong đợi** | Xử lý thành công `subscription.activated` cho kịch bản (Amount hàng nghìn có dấu phẩy `$1,234.50` theo `:N2`); dữ liệu lưu SQL và thông báo khớp định dạng `$1234.50` / `LIFETIME`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationEventProcessor.ProcessSubscriptionActivatedAsync; EmailDispatcher.SendMembershipActivatedAsync. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 24. NOT-EVENT-0024 — Event subscription.activated — Biên dữ liệu kích hoạt gói #4: PlanType chữ thường `'monthly'` [NOT-EVENT-0024]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 24 |
| 2 | **ID/Mã kiểm thử** | NOT-EVENT-0024 |
| 3 | **Tên kiểm thử** | Event subscription.activated — Biên dữ liệu kích hoạt gói #4: PlanType chữ thường `'monthly'` [NOT-EVENT-0024] |
| 4 | **Mô tả kiểm thử** | Kiểm tra `ProcessSubscriptionActivatedAsync` đồng bộ bảng `NotificationRecipients`, tạo thông báo chào mừng và gửi email: Biên dữ liệu kích hoạt gói #4: PlanType chữ thường `'monthly'`. |
| 5 | **Môi trường kiểm thử** | Môi trường Integration QA cô lập cho NotificationEventProcessor, RabbitMqNotificationWorker, EmailDispatcher và LegacyNotificationImporter; NotificationDbContext riêng, RabbitMQ broker/channel giả lập theo dõi ExchangeDeclare/QueueDeclare/BasicAck/BasicNack(requeue) và Dead-Letter Queue `jamesthew.notification.dead.queue`; spy cho NotificationsHub, ContestLiveHub, FCM và SMTP; không kết nối dịch vụ ngoài. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và cấu hình dữ liệu nền/stub: DB sạch, spy đầy đủ. 2) Đóng gói payload sự kiện (IntegrationEventEnvelope v1 hoặc legacy JSON) và kích hoạt: RoutingKey=`subscription.activated`, Payload: UserId=2104, PlanType='monthly', Amount=10.00, EndDate=UtcNow+30d. 3) Theo dõi luồng xử lý tại `NotificationEventProcessor` / `RabbitMqNotificationWorker` (hoặc Importer/EmailDispatcher). 4) Truy vấn lại SQL (`Notifications`, `NotificationRecipients`, `ImportMarkers`) và đối chiếu spy: Kiểm tra `NotificationRecipients`, `Notifications`, SignalR, FCM và `SendMembershipActivatedAsync`. 5) Xác nhận hành vi ACK/NACK/DLQ và tính lũy đẳng khi phát lại cùng sự kiện; lưu log đã che PII. |
| 7 | **Dữ liệu để kiểm thử** | RoutingKey: `subscription.activated`; Seed: DB sạch, spy đầy đủ; Event: UserId=2104, PlanType='monthly', Amount=10.00, EndDate=UtcNow+30d. |
| 8 | **Kết quả mong đợi** | Xử lý thành công `subscription.activated` cho kịch bản (PlanType chữ thường `'monthly'`); dữ liệu lưu SQL và thông báo khớp định dạng `$10.00` / `monthly`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationEventProcessor.ProcessSubscriptionActivatedAsync; EmailDispatcher.SendMembershipActivatedAsync. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 25. NOT-EVENT-0025 — Event subscription.activated — Biên dữ liệu kích hoạt gói #5: PlanType `'ANNUAL'` [NOT-EVENT-0025]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 25 |
| 2 | **ID/Mã kiểm thử** | NOT-EVENT-0025 |
| 3 | **Tên kiểm thử** | Event subscription.activated — Biên dữ liệu kích hoạt gói #5: PlanType `'ANNUAL'` [NOT-EVENT-0025] |
| 4 | **Mô tả kiểm thử** | Kiểm tra `ProcessSubscriptionActivatedAsync` đồng bộ bảng `NotificationRecipients`, tạo thông báo chào mừng và gửi email: Biên dữ liệu kích hoạt gói #5: PlanType `'ANNUAL'`. |
| 5 | **Môi trường kiểm thử** | Môi trường Integration QA cô lập cho NotificationEventProcessor, RabbitMqNotificationWorker, EmailDispatcher và LegacyNotificationImporter; NotificationDbContext riêng, RabbitMQ broker/channel giả lập theo dõi ExchangeDeclare/QueueDeclare/BasicAck/BasicNack(requeue) và Dead-Letter Queue `jamesthew.notification.dead.queue`; spy cho NotificationsHub, ContestLiveHub, FCM và SMTP; không kết nối dịch vụ ngoài. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và cấu hình dữ liệu nền/stub: DB sạch, spy đầy đủ. 2) Đóng gói payload sự kiện (IntegrationEventEnvelope v1 hoặc legacy JSON) và kích hoạt: RoutingKey=`subscription.activated`, Payload: UserId=2105, PlanType='ANNUAL', Amount=100.00, EndDate=UtcNow+365d. 3) Theo dõi luồng xử lý tại `NotificationEventProcessor` / `RabbitMqNotificationWorker` (hoặc Importer/EmailDispatcher). 4) Truy vấn lại SQL (`Notifications`, `NotificationRecipients`, `ImportMarkers`) và đối chiếu spy: Kiểm tra `NotificationRecipients`, `Notifications`, SignalR, FCM và `SendMembershipActivatedAsync`. 5) Xác nhận hành vi ACK/NACK/DLQ và tính lũy đẳng khi phát lại cùng sự kiện; lưu log đã che PII. |
| 7 | **Dữ liệu để kiểm thử** | RoutingKey: `subscription.activated`; Seed: DB sạch, spy đầy đủ; Event: UserId=2105, PlanType='ANNUAL', Amount=100.00, EndDate=UtcNow+365d. |
| 8 | **Kết quả mong đợi** | Xử lý thành công `subscription.activated` cho kịch bản (PlanType `'ANNUAL'`); dữ liệu lưu SQL và thông báo khớp định dạng `$100.00` / `ANNUAL`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationEventProcessor.ProcessSubscriptionActivatedAsync; EmailDispatcher.SendMembershipActivatedAsync. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 26. NOT-EVENT-0026 — Event subscription.activated — Biên dữ liệu kích hoạt gói #6: Thời hạn ngắn 1 ngày còn hiệu lực [NOT-EVENT-0026]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 26 |
| 2 | **ID/Mã kiểm thử** | NOT-EVENT-0026 |
| 3 | **Tên kiểm thử** | Event subscription.activated — Biên dữ liệu kích hoạt gói #6: Thời hạn ngắn 1 ngày còn hiệu lực [NOT-EVENT-0026] |
| 4 | **Mô tả kiểm thử** | Kiểm tra `ProcessSubscriptionActivatedAsync` đồng bộ bảng `NotificationRecipients`, tạo thông báo chào mừng và gửi email: Biên dữ liệu kích hoạt gói #6: Thời hạn ngắn 1 ngày còn hiệu lực. |
| 5 | **Môi trường kiểm thử** | Môi trường Integration QA cô lập cho NotificationEventProcessor, RabbitMqNotificationWorker, EmailDispatcher và LegacyNotificationImporter; NotificationDbContext riêng, RabbitMQ broker/channel giả lập theo dõi ExchangeDeclare/QueueDeclare/BasicAck/BasicNack(requeue) và Dead-Letter Queue `jamesthew.notification.dead.queue`; spy cho NotificationsHub, ContestLiveHub, FCM và SMTP; không kết nối dịch vụ ngoài. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và cấu hình dữ liệu nền/stub: DB sạch, spy đầy đủ. 2) Đóng gói payload sự kiện (IntegrationEventEnvelope v1 hoặc legacy JSON) và kích hoạt: RoutingKey=`subscription.activated`, Payload: UserId=2106, PlanType='MONTHLY', Amount=10.00, EndDate=UtcNow+1d. 3) Theo dõi luồng xử lý tại `NotificationEventProcessor` / `RabbitMqNotificationWorker` (hoặc Importer/EmailDispatcher). 4) Truy vấn lại SQL (`Notifications`, `NotificationRecipients`, `ImportMarkers`) và đối chiếu spy: Kiểm tra `NotificationRecipients`, `Notifications`, SignalR, FCM và `SendMembershipActivatedAsync`. 5) Xác nhận hành vi ACK/NACK/DLQ và tính lũy đẳng khi phát lại cùng sự kiện; lưu log đã che PII. |
| 7 | **Dữ liệu để kiểm thử** | RoutingKey: `subscription.activated`; Seed: DB sạch, spy đầy đủ; Event: UserId=2106, PlanType='MONTHLY', Amount=10.00, EndDate=UtcNow+1d. |
| 8 | **Kết quả mong đợi** | Xử lý thành công `subscription.activated` cho kịch bản (Thời hạn ngắn 1 ngày còn hiệu lực); dữ liệu lưu SQL và thông báo khớp định dạng `$10.00` / `MONTHLY`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationEventProcessor.ProcessSubscriptionActivatedAsync; EmailDispatcher.SendMembershipActivatedAsync. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 27. NOT-EVENT-0027 — Event subscription.activated — Biên dữ liệu kích hoạt gói #7: Thời hạn quý 90 ngày [NOT-EVENT-0027]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 27 |
| 2 | **ID/Mã kiểm thử** | NOT-EVENT-0027 |
| 3 | **Tên kiểm thử** | Event subscription.activated — Biên dữ liệu kích hoạt gói #7: Thời hạn quý 90 ngày [NOT-EVENT-0027] |
| 4 | **Mô tả kiểm thử** | Kiểm tra `ProcessSubscriptionActivatedAsync` đồng bộ bảng `NotificationRecipients`, tạo thông báo chào mừng và gửi email: Biên dữ liệu kích hoạt gói #7: Thời hạn quý 90 ngày. |
| 5 | **Môi trường kiểm thử** | Môi trường Integration QA cô lập cho NotificationEventProcessor, RabbitMqNotificationWorker, EmailDispatcher và LegacyNotificationImporter; NotificationDbContext riêng, RabbitMQ broker/channel giả lập theo dõi ExchangeDeclare/QueueDeclare/BasicAck/BasicNack(requeue) và Dead-Letter Queue `jamesthew.notification.dead.queue`; spy cho NotificationsHub, ContestLiveHub, FCM và SMTP; không kết nối dịch vụ ngoài. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và cấu hình dữ liệu nền/stub: DB sạch, spy đầy đủ. 2) Đóng gói payload sự kiện (IntegrationEventEnvelope v1 hoặc legacy JSON) và kích hoạt: RoutingKey=`subscription.activated`, Payload: UserId=2107, PlanType='MONTHLY', Amount=10.00, EndDate=UtcNow+90d. 3) Theo dõi luồng xử lý tại `NotificationEventProcessor` / `RabbitMqNotificationWorker` (hoặc Importer/EmailDispatcher). 4) Truy vấn lại SQL (`Notifications`, `NotificationRecipients`, `ImportMarkers`) và đối chiếu spy: Kiểm tra `NotificationRecipients`, `Notifications`, SignalR, FCM và `SendMembershipActivatedAsync`. 5) Xác nhận hành vi ACK/NACK/DLQ và tính lũy đẳng khi phát lại cùng sự kiện; lưu log đã che PII. |
| 7 | **Dữ liệu để kiểm thử** | RoutingKey: `subscription.activated`; Seed: DB sạch, spy đầy đủ; Event: UserId=2107, PlanType='MONTHLY', Amount=10.00, EndDate=UtcNow+90d. |
| 8 | **Kết quả mong đợi** | Xử lý thành công `subscription.activated` cho kịch bản (Thời hạn quý 90 ngày); dữ liệu lưu SQL và thông báo khớp định dạng `$10.00` / `MONTHLY`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationEventProcessor.ProcessSubscriptionActivatedAsync; EmailDispatcher.SendMembershipActivatedAsync. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 28. NOT-EVENT-0028 — Event subscription.activated — Biên dữ liệu kích hoạt gói #8: Gia hạn gộp 2 năm (730 ngày) [NOT-EVENT-0028]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 28 |
| 2 | **ID/Mã kiểm thử** | NOT-EVENT-0028 |
| 3 | **Tên kiểm thử** | Event subscription.activated — Biên dữ liệu kích hoạt gói #8: Gia hạn gộp 2 năm (730 ngày) [NOT-EVENT-0028] |
| 4 | **Mô tả kiểm thử** | Kiểm tra `ProcessSubscriptionActivatedAsync` đồng bộ bảng `NotificationRecipients`, tạo thông báo chào mừng và gửi email: Biên dữ liệu kích hoạt gói #8: Gia hạn gộp 2 năm (730 ngày). |
| 5 | **Môi trường kiểm thử** | Môi trường Integration QA cô lập cho NotificationEventProcessor, RabbitMqNotificationWorker, EmailDispatcher và LegacyNotificationImporter; NotificationDbContext riêng, RabbitMQ broker/channel giả lập theo dõi ExchangeDeclare/QueueDeclare/BasicAck/BasicNack(requeue) và Dead-Letter Queue `jamesthew.notification.dead.queue`; spy cho NotificationsHub, ContestLiveHub, FCM và SMTP; không kết nối dịch vụ ngoài. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và cấu hình dữ liệu nền/stub: DB sạch, spy đầy đủ. 2) Đóng gói payload sự kiện (IntegrationEventEnvelope v1 hoặc legacy JSON) và kích hoạt: RoutingKey=`subscription.activated`, Payload: UserId=2108, PlanType='YEARLY', Amount=100.00, EndDate=UtcNow+730d. 3) Theo dõi luồng xử lý tại `NotificationEventProcessor` / `RabbitMqNotificationWorker` (hoặc Importer/EmailDispatcher). 4) Truy vấn lại SQL (`Notifications`, `NotificationRecipients`, `ImportMarkers`) và đối chiếu spy: Kiểm tra `NotificationRecipients`, `Notifications`, SignalR, FCM và `SendMembershipActivatedAsync`. 5) Xác nhận hành vi ACK/NACK/DLQ và tính lũy đẳng khi phát lại cùng sự kiện; lưu log đã che PII. |
| 7 | **Dữ liệu để kiểm thử** | RoutingKey: `subscription.activated`; Seed: DB sạch, spy đầy đủ; Event: UserId=2108, PlanType='YEARLY', Amount=100.00, EndDate=UtcNow+730d. |
| 8 | **Kết quả mong đợi** | Xử lý thành công `subscription.activated` cho kịch bản (Gia hạn gộp 2 năm (730 ngày)); dữ liệu lưu SQL và thông báo khớp định dạng `$100.00` / `YEARLY`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationEventProcessor.ProcessSubscriptionActivatedAsync; EmailDispatcher.SendMembershipActivatedAsync. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 29. NOT-EVENT-0029 — Event subscription.activated — Biên dữ liệu kích hoạt gói #9: PlanType chứa ký tự `&` được HTML-encode thành `&amp;` trong email [NOT-EVENT-0029]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 29 |
| 2 | **ID/Mã kiểm thử** | NOT-EVENT-0029 |
| 3 | **Tên kiểm thử** | Event subscription.activated — Biên dữ liệu kích hoạt gói #9: PlanType chứa ký tự `&` được HTML-encode thành `&amp;` trong email [NOT-EVENT-0029] |
| 4 | **Mô tả kiểm thử** | Kiểm tra `ProcessSubscriptionActivatedAsync` đồng bộ bảng `NotificationRecipients`, tạo thông báo chào mừng và gửi email: Biên dữ liệu kích hoạt gói #9: PlanType chứa ký tự `&` được HTML-encode thành `&amp;` trong email. |
| 5 | **Môi trường kiểm thử** | Môi trường Integration QA cô lập cho NotificationEventProcessor, RabbitMqNotificationWorker, EmailDispatcher và LegacyNotificationImporter; NotificationDbContext riêng, RabbitMQ broker/channel giả lập theo dõi ExchangeDeclare/QueueDeclare/BasicAck/BasicNack(requeue) và Dead-Letter Queue `jamesthew.notification.dead.queue`; spy cho NotificationsHub, ContestLiveHub, FCM và SMTP; không kết nối dịch vụ ngoài. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và cấu hình dữ liệu nền/stub: DB sạch, spy đầy đủ. 2) Đóng gói payload sự kiện (IntegrationEventEnvelope v1 hoặc legacy JSON) và kích hoạt: RoutingKey=`subscription.activated`, Payload: UserId=2109, PlanType='MONTHLY & VIP', Amount=10.00, EndDate=UtcNow+30d. 3) Theo dõi luồng xử lý tại `NotificationEventProcessor` / `RabbitMqNotificationWorker` (hoặc Importer/EmailDispatcher). 4) Truy vấn lại SQL (`Notifications`, `NotificationRecipients`, `ImportMarkers`) và đối chiếu spy: Kiểm tra `NotificationRecipients`, `Notifications`, SignalR, FCM và `SendMembershipActivatedAsync`. 5) Xác nhận hành vi ACK/NACK/DLQ và tính lũy đẳng khi phát lại cùng sự kiện; lưu log đã che PII. |
| 7 | **Dữ liệu để kiểm thử** | RoutingKey: `subscription.activated`; Seed: DB sạch, spy đầy đủ; Event: UserId=2109, PlanType='MONTHLY & VIP', Amount=10.00, EndDate=UtcNow+30d. |
| 8 | **Kết quả mong đợi** | Xử lý thành công `subscription.activated` cho kịch bản (PlanType chứa ký tự `&` được HTML-encode thành `&amp;` trong email); dữ liệu lưu SQL và thông báo khớp định dạng `$10.00` / `MONTHLY & VIP`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationEventProcessor.ProcessSubscriptionActivatedAsync; EmailDispatcher.SendMembershipActivatedAsync. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 30. NOT-EVENT-0030 — Event subscription.activated — Biên dữ liệu kích hoạt gói #10: PlanType chứa dấu ngoặc kép được HTML-encode an toàn [NOT-EVENT-0030]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 30 |
| 2 | **ID/Mã kiểm thử** | NOT-EVENT-0030 |
| 3 | **Tên kiểm thử** | Event subscription.activated — Biên dữ liệu kích hoạt gói #10: PlanType chứa dấu ngoặc kép được HTML-encode an toàn [NOT-EVENT-0030] |
| 4 | **Mô tả kiểm thử** | Kiểm tra `ProcessSubscriptionActivatedAsync` đồng bộ bảng `NotificationRecipients`, tạo thông báo chào mừng và gửi email: Biên dữ liệu kích hoạt gói #10: PlanType chứa dấu ngoặc kép được HTML-encode an toàn. |
| 5 | **Môi trường kiểm thử** | Môi trường Integration QA cô lập cho NotificationEventProcessor, RabbitMqNotificationWorker, EmailDispatcher và LegacyNotificationImporter; NotificationDbContext riêng, RabbitMQ broker/channel giả lập theo dõi ExchangeDeclare/QueueDeclare/BasicAck/BasicNack(requeue) và Dead-Letter Queue `jamesthew.notification.dead.queue`; spy cho NotificationsHub, ContestLiveHub, FCM và SMTP; không kết nối dịch vụ ngoài. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và cấu hình dữ liệu nền/stub: DB sạch, spy đầy đủ. 2) Đóng gói payload sự kiện (IntegrationEventEnvelope v1 hoặc legacy JSON) và kích hoạt: RoutingKey=`subscription.activated`, Payload: UserId=2110, PlanType='VIP"QUOTE"', Amount=10.00, EndDate=UtcNow+30d. 3) Theo dõi luồng xử lý tại `NotificationEventProcessor` / `RabbitMqNotificationWorker` (hoặc Importer/EmailDispatcher). 4) Truy vấn lại SQL (`Notifications`, `NotificationRecipients`, `ImportMarkers`) và đối chiếu spy: Kiểm tra `NotificationRecipients`, `Notifications`, SignalR, FCM và `SendMembershipActivatedAsync`. 5) Xác nhận hành vi ACK/NACK/DLQ và tính lũy đẳng khi phát lại cùng sự kiện; lưu log đã che PII. |
| 7 | **Dữ liệu để kiểm thử** | RoutingKey: `subscription.activated`; Seed: DB sạch, spy đầy đủ; Event: UserId=2110, PlanType='VIP"QUOTE"', Amount=10.00, EndDate=UtcNow+30d. |
| 8 | **Kết quả mong đợi** | Xử lý thành công `subscription.activated` cho kịch bản (PlanType chứa dấu ngoặc kép được HTML-encode an toàn); dữ liệu lưu SQL và thông báo khớp định dạng `$10.00` / `VIP"QUOTE"`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationEventProcessor.ProcessSubscriptionActivatedAsync; EmailDispatcher.SendMembershipActivatedAsync. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 31. NOT-EVENT-0031 — Event subscription.activated — Biên dữ liệu kích hoạt gói #11: Tài khoản từng là ADMIN trong Recipients khi mua gói chuyển Role projection sang MEMBER [NOT-EVENT-0031]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 31 |
| 2 | **ID/Mã kiểm thử** | NOT-EVENT-0031 |
| 3 | **Tên kiểm thử** | Event subscription.activated — Biên dữ liệu kích hoạt gói #11: Tài khoản từng là ADMIN trong Recipients khi mua gói chuyển Role projection sang MEMBER [NOT-EVENT-0031] |
| 4 | **Mô tả kiểm thử** | Kiểm tra `ProcessSubscriptionActivatedAsync` đồng bộ bảng `NotificationRecipients`, tạo thông báo chào mừng và gửi email: Biên dữ liệu kích hoạt gói #11: Tài khoản từng là ADMIN trong Recipients khi mua gói chuyển Role projection sang MEMBER. |
| 5 | **Môi trường kiểm thử** | Môi trường Integration QA cô lập cho NotificationEventProcessor, RabbitMqNotificationWorker, EmailDispatcher và LegacyNotificationImporter; NotificationDbContext riêng, RabbitMQ broker/channel giả lập theo dõi ExchangeDeclare/QueueDeclare/BasicAck/BasicNack(requeue) và Dead-Letter Queue `jamesthew.notification.dead.queue`; spy cho NotificationsHub, ContestLiveHub, FCM và SMTP; không kết nối dịch vụ ngoài. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và cấu hình dữ liệu nền/stub: DB sạch, spy đầy đủ. 2) Đóng gói payload sự kiện (IntegrationEventEnvelope v1 hoặc legacy JSON) và kích hoạt: RoutingKey=`subscription.activated`, Payload: UserId=2111, PlanType='MONTHLY', Amount=10.00, EndDate=UtcNow+30d. 3) Theo dõi luồng xử lý tại `NotificationEventProcessor` / `RabbitMqNotificationWorker` (hoặc Importer/EmailDispatcher). 4) Truy vấn lại SQL (`Notifications`, `NotificationRecipients`, `ImportMarkers`) và đối chiếu spy: Kiểm tra `NotificationRecipients`, `Notifications`, SignalR, FCM và `SendMembershipActivatedAsync`. 5) Xác nhận hành vi ACK/NACK/DLQ và tính lũy đẳng khi phát lại cùng sự kiện; lưu log đã che PII. |
| 7 | **Dữ liệu để kiểm thử** | RoutingKey: `subscription.activated`; Seed: DB sạch, spy đầy đủ; Event: UserId=2111, PlanType='MONTHLY', Amount=10.00, EndDate=UtcNow+30d. |
| 8 | **Kết quả mong đợi** | Xử lý thành công `subscription.activated` cho kịch bản (Tài khoản từng là ADMIN trong Recipients khi mua gói chuyển Role projection sang MEMBER); dữ liệu lưu SQL và thông báo khớp định dạng `$10.00` / `MONTHLY`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationEventProcessor.ProcessSubscriptionActivatedAsync; EmailDispatcher.SendMembershipActivatedAsync. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 32. NOT-EVENT-0032 — Event subscription.activated — Biên dữ liệu kích hoạt gói #12: User chưa đăng ký FCM token nào -> FCM bỏ qua êm ái, In-App + SignalR vẫn thành công [NOT-EVENT-0032]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 32 |
| 2 | **ID/Mã kiểm thử** | NOT-EVENT-0032 |
| 3 | **Tên kiểm thử** | Event subscription.activated — Biên dữ liệu kích hoạt gói #12: User chưa đăng ký FCM token nào -> FCM bỏ qua êm ái, In-App + SignalR vẫn thành công [NOT-EVENT-0032] |
| 4 | **Mô tả kiểm thử** | Kiểm tra `ProcessSubscriptionActivatedAsync` đồng bộ bảng `NotificationRecipients`, tạo thông báo chào mừng và gửi email: Biên dữ liệu kích hoạt gói #12: User chưa đăng ký FCM token nào -> FCM bỏ qua êm ái, In-App + SignalR vẫn thành công. |
| 5 | **Môi trường kiểm thử** | Môi trường Integration QA cô lập cho NotificationEventProcessor, RabbitMqNotificationWorker, EmailDispatcher và LegacyNotificationImporter; NotificationDbContext riêng, RabbitMQ broker/channel giả lập theo dõi ExchangeDeclare/QueueDeclare/BasicAck/BasicNack(requeue) và Dead-Letter Queue `jamesthew.notification.dead.queue`; spy cho NotificationsHub, ContestLiveHub, FCM và SMTP; không kết nối dịch vụ ngoài. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và cấu hình dữ liệu nền/stub: DB sạch, spy đầy đủ. 2) Đóng gói payload sự kiện (IntegrationEventEnvelope v1 hoặc legacy JSON) và kích hoạt: RoutingKey=`subscription.activated`, Payload: UserId=2112, PlanType='MONTHLY', Amount=10.00, EndDate=UtcNow+30d. 3) Theo dõi luồng xử lý tại `NotificationEventProcessor` / `RabbitMqNotificationWorker` (hoặc Importer/EmailDispatcher). 4) Truy vấn lại SQL (`Notifications`, `NotificationRecipients`, `ImportMarkers`) và đối chiếu spy: Kiểm tra `NotificationRecipients`, `Notifications`, SignalR, FCM và `SendMembershipActivatedAsync`. 5) Xác nhận hành vi ACK/NACK/DLQ và tính lũy đẳng khi phát lại cùng sự kiện; lưu log đã che PII. |
| 7 | **Dữ liệu để kiểm thử** | RoutingKey: `subscription.activated`; Seed: DB sạch, spy đầy đủ; Event: UserId=2112, PlanType='MONTHLY', Amount=10.00, EndDate=UtcNow+30d. |
| 8 | **Kết quả mong đợi** | Xử lý thành công `subscription.activated` cho kịch bản (User chưa đăng ký FCM token nào -> FCM bỏ qua êm ái, In-App + SignalR vẫn thành công); dữ liệu lưu SQL và thông báo khớp định dạng `$10.00` / `MONTHLY`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationEventProcessor.ProcessSubscriptionActivatedAsync; EmailDispatcher.SendMembershipActivatedAsync. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 33. NOT-EVENT-0033 — Event subscription.activated — Biên dữ liệu kích hoạt gói #13: Email người nhận rỗng `""` -> SMTP tự bỏ qua không crash MailMessage [NOT-EVENT-0033]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 33 |
| 2 | **ID/Mã kiểm thử** | NOT-EVENT-0033 |
| 3 | **Tên kiểm thử** | Event subscription.activated — Biên dữ liệu kích hoạt gói #13: Email người nhận rỗng `""` -> SMTP tự bỏ qua không crash MailMessage [NOT-EVENT-0033] |
| 4 | **Mô tả kiểm thử** | Kiểm tra `ProcessSubscriptionActivatedAsync` đồng bộ bảng `NotificationRecipients`, tạo thông báo chào mừng và gửi email: Biên dữ liệu kích hoạt gói #13: Email người nhận rỗng `""` -> SMTP tự bỏ qua không crash MailMessage. |
| 5 | **Môi trường kiểm thử** | Môi trường Integration QA cô lập cho NotificationEventProcessor, RabbitMqNotificationWorker, EmailDispatcher và LegacyNotificationImporter; NotificationDbContext riêng, RabbitMQ broker/channel giả lập theo dõi ExchangeDeclare/QueueDeclare/BasicAck/BasicNack(requeue) và Dead-Letter Queue `jamesthew.notification.dead.queue`; spy cho NotificationsHub, ContestLiveHub, FCM và SMTP; không kết nối dịch vụ ngoài. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và cấu hình dữ liệu nền/stub: DB sạch, spy đầy đủ. 2) Đóng gói payload sự kiện (IntegrationEventEnvelope v1 hoặc legacy JSON) và kích hoạt: RoutingKey=`subscription.activated`, Payload: UserId=2113, PlanType='MONTHLY', Amount=10.00, EndDate=UtcNow+30d. 3) Theo dõi luồng xử lý tại `NotificationEventProcessor` / `RabbitMqNotificationWorker` (hoặc Importer/EmailDispatcher). 4) Truy vấn lại SQL (`Notifications`, `NotificationRecipients`, `ImportMarkers`) và đối chiếu spy: Kiểm tra `NotificationRecipients`, `Notifications`, SignalR, FCM và `SendMembershipActivatedAsync`. 5) Xác nhận hành vi ACK/NACK/DLQ và tính lũy đẳng khi phát lại cùng sự kiện; lưu log đã che PII. |
| 7 | **Dữ liệu để kiểm thử** | RoutingKey: `subscription.activated`; Seed: DB sạch, spy đầy đủ; Event: UserId=2113, PlanType='MONTHLY', Amount=10.00, EndDate=UtcNow+30d. |
| 8 | **Kết quả mong đợi** | Xử lý thành công `subscription.activated` cho kịch bản (Email người nhận rỗng `""` -> SMTP tự bỏ qua không crash MailMessage); dữ liệu lưu SQL và thông báo khớp định dạng `$10.00` / `MONTHLY`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationEventProcessor.ProcessSubscriptionActivatedAsync; EmailDispatcher.SendMembershipActivatedAsync. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 34. NOT-EVENT-0034 — Event subscription.activated — Biên dữ liệu kích hoạt gói #14: Kiểm tra `UpdatedAt` của NotificationRecipient được gán mốc UtcNow mới nhất [NOT-EVENT-0034]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 34 |
| 2 | **ID/Mã kiểm thử** | NOT-EVENT-0034 |
| 3 | **Tên kiểm thử** | Event subscription.activated — Biên dữ liệu kích hoạt gói #14: Kiểm tra `UpdatedAt` của NotificationRecipient được gán mốc UtcNow mới nhất [NOT-EVENT-0034] |
| 4 | **Mô tả kiểm thử** | Kiểm tra `ProcessSubscriptionActivatedAsync` đồng bộ bảng `NotificationRecipients`, tạo thông báo chào mừng và gửi email: Biên dữ liệu kích hoạt gói #14: Kiểm tra `UpdatedAt` của NotificationRecipient được gán mốc UtcNow mới nhất. |
| 5 | **Môi trường kiểm thử** | Môi trường Integration QA cô lập cho NotificationEventProcessor, RabbitMqNotificationWorker, EmailDispatcher và LegacyNotificationImporter; NotificationDbContext riêng, RabbitMQ broker/channel giả lập theo dõi ExchangeDeclare/QueueDeclare/BasicAck/BasicNack(requeue) và Dead-Letter Queue `jamesthew.notification.dead.queue`; spy cho NotificationsHub, ContestLiveHub, FCM và SMTP; không kết nối dịch vụ ngoài. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và cấu hình dữ liệu nền/stub: DB sạch, spy đầy đủ. 2) Đóng gói payload sự kiện (IntegrationEventEnvelope v1 hoặc legacy JSON) và kích hoạt: RoutingKey=`subscription.activated`, Payload: UserId=2114, PlanType='MONTHLY', Amount=10.00, EndDate=UtcNow+30d. 3) Theo dõi luồng xử lý tại `NotificationEventProcessor` / `RabbitMqNotificationWorker` (hoặc Importer/EmailDispatcher). 4) Truy vấn lại SQL (`Notifications`, `NotificationRecipients`, `ImportMarkers`) và đối chiếu spy: Kiểm tra `NotificationRecipients`, `Notifications`, SignalR, FCM và `SendMembershipActivatedAsync`. 5) Xác nhận hành vi ACK/NACK/DLQ và tính lũy đẳng khi phát lại cùng sự kiện; lưu log đã che PII. |
| 7 | **Dữ liệu để kiểm thử** | RoutingKey: `subscription.activated`; Seed: DB sạch, spy đầy đủ; Event: UserId=2114, PlanType='MONTHLY', Amount=10.00, EndDate=UtcNow+30d. |
| 8 | **Kết quả mong đợi** | Xử lý thành công `subscription.activated` cho kịch bản (Kiểm tra `UpdatedAt` của NotificationRecipient được gán mốc UtcNow mới nhất); dữ liệu lưu SQL và thông báo khớp định dạng `$10.00` / `MONTHLY`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationEventProcessor.ProcessSubscriptionActivatedAsync; EmailDispatcher.SendMembershipActivatedAsync. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 35. NOT-EVENT-0035 — Event subscription.activated — Biên dữ liệu kích hoạt gói #15: Kiểm tra `IsRead` của thông báo chào mừng khởi tạo bằng `false` [NOT-EVENT-0035]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 35 |
| 2 | **ID/Mã kiểm thử** | NOT-EVENT-0035 |
| 3 | **Tên kiểm thử** | Event subscription.activated — Biên dữ liệu kích hoạt gói #15: Kiểm tra `IsRead` của thông báo chào mừng khởi tạo bằng `false` [NOT-EVENT-0035] |
| 4 | **Mô tả kiểm thử** | Kiểm tra `ProcessSubscriptionActivatedAsync` đồng bộ bảng `NotificationRecipients`, tạo thông báo chào mừng và gửi email: Biên dữ liệu kích hoạt gói #15: Kiểm tra `IsRead` của thông báo chào mừng khởi tạo bằng `false`. |
| 5 | **Môi trường kiểm thử** | Môi trường Integration QA cô lập cho NotificationEventProcessor, RabbitMqNotificationWorker, EmailDispatcher và LegacyNotificationImporter; NotificationDbContext riêng, RabbitMQ broker/channel giả lập theo dõi ExchangeDeclare/QueueDeclare/BasicAck/BasicNack(requeue) và Dead-Letter Queue `jamesthew.notification.dead.queue`; spy cho NotificationsHub, ContestLiveHub, FCM và SMTP; không kết nối dịch vụ ngoài. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và cấu hình dữ liệu nền/stub: DB sạch, spy đầy đủ. 2) Đóng gói payload sự kiện (IntegrationEventEnvelope v1 hoặc legacy JSON) và kích hoạt: RoutingKey=`subscription.activated`, Payload: UserId=2115, PlanType='MONTHLY', Amount=10.00, EndDate=UtcNow+30d. 3) Theo dõi luồng xử lý tại `NotificationEventProcessor` / `RabbitMqNotificationWorker` (hoặc Importer/EmailDispatcher). 4) Truy vấn lại SQL (`Notifications`, `NotificationRecipients`, `ImportMarkers`) và đối chiếu spy: Kiểm tra `NotificationRecipients`, `Notifications`, SignalR, FCM và `SendMembershipActivatedAsync`. 5) Xác nhận hành vi ACK/NACK/DLQ và tính lũy đẳng khi phát lại cùng sự kiện; lưu log đã che PII. |
| 7 | **Dữ liệu để kiểm thử** | RoutingKey: `subscription.activated`; Seed: DB sạch, spy đầy đủ; Event: UserId=2115, PlanType='MONTHLY', Amount=10.00, EndDate=UtcNow+30d. |
| 8 | **Kết quả mong đợi** | Xử lý thành công `subscription.activated` cho kịch bản (Kiểm tra `IsRead` của thông báo chào mừng khởi tạo bằng `false`); dữ liệu lưu SQL và thông báo khớp định dạng `$10.00` / `MONTHLY`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationEventProcessor.ProcessSubscriptionActivatedAsync; EmailDispatcher.SendMembershipActivatedAsync. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 36. NOT-EVENT-0036 — Event subscription.activated — Biên dữ liệu kích hoạt gói #16: Kiểm tra tiêu đề chính xác `'Welcome to Chef James Thew VIP Pass!'` [NOT-EVENT-0036]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 36 |
| 2 | **ID/Mã kiểm thử** | NOT-EVENT-0036 |
| 3 | **Tên kiểm thử** | Event subscription.activated — Biên dữ liệu kích hoạt gói #16: Kiểm tra tiêu đề chính xác `'Welcome to Chef James Thew VIP Pass!'` [NOT-EVENT-0036] |
| 4 | **Mô tả kiểm thử** | Kiểm tra `ProcessSubscriptionActivatedAsync` đồng bộ bảng `NotificationRecipients`, tạo thông báo chào mừng và gửi email: Biên dữ liệu kích hoạt gói #16: Kiểm tra tiêu đề chính xác `'Welcome to Chef James Thew VIP Pass!'`. |
| 5 | **Môi trường kiểm thử** | Môi trường Integration QA cô lập cho NotificationEventProcessor, RabbitMqNotificationWorker, EmailDispatcher và LegacyNotificationImporter; NotificationDbContext riêng, RabbitMQ broker/channel giả lập theo dõi ExchangeDeclare/QueueDeclare/BasicAck/BasicNack(requeue) và Dead-Letter Queue `jamesthew.notification.dead.queue`; spy cho NotificationsHub, ContestLiveHub, FCM và SMTP; không kết nối dịch vụ ngoài. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và cấu hình dữ liệu nền/stub: DB sạch, spy đầy đủ. 2) Đóng gói payload sự kiện (IntegrationEventEnvelope v1 hoặc legacy JSON) và kích hoạt: RoutingKey=`subscription.activated`, Payload: UserId=2116, PlanType='MONTHLY', Amount=10.00, EndDate=UtcNow+30d. 3) Theo dõi luồng xử lý tại `NotificationEventProcessor` / `RabbitMqNotificationWorker` (hoặc Importer/EmailDispatcher). 4) Truy vấn lại SQL (`Notifications`, `NotificationRecipients`, `ImportMarkers`) và đối chiếu spy: Kiểm tra `NotificationRecipients`, `Notifications`, SignalR, FCM và `SendMembershipActivatedAsync`. 5) Xác nhận hành vi ACK/NACK/DLQ và tính lũy đẳng khi phát lại cùng sự kiện; lưu log đã che PII. |
| 7 | **Dữ liệu để kiểm thử** | RoutingKey: `subscription.activated`; Seed: DB sạch, spy đầy đủ; Event: UserId=2116, PlanType='MONTHLY', Amount=10.00, EndDate=UtcNow+30d. |
| 8 | **Kết quả mong đợi** | Xử lý thành công `subscription.activated` cho kịch bản (Kiểm tra tiêu đề chính xác `'Welcome to Chef James Thew VIP Pass!'`); dữ liệu lưu SQL và thông báo khớp định dạng `$10.00` / `MONTHLY`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationEventProcessor.ProcessSubscriptionActivatedAsync; EmailDispatcher.SendMembershipActivatedAsync. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 37. NOT-EVENT-0037 — Event subscription.activated — Biên dữ liệu kích hoạt gói #17: Kiểm tra `TargetUrl` chính xác `'/recipes'` [NOT-EVENT-0037]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 37 |
| 2 | **ID/Mã kiểm thử** | NOT-EVENT-0037 |
| 3 | **Tên kiểm thử** | Event subscription.activated — Biên dữ liệu kích hoạt gói #17: Kiểm tra `TargetUrl` chính xác `'/recipes'` [NOT-EVENT-0037] |
| 4 | **Mô tả kiểm thử** | Kiểm tra `ProcessSubscriptionActivatedAsync` đồng bộ bảng `NotificationRecipients`, tạo thông báo chào mừng và gửi email: Biên dữ liệu kích hoạt gói #17: Kiểm tra `TargetUrl` chính xác `'/recipes'`. |
| 5 | **Môi trường kiểm thử** | Môi trường Integration QA cô lập cho NotificationEventProcessor, RabbitMqNotificationWorker, EmailDispatcher và LegacyNotificationImporter; NotificationDbContext riêng, RabbitMQ broker/channel giả lập theo dõi ExchangeDeclare/QueueDeclare/BasicAck/BasicNack(requeue) và Dead-Letter Queue `jamesthew.notification.dead.queue`; spy cho NotificationsHub, ContestLiveHub, FCM và SMTP; không kết nối dịch vụ ngoài. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và cấu hình dữ liệu nền/stub: DB sạch, spy đầy đủ. 2) Đóng gói payload sự kiện (IntegrationEventEnvelope v1 hoặc legacy JSON) và kích hoạt: RoutingKey=`subscription.activated`, Payload: UserId=2117, PlanType='MONTHLY', Amount=10.00, EndDate=UtcNow+30d. 3) Theo dõi luồng xử lý tại `NotificationEventProcessor` / `RabbitMqNotificationWorker` (hoặc Importer/EmailDispatcher). 4) Truy vấn lại SQL (`Notifications`, `NotificationRecipients`, `ImportMarkers`) và đối chiếu spy: Kiểm tra `NotificationRecipients`, `Notifications`, SignalR, FCM và `SendMembershipActivatedAsync`. 5) Xác nhận hành vi ACK/NACK/DLQ và tính lũy đẳng khi phát lại cùng sự kiện; lưu log đã che PII. |
| 7 | **Dữ liệu để kiểm thử** | RoutingKey: `subscription.activated`; Seed: DB sạch, spy đầy đủ; Event: UserId=2117, PlanType='MONTHLY', Amount=10.00, EndDate=UtcNow+30d. |
| 8 | **Kết quả mong đợi** | Xử lý thành công `subscription.activated` cho kịch bản (Kiểm tra `TargetUrl` chính xác `'/recipes'`); dữ liệu lưu SQL và thông báo khớp định dạng `$10.00` / `MONTHLY`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationEventProcessor.ProcessSubscriptionActivatedAsync; EmailDispatcher.SendMembershipActivatedAsync. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 38. NOT-EVENT-0038 — Event subscription.activated — Biên dữ liệu kích hoạt gói #18: Hai user khác nhau (2001 và 2002) kích hoạt cùng mốc `Timestamp.Ticks` không xung đột EventKey [NOT-EVENT-0038]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 38 |
| 2 | **ID/Mã kiểm thử** | NOT-EVENT-0038 |
| 3 | **Tên kiểm thử** | Event subscription.activated — Biên dữ liệu kích hoạt gói #18: Hai user khác nhau (2001 và 2002) kích hoạt cùng mốc `Timestamp.Ticks` không xung đột EventKey [NOT-EVENT-0038] |
| 4 | **Mô tả kiểm thử** | Kiểm tra `ProcessSubscriptionActivatedAsync` đồng bộ bảng `NotificationRecipients`, tạo thông báo chào mừng và gửi email: Biên dữ liệu kích hoạt gói #18: Hai user khác nhau (2001 và 2002) kích hoạt cùng mốc `Timestamp.Ticks` không xung đột EventKey. |
| 5 | **Môi trường kiểm thử** | Môi trường Integration QA cô lập cho NotificationEventProcessor, RabbitMqNotificationWorker, EmailDispatcher và LegacyNotificationImporter; NotificationDbContext riêng, RabbitMQ broker/channel giả lập theo dõi ExchangeDeclare/QueueDeclare/BasicAck/BasicNack(requeue) và Dead-Letter Queue `jamesthew.notification.dead.queue`; spy cho NotificationsHub, ContestLiveHub, FCM và SMTP; không kết nối dịch vụ ngoài. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và cấu hình dữ liệu nền/stub: DB sạch, spy đầy đủ. 2) Đóng gói payload sự kiện (IntegrationEventEnvelope v1 hoặc legacy JSON) và kích hoạt: RoutingKey=`subscription.activated`, Payload: UserId=2118, PlanType='MONTHLY', Amount=10.00, EndDate=UtcNow+30d. 3) Theo dõi luồng xử lý tại `NotificationEventProcessor` / `RabbitMqNotificationWorker` (hoặc Importer/EmailDispatcher). 4) Truy vấn lại SQL (`Notifications`, `NotificationRecipients`, `ImportMarkers`) và đối chiếu spy: Kiểm tra `NotificationRecipients`, `Notifications`, SignalR, FCM và `SendMembershipActivatedAsync`. 5) Xác nhận hành vi ACK/NACK/DLQ và tính lũy đẳng khi phát lại cùng sự kiện; lưu log đã che PII. |
| 7 | **Dữ liệu để kiểm thử** | RoutingKey: `subscription.activated`; Seed: DB sạch, spy đầy đủ; Event: UserId=2118, PlanType='MONTHLY', Amount=10.00, EndDate=UtcNow+30d. |
| 8 | **Kết quả mong đợi** | Xử lý thành công `subscription.activated` cho kịch bản (Hai user khác nhau (2001 và 2002) kích hoạt cùng mốc `Timestamp.Ticks` không xung đột EventKey); dữ liệu lưu SQL và thông báo khớp định dạng `$10.00` / `MONTHLY`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationEventProcessor.ProcessSubscriptionActivatedAsync; EmailDispatcher.SendMembershipActivatedAsync. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 39. NOT-EVENT-0039 — Event subscription.activated — Biên dữ liệu kích hoạt gói #19: Envelope có thêm trường lạ `extraField` từ phiên bản mới vẫn tương thích đọc bình thường [NOT-EVENT-0039]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 39 |
| 2 | **ID/Mã kiểm thử** | NOT-EVENT-0039 |
| 3 | **Tên kiểm thử** | Event subscription.activated — Biên dữ liệu kích hoạt gói #19: Envelope có thêm trường lạ `extraField` từ phiên bản mới vẫn tương thích đọc bình thường [NOT-EVENT-0039] |
| 4 | **Mô tả kiểm thử** | Kiểm tra `ProcessSubscriptionActivatedAsync` đồng bộ bảng `NotificationRecipients`, tạo thông báo chào mừng và gửi email: Biên dữ liệu kích hoạt gói #19: Envelope có thêm trường lạ `extraField` từ phiên bản mới vẫn tương thích đọc bình thường. |
| 5 | **Môi trường kiểm thử** | Môi trường Integration QA cô lập cho NotificationEventProcessor, RabbitMqNotificationWorker, EmailDispatcher và LegacyNotificationImporter; NotificationDbContext riêng, RabbitMQ broker/channel giả lập theo dõi ExchangeDeclare/QueueDeclare/BasicAck/BasicNack(requeue) và Dead-Letter Queue `jamesthew.notification.dead.queue`; spy cho NotificationsHub, ContestLiveHub, FCM và SMTP; không kết nối dịch vụ ngoài. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và cấu hình dữ liệu nền/stub: DB sạch, spy đầy đủ. 2) Đóng gói payload sự kiện (IntegrationEventEnvelope v1 hoặc legacy JSON) và kích hoạt: RoutingKey=`subscription.activated`, Payload: UserId=2119, PlanType='MONTHLY', Amount=10.00, EndDate=UtcNow+30d. 3) Theo dõi luồng xử lý tại `NotificationEventProcessor` / `RabbitMqNotificationWorker` (hoặc Importer/EmailDispatcher). 4) Truy vấn lại SQL (`Notifications`, `NotificationRecipients`, `ImportMarkers`) và đối chiếu spy: Kiểm tra `NotificationRecipients`, `Notifications`, SignalR, FCM và `SendMembershipActivatedAsync`. 5) Xác nhận hành vi ACK/NACK/DLQ và tính lũy đẳng khi phát lại cùng sự kiện; lưu log đã che PII. |
| 7 | **Dữ liệu để kiểm thử** | RoutingKey: `subscription.activated`; Seed: DB sạch, spy đầy đủ; Event: UserId=2119, PlanType='MONTHLY', Amount=10.00, EndDate=UtcNow+30d. |
| 8 | **Kết quả mong đợi** | Xử lý thành công `subscription.activated` cho kịch bản (Envelope có thêm trường lạ `extraField` từ phiên bản mới vẫn tương thích đọc bình thường); dữ liệu lưu SQL và thông báo khớp định dạng `$10.00` / `MONTHLY`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationEventProcessor.ProcessSubscriptionActivatedAsync; EmailDispatcher.SendMembershipActivatedAsync. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 40. NOT-EVENT-0040 — Event subscription.activated — Biên dữ liệu kích hoạt gói #20: Routing key khớp chính xác hằng số `MessagingConstants.RoutingKeys.SubscriptionActivated` [NOT-EVENT-0040]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 40 |
| 2 | **ID/Mã kiểm thử** | NOT-EVENT-0040 |
| 3 | **Tên kiểm thử** | Event subscription.activated — Biên dữ liệu kích hoạt gói #20: Routing key khớp chính xác hằng số `MessagingConstants.RoutingKeys.SubscriptionActivated` [NOT-EVENT-0040] |
| 4 | **Mô tả kiểm thử** | Kiểm tra `ProcessSubscriptionActivatedAsync` đồng bộ bảng `NotificationRecipients`, tạo thông báo chào mừng và gửi email: Biên dữ liệu kích hoạt gói #20: Routing key khớp chính xác hằng số `MessagingConstants.RoutingKeys.SubscriptionActivated`. |
| 5 | **Môi trường kiểm thử** | Môi trường Integration QA cô lập cho NotificationEventProcessor, RabbitMqNotificationWorker, EmailDispatcher và LegacyNotificationImporter; NotificationDbContext riêng, RabbitMQ broker/channel giả lập theo dõi ExchangeDeclare/QueueDeclare/BasicAck/BasicNack(requeue) và Dead-Letter Queue `jamesthew.notification.dead.queue`; spy cho NotificationsHub, ContestLiveHub, FCM và SMTP; không kết nối dịch vụ ngoài. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và cấu hình dữ liệu nền/stub: DB sạch, spy đầy đủ. 2) Đóng gói payload sự kiện (IntegrationEventEnvelope v1 hoặc legacy JSON) và kích hoạt: RoutingKey=`subscription.activated`, Payload: UserId=2120, PlanType='MONTHLY', Amount=10.00, EndDate=UtcNow+30d. 3) Theo dõi luồng xử lý tại `NotificationEventProcessor` / `RabbitMqNotificationWorker` (hoặc Importer/EmailDispatcher). 4) Truy vấn lại SQL (`Notifications`, `NotificationRecipients`, `ImportMarkers`) và đối chiếu spy: Kiểm tra `NotificationRecipients`, `Notifications`, SignalR, FCM và `SendMembershipActivatedAsync`. 5) Xác nhận hành vi ACK/NACK/DLQ và tính lũy đẳng khi phát lại cùng sự kiện; lưu log đã che PII. |
| 7 | **Dữ liệu để kiểm thử** | RoutingKey: `subscription.activated`; Seed: DB sạch, spy đầy đủ; Event: UserId=2120, PlanType='MONTHLY', Amount=10.00, EndDate=UtcNow+30d. |
| 8 | **Kết quả mong đợi** | Xử lý thành công `subscription.activated` cho kịch bản (Routing key khớp chính xác hằng số `MessagingConstants.RoutingKeys.SubscriptionActivated`); dữ liệu lưu SQL và thông báo khớp định dạng `$10.00` / `MONTHLY`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationEventProcessor.ProcessSubscriptionActivatedAsync; EmailDispatcher.SendMembershipActivatedAsync. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 41. NOT-EVENT-0041 — Event subscription.expired — Hạ trạng thái IsActive = false cho VIP Member hiện có và tạo thông báo hết hạn [NOT-EVENT-0041]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 41 |
| 2 | **ID/Mã kiểm thử** | NOT-EVENT-0041 |
| 3 | **Tên kiểm thử** | Event subscription.expired — Hạ trạng thái IsActive = false cho VIP Member hiện có và tạo thông báo hết hạn [NOT-EVENT-0041] |
| 4 | **Mô tả kiểm thử** | Xác minh `ProcessSubscriptionExpiredAsync` thu hồi cờ `IsActive` trong projection và thông báo nhắc gia hạn: Hạ trạng thái IsActive = false cho VIP Member hiện có và tạo thông báo hết hạn. |
| 5 | **Môi trường kiểm thử** | Môi trường Integration QA cô lập cho NotificationEventProcessor, RabbitMqNotificationWorker, EmailDispatcher và LegacyNotificationImporter; NotificationDbContext riêng, RabbitMQ broker/channel giả lập theo dõi ExchangeDeclare/QueueDeclare/BasicAck/BasicNack(requeue) và Dead-Letter Queue `jamesthew.notification.dead.queue`; spy cho NotificationsHub, ContestLiveHub, FCM và SMTP; không kết nối dịch vụ ngoài. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và cấu hình dữ liệu nền/stub: Seed User 2001 (`Role='MEMBER', IsActive=true, SubscriptionEndUtc=+5d`). 2) Đóng gói payload sự kiện (IntegrationEventEnvelope v1 hoặc legacy JSON) và kích hoạt: RoutingKey=`subscription.expired`, Payload: UserId=2001, ExpiredAt=2026-12-19T00:00:00Z. 3) Theo dõi luồng xử lý tại `NotificationEventProcessor` / `RabbitMqNotificationWorker` (hoặc Importer/EmailDispatcher). 4) Truy vấn lại SQL (`Notifications`, `NotificationRecipients`, `ImportMarkers`) và đối chiếu spy: Kiểm tra `Recipients.IsActive`, `Notifications.EventKey` và cô lập với user khác. 5) Xác nhận hành vi ACK/NACK/DLQ và tính lũy đẳng khi phát lại cùng sự kiện; lưu log đã che PII. |
| 7 | **Dữ liệu để kiểm thử** | RoutingKey: `subscription.expired`; Seed: Seed User 2001 (`Role='MEMBER', IsActive=true, SubscriptionEndUtc=+5d`); Event: UserId=2001, ExpiredAt=2026-12-19T00:00:00Z. |
| 8 | **Kết quả mong đợi** | `Recipients.Find(2001).IsActive == false`, `SubscriptionEndUtc` cập nhật theo `ExpiredAt` (UTC), tạo 1 thông báo `'Your VIP pass has expired'` (`TargetUrl='/profile'`). |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationEventProcessor.ProcessSubscriptionExpiredAsync. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 42. NOT-EVENT-0042 — Event subscription.expired — UserId chưa tồn tại trong bảng NotificationRecipients -> không văng lỗi, vẫn tạo thông báo hết hạn [NOT-EVENT-0042]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 42 |
| 2 | **ID/Mã kiểm thử** | NOT-EVENT-0042 |
| 3 | **Tên kiểm thử** | Event subscription.expired — UserId chưa tồn tại trong bảng NotificationRecipients -> không văng lỗi, vẫn tạo thông báo hết hạn [NOT-EVENT-0042] |
| 4 | **Mô tả kiểm thử** | Xác minh `ProcessSubscriptionExpiredAsync` thu hồi cờ `IsActive` trong projection và thông báo nhắc gia hạn: UserId chưa tồn tại trong bảng NotificationRecipients -> không văng lỗi, vẫn tạo thông báo hết hạn. |
| 5 | **Môi trường kiểm thử** | Môi trường Integration QA cô lập cho NotificationEventProcessor, RabbitMqNotificationWorker, EmailDispatcher và LegacyNotificationImporter; NotificationDbContext riêng, RabbitMQ broker/channel giả lập theo dõi ExchangeDeclare/QueueDeclare/BasicAck/BasicNack(requeue) và Dead-Letter Queue `jamesthew.notification.dead.queue`; spy cho NotificationsHub, ContestLiveHub, FCM và SMTP; không kết nối dịch vụ ngoài. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và cấu hình dữ liệu nền/stub: Bảng `NotificationRecipients` rỗng. 2) Đóng gói payload sự kiện (IntegrationEventEnvelope v1 hoặc legacy JSON) và kích hoạt: RoutingKey=`subscription.expired`, Payload: UserId=2099, ExpiredAt=2026-12-19T00:00:00Z. 3) Theo dõi luồng xử lý tại `NotificationEventProcessor` / `RabbitMqNotificationWorker` (hoặc Importer/EmailDispatcher). 4) Truy vấn lại SQL (`Notifications`, `NotificationRecipients`, `ImportMarkers`) và đối chiếu spy: Kiểm tra `Recipients.IsActive`, `Notifications.EventKey` và cô lập với user khác. 5) Xác nhận hành vi ACK/NACK/DLQ và tính lũy đẳng khi phát lại cùng sự kiện; lưu log đã che PII. |
| 7 | **Dữ liệu để kiểm thử** | RoutingKey: `subscription.expired`; Seed: Bảng `NotificationRecipients` rỗng; Event: UserId=2099, ExpiredAt=2026-12-19T00:00:00Z. |
| 8 | **Kết quả mong đợi** | `recipient is null` được bỏ qua an toàn; vẫn tạo 1 dòng `Notifications` cho `UserId=2099` với `TargetUrl='/profile'`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationEventProcessor.ProcessSubscriptionExpiredAsync. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 43. NOT-EVENT-0043 — Event subscription.expired — Sau khi nhận `subscription.expired`, User 2001 không còn nhận thông báo công thức/cuộc thi VIP mới [NOT-EVENT-0043]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 43 |
| 2 | **ID/Mã kiểm thử** | NOT-EVENT-0043 |
| 3 | **Tên kiểm thử** | Event subscription.expired — Sau khi nhận `subscription.expired`, User 2001 không còn nhận thông báo công thức/cuộc thi VIP mới [NOT-EVENT-0043] |
| 4 | **Mô tả kiểm thử** | Xác minh `ProcessSubscriptionExpiredAsync` thu hồi cờ `IsActive` trong projection và thông báo nhắc gia hạn: Sau khi nhận `subscription.expired`, User 2001 không còn nhận thông báo công thức/cuộc thi VIP mới. |
| 5 | **Môi trường kiểm thử** | Môi trường Integration QA cô lập cho NotificationEventProcessor, RabbitMqNotificationWorker, EmailDispatcher và LegacyNotificationImporter; NotificationDbContext riêng, RabbitMQ broker/channel giả lập theo dõi ExchangeDeclare/QueueDeclare/BasicAck/BasicNack(requeue) và Dead-Letter Queue `jamesthew.notification.dead.queue`; spy cho NotificationsHub, ContestLiveHub, FCM và SMTP; không kết nối dịch vụ ngoài. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và cấu hình dữ liệu nền/stub: Seed User 2001 đang là VIP active. 2) Đóng gói payload sự kiện (IntegrationEventEnvelope v1 hoặc legacy JSON) và kích hoạt: RoutingKey=`subscription.expired`, Payload: Bước 1: xử lý `subscription.expired` cho 2001; Bước 2: phát `recipe.published`. 3) Theo dõi luồng xử lý tại `NotificationEventProcessor` / `RabbitMqNotificationWorker` (hoặc Importer/EmailDispatcher). 4) Truy vấn lại SQL (`Notifications`, `NotificationRecipients`, `ImportMarkers`) và đối chiếu spy: Kiểm tra `Recipients.IsActive`, `Notifications.EventKey` và cô lập với user khác. 5) Xác nhận hành vi ACK/NACK/DLQ và tính lũy đẳng khi phát lại cùng sự kiện; lưu log đã che PII. |
| 7 | **Dữ liệu để kiểm thử** | RoutingKey: `subscription.expired`; Seed: Seed User 2001 đang là VIP active; Event: Bước 1: xử lý `subscription.expired` cho 2001; Bước 2: phát `recipe.published`. |
| 8 | **Kết quả mong đợi** | Ở Bước 2, User 2001 đã có `IsActive=false` nên bị loại khỏi tập người nhận VIP (0 thông báo recipe). |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationEventProcessor.ProcessSubscriptionExpiredAsync. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 44. NOT-EVENT-0044 — Event subscription.expired — Khử trùng lặp khi phát lại cùng sự kiện `subscription.expired` lần thứ 2 [NOT-EVENT-0044]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 44 |
| 2 | **ID/Mã kiểm thử** | NOT-EVENT-0044 |
| 3 | **Tên kiểm thử** | Event subscription.expired — Khử trùng lặp khi phát lại cùng sự kiện `subscription.expired` lần thứ 2 [NOT-EVENT-0044] |
| 4 | **Mô tả kiểm thử** | Xác minh `ProcessSubscriptionExpiredAsync` thu hồi cờ `IsActive` trong projection và thông báo nhắc gia hạn: Khử trùng lặp khi phát lại cùng sự kiện `subscription.expired` lần thứ 2. |
| 5 | **Môi trường kiểm thử** | Môi trường Integration QA cô lập cho NotificationEventProcessor, RabbitMqNotificationWorker, EmailDispatcher và LegacyNotificationImporter; NotificationDbContext riêng, RabbitMQ broker/channel giả lập theo dõi ExchangeDeclare/QueueDeclare/BasicAck/BasicNack(requeue) và Dead-Letter Queue `jamesthew.notification.dead.queue`; spy cho NotificationsHub, ContestLiveHub, FCM và SMTP; không kết nối dịch vụ ngoài. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và cấu hình dữ liệu nền/stub: Seed User 2001 active. 2) Đóng gói payload sự kiện (IntegrationEventEnvelope v1 hoặc legacy JSON) và kích hoạt: RoutingKey=`subscription.expired`, Payload: Phát 2 lần cùng `UserId=2001, ExpiredAt=T0`. 3) Theo dõi luồng xử lý tại `NotificationEventProcessor` / `RabbitMqNotificationWorker` (hoặc Importer/EmailDispatcher). 4) Truy vấn lại SQL (`Notifications`, `NotificationRecipients`, `ImportMarkers`) và đối chiếu spy: Kiểm tra `Recipients.IsActive`, `Notifications.EventKey` và cô lập với user khác. 5) Xác nhận hành vi ACK/NACK/DLQ và tính lũy đẳng khi phát lại cùng sự kiện; lưu log đã che PII. |
| 7 | **Dữ liệu để kiểm thử** | RoutingKey: `subscription.expired`; Seed: Seed User 2001 active; Event: Phát 2 lần cùng `UserId=2001, ExpiredAt=T0`. |
| 8 | **Kết quả mong đợi** | `EventKey='subscription.expired:2001:' + T0.Ticks` chặn bản sao; chỉ có đúng 1 thông báo hết hạn trong DB. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationEventProcessor.ProcessSubscriptionExpiredAsync. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 45. NOT-EVENT-0045 — Event subscription.expired — Khử trùng chéo với SubscriptionReminderWorker khi cả hai cùng xử lý một mốc hết hạn [NOT-EVENT-0045]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 45 |
| 2 | **ID/Mã kiểm thử** | NOT-EVENT-0045 |
| 3 | **Tên kiểm thử** | Event subscription.expired — Khử trùng chéo với SubscriptionReminderWorker khi cả hai cùng xử lý một mốc hết hạn [NOT-EVENT-0045] |
| 4 | **Mô tả kiểm thử** | Xác minh `ProcessSubscriptionExpiredAsync` thu hồi cờ `IsActive` trong projection và thông báo nhắc gia hạn: Khử trùng chéo với SubscriptionReminderWorker khi cả hai cùng xử lý một mốc hết hạn. |
| 5 | **Môi trường kiểm thử** | Môi trường Integration QA cô lập cho NotificationEventProcessor, RabbitMqNotificationWorker, EmailDispatcher và LegacyNotificationImporter; NotificationDbContext riêng, RabbitMQ broker/channel giả lập theo dõi ExchangeDeclare/QueueDeclare/BasicAck/BasicNack(requeue) và Dead-Letter Queue `jamesthew.notification.dead.queue`; spy cho NotificationsHub, ContestLiveHub, FCM và SMTP; không kết nối dịch vụ ngoài. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và cấu hình dữ liệu nền/stub: Worker nhắc hạn đã chạy trước và tạo `EventKey='subscription.expired:2001:' + EndUtc.Ticks`. 2) Đóng gói payload sự kiện (IntegrationEventEnvelope v1 hoặc legacy JSON) và kích hoạt: RoutingKey=`subscription.expired`, Payload: RabbitMQ gửi tiếp `SubscriptionExpiredEvent` với `ExpiredAt == EndUtc`. 3) Theo dõi luồng xử lý tại `NotificationEventProcessor` / `RabbitMqNotificationWorker` (hoặc Importer/EmailDispatcher). 4) Truy vấn lại SQL (`Notifications`, `NotificationRecipients`, `ImportMarkers`) và đối chiếu spy: Kiểm tra `Recipients.IsActive`, `Notifications.EventKey` và cô lập với user khác. 5) Xác nhận hành vi ACK/NACK/DLQ và tính lũy đẳng khi phát lại cùng sự kiện; lưu log đã che PII. |
| 7 | **Dữ liệu để kiểm thử** | RoutingKey: `subscription.expired`; Seed: Worker nhắc hạn đã chạy trước và tạo `EventKey='subscription.expired:2001:' + EndUtc.Ticks`; Event: RabbitMQ gửi tiếp `SubscriptionExpiredEvent` với `ExpiredAt == EndUtc`. |
| 8 | **Kết quả mong đợi** | Do dùng chung công thức `EventKey`, consumer không tạo thông báo hết hạn thứ hai cho người dùng! |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationEventProcessor.ProcessSubscriptionExpiredAsync. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 46. NOT-EVENT-0046 — Event subscription.expired — Chuẩn hóa ExpiredAt có DateTimeKind.Unspecified thành UTC [NOT-EVENT-0046]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 46 |
| 2 | **ID/Mã kiểm thử** | NOT-EVENT-0046 |
| 3 | **Tên kiểm thử** | Event subscription.expired — Chuẩn hóa ExpiredAt có DateTimeKind.Unspecified thành UTC [NOT-EVENT-0046] |
| 4 | **Mô tả kiểm thử** | Xác minh `ProcessSubscriptionExpiredAsync` thu hồi cờ `IsActive` trong projection và thông báo nhắc gia hạn: Chuẩn hóa ExpiredAt có DateTimeKind.Unspecified thành UTC. |
| 5 | **Môi trường kiểm thử** | Môi trường Integration QA cô lập cho NotificationEventProcessor, RabbitMqNotificationWorker, EmailDispatcher và LegacyNotificationImporter; NotificationDbContext riêng, RabbitMQ broker/channel giả lập theo dõi ExchangeDeclare/QueueDeclare/BasicAck/BasicNack(requeue) và Dead-Letter Queue `jamesthew.notification.dead.queue`; spy cho NotificationsHub, ContestLiveHub, FCM và SMTP; không kết nối dịch vụ ngoài. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và cấu hình dữ liệu nền/stub: Seed User 2001 active. 2) Đóng gói payload sự kiện (IntegrationEventEnvelope v1 hoặc legacy JSON) và kích hoạt: RoutingKey=`subscription.expired`, Payload: ExpiredAt kiểu `Unspecified`. 3) Theo dõi luồng xử lý tại `NotificationEventProcessor` / `RabbitMqNotificationWorker` (hoặc Importer/EmailDispatcher). 4) Truy vấn lại SQL (`Notifications`, `NotificationRecipients`, `ImportMarkers`) và đối chiếu spy: Kiểm tra `Recipients.IsActive`, `Notifications.EventKey` và cô lập với user khác. 5) Xác nhận hành vi ACK/NACK/DLQ và tính lũy đẳng khi phát lại cùng sự kiện; lưu log đã che PII. |
| 7 | **Dữ liệu để kiểm thử** | RoutingKey: `subscription.expired`; Seed: Seed User 2001 active; Event: ExpiredAt kiểu `Unspecified`. |
| 8 | **Kết quả mong đợi** | `SubscriptionEndUtc` lưu với `Kind=Utc` chính xác. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationEventProcessor.ProcessSubscriptionExpiredAsync. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 47. NOT-EVENT-0047 — Event subscription.expired — Chuẩn hóa ExpiredAt có DateTimeKind.Local sang UTC [NOT-EVENT-0047]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 47 |
| 2 | **ID/Mã kiểm thử** | NOT-EVENT-0047 |
| 3 | **Tên kiểm thử** | Event subscription.expired — Chuẩn hóa ExpiredAt có DateTimeKind.Local sang UTC [NOT-EVENT-0047] |
| 4 | **Mô tả kiểm thử** | Xác minh `ProcessSubscriptionExpiredAsync` thu hồi cờ `IsActive` trong projection và thông báo nhắc gia hạn: Chuẩn hóa ExpiredAt có DateTimeKind.Local sang UTC. |
| 5 | **Môi trường kiểm thử** | Môi trường Integration QA cô lập cho NotificationEventProcessor, RabbitMqNotificationWorker, EmailDispatcher và LegacyNotificationImporter; NotificationDbContext riêng, RabbitMQ broker/channel giả lập theo dõi ExchangeDeclare/QueueDeclare/BasicAck/BasicNack(requeue) và Dead-Letter Queue `jamesthew.notification.dead.queue`; spy cho NotificationsHub, ContestLiveHub, FCM và SMTP; không kết nối dịch vụ ngoài. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và cấu hình dữ liệu nền/stub: Seed User 2001 active. 2) Đóng gói payload sự kiện (IntegrationEventEnvelope v1 hoặc legacy JSON) và kích hoạt: RoutingKey=`subscription.expired`, Payload: ExpiredAt kiểu `Local`. 3) Theo dõi luồng xử lý tại `NotificationEventProcessor` / `RabbitMqNotificationWorker` (hoặc Importer/EmailDispatcher). 4) Truy vấn lại SQL (`Notifications`, `NotificationRecipients`, `ImportMarkers`) và đối chiếu spy: Kiểm tra `Recipients.IsActive`, `Notifications.EventKey` và cô lập với user khác. 5) Xác nhận hành vi ACK/NACK/DLQ và tính lũy đẳng khi phát lại cùng sự kiện; lưu log đã che PII. |
| 7 | **Dữ liệu để kiểm thử** | RoutingKey: `subscription.expired`; Seed: Seed User 2001 active; Event: ExpiredAt kiểu `Local`. |
| 8 | **Kết quả mong đợi** | Chuyển sang UTC đúng mốc thời gian tuyệt đối. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationEventProcessor.ProcessSubscriptionExpiredAsync. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 48. NOT-EVENT-0048 — Event subscription.expired — Đẩy SignalR `notificationReceived` tới group `'2001'` với TargetUrl = '/profile' [NOT-EVENT-0048]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 48 |
| 2 | **ID/Mã kiểm thử** | NOT-EVENT-0048 |
| 3 | **Tên kiểm thử** | Event subscription.expired — Đẩy SignalR `notificationReceived` tới group `'2001'` với TargetUrl = '/profile' [NOT-EVENT-0048] |
| 4 | **Mô tả kiểm thử** | Xác minh `ProcessSubscriptionExpiredAsync` thu hồi cờ `IsActive` trong projection và thông báo nhắc gia hạn: Đẩy SignalR `notificationReceived` tới group `'2001'` với TargetUrl = '/profile'. |
| 5 | **Môi trường kiểm thử** | Môi trường Integration QA cô lập cho NotificationEventProcessor, RabbitMqNotificationWorker, EmailDispatcher và LegacyNotificationImporter; NotificationDbContext riêng, RabbitMQ broker/channel giả lập theo dõi ExchangeDeclare/QueueDeclare/BasicAck/BasicNack(requeue) và Dead-Letter Queue `jamesthew.notification.dead.queue`; spy cho NotificationsHub, ContestLiveHub, FCM và SMTP; không kết nối dịch vụ ngoài. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và cấu hình dữ liệu nền/stub: User 2001 đang online SignalR. 2) Đóng gói payload sự kiện (IntegrationEventEnvelope v1 hoặc legacy JSON) và kích hoạt: RoutingKey=`subscription.expired`, Payload: UserId=2001, ExpiredAt=T0. 3) Theo dõi luồng xử lý tại `NotificationEventProcessor` / `RabbitMqNotificationWorker` (hoặc Importer/EmailDispatcher). 4) Truy vấn lại SQL (`Notifications`, `NotificationRecipients`, `ImportMarkers`) và đối chiếu spy: Kiểm tra `Recipients.IsActive`, `Notifications.EventKey` và cô lập với user khác. 5) Xác nhận hành vi ACK/NACK/DLQ và tính lũy đẳng khi phát lại cùng sự kiện; lưu log đã che PII. |
| 7 | **Dữ liệu để kiểm thử** | RoutingKey: `subscription.expired`; Seed: User 2001 đang online SignalR; Event: UserId=2001, ExpiredAt=T0. |
| 8 | **Kết quả mong đợi** | Client nhận thông báo dẫn thẳng tới `'/profile'` để bấm gia hạn. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationEventProcessor.ProcessSubscriptionExpiredAsync. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 49. NOT-EVENT-0049 — Event subscription.expired — Đẩy FCM push tới thiết bị di động/web của User 2001 khi hết hạn [NOT-EVENT-0049]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 49 |
| 2 | **ID/Mã kiểm thử** | NOT-EVENT-0049 |
| 3 | **Tên kiểm thử** | Event subscription.expired — Đẩy FCM push tới thiết bị di động/web của User 2001 khi hết hạn [NOT-EVENT-0049] |
| 4 | **Mô tả kiểm thử** | Xác minh `ProcessSubscriptionExpiredAsync` thu hồi cờ `IsActive` trong projection và thông báo nhắc gia hạn: Đẩy FCM push tới thiết bị di động/web của User 2001 khi hết hạn. |
| 5 | **Môi trường kiểm thử** | Môi trường Integration QA cô lập cho NotificationEventProcessor, RabbitMqNotificationWorker, EmailDispatcher và LegacyNotificationImporter; NotificationDbContext riêng, RabbitMQ broker/channel giả lập theo dõi ExchangeDeclare/QueueDeclare/BasicAck/BasicNack(requeue) và Dead-Letter Queue `jamesthew.notification.dead.queue`; spy cho NotificationsHub, ContestLiveHub, FCM và SMTP; không kết nối dịch vụ ngoài. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và cấu hình dữ liệu nền/stub: User 2001 có 1 ANDROID token. 2) Đóng gói payload sự kiện (IntegrationEventEnvelope v1 hoặc legacy JSON) và kích hoạt: RoutingKey=`subscription.expired`, Payload: UserId=2001, ExpiredAt=T0. 3) Theo dõi luồng xử lý tại `NotificationEventProcessor` / `RabbitMqNotificationWorker` (hoặc Importer/EmailDispatcher). 4) Truy vấn lại SQL (`Notifications`, `NotificationRecipients`, `ImportMarkers`) và đối chiếu spy: Kiểm tra `Recipients.IsActive`, `Notifications.EventKey` và cô lập với user khác. 5) Xác nhận hành vi ACK/NACK/DLQ và tính lũy đẳng khi phát lại cùng sự kiện; lưu log đã che PII. |
| 7 | **Dữ liệu để kiểm thử** | RoutingKey: `subscription.expired`; Seed: User 2001 có 1 ANDROID token; Event: UserId=2001, ExpiredAt=T0. |
| 8 | **Kết quả mong đợi** | FCM spy ghi nhận 1 thông báo `'Your VIP pass has expired'` gửi tới thiết bị Android. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationEventProcessor.ProcessSubscriptionExpiredAsync. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 50. NOT-EVENT-0050 — Event subscription.expired — Sự kiện `subscription.expired` qua RabbitMQ không tự gọi SMTP gửi trùng email [NOT-EVENT-0050]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 50 |
| 2 | **ID/Mã kiểm thử** | NOT-EVENT-0050 |
| 3 | **Tên kiểm thử** | Event subscription.expired — Sự kiện `subscription.expired` qua RabbitMQ không tự gọi SMTP gửi trùng email [NOT-EVENT-0050] |
| 4 | **Mô tả kiểm thử** | Xác minh `ProcessSubscriptionExpiredAsync` thu hồi cờ `IsActive` trong projection và thông báo nhắc gia hạn: Sự kiện `subscription.expired` qua RabbitMQ không tự gọi SMTP gửi trùng email. |
| 5 | **Môi trường kiểm thử** | Môi trường Integration QA cô lập cho NotificationEventProcessor, RabbitMqNotificationWorker, EmailDispatcher và LegacyNotificationImporter; NotificationDbContext riêng, RabbitMQ broker/channel giả lập theo dõi ExchangeDeclare/QueueDeclare/BasicAck/BasicNack(requeue) và Dead-Letter Queue `jamesthew.notification.dead.queue`; spy cho NotificationsHub, ContestLiveHub, FCM và SMTP; không kết nối dịch vụ ngoài. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và cấu hình dữ liệu nền/stub: SMTP bật, User 2001 active. 2) Đóng gói payload sự kiện (IntegrationEventEnvelope v1 hoặc legacy JSON) và kích hoạt: RoutingKey=`subscription.expired`, Payload: UserId=2001, ExpiredAt=T0. 3) Theo dõi luồng xử lý tại `NotificationEventProcessor` / `RabbitMqNotificationWorker` (hoặc Importer/EmailDispatcher). 4) Truy vấn lại SQL (`Notifications`, `NotificationRecipients`, `ImportMarkers`) và đối chiếu spy: Kiểm tra `Recipients.IsActive`, `Notifications.EventKey` và cô lập với user khác. 5) Xác nhận hành vi ACK/NACK/DLQ và tính lũy đẳng khi phát lại cùng sự kiện; lưu log đã che PII. |
| 7 | **Dữ liệu để kiểm thử** | RoutingKey: `subscription.expired`; Seed: SMTP bật, User 2001 active; Event: UserId=2001, ExpiredAt=T0. |
| 8 | **Kết quả mong đợi** | `ProcessSubscriptionExpiredAsync` không gọi `emailDispatcher`; SMTP call count = 0. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationEventProcessor.ProcessSubscriptionExpiredAsync. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 51. NOT-EVENT-0051 — Event subscription.expired — Kịch bản hết hạn gói #1 (Envelope v1 camelCase, User 2201) [NOT-EVENT-0051]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 51 |
| 2 | **ID/Mã kiểm thử** | NOT-EVENT-0051 |
| 3 | **Tên kiểm thử** | Event subscription.expired — Kịch bản hết hạn gói #1 (Envelope v1 camelCase, User 2201) [NOT-EVENT-0051] |
| 4 | **Mô tả kiểm thử** | Xác minh `ProcessSubscriptionExpiredAsync` thu hồi cờ `IsActive` trong projection và thông báo nhắc gia hạn: Kịch bản hết hạn gói #1 (Envelope v1 camelCase, User 2201). |
| 5 | **Môi trường kiểm thử** | Môi trường Integration QA cô lập cho NotificationEventProcessor, RabbitMqNotificationWorker, EmailDispatcher và LegacyNotificationImporter; NotificationDbContext riêng, RabbitMQ broker/channel giả lập theo dõi ExchangeDeclare/QueueDeclare/BasicAck/BasicNack(requeue) và Dead-Letter Queue `jamesthew.notification.dead.queue`; spy cho NotificationsHub, ContestLiveHub, FCM và SMTP; không kết nối dịch vụ ngoài. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và cấu hình dữ liệu nền/stub: Seed User 2201 (`IsActive=true`) cùng User 2002 VIP còn hạn. 2) Đóng gói payload sự kiện (IntegrationEventEnvelope v1 hoặc legacy JSON) và kích hoạt: RoutingKey=`subscription.expired`, Payload: Định dạng Envelope v1 camelCase: `UserId=2201, ExpiredAt=2026-12-01T12:00:00Z`. 3) Theo dõi luồng xử lý tại `NotificationEventProcessor` / `RabbitMqNotificationWorker` (hoặc Importer/EmailDispatcher). 4) Truy vấn lại SQL (`Notifications`, `NotificationRecipients`, `ImportMarkers`) và đối chiếu spy: Kiểm tra `Recipients.IsActive`, `Notifications.EventKey` và cô lập với user khác. 5) Xác nhận hành vi ACK/NACK/DLQ và tính lũy đẳng khi phát lại cùng sự kiện; lưu log đã che PII. |
| 7 | **Dữ liệu để kiểm thử** | RoutingKey: `subscription.expired`; Seed: Seed User 2201 (`IsActive=true`) cùng User 2002 VIP còn hạn; Event: Định dạng Envelope v1 camelCase: `UserId=2201, ExpiredAt=2026-12-01T12:00:00Z`. |
| 8 | **Kết quả mong đợi** | Chỉ User 2201 chuyển `IsActive=false` và nhận 1 thông báo `IsRead=false`; User 2002 VIP còn hạn hoàn toàn không bị ảnh hưởng. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationEventProcessor.ProcessSubscriptionExpiredAsync. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 52. NOT-EVENT-0052 — Event subscription.expired — Kịch bản hết hạn gói #2 (Envelope PascalCase, User 2202) [NOT-EVENT-0052]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 52 |
| 2 | **ID/Mã kiểm thử** | NOT-EVENT-0052 |
| 3 | **Tên kiểm thử** | Event subscription.expired — Kịch bản hết hạn gói #2 (Envelope PascalCase, User 2202) [NOT-EVENT-0052] |
| 4 | **Mô tả kiểm thử** | Xác minh `ProcessSubscriptionExpiredAsync` thu hồi cờ `IsActive` trong projection và thông báo nhắc gia hạn: Kịch bản hết hạn gói #2 (Envelope PascalCase, User 2202). |
| 5 | **Môi trường kiểm thử** | Môi trường Integration QA cô lập cho NotificationEventProcessor, RabbitMqNotificationWorker, EmailDispatcher và LegacyNotificationImporter; NotificationDbContext riêng, RabbitMQ broker/channel giả lập theo dõi ExchangeDeclare/QueueDeclare/BasicAck/BasicNack(requeue) và Dead-Letter Queue `jamesthew.notification.dead.queue`; spy cho NotificationsHub, ContestLiveHub, FCM và SMTP; không kết nối dịch vụ ngoài. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và cấu hình dữ liệu nền/stub: Seed User 2202 (`IsActive=false`) cùng User 2002 VIP còn hạn. 2) Đóng gói payload sự kiện (IntegrationEventEnvelope v1 hoặc legacy JSON) và kích hoạt: RoutingKey=`subscription.expired`, Payload: Định dạng Envelope PascalCase: `UserId=2202, ExpiredAt=2026-12-02T12:00:00Z`. 3) Theo dõi luồng xử lý tại `NotificationEventProcessor` / `RabbitMqNotificationWorker` (hoặc Importer/EmailDispatcher). 4) Truy vấn lại SQL (`Notifications`, `NotificationRecipients`, `ImportMarkers`) và đối chiếu spy: Kiểm tra `Recipients.IsActive`, `Notifications.EventKey` và cô lập với user khác. 5) Xác nhận hành vi ACK/NACK/DLQ và tính lũy đẳng khi phát lại cùng sự kiện; lưu log đã che PII. |
| 7 | **Dữ liệu để kiểm thử** | RoutingKey: `subscription.expired`; Seed: Seed User 2202 (`IsActive=false`) cùng User 2002 VIP còn hạn; Event: Định dạng Envelope PascalCase: `UserId=2202, ExpiredAt=2026-12-02T12:00:00Z`. |
| 8 | **Kết quả mong đợi** | Chỉ User 2202 chuyển `IsActive=false` và nhận 1 thông báo `IsRead=false`; User 2002 VIP còn hạn hoàn toàn không bị ảnh hưởng. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationEventProcessor.ProcessSubscriptionExpiredAsync. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 53. NOT-EVENT-0053 — Event subscription.expired — Kịch bản hết hạn gói #3 (Direct legacy JSON DTO, User 2203) [NOT-EVENT-0053]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 53 |
| 2 | **ID/Mã kiểm thử** | NOT-EVENT-0053 |
| 3 | **Tên kiểm thử** | Event subscription.expired — Kịch bản hết hạn gói #3 (Direct legacy JSON DTO, User 2203) [NOT-EVENT-0053] |
| 4 | **Mô tả kiểm thử** | Xác minh `ProcessSubscriptionExpiredAsync` thu hồi cờ `IsActive` trong projection và thông báo nhắc gia hạn: Kịch bản hết hạn gói #3 (Direct legacy JSON DTO, User 2203). |
| 5 | **Môi trường kiểm thử** | Môi trường Integration QA cô lập cho NotificationEventProcessor, RabbitMqNotificationWorker, EmailDispatcher và LegacyNotificationImporter; NotificationDbContext riêng, RabbitMQ broker/channel giả lập theo dõi ExchangeDeclare/QueueDeclare/BasicAck/BasicNack(requeue) và Dead-Letter Queue `jamesthew.notification.dead.queue`; spy cho NotificationsHub, ContestLiveHub, FCM và SMTP; không kết nối dịch vụ ngoài. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và cấu hình dữ liệu nền/stub: Seed User 2203 (`IsActive=true`) cùng User 2002 VIP còn hạn. 2) Đóng gói payload sự kiện (IntegrationEventEnvelope v1 hoặc legacy JSON) và kích hoạt: RoutingKey=`subscription.expired`, Payload: Định dạng Direct legacy JSON DTO: `UserId=2203, ExpiredAt=2026-12-03T12:00:00Z`. 3) Theo dõi luồng xử lý tại `NotificationEventProcessor` / `RabbitMqNotificationWorker` (hoặc Importer/EmailDispatcher). 4) Truy vấn lại SQL (`Notifications`, `NotificationRecipients`, `ImportMarkers`) và đối chiếu spy: Kiểm tra `Recipients.IsActive`, `Notifications.EventKey` và cô lập với user khác. 5) Xác nhận hành vi ACK/NACK/DLQ và tính lũy đẳng khi phát lại cùng sự kiện; lưu log đã che PII. |
| 7 | **Dữ liệu để kiểm thử** | RoutingKey: `subscription.expired`; Seed: Seed User 2203 (`IsActive=true`) cùng User 2002 VIP còn hạn; Event: Định dạng Direct legacy JSON DTO: `UserId=2203, ExpiredAt=2026-12-03T12:00:00Z`. |
| 8 | **Kết quả mong đợi** | Chỉ User 2203 chuyển `IsActive=false` và nhận 1 thông báo `IsRead=false`; User 2002 VIP còn hạn hoàn toàn không bị ảnh hưởng. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationEventProcessor.ProcessSubscriptionExpiredAsync. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 54. NOT-EVENT-0054 — Event subscription.expired — Kịch bản hết hạn gói #4 (Envelope v1 camelCase, User 2204) [NOT-EVENT-0054]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 54 |
| 2 | **ID/Mã kiểm thử** | NOT-EVENT-0054 |
| 3 | **Tên kiểm thử** | Event subscription.expired — Kịch bản hết hạn gói #4 (Envelope v1 camelCase, User 2204) [NOT-EVENT-0054] |
| 4 | **Mô tả kiểm thử** | Xác minh `ProcessSubscriptionExpiredAsync` thu hồi cờ `IsActive` trong projection và thông báo nhắc gia hạn: Kịch bản hết hạn gói #4 (Envelope v1 camelCase, User 2204). |
| 5 | **Môi trường kiểm thử** | Môi trường Integration QA cô lập cho NotificationEventProcessor, RabbitMqNotificationWorker, EmailDispatcher và LegacyNotificationImporter; NotificationDbContext riêng, RabbitMQ broker/channel giả lập theo dõi ExchangeDeclare/QueueDeclare/BasicAck/BasicNack(requeue) và Dead-Letter Queue `jamesthew.notification.dead.queue`; spy cho NotificationsHub, ContestLiveHub, FCM và SMTP; không kết nối dịch vụ ngoài. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và cấu hình dữ liệu nền/stub: Seed User 2204 (`IsActive=false`) cùng User 2002 VIP còn hạn. 2) Đóng gói payload sự kiện (IntegrationEventEnvelope v1 hoặc legacy JSON) và kích hoạt: RoutingKey=`subscription.expired`, Payload: Định dạng Envelope v1 camelCase: `UserId=2204, ExpiredAt=2026-12-04T12:00:00Z`. 3) Theo dõi luồng xử lý tại `NotificationEventProcessor` / `RabbitMqNotificationWorker` (hoặc Importer/EmailDispatcher). 4) Truy vấn lại SQL (`Notifications`, `NotificationRecipients`, `ImportMarkers`) và đối chiếu spy: Kiểm tra `Recipients.IsActive`, `Notifications.EventKey` và cô lập với user khác. 5) Xác nhận hành vi ACK/NACK/DLQ và tính lũy đẳng khi phát lại cùng sự kiện; lưu log đã che PII. |
| 7 | **Dữ liệu để kiểm thử** | RoutingKey: `subscription.expired`; Seed: Seed User 2204 (`IsActive=false`) cùng User 2002 VIP còn hạn; Event: Định dạng Envelope v1 camelCase: `UserId=2204, ExpiredAt=2026-12-04T12:00:00Z`. |
| 8 | **Kết quả mong đợi** | Chỉ User 2204 chuyển `IsActive=false` và nhận 1 thông báo `IsRead=false`; User 2002 VIP còn hạn hoàn toàn không bị ảnh hưởng. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationEventProcessor.ProcessSubscriptionExpiredAsync. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 55. NOT-EVENT-0055 — Event subscription.expired — Kịch bản hết hạn gói #5 (Envelope PascalCase, User 2205) [NOT-EVENT-0055]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 55 |
| 2 | **ID/Mã kiểm thử** | NOT-EVENT-0055 |
| 3 | **Tên kiểm thử** | Event subscription.expired — Kịch bản hết hạn gói #5 (Envelope PascalCase, User 2205) [NOT-EVENT-0055] |
| 4 | **Mô tả kiểm thử** | Xác minh `ProcessSubscriptionExpiredAsync` thu hồi cờ `IsActive` trong projection và thông báo nhắc gia hạn: Kịch bản hết hạn gói #5 (Envelope PascalCase, User 2205). |
| 5 | **Môi trường kiểm thử** | Môi trường Integration QA cô lập cho NotificationEventProcessor, RabbitMqNotificationWorker, EmailDispatcher và LegacyNotificationImporter; NotificationDbContext riêng, RabbitMQ broker/channel giả lập theo dõi ExchangeDeclare/QueueDeclare/BasicAck/BasicNack(requeue) và Dead-Letter Queue `jamesthew.notification.dead.queue`; spy cho NotificationsHub, ContestLiveHub, FCM và SMTP; không kết nối dịch vụ ngoài. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và cấu hình dữ liệu nền/stub: Seed User 2205 (`IsActive=true`) cùng User 2002 VIP còn hạn. 2) Đóng gói payload sự kiện (IntegrationEventEnvelope v1 hoặc legacy JSON) và kích hoạt: RoutingKey=`subscription.expired`, Payload: Định dạng Envelope PascalCase: `UserId=2205, ExpiredAt=2026-12-05T12:00:00Z`. 3) Theo dõi luồng xử lý tại `NotificationEventProcessor` / `RabbitMqNotificationWorker` (hoặc Importer/EmailDispatcher). 4) Truy vấn lại SQL (`Notifications`, `NotificationRecipients`, `ImportMarkers`) và đối chiếu spy: Kiểm tra `Recipients.IsActive`, `Notifications.EventKey` và cô lập với user khác. 5) Xác nhận hành vi ACK/NACK/DLQ và tính lũy đẳng khi phát lại cùng sự kiện; lưu log đã che PII. |
| 7 | **Dữ liệu để kiểm thử** | RoutingKey: `subscription.expired`; Seed: Seed User 2205 (`IsActive=true`) cùng User 2002 VIP còn hạn; Event: Định dạng Envelope PascalCase: `UserId=2205, ExpiredAt=2026-12-05T12:00:00Z`. |
| 8 | **Kết quả mong đợi** | Chỉ User 2205 chuyển `IsActive=false` và nhận 1 thông báo `IsRead=false`; User 2002 VIP còn hạn hoàn toàn không bị ảnh hưởng. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationEventProcessor.ProcessSubscriptionExpiredAsync. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 56. NOT-EVENT-0056 — Event subscription.expired — Kịch bản hết hạn gói #6 (Direct legacy JSON DTO, User 2206) [NOT-EVENT-0056]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 56 |
| 2 | **ID/Mã kiểm thử** | NOT-EVENT-0056 |
| 3 | **Tên kiểm thử** | Event subscription.expired — Kịch bản hết hạn gói #6 (Direct legacy JSON DTO, User 2206) [NOT-EVENT-0056] |
| 4 | **Mô tả kiểm thử** | Xác minh `ProcessSubscriptionExpiredAsync` thu hồi cờ `IsActive` trong projection và thông báo nhắc gia hạn: Kịch bản hết hạn gói #6 (Direct legacy JSON DTO, User 2206). |
| 5 | **Môi trường kiểm thử** | Môi trường Integration QA cô lập cho NotificationEventProcessor, RabbitMqNotificationWorker, EmailDispatcher và LegacyNotificationImporter; NotificationDbContext riêng, RabbitMQ broker/channel giả lập theo dõi ExchangeDeclare/QueueDeclare/BasicAck/BasicNack(requeue) và Dead-Letter Queue `jamesthew.notification.dead.queue`; spy cho NotificationsHub, ContestLiveHub, FCM và SMTP; không kết nối dịch vụ ngoài. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và cấu hình dữ liệu nền/stub: Seed User 2206 (`IsActive=false`) cùng User 2002 VIP còn hạn. 2) Đóng gói payload sự kiện (IntegrationEventEnvelope v1 hoặc legacy JSON) và kích hoạt: RoutingKey=`subscription.expired`, Payload: Định dạng Direct legacy JSON DTO: `UserId=2206, ExpiredAt=2026-12-06T12:00:00Z`. 3) Theo dõi luồng xử lý tại `NotificationEventProcessor` / `RabbitMqNotificationWorker` (hoặc Importer/EmailDispatcher). 4) Truy vấn lại SQL (`Notifications`, `NotificationRecipients`, `ImportMarkers`) và đối chiếu spy: Kiểm tra `Recipients.IsActive`, `Notifications.EventKey` và cô lập với user khác. 5) Xác nhận hành vi ACK/NACK/DLQ và tính lũy đẳng khi phát lại cùng sự kiện; lưu log đã che PII. |
| 7 | **Dữ liệu để kiểm thử** | RoutingKey: `subscription.expired`; Seed: Seed User 2206 (`IsActive=false`) cùng User 2002 VIP còn hạn; Event: Định dạng Direct legacy JSON DTO: `UserId=2206, ExpiredAt=2026-12-06T12:00:00Z`. |
| 8 | **Kết quả mong đợi** | Chỉ User 2206 chuyển `IsActive=false` và nhận 1 thông báo `IsRead=false`; User 2002 VIP còn hạn hoàn toàn không bị ảnh hưởng. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationEventProcessor.ProcessSubscriptionExpiredAsync. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 57. NOT-EVENT-0057 — Event subscription.expired — Kịch bản hết hạn gói #7 (Envelope v1 camelCase, User 2207) [NOT-EVENT-0057]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 57 |
| 2 | **ID/Mã kiểm thử** | NOT-EVENT-0057 |
| 3 | **Tên kiểm thử** | Event subscription.expired — Kịch bản hết hạn gói #7 (Envelope v1 camelCase, User 2207) [NOT-EVENT-0057] |
| 4 | **Mô tả kiểm thử** | Xác minh `ProcessSubscriptionExpiredAsync` thu hồi cờ `IsActive` trong projection và thông báo nhắc gia hạn: Kịch bản hết hạn gói #7 (Envelope v1 camelCase, User 2207). |
| 5 | **Môi trường kiểm thử** | Môi trường Integration QA cô lập cho NotificationEventProcessor, RabbitMqNotificationWorker, EmailDispatcher và LegacyNotificationImporter; NotificationDbContext riêng, RabbitMQ broker/channel giả lập theo dõi ExchangeDeclare/QueueDeclare/BasicAck/BasicNack(requeue) và Dead-Letter Queue `jamesthew.notification.dead.queue`; spy cho NotificationsHub, ContestLiveHub, FCM và SMTP; không kết nối dịch vụ ngoài. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và cấu hình dữ liệu nền/stub: Seed User 2207 (`IsActive=true`) cùng User 2002 VIP còn hạn. 2) Đóng gói payload sự kiện (IntegrationEventEnvelope v1 hoặc legacy JSON) và kích hoạt: RoutingKey=`subscription.expired`, Payload: Định dạng Envelope v1 camelCase: `UserId=2207, ExpiredAt=2026-12-07T12:00:00Z`. 3) Theo dõi luồng xử lý tại `NotificationEventProcessor` / `RabbitMqNotificationWorker` (hoặc Importer/EmailDispatcher). 4) Truy vấn lại SQL (`Notifications`, `NotificationRecipients`, `ImportMarkers`) và đối chiếu spy: Kiểm tra `Recipients.IsActive`, `Notifications.EventKey` và cô lập với user khác. 5) Xác nhận hành vi ACK/NACK/DLQ và tính lũy đẳng khi phát lại cùng sự kiện; lưu log đã che PII. |
| 7 | **Dữ liệu để kiểm thử** | RoutingKey: `subscription.expired`; Seed: Seed User 2207 (`IsActive=true`) cùng User 2002 VIP còn hạn; Event: Định dạng Envelope v1 camelCase: `UserId=2207, ExpiredAt=2026-12-07T12:00:00Z`. |
| 8 | **Kết quả mong đợi** | Chỉ User 2207 chuyển `IsActive=false` và nhận 1 thông báo `IsRead=false`; User 2002 VIP còn hạn hoàn toàn không bị ảnh hưởng. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationEventProcessor.ProcessSubscriptionExpiredAsync. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 58. NOT-EVENT-0058 — Event subscription.expired — Kịch bản hết hạn gói #8 (Envelope PascalCase, User 2208) [NOT-EVENT-0058]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 58 |
| 2 | **ID/Mã kiểm thử** | NOT-EVENT-0058 |
| 3 | **Tên kiểm thử** | Event subscription.expired — Kịch bản hết hạn gói #8 (Envelope PascalCase, User 2208) [NOT-EVENT-0058] |
| 4 | **Mô tả kiểm thử** | Xác minh `ProcessSubscriptionExpiredAsync` thu hồi cờ `IsActive` trong projection và thông báo nhắc gia hạn: Kịch bản hết hạn gói #8 (Envelope PascalCase, User 2208). |
| 5 | **Môi trường kiểm thử** | Môi trường Integration QA cô lập cho NotificationEventProcessor, RabbitMqNotificationWorker, EmailDispatcher và LegacyNotificationImporter; NotificationDbContext riêng, RabbitMQ broker/channel giả lập theo dõi ExchangeDeclare/QueueDeclare/BasicAck/BasicNack(requeue) và Dead-Letter Queue `jamesthew.notification.dead.queue`; spy cho NotificationsHub, ContestLiveHub, FCM và SMTP; không kết nối dịch vụ ngoài. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và cấu hình dữ liệu nền/stub: Seed User 2208 (`IsActive=false`) cùng User 2002 VIP còn hạn. 2) Đóng gói payload sự kiện (IntegrationEventEnvelope v1 hoặc legacy JSON) và kích hoạt: RoutingKey=`subscription.expired`, Payload: Định dạng Envelope PascalCase: `UserId=2208, ExpiredAt=2026-12-08T12:00:00Z`. 3) Theo dõi luồng xử lý tại `NotificationEventProcessor` / `RabbitMqNotificationWorker` (hoặc Importer/EmailDispatcher). 4) Truy vấn lại SQL (`Notifications`, `NotificationRecipients`, `ImportMarkers`) và đối chiếu spy: Kiểm tra `Recipients.IsActive`, `Notifications.EventKey` và cô lập với user khác. 5) Xác nhận hành vi ACK/NACK/DLQ và tính lũy đẳng khi phát lại cùng sự kiện; lưu log đã che PII. |
| 7 | **Dữ liệu để kiểm thử** | RoutingKey: `subscription.expired`; Seed: Seed User 2208 (`IsActive=false`) cùng User 2002 VIP còn hạn; Event: Định dạng Envelope PascalCase: `UserId=2208, ExpiredAt=2026-12-08T12:00:00Z`. |
| 8 | **Kết quả mong đợi** | Chỉ User 2208 chuyển `IsActive=false` và nhận 1 thông báo `IsRead=false`; User 2002 VIP còn hạn hoàn toàn không bị ảnh hưởng. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationEventProcessor.ProcessSubscriptionExpiredAsync. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 59. NOT-EVENT-0059 — Event subscription.expired — Kịch bản hết hạn gói #9 (Direct legacy JSON DTO, User 2209) [NOT-EVENT-0059]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 59 |
| 2 | **ID/Mã kiểm thử** | NOT-EVENT-0059 |
| 3 | **Tên kiểm thử** | Event subscription.expired — Kịch bản hết hạn gói #9 (Direct legacy JSON DTO, User 2209) [NOT-EVENT-0059] |
| 4 | **Mô tả kiểm thử** | Xác minh `ProcessSubscriptionExpiredAsync` thu hồi cờ `IsActive` trong projection và thông báo nhắc gia hạn: Kịch bản hết hạn gói #9 (Direct legacy JSON DTO, User 2209). |
| 5 | **Môi trường kiểm thử** | Môi trường Integration QA cô lập cho NotificationEventProcessor, RabbitMqNotificationWorker, EmailDispatcher và LegacyNotificationImporter; NotificationDbContext riêng, RabbitMQ broker/channel giả lập theo dõi ExchangeDeclare/QueueDeclare/BasicAck/BasicNack(requeue) và Dead-Letter Queue `jamesthew.notification.dead.queue`; spy cho NotificationsHub, ContestLiveHub, FCM và SMTP; không kết nối dịch vụ ngoài. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và cấu hình dữ liệu nền/stub: Seed User 2209 (`IsActive=true`) cùng User 2002 VIP còn hạn. 2) Đóng gói payload sự kiện (IntegrationEventEnvelope v1 hoặc legacy JSON) và kích hoạt: RoutingKey=`subscription.expired`, Payload: Định dạng Direct legacy JSON DTO: `UserId=2209, ExpiredAt=2026-12-09T12:00:00Z`. 3) Theo dõi luồng xử lý tại `NotificationEventProcessor` / `RabbitMqNotificationWorker` (hoặc Importer/EmailDispatcher). 4) Truy vấn lại SQL (`Notifications`, `NotificationRecipients`, `ImportMarkers`) và đối chiếu spy: Kiểm tra `Recipients.IsActive`, `Notifications.EventKey` và cô lập với user khác. 5) Xác nhận hành vi ACK/NACK/DLQ và tính lũy đẳng khi phát lại cùng sự kiện; lưu log đã che PII. |
| 7 | **Dữ liệu để kiểm thử** | RoutingKey: `subscription.expired`; Seed: Seed User 2209 (`IsActive=true`) cùng User 2002 VIP còn hạn; Event: Định dạng Direct legacy JSON DTO: `UserId=2209, ExpiredAt=2026-12-09T12:00:00Z`. |
| 8 | **Kết quả mong đợi** | Chỉ User 2209 chuyển `IsActive=false` và nhận 1 thông báo `IsRead=false`; User 2002 VIP còn hạn hoàn toàn không bị ảnh hưởng. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationEventProcessor.ProcessSubscriptionExpiredAsync. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 60. NOT-EVENT-0060 — Event subscription.expired — Kịch bản hết hạn gói #10 (Envelope v1 camelCase, User 2210) [NOT-EVENT-0060]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 60 |
| 2 | **ID/Mã kiểm thử** | NOT-EVENT-0060 |
| 3 | **Tên kiểm thử** | Event subscription.expired — Kịch bản hết hạn gói #10 (Envelope v1 camelCase, User 2210) [NOT-EVENT-0060] |
| 4 | **Mô tả kiểm thử** | Xác minh `ProcessSubscriptionExpiredAsync` thu hồi cờ `IsActive` trong projection và thông báo nhắc gia hạn: Kịch bản hết hạn gói #10 (Envelope v1 camelCase, User 2210). |
| 5 | **Môi trường kiểm thử** | Môi trường Integration QA cô lập cho NotificationEventProcessor, RabbitMqNotificationWorker, EmailDispatcher và LegacyNotificationImporter; NotificationDbContext riêng, RabbitMQ broker/channel giả lập theo dõi ExchangeDeclare/QueueDeclare/BasicAck/BasicNack(requeue) và Dead-Letter Queue `jamesthew.notification.dead.queue`; spy cho NotificationsHub, ContestLiveHub, FCM và SMTP; không kết nối dịch vụ ngoài. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và cấu hình dữ liệu nền/stub: Seed User 2210 (`IsActive=false`) cùng User 2002 VIP còn hạn. 2) Đóng gói payload sự kiện (IntegrationEventEnvelope v1 hoặc legacy JSON) và kích hoạt: RoutingKey=`subscription.expired`, Payload: Định dạng Envelope v1 camelCase: `UserId=2210, ExpiredAt=2026-12-10T12:00:00Z`. 3) Theo dõi luồng xử lý tại `NotificationEventProcessor` / `RabbitMqNotificationWorker` (hoặc Importer/EmailDispatcher). 4) Truy vấn lại SQL (`Notifications`, `NotificationRecipients`, `ImportMarkers`) và đối chiếu spy: Kiểm tra `Recipients.IsActive`, `Notifications.EventKey` và cô lập với user khác. 5) Xác nhận hành vi ACK/NACK/DLQ và tính lũy đẳng khi phát lại cùng sự kiện; lưu log đã che PII. |
| 7 | **Dữ liệu để kiểm thử** | RoutingKey: `subscription.expired`; Seed: Seed User 2210 (`IsActive=false`) cùng User 2002 VIP còn hạn; Event: Định dạng Envelope v1 camelCase: `UserId=2210, ExpiredAt=2026-12-10T12:00:00Z`. |
| 8 | **Kết quả mong đợi** | Chỉ User 2210 chuyển `IsActive=false` và nhận 1 thông báo `IsRead=false`; User 2002 VIP còn hạn hoàn toàn không bị ảnh hưởng. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationEventProcessor.ProcessSubscriptionExpiredAsync. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 61. NOT-EVENT-0061 — Event subscription.expired — Kịch bản hết hạn gói #11 (Envelope PascalCase, User 2211) [NOT-EVENT-0061]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 61 |
| 2 | **ID/Mã kiểm thử** | NOT-EVENT-0061 |
| 3 | **Tên kiểm thử** | Event subscription.expired — Kịch bản hết hạn gói #11 (Envelope PascalCase, User 2211) [NOT-EVENT-0061] |
| 4 | **Mô tả kiểm thử** | Xác minh `ProcessSubscriptionExpiredAsync` thu hồi cờ `IsActive` trong projection và thông báo nhắc gia hạn: Kịch bản hết hạn gói #11 (Envelope PascalCase, User 2211). |
| 5 | **Môi trường kiểm thử** | Môi trường Integration QA cô lập cho NotificationEventProcessor, RabbitMqNotificationWorker, EmailDispatcher và LegacyNotificationImporter; NotificationDbContext riêng, RabbitMQ broker/channel giả lập theo dõi ExchangeDeclare/QueueDeclare/BasicAck/BasicNack(requeue) và Dead-Letter Queue `jamesthew.notification.dead.queue`; spy cho NotificationsHub, ContestLiveHub, FCM và SMTP; không kết nối dịch vụ ngoài. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và cấu hình dữ liệu nền/stub: Seed User 2211 (`IsActive=true`) cùng User 2002 VIP còn hạn. 2) Đóng gói payload sự kiện (IntegrationEventEnvelope v1 hoặc legacy JSON) và kích hoạt: RoutingKey=`subscription.expired`, Payload: Định dạng Envelope PascalCase: `UserId=2211, ExpiredAt=2026-12-11T12:00:00Z`. 3) Theo dõi luồng xử lý tại `NotificationEventProcessor` / `RabbitMqNotificationWorker` (hoặc Importer/EmailDispatcher). 4) Truy vấn lại SQL (`Notifications`, `NotificationRecipients`, `ImportMarkers`) và đối chiếu spy: Kiểm tra `Recipients.IsActive`, `Notifications.EventKey` và cô lập với user khác. 5) Xác nhận hành vi ACK/NACK/DLQ và tính lũy đẳng khi phát lại cùng sự kiện; lưu log đã che PII. |
| 7 | **Dữ liệu để kiểm thử** | RoutingKey: `subscription.expired`; Seed: Seed User 2211 (`IsActive=true`) cùng User 2002 VIP còn hạn; Event: Định dạng Envelope PascalCase: `UserId=2211, ExpiredAt=2026-12-11T12:00:00Z`. |
| 8 | **Kết quả mong đợi** | Chỉ User 2211 chuyển `IsActive=false` và nhận 1 thông báo `IsRead=false`; User 2002 VIP còn hạn hoàn toàn không bị ảnh hưởng. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationEventProcessor.ProcessSubscriptionExpiredAsync. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 62. NOT-EVENT-0062 — Event subscription.expired — Kịch bản hết hạn gói #12 (Direct legacy JSON DTO, User 2212) [NOT-EVENT-0062]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 62 |
| 2 | **ID/Mã kiểm thử** | NOT-EVENT-0062 |
| 3 | **Tên kiểm thử** | Event subscription.expired — Kịch bản hết hạn gói #12 (Direct legacy JSON DTO, User 2212) [NOT-EVENT-0062] |
| 4 | **Mô tả kiểm thử** | Xác minh `ProcessSubscriptionExpiredAsync` thu hồi cờ `IsActive` trong projection và thông báo nhắc gia hạn: Kịch bản hết hạn gói #12 (Direct legacy JSON DTO, User 2212). |
| 5 | **Môi trường kiểm thử** | Môi trường Integration QA cô lập cho NotificationEventProcessor, RabbitMqNotificationWorker, EmailDispatcher và LegacyNotificationImporter; NotificationDbContext riêng, RabbitMQ broker/channel giả lập theo dõi ExchangeDeclare/QueueDeclare/BasicAck/BasicNack(requeue) và Dead-Letter Queue `jamesthew.notification.dead.queue`; spy cho NotificationsHub, ContestLiveHub, FCM và SMTP; không kết nối dịch vụ ngoài. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và cấu hình dữ liệu nền/stub: Seed User 2212 (`IsActive=false`) cùng User 2002 VIP còn hạn. 2) Đóng gói payload sự kiện (IntegrationEventEnvelope v1 hoặc legacy JSON) và kích hoạt: RoutingKey=`subscription.expired`, Payload: Định dạng Direct legacy JSON DTO: `UserId=2212, ExpiredAt=2026-12-12T12:00:00Z`. 3) Theo dõi luồng xử lý tại `NotificationEventProcessor` / `RabbitMqNotificationWorker` (hoặc Importer/EmailDispatcher). 4) Truy vấn lại SQL (`Notifications`, `NotificationRecipients`, `ImportMarkers`) và đối chiếu spy: Kiểm tra `Recipients.IsActive`, `Notifications.EventKey` và cô lập với user khác. 5) Xác nhận hành vi ACK/NACK/DLQ và tính lũy đẳng khi phát lại cùng sự kiện; lưu log đã che PII. |
| 7 | **Dữ liệu để kiểm thử** | RoutingKey: `subscription.expired`; Seed: Seed User 2212 (`IsActive=false`) cùng User 2002 VIP còn hạn; Event: Định dạng Direct legacy JSON DTO: `UserId=2212, ExpiredAt=2026-12-12T12:00:00Z`. |
| 8 | **Kết quả mong đợi** | Chỉ User 2212 chuyển `IsActive=false` và nhận 1 thông báo `IsRead=false`; User 2002 VIP còn hạn hoàn toàn không bị ảnh hưởng. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationEventProcessor.ProcessSubscriptionExpiredAsync. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 63. NOT-EVENT-0063 — Event subscription.expired — Kịch bản hết hạn gói #13 (Envelope v1 camelCase, User 2213) [NOT-EVENT-0063]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 63 |
| 2 | **ID/Mã kiểm thử** | NOT-EVENT-0063 |
| 3 | **Tên kiểm thử** | Event subscription.expired — Kịch bản hết hạn gói #13 (Envelope v1 camelCase, User 2213) [NOT-EVENT-0063] |
| 4 | **Mô tả kiểm thử** | Xác minh `ProcessSubscriptionExpiredAsync` thu hồi cờ `IsActive` trong projection và thông báo nhắc gia hạn: Kịch bản hết hạn gói #13 (Envelope v1 camelCase, User 2213). |
| 5 | **Môi trường kiểm thử** | Môi trường Integration QA cô lập cho NotificationEventProcessor, RabbitMqNotificationWorker, EmailDispatcher và LegacyNotificationImporter; NotificationDbContext riêng, RabbitMQ broker/channel giả lập theo dõi ExchangeDeclare/QueueDeclare/BasicAck/BasicNack(requeue) và Dead-Letter Queue `jamesthew.notification.dead.queue`; spy cho NotificationsHub, ContestLiveHub, FCM và SMTP; không kết nối dịch vụ ngoài. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và cấu hình dữ liệu nền/stub: Seed User 2213 (`IsActive=true`) cùng User 2002 VIP còn hạn. 2) Đóng gói payload sự kiện (IntegrationEventEnvelope v1 hoặc legacy JSON) và kích hoạt: RoutingKey=`subscription.expired`, Payload: Định dạng Envelope v1 camelCase: `UserId=2213, ExpiredAt=2026-12-13T12:00:00Z`. 3) Theo dõi luồng xử lý tại `NotificationEventProcessor` / `RabbitMqNotificationWorker` (hoặc Importer/EmailDispatcher). 4) Truy vấn lại SQL (`Notifications`, `NotificationRecipients`, `ImportMarkers`) và đối chiếu spy: Kiểm tra `Recipients.IsActive`, `Notifications.EventKey` và cô lập với user khác. 5) Xác nhận hành vi ACK/NACK/DLQ và tính lũy đẳng khi phát lại cùng sự kiện; lưu log đã che PII. |
| 7 | **Dữ liệu để kiểm thử** | RoutingKey: `subscription.expired`; Seed: Seed User 2213 (`IsActive=true`) cùng User 2002 VIP còn hạn; Event: Định dạng Envelope v1 camelCase: `UserId=2213, ExpiredAt=2026-12-13T12:00:00Z`. |
| 8 | **Kết quả mong đợi** | Chỉ User 2213 chuyển `IsActive=false` và nhận 1 thông báo `IsRead=false`; User 2002 VIP còn hạn hoàn toàn không bị ảnh hưởng. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationEventProcessor.ProcessSubscriptionExpiredAsync. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 64. NOT-EVENT-0064 — Event subscription.expired — Kịch bản hết hạn gói #14 (Envelope PascalCase, User 2214) [NOT-EVENT-0064]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 64 |
| 2 | **ID/Mã kiểm thử** | NOT-EVENT-0064 |
| 3 | **Tên kiểm thử** | Event subscription.expired — Kịch bản hết hạn gói #14 (Envelope PascalCase, User 2214) [NOT-EVENT-0064] |
| 4 | **Mô tả kiểm thử** | Xác minh `ProcessSubscriptionExpiredAsync` thu hồi cờ `IsActive` trong projection và thông báo nhắc gia hạn: Kịch bản hết hạn gói #14 (Envelope PascalCase, User 2214). |
| 5 | **Môi trường kiểm thử** | Môi trường Integration QA cô lập cho NotificationEventProcessor, RabbitMqNotificationWorker, EmailDispatcher và LegacyNotificationImporter; NotificationDbContext riêng, RabbitMQ broker/channel giả lập theo dõi ExchangeDeclare/QueueDeclare/BasicAck/BasicNack(requeue) và Dead-Letter Queue `jamesthew.notification.dead.queue`; spy cho NotificationsHub, ContestLiveHub, FCM và SMTP; không kết nối dịch vụ ngoài. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và cấu hình dữ liệu nền/stub: Seed User 2214 (`IsActive=false`) cùng User 2002 VIP còn hạn. 2) Đóng gói payload sự kiện (IntegrationEventEnvelope v1 hoặc legacy JSON) và kích hoạt: RoutingKey=`subscription.expired`, Payload: Định dạng Envelope PascalCase: `UserId=2214, ExpiredAt=2026-12-14T12:00:00Z`. 3) Theo dõi luồng xử lý tại `NotificationEventProcessor` / `RabbitMqNotificationWorker` (hoặc Importer/EmailDispatcher). 4) Truy vấn lại SQL (`Notifications`, `NotificationRecipients`, `ImportMarkers`) và đối chiếu spy: Kiểm tra `Recipients.IsActive`, `Notifications.EventKey` và cô lập với user khác. 5) Xác nhận hành vi ACK/NACK/DLQ và tính lũy đẳng khi phát lại cùng sự kiện; lưu log đã che PII. |
| 7 | **Dữ liệu để kiểm thử** | RoutingKey: `subscription.expired`; Seed: Seed User 2214 (`IsActive=false`) cùng User 2002 VIP còn hạn; Event: Định dạng Envelope PascalCase: `UserId=2214, ExpiredAt=2026-12-14T12:00:00Z`. |
| 8 | **Kết quả mong đợi** | Chỉ User 2214 chuyển `IsActive=false` và nhận 1 thông báo `IsRead=false`; User 2002 VIP còn hạn hoàn toàn không bị ảnh hưởng. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationEventProcessor.ProcessSubscriptionExpiredAsync. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 65. NOT-EVENT-0065 — Event subscription.expired — Kịch bản hết hạn gói #15 (Direct legacy JSON DTO, User 2215) [NOT-EVENT-0065]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 65 |
| 2 | **ID/Mã kiểm thử** | NOT-EVENT-0065 |
| 3 | **Tên kiểm thử** | Event subscription.expired — Kịch bản hết hạn gói #15 (Direct legacy JSON DTO, User 2215) [NOT-EVENT-0065] |
| 4 | **Mô tả kiểm thử** | Xác minh `ProcessSubscriptionExpiredAsync` thu hồi cờ `IsActive` trong projection và thông báo nhắc gia hạn: Kịch bản hết hạn gói #15 (Direct legacy JSON DTO, User 2215). |
| 5 | **Môi trường kiểm thử** | Môi trường Integration QA cô lập cho NotificationEventProcessor, RabbitMqNotificationWorker, EmailDispatcher và LegacyNotificationImporter; NotificationDbContext riêng, RabbitMQ broker/channel giả lập theo dõi ExchangeDeclare/QueueDeclare/BasicAck/BasicNack(requeue) và Dead-Letter Queue `jamesthew.notification.dead.queue`; spy cho NotificationsHub, ContestLiveHub, FCM và SMTP; không kết nối dịch vụ ngoài. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và cấu hình dữ liệu nền/stub: Seed User 2215 (`IsActive=true`) cùng User 2002 VIP còn hạn. 2) Đóng gói payload sự kiện (IntegrationEventEnvelope v1 hoặc legacy JSON) và kích hoạt: RoutingKey=`subscription.expired`, Payload: Định dạng Direct legacy JSON DTO: `UserId=2215, ExpiredAt=2026-12-15T12:00:00Z`. 3) Theo dõi luồng xử lý tại `NotificationEventProcessor` / `RabbitMqNotificationWorker` (hoặc Importer/EmailDispatcher). 4) Truy vấn lại SQL (`Notifications`, `NotificationRecipients`, `ImportMarkers`) và đối chiếu spy: Kiểm tra `Recipients.IsActive`, `Notifications.EventKey` và cô lập với user khác. 5) Xác nhận hành vi ACK/NACK/DLQ và tính lũy đẳng khi phát lại cùng sự kiện; lưu log đã che PII. |
| 7 | **Dữ liệu để kiểm thử** | RoutingKey: `subscription.expired`; Seed: Seed User 2215 (`IsActive=true`) cùng User 2002 VIP còn hạn; Event: Định dạng Direct legacy JSON DTO: `UserId=2215, ExpiredAt=2026-12-15T12:00:00Z`. |
| 8 | **Kết quả mong đợi** | Chỉ User 2215 chuyển `IsActive=false` và nhận 1 thông báo `IsRead=false`; User 2002 VIP còn hạn hoàn toàn không bị ảnh hưởng. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationEventProcessor.ProcessSubscriptionExpiredAsync. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 66. NOT-EVENT-0066 — Event subscription.expired — Kịch bản hết hạn gói #16 (Envelope v1 camelCase, User 2216) [NOT-EVENT-0066]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 66 |
| 2 | **ID/Mã kiểm thử** | NOT-EVENT-0066 |
| 3 | **Tên kiểm thử** | Event subscription.expired — Kịch bản hết hạn gói #16 (Envelope v1 camelCase, User 2216) [NOT-EVENT-0066] |
| 4 | **Mô tả kiểm thử** | Xác minh `ProcessSubscriptionExpiredAsync` thu hồi cờ `IsActive` trong projection và thông báo nhắc gia hạn: Kịch bản hết hạn gói #16 (Envelope v1 camelCase, User 2216). |
| 5 | **Môi trường kiểm thử** | Môi trường Integration QA cô lập cho NotificationEventProcessor, RabbitMqNotificationWorker, EmailDispatcher và LegacyNotificationImporter; NotificationDbContext riêng, RabbitMQ broker/channel giả lập theo dõi ExchangeDeclare/QueueDeclare/BasicAck/BasicNack(requeue) và Dead-Letter Queue `jamesthew.notification.dead.queue`; spy cho NotificationsHub, ContestLiveHub, FCM và SMTP; không kết nối dịch vụ ngoài. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và cấu hình dữ liệu nền/stub: Seed User 2216 (`IsActive=false`) cùng User 2002 VIP còn hạn. 2) Đóng gói payload sự kiện (IntegrationEventEnvelope v1 hoặc legacy JSON) và kích hoạt: RoutingKey=`subscription.expired`, Payload: Định dạng Envelope v1 camelCase: `UserId=2216, ExpiredAt=2026-12-16T12:00:00Z`. 3) Theo dõi luồng xử lý tại `NotificationEventProcessor` / `RabbitMqNotificationWorker` (hoặc Importer/EmailDispatcher). 4) Truy vấn lại SQL (`Notifications`, `NotificationRecipients`, `ImportMarkers`) và đối chiếu spy: Kiểm tra `Recipients.IsActive`, `Notifications.EventKey` và cô lập với user khác. 5) Xác nhận hành vi ACK/NACK/DLQ và tính lũy đẳng khi phát lại cùng sự kiện; lưu log đã che PII. |
| 7 | **Dữ liệu để kiểm thử** | RoutingKey: `subscription.expired`; Seed: Seed User 2216 (`IsActive=false`) cùng User 2002 VIP còn hạn; Event: Định dạng Envelope v1 camelCase: `UserId=2216, ExpiredAt=2026-12-16T12:00:00Z`. |
| 8 | **Kết quả mong đợi** | Chỉ User 2216 chuyển `IsActive=false` và nhận 1 thông báo `IsRead=false`; User 2002 VIP còn hạn hoàn toàn không bị ảnh hưởng. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationEventProcessor.ProcessSubscriptionExpiredAsync. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 67. NOT-EVENT-0067 — Event subscription.expired — Kịch bản hết hạn gói #17 (Envelope PascalCase, User 2217) [NOT-EVENT-0067]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 67 |
| 2 | **ID/Mã kiểm thử** | NOT-EVENT-0067 |
| 3 | **Tên kiểm thử** | Event subscription.expired — Kịch bản hết hạn gói #17 (Envelope PascalCase, User 2217) [NOT-EVENT-0067] |
| 4 | **Mô tả kiểm thử** | Xác minh `ProcessSubscriptionExpiredAsync` thu hồi cờ `IsActive` trong projection và thông báo nhắc gia hạn: Kịch bản hết hạn gói #17 (Envelope PascalCase, User 2217). |
| 5 | **Môi trường kiểm thử** | Môi trường Integration QA cô lập cho NotificationEventProcessor, RabbitMqNotificationWorker, EmailDispatcher và LegacyNotificationImporter; NotificationDbContext riêng, RabbitMQ broker/channel giả lập theo dõi ExchangeDeclare/QueueDeclare/BasicAck/BasicNack(requeue) và Dead-Letter Queue `jamesthew.notification.dead.queue`; spy cho NotificationsHub, ContestLiveHub, FCM và SMTP; không kết nối dịch vụ ngoài. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và cấu hình dữ liệu nền/stub: Seed User 2217 (`IsActive=true`) cùng User 2002 VIP còn hạn. 2) Đóng gói payload sự kiện (IntegrationEventEnvelope v1 hoặc legacy JSON) và kích hoạt: RoutingKey=`subscription.expired`, Payload: Định dạng Envelope PascalCase: `UserId=2217, ExpiredAt=2026-12-17T12:00:00Z`. 3) Theo dõi luồng xử lý tại `NotificationEventProcessor` / `RabbitMqNotificationWorker` (hoặc Importer/EmailDispatcher). 4) Truy vấn lại SQL (`Notifications`, `NotificationRecipients`, `ImportMarkers`) và đối chiếu spy: Kiểm tra `Recipients.IsActive`, `Notifications.EventKey` và cô lập với user khác. 5) Xác nhận hành vi ACK/NACK/DLQ và tính lũy đẳng khi phát lại cùng sự kiện; lưu log đã che PII. |
| 7 | **Dữ liệu để kiểm thử** | RoutingKey: `subscription.expired`; Seed: Seed User 2217 (`IsActive=true`) cùng User 2002 VIP còn hạn; Event: Định dạng Envelope PascalCase: `UserId=2217, ExpiredAt=2026-12-17T12:00:00Z`. |
| 8 | **Kết quả mong đợi** | Chỉ User 2217 chuyển `IsActive=false` và nhận 1 thông báo `IsRead=false`; User 2002 VIP còn hạn hoàn toàn không bị ảnh hưởng. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationEventProcessor.ProcessSubscriptionExpiredAsync. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 68. NOT-EVENT-0068 — Event subscription.expired — Kịch bản hết hạn gói #18 (Direct legacy JSON DTO, User 2218) [NOT-EVENT-0068]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 68 |
| 2 | **ID/Mã kiểm thử** | NOT-EVENT-0068 |
| 3 | **Tên kiểm thử** | Event subscription.expired — Kịch bản hết hạn gói #18 (Direct legacy JSON DTO, User 2218) [NOT-EVENT-0068] |
| 4 | **Mô tả kiểm thử** | Xác minh `ProcessSubscriptionExpiredAsync` thu hồi cờ `IsActive` trong projection và thông báo nhắc gia hạn: Kịch bản hết hạn gói #18 (Direct legacy JSON DTO, User 2218). |
| 5 | **Môi trường kiểm thử** | Môi trường Integration QA cô lập cho NotificationEventProcessor, RabbitMqNotificationWorker, EmailDispatcher và LegacyNotificationImporter; NotificationDbContext riêng, RabbitMQ broker/channel giả lập theo dõi ExchangeDeclare/QueueDeclare/BasicAck/BasicNack(requeue) và Dead-Letter Queue `jamesthew.notification.dead.queue`; spy cho NotificationsHub, ContestLiveHub, FCM và SMTP; không kết nối dịch vụ ngoài. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và cấu hình dữ liệu nền/stub: Seed User 2218 (`IsActive=false`) cùng User 2002 VIP còn hạn. 2) Đóng gói payload sự kiện (IntegrationEventEnvelope v1 hoặc legacy JSON) và kích hoạt: RoutingKey=`subscription.expired`, Payload: Định dạng Direct legacy JSON DTO: `UserId=2218, ExpiredAt=2026-12-18T12:00:00Z`. 3) Theo dõi luồng xử lý tại `NotificationEventProcessor` / `RabbitMqNotificationWorker` (hoặc Importer/EmailDispatcher). 4) Truy vấn lại SQL (`Notifications`, `NotificationRecipients`, `ImportMarkers`) và đối chiếu spy: Kiểm tra `Recipients.IsActive`, `Notifications.EventKey` và cô lập với user khác. 5) Xác nhận hành vi ACK/NACK/DLQ và tính lũy đẳng khi phát lại cùng sự kiện; lưu log đã che PII. |
| 7 | **Dữ liệu để kiểm thử** | RoutingKey: `subscription.expired`; Seed: Seed User 2218 (`IsActive=false`) cùng User 2002 VIP còn hạn; Event: Định dạng Direct legacy JSON DTO: `UserId=2218, ExpiredAt=2026-12-18T12:00:00Z`. |
| 8 | **Kết quả mong đợi** | Chỉ User 2218 chuyển `IsActive=false` và nhận 1 thông báo `IsRead=false`; User 2002 VIP còn hạn hoàn toàn không bị ảnh hưởng. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationEventProcessor.ProcessSubscriptionExpiredAsync. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 69. NOT-EVENT-0069 — Event subscription.expired — Kịch bản hết hạn gói #19 (Envelope v1 camelCase, User 2219) [NOT-EVENT-0069]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 69 |
| 2 | **ID/Mã kiểm thử** | NOT-EVENT-0069 |
| 3 | **Tên kiểm thử** | Event subscription.expired — Kịch bản hết hạn gói #19 (Envelope v1 camelCase, User 2219) [NOT-EVENT-0069] |
| 4 | **Mô tả kiểm thử** | Xác minh `ProcessSubscriptionExpiredAsync` thu hồi cờ `IsActive` trong projection và thông báo nhắc gia hạn: Kịch bản hết hạn gói #19 (Envelope v1 camelCase, User 2219). |
| 5 | **Môi trường kiểm thử** | Môi trường Integration QA cô lập cho NotificationEventProcessor, RabbitMqNotificationWorker, EmailDispatcher và LegacyNotificationImporter; NotificationDbContext riêng, RabbitMQ broker/channel giả lập theo dõi ExchangeDeclare/QueueDeclare/BasicAck/BasicNack(requeue) và Dead-Letter Queue `jamesthew.notification.dead.queue`; spy cho NotificationsHub, ContestLiveHub, FCM và SMTP; không kết nối dịch vụ ngoài. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và cấu hình dữ liệu nền/stub: Seed User 2219 (`IsActive=true`) cùng User 2002 VIP còn hạn. 2) Đóng gói payload sự kiện (IntegrationEventEnvelope v1 hoặc legacy JSON) và kích hoạt: RoutingKey=`subscription.expired`, Payload: Định dạng Envelope v1 camelCase: `UserId=2219, ExpiredAt=2026-12-19T12:00:00Z`. 3) Theo dõi luồng xử lý tại `NotificationEventProcessor` / `RabbitMqNotificationWorker` (hoặc Importer/EmailDispatcher). 4) Truy vấn lại SQL (`Notifications`, `NotificationRecipients`, `ImportMarkers`) và đối chiếu spy: Kiểm tra `Recipients.IsActive`, `Notifications.EventKey` và cô lập với user khác. 5) Xác nhận hành vi ACK/NACK/DLQ và tính lũy đẳng khi phát lại cùng sự kiện; lưu log đã che PII. |
| 7 | **Dữ liệu để kiểm thử** | RoutingKey: `subscription.expired`; Seed: Seed User 2219 (`IsActive=true`) cùng User 2002 VIP còn hạn; Event: Định dạng Envelope v1 camelCase: `UserId=2219, ExpiredAt=2026-12-19T12:00:00Z`. |
| 8 | **Kết quả mong đợi** | Chỉ User 2219 chuyển `IsActive=false` và nhận 1 thông báo `IsRead=false`; User 2002 VIP còn hạn hoàn toàn không bị ảnh hưởng. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationEventProcessor.ProcessSubscriptionExpiredAsync. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 70. NOT-EVENT-0070 — Event subscription.expired — Kịch bản hết hạn gói #20 (Envelope PascalCase, User 2220) [NOT-EVENT-0070]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 70 |
| 2 | **ID/Mã kiểm thử** | NOT-EVENT-0070 |
| 3 | **Tên kiểm thử** | Event subscription.expired — Kịch bản hết hạn gói #20 (Envelope PascalCase, User 2220) [NOT-EVENT-0070] |
| 4 | **Mô tả kiểm thử** | Xác minh `ProcessSubscriptionExpiredAsync` thu hồi cờ `IsActive` trong projection và thông báo nhắc gia hạn: Kịch bản hết hạn gói #20 (Envelope PascalCase, User 2220). |
| 5 | **Môi trường kiểm thử** | Môi trường Integration QA cô lập cho NotificationEventProcessor, RabbitMqNotificationWorker, EmailDispatcher và LegacyNotificationImporter; NotificationDbContext riêng, RabbitMQ broker/channel giả lập theo dõi ExchangeDeclare/QueueDeclare/BasicAck/BasicNack(requeue) và Dead-Letter Queue `jamesthew.notification.dead.queue`; spy cho NotificationsHub, ContestLiveHub, FCM và SMTP; không kết nối dịch vụ ngoài. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và cấu hình dữ liệu nền/stub: Seed User 2220 (`IsActive=false`) cùng User 2002 VIP còn hạn. 2) Đóng gói payload sự kiện (IntegrationEventEnvelope v1 hoặc legacy JSON) và kích hoạt: RoutingKey=`subscription.expired`, Payload: Định dạng Envelope PascalCase: `UserId=2220, ExpiredAt=2026-12-20T12:00:00Z`. 3) Theo dõi luồng xử lý tại `NotificationEventProcessor` / `RabbitMqNotificationWorker` (hoặc Importer/EmailDispatcher). 4) Truy vấn lại SQL (`Notifications`, `NotificationRecipients`, `ImportMarkers`) và đối chiếu spy: Kiểm tra `Recipients.IsActive`, `Notifications.EventKey` và cô lập với user khác. 5) Xác nhận hành vi ACK/NACK/DLQ và tính lũy đẳng khi phát lại cùng sự kiện; lưu log đã che PII. |
| 7 | **Dữ liệu để kiểm thử** | RoutingKey: `subscription.expired`; Seed: Seed User 2220 (`IsActive=false`) cùng User 2002 VIP còn hạn; Event: Định dạng Envelope PascalCase: `UserId=2220, ExpiredAt=2026-12-20T12:00:00Z`. |
| 8 | **Kết quả mong đợi** | Chỉ User 2220 chuyển `IsActive=false` và nhận 1 thông báo `IsRead=false`; User 2002 VIP còn hạn hoàn toàn không bị ảnh hưởng. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationEventProcessor.ProcessSubscriptionExpiredAsync. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 71. NOT-EVENT-0071 — Event contest.created — Cuộc thi loại RECIPE gửi thông báo 'new recipe contest' tới tất cả VIP còn hạn [NOT-EVENT-0071]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 71 |
| 2 | **ID/Mã kiểm thử** | NOT-EVENT-0071 |
| 3 | **Tên kiểm thử** | Event contest.created — Cuộc thi loại RECIPE gửi thông báo 'new recipe contest' tới tất cả VIP còn hạn [NOT-EVENT-0071] |
| 4 | **Mô tả kiểm thử** | Kiểm tra `ProcessContestCreatedAsync` thông báo cuộc thi mới độc quyền cho hội viên VIP còn hạn: Cuộc thi loại RECIPE gửi thông báo 'new recipe contest' tới tất cả VIP còn hạn. |
| 5 | **Môi trường kiểm thử** | Môi trường Integration QA cô lập cho NotificationEventProcessor, RabbitMqNotificationWorker, EmailDispatcher và LegacyNotificationImporter; NotificationDbContext riêng, RabbitMQ broker/channel giả lập theo dõi ExchangeDeclare/QueueDeclare/BasicAck/BasicNack(requeue) và Dead-Letter Queue `jamesthew.notification.dead.queue`; spy cho NotificationsHub, ContestLiveHub, FCM và SMTP; không kết nối dịch vụ ngoài. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và cấu hình dữ liệu nền/stub: Seed 3 VIP active (User 1, 2, 3), 1 FREE (User 4), 1 Expired (User 5). 2) Đóng gói payload sự kiện (IntegrationEventEnvelope v1 hoặc legacy JSON) và kích hoạt: RoutingKey=`contest.created`, Payload: ContestId=3001, Title='Risotto Showdown', ContestType='RECIPE', CreatedBy=9001, CreatorName='Chef James', EndDate=2027-01-15. 3) Theo dõi luồng xử lý tại `NotificationEventProcessor` / `RabbitMqNotificationWorker` (hoặc Importer/EmailDispatcher). 4) Truy vấn lại SQL (`Notifications`, `NotificationRecipients`, `ImportMarkers`) và đối chiếu spy: Đối chiếu tập người nhận VIP, nội dung nhãn loại cuộc thi, `TargetUrl` và `EventKey`. 5) Xác nhận hành vi ACK/NACK/DLQ và tính lũy đẳng khi phát lại cùng sự kiện; lưu log đã che PII. |
| 7 | **Dữ liệu để kiểm thử** | RoutingKey: `contest.created`; Seed: Seed 3 VIP active (User 1, 2, 3), 1 FREE (User 4), 1 Expired (User 5); Event: ContestId=3001, Title='Risotto Showdown', ContestType='RECIPE', CreatedBy=9001, CreatorName='Chef James', EndDate=2027-01-15. |
| 8 | **Kết quả mong đợi** | Chỉ tạo đúng 3 thông báo cho User 1, 2, 3 với `Title='New contest: Risotto Showdown'`, nội dung chứa `'launched a new recipe contest!'`, `TargetUrl='/contests/3001'`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationEventProcessor.ProcessContestCreatedAsync/GetActivePaidSubscriberIdsAsync. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 72. NOT-EVENT-0072 — Event contest.created — Cuộc thi loại TIP (in hoa) hiển thị nhãn 'cooking tip contest' [NOT-EVENT-0072]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 72 |
| 2 | **ID/Mã kiểm thử** | NOT-EVENT-0072 |
| 3 | **Tên kiểm thử** | Event contest.created — Cuộc thi loại TIP (in hoa) hiển thị nhãn 'cooking tip contest' [NOT-EVENT-0072] |
| 4 | **Mô tả kiểm thử** | Kiểm tra `ProcessContestCreatedAsync` thông báo cuộc thi mới độc quyền cho hội viên VIP còn hạn: Cuộc thi loại TIP (in hoa) hiển thị nhãn 'cooking tip contest'. |
| 5 | **Môi trường kiểm thử** | Môi trường Integration QA cô lập cho NotificationEventProcessor, RabbitMqNotificationWorker, EmailDispatcher và LegacyNotificationImporter; NotificationDbContext riêng, RabbitMQ broker/channel giả lập theo dõi ExchangeDeclare/QueueDeclare/BasicAck/BasicNack(requeue) và Dead-Letter Queue `jamesthew.notification.dead.queue`; spy cho NotificationsHub, ContestLiveHub, FCM và SMTP; không kết nối dịch vụ ngoài. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và cấu hình dữ liệu nền/stub: Seed 2 VIP active. 2) Đóng gói payload sự kiện (IntegrationEventEnvelope v1 hoặc legacy JSON) và kích hoạt: RoutingKey=`contest.created`, Payload: ContestId=3002, Title='Knife Skills', ContestType='TIP', CreatedBy=9001. 3) Theo dõi luồng xử lý tại `NotificationEventProcessor` / `RabbitMqNotificationWorker` (hoặc Importer/EmailDispatcher). 4) Truy vấn lại SQL (`Notifications`, `NotificationRecipients`, `ImportMarkers`) và đối chiếu spy: Đối chiếu tập người nhận VIP, nội dung nhãn loại cuộc thi, `TargetUrl` và `EventKey`. 5) Xác nhận hành vi ACK/NACK/DLQ và tính lũy đẳng khi phát lại cùng sự kiện; lưu log đã che PII. |
| 7 | **Dữ liệu để kiểm thử** | RoutingKey: `contest.created`; Seed: Seed 2 VIP active; Event: ContestId=3002, Title='Knife Skills', ContestType='TIP', CreatedBy=9001. |
| 8 | **Kết quả mong đợi** | Nội dung thông báo chứa `'launched a new cooking tip contest!'` và định dạng ngày hạn chót `MMM dd, yyyy`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationEventProcessor.ProcessContestCreatedAsync/GetActivePaidSubscriberIdsAsync. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 73. NOT-EVENT-0073 — Event contest.created — Cuộc thi loại 'tip' (chữ thường) vẫn nhận diện không phân biệt hoa thường thành 'cooking tip' [NOT-EVENT-0073]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 73 |
| 2 | **ID/Mã kiểm thử** | NOT-EVENT-0073 |
| 3 | **Tên kiểm thử** | Event contest.created — Cuộc thi loại 'tip' (chữ thường) vẫn nhận diện không phân biệt hoa thường thành 'cooking tip' [NOT-EVENT-0073] |
| 4 | **Mô tả kiểm thử** | Kiểm tra `ProcessContestCreatedAsync` thông báo cuộc thi mới độc quyền cho hội viên VIP còn hạn: Cuộc thi loại 'tip' (chữ thường) vẫn nhận diện không phân biệt hoa thường thành 'cooking tip'. |
| 5 | **Môi trường kiểm thử** | Môi trường Integration QA cô lập cho NotificationEventProcessor, RabbitMqNotificationWorker, EmailDispatcher và LegacyNotificationImporter; NotificationDbContext riêng, RabbitMQ broker/channel giả lập theo dõi ExchangeDeclare/QueueDeclare/BasicAck/BasicNack(requeue) và Dead-Letter Queue `jamesthew.notification.dead.queue`; spy cho NotificationsHub, ContestLiveHub, FCM và SMTP; không kết nối dịch vụ ngoài. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và cấu hình dữ liệu nền/stub: Seed 1 VIP active. 2) Đóng gói payload sự kiện (IntegrationEventEnvelope v1 hoặc legacy JSON) và kích hoạt: RoutingKey=`contest.created`, Payload: ContestId=3003, ContestType='tip'. 3) Theo dõi luồng xử lý tại `NotificationEventProcessor` / `RabbitMqNotificationWorker` (hoặc Importer/EmailDispatcher). 4) Truy vấn lại SQL (`Notifications`, `NotificationRecipients`, `ImportMarkers`) và đối chiếu spy: Đối chiếu tập người nhận VIP, nội dung nhãn loại cuộc thi, `TargetUrl` và `EventKey`. 5) Xác nhận hành vi ACK/NACK/DLQ và tính lũy đẳng khi phát lại cùng sự kiện; lưu log đã che PII. |
| 7 | **Dữ liệu để kiểm thử** | RoutingKey: `contest.created`; Seed: Seed 1 VIP active; Event: ContestId=3003, ContestType='tip'. |
| 8 | **Kết quả mong đợi** | `Equals("TIP", OrdinalIgnoreCase)` trả `true` -> hiển thị `'cooking tip'`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationEventProcessor.ProcessContestCreatedAsync/GetActivePaidSubscriberIdsAsync. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 74. NOT-EVENT-0074 — Event contest.created — Cuộc thi loại khác 'TIP' (ví dụ 'MASTERCLASS' / rỗng) fallback an toàn về nhãn 'recipe' [NOT-EVENT-0074]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 74 |
| 2 | **ID/Mã kiểm thử** | NOT-EVENT-0074 |
| 3 | **Tên kiểm thử** | Event contest.created — Cuộc thi loại khác 'TIP' (ví dụ 'MASTERCLASS' / rỗng) fallback an toàn về nhãn 'recipe' [NOT-EVENT-0074] |
| 4 | **Mô tả kiểm thử** | Kiểm tra `ProcessContestCreatedAsync` thông báo cuộc thi mới độc quyền cho hội viên VIP còn hạn: Cuộc thi loại khác 'TIP' (ví dụ 'MASTERCLASS' / rỗng) fallback an toàn về nhãn 'recipe'. |
| 5 | **Môi trường kiểm thử** | Môi trường Integration QA cô lập cho NotificationEventProcessor, RabbitMqNotificationWorker, EmailDispatcher và LegacyNotificationImporter; NotificationDbContext riêng, RabbitMQ broker/channel giả lập theo dõi ExchangeDeclare/QueueDeclare/BasicAck/BasicNack(requeue) và Dead-Letter Queue `jamesthew.notification.dead.queue`; spy cho NotificationsHub, ContestLiveHub, FCM và SMTP; không kết nối dịch vụ ngoài. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và cấu hình dữ liệu nền/stub: Seed 1 VIP active. 2) Đóng gói payload sự kiện (IntegrationEventEnvelope v1 hoặc legacy JSON) và kích hoạt: RoutingKey=`contest.created`, Payload: ContestId=3004, ContestType='MASTERCLASS'. 3) Theo dõi luồng xử lý tại `NotificationEventProcessor` / `RabbitMqNotificationWorker` (hoặc Importer/EmailDispatcher). 4) Truy vấn lại SQL (`Notifications`, `NotificationRecipients`, `ImportMarkers`) và đối chiếu spy: Đối chiếu tập người nhận VIP, nội dung nhãn loại cuộc thi, `TargetUrl` và `EventKey`. 5) Xác nhận hành vi ACK/NACK/DLQ và tính lũy đẳng khi phát lại cùng sự kiện; lưu log đã che PII. |
| 7 | **Dữ liệu để kiểm thử** | RoutingKey: `contest.created`; Seed: Seed 1 VIP active; Event: ContestId=3004, ContestType='MASTERCLASS'. |
| 8 | **Kết quả mong đợi** | Hiển thị `'new recipe contest'` không lỗi. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationEventProcessor.ProcessContestCreatedAsync/GetActivePaidSubscriberIdsAsync. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 75. NOT-EVENT-0075 — Event contest.created — Loại trừ chính người tạo cuộc thi (`CreatedBy`) nếu người tạo cũng nằm trong danh sách VIP active [NOT-EVENT-0075]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 75 |
| 2 | **ID/Mã kiểm thử** | NOT-EVENT-0075 |
| 3 | **Tên kiểm thử** | Event contest.created — Loại trừ chính người tạo cuộc thi (`CreatedBy`) nếu người tạo cũng nằm trong danh sách VIP active [NOT-EVENT-0075] |
| 4 | **Mô tả kiểm thử** | Kiểm tra `ProcessContestCreatedAsync` thông báo cuộc thi mới độc quyền cho hội viên VIP còn hạn: Loại trừ chính người tạo cuộc thi (`CreatedBy`) nếu người tạo cũng nằm trong danh sách VIP active. |
| 5 | **Môi trường kiểm thử** | Môi trường Integration QA cô lập cho NotificationEventProcessor, RabbitMqNotificationWorker, EmailDispatcher và LegacyNotificationImporter; NotificationDbContext riêng, RabbitMQ broker/channel giả lập theo dõi ExchangeDeclare/QueueDeclare/BasicAck/BasicNack(requeue) và Dead-Letter Queue `jamesthew.notification.dead.queue`; spy cho NotificationsHub, ContestLiveHub, FCM và SMTP; không kết nối dịch vụ ngoài. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và cấu hình dữ liệu nền/stub: Seed User 1 (VIP active) và User 2 (VIP active). 2) Đóng gói payload sự kiện (IntegrationEventEnvelope v1 hoặc legacy JSON) và kích hoạt: RoutingKey=`contest.created`, Payload: ContestId=3005, CreatedBy=1. 3) Theo dõi luồng xử lý tại `NotificationEventProcessor` / `RabbitMqNotificationWorker` (hoặc Importer/EmailDispatcher). 4) Truy vấn lại SQL (`Notifications`, `NotificationRecipients`, `ImportMarkers`) và đối chiếu spy: Đối chiếu tập người nhận VIP, nội dung nhãn loại cuộc thi, `TargetUrl` và `EventKey`. 5) Xác nhận hành vi ACK/NACK/DLQ và tính lũy đẳng khi phát lại cùng sự kiện; lưu log đã che PII. |
| 7 | **Dữ liệu để kiểm thử** | RoutingKey: `contest.created`; Seed: Seed User 1 (VIP active) và User 2 (VIP active); Event: ContestId=3005, CreatedBy=1. |
| 8 | **Kết quả mong đợi** | Tham số `excludeUserId: message.CreatedBy` loại User 1; chỉ User 2 nhận thông báo (`Count == 1`). |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationEventProcessor.ProcessContestCreatedAsync/GetActivePaidSubscriberIdsAsync. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 76. NOT-EVENT-0076 — Event contest.created — CreatedBy = null -> gửi cho toàn bộ VIP active không loại trừ ai [NOT-EVENT-0076]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 76 |
| 2 | **ID/Mã kiểm thử** | NOT-EVENT-0076 |
| 3 | **Tên kiểm thử** | Event contest.created — CreatedBy = null -> gửi cho toàn bộ VIP active không loại trừ ai [NOT-EVENT-0076] |
| 4 | **Mô tả kiểm thử** | Kiểm tra `ProcessContestCreatedAsync` thông báo cuộc thi mới độc quyền cho hội viên VIP còn hạn: CreatedBy = null -> gửi cho toàn bộ VIP active không loại trừ ai. |
| 5 | **Môi trường kiểm thử** | Môi trường Integration QA cô lập cho NotificationEventProcessor, RabbitMqNotificationWorker, EmailDispatcher và LegacyNotificationImporter; NotificationDbContext riêng, RabbitMQ broker/channel giả lập theo dõi ExchangeDeclare/QueueDeclare/BasicAck/BasicNack(requeue) và Dead-Letter Queue `jamesthew.notification.dead.queue`; spy cho NotificationsHub, ContestLiveHub, FCM và SMTP; không kết nối dịch vụ ngoài. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và cấu hình dữ liệu nền/stub: Seed 2 VIP active (User 1, 2). 2) Đóng gói payload sự kiện (IntegrationEventEnvelope v1 hoặc legacy JSON) và kích hoạt: RoutingKey=`contest.created`, Payload: ContestId=3006, CreatedBy=null. 3) Theo dõi luồng xử lý tại `NotificationEventProcessor` / `RabbitMqNotificationWorker` (hoặc Importer/EmailDispatcher). 4) Truy vấn lại SQL (`Notifications`, `NotificationRecipients`, `ImportMarkers`) và đối chiếu spy: Đối chiếu tập người nhận VIP, nội dung nhãn loại cuộc thi, `TargetUrl` và `EventKey`. 5) Xác nhận hành vi ACK/NACK/DLQ và tính lũy đẳng khi phát lại cùng sự kiện; lưu log đã che PII. |
| 7 | **Dữ liệu để kiểm thử** | RoutingKey: `contest.created`; Seed: Seed 2 VIP active (User 1, 2); Event: ContestId=3006, CreatedBy=null. |
| 8 | **Kết quả mong đợi** | Cả User 1 và User 2 đều nhận thông báo (`Count == 2`). |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationEventProcessor.ProcessContestCreatedAsync/GetActivePaidSubscriberIdsAsync. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 77. NOT-EVENT-0077 — Event contest.created — Không gửi cho tài khoản ADMIN, CHEF, FREE hoặc MEMBER đã hết hạn [NOT-EVENT-0077]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 77 |
| 2 | **ID/Mã kiểm thử** | NOT-EVENT-0077 |
| 3 | **Tên kiểm thử** | Event contest.created — Không gửi cho tài khoản ADMIN, CHEF, FREE hoặc MEMBER đã hết hạn [NOT-EVENT-0077] |
| 4 | **Mô tả kiểm thử** | Kiểm tra `ProcessContestCreatedAsync` thông báo cuộc thi mới độc quyền cho hội viên VIP còn hạn: Không gửi cho tài khoản ADMIN, CHEF, FREE hoặc MEMBER đã hết hạn. |
| 5 | **Môi trường kiểm thử** | Môi trường Integration QA cô lập cho NotificationEventProcessor, RabbitMqNotificationWorker, EmailDispatcher và LegacyNotificationImporter; NotificationDbContext riêng, RabbitMQ broker/channel giả lập theo dõi ExchangeDeclare/QueueDeclare/BasicAck/BasicNack(requeue) và Dead-Letter Queue `jamesthew.notification.dead.queue`; spy cho NotificationsHub, ContestLiveHub, FCM và SMTP; không kết nối dịch vụ ngoài. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và cấu hình dữ liệu nền/stub: Seed 1 ADMIN, 1 CHEF, 1 FREE, 1 MEMBER (`SubscriptionEndUtc < now`), 0 VIP active. 2) Đóng gói payload sự kiện (IntegrationEventEnvelope v1 hoặc legacy JSON) và kích hoạt: RoutingKey=`contest.created`, Payload: ContestId=3007, ContestType='RECIPE'. 3) Theo dõi luồng xử lý tại `NotificationEventProcessor` / `RabbitMqNotificationWorker` (hoặc Importer/EmailDispatcher). 4) Truy vấn lại SQL (`Notifications`, `NotificationRecipients`, `ImportMarkers`) và đối chiếu spy: Đối chiếu tập người nhận VIP, nội dung nhãn loại cuộc thi, `TargetUrl` và `EventKey`. 5) Xác nhận hành vi ACK/NACK/DLQ và tính lũy đẳng khi phát lại cùng sự kiện; lưu log đã che PII. |
| 7 | **Dữ liệu để kiểm thử** | RoutingKey: `contest.created`; Seed: Seed 1 ADMIN, 1 CHEF, 1 FREE, 1 MEMBER (`SubscriptionEndUtc < now`), 0 VIP active; Event: ContestId=3007, ContestType='RECIPE'. |
| 8 | **Kết quả mong đợi** | 0 thông báo được tạo; hàm thoát sớm tại `if (activeSubscriberIds.Count == 0) return;`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationEventProcessor.ProcessContestCreatedAsync/GetActivePaidSubscriberIdsAsync. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 78. NOT-EVENT-0078 — Event contest.created — Khử trùng lặp khi sự kiện `contest.created` cùng ContestId bị phát lại [NOT-EVENT-0078]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 78 |
| 2 | **ID/Mã kiểm thử** | NOT-EVENT-0078 |
| 3 | **Tên kiểm thử** | Event contest.created — Khử trùng lặp khi sự kiện `contest.created` cùng ContestId bị phát lại [NOT-EVENT-0078] |
| 4 | **Mô tả kiểm thử** | Kiểm tra `ProcessContestCreatedAsync` thông báo cuộc thi mới độc quyền cho hội viên VIP còn hạn: Khử trùng lặp khi sự kiện `contest.created` cùng ContestId bị phát lại. |
| 5 | **Môi trường kiểm thử** | Môi trường Integration QA cô lập cho NotificationEventProcessor, RabbitMqNotificationWorker, EmailDispatcher và LegacyNotificationImporter; NotificationDbContext riêng, RabbitMQ broker/channel giả lập theo dõi ExchangeDeclare/QueueDeclare/BasicAck/BasicNack(requeue) và Dead-Letter Queue `jamesthew.notification.dead.queue`; spy cho NotificationsHub, ContestLiveHub, FCM và SMTP; không kết nối dịch vụ ngoài. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và cấu hình dữ liệu nền/stub: Seed 2 VIP active. 2) Đóng gói payload sự kiện (IntegrationEventEnvelope v1 hoặc legacy JSON) và kích hoạt: RoutingKey=`contest.created`, Payload: Phát 2 lần `ContestId=3008`. 3) Theo dõi luồng xử lý tại `NotificationEventProcessor` / `RabbitMqNotificationWorker` (hoặc Importer/EmailDispatcher). 4) Truy vấn lại SQL (`Notifications`, `NotificationRecipients`, `ImportMarkers`) và đối chiếu spy: Đối chiếu tập người nhận VIP, nội dung nhãn loại cuộc thi, `TargetUrl` và `EventKey`. 5) Xác nhận hành vi ACK/NACK/DLQ và tính lũy đẳng khi phát lại cùng sự kiện; lưu log đã che PII. |
| 7 | **Dữ liệu để kiểm thử** | RoutingKey: `contest.created`; Seed: Seed 2 VIP active; Event: Phát 2 lần `ContestId=3008`. |
| 8 | **Kết quả mong đợi** | `EventKey='contest.created:3008:user:{id}'` chặn hoàn toàn lần 2 (vẫn chỉ có 2 dòng trong DB). |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationEventProcessor.ProcessContestCreatedAsync/GetActivePaidSubscriberIdsAsync. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 79. NOT-EVENT-0079 — Event contest.created — Hai cuộc thi khác nhau (ContestId=3009 và 3010) tạo thông báo độc lập cho cùng tập VIP [NOT-EVENT-0079]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 79 |
| 2 | **ID/Mã kiểm thử** | NOT-EVENT-0079 |
| 3 | **Tên kiểm thử** | Event contest.created — Hai cuộc thi khác nhau (ContestId=3009 và 3010) tạo thông báo độc lập cho cùng tập VIP [NOT-EVENT-0079] |
| 4 | **Mô tả kiểm thử** | Kiểm tra `ProcessContestCreatedAsync` thông báo cuộc thi mới độc quyền cho hội viên VIP còn hạn: Hai cuộc thi khác nhau (ContestId=3009 và 3010) tạo thông báo độc lập cho cùng tập VIP. |
| 5 | **Môi trường kiểm thử** | Môi trường Integration QA cô lập cho NotificationEventProcessor, RabbitMqNotificationWorker, EmailDispatcher và LegacyNotificationImporter; NotificationDbContext riêng, RabbitMQ broker/channel giả lập theo dõi ExchangeDeclare/QueueDeclare/BasicAck/BasicNack(requeue) và Dead-Letter Queue `jamesthew.notification.dead.queue`; spy cho NotificationsHub, ContestLiveHub, FCM và SMTP; không kết nối dịch vụ ngoài. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và cấu hình dữ liệu nền/stub: Seed 2 VIP active. 2) Đóng gói payload sự kiện (IntegrationEventEnvelope v1 hoặc legacy JSON) và kích hoạt: RoutingKey=`contest.created`, Payload: Phát `ContestId=3009` rồi `ContestId=3010`. 3) Theo dõi luồng xử lý tại `NotificationEventProcessor` / `RabbitMqNotificationWorker` (hoặc Importer/EmailDispatcher). 4) Truy vấn lại SQL (`Notifications`, `NotificationRecipients`, `ImportMarkers`) và đối chiếu spy: Đối chiếu tập người nhận VIP, nội dung nhãn loại cuộc thi, `TargetUrl` và `EventKey`. 5) Xác nhận hành vi ACK/NACK/DLQ và tính lũy đẳng khi phát lại cùng sự kiện; lưu log đã che PII. |
| 7 | **Dữ liệu để kiểm thử** | RoutingKey: `contest.created`; Seed: Seed 2 VIP active; Event: Phát `ContestId=3009` rồi `ContestId=3010`. |
| 8 | **Kết quả mong đợi** | Mỗi VIP nhận đủ 2 thông báo trỏ tới `'/contests/3009'` và `'/contests/3010'`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationEventProcessor.ProcessContestCreatedAsync/GetActivePaidSubscriberIdsAsync. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 80. NOT-EVENT-0080 — Event contest.created — Chia lô dedupe chính xác khi có 550 VIP subscribers (`Chunk(500)`) [NOT-EVENT-0080]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 80 |
| 2 | **ID/Mã kiểm thử** | NOT-EVENT-0080 |
| 3 | **Tên kiểm thử** | Event contest.created — Chia lô dedupe chính xác khi có 550 VIP subscribers (`Chunk(500)`) [NOT-EVENT-0080] |
| 4 | **Mô tả kiểm thử** | Kiểm tra `ProcessContestCreatedAsync` thông báo cuộc thi mới độc quyền cho hội viên VIP còn hạn: Chia lô dedupe chính xác khi có 550 VIP subscribers (`Chunk(500)`). |
| 5 | **Môi trường kiểm thử** | Môi trường Integration QA cô lập cho NotificationEventProcessor, RabbitMqNotificationWorker, EmailDispatcher và LegacyNotificationImporter; NotificationDbContext riêng, RabbitMQ broker/channel giả lập theo dõi ExchangeDeclare/QueueDeclare/BasicAck/BasicNack(requeue) và Dead-Letter Queue `jamesthew.notification.dead.queue`; spy cho NotificationsHub, ContestLiveHub, FCM và SMTP; không kết nối dịch vụ ngoài. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và cấu hình dữ liệu nền/stub: Seed 550 VIP active. 2) Đóng gói payload sự kiện (IntegrationEventEnvelope v1 hoặc legacy JSON) và kích hoạt: RoutingKey=`contest.created`, Payload: ContestId=3011. 3) Theo dõi luồng xử lý tại `NotificationEventProcessor` / `RabbitMqNotificationWorker` (hoặc Importer/EmailDispatcher). 4) Truy vấn lại SQL (`Notifications`, `NotificationRecipients`, `ImportMarkers`) và đối chiếu spy: Đối chiếu tập người nhận VIP, nội dung nhãn loại cuộc thi, `TargetUrl` và `EventKey`. 5) Xác nhận hành vi ACK/NACK/DLQ và tính lũy đẳng khi phát lại cùng sự kiện; lưu log đã che PII. |
| 7 | **Dữ liệu để kiểm thử** | RoutingKey: `contest.created`; Seed: Seed 550 VIP active; Event: ContestId=3011. |
| 8 | **Kết quả mong đợi** | Tạo đủ 550 thông báo qua 2 lô truy vấn `existingKeys`, đẩy đủ SignalR và FCM. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationEventProcessor.ProcessContestCreatedAsync/GetActivePaidSubscriberIdsAsync. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 81. NOT-EVENT-0081 — Event contest.created — Biến thể thông báo mở cuộc thi #1 (RECIPE, Envelope v1) [NOT-EVENT-0081]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 81 |
| 2 | **ID/Mã kiểm thử** | NOT-EVENT-0081 |
| 3 | **Tên kiểm thử** | Event contest.created — Biến thể thông báo mở cuộc thi #1 (RECIPE, Envelope v1) [NOT-EVENT-0081] |
| 4 | **Mô tả kiểm thử** | Kiểm tra `ProcessContestCreatedAsync` thông báo cuộc thi mới độc quyền cho hội viên VIP còn hạn: Biến thể thông báo mở cuộc thi #1 (RECIPE, Envelope v1). |
| 5 | **Môi trường kiểm thử** | Môi trường Integration QA cô lập cho NotificationEventProcessor, RabbitMqNotificationWorker, EmailDispatcher và LegacyNotificationImporter; NotificationDbContext riêng, RabbitMQ broker/channel giả lập theo dõi ExchangeDeclare/QueueDeclare/BasicAck/BasicNack(requeue) và Dead-Letter Queue `jamesthew.notification.dead.queue`; spy cho NotificationsHub, ContestLiveHub, FCM và SMTP; không kết nối dịch vụ ngoài. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và cấu hình dữ liệu nền/stub: Seed 2 VIP active + 1 Member hết hạn. 2) Đóng gói payload sự kiện (IntegrationEventEnvelope v1 hoặc legacy JSON) và kích hoạt: RoutingKey=`contest.created`, Payload: Envelope v1: ContestId=3101, ContestType='RECIPE', CreatedBy=9001, EndDate=2027-02-01T23:59:59Z. 3) Theo dõi luồng xử lý tại `NotificationEventProcessor` / `RabbitMqNotificationWorker` (hoặc Importer/EmailDispatcher). 4) Truy vấn lại SQL (`Notifications`, `NotificationRecipients`, `ImportMarkers`) và đối chiếu spy: Đối chiếu tập người nhận VIP, nội dung nhãn loại cuộc thi, `TargetUrl` và `EventKey`. 5) Xác nhận hành vi ACK/NACK/DLQ và tính lũy đẳng khi phát lại cùng sự kiện; lưu log đã che PII. |
| 7 | **Dữ liệu để kiểm thử** | RoutingKey: `contest.created`; Seed: Seed 2 VIP active + 1 Member hết hạn; Event: Envelope v1: ContestId=3101, ContestType='RECIPE', CreatedBy=9001, EndDate=2027-02-01T23:59:59Z. |
| 8 | **Kết quả mong đợi** | Gửi thông báo đúng tệp VIP còn hạn (loại trừ `CreatedBy`), `TargetUrl='/contests/3101'`, `EventKey='contest.created:3101:user:{uid}'`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationEventProcessor.ProcessContestCreatedAsync/GetActivePaidSubscriberIdsAsync. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 82. NOT-EVENT-0082 — Event contest.created — Biến thể thông báo mở cuộc thi #2 (TIP, Envelope v1) [NOT-EVENT-0082]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 82 |
| 2 | **ID/Mã kiểm thử** | NOT-EVENT-0082 |
| 3 | **Tên kiểm thử** | Event contest.created — Biến thể thông báo mở cuộc thi #2 (TIP, Envelope v1) [NOT-EVENT-0082] |
| 4 | **Mô tả kiểm thử** | Kiểm tra `ProcessContestCreatedAsync` thông báo cuộc thi mới độc quyền cho hội viên VIP còn hạn: Biến thể thông báo mở cuộc thi #2 (TIP, Envelope v1). |
| 5 | **Môi trường kiểm thử** | Môi trường Integration QA cô lập cho NotificationEventProcessor, RabbitMqNotificationWorker, EmailDispatcher và LegacyNotificationImporter; NotificationDbContext riêng, RabbitMQ broker/channel giả lập theo dõi ExchangeDeclare/QueueDeclare/BasicAck/BasicNack(requeue) và Dead-Letter Queue `jamesthew.notification.dead.queue`; spy cho NotificationsHub, ContestLiveHub, FCM và SMTP; không kết nối dịch vụ ngoài. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và cấu hình dữ liệu nền/stub: Seed 3 VIP active + 1 Member hết hạn. 2) Đóng gói payload sự kiện (IntegrationEventEnvelope v1 hoặc legacy JSON) và kích hoạt: RoutingKey=`contest.created`, Payload: Envelope v1: ContestId=3102, ContestType='TIP', CreatedBy=9001, EndDate=2027-02-02T23:59:59Z. 3) Theo dõi luồng xử lý tại `NotificationEventProcessor` / `RabbitMqNotificationWorker` (hoặc Importer/EmailDispatcher). 4) Truy vấn lại SQL (`Notifications`, `NotificationRecipients`, `ImportMarkers`) và đối chiếu spy: Đối chiếu tập người nhận VIP, nội dung nhãn loại cuộc thi, `TargetUrl` và `EventKey`. 5) Xác nhận hành vi ACK/NACK/DLQ và tính lũy đẳng khi phát lại cùng sự kiện; lưu log đã che PII. |
| 7 | **Dữ liệu để kiểm thử** | RoutingKey: `contest.created`; Seed: Seed 3 VIP active + 1 Member hết hạn; Event: Envelope v1: ContestId=3102, ContestType='TIP', CreatedBy=9001, EndDate=2027-02-02T23:59:59Z. |
| 8 | **Kết quả mong đợi** | Gửi thông báo đúng tệp VIP còn hạn (loại trừ `CreatedBy`), `TargetUrl='/contests/3102'`, `EventKey='contest.created:3102:user:{uid}'`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationEventProcessor.ProcessContestCreatedAsync/GetActivePaidSubscriberIdsAsync. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 83. NOT-EVENT-0083 — Event contest.created — Biến thể thông báo mở cuộc thi #3 (RECIPE, Envelope v1) [NOT-EVENT-0083]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 83 |
| 2 | **ID/Mã kiểm thử** | NOT-EVENT-0083 |
| 3 | **Tên kiểm thử** | Event contest.created — Biến thể thông báo mở cuộc thi #3 (RECIPE, Envelope v1) [NOT-EVENT-0083] |
| 4 | **Mô tả kiểm thử** | Kiểm tra `ProcessContestCreatedAsync` thông báo cuộc thi mới độc quyền cho hội viên VIP còn hạn: Biến thể thông báo mở cuộc thi #3 (RECIPE, Envelope v1). |
| 5 | **Môi trường kiểm thử** | Môi trường Integration QA cô lập cho NotificationEventProcessor, RabbitMqNotificationWorker, EmailDispatcher và LegacyNotificationImporter; NotificationDbContext riêng, RabbitMQ broker/channel giả lập theo dõi ExchangeDeclare/QueueDeclare/BasicAck/BasicNack(requeue) và Dead-Letter Queue `jamesthew.notification.dead.queue`; spy cho NotificationsHub, ContestLiveHub, FCM và SMTP; không kết nối dịch vụ ngoài. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và cấu hình dữ liệu nền/stub: Seed 4 VIP active + 1 Member hết hạn. 2) Đóng gói payload sự kiện (IntegrationEventEnvelope v1 hoặc legacy JSON) và kích hoạt: RoutingKey=`contest.created`, Payload: Envelope v1: ContestId=3103, ContestType='RECIPE', CreatedBy=1, EndDate=2027-02-03T23:59:59Z. 3) Theo dõi luồng xử lý tại `NotificationEventProcessor` / `RabbitMqNotificationWorker` (hoặc Importer/EmailDispatcher). 4) Truy vấn lại SQL (`Notifications`, `NotificationRecipients`, `ImportMarkers`) và đối chiếu spy: Đối chiếu tập người nhận VIP, nội dung nhãn loại cuộc thi, `TargetUrl` và `EventKey`. 5) Xác nhận hành vi ACK/NACK/DLQ và tính lũy đẳng khi phát lại cùng sự kiện; lưu log đã che PII. |
| 7 | **Dữ liệu để kiểm thử** | RoutingKey: `contest.created`; Seed: Seed 4 VIP active + 1 Member hết hạn; Event: Envelope v1: ContestId=3103, ContestType='RECIPE', CreatedBy=1, EndDate=2027-02-03T23:59:59Z. |
| 8 | **Kết quả mong đợi** | Gửi thông báo đúng tệp VIP còn hạn (loại trừ `CreatedBy`), `TargetUrl='/contests/3103'`, `EventKey='contest.created:3103:user:{uid}'`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationEventProcessor.ProcessContestCreatedAsync/GetActivePaidSubscriberIdsAsync. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 84. NOT-EVENT-0084 — Event contest.created — Biến thể thông báo mở cuộc thi #4 (TIP, Envelope v1) [NOT-EVENT-0084]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 84 |
| 2 | **ID/Mã kiểm thử** | NOT-EVENT-0084 |
| 3 | **Tên kiểm thử** | Event contest.created — Biến thể thông báo mở cuộc thi #4 (TIP, Envelope v1) [NOT-EVENT-0084] |
| 4 | **Mô tả kiểm thử** | Kiểm tra `ProcessContestCreatedAsync` thông báo cuộc thi mới độc quyền cho hội viên VIP còn hạn: Biến thể thông báo mở cuộc thi #4 (TIP, Envelope v1). |
| 5 | **Môi trường kiểm thử** | Môi trường Integration QA cô lập cho NotificationEventProcessor, RabbitMqNotificationWorker, EmailDispatcher và LegacyNotificationImporter; NotificationDbContext riêng, RabbitMQ broker/channel giả lập theo dõi ExchangeDeclare/QueueDeclare/BasicAck/BasicNack(requeue) và Dead-Letter Queue `jamesthew.notification.dead.queue`; spy cho NotificationsHub, ContestLiveHub, FCM và SMTP; không kết nối dịch vụ ngoài. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và cấu hình dữ liệu nền/stub: Seed 1 VIP active + 1 Member hết hạn. 2) Đóng gói payload sự kiện (IntegrationEventEnvelope v1 hoặc legacy JSON) và kích hoạt: RoutingKey=`contest.created`, Payload: Envelope v1: ContestId=3104, ContestType='TIP', CreatedBy=9001, EndDate=2027-02-04T23:59:59Z. 3) Theo dõi luồng xử lý tại `NotificationEventProcessor` / `RabbitMqNotificationWorker` (hoặc Importer/EmailDispatcher). 4) Truy vấn lại SQL (`Notifications`, `NotificationRecipients`, `ImportMarkers`) và đối chiếu spy: Đối chiếu tập người nhận VIP, nội dung nhãn loại cuộc thi, `TargetUrl` và `EventKey`. 5) Xác nhận hành vi ACK/NACK/DLQ và tính lũy đẳng khi phát lại cùng sự kiện; lưu log đã che PII. |
| 7 | **Dữ liệu để kiểm thử** | RoutingKey: `contest.created`; Seed: Seed 1 VIP active + 1 Member hết hạn; Event: Envelope v1: ContestId=3104, ContestType='TIP', CreatedBy=9001, EndDate=2027-02-04T23:59:59Z. |
| 8 | **Kết quả mong đợi** | Gửi thông báo đúng tệp VIP còn hạn (loại trừ `CreatedBy`), `TargetUrl='/contests/3104'`, `EventKey='contest.created:3104:user:{uid}'`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationEventProcessor.ProcessContestCreatedAsync/GetActivePaidSubscriberIdsAsync. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 85. NOT-EVENT-0085 — Event contest.created — Biến thể thông báo mở cuộc thi #5 (RECIPE, Envelope v1) [NOT-EVENT-0085]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 85 |
| 2 | **ID/Mã kiểm thử** | NOT-EVENT-0085 |
| 3 | **Tên kiểm thử** | Event contest.created — Biến thể thông báo mở cuộc thi #5 (RECIPE, Envelope v1) [NOT-EVENT-0085] |
| 4 | **Mô tả kiểm thử** | Kiểm tra `ProcessContestCreatedAsync` thông báo cuộc thi mới độc quyền cho hội viên VIP còn hạn: Biến thể thông báo mở cuộc thi #5 (RECIPE, Envelope v1). |
| 5 | **Môi trường kiểm thử** | Môi trường Integration QA cô lập cho NotificationEventProcessor, RabbitMqNotificationWorker, EmailDispatcher và LegacyNotificationImporter; NotificationDbContext riêng, RabbitMQ broker/channel giả lập theo dõi ExchangeDeclare/QueueDeclare/BasicAck/BasicNack(requeue) và Dead-Letter Queue `jamesthew.notification.dead.queue`; spy cho NotificationsHub, ContestLiveHub, FCM và SMTP; không kết nối dịch vụ ngoài. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và cấu hình dữ liệu nền/stub: Seed 2 VIP active + 1 Member hết hạn. 2) Đóng gói payload sự kiện (IntegrationEventEnvelope v1 hoặc legacy JSON) và kích hoạt: RoutingKey=`contest.created`, Payload: Envelope v1: ContestId=3105, ContestType='RECIPE', CreatedBy=9001, EndDate=2027-02-05T23:59:59Z. 3) Theo dõi luồng xử lý tại `NotificationEventProcessor` / `RabbitMqNotificationWorker` (hoặc Importer/EmailDispatcher). 4) Truy vấn lại SQL (`Notifications`, `NotificationRecipients`, `ImportMarkers`) và đối chiếu spy: Đối chiếu tập người nhận VIP, nội dung nhãn loại cuộc thi, `TargetUrl` và `EventKey`. 5) Xác nhận hành vi ACK/NACK/DLQ và tính lũy đẳng khi phát lại cùng sự kiện; lưu log đã che PII. |
| 7 | **Dữ liệu để kiểm thử** | RoutingKey: `contest.created`; Seed: Seed 2 VIP active + 1 Member hết hạn; Event: Envelope v1: ContestId=3105, ContestType='RECIPE', CreatedBy=9001, EndDate=2027-02-05T23:59:59Z. |
| 8 | **Kết quả mong đợi** | Gửi thông báo đúng tệp VIP còn hạn (loại trừ `CreatedBy`), `TargetUrl='/contests/3105'`, `EventKey='contest.created:3105:user:{uid}'`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationEventProcessor.ProcessContestCreatedAsync/GetActivePaidSubscriberIdsAsync. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 86. NOT-EVENT-0086 — Event contest.created — Biến thể thông báo mở cuộc thi #6 (TIP, Envelope v1) [NOT-EVENT-0086]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 86 |
| 2 | **ID/Mã kiểm thử** | NOT-EVENT-0086 |
| 3 | **Tên kiểm thử** | Event contest.created — Biến thể thông báo mở cuộc thi #6 (TIP, Envelope v1) [NOT-EVENT-0086] |
| 4 | **Mô tả kiểm thử** | Kiểm tra `ProcessContestCreatedAsync` thông báo cuộc thi mới độc quyền cho hội viên VIP còn hạn: Biến thể thông báo mở cuộc thi #6 (TIP, Envelope v1). |
| 5 | **Môi trường kiểm thử** | Môi trường Integration QA cô lập cho NotificationEventProcessor, RabbitMqNotificationWorker, EmailDispatcher và LegacyNotificationImporter; NotificationDbContext riêng, RabbitMQ broker/channel giả lập theo dõi ExchangeDeclare/QueueDeclare/BasicAck/BasicNack(requeue) và Dead-Letter Queue `jamesthew.notification.dead.queue`; spy cho NotificationsHub, ContestLiveHub, FCM và SMTP; không kết nối dịch vụ ngoài. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và cấu hình dữ liệu nền/stub: Seed 3 VIP active + 1 Member hết hạn. 2) Đóng gói payload sự kiện (IntegrationEventEnvelope v1 hoặc legacy JSON) và kích hoạt: RoutingKey=`contest.created`, Payload: Envelope v1: ContestId=3106, ContestType='TIP', CreatedBy=1, EndDate=2027-02-06T23:59:59Z. 3) Theo dõi luồng xử lý tại `NotificationEventProcessor` / `RabbitMqNotificationWorker` (hoặc Importer/EmailDispatcher). 4) Truy vấn lại SQL (`Notifications`, `NotificationRecipients`, `ImportMarkers`) và đối chiếu spy: Đối chiếu tập người nhận VIP, nội dung nhãn loại cuộc thi, `TargetUrl` và `EventKey`. 5) Xác nhận hành vi ACK/NACK/DLQ và tính lũy đẳng khi phát lại cùng sự kiện; lưu log đã che PII. |
| 7 | **Dữ liệu để kiểm thử** | RoutingKey: `contest.created`; Seed: Seed 3 VIP active + 1 Member hết hạn; Event: Envelope v1: ContestId=3106, ContestType='TIP', CreatedBy=1, EndDate=2027-02-06T23:59:59Z. |
| 8 | **Kết quả mong đợi** | Gửi thông báo đúng tệp VIP còn hạn (loại trừ `CreatedBy`), `TargetUrl='/contests/3106'`, `EventKey='contest.created:3106:user:{uid}'`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationEventProcessor.ProcessContestCreatedAsync/GetActivePaidSubscriberIdsAsync. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 87. NOT-EVENT-0087 — Event contest.created — Biến thể thông báo mở cuộc thi #7 (RECIPE, Envelope v1) [NOT-EVENT-0087]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 87 |
| 2 | **ID/Mã kiểm thử** | NOT-EVENT-0087 |
| 3 | **Tên kiểm thử** | Event contest.created — Biến thể thông báo mở cuộc thi #7 (RECIPE, Envelope v1) [NOT-EVENT-0087] |
| 4 | **Mô tả kiểm thử** | Kiểm tra `ProcessContestCreatedAsync` thông báo cuộc thi mới độc quyền cho hội viên VIP còn hạn: Biến thể thông báo mở cuộc thi #7 (RECIPE, Envelope v1). |
| 5 | **Môi trường kiểm thử** | Môi trường Integration QA cô lập cho NotificationEventProcessor, RabbitMqNotificationWorker, EmailDispatcher và LegacyNotificationImporter; NotificationDbContext riêng, RabbitMQ broker/channel giả lập theo dõi ExchangeDeclare/QueueDeclare/BasicAck/BasicNack(requeue) và Dead-Letter Queue `jamesthew.notification.dead.queue`; spy cho NotificationsHub, ContestLiveHub, FCM và SMTP; không kết nối dịch vụ ngoài. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và cấu hình dữ liệu nền/stub: Seed 4 VIP active + 1 Member hết hạn. 2) Đóng gói payload sự kiện (IntegrationEventEnvelope v1 hoặc legacy JSON) và kích hoạt: RoutingKey=`contest.created`, Payload: Envelope v1: ContestId=3107, ContestType='RECIPE', CreatedBy=9001, EndDate=2027-02-07T23:59:59Z. 3) Theo dõi luồng xử lý tại `NotificationEventProcessor` / `RabbitMqNotificationWorker` (hoặc Importer/EmailDispatcher). 4) Truy vấn lại SQL (`Notifications`, `NotificationRecipients`, `ImportMarkers`) và đối chiếu spy: Đối chiếu tập người nhận VIP, nội dung nhãn loại cuộc thi, `TargetUrl` và `EventKey`. 5) Xác nhận hành vi ACK/NACK/DLQ và tính lũy đẳng khi phát lại cùng sự kiện; lưu log đã che PII. |
| 7 | **Dữ liệu để kiểm thử** | RoutingKey: `contest.created`; Seed: Seed 4 VIP active + 1 Member hết hạn; Event: Envelope v1: ContestId=3107, ContestType='RECIPE', CreatedBy=9001, EndDate=2027-02-07T23:59:59Z. |
| 8 | **Kết quả mong đợi** | Gửi thông báo đúng tệp VIP còn hạn (loại trừ `CreatedBy`), `TargetUrl='/contests/3107'`, `EventKey='contest.created:3107:user:{uid}'`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationEventProcessor.ProcessContestCreatedAsync/GetActivePaidSubscriberIdsAsync. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 88. NOT-EVENT-0088 — Event contest.created — Biến thể thông báo mở cuộc thi #8 (TIP, Envelope v1) [NOT-EVENT-0088]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 88 |
| 2 | **ID/Mã kiểm thử** | NOT-EVENT-0088 |
| 3 | **Tên kiểm thử** | Event contest.created — Biến thể thông báo mở cuộc thi #8 (TIP, Envelope v1) [NOT-EVENT-0088] |
| 4 | **Mô tả kiểm thử** | Kiểm tra `ProcessContestCreatedAsync` thông báo cuộc thi mới độc quyền cho hội viên VIP còn hạn: Biến thể thông báo mở cuộc thi #8 (TIP, Envelope v1). |
| 5 | **Môi trường kiểm thử** | Môi trường Integration QA cô lập cho NotificationEventProcessor, RabbitMqNotificationWorker, EmailDispatcher và LegacyNotificationImporter; NotificationDbContext riêng, RabbitMQ broker/channel giả lập theo dõi ExchangeDeclare/QueueDeclare/BasicAck/BasicNack(requeue) và Dead-Letter Queue `jamesthew.notification.dead.queue`; spy cho NotificationsHub, ContestLiveHub, FCM và SMTP; không kết nối dịch vụ ngoài. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và cấu hình dữ liệu nền/stub: Seed 1 VIP active + 1 Member hết hạn. 2) Đóng gói payload sự kiện (IntegrationEventEnvelope v1 hoặc legacy JSON) và kích hoạt: RoutingKey=`contest.created`, Payload: Envelope v1: ContestId=3108, ContestType='TIP', CreatedBy=9001, EndDate=2027-02-08T23:59:59Z. 3) Theo dõi luồng xử lý tại `NotificationEventProcessor` / `RabbitMqNotificationWorker` (hoặc Importer/EmailDispatcher). 4) Truy vấn lại SQL (`Notifications`, `NotificationRecipients`, `ImportMarkers`) và đối chiếu spy: Đối chiếu tập người nhận VIP, nội dung nhãn loại cuộc thi, `TargetUrl` và `EventKey`. 5) Xác nhận hành vi ACK/NACK/DLQ và tính lũy đẳng khi phát lại cùng sự kiện; lưu log đã che PII. |
| 7 | **Dữ liệu để kiểm thử** | RoutingKey: `contest.created`; Seed: Seed 1 VIP active + 1 Member hết hạn; Event: Envelope v1: ContestId=3108, ContestType='TIP', CreatedBy=9001, EndDate=2027-02-08T23:59:59Z. |
| 8 | **Kết quả mong đợi** | Gửi thông báo đúng tệp VIP còn hạn (loại trừ `CreatedBy`), `TargetUrl='/contests/3108'`, `EventKey='contest.created:3108:user:{uid}'`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationEventProcessor.ProcessContestCreatedAsync/GetActivePaidSubscriberIdsAsync. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 89. NOT-EVENT-0089 — Event contest.created — Biến thể thông báo mở cuộc thi #9 (RECIPE, Envelope v1) [NOT-EVENT-0089]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 89 |
| 2 | **ID/Mã kiểm thử** | NOT-EVENT-0089 |
| 3 | **Tên kiểm thử** | Event contest.created — Biến thể thông báo mở cuộc thi #9 (RECIPE, Envelope v1) [NOT-EVENT-0089] |
| 4 | **Mô tả kiểm thử** | Kiểm tra `ProcessContestCreatedAsync` thông báo cuộc thi mới độc quyền cho hội viên VIP còn hạn: Biến thể thông báo mở cuộc thi #9 (RECIPE, Envelope v1). |
| 5 | **Môi trường kiểm thử** | Môi trường Integration QA cô lập cho NotificationEventProcessor, RabbitMqNotificationWorker, EmailDispatcher và LegacyNotificationImporter; NotificationDbContext riêng, RabbitMQ broker/channel giả lập theo dõi ExchangeDeclare/QueueDeclare/BasicAck/BasicNack(requeue) và Dead-Letter Queue `jamesthew.notification.dead.queue`; spy cho NotificationsHub, ContestLiveHub, FCM và SMTP; không kết nối dịch vụ ngoài. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và cấu hình dữ liệu nền/stub: Seed 2 VIP active + 1 Member hết hạn. 2) Đóng gói payload sự kiện (IntegrationEventEnvelope v1 hoặc legacy JSON) và kích hoạt: RoutingKey=`contest.created`, Payload: Envelope v1: ContestId=3109, ContestType='RECIPE', CreatedBy=1, EndDate=2027-02-09T23:59:59Z. 3) Theo dõi luồng xử lý tại `NotificationEventProcessor` / `RabbitMqNotificationWorker` (hoặc Importer/EmailDispatcher). 4) Truy vấn lại SQL (`Notifications`, `NotificationRecipients`, `ImportMarkers`) và đối chiếu spy: Đối chiếu tập người nhận VIP, nội dung nhãn loại cuộc thi, `TargetUrl` và `EventKey`. 5) Xác nhận hành vi ACK/NACK/DLQ và tính lũy đẳng khi phát lại cùng sự kiện; lưu log đã che PII. |
| 7 | **Dữ liệu để kiểm thử** | RoutingKey: `contest.created`; Seed: Seed 2 VIP active + 1 Member hết hạn; Event: Envelope v1: ContestId=3109, ContestType='RECIPE', CreatedBy=1, EndDate=2027-02-09T23:59:59Z. |
| 8 | **Kết quả mong đợi** | Gửi thông báo đúng tệp VIP còn hạn (loại trừ `CreatedBy`), `TargetUrl='/contests/3109'`, `EventKey='contest.created:3109:user:{uid}'`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationEventProcessor.ProcessContestCreatedAsync/GetActivePaidSubscriberIdsAsync. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 90. NOT-EVENT-0090 — Event contest.created — Biến thể thông báo mở cuộc thi #10 (TIP, Envelope v1) [NOT-EVENT-0090]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 90 |
| 2 | **ID/Mã kiểm thử** | NOT-EVENT-0090 |
| 3 | **Tên kiểm thử** | Event contest.created — Biến thể thông báo mở cuộc thi #10 (TIP, Envelope v1) [NOT-EVENT-0090] |
| 4 | **Mô tả kiểm thử** | Kiểm tra `ProcessContestCreatedAsync` thông báo cuộc thi mới độc quyền cho hội viên VIP còn hạn: Biến thể thông báo mở cuộc thi #10 (TIP, Envelope v1). |
| 5 | **Môi trường kiểm thử** | Môi trường Integration QA cô lập cho NotificationEventProcessor, RabbitMqNotificationWorker, EmailDispatcher và LegacyNotificationImporter; NotificationDbContext riêng, RabbitMQ broker/channel giả lập theo dõi ExchangeDeclare/QueueDeclare/BasicAck/BasicNack(requeue) và Dead-Letter Queue `jamesthew.notification.dead.queue`; spy cho NotificationsHub, ContestLiveHub, FCM và SMTP; không kết nối dịch vụ ngoài. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và cấu hình dữ liệu nền/stub: Seed 3 VIP active + 1 Member hết hạn. 2) Đóng gói payload sự kiện (IntegrationEventEnvelope v1 hoặc legacy JSON) và kích hoạt: RoutingKey=`contest.created`, Payload: Envelope v1: ContestId=3110, ContestType='TIP', CreatedBy=9001, EndDate=2027-02-10T23:59:59Z. 3) Theo dõi luồng xử lý tại `NotificationEventProcessor` / `RabbitMqNotificationWorker` (hoặc Importer/EmailDispatcher). 4) Truy vấn lại SQL (`Notifications`, `NotificationRecipients`, `ImportMarkers`) và đối chiếu spy: Đối chiếu tập người nhận VIP, nội dung nhãn loại cuộc thi, `TargetUrl` và `EventKey`. 5) Xác nhận hành vi ACK/NACK/DLQ và tính lũy đẳng khi phát lại cùng sự kiện; lưu log đã che PII. |
| 7 | **Dữ liệu để kiểm thử** | RoutingKey: `contest.created`; Seed: Seed 3 VIP active + 1 Member hết hạn; Event: Envelope v1: ContestId=3110, ContestType='TIP', CreatedBy=9001, EndDate=2027-02-10T23:59:59Z. |
| 8 | **Kết quả mong đợi** | Gửi thông báo đúng tệp VIP còn hạn (loại trừ `CreatedBy`), `TargetUrl='/contests/3110'`, `EventKey='contest.created:3110:user:{uid}'`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationEventProcessor.ProcessContestCreatedAsync/GetActivePaidSubscriberIdsAsync. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 91. NOT-EVENT-0091 — Event contest.created — Biến thể thông báo mở cuộc thi #11 (RECIPE, Envelope v1) [NOT-EVENT-0091]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 91 |
| 2 | **ID/Mã kiểm thử** | NOT-EVENT-0091 |
| 3 | **Tên kiểm thử** | Event contest.created — Biến thể thông báo mở cuộc thi #11 (RECIPE, Envelope v1) [NOT-EVENT-0091] |
| 4 | **Mô tả kiểm thử** | Kiểm tra `ProcessContestCreatedAsync` thông báo cuộc thi mới độc quyền cho hội viên VIP còn hạn: Biến thể thông báo mở cuộc thi #11 (RECIPE, Envelope v1). |
| 5 | **Môi trường kiểm thử** | Môi trường Integration QA cô lập cho NotificationEventProcessor, RabbitMqNotificationWorker, EmailDispatcher và LegacyNotificationImporter; NotificationDbContext riêng, RabbitMQ broker/channel giả lập theo dõi ExchangeDeclare/QueueDeclare/BasicAck/BasicNack(requeue) và Dead-Letter Queue `jamesthew.notification.dead.queue`; spy cho NotificationsHub, ContestLiveHub, FCM và SMTP; không kết nối dịch vụ ngoài. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và cấu hình dữ liệu nền/stub: Seed 4 VIP active + 1 Member hết hạn. 2) Đóng gói payload sự kiện (IntegrationEventEnvelope v1 hoặc legacy JSON) và kích hoạt: RoutingKey=`contest.created`, Payload: Envelope v1: ContestId=3111, ContestType='RECIPE', CreatedBy=9001, EndDate=2027-02-11T23:59:59Z. 3) Theo dõi luồng xử lý tại `NotificationEventProcessor` / `RabbitMqNotificationWorker` (hoặc Importer/EmailDispatcher). 4) Truy vấn lại SQL (`Notifications`, `NotificationRecipients`, `ImportMarkers`) và đối chiếu spy: Đối chiếu tập người nhận VIP, nội dung nhãn loại cuộc thi, `TargetUrl` và `EventKey`. 5) Xác nhận hành vi ACK/NACK/DLQ và tính lũy đẳng khi phát lại cùng sự kiện; lưu log đã che PII. |
| 7 | **Dữ liệu để kiểm thử** | RoutingKey: `contest.created`; Seed: Seed 4 VIP active + 1 Member hết hạn; Event: Envelope v1: ContestId=3111, ContestType='RECIPE', CreatedBy=9001, EndDate=2027-02-11T23:59:59Z. |
| 8 | **Kết quả mong đợi** | Gửi thông báo đúng tệp VIP còn hạn (loại trừ `CreatedBy`), `TargetUrl='/contests/3111'`, `EventKey='contest.created:3111:user:{uid}'`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationEventProcessor.ProcessContestCreatedAsync/GetActivePaidSubscriberIdsAsync. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 92. NOT-EVENT-0092 — Event contest.created — Biến thể thông báo mở cuộc thi #12 (TIP, Envelope v1) [NOT-EVENT-0092]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 92 |
| 2 | **ID/Mã kiểm thử** | NOT-EVENT-0092 |
| 3 | **Tên kiểm thử** | Event contest.created — Biến thể thông báo mở cuộc thi #12 (TIP, Envelope v1) [NOT-EVENT-0092] |
| 4 | **Mô tả kiểm thử** | Kiểm tra `ProcessContestCreatedAsync` thông báo cuộc thi mới độc quyền cho hội viên VIP còn hạn: Biến thể thông báo mở cuộc thi #12 (TIP, Envelope v1). |
| 5 | **Môi trường kiểm thử** | Môi trường Integration QA cô lập cho NotificationEventProcessor, RabbitMqNotificationWorker, EmailDispatcher và LegacyNotificationImporter; NotificationDbContext riêng, RabbitMQ broker/channel giả lập theo dõi ExchangeDeclare/QueueDeclare/BasicAck/BasicNack(requeue) và Dead-Letter Queue `jamesthew.notification.dead.queue`; spy cho NotificationsHub, ContestLiveHub, FCM và SMTP; không kết nối dịch vụ ngoài. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và cấu hình dữ liệu nền/stub: Seed 1 VIP active + 1 Member hết hạn. 2) Đóng gói payload sự kiện (IntegrationEventEnvelope v1 hoặc legacy JSON) và kích hoạt: RoutingKey=`contest.created`, Payload: Envelope v1: ContestId=3112, ContestType='TIP', CreatedBy=1, EndDate=2027-02-12T23:59:59Z. 3) Theo dõi luồng xử lý tại `NotificationEventProcessor` / `RabbitMqNotificationWorker` (hoặc Importer/EmailDispatcher). 4) Truy vấn lại SQL (`Notifications`, `NotificationRecipients`, `ImportMarkers`) và đối chiếu spy: Đối chiếu tập người nhận VIP, nội dung nhãn loại cuộc thi, `TargetUrl` và `EventKey`. 5) Xác nhận hành vi ACK/NACK/DLQ và tính lũy đẳng khi phát lại cùng sự kiện; lưu log đã che PII. |
| 7 | **Dữ liệu để kiểm thử** | RoutingKey: `contest.created`; Seed: Seed 1 VIP active + 1 Member hết hạn; Event: Envelope v1: ContestId=3112, ContestType='TIP', CreatedBy=1, EndDate=2027-02-12T23:59:59Z. |
| 8 | **Kết quả mong đợi** | Gửi thông báo đúng tệp VIP còn hạn (loại trừ `CreatedBy`), `TargetUrl='/contests/3112'`, `EventKey='contest.created:3112:user:{uid}'`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationEventProcessor.ProcessContestCreatedAsync/GetActivePaidSubscriberIdsAsync. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 93. NOT-EVENT-0093 — Event contest.created — Biến thể thông báo mở cuộc thi #13 (RECIPE, Envelope v1) [NOT-EVENT-0093]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 93 |
| 2 | **ID/Mã kiểm thử** | NOT-EVENT-0093 |
| 3 | **Tên kiểm thử** | Event contest.created — Biến thể thông báo mở cuộc thi #13 (RECIPE, Envelope v1) [NOT-EVENT-0093] |
| 4 | **Mô tả kiểm thử** | Kiểm tra `ProcessContestCreatedAsync` thông báo cuộc thi mới độc quyền cho hội viên VIP còn hạn: Biến thể thông báo mở cuộc thi #13 (RECIPE, Envelope v1). |
| 5 | **Môi trường kiểm thử** | Môi trường Integration QA cô lập cho NotificationEventProcessor, RabbitMqNotificationWorker, EmailDispatcher và LegacyNotificationImporter; NotificationDbContext riêng, RabbitMQ broker/channel giả lập theo dõi ExchangeDeclare/QueueDeclare/BasicAck/BasicNack(requeue) và Dead-Letter Queue `jamesthew.notification.dead.queue`; spy cho NotificationsHub, ContestLiveHub, FCM và SMTP; không kết nối dịch vụ ngoài. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và cấu hình dữ liệu nền/stub: Seed 2 VIP active + 1 Member hết hạn. 2) Đóng gói payload sự kiện (IntegrationEventEnvelope v1 hoặc legacy JSON) và kích hoạt: RoutingKey=`contest.created`, Payload: Envelope v1: ContestId=3113, ContestType='RECIPE', CreatedBy=9001, EndDate=2027-02-13T23:59:59Z. 3) Theo dõi luồng xử lý tại `NotificationEventProcessor` / `RabbitMqNotificationWorker` (hoặc Importer/EmailDispatcher). 4) Truy vấn lại SQL (`Notifications`, `NotificationRecipients`, `ImportMarkers`) và đối chiếu spy: Đối chiếu tập người nhận VIP, nội dung nhãn loại cuộc thi, `TargetUrl` và `EventKey`. 5) Xác nhận hành vi ACK/NACK/DLQ và tính lũy đẳng khi phát lại cùng sự kiện; lưu log đã che PII. |
| 7 | **Dữ liệu để kiểm thử** | RoutingKey: `contest.created`; Seed: Seed 2 VIP active + 1 Member hết hạn; Event: Envelope v1: ContestId=3113, ContestType='RECIPE', CreatedBy=9001, EndDate=2027-02-13T23:59:59Z. |
| 8 | **Kết quả mong đợi** | Gửi thông báo đúng tệp VIP còn hạn (loại trừ `CreatedBy`), `TargetUrl='/contests/3113'`, `EventKey='contest.created:3113:user:{uid}'`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationEventProcessor.ProcessContestCreatedAsync/GetActivePaidSubscriberIdsAsync. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 94. NOT-EVENT-0094 — Event contest.created — Biến thể thông báo mở cuộc thi #14 (TIP, Envelope v1) [NOT-EVENT-0094]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 94 |
| 2 | **ID/Mã kiểm thử** | NOT-EVENT-0094 |
| 3 | **Tên kiểm thử** | Event contest.created — Biến thể thông báo mở cuộc thi #14 (TIP, Envelope v1) [NOT-EVENT-0094] |
| 4 | **Mô tả kiểm thử** | Kiểm tra `ProcessContestCreatedAsync` thông báo cuộc thi mới độc quyền cho hội viên VIP còn hạn: Biến thể thông báo mở cuộc thi #14 (TIP, Envelope v1). |
| 5 | **Môi trường kiểm thử** | Môi trường Integration QA cô lập cho NotificationEventProcessor, RabbitMqNotificationWorker, EmailDispatcher và LegacyNotificationImporter; NotificationDbContext riêng, RabbitMQ broker/channel giả lập theo dõi ExchangeDeclare/QueueDeclare/BasicAck/BasicNack(requeue) và Dead-Letter Queue `jamesthew.notification.dead.queue`; spy cho NotificationsHub, ContestLiveHub, FCM và SMTP; không kết nối dịch vụ ngoài. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và cấu hình dữ liệu nền/stub: Seed 3 VIP active + 1 Member hết hạn. 2) Đóng gói payload sự kiện (IntegrationEventEnvelope v1 hoặc legacy JSON) và kích hoạt: RoutingKey=`contest.created`, Payload: Envelope v1: ContestId=3114, ContestType='TIP', CreatedBy=9001, EndDate=2027-02-14T23:59:59Z. 3) Theo dõi luồng xử lý tại `NotificationEventProcessor` / `RabbitMqNotificationWorker` (hoặc Importer/EmailDispatcher). 4) Truy vấn lại SQL (`Notifications`, `NotificationRecipients`, `ImportMarkers`) và đối chiếu spy: Đối chiếu tập người nhận VIP, nội dung nhãn loại cuộc thi, `TargetUrl` và `EventKey`. 5) Xác nhận hành vi ACK/NACK/DLQ và tính lũy đẳng khi phát lại cùng sự kiện; lưu log đã che PII. |
| 7 | **Dữ liệu để kiểm thử** | RoutingKey: `contest.created`; Seed: Seed 3 VIP active + 1 Member hết hạn; Event: Envelope v1: ContestId=3114, ContestType='TIP', CreatedBy=9001, EndDate=2027-02-14T23:59:59Z. |
| 8 | **Kết quả mong đợi** | Gửi thông báo đúng tệp VIP còn hạn (loại trừ `CreatedBy`), `TargetUrl='/contests/3114'`, `EventKey='contest.created:3114:user:{uid}'`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationEventProcessor.ProcessContestCreatedAsync/GetActivePaidSubscriberIdsAsync. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 95. NOT-EVENT-0095 — Event contest.created — Biến thể thông báo mở cuộc thi #15 (RECIPE, Envelope v1) [NOT-EVENT-0095]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 95 |
| 2 | **ID/Mã kiểm thử** | NOT-EVENT-0095 |
| 3 | **Tên kiểm thử** | Event contest.created — Biến thể thông báo mở cuộc thi #15 (RECIPE, Envelope v1) [NOT-EVENT-0095] |
| 4 | **Mô tả kiểm thử** | Kiểm tra `ProcessContestCreatedAsync` thông báo cuộc thi mới độc quyền cho hội viên VIP còn hạn: Biến thể thông báo mở cuộc thi #15 (RECIPE, Envelope v1). |
| 5 | **Môi trường kiểm thử** | Môi trường Integration QA cô lập cho NotificationEventProcessor, RabbitMqNotificationWorker, EmailDispatcher và LegacyNotificationImporter; NotificationDbContext riêng, RabbitMQ broker/channel giả lập theo dõi ExchangeDeclare/QueueDeclare/BasicAck/BasicNack(requeue) và Dead-Letter Queue `jamesthew.notification.dead.queue`; spy cho NotificationsHub, ContestLiveHub, FCM và SMTP; không kết nối dịch vụ ngoài. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và cấu hình dữ liệu nền/stub: Seed 4 VIP active + 1 Member hết hạn. 2) Đóng gói payload sự kiện (IntegrationEventEnvelope v1 hoặc legacy JSON) và kích hoạt: RoutingKey=`contest.created`, Payload: Envelope v1: ContestId=3115, ContestType='RECIPE', CreatedBy=1, EndDate=2027-02-15T23:59:59Z. 3) Theo dõi luồng xử lý tại `NotificationEventProcessor` / `RabbitMqNotificationWorker` (hoặc Importer/EmailDispatcher). 4) Truy vấn lại SQL (`Notifications`, `NotificationRecipients`, `ImportMarkers`) và đối chiếu spy: Đối chiếu tập người nhận VIP, nội dung nhãn loại cuộc thi, `TargetUrl` và `EventKey`. 5) Xác nhận hành vi ACK/NACK/DLQ và tính lũy đẳng khi phát lại cùng sự kiện; lưu log đã che PII. |
| 7 | **Dữ liệu để kiểm thử** | RoutingKey: `contest.created`; Seed: Seed 4 VIP active + 1 Member hết hạn; Event: Envelope v1: ContestId=3115, ContestType='RECIPE', CreatedBy=1, EndDate=2027-02-15T23:59:59Z. |
| 8 | **Kết quả mong đợi** | Gửi thông báo đúng tệp VIP còn hạn (loại trừ `CreatedBy`), `TargetUrl='/contests/3115'`, `EventKey='contest.created:3115:user:{uid}'`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationEventProcessor.ProcessContestCreatedAsync/GetActivePaidSubscriberIdsAsync. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 96. NOT-EVENT-0096 — Event contest.created — Biến thể thông báo mở cuộc thi #16 (TIP, Direct JSON) [NOT-EVENT-0096]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 96 |
| 2 | **ID/Mã kiểm thử** | NOT-EVENT-0096 |
| 3 | **Tên kiểm thử** | Event contest.created — Biến thể thông báo mở cuộc thi #16 (TIP, Direct JSON) [NOT-EVENT-0096] |
| 4 | **Mô tả kiểm thử** | Kiểm tra `ProcessContestCreatedAsync` thông báo cuộc thi mới độc quyền cho hội viên VIP còn hạn: Biến thể thông báo mở cuộc thi #16 (TIP, Direct JSON). |
| 5 | **Môi trường kiểm thử** | Môi trường Integration QA cô lập cho NotificationEventProcessor, RabbitMqNotificationWorker, EmailDispatcher và LegacyNotificationImporter; NotificationDbContext riêng, RabbitMQ broker/channel giả lập theo dõi ExchangeDeclare/QueueDeclare/BasicAck/BasicNack(requeue) và Dead-Letter Queue `jamesthew.notification.dead.queue`; spy cho NotificationsHub, ContestLiveHub, FCM và SMTP; không kết nối dịch vụ ngoài. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và cấu hình dữ liệu nền/stub: Seed 1 VIP active + 1 Member hết hạn. 2) Đóng gói payload sự kiện (IntegrationEventEnvelope v1 hoặc legacy JSON) và kích hoạt: RoutingKey=`contest.created`, Payload: Direct JSON: ContestId=3116, ContestType='TIP', CreatedBy=9001, EndDate=2027-02-16T23:59:59Z. 3) Theo dõi luồng xử lý tại `NotificationEventProcessor` / `RabbitMqNotificationWorker` (hoặc Importer/EmailDispatcher). 4) Truy vấn lại SQL (`Notifications`, `NotificationRecipients`, `ImportMarkers`) và đối chiếu spy: Đối chiếu tập người nhận VIP, nội dung nhãn loại cuộc thi, `TargetUrl` và `EventKey`. 5) Xác nhận hành vi ACK/NACK/DLQ và tính lũy đẳng khi phát lại cùng sự kiện; lưu log đã che PII. |
| 7 | **Dữ liệu để kiểm thử** | RoutingKey: `contest.created`; Seed: Seed 1 VIP active + 1 Member hết hạn; Event: Direct JSON: ContestId=3116, ContestType='TIP', CreatedBy=9001, EndDate=2027-02-16T23:59:59Z. |
| 8 | **Kết quả mong đợi** | Gửi thông báo đúng tệp VIP còn hạn (loại trừ `CreatedBy`), `TargetUrl='/contests/3116'`, `EventKey='contest.created:3116:user:{uid}'`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationEventProcessor.ProcessContestCreatedAsync/GetActivePaidSubscriberIdsAsync. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 97. NOT-EVENT-0097 — Event contest.created — Biến thể thông báo mở cuộc thi #17 (RECIPE, Direct JSON) [NOT-EVENT-0097]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 97 |
| 2 | **ID/Mã kiểm thử** | NOT-EVENT-0097 |
| 3 | **Tên kiểm thử** | Event contest.created — Biến thể thông báo mở cuộc thi #17 (RECIPE, Direct JSON) [NOT-EVENT-0097] |
| 4 | **Mô tả kiểm thử** | Kiểm tra `ProcessContestCreatedAsync` thông báo cuộc thi mới độc quyền cho hội viên VIP còn hạn: Biến thể thông báo mở cuộc thi #17 (RECIPE, Direct JSON). |
| 5 | **Môi trường kiểm thử** | Môi trường Integration QA cô lập cho NotificationEventProcessor, RabbitMqNotificationWorker, EmailDispatcher và LegacyNotificationImporter; NotificationDbContext riêng, RabbitMQ broker/channel giả lập theo dõi ExchangeDeclare/QueueDeclare/BasicAck/BasicNack(requeue) và Dead-Letter Queue `jamesthew.notification.dead.queue`; spy cho NotificationsHub, ContestLiveHub, FCM và SMTP; không kết nối dịch vụ ngoài. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và cấu hình dữ liệu nền/stub: Seed 2 VIP active + 1 Member hết hạn. 2) Đóng gói payload sự kiện (IntegrationEventEnvelope v1 hoặc legacy JSON) và kích hoạt: RoutingKey=`contest.created`, Payload: Direct JSON: ContestId=3117, ContestType='RECIPE', CreatedBy=9001, EndDate=2027-02-17T23:59:59Z. 3) Theo dõi luồng xử lý tại `NotificationEventProcessor` / `RabbitMqNotificationWorker` (hoặc Importer/EmailDispatcher). 4) Truy vấn lại SQL (`Notifications`, `NotificationRecipients`, `ImportMarkers`) và đối chiếu spy: Đối chiếu tập người nhận VIP, nội dung nhãn loại cuộc thi, `TargetUrl` và `EventKey`. 5) Xác nhận hành vi ACK/NACK/DLQ và tính lũy đẳng khi phát lại cùng sự kiện; lưu log đã che PII. |
| 7 | **Dữ liệu để kiểm thử** | RoutingKey: `contest.created`; Seed: Seed 2 VIP active + 1 Member hết hạn; Event: Direct JSON: ContestId=3117, ContestType='RECIPE', CreatedBy=9001, EndDate=2027-02-17T23:59:59Z. |
| 8 | **Kết quả mong đợi** | Gửi thông báo đúng tệp VIP còn hạn (loại trừ `CreatedBy`), `TargetUrl='/contests/3117'`, `EventKey='contest.created:3117:user:{uid}'`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationEventProcessor.ProcessContestCreatedAsync/GetActivePaidSubscriberIdsAsync. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 98. NOT-EVENT-0098 — Event contest.created — Biến thể thông báo mở cuộc thi #18 (TIP, Direct JSON) [NOT-EVENT-0098]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 98 |
| 2 | **ID/Mã kiểm thử** | NOT-EVENT-0098 |
| 3 | **Tên kiểm thử** | Event contest.created — Biến thể thông báo mở cuộc thi #18 (TIP, Direct JSON) [NOT-EVENT-0098] |
| 4 | **Mô tả kiểm thử** | Kiểm tra `ProcessContestCreatedAsync` thông báo cuộc thi mới độc quyền cho hội viên VIP còn hạn: Biến thể thông báo mở cuộc thi #18 (TIP, Direct JSON). |
| 5 | **Môi trường kiểm thử** | Môi trường Integration QA cô lập cho NotificationEventProcessor, RabbitMqNotificationWorker, EmailDispatcher và LegacyNotificationImporter; NotificationDbContext riêng, RabbitMQ broker/channel giả lập theo dõi ExchangeDeclare/QueueDeclare/BasicAck/BasicNack(requeue) và Dead-Letter Queue `jamesthew.notification.dead.queue`; spy cho NotificationsHub, ContestLiveHub, FCM và SMTP; không kết nối dịch vụ ngoài. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và cấu hình dữ liệu nền/stub: Seed 3 VIP active + 1 Member hết hạn. 2) Đóng gói payload sự kiện (IntegrationEventEnvelope v1 hoặc legacy JSON) và kích hoạt: RoutingKey=`contest.created`, Payload: Direct JSON: ContestId=3118, ContestType='TIP', CreatedBy=1, EndDate=2027-02-18T23:59:59Z. 3) Theo dõi luồng xử lý tại `NotificationEventProcessor` / `RabbitMqNotificationWorker` (hoặc Importer/EmailDispatcher). 4) Truy vấn lại SQL (`Notifications`, `NotificationRecipients`, `ImportMarkers`) và đối chiếu spy: Đối chiếu tập người nhận VIP, nội dung nhãn loại cuộc thi, `TargetUrl` và `EventKey`. 5) Xác nhận hành vi ACK/NACK/DLQ và tính lũy đẳng khi phát lại cùng sự kiện; lưu log đã che PII. |
| 7 | **Dữ liệu để kiểm thử** | RoutingKey: `contest.created`; Seed: Seed 3 VIP active + 1 Member hết hạn; Event: Direct JSON: ContestId=3118, ContestType='TIP', CreatedBy=1, EndDate=2027-02-18T23:59:59Z. |
| 8 | **Kết quả mong đợi** | Gửi thông báo đúng tệp VIP còn hạn (loại trừ `CreatedBy`), `TargetUrl='/contests/3118'`, `EventKey='contest.created:3118:user:{uid}'`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationEventProcessor.ProcessContestCreatedAsync/GetActivePaidSubscriberIdsAsync. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 99. NOT-EVENT-0099 — Event contest.created — Biến thể thông báo mở cuộc thi #19 (RECIPE, Direct JSON) [NOT-EVENT-0099]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 99 |
| 2 | **ID/Mã kiểm thử** | NOT-EVENT-0099 |
| 3 | **Tên kiểm thử** | Event contest.created — Biến thể thông báo mở cuộc thi #19 (RECIPE, Direct JSON) [NOT-EVENT-0099] |
| 4 | **Mô tả kiểm thử** | Kiểm tra `ProcessContestCreatedAsync` thông báo cuộc thi mới độc quyền cho hội viên VIP còn hạn: Biến thể thông báo mở cuộc thi #19 (RECIPE, Direct JSON). |
| 5 | **Môi trường kiểm thử** | Môi trường Integration QA cô lập cho NotificationEventProcessor, RabbitMqNotificationWorker, EmailDispatcher và LegacyNotificationImporter; NotificationDbContext riêng, RabbitMQ broker/channel giả lập theo dõi ExchangeDeclare/QueueDeclare/BasicAck/BasicNack(requeue) và Dead-Letter Queue `jamesthew.notification.dead.queue`; spy cho NotificationsHub, ContestLiveHub, FCM và SMTP; không kết nối dịch vụ ngoài. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và cấu hình dữ liệu nền/stub: Seed 4 VIP active + 1 Member hết hạn. 2) Đóng gói payload sự kiện (IntegrationEventEnvelope v1 hoặc legacy JSON) và kích hoạt: RoutingKey=`contest.created`, Payload: Direct JSON: ContestId=3119, ContestType='RECIPE', CreatedBy=9001, EndDate=2027-02-19T23:59:59Z. 3) Theo dõi luồng xử lý tại `NotificationEventProcessor` / `RabbitMqNotificationWorker` (hoặc Importer/EmailDispatcher). 4) Truy vấn lại SQL (`Notifications`, `NotificationRecipients`, `ImportMarkers`) và đối chiếu spy: Đối chiếu tập người nhận VIP, nội dung nhãn loại cuộc thi, `TargetUrl` và `EventKey`. 5) Xác nhận hành vi ACK/NACK/DLQ và tính lũy đẳng khi phát lại cùng sự kiện; lưu log đã che PII. |
| 7 | **Dữ liệu để kiểm thử** | RoutingKey: `contest.created`; Seed: Seed 4 VIP active + 1 Member hết hạn; Event: Direct JSON: ContestId=3119, ContestType='RECIPE', CreatedBy=9001, EndDate=2027-02-19T23:59:59Z. |
| 8 | **Kết quả mong đợi** | Gửi thông báo đúng tệp VIP còn hạn (loại trừ `CreatedBy`), `TargetUrl='/contests/3119'`, `EventKey='contest.created:3119:user:{uid}'`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationEventProcessor.ProcessContestCreatedAsync/GetActivePaidSubscriberIdsAsync. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 100. NOT-EVENT-0100 — Event contest.created — Biến thể thông báo mở cuộc thi #20 (TIP, Direct JSON) [NOT-EVENT-0100]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 100 |
| 2 | **ID/Mã kiểm thử** | NOT-EVENT-0100 |
| 3 | **Tên kiểm thử** | Event contest.created — Biến thể thông báo mở cuộc thi #20 (TIP, Direct JSON) [NOT-EVENT-0100] |
| 4 | **Mô tả kiểm thử** | Kiểm tra `ProcessContestCreatedAsync` thông báo cuộc thi mới độc quyền cho hội viên VIP còn hạn: Biến thể thông báo mở cuộc thi #20 (TIP, Direct JSON). |
| 5 | **Môi trường kiểm thử** | Môi trường Integration QA cô lập cho NotificationEventProcessor, RabbitMqNotificationWorker, EmailDispatcher và LegacyNotificationImporter; NotificationDbContext riêng, RabbitMQ broker/channel giả lập theo dõi ExchangeDeclare/QueueDeclare/BasicAck/BasicNack(requeue) và Dead-Letter Queue `jamesthew.notification.dead.queue`; spy cho NotificationsHub, ContestLiveHub, FCM và SMTP; không kết nối dịch vụ ngoài. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và cấu hình dữ liệu nền/stub: Seed 1 VIP active + 1 Member hết hạn. 2) Đóng gói payload sự kiện (IntegrationEventEnvelope v1 hoặc legacy JSON) và kích hoạt: RoutingKey=`contest.created`, Payload: Direct JSON: ContestId=3120, ContestType='TIP', CreatedBy=9001, EndDate=2027-02-20T23:59:59Z. 3) Theo dõi luồng xử lý tại `NotificationEventProcessor` / `RabbitMqNotificationWorker` (hoặc Importer/EmailDispatcher). 4) Truy vấn lại SQL (`Notifications`, `NotificationRecipients`, `ImportMarkers`) và đối chiếu spy: Đối chiếu tập người nhận VIP, nội dung nhãn loại cuộc thi, `TargetUrl` và `EventKey`. 5) Xác nhận hành vi ACK/NACK/DLQ và tính lũy đẳng khi phát lại cùng sự kiện; lưu log đã che PII. |
| 7 | **Dữ liệu để kiểm thử** | RoutingKey: `contest.created`; Seed: Seed 1 VIP active + 1 Member hết hạn; Event: Direct JSON: ContestId=3120, ContestType='TIP', CreatedBy=9001, EndDate=2027-02-20T23:59:59Z. |
| 8 | **Kết quả mong đợi** | Gửi thông báo đúng tệp VIP còn hạn (loại trừ `CreatedBy`), `TargetUrl='/contests/3120'`, `EventKey='contest.created:3120:user:{uid}'`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationEventProcessor.ProcessContestCreatedAsync/GetActivePaidSubscriberIdsAsync. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 101. NOT-EVENT-0101 — Event contest.created — Biến thể thông báo mở cuộc thi #21 (RECIPE, Direct JSON) [NOT-EVENT-0101]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 101 |
| 2 | **ID/Mã kiểm thử** | NOT-EVENT-0101 |
| 3 | **Tên kiểm thử** | Event contest.created — Biến thể thông báo mở cuộc thi #21 (RECIPE, Direct JSON) [NOT-EVENT-0101] |
| 4 | **Mô tả kiểm thử** | Kiểm tra `ProcessContestCreatedAsync` thông báo cuộc thi mới độc quyền cho hội viên VIP còn hạn: Biến thể thông báo mở cuộc thi #21 (RECIPE, Direct JSON). |
| 5 | **Môi trường kiểm thử** | Môi trường Integration QA cô lập cho NotificationEventProcessor, RabbitMqNotificationWorker, EmailDispatcher và LegacyNotificationImporter; NotificationDbContext riêng, RabbitMQ broker/channel giả lập theo dõi ExchangeDeclare/QueueDeclare/BasicAck/BasicNack(requeue) và Dead-Letter Queue `jamesthew.notification.dead.queue`; spy cho NotificationsHub, ContestLiveHub, FCM và SMTP; không kết nối dịch vụ ngoài. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và cấu hình dữ liệu nền/stub: Seed 2 VIP active + 1 Member hết hạn. 2) Đóng gói payload sự kiện (IntegrationEventEnvelope v1 hoặc legacy JSON) và kích hoạt: RoutingKey=`contest.created`, Payload: Direct JSON: ContestId=3121, ContestType='RECIPE', CreatedBy=1, EndDate=2027-02-21T23:59:59Z. 3) Theo dõi luồng xử lý tại `NotificationEventProcessor` / `RabbitMqNotificationWorker` (hoặc Importer/EmailDispatcher). 4) Truy vấn lại SQL (`Notifications`, `NotificationRecipients`, `ImportMarkers`) và đối chiếu spy: Đối chiếu tập người nhận VIP, nội dung nhãn loại cuộc thi, `TargetUrl` và `EventKey`. 5) Xác nhận hành vi ACK/NACK/DLQ và tính lũy đẳng khi phát lại cùng sự kiện; lưu log đã che PII. |
| 7 | **Dữ liệu để kiểm thử** | RoutingKey: `contest.created`; Seed: Seed 2 VIP active + 1 Member hết hạn; Event: Direct JSON: ContestId=3121, ContestType='RECIPE', CreatedBy=1, EndDate=2027-02-21T23:59:59Z. |
| 8 | **Kết quả mong đợi** | Gửi thông báo đúng tệp VIP còn hạn (loại trừ `CreatedBy`), `TargetUrl='/contests/3121'`, `EventKey='contest.created:3121:user:{uid}'`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationEventProcessor.ProcessContestCreatedAsync/GetActivePaidSubscriberIdsAsync. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 102. NOT-EVENT-0102 — Event contest.created — Biến thể thông báo mở cuộc thi #22 (TIP, Direct JSON) [NOT-EVENT-0102]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 102 |
| 2 | **ID/Mã kiểm thử** | NOT-EVENT-0102 |
| 3 | **Tên kiểm thử** | Event contest.created — Biến thể thông báo mở cuộc thi #22 (TIP, Direct JSON) [NOT-EVENT-0102] |
| 4 | **Mô tả kiểm thử** | Kiểm tra `ProcessContestCreatedAsync` thông báo cuộc thi mới độc quyền cho hội viên VIP còn hạn: Biến thể thông báo mở cuộc thi #22 (TIP, Direct JSON). |
| 5 | **Môi trường kiểm thử** | Môi trường Integration QA cô lập cho NotificationEventProcessor, RabbitMqNotificationWorker, EmailDispatcher và LegacyNotificationImporter; NotificationDbContext riêng, RabbitMQ broker/channel giả lập theo dõi ExchangeDeclare/QueueDeclare/BasicAck/BasicNack(requeue) và Dead-Letter Queue `jamesthew.notification.dead.queue`; spy cho NotificationsHub, ContestLiveHub, FCM và SMTP; không kết nối dịch vụ ngoài. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và cấu hình dữ liệu nền/stub: Seed 3 VIP active + 1 Member hết hạn. 2) Đóng gói payload sự kiện (IntegrationEventEnvelope v1 hoặc legacy JSON) và kích hoạt: RoutingKey=`contest.created`, Payload: Direct JSON: ContestId=3122, ContestType='TIP', CreatedBy=9001, EndDate=2027-02-22T23:59:59Z. 3) Theo dõi luồng xử lý tại `NotificationEventProcessor` / `RabbitMqNotificationWorker` (hoặc Importer/EmailDispatcher). 4) Truy vấn lại SQL (`Notifications`, `NotificationRecipients`, `ImportMarkers`) và đối chiếu spy: Đối chiếu tập người nhận VIP, nội dung nhãn loại cuộc thi, `TargetUrl` và `EventKey`. 5) Xác nhận hành vi ACK/NACK/DLQ và tính lũy đẳng khi phát lại cùng sự kiện; lưu log đã che PII. |
| 7 | **Dữ liệu để kiểm thử** | RoutingKey: `contest.created`; Seed: Seed 3 VIP active + 1 Member hết hạn; Event: Direct JSON: ContestId=3122, ContestType='TIP', CreatedBy=9001, EndDate=2027-02-22T23:59:59Z. |
| 8 | **Kết quả mong đợi** | Gửi thông báo đúng tệp VIP còn hạn (loại trừ `CreatedBy`), `TargetUrl='/contests/3122'`, `EventKey='contest.created:3122:user:{uid}'`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationEventProcessor.ProcessContestCreatedAsync/GetActivePaidSubscriberIdsAsync. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 103. NOT-EVENT-0103 — Event contest.created — Biến thể thông báo mở cuộc thi #23 (RECIPE, Direct JSON) [NOT-EVENT-0103]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 103 |
| 2 | **ID/Mã kiểm thử** | NOT-EVENT-0103 |
| 3 | **Tên kiểm thử** | Event contest.created — Biến thể thông báo mở cuộc thi #23 (RECIPE, Direct JSON) [NOT-EVENT-0103] |
| 4 | **Mô tả kiểm thử** | Kiểm tra `ProcessContestCreatedAsync` thông báo cuộc thi mới độc quyền cho hội viên VIP còn hạn: Biến thể thông báo mở cuộc thi #23 (RECIPE, Direct JSON). |
| 5 | **Môi trường kiểm thử** | Môi trường Integration QA cô lập cho NotificationEventProcessor, RabbitMqNotificationWorker, EmailDispatcher và LegacyNotificationImporter; NotificationDbContext riêng, RabbitMQ broker/channel giả lập theo dõi ExchangeDeclare/QueueDeclare/BasicAck/BasicNack(requeue) và Dead-Letter Queue `jamesthew.notification.dead.queue`; spy cho NotificationsHub, ContestLiveHub, FCM và SMTP; không kết nối dịch vụ ngoài. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và cấu hình dữ liệu nền/stub: Seed 4 VIP active + 1 Member hết hạn. 2) Đóng gói payload sự kiện (IntegrationEventEnvelope v1 hoặc legacy JSON) và kích hoạt: RoutingKey=`contest.created`, Payload: Direct JSON: ContestId=3123, ContestType='RECIPE', CreatedBy=9001, EndDate=2027-02-23T23:59:59Z. 3) Theo dõi luồng xử lý tại `NotificationEventProcessor` / `RabbitMqNotificationWorker` (hoặc Importer/EmailDispatcher). 4) Truy vấn lại SQL (`Notifications`, `NotificationRecipients`, `ImportMarkers`) và đối chiếu spy: Đối chiếu tập người nhận VIP, nội dung nhãn loại cuộc thi, `TargetUrl` và `EventKey`. 5) Xác nhận hành vi ACK/NACK/DLQ và tính lũy đẳng khi phát lại cùng sự kiện; lưu log đã che PII. |
| 7 | **Dữ liệu để kiểm thử** | RoutingKey: `contest.created`; Seed: Seed 4 VIP active + 1 Member hết hạn; Event: Direct JSON: ContestId=3123, ContestType='RECIPE', CreatedBy=9001, EndDate=2027-02-23T23:59:59Z. |
| 8 | **Kết quả mong đợi** | Gửi thông báo đúng tệp VIP còn hạn (loại trừ `CreatedBy`), `TargetUrl='/contests/3123'`, `EventKey='contest.created:3123:user:{uid}'`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationEventProcessor.ProcessContestCreatedAsync/GetActivePaidSubscriberIdsAsync. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 104. NOT-EVENT-0104 — Event contest.created — Biến thể thông báo mở cuộc thi #24 (TIP, Direct JSON) [NOT-EVENT-0104]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 104 |
| 2 | **ID/Mã kiểm thử** | NOT-EVENT-0104 |
| 3 | **Tên kiểm thử** | Event contest.created — Biến thể thông báo mở cuộc thi #24 (TIP, Direct JSON) [NOT-EVENT-0104] |
| 4 | **Mô tả kiểm thử** | Kiểm tra `ProcessContestCreatedAsync` thông báo cuộc thi mới độc quyền cho hội viên VIP còn hạn: Biến thể thông báo mở cuộc thi #24 (TIP, Direct JSON). |
| 5 | **Môi trường kiểm thử** | Môi trường Integration QA cô lập cho NotificationEventProcessor, RabbitMqNotificationWorker, EmailDispatcher và LegacyNotificationImporter; NotificationDbContext riêng, RabbitMQ broker/channel giả lập theo dõi ExchangeDeclare/QueueDeclare/BasicAck/BasicNack(requeue) và Dead-Letter Queue `jamesthew.notification.dead.queue`; spy cho NotificationsHub, ContestLiveHub, FCM và SMTP; không kết nối dịch vụ ngoài. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và cấu hình dữ liệu nền/stub: Seed 1 VIP active + 1 Member hết hạn. 2) Đóng gói payload sự kiện (IntegrationEventEnvelope v1 hoặc legacy JSON) và kích hoạt: RoutingKey=`contest.created`, Payload: Direct JSON: ContestId=3124, ContestType='TIP', CreatedBy=1, EndDate=2027-02-24T23:59:59Z. 3) Theo dõi luồng xử lý tại `NotificationEventProcessor` / `RabbitMqNotificationWorker` (hoặc Importer/EmailDispatcher). 4) Truy vấn lại SQL (`Notifications`, `NotificationRecipients`, `ImportMarkers`) và đối chiếu spy: Đối chiếu tập người nhận VIP, nội dung nhãn loại cuộc thi, `TargetUrl` và `EventKey`. 5) Xác nhận hành vi ACK/NACK/DLQ và tính lũy đẳng khi phát lại cùng sự kiện; lưu log đã che PII. |
| 7 | **Dữ liệu để kiểm thử** | RoutingKey: `contest.created`; Seed: Seed 1 VIP active + 1 Member hết hạn; Event: Direct JSON: ContestId=3124, ContestType='TIP', CreatedBy=1, EndDate=2027-02-24T23:59:59Z. |
| 8 | **Kết quả mong đợi** | Gửi thông báo đúng tệp VIP còn hạn (loại trừ `CreatedBy`), `TargetUrl='/contests/3124'`, `EventKey='contest.created:3124:user:{uid}'`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationEventProcessor.ProcessContestCreatedAsync/GetActivePaidSubscriberIdsAsync. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 105. NOT-EVENT-0105 — Event contest.created — Biến thể thông báo mở cuộc thi #25 (RECIPE, Direct JSON) [NOT-EVENT-0105]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 105 |
| 2 | **ID/Mã kiểm thử** | NOT-EVENT-0105 |
| 3 | **Tên kiểm thử** | Event contest.created — Biến thể thông báo mở cuộc thi #25 (RECIPE, Direct JSON) [NOT-EVENT-0105] |
| 4 | **Mô tả kiểm thử** | Kiểm tra `ProcessContestCreatedAsync` thông báo cuộc thi mới độc quyền cho hội viên VIP còn hạn: Biến thể thông báo mở cuộc thi #25 (RECIPE, Direct JSON). |
| 5 | **Môi trường kiểm thử** | Môi trường Integration QA cô lập cho NotificationEventProcessor, RabbitMqNotificationWorker, EmailDispatcher và LegacyNotificationImporter; NotificationDbContext riêng, RabbitMQ broker/channel giả lập theo dõi ExchangeDeclare/QueueDeclare/BasicAck/BasicNack(requeue) và Dead-Letter Queue `jamesthew.notification.dead.queue`; spy cho NotificationsHub, ContestLiveHub, FCM và SMTP; không kết nối dịch vụ ngoài. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và cấu hình dữ liệu nền/stub: Seed 2 VIP active + 1 Member hết hạn. 2) Đóng gói payload sự kiện (IntegrationEventEnvelope v1 hoặc legacy JSON) và kích hoạt: RoutingKey=`contest.created`, Payload: Direct JSON: ContestId=3125, ContestType='RECIPE', CreatedBy=9001, EndDate=2027-02-25T23:59:59Z. 3) Theo dõi luồng xử lý tại `NotificationEventProcessor` / `RabbitMqNotificationWorker` (hoặc Importer/EmailDispatcher). 4) Truy vấn lại SQL (`Notifications`, `NotificationRecipients`, `ImportMarkers`) và đối chiếu spy: Đối chiếu tập người nhận VIP, nội dung nhãn loại cuộc thi, `TargetUrl` và `EventKey`. 5) Xác nhận hành vi ACK/NACK/DLQ và tính lũy đẳng khi phát lại cùng sự kiện; lưu log đã che PII. |
| 7 | **Dữ liệu để kiểm thử** | RoutingKey: `contest.created`; Seed: Seed 2 VIP active + 1 Member hết hạn; Event: Direct JSON: ContestId=3125, ContestType='RECIPE', CreatedBy=9001, EndDate=2027-02-25T23:59:59Z. |
| 8 | **Kết quả mong đợi** | Gửi thông báo đúng tệp VIP còn hạn (loại trừ `CreatedBy`), `TargetUrl='/contests/3125'`, `EventKey='contest.created:3125:user:{uid}'`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationEventProcessor.ProcessContestCreatedAsync/GetActivePaidSubscriberIdsAsync. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 106. NOT-EVENT-0106 — Event contest.announced — Người thắng cuộc là VIP còn hạn nhận ĐỒNG THỜI 2 thông báo in-app (thông báo chung + vinh danh riêng) kèm Email [NOT-EVENT-0106]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 106 |
| 2 | **ID/Mã kiểm thử** | NOT-EVENT-0106 |
| 3 | **Tên kiểm thử** | Event contest.announced — Người thắng cuộc là VIP còn hạn nhận ĐỒNG THỜI 2 thông báo in-app (thông báo chung + vinh danh riêng) kèm Email [NOT-EVENT-0106] |
| 4 | **Mô tả kiểm thử** | Xác minh `ProcessContestWinnerAsync` phát thông báo toàn tệp VIP, vinh danh nhà vô địch và gửi email giải thưởng: Người thắng cuộc là VIP còn hạn nhận ĐỒNG THỜI 2 thông báo in-app (thông báo chung + vinh danh riêng) kèm Email. |
| 5 | **Môi trường kiểm thử** | Môi trường Integration QA cô lập cho NotificationEventProcessor, RabbitMqNotificationWorker, EmailDispatcher và LegacyNotificationImporter; NotificationDbContext riêng, RabbitMQ broker/channel giả lập theo dõi ExchangeDeclare/QueueDeclare/BasicAck/BasicNack(requeue) và Dead-Letter Queue `jamesthew.notification.dead.queue`; spy cho NotificationsHub, ContestLiveHub, FCM và SMTP; không kết nối dịch vụ ngoài. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và cấu hình dữ liệu nền/stub: Seed User 1 (VIP active) và User 2 (VIP active). 2) Đóng gói payload sự kiện (IntegrationEventEnvelope v1 hoặc legacy JSON) và kích hoạt: RoutingKey=`contest.announced`, Payload: ContestId=3001, WinnerEntryId=4001, WinnerUserId=1, WinnerName='An', WinnerEmail='an@example.test', ContestTitle='Autumn Tart', PrizeDetails='Golden Knife'. 3) Theo dõi luồng xử lý tại `NotificationEventProcessor` / `RabbitMqNotificationWorker` (hoặc Importer/EmailDispatcher). 4) Truy vấn lại SQL (`Notifications`, `NotificationRecipients`, `ImportMarkers`) và đối chiếu spy: Kiểm tra số dòng `:user:` và `:winner:` trong `Notifications` cùng lượt gọi `SendContestWinnerAsync`. 5) Xác nhận hành vi ACK/NACK/DLQ và tính lũy đẳng khi phát lại cùng sự kiện; lưu log đã che PII. |
| 7 | **Dữ liệu để kiểm thử** | RoutingKey: `contest.announced`; Seed: Seed User 1 (VIP active) và User 2 (VIP active); Event: ContestId=3001, WinnerEntryId=4001, WinnerUserId=1, WinnerName='An', WinnerEmail='an@example.test', ContestTitle='Autumn Tart', PrizeDetails='Golden Knife'. |
| 8 | **Kết quả mong đợi** | Tạo 3 dòng `Notifications`: User 2 nhận 1 dòng `'A new culinary contest champion has been crowned'`; User 1 nhận cả dòng chung (`:user:1`) LẪN dòng `'Grand Champion Honors!'` (`:winner:1`); gửi 1 email chúc mừng tới `'an@example.test'`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationEventProcessor.ProcessContestWinnerAsync; EmailDispatcher.SendContestWinnerAsync. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 107. NOT-EVENT-0107 — Event contest.announced — Người thắng cuộc là Khách vãng lai (WinnerUserId = null) -> VIP nhận thông báo chung, khách nhận Email chúc mừng [NOT-EVENT-0107]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 107 |
| 2 | **ID/Mã kiểm thử** | NOT-EVENT-0107 |
| 3 | **Tên kiểm thử** | Event contest.announced — Người thắng cuộc là Khách vãng lai (WinnerUserId = null) -> VIP nhận thông báo chung, khách nhận Email chúc mừng [NOT-EVENT-0107] |
| 4 | **Mô tả kiểm thử** | Xác minh `ProcessContestWinnerAsync` phát thông báo toàn tệp VIP, vinh danh nhà vô địch và gửi email giải thưởng: Người thắng cuộc là Khách vãng lai (WinnerUserId = null) -> VIP nhận thông báo chung, khách nhận Email chúc mừng. |
| 5 | **Môi trường kiểm thử** | Môi trường Integration QA cô lập cho NotificationEventProcessor, RabbitMqNotificationWorker, EmailDispatcher và LegacyNotificationImporter; NotificationDbContext riêng, RabbitMQ broker/channel giả lập theo dõi ExchangeDeclare/QueueDeclare/BasicAck/BasicNack(requeue) và Dead-Letter Queue `jamesthew.notification.dead.queue`; spy cho NotificationsHub, ContestLiveHub, FCM và SMTP; không kết nối dịch vụ ngoài. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và cấu hình dữ liệu nền/stub: Seed User 1 (VIP active). 2) Đóng gói payload sự kiện (IntegrationEventEnvelope v1 hoặc legacy JSON) và kích hoạt: RoutingKey=`contest.announced`, Payload: ContestId=3001, WinnerEntryId=4002, WinnerUserId=null, WinnerName='Guest Chef', WinnerEmail='guest@example.test'. 3) Theo dõi luồng xử lý tại `NotificationEventProcessor` / `RabbitMqNotificationWorker` (hoặc Importer/EmailDispatcher). 4) Truy vấn lại SQL (`Notifications`, `NotificationRecipients`, `ImportMarkers`) và đối chiếu spy: Kiểm tra số dòng `:user:` và `:winner:` trong `Notifications` cùng lượt gọi `SendContestWinnerAsync`. 5) Xác nhận hành vi ACK/NACK/DLQ và tính lũy đẳng khi phát lại cùng sự kiện; lưu log đã che PII. |
| 7 | **Dữ liệu để kiểm thử** | RoutingKey: `contest.announced`; Seed: Seed User 1 (VIP active); Event: ContestId=3001, WinnerEntryId=4002, WinnerUserId=null, WinnerName='Guest Chef', WinnerEmail='guest@example.test'. |
| 8 | **Kết quả mong đợi** | User 1 nhận 1 thông báo chung (`:user:1`), không có dòng `:winner:*` trong DB; SMTP vẫn gửi 1 email chúc mừng tới `'guest@example.test'`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationEventProcessor.ProcessContestWinnerAsync; EmailDispatcher.SendContestWinnerAsync. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 108. NOT-EVENT-0108 — Event contest.announced — Người thắng cuộc là Member đã hết hạn VIP -> vẫn nhận Email chúc mừng nhưng không sinh dòng `:winner:` theo điều kiện code [NOT-EVENT-0108]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 108 |
| 2 | **ID/Mã kiểm thử** | NOT-EVENT-0108 |
| 3 | **Tên kiểm thử** | Event contest.announced — Người thắng cuộc là Member đã hết hạn VIP -> vẫn nhận Email chúc mừng nhưng không sinh dòng `:winner:` theo điều kiện code [NOT-EVENT-0108] |
| 4 | **Mô tả kiểm thử** | Xác minh `ProcessContestWinnerAsync` phát thông báo toàn tệp VIP, vinh danh nhà vô địch và gửi email giải thưởng: Người thắng cuộc là Member đã hết hạn VIP -> vẫn nhận Email chúc mừng nhưng không sinh dòng `:winner:` theo điều kiện code. |
| 5 | **Môi trường kiểm thử** | Môi trường Integration QA cô lập cho NotificationEventProcessor, RabbitMqNotificationWorker, EmailDispatcher và LegacyNotificationImporter; NotificationDbContext riêng, RabbitMQ broker/channel giả lập theo dõi ExchangeDeclare/QueueDeclare/BasicAck/BasicNack(requeue) và Dead-Letter Queue `jamesthew.notification.dead.queue`; spy cho NotificationsHub, ContestLiveHub, FCM và SMTP; không kết nối dịch vụ ngoài. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và cấu hình dữ liệu nền/stub: Seed User 1 (VIP active), User 3 (`IsActive=false` expired). 2) Đóng gói payload sự kiện (IntegrationEventEnvelope v1 hoặc legacy JSON) và kích hoạt: RoutingKey=`contest.announced`, Payload: WinnerUserId=3, WinnerEmail='u3@example.test'. 3) Theo dõi luồng xử lý tại `NotificationEventProcessor` / `RabbitMqNotificationWorker` (hoặc Importer/EmailDispatcher). 4) Truy vấn lại SQL (`Notifications`, `NotificationRecipients`, `ImportMarkers`) và đối chiếu spy: Kiểm tra số dòng `:user:` và `:winner:` trong `Notifications` cùng lượt gọi `SendContestWinnerAsync`. 5) Xác nhận hành vi ACK/NACK/DLQ và tính lũy đẳng khi phát lại cùng sự kiện; lưu log đã che PII. |
| 7 | **Dữ liệu để kiểm thử** | RoutingKey: `contest.announced`; Seed: Seed User 1 (VIP active), User 3 (`IsActive=false` expired); Event: WinnerUserId=3, WinnerEmail='u3@example.test'. |
| 8 | **Kết quả mong đợi** | Chỉ User 1 nhận thông báo in-app; User 3 không nằm trong `activeSubscriberIds` nên không nhận thông báo `:winner:3`, nhưng vẫn nhận email từ `SendContestWinnerAsync`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationEventProcessor.ProcessContestWinnerAsync; EmailDispatcher.SendContestWinnerAsync. Lưu ý contract dòng 154 NotificationEventProcessor.cs: điều kiện `activeSubscriberIds.Contains(winnerUserId)` chỉ gửi in-app vinh danh nếu winner đang là VIP active. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 109. NOT-EVENT-0109 — Event contest.announced — Hệ thống có 0 VIP active khi công bố giải -> 0 thông báo in-app nhưng vẫn gửi Email cho người thắng [NOT-EVENT-0109]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 109 |
| 2 | **ID/Mã kiểm thử** | NOT-EVENT-0109 |
| 3 | **Tên kiểm thử** | Event contest.announced — Hệ thống có 0 VIP active khi công bố giải -> 0 thông báo in-app nhưng vẫn gửi Email cho người thắng [NOT-EVENT-0109] |
| 4 | **Mô tả kiểm thử** | Xác minh `ProcessContestWinnerAsync` phát thông báo toàn tệp VIP, vinh danh nhà vô địch và gửi email giải thưởng: Hệ thống có 0 VIP active khi công bố giải -> 0 thông báo in-app nhưng vẫn gửi Email cho người thắng. |
| 5 | **Môi trường kiểm thử** | Môi trường Integration QA cô lập cho NotificationEventProcessor, RabbitMqNotificationWorker, EmailDispatcher và LegacyNotificationImporter; NotificationDbContext riêng, RabbitMQ broker/channel giả lập theo dõi ExchangeDeclare/QueueDeclare/BasicAck/BasicNack(requeue) và Dead-Letter Queue `jamesthew.notification.dead.queue`; spy cho NotificationsHub, ContestLiveHub, FCM và SMTP; không kết nối dịch vụ ngoài. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và cấu hình dữ liệu nền/stub: 0 active VIP trong DB. 2) Đóng gói payload sự kiện (IntegrationEventEnvelope v1 hoặc legacy JSON) và kích hoạt: RoutingKey=`contest.announced`, Payload: WinnerUserId=null, WinnerEmail='winner@example.test'. 3) Theo dõi luồng xử lý tại `NotificationEventProcessor` / `RabbitMqNotificationWorker` (hoặc Importer/EmailDispatcher). 4) Truy vấn lại SQL (`Notifications`, `NotificationRecipients`, `ImportMarkers`) và đối chiếu spy: Kiểm tra số dòng `:user:` và `:winner:` trong `Notifications` cùng lượt gọi `SendContestWinnerAsync`. 5) Xác nhận hành vi ACK/NACK/DLQ và tính lũy đẳng khi phát lại cùng sự kiện; lưu log đã che PII. |
| 7 | **Dữ liệu để kiểm thử** | RoutingKey: `contest.announced`; Seed: 0 active VIP trong DB; Event: WinnerUserId=null, WinnerEmail='winner@example.test'. |
| 8 | **Kết quả mong đợi** | Bảng `Notifications` có 0 dòng mới; `SendContestWinnerAsync` vẫn gửi đúng 1 email cho người thắng. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationEventProcessor.ProcessContestWinnerAsync; EmailDispatcher.SendContestWinnerAsync. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 110. NOT-EVENT-0110 — Event contest.announced — WinnerEmail rỗng hoặc khoảng trắng -> bỏ qua gửi email êm ái không ném ngoại lệ [NOT-EVENT-0110]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 110 |
| 2 | **ID/Mã kiểm thử** | NOT-EVENT-0110 |
| 3 | **Tên kiểm thử** | Event contest.announced — WinnerEmail rỗng hoặc khoảng trắng -> bỏ qua gửi email êm ái không ném ngoại lệ [NOT-EVENT-0110] |
| 4 | **Mô tả kiểm thử** | Xác minh `ProcessContestWinnerAsync` phát thông báo toàn tệp VIP, vinh danh nhà vô địch và gửi email giải thưởng: WinnerEmail rỗng hoặc khoảng trắng -> bỏ qua gửi email êm ái không ném ngoại lệ. |
| 5 | **Môi trường kiểm thử** | Môi trường Integration QA cô lập cho NotificationEventProcessor, RabbitMqNotificationWorker, EmailDispatcher và LegacyNotificationImporter; NotificationDbContext riêng, RabbitMQ broker/channel giả lập theo dõi ExchangeDeclare/QueueDeclare/BasicAck/BasicNack(requeue) và Dead-Letter Queue `jamesthew.notification.dead.queue`; spy cho NotificationsHub, ContestLiveHub, FCM và SMTP; không kết nối dịch vụ ngoài. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và cấu hình dữ liệu nền/stub: Seed 1 VIP active. 2) Đóng gói payload sự kiện (IntegrationEventEnvelope v1 hoặc legacy JSON) và kích hoạt: RoutingKey=`contest.announced`, Payload: WinnerUserId=null, WinnerEmail='   '. 3) Theo dõi luồng xử lý tại `NotificationEventProcessor` / `RabbitMqNotificationWorker` (hoặc Importer/EmailDispatcher). 4) Truy vấn lại SQL (`Notifications`, `NotificationRecipients`, `ImportMarkers`) và đối chiếu spy: Kiểm tra số dòng `:user:` và `:winner:` trong `Notifications` cùng lượt gọi `SendContestWinnerAsync`. 5) Xác nhận hành vi ACK/NACK/DLQ và tính lũy đẳng khi phát lại cùng sự kiện; lưu log đã che PII. |
| 7 | **Dữ liệu để kiểm thử** | RoutingKey: `contest.announced`; Seed: Seed 1 VIP active; Event: WinnerUserId=null, WinnerEmail='   '. |
| 8 | **Kết quả mong đợi** | Thông báo in-app vẫn tạo cho VIP; `EmailDispatcher` thấy recipient rỗng nên trả `false` an toàn. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationEventProcessor.ProcessContestWinnerAsync; EmailDispatcher.SendContestWinnerAsync. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 111. NOT-EVENT-0111 — Event contest.announced — Mã hóa HTML chống XSS trên WinnerName, ContestTitle và PrizeDetails trong email trao giải [NOT-EVENT-0111]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 111 |
| 2 | **ID/Mã kiểm thử** | NOT-EVENT-0111 |
| 3 | **Tên kiểm thử** | Event contest.announced — Mã hóa HTML chống XSS trên WinnerName, ContestTitle và PrizeDetails trong email trao giải [NOT-EVENT-0111] |
| 4 | **Mô tả kiểm thử** | Xác minh `ProcessContestWinnerAsync` phát thông báo toàn tệp VIP, vinh danh nhà vô địch và gửi email giải thưởng: Mã hóa HTML chống XSS trên WinnerName, ContestTitle và PrizeDetails trong email trao giải. |
| 5 | **Môi trường kiểm thử** | Môi trường Integration QA cô lập cho NotificationEventProcessor, RabbitMqNotificationWorker, EmailDispatcher và LegacyNotificationImporter; NotificationDbContext riêng, RabbitMQ broker/channel giả lập theo dõi ExchangeDeclare/QueueDeclare/BasicAck/BasicNack(requeue) và Dead-Letter Queue `jamesthew.notification.dead.queue`; spy cho NotificationsHub, ContestLiveHub, FCM và SMTP; không kết nối dịch vụ ngoài. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và cấu hình dữ liệu nền/stub: SMTP bật. 2) Đóng gói payload sự kiện (IntegrationEventEnvelope v1 hoặc legacy JSON) và kích hoạt: RoutingKey=`contest.announced`, Payload: WinnerName='<b>Hacker</b>', ContestTitle='<script>x</script>', PrizeDetails='<img src=x onerror=1>'. 3) Theo dõi luồng xử lý tại `NotificationEventProcessor` / `RabbitMqNotificationWorker` (hoặc Importer/EmailDispatcher). 4) Truy vấn lại SQL (`Notifications`, `NotificationRecipients`, `ImportMarkers`) và đối chiếu spy: Kiểm tra số dòng `:user:` và `:winner:` trong `Notifications` cùng lượt gọi `SendContestWinnerAsync`. 5) Xác nhận hành vi ACK/NACK/DLQ và tính lũy đẳng khi phát lại cùng sự kiện; lưu log đã che PII. |
| 7 | **Dữ liệu để kiểm thử** | RoutingKey: `contest.announced`; Seed: SMTP bật; Event: WinnerName='<b>Hacker</b>', ContestTitle='<script>x</script>', PrizeDetails='<img src=x onerror=1>'. |
| 8 | **Kết quả mong đợi** | Cả 3 trường trong body HTML email đều được `WebUtility.HtmlEncode` sạch sẽ. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationEventProcessor.ProcessContestWinnerAsync; EmailDispatcher.SendContestWinnerAsync. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 112. NOT-EVENT-0112 — Event contest.announced — Idempotency khi sự kiện `contest.announced` bị phát lặp 2 lần [NOT-EVENT-0112]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 112 |
| 2 | **ID/Mã kiểm thử** | NOT-EVENT-0112 |
| 3 | **Tên kiểm thử** | Event contest.announced — Idempotency khi sự kiện `contest.announced` bị phát lặp 2 lần [NOT-EVENT-0112] |
| 4 | **Mô tả kiểm thử** | Xác minh `ProcessContestWinnerAsync` phát thông báo toàn tệp VIP, vinh danh nhà vô địch và gửi email giải thưởng: Idempotency khi sự kiện `contest.announced` bị phát lặp 2 lần. |
| 5 | **Môi trường kiểm thử** | Môi trường Integration QA cô lập cho NotificationEventProcessor, RabbitMqNotificationWorker, EmailDispatcher và LegacyNotificationImporter; NotificationDbContext riêng, RabbitMQ broker/channel giả lập theo dõi ExchangeDeclare/QueueDeclare/BasicAck/BasicNack(requeue) và Dead-Letter Queue `jamesthew.notification.dead.queue`; spy cho NotificationsHub, ContestLiveHub, FCM và SMTP; không kết nối dịch vụ ngoài. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và cấu hình dữ liệu nền/stub: Seed User 1 (VIP active, chính là winner). 2) Đóng gói payload sự kiện (IntegrationEventEnvelope v1 hoặc legacy JSON) và kích hoạt: RoutingKey=`contest.announced`, Payload: Phát 2 lần cùng `ContestId=3001, WinnerEntryId=4001, WinnerUserId=1`. 3) Theo dõi luồng xử lý tại `NotificationEventProcessor` / `RabbitMqNotificationWorker` (hoặc Importer/EmailDispatcher). 4) Truy vấn lại SQL (`Notifications`, `NotificationRecipients`, `ImportMarkers`) và đối chiếu spy: Kiểm tra số dòng `:user:` và `:winner:` trong `Notifications` cùng lượt gọi `SendContestWinnerAsync`. 5) Xác nhận hành vi ACK/NACK/DLQ và tính lũy đẳng khi phát lại cùng sự kiện; lưu log đã che PII. |
| 7 | **Dữ liệu để kiểm thử** | RoutingKey: `contest.announced`; Seed: Seed User 1 (VIP active, chính là winner); Event: Phát 2 lần cùng `ContestId=3001, WinnerEntryId=4001, WinnerUserId=1`. |
| 8 | **Kết quả mong đợi** | Lần 2 bị chặn bởi cả 2 khóa `contest.announced:3001:4001:user:1` và `contest.announced:3001:4001:winner:1` (tổng vẫn đúng 2 dòng in-app). |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationEventProcessor.ProcessContestWinnerAsync; EmailDispatcher.SendContestWinnerAsync. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 113. NOT-EVENT-0113 — Event contest.announced — TargetUrl của cả thông báo chung lẫn thông báo vinh danh đều trỏ về `/announcements` [NOT-EVENT-0113]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 113 |
| 2 | **ID/Mã kiểm thử** | NOT-EVENT-0113 |
| 3 | **Tên kiểm thử** | Event contest.announced — TargetUrl của cả thông báo chung lẫn thông báo vinh danh đều trỏ về `/announcements` [NOT-EVENT-0113] |
| 4 | **Mô tả kiểm thử** | Xác minh `ProcessContestWinnerAsync` phát thông báo toàn tệp VIP, vinh danh nhà vô địch và gửi email giải thưởng: TargetUrl của cả thông báo chung lẫn thông báo vinh danh đều trỏ về `/announcements`. |
| 5 | **Môi trường kiểm thử** | Môi trường Integration QA cô lập cho NotificationEventProcessor, RabbitMqNotificationWorker, EmailDispatcher và LegacyNotificationImporter; NotificationDbContext riêng, RabbitMQ broker/channel giả lập theo dõi ExchangeDeclare/QueueDeclare/BasicAck/BasicNack(requeue) và Dead-Letter Queue `jamesthew.notification.dead.queue`; spy cho NotificationsHub, ContestLiveHub, FCM và SMTP; không kết nối dịch vụ ngoài. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và cấu hình dữ liệu nền/stub: Seed User 1 (VIP active, winner). 2) Đóng gói payload sự kiện (IntegrationEventEnvelope v1 hoặc legacy JSON) và kích hoạt: RoutingKey=`contest.announced`, Payload: ContestId=3001, WinnerEntryId=4001, WinnerUserId=1. 3) Theo dõi luồng xử lý tại `NotificationEventProcessor` / `RabbitMqNotificationWorker` (hoặc Importer/EmailDispatcher). 4) Truy vấn lại SQL (`Notifications`, `NotificationRecipients`, `ImportMarkers`) và đối chiếu spy: Kiểm tra số dòng `:user:` và `:winner:` trong `Notifications` cùng lượt gọi `SendContestWinnerAsync`. 5) Xác nhận hành vi ACK/NACK/DLQ và tính lũy đẳng khi phát lại cùng sự kiện; lưu log đã che PII. |
| 7 | **Dữ liệu để kiểm thử** | RoutingKey: `contest.announced`; Seed: Seed User 1 (VIP active, winner); Event: ContestId=3001, WinnerEntryId=4001, WinnerUserId=1. |
| 8 | **Kết quả mong đợi** | Cả 2 bản ghi trong `Notifications` đều có `TargetUrl == '/announcements'`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationEventProcessor.ProcessContestWinnerAsync; EmailDispatcher.SendContestWinnerAsync. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 114. NOT-EVENT-0114 — Event contest.announced — Không loại trừ người thắng khỏi thông báo chung (GetActivePaidSubscriberIdsAsync truyền excludeUserId: null) [NOT-EVENT-0114]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 114 |
| 2 | **ID/Mã kiểm thử** | NOT-EVENT-0114 |
| 3 | **Tên kiểm thử** | Event contest.announced — Không loại trừ người thắng khỏi thông báo chung (GetActivePaidSubscriberIdsAsync truyền excludeUserId: null) [NOT-EVENT-0114] |
| 4 | **Mô tả kiểm thử** | Xác minh `ProcessContestWinnerAsync` phát thông báo toàn tệp VIP, vinh danh nhà vô địch và gửi email giải thưởng: Không loại trừ người thắng khỏi thông báo chung (GetActivePaidSubscriberIdsAsync truyền excludeUserId: null). |
| 5 | **Môi trường kiểm thử** | Môi trường Integration QA cô lập cho NotificationEventProcessor, RabbitMqNotificationWorker, EmailDispatcher và LegacyNotificationImporter; NotificationDbContext riêng, RabbitMQ broker/channel giả lập theo dõi ExchangeDeclare/QueueDeclare/BasicAck/BasicNack(requeue) và Dead-Letter Queue `jamesthew.notification.dead.queue`; spy cho NotificationsHub, ContestLiveHub, FCM và SMTP; không kết nối dịch vụ ngoài. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và cấu hình dữ liệu nền/stub: Seed duy nhất User 1 (VIP active, winner). 2) Đóng gói payload sự kiện (IntegrationEventEnvelope v1 hoặc legacy JSON) và kích hoạt: RoutingKey=`contest.announced`, Payload: WinnerUserId=1. 3) Theo dõi luồng xử lý tại `NotificationEventProcessor` / `RabbitMqNotificationWorker` (hoặc Importer/EmailDispatcher). 4) Truy vấn lại SQL (`Notifications`, `NotificationRecipients`, `ImportMarkers`) và đối chiếu spy: Kiểm tra số dòng `:user:` và `:winner:` trong `Notifications` cùng lượt gọi `SendContestWinnerAsync`. 5) Xác nhận hành vi ACK/NACK/DLQ và tính lũy đẳng khi phát lại cùng sự kiện; lưu log đã che PII. |
| 7 | **Dữ liệu để kiểm thử** | RoutingKey: `contest.announced`; Seed: Seed duy nhất User 1 (VIP active, winner); Event: WinnerUserId=1. |
| 8 | **Kết quả mong đợi** | User 1 vẫn nằm trong `activeSubscriberIds` nên nhận đủ cả 2 thông báo. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationEventProcessor.ProcessContestWinnerAsync; EmailDispatcher.SendContestWinnerAsync. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 115. NOT-EVENT-0115 — Event contest.announced — Khi SMTP gặp sự cố ném ngoại lệ lúc gửi mail người thắng -> thông báo in-app đã lưu vẫn bảo toàn [NOT-EVENT-0115]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 115 |
| 2 | **ID/Mã kiểm thử** | NOT-EVENT-0115 |
| 3 | **Tên kiểm thử** | Event contest.announced — Khi SMTP gặp sự cố ném ngoại lệ lúc gửi mail người thắng -> thông báo in-app đã lưu vẫn bảo toàn [NOT-EVENT-0115] |
| 4 | **Mô tả kiểm thử** | Xác minh `ProcessContestWinnerAsync` phát thông báo toàn tệp VIP, vinh danh nhà vô địch và gửi email giải thưởng: Khi SMTP gặp sự cố ném ngoại lệ lúc gửi mail người thắng -> thông báo in-app đã lưu vẫn bảo toàn. |
| 5 | **Môi trường kiểm thử** | Môi trường Integration QA cô lập cho NotificationEventProcessor, RabbitMqNotificationWorker, EmailDispatcher và LegacyNotificationImporter; NotificationDbContext riêng, RabbitMQ broker/channel giả lập theo dõi ExchangeDeclare/QueueDeclare/BasicAck/BasicNack(requeue) và Dead-Letter Queue `jamesthew.notification.dead.queue`; spy cho NotificationsHub, ContestLiveHub, FCM và SMTP; không kết nối dịch vụ ngoài. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và cấu hình dữ liệu nền/stub: SMTP ném SmtpException; 2 VIP active. 2) Đóng gói payload sự kiện (IntegrationEventEnvelope v1 hoặc legacy JSON) và kích hoạt: RoutingKey=`contest.announced`, Payload: ContestId=3001, WinnerEntryId=4001. 3) Theo dõi luồng xử lý tại `NotificationEventProcessor` / `RabbitMqNotificationWorker` (hoặc Importer/EmailDispatcher). 4) Truy vấn lại SQL (`Notifications`, `NotificationRecipients`, `ImportMarkers`) và đối chiếu spy: Kiểm tra số dòng `:user:` và `:winner:` trong `Notifications` cùng lượt gọi `SendContestWinnerAsync`. 5) Xác nhận hành vi ACK/NACK/DLQ và tính lũy đẳng khi phát lại cùng sự kiện; lưu log đã che PII. |
| 7 | **Dữ liệu để kiểm thử** | RoutingKey: `contest.announced`; Seed: SMTP ném SmtpException; 2 VIP active; Event: ContestId=3001, WinnerEntryId=4001. |
| 8 | **Kết quả mong đợi** | 2 thông báo in-app + SignalR + FCM đã hoàn tất trước khi gửi mail; lỗi SMTP được catch và log, không rollback thông báo. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationEventProcessor.ProcessContestWinnerAsync; EmailDispatcher.SendContestWinnerAsync. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 116. NOT-EVENT-0116 — Event contest.announced — Kịch bản công bố nhà vô địch cuộc thi #1 (Winner là VIP) [NOT-EVENT-0116]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 116 |
| 2 | **ID/Mã kiểm thử** | NOT-EVENT-0116 |
| 3 | **Tên kiểm thử** | Event contest.announced — Kịch bản công bố nhà vô địch cuộc thi #1 (Winner là VIP) [NOT-EVENT-0116] |
| 4 | **Mô tả kiểm thử** | Xác minh `ProcessContestWinnerAsync` phát thông báo toàn tệp VIP, vinh danh nhà vô địch và gửi email giải thưởng: Kịch bản công bố nhà vô địch cuộc thi #1 (Winner là VIP). |
| 5 | **Môi trường kiểm thử** | Môi trường Integration QA cô lập cho NotificationEventProcessor, RabbitMqNotificationWorker, EmailDispatcher và LegacyNotificationImporter; NotificationDbContext riêng, RabbitMQ broker/channel giả lập theo dõi ExchangeDeclare/QueueDeclare/BasicAck/BasicNack(requeue) và Dead-Letter Queue `jamesthew.notification.dead.queue`; spy cho NotificationsHub, ContestLiveHub, FCM và SMTP; không kết nối dịch vụ ngoài. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và cấu hình dữ liệu nền/stub: Seed 2 VIP active (User 1, 2) và 1 FREE (User 5); SMTP=bật. 2) Đóng gói payload sự kiện (IntegrationEventEnvelope v1 hoặc legacy JSON) và kích hoạt: RoutingKey=`contest.announced`, Payload: ContestId=3201, WinnerEntryId=4201, WinnerUserId=1, WinnerEmail='w1@example.test'. 3) Theo dõi luồng xử lý tại `NotificationEventProcessor` / `RabbitMqNotificationWorker` (hoặc Importer/EmailDispatcher). 4) Truy vấn lại SQL (`Notifications`, `NotificationRecipients`, `ImportMarkers`) và đối chiếu spy: Kiểm tra số dòng `:user:` và `:winner:` trong `Notifications` cùng lượt gọi `SendContestWinnerAsync`. 5) Xác nhận hành vi ACK/NACK/DLQ và tính lũy đẳng khi phát lại cùng sự kiện; lưu log đã che PII. |
| 7 | **Dữ liệu để kiểm thử** | RoutingKey: `contest.announced`; Seed: Seed 2 VIP active (User 1, 2) và 1 FREE (User 5); SMTP=bật; Event: ContestId=3201, WinnerEntryId=4201, WinnerUserId=1, WinnerEmail='w1@example.test'. |
| 8 | **Kết quả mong đợi** | Tạo 3 bản ghi `Notifications` cho tập VIP (không gửi cho FREE User 5) với tiền tố `contest.announced:3201:4201`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationEventProcessor.ProcessContestWinnerAsync; EmailDispatcher.SendContestWinnerAsync. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 117. NOT-EVENT-0117 — Event contest.announced — Kịch bản công bố nhà vô địch cuộc thi #2 (Winner là Guest/Non-VIP) [NOT-EVENT-0117]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 117 |
| 2 | **ID/Mã kiểm thử** | NOT-EVENT-0117 |
| 3 | **Tên kiểm thử** | Event contest.announced — Kịch bản công bố nhà vô địch cuộc thi #2 (Winner là Guest/Non-VIP) [NOT-EVENT-0117] |
| 4 | **Mô tả kiểm thử** | Xác minh `ProcessContestWinnerAsync` phát thông báo toàn tệp VIP, vinh danh nhà vô địch và gửi email giải thưởng: Kịch bản công bố nhà vô địch cuộc thi #2 (Winner là Guest/Non-VIP). |
| 5 | **Môi trường kiểm thử** | Môi trường Integration QA cô lập cho NotificationEventProcessor, RabbitMqNotificationWorker, EmailDispatcher và LegacyNotificationImporter; NotificationDbContext riêng, RabbitMQ broker/channel giả lập theo dõi ExchangeDeclare/QueueDeclare/BasicAck/BasicNack(requeue) và Dead-Letter Queue `jamesthew.notification.dead.queue`; spy cho NotificationsHub, ContestLiveHub, FCM và SMTP; không kết nối dịch vụ ngoài. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và cấu hình dữ liệu nền/stub: Seed 2 VIP active (User 1, 2) và 1 FREE (User 5); SMTP=bật. 2) Đóng gói payload sự kiện (IntegrationEventEnvelope v1 hoặc legacy JSON) và kích hoạt: RoutingKey=`contest.announced`, Payload: ContestId=3202, WinnerEntryId=4202, WinnerUserId=null, WinnerEmail='w2@example.test'. 3) Theo dõi luồng xử lý tại `NotificationEventProcessor` / `RabbitMqNotificationWorker` (hoặc Importer/EmailDispatcher). 4) Truy vấn lại SQL (`Notifications`, `NotificationRecipients`, `ImportMarkers`) và đối chiếu spy: Kiểm tra số dòng `:user:` và `:winner:` trong `Notifications` cùng lượt gọi `SendContestWinnerAsync`. 5) Xác nhận hành vi ACK/NACK/DLQ và tính lũy đẳng khi phát lại cùng sự kiện; lưu log đã che PII. |
| 7 | **Dữ liệu để kiểm thử** | RoutingKey: `contest.announced`; Seed: Seed 2 VIP active (User 1, 2) và 1 FREE (User 5); SMTP=bật; Event: ContestId=3202, WinnerEntryId=4202, WinnerUserId=null, WinnerEmail='w2@example.test'. |
| 8 | **Kết quả mong đợi** | Tạo 2 bản ghi `Notifications` cho tập VIP (không gửi cho FREE User 5) với tiền tố `contest.announced:3202:4202`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationEventProcessor.ProcessContestWinnerAsync; EmailDispatcher.SendContestWinnerAsync. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 118. NOT-EVENT-0118 — Event contest.announced — Kịch bản công bố nhà vô địch cuộc thi #3 (Winner là VIP) [NOT-EVENT-0118]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 118 |
| 2 | **ID/Mã kiểm thử** | NOT-EVENT-0118 |
| 3 | **Tên kiểm thử** | Event contest.announced — Kịch bản công bố nhà vô địch cuộc thi #3 (Winner là VIP) [NOT-EVENT-0118] |
| 4 | **Mô tả kiểm thử** | Xác minh `ProcessContestWinnerAsync` phát thông báo toàn tệp VIP, vinh danh nhà vô địch và gửi email giải thưởng: Kịch bản công bố nhà vô địch cuộc thi #3 (Winner là VIP). |
| 5 | **Môi trường kiểm thử** | Môi trường Integration QA cô lập cho NotificationEventProcessor, RabbitMqNotificationWorker, EmailDispatcher và LegacyNotificationImporter; NotificationDbContext riêng, RabbitMQ broker/channel giả lập theo dõi ExchangeDeclare/QueueDeclare/BasicAck/BasicNack(requeue) và Dead-Letter Queue `jamesthew.notification.dead.queue`; spy cho NotificationsHub, ContestLiveHub, FCM và SMTP; không kết nối dịch vụ ngoài. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và cấu hình dữ liệu nền/stub: Seed 2 VIP active (User 1, 2) và 1 FREE (User 5); SMTP=tắt. 2) Đóng gói payload sự kiện (IntegrationEventEnvelope v1 hoặc legacy JSON) và kích hoạt: RoutingKey=`contest.announced`, Payload: ContestId=3203, WinnerEntryId=4203, WinnerUserId=1, WinnerEmail='w3@example.test'. 3) Theo dõi luồng xử lý tại `NotificationEventProcessor` / `RabbitMqNotificationWorker` (hoặc Importer/EmailDispatcher). 4) Truy vấn lại SQL (`Notifications`, `NotificationRecipients`, `ImportMarkers`) và đối chiếu spy: Kiểm tra số dòng `:user:` và `:winner:` trong `Notifications` cùng lượt gọi `SendContestWinnerAsync`. 5) Xác nhận hành vi ACK/NACK/DLQ và tính lũy đẳng khi phát lại cùng sự kiện; lưu log đã che PII. |
| 7 | **Dữ liệu để kiểm thử** | RoutingKey: `contest.announced`; Seed: Seed 2 VIP active (User 1, 2) và 1 FREE (User 5); SMTP=tắt; Event: ContestId=3203, WinnerEntryId=4203, WinnerUserId=1, WinnerEmail='w3@example.test'. |
| 8 | **Kết quả mong đợi** | Tạo 3 bản ghi `Notifications` cho tập VIP (không gửi cho FREE User 5) với tiền tố `contest.announced:3203:4203`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationEventProcessor.ProcessContestWinnerAsync; EmailDispatcher.SendContestWinnerAsync. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 119. NOT-EVENT-0119 — Event contest.announced — Kịch bản công bố nhà vô địch cuộc thi #4 (Winner là Guest/Non-VIP) [NOT-EVENT-0119]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 119 |
| 2 | **ID/Mã kiểm thử** | NOT-EVENT-0119 |
| 3 | **Tên kiểm thử** | Event contest.announced — Kịch bản công bố nhà vô địch cuộc thi #4 (Winner là Guest/Non-VIP) [NOT-EVENT-0119] |
| 4 | **Mô tả kiểm thử** | Xác minh `ProcessContestWinnerAsync` phát thông báo toàn tệp VIP, vinh danh nhà vô địch và gửi email giải thưởng: Kịch bản công bố nhà vô địch cuộc thi #4 (Winner là Guest/Non-VIP). |
| 5 | **Môi trường kiểm thử** | Môi trường Integration QA cô lập cho NotificationEventProcessor, RabbitMqNotificationWorker, EmailDispatcher và LegacyNotificationImporter; NotificationDbContext riêng, RabbitMQ broker/channel giả lập theo dõi ExchangeDeclare/QueueDeclare/BasicAck/BasicNack(requeue) và Dead-Letter Queue `jamesthew.notification.dead.queue`; spy cho NotificationsHub, ContestLiveHub, FCM và SMTP; không kết nối dịch vụ ngoài. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và cấu hình dữ liệu nền/stub: Seed 2 VIP active (User 1, 2) và 1 FREE (User 5); SMTP=bật. 2) Đóng gói payload sự kiện (IntegrationEventEnvelope v1 hoặc legacy JSON) và kích hoạt: RoutingKey=`contest.announced`, Payload: ContestId=3204, WinnerEntryId=4204, WinnerUserId=null, WinnerEmail='w4@example.test'. 3) Theo dõi luồng xử lý tại `NotificationEventProcessor` / `RabbitMqNotificationWorker` (hoặc Importer/EmailDispatcher). 4) Truy vấn lại SQL (`Notifications`, `NotificationRecipients`, `ImportMarkers`) và đối chiếu spy: Kiểm tra số dòng `:user:` và `:winner:` trong `Notifications` cùng lượt gọi `SendContestWinnerAsync`. 5) Xác nhận hành vi ACK/NACK/DLQ và tính lũy đẳng khi phát lại cùng sự kiện; lưu log đã che PII. |
| 7 | **Dữ liệu để kiểm thử** | RoutingKey: `contest.announced`; Seed: Seed 2 VIP active (User 1, 2) và 1 FREE (User 5); SMTP=bật; Event: ContestId=3204, WinnerEntryId=4204, WinnerUserId=null, WinnerEmail='w4@example.test'. |
| 8 | **Kết quả mong đợi** | Tạo 2 bản ghi `Notifications` cho tập VIP (không gửi cho FREE User 5) với tiền tố `contest.announced:3204:4204`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationEventProcessor.ProcessContestWinnerAsync; EmailDispatcher.SendContestWinnerAsync. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 120. NOT-EVENT-0120 — Event contest.announced — Kịch bản công bố nhà vô địch cuộc thi #5 (Winner là VIP) [NOT-EVENT-0120]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 120 |
| 2 | **ID/Mã kiểm thử** | NOT-EVENT-0120 |
| 3 | **Tên kiểm thử** | Event contest.announced — Kịch bản công bố nhà vô địch cuộc thi #5 (Winner là VIP) [NOT-EVENT-0120] |
| 4 | **Mô tả kiểm thử** | Xác minh `ProcessContestWinnerAsync` phát thông báo toàn tệp VIP, vinh danh nhà vô địch và gửi email giải thưởng: Kịch bản công bố nhà vô địch cuộc thi #5 (Winner là VIP). |
| 5 | **Môi trường kiểm thử** | Môi trường Integration QA cô lập cho NotificationEventProcessor, RabbitMqNotificationWorker, EmailDispatcher và LegacyNotificationImporter; NotificationDbContext riêng, RabbitMQ broker/channel giả lập theo dõi ExchangeDeclare/QueueDeclare/BasicAck/BasicNack(requeue) và Dead-Letter Queue `jamesthew.notification.dead.queue`; spy cho NotificationsHub, ContestLiveHub, FCM và SMTP; không kết nối dịch vụ ngoài. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và cấu hình dữ liệu nền/stub: Seed 2 VIP active (User 1, 2) và 1 FREE (User 5); SMTP=bật. 2) Đóng gói payload sự kiện (IntegrationEventEnvelope v1 hoặc legacy JSON) và kích hoạt: RoutingKey=`contest.announced`, Payload: ContestId=3205, WinnerEntryId=4205, WinnerUserId=1, WinnerEmail='w5@example.test'. 3) Theo dõi luồng xử lý tại `NotificationEventProcessor` / `RabbitMqNotificationWorker` (hoặc Importer/EmailDispatcher). 4) Truy vấn lại SQL (`Notifications`, `NotificationRecipients`, `ImportMarkers`) và đối chiếu spy: Kiểm tra số dòng `:user:` và `:winner:` trong `Notifications` cùng lượt gọi `SendContestWinnerAsync`. 5) Xác nhận hành vi ACK/NACK/DLQ và tính lũy đẳng khi phát lại cùng sự kiện; lưu log đã che PII. |
| 7 | **Dữ liệu để kiểm thử** | RoutingKey: `contest.announced`; Seed: Seed 2 VIP active (User 1, 2) và 1 FREE (User 5); SMTP=bật; Event: ContestId=3205, WinnerEntryId=4205, WinnerUserId=1, WinnerEmail='w5@example.test'. |
| 8 | **Kết quả mong đợi** | Tạo 3 bản ghi `Notifications` cho tập VIP (không gửi cho FREE User 5) với tiền tố `contest.announced:3205:4205`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationEventProcessor.ProcessContestWinnerAsync; EmailDispatcher.SendContestWinnerAsync. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 121. NOT-EVENT-0121 — Event contest.announced — Kịch bản công bố nhà vô địch cuộc thi #6 (Winner là Guest/Non-VIP) [NOT-EVENT-0121]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 121 |
| 2 | **ID/Mã kiểm thử** | NOT-EVENT-0121 |
| 3 | **Tên kiểm thử** | Event contest.announced — Kịch bản công bố nhà vô địch cuộc thi #6 (Winner là Guest/Non-VIP) [NOT-EVENT-0121] |
| 4 | **Mô tả kiểm thử** | Xác minh `ProcessContestWinnerAsync` phát thông báo toàn tệp VIP, vinh danh nhà vô địch và gửi email giải thưởng: Kịch bản công bố nhà vô địch cuộc thi #6 (Winner là Guest/Non-VIP). |
| 5 | **Môi trường kiểm thử** | Môi trường Integration QA cô lập cho NotificationEventProcessor, RabbitMqNotificationWorker, EmailDispatcher và LegacyNotificationImporter; NotificationDbContext riêng, RabbitMQ broker/channel giả lập theo dõi ExchangeDeclare/QueueDeclare/BasicAck/BasicNack(requeue) và Dead-Letter Queue `jamesthew.notification.dead.queue`; spy cho NotificationsHub, ContestLiveHub, FCM và SMTP; không kết nối dịch vụ ngoài. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và cấu hình dữ liệu nền/stub: Seed 2 VIP active (User 1, 2) và 1 FREE (User 5); SMTP=tắt. 2) Đóng gói payload sự kiện (IntegrationEventEnvelope v1 hoặc legacy JSON) và kích hoạt: RoutingKey=`contest.announced`, Payload: ContestId=3206, WinnerEntryId=4206, WinnerUserId=null, WinnerEmail='w6@example.test'. 3) Theo dõi luồng xử lý tại `NotificationEventProcessor` / `RabbitMqNotificationWorker` (hoặc Importer/EmailDispatcher). 4) Truy vấn lại SQL (`Notifications`, `NotificationRecipients`, `ImportMarkers`) và đối chiếu spy: Kiểm tra số dòng `:user:` và `:winner:` trong `Notifications` cùng lượt gọi `SendContestWinnerAsync`. 5) Xác nhận hành vi ACK/NACK/DLQ và tính lũy đẳng khi phát lại cùng sự kiện; lưu log đã che PII. |
| 7 | **Dữ liệu để kiểm thử** | RoutingKey: `contest.announced`; Seed: Seed 2 VIP active (User 1, 2) và 1 FREE (User 5); SMTP=tắt; Event: ContestId=3206, WinnerEntryId=4206, WinnerUserId=null, WinnerEmail='w6@example.test'. |
| 8 | **Kết quả mong đợi** | Tạo 2 bản ghi `Notifications` cho tập VIP (không gửi cho FREE User 5) với tiền tố `contest.announced:3206:4206`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationEventProcessor.ProcessContestWinnerAsync; EmailDispatcher.SendContestWinnerAsync. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 122. NOT-EVENT-0122 — Event contest.announced — Kịch bản công bố nhà vô địch cuộc thi #7 (Winner là VIP) [NOT-EVENT-0122]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 122 |
| 2 | **ID/Mã kiểm thử** | NOT-EVENT-0122 |
| 3 | **Tên kiểm thử** | Event contest.announced — Kịch bản công bố nhà vô địch cuộc thi #7 (Winner là VIP) [NOT-EVENT-0122] |
| 4 | **Mô tả kiểm thử** | Xác minh `ProcessContestWinnerAsync` phát thông báo toàn tệp VIP, vinh danh nhà vô địch và gửi email giải thưởng: Kịch bản công bố nhà vô địch cuộc thi #7 (Winner là VIP). |
| 5 | **Môi trường kiểm thử** | Môi trường Integration QA cô lập cho NotificationEventProcessor, RabbitMqNotificationWorker, EmailDispatcher và LegacyNotificationImporter; NotificationDbContext riêng, RabbitMQ broker/channel giả lập theo dõi ExchangeDeclare/QueueDeclare/BasicAck/BasicNack(requeue) và Dead-Letter Queue `jamesthew.notification.dead.queue`; spy cho NotificationsHub, ContestLiveHub, FCM và SMTP; không kết nối dịch vụ ngoài. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và cấu hình dữ liệu nền/stub: Seed 2 VIP active (User 1, 2) và 1 FREE (User 5); SMTP=bật. 2) Đóng gói payload sự kiện (IntegrationEventEnvelope v1 hoặc legacy JSON) và kích hoạt: RoutingKey=`contest.announced`, Payload: ContestId=3207, WinnerEntryId=4207, WinnerUserId=1, WinnerEmail='w7@example.test'. 3) Theo dõi luồng xử lý tại `NotificationEventProcessor` / `RabbitMqNotificationWorker` (hoặc Importer/EmailDispatcher). 4) Truy vấn lại SQL (`Notifications`, `NotificationRecipients`, `ImportMarkers`) và đối chiếu spy: Kiểm tra số dòng `:user:` và `:winner:` trong `Notifications` cùng lượt gọi `SendContestWinnerAsync`. 5) Xác nhận hành vi ACK/NACK/DLQ và tính lũy đẳng khi phát lại cùng sự kiện; lưu log đã che PII. |
| 7 | **Dữ liệu để kiểm thử** | RoutingKey: `contest.announced`; Seed: Seed 2 VIP active (User 1, 2) và 1 FREE (User 5); SMTP=bật; Event: ContestId=3207, WinnerEntryId=4207, WinnerUserId=1, WinnerEmail='w7@example.test'. |
| 8 | **Kết quả mong đợi** | Tạo 3 bản ghi `Notifications` cho tập VIP (không gửi cho FREE User 5) với tiền tố `contest.announced:3207:4207`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationEventProcessor.ProcessContestWinnerAsync; EmailDispatcher.SendContestWinnerAsync. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 123. NOT-EVENT-0123 — Event contest.announced — Kịch bản công bố nhà vô địch cuộc thi #8 (Winner là Guest/Non-VIP) [NOT-EVENT-0123]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 123 |
| 2 | **ID/Mã kiểm thử** | NOT-EVENT-0123 |
| 3 | **Tên kiểm thử** | Event contest.announced — Kịch bản công bố nhà vô địch cuộc thi #8 (Winner là Guest/Non-VIP) [NOT-EVENT-0123] |
| 4 | **Mô tả kiểm thử** | Xác minh `ProcessContestWinnerAsync` phát thông báo toàn tệp VIP, vinh danh nhà vô địch và gửi email giải thưởng: Kịch bản công bố nhà vô địch cuộc thi #8 (Winner là Guest/Non-VIP). |
| 5 | **Môi trường kiểm thử** | Môi trường Integration QA cô lập cho NotificationEventProcessor, RabbitMqNotificationWorker, EmailDispatcher và LegacyNotificationImporter; NotificationDbContext riêng, RabbitMQ broker/channel giả lập theo dõi ExchangeDeclare/QueueDeclare/BasicAck/BasicNack(requeue) và Dead-Letter Queue `jamesthew.notification.dead.queue`; spy cho NotificationsHub, ContestLiveHub, FCM và SMTP; không kết nối dịch vụ ngoài. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và cấu hình dữ liệu nền/stub: Seed 2 VIP active (User 1, 2) và 1 FREE (User 5); SMTP=bật. 2) Đóng gói payload sự kiện (IntegrationEventEnvelope v1 hoặc legacy JSON) và kích hoạt: RoutingKey=`contest.announced`, Payload: ContestId=3208, WinnerEntryId=4208, WinnerUserId=null, WinnerEmail='w8@example.test'. 3) Theo dõi luồng xử lý tại `NotificationEventProcessor` / `RabbitMqNotificationWorker` (hoặc Importer/EmailDispatcher). 4) Truy vấn lại SQL (`Notifications`, `NotificationRecipients`, `ImportMarkers`) và đối chiếu spy: Kiểm tra số dòng `:user:` và `:winner:` trong `Notifications` cùng lượt gọi `SendContestWinnerAsync`. 5) Xác nhận hành vi ACK/NACK/DLQ và tính lũy đẳng khi phát lại cùng sự kiện; lưu log đã che PII. |
| 7 | **Dữ liệu để kiểm thử** | RoutingKey: `contest.announced`; Seed: Seed 2 VIP active (User 1, 2) và 1 FREE (User 5); SMTP=bật; Event: ContestId=3208, WinnerEntryId=4208, WinnerUserId=null, WinnerEmail='w8@example.test'. |
| 8 | **Kết quả mong đợi** | Tạo 2 bản ghi `Notifications` cho tập VIP (không gửi cho FREE User 5) với tiền tố `contest.announced:3208:4208`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationEventProcessor.ProcessContestWinnerAsync; EmailDispatcher.SendContestWinnerAsync. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 124. NOT-EVENT-0124 — Event contest.announced — Kịch bản công bố nhà vô địch cuộc thi #9 (Winner là VIP) [NOT-EVENT-0124]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 124 |
| 2 | **ID/Mã kiểm thử** | NOT-EVENT-0124 |
| 3 | **Tên kiểm thử** | Event contest.announced — Kịch bản công bố nhà vô địch cuộc thi #9 (Winner là VIP) [NOT-EVENT-0124] |
| 4 | **Mô tả kiểm thử** | Xác minh `ProcessContestWinnerAsync` phát thông báo toàn tệp VIP, vinh danh nhà vô địch và gửi email giải thưởng: Kịch bản công bố nhà vô địch cuộc thi #9 (Winner là VIP). |
| 5 | **Môi trường kiểm thử** | Môi trường Integration QA cô lập cho NotificationEventProcessor, RabbitMqNotificationWorker, EmailDispatcher và LegacyNotificationImporter; NotificationDbContext riêng, RabbitMQ broker/channel giả lập theo dõi ExchangeDeclare/QueueDeclare/BasicAck/BasicNack(requeue) và Dead-Letter Queue `jamesthew.notification.dead.queue`; spy cho NotificationsHub, ContestLiveHub, FCM và SMTP; không kết nối dịch vụ ngoài. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và cấu hình dữ liệu nền/stub: Seed 2 VIP active (User 1, 2) và 1 FREE (User 5); SMTP=tắt. 2) Đóng gói payload sự kiện (IntegrationEventEnvelope v1 hoặc legacy JSON) và kích hoạt: RoutingKey=`contest.announced`, Payload: ContestId=3209, WinnerEntryId=4209, WinnerUserId=1, WinnerEmail='w9@example.test'. 3) Theo dõi luồng xử lý tại `NotificationEventProcessor` / `RabbitMqNotificationWorker` (hoặc Importer/EmailDispatcher). 4) Truy vấn lại SQL (`Notifications`, `NotificationRecipients`, `ImportMarkers`) và đối chiếu spy: Kiểm tra số dòng `:user:` và `:winner:` trong `Notifications` cùng lượt gọi `SendContestWinnerAsync`. 5) Xác nhận hành vi ACK/NACK/DLQ và tính lũy đẳng khi phát lại cùng sự kiện; lưu log đã che PII. |
| 7 | **Dữ liệu để kiểm thử** | RoutingKey: `contest.announced`; Seed: Seed 2 VIP active (User 1, 2) và 1 FREE (User 5); SMTP=tắt; Event: ContestId=3209, WinnerEntryId=4209, WinnerUserId=1, WinnerEmail='w9@example.test'. |
| 8 | **Kết quả mong đợi** | Tạo 3 bản ghi `Notifications` cho tập VIP (không gửi cho FREE User 5) với tiền tố `contest.announced:3209:4209`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationEventProcessor.ProcessContestWinnerAsync; EmailDispatcher.SendContestWinnerAsync. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 125. NOT-EVENT-0125 — Event contest.announced — Kịch bản công bố nhà vô địch cuộc thi #10 (Winner là Guest/Non-VIP) [NOT-EVENT-0125]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 125 |
| 2 | **ID/Mã kiểm thử** | NOT-EVENT-0125 |
| 3 | **Tên kiểm thử** | Event contest.announced — Kịch bản công bố nhà vô địch cuộc thi #10 (Winner là Guest/Non-VIP) [NOT-EVENT-0125] |
| 4 | **Mô tả kiểm thử** | Xác minh `ProcessContestWinnerAsync` phát thông báo toàn tệp VIP, vinh danh nhà vô địch và gửi email giải thưởng: Kịch bản công bố nhà vô địch cuộc thi #10 (Winner là Guest/Non-VIP). |
| 5 | **Môi trường kiểm thử** | Môi trường Integration QA cô lập cho NotificationEventProcessor, RabbitMqNotificationWorker, EmailDispatcher và LegacyNotificationImporter; NotificationDbContext riêng, RabbitMQ broker/channel giả lập theo dõi ExchangeDeclare/QueueDeclare/BasicAck/BasicNack(requeue) và Dead-Letter Queue `jamesthew.notification.dead.queue`; spy cho NotificationsHub, ContestLiveHub, FCM và SMTP; không kết nối dịch vụ ngoài. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và cấu hình dữ liệu nền/stub: Seed 2 VIP active (User 1, 2) và 1 FREE (User 5); SMTP=bật. 2) Đóng gói payload sự kiện (IntegrationEventEnvelope v1 hoặc legacy JSON) và kích hoạt: RoutingKey=`contest.announced`, Payload: ContestId=3210, WinnerEntryId=4210, WinnerUserId=null, WinnerEmail='w10@example.test'. 3) Theo dõi luồng xử lý tại `NotificationEventProcessor` / `RabbitMqNotificationWorker` (hoặc Importer/EmailDispatcher). 4) Truy vấn lại SQL (`Notifications`, `NotificationRecipients`, `ImportMarkers`) và đối chiếu spy: Kiểm tra số dòng `:user:` và `:winner:` trong `Notifications` cùng lượt gọi `SendContestWinnerAsync`. 5) Xác nhận hành vi ACK/NACK/DLQ và tính lũy đẳng khi phát lại cùng sự kiện; lưu log đã che PII. |
| 7 | **Dữ liệu để kiểm thử** | RoutingKey: `contest.announced`; Seed: Seed 2 VIP active (User 1, 2) và 1 FREE (User 5); SMTP=bật; Event: ContestId=3210, WinnerEntryId=4210, WinnerUserId=null, WinnerEmail='w10@example.test'. |
| 8 | **Kết quả mong đợi** | Tạo 2 bản ghi `Notifications` cho tập VIP (không gửi cho FREE User 5) với tiền tố `contest.announced:3210:4210`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationEventProcessor.ProcessContestWinnerAsync; EmailDispatcher.SendContestWinnerAsync. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 126. NOT-EVENT-0126 — Event contest.announced — Kịch bản công bố nhà vô địch cuộc thi #11 (Winner là VIP) [NOT-EVENT-0126]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 126 |
| 2 | **ID/Mã kiểm thử** | NOT-EVENT-0126 |
| 3 | **Tên kiểm thử** | Event contest.announced — Kịch bản công bố nhà vô địch cuộc thi #11 (Winner là VIP) [NOT-EVENT-0126] |
| 4 | **Mô tả kiểm thử** | Xác minh `ProcessContestWinnerAsync` phát thông báo toàn tệp VIP, vinh danh nhà vô địch và gửi email giải thưởng: Kịch bản công bố nhà vô địch cuộc thi #11 (Winner là VIP). |
| 5 | **Môi trường kiểm thử** | Môi trường Integration QA cô lập cho NotificationEventProcessor, RabbitMqNotificationWorker, EmailDispatcher và LegacyNotificationImporter; NotificationDbContext riêng, RabbitMQ broker/channel giả lập theo dõi ExchangeDeclare/QueueDeclare/BasicAck/BasicNack(requeue) và Dead-Letter Queue `jamesthew.notification.dead.queue`; spy cho NotificationsHub, ContestLiveHub, FCM và SMTP; không kết nối dịch vụ ngoài. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và cấu hình dữ liệu nền/stub: Seed 2 VIP active (User 1, 2) và 1 FREE (User 5); SMTP=bật. 2) Đóng gói payload sự kiện (IntegrationEventEnvelope v1 hoặc legacy JSON) và kích hoạt: RoutingKey=`contest.announced`, Payload: ContestId=3211, WinnerEntryId=4211, WinnerUserId=1, WinnerEmail='w11@example.test'. 3) Theo dõi luồng xử lý tại `NotificationEventProcessor` / `RabbitMqNotificationWorker` (hoặc Importer/EmailDispatcher). 4) Truy vấn lại SQL (`Notifications`, `NotificationRecipients`, `ImportMarkers`) và đối chiếu spy: Kiểm tra số dòng `:user:` và `:winner:` trong `Notifications` cùng lượt gọi `SendContestWinnerAsync`. 5) Xác nhận hành vi ACK/NACK/DLQ và tính lũy đẳng khi phát lại cùng sự kiện; lưu log đã che PII. |
| 7 | **Dữ liệu để kiểm thử** | RoutingKey: `contest.announced`; Seed: Seed 2 VIP active (User 1, 2) và 1 FREE (User 5); SMTP=bật; Event: ContestId=3211, WinnerEntryId=4211, WinnerUserId=1, WinnerEmail='w11@example.test'. |
| 8 | **Kết quả mong đợi** | Tạo 3 bản ghi `Notifications` cho tập VIP (không gửi cho FREE User 5) với tiền tố `contest.announced:3211:4211`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationEventProcessor.ProcessContestWinnerAsync; EmailDispatcher.SendContestWinnerAsync. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 127. NOT-EVENT-0127 — Event contest.announced — Kịch bản công bố nhà vô địch cuộc thi #12 (Winner là Guest/Non-VIP) [NOT-EVENT-0127]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 127 |
| 2 | **ID/Mã kiểm thử** | NOT-EVENT-0127 |
| 3 | **Tên kiểm thử** | Event contest.announced — Kịch bản công bố nhà vô địch cuộc thi #12 (Winner là Guest/Non-VIP) [NOT-EVENT-0127] |
| 4 | **Mô tả kiểm thử** | Xác minh `ProcessContestWinnerAsync` phát thông báo toàn tệp VIP, vinh danh nhà vô địch và gửi email giải thưởng: Kịch bản công bố nhà vô địch cuộc thi #12 (Winner là Guest/Non-VIP). |
| 5 | **Môi trường kiểm thử** | Môi trường Integration QA cô lập cho NotificationEventProcessor, RabbitMqNotificationWorker, EmailDispatcher và LegacyNotificationImporter; NotificationDbContext riêng, RabbitMQ broker/channel giả lập theo dõi ExchangeDeclare/QueueDeclare/BasicAck/BasicNack(requeue) và Dead-Letter Queue `jamesthew.notification.dead.queue`; spy cho NotificationsHub, ContestLiveHub, FCM và SMTP; không kết nối dịch vụ ngoài. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và cấu hình dữ liệu nền/stub: Seed 2 VIP active (User 1, 2) và 1 FREE (User 5); SMTP=tắt. 2) Đóng gói payload sự kiện (IntegrationEventEnvelope v1 hoặc legacy JSON) và kích hoạt: RoutingKey=`contest.announced`, Payload: ContestId=3212, WinnerEntryId=4212, WinnerUserId=null, WinnerEmail='w12@example.test'. 3) Theo dõi luồng xử lý tại `NotificationEventProcessor` / `RabbitMqNotificationWorker` (hoặc Importer/EmailDispatcher). 4) Truy vấn lại SQL (`Notifications`, `NotificationRecipients`, `ImportMarkers`) và đối chiếu spy: Kiểm tra số dòng `:user:` và `:winner:` trong `Notifications` cùng lượt gọi `SendContestWinnerAsync`. 5) Xác nhận hành vi ACK/NACK/DLQ và tính lũy đẳng khi phát lại cùng sự kiện; lưu log đã che PII. |
| 7 | **Dữ liệu để kiểm thử** | RoutingKey: `contest.announced`; Seed: Seed 2 VIP active (User 1, 2) và 1 FREE (User 5); SMTP=tắt; Event: ContestId=3212, WinnerEntryId=4212, WinnerUserId=null, WinnerEmail='w12@example.test'. |
| 8 | **Kết quả mong đợi** | Tạo 2 bản ghi `Notifications` cho tập VIP (không gửi cho FREE User 5) với tiền tố `contest.announced:3212:4212`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationEventProcessor.ProcessContestWinnerAsync; EmailDispatcher.SendContestWinnerAsync. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 128. NOT-EVENT-0128 — Event contest.announced — Kịch bản công bố nhà vô địch cuộc thi #13 (Winner là VIP) [NOT-EVENT-0128]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 128 |
| 2 | **ID/Mã kiểm thử** | NOT-EVENT-0128 |
| 3 | **Tên kiểm thử** | Event contest.announced — Kịch bản công bố nhà vô địch cuộc thi #13 (Winner là VIP) [NOT-EVENT-0128] |
| 4 | **Mô tả kiểm thử** | Xác minh `ProcessContestWinnerAsync` phát thông báo toàn tệp VIP, vinh danh nhà vô địch và gửi email giải thưởng: Kịch bản công bố nhà vô địch cuộc thi #13 (Winner là VIP). |
| 5 | **Môi trường kiểm thử** | Môi trường Integration QA cô lập cho NotificationEventProcessor, RabbitMqNotificationWorker, EmailDispatcher và LegacyNotificationImporter; NotificationDbContext riêng, RabbitMQ broker/channel giả lập theo dõi ExchangeDeclare/QueueDeclare/BasicAck/BasicNack(requeue) và Dead-Letter Queue `jamesthew.notification.dead.queue`; spy cho NotificationsHub, ContestLiveHub, FCM và SMTP; không kết nối dịch vụ ngoài. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và cấu hình dữ liệu nền/stub: Seed 2 VIP active (User 1, 2) và 1 FREE (User 5); SMTP=bật. 2) Đóng gói payload sự kiện (IntegrationEventEnvelope v1 hoặc legacy JSON) và kích hoạt: RoutingKey=`contest.announced`, Payload: ContestId=3213, WinnerEntryId=4213, WinnerUserId=1, WinnerEmail='w13@example.test'. 3) Theo dõi luồng xử lý tại `NotificationEventProcessor` / `RabbitMqNotificationWorker` (hoặc Importer/EmailDispatcher). 4) Truy vấn lại SQL (`Notifications`, `NotificationRecipients`, `ImportMarkers`) và đối chiếu spy: Kiểm tra số dòng `:user:` và `:winner:` trong `Notifications` cùng lượt gọi `SendContestWinnerAsync`. 5) Xác nhận hành vi ACK/NACK/DLQ và tính lũy đẳng khi phát lại cùng sự kiện; lưu log đã che PII. |
| 7 | **Dữ liệu để kiểm thử** | RoutingKey: `contest.announced`; Seed: Seed 2 VIP active (User 1, 2) và 1 FREE (User 5); SMTP=bật; Event: ContestId=3213, WinnerEntryId=4213, WinnerUserId=1, WinnerEmail='w13@example.test'. |
| 8 | **Kết quả mong đợi** | Tạo 3 bản ghi `Notifications` cho tập VIP (không gửi cho FREE User 5) với tiền tố `contest.announced:3213:4213`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationEventProcessor.ProcessContestWinnerAsync; EmailDispatcher.SendContestWinnerAsync. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 129. NOT-EVENT-0129 — Event contest.announced — Kịch bản công bố nhà vô địch cuộc thi #14 (Winner là Guest/Non-VIP) [NOT-EVENT-0129]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 129 |
| 2 | **ID/Mã kiểm thử** | NOT-EVENT-0129 |
| 3 | **Tên kiểm thử** | Event contest.announced — Kịch bản công bố nhà vô địch cuộc thi #14 (Winner là Guest/Non-VIP) [NOT-EVENT-0129] |
| 4 | **Mô tả kiểm thử** | Xác minh `ProcessContestWinnerAsync` phát thông báo toàn tệp VIP, vinh danh nhà vô địch và gửi email giải thưởng: Kịch bản công bố nhà vô địch cuộc thi #14 (Winner là Guest/Non-VIP). |
| 5 | **Môi trường kiểm thử** | Môi trường Integration QA cô lập cho NotificationEventProcessor, RabbitMqNotificationWorker, EmailDispatcher và LegacyNotificationImporter; NotificationDbContext riêng, RabbitMQ broker/channel giả lập theo dõi ExchangeDeclare/QueueDeclare/BasicAck/BasicNack(requeue) và Dead-Letter Queue `jamesthew.notification.dead.queue`; spy cho NotificationsHub, ContestLiveHub, FCM và SMTP; không kết nối dịch vụ ngoài. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và cấu hình dữ liệu nền/stub: Seed 2 VIP active (User 1, 2) và 1 FREE (User 5); SMTP=bật. 2) Đóng gói payload sự kiện (IntegrationEventEnvelope v1 hoặc legacy JSON) và kích hoạt: RoutingKey=`contest.announced`, Payload: ContestId=3214, WinnerEntryId=4214, WinnerUserId=null, WinnerEmail='w14@example.test'. 3) Theo dõi luồng xử lý tại `NotificationEventProcessor` / `RabbitMqNotificationWorker` (hoặc Importer/EmailDispatcher). 4) Truy vấn lại SQL (`Notifications`, `NotificationRecipients`, `ImportMarkers`) và đối chiếu spy: Kiểm tra số dòng `:user:` và `:winner:` trong `Notifications` cùng lượt gọi `SendContestWinnerAsync`. 5) Xác nhận hành vi ACK/NACK/DLQ và tính lũy đẳng khi phát lại cùng sự kiện; lưu log đã che PII. |
| 7 | **Dữ liệu để kiểm thử** | RoutingKey: `contest.announced`; Seed: Seed 2 VIP active (User 1, 2) và 1 FREE (User 5); SMTP=bật; Event: ContestId=3214, WinnerEntryId=4214, WinnerUserId=null, WinnerEmail='w14@example.test'. |
| 8 | **Kết quả mong đợi** | Tạo 2 bản ghi `Notifications` cho tập VIP (không gửi cho FREE User 5) với tiền tố `contest.announced:3214:4214`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationEventProcessor.ProcessContestWinnerAsync; EmailDispatcher.SendContestWinnerAsync. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 130. NOT-EVENT-0130 — Event contest.announced — Kịch bản công bố nhà vô địch cuộc thi #15 (Winner là VIP) [NOT-EVENT-0130]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 130 |
| 2 | **ID/Mã kiểm thử** | NOT-EVENT-0130 |
| 3 | **Tên kiểm thử** | Event contest.announced — Kịch bản công bố nhà vô địch cuộc thi #15 (Winner là VIP) [NOT-EVENT-0130] |
| 4 | **Mô tả kiểm thử** | Xác minh `ProcessContestWinnerAsync` phát thông báo toàn tệp VIP, vinh danh nhà vô địch và gửi email giải thưởng: Kịch bản công bố nhà vô địch cuộc thi #15 (Winner là VIP). |
| 5 | **Môi trường kiểm thử** | Môi trường Integration QA cô lập cho NotificationEventProcessor, RabbitMqNotificationWorker, EmailDispatcher và LegacyNotificationImporter; NotificationDbContext riêng, RabbitMQ broker/channel giả lập theo dõi ExchangeDeclare/QueueDeclare/BasicAck/BasicNack(requeue) và Dead-Letter Queue `jamesthew.notification.dead.queue`; spy cho NotificationsHub, ContestLiveHub, FCM và SMTP; không kết nối dịch vụ ngoài. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và cấu hình dữ liệu nền/stub: Seed 2 VIP active (User 1, 2) và 1 FREE (User 5); SMTP=tắt. 2) Đóng gói payload sự kiện (IntegrationEventEnvelope v1 hoặc legacy JSON) và kích hoạt: RoutingKey=`contest.announced`, Payload: ContestId=3215, WinnerEntryId=4215, WinnerUserId=1, WinnerEmail='w15@example.test'. 3) Theo dõi luồng xử lý tại `NotificationEventProcessor` / `RabbitMqNotificationWorker` (hoặc Importer/EmailDispatcher). 4) Truy vấn lại SQL (`Notifications`, `NotificationRecipients`, `ImportMarkers`) và đối chiếu spy: Kiểm tra số dòng `:user:` và `:winner:` trong `Notifications` cùng lượt gọi `SendContestWinnerAsync`. 5) Xác nhận hành vi ACK/NACK/DLQ và tính lũy đẳng khi phát lại cùng sự kiện; lưu log đã che PII. |
| 7 | **Dữ liệu để kiểm thử** | RoutingKey: `contest.announced`; Seed: Seed 2 VIP active (User 1, 2) và 1 FREE (User 5); SMTP=tắt; Event: ContestId=3215, WinnerEntryId=4215, WinnerUserId=1, WinnerEmail='w15@example.test'. |
| 8 | **Kết quả mong đợi** | Tạo 3 bản ghi `Notifications` cho tập VIP (không gửi cho FREE User 5) với tiền tố `contest.announced:3215:4215`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationEventProcessor.ProcessContestWinnerAsync; EmailDispatcher.SendContestWinnerAsync. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 131. NOT-EVENT-0131 — Event contest.announced — Kịch bản công bố nhà vô địch cuộc thi #16 (Winner là Guest/Non-VIP) [NOT-EVENT-0131]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 131 |
| 2 | **ID/Mã kiểm thử** | NOT-EVENT-0131 |
| 3 | **Tên kiểm thử** | Event contest.announced — Kịch bản công bố nhà vô địch cuộc thi #16 (Winner là Guest/Non-VIP) [NOT-EVENT-0131] |
| 4 | **Mô tả kiểm thử** | Xác minh `ProcessContestWinnerAsync` phát thông báo toàn tệp VIP, vinh danh nhà vô địch và gửi email giải thưởng: Kịch bản công bố nhà vô địch cuộc thi #16 (Winner là Guest/Non-VIP). |
| 5 | **Môi trường kiểm thử** | Môi trường Integration QA cô lập cho NotificationEventProcessor, RabbitMqNotificationWorker, EmailDispatcher và LegacyNotificationImporter; NotificationDbContext riêng, RabbitMQ broker/channel giả lập theo dõi ExchangeDeclare/QueueDeclare/BasicAck/BasicNack(requeue) và Dead-Letter Queue `jamesthew.notification.dead.queue`; spy cho NotificationsHub, ContestLiveHub, FCM và SMTP; không kết nối dịch vụ ngoài. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và cấu hình dữ liệu nền/stub: Seed 2 VIP active (User 1, 2) và 1 FREE (User 5); SMTP=bật. 2) Đóng gói payload sự kiện (IntegrationEventEnvelope v1 hoặc legacy JSON) và kích hoạt: RoutingKey=`contest.announced`, Payload: ContestId=3216, WinnerEntryId=4216, WinnerUserId=null, WinnerEmail='w16@example.test'. 3) Theo dõi luồng xử lý tại `NotificationEventProcessor` / `RabbitMqNotificationWorker` (hoặc Importer/EmailDispatcher). 4) Truy vấn lại SQL (`Notifications`, `NotificationRecipients`, `ImportMarkers`) và đối chiếu spy: Kiểm tra số dòng `:user:` và `:winner:` trong `Notifications` cùng lượt gọi `SendContestWinnerAsync`. 5) Xác nhận hành vi ACK/NACK/DLQ và tính lũy đẳng khi phát lại cùng sự kiện; lưu log đã che PII. |
| 7 | **Dữ liệu để kiểm thử** | RoutingKey: `contest.announced`; Seed: Seed 2 VIP active (User 1, 2) và 1 FREE (User 5); SMTP=bật; Event: ContestId=3216, WinnerEntryId=4216, WinnerUserId=null, WinnerEmail='w16@example.test'. |
| 8 | **Kết quả mong đợi** | Tạo 2 bản ghi `Notifications` cho tập VIP (không gửi cho FREE User 5) với tiền tố `contest.announced:3216:4216`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationEventProcessor.ProcessContestWinnerAsync; EmailDispatcher.SendContestWinnerAsync. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 132. NOT-EVENT-0132 — Event contest.announced — Kịch bản công bố nhà vô địch cuộc thi #17 (Winner là VIP) [NOT-EVENT-0132]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 132 |
| 2 | **ID/Mã kiểm thử** | NOT-EVENT-0132 |
| 3 | **Tên kiểm thử** | Event contest.announced — Kịch bản công bố nhà vô địch cuộc thi #17 (Winner là VIP) [NOT-EVENT-0132] |
| 4 | **Mô tả kiểm thử** | Xác minh `ProcessContestWinnerAsync` phát thông báo toàn tệp VIP, vinh danh nhà vô địch và gửi email giải thưởng: Kịch bản công bố nhà vô địch cuộc thi #17 (Winner là VIP). |
| 5 | **Môi trường kiểm thử** | Môi trường Integration QA cô lập cho NotificationEventProcessor, RabbitMqNotificationWorker, EmailDispatcher và LegacyNotificationImporter; NotificationDbContext riêng, RabbitMQ broker/channel giả lập theo dõi ExchangeDeclare/QueueDeclare/BasicAck/BasicNack(requeue) và Dead-Letter Queue `jamesthew.notification.dead.queue`; spy cho NotificationsHub, ContestLiveHub, FCM và SMTP; không kết nối dịch vụ ngoài. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và cấu hình dữ liệu nền/stub: Seed 2 VIP active (User 1, 2) và 1 FREE (User 5); SMTP=bật. 2) Đóng gói payload sự kiện (IntegrationEventEnvelope v1 hoặc legacy JSON) và kích hoạt: RoutingKey=`contest.announced`, Payload: ContestId=3217, WinnerEntryId=4217, WinnerUserId=1, WinnerEmail='w17@example.test'. 3) Theo dõi luồng xử lý tại `NotificationEventProcessor` / `RabbitMqNotificationWorker` (hoặc Importer/EmailDispatcher). 4) Truy vấn lại SQL (`Notifications`, `NotificationRecipients`, `ImportMarkers`) và đối chiếu spy: Kiểm tra số dòng `:user:` và `:winner:` trong `Notifications` cùng lượt gọi `SendContestWinnerAsync`. 5) Xác nhận hành vi ACK/NACK/DLQ và tính lũy đẳng khi phát lại cùng sự kiện; lưu log đã che PII. |
| 7 | **Dữ liệu để kiểm thử** | RoutingKey: `contest.announced`; Seed: Seed 2 VIP active (User 1, 2) và 1 FREE (User 5); SMTP=bật; Event: ContestId=3217, WinnerEntryId=4217, WinnerUserId=1, WinnerEmail='w17@example.test'. |
| 8 | **Kết quả mong đợi** | Tạo 3 bản ghi `Notifications` cho tập VIP (không gửi cho FREE User 5) với tiền tố `contest.announced:3217:4217`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationEventProcessor.ProcessContestWinnerAsync; EmailDispatcher.SendContestWinnerAsync. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 133. NOT-EVENT-0133 — Event contest.announced — Kịch bản công bố nhà vô địch cuộc thi #18 (Winner là Guest/Non-VIP) [NOT-EVENT-0133]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 133 |
| 2 | **ID/Mã kiểm thử** | NOT-EVENT-0133 |
| 3 | **Tên kiểm thử** | Event contest.announced — Kịch bản công bố nhà vô địch cuộc thi #18 (Winner là Guest/Non-VIP) [NOT-EVENT-0133] |
| 4 | **Mô tả kiểm thử** | Xác minh `ProcessContestWinnerAsync` phát thông báo toàn tệp VIP, vinh danh nhà vô địch và gửi email giải thưởng: Kịch bản công bố nhà vô địch cuộc thi #18 (Winner là Guest/Non-VIP). |
| 5 | **Môi trường kiểm thử** | Môi trường Integration QA cô lập cho NotificationEventProcessor, RabbitMqNotificationWorker, EmailDispatcher và LegacyNotificationImporter; NotificationDbContext riêng, RabbitMQ broker/channel giả lập theo dõi ExchangeDeclare/QueueDeclare/BasicAck/BasicNack(requeue) và Dead-Letter Queue `jamesthew.notification.dead.queue`; spy cho NotificationsHub, ContestLiveHub, FCM và SMTP; không kết nối dịch vụ ngoài. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và cấu hình dữ liệu nền/stub: Seed 2 VIP active (User 1, 2) và 1 FREE (User 5); SMTP=tắt. 2) Đóng gói payload sự kiện (IntegrationEventEnvelope v1 hoặc legacy JSON) và kích hoạt: RoutingKey=`contest.announced`, Payload: ContestId=3218, WinnerEntryId=4218, WinnerUserId=null, WinnerEmail='w18@example.test'. 3) Theo dõi luồng xử lý tại `NotificationEventProcessor` / `RabbitMqNotificationWorker` (hoặc Importer/EmailDispatcher). 4) Truy vấn lại SQL (`Notifications`, `NotificationRecipients`, `ImportMarkers`) và đối chiếu spy: Kiểm tra số dòng `:user:` và `:winner:` trong `Notifications` cùng lượt gọi `SendContestWinnerAsync`. 5) Xác nhận hành vi ACK/NACK/DLQ và tính lũy đẳng khi phát lại cùng sự kiện; lưu log đã che PII. |
| 7 | **Dữ liệu để kiểm thử** | RoutingKey: `contest.announced`; Seed: Seed 2 VIP active (User 1, 2) và 1 FREE (User 5); SMTP=tắt; Event: ContestId=3218, WinnerEntryId=4218, WinnerUserId=null, WinnerEmail='w18@example.test'. |
| 8 | **Kết quả mong đợi** | Tạo 2 bản ghi `Notifications` cho tập VIP (không gửi cho FREE User 5) với tiền tố `contest.announced:3218:4218`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationEventProcessor.ProcessContestWinnerAsync; EmailDispatcher.SendContestWinnerAsync. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 134. NOT-EVENT-0134 — Event contest.announced — Kịch bản công bố nhà vô địch cuộc thi #19 (Winner là VIP) [NOT-EVENT-0134]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 134 |
| 2 | **ID/Mã kiểm thử** | NOT-EVENT-0134 |
| 3 | **Tên kiểm thử** | Event contest.announced — Kịch bản công bố nhà vô địch cuộc thi #19 (Winner là VIP) [NOT-EVENT-0134] |
| 4 | **Mô tả kiểm thử** | Xác minh `ProcessContestWinnerAsync` phát thông báo toàn tệp VIP, vinh danh nhà vô địch và gửi email giải thưởng: Kịch bản công bố nhà vô địch cuộc thi #19 (Winner là VIP). |
| 5 | **Môi trường kiểm thử** | Môi trường Integration QA cô lập cho NotificationEventProcessor, RabbitMqNotificationWorker, EmailDispatcher và LegacyNotificationImporter; NotificationDbContext riêng, RabbitMQ broker/channel giả lập theo dõi ExchangeDeclare/QueueDeclare/BasicAck/BasicNack(requeue) và Dead-Letter Queue `jamesthew.notification.dead.queue`; spy cho NotificationsHub, ContestLiveHub, FCM và SMTP; không kết nối dịch vụ ngoài. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và cấu hình dữ liệu nền/stub: Seed 2 VIP active (User 1, 2) và 1 FREE (User 5); SMTP=bật. 2) Đóng gói payload sự kiện (IntegrationEventEnvelope v1 hoặc legacy JSON) và kích hoạt: RoutingKey=`contest.announced`, Payload: ContestId=3219, WinnerEntryId=4219, WinnerUserId=1, WinnerEmail='w19@example.test'. 3) Theo dõi luồng xử lý tại `NotificationEventProcessor` / `RabbitMqNotificationWorker` (hoặc Importer/EmailDispatcher). 4) Truy vấn lại SQL (`Notifications`, `NotificationRecipients`, `ImportMarkers`) và đối chiếu spy: Kiểm tra số dòng `:user:` và `:winner:` trong `Notifications` cùng lượt gọi `SendContestWinnerAsync`. 5) Xác nhận hành vi ACK/NACK/DLQ và tính lũy đẳng khi phát lại cùng sự kiện; lưu log đã che PII. |
| 7 | **Dữ liệu để kiểm thử** | RoutingKey: `contest.announced`; Seed: Seed 2 VIP active (User 1, 2) và 1 FREE (User 5); SMTP=bật; Event: ContestId=3219, WinnerEntryId=4219, WinnerUserId=1, WinnerEmail='w19@example.test'. |
| 8 | **Kết quả mong đợi** | Tạo 3 bản ghi `Notifications` cho tập VIP (không gửi cho FREE User 5) với tiền tố `contest.announced:3219:4219`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationEventProcessor.ProcessContestWinnerAsync; EmailDispatcher.SendContestWinnerAsync. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 135. NOT-EVENT-0135 — Event contest.announced — Kịch bản công bố nhà vô địch cuộc thi #20 (Winner là Guest/Non-VIP) [NOT-EVENT-0135]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 135 |
| 2 | **ID/Mã kiểm thử** | NOT-EVENT-0135 |
| 3 | **Tên kiểm thử** | Event contest.announced — Kịch bản công bố nhà vô địch cuộc thi #20 (Winner là Guest/Non-VIP) [NOT-EVENT-0135] |
| 4 | **Mô tả kiểm thử** | Xác minh `ProcessContestWinnerAsync` phát thông báo toàn tệp VIP, vinh danh nhà vô địch và gửi email giải thưởng: Kịch bản công bố nhà vô địch cuộc thi #20 (Winner là Guest/Non-VIP). |
| 5 | **Môi trường kiểm thử** | Môi trường Integration QA cô lập cho NotificationEventProcessor, RabbitMqNotificationWorker, EmailDispatcher và LegacyNotificationImporter; NotificationDbContext riêng, RabbitMQ broker/channel giả lập theo dõi ExchangeDeclare/QueueDeclare/BasicAck/BasicNack(requeue) và Dead-Letter Queue `jamesthew.notification.dead.queue`; spy cho NotificationsHub, ContestLiveHub, FCM và SMTP; không kết nối dịch vụ ngoài. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và cấu hình dữ liệu nền/stub: Seed 2 VIP active (User 1, 2) và 1 FREE (User 5); SMTP=bật. 2) Đóng gói payload sự kiện (IntegrationEventEnvelope v1 hoặc legacy JSON) và kích hoạt: RoutingKey=`contest.announced`, Payload: ContestId=3220, WinnerEntryId=4220, WinnerUserId=null, WinnerEmail='w20@example.test'. 3) Theo dõi luồng xử lý tại `NotificationEventProcessor` / `RabbitMqNotificationWorker` (hoặc Importer/EmailDispatcher). 4) Truy vấn lại SQL (`Notifications`, `NotificationRecipients`, `ImportMarkers`) và đối chiếu spy: Kiểm tra số dòng `:user:` và `:winner:` trong `Notifications` cùng lượt gọi `SendContestWinnerAsync`. 5) Xác nhận hành vi ACK/NACK/DLQ và tính lũy đẳng khi phát lại cùng sự kiện; lưu log đã che PII. |
| 7 | **Dữ liệu để kiểm thử** | RoutingKey: `contest.announced`; Seed: Seed 2 VIP active (User 1, 2) và 1 FREE (User 5); SMTP=bật; Event: ContestId=3220, WinnerEntryId=4220, WinnerUserId=null, WinnerEmail='w20@example.test'. |
| 8 | **Kết quả mong đợi** | Tạo 2 bản ghi `Notifications` cho tập VIP (không gửi cho FREE User 5) với tiền tố `contest.announced:3220:4220`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationEventProcessor.ProcessContestWinnerAsync; EmailDispatcher.SendContestWinnerAsync. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 136. NOT-EVENT-0136 — Event contest.announced — Kịch bản công bố nhà vô địch cuộc thi #21 (Winner là VIP) [NOT-EVENT-0136]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 136 |
| 2 | **ID/Mã kiểm thử** | NOT-EVENT-0136 |
| 3 | **Tên kiểm thử** | Event contest.announced — Kịch bản công bố nhà vô địch cuộc thi #21 (Winner là VIP) [NOT-EVENT-0136] |
| 4 | **Mô tả kiểm thử** | Xác minh `ProcessContestWinnerAsync` phát thông báo toàn tệp VIP, vinh danh nhà vô địch và gửi email giải thưởng: Kịch bản công bố nhà vô địch cuộc thi #21 (Winner là VIP). |
| 5 | **Môi trường kiểm thử** | Môi trường Integration QA cô lập cho NotificationEventProcessor, RabbitMqNotificationWorker, EmailDispatcher và LegacyNotificationImporter; NotificationDbContext riêng, RabbitMQ broker/channel giả lập theo dõi ExchangeDeclare/QueueDeclare/BasicAck/BasicNack(requeue) và Dead-Letter Queue `jamesthew.notification.dead.queue`; spy cho NotificationsHub, ContestLiveHub, FCM và SMTP; không kết nối dịch vụ ngoài. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và cấu hình dữ liệu nền/stub: Seed 2 VIP active (User 1, 2) và 1 FREE (User 5); SMTP=tắt. 2) Đóng gói payload sự kiện (IntegrationEventEnvelope v1 hoặc legacy JSON) và kích hoạt: RoutingKey=`contest.announced`, Payload: ContestId=3221, WinnerEntryId=4221, WinnerUserId=1, WinnerEmail='w21@example.test'. 3) Theo dõi luồng xử lý tại `NotificationEventProcessor` / `RabbitMqNotificationWorker` (hoặc Importer/EmailDispatcher). 4) Truy vấn lại SQL (`Notifications`, `NotificationRecipients`, `ImportMarkers`) và đối chiếu spy: Kiểm tra số dòng `:user:` và `:winner:` trong `Notifications` cùng lượt gọi `SendContestWinnerAsync`. 5) Xác nhận hành vi ACK/NACK/DLQ và tính lũy đẳng khi phát lại cùng sự kiện; lưu log đã che PII. |
| 7 | **Dữ liệu để kiểm thử** | RoutingKey: `contest.announced`; Seed: Seed 2 VIP active (User 1, 2) và 1 FREE (User 5); SMTP=tắt; Event: ContestId=3221, WinnerEntryId=4221, WinnerUserId=1, WinnerEmail='w21@example.test'. |
| 8 | **Kết quả mong đợi** | Tạo 3 bản ghi `Notifications` cho tập VIP (không gửi cho FREE User 5) với tiền tố `contest.announced:3221:4221`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationEventProcessor.ProcessContestWinnerAsync; EmailDispatcher.SendContestWinnerAsync. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 137. NOT-EVENT-0137 — Event contest.announced — Kịch bản công bố nhà vô địch cuộc thi #22 (Winner là Guest/Non-VIP) [NOT-EVENT-0137]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 137 |
| 2 | **ID/Mã kiểm thử** | NOT-EVENT-0137 |
| 3 | **Tên kiểm thử** | Event contest.announced — Kịch bản công bố nhà vô địch cuộc thi #22 (Winner là Guest/Non-VIP) [NOT-EVENT-0137] |
| 4 | **Mô tả kiểm thử** | Xác minh `ProcessContestWinnerAsync` phát thông báo toàn tệp VIP, vinh danh nhà vô địch và gửi email giải thưởng: Kịch bản công bố nhà vô địch cuộc thi #22 (Winner là Guest/Non-VIP). |
| 5 | **Môi trường kiểm thử** | Môi trường Integration QA cô lập cho NotificationEventProcessor, RabbitMqNotificationWorker, EmailDispatcher và LegacyNotificationImporter; NotificationDbContext riêng, RabbitMQ broker/channel giả lập theo dõi ExchangeDeclare/QueueDeclare/BasicAck/BasicNack(requeue) và Dead-Letter Queue `jamesthew.notification.dead.queue`; spy cho NotificationsHub, ContestLiveHub, FCM và SMTP; không kết nối dịch vụ ngoài. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và cấu hình dữ liệu nền/stub: Seed 2 VIP active (User 1, 2) và 1 FREE (User 5); SMTP=bật. 2) Đóng gói payload sự kiện (IntegrationEventEnvelope v1 hoặc legacy JSON) và kích hoạt: RoutingKey=`contest.announced`, Payload: ContestId=3222, WinnerEntryId=4222, WinnerUserId=null, WinnerEmail='w22@example.test'. 3) Theo dõi luồng xử lý tại `NotificationEventProcessor` / `RabbitMqNotificationWorker` (hoặc Importer/EmailDispatcher). 4) Truy vấn lại SQL (`Notifications`, `NotificationRecipients`, `ImportMarkers`) và đối chiếu spy: Kiểm tra số dòng `:user:` và `:winner:` trong `Notifications` cùng lượt gọi `SendContestWinnerAsync`. 5) Xác nhận hành vi ACK/NACK/DLQ và tính lũy đẳng khi phát lại cùng sự kiện; lưu log đã che PII. |
| 7 | **Dữ liệu để kiểm thử** | RoutingKey: `contest.announced`; Seed: Seed 2 VIP active (User 1, 2) và 1 FREE (User 5); SMTP=bật; Event: ContestId=3222, WinnerEntryId=4222, WinnerUserId=null, WinnerEmail='w22@example.test'. |
| 8 | **Kết quả mong đợi** | Tạo 2 bản ghi `Notifications` cho tập VIP (không gửi cho FREE User 5) với tiền tố `contest.announced:3222:4222`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationEventProcessor.ProcessContestWinnerAsync; EmailDispatcher.SendContestWinnerAsync. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 138. NOT-EVENT-0138 — Event contest.announced — Kịch bản công bố nhà vô địch cuộc thi #23 (Winner là VIP) [NOT-EVENT-0138]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 138 |
| 2 | **ID/Mã kiểm thử** | NOT-EVENT-0138 |
| 3 | **Tên kiểm thử** | Event contest.announced — Kịch bản công bố nhà vô địch cuộc thi #23 (Winner là VIP) [NOT-EVENT-0138] |
| 4 | **Mô tả kiểm thử** | Xác minh `ProcessContestWinnerAsync` phát thông báo toàn tệp VIP, vinh danh nhà vô địch và gửi email giải thưởng: Kịch bản công bố nhà vô địch cuộc thi #23 (Winner là VIP). |
| 5 | **Môi trường kiểm thử** | Môi trường Integration QA cô lập cho NotificationEventProcessor, RabbitMqNotificationWorker, EmailDispatcher và LegacyNotificationImporter; NotificationDbContext riêng, RabbitMQ broker/channel giả lập theo dõi ExchangeDeclare/QueueDeclare/BasicAck/BasicNack(requeue) và Dead-Letter Queue `jamesthew.notification.dead.queue`; spy cho NotificationsHub, ContestLiveHub, FCM và SMTP; không kết nối dịch vụ ngoài. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và cấu hình dữ liệu nền/stub: Seed 2 VIP active (User 1, 2) và 1 FREE (User 5); SMTP=bật. 2) Đóng gói payload sự kiện (IntegrationEventEnvelope v1 hoặc legacy JSON) và kích hoạt: RoutingKey=`contest.announced`, Payload: ContestId=3223, WinnerEntryId=4223, WinnerUserId=1, WinnerEmail='w23@example.test'. 3) Theo dõi luồng xử lý tại `NotificationEventProcessor` / `RabbitMqNotificationWorker` (hoặc Importer/EmailDispatcher). 4) Truy vấn lại SQL (`Notifications`, `NotificationRecipients`, `ImportMarkers`) và đối chiếu spy: Kiểm tra số dòng `:user:` và `:winner:` trong `Notifications` cùng lượt gọi `SendContestWinnerAsync`. 5) Xác nhận hành vi ACK/NACK/DLQ và tính lũy đẳng khi phát lại cùng sự kiện; lưu log đã che PII. |
| 7 | **Dữ liệu để kiểm thử** | RoutingKey: `contest.announced`; Seed: Seed 2 VIP active (User 1, 2) và 1 FREE (User 5); SMTP=bật; Event: ContestId=3223, WinnerEntryId=4223, WinnerUserId=1, WinnerEmail='w23@example.test'. |
| 8 | **Kết quả mong đợi** | Tạo 3 bản ghi `Notifications` cho tập VIP (không gửi cho FREE User 5) với tiền tố `contest.announced:3223:4223`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationEventProcessor.ProcessContestWinnerAsync; EmailDispatcher.SendContestWinnerAsync. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 139. NOT-EVENT-0139 — Event contest.announced — Kịch bản công bố nhà vô địch cuộc thi #24 (Winner là Guest/Non-VIP) [NOT-EVENT-0139]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 139 |
| 2 | **ID/Mã kiểm thử** | NOT-EVENT-0139 |
| 3 | **Tên kiểm thử** | Event contest.announced — Kịch bản công bố nhà vô địch cuộc thi #24 (Winner là Guest/Non-VIP) [NOT-EVENT-0139] |
| 4 | **Mô tả kiểm thử** | Xác minh `ProcessContestWinnerAsync` phát thông báo toàn tệp VIP, vinh danh nhà vô địch và gửi email giải thưởng: Kịch bản công bố nhà vô địch cuộc thi #24 (Winner là Guest/Non-VIP). |
| 5 | **Môi trường kiểm thử** | Môi trường Integration QA cô lập cho NotificationEventProcessor, RabbitMqNotificationWorker, EmailDispatcher và LegacyNotificationImporter; NotificationDbContext riêng, RabbitMQ broker/channel giả lập theo dõi ExchangeDeclare/QueueDeclare/BasicAck/BasicNack(requeue) và Dead-Letter Queue `jamesthew.notification.dead.queue`; spy cho NotificationsHub, ContestLiveHub, FCM và SMTP; không kết nối dịch vụ ngoài. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và cấu hình dữ liệu nền/stub: Seed 2 VIP active (User 1, 2) và 1 FREE (User 5); SMTP=tắt. 2) Đóng gói payload sự kiện (IntegrationEventEnvelope v1 hoặc legacy JSON) và kích hoạt: RoutingKey=`contest.announced`, Payload: ContestId=3224, WinnerEntryId=4224, WinnerUserId=null, WinnerEmail='w24@example.test'. 3) Theo dõi luồng xử lý tại `NotificationEventProcessor` / `RabbitMqNotificationWorker` (hoặc Importer/EmailDispatcher). 4) Truy vấn lại SQL (`Notifications`, `NotificationRecipients`, `ImportMarkers`) và đối chiếu spy: Kiểm tra số dòng `:user:` và `:winner:` trong `Notifications` cùng lượt gọi `SendContestWinnerAsync`. 5) Xác nhận hành vi ACK/NACK/DLQ và tính lũy đẳng khi phát lại cùng sự kiện; lưu log đã che PII. |
| 7 | **Dữ liệu để kiểm thử** | RoutingKey: `contest.announced`; Seed: Seed 2 VIP active (User 1, 2) và 1 FREE (User 5); SMTP=tắt; Event: ContestId=3224, WinnerEntryId=4224, WinnerUserId=null, WinnerEmail='w24@example.test'. |
| 8 | **Kết quả mong đợi** | Tạo 2 bản ghi `Notifications` cho tập VIP (không gửi cho FREE User 5) với tiền tố `contest.announced:3224:4224`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationEventProcessor.ProcessContestWinnerAsync; EmailDispatcher.SendContestWinnerAsync. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 140. NOT-EVENT-0140 — Event contest.announced — Kịch bản công bố nhà vô địch cuộc thi #25 (Winner là VIP) [NOT-EVENT-0140]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 140 |
| 2 | **ID/Mã kiểm thử** | NOT-EVENT-0140 |
| 3 | **Tên kiểm thử** | Event contest.announced — Kịch bản công bố nhà vô địch cuộc thi #25 (Winner là VIP) [NOT-EVENT-0140] |
| 4 | **Mô tả kiểm thử** | Xác minh `ProcessContestWinnerAsync` phát thông báo toàn tệp VIP, vinh danh nhà vô địch và gửi email giải thưởng: Kịch bản công bố nhà vô địch cuộc thi #25 (Winner là VIP). |
| 5 | **Môi trường kiểm thử** | Môi trường Integration QA cô lập cho NotificationEventProcessor, RabbitMqNotificationWorker, EmailDispatcher và LegacyNotificationImporter; NotificationDbContext riêng, RabbitMQ broker/channel giả lập theo dõi ExchangeDeclare/QueueDeclare/BasicAck/BasicNack(requeue) và Dead-Letter Queue `jamesthew.notification.dead.queue`; spy cho NotificationsHub, ContestLiveHub, FCM và SMTP; không kết nối dịch vụ ngoài. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và cấu hình dữ liệu nền/stub: Seed 2 VIP active (User 1, 2) và 1 FREE (User 5); SMTP=bật. 2) Đóng gói payload sự kiện (IntegrationEventEnvelope v1 hoặc legacy JSON) và kích hoạt: RoutingKey=`contest.announced`, Payload: ContestId=3225, WinnerEntryId=4225, WinnerUserId=1, WinnerEmail='w25@example.test'. 3) Theo dõi luồng xử lý tại `NotificationEventProcessor` / `RabbitMqNotificationWorker` (hoặc Importer/EmailDispatcher). 4) Truy vấn lại SQL (`Notifications`, `NotificationRecipients`, `ImportMarkers`) và đối chiếu spy: Kiểm tra số dòng `:user:` và `:winner:` trong `Notifications` cùng lượt gọi `SendContestWinnerAsync`. 5) Xác nhận hành vi ACK/NACK/DLQ và tính lũy đẳng khi phát lại cùng sự kiện; lưu log đã che PII. |
| 7 | **Dữ liệu để kiểm thử** | RoutingKey: `contest.announced`; Seed: Seed 2 VIP active (User 1, 2) và 1 FREE (User 5); SMTP=bật; Event: ContestId=3225, WinnerEntryId=4225, WinnerUserId=1, WinnerEmail='w25@example.test'. |
| 8 | **Kết quả mong đợi** | Tạo 3 bản ghi `Notifications` cho tập VIP (không gửi cho FREE User 5) với tiền tố `contest.announced:3225:4225`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationEventProcessor.ProcessContestWinnerAsync; EmailDispatcher.SendContestWinnerAsync. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 141. NOT-EVENT-0141 — Event contest.announced — Kịch bản công bố nhà vô địch cuộc thi #26 (Winner là Guest/Non-VIP) [NOT-EVENT-0141]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 141 |
| 2 | **ID/Mã kiểm thử** | NOT-EVENT-0141 |
| 3 | **Tên kiểm thử** | Event contest.announced — Kịch bản công bố nhà vô địch cuộc thi #26 (Winner là Guest/Non-VIP) [NOT-EVENT-0141] |
| 4 | **Mô tả kiểm thử** | Xác minh `ProcessContestWinnerAsync` phát thông báo toàn tệp VIP, vinh danh nhà vô địch và gửi email giải thưởng: Kịch bản công bố nhà vô địch cuộc thi #26 (Winner là Guest/Non-VIP). |
| 5 | **Môi trường kiểm thử** | Môi trường Integration QA cô lập cho NotificationEventProcessor, RabbitMqNotificationWorker, EmailDispatcher và LegacyNotificationImporter; NotificationDbContext riêng, RabbitMQ broker/channel giả lập theo dõi ExchangeDeclare/QueueDeclare/BasicAck/BasicNack(requeue) và Dead-Letter Queue `jamesthew.notification.dead.queue`; spy cho NotificationsHub, ContestLiveHub, FCM và SMTP; không kết nối dịch vụ ngoài. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và cấu hình dữ liệu nền/stub: Seed 2 VIP active (User 1, 2) và 1 FREE (User 5); SMTP=bật. 2) Đóng gói payload sự kiện (IntegrationEventEnvelope v1 hoặc legacy JSON) và kích hoạt: RoutingKey=`contest.announced`, Payload: ContestId=3226, WinnerEntryId=4226, WinnerUserId=null, WinnerEmail='w26@example.test'. 3) Theo dõi luồng xử lý tại `NotificationEventProcessor` / `RabbitMqNotificationWorker` (hoặc Importer/EmailDispatcher). 4) Truy vấn lại SQL (`Notifications`, `NotificationRecipients`, `ImportMarkers`) và đối chiếu spy: Kiểm tra số dòng `:user:` và `:winner:` trong `Notifications` cùng lượt gọi `SendContestWinnerAsync`. 5) Xác nhận hành vi ACK/NACK/DLQ và tính lũy đẳng khi phát lại cùng sự kiện; lưu log đã che PII. |
| 7 | **Dữ liệu để kiểm thử** | RoutingKey: `contest.announced`; Seed: Seed 2 VIP active (User 1, 2) và 1 FREE (User 5); SMTP=bật; Event: ContestId=3226, WinnerEntryId=4226, WinnerUserId=null, WinnerEmail='w26@example.test'. |
| 8 | **Kết quả mong đợi** | Tạo 2 bản ghi `Notifications` cho tập VIP (không gửi cho FREE User 5) với tiền tố `contest.announced:3226:4226`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationEventProcessor.ProcessContestWinnerAsync; EmailDispatcher.SendContestWinnerAsync. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 142. NOT-EVENT-0142 — Event contest.announced — Kịch bản công bố nhà vô địch cuộc thi #27 (Winner là VIP) [NOT-EVENT-0142]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 142 |
| 2 | **ID/Mã kiểm thử** | NOT-EVENT-0142 |
| 3 | **Tên kiểm thử** | Event contest.announced — Kịch bản công bố nhà vô địch cuộc thi #27 (Winner là VIP) [NOT-EVENT-0142] |
| 4 | **Mô tả kiểm thử** | Xác minh `ProcessContestWinnerAsync` phát thông báo toàn tệp VIP, vinh danh nhà vô địch và gửi email giải thưởng: Kịch bản công bố nhà vô địch cuộc thi #27 (Winner là VIP). |
| 5 | **Môi trường kiểm thử** | Môi trường Integration QA cô lập cho NotificationEventProcessor, RabbitMqNotificationWorker, EmailDispatcher và LegacyNotificationImporter; NotificationDbContext riêng, RabbitMQ broker/channel giả lập theo dõi ExchangeDeclare/QueueDeclare/BasicAck/BasicNack(requeue) và Dead-Letter Queue `jamesthew.notification.dead.queue`; spy cho NotificationsHub, ContestLiveHub, FCM và SMTP; không kết nối dịch vụ ngoài. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và cấu hình dữ liệu nền/stub: Seed 2 VIP active (User 1, 2) và 1 FREE (User 5); SMTP=tắt. 2) Đóng gói payload sự kiện (IntegrationEventEnvelope v1 hoặc legacy JSON) và kích hoạt: RoutingKey=`contest.announced`, Payload: ContestId=3227, WinnerEntryId=4227, WinnerUserId=1, WinnerEmail='w27@example.test'. 3) Theo dõi luồng xử lý tại `NotificationEventProcessor` / `RabbitMqNotificationWorker` (hoặc Importer/EmailDispatcher). 4) Truy vấn lại SQL (`Notifications`, `NotificationRecipients`, `ImportMarkers`) và đối chiếu spy: Kiểm tra số dòng `:user:` và `:winner:` trong `Notifications` cùng lượt gọi `SendContestWinnerAsync`. 5) Xác nhận hành vi ACK/NACK/DLQ và tính lũy đẳng khi phát lại cùng sự kiện; lưu log đã che PII. |
| 7 | **Dữ liệu để kiểm thử** | RoutingKey: `contest.announced`; Seed: Seed 2 VIP active (User 1, 2) và 1 FREE (User 5); SMTP=tắt; Event: ContestId=3227, WinnerEntryId=4227, WinnerUserId=1, WinnerEmail='w27@example.test'. |
| 8 | **Kết quả mong đợi** | Tạo 3 bản ghi `Notifications` cho tập VIP (không gửi cho FREE User 5) với tiền tố `contest.announced:3227:4227`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationEventProcessor.ProcessContestWinnerAsync; EmailDispatcher.SendContestWinnerAsync. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 143. NOT-EVENT-0143 — Event contest.announced — Kịch bản công bố nhà vô địch cuộc thi #28 (Winner là Guest/Non-VIP) [NOT-EVENT-0143]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 143 |
| 2 | **ID/Mã kiểm thử** | NOT-EVENT-0143 |
| 3 | **Tên kiểm thử** | Event contest.announced — Kịch bản công bố nhà vô địch cuộc thi #28 (Winner là Guest/Non-VIP) [NOT-EVENT-0143] |
| 4 | **Mô tả kiểm thử** | Xác minh `ProcessContestWinnerAsync` phát thông báo toàn tệp VIP, vinh danh nhà vô địch và gửi email giải thưởng: Kịch bản công bố nhà vô địch cuộc thi #28 (Winner là Guest/Non-VIP). |
| 5 | **Môi trường kiểm thử** | Môi trường Integration QA cô lập cho NotificationEventProcessor, RabbitMqNotificationWorker, EmailDispatcher và LegacyNotificationImporter; NotificationDbContext riêng, RabbitMQ broker/channel giả lập theo dõi ExchangeDeclare/QueueDeclare/BasicAck/BasicNack(requeue) và Dead-Letter Queue `jamesthew.notification.dead.queue`; spy cho NotificationsHub, ContestLiveHub, FCM và SMTP; không kết nối dịch vụ ngoài. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và cấu hình dữ liệu nền/stub: Seed 2 VIP active (User 1, 2) và 1 FREE (User 5); SMTP=bật. 2) Đóng gói payload sự kiện (IntegrationEventEnvelope v1 hoặc legacy JSON) và kích hoạt: RoutingKey=`contest.announced`, Payload: ContestId=3228, WinnerEntryId=4228, WinnerUserId=null, WinnerEmail='w28@example.test'. 3) Theo dõi luồng xử lý tại `NotificationEventProcessor` / `RabbitMqNotificationWorker` (hoặc Importer/EmailDispatcher). 4) Truy vấn lại SQL (`Notifications`, `NotificationRecipients`, `ImportMarkers`) và đối chiếu spy: Kiểm tra số dòng `:user:` và `:winner:` trong `Notifications` cùng lượt gọi `SendContestWinnerAsync`. 5) Xác nhận hành vi ACK/NACK/DLQ và tính lũy đẳng khi phát lại cùng sự kiện; lưu log đã che PII. |
| 7 | **Dữ liệu để kiểm thử** | RoutingKey: `contest.announced`; Seed: Seed 2 VIP active (User 1, 2) và 1 FREE (User 5); SMTP=bật; Event: ContestId=3228, WinnerEntryId=4228, WinnerUserId=null, WinnerEmail='w28@example.test'. |
| 8 | **Kết quả mong đợi** | Tạo 2 bản ghi `Notifications` cho tập VIP (không gửi cho FREE User 5) với tiền tố `contest.announced:3228:4228`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationEventProcessor.ProcessContestWinnerAsync; EmailDispatcher.SendContestWinnerAsync. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 144. NOT-EVENT-0144 — Event contest.announced — Kịch bản công bố nhà vô địch cuộc thi #29 (Winner là VIP) [NOT-EVENT-0144]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 144 |
| 2 | **ID/Mã kiểm thử** | NOT-EVENT-0144 |
| 3 | **Tên kiểm thử** | Event contest.announced — Kịch bản công bố nhà vô địch cuộc thi #29 (Winner là VIP) [NOT-EVENT-0144] |
| 4 | **Mô tả kiểm thử** | Xác minh `ProcessContestWinnerAsync` phát thông báo toàn tệp VIP, vinh danh nhà vô địch và gửi email giải thưởng: Kịch bản công bố nhà vô địch cuộc thi #29 (Winner là VIP). |
| 5 | **Môi trường kiểm thử** | Môi trường Integration QA cô lập cho NotificationEventProcessor, RabbitMqNotificationWorker, EmailDispatcher và LegacyNotificationImporter; NotificationDbContext riêng, RabbitMQ broker/channel giả lập theo dõi ExchangeDeclare/QueueDeclare/BasicAck/BasicNack(requeue) và Dead-Letter Queue `jamesthew.notification.dead.queue`; spy cho NotificationsHub, ContestLiveHub, FCM và SMTP; không kết nối dịch vụ ngoài. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và cấu hình dữ liệu nền/stub: Seed 2 VIP active (User 1, 2) và 1 FREE (User 5); SMTP=bật. 2) Đóng gói payload sự kiện (IntegrationEventEnvelope v1 hoặc legacy JSON) và kích hoạt: RoutingKey=`contest.announced`, Payload: ContestId=3229, WinnerEntryId=4229, WinnerUserId=1, WinnerEmail='w29@example.test'. 3) Theo dõi luồng xử lý tại `NotificationEventProcessor` / `RabbitMqNotificationWorker` (hoặc Importer/EmailDispatcher). 4) Truy vấn lại SQL (`Notifications`, `NotificationRecipients`, `ImportMarkers`) và đối chiếu spy: Kiểm tra số dòng `:user:` và `:winner:` trong `Notifications` cùng lượt gọi `SendContestWinnerAsync`. 5) Xác nhận hành vi ACK/NACK/DLQ và tính lũy đẳng khi phát lại cùng sự kiện; lưu log đã che PII. |
| 7 | **Dữ liệu để kiểm thử** | RoutingKey: `contest.announced`; Seed: Seed 2 VIP active (User 1, 2) và 1 FREE (User 5); SMTP=bật; Event: ContestId=3229, WinnerEntryId=4229, WinnerUserId=1, WinnerEmail='w29@example.test'. |
| 8 | **Kết quả mong đợi** | Tạo 3 bản ghi `Notifications` cho tập VIP (không gửi cho FREE User 5) với tiền tố `contest.announced:3229:4229`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationEventProcessor.ProcessContestWinnerAsync; EmailDispatcher.SendContestWinnerAsync. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 145. NOT-EVENT-0145 — Event contest.announced — Kịch bản công bố nhà vô địch cuộc thi #30 (Winner là Guest/Non-VIP) [NOT-EVENT-0145]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 145 |
| 2 | **ID/Mã kiểm thử** | NOT-EVENT-0145 |
| 3 | **Tên kiểm thử** | Event contest.announced — Kịch bản công bố nhà vô địch cuộc thi #30 (Winner là Guest/Non-VIP) [NOT-EVENT-0145] |
| 4 | **Mô tả kiểm thử** | Xác minh `ProcessContestWinnerAsync` phát thông báo toàn tệp VIP, vinh danh nhà vô địch và gửi email giải thưởng: Kịch bản công bố nhà vô địch cuộc thi #30 (Winner là Guest/Non-VIP). |
| 5 | **Môi trường kiểm thử** | Môi trường Integration QA cô lập cho NotificationEventProcessor, RabbitMqNotificationWorker, EmailDispatcher và LegacyNotificationImporter; NotificationDbContext riêng, RabbitMQ broker/channel giả lập theo dõi ExchangeDeclare/QueueDeclare/BasicAck/BasicNack(requeue) và Dead-Letter Queue `jamesthew.notification.dead.queue`; spy cho NotificationsHub, ContestLiveHub, FCM và SMTP; không kết nối dịch vụ ngoài. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và cấu hình dữ liệu nền/stub: Seed 2 VIP active (User 1, 2) và 1 FREE (User 5); SMTP=tắt. 2) Đóng gói payload sự kiện (IntegrationEventEnvelope v1 hoặc legacy JSON) và kích hoạt: RoutingKey=`contest.announced`, Payload: ContestId=3230, WinnerEntryId=4230, WinnerUserId=null, WinnerEmail='w30@example.test'. 3) Theo dõi luồng xử lý tại `NotificationEventProcessor` / `RabbitMqNotificationWorker` (hoặc Importer/EmailDispatcher). 4) Truy vấn lại SQL (`Notifications`, `NotificationRecipients`, `ImportMarkers`) và đối chiếu spy: Kiểm tra số dòng `:user:` và `:winner:` trong `Notifications` cùng lượt gọi `SendContestWinnerAsync`. 5) Xác nhận hành vi ACK/NACK/DLQ và tính lũy đẳng khi phát lại cùng sự kiện; lưu log đã che PII. |
| 7 | **Dữ liệu để kiểm thử** | RoutingKey: `contest.announced`; Seed: Seed 2 VIP active (User 1, 2) và 1 FREE (User 5); SMTP=tắt; Event: ContestId=3230, WinnerEntryId=4230, WinnerUserId=null, WinnerEmail='w30@example.test'. |
| 8 | **Kết quả mong đợi** | Tạo 2 bản ghi `Notifications` cho tập VIP (không gửi cho FREE User 5) với tiền tố `contest.announced:3230:4230`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationEventProcessor.ProcessContestWinnerAsync; EmailDispatcher.SendContestWinnerAsync. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 146. NOT-EVENT-0146 — Event contest.vote.casted — Phát sự kiện SignalR `contestVoteUpdated` tới đúng group `contest:{ContestId}` [NOT-EVENT-0146]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 146 |
| 2 | **ID/Mã kiểm thử** | NOT-EVENT-0146 |
| 3 | **Tên kiểm thử** | Event contest.vote.casted — Phát sự kiện SignalR `contestVoteUpdated` tới đúng group `contest:{ContestId}` [NOT-EVENT-0146] |
| 4 | **Mô tả kiểm thử** | Kiểm tra `ProcessContestVoteCastedAsync` cập nhật bảng điểm bình chọn trực tiếp qua `ContestLiveHub`: Phát sự kiện SignalR `contestVoteUpdated` tới đúng group `contest:{ContestId}`. |
| 5 | **Môi trường kiểm thử** | Môi trường Integration QA cô lập cho NotificationEventProcessor, RabbitMqNotificationWorker, EmailDispatcher và LegacyNotificationImporter; NotificationDbContext riêng, RabbitMQ broker/channel giả lập theo dõi ExchangeDeclare/QueueDeclare/BasicAck/BasicNack(requeue) và Dead-Letter Queue `jamesthew.notification.dead.queue`; spy cho NotificationsHub, ContestLiveHub, FCM và SMTP; không kết nối dịch vụ ngoài. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và cấu hình dữ liệu nền/stub: ContestLiveHub spy sẵn sàng. 2) Đóng gói payload sự kiện (IntegrationEventEnvelope v1 hoặc legacy JSON) và kích hoạt: RoutingKey=`contest.vote.casted`, Payload: ContestId=3001, EntryId=4001, TotalVotes=15, VotedAt=2026-12-19T03:00:00Z. 3) Theo dõi luồng xử lý tại `NotificationEventProcessor` / `RabbitMqNotificationWorker` (hoặc Importer/EmailDispatcher). 4) Truy vấn lại SQL (`Notifications`, `NotificationRecipients`, `ImportMarkers`) và đối chiếu spy: Xác nhận payload trên `ContestLiveHub` và đảm bảo bảng `Notifications` vẫn 0 dòng. 5) Xác nhận hành vi ACK/NACK/DLQ và tính lũy đẳng khi phát lại cùng sự kiện; lưu log đã che PII. |
| 7 | **Dữ liệu để kiểm thử** | RoutingKey: `contest.vote.casted`; Seed: ContestLiveHub spy sẵn sàng; Event: ContestId=3001, EntryId=4001, TotalVotes=15, VotedAt=2026-12-19T03:00:00Z. |
| 8 | **Kết quả mong đợi** | Gọi `contestHub.Clients.Group('contest:3001').SendAsync('contestVoteUpdated', { contestId=3001, entryId=4001, totalVotes=15, votedAt=... })`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationEventProcessor.ProcessContestVoteCastedAsync; ContestLiveHub.GroupName. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 147. NOT-EVENT-0147 — Event contest.vote.casted — KHÔNG ghi bất kỳ bản ghi nào vào bảng SQL `Notifications` khi có lượt bình chọn [NOT-EVENT-0147]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 147 |
| 2 | **ID/Mã kiểm thử** | NOT-EVENT-0147 |
| 3 | **Tên kiểm thử** | Event contest.vote.casted — KHÔNG ghi bất kỳ bản ghi nào vào bảng SQL `Notifications` khi có lượt bình chọn [NOT-EVENT-0147] |
| 4 | **Mô tả kiểm thử** | Kiểm tra `ProcessContestVoteCastedAsync` cập nhật bảng điểm bình chọn trực tiếp qua `ContestLiveHub`: KHÔNG ghi bất kỳ bản ghi nào vào bảng SQL `Notifications` khi có lượt bình chọn. |
| 5 | **Môi trường kiểm thử** | Môi trường Integration QA cô lập cho NotificationEventProcessor, RabbitMqNotificationWorker, EmailDispatcher và LegacyNotificationImporter; NotificationDbContext riêng, RabbitMQ broker/channel giả lập theo dõi ExchangeDeclare/QueueDeclare/BasicAck/BasicNack(requeue) và Dead-Letter Queue `jamesthew.notification.dead.queue`; spy cho NotificationsHub, ContestLiveHub, FCM và SMTP; không kết nối dịch vụ ngoài. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và cấu hình dữ liệu nền/stub: DB rỗng. 2) Đóng gói payload sự kiện (IntegrationEventEnvelope v1 hoặc legacy JSON) và kích hoạt: RoutingKey=`contest.vote.casted`, Payload: ContestId=3001, EntryId=4001, TotalVotes=1. 3) Theo dõi luồng xử lý tại `NotificationEventProcessor` / `RabbitMqNotificationWorker` (hoặc Importer/EmailDispatcher). 4) Truy vấn lại SQL (`Notifications`, `NotificationRecipients`, `ImportMarkers`) và đối chiếu spy: Xác nhận payload trên `ContestLiveHub` và đảm bảo bảng `Notifications` vẫn 0 dòng. 5) Xác nhận hành vi ACK/NACK/DLQ và tính lũy đẳng khi phát lại cùng sự kiện; lưu log đã che PII. |
| 7 | **Dữ liệu để kiểm thử** | RoutingKey: `contest.vote.casted`; Seed: DB rỗng; Event: ContestId=3001, EntryId=4001, TotalVotes=1. |
| 8 | **Kết quả mong đợi** | Bảng `Notifications` vẫn có đúng `0` bản ghi (tránh làm ngập hộp thư người dùng mỗi khi có vote). |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationEventProcessor.ProcessContestVoteCastedAsync; ContestLiveHub.GroupName. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 148. NOT-EVENT-0148 — Event contest.vote.casted — KHÔNG kích hoạt FCM push hay gửi Email SMTP khi có lượt bình chọn [NOT-EVENT-0148]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 148 |
| 2 | **ID/Mã kiểm thử** | NOT-EVENT-0148 |
| 3 | **Tên kiểm thử** | Event contest.vote.casted — KHÔNG kích hoạt FCM push hay gửi Email SMTP khi có lượt bình chọn [NOT-EVENT-0148] |
| 4 | **Mô tả kiểm thử** | Kiểm tra `ProcessContestVoteCastedAsync` cập nhật bảng điểm bình chọn trực tiếp qua `ContestLiveHub`: KHÔNG kích hoạt FCM push hay gửi Email SMTP khi có lượt bình chọn. |
| 5 | **Môi trường kiểm thử** | Môi trường Integration QA cô lập cho NotificationEventProcessor, RabbitMqNotificationWorker, EmailDispatcher và LegacyNotificationImporter; NotificationDbContext riêng, RabbitMQ broker/channel giả lập theo dõi ExchangeDeclare/QueueDeclare/BasicAck/BasicNack(requeue) và Dead-Letter Queue `jamesthew.notification.dead.queue`; spy cho NotificationsHub, ContestLiveHub, FCM và SMTP; không kết nối dịch vụ ngoài. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và cấu hình dữ liệu nền/stub: User 1 có FCM token + email, SMTP & FCM đều bật. 2) Đóng gói payload sự kiện (IntegrationEventEnvelope v1 hoặc legacy JSON) và kích hoạt: RoutingKey=`contest.vote.casted`, Payload: ContestId=3001, EntryId=4001, TotalVotes=2. 3) Theo dõi luồng xử lý tại `NotificationEventProcessor` / `RabbitMqNotificationWorker` (hoặc Importer/EmailDispatcher). 4) Truy vấn lại SQL (`Notifications`, `NotificationRecipients`, `ImportMarkers`) và đối chiếu spy: Xác nhận payload trên `ContestLiveHub` và đảm bảo bảng `Notifications` vẫn 0 dòng. 5) Xác nhận hành vi ACK/NACK/DLQ và tính lũy đẳng khi phát lại cùng sự kiện; lưu log đã che PII. |
| 7 | **Dữ liệu để kiểm thử** | RoutingKey: `contest.vote.casted`; Seed: User 1 có FCM token + email, SMTP & FCM đều bật; Event: ContestId=3001, EntryId=4001, TotalVotes=2. |
| 8 | **Kết quả mong đợi** | FCM call count = 0, SMTP call count = 0, NotificationsHub call count = 0 (chỉ phát qua `ContestLiveHub`). |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationEventProcessor.ProcessContestVoteCastedAsync; ContestLiveHub.GroupName. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 149. NOT-EVENT-0149 — Event contest.vote.casted — Cô lập kênh: lượt vote của ContestId=3001 không phát sang group `contest:3002` [NOT-EVENT-0149]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 149 |
| 2 | **ID/Mã kiểm thử** | NOT-EVENT-0149 |
| 3 | **Tên kiểm thử** | Event contest.vote.casted — Cô lập kênh: lượt vote của ContestId=3001 không phát sang group `contest:3002` [NOT-EVENT-0149] |
| 4 | **Mô tả kiểm thử** | Kiểm tra `ProcessContestVoteCastedAsync` cập nhật bảng điểm bình chọn trực tiếp qua `ContestLiveHub`: Cô lập kênh: lượt vote của ContestId=3001 không phát sang group `contest:3002`. |
| 5 | **Môi trường kiểm thử** | Môi trường Integration QA cô lập cho NotificationEventProcessor, RabbitMqNotificationWorker, EmailDispatcher và LegacyNotificationImporter; NotificationDbContext riêng, RabbitMQ broker/channel giả lập theo dõi ExchangeDeclare/QueueDeclare/BasicAck/BasicNack(requeue) và Dead-Letter Queue `jamesthew.notification.dead.queue`; spy cho NotificationsHub, ContestLiveHub, FCM và SMTP; không kết nối dịch vụ ngoài. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và cấu hình dữ liệu nền/stub: Có người xem ở cả `contest:3001` và `contest:3002`. 2) Đóng gói payload sự kiện (IntegrationEventEnvelope v1 hoặc legacy JSON) và kích hoạt: RoutingKey=`contest.vote.casted`, Payload: ContestId=3001, EntryId=4001, TotalVotes=8. 3) Theo dõi luồng xử lý tại `NotificationEventProcessor` / `RabbitMqNotificationWorker` (hoặc Importer/EmailDispatcher). 4) Truy vấn lại SQL (`Notifications`, `NotificationRecipients`, `ImportMarkers`) và đối chiếu spy: Xác nhận payload trên `ContestLiveHub` và đảm bảo bảng `Notifications` vẫn 0 dòng. 5) Xác nhận hành vi ACK/NACK/DLQ và tính lũy đẳng khi phát lại cùng sự kiện; lưu log đã che PII. |
| 7 | **Dữ liệu để kiểm thử** | RoutingKey: `contest.vote.casted`; Seed: Có người xem ở cả `contest:3001` và `contest:3002`; Event: ContestId=3001, EntryId=4001, TotalVotes=8. |
| 8 | **Kết quả mong đợi** | Chỉ group `'contest:3001'` nhận payload; group `'contest:3002'` nhận 0 tin nhắn. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationEventProcessor.ProcessContestVoteCastedAsync; ContestLiveHub.GroupName. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 150. NOT-EVENT-0150 — Event contest.vote.casted — An toàn khi `contestHub` không được inject (`contestHub == null`) -> thoát sớm không lỗi [NOT-EVENT-0150]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 150 |
| 2 | **ID/Mã kiểm thử** | NOT-EVENT-0150 |
| 3 | **Tên kiểm thử** | Event contest.vote.casted — An toàn khi `contestHub` không được inject (`contestHub == null`) -> thoát sớm không lỗi [NOT-EVENT-0150] |
| 4 | **Mô tả kiểm thử** | Kiểm tra `ProcessContestVoteCastedAsync` cập nhật bảng điểm bình chọn trực tiếp qua `ContestLiveHub`: An toàn khi `contestHub` không được inject (`contestHub == null`) -> thoát sớm không lỗi. |
| 5 | **Môi trường kiểm thử** | Môi trường Integration QA cô lập cho NotificationEventProcessor, RabbitMqNotificationWorker, EmailDispatcher và LegacyNotificationImporter; NotificationDbContext riêng, RabbitMQ broker/channel giả lập theo dõi ExchangeDeclare/QueueDeclare/BasicAck/BasicNack(requeue) và Dead-Letter Queue `jamesthew.notification.dead.queue`; spy cho NotificationsHub, ContestLiveHub, FCM và SMTP; không kết nối dịch vụ ngoài. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và cấu hình dữ liệu nền/stub: Khởi tạo `NotificationEventProcessor` với `contestHub: null`. 2) Đóng gói payload sự kiện (IntegrationEventEnvelope v1 hoặc legacy JSON) và kích hoạt: RoutingKey=`contest.vote.casted`, Payload: ContestId=3001, EntryId=4001, TotalVotes=5. 3) Theo dõi luồng xử lý tại `NotificationEventProcessor` / `RabbitMqNotificationWorker` (hoặc Importer/EmailDispatcher). 4) Truy vấn lại SQL (`Notifications`, `NotificationRecipients`, `ImportMarkers`) và đối chiếu spy: Xác nhận payload trên `ContestLiveHub` và đảm bảo bảng `Notifications` vẫn 0 dòng. 5) Xác nhận hành vi ACK/NACK/DLQ và tính lũy đẳng khi phát lại cùng sự kiện; lưu log đã che PII. |
| 7 | **Dữ liệu để kiểm thử** | RoutingKey: `contest.vote.casted`; Seed: Khởi tạo `NotificationEventProcessor` với `contestHub: null`; Event: ContestId=3001, EntryId=4001, TotalVotes=5. |
| 8 | **Kết quả mong đợi** | `if (contestHub is null) return;` hoàn tất êm ái không ném NullReferenceException. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationEventProcessor.ProcessContestVoteCastedAsync; ContestLiveHub.GroupName. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 151. NOT-EVENT-0151 — Event contest.vote.casted — Cập nhật số phiếu realtime #1 (Envelope v1, TotalVotes=10) [NOT-EVENT-0151]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 151 |
| 2 | **ID/Mã kiểm thử** | NOT-EVENT-0151 |
| 3 | **Tên kiểm thử** | Event contest.vote.casted — Cập nhật số phiếu realtime #1 (Envelope v1, TotalVotes=10) [NOT-EVENT-0151] |
| 4 | **Mô tả kiểm thử** | Kiểm tra `ProcessContestVoteCastedAsync` cập nhật bảng điểm bình chọn trực tiếp qua `ContestLiveHub`: Cập nhật số phiếu realtime #1 (Envelope v1, TotalVotes=10). |
| 5 | **Môi trường kiểm thử** | Môi trường Integration QA cô lập cho NotificationEventProcessor, RabbitMqNotificationWorker, EmailDispatcher và LegacyNotificationImporter; NotificationDbContext riêng, RabbitMQ broker/channel giả lập theo dõi ExchangeDeclare/QueueDeclare/BasicAck/BasicNack(requeue) và Dead-Letter Queue `jamesthew.notification.dead.queue`; spy cho NotificationsHub, ContestLiveHub, FCM và SMTP; không kết nối dịch vụ ngoài. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và cấu hình dữ liệu nền/stub: ContestLiveHub spy hoạt động. 2) Đóng gói payload sự kiện (IntegrationEventEnvelope v1 hoặc legacy JSON) và kích hoạt: RoutingKey=`contest.vote.casted`, Payload: Envelope v1: ContestId=3301, EntryId=4301, TotalVotes=10, VotedAt=2026-12-19T04:01:00Z. 3) Theo dõi luồng xử lý tại `NotificationEventProcessor` / `RabbitMqNotificationWorker` (hoặc Importer/EmailDispatcher). 4) Truy vấn lại SQL (`Notifications`, `NotificationRecipients`, `ImportMarkers`) và đối chiếu spy: Xác nhận payload trên `ContestLiveHub` và đảm bảo bảng `Notifications` vẫn 0 dòng. 5) Xác nhận hành vi ACK/NACK/DLQ và tính lũy đẳng khi phát lại cùng sự kiện; lưu log đã che PII. |
| 7 | **Dữ liệu để kiểm thử** | RoutingKey: `contest.vote.casted`; Seed: ContestLiveHub spy hoạt động; Event: Envelope v1: ContestId=3301, EntryId=4301, TotalVotes=10, VotedAt=2026-12-19T04:01:00Z. |
| 8 | **Kết quả mong đợi** | Phát chính xác payload `{"contestId":3301,"entryId":4301,"totalVotes":10}` tới group `'contest:3301'`; 0 bản ghi DB. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationEventProcessor.ProcessContestVoteCastedAsync; ContestLiveHub.GroupName. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 152. NOT-EVENT-0152 — Event contest.vote.casted — Cập nhật số phiếu realtime #2 (Direct JSON, TotalVotes=20) [NOT-EVENT-0152]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 152 |
| 2 | **ID/Mã kiểm thử** | NOT-EVENT-0152 |
| 3 | **Tên kiểm thử** | Event contest.vote.casted — Cập nhật số phiếu realtime #2 (Direct JSON, TotalVotes=20) [NOT-EVENT-0152] |
| 4 | **Mô tả kiểm thử** | Kiểm tra `ProcessContestVoteCastedAsync` cập nhật bảng điểm bình chọn trực tiếp qua `ContestLiveHub`: Cập nhật số phiếu realtime #2 (Direct JSON, TotalVotes=20). |
| 5 | **Môi trường kiểm thử** | Môi trường Integration QA cô lập cho NotificationEventProcessor, RabbitMqNotificationWorker, EmailDispatcher và LegacyNotificationImporter; NotificationDbContext riêng, RabbitMQ broker/channel giả lập theo dõi ExchangeDeclare/QueueDeclare/BasicAck/BasicNack(requeue) và Dead-Letter Queue `jamesthew.notification.dead.queue`; spy cho NotificationsHub, ContestLiveHub, FCM và SMTP; không kết nối dịch vụ ngoài. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và cấu hình dữ liệu nền/stub: ContestLiveHub spy hoạt động. 2) Đóng gói payload sự kiện (IntegrationEventEnvelope v1 hoặc legacy JSON) và kích hoạt: RoutingKey=`contest.vote.casted`, Payload: Direct JSON: ContestId=3302, EntryId=4302, TotalVotes=20, VotedAt=2026-12-19T04:02:00Z. 3) Theo dõi luồng xử lý tại `NotificationEventProcessor` / `RabbitMqNotificationWorker` (hoặc Importer/EmailDispatcher). 4) Truy vấn lại SQL (`Notifications`, `NotificationRecipients`, `ImportMarkers`) và đối chiếu spy: Xác nhận payload trên `ContestLiveHub` và đảm bảo bảng `Notifications` vẫn 0 dòng. 5) Xác nhận hành vi ACK/NACK/DLQ và tính lũy đẳng khi phát lại cùng sự kiện; lưu log đã che PII. |
| 7 | **Dữ liệu để kiểm thử** | RoutingKey: `contest.vote.casted`; Seed: ContestLiveHub spy hoạt động; Event: Direct JSON: ContestId=3302, EntryId=4302, TotalVotes=20, VotedAt=2026-12-19T04:02:00Z. |
| 8 | **Kết quả mong đợi** | Phát chính xác payload `{"contestId":3302,"entryId":4302,"totalVotes":20}` tới group `'contest:3302'`; 0 bản ghi DB. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationEventProcessor.ProcessContestVoteCastedAsync; ContestLiveHub.GroupName. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 153. NOT-EVENT-0153 — Event contest.vote.casted — Cập nhật số phiếu realtime #3 (Envelope v1, TotalVotes=30) [NOT-EVENT-0153]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 153 |
| 2 | **ID/Mã kiểm thử** | NOT-EVENT-0153 |
| 3 | **Tên kiểm thử** | Event contest.vote.casted — Cập nhật số phiếu realtime #3 (Envelope v1, TotalVotes=30) [NOT-EVENT-0153] |
| 4 | **Mô tả kiểm thử** | Kiểm tra `ProcessContestVoteCastedAsync` cập nhật bảng điểm bình chọn trực tiếp qua `ContestLiveHub`: Cập nhật số phiếu realtime #3 (Envelope v1, TotalVotes=30). |
| 5 | **Môi trường kiểm thử** | Môi trường Integration QA cô lập cho NotificationEventProcessor, RabbitMqNotificationWorker, EmailDispatcher và LegacyNotificationImporter; NotificationDbContext riêng, RabbitMQ broker/channel giả lập theo dõi ExchangeDeclare/QueueDeclare/BasicAck/BasicNack(requeue) và Dead-Letter Queue `jamesthew.notification.dead.queue`; spy cho NotificationsHub, ContestLiveHub, FCM và SMTP; không kết nối dịch vụ ngoài. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và cấu hình dữ liệu nền/stub: ContestLiveHub spy hoạt động. 2) Đóng gói payload sự kiện (IntegrationEventEnvelope v1 hoặc legacy JSON) và kích hoạt: RoutingKey=`contest.vote.casted`, Payload: Envelope v1: ContestId=3303, EntryId=4303, TotalVotes=30, VotedAt=2026-12-19T04:03:00Z. 3) Theo dõi luồng xử lý tại `NotificationEventProcessor` / `RabbitMqNotificationWorker` (hoặc Importer/EmailDispatcher). 4) Truy vấn lại SQL (`Notifications`, `NotificationRecipients`, `ImportMarkers`) và đối chiếu spy: Xác nhận payload trên `ContestLiveHub` và đảm bảo bảng `Notifications` vẫn 0 dòng. 5) Xác nhận hành vi ACK/NACK/DLQ và tính lũy đẳng khi phát lại cùng sự kiện; lưu log đã che PII. |
| 7 | **Dữ liệu để kiểm thử** | RoutingKey: `contest.vote.casted`; Seed: ContestLiveHub spy hoạt động; Event: Envelope v1: ContestId=3303, EntryId=4303, TotalVotes=30, VotedAt=2026-12-19T04:03:00Z. |
| 8 | **Kết quả mong đợi** | Phát chính xác payload `{"contestId":3303,"entryId":4303,"totalVotes":30}` tới group `'contest:3303'`; 0 bản ghi DB. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationEventProcessor.ProcessContestVoteCastedAsync; ContestLiveHub.GroupName. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 154. NOT-EVENT-0154 — Event contest.vote.casted — Cập nhật số phiếu realtime #4 (Direct JSON, TotalVotes=40) [NOT-EVENT-0154]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 154 |
| 2 | **ID/Mã kiểm thử** | NOT-EVENT-0154 |
| 3 | **Tên kiểm thử** | Event contest.vote.casted — Cập nhật số phiếu realtime #4 (Direct JSON, TotalVotes=40) [NOT-EVENT-0154] |
| 4 | **Mô tả kiểm thử** | Kiểm tra `ProcessContestVoteCastedAsync` cập nhật bảng điểm bình chọn trực tiếp qua `ContestLiveHub`: Cập nhật số phiếu realtime #4 (Direct JSON, TotalVotes=40). |
| 5 | **Môi trường kiểm thử** | Môi trường Integration QA cô lập cho NotificationEventProcessor, RabbitMqNotificationWorker, EmailDispatcher và LegacyNotificationImporter; NotificationDbContext riêng, RabbitMQ broker/channel giả lập theo dõi ExchangeDeclare/QueueDeclare/BasicAck/BasicNack(requeue) và Dead-Letter Queue `jamesthew.notification.dead.queue`; spy cho NotificationsHub, ContestLiveHub, FCM và SMTP; không kết nối dịch vụ ngoài. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và cấu hình dữ liệu nền/stub: ContestLiveHub spy hoạt động. 2) Đóng gói payload sự kiện (IntegrationEventEnvelope v1 hoặc legacy JSON) và kích hoạt: RoutingKey=`contest.vote.casted`, Payload: Direct JSON: ContestId=3304, EntryId=4304, TotalVotes=40, VotedAt=2026-12-19T04:04:00Z. 3) Theo dõi luồng xử lý tại `NotificationEventProcessor` / `RabbitMqNotificationWorker` (hoặc Importer/EmailDispatcher). 4) Truy vấn lại SQL (`Notifications`, `NotificationRecipients`, `ImportMarkers`) và đối chiếu spy: Xác nhận payload trên `ContestLiveHub` và đảm bảo bảng `Notifications` vẫn 0 dòng. 5) Xác nhận hành vi ACK/NACK/DLQ và tính lũy đẳng khi phát lại cùng sự kiện; lưu log đã che PII. |
| 7 | **Dữ liệu để kiểm thử** | RoutingKey: `contest.vote.casted`; Seed: ContestLiveHub spy hoạt động; Event: Direct JSON: ContestId=3304, EntryId=4304, TotalVotes=40, VotedAt=2026-12-19T04:04:00Z. |
| 8 | **Kết quả mong đợi** | Phát chính xác payload `{"contestId":3304,"entryId":4304,"totalVotes":40}` tới group `'contest:3304'`; 0 bản ghi DB. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationEventProcessor.ProcessContestVoteCastedAsync; ContestLiveHub.GroupName. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 155. NOT-EVENT-0155 — Event contest.vote.casted — Cập nhật số phiếu realtime #5 (Envelope v1, TotalVotes=50) [NOT-EVENT-0155]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 155 |
| 2 | **ID/Mã kiểm thử** | NOT-EVENT-0155 |
| 3 | **Tên kiểm thử** | Event contest.vote.casted — Cập nhật số phiếu realtime #5 (Envelope v1, TotalVotes=50) [NOT-EVENT-0155] |
| 4 | **Mô tả kiểm thử** | Kiểm tra `ProcessContestVoteCastedAsync` cập nhật bảng điểm bình chọn trực tiếp qua `ContestLiveHub`: Cập nhật số phiếu realtime #5 (Envelope v1, TotalVotes=50). |
| 5 | **Môi trường kiểm thử** | Môi trường Integration QA cô lập cho NotificationEventProcessor, RabbitMqNotificationWorker, EmailDispatcher và LegacyNotificationImporter; NotificationDbContext riêng, RabbitMQ broker/channel giả lập theo dõi ExchangeDeclare/QueueDeclare/BasicAck/BasicNack(requeue) và Dead-Letter Queue `jamesthew.notification.dead.queue`; spy cho NotificationsHub, ContestLiveHub, FCM và SMTP; không kết nối dịch vụ ngoài. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và cấu hình dữ liệu nền/stub: ContestLiveHub spy hoạt động. 2) Đóng gói payload sự kiện (IntegrationEventEnvelope v1 hoặc legacy JSON) và kích hoạt: RoutingKey=`contest.vote.casted`, Payload: Envelope v1: ContestId=3300, EntryId=4305, TotalVotes=50, VotedAt=2026-12-19T04:05:00Z. 3) Theo dõi luồng xử lý tại `NotificationEventProcessor` / `RabbitMqNotificationWorker` (hoặc Importer/EmailDispatcher). 4) Truy vấn lại SQL (`Notifications`, `NotificationRecipients`, `ImportMarkers`) và đối chiếu spy: Xác nhận payload trên `ContestLiveHub` và đảm bảo bảng `Notifications` vẫn 0 dòng. 5) Xác nhận hành vi ACK/NACK/DLQ và tính lũy đẳng khi phát lại cùng sự kiện; lưu log đã che PII. |
| 7 | **Dữ liệu để kiểm thử** | RoutingKey: `contest.vote.casted`; Seed: ContestLiveHub spy hoạt động; Event: Envelope v1: ContestId=3300, EntryId=4305, TotalVotes=50, VotedAt=2026-12-19T04:05:00Z. |
| 8 | **Kết quả mong đợi** | Phát chính xác payload `{"contestId":3300,"entryId":4305,"totalVotes":50}` tới group `'contest:3300'`; 0 bản ghi DB. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationEventProcessor.ProcessContestVoteCastedAsync; ContestLiveHub.GroupName. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 156. NOT-EVENT-0156 — Event contest.vote.casted — Cập nhật số phiếu realtime #6 (Direct JSON, TotalVotes=60) [NOT-EVENT-0156]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 156 |
| 2 | **ID/Mã kiểm thử** | NOT-EVENT-0156 |
| 3 | **Tên kiểm thử** | Event contest.vote.casted — Cập nhật số phiếu realtime #6 (Direct JSON, TotalVotes=60) [NOT-EVENT-0156] |
| 4 | **Mô tả kiểm thử** | Kiểm tra `ProcessContestVoteCastedAsync` cập nhật bảng điểm bình chọn trực tiếp qua `ContestLiveHub`: Cập nhật số phiếu realtime #6 (Direct JSON, TotalVotes=60). |
| 5 | **Môi trường kiểm thử** | Môi trường Integration QA cô lập cho NotificationEventProcessor, RabbitMqNotificationWorker, EmailDispatcher và LegacyNotificationImporter; NotificationDbContext riêng, RabbitMQ broker/channel giả lập theo dõi ExchangeDeclare/QueueDeclare/BasicAck/BasicNack(requeue) và Dead-Letter Queue `jamesthew.notification.dead.queue`; spy cho NotificationsHub, ContestLiveHub, FCM và SMTP; không kết nối dịch vụ ngoài. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và cấu hình dữ liệu nền/stub: ContestLiveHub spy hoạt động. 2) Đóng gói payload sự kiện (IntegrationEventEnvelope v1 hoặc legacy JSON) và kích hoạt: RoutingKey=`contest.vote.casted`, Payload: Direct JSON: ContestId=3301, EntryId=4306, TotalVotes=60, VotedAt=2026-12-19T04:06:00Z. 3) Theo dõi luồng xử lý tại `NotificationEventProcessor` / `RabbitMqNotificationWorker` (hoặc Importer/EmailDispatcher). 4) Truy vấn lại SQL (`Notifications`, `NotificationRecipients`, `ImportMarkers`) và đối chiếu spy: Xác nhận payload trên `ContestLiveHub` và đảm bảo bảng `Notifications` vẫn 0 dòng. 5) Xác nhận hành vi ACK/NACK/DLQ và tính lũy đẳng khi phát lại cùng sự kiện; lưu log đã che PII. |
| 7 | **Dữ liệu để kiểm thử** | RoutingKey: `contest.vote.casted`; Seed: ContestLiveHub spy hoạt động; Event: Direct JSON: ContestId=3301, EntryId=4306, TotalVotes=60, VotedAt=2026-12-19T04:06:00Z. |
| 8 | **Kết quả mong đợi** | Phát chính xác payload `{"contestId":3301,"entryId":4306,"totalVotes":60}` tới group `'contest:3301'`; 0 bản ghi DB. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationEventProcessor.ProcessContestVoteCastedAsync; ContestLiveHub.GroupName. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 157. NOT-EVENT-0157 — Event contest.vote.casted — Cập nhật số phiếu realtime #7 (Envelope v1, TotalVotes=70) [NOT-EVENT-0157]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 157 |
| 2 | **ID/Mã kiểm thử** | NOT-EVENT-0157 |
| 3 | **Tên kiểm thử** | Event contest.vote.casted — Cập nhật số phiếu realtime #7 (Envelope v1, TotalVotes=70) [NOT-EVENT-0157] |
| 4 | **Mô tả kiểm thử** | Kiểm tra `ProcessContestVoteCastedAsync` cập nhật bảng điểm bình chọn trực tiếp qua `ContestLiveHub`: Cập nhật số phiếu realtime #7 (Envelope v1, TotalVotes=70). |
| 5 | **Môi trường kiểm thử** | Môi trường Integration QA cô lập cho NotificationEventProcessor, RabbitMqNotificationWorker, EmailDispatcher và LegacyNotificationImporter; NotificationDbContext riêng, RabbitMQ broker/channel giả lập theo dõi ExchangeDeclare/QueueDeclare/BasicAck/BasicNack(requeue) và Dead-Letter Queue `jamesthew.notification.dead.queue`; spy cho NotificationsHub, ContestLiveHub, FCM và SMTP; không kết nối dịch vụ ngoài. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và cấu hình dữ liệu nền/stub: ContestLiveHub spy hoạt động. 2) Đóng gói payload sự kiện (IntegrationEventEnvelope v1 hoặc legacy JSON) và kích hoạt: RoutingKey=`contest.vote.casted`, Payload: Envelope v1: ContestId=3302, EntryId=4307, TotalVotes=70, VotedAt=2026-12-19T04:07:00Z. 3) Theo dõi luồng xử lý tại `NotificationEventProcessor` / `RabbitMqNotificationWorker` (hoặc Importer/EmailDispatcher). 4) Truy vấn lại SQL (`Notifications`, `NotificationRecipients`, `ImportMarkers`) và đối chiếu spy: Xác nhận payload trên `ContestLiveHub` và đảm bảo bảng `Notifications` vẫn 0 dòng. 5) Xác nhận hành vi ACK/NACK/DLQ và tính lũy đẳng khi phát lại cùng sự kiện; lưu log đã che PII. |
| 7 | **Dữ liệu để kiểm thử** | RoutingKey: `contest.vote.casted`; Seed: ContestLiveHub spy hoạt động; Event: Envelope v1: ContestId=3302, EntryId=4307, TotalVotes=70, VotedAt=2026-12-19T04:07:00Z. |
| 8 | **Kết quả mong đợi** | Phát chính xác payload `{"contestId":3302,"entryId":4307,"totalVotes":70}` tới group `'contest:3302'`; 0 bản ghi DB. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationEventProcessor.ProcessContestVoteCastedAsync; ContestLiveHub.GroupName. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 158. NOT-EVENT-0158 — Event contest.vote.casted — Cập nhật số phiếu realtime #8 (Direct JSON, TotalVotes=80) [NOT-EVENT-0158]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 158 |
| 2 | **ID/Mã kiểm thử** | NOT-EVENT-0158 |
| 3 | **Tên kiểm thử** | Event contest.vote.casted — Cập nhật số phiếu realtime #8 (Direct JSON, TotalVotes=80) [NOT-EVENT-0158] |
| 4 | **Mô tả kiểm thử** | Kiểm tra `ProcessContestVoteCastedAsync` cập nhật bảng điểm bình chọn trực tiếp qua `ContestLiveHub`: Cập nhật số phiếu realtime #8 (Direct JSON, TotalVotes=80). |
| 5 | **Môi trường kiểm thử** | Môi trường Integration QA cô lập cho NotificationEventProcessor, RabbitMqNotificationWorker, EmailDispatcher và LegacyNotificationImporter; NotificationDbContext riêng, RabbitMQ broker/channel giả lập theo dõi ExchangeDeclare/QueueDeclare/BasicAck/BasicNack(requeue) và Dead-Letter Queue `jamesthew.notification.dead.queue`; spy cho NotificationsHub, ContestLiveHub, FCM và SMTP; không kết nối dịch vụ ngoài. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và cấu hình dữ liệu nền/stub: ContestLiveHub spy hoạt động. 2) Đóng gói payload sự kiện (IntegrationEventEnvelope v1 hoặc legacy JSON) và kích hoạt: RoutingKey=`contest.vote.casted`, Payload: Direct JSON: ContestId=3303, EntryId=4308, TotalVotes=80, VotedAt=2026-12-19T04:08:00Z. 3) Theo dõi luồng xử lý tại `NotificationEventProcessor` / `RabbitMqNotificationWorker` (hoặc Importer/EmailDispatcher). 4) Truy vấn lại SQL (`Notifications`, `NotificationRecipients`, `ImportMarkers`) và đối chiếu spy: Xác nhận payload trên `ContestLiveHub` và đảm bảo bảng `Notifications` vẫn 0 dòng. 5) Xác nhận hành vi ACK/NACK/DLQ và tính lũy đẳng khi phát lại cùng sự kiện; lưu log đã che PII. |
| 7 | **Dữ liệu để kiểm thử** | RoutingKey: `contest.vote.casted`; Seed: ContestLiveHub spy hoạt động; Event: Direct JSON: ContestId=3303, EntryId=4308, TotalVotes=80, VotedAt=2026-12-19T04:08:00Z. |
| 8 | **Kết quả mong đợi** | Phát chính xác payload `{"contestId":3303,"entryId":4308,"totalVotes":80}` tới group `'contest:3303'`; 0 bản ghi DB. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationEventProcessor.ProcessContestVoteCastedAsync; ContestLiveHub.GroupName. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 159. NOT-EVENT-0159 — Event contest.vote.casted — Cập nhật số phiếu realtime #9 (Envelope v1, TotalVotes=90) [NOT-EVENT-0159]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 159 |
| 2 | **ID/Mã kiểm thử** | NOT-EVENT-0159 |
| 3 | **Tên kiểm thử** | Event contest.vote.casted — Cập nhật số phiếu realtime #9 (Envelope v1, TotalVotes=90) [NOT-EVENT-0159] |
| 4 | **Mô tả kiểm thử** | Kiểm tra `ProcessContestVoteCastedAsync` cập nhật bảng điểm bình chọn trực tiếp qua `ContestLiveHub`: Cập nhật số phiếu realtime #9 (Envelope v1, TotalVotes=90). |
| 5 | **Môi trường kiểm thử** | Môi trường Integration QA cô lập cho NotificationEventProcessor, RabbitMqNotificationWorker, EmailDispatcher và LegacyNotificationImporter; NotificationDbContext riêng, RabbitMQ broker/channel giả lập theo dõi ExchangeDeclare/QueueDeclare/BasicAck/BasicNack(requeue) và Dead-Letter Queue `jamesthew.notification.dead.queue`; spy cho NotificationsHub, ContestLiveHub, FCM và SMTP; không kết nối dịch vụ ngoài. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và cấu hình dữ liệu nền/stub: ContestLiveHub spy hoạt động. 2) Đóng gói payload sự kiện (IntegrationEventEnvelope v1 hoặc legacy JSON) và kích hoạt: RoutingKey=`contest.vote.casted`, Payload: Envelope v1: ContestId=3304, EntryId=4309, TotalVotes=90, VotedAt=2026-12-19T04:09:00Z. 3) Theo dõi luồng xử lý tại `NotificationEventProcessor` / `RabbitMqNotificationWorker` (hoặc Importer/EmailDispatcher). 4) Truy vấn lại SQL (`Notifications`, `NotificationRecipients`, `ImportMarkers`) và đối chiếu spy: Xác nhận payload trên `ContestLiveHub` và đảm bảo bảng `Notifications` vẫn 0 dòng. 5) Xác nhận hành vi ACK/NACK/DLQ và tính lũy đẳng khi phát lại cùng sự kiện; lưu log đã che PII. |
| 7 | **Dữ liệu để kiểm thử** | RoutingKey: `contest.vote.casted`; Seed: ContestLiveHub spy hoạt động; Event: Envelope v1: ContestId=3304, EntryId=4309, TotalVotes=90, VotedAt=2026-12-19T04:09:00Z. |
| 8 | **Kết quả mong đợi** | Phát chính xác payload `{"contestId":3304,"entryId":4309,"totalVotes":90}` tới group `'contest:3304'`; 0 bản ghi DB. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationEventProcessor.ProcessContestVoteCastedAsync; ContestLiveHub.GroupName. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 160. NOT-EVENT-0160 — Event contest.vote.casted — Cập nhật số phiếu realtime #10 (Direct JSON, TotalVotes=100) [NOT-EVENT-0160]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 160 |
| 2 | **ID/Mã kiểm thử** | NOT-EVENT-0160 |
| 3 | **Tên kiểm thử** | Event contest.vote.casted — Cập nhật số phiếu realtime #10 (Direct JSON, TotalVotes=100) [NOT-EVENT-0160] |
| 4 | **Mô tả kiểm thử** | Kiểm tra `ProcessContestVoteCastedAsync` cập nhật bảng điểm bình chọn trực tiếp qua `ContestLiveHub`: Cập nhật số phiếu realtime #10 (Direct JSON, TotalVotes=100). |
| 5 | **Môi trường kiểm thử** | Môi trường Integration QA cô lập cho NotificationEventProcessor, RabbitMqNotificationWorker, EmailDispatcher và LegacyNotificationImporter; NotificationDbContext riêng, RabbitMQ broker/channel giả lập theo dõi ExchangeDeclare/QueueDeclare/BasicAck/BasicNack(requeue) và Dead-Letter Queue `jamesthew.notification.dead.queue`; spy cho NotificationsHub, ContestLiveHub, FCM và SMTP; không kết nối dịch vụ ngoài. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và cấu hình dữ liệu nền/stub: ContestLiveHub spy hoạt động. 2) Đóng gói payload sự kiện (IntegrationEventEnvelope v1 hoặc legacy JSON) và kích hoạt: RoutingKey=`contest.vote.casted`, Payload: Direct JSON: ContestId=3300, EntryId=4310, TotalVotes=100, VotedAt=2026-12-19T04:10:00Z. 3) Theo dõi luồng xử lý tại `NotificationEventProcessor` / `RabbitMqNotificationWorker` (hoặc Importer/EmailDispatcher). 4) Truy vấn lại SQL (`Notifications`, `NotificationRecipients`, `ImportMarkers`) và đối chiếu spy: Xác nhận payload trên `ContestLiveHub` và đảm bảo bảng `Notifications` vẫn 0 dòng. 5) Xác nhận hành vi ACK/NACK/DLQ và tính lũy đẳng khi phát lại cùng sự kiện; lưu log đã che PII. |
| 7 | **Dữ liệu để kiểm thử** | RoutingKey: `contest.vote.casted`; Seed: ContestLiveHub spy hoạt động; Event: Direct JSON: ContestId=3300, EntryId=4310, TotalVotes=100, VotedAt=2026-12-19T04:10:00Z. |
| 8 | **Kết quả mong đợi** | Phát chính xác payload `{"contestId":3300,"entryId":4310,"totalVotes":100}` tới group `'contest:3300'`; 0 bản ghi DB. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationEventProcessor.ProcessContestVoteCastedAsync; ContestLiveHub.GroupName. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 161. NOT-EVENT-0161 — Event contest.vote.casted — Cập nhật số phiếu realtime #11 (Envelope v1, TotalVotes=110) [NOT-EVENT-0161]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 161 |
| 2 | **ID/Mã kiểm thử** | NOT-EVENT-0161 |
| 3 | **Tên kiểm thử** | Event contest.vote.casted — Cập nhật số phiếu realtime #11 (Envelope v1, TotalVotes=110) [NOT-EVENT-0161] |
| 4 | **Mô tả kiểm thử** | Kiểm tra `ProcessContestVoteCastedAsync` cập nhật bảng điểm bình chọn trực tiếp qua `ContestLiveHub`: Cập nhật số phiếu realtime #11 (Envelope v1, TotalVotes=110). |
| 5 | **Môi trường kiểm thử** | Môi trường Integration QA cô lập cho NotificationEventProcessor, RabbitMqNotificationWorker, EmailDispatcher và LegacyNotificationImporter; NotificationDbContext riêng, RabbitMQ broker/channel giả lập theo dõi ExchangeDeclare/QueueDeclare/BasicAck/BasicNack(requeue) và Dead-Letter Queue `jamesthew.notification.dead.queue`; spy cho NotificationsHub, ContestLiveHub, FCM và SMTP; không kết nối dịch vụ ngoài. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và cấu hình dữ liệu nền/stub: ContestLiveHub spy hoạt động. 2) Đóng gói payload sự kiện (IntegrationEventEnvelope v1 hoặc legacy JSON) và kích hoạt: RoutingKey=`contest.vote.casted`, Payload: Envelope v1: ContestId=3301, EntryId=4311, TotalVotes=110, VotedAt=2026-12-19T04:11:00Z. 3) Theo dõi luồng xử lý tại `NotificationEventProcessor` / `RabbitMqNotificationWorker` (hoặc Importer/EmailDispatcher). 4) Truy vấn lại SQL (`Notifications`, `NotificationRecipients`, `ImportMarkers`) và đối chiếu spy: Xác nhận payload trên `ContestLiveHub` và đảm bảo bảng `Notifications` vẫn 0 dòng. 5) Xác nhận hành vi ACK/NACK/DLQ và tính lũy đẳng khi phát lại cùng sự kiện; lưu log đã che PII. |
| 7 | **Dữ liệu để kiểm thử** | RoutingKey: `contest.vote.casted`; Seed: ContestLiveHub spy hoạt động; Event: Envelope v1: ContestId=3301, EntryId=4311, TotalVotes=110, VotedAt=2026-12-19T04:11:00Z. |
| 8 | **Kết quả mong đợi** | Phát chính xác payload `{"contestId":3301,"entryId":4311,"totalVotes":110}` tới group `'contest:3301'`; 0 bản ghi DB. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationEventProcessor.ProcessContestVoteCastedAsync; ContestLiveHub.GroupName. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 162. NOT-EVENT-0162 — Event contest.vote.casted — Cập nhật số phiếu realtime #12 (Direct JSON, TotalVotes=120) [NOT-EVENT-0162]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 162 |
| 2 | **ID/Mã kiểm thử** | NOT-EVENT-0162 |
| 3 | **Tên kiểm thử** | Event contest.vote.casted — Cập nhật số phiếu realtime #12 (Direct JSON, TotalVotes=120) [NOT-EVENT-0162] |
| 4 | **Mô tả kiểm thử** | Kiểm tra `ProcessContestVoteCastedAsync` cập nhật bảng điểm bình chọn trực tiếp qua `ContestLiveHub`: Cập nhật số phiếu realtime #12 (Direct JSON, TotalVotes=120). |
| 5 | **Môi trường kiểm thử** | Môi trường Integration QA cô lập cho NotificationEventProcessor, RabbitMqNotificationWorker, EmailDispatcher và LegacyNotificationImporter; NotificationDbContext riêng, RabbitMQ broker/channel giả lập theo dõi ExchangeDeclare/QueueDeclare/BasicAck/BasicNack(requeue) và Dead-Letter Queue `jamesthew.notification.dead.queue`; spy cho NotificationsHub, ContestLiveHub, FCM và SMTP; không kết nối dịch vụ ngoài. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và cấu hình dữ liệu nền/stub: ContestLiveHub spy hoạt động. 2) Đóng gói payload sự kiện (IntegrationEventEnvelope v1 hoặc legacy JSON) và kích hoạt: RoutingKey=`contest.vote.casted`, Payload: Direct JSON: ContestId=3302, EntryId=4312, TotalVotes=120, VotedAt=2026-12-19T04:12:00Z. 3) Theo dõi luồng xử lý tại `NotificationEventProcessor` / `RabbitMqNotificationWorker` (hoặc Importer/EmailDispatcher). 4) Truy vấn lại SQL (`Notifications`, `NotificationRecipients`, `ImportMarkers`) và đối chiếu spy: Xác nhận payload trên `ContestLiveHub` và đảm bảo bảng `Notifications` vẫn 0 dòng. 5) Xác nhận hành vi ACK/NACK/DLQ và tính lũy đẳng khi phát lại cùng sự kiện; lưu log đã che PII. |
| 7 | **Dữ liệu để kiểm thử** | RoutingKey: `contest.vote.casted`; Seed: ContestLiveHub spy hoạt động; Event: Direct JSON: ContestId=3302, EntryId=4312, TotalVotes=120, VotedAt=2026-12-19T04:12:00Z. |
| 8 | **Kết quả mong đợi** | Phát chính xác payload `{"contestId":3302,"entryId":4312,"totalVotes":120}` tới group `'contest:3302'`; 0 bản ghi DB. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationEventProcessor.ProcessContestVoteCastedAsync; ContestLiveHub.GroupName. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 163. NOT-EVENT-0163 — Event contest.vote.casted — Cập nhật số phiếu realtime #13 (Envelope v1, TotalVotes=130) [NOT-EVENT-0163]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 163 |
| 2 | **ID/Mã kiểm thử** | NOT-EVENT-0163 |
| 3 | **Tên kiểm thử** | Event contest.vote.casted — Cập nhật số phiếu realtime #13 (Envelope v1, TotalVotes=130) [NOT-EVENT-0163] |
| 4 | **Mô tả kiểm thử** | Kiểm tra `ProcessContestVoteCastedAsync` cập nhật bảng điểm bình chọn trực tiếp qua `ContestLiveHub`: Cập nhật số phiếu realtime #13 (Envelope v1, TotalVotes=130). |
| 5 | **Môi trường kiểm thử** | Môi trường Integration QA cô lập cho NotificationEventProcessor, RabbitMqNotificationWorker, EmailDispatcher và LegacyNotificationImporter; NotificationDbContext riêng, RabbitMQ broker/channel giả lập theo dõi ExchangeDeclare/QueueDeclare/BasicAck/BasicNack(requeue) và Dead-Letter Queue `jamesthew.notification.dead.queue`; spy cho NotificationsHub, ContestLiveHub, FCM và SMTP; không kết nối dịch vụ ngoài. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và cấu hình dữ liệu nền/stub: ContestLiveHub spy hoạt động. 2) Đóng gói payload sự kiện (IntegrationEventEnvelope v1 hoặc legacy JSON) và kích hoạt: RoutingKey=`contest.vote.casted`, Payload: Envelope v1: ContestId=3303, EntryId=4313, TotalVotes=130, VotedAt=2026-12-19T04:13:00Z. 3) Theo dõi luồng xử lý tại `NotificationEventProcessor` / `RabbitMqNotificationWorker` (hoặc Importer/EmailDispatcher). 4) Truy vấn lại SQL (`Notifications`, `NotificationRecipients`, `ImportMarkers`) và đối chiếu spy: Xác nhận payload trên `ContestLiveHub` và đảm bảo bảng `Notifications` vẫn 0 dòng. 5) Xác nhận hành vi ACK/NACK/DLQ và tính lũy đẳng khi phát lại cùng sự kiện; lưu log đã che PII. |
| 7 | **Dữ liệu để kiểm thử** | RoutingKey: `contest.vote.casted`; Seed: ContestLiveHub spy hoạt động; Event: Envelope v1: ContestId=3303, EntryId=4313, TotalVotes=130, VotedAt=2026-12-19T04:13:00Z. |
| 8 | **Kết quả mong đợi** | Phát chính xác payload `{"contestId":3303,"entryId":4313,"totalVotes":130}` tới group `'contest:3303'`; 0 bản ghi DB. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationEventProcessor.ProcessContestVoteCastedAsync; ContestLiveHub.GroupName. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 164. NOT-EVENT-0164 — Event contest.vote.casted — Cập nhật số phiếu realtime #14 (Direct JSON, TotalVotes=140) [NOT-EVENT-0164]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 164 |
| 2 | **ID/Mã kiểm thử** | NOT-EVENT-0164 |
| 3 | **Tên kiểm thử** | Event contest.vote.casted — Cập nhật số phiếu realtime #14 (Direct JSON, TotalVotes=140) [NOT-EVENT-0164] |
| 4 | **Mô tả kiểm thử** | Kiểm tra `ProcessContestVoteCastedAsync` cập nhật bảng điểm bình chọn trực tiếp qua `ContestLiveHub`: Cập nhật số phiếu realtime #14 (Direct JSON, TotalVotes=140). |
| 5 | **Môi trường kiểm thử** | Môi trường Integration QA cô lập cho NotificationEventProcessor, RabbitMqNotificationWorker, EmailDispatcher và LegacyNotificationImporter; NotificationDbContext riêng, RabbitMQ broker/channel giả lập theo dõi ExchangeDeclare/QueueDeclare/BasicAck/BasicNack(requeue) và Dead-Letter Queue `jamesthew.notification.dead.queue`; spy cho NotificationsHub, ContestLiveHub, FCM và SMTP; không kết nối dịch vụ ngoài. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và cấu hình dữ liệu nền/stub: ContestLiveHub spy hoạt động. 2) Đóng gói payload sự kiện (IntegrationEventEnvelope v1 hoặc legacy JSON) và kích hoạt: RoutingKey=`contest.vote.casted`, Payload: Direct JSON: ContestId=3304, EntryId=4314, TotalVotes=140, VotedAt=2026-12-19T04:14:00Z. 3) Theo dõi luồng xử lý tại `NotificationEventProcessor` / `RabbitMqNotificationWorker` (hoặc Importer/EmailDispatcher). 4) Truy vấn lại SQL (`Notifications`, `NotificationRecipients`, `ImportMarkers`) và đối chiếu spy: Xác nhận payload trên `ContestLiveHub` và đảm bảo bảng `Notifications` vẫn 0 dòng. 5) Xác nhận hành vi ACK/NACK/DLQ và tính lũy đẳng khi phát lại cùng sự kiện; lưu log đã che PII. |
| 7 | **Dữ liệu để kiểm thử** | RoutingKey: `contest.vote.casted`; Seed: ContestLiveHub spy hoạt động; Event: Direct JSON: ContestId=3304, EntryId=4314, TotalVotes=140, VotedAt=2026-12-19T04:14:00Z. |
| 8 | **Kết quả mong đợi** | Phát chính xác payload `{"contestId":3304,"entryId":4314,"totalVotes":140}` tới group `'contest:3304'`; 0 bản ghi DB. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationEventProcessor.ProcessContestVoteCastedAsync; ContestLiveHub.GroupName. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 165. NOT-EVENT-0165 — Event contest.vote.casted — Cập nhật số phiếu realtime #15 (Envelope v1, TotalVotes=150) [NOT-EVENT-0165]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 165 |
| 2 | **ID/Mã kiểm thử** | NOT-EVENT-0165 |
| 3 | **Tên kiểm thử** | Event contest.vote.casted — Cập nhật số phiếu realtime #15 (Envelope v1, TotalVotes=150) [NOT-EVENT-0165] |
| 4 | **Mô tả kiểm thử** | Kiểm tra `ProcessContestVoteCastedAsync` cập nhật bảng điểm bình chọn trực tiếp qua `ContestLiveHub`: Cập nhật số phiếu realtime #15 (Envelope v1, TotalVotes=150). |
| 5 | **Môi trường kiểm thử** | Môi trường Integration QA cô lập cho NotificationEventProcessor, RabbitMqNotificationWorker, EmailDispatcher và LegacyNotificationImporter; NotificationDbContext riêng, RabbitMQ broker/channel giả lập theo dõi ExchangeDeclare/QueueDeclare/BasicAck/BasicNack(requeue) và Dead-Letter Queue `jamesthew.notification.dead.queue`; spy cho NotificationsHub, ContestLiveHub, FCM và SMTP; không kết nối dịch vụ ngoài. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và cấu hình dữ liệu nền/stub: ContestLiveHub spy hoạt động. 2) Đóng gói payload sự kiện (IntegrationEventEnvelope v1 hoặc legacy JSON) và kích hoạt: RoutingKey=`contest.vote.casted`, Payload: Envelope v1: ContestId=3300, EntryId=4315, TotalVotes=150, VotedAt=2026-12-19T04:15:00Z. 3) Theo dõi luồng xử lý tại `NotificationEventProcessor` / `RabbitMqNotificationWorker` (hoặc Importer/EmailDispatcher). 4) Truy vấn lại SQL (`Notifications`, `NotificationRecipients`, `ImportMarkers`) và đối chiếu spy: Xác nhận payload trên `ContestLiveHub` và đảm bảo bảng `Notifications` vẫn 0 dòng. 5) Xác nhận hành vi ACK/NACK/DLQ và tính lũy đẳng khi phát lại cùng sự kiện; lưu log đã che PII. |
| 7 | **Dữ liệu để kiểm thử** | RoutingKey: `contest.vote.casted`; Seed: ContestLiveHub spy hoạt động; Event: Envelope v1: ContestId=3300, EntryId=4315, TotalVotes=150, VotedAt=2026-12-19T04:15:00Z. |
| 8 | **Kết quả mong đợi** | Phát chính xác payload `{"contestId":3300,"entryId":4315,"totalVotes":150}` tới group `'contest:3300'`; 0 bản ghi DB. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationEventProcessor.ProcessContestVoteCastedAsync; ContestLiveHub.GroupName. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 166. NOT-EVENT-0166 — Event contest.vote.casted — Cập nhật số phiếu realtime #16 (Direct JSON, TotalVotes=160) [NOT-EVENT-0166]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 166 |
| 2 | **ID/Mã kiểm thử** | NOT-EVENT-0166 |
| 3 | **Tên kiểm thử** | Event contest.vote.casted — Cập nhật số phiếu realtime #16 (Direct JSON, TotalVotes=160) [NOT-EVENT-0166] |
| 4 | **Mô tả kiểm thử** | Kiểm tra `ProcessContestVoteCastedAsync` cập nhật bảng điểm bình chọn trực tiếp qua `ContestLiveHub`: Cập nhật số phiếu realtime #16 (Direct JSON, TotalVotes=160). |
| 5 | **Môi trường kiểm thử** | Môi trường Integration QA cô lập cho NotificationEventProcessor, RabbitMqNotificationWorker, EmailDispatcher và LegacyNotificationImporter; NotificationDbContext riêng, RabbitMQ broker/channel giả lập theo dõi ExchangeDeclare/QueueDeclare/BasicAck/BasicNack(requeue) và Dead-Letter Queue `jamesthew.notification.dead.queue`; spy cho NotificationsHub, ContestLiveHub, FCM và SMTP; không kết nối dịch vụ ngoài. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và cấu hình dữ liệu nền/stub: ContestLiveHub spy hoạt động. 2) Đóng gói payload sự kiện (IntegrationEventEnvelope v1 hoặc legacy JSON) và kích hoạt: RoutingKey=`contest.vote.casted`, Payload: Direct JSON: ContestId=3301, EntryId=4316, TotalVotes=160, VotedAt=2026-12-19T04:16:00Z. 3) Theo dõi luồng xử lý tại `NotificationEventProcessor` / `RabbitMqNotificationWorker` (hoặc Importer/EmailDispatcher). 4) Truy vấn lại SQL (`Notifications`, `NotificationRecipients`, `ImportMarkers`) và đối chiếu spy: Xác nhận payload trên `ContestLiveHub` và đảm bảo bảng `Notifications` vẫn 0 dòng. 5) Xác nhận hành vi ACK/NACK/DLQ và tính lũy đẳng khi phát lại cùng sự kiện; lưu log đã che PII. |
| 7 | **Dữ liệu để kiểm thử** | RoutingKey: `contest.vote.casted`; Seed: ContestLiveHub spy hoạt động; Event: Direct JSON: ContestId=3301, EntryId=4316, TotalVotes=160, VotedAt=2026-12-19T04:16:00Z. |
| 8 | **Kết quả mong đợi** | Phát chính xác payload `{"contestId":3301,"entryId":4316,"totalVotes":160}` tới group `'contest:3301'`; 0 bản ghi DB. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationEventProcessor.ProcessContestVoteCastedAsync; ContestLiveHub.GroupName. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 167. NOT-EVENT-0167 — Event contest.vote.casted — Cập nhật số phiếu realtime #17 (Envelope v1, TotalVotes=170) [NOT-EVENT-0167]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 167 |
| 2 | **ID/Mã kiểm thử** | NOT-EVENT-0167 |
| 3 | **Tên kiểm thử** | Event contest.vote.casted — Cập nhật số phiếu realtime #17 (Envelope v1, TotalVotes=170) [NOT-EVENT-0167] |
| 4 | **Mô tả kiểm thử** | Kiểm tra `ProcessContestVoteCastedAsync` cập nhật bảng điểm bình chọn trực tiếp qua `ContestLiveHub`: Cập nhật số phiếu realtime #17 (Envelope v1, TotalVotes=170). |
| 5 | **Môi trường kiểm thử** | Môi trường Integration QA cô lập cho NotificationEventProcessor, RabbitMqNotificationWorker, EmailDispatcher và LegacyNotificationImporter; NotificationDbContext riêng, RabbitMQ broker/channel giả lập theo dõi ExchangeDeclare/QueueDeclare/BasicAck/BasicNack(requeue) và Dead-Letter Queue `jamesthew.notification.dead.queue`; spy cho NotificationsHub, ContestLiveHub, FCM và SMTP; không kết nối dịch vụ ngoài. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và cấu hình dữ liệu nền/stub: ContestLiveHub spy hoạt động. 2) Đóng gói payload sự kiện (IntegrationEventEnvelope v1 hoặc legacy JSON) và kích hoạt: RoutingKey=`contest.vote.casted`, Payload: Envelope v1: ContestId=3302, EntryId=4317, TotalVotes=170, VotedAt=2026-12-19T04:17:00Z. 3) Theo dõi luồng xử lý tại `NotificationEventProcessor` / `RabbitMqNotificationWorker` (hoặc Importer/EmailDispatcher). 4) Truy vấn lại SQL (`Notifications`, `NotificationRecipients`, `ImportMarkers`) và đối chiếu spy: Xác nhận payload trên `ContestLiveHub` và đảm bảo bảng `Notifications` vẫn 0 dòng. 5) Xác nhận hành vi ACK/NACK/DLQ và tính lũy đẳng khi phát lại cùng sự kiện; lưu log đã che PII. |
| 7 | **Dữ liệu để kiểm thử** | RoutingKey: `contest.vote.casted`; Seed: ContestLiveHub spy hoạt động; Event: Envelope v1: ContestId=3302, EntryId=4317, TotalVotes=170, VotedAt=2026-12-19T04:17:00Z. |
| 8 | **Kết quả mong đợi** | Phát chính xác payload `{"contestId":3302,"entryId":4317,"totalVotes":170}` tới group `'contest:3302'`; 0 bản ghi DB. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationEventProcessor.ProcessContestVoteCastedAsync; ContestLiveHub.GroupName. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 168. NOT-EVENT-0168 — Event contest.vote.casted — Cập nhật số phiếu realtime #18 (Direct JSON, TotalVotes=180) [NOT-EVENT-0168]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 168 |
| 2 | **ID/Mã kiểm thử** | NOT-EVENT-0168 |
| 3 | **Tên kiểm thử** | Event contest.vote.casted — Cập nhật số phiếu realtime #18 (Direct JSON, TotalVotes=180) [NOT-EVENT-0168] |
| 4 | **Mô tả kiểm thử** | Kiểm tra `ProcessContestVoteCastedAsync` cập nhật bảng điểm bình chọn trực tiếp qua `ContestLiveHub`: Cập nhật số phiếu realtime #18 (Direct JSON, TotalVotes=180). |
| 5 | **Môi trường kiểm thử** | Môi trường Integration QA cô lập cho NotificationEventProcessor, RabbitMqNotificationWorker, EmailDispatcher và LegacyNotificationImporter; NotificationDbContext riêng, RabbitMQ broker/channel giả lập theo dõi ExchangeDeclare/QueueDeclare/BasicAck/BasicNack(requeue) và Dead-Letter Queue `jamesthew.notification.dead.queue`; spy cho NotificationsHub, ContestLiveHub, FCM và SMTP; không kết nối dịch vụ ngoài. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và cấu hình dữ liệu nền/stub: ContestLiveHub spy hoạt động. 2) Đóng gói payload sự kiện (IntegrationEventEnvelope v1 hoặc legacy JSON) và kích hoạt: RoutingKey=`contest.vote.casted`, Payload: Direct JSON: ContestId=3303, EntryId=4318, TotalVotes=180, VotedAt=2026-12-19T04:18:00Z. 3) Theo dõi luồng xử lý tại `NotificationEventProcessor` / `RabbitMqNotificationWorker` (hoặc Importer/EmailDispatcher). 4) Truy vấn lại SQL (`Notifications`, `NotificationRecipients`, `ImportMarkers`) và đối chiếu spy: Xác nhận payload trên `ContestLiveHub` và đảm bảo bảng `Notifications` vẫn 0 dòng. 5) Xác nhận hành vi ACK/NACK/DLQ và tính lũy đẳng khi phát lại cùng sự kiện; lưu log đã che PII. |
| 7 | **Dữ liệu để kiểm thử** | RoutingKey: `contest.vote.casted`; Seed: ContestLiveHub spy hoạt động; Event: Direct JSON: ContestId=3303, EntryId=4318, TotalVotes=180, VotedAt=2026-12-19T04:18:00Z. |
| 8 | **Kết quả mong đợi** | Phát chính xác payload `{"contestId":3303,"entryId":4318,"totalVotes":180}` tới group `'contest:3303'`; 0 bản ghi DB. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationEventProcessor.ProcessContestVoteCastedAsync; ContestLiveHub.GroupName. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 169. NOT-EVENT-0169 — Event contest.vote.casted — Cập nhật số phiếu realtime #19 (Envelope v1, TotalVotes=190) [NOT-EVENT-0169]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 169 |
| 2 | **ID/Mã kiểm thử** | NOT-EVENT-0169 |
| 3 | **Tên kiểm thử** | Event contest.vote.casted — Cập nhật số phiếu realtime #19 (Envelope v1, TotalVotes=190) [NOT-EVENT-0169] |
| 4 | **Mô tả kiểm thử** | Kiểm tra `ProcessContestVoteCastedAsync` cập nhật bảng điểm bình chọn trực tiếp qua `ContestLiveHub`: Cập nhật số phiếu realtime #19 (Envelope v1, TotalVotes=190). |
| 5 | **Môi trường kiểm thử** | Môi trường Integration QA cô lập cho NotificationEventProcessor, RabbitMqNotificationWorker, EmailDispatcher và LegacyNotificationImporter; NotificationDbContext riêng, RabbitMQ broker/channel giả lập theo dõi ExchangeDeclare/QueueDeclare/BasicAck/BasicNack(requeue) và Dead-Letter Queue `jamesthew.notification.dead.queue`; spy cho NotificationsHub, ContestLiveHub, FCM và SMTP; không kết nối dịch vụ ngoài. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và cấu hình dữ liệu nền/stub: ContestLiveHub spy hoạt động. 2) Đóng gói payload sự kiện (IntegrationEventEnvelope v1 hoặc legacy JSON) và kích hoạt: RoutingKey=`contest.vote.casted`, Payload: Envelope v1: ContestId=3304, EntryId=4319, TotalVotes=190, VotedAt=2026-12-19T04:19:00Z. 3) Theo dõi luồng xử lý tại `NotificationEventProcessor` / `RabbitMqNotificationWorker` (hoặc Importer/EmailDispatcher). 4) Truy vấn lại SQL (`Notifications`, `NotificationRecipients`, `ImportMarkers`) và đối chiếu spy: Xác nhận payload trên `ContestLiveHub` và đảm bảo bảng `Notifications` vẫn 0 dòng. 5) Xác nhận hành vi ACK/NACK/DLQ và tính lũy đẳng khi phát lại cùng sự kiện; lưu log đã che PII. |
| 7 | **Dữ liệu để kiểm thử** | RoutingKey: `contest.vote.casted`; Seed: ContestLiveHub spy hoạt động; Event: Envelope v1: ContestId=3304, EntryId=4319, TotalVotes=190, VotedAt=2026-12-19T04:19:00Z. |
| 8 | **Kết quả mong đợi** | Phát chính xác payload `{"contestId":3304,"entryId":4319,"totalVotes":190}` tới group `'contest:3304'`; 0 bản ghi DB. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationEventProcessor.ProcessContestVoteCastedAsync; ContestLiveHub.GroupName. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 170. NOT-EVENT-0170 — Event contest.vote.casted — Cập nhật số phiếu realtime #20 (Direct JSON, TotalVotes=200) [NOT-EVENT-0170]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 170 |
| 2 | **ID/Mã kiểm thử** | NOT-EVENT-0170 |
| 3 | **Tên kiểm thử** | Event contest.vote.casted — Cập nhật số phiếu realtime #20 (Direct JSON, TotalVotes=200) [NOT-EVENT-0170] |
| 4 | **Mô tả kiểm thử** | Kiểm tra `ProcessContestVoteCastedAsync` cập nhật bảng điểm bình chọn trực tiếp qua `ContestLiveHub`: Cập nhật số phiếu realtime #20 (Direct JSON, TotalVotes=200). |
| 5 | **Môi trường kiểm thử** | Môi trường Integration QA cô lập cho NotificationEventProcessor, RabbitMqNotificationWorker, EmailDispatcher và LegacyNotificationImporter; NotificationDbContext riêng, RabbitMQ broker/channel giả lập theo dõi ExchangeDeclare/QueueDeclare/BasicAck/BasicNack(requeue) và Dead-Letter Queue `jamesthew.notification.dead.queue`; spy cho NotificationsHub, ContestLiveHub, FCM và SMTP; không kết nối dịch vụ ngoài. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và cấu hình dữ liệu nền/stub: ContestLiveHub spy hoạt động. 2) Đóng gói payload sự kiện (IntegrationEventEnvelope v1 hoặc legacy JSON) và kích hoạt: RoutingKey=`contest.vote.casted`, Payload: Direct JSON: ContestId=3300, EntryId=4320, TotalVotes=200, VotedAt=2026-12-19T04:20:00Z. 3) Theo dõi luồng xử lý tại `NotificationEventProcessor` / `RabbitMqNotificationWorker` (hoặc Importer/EmailDispatcher). 4) Truy vấn lại SQL (`Notifications`, `NotificationRecipients`, `ImportMarkers`) và đối chiếu spy: Xác nhận payload trên `ContestLiveHub` và đảm bảo bảng `Notifications` vẫn 0 dòng. 5) Xác nhận hành vi ACK/NACK/DLQ và tính lũy đẳng khi phát lại cùng sự kiện; lưu log đã che PII. |
| 7 | **Dữ liệu để kiểm thử** | RoutingKey: `contest.vote.casted`; Seed: ContestLiveHub spy hoạt động; Event: Direct JSON: ContestId=3300, EntryId=4320, TotalVotes=200, VotedAt=2026-12-19T04:20:00Z. |
| 8 | **Kết quả mong đợi** | Phát chính xác payload `{"contestId":3300,"entryId":4320,"totalVotes":200}` tới group `'contest:3300'`; 0 bản ghi DB. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationEventProcessor.ProcessContestVoteCastedAsync; ContestLiveHub.GroupName. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 171. NOT-EVENT-0171 — Pub/Sub Công thức & Mẹo bếp — Topic `recipe.published`: gửi thông báo công thức mới tới VIP active và loại trừ tác giả `AuthorId` [NOT-EVENT-0171]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 171 |
| 2 | **ID/Mã kiểm thử** | NOT-EVENT-0171 |
| 3 | **Tên kiểm thử** | Pub/Sub Công thức & Mẹo bếp — Topic `recipe.published`: gửi thông báo công thức mới tới VIP active và loại trừ tác giả `AuthorId` [NOT-EVENT-0171] |
| 4 | **Mô tả kiểm thử** | Xác minh luồng phân phối thông báo xuất bản công thức/mẹo bếp qua Topic và Fanout Pub/Sub: Topic `recipe.published`: gửi thông báo công thức mới tới VIP active và loại trừ tác giả `AuthorId`. |
| 5 | **Môi trường kiểm thử** | Môi trường Integration QA cô lập cho NotificationEventProcessor, RabbitMqNotificationWorker, EmailDispatcher và LegacyNotificationImporter; NotificationDbContext riêng, RabbitMQ broker/channel giả lập theo dõi ExchangeDeclare/QueueDeclare/BasicAck/BasicNack(requeue) và Dead-Letter Queue `jamesthew.notification.dead.queue`; spy cho NotificationsHub, ContestLiveHub, FCM và SMTP; không kết nối dịch vụ ngoài. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và cấu hình dữ liệu nền/stub: Seed User 1 (VIP, tác giả), User 2 (VIP), User 3 (FREE). 2) Đóng gói payload sự kiện (IntegrationEventEnvelope v1 hoặc legacy JSON) và kích hoạt: Topic `recipe.published`: RecipeId=501, Title='Beef Wellington', ContentType='ARTICLE', CategoryName='Main Course', AuthorId=1. 3) Theo dõi luồng xử lý tại `NotificationEventProcessor` / `RabbitMqNotificationWorker` (hoặc Importer/EmailDispatcher). 4) Truy vấn lại SQL (`Notifications`, `NotificationRecipients`, `ImportMarkers`) và đối chiếu spy: Kiểm tra bảng `Notifications`, SignalR, FCM và số lượng email `SendChefRecipePublishedAsync`. 5) Xác nhận hành vi ACK/NACK/DLQ và tính lũy đẳng khi phát lại cùng sự kiện; lưu log đã che PII. |
| 7 | **Dữ liệu để kiểm thử** | Seed: Seed User 1 (VIP, tác giả), User 2 (VIP), User 3 (FREE); Trigger: Topic `recipe.published`: RecipeId=501, Title='Beef Wellington', ContentType='ARTICLE', CategoryName='Main Course', AuthorId=1. |
| 8 | **Kết quả mong đợi** | Chỉ User 2 nhận thông báo `'New recipe: Beef Wellington'`, nội dung `'A new article was added to Main Course.'`, `TargetUrl='/recipes/501'`, `EventKey='recipe.published:501:user:2'`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationEventProcessor (ProcessRecipePublishedAsync/ProcessTipPublishedAsync/ProcessChefRecipeWebNotificationAsync/ProcessChefRecipeEmailNotificationAsync). Thiết kế test case chi tiết; chưa chạy thực tế. |

### 172. NOT-EVENT-0172 — Pub/Sub Công thức & Mẹo bếp — Topic `recipe.published`: chuyển `ContentType` chữ hoa `'VIDEO'` sang chữ thường `'video'` trong thông điệp [NOT-EVENT-0172]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 172 |
| 2 | **ID/Mã kiểm thử** | NOT-EVENT-0172 |
| 3 | **Tên kiểm thử** | Pub/Sub Công thức & Mẹo bếp — Topic `recipe.published`: chuyển `ContentType` chữ hoa `'VIDEO'` sang chữ thường `'video'` trong thông điệp [NOT-EVENT-0172] |
| 4 | **Mô tả kiểm thử** | Xác minh luồng phân phối thông báo xuất bản công thức/mẹo bếp qua Topic và Fanout Pub/Sub: Topic `recipe.published`: chuyển `ContentType` chữ hoa `'VIDEO'` sang chữ thường `'video'` trong thông điệp. |
| 5 | **Môi trường kiểm thử** | Môi trường Integration QA cô lập cho NotificationEventProcessor, RabbitMqNotificationWorker, EmailDispatcher và LegacyNotificationImporter; NotificationDbContext riêng, RabbitMQ broker/channel giả lập theo dõi ExchangeDeclare/QueueDeclare/BasicAck/BasicNack(requeue) và Dead-Letter Queue `jamesthew.notification.dead.queue`; spy cho NotificationsHub, ContestLiveHub, FCM và SMTP; không kết nối dịch vụ ngoài. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và cấu hình dữ liệu nền/stub: Seed User 2 (VIP active). 2) Đóng gói payload sự kiện (IntegrationEventEnvelope v1 hoặc legacy JSON) và kích hoạt: Topic `recipe.published`: RecipeId=502, ContentType='VIDEO', CategoryName='Pastry', AuthorId=99. 3) Theo dõi luồng xử lý tại `NotificationEventProcessor` / `RabbitMqNotificationWorker` (hoặc Importer/EmailDispatcher). 4) Truy vấn lại SQL (`Notifications`, `NotificationRecipients`, `ImportMarkers`) và đối chiếu spy: Kiểm tra bảng `Notifications`, SignalR, FCM và số lượng email `SendChefRecipePublishedAsync`. 5) Xác nhận hành vi ACK/NACK/DLQ và tính lũy đẳng khi phát lại cùng sự kiện; lưu log đã che PII. |
| 7 | **Dữ liệu để kiểm thử** | Seed: Seed User 2 (VIP active); Trigger: Topic `recipe.published`: RecipeId=502, ContentType='VIDEO', CategoryName='Pastry', AuthorId=99. |
| 8 | **Kết quả mong đợi** | Nội dung thông báo là `'A new video was added to Pastry.'`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationEventProcessor (ProcessRecipePublishedAsync/ProcessTipPublishedAsync/ProcessChefRecipeWebNotificationAsync/ProcessChefRecipeEmailNotificationAsync). Thiết kế test case chi tiết; chưa chạy thực tế. |

### 173. NOT-EVENT-0173 — Pub/Sub Công thức & Mẹo bếp — Topic `recipe.published`: AuthorId = null -> tất cả VIP active đều nhận [NOT-EVENT-0173]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 173 |
| 2 | **ID/Mã kiểm thử** | NOT-EVENT-0173 |
| 3 | **Tên kiểm thử** | Pub/Sub Công thức & Mẹo bếp — Topic `recipe.published`: AuthorId = null -> tất cả VIP active đều nhận [NOT-EVENT-0173] |
| 4 | **Mô tả kiểm thử** | Xác minh luồng phân phối thông báo xuất bản công thức/mẹo bếp qua Topic và Fanout Pub/Sub: Topic `recipe.published`: AuthorId = null -> tất cả VIP active đều nhận. |
| 5 | **Môi trường kiểm thử** | Môi trường Integration QA cô lập cho NotificationEventProcessor, RabbitMqNotificationWorker, EmailDispatcher và LegacyNotificationImporter; NotificationDbContext riêng, RabbitMQ broker/channel giả lập theo dõi ExchangeDeclare/QueueDeclare/BasicAck/BasicNack(requeue) và Dead-Letter Queue `jamesthew.notification.dead.queue`; spy cho NotificationsHub, ContestLiveHub, FCM và SMTP; không kết nối dịch vụ ngoài. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và cấu hình dữ liệu nền/stub: Seed User 1 (VIP) và User 2 (VIP). 2) Đóng gói payload sự kiện (IntegrationEventEnvelope v1 hoặc legacy JSON) và kích hoạt: Topic `recipe.published`: RecipeId=503, AuthorId=null. 3) Theo dõi luồng xử lý tại `NotificationEventProcessor` / `RabbitMqNotificationWorker` (hoặc Importer/EmailDispatcher). 4) Truy vấn lại SQL (`Notifications`, `NotificationRecipients`, `ImportMarkers`) và đối chiếu spy: Kiểm tra bảng `Notifications`, SignalR, FCM và số lượng email `SendChefRecipePublishedAsync`. 5) Xác nhận hành vi ACK/NACK/DLQ và tính lũy đẳng khi phát lại cùng sự kiện; lưu log đã che PII. |
| 7 | **Dữ liệu để kiểm thử** | Seed: Seed User 1 (VIP) và User 2 (VIP); Trigger: Topic `recipe.published`: RecipeId=503, AuthorId=null. |
| 8 | **Kết quả mong đợi** | Cả User 1 và User 2 đều nhận thông báo (`Count == 2`). |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationEventProcessor (ProcessRecipePublishedAsync/ProcessTipPublishedAsync/ProcessChefRecipeWebNotificationAsync/ProcessChefRecipeEmailNotificationAsync). Thiết kế test case chi tiết; chưa chạy thực tế. |

### 174. NOT-EVENT-0174 — Pub/Sub Công thức & Mẹo bếp — Topic `recipe.published`: không gửi cho Member hết hạn, FREE, ADMIN hay CHEF [NOT-EVENT-0174]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 174 |
| 2 | **ID/Mã kiểm thử** | NOT-EVENT-0174 |
| 3 | **Tên kiểm thử** | Pub/Sub Công thức & Mẹo bếp — Topic `recipe.published`: không gửi cho Member hết hạn, FREE, ADMIN hay CHEF [NOT-EVENT-0174] |
| 4 | **Mô tả kiểm thử** | Xác minh luồng phân phối thông báo xuất bản công thức/mẹo bếp qua Topic và Fanout Pub/Sub: Topic `recipe.published`: không gửi cho Member hết hạn, FREE, ADMIN hay CHEF. |
| 5 | **Môi trường kiểm thử** | Môi trường Integration QA cô lập cho NotificationEventProcessor, RabbitMqNotificationWorker, EmailDispatcher và LegacyNotificationImporter; NotificationDbContext riêng, RabbitMQ broker/channel giả lập theo dõi ExchangeDeclare/QueueDeclare/BasicAck/BasicNack(requeue) và Dead-Letter Queue `jamesthew.notification.dead.queue`; spy cho NotificationsHub, ContestLiveHub, FCM và SMTP; không kết nối dịch vụ ngoài. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và cấu hình dữ liệu nền/stub: Seed 1 Expired Member, 1 FREE, 1 ADMIN, 1 CHEF. 2) Đóng gói payload sự kiện (IntegrationEventEnvelope v1 hoặc legacy JSON) và kích hoạt: Topic `recipe.published`: RecipeId=504, AuthorId=99. 3) Theo dõi luồng xử lý tại `NotificationEventProcessor` / `RabbitMqNotificationWorker` (hoặc Importer/EmailDispatcher). 4) Truy vấn lại SQL (`Notifications`, `NotificationRecipients`, `ImportMarkers`) và đối chiếu spy: Kiểm tra bảng `Notifications`, SignalR, FCM và số lượng email `SendChefRecipePublishedAsync`. 5) Xác nhận hành vi ACK/NACK/DLQ và tính lũy đẳng khi phát lại cùng sự kiện; lưu log đã che PII. |
| 7 | **Dữ liệu để kiểm thử** | Seed: Seed 1 Expired Member, 1 FREE, 1 ADMIN, 1 CHEF; Trigger: Topic `recipe.published`: RecipeId=504, AuthorId=99. |
| 8 | **Kết quả mong đợi** | 0 dòng `Notifications` được tạo. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationEventProcessor (ProcessRecipePublishedAsync/ProcessTipPublishedAsync/ProcessChefRecipeWebNotificationAsync/ProcessChefRecipeEmailNotificationAsync). Thiết kế test case chi tiết; chưa chạy thực tế. |

### 175. NOT-EVENT-0175 — Pub/Sub Công thức & Mẹo bếp — Topic `recipe.published`: khử trùng lặp khi phát lại cùng RecipeId [NOT-EVENT-0175]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 175 |
| 2 | **ID/Mã kiểm thử** | NOT-EVENT-0175 |
| 3 | **Tên kiểm thử** | Pub/Sub Công thức & Mẹo bếp — Topic `recipe.published`: khử trùng lặp khi phát lại cùng RecipeId [NOT-EVENT-0175] |
| 4 | **Mô tả kiểm thử** | Xác minh luồng phân phối thông báo xuất bản công thức/mẹo bếp qua Topic và Fanout Pub/Sub: Topic `recipe.published`: khử trùng lặp khi phát lại cùng RecipeId. |
| 5 | **Môi trường kiểm thử** | Môi trường Integration QA cô lập cho NotificationEventProcessor, RabbitMqNotificationWorker, EmailDispatcher và LegacyNotificationImporter; NotificationDbContext riêng, RabbitMQ broker/channel giả lập theo dõi ExchangeDeclare/QueueDeclare/BasicAck/BasicNack(requeue) và Dead-Letter Queue `jamesthew.notification.dead.queue`; spy cho NotificationsHub, ContestLiveHub, FCM và SMTP; không kết nối dịch vụ ngoài. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và cấu hình dữ liệu nền/stub: Seed 2 VIP active. 2) Đóng gói payload sự kiện (IntegrationEventEnvelope v1 hoặc legacy JSON) và kích hoạt: Phát 2 lần `RecipeId=505`. 3) Theo dõi luồng xử lý tại `NotificationEventProcessor` / `RabbitMqNotificationWorker` (hoặc Importer/EmailDispatcher). 4) Truy vấn lại SQL (`Notifications`, `NotificationRecipients`, `ImportMarkers`) và đối chiếu spy: Kiểm tra bảng `Notifications`, SignalR, FCM và số lượng email `SendChefRecipePublishedAsync`. 5) Xác nhận hành vi ACK/NACK/DLQ và tính lũy đẳng khi phát lại cùng sự kiện; lưu log đã che PII. |
| 7 | **Dữ liệu để kiểm thử** | Seed: Seed 2 VIP active; Trigger: Phát 2 lần `RecipeId=505`. |
| 8 | **Kết quả mong đợi** | Vẫn chỉ có 2 dòng thông báo trong DB nhờ `EventKey='recipe.published:505:user:{id}'`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationEventProcessor (ProcessRecipePublishedAsync/ProcessTipPublishedAsync/ProcessChefRecipeWebNotificationAsync/ProcessChefRecipeEmailNotificationAsync). Thiết kế test case chi tiết; chưa chạy thực tế. |

### 176. NOT-EVENT-0176 — Pub/Sub Công thức & Mẹo bếp — Topic `recipe.published` kịch bản #1 (RecipeId=511) [NOT-EVENT-0176]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 176 |
| 2 | **ID/Mã kiểm thử** | NOT-EVENT-0176 |
| 3 | **Tên kiểm thử** | Pub/Sub Công thức & Mẹo bếp — Topic `recipe.published` kịch bản #1 (RecipeId=511) [NOT-EVENT-0176] |
| 4 | **Mô tả kiểm thử** | Xác minh luồng phân phối thông báo xuất bản công thức/mẹo bếp qua Topic và Fanout Pub/Sub: Topic `recipe.published` kịch bản #1 (RecipeId=511). |
| 5 | **Môi trường kiểm thử** | Môi trường Integration QA cô lập cho NotificationEventProcessor, RabbitMqNotificationWorker, EmailDispatcher và LegacyNotificationImporter; NotificationDbContext riêng, RabbitMQ broker/channel giả lập theo dõi ExchangeDeclare/QueueDeclare/BasicAck/BasicNack(requeue) và Dead-Letter Queue `jamesthew.notification.dead.queue`; spy cho NotificationsHub, ContestLiveHub, FCM và SMTP; không kết nối dịch vụ ngoài. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và cấu hình dữ liệu nền/stub: Seed 2 VIP active + 1 Expired. 2) Đóng gói payload sự kiện (IntegrationEventEnvelope v1 hoặc legacy JSON) và kích hoạt: Topic `recipe.published` (Envelope): RecipeId=511, ContentType='VIDEO', AuthorId=9001. 3) Theo dõi luồng xử lý tại `NotificationEventProcessor` / `RabbitMqNotificationWorker` (hoặc Importer/EmailDispatcher). 4) Truy vấn lại SQL (`Notifications`, `NotificationRecipients`, `ImportMarkers`) và đối chiếu spy: Kiểm tra bảng `Notifications`, SignalR, FCM và số lượng email `SendChefRecipePublishedAsync`. 5) Xác nhận hành vi ACK/NACK/DLQ và tính lũy đẳng khi phát lại cùng sự kiện; lưu log đã che PII. |
| 7 | **Dữ liệu để kiểm thử** | Seed: Seed 2 VIP active + 1 Expired; Trigger: Topic `recipe.published` (Envelope): RecipeId=511, ContentType='VIDEO', AuthorId=9001. |
| 8 | **Kết quả mong đợi** | Tạo thông báo đúng tập VIP (trừ AuthorId), `TargetUrl='/recipes/511'`, đẩy SignalR và FCM đồng bộ. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationEventProcessor (ProcessRecipePublishedAsync/ProcessTipPublishedAsync/ProcessChefRecipeWebNotificationAsync/ProcessChefRecipeEmailNotificationAsync). Thiết kế test case chi tiết; chưa chạy thực tế. |

### 177. NOT-EVENT-0177 — Pub/Sub Công thức & Mẹo bếp — Topic `recipe.published` kịch bản #2 (RecipeId=512) [NOT-EVENT-0177]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 177 |
| 2 | **ID/Mã kiểm thử** | NOT-EVENT-0177 |
| 3 | **Tên kiểm thử** | Pub/Sub Công thức & Mẹo bếp — Topic `recipe.published` kịch bản #2 (RecipeId=512) [NOT-EVENT-0177] |
| 4 | **Mô tả kiểm thử** | Xác minh luồng phân phối thông báo xuất bản công thức/mẹo bếp qua Topic và Fanout Pub/Sub: Topic `recipe.published` kịch bản #2 (RecipeId=512). |
| 5 | **Môi trường kiểm thử** | Môi trường Integration QA cô lập cho NotificationEventProcessor, RabbitMqNotificationWorker, EmailDispatcher và LegacyNotificationImporter; NotificationDbContext riêng, RabbitMQ broker/channel giả lập theo dõi ExchangeDeclare/QueueDeclare/BasicAck/BasicNack(requeue) và Dead-Letter Queue `jamesthew.notification.dead.queue`; spy cho NotificationsHub, ContestLiveHub, FCM và SMTP; không kết nối dịch vụ ngoài. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và cấu hình dữ liệu nền/stub: Seed 3 VIP active + 1 Expired. 2) Đóng gói payload sự kiện (IntegrationEventEnvelope v1 hoặc legacy JSON) và kích hoạt: Topic `recipe.published` (Direct): RecipeId=512, ContentType='ARTICLE', AuthorId=9001. 3) Theo dõi luồng xử lý tại `NotificationEventProcessor` / `RabbitMqNotificationWorker` (hoặc Importer/EmailDispatcher). 4) Truy vấn lại SQL (`Notifications`, `NotificationRecipients`, `ImportMarkers`) và đối chiếu spy: Kiểm tra bảng `Notifications`, SignalR, FCM và số lượng email `SendChefRecipePublishedAsync`. 5) Xác nhận hành vi ACK/NACK/DLQ và tính lũy đẳng khi phát lại cùng sự kiện; lưu log đã che PII. |
| 7 | **Dữ liệu để kiểm thử** | Seed: Seed 3 VIP active + 1 Expired; Trigger: Topic `recipe.published` (Direct): RecipeId=512, ContentType='ARTICLE', AuthorId=9001. |
| 8 | **Kết quả mong đợi** | Tạo thông báo đúng tập VIP (trừ AuthorId), `TargetUrl='/recipes/512'`, đẩy SignalR và FCM đồng bộ. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationEventProcessor (ProcessRecipePublishedAsync/ProcessTipPublishedAsync/ProcessChefRecipeWebNotificationAsync/ProcessChefRecipeEmailNotificationAsync). Thiết kế test case chi tiết; chưa chạy thực tế. |

### 178. NOT-EVENT-0178 — Pub/Sub Công thức & Mẹo bếp — Topic `recipe.published` kịch bản #3 (RecipeId=513) [NOT-EVENT-0178]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 178 |
| 2 | **ID/Mã kiểm thử** | NOT-EVENT-0178 |
| 3 | **Tên kiểm thử** | Pub/Sub Công thức & Mẹo bếp — Topic `recipe.published` kịch bản #3 (RecipeId=513) [NOT-EVENT-0178] |
| 4 | **Mô tả kiểm thử** | Xác minh luồng phân phối thông báo xuất bản công thức/mẹo bếp qua Topic và Fanout Pub/Sub: Topic `recipe.published` kịch bản #3 (RecipeId=513). |
| 5 | **Môi trường kiểm thử** | Môi trường Integration QA cô lập cho NotificationEventProcessor, RabbitMqNotificationWorker, EmailDispatcher và LegacyNotificationImporter; NotificationDbContext riêng, RabbitMQ broker/channel giả lập theo dõi ExchangeDeclare/QueueDeclare/BasicAck/BasicNack(requeue) và Dead-Letter Queue `jamesthew.notification.dead.queue`; spy cho NotificationsHub, ContestLiveHub, FCM và SMTP; không kết nối dịch vụ ngoài. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và cấu hình dữ liệu nền/stub: Seed 1 VIP active + 1 Expired. 2) Đóng gói payload sự kiện (IntegrationEventEnvelope v1 hoặc legacy JSON) và kích hoạt: Topic `recipe.published` (Envelope): RecipeId=513, ContentType='VIDEO', AuthorId=1. 3) Theo dõi luồng xử lý tại `NotificationEventProcessor` / `RabbitMqNotificationWorker` (hoặc Importer/EmailDispatcher). 4) Truy vấn lại SQL (`Notifications`, `NotificationRecipients`, `ImportMarkers`) và đối chiếu spy: Kiểm tra bảng `Notifications`, SignalR, FCM và số lượng email `SendChefRecipePublishedAsync`. 5) Xác nhận hành vi ACK/NACK/DLQ và tính lũy đẳng khi phát lại cùng sự kiện; lưu log đã che PII. |
| 7 | **Dữ liệu để kiểm thử** | Seed: Seed 1 VIP active + 1 Expired; Trigger: Topic `recipe.published` (Envelope): RecipeId=513, ContentType='VIDEO', AuthorId=1. |
| 8 | **Kết quả mong đợi** | Tạo thông báo đúng tập VIP (trừ AuthorId), `TargetUrl='/recipes/513'`, đẩy SignalR và FCM đồng bộ. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationEventProcessor (ProcessRecipePublishedAsync/ProcessTipPublishedAsync/ProcessChefRecipeWebNotificationAsync/ProcessChefRecipeEmailNotificationAsync). Thiết kế test case chi tiết; chưa chạy thực tế. |

### 179. NOT-EVENT-0179 — Pub/Sub Công thức & Mẹo bếp — Topic `recipe.published` kịch bản #4 (RecipeId=514) [NOT-EVENT-0179]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 179 |
| 2 | **ID/Mã kiểm thử** | NOT-EVENT-0179 |
| 3 | **Tên kiểm thử** | Pub/Sub Công thức & Mẹo bếp — Topic `recipe.published` kịch bản #4 (RecipeId=514) [NOT-EVENT-0179] |
| 4 | **Mô tả kiểm thử** | Xác minh luồng phân phối thông báo xuất bản công thức/mẹo bếp qua Topic và Fanout Pub/Sub: Topic `recipe.published` kịch bản #4 (RecipeId=514). |
| 5 | **Môi trường kiểm thử** | Môi trường Integration QA cô lập cho NotificationEventProcessor, RabbitMqNotificationWorker, EmailDispatcher và LegacyNotificationImporter; NotificationDbContext riêng, RabbitMQ broker/channel giả lập theo dõi ExchangeDeclare/QueueDeclare/BasicAck/BasicNack(requeue) và Dead-Letter Queue `jamesthew.notification.dead.queue`; spy cho NotificationsHub, ContestLiveHub, FCM và SMTP; không kết nối dịch vụ ngoài. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và cấu hình dữ liệu nền/stub: Seed 2 VIP active + 1 Expired. 2) Đóng gói payload sự kiện (IntegrationEventEnvelope v1 hoặc legacy JSON) và kích hoạt: Topic `recipe.published` (Direct): RecipeId=514, ContentType='ARTICLE', AuthorId=9001. 3) Theo dõi luồng xử lý tại `NotificationEventProcessor` / `RabbitMqNotificationWorker` (hoặc Importer/EmailDispatcher). 4) Truy vấn lại SQL (`Notifications`, `NotificationRecipients`, `ImportMarkers`) và đối chiếu spy: Kiểm tra bảng `Notifications`, SignalR, FCM và số lượng email `SendChefRecipePublishedAsync`. 5) Xác nhận hành vi ACK/NACK/DLQ và tính lũy đẳng khi phát lại cùng sự kiện; lưu log đã che PII. |
| 7 | **Dữ liệu để kiểm thử** | Seed: Seed 2 VIP active + 1 Expired; Trigger: Topic `recipe.published` (Direct): RecipeId=514, ContentType='ARTICLE', AuthorId=9001. |
| 8 | **Kết quả mong đợi** | Tạo thông báo đúng tập VIP (trừ AuthorId), `TargetUrl='/recipes/514'`, đẩy SignalR và FCM đồng bộ. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationEventProcessor (ProcessRecipePublishedAsync/ProcessTipPublishedAsync/ProcessChefRecipeWebNotificationAsync/ProcessChefRecipeEmailNotificationAsync). Thiết kế test case chi tiết; chưa chạy thực tế. |

### 180. NOT-EVENT-0180 — Pub/Sub Công thức & Mẹo bếp — Topic `recipe.published` kịch bản #5 (RecipeId=515) [NOT-EVENT-0180]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 180 |
| 2 | **ID/Mã kiểm thử** | NOT-EVENT-0180 |
| 3 | **Tên kiểm thử** | Pub/Sub Công thức & Mẹo bếp — Topic `recipe.published` kịch bản #5 (RecipeId=515) [NOT-EVENT-0180] |
| 4 | **Mô tả kiểm thử** | Xác minh luồng phân phối thông báo xuất bản công thức/mẹo bếp qua Topic và Fanout Pub/Sub: Topic `recipe.published` kịch bản #5 (RecipeId=515). |
| 5 | **Môi trường kiểm thử** | Môi trường Integration QA cô lập cho NotificationEventProcessor, RabbitMqNotificationWorker, EmailDispatcher và LegacyNotificationImporter; NotificationDbContext riêng, RabbitMQ broker/channel giả lập theo dõi ExchangeDeclare/QueueDeclare/BasicAck/BasicNack(requeue) và Dead-Letter Queue `jamesthew.notification.dead.queue`; spy cho NotificationsHub, ContestLiveHub, FCM và SMTP; không kết nối dịch vụ ngoài. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và cấu hình dữ liệu nền/stub: Seed 3 VIP active + 1 Expired. 2) Đóng gói payload sự kiện (IntegrationEventEnvelope v1 hoặc legacy JSON) và kích hoạt: Topic `recipe.published` (Envelope): RecipeId=515, ContentType='VIDEO', AuthorId=9001. 3) Theo dõi luồng xử lý tại `NotificationEventProcessor` / `RabbitMqNotificationWorker` (hoặc Importer/EmailDispatcher). 4) Truy vấn lại SQL (`Notifications`, `NotificationRecipients`, `ImportMarkers`) và đối chiếu spy: Kiểm tra bảng `Notifications`, SignalR, FCM và số lượng email `SendChefRecipePublishedAsync`. 5) Xác nhận hành vi ACK/NACK/DLQ và tính lũy đẳng khi phát lại cùng sự kiện; lưu log đã che PII. |
| 7 | **Dữ liệu để kiểm thử** | Seed: Seed 3 VIP active + 1 Expired; Trigger: Topic `recipe.published` (Envelope): RecipeId=515, ContentType='VIDEO', AuthorId=9001. |
| 8 | **Kết quả mong đợi** | Tạo thông báo đúng tập VIP (trừ AuthorId), `TargetUrl='/recipes/515'`, đẩy SignalR và FCM đồng bộ. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationEventProcessor (ProcessRecipePublishedAsync/ProcessTipPublishedAsync/ProcessChefRecipeWebNotificationAsync/ProcessChefRecipeEmailNotificationAsync). Thiết kế test case chi tiết; chưa chạy thực tế. |

### 181. NOT-EVENT-0181 — Pub/Sub Công thức & Mẹo bếp — Topic `recipe.published` kịch bản #6 (RecipeId=516) [NOT-EVENT-0181]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 181 |
| 2 | **ID/Mã kiểm thử** | NOT-EVENT-0181 |
| 3 | **Tên kiểm thử** | Pub/Sub Công thức & Mẹo bếp — Topic `recipe.published` kịch bản #6 (RecipeId=516) [NOT-EVENT-0181] |
| 4 | **Mô tả kiểm thử** | Xác minh luồng phân phối thông báo xuất bản công thức/mẹo bếp qua Topic và Fanout Pub/Sub: Topic `recipe.published` kịch bản #6 (RecipeId=516). |
| 5 | **Môi trường kiểm thử** | Môi trường Integration QA cô lập cho NotificationEventProcessor, RabbitMqNotificationWorker, EmailDispatcher và LegacyNotificationImporter; NotificationDbContext riêng, RabbitMQ broker/channel giả lập theo dõi ExchangeDeclare/QueueDeclare/BasicAck/BasicNack(requeue) và Dead-Letter Queue `jamesthew.notification.dead.queue`; spy cho NotificationsHub, ContestLiveHub, FCM và SMTP; không kết nối dịch vụ ngoài. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và cấu hình dữ liệu nền/stub: Seed 1 VIP active + 1 Expired. 2) Đóng gói payload sự kiện (IntegrationEventEnvelope v1 hoặc legacy JSON) và kích hoạt: Topic `recipe.published` (Direct): RecipeId=516, ContentType='ARTICLE', AuthorId=1. 3) Theo dõi luồng xử lý tại `NotificationEventProcessor` / `RabbitMqNotificationWorker` (hoặc Importer/EmailDispatcher). 4) Truy vấn lại SQL (`Notifications`, `NotificationRecipients`, `ImportMarkers`) và đối chiếu spy: Kiểm tra bảng `Notifications`, SignalR, FCM và số lượng email `SendChefRecipePublishedAsync`. 5) Xác nhận hành vi ACK/NACK/DLQ và tính lũy đẳng khi phát lại cùng sự kiện; lưu log đã che PII. |
| 7 | **Dữ liệu để kiểm thử** | Seed: Seed 1 VIP active + 1 Expired; Trigger: Topic `recipe.published` (Direct): RecipeId=516, ContentType='ARTICLE', AuthorId=1. |
| 8 | **Kết quả mong đợi** | Tạo thông báo đúng tập VIP (trừ AuthorId), `TargetUrl='/recipes/516'`, đẩy SignalR và FCM đồng bộ. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationEventProcessor (ProcessRecipePublishedAsync/ProcessTipPublishedAsync/ProcessChefRecipeWebNotificationAsync/ProcessChefRecipeEmailNotificationAsync). Thiết kế test case chi tiết; chưa chạy thực tế. |

### 182. NOT-EVENT-0182 — Pub/Sub Công thức & Mẹo bếp — Topic `recipe.published` kịch bản #7 (RecipeId=517) [NOT-EVENT-0182]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 182 |
| 2 | **ID/Mã kiểm thử** | NOT-EVENT-0182 |
| 3 | **Tên kiểm thử** | Pub/Sub Công thức & Mẹo bếp — Topic `recipe.published` kịch bản #7 (RecipeId=517) [NOT-EVENT-0182] |
| 4 | **Mô tả kiểm thử** | Xác minh luồng phân phối thông báo xuất bản công thức/mẹo bếp qua Topic và Fanout Pub/Sub: Topic `recipe.published` kịch bản #7 (RecipeId=517). |
| 5 | **Môi trường kiểm thử** | Môi trường Integration QA cô lập cho NotificationEventProcessor, RabbitMqNotificationWorker, EmailDispatcher và LegacyNotificationImporter; NotificationDbContext riêng, RabbitMQ broker/channel giả lập theo dõi ExchangeDeclare/QueueDeclare/BasicAck/BasicNack(requeue) và Dead-Letter Queue `jamesthew.notification.dead.queue`; spy cho NotificationsHub, ContestLiveHub, FCM và SMTP; không kết nối dịch vụ ngoài. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và cấu hình dữ liệu nền/stub: Seed 2 VIP active + 1 Expired. 2) Đóng gói payload sự kiện (IntegrationEventEnvelope v1 hoặc legacy JSON) và kích hoạt: Topic `recipe.published` (Envelope): RecipeId=517, ContentType='VIDEO', AuthorId=9001. 3) Theo dõi luồng xử lý tại `NotificationEventProcessor` / `RabbitMqNotificationWorker` (hoặc Importer/EmailDispatcher). 4) Truy vấn lại SQL (`Notifications`, `NotificationRecipients`, `ImportMarkers`) và đối chiếu spy: Kiểm tra bảng `Notifications`, SignalR, FCM và số lượng email `SendChefRecipePublishedAsync`. 5) Xác nhận hành vi ACK/NACK/DLQ và tính lũy đẳng khi phát lại cùng sự kiện; lưu log đã che PII. |
| 7 | **Dữ liệu để kiểm thử** | Seed: Seed 2 VIP active + 1 Expired; Trigger: Topic `recipe.published` (Envelope): RecipeId=517, ContentType='VIDEO', AuthorId=9001. |
| 8 | **Kết quả mong đợi** | Tạo thông báo đúng tập VIP (trừ AuthorId), `TargetUrl='/recipes/517'`, đẩy SignalR và FCM đồng bộ. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationEventProcessor (ProcessRecipePublishedAsync/ProcessTipPublishedAsync/ProcessChefRecipeWebNotificationAsync/ProcessChefRecipeEmailNotificationAsync). Thiết kế test case chi tiết; chưa chạy thực tế. |

### 183. NOT-EVENT-0183 — Pub/Sub Công thức & Mẹo bếp — Topic `recipe.published` kịch bản #8 (RecipeId=518) [NOT-EVENT-0183]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 183 |
| 2 | **ID/Mã kiểm thử** | NOT-EVENT-0183 |
| 3 | **Tên kiểm thử** | Pub/Sub Công thức & Mẹo bếp — Topic `recipe.published` kịch bản #8 (RecipeId=518) [NOT-EVENT-0183] |
| 4 | **Mô tả kiểm thử** | Xác minh luồng phân phối thông báo xuất bản công thức/mẹo bếp qua Topic và Fanout Pub/Sub: Topic `recipe.published` kịch bản #8 (RecipeId=518). |
| 5 | **Môi trường kiểm thử** | Môi trường Integration QA cô lập cho NotificationEventProcessor, RabbitMqNotificationWorker, EmailDispatcher và LegacyNotificationImporter; NotificationDbContext riêng, RabbitMQ broker/channel giả lập theo dõi ExchangeDeclare/QueueDeclare/BasicAck/BasicNack(requeue) và Dead-Letter Queue `jamesthew.notification.dead.queue`; spy cho NotificationsHub, ContestLiveHub, FCM và SMTP; không kết nối dịch vụ ngoài. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và cấu hình dữ liệu nền/stub: Seed 3 VIP active + 1 Expired. 2) Đóng gói payload sự kiện (IntegrationEventEnvelope v1 hoặc legacy JSON) và kích hoạt: Topic `recipe.published` (Direct): RecipeId=518, ContentType='ARTICLE', AuthorId=9001. 3) Theo dõi luồng xử lý tại `NotificationEventProcessor` / `RabbitMqNotificationWorker` (hoặc Importer/EmailDispatcher). 4) Truy vấn lại SQL (`Notifications`, `NotificationRecipients`, `ImportMarkers`) và đối chiếu spy: Kiểm tra bảng `Notifications`, SignalR, FCM và số lượng email `SendChefRecipePublishedAsync`. 5) Xác nhận hành vi ACK/NACK/DLQ và tính lũy đẳng khi phát lại cùng sự kiện; lưu log đã che PII. |
| 7 | **Dữ liệu để kiểm thử** | Seed: Seed 3 VIP active + 1 Expired; Trigger: Topic `recipe.published` (Direct): RecipeId=518, ContentType='ARTICLE', AuthorId=9001. |
| 8 | **Kết quả mong đợi** | Tạo thông báo đúng tập VIP (trừ AuthorId), `TargetUrl='/recipes/518'`, đẩy SignalR và FCM đồng bộ. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationEventProcessor (ProcessRecipePublishedAsync/ProcessTipPublishedAsync/ProcessChefRecipeWebNotificationAsync/ProcessChefRecipeEmailNotificationAsync). Thiết kế test case chi tiết; chưa chạy thực tế. |

### 184. NOT-EVENT-0184 — Pub/Sub Công thức & Mẹo bếp — Topic `recipe.published` kịch bản #9 (RecipeId=519) [NOT-EVENT-0184]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 184 |
| 2 | **ID/Mã kiểm thử** | NOT-EVENT-0184 |
| 3 | **Tên kiểm thử** | Pub/Sub Công thức & Mẹo bếp — Topic `recipe.published` kịch bản #9 (RecipeId=519) [NOT-EVENT-0184] |
| 4 | **Mô tả kiểm thử** | Xác minh luồng phân phối thông báo xuất bản công thức/mẹo bếp qua Topic và Fanout Pub/Sub: Topic `recipe.published` kịch bản #9 (RecipeId=519). |
| 5 | **Môi trường kiểm thử** | Môi trường Integration QA cô lập cho NotificationEventProcessor, RabbitMqNotificationWorker, EmailDispatcher và LegacyNotificationImporter; NotificationDbContext riêng, RabbitMQ broker/channel giả lập theo dõi ExchangeDeclare/QueueDeclare/BasicAck/BasicNack(requeue) và Dead-Letter Queue `jamesthew.notification.dead.queue`; spy cho NotificationsHub, ContestLiveHub, FCM và SMTP; không kết nối dịch vụ ngoài. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và cấu hình dữ liệu nền/stub: Seed 1 VIP active + 1 Expired. 2) Đóng gói payload sự kiện (IntegrationEventEnvelope v1 hoặc legacy JSON) và kích hoạt: Topic `recipe.published` (Envelope): RecipeId=519, ContentType='VIDEO', AuthorId=1. 3) Theo dõi luồng xử lý tại `NotificationEventProcessor` / `RabbitMqNotificationWorker` (hoặc Importer/EmailDispatcher). 4) Truy vấn lại SQL (`Notifications`, `NotificationRecipients`, `ImportMarkers`) và đối chiếu spy: Kiểm tra bảng `Notifications`, SignalR, FCM và số lượng email `SendChefRecipePublishedAsync`. 5) Xác nhận hành vi ACK/NACK/DLQ và tính lũy đẳng khi phát lại cùng sự kiện; lưu log đã che PII. |
| 7 | **Dữ liệu để kiểm thử** | Seed: Seed 1 VIP active + 1 Expired; Trigger: Topic `recipe.published` (Envelope): RecipeId=519, ContentType='VIDEO', AuthorId=1. |
| 8 | **Kết quả mong đợi** | Tạo thông báo đúng tập VIP (trừ AuthorId), `TargetUrl='/recipes/519'`, đẩy SignalR và FCM đồng bộ. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationEventProcessor (ProcessRecipePublishedAsync/ProcessTipPublishedAsync/ProcessChefRecipeWebNotificationAsync/ProcessChefRecipeEmailNotificationAsync). Thiết kế test case chi tiết; chưa chạy thực tế. |

### 185. NOT-EVENT-0185 — Pub/Sub Công thức & Mẹo bếp — Topic `recipe.published` kịch bản #10 (RecipeId=520) [NOT-EVENT-0185]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 185 |
| 2 | **ID/Mã kiểm thử** | NOT-EVENT-0185 |
| 3 | **Tên kiểm thử** | Pub/Sub Công thức & Mẹo bếp — Topic `recipe.published` kịch bản #10 (RecipeId=520) [NOT-EVENT-0185] |
| 4 | **Mô tả kiểm thử** | Xác minh luồng phân phối thông báo xuất bản công thức/mẹo bếp qua Topic và Fanout Pub/Sub: Topic `recipe.published` kịch bản #10 (RecipeId=520). |
| 5 | **Môi trường kiểm thử** | Môi trường Integration QA cô lập cho NotificationEventProcessor, RabbitMqNotificationWorker, EmailDispatcher và LegacyNotificationImporter; NotificationDbContext riêng, RabbitMQ broker/channel giả lập theo dõi ExchangeDeclare/QueueDeclare/BasicAck/BasicNack(requeue) và Dead-Letter Queue `jamesthew.notification.dead.queue`; spy cho NotificationsHub, ContestLiveHub, FCM và SMTP; không kết nối dịch vụ ngoài. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và cấu hình dữ liệu nền/stub: Seed 2 VIP active + 1 Expired. 2) Đóng gói payload sự kiện (IntegrationEventEnvelope v1 hoặc legacy JSON) và kích hoạt: Topic `recipe.published` (Direct): RecipeId=520, ContentType='ARTICLE', AuthorId=9001. 3) Theo dõi luồng xử lý tại `NotificationEventProcessor` / `RabbitMqNotificationWorker` (hoặc Importer/EmailDispatcher). 4) Truy vấn lại SQL (`Notifications`, `NotificationRecipients`, `ImportMarkers`) và đối chiếu spy: Kiểm tra bảng `Notifications`, SignalR, FCM và số lượng email `SendChefRecipePublishedAsync`. 5) Xác nhận hành vi ACK/NACK/DLQ và tính lũy đẳng khi phát lại cùng sự kiện; lưu log đã che PII. |
| 7 | **Dữ liệu để kiểm thử** | Seed: Seed 2 VIP active + 1 Expired; Trigger: Topic `recipe.published` (Direct): RecipeId=520, ContentType='ARTICLE', AuthorId=9001. |
| 8 | **Kết quả mong đợi** | Tạo thông báo đúng tập VIP (trừ AuthorId), `TargetUrl='/recipes/520'`, đẩy SignalR và FCM đồng bộ. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationEventProcessor (ProcessRecipePublishedAsync/ProcessTipPublishedAsync/ProcessChefRecipeWebNotificationAsync/ProcessChefRecipeEmailNotificationAsync). Thiết kế test case chi tiết; chưa chạy thực tế. |

### 186. NOT-EVENT-0186 — Pub/Sub Công thức & Mẹo bếp — Topic `recipe.published` kịch bản #11 (RecipeId=521) [NOT-EVENT-0186]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 186 |
| 2 | **ID/Mã kiểm thử** | NOT-EVENT-0186 |
| 3 | **Tên kiểm thử** | Pub/Sub Công thức & Mẹo bếp — Topic `recipe.published` kịch bản #11 (RecipeId=521) [NOT-EVENT-0186] |
| 4 | **Mô tả kiểm thử** | Xác minh luồng phân phối thông báo xuất bản công thức/mẹo bếp qua Topic và Fanout Pub/Sub: Topic `recipe.published` kịch bản #11 (RecipeId=521). |
| 5 | **Môi trường kiểm thử** | Môi trường Integration QA cô lập cho NotificationEventProcessor, RabbitMqNotificationWorker, EmailDispatcher và LegacyNotificationImporter; NotificationDbContext riêng, RabbitMQ broker/channel giả lập theo dõi ExchangeDeclare/QueueDeclare/BasicAck/BasicNack(requeue) và Dead-Letter Queue `jamesthew.notification.dead.queue`; spy cho NotificationsHub, ContestLiveHub, FCM và SMTP; không kết nối dịch vụ ngoài. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và cấu hình dữ liệu nền/stub: Seed 3 VIP active + 1 Expired. 2) Đóng gói payload sự kiện (IntegrationEventEnvelope v1 hoặc legacy JSON) và kích hoạt: Topic `recipe.published` (Envelope): RecipeId=521, ContentType='VIDEO', AuthorId=9001. 3) Theo dõi luồng xử lý tại `NotificationEventProcessor` / `RabbitMqNotificationWorker` (hoặc Importer/EmailDispatcher). 4) Truy vấn lại SQL (`Notifications`, `NotificationRecipients`, `ImportMarkers`) và đối chiếu spy: Kiểm tra bảng `Notifications`, SignalR, FCM và số lượng email `SendChefRecipePublishedAsync`. 5) Xác nhận hành vi ACK/NACK/DLQ và tính lũy đẳng khi phát lại cùng sự kiện; lưu log đã che PII. |
| 7 | **Dữ liệu để kiểm thử** | Seed: Seed 3 VIP active + 1 Expired; Trigger: Topic `recipe.published` (Envelope): RecipeId=521, ContentType='VIDEO', AuthorId=9001. |
| 8 | **Kết quả mong đợi** | Tạo thông báo đúng tập VIP (trừ AuthorId), `TargetUrl='/recipes/521'`, đẩy SignalR và FCM đồng bộ. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationEventProcessor (ProcessRecipePublishedAsync/ProcessTipPublishedAsync/ProcessChefRecipeWebNotificationAsync/ProcessChefRecipeEmailNotificationAsync). Thiết kế test case chi tiết; chưa chạy thực tế. |

### 187. NOT-EVENT-0187 — Pub/Sub Công thức & Mẹo bếp — Topic `recipe.published` kịch bản #12 (RecipeId=522) [NOT-EVENT-0187]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 187 |
| 2 | **ID/Mã kiểm thử** | NOT-EVENT-0187 |
| 3 | **Tên kiểm thử** | Pub/Sub Công thức & Mẹo bếp — Topic `recipe.published` kịch bản #12 (RecipeId=522) [NOT-EVENT-0187] |
| 4 | **Mô tả kiểm thử** | Xác minh luồng phân phối thông báo xuất bản công thức/mẹo bếp qua Topic và Fanout Pub/Sub: Topic `recipe.published` kịch bản #12 (RecipeId=522). |
| 5 | **Môi trường kiểm thử** | Môi trường Integration QA cô lập cho NotificationEventProcessor, RabbitMqNotificationWorker, EmailDispatcher và LegacyNotificationImporter; NotificationDbContext riêng, RabbitMQ broker/channel giả lập theo dõi ExchangeDeclare/QueueDeclare/BasicAck/BasicNack(requeue) và Dead-Letter Queue `jamesthew.notification.dead.queue`; spy cho NotificationsHub, ContestLiveHub, FCM và SMTP; không kết nối dịch vụ ngoài. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và cấu hình dữ liệu nền/stub: Seed 1 VIP active + 1 Expired. 2) Đóng gói payload sự kiện (IntegrationEventEnvelope v1 hoặc legacy JSON) và kích hoạt: Topic `recipe.published` (Direct): RecipeId=522, ContentType='ARTICLE', AuthorId=1. 3) Theo dõi luồng xử lý tại `NotificationEventProcessor` / `RabbitMqNotificationWorker` (hoặc Importer/EmailDispatcher). 4) Truy vấn lại SQL (`Notifications`, `NotificationRecipients`, `ImportMarkers`) và đối chiếu spy: Kiểm tra bảng `Notifications`, SignalR, FCM và số lượng email `SendChefRecipePublishedAsync`. 5) Xác nhận hành vi ACK/NACK/DLQ và tính lũy đẳng khi phát lại cùng sự kiện; lưu log đã che PII. |
| 7 | **Dữ liệu để kiểm thử** | Seed: Seed 1 VIP active + 1 Expired; Trigger: Topic `recipe.published` (Direct): RecipeId=522, ContentType='ARTICLE', AuthorId=1. |
| 8 | **Kết quả mong đợi** | Tạo thông báo đúng tập VIP (trừ AuthorId), `TargetUrl='/recipes/522'`, đẩy SignalR và FCM đồng bộ. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationEventProcessor (ProcessRecipePublishedAsync/ProcessTipPublishedAsync/ProcessChefRecipeWebNotificationAsync/ProcessChefRecipeEmailNotificationAsync). Thiết kế test case chi tiết; chưa chạy thực tế. |

### 188. NOT-EVENT-0188 — Pub/Sub Công thức & Mẹo bếp — Topic `recipe.published` kịch bản #13 (RecipeId=523) [NOT-EVENT-0188]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 188 |
| 2 | **ID/Mã kiểm thử** | NOT-EVENT-0188 |
| 3 | **Tên kiểm thử** | Pub/Sub Công thức & Mẹo bếp — Topic `recipe.published` kịch bản #13 (RecipeId=523) [NOT-EVENT-0188] |
| 4 | **Mô tả kiểm thử** | Xác minh luồng phân phối thông báo xuất bản công thức/mẹo bếp qua Topic và Fanout Pub/Sub: Topic `recipe.published` kịch bản #13 (RecipeId=523). |
| 5 | **Môi trường kiểm thử** | Môi trường Integration QA cô lập cho NotificationEventProcessor, RabbitMqNotificationWorker, EmailDispatcher và LegacyNotificationImporter; NotificationDbContext riêng, RabbitMQ broker/channel giả lập theo dõi ExchangeDeclare/QueueDeclare/BasicAck/BasicNack(requeue) và Dead-Letter Queue `jamesthew.notification.dead.queue`; spy cho NotificationsHub, ContestLiveHub, FCM và SMTP; không kết nối dịch vụ ngoài. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và cấu hình dữ liệu nền/stub: Seed 2 VIP active + 1 Expired. 2) Đóng gói payload sự kiện (IntegrationEventEnvelope v1 hoặc legacy JSON) và kích hoạt: Topic `recipe.published` (Envelope): RecipeId=523, ContentType='VIDEO', AuthorId=9001. 3) Theo dõi luồng xử lý tại `NotificationEventProcessor` / `RabbitMqNotificationWorker` (hoặc Importer/EmailDispatcher). 4) Truy vấn lại SQL (`Notifications`, `NotificationRecipients`, `ImportMarkers`) và đối chiếu spy: Kiểm tra bảng `Notifications`, SignalR, FCM và số lượng email `SendChefRecipePublishedAsync`. 5) Xác nhận hành vi ACK/NACK/DLQ và tính lũy đẳng khi phát lại cùng sự kiện; lưu log đã che PII. |
| 7 | **Dữ liệu để kiểm thử** | Seed: Seed 2 VIP active + 1 Expired; Trigger: Topic `recipe.published` (Envelope): RecipeId=523, ContentType='VIDEO', AuthorId=9001. |
| 8 | **Kết quả mong đợi** | Tạo thông báo đúng tập VIP (trừ AuthorId), `TargetUrl='/recipes/523'`, đẩy SignalR và FCM đồng bộ. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationEventProcessor (ProcessRecipePublishedAsync/ProcessTipPublishedAsync/ProcessChefRecipeWebNotificationAsync/ProcessChefRecipeEmailNotificationAsync). Thiết kế test case chi tiết; chưa chạy thực tế. |

### 189. NOT-EVENT-0189 — Pub/Sub Công thức & Mẹo bếp — Topic `recipe.published` kịch bản #14 (RecipeId=524) [NOT-EVENT-0189]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 189 |
| 2 | **ID/Mã kiểm thử** | NOT-EVENT-0189 |
| 3 | **Tên kiểm thử** | Pub/Sub Công thức & Mẹo bếp — Topic `recipe.published` kịch bản #14 (RecipeId=524) [NOT-EVENT-0189] |
| 4 | **Mô tả kiểm thử** | Xác minh luồng phân phối thông báo xuất bản công thức/mẹo bếp qua Topic và Fanout Pub/Sub: Topic `recipe.published` kịch bản #14 (RecipeId=524). |
| 5 | **Môi trường kiểm thử** | Môi trường Integration QA cô lập cho NotificationEventProcessor, RabbitMqNotificationWorker, EmailDispatcher và LegacyNotificationImporter; NotificationDbContext riêng, RabbitMQ broker/channel giả lập theo dõi ExchangeDeclare/QueueDeclare/BasicAck/BasicNack(requeue) và Dead-Letter Queue `jamesthew.notification.dead.queue`; spy cho NotificationsHub, ContestLiveHub, FCM và SMTP; không kết nối dịch vụ ngoài. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và cấu hình dữ liệu nền/stub: Seed 3 VIP active + 1 Expired. 2) Đóng gói payload sự kiện (IntegrationEventEnvelope v1 hoặc legacy JSON) và kích hoạt: Topic `recipe.published` (Direct): RecipeId=524, ContentType='ARTICLE', AuthorId=9001. 3) Theo dõi luồng xử lý tại `NotificationEventProcessor` / `RabbitMqNotificationWorker` (hoặc Importer/EmailDispatcher). 4) Truy vấn lại SQL (`Notifications`, `NotificationRecipients`, `ImportMarkers`) và đối chiếu spy: Kiểm tra bảng `Notifications`, SignalR, FCM và số lượng email `SendChefRecipePublishedAsync`. 5) Xác nhận hành vi ACK/NACK/DLQ và tính lũy đẳng khi phát lại cùng sự kiện; lưu log đã che PII. |
| 7 | **Dữ liệu để kiểm thử** | Seed: Seed 3 VIP active + 1 Expired; Trigger: Topic `recipe.published` (Direct): RecipeId=524, ContentType='ARTICLE', AuthorId=9001. |
| 8 | **Kết quả mong đợi** | Tạo thông báo đúng tập VIP (trừ AuthorId), `TargetUrl='/recipes/524'`, đẩy SignalR và FCM đồng bộ. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationEventProcessor (ProcessRecipePublishedAsync/ProcessTipPublishedAsync/ProcessChefRecipeWebNotificationAsync/ProcessChefRecipeEmailNotificationAsync). Thiết kế test case chi tiết; chưa chạy thực tế. |

### 190. NOT-EVENT-0190 — Pub/Sub Công thức & Mẹo bếp — Topic `recipe.published` kịch bản #15 (RecipeId=525) [NOT-EVENT-0190]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 190 |
| 2 | **ID/Mã kiểm thử** | NOT-EVENT-0190 |
| 3 | **Tên kiểm thử** | Pub/Sub Công thức & Mẹo bếp — Topic `recipe.published` kịch bản #15 (RecipeId=525) [NOT-EVENT-0190] |
| 4 | **Mô tả kiểm thử** | Xác minh luồng phân phối thông báo xuất bản công thức/mẹo bếp qua Topic và Fanout Pub/Sub: Topic `recipe.published` kịch bản #15 (RecipeId=525). |
| 5 | **Môi trường kiểm thử** | Môi trường Integration QA cô lập cho NotificationEventProcessor, RabbitMqNotificationWorker, EmailDispatcher và LegacyNotificationImporter; NotificationDbContext riêng, RabbitMQ broker/channel giả lập theo dõi ExchangeDeclare/QueueDeclare/BasicAck/BasicNack(requeue) và Dead-Letter Queue `jamesthew.notification.dead.queue`; spy cho NotificationsHub, ContestLiveHub, FCM và SMTP; không kết nối dịch vụ ngoài. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và cấu hình dữ liệu nền/stub: Seed 1 VIP active + 1 Expired. 2) Đóng gói payload sự kiện (IntegrationEventEnvelope v1 hoặc legacy JSON) và kích hoạt: Topic `recipe.published` (Envelope): RecipeId=525, ContentType='VIDEO', AuthorId=1. 3) Theo dõi luồng xử lý tại `NotificationEventProcessor` / `RabbitMqNotificationWorker` (hoặc Importer/EmailDispatcher). 4) Truy vấn lại SQL (`Notifications`, `NotificationRecipients`, `ImportMarkers`) và đối chiếu spy: Kiểm tra bảng `Notifications`, SignalR, FCM và số lượng email `SendChefRecipePublishedAsync`. 5) Xác nhận hành vi ACK/NACK/DLQ và tính lũy đẳng khi phát lại cùng sự kiện; lưu log đã che PII. |
| 7 | **Dữ liệu để kiểm thử** | Seed: Seed 1 VIP active + 1 Expired; Trigger: Topic `recipe.published` (Envelope): RecipeId=525, ContentType='VIDEO', AuthorId=1. |
| 8 | **Kết quả mong đợi** | Tạo thông báo đúng tập VIP (trừ AuthorId), `TargetUrl='/recipes/525'`, đẩy SignalR và FCM đồng bộ. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationEventProcessor (ProcessRecipePublishedAsync/ProcessTipPublishedAsync/ProcessChefRecipeWebNotificationAsync/ProcessChefRecipeEmailNotificationAsync). Thiết kế test case chi tiết; chưa chạy thực tế. |

### 191. NOT-EVENT-0191 — Pub/Sub Công thức & Mẹo bếp — Topic `tip.published`: gửi thông báo mẹo bếp mới tới VIP active, loại trừ `AuthorId`, dẫn về `/tips` [NOT-EVENT-0191]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 191 |
| 2 | **ID/Mã kiểm thử** | NOT-EVENT-0191 |
| 3 | **Tên kiểm thử** | Pub/Sub Công thức & Mẹo bếp — Topic `tip.published`: gửi thông báo mẹo bếp mới tới VIP active, loại trừ `AuthorId`, dẫn về `/tips` [NOT-EVENT-0191] |
| 4 | **Mô tả kiểm thử** | Xác minh luồng phân phối thông báo xuất bản công thức/mẹo bếp qua Topic và Fanout Pub/Sub: Topic `tip.published`: gửi thông báo mẹo bếp mới tới VIP active, loại trừ `AuthorId`, dẫn về `/tips`. |
| 5 | **Môi trường kiểm thử** | Môi trường Integration QA cô lập cho NotificationEventProcessor, RabbitMqNotificationWorker, EmailDispatcher và LegacyNotificationImporter; NotificationDbContext riêng, RabbitMQ broker/channel giả lập theo dõi ExchangeDeclare/QueueDeclare/BasicAck/BasicNack(requeue) và Dead-Letter Queue `jamesthew.notification.dead.queue`; spy cho NotificationsHub, ContestLiveHub, FCM và SMTP; không kết nối dịch vụ ngoài. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và cấu hình dữ liệu nền/stub: Seed User 1 (VIP, tác giả), User 2 (VIP), User 3 (FREE). 2) Đóng gói payload sự kiện (IntegrationEventEnvelope v1 hoặc legacy JSON) và kích hoạt: Topic `tip.published`: TipId=701, Title='Tempering Chocolate', AuthorId=1. 3) Theo dõi luồng xử lý tại `NotificationEventProcessor` / `RabbitMqNotificationWorker` (hoặc Importer/EmailDispatcher). 4) Truy vấn lại SQL (`Notifications`, `NotificationRecipients`, `ImportMarkers`) và đối chiếu spy: Kiểm tra bảng `Notifications`, SignalR, FCM và số lượng email `SendChefRecipePublishedAsync`. 5) Xác nhận hành vi ACK/NACK/DLQ và tính lũy đẳng khi phát lại cùng sự kiện; lưu log đã che PII. |
| 7 | **Dữ liệu để kiểm thử** | Seed: Seed User 1 (VIP, tác giả), User 2 (VIP), User 3 (FREE); Trigger: Topic `tip.published`: TipId=701, Title='Tempering Chocolate', AuthorId=1. |
| 8 | **Kết quả mong đợi** | Chỉ User 2 nhận `'New culinary tip: Tempering Chocolate'`, message `'Chef James Thew's community shared a new kitchen technique.'`, `TargetUrl='/tips'`, `EventKey='tip.published:701:user:2'`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationEventProcessor (ProcessRecipePublishedAsync/ProcessTipPublishedAsync/ProcessChefRecipeWebNotificationAsync/ProcessChefRecipeEmailNotificationAsync). Thiết kế test case chi tiết; chưa chạy thực tế. |

### 192. NOT-EVENT-0192 — Pub/Sub Công thức & Mẹo bếp — Topic `tip.published`: AuthorId = null -> gửi cho toàn bộ VIP active [NOT-EVENT-0192]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 192 |
| 2 | **ID/Mã kiểm thử** | NOT-EVENT-0192 |
| 3 | **Tên kiểm thử** | Pub/Sub Công thức & Mẹo bếp — Topic `tip.published`: AuthorId = null -> gửi cho toàn bộ VIP active [NOT-EVENT-0192] |
| 4 | **Mô tả kiểm thử** | Xác minh luồng phân phối thông báo xuất bản công thức/mẹo bếp qua Topic và Fanout Pub/Sub: Topic `tip.published`: AuthorId = null -> gửi cho toàn bộ VIP active. |
| 5 | **Môi trường kiểm thử** | Môi trường Integration QA cô lập cho NotificationEventProcessor, RabbitMqNotificationWorker, EmailDispatcher và LegacyNotificationImporter; NotificationDbContext riêng, RabbitMQ broker/channel giả lập theo dõi ExchangeDeclare/QueueDeclare/BasicAck/BasicNack(requeue) và Dead-Letter Queue `jamesthew.notification.dead.queue`; spy cho NotificationsHub, ContestLiveHub, FCM và SMTP; không kết nối dịch vụ ngoài. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và cấu hình dữ liệu nền/stub: Seed 2 VIP active. 2) Đóng gói payload sự kiện (IntegrationEventEnvelope v1 hoặc legacy JSON) và kích hoạt: Topic `tip.published`: TipId=702, AuthorId=null. 3) Theo dõi luồng xử lý tại `NotificationEventProcessor` / `RabbitMqNotificationWorker` (hoặc Importer/EmailDispatcher). 4) Truy vấn lại SQL (`Notifications`, `NotificationRecipients`, `ImportMarkers`) và đối chiếu spy: Kiểm tra bảng `Notifications`, SignalR, FCM và số lượng email `SendChefRecipePublishedAsync`. 5) Xác nhận hành vi ACK/NACK/DLQ và tính lũy đẳng khi phát lại cùng sự kiện; lưu log đã che PII. |
| 7 | **Dữ liệu để kiểm thử** | Seed: Seed 2 VIP active; Trigger: Topic `tip.published`: TipId=702, AuthorId=null. |
| 8 | **Kết quả mong đợi** | Cả 2 VIP đều nhận thông báo. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationEventProcessor (ProcessRecipePublishedAsync/ProcessTipPublishedAsync/ProcessChefRecipeWebNotificationAsync/ProcessChefRecipeEmailNotificationAsync). Thiết kế test case chi tiết; chưa chạy thực tế. |

### 193. NOT-EVENT-0193 — Pub/Sub Công thức & Mẹo bếp — Topic `tip.published`: bỏ qua hoàn toàn tài khoản FREE và Member đã hết hạn [NOT-EVENT-0193]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 193 |
| 2 | **ID/Mã kiểm thử** | NOT-EVENT-0193 |
| 3 | **Tên kiểm thử** | Pub/Sub Công thức & Mẹo bếp — Topic `tip.published`: bỏ qua hoàn toàn tài khoản FREE và Member đã hết hạn [NOT-EVENT-0193] |
| 4 | **Mô tả kiểm thử** | Xác minh luồng phân phối thông báo xuất bản công thức/mẹo bếp qua Topic và Fanout Pub/Sub: Topic `tip.published`: bỏ qua hoàn toàn tài khoản FREE và Member đã hết hạn. |
| 5 | **Môi trường kiểm thử** | Môi trường Integration QA cô lập cho NotificationEventProcessor, RabbitMqNotificationWorker, EmailDispatcher và LegacyNotificationImporter; NotificationDbContext riêng, RabbitMQ broker/channel giả lập theo dõi ExchangeDeclare/QueueDeclare/BasicAck/BasicNack(requeue) và Dead-Letter Queue `jamesthew.notification.dead.queue`; spy cho NotificationsHub, ContestLiveHub, FCM và SMTP; không kết nối dịch vụ ngoài. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và cấu hình dữ liệu nền/stub: Seed 1 FREE + 1 Expired Member. 2) Đóng gói payload sự kiện (IntegrationEventEnvelope v1 hoặc legacy JSON) và kích hoạt: Topic `tip.published`: TipId=703, AuthorId=99. 3) Theo dõi luồng xử lý tại `NotificationEventProcessor` / `RabbitMqNotificationWorker` (hoặc Importer/EmailDispatcher). 4) Truy vấn lại SQL (`Notifications`, `NotificationRecipients`, `ImportMarkers`) và đối chiếu spy: Kiểm tra bảng `Notifications`, SignalR, FCM và số lượng email `SendChefRecipePublishedAsync`. 5) Xác nhận hành vi ACK/NACK/DLQ và tính lũy đẳng khi phát lại cùng sự kiện; lưu log đã che PII. |
| 7 | **Dữ liệu để kiểm thử** | Seed: Seed 1 FREE + 1 Expired Member; Trigger: Topic `tip.published`: TipId=703, AuthorId=99. |
| 8 | **Kết quả mong đợi** | 0 thông báo được tạo. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationEventProcessor (ProcessRecipePublishedAsync/ProcessTipPublishedAsync/ProcessChefRecipeWebNotificationAsync/ProcessChefRecipeEmailNotificationAsync). Thiết kế test case chi tiết; chưa chạy thực tế. |

### 194. NOT-EVENT-0194 — Pub/Sub Công thức & Mẹo bếp — Topic `tip.published`: khử trùng lặp khi phát lại cùng TipId [NOT-EVENT-0194]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 194 |
| 2 | **ID/Mã kiểm thử** | NOT-EVENT-0194 |
| 3 | **Tên kiểm thử** | Pub/Sub Công thức & Mẹo bếp — Topic `tip.published`: khử trùng lặp khi phát lại cùng TipId [NOT-EVENT-0194] |
| 4 | **Mô tả kiểm thử** | Xác minh luồng phân phối thông báo xuất bản công thức/mẹo bếp qua Topic và Fanout Pub/Sub: Topic `tip.published`: khử trùng lặp khi phát lại cùng TipId. |
| 5 | **Môi trường kiểm thử** | Môi trường Integration QA cô lập cho NotificationEventProcessor, RabbitMqNotificationWorker, EmailDispatcher và LegacyNotificationImporter; NotificationDbContext riêng, RabbitMQ broker/channel giả lập theo dõi ExchangeDeclare/QueueDeclare/BasicAck/BasicNack(requeue) và Dead-Letter Queue `jamesthew.notification.dead.queue`; spy cho NotificationsHub, ContestLiveHub, FCM và SMTP; không kết nối dịch vụ ngoài. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và cấu hình dữ liệu nền/stub: Seed 2 VIP active. 2) Đóng gói payload sự kiện (IntegrationEventEnvelope v1 hoặc legacy JSON) và kích hoạt: Phát 2 lần `TipId=704`. 3) Theo dõi luồng xử lý tại `NotificationEventProcessor` / `RabbitMqNotificationWorker` (hoặc Importer/EmailDispatcher). 4) Truy vấn lại SQL (`Notifications`, `NotificationRecipients`, `ImportMarkers`) và đối chiếu spy: Kiểm tra bảng `Notifications`, SignalR, FCM và số lượng email `SendChefRecipePublishedAsync`. 5) Xác nhận hành vi ACK/NACK/DLQ và tính lũy đẳng khi phát lại cùng sự kiện; lưu log đã che PII. |
| 7 | **Dữ liệu để kiểm thử** | Seed: Seed 2 VIP active; Trigger: Phát 2 lần `TipId=704`. |
| 8 | **Kết quả mong đợi** | Không tạo thông báo trùng lặp nhờ `EventKey='tip.published:704:user:{id}'`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationEventProcessor (ProcessRecipePublishedAsync/ProcessTipPublishedAsync/ProcessChefRecipeWebNotificationAsync/ProcessChefRecipeEmailNotificationAsync). Thiết kế test case chi tiết; chưa chạy thực tế. |

### 195. NOT-EVENT-0195 — Pub/Sub Công thức & Mẹo bếp — Topic `tip.published`: chia lô an toàn trên 520 VIP active (`Chunk(500)`) [NOT-EVENT-0195]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 195 |
| 2 | **ID/Mã kiểm thử** | NOT-EVENT-0195 |
| 3 | **Tên kiểm thử** | Pub/Sub Công thức & Mẹo bếp — Topic `tip.published`: chia lô an toàn trên 520 VIP active (`Chunk(500)`) [NOT-EVENT-0195] |
| 4 | **Mô tả kiểm thử** | Xác minh luồng phân phối thông báo xuất bản công thức/mẹo bếp qua Topic và Fanout Pub/Sub: Topic `tip.published`: chia lô an toàn trên 520 VIP active (`Chunk(500)`). |
| 5 | **Môi trường kiểm thử** | Môi trường Integration QA cô lập cho NotificationEventProcessor, RabbitMqNotificationWorker, EmailDispatcher và LegacyNotificationImporter; NotificationDbContext riêng, RabbitMQ broker/channel giả lập theo dõi ExchangeDeclare/QueueDeclare/BasicAck/BasicNack(requeue) và Dead-Letter Queue `jamesthew.notification.dead.queue`; spy cho NotificationsHub, ContestLiveHub, FCM và SMTP; không kết nối dịch vụ ngoài. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và cấu hình dữ liệu nền/stub: Seed 520 VIP active. 2) Đóng gói payload sự kiện (IntegrationEventEnvelope v1 hoặc legacy JSON) và kích hoạt: Topic `tip.published`: TipId=705, AuthorId=9999. 3) Theo dõi luồng xử lý tại `NotificationEventProcessor` / `RabbitMqNotificationWorker` (hoặc Importer/EmailDispatcher). 4) Truy vấn lại SQL (`Notifications`, `NotificationRecipients`, `ImportMarkers`) và đối chiếu spy: Kiểm tra bảng `Notifications`, SignalR, FCM và số lượng email `SendChefRecipePublishedAsync`. 5) Xác nhận hành vi ACK/NACK/DLQ và tính lũy đẳng khi phát lại cùng sự kiện; lưu log đã che PII. |
| 7 | **Dữ liệu để kiểm thử** | Seed: Seed 520 VIP active; Trigger: Topic `tip.published`: TipId=705, AuthorId=9999. |
| 8 | **Kết quả mong đợi** | Tạo đủ 520 bản ghi `Notifications` và phát SignalR/FCM. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationEventProcessor (ProcessRecipePublishedAsync/ProcessTipPublishedAsync/ProcessChefRecipeWebNotificationAsync/ProcessChefRecipeEmailNotificationAsync). Thiết kế test case chi tiết; chưa chạy thực tế. |

### 196. NOT-EVENT-0196 — Pub/Sub Công thức & Mẹo bếp — Topic `tip.published` kịch bản #1 (TipId=711) [NOT-EVENT-0196]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 196 |
| 2 | **ID/Mã kiểm thử** | NOT-EVENT-0196 |
| 3 | **Tên kiểm thử** | Pub/Sub Công thức & Mẹo bếp — Topic `tip.published` kịch bản #1 (TipId=711) [NOT-EVENT-0196] |
| 4 | **Mô tả kiểm thử** | Xác minh luồng phân phối thông báo xuất bản công thức/mẹo bếp qua Topic và Fanout Pub/Sub: Topic `tip.published` kịch bản #1 (TipId=711). |
| 5 | **Môi trường kiểm thử** | Môi trường Integration QA cô lập cho NotificationEventProcessor, RabbitMqNotificationWorker, EmailDispatcher và LegacyNotificationImporter; NotificationDbContext riêng, RabbitMQ broker/channel giả lập theo dõi ExchangeDeclare/QueueDeclare/BasicAck/BasicNack(requeue) và Dead-Letter Queue `jamesthew.notification.dead.queue`; spy cho NotificationsHub, ContestLiveHub, FCM và SMTP; không kết nối dịch vụ ngoài. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và cấu hình dữ liệu nền/stub: Seed 2 VIP active + 1 ADMIN. 2) Đóng gói payload sự kiện (IntegrationEventEnvelope v1 hoặc legacy JSON) và kích hoạt: Topic `tip.published` (Envelope): TipId=711, Title='Tip #1', AuthorId=9001. 3) Theo dõi luồng xử lý tại `NotificationEventProcessor` / `RabbitMqNotificationWorker` (hoặc Importer/EmailDispatcher). 4) Truy vấn lại SQL (`Notifications`, `NotificationRecipients`, `ImportMarkers`) và đối chiếu spy: Kiểm tra bảng `Notifications`, SignalR, FCM và số lượng email `SendChefRecipePublishedAsync`. 5) Xác nhận hành vi ACK/NACK/DLQ và tính lũy đẳng khi phát lại cùng sự kiện; lưu log đã che PII. |
| 7 | **Dữ liệu để kiểm thử** | Seed: Seed 2 VIP active + 1 ADMIN; Trigger: Topic `tip.published` (Envelope): TipId=711, Title='Tip #1', AuthorId=9001. |
| 8 | **Kết quả mong đợi** | Chỉ 2 VIP active nhận thông báo với `TargetUrl='/tips'` và `EventKey='tip.published:711:user:{id}'`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationEventProcessor (ProcessRecipePublishedAsync/ProcessTipPublishedAsync/ProcessChefRecipeWebNotificationAsync/ProcessChefRecipeEmailNotificationAsync). Thiết kế test case chi tiết; chưa chạy thực tế. |

### 197. NOT-EVENT-0197 — Pub/Sub Công thức & Mẹo bếp — Topic `tip.published` kịch bản #2 (TipId=712) [NOT-EVENT-0197]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 197 |
| 2 | **ID/Mã kiểm thử** | NOT-EVENT-0197 |
| 3 | **Tên kiểm thử** | Pub/Sub Công thức & Mẹo bếp — Topic `tip.published` kịch bản #2 (TipId=712) [NOT-EVENT-0197] |
| 4 | **Mô tả kiểm thử** | Xác minh luồng phân phối thông báo xuất bản công thức/mẹo bếp qua Topic và Fanout Pub/Sub: Topic `tip.published` kịch bản #2 (TipId=712). |
| 5 | **Môi trường kiểm thử** | Môi trường Integration QA cô lập cho NotificationEventProcessor, RabbitMqNotificationWorker, EmailDispatcher và LegacyNotificationImporter; NotificationDbContext riêng, RabbitMQ broker/channel giả lập theo dõi ExchangeDeclare/QueueDeclare/BasicAck/BasicNack(requeue) và Dead-Letter Queue `jamesthew.notification.dead.queue`; spy cho NotificationsHub, ContestLiveHub, FCM và SMTP; không kết nối dịch vụ ngoài. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và cấu hình dữ liệu nền/stub: Seed 2 VIP active + 1 ADMIN. 2) Đóng gói payload sự kiện (IntegrationEventEnvelope v1 hoặc legacy JSON) và kích hoạt: Topic `tip.published` (Direct): TipId=712, Title='Tip #2', AuthorId=9001. 3) Theo dõi luồng xử lý tại `NotificationEventProcessor` / `RabbitMqNotificationWorker` (hoặc Importer/EmailDispatcher). 4) Truy vấn lại SQL (`Notifications`, `NotificationRecipients`, `ImportMarkers`) và đối chiếu spy: Kiểm tra bảng `Notifications`, SignalR, FCM và số lượng email `SendChefRecipePublishedAsync`. 5) Xác nhận hành vi ACK/NACK/DLQ và tính lũy đẳng khi phát lại cùng sự kiện; lưu log đã che PII. |
| 7 | **Dữ liệu để kiểm thử** | Seed: Seed 2 VIP active + 1 ADMIN; Trigger: Topic `tip.published` (Direct): TipId=712, Title='Tip #2', AuthorId=9001. |
| 8 | **Kết quả mong đợi** | Chỉ 2 VIP active nhận thông báo với `TargetUrl='/tips'` và `EventKey='tip.published:712:user:{id}'`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationEventProcessor (ProcessRecipePublishedAsync/ProcessTipPublishedAsync/ProcessChefRecipeWebNotificationAsync/ProcessChefRecipeEmailNotificationAsync). Thiết kế test case chi tiết; chưa chạy thực tế. |

### 198. NOT-EVENT-0198 — Pub/Sub Công thức & Mẹo bếp — Topic `tip.published` kịch bản #3 (TipId=713) [NOT-EVENT-0198]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 198 |
| 2 | **ID/Mã kiểm thử** | NOT-EVENT-0198 |
| 3 | **Tên kiểm thử** | Pub/Sub Công thức & Mẹo bếp — Topic `tip.published` kịch bản #3 (TipId=713) [NOT-EVENT-0198] |
| 4 | **Mô tả kiểm thử** | Xác minh luồng phân phối thông báo xuất bản công thức/mẹo bếp qua Topic và Fanout Pub/Sub: Topic `tip.published` kịch bản #3 (TipId=713). |
| 5 | **Môi trường kiểm thử** | Môi trường Integration QA cô lập cho NotificationEventProcessor, RabbitMqNotificationWorker, EmailDispatcher và LegacyNotificationImporter; NotificationDbContext riêng, RabbitMQ broker/channel giả lập theo dõi ExchangeDeclare/QueueDeclare/BasicAck/BasicNack(requeue) và Dead-Letter Queue `jamesthew.notification.dead.queue`; spy cho NotificationsHub, ContestLiveHub, FCM và SMTP; không kết nối dịch vụ ngoài. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và cấu hình dữ liệu nền/stub: Seed 2 VIP active + 1 ADMIN. 2) Đóng gói payload sự kiện (IntegrationEventEnvelope v1 hoặc legacy JSON) và kích hoạt: Topic `tip.published` (Envelope): TipId=713, Title='Tip #3', AuthorId=9001. 3) Theo dõi luồng xử lý tại `NotificationEventProcessor` / `RabbitMqNotificationWorker` (hoặc Importer/EmailDispatcher). 4) Truy vấn lại SQL (`Notifications`, `NotificationRecipients`, `ImportMarkers`) và đối chiếu spy: Kiểm tra bảng `Notifications`, SignalR, FCM và số lượng email `SendChefRecipePublishedAsync`. 5) Xác nhận hành vi ACK/NACK/DLQ và tính lũy đẳng khi phát lại cùng sự kiện; lưu log đã che PII. |
| 7 | **Dữ liệu để kiểm thử** | Seed: Seed 2 VIP active + 1 ADMIN; Trigger: Topic `tip.published` (Envelope): TipId=713, Title='Tip #3', AuthorId=9001. |
| 8 | **Kết quả mong đợi** | Chỉ 2 VIP active nhận thông báo với `TargetUrl='/tips'` và `EventKey='tip.published:713:user:{id}'`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationEventProcessor (ProcessRecipePublishedAsync/ProcessTipPublishedAsync/ProcessChefRecipeWebNotificationAsync/ProcessChefRecipeEmailNotificationAsync). Thiết kế test case chi tiết; chưa chạy thực tế. |

### 199. NOT-EVENT-0199 — Pub/Sub Công thức & Mẹo bếp — Topic `tip.published` kịch bản #4 (TipId=714) [NOT-EVENT-0199]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 199 |
| 2 | **ID/Mã kiểm thử** | NOT-EVENT-0199 |
| 3 | **Tên kiểm thử** | Pub/Sub Công thức & Mẹo bếp — Topic `tip.published` kịch bản #4 (TipId=714) [NOT-EVENT-0199] |
| 4 | **Mô tả kiểm thử** | Xác minh luồng phân phối thông báo xuất bản công thức/mẹo bếp qua Topic và Fanout Pub/Sub: Topic `tip.published` kịch bản #4 (TipId=714). |
| 5 | **Môi trường kiểm thử** | Môi trường Integration QA cô lập cho NotificationEventProcessor, RabbitMqNotificationWorker, EmailDispatcher và LegacyNotificationImporter; NotificationDbContext riêng, RabbitMQ broker/channel giả lập theo dõi ExchangeDeclare/QueueDeclare/BasicAck/BasicNack(requeue) và Dead-Letter Queue `jamesthew.notification.dead.queue`; spy cho NotificationsHub, ContestLiveHub, FCM và SMTP; không kết nối dịch vụ ngoài. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và cấu hình dữ liệu nền/stub: Seed 2 VIP active + 1 ADMIN. 2) Đóng gói payload sự kiện (IntegrationEventEnvelope v1 hoặc legacy JSON) và kích hoạt: Topic `tip.published` (Direct): TipId=714, Title='Tip #4', AuthorId=9001. 3) Theo dõi luồng xử lý tại `NotificationEventProcessor` / `RabbitMqNotificationWorker` (hoặc Importer/EmailDispatcher). 4) Truy vấn lại SQL (`Notifications`, `NotificationRecipients`, `ImportMarkers`) và đối chiếu spy: Kiểm tra bảng `Notifications`, SignalR, FCM và số lượng email `SendChefRecipePublishedAsync`. 5) Xác nhận hành vi ACK/NACK/DLQ và tính lũy đẳng khi phát lại cùng sự kiện; lưu log đã che PII. |
| 7 | **Dữ liệu để kiểm thử** | Seed: Seed 2 VIP active + 1 ADMIN; Trigger: Topic `tip.published` (Direct): TipId=714, Title='Tip #4', AuthorId=9001. |
| 8 | **Kết quả mong đợi** | Chỉ 2 VIP active nhận thông báo với `TargetUrl='/tips'` và `EventKey='tip.published:714:user:{id}'`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationEventProcessor (ProcessRecipePublishedAsync/ProcessTipPublishedAsync/ProcessChefRecipeWebNotificationAsync/ProcessChefRecipeEmailNotificationAsync). Thiết kế test case chi tiết; chưa chạy thực tế. |

### 200. NOT-EVENT-0200 — Pub/Sub Công thức & Mẹo bếp — Topic `tip.published` kịch bản #5 (TipId=715) [NOT-EVENT-0200]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 200 |
| 2 | **ID/Mã kiểm thử** | NOT-EVENT-0200 |
| 3 | **Tên kiểm thử** | Pub/Sub Công thức & Mẹo bếp — Topic `tip.published` kịch bản #5 (TipId=715) [NOT-EVENT-0200] |
| 4 | **Mô tả kiểm thử** | Xác minh luồng phân phối thông báo xuất bản công thức/mẹo bếp qua Topic và Fanout Pub/Sub: Topic `tip.published` kịch bản #5 (TipId=715). |
| 5 | **Môi trường kiểm thử** | Môi trường Integration QA cô lập cho NotificationEventProcessor, RabbitMqNotificationWorker, EmailDispatcher và LegacyNotificationImporter; NotificationDbContext riêng, RabbitMQ broker/channel giả lập theo dõi ExchangeDeclare/QueueDeclare/BasicAck/BasicNack(requeue) và Dead-Letter Queue `jamesthew.notification.dead.queue`; spy cho NotificationsHub, ContestLiveHub, FCM và SMTP; không kết nối dịch vụ ngoài. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và cấu hình dữ liệu nền/stub: Seed 2 VIP active + 1 ADMIN. 2) Đóng gói payload sự kiện (IntegrationEventEnvelope v1 hoặc legacy JSON) và kích hoạt: Topic `tip.published` (Envelope): TipId=715, Title='Tip #5', AuthorId=9001. 3) Theo dõi luồng xử lý tại `NotificationEventProcessor` / `RabbitMqNotificationWorker` (hoặc Importer/EmailDispatcher). 4) Truy vấn lại SQL (`Notifications`, `NotificationRecipients`, `ImportMarkers`) và đối chiếu spy: Kiểm tra bảng `Notifications`, SignalR, FCM và số lượng email `SendChefRecipePublishedAsync`. 5) Xác nhận hành vi ACK/NACK/DLQ và tính lũy đẳng khi phát lại cùng sự kiện; lưu log đã che PII. |
| 7 | **Dữ liệu để kiểm thử** | Seed: Seed 2 VIP active + 1 ADMIN; Trigger: Topic `tip.published` (Envelope): TipId=715, Title='Tip #5', AuthorId=9001. |
| 8 | **Kết quả mong đợi** | Chỉ 2 VIP active nhận thông báo với `TargetUrl='/tips'` và `EventKey='tip.published:715:user:{id}'`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationEventProcessor (ProcessRecipePublishedAsync/ProcessTipPublishedAsync/ProcessChefRecipeWebNotificationAsync/ProcessChefRecipeEmailNotificationAsync). Thiết kế test case chi tiết; chưa chạy thực tế. |

### 201. NOT-EVENT-0201 — Pub/Sub Công thức & Mẹo bếp — Topic `tip.published` kịch bản #6 (TipId=716) [NOT-EVENT-0201]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 201 |
| 2 | **ID/Mã kiểm thử** | NOT-EVENT-0201 |
| 3 | **Tên kiểm thử** | Pub/Sub Công thức & Mẹo bếp — Topic `tip.published` kịch bản #6 (TipId=716) [NOT-EVENT-0201] |
| 4 | **Mô tả kiểm thử** | Xác minh luồng phân phối thông báo xuất bản công thức/mẹo bếp qua Topic và Fanout Pub/Sub: Topic `tip.published` kịch bản #6 (TipId=716). |
| 5 | **Môi trường kiểm thử** | Môi trường Integration QA cô lập cho NotificationEventProcessor, RabbitMqNotificationWorker, EmailDispatcher và LegacyNotificationImporter; NotificationDbContext riêng, RabbitMQ broker/channel giả lập theo dõi ExchangeDeclare/QueueDeclare/BasicAck/BasicNack(requeue) và Dead-Letter Queue `jamesthew.notification.dead.queue`; spy cho NotificationsHub, ContestLiveHub, FCM và SMTP; không kết nối dịch vụ ngoài. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và cấu hình dữ liệu nền/stub: Seed 2 VIP active + 1 ADMIN. 2) Đóng gói payload sự kiện (IntegrationEventEnvelope v1 hoặc legacy JSON) và kích hoạt: Topic `tip.published` (Direct): TipId=716, Title='Tip #6', AuthorId=9001. 3) Theo dõi luồng xử lý tại `NotificationEventProcessor` / `RabbitMqNotificationWorker` (hoặc Importer/EmailDispatcher). 4) Truy vấn lại SQL (`Notifications`, `NotificationRecipients`, `ImportMarkers`) và đối chiếu spy: Kiểm tra bảng `Notifications`, SignalR, FCM và số lượng email `SendChefRecipePublishedAsync`. 5) Xác nhận hành vi ACK/NACK/DLQ và tính lũy đẳng khi phát lại cùng sự kiện; lưu log đã che PII. |
| 7 | **Dữ liệu để kiểm thử** | Seed: Seed 2 VIP active + 1 ADMIN; Trigger: Topic `tip.published` (Direct): TipId=716, Title='Tip #6', AuthorId=9001. |
| 8 | **Kết quả mong đợi** | Chỉ 2 VIP active nhận thông báo với `TargetUrl='/tips'` và `EventKey='tip.published:716:user:{id}'`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationEventProcessor (ProcessRecipePublishedAsync/ProcessTipPublishedAsync/ProcessChefRecipeWebNotificationAsync/ProcessChefRecipeEmailNotificationAsync). Thiết kế test case chi tiết; chưa chạy thực tế. |

### 202. NOT-EVENT-0202 — Pub/Sub Công thức & Mẹo bếp — Topic `tip.published` kịch bản #7 (TipId=717) [NOT-EVENT-0202]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 202 |
| 2 | **ID/Mã kiểm thử** | NOT-EVENT-0202 |
| 3 | **Tên kiểm thử** | Pub/Sub Công thức & Mẹo bếp — Topic `tip.published` kịch bản #7 (TipId=717) [NOT-EVENT-0202] |
| 4 | **Mô tả kiểm thử** | Xác minh luồng phân phối thông báo xuất bản công thức/mẹo bếp qua Topic và Fanout Pub/Sub: Topic `tip.published` kịch bản #7 (TipId=717). |
| 5 | **Môi trường kiểm thử** | Môi trường Integration QA cô lập cho NotificationEventProcessor, RabbitMqNotificationWorker, EmailDispatcher và LegacyNotificationImporter; NotificationDbContext riêng, RabbitMQ broker/channel giả lập theo dõi ExchangeDeclare/QueueDeclare/BasicAck/BasicNack(requeue) và Dead-Letter Queue `jamesthew.notification.dead.queue`; spy cho NotificationsHub, ContestLiveHub, FCM và SMTP; không kết nối dịch vụ ngoài. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và cấu hình dữ liệu nền/stub: Seed 2 VIP active + 1 ADMIN. 2) Đóng gói payload sự kiện (IntegrationEventEnvelope v1 hoặc legacy JSON) và kích hoạt: Topic `tip.published` (Envelope): TipId=717, Title='Tip #7', AuthorId=9001. 3) Theo dõi luồng xử lý tại `NotificationEventProcessor` / `RabbitMqNotificationWorker` (hoặc Importer/EmailDispatcher). 4) Truy vấn lại SQL (`Notifications`, `NotificationRecipients`, `ImportMarkers`) và đối chiếu spy: Kiểm tra bảng `Notifications`, SignalR, FCM và số lượng email `SendChefRecipePublishedAsync`. 5) Xác nhận hành vi ACK/NACK/DLQ và tính lũy đẳng khi phát lại cùng sự kiện; lưu log đã che PII. |
| 7 | **Dữ liệu để kiểm thử** | Seed: Seed 2 VIP active + 1 ADMIN; Trigger: Topic `tip.published` (Envelope): TipId=717, Title='Tip #7', AuthorId=9001. |
| 8 | **Kết quả mong đợi** | Chỉ 2 VIP active nhận thông báo với `TargetUrl='/tips'` và `EventKey='tip.published:717:user:{id}'`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationEventProcessor (ProcessRecipePublishedAsync/ProcessTipPublishedAsync/ProcessChefRecipeWebNotificationAsync/ProcessChefRecipeEmailNotificationAsync). Thiết kế test case chi tiết; chưa chạy thực tế. |

### 203. NOT-EVENT-0203 — Pub/Sub Công thức & Mẹo bếp — Topic `tip.published` kịch bản #8 (TipId=718) [NOT-EVENT-0203]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 203 |
| 2 | **ID/Mã kiểm thử** | NOT-EVENT-0203 |
| 3 | **Tên kiểm thử** | Pub/Sub Công thức & Mẹo bếp — Topic `tip.published` kịch bản #8 (TipId=718) [NOT-EVENT-0203] |
| 4 | **Mô tả kiểm thử** | Xác minh luồng phân phối thông báo xuất bản công thức/mẹo bếp qua Topic và Fanout Pub/Sub: Topic `tip.published` kịch bản #8 (TipId=718). |
| 5 | **Môi trường kiểm thử** | Môi trường Integration QA cô lập cho NotificationEventProcessor, RabbitMqNotificationWorker, EmailDispatcher và LegacyNotificationImporter; NotificationDbContext riêng, RabbitMQ broker/channel giả lập theo dõi ExchangeDeclare/QueueDeclare/BasicAck/BasicNack(requeue) và Dead-Letter Queue `jamesthew.notification.dead.queue`; spy cho NotificationsHub, ContestLiveHub, FCM và SMTP; không kết nối dịch vụ ngoài. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và cấu hình dữ liệu nền/stub: Seed 2 VIP active + 1 ADMIN. 2) Đóng gói payload sự kiện (IntegrationEventEnvelope v1 hoặc legacy JSON) và kích hoạt: Topic `tip.published` (Direct): TipId=718, Title='Tip #8', AuthorId=9001. 3) Theo dõi luồng xử lý tại `NotificationEventProcessor` / `RabbitMqNotificationWorker` (hoặc Importer/EmailDispatcher). 4) Truy vấn lại SQL (`Notifications`, `NotificationRecipients`, `ImportMarkers`) và đối chiếu spy: Kiểm tra bảng `Notifications`, SignalR, FCM và số lượng email `SendChefRecipePublishedAsync`. 5) Xác nhận hành vi ACK/NACK/DLQ và tính lũy đẳng khi phát lại cùng sự kiện; lưu log đã che PII. |
| 7 | **Dữ liệu để kiểm thử** | Seed: Seed 2 VIP active + 1 ADMIN; Trigger: Topic `tip.published` (Direct): TipId=718, Title='Tip #8', AuthorId=9001. |
| 8 | **Kết quả mong đợi** | Chỉ 2 VIP active nhận thông báo với `TargetUrl='/tips'` và `EventKey='tip.published:718:user:{id}'`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationEventProcessor (ProcessRecipePublishedAsync/ProcessTipPublishedAsync/ProcessChefRecipeWebNotificationAsync/ProcessChefRecipeEmailNotificationAsync). Thiết kế test case chi tiết; chưa chạy thực tế. |

### 204. NOT-EVENT-0204 — Pub/Sub Công thức & Mẹo bếp — Topic `tip.published` kịch bản #9 (TipId=719) [NOT-EVENT-0204]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 204 |
| 2 | **ID/Mã kiểm thử** | NOT-EVENT-0204 |
| 3 | **Tên kiểm thử** | Pub/Sub Công thức & Mẹo bếp — Topic `tip.published` kịch bản #9 (TipId=719) [NOT-EVENT-0204] |
| 4 | **Mô tả kiểm thử** | Xác minh luồng phân phối thông báo xuất bản công thức/mẹo bếp qua Topic và Fanout Pub/Sub: Topic `tip.published` kịch bản #9 (TipId=719). |
| 5 | **Môi trường kiểm thử** | Môi trường Integration QA cô lập cho NotificationEventProcessor, RabbitMqNotificationWorker, EmailDispatcher và LegacyNotificationImporter; NotificationDbContext riêng, RabbitMQ broker/channel giả lập theo dõi ExchangeDeclare/QueueDeclare/BasicAck/BasicNack(requeue) và Dead-Letter Queue `jamesthew.notification.dead.queue`; spy cho NotificationsHub, ContestLiveHub, FCM và SMTP; không kết nối dịch vụ ngoài. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và cấu hình dữ liệu nền/stub: Seed 2 VIP active + 1 ADMIN. 2) Đóng gói payload sự kiện (IntegrationEventEnvelope v1 hoặc legacy JSON) và kích hoạt: Topic `tip.published` (Envelope): TipId=719, Title='Tip #9', AuthorId=9001. 3) Theo dõi luồng xử lý tại `NotificationEventProcessor` / `RabbitMqNotificationWorker` (hoặc Importer/EmailDispatcher). 4) Truy vấn lại SQL (`Notifications`, `NotificationRecipients`, `ImportMarkers`) và đối chiếu spy: Kiểm tra bảng `Notifications`, SignalR, FCM và số lượng email `SendChefRecipePublishedAsync`. 5) Xác nhận hành vi ACK/NACK/DLQ và tính lũy đẳng khi phát lại cùng sự kiện; lưu log đã che PII. |
| 7 | **Dữ liệu để kiểm thử** | Seed: Seed 2 VIP active + 1 ADMIN; Trigger: Topic `tip.published` (Envelope): TipId=719, Title='Tip #9', AuthorId=9001. |
| 8 | **Kết quả mong đợi** | Chỉ 2 VIP active nhận thông báo với `TargetUrl='/tips'` và `EventKey='tip.published:719:user:{id}'`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationEventProcessor (ProcessRecipePublishedAsync/ProcessTipPublishedAsync/ProcessChefRecipeWebNotificationAsync/ProcessChefRecipeEmailNotificationAsync). Thiết kế test case chi tiết; chưa chạy thực tế. |

### 205. NOT-EVENT-0205 — Pub/Sub Công thức & Mẹo bếp — Topic `tip.published` kịch bản #10 (TipId=720) [NOT-EVENT-0205]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 205 |
| 2 | **ID/Mã kiểm thử** | NOT-EVENT-0205 |
| 3 | **Tên kiểm thử** | Pub/Sub Công thức & Mẹo bếp — Topic `tip.published` kịch bản #10 (TipId=720) [NOT-EVENT-0205] |
| 4 | **Mô tả kiểm thử** | Xác minh luồng phân phối thông báo xuất bản công thức/mẹo bếp qua Topic và Fanout Pub/Sub: Topic `tip.published` kịch bản #10 (TipId=720). |
| 5 | **Môi trường kiểm thử** | Môi trường Integration QA cô lập cho NotificationEventProcessor, RabbitMqNotificationWorker, EmailDispatcher và LegacyNotificationImporter; NotificationDbContext riêng, RabbitMQ broker/channel giả lập theo dõi ExchangeDeclare/QueueDeclare/BasicAck/BasicNack(requeue) và Dead-Letter Queue `jamesthew.notification.dead.queue`; spy cho NotificationsHub, ContestLiveHub, FCM và SMTP; không kết nối dịch vụ ngoài. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và cấu hình dữ liệu nền/stub: Seed 2 VIP active + 1 ADMIN. 2) Đóng gói payload sự kiện (IntegrationEventEnvelope v1 hoặc legacy JSON) và kích hoạt: Topic `tip.published` (Direct): TipId=720, Title='Tip #10', AuthorId=9001. 3) Theo dõi luồng xử lý tại `NotificationEventProcessor` / `RabbitMqNotificationWorker` (hoặc Importer/EmailDispatcher). 4) Truy vấn lại SQL (`Notifications`, `NotificationRecipients`, `ImportMarkers`) và đối chiếu spy: Kiểm tra bảng `Notifications`, SignalR, FCM và số lượng email `SendChefRecipePublishedAsync`. 5) Xác nhận hành vi ACK/NACK/DLQ và tính lũy đẳng khi phát lại cùng sự kiện; lưu log đã che PII. |
| 7 | **Dữ liệu để kiểm thử** | Seed: Seed 2 VIP active + 1 ADMIN; Trigger: Topic `tip.published` (Direct): TipId=720, Title='Tip #10', AuthorId=9001. |
| 8 | **Kết quả mong đợi** | Chỉ 2 VIP active nhận thông báo với `TargetUrl='/tips'` và `EventKey='tip.published:720:user:{id}'`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationEventProcessor (ProcessRecipePublishedAsync/ProcessTipPublishedAsync/ProcessChefRecipeWebNotificationAsync/ProcessChefRecipeEmailNotificationAsync). Thiết kế test case chi tiết; chưa chạy thực tế. |

### 206. NOT-EVENT-0206 — Pub/Sub Công thức & Mẹo bếp — Fanout Web Queue (`VipWebNotifQueue`): công thức trả phí (`IsFree=false`) gắn nhãn `'VIP members-only'` [NOT-EVENT-0206]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 206 |
| 2 | **ID/Mã kiểm thử** | NOT-EVENT-0206 |
| 3 | **Tên kiểm thử** | Pub/Sub Công thức & Mẹo bếp — Fanout Web Queue (`VipWebNotifQueue`): công thức trả phí (`IsFree=false`) gắn nhãn `'VIP members-only'` [NOT-EVENT-0206] |
| 4 | **Mô tả kiểm thử** | Xác minh luồng phân phối thông báo xuất bản công thức/mẹo bếp qua Topic và Fanout Pub/Sub: Fanout Web Queue (`VipWebNotifQueue`): công thức trả phí (`IsFree=false`) gắn nhãn `'VIP members-only'`. |
| 5 | **Môi trường kiểm thử** | Môi trường Integration QA cô lập cho NotificationEventProcessor, RabbitMqNotificationWorker, EmailDispatcher và LegacyNotificationImporter; NotificationDbContext riêng, RabbitMQ broker/channel giả lập theo dõi ExchangeDeclare/QueueDeclare/BasicAck/BasicNack(requeue) và Dead-Letter Queue `jamesthew.notification.dead.queue`; spy cho NotificationsHub, ContestLiveHub, FCM và SMTP; không kết nối dịch vụ ngoài. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và cấu hình dữ liệu nền/stub: Seed User 2 (VIP active). 2) Đóng gói payload sự kiện (IntegrationEventEnvelope v1 hoặc legacy JSON) và kích hoạt: Fanout `ChefRecipePublishedEvent`: RecipeId=801, ChefName='Chef James', Title='Truffle Souffle', IsFree=false, ContentType='ARTICLE', CategoryName='French', AuthorId=9001. 3) Theo dõi luồng xử lý tại `NotificationEventProcessor` / `RabbitMqNotificationWorker` (hoặc Importer/EmailDispatcher). 4) Truy vấn lại SQL (`Notifications`, `NotificationRecipients`, `ImportMarkers`) và đối chiếu spy: Kiểm tra bảng `Notifications`, SignalR, FCM và số lượng email `SendChefRecipePublishedAsync`. 5) Xác nhận hành vi ACK/NACK/DLQ và tính lũy đẳng khi phát lại cùng sự kiện; lưu log đã che PII. |
| 7 | **Dữ liệu để kiểm thử** | Seed: Seed User 2 (VIP active); Trigger: Fanout `ChefRecipePublishedEvent`: RecipeId=801, ChefName='Chef James', Title='Truffle Souffle', IsFree=false, ContentType='ARTICLE', CategoryName='French', AuthorId=9001. |
| 8 | **Kết quả mong đợi** | Tạo thông báo `'Chef James published a new recipe: Truffle Souffle'`, message `'Explore this new VIP members-only article in French.'`, `TargetUrl='/recipes/801'`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationEventProcessor (ProcessRecipePublishedAsync/ProcessTipPublishedAsync/ProcessChefRecipeWebNotificationAsync/ProcessChefRecipeEmailNotificationAsync). Thiết kế test case chi tiết; chưa chạy thực tế. |

### 207. NOT-EVENT-0207 — Pub/Sub Công thức & Mẹo bếp — Fanout Web Queue (`VipWebNotifQueue`): công thức miễn phí (`IsFree=true`) gắn nhãn `'complimentary'` [NOT-EVENT-0207]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 207 |
| 2 | **ID/Mã kiểm thử** | NOT-EVENT-0207 |
| 3 | **Tên kiểm thử** | Pub/Sub Công thức & Mẹo bếp — Fanout Web Queue (`VipWebNotifQueue`): công thức miễn phí (`IsFree=true`) gắn nhãn `'complimentary'` [NOT-EVENT-0207] |
| 4 | **Mô tả kiểm thử** | Xác minh luồng phân phối thông báo xuất bản công thức/mẹo bếp qua Topic và Fanout Pub/Sub: Fanout Web Queue (`VipWebNotifQueue`): công thức miễn phí (`IsFree=true`) gắn nhãn `'complimentary'`. |
| 5 | **Môi trường kiểm thử** | Môi trường Integration QA cô lập cho NotificationEventProcessor, RabbitMqNotificationWorker, EmailDispatcher và LegacyNotificationImporter; NotificationDbContext riêng, RabbitMQ broker/channel giả lập theo dõi ExchangeDeclare/QueueDeclare/BasicAck/BasicNack(requeue) và Dead-Letter Queue `jamesthew.notification.dead.queue`; spy cho NotificationsHub, ContestLiveHub, FCM và SMTP; không kết nối dịch vụ ngoài. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và cấu hình dữ liệu nền/stub: Seed User 2 (VIP active). 2) Đóng gói payload sự kiện (IntegrationEventEnvelope v1 hoặc legacy JSON) và kích hoạt: Fanout `ChefRecipePublishedEvent`: RecipeId=802, IsFree=true, ContentType='VIDEO', CategoryName='Basics', AuthorId=9001. 3) Theo dõi luồng xử lý tại `NotificationEventProcessor` / `RabbitMqNotificationWorker` (hoặc Importer/EmailDispatcher). 4) Truy vấn lại SQL (`Notifications`, `NotificationRecipients`, `ImportMarkers`) và đối chiếu spy: Kiểm tra bảng `Notifications`, SignalR, FCM và số lượng email `SendChefRecipePublishedAsync`. 5) Xác nhận hành vi ACK/NACK/DLQ và tính lũy đẳng khi phát lại cùng sự kiện; lưu log đã che PII. |
| 7 | **Dữ liệu để kiểm thử** | Seed: Seed User 2 (VIP active); Trigger: Fanout `ChefRecipePublishedEvent`: RecipeId=802, IsFree=true, ContentType='VIDEO', CategoryName='Basics', AuthorId=9001. |
| 8 | **Kết quả mong đợi** | Message hiển thị `'Explore this new complimentary video in Basics.'` và vẫn chỉ gửi tự động cho hội viên VIP! |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationEventProcessor (ProcessRecipePublishedAsync/ProcessTipPublishedAsync/ProcessChefRecipeWebNotificationAsync/ProcessChefRecipeEmailNotificationAsync). Thiết kế test case chi tiết; chưa chạy thực tế. |

### 208. NOT-EVENT-0208 — Pub/Sub Công thức & Mẹo bếp — Fanout Web Queue: khử trùng chéo với Topic `recipe.published` nhờ dùng chung khóa `recipe.published:{RecipeId}:user:{userId}` [NOT-EVENT-0208]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 208 |
| 2 | **ID/Mã kiểm thử** | NOT-EVENT-0208 |
| 3 | **Tên kiểm thử** | Pub/Sub Công thức & Mẹo bếp — Fanout Web Queue: khử trùng chéo với Topic `recipe.published` nhờ dùng chung khóa `recipe.published:{RecipeId}:user:{userId}` [NOT-EVENT-0208] |
| 4 | **Mô tả kiểm thử** | Xác minh luồng phân phối thông báo xuất bản công thức/mẹo bếp qua Topic và Fanout Pub/Sub: Fanout Web Queue: khử trùng chéo với Topic `recipe.published` nhờ dùng chung khóa `recipe.published:{RecipeId}:user:{userId}`. |
| 5 | **Môi trường kiểm thử** | Môi trường Integration QA cô lập cho NotificationEventProcessor, RabbitMqNotificationWorker, EmailDispatcher và LegacyNotificationImporter; NotificationDbContext riêng, RabbitMQ broker/channel giả lập theo dõi ExchangeDeclare/QueueDeclare/BasicAck/BasicNack(requeue) và Dead-Letter Queue `jamesthew.notification.dead.queue`; spy cho NotificationsHub, ContestLiveHub, FCM và SMTP; không kết nối dịch vụ ngoài. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và cấu hình dữ liệu nền/stub: Seed User 2 (VIP active). 2) Đóng gói payload sự kiện (IntegrationEventEnvelope v1 hoặc legacy JSON) và kích hoạt: Cùng `RecipeId=803` đi vào cả `VipWebNotifQueue` lẫn `jamesthew.notification.queue` (`recipe.published`). 3) Theo dõi luồng xử lý tại `NotificationEventProcessor` / `RabbitMqNotificationWorker` (hoặc Importer/EmailDispatcher). 4) Truy vấn lại SQL (`Notifications`, `NotificationRecipients`, `ImportMarkers`) và đối chiếu spy: Kiểm tra bảng `Notifications`, SignalR, FCM và số lượng email `SendChefRecipePublishedAsync`. 5) Xác nhận hành vi ACK/NACK/DLQ và tính lũy đẳng khi phát lại cùng sự kiện; lưu log đã che PII. |
| 7 | **Dữ liệu để kiểm thử** | Seed: Seed User 2 (VIP active); Trigger: Cùng `RecipeId=803` đi vào cả `VipWebNotifQueue` lẫn `jamesthew.notification.queue` (`recipe.published`). |
| 8 | **Kết quả mong đợi** | Nhờ cả hai dùng chung `EventKey='recipe.published:803:user:2'`, User 2 chỉ nhận đúng 1 thông báo duy nhất trên Web/FCM, không bị nhân đôi! |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationEventProcessor (ProcessRecipePublishedAsync/ProcessTipPublishedAsync/ProcessChefRecipeWebNotificationAsync/ProcessChefRecipeEmailNotificationAsync). Thiết kế test case chi tiết; chưa chạy thực tế. |

### 209. NOT-EVENT-0209 — Pub/Sub Công thức & Mẹo bếp — Fanout Web Queue: loại trừ `AuthorId` nếu tác giả có mặt trong danh sách VIP [NOT-EVENT-0209]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 209 |
| 2 | **ID/Mã kiểm thử** | NOT-EVENT-0209 |
| 3 | **Tên kiểm thử** | Pub/Sub Công thức & Mẹo bếp — Fanout Web Queue: loại trừ `AuthorId` nếu tác giả có mặt trong danh sách VIP [NOT-EVENT-0209] |
| 4 | **Mô tả kiểm thử** | Xác minh luồng phân phối thông báo xuất bản công thức/mẹo bếp qua Topic và Fanout Pub/Sub: Fanout Web Queue: loại trừ `AuthorId` nếu tác giả có mặt trong danh sách VIP. |
| 5 | **Môi trường kiểm thử** | Môi trường Integration QA cô lập cho NotificationEventProcessor, RabbitMqNotificationWorker, EmailDispatcher và LegacyNotificationImporter; NotificationDbContext riêng, RabbitMQ broker/channel giả lập theo dõi ExchangeDeclare/QueueDeclare/BasicAck/BasicNack(requeue) và Dead-Letter Queue `jamesthew.notification.dead.queue`; spy cho NotificationsHub, ContestLiveHub, FCM và SMTP; không kết nối dịch vụ ngoài. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và cấu hình dữ liệu nền/stub: Seed User 1 (VIP, AuthorId=1) và User 2 (VIP). 2) Đóng gói payload sự kiện (IntegrationEventEnvelope v1 hoặc legacy JSON) và kích hoạt: Fanout `ChefRecipePublishedEvent`: RecipeId=804, AuthorId=1. 3) Theo dõi luồng xử lý tại `NotificationEventProcessor` / `RabbitMqNotificationWorker` (hoặc Importer/EmailDispatcher). 4) Truy vấn lại SQL (`Notifications`, `NotificationRecipients`, `ImportMarkers`) và đối chiếu spy: Kiểm tra bảng `Notifications`, SignalR, FCM và số lượng email `SendChefRecipePublishedAsync`. 5) Xác nhận hành vi ACK/NACK/DLQ và tính lũy đẳng khi phát lại cùng sự kiện; lưu log đã che PII. |
| 7 | **Dữ liệu để kiểm thử** | Seed: Seed User 1 (VIP, AuthorId=1) và User 2 (VIP); Trigger: Fanout `ChefRecipePublishedEvent`: RecipeId=804, AuthorId=1. |
| 8 | **Kết quả mong đợi** | Chỉ User 2 nhận thông báo. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationEventProcessor (ProcessRecipePublishedAsync/ProcessTipPublishedAsync/ProcessChefRecipeWebNotificationAsync/ProcessChefRecipeEmailNotificationAsync). Thiết kế test case chi tiết; chưa chạy thực tế. |

### 210. NOT-EVENT-0210 — Pub/Sub Công thức & Mẹo bếp — Fanout Web Queue: không gửi cho tài khoản FREE hoặc Member hết hạn [NOT-EVENT-0210]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 210 |
| 2 | **ID/Mã kiểm thử** | NOT-EVENT-0210 |
| 3 | **Tên kiểm thử** | Pub/Sub Công thức & Mẹo bếp — Fanout Web Queue: không gửi cho tài khoản FREE hoặc Member hết hạn [NOT-EVENT-0210] |
| 4 | **Mô tả kiểm thử** | Xác minh luồng phân phối thông báo xuất bản công thức/mẹo bếp qua Topic và Fanout Pub/Sub: Fanout Web Queue: không gửi cho tài khoản FREE hoặc Member hết hạn. |
| 5 | **Môi trường kiểm thử** | Môi trường Integration QA cô lập cho NotificationEventProcessor, RabbitMqNotificationWorker, EmailDispatcher và LegacyNotificationImporter; NotificationDbContext riêng, RabbitMQ broker/channel giả lập theo dõi ExchangeDeclare/QueueDeclare/BasicAck/BasicNack(requeue) và Dead-Letter Queue `jamesthew.notification.dead.queue`; spy cho NotificationsHub, ContestLiveHub, FCM và SMTP; không kết nối dịch vụ ngoài. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và cấu hình dữ liệu nền/stub: Seed 1 FREE + 1 Expired Member. 2) Đóng gói payload sự kiện (IntegrationEventEnvelope v1 hoặc legacy JSON) và kích hoạt: Fanout `ChefRecipePublishedEvent`: RecipeId=805, IsFree=true. 3) Theo dõi luồng xử lý tại `NotificationEventProcessor` / `RabbitMqNotificationWorker` (hoặc Importer/EmailDispatcher). 4) Truy vấn lại SQL (`Notifications`, `NotificationRecipients`, `ImportMarkers`) và đối chiếu spy: Kiểm tra bảng `Notifications`, SignalR, FCM và số lượng email `SendChefRecipePublishedAsync`. 5) Xác nhận hành vi ACK/NACK/DLQ và tính lũy đẳng khi phát lại cùng sự kiện; lưu log đã che PII. |
| 7 | **Dữ liệu để kiểm thử** | Seed: Seed 1 FREE + 1 Expired Member; Trigger: Fanout `ChefRecipePublishedEvent`: RecipeId=805, IsFree=true. |
| 8 | **Kết quả mong đợi** | 0 thông báo được tạo ngay cả khi `IsFree=true` (quyền lợi nhận cảnh báo tức thì chỉ dành cho VIP). |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationEventProcessor (ProcessRecipePublishedAsync/ProcessTipPublishedAsync/ProcessChefRecipeWebNotificationAsync/ProcessChefRecipeEmailNotificationAsync). Thiết kế test case chi tiết; chưa chạy thực tế. |

### 211. NOT-EVENT-0211 — Pub/Sub Công thức & Mẹo bếp — Fanout Web Subscriber 1 kịch bản #1 (RecipeId=811, IsFree=False) [NOT-EVENT-0211]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 211 |
| 2 | **ID/Mã kiểm thử** | NOT-EVENT-0211 |
| 3 | **Tên kiểm thử** | Pub/Sub Công thức & Mẹo bếp — Fanout Web Subscriber 1 kịch bản #1 (RecipeId=811, IsFree=False) [NOT-EVENT-0211] |
| 4 | **Mô tả kiểm thử** | Xác minh luồng phân phối thông báo xuất bản công thức/mẹo bếp qua Topic và Fanout Pub/Sub: Fanout Web Subscriber 1 kịch bản #1 (RecipeId=811, IsFree=False). |
| 5 | **Môi trường kiểm thử** | Môi trường Integration QA cô lập cho NotificationEventProcessor, RabbitMqNotificationWorker, EmailDispatcher và LegacyNotificationImporter; NotificationDbContext riêng, RabbitMQ broker/channel giả lập theo dõi ExchangeDeclare/QueueDeclare/BasicAck/BasicNack(requeue) và Dead-Letter Queue `jamesthew.notification.dead.queue`; spy cho NotificationsHub, ContestLiveHub, FCM và SMTP; không kết nối dịch vụ ngoài. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và cấu hình dữ liệu nền/stub: Seed 2 VIP active (có FCM token) + 1 FREE. 2) Đóng gói payload sự kiện (IntegrationEventEnvelope v1 hoặc legacy JSON) và kích hoạt: Queue `VipWebNotifQueue`: RecipeId=811, ChefName='Chef James', IsFree=false, ContentType='ARTICLE', AuthorId=9001. 3) Theo dõi luồng xử lý tại `NotificationEventProcessor` / `RabbitMqNotificationWorker` (hoặc Importer/EmailDispatcher). 4) Truy vấn lại SQL (`Notifications`, `NotificationRecipients`, `ImportMarkers`) và đối chiếu spy: Kiểm tra bảng `Notifications`, SignalR, FCM và số lượng email `SendChefRecipePublishedAsync`. 5) Xác nhận hành vi ACK/NACK/DLQ và tính lũy đẳng khi phát lại cùng sự kiện; lưu log đã che PII. |
| 7 | **Dữ liệu để kiểm thử** | Seed: Seed 2 VIP active (có FCM token) + 1 FREE; Trigger: Queue `VipWebNotifQueue`: RecipeId=811, ChefName='Chef James', IsFree=false, ContentType='ARTICLE', AuthorId=9001. |
| 8 | **Kết quả mong đợi** | 2 VIP nhận in-app + SignalR + FCM với `EventKey='recipe.published:811:user:{id}'`; FREE nhận 0. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationEventProcessor (ProcessRecipePublishedAsync/ProcessTipPublishedAsync/ProcessChefRecipeWebNotificationAsync/ProcessChefRecipeEmailNotificationAsync). Thiết kế test case chi tiết; chưa chạy thực tế. |

### 212. NOT-EVENT-0212 — Pub/Sub Công thức & Mẹo bếp — Fanout Web Subscriber 1 kịch bản #2 (RecipeId=812, IsFree=True) [NOT-EVENT-0212]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 212 |
| 2 | **ID/Mã kiểm thử** | NOT-EVENT-0212 |
| 3 | **Tên kiểm thử** | Pub/Sub Công thức & Mẹo bếp — Fanout Web Subscriber 1 kịch bản #2 (RecipeId=812, IsFree=True) [NOT-EVENT-0212] |
| 4 | **Mô tả kiểm thử** | Xác minh luồng phân phối thông báo xuất bản công thức/mẹo bếp qua Topic và Fanout Pub/Sub: Fanout Web Subscriber 1 kịch bản #2 (RecipeId=812, IsFree=True). |
| 5 | **Môi trường kiểm thử** | Môi trường Integration QA cô lập cho NotificationEventProcessor, RabbitMqNotificationWorker, EmailDispatcher và LegacyNotificationImporter; NotificationDbContext riêng, RabbitMQ broker/channel giả lập theo dõi ExchangeDeclare/QueueDeclare/BasicAck/BasicNack(requeue) và Dead-Letter Queue `jamesthew.notification.dead.queue`; spy cho NotificationsHub, ContestLiveHub, FCM và SMTP; không kết nối dịch vụ ngoài. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và cấu hình dữ liệu nền/stub: Seed 2 VIP active (có FCM token) + 1 FREE. 2) Đóng gói payload sự kiện (IntegrationEventEnvelope v1 hoặc legacy JSON) và kích hoạt: Queue `VipWebNotifQueue`: RecipeId=812, ChefName='Chef James', IsFree=true, ContentType='ARTICLE', AuthorId=9001. 3) Theo dõi luồng xử lý tại `NotificationEventProcessor` / `RabbitMqNotificationWorker` (hoặc Importer/EmailDispatcher). 4) Truy vấn lại SQL (`Notifications`, `NotificationRecipients`, `ImportMarkers`) và đối chiếu spy: Kiểm tra bảng `Notifications`, SignalR, FCM và số lượng email `SendChefRecipePublishedAsync`. 5) Xác nhận hành vi ACK/NACK/DLQ và tính lũy đẳng khi phát lại cùng sự kiện; lưu log đã che PII. |
| 7 | **Dữ liệu để kiểm thử** | Seed: Seed 2 VIP active (có FCM token) + 1 FREE; Trigger: Queue `VipWebNotifQueue`: RecipeId=812, ChefName='Chef James', IsFree=true, ContentType='ARTICLE', AuthorId=9001. |
| 8 | **Kết quả mong đợi** | 2 VIP nhận in-app + SignalR + FCM với `EventKey='recipe.published:812:user:{id}'`; FREE nhận 0. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationEventProcessor (ProcessRecipePublishedAsync/ProcessTipPublishedAsync/ProcessChefRecipeWebNotificationAsync/ProcessChefRecipeEmailNotificationAsync). Thiết kế test case chi tiết; chưa chạy thực tế. |

### 213. NOT-EVENT-0213 — Pub/Sub Công thức & Mẹo bếp — Fanout Web Subscriber 1 kịch bản #3 (RecipeId=813, IsFree=False) [NOT-EVENT-0213]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 213 |
| 2 | **ID/Mã kiểm thử** | NOT-EVENT-0213 |
| 3 | **Tên kiểm thử** | Pub/Sub Công thức & Mẹo bếp — Fanout Web Subscriber 1 kịch bản #3 (RecipeId=813, IsFree=False) [NOT-EVENT-0213] |
| 4 | **Mô tả kiểm thử** | Xác minh luồng phân phối thông báo xuất bản công thức/mẹo bếp qua Topic và Fanout Pub/Sub: Fanout Web Subscriber 1 kịch bản #3 (RecipeId=813, IsFree=False). |
| 5 | **Môi trường kiểm thử** | Môi trường Integration QA cô lập cho NotificationEventProcessor, RabbitMqNotificationWorker, EmailDispatcher và LegacyNotificationImporter; NotificationDbContext riêng, RabbitMQ broker/channel giả lập theo dõi ExchangeDeclare/QueueDeclare/BasicAck/BasicNack(requeue) và Dead-Letter Queue `jamesthew.notification.dead.queue`; spy cho NotificationsHub, ContestLiveHub, FCM và SMTP; không kết nối dịch vụ ngoài. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và cấu hình dữ liệu nền/stub: Seed 2 VIP active (có FCM token) + 1 FREE. 2) Đóng gói payload sự kiện (IntegrationEventEnvelope v1 hoặc legacy JSON) và kích hoạt: Queue `VipWebNotifQueue`: RecipeId=813, ChefName='Chef James', IsFree=false, ContentType='ARTICLE', AuthorId=9001. 3) Theo dõi luồng xử lý tại `NotificationEventProcessor` / `RabbitMqNotificationWorker` (hoặc Importer/EmailDispatcher). 4) Truy vấn lại SQL (`Notifications`, `NotificationRecipients`, `ImportMarkers`) và đối chiếu spy: Kiểm tra bảng `Notifications`, SignalR, FCM và số lượng email `SendChefRecipePublishedAsync`. 5) Xác nhận hành vi ACK/NACK/DLQ và tính lũy đẳng khi phát lại cùng sự kiện; lưu log đã che PII. |
| 7 | **Dữ liệu để kiểm thử** | Seed: Seed 2 VIP active (có FCM token) + 1 FREE; Trigger: Queue `VipWebNotifQueue`: RecipeId=813, ChefName='Chef James', IsFree=false, ContentType='ARTICLE', AuthorId=9001. |
| 8 | **Kết quả mong đợi** | 2 VIP nhận in-app + SignalR + FCM với `EventKey='recipe.published:813:user:{id}'`; FREE nhận 0. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationEventProcessor (ProcessRecipePublishedAsync/ProcessTipPublishedAsync/ProcessChefRecipeWebNotificationAsync/ProcessChefRecipeEmailNotificationAsync). Thiết kế test case chi tiết; chưa chạy thực tế. |

### 214. NOT-EVENT-0214 — Pub/Sub Công thức & Mẹo bếp — Fanout Web Subscriber 1 kịch bản #4 (RecipeId=814, IsFree=True) [NOT-EVENT-0214]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 214 |
| 2 | **ID/Mã kiểm thử** | NOT-EVENT-0214 |
| 3 | **Tên kiểm thử** | Pub/Sub Công thức & Mẹo bếp — Fanout Web Subscriber 1 kịch bản #4 (RecipeId=814, IsFree=True) [NOT-EVENT-0214] |
| 4 | **Mô tả kiểm thử** | Xác minh luồng phân phối thông báo xuất bản công thức/mẹo bếp qua Topic và Fanout Pub/Sub: Fanout Web Subscriber 1 kịch bản #4 (RecipeId=814, IsFree=True). |
| 5 | **Môi trường kiểm thử** | Môi trường Integration QA cô lập cho NotificationEventProcessor, RabbitMqNotificationWorker, EmailDispatcher và LegacyNotificationImporter; NotificationDbContext riêng, RabbitMQ broker/channel giả lập theo dõi ExchangeDeclare/QueueDeclare/BasicAck/BasicNack(requeue) và Dead-Letter Queue `jamesthew.notification.dead.queue`; spy cho NotificationsHub, ContestLiveHub, FCM và SMTP; không kết nối dịch vụ ngoài. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và cấu hình dữ liệu nền/stub: Seed 2 VIP active (có FCM token) + 1 FREE. 2) Đóng gói payload sự kiện (IntegrationEventEnvelope v1 hoặc legacy JSON) và kích hoạt: Queue `VipWebNotifQueue`: RecipeId=814, ChefName='Chef James', IsFree=true, ContentType='ARTICLE', AuthorId=9001. 3) Theo dõi luồng xử lý tại `NotificationEventProcessor` / `RabbitMqNotificationWorker` (hoặc Importer/EmailDispatcher). 4) Truy vấn lại SQL (`Notifications`, `NotificationRecipients`, `ImportMarkers`) và đối chiếu spy: Kiểm tra bảng `Notifications`, SignalR, FCM và số lượng email `SendChefRecipePublishedAsync`. 5) Xác nhận hành vi ACK/NACK/DLQ và tính lũy đẳng khi phát lại cùng sự kiện; lưu log đã che PII. |
| 7 | **Dữ liệu để kiểm thử** | Seed: Seed 2 VIP active (có FCM token) + 1 FREE; Trigger: Queue `VipWebNotifQueue`: RecipeId=814, ChefName='Chef James', IsFree=true, ContentType='ARTICLE', AuthorId=9001. |
| 8 | **Kết quả mong đợi** | 2 VIP nhận in-app + SignalR + FCM với `EventKey='recipe.published:814:user:{id}'`; FREE nhận 0. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationEventProcessor (ProcessRecipePublishedAsync/ProcessTipPublishedAsync/ProcessChefRecipeWebNotificationAsync/ProcessChefRecipeEmailNotificationAsync). Thiết kế test case chi tiết; chưa chạy thực tế. |

### 215. NOT-EVENT-0215 — Pub/Sub Công thức & Mẹo bếp — Fanout Web Subscriber 1 kịch bản #5 (RecipeId=815, IsFree=False) [NOT-EVENT-0215]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 215 |
| 2 | **ID/Mã kiểm thử** | NOT-EVENT-0215 |
| 3 | **Tên kiểm thử** | Pub/Sub Công thức & Mẹo bếp — Fanout Web Subscriber 1 kịch bản #5 (RecipeId=815, IsFree=False) [NOT-EVENT-0215] |
| 4 | **Mô tả kiểm thử** | Xác minh luồng phân phối thông báo xuất bản công thức/mẹo bếp qua Topic và Fanout Pub/Sub: Fanout Web Subscriber 1 kịch bản #5 (RecipeId=815, IsFree=False). |
| 5 | **Môi trường kiểm thử** | Môi trường Integration QA cô lập cho NotificationEventProcessor, RabbitMqNotificationWorker, EmailDispatcher và LegacyNotificationImporter; NotificationDbContext riêng, RabbitMQ broker/channel giả lập theo dõi ExchangeDeclare/QueueDeclare/BasicAck/BasicNack(requeue) và Dead-Letter Queue `jamesthew.notification.dead.queue`; spy cho NotificationsHub, ContestLiveHub, FCM và SMTP; không kết nối dịch vụ ngoài. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và cấu hình dữ liệu nền/stub: Seed 2 VIP active (có FCM token) + 1 FREE. 2) Đóng gói payload sự kiện (IntegrationEventEnvelope v1 hoặc legacy JSON) và kích hoạt: Queue `VipWebNotifQueue`: RecipeId=815, ChefName='Chef James', IsFree=false, ContentType='ARTICLE', AuthorId=9001. 3) Theo dõi luồng xử lý tại `NotificationEventProcessor` / `RabbitMqNotificationWorker` (hoặc Importer/EmailDispatcher). 4) Truy vấn lại SQL (`Notifications`, `NotificationRecipients`, `ImportMarkers`) và đối chiếu spy: Kiểm tra bảng `Notifications`, SignalR, FCM và số lượng email `SendChefRecipePublishedAsync`. 5) Xác nhận hành vi ACK/NACK/DLQ và tính lũy đẳng khi phát lại cùng sự kiện; lưu log đã che PII. |
| 7 | **Dữ liệu để kiểm thử** | Seed: Seed 2 VIP active (có FCM token) + 1 FREE; Trigger: Queue `VipWebNotifQueue`: RecipeId=815, ChefName='Chef James', IsFree=false, ContentType='ARTICLE', AuthorId=9001. |
| 8 | **Kết quả mong đợi** | 2 VIP nhận in-app + SignalR + FCM với `EventKey='recipe.published:815:user:{id}'`; FREE nhận 0. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationEventProcessor (ProcessRecipePublishedAsync/ProcessTipPublishedAsync/ProcessChefRecipeWebNotificationAsync/ProcessChefRecipeEmailNotificationAsync). Thiết kế test case chi tiết; chưa chạy thực tế. |

### 216. NOT-EVENT-0216 — Pub/Sub Công thức & Mẹo bếp — Fanout Web Subscriber 1 kịch bản #6 (RecipeId=816, IsFree=True) [NOT-EVENT-0216]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 216 |
| 2 | **ID/Mã kiểm thử** | NOT-EVENT-0216 |
| 3 | **Tên kiểm thử** | Pub/Sub Công thức & Mẹo bếp — Fanout Web Subscriber 1 kịch bản #6 (RecipeId=816, IsFree=True) [NOT-EVENT-0216] |
| 4 | **Mô tả kiểm thử** | Xác minh luồng phân phối thông báo xuất bản công thức/mẹo bếp qua Topic và Fanout Pub/Sub: Fanout Web Subscriber 1 kịch bản #6 (RecipeId=816, IsFree=True). |
| 5 | **Môi trường kiểm thử** | Môi trường Integration QA cô lập cho NotificationEventProcessor, RabbitMqNotificationWorker, EmailDispatcher và LegacyNotificationImporter; NotificationDbContext riêng, RabbitMQ broker/channel giả lập theo dõi ExchangeDeclare/QueueDeclare/BasicAck/BasicNack(requeue) và Dead-Letter Queue `jamesthew.notification.dead.queue`; spy cho NotificationsHub, ContestLiveHub, FCM và SMTP; không kết nối dịch vụ ngoài. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và cấu hình dữ liệu nền/stub: Seed 2 VIP active (có FCM token) + 1 FREE. 2) Đóng gói payload sự kiện (IntegrationEventEnvelope v1 hoặc legacy JSON) và kích hoạt: Queue `VipWebNotifQueue`: RecipeId=816, ChefName='Chef James', IsFree=true, ContentType='ARTICLE', AuthorId=9001. 3) Theo dõi luồng xử lý tại `NotificationEventProcessor` / `RabbitMqNotificationWorker` (hoặc Importer/EmailDispatcher). 4) Truy vấn lại SQL (`Notifications`, `NotificationRecipients`, `ImportMarkers`) và đối chiếu spy: Kiểm tra bảng `Notifications`, SignalR, FCM và số lượng email `SendChefRecipePublishedAsync`. 5) Xác nhận hành vi ACK/NACK/DLQ và tính lũy đẳng khi phát lại cùng sự kiện; lưu log đã che PII. |
| 7 | **Dữ liệu để kiểm thử** | Seed: Seed 2 VIP active (có FCM token) + 1 FREE; Trigger: Queue `VipWebNotifQueue`: RecipeId=816, ChefName='Chef James', IsFree=true, ContentType='ARTICLE', AuthorId=9001. |
| 8 | **Kết quả mong đợi** | 2 VIP nhận in-app + SignalR + FCM với `EventKey='recipe.published:816:user:{id}'`; FREE nhận 0. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationEventProcessor (ProcessRecipePublishedAsync/ProcessTipPublishedAsync/ProcessChefRecipeWebNotificationAsync/ProcessChefRecipeEmailNotificationAsync). Thiết kế test case chi tiết; chưa chạy thực tế. |

### 217. NOT-EVENT-0217 — Pub/Sub Công thức & Mẹo bếp — Fanout Web Subscriber 1 kịch bản #7 (RecipeId=817, IsFree=False) [NOT-EVENT-0217]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 217 |
| 2 | **ID/Mã kiểm thử** | NOT-EVENT-0217 |
| 3 | **Tên kiểm thử** | Pub/Sub Công thức & Mẹo bếp — Fanout Web Subscriber 1 kịch bản #7 (RecipeId=817, IsFree=False) [NOT-EVENT-0217] |
| 4 | **Mô tả kiểm thử** | Xác minh luồng phân phối thông báo xuất bản công thức/mẹo bếp qua Topic và Fanout Pub/Sub: Fanout Web Subscriber 1 kịch bản #7 (RecipeId=817, IsFree=False). |
| 5 | **Môi trường kiểm thử** | Môi trường Integration QA cô lập cho NotificationEventProcessor, RabbitMqNotificationWorker, EmailDispatcher và LegacyNotificationImporter; NotificationDbContext riêng, RabbitMQ broker/channel giả lập theo dõi ExchangeDeclare/QueueDeclare/BasicAck/BasicNack(requeue) và Dead-Letter Queue `jamesthew.notification.dead.queue`; spy cho NotificationsHub, ContestLiveHub, FCM và SMTP; không kết nối dịch vụ ngoài. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và cấu hình dữ liệu nền/stub: Seed 2 VIP active (có FCM token) + 1 FREE. 2) Đóng gói payload sự kiện (IntegrationEventEnvelope v1 hoặc legacy JSON) và kích hoạt: Queue `VipWebNotifQueue`: RecipeId=817, ChefName='Chef James', IsFree=false, ContentType='ARTICLE', AuthorId=9001. 3) Theo dõi luồng xử lý tại `NotificationEventProcessor` / `RabbitMqNotificationWorker` (hoặc Importer/EmailDispatcher). 4) Truy vấn lại SQL (`Notifications`, `NotificationRecipients`, `ImportMarkers`) và đối chiếu spy: Kiểm tra bảng `Notifications`, SignalR, FCM và số lượng email `SendChefRecipePublishedAsync`. 5) Xác nhận hành vi ACK/NACK/DLQ và tính lũy đẳng khi phát lại cùng sự kiện; lưu log đã che PII. |
| 7 | **Dữ liệu để kiểm thử** | Seed: Seed 2 VIP active (có FCM token) + 1 FREE; Trigger: Queue `VipWebNotifQueue`: RecipeId=817, ChefName='Chef James', IsFree=false, ContentType='ARTICLE', AuthorId=9001. |
| 8 | **Kết quả mong đợi** | 2 VIP nhận in-app + SignalR + FCM với `EventKey='recipe.published:817:user:{id}'`; FREE nhận 0. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationEventProcessor (ProcessRecipePublishedAsync/ProcessTipPublishedAsync/ProcessChefRecipeWebNotificationAsync/ProcessChefRecipeEmailNotificationAsync). Thiết kế test case chi tiết; chưa chạy thực tế. |

### 218. NOT-EVENT-0218 — Pub/Sub Công thức & Mẹo bếp — Fanout Web Subscriber 1 kịch bản #8 (RecipeId=818, IsFree=True) [NOT-EVENT-0218]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 218 |
| 2 | **ID/Mã kiểm thử** | NOT-EVENT-0218 |
| 3 | **Tên kiểm thử** | Pub/Sub Công thức & Mẹo bếp — Fanout Web Subscriber 1 kịch bản #8 (RecipeId=818, IsFree=True) [NOT-EVENT-0218] |
| 4 | **Mô tả kiểm thử** | Xác minh luồng phân phối thông báo xuất bản công thức/mẹo bếp qua Topic và Fanout Pub/Sub: Fanout Web Subscriber 1 kịch bản #8 (RecipeId=818, IsFree=True). |
| 5 | **Môi trường kiểm thử** | Môi trường Integration QA cô lập cho NotificationEventProcessor, RabbitMqNotificationWorker, EmailDispatcher và LegacyNotificationImporter; NotificationDbContext riêng, RabbitMQ broker/channel giả lập theo dõi ExchangeDeclare/QueueDeclare/BasicAck/BasicNack(requeue) và Dead-Letter Queue `jamesthew.notification.dead.queue`; spy cho NotificationsHub, ContestLiveHub, FCM và SMTP; không kết nối dịch vụ ngoài. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và cấu hình dữ liệu nền/stub: Seed 2 VIP active (có FCM token) + 1 FREE. 2) Đóng gói payload sự kiện (IntegrationEventEnvelope v1 hoặc legacy JSON) và kích hoạt: Queue `VipWebNotifQueue`: RecipeId=818, ChefName='Chef James', IsFree=true, ContentType='ARTICLE', AuthorId=9001. 3) Theo dõi luồng xử lý tại `NotificationEventProcessor` / `RabbitMqNotificationWorker` (hoặc Importer/EmailDispatcher). 4) Truy vấn lại SQL (`Notifications`, `NotificationRecipients`, `ImportMarkers`) và đối chiếu spy: Kiểm tra bảng `Notifications`, SignalR, FCM và số lượng email `SendChefRecipePublishedAsync`. 5) Xác nhận hành vi ACK/NACK/DLQ và tính lũy đẳng khi phát lại cùng sự kiện; lưu log đã che PII. |
| 7 | **Dữ liệu để kiểm thử** | Seed: Seed 2 VIP active (có FCM token) + 1 FREE; Trigger: Queue `VipWebNotifQueue`: RecipeId=818, ChefName='Chef James', IsFree=true, ContentType='ARTICLE', AuthorId=9001. |
| 8 | **Kết quả mong đợi** | 2 VIP nhận in-app + SignalR + FCM với `EventKey='recipe.published:818:user:{id}'`; FREE nhận 0. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationEventProcessor (ProcessRecipePublishedAsync/ProcessTipPublishedAsync/ProcessChefRecipeWebNotificationAsync/ProcessChefRecipeEmailNotificationAsync). Thiết kế test case chi tiết; chưa chạy thực tế. |

### 219. NOT-EVENT-0219 — Pub/Sub Công thức & Mẹo bếp — Fanout Web Subscriber 1 kịch bản #9 (RecipeId=819, IsFree=False) [NOT-EVENT-0219]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 219 |
| 2 | **ID/Mã kiểm thử** | NOT-EVENT-0219 |
| 3 | **Tên kiểm thử** | Pub/Sub Công thức & Mẹo bếp — Fanout Web Subscriber 1 kịch bản #9 (RecipeId=819, IsFree=False) [NOT-EVENT-0219] |
| 4 | **Mô tả kiểm thử** | Xác minh luồng phân phối thông báo xuất bản công thức/mẹo bếp qua Topic và Fanout Pub/Sub: Fanout Web Subscriber 1 kịch bản #9 (RecipeId=819, IsFree=False). |
| 5 | **Môi trường kiểm thử** | Môi trường Integration QA cô lập cho NotificationEventProcessor, RabbitMqNotificationWorker, EmailDispatcher và LegacyNotificationImporter; NotificationDbContext riêng, RabbitMQ broker/channel giả lập theo dõi ExchangeDeclare/QueueDeclare/BasicAck/BasicNack(requeue) và Dead-Letter Queue `jamesthew.notification.dead.queue`; spy cho NotificationsHub, ContestLiveHub, FCM và SMTP; không kết nối dịch vụ ngoài. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và cấu hình dữ liệu nền/stub: Seed 2 VIP active (có FCM token) + 1 FREE. 2) Đóng gói payload sự kiện (IntegrationEventEnvelope v1 hoặc legacy JSON) và kích hoạt: Queue `VipWebNotifQueue`: RecipeId=819, ChefName='Chef James', IsFree=false, ContentType='ARTICLE', AuthorId=9001. 3) Theo dõi luồng xử lý tại `NotificationEventProcessor` / `RabbitMqNotificationWorker` (hoặc Importer/EmailDispatcher). 4) Truy vấn lại SQL (`Notifications`, `NotificationRecipients`, `ImportMarkers`) và đối chiếu spy: Kiểm tra bảng `Notifications`, SignalR, FCM và số lượng email `SendChefRecipePublishedAsync`. 5) Xác nhận hành vi ACK/NACK/DLQ và tính lũy đẳng khi phát lại cùng sự kiện; lưu log đã che PII. |
| 7 | **Dữ liệu để kiểm thử** | Seed: Seed 2 VIP active (có FCM token) + 1 FREE; Trigger: Queue `VipWebNotifQueue`: RecipeId=819, ChefName='Chef James', IsFree=false, ContentType='ARTICLE', AuthorId=9001. |
| 8 | **Kết quả mong đợi** | 2 VIP nhận in-app + SignalR + FCM với `EventKey='recipe.published:819:user:{id}'`; FREE nhận 0. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationEventProcessor (ProcessRecipePublishedAsync/ProcessTipPublishedAsync/ProcessChefRecipeWebNotificationAsync/ProcessChefRecipeEmailNotificationAsync). Thiết kế test case chi tiết; chưa chạy thực tế. |

### 220. NOT-EVENT-0220 — Pub/Sub Công thức & Mẹo bếp — Fanout Web Subscriber 1 kịch bản #10 (RecipeId=820, IsFree=True) [NOT-EVENT-0220]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 220 |
| 2 | **ID/Mã kiểm thử** | NOT-EVENT-0220 |
| 3 | **Tên kiểm thử** | Pub/Sub Công thức & Mẹo bếp — Fanout Web Subscriber 1 kịch bản #10 (RecipeId=820, IsFree=True) [NOT-EVENT-0220] |
| 4 | **Mô tả kiểm thử** | Xác minh luồng phân phối thông báo xuất bản công thức/mẹo bếp qua Topic và Fanout Pub/Sub: Fanout Web Subscriber 1 kịch bản #10 (RecipeId=820, IsFree=True). |
| 5 | **Môi trường kiểm thử** | Môi trường Integration QA cô lập cho NotificationEventProcessor, RabbitMqNotificationWorker, EmailDispatcher và LegacyNotificationImporter; NotificationDbContext riêng, RabbitMQ broker/channel giả lập theo dõi ExchangeDeclare/QueueDeclare/BasicAck/BasicNack(requeue) và Dead-Letter Queue `jamesthew.notification.dead.queue`; spy cho NotificationsHub, ContestLiveHub, FCM và SMTP; không kết nối dịch vụ ngoài. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và cấu hình dữ liệu nền/stub: Seed 2 VIP active (có FCM token) + 1 FREE. 2) Đóng gói payload sự kiện (IntegrationEventEnvelope v1 hoặc legacy JSON) và kích hoạt: Queue `VipWebNotifQueue`: RecipeId=820, ChefName='Chef James', IsFree=true, ContentType='ARTICLE', AuthorId=9001. 3) Theo dõi luồng xử lý tại `NotificationEventProcessor` / `RabbitMqNotificationWorker` (hoặc Importer/EmailDispatcher). 4) Truy vấn lại SQL (`Notifications`, `NotificationRecipients`, `ImportMarkers`) và đối chiếu spy: Kiểm tra bảng `Notifications`, SignalR, FCM và số lượng email `SendChefRecipePublishedAsync`. 5) Xác nhận hành vi ACK/NACK/DLQ và tính lũy đẳng khi phát lại cùng sự kiện; lưu log đã che PII. |
| 7 | **Dữ liệu để kiểm thử** | Seed: Seed 2 VIP active (có FCM token) + 1 FREE; Trigger: Queue `VipWebNotifQueue`: RecipeId=820, ChefName='Chef James', IsFree=true, ContentType='ARTICLE', AuthorId=9001. |
| 8 | **Kết quả mong đợi** | 2 VIP nhận in-app + SignalR + FCM với `EventKey='recipe.published:820:user:{id}'`; FREE nhận 0. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationEventProcessor (ProcessRecipePublishedAsync/ProcessTipPublishedAsync/ProcessChefRecipeWebNotificationAsync/ProcessChefRecipeEmailNotificationAsync). Thiết kế test case chi tiết; chưa chạy thực tế. |

### 221. NOT-EVENT-0221 — Pub/Sub Công thức & Mẹo bếp — Fanout Web Subscriber 1 kịch bản #11 (RecipeId=821, IsFree=False) [NOT-EVENT-0221]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 221 |
| 2 | **ID/Mã kiểm thử** | NOT-EVENT-0221 |
| 3 | **Tên kiểm thử** | Pub/Sub Công thức & Mẹo bếp — Fanout Web Subscriber 1 kịch bản #11 (RecipeId=821, IsFree=False) [NOT-EVENT-0221] |
| 4 | **Mô tả kiểm thử** | Xác minh luồng phân phối thông báo xuất bản công thức/mẹo bếp qua Topic và Fanout Pub/Sub: Fanout Web Subscriber 1 kịch bản #11 (RecipeId=821, IsFree=False). |
| 5 | **Môi trường kiểm thử** | Môi trường Integration QA cô lập cho NotificationEventProcessor, RabbitMqNotificationWorker, EmailDispatcher và LegacyNotificationImporter; NotificationDbContext riêng, RabbitMQ broker/channel giả lập theo dõi ExchangeDeclare/QueueDeclare/BasicAck/BasicNack(requeue) và Dead-Letter Queue `jamesthew.notification.dead.queue`; spy cho NotificationsHub, ContestLiveHub, FCM và SMTP; không kết nối dịch vụ ngoài. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và cấu hình dữ liệu nền/stub: Seed 2 VIP active (có FCM token) + 1 FREE. 2) Đóng gói payload sự kiện (IntegrationEventEnvelope v1 hoặc legacy JSON) và kích hoạt: Queue `VipWebNotifQueue`: RecipeId=821, ChefName='Chef James', IsFree=false, ContentType='ARTICLE', AuthorId=9001. 3) Theo dõi luồng xử lý tại `NotificationEventProcessor` / `RabbitMqNotificationWorker` (hoặc Importer/EmailDispatcher). 4) Truy vấn lại SQL (`Notifications`, `NotificationRecipients`, `ImportMarkers`) và đối chiếu spy: Kiểm tra bảng `Notifications`, SignalR, FCM và số lượng email `SendChefRecipePublishedAsync`. 5) Xác nhận hành vi ACK/NACK/DLQ và tính lũy đẳng khi phát lại cùng sự kiện; lưu log đã che PII. |
| 7 | **Dữ liệu để kiểm thử** | Seed: Seed 2 VIP active (có FCM token) + 1 FREE; Trigger: Queue `VipWebNotifQueue`: RecipeId=821, ChefName='Chef James', IsFree=false, ContentType='ARTICLE', AuthorId=9001. |
| 8 | **Kết quả mong đợi** | 2 VIP nhận in-app + SignalR + FCM với `EventKey='recipe.published:821:user:{id}'`; FREE nhận 0. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationEventProcessor (ProcessRecipePublishedAsync/ProcessTipPublishedAsync/ProcessChefRecipeWebNotificationAsync/ProcessChefRecipeEmailNotificationAsync). Thiết kế test case chi tiết; chưa chạy thực tế. |

### 222. NOT-EVENT-0222 — Pub/Sub Công thức & Mẹo bếp — Fanout Web Subscriber 1 kịch bản #12 (RecipeId=822, IsFree=True) [NOT-EVENT-0222]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 222 |
| 2 | **ID/Mã kiểm thử** | NOT-EVENT-0222 |
| 3 | **Tên kiểm thử** | Pub/Sub Công thức & Mẹo bếp — Fanout Web Subscriber 1 kịch bản #12 (RecipeId=822, IsFree=True) [NOT-EVENT-0222] |
| 4 | **Mô tả kiểm thử** | Xác minh luồng phân phối thông báo xuất bản công thức/mẹo bếp qua Topic và Fanout Pub/Sub: Fanout Web Subscriber 1 kịch bản #12 (RecipeId=822, IsFree=True). |
| 5 | **Môi trường kiểm thử** | Môi trường Integration QA cô lập cho NotificationEventProcessor, RabbitMqNotificationWorker, EmailDispatcher và LegacyNotificationImporter; NotificationDbContext riêng, RabbitMQ broker/channel giả lập theo dõi ExchangeDeclare/QueueDeclare/BasicAck/BasicNack(requeue) và Dead-Letter Queue `jamesthew.notification.dead.queue`; spy cho NotificationsHub, ContestLiveHub, FCM và SMTP; không kết nối dịch vụ ngoài. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và cấu hình dữ liệu nền/stub: Seed 2 VIP active (có FCM token) + 1 FREE. 2) Đóng gói payload sự kiện (IntegrationEventEnvelope v1 hoặc legacy JSON) và kích hoạt: Queue `VipWebNotifQueue`: RecipeId=822, ChefName='Chef James', IsFree=true, ContentType='ARTICLE', AuthorId=9001. 3) Theo dõi luồng xử lý tại `NotificationEventProcessor` / `RabbitMqNotificationWorker` (hoặc Importer/EmailDispatcher). 4) Truy vấn lại SQL (`Notifications`, `NotificationRecipients`, `ImportMarkers`) và đối chiếu spy: Kiểm tra bảng `Notifications`, SignalR, FCM và số lượng email `SendChefRecipePublishedAsync`. 5) Xác nhận hành vi ACK/NACK/DLQ và tính lũy đẳng khi phát lại cùng sự kiện; lưu log đã che PII. |
| 7 | **Dữ liệu để kiểm thử** | Seed: Seed 2 VIP active (có FCM token) + 1 FREE; Trigger: Queue `VipWebNotifQueue`: RecipeId=822, ChefName='Chef James', IsFree=true, ContentType='ARTICLE', AuthorId=9001. |
| 8 | **Kết quả mong đợi** | 2 VIP nhận in-app + SignalR + FCM với `EventKey='recipe.published:822:user:{id}'`; FREE nhận 0. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationEventProcessor (ProcessRecipePublishedAsync/ProcessTipPublishedAsync/ProcessChefRecipeWebNotificationAsync/ProcessChefRecipeEmailNotificationAsync). Thiết kế test case chi tiết; chưa chạy thực tế. |

### 223. NOT-EVENT-0223 — Pub/Sub Công thức & Mẹo bếp — Fanout Web Subscriber 1 kịch bản #13 (RecipeId=823, IsFree=False) [NOT-EVENT-0223]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 223 |
| 2 | **ID/Mã kiểm thử** | NOT-EVENT-0223 |
| 3 | **Tên kiểm thử** | Pub/Sub Công thức & Mẹo bếp — Fanout Web Subscriber 1 kịch bản #13 (RecipeId=823, IsFree=False) [NOT-EVENT-0223] |
| 4 | **Mô tả kiểm thử** | Xác minh luồng phân phối thông báo xuất bản công thức/mẹo bếp qua Topic và Fanout Pub/Sub: Fanout Web Subscriber 1 kịch bản #13 (RecipeId=823, IsFree=False). |
| 5 | **Môi trường kiểm thử** | Môi trường Integration QA cô lập cho NotificationEventProcessor, RabbitMqNotificationWorker, EmailDispatcher và LegacyNotificationImporter; NotificationDbContext riêng, RabbitMQ broker/channel giả lập theo dõi ExchangeDeclare/QueueDeclare/BasicAck/BasicNack(requeue) và Dead-Letter Queue `jamesthew.notification.dead.queue`; spy cho NotificationsHub, ContestLiveHub, FCM và SMTP; không kết nối dịch vụ ngoài. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và cấu hình dữ liệu nền/stub: Seed 2 VIP active (có FCM token) + 1 FREE. 2) Đóng gói payload sự kiện (IntegrationEventEnvelope v1 hoặc legacy JSON) và kích hoạt: Queue `VipWebNotifQueue`: RecipeId=823, ChefName='Chef James', IsFree=false, ContentType='ARTICLE', AuthorId=9001. 3) Theo dõi luồng xử lý tại `NotificationEventProcessor` / `RabbitMqNotificationWorker` (hoặc Importer/EmailDispatcher). 4) Truy vấn lại SQL (`Notifications`, `NotificationRecipients`, `ImportMarkers`) và đối chiếu spy: Kiểm tra bảng `Notifications`, SignalR, FCM và số lượng email `SendChefRecipePublishedAsync`. 5) Xác nhận hành vi ACK/NACK/DLQ và tính lũy đẳng khi phát lại cùng sự kiện; lưu log đã che PII. |
| 7 | **Dữ liệu để kiểm thử** | Seed: Seed 2 VIP active (có FCM token) + 1 FREE; Trigger: Queue `VipWebNotifQueue`: RecipeId=823, ChefName='Chef James', IsFree=false, ContentType='ARTICLE', AuthorId=9001. |
| 8 | **Kết quả mong đợi** | 2 VIP nhận in-app + SignalR + FCM với `EventKey='recipe.published:823:user:{id}'`; FREE nhận 0. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationEventProcessor (ProcessRecipePublishedAsync/ProcessTipPublishedAsync/ProcessChefRecipeWebNotificationAsync/ProcessChefRecipeEmailNotificationAsync). Thiết kế test case chi tiết; chưa chạy thực tế. |

### 224. NOT-EVENT-0224 — Pub/Sub Công thức & Mẹo bếp — Fanout Web Subscriber 1 kịch bản #14 (RecipeId=824, IsFree=True) [NOT-EVENT-0224]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 224 |
| 2 | **ID/Mã kiểm thử** | NOT-EVENT-0224 |
| 3 | **Tên kiểm thử** | Pub/Sub Công thức & Mẹo bếp — Fanout Web Subscriber 1 kịch bản #14 (RecipeId=824, IsFree=True) [NOT-EVENT-0224] |
| 4 | **Mô tả kiểm thử** | Xác minh luồng phân phối thông báo xuất bản công thức/mẹo bếp qua Topic và Fanout Pub/Sub: Fanout Web Subscriber 1 kịch bản #14 (RecipeId=824, IsFree=True). |
| 5 | **Môi trường kiểm thử** | Môi trường Integration QA cô lập cho NotificationEventProcessor, RabbitMqNotificationWorker, EmailDispatcher và LegacyNotificationImporter; NotificationDbContext riêng, RabbitMQ broker/channel giả lập theo dõi ExchangeDeclare/QueueDeclare/BasicAck/BasicNack(requeue) và Dead-Letter Queue `jamesthew.notification.dead.queue`; spy cho NotificationsHub, ContestLiveHub, FCM và SMTP; không kết nối dịch vụ ngoài. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và cấu hình dữ liệu nền/stub: Seed 2 VIP active (có FCM token) + 1 FREE. 2) Đóng gói payload sự kiện (IntegrationEventEnvelope v1 hoặc legacy JSON) và kích hoạt: Queue `VipWebNotifQueue`: RecipeId=824, ChefName='Chef James', IsFree=true, ContentType='ARTICLE', AuthorId=9001. 3) Theo dõi luồng xử lý tại `NotificationEventProcessor` / `RabbitMqNotificationWorker` (hoặc Importer/EmailDispatcher). 4) Truy vấn lại SQL (`Notifications`, `NotificationRecipients`, `ImportMarkers`) và đối chiếu spy: Kiểm tra bảng `Notifications`, SignalR, FCM và số lượng email `SendChefRecipePublishedAsync`. 5) Xác nhận hành vi ACK/NACK/DLQ và tính lũy đẳng khi phát lại cùng sự kiện; lưu log đã che PII. |
| 7 | **Dữ liệu để kiểm thử** | Seed: Seed 2 VIP active (có FCM token) + 1 FREE; Trigger: Queue `VipWebNotifQueue`: RecipeId=824, ChefName='Chef James', IsFree=true, ContentType='ARTICLE', AuthorId=9001. |
| 8 | **Kết quả mong đợi** | 2 VIP nhận in-app + SignalR + FCM với `EventKey='recipe.published:824:user:{id}'`; FREE nhận 0. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationEventProcessor (ProcessRecipePublishedAsync/ProcessTipPublishedAsync/ProcessChefRecipeWebNotificationAsync/ProcessChefRecipeEmailNotificationAsync). Thiết kế test case chi tiết; chưa chạy thực tế. |

### 225. NOT-EVENT-0225 — Pub/Sub Công thức & Mẹo bếp — Fanout Web Subscriber 1 kịch bản #15 (RecipeId=825, IsFree=False) [NOT-EVENT-0225]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 225 |
| 2 | **ID/Mã kiểm thử** | NOT-EVENT-0225 |
| 3 | **Tên kiểm thử** | Pub/Sub Công thức & Mẹo bếp — Fanout Web Subscriber 1 kịch bản #15 (RecipeId=825, IsFree=False) [NOT-EVENT-0225] |
| 4 | **Mô tả kiểm thử** | Xác minh luồng phân phối thông báo xuất bản công thức/mẹo bếp qua Topic và Fanout Pub/Sub: Fanout Web Subscriber 1 kịch bản #15 (RecipeId=825, IsFree=False). |
| 5 | **Môi trường kiểm thử** | Môi trường Integration QA cô lập cho NotificationEventProcessor, RabbitMqNotificationWorker, EmailDispatcher và LegacyNotificationImporter; NotificationDbContext riêng, RabbitMQ broker/channel giả lập theo dõi ExchangeDeclare/QueueDeclare/BasicAck/BasicNack(requeue) và Dead-Letter Queue `jamesthew.notification.dead.queue`; spy cho NotificationsHub, ContestLiveHub, FCM và SMTP; không kết nối dịch vụ ngoài. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và cấu hình dữ liệu nền/stub: Seed 2 VIP active (có FCM token) + 1 FREE. 2) Đóng gói payload sự kiện (IntegrationEventEnvelope v1 hoặc legacy JSON) và kích hoạt: Queue `VipWebNotifQueue`: RecipeId=825, ChefName='Chef James', IsFree=false, ContentType='ARTICLE', AuthorId=9001. 3) Theo dõi luồng xử lý tại `NotificationEventProcessor` / `RabbitMqNotificationWorker` (hoặc Importer/EmailDispatcher). 4) Truy vấn lại SQL (`Notifications`, `NotificationRecipients`, `ImportMarkers`) và đối chiếu spy: Kiểm tra bảng `Notifications`, SignalR, FCM và số lượng email `SendChefRecipePublishedAsync`. 5) Xác nhận hành vi ACK/NACK/DLQ và tính lũy đẳng khi phát lại cùng sự kiện; lưu log đã che PII. |
| 7 | **Dữ liệu để kiểm thử** | Seed: Seed 2 VIP active (có FCM token) + 1 FREE; Trigger: Queue `VipWebNotifQueue`: RecipeId=825, ChefName='Chef James', IsFree=false, ContentType='ARTICLE', AuthorId=9001. |
| 8 | **Kết quả mong đợi** | 2 VIP nhận in-app + SignalR + FCM với `EventKey='recipe.published:825:user:{id}'`; FREE nhận 0. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationEventProcessor (ProcessRecipePublishedAsync/ProcessTipPublishedAsync/ProcessChefRecipeWebNotificationAsync/ProcessChefRecipeEmailNotificationAsync). Thiết kế test case chi tiết; chưa chạy thực tế. |

### 226. NOT-EVENT-0226 — Pub/Sub Công thức & Mẹo bếp — Fanout Email Queue (`VipEmailNotifQueue`): gửi email cảnh báo công thức mới cho toàn bộ VIP active (trừ AuthorId) [NOT-EVENT-0226]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 226 |
| 2 | **ID/Mã kiểm thử** | NOT-EVENT-0226 |
| 3 | **Tên kiểm thử** | Pub/Sub Công thức & Mẹo bếp — Fanout Email Queue (`VipEmailNotifQueue`): gửi email cảnh báo công thức mới cho toàn bộ VIP active (trừ AuthorId) [NOT-EVENT-0226] |
| 4 | **Mô tả kiểm thử** | Xác minh luồng phân phối thông báo xuất bản công thức/mẹo bếp qua Topic và Fanout Pub/Sub: Fanout Email Queue (`VipEmailNotifQueue`): gửi email cảnh báo công thức mới cho toàn bộ VIP active (trừ AuthorId). |
| 5 | **Môi trường kiểm thử** | Môi trường Integration QA cô lập cho NotificationEventProcessor, RabbitMqNotificationWorker, EmailDispatcher và LegacyNotificationImporter; NotificationDbContext riêng, RabbitMQ broker/channel giả lập theo dõi ExchangeDeclare/QueueDeclare/BasicAck/BasicNack(requeue) và Dead-Letter Queue `jamesthew.notification.dead.queue`; spy cho NotificationsHub, ContestLiveHub, FCM và SMTP; không kết nối dịch vụ ngoài. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và cấu hình dữ liệu nền/stub: SMTP bật; Seed User 1 (VIP, AuthorId=1, a@test), User 2 (VIP, b@test), User 3 (VIP, c@test), User 4 (FREE, d@test). 2) Đóng gói payload sự kiện (IntegrationEventEnvelope v1 hoặc legacy JSON) và kích hoạt: Queue `VipEmailNotifQueue`: RecipeId=901, ChefName='Chef James', Title='Lobster Bisque', ContentType='ARTICLE', CategoryName='Seafood', AuthorId=1. 3) Theo dõi luồng xử lý tại `NotificationEventProcessor` / `RabbitMqNotificationWorker` (hoặc Importer/EmailDispatcher). 4) Truy vấn lại SQL (`Notifications`, `NotificationRecipients`, `ImportMarkers`) và đối chiếu spy: Kiểm tra bảng `Notifications`, SignalR, FCM và số lượng email `SendChefRecipePublishedAsync`. 5) Xác nhận hành vi ACK/NACK/DLQ và tính lũy đẳng khi phát lại cùng sự kiện; lưu log đã che PII. |
| 7 | **Dữ liệu để kiểm thử** | Seed: SMTP bật; Seed User 1 (VIP, AuthorId=1, a@test), User 2 (VIP, b@test), User 3 (VIP, c@test), User 4 (FREE, d@test); Trigger: Queue `VipEmailNotifQueue`: RecipeId=901, ChefName='Chef James', Title='Lobster Bisque', ContentType='ARTICLE', CategoryName='Seafood', AuthorId=1. |
| 8 | **Kết quả mong đợi** | Gửi đúng 2 email tới `'b@test'` và `'c@test'`; không gửi cho tác giả `'a@test'` và không gửi cho FREE `'d@test'`; không chèn dòng vào bảng `Notifications` (trách nhiệm của Subscriber 1). |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationEventProcessor (ProcessRecipePublishedAsync/ProcessTipPublishedAsync/ProcessChefRecipeWebNotificationAsync/ProcessChefRecipeEmailNotificationAsync). Thiết kế test case chi tiết; chưa chạy thực tế. |

### 227. NOT-EVENT-0227 — Pub/Sub Công thức & Mẹo bếp — Fanout Email Queue: khử trùng địa chỉ email (`.Distinct()`) khi hai tài khoản VIP dùng chung email [NOT-EVENT-0227]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 227 |
| 2 | **ID/Mã kiểm thử** | NOT-EVENT-0227 |
| 3 | **Tên kiểm thử** | Pub/Sub Công thức & Mẹo bếp — Fanout Email Queue: khử trùng địa chỉ email (`.Distinct()`) khi hai tài khoản VIP dùng chung email [NOT-EVENT-0227] |
| 4 | **Mô tả kiểm thử** | Xác minh luồng phân phối thông báo xuất bản công thức/mẹo bếp qua Topic và Fanout Pub/Sub: Fanout Email Queue: khử trùng địa chỉ email (`.Distinct()`) khi hai tài khoản VIP dùng chung email. |
| 5 | **Môi trường kiểm thử** | Môi trường Integration QA cô lập cho NotificationEventProcessor, RabbitMqNotificationWorker, EmailDispatcher và LegacyNotificationImporter; NotificationDbContext riêng, RabbitMQ broker/channel giả lập theo dõi ExchangeDeclare/QueueDeclare/BasicAck/BasicNack(requeue) và Dead-Letter Queue `jamesthew.notification.dead.queue`; spy cho NotificationsHub, ContestLiveHub, FCM và SMTP; không kết nối dịch vụ ngoài. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và cấu hình dữ liệu nền/stub: SMTP bật; User 2 và User 3 cùng có `Email='family@example.test'`. 2) Đóng gói payload sự kiện (IntegrationEventEnvelope v1 hoặc legacy JSON) và kích hoạt: Queue `VipEmailNotifQueue`: RecipeId=902, AuthorId=9001. 3) Theo dõi luồng xử lý tại `NotificationEventProcessor` / `RabbitMqNotificationWorker` (hoặc Importer/EmailDispatcher). 4) Truy vấn lại SQL (`Notifications`, `NotificationRecipients`, `ImportMarkers`) và đối chiếu spy: Kiểm tra bảng `Notifications`, SignalR, FCM và số lượng email `SendChefRecipePublishedAsync`. 5) Xác nhận hành vi ACK/NACK/DLQ và tính lũy đẳng khi phát lại cùng sự kiện; lưu log đã che PII. |
| 7 | **Dữ liệu để kiểm thử** | Seed: SMTP bật; User 2 và User 3 cùng có `Email='family@example.test'`; Trigger: Queue `VipEmailNotifQueue`: RecipeId=902, AuthorId=9001. |
| 8 | **Kết quả mong đợi** | Chỉ gửi đúng 1 email tới `'family@example.test'`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationEventProcessor (ProcessRecipePublishedAsync/ProcessTipPublishedAsync/ProcessChefRecipeWebNotificationAsync/ProcessChefRecipeEmailNotificationAsync). Thiết kế test case chi tiết; chưa chạy thực tế. |

### 228. NOT-EVENT-0228 — Pub/Sub Công thức & Mẹo bếp — Fanout Email Queue: mã hóa HTML chống XSS trên ChefName, ContentType, CategoryName và Title [NOT-EVENT-0228]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 228 |
| 2 | **ID/Mã kiểm thử** | NOT-EVENT-0228 |
| 3 | **Tên kiểm thử** | Pub/Sub Công thức & Mẹo bếp — Fanout Email Queue: mã hóa HTML chống XSS trên ChefName, ContentType, CategoryName và Title [NOT-EVENT-0228] |
| 4 | **Mô tả kiểm thử** | Xác minh luồng phân phối thông báo xuất bản công thức/mẹo bếp qua Topic và Fanout Pub/Sub: Fanout Email Queue: mã hóa HTML chống XSS trên ChefName, ContentType, CategoryName và Title. |
| 5 | **Môi trường kiểm thử** | Môi trường Integration QA cô lập cho NotificationEventProcessor, RabbitMqNotificationWorker, EmailDispatcher và LegacyNotificationImporter; NotificationDbContext riêng, RabbitMQ broker/channel giả lập theo dõi ExchangeDeclare/QueueDeclare/BasicAck/BasicNack(requeue) và Dead-Letter Queue `jamesthew.notification.dead.queue`; spy cho NotificationsHub, ContestLiveHub, FCM và SMTP; không kết nối dịch vụ ngoài. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và cấu hình dữ liệu nền/stub: SMTP bật; 1 VIP active. 2) Đóng gói payload sự kiện (IntegrationEventEnvelope v1 hoặc legacy JSON) và kích hoạt: ChefName='<b>Chef</b>', ContentType='<script>1</script>', CategoryName='<i>Cat</i>', Title='<img onerror=1>'. 3) Theo dõi luồng xử lý tại `NotificationEventProcessor` / `RabbitMqNotificationWorker` (hoặc Importer/EmailDispatcher). 4) Truy vấn lại SQL (`Notifications`, `NotificationRecipients`, `ImportMarkers`) và đối chiếu spy: Kiểm tra bảng `Notifications`, SignalR, FCM và số lượng email `SendChefRecipePublishedAsync`. 5) Xác nhận hành vi ACK/NACK/DLQ và tính lũy đẳng khi phát lại cùng sự kiện; lưu log đã che PII. |
| 7 | **Dữ liệu để kiểm thử** | Seed: SMTP bật; 1 VIP active; Trigger: ChefName='<b>Chef</b>', ContentType='<script>1</script>', CategoryName='<i>Cat</i>', Title='<img onerror=1>'. |
| 8 | **Kết quả mong đợi** | `SendChefRecipePublishedAsync` mã hóa HTML cả 4 trường và chèn link nội bộ `<code>/recipes/{id}</code>` an toàn. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationEventProcessor (ProcessRecipePublishedAsync/ProcessTipPublishedAsync/ProcessChefRecipeWebNotificationAsync/ProcessChefRecipeEmailNotificationAsync). Thiết kế test case chi tiết; chưa chạy thực tế. |

### 229. NOT-EVENT-0229 — Pub/Sub Công thức & Mẹo bếp — Fanout Email Queue: loại trừ VIP đã hết hạn đúng tại thời điểm `SubscriptionEndUtc <= UtcNow` [NOT-EVENT-0229]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 229 |
| 2 | **ID/Mã kiểm thử** | NOT-EVENT-0229 |
| 3 | **Tên kiểm thử** | Pub/Sub Công thức & Mẹo bếp — Fanout Email Queue: loại trừ VIP đã hết hạn đúng tại thời điểm `SubscriptionEndUtc <= UtcNow` [NOT-EVENT-0229] |
| 4 | **Mô tả kiểm thử** | Xác minh luồng phân phối thông báo xuất bản công thức/mẹo bếp qua Topic và Fanout Pub/Sub: Fanout Email Queue: loại trừ VIP đã hết hạn đúng tại thời điểm `SubscriptionEndUtc <= UtcNow`. |
| 5 | **Môi trường kiểm thử** | Môi trường Integration QA cô lập cho NotificationEventProcessor, RabbitMqNotificationWorker, EmailDispatcher và LegacyNotificationImporter; NotificationDbContext riêng, RabbitMQ broker/channel giả lập theo dõi ExchangeDeclare/QueueDeclare/BasicAck/BasicNack(requeue) và Dead-Letter Queue `jamesthew.notification.dead.queue`; spy cho NotificationsHub, ContestLiveHub, FCM và SMTP; không kết nối dịch vụ ngoài. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và cấu hình dữ liệu nền/stub: SMTP bật; User 2 (`SubscriptionEndUtc = UtcNow - 1s, IsActive = true`). 2) Đóng gói payload sự kiện (IntegrationEventEnvelope v1 hoặc legacy JSON) và kích hoạt: Queue `VipEmailNotifQueue`: RecipeId=903. 3) Theo dõi luồng xử lý tại `NotificationEventProcessor` / `RabbitMqNotificationWorker` (hoặc Importer/EmailDispatcher). 4) Truy vấn lại SQL (`Notifications`, `NotificationRecipients`, `ImportMarkers`) và đối chiếu spy: Kiểm tra bảng `Notifications`, SignalR, FCM và số lượng email `SendChefRecipePublishedAsync`. 5) Xác nhận hành vi ACK/NACK/DLQ và tính lũy đẳng khi phát lại cùng sự kiện; lưu log đã che PII. |
| 7 | **Dữ liệu để kiểm thử** | Seed: SMTP bật; User 2 (`SubscriptionEndUtc = UtcNow - 1s, IsActive = true`); Trigger: Queue `VipEmailNotifQueue`: RecipeId=903. |
| 8 | **Kết quả mong đợi** | Điều kiện `SubscriptionEndUtc > now` loại User 2 -> 0 email gửi đi. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationEventProcessor (ProcessRecipePublishedAsync/ProcessTipPublishedAsync/ProcessChefRecipeWebNotificationAsync/ProcessChefRecipeEmailNotificationAsync). Thiết kế test case chi tiết; chưa chạy thực tế. |

### 230. NOT-EVENT-0230 — Pub/Sub Công thức & Mẹo bếp — Fanout Email Queue: khi SMTP tắt hoặc lỗi mạng vẫn hoàn tất consumer không chặn hàng đợi Web [NOT-EVENT-0230]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 230 |
| 2 | **ID/Mã kiểm thử** | NOT-EVENT-0230 |
| 3 | **Tên kiểm thử** | Pub/Sub Công thức & Mẹo bếp — Fanout Email Queue: khi SMTP tắt hoặc lỗi mạng vẫn hoàn tất consumer không chặn hàng đợi Web [NOT-EVENT-0230] |
| 4 | **Mô tả kiểm thử** | Xác minh luồng phân phối thông báo xuất bản công thức/mẹo bếp qua Topic và Fanout Pub/Sub: Fanout Email Queue: khi SMTP tắt hoặc lỗi mạng vẫn hoàn tất consumer không chặn hàng đợi Web. |
| 5 | **Môi trường kiểm thử** | Môi trường Integration QA cô lập cho NotificationEventProcessor, RabbitMqNotificationWorker, EmailDispatcher và LegacyNotificationImporter; NotificationDbContext riêng, RabbitMQ broker/channel giả lập theo dõi ExchangeDeclare/QueueDeclare/BasicAck/BasicNack(requeue) và Dead-Letter Queue `jamesthew.notification.dead.queue`; spy cho NotificationsHub, ContestLiveHub, FCM và SMTP; không kết nối dịch vụ ngoài. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và cấu hình dữ liệu nền/stub: SMTP tắt; 2 VIP active. 2) Đóng gói payload sự kiện (IntegrationEventEnvelope v1 hoặc legacy JSON) và kích hoạt: Queue `VipEmailNotifQueue`: RecipeId=904. 3) Theo dõi luồng xử lý tại `NotificationEventProcessor` / `RabbitMqNotificationWorker` (hoặc Importer/EmailDispatcher). 4) Truy vấn lại SQL (`Notifications`, `NotificationRecipients`, `ImportMarkers`) và đối chiếu spy: Kiểm tra bảng `Notifications`, SignalR, FCM và số lượng email `SendChefRecipePublishedAsync`. 5) Xác nhận hành vi ACK/NACK/DLQ và tính lũy đẳng khi phát lại cùng sự kiện; lưu log đã che PII. |
| 7 | **Dữ liệu để kiểm thử** | Seed: SMTP tắt; 2 VIP active; Trigger: Queue `VipEmailNotifQueue`: RecipeId=904. |
| 8 | **Kết quả mong đợi** | Consumer xử lý xong không ném lỗi; hàng đợi `VipWebNotifQueue` độc lập hoàn toàn. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationEventProcessor (ProcessRecipePublishedAsync/ProcessTipPublishedAsync/ProcessChefRecipeWebNotificationAsync/ProcessChefRecipeEmailNotificationAsync). Thiết kế test case chi tiết; chưa chạy thực tế. |

### 231. NOT-EVENT-0231 — Pub/Sub Công thức & Mẹo bếp — Fanout Email Subscriber 2 kịch bản #1 (RecipeId=911) [NOT-EVENT-0231]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 231 |
| 2 | **ID/Mã kiểm thử** | NOT-EVENT-0231 |
| 3 | **Tên kiểm thử** | Pub/Sub Công thức & Mẹo bếp — Fanout Email Subscriber 2 kịch bản #1 (RecipeId=911) [NOT-EVENT-0231] |
| 4 | **Mô tả kiểm thử** | Xác minh luồng phân phối thông báo xuất bản công thức/mẹo bếp qua Topic và Fanout Pub/Sub: Fanout Email Subscriber 2 kịch bản #1 (RecipeId=911). |
| 5 | **Môi trường kiểm thử** | Môi trường Integration QA cô lập cho NotificationEventProcessor, RabbitMqNotificationWorker, EmailDispatcher và LegacyNotificationImporter; NotificationDbContext riêng, RabbitMQ broker/channel giả lập theo dõi ExchangeDeclare/QueueDeclare/BasicAck/BasicNack(requeue) và Dead-Letter Queue `jamesthew.notification.dead.queue`; spy cho NotificationsHub, ContestLiveHub, FCM và SMTP; không kết nối dịch vụ ngoài. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và cấu hình dữ liệu nền/stub: SMTP bật; Seed 1 VIP active + 1 Expired. 2) Đóng gói payload sự kiện (IntegrationEventEnvelope v1 hoặc legacy JSON) và kích hoạt: Queue `VipEmailNotifQueue` (Envelope): RecipeId=911, ChefName='Chef QA', Title='Dish 1', AuthorId=9001. 3) Theo dõi luồng xử lý tại `NotificationEventProcessor` / `RabbitMqNotificationWorker` (hoặc Importer/EmailDispatcher). 4) Truy vấn lại SQL (`Notifications`, `NotificationRecipients`, `ImportMarkers`) và đối chiếu spy: Kiểm tra bảng `Notifications`, SignalR, FCM và số lượng email `SendChefRecipePublishedAsync`. 5) Xác nhận hành vi ACK/NACK/DLQ và tính lũy đẳng khi phát lại cùng sự kiện; lưu log đã che PII. |
| 7 | **Dữ liệu để kiểm thử** | Seed: SMTP bật; Seed 1 VIP active + 1 Expired; Trigger: Queue `VipEmailNotifQueue` (Envelope): RecipeId=911, ChefName='Chef QA', Title='Dish 1', AuthorId=9001. |
| 8 | **Kết quả mong đợi** | Gửi đúng `1` email tới các VIP còn hạn; bảng `Notifications` không bị ghi trùng bởi Email consumer. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationEventProcessor (ProcessRecipePublishedAsync/ProcessTipPublishedAsync/ProcessChefRecipeWebNotificationAsync/ProcessChefRecipeEmailNotificationAsync). Thiết kế test case chi tiết; chưa chạy thực tế. |

### 232. NOT-EVENT-0232 — Pub/Sub Công thức & Mẹo bếp — Fanout Email Subscriber 2 kịch bản #2 (RecipeId=912) [NOT-EVENT-0232]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 232 |
| 2 | **ID/Mã kiểm thử** | NOT-EVENT-0232 |
| 3 | **Tên kiểm thử** | Pub/Sub Công thức & Mẹo bếp — Fanout Email Subscriber 2 kịch bản #2 (RecipeId=912) [NOT-EVENT-0232] |
| 4 | **Mô tả kiểm thử** | Xác minh luồng phân phối thông báo xuất bản công thức/mẹo bếp qua Topic và Fanout Pub/Sub: Fanout Email Subscriber 2 kịch bản #2 (RecipeId=912). |
| 5 | **Môi trường kiểm thử** | Môi trường Integration QA cô lập cho NotificationEventProcessor, RabbitMqNotificationWorker, EmailDispatcher và LegacyNotificationImporter; NotificationDbContext riêng, RabbitMQ broker/channel giả lập theo dõi ExchangeDeclare/QueueDeclare/BasicAck/BasicNack(requeue) và Dead-Letter Queue `jamesthew.notification.dead.queue`; spy cho NotificationsHub, ContestLiveHub, FCM và SMTP; không kết nối dịch vụ ngoài. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và cấu hình dữ liệu nền/stub: SMTP bật; Seed 2 VIP active + 1 Expired. 2) Đóng gói payload sự kiện (IntegrationEventEnvelope v1 hoặc legacy JSON) và kích hoạt: Queue `VipEmailNotifQueue` (Direct): RecipeId=912, ChefName='Chef QA', Title='Dish 2', AuthorId=9001. 3) Theo dõi luồng xử lý tại `NotificationEventProcessor` / `RabbitMqNotificationWorker` (hoặc Importer/EmailDispatcher). 4) Truy vấn lại SQL (`Notifications`, `NotificationRecipients`, `ImportMarkers`) và đối chiếu spy: Kiểm tra bảng `Notifications`, SignalR, FCM và số lượng email `SendChefRecipePublishedAsync`. 5) Xác nhận hành vi ACK/NACK/DLQ và tính lũy đẳng khi phát lại cùng sự kiện; lưu log đã che PII. |
| 7 | **Dữ liệu để kiểm thử** | Seed: SMTP bật; Seed 2 VIP active + 1 Expired; Trigger: Queue `VipEmailNotifQueue` (Direct): RecipeId=912, ChefName='Chef QA', Title='Dish 2', AuthorId=9001. |
| 8 | **Kết quả mong đợi** | Gửi đúng `2` email tới các VIP còn hạn; bảng `Notifications` không bị ghi trùng bởi Email consumer. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationEventProcessor (ProcessRecipePublishedAsync/ProcessTipPublishedAsync/ProcessChefRecipeWebNotificationAsync/ProcessChefRecipeEmailNotificationAsync). Thiết kế test case chi tiết; chưa chạy thực tế. |

### 233. NOT-EVENT-0233 — Pub/Sub Công thức & Mẹo bếp — Fanout Email Subscriber 2 kịch bản #3 (RecipeId=913) [NOT-EVENT-0233]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 233 |
| 2 | **ID/Mã kiểm thử** | NOT-EVENT-0233 |
| 3 | **Tên kiểm thử** | Pub/Sub Công thức & Mẹo bếp — Fanout Email Subscriber 2 kịch bản #3 (RecipeId=913) [NOT-EVENT-0233] |
| 4 | **Mô tả kiểm thử** | Xác minh luồng phân phối thông báo xuất bản công thức/mẹo bếp qua Topic và Fanout Pub/Sub: Fanout Email Subscriber 2 kịch bản #3 (RecipeId=913). |
| 5 | **Môi trường kiểm thử** | Môi trường Integration QA cô lập cho NotificationEventProcessor, RabbitMqNotificationWorker, EmailDispatcher và LegacyNotificationImporter; NotificationDbContext riêng, RabbitMQ broker/channel giả lập theo dõi ExchangeDeclare/QueueDeclare/BasicAck/BasicNack(requeue) và Dead-Letter Queue `jamesthew.notification.dead.queue`; spy cho NotificationsHub, ContestLiveHub, FCM và SMTP; không kết nối dịch vụ ngoài. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và cấu hình dữ liệu nền/stub: SMTP bật; Seed 3 VIP active + 1 Expired. 2) Đóng gói payload sự kiện (IntegrationEventEnvelope v1 hoặc legacy JSON) và kích hoạt: Queue `VipEmailNotifQueue` (Envelope): RecipeId=913, ChefName='Chef QA', Title='Dish 3', AuthorId=9001. 3) Theo dõi luồng xử lý tại `NotificationEventProcessor` / `RabbitMqNotificationWorker` (hoặc Importer/EmailDispatcher). 4) Truy vấn lại SQL (`Notifications`, `NotificationRecipients`, `ImportMarkers`) và đối chiếu spy: Kiểm tra bảng `Notifications`, SignalR, FCM và số lượng email `SendChefRecipePublishedAsync`. 5) Xác nhận hành vi ACK/NACK/DLQ và tính lũy đẳng khi phát lại cùng sự kiện; lưu log đã che PII. |
| 7 | **Dữ liệu để kiểm thử** | Seed: SMTP bật; Seed 3 VIP active + 1 Expired; Trigger: Queue `VipEmailNotifQueue` (Envelope): RecipeId=913, ChefName='Chef QA', Title='Dish 3', AuthorId=9001. |
| 8 | **Kết quả mong đợi** | Gửi đúng `3` email tới các VIP còn hạn; bảng `Notifications` không bị ghi trùng bởi Email consumer. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationEventProcessor (ProcessRecipePublishedAsync/ProcessTipPublishedAsync/ProcessChefRecipeWebNotificationAsync/ProcessChefRecipeEmailNotificationAsync). Thiết kế test case chi tiết; chưa chạy thực tế. |

### 234. NOT-EVENT-0234 — Pub/Sub Công thức & Mẹo bếp — Fanout Email Subscriber 2 kịch bản #4 (RecipeId=914) [NOT-EVENT-0234]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 234 |
| 2 | **ID/Mã kiểm thử** | NOT-EVENT-0234 |
| 3 | **Tên kiểm thử** | Pub/Sub Công thức & Mẹo bếp — Fanout Email Subscriber 2 kịch bản #4 (RecipeId=914) [NOT-EVENT-0234] |
| 4 | **Mô tả kiểm thử** | Xác minh luồng phân phối thông báo xuất bản công thức/mẹo bếp qua Topic và Fanout Pub/Sub: Fanout Email Subscriber 2 kịch bản #4 (RecipeId=914). |
| 5 | **Môi trường kiểm thử** | Môi trường Integration QA cô lập cho NotificationEventProcessor, RabbitMqNotificationWorker, EmailDispatcher và LegacyNotificationImporter; NotificationDbContext riêng, RabbitMQ broker/channel giả lập theo dõi ExchangeDeclare/QueueDeclare/BasicAck/BasicNack(requeue) và Dead-Letter Queue `jamesthew.notification.dead.queue`; spy cho NotificationsHub, ContestLiveHub, FCM và SMTP; không kết nối dịch vụ ngoài. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và cấu hình dữ liệu nền/stub: SMTP bật; Seed 0 VIP active + 1 Expired. 2) Đóng gói payload sự kiện (IntegrationEventEnvelope v1 hoặc legacy JSON) và kích hoạt: Queue `VipEmailNotifQueue` (Direct): RecipeId=914, ChefName='Chef QA', Title='Dish 4', AuthorId=9001. 3) Theo dõi luồng xử lý tại `NotificationEventProcessor` / `RabbitMqNotificationWorker` (hoặc Importer/EmailDispatcher). 4) Truy vấn lại SQL (`Notifications`, `NotificationRecipients`, `ImportMarkers`) và đối chiếu spy: Kiểm tra bảng `Notifications`, SignalR, FCM và số lượng email `SendChefRecipePublishedAsync`. 5) Xác nhận hành vi ACK/NACK/DLQ và tính lũy đẳng khi phát lại cùng sự kiện; lưu log đã che PII. |
| 7 | **Dữ liệu để kiểm thử** | Seed: SMTP bật; Seed 0 VIP active + 1 Expired; Trigger: Queue `VipEmailNotifQueue` (Direct): RecipeId=914, ChefName='Chef QA', Title='Dish 4', AuthorId=9001. |
| 8 | **Kết quả mong đợi** | Gửi đúng `0` email tới các VIP còn hạn; bảng `Notifications` không bị ghi trùng bởi Email consumer. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationEventProcessor (ProcessRecipePublishedAsync/ProcessTipPublishedAsync/ProcessChefRecipeWebNotificationAsync/ProcessChefRecipeEmailNotificationAsync). Thiết kế test case chi tiết; chưa chạy thực tế. |

### 235. NOT-EVENT-0235 — Pub/Sub Công thức & Mẹo bếp — Fanout Email Subscriber 2 kịch bản #5 (RecipeId=915) [NOT-EVENT-0235]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 235 |
| 2 | **ID/Mã kiểm thử** | NOT-EVENT-0235 |
| 3 | **Tên kiểm thử** | Pub/Sub Công thức & Mẹo bếp — Fanout Email Subscriber 2 kịch bản #5 (RecipeId=915) [NOT-EVENT-0235] |
| 4 | **Mô tả kiểm thử** | Xác minh luồng phân phối thông báo xuất bản công thức/mẹo bếp qua Topic và Fanout Pub/Sub: Fanout Email Subscriber 2 kịch bản #5 (RecipeId=915). |
| 5 | **Môi trường kiểm thử** | Môi trường Integration QA cô lập cho NotificationEventProcessor, RabbitMqNotificationWorker, EmailDispatcher và LegacyNotificationImporter; NotificationDbContext riêng, RabbitMQ broker/channel giả lập theo dõi ExchangeDeclare/QueueDeclare/BasicAck/BasicNack(requeue) và Dead-Letter Queue `jamesthew.notification.dead.queue`; spy cho NotificationsHub, ContestLiveHub, FCM và SMTP; không kết nối dịch vụ ngoài. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và cấu hình dữ liệu nền/stub: SMTP bật; Seed 1 VIP active + 1 Expired. 2) Đóng gói payload sự kiện (IntegrationEventEnvelope v1 hoặc legacy JSON) và kích hoạt: Queue `VipEmailNotifQueue` (Envelope): RecipeId=915, ChefName='Chef QA', Title='Dish 5', AuthorId=9001. 3) Theo dõi luồng xử lý tại `NotificationEventProcessor` / `RabbitMqNotificationWorker` (hoặc Importer/EmailDispatcher). 4) Truy vấn lại SQL (`Notifications`, `NotificationRecipients`, `ImportMarkers`) và đối chiếu spy: Kiểm tra bảng `Notifications`, SignalR, FCM và số lượng email `SendChefRecipePublishedAsync`. 5) Xác nhận hành vi ACK/NACK/DLQ và tính lũy đẳng khi phát lại cùng sự kiện; lưu log đã che PII. |
| 7 | **Dữ liệu để kiểm thử** | Seed: SMTP bật; Seed 1 VIP active + 1 Expired; Trigger: Queue `VipEmailNotifQueue` (Envelope): RecipeId=915, ChefName='Chef QA', Title='Dish 5', AuthorId=9001. |
| 8 | **Kết quả mong đợi** | Gửi đúng `1` email tới các VIP còn hạn; bảng `Notifications` không bị ghi trùng bởi Email consumer. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationEventProcessor (ProcessRecipePublishedAsync/ProcessTipPublishedAsync/ProcessChefRecipeWebNotificationAsync/ProcessChefRecipeEmailNotificationAsync). Thiết kế test case chi tiết; chưa chạy thực tế. |

### 236. NOT-EVENT-0236 — Pub/Sub Công thức & Mẹo bếp — Fanout Email Subscriber 2 kịch bản #6 (RecipeId=916) [NOT-EVENT-0236]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 236 |
| 2 | **ID/Mã kiểm thử** | NOT-EVENT-0236 |
| 3 | **Tên kiểm thử** | Pub/Sub Công thức & Mẹo bếp — Fanout Email Subscriber 2 kịch bản #6 (RecipeId=916) [NOT-EVENT-0236] |
| 4 | **Mô tả kiểm thử** | Xác minh luồng phân phối thông báo xuất bản công thức/mẹo bếp qua Topic và Fanout Pub/Sub: Fanout Email Subscriber 2 kịch bản #6 (RecipeId=916). |
| 5 | **Môi trường kiểm thử** | Môi trường Integration QA cô lập cho NotificationEventProcessor, RabbitMqNotificationWorker, EmailDispatcher và LegacyNotificationImporter; NotificationDbContext riêng, RabbitMQ broker/channel giả lập theo dõi ExchangeDeclare/QueueDeclare/BasicAck/BasicNack(requeue) và Dead-Letter Queue `jamesthew.notification.dead.queue`; spy cho NotificationsHub, ContestLiveHub, FCM và SMTP; không kết nối dịch vụ ngoài. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và cấu hình dữ liệu nền/stub: SMTP bật; Seed 2 VIP active + 1 Expired. 2) Đóng gói payload sự kiện (IntegrationEventEnvelope v1 hoặc legacy JSON) và kích hoạt: Queue `VipEmailNotifQueue` (Direct): RecipeId=916, ChefName='Chef QA', Title='Dish 6', AuthorId=9001. 3) Theo dõi luồng xử lý tại `NotificationEventProcessor` / `RabbitMqNotificationWorker` (hoặc Importer/EmailDispatcher). 4) Truy vấn lại SQL (`Notifications`, `NotificationRecipients`, `ImportMarkers`) và đối chiếu spy: Kiểm tra bảng `Notifications`, SignalR, FCM và số lượng email `SendChefRecipePublishedAsync`. 5) Xác nhận hành vi ACK/NACK/DLQ và tính lũy đẳng khi phát lại cùng sự kiện; lưu log đã che PII. |
| 7 | **Dữ liệu để kiểm thử** | Seed: SMTP bật; Seed 2 VIP active + 1 Expired; Trigger: Queue `VipEmailNotifQueue` (Direct): RecipeId=916, ChefName='Chef QA', Title='Dish 6', AuthorId=9001. |
| 8 | **Kết quả mong đợi** | Gửi đúng `2` email tới các VIP còn hạn; bảng `Notifications` không bị ghi trùng bởi Email consumer. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationEventProcessor (ProcessRecipePublishedAsync/ProcessTipPublishedAsync/ProcessChefRecipeWebNotificationAsync/ProcessChefRecipeEmailNotificationAsync). Thiết kế test case chi tiết; chưa chạy thực tế. |

### 237. NOT-EVENT-0237 — Pub/Sub Công thức & Mẹo bếp — Fanout Email Subscriber 2 kịch bản #7 (RecipeId=917) [NOT-EVENT-0237]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 237 |
| 2 | **ID/Mã kiểm thử** | NOT-EVENT-0237 |
| 3 | **Tên kiểm thử** | Pub/Sub Công thức & Mẹo bếp — Fanout Email Subscriber 2 kịch bản #7 (RecipeId=917) [NOT-EVENT-0237] |
| 4 | **Mô tả kiểm thử** | Xác minh luồng phân phối thông báo xuất bản công thức/mẹo bếp qua Topic và Fanout Pub/Sub: Fanout Email Subscriber 2 kịch bản #7 (RecipeId=917). |
| 5 | **Môi trường kiểm thử** | Môi trường Integration QA cô lập cho NotificationEventProcessor, RabbitMqNotificationWorker, EmailDispatcher và LegacyNotificationImporter; NotificationDbContext riêng, RabbitMQ broker/channel giả lập theo dõi ExchangeDeclare/QueueDeclare/BasicAck/BasicNack(requeue) và Dead-Letter Queue `jamesthew.notification.dead.queue`; spy cho NotificationsHub, ContestLiveHub, FCM và SMTP; không kết nối dịch vụ ngoài. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và cấu hình dữ liệu nền/stub: SMTP bật; Seed 3 VIP active + 1 Expired. 2) Đóng gói payload sự kiện (IntegrationEventEnvelope v1 hoặc legacy JSON) và kích hoạt: Queue `VipEmailNotifQueue` (Envelope): RecipeId=917, ChefName='Chef QA', Title='Dish 7', AuthorId=9001. 3) Theo dõi luồng xử lý tại `NotificationEventProcessor` / `RabbitMqNotificationWorker` (hoặc Importer/EmailDispatcher). 4) Truy vấn lại SQL (`Notifications`, `NotificationRecipients`, `ImportMarkers`) và đối chiếu spy: Kiểm tra bảng `Notifications`, SignalR, FCM và số lượng email `SendChefRecipePublishedAsync`. 5) Xác nhận hành vi ACK/NACK/DLQ và tính lũy đẳng khi phát lại cùng sự kiện; lưu log đã che PII. |
| 7 | **Dữ liệu để kiểm thử** | Seed: SMTP bật; Seed 3 VIP active + 1 Expired; Trigger: Queue `VipEmailNotifQueue` (Envelope): RecipeId=917, ChefName='Chef QA', Title='Dish 7', AuthorId=9001. |
| 8 | **Kết quả mong đợi** | Gửi đúng `3` email tới các VIP còn hạn; bảng `Notifications` không bị ghi trùng bởi Email consumer. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationEventProcessor (ProcessRecipePublishedAsync/ProcessTipPublishedAsync/ProcessChefRecipeWebNotificationAsync/ProcessChefRecipeEmailNotificationAsync). Thiết kế test case chi tiết; chưa chạy thực tế. |

### 238. NOT-EVENT-0238 — Pub/Sub Công thức & Mẹo bếp — Fanout Email Subscriber 2 kịch bản #8 (RecipeId=918) [NOT-EVENT-0238]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 238 |
| 2 | **ID/Mã kiểm thử** | NOT-EVENT-0238 |
| 3 | **Tên kiểm thử** | Pub/Sub Công thức & Mẹo bếp — Fanout Email Subscriber 2 kịch bản #8 (RecipeId=918) [NOT-EVENT-0238] |
| 4 | **Mô tả kiểm thử** | Xác minh luồng phân phối thông báo xuất bản công thức/mẹo bếp qua Topic và Fanout Pub/Sub: Fanout Email Subscriber 2 kịch bản #8 (RecipeId=918). |
| 5 | **Môi trường kiểm thử** | Môi trường Integration QA cô lập cho NotificationEventProcessor, RabbitMqNotificationWorker, EmailDispatcher và LegacyNotificationImporter; NotificationDbContext riêng, RabbitMQ broker/channel giả lập theo dõi ExchangeDeclare/QueueDeclare/BasicAck/BasicNack(requeue) và Dead-Letter Queue `jamesthew.notification.dead.queue`; spy cho NotificationsHub, ContestLiveHub, FCM và SMTP; không kết nối dịch vụ ngoài. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và cấu hình dữ liệu nền/stub: SMTP bật; Seed 0 VIP active + 1 Expired. 2) Đóng gói payload sự kiện (IntegrationEventEnvelope v1 hoặc legacy JSON) và kích hoạt: Queue `VipEmailNotifQueue` (Direct): RecipeId=918, ChefName='Chef QA', Title='Dish 8', AuthorId=9001. 3) Theo dõi luồng xử lý tại `NotificationEventProcessor` / `RabbitMqNotificationWorker` (hoặc Importer/EmailDispatcher). 4) Truy vấn lại SQL (`Notifications`, `NotificationRecipients`, `ImportMarkers`) và đối chiếu spy: Kiểm tra bảng `Notifications`, SignalR, FCM và số lượng email `SendChefRecipePublishedAsync`. 5) Xác nhận hành vi ACK/NACK/DLQ và tính lũy đẳng khi phát lại cùng sự kiện; lưu log đã che PII. |
| 7 | **Dữ liệu để kiểm thử** | Seed: SMTP bật; Seed 0 VIP active + 1 Expired; Trigger: Queue `VipEmailNotifQueue` (Direct): RecipeId=918, ChefName='Chef QA', Title='Dish 8', AuthorId=9001. |
| 8 | **Kết quả mong đợi** | Gửi đúng `0` email tới các VIP còn hạn; bảng `Notifications` không bị ghi trùng bởi Email consumer. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationEventProcessor (ProcessRecipePublishedAsync/ProcessTipPublishedAsync/ProcessChefRecipeWebNotificationAsync/ProcessChefRecipeEmailNotificationAsync). Thiết kế test case chi tiết; chưa chạy thực tế. |

### 239. NOT-EVENT-0239 — Pub/Sub Công thức & Mẹo bếp — Fanout Email Subscriber 2 kịch bản #9 (RecipeId=919) [NOT-EVENT-0239]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 239 |
| 2 | **ID/Mã kiểm thử** | NOT-EVENT-0239 |
| 3 | **Tên kiểm thử** | Pub/Sub Công thức & Mẹo bếp — Fanout Email Subscriber 2 kịch bản #9 (RecipeId=919) [NOT-EVENT-0239] |
| 4 | **Mô tả kiểm thử** | Xác minh luồng phân phối thông báo xuất bản công thức/mẹo bếp qua Topic và Fanout Pub/Sub: Fanout Email Subscriber 2 kịch bản #9 (RecipeId=919). |
| 5 | **Môi trường kiểm thử** | Môi trường Integration QA cô lập cho NotificationEventProcessor, RabbitMqNotificationWorker, EmailDispatcher và LegacyNotificationImporter; NotificationDbContext riêng, RabbitMQ broker/channel giả lập theo dõi ExchangeDeclare/QueueDeclare/BasicAck/BasicNack(requeue) và Dead-Letter Queue `jamesthew.notification.dead.queue`; spy cho NotificationsHub, ContestLiveHub, FCM và SMTP; không kết nối dịch vụ ngoài. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và cấu hình dữ liệu nền/stub: SMTP bật; Seed 1 VIP active + 1 Expired. 2) Đóng gói payload sự kiện (IntegrationEventEnvelope v1 hoặc legacy JSON) và kích hoạt: Queue `VipEmailNotifQueue` (Envelope): RecipeId=919, ChefName='Chef QA', Title='Dish 9', AuthorId=9001. 3) Theo dõi luồng xử lý tại `NotificationEventProcessor` / `RabbitMqNotificationWorker` (hoặc Importer/EmailDispatcher). 4) Truy vấn lại SQL (`Notifications`, `NotificationRecipients`, `ImportMarkers`) và đối chiếu spy: Kiểm tra bảng `Notifications`, SignalR, FCM và số lượng email `SendChefRecipePublishedAsync`. 5) Xác nhận hành vi ACK/NACK/DLQ và tính lũy đẳng khi phát lại cùng sự kiện; lưu log đã che PII. |
| 7 | **Dữ liệu để kiểm thử** | Seed: SMTP bật; Seed 1 VIP active + 1 Expired; Trigger: Queue `VipEmailNotifQueue` (Envelope): RecipeId=919, ChefName='Chef QA', Title='Dish 9', AuthorId=9001. |
| 8 | **Kết quả mong đợi** | Gửi đúng `1` email tới các VIP còn hạn; bảng `Notifications` không bị ghi trùng bởi Email consumer. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationEventProcessor (ProcessRecipePublishedAsync/ProcessTipPublishedAsync/ProcessChefRecipeWebNotificationAsync/ProcessChefRecipeEmailNotificationAsync). Thiết kế test case chi tiết; chưa chạy thực tế. |

### 240. NOT-EVENT-0240 — Pub/Sub Công thức & Mẹo bếp — Fanout Email Subscriber 2 kịch bản #10 (RecipeId=920) [NOT-EVENT-0240]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 240 |
| 2 | **ID/Mã kiểm thử** | NOT-EVENT-0240 |
| 3 | **Tên kiểm thử** | Pub/Sub Công thức & Mẹo bếp — Fanout Email Subscriber 2 kịch bản #10 (RecipeId=920) [NOT-EVENT-0240] |
| 4 | **Mô tả kiểm thử** | Xác minh luồng phân phối thông báo xuất bản công thức/mẹo bếp qua Topic và Fanout Pub/Sub: Fanout Email Subscriber 2 kịch bản #10 (RecipeId=920). |
| 5 | **Môi trường kiểm thử** | Môi trường Integration QA cô lập cho NotificationEventProcessor, RabbitMqNotificationWorker, EmailDispatcher và LegacyNotificationImporter; NotificationDbContext riêng, RabbitMQ broker/channel giả lập theo dõi ExchangeDeclare/QueueDeclare/BasicAck/BasicNack(requeue) và Dead-Letter Queue `jamesthew.notification.dead.queue`; spy cho NotificationsHub, ContestLiveHub, FCM và SMTP; không kết nối dịch vụ ngoài. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và cấu hình dữ liệu nền/stub: SMTP bật; Seed 2 VIP active + 1 Expired. 2) Đóng gói payload sự kiện (IntegrationEventEnvelope v1 hoặc legacy JSON) và kích hoạt: Queue `VipEmailNotifQueue` (Direct): RecipeId=920, ChefName='Chef QA', Title='Dish 10', AuthorId=9001. 3) Theo dõi luồng xử lý tại `NotificationEventProcessor` / `RabbitMqNotificationWorker` (hoặc Importer/EmailDispatcher). 4) Truy vấn lại SQL (`Notifications`, `NotificationRecipients`, `ImportMarkers`) và đối chiếu spy: Kiểm tra bảng `Notifications`, SignalR, FCM và số lượng email `SendChefRecipePublishedAsync`. 5) Xác nhận hành vi ACK/NACK/DLQ và tính lũy đẳng khi phát lại cùng sự kiện; lưu log đã che PII. |
| 7 | **Dữ liệu để kiểm thử** | Seed: SMTP bật; Seed 2 VIP active + 1 Expired; Trigger: Queue `VipEmailNotifQueue` (Direct): RecipeId=920, ChefName='Chef QA', Title='Dish 10', AuthorId=9001. |
| 8 | **Kết quả mong đợi** | Gửi đúng `2` email tới các VIP còn hạn; bảng `Notifications` không bị ghi trùng bởi Email consumer. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationEventProcessor (ProcessRecipePublishedAsync/ProcessTipPublishedAsync/ProcessChefRecipeWebNotificationAsync/ProcessChefRecipeEmailNotificationAsync). Thiết kế test case chi tiết; chưa chạy thực tế. |

### 241. NOT-EVENT-0241 — Event feedback.submitted — Đánh giá công thức (có RecipeId và Rating=5) gửi thông báo cho tất cả Admin với đường dẫn tới công thức [NOT-EVENT-0241]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 241 |
| 2 | **ID/Mã kiểm thử** | NOT-EVENT-0241 |
| 3 | **Tên kiểm thử** | Event feedback.submitted — Đánh giá công thức (có RecipeId và Rating=5) gửi thông báo cho tất cả Admin với đường dẫn tới công thức [NOT-EVENT-0241] |
| 4 | **Mô tả kiểm thử** | Xác minh `ProcessFeedbackSubmittedAsync` định tuyến phản hồi người dùng về hộp thư Admin: Đánh giá công thức (có RecipeId và Rating=5) gửi thông báo cho tất cả Admin với đường dẫn tới công thức. |
| 5 | **Môi trường kiểm thử** | Môi trường Integration QA cô lập cho NotificationEventProcessor, RabbitMqNotificationWorker, EmailDispatcher và LegacyNotificationImporter; NotificationDbContext riêng, RabbitMQ broker/channel giả lập theo dõi ExchangeDeclare/QueueDeclare/BasicAck/BasicNack(requeue) và Dead-Letter Queue `jamesthew.notification.dead.queue`; spy cho NotificationsHub, ContestLiveHub, FCM và SMTP; không kết nối dịch vụ ngoài. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và cấu hình dữ liệu nền/stub: Seed Admin 9001 (`Role='ADMIN', IsActive=false`) và Admin 9002 (`Role='ADMIN', IsActive=true`), Member 2001 (VIP). 2) Đóng gói payload sự kiện (IntegrationEventEnvelope v1 hoặc legacy JSON) và kích hoạt: RoutingKey=`feedback.submitted`, Payload: FeedbackId=601, RecipeId=501, UserId=2001, SenderName='Minh', Rating=5. 3) Theo dõi luồng xử lý tại `NotificationEventProcessor` / `RabbitMqNotificationWorker` (hoặc Importer/EmailDispatcher). 4) Truy vấn lại SQL (`Notifications`, `NotificationRecipients`, `ImportMarkers`) và đối chiếu spy: Kiểm tra thông báo của các tài khoản `Role='ADMIN'` và `EventKey`. 5) Xác nhận hành vi ACK/NACK/DLQ và tính lũy đẳng khi phát lại cùng sự kiện; lưu log đã che PII. |
| 7 | **Dữ liệu để kiểm thử** | RoutingKey: `feedback.submitted`; Seed: Seed Admin 9001 (`Role='ADMIN', IsActive=false`) và Admin 9002 (`Role='ADMIN', IsActive=true`), Member 2001 (VIP); Event: FeedbackId=601, RecipeId=501, UserId=2001, SenderName='Minh', Rating=5. |
| 8 | **Kết quả mong đợi** | Cả 2 Admin 9001 và 9002 đều nhận `'New recipe review received'`, message `'Minh submitted new feedback (5/5 stars).'`, `TargetUrl='/recipes/501'`; Member 2001 không nhận. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationEventProcessor.ProcessFeedbackSubmittedAsync. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 242. NOT-EVENT-0242 — Event feedback.submitted — Góp ý chung toàn trang (RecipeId = null, Rating = null) gửi cho Admin với TargetUrl = '/admin' [NOT-EVENT-0242]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 242 |
| 2 | **ID/Mã kiểm thử** | NOT-EVENT-0242 |
| 3 | **Tên kiểm thử** | Event feedback.submitted — Góp ý chung toàn trang (RecipeId = null, Rating = null) gửi cho Admin với TargetUrl = '/admin' [NOT-EVENT-0242] |
| 4 | **Mô tả kiểm thử** | Xác minh `ProcessFeedbackSubmittedAsync` định tuyến phản hồi người dùng về hộp thư Admin: Góp ý chung toàn trang (RecipeId = null, Rating = null) gửi cho Admin với TargetUrl = '/admin'. |
| 5 | **Môi trường kiểm thử** | Môi trường Integration QA cô lập cho NotificationEventProcessor, RabbitMqNotificationWorker, EmailDispatcher và LegacyNotificationImporter; NotificationDbContext riêng, RabbitMQ broker/channel giả lập theo dõi ExchangeDeclare/QueueDeclare/BasicAck/BasicNack(requeue) và Dead-Letter Queue `jamesthew.notification.dead.queue`; spy cho NotificationsHub, ContestLiveHub, FCM và SMTP; không kết nối dịch vụ ngoài. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và cấu hình dữ liệu nền/stub: Seed Admin 9001. 2) Đóng gói payload sự kiện (IntegrationEventEnvelope v1 hoặc legacy JSON) và kích hoạt: RoutingKey=`feedback.submitted`, Payload: FeedbackId=602, RecipeId=null, UserId=null, SenderName='Guest An', Rating=null. 3) Theo dõi luồng xử lý tại `NotificationEventProcessor` / `RabbitMqNotificationWorker` (hoặc Importer/EmailDispatcher). 4) Truy vấn lại SQL (`Notifications`, `NotificationRecipients`, `ImportMarkers`) và đối chiếu spy: Kiểm tra thông báo của các tài khoản `Role='ADMIN'` và `EventKey`. 5) Xác nhận hành vi ACK/NACK/DLQ và tính lũy đẳng khi phát lại cùng sự kiện; lưu log đã che PII. |
| 7 | **Dữ liệu để kiểm thử** | RoutingKey: `feedback.submitted`; Seed: Seed Admin 9001; Event: FeedbackId=602, RecipeId=null, UserId=null, SenderName='Guest An', Rating=null. |
| 8 | **Kết quả mong đợi** | Admin 9001 nhận `'New site feedback received'`, message `'Guest An submitted new feedback.'` (không có hậu tố sao), `TargetUrl='/admin'`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationEventProcessor.ProcessFeedbackSubmittedAsync. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 243. NOT-EVENT-0243 — Event feedback.submitted — Admin vẫn nhận thông báo feedback ngay cả khi cột `IsActive` của Admin bằng `false` [NOT-EVENT-0243]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 243 |
| 2 | **ID/Mã kiểm thử** | NOT-EVENT-0243 |
| 3 | **Tên kiểm thử** | Event feedback.submitted — Admin vẫn nhận thông báo feedback ngay cả khi cột `IsActive` của Admin bằng `false` [NOT-EVENT-0243] |
| 4 | **Mô tả kiểm thử** | Xác minh `ProcessFeedbackSubmittedAsync` định tuyến phản hồi người dùng về hộp thư Admin: Admin vẫn nhận thông báo feedback ngay cả khi cột `IsActive` của Admin bằng `false`. |
| 5 | **Môi trường kiểm thử** | Môi trường Integration QA cô lập cho NotificationEventProcessor, RabbitMqNotificationWorker, EmailDispatcher và LegacyNotificationImporter; NotificationDbContext riêng, RabbitMQ broker/channel giả lập theo dõi ExchangeDeclare/QueueDeclare/BasicAck/BasicNack(requeue) và Dead-Letter Queue `jamesthew.notification.dead.queue`; spy cho NotificationsHub, ContestLiveHub, FCM và SMTP; không kết nối dịch vụ ngoài. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và cấu hình dữ liệu nền/stub: Seed Admin 9001 (`Role='ADMIN', IsActive=false` — do `LegacyNotificationImporter` chỉ gán `IsActive=true` cho MEMBER có gói trả phí!). 2) Đóng gói payload sự kiện (IntegrationEventEnvelope v1 hoặc legacy JSON) và kích hoạt: RoutingKey=`feedback.submitted`, Payload: FeedbackId=603, RecipeId=501, Rating=4, SenderName='Lan'. 3) Theo dõi luồng xử lý tại `NotificationEventProcessor` / `RabbitMqNotificationWorker` (hoặc Importer/EmailDispatcher). 4) Truy vấn lại SQL (`Notifications`, `NotificationRecipients`, `ImportMarkers`) và đối chiếu spy: Kiểm tra thông báo của các tài khoản `Role='ADMIN'` và `EventKey`. 5) Xác nhận hành vi ACK/NACK/DLQ và tính lũy đẳng khi phát lại cùng sự kiện; lưu log đã che PII. |
| 7 | **Dữ liệu để kiểm thử** | RoutingKey: `feedback.submitted`; Seed: Seed Admin 9001 (`Role='ADMIN', IsActive=false` — do `LegacyNotificationImporter` chỉ gán `IsActive=true` cho MEMBER có gói trả phí!); Event: FeedbackId=603, RecipeId=501, Rating=4, SenderName='Lan'. |
| 8 | **Kết quả mong đợi** | Truy vấn `ProcessFeedbackSubmittedAsync` không lọc `IsActive` trên Admin nên Admin 9001 nhận thông báo bình thường! |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationEventProcessor.ProcessFeedbackSubmittedAsync. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 244. NOT-EVENT-0244 — Event feedback.submitted — Loại trừ chính Admin gửi feedback (`UserId == adminId`) không tự thông báo lại cho chính mình [NOT-EVENT-0244]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 244 |
| 2 | **ID/Mã kiểm thử** | NOT-EVENT-0244 |
| 3 | **Tên kiểm thử** | Event feedback.submitted — Loại trừ chính Admin gửi feedback (`UserId == adminId`) không tự thông báo lại cho chính mình [NOT-EVENT-0244] |
| 4 | **Mô tả kiểm thử** | Xác minh `ProcessFeedbackSubmittedAsync` định tuyến phản hồi người dùng về hộp thư Admin: Loại trừ chính Admin gửi feedback (`UserId == adminId`) không tự thông báo lại cho chính mình. |
| 5 | **Môi trường kiểm thử** | Môi trường Integration QA cô lập cho NotificationEventProcessor, RabbitMqNotificationWorker, EmailDispatcher và LegacyNotificationImporter; NotificationDbContext riêng, RabbitMQ broker/channel giả lập theo dõi ExchangeDeclare/QueueDeclare/BasicAck/BasicNack(requeue) và Dead-Letter Queue `jamesthew.notification.dead.queue`; spy cho NotificationsHub, ContestLiveHub, FCM và SMTP; không kết nối dịch vụ ngoài. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và cấu hình dữ liệu nền/stub: Seed Admin 9001 và Admin 9002. 2) Đóng gói payload sự kiện (IntegrationEventEnvelope v1 hoặc legacy JSON) và kích hoạt: RoutingKey=`feedback.submitted`, Payload: FeedbackId=604, UserId=9001, SenderName='Admin 1', RecipeId=501, Rating=5. 3) Theo dõi luồng xử lý tại `NotificationEventProcessor` / `RabbitMqNotificationWorker` (hoặc Importer/EmailDispatcher). 4) Truy vấn lại SQL (`Notifications`, `NotificationRecipients`, `ImportMarkers`) và đối chiếu spy: Kiểm tra thông báo của các tài khoản `Role='ADMIN'` và `EventKey`. 5) Xác nhận hành vi ACK/NACK/DLQ và tính lũy đẳng khi phát lại cùng sự kiện; lưu log đã che PII. |
| 7 | **Dữ liệu để kiểm thử** | RoutingKey: `feedback.submitted`; Seed: Seed Admin 9001 và Admin 9002; Event: FeedbackId=604, UserId=9001, SenderName='Admin 1', RecipeId=501, Rating=5. |
| 8 | **Kết quả mong đợi** | Điều kiện `recipient.UserId != message.UserId.Value` loại Admin 9001; chỉ Admin 9002 nhận thông báo. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationEventProcessor.ProcessFeedbackSubmittedAsync. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 245. NOT-EVENT-0245 — Event feedback.submitted — Khi hệ thống chỉ có 1 Admin và chính Admin đó gửi feedback -> 0 thông báo tạo mới [NOT-EVENT-0245]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 245 |
| 2 | **ID/Mã kiểm thử** | NOT-EVENT-0245 |
| 3 | **Tên kiểm thử** | Event feedback.submitted — Khi hệ thống chỉ có 1 Admin và chính Admin đó gửi feedback -> 0 thông báo tạo mới [NOT-EVENT-0245] |
| 4 | **Mô tả kiểm thử** | Xác minh `ProcessFeedbackSubmittedAsync` định tuyến phản hồi người dùng về hộp thư Admin: Khi hệ thống chỉ có 1 Admin và chính Admin đó gửi feedback -> 0 thông báo tạo mới. |
| 5 | **Môi trường kiểm thử** | Môi trường Integration QA cô lập cho NotificationEventProcessor, RabbitMqNotificationWorker, EmailDispatcher và LegacyNotificationImporter; NotificationDbContext riêng, RabbitMQ broker/channel giả lập theo dõi ExchangeDeclare/QueueDeclare/BasicAck/BasicNack(requeue) và Dead-Letter Queue `jamesthew.notification.dead.queue`; spy cho NotificationsHub, ContestLiveHub, FCM và SMTP; không kết nối dịch vụ ngoài. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và cấu hình dữ liệu nền/stub: Seed duy nhất Admin 9001. 2) Đóng gói payload sự kiện (IntegrationEventEnvelope v1 hoặc legacy JSON) và kích hoạt: RoutingKey=`feedback.submitted`, Payload: FeedbackId=605, UserId=9001, SenderName='Admin 1'. 3) Theo dõi luồng xử lý tại `NotificationEventProcessor` / `RabbitMqNotificationWorker` (hoặc Importer/EmailDispatcher). 4) Truy vấn lại SQL (`Notifications`, `NotificationRecipients`, `ImportMarkers`) và đối chiếu spy: Kiểm tra thông báo của các tài khoản `Role='ADMIN'` và `EventKey`. 5) Xác nhận hành vi ACK/NACK/DLQ và tính lũy đẳng khi phát lại cùng sự kiện; lưu log đã che PII. |
| 7 | **Dữ liệu để kiểm thử** | RoutingKey: `feedback.submitted`; Seed: Seed duy nhất Admin 9001; Event: FeedbackId=605, UserId=9001, SenderName='Admin 1'. |
| 8 | **Kết quả mong đợi** | `adminIds.Count == 0` -> thoát sớm an toàn, 0 bản ghi. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationEventProcessor.ProcessFeedbackSubmittedAsync. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 246. NOT-EVENT-0246 — Event feedback.submitted — Khi bảng NotificationRecipients chưa có tài khoản Admin nào -> thoát sớm không lỗi [NOT-EVENT-0246]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 246 |
| 2 | **ID/Mã kiểm thử** | NOT-EVENT-0246 |
| 3 | **Tên kiểm thử** | Event feedback.submitted — Khi bảng NotificationRecipients chưa có tài khoản Admin nào -> thoát sớm không lỗi [NOT-EVENT-0246] |
| 4 | **Mô tả kiểm thử** | Xác minh `ProcessFeedbackSubmittedAsync` định tuyến phản hồi người dùng về hộp thư Admin: Khi bảng NotificationRecipients chưa có tài khoản Admin nào -> thoát sớm không lỗi. |
| 5 | **Môi trường kiểm thử** | Môi trường Integration QA cô lập cho NotificationEventProcessor, RabbitMqNotificationWorker, EmailDispatcher và LegacyNotificationImporter; NotificationDbContext riêng, RabbitMQ broker/channel giả lập theo dõi ExchangeDeclare/QueueDeclare/BasicAck/BasicNack(requeue) và Dead-Letter Queue `jamesthew.notification.dead.queue`; spy cho NotificationsHub, ContestLiveHub, FCM và SMTP; không kết nối dịch vụ ngoài. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và cấu hình dữ liệu nền/stub: Seed 3 VIP Member, 0 Admin. 2) Đóng gói payload sự kiện (IntegrationEventEnvelope v1 hoặc legacy JSON) và kích hoạt: RoutingKey=`feedback.submitted`, Payload: FeedbackId=606, UserId=2001, SenderName='Member'. 3) Theo dõi luồng xử lý tại `NotificationEventProcessor` / `RabbitMqNotificationWorker` (hoặc Importer/EmailDispatcher). 4) Truy vấn lại SQL (`Notifications`, `NotificationRecipients`, `ImportMarkers`) và đối chiếu spy: Kiểm tra thông báo của các tài khoản `Role='ADMIN'` và `EventKey`. 5) Xác nhận hành vi ACK/NACK/DLQ và tính lũy đẳng khi phát lại cùng sự kiện; lưu log đã che PII. |
| 7 | **Dữ liệu để kiểm thử** | RoutingKey: `feedback.submitted`; Seed: Seed 3 VIP Member, 0 Admin; Event: FeedbackId=606, UserId=2001, SenderName='Member'. |
| 8 | **Kết quả mong đợi** | 0 thông báo được tạo, không gửi nhầm cho Member. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationEventProcessor.ProcessFeedbackSubmittedAsync. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 247. NOT-EVENT-0247 — Event feedback.submitted — Bảo vệ PII: nội dung thông báo phát qua SignalR/FCM không chứa địa chỉ email riêng tư của khách góp ý [NOT-EVENT-0247]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 247 |
| 2 | **ID/Mã kiểm thử** | NOT-EVENT-0247 |
| 3 | **Tên kiểm thử** | Event feedback.submitted — Bảo vệ PII: nội dung thông báo phát qua SignalR/FCM không chứa địa chỉ email riêng tư của khách góp ý [NOT-EVENT-0247] |
| 4 | **Mô tả kiểm thử** | Xác minh `ProcessFeedbackSubmittedAsync` định tuyến phản hồi người dùng về hộp thư Admin: Bảo vệ PII: nội dung thông báo phát qua SignalR/FCM không chứa địa chỉ email riêng tư của khách góp ý. |
| 5 | **Môi trường kiểm thử** | Môi trường Integration QA cô lập cho NotificationEventProcessor, RabbitMqNotificationWorker, EmailDispatcher và LegacyNotificationImporter; NotificationDbContext riêng, RabbitMQ broker/channel giả lập theo dõi ExchangeDeclare/QueueDeclare/BasicAck/BasicNack(requeue) và Dead-Letter Queue `jamesthew.notification.dead.queue`; spy cho NotificationsHub, ContestLiveHub, FCM và SMTP; không kết nối dịch vụ ngoài. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và cấu hình dữ liệu nền/stub: Seed Admin 9001. 2) Đóng gói payload sự kiện (IntegrationEventEnvelope v1 hoặc legacy JSON) và kích hoạt: RoutingKey=`feedback.submitted`, Payload: FeedbackId=607, UserId=null, SenderName='Guest QA', RecipeId=null. 3) Theo dõi luồng xử lý tại `NotificationEventProcessor` / `RabbitMqNotificationWorker` (hoặc Importer/EmailDispatcher). 4) Truy vấn lại SQL (`Notifications`, `NotificationRecipients`, `ImportMarkers`) và đối chiếu spy: Kiểm tra thông báo của các tài khoản `Role='ADMIN'` và `EventKey`. 5) Xác nhận hành vi ACK/NACK/DLQ và tính lũy đẳng khi phát lại cùng sự kiện; lưu log đã che PII. |
| 7 | **Dữ liệu để kiểm thử** | RoutingKey: `feedback.submitted`; Seed: Seed Admin 9001; Event: FeedbackId=607, UserId=null, SenderName='Guest QA', RecipeId=null. |
| 8 | **Kết quả mong đợi** | Title và Message chỉ dùng `SenderName` và `Rating`, không tiết lộ email cá nhân. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationEventProcessor.ProcessFeedbackSubmittedAsync. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 248. NOT-EVENT-0248 — Event feedback.submitted — Khử trùng lặp khi sự kiện `feedback.submitted` cùng FeedbackId bị phát lại [NOT-EVENT-0248]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 248 |
| 2 | **ID/Mã kiểm thử** | NOT-EVENT-0248 |
| 3 | **Tên kiểm thử** | Event feedback.submitted — Khử trùng lặp khi sự kiện `feedback.submitted` cùng FeedbackId bị phát lại [NOT-EVENT-0248] |
| 4 | **Mô tả kiểm thử** | Xác minh `ProcessFeedbackSubmittedAsync` định tuyến phản hồi người dùng về hộp thư Admin: Khử trùng lặp khi sự kiện `feedback.submitted` cùng FeedbackId bị phát lại. |
| 5 | **Môi trường kiểm thử** | Môi trường Integration QA cô lập cho NotificationEventProcessor, RabbitMqNotificationWorker, EmailDispatcher và LegacyNotificationImporter; NotificationDbContext riêng, RabbitMQ broker/channel giả lập theo dõi ExchangeDeclare/QueueDeclare/BasicAck/BasicNack(requeue) và Dead-Letter Queue `jamesthew.notification.dead.queue`; spy cho NotificationsHub, ContestLiveHub, FCM và SMTP; không kết nối dịch vụ ngoài. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và cấu hình dữ liệu nền/stub: Seed Admin 9001 và 9002. 2) Đóng gói payload sự kiện (IntegrationEventEnvelope v1 hoặc legacy JSON) và kích hoạt: RoutingKey=`feedback.submitted`, Payload: Phát 2 lần `FeedbackId=608`. 3) Theo dõi luồng xử lý tại `NotificationEventProcessor` / `RabbitMqNotificationWorker` (hoặc Importer/EmailDispatcher). 4) Truy vấn lại SQL (`Notifications`, `NotificationRecipients`, `ImportMarkers`) và đối chiếu spy: Kiểm tra thông báo của các tài khoản `Role='ADMIN'` và `EventKey`. 5) Xác nhận hành vi ACK/NACK/DLQ và tính lũy đẳng khi phát lại cùng sự kiện; lưu log đã che PII. |
| 7 | **Dữ liệu để kiểm thử** | RoutingKey: `feedback.submitted`; Seed: Seed Admin 9001 và 9002; Event: Phát 2 lần `FeedbackId=608`. |
| 8 | **Kết quả mong đợi** | `EventKey='feedback.submitted:608:admin:{adminId}'` chặn hoàn toàn lần phát lặp. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationEventProcessor.ProcessFeedbackSubmittedAsync. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 249. NOT-EVENT-0249 — Event feedback.submitted — Đánh giá công thức nhưng không chấm sao (`RecipeId=501, Rating=null`) -> tiêu đề review công thức nhưng không hiển thị `/5 stars` [NOT-EVENT-0249]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 249 |
| 2 | **ID/Mã kiểm thử** | NOT-EVENT-0249 |
| 3 | **Tên kiểm thử** | Event feedback.submitted — Đánh giá công thức nhưng không chấm sao (`RecipeId=501, Rating=null`) -> tiêu đề review công thức nhưng không hiển thị `/5 stars` [NOT-EVENT-0249] |
| 4 | **Mô tả kiểm thử** | Xác minh `ProcessFeedbackSubmittedAsync` định tuyến phản hồi người dùng về hộp thư Admin: Đánh giá công thức nhưng không chấm sao (`RecipeId=501, Rating=null`) -> tiêu đề review công thức nhưng không hiển thị `/5 stars`. |
| 5 | **Môi trường kiểm thử** | Môi trường Integration QA cô lập cho NotificationEventProcessor, RabbitMqNotificationWorker, EmailDispatcher và LegacyNotificationImporter; NotificationDbContext riêng, RabbitMQ broker/channel giả lập theo dõi ExchangeDeclare/QueueDeclare/BasicAck/BasicNack(requeue) và Dead-Letter Queue `jamesthew.notification.dead.queue`; spy cho NotificationsHub, ContestLiveHub, FCM và SMTP; không kết nối dịch vụ ngoài. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và cấu hình dữ liệu nền/stub: Seed Admin 9001. 2) Đóng gói payload sự kiện (IntegrationEventEnvelope v1 hoặc legacy JSON) và kích hoạt: RoutingKey=`feedback.submitted`, Payload: FeedbackId=609, RecipeId=501, Rating=null, SenderName='Huy'. 3) Theo dõi luồng xử lý tại `NotificationEventProcessor` / `RabbitMqNotificationWorker` (hoặc Importer/EmailDispatcher). 4) Truy vấn lại SQL (`Notifications`, `NotificationRecipients`, `ImportMarkers`) và đối chiếu spy: Kiểm tra thông báo của các tài khoản `Role='ADMIN'` và `EventKey`. 5) Xác nhận hành vi ACK/NACK/DLQ và tính lũy đẳng khi phát lại cùng sự kiện; lưu log đã che PII. |
| 7 | **Dữ liệu để kiểm thử** | RoutingKey: `feedback.submitted`; Seed: Seed Admin 9001; Event: FeedbackId=609, RecipeId=501, Rating=null, SenderName='Huy'. |
| 8 | **Kết quả mong đợi** | Title là `'New recipe review received'`, Message là `'Huy submitted new feedback.'`, `TargetUrl='/recipes/501'`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationEventProcessor.ProcessFeedbackSubmittedAsync. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 250. NOT-EVENT-0250 — Event feedback.submitted — Góp ý chung có chấm sao (`RecipeId=null, Rating=3`) -> tiêu đề site feedback kèm `(3/5 stars)` và dẫn về `/admin` [NOT-EVENT-0250]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 250 |
| 2 | **ID/Mã kiểm thử** | NOT-EVENT-0250 |
| 3 | **Tên kiểm thử** | Event feedback.submitted — Góp ý chung có chấm sao (`RecipeId=null, Rating=3`) -> tiêu đề site feedback kèm `(3/5 stars)` và dẫn về `/admin` [NOT-EVENT-0250] |
| 4 | **Mô tả kiểm thử** | Xác minh `ProcessFeedbackSubmittedAsync` định tuyến phản hồi người dùng về hộp thư Admin: Góp ý chung có chấm sao (`RecipeId=null, Rating=3`) -> tiêu đề site feedback kèm `(3/5 stars)` và dẫn về `/admin`. |
| 5 | **Môi trường kiểm thử** | Môi trường Integration QA cô lập cho NotificationEventProcessor, RabbitMqNotificationWorker, EmailDispatcher và LegacyNotificationImporter; NotificationDbContext riêng, RabbitMQ broker/channel giả lập theo dõi ExchangeDeclare/QueueDeclare/BasicAck/BasicNack(requeue) và Dead-Letter Queue `jamesthew.notification.dead.queue`; spy cho NotificationsHub, ContestLiveHub, FCM và SMTP; không kết nối dịch vụ ngoài. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và cấu hình dữ liệu nền/stub: Seed Admin 9001. 2) Đóng gói payload sự kiện (IntegrationEventEnvelope v1 hoặc legacy JSON) và kích hoạt: RoutingKey=`feedback.submitted`, Payload: FeedbackId=610, RecipeId=null, Rating=3, SenderName='Huy'. 3) Theo dõi luồng xử lý tại `NotificationEventProcessor` / `RabbitMqNotificationWorker` (hoặc Importer/EmailDispatcher). 4) Truy vấn lại SQL (`Notifications`, `NotificationRecipients`, `ImportMarkers`) và đối chiếu spy: Kiểm tra thông báo của các tài khoản `Role='ADMIN'` và `EventKey`. 5) Xác nhận hành vi ACK/NACK/DLQ và tính lũy đẳng khi phát lại cùng sự kiện; lưu log đã che PII. |
| 7 | **Dữ liệu để kiểm thử** | RoutingKey: `feedback.submitted`; Seed: Seed Admin 9001; Event: FeedbackId=610, RecipeId=null, Rating=3, SenderName='Huy'. |
| 8 | **Kết quả mong đợi** | Title là `'New site feedback received'`, Message là `'Huy submitted new feedback (3/5 stars).'`, `TargetUrl='/admin'`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationEventProcessor.ProcessFeedbackSubmittedAsync. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 251. NOT-EVENT-0251 — Event feedback.submitted — Biến thể sự kiện feedback #1 (RecipeId=501, Rating=2) [NOT-EVENT-0251]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 251 |
| 2 | **ID/Mã kiểm thử** | NOT-EVENT-0251 |
| 3 | **Tên kiểm thử** | Event feedback.submitted — Biến thể sự kiện feedback #1 (RecipeId=501, Rating=2) [NOT-EVENT-0251] |
| 4 | **Mô tả kiểm thử** | Xác minh `ProcessFeedbackSubmittedAsync` định tuyến phản hồi người dùng về hộp thư Admin: Biến thể sự kiện feedback #1 (RecipeId=501, Rating=2). |
| 5 | **Môi trường kiểm thử** | Môi trường Integration QA cô lập cho NotificationEventProcessor, RabbitMqNotificationWorker, EmailDispatcher và LegacyNotificationImporter; NotificationDbContext riêng, RabbitMQ broker/channel giả lập theo dõi ExchangeDeclare/QueueDeclare/BasicAck/BasicNack(requeue) và Dead-Letter Queue `jamesthew.notification.dead.queue`; spy cho NotificationsHub, ContestLiveHub, FCM và SMTP; không kết nối dịch vụ ngoài. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và cấu hình dữ liệu nền/stub: Seed Admin 9001 + Member 2001. 2) Đóng gói payload sự kiện (IntegrationEventEnvelope v1 hoặc legacy JSON) và kích hoạt: RoutingKey=`feedback.submitted`, Payload: Envelope v1: FeedbackId=621, RecipeId=501, Rating=2, UserId=2001, SenderName='User 1'. 3) Theo dõi luồng xử lý tại `NotificationEventProcessor` / `RabbitMqNotificationWorker` (hoặc Importer/EmailDispatcher). 4) Truy vấn lại SQL (`Notifications`, `NotificationRecipients`, `ImportMarkers`) và đối chiếu spy: Kiểm tra thông báo của các tài khoản `Role='ADMIN'` và `EventKey`. 5) Xác nhận hành vi ACK/NACK/DLQ và tính lũy đẳng khi phát lại cùng sự kiện; lưu log đã che PII. |
| 7 | **Dữ liệu để kiểm thử** | RoutingKey: `feedback.submitted`; Seed: Seed Admin 9001 + Member 2001; Event: Envelope v1: FeedbackId=621, RecipeId=501, Rating=2, UserId=2001, SenderName='User 1'. |
| 8 | **Kết quả mong đợi** | Admin 9001 nhận 1 thông báo với `EventKey='feedback.submitted:621:admin:9001'`, `TargetUrl='/recipes/501'`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationEventProcessor.ProcessFeedbackSubmittedAsync. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 252. NOT-EVENT-0252 — Event feedback.submitted — Biến thể sự kiện feedback #2 (RecipeId=None, Rating=3) [NOT-EVENT-0252]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 252 |
| 2 | **ID/Mã kiểm thử** | NOT-EVENT-0252 |
| 3 | **Tên kiểm thử** | Event feedback.submitted — Biến thể sự kiện feedback #2 (RecipeId=None, Rating=3) [NOT-EVENT-0252] |
| 4 | **Mô tả kiểm thử** | Xác minh `ProcessFeedbackSubmittedAsync` định tuyến phản hồi người dùng về hộp thư Admin: Biến thể sự kiện feedback #2 (RecipeId=None, Rating=3). |
| 5 | **Môi trường kiểm thử** | Môi trường Integration QA cô lập cho NotificationEventProcessor, RabbitMqNotificationWorker, EmailDispatcher và LegacyNotificationImporter; NotificationDbContext riêng, RabbitMQ broker/channel giả lập theo dõi ExchangeDeclare/QueueDeclare/BasicAck/BasicNack(requeue) và Dead-Letter Queue `jamesthew.notification.dead.queue`; spy cho NotificationsHub, ContestLiveHub, FCM và SMTP; không kết nối dịch vụ ngoài. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và cấu hình dữ liệu nền/stub: Seed Admin 9001 + Member 2001. 2) Đóng gói payload sự kiện (IntegrationEventEnvelope v1 hoặc legacy JSON) và kích hoạt: RoutingKey=`feedback.submitted`, Payload: Envelope v1: FeedbackId=622, RecipeId=None, Rating=3, UserId=null, SenderName='User 2'. 3) Theo dõi luồng xử lý tại `NotificationEventProcessor` / `RabbitMqNotificationWorker` (hoặc Importer/EmailDispatcher). 4) Truy vấn lại SQL (`Notifications`, `NotificationRecipients`, `ImportMarkers`) và đối chiếu spy: Kiểm tra thông báo của các tài khoản `Role='ADMIN'` và `EventKey`. 5) Xác nhận hành vi ACK/NACK/DLQ và tính lũy đẳng khi phát lại cùng sự kiện; lưu log đã che PII. |
| 7 | **Dữ liệu để kiểm thử** | RoutingKey: `feedback.submitted`; Seed: Seed Admin 9001 + Member 2001; Event: Envelope v1: FeedbackId=622, RecipeId=None, Rating=3, UserId=null, SenderName='User 2'. |
| 8 | **Kết quả mong đợi** | Admin 9001 nhận 1 thông báo với `EventKey='feedback.submitted:622:admin:9001'`, `TargetUrl='/admin'`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationEventProcessor.ProcessFeedbackSubmittedAsync. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 253. NOT-EVENT-0253 — Event feedback.submitted — Biến thể sự kiện feedback #3 (RecipeId=503, Rating=4) [NOT-EVENT-0253]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 253 |
| 2 | **ID/Mã kiểm thử** | NOT-EVENT-0253 |
| 3 | **Tên kiểm thử** | Event feedback.submitted — Biến thể sự kiện feedback #3 (RecipeId=503, Rating=4) [NOT-EVENT-0253] |
| 4 | **Mô tả kiểm thử** | Xác minh `ProcessFeedbackSubmittedAsync` định tuyến phản hồi người dùng về hộp thư Admin: Biến thể sự kiện feedback #3 (RecipeId=503, Rating=4). |
| 5 | **Môi trường kiểm thử** | Môi trường Integration QA cô lập cho NotificationEventProcessor, RabbitMqNotificationWorker, EmailDispatcher và LegacyNotificationImporter; NotificationDbContext riêng, RabbitMQ broker/channel giả lập theo dõi ExchangeDeclare/QueueDeclare/BasicAck/BasicNack(requeue) và Dead-Letter Queue `jamesthew.notification.dead.queue`; spy cho NotificationsHub, ContestLiveHub, FCM và SMTP; không kết nối dịch vụ ngoài. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và cấu hình dữ liệu nền/stub: Seed Admin 9001 + Member 2001. 2) Đóng gói payload sự kiện (IntegrationEventEnvelope v1 hoặc legacy JSON) và kích hoạt: RoutingKey=`feedback.submitted`, Payload: Envelope v1: FeedbackId=623, RecipeId=503, Rating=4, UserId=2001, SenderName='User 3'. 3) Theo dõi luồng xử lý tại `NotificationEventProcessor` / `RabbitMqNotificationWorker` (hoặc Importer/EmailDispatcher). 4) Truy vấn lại SQL (`Notifications`, `NotificationRecipients`, `ImportMarkers`) và đối chiếu spy: Kiểm tra thông báo của các tài khoản `Role='ADMIN'` và `EventKey`. 5) Xác nhận hành vi ACK/NACK/DLQ và tính lũy đẳng khi phát lại cùng sự kiện; lưu log đã che PII. |
| 7 | **Dữ liệu để kiểm thử** | RoutingKey: `feedback.submitted`; Seed: Seed Admin 9001 + Member 2001; Event: Envelope v1: FeedbackId=623, RecipeId=503, Rating=4, UserId=2001, SenderName='User 3'. |
| 8 | **Kết quả mong đợi** | Admin 9001 nhận 1 thông báo với `EventKey='feedback.submitted:623:admin:9001'`, `TargetUrl='/recipes/503'`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationEventProcessor.ProcessFeedbackSubmittedAsync. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 254. NOT-EVENT-0254 — Event feedback.submitted — Biến thể sự kiện feedback #4 (RecipeId=None, Rating=5) [NOT-EVENT-0254]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 254 |
| 2 | **ID/Mã kiểm thử** | NOT-EVENT-0254 |
| 3 | **Tên kiểm thử** | Event feedback.submitted — Biến thể sự kiện feedback #4 (RecipeId=None, Rating=5) [NOT-EVENT-0254] |
| 4 | **Mô tả kiểm thử** | Xác minh `ProcessFeedbackSubmittedAsync` định tuyến phản hồi người dùng về hộp thư Admin: Biến thể sự kiện feedback #4 (RecipeId=None, Rating=5). |
| 5 | **Môi trường kiểm thử** | Môi trường Integration QA cô lập cho NotificationEventProcessor, RabbitMqNotificationWorker, EmailDispatcher và LegacyNotificationImporter; NotificationDbContext riêng, RabbitMQ broker/channel giả lập theo dõi ExchangeDeclare/QueueDeclare/BasicAck/BasicNack(requeue) và Dead-Letter Queue `jamesthew.notification.dead.queue`; spy cho NotificationsHub, ContestLiveHub, FCM và SMTP; không kết nối dịch vụ ngoài. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và cấu hình dữ liệu nền/stub: Seed Admin 9001 + Member 2001. 2) Đóng gói payload sự kiện (IntegrationEventEnvelope v1 hoặc legacy JSON) và kích hoạt: RoutingKey=`feedback.submitted`, Payload: Envelope v1: FeedbackId=624, RecipeId=None, Rating=5, UserId=null, SenderName='User 4'. 3) Theo dõi luồng xử lý tại `NotificationEventProcessor` / `RabbitMqNotificationWorker` (hoặc Importer/EmailDispatcher). 4) Truy vấn lại SQL (`Notifications`, `NotificationRecipients`, `ImportMarkers`) và đối chiếu spy: Kiểm tra thông báo của các tài khoản `Role='ADMIN'` và `EventKey`. 5) Xác nhận hành vi ACK/NACK/DLQ và tính lũy đẳng khi phát lại cùng sự kiện; lưu log đã che PII. |
| 7 | **Dữ liệu để kiểm thử** | RoutingKey: `feedback.submitted`; Seed: Seed Admin 9001 + Member 2001; Event: Envelope v1: FeedbackId=624, RecipeId=None, Rating=5, UserId=null, SenderName='User 4'. |
| 8 | **Kết quả mong đợi** | Admin 9001 nhận 1 thông báo với `EventKey='feedback.submitted:624:admin:9001'`, `TargetUrl='/admin'`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationEventProcessor.ProcessFeedbackSubmittedAsync. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 255. NOT-EVENT-0255 — Event feedback.submitted — Biến thể sự kiện feedback #5 (RecipeId=505, Rating=1) [NOT-EVENT-0255]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 255 |
| 2 | **ID/Mã kiểm thử** | NOT-EVENT-0255 |
| 3 | **Tên kiểm thử** | Event feedback.submitted — Biến thể sự kiện feedback #5 (RecipeId=505, Rating=1) [NOT-EVENT-0255] |
| 4 | **Mô tả kiểm thử** | Xác minh `ProcessFeedbackSubmittedAsync` định tuyến phản hồi người dùng về hộp thư Admin: Biến thể sự kiện feedback #5 (RecipeId=505, Rating=1). |
| 5 | **Môi trường kiểm thử** | Môi trường Integration QA cô lập cho NotificationEventProcessor, RabbitMqNotificationWorker, EmailDispatcher và LegacyNotificationImporter; NotificationDbContext riêng, RabbitMQ broker/channel giả lập theo dõi ExchangeDeclare/QueueDeclare/BasicAck/BasicNack(requeue) và Dead-Letter Queue `jamesthew.notification.dead.queue`; spy cho NotificationsHub, ContestLiveHub, FCM và SMTP; không kết nối dịch vụ ngoài. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và cấu hình dữ liệu nền/stub: Seed Admin 9001 + Member 2001. 2) Đóng gói payload sự kiện (IntegrationEventEnvelope v1 hoặc legacy JSON) và kích hoạt: RoutingKey=`feedback.submitted`, Payload: Envelope v1: FeedbackId=625, RecipeId=505, Rating=1, UserId=2001, SenderName='User 5'. 3) Theo dõi luồng xử lý tại `NotificationEventProcessor` / `RabbitMqNotificationWorker` (hoặc Importer/EmailDispatcher). 4) Truy vấn lại SQL (`Notifications`, `NotificationRecipients`, `ImportMarkers`) và đối chiếu spy: Kiểm tra thông báo của các tài khoản `Role='ADMIN'` và `EventKey`. 5) Xác nhận hành vi ACK/NACK/DLQ và tính lũy đẳng khi phát lại cùng sự kiện; lưu log đã che PII. |
| 7 | **Dữ liệu để kiểm thử** | RoutingKey: `feedback.submitted`; Seed: Seed Admin 9001 + Member 2001; Event: Envelope v1: FeedbackId=625, RecipeId=505, Rating=1, UserId=2001, SenderName='User 5'. |
| 8 | **Kết quả mong đợi** | Admin 9001 nhận 1 thông báo với `EventKey='feedback.submitted:625:admin:9001'`, `TargetUrl='/recipes/505'`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationEventProcessor.ProcessFeedbackSubmittedAsync. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 256. NOT-EVENT-0256 — Event feedback.submitted — Biến thể sự kiện feedback #6 (RecipeId=None, Rating=None) [NOT-EVENT-0256]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 256 |
| 2 | **ID/Mã kiểm thử** | NOT-EVENT-0256 |
| 3 | **Tên kiểm thử** | Event feedback.submitted — Biến thể sự kiện feedback #6 (RecipeId=None, Rating=None) [NOT-EVENT-0256] |
| 4 | **Mô tả kiểm thử** | Xác minh `ProcessFeedbackSubmittedAsync` định tuyến phản hồi người dùng về hộp thư Admin: Biến thể sự kiện feedback #6 (RecipeId=None, Rating=None). |
| 5 | **Môi trường kiểm thử** | Môi trường Integration QA cô lập cho NotificationEventProcessor, RabbitMqNotificationWorker, EmailDispatcher và LegacyNotificationImporter; NotificationDbContext riêng, RabbitMQ broker/channel giả lập theo dõi ExchangeDeclare/QueueDeclare/BasicAck/BasicNack(requeue) và Dead-Letter Queue `jamesthew.notification.dead.queue`; spy cho NotificationsHub, ContestLiveHub, FCM và SMTP; không kết nối dịch vụ ngoài. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và cấu hình dữ liệu nền/stub: Seed Admin 9001 + Member 2001. 2) Đóng gói payload sự kiện (IntegrationEventEnvelope v1 hoặc legacy JSON) và kích hoạt: RoutingKey=`feedback.submitted`, Payload: Envelope v1: FeedbackId=626, RecipeId=None, Rating=None, UserId=null, SenderName='User 6'. 3) Theo dõi luồng xử lý tại `NotificationEventProcessor` / `RabbitMqNotificationWorker` (hoặc Importer/EmailDispatcher). 4) Truy vấn lại SQL (`Notifications`, `NotificationRecipients`, `ImportMarkers`) và đối chiếu spy: Kiểm tra thông báo của các tài khoản `Role='ADMIN'` và `EventKey`. 5) Xác nhận hành vi ACK/NACK/DLQ và tính lũy đẳng khi phát lại cùng sự kiện; lưu log đã che PII. |
| 7 | **Dữ liệu để kiểm thử** | RoutingKey: `feedback.submitted`; Seed: Seed Admin 9001 + Member 2001; Event: Envelope v1: FeedbackId=626, RecipeId=None, Rating=None, UserId=null, SenderName='User 6'. |
| 8 | **Kết quả mong đợi** | Admin 9001 nhận 1 thông báo với `EventKey='feedback.submitted:626:admin:9001'`, `TargetUrl='/admin'`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationEventProcessor.ProcessFeedbackSubmittedAsync. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 257. NOT-EVENT-0257 — Event feedback.submitted — Biến thể sự kiện feedback #7 (RecipeId=507, Rating=3) [NOT-EVENT-0257]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 257 |
| 2 | **ID/Mã kiểm thử** | NOT-EVENT-0257 |
| 3 | **Tên kiểm thử** | Event feedback.submitted — Biến thể sự kiện feedback #7 (RecipeId=507, Rating=3) [NOT-EVENT-0257] |
| 4 | **Mô tả kiểm thử** | Xác minh `ProcessFeedbackSubmittedAsync` định tuyến phản hồi người dùng về hộp thư Admin: Biến thể sự kiện feedback #7 (RecipeId=507, Rating=3). |
| 5 | **Môi trường kiểm thử** | Môi trường Integration QA cô lập cho NotificationEventProcessor, RabbitMqNotificationWorker, EmailDispatcher và LegacyNotificationImporter; NotificationDbContext riêng, RabbitMQ broker/channel giả lập theo dõi ExchangeDeclare/QueueDeclare/BasicAck/BasicNack(requeue) và Dead-Letter Queue `jamesthew.notification.dead.queue`; spy cho NotificationsHub, ContestLiveHub, FCM và SMTP; không kết nối dịch vụ ngoài. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và cấu hình dữ liệu nền/stub: Seed Admin 9001 + Member 2001. 2) Đóng gói payload sự kiện (IntegrationEventEnvelope v1 hoặc legacy JSON) và kích hoạt: RoutingKey=`feedback.submitted`, Payload: Envelope v1: FeedbackId=627, RecipeId=507, Rating=3, UserId=2001, SenderName='User 7'. 3) Theo dõi luồng xử lý tại `NotificationEventProcessor` / `RabbitMqNotificationWorker` (hoặc Importer/EmailDispatcher). 4) Truy vấn lại SQL (`Notifications`, `NotificationRecipients`, `ImportMarkers`) và đối chiếu spy: Kiểm tra thông báo của các tài khoản `Role='ADMIN'` và `EventKey`. 5) Xác nhận hành vi ACK/NACK/DLQ và tính lũy đẳng khi phát lại cùng sự kiện; lưu log đã che PII. |
| 7 | **Dữ liệu để kiểm thử** | RoutingKey: `feedback.submitted`; Seed: Seed Admin 9001 + Member 2001; Event: Envelope v1: FeedbackId=627, RecipeId=507, Rating=3, UserId=2001, SenderName='User 7'. |
| 8 | **Kết quả mong đợi** | Admin 9001 nhận 1 thông báo với `EventKey='feedback.submitted:627:admin:9001'`, `TargetUrl='/recipes/507'`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationEventProcessor.ProcessFeedbackSubmittedAsync. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 258. NOT-EVENT-0258 — Event feedback.submitted — Biến thể sự kiện feedback #8 (RecipeId=None, Rating=4) [NOT-EVENT-0258]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 258 |
| 2 | **ID/Mã kiểm thử** | NOT-EVENT-0258 |
| 3 | **Tên kiểm thử** | Event feedback.submitted — Biến thể sự kiện feedback #8 (RecipeId=None, Rating=4) [NOT-EVENT-0258] |
| 4 | **Mô tả kiểm thử** | Xác minh `ProcessFeedbackSubmittedAsync` định tuyến phản hồi người dùng về hộp thư Admin: Biến thể sự kiện feedback #8 (RecipeId=None, Rating=4). |
| 5 | **Môi trường kiểm thử** | Môi trường Integration QA cô lập cho NotificationEventProcessor, RabbitMqNotificationWorker, EmailDispatcher và LegacyNotificationImporter; NotificationDbContext riêng, RabbitMQ broker/channel giả lập theo dõi ExchangeDeclare/QueueDeclare/BasicAck/BasicNack(requeue) và Dead-Letter Queue `jamesthew.notification.dead.queue`; spy cho NotificationsHub, ContestLiveHub, FCM và SMTP; không kết nối dịch vụ ngoài. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và cấu hình dữ liệu nền/stub: Seed Admin 9001 + Member 2001. 2) Đóng gói payload sự kiện (IntegrationEventEnvelope v1 hoặc legacy JSON) và kích hoạt: RoutingKey=`feedback.submitted`, Payload: Envelope v1: FeedbackId=628, RecipeId=None, Rating=4, UserId=null, SenderName='User 8'. 3) Theo dõi luồng xử lý tại `NotificationEventProcessor` / `RabbitMqNotificationWorker` (hoặc Importer/EmailDispatcher). 4) Truy vấn lại SQL (`Notifications`, `NotificationRecipients`, `ImportMarkers`) và đối chiếu spy: Kiểm tra thông báo của các tài khoản `Role='ADMIN'` và `EventKey`. 5) Xác nhận hành vi ACK/NACK/DLQ và tính lũy đẳng khi phát lại cùng sự kiện; lưu log đã che PII. |
| 7 | **Dữ liệu để kiểm thử** | RoutingKey: `feedback.submitted`; Seed: Seed Admin 9001 + Member 2001; Event: Envelope v1: FeedbackId=628, RecipeId=None, Rating=4, UserId=null, SenderName='User 8'. |
| 8 | **Kết quả mong đợi** | Admin 9001 nhận 1 thông báo với `EventKey='feedback.submitted:628:admin:9001'`, `TargetUrl='/admin'`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationEventProcessor.ProcessFeedbackSubmittedAsync. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 259. NOT-EVENT-0259 — Event feedback.submitted — Biến thể sự kiện feedback #9 (RecipeId=509, Rating=5) [NOT-EVENT-0259]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 259 |
| 2 | **ID/Mã kiểm thử** | NOT-EVENT-0259 |
| 3 | **Tên kiểm thử** | Event feedback.submitted — Biến thể sự kiện feedback #9 (RecipeId=509, Rating=5) [NOT-EVENT-0259] |
| 4 | **Mô tả kiểm thử** | Xác minh `ProcessFeedbackSubmittedAsync` định tuyến phản hồi người dùng về hộp thư Admin: Biến thể sự kiện feedback #9 (RecipeId=509, Rating=5). |
| 5 | **Môi trường kiểm thử** | Môi trường Integration QA cô lập cho NotificationEventProcessor, RabbitMqNotificationWorker, EmailDispatcher và LegacyNotificationImporter; NotificationDbContext riêng, RabbitMQ broker/channel giả lập theo dõi ExchangeDeclare/QueueDeclare/BasicAck/BasicNack(requeue) và Dead-Letter Queue `jamesthew.notification.dead.queue`; spy cho NotificationsHub, ContestLiveHub, FCM và SMTP; không kết nối dịch vụ ngoài. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và cấu hình dữ liệu nền/stub: Seed Admin 9001 + Member 2001. 2) Đóng gói payload sự kiện (IntegrationEventEnvelope v1 hoặc legacy JSON) và kích hoạt: RoutingKey=`feedback.submitted`, Payload: Envelope v1: FeedbackId=629, RecipeId=509, Rating=5, UserId=2001, SenderName='User 9'. 3) Theo dõi luồng xử lý tại `NotificationEventProcessor` / `RabbitMqNotificationWorker` (hoặc Importer/EmailDispatcher). 4) Truy vấn lại SQL (`Notifications`, `NotificationRecipients`, `ImportMarkers`) và đối chiếu spy: Kiểm tra thông báo của các tài khoản `Role='ADMIN'` và `EventKey`. 5) Xác nhận hành vi ACK/NACK/DLQ và tính lũy đẳng khi phát lại cùng sự kiện; lưu log đã che PII. |
| 7 | **Dữ liệu để kiểm thử** | RoutingKey: `feedback.submitted`; Seed: Seed Admin 9001 + Member 2001; Event: Envelope v1: FeedbackId=629, RecipeId=509, Rating=5, UserId=2001, SenderName='User 9'. |
| 8 | **Kết quả mong đợi** | Admin 9001 nhận 1 thông báo với `EventKey='feedback.submitted:629:admin:9001'`, `TargetUrl='/recipes/509'`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationEventProcessor.ProcessFeedbackSubmittedAsync. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 260. NOT-EVENT-0260 — Event feedback.submitted — Biến thể sự kiện feedback #10 (RecipeId=None, Rating=1) [NOT-EVENT-0260]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 260 |
| 2 | **ID/Mã kiểm thử** | NOT-EVENT-0260 |
| 3 | **Tên kiểm thử** | Event feedback.submitted — Biến thể sự kiện feedback #10 (RecipeId=None, Rating=1) [NOT-EVENT-0260] |
| 4 | **Mô tả kiểm thử** | Xác minh `ProcessFeedbackSubmittedAsync` định tuyến phản hồi người dùng về hộp thư Admin: Biến thể sự kiện feedback #10 (RecipeId=None, Rating=1). |
| 5 | **Môi trường kiểm thử** | Môi trường Integration QA cô lập cho NotificationEventProcessor, RabbitMqNotificationWorker, EmailDispatcher và LegacyNotificationImporter; NotificationDbContext riêng, RabbitMQ broker/channel giả lập theo dõi ExchangeDeclare/QueueDeclare/BasicAck/BasicNack(requeue) và Dead-Letter Queue `jamesthew.notification.dead.queue`; spy cho NotificationsHub, ContestLiveHub, FCM và SMTP; không kết nối dịch vụ ngoài. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và cấu hình dữ liệu nền/stub: Seed Admin 9001 + Member 2001. 2) Đóng gói payload sự kiện (IntegrationEventEnvelope v1 hoặc legacy JSON) và kích hoạt: RoutingKey=`feedback.submitted`, Payload: Envelope v1: FeedbackId=630, RecipeId=None, Rating=1, UserId=null, SenderName='User 10'. 3) Theo dõi luồng xử lý tại `NotificationEventProcessor` / `RabbitMqNotificationWorker` (hoặc Importer/EmailDispatcher). 4) Truy vấn lại SQL (`Notifications`, `NotificationRecipients`, `ImportMarkers`) và đối chiếu spy: Kiểm tra thông báo của các tài khoản `Role='ADMIN'` và `EventKey`. 5) Xác nhận hành vi ACK/NACK/DLQ và tính lũy đẳng khi phát lại cùng sự kiện; lưu log đã che PII. |
| 7 | **Dữ liệu để kiểm thử** | RoutingKey: `feedback.submitted`; Seed: Seed Admin 9001 + Member 2001; Event: Envelope v1: FeedbackId=630, RecipeId=None, Rating=1, UserId=null, SenderName='User 10'. |
| 8 | **Kết quả mong đợi** | Admin 9001 nhận 1 thông báo với `EventKey='feedback.submitted:630:admin:9001'`, `TargetUrl='/admin'`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationEventProcessor.ProcessFeedbackSubmittedAsync. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 261. NOT-EVENT-0261 — Event feedback.submitted — Biến thể sự kiện feedback #11 (RecipeId=511, Rating=2) [NOT-EVENT-0261]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 261 |
| 2 | **ID/Mã kiểm thử** | NOT-EVENT-0261 |
| 3 | **Tên kiểm thử** | Event feedback.submitted — Biến thể sự kiện feedback #11 (RecipeId=511, Rating=2) [NOT-EVENT-0261] |
| 4 | **Mô tả kiểm thử** | Xác minh `ProcessFeedbackSubmittedAsync` định tuyến phản hồi người dùng về hộp thư Admin: Biến thể sự kiện feedback #11 (RecipeId=511, Rating=2). |
| 5 | **Môi trường kiểm thử** | Môi trường Integration QA cô lập cho NotificationEventProcessor, RabbitMqNotificationWorker, EmailDispatcher và LegacyNotificationImporter; NotificationDbContext riêng, RabbitMQ broker/channel giả lập theo dõi ExchangeDeclare/QueueDeclare/BasicAck/BasicNack(requeue) và Dead-Letter Queue `jamesthew.notification.dead.queue`; spy cho NotificationsHub, ContestLiveHub, FCM và SMTP; không kết nối dịch vụ ngoài. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và cấu hình dữ liệu nền/stub: Seed Admin 9001 + Member 2001. 2) Đóng gói payload sự kiện (IntegrationEventEnvelope v1 hoặc legacy JSON) và kích hoạt: RoutingKey=`feedback.submitted`, Payload: Envelope v1: FeedbackId=631, RecipeId=511, Rating=2, UserId=2001, SenderName='User 11'. 3) Theo dõi luồng xử lý tại `NotificationEventProcessor` / `RabbitMqNotificationWorker` (hoặc Importer/EmailDispatcher). 4) Truy vấn lại SQL (`Notifications`, `NotificationRecipients`, `ImportMarkers`) và đối chiếu spy: Kiểm tra thông báo của các tài khoản `Role='ADMIN'` và `EventKey`. 5) Xác nhận hành vi ACK/NACK/DLQ và tính lũy đẳng khi phát lại cùng sự kiện; lưu log đã che PII. |
| 7 | **Dữ liệu để kiểm thử** | RoutingKey: `feedback.submitted`; Seed: Seed Admin 9001 + Member 2001; Event: Envelope v1: FeedbackId=631, RecipeId=511, Rating=2, UserId=2001, SenderName='User 11'. |
| 8 | **Kết quả mong đợi** | Admin 9001 nhận 1 thông báo với `EventKey='feedback.submitted:631:admin:9001'`, `TargetUrl='/recipes/511'`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationEventProcessor.ProcessFeedbackSubmittedAsync. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 262. NOT-EVENT-0262 — Event feedback.submitted — Biến thể sự kiện feedback #12 (RecipeId=None, Rating=None) [NOT-EVENT-0262]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 262 |
| 2 | **ID/Mã kiểm thử** | NOT-EVENT-0262 |
| 3 | **Tên kiểm thử** | Event feedback.submitted — Biến thể sự kiện feedback #12 (RecipeId=None, Rating=None) [NOT-EVENT-0262] |
| 4 | **Mô tả kiểm thử** | Xác minh `ProcessFeedbackSubmittedAsync` định tuyến phản hồi người dùng về hộp thư Admin: Biến thể sự kiện feedback #12 (RecipeId=None, Rating=None). |
| 5 | **Môi trường kiểm thử** | Môi trường Integration QA cô lập cho NotificationEventProcessor, RabbitMqNotificationWorker, EmailDispatcher và LegacyNotificationImporter; NotificationDbContext riêng, RabbitMQ broker/channel giả lập theo dõi ExchangeDeclare/QueueDeclare/BasicAck/BasicNack(requeue) và Dead-Letter Queue `jamesthew.notification.dead.queue`; spy cho NotificationsHub, ContestLiveHub, FCM và SMTP; không kết nối dịch vụ ngoài. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và cấu hình dữ liệu nền/stub: Seed Admin 9001 + Member 2001. 2) Đóng gói payload sự kiện (IntegrationEventEnvelope v1 hoặc legacy JSON) và kích hoạt: RoutingKey=`feedback.submitted`, Payload: Envelope v1: FeedbackId=632, RecipeId=None, Rating=None, UserId=null, SenderName='User 12'. 3) Theo dõi luồng xử lý tại `NotificationEventProcessor` / `RabbitMqNotificationWorker` (hoặc Importer/EmailDispatcher). 4) Truy vấn lại SQL (`Notifications`, `NotificationRecipients`, `ImportMarkers`) và đối chiếu spy: Kiểm tra thông báo của các tài khoản `Role='ADMIN'` và `EventKey`. 5) Xác nhận hành vi ACK/NACK/DLQ và tính lũy đẳng khi phát lại cùng sự kiện; lưu log đã che PII. |
| 7 | **Dữ liệu để kiểm thử** | RoutingKey: `feedback.submitted`; Seed: Seed Admin 9001 + Member 2001; Event: Envelope v1: FeedbackId=632, RecipeId=None, Rating=None, UserId=null, SenderName='User 12'. |
| 8 | **Kết quả mong đợi** | Admin 9001 nhận 1 thông báo với `EventKey='feedback.submitted:632:admin:9001'`, `TargetUrl='/admin'`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationEventProcessor.ProcessFeedbackSubmittedAsync. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 263. NOT-EVENT-0263 — Event feedback.submitted — Biến thể sự kiện feedback #13 (RecipeId=513, Rating=4) [NOT-EVENT-0263]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 263 |
| 2 | **ID/Mã kiểm thử** | NOT-EVENT-0263 |
| 3 | **Tên kiểm thử** | Event feedback.submitted — Biến thể sự kiện feedback #13 (RecipeId=513, Rating=4) [NOT-EVENT-0263] |
| 4 | **Mô tả kiểm thử** | Xác minh `ProcessFeedbackSubmittedAsync` định tuyến phản hồi người dùng về hộp thư Admin: Biến thể sự kiện feedback #13 (RecipeId=513, Rating=4). |
| 5 | **Môi trường kiểm thử** | Môi trường Integration QA cô lập cho NotificationEventProcessor, RabbitMqNotificationWorker, EmailDispatcher và LegacyNotificationImporter; NotificationDbContext riêng, RabbitMQ broker/channel giả lập theo dõi ExchangeDeclare/QueueDeclare/BasicAck/BasicNack(requeue) và Dead-Letter Queue `jamesthew.notification.dead.queue`; spy cho NotificationsHub, ContestLiveHub, FCM và SMTP; không kết nối dịch vụ ngoài. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và cấu hình dữ liệu nền/stub: Seed Admin 9001 + Member 2001. 2) Đóng gói payload sự kiện (IntegrationEventEnvelope v1 hoặc legacy JSON) và kích hoạt: RoutingKey=`feedback.submitted`, Payload: Envelope v1: FeedbackId=633, RecipeId=513, Rating=4, UserId=2001, SenderName='User 13'. 3) Theo dõi luồng xử lý tại `NotificationEventProcessor` / `RabbitMqNotificationWorker` (hoặc Importer/EmailDispatcher). 4) Truy vấn lại SQL (`Notifications`, `NotificationRecipients`, `ImportMarkers`) và đối chiếu spy: Kiểm tra thông báo của các tài khoản `Role='ADMIN'` và `EventKey`. 5) Xác nhận hành vi ACK/NACK/DLQ và tính lũy đẳng khi phát lại cùng sự kiện; lưu log đã che PII. |
| 7 | **Dữ liệu để kiểm thử** | RoutingKey: `feedback.submitted`; Seed: Seed Admin 9001 + Member 2001; Event: Envelope v1: FeedbackId=633, RecipeId=513, Rating=4, UserId=2001, SenderName='User 13'. |
| 8 | **Kết quả mong đợi** | Admin 9001 nhận 1 thông báo với `EventKey='feedback.submitted:633:admin:9001'`, `TargetUrl='/recipes/513'`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationEventProcessor.ProcessFeedbackSubmittedAsync. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 264. NOT-EVENT-0264 — Event feedback.submitted — Biến thể sự kiện feedback #14 (RecipeId=None, Rating=5) [NOT-EVENT-0264]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 264 |
| 2 | **ID/Mã kiểm thử** | NOT-EVENT-0264 |
| 3 | **Tên kiểm thử** | Event feedback.submitted — Biến thể sự kiện feedback #14 (RecipeId=None, Rating=5) [NOT-EVENT-0264] |
| 4 | **Mô tả kiểm thử** | Xác minh `ProcessFeedbackSubmittedAsync` định tuyến phản hồi người dùng về hộp thư Admin: Biến thể sự kiện feedback #14 (RecipeId=None, Rating=5). |
| 5 | **Môi trường kiểm thử** | Môi trường Integration QA cô lập cho NotificationEventProcessor, RabbitMqNotificationWorker, EmailDispatcher và LegacyNotificationImporter; NotificationDbContext riêng, RabbitMQ broker/channel giả lập theo dõi ExchangeDeclare/QueueDeclare/BasicAck/BasicNack(requeue) và Dead-Letter Queue `jamesthew.notification.dead.queue`; spy cho NotificationsHub, ContestLiveHub, FCM và SMTP; không kết nối dịch vụ ngoài. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và cấu hình dữ liệu nền/stub: Seed Admin 9001 + Member 2001. 2) Đóng gói payload sự kiện (IntegrationEventEnvelope v1 hoặc legacy JSON) và kích hoạt: RoutingKey=`feedback.submitted`, Payload: Envelope v1: FeedbackId=634, RecipeId=None, Rating=5, UserId=null, SenderName='User 14'. 3) Theo dõi luồng xử lý tại `NotificationEventProcessor` / `RabbitMqNotificationWorker` (hoặc Importer/EmailDispatcher). 4) Truy vấn lại SQL (`Notifications`, `NotificationRecipients`, `ImportMarkers`) và đối chiếu spy: Kiểm tra thông báo của các tài khoản `Role='ADMIN'` và `EventKey`. 5) Xác nhận hành vi ACK/NACK/DLQ và tính lũy đẳng khi phát lại cùng sự kiện; lưu log đã che PII. |
| 7 | **Dữ liệu để kiểm thử** | RoutingKey: `feedback.submitted`; Seed: Seed Admin 9001 + Member 2001; Event: Envelope v1: FeedbackId=634, RecipeId=None, Rating=5, UserId=null, SenderName='User 14'. |
| 8 | **Kết quả mong đợi** | Admin 9001 nhận 1 thông báo với `EventKey='feedback.submitted:634:admin:9001'`, `TargetUrl='/admin'`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationEventProcessor.ProcessFeedbackSubmittedAsync. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 265. NOT-EVENT-0265 — Event feedback.submitted — Biến thể sự kiện feedback #15 (RecipeId=515, Rating=1) [NOT-EVENT-0265]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 265 |
| 2 | **ID/Mã kiểm thử** | NOT-EVENT-0265 |
| 3 | **Tên kiểm thử** | Event feedback.submitted — Biến thể sự kiện feedback #15 (RecipeId=515, Rating=1) [NOT-EVENT-0265] |
| 4 | **Mô tả kiểm thử** | Xác minh `ProcessFeedbackSubmittedAsync` định tuyến phản hồi người dùng về hộp thư Admin: Biến thể sự kiện feedback #15 (RecipeId=515, Rating=1). |
| 5 | **Môi trường kiểm thử** | Môi trường Integration QA cô lập cho NotificationEventProcessor, RabbitMqNotificationWorker, EmailDispatcher và LegacyNotificationImporter; NotificationDbContext riêng, RabbitMQ broker/channel giả lập theo dõi ExchangeDeclare/QueueDeclare/BasicAck/BasicNack(requeue) và Dead-Letter Queue `jamesthew.notification.dead.queue`; spy cho NotificationsHub, ContestLiveHub, FCM và SMTP; không kết nối dịch vụ ngoài. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và cấu hình dữ liệu nền/stub: Seed Admin 9001 + Member 2001. 2) Đóng gói payload sự kiện (IntegrationEventEnvelope v1 hoặc legacy JSON) và kích hoạt: RoutingKey=`feedback.submitted`, Payload: Envelope v1: FeedbackId=635, RecipeId=515, Rating=1, UserId=2001, SenderName='User 15'. 3) Theo dõi luồng xử lý tại `NotificationEventProcessor` / `RabbitMqNotificationWorker` (hoặc Importer/EmailDispatcher). 4) Truy vấn lại SQL (`Notifications`, `NotificationRecipients`, `ImportMarkers`) và đối chiếu spy: Kiểm tra thông báo của các tài khoản `Role='ADMIN'` và `EventKey`. 5) Xác nhận hành vi ACK/NACK/DLQ và tính lũy đẳng khi phát lại cùng sự kiện; lưu log đã che PII. |
| 7 | **Dữ liệu để kiểm thử** | RoutingKey: `feedback.submitted`; Seed: Seed Admin 9001 + Member 2001; Event: Envelope v1: FeedbackId=635, RecipeId=515, Rating=1, UserId=2001, SenderName='User 15'. |
| 8 | **Kết quả mong đợi** | Admin 9001 nhận 1 thông báo với `EventKey='feedback.submitted:635:admin:9001'`, `TargetUrl='/recipes/515'`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationEventProcessor.ProcessFeedbackSubmittedAsync. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 266. NOT-EVENT-0266 — Event feedback.submitted — Biến thể sự kiện feedback #16 (RecipeId=None, Rating=2) [NOT-EVENT-0266]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 266 |
| 2 | **ID/Mã kiểm thử** | NOT-EVENT-0266 |
| 3 | **Tên kiểm thử** | Event feedback.submitted — Biến thể sự kiện feedback #16 (RecipeId=None, Rating=2) [NOT-EVENT-0266] |
| 4 | **Mô tả kiểm thử** | Xác minh `ProcessFeedbackSubmittedAsync` định tuyến phản hồi người dùng về hộp thư Admin: Biến thể sự kiện feedback #16 (RecipeId=None, Rating=2). |
| 5 | **Môi trường kiểm thử** | Môi trường Integration QA cô lập cho NotificationEventProcessor, RabbitMqNotificationWorker, EmailDispatcher và LegacyNotificationImporter; NotificationDbContext riêng, RabbitMQ broker/channel giả lập theo dõi ExchangeDeclare/QueueDeclare/BasicAck/BasicNack(requeue) và Dead-Letter Queue `jamesthew.notification.dead.queue`; spy cho NotificationsHub, ContestLiveHub, FCM và SMTP; không kết nối dịch vụ ngoài. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và cấu hình dữ liệu nền/stub: Seed Admin 9001 + Member 2001. 2) Đóng gói payload sự kiện (IntegrationEventEnvelope v1 hoặc legacy JSON) và kích hoạt: RoutingKey=`feedback.submitted`, Payload: Direct JSON: FeedbackId=636, RecipeId=None, Rating=2, UserId=null, SenderName='User 16'. 3) Theo dõi luồng xử lý tại `NotificationEventProcessor` / `RabbitMqNotificationWorker` (hoặc Importer/EmailDispatcher). 4) Truy vấn lại SQL (`Notifications`, `NotificationRecipients`, `ImportMarkers`) và đối chiếu spy: Kiểm tra thông báo của các tài khoản `Role='ADMIN'` và `EventKey`. 5) Xác nhận hành vi ACK/NACK/DLQ và tính lũy đẳng khi phát lại cùng sự kiện; lưu log đã che PII. |
| 7 | **Dữ liệu để kiểm thử** | RoutingKey: `feedback.submitted`; Seed: Seed Admin 9001 + Member 2001; Event: Direct JSON: FeedbackId=636, RecipeId=None, Rating=2, UserId=null, SenderName='User 16'. |
| 8 | **Kết quả mong đợi** | Admin 9001 nhận 1 thông báo với `EventKey='feedback.submitted:636:admin:9001'`, `TargetUrl='/admin'`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationEventProcessor.ProcessFeedbackSubmittedAsync. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 267. NOT-EVENT-0267 — Event feedback.submitted — Biến thể sự kiện feedback #17 (RecipeId=517, Rating=3) [NOT-EVENT-0267]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 267 |
| 2 | **ID/Mã kiểm thử** | NOT-EVENT-0267 |
| 3 | **Tên kiểm thử** | Event feedback.submitted — Biến thể sự kiện feedback #17 (RecipeId=517, Rating=3) [NOT-EVENT-0267] |
| 4 | **Mô tả kiểm thử** | Xác minh `ProcessFeedbackSubmittedAsync` định tuyến phản hồi người dùng về hộp thư Admin: Biến thể sự kiện feedback #17 (RecipeId=517, Rating=3). |
| 5 | **Môi trường kiểm thử** | Môi trường Integration QA cô lập cho NotificationEventProcessor, RabbitMqNotificationWorker, EmailDispatcher và LegacyNotificationImporter; NotificationDbContext riêng, RabbitMQ broker/channel giả lập theo dõi ExchangeDeclare/QueueDeclare/BasicAck/BasicNack(requeue) và Dead-Letter Queue `jamesthew.notification.dead.queue`; spy cho NotificationsHub, ContestLiveHub, FCM và SMTP; không kết nối dịch vụ ngoài. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và cấu hình dữ liệu nền/stub: Seed Admin 9001 + Member 2001. 2) Đóng gói payload sự kiện (IntegrationEventEnvelope v1 hoặc legacy JSON) và kích hoạt: RoutingKey=`feedback.submitted`, Payload: Direct JSON: FeedbackId=637, RecipeId=517, Rating=3, UserId=2001, SenderName='User 17'. 3) Theo dõi luồng xử lý tại `NotificationEventProcessor` / `RabbitMqNotificationWorker` (hoặc Importer/EmailDispatcher). 4) Truy vấn lại SQL (`Notifications`, `NotificationRecipients`, `ImportMarkers`) và đối chiếu spy: Kiểm tra thông báo của các tài khoản `Role='ADMIN'` và `EventKey`. 5) Xác nhận hành vi ACK/NACK/DLQ và tính lũy đẳng khi phát lại cùng sự kiện; lưu log đã che PII. |
| 7 | **Dữ liệu để kiểm thử** | RoutingKey: `feedback.submitted`; Seed: Seed Admin 9001 + Member 2001; Event: Direct JSON: FeedbackId=637, RecipeId=517, Rating=3, UserId=2001, SenderName='User 17'. |
| 8 | **Kết quả mong đợi** | Admin 9001 nhận 1 thông báo với `EventKey='feedback.submitted:637:admin:9001'`, `TargetUrl='/recipes/517'`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationEventProcessor.ProcessFeedbackSubmittedAsync. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 268. NOT-EVENT-0268 — Event feedback.submitted — Biến thể sự kiện feedback #18 (RecipeId=None, Rating=None) [NOT-EVENT-0268]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 268 |
| 2 | **ID/Mã kiểm thử** | NOT-EVENT-0268 |
| 3 | **Tên kiểm thử** | Event feedback.submitted — Biến thể sự kiện feedback #18 (RecipeId=None, Rating=None) [NOT-EVENT-0268] |
| 4 | **Mô tả kiểm thử** | Xác minh `ProcessFeedbackSubmittedAsync` định tuyến phản hồi người dùng về hộp thư Admin: Biến thể sự kiện feedback #18 (RecipeId=None, Rating=None). |
| 5 | **Môi trường kiểm thử** | Môi trường Integration QA cô lập cho NotificationEventProcessor, RabbitMqNotificationWorker, EmailDispatcher và LegacyNotificationImporter; NotificationDbContext riêng, RabbitMQ broker/channel giả lập theo dõi ExchangeDeclare/QueueDeclare/BasicAck/BasicNack(requeue) và Dead-Letter Queue `jamesthew.notification.dead.queue`; spy cho NotificationsHub, ContestLiveHub, FCM và SMTP; không kết nối dịch vụ ngoài. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và cấu hình dữ liệu nền/stub: Seed Admin 9001 + Member 2001. 2) Đóng gói payload sự kiện (IntegrationEventEnvelope v1 hoặc legacy JSON) và kích hoạt: RoutingKey=`feedback.submitted`, Payload: Direct JSON: FeedbackId=638, RecipeId=None, Rating=None, UserId=null, SenderName='User 18'. 3) Theo dõi luồng xử lý tại `NotificationEventProcessor` / `RabbitMqNotificationWorker` (hoặc Importer/EmailDispatcher). 4) Truy vấn lại SQL (`Notifications`, `NotificationRecipients`, `ImportMarkers`) và đối chiếu spy: Kiểm tra thông báo của các tài khoản `Role='ADMIN'` và `EventKey`. 5) Xác nhận hành vi ACK/NACK/DLQ và tính lũy đẳng khi phát lại cùng sự kiện; lưu log đã che PII. |
| 7 | **Dữ liệu để kiểm thử** | RoutingKey: `feedback.submitted`; Seed: Seed Admin 9001 + Member 2001; Event: Direct JSON: FeedbackId=638, RecipeId=None, Rating=None, UserId=null, SenderName='User 18'. |
| 8 | **Kết quả mong đợi** | Admin 9001 nhận 1 thông báo với `EventKey='feedback.submitted:638:admin:9001'`, `TargetUrl='/admin'`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationEventProcessor.ProcessFeedbackSubmittedAsync. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 269. NOT-EVENT-0269 — Event feedback.submitted — Biến thể sự kiện feedback #19 (RecipeId=519, Rating=5) [NOT-EVENT-0269]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 269 |
| 2 | **ID/Mã kiểm thử** | NOT-EVENT-0269 |
| 3 | **Tên kiểm thử** | Event feedback.submitted — Biến thể sự kiện feedback #19 (RecipeId=519, Rating=5) [NOT-EVENT-0269] |
| 4 | **Mô tả kiểm thử** | Xác minh `ProcessFeedbackSubmittedAsync` định tuyến phản hồi người dùng về hộp thư Admin: Biến thể sự kiện feedback #19 (RecipeId=519, Rating=5). |
| 5 | **Môi trường kiểm thử** | Môi trường Integration QA cô lập cho NotificationEventProcessor, RabbitMqNotificationWorker, EmailDispatcher và LegacyNotificationImporter; NotificationDbContext riêng, RabbitMQ broker/channel giả lập theo dõi ExchangeDeclare/QueueDeclare/BasicAck/BasicNack(requeue) và Dead-Letter Queue `jamesthew.notification.dead.queue`; spy cho NotificationsHub, ContestLiveHub, FCM và SMTP; không kết nối dịch vụ ngoài. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và cấu hình dữ liệu nền/stub: Seed Admin 9001 + Member 2001. 2) Đóng gói payload sự kiện (IntegrationEventEnvelope v1 hoặc legacy JSON) và kích hoạt: RoutingKey=`feedback.submitted`, Payload: Direct JSON: FeedbackId=639, RecipeId=519, Rating=5, UserId=2001, SenderName='User 19'. 3) Theo dõi luồng xử lý tại `NotificationEventProcessor` / `RabbitMqNotificationWorker` (hoặc Importer/EmailDispatcher). 4) Truy vấn lại SQL (`Notifications`, `NotificationRecipients`, `ImportMarkers`) và đối chiếu spy: Kiểm tra thông báo của các tài khoản `Role='ADMIN'` và `EventKey`. 5) Xác nhận hành vi ACK/NACK/DLQ và tính lũy đẳng khi phát lại cùng sự kiện; lưu log đã che PII. |
| 7 | **Dữ liệu để kiểm thử** | RoutingKey: `feedback.submitted`; Seed: Seed Admin 9001 + Member 2001; Event: Direct JSON: FeedbackId=639, RecipeId=519, Rating=5, UserId=2001, SenderName='User 19'. |
| 8 | **Kết quả mong đợi** | Admin 9001 nhận 1 thông báo với `EventKey='feedback.submitted:639:admin:9001'`, `TargetUrl='/recipes/519'`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationEventProcessor.ProcessFeedbackSubmittedAsync. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 270. NOT-EVENT-0270 — Event feedback.submitted — Biến thể sự kiện feedback #20 (RecipeId=None, Rating=1) [NOT-EVENT-0270]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 270 |
| 2 | **ID/Mã kiểm thử** | NOT-EVENT-0270 |
| 3 | **Tên kiểm thử** | Event feedback.submitted — Biến thể sự kiện feedback #20 (RecipeId=None, Rating=1) [NOT-EVENT-0270] |
| 4 | **Mô tả kiểm thử** | Xác minh `ProcessFeedbackSubmittedAsync` định tuyến phản hồi người dùng về hộp thư Admin: Biến thể sự kiện feedback #20 (RecipeId=None, Rating=1). |
| 5 | **Môi trường kiểm thử** | Môi trường Integration QA cô lập cho NotificationEventProcessor, RabbitMqNotificationWorker, EmailDispatcher và LegacyNotificationImporter; NotificationDbContext riêng, RabbitMQ broker/channel giả lập theo dõi ExchangeDeclare/QueueDeclare/BasicAck/BasicNack(requeue) và Dead-Letter Queue `jamesthew.notification.dead.queue`; spy cho NotificationsHub, ContestLiveHub, FCM và SMTP; không kết nối dịch vụ ngoài. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và cấu hình dữ liệu nền/stub: Seed Admin 9001 + Member 2001. 2) Đóng gói payload sự kiện (IntegrationEventEnvelope v1 hoặc legacy JSON) và kích hoạt: RoutingKey=`feedback.submitted`, Payload: Direct JSON: FeedbackId=640, RecipeId=None, Rating=1, UserId=null, SenderName='User 20'. 3) Theo dõi luồng xử lý tại `NotificationEventProcessor` / `RabbitMqNotificationWorker` (hoặc Importer/EmailDispatcher). 4) Truy vấn lại SQL (`Notifications`, `NotificationRecipients`, `ImportMarkers`) và đối chiếu spy: Kiểm tra thông báo của các tài khoản `Role='ADMIN'` và `EventKey`. 5) Xác nhận hành vi ACK/NACK/DLQ và tính lũy đẳng khi phát lại cùng sự kiện; lưu log đã che PII. |
| 7 | **Dữ liệu để kiểm thử** | RoutingKey: `feedback.submitted`; Seed: Seed Admin 9001 + Member 2001; Event: Direct JSON: FeedbackId=640, RecipeId=None, Rating=1, UserId=null, SenderName='User 20'. |
| 8 | **Kết quả mong đợi** | Admin 9001 nhận 1 thông báo với `EventKey='feedback.submitted:640:admin:9001'`, `TargetUrl='/admin'`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationEventProcessor.ProcessFeedbackSubmittedAsync. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 271. NOT-EVENT-0271 — Event feedback.submitted — Biến thể sự kiện feedback #21 (RecipeId=521, Rating=2) [NOT-EVENT-0271]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 271 |
| 2 | **ID/Mã kiểm thử** | NOT-EVENT-0271 |
| 3 | **Tên kiểm thử** | Event feedback.submitted — Biến thể sự kiện feedback #21 (RecipeId=521, Rating=2) [NOT-EVENT-0271] |
| 4 | **Mô tả kiểm thử** | Xác minh `ProcessFeedbackSubmittedAsync` định tuyến phản hồi người dùng về hộp thư Admin: Biến thể sự kiện feedback #21 (RecipeId=521, Rating=2). |
| 5 | **Môi trường kiểm thử** | Môi trường Integration QA cô lập cho NotificationEventProcessor, RabbitMqNotificationWorker, EmailDispatcher và LegacyNotificationImporter; NotificationDbContext riêng, RabbitMQ broker/channel giả lập theo dõi ExchangeDeclare/QueueDeclare/BasicAck/BasicNack(requeue) và Dead-Letter Queue `jamesthew.notification.dead.queue`; spy cho NotificationsHub, ContestLiveHub, FCM và SMTP; không kết nối dịch vụ ngoài. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và cấu hình dữ liệu nền/stub: Seed Admin 9001 + Member 2001. 2) Đóng gói payload sự kiện (IntegrationEventEnvelope v1 hoặc legacy JSON) và kích hoạt: RoutingKey=`feedback.submitted`, Payload: Direct JSON: FeedbackId=641, RecipeId=521, Rating=2, UserId=2001, SenderName='User 21'. 3) Theo dõi luồng xử lý tại `NotificationEventProcessor` / `RabbitMqNotificationWorker` (hoặc Importer/EmailDispatcher). 4) Truy vấn lại SQL (`Notifications`, `NotificationRecipients`, `ImportMarkers`) và đối chiếu spy: Kiểm tra thông báo của các tài khoản `Role='ADMIN'` và `EventKey`. 5) Xác nhận hành vi ACK/NACK/DLQ và tính lũy đẳng khi phát lại cùng sự kiện; lưu log đã che PII. |
| 7 | **Dữ liệu để kiểm thử** | RoutingKey: `feedback.submitted`; Seed: Seed Admin 9001 + Member 2001; Event: Direct JSON: FeedbackId=641, RecipeId=521, Rating=2, UserId=2001, SenderName='User 21'. |
| 8 | **Kết quả mong đợi** | Admin 9001 nhận 1 thông báo với `EventKey='feedback.submitted:641:admin:9001'`, `TargetUrl='/recipes/521'`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationEventProcessor.ProcessFeedbackSubmittedAsync. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 272. NOT-EVENT-0272 — Event feedback.submitted — Biến thể sự kiện feedback #22 (RecipeId=None, Rating=3) [NOT-EVENT-0272]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 272 |
| 2 | **ID/Mã kiểm thử** | NOT-EVENT-0272 |
| 3 | **Tên kiểm thử** | Event feedback.submitted — Biến thể sự kiện feedback #22 (RecipeId=None, Rating=3) [NOT-EVENT-0272] |
| 4 | **Mô tả kiểm thử** | Xác minh `ProcessFeedbackSubmittedAsync` định tuyến phản hồi người dùng về hộp thư Admin: Biến thể sự kiện feedback #22 (RecipeId=None, Rating=3). |
| 5 | **Môi trường kiểm thử** | Môi trường Integration QA cô lập cho NotificationEventProcessor, RabbitMqNotificationWorker, EmailDispatcher và LegacyNotificationImporter; NotificationDbContext riêng, RabbitMQ broker/channel giả lập theo dõi ExchangeDeclare/QueueDeclare/BasicAck/BasicNack(requeue) và Dead-Letter Queue `jamesthew.notification.dead.queue`; spy cho NotificationsHub, ContestLiveHub, FCM và SMTP; không kết nối dịch vụ ngoài. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và cấu hình dữ liệu nền/stub: Seed Admin 9001 + Member 2001. 2) Đóng gói payload sự kiện (IntegrationEventEnvelope v1 hoặc legacy JSON) và kích hoạt: RoutingKey=`feedback.submitted`, Payload: Direct JSON: FeedbackId=642, RecipeId=None, Rating=3, UserId=null, SenderName='User 22'. 3) Theo dõi luồng xử lý tại `NotificationEventProcessor` / `RabbitMqNotificationWorker` (hoặc Importer/EmailDispatcher). 4) Truy vấn lại SQL (`Notifications`, `NotificationRecipients`, `ImportMarkers`) và đối chiếu spy: Kiểm tra thông báo của các tài khoản `Role='ADMIN'` và `EventKey`. 5) Xác nhận hành vi ACK/NACK/DLQ và tính lũy đẳng khi phát lại cùng sự kiện; lưu log đã che PII. |
| 7 | **Dữ liệu để kiểm thử** | RoutingKey: `feedback.submitted`; Seed: Seed Admin 9001 + Member 2001; Event: Direct JSON: FeedbackId=642, RecipeId=None, Rating=3, UserId=null, SenderName='User 22'. |
| 8 | **Kết quả mong đợi** | Admin 9001 nhận 1 thông báo với `EventKey='feedback.submitted:642:admin:9001'`, `TargetUrl='/admin'`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationEventProcessor.ProcessFeedbackSubmittedAsync. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 273. NOT-EVENT-0273 — Event feedback.submitted — Biến thể sự kiện feedback #23 (RecipeId=523, Rating=4) [NOT-EVENT-0273]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 273 |
| 2 | **ID/Mã kiểm thử** | NOT-EVENT-0273 |
| 3 | **Tên kiểm thử** | Event feedback.submitted — Biến thể sự kiện feedback #23 (RecipeId=523, Rating=4) [NOT-EVENT-0273] |
| 4 | **Mô tả kiểm thử** | Xác minh `ProcessFeedbackSubmittedAsync` định tuyến phản hồi người dùng về hộp thư Admin: Biến thể sự kiện feedback #23 (RecipeId=523, Rating=4). |
| 5 | **Môi trường kiểm thử** | Môi trường Integration QA cô lập cho NotificationEventProcessor, RabbitMqNotificationWorker, EmailDispatcher và LegacyNotificationImporter; NotificationDbContext riêng, RabbitMQ broker/channel giả lập theo dõi ExchangeDeclare/QueueDeclare/BasicAck/BasicNack(requeue) và Dead-Letter Queue `jamesthew.notification.dead.queue`; spy cho NotificationsHub, ContestLiveHub, FCM và SMTP; không kết nối dịch vụ ngoài. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và cấu hình dữ liệu nền/stub: Seed Admin 9001 + Member 2001. 2) Đóng gói payload sự kiện (IntegrationEventEnvelope v1 hoặc legacy JSON) và kích hoạt: RoutingKey=`feedback.submitted`, Payload: Direct JSON: FeedbackId=643, RecipeId=523, Rating=4, UserId=2001, SenderName='User 23'. 3) Theo dõi luồng xử lý tại `NotificationEventProcessor` / `RabbitMqNotificationWorker` (hoặc Importer/EmailDispatcher). 4) Truy vấn lại SQL (`Notifications`, `NotificationRecipients`, `ImportMarkers`) và đối chiếu spy: Kiểm tra thông báo của các tài khoản `Role='ADMIN'` và `EventKey`. 5) Xác nhận hành vi ACK/NACK/DLQ và tính lũy đẳng khi phát lại cùng sự kiện; lưu log đã che PII. |
| 7 | **Dữ liệu để kiểm thử** | RoutingKey: `feedback.submitted`; Seed: Seed Admin 9001 + Member 2001; Event: Direct JSON: FeedbackId=643, RecipeId=523, Rating=4, UserId=2001, SenderName='User 23'. |
| 8 | **Kết quả mong đợi** | Admin 9001 nhận 1 thông báo với `EventKey='feedback.submitted:643:admin:9001'`, `TargetUrl='/recipes/523'`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationEventProcessor.ProcessFeedbackSubmittedAsync. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 274. NOT-EVENT-0274 — Event feedback.submitted — Biến thể sự kiện feedback #24 (RecipeId=None, Rating=None) [NOT-EVENT-0274]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 274 |
| 2 | **ID/Mã kiểm thử** | NOT-EVENT-0274 |
| 3 | **Tên kiểm thử** | Event feedback.submitted — Biến thể sự kiện feedback #24 (RecipeId=None, Rating=None) [NOT-EVENT-0274] |
| 4 | **Mô tả kiểm thử** | Xác minh `ProcessFeedbackSubmittedAsync` định tuyến phản hồi người dùng về hộp thư Admin: Biến thể sự kiện feedback #24 (RecipeId=None, Rating=None). |
| 5 | **Môi trường kiểm thử** | Môi trường Integration QA cô lập cho NotificationEventProcessor, RabbitMqNotificationWorker, EmailDispatcher và LegacyNotificationImporter; NotificationDbContext riêng, RabbitMQ broker/channel giả lập theo dõi ExchangeDeclare/QueueDeclare/BasicAck/BasicNack(requeue) và Dead-Letter Queue `jamesthew.notification.dead.queue`; spy cho NotificationsHub, ContestLiveHub, FCM và SMTP; không kết nối dịch vụ ngoài. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và cấu hình dữ liệu nền/stub: Seed Admin 9001 + Member 2001. 2) Đóng gói payload sự kiện (IntegrationEventEnvelope v1 hoặc legacy JSON) và kích hoạt: RoutingKey=`feedback.submitted`, Payload: Direct JSON: FeedbackId=644, RecipeId=None, Rating=None, UserId=null, SenderName='User 24'. 3) Theo dõi luồng xử lý tại `NotificationEventProcessor` / `RabbitMqNotificationWorker` (hoặc Importer/EmailDispatcher). 4) Truy vấn lại SQL (`Notifications`, `NotificationRecipients`, `ImportMarkers`) và đối chiếu spy: Kiểm tra thông báo của các tài khoản `Role='ADMIN'` và `EventKey`. 5) Xác nhận hành vi ACK/NACK/DLQ và tính lũy đẳng khi phát lại cùng sự kiện; lưu log đã che PII. |
| 7 | **Dữ liệu để kiểm thử** | RoutingKey: `feedback.submitted`; Seed: Seed Admin 9001 + Member 2001; Event: Direct JSON: FeedbackId=644, RecipeId=None, Rating=None, UserId=null, SenderName='User 24'. |
| 8 | **Kết quả mong đợi** | Admin 9001 nhận 1 thông báo với `EventKey='feedback.submitted:644:admin:9001'`, `TargetUrl='/admin'`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationEventProcessor.ProcessFeedbackSubmittedAsync. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 275. NOT-EVENT-0275 — Event feedback.submitted — Biến thể sự kiện feedback #25 (RecipeId=525, Rating=1) [NOT-EVENT-0275]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 275 |
| 2 | **ID/Mã kiểm thử** | NOT-EVENT-0275 |
| 3 | **Tên kiểm thử** | Event feedback.submitted — Biến thể sự kiện feedback #25 (RecipeId=525, Rating=1) [NOT-EVENT-0275] |
| 4 | **Mô tả kiểm thử** | Xác minh `ProcessFeedbackSubmittedAsync` định tuyến phản hồi người dùng về hộp thư Admin: Biến thể sự kiện feedback #25 (RecipeId=525, Rating=1). |
| 5 | **Môi trường kiểm thử** | Môi trường Integration QA cô lập cho NotificationEventProcessor, RabbitMqNotificationWorker, EmailDispatcher và LegacyNotificationImporter; NotificationDbContext riêng, RabbitMQ broker/channel giả lập theo dõi ExchangeDeclare/QueueDeclare/BasicAck/BasicNack(requeue) và Dead-Letter Queue `jamesthew.notification.dead.queue`; spy cho NotificationsHub, ContestLiveHub, FCM và SMTP; không kết nối dịch vụ ngoài. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và cấu hình dữ liệu nền/stub: Seed Admin 9001 + Member 2001. 2) Đóng gói payload sự kiện (IntegrationEventEnvelope v1 hoặc legacy JSON) và kích hoạt: RoutingKey=`feedback.submitted`, Payload: Direct JSON: FeedbackId=645, RecipeId=525, Rating=1, UserId=2001, SenderName='User 25'. 3) Theo dõi luồng xử lý tại `NotificationEventProcessor` / `RabbitMqNotificationWorker` (hoặc Importer/EmailDispatcher). 4) Truy vấn lại SQL (`Notifications`, `NotificationRecipients`, `ImportMarkers`) và đối chiếu spy: Kiểm tra thông báo của các tài khoản `Role='ADMIN'` và `EventKey`. 5) Xác nhận hành vi ACK/NACK/DLQ và tính lũy đẳng khi phát lại cùng sự kiện; lưu log đã che PII. |
| 7 | **Dữ liệu để kiểm thử** | RoutingKey: `feedback.submitted`; Seed: Seed Admin 9001 + Member 2001; Event: Direct JSON: FeedbackId=645, RecipeId=525, Rating=1, UserId=2001, SenderName='User 25'. |
| 8 | **Kết quả mong đợi** | Admin 9001 nhận 1 thông báo với `EventKey='feedback.submitted:645:admin:9001'`, `TargetUrl='/recipes/525'`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: NotificationEventProcessor.ProcessFeedbackSubmittedAsync. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 276. NOT-EVENT-0276 — RabbitMQ Consumer Worker — Khởi tạo đầy đủ Topic Exchange `jamesthew.events`, Dead-Letter Exchange `jamesthew.notification.dead` và DLQ durable [NOT-EVENT-0276]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 276 |
| 2 | **ID/Mã kiểm thử** | NOT-EVENT-0276 |
| 3 | **Tên kiểm thử** | RabbitMQ Consumer Worker — Khởi tạo đầy đủ Topic Exchange `jamesthew.events`, Dead-Letter Exchange `jamesthew.notification.dead` và DLQ durable [NOT-EVENT-0276] |
| 4 | **Mô tả kiểm thử** | Xác minh kiến trúc hàng đợi, cơ chế xác nhận tin nhắn ACK/NACK/DLQ và khả năng tự phục hồi của `RabbitMqNotificationWorker`: Khởi tạo đầy đủ Topic Exchange `jamesthew.events`, Dead-Letter Exchange `jamesthew.notification.dead` và DLQ durable. |
| 5 | **Môi trường kiểm thử** | Môi trường Integration QA cô lập cho NotificationEventProcessor, RabbitMqNotificationWorker, EmailDispatcher và LegacyNotificationImporter; NotificationDbContext riêng, RabbitMQ broker/channel giả lập theo dõi ExchangeDeclare/QueueDeclare/BasicAck/BasicNack(requeue) và Dead-Letter Queue `jamesthew.notification.dead.queue`; spy cho NotificationsHub, ContestLiveHub, FCM và SMTP; không kết nối dịch vụ ngoài. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và cấu hình dữ liệu nền/stub: RabbitMQ channel giả lập kết nối thành công. 2) Đóng gói payload sự kiện (IntegrationEventEnvelope v1 hoặc legacy JSON) và kích hoạt: Khởi động `RabbitMqNotificationWorker`. 3) Theo dõi luồng xử lý tại `NotificationEventProcessor` / `RabbitMqNotificationWorker` (hoặc Importer/EmailDispatcher). 4) Truy vấn lại SQL (`Notifications`, `NotificationRecipients`, `ImportMarkers`) và đối chiếu spy: Kiểm tra lệnh gọi `BasicAckAsync` / `BasicNackAsync(requeue)`, cờ `workerStatus.IsReady` và hàng đợi DLQ. 5) Xác nhận hành vi ACK/NACK/DLQ và tính lũy đẳng khi phát lại cùng sự kiện; lưu log đã che PII. |
| 7 | **Dữ liệu để kiểm thử** | Mục tiêu: Khởi tạo đầy đủ Topic Exchange `jamesthew.events`, Dead-Letter Exchange `jamesthew.notification.dead` và DLQ durable; Thiết lập Broker: RabbitMQ channel giả lập kết nối thành công; Kịch bản: Khởi động `RabbitMqNotificationWorker`. |
| 8 | **Kết quả mong đợi** | Khai báo `jamesthew.events` (Topic, durable), `jamesthew.notification.dead` (Topic, durable), `jamesthew.notification.dead.queue` bind `#`, và đặt `workerStatus.IsReady = true`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: RabbitMqNotificationWorker (ExecuteAsync/HandleDeliveryAsync/CloseConnectionsAsync); NotificationWorkerStatus. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 277. NOT-EVENT-0277 — RabbitMQ Consumer Worker — Khai báo `jamesthew.notification.queue` gắn `x-dead-letter-exchange` và bind đủ 8 routing keys [NOT-EVENT-0277]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 277 |
| 2 | **ID/Mã kiểm thử** | NOT-EVENT-0277 |
| 3 | **Tên kiểm thử** | RabbitMQ Consumer Worker — Khai báo `jamesthew.notification.queue` gắn `x-dead-letter-exchange` và bind đủ 8 routing keys [NOT-EVENT-0277] |
| 4 | **Mô tả kiểm thử** | Xác minh kiến trúc hàng đợi, cơ chế xác nhận tin nhắn ACK/NACK/DLQ và khả năng tự phục hồi của `RabbitMqNotificationWorker`: Khai báo `jamesthew.notification.queue` gắn `x-dead-letter-exchange` và bind đủ 8 routing keys. |
| 5 | **Môi trường kiểm thử** | Môi trường Integration QA cô lập cho NotificationEventProcessor, RabbitMqNotificationWorker, EmailDispatcher và LegacyNotificationImporter; NotificationDbContext riêng, RabbitMQ broker/channel giả lập theo dõi ExchangeDeclare/QueueDeclare/BasicAck/BasicNack(requeue) và Dead-Letter Queue `jamesthew.notification.dead.queue`; spy cho NotificationsHub, ContestLiveHub, FCM và SMTP; không kết nối dịch vụ ngoài. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và cấu hình dữ liệu nền/stub: Channel mở. 2) Đóng gói payload sự kiện (IntegrationEventEnvelope v1 hoặc legacy JSON) và kích hoạt: Khởi động worker. 3) Theo dõi luồng xử lý tại `NotificationEventProcessor` / `RabbitMqNotificationWorker` (hoặc Importer/EmailDispatcher). 4) Truy vấn lại SQL (`Notifications`, `NotificationRecipients`, `ImportMarkers`) và đối chiếu spy: Kiểm tra lệnh gọi `BasicAckAsync` / `BasicNackAsync(requeue)`, cờ `workerStatus.IsReady` và hàng đợi DLQ. 5) Xác nhận hành vi ACK/NACK/DLQ và tính lũy đẳng khi phát lại cùng sự kiện; lưu log đã che PII. |
| 7 | **Dữ liệu để kiểm thử** | Mục tiêu: Khai báo `jamesthew.notification.queue` gắn `x-dead-letter-exchange` và bind đủ 8 routing keys; Thiết lập Broker: Channel mở; Kịch bản: Khởi động worker. |
| 8 | **Kết quả mong đợi** | Queue có tham số `x-dead-letter-exchange='jamesthew.notification.dead'` và bind chính xác đủ 8 routing keys miền nghiệp vụ. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: RabbitMqNotificationWorker (ExecuteAsync/HandleDeliveryAsync/CloseConnectionsAsync); NotificationWorkerStatus. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 278. NOT-EVENT-0278 — RabbitMQ Consumer Worker — Khai báo Fanout Exchange `jamesthew.chef.recipe.fanout` và 2 hàng đợi độc lập `VipWebNotifQueue`, `VipEmailNotifQueue` có DLX [NOT-EVENT-0278]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 278 |
| 2 | **ID/Mã kiểm thử** | NOT-EVENT-0278 |
| 3 | **Tên kiểm thử** | RabbitMQ Consumer Worker — Khai báo Fanout Exchange `jamesthew.chef.recipe.fanout` và 2 hàng đợi độc lập `VipWebNotifQueue`, `VipEmailNotifQueue` có DLX [NOT-EVENT-0278] |
| 4 | **Mô tả kiểm thử** | Xác minh kiến trúc hàng đợi, cơ chế xác nhận tin nhắn ACK/NACK/DLQ và khả năng tự phục hồi của `RabbitMqNotificationWorker`: Khai báo Fanout Exchange `jamesthew.chef.recipe.fanout` và 2 hàng đợi độc lập `VipWebNotifQueue`, `VipEmailNotifQueue` có DLX. |
| 5 | **Môi trường kiểm thử** | Môi trường Integration QA cô lập cho NotificationEventProcessor, RabbitMqNotificationWorker, EmailDispatcher và LegacyNotificationImporter; NotificationDbContext riêng, RabbitMQ broker/channel giả lập theo dõi ExchangeDeclare/QueueDeclare/BasicAck/BasicNack(requeue) và Dead-Letter Queue `jamesthew.notification.dead.queue`; spy cho NotificationsHub, ContestLiveHub, FCM và SMTP; không kết nối dịch vụ ngoài. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và cấu hình dữ liệu nền/stub: Channel mở. 2) Đóng gói payload sự kiện (IntegrationEventEnvelope v1 hoặc legacy JSON) và kích hoạt: Khởi động worker. 3) Theo dõi luồng xử lý tại `NotificationEventProcessor` / `RabbitMqNotificationWorker` (hoặc Importer/EmailDispatcher). 4) Truy vấn lại SQL (`Notifications`, `NotificationRecipients`, `ImportMarkers`) và đối chiếu spy: Kiểm tra lệnh gọi `BasicAckAsync` / `BasicNackAsync(requeue)`, cờ `workerStatus.IsReady` và hàng đợi DLQ. 5) Xác nhận hành vi ACK/NACK/DLQ và tính lũy đẳng khi phát lại cùng sự kiện; lưu log đã che PII. |
| 7 | **Dữ liệu để kiểm thử** | Mục tiêu: Khai báo Fanout Exchange `jamesthew.chef.recipe.fanout` và 2 hàng đợi độc lập `VipWebNotifQueue`, `VipEmailNotifQueue` có DLX; Thiết lập Broker: Channel mở; Kịch bản: Khởi động worker. |
| 8 | **Kết quả mong đợi** | Cả 2 hàng đợi fanout đều durable, `autoAck: false`, gắn `x-dead-letter-exchange` sang DLX. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: RabbitMqNotificationWorker (ExecuteAsync/HandleDeliveryAsync/CloseConnectionsAsync); NotificationWorkerStatus. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 279. NOT-EVENT-0279 — RabbitMQ Consumer Worker — Cấu hình `BasicQos(prefetchSize: 0, prefetchCount: 1, global: false)` để kiểm soát áp lực xử lý tuần tự [NOT-EVENT-0279]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 279 |
| 2 | **ID/Mã kiểm thử** | NOT-EVENT-0279 |
| 3 | **Tên kiểm thử** | RabbitMQ Consumer Worker — Cấu hình `BasicQos(prefetchSize: 0, prefetchCount: 1, global: false)` để kiểm soát áp lực xử lý tuần tự [NOT-EVENT-0279] |
| 4 | **Mô tả kiểm thử** | Xác minh kiến trúc hàng đợi, cơ chế xác nhận tin nhắn ACK/NACK/DLQ và khả năng tự phục hồi của `RabbitMqNotificationWorker`: Cấu hình `BasicQos(prefetchSize: 0, prefetchCount: 1, global: false)` để kiểm soát áp lực xử lý tuần tự. |
| 5 | **Môi trường kiểm thử** | Môi trường Integration QA cô lập cho NotificationEventProcessor, RabbitMqNotificationWorker, EmailDispatcher và LegacyNotificationImporter; NotificationDbContext riêng, RabbitMQ broker/channel giả lập theo dõi ExchangeDeclare/QueueDeclare/BasicAck/BasicNack(requeue) và Dead-Letter Queue `jamesthew.notification.dead.queue`; spy cho NotificationsHub, ContestLiveHub, FCM và SMTP; không kết nối dịch vụ ngoài. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và cấu hình dữ liệu nền/stub: Channel mở. 2) Đóng gói payload sự kiện (IntegrationEventEnvelope v1 hoặc legacy JSON) và kích hoạt: Khởi động worker. 3) Theo dõi luồng xử lý tại `NotificationEventProcessor` / `RabbitMqNotificationWorker` (hoặc Importer/EmailDispatcher). 4) Truy vấn lại SQL (`Notifications`, `NotificationRecipients`, `ImportMarkers`) và đối chiếu spy: Kiểm tra lệnh gọi `BasicAckAsync` / `BasicNackAsync(requeue)`, cờ `workerStatus.IsReady` và hàng đợi DLQ. 5) Xác nhận hành vi ACK/NACK/DLQ và tính lũy đẳng khi phát lại cùng sự kiện; lưu log đã che PII. |
| 7 | **Dữ liệu để kiểm thử** | Mục tiêu: Cấu hình `BasicQos(prefetchSize: 0, prefetchCount: 1, global: false)` để kiểm soát áp lực xử lý tuần tự; Thiết lập Broker: Channel mở; Kịch bản: Khởi động worker. |
| 8 | **Kết quả mong đợi** | Gọi đúng `BasicQosAsync(0, 1, false)` trước khi đăng ký 3 consumer. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: RabbitMqNotificationWorker (ExecuteAsync/HandleDeliveryAsync/CloseConnectionsAsync); NotificationWorkerStatus. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 280. NOT-EVENT-0280 — RabbitMQ Consumer Worker — Sự kiện hợp lệ trên Topic Queue xử lý xong -> gọi `BasicAckAsync(deliveryTag, multiple: false)` [NOT-EVENT-0280]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 280 |
| 2 | **ID/Mã kiểm thử** | NOT-EVENT-0280 |
| 3 | **Tên kiểm thử** | RabbitMQ Consumer Worker — Sự kiện hợp lệ trên Topic Queue xử lý xong -> gọi `BasicAckAsync(deliveryTag, multiple: false)` [NOT-EVENT-0280] |
| 4 | **Mô tả kiểm thử** | Xác minh kiến trúc hàng đợi, cơ chế xác nhận tin nhắn ACK/NACK/DLQ và khả năng tự phục hồi của `RabbitMqNotificationWorker`: Sự kiện hợp lệ trên Topic Queue xử lý xong -> gọi `BasicAckAsync(deliveryTag, multiple: false)`. |
| 5 | **Môi trường kiểm thử** | Môi trường Integration QA cô lập cho NotificationEventProcessor, RabbitMqNotificationWorker, EmailDispatcher và LegacyNotificationImporter; NotificationDbContext riêng, RabbitMQ broker/channel giả lập theo dõi ExchangeDeclare/QueueDeclare/BasicAck/BasicNack(requeue) và Dead-Letter Queue `jamesthew.notification.dead.queue`; spy cho NotificationsHub, ContestLiveHub, FCM và SMTP; không kết nối dịch vụ ngoài. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và cấu hình dữ liệu nền/stub: Consumer A nhận `subscription.activated` hợp lệ. 2) Đóng gói payload sự kiện (IntegrationEventEnvelope v1 hoặc legacy JSON) và kích hoạt: Xử lý thành công không lỗi. 3) Theo dõi luồng xử lý tại `NotificationEventProcessor` / `RabbitMqNotificationWorker` (hoặc Importer/EmailDispatcher). 4) Truy vấn lại SQL (`Notifications`, `NotificationRecipients`, `ImportMarkers`) và đối chiếu spy: Kiểm tra lệnh gọi `BasicAckAsync` / `BasicNackAsync(requeue)`, cờ `workerStatus.IsReady` và hàng đợi DLQ. 5) Xác nhận hành vi ACK/NACK/DLQ và tính lũy đẳng khi phát lại cùng sự kiện; lưu log đã che PII. |
| 7 | **Dữ liệu để kiểm thử** | Mục tiêu: Sự kiện hợp lệ trên Topic Queue xử lý xong -> gọi `BasicAckAsync(deliveryTag, multiple: false)`; Thiết lập Broker: Consumer A nhận `subscription.activated` hợp lệ; Kịch bản: Xử lý thành công không lỗi. |
| 8 | **Kết quả mong đợi** | Gọi `BasicAckAsync` đúng 1 lần sau khi `SaveChangesAsync` hoàn tất. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: RabbitMqNotificationWorker (ExecuteAsync/HandleDeliveryAsync/CloseConnectionsAsync); NotificationWorkerStatus. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 281. NOT-EVENT-0281 — RabbitMQ Consumer Worker — Sự kiện hợp lệ trên `VipWebNotifQueue` xử lý xong -> gọi `BasicAckAsync` [NOT-EVENT-0281]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 281 |
| 2 | **ID/Mã kiểm thử** | NOT-EVENT-0281 |
| 3 | **Tên kiểm thử** | RabbitMQ Consumer Worker — Sự kiện hợp lệ trên `VipWebNotifQueue` xử lý xong -> gọi `BasicAckAsync` [NOT-EVENT-0281] |
| 4 | **Mô tả kiểm thử** | Xác minh kiến trúc hàng đợi, cơ chế xác nhận tin nhắn ACK/NACK/DLQ và khả năng tự phục hồi của `RabbitMqNotificationWorker`: Sự kiện hợp lệ trên `VipWebNotifQueue` xử lý xong -> gọi `BasicAckAsync`. |
| 5 | **Môi trường kiểm thử** | Môi trường Integration QA cô lập cho NotificationEventProcessor, RabbitMqNotificationWorker, EmailDispatcher và LegacyNotificationImporter; NotificationDbContext riêng, RabbitMQ broker/channel giả lập theo dõi ExchangeDeclare/QueueDeclare/BasicAck/BasicNack(requeue) và Dead-Letter Queue `jamesthew.notification.dead.queue`; spy cho NotificationsHub, ContestLiveHub, FCM và SMTP; không kết nối dịch vụ ngoài. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và cấu hình dữ liệu nền/stub: Consumer B nhận `ChefRecipePublishedEvent` hợp lệ. 2) Đóng gói payload sự kiện (IntegrationEventEnvelope v1 hoặc legacy JSON) và kích hoạt: Xử lý thành công. 3) Theo dõi luồng xử lý tại `NotificationEventProcessor` / `RabbitMqNotificationWorker` (hoặc Importer/EmailDispatcher). 4) Truy vấn lại SQL (`Notifications`, `NotificationRecipients`, `ImportMarkers`) và đối chiếu spy: Kiểm tra lệnh gọi `BasicAckAsync` / `BasicNackAsync(requeue)`, cờ `workerStatus.IsReady` và hàng đợi DLQ. 5) Xác nhận hành vi ACK/NACK/DLQ và tính lũy đẳng khi phát lại cùng sự kiện; lưu log đã che PII. |
| 7 | **Dữ liệu để kiểm thử** | Mục tiêu: Sự kiện hợp lệ trên `VipWebNotifQueue` xử lý xong -> gọi `BasicAckAsync`; Thiết lập Broker: Consumer B nhận `ChefRecipePublishedEvent` hợp lệ; Kịch bản: Xử lý thành công. |
| 8 | **Kết quả mong đợi** | Gọi `BasicAckAsync` đúng `deliveryTag`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: RabbitMqNotificationWorker (ExecuteAsync/HandleDeliveryAsync/CloseConnectionsAsync); NotificationWorkerStatus. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 282. NOT-EVENT-0282 — RabbitMQ Consumer Worker — Sự kiện hợp lệ trên `VipEmailNotifQueue` xử lý xong -> gọi `BasicAckAsync` [NOT-EVENT-0282]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 282 |
| 2 | **ID/Mã kiểm thử** | NOT-EVENT-0282 |
| 3 | **Tên kiểm thử** | RabbitMQ Consumer Worker — Sự kiện hợp lệ trên `VipEmailNotifQueue` xử lý xong -> gọi `BasicAckAsync` [NOT-EVENT-0282] |
| 4 | **Mô tả kiểm thử** | Xác minh kiến trúc hàng đợi, cơ chế xác nhận tin nhắn ACK/NACK/DLQ và khả năng tự phục hồi của `RabbitMqNotificationWorker`: Sự kiện hợp lệ trên `VipEmailNotifQueue` xử lý xong -> gọi `BasicAckAsync`. |
| 5 | **Môi trường kiểm thử** | Môi trường Integration QA cô lập cho NotificationEventProcessor, RabbitMqNotificationWorker, EmailDispatcher và LegacyNotificationImporter; NotificationDbContext riêng, RabbitMQ broker/channel giả lập theo dõi ExchangeDeclare/QueueDeclare/BasicAck/BasicNack(requeue) và Dead-Letter Queue `jamesthew.notification.dead.queue`; spy cho NotificationsHub, ContestLiveHub, FCM và SMTP; không kết nối dịch vụ ngoài. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và cấu hình dữ liệu nền/stub: Consumer C nhận `ChefRecipePublishedEvent` hợp lệ. 2) Đóng gói payload sự kiện (IntegrationEventEnvelope v1 hoặc legacy JSON) và kích hoạt: Xử lý thành công. 3) Theo dõi luồng xử lý tại `NotificationEventProcessor` / `RabbitMqNotificationWorker` (hoặc Importer/EmailDispatcher). 4) Truy vấn lại SQL (`Notifications`, `NotificationRecipients`, `ImportMarkers`) và đối chiếu spy: Kiểm tra lệnh gọi `BasicAckAsync` / `BasicNackAsync(requeue)`, cờ `workerStatus.IsReady` và hàng đợi DLQ. 5) Xác nhận hành vi ACK/NACK/DLQ và tính lũy đẳng khi phát lại cùng sự kiện; lưu log đã che PII. |
| 7 | **Dữ liệu để kiểm thử** | Mục tiêu: Sự kiện hợp lệ trên `VipEmailNotifQueue` xử lý xong -> gọi `BasicAckAsync`; Thiết lập Broker: Consumer C nhận `ChefRecipePublishedEvent` hợp lệ; Kịch bản: Xử lý thành công. |
| 8 | **Kết quả mong đợi** | Gọi `BasicAckAsync` đúng `deliveryTag`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: RabbitMqNotificationWorker (ExecuteAsync/HandleDeliveryAsync/CloseConnectionsAsync); NotificationWorkerStatus. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 283. NOT-EVENT-0283 — RabbitMQ Consumer Worker — Routing key lạ không hỗ trợ (ví dụ `catalog.category.deleted`) -> ghi log warning và vẫn `BasicAckAsync` để không kẹt hàng đợi [NOT-EVENT-0283]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 283 |
| 2 | **ID/Mã kiểm thử** | NOT-EVENT-0283 |
| 3 | **Tên kiểm thử** | RabbitMQ Consumer Worker — Routing key lạ không hỗ trợ (ví dụ `catalog.category.deleted`) -> ghi log warning và vẫn `BasicAckAsync` để không kẹt hàng đợi [NOT-EVENT-0283] |
| 4 | **Mô tả kiểm thử** | Xác minh kiến trúc hàng đợi, cơ chế xác nhận tin nhắn ACK/NACK/DLQ và khả năng tự phục hồi của `RabbitMqNotificationWorker`: Routing key lạ không hỗ trợ (ví dụ `catalog.category.deleted`) -> ghi log warning và vẫn `BasicAckAsync` để không kẹt hàng đợi. |
| 5 | **Môi trường kiểm thử** | Môi trường Integration QA cô lập cho NotificationEventProcessor, RabbitMqNotificationWorker, EmailDispatcher và LegacyNotificationImporter; NotificationDbContext riêng, RabbitMQ broker/channel giả lập theo dõi ExchangeDeclare/QueueDeclare/BasicAck/BasicNack(requeue) và Dead-Letter Queue `jamesthew.notification.dead.queue`; spy cho NotificationsHub, ContestLiveHub, FCM và SMTP; không kết nối dịch vụ ngoài. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và cấu hình dữ liệu nền/stub: Consumer A nhận routing key không nằm trong switch. 2) Đóng gói payload sự kiện (IntegrationEventEnvelope v1 hoặc legacy JSON) và kích hoạt: Payload JSON bất kỳ. 3) Theo dõi luồng xử lý tại `NotificationEventProcessor` / `RabbitMqNotificationWorker` (hoặc Importer/EmailDispatcher). 4) Truy vấn lại SQL (`Notifications`, `NotificationRecipients`, `ImportMarkers`) và đối chiếu spy: Kiểm tra lệnh gọi `BasicAckAsync` / `BasicNackAsync(requeue)`, cờ `workerStatus.IsReady` và hàng đợi DLQ. 5) Xác nhận hành vi ACK/NACK/DLQ và tính lũy đẳng khi phát lại cùng sự kiện; lưu log đã che PII. |
| 7 | **Dữ liệu để kiểm thử** | Mục tiêu: Routing key lạ không hỗ trợ (ví dụ `catalog.category.deleted`) -> ghi log warning và vẫn `BasicAckAsync` để không kẹt hàng đợi; Thiết lập Broker: Consumer A nhận routing key không nằm trong switch; Kịch bản: Payload JSON bất kỳ. |
| 8 | **Kết quả mong đợi** | `NotificationEventProcessor` ghi `LogWarning("Ignoring unsupported integration event...")` và worker gửi `BasicAckAsync` (không đẩy vào vòng lặp retry). |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: RabbitMqNotificationWorker (ExecuteAsync/HandleDeliveryAsync/CloseConnectionsAsync); NotificationWorkerStatus. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 284. NOT-EVENT-0284 — RabbitMQ Consumer Worker — Poison message: JSON cắt cụt `{"payload":` trên Topic Queue -> `BasicNackAsync(requeue: false)` đẩy thẳng sang DLQ [NOT-EVENT-0284]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 284 |
| 2 | **ID/Mã kiểm thử** | NOT-EVENT-0284 |
| 3 | **Tên kiểm thử** | RabbitMQ Consumer Worker — Poison message: JSON cắt cụt `{"payload":` trên Topic Queue -> `BasicNackAsync(requeue: false)` đẩy thẳng sang DLQ [NOT-EVENT-0284] |
| 4 | **Mô tả kiểm thử** | Xác minh kiến trúc hàng đợi, cơ chế xác nhận tin nhắn ACK/NACK/DLQ và khả năng tự phục hồi của `RabbitMqNotificationWorker`: Poison message: JSON cắt cụt `{"payload":` trên Topic Queue -> `BasicNackAsync(requeue: false)` đẩy thẳng sang DLQ. |
| 5 | **Môi trường kiểm thử** | Môi trường Integration QA cô lập cho NotificationEventProcessor, RabbitMqNotificationWorker, EmailDispatcher và LegacyNotificationImporter; NotificationDbContext riêng, RabbitMQ broker/channel giả lập theo dõi ExchangeDeclare/QueueDeclare/BasicAck/BasicNack(requeue) và Dead-Letter Queue `jamesthew.notification.dead.queue`; spy cho NotificationsHub, ContestLiveHub, FCM và SMTP; không kết nối dịch vụ ngoài. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và cấu hình dữ liệu nền/stub: Consumer A nhận mảng byte JSON lỗi cú pháp. 2) Đóng gói payload sự kiện (IntegrationEventEnvelope v1 hoặc legacy JSON) và kích hoạt: Ném `JsonException` khi deserialize. 3) Theo dõi luồng xử lý tại `NotificationEventProcessor` / `RabbitMqNotificationWorker` (hoặc Importer/EmailDispatcher). 4) Truy vấn lại SQL (`Notifications`, `NotificationRecipients`, `ImportMarkers`) và đối chiếu spy: Kiểm tra lệnh gọi `BasicAckAsync` / `BasicNackAsync(requeue)`, cờ `workerStatus.IsReady` và hàng đợi DLQ. 5) Xác nhận hành vi ACK/NACK/DLQ và tính lũy đẳng khi phát lại cùng sự kiện; lưu log đã che PII. |
| 7 | **Dữ liệu để kiểm thử** | Mục tiêu: Poison message: JSON cắt cụt `{"payload":` trên Topic Queue -> `BasicNackAsync(requeue: false)` đẩy thẳng sang DLQ; Thiết lập Broker: Consumer A nhận mảng byte JSON lỗi cú pháp; Kịch bản: Ném `JsonException` khi deserialize. |
| 8 | **Kết quả mong đợi** | `isMalformedMessage == true` -> gọi `BasicNackAsync(deliveryTag, multiple: false, requeue: false)` chuyển tin hỏng sang `jamesthew.notification.dead.queue`, tránh kẹt consumer vô hạn! |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: RabbitMqNotificationWorker (ExecuteAsync/HandleDeliveryAsync/CloseConnectionsAsync); NotificationWorkerStatus. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 285. NOT-EVENT-0285 — RabbitMQ Consumer Worker — Poison message: Envelope có `"payload": null` -> ném `JsonException` -> `BasicNackAsync(requeue: false)` sang DLQ [NOT-EVENT-0285]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 285 |
| 2 | **ID/Mã kiểm thử** | NOT-EVENT-0285 |
| 3 | **Tên kiểm thử** | RabbitMQ Consumer Worker — Poison message: Envelope có `"payload": null` -> ném `JsonException` -> `BasicNackAsync(requeue: false)` sang DLQ [NOT-EVENT-0285] |
| 4 | **Mô tả kiểm thử** | Xác minh kiến trúc hàng đợi, cơ chế xác nhận tin nhắn ACK/NACK/DLQ và khả năng tự phục hồi của `RabbitMqNotificationWorker`: Poison message: Envelope có `"payload": null` -> ném `JsonException` -> `BasicNackAsync(requeue: false)` sang DLQ. |
| 5 | **Môi trường kiểm thử** | Môi trường Integration QA cô lập cho NotificationEventProcessor, RabbitMqNotificationWorker, EmailDispatcher và LegacyNotificationImporter; NotificationDbContext riêng, RabbitMQ broker/channel giả lập theo dõi ExchangeDeclare/QueueDeclare/BasicAck/BasicNack(requeue) và Dead-Letter Queue `jamesthew.notification.dead.queue`; spy cho NotificationsHub, ContestLiveHub, FCM và SMTP; không kết nối dịch vụ ngoài. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và cấu hình dữ liệu nền/stub: Consumer A nhận `{"eventId":"1","payload":null}`. 2) Đóng gói payload sự kiện (IntegrationEventEnvelope v1 hoặc legacy JSON) và kích hoạt: `IntegrationEventSerializer` ném `JsonException`. 3) Theo dõi luồng xử lý tại `NotificationEventProcessor` / `RabbitMqNotificationWorker` (hoặc Importer/EmailDispatcher). 4) Truy vấn lại SQL (`Notifications`, `NotificationRecipients`, `ImportMarkers`) và đối chiếu spy: Kiểm tra lệnh gọi `BasicAckAsync` / `BasicNackAsync(requeue)`, cờ `workerStatus.IsReady` và hàng đợi DLQ. 5) Xác nhận hành vi ACK/NACK/DLQ và tính lũy đẳng khi phát lại cùng sự kiện; lưu log đã che PII. |
| 7 | **Dữ liệu để kiểm thử** | Mục tiêu: Poison message: Envelope có `"payload": null` -> ném `JsonException` -> `BasicNackAsync(requeue: false)` sang DLQ; Thiết lập Broker: Consumer A nhận `{"eventId":"1","payload":null}`; Kịch bản: `IntegrationEventSerializer` ném `JsonException`. |
| 8 | **Kết quả mong đợi** | Gọi `BasicNackAsync(..., requeue: false)` đẩy vào DLQ. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: RabbitMqNotificationWorker (ExecuteAsync/HandleDeliveryAsync/CloseConnectionsAsync); NotificationWorkerStatus. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 286. NOT-EVENT-0286 — RabbitMQ Consumer Worker — Poison message: JSON lỗi trên `VipWebNotifQueue` -> `BasicNackAsync(requeue: false)` sang DLQ [NOT-EVENT-0286]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 286 |
| 2 | **ID/Mã kiểm thử** | NOT-EVENT-0286 |
| 3 | **Tên kiểm thử** | RabbitMQ Consumer Worker — Poison message: JSON lỗi trên `VipWebNotifQueue` -> `BasicNackAsync(requeue: false)` sang DLQ [NOT-EVENT-0286] |
| 4 | **Mô tả kiểm thử** | Xác minh kiến trúc hàng đợi, cơ chế xác nhận tin nhắn ACK/NACK/DLQ và khả năng tự phục hồi của `RabbitMqNotificationWorker`: Poison message: JSON lỗi trên `VipWebNotifQueue` -> `BasicNackAsync(requeue: false)` sang DLQ. |
| 5 | **Môi trường kiểm thử** | Môi trường Integration QA cô lập cho NotificationEventProcessor, RabbitMqNotificationWorker, EmailDispatcher và LegacyNotificationImporter; NotificationDbContext riêng, RabbitMQ broker/channel giả lập theo dõi ExchangeDeclare/QueueDeclare/BasicAck/BasicNack(requeue) và Dead-Letter Queue `jamesthew.notification.dead.queue`; spy cho NotificationsHub, ContestLiveHub, FCM và SMTP; không kết nối dịch vụ ngoài. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và cấu hình dữ liệu nền/stub: Consumer B nhận chuỗi không phải JSON `<<<bad>>>`. 2) Đóng gói payload sự kiện (IntegrationEventEnvelope v1 hoặc legacy JSON) và kích hoạt: Ném `JsonException`. 3) Theo dõi luồng xử lý tại `NotificationEventProcessor` / `RabbitMqNotificationWorker` (hoặc Importer/EmailDispatcher). 4) Truy vấn lại SQL (`Notifications`, `NotificationRecipients`, `ImportMarkers`) và đối chiếu spy: Kiểm tra lệnh gọi `BasicAckAsync` / `BasicNackAsync(requeue)`, cờ `workerStatus.IsReady` và hàng đợi DLQ. 5) Xác nhận hành vi ACK/NACK/DLQ và tính lũy đẳng khi phát lại cùng sự kiện; lưu log đã che PII. |
| 7 | **Dữ liệu để kiểm thử** | Mục tiêu: Poison message: JSON lỗi trên `VipWebNotifQueue` -> `BasicNackAsync(requeue: false)` sang DLQ; Thiết lập Broker: Consumer B nhận chuỗi không phải JSON `<<<bad>>>`; Kịch bản: Ném `JsonException`. |
| 8 | **Kết quả mong đợi** | Gọi `BasicNackAsync(..., requeue: false)`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: RabbitMqNotificationWorker (ExecuteAsync/HandleDeliveryAsync/CloseConnectionsAsync); NotificationWorkerStatus. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 287. NOT-EVENT-0287 — RabbitMQ Consumer Worker — Poison message: JSON lỗi trên `VipEmailNotifQueue` -> `BasicNackAsync(requeue: false)` sang DLQ [NOT-EVENT-0287]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 287 |
| 2 | **ID/Mã kiểm thử** | NOT-EVENT-0287 |
| 3 | **Tên kiểm thử** | RabbitMQ Consumer Worker — Poison message: JSON lỗi trên `VipEmailNotifQueue` -> `BasicNackAsync(requeue: false)` sang DLQ [NOT-EVENT-0287] |
| 4 | **Mô tả kiểm thử** | Xác minh kiến trúc hàng đợi, cơ chế xác nhận tin nhắn ACK/NACK/DLQ và khả năng tự phục hồi của `RabbitMqNotificationWorker`: Poison message: JSON lỗi trên `VipEmailNotifQueue` -> `BasicNackAsync(requeue: false)` sang DLQ. |
| 5 | **Môi trường kiểm thử** | Môi trường Integration QA cô lập cho NotificationEventProcessor, RabbitMqNotificationWorker, EmailDispatcher và LegacyNotificationImporter; NotificationDbContext riêng, RabbitMQ broker/channel giả lập theo dõi ExchangeDeclare/QueueDeclare/BasicAck/BasicNack(requeue) và Dead-Letter Queue `jamesthew.notification.dead.queue`; spy cho NotificationsHub, ContestLiveHub, FCM và SMTP; không kết nối dịch vụ ngoài. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và cấu hình dữ liệu nền/stub: Consumer C nhận chuỗi JSON hỏng. 2) Đóng gói payload sự kiện (IntegrationEventEnvelope v1 hoặc legacy JSON) và kích hoạt: Ném `JsonException`. 3) Theo dõi luồng xử lý tại `NotificationEventProcessor` / `RabbitMqNotificationWorker` (hoặc Importer/EmailDispatcher). 4) Truy vấn lại SQL (`Notifications`, `NotificationRecipients`, `ImportMarkers`) và đối chiếu spy: Kiểm tra lệnh gọi `BasicAckAsync` / `BasicNackAsync(requeue)`, cờ `workerStatus.IsReady` và hàng đợi DLQ. 5) Xác nhận hành vi ACK/NACK/DLQ và tính lũy đẳng khi phát lại cùng sự kiện; lưu log đã che PII. |
| 7 | **Dữ liệu để kiểm thử** | Mục tiêu: Poison message: JSON lỗi trên `VipEmailNotifQueue` -> `BasicNackAsync(requeue: false)` sang DLQ; Thiết lập Broker: Consumer C nhận chuỗi JSON hỏng; Kịch bản: Ném `JsonException`. |
| 8 | **Kết quả mong đợi** | Gọi `BasicNackAsync(..., requeue: false)`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: RabbitMqNotificationWorker (ExecuteAsync/HandleDeliveryAsync/CloseConnectionsAsync); NotificationWorkerStatus. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 288. NOT-EVENT-0288 — RabbitMQ Consumer Worker — Lỗi hạ tầng tạm thời: SQL Server timeout (`DbUpdateException` / `SqlException`) -> `BasicNackAsync(requeue: true)` để xử lý lại [NOT-EVENT-0288]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 288 |
| 2 | **ID/Mã kiểm thử** | NOT-EVENT-0288 |
| 3 | **Tên kiểm thử** | RabbitMQ Consumer Worker — Lỗi hạ tầng tạm thời: SQL Server timeout (`DbUpdateException` / `SqlException`) -> `BasicNackAsync(requeue: true)` để xử lý lại [NOT-EVENT-0288] |
| 4 | **Mô tả kiểm thử** | Xác minh kiến trúc hàng đợi, cơ chế xác nhận tin nhắn ACK/NACK/DLQ và khả năng tự phục hồi của `RabbitMqNotificationWorker`: Lỗi hạ tầng tạm thời: SQL Server timeout (`DbUpdateException` / `SqlException`) -> `BasicNackAsync(requeue: true)` để xử lý lại. |
| 5 | **Môi trường kiểm thử** | Môi trường Integration QA cô lập cho NotificationEventProcessor, RabbitMqNotificationWorker, EmailDispatcher và LegacyNotificationImporter; NotificationDbContext riêng, RabbitMQ broker/channel giả lập theo dõi ExchangeDeclare/QueueDeclare/BasicAck/BasicNack(requeue) và Dead-Letter Queue `jamesthew.notification.dead.queue`; spy cho NotificationsHub, ContestLiveHub, FCM và SMTP; không kết nối dịch vụ ngoài. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và cấu hình dữ liệu nền/stub: Giả lập `NotificationDbContext.SaveChangesAsync` ném `DbUpdateException`. 2) Đóng gói payload sự kiện (IntegrationEventEnvelope v1 hoặc legacy JSON) và kích hoạt: Consumer A xử lý `contest.created` hợp lệ nhưng SQL đang nghẽn. 3) Theo dõi luồng xử lý tại `NotificationEventProcessor` / `RabbitMqNotificationWorker` (hoặc Importer/EmailDispatcher). 4) Truy vấn lại SQL (`Notifications`, `NotificationRecipients`, `ImportMarkers`) và đối chiếu spy: Kiểm tra lệnh gọi `BasicAckAsync` / `BasicNackAsync(requeue)`, cờ `workerStatus.IsReady` và hàng đợi DLQ. 5) Xác nhận hành vi ACK/NACK/DLQ và tính lũy đẳng khi phát lại cùng sự kiện; lưu log đã che PII. |
| 7 | **Dữ liệu để kiểm thử** | Mục tiêu: Lỗi hạ tầng tạm thời: SQL Server timeout (`DbUpdateException` / `SqlException`) -> `BasicNackAsync(requeue: true)` để xử lý lại; Thiết lập Broker: Giả lập `NotificationDbContext.SaveChangesAsync` ném `DbUpdateException`; Kịch bản: Consumer A xử lý `contest.created` hợp lệ nhưng SQL đang nghẽn. |
| 8 | **Kết quả mong đợi** | `exception is not JsonException` -> gọi `BasicNackAsync(deliveryTag, multiple: false, requeue: true)` giữ lại message để thử lại khi SQL hồi phục! |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: RabbitMqNotificationWorker (ExecuteAsync/HandleDeliveryAsync/CloseConnectionsAsync); NotificationWorkerStatus. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 289. NOT-EVENT-0289 — RabbitMQ Consumer Worker — Lỗi tạm thời trên SignalR Hub khi gửi realtime -> `BasicNackAsync(requeue: true)` và khi chạy lại không nhân đôi bản ghi nhờ EventKey [NOT-EVENT-0289]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 289 |
| 2 | **ID/Mã kiểm thử** | NOT-EVENT-0289 |
| 3 | **Tên kiểm thử** | RabbitMQ Consumer Worker — Lỗi tạm thời trên SignalR Hub khi gửi realtime -> `BasicNackAsync(requeue: true)` và khi chạy lại không nhân đôi bản ghi nhờ EventKey [NOT-EVENT-0289] |
| 4 | **Mô tả kiểm thử** | Xác minh kiến trúc hàng đợi, cơ chế xác nhận tin nhắn ACK/NACK/DLQ và khả năng tự phục hồi của `RabbitMqNotificationWorker`: Lỗi tạm thời trên SignalR Hub khi gửi realtime -> `BasicNackAsync(requeue: true)` và khi chạy lại không nhân đôi bản ghi nhờ EventKey. |
| 5 | **Môi trường kiểm thử** | Môi trường Integration QA cô lập cho NotificationEventProcessor, RabbitMqNotificationWorker, EmailDispatcher và LegacyNotificationImporter; NotificationDbContext riêng, RabbitMQ broker/channel giả lập theo dõi ExchangeDeclare/QueueDeclare/BasicAck/BasicNack(requeue) và Dead-Letter Queue `jamesthew.notification.dead.queue`; spy cho NotificationsHub, ContestLiveHub, FCM và SMTP; không kết nối dịch vụ ngoài. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và cấu hình dữ liệu nền/stub: Lần 1 SignalR ném `InvalidOperationException` sau khi lưu SQL; lần 2 SignalR bình thường. 2) Đóng gói payload sự kiện (IntegrationEventEnvelope v1 hoặc legacy JSON) và kích hoạt: Message được requeue và xử lý lần 2. 3) Theo dõi luồng xử lý tại `NotificationEventProcessor` / `RabbitMqNotificationWorker` (hoặc Importer/EmailDispatcher). 4) Truy vấn lại SQL (`Notifications`, `NotificationRecipients`, `ImportMarkers`) và đối chiếu spy: Kiểm tra lệnh gọi `BasicAckAsync` / `BasicNackAsync(requeue)`, cờ `workerStatus.IsReady` và hàng đợi DLQ. 5) Xác nhận hành vi ACK/NACK/DLQ và tính lũy đẳng khi phát lại cùng sự kiện; lưu log đã che PII. |
| 7 | **Dữ liệu để kiểm thử** | Mục tiêu: Lỗi tạm thời trên SignalR Hub khi gửi realtime -> `BasicNackAsync(requeue: true)` và khi chạy lại không nhân đôi bản ghi nhờ EventKey; Thiết lập Broker: Lần 1 SignalR ném `InvalidOperationException` sau khi lưu SQL; lần 2 SignalR bình thường; Kịch bản: Message được requeue và xử lý lần 2. |
| 8 | **Kết quả mong đợi** | Lần 1 NACK `requeue: true`; lần 2 `AddNotificationsAsync` phát hiện `EventKey` đã có trong SQL nên không chèn trùng dòng DB và ACK sạch! |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: RabbitMqNotificationWorker (ExecuteAsync/HandleDeliveryAsync/CloseConnectionsAsync); NotificationWorkerStatus. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 290. NOT-EVENT-0290 — RabbitMQ Consumer Worker — Mất kết nối RabbitMQ đột ngột (`ConnectionShutdownAsync`) -> hạ `workerStatus.IsReady = false` và tự kết nối lại sau 5 giây [NOT-EVENT-0290]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 290 |
| 2 | **ID/Mã kiểm thử** | NOT-EVENT-0290 |
| 3 | **Tên kiểm thử** | RabbitMQ Consumer Worker — Mất kết nối RabbitMQ đột ngột (`ConnectionShutdownAsync`) -> hạ `workerStatus.IsReady = false` và tự kết nối lại sau 5 giây [NOT-EVENT-0290] |
| 4 | **Mô tả kiểm thử** | Xác minh kiến trúc hàng đợi, cơ chế xác nhận tin nhắn ACK/NACK/DLQ và khả năng tự phục hồi của `RabbitMqNotificationWorker`: Mất kết nối RabbitMQ đột ngột (`ConnectionShutdownAsync`) -> hạ `workerStatus.IsReady = false` và tự kết nối lại sau 5 giây. |
| 5 | **Môi trường kiểm thử** | Môi trường Integration QA cô lập cho NotificationEventProcessor, RabbitMqNotificationWorker, EmailDispatcher và LegacyNotificationImporter; NotificationDbContext riêng, RabbitMQ broker/channel giả lập theo dõi ExchangeDeclare/QueueDeclare/BasicAck/BasicNack(requeue) và Dead-Letter Queue `jamesthew.notification.dead.queue`; spy cho NotificationsHub, ContestLiveHub, FCM và SMTP; không kết nối dịch vụ ngoài. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và cấu hình dữ liệu nền/stub: Kích hoạt sự kiện `ConnectionShutdownAsync` trên connection đang mở. 2) Đóng gói payload sự kiện (IntegrationEventEnvelope v1 hoặc legacy JSON) và kích hoạt: Sau 5s broker mở lại. 3) Theo dõi luồng xử lý tại `NotificationEventProcessor` / `RabbitMqNotificationWorker` (hoặc Importer/EmailDispatcher). 4) Truy vấn lại SQL (`Notifications`, `NotificationRecipients`, `ImportMarkers`) và đối chiếu spy: Kiểm tra lệnh gọi `BasicAckAsync` / `BasicNackAsync(requeue)`, cờ `workerStatus.IsReady` và hàng đợi DLQ. 5) Xác nhận hành vi ACK/NACK/DLQ và tính lũy đẳng khi phát lại cùng sự kiện; lưu log đã che PII. |
| 7 | **Dữ liệu để kiểm thử** | Mục tiêu: Mất kết nối RabbitMQ đột ngột (`ConnectionShutdownAsync`) -> hạ `workerStatus.IsReady = false` và tự kết nối lại sau 5 giây; Thiết lập Broker: Kích hoạt sự kiện `ConnectionShutdownAsync` trên connection đang mở; Kịch bản: Sau 5s broker mở lại. |
| 8 | **Kết quả mong đợi** | `workerStatus.IsReady` chuyển ngay về `false` (`/health` báo 503), đóng channel cũ và kết nối lại thành công nâng `IsReady = true`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: RabbitMqNotificationWorker (ExecuteAsync/HandleDeliveryAsync/CloseConnectionsAsync); NotificationWorkerStatus. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 291. NOT-EVENT-0291 — RabbitMQ Consumer Worker — RabbitMQ chưa sẵn sàng lúc khởi động -> worker bắt lỗi, giữ `IsReady = false` và retry mỗi 5 giây không làm sập process [NOT-EVENT-0291]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 291 |
| 2 | **ID/Mã kiểm thử** | NOT-EVENT-0291 |
| 3 | **Tên kiểm thử** | RabbitMQ Consumer Worker — RabbitMQ chưa sẵn sàng lúc khởi động -> worker bắt lỗi, giữ `IsReady = false` và retry mỗi 5 giây không làm sập process [NOT-EVENT-0291] |
| 4 | **Mô tả kiểm thử** | Xác minh kiến trúc hàng đợi, cơ chế xác nhận tin nhắn ACK/NACK/DLQ và khả năng tự phục hồi của `RabbitMqNotificationWorker`: RabbitMQ chưa sẵn sàng lúc khởi động -> worker bắt lỗi, giữ `IsReady = false` và retry mỗi 5 giây không làm sập process. |
| 5 | **Môi trường kiểm thử** | Môi trường Integration QA cô lập cho NotificationEventProcessor, RabbitMqNotificationWorker, EmailDispatcher và LegacyNotificationImporter; NotificationDbContext riêng, RabbitMQ broker/channel giả lập theo dõi ExchangeDeclare/QueueDeclare/BasicAck/BasicNack(requeue) và Dead-Letter Queue `jamesthew.notification.dead.queue`; spy cho NotificationsHub, ContestLiveHub, FCM và SMTP; không kết nối dịch vụ ngoài. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và cấu hình dữ liệu nền/stub: Broker từ chối kết nối ở 2 lần thử đầu, thành công ở lần thử thứ 3. 2) Đóng gói payload sự kiện (IntegrationEventEnvelope v1 hoặc legacy JSON) và kích hoạt: Khởi chạy `ExecuteAsync`. 3) Theo dõi luồng xử lý tại `NotificationEventProcessor` / `RabbitMqNotificationWorker` (hoặc Importer/EmailDispatcher). 4) Truy vấn lại SQL (`Notifications`, `NotificationRecipients`, `ImportMarkers`) và đối chiếu spy: Kiểm tra lệnh gọi `BasicAckAsync` / `BasicNackAsync(requeue)`, cờ `workerStatus.IsReady` và hàng đợi DLQ. 5) Xác nhận hành vi ACK/NACK/DLQ và tính lũy đẳng khi phát lại cùng sự kiện; lưu log đã che PII. |
| 7 | **Dữ liệu để kiểm thử** | Mục tiêu: RabbitMQ chưa sẵn sàng lúc khởi động -> worker bắt lỗi, giữ `IsReady = false` và retry mỗi 5 giây không làm sập process; Thiết lập Broker: Broker từ chối kết nối ở 2 lần thử đầu, thành công ở lần thử thứ 3; Kịch bản: Khởi chạy `ExecuteAsync`. |
| 8 | **Kết quả mong đợi** | Host web vẫn sống, `/health` trả 503 trong lúc chờ và chuyển sang 200 ngay khi lần thử thứ 3 thành công. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: RabbitMqNotificationWorker (ExecuteAsync/HandleDeliveryAsync/CloseConnectionsAsync); NotificationWorkerStatus. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 292. NOT-EVENT-0292 — RabbitMQ Consumer Worker — Channel đã bị đóng trước thời điểm gửi ACK -> kiểm tra `if (channel.IsOpen)` ngăn văng `AlreadyClosedException` [NOT-EVENT-0292]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 292 |
| 2 | **ID/Mã kiểm thử** | NOT-EVENT-0292 |
| 3 | **Tên kiểm thử** | RabbitMQ Consumer Worker — Channel đã bị đóng trước thời điểm gửi ACK -> kiểm tra `if (channel.IsOpen)` ngăn văng `AlreadyClosedException` [NOT-EVENT-0292] |
| 4 | **Mô tả kiểm thử** | Xác minh kiến trúc hàng đợi, cơ chế xác nhận tin nhắn ACK/NACK/DLQ và khả năng tự phục hồi của `RabbitMqNotificationWorker`: Channel đã bị đóng trước thời điểm gửi ACK -> kiểm tra `if (channel.IsOpen)` ngăn văng `AlreadyClosedException`. |
| 5 | **Môi trường kiểm thử** | Môi trường Integration QA cô lập cho NotificationEventProcessor, RabbitMqNotificationWorker, EmailDispatcher và LegacyNotificationImporter; NotificationDbContext riêng, RabbitMQ broker/channel giả lập theo dõi ExchangeDeclare/QueueDeclare/BasicAck/BasicNack(requeue) và Dead-Letter Queue `jamesthew.notification.dead.queue`; spy cho NotificationsHub, ContestLiveHub, FCM và SMTP; không kết nối dịch vụ ngoài. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và cấu hình dữ liệu nền/stub: Giả lập `channel.IsOpen == false` ngay sau khi handler chạy xong. 2) Đóng gói payload sự kiện (IntegrationEventEnvelope v1 hoặc legacy JSON) và kích hoạt: Consumer hoàn tất xử lý. 3) Theo dõi luồng xử lý tại `NotificationEventProcessor` / `RabbitMqNotificationWorker` (hoặc Importer/EmailDispatcher). 4) Truy vấn lại SQL (`Notifications`, `NotificationRecipients`, `ImportMarkers`) và đối chiếu spy: Kiểm tra lệnh gọi `BasicAckAsync` / `BasicNackAsync(requeue)`, cờ `workerStatus.IsReady` và hàng đợi DLQ. 5) Xác nhận hành vi ACK/NACK/DLQ và tính lũy đẳng khi phát lại cùng sự kiện; lưu log đã che PII. |
| 7 | **Dữ liệu để kiểm thử** | Mục tiêu: Channel đã bị đóng trước thời điểm gửi ACK -> kiểm tra `if (channel.IsOpen)` ngăn văng `AlreadyClosedException`; Thiết lập Broker: Giả lập `channel.IsOpen == false` ngay sau khi handler chạy xong; Kịch bản: Consumer hoàn tất xử lý. |
| 8 | **Kết quả mong đợi** | Không gọi `BasicAckAsync` trên channel đã đóng, không làm crash background loop. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: RabbitMqNotificationWorker (ExecuteAsync/HandleDeliveryAsync/CloseConnectionsAsync); NotificationWorkerStatus. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 293. NOT-EVENT-0293 — RabbitMQ Consumer Worker — Channel đã bị đóng khi vào khối catch lỗi -> kiểm tra `if (channel.IsOpen)` ngăn lỗi chồng lỗi khi NACK [NOT-EVENT-0293]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 293 |
| 2 | **ID/Mã kiểm thử** | NOT-EVENT-0293 |
| 3 | **Tên kiểm thử** | RabbitMQ Consumer Worker — Channel đã bị đóng khi vào khối catch lỗi -> kiểm tra `if (channel.IsOpen)` ngăn lỗi chồng lỗi khi NACK [NOT-EVENT-0293] |
| 4 | **Mô tả kiểm thử** | Xác minh kiến trúc hàng đợi, cơ chế xác nhận tin nhắn ACK/NACK/DLQ và khả năng tự phục hồi của `RabbitMqNotificationWorker`: Channel đã bị đóng khi vào khối catch lỗi -> kiểm tra `if (channel.IsOpen)` ngăn lỗi chồng lỗi khi NACK. |
| 5 | **Môi trường kiểm thử** | Môi trường Integration QA cô lập cho NotificationEventProcessor, RabbitMqNotificationWorker, EmailDispatcher và LegacyNotificationImporter; NotificationDbContext riêng, RabbitMQ broker/channel giả lập theo dõi ExchangeDeclare/QueueDeclare/BasicAck/BasicNack(requeue) và Dead-Letter Queue `jamesthew.notification.dead.queue`; spy cho NotificationsHub, ContestLiveHub, FCM và SMTP; không kết nối dịch vụ ngoài. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và cấu hình dữ liệu nền/stub: Handler ném lỗi đồng thời `channel.IsOpen == false`. 2) Đóng gói payload sự kiện (IntegrationEventEnvelope v1 hoặc legacy JSON) và kích hoạt: Consumer vào catch. 3) Theo dõi luồng xử lý tại `NotificationEventProcessor` / `RabbitMqNotificationWorker` (hoặc Importer/EmailDispatcher). 4) Truy vấn lại SQL (`Notifications`, `NotificationRecipients`, `ImportMarkers`) và đối chiếu spy: Kiểm tra lệnh gọi `BasicAckAsync` / `BasicNackAsync(requeue)`, cờ `workerStatus.IsReady` và hàng đợi DLQ. 5) Xác nhận hành vi ACK/NACK/DLQ và tính lũy đẳng khi phát lại cùng sự kiện; lưu log đã che PII. |
| 7 | **Dữ liệu để kiểm thử** | Mục tiêu: Channel đã bị đóng khi vào khối catch lỗi -> kiểm tra `if (channel.IsOpen)` ngăn lỗi chồng lỗi khi NACK; Thiết lập Broker: Handler ném lỗi đồng thời `channel.IsOpen == false`; Kịch bản: Consumer vào catch. |
| 8 | **Kết quả mong đợi** | Ghi log lỗi gốc và thoát êm ái, không ném ngoại lệ thứ cấp từ `BasicNackAsync`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: RabbitMqNotificationWorker (ExecuteAsync/HandleDeliveryAsync/CloseConnectionsAsync); NotificationWorkerStatus. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 294. NOT-EVENT-0294 — RabbitMQ Consumer Worker — Mỗi message được xử lý trong một `AsyncServiceScope` độc lập (`CreateAsyncScope`) tránh rò rỉ ChangeTracker EF Core [NOT-EVENT-0294]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 294 |
| 2 | **ID/Mã kiểm thử** | NOT-EVENT-0294 |
| 3 | **Tên kiểm thử** | RabbitMQ Consumer Worker — Mỗi message được xử lý trong một `AsyncServiceScope` độc lập (`CreateAsyncScope`) tránh rò rỉ ChangeTracker EF Core [NOT-EVENT-0294] |
| 4 | **Mô tả kiểm thử** | Xác minh kiến trúc hàng đợi, cơ chế xác nhận tin nhắn ACK/NACK/DLQ và khả năng tự phục hồi của `RabbitMqNotificationWorker`: Mỗi message được xử lý trong một `AsyncServiceScope` độc lập (`CreateAsyncScope`) tránh rò rỉ ChangeTracker EF Core. |
| 5 | **Môi trường kiểm thử** | Môi trường Integration QA cô lập cho NotificationEventProcessor, RabbitMqNotificationWorker, EmailDispatcher và LegacyNotificationImporter; NotificationDbContext riêng, RabbitMQ broker/channel giả lập theo dõi ExchangeDeclare/QueueDeclare/BasicAck/BasicNack(requeue) và Dead-Letter Queue `jamesthew.notification.dead.queue`; spy cho NotificationsHub, ContestLiveHub, FCM và SMTP; không kết nối dịch vụ ngoài. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và cấu hình dữ liệu nền/stub: Gửi liên tiếp 2 message: message 1 lỗi DB, message 2 hợp lệ. 2) Đóng gói payload sự kiện (IntegrationEventEnvelope v1 hoặc legacy JSON) và kích hoạt: Xử lý tuần tự trên cùng worker. 3) Theo dõi luồng xử lý tại `NotificationEventProcessor` / `RabbitMqNotificationWorker` (hoặc Importer/EmailDispatcher). 4) Truy vấn lại SQL (`Notifications`, `NotificationRecipients`, `ImportMarkers`) và đối chiếu spy: Kiểm tra lệnh gọi `BasicAckAsync` / `BasicNackAsync(requeue)`, cờ `workerStatus.IsReady` và hàng đợi DLQ. 5) Xác nhận hành vi ACK/NACK/DLQ và tính lũy đẳng khi phát lại cùng sự kiện; lưu log đã che PII. |
| 7 | **Dữ liệu để kiểm thử** | Mục tiêu: Mỗi message được xử lý trong một `AsyncServiceScope` độc lập (`CreateAsyncScope`) tránh rò rỉ ChangeTracker EF Core; Thiết lập Broker: Gửi liên tiếp 2 message: message 1 lỗi DB, message 2 hợp lệ; Kịch bản: Xử lý tuần tự trên cùng worker. |
| 8 | **Kết quả mong đợi** | Message 2 dùng `NotificationDbContext` mới sạch hoàn toàn, không bị dính entity lỗi của Message 1. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: RabbitMqNotificationWorker (ExecuteAsync/HandleDeliveryAsync/CloseConnectionsAsync); NotificationWorkerStatus. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 295. NOT-EVENT-0295 — RabbitMQ Consumer Worker — Dừng dịch vụ (`StopAsync` / `stoppingToken` cancel) -> thoát vòng lặp ngay, đóng connection/channel và hạ `IsReady = false` [NOT-EVENT-0295]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 295 |
| 2 | **ID/Mã kiểm thử** | NOT-EVENT-0295 |
| 3 | **Tên kiểm thử** | RabbitMQ Consumer Worker — Dừng dịch vụ (`StopAsync` / `stoppingToken` cancel) -> thoát vòng lặp ngay, đóng connection/channel và hạ `IsReady = false` [NOT-EVENT-0295] |
| 4 | **Mô tả kiểm thử** | Xác minh kiến trúc hàng đợi, cơ chế xác nhận tin nhắn ACK/NACK/DLQ và khả năng tự phục hồi của `RabbitMqNotificationWorker`: Dừng dịch vụ (`StopAsync` / `stoppingToken` cancel) -> thoát vòng lặp ngay, đóng connection/channel và hạ `IsReady = false`. |
| 5 | **Môi trường kiểm thử** | Môi trường Integration QA cô lập cho NotificationEventProcessor, RabbitMqNotificationWorker, EmailDispatcher và LegacyNotificationImporter; NotificationDbContext riêng, RabbitMQ broker/channel giả lập theo dõi ExchangeDeclare/QueueDeclare/BasicAck/BasicNack(requeue) và Dead-Letter Queue `jamesthew.notification.dead.queue`; spy cho NotificationsHub, ContestLiveHub, FCM và SMTP; không kết nối dịch vụ ngoài. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và cấu hình dữ liệu nền/stub: Worker đang chạy ổn định (`IsReady = true`). 2) Đóng gói payload sự kiện (IntegrationEventEnvelope v1 hoặc legacy JSON) và kích hoạt: Gọi `StopAsync` khi host shutdown. 3) Theo dõi luồng xử lý tại `NotificationEventProcessor` / `RabbitMqNotificationWorker` (hoặc Importer/EmailDispatcher). 4) Truy vấn lại SQL (`Notifications`, `NotificationRecipients`, `ImportMarkers`) và đối chiếu spy: Kiểm tra lệnh gọi `BasicAckAsync` / `BasicNackAsync(requeue)`, cờ `workerStatus.IsReady` và hàng đợi DLQ. 5) Xác nhận hành vi ACK/NACK/DLQ và tính lũy đẳng khi phát lại cùng sự kiện; lưu log đã che PII. |
| 7 | **Dữ liệu để kiểm thử** | Mục tiêu: Dừng dịch vụ (`StopAsync` / `stoppingToken` cancel) -> thoát vòng lặp ngay, đóng connection/channel và hạ `IsReady = false`; Thiết lập Broker: Worker đang chạy ổn định (`IsReady = true`); Kịch bản: Gọi `StopAsync` khi host shutdown. |
| 8 | **Kết quả mong đợi** | `OperationCanceledException` được bắt sạch, `_channel` và `_connection` được `DisposeAsync`, `workerStatus.IsReady == false`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: RabbitMqNotificationWorker (ExecuteAsync/HandleDeliveryAsync/CloseConnectionsAsync); NotificationWorkerStatus. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 296. NOT-EVENT-0296 — RabbitMQ Consumer Worker — Kiểm thử ACK/NACK trên routing key `subscription.activated` khi payload rỗng 0 byte [NOT-EVENT-0296]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 296 |
| 2 | **ID/Mã kiểm thử** | NOT-EVENT-0296 |
| 3 | **Tên kiểm thử** | RabbitMQ Consumer Worker — Kiểm thử ACK/NACK trên routing key `subscription.activated` khi payload rỗng 0 byte [NOT-EVENT-0296] |
| 4 | **Mô tả kiểm thử** | Xác minh kiến trúc hàng đợi, cơ chế xác nhận tin nhắn ACK/NACK/DLQ và khả năng tự phục hồi của `RabbitMqNotificationWorker`: Kiểm thử ACK/NACK trên routing key `subscription.activated` khi payload rỗng 0 byte. |
| 5 | **Môi trường kiểm thử** | Môi trường Integration QA cô lập cho NotificationEventProcessor, RabbitMqNotificationWorker, EmailDispatcher và LegacyNotificationImporter; NotificationDbContext riêng, RabbitMQ broker/channel giả lập theo dõi ExchangeDeclare/QueueDeclare/BasicAck/BasicNack(requeue) và Dead-Letter Queue `jamesthew.notification.dead.queue`; spy cho NotificationsHub, ContestLiveHub, FCM và SMTP; không kết nối dịch vụ ngoài. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và cấu hình dữ liệu nền/stub: Queue `jamesthew.notification.queue`, routing key `subscription.activated`. 2) Đóng gói payload sự kiện (IntegrationEventEnvelope v1 hoặc legacy JSON) và kích hoạt: Gửi delivery `subscription.activated` với tình huống: payload rỗng 0 byte. 3) Theo dõi luồng xử lý tại `NotificationEventProcessor` / `RabbitMqNotificationWorker` (hoặc Importer/EmailDispatcher). 4) Truy vấn lại SQL (`Notifications`, `NotificationRecipients`, `ImportMarkers`) và đối chiếu spy: Kiểm tra lệnh gọi `BasicAckAsync` / `BasicNackAsync(requeue)`, cờ `workerStatus.IsReady` và hàng đợi DLQ. 5) Xác nhận hành vi ACK/NACK/DLQ và tính lũy đẳng khi phát lại cùng sự kiện; lưu log đã che PII. |
| 7 | **Dữ liệu để kiểm thử** | Mục tiêu: Kiểm thử ACK/NACK trên routing key `subscription.activated` khi payload rỗng 0 byte; Thiết lập Broker: Queue `jamesthew.notification.queue`, routing key `subscription.activated`; Kịch bản: Gửi delivery `subscription.activated` với tình huống: payload rỗng 0 byte. |
| 8 | **Kết quả mong đợi** | Worker xử lý đúng chính sách độ tin cậy: ném JsonException -> BasicNack(requeue: false) sang DLQ. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: RabbitMqNotificationWorker (ExecuteAsync/HandleDeliveryAsync/CloseConnectionsAsync); NotificationWorkerStatus. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 297. NOT-EVENT-0297 — RabbitMQ Consumer Worker — Kiểm thử ACK/NACK trên routing key `subscription.activated` khi kiểu dữ liệu sai (chuỗi thay cho số int ID) [NOT-EVENT-0297]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 297 |
| 2 | **ID/Mã kiểm thử** | NOT-EVENT-0297 |
| 3 | **Tên kiểm thử** | RabbitMQ Consumer Worker — Kiểm thử ACK/NACK trên routing key `subscription.activated` khi kiểu dữ liệu sai (chuỗi thay cho số int ID) [NOT-EVENT-0297] |
| 4 | **Mô tả kiểm thử** | Xác minh kiến trúc hàng đợi, cơ chế xác nhận tin nhắn ACK/NACK/DLQ và khả năng tự phục hồi của `RabbitMqNotificationWorker`: Kiểm thử ACK/NACK trên routing key `subscription.activated` khi kiểu dữ liệu sai (chuỗi thay cho số int ID). |
| 5 | **Môi trường kiểm thử** | Môi trường Integration QA cô lập cho NotificationEventProcessor, RabbitMqNotificationWorker, EmailDispatcher và LegacyNotificationImporter; NotificationDbContext riêng, RabbitMQ broker/channel giả lập theo dõi ExchangeDeclare/QueueDeclare/BasicAck/BasicNack(requeue) và Dead-Letter Queue `jamesthew.notification.dead.queue`; spy cho NotificationsHub, ContestLiveHub, FCM và SMTP; không kết nối dịch vụ ngoài. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và cấu hình dữ liệu nền/stub: Queue `jamesthew.notification.queue`, routing key `subscription.activated`. 2) Đóng gói payload sự kiện (IntegrationEventEnvelope v1 hoặc legacy JSON) và kích hoạt: Gửi delivery `subscription.activated` với tình huống: kiểu dữ liệu sai (chuỗi thay cho số int ID). 3) Theo dõi luồng xử lý tại `NotificationEventProcessor` / `RabbitMqNotificationWorker` (hoặc Importer/EmailDispatcher). 4) Truy vấn lại SQL (`Notifications`, `NotificationRecipients`, `ImportMarkers`) và đối chiếu spy: Kiểm tra lệnh gọi `BasicAckAsync` / `BasicNackAsync(requeue)`, cờ `workerStatus.IsReady` và hàng đợi DLQ. 5) Xác nhận hành vi ACK/NACK/DLQ và tính lũy đẳng khi phát lại cùng sự kiện; lưu log đã che PII. |
| 7 | **Dữ liệu để kiểm thử** | Mục tiêu: Kiểm thử ACK/NACK trên routing key `subscription.activated` khi kiểu dữ liệu sai (chuỗi thay cho số int ID); Thiết lập Broker: Queue `jamesthew.notification.queue`, routing key `subscription.activated`; Kịch bản: Gửi delivery `subscription.activated` với tình huống: kiểu dữ liệu sai (chuỗi thay cho số int ID). |
| 8 | **Kết quả mong đợi** | Worker xử lý đúng chính sách độ tin cậy: ném JsonException -> BasicNack(requeue: false) sang DLQ. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: RabbitMqNotificationWorker (ExecuteAsync/HandleDeliveryAsync/CloseConnectionsAsync); NotificationWorkerStatus. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 298. NOT-EVENT-0298 — RabbitMQ Consumer Worker — Kiểm thử ACK/NACK trên routing key `subscription.activated` khi lỗi kết nối SQL tạm thời khi xử lý [NOT-EVENT-0298]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 298 |
| 2 | **ID/Mã kiểm thử** | NOT-EVENT-0298 |
| 3 | **Tên kiểm thử** | RabbitMQ Consumer Worker — Kiểm thử ACK/NACK trên routing key `subscription.activated` khi lỗi kết nối SQL tạm thời khi xử lý [NOT-EVENT-0298] |
| 4 | **Mô tả kiểm thử** | Xác minh kiến trúc hàng đợi, cơ chế xác nhận tin nhắn ACK/NACK/DLQ và khả năng tự phục hồi của `RabbitMqNotificationWorker`: Kiểm thử ACK/NACK trên routing key `subscription.activated` khi lỗi kết nối SQL tạm thời khi xử lý. |
| 5 | **Môi trường kiểm thử** | Môi trường Integration QA cô lập cho NotificationEventProcessor, RabbitMqNotificationWorker, EmailDispatcher và LegacyNotificationImporter; NotificationDbContext riêng, RabbitMQ broker/channel giả lập theo dõi ExchangeDeclare/QueueDeclare/BasicAck/BasicNack(requeue) và Dead-Letter Queue `jamesthew.notification.dead.queue`; spy cho NotificationsHub, ContestLiveHub, FCM và SMTP; không kết nối dịch vụ ngoài. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và cấu hình dữ liệu nền/stub: Queue `jamesthew.notification.queue`, routing key `subscription.activated`. 2) Đóng gói payload sự kiện (IntegrationEventEnvelope v1 hoặc legacy JSON) và kích hoạt: Gửi delivery `subscription.activated` với tình huống: lỗi kết nối SQL tạm thời khi xử lý. 3) Theo dõi luồng xử lý tại `NotificationEventProcessor` / `RabbitMqNotificationWorker` (hoặc Importer/EmailDispatcher). 4) Truy vấn lại SQL (`Notifications`, `NotificationRecipients`, `ImportMarkers`) và đối chiếu spy: Kiểm tra lệnh gọi `BasicAckAsync` / `BasicNackAsync(requeue)`, cờ `workerStatus.IsReady` và hàng đợi DLQ. 5) Xác nhận hành vi ACK/NACK/DLQ và tính lũy đẳng khi phát lại cùng sự kiện; lưu log đã che PII. |
| 7 | **Dữ liệu để kiểm thử** | Mục tiêu: Kiểm thử ACK/NACK trên routing key `subscription.activated` khi lỗi kết nối SQL tạm thời khi xử lý; Thiết lập Broker: Queue `jamesthew.notification.queue`, routing key `subscription.activated`; Kịch bản: Gửi delivery `subscription.activated` với tình huống: lỗi kết nối SQL tạm thời khi xử lý. |
| 8 | **Kết quả mong đợi** | Worker xử lý đúng chính sách độ tin cậy: BasicNack(requeue: true) để phát lại sau khi DB phục hồi. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: RabbitMqNotificationWorker (ExecuteAsync/HandleDeliveryAsync/CloseConnectionsAsync); NotificationWorkerStatus. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 299. NOT-EVENT-0299 — RabbitMQ Consumer Worker — Kiểm thử ACK/NACK trên routing key `subscription.expired` khi payload rỗng 0 byte [NOT-EVENT-0299]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 299 |
| 2 | **ID/Mã kiểm thử** | NOT-EVENT-0299 |
| 3 | **Tên kiểm thử** | RabbitMQ Consumer Worker — Kiểm thử ACK/NACK trên routing key `subscription.expired` khi payload rỗng 0 byte [NOT-EVENT-0299] |
| 4 | **Mô tả kiểm thử** | Xác minh kiến trúc hàng đợi, cơ chế xác nhận tin nhắn ACK/NACK/DLQ và khả năng tự phục hồi của `RabbitMqNotificationWorker`: Kiểm thử ACK/NACK trên routing key `subscription.expired` khi payload rỗng 0 byte. |
| 5 | **Môi trường kiểm thử** | Môi trường Integration QA cô lập cho NotificationEventProcessor, RabbitMqNotificationWorker, EmailDispatcher và LegacyNotificationImporter; NotificationDbContext riêng, RabbitMQ broker/channel giả lập theo dõi ExchangeDeclare/QueueDeclare/BasicAck/BasicNack(requeue) và Dead-Letter Queue `jamesthew.notification.dead.queue`; spy cho NotificationsHub, ContestLiveHub, FCM và SMTP; không kết nối dịch vụ ngoài. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và cấu hình dữ liệu nền/stub: Queue `jamesthew.notification.queue`, routing key `subscription.expired`. 2) Đóng gói payload sự kiện (IntegrationEventEnvelope v1 hoặc legacy JSON) và kích hoạt: Gửi delivery `subscription.expired` với tình huống: payload rỗng 0 byte. 3) Theo dõi luồng xử lý tại `NotificationEventProcessor` / `RabbitMqNotificationWorker` (hoặc Importer/EmailDispatcher). 4) Truy vấn lại SQL (`Notifications`, `NotificationRecipients`, `ImportMarkers`) và đối chiếu spy: Kiểm tra lệnh gọi `BasicAckAsync` / `BasicNackAsync(requeue)`, cờ `workerStatus.IsReady` và hàng đợi DLQ. 5) Xác nhận hành vi ACK/NACK/DLQ và tính lũy đẳng khi phát lại cùng sự kiện; lưu log đã che PII. |
| 7 | **Dữ liệu để kiểm thử** | Mục tiêu: Kiểm thử ACK/NACK trên routing key `subscription.expired` khi payload rỗng 0 byte; Thiết lập Broker: Queue `jamesthew.notification.queue`, routing key `subscription.expired`; Kịch bản: Gửi delivery `subscription.expired` với tình huống: payload rỗng 0 byte. |
| 8 | **Kết quả mong đợi** | Worker xử lý đúng chính sách độ tin cậy: ném JsonException -> BasicNack(requeue: false) sang DLQ. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: RabbitMqNotificationWorker (ExecuteAsync/HandleDeliveryAsync/CloseConnectionsAsync); NotificationWorkerStatus. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 300. NOT-EVENT-0300 — RabbitMQ Consumer Worker — Kiểm thử ACK/NACK trên routing key `subscription.expired` khi kiểu dữ liệu sai (chuỗi thay cho số int ID) [NOT-EVENT-0300]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 300 |
| 2 | **ID/Mã kiểm thử** | NOT-EVENT-0300 |
| 3 | **Tên kiểm thử** | RabbitMQ Consumer Worker — Kiểm thử ACK/NACK trên routing key `subscription.expired` khi kiểu dữ liệu sai (chuỗi thay cho số int ID) [NOT-EVENT-0300] |
| 4 | **Mô tả kiểm thử** | Xác minh kiến trúc hàng đợi, cơ chế xác nhận tin nhắn ACK/NACK/DLQ và khả năng tự phục hồi của `RabbitMqNotificationWorker`: Kiểm thử ACK/NACK trên routing key `subscription.expired` khi kiểu dữ liệu sai (chuỗi thay cho số int ID). |
| 5 | **Môi trường kiểm thử** | Môi trường Integration QA cô lập cho NotificationEventProcessor, RabbitMqNotificationWorker, EmailDispatcher và LegacyNotificationImporter; NotificationDbContext riêng, RabbitMQ broker/channel giả lập theo dõi ExchangeDeclare/QueueDeclare/BasicAck/BasicNack(requeue) và Dead-Letter Queue `jamesthew.notification.dead.queue`; spy cho NotificationsHub, ContestLiveHub, FCM và SMTP; không kết nối dịch vụ ngoài. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và cấu hình dữ liệu nền/stub: Queue `jamesthew.notification.queue`, routing key `subscription.expired`. 2) Đóng gói payload sự kiện (IntegrationEventEnvelope v1 hoặc legacy JSON) và kích hoạt: Gửi delivery `subscription.expired` với tình huống: kiểu dữ liệu sai (chuỗi thay cho số int ID). 3) Theo dõi luồng xử lý tại `NotificationEventProcessor` / `RabbitMqNotificationWorker` (hoặc Importer/EmailDispatcher). 4) Truy vấn lại SQL (`Notifications`, `NotificationRecipients`, `ImportMarkers`) và đối chiếu spy: Kiểm tra lệnh gọi `BasicAckAsync` / `BasicNackAsync(requeue)`, cờ `workerStatus.IsReady` và hàng đợi DLQ. 5) Xác nhận hành vi ACK/NACK/DLQ và tính lũy đẳng khi phát lại cùng sự kiện; lưu log đã che PII. |
| 7 | **Dữ liệu để kiểm thử** | Mục tiêu: Kiểm thử ACK/NACK trên routing key `subscription.expired` khi kiểu dữ liệu sai (chuỗi thay cho số int ID); Thiết lập Broker: Queue `jamesthew.notification.queue`, routing key `subscription.expired`; Kịch bản: Gửi delivery `subscription.expired` với tình huống: kiểu dữ liệu sai (chuỗi thay cho số int ID). |
| 8 | **Kết quả mong đợi** | Worker xử lý đúng chính sách độ tin cậy: ném JsonException -> BasicNack(requeue: false) sang DLQ. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: RabbitMqNotificationWorker (ExecuteAsync/HandleDeliveryAsync/CloseConnectionsAsync); NotificationWorkerStatus. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 301. NOT-EVENT-0301 — RabbitMQ Consumer Worker — Kiểm thử ACK/NACK trên routing key `subscription.expired` khi lỗi kết nối SQL tạm thời khi xử lý [NOT-EVENT-0301]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 301 |
| 2 | **ID/Mã kiểm thử** | NOT-EVENT-0301 |
| 3 | **Tên kiểm thử** | RabbitMQ Consumer Worker — Kiểm thử ACK/NACK trên routing key `subscription.expired` khi lỗi kết nối SQL tạm thời khi xử lý [NOT-EVENT-0301] |
| 4 | **Mô tả kiểm thử** | Xác minh kiến trúc hàng đợi, cơ chế xác nhận tin nhắn ACK/NACK/DLQ và khả năng tự phục hồi của `RabbitMqNotificationWorker`: Kiểm thử ACK/NACK trên routing key `subscription.expired` khi lỗi kết nối SQL tạm thời khi xử lý. |
| 5 | **Môi trường kiểm thử** | Môi trường Integration QA cô lập cho NotificationEventProcessor, RabbitMqNotificationWorker, EmailDispatcher và LegacyNotificationImporter; NotificationDbContext riêng, RabbitMQ broker/channel giả lập theo dõi ExchangeDeclare/QueueDeclare/BasicAck/BasicNack(requeue) và Dead-Letter Queue `jamesthew.notification.dead.queue`; spy cho NotificationsHub, ContestLiveHub, FCM và SMTP; không kết nối dịch vụ ngoài. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và cấu hình dữ liệu nền/stub: Queue `jamesthew.notification.queue`, routing key `subscription.expired`. 2) Đóng gói payload sự kiện (IntegrationEventEnvelope v1 hoặc legacy JSON) và kích hoạt: Gửi delivery `subscription.expired` với tình huống: lỗi kết nối SQL tạm thời khi xử lý. 3) Theo dõi luồng xử lý tại `NotificationEventProcessor` / `RabbitMqNotificationWorker` (hoặc Importer/EmailDispatcher). 4) Truy vấn lại SQL (`Notifications`, `NotificationRecipients`, `ImportMarkers`) và đối chiếu spy: Kiểm tra lệnh gọi `BasicAckAsync` / `BasicNackAsync(requeue)`, cờ `workerStatus.IsReady` và hàng đợi DLQ. 5) Xác nhận hành vi ACK/NACK/DLQ và tính lũy đẳng khi phát lại cùng sự kiện; lưu log đã che PII. |
| 7 | **Dữ liệu để kiểm thử** | Mục tiêu: Kiểm thử ACK/NACK trên routing key `subscription.expired` khi lỗi kết nối SQL tạm thời khi xử lý; Thiết lập Broker: Queue `jamesthew.notification.queue`, routing key `subscription.expired`; Kịch bản: Gửi delivery `subscription.expired` với tình huống: lỗi kết nối SQL tạm thời khi xử lý. |
| 8 | **Kết quả mong đợi** | Worker xử lý đúng chính sách độ tin cậy: BasicNack(requeue: true) để phát lại sau khi DB phục hồi. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: RabbitMqNotificationWorker (ExecuteAsync/HandleDeliveryAsync/CloseConnectionsAsync); NotificationWorkerStatus. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 302. NOT-EVENT-0302 — RabbitMQ Consumer Worker — Kiểm thử ACK/NACK trên routing key `contest.created` khi payload rỗng 0 byte [NOT-EVENT-0302]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 302 |
| 2 | **ID/Mã kiểm thử** | NOT-EVENT-0302 |
| 3 | **Tên kiểm thử** | RabbitMQ Consumer Worker — Kiểm thử ACK/NACK trên routing key `contest.created` khi payload rỗng 0 byte [NOT-EVENT-0302] |
| 4 | **Mô tả kiểm thử** | Xác minh kiến trúc hàng đợi, cơ chế xác nhận tin nhắn ACK/NACK/DLQ và khả năng tự phục hồi của `RabbitMqNotificationWorker`: Kiểm thử ACK/NACK trên routing key `contest.created` khi payload rỗng 0 byte. |
| 5 | **Môi trường kiểm thử** | Môi trường Integration QA cô lập cho NotificationEventProcessor, RabbitMqNotificationWorker, EmailDispatcher và LegacyNotificationImporter; NotificationDbContext riêng, RabbitMQ broker/channel giả lập theo dõi ExchangeDeclare/QueueDeclare/BasicAck/BasicNack(requeue) và Dead-Letter Queue `jamesthew.notification.dead.queue`; spy cho NotificationsHub, ContestLiveHub, FCM và SMTP; không kết nối dịch vụ ngoài. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và cấu hình dữ liệu nền/stub: Queue `jamesthew.notification.queue`, routing key `contest.created`. 2) Đóng gói payload sự kiện (IntegrationEventEnvelope v1 hoặc legacy JSON) và kích hoạt: Gửi delivery `contest.created` với tình huống: payload rỗng 0 byte. 3) Theo dõi luồng xử lý tại `NotificationEventProcessor` / `RabbitMqNotificationWorker` (hoặc Importer/EmailDispatcher). 4) Truy vấn lại SQL (`Notifications`, `NotificationRecipients`, `ImportMarkers`) và đối chiếu spy: Kiểm tra lệnh gọi `BasicAckAsync` / `BasicNackAsync(requeue)`, cờ `workerStatus.IsReady` và hàng đợi DLQ. 5) Xác nhận hành vi ACK/NACK/DLQ và tính lũy đẳng khi phát lại cùng sự kiện; lưu log đã che PII. |
| 7 | **Dữ liệu để kiểm thử** | Mục tiêu: Kiểm thử ACK/NACK trên routing key `contest.created` khi payload rỗng 0 byte; Thiết lập Broker: Queue `jamesthew.notification.queue`, routing key `contest.created`; Kịch bản: Gửi delivery `contest.created` với tình huống: payload rỗng 0 byte. |
| 8 | **Kết quả mong đợi** | Worker xử lý đúng chính sách độ tin cậy: ném JsonException -> BasicNack(requeue: false) sang DLQ. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: RabbitMqNotificationWorker (ExecuteAsync/HandleDeliveryAsync/CloseConnectionsAsync); NotificationWorkerStatus. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 303. NOT-EVENT-0303 — RabbitMQ Consumer Worker — Kiểm thử ACK/NACK trên routing key `contest.created` khi kiểu dữ liệu sai (chuỗi thay cho số int ID) [NOT-EVENT-0303]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 303 |
| 2 | **ID/Mã kiểm thử** | NOT-EVENT-0303 |
| 3 | **Tên kiểm thử** | RabbitMQ Consumer Worker — Kiểm thử ACK/NACK trên routing key `contest.created` khi kiểu dữ liệu sai (chuỗi thay cho số int ID) [NOT-EVENT-0303] |
| 4 | **Mô tả kiểm thử** | Xác minh kiến trúc hàng đợi, cơ chế xác nhận tin nhắn ACK/NACK/DLQ và khả năng tự phục hồi của `RabbitMqNotificationWorker`: Kiểm thử ACK/NACK trên routing key `contest.created` khi kiểu dữ liệu sai (chuỗi thay cho số int ID). |
| 5 | **Môi trường kiểm thử** | Môi trường Integration QA cô lập cho NotificationEventProcessor, RabbitMqNotificationWorker, EmailDispatcher và LegacyNotificationImporter; NotificationDbContext riêng, RabbitMQ broker/channel giả lập theo dõi ExchangeDeclare/QueueDeclare/BasicAck/BasicNack(requeue) và Dead-Letter Queue `jamesthew.notification.dead.queue`; spy cho NotificationsHub, ContestLiveHub, FCM và SMTP; không kết nối dịch vụ ngoài. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và cấu hình dữ liệu nền/stub: Queue `jamesthew.notification.queue`, routing key `contest.created`. 2) Đóng gói payload sự kiện (IntegrationEventEnvelope v1 hoặc legacy JSON) và kích hoạt: Gửi delivery `contest.created` với tình huống: kiểu dữ liệu sai (chuỗi thay cho số int ID). 3) Theo dõi luồng xử lý tại `NotificationEventProcessor` / `RabbitMqNotificationWorker` (hoặc Importer/EmailDispatcher). 4) Truy vấn lại SQL (`Notifications`, `NotificationRecipients`, `ImportMarkers`) và đối chiếu spy: Kiểm tra lệnh gọi `BasicAckAsync` / `BasicNackAsync(requeue)`, cờ `workerStatus.IsReady` và hàng đợi DLQ. 5) Xác nhận hành vi ACK/NACK/DLQ và tính lũy đẳng khi phát lại cùng sự kiện; lưu log đã che PII. |
| 7 | **Dữ liệu để kiểm thử** | Mục tiêu: Kiểm thử ACK/NACK trên routing key `contest.created` khi kiểu dữ liệu sai (chuỗi thay cho số int ID); Thiết lập Broker: Queue `jamesthew.notification.queue`, routing key `contest.created`; Kịch bản: Gửi delivery `contest.created` với tình huống: kiểu dữ liệu sai (chuỗi thay cho số int ID). |
| 8 | **Kết quả mong đợi** | Worker xử lý đúng chính sách độ tin cậy: ném JsonException -> BasicNack(requeue: false) sang DLQ. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: RabbitMqNotificationWorker (ExecuteAsync/HandleDeliveryAsync/CloseConnectionsAsync); NotificationWorkerStatus. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 304. NOT-EVENT-0304 — RabbitMQ Consumer Worker — Kiểm thử ACK/NACK trên routing key `contest.created` khi lỗi kết nối SQL tạm thời khi xử lý [NOT-EVENT-0304]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 304 |
| 2 | **ID/Mã kiểm thử** | NOT-EVENT-0304 |
| 3 | **Tên kiểm thử** | RabbitMQ Consumer Worker — Kiểm thử ACK/NACK trên routing key `contest.created` khi lỗi kết nối SQL tạm thời khi xử lý [NOT-EVENT-0304] |
| 4 | **Mô tả kiểm thử** | Xác minh kiến trúc hàng đợi, cơ chế xác nhận tin nhắn ACK/NACK/DLQ và khả năng tự phục hồi của `RabbitMqNotificationWorker`: Kiểm thử ACK/NACK trên routing key `contest.created` khi lỗi kết nối SQL tạm thời khi xử lý. |
| 5 | **Môi trường kiểm thử** | Môi trường Integration QA cô lập cho NotificationEventProcessor, RabbitMqNotificationWorker, EmailDispatcher và LegacyNotificationImporter; NotificationDbContext riêng, RabbitMQ broker/channel giả lập theo dõi ExchangeDeclare/QueueDeclare/BasicAck/BasicNack(requeue) và Dead-Letter Queue `jamesthew.notification.dead.queue`; spy cho NotificationsHub, ContestLiveHub, FCM và SMTP; không kết nối dịch vụ ngoài. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và cấu hình dữ liệu nền/stub: Queue `jamesthew.notification.queue`, routing key `contest.created`. 2) Đóng gói payload sự kiện (IntegrationEventEnvelope v1 hoặc legacy JSON) và kích hoạt: Gửi delivery `contest.created` với tình huống: lỗi kết nối SQL tạm thời khi xử lý. 3) Theo dõi luồng xử lý tại `NotificationEventProcessor` / `RabbitMqNotificationWorker` (hoặc Importer/EmailDispatcher). 4) Truy vấn lại SQL (`Notifications`, `NotificationRecipients`, `ImportMarkers`) và đối chiếu spy: Kiểm tra lệnh gọi `BasicAckAsync` / `BasicNackAsync(requeue)`, cờ `workerStatus.IsReady` và hàng đợi DLQ. 5) Xác nhận hành vi ACK/NACK/DLQ và tính lũy đẳng khi phát lại cùng sự kiện; lưu log đã che PII. |
| 7 | **Dữ liệu để kiểm thử** | Mục tiêu: Kiểm thử ACK/NACK trên routing key `contest.created` khi lỗi kết nối SQL tạm thời khi xử lý; Thiết lập Broker: Queue `jamesthew.notification.queue`, routing key `contest.created`; Kịch bản: Gửi delivery `contest.created` với tình huống: lỗi kết nối SQL tạm thời khi xử lý. |
| 8 | **Kết quả mong đợi** | Worker xử lý đúng chính sách độ tin cậy: BasicNack(requeue: true) để phát lại sau khi DB phục hồi. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: RabbitMqNotificationWorker (ExecuteAsync/HandleDeliveryAsync/CloseConnectionsAsync); NotificationWorkerStatus. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 305. NOT-EVENT-0305 — RabbitMQ Consumer Worker — Kiểm thử ACK/NACK trên routing key `contest.announced` khi payload rỗng 0 byte [NOT-EVENT-0305]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 305 |
| 2 | **ID/Mã kiểm thử** | NOT-EVENT-0305 |
| 3 | **Tên kiểm thử** | RabbitMQ Consumer Worker — Kiểm thử ACK/NACK trên routing key `contest.announced` khi payload rỗng 0 byte [NOT-EVENT-0305] |
| 4 | **Mô tả kiểm thử** | Xác minh kiến trúc hàng đợi, cơ chế xác nhận tin nhắn ACK/NACK/DLQ và khả năng tự phục hồi của `RabbitMqNotificationWorker`: Kiểm thử ACK/NACK trên routing key `contest.announced` khi payload rỗng 0 byte. |
| 5 | **Môi trường kiểm thử** | Môi trường Integration QA cô lập cho NotificationEventProcessor, RabbitMqNotificationWorker, EmailDispatcher và LegacyNotificationImporter; NotificationDbContext riêng, RabbitMQ broker/channel giả lập theo dõi ExchangeDeclare/QueueDeclare/BasicAck/BasicNack(requeue) và Dead-Letter Queue `jamesthew.notification.dead.queue`; spy cho NotificationsHub, ContestLiveHub, FCM và SMTP; không kết nối dịch vụ ngoài. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và cấu hình dữ liệu nền/stub: Queue `jamesthew.notification.queue`, routing key `contest.announced`. 2) Đóng gói payload sự kiện (IntegrationEventEnvelope v1 hoặc legacy JSON) và kích hoạt: Gửi delivery `contest.announced` với tình huống: payload rỗng 0 byte. 3) Theo dõi luồng xử lý tại `NotificationEventProcessor` / `RabbitMqNotificationWorker` (hoặc Importer/EmailDispatcher). 4) Truy vấn lại SQL (`Notifications`, `NotificationRecipients`, `ImportMarkers`) và đối chiếu spy: Kiểm tra lệnh gọi `BasicAckAsync` / `BasicNackAsync(requeue)`, cờ `workerStatus.IsReady` và hàng đợi DLQ. 5) Xác nhận hành vi ACK/NACK/DLQ và tính lũy đẳng khi phát lại cùng sự kiện; lưu log đã che PII. |
| 7 | **Dữ liệu để kiểm thử** | Mục tiêu: Kiểm thử ACK/NACK trên routing key `contest.announced` khi payload rỗng 0 byte; Thiết lập Broker: Queue `jamesthew.notification.queue`, routing key `contest.announced`; Kịch bản: Gửi delivery `contest.announced` với tình huống: payload rỗng 0 byte. |
| 8 | **Kết quả mong đợi** | Worker xử lý đúng chính sách độ tin cậy: ném JsonException -> BasicNack(requeue: false) sang DLQ. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: RabbitMqNotificationWorker (ExecuteAsync/HandleDeliveryAsync/CloseConnectionsAsync); NotificationWorkerStatus. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 306. NOT-EVENT-0306 — RabbitMQ Consumer Worker — Kiểm thử ACK/NACK trên routing key `contest.announced` khi kiểu dữ liệu sai (chuỗi thay cho số int ID) [NOT-EVENT-0306]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 306 |
| 2 | **ID/Mã kiểm thử** | NOT-EVENT-0306 |
| 3 | **Tên kiểm thử** | RabbitMQ Consumer Worker — Kiểm thử ACK/NACK trên routing key `contest.announced` khi kiểu dữ liệu sai (chuỗi thay cho số int ID) [NOT-EVENT-0306] |
| 4 | **Mô tả kiểm thử** | Xác minh kiến trúc hàng đợi, cơ chế xác nhận tin nhắn ACK/NACK/DLQ và khả năng tự phục hồi của `RabbitMqNotificationWorker`: Kiểm thử ACK/NACK trên routing key `contest.announced` khi kiểu dữ liệu sai (chuỗi thay cho số int ID). |
| 5 | **Môi trường kiểm thử** | Môi trường Integration QA cô lập cho NotificationEventProcessor, RabbitMqNotificationWorker, EmailDispatcher và LegacyNotificationImporter; NotificationDbContext riêng, RabbitMQ broker/channel giả lập theo dõi ExchangeDeclare/QueueDeclare/BasicAck/BasicNack(requeue) và Dead-Letter Queue `jamesthew.notification.dead.queue`; spy cho NotificationsHub, ContestLiveHub, FCM và SMTP; không kết nối dịch vụ ngoài. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và cấu hình dữ liệu nền/stub: Queue `jamesthew.notification.queue`, routing key `contest.announced`. 2) Đóng gói payload sự kiện (IntegrationEventEnvelope v1 hoặc legacy JSON) và kích hoạt: Gửi delivery `contest.announced` với tình huống: kiểu dữ liệu sai (chuỗi thay cho số int ID). 3) Theo dõi luồng xử lý tại `NotificationEventProcessor` / `RabbitMqNotificationWorker` (hoặc Importer/EmailDispatcher). 4) Truy vấn lại SQL (`Notifications`, `NotificationRecipients`, `ImportMarkers`) và đối chiếu spy: Kiểm tra lệnh gọi `BasicAckAsync` / `BasicNackAsync(requeue)`, cờ `workerStatus.IsReady` và hàng đợi DLQ. 5) Xác nhận hành vi ACK/NACK/DLQ và tính lũy đẳng khi phát lại cùng sự kiện; lưu log đã che PII. |
| 7 | **Dữ liệu để kiểm thử** | Mục tiêu: Kiểm thử ACK/NACK trên routing key `contest.announced` khi kiểu dữ liệu sai (chuỗi thay cho số int ID); Thiết lập Broker: Queue `jamesthew.notification.queue`, routing key `contest.announced`; Kịch bản: Gửi delivery `contest.announced` với tình huống: kiểu dữ liệu sai (chuỗi thay cho số int ID). |
| 8 | **Kết quả mong đợi** | Worker xử lý đúng chính sách độ tin cậy: ném JsonException -> BasicNack(requeue: false) sang DLQ. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: RabbitMqNotificationWorker (ExecuteAsync/HandleDeliveryAsync/CloseConnectionsAsync); NotificationWorkerStatus. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 307. NOT-EVENT-0307 — RabbitMQ Consumer Worker — Kiểm thử ACK/NACK trên routing key `contest.announced` khi lỗi kết nối SQL tạm thời khi xử lý [NOT-EVENT-0307]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 307 |
| 2 | **ID/Mã kiểm thử** | NOT-EVENT-0307 |
| 3 | **Tên kiểm thử** | RabbitMQ Consumer Worker — Kiểm thử ACK/NACK trên routing key `contest.announced` khi lỗi kết nối SQL tạm thời khi xử lý [NOT-EVENT-0307] |
| 4 | **Mô tả kiểm thử** | Xác minh kiến trúc hàng đợi, cơ chế xác nhận tin nhắn ACK/NACK/DLQ và khả năng tự phục hồi của `RabbitMqNotificationWorker`: Kiểm thử ACK/NACK trên routing key `contest.announced` khi lỗi kết nối SQL tạm thời khi xử lý. |
| 5 | **Môi trường kiểm thử** | Môi trường Integration QA cô lập cho NotificationEventProcessor, RabbitMqNotificationWorker, EmailDispatcher và LegacyNotificationImporter; NotificationDbContext riêng, RabbitMQ broker/channel giả lập theo dõi ExchangeDeclare/QueueDeclare/BasicAck/BasicNack(requeue) và Dead-Letter Queue `jamesthew.notification.dead.queue`; spy cho NotificationsHub, ContestLiveHub, FCM và SMTP; không kết nối dịch vụ ngoài. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và cấu hình dữ liệu nền/stub: Queue `jamesthew.notification.queue`, routing key `contest.announced`. 2) Đóng gói payload sự kiện (IntegrationEventEnvelope v1 hoặc legacy JSON) và kích hoạt: Gửi delivery `contest.announced` với tình huống: lỗi kết nối SQL tạm thời khi xử lý. 3) Theo dõi luồng xử lý tại `NotificationEventProcessor` / `RabbitMqNotificationWorker` (hoặc Importer/EmailDispatcher). 4) Truy vấn lại SQL (`Notifications`, `NotificationRecipients`, `ImportMarkers`) và đối chiếu spy: Kiểm tra lệnh gọi `BasicAckAsync` / `BasicNackAsync(requeue)`, cờ `workerStatus.IsReady` và hàng đợi DLQ. 5) Xác nhận hành vi ACK/NACK/DLQ và tính lũy đẳng khi phát lại cùng sự kiện; lưu log đã che PII. |
| 7 | **Dữ liệu để kiểm thử** | Mục tiêu: Kiểm thử ACK/NACK trên routing key `contest.announced` khi lỗi kết nối SQL tạm thời khi xử lý; Thiết lập Broker: Queue `jamesthew.notification.queue`, routing key `contest.announced`; Kịch bản: Gửi delivery `contest.announced` với tình huống: lỗi kết nối SQL tạm thời khi xử lý. |
| 8 | **Kết quả mong đợi** | Worker xử lý đúng chính sách độ tin cậy: BasicNack(requeue: true) để phát lại sau khi DB phục hồi. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: RabbitMqNotificationWorker (ExecuteAsync/HandleDeliveryAsync/CloseConnectionsAsync); NotificationWorkerStatus. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 308. NOT-EVENT-0308 — RabbitMQ Consumer Worker — Kiểm thử ACK/NACK trên routing key `contest.vote.casted` khi payload rỗng 0 byte [NOT-EVENT-0308]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 308 |
| 2 | **ID/Mã kiểm thử** | NOT-EVENT-0308 |
| 3 | **Tên kiểm thử** | RabbitMQ Consumer Worker — Kiểm thử ACK/NACK trên routing key `contest.vote.casted` khi payload rỗng 0 byte [NOT-EVENT-0308] |
| 4 | **Mô tả kiểm thử** | Xác minh kiến trúc hàng đợi, cơ chế xác nhận tin nhắn ACK/NACK/DLQ và khả năng tự phục hồi của `RabbitMqNotificationWorker`: Kiểm thử ACK/NACK trên routing key `contest.vote.casted` khi payload rỗng 0 byte. |
| 5 | **Môi trường kiểm thử** | Môi trường Integration QA cô lập cho NotificationEventProcessor, RabbitMqNotificationWorker, EmailDispatcher và LegacyNotificationImporter; NotificationDbContext riêng, RabbitMQ broker/channel giả lập theo dõi ExchangeDeclare/QueueDeclare/BasicAck/BasicNack(requeue) và Dead-Letter Queue `jamesthew.notification.dead.queue`; spy cho NotificationsHub, ContestLiveHub, FCM và SMTP; không kết nối dịch vụ ngoài. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và cấu hình dữ liệu nền/stub: Queue `jamesthew.notification.queue`, routing key `contest.vote.casted`. 2) Đóng gói payload sự kiện (IntegrationEventEnvelope v1 hoặc legacy JSON) và kích hoạt: Gửi delivery `contest.vote.casted` với tình huống: payload rỗng 0 byte. 3) Theo dõi luồng xử lý tại `NotificationEventProcessor` / `RabbitMqNotificationWorker` (hoặc Importer/EmailDispatcher). 4) Truy vấn lại SQL (`Notifications`, `NotificationRecipients`, `ImportMarkers`) và đối chiếu spy: Kiểm tra lệnh gọi `BasicAckAsync` / `BasicNackAsync(requeue)`, cờ `workerStatus.IsReady` và hàng đợi DLQ. 5) Xác nhận hành vi ACK/NACK/DLQ và tính lũy đẳng khi phát lại cùng sự kiện; lưu log đã che PII. |
| 7 | **Dữ liệu để kiểm thử** | Mục tiêu: Kiểm thử ACK/NACK trên routing key `contest.vote.casted` khi payload rỗng 0 byte; Thiết lập Broker: Queue `jamesthew.notification.queue`, routing key `contest.vote.casted`; Kịch bản: Gửi delivery `contest.vote.casted` với tình huống: payload rỗng 0 byte. |
| 8 | **Kết quả mong đợi** | Worker xử lý đúng chính sách độ tin cậy: ném JsonException -> BasicNack(requeue: false) sang DLQ. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: RabbitMqNotificationWorker (ExecuteAsync/HandleDeliveryAsync/CloseConnectionsAsync); NotificationWorkerStatus. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 309. NOT-EVENT-0309 — RabbitMQ Consumer Worker — Kiểm thử ACK/NACK trên routing key `contest.vote.casted` khi kiểu dữ liệu sai (chuỗi thay cho số int ID) [NOT-EVENT-0309]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 309 |
| 2 | **ID/Mã kiểm thử** | NOT-EVENT-0309 |
| 3 | **Tên kiểm thử** | RabbitMQ Consumer Worker — Kiểm thử ACK/NACK trên routing key `contest.vote.casted` khi kiểu dữ liệu sai (chuỗi thay cho số int ID) [NOT-EVENT-0309] |
| 4 | **Mô tả kiểm thử** | Xác minh kiến trúc hàng đợi, cơ chế xác nhận tin nhắn ACK/NACK/DLQ và khả năng tự phục hồi của `RabbitMqNotificationWorker`: Kiểm thử ACK/NACK trên routing key `contest.vote.casted` khi kiểu dữ liệu sai (chuỗi thay cho số int ID). |
| 5 | **Môi trường kiểm thử** | Môi trường Integration QA cô lập cho NotificationEventProcessor, RabbitMqNotificationWorker, EmailDispatcher và LegacyNotificationImporter; NotificationDbContext riêng, RabbitMQ broker/channel giả lập theo dõi ExchangeDeclare/QueueDeclare/BasicAck/BasicNack(requeue) và Dead-Letter Queue `jamesthew.notification.dead.queue`; spy cho NotificationsHub, ContestLiveHub, FCM và SMTP; không kết nối dịch vụ ngoài. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và cấu hình dữ liệu nền/stub: Queue `jamesthew.notification.queue`, routing key `contest.vote.casted`. 2) Đóng gói payload sự kiện (IntegrationEventEnvelope v1 hoặc legacy JSON) và kích hoạt: Gửi delivery `contest.vote.casted` với tình huống: kiểu dữ liệu sai (chuỗi thay cho số int ID). 3) Theo dõi luồng xử lý tại `NotificationEventProcessor` / `RabbitMqNotificationWorker` (hoặc Importer/EmailDispatcher). 4) Truy vấn lại SQL (`Notifications`, `NotificationRecipients`, `ImportMarkers`) và đối chiếu spy: Kiểm tra lệnh gọi `BasicAckAsync` / `BasicNackAsync(requeue)`, cờ `workerStatus.IsReady` và hàng đợi DLQ. 5) Xác nhận hành vi ACK/NACK/DLQ và tính lũy đẳng khi phát lại cùng sự kiện; lưu log đã che PII. |
| 7 | **Dữ liệu để kiểm thử** | Mục tiêu: Kiểm thử ACK/NACK trên routing key `contest.vote.casted` khi kiểu dữ liệu sai (chuỗi thay cho số int ID); Thiết lập Broker: Queue `jamesthew.notification.queue`, routing key `contest.vote.casted`; Kịch bản: Gửi delivery `contest.vote.casted` với tình huống: kiểu dữ liệu sai (chuỗi thay cho số int ID). |
| 8 | **Kết quả mong đợi** | Worker xử lý đúng chính sách độ tin cậy: ném JsonException -> BasicNack(requeue: false) sang DLQ. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: RabbitMqNotificationWorker (ExecuteAsync/HandleDeliveryAsync/CloseConnectionsAsync); NotificationWorkerStatus. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 310. NOT-EVENT-0310 — RabbitMQ Consumer Worker — Kiểm thử ACK/NACK trên routing key `contest.vote.casted` khi lỗi kết nối SQL tạm thời khi xử lý [NOT-EVENT-0310]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 310 |
| 2 | **ID/Mã kiểm thử** | NOT-EVENT-0310 |
| 3 | **Tên kiểm thử** | RabbitMQ Consumer Worker — Kiểm thử ACK/NACK trên routing key `contest.vote.casted` khi lỗi kết nối SQL tạm thời khi xử lý [NOT-EVENT-0310] |
| 4 | **Mô tả kiểm thử** | Xác minh kiến trúc hàng đợi, cơ chế xác nhận tin nhắn ACK/NACK/DLQ và khả năng tự phục hồi của `RabbitMqNotificationWorker`: Kiểm thử ACK/NACK trên routing key `contest.vote.casted` khi lỗi kết nối SQL tạm thời khi xử lý. |
| 5 | **Môi trường kiểm thử** | Môi trường Integration QA cô lập cho NotificationEventProcessor, RabbitMqNotificationWorker, EmailDispatcher và LegacyNotificationImporter; NotificationDbContext riêng, RabbitMQ broker/channel giả lập theo dõi ExchangeDeclare/QueueDeclare/BasicAck/BasicNack(requeue) và Dead-Letter Queue `jamesthew.notification.dead.queue`; spy cho NotificationsHub, ContestLiveHub, FCM và SMTP; không kết nối dịch vụ ngoài. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và cấu hình dữ liệu nền/stub: Queue `jamesthew.notification.queue`, routing key `contest.vote.casted`. 2) Đóng gói payload sự kiện (IntegrationEventEnvelope v1 hoặc legacy JSON) và kích hoạt: Gửi delivery `contest.vote.casted` với tình huống: lỗi kết nối SQL tạm thời khi xử lý. 3) Theo dõi luồng xử lý tại `NotificationEventProcessor` / `RabbitMqNotificationWorker` (hoặc Importer/EmailDispatcher). 4) Truy vấn lại SQL (`Notifications`, `NotificationRecipients`, `ImportMarkers`) và đối chiếu spy: Kiểm tra lệnh gọi `BasicAckAsync` / `BasicNackAsync(requeue)`, cờ `workerStatus.IsReady` và hàng đợi DLQ. 5) Xác nhận hành vi ACK/NACK/DLQ và tính lũy đẳng khi phát lại cùng sự kiện; lưu log đã che PII. |
| 7 | **Dữ liệu để kiểm thử** | Mục tiêu: Kiểm thử ACK/NACK trên routing key `contest.vote.casted` khi lỗi kết nối SQL tạm thời khi xử lý; Thiết lập Broker: Queue `jamesthew.notification.queue`, routing key `contest.vote.casted`; Kịch bản: Gửi delivery `contest.vote.casted` với tình huống: lỗi kết nối SQL tạm thời khi xử lý. |
| 8 | **Kết quả mong đợi** | Worker xử lý đúng chính sách độ tin cậy: BasicNack(requeue: true) để phát lại sau khi DB phục hồi. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: RabbitMqNotificationWorker (ExecuteAsync/HandleDeliveryAsync/CloseConnectionsAsync); NotificationWorkerStatus. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 311. NOT-EVENT-0311 — RabbitMQ Consumer Worker — Kiểm thử ACK/NACK trên routing key `recipe.published` khi payload rỗng 0 byte [NOT-EVENT-0311]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 311 |
| 2 | **ID/Mã kiểm thử** | NOT-EVENT-0311 |
| 3 | **Tên kiểm thử** | RabbitMQ Consumer Worker — Kiểm thử ACK/NACK trên routing key `recipe.published` khi payload rỗng 0 byte [NOT-EVENT-0311] |
| 4 | **Mô tả kiểm thử** | Xác minh kiến trúc hàng đợi, cơ chế xác nhận tin nhắn ACK/NACK/DLQ và khả năng tự phục hồi của `RabbitMqNotificationWorker`: Kiểm thử ACK/NACK trên routing key `recipe.published` khi payload rỗng 0 byte. |
| 5 | **Môi trường kiểm thử** | Môi trường Integration QA cô lập cho NotificationEventProcessor, RabbitMqNotificationWorker, EmailDispatcher và LegacyNotificationImporter; NotificationDbContext riêng, RabbitMQ broker/channel giả lập theo dõi ExchangeDeclare/QueueDeclare/BasicAck/BasicNack(requeue) và Dead-Letter Queue `jamesthew.notification.dead.queue`; spy cho NotificationsHub, ContestLiveHub, FCM và SMTP; không kết nối dịch vụ ngoài. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và cấu hình dữ liệu nền/stub: Queue `jamesthew.notification.queue`, routing key `recipe.published`. 2) Đóng gói payload sự kiện (IntegrationEventEnvelope v1 hoặc legacy JSON) và kích hoạt: Gửi delivery `recipe.published` với tình huống: payload rỗng 0 byte. 3) Theo dõi luồng xử lý tại `NotificationEventProcessor` / `RabbitMqNotificationWorker` (hoặc Importer/EmailDispatcher). 4) Truy vấn lại SQL (`Notifications`, `NotificationRecipients`, `ImportMarkers`) và đối chiếu spy: Kiểm tra lệnh gọi `BasicAckAsync` / `BasicNackAsync(requeue)`, cờ `workerStatus.IsReady` và hàng đợi DLQ. 5) Xác nhận hành vi ACK/NACK/DLQ và tính lũy đẳng khi phát lại cùng sự kiện; lưu log đã che PII. |
| 7 | **Dữ liệu để kiểm thử** | Mục tiêu: Kiểm thử ACK/NACK trên routing key `recipe.published` khi payload rỗng 0 byte; Thiết lập Broker: Queue `jamesthew.notification.queue`, routing key `recipe.published`; Kịch bản: Gửi delivery `recipe.published` với tình huống: payload rỗng 0 byte. |
| 8 | **Kết quả mong đợi** | Worker xử lý đúng chính sách độ tin cậy: ném JsonException -> BasicNack(requeue: false) sang DLQ. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: RabbitMqNotificationWorker (ExecuteAsync/HandleDeliveryAsync/CloseConnectionsAsync); NotificationWorkerStatus. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 312. NOT-EVENT-0312 — RabbitMQ Consumer Worker — Kiểm thử ACK/NACK trên routing key `recipe.published` khi kiểu dữ liệu sai (chuỗi thay cho số int ID) [NOT-EVENT-0312]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 312 |
| 2 | **ID/Mã kiểm thử** | NOT-EVENT-0312 |
| 3 | **Tên kiểm thử** | RabbitMQ Consumer Worker — Kiểm thử ACK/NACK trên routing key `recipe.published` khi kiểu dữ liệu sai (chuỗi thay cho số int ID) [NOT-EVENT-0312] |
| 4 | **Mô tả kiểm thử** | Xác minh kiến trúc hàng đợi, cơ chế xác nhận tin nhắn ACK/NACK/DLQ và khả năng tự phục hồi của `RabbitMqNotificationWorker`: Kiểm thử ACK/NACK trên routing key `recipe.published` khi kiểu dữ liệu sai (chuỗi thay cho số int ID). |
| 5 | **Môi trường kiểm thử** | Môi trường Integration QA cô lập cho NotificationEventProcessor, RabbitMqNotificationWorker, EmailDispatcher và LegacyNotificationImporter; NotificationDbContext riêng, RabbitMQ broker/channel giả lập theo dõi ExchangeDeclare/QueueDeclare/BasicAck/BasicNack(requeue) và Dead-Letter Queue `jamesthew.notification.dead.queue`; spy cho NotificationsHub, ContestLiveHub, FCM và SMTP; không kết nối dịch vụ ngoài. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và cấu hình dữ liệu nền/stub: Queue `jamesthew.notification.queue`, routing key `recipe.published`. 2) Đóng gói payload sự kiện (IntegrationEventEnvelope v1 hoặc legacy JSON) và kích hoạt: Gửi delivery `recipe.published` với tình huống: kiểu dữ liệu sai (chuỗi thay cho số int ID). 3) Theo dõi luồng xử lý tại `NotificationEventProcessor` / `RabbitMqNotificationWorker` (hoặc Importer/EmailDispatcher). 4) Truy vấn lại SQL (`Notifications`, `NotificationRecipients`, `ImportMarkers`) và đối chiếu spy: Kiểm tra lệnh gọi `BasicAckAsync` / `BasicNackAsync(requeue)`, cờ `workerStatus.IsReady` và hàng đợi DLQ. 5) Xác nhận hành vi ACK/NACK/DLQ và tính lũy đẳng khi phát lại cùng sự kiện; lưu log đã che PII. |
| 7 | **Dữ liệu để kiểm thử** | Mục tiêu: Kiểm thử ACK/NACK trên routing key `recipe.published` khi kiểu dữ liệu sai (chuỗi thay cho số int ID); Thiết lập Broker: Queue `jamesthew.notification.queue`, routing key `recipe.published`; Kịch bản: Gửi delivery `recipe.published` với tình huống: kiểu dữ liệu sai (chuỗi thay cho số int ID). |
| 8 | **Kết quả mong đợi** | Worker xử lý đúng chính sách độ tin cậy: ném JsonException -> BasicNack(requeue: false) sang DLQ. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: RabbitMqNotificationWorker (ExecuteAsync/HandleDeliveryAsync/CloseConnectionsAsync); NotificationWorkerStatus. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 313. NOT-EVENT-0313 — RabbitMQ Consumer Worker — Kiểm thử ACK/NACK trên routing key `recipe.published` khi lỗi kết nối SQL tạm thời khi xử lý [NOT-EVENT-0313]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 313 |
| 2 | **ID/Mã kiểm thử** | NOT-EVENT-0313 |
| 3 | **Tên kiểm thử** | RabbitMQ Consumer Worker — Kiểm thử ACK/NACK trên routing key `recipe.published` khi lỗi kết nối SQL tạm thời khi xử lý [NOT-EVENT-0313] |
| 4 | **Mô tả kiểm thử** | Xác minh kiến trúc hàng đợi, cơ chế xác nhận tin nhắn ACK/NACK/DLQ và khả năng tự phục hồi của `RabbitMqNotificationWorker`: Kiểm thử ACK/NACK trên routing key `recipe.published` khi lỗi kết nối SQL tạm thời khi xử lý. |
| 5 | **Môi trường kiểm thử** | Môi trường Integration QA cô lập cho NotificationEventProcessor, RabbitMqNotificationWorker, EmailDispatcher và LegacyNotificationImporter; NotificationDbContext riêng, RabbitMQ broker/channel giả lập theo dõi ExchangeDeclare/QueueDeclare/BasicAck/BasicNack(requeue) và Dead-Letter Queue `jamesthew.notification.dead.queue`; spy cho NotificationsHub, ContestLiveHub, FCM và SMTP; không kết nối dịch vụ ngoài. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và cấu hình dữ liệu nền/stub: Queue `jamesthew.notification.queue`, routing key `recipe.published`. 2) Đóng gói payload sự kiện (IntegrationEventEnvelope v1 hoặc legacy JSON) và kích hoạt: Gửi delivery `recipe.published` với tình huống: lỗi kết nối SQL tạm thời khi xử lý. 3) Theo dõi luồng xử lý tại `NotificationEventProcessor` / `RabbitMqNotificationWorker` (hoặc Importer/EmailDispatcher). 4) Truy vấn lại SQL (`Notifications`, `NotificationRecipients`, `ImportMarkers`) và đối chiếu spy: Kiểm tra lệnh gọi `BasicAckAsync` / `BasicNackAsync(requeue)`, cờ `workerStatus.IsReady` và hàng đợi DLQ. 5) Xác nhận hành vi ACK/NACK/DLQ và tính lũy đẳng khi phát lại cùng sự kiện; lưu log đã che PII. |
| 7 | **Dữ liệu để kiểm thử** | Mục tiêu: Kiểm thử ACK/NACK trên routing key `recipe.published` khi lỗi kết nối SQL tạm thời khi xử lý; Thiết lập Broker: Queue `jamesthew.notification.queue`, routing key `recipe.published`; Kịch bản: Gửi delivery `recipe.published` với tình huống: lỗi kết nối SQL tạm thời khi xử lý. |
| 8 | **Kết quả mong đợi** | Worker xử lý đúng chính sách độ tin cậy: BasicNack(requeue: true) để phát lại sau khi DB phục hồi. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: RabbitMqNotificationWorker (ExecuteAsync/HandleDeliveryAsync/CloseConnectionsAsync); NotificationWorkerStatus. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 314. NOT-EVENT-0314 — RabbitMQ Consumer Worker — Kiểm thử ACK/NACK trên routing key `tip.published` khi payload rỗng 0 byte [NOT-EVENT-0314]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 314 |
| 2 | **ID/Mã kiểm thử** | NOT-EVENT-0314 |
| 3 | **Tên kiểm thử** | RabbitMQ Consumer Worker — Kiểm thử ACK/NACK trên routing key `tip.published` khi payload rỗng 0 byte [NOT-EVENT-0314] |
| 4 | **Mô tả kiểm thử** | Xác minh kiến trúc hàng đợi, cơ chế xác nhận tin nhắn ACK/NACK/DLQ và khả năng tự phục hồi của `RabbitMqNotificationWorker`: Kiểm thử ACK/NACK trên routing key `tip.published` khi payload rỗng 0 byte. |
| 5 | **Môi trường kiểm thử** | Môi trường Integration QA cô lập cho NotificationEventProcessor, RabbitMqNotificationWorker, EmailDispatcher và LegacyNotificationImporter; NotificationDbContext riêng, RabbitMQ broker/channel giả lập theo dõi ExchangeDeclare/QueueDeclare/BasicAck/BasicNack(requeue) và Dead-Letter Queue `jamesthew.notification.dead.queue`; spy cho NotificationsHub, ContestLiveHub, FCM và SMTP; không kết nối dịch vụ ngoài. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và cấu hình dữ liệu nền/stub: Queue `jamesthew.notification.queue`, routing key `tip.published`. 2) Đóng gói payload sự kiện (IntegrationEventEnvelope v1 hoặc legacy JSON) và kích hoạt: Gửi delivery `tip.published` với tình huống: payload rỗng 0 byte. 3) Theo dõi luồng xử lý tại `NotificationEventProcessor` / `RabbitMqNotificationWorker` (hoặc Importer/EmailDispatcher). 4) Truy vấn lại SQL (`Notifications`, `NotificationRecipients`, `ImportMarkers`) và đối chiếu spy: Kiểm tra lệnh gọi `BasicAckAsync` / `BasicNackAsync(requeue)`, cờ `workerStatus.IsReady` và hàng đợi DLQ. 5) Xác nhận hành vi ACK/NACK/DLQ và tính lũy đẳng khi phát lại cùng sự kiện; lưu log đã che PII. |
| 7 | **Dữ liệu để kiểm thử** | Mục tiêu: Kiểm thử ACK/NACK trên routing key `tip.published` khi payload rỗng 0 byte; Thiết lập Broker: Queue `jamesthew.notification.queue`, routing key `tip.published`; Kịch bản: Gửi delivery `tip.published` với tình huống: payload rỗng 0 byte. |
| 8 | **Kết quả mong đợi** | Worker xử lý đúng chính sách độ tin cậy: ném JsonException -> BasicNack(requeue: false) sang DLQ. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: RabbitMqNotificationWorker (ExecuteAsync/HandleDeliveryAsync/CloseConnectionsAsync); NotificationWorkerStatus. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 315. NOT-EVENT-0315 — RabbitMQ Consumer Worker — Kiểm thử ACK/NACK trên routing key `tip.published` khi kiểu dữ liệu sai (chuỗi thay cho số int ID) [NOT-EVENT-0315]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 315 |
| 2 | **ID/Mã kiểm thử** | NOT-EVENT-0315 |
| 3 | **Tên kiểm thử** | RabbitMQ Consumer Worker — Kiểm thử ACK/NACK trên routing key `tip.published` khi kiểu dữ liệu sai (chuỗi thay cho số int ID) [NOT-EVENT-0315] |
| 4 | **Mô tả kiểm thử** | Xác minh kiến trúc hàng đợi, cơ chế xác nhận tin nhắn ACK/NACK/DLQ và khả năng tự phục hồi của `RabbitMqNotificationWorker`: Kiểm thử ACK/NACK trên routing key `tip.published` khi kiểu dữ liệu sai (chuỗi thay cho số int ID). |
| 5 | **Môi trường kiểm thử** | Môi trường Integration QA cô lập cho NotificationEventProcessor, RabbitMqNotificationWorker, EmailDispatcher và LegacyNotificationImporter; NotificationDbContext riêng, RabbitMQ broker/channel giả lập theo dõi ExchangeDeclare/QueueDeclare/BasicAck/BasicNack(requeue) và Dead-Letter Queue `jamesthew.notification.dead.queue`; spy cho NotificationsHub, ContestLiveHub, FCM và SMTP; không kết nối dịch vụ ngoài. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và cấu hình dữ liệu nền/stub: Queue `jamesthew.notification.queue`, routing key `tip.published`. 2) Đóng gói payload sự kiện (IntegrationEventEnvelope v1 hoặc legacy JSON) và kích hoạt: Gửi delivery `tip.published` với tình huống: kiểu dữ liệu sai (chuỗi thay cho số int ID). 3) Theo dõi luồng xử lý tại `NotificationEventProcessor` / `RabbitMqNotificationWorker` (hoặc Importer/EmailDispatcher). 4) Truy vấn lại SQL (`Notifications`, `NotificationRecipients`, `ImportMarkers`) và đối chiếu spy: Kiểm tra lệnh gọi `BasicAckAsync` / `BasicNackAsync(requeue)`, cờ `workerStatus.IsReady` và hàng đợi DLQ. 5) Xác nhận hành vi ACK/NACK/DLQ và tính lũy đẳng khi phát lại cùng sự kiện; lưu log đã che PII. |
| 7 | **Dữ liệu để kiểm thử** | Mục tiêu: Kiểm thử ACK/NACK trên routing key `tip.published` khi kiểu dữ liệu sai (chuỗi thay cho số int ID); Thiết lập Broker: Queue `jamesthew.notification.queue`, routing key `tip.published`; Kịch bản: Gửi delivery `tip.published` với tình huống: kiểu dữ liệu sai (chuỗi thay cho số int ID). |
| 8 | **Kết quả mong đợi** | Worker xử lý đúng chính sách độ tin cậy: ném JsonException -> BasicNack(requeue: false) sang DLQ. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: RabbitMqNotificationWorker (ExecuteAsync/HandleDeliveryAsync/CloseConnectionsAsync); NotificationWorkerStatus. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 316. NOT-EVENT-0316 — RabbitMQ Consumer Worker — Kiểm thử ACK/NACK trên routing key `tip.published` khi lỗi kết nối SQL tạm thời khi xử lý [NOT-EVENT-0316]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 316 |
| 2 | **ID/Mã kiểm thử** | NOT-EVENT-0316 |
| 3 | **Tên kiểm thử** | RabbitMQ Consumer Worker — Kiểm thử ACK/NACK trên routing key `tip.published` khi lỗi kết nối SQL tạm thời khi xử lý [NOT-EVENT-0316] |
| 4 | **Mô tả kiểm thử** | Xác minh kiến trúc hàng đợi, cơ chế xác nhận tin nhắn ACK/NACK/DLQ và khả năng tự phục hồi của `RabbitMqNotificationWorker`: Kiểm thử ACK/NACK trên routing key `tip.published` khi lỗi kết nối SQL tạm thời khi xử lý. |
| 5 | **Môi trường kiểm thử** | Môi trường Integration QA cô lập cho NotificationEventProcessor, RabbitMqNotificationWorker, EmailDispatcher và LegacyNotificationImporter; NotificationDbContext riêng, RabbitMQ broker/channel giả lập theo dõi ExchangeDeclare/QueueDeclare/BasicAck/BasicNack(requeue) và Dead-Letter Queue `jamesthew.notification.dead.queue`; spy cho NotificationsHub, ContestLiveHub, FCM và SMTP; không kết nối dịch vụ ngoài. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và cấu hình dữ liệu nền/stub: Queue `jamesthew.notification.queue`, routing key `tip.published`. 2) Đóng gói payload sự kiện (IntegrationEventEnvelope v1 hoặc legacy JSON) và kích hoạt: Gửi delivery `tip.published` với tình huống: lỗi kết nối SQL tạm thời khi xử lý. 3) Theo dõi luồng xử lý tại `NotificationEventProcessor` / `RabbitMqNotificationWorker` (hoặc Importer/EmailDispatcher). 4) Truy vấn lại SQL (`Notifications`, `NotificationRecipients`, `ImportMarkers`) và đối chiếu spy: Kiểm tra lệnh gọi `BasicAckAsync` / `BasicNackAsync(requeue)`, cờ `workerStatus.IsReady` và hàng đợi DLQ. 5) Xác nhận hành vi ACK/NACK/DLQ và tính lũy đẳng khi phát lại cùng sự kiện; lưu log đã che PII. |
| 7 | **Dữ liệu để kiểm thử** | Mục tiêu: Kiểm thử ACK/NACK trên routing key `tip.published` khi lỗi kết nối SQL tạm thời khi xử lý; Thiết lập Broker: Queue `jamesthew.notification.queue`, routing key `tip.published`; Kịch bản: Gửi delivery `tip.published` với tình huống: lỗi kết nối SQL tạm thời khi xử lý. |
| 8 | **Kết quả mong đợi** | Worker xử lý đúng chính sách độ tin cậy: BasicNack(requeue: true) để phát lại sau khi DB phục hồi. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: RabbitMqNotificationWorker (ExecuteAsync/HandleDeliveryAsync/CloseConnectionsAsync); NotificationWorkerStatus. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 317. NOT-EVENT-0317 — RabbitMQ Consumer Worker — Kiểm thử ACK/NACK trên routing key `feedback.submitted` khi payload rỗng 0 byte [NOT-EVENT-0317]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 317 |
| 2 | **ID/Mã kiểm thử** | NOT-EVENT-0317 |
| 3 | **Tên kiểm thử** | RabbitMQ Consumer Worker — Kiểm thử ACK/NACK trên routing key `feedback.submitted` khi payload rỗng 0 byte [NOT-EVENT-0317] |
| 4 | **Mô tả kiểm thử** | Xác minh kiến trúc hàng đợi, cơ chế xác nhận tin nhắn ACK/NACK/DLQ và khả năng tự phục hồi của `RabbitMqNotificationWorker`: Kiểm thử ACK/NACK trên routing key `feedback.submitted` khi payload rỗng 0 byte. |
| 5 | **Môi trường kiểm thử** | Môi trường Integration QA cô lập cho NotificationEventProcessor, RabbitMqNotificationWorker, EmailDispatcher và LegacyNotificationImporter; NotificationDbContext riêng, RabbitMQ broker/channel giả lập theo dõi ExchangeDeclare/QueueDeclare/BasicAck/BasicNack(requeue) và Dead-Letter Queue `jamesthew.notification.dead.queue`; spy cho NotificationsHub, ContestLiveHub, FCM và SMTP; không kết nối dịch vụ ngoài. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và cấu hình dữ liệu nền/stub: Queue `jamesthew.notification.queue`, routing key `feedback.submitted`. 2) Đóng gói payload sự kiện (IntegrationEventEnvelope v1 hoặc legacy JSON) và kích hoạt: Gửi delivery `feedback.submitted` với tình huống: payload rỗng 0 byte. 3) Theo dõi luồng xử lý tại `NotificationEventProcessor` / `RabbitMqNotificationWorker` (hoặc Importer/EmailDispatcher). 4) Truy vấn lại SQL (`Notifications`, `NotificationRecipients`, `ImportMarkers`) và đối chiếu spy: Kiểm tra lệnh gọi `BasicAckAsync` / `BasicNackAsync(requeue)`, cờ `workerStatus.IsReady` và hàng đợi DLQ. 5) Xác nhận hành vi ACK/NACK/DLQ và tính lũy đẳng khi phát lại cùng sự kiện; lưu log đã che PII. |
| 7 | **Dữ liệu để kiểm thử** | Mục tiêu: Kiểm thử ACK/NACK trên routing key `feedback.submitted` khi payload rỗng 0 byte; Thiết lập Broker: Queue `jamesthew.notification.queue`, routing key `feedback.submitted`; Kịch bản: Gửi delivery `feedback.submitted` với tình huống: payload rỗng 0 byte. |
| 8 | **Kết quả mong đợi** | Worker xử lý đúng chính sách độ tin cậy: ném JsonException -> BasicNack(requeue: false) sang DLQ. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: RabbitMqNotificationWorker (ExecuteAsync/HandleDeliveryAsync/CloseConnectionsAsync); NotificationWorkerStatus. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 318. NOT-EVENT-0318 — RabbitMQ Consumer Worker — Kiểm thử ACK/NACK trên routing key `feedback.submitted` khi kiểu dữ liệu sai (chuỗi thay cho số int ID) [NOT-EVENT-0318]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 318 |
| 2 | **ID/Mã kiểm thử** | NOT-EVENT-0318 |
| 3 | **Tên kiểm thử** | RabbitMQ Consumer Worker — Kiểm thử ACK/NACK trên routing key `feedback.submitted` khi kiểu dữ liệu sai (chuỗi thay cho số int ID) [NOT-EVENT-0318] |
| 4 | **Mô tả kiểm thử** | Xác minh kiến trúc hàng đợi, cơ chế xác nhận tin nhắn ACK/NACK/DLQ và khả năng tự phục hồi của `RabbitMqNotificationWorker`: Kiểm thử ACK/NACK trên routing key `feedback.submitted` khi kiểu dữ liệu sai (chuỗi thay cho số int ID). |
| 5 | **Môi trường kiểm thử** | Môi trường Integration QA cô lập cho NotificationEventProcessor, RabbitMqNotificationWorker, EmailDispatcher và LegacyNotificationImporter; NotificationDbContext riêng, RabbitMQ broker/channel giả lập theo dõi ExchangeDeclare/QueueDeclare/BasicAck/BasicNack(requeue) và Dead-Letter Queue `jamesthew.notification.dead.queue`; spy cho NotificationsHub, ContestLiveHub, FCM và SMTP; không kết nối dịch vụ ngoài. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và cấu hình dữ liệu nền/stub: Queue `jamesthew.notification.queue`, routing key `feedback.submitted`. 2) Đóng gói payload sự kiện (IntegrationEventEnvelope v1 hoặc legacy JSON) và kích hoạt: Gửi delivery `feedback.submitted` với tình huống: kiểu dữ liệu sai (chuỗi thay cho số int ID). 3) Theo dõi luồng xử lý tại `NotificationEventProcessor` / `RabbitMqNotificationWorker` (hoặc Importer/EmailDispatcher). 4) Truy vấn lại SQL (`Notifications`, `NotificationRecipients`, `ImportMarkers`) và đối chiếu spy: Kiểm tra lệnh gọi `BasicAckAsync` / `BasicNackAsync(requeue)`, cờ `workerStatus.IsReady` và hàng đợi DLQ. 5) Xác nhận hành vi ACK/NACK/DLQ và tính lũy đẳng khi phát lại cùng sự kiện; lưu log đã che PII. |
| 7 | **Dữ liệu để kiểm thử** | Mục tiêu: Kiểm thử ACK/NACK trên routing key `feedback.submitted` khi kiểu dữ liệu sai (chuỗi thay cho số int ID); Thiết lập Broker: Queue `jamesthew.notification.queue`, routing key `feedback.submitted`; Kịch bản: Gửi delivery `feedback.submitted` với tình huống: kiểu dữ liệu sai (chuỗi thay cho số int ID). |
| 8 | **Kết quả mong đợi** | Worker xử lý đúng chính sách độ tin cậy: ném JsonException -> BasicNack(requeue: false) sang DLQ. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: RabbitMqNotificationWorker (ExecuteAsync/HandleDeliveryAsync/CloseConnectionsAsync); NotificationWorkerStatus. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 319. NOT-EVENT-0319 — RabbitMQ Consumer Worker — Kiểm thử ACK/NACK trên routing key `feedback.submitted` khi lỗi kết nối SQL tạm thời khi xử lý [NOT-EVENT-0319]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 319 |
| 2 | **ID/Mã kiểm thử** | NOT-EVENT-0319 |
| 3 | **Tên kiểm thử** | RabbitMQ Consumer Worker — Kiểm thử ACK/NACK trên routing key `feedback.submitted` khi lỗi kết nối SQL tạm thời khi xử lý [NOT-EVENT-0319] |
| 4 | **Mô tả kiểm thử** | Xác minh kiến trúc hàng đợi, cơ chế xác nhận tin nhắn ACK/NACK/DLQ và khả năng tự phục hồi của `RabbitMqNotificationWorker`: Kiểm thử ACK/NACK trên routing key `feedback.submitted` khi lỗi kết nối SQL tạm thời khi xử lý. |
| 5 | **Môi trường kiểm thử** | Môi trường Integration QA cô lập cho NotificationEventProcessor, RabbitMqNotificationWorker, EmailDispatcher và LegacyNotificationImporter; NotificationDbContext riêng, RabbitMQ broker/channel giả lập theo dõi ExchangeDeclare/QueueDeclare/BasicAck/BasicNack(requeue) và Dead-Letter Queue `jamesthew.notification.dead.queue`; spy cho NotificationsHub, ContestLiveHub, FCM và SMTP; không kết nối dịch vụ ngoài. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và cấu hình dữ liệu nền/stub: Queue `jamesthew.notification.queue`, routing key `feedback.submitted`. 2) Đóng gói payload sự kiện (IntegrationEventEnvelope v1 hoặc legacy JSON) và kích hoạt: Gửi delivery `feedback.submitted` với tình huống: lỗi kết nối SQL tạm thời khi xử lý. 3) Theo dõi luồng xử lý tại `NotificationEventProcessor` / `RabbitMqNotificationWorker` (hoặc Importer/EmailDispatcher). 4) Truy vấn lại SQL (`Notifications`, `NotificationRecipients`, `ImportMarkers`) và đối chiếu spy: Kiểm tra lệnh gọi `BasicAckAsync` / `BasicNackAsync(requeue)`, cờ `workerStatus.IsReady` và hàng đợi DLQ. 5) Xác nhận hành vi ACK/NACK/DLQ và tính lũy đẳng khi phát lại cùng sự kiện; lưu log đã che PII. |
| 7 | **Dữ liệu để kiểm thử** | Mục tiêu: Kiểm thử ACK/NACK trên routing key `feedback.submitted` khi lỗi kết nối SQL tạm thời khi xử lý; Thiết lập Broker: Queue `jamesthew.notification.queue`, routing key `feedback.submitted`; Kịch bản: Gửi delivery `feedback.submitted` với tình huống: lỗi kết nối SQL tạm thời khi xử lý. |
| 8 | **Kết quả mong đợi** | Worker xử lý đúng chính sách độ tin cậy: BasicNack(requeue: true) để phát lại sau khi DB phục hồi. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: RabbitMqNotificationWorker (ExecuteAsync/HandleDeliveryAsync/CloseConnectionsAsync); NotificationWorkerStatus. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 320. NOT-EVENT-0320 — RabbitMQ Consumer Worker — Cấu hình mặc định `RabbitMQ:HostName='localhost'` và `Port=5672` khi thiếu cấu hình [NOT-EVENT-0320]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 320 |
| 2 | **ID/Mã kiểm thử** | NOT-EVENT-0320 |
| 3 | **Tên kiểm thử** | RabbitMQ Consumer Worker — Cấu hình mặc định `RabbitMQ:HostName='localhost'` và `Port=5672` khi thiếu cấu hình [NOT-EVENT-0320] |
| 4 | **Mô tả kiểm thử** | Xác minh kiến trúc hàng đợi, cơ chế xác nhận tin nhắn ACK/NACK/DLQ và khả năng tự phục hồi của `RabbitMqNotificationWorker`: Cấu hình mặc định `RabbitMQ:HostName='localhost'` và `Port=5672` khi thiếu cấu hình. |
| 5 | **Môi trường kiểm thử** | Môi trường Integration QA cô lập cho NotificationEventProcessor, RabbitMqNotificationWorker, EmailDispatcher và LegacyNotificationImporter; NotificationDbContext riêng, RabbitMQ broker/channel giả lập theo dõi ExchangeDeclare/QueueDeclare/BasicAck/BasicNack(requeue) và Dead-Letter Queue `jamesthew.notification.dead.queue`; spy cho NotificationsHub, ContestLiveHub, FCM và SMTP; không kết nối dịch vụ ngoài. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và cấu hình dữ liệu nền/stub: IConfiguration không khai báo `RabbitMQ:*`. 2) Đóng gói payload sự kiện (IntegrationEventEnvelope v1 hoặc legacy JSON) và kích hoạt: Khởi tạo `ConnectionFactory` trong `RabbitMqNotificationWorker`. 3) Theo dõi luồng xử lý tại `NotificationEventProcessor` / `RabbitMqNotificationWorker` (hoặc Importer/EmailDispatcher). 4) Truy vấn lại SQL (`Notifications`, `NotificationRecipients`, `ImportMarkers`) và đối chiếu spy: Kiểm tra lệnh gọi `BasicAckAsync` / `BasicNackAsync(requeue)`, cờ `workerStatus.IsReady` và hàng đợi DLQ. 5) Xác nhận hành vi ACK/NACK/DLQ và tính lũy đẳng khi phát lại cùng sự kiện; lưu log đã che PII. |
| 7 | **Dữ liệu để kiểm thử** | Mục tiêu: Cấu hình mặc định `RabbitMQ:HostName='localhost'` và `Port=5672` khi thiếu cấu hình; Thiết lập Broker: IConfiguration không khai báo `RabbitMQ:*`; Kịch bản: Khởi tạo `ConnectionFactory` trong `RabbitMqNotificationWorker`. |
| 8 | **Kết quả mong đợi** | Sử dụng fallback an toàn `HostName='localhost'`, `Port=5672`, `UserName=''`, `Password=''`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: RabbitMqNotificationWorker (ExecuteAsync/HandleDeliveryAsync/CloseConnectionsAsync); NotificationWorkerStatus. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 321. NOT-EVENT-0321 — SMTP Email & Legacy Importer — EmailDispatcher.IsConfigured = true khi cả Smtp:Host và Smtp:Port (số nguyên) hợp lệ [NOT-EVENT-0321]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 321 |
| 2 | **ID/Mã kiểm thử** | NOT-EVENT-0321 |
| 3 | **Tên kiểm thử** | SMTP Email & Legacy Importer — EmailDispatcher.IsConfigured = true khi cả Smtp:Host và Smtp:Port (số nguyên) hợp lệ [NOT-EVENT-0321] |
| 4 | **Mô tả kiểm thử** | Kiểm tra tầng gửi thư điện tử SMTP an toàn HTML và bộ di trú dữ liệu lịch sử: EmailDispatcher.IsConfigured = true khi cả Smtp:Host và Smtp:Port (số nguyên) hợp lệ. |
| 5 | **Môi trường kiểm thử** | Môi trường Integration QA cô lập cho NotificationEventProcessor, RabbitMqNotificationWorker, EmailDispatcher và LegacyNotificationImporter; NotificationDbContext riêng, RabbitMQ broker/channel giả lập theo dõi ExchangeDeclare/QueueDeclare/BasicAck/BasicNack(requeue) và Dead-Letter Queue `jamesthew.notification.dead.queue`; spy cho NotificationsHub, ContestLiveHub, FCM và SMTP; không kết nối dịch vụ ngoài. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và cấu hình dữ liệu nền/stub: Smtp:Host='smtp.jamesthew.test', Smtp:Port='587'. 2) Đóng gói payload sự kiện (IntegrationEventEnvelope v1 hoặc legacy JSON) và kích hoạt: Đọc thuộc tính `IsConfigured`. 3) Theo dõi luồng xử lý tại `NotificationEventProcessor` / `RabbitMqNotificationWorker` (hoặc Importer/EmailDispatcher). 4) Truy vấn lại SQL (`Notifications`, `NotificationRecipients`, `ImportMarkers`) và đối chiếu spy: Kiểm tra kết quả trả về, nội dung HTML hoặc dữ liệu bảng `Notifications`/`NotificationRecipients`/`ImportMarkers`. 5) Xác nhận hành vi ACK/NACK/DLQ và tính lũy đẳng khi phát lại cùng sự kiện; lưu log đã che PII. |
| 7 | **Dữ liệu để kiểm thử** | Thiết lập: Smtp:Host='smtp.jamesthew.test', Smtp:Port='587'; Thao tác: Đọc thuộc tính `IsConfigured`. |
| 8 | **Kết quả mong đợi** | `IsConfigured == true`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: EmailDispatcher (IsConfigured/SendGenericNotificationAsync/SendMembershipActivatedAsync/SendContestWinnerAsync/SendChefRecipePublishedAsync). Thiết kế test case chi tiết; chưa chạy thực tế. |

### 322. NOT-EVENT-0322 — SMTP Email & Legacy Importer — EmailDispatcher.IsConfigured = false khi Smtp:Host trống hoặc chỉ có khoảng trắng [NOT-EVENT-0322]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 322 |
| 2 | **ID/Mã kiểm thử** | NOT-EVENT-0322 |
| 3 | **Tên kiểm thử** | SMTP Email & Legacy Importer — EmailDispatcher.IsConfigured = false khi Smtp:Host trống hoặc chỉ có khoảng trắng [NOT-EVENT-0322] |
| 4 | **Mô tả kiểm thử** | Kiểm tra tầng gửi thư điện tử SMTP an toàn HTML và bộ di trú dữ liệu lịch sử: EmailDispatcher.IsConfigured = false khi Smtp:Host trống hoặc chỉ có khoảng trắng. |
| 5 | **Môi trường kiểm thử** | Môi trường Integration QA cô lập cho NotificationEventProcessor, RabbitMqNotificationWorker, EmailDispatcher và LegacyNotificationImporter; NotificationDbContext riêng, RabbitMQ broker/channel giả lập theo dõi ExchangeDeclare/QueueDeclare/BasicAck/BasicNack(requeue) và Dead-Letter Queue `jamesthew.notification.dead.queue`; spy cho NotificationsHub, ContestLiveHub, FCM và SMTP; không kết nối dịch vụ ngoài. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và cấu hình dữ liệu nền/stub: Smtp:Host='   ', Smtp:Port='587'. 2) Đóng gói payload sự kiện (IntegrationEventEnvelope v1 hoặc legacy JSON) và kích hoạt: Đọc `IsConfigured`. 3) Theo dõi luồng xử lý tại `NotificationEventProcessor` / `RabbitMqNotificationWorker` (hoặc Importer/EmailDispatcher). 4) Truy vấn lại SQL (`Notifications`, `NotificationRecipients`, `ImportMarkers`) và đối chiếu spy: Kiểm tra kết quả trả về, nội dung HTML hoặc dữ liệu bảng `Notifications`/`NotificationRecipients`/`ImportMarkers`. 5) Xác nhận hành vi ACK/NACK/DLQ và tính lũy đẳng khi phát lại cùng sự kiện; lưu log đã che PII. |
| 7 | **Dữ liệu để kiểm thử** | Thiết lập: Smtp:Host='   ', Smtp:Port='587'; Thao tác: Đọc `IsConfigured`. |
| 8 | **Kết quả mong đợi** | `IsConfigured == false`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: EmailDispatcher (IsConfigured/SendGenericNotificationAsync/SendMembershipActivatedAsync/SendContestWinnerAsync/SendChefRecipePublishedAsync). Thiết kế test case chi tiết; chưa chạy thực tế. |

### 323. NOT-EVENT-0323 — SMTP Email & Legacy Importer — EmailDispatcher.IsConfigured = false khi Smtp:Port thiếu hoặc không phải số nguyên [NOT-EVENT-0323]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 323 |
| 2 | **ID/Mã kiểm thử** | NOT-EVENT-0323 |
| 3 | **Tên kiểm thử** | SMTP Email & Legacy Importer — EmailDispatcher.IsConfigured = false khi Smtp:Port thiếu hoặc không phải số nguyên [NOT-EVENT-0323] |
| 4 | **Mô tả kiểm thử** | Kiểm tra tầng gửi thư điện tử SMTP an toàn HTML và bộ di trú dữ liệu lịch sử: EmailDispatcher.IsConfigured = false khi Smtp:Port thiếu hoặc không phải số nguyên. |
| 5 | **Môi trường kiểm thử** | Môi trường Integration QA cô lập cho NotificationEventProcessor, RabbitMqNotificationWorker, EmailDispatcher và LegacyNotificationImporter; NotificationDbContext riêng, RabbitMQ broker/channel giả lập theo dõi ExchangeDeclare/QueueDeclare/BasicAck/BasicNack(requeue) và Dead-Letter Queue `jamesthew.notification.dead.queue`; spy cho NotificationsHub, ContestLiveHub, FCM và SMTP; không kết nối dịch vụ ngoài. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và cấu hình dữ liệu nền/stub: Smtp:Host='smtp.jamesthew.test', Smtp:Port='not-a-port'. 2) Đóng gói payload sự kiện (IntegrationEventEnvelope v1 hoặc legacy JSON) và kích hoạt: Đọc `IsConfigured`. 3) Theo dõi luồng xử lý tại `NotificationEventProcessor` / `RabbitMqNotificationWorker` (hoặc Importer/EmailDispatcher). 4) Truy vấn lại SQL (`Notifications`, `NotificationRecipients`, `ImportMarkers`) và đối chiếu spy: Kiểm tra kết quả trả về, nội dung HTML hoặc dữ liệu bảng `Notifications`/`NotificationRecipients`/`ImportMarkers`. 5) Xác nhận hành vi ACK/NACK/DLQ và tính lũy đẳng khi phát lại cùng sự kiện; lưu log đã che PII. |
| 7 | **Dữ liệu để kiểm thử** | Thiết lập: Smtp:Host='smtp.jamesthew.test', Smtp:Port='not-a-port'; Thao tác: Đọc `IsConfigured`. |
| 8 | **Kết quả mong đợi** | `IsConfigured == false`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: EmailDispatcher (IsConfigured/SendGenericNotificationAsync/SendMembershipActivatedAsync/SendContestWinnerAsync/SendChefRecipePublishedAsync). Thiết kế test case chi tiết; chưa chạy thực tế. |

### 324. NOT-EVENT-0324 — SMTP Email & Legacy Importer — SendGenericNotificationAsync bỏ qua an toàn và trả false khi SMTP chưa cấu hình [NOT-EVENT-0324]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 324 |
| 2 | **ID/Mã kiểm thử** | NOT-EVENT-0324 |
| 3 | **Tên kiểm thử** | SMTP Email & Legacy Importer — SendGenericNotificationAsync bỏ qua an toàn và trả false khi SMTP chưa cấu hình [NOT-EVENT-0324] |
| 4 | **Mô tả kiểm thử** | Kiểm tra tầng gửi thư điện tử SMTP an toàn HTML và bộ di trú dữ liệu lịch sử: SendGenericNotificationAsync bỏ qua an toàn và trả false khi SMTP chưa cấu hình. |
| 5 | **Môi trường kiểm thử** | Môi trường Integration QA cô lập cho NotificationEventProcessor, RabbitMqNotificationWorker, EmailDispatcher và LegacyNotificationImporter; NotificationDbContext riêng, RabbitMQ broker/channel giả lập theo dõi ExchangeDeclare/QueueDeclare/BasicAck/BasicNack(requeue) và Dead-Letter Queue `jamesthew.notification.dead.queue`; spy cho NotificationsHub, ContestLiveHub, FCM và SMTP; không kết nối dịch vụ ngoài. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và cấu hình dữ liệu nền/stub: Smtp:Host=''. 2) Đóng gói payload sự kiện (IntegrationEventEnvelope v1 hoặc legacy JSON) và kích hoạt: Gọi `SendGenericNotificationAsync('u@example.test', 'Title', 'Body', '/recipes')`. 3) Theo dõi luồng xử lý tại `NotificationEventProcessor` / `RabbitMqNotificationWorker` (hoặc Importer/EmailDispatcher). 4) Truy vấn lại SQL (`Notifications`, `NotificationRecipients`, `ImportMarkers`) và đối chiếu spy: Kiểm tra kết quả trả về, nội dung HTML hoặc dữ liệu bảng `Notifications`/`NotificationRecipients`/`ImportMarkers`. 5) Xác nhận hành vi ACK/NACK/DLQ và tính lũy đẳng khi phát lại cùng sự kiện; lưu log đã che PII. |
| 7 | **Dữ liệu để kiểm thử** | Thiết lập: Smtp:Host=''; Thao tác: Gọi `SendGenericNotificationAsync('u@example.test', 'Title', 'Body', '/recipes')`. |
| 8 | **Kết quả mong đợi** | Trả về `false`, ghi log `Information`, không mở socket mạng. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: EmailDispatcher (IsConfigured/SendGenericNotificationAsync/SendMembershipActivatedAsync/SendContestWinnerAsync/SendChefRecipePublishedAsync). Thiết kế test case chi tiết; chưa chạy thực tế. |

### 325. NOT-EVENT-0325 — SMTP Email & Legacy Importer — SendGenericNotificationAsync bỏ qua an toàn và trả false khi địa chỉ email người nhận rỗng/khoảng trắng [NOT-EVENT-0325]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 325 |
| 2 | **ID/Mã kiểm thử** | NOT-EVENT-0325 |
| 3 | **Tên kiểm thử** | SMTP Email & Legacy Importer — SendGenericNotificationAsync bỏ qua an toàn và trả false khi địa chỉ email người nhận rỗng/khoảng trắng [NOT-EVENT-0325] |
| 4 | **Mô tả kiểm thử** | Kiểm tra tầng gửi thư điện tử SMTP an toàn HTML và bộ di trú dữ liệu lịch sử: SendGenericNotificationAsync bỏ qua an toàn và trả false khi địa chỉ email người nhận rỗng/khoảng trắng. |
| 5 | **Môi trường kiểm thử** | Môi trường Integration QA cô lập cho NotificationEventProcessor, RabbitMqNotificationWorker, EmailDispatcher và LegacyNotificationImporter; NotificationDbContext riêng, RabbitMQ broker/channel giả lập theo dõi ExchangeDeclare/QueueDeclare/BasicAck/BasicNack(requeue) và Dead-Letter Queue `jamesthew.notification.dead.queue`; spy cho NotificationsHub, ContestLiveHub, FCM và SMTP; không kết nối dịch vụ ngoài. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và cấu hình dữ liệu nền/stub: Smtp:Host='smtp.test', Smtp:Port='2525'. 2) Đóng gói payload sự kiện (IntegrationEventEnvelope v1 hoặc legacy JSON) và kích hoạt: Gọi với `recipientEmail='   '`. 3) Theo dõi luồng xử lý tại `NotificationEventProcessor` / `RabbitMqNotificationWorker` (hoặc Importer/EmailDispatcher). 4) Truy vấn lại SQL (`Notifications`, `NotificationRecipients`, `ImportMarkers`) và đối chiếu spy: Kiểm tra kết quả trả về, nội dung HTML hoặc dữ liệu bảng `Notifications`/`NotificationRecipients`/`ImportMarkers`. 5) Xác nhận hành vi ACK/NACK/DLQ và tính lũy đẳng khi phát lại cùng sự kiện; lưu log đã che PII. |
| 7 | **Dữ liệu để kiểm thử** | Thiết lập: Smtp:Host='smtp.test', Smtp:Port='2525'; Thao tác: Gọi với `recipientEmail='   '`. |
| 8 | **Kết quả mong đợi** | Trả về `false`, không ném `ArgumentException` từ `MailMessage.To.Add`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: EmailDispatcher (IsConfigured/SendGenericNotificationAsync/SendMembershipActivatedAsync/SendContestWinnerAsync/SendChefRecipePublishedAsync). Thiết kế test case chi tiết; chưa chạy thực tế. |

### 326. NOT-EVENT-0326 — SMTP Email & Legacy Importer — SendGenericNotificationAsync mã hóa HTML trên Title, Message, TargetUrl và chuyển `\n` thành `<br/>` [NOT-EVENT-0326]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 326 |
| 2 | **ID/Mã kiểm thử** | NOT-EVENT-0326 |
| 3 | **Tên kiểm thử** | SMTP Email & Legacy Importer — SendGenericNotificationAsync mã hóa HTML trên Title, Message, TargetUrl và chuyển `\n` thành `<br/>` [NOT-EVENT-0326] |
| 4 | **Mô tả kiểm thử** | Kiểm tra tầng gửi thư điện tử SMTP an toàn HTML và bộ di trú dữ liệu lịch sử: SendGenericNotificationAsync mã hóa HTML trên Title, Message, TargetUrl và chuyển `\n` thành `<br/>`. |
| 5 | **Môi trường kiểm thử** | Môi trường Integration QA cô lập cho NotificationEventProcessor, RabbitMqNotificationWorker, EmailDispatcher và LegacyNotificationImporter; NotificationDbContext riêng, RabbitMQ broker/channel giả lập theo dõi ExchangeDeclare/QueueDeclare/BasicAck/BasicNack(requeue) và Dead-Letter Queue `jamesthew.notification.dead.queue`; spy cho NotificationsHub, ContestLiveHub, FCM và SMTP; không kết nối dịch vụ ngoài. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và cấu hình dữ liệu nền/stub: SMTP test listener cục bộ. 2) Đóng gói payload sự kiện (IntegrationEventEnvelope v1 hoặc legacy JSON) và kích hoạt: Title='A & B <script>', Message='L1\nL2 <b>bold</b>', TargetUrl='/recipes?a=1&b=2'. 3) Theo dõi luồng xử lý tại `NotificationEventProcessor` / `RabbitMqNotificationWorker` (hoặc Importer/EmailDispatcher). 4) Truy vấn lại SQL (`Notifications`, `NotificationRecipients`, `ImportMarkers`) và đối chiếu spy: Kiểm tra kết quả trả về, nội dung HTML hoặc dữ liệu bảng `Notifications`/`NotificationRecipients`/`ImportMarkers`. 5) Xác nhận hành vi ACK/NACK/DLQ và tính lũy đẳng khi phát lại cùng sự kiện; lưu log đã che PII. |
| 7 | **Dữ liệu để kiểm thử** | Thiết lập: SMTP test listener cục bộ; Thao tác: Title='A & B <script>', Message='L1\nL2 <b>bold</b>', TargetUrl='/recipes?a=1&b=2'. |
| 8 | **Kết quả mong đợi** | HTML body chứa `<h3>A &amp; B &lt;script&gt;</h3>`, `<p>L1<br/>L2 &lt;b&gt;bold&lt;/b&gt;</p>` và `<code>/recipes?a=1&amp;b=2</code>`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: EmailDispatcher (IsConfigured/SendGenericNotificationAsync/SendMembershipActivatedAsync/SendContestWinnerAsync/SendChefRecipePublishedAsync). Thiết kế test case chi tiết; chưa chạy thực tế. |

### 327. NOT-EVENT-0327 — SMTP Email & Legacy Importer — SendGenericNotificationAsync dùng fallback `'/announcements'` trong nội dung mail khi TargetUrl = null [NOT-EVENT-0327]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 327 |
| 2 | **ID/Mã kiểm thử** | NOT-EVENT-0327 |
| 3 | **Tên kiểm thử** | SMTP Email & Legacy Importer — SendGenericNotificationAsync dùng fallback `'/announcements'` trong nội dung mail khi TargetUrl = null [NOT-EVENT-0327] |
| 4 | **Mô tả kiểm thử** | Kiểm tra tầng gửi thư điện tử SMTP an toàn HTML và bộ di trú dữ liệu lịch sử: SendGenericNotificationAsync dùng fallback `'/announcements'` trong nội dung mail khi TargetUrl = null. |
| 5 | **Môi trường kiểm thử** | Môi trường Integration QA cô lập cho NotificationEventProcessor, RabbitMqNotificationWorker, EmailDispatcher và LegacyNotificationImporter; NotificationDbContext riêng, RabbitMQ broker/channel giả lập theo dõi ExchangeDeclare/QueueDeclare/BasicAck/BasicNack(requeue) và Dead-Letter Queue `jamesthew.notification.dead.queue`; spy cho NotificationsHub, ContestLiveHub, FCM và SMTP; không kết nối dịch vụ ngoài. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và cấu hình dữ liệu nền/stub: SMTP test listener. 2) Đóng gói payload sự kiện (IntegrationEventEnvelope v1 hoặc legacy JSON) và kích hoạt: TargetUrl=null. 3) Theo dõi luồng xử lý tại `NotificationEventProcessor` / `RabbitMqNotificationWorker` (hoặc Importer/EmailDispatcher). 4) Truy vấn lại SQL (`Notifications`, `NotificationRecipients`, `ImportMarkers`) và đối chiếu spy: Kiểm tra kết quả trả về, nội dung HTML hoặc dữ liệu bảng `Notifications`/`NotificationRecipients`/`ImportMarkers`. 5) Xác nhận hành vi ACK/NACK/DLQ và tính lũy đẳng khi phát lại cùng sự kiện; lưu log đã che PII. |
| 7 | **Dữ liệu để kiểm thử** | Thiết lập: SMTP test listener; Thao tác: TargetUrl=null. |
| 8 | **Kết quả mong đợi** | Nội dung mail hiển thị `<code>/announcements</code>`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: EmailDispatcher (IsConfigured/SendGenericNotificationAsync/SendMembershipActivatedAsync/SendContestWinnerAsync/SendChefRecipePublishedAsync). Thiết kế test case chi tiết; chưa chạy thực tế. |

### 328. NOT-EVENT-0328 — SMTP Email & Legacy Importer — EmailDispatcher dùng địa chỉ mặc định `concierge@jamesthew-culinary.com` khi không cấu hình Smtp:FromEmail [NOT-EVENT-0328]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 328 |
| 2 | **ID/Mã kiểm thử** | NOT-EVENT-0328 |
| 3 | **Tên kiểm thử** | SMTP Email & Legacy Importer — EmailDispatcher dùng địa chỉ mặc định `concierge@jamesthew-culinary.com` khi không cấu hình Smtp:FromEmail [NOT-EVENT-0328] |
| 4 | **Mô tả kiểm thử** | Kiểm tra tầng gửi thư điện tử SMTP an toàn HTML và bộ di trú dữ liệu lịch sử: EmailDispatcher dùng địa chỉ mặc định `concierge@jamesthew-culinary.com` khi không cấu hình Smtp:FromEmail. |
| 5 | **Môi trường kiểm thử** | Môi trường Integration QA cô lập cho NotificationEventProcessor, RabbitMqNotificationWorker, EmailDispatcher và LegacyNotificationImporter; NotificationDbContext riêng, RabbitMQ broker/channel giả lập theo dõi ExchangeDeclare/QueueDeclare/BasicAck/BasicNack(requeue) và Dead-Letter Queue `jamesthew.notification.dead.queue`; spy cho NotificationsHub, ContestLiveHub, FCM và SMTP; không kết nối dịch vụ ngoài. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và cấu hình dữ liệu nền/stub: Không đặt `Smtp:FromEmail` / `Smtp:FromName`. 2) Đóng gói payload sự kiện (IntegrationEventEnvelope v1 hoặc legacy JSON) và kích hoạt: Kiểm tra `MailMessage.From`. 3) Theo dõi luồng xử lý tại `NotificationEventProcessor` / `RabbitMqNotificationWorker` (hoặc Importer/EmailDispatcher). 4) Truy vấn lại SQL (`Notifications`, `NotificationRecipients`, `ImportMarkers`) và đối chiếu spy: Kiểm tra kết quả trả về, nội dung HTML hoặc dữ liệu bảng `Notifications`/`NotificationRecipients`/`ImportMarkers`. 5) Xác nhận hành vi ACK/NACK/DLQ và tính lũy đẳng khi phát lại cùng sự kiện; lưu log đã che PII. |
| 7 | **Dữ liệu để kiểm thử** | Thiết lập: Không đặt `Smtp:FromEmail` / `Smtp:FromName`; Thao tác: Kiểm tra `MailMessage.From`. |
| 8 | **Kết quả mong đợi** | `From.Address == 'concierge@jamesthew-culinary.com'` và `DisplayName == 'Chef James Thew Culinary Atelier'`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: EmailDispatcher (IsConfigured/SendGenericNotificationAsync/SendMembershipActivatedAsync/SendContestWinnerAsync/SendChefRecipePublishedAsync). Thiết kế test case chi tiết; chưa chạy thực tế. |

### 329. NOT-EVENT-0329 — SMTP Email & Legacy Importer — EmailDispatcher gán `NetworkCredential` khi có `Smtp:Username` và bỏ qua khi `Username` trống [NOT-EVENT-0329]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 329 |
| 2 | **ID/Mã kiểm thử** | NOT-EVENT-0329 |
| 3 | **Tên kiểm thử** | SMTP Email & Legacy Importer — EmailDispatcher gán `NetworkCredential` khi có `Smtp:Username` và bỏ qua khi `Username` trống [NOT-EVENT-0329] |
| 4 | **Mô tả kiểm thử** | Kiểm tra tầng gửi thư điện tử SMTP an toàn HTML và bộ di trú dữ liệu lịch sử: EmailDispatcher gán `NetworkCredential` khi có `Smtp:Username` và bỏ qua khi `Username` trống. |
| 5 | **Môi trường kiểm thử** | Môi trường Integration QA cô lập cho NotificationEventProcessor, RabbitMqNotificationWorker, EmailDispatcher và LegacyNotificationImporter; NotificationDbContext riêng, RabbitMQ broker/channel giả lập theo dõi ExchangeDeclare/QueueDeclare/BasicAck/BasicNack(requeue) và Dead-Letter Queue `jamesthew.notification.dead.queue`; spy cho NotificationsHub, ContestLiveHub, FCM và SMTP; không kết nối dịch vụ ngoài. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và cấu hình dữ liệu nền/stub: Thử 2 cấu hình: có `Smtp:Username='apikey'` và `Smtp:Username=''`. 2) Đóng gói payload sự kiện (IntegrationEventEnvelope v1 hoặc legacy JSON) và kích hoạt: Kiểm tra `SmtpClient.Credentials`. 3) Theo dõi luồng xử lý tại `NotificationEventProcessor` / `RabbitMqNotificationWorker` (hoặc Importer/EmailDispatcher). 4) Truy vấn lại SQL (`Notifications`, `NotificationRecipients`, `ImportMarkers`) và đối chiếu spy: Kiểm tra kết quả trả về, nội dung HTML hoặc dữ liệu bảng `Notifications`/`NotificationRecipients`/`ImportMarkers`. 5) Xác nhận hành vi ACK/NACK/DLQ và tính lũy đẳng khi phát lại cùng sự kiện; lưu log đã che PII. |
| 7 | **Dữ liệu để kiểm thử** | Thiết lập: Thử 2 cấu hình: có `Smtp:Username='apikey'` và `Smtp:Username=''`; Thao tác: Kiểm tra `SmtpClient.Credentials`. |
| 8 | **Kết quả mong đợi** | Gán credential đúng khi có username; để mặc định anonymous relay khi username rỗng. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: EmailDispatcher (IsConfigured/SendGenericNotificationAsync/SendMembershipActivatedAsync/SendContestWinnerAsync/SendChefRecipePublishedAsync). Thiết kế test case chi tiết; chưa chạy thực tế. |

### 330. NOT-EVENT-0330 — SMTP Email & Legacy Importer — EmailDispatcher mặc định `EnableSsl = true` và cho phép tắt `Smtp:EnableSsl = false` cho mailhog/papercut QA [NOT-EVENT-0330]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 330 |
| 2 | **ID/Mã kiểm thử** | NOT-EVENT-0330 |
| 3 | **Tên kiểm thử** | SMTP Email & Legacy Importer — EmailDispatcher mặc định `EnableSsl = true` và cho phép tắt `Smtp:EnableSsl = false` cho mailhog/papercut QA [NOT-EVENT-0330] |
| 4 | **Mô tả kiểm thử** | Kiểm tra tầng gửi thư điện tử SMTP an toàn HTML và bộ di trú dữ liệu lịch sử: EmailDispatcher mặc định `EnableSsl = true` và cho phép tắt `Smtp:EnableSsl = false` cho mailhog/papercut QA. |
| 5 | **Môi trường kiểm thử** | Môi trường Integration QA cô lập cho NotificationEventProcessor, RabbitMqNotificationWorker, EmailDispatcher và LegacyNotificationImporter; NotificationDbContext riêng, RabbitMQ broker/channel giả lập theo dõi ExchangeDeclare/QueueDeclare/BasicAck/BasicNack(requeue) và Dead-Letter Queue `jamesthew.notification.dead.queue`; spy cho NotificationsHub, ContestLiveHub, FCM và SMTP; không kết nối dịch vụ ngoài. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và cấu hình dữ liệu nền/stub: Đặt `Smtp:EnableSsl='false'`. 2) Đóng gói payload sự kiện (IntegrationEventEnvelope v1 hoặc legacy JSON) và kích hoạt: Gửi mail qua local SMTP QA. 3) Theo dõi luồng xử lý tại `NotificationEventProcessor` / `RabbitMqNotificationWorker` (hoặc Importer/EmailDispatcher). 4) Truy vấn lại SQL (`Notifications`, `NotificationRecipients`, `ImportMarkers`) và đối chiếu spy: Kiểm tra kết quả trả về, nội dung HTML hoặc dữ liệu bảng `Notifications`/`NotificationRecipients`/`ImportMarkers`. 5) Xác nhận hành vi ACK/NACK/DLQ và tính lũy đẳng khi phát lại cùng sự kiện; lưu log đã che PII. |
| 7 | **Dữ liệu để kiểm thử** | Thiết lập: Đặt `Smtp:EnableSsl='false'`; Thao tác: Gửi mail qua local SMTP QA. |
| 8 | **Kết quả mong đợi** | Kết nối không ép TLS khi `EnableSsl=false`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: EmailDispatcher (IsConfigured/SendGenericNotificationAsync/SendMembershipActivatedAsync/SendContestWinnerAsync/SendChefRecipePublishedAsync). Thiết kế test case chi tiết; chưa chạy thực tế. |

### 331. NOT-EVENT-0331 — SMTP Email & Legacy Importer — EmailDispatcher bắt mọi ngoại lệ mạng `SmtpException` và trả `false` thay vì làm gãy luồng nghiệp vụ [NOT-EVENT-0331]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 331 |
| 2 | **ID/Mã kiểm thử** | NOT-EVENT-0331 |
| 3 | **Tên kiểm thử** | SMTP Email & Legacy Importer — EmailDispatcher bắt mọi ngoại lệ mạng `SmtpException` và trả `false` thay vì làm gãy luồng nghiệp vụ [NOT-EVENT-0331] |
| 4 | **Mô tả kiểm thử** | Kiểm tra tầng gửi thư điện tử SMTP an toàn HTML và bộ di trú dữ liệu lịch sử: EmailDispatcher bắt mọi ngoại lệ mạng `SmtpException` và trả `false` thay vì làm gãy luồng nghiệp vụ. |
| 5 | **Môi trường kiểm thử** | Môi trường Integration QA cô lập cho NotificationEventProcessor, RabbitMqNotificationWorker, EmailDispatcher và LegacyNotificationImporter; NotificationDbContext riêng, RabbitMQ broker/channel giả lập theo dõi ExchangeDeclare/QueueDeclare/BasicAck/BasicNack(requeue) và Dead-Letter Queue `jamesthew.notification.dead.queue`; spy cho NotificationsHub, ContestLiveHub, FCM và SMTP; không kết nối dịch vụ ngoài. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và cấu hình dữ liệu nền/stub: Trỏ `Smtp:Host='127.0.0.1'`, cổng đóng không có listener. 2) Đóng gói payload sự kiện (IntegrationEventEnvelope v1 hoặc legacy JSON) và kích hoạt: Gọi `SendGenericNotificationAsync`. 3) Theo dõi luồng xử lý tại `NotificationEventProcessor` / `RabbitMqNotificationWorker` (hoặc Importer/EmailDispatcher). 4) Truy vấn lại SQL (`Notifications`, `NotificationRecipients`, `ImportMarkers`) và đối chiếu spy: Kiểm tra kết quả trả về, nội dung HTML hoặc dữ liệu bảng `Notifications`/`NotificationRecipients`/`ImportMarkers`. 5) Xác nhận hành vi ACK/NACK/DLQ và tính lũy đẳng khi phát lại cùng sự kiện; lưu log đã che PII. |
| 7 | **Dữ liệu để kiểm thử** | Thiết lập: Trỏ `Smtp:Host='127.0.0.1'`, cổng đóng không có listener; Thao tác: Gọi `SendGenericNotificationAsync`. |
| 8 | **Kết quả mong đợi** | Bắt ngoại lệ, ghi `LogError` và trả về `false` an toàn. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: EmailDispatcher (IsConfigured/SendGenericNotificationAsync/SendMembershipActivatedAsync/SendContestWinnerAsync/SendChefRecipePublishedAsync). Thiết kế test case chi tiết; chưa chạy thực tế. |

### 332. NOT-EVENT-0332 — SMTP Email & Legacy Importer — EmailDispatcher KHÔNG nuốt `OperationCanceledException` khi token hủy được kích hoạt [NOT-EVENT-0332]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 332 |
| 2 | **ID/Mã kiểm thử** | NOT-EVENT-0332 |
| 3 | **Tên kiểm thử** | SMTP Email & Legacy Importer — EmailDispatcher KHÔNG nuốt `OperationCanceledException` khi token hủy được kích hoạt [NOT-EVENT-0332] |
| 4 | **Mô tả kiểm thử** | Kiểm tra tầng gửi thư điện tử SMTP an toàn HTML và bộ di trú dữ liệu lịch sử: EmailDispatcher KHÔNG nuốt `OperationCanceledException` khi token hủy được kích hoạt. |
| 5 | **Môi trường kiểm thử** | Môi trường Integration QA cô lập cho NotificationEventProcessor, RabbitMqNotificationWorker, EmailDispatcher và LegacyNotificationImporter; NotificationDbContext riêng, RabbitMQ broker/channel giả lập theo dõi ExchangeDeclare/QueueDeclare/BasicAck/BasicNack(requeue) và Dead-Letter Queue `jamesthew.notification.dead.queue`; spy cho NotificationsHub, ContestLiveHub, FCM và SMTP; không kết nối dịch vụ ngoài. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và cấu hình dữ liệu nền/stub: Truyền `CancellationToken` đã bị cancel. 2) Đóng gói payload sự kiện (IntegrationEventEnvelope v1 hoặc legacy JSON) và kích hoạt: Gọi `SendGenericNotificationAsync`. 3) Theo dõi luồng xử lý tại `NotificationEventProcessor` / `RabbitMqNotificationWorker` (hoặc Importer/EmailDispatcher). 4) Truy vấn lại SQL (`Notifications`, `NotificationRecipients`, `ImportMarkers`) và đối chiếu spy: Kiểm tra kết quả trả về, nội dung HTML hoặc dữ liệu bảng `Notifications`/`NotificationRecipients`/`ImportMarkers`. 5) Xác nhận hành vi ACK/NACK/DLQ và tính lũy đẳng khi phát lại cùng sự kiện; lưu log đã che PII. |
| 7 | **Dữ liệu để kiểm thử** | Thiết lập: Truyền `CancellationToken` đã bị cancel; Thao tác: Gọi `SendGenericNotificationAsync`. |
| 8 | **Kết quả mong đợi** | `when (exception is not OperationCanceledException)` để ngoại lệ hủy nổi lên đúng chuẩn. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: EmailDispatcher (IsConfigured/SendGenericNotificationAsync/SendMembershipActivatedAsync/SendContestWinnerAsync/SendChefRecipePublishedAsync). Thiết kế test case chi tiết; chưa chạy thực tế. |

### 333. NOT-EVENT-0333 — SMTP Email & Legacy Importer — SendMembershipActivatedAsync tạo đúng tiêu đề và định dạng số tiền 2 chữ số thập phân [NOT-EVENT-0333]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 333 |
| 2 | **ID/Mã kiểm thử** | NOT-EVENT-0333 |
| 3 | **Tên kiểm thử** | SMTP Email & Legacy Importer — SendMembershipActivatedAsync tạo đúng tiêu đề và định dạng số tiền 2 chữ số thập phân [NOT-EVENT-0333] |
| 4 | **Mô tả kiểm thử** | Kiểm tra tầng gửi thư điện tử SMTP an toàn HTML và bộ di trú dữ liệu lịch sử: SendMembershipActivatedAsync tạo đúng tiêu đề và định dạng số tiền 2 chữ số thập phân. |
| 5 | **Môi trường kiểm thử** | Môi trường Integration QA cô lập cho NotificationEventProcessor, RabbitMqNotificationWorker, EmailDispatcher và LegacyNotificationImporter; NotificationDbContext riêng, RabbitMQ broker/channel giả lập theo dõi ExchangeDeclare/QueueDeclare/BasicAck/BasicNack(requeue) và Dead-Letter Queue `jamesthew.notification.dead.queue`; spy cho NotificationsHub, ContestLiveHub, FCM và SMTP; không kết nối dịch vụ ngoài. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và cấu hình dữ liệu nền/stub: SMTP spy/listener. 2) Đóng gói payload sự kiện (IntegrationEventEnvelope v1 hoặc legacy JSON) và kích hoạt: PlanType='YEARLY', Amount=100. 3) Theo dõi luồng xử lý tại `NotificationEventProcessor` / `RabbitMqNotificationWorker` (hoặc Importer/EmailDispatcher). 4) Truy vấn lại SQL (`Notifications`, `NotificationRecipients`, `ImportMarkers`) và đối chiếu spy: Kiểm tra kết quả trả về, nội dung HTML hoặc dữ liệu bảng `Notifications`/`NotificationRecipients`/`ImportMarkers`. 5) Xác nhận hành vi ACK/NACK/DLQ và tính lũy đẳng khi phát lại cùng sự kiện; lưu log đã che PII. |
| 7 | **Dữ liệu để kiểm thử** | Thiết lập: SMTP spy/listener; Thao tác: PlanType='YEARLY', Amount=100. |
| 8 | **Kết quả mong đợi** | Subject `'Your Chef James Thew membership is active'`, body chứa `'YEARLY'` và `'$100.00'`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: EmailDispatcher (IsConfigured/SendGenericNotificationAsync/SendMembershipActivatedAsync/SendContestWinnerAsync/SendChefRecipePublishedAsync). Thiết kế test case chi tiết; chưa chạy thực tế. |

### 334. NOT-EVENT-0334 — SMTP Email & Legacy Importer — SendContestWinnerAsync tạo đúng tiêu đề `Congratulations: {ContestTitle}` và nội dung giải thưởng [NOT-EVENT-0334]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 334 |
| 2 | **ID/Mã kiểm thử** | NOT-EVENT-0334 |
| 3 | **Tên kiểm thử** | SMTP Email & Legacy Importer — SendContestWinnerAsync tạo đúng tiêu đề `Congratulations: {ContestTitle}` và nội dung giải thưởng [NOT-EVENT-0334] |
| 4 | **Mô tả kiểm thử** | Kiểm tra tầng gửi thư điện tử SMTP an toàn HTML và bộ di trú dữ liệu lịch sử: SendContestWinnerAsync tạo đúng tiêu đề `Congratulations: {ContestTitle}` và nội dung giải thưởng. |
| 5 | **Môi trường kiểm thử** | Môi trường Integration QA cô lập cho NotificationEventProcessor, RabbitMqNotificationWorker, EmailDispatcher và LegacyNotificationImporter; NotificationDbContext riêng, RabbitMQ broker/channel giả lập theo dõi ExchangeDeclare/QueueDeclare/BasicAck/BasicNack(requeue) và Dead-Letter Queue `jamesthew.notification.dead.queue`; spy cho NotificationsHub, ContestLiveHub, FCM và SMTP; không kết nối dịch vụ ngoài. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và cấu hình dữ liệu nền/stub: SMTP spy/listener. 2) Đóng gói payload sự kiện (IntegrationEventEnvelope v1 hoặc legacy JSON) và kích hoạt: WinnerName='An', ContestTitle='Pastry Cup', PrizeDetails='$500 Voucher'. 3) Theo dõi luồng xử lý tại `NotificationEventProcessor` / `RabbitMqNotificationWorker` (hoặc Importer/EmailDispatcher). 4) Truy vấn lại SQL (`Notifications`, `NotificationRecipients`, `ImportMarkers`) và đối chiếu spy: Kiểm tra kết quả trả về, nội dung HTML hoặc dữ liệu bảng `Notifications`/`NotificationRecipients`/`ImportMarkers`. 5) Xác nhận hành vi ACK/NACK/DLQ và tính lũy đẳng khi phát lại cùng sự kiện; lưu log đã che PII. |
| 7 | **Dữ liệu để kiểm thử** | Thiết lập: SMTP spy/listener; Thao tác: WinnerName='An', ContestTitle='Pastry Cup', PrizeDetails='$500 Voucher'. |
| 8 | **Kết quả mong đợi** | Subject `'Congratulations: Pastry Cup'`, body chứa tên người thắng và chi tiết giải đã encode HTML. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: EmailDispatcher (IsConfigured/SendGenericNotificationAsync/SendMembershipActivatedAsync/SendContestWinnerAsync/SendChefRecipePublishedAsync). Thiết kế test case chi tiết; chưa chạy thực tế. |

### 335. NOT-EVENT-0335 — SMTP Email & Legacy Importer — SendChefRecipePublishedAsync tạo đúng tiêu đề `New Recipe by {ChefName}: {Title}` và đường dẫn `/recipes/{RecipeId}` [NOT-EVENT-0335]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 335 |
| 2 | **ID/Mã kiểm thử** | NOT-EVENT-0335 |
| 3 | **Tên kiểm thử** | SMTP Email & Legacy Importer — SendChefRecipePublishedAsync tạo đúng tiêu đề `New Recipe by {ChefName}: {Title}` và đường dẫn `/recipes/{RecipeId}` [NOT-EVENT-0335] |
| 4 | **Mô tả kiểm thử** | Kiểm tra tầng gửi thư điện tử SMTP an toàn HTML và bộ di trú dữ liệu lịch sử: SendChefRecipePublishedAsync tạo đúng tiêu đề `New Recipe by {ChefName}: {Title}` và đường dẫn `/recipes/{RecipeId}`. |
| 5 | **Môi trường kiểm thử** | Môi trường Integration QA cô lập cho NotificationEventProcessor, RabbitMqNotificationWorker, EmailDispatcher và LegacyNotificationImporter; NotificationDbContext riêng, RabbitMQ broker/channel giả lập theo dõi ExchangeDeclare/QueueDeclare/BasicAck/BasicNack(requeue) và Dead-Letter Queue `jamesthew.notification.dead.queue`; spy cho NotificationsHub, ContestLiveHub, FCM và SMTP; không kết nối dịch vụ ngoài. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và cấu hình dữ liệu nền/stub: SMTP spy/listener. 2) Đóng gói payload sự kiện (IntegrationEventEnvelope v1 hoặc legacy JSON) và kích hoạt: ChefName='James', Title='Duck Confit', ContentType='VIDEO', CategoryName='French', RecipeId=77. 3) Theo dõi luồng xử lý tại `NotificationEventProcessor` / `RabbitMqNotificationWorker` (hoặc Importer/EmailDispatcher). 4) Truy vấn lại SQL (`Notifications`, `NotificationRecipients`, `ImportMarkers`) và đối chiếu spy: Kiểm tra kết quả trả về, nội dung HTML hoặc dữ liệu bảng `Notifications`/`NotificationRecipients`/`ImportMarkers`. 5) Xác nhận hành vi ACK/NACK/DLQ và tính lũy đẳng khi phát lại cùng sự kiện; lưu log đã che PII. |
| 7 | **Dữ liệu để kiểm thử** | Thiết lập: SMTP spy/listener; Thao tác: ChefName='James', Title='Duck Confit', ContentType='VIDEO', CategoryName='French', RecipeId=77. |
| 8 | **Kết quả mong đợi** | Subject `'New Recipe by James: Duck Confit'`, body hiển thị `'video'`, `'French'` và `'/recipes/77'`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: EmailDispatcher (IsConfigured/SendGenericNotificationAsync/SendMembershipActivatedAsync/SendContestWinnerAsync/SendChefRecipePublishedAsync). Thiết kế test case chi tiết; chưa chạy thực tế. |

### 336. NOT-EVENT-0336 — SMTP Email & Legacy Importer — SendGenericNotificationAsync xử lý chuỗi tiếng Việt Unicode dài 1000 ký tự không lỗi encoding [NOT-EVENT-0336]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 336 |
| 2 | **ID/Mã kiểm thử** | NOT-EVENT-0336 |
| 3 | **Tên kiểm thử** | SMTP Email & Legacy Importer — SendGenericNotificationAsync xử lý chuỗi tiếng Việt Unicode dài 1000 ký tự không lỗi encoding [NOT-EVENT-0336] |
| 4 | **Mô tả kiểm thử** | Kiểm tra tầng gửi thư điện tử SMTP an toàn HTML và bộ di trú dữ liệu lịch sử: SendGenericNotificationAsync xử lý chuỗi tiếng Việt Unicode dài 1000 ký tự không lỗi encoding. |
| 5 | **Môi trường kiểm thử** | Môi trường Integration QA cô lập cho NotificationEventProcessor, RabbitMqNotificationWorker, EmailDispatcher và LegacyNotificationImporter; NotificationDbContext riêng, RabbitMQ broker/channel giả lập theo dõi ExchangeDeclare/QueueDeclare/BasicAck/BasicNack(requeue) và Dead-Letter Queue `jamesthew.notification.dead.queue`; spy cho NotificationsHub, ContestLiveHub, FCM và SMTP; không kết nối dịch vụ ngoài. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và cấu hình dữ liệu nền/stub: SMTP listener UTF-8. 2) Đóng gói payload sự kiện (IntegrationEventEnvelope v1 hoặc legacy JSON) và kích hoạt: Title và Message tiếng Việt có dấu đầy đủ. 3) Theo dõi luồng xử lý tại `NotificationEventProcessor` / `RabbitMqNotificationWorker` (hoặc Importer/EmailDispatcher). 4) Truy vấn lại SQL (`Notifications`, `NotificationRecipients`, `ImportMarkers`) và đối chiếu spy: Kiểm tra kết quả trả về, nội dung HTML hoặc dữ liệu bảng `Notifications`/`NotificationRecipients`/`ImportMarkers`. 5) Xác nhận hành vi ACK/NACK/DLQ và tính lũy đẳng khi phát lại cùng sự kiện; lưu log đã che PII. |
| 7 | **Dữ liệu để kiểm thử** | Thiết lập: SMTP listener UTF-8; Thao tác: Title và Message tiếng Việt có dấu đầy đủ. |
| 8 | **Kết quả mong đợi** | Gửi thành công không biến dạng ký tự UTF-8. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: EmailDispatcher (IsConfigured/SendGenericNotificationAsync/SendMembershipActivatedAsync/SendContestWinnerAsync/SendChefRecipePublishedAsync). Thiết kế test case chi tiết; chưa chạy thực tế. |

### 337. NOT-EVENT-0337 — SMTP Email & Legacy Importer — SendMembershipActivatedAsync bỏ qua êm ái khi SMTP chưa cấu hình [NOT-EVENT-0337]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 337 |
| 2 | **ID/Mã kiểm thử** | NOT-EVENT-0337 |
| 3 | **Tên kiểm thử** | SMTP Email & Legacy Importer — SendMembershipActivatedAsync bỏ qua êm ái khi SMTP chưa cấu hình [NOT-EVENT-0337] |
| 4 | **Mô tả kiểm thử** | Kiểm tra tầng gửi thư điện tử SMTP an toàn HTML và bộ di trú dữ liệu lịch sử: SendMembershipActivatedAsync bỏ qua êm ái khi SMTP chưa cấu hình. |
| 5 | **Môi trường kiểm thử** | Môi trường Integration QA cô lập cho NotificationEventProcessor, RabbitMqNotificationWorker, EmailDispatcher và LegacyNotificationImporter; NotificationDbContext riêng, RabbitMQ broker/channel giả lập theo dõi ExchangeDeclare/QueueDeclare/BasicAck/BasicNack(requeue) và Dead-Letter Queue `jamesthew.notification.dead.queue`; spy cho NotificationsHub, ContestLiveHub, FCM và SMTP; không kết nối dịch vụ ngoài. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và cấu hình dữ liệu nền/stub: Smtp:Host=''. 2) Đóng gói payload sự kiện (IntegrationEventEnvelope v1 hoặc legacy JSON) và kích hoạt: Gọi `SendMembershipActivatedAsync`. 3) Theo dõi luồng xử lý tại `NotificationEventProcessor` / `RabbitMqNotificationWorker` (hoặc Importer/EmailDispatcher). 4) Truy vấn lại SQL (`Notifications`, `NotificationRecipients`, `ImportMarkers`) và đối chiếu spy: Kiểm tra kết quả trả về, nội dung HTML hoặc dữ liệu bảng `Notifications`/`NotificationRecipients`/`ImportMarkers`. 5) Xác nhận hành vi ACK/NACK/DLQ và tính lũy đẳng khi phát lại cùng sự kiện; lưu log đã che PII. |
| 7 | **Dữ liệu để kiểm thử** | Thiết lập: Smtp:Host=''; Thao tác: Gọi `SendMembershipActivatedAsync`. |
| 8 | **Kết quả mong đợi** | Hoàn tất không lỗi. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: EmailDispatcher (IsConfigured/SendGenericNotificationAsync/SendMembershipActivatedAsync/SendContestWinnerAsync/SendChefRecipePublishedAsync). Thiết kế test case chi tiết; chưa chạy thực tế. |

### 338. NOT-EVENT-0338 — SMTP Email & Legacy Importer — SendContestWinnerAsync bỏ qua êm ái khi WinnerEmail rỗng [NOT-EVENT-0338]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 338 |
| 2 | **ID/Mã kiểm thử** | NOT-EVENT-0338 |
| 3 | **Tên kiểm thử** | SMTP Email & Legacy Importer — SendContestWinnerAsync bỏ qua êm ái khi WinnerEmail rỗng [NOT-EVENT-0338] |
| 4 | **Mô tả kiểm thử** | Kiểm tra tầng gửi thư điện tử SMTP an toàn HTML và bộ di trú dữ liệu lịch sử: SendContestWinnerAsync bỏ qua êm ái khi WinnerEmail rỗng. |
| 5 | **Môi trường kiểm thử** | Môi trường Integration QA cô lập cho NotificationEventProcessor, RabbitMqNotificationWorker, EmailDispatcher và LegacyNotificationImporter; NotificationDbContext riêng, RabbitMQ broker/channel giả lập theo dõi ExchangeDeclare/QueueDeclare/BasicAck/BasicNack(requeue) và Dead-Letter Queue `jamesthew.notification.dead.queue`; spy cho NotificationsHub, ContestLiveHub, FCM và SMTP; không kết nối dịch vụ ngoài. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và cấu hình dữ liệu nền/stub: Smtp:Host='smtp.test', Port='587'. 2) Đóng gói payload sự kiện (IntegrationEventEnvelope v1 hoặc legacy JSON) và kích hoạt: WinnerEmail=''. 3) Theo dõi luồng xử lý tại `NotificationEventProcessor` / `RabbitMqNotificationWorker` (hoặc Importer/EmailDispatcher). 4) Truy vấn lại SQL (`Notifications`, `NotificationRecipients`, `ImportMarkers`) và đối chiếu spy: Kiểm tra kết quả trả về, nội dung HTML hoặc dữ liệu bảng `Notifications`/`NotificationRecipients`/`ImportMarkers`. 5) Xác nhận hành vi ACK/NACK/DLQ và tính lũy đẳng khi phát lại cùng sự kiện; lưu log đã che PII. |
| 7 | **Dữ liệu để kiểm thử** | Thiết lập: Smtp:Host='smtp.test', Port='587'; Thao tác: WinnerEmail=''. |
| 8 | **Kết quả mong đợi** | Hoàn tất không mở kết nối SMTP. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: EmailDispatcher (IsConfigured/SendGenericNotificationAsync/SendMembershipActivatedAsync/SendContestWinnerAsync/SendChefRecipePublishedAsync). Thiết kế test case chi tiết; chưa chạy thực tế. |

### 339. NOT-EVENT-0339 — SMTP Email & Legacy Importer — SendChefRecipePublishedAsync bỏ qua êm ái khi recipientEmail rỗng [NOT-EVENT-0339]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 339 |
| 2 | **ID/Mã kiểm thử** | NOT-EVENT-0339 |
| 3 | **Tên kiểm thử** | SMTP Email & Legacy Importer — SendChefRecipePublishedAsync bỏ qua êm ái khi recipientEmail rỗng [NOT-EVENT-0339] |
| 4 | **Mô tả kiểm thử** | Kiểm tra tầng gửi thư điện tử SMTP an toàn HTML và bộ di trú dữ liệu lịch sử: SendChefRecipePublishedAsync bỏ qua êm ái khi recipientEmail rỗng. |
| 5 | **Môi trường kiểm thử** | Môi trường Integration QA cô lập cho NotificationEventProcessor, RabbitMqNotificationWorker, EmailDispatcher và LegacyNotificationImporter; NotificationDbContext riêng, RabbitMQ broker/channel giả lập theo dõi ExchangeDeclare/QueueDeclare/BasicAck/BasicNack(requeue) và Dead-Letter Queue `jamesthew.notification.dead.queue`; spy cho NotificationsHub, ContestLiveHub, FCM và SMTP; không kết nối dịch vụ ngoài. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và cấu hình dữ liệu nền/stub: Smtp:Host='smtp.test', Port='587'. 2) Đóng gói payload sự kiện (IntegrationEventEnvelope v1 hoặc legacy JSON) và kích hoạt: recipientEmail=''. 3) Theo dõi luồng xử lý tại `NotificationEventProcessor` / `RabbitMqNotificationWorker` (hoặc Importer/EmailDispatcher). 4) Truy vấn lại SQL (`Notifications`, `NotificationRecipients`, `ImportMarkers`) và đối chiếu spy: Kiểm tra kết quả trả về, nội dung HTML hoặc dữ liệu bảng `Notifications`/`NotificationRecipients`/`ImportMarkers`. 5) Xác nhận hành vi ACK/NACK/DLQ và tính lũy đẳng khi phát lại cùng sự kiện; lưu log đã che PII. |
| 7 | **Dữ liệu để kiểm thử** | Thiết lập: Smtp:Host='smtp.test', Port='587'; Thao tác: recipientEmail=''. |
| 8 | **Kết quả mong đợi** | Hoàn tất không lỗi. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: EmailDispatcher (IsConfigured/SendGenericNotificationAsync/SendMembershipActivatedAsync/SendContestWinnerAsync/SendChefRecipePublishedAsync). Thiết kế test case chi tiết; chưa chạy thực tế. |

### 340. NOT-EVENT-0340 — SMTP Email & Legacy Importer — Timeout của SmtpClient được giới hạn ở 10.000ms tránh treo worker vô hạn [NOT-EVENT-0340]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 340 |
| 2 | **ID/Mã kiểm thử** | NOT-EVENT-0340 |
| 3 | **Tên kiểm thử** | SMTP Email & Legacy Importer — Timeout của SmtpClient được giới hạn ở 10.000ms tránh treo worker vô hạn [NOT-EVENT-0340] |
| 4 | **Mô tả kiểm thử** | Kiểm tra tầng gửi thư điện tử SMTP an toàn HTML và bộ di trú dữ liệu lịch sử: Timeout của SmtpClient được giới hạn ở 10.000ms tránh treo worker vô hạn. |
| 5 | **Môi trường kiểm thử** | Môi trường Integration QA cô lập cho NotificationEventProcessor, RabbitMqNotificationWorker, EmailDispatcher và LegacyNotificationImporter; NotificationDbContext riêng, RabbitMQ broker/channel giả lập theo dõi ExchangeDeclare/QueueDeclare/BasicAck/BasicNack(requeue) và Dead-Letter Queue `jamesthew.notification.dead.queue`; spy cho NotificationsHub, ContestLiveHub, FCM và SMTP; không kết nối dịch vụ ngoài. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và cấu hình dữ liệu nền/stub: Kiểm tra cấu hình `SmtpClient`. 2) Đóng gói payload sự kiện (IntegrationEventEnvelope v1 hoặc legacy JSON) và kích hoạt: Khởi tạo gửi mail. 3) Theo dõi luồng xử lý tại `NotificationEventProcessor` / `RabbitMqNotificationWorker` (hoặc Importer/EmailDispatcher). 4) Truy vấn lại SQL (`Notifications`, `NotificationRecipients`, `ImportMarkers`) và đối chiếu spy: Kiểm tra kết quả trả về, nội dung HTML hoặc dữ liệu bảng `Notifications`/`NotificationRecipients`/`ImportMarkers`. 5) Xác nhận hành vi ACK/NACK/DLQ và tính lũy đẳng khi phát lại cùng sự kiện; lưu log đã che PII. |
| 7 | **Dữ liệu để kiểm thử** | Thiết lập: Kiểm tra cấu hình `SmtpClient`; Thao tác: Khởi tạo gửi mail. |
| 8 | **Kết quả mong đợi** | `client.Timeout == 10000` (10 giây). |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: EmailDispatcher (IsConfigured/SendGenericNotificationAsync/SendMembershipActivatedAsync/SendContestWinnerAsync/SendChefRecipePublishedAsync). Thiết kế test case chi tiết; chưa chạy thực tế. |

### 341. NOT-EVENT-0341 — SMTP Email & Legacy Importer — Bỏ qua import êm ái khi không cấu hình `ConnectionStrings:LegacyConnection` [NOT-EVENT-0341]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 341 |
| 2 | **ID/Mã kiểm thử** | NOT-EVENT-0341 |
| 3 | **Tên kiểm thử** | SMTP Email & Legacy Importer — Bỏ qua import êm ái khi không cấu hình `ConnectionStrings:LegacyConnection` [NOT-EVENT-0341] |
| 4 | **Mô tả kiểm thử** | Kiểm tra tầng gửi thư điện tử SMTP an toàn HTML và bộ di trú dữ liệu lịch sử: Bỏ qua import êm ái khi không cấu hình `ConnectionStrings:LegacyConnection`. |
| 5 | **Môi trường kiểm thử** | Môi trường Integration QA cô lập cho NotificationEventProcessor, RabbitMqNotificationWorker, EmailDispatcher và LegacyNotificationImporter; NotificationDbContext riêng, RabbitMQ broker/channel giả lập theo dõi ExchangeDeclare/QueueDeclare/BasicAck/BasicNack(requeue) và Dead-Letter Queue `jamesthew.notification.dead.queue`; spy cho NotificationsHub, ContestLiveHub, FCM và SMTP; không kết nối dịch vụ ngoài. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và cấu hình dữ liệu nền/stub: LegacyConnection = null/rỗng. 2) Đóng gói payload sự kiện (IntegrationEventEnvelope v1 hoặc legacy JSON) và kích hoạt: Gọi `LegacyNotificationImporter.ImportAsync` lúc startup. 3) Theo dõi luồng xử lý tại `NotificationEventProcessor` / `RabbitMqNotificationWorker` (hoặc Importer/EmailDispatcher). 4) Truy vấn lại SQL (`Notifications`, `NotificationRecipients`, `ImportMarkers`) và đối chiếu spy: Kiểm tra kết quả trả về, nội dung HTML hoặc dữ liệu bảng `Notifications`/`NotificationRecipients`/`ImportMarkers`. 5) Xác nhận hành vi ACK/NACK/DLQ và tính lũy đẳng khi phát lại cùng sự kiện; lưu log đã che PII. |
| 7 | **Dữ liệu để kiểm thử** | Thiết lập: LegacyConnection = null/rỗng; Thao tác: Gọi `LegacyNotificationImporter.ImportAsync` lúc startup. |
| 8 | **Kết quả mong đợi** | Ghi log `'Legacy notification import skipped...'`, không mở kết nối SQL phụ, `LegacyImportReady` vẫn lên `true`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: LegacyNotificationImporter (ImportAsync/ReadRecipientsAsync/ReadNotificationsAsync); Program.cs. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 342. NOT-EVENT-0342 — SMTP Email & Legacy Importer — Lần chạy đầu tiên import toàn bộ lịch sử `dbo.Notifications` với khóa `EventKey = 'legacy:{NotificationId}'` và ghi ImportMarker [NOT-EVENT-0342]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 342 |
| 2 | **ID/Mã kiểm thử** | NOT-EVENT-0342 |
| 3 | **Tên kiểm thử** | SMTP Email & Legacy Importer — Lần chạy đầu tiên import toàn bộ lịch sử `dbo.Notifications` với khóa `EventKey = 'legacy:{NotificationId}'` và ghi ImportMarker [NOT-EVENT-0342] |
| 4 | **Mô tả kiểm thử** | Kiểm tra tầng gửi thư điện tử SMTP an toàn HTML và bộ di trú dữ liệu lịch sử: Lần chạy đầu tiên import toàn bộ lịch sử `dbo.Notifications` với khóa `EventKey = 'legacy:{NotificationId}'` và ghi ImportMarker. |
| 5 | **Môi trường kiểm thử** | Môi trường Integration QA cô lập cho NotificationEventProcessor, RabbitMqNotificationWorker, EmailDispatcher và LegacyNotificationImporter; NotificationDbContext riêng, RabbitMQ broker/channel giả lập theo dõi ExchangeDeclare/QueueDeclare/BasicAck/BasicNack(requeue) và Dead-Letter Queue `jamesthew.notification.dead.queue`; spy cho NotificationsHub, ContestLiveHub, FCM và SMTP; không kết nối dịch vụ ngoài. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và cấu hình dữ liệu nền/stub: Legacy DB có 5 dòng `dbo.Notifications` và 3 dòng `dbo.Users`; Notification DB rỗng. 2) Đóng gói payload sự kiện (IntegrationEventEnvelope v1 hoặc legacy JSON) và kích hoạt: Chạy `ImportAsync` lần 1. 3) Theo dõi luồng xử lý tại `NotificationEventProcessor` / `RabbitMqNotificationWorker` (hoặc Importer/EmailDispatcher). 4) Truy vấn lại SQL (`Notifications`, `NotificationRecipients`, `ImportMarkers`) và đối chiếu spy: Kiểm tra kết quả trả về, nội dung HTML hoặc dữ liệu bảng `Notifications`/`NotificationRecipients`/`ImportMarkers`. 5) Xác nhận hành vi ACK/NACK/DLQ và tính lũy đẳng khi phát lại cùng sự kiện; lưu log đã che PII. |
| 7 | **Dữ liệu để kiểm thử** | Thiết lập: Legacy DB có 5 dòng `dbo.Notifications` và 3 dòng `dbo.Users`; Notification DB rỗng; Thao tác: Chạy `ImportAsync` lần 1. |
| 8 | **Kết quả mong đợi** | Sao chép đủ 5 thông báo với `EventKey='legacy:1'..'legacy:5'`, đồng bộ 3 `NotificationRecipients`, và ghi marker `'legacy-notifications-v1'` trong cùng 1 SQL transaction. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: LegacyNotificationImporter (ImportAsync/ReadRecipientsAsync/ReadNotificationsAsync); Program.cs. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 343. NOT-EVENT-0343 — SMTP Email & Legacy Importer — Lần khởi động thứ hai đã có marker `legacy-notifications-v1` -> KHÔNG đọc/nhân đôi lịch sử thông báo cũ [NOT-EVENT-0343]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 343 |
| 2 | **ID/Mã kiểm thử** | NOT-EVENT-0343 |
| 3 | **Tên kiểm thử** | SMTP Email & Legacy Importer — Lần khởi động thứ hai đã có marker `legacy-notifications-v1` -> KHÔNG đọc/nhân đôi lịch sử thông báo cũ [NOT-EVENT-0343] |
| 4 | **Mô tả kiểm thử** | Kiểm tra tầng gửi thư điện tử SMTP an toàn HTML và bộ di trú dữ liệu lịch sử: Lần khởi động thứ hai đã có marker `legacy-notifications-v1` -> KHÔNG đọc/nhân đôi lịch sử thông báo cũ. |
| 5 | **Môi trường kiểm thử** | Môi trường Integration QA cô lập cho NotificationEventProcessor, RabbitMqNotificationWorker, EmailDispatcher và LegacyNotificationImporter; NotificationDbContext riêng, RabbitMQ broker/channel giả lập theo dõi ExchangeDeclare/QueueDeclare/BasicAck/BasicNack(requeue) và Dead-Letter Queue `jamesthew.notification.dead.queue`; spy cho NotificationsHub, ContestLiveHub, FCM và SMTP; không kết nối dịch vụ ngoài. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và cấu hình dữ liệu nền/stub: Notification DB đã có marker `'legacy-notifications-v1'` và 5 thông báo legacy. 2) Đóng gói payload sự kiện (IntegrationEventEnvelope v1 hoặc legacy JSON) và kích hoạt: Chạy `ImportAsync` lần 2. 3) Theo dõi luồng xử lý tại `NotificationEventProcessor` / `RabbitMqNotificationWorker` (hoặc Importer/EmailDispatcher). 4) Truy vấn lại SQL (`Notifications`, `NotificationRecipients`, `ImportMarkers`) và đối chiếu spy: Kiểm tra kết quả trả về, nội dung HTML hoặc dữ liệu bảng `Notifications`/`NotificationRecipients`/`ImportMarkers`. 5) Xác nhận hành vi ACK/NACK/DLQ và tính lũy đẳng khi phát lại cùng sự kiện; lưu log đã che PII. |
| 7 | **Dữ liệu để kiểm thử** | Thiết lập: Notification DB đã có marker `'legacy-notifications-v1'` và 5 thông báo legacy; Thao tác: Chạy `ImportAsync` lần 2. |
| 8 | **Kết quả mong đợi** | Bỏ qua `ReadNotificationsAsync`, tổng số dòng `Notifications` giữ nguyên 5 (0 bản sao). |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: LegacyNotificationImporter (ImportAsync/ReadRecipientsAsync/ReadNotificationsAsync); Program.cs. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 344. NOT-EVENT-0344 — SMTP Email & Legacy Importer — Lần khởi động thứ hai đã có marker NHƯNG VẪN đồng bộ cập nhật danh sách `NotificationRecipients` mới nhất [NOT-EVENT-0344]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 344 |
| 2 | **ID/Mã kiểm thử** | NOT-EVENT-0344 |
| 3 | **Tên kiểm thử** | SMTP Email & Legacy Importer — Lần khởi động thứ hai đã có marker NHƯNG VẪN đồng bộ cập nhật danh sách `NotificationRecipients` mới nhất [NOT-EVENT-0344] |
| 4 | **Mô tả kiểm thử** | Kiểm tra tầng gửi thư điện tử SMTP an toàn HTML và bộ di trú dữ liệu lịch sử: Lần khởi động thứ hai đã có marker NHƯNG VẪN đồng bộ cập nhật danh sách `NotificationRecipients` mới nhất. |
| 5 | **Môi trường kiểm thử** | Môi trường Integration QA cô lập cho NotificationEventProcessor, RabbitMqNotificationWorker, EmailDispatcher và LegacyNotificationImporter; NotificationDbContext riêng, RabbitMQ broker/channel giả lập theo dõi ExchangeDeclare/QueueDeclare/BasicAck/BasicNack(requeue) và Dead-Letter Queue `jamesthew.notification.dead.queue`; spy cho NotificationsHub, ContestLiveHub, FCM và SMTP; không kết nối dịch vụ ngoài. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và cấu hình dữ liệu nền/stub: Đã có marker; Legacy DB vừa thêm User 4 mới và đổi email User 1. 2) Đóng gói payload sự kiện (IntegrationEventEnvelope v1 hoặc legacy JSON) và kích hoạt: Chạy `ImportAsync` lần 2. 3) Theo dõi luồng xử lý tại `NotificationEventProcessor` / `RabbitMqNotificationWorker` (hoặc Importer/EmailDispatcher). 4) Truy vấn lại SQL (`Notifications`, `NotificationRecipients`, `ImportMarkers`) và đối chiếu spy: Kiểm tra kết quả trả về, nội dung HTML hoặc dữ liệu bảng `Notifications`/`NotificationRecipients`/`ImportMarkers`. 5) Xác nhận hành vi ACK/NACK/DLQ và tính lũy đẳng khi phát lại cùng sự kiện; lưu log đã che PII. |
| 7 | **Dữ liệu để kiểm thử** | Thiết lập: Đã có marker; Legacy DB vừa thêm User 4 mới và đổi email User 1; Thao tác: Chạy `ImportAsync` lần 2. |
| 8 | **Kết quả mong đợi** | User 4 được thêm vào `NotificationRecipients` và email User 1 được cập nhật, trong khi lịch sử `Notifications` không bị nhân đôi! |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: LegacyNotificationImporter (ImportAsync/ReadRecipientsAsync/ReadNotificationsAsync); Program.cs. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 345. NOT-EVENT-0345 — SMTP Email & Legacy Importer — Khử trùng theo `EventKey` ngay cả khi chưa có marker nhưng một số dòng `legacy:{id}` đã tồn tại sẵn [NOT-EVENT-0345]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 345 |
| 2 | **ID/Mã kiểm thử** | NOT-EVENT-0345 |
| 3 | **Tên kiểm thử** | SMTP Email & Legacy Importer — Khử trùng theo `EventKey` ngay cả khi chưa có marker nhưng một số dòng `legacy:{id}` đã tồn tại sẵn [NOT-EVENT-0345] |
| 4 | **Mô tả kiểm thử** | Kiểm tra tầng gửi thư điện tử SMTP an toàn HTML và bộ di trú dữ liệu lịch sử: Khử trùng theo `EventKey` ngay cả khi chưa có marker nhưng một số dòng `legacy:{id}` đã tồn tại sẵn. |
| 5 | **Môi trường kiểm thử** | Môi trường Integration QA cô lập cho NotificationEventProcessor, RabbitMqNotificationWorker, EmailDispatcher và LegacyNotificationImporter; NotificationDbContext riêng, RabbitMQ broker/channel giả lập theo dõi ExchangeDeclare/QueueDeclare/BasicAck/BasicNack(requeue) và Dead-Letter Queue `jamesthew.notification.dead.queue`; spy cho NotificationsHub, ContestLiveHub, FCM và SMTP; không kết nối dịch vụ ngoài. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và cấu hình dữ liệu nền/stub: Chưa có marker; DB đích đã có sẵn `EventKey='legacy:2'`. 2) Đóng gói payload sự kiện (IntegrationEventEnvelope v1 hoặc legacy JSON) và kích hoạt: Legacy DB có ID 1, 2, 3 -> chạy `ImportAsync`. 3) Theo dõi luồng xử lý tại `NotificationEventProcessor` / `RabbitMqNotificationWorker` (hoặc Importer/EmailDispatcher). 4) Truy vấn lại SQL (`Notifications`, `NotificationRecipients`, `ImportMarkers`) và đối chiếu spy: Kiểm tra kết quả trả về, nội dung HTML hoặc dữ liệu bảng `Notifications`/`NotificationRecipients`/`ImportMarkers`. 5) Xác nhận hành vi ACK/NACK/DLQ và tính lũy đẳng khi phát lại cùng sự kiện; lưu log đã che PII. |
| 7 | **Dữ liệu để kiểm thử** | Thiết lập: Chưa có marker; DB đích đã có sẵn `EventKey='legacy:2'`; Thao tác: Legacy DB có ID 1, 2, 3 -> chạy `ImportAsync`. |
| 8 | **Kết quả mong đợi** | Chỉ chèn thêm `legacy:1` và `legacy:3` (`missingHistory.Count == 2`), không vi phạm unique index `IX_Notifications_EventKey`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: LegacyNotificationImporter (ImportAsync/ReadRecipientsAsync/ReadNotificationsAsync); Program.cs. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 346. NOT-EVENT-0346 — SMTP Email & Legacy Importer — Đồng bộ Recipient giữ lại `SubscriptionEndUtc` mới hơn nếu DB đích đã nhận sự kiện gia hạn mới hơn DB Legacy [NOT-EVENT-0346]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 346 |
| 2 | **ID/Mã kiểm thử** | NOT-EVENT-0346 |
| 3 | **Tên kiểm thử** | SMTP Email & Legacy Importer — Đồng bộ Recipient giữ lại `SubscriptionEndUtc` mới hơn nếu DB đích đã nhận sự kiện gia hạn mới hơn DB Legacy [NOT-EVENT-0346] |
| 4 | **Mô tả kiểm thử** | Kiểm tra tầng gửi thư điện tử SMTP an toàn HTML và bộ di trú dữ liệu lịch sử: Đồng bộ Recipient giữ lại `SubscriptionEndUtc` mới hơn nếu DB đích đã nhận sự kiện gia hạn mới hơn DB Legacy. |
| 5 | **Môi trường kiểm thử** | Môi trường Integration QA cô lập cho NotificationEventProcessor, RabbitMqNotificationWorker, EmailDispatcher và LegacyNotificationImporter; NotificationDbContext riêng, RabbitMQ broker/channel giả lập theo dõi ExchangeDeclare/QueueDeclare/BasicAck/BasicNack(requeue) và Dead-Letter Queue `jamesthew.notification.dead.queue`; spy cho NotificationsHub, ContestLiveHub, FCM và SMTP; không kết nối dịch vụ ngoài. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và cấu hình dữ liệu nền/stub: DB đích có User 1 `SubscriptionEndUtc = 2027-06-01`; Legacy DB cũ hơn có `2027-01-01`. 2) Đóng gói payload sự kiện (IntegrationEventEnvelope v1 hoặc legacy JSON) và kích hoạt: Chạy `ImportAsync`. 3) Theo dõi luồng xử lý tại `NotificationEventProcessor` / `RabbitMqNotificationWorker` (hoặc Importer/EmailDispatcher). 4) Truy vấn lại SQL (`Notifications`, `NotificationRecipients`, `ImportMarkers`) và đối chiếu spy: Kiểm tra kết quả trả về, nội dung HTML hoặc dữ liệu bảng `Notifications`/`NotificationRecipients`/`ImportMarkers`. 5) Xác nhận hành vi ACK/NACK/DLQ và tính lũy đẳng khi phát lại cùng sự kiện; lưu log đã che PII. |
| 7 | **Dữ liệu để kiểm thử** | Thiết lập: DB đích có User 1 `SubscriptionEndUtc = 2027-06-01`; Legacy DB cũ hơn có `2027-01-01`; Thao tác: Chạy `ImportAsync`. |
| 8 | **Kết quả mong đợi** | Điều kiện `recipient.SubscriptionEndUtc > existing.SubscriptionEndUtc` bảo toàn mốc mới hơn `2027-06-01`, không ghi lùi hạn VIP! |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: LegacyNotificationImporter (ImportAsync/ReadRecipientsAsync/ReadNotificationsAsync); Program.cs. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 347. NOT-EVENT-0347 — SMTP Email & Legacy Importer — Đồng bộ Recipient nâng cấp `SubscriptionEndUtc` nếu DB Legacy/Billing có ngày hết hạn xa hơn DB đích [NOT-EVENT-0347]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 347 |
| 2 | **ID/Mã kiểm thử** | NOT-EVENT-0347 |
| 3 | **Tên kiểm thử** | SMTP Email & Legacy Importer — Đồng bộ Recipient nâng cấp `SubscriptionEndUtc` nếu DB Legacy/Billing có ngày hết hạn xa hơn DB đích [NOT-EVENT-0347] |
| 4 | **Mô tả kiểm thử** | Kiểm tra tầng gửi thư điện tử SMTP an toàn HTML và bộ di trú dữ liệu lịch sử: Đồng bộ Recipient nâng cấp `SubscriptionEndUtc` nếu DB Legacy/Billing có ngày hết hạn xa hơn DB đích. |
| 5 | **Môi trường kiểm thử** | Môi trường Integration QA cô lập cho NotificationEventProcessor, RabbitMqNotificationWorker, EmailDispatcher và LegacyNotificationImporter; NotificationDbContext riêng, RabbitMQ broker/channel giả lập theo dõi ExchangeDeclare/QueueDeclare/BasicAck/BasicNack(requeue) và Dead-Letter Queue `jamesthew.notification.dead.queue`; spy cho NotificationsHub, ContestLiveHub, FCM và SMTP; không kết nối dịch vụ ngoài. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và cấu hình dữ liệu nền/stub: DB đích có User 1 `2027-01-01`; Legacy/Billing có `2027-03-01`. 2) Đóng gói payload sự kiện (IntegrationEventEnvelope v1 hoặc legacy JSON) và kích hoạt: Chạy `ImportAsync`. 3) Theo dõi luồng xử lý tại `NotificationEventProcessor` / `RabbitMqNotificationWorker` (hoặc Importer/EmailDispatcher). 4) Truy vấn lại SQL (`Notifications`, `NotificationRecipients`, `ImportMarkers`) và đối chiếu spy: Kiểm tra kết quả trả về, nội dung HTML hoặc dữ liệu bảng `Notifications`/`NotificationRecipients`/`ImportMarkers`. 5) Xác nhận hành vi ACK/NACK/DLQ và tính lũy đẳng khi phát lại cùng sự kiện; lưu log đã che PII. |
| 7 | **Dữ liệu để kiểm thử** | Thiết lập: DB đích có User 1 `2027-01-01`; Legacy/Billing có `2027-03-01`; Thao tác: Chạy `ImportAsync`. |
| 8 | **Kết quả mong đợi** | `SubscriptionEndUtc` được cập nhật lên `2027-03-01` và tính lại `IsActive` chính xác. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: LegacyNotificationImporter (ImportAsync/ReadRecipientsAsync/ReadNotificationsAsync); Program.cs. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 348. NOT-EVENT-0348 — SMTP Email & Legacy Importer — Đồng bộ Recipient bảo toàn `PlanType` hiện có khi bản ghi Legacy trả `PlanType = NULL` [NOT-EVENT-0348]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 348 |
| 2 | **ID/Mã kiểm thử** | NOT-EVENT-0348 |
| 3 | **Tên kiểm thử** | SMTP Email & Legacy Importer — Đồng bộ Recipient bảo toàn `PlanType` hiện có khi bản ghi Legacy trả `PlanType = NULL` [NOT-EVENT-0348] |
| 4 | **Mô tả kiểm thử** | Kiểm tra tầng gửi thư điện tử SMTP an toàn HTML và bộ di trú dữ liệu lịch sử: Đồng bộ Recipient bảo toàn `PlanType` hiện có khi bản ghi Legacy trả `PlanType = NULL`. |
| 5 | **Môi trường kiểm thử** | Môi trường Integration QA cô lập cho NotificationEventProcessor, RabbitMqNotificationWorker, EmailDispatcher và LegacyNotificationImporter; NotificationDbContext riêng, RabbitMQ broker/channel giả lập theo dõi ExchangeDeclare/QueueDeclare/BasicAck/BasicNack(requeue) và Dead-Letter Queue `jamesthew.notification.dead.queue`; spy cho NotificationsHub, ContestLiveHub, FCM và SMTP; không kết nối dịch vụ ngoài. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và cấu hình dữ liệu nền/stub: DB đích có User 1 `PlanType='YEARLY'`; Legacy trả `PlanType=null`. 2) Đóng gói payload sự kiện (IntegrationEventEnvelope v1 hoặc legacy JSON) và kích hoạt: Chạy `ImportAsync`. 3) Theo dõi luồng xử lý tại `NotificationEventProcessor` / `RabbitMqNotificationWorker` (hoặc Importer/EmailDispatcher). 4) Truy vấn lại SQL (`Notifications`, `NotificationRecipients`, `ImportMarkers`) và đối chiếu spy: Kiểm tra kết quả trả về, nội dung HTML hoặc dữ liệu bảng `Notifications`/`NotificationRecipients`/`ImportMarkers`. 5) Xác nhận hành vi ACK/NACK/DLQ và tính lũy đẳng khi phát lại cùng sự kiện; lưu log đã che PII. |
| 7 | **Dữ liệu để kiểm thử** | Thiết lập: DB đích có User 1 `PlanType='YEARLY'`; Legacy trả `PlanType=null`; Thao tác: Chạy `ImportAsync`. |
| 8 | **Kết quả mong đợi** | `recipient.PlanType ?? existing.PlanType` giữ nguyên `'YEARLY'`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: LegacyNotificationImporter (ImportAsync/ReadRecipientsAsync/ReadNotificationsAsync); Program.cs. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 349. NOT-EVENT-0349 — SMTP Email & Legacy Importer — Ưu tiên đọc gói cước từ `JamesThewBillingDb.dbo.Subscriptions` (COALESCE) khi database Billing tồn tại cùng cụm SQL [NOT-EVENT-0349]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 349 |
| 2 | **ID/Mã kiểm thử** | NOT-EVENT-0349 |
| 3 | **Tên kiểm thử** | SMTP Email & Legacy Importer — Ưu tiên đọc gói cước từ `JamesThewBillingDb.dbo.Subscriptions` (COALESCE) khi database Billing tồn tại cùng cụm SQL [NOT-EVENT-0349] |
| 4 | **Mô tả kiểm thử** | Kiểm tra tầng gửi thư điện tử SMTP an toàn HTML và bộ di trú dữ liệu lịch sử: Ưu tiên đọc gói cước từ `JamesThewBillingDb.dbo.Subscriptions` (COALESCE) khi database Billing tồn tại cùng cụm SQL. |
| 5 | **Môi trường kiểm thử** | Môi trường Integration QA cô lập cho NotificationEventProcessor, RabbitMqNotificationWorker, EmailDispatcher và LegacyNotificationImporter; NotificationDbContext riêng, RabbitMQ broker/channel giả lập theo dõi ExchangeDeclare/QueueDeclare/BasicAck/BasicNack(requeue) và Dead-Letter Queue `jamesthew.notification.dead.queue`; spy cho NotificationsHub, ContestLiveHub, FCM và SMTP; không kết nối dịch vụ ngoài. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và cấu hình dữ liệu nền/stub: Có bảng `JamesThewBillingDb.dbo.Subscriptions` chứa gói mới hơn cột cũ trong `dbo.Users`. 2) Đóng gói payload sự kiện (IntegrationEventEnvelope v1 hoặc legacy JSON) và kích hoạt: Chạy `ReadRecipientsAsync`. 3) Theo dõi luồng xử lý tại `NotificationEventProcessor` / `RabbitMqNotificationWorker` (hoặc Importer/EmailDispatcher). 4) Truy vấn lại SQL (`Notifications`, `NotificationRecipients`, `ImportMarkers`) và đối chiếu spy: Kiểm tra kết quả trả về, nội dung HTML hoặc dữ liệu bảng `Notifications`/`NotificationRecipients`/`ImportMarkers`. 5) Xác nhận hành vi ACK/NACK/DLQ và tính lũy đẳng khi phát lại cùng sự kiện; lưu log đã che PII. |
| 7 | **Dữ liệu để kiểm thử** | Thiết lập: Có bảng `JamesThewBillingDb.dbo.Subscriptions` chứa gói mới hơn cột cũ trong `dbo.Users`; Thao tác: Chạy `ReadRecipientsAsync`. |
| 8 | **Kết quả mong đợi** | Truy vấn `OUTER APPLY (SELECT TOP 1 ... ORDER BY EndDateUtc DESC)` lấy đúng `PlanType` và `EndDateUtc` mới nhất từ Billing DB. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: LegacyNotificationImporter (ImportAsync/ReadRecipientsAsync/ReadNotificationsAsync); Program.cs. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 350. NOT-EVENT-0350 — SMTP Email & Legacy Importer — Fallback sang bảng `dbo.Users` (`SubscriptionPlan`, `SubscriptionEnd`) khi không có `JamesThewBillingDb` [NOT-EVENT-0350]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 350 |
| 2 | **ID/Mã kiểm thử** | NOT-EVENT-0350 |
| 3 | **Tên kiểm thử** | SMTP Email & Legacy Importer — Fallback sang bảng `dbo.Users` (`SubscriptionPlan`, `SubscriptionEnd`) khi không có `JamesThewBillingDb` [NOT-EVENT-0350] |
| 4 | **Mô tả kiểm thử** | Kiểm tra tầng gửi thư điện tử SMTP an toàn HTML và bộ di trú dữ liệu lịch sử: Fallback sang bảng `dbo.Users` (`SubscriptionPlan`, `SubscriptionEnd`) khi không có `JamesThewBillingDb`. |
| 5 | **Môi trường kiểm thử** | Môi trường Integration QA cô lập cho NotificationEventProcessor, RabbitMqNotificationWorker, EmailDispatcher và LegacyNotificationImporter; NotificationDbContext riêng, RabbitMQ broker/channel giả lập theo dõi ExchangeDeclare/QueueDeclare/BasicAck/BasicNack(requeue) và Dead-Letter Queue `jamesthew.notification.dead.queue`; spy cho NotificationsHub, ContestLiveHub, FCM và SMTP; không kết nối dịch vụ ngoài. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và cấu hình dữ liệu nền/stub: Môi trường SQL không có DB `JamesThewBillingDb`. 2) Đóng gói payload sự kiện (IntegrationEventEnvelope v1 hoặc legacy JSON) và kích hoạt: Chạy `ReadRecipientsAsync`. 3) Theo dõi luồng xử lý tại `NotificationEventProcessor` / `RabbitMqNotificationWorker` (hoặc Importer/EmailDispatcher). 4) Truy vấn lại SQL (`Notifications`, `NotificationRecipients`, `ImportMarkers`) và đối chiếu spy: Kiểm tra kết quả trả về, nội dung HTML hoặc dữ liệu bảng `Notifications`/`NotificationRecipients`/`ImportMarkers`. 5) Xác nhận hành vi ACK/NACK/DLQ và tính lũy đẳng khi phát lại cùng sự kiện; lưu log đã che PII. |
| 7 | **Dữ liệu để kiểm thử** | Thiết lập: Môi trường SQL không có DB `JamesThewBillingDb`; Thao tác: Chạy `ReadRecipientsAsync`. |
| 8 | **Kết quả mong đợi** | Nhánh `ELSE` đọc trực tiếp từ `dbo.Users` thành công không lỗi SQL. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: LegacyNotificationImporter (ImportAsync/ReadRecipientsAsync/ReadNotificationsAsync); Program.cs. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 351. NOT-EVENT-0351 — SMTP Email & Legacy Importer — Chuẩn hóa `Role` từ Legacy: `NULL` mặc định thành `'MEMBER'`, chuỗi thường/khoảng trắng `' admin '` thành `'ADMIN'` [NOT-EVENT-0351]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 351 |
| 2 | **ID/Mã kiểm thử** | NOT-EVENT-0351 |
| 3 | **Tên kiểm thử** | SMTP Email & Legacy Importer — Chuẩn hóa `Role` từ Legacy: `NULL` mặc định thành `'MEMBER'`, chuỗi thường/khoảng trắng `' admin '` thành `'ADMIN'` [NOT-EVENT-0351] |
| 4 | **Mô tả kiểm thử** | Kiểm tra tầng gửi thư điện tử SMTP an toàn HTML và bộ di trú dữ liệu lịch sử: Chuẩn hóa `Role` từ Legacy: `NULL` mặc định thành `'MEMBER'`, chuỗi thường/khoảng trắng `' admin '` thành `'ADMIN'`. |
| 5 | **Môi trường kiểm thử** | Môi trường Integration QA cô lập cho NotificationEventProcessor, RabbitMqNotificationWorker, EmailDispatcher và LegacyNotificationImporter; NotificationDbContext riêng, RabbitMQ broker/channel giả lập theo dõi ExchangeDeclare/QueueDeclare/BasicAck/BasicNack(requeue) và Dead-Letter Queue `jamesthew.notification.dead.queue`; spy cho NotificationsHub, ContestLiveHub, FCM và SMTP; không kết nối dịch vụ ngoài. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và cấu hình dữ liệu nền/stub: Legacy `dbo.Users` có dòng `Role=NULL` và dòng `Role=' admin '`. 2) Đóng gói payload sự kiện (IntegrationEventEnvelope v1 hoặc legacy JSON) và kích hoạt: Chạy `ImportAsync`. 3) Theo dõi luồng xử lý tại `NotificationEventProcessor` / `RabbitMqNotificationWorker` (hoặc Importer/EmailDispatcher). 4) Truy vấn lại SQL (`Notifications`, `NotificationRecipients`, `ImportMarkers`) và đối chiếu spy: Kiểm tra kết quả trả về, nội dung HTML hoặc dữ liệu bảng `Notifications`/`NotificationRecipients`/`ImportMarkers`. 5) Xác nhận hành vi ACK/NACK/DLQ và tính lũy đẳng khi phát lại cùng sự kiện; lưu log đã che PII. |
| 7 | **Dữ liệu để kiểm thử** | Thiết lập: Legacy `dbo.Users` có dòng `Role=NULL` và dòng `Role=' admin '`; Thao tác: Chạy `ImportAsync`. |
| 8 | **Kết quả mong đợi** | Lưu `Role='MEMBER'` và `Role='ADMIN'` sạch sẽ. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: LegacyNotificationImporter (ImportAsync/ReadRecipientsAsync/ReadNotificationsAsync); Program.cs. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 352. NOT-EVENT-0352 — SMTP Email & Legacy Importer — Tính cờ `IsActive` khi import: chỉ `Role == 'MEMBER'` và `SubscriptionEndUtc > UtcNow` mới mang `IsActive = true` [NOT-EVENT-0352]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 352 |
| 2 | **ID/Mã kiểm thử** | NOT-EVENT-0352 |
| 3 | **Tên kiểm thử** | SMTP Email & Legacy Importer — Tính cờ `IsActive` khi import: chỉ `Role == 'MEMBER'` và `SubscriptionEndUtc > UtcNow` mới mang `IsActive = true` [NOT-EVENT-0352] |
| 4 | **Mô tả kiểm thử** | Kiểm tra tầng gửi thư điện tử SMTP an toàn HTML và bộ di trú dữ liệu lịch sử: Tính cờ `IsActive` khi import: chỉ `Role == 'MEMBER'` và `SubscriptionEndUtc > UtcNow` mới mang `IsActive = true`. |
| 5 | **Môi trường kiểm thử** | Môi trường Integration QA cô lập cho NotificationEventProcessor, RabbitMqNotificationWorker, EmailDispatcher và LegacyNotificationImporter; NotificationDbContext riêng, RabbitMQ broker/channel giả lập theo dõi ExchangeDeclare/QueueDeclare/BasicAck/BasicNack(requeue) và Dead-Letter Queue `jamesthew.notification.dead.queue`; spy cho NotificationsHub, ContestLiveHub, FCM và SMTP; không kết nối dịch vụ ngoài. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và cấu hình dữ liệu nền/stub: Legacy có: User 1 (MEMBER, +10d), User 2 (MEMBER, -1d), User 3 (ADMIN, null), User 4 (MEMBER, null). 2) Đóng gói payload sự kiện (IntegrationEventEnvelope v1 hoặc legacy JSON) và kích hoạt: Chạy `ImportAsync`. 3) Theo dõi luồng xử lý tại `NotificationEventProcessor` / `RabbitMqNotificationWorker` (hoặc Importer/EmailDispatcher). 4) Truy vấn lại SQL (`Notifications`, `NotificationRecipients`, `ImportMarkers`) và đối chiếu spy: Kiểm tra kết quả trả về, nội dung HTML hoặc dữ liệu bảng `Notifications`/`NotificationRecipients`/`ImportMarkers`. 5) Xác nhận hành vi ACK/NACK/DLQ và tính lũy đẳng khi phát lại cùng sự kiện; lưu log đã che PII. |
| 7 | **Dữ liệu để kiểm thử** | Thiết lập: Legacy có: User 1 (MEMBER, +10d), User 2 (MEMBER, -1d), User 3 (ADMIN, null), User 4 (MEMBER, null); Thao tác: Chạy `ImportAsync`. |
| 8 | **Kết quả mong đợi** | Chỉ User 1 có `IsActive=true`; User 2, 3, 4 có `IsActive=false`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: LegacyNotificationImporter (ImportAsync/ReadRecipientsAsync/ReadNotificationsAsync); Program.cs. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 353. NOT-EVENT-0353 — SMTP Email & Legacy Importer — Bảo toàn trạng thái `IsRead` (true/false), `TargetUrl` (kể cả NULL) và `CreatedAt` gốc của thông báo legacy [NOT-EVENT-0353]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 353 |
| 2 | **ID/Mã kiểm thử** | NOT-EVENT-0353 |
| 3 | **Tên kiểm thử** | SMTP Email & Legacy Importer — Bảo toàn trạng thái `IsRead` (true/false), `TargetUrl` (kể cả NULL) và `CreatedAt` gốc của thông báo legacy [NOT-EVENT-0353] |
| 4 | **Mô tả kiểm thử** | Kiểm tra tầng gửi thư điện tử SMTP an toàn HTML và bộ di trú dữ liệu lịch sử: Bảo toàn trạng thái `IsRead` (true/false), `TargetUrl` (kể cả NULL) và `CreatedAt` gốc của thông báo legacy. |
| 5 | **Môi trường kiểm thử** | Môi trường Integration QA cô lập cho NotificationEventProcessor, RabbitMqNotificationWorker, EmailDispatcher và LegacyNotificationImporter; NotificationDbContext riêng, RabbitMQ broker/channel giả lập theo dõi ExchangeDeclare/QueueDeclare/BasicAck/BasicNack(requeue) và Dead-Letter Queue `jamesthew.notification.dead.queue`; spy cho NotificationsHub, ContestLiveHub, FCM và SMTP; không kết nối dịch vụ ngoài. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và cấu hình dữ liệu nền/stub: Legacy có dòng `IsRead=1, TargetUrl=NULL` và dòng `IsRead=0, TargetUrl='/recipes/5'`. 2) Đóng gói payload sự kiện (IntegrationEventEnvelope v1 hoặc legacy JSON) và kích hoạt: Chạy `ImportAsync`. 3) Theo dõi luồng xử lý tại `NotificationEventProcessor` / `RabbitMqNotificationWorker` (hoặc Importer/EmailDispatcher). 4) Truy vấn lại SQL (`Notifications`, `NotificationRecipients`, `ImportMarkers`) và đối chiếu spy: Kiểm tra kết quả trả về, nội dung HTML hoặc dữ liệu bảng `Notifications`/`NotificationRecipients`/`ImportMarkers`. 5) Xác nhận hành vi ACK/NACK/DLQ và tính lũy đẳng khi phát lại cùng sự kiện; lưu log đã che PII. |
| 7 | **Dữ liệu để kiểm thử** | Thiết lập: Legacy có dòng `IsRead=1, TargetUrl=NULL` và dòng `IsRead=0, TargetUrl='/recipes/5'`; Thao tác: Chạy `ImportAsync`. |
| 8 | **Kết quả mong đợi** | Dữ liệu đích giữ nguyên 100% `IsRead`, `TargetUrl` và mốc `CreatedAt` lịch sử. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: LegacyNotificationImporter (ImportAsync/ReadRecipientsAsync/ReadNotificationsAsync); Program.cs. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 354. NOT-EVENT-0354 — SMTP Email & Legacy Importer — Legacy DB rỗng (0 Users, 0 Notifications) -> vẫn ghi marker `legacy-notifications-v1` thành công [NOT-EVENT-0354]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 354 |
| 2 | **ID/Mã kiểm thử** | NOT-EVENT-0354 |
| 3 | **Tên kiểm thử** | SMTP Email & Legacy Importer — Legacy DB rỗng (0 Users, 0 Notifications) -> vẫn ghi marker `legacy-notifications-v1` thành công [NOT-EVENT-0354] |
| 4 | **Mô tả kiểm thử** | Kiểm tra tầng gửi thư điện tử SMTP an toàn HTML và bộ di trú dữ liệu lịch sử: Legacy DB rỗng (0 Users, 0 Notifications) -> vẫn ghi marker `legacy-notifications-v1` thành công. |
| 5 | **Môi trường kiểm thử** | Môi trường Integration QA cô lập cho NotificationEventProcessor, RabbitMqNotificationWorker, EmailDispatcher và LegacyNotificationImporter; NotificationDbContext riêng, RabbitMQ broker/channel giả lập theo dõi ExchangeDeclare/QueueDeclare/BasicAck/BasicNack(requeue) và Dead-Letter Queue `jamesthew.notification.dead.queue`; spy cho NotificationsHub, ContestLiveHub, FCM và SMTP; không kết nối dịch vụ ngoài. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và cấu hình dữ liệu nền/stub: Legacy DB có bảng nhưng 0 dòng. 2) Đóng gói payload sự kiện (IntegrationEventEnvelope v1 hoặc legacy JSON) và kích hoạt: Chạy `ImportAsync`. 3) Theo dõi luồng xử lý tại `NotificationEventProcessor` / `RabbitMqNotificationWorker` (hoặc Importer/EmailDispatcher). 4) Truy vấn lại SQL (`Notifications`, `NotificationRecipients`, `ImportMarkers`) và đối chiếu spy: Kiểm tra kết quả trả về, nội dung HTML hoặc dữ liệu bảng `Notifications`/`NotificationRecipients`/`ImportMarkers`. 5) Xác nhận hành vi ACK/NACK/DLQ và tính lũy đẳng khi phát lại cùng sự kiện; lưu log đã che PII. |
| 7 | **Dữ liệu để kiểm thử** | Thiết lập: Legacy DB có bảng nhưng 0 dòng; Thao tác: Chạy `ImportAsync`. |
| 8 | **Kết quả mong đợi** | Commit transaction sạch, tạo 1 dòng `NotificationImportMarkers`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: LegacyNotificationImporter (ImportAsync/ReadRecipientsAsync/ReadNotificationsAsync); Program.cs. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 355. NOT-EVENT-0355 — SMTP Email & Legacy Importer — Rollback toàn bộ transaction nếu xảy ra lỗi SQL trước khi commit trong `ImportAsync` [NOT-EVENT-0355]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 355 |
| 2 | **ID/Mã kiểm thử** | NOT-EVENT-0355 |
| 3 | **Tên kiểm thử** | SMTP Email & Legacy Importer — Rollback toàn bộ transaction nếu xảy ra lỗi SQL trước khi commit trong `ImportAsync` [NOT-EVENT-0355] |
| 4 | **Mô tả kiểm thử** | Kiểm tra tầng gửi thư điện tử SMTP an toàn HTML và bộ di trú dữ liệu lịch sử: Rollback toàn bộ transaction nếu xảy ra lỗi SQL trước khi commit trong `ImportAsync`. |
| 5 | **Môi trường kiểm thử** | Môi trường Integration QA cô lập cho NotificationEventProcessor, RabbitMqNotificationWorker, EmailDispatcher và LegacyNotificationImporter; NotificationDbContext riêng, RabbitMQ broker/channel giả lập theo dõi ExchangeDeclare/QueueDeclare/BasicAck/BasicNack(requeue) và Dead-Letter Queue `jamesthew.notification.dead.queue`; spy cho NotificationsHub, ContestLiveHub, FCM và SMTP; không kết nối dịch vụ ngoài. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và cấu hình dữ liệu nền/stub: Giả lập lỗi `SaveChangesAsync` giữa quá trình import. 2) Đóng gói payload sự kiện (IntegrationEventEnvelope v1 hoặc legacy JSON) và kích hoạt: Chạy `ImportAsync` và bắt ngoại lệ. 3) Theo dõi luồng xử lý tại `NotificationEventProcessor` / `RabbitMqNotificationWorker` (hoặc Importer/EmailDispatcher). 4) Truy vấn lại SQL (`Notifications`, `NotificationRecipients`, `ImportMarkers`) và đối chiếu spy: Kiểm tra kết quả trả về, nội dung HTML hoặc dữ liệu bảng `Notifications`/`NotificationRecipients`/`ImportMarkers`. 5) Xác nhận hành vi ACK/NACK/DLQ và tính lũy đẳng khi phát lại cùng sự kiện; lưu log đã che PII. |
| 7 | **Dữ liệu để kiểm thử** | Thiết lập: Giả lập lỗi `SaveChangesAsync` giữa quá trình import; Thao tác: Chạy `ImportAsync` và bắt ngoại lệ. |
| 8 | **Kết quả mong đợi** | Transaction rollback: không có dòng `Notifications` mồ côi và chưa ghi `ImportMarker`, cho phép lần khởi động sau chạy lại an toàn. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: LegacyNotificationImporter (ImportAsync/ReadRecipientsAsync/ReadNotificationsAsync); Program.cs. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 356. NOT-EVENT-0356 — SMTP Email & Legacy Importer — Tự động nâng cấp schema idempotent (`Role`, `PlanType`, `SubscriptionEndUtc`) trên bảng `NotificationRecipients` cũ [NOT-EVENT-0356]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 356 |
| 2 | **ID/Mã kiểm thử** | NOT-EVENT-0356 |
| 3 | **Tên kiểm thử** | SMTP Email & Legacy Importer — Tự động nâng cấp schema idempotent (`Role`, `PlanType`, `SubscriptionEndUtc`) trên bảng `NotificationRecipients` cũ [NOT-EVENT-0356] |
| 4 | **Mô tả kiểm thử** | Kiểm tra tầng gửi thư điện tử SMTP an toàn HTML và bộ di trú dữ liệu lịch sử: Tự động nâng cấp schema idempotent (`Role`, `PlanType`, `SubscriptionEndUtc`) trên bảng `NotificationRecipients` cũ. |
| 5 | **Môi trường kiểm thử** | Môi trường Integration QA cô lập cho NotificationEventProcessor, RabbitMqNotificationWorker, EmailDispatcher và LegacyNotificationImporter; NotificationDbContext riêng, RabbitMQ broker/channel giả lập theo dõi ExchangeDeclare/QueueDeclare/BasicAck/BasicNack(requeue) và Dead-Letter Queue `jamesthew.notification.dead.queue`; spy cho NotificationsHub, ContestLiveHub, FCM và SMTP; không kết nối dịch vụ ngoài. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và cấu hình dữ liệu nền/stub: Bảng SQL `NotificationRecipients` phiên bản cũ chưa có cột `PlanType` và `SubscriptionEndUtc`. 2) Đóng gói payload sự kiện (IntegrationEventEnvelope v1 hoặc legacy JSON) và kích hoạt: Chạy `ImportAsync` trên relational SQL. 3) Theo dõi luồng xử lý tại `NotificationEventProcessor` / `RabbitMqNotificationWorker` (hoặc Importer/EmailDispatcher). 4) Truy vấn lại SQL (`Notifications`, `NotificationRecipients`, `ImportMarkers`) và đối chiếu spy: Kiểm tra kết quả trả về, nội dung HTML hoặc dữ liệu bảng `Notifications`/`NotificationRecipients`/`ImportMarkers`. 5) Xác nhận hành vi ACK/NACK/DLQ và tính lũy đẳng khi phát lại cùng sự kiện; lưu log đã che PII. |
| 7 | **Dữ liệu để kiểm thử** | Thiết lập: Bảng SQL `NotificationRecipients` phiên bản cũ chưa có cột `PlanType` và `SubscriptionEndUtc`; Thao tác: Chạy `ImportAsync` trên relational SQL. |
| 8 | **Kết quả mong đợi** | Câu lệnh `IF NOT EXISTS ... ALTER TABLE` thêm cột thành công trước khi đồng bộ dữ liệu. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: LegacyNotificationImporter (ImportAsync/ReadRecipientsAsync/ReadNotificationsAsync); Program.cs. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 357. NOT-EVENT-0357 — SMTP Email & Legacy Importer — Chạy DDL nâng cấp schema lặp lại trên bảng đã đủ cột không gây lỗi trùng cột [NOT-EVENT-0357]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 357 |
| 2 | **ID/Mã kiểm thử** | NOT-EVENT-0357 |
| 3 | **Tên kiểm thử** | SMTP Email & Legacy Importer — Chạy DDL nâng cấp schema lặp lại trên bảng đã đủ cột không gây lỗi trùng cột [NOT-EVENT-0357] |
| 4 | **Mô tả kiểm thử** | Kiểm tra tầng gửi thư điện tử SMTP an toàn HTML và bộ di trú dữ liệu lịch sử: Chạy DDL nâng cấp schema lặp lại trên bảng đã đủ cột không gây lỗi trùng cột. |
| 5 | **Môi trường kiểm thử** | Môi trường Integration QA cô lập cho NotificationEventProcessor, RabbitMqNotificationWorker, EmailDispatcher và LegacyNotificationImporter; NotificationDbContext riêng, RabbitMQ broker/channel giả lập theo dõi ExchangeDeclare/QueueDeclare/BasicAck/BasicNack(requeue) và Dead-Letter Queue `jamesthew.notification.dead.queue`; spy cho NotificationsHub, ContestLiveHub, FCM và SMTP; không kết nối dịch vụ ngoài. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và cấu hình dữ liệu nền/stub: Bảng `NotificationRecipients` đã có đủ mọi cột. 2) Đóng gói payload sự kiện (IntegrationEventEnvelope v1 hoặc legacy JSON) và kích hoạt: Chạy `ImportAsync` nhiều lần. 3) Theo dõi luồng xử lý tại `NotificationEventProcessor` / `RabbitMqNotificationWorker` (hoặc Importer/EmailDispatcher). 4) Truy vấn lại SQL (`Notifications`, `NotificationRecipients`, `ImportMarkers`) và đối chiếu spy: Kiểm tra kết quả trả về, nội dung HTML hoặc dữ liệu bảng `Notifications`/`NotificationRecipients`/`ImportMarkers`. 5) Xác nhận hành vi ACK/NACK/DLQ và tính lũy đẳng khi phát lại cùng sự kiện; lưu log đã che PII. |
| 7 | **Dữ liệu để kiểm thử** | Thiết lập: Bảng `NotificationRecipients` đã có đủ mọi cột; Thao tác: Chạy `ImportAsync` nhiều lần. |
| 8 | **Kết quả mong đợi** | Kiểm tra `IF NOT EXISTS` bỏ qua an toàn, không lỗi SQL. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: LegacyNotificationImporter (ImportAsync/ReadRecipientsAsync/ReadNotificationsAsync); Program.cs. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 358. NOT-EVENT-0358 — SMTP Email & Legacy Importer — Bỏ qua nâng cấp raw SQL DDL khi chạy trên EF Core InMemory provider (`IsRelational() == false`) [NOT-EVENT-0358]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 358 |
| 2 | **ID/Mã kiểm thử** | NOT-EVENT-0358 |
| 3 | **Tên kiểm thử** | SMTP Email & Legacy Importer — Bỏ qua nâng cấp raw SQL DDL khi chạy trên EF Core InMemory provider (`IsRelational() == false`) [NOT-EVENT-0358] |
| 4 | **Mô tả kiểm thử** | Kiểm tra tầng gửi thư điện tử SMTP an toàn HTML và bộ di trú dữ liệu lịch sử: Bỏ qua nâng cấp raw SQL DDL khi chạy trên EF Core InMemory provider (`IsRelational() == false`). |
| 5 | **Môi trường kiểm thử** | Môi trường Integration QA cô lập cho NotificationEventProcessor, RabbitMqNotificationWorker, EmailDispatcher và LegacyNotificationImporter; NotificationDbContext riêng, RabbitMQ broker/channel giả lập theo dõi ExchangeDeclare/QueueDeclare/BasicAck/BasicNack(requeue) và Dead-Letter Queue `jamesthew.notification.dead.queue`; spy cho NotificationsHub, ContestLiveHub, FCM và SMTP; không kết nối dịch vụ ngoài. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và cấu hình dữ liệu nền/stub: Chạy unit test với `UseInMemoryDatabase`. 2) Đóng gói payload sự kiện (IntegrationEventEnvelope v1 hoặc legacy JSON) và kích hoạt: Gọi `ImportAsync` với `LegacyConnection=''`. 3) Theo dõi luồng xử lý tại `NotificationEventProcessor` / `RabbitMqNotificationWorker` (hoặc Importer/EmailDispatcher). 4) Truy vấn lại SQL (`Notifications`, `NotificationRecipients`, `ImportMarkers`) và đối chiếu spy: Kiểm tra kết quả trả về, nội dung HTML hoặc dữ liệu bảng `Notifications`/`NotificationRecipients`/`ImportMarkers`. 5) Xác nhận hành vi ACK/NACK/DLQ và tính lũy đẳng khi phát lại cùng sự kiện; lưu log đã che PII. |
| 7 | **Dữ liệu để kiểm thử** | Thiết lập: Chạy unit test với `UseInMemoryDatabase`; Thao tác: Gọi `ImportAsync` với `LegacyConnection=''`. |
| 8 | **Kết quả mong đợi** | `if (notificationDb.Database.IsRelational())` tránh gọi `ExecuteSqlRawAsync` trên InMemory DB. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: LegacyNotificationImporter (ImportAsync/ReadRecipientsAsync/ReadNotificationsAsync); Program.cs. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 359. NOT-EVENT-0359 — SMTP Email & Legacy Importer — Chuẩn hóa `SubscriptionEndUtc` đọc từ SQL `SqlDataReader` sang `DateTimeKind.Utc` [NOT-EVENT-0359]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 359 |
| 2 | **ID/Mã kiểm thử** | NOT-EVENT-0359 |
| 3 | **Tên kiểm thử** | SMTP Email & Legacy Importer — Chuẩn hóa `SubscriptionEndUtc` đọc từ SQL `SqlDataReader` sang `DateTimeKind.Utc` [NOT-EVENT-0359] |
| 4 | **Mô tả kiểm thử** | Kiểm tra tầng gửi thư điện tử SMTP an toàn HTML và bộ di trú dữ liệu lịch sử: Chuẩn hóa `SubscriptionEndUtc` đọc từ SQL `SqlDataReader` sang `DateTimeKind.Utc`. |
| 5 | **Môi trường kiểm thử** | Môi trường Integration QA cô lập cho NotificationEventProcessor, RabbitMqNotificationWorker, EmailDispatcher và LegacyNotificationImporter; NotificationDbContext riêng, RabbitMQ broker/channel giả lập theo dõi ExchangeDeclare/QueueDeclare/BasicAck/BasicNack(requeue) và Dead-Letter Queue `jamesthew.notification.dead.queue`; spy cho NotificationsHub, ContestLiveHub, FCM và SMTP; không kết nối dịch vụ ngoài. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và cấu hình dữ liệu nền/stub: Legacy lưu cột `DATETIME2` không kèm múi giờ. 2) Đóng gói payload sự kiện (IntegrationEventEnvelope v1 hoặc legacy JSON) và kích hoạt: Chạy `ReadRecipientsAsync`. 3) Theo dõi luồng xử lý tại `NotificationEventProcessor` / `RabbitMqNotificationWorker` (hoặc Importer/EmailDispatcher). 4) Truy vấn lại SQL (`Notifications`, `NotificationRecipients`, `ImportMarkers`) và đối chiếu spy: Kiểm tra kết quả trả về, nội dung HTML hoặc dữ liệu bảng `Notifications`/`NotificationRecipients`/`ImportMarkers`. 5) Xác nhận hành vi ACK/NACK/DLQ và tính lũy đẳng khi phát lại cùng sự kiện; lưu log đã che PII. |
| 7 | **Dữ liệu để kiểm thử** | Thiết lập: Legacy lưu cột `DATETIME2` không kèm múi giờ; Thao tác: Chạy `ReadRecipientsAsync`. |
| 8 | **Kết quả mong đợi** | `DateTime.SpecifyKind(..., DateTimeKind.Utc)` gắn nhãn UTC chính xác. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: LegacyNotificationImporter (ImportAsync/ReadRecipientsAsync/ReadNotificationsAsync); Program.cs. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 360. NOT-EVENT-0360 — SMTP Email & Legacy Importer — Sau khi `ImportAsync` hoàn tất trong `Program.cs`, cờ `workerStatus.LegacyImportReady` được bật lên `true` [NOT-EVENT-0360]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 360 |
| 2 | **ID/Mã kiểm thử** | NOT-EVENT-0360 |
| 3 | **Tên kiểm thử** | SMTP Email & Legacy Importer — Sau khi `ImportAsync` hoàn tất trong `Program.cs`, cờ `workerStatus.LegacyImportReady` được bật lên `true` [NOT-EVENT-0360] |
| 4 | **Mô tả kiểm thử** | Kiểm tra tầng gửi thư điện tử SMTP an toàn HTML và bộ di trú dữ liệu lịch sử: Sau khi `ImportAsync` hoàn tất trong `Program.cs`, cờ `workerStatus.LegacyImportReady` được bật lên `true`. |
| 5 | **Môi trường kiểm thử** | Môi trường Integration QA cô lập cho NotificationEventProcessor, RabbitMqNotificationWorker, EmailDispatcher và LegacyNotificationImporter; NotificationDbContext riêng, RabbitMQ broker/channel giả lập theo dõi ExchangeDeclare/QueueDeclare/BasicAck/BasicNack(requeue) và Dead-Letter Queue `jamesthew.notification.dead.queue`; spy cho NotificationsHub, ContestLiveHub, FCM và SMTP; không kết nối dịch vụ ngoài. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và cấu hình dữ liệu nền/stub: Khởi động ứng dụng hoàn chỉnh. 2) Đóng gói payload sự kiện (IntegrationEventEnvelope v1 hoặc legacy JSON) và kích hoạt: Kiểm tra `NotificationWorkerStatus`. 3) Theo dõi luồng xử lý tại `NotificationEventProcessor` / `RabbitMqNotificationWorker` (hoặc Importer/EmailDispatcher). 4) Truy vấn lại SQL (`Notifications`, `NotificationRecipients`, `ImportMarkers`) và đối chiếu spy: Kiểm tra kết quả trả về, nội dung HTML hoặc dữ liệu bảng `Notifications`/`NotificationRecipients`/`ImportMarkers`. 5) Xác nhận hành vi ACK/NACK/DLQ và tính lũy đẳng khi phát lại cùng sự kiện; lưu log đã che PII. |
| 7 | **Dữ liệu để kiểm thử** | Thiết lập: Khởi động ứng dụng hoàn chỉnh; Thao tác: Kiểm tra `NotificationWorkerStatus`. |
| 8 | **Kết quả mong đợi** | `LegacyImportReady == true`, sẵn sàng mở cổng `/health` khi RabbitMQ và SQL thông suốt. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: LegacyNotificationImporter (ImportAsync/ReadRecipientsAsync/ReadNotificationsAsync); Program.cs. Thiết kế test case chi tiết; chưa chạy thực tế. |
