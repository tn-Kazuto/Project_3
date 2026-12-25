# NOT-SCHEDULE — Background Workers gửi thông báo định kỳ & nhắc hạn VIP 3 ngày

- **Service:** `08-notification` — Notification, Firebase Push, Email SMTP & SignalR
- **Phạm vi API / Worker / Hub:** `RecurringNotificationWorker.RunOnceAsync(utcNow)` (`ResolveDuePeriodKey` `DAILY`/`MONTHLY`), `SubscriptionReminderWorker.RunOnceAsync(utcNow)` (cửa sổ nhắc hạn 3 ngày & tự hạ `IsActive=false` khi hết hạn)
- **Mã nguồn đối chiếu:** `services/notification/Services/RecurringNotificationWorker.cs`, `services/notification/Services/SubscriptionReminderWorker.cs`, `services/notification/Services/NotificationApplicationService.cs`
- **Fixture chuẩn:** Đồng hồ `utcNow` cố định (deterministic clock); múi giờ từ `-720` đến `+840` phút; tháng 28/29/30/31 ngày (kể cả năm nhuận 2028) kiểm tra `Math.Clamp`; khóa chống trùng `admin.schedule:{id}:{period}:user:{uid}`, `subscription.expiring.3d:{uid}:{yyyyMMdd}`, `subscription.expired:{uid}:{Ticks}`.
- **Tổng số test case:** **170** (`Critical`: 29 · `Major`: 82 · `Minor`: 59)
- **Trạng thái thực thi:** Tất cả `Untested` — giữ trống `Kết quả thực tế`, `Người thực hiện`, `Ngày thực hiện` cho đến khi QA thực thi trên bản build mục tiêu.

## Danh sách nhanh

| STT | ID/Mã kiểm thử | Tên kiểm thử | Mức độ ưu tiên | Đánh giá |
|---:|---|---|---|---|
| 1 | `NOT-SCHEDULE-0001` | RecurringNotificationWorker — Lịch DAILY đang tạm dừng (IsEnabled = false) hoàn toàn không phát thông báo dù đã tới đúng giờ [NOT-SCHEDULE-0001] | Critical | Untested |
| 2 | `NOT-SCHEDULE-0002` | RecurringNotificationWorker — Lịch DAILY trước giờ hẹn 1 phút (08:59 giờ địa phương) -> chưa phát [NOT-SCHEDULE-0002] | Critical | Untested |
| 3 | `NOT-SCHEDULE-0003` | RecurringNotificationWorker — Lịch DAILY chạm đúng phút hẹn (09:00 giờ địa phương) -> phát đúng 1 lần cho toàn bộ đối tượng [NOT-SCHEDULE-0003] | Critical | Untested |
| 4 | `NOT-SCHEDULE-0004` | RecurringNotificationWorker — Lịch DAILY chạy bù (catch-up) lúc 14:30 cùng ngày nếu buổi sáng server bảo trì chưa chạy [NOT-SCHEDULE-0004] | Critical | Untested |
| 5 | `NOT-SCHEDULE-0005` | RecurringNotificationWorker — Chống gửi trùng trong cùng ngày địa phương khi worker quét lại sau mỗi phút [NOT-SCHEDULE-0005] | Critical | Untested |
| 6 | `NOT-SCHEDULE-0006` | RecurringNotificationWorker — Bước sang ngày địa phương kế tiếp và đạt giờ hẹn -> phát kỳ mới `20261220` [NOT-SCHEDULE-0006] | Critical | Untested |
| 7 | `NOT-SCHEDULE-0007` | RecurringNotificationWorker — Bước sang ngày địa phương kế tiếp nhưng chưa tới giờ hẹn (08:30 sáng hôm sau) -> chưa phát [NOT-SCHEDULE-0007] | Major | Untested |
| 8 | `NOT-SCHEDULE-0008` | RecurringNotificationWorker — Ranh giới lệch ngày UTC và ngày địa phương: 23:30 UTC ngày 18/12 đã là 06:30 sáng 19/12 tại UTC+7 [NOT-SCHEDULE-0008] | Critical | Untested |
| 9 | `NOT-SCHEDULE-0009` | RecurringNotificationWorker — Ranh giới múi giờ âm UTC-5 (`TimeZoneOffsetMinutes = -300`): 02:00 UTC ngày 20/12 vẫn là 21:00 tối 19/12 địa phương [NOT-SCHEDULE-0009] | Major | Untested |
| 10 | `NOT-SCHEDULE-0010` | RecurringNotificationWorker — Biên cực trị múi giờ UTC-12 (`-720`) và UTC+14 (`+840`) tính đúng `localNow` [NOT-SCHEDULE-0010] | Major | Untested |
| 11 | `NOT-SCHEDULE-0011` | RecurringNotificationWorker — Lịch MONTHLY ngày thường (`DayOfMonth = 14`, 09:30 UTC+7) chưa tới ngày (ngày 13) -> trả 0 [NOT-SCHEDULE-0011] | Major | Untested |
| 12 | `NOT-SCHEDULE-0012` | RecurringNotificationWorker — Lịch MONTHLY ngày thường (`DayOfMonth = 14`, 09:30 UTC+7) đúng ngày đúng giờ -> phát kỳ `202612` [NOT-SCHEDULE-0012] | Critical | Untested |
| 13 | `NOT-SCHEDULE-0013` | RecurringNotificationWorker — Lịch MONTHLY sau khi đã phát ngày 14, quét lại vào ngày 14 hoặc các ngày sau trong cùng tháng -> trả 0 [NOT-SCHEDULE-0013] | Critical | Untested |
| 14 | `NOT-SCHEDULE-0014` | RecurringNotificationWorker — Lịch MONTHLY bước sang tháng kế tiếp (14/01/2027) -> phát kỳ mới `202701` [NOT-SCHEDULE-0014] | Major | Untested |
| 15 | `NOT-SCHEDULE-0015` | RecurringNotificationWorker — Kẹp ngày cuối tháng (`Math.Clamp`): `DayOfMonth = 31` vào tháng 31 ngày (tháng 12) chỉ chạy ngày 31, KHÔNG chạy ngày 30 [NOT-SCHEDULE-0015] | Critical | Untested |
| 16 | `NOT-SCHEDULE-0016` | RecurringNotificationWorker — Kẹp ngày tháng 30 ngày: `DayOfMonth = 31` vào tháng 4 (30 ngày) tự động co về chạy vào ngày 30/04 [NOT-SCHEDULE-0016] | Critical | Untested |
| 17 | `NOT-SCHEDULE-0017` | RecurringNotificationWorker — Kẹp ngày tháng 2 năm không nhuận: `DayOfMonth = 31` vào tháng 02/2026 (28 ngày) tự động chạy ngày 28/02 [NOT-SCHEDULE-0017] | Critical | Untested |
| 18 | `NOT-SCHEDULE-0018` | RecurringNotificationWorker — Kẹp ngày tháng 2 năm nhuận: `DayOfMonth = 31` vào tháng 02/2028 (29 ngày) KHÔNG chạy ngày 28 mà chạy đúng ngày 29/02 [NOT-SCHEDULE-0018] | Critical | Untested |
| 19 | `NOT-SCHEDULE-0019` | RecurringNotificationWorker — Kẹp ngày `DayOfMonth = 29` vào năm không nhuận (02/2026) co về ngày 28/02, sang năm nhuận (02/2028) chạy đúng 29/02 [NOT-SCHEDULE-0019] | Major | Untested |
| 20 | `NOT-SCHEDULE-0020` | RecurringNotificationWorker — Dữ liệu DB cũ có `Frequency='MONTHLY'` nhưng `DayOfMonth = null` -> fallback an toàn về ngày mồng 1 đầu tháng [NOT-SCHEDULE-0020] | Major | Untested |
| 21 | `NOT-SCHEDULE-0021` | RecurringNotificationWorker — Nhiều lịch cùng tới hạn trong một chu kỳ quét (1 DAILY + 1 MONTHLY) -> cộng tổng `totalDispatched` chính xác [NOT-SCHEDULE-0021] | Major | Untested |
| 22 | `NOT-SCHEDULE-0022` | RecurringNotificationWorker — Một lịch tới hạn nhưng có 0 người nhận đủ điều kiện không làm ngắt các lịch hợp lệ đứng sau [NOT-SCHEDULE-0022] | Critical | Untested |
| 23 | `NOT-SCHEDULE-0023` | RecurringNotificationWorker — Lớp bảo vệ kép bằng `EventKey`: gọi trực tiếp `DispatchScheduleAsync` 2 lần với cùng `periodKey` không tạo bản ghi trùng [NOT-SCHEDULE-0023] | Critical | Untested |
| 24 | `NOT-SCHEDULE-0024` | RecurringNotificationWorker — Nếu có thành viên mới gia nhập giữa kỳ và `DispatchScheduleAsync` được gọi lại cùng `periodKey` -> chỉ gửi bổ sung cho người mới [NOT-SCHEDULE-0024] | Major | Untested |
| 25 | `NOT-SCHEDULE-0025` | RecurringNotificationWorker — Cấu hình `Notifications:RecurringCheckIntervalSeconds` tùy chỉnh (>0) và fallback về 1 phút khi cấu hình <= 0 hoặc thiếu [NOT-SCHEDULE-0025] | Minor | Untested |
| 26 | `NOT-SCHEDULE-0026` | RecurringNotificationWorker — Biên sớm 1 phút (UTC+0, 08:00, Audience=ALL) tại `2026-12-19T07:59:00Z` -> chưa kích hoạt [NOT-SCHEDULE-0026] | Minor | Untested |
| 27 | `NOT-SCHEDULE-0027` | RecurringNotificationWorker — Biên đúng phút hẹn (UTC+0, 08:00, Audience=ALL, SendEmail=false) tại `2026-12-19T08:00:00Z` [NOT-SCHEDULE-0027] | Major | Untested |
| 28 | `NOT-SCHEDULE-0028` | RecurringNotificationWorker — Biên đúng phút hẹn (UTC+0, 08:00, Audience=ALL, SendEmail=true) tại `2026-12-19T08:00:00Z` [NOT-SCHEDULE-0028] | Major | Untested |
| 29 | `NOT-SCHEDULE-0029` | RecurringNotificationWorker — Biên sớm 1 phút (UTC+0, 08:00, Audience=VIP) tại `2026-12-19T07:59:00Z` -> chưa kích hoạt [NOT-SCHEDULE-0029] | Minor | Untested |
| 30 | `NOT-SCHEDULE-0030` | RecurringNotificationWorker — Biên đúng phút hẹn (UTC+0, 08:00, Audience=VIP, SendEmail=false) tại `2026-12-19T08:00:00Z` [NOT-SCHEDULE-0030] | Major | Untested |
| 31 | `NOT-SCHEDULE-0031` | RecurringNotificationWorker — Biên đúng phút hẹn (UTC+0, 08:00, Audience=VIP, SendEmail=true) tại `2026-12-19T08:00:00Z` [NOT-SCHEDULE-0031] | Major | Untested |
| 32 | `NOT-SCHEDULE-0032` | RecurringNotificationWorker — Biên sớm 1 phút (UTC+0, 08:00, Audience=FREE) tại `2026-12-19T07:59:00Z` -> chưa kích hoạt [NOT-SCHEDULE-0032] | Minor | Untested |
| 33 | `NOT-SCHEDULE-0033` | RecurringNotificationWorker — Biên đúng phút hẹn (UTC+0, 08:00, Audience=FREE, SendEmail=false) tại `2026-12-19T08:00:00Z` [NOT-SCHEDULE-0033] | Major | Untested |
| 34 | `NOT-SCHEDULE-0034` | RecurringNotificationWorker — Biên đúng phút hẹn (UTC+0, 08:00, Audience=FREE, SendEmail=true) tại `2026-12-19T08:00:00Z` [NOT-SCHEDULE-0034] | Major | Untested |
| 35 | `NOT-SCHEDULE-0035` | RecurringNotificationWorker — Biên sớm 1 phút (UTC+7 Việt Nam, 00:00, Audience=ALL) tại `2026-12-18T16:59:00Z` -> chưa kích hoạt [NOT-SCHEDULE-0035] | Major | Untested |
| 36 | `NOT-SCHEDULE-0036` | RecurringNotificationWorker — Biên đúng phút hẹn (UTC+7 Việt Nam, 00:00, Audience=ALL, SendEmail=false) tại `2026-12-18T17:00:00Z` [NOT-SCHEDULE-0036] | Major | Untested |
| 37 | `NOT-SCHEDULE-0037` | RecurringNotificationWorker — Biên đúng phút hẹn (UTC+7 Việt Nam, 00:00, Audience=ALL, SendEmail=true) tại `2026-12-18T17:00:00Z` [NOT-SCHEDULE-0037] | Major | Untested |
| 38 | `NOT-SCHEDULE-0038` | RecurringNotificationWorker — Biên sớm 1 phút (UTC+7 Việt Nam, 00:00, Audience=VIP) tại `2026-12-18T16:59:00Z` -> chưa kích hoạt [NOT-SCHEDULE-0038] | Major | Untested |
| 39 | `NOT-SCHEDULE-0039` | RecurringNotificationWorker — Biên đúng phút hẹn (UTC+7 Việt Nam, 00:00, Audience=VIP, SendEmail=false) tại `2026-12-18T17:00:00Z` [NOT-SCHEDULE-0039] | Major | Untested |
| 40 | `NOT-SCHEDULE-0040` | RecurringNotificationWorker — Biên đúng phút hẹn (UTC+7 Việt Nam, 00:00, Audience=VIP, SendEmail=true) tại `2026-12-18T17:00:00Z` [NOT-SCHEDULE-0040] | Major | Untested |
| 41 | `NOT-SCHEDULE-0041` | RecurringNotificationWorker — Biên sớm 1 phút (UTC+7 Việt Nam, 00:00, Audience=FREE) tại `2026-12-18T16:59:00Z` -> chưa kích hoạt [NOT-SCHEDULE-0041] | Major | Untested |
| 42 | `NOT-SCHEDULE-0042` | RecurringNotificationWorker — Biên đúng phút hẹn (UTC+7 Việt Nam, 00:00, Audience=FREE, SendEmail=false) tại `2026-12-18T17:00:00Z` [NOT-SCHEDULE-0042] | Major | Untested |
| 43 | `NOT-SCHEDULE-0043` | RecurringNotificationWorker — Biên đúng phút hẹn (UTC+7 Việt Nam, 00:00, Audience=FREE, SendEmail=true) tại `2026-12-18T17:00:00Z` [NOT-SCHEDULE-0043] | Major | Untested |
| 44 | `NOT-SCHEDULE-0044` | RecurringNotificationWorker — Biên sớm 1 phút (UTC+7 Việt Nam, 23:59, Audience=ALL) tại `2026-12-19T16:58:00Z` -> chưa kích hoạt [NOT-SCHEDULE-0044] | Major | Untested |
| 45 | `NOT-SCHEDULE-0045` | RecurringNotificationWorker — Biên đúng phút hẹn (UTC+7 Việt Nam, 23:59, Audience=ALL, SendEmail=false) tại `2026-12-19T16:59:00Z` [NOT-SCHEDULE-0045] | Major | Untested |
| 46 | `NOT-SCHEDULE-0046` | RecurringNotificationWorker — Biên đúng phút hẹn (UTC+7 Việt Nam, 23:59, Audience=ALL, SendEmail=true) tại `2026-12-19T16:59:00Z` [NOT-SCHEDULE-0046] | Major | Untested |
| 47 | `NOT-SCHEDULE-0047` | RecurringNotificationWorker — Biên sớm 1 phút (UTC+7 Việt Nam, 23:59, Audience=VIP) tại `2026-12-19T16:58:00Z` -> chưa kích hoạt [NOT-SCHEDULE-0047] | Major | Untested |
| 48 | `NOT-SCHEDULE-0048` | RecurringNotificationWorker — Biên đúng phút hẹn (UTC+7 Việt Nam, 23:59, Audience=VIP, SendEmail=false) tại `2026-12-19T16:59:00Z` [NOT-SCHEDULE-0048] | Major | Untested |
| 49 | `NOT-SCHEDULE-0049` | RecurringNotificationWorker — Biên đúng phút hẹn (UTC+7 Việt Nam, 23:59, Audience=VIP, SendEmail=true) tại `2026-12-19T16:59:00Z` [NOT-SCHEDULE-0049] | Major | Untested |
| 50 | `NOT-SCHEDULE-0050` | RecurringNotificationWorker — Biên sớm 1 phút (UTC+7 Việt Nam, 23:59, Audience=FREE) tại `2026-12-19T16:58:00Z` -> chưa kích hoạt [NOT-SCHEDULE-0050] | Major | Untested |
| 51 | `NOT-SCHEDULE-0051` | RecurringNotificationWorker — Biên đúng phút hẹn (UTC+7 Việt Nam, 23:59, Audience=FREE, SendEmail=false) tại `2026-12-19T16:59:00Z` [NOT-SCHEDULE-0051] | Major | Untested |
| 52 | `NOT-SCHEDULE-0052` | RecurringNotificationWorker — Biên đúng phút hẹn (UTC+7 Việt Nam, 23:59, Audience=FREE, SendEmail=true) tại `2026-12-19T16:59:00Z` [NOT-SCHEDULE-0052] | Major | Untested |
| 53 | `NOT-SCHEDULE-0053` | RecurringNotificationWorker — Biên sớm 1 phút (UTC-5 New York, 09:15, Audience=ALL) tại `2026-12-19T14:14:00Z` -> chưa kích hoạt [NOT-SCHEDULE-0053] | Minor | Untested |
| 54 | `NOT-SCHEDULE-0054` | RecurringNotificationWorker — Biên đúng phút hẹn (UTC-5 New York, 09:15, Audience=ALL, SendEmail=false) tại `2026-12-19T14:15:00Z` [NOT-SCHEDULE-0054] | Major | Untested |
| 55 | `NOT-SCHEDULE-0055` | RecurringNotificationWorker — Biên đúng phút hẹn (UTC-5 New York, 09:15, Audience=ALL, SendEmail=true) tại `2026-12-19T14:15:00Z` [NOT-SCHEDULE-0055] | Major | Untested |
| 56 | `NOT-SCHEDULE-0056` | RecurringNotificationWorker — Biên sớm 1 phút (UTC-5 New York, 09:15, Audience=VIP) tại `2026-12-19T14:14:00Z` -> chưa kích hoạt [NOT-SCHEDULE-0056] | Minor | Untested |
| 57 | `NOT-SCHEDULE-0057` | RecurringNotificationWorker — Biên đúng phút hẹn (UTC-5 New York, 09:15, Audience=VIP, SendEmail=false) tại `2026-12-19T14:15:00Z` [NOT-SCHEDULE-0057] | Major | Untested |
| 58 | `NOT-SCHEDULE-0058` | RecurringNotificationWorker — Biên đúng phút hẹn (UTC-5 New York, 09:15, Audience=VIP, SendEmail=true) tại `2026-12-19T14:15:00Z` [NOT-SCHEDULE-0058] | Major | Untested |
| 59 | `NOT-SCHEDULE-0059` | RecurringNotificationWorker — Biên sớm 1 phút (UTC-5 New York, 09:15, Audience=FREE) tại `2026-12-19T14:14:00Z` -> chưa kích hoạt [NOT-SCHEDULE-0059] | Minor | Untested |
| 60 | `NOT-SCHEDULE-0060` | RecurringNotificationWorker — Biên đúng phút hẹn (UTC-5 New York, 09:15, Audience=FREE, SendEmail=false) tại `2026-12-19T14:15:00Z` [NOT-SCHEDULE-0060] | Major | Untested |
| 61 | `NOT-SCHEDULE-0061` | RecurringNotificationWorker — Biên đúng phút hẹn (UTC-5 New York, 09:15, Audience=FREE, SendEmail=true) tại `2026-12-19T14:15:00Z` [NOT-SCHEDULE-0061] | Major | Untested |
| 62 | `NOT-SCHEDULE-0062` | RecurringNotificationWorker — Biên sớm 1 phút (UTC+9 Tokyo, 18:45, Audience=ALL) tại `2026-12-19T09:44:00Z` -> chưa kích hoạt [NOT-SCHEDULE-0062] | Minor | Untested |
| 63 | `NOT-SCHEDULE-0063` | RecurringNotificationWorker — Biên đúng phút hẹn (UTC+9 Tokyo, 18:45, Audience=ALL, SendEmail=false) tại `2026-12-19T09:45:00Z` [NOT-SCHEDULE-0063] | Major | Untested |
| 64 | `NOT-SCHEDULE-0064` | RecurringNotificationWorker — Biên đúng phút hẹn (UTC+9 Tokyo, 18:45, Audience=ALL, SendEmail=true) tại `2026-12-19T09:45:00Z` [NOT-SCHEDULE-0064] | Major | Untested |
| 65 | `NOT-SCHEDULE-0065` | RecurringNotificationWorker — Biên sớm 1 phút (UTC+9 Tokyo, 18:45, Audience=VIP) tại `2026-12-19T09:44:00Z` -> chưa kích hoạt [NOT-SCHEDULE-0065] | Minor | Untested |
| 66 | `NOT-SCHEDULE-0066` | RecurringNotificationWorker — Biên đúng phút hẹn (UTC+9 Tokyo, 18:45, Audience=VIP, SendEmail=false) tại `2026-12-19T09:45:00Z` [NOT-SCHEDULE-0066] | Major | Untested |
| 67 | `NOT-SCHEDULE-0067` | RecurringNotificationWorker — Biên đúng phút hẹn (UTC+9 Tokyo, 18:45, Audience=VIP, SendEmail=true) tại `2026-12-19T09:45:00Z` [NOT-SCHEDULE-0067] | Major | Untested |
| 68 | `NOT-SCHEDULE-0068` | RecurringNotificationWorker — Biên sớm 1 phút (UTC+9 Tokyo, 18:45, Audience=FREE) tại `2026-12-19T09:44:00Z` -> chưa kích hoạt [NOT-SCHEDULE-0068] | Minor | Untested |
| 69 | `NOT-SCHEDULE-0069` | RecurringNotificationWorker — Biên đúng phút hẹn (UTC+9 Tokyo, 18:45, Audience=FREE, SendEmail=false) tại `2026-12-19T09:45:00Z` [NOT-SCHEDULE-0069] | Major | Untested |
| 70 | `NOT-SCHEDULE-0070` | RecurringNotificationWorker — Biên đúng phút hẹn (UTC+9 Tokyo, 18:45, Audience=FREE, SendEmail=true) tại `2026-12-19T09:45:00Z` [NOT-SCHEDULE-0070] | Major | Untested |
| 71 | `NOT-SCHEDULE-0071` | RecurringNotificationWorker — Biên sớm 1 phút (UTC+5:30 Mumbai, 10:30, Audience=ALL) tại `2026-12-19T04:59:00Z` -> chưa kích hoạt [NOT-SCHEDULE-0071] | Minor | Untested |
| 72 | `NOT-SCHEDULE-0072` | RecurringNotificationWorker — Biên đúng phút hẹn (UTC+5:30 Mumbai, 10:30, Audience=ALL, SendEmail=false) tại `2026-12-19T05:00:00Z` [NOT-SCHEDULE-0072] | Major | Untested |
| 73 | `NOT-SCHEDULE-0073` | RecurringNotificationWorker — Biên đúng phút hẹn (UTC+5:30 Mumbai, 10:30, Audience=ALL, SendEmail=true) tại `2026-12-19T05:00:00Z` [NOT-SCHEDULE-0073] | Major | Untested |
| 74 | `NOT-SCHEDULE-0074` | RecurringNotificationWorker — Biên sớm 1 phút (UTC+5:30 Mumbai, 10:30, Audience=VIP) tại `2026-12-19T04:59:00Z` -> chưa kích hoạt [NOT-SCHEDULE-0074] | Minor | Untested |
| 75 | `NOT-SCHEDULE-0075` | RecurringNotificationWorker — Biên đúng phút hẹn (UTC+5:30 Mumbai, 10:30, Audience=VIP, SendEmail=false) tại `2026-12-19T05:00:00Z` [NOT-SCHEDULE-0075] | Major | Untested |
| 76 | `NOT-SCHEDULE-0076` | RecurringNotificationWorker — Biên đúng phút hẹn (UTC+5:30 Mumbai, 10:30, Audience=VIP, SendEmail=true) tại `2026-12-19T05:00:00Z` [NOT-SCHEDULE-0076] | Major | Untested |
| 77 | `NOT-SCHEDULE-0077` | RecurringNotificationWorker — Biên sớm 1 phút (UTC+5:30 Mumbai, 10:30, Audience=FREE) tại `2026-12-19T04:59:00Z` -> chưa kích hoạt [NOT-SCHEDULE-0077] | Minor | Untested |
| 78 | `NOT-SCHEDULE-0078` | RecurringNotificationWorker — Biên đúng phút hẹn (UTC+5:30 Mumbai, 10:30, Audience=FREE, SendEmail=false) tại `2026-12-19T05:00:00Z` [NOT-SCHEDULE-0078] | Major | Untested |
| 79 | `NOT-SCHEDULE-0079` | RecurringNotificationWorker — Biên đúng phút hẹn (UTC+5:30 Mumbai, 10:30, Audience=FREE, SendEmail=true) tại `2026-12-19T05:00:00Z` [NOT-SCHEDULE-0079] | Major | Untested |
| 80 | `NOT-SCHEDULE-0080` | RecurringNotificationWorker — Biên sớm 1 phút (UTC-8 Los Angeles, 07:00, Audience=ALL) tại `2026-12-19T14:59:00Z` -> chưa kích hoạt [NOT-SCHEDULE-0080] | Minor | Untested |
| 81 | `NOT-SCHEDULE-0081` | RecurringNotificationWorker — Biên đúng phút hẹn (UTC-8 Los Angeles, 07:00, Audience=ALL, SendEmail=false) tại `2026-12-19T15:00:00Z` [NOT-SCHEDULE-0081] | Major | Untested |
| 82 | `NOT-SCHEDULE-0082` | RecurringNotificationWorker — Biên đúng phút hẹn (UTC-8 Los Angeles, 07:00, Audience=ALL, SendEmail=true) tại `2026-12-19T15:00:00Z` [NOT-SCHEDULE-0082] | Major | Untested |
| 83 | `NOT-SCHEDULE-0083` | RecurringNotificationWorker — Biên sớm 1 phút (UTC-8 Los Angeles, 07:00, Audience=VIP) tại `2026-12-19T14:59:00Z` -> chưa kích hoạt [NOT-SCHEDULE-0083] | Minor | Untested |
| 84 | `NOT-SCHEDULE-0084` | RecurringNotificationWorker — Biên đúng phút hẹn (UTC-8 Los Angeles, 07:00, Audience=VIP, SendEmail=false) tại `2026-12-19T15:00:00Z` [NOT-SCHEDULE-0084] | Major | Untested |
| 85 | `NOT-SCHEDULE-0085` | RecurringNotificationWorker — Biên đúng phút hẹn (UTC-8 Los Angeles, 07:00, Audience=VIP, SendEmail=true) tại `2026-12-19T15:00:00Z` [NOT-SCHEDULE-0085] | Major | Untested |
| 86 | `NOT-SCHEDULE-0086` | RecurringNotificationWorker — Biên sớm 1 phút (UTC-8 Los Angeles, 07:00, Audience=FREE) tại `2026-12-19T14:59:00Z` -> chưa kích hoạt [NOT-SCHEDULE-0086] | Minor | Untested |
| 87 | `NOT-SCHEDULE-0087` | RecurringNotificationWorker — Biên đúng phút hẹn (UTC-8 Los Angeles, 07:00, Audience=FREE, SendEmail=false) tại `2026-12-19T15:00:00Z` [NOT-SCHEDULE-0087] | Major | Untested |
| 88 | `NOT-SCHEDULE-0088` | RecurringNotificationWorker — Biên đúng phút hẹn (UTC-8 Los Angeles, 07:00, Audience=FREE, SendEmail=true) tại `2026-12-19T15:00:00Z` [NOT-SCHEDULE-0088] | Major | Untested |
| 89 | `NOT-SCHEDULE-0089` | RecurringNotificationWorker — Frequency viết chữ thường `'monthly'` trong DB vẫn được `ResolveDuePeriodKey` so sánh không phân biệt hoa thường [NOT-SCHEDULE-0089] | Minor | Untested |
| 90 | `NOT-SCHEDULE-0090` | RecurringNotificationWorker — Lịch có >500 người nhận (525 active recipients) chạy qua `RecurringNotificationWorker` chia lô mượt mà [NOT-SCHEDULE-0090] | Major | Untested |
| 91 | `NOT-SCHEDULE-0091` | RecurringNotificationWorker — Ngoại lệ DB tạm thời trong `ExecuteAsync` được bắt và log mà không làm chết BackgroundService [NOT-SCHEDULE-0091] | Critical | Untested |
| 92 | `NOT-SCHEDULE-0092` | RecurringNotificationWorker — Hủy `stoppingToken` trong lúc worker đang ngủ `Task.Delay` thoát vòng lặp sạch sẽ [NOT-SCHEDULE-0092] | Major | Untested |
| 93 | `NOT-SCHEDULE-0093` | RecurringNotificationWorker — Lịch MONTHLY với `DayOfMonth = 30` trong tháng 02/2026 co về chạy đúng ngày 28/02 [NOT-SCHEDULE-0093] | Major | Untested |
| 94 | `NOT-SCHEDULE-0094` | RecurringNotificationWorker — Lịch MONTHLY với `DayOfMonth = 30` trong tháng 02/2028 (năm nhuận) co về chạy đúng ngày 29/02 [NOT-SCHEDULE-0094] | Major | Untested |
| 95 | `NOT-SCHEDULE-0095` | RecurringNotificationWorker — Lịch MONTHLY đã chạy ngày 28/02 (do clamp từ 31), sang tháng 03/2026 chỉ chạy vào đúng ngày 31/03 [NOT-SCHEDULE-0095] | Critical | Untested |
| 96 | `NOT-SCHEDULE-0096` | SubscriptionReminderWorker — Ngoài cửa sổ 3 ngày (+3 ngày 1 giây): chưa phát thông báo nhắc hạn [NOT-SCHEDULE-0096] | Critical | Untested |
| 97 | `NOT-SCHEDULE-0097` | SubscriptionReminderWorker — Đúng biên 3 ngày chẵn (`endUtc == utcNow + 72 giờ`): phát thông báo nhắc hạn 'expires in 3 days' [NOT-SCHEDULE-0097] | Critical | Untested |
| 98 | `NOT-SCHEDULE-0098` | SubscriptionReminderWorker — Còn 2 ngày 1 phút (`+48h 01m`): làm tròn lên `Math.Ceiling` hiển thị '3 days' (số nhiều) [NOT-SCHEDULE-0098] | Major | Untested |
| 99 | `NOT-SCHEDULE-0099` | SubscriptionReminderWorker — Đúng biên 48 giờ (`+48h`): hiển thị '2 days' (số nhiều) [NOT-SCHEDULE-0099] | Critical | Untested |
| 100 | `NOT-SCHEDULE-0100` | SubscriptionReminderWorker — Còn 24 giờ 1 giây (`+24h 01s`): làm tròn lên hiển thị '2 days' [NOT-SCHEDULE-0100] | Major | Untested |
| 101 | `NOT-SCHEDULE-0101` | SubscriptionReminderWorker — Đúng biên 24 giờ (`+24h`): hiển thị danh từ số ít '1 day' (không có chữ s!) [NOT-SCHEDULE-0101] | Critical | Untested |
| 102 | `NOT-SCHEDULE-0102` | SubscriptionReminderWorker — Còn 2 giờ trước khi hết hạn (`+2h`): hiển thị '1 day' và giữ `IsActive = true` [NOT-SCHEDULE-0102] | Major | Untested |
| 103 | `NOT-SCHEDULE-0103` | SubscriptionReminderWorker — Còn đúng 1 giây trước khi hết hạn (`+1s`): `Math.Max(1, Ceiling(...))` vẫn hiển thị '1 day' [NOT-SCHEDULE-0103] | Major | Untested |
| 104 | `NOT-SCHEDULE-0104` | SubscriptionReminderWorker — Chạm đúng biên giây hết hạn (`endUtc == utcNow`): chuyển sang nhánh EXPIRED, hạ `IsActive = false` và báo đã hết hạn [NOT-SCHEDULE-0104] | Critical | Untested |
| 105 | `NOT-SCHEDULE-0105` | SubscriptionReminderWorker — Đã quá hạn 1 giờ (`endUtc == utcNow - 1h`) mà cờ `IsActive` còn `true`: tự động hạ `IsActive = false` và gửi thông báo hết hạn [NOT-SCHEDULE-0105] | Critical | Untested |
| 106 | `NOT-SCHEDULE-0106` | SubscriptionReminderWorker — Idempotency trong suốt cửa sổ 3 ngày: worker chạy mỗi giờ (còn 3 ngày -> còn 2 ngày -> còn 1 ngày) chỉ gửi nhắc hạn ĐÚNG 1 LẦN [NOT-SCHEDULE-0106] | Critical | Untested |
| 107 | `NOT-SCHEDULE-0107` | SubscriptionReminderWorker — Vòng đời chuyển tiếp trọn vẹn: đã nhận 1 thông báo sắp hết hạn (3d), khi quá hạn vẫn nhận tiếp 1 thông báo đã hết hạn (expired) [NOT-SCHEDULE-0107] | Critical | Untested |
| 108 | `NOT-SCHEDULE-0108` | SubscriptionReminderWorker — Sau khi người dùng gia hạn sang tháng sau (ngày `endUtc` mới), đến kỳ 3 ngày của tháng sau worker vẫn nhắc hạn lại bình thường [NOT-SCHEDULE-0108] | Critical | Untested |
| 109 | `NOT-SCHEDULE-0109` | SubscriptionReminderWorker — Khử trùng chéo với RabbitMQ `SubscriptionExpiredEvent`: nếu sự kiện từ Billing đã tới trước, worker chỉ hạ `IsActive` mà không gửi thông báo thứ 2 [NOT-SCHEDULE-0109] | Critical | Untested |
| 110 | `NOT-SCHEDULE-0110` | SubscriptionReminderWorker — Bỏ qua tài khoản có `IsActive = false` (đã xử lý hết hạn từ trước) [NOT-SCHEDULE-0110] | Major | Untested |
| 111 | `NOT-SCHEDULE-0111` | SubscriptionReminderWorker — Bỏ qua tài khoản có `Role != 'MEMBER'` (`ADMIN`, `CHEF`, `FREE`) dù có dữ liệu ngày [NOT-SCHEDULE-0111] | Major | Untested |
| 112 | `NOT-SCHEDULE-0112` | SubscriptionReminderWorker — Bỏ qua tài khoản `MEMBER` có `SubscriptionEndUtc == null` [NOT-SCHEDULE-0112] | Major | Untested |
| 113 | `NOT-SCHEDULE-0113` | SubscriptionReminderWorker — Gửi Email nhắc hạn/hết hạn qua `IEmailDispatcher.SendGenericNotificationAsync` khi SMTP đã cấu hình [NOT-SCHEDULE-0113] | Critical | Untested |
| 114 | `NOT-SCHEDULE-0114` | SubscriptionReminderWorker — Khi `IEmailDispatcher` chưa cấu hình hoặc chưa đăng ký DI (`null`) -> vẫn gửi In-App, SignalR và FCM bình thường [NOT-SCHEDULE-0114] | Major | Untested |
| 115 | `NOT-SCHEDULE-0115` | SubscriptionReminderWorker — Người nhận có `Email` rỗng/khoảng trắng khi SMTP bật -> bỏ qua gửi mail cho user đó không lỗi [NOT-SCHEDULE-0115] | Major | Untested |
| 116 | `NOT-SCHEDULE-0116` | SubscriptionReminderWorker — Xử lý hỗn hợp nhiều nhóm người dùng trong cùng 1 lần quét (sắp hết hạn + đã hết hạn + còn hạn xa + đã inactive) [NOT-SCHEDULE-0116] | Critical | Untested |
| 117 | `NOT-SCHEDULE-0117` | SubscriptionReminderWorker — Chia lô `Chunk(500)` chính xác khi có 540 hội viên cùng hết hạn/sắp hết hạn vào ngày đầu tháng [NOT-SCHEDULE-0117] | Major | Untested |
| 118 | `NOT-SCHEDULE-0118` | SubscriptionReminderWorker — Không gọi `SaveChangesAsync` cập nhật `Recipients` khi chỉ có người sắp hết hạn (`expiredAny == false`) [NOT-SCHEDULE-0118] | Minor | Untested |
| 119 | `NOT-SCHEDULE-0119` | SubscriptionReminderWorker — Cấu hình `Notifications:ReminderIntervalMinutes` tùy chỉnh (>0) và fallback về 1 giờ khi <= 0 hoặc bỏ trống [NOT-SCHEDULE-0119] | Minor | Untested |
| 120 | `NOT-SCHEDULE-0120` | SubscriptionReminderWorker — Ngoại lệ bất ngờ trong `ExecuteAsync` được catch và log error mà không dừng tiến trình chạy nền [NOT-SCHEDULE-0120] | Major | Untested |
| 121 | `NOT-SCHEDULE-0121` | SubscriptionReminderWorker — Ma trận mốc thời gian (quá hạn 30 ngày chưa đồng bộ cờ IsActive, delta=-2592000s, SMTP=tắt) [NOT-SCHEDULE-0121] | Minor | Untested |
| 122 | `NOT-SCHEDULE-0122` | SubscriptionReminderWorker — Ma trận mốc thời gian (quá hạn 30 ngày chưa đồng bộ cờ IsActive, delta=-2592000s, SMTP=bật) [NOT-SCHEDULE-0122] | Minor | Untested |
| 123 | `NOT-SCHEDULE-0123` | SubscriptionReminderWorker — Ma trận mốc thời gian (quá hạn 7 ngày, delta=-604800s, SMTP=tắt) [NOT-SCHEDULE-0123] | Minor | Untested |
| 124 | `NOT-SCHEDULE-0124` | SubscriptionReminderWorker — Ma trận mốc thời gian (quá hạn 7 ngày, delta=-604800s, SMTP=bật) [NOT-SCHEDULE-0124] | Minor | Untested |
| 125 | `NOT-SCHEDULE-0125` | SubscriptionReminderWorker — Ma trận mốc thời gian (quá hạn tròn 1 ngày, delta=-86400s, SMTP=tắt) [NOT-SCHEDULE-0125] | Minor | Untested |
| 126 | `NOT-SCHEDULE-0126` | SubscriptionReminderWorker — Ma trận mốc thời gian (quá hạn tròn 1 ngày, delta=-86400s, SMTP=bật) [NOT-SCHEDULE-0126] | Minor | Untested |
| 127 | `NOT-SCHEDULE-0127` | SubscriptionReminderWorker — Ma trận mốc thời gian (quá hạn 6 giờ, delta=-21600s, SMTP=tắt) [NOT-SCHEDULE-0127] | Minor | Untested |
| 128 | `NOT-SCHEDULE-0128` | SubscriptionReminderWorker — Ma trận mốc thời gian (quá hạn 6 giờ, delta=-21600s, SMTP=bật) [NOT-SCHEDULE-0128] | Minor | Untested |
| 129 | `NOT-SCHEDULE-0129` | SubscriptionReminderWorker — Ma trận mốc thời gian (quá hạn 1 phút, delta=-60s, SMTP=tắt) [NOT-SCHEDULE-0129] | Major | Untested |
| 130 | `NOT-SCHEDULE-0130` | SubscriptionReminderWorker — Ma trận mốc thời gian (quá hạn 1 phút, delta=-60s, SMTP=bật) [NOT-SCHEDULE-0130] | Major | Untested |
| 131 | `NOT-SCHEDULE-0131` | SubscriptionReminderWorker — Ma trận mốc thời gian (quá hạn đúng 1 giây, delta=-1s, SMTP=tắt) [NOT-SCHEDULE-0131] | Major | Untested |
| 132 | `NOT-SCHEDULE-0132` | SubscriptionReminderWorker — Ma trận mốc thời gian (quá hạn đúng 1 giây, delta=-1s, SMTP=bật) [NOT-SCHEDULE-0132] | Major | Untested |
| 133 | `NOT-SCHEDULE-0133` | SubscriptionReminderWorker — Ma trận mốc thời gian (còn 30 giây, delta=30s, SMTP=tắt) [NOT-SCHEDULE-0133] | Minor | Untested |
| 134 | `NOT-SCHEDULE-0134` | SubscriptionReminderWorker — Ma trận mốc thời gian (còn 30 giây, delta=30s, SMTP=bật) [NOT-SCHEDULE-0134] | Minor | Untested |
| 135 | `NOT-SCHEDULE-0135` | SubscriptionReminderWorker — Ma trận mốc thời gian (còn 30 phút, delta=1800s, SMTP=tắt) [NOT-SCHEDULE-0135] | Minor | Untested |
| 136 | `NOT-SCHEDULE-0136` | SubscriptionReminderWorker — Ma trận mốc thời gian (còn 30 phút, delta=1800s, SMTP=bật) [NOT-SCHEDULE-0136] | Minor | Untested |
| 137 | `NOT-SCHEDULE-0137` | SubscriptionReminderWorker — Ma trận mốc thời gian (còn 12 giờ, delta=43200s, SMTP=tắt) [NOT-SCHEDULE-0137] | Minor | Untested |
| 138 | `NOT-SCHEDULE-0138` | SubscriptionReminderWorker — Ma trận mốc thời gian (còn 12 giờ, delta=43200s, SMTP=bật) [NOT-SCHEDULE-0138] | Minor | Untested |
| 139 | `NOT-SCHEDULE-0139` | SubscriptionReminderWorker — Ma trận mốc thời gian (còn 23 giờ 59 phút, delta=86340s, SMTP=tắt) [NOT-SCHEDULE-0139] | Minor | Untested |
| 140 | `NOT-SCHEDULE-0140` | SubscriptionReminderWorker — Ma trận mốc thời gian (còn 23 giờ 59 phút, delta=86340s, SMTP=bật) [NOT-SCHEDULE-0140] | Minor | Untested |
| 141 | `NOT-SCHEDULE-0141` | SubscriptionReminderWorker — Ma trận mốc thời gian (còn 24 giờ 1 phút, delta=86460s, SMTP=tắt) [NOT-SCHEDULE-0141] | Major | Untested |
| 142 | `NOT-SCHEDULE-0142` | SubscriptionReminderWorker — Ma trận mốc thời gian (còn 24 giờ 1 phút, delta=86460s, SMTP=bật) [NOT-SCHEDULE-0142] | Major | Untested |
| 143 | `NOT-SCHEDULE-0143` | SubscriptionReminderWorker — Ma trận mốc thời gian (còn 36 giờ (1.5 ngày), delta=129600s, SMTP=tắt) [NOT-SCHEDULE-0143] | Minor | Untested |
| 144 | `NOT-SCHEDULE-0144` | SubscriptionReminderWorker — Ma trận mốc thời gian (còn 36 giờ (1.5 ngày), delta=129600s, SMTP=bật) [NOT-SCHEDULE-0144] | Minor | Untested |
| 145 | `NOT-SCHEDULE-0145` | SubscriptionReminderWorker — Ma trận mốc thời gian (còn 47 giờ 59 phút, delta=172740s, SMTP=tắt) [NOT-SCHEDULE-0145] | Minor | Untested |
| 146 | `NOT-SCHEDULE-0146` | SubscriptionReminderWorker — Ma trận mốc thời gian (còn 47 giờ 59 phút, delta=172740s, SMTP=bật) [NOT-SCHEDULE-0146] | Minor | Untested |
| 147 | `NOT-SCHEDULE-0147` | SubscriptionReminderWorker — Ma trận mốc thời gian (còn 48 giờ 1 phút, delta=172860s, SMTP=tắt) [NOT-SCHEDULE-0147] | Major | Untested |
| 148 | `NOT-SCHEDULE-0148` | SubscriptionReminderWorker — Ma trận mốc thời gian (còn 48 giờ 1 phút, delta=172860s, SMTP=bật) [NOT-SCHEDULE-0148] | Major | Untested |
| 149 | `NOT-SCHEDULE-0149` | SubscriptionReminderWorker — Ma trận mốc thời gian (còn 60 giờ (2.5 ngày), delta=216000s, SMTP=tắt) [NOT-SCHEDULE-0149] | Minor | Untested |
| 150 | `NOT-SCHEDULE-0150` | SubscriptionReminderWorker — Ma trận mốc thời gian (còn 60 giờ (2.5 ngày), delta=216000s, SMTP=bật) [NOT-SCHEDULE-0150] | Minor | Untested |
| 151 | `NOT-SCHEDULE-0151` | SubscriptionReminderWorker — Ma trận mốc thời gian (còn 71 giờ 59 phút, delta=259140s, SMTP=tắt) [NOT-SCHEDULE-0151] | Minor | Untested |
| 152 | `NOT-SCHEDULE-0152` | SubscriptionReminderWorker — Ma trận mốc thời gian (còn 71 giờ 59 phút, delta=259140s, SMTP=bật) [NOT-SCHEDULE-0152] | Minor | Untested |
| 153 | `NOT-SCHEDULE-0153` | SubscriptionReminderWorker — Ma trận mốc thời gian (còn 72 giờ 1 phút (ngoài cửa sổ nhắc), delta=259260s, SMTP=tắt) [NOT-SCHEDULE-0153] | Major | Untested |
| 154 | `NOT-SCHEDULE-0154` | SubscriptionReminderWorker — Ma trận mốc thời gian (còn 72 giờ 1 phút (ngoài cửa sổ nhắc), delta=259260s, SMTP=bật) [NOT-SCHEDULE-0154] | Major | Untested |
| 155 | `NOT-SCHEDULE-0155` | SubscriptionReminderWorker — Ma trận mốc thời gian (còn 4 ngày, delta=345600s, SMTP=tắt) [NOT-SCHEDULE-0155] | Minor | Untested |
| 156 | `NOT-SCHEDULE-0156` | SubscriptionReminderWorker — Ma trận mốc thời gian (còn 4 ngày, delta=345600s, SMTP=bật) [NOT-SCHEDULE-0156] | Minor | Untested |
| 157 | `NOT-SCHEDULE-0157` | SubscriptionReminderWorker — Ma trận mốc thời gian (còn 15 ngày, delta=1296000s, SMTP=tắt) [NOT-SCHEDULE-0157] | Minor | Untested |
| 158 | `NOT-SCHEDULE-0158` | SubscriptionReminderWorker — Ma trận mốc thời gian (còn 15 ngày, delta=1296000s, SMTP=bật) [NOT-SCHEDULE-0158] | Minor | Untested |
| 159 | `NOT-SCHEDULE-0159` | SubscriptionReminderWorker — Ma trận mốc thời gian (còn 365 ngày (gói năm mới mua), delta=31536000s, SMTP=tắt) [NOT-SCHEDULE-0159] | Minor | Untested |
| 160 | `NOT-SCHEDULE-0160` | SubscriptionReminderWorker — Ma trận mốc thời gian (còn 365 ngày (gói năm mới mua), delta=31536000s, SMTP=bật) [NOT-SCHEDULE-0160] | Minor | Untested |
| 161 | `NOT-SCHEDULE-0161` | SubscriptionReminderWorker — Chuẩn hóa DateTimeKind.Unspecified trên SubscriptionEndUtc kịch bản #1 [NOT-SCHEDULE-0161] | Minor | Untested |
| 162 | `NOT-SCHEDULE-0162` | SubscriptionReminderWorker — Chuẩn hóa DateTimeKind.Unspecified trên SubscriptionEndUtc kịch bản #2 [NOT-SCHEDULE-0162] | Minor | Untested |
| 163 | `NOT-SCHEDULE-0163` | SubscriptionReminderWorker — Chuẩn hóa DateTimeKind.Unspecified trên SubscriptionEndUtc kịch bản #3 [NOT-SCHEDULE-0163] | Minor | Untested |
| 164 | `NOT-SCHEDULE-0164` | SubscriptionReminderWorker — Chuẩn hóa DateTimeKind.Unspecified trên SubscriptionEndUtc kịch bản #4 [NOT-SCHEDULE-0164] | Minor | Untested |
| 165 | `NOT-SCHEDULE-0165` | SubscriptionReminderWorker — Chuẩn hóa DateTimeKind.Unspecified trên SubscriptionEndUtc kịch bản #5 [NOT-SCHEDULE-0165] | Minor | Untested |
| 166 | `NOT-SCHEDULE-0166` | SubscriptionReminderWorker — Chuẩn hóa DateTimeKind.Unspecified trên SubscriptionEndUtc kịch bản #6 [NOT-SCHEDULE-0166] | Minor | Untested |
| 167 | `NOT-SCHEDULE-0167` | SubscriptionReminderWorker — Chuẩn hóa DateTimeKind.Unspecified trên SubscriptionEndUtc kịch bản #7 [NOT-SCHEDULE-0167] | Minor | Untested |
| 168 | `NOT-SCHEDULE-0168` | SubscriptionReminderWorker — Chuẩn hóa DateTimeKind.Unspecified trên SubscriptionEndUtc kịch bản #8 [NOT-SCHEDULE-0168] | Minor | Untested |
| 169 | `NOT-SCHEDULE-0169` | SubscriptionReminderWorker — Chuẩn hóa DateTimeKind.Unspecified trên SubscriptionEndUtc kịch bản #9 [NOT-SCHEDULE-0169] | Minor | Untested |
| 170 | `NOT-SCHEDULE-0170` | SubscriptionReminderWorker — Chuẩn hóa DateTimeKind.Unspecified trên SubscriptionEndUtc kịch bản #10 [NOT-SCHEDULE-0170] | Minor | Untested |

## Chi tiết test case (đủ 14 phần tử)

### 1. NOT-SCHEDULE-0001 — RecurringNotificationWorker — Lịch DAILY đang tạm dừng (IsEnabled = false) hoàn toàn không phát thông báo dù đã tới đúng giờ [NOT-SCHEDULE-0001]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 1 |
| 2 | **ID/Mã kiểm thử** | NOT-SCHEDULE-0001 |
| 3 | **Tên kiểm thử** | RecurringNotificationWorker — Lịch DAILY đang tạm dừng (IsEnabled = false) hoàn toàn không phát thông báo dù đã tới đúng giờ [NOT-SCHEDULE-0001] |
| 4 | **Mô tả kiểm thử** | Xác minh bộ lập lịch thông báo định kỳ hàng ngày/hàng tháng (`RecurringNotificationWorker`): Lịch DAILY đang tạm dừng (IsEnabled = false) hoàn toàn không phát thông báo dù đã tới đúng giờ. |
| 5 | **Môi trường kiểm thử** | Môi trường Worker QA cô lập với đồng hồ UTC cố định (`utcNow` truyền trực tiếp vào `RunOnceAsync`); NotificationDbContext riêng, spy SignalR/FCM/SMTP để đếm chính xác số thông báo phát ra theo từng kỳ `yyyyMMdd` / `yyyyMM` và cửa sổ nhắc hạn 3 ngày; không phụ thuộc đồng hồ hệ thống thực. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp lịch/người nhận: Schedule DAILY 09:00 UTC+7 (`IsEnabled=false`), 2 VIP active. 2) Khởi tạo worker với `IServiceScopeFactory` test và gọi `RunOnceAsync` tại mốc UTC cố định: utcNow = 2026-12-19T02:00:00Z (09:00 UTC+7). 3) Ghi nhận giá trị số nguyên trả về (số thông báo phát thành công trong chu kỳ). 4) Truy vấn bảng `Notifications`, `NotificationSchedules`/`NotificationRecipients` và spy SignalR/FCM/SMTP: Kiểm tra số thông báo phát ra, `LastTriggeredUtc` và định dạng `EventKey`. 5) Gọi lại `RunOnceAsync` thêm lần nữa trong cùng kỳ/cửa sổ để xác nhận chống gửi trùng (idempotency = 0). |
| 7 | **Dữ liệu để kiểm thử** | Seed: Schedule DAILY 09:00 UTC+7 (`IsEnabled=false`), 2 VIP active; Clock: `utcNow = 2026-12-19T02:00:00Z (09:00 UTC+7)`. |
| 8 | **Kết quả mong đợi** | `RunOnceAsync` trả `0`; bảng `Notifications` có 0 dòng mới, `LastTriggeredUtc` vẫn `null`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: RecurringNotificationWorker (ExecuteAsync/RunOnceAsync/ResolveDuePeriodKey); NotificationApplicationService.DispatchScheduleAsync. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 2. NOT-SCHEDULE-0002 — RecurringNotificationWorker — Lịch DAILY trước giờ hẹn 1 phút (08:59 giờ địa phương) -> chưa phát [NOT-SCHEDULE-0002]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 2 |
| 2 | **ID/Mã kiểm thử** | NOT-SCHEDULE-0002 |
| 3 | **Tên kiểm thử** | RecurringNotificationWorker — Lịch DAILY trước giờ hẹn 1 phút (08:59 giờ địa phương) -> chưa phát [NOT-SCHEDULE-0002] |
| 4 | **Mô tả kiểm thử** | Xác minh bộ lập lịch thông báo định kỳ hàng ngày/hàng tháng (`RecurringNotificationWorker`): Lịch DAILY trước giờ hẹn 1 phút (08:59 giờ địa phương) -> chưa phát. |
| 5 | **Môi trường kiểm thử** | Môi trường Worker QA cô lập với đồng hồ UTC cố định (`utcNow` truyền trực tiếp vào `RunOnceAsync`); NotificationDbContext riêng, spy SignalR/FCM/SMTP để đếm chính xác số thông báo phát ra theo từng kỳ `yyyyMMdd` / `yyyyMM` và cửa sổ nhắc hạn 3 ngày; không phụ thuộc đồng hồ hệ thống thực. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp lịch/người nhận: Schedule DAILY 09:00 UTC+7 (`IsEnabled=true`), 2 active recipients. 2) Khởi tạo worker với `IServiceScopeFactory` test và gọi `RunOnceAsync` tại mốc UTC cố định: utcNow = 2026-12-19T01:59:00Z (08:59 UTC+7). 3) Ghi nhận giá trị số nguyên trả về (số thông báo phát thành công trong chu kỳ). 4) Truy vấn bảng `Notifications`, `NotificationSchedules`/`NotificationRecipients` và spy SignalR/FCM/SMTP: Kiểm tra số thông báo phát ra, `LastTriggeredUtc` và định dạng `EventKey`. 5) Gọi lại `RunOnceAsync` thêm lần nữa trong cùng kỳ/cửa sổ để xác nhận chống gửi trùng (idempotency = 0). |
| 7 | **Dữ liệu để kiểm thử** | Seed: Schedule DAILY 09:00 UTC+7 (`IsEnabled=true`), 2 active recipients; Clock: `utcNow = 2026-12-19T01:59:00Z (08:59 UTC+7)`. |
| 8 | **Kết quả mong đợi** | `ResolveDuePeriodKey` trả `null`; `RunOnceAsync` trả `0`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: RecurringNotificationWorker (ExecuteAsync/RunOnceAsync/ResolveDuePeriodKey); NotificationApplicationService.DispatchScheduleAsync. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 3. NOT-SCHEDULE-0003 — RecurringNotificationWorker — Lịch DAILY chạm đúng phút hẹn (09:00 giờ địa phương) -> phát đúng 1 lần cho toàn bộ đối tượng [NOT-SCHEDULE-0003]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 3 |
| 2 | **ID/Mã kiểm thử** | NOT-SCHEDULE-0003 |
| 3 | **Tên kiểm thử** | RecurringNotificationWorker — Lịch DAILY chạm đúng phút hẹn (09:00 giờ địa phương) -> phát đúng 1 lần cho toàn bộ đối tượng [NOT-SCHEDULE-0003] |
| 4 | **Mô tả kiểm thử** | Xác minh bộ lập lịch thông báo định kỳ hàng ngày/hàng tháng (`RecurringNotificationWorker`): Lịch DAILY chạm đúng phút hẹn (09:00 giờ địa phương) -> phát đúng 1 lần cho toàn bộ đối tượng. |
| 5 | **Môi trường kiểm thử** | Môi trường Worker QA cô lập với đồng hồ UTC cố định (`utcNow` truyền trực tiếp vào `RunOnceAsync`); NotificationDbContext riêng, spy SignalR/FCM/SMTP để đếm chính xác số thông báo phát ra theo từng kỳ `yyyyMMdd` / `yyyyMM` và cửa sổ nhắc hạn 3 ngày; không phụ thuộc đồng hồ hệ thống thực. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp lịch/người nhận: Schedule DAILY 09:00 UTC+7 (`IsEnabled=true, Audience='ALL'`), 2 active recipients. 2) Khởi tạo worker với `IServiceScopeFactory` test và gọi `RunOnceAsync` tại mốc UTC cố định: utcNow = 2026-12-19T02:00:00Z (09:00 UTC+7). 3) Ghi nhận giá trị số nguyên trả về (số thông báo phát thành công trong chu kỳ). 4) Truy vấn bảng `Notifications`, `NotificationSchedules`/`NotificationRecipients` và spy SignalR/FCM/SMTP: Kiểm tra số thông báo phát ra, `LastTriggeredUtc` và định dạng `EventKey`. 5) Gọi lại `RunOnceAsync` thêm lần nữa trong cùng kỳ/cửa sổ để xác nhận chống gửi trùng (idempotency = 0). |
| 7 | **Dữ liệu để kiểm thử** | Seed: Schedule DAILY 09:00 UTC+7 (`IsEnabled=true, Audience='ALL'`), 2 active recipients; Clock: `utcNow = 2026-12-19T02:00:00Z (09:00 UTC+7)`. |
| 8 | **Kết quả mong đợi** | `RunOnceAsync` trả `2`; tạo 2 thông báo với `EventKey='admin.schedule:1:20261219:user:{id}'`, cập nhật `LastTriggeredUtc = 2026-12-19T02:00:00Z`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: RecurringNotificationWorker (ExecuteAsync/RunOnceAsync/ResolveDuePeriodKey); NotificationApplicationService.DispatchScheduleAsync. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 4. NOT-SCHEDULE-0004 — RecurringNotificationWorker — Lịch DAILY chạy bù (catch-up) lúc 14:30 cùng ngày nếu buổi sáng server bảo trì chưa chạy [NOT-SCHEDULE-0004]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 4 |
| 2 | **ID/Mã kiểm thử** | NOT-SCHEDULE-0004 |
| 3 | **Tên kiểm thử** | RecurringNotificationWorker — Lịch DAILY chạy bù (catch-up) lúc 14:30 cùng ngày nếu buổi sáng server bảo trì chưa chạy [NOT-SCHEDULE-0004] |
| 4 | **Mô tả kiểm thử** | Xác minh bộ lập lịch thông báo định kỳ hàng ngày/hàng tháng (`RecurringNotificationWorker`): Lịch DAILY chạy bù (catch-up) lúc 14:30 cùng ngày nếu buổi sáng server bảo trì chưa chạy. |
| 5 | **Môi trường kiểm thử** | Môi trường Worker QA cô lập với đồng hồ UTC cố định (`utcNow` truyền trực tiếp vào `RunOnceAsync`); NotificationDbContext riêng, spy SignalR/FCM/SMTP để đếm chính xác số thông báo phát ra theo từng kỳ `yyyyMMdd` / `yyyyMM` và cửa sổ nhắc hạn 3 ngày; không phụ thuộc đồng hồ hệ thống thực. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp lịch/người nhận: Schedule DAILY 09:00 UTC+7 (`LastTriggeredUtc=null`), 2 active recipients. 2) Khởi tạo worker với `IServiceScopeFactory` test và gọi `RunOnceAsync` tại mốc UTC cố định: utcNow = 2026-12-19T07:30:00Z (14:30 UTC+7). 3) Ghi nhận giá trị số nguyên trả về (số thông báo phát thành công trong chu kỳ). 4) Truy vấn bảng `Notifications`, `NotificationSchedules`/`NotificationRecipients` và spy SignalR/FCM/SMTP: Kiểm tra số thông báo phát ra, `LastTriggeredUtc` và định dạng `EventKey`. 5) Gọi lại `RunOnceAsync` thêm lần nữa trong cùng kỳ/cửa sổ để xác nhận chống gửi trùng (idempotency = 0). |
| 7 | **Dữ liệu để kiểm thử** | Seed: Schedule DAILY 09:00 UTC+7 (`LastTriggeredUtc=null`), 2 active recipients; Clock: `utcNow = 2026-12-19T07:30:00Z (14:30 UTC+7)`. |
| 8 | **Kết quả mong đợi** | Điều kiện `localNow.Hour > HourLocal` thỏa mãn -> chạy bù thành công (`2` thông báo) cho kỳ `20261219`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: RecurringNotificationWorker (ExecuteAsync/RunOnceAsync/ResolveDuePeriodKey); NotificationApplicationService.DispatchScheduleAsync. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 5. NOT-SCHEDULE-0005 — RecurringNotificationWorker — Chống gửi trùng trong cùng ngày địa phương khi worker quét lại sau mỗi phút [NOT-SCHEDULE-0005]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 5 |
| 2 | **ID/Mã kiểm thử** | NOT-SCHEDULE-0005 |
| 3 | **Tên kiểm thử** | RecurringNotificationWorker — Chống gửi trùng trong cùng ngày địa phương khi worker quét lại sau mỗi phút [NOT-SCHEDULE-0005] |
| 4 | **Mô tả kiểm thử** | Xác minh bộ lập lịch thông báo định kỳ hàng ngày/hàng tháng (`RecurringNotificationWorker`): Chống gửi trùng trong cùng ngày địa phương khi worker quét lại sau mỗi phút. |
| 5 | **Môi trường kiểm thử** | Môi trường Worker QA cô lập với đồng hồ UTC cố định (`utcNow` truyền trực tiếp vào `RunOnceAsync`); NotificationDbContext riêng, spy SignalR/FCM/SMTP để đếm chính xác số thông báo phát ra theo từng kỳ `yyyyMMdd` / `yyyyMM` và cửa sổ nhắc hạn 3 ngày; không phụ thuộc đồng hồ hệ thống thực. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp lịch/người nhận: Schedule DAILY 09:00 UTC+7 vừa chạy lúc 09:00 (`LastTriggeredUtc=02:00Z`). 2) Khởi tạo worker với `IServiceScopeFactory` test và gọi `RunOnceAsync` tại mốc UTC cố định: Quét lại lúc `02:01Z`, `05:00Z` và `16:59Z` (23:59 UTC+7 cùng ngày). 3) Ghi nhận giá trị số nguyên trả về (số thông báo phát thành công trong chu kỳ). 4) Truy vấn bảng `Notifications`, `NotificationSchedules`/`NotificationRecipients` và spy SignalR/FCM/SMTP: Kiểm tra số thông báo phát ra, `LastTriggeredUtc` và định dạng `EventKey`. 5) Gọi lại `RunOnceAsync` thêm lần nữa trong cùng kỳ/cửa sổ để xác nhận chống gửi trùng (idempotency = 0). |
| 7 | **Dữ liệu để kiểm thử** | Seed: Schedule DAILY 09:00 UTC+7 vừa chạy lúc 09:00 (`LastTriggeredUtc=02:00Z`); Clock: `Quét lại lúc `02:01Z`, `05:00Z` và `16:59Z` (23:59 UTC+7 cùng ngày)`. |
| 8 | **Kết quả mong đợi** | Cả 3 lần quét lại trong ngày `2026-12-19` (giờ VN) đều trả `0` vì `lastPeriodKey == '20261219'`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: RecurringNotificationWorker (ExecuteAsync/RunOnceAsync/ResolveDuePeriodKey); NotificationApplicationService.DispatchScheduleAsync. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 6. NOT-SCHEDULE-0006 — RecurringNotificationWorker — Bước sang ngày địa phương kế tiếp và đạt giờ hẹn -> phát kỳ mới `20261220` [NOT-SCHEDULE-0006]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 6 |
| 2 | **ID/Mã kiểm thử** | NOT-SCHEDULE-0006 |
| 3 | **Tên kiểm thử** | RecurringNotificationWorker — Bước sang ngày địa phương kế tiếp và đạt giờ hẹn -> phát kỳ mới `20261220` [NOT-SCHEDULE-0006] |
| 4 | **Mô tả kiểm thử** | Xác minh bộ lập lịch thông báo định kỳ hàng ngày/hàng tháng (`RecurringNotificationWorker`): Bước sang ngày địa phương kế tiếp và đạt giờ hẹn -> phát kỳ mới `20261220`. |
| 5 | **Môi trường kiểm thử** | Môi trường Worker QA cô lập với đồng hồ UTC cố định (`utcNow` truyền trực tiếp vào `RunOnceAsync`); NotificationDbContext riêng, spy SignalR/FCM/SMTP để đếm chính xác số thông báo phát ra theo từng kỳ `yyyyMMdd` / `yyyyMM` và cửa sổ nhắc hạn 3 ngày; không phụ thuộc đồng hồ hệ thống thực. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp lịch/người nhận: Schedule DAILY 09:00 UTC+7 đã chạy ngày 19 (`LastTriggeredUtc=2026-12-19T02:00:00Z`). 2) Khởi tạo worker với `IServiceScopeFactory` test và gọi `RunOnceAsync` tại mốc UTC cố định: utcNow = 2026-12-20T02:00:00Z (09:00 ngày 20/12 UTC+7). 3) Ghi nhận giá trị số nguyên trả về (số thông báo phát thành công trong chu kỳ). 4) Truy vấn bảng `Notifications`, `NotificationSchedules`/`NotificationRecipients` và spy SignalR/FCM/SMTP: Kiểm tra số thông báo phát ra, `LastTriggeredUtc` và định dạng `EventKey`. 5) Gọi lại `RunOnceAsync` thêm lần nữa trong cùng kỳ/cửa sổ để xác nhận chống gửi trùng (idempotency = 0). |
| 7 | **Dữ liệu để kiểm thử** | Seed: Schedule DAILY 09:00 UTC+7 đã chạy ngày 19 (`LastTriggeredUtc=2026-12-19T02:00:00Z`); Clock: `utcNow = 2026-12-20T02:00:00Z (09:00 ngày 20/12 UTC+7)`. |
| 8 | **Kết quả mong đợi** | Phát kỳ mới `20261220` thành công, tạo thông báo mới cho ngày 20/12. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: RecurringNotificationWorker (ExecuteAsync/RunOnceAsync/ResolveDuePeriodKey); NotificationApplicationService.DispatchScheduleAsync. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 7. NOT-SCHEDULE-0007 — RecurringNotificationWorker — Bước sang ngày địa phương kế tiếp nhưng chưa tới giờ hẹn (08:30 sáng hôm sau) -> chưa phát [NOT-SCHEDULE-0007]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 7 |
| 2 | **ID/Mã kiểm thử** | NOT-SCHEDULE-0007 |
| 3 | **Tên kiểm thử** | RecurringNotificationWorker — Bước sang ngày địa phương kế tiếp nhưng chưa tới giờ hẹn (08:30 sáng hôm sau) -> chưa phát [NOT-SCHEDULE-0007] |
| 4 | **Mô tả kiểm thử** | Xác minh bộ lập lịch thông báo định kỳ hàng ngày/hàng tháng (`RecurringNotificationWorker`): Bước sang ngày địa phương kế tiếp nhưng chưa tới giờ hẹn (08:30 sáng hôm sau) -> chưa phát. |
| 5 | **Môi trường kiểm thử** | Môi trường Worker QA cô lập với đồng hồ UTC cố định (`utcNow` truyền trực tiếp vào `RunOnceAsync`); NotificationDbContext riêng, spy SignalR/FCM/SMTP để đếm chính xác số thông báo phát ra theo từng kỳ `yyyyMMdd` / `yyyyMM` và cửa sổ nhắc hạn 3 ngày; không phụ thuộc đồng hồ hệ thống thực. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp lịch/người nhận: Đã chạy ngày 19 lúc 09:00 UTC+7. 2) Khởi tạo worker với `IServiceScopeFactory` test và gọi `RunOnceAsync` tại mốc UTC cố định: utcNow = 2026-12-20T01:30:00Z (08:30 ngày 20/12 UTC+7). 3) Ghi nhận giá trị số nguyên trả về (số thông báo phát thành công trong chu kỳ). 4) Truy vấn bảng `Notifications`, `NotificationSchedules`/`NotificationRecipients` và spy SignalR/FCM/SMTP: Kiểm tra số thông báo phát ra, `LastTriggeredUtc` và định dạng `EventKey`. 5) Gọi lại `RunOnceAsync` thêm lần nữa trong cùng kỳ/cửa sổ để xác nhận chống gửi trùng (idempotency = 0). |
| 7 | **Dữ liệu để kiểm thử** | Seed: Đã chạy ngày 19 lúc 09:00 UTC+7; Clock: `utcNow = 2026-12-20T01:30:00Z (08:30 ngày 20/12 UTC+7)`. |
| 8 | **Kết quả mong đợi** | Trả `0` vì `hasReachedTimeOfDay == false`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: RecurringNotificationWorker (ExecuteAsync/RunOnceAsync/ResolveDuePeriodKey); NotificationApplicationService.DispatchScheduleAsync. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 8. NOT-SCHEDULE-0008 — RecurringNotificationWorker — Ranh giới lệch ngày UTC và ngày địa phương: 23:30 UTC ngày 18/12 đã là 06:30 sáng 19/12 tại UTC+7 [NOT-SCHEDULE-0008]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 8 |
| 2 | **ID/Mã kiểm thử** | NOT-SCHEDULE-0008 |
| 3 | **Tên kiểm thử** | RecurringNotificationWorker — Ranh giới lệch ngày UTC và ngày địa phương: 23:30 UTC ngày 18/12 đã là 06:30 sáng 19/12 tại UTC+7 [NOT-SCHEDULE-0008] |
| 4 | **Mô tả kiểm thử** | Xác minh bộ lập lịch thông báo định kỳ hàng ngày/hàng tháng (`RecurringNotificationWorker`): Ranh giới lệch ngày UTC và ngày địa phương: 23:30 UTC ngày 18/12 đã là 06:30 sáng 19/12 tại UTC+7. |
| 5 | **Môi trường kiểm thử** | Môi trường Worker QA cô lập với đồng hồ UTC cố định (`utcNow` truyền trực tiếp vào `RunOnceAsync`); NotificationDbContext riêng, spy SignalR/FCM/SMTP để đếm chính xác số thông báo phát ra theo từng kỳ `yyyyMMdd` / `yyyyMM` và cửa sổ nhắc hạn 3 ngày; không phụ thuộc đồng hồ hệ thống thực. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp lịch/người nhận: Schedule DAILY 06:00 UTC+7 (`TimeZoneOffsetMinutes=420`). 2) Khởi tạo worker với `IServiceScopeFactory` test và gọi `RunOnceAsync` tại mốc UTC cố định: utcNow = 2026-12-18T23:30:00Z. 3) Ghi nhận giá trị số nguyên trả về (số thông báo phát thành công trong chu kỳ). 4) Truy vấn bảng `Notifications`, `NotificationSchedules`/`NotificationRecipients` và spy SignalR/FCM/SMTP: Kiểm tra số thông báo phát ra, `LastTriggeredUtc` và định dạng `EventKey`. 5) Gọi lại `RunOnceAsync` thêm lần nữa trong cùng kỳ/cửa sổ để xác nhận chống gửi trùng (idempotency = 0). |
| 7 | **Dữ liệu để kiểm thử** | Seed: Schedule DAILY 06:00 UTC+7 (`TimeZoneOffsetMinutes=420`); Clock: `utcNow = 2026-12-18T23:30:00Z`. |
| 8 | **Kết quả mong đợi** | `localNow` là `2026-12-19 06:30` -> phát với `periodKey='20261219'` (theo ngày địa phương, không nhầm sang `20261218` của UTC!). |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: RecurringNotificationWorker (ExecuteAsync/RunOnceAsync/ResolveDuePeriodKey); NotificationApplicationService.DispatchScheduleAsync. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 9. NOT-SCHEDULE-0009 — RecurringNotificationWorker — Ranh giới múi giờ âm UTC-5 (`TimeZoneOffsetMinutes = -300`): 02:00 UTC ngày 20/12 vẫn là 21:00 tối 19/12 địa phương [NOT-SCHEDULE-0009]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 9 |
| 2 | **ID/Mã kiểm thử** | NOT-SCHEDULE-0009 |
| 3 | **Tên kiểm thử** | RecurringNotificationWorker — Ranh giới múi giờ âm UTC-5 (`TimeZoneOffsetMinutes = -300`): 02:00 UTC ngày 20/12 vẫn là 21:00 tối 19/12 địa phương [NOT-SCHEDULE-0009] |
| 4 | **Mô tả kiểm thử** | Xác minh bộ lập lịch thông báo định kỳ hàng ngày/hàng tháng (`RecurringNotificationWorker`): Ranh giới múi giờ âm UTC-5 (`TimeZoneOffsetMinutes = -300`): 02:00 UTC ngày 20/12 vẫn là 21:00 tối 19/12 địa phương. |
| 5 | **Môi trường kiểm thử** | Môi trường Worker QA cô lập với đồng hồ UTC cố định (`utcNow` truyền trực tiếp vào `RunOnceAsync`); NotificationDbContext riêng, spy SignalR/FCM/SMTP để đếm chính xác số thông báo phát ra theo từng kỳ `yyyyMMdd` / `yyyyMM` và cửa sổ nhắc hạn 3 ngày; không phụ thuộc đồng hồ hệ thống thực. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp lịch/người nhận: Schedule DAILY 21:00 UTC-5 (`TimeZoneOffsetMinutes=-300`). 2) Khởi tạo worker với `IServiceScopeFactory` test và gọi `RunOnceAsync` tại mốc UTC cố định: utcNow = 2026-12-20T02:00:00Z. 3) Ghi nhận giá trị số nguyên trả về (số thông báo phát thành công trong chu kỳ). 4) Truy vấn bảng `Notifications`, `NotificationSchedules`/`NotificationRecipients` và spy SignalR/FCM/SMTP: Kiểm tra số thông báo phát ra, `LastTriggeredUtc` và định dạng `EventKey`. 5) Gọi lại `RunOnceAsync` thêm lần nữa trong cùng kỳ/cửa sổ để xác nhận chống gửi trùng (idempotency = 0). |
| 7 | **Dữ liệu để kiểm thử** | Seed: Schedule DAILY 21:00 UTC-5 (`TimeZoneOffsetMinutes=-300`); Clock: `utcNow = 2026-12-20T02:00:00Z`. |
| 8 | **Kết quả mong đợi** | `localNow` là `2026-12-19 21:00` -> phát với `periodKey='20261219'`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: RecurringNotificationWorker (ExecuteAsync/RunOnceAsync/ResolveDuePeriodKey); NotificationApplicationService.DispatchScheduleAsync. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 10. NOT-SCHEDULE-0010 — RecurringNotificationWorker — Biên cực trị múi giờ UTC-12 (`-720`) và UTC+14 (`+840`) tính đúng `localNow` [NOT-SCHEDULE-0010]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 10 |
| 2 | **ID/Mã kiểm thử** | NOT-SCHEDULE-0010 |
| 3 | **Tên kiểm thử** | RecurringNotificationWorker — Biên cực trị múi giờ UTC-12 (`-720`) và UTC+14 (`+840`) tính đúng `localNow` [NOT-SCHEDULE-0010] |
| 4 | **Mô tả kiểm thử** | Xác minh bộ lập lịch thông báo định kỳ hàng ngày/hàng tháng (`RecurringNotificationWorker`): Biên cực trị múi giờ UTC-12 (`-720`) và UTC+14 (`+840`) tính đúng `localNow`. |
| 5 | **Môi trường kiểm thử** | Môi trường Worker QA cô lập với đồng hồ UTC cố định (`utcNow` truyền trực tiếp vào `RunOnceAsync`); NotificationDbContext riêng, spy SignalR/FCM/SMTP để đếm chính xác số thông báo phát ra theo từng kỳ `yyyyMMdd` / `yyyyMM` và cửa sổ nhắc hạn 3 ngày; không phụ thuộc đồng hồ hệ thống thực. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp lịch/người nhận: 2 lịch DAILY 09:00 ở offset `-720` và `+840`. 2) Khởi tạo worker với `IServiceScopeFactory` test và gọi `RunOnceAsync` tại mốc UTC cố định: Chạy tại đúng 09:00 địa phương từng vùng. 3) Ghi nhận giá trị số nguyên trả về (số thông báo phát thành công trong chu kỳ). 4) Truy vấn bảng `Notifications`, `NotificationSchedules`/`NotificationRecipients` và spy SignalR/FCM/SMTP: Kiểm tra số thông báo phát ra, `LastTriggeredUtc` và định dạng `EventKey`. 5) Gọi lại `RunOnceAsync` thêm lần nữa trong cùng kỳ/cửa sổ để xác nhận chống gửi trùng (idempotency = 0). |
| 7 | **Dữ liệu để kiểm thử** | Seed: 2 lịch DAILY 09:00 ở offset `-720` và `+840`; Clock: `Chạy tại đúng 09:00 địa phương từng vùng`. |
| 8 | **Kết quả mong đợi** | Cả hai tính đúng `periodKey` địa phương tương ứng mà không tràn thời gian. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: RecurringNotificationWorker (ExecuteAsync/RunOnceAsync/ResolveDuePeriodKey); NotificationApplicationService.DispatchScheduleAsync. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 11. NOT-SCHEDULE-0011 — RecurringNotificationWorker — Lịch MONTHLY ngày thường (`DayOfMonth = 14`, 09:30 UTC+7) chưa tới ngày (ngày 13) -> trả 0 [NOT-SCHEDULE-0011]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 11 |
| 2 | **ID/Mã kiểm thử** | NOT-SCHEDULE-0011 |
| 3 | **Tên kiểm thử** | RecurringNotificationWorker — Lịch MONTHLY ngày thường (`DayOfMonth = 14`, 09:30 UTC+7) chưa tới ngày (ngày 13) -> trả 0 [NOT-SCHEDULE-0011] |
| 4 | **Mô tả kiểm thử** | Xác minh bộ lập lịch thông báo định kỳ hàng ngày/hàng tháng (`RecurringNotificationWorker`): Lịch MONTHLY ngày thường (`DayOfMonth = 14`, 09:30 UTC+7) chưa tới ngày (ngày 13) -> trả 0. |
| 5 | **Môi trường kiểm thử** | Môi trường Worker QA cô lập với đồng hồ UTC cố định (`utcNow` truyền trực tiếp vào `RunOnceAsync`); NotificationDbContext riêng, spy SignalR/FCM/SMTP để đếm chính xác số thông báo phát ra theo từng kỳ `yyyyMMdd` / `yyyyMM` và cửa sổ nhắc hạn 3 ngày; không phụ thuộc đồng hồ hệ thống thực. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp lịch/người nhận: Schedule MONTHLY Day=14, 09:30 UTC+7. 2) Khởi tạo worker với `IServiceScopeFactory` test và gọi `RunOnceAsync` tại mốc UTC cố định: localNow = 2026-12-13 10:00. 3) Ghi nhận giá trị số nguyên trả về (số thông báo phát thành công trong chu kỳ). 4) Truy vấn bảng `Notifications`, `NotificationSchedules`/`NotificationRecipients` và spy SignalR/FCM/SMTP: Kiểm tra số thông báo phát ra, `LastTriggeredUtc` và định dạng `EventKey`. 5) Gọi lại `RunOnceAsync` thêm lần nữa trong cùng kỳ/cửa sổ để xác nhận chống gửi trùng (idempotency = 0). |
| 7 | **Dữ liệu để kiểm thử** | Seed: Schedule MONTHLY Day=14, 09:30 UTC+7; Clock: `localNow = 2026-12-13 10:00`. |
| 8 | **Kết quả mong đợi** | `localNow.Day (13) != targetDay (14)` -> trả `0`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: RecurringNotificationWorker (ExecuteAsync/RunOnceAsync/ResolveDuePeriodKey); NotificationApplicationService.DispatchScheduleAsync. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 12. NOT-SCHEDULE-0012 — RecurringNotificationWorker — Lịch MONTHLY ngày thường (`DayOfMonth = 14`, 09:30 UTC+7) đúng ngày đúng giờ -> phát kỳ `202612` [NOT-SCHEDULE-0012]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 12 |
| 2 | **ID/Mã kiểm thử** | NOT-SCHEDULE-0012 |
| 3 | **Tên kiểm thử** | RecurringNotificationWorker — Lịch MONTHLY ngày thường (`DayOfMonth = 14`, 09:30 UTC+7) đúng ngày đúng giờ -> phát kỳ `202612` [NOT-SCHEDULE-0012] |
| 4 | **Mô tả kiểm thử** | Xác minh bộ lập lịch thông báo định kỳ hàng ngày/hàng tháng (`RecurringNotificationWorker`): Lịch MONTHLY ngày thường (`DayOfMonth = 14`, 09:30 UTC+7) đúng ngày đúng giờ -> phát kỳ `202612`. |
| 5 | **Môi trường kiểm thử** | Môi trường Worker QA cô lập với đồng hồ UTC cố định (`utcNow` truyền trực tiếp vào `RunOnceAsync`); NotificationDbContext riêng, spy SignalR/FCM/SMTP để đếm chính xác số thông báo phát ra theo từng kỳ `yyyyMMdd` / `yyyyMM` và cửa sổ nhắc hạn 3 ngày; không phụ thuộc đồng hồ hệ thống thực. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp lịch/người nhận: Schedule MONTHLY Day=14, 09:30 UTC+7, 2 VIP. 2) Khởi tạo worker với `IServiceScopeFactory` test và gọi `RunOnceAsync` tại mốc UTC cố định: utcNow = 2026-12-14T02:30:00Z (09:30 UTC+7). 3) Ghi nhận giá trị số nguyên trả về (số thông báo phát thành công trong chu kỳ). 4) Truy vấn bảng `Notifications`, `NotificationSchedules`/`NotificationRecipients` và spy SignalR/FCM/SMTP: Kiểm tra số thông báo phát ra, `LastTriggeredUtc` và định dạng `EventKey`. 5) Gọi lại `RunOnceAsync` thêm lần nữa trong cùng kỳ/cửa sổ để xác nhận chống gửi trùng (idempotency = 0). |
| 7 | **Dữ liệu để kiểm thử** | Seed: Schedule MONTHLY Day=14, 09:30 UTC+7, 2 VIP; Clock: `utcNow = 2026-12-14T02:30:00Z (09:30 UTC+7)`. |
| 8 | **Kết quả mong đợi** | Phát `2` thông báo với `EventKey='admin.schedule:1:202612:user:{id}'`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: RecurringNotificationWorker (ExecuteAsync/RunOnceAsync/ResolveDuePeriodKey); NotificationApplicationService.DispatchScheduleAsync. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 13. NOT-SCHEDULE-0013 — RecurringNotificationWorker — Lịch MONTHLY sau khi đã phát ngày 14, quét lại vào ngày 14 hoặc các ngày sau trong cùng tháng -> trả 0 [NOT-SCHEDULE-0013]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 13 |
| 2 | **ID/Mã kiểm thử** | NOT-SCHEDULE-0013 |
| 3 | **Tên kiểm thử** | RecurringNotificationWorker — Lịch MONTHLY sau khi đã phát ngày 14, quét lại vào ngày 14 hoặc các ngày sau trong cùng tháng -> trả 0 [NOT-SCHEDULE-0013] |
| 4 | **Mô tả kiểm thử** | Xác minh bộ lập lịch thông báo định kỳ hàng ngày/hàng tháng (`RecurringNotificationWorker`): Lịch MONTHLY sau khi đã phát ngày 14, quét lại vào ngày 14 hoặc các ngày sau trong cùng tháng -> trả 0. |
| 5 | **Môi trường kiểm thử** | Môi trường Worker QA cô lập với đồng hồ UTC cố định (`utcNow` truyền trực tiếp vào `RunOnceAsync`); NotificationDbContext riêng, spy SignalR/FCM/SMTP để đếm chính xác số thông báo phát ra theo từng kỳ `yyyyMMdd` / `yyyyMM` và cửa sổ nhắc hạn 3 ngày; không phụ thuộc đồng hồ hệ thống thực. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp lịch/người nhận: Schedule MONTHLY Day=14 đã có `LastTriggeredUtc=2026-12-14T02:30:00Z`. 2) Khởi tạo worker với `IServiceScopeFactory` test và gọi `RunOnceAsync` tại mốc UTC cố định: Quét lại lúc `2026-12-14T05:00:00Z`. 3) Ghi nhận giá trị số nguyên trả về (số thông báo phát thành công trong chu kỳ). 4) Truy vấn bảng `Notifications`, `NotificationSchedules`/`NotificationRecipients` và spy SignalR/FCM/SMTP: Kiểm tra số thông báo phát ra, `LastTriggeredUtc` và định dạng `EventKey`. 5) Gọi lại `RunOnceAsync` thêm lần nữa trong cùng kỳ/cửa sổ để xác nhận chống gửi trùng (idempotency = 0). |
| 7 | **Dữ liệu để kiểm thử** | Seed: Schedule MONTHLY Day=14 đã có `LastTriggeredUtc=2026-12-14T02:30:00Z`; Clock: `Quét lại lúc `2026-12-14T05:00:00Z``. |
| 8 | **Kết quả mong đợi** | `lastPeriodKey == '202612'` chặn gửi lặp trong suốt tháng 12/2026. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: RecurringNotificationWorker (ExecuteAsync/RunOnceAsync/ResolveDuePeriodKey); NotificationApplicationService.DispatchScheduleAsync. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 14. NOT-SCHEDULE-0014 — RecurringNotificationWorker — Lịch MONTHLY bước sang tháng kế tiếp (14/01/2027) -> phát kỳ mới `202701` [NOT-SCHEDULE-0014]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 14 |
| 2 | **ID/Mã kiểm thử** | NOT-SCHEDULE-0014 |
| 3 | **Tên kiểm thử** | RecurringNotificationWorker — Lịch MONTHLY bước sang tháng kế tiếp (14/01/2027) -> phát kỳ mới `202701` [NOT-SCHEDULE-0014] |
| 4 | **Mô tả kiểm thử** | Xác minh bộ lập lịch thông báo định kỳ hàng ngày/hàng tháng (`RecurringNotificationWorker`): Lịch MONTHLY bước sang tháng kế tiếp (14/01/2027) -> phát kỳ mới `202701`. |
| 5 | **Môi trường kiểm thử** | Môi trường Worker QA cô lập với đồng hồ UTC cố định (`utcNow` truyền trực tiếp vào `RunOnceAsync`); NotificationDbContext riêng, spy SignalR/FCM/SMTP để đếm chính xác số thông báo phát ra theo từng kỳ `yyyyMMdd` / `yyyyMM` và cửa sổ nhắc hạn 3 ngày; không phụ thuộc đồng hồ hệ thống thực. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp lịch/người nhận: Đã chạy kỳ `202612`. 2) Khởi tạo worker với `IServiceScopeFactory` test và gọi `RunOnceAsync` tại mốc UTC cố định: utcNow = 2027-01-14T02:30:00Z. 3) Ghi nhận giá trị số nguyên trả về (số thông báo phát thành công trong chu kỳ). 4) Truy vấn bảng `Notifications`, `NotificationSchedules`/`NotificationRecipients` và spy SignalR/FCM/SMTP: Kiểm tra số thông báo phát ra, `LastTriggeredUtc` và định dạng `EventKey`. 5) Gọi lại `RunOnceAsync` thêm lần nữa trong cùng kỳ/cửa sổ để xác nhận chống gửi trùng (idempotency = 0). |
| 7 | **Dữ liệu để kiểm thử** | Seed: Đã chạy kỳ `202612`; Clock: `utcNow = 2027-01-14T02:30:00Z`. |
| 8 | **Kết quả mong đợi** | Phát thành công cho kỳ `202701`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: RecurringNotificationWorker (ExecuteAsync/RunOnceAsync/ResolveDuePeriodKey); NotificationApplicationService.DispatchScheduleAsync. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 15. NOT-SCHEDULE-0015 — RecurringNotificationWorker — Kẹp ngày cuối tháng (`Math.Clamp`): `DayOfMonth = 31` vào tháng 31 ngày (tháng 12) chỉ chạy ngày 31, KHÔNG chạy ngày 30 [NOT-SCHEDULE-0015]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 15 |
| 2 | **ID/Mã kiểm thử** | NOT-SCHEDULE-0015 |
| 3 | **Tên kiểm thử** | RecurringNotificationWorker — Kẹp ngày cuối tháng (`Math.Clamp`): `DayOfMonth = 31` vào tháng 31 ngày (tháng 12) chỉ chạy ngày 31, KHÔNG chạy ngày 30 [NOT-SCHEDULE-0015] |
| 4 | **Mô tả kiểm thử** | Xác minh bộ lập lịch thông báo định kỳ hàng ngày/hàng tháng (`RecurringNotificationWorker`): Kẹp ngày cuối tháng (`Math.Clamp`): `DayOfMonth = 31` vào tháng 31 ngày (tháng 12) chỉ chạy ngày 31, KHÔNG chạy ngày 30. |
| 5 | **Môi trường kiểm thử** | Môi trường Worker QA cô lập với đồng hồ UTC cố định (`utcNow` truyền trực tiếp vào `RunOnceAsync`); NotificationDbContext riêng, spy SignalR/FCM/SMTP để đếm chính xác số thông báo phát ra theo từng kỳ `yyyyMMdd` / `yyyyMM` và cửa sổ nhắc hạn 3 ngày; không phụ thuộc đồng hồ hệ thống thực. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp lịch/người nhận: Schedule MONTHLY Day=31, 09:00 UTC. 2) Khởi tạo worker với `IServiceScopeFactory` test và gọi `RunOnceAsync` tại mốc UTC cố định: Thử ngày `2026-12-30T09:00Z` rồi `2026-12-31T09:00Z`. 3) Ghi nhận giá trị số nguyên trả về (số thông báo phát thành công trong chu kỳ). 4) Truy vấn bảng `Notifications`, `NotificationSchedules`/`NotificationRecipients` và spy SignalR/FCM/SMTP: Kiểm tra số thông báo phát ra, `LastTriggeredUtc` và định dạng `EventKey`. 5) Gọi lại `RunOnceAsync` thêm lần nữa trong cùng kỳ/cửa sổ để xác nhận chống gửi trùng (idempotency = 0). |
| 7 | **Dữ liệu để kiểm thử** | Seed: Schedule MONTHLY Day=31, 09:00 UTC; Clock: `Thử ngày `2026-12-30T09:00Z` rồi `2026-12-31T09:00Z``. |
| 8 | **Kết quả mong đợi** | Ngày 30/12 trả `0`; ngày 31/12 phát đúng 1 lần (`targetDay=31`). |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: RecurringNotificationWorker (ExecuteAsync/RunOnceAsync/ResolveDuePeriodKey); NotificationApplicationService.DispatchScheduleAsync. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 16. NOT-SCHEDULE-0016 — RecurringNotificationWorker — Kẹp ngày tháng 30 ngày: `DayOfMonth = 31` vào tháng 4 (30 ngày) tự động co về chạy vào ngày 30/04 [NOT-SCHEDULE-0016]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 16 |
| 2 | **ID/Mã kiểm thử** | NOT-SCHEDULE-0016 |
| 3 | **Tên kiểm thử** | RecurringNotificationWorker — Kẹp ngày tháng 30 ngày: `DayOfMonth = 31` vào tháng 4 (30 ngày) tự động co về chạy vào ngày 30/04 [NOT-SCHEDULE-0016] |
| 4 | **Mô tả kiểm thử** | Xác minh bộ lập lịch thông báo định kỳ hàng ngày/hàng tháng (`RecurringNotificationWorker`): Kẹp ngày tháng 30 ngày: `DayOfMonth = 31` vào tháng 4 (30 ngày) tự động co về chạy vào ngày 30/04. |
| 5 | **Môi trường kiểm thử** | Môi trường Worker QA cô lập với đồng hồ UTC cố định (`utcNow` truyền trực tiếp vào `RunOnceAsync`); NotificationDbContext riêng, spy SignalR/FCM/SMTP để đếm chính xác số thông báo phát ra theo từng kỳ `yyyyMMdd` / `yyyyMM` và cửa sổ nhắc hạn 3 ngày; không phụ thuộc đồng hồ hệ thống thực. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp lịch/người nhận: Schedule MONTHLY Day=31, 09:00 UTC. 2) Khởi tạo worker với `IServiceScopeFactory` test và gọi `RunOnceAsync` tại mốc UTC cố định: utcNow = 2026-04-30T09:00:00Z. 3) Ghi nhận giá trị số nguyên trả về (số thông báo phát thành công trong chu kỳ). 4) Truy vấn bảng `Notifications`, `NotificationSchedules`/`NotificationRecipients` và spy SignalR/FCM/SMTP: Kiểm tra số thông báo phát ra, `LastTriggeredUtc` và định dạng `EventKey`. 5) Gọi lại `RunOnceAsync` thêm lần nữa trong cùng kỳ/cửa sổ để xác nhận chống gửi trùng (idempotency = 0). |
| 7 | **Dữ liệu để kiểm thử** | Seed: Schedule MONTHLY Day=31, 09:00 UTC; Clock: `utcNow = 2026-04-30T09:00:00Z`. |
| 8 | **Kết quả mong đợi** | `DaysInMonth(2026, 4) == 30` -> `targetDay` clamp về `30` -> phát thành công vào ngày 30/04 (`periodKey='202604'`). |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: RecurringNotificationWorker (ExecuteAsync/RunOnceAsync/ResolveDuePeriodKey); NotificationApplicationService.DispatchScheduleAsync. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 17. NOT-SCHEDULE-0017 — RecurringNotificationWorker — Kẹp ngày tháng 2 năm không nhuận: `DayOfMonth = 31` vào tháng 02/2026 (28 ngày) tự động chạy ngày 28/02 [NOT-SCHEDULE-0017]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 17 |
| 2 | **ID/Mã kiểm thử** | NOT-SCHEDULE-0017 |
| 3 | **Tên kiểm thử** | RecurringNotificationWorker — Kẹp ngày tháng 2 năm không nhuận: `DayOfMonth = 31` vào tháng 02/2026 (28 ngày) tự động chạy ngày 28/02 [NOT-SCHEDULE-0017] |
| 4 | **Mô tả kiểm thử** | Xác minh bộ lập lịch thông báo định kỳ hàng ngày/hàng tháng (`RecurringNotificationWorker`): Kẹp ngày tháng 2 năm không nhuận: `DayOfMonth = 31` vào tháng 02/2026 (28 ngày) tự động chạy ngày 28/02. |
| 5 | **Môi trường kiểm thử** | Môi trường Worker QA cô lập với đồng hồ UTC cố định (`utcNow` truyền trực tiếp vào `RunOnceAsync`); NotificationDbContext riêng, spy SignalR/FCM/SMTP để đếm chính xác số thông báo phát ra theo từng kỳ `yyyyMMdd` / `yyyyMM` và cửa sổ nhắc hạn 3 ngày; không phụ thuộc đồng hồ hệ thống thực. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp lịch/người nhận: Schedule MONTHLY Day=31, 09:00 UTC. 2) Khởi tạo worker với `IServiceScopeFactory` test và gọi `RunOnceAsync` tại mốc UTC cố định: utcNow = 2026-02-28T09:00:00Z. 3) Ghi nhận giá trị số nguyên trả về (số thông báo phát thành công trong chu kỳ). 4) Truy vấn bảng `Notifications`, `NotificationSchedules`/`NotificationRecipients` và spy SignalR/FCM/SMTP: Kiểm tra số thông báo phát ra, `LastTriggeredUtc` và định dạng `EventKey`. 5) Gọi lại `RunOnceAsync` thêm lần nữa trong cùng kỳ/cửa sổ để xác nhận chống gửi trùng (idempotency = 0). |
| 7 | **Dữ liệu để kiểm thử** | Seed: Schedule MONTHLY Day=31, 09:00 UTC; Clock: `utcNow = 2026-02-28T09:00:00Z`. |
| 8 | **Kết quả mong đợi** | `DaysInMonth(2026, 2) == 28` -> `targetDay == 28` -> phát thành công kỳ `202602`, không bị bỏ lỡ tháng 2! |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: RecurringNotificationWorker (ExecuteAsync/RunOnceAsync/ResolveDuePeriodKey); NotificationApplicationService.DispatchScheduleAsync. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 18. NOT-SCHEDULE-0018 — RecurringNotificationWorker — Kẹp ngày tháng 2 năm nhuận: `DayOfMonth = 31` vào tháng 02/2028 (29 ngày) KHÔNG chạy ngày 28 mà chạy đúng ngày 29/02 [NOT-SCHEDULE-0018]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 18 |
| 2 | **ID/Mã kiểm thử** | NOT-SCHEDULE-0018 |
| 3 | **Tên kiểm thử** | RecurringNotificationWorker — Kẹp ngày tháng 2 năm nhuận: `DayOfMonth = 31` vào tháng 02/2028 (29 ngày) KHÔNG chạy ngày 28 mà chạy đúng ngày 29/02 [NOT-SCHEDULE-0018] |
| 4 | **Mô tả kiểm thử** | Xác minh bộ lập lịch thông báo định kỳ hàng ngày/hàng tháng (`RecurringNotificationWorker`): Kẹp ngày tháng 2 năm nhuận: `DayOfMonth = 31` vào tháng 02/2028 (29 ngày) KHÔNG chạy ngày 28 mà chạy đúng ngày 29/02. |
| 5 | **Môi trường kiểm thử** | Môi trường Worker QA cô lập với đồng hồ UTC cố định (`utcNow` truyền trực tiếp vào `RunOnceAsync`); NotificationDbContext riêng, spy SignalR/FCM/SMTP để đếm chính xác số thông báo phát ra theo từng kỳ `yyyyMMdd` / `yyyyMM` và cửa sổ nhắc hạn 3 ngày; không phụ thuộc đồng hồ hệ thống thực. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp lịch/người nhận: Schedule MONTHLY Day=31, 09:00 UTC. 2) Khởi tạo worker với `IServiceScopeFactory` test và gọi `RunOnceAsync` tại mốc UTC cố định: Thử `2028-02-28T09:00Z` rồi `2028-02-29T09:00Z`. 3) Ghi nhận giá trị số nguyên trả về (số thông báo phát thành công trong chu kỳ). 4) Truy vấn bảng `Notifications`, `NotificationSchedules`/`NotificationRecipients` và spy SignalR/FCM/SMTP: Kiểm tra số thông báo phát ra, `LastTriggeredUtc` và định dạng `EventKey`. 5) Gọi lại `RunOnceAsync` thêm lần nữa trong cùng kỳ/cửa sổ để xác nhận chống gửi trùng (idempotency = 0). |
| 7 | **Dữ liệu để kiểm thử** | Seed: Schedule MONTHLY Day=31, 09:00 UTC; Clock: `Thử `2028-02-28T09:00Z` rồi `2028-02-29T09:00Z``. |
| 8 | **Kết quả mong đợi** | Ngày 28/02/2028 trả `0` (vì `targetDay=29`); ngày 29/02/2028 phát thành công kỳ `202802`! |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: RecurringNotificationWorker (ExecuteAsync/RunOnceAsync/ResolveDuePeriodKey); NotificationApplicationService.DispatchScheduleAsync. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 19. NOT-SCHEDULE-0019 — RecurringNotificationWorker — Kẹp ngày `DayOfMonth = 29` vào năm không nhuận (02/2026) co về ngày 28/02, sang năm nhuận (02/2028) chạy đúng 29/02 [NOT-SCHEDULE-0019]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 19 |
| 2 | **ID/Mã kiểm thử** | NOT-SCHEDULE-0019 |
| 3 | **Tên kiểm thử** | RecurringNotificationWorker — Kẹp ngày `DayOfMonth = 29` vào năm không nhuận (02/2026) co về ngày 28/02, sang năm nhuận (02/2028) chạy đúng 29/02 [NOT-SCHEDULE-0019] |
| 4 | **Mô tả kiểm thử** | Xác minh bộ lập lịch thông báo định kỳ hàng ngày/hàng tháng (`RecurringNotificationWorker`): Kẹp ngày `DayOfMonth = 29` vào năm không nhuận (02/2026) co về ngày 28/02, sang năm nhuận (02/2028) chạy đúng 29/02. |
| 5 | **Môi trường kiểm thử** | Môi trường Worker QA cô lập với đồng hồ UTC cố định (`utcNow` truyền trực tiếp vào `RunOnceAsync`); NotificationDbContext riêng, spy SignalR/FCM/SMTP để đếm chính xác số thông báo phát ra theo từng kỳ `yyyyMMdd` / `yyyyMM` và cửa sổ nhắc hạn 3 ngày; không phụ thuộc đồng hồ hệ thống thực. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp lịch/người nhận: Schedule MONTHLY Day=29, 09:00 UTC. 2) Khởi tạo worker với `IServiceScopeFactory` test và gọi `RunOnceAsync` tại mốc UTC cố định: Chạy ở `2026-02-28` và `2028-02-29`. 3) Ghi nhận giá trị số nguyên trả về (số thông báo phát thành công trong chu kỳ). 4) Truy vấn bảng `Notifications`, `NotificationSchedules`/`NotificationRecipients` và spy SignalR/FCM/SMTP: Kiểm tra số thông báo phát ra, `LastTriggeredUtc` và định dạng `EventKey`. 5) Gọi lại `RunOnceAsync` thêm lần nữa trong cùng kỳ/cửa sổ để xác nhận chống gửi trùng (idempotency = 0). |
| 7 | **Dữ liệu để kiểm thử** | Seed: Schedule MONTHLY Day=29, 09:00 UTC; Clock: `Chạy ở `2026-02-28` và `2028-02-29``. |
| 8 | **Kết quả mong đợi** | Cả hai năm đều phát đúng ngày cuối cùng hợp lệ của tháng 2. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: RecurringNotificationWorker (ExecuteAsync/RunOnceAsync/ResolveDuePeriodKey); NotificationApplicationService.DispatchScheduleAsync. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 20. NOT-SCHEDULE-0020 — RecurringNotificationWorker — Dữ liệu DB cũ có `Frequency='MONTHLY'` nhưng `DayOfMonth = null` -> fallback an toàn về ngày mồng 1 đầu tháng [NOT-SCHEDULE-0020]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 20 |
| 2 | **ID/Mã kiểm thử** | NOT-SCHEDULE-0020 |
| 3 | **Tên kiểm thử** | RecurringNotificationWorker — Dữ liệu DB cũ có `Frequency='MONTHLY'` nhưng `DayOfMonth = null` -> fallback an toàn về ngày mồng 1 đầu tháng [NOT-SCHEDULE-0020] |
| 4 | **Mô tả kiểm thử** | Xác minh bộ lập lịch thông báo định kỳ hàng ngày/hàng tháng (`RecurringNotificationWorker`): Dữ liệu DB cũ có `Frequency='MONTHLY'` nhưng `DayOfMonth = null` -> fallback an toàn về ngày mồng 1 đầu tháng. |
| 5 | **Môi trường kiểm thử** | Môi trường Worker QA cô lập với đồng hồ UTC cố định (`utcNow` truyền trực tiếp vào `RunOnceAsync`); NotificationDbContext riêng, spy SignalR/FCM/SMTP để đếm chính xác số thông báo phát ra theo từng kỳ `yyyyMMdd` / `yyyyMM` và cửa sổ nhắc hạn 3 ngày; không phụ thuộc đồng hồ hệ thống thực. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp lịch/người nhận: Seed trực tiếp vào SQL Schedule MONTHLY có `DayOfMonth=null`, 09:00 UTC. 2) Khởi tạo worker với `IServiceScopeFactory` test và gọi `RunOnceAsync` tại mốc UTC cố định: utcNow = 2026-12-01T09:00:00Z. 3) Ghi nhận giá trị số nguyên trả về (số thông báo phát thành công trong chu kỳ). 4) Truy vấn bảng `Notifications`, `NotificationSchedules`/`NotificationRecipients` và spy SignalR/FCM/SMTP: Kiểm tra số thông báo phát ra, `LastTriggeredUtc` và định dạng `EventKey`. 5) Gọi lại `RunOnceAsync` thêm lần nữa trong cùng kỳ/cửa sổ để xác nhận chống gửi trùng (idempotency = 0). |
| 7 | **Dữ liệu để kiểm thử** | Seed: Seed trực tiếp vào SQL Schedule MONTHLY có `DayOfMonth=null`, 09:00 UTC; Clock: `utcNow = 2026-12-01T09:00:00Z`. |
| 8 | **Kết quả mong đợi** | `schedule.DayOfMonth ?? 1` chọn ngày `1` -> phát thành công không lỗi NullReference. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: RecurringNotificationWorker (ExecuteAsync/RunOnceAsync/ResolveDuePeriodKey); NotificationApplicationService.DispatchScheduleAsync. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 21. NOT-SCHEDULE-0021 — RecurringNotificationWorker — Nhiều lịch cùng tới hạn trong một chu kỳ quét (1 DAILY + 1 MONTHLY) -> cộng tổng `totalDispatched` chính xác [NOT-SCHEDULE-0021]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 21 |
| 2 | **ID/Mã kiểm thử** | NOT-SCHEDULE-0021 |
| 3 | **Tên kiểm thử** | RecurringNotificationWorker — Nhiều lịch cùng tới hạn trong một chu kỳ quét (1 DAILY + 1 MONTHLY) -> cộng tổng `totalDispatched` chính xác [NOT-SCHEDULE-0021] |
| 4 | **Mô tả kiểm thử** | Xác minh bộ lập lịch thông báo định kỳ hàng ngày/hàng tháng (`RecurringNotificationWorker`): Nhiều lịch cùng tới hạn trong một chu kỳ quét (1 DAILY + 1 MONTHLY) -> cộng tổng `totalDispatched` chính xác. |
| 5 | **Môi trường kiểm thử** | Môi trường Worker QA cô lập với đồng hồ UTC cố định (`utcNow` truyền trực tiếp vào `RunOnceAsync`); NotificationDbContext riêng, spy SignalR/FCM/SMTP để đếm chính xác số thông báo phát ra theo từng kỳ `yyyyMMdd` / `yyyyMM` và cửa sổ nhắc hạn 3 ngày; không phụ thuộc đồng hồ hệ thống thực. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp lịch/người nhận: Seed 1 lịch DAILY (Audience ALL: 3 người) và 1 lịch MONTHLY (Audience VIP: 1 người) cùng tới hạn. 2) Khởi tạo worker với `IServiceScopeFactory` test và gọi `RunOnceAsync` tại mốc UTC cố định: Gọi `RunOnceAsync` 1 lần. 3) Ghi nhận giá trị số nguyên trả về (số thông báo phát thành công trong chu kỳ). 4) Truy vấn bảng `Notifications`, `NotificationSchedules`/`NotificationRecipients` và spy SignalR/FCM/SMTP: Kiểm tra số thông báo phát ra, `LastTriggeredUtc` và định dạng `EventKey`. 5) Gọi lại `RunOnceAsync` thêm lần nữa trong cùng kỳ/cửa sổ để xác nhận chống gửi trùng (idempotency = 0). |
| 7 | **Dữ liệu để kiểm thử** | Seed: Seed 1 lịch DAILY (Audience ALL: 3 người) và 1 lịch MONTHLY (Audience VIP: 1 người) cùng tới hạn; Clock: `Gọi `RunOnceAsync` 1 lần`. |
| 8 | **Kết quả mong đợi** | Cả 2 lịch đều được phát; `RunOnceAsync` trả `totalDispatched = 4`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: RecurringNotificationWorker (ExecuteAsync/RunOnceAsync/ResolveDuePeriodKey); NotificationApplicationService.DispatchScheduleAsync. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 22. NOT-SCHEDULE-0022 — RecurringNotificationWorker — Một lịch tới hạn nhưng có 0 người nhận đủ điều kiện không làm ngắt các lịch hợp lệ đứng sau [NOT-SCHEDULE-0022]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 22 |
| 2 | **ID/Mã kiểm thử** | NOT-SCHEDULE-0022 |
| 3 | **Tên kiểm thử** | RecurringNotificationWorker — Một lịch tới hạn nhưng có 0 người nhận đủ điều kiện không làm ngắt các lịch hợp lệ đứng sau [NOT-SCHEDULE-0022] |
| 4 | **Mô tả kiểm thử** | Xác minh bộ lập lịch thông báo định kỳ hàng ngày/hàng tháng (`RecurringNotificationWorker`): Một lịch tới hạn nhưng có 0 người nhận đủ điều kiện không làm ngắt các lịch hợp lệ đứng sau. |
| 5 | **Môi trường kiểm thử** | Môi trường Worker QA cô lập với đồng hồ UTC cố định (`utcNow` truyền trực tiếp vào `RunOnceAsync`); NotificationDbContext riêng, spy SignalR/FCM/SMTP để đếm chính xác số thông báo phát ra theo từng kỳ `yyyyMMdd` / `yyyyMM` và cửa sổ nhắc hạn 3 ngày; không phụ thuộc đồng hồ hệ thống thực. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp lịch/người nhận: Schedule 1 (`Audience='VIP'`, 0 VIP trong DB) và Schedule 2 (`Audience='FREE'`, 2 FREE trong DB) cùng tới hạn. 2) Khởi tạo worker với `IServiceScopeFactory` test và gọi `RunOnceAsync` tại mốc UTC cố định: Gọi `RunOnceAsync`. 3) Ghi nhận giá trị số nguyên trả về (số thông báo phát thành công trong chu kỳ). 4) Truy vấn bảng `Notifications`, `NotificationSchedules`/`NotificationRecipients` và spy SignalR/FCM/SMTP: Kiểm tra số thông báo phát ra, `LastTriggeredUtc` và định dạng `EventKey`. 5) Gọi lại `RunOnceAsync` thêm lần nữa trong cùng kỳ/cửa sổ để xác nhận chống gửi trùng (idempotency = 0). |
| 7 | **Dữ liệu để kiểm thử** | Seed: Schedule 1 (`Audience='VIP'`, 0 VIP trong DB) và Schedule 2 (`Audience='FREE'`, 2 FREE trong DB) cùng tới hạn; Clock: `Gọi `RunOnceAsync``. |
| 8 | **Kết quả mong đợi** | Schedule 1 trả `Fail('No eligible recipients...')` nhưng vòng lặp vẫn chạy tiếp Schedule 2 và trả `totalDispatched = 2`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: RecurringNotificationWorker (ExecuteAsync/RunOnceAsync/ResolveDuePeriodKey); NotificationApplicationService.DispatchScheduleAsync. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 23. NOT-SCHEDULE-0023 — RecurringNotificationWorker — Lớp bảo vệ kép bằng `EventKey`: gọi trực tiếp `DispatchScheduleAsync` 2 lần với cùng `periodKey` không tạo bản ghi trùng [NOT-SCHEDULE-0023]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 23 |
| 2 | **ID/Mã kiểm thử** | NOT-SCHEDULE-0023 |
| 3 | **Tên kiểm thử** | RecurringNotificationWorker — Lớp bảo vệ kép bằng `EventKey`: gọi trực tiếp `DispatchScheduleAsync` 2 lần với cùng `periodKey` không tạo bản ghi trùng [NOT-SCHEDULE-0023] |
| 4 | **Mô tả kiểm thử** | Xác minh bộ lập lịch thông báo định kỳ hàng ngày/hàng tháng (`RecurringNotificationWorker`): Lớp bảo vệ kép bằng `EventKey`: gọi trực tiếp `DispatchScheduleAsync` 2 lần với cùng `periodKey` không tạo bản ghi trùng. |
| 5 | **Môi trường kiểm thử** | Môi trường Worker QA cô lập với đồng hồ UTC cố định (`utcNow` truyền trực tiếp vào `RunOnceAsync`); NotificationDbContext riêng, spy SignalR/FCM/SMTP để đếm chính xác số thông báo phát ra theo từng kỳ `yyyyMMdd` / `yyyyMM` và cửa sổ nhắc hạn 3 ngày; không phụ thuộc đồng hồ hệ thống thực. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp lịch/người nhận: ScheduleId=1, 2 recipients; gọi `DispatchScheduleAsync(1, '20261219', now)` 2 lần. 2) Khởi tạo worker với `IServiceScopeFactory` test và gọi `RunOnceAsync` tại mốc UTC cố định: Kiểm tra kết quả lần 2. 3) Ghi nhận giá trị số nguyên trả về (số thông báo phát thành công trong chu kỳ). 4) Truy vấn bảng `Notifications`, `NotificationSchedules`/`NotificationRecipients` và spy SignalR/FCM/SMTP: Kiểm tra số thông báo phát ra, `LastTriggeredUtc` và định dạng `EventKey`. 5) Gọi lại `RunOnceAsync` thêm lần nữa trong cùng kỳ/cửa sổ để xác nhận chống gửi trùng (idempotency = 0). |
| 7 | **Dữ liệu để kiểm thử** | Seed: ScheduleId=1, 2 recipients; gọi `DispatchScheduleAsync(1, '20261219', now)` 2 lần; Clock: `Kiểm tra kết quả lần 2`. |
| 8 | **Kết quả mong đợi** | Lần 1 gửi 2 người; lần 2 lọc `existingKeys` thấy cả 2 đã tồn tại nên `additions.Count == 0`, trả `RecipientCount = 0` và 0 email gửi lặp! |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: RecurringNotificationWorker (ExecuteAsync/RunOnceAsync/ResolveDuePeriodKey); NotificationApplicationService.DispatchScheduleAsync. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 24. NOT-SCHEDULE-0024 — RecurringNotificationWorker — Nếu có thành viên mới gia nhập giữa kỳ và `DispatchScheduleAsync` được gọi lại cùng `periodKey` -> chỉ gửi bổ sung cho người mới [NOT-SCHEDULE-0024]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 24 |
| 2 | **ID/Mã kiểm thử** | NOT-SCHEDULE-0024 |
| 3 | **Tên kiểm thử** | RecurringNotificationWorker — Nếu có thành viên mới gia nhập giữa kỳ và `DispatchScheduleAsync` được gọi lại cùng `periodKey` -> chỉ gửi bổ sung cho người mới [NOT-SCHEDULE-0024] |
| 4 | **Mô tả kiểm thử** | Xác minh bộ lập lịch thông báo định kỳ hàng ngày/hàng tháng (`RecurringNotificationWorker`): Nếu có thành viên mới gia nhập giữa kỳ và `DispatchScheduleAsync` được gọi lại cùng `periodKey` -> chỉ gửi bổ sung cho người mới. |
| 5 | **Môi trường kiểm thử** | Môi trường Worker QA cô lập với đồng hồ UTC cố định (`utcNow` truyền trực tiếp vào `RunOnceAsync`); NotificationDbContext riêng, spy SignalR/FCM/SMTP để đếm chính xác số thông báo phát ra theo từng kỳ `yyyyMMdd` / `yyyyMM` và cửa sổ nhắc hạn 3 ngày; không phụ thuộc đồng hồ hệ thống thực. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp lịch/người nhận: Lần 1 gửi cho User 1, 2 với kỳ `'20261219'`; thêm User 3 mới; gọi lại `DispatchScheduleAsync(1, '20261219', now)`. 2) Khởi tạo worker với `IServiceScopeFactory` test và gọi `RunOnceAsync` tại mốc UTC cố định: Kiểm tra người nhận. 3) Ghi nhận giá trị số nguyên trả về (số thông báo phát thành công trong chu kỳ). 4) Truy vấn bảng `Notifications`, `NotificationSchedules`/`NotificationRecipients` và spy SignalR/FCM/SMTP: Kiểm tra số thông báo phát ra, `LastTriggeredUtc` và định dạng `EventKey`. 5) Gọi lại `RunOnceAsync` thêm lần nữa trong cùng kỳ/cửa sổ để xác nhận chống gửi trùng (idempotency = 0). |
| 7 | **Dữ liệu để kiểm thử** | Seed: Lần 1 gửi cho User 1, 2 với kỳ `'20261219'`; thêm User 3 mới; gọi lại `DispatchScheduleAsync(1, '20261219', now)`; Clock: `Kiểm tra người nhận`. |
| 8 | **Kết quả mong đợi** | User 1, 2 được bỏ qua nhờ `existingKeys`; chỉ riêng User 3 nhận 1 thông báo và 1 email (`RecipientCount = 1`). |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: RecurringNotificationWorker (ExecuteAsync/RunOnceAsync/ResolveDuePeriodKey); NotificationApplicationService.DispatchScheduleAsync. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 25. NOT-SCHEDULE-0025 — RecurringNotificationWorker — Cấu hình `Notifications:RecurringCheckIntervalSeconds` tùy chỉnh (>0) và fallback về 1 phút khi cấu hình <= 0 hoặc thiếu [NOT-SCHEDULE-0025]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 25 |
| 2 | **ID/Mã kiểm thử** | NOT-SCHEDULE-0025 |
| 3 | **Tên kiểm thử** | RecurringNotificationWorker — Cấu hình `Notifications:RecurringCheckIntervalSeconds` tùy chỉnh (>0) và fallback về 1 phút khi cấu hình <= 0 hoặc thiếu [NOT-SCHEDULE-0025] |
| 4 | **Mô tả kiểm thử** | Xác minh bộ lập lịch thông báo định kỳ hàng ngày/hàng tháng (`RecurringNotificationWorker`): Cấu hình `Notifications:RecurringCheckIntervalSeconds` tùy chỉnh (>0) và fallback về 1 phút khi cấu hình <= 0 hoặc thiếu. |
| 5 | **Môi trường kiểm thử** | Môi trường Worker QA cô lập với đồng hồ UTC cố định (`utcNow` truyền trực tiếp vào `RunOnceAsync`); NotificationDbContext riêng, spy SignalR/FCM/SMTP để đếm chính xác số thông báo phát ra theo từng kỳ `yyyyMMdd` / `yyyyMM` và cửa sổ nhắc hạn 3 ngày; không phụ thuộc đồng hồ hệ thống thực. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp lịch/người nhận: Thử `RecurringCheckIntervalSeconds=30`, `0`, `-10` và `null`. 2) Khởi tạo worker với `IServiceScopeFactory` test và gọi `RunOnceAsync` tại mốc UTC cố định: Khởi tạo chu kỳ delay của `RecurringNotificationWorker`. 3) Ghi nhận giá trị số nguyên trả về (số thông báo phát thành công trong chu kỳ). 4) Truy vấn bảng `Notifications`, `NotificationSchedules`/`NotificationRecipients` và spy SignalR/FCM/SMTP: Kiểm tra số thông báo phát ra, `LastTriggeredUtc` và định dạng `EventKey`. 5) Gọi lại `RunOnceAsync` thêm lần nữa trong cùng kỳ/cửa sổ để xác nhận chống gửi trùng (idempotency = 0). |
| 7 | **Dữ liệu để kiểm thử** | Seed: Thử `RecurringCheckIntervalSeconds=30`, `0`, `-10` và `null`; Clock: `Khởi tạo chu kỳ delay của `RecurringNotificationWorker``. |
| 8 | **Kết quả mong đợi** | Giá trị `30` dùng 30 giây; các giá trị `0`, `-10`, `null` đều dùng `DefaultInterval = 1 phút` an toàn. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: RecurringNotificationWorker (ExecuteAsync/RunOnceAsync/ResolveDuePeriodKey); NotificationApplicationService.DispatchScheduleAsync. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 26. NOT-SCHEDULE-0026 — RecurringNotificationWorker — Biên sớm 1 phút (UTC+0, 08:00, Audience=ALL) tại `2026-12-19T07:59:00Z` -> chưa kích hoạt [NOT-SCHEDULE-0026]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 26 |
| 2 | **ID/Mã kiểm thử** | NOT-SCHEDULE-0026 |
| 3 | **Tên kiểm thử** | RecurringNotificationWorker — Biên sớm 1 phút (UTC+0, 08:00, Audience=ALL) tại `2026-12-19T07:59:00Z` -> chưa kích hoạt [NOT-SCHEDULE-0026] |
| 4 | **Mô tả kiểm thử** | Xác minh bộ lập lịch thông báo định kỳ hàng ngày/hàng tháng (`RecurringNotificationWorker`): Biên sớm 1 phút (UTC+0, 08:00, Audience=ALL) tại `2026-12-19T07:59:00Z` -> chưa kích hoạt. |
| 5 | **Môi trường kiểm thử** | Môi trường Worker QA cô lập với đồng hồ UTC cố định (`utcNow` truyền trực tiếp vào `RunOnceAsync`); NotificationDbContext riêng, spy SignalR/FCM/SMTP để đếm chính xác số thông báo phát ra theo từng kỳ `yyyyMMdd` / `yyyyMM` và cửa sổ nhắc hạn 3 ngày; không phụ thuộc đồng hồ hệ thống thực. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp lịch/người nhận: Schedule DAILY 08:00 offset=0, Audience='ALL', IsEnabled=true; seed đủ VIP & FREE. 2) Khởi tạo worker với `IServiceScopeFactory` test và gọi `RunOnceAsync` tại mốc UTC cố định: utcNow = 2026-12-19T07:59:00Z. 3) Ghi nhận giá trị số nguyên trả về (số thông báo phát thành công trong chu kỳ). 4) Truy vấn bảng `Notifications`, `NotificationSchedules`/`NotificationRecipients` và spy SignalR/FCM/SMTP: Kiểm tra số thông báo phát ra, `LastTriggeredUtc` và định dạng `EventKey`. 5) Gọi lại `RunOnceAsync` thêm lần nữa trong cùng kỳ/cửa sổ để xác nhận chống gửi trùng (idempotency = 0). |
| 7 | **Dữ liệu để kiểm thử** | Seed: Schedule DAILY 08:00 offset=0, Audience='ALL', IsEnabled=true; seed đủ VIP & FREE; Clock: `utcNow = 2026-12-19T07:59:00Z`. |
| 8 | **Kết quả mong đợi** | Chưa tới giờ hẹn địa phương (`hasReachedTimeOfDay == false`) -> `RunOnceAsync` trả `0`, 0 bản ghi DB. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: RecurringNotificationWorker (ExecuteAsync/RunOnceAsync/ResolveDuePeriodKey); NotificationApplicationService.DispatchScheduleAsync. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 27. NOT-SCHEDULE-0027 — RecurringNotificationWorker — Biên đúng phút hẹn (UTC+0, 08:00, Audience=ALL, SendEmail=false) tại `2026-12-19T08:00:00Z` [NOT-SCHEDULE-0027]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 27 |
| 2 | **ID/Mã kiểm thử** | NOT-SCHEDULE-0027 |
| 3 | **Tên kiểm thử** | RecurringNotificationWorker — Biên đúng phút hẹn (UTC+0, 08:00, Audience=ALL, SendEmail=false) tại `2026-12-19T08:00:00Z` [NOT-SCHEDULE-0027] |
| 4 | **Mô tả kiểm thử** | Xác minh bộ lập lịch thông báo định kỳ hàng ngày/hàng tháng (`RecurringNotificationWorker`): Biên đúng phút hẹn (UTC+0, 08:00, Audience=ALL, SendEmail=false) tại `2026-12-19T08:00:00Z`. |
| 5 | **Môi trường kiểm thử** | Môi trường Worker QA cô lập với đồng hồ UTC cố định (`utcNow` truyền trực tiếp vào `RunOnceAsync`); NotificationDbContext riêng, spy SignalR/FCM/SMTP để đếm chính xác số thông báo phát ra theo từng kỳ `yyyyMMdd` / `yyyyMM` và cửa sổ nhắc hạn 3 ngày; không phụ thuộc đồng hồ hệ thống thực. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp lịch/người nhận: Schedule DAILY 08:00 offset=0, Audience='ALL', SendEmail=false; seed 1 VIP + 1 FREE. 2) Khởi tạo worker với `IServiceScopeFactory` test và gọi `RunOnceAsync` tại mốc UTC cố định: utcNow = 2026-12-19T08:00:00Z. 3) Ghi nhận giá trị số nguyên trả về (số thông báo phát thành công trong chu kỳ). 4) Truy vấn bảng `Notifications`, `NotificationSchedules`/`NotificationRecipients` và spy SignalR/FCM/SMTP: Kiểm tra số thông báo phát ra, `LastTriggeredUtc` và định dạng `EventKey`. 5) Gọi lại `RunOnceAsync` thêm lần nữa trong cùng kỳ/cửa sổ để xác nhận chống gửi trùng (idempotency = 0). |
| 7 | **Dữ liệu để kiểm thử** | Seed: Schedule DAILY 08:00 offset=0, Audience='ALL', SendEmail=false; seed 1 VIP + 1 FREE; Clock: `utcNow = 2026-12-19T08:00:00Z`. |
| 8 | **Kết quả mong đợi** | Phát đúng cho tệp `ALL` (`2` người nhận), đẩy SignalR+FCM, `emailsSentCount=0`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: RecurringNotificationWorker (ExecuteAsync/RunOnceAsync/ResolveDuePeriodKey); NotificationApplicationService.DispatchScheduleAsync. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 28. NOT-SCHEDULE-0028 — RecurringNotificationWorker — Biên đúng phút hẹn (UTC+0, 08:00, Audience=ALL, SendEmail=true) tại `2026-12-19T08:00:00Z` [NOT-SCHEDULE-0028]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 28 |
| 2 | **ID/Mã kiểm thử** | NOT-SCHEDULE-0028 |
| 3 | **Tên kiểm thử** | RecurringNotificationWorker — Biên đúng phút hẹn (UTC+0, 08:00, Audience=ALL, SendEmail=true) tại `2026-12-19T08:00:00Z` [NOT-SCHEDULE-0028] |
| 4 | **Mô tả kiểm thử** | Xác minh bộ lập lịch thông báo định kỳ hàng ngày/hàng tháng (`RecurringNotificationWorker`): Biên đúng phút hẹn (UTC+0, 08:00, Audience=ALL, SendEmail=true) tại `2026-12-19T08:00:00Z`. |
| 5 | **Môi trường kiểm thử** | Môi trường Worker QA cô lập với đồng hồ UTC cố định (`utcNow` truyền trực tiếp vào `RunOnceAsync`); NotificationDbContext riêng, spy SignalR/FCM/SMTP để đếm chính xác số thông báo phát ra theo từng kỳ `yyyyMMdd` / `yyyyMM` và cửa sổ nhắc hạn 3 ngày; không phụ thuộc đồng hồ hệ thống thực. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp lịch/người nhận: Schedule DAILY 08:00 offset=0, Audience='ALL', SendEmail=true, SMTP bật; seed 1 VIP + 1 FREE. 2) Khởi tạo worker với `IServiceScopeFactory` test và gọi `RunOnceAsync` tại mốc UTC cố định: utcNow = 2026-12-19T08:00:00Z. 3) Ghi nhận giá trị số nguyên trả về (số thông báo phát thành công trong chu kỳ). 4) Truy vấn bảng `Notifications`, `NotificationSchedules`/`NotificationRecipients` và spy SignalR/FCM/SMTP: Kiểm tra số thông báo phát ra, `LastTriggeredUtc` và định dạng `EventKey`. 5) Gọi lại `RunOnceAsync` thêm lần nữa trong cùng kỳ/cửa sổ để xác nhận chống gửi trùng (idempotency = 0). |
| 7 | **Dữ liệu để kiểm thử** | Seed: Schedule DAILY 08:00 offset=0, Audience='ALL', SendEmail=true, SMTP bật; seed 1 VIP + 1 FREE; Clock: `utcNow = 2026-12-19T08:00:00Z`. |
| 8 | **Kết quả mong đợi** | Phát đúng cho tệp `ALL` qua cả In-App, SignalR, FCM lẫn SMTP Email; cập nhật `LastTriggeredUtc=2026-12-19T08:00:00Z`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: RecurringNotificationWorker (ExecuteAsync/RunOnceAsync/ResolveDuePeriodKey); NotificationApplicationService.DispatchScheduleAsync. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 29. NOT-SCHEDULE-0029 — RecurringNotificationWorker — Biên sớm 1 phút (UTC+0, 08:00, Audience=VIP) tại `2026-12-19T07:59:00Z` -> chưa kích hoạt [NOT-SCHEDULE-0029]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 29 |
| 2 | **ID/Mã kiểm thử** | NOT-SCHEDULE-0029 |
| 3 | **Tên kiểm thử** | RecurringNotificationWorker — Biên sớm 1 phút (UTC+0, 08:00, Audience=VIP) tại `2026-12-19T07:59:00Z` -> chưa kích hoạt [NOT-SCHEDULE-0029] |
| 4 | **Mô tả kiểm thử** | Xác minh bộ lập lịch thông báo định kỳ hàng ngày/hàng tháng (`RecurringNotificationWorker`): Biên sớm 1 phút (UTC+0, 08:00, Audience=VIP) tại `2026-12-19T07:59:00Z` -> chưa kích hoạt. |
| 5 | **Môi trường kiểm thử** | Môi trường Worker QA cô lập với đồng hồ UTC cố định (`utcNow` truyền trực tiếp vào `RunOnceAsync`); NotificationDbContext riêng, spy SignalR/FCM/SMTP để đếm chính xác số thông báo phát ra theo từng kỳ `yyyyMMdd` / `yyyyMM` và cửa sổ nhắc hạn 3 ngày; không phụ thuộc đồng hồ hệ thống thực. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp lịch/người nhận: Schedule DAILY 08:00 offset=0, Audience='VIP', IsEnabled=true; seed đủ VIP & FREE. 2) Khởi tạo worker với `IServiceScopeFactory` test và gọi `RunOnceAsync` tại mốc UTC cố định: utcNow = 2026-12-19T07:59:00Z. 3) Ghi nhận giá trị số nguyên trả về (số thông báo phát thành công trong chu kỳ). 4) Truy vấn bảng `Notifications`, `NotificationSchedules`/`NotificationRecipients` và spy SignalR/FCM/SMTP: Kiểm tra số thông báo phát ra, `LastTriggeredUtc` và định dạng `EventKey`. 5) Gọi lại `RunOnceAsync` thêm lần nữa trong cùng kỳ/cửa sổ để xác nhận chống gửi trùng (idempotency = 0). |
| 7 | **Dữ liệu để kiểm thử** | Seed: Schedule DAILY 08:00 offset=0, Audience='VIP', IsEnabled=true; seed đủ VIP & FREE; Clock: `utcNow = 2026-12-19T07:59:00Z`. |
| 8 | **Kết quả mong đợi** | Chưa tới giờ hẹn địa phương (`hasReachedTimeOfDay == false`) -> `RunOnceAsync` trả `0`, 0 bản ghi DB. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: RecurringNotificationWorker (ExecuteAsync/RunOnceAsync/ResolveDuePeriodKey); NotificationApplicationService.DispatchScheduleAsync. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 30. NOT-SCHEDULE-0030 — RecurringNotificationWorker — Biên đúng phút hẹn (UTC+0, 08:00, Audience=VIP, SendEmail=false) tại `2026-12-19T08:00:00Z` [NOT-SCHEDULE-0030]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 30 |
| 2 | **ID/Mã kiểm thử** | NOT-SCHEDULE-0030 |
| 3 | **Tên kiểm thử** | RecurringNotificationWorker — Biên đúng phút hẹn (UTC+0, 08:00, Audience=VIP, SendEmail=false) tại `2026-12-19T08:00:00Z` [NOT-SCHEDULE-0030] |
| 4 | **Mô tả kiểm thử** | Xác minh bộ lập lịch thông báo định kỳ hàng ngày/hàng tháng (`RecurringNotificationWorker`): Biên đúng phút hẹn (UTC+0, 08:00, Audience=VIP, SendEmail=false) tại `2026-12-19T08:00:00Z`. |
| 5 | **Môi trường kiểm thử** | Môi trường Worker QA cô lập với đồng hồ UTC cố định (`utcNow` truyền trực tiếp vào `RunOnceAsync`); NotificationDbContext riêng, spy SignalR/FCM/SMTP để đếm chính xác số thông báo phát ra theo từng kỳ `yyyyMMdd` / `yyyyMM` và cửa sổ nhắc hạn 3 ngày; không phụ thuộc đồng hồ hệ thống thực. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp lịch/người nhận: Schedule DAILY 08:00 offset=0, Audience='VIP', SendEmail=false; seed 1 VIP + 1 FREE. 2) Khởi tạo worker với `IServiceScopeFactory` test và gọi `RunOnceAsync` tại mốc UTC cố định: utcNow = 2026-12-19T08:00:00Z. 3) Ghi nhận giá trị số nguyên trả về (số thông báo phát thành công trong chu kỳ). 4) Truy vấn bảng `Notifications`, `NotificationSchedules`/`NotificationRecipients` và spy SignalR/FCM/SMTP: Kiểm tra số thông báo phát ra, `LastTriggeredUtc` và định dạng `EventKey`. 5) Gọi lại `RunOnceAsync` thêm lần nữa trong cùng kỳ/cửa sổ để xác nhận chống gửi trùng (idempotency = 0). |
| 7 | **Dữ liệu để kiểm thử** | Seed: Schedule DAILY 08:00 offset=0, Audience='VIP', SendEmail=false; seed 1 VIP + 1 FREE; Clock: `utcNow = 2026-12-19T08:00:00Z`. |
| 8 | **Kết quả mong đợi** | Phát đúng cho tệp `VIP` (`1` người nhận), đẩy SignalR+FCM, `emailsSentCount=0`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: RecurringNotificationWorker (ExecuteAsync/RunOnceAsync/ResolveDuePeriodKey); NotificationApplicationService.DispatchScheduleAsync. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 31. NOT-SCHEDULE-0031 — RecurringNotificationWorker — Biên đúng phút hẹn (UTC+0, 08:00, Audience=VIP, SendEmail=true) tại `2026-12-19T08:00:00Z` [NOT-SCHEDULE-0031]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 31 |
| 2 | **ID/Mã kiểm thử** | NOT-SCHEDULE-0031 |
| 3 | **Tên kiểm thử** | RecurringNotificationWorker — Biên đúng phút hẹn (UTC+0, 08:00, Audience=VIP, SendEmail=true) tại `2026-12-19T08:00:00Z` [NOT-SCHEDULE-0031] |
| 4 | **Mô tả kiểm thử** | Xác minh bộ lập lịch thông báo định kỳ hàng ngày/hàng tháng (`RecurringNotificationWorker`): Biên đúng phút hẹn (UTC+0, 08:00, Audience=VIP, SendEmail=true) tại `2026-12-19T08:00:00Z`. |
| 5 | **Môi trường kiểm thử** | Môi trường Worker QA cô lập với đồng hồ UTC cố định (`utcNow` truyền trực tiếp vào `RunOnceAsync`); NotificationDbContext riêng, spy SignalR/FCM/SMTP để đếm chính xác số thông báo phát ra theo từng kỳ `yyyyMMdd` / `yyyyMM` và cửa sổ nhắc hạn 3 ngày; không phụ thuộc đồng hồ hệ thống thực. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp lịch/người nhận: Schedule DAILY 08:00 offset=0, Audience='VIP', SendEmail=true, SMTP bật; seed 1 VIP + 1 FREE. 2) Khởi tạo worker với `IServiceScopeFactory` test và gọi `RunOnceAsync` tại mốc UTC cố định: utcNow = 2026-12-19T08:00:00Z. 3) Ghi nhận giá trị số nguyên trả về (số thông báo phát thành công trong chu kỳ). 4) Truy vấn bảng `Notifications`, `NotificationSchedules`/`NotificationRecipients` và spy SignalR/FCM/SMTP: Kiểm tra số thông báo phát ra, `LastTriggeredUtc` và định dạng `EventKey`. 5) Gọi lại `RunOnceAsync` thêm lần nữa trong cùng kỳ/cửa sổ để xác nhận chống gửi trùng (idempotency = 0). |
| 7 | **Dữ liệu để kiểm thử** | Seed: Schedule DAILY 08:00 offset=0, Audience='VIP', SendEmail=true, SMTP bật; seed 1 VIP + 1 FREE; Clock: `utcNow = 2026-12-19T08:00:00Z`. |
| 8 | **Kết quả mong đợi** | Phát đúng cho tệp `VIP` qua cả In-App, SignalR, FCM lẫn SMTP Email; cập nhật `LastTriggeredUtc=2026-12-19T08:00:00Z`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: RecurringNotificationWorker (ExecuteAsync/RunOnceAsync/ResolveDuePeriodKey); NotificationApplicationService.DispatchScheduleAsync. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 32. NOT-SCHEDULE-0032 — RecurringNotificationWorker — Biên sớm 1 phút (UTC+0, 08:00, Audience=FREE) tại `2026-12-19T07:59:00Z` -> chưa kích hoạt [NOT-SCHEDULE-0032]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 32 |
| 2 | **ID/Mã kiểm thử** | NOT-SCHEDULE-0032 |
| 3 | **Tên kiểm thử** | RecurringNotificationWorker — Biên sớm 1 phút (UTC+0, 08:00, Audience=FREE) tại `2026-12-19T07:59:00Z` -> chưa kích hoạt [NOT-SCHEDULE-0032] |
| 4 | **Mô tả kiểm thử** | Xác minh bộ lập lịch thông báo định kỳ hàng ngày/hàng tháng (`RecurringNotificationWorker`): Biên sớm 1 phút (UTC+0, 08:00, Audience=FREE) tại `2026-12-19T07:59:00Z` -> chưa kích hoạt. |
| 5 | **Môi trường kiểm thử** | Môi trường Worker QA cô lập với đồng hồ UTC cố định (`utcNow` truyền trực tiếp vào `RunOnceAsync`); NotificationDbContext riêng, spy SignalR/FCM/SMTP để đếm chính xác số thông báo phát ra theo từng kỳ `yyyyMMdd` / `yyyyMM` và cửa sổ nhắc hạn 3 ngày; không phụ thuộc đồng hồ hệ thống thực. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp lịch/người nhận: Schedule DAILY 08:00 offset=0, Audience='FREE', IsEnabled=true; seed đủ VIP & FREE. 2) Khởi tạo worker với `IServiceScopeFactory` test và gọi `RunOnceAsync` tại mốc UTC cố định: utcNow = 2026-12-19T07:59:00Z. 3) Ghi nhận giá trị số nguyên trả về (số thông báo phát thành công trong chu kỳ). 4) Truy vấn bảng `Notifications`, `NotificationSchedules`/`NotificationRecipients` và spy SignalR/FCM/SMTP: Kiểm tra số thông báo phát ra, `LastTriggeredUtc` và định dạng `EventKey`. 5) Gọi lại `RunOnceAsync` thêm lần nữa trong cùng kỳ/cửa sổ để xác nhận chống gửi trùng (idempotency = 0). |
| 7 | **Dữ liệu để kiểm thử** | Seed: Schedule DAILY 08:00 offset=0, Audience='FREE', IsEnabled=true; seed đủ VIP & FREE; Clock: `utcNow = 2026-12-19T07:59:00Z`. |
| 8 | **Kết quả mong đợi** | Chưa tới giờ hẹn địa phương (`hasReachedTimeOfDay == false`) -> `RunOnceAsync` trả `0`, 0 bản ghi DB. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: RecurringNotificationWorker (ExecuteAsync/RunOnceAsync/ResolveDuePeriodKey); NotificationApplicationService.DispatchScheduleAsync. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 33. NOT-SCHEDULE-0033 — RecurringNotificationWorker — Biên đúng phút hẹn (UTC+0, 08:00, Audience=FREE, SendEmail=false) tại `2026-12-19T08:00:00Z` [NOT-SCHEDULE-0033]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 33 |
| 2 | **ID/Mã kiểm thử** | NOT-SCHEDULE-0033 |
| 3 | **Tên kiểm thử** | RecurringNotificationWorker — Biên đúng phút hẹn (UTC+0, 08:00, Audience=FREE, SendEmail=false) tại `2026-12-19T08:00:00Z` [NOT-SCHEDULE-0033] |
| 4 | **Mô tả kiểm thử** | Xác minh bộ lập lịch thông báo định kỳ hàng ngày/hàng tháng (`RecurringNotificationWorker`): Biên đúng phút hẹn (UTC+0, 08:00, Audience=FREE, SendEmail=false) tại `2026-12-19T08:00:00Z`. |
| 5 | **Môi trường kiểm thử** | Môi trường Worker QA cô lập với đồng hồ UTC cố định (`utcNow` truyền trực tiếp vào `RunOnceAsync`); NotificationDbContext riêng, spy SignalR/FCM/SMTP để đếm chính xác số thông báo phát ra theo từng kỳ `yyyyMMdd` / `yyyyMM` và cửa sổ nhắc hạn 3 ngày; không phụ thuộc đồng hồ hệ thống thực. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp lịch/người nhận: Schedule DAILY 08:00 offset=0, Audience='FREE', SendEmail=false; seed 1 VIP + 1 FREE. 2) Khởi tạo worker với `IServiceScopeFactory` test và gọi `RunOnceAsync` tại mốc UTC cố định: utcNow = 2026-12-19T08:00:00Z. 3) Ghi nhận giá trị số nguyên trả về (số thông báo phát thành công trong chu kỳ). 4) Truy vấn bảng `Notifications`, `NotificationSchedules`/`NotificationRecipients` và spy SignalR/FCM/SMTP: Kiểm tra số thông báo phát ra, `LastTriggeredUtc` và định dạng `EventKey`. 5) Gọi lại `RunOnceAsync` thêm lần nữa trong cùng kỳ/cửa sổ để xác nhận chống gửi trùng (idempotency = 0). |
| 7 | **Dữ liệu để kiểm thử** | Seed: Schedule DAILY 08:00 offset=0, Audience='FREE', SendEmail=false; seed 1 VIP + 1 FREE; Clock: `utcNow = 2026-12-19T08:00:00Z`. |
| 8 | **Kết quả mong đợi** | Phát đúng cho tệp `FREE` (`1` người nhận), đẩy SignalR+FCM, `emailsSentCount=0`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: RecurringNotificationWorker (ExecuteAsync/RunOnceAsync/ResolveDuePeriodKey); NotificationApplicationService.DispatchScheduleAsync. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 34. NOT-SCHEDULE-0034 — RecurringNotificationWorker — Biên đúng phút hẹn (UTC+0, 08:00, Audience=FREE, SendEmail=true) tại `2026-12-19T08:00:00Z` [NOT-SCHEDULE-0034]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 34 |
| 2 | **ID/Mã kiểm thử** | NOT-SCHEDULE-0034 |
| 3 | **Tên kiểm thử** | RecurringNotificationWorker — Biên đúng phút hẹn (UTC+0, 08:00, Audience=FREE, SendEmail=true) tại `2026-12-19T08:00:00Z` [NOT-SCHEDULE-0034] |
| 4 | **Mô tả kiểm thử** | Xác minh bộ lập lịch thông báo định kỳ hàng ngày/hàng tháng (`RecurringNotificationWorker`): Biên đúng phút hẹn (UTC+0, 08:00, Audience=FREE, SendEmail=true) tại `2026-12-19T08:00:00Z`. |
| 5 | **Môi trường kiểm thử** | Môi trường Worker QA cô lập với đồng hồ UTC cố định (`utcNow` truyền trực tiếp vào `RunOnceAsync`); NotificationDbContext riêng, spy SignalR/FCM/SMTP để đếm chính xác số thông báo phát ra theo từng kỳ `yyyyMMdd` / `yyyyMM` và cửa sổ nhắc hạn 3 ngày; không phụ thuộc đồng hồ hệ thống thực. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp lịch/người nhận: Schedule DAILY 08:00 offset=0, Audience='FREE', SendEmail=true, SMTP bật; seed 1 VIP + 1 FREE. 2) Khởi tạo worker với `IServiceScopeFactory` test và gọi `RunOnceAsync` tại mốc UTC cố định: utcNow = 2026-12-19T08:00:00Z. 3) Ghi nhận giá trị số nguyên trả về (số thông báo phát thành công trong chu kỳ). 4) Truy vấn bảng `Notifications`, `NotificationSchedules`/`NotificationRecipients` và spy SignalR/FCM/SMTP: Kiểm tra số thông báo phát ra, `LastTriggeredUtc` và định dạng `EventKey`. 5) Gọi lại `RunOnceAsync` thêm lần nữa trong cùng kỳ/cửa sổ để xác nhận chống gửi trùng (idempotency = 0). |
| 7 | **Dữ liệu để kiểm thử** | Seed: Schedule DAILY 08:00 offset=0, Audience='FREE', SendEmail=true, SMTP bật; seed 1 VIP + 1 FREE; Clock: `utcNow = 2026-12-19T08:00:00Z`. |
| 8 | **Kết quả mong đợi** | Phát đúng cho tệp `FREE` qua cả In-App, SignalR, FCM lẫn SMTP Email; cập nhật `LastTriggeredUtc=2026-12-19T08:00:00Z`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: RecurringNotificationWorker (ExecuteAsync/RunOnceAsync/ResolveDuePeriodKey); NotificationApplicationService.DispatchScheduleAsync. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 35. NOT-SCHEDULE-0035 — RecurringNotificationWorker — Biên sớm 1 phút (UTC+7 Việt Nam, 00:00, Audience=ALL) tại `2026-12-18T16:59:00Z` -> chưa kích hoạt [NOT-SCHEDULE-0035]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 35 |
| 2 | **ID/Mã kiểm thử** | NOT-SCHEDULE-0035 |
| 3 | **Tên kiểm thử** | RecurringNotificationWorker — Biên sớm 1 phút (UTC+7 Việt Nam, 00:00, Audience=ALL) tại `2026-12-18T16:59:00Z` -> chưa kích hoạt [NOT-SCHEDULE-0035] |
| 4 | **Mô tả kiểm thử** | Xác minh bộ lập lịch thông báo định kỳ hàng ngày/hàng tháng (`RecurringNotificationWorker`): Biên sớm 1 phút (UTC+7 Việt Nam, 00:00, Audience=ALL) tại `2026-12-18T16:59:00Z` -> chưa kích hoạt. |
| 5 | **Môi trường kiểm thử** | Môi trường Worker QA cô lập với đồng hồ UTC cố định (`utcNow` truyền trực tiếp vào `RunOnceAsync`); NotificationDbContext riêng, spy SignalR/FCM/SMTP để đếm chính xác số thông báo phát ra theo từng kỳ `yyyyMMdd` / `yyyyMM` và cửa sổ nhắc hạn 3 ngày; không phụ thuộc đồng hồ hệ thống thực. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp lịch/người nhận: Schedule DAILY 00:00 offset=420, Audience='ALL', IsEnabled=true; seed đủ VIP & FREE. 2) Khởi tạo worker với `IServiceScopeFactory` test và gọi `RunOnceAsync` tại mốc UTC cố định: utcNow = 2026-12-18T16:59:00Z. 3) Ghi nhận giá trị số nguyên trả về (số thông báo phát thành công trong chu kỳ). 4) Truy vấn bảng `Notifications`, `NotificationSchedules`/`NotificationRecipients` và spy SignalR/FCM/SMTP: Kiểm tra số thông báo phát ra, `LastTriggeredUtc` và định dạng `EventKey`. 5) Gọi lại `RunOnceAsync` thêm lần nữa trong cùng kỳ/cửa sổ để xác nhận chống gửi trùng (idempotency = 0). |
| 7 | **Dữ liệu để kiểm thử** | Seed: Schedule DAILY 00:00 offset=420, Audience='ALL', IsEnabled=true; seed đủ VIP & FREE; Clock: `utcNow = 2026-12-18T16:59:00Z`. |
| 8 | **Kết quả mong đợi** | Chưa tới giờ hẹn địa phương (`hasReachedTimeOfDay == false`) -> `RunOnceAsync` trả `0`, 0 bản ghi DB. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: RecurringNotificationWorker (ExecuteAsync/RunOnceAsync/ResolveDuePeriodKey); NotificationApplicationService.DispatchScheduleAsync. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 36. NOT-SCHEDULE-0036 — RecurringNotificationWorker — Biên đúng phút hẹn (UTC+7 Việt Nam, 00:00, Audience=ALL, SendEmail=false) tại `2026-12-18T17:00:00Z` [NOT-SCHEDULE-0036]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 36 |
| 2 | **ID/Mã kiểm thử** | NOT-SCHEDULE-0036 |
| 3 | **Tên kiểm thử** | RecurringNotificationWorker — Biên đúng phút hẹn (UTC+7 Việt Nam, 00:00, Audience=ALL, SendEmail=false) tại `2026-12-18T17:00:00Z` [NOT-SCHEDULE-0036] |
| 4 | **Mô tả kiểm thử** | Xác minh bộ lập lịch thông báo định kỳ hàng ngày/hàng tháng (`RecurringNotificationWorker`): Biên đúng phút hẹn (UTC+7 Việt Nam, 00:00, Audience=ALL, SendEmail=false) tại `2026-12-18T17:00:00Z`. |
| 5 | **Môi trường kiểm thử** | Môi trường Worker QA cô lập với đồng hồ UTC cố định (`utcNow` truyền trực tiếp vào `RunOnceAsync`); NotificationDbContext riêng, spy SignalR/FCM/SMTP để đếm chính xác số thông báo phát ra theo từng kỳ `yyyyMMdd` / `yyyyMM` và cửa sổ nhắc hạn 3 ngày; không phụ thuộc đồng hồ hệ thống thực. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp lịch/người nhận: Schedule DAILY 00:00 offset=420, Audience='ALL', SendEmail=false; seed 1 VIP + 1 FREE. 2) Khởi tạo worker với `IServiceScopeFactory` test và gọi `RunOnceAsync` tại mốc UTC cố định: utcNow = 2026-12-18T17:00:00Z. 3) Ghi nhận giá trị số nguyên trả về (số thông báo phát thành công trong chu kỳ). 4) Truy vấn bảng `Notifications`, `NotificationSchedules`/`NotificationRecipients` và spy SignalR/FCM/SMTP: Kiểm tra số thông báo phát ra, `LastTriggeredUtc` và định dạng `EventKey`. 5) Gọi lại `RunOnceAsync` thêm lần nữa trong cùng kỳ/cửa sổ để xác nhận chống gửi trùng (idempotency = 0). |
| 7 | **Dữ liệu để kiểm thử** | Seed: Schedule DAILY 00:00 offset=420, Audience='ALL', SendEmail=false; seed 1 VIP + 1 FREE; Clock: `utcNow = 2026-12-18T17:00:00Z`. |
| 8 | **Kết quả mong đợi** | Phát đúng cho tệp `ALL` (`2` người nhận), đẩy SignalR+FCM, `emailsSentCount=0`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: RecurringNotificationWorker (ExecuteAsync/RunOnceAsync/ResolveDuePeriodKey); NotificationApplicationService.DispatchScheduleAsync. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 37. NOT-SCHEDULE-0037 — RecurringNotificationWorker — Biên đúng phút hẹn (UTC+7 Việt Nam, 00:00, Audience=ALL, SendEmail=true) tại `2026-12-18T17:00:00Z` [NOT-SCHEDULE-0037]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 37 |
| 2 | **ID/Mã kiểm thử** | NOT-SCHEDULE-0037 |
| 3 | **Tên kiểm thử** | RecurringNotificationWorker — Biên đúng phút hẹn (UTC+7 Việt Nam, 00:00, Audience=ALL, SendEmail=true) tại `2026-12-18T17:00:00Z` [NOT-SCHEDULE-0037] |
| 4 | **Mô tả kiểm thử** | Xác minh bộ lập lịch thông báo định kỳ hàng ngày/hàng tháng (`RecurringNotificationWorker`): Biên đúng phút hẹn (UTC+7 Việt Nam, 00:00, Audience=ALL, SendEmail=true) tại `2026-12-18T17:00:00Z`. |
| 5 | **Môi trường kiểm thử** | Môi trường Worker QA cô lập với đồng hồ UTC cố định (`utcNow` truyền trực tiếp vào `RunOnceAsync`); NotificationDbContext riêng, spy SignalR/FCM/SMTP để đếm chính xác số thông báo phát ra theo từng kỳ `yyyyMMdd` / `yyyyMM` và cửa sổ nhắc hạn 3 ngày; không phụ thuộc đồng hồ hệ thống thực. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp lịch/người nhận: Schedule DAILY 00:00 offset=420, Audience='ALL', SendEmail=true, SMTP bật; seed 1 VIP + 1 FREE. 2) Khởi tạo worker với `IServiceScopeFactory` test và gọi `RunOnceAsync` tại mốc UTC cố định: utcNow = 2026-12-18T17:00:00Z. 3) Ghi nhận giá trị số nguyên trả về (số thông báo phát thành công trong chu kỳ). 4) Truy vấn bảng `Notifications`, `NotificationSchedules`/`NotificationRecipients` và spy SignalR/FCM/SMTP: Kiểm tra số thông báo phát ra, `LastTriggeredUtc` và định dạng `EventKey`. 5) Gọi lại `RunOnceAsync` thêm lần nữa trong cùng kỳ/cửa sổ để xác nhận chống gửi trùng (idempotency = 0). |
| 7 | **Dữ liệu để kiểm thử** | Seed: Schedule DAILY 00:00 offset=420, Audience='ALL', SendEmail=true, SMTP bật; seed 1 VIP + 1 FREE; Clock: `utcNow = 2026-12-18T17:00:00Z`. |
| 8 | **Kết quả mong đợi** | Phát đúng cho tệp `ALL` qua cả In-App, SignalR, FCM lẫn SMTP Email; cập nhật `LastTriggeredUtc=2026-12-18T17:00:00Z`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: RecurringNotificationWorker (ExecuteAsync/RunOnceAsync/ResolveDuePeriodKey); NotificationApplicationService.DispatchScheduleAsync. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 38. NOT-SCHEDULE-0038 — RecurringNotificationWorker — Biên sớm 1 phút (UTC+7 Việt Nam, 00:00, Audience=VIP) tại `2026-12-18T16:59:00Z` -> chưa kích hoạt [NOT-SCHEDULE-0038]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 38 |
| 2 | **ID/Mã kiểm thử** | NOT-SCHEDULE-0038 |
| 3 | **Tên kiểm thử** | RecurringNotificationWorker — Biên sớm 1 phút (UTC+7 Việt Nam, 00:00, Audience=VIP) tại `2026-12-18T16:59:00Z` -> chưa kích hoạt [NOT-SCHEDULE-0038] |
| 4 | **Mô tả kiểm thử** | Xác minh bộ lập lịch thông báo định kỳ hàng ngày/hàng tháng (`RecurringNotificationWorker`): Biên sớm 1 phút (UTC+7 Việt Nam, 00:00, Audience=VIP) tại `2026-12-18T16:59:00Z` -> chưa kích hoạt. |
| 5 | **Môi trường kiểm thử** | Môi trường Worker QA cô lập với đồng hồ UTC cố định (`utcNow` truyền trực tiếp vào `RunOnceAsync`); NotificationDbContext riêng, spy SignalR/FCM/SMTP để đếm chính xác số thông báo phát ra theo từng kỳ `yyyyMMdd` / `yyyyMM` và cửa sổ nhắc hạn 3 ngày; không phụ thuộc đồng hồ hệ thống thực. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp lịch/người nhận: Schedule DAILY 00:00 offset=420, Audience='VIP', IsEnabled=true; seed đủ VIP & FREE. 2) Khởi tạo worker với `IServiceScopeFactory` test và gọi `RunOnceAsync` tại mốc UTC cố định: utcNow = 2026-12-18T16:59:00Z. 3) Ghi nhận giá trị số nguyên trả về (số thông báo phát thành công trong chu kỳ). 4) Truy vấn bảng `Notifications`, `NotificationSchedules`/`NotificationRecipients` và spy SignalR/FCM/SMTP: Kiểm tra số thông báo phát ra, `LastTriggeredUtc` và định dạng `EventKey`. 5) Gọi lại `RunOnceAsync` thêm lần nữa trong cùng kỳ/cửa sổ để xác nhận chống gửi trùng (idempotency = 0). |
| 7 | **Dữ liệu để kiểm thử** | Seed: Schedule DAILY 00:00 offset=420, Audience='VIP', IsEnabled=true; seed đủ VIP & FREE; Clock: `utcNow = 2026-12-18T16:59:00Z`. |
| 8 | **Kết quả mong đợi** | Chưa tới giờ hẹn địa phương (`hasReachedTimeOfDay == false`) -> `RunOnceAsync` trả `0`, 0 bản ghi DB. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: RecurringNotificationWorker (ExecuteAsync/RunOnceAsync/ResolveDuePeriodKey); NotificationApplicationService.DispatchScheduleAsync. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 39. NOT-SCHEDULE-0039 — RecurringNotificationWorker — Biên đúng phút hẹn (UTC+7 Việt Nam, 00:00, Audience=VIP, SendEmail=false) tại `2026-12-18T17:00:00Z` [NOT-SCHEDULE-0039]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 39 |
| 2 | **ID/Mã kiểm thử** | NOT-SCHEDULE-0039 |
| 3 | **Tên kiểm thử** | RecurringNotificationWorker — Biên đúng phút hẹn (UTC+7 Việt Nam, 00:00, Audience=VIP, SendEmail=false) tại `2026-12-18T17:00:00Z` [NOT-SCHEDULE-0039] |
| 4 | **Mô tả kiểm thử** | Xác minh bộ lập lịch thông báo định kỳ hàng ngày/hàng tháng (`RecurringNotificationWorker`): Biên đúng phút hẹn (UTC+7 Việt Nam, 00:00, Audience=VIP, SendEmail=false) tại `2026-12-18T17:00:00Z`. |
| 5 | **Môi trường kiểm thử** | Môi trường Worker QA cô lập với đồng hồ UTC cố định (`utcNow` truyền trực tiếp vào `RunOnceAsync`); NotificationDbContext riêng, spy SignalR/FCM/SMTP để đếm chính xác số thông báo phát ra theo từng kỳ `yyyyMMdd` / `yyyyMM` và cửa sổ nhắc hạn 3 ngày; không phụ thuộc đồng hồ hệ thống thực. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp lịch/người nhận: Schedule DAILY 00:00 offset=420, Audience='VIP', SendEmail=false; seed 1 VIP + 1 FREE. 2) Khởi tạo worker với `IServiceScopeFactory` test và gọi `RunOnceAsync` tại mốc UTC cố định: utcNow = 2026-12-18T17:00:00Z. 3) Ghi nhận giá trị số nguyên trả về (số thông báo phát thành công trong chu kỳ). 4) Truy vấn bảng `Notifications`, `NotificationSchedules`/`NotificationRecipients` và spy SignalR/FCM/SMTP: Kiểm tra số thông báo phát ra, `LastTriggeredUtc` và định dạng `EventKey`. 5) Gọi lại `RunOnceAsync` thêm lần nữa trong cùng kỳ/cửa sổ để xác nhận chống gửi trùng (idempotency = 0). |
| 7 | **Dữ liệu để kiểm thử** | Seed: Schedule DAILY 00:00 offset=420, Audience='VIP', SendEmail=false; seed 1 VIP + 1 FREE; Clock: `utcNow = 2026-12-18T17:00:00Z`. |
| 8 | **Kết quả mong đợi** | Phát đúng cho tệp `VIP` (`1` người nhận), đẩy SignalR+FCM, `emailsSentCount=0`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: RecurringNotificationWorker (ExecuteAsync/RunOnceAsync/ResolveDuePeriodKey); NotificationApplicationService.DispatchScheduleAsync. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 40. NOT-SCHEDULE-0040 — RecurringNotificationWorker — Biên đúng phút hẹn (UTC+7 Việt Nam, 00:00, Audience=VIP, SendEmail=true) tại `2026-12-18T17:00:00Z` [NOT-SCHEDULE-0040]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 40 |
| 2 | **ID/Mã kiểm thử** | NOT-SCHEDULE-0040 |
| 3 | **Tên kiểm thử** | RecurringNotificationWorker — Biên đúng phút hẹn (UTC+7 Việt Nam, 00:00, Audience=VIP, SendEmail=true) tại `2026-12-18T17:00:00Z` [NOT-SCHEDULE-0040] |
| 4 | **Mô tả kiểm thử** | Xác minh bộ lập lịch thông báo định kỳ hàng ngày/hàng tháng (`RecurringNotificationWorker`): Biên đúng phút hẹn (UTC+7 Việt Nam, 00:00, Audience=VIP, SendEmail=true) tại `2026-12-18T17:00:00Z`. |
| 5 | **Môi trường kiểm thử** | Môi trường Worker QA cô lập với đồng hồ UTC cố định (`utcNow` truyền trực tiếp vào `RunOnceAsync`); NotificationDbContext riêng, spy SignalR/FCM/SMTP để đếm chính xác số thông báo phát ra theo từng kỳ `yyyyMMdd` / `yyyyMM` và cửa sổ nhắc hạn 3 ngày; không phụ thuộc đồng hồ hệ thống thực. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp lịch/người nhận: Schedule DAILY 00:00 offset=420, Audience='VIP', SendEmail=true, SMTP bật; seed 1 VIP + 1 FREE. 2) Khởi tạo worker với `IServiceScopeFactory` test và gọi `RunOnceAsync` tại mốc UTC cố định: utcNow = 2026-12-18T17:00:00Z. 3) Ghi nhận giá trị số nguyên trả về (số thông báo phát thành công trong chu kỳ). 4) Truy vấn bảng `Notifications`, `NotificationSchedules`/`NotificationRecipients` và spy SignalR/FCM/SMTP: Kiểm tra số thông báo phát ra, `LastTriggeredUtc` và định dạng `EventKey`. 5) Gọi lại `RunOnceAsync` thêm lần nữa trong cùng kỳ/cửa sổ để xác nhận chống gửi trùng (idempotency = 0). |
| 7 | **Dữ liệu để kiểm thử** | Seed: Schedule DAILY 00:00 offset=420, Audience='VIP', SendEmail=true, SMTP bật; seed 1 VIP + 1 FREE; Clock: `utcNow = 2026-12-18T17:00:00Z`. |
| 8 | **Kết quả mong đợi** | Phát đúng cho tệp `VIP` qua cả In-App, SignalR, FCM lẫn SMTP Email; cập nhật `LastTriggeredUtc=2026-12-18T17:00:00Z`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: RecurringNotificationWorker (ExecuteAsync/RunOnceAsync/ResolveDuePeriodKey); NotificationApplicationService.DispatchScheduleAsync. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 41. NOT-SCHEDULE-0041 — RecurringNotificationWorker — Biên sớm 1 phút (UTC+7 Việt Nam, 00:00, Audience=FREE) tại `2026-12-18T16:59:00Z` -> chưa kích hoạt [NOT-SCHEDULE-0041]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 41 |
| 2 | **ID/Mã kiểm thử** | NOT-SCHEDULE-0041 |
| 3 | **Tên kiểm thử** | RecurringNotificationWorker — Biên sớm 1 phút (UTC+7 Việt Nam, 00:00, Audience=FREE) tại `2026-12-18T16:59:00Z` -> chưa kích hoạt [NOT-SCHEDULE-0041] |
| 4 | **Mô tả kiểm thử** | Xác minh bộ lập lịch thông báo định kỳ hàng ngày/hàng tháng (`RecurringNotificationWorker`): Biên sớm 1 phút (UTC+7 Việt Nam, 00:00, Audience=FREE) tại `2026-12-18T16:59:00Z` -> chưa kích hoạt. |
| 5 | **Môi trường kiểm thử** | Môi trường Worker QA cô lập với đồng hồ UTC cố định (`utcNow` truyền trực tiếp vào `RunOnceAsync`); NotificationDbContext riêng, spy SignalR/FCM/SMTP để đếm chính xác số thông báo phát ra theo từng kỳ `yyyyMMdd` / `yyyyMM` và cửa sổ nhắc hạn 3 ngày; không phụ thuộc đồng hồ hệ thống thực. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp lịch/người nhận: Schedule DAILY 00:00 offset=420, Audience='FREE', IsEnabled=true; seed đủ VIP & FREE. 2) Khởi tạo worker với `IServiceScopeFactory` test và gọi `RunOnceAsync` tại mốc UTC cố định: utcNow = 2026-12-18T16:59:00Z. 3) Ghi nhận giá trị số nguyên trả về (số thông báo phát thành công trong chu kỳ). 4) Truy vấn bảng `Notifications`, `NotificationSchedules`/`NotificationRecipients` và spy SignalR/FCM/SMTP: Kiểm tra số thông báo phát ra, `LastTriggeredUtc` và định dạng `EventKey`. 5) Gọi lại `RunOnceAsync` thêm lần nữa trong cùng kỳ/cửa sổ để xác nhận chống gửi trùng (idempotency = 0). |
| 7 | **Dữ liệu để kiểm thử** | Seed: Schedule DAILY 00:00 offset=420, Audience='FREE', IsEnabled=true; seed đủ VIP & FREE; Clock: `utcNow = 2026-12-18T16:59:00Z`. |
| 8 | **Kết quả mong đợi** | Chưa tới giờ hẹn địa phương (`hasReachedTimeOfDay == false`) -> `RunOnceAsync` trả `0`, 0 bản ghi DB. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: RecurringNotificationWorker (ExecuteAsync/RunOnceAsync/ResolveDuePeriodKey); NotificationApplicationService.DispatchScheduleAsync. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 42. NOT-SCHEDULE-0042 — RecurringNotificationWorker — Biên đúng phút hẹn (UTC+7 Việt Nam, 00:00, Audience=FREE, SendEmail=false) tại `2026-12-18T17:00:00Z` [NOT-SCHEDULE-0042]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 42 |
| 2 | **ID/Mã kiểm thử** | NOT-SCHEDULE-0042 |
| 3 | **Tên kiểm thử** | RecurringNotificationWorker — Biên đúng phút hẹn (UTC+7 Việt Nam, 00:00, Audience=FREE, SendEmail=false) tại `2026-12-18T17:00:00Z` [NOT-SCHEDULE-0042] |
| 4 | **Mô tả kiểm thử** | Xác minh bộ lập lịch thông báo định kỳ hàng ngày/hàng tháng (`RecurringNotificationWorker`): Biên đúng phút hẹn (UTC+7 Việt Nam, 00:00, Audience=FREE, SendEmail=false) tại `2026-12-18T17:00:00Z`. |
| 5 | **Môi trường kiểm thử** | Môi trường Worker QA cô lập với đồng hồ UTC cố định (`utcNow` truyền trực tiếp vào `RunOnceAsync`); NotificationDbContext riêng, spy SignalR/FCM/SMTP để đếm chính xác số thông báo phát ra theo từng kỳ `yyyyMMdd` / `yyyyMM` và cửa sổ nhắc hạn 3 ngày; không phụ thuộc đồng hồ hệ thống thực. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp lịch/người nhận: Schedule DAILY 00:00 offset=420, Audience='FREE', SendEmail=false; seed 1 VIP + 1 FREE. 2) Khởi tạo worker với `IServiceScopeFactory` test và gọi `RunOnceAsync` tại mốc UTC cố định: utcNow = 2026-12-18T17:00:00Z. 3) Ghi nhận giá trị số nguyên trả về (số thông báo phát thành công trong chu kỳ). 4) Truy vấn bảng `Notifications`, `NotificationSchedules`/`NotificationRecipients` và spy SignalR/FCM/SMTP: Kiểm tra số thông báo phát ra, `LastTriggeredUtc` và định dạng `EventKey`. 5) Gọi lại `RunOnceAsync` thêm lần nữa trong cùng kỳ/cửa sổ để xác nhận chống gửi trùng (idempotency = 0). |
| 7 | **Dữ liệu để kiểm thử** | Seed: Schedule DAILY 00:00 offset=420, Audience='FREE', SendEmail=false; seed 1 VIP + 1 FREE; Clock: `utcNow = 2026-12-18T17:00:00Z`. |
| 8 | **Kết quả mong đợi** | Phát đúng cho tệp `FREE` (`1` người nhận), đẩy SignalR+FCM, `emailsSentCount=0`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: RecurringNotificationWorker (ExecuteAsync/RunOnceAsync/ResolveDuePeriodKey); NotificationApplicationService.DispatchScheduleAsync. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 43. NOT-SCHEDULE-0043 — RecurringNotificationWorker — Biên đúng phút hẹn (UTC+7 Việt Nam, 00:00, Audience=FREE, SendEmail=true) tại `2026-12-18T17:00:00Z` [NOT-SCHEDULE-0043]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 43 |
| 2 | **ID/Mã kiểm thử** | NOT-SCHEDULE-0043 |
| 3 | **Tên kiểm thử** | RecurringNotificationWorker — Biên đúng phút hẹn (UTC+7 Việt Nam, 00:00, Audience=FREE, SendEmail=true) tại `2026-12-18T17:00:00Z` [NOT-SCHEDULE-0043] |
| 4 | **Mô tả kiểm thử** | Xác minh bộ lập lịch thông báo định kỳ hàng ngày/hàng tháng (`RecurringNotificationWorker`): Biên đúng phút hẹn (UTC+7 Việt Nam, 00:00, Audience=FREE, SendEmail=true) tại `2026-12-18T17:00:00Z`. |
| 5 | **Môi trường kiểm thử** | Môi trường Worker QA cô lập với đồng hồ UTC cố định (`utcNow` truyền trực tiếp vào `RunOnceAsync`); NotificationDbContext riêng, spy SignalR/FCM/SMTP để đếm chính xác số thông báo phát ra theo từng kỳ `yyyyMMdd` / `yyyyMM` và cửa sổ nhắc hạn 3 ngày; không phụ thuộc đồng hồ hệ thống thực. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp lịch/người nhận: Schedule DAILY 00:00 offset=420, Audience='FREE', SendEmail=true, SMTP bật; seed 1 VIP + 1 FREE. 2) Khởi tạo worker với `IServiceScopeFactory` test và gọi `RunOnceAsync` tại mốc UTC cố định: utcNow = 2026-12-18T17:00:00Z. 3) Ghi nhận giá trị số nguyên trả về (số thông báo phát thành công trong chu kỳ). 4) Truy vấn bảng `Notifications`, `NotificationSchedules`/`NotificationRecipients` và spy SignalR/FCM/SMTP: Kiểm tra số thông báo phát ra, `LastTriggeredUtc` và định dạng `EventKey`. 5) Gọi lại `RunOnceAsync` thêm lần nữa trong cùng kỳ/cửa sổ để xác nhận chống gửi trùng (idempotency = 0). |
| 7 | **Dữ liệu để kiểm thử** | Seed: Schedule DAILY 00:00 offset=420, Audience='FREE', SendEmail=true, SMTP bật; seed 1 VIP + 1 FREE; Clock: `utcNow = 2026-12-18T17:00:00Z`. |
| 8 | **Kết quả mong đợi** | Phát đúng cho tệp `FREE` qua cả In-App, SignalR, FCM lẫn SMTP Email; cập nhật `LastTriggeredUtc=2026-12-18T17:00:00Z`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: RecurringNotificationWorker (ExecuteAsync/RunOnceAsync/ResolveDuePeriodKey); NotificationApplicationService.DispatchScheduleAsync. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 44. NOT-SCHEDULE-0044 — RecurringNotificationWorker — Biên sớm 1 phút (UTC+7 Việt Nam, 23:59, Audience=ALL) tại `2026-12-19T16:58:00Z` -> chưa kích hoạt [NOT-SCHEDULE-0044]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 44 |
| 2 | **ID/Mã kiểm thử** | NOT-SCHEDULE-0044 |
| 3 | **Tên kiểm thử** | RecurringNotificationWorker — Biên sớm 1 phút (UTC+7 Việt Nam, 23:59, Audience=ALL) tại `2026-12-19T16:58:00Z` -> chưa kích hoạt [NOT-SCHEDULE-0044] |
| 4 | **Mô tả kiểm thử** | Xác minh bộ lập lịch thông báo định kỳ hàng ngày/hàng tháng (`RecurringNotificationWorker`): Biên sớm 1 phút (UTC+7 Việt Nam, 23:59, Audience=ALL) tại `2026-12-19T16:58:00Z` -> chưa kích hoạt. |
| 5 | **Môi trường kiểm thử** | Môi trường Worker QA cô lập với đồng hồ UTC cố định (`utcNow` truyền trực tiếp vào `RunOnceAsync`); NotificationDbContext riêng, spy SignalR/FCM/SMTP để đếm chính xác số thông báo phát ra theo từng kỳ `yyyyMMdd` / `yyyyMM` và cửa sổ nhắc hạn 3 ngày; không phụ thuộc đồng hồ hệ thống thực. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp lịch/người nhận: Schedule DAILY 23:59 offset=420, Audience='ALL', IsEnabled=true; seed đủ VIP & FREE. 2) Khởi tạo worker với `IServiceScopeFactory` test và gọi `RunOnceAsync` tại mốc UTC cố định: utcNow = 2026-12-19T16:58:00Z. 3) Ghi nhận giá trị số nguyên trả về (số thông báo phát thành công trong chu kỳ). 4) Truy vấn bảng `Notifications`, `NotificationSchedules`/`NotificationRecipients` và spy SignalR/FCM/SMTP: Kiểm tra số thông báo phát ra, `LastTriggeredUtc` và định dạng `EventKey`. 5) Gọi lại `RunOnceAsync` thêm lần nữa trong cùng kỳ/cửa sổ để xác nhận chống gửi trùng (idempotency = 0). |
| 7 | **Dữ liệu để kiểm thử** | Seed: Schedule DAILY 23:59 offset=420, Audience='ALL', IsEnabled=true; seed đủ VIP & FREE; Clock: `utcNow = 2026-12-19T16:58:00Z`. |
| 8 | **Kết quả mong đợi** | Chưa tới giờ hẹn địa phương (`hasReachedTimeOfDay == false`) -> `RunOnceAsync` trả `0`, 0 bản ghi DB. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: RecurringNotificationWorker (ExecuteAsync/RunOnceAsync/ResolveDuePeriodKey); NotificationApplicationService.DispatchScheduleAsync. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 45. NOT-SCHEDULE-0045 — RecurringNotificationWorker — Biên đúng phút hẹn (UTC+7 Việt Nam, 23:59, Audience=ALL, SendEmail=false) tại `2026-12-19T16:59:00Z` [NOT-SCHEDULE-0045]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 45 |
| 2 | **ID/Mã kiểm thử** | NOT-SCHEDULE-0045 |
| 3 | **Tên kiểm thử** | RecurringNotificationWorker — Biên đúng phút hẹn (UTC+7 Việt Nam, 23:59, Audience=ALL, SendEmail=false) tại `2026-12-19T16:59:00Z` [NOT-SCHEDULE-0045] |
| 4 | **Mô tả kiểm thử** | Xác minh bộ lập lịch thông báo định kỳ hàng ngày/hàng tháng (`RecurringNotificationWorker`): Biên đúng phút hẹn (UTC+7 Việt Nam, 23:59, Audience=ALL, SendEmail=false) tại `2026-12-19T16:59:00Z`. |
| 5 | **Môi trường kiểm thử** | Môi trường Worker QA cô lập với đồng hồ UTC cố định (`utcNow` truyền trực tiếp vào `RunOnceAsync`); NotificationDbContext riêng, spy SignalR/FCM/SMTP để đếm chính xác số thông báo phát ra theo từng kỳ `yyyyMMdd` / `yyyyMM` và cửa sổ nhắc hạn 3 ngày; không phụ thuộc đồng hồ hệ thống thực. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp lịch/người nhận: Schedule DAILY 23:59 offset=420, Audience='ALL', SendEmail=false; seed 1 VIP + 1 FREE. 2) Khởi tạo worker với `IServiceScopeFactory` test và gọi `RunOnceAsync` tại mốc UTC cố định: utcNow = 2026-12-19T16:59:00Z. 3) Ghi nhận giá trị số nguyên trả về (số thông báo phát thành công trong chu kỳ). 4) Truy vấn bảng `Notifications`, `NotificationSchedules`/`NotificationRecipients` và spy SignalR/FCM/SMTP: Kiểm tra số thông báo phát ra, `LastTriggeredUtc` và định dạng `EventKey`. 5) Gọi lại `RunOnceAsync` thêm lần nữa trong cùng kỳ/cửa sổ để xác nhận chống gửi trùng (idempotency = 0). |
| 7 | **Dữ liệu để kiểm thử** | Seed: Schedule DAILY 23:59 offset=420, Audience='ALL', SendEmail=false; seed 1 VIP + 1 FREE; Clock: `utcNow = 2026-12-19T16:59:00Z`. |
| 8 | **Kết quả mong đợi** | Phát đúng cho tệp `ALL` (`2` người nhận), đẩy SignalR+FCM, `emailsSentCount=0`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: RecurringNotificationWorker (ExecuteAsync/RunOnceAsync/ResolveDuePeriodKey); NotificationApplicationService.DispatchScheduleAsync. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 46. NOT-SCHEDULE-0046 — RecurringNotificationWorker — Biên đúng phút hẹn (UTC+7 Việt Nam, 23:59, Audience=ALL, SendEmail=true) tại `2026-12-19T16:59:00Z` [NOT-SCHEDULE-0046]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 46 |
| 2 | **ID/Mã kiểm thử** | NOT-SCHEDULE-0046 |
| 3 | **Tên kiểm thử** | RecurringNotificationWorker — Biên đúng phút hẹn (UTC+7 Việt Nam, 23:59, Audience=ALL, SendEmail=true) tại `2026-12-19T16:59:00Z` [NOT-SCHEDULE-0046] |
| 4 | **Mô tả kiểm thử** | Xác minh bộ lập lịch thông báo định kỳ hàng ngày/hàng tháng (`RecurringNotificationWorker`): Biên đúng phút hẹn (UTC+7 Việt Nam, 23:59, Audience=ALL, SendEmail=true) tại `2026-12-19T16:59:00Z`. |
| 5 | **Môi trường kiểm thử** | Môi trường Worker QA cô lập với đồng hồ UTC cố định (`utcNow` truyền trực tiếp vào `RunOnceAsync`); NotificationDbContext riêng, spy SignalR/FCM/SMTP để đếm chính xác số thông báo phát ra theo từng kỳ `yyyyMMdd` / `yyyyMM` và cửa sổ nhắc hạn 3 ngày; không phụ thuộc đồng hồ hệ thống thực. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp lịch/người nhận: Schedule DAILY 23:59 offset=420, Audience='ALL', SendEmail=true, SMTP bật; seed 1 VIP + 1 FREE. 2) Khởi tạo worker với `IServiceScopeFactory` test và gọi `RunOnceAsync` tại mốc UTC cố định: utcNow = 2026-12-19T16:59:00Z. 3) Ghi nhận giá trị số nguyên trả về (số thông báo phát thành công trong chu kỳ). 4) Truy vấn bảng `Notifications`, `NotificationSchedules`/`NotificationRecipients` và spy SignalR/FCM/SMTP: Kiểm tra số thông báo phát ra, `LastTriggeredUtc` và định dạng `EventKey`. 5) Gọi lại `RunOnceAsync` thêm lần nữa trong cùng kỳ/cửa sổ để xác nhận chống gửi trùng (idempotency = 0). |
| 7 | **Dữ liệu để kiểm thử** | Seed: Schedule DAILY 23:59 offset=420, Audience='ALL', SendEmail=true, SMTP bật; seed 1 VIP + 1 FREE; Clock: `utcNow = 2026-12-19T16:59:00Z`. |
| 8 | **Kết quả mong đợi** | Phát đúng cho tệp `ALL` qua cả In-App, SignalR, FCM lẫn SMTP Email; cập nhật `LastTriggeredUtc=2026-12-19T16:59:00Z`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: RecurringNotificationWorker (ExecuteAsync/RunOnceAsync/ResolveDuePeriodKey); NotificationApplicationService.DispatchScheduleAsync. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 47. NOT-SCHEDULE-0047 — RecurringNotificationWorker — Biên sớm 1 phút (UTC+7 Việt Nam, 23:59, Audience=VIP) tại `2026-12-19T16:58:00Z` -> chưa kích hoạt [NOT-SCHEDULE-0047]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 47 |
| 2 | **ID/Mã kiểm thử** | NOT-SCHEDULE-0047 |
| 3 | **Tên kiểm thử** | RecurringNotificationWorker — Biên sớm 1 phút (UTC+7 Việt Nam, 23:59, Audience=VIP) tại `2026-12-19T16:58:00Z` -> chưa kích hoạt [NOT-SCHEDULE-0047] |
| 4 | **Mô tả kiểm thử** | Xác minh bộ lập lịch thông báo định kỳ hàng ngày/hàng tháng (`RecurringNotificationWorker`): Biên sớm 1 phút (UTC+7 Việt Nam, 23:59, Audience=VIP) tại `2026-12-19T16:58:00Z` -> chưa kích hoạt. |
| 5 | **Môi trường kiểm thử** | Môi trường Worker QA cô lập với đồng hồ UTC cố định (`utcNow` truyền trực tiếp vào `RunOnceAsync`); NotificationDbContext riêng, spy SignalR/FCM/SMTP để đếm chính xác số thông báo phát ra theo từng kỳ `yyyyMMdd` / `yyyyMM` và cửa sổ nhắc hạn 3 ngày; không phụ thuộc đồng hồ hệ thống thực. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp lịch/người nhận: Schedule DAILY 23:59 offset=420, Audience='VIP', IsEnabled=true; seed đủ VIP & FREE. 2) Khởi tạo worker với `IServiceScopeFactory` test và gọi `RunOnceAsync` tại mốc UTC cố định: utcNow = 2026-12-19T16:58:00Z. 3) Ghi nhận giá trị số nguyên trả về (số thông báo phát thành công trong chu kỳ). 4) Truy vấn bảng `Notifications`, `NotificationSchedules`/`NotificationRecipients` và spy SignalR/FCM/SMTP: Kiểm tra số thông báo phát ra, `LastTriggeredUtc` và định dạng `EventKey`. 5) Gọi lại `RunOnceAsync` thêm lần nữa trong cùng kỳ/cửa sổ để xác nhận chống gửi trùng (idempotency = 0). |
| 7 | **Dữ liệu để kiểm thử** | Seed: Schedule DAILY 23:59 offset=420, Audience='VIP', IsEnabled=true; seed đủ VIP & FREE; Clock: `utcNow = 2026-12-19T16:58:00Z`. |
| 8 | **Kết quả mong đợi** | Chưa tới giờ hẹn địa phương (`hasReachedTimeOfDay == false`) -> `RunOnceAsync` trả `0`, 0 bản ghi DB. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: RecurringNotificationWorker (ExecuteAsync/RunOnceAsync/ResolveDuePeriodKey); NotificationApplicationService.DispatchScheduleAsync. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 48. NOT-SCHEDULE-0048 — RecurringNotificationWorker — Biên đúng phút hẹn (UTC+7 Việt Nam, 23:59, Audience=VIP, SendEmail=false) tại `2026-12-19T16:59:00Z` [NOT-SCHEDULE-0048]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 48 |
| 2 | **ID/Mã kiểm thử** | NOT-SCHEDULE-0048 |
| 3 | **Tên kiểm thử** | RecurringNotificationWorker — Biên đúng phút hẹn (UTC+7 Việt Nam, 23:59, Audience=VIP, SendEmail=false) tại `2026-12-19T16:59:00Z` [NOT-SCHEDULE-0048] |
| 4 | **Mô tả kiểm thử** | Xác minh bộ lập lịch thông báo định kỳ hàng ngày/hàng tháng (`RecurringNotificationWorker`): Biên đúng phút hẹn (UTC+7 Việt Nam, 23:59, Audience=VIP, SendEmail=false) tại `2026-12-19T16:59:00Z`. |
| 5 | **Môi trường kiểm thử** | Môi trường Worker QA cô lập với đồng hồ UTC cố định (`utcNow` truyền trực tiếp vào `RunOnceAsync`); NotificationDbContext riêng, spy SignalR/FCM/SMTP để đếm chính xác số thông báo phát ra theo từng kỳ `yyyyMMdd` / `yyyyMM` và cửa sổ nhắc hạn 3 ngày; không phụ thuộc đồng hồ hệ thống thực. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp lịch/người nhận: Schedule DAILY 23:59 offset=420, Audience='VIP', SendEmail=false; seed 1 VIP + 1 FREE. 2) Khởi tạo worker với `IServiceScopeFactory` test và gọi `RunOnceAsync` tại mốc UTC cố định: utcNow = 2026-12-19T16:59:00Z. 3) Ghi nhận giá trị số nguyên trả về (số thông báo phát thành công trong chu kỳ). 4) Truy vấn bảng `Notifications`, `NotificationSchedules`/`NotificationRecipients` và spy SignalR/FCM/SMTP: Kiểm tra số thông báo phát ra, `LastTriggeredUtc` và định dạng `EventKey`. 5) Gọi lại `RunOnceAsync` thêm lần nữa trong cùng kỳ/cửa sổ để xác nhận chống gửi trùng (idempotency = 0). |
| 7 | **Dữ liệu để kiểm thử** | Seed: Schedule DAILY 23:59 offset=420, Audience='VIP', SendEmail=false; seed 1 VIP + 1 FREE; Clock: `utcNow = 2026-12-19T16:59:00Z`. |
| 8 | **Kết quả mong đợi** | Phát đúng cho tệp `VIP` (`1` người nhận), đẩy SignalR+FCM, `emailsSentCount=0`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: RecurringNotificationWorker (ExecuteAsync/RunOnceAsync/ResolveDuePeriodKey); NotificationApplicationService.DispatchScheduleAsync. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 49. NOT-SCHEDULE-0049 — RecurringNotificationWorker — Biên đúng phút hẹn (UTC+7 Việt Nam, 23:59, Audience=VIP, SendEmail=true) tại `2026-12-19T16:59:00Z` [NOT-SCHEDULE-0049]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 49 |
| 2 | **ID/Mã kiểm thử** | NOT-SCHEDULE-0049 |
| 3 | **Tên kiểm thử** | RecurringNotificationWorker — Biên đúng phút hẹn (UTC+7 Việt Nam, 23:59, Audience=VIP, SendEmail=true) tại `2026-12-19T16:59:00Z` [NOT-SCHEDULE-0049] |
| 4 | **Mô tả kiểm thử** | Xác minh bộ lập lịch thông báo định kỳ hàng ngày/hàng tháng (`RecurringNotificationWorker`): Biên đúng phút hẹn (UTC+7 Việt Nam, 23:59, Audience=VIP, SendEmail=true) tại `2026-12-19T16:59:00Z`. |
| 5 | **Môi trường kiểm thử** | Môi trường Worker QA cô lập với đồng hồ UTC cố định (`utcNow` truyền trực tiếp vào `RunOnceAsync`); NotificationDbContext riêng, spy SignalR/FCM/SMTP để đếm chính xác số thông báo phát ra theo từng kỳ `yyyyMMdd` / `yyyyMM` và cửa sổ nhắc hạn 3 ngày; không phụ thuộc đồng hồ hệ thống thực. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp lịch/người nhận: Schedule DAILY 23:59 offset=420, Audience='VIP', SendEmail=true, SMTP bật; seed 1 VIP + 1 FREE. 2) Khởi tạo worker với `IServiceScopeFactory` test và gọi `RunOnceAsync` tại mốc UTC cố định: utcNow = 2026-12-19T16:59:00Z. 3) Ghi nhận giá trị số nguyên trả về (số thông báo phát thành công trong chu kỳ). 4) Truy vấn bảng `Notifications`, `NotificationSchedules`/`NotificationRecipients` và spy SignalR/FCM/SMTP: Kiểm tra số thông báo phát ra, `LastTriggeredUtc` và định dạng `EventKey`. 5) Gọi lại `RunOnceAsync` thêm lần nữa trong cùng kỳ/cửa sổ để xác nhận chống gửi trùng (idempotency = 0). |
| 7 | **Dữ liệu để kiểm thử** | Seed: Schedule DAILY 23:59 offset=420, Audience='VIP', SendEmail=true, SMTP bật; seed 1 VIP + 1 FREE; Clock: `utcNow = 2026-12-19T16:59:00Z`. |
| 8 | **Kết quả mong đợi** | Phát đúng cho tệp `VIP` qua cả In-App, SignalR, FCM lẫn SMTP Email; cập nhật `LastTriggeredUtc=2026-12-19T16:59:00Z`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: RecurringNotificationWorker (ExecuteAsync/RunOnceAsync/ResolveDuePeriodKey); NotificationApplicationService.DispatchScheduleAsync. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 50. NOT-SCHEDULE-0050 — RecurringNotificationWorker — Biên sớm 1 phút (UTC+7 Việt Nam, 23:59, Audience=FREE) tại `2026-12-19T16:58:00Z` -> chưa kích hoạt [NOT-SCHEDULE-0050]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 50 |
| 2 | **ID/Mã kiểm thử** | NOT-SCHEDULE-0050 |
| 3 | **Tên kiểm thử** | RecurringNotificationWorker — Biên sớm 1 phút (UTC+7 Việt Nam, 23:59, Audience=FREE) tại `2026-12-19T16:58:00Z` -> chưa kích hoạt [NOT-SCHEDULE-0050] |
| 4 | **Mô tả kiểm thử** | Xác minh bộ lập lịch thông báo định kỳ hàng ngày/hàng tháng (`RecurringNotificationWorker`): Biên sớm 1 phút (UTC+7 Việt Nam, 23:59, Audience=FREE) tại `2026-12-19T16:58:00Z` -> chưa kích hoạt. |
| 5 | **Môi trường kiểm thử** | Môi trường Worker QA cô lập với đồng hồ UTC cố định (`utcNow` truyền trực tiếp vào `RunOnceAsync`); NotificationDbContext riêng, spy SignalR/FCM/SMTP để đếm chính xác số thông báo phát ra theo từng kỳ `yyyyMMdd` / `yyyyMM` và cửa sổ nhắc hạn 3 ngày; không phụ thuộc đồng hồ hệ thống thực. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp lịch/người nhận: Schedule DAILY 23:59 offset=420, Audience='FREE', IsEnabled=true; seed đủ VIP & FREE. 2) Khởi tạo worker với `IServiceScopeFactory` test và gọi `RunOnceAsync` tại mốc UTC cố định: utcNow = 2026-12-19T16:58:00Z. 3) Ghi nhận giá trị số nguyên trả về (số thông báo phát thành công trong chu kỳ). 4) Truy vấn bảng `Notifications`, `NotificationSchedules`/`NotificationRecipients` và spy SignalR/FCM/SMTP: Kiểm tra số thông báo phát ra, `LastTriggeredUtc` và định dạng `EventKey`. 5) Gọi lại `RunOnceAsync` thêm lần nữa trong cùng kỳ/cửa sổ để xác nhận chống gửi trùng (idempotency = 0). |
| 7 | **Dữ liệu để kiểm thử** | Seed: Schedule DAILY 23:59 offset=420, Audience='FREE', IsEnabled=true; seed đủ VIP & FREE; Clock: `utcNow = 2026-12-19T16:58:00Z`. |
| 8 | **Kết quả mong đợi** | Chưa tới giờ hẹn địa phương (`hasReachedTimeOfDay == false`) -> `RunOnceAsync` trả `0`, 0 bản ghi DB. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: RecurringNotificationWorker (ExecuteAsync/RunOnceAsync/ResolveDuePeriodKey); NotificationApplicationService.DispatchScheduleAsync. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 51. NOT-SCHEDULE-0051 — RecurringNotificationWorker — Biên đúng phút hẹn (UTC+7 Việt Nam, 23:59, Audience=FREE, SendEmail=false) tại `2026-12-19T16:59:00Z` [NOT-SCHEDULE-0051]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 51 |
| 2 | **ID/Mã kiểm thử** | NOT-SCHEDULE-0051 |
| 3 | **Tên kiểm thử** | RecurringNotificationWorker — Biên đúng phút hẹn (UTC+7 Việt Nam, 23:59, Audience=FREE, SendEmail=false) tại `2026-12-19T16:59:00Z` [NOT-SCHEDULE-0051] |
| 4 | **Mô tả kiểm thử** | Xác minh bộ lập lịch thông báo định kỳ hàng ngày/hàng tháng (`RecurringNotificationWorker`): Biên đúng phút hẹn (UTC+7 Việt Nam, 23:59, Audience=FREE, SendEmail=false) tại `2026-12-19T16:59:00Z`. |
| 5 | **Môi trường kiểm thử** | Môi trường Worker QA cô lập với đồng hồ UTC cố định (`utcNow` truyền trực tiếp vào `RunOnceAsync`); NotificationDbContext riêng, spy SignalR/FCM/SMTP để đếm chính xác số thông báo phát ra theo từng kỳ `yyyyMMdd` / `yyyyMM` và cửa sổ nhắc hạn 3 ngày; không phụ thuộc đồng hồ hệ thống thực. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp lịch/người nhận: Schedule DAILY 23:59 offset=420, Audience='FREE', SendEmail=false; seed 1 VIP + 1 FREE. 2) Khởi tạo worker với `IServiceScopeFactory` test và gọi `RunOnceAsync` tại mốc UTC cố định: utcNow = 2026-12-19T16:59:00Z. 3) Ghi nhận giá trị số nguyên trả về (số thông báo phát thành công trong chu kỳ). 4) Truy vấn bảng `Notifications`, `NotificationSchedules`/`NotificationRecipients` và spy SignalR/FCM/SMTP: Kiểm tra số thông báo phát ra, `LastTriggeredUtc` và định dạng `EventKey`. 5) Gọi lại `RunOnceAsync` thêm lần nữa trong cùng kỳ/cửa sổ để xác nhận chống gửi trùng (idempotency = 0). |
| 7 | **Dữ liệu để kiểm thử** | Seed: Schedule DAILY 23:59 offset=420, Audience='FREE', SendEmail=false; seed 1 VIP + 1 FREE; Clock: `utcNow = 2026-12-19T16:59:00Z`. |
| 8 | **Kết quả mong đợi** | Phát đúng cho tệp `FREE` (`1` người nhận), đẩy SignalR+FCM, `emailsSentCount=0`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: RecurringNotificationWorker (ExecuteAsync/RunOnceAsync/ResolveDuePeriodKey); NotificationApplicationService.DispatchScheduleAsync. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 52. NOT-SCHEDULE-0052 — RecurringNotificationWorker — Biên đúng phút hẹn (UTC+7 Việt Nam, 23:59, Audience=FREE, SendEmail=true) tại `2026-12-19T16:59:00Z` [NOT-SCHEDULE-0052]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 52 |
| 2 | **ID/Mã kiểm thử** | NOT-SCHEDULE-0052 |
| 3 | **Tên kiểm thử** | RecurringNotificationWorker — Biên đúng phút hẹn (UTC+7 Việt Nam, 23:59, Audience=FREE, SendEmail=true) tại `2026-12-19T16:59:00Z` [NOT-SCHEDULE-0052] |
| 4 | **Mô tả kiểm thử** | Xác minh bộ lập lịch thông báo định kỳ hàng ngày/hàng tháng (`RecurringNotificationWorker`): Biên đúng phút hẹn (UTC+7 Việt Nam, 23:59, Audience=FREE, SendEmail=true) tại `2026-12-19T16:59:00Z`. |
| 5 | **Môi trường kiểm thử** | Môi trường Worker QA cô lập với đồng hồ UTC cố định (`utcNow` truyền trực tiếp vào `RunOnceAsync`); NotificationDbContext riêng, spy SignalR/FCM/SMTP để đếm chính xác số thông báo phát ra theo từng kỳ `yyyyMMdd` / `yyyyMM` và cửa sổ nhắc hạn 3 ngày; không phụ thuộc đồng hồ hệ thống thực. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp lịch/người nhận: Schedule DAILY 23:59 offset=420, Audience='FREE', SendEmail=true, SMTP bật; seed 1 VIP + 1 FREE. 2) Khởi tạo worker với `IServiceScopeFactory` test và gọi `RunOnceAsync` tại mốc UTC cố định: utcNow = 2026-12-19T16:59:00Z. 3) Ghi nhận giá trị số nguyên trả về (số thông báo phát thành công trong chu kỳ). 4) Truy vấn bảng `Notifications`, `NotificationSchedules`/`NotificationRecipients` và spy SignalR/FCM/SMTP: Kiểm tra số thông báo phát ra, `LastTriggeredUtc` và định dạng `EventKey`. 5) Gọi lại `RunOnceAsync` thêm lần nữa trong cùng kỳ/cửa sổ để xác nhận chống gửi trùng (idempotency = 0). |
| 7 | **Dữ liệu để kiểm thử** | Seed: Schedule DAILY 23:59 offset=420, Audience='FREE', SendEmail=true, SMTP bật; seed 1 VIP + 1 FREE; Clock: `utcNow = 2026-12-19T16:59:00Z`. |
| 8 | **Kết quả mong đợi** | Phát đúng cho tệp `FREE` qua cả In-App, SignalR, FCM lẫn SMTP Email; cập nhật `LastTriggeredUtc=2026-12-19T16:59:00Z`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: RecurringNotificationWorker (ExecuteAsync/RunOnceAsync/ResolveDuePeriodKey); NotificationApplicationService.DispatchScheduleAsync. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 53. NOT-SCHEDULE-0053 — RecurringNotificationWorker — Biên sớm 1 phút (UTC-5 New York, 09:15, Audience=ALL) tại `2026-12-19T14:14:00Z` -> chưa kích hoạt [NOT-SCHEDULE-0053]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 53 |
| 2 | **ID/Mã kiểm thử** | NOT-SCHEDULE-0053 |
| 3 | **Tên kiểm thử** | RecurringNotificationWorker — Biên sớm 1 phút (UTC-5 New York, 09:15, Audience=ALL) tại `2026-12-19T14:14:00Z` -> chưa kích hoạt [NOT-SCHEDULE-0053] |
| 4 | **Mô tả kiểm thử** | Xác minh bộ lập lịch thông báo định kỳ hàng ngày/hàng tháng (`RecurringNotificationWorker`): Biên sớm 1 phút (UTC-5 New York, 09:15, Audience=ALL) tại `2026-12-19T14:14:00Z` -> chưa kích hoạt. |
| 5 | **Môi trường kiểm thử** | Môi trường Worker QA cô lập với đồng hồ UTC cố định (`utcNow` truyền trực tiếp vào `RunOnceAsync`); NotificationDbContext riêng, spy SignalR/FCM/SMTP để đếm chính xác số thông báo phát ra theo từng kỳ `yyyyMMdd` / `yyyyMM` và cửa sổ nhắc hạn 3 ngày; không phụ thuộc đồng hồ hệ thống thực. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp lịch/người nhận: Schedule DAILY 09:15 offset=-300, Audience='ALL', IsEnabled=true; seed đủ VIP & FREE. 2) Khởi tạo worker với `IServiceScopeFactory` test và gọi `RunOnceAsync` tại mốc UTC cố định: utcNow = 2026-12-19T14:14:00Z. 3) Ghi nhận giá trị số nguyên trả về (số thông báo phát thành công trong chu kỳ). 4) Truy vấn bảng `Notifications`, `NotificationSchedules`/`NotificationRecipients` và spy SignalR/FCM/SMTP: Kiểm tra số thông báo phát ra, `LastTriggeredUtc` và định dạng `EventKey`. 5) Gọi lại `RunOnceAsync` thêm lần nữa trong cùng kỳ/cửa sổ để xác nhận chống gửi trùng (idempotency = 0). |
| 7 | **Dữ liệu để kiểm thử** | Seed: Schedule DAILY 09:15 offset=-300, Audience='ALL', IsEnabled=true; seed đủ VIP & FREE; Clock: `utcNow = 2026-12-19T14:14:00Z`. |
| 8 | **Kết quả mong đợi** | Chưa tới giờ hẹn địa phương (`hasReachedTimeOfDay == false`) -> `RunOnceAsync` trả `0`, 0 bản ghi DB. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: RecurringNotificationWorker (ExecuteAsync/RunOnceAsync/ResolveDuePeriodKey); NotificationApplicationService.DispatchScheduleAsync. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 54. NOT-SCHEDULE-0054 — RecurringNotificationWorker — Biên đúng phút hẹn (UTC-5 New York, 09:15, Audience=ALL, SendEmail=false) tại `2026-12-19T14:15:00Z` [NOT-SCHEDULE-0054]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 54 |
| 2 | **ID/Mã kiểm thử** | NOT-SCHEDULE-0054 |
| 3 | **Tên kiểm thử** | RecurringNotificationWorker — Biên đúng phút hẹn (UTC-5 New York, 09:15, Audience=ALL, SendEmail=false) tại `2026-12-19T14:15:00Z` [NOT-SCHEDULE-0054] |
| 4 | **Mô tả kiểm thử** | Xác minh bộ lập lịch thông báo định kỳ hàng ngày/hàng tháng (`RecurringNotificationWorker`): Biên đúng phút hẹn (UTC-5 New York, 09:15, Audience=ALL, SendEmail=false) tại `2026-12-19T14:15:00Z`. |
| 5 | **Môi trường kiểm thử** | Môi trường Worker QA cô lập với đồng hồ UTC cố định (`utcNow` truyền trực tiếp vào `RunOnceAsync`); NotificationDbContext riêng, spy SignalR/FCM/SMTP để đếm chính xác số thông báo phát ra theo từng kỳ `yyyyMMdd` / `yyyyMM` và cửa sổ nhắc hạn 3 ngày; không phụ thuộc đồng hồ hệ thống thực. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp lịch/người nhận: Schedule DAILY 09:15 offset=-300, Audience='ALL', SendEmail=false; seed 1 VIP + 1 FREE. 2) Khởi tạo worker với `IServiceScopeFactory` test và gọi `RunOnceAsync` tại mốc UTC cố định: utcNow = 2026-12-19T14:15:00Z. 3) Ghi nhận giá trị số nguyên trả về (số thông báo phát thành công trong chu kỳ). 4) Truy vấn bảng `Notifications`, `NotificationSchedules`/`NotificationRecipients` và spy SignalR/FCM/SMTP: Kiểm tra số thông báo phát ra, `LastTriggeredUtc` và định dạng `EventKey`. 5) Gọi lại `RunOnceAsync` thêm lần nữa trong cùng kỳ/cửa sổ để xác nhận chống gửi trùng (idempotency = 0). |
| 7 | **Dữ liệu để kiểm thử** | Seed: Schedule DAILY 09:15 offset=-300, Audience='ALL', SendEmail=false; seed 1 VIP + 1 FREE; Clock: `utcNow = 2026-12-19T14:15:00Z`. |
| 8 | **Kết quả mong đợi** | Phát đúng cho tệp `ALL` (`2` người nhận), đẩy SignalR+FCM, `emailsSentCount=0`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: RecurringNotificationWorker (ExecuteAsync/RunOnceAsync/ResolveDuePeriodKey); NotificationApplicationService.DispatchScheduleAsync. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 55. NOT-SCHEDULE-0055 — RecurringNotificationWorker — Biên đúng phút hẹn (UTC-5 New York, 09:15, Audience=ALL, SendEmail=true) tại `2026-12-19T14:15:00Z` [NOT-SCHEDULE-0055]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 55 |
| 2 | **ID/Mã kiểm thử** | NOT-SCHEDULE-0055 |
| 3 | **Tên kiểm thử** | RecurringNotificationWorker — Biên đúng phút hẹn (UTC-5 New York, 09:15, Audience=ALL, SendEmail=true) tại `2026-12-19T14:15:00Z` [NOT-SCHEDULE-0055] |
| 4 | **Mô tả kiểm thử** | Xác minh bộ lập lịch thông báo định kỳ hàng ngày/hàng tháng (`RecurringNotificationWorker`): Biên đúng phút hẹn (UTC-5 New York, 09:15, Audience=ALL, SendEmail=true) tại `2026-12-19T14:15:00Z`. |
| 5 | **Môi trường kiểm thử** | Môi trường Worker QA cô lập với đồng hồ UTC cố định (`utcNow` truyền trực tiếp vào `RunOnceAsync`); NotificationDbContext riêng, spy SignalR/FCM/SMTP để đếm chính xác số thông báo phát ra theo từng kỳ `yyyyMMdd` / `yyyyMM` và cửa sổ nhắc hạn 3 ngày; không phụ thuộc đồng hồ hệ thống thực. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp lịch/người nhận: Schedule DAILY 09:15 offset=-300, Audience='ALL', SendEmail=true, SMTP bật; seed 1 VIP + 1 FREE. 2) Khởi tạo worker với `IServiceScopeFactory` test và gọi `RunOnceAsync` tại mốc UTC cố định: utcNow = 2026-12-19T14:15:00Z. 3) Ghi nhận giá trị số nguyên trả về (số thông báo phát thành công trong chu kỳ). 4) Truy vấn bảng `Notifications`, `NotificationSchedules`/`NotificationRecipients` và spy SignalR/FCM/SMTP: Kiểm tra số thông báo phát ra, `LastTriggeredUtc` và định dạng `EventKey`. 5) Gọi lại `RunOnceAsync` thêm lần nữa trong cùng kỳ/cửa sổ để xác nhận chống gửi trùng (idempotency = 0). |
| 7 | **Dữ liệu để kiểm thử** | Seed: Schedule DAILY 09:15 offset=-300, Audience='ALL', SendEmail=true, SMTP bật; seed 1 VIP + 1 FREE; Clock: `utcNow = 2026-12-19T14:15:00Z`. |
| 8 | **Kết quả mong đợi** | Phát đúng cho tệp `ALL` qua cả In-App, SignalR, FCM lẫn SMTP Email; cập nhật `LastTriggeredUtc=2026-12-19T14:15:00Z`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: RecurringNotificationWorker (ExecuteAsync/RunOnceAsync/ResolveDuePeriodKey); NotificationApplicationService.DispatchScheduleAsync. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 56. NOT-SCHEDULE-0056 — RecurringNotificationWorker — Biên sớm 1 phút (UTC-5 New York, 09:15, Audience=VIP) tại `2026-12-19T14:14:00Z` -> chưa kích hoạt [NOT-SCHEDULE-0056]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 56 |
| 2 | **ID/Mã kiểm thử** | NOT-SCHEDULE-0056 |
| 3 | **Tên kiểm thử** | RecurringNotificationWorker — Biên sớm 1 phút (UTC-5 New York, 09:15, Audience=VIP) tại `2026-12-19T14:14:00Z` -> chưa kích hoạt [NOT-SCHEDULE-0056] |
| 4 | **Mô tả kiểm thử** | Xác minh bộ lập lịch thông báo định kỳ hàng ngày/hàng tháng (`RecurringNotificationWorker`): Biên sớm 1 phút (UTC-5 New York, 09:15, Audience=VIP) tại `2026-12-19T14:14:00Z` -> chưa kích hoạt. |
| 5 | **Môi trường kiểm thử** | Môi trường Worker QA cô lập với đồng hồ UTC cố định (`utcNow` truyền trực tiếp vào `RunOnceAsync`); NotificationDbContext riêng, spy SignalR/FCM/SMTP để đếm chính xác số thông báo phát ra theo từng kỳ `yyyyMMdd` / `yyyyMM` và cửa sổ nhắc hạn 3 ngày; không phụ thuộc đồng hồ hệ thống thực. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp lịch/người nhận: Schedule DAILY 09:15 offset=-300, Audience='VIP', IsEnabled=true; seed đủ VIP & FREE. 2) Khởi tạo worker với `IServiceScopeFactory` test và gọi `RunOnceAsync` tại mốc UTC cố định: utcNow = 2026-12-19T14:14:00Z. 3) Ghi nhận giá trị số nguyên trả về (số thông báo phát thành công trong chu kỳ). 4) Truy vấn bảng `Notifications`, `NotificationSchedules`/`NotificationRecipients` và spy SignalR/FCM/SMTP: Kiểm tra số thông báo phát ra, `LastTriggeredUtc` và định dạng `EventKey`. 5) Gọi lại `RunOnceAsync` thêm lần nữa trong cùng kỳ/cửa sổ để xác nhận chống gửi trùng (idempotency = 0). |
| 7 | **Dữ liệu để kiểm thử** | Seed: Schedule DAILY 09:15 offset=-300, Audience='VIP', IsEnabled=true; seed đủ VIP & FREE; Clock: `utcNow = 2026-12-19T14:14:00Z`. |
| 8 | **Kết quả mong đợi** | Chưa tới giờ hẹn địa phương (`hasReachedTimeOfDay == false`) -> `RunOnceAsync` trả `0`, 0 bản ghi DB. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: RecurringNotificationWorker (ExecuteAsync/RunOnceAsync/ResolveDuePeriodKey); NotificationApplicationService.DispatchScheduleAsync. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 57. NOT-SCHEDULE-0057 — RecurringNotificationWorker — Biên đúng phút hẹn (UTC-5 New York, 09:15, Audience=VIP, SendEmail=false) tại `2026-12-19T14:15:00Z` [NOT-SCHEDULE-0057]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 57 |
| 2 | **ID/Mã kiểm thử** | NOT-SCHEDULE-0057 |
| 3 | **Tên kiểm thử** | RecurringNotificationWorker — Biên đúng phút hẹn (UTC-5 New York, 09:15, Audience=VIP, SendEmail=false) tại `2026-12-19T14:15:00Z` [NOT-SCHEDULE-0057] |
| 4 | **Mô tả kiểm thử** | Xác minh bộ lập lịch thông báo định kỳ hàng ngày/hàng tháng (`RecurringNotificationWorker`): Biên đúng phút hẹn (UTC-5 New York, 09:15, Audience=VIP, SendEmail=false) tại `2026-12-19T14:15:00Z`. |
| 5 | **Môi trường kiểm thử** | Môi trường Worker QA cô lập với đồng hồ UTC cố định (`utcNow` truyền trực tiếp vào `RunOnceAsync`); NotificationDbContext riêng, spy SignalR/FCM/SMTP để đếm chính xác số thông báo phát ra theo từng kỳ `yyyyMMdd` / `yyyyMM` và cửa sổ nhắc hạn 3 ngày; không phụ thuộc đồng hồ hệ thống thực. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp lịch/người nhận: Schedule DAILY 09:15 offset=-300, Audience='VIP', SendEmail=false; seed 1 VIP + 1 FREE. 2) Khởi tạo worker với `IServiceScopeFactory` test và gọi `RunOnceAsync` tại mốc UTC cố định: utcNow = 2026-12-19T14:15:00Z. 3) Ghi nhận giá trị số nguyên trả về (số thông báo phát thành công trong chu kỳ). 4) Truy vấn bảng `Notifications`, `NotificationSchedules`/`NotificationRecipients` và spy SignalR/FCM/SMTP: Kiểm tra số thông báo phát ra, `LastTriggeredUtc` và định dạng `EventKey`. 5) Gọi lại `RunOnceAsync` thêm lần nữa trong cùng kỳ/cửa sổ để xác nhận chống gửi trùng (idempotency = 0). |
| 7 | **Dữ liệu để kiểm thử** | Seed: Schedule DAILY 09:15 offset=-300, Audience='VIP', SendEmail=false; seed 1 VIP + 1 FREE; Clock: `utcNow = 2026-12-19T14:15:00Z`. |
| 8 | **Kết quả mong đợi** | Phát đúng cho tệp `VIP` (`1` người nhận), đẩy SignalR+FCM, `emailsSentCount=0`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: RecurringNotificationWorker (ExecuteAsync/RunOnceAsync/ResolveDuePeriodKey); NotificationApplicationService.DispatchScheduleAsync. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 58. NOT-SCHEDULE-0058 — RecurringNotificationWorker — Biên đúng phút hẹn (UTC-5 New York, 09:15, Audience=VIP, SendEmail=true) tại `2026-12-19T14:15:00Z` [NOT-SCHEDULE-0058]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 58 |
| 2 | **ID/Mã kiểm thử** | NOT-SCHEDULE-0058 |
| 3 | **Tên kiểm thử** | RecurringNotificationWorker — Biên đúng phút hẹn (UTC-5 New York, 09:15, Audience=VIP, SendEmail=true) tại `2026-12-19T14:15:00Z` [NOT-SCHEDULE-0058] |
| 4 | **Mô tả kiểm thử** | Xác minh bộ lập lịch thông báo định kỳ hàng ngày/hàng tháng (`RecurringNotificationWorker`): Biên đúng phút hẹn (UTC-5 New York, 09:15, Audience=VIP, SendEmail=true) tại `2026-12-19T14:15:00Z`. |
| 5 | **Môi trường kiểm thử** | Môi trường Worker QA cô lập với đồng hồ UTC cố định (`utcNow` truyền trực tiếp vào `RunOnceAsync`); NotificationDbContext riêng, spy SignalR/FCM/SMTP để đếm chính xác số thông báo phát ra theo từng kỳ `yyyyMMdd` / `yyyyMM` và cửa sổ nhắc hạn 3 ngày; không phụ thuộc đồng hồ hệ thống thực. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp lịch/người nhận: Schedule DAILY 09:15 offset=-300, Audience='VIP', SendEmail=true, SMTP bật; seed 1 VIP + 1 FREE. 2) Khởi tạo worker với `IServiceScopeFactory` test và gọi `RunOnceAsync` tại mốc UTC cố định: utcNow = 2026-12-19T14:15:00Z. 3) Ghi nhận giá trị số nguyên trả về (số thông báo phát thành công trong chu kỳ). 4) Truy vấn bảng `Notifications`, `NotificationSchedules`/`NotificationRecipients` và spy SignalR/FCM/SMTP: Kiểm tra số thông báo phát ra, `LastTriggeredUtc` và định dạng `EventKey`. 5) Gọi lại `RunOnceAsync` thêm lần nữa trong cùng kỳ/cửa sổ để xác nhận chống gửi trùng (idempotency = 0). |
| 7 | **Dữ liệu để kiểm thử** | Seed: Schedule DAILY 09:15 offset=-300, Audience='VIP', SendEmail=true, SMTP bật; seed 1 VIP + 1 FREE; Clock: `utcNow = 2026-12-19T14:15:00Z`. |
| 8 | **Kết quả mong đợi** | Phát đúng cho tệp `VIP` qua cả In-App, SignalR, FCM lẫn SMTP Email; cập nhật `LastTriggeredUtc=2026-12-19T14:15:00Z`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: RecurringNotificationWorker (ExecuteAsync/RunOnceAsync/ResolveDuePeriodKey); NotificationApplicationService.DispatchScheduleAsync. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 59. NOT-SCHEDULE-0059 — RecurringNotificationWorker — Biên sớm 1 phút (UTC-5 New York, 09:15, Audience=FREE) tại `2026-12-19T14:14:00Z` -> chưa kích hoạt [NOT-SCHEDULE-0059]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 59 |
| 2 | **ID/Mã kiểm thử** | NOT-SCHEDULE-0059 |
| 3 | **Tên kiểm thử** | RecurringNotificationWorker — Biên sớm 1 phút (UTC-5 New York, 09:15, Audience=FREE) tại `2026-12-19T14:14:00Z` -> chưa kích hoạt [NOT-SCHEDULE-0059] |
| 4 | **Mô tả kiểm thử** | Xác minh bộ lập lịch thông báo định kỳ hàng ngày/hàng tháng (`RecurringNotificationWorker`): Biên sớm 1 phút (UTC-5 New York, 09:15, Audience=FREE) tại `2026-12-19T14:14:00Z` -> chưa kích hoạt. |
| 5 | **Môi trường kiểm thử** | Môi trường Worker QA cô lập với đồng hồ UTC cố định (`utcNow` truyền trực tiếp vào `RunOnceAsync`); NotificationDbContext riêng, spy SignalR/FCM/SMTP để đếm chính xác số thông báo phát ra theo từng kỳ `yyyyMMdd` / `yyyyMM` và cửa sổ nhắc hạn 3 ngày; không phụ thuộc đồng hồ hệ thống thực. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp lịch/người nhận: Schedule DAILY 09:15 offset=-300, Audience='FREE', IsEnabled=true; seed đủ VIP & FREE. 2) Khởi tạo worker với `IServiceScopeFactory` test và gọi `RunOnceAsync` tại mốc UTC cố định: utcNow = 2026-12-19T14:14:00Z. 3) Ghi nhận giá trị số nguyên trả về (số thông báo phát thành công trong chu kỳ). 4) Truy vấn bảng `Notifications`, `NotificationSchedules`/`NotificationRecipients` và spy SignalR/FCM/SMTP: Kiểm tra số thông báo phát ra, `LastTriggeredUtc` và định dạng `EventKey`. 5) Gọi lại `RunOnceAsync` thêm lần nữa trong cùng kỳ/cửa sổ để xác nhận chống gửi trùng (idempotency = 0). |
| 7 | **Dữ liệu để kiểm thử** | Seed: Schedule DAILY 09:15 offset=-300, Audience='FREE', IsEnabled=true; seed đủ VIP & FREE; Clock: `utcNow = 2026-12-19T14:14:00Z`. |
| 8 | **Kết quả mong đợi** | Chưa tới giờ hẹn địa phương (`hasReachedTimeOfDay == false`) -> `RunOnceAsync` trả `0`, 0 bản ghi DB. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: RecurringNotificationWorker (ExecuteAsync/RunOnceAsync/ResolveDuePeriodKey); NotificationApplicationService.DispatchScheduleAsync. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 60. NOT-SCHEDULE-0060 — RecurringNotificationWorker — Biên đúng phút hẹn (UTC-5 New York, 09:15, Audience=FREE, SendEmail=false) tại `2026-12-19T14:15:00Z` [NOT-SCHEDULE-0060]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 60 |
| 2 | **ID/Mã kiểm thử** | NOT-SCHEDULE-0060 |
| 3 | **Tên kiểm thử** | RecurringNotificationWorker — Biên đúng phút hẹn (UTC-5 New York, 09:15, Audience=FREE, SendEmail=false) tại `2026-12-19T14:15:00Z` [NOT-SCHEDULE-0060] |
| 4 | **Mô tả kiểm thử** | Xác minh bộ lập lịch thông báo định kỳ hàng ngày/hàng tháng (`RecurringNotificationWorker`): Biên đúng phút hẹn (UTC-5 New York, 09:15, Audience=FREE, SendEmail=false) tại `2026-12-19T14:15:00Z`. |
| 5 | **Môi trường kiểm thử** | Môi trường Worker QA cô lập với đồng hồ UTC cố định (`utcNow` truyền trực tiếp vào `RunOnceAsync`); NotificationDbContext riêng, spy SignalR/FCM/SMTP để đếm chính xác số thông báo phát ra theo từng kỳ `yyyyMMdd` / `yyyyMM` và cửa sổ nhắc hạn 3 ngày; không phụ thuộc đồng hồ hệ thống thực. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp lịch/người nhận: Schedule DAILY 09:15 offset=-300, Audience='FREE', SendEmail=false; seed 1 VIP + 1 FREE. 2) Khởi tạo worker với `IServiceScopeFactory` test và gọi `RunOnceAsync` tại mốc UTC cố định: utcNow = 2026-12-19T14:15:00Z. 3) Ghi nhận giá trị số nguyên trả về (số thông báo phát thành công trong chu kỳ). 4) Truy vấn bảng `Notifications`, `NotificationSchedules`/`NotificationRecipients` và spy SignalR/FCM/SMTP: Kiểm tra số thông báo phát ra, `LastTriggeredUtc` và định dạng `EventKey`. 5) Gọi lại `RunOnceAsync` thêm lần nữa trong cùng kỳ/cửa sổ để xác nhận chống gửi trùng (idempotency = 0). |
| 7 | **Dữ liệu để kiểm thử** | Seed: Schedule DAILY 09:15 offset=-300, Audience='FREE', SendEmail=false; seed 1 VIP + 1 FREE; Clock: `utcNow = 2026-12-19T14:15:00Z`. |
| 8 | **Kết quả mong đợi** | Phát đúng cho tệp `FREE` (`1` người nhận), đẩy SignalR+FCM, `emailsSentCount=0`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: RecurringNotificationWorker (ExecuteAsync/RunOnceAsync/ResolveDuePeriodKey); NotificationApplicationService.DispatchScheduleAsync. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 61. NOT-SCHEDULE-0061 — RecurringNotificationWorker — Biên đúng phút hẹn (UTC-5 New York, 09:15, Audience=FREE, SendEmail=true) tại `2026-12-19T14:15:00Z` [NOT-SCHEDULE-0061]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 61 |
| 2 | **ID/Mã kiểm thử** | NOT-SCHEDULE-0061 |
| 3 | **Tên kiểm thử** | RecurringNotificationWorker — Biên đúng phút hẹn (UTC-5 New York, 09:15, Audience=FREE, SendEmail=true) tại `2026-12-19T14:15:00Z` [NOT-SCHEDULE-0061] |
| 4 | **Mô tả kiểm thử** | Xác minh bộ lập lịch thông báo định kỳ hàng ngày/hàng tháng (`RecurringNotificationWorker`): Biên đúng phút hẹn (UTC-5 New York, 09:15, Audience=FREE, SendEmail=true) tại `2026-12-19T14:15:00Z`. |
| 5 | **Môi trường kiểm thử** | Môi trường Worker QA cô lập với đồng hồ UTC cố định (`utcNow` truyền trực tiếp vào `RunOnceAsync`); NotificationDbContext riêng, spy SignalR/FCM/SMTP để đếm chính xác số thông báo phát ra theo từng kỳ `yyyyMMdd` / `yyyyMM` và cửa sổ nhắc hạn 3 ngày; không phụ thuộc đồng hồ hệ thống thực. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp lịch/người nhận: Schedule DAILY 09:15 offset=-300, Audience='FREE', SendEmail=true, SMTP bật; seed 1 VIP + 1 FREE. 2) Khởi tạo worker với `IServiceScopeFactory` test và gọi `RunOnceAsync` tại mốc UTC cố định: utcNow = 2026-12-19T14:15:00Z. 3) Ghi nhận giá trị số nguyên trả về (số thông báo phát thành công trong chu kỳ). 4) Truy vấn bảng `Notifications`, `NotificationSchedules`/`NotificationRecipients` và spy SignalR/FCM/SMTP: Kiểm tra số thông báo phát ra, `LastTriggeredUtc` và định dạng `EventKey`. 5) Gọi lại `RunOnceAsync` thêm lần nữa trong cùng kỳ/cửa sổ để xác nhận chống gửi trùng (idempotency = 0). |
| 7 | **Dữ liệu để kiểm thử** | Seed: Schedule DAILY 09:15 offset=-300, Audience='FREE', SendEmail=true, SMTP bật; seed 1 VIP + 1 FREE; Clock: `utcNow = 2026-12-19T14:15:00Z`. |
| 8 | **Kết quả mong đợi** | Phát đúng cho tệp `FREE` qua cả In-App, SignalR, FCM lẫn SMTP Email; cập nhật `LastTriggeredUtc=2026-12-19T14:15:00Z`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: RecurringNotificationWorker (ExecuteAsync/RunOnceAsync/ResolveDuePeriodKey); NotificationApplicationService.DispatchScheduleAsync. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 62. NOT-SCHEDULE-0062 — RecurringNotificationWorker — Biên sớm 1 phút (UTC+9 Tokyo, 18:45, Audience=ALL) tại `2026-12-19T09:44:00Z` -> chưa kích hoạt [NOT-SCHEDULE-0062]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 62 |
| 2 | **ID/Mã kiểm thử** | NOT-SCHEDULE-0062 |
| 3 | **Tên kiểm thử** | RecurringNotificationWorker — Biên sớm 1 phút (UTC+9 Tokyo, 18:45, Audience=ALL) tại `2026-12-19T09:44:00Z` -> chưa kích hoạt [NOT-SCHEDULE-0062] |
| 4 | **Mô tả kiểm thử** | Xác minh bộ lập lịch thông báo định kỳ hàng ngày/hàng tháng (`RecurringNotificationWorker`): Biên sớm 1 phút (UTC+9 Tokyo, 18:45, Audience=ALL) tại `2026-12-19T09:44:00Z` -> chưa kích hoạt. |
| 5 | **Môi trường kiểm thử** | Môi trường Worker QA cô lập với đồng hồ UTC cố định (`utcNow` truyền trực tiếp vào `RunOnceAsync`); NotificationDbContext riêng, spy SignalR/FCM/SMTP để đếm chính xác số thông báo phát ra theo từng kỳ `yyyyMMdd` / `yyyyMM` và cửa sổ nhắc hạn 3 ngày; không phụ thuộc đồng hồ hệ thống thực. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp lịch/người nhận: Schedule DAILY 18:45 offset=540, Audience='ALL', IsEnabled=true; seed đủ VIP & FREE. 2) Khởi tạo worker với `IServiceScopeFactory` test và gọi `RunOnceAsync` tại mốc UTC cố định: utcNow = 2026-12-19T09:44:00Z. 3) Ghi nhận giá trị số nguyên trả về (số thông báo phát thành công trong chu kỳ). 4) Truy vấn bảng `Notifications`, `NotificationSchedules`/`NotificationRecipients` và spy SignalR/FCM/SMTP: Kiểm tra số thông báo phát ra, `LastTriggeredUtc` và định dạng `EventKey`. 5) Gọi lại `RunOnceAsync` thêm lần nữa trong cùng kỳ/cửa sổ để xác nhận chống gửi trùng (idempotency = 0). |
| 7 | **Dữ liệu để kiểm thử** | Seed: Schedule DAILY 18:45 offset=540, Audience='ALL', IsEnabled=true; seed đủ VIP & FREE; Clock: `utcNow = 2026-12-19T09:44:00Z`. |
| 8 | **Kết quả mong đợi** | Chưa tới giờ hẹn địa phương (`hasReachedTimeOfDay == false`) -> `RunOnceAsync` trả `0`, 0 bản ghi DB. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: RecurringNotificationWorker (ExecuteAsync/RunOnceAsync/ResolveDuePeriodKey); NotificationApplicationService.DispatchScheduleAsync. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 63. NOT-SCHEDULE-0063 — RecurringNotificationWorker — Biên đúng phút hẹn (UTC+9 Tokyo, 18:45, Audience=ALL, SendEmail=false) tại `2026-12-19T09:45:00Z` [NOT-SCHEDULE-0063]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 63 |
| 2 | **ID/Mã kiểm thử** | NOT-SCHEDULE-0063 |
| 3 | **Tên kiểm thử** | RecurringNotificationWorker — Biên đúng phút hẹn (UTC+9 Tokyo, 18:45, Audience=ALL, SendEmail=false) tại `2026-12-19T09:45:00Z` [NOT-SCHEDULE-0063] |
| 4 | **Mô tả kiểm thử** | Xác minh bộ lập lịch thông báo định kỳ hàng ngày/hàng tháng (`RecurringNotificationWorker`): Biên đúng phút hẹn (UTC+9 Tokyo, 18:45, Audience=ALL, SendEmail=false) tại `2026-12-19T09:45:00Z`. |
| 5 | **Môi trường kiểm thử** | Môi trường Worker QA cô lập với đồng hồ UTC cố định (`utcNow` truyền trực tiếp vào `RunOnceAsync`); NotificationDbContext riêng, spy SignalR/FCM/SMTP để đếm chính xác số thông báo phát ra theo từng kỳ `yyyyMMdd` / `yyyyMM` và cửa sổ nhắc hạn 3 ngày; không phụ thuộc đồng hồ hệ thống thực. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp lịch/người nhận: Schedule DAILY 18:45 offset=540, Audience='ALL', SendEmail=false; seed 1 VIP + 1 FREE. 2) Khởi tạo worker với `IServiceScopeFactory` test và gọi `RunOnceAsync` tại mốc UTC cố định: utcNow = 2026-12-19T09:45:00Z. 3) Ghi nhận giá trị số nguyên trả về (số thông báo phát thành công trong chu kỳ). 4) Truy vấn bảng `Notifications`, `NotificationSchedules`/`NotificationRecipients` và spy SignalR/FCM/SMTP: Kiểm tra số thông báo phát ra, `LastTriggeredUtc` và định dạng `EventKey`. 5) Gọi lại `RunOnceAsync` thêm lần nữa trong cùng kỳ/cửa sổ để xác nhận chống gửi trùng (idempotency = 0). |
| 7 | **Dữ liệu để kiểm thử** | Seed: Schedule DAILY 18:45 offset=540, Audience='ALL', SendEmail=false; seed 1 VIP + 1 FREE; Clock: `utcNow = 2026-12-19T09:45:00Z`. |
| 8 | **Kết quả mong đợi** | Phát đúng cho tệp `ALL` (`2` người nhận), đẩy SignalR+FCM, `emailsSentCount=0`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: RecurringNotificationWorker (ExecuteAsync/RunOnceAsync/ResolveDuePeriodKey); NotificationApplicationService.DispatchScheduleAsync. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 64. NOT-SCHEDULE-0064 — RecurringNotificationWorker — Biên đúng phút hẹn (UTC+9 Tokyo, 18:45, Audience=ALL, SendEmail=true) tại `2026-12-19T09:45:00Z` [NOT-SCHEDULE-0064]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 64 |
| 2 | **ID/Mã kiểm thử** | NOT-SCHEDULE-0064 |
| 3 | **Tên kiểm thử** | RecurringNotificationWorker — Biên đúng phút hẹn (UTC+9 Tokyo, 18:45, Audience=ALL, SendEmail=true) tại `2026-12-19T09:45:00Z` [NOT-SCHEDULE-0064] |
| 4 | **Mô tả kiểm thử** | Xác minh bộ lập lịch thông báo định kỳ hàng ngày/hàng tháng (`RecurringNotificationWorker`): Biên đúng phút hẹn (UTC+9 Tokyo, 18:45, Audience=ALL, SendEmail=true) tại `2026-12-19T09:45:00Z`. |
| 5 | **Môi trường kiểm thử** | Môi trường Worker QA cô lập với đồng hồ UTC cố định (`utcNow` truyền trực tiếp vào `RunOnceAsync`); NotificationDbContext riêng, spy SignalR/FCM/SMTP để đếm chính xác số thông báo phát ra theo từng kỳ `yyyyMMdd` / `yyyyMM` và cửa sổ nhắc hạn 3 ngày; không phụ thuộc đồng hồ hệ thống thực. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp lịch/người nhận: Schedule DAILY 18:45 offset=540, Audience='ALL', SendEmail=true, SMTP bật; seed 1 VIP + 1 FREE. 2) Khởi tạo worker với `IServiceScopeFactory` test và gọi `RunOnceAsync` tại mốc UTC cố định: utcNow = 2026-12-19T09:45:00Z. 3) Ghi nhận giá trị số nguyên trả về (số thông báo phát thành công trong chu kỳ). 4) Truy vấn bảng `Notifications`, `NotificationSchedules`/`NotificationRecipients` và spy SignalR/FCM/SMTP: Kiểm tra số thông báo phát ra, `LastTriggeredUtc` và định dạng `EventKey`. 5) Gọi lại `RunOnceAsync` thêm lần nữa trong cùng kỳ/cửa sổ để xác nhận chống gửi trùng (idempotency = 0). |
| 7 | **Dữ liệu để kiểm thử** | Seed: Schedule DAILY 18:45 offset=540, Audience='ALL', SendEmail=true, SMTP bật; seed 1 VIP + 1 FREE; Clock: `utcNow = 2026-12-19T09:45:00Z`. |
| 8 | **Kết quả mong đợi** | Phát đúng cho tệp `ALL` qua cả In-App, SignalR, FCM lẫn SMTP Email; cập nhật `LastTriggeredUtc=2026-12-19T09:45:00Z`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: RecurringNotificationWorker (ExecuteAsync/RunOnceAsync/ResolveDuePeriodKey); NotificationApplicationService.DispatchScheduleAsync. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 65. NOT-SCHEDULE-0065 — RecurringNotificationWorker — Biên sớm 1 phút (UTC+9 Tokyo, 18:45, Audience=VIP) tại `2026-12-19T09:44:00Z` -> chưa kích hoạt [NOT-SCHEDULE-0065]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 65 |
| 2 | **ID/Mã kiểm thử** | NOT-SCHEDULE-0065 |
| 3 | **Tên kiểm thử** | RecurringNotificationWorker — Biên sớm 1 phút (UTC+9 Tokyo, 18:45, Audience=VIP) tại `2026-12-19T09:44:00Z` -> chưa kích hoạt [NOT-SCHEDULE-0065] |
| 4 | **Mô tả kiểm thử** | Xác minh bộ lập lịch thông báo định kỳ hàng ngày/hàng tháng (`RecurringNotificationWorker`): Biên sớm 1 phút (UTC+9 Tokyo, 18:45, Audience=VIP) tại `2026-12-19T09:44:00Z` -> chưa kích hoạt. |
| 5 | **Môi trường kiểm thử** | Môi trường Worker QA cô lập với đồng hồ UTC cố định (`utcNow` truyền trực tiếp vào `RunOnceAsync`); NotificationDbContext riêng, spy SignalR/FCM/SMTP để đếm chính xác số thông báo phát ra theo từng kỳ `yyyyMMdd` / `yyyyMM` và cửa sổ nhắc hạn 3 ngày; không phụ thuộc đồng hồ hệ thống thực. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp lịch/người nhận: Schedule DAILY 18:45 offset=540, Audience='VIP', IsEnabled=true; seed đủ VIP & FREE. 2) Khởi tạo worker với `IServiceScopeFactory` test và gọi `RunOnceAsync` tại mốc UTC cố định: utcNow = 2026-12-19T09:44:00Z. 3) Ghi nhận giá trị số nguyên trả về (số thông báo phát thành công trong chu kỳ). 4) Truy vấn bảng `Notifications`, `NotificationSchedules`/`NotificationRecipients` và spy SignalR/FCM/SMTP: Kiểm tra số thông báo phát ra, `LastTriggeredUtc` và định dạng `EventKey`. 5) Gọi lại `RunOnceAsync` thêm lần nữa trong cùng kỳ/cửa sổ để xác nhận chống gửi trùng (idempotency = 0). |
| 7 | **Dữ liệu để kiểm thử** | Seed: Schedule DAILY 18:45 offset=540, Audience='VIP', IsEnabled=true; seed đủ VIP & FREE; Clock: `utcNow = 2026-12-19T09:44:00Z`. |
| 8 | **Kết quả mong đợi** | Chưa tới giờ hẹn địa phương (`hasReachedTimeOfDay == false`) -> `RunOnceAsync` trả `0`, 0 bản ghi DB. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: RecurringNotificationWorker (ExecuteAsync/RunOnceAsync/ResolveDuePeriodKey); NotificationApplicationService.DispatchScheduleAsync. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 66. NOT-SCHEDULE-0066 — RecurringNotificationWorker — Biên đúng phút hẹn (UTC+9 Tokyo, 18:45, Audience=VIP, SendEmail=false) tại `2026-12-19T09:45:00Z` [NOT-SCHEDULE-0066]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 66 |
| 2 | **ID/Mã kiểm thử** | NOT-SCHEDULE-0066 |
| 3 | **Tên kiểm thử** | RecurringNotificationWorker — Biên đúng phút hẹn (UTC+9 Tokyo, 18:45, Audience=VIP, SendEmail=false) tại `2026-12-19T09:45:00Z` [NOT-SCHEDULE-0066] |
| 4 | **Mô tả kiểm thử** | Xác minh bộ lập lịch thông báo định kỳ hàng ngày/hàng tháng (`RecurringNotificationWorker`): Biên đúng phút hẹn (UTC+9 Tokyo, 18:45, Audience=VIP, SendEmail=false) tại `2026-12-19T09:45:00Z`. |
| 5 | **Môi trường kiểm thử** | Môi trường Worker QA cô lập với đồng hồ UTC cố định (`utcNow` truyền trực tiếp vào `RunOnceAsync`); NotificationDbContext riêng, spy SignalR/FCM/SMTP để đếm chính xác số thông báo phát ra theo từng kỳ `yyyyMMdd` / `yyyyMM` và cửa sổ nhắc hạn 3 ngày; không phụ thuộc đồng hồ hệ thống thực. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp lịch/người nhận: Schedule DAILY 18:45 offset=540, Audience='VIP', SendEmail=false; seed 1 VIP + 1 FREE. 2) Khởi tạo worker với `IServiceScopeFactory` test và gọi `RunOnceAsync` tại mốc UTC cố định: utcNow = 2026-12-19T09:45:00Z. 3) Ghi nhận giá trị số nguyên trả về (số thông báo phát thành công trong chu kỳ). 4) Truy vấn bảng `Notifications`, `NotificationSchedules`/`NotificationRecipients` và spy SignalR/FCM/SMTP: Kiểm tra số thông báo phát ra, `LastTriggeredUtc` và định dạng `EventKey`. 5) Gọi lại `RunOnceAsync` thêm lần nữa trong cùng kỳ/cửa sổ để xác nhận chống gửi trùng (idempotency = 0). |
| 7 | **Dữ liệu để kiểm thử** | Seed: Schedule DAILY 18:45 offset=540, Audience='VIP', SendEmail=false; seed 1 VIP + 1 FREE; Clock: `utcNow = 2026-12-19T09:45:00Z`. |
| 8 | **Kết quả mong đợi** | Phát đúng cho tệp `VIP` (`1` người nhận), đẩy SignalR+FCM, `emailsSentCount=0`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: RecurringNotificationWorker (ExecuteAsync/RunOnceAsync/ResolveDuePeriodKey); NotificationApplicationService.DispatchScheduleAsync. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 67. NOT-SCHEDULE-0067 — RecurringNotificationWorker — Biên đúng phút hẹn (UTC+9 Tokyo, 18:45, Audience=VIP, SendEmail=true) tại `2026-12-19T09:45:00Z` [NOT-SCHEDULE-0067]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 67 |
| 2 | **ID/Mã kiểm thử** | NOT-SCHEDULE-0067 |
| 3 | **Tên kiểm thử** | RecurringNotificationWorker — Biên đúng phút hẹn (UTC+9 Tokyo, 18:45, Audience=VIP, SendEmail=true) tại `2026-12-19T09:45:00Z` [NOT-SCHEDULE-0067] |
| 4 | **Mô tả kiểm thử** | Xác minh bộ lập lịch thông báo định kỳ hàng ngày/hàng tháng (`RecurringNotificationWorker`): Biên đúng phút hẹn (UTC+9 Tokyo, 18:45, Audience=VIP, SendEmail=true) tại `2026-12-19T09:45:00Z`. |
| 5 | **Môi trường kiểm thử** | Môi trường Worker QA cô lập với đồng hồ UTC cố định (`utcNow` truyền trực tiếp vào `RunOnceAsync`); NotificationDbContext riêng, spy SignalR/FCM/SMTP để đếm chính xác số thông báo phát ra theo từng kỳ `yyyyMMdd` / `yyyyMM` và cửa sổ nhắc hạn 3 ngày; không phụ thuộc đồng hồ hệ thống thực. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp lịch/người nhận: Schedule DAILY 18:45 offset=540, Audience='VIP', SendEmail=true, SMTP bật; seed 1 VIP + 1 FREE. 2) Khởi tạo worker với `IServiceScopeFactory` test và gọi `RunOnceAsync` tại mốc UTC cố định: utcNow = 2026-12-19T09:45:00Z. 3) Ghi nhận giá trị số nguyên trả về (số thông báo phát thành công trong chu kỳ). 4) Truy vấn bảng `Notifications`, `NotificationSchedules`/`NotificationRecipients` và spy SignalR/FCM/SMTP: Kiểm tra số thông báo phát ra, `LastTriggeredUtc` và định dạng `EventKey`. 5) Gọi lại `RunOnceAsync` thêm lần nữa trong cùng kỳ/cửa sổ để xác nhận chống gửi trùng (idempotency = 0). |
| 7 | **Dữ liệu để kiểm thử** | Seed: Schedule DAILY 18:45 offset=540, Audience='VIP', SendEmail=true, SMTP bật; seed 1 VIP + 1 FREE; Clock: `utcNow = 2026-12-19T09:45:00Z`. |
| 8 | **Kết quả mong đợi** | Phát đúng cho tệp `VIP` qua cả In-App, SignalR, FCM lẫn SMTP Email; cập nhật `LastTriggeredUtc=2026-12-19T09:45:00Z`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: RecurringNotificationWorker (ExecuteAsync/RunOnceAsync/ResolveDuePeriodKey); NotificationApplicationService.DispatchScheduleAsync. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 68. NOT-SCHEDULE-0068 — RecurringNotificationWorker — Biên sớm 1 phút (UTC+9 Tokyo, 18:45, Audience=FREE) tại `2026-12-19T09:44:00Z` -> chưa kích hoạt [NOT-SCHEDULE-0068]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 68 |
| 2 | **ID/Mã kiểm thử** | NOT-SCHEDULE-0068 |
| 3 | **Tên kiểm thử** | RecurringNotificationWorker — Biên sớm 1 phút (UTC+9 Tokyo, 18:45, Audience=FREE) tại `2026-12-19T09:44:00Z` -> chưa kích hoạt [NOT-SCHEDULE-0068] |
| 4 | **Mô tả kiểm thử** | Xác minh bộ lập lịch thông báo định kỳ hàng ngày/hàng tháng (`RecurringNotificationWorker`): Biên sớm 1 phút (UTC+9 Tokyo, 18:45, Audience=FREE) tại `2026-12-19T09:44:00Z` -> chưa kích hoạt. |
| 5 | **Môi trường kiểm thử** | Môi trường Worker QA cô lập với đồng hồ UTC cố định (`utcNow` truyền trực tiếp vào `RunOnceAsync`); NotificationDbContext riêng, spy SignalR/FCM/SMTP để đếm chính xác số thông báo phát ra theo từng kỳ `yyyyMMdd` / `yyyyMM` và cửa sổ nhắc hạn 3 ngày; không phụ thuộc đồng hồ hệ thống thực. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp lịch/người nhận: Schedule DAILY 18:45 offset=540, Audience='FREE', IsEnabled=true; seed đủ VIP & FREE. 2) Khởi tạo worker với `IServiceScopeFactory` test và gọi `RunOnceAsync` tại mốc UTC cố định: utcNow = 2026-12-19T09:44:00Z. 3) Ghi nhận giá trị số nguyên trả về (số thông báo phát thành công trong chu kỳ). 4) Truy vấn bảng `Notifications`, `NotificationSchedules`/`NotificationRecipients` và spy SignalR/FCM/SMTP: Kiểm tra số thông báo phát ra, `LastTriggeredUtc` và định dạng `EventKey`. 5) Gọi lại `RunOnceAsync` thêm lần nữa trong cùng kỳ/cửa sổ để xác nhận chống gửi trùng (idempotency = 0). |
| 7 | **Dữ liệu để kiểm thử** | Seed: Schedule DAILY 18:45 offset=540, Audience='FREE', IsEnabled=true; seed đủ VIP & FREE; Clock: `utcNow = 2026-12-19T09:44:00Z`. |
| 8 | **Kết quả mong đợi** | Chưa tới giờ hẹn địa phương (`hasReachedTimeOfDay == false`) -> `RunOnceAsync` trả `0`, 0 bản ghi DB. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: RecurringNotificationWorker (ExecuteAsync/RunOnceAsync/ResolveDuePeriodKey); NotificationApplicationService.DispatchScheduleAsync. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 69. NOT-SCHEDULE-0069 — RecurringNotificationWorker — Biên đúng phút hẹn (UTC+9 Tokyo, 18:45, Audience=FREE, SendEmail=false) tại `2026-12-19T09:45:00Z` [NOT-SCHEDULE-0069]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 69 |
| 2 | **ID/Mã kiểm thử** | NOT-SCHEDULE-0069 |
| 3 | **Tên kiểm thử** | RecurringNotificationWorker — Biên đúng phút hẹn (UTC+9 Tokyo, 18:45, Audience=FREE, SendEmail=false) tại `2026-12-19T09:45:00Z` [NOT-SCHEDULE-0069] |
| 4 | **Mô tả kiểm thử** | Xác minh bộ lập lịch thông báo định kỳ hàng ngày/hàng tháng (`RecurringNotificationWorker`): Biên đúng phút hẹn (UTC+9 Tokyo, 18:45, Audience=FREE, SendEmail=false) tại `2026-12-19T09:45:00Z`. |
| 5 | **Môi trường kiểm thử** | Môi trường Worker QA cô lập với đồng hồ UTC cố định (`utcNow` truyền trực tiếp vào `RunOnceAsync`); NotificationDbContext riêng, spy SignalR/FCM/SMTP để đếm chính xác số thông báo phát ra theo từng kỳ `yyyyMMdd` / `yyyyMM` và cửa sổ nhắc hạn 3 ngày; không phụ thuộc đồng hồ hệ thống thực. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp lịch/người nhận: Schedule DAILY 18:45 offset=540, Audience='FREE', SendEmail=false; seed 1 VIP + 1 FREE. 2) Khởi tạo worker với `IServiceScopeFactory` test và gọi `RunOnceAsync` tại mốc UTC cố định: utcNow = 2026-12-19T09:45:00Z. 3) Ghi nhận giá trị số nguyên trả về (số thông báo phát thành công trong chu kỳ). 4) Truy vấn bảng `Notifications`, `NotificationSchedules`/`NotificationRecipients` và spy SignalR/FCM/SMTP: Kiểm tra số thông báo phát ra, `LastTriggeredUtc` và định dạng `EventKey`. 5) Gọi lại `RunOnceAsync` thêm lần nữa trong cùng kỳ/cửa sổ để xác nhận chống gửi trùng (idempotency = 0). |
| 7 | **Dữ liệu để kiểm thử** | Seed: Schedule DAILY 18:45 offset=540, Audience='FREE', SendEmail=false; seed 1 VIP + 1 FREE; Clock: `utcNow = 2026-12-19T09:45:00Z`. |
| 8 | **Kết quả mong đợi** | Phát đúng cho tệp `FREE` (`1` người nhận), đẩy SignalR+FCM, `emailsSentCount=0`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: RecurringNotificationWorker (ExecuteAsync/RunOnceAsync/ResolveDuePeriodKey); NotificationApplicationService.DispatchScheduleAsync. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 70. NOT-SCHEDULE-0070 — RecurringNotificationWorker — Biên đúng phút hẹn (UTC+9 Tokyo, 18:45, Audience=FREE, SendEmail=true) tại `2026-12-19T09:45:00Z` [NOT-SCHEDULE-0070]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 70 |
| 2 | **ID/Mã kiểm thử** | NOT-SCHEDULE-0070 |
| 3 | **Tên kiểm thử** | RecurringNotificationWorker — Biên đúng phút hẹn (UTC+9 Tokyo, 18:45, Audience=FREE, SendEmail=true) tại `2026-12-19T09:45:00Z` [NOT-SCHEDULE-0070] |
| 4 | **Mô tả kiểm thử** | Xác minh bộ lập lịch thông báo định kỳ hàng ngày/hàng tháng (`RecurringNotificationWorker`): Biên đúng phút hẹn (UTC+9 Tokyo, 18:45, Audience=FREE, SendEmail=true) tại `2026-12-19T09:45:00Z`. |
| 5 | **Môi trường kiểm thử** | Môi trường Worker QA cô lập với đồng hồ UTC cố định (`utcNow` truyền trực tiếp vào `RunOnceAsync`); NotificationDbContext riêng, spy SignalR/FCM/SMTP để đếm chính xác số thông báo phát ra theo từng kỳ `yyyyMMdd` / `yyyyMM` và cửa sổ nhắc hạn 3 ngày; không phụ thuộc đồng hồ hệ thống thực. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp lịch/người nhận: Schedule DAILY 18:45 offset=540, Audience='FREE', SendEmail=true, SMTP bật; seed 1 VIP + 1 FREE. 2) Khởi tạo worker với `IServiceScopeFactory` test và gọi `RunOnceAsync` tại mốc UTC cố định: utcNow = 2026-12-19T09:45:00Z. 3) Ghi nhận giá trị số nguyên trả về (số thông báo phát thành công trong chu kỳ). 4) Truy vấn bảng `Notifications`, `NotificationSchedules`/`NotificationRecipients` và spy SignalR/FCM/SMTP: Kiểm tra số thông báo phát ra, `LastTriggeredUtc` và định dạng `EventKey`. 5) Gọi lại `RunOnceAsync` thêm lần nữa trong cùng kỳ/cửa sổ để xác nhận chống gửi trùng (idempotency = 0). |
| 7 | **Dữ liệu để kiểm thử** | Seed: Schedule DAILY 18:45 offset=540, Audience='FREE', SendEmail=true, SMTP bật; seed 1 VIP + 1 FREE; Clock: `utcNow = 2026-12-19T09:45:00Z`. |
| 8 | **Kết quả mong đợi** | Phát đúng cho tệp `FREE` qua cả In-App, SignalR, FCM lẫn SMTP Email; cập nhật `LastTriggeredUtc=2026-12-19T09:45:00Z`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: RecurringNotificationWorker (ExecuteAsync/RunOnceAsync/ResolveDuePeriodKey); NotificationApplicationService.DispatchScheduleAsync. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 71. NOT-SCHEDULE-0071 — RecurringNotificationWorker — Biên sớm 1 phút (UTC+5:30 Mumbai, 10:30, Audience=ALL) tại `2026-12-19T04:59:00Z` -> chưa kích hoạt [NOT-SCHEDULE-0071]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 71 |
| 2 | **ID/Mã kiểm thử** | NOT-SCHEDULE-0071 |
| 3 | **Tên kiểm thử** | RecurringNotificationWorker — Biên sớm 1 phút (UTC+5:30 Mumbai, 10:30, Audience=ALL) tại `2026-12-19T04:59:00Z` -> chưa kích hoạt [NOT-SCHEDULE-0071] |
| 4 | **Mô tả kiểm thử** | Xác minh bộ lập lịch thông báo định kỳ hàng ngày/hàng tháng (`RecurringNotificationWorker`): Biên sớm 1 phút (UTC+5:30 Mumbai, 10:30, Audience=ALL) tại `2026-12-19T04:59:00Z` -> chưa kích hoạt. |
| 5 | **Môi trường kiểm thử** | Môi trường Worker QA cô lập với đồng hồ UTC cố định (`utcNow` truyền trực tiếp vào `RunOnceAsync`); NotificationDbContext riêng, spy SignalR/FCM/SMTP để đếm chính xác số thông báo phát ra theo từng kỳ `yyyyMMdd` / `yyyyMM` và cửa sổ nhắc hạn 3 ngày; không phụ thuộc đồng hồ hệ thống thực. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp lịch/người nhận: Schedule DAILY 10:30 offset=330, Audience='ALL', IsEnabled=true; seed đủ VIP & FREE. 2) Khởi tạo worker với `IServiceScopeFactory` test và gọi `RunOnceAsync` tại mốc UTC cố định: utcNow = 2026-12-19T04:59:00Z. 3) Ghi nhận giá trị số nguyên trả về (số thông báo phát thành công trong chu kỳ). 4) Truy vấn bảng `Notifications`, `NotificationSchedules`/`NotificationRecipients` và spy SignalR/FCM/SMTP: Kiểm tra số thông báo phát ra, `LastTriggeredUtc` và định dạng `EventKey`. 5) Gọi lại `RunOnceAsync` thêm lần nữa trong cùng kỳ/cửa sổ để xác nhận chống gửi trùng (idempotency = 0). |
| 7 | **Dữ liệu để kiểm thử** | Seed: Schedule DAILY 10:30 offset=330, Audience='ALL', IsEnabled=true; seed đủ VIP & FREE; Clock: `utcNow = 2026-12-19T04:59:00Z`. |
| 8 | **Kết quả mong đợi** | Chưa tới giờ hẹn địa phương (`hasReachedTimeOfDay == false`) -> `RunOnceAsync` trả `0`, 0 bản ghi DB. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: RecurringNotificationWorker (ExecuteAsync/RunOnceAsync/ResolveDuePeriodKey); NotificationApplicationService.DispatchScheduleAsync. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 72. NOT-SCHEDULE-0072 — RecurringNotificationWorker — Biên đúng phút hẹn (UTC+5:30 Mumbai, 10:30, Audience=ALL, SendEmail=false) tại `2026-12-19T05:00:00Z` [NOT-SCHEDULE-0072]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 72 |
| 2 | **ID/Mã kiểm thử** | NOT-SCHEDULE-0072 |
| 3 | **Tên kiểm thử** | RecurringNotificationWorker — Biên đúng phút hẹn (UTC+5:30 Mumbai, 10:30, Audience=ALL, SendEmail=false) tại `2026-12-19T05:00:00Z` [NOT-SCHEDULE-0072] |
| 4 | **Mô tả kiểm thử** | Xác minh bộ lập lịch thông báo định kỳ hàng ngày/hàng tháng (`RecurringNotificationWorker`): Biên đúng phút hẹn (UTC+5:30 Mumbai, 10:30, Audience=ALL, SendEmail=false) tại `2026-12-19T05:00:00Z`. |
| 5 | **Môi trường kiểm thử** | Môi trường Worker QA cô lập với đồng hồ UTC cố định (`utcNow` truyền trực tiếp vào `RunOnceAsync`); NotificationDbContext riêng, spy SignalR/FCM/SMTP để đếm chính xác số thông báo phát ra theo từng kỳ `yyyyMMdd` / `yyyyMM` và cửa sổ nhắc hạn 3 ngày; không phụ thuộc đồng hồ hệ thống thực. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp lịch/người nhận: Schedule DAILY 10:30 offset=330, Audience='ALL', SendEmail=false; seed 1 VIP + 1 FREE. 2) Khởi tạo worker với `IServiceScopeFactory` test và gọi `RunOnceAsync` tại mốc UTC cố định: utcNow = 2026-12-19T05:00:00Z. 3) Ghi nhận giá trị số nguyên trả về (số thông báo phát thành công trong chu kỳ). 4) Truy vấn bảng `Notifications`, `NotificationSchedules`/`NotificationRecipients` và spy SignalR/FCM/SMTP: Kiểm tra số thông báo phát ra, `LastTriggeredUtc` và định dạng `EventKey`. 5) Gọi lại `RunOnceAsync` thêm lần nữa trong cùng kỳ/cửa sổ để xác nhận chống gửi trùng (idempotency = 0). |
| 7 | **Dữ liệu để kiểm thử** | Seed: Schedule DAILY 10:30 offset=330, Audience='ALL', SendEmail=false; seed 1 VIP + 1 FREE; Clock: `utcNow = 2026-12-19T05:00:00Z`. |
| 8 | **Kết quả mong đợi** | Phát đúng cho tệp `ALL` (`2` người nhận), đẩy SignalR+FCM, `emailsSentCount=0`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: RecurringNotificationWorker (ExecuteAsync/RunOnceAsync/ResolveDuePeriodKey); NotificationApplicationService.DispatchScheduleAsync. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 73. NOT-SCHEDULE-0073 — RecurringNotificationWorker — Biên đúng phút hẹn (UTC+5:30 Mumbai, 10:30, Audience=ALL, SendEmail=true) tại `2026-12-19T05:00:00Z` [NOT-SCHEDULE-0073]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 73 |
| 2 | **ID/Mã kiểm thử** | NOT-SCHEDULE-0073 |
| 3 | **Tên kiểm thử** | RecurringNotificationWorker — Biên đúng phút hẹn (UTC+5:30 Mumbai, 10:30, Audience=ALL, SendEmail=true) tại `2026-12-19T05:00:00Z` [NOT-SCHEDULE-0073] |
| 4 | **Mô tả kiểm thử** | Xác minh bộ lập lịch thông báo định kỳ hàng ngày/hàng tháng (`RecurringNotificationWorker`): Biên đúng phút hẹn (UTC+5:30 Mumbai, 10:30, Audience=ALL, SendEmail=true) tại `2026-12-19T05:00:00Z`. |
| 5 | **Môi trường kiểm thử** | Môi trường Worker QA cô lập với đồng hồ UTC cố định (`utcNow` truyền trực tiếp vào `RunOnceAsync`); NotificationDbContext riêng, spy SignalR/FCM/SMTP để đếm chính xác số thông báo phát ra theo từng kỳ `yyyyMMdd` / `yyyyMM` và cửa sổ nhắc hạn 3 ngày; không phụ thuộc đồng hồ hệ thống thực. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp lịch/người nhận: Schedule DAILY 10:30 offset=330, Audience='ALL', SendEmail=true, SMTP bật; seed 1 VIP + 1 FREE. 2) Khởi tạo worker với `IServiceScopeFactory` test và gọi `RunOnceAsync` tại mốc UTC cố định: utcNow = 2026-12-19T05:00:00Z. 3) Ghi nhận giá trị số nguyên trả về (số thông báo phát thành công trong chu kỳ). 4) Truy vấn bảng `Notifications`, `NotificationSchedules`/`NotificationRecipients` và spy SignalR/FCM/SMTP: Kiểm tra số thông báo phát ra, `LastTriggeredUtc` và định dạng `EventKey`. 5) Gọi lại `RunOnceAsync` thêm lần nữa trong cùng kỳ/cửa sổ để xác nhận chống gửi trùng (idempotency = 0). |
| 7 | **Dữ liệu để kiểm thử** | Seed: Schedule DAILY 10:30 offset=330, Audience='ALL', SendEmail=true, SMTP bật; seed 1 VIP + 1 FREE; Clock: `utcNow = 2026-12-19T05:00:00Z`. |
| 8 | **Kết quả mong đợi** | Phát đúng cho tệp `ALL` qua cả In-App, SignalR, FCM lẫn SMTP Email; cập nhật `LastTriggeredUtc=2026-12-19T05:00:00Z`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: RecurringNotificationWorker (ExecuteAsync/RunOnceAsync/ResolveDuePeriodKey); NotificationApplicationService.DispatchScheduleAsync. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 74. NOT-SCHEDULE-0074 — RecurringNotificationWorker — Biên sớm 1 phút (UTC+5:30 Mumbai, 10:30, Audience=VIP) tại `2026-12-19T04:59:00Z` -> chưa kích hoạt [NOT-SCHEDULE-0074]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 74 |
| 2 | **ID/Mã kiểm thử** | NOT-SCHEDULE-0074 |
| 3 | **Tên kiểm thử** | RecurringNotificationWorker — Biên sớm 1 phút (UTC+5:30 Mumbai, 10:30, Audience=VIP) tại `2026-12-19T04:59:00Z` -> chưa kích hoạt [NOT-SCHEDULE-0074] |
| 4 | **Mô tả kiểm thử** | Xác minh bộ lập lịch thông báo định kỳ hàng ngày/hàng tháng (`RecurringNotificationWorker`): Biên sớm 1 phút (UTC+5:30 Mumbai, 10:30, Audience=VIP) tại `2026-12-19T04:59:00Z` -> chưa kích hoạt. |
| 5 | **Môi trường kiểm thử** | Môi trường Worker QA cô lập với đồng hồ UTC cố định (`utcNow` truyền trực tiếp vào `RunOnceAsync`); NotificationDbContext riêng, spy SignalR/FCM/SMTP để đếm chính xác số thông báo phát ra theo từng kỳ `yyyyMMdd` / `yyyyMM` và cửa sổ nhắc hạn 3 ngày; không phụ thuộc đồng hồ hệ thống thực. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp lịch/người nhận: Schedule DAILY 10:30 offset=330, Audience='VIP', IsEnabled=true; seed đủ VIP & FREE. 2) Khởi tạo worker với `IServiceScopeFactory` test và gọi `RunOnceAsync` tại mốc UTC cố định: utcNow = 2026-12-19T04:59:00Z. 3) Ghi nhận giá trị số nguyên trả về (số thông báo phát thành công trong chu kỳ). 4) Truy vấn bảng `Notifications`, `NotificationSchedules`/`NotificationRecipients` và spy SignalR/FCM/SMTP: Kiểm tra số thông báo phát ra, `LastTriggeredUtc` và định dạng `EventKey`. 5) Gọi lại `RunOnceAsync` thêm lần nữa trong cùng kỳ/cửa sổ để xác nhận chống gửi trùng (idempotency = 0). |
| 7 | **Dữ liệu để kiểm thử** | Seed: Schedule DAILY 10:30 offset=330, Audience='VIP', IsEnabled=true; seed đủ VIP & FREE; Clock: `utcNow = 2026-12-19T04:59:00Z`. |
| 8 | **Kết quả mong đợi** | Chưa tới giờ hẹn địa phương (`hasReachedTimeOfDay == false`) -> `RunOnceAsync` trả `0`, 0 bản ghi DB. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: RecurringNotificationWorker (ExecuteAsync/RunOnceAsync/ResolveDuePeriodKey); NotificationApplicationService.DispatchScheduleAsync. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 75. NOT-SCHEDULE-0075 — RecurringNotificationWorker — Biên đúng phút hẹn (UTC+5:30 Mumbai, 10:30, Audience=VIP, SendEmail=false) tại `2026-12-19T05:00:00Z` [NOT-SCHEDULE-0075]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 75 |
| 2 | **ID/Mã kiểm thử** | NOT-SCHEDULE-0075 |
| 3 | **Tên kiểm thử** | RecurringNotificationWorker — Biên đúng phút hẹn (UTC+5:30 Mumbai, 10:30, Audience=VIP, SendEmail=false) tại `2026-12-19T05:00:00Z` [NOT-SCHEDULE-0075] |
| 4 | **Mô tả kiểm thử** | Xác minh bộ lập lịch thông báo định kỳ hàng ngày/hàng tháng (`RecurringNotificationWorker`): Biên đúng phút hẹn (UTC+5:30 Mumbai, 10:30, Audience=VIP, SendEmail=false) tại `2026-12-19T05:00:00Z`. |
| 5 | **Môi trường kiểm thử** | Môi trường Worker QA cô lập với đồng hồ UTC cố định (`utcNow` truyền trực tiếp vào `RunOnceAsync`); NotificationDbContext riêng, spy SignalR/FCM/SMTP để đếm chính xác số thông báo phát ra theo từng kỳ `yyyyMMdd` / `yyyyMM` và cửa sổ nhắc hạn 3 ngày; không phụ thuộc đồng hồ hệ thống thực. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp lịch/người nhận: Schedule DAILY 10:30 offset=330, Audience='VIP', SendEmail=false; seed 1 VIP + 1 FREE. 2) Khởi tạo worker với `IServiceScopeFactory` test và gọi `RunOnceAsync` tại mốc UTC cố định: utcNow = 2026-12-19T05:00:00Z. 3) Ghi nhận giá trị số nguyên trả về (số thông báo phát thành công trong chu kỳ). 4) Truy vấn bảng `Notifications`, `NotificationSchedules`/`NotificationRecipients` và spy SignalR/FCM/SMTP: Kiểm tra số thông báo phát ra, `LastTriggeredUtc` và định dạng `EventKey`. 5) Gọi lại `RunOnceAsync` thêm lần nữa trong cùng kỳ/cửa sổ để xác nhận chống gửi trùng (idempotency = 0). |
| 7 | **Dữ liệu để kiểm thử** | Seed: Schedule DAILY 10:30 offset=330, Audience='VIP', SendEmail=false; seed 1 VIP + 1 FREE; Clock: `utcNow = 2026-12-19T05:00:00Z`. |
| 8 | **Kết quả mong đợi** | Phát đúng cho tệp `VIP` (`1` người nhận), đẩy SignalR+FCM, `emailsSentCount=0`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: RecurringNotificationWorker (ExecuteAsync/RunOnceAsync/ResolveDuePeriodKey); NotificationApplicationService.DispatchScheduleAsync. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 76. NOT-SCHEDULE-0076 — RecurringNotificationWorker — Biên đúng phút hẹn (UTC+5:30 Mumbai, 10:30, Audience=VIP, SendEmail=true) tại `2026-12-19T05:00:00Z` [NOT-SCHEDULE-0076]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 76 |
| 2 | **ID/Mã kiểm thử** | NOT-SCHEDULE-0076 |
| 3 | **Tên kiểm thử** | RecurringNotificationWorker — Biên đúng phút hẹn (UTC+5:30 Mumbai, 10:30, Audience=VIP, SendEmail=true) tại `2026-12-19T05:00:00Z` [NOT-SCHEDULE-0076] |
| 4 | **Mô tả kiểm thử** | Xác minh bộ lập lịch thông báo định kỳ hàng ngày/hàng tháng (`RecurringNotificationWorker`): Biên đúng phút hẹn (UTC+5:30 Mumbai, 10:30, Audience=VIP, SendEmail=true) tại `2026-12-19T05:00:00Z`. |
| 5 | **Môi trường kiểm thử** | Môi trường Worker QA cô lập với đồng hồ UTC cố định (`utcNow` truyền trực tiếp vào `RunOnceAsync`); NotificationDbContext riêng, spy SignalR/FCM/SMTP để đếm chính xác số thông báo phát ra theo từng kỳ `yyyyMMdd` / `yyyyMM` và cửa sổ nhắc hạn 3 ngày; không phụ thuộc đồng hồ hệ thống thực. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp lịch/người nhận: Schedule DAILY 10:30 offset=330, Audience='VIP', SendEmail=true, SMTP bật; seed 1 VIP + 1 FREE. 2) Khởi tạo worker với `IServiceScopeFactory` test và gọi `RunOnceAsync` tại mốc UTC cố định: utcNow = 2026-12-19T05:00:00Z. 3) Ghi nhận giá trị số nguyên trả về (số thông báo phát thành công trong chu kỳ). 4) Truy vấn bảng `Notifications`, `NotificationSchedules`/`NotificationRecipients` và spy SignalR/FCM/SMTP: Kiểm tra số thông báo phát ra, `LastTriggeredUtc` và định dạng `EventKey`. 5) Gọi lại `RunOnceAsync` thêm lần nữa trong cùng kỳ/cửa sổ để xác nhận chống gửi trùng (idempotency = 0). |
| 7 | **Dữ liệu để kiểm thử** | Seed: Schedule DAILY 10:30 offset=330, Audience='VIP', SendEmail=true, SMTP bật; seed 1 VIP + 1 FREE; Clock: `utcNow = 2026-12-19T05:00:00Z`. |
| 8 | **Kết quả mong đợi** | Phát đúng cho tệp `VIP` qua cả In-App, SignalR, FCM lẫn SMTP Email; cập nhật `LastTriggeredUtc=2026-12-19T05:00:00Z`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: RecurringNotificationWorker (ExecuteAsync/RunOnceAsync/ResolveDuePeriodKey); NotificationApplicationService.DispatchScheduleAsync. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 77. NOT-SCHEDULE-0077 — RecurringNotificationWorker — Biên sớm 1 phút (UTC+5:30 Mumbai, 10:30, Audience=FREE) tại `2026-12-19T04:59:00Z` -> chưa kích hoạt [NOT-SCHEDULE-0077]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 77 |
| 2 | **ID/Mã kiểm thử** | NOT-SCHEDULE-0077 |
| 3 | **Tên kiểm thử** | RecurringNotificationWorker — Biên sớm 1 phút (UTC+5:30 Mumbai, 10:30, Audience=FREE) tại `2026-12-19T04:59:00Z` -> chưa kích hoạt [NOT-SCHEDULE-0077] |
| 4 | **Mô tả kiểm thử** | Xác minh bộ lập lịch thông báo định kỳ hàng ngày/hàng tháng (`RecurringNotificationWorker`): Biên sớm 1 phút (UTC+5:30 Mumbai, 10:30, Audience=FREE) tại `2026-12-19T04:59:00Z` -> chưa kích hoạt. |
| 5 | **Môi trường kiểm thử** | Môi trường Worker QA cô lập với đồng hồ UTC cố định (`utcNow` truyền trực tiếp vào `RunOnceAsync`); NotificationDbContext riêng, spy SignalR/FCM/SMTP để đếm chính xác số thông báo phát ra theo từng kỳ `yyyyMMdd` / `yyyyMM` và cửa sổ nhắc hạn 3 ngày; không phụ thuộc đồng hồ hệ thống thực. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp lịch/người nhận: Schedule DAILY 10:30 offset=330, Audience='FREE', IsEnabled=true; seed đủ VIP & FREE. 2) Khởi tạo worker với `IServiceScopeFactory` test và gọi `RunOnceAsync` tại mốc UTC cố định: utcNow = 2026-12-19T04:59:00Z. 3) Ghi nhận giá trị số nguyên trả về (số thông báo phát thành công trong chu kỳ). 4) Truy vấn bảng `Notifications`, `NotificationSchedules`/`NotificationRecipients` và spy SignalR/FCM/SMTP: Kiểm tra số thông báo phát ra, `LastTriggeredUtc` và định dạng `EventKey`. 5) Gọi lại `RunOnceAsync` thêm lần nữa trong cùng kỳ/cửa sổ để xác nhận chống gửi trùng (idempotency = 0). |
| 7 | **Dữ liệu để kiểm thử** | Seed: Schedule DAILY 10:30 offset=330, Audience='FREE', IsEnabled=true; seed đủ VIP & FREE; Clock: `utcNow = 2026-12-19T04:59:00Z`. |
| 8 | **Kết quả mong đợi** | Chưa tới giờ hẹn địa phương (`hasReachedTimeOfDay == false`) -> `RunOnceAsync` trả `0`, 0 bản ghi DB. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: RecurringNotificationWorker (ExecuteAsync/RunOnceAsync/ResolveDuePeriodKey); NotificationApplicationService.DispatchScheduleAsync. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 78. NOT-SCHEDULE-0078 — RecurringNotificationWorker — Biên đúng phút hẹn (UTC+5:30 Mumbai, 10:30, Audience=FREE, SendEmail=false) tại `2026-12-19T05:00:00Z` [NOT-SCHEDULE-0078]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 78 |
| 2 | **ID/Mã kiểm thử** | NOT-SCHEDULE-0078 |
| 3 | **Tên kiểm thử** | RecurringNotificationWorker — Biên đúng phút hẹn (UTC+5:30 Mumbai, 10:30, Audience=FREE, SendEmail=false) tại `2026-12-19T05:00:00Z` [NOT-SCHEDULE-0078] |
| 4 | **Mô tả kiểm thử** | Xác minh bộ lập lịch thông báo định kỳ hàng ngày/hàng tháng (`RecurringNotificationWorker`): Biên đúng phút hẹn (UTC+5:30 Mumbai, 10:30, Audience=FREE, SendEmail=false) tại `2026-12-19T05:00:00Z`. |
| 5 | **Môi trường kiểm thử** | Môi trường Worker QA cô lập với đồng hồ UTC cố định (`utcNow` truyền trực tiếp vào `RunOnceAsync`); NotificationDbContext riêng, spy SignalR/FCM/SMTP để đếm chính xác số thông báo phát ra theo từng kỳ `yyyyMMdd` / `yyyyMM` và cửa sổ nhắc hạn 3 ngày; không phụ thuộc đồng hồ hệ thống thực. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp lịch/người nhận: Schedule DAILY 10:30 offset=330, Audience='FREE', SendEmail=false; seed 1 VIP + 1 FREE. 2) Khởi tạo worker với `IServiceScopeFactory` test và gọi `RunOnceAsync` tại mốc UTC cố định: utcNow = 2026-12-19T05:00:00Z. 3) Ghi nhận giá trị số nguyên trả về (số thông báo phát thành công trong chu kỳ). 4) Truy vấn bảng `Notifications`, `NotificationSchedules`/`NotificationRecipients` và spy SignalR/FCM/SMTP: Kiểm tra số thông báo phát ra, `LastTriggeredUtc` và định dạng `EventKey`. 5) Gọi lại `RunOnceAsync` thêm lần nữa trong cùng kỳ/cửa sổ để xác nhận chống gửi trùng (idempotency = 0). |
| 7 | **Dữ liệu để kiểm thử** | Seed: Schedule DAILY 10:30 offset=330, Audience='FREE', SendEmail=false; seed 1 VIP + 1 FREE; Clock: `utcNow = 2026-12-19T05:00:00Z`. |
| 8 | **Kết quả mong đợi** | Phát đúng cho tệp `FREE` (`1` người nhận), đẩy SignalR+FCM, `emailsSentCount=0`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: RecurringNotificationWorker (ExecuteAsync/RunOnceAsync/ResolveDuePeriodKey); NotificationApplicationService.DispatchScheduleAsync. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 79. NOT-SCHEDULE-0079 — RecurringNotificationWorker — Biên đúng phút hẹn (UTC+5:30 Mumbai, 10:30, Audience=FREE, SendEmail=true) tại `2026-12-19T05:00:00Z` [NOT-SCHEDULE-0079]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 79 |
| 2 | **ID/Mã kiểm thử** | NOT-SCHEDULE-0079 |
| 3 | **Tên kiểm thử** | RecurringNotificationWorker — Biên đúng phút hẹn (UTC+5:30 Mumbai, 10:30, Audience=FREE, SendEmail=true) tại `2026-12-19T05:00:00Z` [NOT-SCHEDULE-0079] |
| 4 | **Mô tả kiểm thử** | Xác minh bộ lập lịch thông báo định kỳ hàng ngày/hàng tháng (`RecurringNotificationWorker`): Biên đúng phút hẹn (UTC+5:30 Mumbai, 10:30, Audience=FREE, SendEmail=true) tại `2026-12-19T05:00:00Z`. |
| 5 | **Môi trường kiểm thử** | Môi trường Worker QA cô lập với đồng hồ UTC cố định (`utcNow` truyền trực tiếp vào `RunOnceAsync`); NotificationDbContext riêng, spy SignalR/FCM/SMTP để đếm chính xác số thông báo phát ra theo từng kỳ `yyyyMMdd` / `yyyyMM` và cửa sổ nhắc hạn 3 ngày; không phụ thuộc đồng hồ hệ thống thực. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp lịch/người nhận: Schedule DAILY 10:30 offset=330, Audience='FREE', SendEmail=true, SMTP bật; seed 1 VIP + 1 FREE. 2) Khởi tạo worker với `IServiceScopeFactory` test và gọi `RunOnceAsync` tại mốc UTC cố định: utcNow = 2026-12-19T05:00:00Z. 3) Ghi nhận giá trị số nguyên trả về (số thông báo phát thành công trong chu kỳ). 4) Truy vấn bảng `Notifications`, `NotificationSchedules`/`NotificationRecipients` và spy SignalR/FCM/SMTP: Kiểm tra số thông báo phát ra, `LastTriggeredUtc` và định dạng `EventKey`. 5) Gọi lại `RunOnceAsync` thêm lần nữa trong cùng kỳ/cửa sổ để xác nhận chống gửi trùng (idempotency = 0). |
| 7 | **Dữ liệu để kiểm thử** | Seed: Schedule DAILY 10:30 offset=330, Audience='FREE', SendEmail=true, SMTP bật; seed 1 VIP + 1 FREE; Clock: `utcNow = 2026-12-19T05:00:00Z`. |
| 8 | **Kết quả mong đợi** | Phát đúng cho tệp `FREE` qua cả In-App, SignalR, FCM lẫn SMTP Email; cập nhật `LastTriggeredUtc=2026-12-19T05:00:00Z`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: RecurringNotificationWorker (ExecuteAsync/RunOnceAsync/ResolveDuePeriodKey); NotificationApplicationService.DispatchScheduleAsync. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 80. NOT-SCHEDULE-0080 — RecurringNotificationWorker — Biên sớm 1 phút (UTC-8 Los Angeles, 07:00, Audience=ALL) tại `2026-12-19T14:59:00Z` -> chưa kích hoạt [NOT-SCHEDULE-0080]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 80 |
| 2 | **ID/Mã kiểm thử** | NOT-SCHEDULE-0080 |
| 3 | **Tên kiểm thử** | RecurringNotificationWorker — Biên sớm 1 phút (UTC-8 Los Angeles, 07:00, Audience=ALL) tại `2026-12-19T14:59:00Z` -> chưa kích hoạt [NOT-SCHEDULE-0080] |
| 4 | **Mô tả kiểm thử** | Xác minh bộ lập lịch thông báo định kỳ hàng ngày/hàng tháng (`RecurringNotificationWorker`): Biên sớm 1 phút (UTC-8 Los Angeles, 07:00, Audience=ALL) tại `2026-12-19T14:59:00Z` -> chưa kích hoạt. |
| 5 | **Môi trường kiểm thử** | Môi trường Worker QA cô lập với đồng hồ UTC cố định (`utcNow` truyền trực tiếp vào `RunOnceAsync`); NotificationDbContext riêng, spy SignalR/FCM/SMTP để đếm chính xác số thông báo phát ra theo từng kỳ `yyyyMMdd` / `yyyyMM` và cửa sổ nhắc hạn 3 ngày; không phụ thuộc đồng hồ hệ thống thực. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp lịch/người nhận: Schedule DAILY 07:00 offset=-480, Audience='ALL', IsEnabled=true; seed đủ VIP & FREE. 2) Khởi tạo worker với `IServiceScopeFactory` test và gọi `RunOnceAsync` tại mốc UTC cố định: utcNow = 2026-12-19T14:59:00Z. 3) Ghi nhận giá trị số nguyên trả về (số thông báo phát thành công trong chu kỳ). 4) Truy vấn bảng `Notifications`, `NotificationSchedules`/`NotificationRecipients` và spy SignalR/FCM/SMTP: Kiểm tra số thông báo phát ra, `LastTriggeredUtc` và định dạng `EventKey`. 5) Gọi lại `RunOnceAsync` thêm lần nữa trong cùng kỳ/cửa sổ để xác nhận chống gửi trùng (idempotency = 0). |
| 7 | **Dữ liệu để kiểm thử** | Seed: Schedule DAILY 07:00 offset=-480, Audience='ALL', IsEnabled=true; seed đủ VIP & FREE; Clock: `utcNow = 2026-12-19T14:59:00Z`. |
| 8 | **Kết quả mong đợi** | Chưa tới giờ hẹn địa phương (`hasReachedTimeOfDay == false`) -> `RunOnceAsync` trả `0`, 0 bản ghi DB. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: RecurringNotificationWorker (ExecuteAsync/RunOnceAsync/ResolveDuePeriodKey); NotificationApplicationService.DispatchScheduleAsync. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 81. NOT-SCHEDULE-0081 — RecurringNotificationWorker — Biên đúng phút hẹn (UTC-8 Los Angeles, 07:00, Audience=ALL, SendEmail=false) tại `2026-12-19T15:00:00Z` [NOT-SCHEDULE-0081]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 81 |
| 2 | **ID/Mã kiểm thử** | NOT-SCHEDULE-0081 |
| 3 | **Tên kiểm thử** | RecurringNotificationWorker — Biên đúng phút hẹn (UTC-8 Los Angeles, 07:00, Audience=ALL, SendEmail=false) tại `2026-12-19T15:00:00Z` [NOT-SCHEDULE-0081] |
| 4 | **Mô tả kiểm thử** | Xác minh bộ lập lịch thông báo định kỳ hàng ngày/hàng tháng (`RecurringNotificationWorker`): Biên đúng phút hẹn (UTC-8 Los Angeles, 07:00, Audience=ALL, SendEmail=false) tại `2026-12-19T15:00:00Z`. |
| 5 | **Môi trường kiểm thử** | Môi trường Worker QA cô lập với đồng hồ UTC cố định (`utcNow` truyền trực tiếp vào `RunOnceAsync`); NotificationDbContext riêng, spy SignalR/FCM/SMTP để đếm chính xác số thông báo phát ra theo từng kỳ `yyyyMMdd` / `yyyyMM` và cửa sổ nhắc hạn 3 ngày; không phụ thuộc đồng hồ hệ thống thực. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp lịch/người nhận: Schedule DAILY 07:00 offset=-480, Audience='ALL', SendEmail=false; seed 1 VIP + 1 FREE. 2) Khởi tạo worker với `IServiceScopeFactory` test và gọi `RunOnceAsync` tại mốc UTC cố định: utcNow = 2026-12-19T15:00:00Z. 3) Ghi nhận giá trị số nguyên trả về (số thông báo phát thành công trong chu kỳ). 4) Truy vấn bảng `Notifications`, `NotificationSchedules`/`NotificationRecipients` và spy SignalR/FCM/SMTP: Kiểm tra số thông báo phát ra, `LastTriggeredUtc` và định dạng `EventKey`. 5) Gọi lại `RunOnceAsync` thêm lần nữa trong cùng kỳ/cửa sổ để xác nhận chống gửi trùng (idempotency = 0). |
| 7 | **Dữ liệu để kiểm thử** | Seed: Schedule DAILY 07:00 offset=-480, Audience='ALL', SendEmail=false; seed 1 VIP + 1 FREE; Clock: `utcNow = 2026-12-19T15:00:00Z`. |
| 8 | **Kết quả mong đợi** | Phát đúng cho tệp `ALL` (`2` người nhận), đẩy SignalR+FCM, `emailsSentCount=0`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: RecurringNotificationWorker (ExecuteAsync/RunOnceAsync/ResolveDuePeriodKey); NotificationApplicationService.DispatchScheduleAsync. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 82. NOT-SCHEDULE-0082 — RecurringNotificationWorker — Biên đúng phút hẹn (UTC-8 Los Angeles, 07:00, Audience=ALL, SendEmail=true) tại `2026-12-19T15:00:00Z` [NOT-SCHEDULE-0082]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 82 |
| 2 | **ID/Mã kiểm thử** | NOT-SCHEDULE-0082 |
| 3 | **Tên kiểm thử** | RecurringNotificationWorker — Biên đúng phút hẹn (UTC-8 Los Angeles, 07:00, Audience=ALL, SendEmail=true) tại `2026-12-19T15:00:00Z` [NOT-SCHEDULE-0082] |
| 4 | **Mô tả kiểm thử** | Xác minh bộ lập lịch thông báo định kỳ hàng ngày/hàng tháng (`RecurringNotificationWorker`): Biên đúng phút hẹn (UTC-8 Los Angeles, 07:00, Audience=ALL, SendEmail=true) tại `2026-12-19T15:00:00Z`. |
| 5 | **Môi trường kiểm thử** | Môi trường Worker QA cô lập với đồng hồ UTC cố định (`utcNow` truyền trực tiếp vào `RunOnceAsync`); NotificationDbContext riêng, spy SignalR/FCM/SMTP để đếm chính xác số thông báo phát ra theo từng kỳ `yyyyMMdd` / `yyyyMM` và cửa sổ nhắc hạn 3 ngày; không phụ thuộc đồng hồ hệ thống thực. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp lịch/người nhận: Schedule DAILY 07:00 offset=-480, Audience='ALL', SendEmail=true, SMTP bật; seed 1 VIP + 1 FREE. 2) Khởi tạo worker với `IServiceScopeFactory` test và gọi `RunOnceAsync` tại mốc UTC cố định: utcNow = 2026-12-19T15:00:00Z. 3) Ghi nhận giá trị số nguyên trả về (số thông báo phát thành công trong chu kỳ). 4) Truy vấn bảng `Notifications`, `NotificationSchedules`/`NotificationRecipients` và spy SignalR/FCM/SMTP: Kiểm tra số thông báo phát ra, `LastTriggeredUtc` và định dạng `EventKey`. 5) Gọi lại `RunOnceAsync` thêm lần nữa trong cùng kỳ/cửa sổ để xác nhận chống gửi trùng (idempotency = 0). |
| 7 | **Dữ liệu để kiểm thử** | Seed: Schedule DAILY 07:00 offset=-480, Audience='ALL', SendEmail=true, SMTP bật; seed 1 VIP + 1 FREE; Clock: `utcNow = 2026-12-19T15:00:00Z`. |
| 8 | **Kết quả mong đợi** | Phát đúng cho tệp `ALL` qua cả In-App, SignalR, FCM lẫn SMTP Email; cập nhật `LastTriggeredUtc=2026-12-19T15:00:00Z`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: RecurringNotificationWorker (ExecuteAsync/RunOnceAsync/ResolveDuePeriodKey); NotificationApplicationService.DispatchScheduleAsync. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 83. NOT-SCHEDULE-0083 — RecurringNotificationWorker — Biên sớm 1 phút (UTC-8 Los Angeles, 07:00, Audience=VIP) tại `2026-12-19T14:59:00Z` -> chưa kích hoạt [NOT-SCHEDULE-0083]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 83 |
| 2 | **ID/Mã kiểm thử** | NOT-SCHEDULE-0083 |
| 3 | **Tên kiểm thử** | RecurringNotificationWorker — Biên sớm 1 phút (UTC-8 Los Angeles, 07:00, Audience=VIP) tại `2026-12-19T14:59:00Z` -> chưa kích hoạt [NOT-SCHEDULE-0083] |
| 4 | **Mô tả kiểm thử** | Xác minh bộ lập lịch thông báo định kỳ hàng ngày/hàng tháng (`RecurringNotificationWorker`): Biên sớm 1 phút (UTC-8 Los Angeles, 07:00, Audience=VIP) tại `2026-12-19T14:59:00Z` -> chưa kích hoạt. |
| 5 | **Môi trường kiểm thử** | Môi trường Worker QA cô lập với đồng hồ UTC cố định (`utcNow` truyền trực tiếp vào `RunOnceAsync`); NotificationDbContext riêng, spy SignalR/FCM/SMTP để đếm chính xác số thông báo phát ra theo từng kỳ `yyyyMMdd` / `yyyyMM` và cửa sổ nhắc hạn 3 ngày; không phụ thuộc đồng hồ hệ thống thực. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp lịch/người nhận: Schedule DAILY 07:00 offset=-480, Audience='VIP', IsEnabled=true; seed đủ VIP & FREE. 2) Khởi tạo worker với `IServiceScopeFactory` test và gọi `RunOnceAsync` tại mốc UTC cố định: utcNow = 2026-12-19T14:59:00Z. 3) Ghi nhận giá trị số nguyên trả về (số thông báo phát thành công trong chu kỳ). 4) Truy vấn bảng `Notifications`, `NotificationSchedules`/`NotificationRecipients` và spy SignalR/FCM/SMTP: Kiểm tra số thông báo phát ra, `LastTriggeredUtc` và định dạng `EventKey`. 5) Gọi lại `RunOnceAsync` thêm lần nữa trong cùng kỳ/cửa sổ để xác nhận chống gửi trùng (idempotency = 0). |
| 7 | **Dữ liệu để kiểm thử** | Seed: Schedule DAILY 07:00 offset=-480, Audience='VIP', IsEnabled=true; seed đủ VIP & FREE; Clock: `utcNow = 2026-12-19T14:59:00Z`. |
| 8 | **Kết quả mong đợi** | Chưa tới giờ hẹn địa phương (`hasReachedTimeOfDay == false`) -> `RunOnceAsync` trả `0`, 0 bản ghi DB. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: RecurringNotificationWorker (ExecuteAsync/RunOnceAsync/ResolveDuePeriodKey); NotificationApplicationService.DispatchScheduleAsync. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 84. NOT-SCHEDULE-0084 — RecurringNotificationWorker — Biên đúng phút hẹn (UTC-8 Los Angeles, 07:00, Audience=VIP, SendEmail=false) tại `2026-12-19T15:00:00Z` [NOT-SCHEDULE-0084]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 84 |
| 2 | **ID/Mã kiểm thử** | NOT-SCHEDULE-0084 |
| 3 | **Tên kiểm thử** | RecurringNotificationWorker — Biên đúng phút hẹn (UTC-8 Los Angeles, 07:00, Audience=VIP, SendEmail=false) tại `2026-12-19T15:00:00Z` [NOT-SCHEDULE-0084] |
| 4 | **Mô tả kiểm thử** | Xác minh bộ lập lịch thông báo định kỳ hàng ngày/hàng tháng (`RecurringNotificationWorker`): Biên đúng phút hẹn (UTC-8 Los Angeles, 07:00, Audience=VIP, SendEmail=false) tại `2026-12-19T15:00:00Z`. |
| 5 | **Môi trường kiểm thử** | Môi trường Worker QA cô lập với đồng hồ UTC cố định (`utcNow` truyền trực tiếp vào `RunOnceAsync`); NotificationDbContext riêng, spy SignalR/FCM/SMTP để đếm chính xác số thông báo phát ra theo từng kỳ `yyyyMMdd` / `yyyyMM` và cửa sổ nhắc hạn 3 ngày; không phụ thuộc đồng hồ hệ thống thực. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp lịch/người nhận: Schedule DAILY 07:00 offset=-480, Audience='VIP', SendEmail=false; seed 1 VIP + 1 FREE. 2) Khởi tạo worker với `IServiceScopeFactory` test và gọi `RunOnceAsync` tại mốc UTC cố định: utcNow = 2026-12-19T15:00:00Z. 3) Ghi nhận giá trị số nguyên trả về (số thông báo phát thành công trong chu kỳ). 4) Truy vấn bảng `Notifications`, `NotificationSchedules`/`NotificationRecipients` và spy SignalR/FCM/SMTP: Kiểm tra số thông báo phát ra, `LastTriggeredUtc` và định dạng `EventKey`. 5) Gọi lại `RunOnceAsync` thêm lần nữa trong cùng kỳ/cửa sổ để xác nhận chống gửi trùng (idempotency = 0). |
| 7 | **Dữ liệu để kiểm thử** | Seed: Schedule DAILY 07:00 offset=-480, Audience='VIP', SendEmail=false; seed 1 VIP + 1 FREE; Clock: `utcNow = 2026-12-19T15:00:00Z`. |
| 8 | **Kết quả mong đợi** | Phát đúng cho tệp `VIP` (`1` người nhận), đẩy SignalR+FCM, `emailsSentCount=0`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: RecurringNotificationWorker (ExecuteAsync/RunOnceAsync/ResolveDuePeriodKey); NotificationApplicationService.DispatchScheduleAsync. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 85. NOT-SCHEDULE-0085 — RecurringNotificationWorker — Biên đúng phút hẹn (UTC-8 Los Angeles, 07:00, Audience=VIP, SendEmail=true) tại `2026-12-19T15:00:00Z` [NOT-SCHEDULE-0085]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 85 |
| 2 | **ID/Mã kiểm thử** | NOT-SCHEDULE-0085 |
| 3 | **Tên kiểm thử** | RecurringNotificationWorker — Biên đúng phút hẹn (UTC-8 Los Angeles, 07:00, Audience=VIP, SendEmail=true) tại `2026-12-19T15:00:00Z` [NOT-SCHEDULE-0085] |
| 4 | **Mô tả kiểm thử** | Xác minh bộ lập lịch thông báo định kỳ hàng ngày/hàng tháng (`RecurringNotificationWorker`): Biên đúng phút hẹn (UTC-8 Los Angeles, 07:00, Audience=VIP, SendEmail=true) tại `2026-12-19T15:00:00Z`. |
| 5 | **Môi trường kiểm thử** | Môi trường Worker QA cô lập với đồng hồ UTC cố định (`utcNow` truyền trực tiếp vào `RunOnceAsync`); NotificationDbContext riêng, spy SignalR/FCM/SMTP để đếm chính xác số thông báo phát ra theo từng kỳ `yyyyMMdd` / `yyyyMM` và cửa sổ nhắc hạn 3 ngày; không phụ thuộc đồng hồ hệ thống thực. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp lịch/người nhận: Schedule DAILY 07:00 offset=-480, Audience='VIP', SendEmail=true, SMTP bật; seed 1 VIP + 1 FREE. 2) Khởi tạo worker với `IServiceScopeFactory` test và gọi `RunOnceAsync` tại mốc UTC cố định: utcNow = 2026-12-19T15:00:00Z. 3) Ghi nhận giá trị số nguyên trả về (số thông báo phát thành công trong chu kỳ). 4) Truy vấn bảng `Notifications`, `NotificationSchedules`/`NotificationRecipients` và spy SignalR/FCM/SMTP: Kiểm tra số thông báo phát ra, `LastTriggeredUtc` và định dạng `EventKey`. 5) Gọi lại `RunOnceAsync` thêm lần nữa trong cùng kỳ/cửa sổ để xác nhận chống gửi trùng (idempotency = 0). |
| 7 | **Dữ liệu để kiểm thử** | Seed: Schedule DAILY 07:00 offset=-480, Audience='VIP', SendEmail=true, SMTP bật; seed 1 VIP + 1 FREE; Clock: `utcNow = 2026-12-19T15:00:00Z`. |
| 8 | **Kết quả mong đợi** | Phát đúng cho tệp `VIP` qua cả In-App, SignalR, FCM lẫn SMTP Email; cập nhật `LastTriggeredUtc=2026-12-19T15:00:00Z`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: RecurringNotificationWorker (ExecuteAsync/RunOnceAsync/ResolveDuePeriodKey); NotificationApplicationService.DispatchScheduleAsync. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 86. NOT-SCHEDULE-0086 — RecurringNotificationWorker — Biên sớm 1 phút (UTC-8 Los Angeles, 07:00, Audience=FREE) tại `2026-12-19T14:59:00Z` -> chưa kích hoạt [NOT-SCHEDULE-0086]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 86 |
| 2 | **ID/Mã kiểm thử** | NOT-SCHEDULE-0086 |
| 3 | **Tên kiểm thử** | RecurringNotificationWorker — Biên sớm 1 phút (UTC-8 Los Angeles, 07:00, Audience=FREE) tại `2026-12-19T14:59:00Z` -> chưa kích hoạt [NOT-SCHEDULE-0086] |
| 4 | **Mô tả kiểm thử** | Xác minh bộ lập lịch thông báo định kỳ hàng ngày/hàng tháng (`RecurringNotificationWorker`): Biên sớm 1 phút (UTC-8 Los Angeles, 07:00, Audience=FREE) tại `2026-12-19T14:59:00Z` -> chưa kích hoạt. |
| 5 | **Môi trường kiểm thử** | Môi trường Worker QA cô lập với đồng hồ UTC cố định (`utcNow` truyền trực tiếp vào `RunOnceAsync`); NotificationDbContext riêng, spy SignalR/FCM/SMTP để đếm chính xác số thông báo phát ra theo từng kỳ `yyyyMMdd` / `yyyyMM` và cửa sổ nhắc hạn 3 ngày; không phụ thuộc đồng hồ hệ thống thực. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp lịch/người nhận: Schedule DAILY 07:00 offset=-480, Audience='FREE', IsEnabled=true; seed đủ VIP & FREE. 2) Khởi tạo worker với `IServiceScopeFactory` test và gọi `RunOnceAsync` tại mốc UTC cố định: utcNow = 2026-12-19T14:59:00Z. 3) Ghi nhận giá trị số nguyên trả về (số thông báo phát thành công trong chu kỳ). 4) Truy vấn bảng `Notifications`, `NotificationSchedules`/`NotificationRecipients` và spy SignalR/FCM/SMTP: Kiểm tra số thông báo phát ra, `LastTriggeredUtc` và định dạng `EventKey`. 5) Gọi lại `RunOnceAsync` thêm lần nữa trong cùng kỳ/cửa sổ để xác nhận chống gửi trùng (idempotency = 0). |
| 7 | **Dữ liệu để kiểm thử** | Seed: Schedule DAILY 07:00 offset=-480, Audience='FREE', IsEnabled=true; seed đủ VIP & FREE; Clock: `utcNow = 2026-12-19T14:59:00Z`. |
| 8 | **Kết quả mong đợi** | Chưa tới giờ hẹn địa phương (`hasReachedTimeOfDay == false`) -> `RunOnceAsync` trả `0`, 0 bản ghi DB. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: RecurringNotificationWorker (ExecuteAsync/RunOnceAsync/ResolveDuePeriodKey); NotificationApplicationService.DispatchScheduleAsync. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 87. NOT-SCHEDULE-0087 — RecurringNotificationWorker — Biên đúng phút hẹn (UTC-8 Los Angeles, 07:00, Audience=FREE, SendEmail=false) tại `2026-12-19T15:00:00Z` [NOT-SCHEDULE-0087]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 87 |
| 2 | **ID/Mã kiểm thử** | NOT-SCHEDULE-0087 |
| 3 | **Tên kiểm thử** | RecurringNotificationWorker — Biên đúng phút hẹn (UTC-8 Los Angeles, 07:00, Audience=FREE, SendEmail=false) tại `2026-12-19T15:00:00Z` [NOT-SCHEDULE-0087] |
| 4 | **Mô tả kiểm thử** | Xác minh bộ lập lịch thông báo định kỳ hàng ngày/hàng tháng (`RecurringNotificationWorker`): Biên đúng phút hẹn (UTC-8 Los Angeles, 07:00, Audience=FREE, SendEmail=false) tại `2026-12-19T15:00:00Z`. |
| 5 | **Môi trường kiểm thử** | Môi trường Worker QA cô lập với đồng hồ UTC cố định (`utcNow` truyền trực tiếp vào `RunOnceAsync`); NotificationDbContext riêng, spy SignalR/FCM/SMTP để đếm chính xác số thông báo phát ra theo từng kỳ `yyyyMMdd` / `yyyyMM` và cửa sổ nhắc hạn 3 ngày; không phụ thuộc đồng hồ hệ thống thực. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp lịch/người nhận: Schedule DAILY 07:00 offset=-480, Audience='FREE', SendEmail=false; seed 1 VIP + 1 FREE. 2) Khởi tạo worker với `IServiceScopeFactory` test và gọi `RunOnceAsync` tại mốc UTC cố định: utcNow = 2026-12-19T15:00:00Z. 3) Ghi nhận giá trị số nguyên trả về (số thông báo phát thành công trong chu kỳ). 4) Truy vấn bảng `Notifications`, `NotificationSchedules`/`NotificationRecipients` và spy SignalR/FCM/SMTP: Kiểm tra số thông báo phát ra, `LastTriggeredUtc` và định dạng `EventKey`. 5) Gọi lại `RunOnceAsync` thêm lần nữa trong cùng kỳ/cửa sổ để xác nhận chống gửi trùng (idempotency = 0). |
| 7 | **Dữ liệu để kiểm thử** | Seed: Schedule DAILY 07:00 offset=-480, Audience='FREE', SendEmail=false; seed 1 VIP + 1 FREE; Clock: `utcNow = 2026-12-19T15:00:00Z`. |
| 8 | **Kết quả mong đợi** | Phát đúng cho tệp `FREE` (`1` người nhận), đẩy SignalR+FCM, `emailsSentCount=0`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: RecurringNotificationWorker (ExecuteAsync/RunOnceAsync/ResolveDuePeriodKey); NotificationApplicationService.DispatchScheduleAsync. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 88. NOT-SCHEDULE-0088 — RecurringNotificationWorker — Biên đúng phút hẹn (UTC-8 Los Angeles, 07:00, Audience=FREE, SendEmail=true) tại `2026-12-19T15:00:00Z` [NOT-SCHEDULE-0088]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 88 |
| 2 | **ID/Mã kiểm thử** | NOT-SCHEDULE-0088 |
| 3 | **Tên kiểm thử** | RecurringNotificationWorker — Biên đúng phút hẹn (UTC-8 Los Angeles, 07:00, Audience=FREE, SendEmail=true) tại `2026-12-19T15:00:00Z` [NOT-SCHEDULE-0088] |
| 4 | **Mô tả kiểm thử** | Xác minh bộ lập lịch thông báo định kỳ hàng ngày/hàng tháng (`RecurringNotificationWorker`): Biên đúng phút hẹn (UTC-8 Los Angeles, 07:00, Audience=FREE, SendEmail=true) tại `2026-12-19T15:00:00Z`. |
| 5 | **Môi trường kiểm thử** | Môi trường Worker QA cô lập với đồng hồ UTC cố định (`utcNow` truyền trực tiếp vào `RunOnceAsync`); NotificationDbContext riêng, spy SignalR/FCM/SMTP để đếm chính xác số thông báo phát ra theo từng kỳ `yyyyMMdd` / `yyyyMM` và cửa sổ nhắc hạn 3 ngày; không phụ thuộc đồng hồ hệ thống thực. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp lịch/người nhận: Schedule DAILY 07:00 offset=-480, Audience='FREE', SendEmail=true, SMTP bật; seed 1 VIP + 1 FREE. 2) Khởi tạo worker với `IServiceScopeFactory` test và gọi `RunOnceAsync` tại mốc UTC cố định: utcNow = 2026-12-19T15:00:00Z. 3) Ghi nhận giá trị số nguyên trả về (số thông báo phát thành công trong chu kỳ). 4) Truy vấn bảng `Notifications`, `NotificationSchedules`/`NotificationRecipients` và spy SignalR/FCM/SMTP: Kiểm tra số thông báo phát ra, `LastTriggeredUtc` và định dạng `EventKey`. 5) Gọi lại `RunOnceAsync` thêm lần nữa trong cùng kỳ/cửa sổ để xác nhận chống gửi trùng (idempotency = 0). |
| 7 | **Dữ liệu để kiểm thử** | Seed: Schedule DAILY 07:00 offset=-480, Audience='FREE', SendEmail=true, SMTP bật; seed 1 VIP + 1 FREE; Clock: `utcNow = 2026-12-19T15:00:00Z`. |
| 8 | **Kết quả mong đợi** | Phát đúng cho tệp `FREE` qua cả In-App, SignalR, FCM lẫn SMTP Email; cập nhật `LastTriggeredUtc=2026-12-19T15:00:00Z`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: RecurringNotificationWorker (ExecuteAsync/RunOnceAsync/ResolveDuePeriodKey); NotificationApplicationService.DispatchScheduleAsync. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 89. NOT-SCHEDULE-0089 — RecurringNotificationWorker — Frequency viết chữ thường `'monthly'` trong DB vẫn được `ResolveDuePeriodKey` so sánh không phân biệt hoa thường [NOT-SCHEDULE-0089]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 89 |
| 2 | **ID/Mã kiểm thử** | NOT-SCHEDULE-0089 |
| 3 | **Tên kiểm thử** | RecurringNotificationWorker — Frequency viết chữ thường `'monthly'` trong DB vẫn được `ResolveDuePeriodKey` so sánh không phân biệt hoa thường [NOT-SCHEDULE-0089] |
| 4 | **Mô tả kiểm thử** | Xác minh bộ lập lịch thông báo định kỳ hàng ngày/hàng tháng (`RecurringNotificationWorker`): Frequency viết chữ thường `'monthly'` trong DB vẫn được `ResolveDuePeriodKey` so sánh không phân biệt hoa thường. |
| 5 | **Môi trường kiểm thử** | Môi trường Worker QA cô lập với đồng hồ UTC cố định (`utcNow` truyền trực tiếp vào `RunOnceAsync`); NotificationDbContext riêng, spy SignalR/FCM/SMTP để đếm chính xác số thông báo phát ra theo từng kỳ `yyyyMMdd` / `yyyyMM` và cửa sổ nhắc hạn 3 ngày; không phụ thuộc đồng hồ hệ thống thực. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp lịch/người nhận: Seed trực tiếp Schedule `Frequency='monthly', DayOfMonth=19, HourLocal=9, Offset=0`. 2) Khởi tạo worker với `IServiceScopeFactory` test và gọi `RunOnceAsync` tại mốc UTC cố định: utcNow = 2026-12-19T09:00:00Z. 3) Ghi nhận giá trị số nguyên trả về (số thông báo phát thành công trong chu kỳ). 4) Truy vấn bảng `Notifications`, `NotificationSchedules`/`NotificationRecipients` và spy SignalR/FCM/SMTP: Kiểm tra số thông báo phát ra, `LastTriggeredUtc` và định dạng `EventKey`. 5) Gọi lại `RunOnceAsync` thêm lần nữa trong cùng kỳ/cửa sổ để xác nhận chống gửi trùng (idempotency = 0). |
| 7 | **Dữ liệu để kiểm thử** | Seed: Seed trực tiếp Schedule `Frequency='monthly', DayOfMonth=19, HourLocal=9, Offset=0`; Clock: `utcNow = 2026-12-19T09:00:00Z`. |
| 8 | **Kết quả mong đợi** | `string.Equals(..., "MONTHLY", OrdinalIgnoreCase)` khớp đúng -> sinh `periodKey='202612'`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: RecurringNotificationWorker (ExecuteAsync/RunOnceAsync/ResolveDuePeriodKey); NotificationApplicationService.DispatchScheduleAsync. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 90. NOT-SCHEDULE-0090 — RecurringNotificationWorker — Lịch có >500 người nhận (525 active recipients) chạy qua `RecurringNotificationWorker` chia lô mượt mà [NOT-SCHEDULE-0090]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 90 |
| 2 | **ID/Mã kiểm thử** | NOT-SCHEDULE-0090 |
| 3 | **Tên kiểm thử** | RecurringNotificationWorker — Lịch có >500 người nhận (525 active recipients) chạy qua `RecurringNotificationWorker` chia lô mượt mà [NOT-SCHEDULE-0090] |
| 4 | **Mô tả kiểm thử** | Xác minh bộ lập lịch thông báo định kỳ hàng ngày/hàng tháng (`RecurringNotificationWorker`): Lịch có >500 người nhận (525 active recipients) chạy qua `RecurringNotificationWorker` chia lô mượt mà. |
| 5 | **Môi trường kiểm thử** | Môi trường Worker QA cô lập với đồng hồ UTC cố định (`utcNow` truyền trực tiếp vào `RunOnceAsync`); NotificationDbContext riêng, spy SignalR/FCM/SMTP để đếm chính xác số thông báo phát ra theo từng kỳ `yyyyMMdd` / `yyyyMM` và cửa sổ nhắc hạn 3 ngày; không phụ thuộc đồng hồ hệ thống thực. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp lịch/người nhận: Schedule DAILY 09:00 UTC, Audience='ALL', seed 525 recipients. 2) Khởi tạo worker với `IServiceScopeFactory` test và gọi `RunOnceAsync` tại mốc UTC cố định: utcNow = 2026-12-19T09:00:00Z. 3) Ghi nhận giá trị số nguyên trả về (số thông báo phát thành công trong chu kỳ). 4) Truy vấn bảng `Notifications`, `NotificationSchedules`/`NotificationRecipients` và spy SignalR/FCM/SMTP: Kiểm tra số thông báo phát ra, `LastTriggeredUtc` và định dạng `EventKey`. 5) Gọi lại `RunOnceAsync` thêm lần nữa trong cùng kỳ/cửa sổ để xác nhận chống gửi trùng (idempotency = 0). |
| 7 | **Dữ liệu để kiểm thử** | Seed: Schedule DAILY 09:00 UTC, Audience='ALL', seed 525 recipients; Clock: `utcNow = 2026-12-19T09:00:00Z`. |
| 8 | **Kết quả mong đợi** | `RunOnceAsync` trả `525`, lưu đủ 525 thông báo không trùng khóa. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: RecurringNotificationWorker (ExecuteAsync/RunOnceAsync/ResolveDuePeriodKey); NotificationApplicationService.DispatchScheduleAsync. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 91. NOT-SCHEDULE-0091 — RecurringNotificationWorker — Ngoại lệ DB tạm thời trong `ExecuteAsync` được bắt và log mà không làm chết BackgroundService [NOT-SCHEDULE-0091]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 91 |
| 2 | **ID/Mã kiểm thử** | NOT-SCHEDULE-0091 |
| 3 | **Tên kiểm thử** | RecurringNotificationWorker — Ngoại lệ DB tạm thời trong `ExecuteAsync` được bắt và log mà không làm chết BackgroundService [NOT-SCHEDULE-0091] |
| 4 | **Mô tả kiểm thử** | Xác minh bộ lập lịch thông báo định kỳ hàng ngày/hàng tháng (`RecurringNotificationWorker`): Ngoại lệ DB tạm thời trong `ExecuteAsync` được bắt và log mà không làm chết BackgroundService. |
| 5 | **Môi trường kiểm thử** | Môi trường Worker QA cô lập với đồng hồ UTC cố định (`utcNow` truyền trực tiếp vào `RunOnceAsync`); NotificationDbContext riêng, spy SignalR/FCM/SMTP để đếm chính xác số thông báo phát ra theo từng kỳ `yyyyMMdd` / `yyyyMM` và cửa sổ nhắc hạn 3 ngày; không phụ thuộc đồng hồ hệ thống thực. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp lịch/người nhận: Giả lập lỗi kết nối SQL ở chu kỳ đầu, hồi phục ở chu kỳ sau. 2) Khởi tạo worker với `IServiceScopeFactory` test và gọi `RunOnceAsync` tại mốc UTC cố định: Chạy vòng lặp `ExecuteAsync`. 3) Ghi nhận giá trị số nguyên trả về (số thông báo phát thành công trong chu kỳ). 4) Truy vấn bảng `Notifications`, `NotificationSchedules`/`NotificationRecipients` và spy SignalR/FCM/SMTP: Kiểm tra số thông báo phát ra, `LastTriggeredUtc` và định dạng `EventKey`. 5) Gọi lại `RunOnceAsync` thêm lần nữa trong cùng kỳ/cửa sổ để xác nhận chống gửi trùng (idempotency = 0). |
| 7 | **Dữ liệu để kiểm thử** | Seed: Giả lập lỗi kết nối SQL ở chu kỳ đầu, hồi phục ở chu kỳ sau; Clock: `Chạy vòng lặp `ExecuteAsync``. |
| 8 | **Kết quả mong đợi** | Khối `catch (Exception ex) when (ex is not OperationCanceledException)` ghi `LogError` và tiếp tục chu kỳ kế tiếp. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: RecurringNotificationWorker (ExecuteAsync/RunOnceAsync/ResolveDuePeriodKey); NotificationApplicationService.DispatchScheduleAsync. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 92. NOT-SCHEDULE-0092 — RecurringNotificationWorker — Hủy `stoppingToken` trong lúc worker đang ngủ `Task.Delay` thoát vòng lặp sạch sẽ [NOT-SCHEDULE-0092]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 92 |
| 2 | **ID/Mã kiểm thử** | NOT-SCHEDULE-0092 |
| 3 | **Tên kiểm thử** | RecurringNotificationWorker — Hủy `stoppingToken` trong lúc worker đang ngủ `Task.Delay` thoát vòng lặp sạch sẽ [NOT-SCHEDULE-0092] |
| 4 | **Mô tả kiểm thử** | Xác minh bộ lập lịch thông báo định kỳ hàng ngày/hàng tháng (`RecurringNotificationWorker`): Hủy `stoppingToken` trong lúc worker đang ngủ `Task.Delay` thoát vòng lặp sạch sẽ. |
| 5 | **Môi trường kiểm thử** | Môi trường Worker QA cô lập với đồng hồ UTC cố định (`utcNow` truyền trực tiếp vào `RunOnceAsync`); NotificationDbContext riêng, spy SignalR/FCM/SMTP để đếm chính xác số thông báo phát ra theo từng kỳ `yyyyMMdd` / `yyyyMM` và cửa sổ nhắc hạn 3 ngày; không phụ thuộc đồng hồ hệ thống thực. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp lịch/người nhận: Kích hoạt `CancellationTokenSource.Cancel()`. 2) Khởi tạo worker với `IServiceScopeFactory` test và gọi `RunOnceAsync` tại mốc UTC cố định: Đóng ứng dụng. 3) Ghi nhận giá trị số nguyên trả về (số thông báo phát thành công trong chu kỳ). 4) Truy vấn bảng `Notifications`, `NotificationSchedules`/`NotificationRecipients` và spy SignalR/FCM/SMTP: Kiểm tra số thông báo phát ra, `LastTriggeredUtc` và định dạng `EventKey`. 5) Gọi lại `RunOnceAsync` thêm lần nữa trong cùng kỳ/cửa sổ để xác nhận chống gửi trùng (idempotency = 0). |
| 7 | **Dữ liệu để kiểm thử** | Seed: Kích hoạt `CancellationTokenSource.Cancel()`; Clock: `Đóng ứng dụng`. |
| 8 | **Kết quả mong đợi** | Dừng worker ngay lập tức không treo shutdown. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: RecurringNotificationWorker (ExecuteAsync/RunOnceAsync/ResolveDuePeriodKey); NotificationApplicationService.DispatchScheduleAsync. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 93. NOT-SCHEDULE-0093 — RecurringNotificationWorker — Lịch MONTHLY với `DayOfMonth = 30` trong tháng 02/2026 co về chạy đúng ngày 28/02 [NOT-SCHEDULE-0093]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 93 |
| 2 | **ID/Mã kiểm thử** | NOT-SCHEDULE-0093 |
| 3 | **Tên kiểm thử** | RecurringNotificationWorker — Lịch MONTHLY với `DayOfMonth = 30` trong tháng 02/2026 co về chạy đúng ngày 28/02 [NOT-SCHEDULE-0093] |
| 4 | **Mô tả kiểm thử** | Xác minh bộ lập lịch thông báo định kỳ hàng ngày/hàng tháng (`RecurringNotificationWorker`): Lịch MONTHLY với `DayOfMonth = 30` trong tháng 02/2026 co về chạy đúng ngày 28/02. |
| 5 | **Môi trường kiểm thử** | Môi trường Worker QA cô lập với đồng hồ UTC cố định (`utcNow` truyền trực tiếp vào `RunOnceAsync`); NotificationDbContext riêng, spy SignalR/FCM/SMTP để đếm chính xác số thông báo phát ra theo từng kỳ `yyyyMMdd` / `yyyyMM` và cửa sổ nhắc hạn 3 ngày; không phụ thuộc đồng hồ hệ thống thực. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp lịch/người nhận: Schedule MONTHLY Day=30, 09:00 UTC. 2) Khởi tạo worker với `IServiceScopeFactory` test và gọi `RunOnceAsync` tại mốc UTC cố định: utcNow = 2026-02-28T09:00:00Z. 3) Ghi nhận giá trị số nguyên trả về (số thông báo phát thành công trong chu kỳ). 4) Truy vấn bảng `Notifications`, `NotificationSchedules`/`NotificationRecipients` và spy SignalR/FCM/SMTP: Kiểm tra số thông báo phát ra, `LastTriggeredUtc` và định dạng `EventKey`. 5) Gọi lại `RunOnceAsync` thêm lần nữa trong cùng kỳ/cửa sổ để xác nhận chống gửi trùng (idempotency = 0). |
| 7 | **Dữ liệu để kiểm thử** | Seed: Schedule MONTHLY Day=30, 09:00 UTC; Clock: `utcNow = 2026-02-28T09:00:00Z`. |
| 8 | **Kết quả mong đợi** | `Math.Clamp(30, 1, 28) == 28` -> phát thành công kỳ `202602`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: RecurringNotificationWorker (ExecuteAsync/RunOnceAsync/ResolveDuePeriodKey); NotificationApplicationService.DispatchScheduleAsync. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 94. NOT-SCHEDULE-0094 — RecurringNotificationWorker — Lịch MONTHLY với `DayOfMonth = 30` trong tháng 02/2028 (năm nhuận) co về chạy đúng ngày 29/02 [NOT-SCHEDULE-0094]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 94 |
| 2 | **ID/Mã kiểm thử** | NOT-SCHEDULE-0094 |
| 3 | **Tên kiểm thử** | RecurringNotificationWorker — Lịch MONTHLY với `DayOfMonth = 30` trong tháng 02/2028 (năm nhuận) co về chạy đúng ngày 29/02 [NOT-SCHEDULE-0094] |
| 4 | **Mô tả kiểm thử** | Xác minh bộ lập lịch thông báo định kỳ hàng ngày/hàng tháng (`RecurringNotificationWorker`): Lịch MONTHLY với `DayOfMonth = 30` trong tháng 02/2028 (năm nhuận) co về chạy đúng ngày 29/02. |
| 5 | **Môi trường kiểm thử** | Môi trường Worker QA cô lập với đồng hồ UTC cố định (`utcNow` truyền trực tiếp vào `RunOnceAsync`); NotificationDbContext riêng, spy SignalR/FCM/SMTP để đếm chính xác số thông báo phát ra theo từng kỳ `yyyyMMdd` / `yyyyMM` và cửa sổ nhắc hạn 3 ngày; không phụ thuộc đồng hồ hệ thống thực. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp lịch/người nhận: Schedule MONTHLY Day=30, 09:00 UTC. 2) Khởi tạo worker với `IServiceScopeFactory` test và gọi `RunOnceAsync` tại mốc UTC cố định: utcNow = 2028-02-29T09:00:00Z. 3) Ghi nhận giá trị số nguyên trả về (số thông báo phát thành công trong chu kỳ). 4) Truy vấn bảng `Notifications`, `NotificationSchedules`/`NotificationRecipients` và spy SignalR/FCM/SMTP: Kiểm tra số thông báo phát ra, `LastTriggeredUtc` và định dạng `EventKey`. 5) Gọi lại `RunOnceAsync` thêm lần nữa trong cùng kỳ/cửa sổ để xác nhận chống gửi trùng (idempotency = 0). |
| 7 | **Dữ liệu để kiểm thử** | Seed: Schedule MONTHLY Day=30, 09:00 UTC; Clock: `utcNow = 2028-02-29T09:00:00Z`. |
| 8 | **Kết quả mong đợi** | `Math.Clamp(30, 1, 29) == 29` -> phát thành công kỳ `202802`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: RecurringNotificationWorker (ExecuteAsync/RunOnceAsync/ResolveDuePeriodKey); NotificationApplicationService.DispatchScheduleAsync. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 95. NOT-SCHEDULE-0095 — RecurringNotificationWorker — Lịch MONTHLY đã chạy ngày 28/02 (do clamp từ 31), sang tháng 03/2026 chỉ chạy vào đúng ngày 31/03 [NOT-SCHEDULE-0095]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 95 |
| 2 | **ID/Mã kiểm thử** | NOT-SCHEDULE-0095 |
| 3 | **Tên kiểm thử** | RecurringNotificationWorker — Lịch MONTHLY đã chạy ngày 28/02 (do clamp từ 31), sang tháng 03/2026 chỉ chạy vào đúng ngày 31/03 [NOT-SCHEDULE-0095] |
| 4 | **Mô tả kiểm thử** | Xác minh bộ lập lịch thông báo định kỳ hàng ngày/hàng tháng (`RecurringNotificationWorker`): Lịch MONTHLY đã chạy ngày 28/02 (do clamp từ 31), sang tháng 03/2026 chỉ chạy vào đúng ngày 31/03. |
| 5 | **Môi trường kiểm thử** | Môi trường Worker QA cô lập với đồng hồ UTC cố định (`utcNow` truyền trực tiếp vào `RunOnceAsync`); NotificationDbContext riêng, spy SignalR/FCM/SMTP để đếm chính xác số thông báo phát ra theo từng kỳ `yyyyMMdd` / `yyyyMM` và cửa sổ nhắc hạn 3 ngày; không phụ thuộc đồng hồ hệ thống thực. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp lịch/người nhận: Schedule MONTHLY Day=31 đã có `LastTriggeredUtc=2026-02-28T09:00Z`. 2) Khởi tạo worker với `IServiceScopeFactory` test và gọi `RunOnceAsync` tại mốc UTC cố định: Kiểm tra ngày `2026-03-28T09:00Z` và `2026-03-31T09:00Z`. 3) Ghi nhận giá trị số nguyên trả về (số thông báo phát thành công trong chu kỳ). 4) Truy vấn bảng `Notifications`, `NotificationSchedules`/`NotificationRecipients` và spy SignalR/FCM/SMTP: Kiểm tra số thông báo phát ra, `LastTriggeredUtc` và định dạng `EventKey`. 5) Gọi lại `RunOnceAsync` thêm lần nữa trong cùng kỳ/cửa sổ để xác nhận chống gửi trùng (idempotency = 0). |
| 7 | **Dữ liệu để kiểm thử** | Seed: Schedule MONTHLY Day=31 đã có `LastTriggeredUtc=2026-02-28T09:00Z`; Clock: `Kiểm tra ngày `2026-03-28T09:00Z` và `2026-03-31T09:00Z``. |
| 8 | **Kết quả mong đợi** | Ngày 28/03 trả `0` (`targetDay=31`); ngày 31/03 phát thành công kỳ `202603`! |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: RecurringNotificationWorker (ExecuteAsync/RunOnceAsync/ResolveDuePeriodKey); NotificationApplicationService.DispatchScheduleAsync. Thiết kế test case chi tiết; chưa chạy thực tế. |

### 96. NOT-SCHEDULE-0096 — SubscriptionReminderWorker — Ngoài cửa sổ 3 ngày (+3 ngày 1 giây): chưa phát thông báo nhắc hạn [NOT-SCHEDULE-0096]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 96 |
| 2 | **ID/Mã kiểm thử** | NOT-SCHEDULE-0096 |
| 3 | **Tên kiểm thử** | SubscriptionReminderWorker — Ngoài cửa sổ 3 ngày (+3 ngày 1 giây): chưa phát thông báo nhắc hạn [NOT-SCHEDULE-0096] |
| 4 | **Mô tả kiểm thử** | Xác minh worker tự động nhắc gia hạn trước 3 ngày và thu hồi trạng thái VIP hết hạn (`SubscriptionReminderWorker`): Ngoài cửa sổ 3 ngày (+3 ngày 1 giây): chưa phát thông báo nhắc hạn. |
| 5 | **Môi trường kiểm thử** | Môi trường Worker QA cô lập với đồng hồ UTC cố định (`utcNow` truyền trực tiếp vào `RunOnceAsync`); NotificationDbContext riêng, spy SignalR/FCM/SMTP để đếm chính xác số thông báo phát ra theo từng kỳ `yyyyMMdd` / `yyyyMM` và cửa sổ nhắc hạn 3 ngày; không phụ thuộc đồng hồ hệ thống thực. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp lịch/người nhận: User 10 (`IsActive=true, Role='MEMBER', SubscriptionEndUtc = utcNow + 3d + 1s`). 2) Khởi tạo worker với `IServiceScopeFactory` test và gọi `RunOnceAsync` tại mốc UTC cố định: utcNow = 2026-12-19T09:00:00Z. 3) Ghi nhận giá trị số nguyên trả về (số thông báo phát thành công trong chu kỳ). 4) Truy vấn bảng `Notifications`, `NotificationSchedules`/`NotificationRecipients` và spy SignalR/FCM/SMTP: Kiểm tra `Recipients.IsActive`, nội dung số ngày `day/days`, `EventKey` và số lượt gọi SMTP. 5) Gọi lại `RunOnceAsync` thêm lần nữa trong cùng kỳ/cửa sổ để xác nhận chống gửi trùng (idempotency = 0). |
| 7 | **Dữ liệu để kiểm thử** | Seed: User 10 (`IsActive=true, Role='MEMBER', SubscriptionEndUtc = utcNow + 3d + 1s`); Clock: `utcNow = 2026-12-19T09:00:00Z`. |
| 8 | **Kết quả mong đợi** | `RunOnceAsync` trả `0`; `IsActive` giữ `true`, 0 bản ghi `Notifications`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: SubscriptionReminderWorker (ExecuteAsync/RunOnceAsync). Thiết kế test case chi tiết; chưa chạy thực tế. |

### 97. NOT-SCHEDULE-0097 — SubscriptionReminderWorker — Đúng biên 3 ngày chẵn (`endUtc == utcNow + 72 giờ`): phát thông báo nhắc hạn 'expires in 3 days' [NOT-SCHEDULE-0097]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 97 |
| 2 | **ID/Mã kiểm thử** | NOT-SCHEDULE-0097 |
| 3 | **Tên kiểm thử** | SubscriptionReminderWorker — Đúng biên 3 ngày chẵn (`endUtc == utcNow + 72 giờ`): phát thông báo nhắc hạn 'expires in 3 days' [NOT-SCHEDULE-0097] |
| 4 | **Mô tả kiểm thử** | Xác minh worker tự động nhắc gia hạn trước 3 ngày và thu hồi trạng thái VIP hết hạn (`SubscriptionReminderWorker`): Đúng biên 3 ngày chẵn (`endUtc == utcNow + 72 giờ`): phát thông báo nhắc hạn 'expires in 3 days'. |
| 5 | **Môi trường kiểm thử** | Môi trường Worker QA cô lập với đồng hồ UTC cố định (`utcNow` truyền trực tiếp vào `RunOnceAsync`); NotificationDbContext riêng, spy SignalR/FCM/SMTP để đếm chính xác số thông báo phát ra theo từng kỳ `yyyyMMdd` / `yyyyMM` và cửa sổ nhắc hạn 3 ngày; không phụ thuộc đồng hồ hệ thống thực. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp lịch/người nhận: User 10 (`IsActive=true, Role='MEMBER', SubscriptionEndUtc = utcNow + 72h`). 2) Khởi tạo worker với `IServiceScopeFactory` test và gọi `RunOnceAsync` tại mốc UTC cố định: utcNow = 2026-12-19T09:00:00Z. 3) Ghi nhận giá trị số nguyên trả về (số thông báo phát thành công trong chu kỳ). 4) Truy vấn bảng `Notifications`, `NotificationSchedules`/`NotificationRecipients` và spy SignalR/FCM/SMTP: Kiểm tra `Recipients.IsActive`, nội dung số ngày `day/days`, `EventKey` và số lượt gọi SMTP. 5) Gọi lại `RunOnceAsync` thêm lần nữa trong cùng kỳ/cửa sổ để xác nhận chống gửi trùng (idempotency = 0). |
| 7 | **Dữ liệu để kiểm thử** | Seed: User 10 (`IsActive=true, Role='MEMBER', SubscriptionEndUtc = utcNow + 72h`); Clock: `utcNow = 2026-12-19T09:00:00Z`. |
| 8 | **Kết quả mong đợi** | `RunOnceAsync` trả `1`; tạo thông báo `'Your VIP pass is expiring soon'`, nội dung `'Your VIP membership expires in 3 days. Renew now...'`, `TargetUrl='/profile'`, `IsActive` vẫn `true`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: SubscriptionReminderWorker (ExecuteAsync/RunOnceAsync). Thiết kế test case chi tiết; chưa chạy thực tế. |

### 98. NOT-SCHEDULE-0098 — SubscriptionReminderWorker — Còn 2 ngày 1 phút (`+48h 01m`): làm tròn lên `Math.Ceiling` hiển thị '3 days' (số nhiều) [NOT-SCHEDULE-0098]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 98 |
| 2 | **ID/Mã kiểm thử** | NOT-SCHEDULE-0098 |
| 3 | **Tên kiểm thử** | SubscriptionReminderWorker — Còn 2 ngày 1 phút (`+48h 01m`): làm tròn lên `Math.Ceiling` hiển thị '3 days' (số nhiều) [NOT-SCHEDULE-0098] |
| 4 | **Mô tả kiểm thử** | Xác minh worker tự động nhắc gia hạn trước 3 ngày và thu hồi trạng thái VIP hết hạn (`SubscriptionReminderWorker`): Còn 2 ngày 1 phút (`+48h 01m`): làm tròn lên `Math.Ceiling` hiển thị '3 days' (số nhiều). |
| 5 | **Môi trường kiểm thử** | Môi trường Worker QA cô lập với đồng hồ UTC cố định (`utcNow` truyền trực tiếp vào `RunOnceAsync`); NotificationDbContext riêng, spy SignalR/FCM/SMTP để đếm chính xác số thông báo phát ra theo từng kỳ `yyyyMMdd` / `yyyyMM` và cửa sổ nhắc hạn 3 ngày; không phụ thuộc đồng hồ hệ thống thực. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp lịch/người nhận: User 10 (`SubscriptionEndUtc = utcNow + 48h 1m`). 2) Khởi tạo worker với `IServiceScopeFactory` test và gọi `RunOnceAsync` tại mốc UTC cố định: utcNow = 2026-12-19T09:00:00Z. 3) Ghi nhận giá trị số nguyên trả về (số thông báo phát thành công trong chu kỳ). 4) Truy vấn bảng `Notifications`, `NotificationSchedules`/`NotificationRecipients` và spy SignalR/FCM/SMTP: Kiểm tra `Recipients.IsActive`, nội dung số ngày `day/days`, `EventKey` và số lượt gọi SMTP. 5) Gọi lại `RunOnceAsync` thêm lần nữa trong cùng kỳ/cửa sổ để xác nhận chống gửi trùng (idempotency = 0). |
| 7 | **Dữ liệu để kiểm thử** | Seed: User 10 (`SubscriptionEndUtc = utcNow + 48h 1m`); Clock: `utcNow = 2026-12-19T09:00:00Z`. |
| 8 | **Kết quả mong đợi** | Tạo 1 thông báo với cụm từ `'expires in 3 days'`, `EventKey='subscription.expiring.3d:10:20261221'`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: SubscriptionReminderWorker (ExecuteAsync/RunOnceAsync). Thiết kế test case chi tiết; chưa chạy thực tế. |

### 99. NOT-SCHEDULE-0099 — SubscriptionReminderWorker — Đúng biên 48 giờ (`+48h`): hiển thị '2 days' (số nhiều) [NOT-SCHEDULE-0099]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 99 |
| 2 | **ID/Mã kiểm thử** | NOT-SCHEDULE-0099 |
| 3 | **Tên kiểm thử** | SubscriptionReminderWorker — Đúng biên 48 giờ (`+48h`): hiển thị '2 days' (số nhiều) [NOT-SCHEDULE-0099] |
| 4 | **Mô tả kiểm thử** | Xác minh worker tự động nhắc gia hạn trước 3 ngày và thu hồi trạng thái VIP hết hạn (`SubscriptionReminderWorker`): Đúng biên 48 giờ (`+48h`): hiển thị '2 days' (số nhiều). |
| 5 | **Môi trường kiểm thử** | Môi trường Worker QA cô lập với đồng hồ UTC cố định (`utcNow` truyền trực tiếp vào `RunOnceAsync`); NotificationDbContext riêng, spy SignalR/FCM/SMTP để đếm chính xác số thông báo phát ra theo từng kỳ `yyyyMMdd` / `yyyyMM` và cửa sổ nhắc hạn 3 ngày; không phụ thuộc đồng hồ hệ thống thực. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp lịch/người nhận: User 10 (`SubscriptionEndUtc = utcNow + 48h`). 2) Khởi tạo worker với `IServiceScopeFactory` test và gọi `RunOnceAsync` tại mốc UTC cố định: utcNow = 2026-12-19T09:00:00Z. 3) Ghi nhận giá trị số nguyên trả về (số thông báo phát thành công trong chu kỳ). 4) Truy vấn bảng `Notifications`, `NotificationSchedules`/`NotificationRecipients` và spy SignalR/FCM/SMTP: Kiểm tra `Recipients.IsActive`, nội dung số ngày `day/days`, `EventKey` và số lượt gọi SMTP. 5) Gọi lại `RunOnceAsync` thêm lần nữa trong cùng kỳ/cửa sổ để xác nhận chống gửi trùng (idempotency = 0). |
| 7 | **Dữ liệu để kiểm thử** | Seed: User 10 (`SubscriptionEndUtc = utcNow + 48h`); Clock: `utcNow = 2026-12-19T09:00:00Z`. |
| 8 | **Kết quả mong đợi** | Nội dung thông báo chứa `'expires in 2 days'`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: SubscriptionReminderWorker (ExecuteAsync/RunOnceAsync). Thiết kế test case chi tiết; chưa chạy thực tế. |

### 100. NOT-SCHEDULE-0100 — SubscriptionReminderWorker — Còn 24 giờ 1 giây (`+24h 01s`): làm tròn lên hiển thị '2 days' [NOT-SCHEDULE-0100]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 100 |
| 2 | **ID/Mã kiểm thử** | NOT-SCHEDULE-0100 |
| 3 | **Tên kiểm thử** | SubscriptionReminderWorker — Còn 24 giờ 1 giây (`+24h 01s`): làm tròn lên hiển thị '2 days' [NOT-SCHEDULE-0100] |
| 4 | **Mô tả kiểm thử** | Xác minh worker tự động nhắc gia hạn trước 3 ngày và thu hồi trạng thái VIP hết hạn (`SubscriptionReminderWorker`): Còn 24 giờ 1 giây (`+24h 01s`): làm tròn lên hiển thị '2 days'. |
| 5 | **Môi trường kiểm thử** | Môi trường Worker QA cô lập với đồng hồ UTC cố định (`utcNow` truyền trực tiếp vào `RunOnceAsync`); NotificationDbContext riêng, spy SignalR/FCM/SMTP để đếm chính xác số thông báo phát ra theo từng kỳ `yyyyMMdd` / `yyyyMM` và cửa sổ nhắc hạn 3 ngày; không phụ thuộc đồng hồ hệ thống thực. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp lịch/người nhận: User 10 (`SubscriptionEndUtc = utcNow + 24h 1s`). 2) Khởi tạo worker với `IServiceScopeFactory` test và gọi `RunOnceAsync` tại mốc UTC cố định: utcNow = 2026-12-19T09:00:00Z. 3) Ghi nhận giá trị số nguyên trả về (số thông báo phát thành công trong chu kỳ). 4) Truy vấn bảng `Notifications`, `NotificationSchedules`/`NotificationRecipients` và spy SignalR/FCM/SMTP: Kiểm tra `Recipients.IsActive`, nội dung số ngày `day/days`, `EventKey` và số lượt gọi SMTP. 5) Gọi lại `RunOnceAsync` thêm lần nữa trong cùng kỳ/cửa sổ để xác nhận chống gửi trùng (idempotency = 0). |
| 7 | **Dữ liệu để kiểm thử** | Seed: User 10 (`SubscriptionEndUtc = utcNow + 24h 1s`); Clock: `utcNow = 2026-12-19T09:00:00Z`. |
| 8 | **Kết quả mong đợi** | Nội dung thông báo chứa `'expires in 2 days'`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: SubscriptionReminderWorker (ExecuteAsync/RunOnceAsync). Thiết kế test case chi tiết; chưa chạy thực tế. |

### 101. NOT-SCHEDULE-0101 — SubscriptionReminderWorker — Đúng biên 24 giờ (`+24h`): hiển thị danh từ số ít '1 day' (không có chữ s!) [NOT-SCHEDULE-0101]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 101 |
| 2 | **ID/Mã kiểm thử** | NOT-SCHEDULE-0101 |
| 3 | **Tên kiểm thử** | SubscriptionReminderWorker — Đúng biên 24 giờ (`+24h`): hiển thị danh từ số ít '1 day' (không có chữ s!) [NOT-SCHEDULE-0101] |
| 4 | **Mô tả kiểm thử** | Xác minh worker tự động nhắc gia hạn trước 3 ngày và thu hồi trạng thái VIP hết hạn (`SubscriptionReminderWorker`): Đúng biên 24 giờ (`+24h`): hiển thị danh từ số ít '1 day' (không có chữ s!). |
| 5 | **Môi trường kiểm thử** | Môi trường Worker QA cô lập với đồng hồ UTC cố định (`utcNow` truyền trực tiếp vào `RunOnceAsync`); NotificationDbContext riêng, spy SignalR/FCM/SMTP để đếm chính xác số thông báo phát ra theo từng kỳ `yyyyMMdd` / `yyyyMM` và cửa sổ nhắc hạn 3 ngày; không phụ thuộc đồng hồ hệ thống thực. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp lịch/người nhận: User 10 (`SubscriptionEndUtc = utcNow + 24h`). 2) Khởi tạo worker với `IServiceScopeFactory` test và gọi `RunOnceAsync` tại mốc UTC cố định: utcNow = 2026-12-19T09:00:00Z. 3) Ghi nhận giá trị số nguyên trả về (số thông báo phát thành công trong chu kỳ). 4) Truy vấn bảng `Notifications`, `NotificationSchedules`/`NotificationRecipients` và spy SignalR/FCM/SMTP: Kiểm tra `Recipients.IsActive`, nội dung số ngày `day/days`, `EventKey` và số lượt gọi SMTP. 5) Gọi lại `RunOnceAsync` thêm lần nữa trong cùng kỳ/cửa sổ để xác nhận chống gửi trùng (idempotency = 0). |
| 7 | **Dữ liệu để kiểm thử** | Seed: User 10 (`SubscriptionEndUtc = utcNow + 24h`); Clock: `utcNow = 2026-12-19T09:00:00Z`. |
| 8 | **Kết quả mong đợi** | `daysLeft == 1` -> `dayWord == 'day'` -> nội dung `'Your VIP membership expires in 1 day. Renew now...'`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: SubscriptionReminderWorker (ExecuteAsync/RunOnceAsync). Thiết kế test case chi tiết; chưa chạy thực tế. |

### 102. NOT-SCHEDULE-0102 — SubscriptionReminderWorker — Còn 2 giờ trước khi hết hạn (`+2h`): hiển thị '1 day' và giữ `IsActive = true` [NOT-SCHEDULE-0102]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 102 |
| 2 | **ID/Mã kiểm thử** | NOT-SCHEDULE-0102 |
| 3 | **Tên kiểm thử** | SubscriptionReminderWorker — Còn 2 giờ trước khi hết hạn (`+2h`): hiển thị '1 day' và giữ `IsActive = true` [NOT-SCHEDULE-0102] |
| 4 | **Mô tả kiểm thử** | Xác minh worker tự động nhắc gia hạn trước 3 ngày và thu hồi trạng thái VIP hết hạn (`SubscriptionReminderWorker`): Còn 2 giờ trước khi hết hạn (`+2h`): hiển thị '1 day' và giữ `IsActive = true`. |
| 5 | **Môi trường kiểm thử** | Môi trường Worker QA cô lập với đồng hồ UTC cố định (`utcNow` truyền trực tiếp vào `RunOnceAsync`); NotificationDbContext riêng, spy SignalR/FCM/SMTP để đếm chính xác số thông báo phát ra theo từng kỳ `yyyyMMdd` / `yyyyMM` và cửa sổ nhắc hạn 3 ngày; không phụ thuộc đồng hồ hệ thống thực. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp lịch/người nhận: User 10 (`SubscriptionEndUtc = utcNow + 2h`). 2) Khởi tạo worker với `IServiceScopeFactory` test và gọi `RunOnceAsync` tại mốc UTC cố định: utcNow = 2026-12-19T09:00:00Z. 3) Ghi nhận giá trị số nguyên trả về (số thông báo phát thành công trong chu kỳ). 4) Truy vấn bảng `Notifications`, `NotificationSchedules`/`NotificationRecipients` và spy SignalR/FCM/SMTP: Kiểm tra `Recipients.IsActive`, nội dung số ngày `day/days`, `EventKey` và số lượt gọi SMTP. 5) Gọi lại `RunOnceAsync` thêm lần nữa trong cùng kỳ/cửa sổ để xác nhận chống gửi trùng (idempotency = 0). |
| 7 | **Dữ liệu để kiểm thử** | Seed: User 10 (`SubscriptionEndUtc = utcNow + 2h`); Clock: `utcNow = 2026-12-19T09:00:00Z`. |
| 8 | **Kết quả mong đợi** | Hiển thị `'expires in 1 day'`, `member.IsActive` vẫn là `true`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: SubscriptionReminderWorker (ExecuteAsync/RunOnceAsync). Thiết kế test case chi tiết; chưa chạy thực tế. |

### 103. NOT-SCHEDULE-0103 — SubscriptionReminderWorker — Còn đúng 1 giây trước khi hết hạn (`+1s`): `Math.Max(1, Ceiling(...))` vẫn hiển thị '1 day' [NOT-SCHEDULE-0103]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 103 |
| 2 | **ID/Mã kiểm thử** | NOT-SCHEDULE-0103 |
| 3 | **Tên kiểm thử** | SubscriptionReminderWorker — Còn đúng 1 giây trước khi hết hạn (`+1s`): `Math.Max(1, Ceiling(...))` vẫn hiển thị '1 day' [NOT-SCHEDULE-0103] |
| 4 | **Mô tả kiểm thử** | Xác minh worker tự động nhắc gia hạn trước 3 ngày và thu hồi trạng thái VIP hết hạn (`SubscriptionReminderWorker`): Còn đúng 1 giây trước khi hết hạn (`+1s`): `Math.Max(1, Ceiling(...))` vẫn hiển thị '1 day'. |
| 5 | **Môi trường kiểm thử** | Môi trường Worker QA cô lập với đồng hồ UTC cố định (`utcNow` truyền trực tiếp vào `RunOnceAsync`); NotificationDbContext riêng, spy SignalR/FCM/SMTP để đếm chính xác số thông báo phát ra theo từng kỳ `yyyyMMdd` / `yyyyMM` và cửa sổ nhắc hạn 3 ngày; không phụ thuộc đồng hồ hệ thống thực. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp lịch/người nhận: User 10 (`SubscriptionEndUtc = utcNow + 1s`). 2) Khởi tạo worker với `IServiceScopeFactory` test và gọi `RunOnceAsync` tại mốc UTC cố định: utcNow = 2026-12-19T09:00:00Z. 3) Ghi nhận giá trị số nguyên trả về (số thông báo phát thành công trong chu kỳ). 4) Truy vấn bảng `Notifications`, `NotificationSchedules`/`NotificationRecipients` và spy SignalR/FCM/SMTP: Kiểm tra `Recipients.IsActive`, nội dung số ngày `day/days`, `EventKey` và số lượt gọi SMTP. 5) Gọi lại `RunOnceAsync` thêm lần nữa trong cùng kỳ/cửa sổ để xác nhận chống gửi trùng (idempotency = 0). |
| 7 | **Dữ liệu để kiểm thử** | Seed: User 10 (`SubscriptionEndUtc = utcNow + 1s`); Clock: `utcNow = 2026-12-19T09:00:00Z`. |
| 8 | **Kết quả mong đợi** | Hiển thị `'expires in 1 day'`, chưa đánh dấu hết hạn. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: SubscriptionReminderWorker (ExecuteAsync/RunOnceAsync). Thiết kế test case chi tiết; chưa chạy thực tế. |

### 104. NOT-SCHEDULE-0104 — SubscriptionReminderWorker — Chạm đúng biên giây hết hạn (`endUtc == utcNow`): chuyển sang nhánh EXPIRED, hạ `IsActive = false` và báo đã hết hạn [NOT-SCHEDULE-0104]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 104 |
| 2 | **ID/Mã kiểm thử** | NOT-SCHEDULE-0104 |
| 3 | **Tên kiểm thử** | SubscriptionReminderWorker — Chạm đúng biên giây hết hạn (`endUtc == utcNow`): chuyển sang nhánh EXPIRED, hạ `IsActive = false` và báo đã hết hạn [NOT-SCHEDULE-0104] |
| 4 | **Mô tả kiểm thử** | Xác minh worker tự động nhắc gia hạn trước 3 ngày và thu hồi trạng thái VIP hết hạn (`SubscriptionReminderWorker`): Chạm đúng biên giây hết hạn (`endUtc == utcNow`): chuyển sang nhánh EXPIRED, hạ `IsActive = false` và báo đã hết hạn. |
| 5 | **Môi trường kiểm thử** | Môi trường Worker QA cô lập với đồng hồ UTC cố định (`utcNow` truyền trực tiếp vào `RunOnceAsync`); NotificationDbContext riêng, spy SignalR/FCM/SMTP để đếm chính xác số thông báo phát ra theo từng kỳ `yyyyMMdd` / `yyyyMM` và cửa sổ nhắc hạn 3 ngày; không phụ thuộc đồng hồ hệ thống thực. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp lịch/người nhận: User 11 (`IsActive=true, Role='MEMBER', SubscriptionEndUtc = utcNow`). 2) Khởi tạo worker với `IServiceScopeFactory` test và gọi `RunOnceAsync` tại mốc UTC cố định: utcNow = 2026-12-19T09:00:00Z. 3) Ghi nhận giá trị số nguyên trả về (số thông báo phát thành công trong chu kỳ). 4) Truy vấn bảng `Notifications`, `NotificationSchedules`/`NotificationRecipients` và spy SignalR/FCM/SMTP: Kiểm tra `Recipients.IsActive`, nội dung số ngày `day/days`, `EventKey` và số lượt gọi SMTP. 5) Gọi lại `RunOnceAsync` thêm lần nữa trong cùng kỳ/cửa sổ để xác nhận chống gửi trùng (idempotency = 0). |
| 7 | **Dữ liệu để kiểm thử** | Seed: User 11 (`IsActive=true, Role='MEMBER', SubscriptionEndUtc = utcNow`); Clock: `utcNow = 2026-12-19T09:00:00Z`. |
| 8 | **Kết quả mong đợi** | Điều kiện `endUtc <= utcNow` khớp! Cập nhật `User11.IsActive = false, UpdatedAt = utcNow`, tạo thông báo `'Your VIP pass has expired'` với `EventKey='subscription.expired:11:' + endUtc.Ticks`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: SubscriptionReminderWorker (ExecuteAsync/RunOnceAsync). Thiết kế test case chi tiết; chưa chạy thực tế. |

### 105. NOT-SCHEDULE-0105 — SubscriptionReminderWorker — Đã quá hạn 1 giờ (`endUtc == utcNow - 1h`) mà cờ `IsActive` còn `true`: tự động hạ `IsActive = false` và gửi thông báo hết hạn [NOT-SCHEDULE-0105]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 105 |
| 2 | **ID/Mã kiểm thử** | NOT-SCHEDULE-0105 |
| 3 | **Tên kiểm thử** | SubscriptionReminderWorker — Đã quá hạn 1 giờ (`endUtc == utcNow - 1h`) mà cờ `IsActive` còn `true`: tự động hạ `IsActive = false` và gửi thông báo hết hạn [NOT-SCHEDULE-0105] |
| 4 | **Mô tả kiểm thử** | Xác minh worker tự động nhắc gia hạn trước 3 ngày và thu hồi trạng thái VIP hết hạn (`SubscriptionReminderWorker`): Đã quá hạn 1 giờ (`endUtc == utcNow - 1h`) mà cờ `IsActive` còn `true`: tự động hạ `IsActive = false` và gửi thông báo hết hạn. |
| 5 | **Môi trường kiểm thử** | Môi trường Worker QA cô lập với đồng hồ UTC cố định (`utcNow` truyền trực tiếp vào `RunOnceAsync`); NotificationDbContext riêng, spy SignalR/FCM/SMTP để đếm chính xác số thông báo phát ra theo từng kỳ `yyyyMMdd` / `yyyyMM` và cửa sổ nhắc hạn 3 ngày; không phụ thuộc đồng hồ hệ thống thực. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp lịch/người nhận: User 11 (`IsActive=true, Role='MEMBER', SubscriptionEndUtc = utcNow - 1h`). 2) Khởi tạo worker với `IServiceScopeFactory` test và gọi `RunOnceAsync` tại mốc UTC cố định: utcNow = 2026-12-19T09:00:00Z. 3) Ghi nhận giá trị số nguyên trả về (số thông báo phát thành công trong chu kỳ). 4) Truy vấn bảng `Notifications`, `NotificationSchedules`/`NotificationRecipients` và spy SignalR/FCM/SMTP: Kiểm tra `Recipients.IsActive`, nội dung số ngày `day/days`, `EventKey` và số lượt gọi SMTP. 5) Gọi lại `RunOnceAsync` thêm lần nữa trong cùng kỳ/cửa sổ để xác nhận chống gửi trùng (idempotency = 0). |
| 7 | **Dữ liệu để kiểm thử** | Seed: User 11 (`IsActive=true, Role='MEMBER', SubscriptionEndUtc = utcNow - 1h`); Clock: `utcNow = 2026-12-19T09:00:00Z`. |
| 8 | **Kết quả mong đợi** | `User11.IsActive` lưu DB thành `false`, phát 1 thông báo `'Your VIP pass has expired'`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: SubscriptionReminderWorker (ExecuteAsync/RunOnceAsync). Thiết kế test case chi tiết; chưa chạy thực tế. |

### 106. NOT-SCHEDULE-0106 — SubscriptionReminderWorker — Idempotency trong suốt cửa sổ 3 ngày: worker chạy mỗi giờ (còn 3 ngày -> còn 2 ngày -> còn 1 ngày) chỉ gửi nhắc hạn ĐÚNG 1 LẦN [NOT-SCHEDULE-0106]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 106 |
| 2 | **ID/Mã kiểm thử** | NOT-SCHEDULE-0106 |
| 3 | **Tên kiểm thử** | SubscriptionReminderWorker — Idempotency trong suốt cửa sổ 3 ngày: worker chạy mỗi giờ (còn 3 ngày -> còn 2 ngày -> còn 1 ngày) chỉ gửi nhắc hạn ĐÚNG 1 LẦN [NOT-SCHEDULE-0106] |
| 4 | **Mô tả kiểm thử** | Xác minh worker tự động nhắc gia hạn trước 3 ngày và thu hồi trạng thái VIP hết hạn (`SubscriptionReminderWorker`): Idempotency trong suốt cửa sổ 3 ngày: worker chạy mỗi giờ (còn 3 ngày -> còn 2 ngày -> còn 1 ngày) chỉ gửi nhắc hạn ĐÚNG 1 LẦN. |
| 5 | **Môi trường kiểm thử** | Môi trường Worker QA cô lập với đồng hồ UTC cố định (`utcNow` truyền trực tiếp vào `RunOnceAsync`); NotificationDbContext riêng, spy SignalR/FCM/SMTP để đếm chính xác số thông báo phát ra theo từng kỳ `yyyyMMdd` / `yyyyMM` và cửa sổ nhắc hạn 3 ngày; không phụ thuộc đồng hồ hệ thống thực. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp lịch/người nhận: User 10 có `endUtc = 2026-12-22T09:00:00Z`; chạy worker ngày 19, ngày 20 và ngày 21. 2) Khởi tạo worker với `IServiceScopeFactory` test và gọi `RunOnceAsync` tại mốc UTC cố định: 3 mốc `utcNow` cách nhau 24h. 3) Ghi nhận giá trị số nguyên trả về (số thông báo phát thành công trong chu kỳ). 4) Truy vấn bảng `Notifications`, `NotificationSchedules`/`NotificationRecipients` và spy SignalR/FCM/SMTP: Kiểm tra `Recipients.IsActive`, nội dung số ngày `day/days`, `EventKey` và số lượt gọi SMTP. 5) Gọi lại `RunOnceAsync` thêm lần nữa trong cùng kỳ/cửa sổ để xác nhận chống gửi trùng (idempotency = 0). |
| 7 | **Dữ liệu để kiểm thử** | Seed: User 10 có `endUtc = 2026-12-22T09:00:00Z`; chạy worker ngày 19, ngày 20 và ngày 21; Clock: `3 mốc `utcNow` cách nhau 24h`. |
| 8 | **Kết quả mong đợi** | Ngày 19 gửi 1 thông báo (`EventKey='subscription.expiring.3d:10:20261222'`); ngày 20 và 21 có cùng hậu tố `20261222` nên trả `0`, không spam người dùng mỗi ngày! |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: SubscriptionReminderWorker (ExecuteAsync/RunOnceAsync). Thiết kế test case chi tiết; chưa chạy thực tế. |

### 107. NOT-SCHEDULE-0107 — SubscriptionReminderWorker — Vòng đời chuyển tiếp trọn vẹn: đã nhận 1 thông báo sắp hết hạn (3d), khi quá hạn vẫn nhận tiếp 1 thông báo đã hết hạn (expired) [NOT-SCHEDULE-0107]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 107 |
| 2 | **ID/Mã kiểm thử** | NOT-SCHEDULE-0107 |
| 3 | **Tên kiểm thử** | SubscriptionReminderWorker — Vòng đời chuyển tiếp trọn vẹn: đã nhận 1 thông báo sắp hết hạn (3d), khi quá hạn vẫn nhận tiếp 1 thông báo đã hết hạn (expired) [NOT-SCHEDULE-0107] |
| 4 | **Mô tả kiểm thử** | Xác minh worker tự động nhắc gia hạn trước 3 ngày và thu hồi trạng thái VIP hết hạn (`SubscriptionReminderWorker`): Vòng đời chuyển tiếp trọn vẹn: đã nhận 1 thông báo sắp hết hạn (3d), khi quá hạn vẫn nhận tiếp 1 thông báo đã hết hạn (expired). |
| 5 | **Môi trường kiểm thử** | Môi trường Worker QA cô lập với đồng hồ UTC cố định (`utcNow` truyền trực tiếp vào `RunOnceAsync`); NotificationDbContext riêng, spy SignalR/FCM/SMTP để đếm chính xác số thông báo phát ra theo từng kỳ `yyyyMMdd` / `yyyyMM` và cửa sổ nhắc hạn 3 ngày; không phụ thuộc đồng hồ hệ thống thực. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp lịch/người nhận: User 10 (`endUtc = 2026-12-20T09:00:00Z`); chạy lúc `2026-12-19T09:00Z` rồi chạy lúc `2026-12-20T09:05Z`. 2) Khởi tạo worker với `IServiceScopeFactory` test và gọi `RunOnceAsync` tại mốc UTC cố định: Chạy ở 2 mốc trước và sau khi hết hạn. 3) Ghi nhận giá trị số nguyên trả về (số thông báo phát thành công trong chu kỳ). 4) Truy vấn bảng `Notifications`, `NotificationSchedules`/`NotificationRecipients` và spy SignalR/FCM/SMTP: Kiểm tra `Recipients.IsActive`, nội dung số ngày `day/days`, `EventKey` và số lượt gọi SMTP. 5) Gọi lại `RunOnceAsync` thêm lần nữa trong cùng kỳ/cửa sổ để xác nhận chống gửi trùng (idempotency = 0). |
| 7 | **Dữ liệu để kiểm thử** | Seed: User 10 (`endUtc = 2026-12-20T09:00:00Z`); chạy lúc `2026-12-19T09:00Z` rồi chạy lúc `2026-12-20T09:05Z`; Clock: `Chạy ở 2 mốc trước và sau khi hết hạn`. |
| 8 | **Kết quả mong đợi** | Mốc 1 tạo `'expiring soon'` (`subscription.expiring.3d:10:20261220`); Mốc 2 có khóa khác (`subscription.expired:10:{Ticks}`) nên tạo tiếp `'Your VIP pass has expired'` và hạ `IsActive=false`! |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: SubscriptionReminderWorker (ExecuteAsync/RunOnceAsync). Thiết kế test case chi tiết; chưa chạy thực tế. |

### 108. NOT-SCHEDULE-0108 — SubscriptionReminderWorker — Sau khi người dùng gia hạn sang tháng sau (ngày `endUtc` mới), đến kỳ 3 ngày của tháng sau worker vẫn nhắc hạn lại bình thường [NOT-SCHEDULE-0108]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 108 |
| 2 | **ID/Mã kiểm thử** | NOT-SCHEDULE-0108 |
| 3 | **Tên kiểm thử** | SubscriptionReminderWorker — Sau khi người dùng gia hạn sang tháng sau (ngày `endUtc` mới), đến kỳ 3 ngày của tháng sau worker vẫn nhắc hạn lại bình thường [NOT-SCHEDULE-0108] |
| 4 | **Mô tả kiểm thử** | Xác minh worker tự động nhắc gia hạn trước 3 ngày và thu hồi trạng thái VIP hết hạn (`SubscriptionReminderWorker`): Sau khi người dùng gia hạn sang tháng sau (ngày `endUtc` mới), đến kỳ 3 ngày của tháng sau worker vẫn nhắc hạn lại bình thường. |
| 5 | **Môi trường kiểm thử** | Môi trường Worker QA cô lập với đồng hồ UTC cố định (`utcNow` truyền trực tiếp vào `RunOnceAsync`); NotificationDbContext riêng, spy SignalR/FCM/SMTP để đếm chính xác số thông báo phát ra theo từng kỳ `yyyyMMdd` / `yyyyMM` và cửa sổ nhắc hạn 3 ngày; không phụ thuộc đồng hồ hệ thống thực. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp lịch/người nhận: User 10 từng nhận nhắc hạn kỳ `20261220`, sau đó gia hạn lên `2027-01-20T09:00Z`. 2) Khởi tạo worker với `IServiceScopeFactory` test và gọi `RunOnceAsync` tại mốc UTC cố định: Chạy worker lúc `2027-01-18T09:00Z`. 3) Ghi nhận giá trị số nguyên trả về (số thông báo phát thành công trong chu kỳ). 4) Truy vấn bảng `Notifications`, `NotificationSchedules`/`NotificationRecipients` và spy SignalR/FCM/SMTP: Kiểm tra `Recipients.IsActive`, nội dung số ngày `day/days`, `EventKey` và số lượt gọi SMTP. 5) Gọi lại `RunOnceAsync` thêm lần nữa trong cùng kỳ/cửa sổ để xác nhận chống gửi trùng (idempotency = 0). |
| 7 | **Dữ liệu để kiểm thử** | Seed: User 10 từng nhận nhắc hạn kỳ `20261220`, sau đó gia hạn lên `2027-01-20T09:00Z`; Clock: `Chạy worker lúc `2027-01-18T09:00Z``. |
| 8 | **Kết quả mong đợi** | Hậu tố ngày mới `20270120` chưa tồn tại nên phát 1 thông báo nhắc hạn cho chu kỳ mới. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: SubscriptionReminderWorker (ExecuteAsync/RunOnceAsync). Thiết kế test case chi tiết; chưa chạy thực tế. |

### 109. NOT-SCHEDULE-0109 — SubscriptionReminderWorker — Khử trùng chéo với RabbitMQ `SubscriptionExpiredEvent`: nếu sự kiện từ Billing đã tới trước, worker chỉ hạ `IsActive` mà không gửi thông báo thứ 2 [NOT-SCHEDULE-0109]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 109 |
| 2 | **ID/Mã kiểm thử** | NOT-SCHEDULE-0109 |
| 3 | **Tên kiểm thử** | SubscriptionReminderWorker — Khử trùng chéo với RabbitMQ `SubscriptionExpiredEvent`: nếu sự kiện từ Billing đã tới trước, worker chỉ hạ `IsActive` mà không gửi thông báo thứ 2 [NOT-SCHEDULE-0109] |
| 4 | **Mô tả kiểm thử** | Xác minh worker tự động nhắc gia hạn trước 3 ngày và thu hồi trạng thái VIP hết hạn (`SubscriptionReminderWorker`): Khử trùng chéo với RabbitMQ `SubscriptionExpiredEvent`: nếu sự kiện từ Billing đã tới trước, worker chỉ hạ `IsActive` mà không gửi thông báo thứ 2. |
| 5 | **Môi trường kiểm thử** | Môi trường Worker QA cô lập với đồng hồ UTC cố định (`utcNow` truyền trực tiếp vào `RunOnceAsync`); NotificationDbContext riêng, spy SignalR/FCM/SMTP để đếm chính xác số thông báo phát ra theo từng kỳ `yyyyMMdd` / `yyyyMM` và cửa sổ nhắc hạn 3 ngày; không phụ thuộc đồng hồ hệ thống thực. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp lịch/người nhận: DB đã có thông báo `EventKey='subscription.expired:11:' + endUtc.Ticks`, nhưng `Recipient.IsActive` vẫn `true`. 2) Khởi tạo worker với `IServiceScopeFactory` test và gọi `RunOnceAsync` tại mốc UTC cố định: Chạy `SubscriptionReminderWorker.RunOnceAsync`. 3) Ghi nhận giá trị số nguyên trả về (số thông báo phát thành công trong chu kỳ). 4) Truy vấn bảng `Notifications`, `NotificationSchedules`/`NotificationRecipients` và spy SignalR/FCM/SMTP: Kiểm tra `Recipients.IsActive`, nội dung số ngày `day/days`, `EventKey` và số lượt gọi SMTP. 5) Gọi lại `RunOnceAsync` thêm lần nữa trong cùng kỳ/cửa sổ để xác nhận chống gửi trùng (idempotency = 0). |
| 7 | **Dữ liệu để kiểm thử** | Seed: DB đã có thông báo `EventKey='subscription.expired:11:' + endUtc.Ticks`, nhưng `Recipient.IsActive` vẫn `true`; Clock: `Chạy `SubscriptionReminderWorker.RunOnceAsync``. |
| 8 | **Kết quả mong đợi** | `Recipient.IsActive` được cập nhật thành `false`, nhưng lọc `existingKeys` loại thông báo trùng nên `RunOnceAsync` trả `0`! |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: SubscriptionReminderWorker (ExecuteAsync/RunOnceAsync). Thiết kế test case chi tiết; chưa chạy thực tế. |

### 110. NOT-SCHEDULE-0110 — SubscriptionReminderWorker — Bỏ qua tài khoản có `IsActive = false` (đã xử lý hết hạn từ trước) [NOT-SCHEDULE-0110]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 110 |
| 2 | **ID/Mã kiểm thử** | NOT-SCHEDULE-0110 |
| 3 | **Tên kiểm thử** | SubscriptionReminderWorker — Bỏ qua tài khoản có `IsActive = false` (đã xử lý hết hạn từ trước) [NOT-SCHEDULE-0110] |
| 4 | **Mô tả kiểm thử** | Xác minh worker tự động nhắc gia hạn trước 3 ngày và thu hồi trạng thái VIP hết hạn (`SubscriptionReminderWorker`): Bỏ qua tài khoản có `IsActive = false` (đã xử lý hết hạn từ trước). |
| 5 | **Môi trường kiểm thử** | Môi trường Worker QA cô lập với đồng hồ UTC cố định (`utcNow` truyền trực tiếp vào `RunOnceAsync`); NotificationDbContext riêng, spy SignalR/FCM/SMTP để đếm chính xác số thông báo phát ra theo từng kỳ `yyyyMMdd` / `yyyyMM` và cửa sổ nhắc hạn 3 ngày; không phụ thuộc đồng hồ hệ thống thực. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp lịch/người nhận: User 11 (`IsActive=false, Role='MEMBER', SubscriptionEndUtc = utcNow - 2d`). 2) Khởi tạo worker với `IServiceScopeFactory` test và gọi `RunOnceAsync` tại mốc UTC cố định: Gọi `RunOnceAsync`. 3) Ghi nhận giá trị số nguyên trả về (số thông báo phát thành công trong chu kỳ). 4) Truy vấn bảng `Notifications`, `NotificationSchedules`/`NotificationRecipients` và spy SignalR/FCM/SMTP: Kiểm tra `Recipients.IsActive`, nội dung số ngày `day/days`, `EventKey` và số lượt gọi SMTP. 5) Gọi lại `RunOnceAsync` thêm lần nữa trong cùng kỳ/cửa sổ để xác nhận chống gửi trùng (idempotency = 0). |
| 7 | **Dữ liệu để kiểm thử** | Seed: User 11 (`IsActive=false, Role='MEMBER', SubscriptionEndUtc = utcNow - 2d`); Clock: `Gọi `RunOnceAsync``. |
| 8 | **Kết quả mong đợi** | Truy vấn lọc `recipient.IsActive` bỏ qua ngay từ SQL -> trả `0`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: SubscriptionReminderWorker (ExecuteAsync/RunOnceAsync). Thiết kế test case chi tiết; chưa chạy thực tế. |

### 111. NOT-SCHEDULE-0111 — SubscriptionReminderWorker — Bỏ qua tài khoản có `Role != 'MEMBER'` (`ADMIN`, `CHEF`, `FREE`) dù có dữ liệu ngày [NOT-SCHEDULE-0111]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 111 |
| 2 | **ID/Mã kiểm thử** | NOT-SCHEDULE-0111 |
| 3 | **Tên kiểm thử** | SubscriptionReminderWorker — Bỏ qua tài khoản có `Role != 'MEMBER'` (`ADMIN`, `CHEF`, `FREE`) dù có dữ liệu ngày [NOT-SCHEDULE-0111] |
| 4 | **Mô tả kiểm thử** | Xác minh worker tự động nhắc gia hạn trước 3 ngày và thu hồi trạng thái VIP hết hạn (`SubscriptionReminderWorker`): Bỏ qua tài khoản có `Role != 'MEMBER'` (`ADMIN`, `CHEF`, `FREE`) dù có dữ liệu ngày. |
| 5 | **Môi trường kiểm thử** | Môi trường Worker QA cô lập với đồng hồ UTC cố định (`utcNow` truyền trực tiếp vào `RunOnceAsync`); NotificationDbContext riêng, spy SignalR/FCM/SMTP để đếm chính xác số thông báo phát ra theo từng kỳ `yyyyMMdd` / `yyyyMM` và cửa sổ nhắc hạn 3 ngày; không phụ thuộc đồng hồ hệ thống thực. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp lịch/người nhận: Seed 1 ADMIN, 1 CHEF, 1 FREE đều có `IsActive=true`. 2) Khởi tạo worker với `IServiceScopeFactory` test và gọi `RunOnceAsync` tại mốc UTC cố định: Gọi `RunOnceAsync`. 3) Ghi nhận giá trị số nguyên trả về (số thông báo phát thành công trong chu kỳ). 4) Truy vấn bảng `Notifications`, `NotificationSchedules`/`NotificationRecipients` và spy SignalR/FCM/SMTP: Kiểm tra `Recipients.IsActive`, nội dung số ngày `day/days`, `EventKey` và số lượt gọi SMTP. 5) Gọi lại `RunOnceAsync` thêm lần nữa trong cùng kỳ/cửa sổ để xác nhận chống gửi trùng (idempotency = 0). |
| 7 | **Dữ liệu để kiểm thử** | Seed: Seed 1 ADMIN, 1 CHEF, 1 FREE đều có `IsActive=true`; Clock: `Gọi `RunOnceAsync``. |
| 8 | **Kết quả mong đợi** | `RunOnceAsync` trả `0`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: SubscriptionReminderWorker (ExecuteAsync/RunOnceAsync). Thiết kế test case chi tiết; chưa chạy thực tế. |

### 112. NOT-SCHEDULE-0112 — SubscriptionReminderWorker — Bỏ qua tài khoản `MEMBER` có `SubscriptionEndUtc == null` [NOT-SCHEDULE-0112]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 112 |
| 2 | **ID/Mã kiểm thử** | NOT-SCHEDULE-0112 |
| 3 | **Tên kiểm thử** | SubscriptionReminderWorker — Bỏ qua tài khoản `MEMBER` có `SubscriptionEndUtc == null` [NOT-SCHEDULE-0112] |
| 4 | **Mô tả kiểm thử** | Xác minh worker tự động nhắc gia hạn trước 3 ngày và thu hồi trạng thái VIP hết hạn (`SubscriptionReminderWorker`): Bỏ qua tài khoản `MEMBER` có `SubscriptionEndUtc == null`. |
| 5 | **Môi trường kiểm thử** | Môi trường Worker QA cô lập với đồng hồ UTC cố định (`utcNow` truyền trực tiếp vào `RunOnceAsync`); NotificationDbContext riêng, spy SignalR/FCM/SMTP để đếm chính xác số thông báo phát ra theo từng kỳ `yyyyMMdd` / `yyyyMM` và cửa sổ nhắc hạn 3 ngày; không phụ thuộc đồng hồ hệ thống thực. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp lịch/người nhận: User 15 (`IsActive=true, Role='MEMBER', SubscriptionEndUtc=null`). 2) Khởi tạo worker với `IServiceScopeFactory` test và gọi `RunOnceAsync` tại mốc UTC cố định: Gọi `RunOnceAsync`. 3) Ghi nhận giá trị số nguyên trả về (số thông báo phát thành công trong chu kỳ). 4) Truy vấn bảng `Notifications`, `NotificationSchedules`/`NotificationRecipients` và spy SignalR/FCM/SMTP: Kiểm tra `Recipients.IsActive`, nội dung số ngày `day/days`, `EventKey` và số lượt gọi SMTP. 5) Gọi lại `RunOnceAsync` thêm lần nữa trong cùng kỳ/cửa sổ để xác nhận chống gửi trùng (idempotency = 0). |
| 7 | **Dữ liệu để kiểm thử** | Seed: User 15 (`IsActive=true, Role='MEMBER', SubscriptionEndUtc=null`); Clock: `Gọi `RunOnceAsync``. |
| 8 | **Kết quả mong đợi** | `RunOnceAsync` trả `0`, không văng NullReferenceException. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: SubscriptionReminderWorker (ExecuteAsync/RunOnceAsync). Thiết kế test case chi tiết; chưa chạy thực tế. |

### 113. NOT-SCHEDULE-0113 — SubscriptionReminderWorker — Gửi Email nhắc hạn/hết hạn qua `IEmailDispatcher.SendGenericNotificationAsync` khi SMTP đã cấu hình [NOT-SCHEDULE-0113]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 113 |
| 2 | **ID/Mã kiểm thử** | NOT-SCHEDULE-0113 |
| 3 | **Tên kiểm thử** | SubscriptionReminderWorker — Gửi Email nhắc hạn/hết hạn qua `IEmailDispatcher.SendGenericNotificationAsync` khi SMTP đã cấu hình [NOT-SCHEDULE-0113] |
| 4 | **Mô tả kiểm thử** | Xác minh worker tự động nhắc gia hạn trước 3 ngày và thu hồi trạng thái VIP hết hạn (`SubscriptionReminderWorker`): Gửi Email nhắc hạn/hết hạn qua `IEmailDispatcher.SendGenericNotificationAsync` khi SMTP đã cấu hình. |
| 5 | **Môi trường kiểm thử** | Môi trường Worker QA cô lập với đồng hồ UTC cố định (`utcNow` truyền trực tiếp vào `RunOnceAsync`); NotificationDbContext riêng, spy SignalR/FCM/SMTP để đếm chính xác số thông báo phát ra theo từng kỳ `yyyyMMdd` / `yyyyMM` và cửa sổ nhắc hạn 3 ngày; không phụ thuộc đồng hồ hệ thống thực. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp lịch/người nhận: SMTP bật (`IsConfigured=true`); User 10 sắp hết hạn (`soon@test`), User 11 vừa hết hạn (`past@test`). 2) Khởi tạo worker với `IServiceScopeFactory` test và gọi `RunOnceAsync` tại mốc UTC cố định: Gọi `RunOnceAsync`. 3) Ghi nhận giá trị số nguyên trả về (số thông báo phát thành công trong chu kỳ). 4) Truy vấn bảng `Notifications`, `NotificationSchedules`/`NotificationRecipients` và spy SignalR/FCM/SMTP: Kiểm tra `Recipients.IsActive`, nội dung số ngày `day/days`, `EventKey` và số lượt gọi SMTP. 5) Gọi lại `RunOnceAsync` thêm lần nữa trong cùng kỳ/cửa sổ để xác nhận chống gửi trùng (idempotency = 0). |
| 7 | **Dữ liệu để kiểm thử** | Seed: SMTP bật (`IsConfigured=true`); User 10 sắp hết hạn (`soon@test`), User 11 vừa hết hạn (`past@test`); Clock: `Gọi `RunOnceAsync``. |
| 8 | **Kết quả mong đợi** | Phát 2 in-app + SignalR + FCM và gọi `SendGenericNotificationAsync` đúng 2 lần tới `'soon@test'` và `'past@test'` với `TargetUrl='/profile'`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: SubscriptionReminderWorker (ExecuteAsync/RunOnceAsync). Thiết kế test case chi tiết; chưa chạy thực tế. |

### 114. NOT-SCHEDULE-0114 — SubscriptionReminderWorker — Khi `IEmailDispatcher` chưa cấu hình hoặc chưa đăng ký DI (`null`) -> vẫn gửi In-App, SignalR và FCM bình thường [NOT-SCHEDULE-0114]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 114 |
| 2 | **ID/Mã kiểm thử** | NOT-SCHEDULE-0114 |
| 3 | **Tên kiểm thử** | SubscriptionReminderWorker — Khi `IEmailDispatcher` chưa cấu hình hoặc chưa đăng ký DI (`null`) -> vẫn gửi In-App, SignalR và FCM bình thường [NOT-SCHEDULE-0114] |
| 4 | **Mô tả kiểm thử** | Xác minh worker tự động nhắc gia hạn trước 3 ngày và thu hồi trạng thái VIP hết hạn (`SubscriptionReminderWorker`): Khi `IEmailDispatcher` chưa cấu hình hoặc chưa đăng ký DI (`null`) -> vẫn gửi In-App, SignalR và FCM bình thường. |
| 5 | **Môi trường kiểm thử** | Môi trường Worker QA cô lập với đồng hồ UTC cố định (`utcNow` truyền trực tiếp vào `RunOnceAsync`); NotificationDbContext riêng, spy SignalR/FCM/SMTP để đếm chính xác số thông báo phát ra theo từng kỳ `yyyyMMdd` / `yyyyMM` và cửa sổ nhắc hạn 3 ngày; không phụ thuộc đồng hồ hệ thống thực. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp lịch/người nhận: `IEmailDispatcher` không đăng ký trong DI; 1 user sắp hết hạn. 2) Khởi tạo worker với `IServiceScopeFactory` test và gọi `RunOnceAsync` tại mốc UTC cố định: Gọi `RunOnceAsync`. 3) Ghi nhận giá trị số nguyên trả về (số thông báo phát thành công trong chu kỳ). 4) Truy vấn bảng `Notifications`, `NotificationSchedules`/`NotificationRecipients` và spy SignalR/FCM/SMTP: Kiểm tra `Recipients.IsActive`, nội dung số ngày `day/days`, `EventKey` và số lượt gọi SMTP. 5) Gọi lại `RunOnceAsync` thêm lần nữa trong cùng kỳ/cửa sổ để xác nhận chống gửi trùng (idempotency = 0). |
| 7 | **Dữ liệu để kiểm thử** | Seed: `IEmailDispatcher` không đăng ký trong DI; 1 user sắp hết hạn; Clock: `Gọi `RunOnceAsync``. |
| 8 | **Kết quả mong đợi** | `GetService<IEmailDispatcher>()` trả `null` an toàn; `RunOnceAsync` trả `1`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: SubscriptionReminderWorker (ExecuteAsync/RunOnceAsync). Thiết kế test case chi tiết; chưa chạy thực tế. |

### 115. NOT-SCHEDULE-0115 — SubscriptionReminderWorker — Người nhận có `Email` rỗng/khoảng trắng khi SMTP bật -> bỏ qua gửi mail cho user đó không lỗi [NOT-SCHEDULE-0115]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 115 |
| 2 | **ID/Mã kiểm thử** | NOT-SCHEDULE-0115 |
| 3 | **Tên kiểm thử** | SubscriptionReminderWorker — Người nhận có `Email` rỗng/khoảng trắng khi SMTP bật -> bỏ qua gửi mail cho user đó không lỗi [NOT-SCHEDULE-0115] |
| 4 | **Mô tả kiểm thử** | Xác minh worker tự động nhắc gia hạn trước 3 ngày và thu hồi trạng thái VIP hết hạn (`SubscriptionReminderWorker`): Người nhận có `Email` rỗng/khoảng trắng khi SMTP bật -> bỏ qua gửi mail cho user đó không lỗi. |
| 5 | **Môi trường kiểm thử** | Môi trường Worker QA cô lập với đồng hồ UTC cố định (`utcNow` truyền trực tiếp vào `RunOnceAsync`); NotificationDbContext riêng, spy SignalR/FCM/SMTP để đếm chính xác số thông báo phát ra theo từng kỳ `yyyyMMdd` / `yyyyMM` và cửa sổ nhắc hạn 3 ngày; không phụ thuộc đồng hồ hệ thống thực. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp lịch/người nhận: SMTP bật; User 10 có `Email='   '` sắp hết hạn. 2) Khởi tạo worker với `IServiceScopeFactory` test và gọi `RunOnceAsync` tại mốc UTC cố định: Gọi `RunOnceAsync`. 3) Ghi nhận giá trị số nguyên trả về (số thông báo phát thành công trong chu kỳ). 4) Truy vấn bảng `Notifications`, `NotificationSchedules`/`NotificationRecipients` và spy SignalR/FCM/SMTP: Kiểm tra `Recipients.IsActive`, nội dung số ngày `day/days`, `EventKey` và số lượt gọi SMTP. 5) Gọi lại `RunOnceAsync` thêm lần nữa trong cùng kỳ/cửa sổ để xác nhận chống gửi trùng (idempotency = 0). |
| 7 | **Dữ liệu để kiểm thử** | Seed: SMTP bật; User 10 có `Email='   '` sắp hết hạn; Clock: `Gọi `RunOnceAsync``. |
| 8 | **Kết quả mong đợi** | Tạo 1 thông báo in-app, 0 cuộc gọi SMTP. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: SubscriptionReminderWorker (ExecuteAsync/RunOnceAsync). Thiết kế test case chi tiết; chưa chạy thực tế. |

### 116. NOT-SCHEDULE-0116 — SubscriptionReminderWorker — Xử lý hỗn hợp nhiều nhóm người dùng trong cùng 1 lần quét (sắp hết hạn + đã hết hạn + còn hạn xa + đã inactive) [NOT-SCHEDULE-0116]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 116 |
| 2 | **ID/Mã kiểm thử** | NOT-SCHEDULE-0116 |
| 3 | **Tên kiểm thử** | SubscriptionReminderWorker — Xử lý hỗn hợp nhiều nhóm người dùng trong cùng 1 lần quét (sắp hết hạn + đã hết hạn + còn hạn xa + đã inactive) [NOT-SCHEDULE-0116] |
| 4 | **Mô tả kiểm thử** | Xác minh worker tự động nhắc gia hạn trước 3 ngày và thu hồi trạng thái VIP hết hạn (`SubscriptionReminderWorker`): Xử lý hỗn hợp nhiều nhóm người dùng trong cùng 1 lần quét (sắp hết hạn + đã hết hạn + còn hạn xa + đã inactive). |
| 5 | **Môi trường kiểm thử** | Môi trường Worker QA cô lập với đồng hồ UTC cố định (`utcNow` truyền trực tiếp vào `RunOnceAsync`); NotificationDbContext riêng, spy SignalR/FCM/SMTP để đếm chính xác số thông báo phát ra theo từng kỳ `yyyyMMdd` / `yyyyMM` và cửa sổ nhắc hạn 3 ngày; không phụ thuộc đồng hồ hệ thống thực. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp lịch/người nhận: User 10 (+2d), User 11 (-1h), User 12 (+30d), User 13 (IsActive=false). 2) Khởi tạo worker với `IServiceScopeFactory` test và gọi `RunOnceAsync` tại mốc UTC cố định: Gọi `RunOnceAsync`. 3) Ghi nhận giá trị số nguyên trả về (số thông báo phát thành công trong chu kỳ). 4) Truy vấn bảng `Notifications`, `NotificationSchedules`/`NotificationRecipients` và spy SignalR/FCM/SMTP: Kiểm tra `Recipients.IsActive`, nội dung số ngày `day/days`, `EventKey` và số lượt gọi SMTP. 5) Gọi lại `RunOnceAsync` thêm lần nữa trong cùng kỳ/cửa sổ để xác nhận chống gửi trùng (idempotency = 0). |
| 7 | **Dữ liệu để kiểm thử** | Seed: User 10 (+2d), User 11 (-1h), User 12 (+30d), User 13 (IsActive=false); Clock: `Gọi `RunOnceAsync``. |
| 8 | **Kết quả mong đợi** | Trả đúng `2` (User 10 nhận nhắc hạn, User 11 nhận hết hạn & `IsActive=false`; User 12 và 13 không đổi). |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: SubscriptionReminderWorker (ExecuteAsync/RunOnceAsync). Thiết kế test case chi tiết; chưa chạy thực tế. |

### 117. NOT-SCHEDULE-0117 — SubscriptionReminderWorker — Chia lô `Chunk(500)` chính xác khi có 540 hội viên cùng hết hạn/sắp hết hạn vào ngày đầu tháng [NOT-SCHEDULE-0117]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 117 |
| 2 | **ID/Mã kiểm thử** | NOT-SCHEDULE-0117 |
| 3 | **Tên kiểm thử** | SubscriptionReminderWorker — Chia lô `Chunk(500)` chính xác khi có 540 hội viên cùng hết hạn/sắp hết hạn vào ngày đầu tháng [NOT-SCHEDULE-0117] |
| 4 | **Mô tả kiểm thử** | Xác minh worker tự động nhắc gia hạn trước 3 ngày và thu hồi trạng thái VIP hết hạn (`SubscriptionReminderWorker`): Chia lô `Chunk(500)` chính xác khi có 540 hội viên cùng hết hạn/sắp hết hạn vào ngày đầu tháng. |
| 5 | **Môi trường kiểm thử** | Môi trường Worker QA cô lập với đồng hồ UTC cố định (`utcNow` truyền trực tiếp vào `RunOnceAsync`); NotificationDbContext riêng, spy SignalR/FCM/SMTP để đếm chính xác số thông báo phát ra theo từng kỳ `yyyyMMdd` / `yyyyMM` và cửa sổ nhắc hạn 3 ngày; không phụ thuộc đồng hồ hệ thống thực. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp lịch/người nhận: Seed 540 active members có `SubscriptionEndUtc = utcNow + 1d`. 2) Khởi tạo worker với `IServiceScopeFactory` test và gọi `RunOnceAsync` tại mốc UTC cố định: Gọi `RunOnceAsync`. 3) Ghi nhận giá trị số nguyên trả về (số thông báo phát thành công trong chu kỳ). 4) Truy vấn bảng `Notifications`, `NotificationSchedules`/`NotificationRecipients` và spy SignalR/FCM/SMTP: Kiểm tra `Recipients.IsActive`, nội dung số ngày `day/days`, `EventKey` và số lượt gọi SMTP. 5) Gọi lại `RunOnceAsync` thêm lần nữa trong cùng kỳ/cửa sổ để xác nhận chống gửi trùng (idempotency = 0). |
| 7 | **Dữ liệu để kiểm thử** | Seed: Seed 540 active members có `SubscriptionEndUtc = utcNow + 1d`; Clock: `Gọi `RunOnceAsync``. |
| 8 | **Kết quả mong đợi** | Trả `540`; toàn bộ 540 thông báo được lưu qua 2 lô kiểm tra khóa không lỗi SQL. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: SubscriptionReminderWorker (ExecuteAsync/RunOnceAsync). Thiết kế test case chi tiết; chưa chạy thực tế. |

### 118. NOT-SCHEDULE-0118 — SubscriptionReminderWorker — Không gọi `SaveChangesAsync` cập nhật `Recipients` khi chỉ có người sắp hết hạn (`expiredAny == false`) [NOT-SCHEDULE-0118]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 118 |
| 2 | **ID/Mã kiểm thử** | NOT-SCHEDULE-0118 |
| 3 | **Tên kiểm thử** | SubscriptionReminderWorker — Không gọi `SaveChangesAsync` cập nhật `Recipients` khi chỉ có người sắp hết hạn (`expiredAny == false`) [NOT-SCHEDULE-0118] |
| 4 | **Mô tả kiểm thử** | Xác minh worker tự động nhắc gia hạn trước 3 ngày và thu hồi trạng thái VIP hết hạn (`SubscriptionReminderWorker`): Không gọi `SaveChangesAsync` cập nhật `Recipients` khi chỉ có người sắp hết hạn (`expiredAny == false`). |
| 5 | **Môi trường kiểm thử** | Môi trường Worker QA cô lập với đồng hồ UTC cố định (`utcNow` truyền trực tiếp vào `RunOnceAsync`); NotificationDbContext riêng, spy SignalR/FCM/SMTP để đếm chính xác số thông báo phát ra theo từng kỳ `yyyyMMdd` / `yyyyMM` và cửa sổ nhắc hạn 3 ngày; không phụ thuộc đồng hồ hệ thống thực. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp lịch/người nhận: Chỉ có User 10 (`+2d`), không có ai `<= utcNow`. 2) Khởi tạo worker với `IServiceScopeFactory` test và gọi `RunOnceAsync` tại mốc UTC cố định: Gọi `RunOnceAsync`. 3) Ghi nhận giá trị số nguyên trả về (số thông báo phát thành công trong chu kỳ). 4) Truy vấn bảng `Notifications`, `NotificationSchedules`/`NotificationRecipients` và spy SignalR/FCM/SMTP: Kiểm tra `Recipients.IsActive`, nội dung số ngày `day/days`, `EventKey` và số lượt gọi SMTP. 5) Gọi lại `RunOnceAsync` thêm lần nữa trong cùng kỳ/cửa sổ để xác nhận chống gửi trùng (idempotency = 0). |
| 7 | **Dữ liệu để kiểm thử** | Seed: Chỉ có User 10 (`+2d`), không có ai `<= utcNow`; Clock: `Gọi `RunOnceAsync``. |
| 8 | **Kết quả mong đợi** | Chỉ lưu bảng `Notifications`; dòng `User 10` trong `Recipients` không bị ghi sửa `UpdatedAt`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: SubscriptionReminderWorker (ExecuteAsync/RunOnceAsync). Thiết kế test case chi tiết; chưa chạy thực tế. |

### 119. NOT-SCHEDULE-0119 — SubscriptionReminderWorker — Cấu hình `Notifications:ReminderIntervalMinutes` tùy chỉnh (>0) và fallback về 1 giờ khi <= 0 hoặc bỏ trống [NOT-SCHEDULE-0119]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 119 |
| 2 | **ID/Mã kiểm thử** | NOT-SCHEDULE-0119 |
| 3 | **Tên kiểm thử** | SubscriptionReminderWorker — Cấu hình `Notifications:ReminderIntervalMinutes` tùy chỉnh (>0) và fallback về 1 giờ khi <= 0 hoặc bỏ trống [NOT-SCHEDULE-0119] |
| 4 | **Mô tả kiểm thử** | Xác minh worker tự động nhắc gia hạn trước 3 ngày và thu hồi trạng thái VIP hết hạn (`SubscriptionReminderWorker`): Cấu hình `Notifications:ReminderIntervalMinutes` tùy chỉnh (>0) và fallback về 1 giờ khi <= 0 hoặc bỏ trống. |
| 5 | **Môi trường kiểm thử** | Môi trường Worker QA cô lập với đồng hồ UTC cố định (`utcNow` truyền trực tiếp vào `RunOnceAsync`); NotificationDbContext riêng, spy SignalR/FCM/SMTP để đếm chính xác số thông báo phát ra theo từng kỳ `yyyyMMdd` / `yyyyMM` và cửa sổ nhắc hạn 3 ngày; không phụ thuộc đồng hồ hệ thống thực. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp lịch/người nhận: Thử `ReminderIntervalMinutes=15`, `0`, `-5`, `null`. 2) Khởi tạo worker với `IServiceScopeFactory` test và gọi `RunOnceAsync` tại mốc UTC cố định: Khởi tạo `SubscriptionReminderWorker`. 3) Ghi nhận giá trị số nguyên trả về (số thông báo phát thành công trong chu kỳ). 4) Truy vấn bảng `Notifications`, `NotificationSchedules`/`NotificationRecipients` và spy SignalR/FCM/SMTP: Kiểm tra `Recipients.IsActive`, nội dung số ngày `day/days`, `EventKey` và số lượt gọi SMTP. 5) Gọi lại `RunOnceAsync` thêm lần nữa trong cùng kỳ/cửa sổ để xác nhận chống gửi trùng (idempotency = 0). |
| 7 | **Dữ liệu để kiểm thử** | Seed: Thử `ReminderIntervalMinutes=15`, `0`, `-5`, `null`; Clock: `Khởi tạo `SubscriptionReminderWorker``. |
| 8 | **Kết quả mong đợi** | Giá trị `15` dùng 15 phút; các giá trị không dương/null dùng `DefaultInterval = 1 giờ`. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: SubscriptionReminderWorker (ExecuteAsync/RunOnceAsync). Thiết kế test case chi tiết; chưa chạy thực tế. |

### 120. NOT-SCHEDULE-0120 — SubscriptionReminderWorker — Ngoại lệ bất ngờ trong `ExecuteAsync` được catch và log error mà không dừng tiến trình chạy nền [NOT-SCHEDULE-0120]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 120 |
| 2 | **ID/Mã kiểm thử** | NOT-SCHEDULE-0120 |
| 3 | **Tên kiểm thử** | SubscriptionReminderWorker — Ngoại lệ bất ngờ trong `ExecuteAsync` được catch và log error mà không dừng tiến trình chạy nền [NOT-SCHEDULE-0120] |
| 4 | **Mô tả kiểm thử** | Xác minh worker tự động nhắc gia hạn trước 3 ngày và thu hồi trạng thái VIP hết hạn (`SubscriptionReminderWorker`): Ngoại lệ bất ngờ trong `ExecuteAsync` được catch và log error mà không dừng tiến trình chạy nền. |
| 5 | **Môi trường kiểm thử** | Môi trường Worker QA cô lập với đồng hồ UTC cố định (`utcNow` truyền trực tiếp vào `RunOnceAsync`); NotificationDbContext riêng, spy SignalR/FCM/SMTP để đếm chính xác số thông báo phát ra theo từng kỳ `yyyyMMdd` / `yyyyMM` và cửa sổ nhắc hạn 3 ngày; không phụ thuộc đồng hồ hệ thống thực. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp lịch/người nhận: Giả lập lỗi DB tạm thời trong 1 vòng lặp. 2) Khởi tạo worker với `IServiceScopeFactory` test và gọi `RunOnceAsync` tại mốc UTC cố định: Chạy `ExecuteAsync`. 3) Ghi nhận giá trị số nguyên trả về (số thông báo phát thành công trong chu kỳ). 4) Truy vấn bảng `Notifications`, `NotificationSchedules`/`NotificationRecipients` và spy SignalR/FCM/SMTP: Kiểm tra `Recipients.IsActive`, nội dung số ngày `day/days`, `EventKey` và số lượt gọi SMTP. 5) Gọi lại `RunOnceAsync` thêm lần nữa trong cùng kỳ/cửa sổ để xác nhận chống gửi trùng (idempotency = 0). |
| 7 | **Dữ liệu để kiểm thử** | Seed: Giả lập lỗi DB tạm thời trong 1 vòng lặp; Clock: `Chạy `ExecuteAsync``. |
| 8 | **Kết quả mong đợi** | Worker ghi log lỗi và tiếp tục ngủ chờ chu kỳ kế tiếp. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: SubscriptionReminderWorker (ExecuteAsync/RunOnceAsync). Thiết kế test case chi tiết; chưa chạy thực tế. |

### 121. NOT-SCHEDULE-0121 — SubscriptionReminderWorker — Ma trận mốc thời gian (quá hạn 30 ngày chưa đồng bộ cờ IsActive, delta=-2592000s, SMTP=tắt) [NOT-SCHEDULE-0121]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 121 |
| 2 | **ID/Mã kiểm thử** | NOT-SCHEDULE-0121 |
| 3 | **Tên kiểm thử** | SubscriptionReminderWorker — Ma trận mốc thời gian (quá hạn 30 ngày chưa đồng bộ cờ IsActive, delta=-2592000s, SMTP=tắt) [NOT-SCHEDULE-0121] |
| 4 | **Mô tả kiểm thử** | Xác minh worker tự động nhắc gia hạn trước 3 ngày và thu hồi trạng thái VIP hết hạn (`SubscriptionReminderWorker`): Ma trận mốc thời gian (quá hạn 30 ngày chưa đồng bộ cờ IsActive, delta=-2592000s, SMTP=tắt). |
| 5 | **Môi trường kiểm thử** | Môi trường Worker QA cô lập với đồng hồ UTC cố định (`utcNow` truyền trực tiếp vào `RunOnceAsync`); NotificationDbContext riêng, spy SignalR/FCM/SMTP để đếm chính xác số thông báo phát ra theo từng kỳ `yyyyMMdd` / `yyyyMM` và cửa sổ nhắc hạn 3 ngày; không phụ thuộc đồng hồ hệ thống thực. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp lịch/người nhận: Seed User 2001 (`IsActive=true, Role='MEMBER', SubscriptionEndUtc = utcNow + (-2592000s)`), SMTP=tắt. 2) Khởi tạo worker với `IServiceScopeFactory` test và gọi `RunOnceAsync` tại mốc UTC cố định: utcNow = 2026-12-19T10:00:00Z. 3) Ghi nhận giá trị số nguyên trả về (số thông báo phát thành công trong chu kỳ). 4) Truy vấn bảng `Notifications`, `NotificationSchedules`/`NotificationRecipients` và spy SignalR/FCM/SMTP: Kiểm tra `Recipients.IsActive`, nội dung số ngày `day/days`, `EventKey` và số lượt gọi SMTP. 5) Gọi lại `RunOnceAsync` thêm lần nữa trong cùng kỳ/cửa sổ để xác nhận chống gửi trùng (idempotency = 0). |
| 7 | **Dữ liệu để kiểm thử** | Seed: Seed User 2001 (`IsActive=true, Role='MEMBER', SubscriptionEndUtc = utcNow + (-2592000s)`), SMTP=tắt; Clock: `utcNow = 2026-12-19T10:00:00Z`. |
| 8 | **Kết quả mong đợi** | `RunOnceAsync` trả `1`; `IsActive` hạ xuống `false`, tạo thông báo `'Your VIP pass has expired'`, SMTP gửi `0` mail. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: SubscriptionReminderWorker (ExecuteAsync/RunOnceAsync). Thiết kế test case chi tiết; chưa chạy thực tế. |

### 122. NOT-SCHEDULE-0122 — SubscriptionReminderWorker — Ma trận mốc thời gian (quá hạn 30 ngày chưa đồng bộ cờ IsActive, delta=-2592000s, SMTP=bật) [NOT-SCHEDULE-0122]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 122 |
| 2 | **ID/Mã kiểm thử** | NOT-SCHEDULE-0122 |
| 3 | **Tên kiểm thử** | SubscriptionReminderWorker — Ma trận mốc thời gian (quá hạn 30 ngày chưa đồng bộ cờ IsActive, delta=-2592000s, SMTP=bật) [NOT-SCHEDULE-0122] |
| 4 | **Mô tả kiểm thử** | Xác minh worker tự động nhắc gia hạn trước 3 ngày và thu hồi trạng thái VIP hết hạn (`SubscriptionReminderWorker`): Ma trận mốc thời gian (quá hạn 30 ngày chưa đồng bộ cờ IsActive, delta=-2592000s, SMTP=bật). |
| 5 | **Môi trường kiểm thử** | Môi trường Worker QA cô lập với đồng hồ UTC cố định (`utcNow` truyền trực tiếp vào `RunOnceAsync`); NotificationDbContext riêng, spy SignalR/FCM/SMTP để đếm chính xác số thông báo phát ra theo từng kỳ `yyyyMMdd` / `yyyyMM` và cửa sổ nhắc hạn 3 ngày; không phụ thuộc đồng hồ hệ thống thực. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp lịch/người nhận: Seed User 2001 (`IsActive=true, Role='MEMBER', SubscriptionEndUtc = utcNow + (-2592000s)`), SMTP=bật. 2) Khởi tạo worker với `IServiceScopeFactory` test và gọi `RunOnceAsync` tại mốc UTC cố định: utcNow = 2026-12-19T10:00:00Z. 3) Ghi nhận giá trị số nguyên trả về (số thông báo phát thành công trong chu kỳ). 4) Truy vấn bảng `Notifications`, `NotificationSchedules`/`NotificationRecipients` và spy SignalR/FCM/SMTP: Kiểm tra `Recipients.IsActive`, nội dung số ngày `day/days`, `EventKey` và số lượt gọi SMTP. 5) Gọi lại `RunOnceAsync` thêm lần nữa trong cùng kỳ/cửa sổ để xác nhận chống gửi trùng (idempotency = 0). |
| 7 | **Dữ liệu để kiểm thử** | Seed: Seed User 2001 (`IsActive=true, Role='MEMBER', SubscriptionEndUtc = utcNow + (-2592000s)`), SMTP=bật; Clock: `utcNow = 2026-12-19T10:00:00Z`. |
| 8 | **Kết quả mong đợi** | `RunOnceAsync` trả `1`; `IsActive` hạ xuống `false`, tạo thông báo `'Your VIP pass has expired'`, SMTP gửi `1` mail. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: SubscriptionReminderWorker (ExecuteAsync/RunOnceAsync). Thiết kế test case chi tiết; chưa chạy thực tế. |

### 123. NOT-SCHEDULE-0123 — SubscriptionReminderWorker — Ma trận mốc thời gian (quá hạn 7 ngày, delta=-604800s, SMTP=tắt) [NOT-SCHEDULE-0123]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 123 |
| 2 | **ID/Mã kiểm thử** | NOT-SCHEDULE-0123 |
| 3 | **Tên kiểm thử** | SubscriptionReminderWorker — Ma trận mốc thời gian (quá hạn 7 ngày, delta=-604800s, SMTP=tắt) [NOT-SCHEDULE-0123] |
| 4 | **Mô tả kiểm thử** | Xác minh worker tự động nhắc gia hạn trước 3 ngày và thu hồi trạng thái VIP hết hạn (`SubscriptionReminderWorker`): Ma trận mốc thời gian (quá hạn 7 ngày, delta=-604800s, SMTP=tắt). |
| 5 | **Môi trường kiểm thử** | Môi trường Worker QA cô lập với đồng hồ UTC cố định (`utcNow` truyền trực tiếp vào `RunOnceAsync`); NotificationDbContext riêng, spy SignalR/FCM/SMTP để đếm chính xác số thông báo phát ra theo từng kỳ `yyyyMMdd` / `yyyyMM` và cửa sổ nhắc hạn 3 ngày; không phụ thuộc đồng hồ hệ thống thực. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp lịch/người nhận: Seed User 2001 (`IsActive=true, Role='MEMBER', SubscriptionEndUtc = utcNow + (-604800s)`), SMTP=tắt. 2) Khởi tạo worker với `IServiceScopeFactory` test và gọi `RunOnceAsync` tại mốc UTC cố định: utcNow = 2026-12-19T10:00:00Z. 3) Ghi nhận giá trị số nguyên trả về (số thông báo phát thành công trong chu kỳ). 4) Truy vấn bảng `Notifications`, `NotificationSchedules`/`NotificationRecipients` và spy SignalR/FCM/SMTP: Kiểm tra `Recipients.IsActive`, nội dung số ngày `day/days`, `EventKey` và số lượt gọi SMTP. 5) Gọi lại `RunOnceAsync` thêm lần nữa trong cùng kỳ/cửa sổ để xác nhận chống gửi trùng (idempotency = 0). |
| 7 | **Dữ liệu để kiểm thử** | Seed: Seed User 2001 (`IsActive=true, Role='MEMBER', SubscriptionEndUtc = utcNow + (-604800s)`), SMTP=tắt; Clock: `utcNow = 2026-12-19T10:00:00Z`. |
| 8 | **Kết quả mong đợi** | `RunOnceAsync` trả `1`; `IsActive` hạ xuống `false`, tạo thông báo `'Your VIP pass has expired'`, SMTP gửi `0` mail. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: SubscriptionReminderWorker (ExecuteAsync/RunOnceAsync). Thiết kế test case chi tiết; chưa chạy thực tế. |

### 124. NOT-SCHEDULE-0124 — SubscriptionReminderWorker — Ma trận mốc thời gian (quá hạn 7 ngày, delta=-604800s, SMTP=bật) [NOT-SCHEDULE-0124]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 124 |
| 2 | **ID/Mã kiểm thử** | NOT-SCHEDULE-0124 |
| 3 | **Tên kiểm thử** | SubscriptionReminderWorker — Ma trận mốc thời gian (quá hạn 7 ngày, delta=-604800s, SMTP=bật) [NOT-SCHEDULE-0124] |
| 4 | **Mô tả kiểm thử** | Xác minh worker tự động nhắc gia hạn trước 3 ngày và thu hồi trạng thái VIP hết hạn (`SubscriptionReminderWorker`): Ma trận mốc thời gian (quá hạn 7 ngày, delta=-604800s, SMTP=bật). |
| 5 | **Môi trường kiểm thử** | Môi trường Worker QA cô lập với đồng hồ UTC cố định (`utcNow` truyền trực tiếp vào `RunOnceAsync`); NotificationDbContext riêng, spy SignalR/FCM/SMTP để đếm chính xác số thông báo phát ra theo từng kỳ `yyyyMMdd` / `yyyyMM` và cửa sổ nhắc hạn 3 ngày; không phụ thuộc đồng hồ hệ thống thực. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp lịch/người nhận: Seed User 2001 (`IsActive=true, Role='MEMBER', SubscriptionEndUtc = utcNow + (-604800s)`), SMTP=bật. 2) Khởi tạo worker với `IServiceScopeFactory` test và gọi `RunOnceAsync` tại mốc UTC cố định: utcNow = 2026-12-19T10:00:00Z. 3) Ghi nhận giá trị số nguyên trả về (số thông báo phát thành công trong chu kỳ). 4) Truy vấn bảng `Notifications`, `NotificationSchedules`/`NotificationRecipients` và spy SignalR/FCM/SMTP: Kiểm tra `Recipients.IsActive`, nội dung số ngày `day/days`, `EventKey` và số lượt gọi SMTP. 5) Gọi lại `RunOnceAsync` thêm lần nữa trong cùng kỳ/cửa sổ để xác nhận chống gửi trùng (idempotency = 0). |
| 7 | **Dữ liệu để kiểm thử** | Seed: Seed User 2001 (`IsActive=true, Role='MEMBER', SubscriptionEndUtc = utcNow + (-604800s)`), SMTP=bật; Clock: `utcNow = 2026-12-19T10:00:00Z`. |
| 8 | **Kết quả mong đợi** | `RunOnceAsync` trả `1`; `IsActive` hạ xuống `false`, tạo thông báo `'Your VIP pass has expired'`, SMTP gửi `1` mail. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: SubscriptionReminderWorker (ExecuteAsync/RunOnceAsync). Thiết kế test case chi tiết; chưa chạy thực tế. |

### 125. NOT-SCHEDULE-0125 — SubscriptionReminderWorker — Ma trận mốc thời gian (quá hạn tròn 1 ngày, delta=-86400s, SMTP=tắt) [NOT-SCHEDULE-0125]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 125 |
| 2 | **ID/Mã kiểm thử** | NOT-SCHEDULE-0125 |
| 3 | **Tên kiểm thử** | SubscriptionReminderWorker — Ma trận mốc thời gian (quá hạn tròn 1 ngày, delta=-86400s, SMTP=tắt) [NOT-SCHEDULE-0125] |
| 4 | **Mô tả kiểm thử** | Xác minh worker tự động nhắc gia hạn trước 3 ngày và thu hồi trạng thái VIP hết hạn (`SubscriptionReminderWorker`): Ma trận mốc thời gian (quá hạn tròn 1 ngày, delta=-86400s, SMTP=tắt). |
| 5 | **Môi trường kiểm thử** | Môi trường Worker QA cô lập với đồng hồ UTC cố định (`utcNow` truyền trực tiếp vào `RunOnceAsync`); NotificationDbContext riêng, spy SignalR/FCM/SMTP để đếm chính xác số thông báo phát ra theo từng kỳ `yyyyMMdd` / `yyyyMM` và cửa sổ nhắc hạn 3 ngày; không phụ thuộc đồng hồ hệ thống thực. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp lịch/người nhận: Seed User 2001 (`IsActive=true, Role='MEMBER', SubscriptionEndUtc = utcNow + (-86400s)`), SMTP=tắt. 2) Khởi tạo worker với `IServiceScopeFactory` test và gọi `RunOnceAsync` tại mốc UTC cố định: utcNow = 2026-12-19T10:00:00Z. 3) Ghi nhận giá trị số nguyên trả về (số thông báo phát thành công trong chu kỳ). 4) Truy vấn bảng `Notifications`, `NotificationSchedules`/`NotificationRecipients` và spy SignalR/FCM/SMTP: Kiểm tra `Recipients.IsActive`, nội dung số ngày `day/days`, `EventKey` và số lượt gọi SMTP. 5) Gọi lại `RunOnceAsync` thêm lần nữa trong cùng kỳ/cửa sổ để xác nhận chống gửi trùng (idempotency = 0). |
| 7 | **Dữ liệu để kiểm thử** | Seed: Seed User 2001 (`IsActive=true, Role='MEMBER', SubscriptionEndUtc = utcNow + (-86400s)`), SMTP=tắt; Clock: `utcNow = 2026-12-19T10:00:00Z`. |
| 8 | **Kết quả mong đợi** | `RunOnceAsync` trả `1`; `IsActive` hạ xuống `false`, tạo thông báo `'Your VIP pass has expired'`, SMTP gửi `0` mail. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: SubscriptionReminderWorker (ExecuteAsync/RunOnceAsync). Thiết kế test case chi tiết; chưa chạy thực tế. |

### 126. NOT-SCHEDULE-0126 — SubscriptionReminderWorker — Ma trận mốc thời gian (quá hạn tròn 1 ngày, delta=-86400s, SMTP=bật) [NOT-SCHEDULE-0126]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 126 |
| 2 | **ID/Mã kiểm thử** | NOT-SCHEDULE-0126 |
| 3 | **Tên kiểm thử** | SubscriptionReminderWorker — Ma trận mốc thời gian (quá hạn tròn 1 ngày, delta=-86400s, SMTP=bật) [NOT-SCHEDULE-0126] |
| 4 | **Mô tả kiểm thử** | Xác minh worker tự động nhắc gia hạn trước 3 ngày và thu hồi trạng thái VIP hết hạn (`SubscriptionReminderWorker`): Ma trận mốc thời gian (quá hạn tròn 1 ngày, delta=-86400s, SMTP=bật). |
| 5 | **Môi trường kiểm thử** | Môi trường Worker QA cô lập với đồng hồ UTC cố định (`utcNow` truyền trực tiếp vào `RunOnceAsync`); NotificationDbContext riêng, spy SignalR/FCM/SMTP để đếm chính xác số thông báo phát ra theo từng kỳ `yyyyMMdd` / `yyyyMM` và cửa sổ nhắc hạn 3 ngày; không phụ thuộc đồng hồ hệ thống thực. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp lịch/người nhận: Seed User 2001 (`IsActive=true, Role='MEMBER', SubscriptionEndUtc = utcNow + (-86400s)`), SMTP=bật. 2) Khởi tạo worker với `IServiceScopeFactory` test và gọi `RunOnceAsync` tại mốc UTC cố định: utcNow = 2026-12-19T10:00:00Z. 3) Ghi nhận giá trị số nguyên trả về (số thông báo phát thành công trong chu kỳ). 4) Truy vấn bảng `Notifications`, `NotificationSchedules`/`NotificationRecipients` và spy SignalR/FCM/SMTP: Kiểm tra `Recipients.IsActive`, nội dung số ngày `day/days`, `EventKey` và số lượt gọi SMTP. 5) Gọi lại `RunOnceAsync` thêm lần nữa trong cùng kỳ/cửa sổ để xác nhận chống gửi trùng (idempotency = 0). |
| 7 | **Dữ liệu để kiểm thử** | Seed: Seed User 2001 (`IsActive=true, Role='MEMBER', SubscriptionEndUtc = utcNow + (-86400s)`), SMTP=bật; Clock: `utcNow = 2026-12-19T10:00:00Z`. |
| 8 | **Kết quả mong đợi** | `RunOnceAsync` trả `1`; `IsActive` hạ xuống `false`, tạo thông báo `'Your VIP pass has expired'`, SMTP gửi `1` mail. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: SubscriptionReminderWorker (ExecuteAsync/RunOnceAsync). Thiết kế test case chi tiết; chưa chạy thực tế. |

### 127. NOT-SCHEDULE-0127 — SubscriptionReminderWorker — Ma trận mốc thời gian (quá hạn 6 giờ, delta=-21600s, SMTP=tắt) [NOT-SCHEDULE-0127]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 127 |
| 2 | **ID/Mã kiểm thử** | NOT-SCHEDULE-0127 |
| 3 | **Tên kiểm thử** | SubscriptionReminderWorker — Ma trận mốc thời gian (quá hạn 6 giờ, delta=-21600s, SMTP=tắt) [NOT-SCHEDULE-0127] |
| 4 | **Mô tả kiểm thử** | Xác minh worker tự động nhắc gia hạn trước 3 ngày và thu hồi trạng thái VIP hết hạn (`SubscriptionReminderWorker`): Ma trận mốc thời gian (quá hạn 6 giờ, delta=-21600s, SMTP=tắt). |
| 5 | **Môi trường kiểm thử** | Môi trường Worker QA cô lập với đồng hồ UTC cố định (`utcNow` truyền trực tiếp vào `RunOnceAsync`); NotificationDbContext riêng, spy SignalR/FCM/SMTP để đếm chính xác số thông báo phát ra theo từng kỳ `yyyyMMdd` / `yyyyMM` và cửa sổ nhắc hạn 3 ngày; không phụ thuộc đồng hồ hệ thống thực. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp lịch/người nhận: Seed User 2001 (`IsActive=true, Role='MEMBER', SubscriptionEndUtc = utcNow + (-21600s)`), SMTP=tắt. 2) Khởi tạo worker với `IServiceScopeFactory` test và gọi `RunOnceAsync` tại mốc UTC cố định: utcNow = 2026-12-19T10:00:00Z. 3) Ghi nhận giá trị số nguyên trả về (số thông báo phát thành công trong chu kỳ). 4) Truy vấn bảng `Notifications`, `NotificationSchedules`/`NotificationRecipients` và spy SignalR/FCM/SMTP: Kiểm tra `Recipients.IsActive`, nội dung số ngày `day/days`, `EventKey` và số lượt gọi SMTP. 5) Gọi lại `RunOnceAsync` thêm lần nữa trong cùng kỳ/cửa sổ để xác nhận chống gửi trùng (idempotency = 0). |
| 7 | **Dữ liệu để kiểm thử** | Seed: Seed User 2001 (`IsActive=true, Role='MEMBER', SubscriptionEndUtc = utcNow + (-21600s)`), SMTP=tắt; Clock: `utcNow = 2026-12-19T10:00:00Z`. |
| 8 | **Kết quả mong đợi** | `RunOnceAsync` trả `1`; `IsActive` hạ xuống `false`, tạo thông báo `'Your VIP pass has expired'`, SMTP gửi `0` mail. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: SubscriptionReminderWorker (ExecuteAsync/RunOnceAsync). Thiết kế test case chi tiết; chưa chạy thực tế. |

### 128. NOT-SCHEDULE-0128 — SubscriptionReminderWorker — Ma trận mốc thời gian (quá hạn 6 giờ, delta=-21600s, SMTP=bật) [NOT-SCHEDULE-0128]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 128 |
| 2 | **ID/Mã kiểm thử** | NOT-SCHEDULE-0128 |
| 3 | **Tên kiểm thử** | SubscriptionReminderWorker — Ma trận mốc thời gian (quá hạn 6 giờ, delta=-21600s, SMTP=bật) [NOT-SCHEDULE-0128] |
| 4 | **Mô tả kiểm thử** | Xác minh worker tự động nhắc gia hạn trước 3 ngày và thu hồi trạng thái VIP hết hạn (`SubscriptionReminderWorker`): Ma trận mốc thời gian (quá hạn 6 giờ, delta=-21600s, SMTP=bật). |
| 5 | **Môi trường kiểm thử** | Môi trường Worker QA cô lập với đồng hồ UTC cố định (`utcNow` truyền trực tiếp vào `RunOnceAsync`); NotificationDbContext riêng, spy SignalR/FCM/SMTP để đếm chính xác số thông báo phát ra theo từng kỳ `yyyyMMdd` / `yyyyMM` và cửa sổ nhắc hạn 3 ngày; không phụ thuộc đồng hồ hệ thống thực. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp lịch/người nhận: Seed User 2001 (`IsActive=true, Role='MEMBER', SubscriptionEndUtc = utcNow + (-21600s)`), SMTP=bật. 2) Khởi tạo worker với `IServiceScopeFactory` test và gọi `RunOnceAsync` tại mốc UTC cố định: utcNow = 2026-12-19T10:00:00Z. 3) Ghi nhận giá trị số nguyên trả về (số thông báo phát thành công trong chu kỳ). 4) Truy vấn bảng `Notifications`, `NotificationSchedules`/`NotificationRecipients` và spy SignalR/FCM/SMTP: Kiểm tra `Recipients.IsActive`, nội dung số ngày `day/days`, `EventKey` và số lượt gọi SMTP. 5) Gọi lại `RunOnceAsync` thêm lần nữa trong cùng kỳ/cửa sổ để xác nhận chống gửi trùng (idempotency = 0). |
| 7 | **Dữ liệu để kiểm thử** | Seed: Seed User 2001 (`IsActive=true, Role='MEMBER', SubscriptionEndUtc = utcNow + (-21600s)`), SMTP=bật; Clock: `utcNow = 2026-12-19T10:00:00Z`. |
| 8 | **Kết quả mong đợi** | `RunOnceAsync` trả `1`; `IsActive` hạ xuống `false`, tạo thông báo `'Your VIP pass has expired'`, SMTP gửi `1` mail. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: SubscriptionReminderWorker (ExecuteAsync/RunOnceAsync). Thiết kế test case chi tiết; chưa chạy thực tế. |

### 129. NOT-SCHEDULE-0129 — SubscriptionReminderWorker — Ma trận mốc thời gian (quá hạn 1 phút, delta=-60s, SMTP=tắt) [NOT-SCHEDULE-0129]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 129 |
| 2 | **ID/Mã kiểm thử** | NOT-SCHEDULE-0129 |
| 3 | **Tên kiểm thử** | SubscriptionReminderWorker — Ma trận mốc thời gian (quá hạn 1 phút, delta=-60s, SMTP=tắt) [NOT-SCHEDULE-0129] |
| 4 | **Mô tả kiểm thử** | Xác minh worker tự động nhắc gia hạn trước 3 ngày và thu hồi trạng thái VIP hết hạn (`SubscriptionReminderWorker`): Ma trận mốc thời gian (quá hạn 1 phút, delta=-60s, SMTP=tắt). |
| 5 | **Môi trường kiểm thử** | Môi trường Worker QA cô lập với đồng hồ UTC cố định (`utcNow` truyền trực tiếp vào `RunOnceAsync`); NotificationDbContext riêng, spy SignalR/FCM/SMTP để đếm chính xác số thông báo phát ra theo từng kỳ `yyyyMMdd` / `yyyyMM` và cửa sổ nhắc hạn 3 ngày; không phụ thuộc đồng hồ hệ thống thực. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp lịch/người nhận: Seed User 2001 (`IsActive=true, Role='MEMBER', SubscriptionEndUtc = utcNow + (-60s)`), SMTP=tắt. 2) Khởi tạo worker với `IServiceScopeFactory` test và gọi `RunOnceAsync` tại mốc UTC cố định: utcNow = 2026-12-19T10:00:00Z. 3) Ghi nhận giá trị số nguyên trả về (số thông báo phát thành công trong chu kỳ). 4) Truy vấn bảng `Notifications`, `NotificationSchedules`/`NotificationRecipients` và spy SignalR/FCM/SMTP: Kiểm tra `Recipients.IsActive`, nội dung số ngày `day/days`, `EventKey` và số lượt gọi SMTP. 5) Gọi lại `RunOnceAsync` thêm lần nữa trong cùng kỳ/cửa sổ để xác nhận chống gửi trùng (idempotency = 0). |
| 7 | **Dữ liệu để kiểm thử** | Seed: Seed User 2001 (`IsActive=true, Role='MEMBER', SubscriptionEndUtc = utcNow + (-60s)`), SMTP=tắt; Clock: `utcNow = 2026-12-19T10:00:00Z`. |
| 8 | **Kết quả mong đợi** | `RunOnceAsync` trả `1`; `IsActive` hạ xuống `false`, tạo thông báo `'Your VIP pass has expired'`, SMTP gửi `0` mail. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: SubscriptionReminderWorker (ExecuteAsync/RunOnceAsync). Thiết kế test case chi tiết; chưa chạy thực tế. |

### 130. NOT-SCHEDULE-0130 — SubscriptionReminderWorker — Ma trận mốc thời gian (quá hạn 1 phút, delta=-60s, SMTP=bật) [NOT-SCHEDULE-0130]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 130 |
| 2 | **ID/Mã kiểm thử** | NOT-SCHEDULE-0130 |
| 3 | **Tên kiểm thử** | SubscriptionReminderWorker — Ma trận mốc thời gian (quá hạn 1 phút, delta=-60s, SMTP=bật) [NOT-SCHEDULE-0130] |
| 4 | **Mô tả kiểm thử** | Xác minh worker tự động nhắc gia hạn trước 3 ngày và thu hồi trạng thái VIP hết hạn (`SubscriptionReminderWorker`): Ma trận mốc thời gian (quá hạn 1 phút, delta=-60s, SMTP=bật). |
| 5 | **Môi trường kiểm thử** | Môi trường Worker QA cô lập với đồng hồ UTC cố định (`utcNow` truyền trực tiếp vào `RunOnceAsync`); NotificationDbContext riêng, spy SignalR/FCM/SMTP để đếm chính xác số thông báo phát ra theo từng kỳ `yyyyMMdd` / `yyyyMM` và cửa sổ nhắc hạn 3 ngày; không phụ thuộc đồng hồ hệ thống thực. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp lịch/người nhận: Seed User 2001 (`IsActive=true, Role='MEMBER', SubscriptionEndUtc = utcNow + (-60s)`), SMTP=bật. 2) Khởi tạo worker với `IServiceScopeFactory` test và gọi `RunOnceAsync` tại mốc UTC cố định: utcNow = 2026-12-19T10:00:00Z. 3) Ghi nhận giá trị số nguyên trả về (số thông báo phát thành công trong chu kỳ). 4) Truy vấn bảng `Notifications`, `NotificationSchedules`/`NotificationRecipients` và spy SignalR/FCM/SMTP: Kiểm tra `Recipients.IsActive`, nội dung số ngày `day/days`, `EventKey` và số lượt gọi SMTP. 5) Gọi lại `RunOnceAsync` thêm lần nữa trong cùng kỳ/cửa sổ để xác nhận chống gửi trùng (idempotency = 0). |
| 7 | **Dữ liệu để kiểm thử** | Seed: Seed User 2001 (`IsActive=true, Role='MEMBER', SubscriptionEndUtc = utcNow + (-60s)`), SMTP=bật; Clock: `utcNow = 2026-12-19T10:00:00Z`. |
| 8 | **Kết quả mong đợi** | `RunOnceAsync` trả `1`; `IsActive` hạ xuống `false`, tạo thông báo `'Your VIP pass has expired'`, SMTP gửi `1` mail. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: SubscriptionReminderWorker (ExecuteAsync/RunOnceAsync). Thiết kế test case chi tiết; chưa chạy thực tế. |

### 131. NOT-SCHEDULE-0131 — SubscriptionReminderWorker — Ma trận mốc thời gian (quá hạn đúng 1 giây, delta=-1s, SMTP=tắt) [NOT-SCHEDULE-0131]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 131 |
| 2 | **ID/Mã kiểm thử** | NOT-SCHEDULE-0131 |
| 3 | **Tên kiểm thử** | SubscriptionReminderWorker — Ma trận mốc thời gian (quá hạn đúng 1 giây, delta=-1s, SMTP=tắt) [NOT-SCHEDULE-0131] |
| 4 | **Mô tả kiểm thử** | Xác minh worker tự động nhắc gia hạn trước 3 ngày và thu hồi trạng thái VIP hết hạn (`SubscriptionReminderWorker`): Ma trận mốc thời gian (quá hạn đúng 1 giây, delta=-1s, SMTP=tắt). |
| 5 | **Môi trường kiểm thử** | Môi trường Worker QA cô lập với đồng hồ UTC cố định (`utcNow` truyền trực tiếp vào `RunOnceAsync`); NotificationDbContext riêng, spy SignalR/FCM/SMTP để đếm chính xác số thông báo phát ra theo từng kỳ `yyyyMMdd` / `yyyyMM` và cửa sổ nhắc hạn 3 ngày; không phụ thuộc đồng hồ hệ thống thực. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp lịch/người nhận: Seed User 2001 (`IsActive=true, Role='MEMBER', SubscriptionEndUtc = utcNow + (-1s)`), SMTP=tắt. 2) Khởi tạo worker với `IServiceScopeFactory` test và gọi `RunOnceAsync` tại mốc UTC cố định: utcNow = 2026-12-19T10:00:00Z. 3) Ghi nhận giá trị số nguyên trả về (số thông báo phát thành công trong chu kỳ). 4) Truy vấn bảng `Notifications`, `NotificationSchedules`/`NotificationRecipients` và spy SignalR/FCM/SMTP: Kiểm tra `Recipients.IsActive`, nội dung số ngày `day/days`, `EventKey` và số lượt gọi SMTP. 5) Gọi lại `RunOnceAsync` thêm lần nữa trong cùng kỳ/cửa sổ để xác nhận chống gửi trùng (idempotency = 0). |
| 7 | **Dữ liệu để kiểm thử** | Seed: Seed User 2001 (`IsActive=true, Role='MEMBER', SubscriptionEndUtc = utcNow + (-1s)`), SMTP=tắt; Clock: `utcNow = 2026-12-19T10:00:00Z`. |
| 8 | **Kết quả mong đợi** | `RunOnceAsync` trả `1`; `IsActive` hạ xuống `false`, tạo thông báo `'Your VIP pass has expired'`, SMTP gửi `0` mail. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: SubscriptionReminderWorker (ExecuteAsync/RunOnceAsync). Thiết kế test case chi tiết; chưa chạy thực tế. |

### 132. NOT-SCHEDULE-0132 — SubscriptionReminderWorker — Ma trận mốc thời gian (quá hạn đúng 1 giây, delta=-1s, SMTP=bật) [NOT-SCHEDULE-0132]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 132 |
| 2 | **ID/Mã kiểm thử** | NOT-SCHEDULE-0132 |
| 3 | **Tên kiểm thử** | SubscriptionReminderWorker — Ma trận mốc thời gian (quá hạn đúng 1 giây, delta=-1s, SMTP=bật) [NOT-SCHEDULE-0132] |
| 4 | **Mô tả kiểm thử** | Xác minh worker tự động nhắc gia hạn trước 3 ngày và thu hồi trạng thái VIP hết hạn (`SubscriptionReminderWorker`): Ma trận mốc thời gian (quá hạn đúng 1 giây, delta=-1s, SMTP=bật). |
| 5 | **Môi trường kiểm thử** | Môi trường Worker QA cô lập với đồng hồ UTC cố định (`utcNow` truyền trực tiếp vào `RunOnceAsync`); NotificationDbContext riêng, spy SignalR/FCM/SMTP để đếm chính xác số thông báo phát ra theo từng kỳ `yyyyMMdd` / `yyyyMM` và cửa sổ nhắc hạn 3 ngày; không phụ thuộc đồng hồ hệ thống thực. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp lịch/người nhận: Seed User 2001 (`IsActive=true, Role='MEMBER', SubscriptionEndUtc = utcNow + (-1s)`), SMTP=bật. 2) Khởi tạo worker với `IServiceScopeFactory` test và gọi `RunOnceAsync` tại mốc UTC cố định: utcNow = 2026-12-19T10:00:00Z. 3) Ghi nhận giá trị số nguyên trả về (số thông báo phát thành công trong chu kỳ). 4) Truy vấn bảng `Notifications`, `NotificationSchedules`/`NotificationRecipients` và spy SignalR/FCM/SMTP: Kiểm tra `Recipients.IsActive`, nội dung số ngày `day/days`, `EventKey` và số lượt gọi SMTP. 5) Gọi lại `RunOnceAsync` thêm lần nữa trong cùng kỳ/cửa sổ để xác nhận chống gửi trùng (idempotency = 0). |
| 7 | **Dữ liệu để kiểm thử** | Seed: Seed User 2001 (`IsActive=true, Role='MEMBER', SubscriptionEndUtc = utcNow + (-1s)`), SMTP=bật; Clock: `utcNow = 2026-12-19T10:00:00Z`. |
| 8 | **Kết quả mong đợi** | `RunOnceAsync` trả `1`; `IsActive` hạ xuống `false`, tạo thông báo `'Your VIP pass has expired'`, SMTP gửi `1` mail. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: SubscriptionReminderWorker (ExecuteAsync/RunOnceAsync). Thiết kế test case chi tiết; chưa chạy thực tế. |

### 133. NOT-SCHEDULE-0133 — SubscriptionReminderWorker — Ma trận mốc thời gian (còn 30 giây, delta=30s, SMTP=tắt) [NOT-SCHEDULE-0133]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 133 |
| 2 | **ID/Mã kiểm thử** | NOT-SCHEDULE-0133 |
| 3 | **Tên kiểm thử** | SubscriptionReminderWorker — Ma trận mốc thời gian (còn 30 giây, delta=30s, SMTP=tắt) [NOT-SCHEDULE-0133] |
| 4 | **Mô tả kiểm thử** | Xác minh worker tự động nhắc gia hạn trước 3 ngày và thu hồi trạng thái VIP hết hạn (`SubscriptionReminderWorker`): Ma trận mốc thời gian (còn 30 giây, delta=30s, SMTP=tắt). |
| 5 | **Môi trường kiểm thử** | Môi trường Worker QA cô lập với đồng hồ UTC cố định (`utcNow` truyền trực tiếp vào `RunOnceAsync`); NotificationDbContext riêng, spy SignalR/FCM/SMTP để đếm chính xác số thông báo phát ra theo từng kỳ `yyyyMMdd` / `yyyyMM` và cửa sổ nhắc hạn 3 ngày; không phụ thuộc đồng hồ hệ thống thực. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp lịch/người nhận: Seed User 2001 (`IsActive=true, Role='MEMBER', SubscriptionEndUtc = utcNow + (30s)`), SMTP=tắt. 2) Khởi tạo worker với `IServiceScopeFactory` test và gọi `RunOnceAsync` tại mốc UTC cố định: utcNow = 2026-12-19T10:00:00Z. 3) Ghi nhận giá trị số nguyên trả về (số thông báo phát thành công trong chu kỳ). 4) Truy vấn bảng `Notifications`, `NotificationSchedules`/`NotificationRecipients` và spy SignalR/FCM/SMTP: Kiểm tra `Recipients.IsActive`, nội dung số ngày `day/days`, `EventKey` và số lượt gọi SMTP. 5) Gọi lại `RunOnceAsync` thêm lần nữa trong cùng kỳ/cửa sổ để xác nhận chống gửi trùng (idempotency = 0). |
| 7 | **Dữ liệu để kiểm thử** | Seed: Seed User 2001 (`IsActive=true, Role='MEMBER', SubscriptionEndUtc = utcNow + (30s)`), SMTP=tắt; Clock: `utcNow = 2026-12-19T10:00:00Z`. |
| 8 | **Kết quả mong đợi** | `RunOnceAsync` trả `1`; `IsActive` giữ `true`, thông báo chứa `'expires in 1 day'`, SMTP gửi `0` mail. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: SubscriptionReminderWorker (ExecuteAsync/RunOnceAsync). Thiết kế test case chi tiết; chưa chạy thực tế. |

### 134. NOT-SCHEDULE-0134 — SubscriptionReminderWorker — Ma trận mốc thời gian (còn 30 giây, delta=30s, SMTP=bật) [NOT-SCHEDULE-0134]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 134 |
| 2 | **ID/Mã kiểm thử** | NOT-SCHEDULE-0134 |
| 3 | **Tên kiểm thử** | SubscriptionReminderWorker — Ma trận mốc thời gian (còn 30 giây, delta=30s, SMTP=bật) [NOT-SCHEDULE-0134] |
| 4 | **Mô tả kiểm thử** | Xác minh worker tự động nhắc gia hạn trước 3 ngày và thu hồi trạng thái VIP hết hạn (`SubscriptionReminderWorker`): Ma trận mốc thời gian (còn 30 giây, delta=30s, SMTP=bật). |
| 5 | **Môi trường kiểm thử** | Môi trường Worker QA cô lập với đồng hồ UTC cố định (`utcNow` truyền trực tiếp vào `RunOnceAsync`); NotificationDbContext riêng, spy SignalR/FCM/SMTP để đếm chính xác số thông báo phát ra theo từng kỳ `yyyyMMdd` / `yyyyMM` và cửa sổ nhắc hạn 3 ngày; không phụ thuộc đồng hồ hệ thống thực. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp lịch/người nhận: Seed User 2001 (`IsActive=true, Role='MEMBER', SubscriptionEndUtc = utcNow + (30s)`), SMTP=bật. 2) Khởi tạo worker với `IServiceScopeFactory` test và gọi `RunOnceAsync` tại mốc UTC cố định: utcNow = 2026-12-19T10:00:00Z. 3) Ghi nhận giá trị số nguyên trả về (số thông báo phát thành công trong chu kỳ). 4) Truy vấn bảng `Notifications`, `NotificationSchedules`/`NotificationRecipients` và spy SignalR/FCM/SMTP: Kiểm tra `Recipients.IsActive`, nội dung số ngày `day/days`, `EventKey` và số lượt gọi SMTP. 5) Gọi lại `RunOnceAsync` thêm lần nữa trong cùng kỳ/cửa sổ để xác nhận chống gửi trùng (idempotency = 0). |
| 7 | **Dữ liệu để kiểm thử** | Seed: Seed User 2001 (`IsActive=true, Role='MEMBER', SubscriptionEndUtc = utcNow + (30s)`), SMTP=bật; Clock: `utcNow = 2026-12-19T10:00:00Z`. |
| 8 | **Kết quả mong đợi** | `RunOnceAsync` trả `1`; `IsActive` giữ `true`, thông báo chứa `'expires in 1 day'`, SMTP gửi `1` mail. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: SubscriptionReminderWorker (ExecuteAsync/RunOnceAsync). Thiết kế test case chi tiết; chưa chạy thực tế. |

### 135. NOT-SCHEDULE-0135 — SubscriptionReminderWorker — Ma trận mốc thời gian (còn 30 phút, delta=1800s, SMTP=tắt) [NOT-SCHEDULE-0135]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 135 |
| 2 | **ID/Mã kiểm thử** | NOT-SCHEDULE-0135 |
| 3 | **Tên kiểm thử** | SubscriptionReminderWorker — Ma trận mốc thời gian (còn 30 phút, delta=1800s, SMTP=tắt) [NOT-SCHEDULE-0135] |
| 4 | **Mô tả kiểm thử** | Xác minh worker tự động nhắc gia hạn trước 3 ngày và thu hồi trạng thái VIP hết hạn (`SubscriptionReminderWorker`): Ma trận mốc thời gian (còn 30 phút, delta=1800s, SMTP=tắt). |
| 5 | **Môi trường kiểm thử** | Môi trường Worker QA cô lập với đồng hồ UTC cố định (`utcNow` truyền trực tiếp vào `RunOnceAsync`); NotificationDbContext riêng, spy SignalR/FCM/SMTP để đếm chính xác số thông báo phát ra theo từng kỳ `yyyyMMdd` / `yyyyMM` và cửa sổ nhắc hạn 3 ngày; không phụ thuộc đồng hồ hệ thống thực. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp lịch/người nhận: Seed User 2001 (`IsActive=true, Role='MEMBER', SubscriptionEndUtc = utcNow + (1800s)`), SMTP=tắt. 2) Khởi tạo worker với `IServiceScopeFactory` test và gọi `RunOnceAsync` tại mốc UTC cố định: utcNow = 2026-12-19T10:00:00Z. 3) Ghi nhận giá trị số nguyên trả về (số thông báo phát thành công trong chu kỳ). 4) Truy vấn bảng `Notifications`, `NotificationSchedules`/`NotificationRecipients` và spy SignalR/FCM/SMTP: Kiểm tra `Recipients.IsActive`, nội dung số ngày `day/days`, `EventKey` và số lượt gọi SMTP. 5) Gọi lại `RunOnceAsync` thêm lần nữa trong cùng kỳ/cửa sổ để xác nhận chống gửi trùng (idempotency = 0). |
| 7 | **Dữ liệu để kiểm thử** | Seed: Seed User 2001 (`IsActive=true, Role='MEMBER', SubscriptionEndUtc = utcNow + (1800s)`), SMTP=tắt; Clock: `utcNow = 2026-12-19T10:00:00Z`. |
| 8 | **Kết quả mong đợi** | `RunOnceAsync` trả `1`; `IsActive` giữ `true`, thông báo chứa `'expires in 1 day'`, SMTP gửi `0` mail. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: SubscriptionReminderWorker (ExecuteAsync/RunOnceAsync). Thiết kế test case chi tiết; chưa chạy thực tế. |

### 136. NOT-SCHEDULE-0136 — SubscriptionReminderWorker — Ma trận mốc thời gian (còn 30 phút, delta=1800s, SMTP=bật) [NOT-SCHEDULE-0136]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 136 |
| 2 | **ID/Mã kiểm thử** | NOT-SCHEDULE-0136 |
| 3 | **Tên kiểm thử** | SubscriptionReminderWorker — Ma trận mốc thời gian (còn 30 phút, delta=1800s, SMTP=bật) [NOT-SCHEDULE-0136] |
| 4 | **Mô tả kiểm thử** | Xác minh worker tự động nhắc gia hạn trước 3 ngày và thu hồi trạng thái VIP hết hạn (`SubscriptionReminderWorker`): Ma trận mốc thời gian (còn 30 phút, delta=1800s, SMTP=bật). |
| 5 | **Môi trường kiểm thử** | Môi trường Worker QA cô lập với đồng hồ UTC cố định (`utcNow` truyền trực tiếp vào `RunOnceAsync`); NotificationDbContext riêng, spy SignalR/FCM/SMTP để đếm chính xác số thông báo phát ra theo từng kỳ `yyyyMMdd` / `yyyyMM` và cửa sổ nhắc hạn 3 ngày; không phụ thuộc đồng hồ hệ thống thực. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp lịch/người nhận: Seed User 2001 (`IsActive=true, Role='MEMBER', SubscriptionEndUtc = utcNow + (1800s)`), SMTP=bật. 2) Khởi tạo worker với `IServiceScopeFactory` test và gọi `RunOnceAsync` tại mốc UTC cố định: utcNow = 2026-12-19T10:00:00Z. 3) Ghi nhận giá trị số nguyên trả về (số thông báo phát thành công trong chu kỳ). 4) Truy vấn bảng `Notifications`, `NotificationSchedules`/`NotificationRecipients` và spy SignalR/FCM/SMTP: Kiểm tra `Recipients.IsActive`, nội dung số ngày `day/days`, `EventKey` và số lượt gọi SMTP. 5) Gọi lại `RunOnceAsync` thêm lần nữa trong cùng kỳ/cửa sổ để xác nhận chống gửi trùng (idempotency = 0). |
| 7 | **Dữ liệu để kiểm thử** | Seed: Seed User 2001 (`IsActive=true, Role='MEMBER', SubscriptionEndUtc = utcNow + (1800s)`), SMTP=bật; Clock: `utcNow = 2026-12-19T10:00:00Z`. |
| 8 | **Kết quả mong đợi** | `RunOnceAsync` trả `1`; `IsActive` giữ `true`, thông báo chứa `'expires in 1 day'`, SMTP gửi `1` mail. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: SubscriptionReminderWorker (ExecuteAsync/RunOnceAsync). Thiết kế test case chi tiết; chưa chạy thực tế. |

### 137. NOT-SCHEDULE-0137 — SubscriptionReminderWorker — Ma trận mốc thời gian (còn 12 giờ, delta=43200s, SMTP=tắt) [NOT-SCHEDULE-0137]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 137 |
| 2 | **ID/Mã kiểm thử** | NOT-SCHEDULE-0137 |
| 3 | **Tên kiểm thử** | SubscriptionReminderWorker — Ma trận mốc thời gian (còn 12 giờ, delta=43200s, SMTP=tắt) [NOT-SCHEDULE-0137] |
| 4 | **Mô tả kiểm thử** | Xác minh worker tự động nhắc gia hạn trước 3 ngày và thu hồi trạng thái VIP hết hạn (`SubscriptionReminderWorker`): Ma trận mốc thời gian (còn 12 giờ, delta=43200s, SMTP=tắt). |
| 5 | **Môi trường kiểm thử** | Môi trường Worker QA cô lập với đồng hồ UTC cố định (`utcNow` truyền trực tiếp vào `RunOnceAsync`); NotificationDbContext riêng, spy SignalR/FCM/SMTP để đếm chính xác số thông báo phát ra theo từng kỳ `yyyyMMdd` / `yyyyMM` và cửa sổ nhắc hạn 3 ngày; không phụ thuộc đồng hồ hệ thống thực. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp lịch/người nhận: Seed User 2001 (`IsActive=true, Role='MEMBER', SubscriptionEndUtc = utcNow + (43200s)`), SMTP=tắt. 2) Khởi tạo worker với `IServiceScopeFactory` test và gọi `RunOnceAsync` tại mốc UTC cố định: utcNow = 2026-12-19T10:00:00Z. 3) Ghi nhận giá trị số nguyên trả về (số thông báo phát thành công trong chu kỳ). 4) Truy vấn bảng `Notifications`, `NotificationSchedules`/`NotificationRecipients` và spy SignalR/FCM/SMTP: Kiểm tra `Recipients.IsActive`, nội dung số ngày `day/days`, `EventKey` và số lượt gọi SMTP. 5) Gọi lại `RunOnceAsync` thêm lần nữa trong cùng kỳ/cửa sổ để xác nhận chống gửi trùng (idempotency = 0). |
| 7 | **Dữ liệu để kiểm thử** | Seed: Seed User 2001 (`IsActive=true, Role='MEMBER', SubscriptionEndUtc = utcNow + (43200s)`), SMTP=tắt; Clock: `utcNow = 2026-12-19T10:00:00Z`. |
| 8 | **Kết quả mong đợi** | `RunOnceAsync` trả `1`; `IsActive` giữ `true`, thông báo chứa `'expires in 1 day'`, SMTP gửi `0` mail. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: SubscriptionReminderWorker (ExecuteAsync/RunOnceAsync). Thiết kế test case chi tiết; chưa chạy thực tế. |

### 138. NOT-SCHEDULE-0138 — SubscriptionReminderWorker — Ma trận mốc thời gian (còn 12 giờ, delta=43200s, SMTP=bật) [NOT-SCHEDULE-0138]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 138 |
| 2 | **ID/Mã kiểm thử** | NOT-SCHEDULE-0138 |
| 3 | **Tên kiểm thử** | SubscriptionReminderWorker — Ma trận mốc thời gian (còn 12 giờ, delta=43200s, SMTP=bật) [NOT-SCHEDULE-0138] |
| 4 | **Mô tả kiểm thử** | Xác minh worker tự động nhắc gia hạn trước 3 ngày và thu hồi trạng thái VIP hết hạn (`SubscriptionReminderWorker`): Ma trận mốc thời gian (còn 12 giờ, delta=43200s, SMTP=bật). |
| 5 | **Môi trường kiểm thử** | Môi trường Worker QA cô lập với đồng hồ UTC cố định (`utcNow` truyền trực tiếp vào `RunOnceAsync`); NotificationDbContext riêng, spy SignalR/FCM/SMTP để đếm chính xác số thông báo phát ra theo từng kỳ `yyyyMMdd` / `yyyyMM` và cửa sổ nhắc hạn 3 ngày; không phụ thuộc đồng hồ hệ thống thực. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp lịch/người nhận: Seed User 2001 (`IsActive=true, Role='MEMBER', SubscriptionEndUtc = utcNow + (43200s)`), SMTP=bật. 2) Khởi tạo worker với `IServiceScopeFactory` test và gọi `RunOnceAsync` tại mốc UTC cố định: utcNow = 2026-12-19T10:00:00Z. 3) Ghi nhận giá trị số nguyên trả về (số thông báo phát thành công trong chu kỳ). 4) Truy vấn bảng `Notifications`, `NotificationSchedules`/`NotificationRecipients` và spy SignalR/FCM/SMTP: Kiểm tra `Recipients.IsActive`, nội dung số ngày `day/days`, `EventKey` và số lượt gọi SMTP. 5) Gọi lại `RunOnceAsync` thêm lần nữa trong cùng kỳ/cửa sổ để xác nhận chống gửi trùng (idempotency = 0). |
| 7 | **Dữ liệu để kiểm thử** | Seed: Seed User 2001 (`IsActive=true, Role='MEMBER', SubscriptionEndUtc = utcNow + (43200s)`), SMTP=bật; Clock: `utcNow = 2026-12-19T10:00:00Z`. |
| 8 | **Kết quả mong đợi** | `RunOnceAsync` trả `1`; `IsActive` giữ `true`, thông báo chứa `'expires in 1 day'`, SMTP gửi `1` mail. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: SubscriptionReminderWorker (ExecuteAsync/RunOnceAsync). Thiết kế test case chi tiết; chưa chạy thực tế. |

### 139. NOT-SCHEDULE-0139 — SubscriptionReminderWorker — Ma trận mốc thời gian (còn 23 giờ 59 phút, delta=86340s, SMTP=tắt) [NOT-SCHEDULE-0139]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 139 |
| 2 | **ID/Mã kiểm thử** | NOT-SCHEDULE-0139 |
| 3 | **Tên kiểm thử** | SubscriptionReminderWorker — Ma trận mốc thời gian (còn 23 giờ 59 phút, delta=86340s, SMTP=tắt) [NOT-SCHEDULE-0139] |
| 4 | **Mô tả kiểm thử** | Xác minh worker tự động nhắc gia hạn trước 3 ngày và thu hồi trạng thái VIP hết hạn (`SubscriptionReminderWorker`): Ma trận mốc thời gian (còn 23 giờ 59 phút, delta=86340s, SMTP=tắt). |
| 5 | **Môi trường kiểm thử** | Môi trường Worker QA cô lập với đồng hồ UTC cố định (`utcNow` truyền trực tiếp vào `RunOnceAsync`); NotificationDbContext riêng, spy SignalR/FCM/SMTP để đếm chính xác số thông báo phát ra theo từng kỳ `yyyyMMdd` / `yyyyMM` và cửa sổ nhắc hạn 3 ngày; không phụ thuộc đồng hồ hệ thống thực. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp lịch/người nhận: Seed User 2001 (`IsActive=true, Role='MEMBER', SubscriptionEndUtc = utcNow + (86340s)`), SMTP=tắt. 2) Khởi tạo worker với `IServiceScopeFactory` test và gọi `RunOnceAsync` tại mốc UTC cố định: utcNow = 2026-12-19T10:00:00Z. 3) Ghi nhận giá trị số nguyên trả về (số thông báo phát thành công trong chu kỳ). 4) Truy vấn bảng `Notifications`, `NotificationSchedules`/`NotificationRecipients` và spy SignalR/FCM/SMTP: Kiểm tra `Recipients.IsActive`, nội dung số ngày `day/days`, `EventKey` và số lượt gọi SMTP. 5) Gọi lại `RunOnceAsync` thêm lần nữa trong cùng kỳ/cửa sổ để xác nhận chống gửi trùng (idempotency = 0). |
| 7 | **Dữ liệu để kiểm thử** | Seed: Seed User 2001 (`IsActive=true, Role='MEMBER', SubscriptionEndUtc = utcNow + (86340s)`), SMTP=tắt; Clock: `utcNow = 2026-12-19T10:00:00Z`. |
| 8 | **Kết quả mong đợi** | `RunOnceAsync` trả `1`; `IsActive` giữ `true`, thông báo chứa `'expires in 1 day'`, SMTP gửi `0` mail. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: SubscriptionReminderWorker (ExecuteAsync/RunOnceAsync). Thiết kế test case chi tiết; chưa chạy thực tế. |

### 140. NOT-SCHEDULE-0140 — SubscriptionReminderWorker — Ma trận mốc thời gian (còn 23 giờ 59 phút, delta=86340s, SMTP=bật) [NOT-SCHEDULE-0140]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 140 |
| 2 | **ID/Mã kiểm thử** | NOT-SCHEDULE-0140 |
| 3 | **Tên kiểm thử** | SubscriptionReminderWorker — Ma trận mốc thời gian (còn 23 giờ 59 phút, delta=86340s, SMTP=bật) [NOT-SCHEDULE-0140] |
| 4 | **Mô tả kiểm thử** | Xác minh worker tự động nhắc gia hạn trước 3 ngày và thu hồi trạng thái VIP hết hạn (`SubscriptionReminderWorker`): Ma trận mốc thời gian (còn 23 giờ 59 phút, delta=86340s, SMTP=bật). |
| 5 | **Môi trường kiểm thử** | Môi trường Worker QA cô lập với đồng hồ UTC cố định (`utcNow` truyền trực tiếp vào `RunOnceAsync`); NotificationDbContext riêng, spy SignalR/FCM/SMTP để đếm chính xác số thông báo phát ra theo từng kỳ `yyyyMMdd` / `yyyyMM` và cửa sổ nhắc hạn 3 ngày; không phụ thuộc đồng hồ hệ thống thực. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp lịch/người nhận: Seed User 2001 (`IsActive=true, Role='MEMBER', SubscriptionEndUtc = utcNow + (86340s)`), SMTP=bật. 2) Khởi tạo worker với `IServiceScopeFactory` test và gọi `RunOnceAsync` tại mốc UTC cố định: utcNow = 2026-12-19T10:00:00Z. 3) Ghi nhận giá trị số nguyên trả về (số thông báo phát thành công trong chu kỳ). 4) Truy vấn bảng `Notifications`, `NotificationSchedules`/`NotificationRecipients` và spy SignalR/FCM/SMTP: Kiểm tra `Recipients.IsActive`, nội dung số ngày `day/days`, `EventKey` và số lượt gọi SMTP. 5) Gọi lại `RunOnceAsync` thêm lần nữa trong cùng kỳ/cửa sổ để xác nhận chống gửi trùng (idempotency = 0). |
| 7 | **Dữ liệu để kiểm thử** | Seed: Seed User 2001 (`IsActive=true, Role='MEMBER', SubscriptionEndUtc = utcNow + (86340s)`), SMTP=bật; Clock: `utcNow = 2026-12-19T10:00:00Z`. |
| 8 | **Kết quả mong đợi** | `RunOnceAsync` trả `1`; `IsActive` giữ `true`, thông báo chứa `'expires in 1 day'`, SMTP gửi `1` mail. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: SubscriptionReminderWorker (ExecuteAsync/RunOnceAsync). Thiết kế test case chi tiết; chưa chạy thực tế. |

### 141. NOT-SCHEDULE-0141 — SubscriptionReminderWorker — Ma trận mốc thời gian (còn 24 giờ 1 phút, delta=86460s, SMTP=tắt) [NOT-SCHEDULE-0141]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 141 |
| 2 | **ID/Mã kiểm thử** | NOT-SCHEDULE-0141 |
| 3 | **Tên kiểm thử** | SubscriptionReminderWorker — Ma trận mốc thời gian (còn 24 giờ 1 phút, delta=86460s, SMTP=tắt) [NOT-SCHEDULE-0141] |
| 4 | **Mô tả kiểm thử** | Xác minh worker tự động nhắc gia hạn trước 3 ngày và thu hồi trạng thái VIP hết hạn (`SubscriptionReminderWorker`): Ma trận mốc thời gian (còn 24 giờ 1 phút, delta=86460s, SMTP=tắt). |
| 5 | **Môi trường kiểm thử** | Môi trường Worker QA cô lập với đồng hồ UTC cố định (`utcNow` truyền trực tiếp vào `RunOnceAsync`); NotificationDbContext riêng, spy SignalR/FCM/SMTP để đếm chính xác số thông báo phát ra theo từng kỳ `yyyyMMdd` / `yyyyMM` và cửa sổ nhắc hạn 3 ngày; không phụ thuộc đồng hồ hệ thống thực. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp lịch/người nhận: Seed User 2001 (`IsActive=true, Role='MEMBER', SubscriptionEndUtc = utcNow + (86460s)`), SMTP=tắt. 2) Khởi tạo worker với `IServiceScopeFactory` test và gọi `RunOnceAsync` tại mốc UTC cố định: utcNow = 2026-12-19T10:00:00Z. 3) Ghi nhận giá trị số nguyên trả về (số thông báo phát thành công trong chu kỳ). 4) Truy vấn bảng `Notifications`, `NotificationSchedules`/`NotificationRecipients` và spy SignalR/FCM/SMTP: Kiểm tra `Recipients.IsActive`, nội dung số ngày `day/days`, `EventKey` và số lượt gọi SMTP. 5) Gọi lại `RunOnceAsync` thêm lần nữa trong cùng kỳ/cửa sổ để xác nhận chống gửi trùng (idempotency = 0). |
| 7 | **Dữ liệu để kiểm thử** | Seed: Seed User 2001 (`IsActive=true, Role='MEMBER', SubscriptionEndUtc = utcNow + (86460s)`), SMTP=tắt; Clock: `utcNow = 2026-12-19T10:00:00Z`. |
| 8 | **Kết quả mong đợi** | `RunOnceAsync` trả `1`; `IsActive` giữ `true`, thông báo chứa `'expires in 2 days'`, SMTP gửi `0` mail. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: SubscriptionReminderWorker (ExecuteAsync/RunOnceAsync). Thiết kế test case chi tiết; chưa chạy thực tế. |

### 142. NOT-SCHEDULE-0142 — SubscriptionReminderWorker — Ma trận mốc thời gian (còn 24 giờ 1 phút, delta=86460s, SMTP=bật) [NOT-SCHEDULE-0142]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 142 |
| 2 | **ID/Mã kiểm thử** | NOT-SCHEDULE-0142 |
| 3 | **Tên kiểm thử** | SubscriptionReminderWorker — Ma trận mốc thời gian (còn 24 giờ 1 phút, delta=86460s, SMTP=bật) [NOT-SCHEDULE-0142] |
| 4 | **Mô tả kiểm thử** | Xác minh worker tự động nhắc gia hạn trước 3 ngày và thu hồi trạng thái VIP hết hạn (`SubscriptionReminderWorker`): Ma trận mốc thời gian (còn 24 giờ 1 phút, delta=86460s, SMTP=bật). |
| 5 | **Môi trường kiểm thử** | Môi trường Worker QA cô lập với đồng hồ UTC cố định (`utcNow` truyền trực tiếp vào `RunOnceAsync`); NotificationDbContext riêng, spy SignalR/FCM/SMTP để đếm chính xác số thông báo phát ra theo từng kỳ `yyyyMMdd` / `yyyyMM` và cửa sổ nhắc hạn 3 ngày; không phụ thuộc đồng hồ hệ thống thực. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp lịch/người nhận: Seed User 2001 (`IsActive=true, Role='MEMBER', SubscriptionEndUtc = utcNow + (86460s)`), SMTP=bật. 2) Khởi tạo worker với `IServiceScopeFactory` test và gọi `RunOnceAsync` tại mốc UTC cố định: utcNow = 2026-12-19T10:00:00Z. 3) Ghi nhận giá trị số nguyên trả về (số thông báo phát thành công trong chu kỳ). 4) Truy vấn bảng `Notifications`, `NotificationSchedules`/`NotificationRecipients` và spy SignalR/FCM/SMTP: Kiểm tra `Recipients.IsActive`, nội dung số ngày `day/days`, `EventKey` và số lượt gọi SMTP. 5) Gọi lại `RunOnceAsync` thêm lần nữa trong cùng kỳ/cửa sổ để xác nhận chống gửi trùng (idempotency = 0). |
| 7 | **Dữ liệu để kiểm thử** | Seed: Seed User 2001 (`IsActive=true, Role='MEMBER', SubscriptionEndUtc = utcNow + (86460s)`), SMTP=bật; Clock: `utcNow = 2026-12-19T10:00:00Z`. |
| 8 | **Kết quả mong đợi** | `RunOnceAsync` trả `1`; `IsActive` giữ `true`, thông báo chứa `'expires in 2 days'`, SMTP gửi `1` mail. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: SubscriptionReminderWorker (ExecuteAsync/RunOnceAsync). Thiết kế test case chi tiết; chưa chạy thực tế. |

### 143. NOT-SCHEDULE-0143 — SubscriptionReminderWorker — Ma trận mốc thời gian (còn 36 giờ (1.5 ngày), delta=129600s, SMTP=tắt) [NOT-SCHEDULE-0143]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 143 |
| 2 | **ID/Mã kiểm thử** | NOT-SCHEDULE-0143 |
| 3 | **Tên kiểm thử** | SubscriptionReminderWorker — Ma trận mốc thời gian (còn 36 giờ (1.5 ngày), delta=129600s, SMTP=tắt) [NOT-SCHEDULE-0143] |
| 4 | **Mô tả kiểm thử** | Xác minh worker tự động nhắc gia hạn trước 3 ngày và thu hồi trạng thái VIP hết hạn (`SubscriptionReminderWorker`): Ma trận mốc thời gian (còn 36 giờ (1.5 ngày), delta=129600s, SMTP=tắt). |
| 5 | **Môi trường kiểm thử** | Môi trường Worker QA cô lập với đồng hồ UTC cố định (`utcNow` truyền trực tiếp vào `RunOnceAsync`); NotificationDbContext riêng, spy SignalR/FCM/SMTP để đếm chính xác số thông báo phát ra theo từng kỳ `yyyyMMdd` / `yyyyMM` và cửa sổ nhắc hạn 3 ngày; không phụ thuộc đồng hồ hệ thống thực. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp lịch/người nhận: Seed User 2001 (`IsActive=true, Role='MEMBER', SubscriptionEndUtc = utcNow + (129600s)`), SMTP=tắt. 2) Khởi tạo worker với `IServiceScopeFactory` test và gọi `RunOnceAsync` tại mốc UTC cố định: utcNow = 2026-12-19T10:00:00Z. 3) Ghi nhận giá trị số nguyên trả về (số thông báo phát thành công trong chu kỳ). 4) Truy vấn bảng `Notifications`, `NotificationSchedules`/`NotificationRecipients` và spy SignalR/FCM/SMTP: Kiểm tra `Recipients.IsActive`, nội dung số ngày `day/days`, `EventKey` và số lượt gọi SMTP. 5) Gọi lại `RunOnceAsync` thêm lần nữa trong cùng kỳ/cửa sổ để xác nhận chống gửi trùng (idempotency = 0). |
| 7 | **Dữ liệu để kiểm thử** | Seed: Seed User 2001 (`IsActive=true, Role='MEMBER', SubscriptionEndUtc = utcNow + (129600s)`), SMTP=tắt; Clock: `utcNow = 2026-12-19T10:00:00Z`. |
| 8 | **Kết quả mong đợi** | `RunOnceAsync` trả `1`; `IsActive` giữ `true`, thông báo chứa `'expires in 2 days'`, SMTP gửi `0` mail. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: SubscriptionReminderWorker (ExecuteAsync/RunOnceAsync). Thiết kế test case chi tiết; chưa chạy thực tế. |

### 144. NOT-SCHEDULE-0144 — SubscriptionReminderWorker — Ma trận mốc thời gian (còn 36 giờ (1.5 ngày), delta=129600s, SMTP=bật) [NOT-SCHEDULE-0144]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 144 |
| 2 | **ID/Mã kiểm thử** | NOT-SCHEDULE-0144 |
| 3 | **Tên kiểm thử** | SubscriptionReminderWorker — Ma trận mốc thời gian (còn 36 giờ (1.5 ngày), delta=129600s, SMTP=bật) [NOT-SCHEDULE-0144] |
| 4 | **Mô tả kiểm thử** | Xác minh worker tự động nhắc gia hạn trước 3 ngày và thu hồi trạng thái VIP hết hạn (`SubscriptionReminderWorker`): Ma trận mốc thời gian (còn 36 giờ (1.5 ngày), delta=129600s, SMTP=bật). |
| 5 | **Môi trường kiểm thử** | Môi trường Worker QA cô lập với đồng hồ UTC cố định (`utcNow` truyền trực tiếp vào `RunOnceAsync`); NotificationDbContext riêng, spy SignalR/FCM/SMTP để đếm chính xác số thông báo phát ra theo từng kỳ `yyyyMMdd` / `yyyyMM` và cửa sổ nhắc hạn 3 ngày; không phụ thuộc đồng hồ hệ thống thực. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp lịch/người nhận: Seed User 2001 (`IsActive=true, Role='MEMBER', SubscriptionEndUtc = utcNow + (129600s)`), SMTP=bật. 2) Khởi tạo worker với `IServiceScopeFactory` test và gọi `RunOnceAsync` tại mốc UTC cố định: utcNow = 2026-12-19T10:00:00Z. 3) Ghi nhận giá trị số nguyên trả về (số thông báo phát thành công trong chu kỳ). 4) Truy vấn bảng `Notifications`, `NotificationSchedules`/`NotificationRecipients` và spy SignalR/FCM/SMTP: Kiểm tra `Recipients.IsActive`, nội dung số ngày `day/days`, `EventKey` và số lượt gọi SMTP. 5) Gọi lại `RunOnceAsync` thêm lần nữa trong cùng kỳ/cửa sổ để xác nhận chống gửi trùng (idempotency = 0). |
| 7 | **Dữ liệu để kiểm thử** | Seed: Seed User 2001 (`IsActive=true, Role='MEMBER', SubscriptionEndUtc = utcNow + (129600s)`), SMTP=bật; Clock: `utcNow = 2026-12-19T10:00:00Z`. |
| 8 | **Kết quả mong đợi** | `RunOnceAsync` trả `1`; `IsActive` giữ `true`, thông báo chứa `'expires in 2 days'`, SMTP gửi `1` mail. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: SubscriptionReminderWorker (ExecuteAsync/RunOnceAsync). Thiết kế test case chi tiết; chưa chạy thực tế. |

### 145. NOT-SCHEDULE-0145 — SubscriptionReminderWorker — Ma trận mốc thời gian (còn 47 giờ 59 phút, delta=172740s, SMTP=tắt) [NOT-SCHEDULE-0145]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 145 |
| 2 | **ID/Mã kiểm thử** | NOT-SCHEDULE-0145 |
| 3 | **Tên kiểm thử** | SubscriptionReminderWorker — Ma trận mốc thời gian (còn 47 giờ 59 phút, delta=172740s, SMTP=tắt) [NOT-SCHEDULE-0145] |
| 4 | **Mô tả kiểm thử** | Xác minh worker tự động nhắc gia hạn trước 3 ngày và thu hồi trạng thái VIP hết hạn (`SubscriptionReminderWorker`): Ma trận mốc thời gian (còn 47 giờ 59 phút, delta=172740s, SMTP=tắt). |
| 5 | **Môi trường kiểm thử** | Môi trường Worker QA cô lập với đồng hồ UTC cố định (`utcNow` truyền trực tiếp vào `RunOnceAsync`); NotificationDbContext riêng, spy SignalR/FCM/SMTP để đếm chính xác số thông báo phát ra theo từng kỳ `yyyyMMdd` / `yyyyMM` và cửa sổ nhắc hạn 3 ngày; không phụ thuộc đồng hồ hệ thống thực. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp lịch/người nhận: Seed User 2001 (`IsActive=true, Role='MEMBER', SubscriptionEndUtc = utcNow + (172740s)`), SMTP=tắt. 2) Khởi tạo worker với `IServiceScopeFactory` test và gọi `RunOnceAsync` tại mốc UTC cố định: utcNow = 2026-12-19T10:00:00Z. 3) Ghi nhận giá trị số nguyên trả về (số thông báo phát thành công trong chu kỳ). 4) Truy vấn bảng `Notifications`, `NotificationSchedules`/`NotificationRecipients` và spy SignalR/FCM/SMTP: Kiểm tra `Recipients.IsActive`, nội dung số ngày `day/days`, `EventKey` và số lượt gọi SMTP. 5) Gọi lại `RunOnceAsync` thêm lần nữa trong cùng kỳ/cửa sổ để xác nhận chống gửi trùng (idempotency = 0). |
| 7 | **Dữ liệu để kiểm thử** | Seed: Seed User 2001 (`IsActive=true, Role='MEMBER', SubscriptionEndUtc = utcNow + (172740s)`), SMTP=tắt; Clock: `utcNow = 2026-12-19T10:00:00Z`. |
| 8 | **Kết quả mong đợi** | `RunOnceAsync` trả `1`; `IsActive` giữ `true`, thông báo chứa `'expires in 2 days'`, SMTP gửi `0` mail. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: SubscriptionReminderWorker (ExecuteAsync/RunOnceAsync). Thiết kế test case chi tiết; chưa chạy thực tế. |

### 146. NOT-SCHEDULE-0146 — SubscriptionReminderWorker — Ma trận mốc thời gian (còn 47 giờ 59 phút, delta=172740s, SMTP=bật) [NOT-SCHEDULE-0146]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 146 |
| 2 | **ID/Mã kiểm thử** | NOT-SCHEDULE-0146 |
| 3 | **Tên kiểm thử** | SubscriptionReminderWorker — Ma trận mốc thời gian (còn 47 giờ 59 phút, delta=172740s, SMTP=bật) [NOT-SCHEDULE-0146] |
| 4 | **Mô tả kiểm thử** | Xác minh worker tự động nhắc gia hạn trước 3 ngày và thu hồi trạng thái VIP hết hạn (`SubscriptionReminderWorker`): Ma trận mốc thời gian (còn 47 giờ 59 phút, delta=172740s, SMTP=bật). |
| 5 | **Môi trường kiểm thử** | Môi trường Worker QA cô lập với đồng hồ UTC cố định (`utcNow` truyền trực tiếp vào `RunOnceAsync`); NotificationDbContext riêng, spy SignalR/FCM/SMTP để đếm chính xác số thông báo phát ra theo từng kỳ `yyyyMMdd` / `yyyyMM` và cửa sổ nhắc hạn 3 ngày; không phụ thuộc đồng hồ hệ thống thực. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp lịch/người nhận: Seed User 2001 (`IsActive=true, Role='MEMBER', SubscriptionEndUtc = utcNow + (172740s)`), SMTP=bật. 2) Khởi tạo worker với `IServiceScopeFactory` test và gọi `RunOnceAsync` tại mốc UTC cố định: utcNow = 2026-12-19T10:00:00Z. 3) Ghi nhận giá trị số nguyên trả về (số thông báo phát thành công trong chu kỳ). 4) Truy vấn bảng `Notifications`, `NotificationSchedules`/`NotificationRecipients` và spy SignalR/FCM/SMTP: Kiểm tra `Recipients.IsActive`, nội dung số ngày `day/days`, `EventKey` và số lượt gọi SMTP. 5) Gọi lại `RunOnceAsync` thêm lần nữa trong cùng kỳ/cửa sổ để xác nhận chống gửi trùng (idempotency = 0). |
| 7 | **Dữ liệu để kiểm thử** | Seed: Seed User 2001 (`IsActive=true, Role='MEMBER', SubscriptionEndUtc = utcNow + (172740s)`), SMTP=bật; Clock: `utcNow = 2026-12-19T10:00:00Z`. |
| 8 | **Kết quả mong đợi** | `RunOnceAsync` trả `1`; `IsActive` giữ `true`, thông báo chứa `'expires in 2 days'`, SMTP gửi `1` mail. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: SubscriptionReminderWorker (ExecuteAsync/RunOnceAsync). Thiết kế test case chi tiết; chưa chạy thực tế. |

### 147. NOT-SCHEDULE-0147 — SubscriptionReminderWorker — Ma trận mốc thời gian (còn 48 giờ 1 phút, delta=172860s, SMTP=tắt) [NOT-SCHEDULE-0147]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 147 |
| 2 | **ID/Mã kiểm thử** | NOT-SCHEDULE-0147 |
| 3 | **Tên kiểm thử** | SubscriptionReminderWorker — Ma trận mốc thời gian (còn 48 giờ 1 phút, delta=172860s, SMTP=tắt) [NOT-SCHEDULE-0147] |
| 4 | **Mô tả kiểm thử** | Xác minh worker tự động nhắc gia hạn trước 3 ngày và thu hồi trạng thái VIP hết hạn (`SubscriptionReminderWorker`): Ma trận mốc thời gian (còn 48 giờ 1 phút, delta=172860s, SMTP=tắt). |
| 5 | **Môi trường kiểm thử** | Môi trường Worker QA cô lập với đồng hồ UTC cố định (`utcNow` truyền trực tiếp vào `RunOnceAsync`); NotificationDbContext riêng, spy SignalR/FCM/SMTP để đếm chính xác số thông báo phát ra theo từng kỳ `yyyyMMdd` / `yyyyMM` và cửa sổ nhắc hạn 3 ngày; không phụ thuộc đồng hồ hệ thống thực. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp lịch/người nhận: Seed User 2001 (`IsActive=true, Role='MEMBER', SubscriptionEndUtc = utcNow + (172860s)`), SMTP=tắt. 2) Khởi tạo worker với `IServiceScopeFactory` test và gọi `RunOnceAsync` tại mốc UTC cố định: utcNow = 2026-12-19T10:00:00Z. 3) Ghi nhận giá trị số nguyên trả về (số thông báo phát thành công trong chu kỳ). 4) Truy vấn bảng `Notifications`, `NotificationSchedules`/`NotificationRecipients` và spy SignalR/FCM/SMTP: Kiểm tra `Recipients.IsActive`, nội dung số ngày `day/days`, `EventKey` và số lượt gọi SMTP. 5) Gọi lại `RunOnceAsync` thêm lần nữa trong cùng kỳ/cửa sổ để xác nhận chống gửi trùng (idempotency = 0). |
| 7 | **Dữ liệu để kiểm thử** | Seed: Seed User 2001 (`IsActive=true, Role='MEMBER', SubscriptionEndUtc = utcNow + (172860s)`), SMTP=tắt; Clock: `utcNow = 2026-12-19T10:00:00Z`. |
| 8 | **Kết quả mong đợi** | `RunOnceAsync` trả `1`; `IsActive` giữ `true`, thông báo chứa `'expires in 3 days'`, SMTP gửi `0` mail. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: SubscriptionReminderWorker (ExecuteAsync/RunOnceAsync). Thiết kế test case chi tiết; chưa chạy thực tế. |

### 148. NOT-SCHEDULE-0148 — SubscriptionReminderWorker — Ma trận mốc thời gian (còn 48 giờ 1 phút, delta=172860s, SMTP=bật) [NOT-SCHEDULE-0148]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 148 |
| 2 | **ID/Mã kiểm thử** | NOT-SCHEDULE-0148 |
| 3 | **Tên kiểm thử** | SubscriptionReminderWorker — Ma trận mốc thời gian (còn 48 giờ 1 phút, delta=172860s, SMTP=bật) [NOT-SCHEDULE-0148] |
| 4 | **Mô tả kiểm thử** | Xác minh worker tự động nhắc gia hạn trước 3 ngày và thu hồi trạng thái VIP hết hạn (`SubscriptionReminderWorker`): Ma trận mốc thời gian (còn 48 giờ 1 phút, delta=172860s, SMTP=bật). |
| 5 | **Môi trường kiểm thử** | Môi trường Worker QA cô lập với đồng hồ UTC cố định (`utcNow` truyền trực tiếp vào `RunOnceAsync`); NotificationDbContext riêng, spy SignalR/FCM/SMTP để đếm chính xác số thông báo phát ra theo từng kỳ `yyyyMMdd` / `yyyyMM` và cửa sổ nhắc hạn 3 ngày; không phụ thuộc đồng hồ hệ thống thực. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp lịch/người nhận: Seed User 2001 (`IsActive=true, Role='MEMBER', SubscriptionEndUtc = utcNow + (172860s)`), SMTP=bật. 2) Khởi tạo worker với `IServiceScopeFactory` test và gọi `RunOnceAsync` tại mốc UTC cố định: utcNow = 2026-12-19T10:00:00Z. 3) Ghi nhận giá trị số nguyên trả về (số thông báo phát thành công trong chu kỳ). 4) Truy vấn bảng `Notifications`, `NotificationSchedules`/`NotificationRecipients` và spy SignalR/FCM/SMTP: Kiểm tra `Recipients.IsActive`, nội dung số ngày `day/days`, `EventKey` và số lượt gọi SMTP. 5) Gọi lại `RunOnceAsync` thêm lần nữa trong cùng kỳ/cửa sổ để xác nhận chống gửi trùng (idempotency = 0). |
| 7 | **Dữ liệu để kiểm thử** | Seed: Seed User 2001 (`IsActive=true, Role='MEMBER', SubscriptionEndUtc = utcNow + (172860s)`), SMTP=bật; Clock: `utcNow = 2026-12-19T10:00:00Z`. |
| 8 | **Kết quả mong đợi** | `RunOnceAsync` trả `1`; `IsActive` giữ `true`, thông báo chứa `'expires in 3 days'`, SMTP gửi `1` mail. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: SubscriptionReminderWorker (ExecuteAsync/RunOnceAsync). Thiết kế test case chi tiết; chưa chạy thực tế. |

### 149. NOT-SCHEDULE-0149 — SubscriptionReminderWorker — Ma trận mốc thời gian (còn 60 giờ (2.5 ngày), delta=216000s, SMTP=tắt) [NOT-SCHEDULE-0149]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 149 |
| 2 | **ID/Mã kiểm thử** | NOT-SCHEDULE-0149 |
| 3 | **Tên kiểm thử** | SubscriptionReminderWorker — Ma trận mốc thời gian (còn 60 giờ (2.5 ngày), delta=216000s, SMTP=tắt) [NOT-SCHEDULE-0149] |
| 4 | **Mô tả kiểm thử** | Xác minh worker tự động nhắc gia hạn trước 3 ngày và thu hồi trạng thái VIP hết hạn (`SubscriptionReminderWorker`): Ma trận mốc thời gian (còn 60 giờ (2.5 ngày), delta=216000s, SMTP=tắt). |
| 5 | **Môi trường kiểm thử** | Môi trường Worker QA cô lập với đồng hồ UTC cố định (`utcNow` truyền trực tiếp vào `RunOnceAsync`); NotificationDbContext riêng, spy SignalR/FCM/SMTP để đếm chính xác số thông báo phát ra theo từng kỳ `yyyyMMdd` / `yyyyMM` và cửa sổ nhắc hạn 3 ngày; không phụ thuộc đồng hồ hệ thống thực. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp lịch/người nhận: Seed User 2001 (`IsActive=true, Role='MEMBER', SubscriptionEndUtc = utcNow + (216000s)`), SMTP=tắt. 2) Khởi tạo worker với `IServiceScopeFactory` test và gọi `RunOnceAsync` tại mốc UTC cố định: utcNow = 2026-12-19T10:00:00Z. 3) Ghi nhận giá trị số nguyên trả về (số thông báo phát thành công trong chu kỳ). 4) Truy vấn bảng `Notifications`, `NotificationSchedules`/`NotificationRecipients` và spy SignalR/FCM/SMTP: Kiểm tra `Recipients.IsActive`, nội dung số ngày `day/days`, `EventKey` và số lượt gọi SMTP. 5) Gọi lại `RunOnceAsync` thêm lần nữa trong cùng kỳ/cửa sổ để xác nhận chống gửi trùng (idempotency = 0). |
| 7 | **Dữ liệu để kiểm thử** | Seed: Seed User 2001 (`IsActive=true, Role='MEMBER', SubscriptionEndUtc = utcNow + (216000s)`), SMTP=tắt; Clock: `utcNow = 2026-12-19T10:00:00Z`. |
| 8 | **Kết quả mong đợi** | `RunOnceAsync` trả `1`; `IsActive` giữ `true`, thông báo chứa `'expires in 3 days'`, SMTP gửi `0` mail. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: SubscriptionReminderWorker (ExecuteAsync/RunOnceAsync). Thiết kế test case chi tiết; chưa chạy thực tế. |

### 150. NOT-SCHEDULE-0150 — SubscriptionReminderWorker — Ma trận mốc thời gian (còn 60 giờ (2.5 ngày), delta=216000s, SMTP=bật) [NOT-SCHEDULE-0150]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 150 |
| 2 | **ID/Mã kiểm thử** | NOT-SCHEDULE-0150 |
| 3 | **Tên kiểm thử** | SubscriptionReminderWorker — Ma trận mốc thời gian (còn 60 giờ (2.5 ngày), delta=216000s, SMTP=bật) [NOT-SCHEDULE-0150] |
| 4 | **Mô tả kiểm thử** | Xác minh worker tự động nhắc gia hạn trước 3 ngày và thu hồi trạng thái VIP hết hạn (`SubscriptionReminderWorker`): Ma trận mốc thời gian (còn 60 giờ (2.5 ngày), delta=216000s, SMTP=bật). |
| 5 | **Môi trường kiểm thử** | Môi trường Worker QA cô lập với đồng hồ UTC cố định (`utcNow` truyền trực tiếp vào `RunOnceAsync`); NotificationDbContext riêng, spy SignalR/FCM/SMTP để đếm chính xác số thông báo phát ra theo từng kỳ `yyyyMMdd` / `yyyyMM` và cửa sổ nhắc hạn 3 ngày; không phụ thuộc đồng hồ hệ thống thực. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp lịch/người nhận: Seed User 2001 (`IsActive=true, Role='MEMBER', SubscriptionEndUtc = utcNow + (216000s)`), SMTP=bật. 2) Khởi tạo worker với `IServiceScopeFactory` test và gọi `RunOnceAsync` tại mốc UTC cố định: utcNow = 2026-12-19T10:00:00Z. 3) Ghi nhận giá trị số nguyên trả về (số thông báo phát thành công trong chu kỳ). 4) Truy vấn bảng `Notifications`, `NotificationSchedules`/`NotificationRecipients` và spy SignalR/FCM/SMTP: Kiểm tra `Recipients.IsActive`, nội dung số ngày `day/days`, `EventKey` và số lượt gọi SMTP. 5) Gọi lại `RunOnceAsync` thêm lần nữa trong cùng kỳ/cửa sổ để xác nhận chống gửi trùng (idempotency = 0). |
| 7 | **Dữ liệu để kiểm thử** | Seed: Seed User 2001 (`IsActive=true, Role='MEMBER', SubscriptionEndUtc = utcNow + (216000s)`), SMTP=bật; Clock: `utcNow = 2026-12-19T10:00:00Z`. |
| 8 | **Kết quả mong đợi** | `RunOnceAsync` trả `1`; `IsActive` giữ `true`, thông báo chứa `'expires in 3 days'`, SMTP gửi `1` mail. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: SubscriptionReminderWorker (ExecuteAsync/RunOnceAsync). Thiết kế test case chi tiết; chưa chạy thực tế. |

### 151. NOT-SCHEDULE-0151 — SubscriptionReminderWorker — Ma trận mốc thời gian (còn 71 giờ 59 phút, delta=259140s, SMTP=tắt) [NOT-SCHEDULE-0151]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 151 |
| 2 | **ID/Mã kiểm thử** | NOT-SCHEDULE-0151 |
| 3 | **Tên kiểm thử** | SubscriptionReminderWorker — Ma trận mốc thời gian (còn 71 giờ 59 phút, delta=259140s, SMTP=tắt) [NOT-SCHEDULE-0151] |
| 4 | **Mô tả kiểm thử** | Xác minh worker tự động nhắc gia hạn trước 3 ngày và thu hồi trạng thái VIP hết hạn (`SubscriptionReminderWorker`): Ma trận mốc thời gian (còn 71 giờ 59 phút, delta=259140s, SMTP=tắt). |
| 5 | **Môi trường kiểm thử** | Môi trường Worker QA cô lập với đồng hồ UTC cố định (`utcNow` truyền trực tiếp vào `RunOnceAsync`); NotificationDbContext riêng, spy SignalR/FCM/SMTP để đếm chính xác số thông báo phát ra theo từng kỳ `yyyyMMdd` / `yyyyMM` và cửa sổ nhắc hạn 3 ngày; không phụ thuộc đồng hồ hệ thống thực. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp lịch/người nhận: Seed User 2001 (`IsActive=true, Role='MEMBER', SubscriptionEndUtc = utcNow + (259140s)`), SMTP=tắt. 2) Khởi tạo worker với `IServiceScopeFactory` test và gọi `RunOnceAsync` tại mốc UTC cố định: utcNow = 2026-12-19T10:00:00Z. 3) Ghi nhận giá trị số nguyên trả về (số thông báo phát thành công trong chu kỳ). 4) Truy vấn bảng `Notifications`, `NotificationSchedules`/`NotificationRecipients` và spy SignalR/FCM/SMTP: Kiểm tra `Recipients.IsActive`, nội dung số ngày `day/days`, `EventKey` và số lượt gọi SMTP. 5) Gọi lại `RunOnceAsync` thêm lần nữa trong cùng kỳ/cửa sổ để xác nhận chống gửi trùng (idempotency = 0). |
| 7 | **Dữ liệu để kiểm thử** | Seed: Seed User 2001 (`IsActive=true, Role='MEMBER', SubscriptionEndUtc = utcNow + (259140s)`), SMTP=tắt; Clock: `utcNow = 2026-12-19T10:00:00Z`. |
| 8 | **Kết quả mong đợi** | `RunOnceAsync` trả `1`; `IsActive` giữ `true`, thông báo chứa `'expires in 3 days'`, SMTP gửi `0` mail. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: SubscriptionReminderWorker (ExecuteAsync/RunOnceAsync). Thiết kế test case chi tiết; chưa chạy thực tế. |

### 152. NOT-SCHEDULE-0152 — SubscriptionReminderWorker — Ma trận mốc thời gian (còn 71 giờ 59 phút, delta=259140s, SMTP=bật) [NOT-SCHEDULE-0152]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 152 |
| 2 | **ID/Mã kiểm thử** | NOT-SCHEDULE-0152 |
| 3 | **Tên kiểm thử** | SubscriptionReminderWorker — Ma trận mốc thời gian (còn 71 giờ 59 phút, delta=259140s, SMTP=bật) [NOT-SCHEDULE-0152] |
| 4 | **Mô tả kiểm thử** | Xác minh worker tự động nhắc gia hạn trước 3 ngày và thu hồi trạng thái VIP hết hạn (`SubscriptionReminderWorker`): Ma trận mốc thời gian (còn 71 giờ 59 phút, delta=259140s, SMTP=bật). |
| 5 | **Môi trường kiểm thử** | Môi trường Worker QA cô lập với đồng hồ UTC cố định (`utcNow` truyền trực tiếp vào `RunOnceAsync`); NotificationDbContext riêng, spy SignalR/FCM/SMTP để đếm chính xác số thông báo phát ra theo từng kỳ `yyyyMMdd` / `yyyyMM` và cửa sổ nhắc hạn 3 ngày; không phụ thuộc đồng hồ hệ thống thực. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp lịch/người nhận: Seed User 2001 (`IsActive=true, Role='MEMBER', SubscriptionEndUtc = utcNow + (259140s)`), SMTP=bật. 2) Khởi tạo worker với `IServiceScopeFactory` test và gọi `RunOnceAsync` tại mốc UTC cố định: utcNow = 2026-12-19T10:00:00Z. 3) Ghi nhận giá trị số nguyên trả về (số thông báo phát thành công trong chu kỳ). 4) Truy vấn bảng `Notifications`, `NotificationSchedules`/`NotificationRecipients` và spy SignalR/FCM/SMTP: Kiểm tra `Recipients.IsActive`, nội dung số ngày `day/days`, `EventKey` và số lượt gọi SMTP. 5) Gọi lại `RunOnceAsync` thêm lần nữa trong cùng kỳ/cửa sổ để xác nhận chống gửi trùng (idempotency = 0). |
| 7 | **Dữ liệu để kiểm thử** | Seed: Seed User 2001 (`IsActive=true, Role='MEMBER', SubscriptionEndUtc = utcNow + (259140s)`), SMTP=bật; Clock: `utcNow = 2026-12-19T10:00:00Z`. |
| 8 | **Kết quả mong đợi** | `RunOnceAsync` trả `1`; `IsActive` giữ `true`, thông báo chứa `'expires in 3 days'`, SMTP gửi `1` mail. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: SubscriptionReminderWorker (ExecuteAsync/RunOnceAsync). Thiết kế test case chi tiết; chưa chạy thực tế. |

### 153. NOT-SCHEDULE-0153 — SubscriptionReminderWorker — Ma trận mốc thời gian (còn 72 giờ 1 phút (ngoài cửa sổ nhắc), delta=259260s, SMTP=tắt) [NOT-SCHEDULE-0153]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 153 |
| 2 | **ID/Mã kiểm thử** | NOT-SCHEDULE-0153 |
| 3 | **Tên kiểm thử** | SubscriptionReminderWorker — Ma trận mốc thời gian (còn 72 giờ 1 phút (ngoài cửa sổ nhắc), delta=259260s, SMTP=tắt) [NOT-SCHEDULE-0153] |
| 4 | **Mô tả kiểm thử** | Xác minh worker tự động nhắc gia hạn trước 3 ngày và thu hồi trạng thái VIP hết hạn (`SubscriptionReminderWorker`): Ma trận mốc thời gian (còn 72 giờ 1 phút (ngoài cửa sổ nhắc), delta=259260s, SMTP=tắt). |
| 5 | **Môi trường kiểm thử** | Môi trường Worker QA cô lập với đồng hồ UTC cố định (`utcNow` truyền trực tiếp vào `RunOnceAsync`); NotificationDbContext riêng, spy SignalR/FCM/SMTP để đếm chính xác số thông báo phát ra theo từng kỳ `yyyyMMdd` / `yyyyMM` và cửa sổ nhắc hạn 3 ngày; không phụ thuộc đồng hồ hệ thống thực. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp lịch/người nhận: Seed User 2001 (`IsActive=true, Role='MEMBER', SubscriptionEndUtc = utcNow + (259260s)`), SMTP=tắt. 2) Khởi tạo worker với `IServiceScopeFactory` test và gọi `RunOnceAsync` tại mốc UTC cố định: utcNow = 2026-12-19T10:00:00Z. 3) Ghi nhận giá trị số nguyên trả về (số thông báo phát thành công trong chu kỳ). 4) Truy vấn bảng `Notifications`, `NotificationSchedules`/`NotificationRecipients` và spy SignalR/FCM/SMTP: Kiểm tra `Recipients.IsActive`, nội dung số ngày `day/days`, `EventKey` và số lượt gọi SMTP. 5) Gọi lại `RunOnceAsync` thêm lần nữa trong cùng kỳ/cửa sổ để xác nhận chống gửi trùng (idempotency = 0). |
| 7 | **Dữ liệu để kiểm thử** | Seed: Seed User 2001 (`IsActive=true, Role='MEMBER', SubscriptionEndUtc = utcNow + (259260s)`), SMTP=tắt; Clock: `utcNow = 2026-12-19T10:00:00Z`. |
| 8 | **Kết quả mong đợi** | `RunOnceAsync` trả `0`; `IsActive` giữ nguyên `true`, 0 thông báo in-app, 0 email. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: SubscriptionReminderWorker (ExecuteAsync/RunOnceAsync). Thiết kế test case chi tiết; chưa chạy thực tế. |

### 154. NOT-SCHEDULE-0154 — SubscriptionReminderWorker — Ma trận mốc thời gian (còn 72 giờ 1 phút (ngoài cửa sổ nhắc), delta=259260s, SMTP=bật) [NOT-SCHEDULE-0154]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 154 |
| 2 | **ID/Mã kiểm thử** | NOT-SCHEDULE-0154 |
| 3 | **Tên kiểm thử** | SubscriptionReminderWorker — Ma trận mốc thời gian (còn 72 giờ 1 phút (ngoài cửa sổ nhắc), delta=259260s, SMTP=bật) [NOT-SCHEDULE-0154] |
| 4 | **Mô tả kiểm thử** | Xác minh worker tự động nhắc gia hạn trước 3 ngày và thu hồi trạng thái VIP hết hạn (`SubscriptionReminderWorker`): Ma trận mốc thời gian (còn 72 giờ 1 phút (ngoài cửa sổ nhắc), delta=259260s, SMTP=bật). |
| 5 | **Môi trường kiểm thử** | Môi trường Worker QA cô lập với đồng hồ UTC cố định (`utcNow` truyền trực tiếp vào `RunOnceAsync`); NotificationDbContext riêng, spy SignalR/FCM/SMTP để đếm chính xác số thông báo phát ra theo từng kỳ `yyyyMMdd` / `yyyyMM` và cửa sổ nhắc hạn 3 ngày; không phụ thuộc đồng hồ hệ thống thực. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp lịch/người nhận: Seed User 2001 (`IsActive=true, Role='MEMBER', SubscriptionEndUtc = utcNow + (259260s)`), SMTP=bật. 2) Khởi tạo worker với `IServiceScopeFactory` test và gọi `RunOnceAsync` tại mốc UTC cố định: utcNow = 2026-12-19T10:00:00Z. 3) Ghi nhận giá trị số nguyên trả về (số thông báo phát thành công trong chu kỳ). 4) Truy vấn bảng `Notifications`, `NotificationSchedules`/`NotificationRecipients` và spy SignalR/FCM/SMTP: Kiểm tra `Recipients.IsActive`, nội dung số ngày `day/days`, `EventKey` và số lượt gọi SMTP. 5) Gọi lại `RunOnceAsync` thêm lần nữa trong cùng kỳ/cửa sổ để xác nhận chống gửi trùng (idempotency = 0). |
| 7 | **Dữ liệu để kiểm thử** | Seed: Seed User 2001 (`IsActive=true, Role='MEMBER', SubscriptionEndUtc = utcNow + (259260s)`), SMTP=bật; Clock: `utcNow = 2026-12-19T10:00:00Z`. |
| 8 | **Kết quả mong đợi** | `RunOnceAsync` trả `0`; `IsActive` giữ nguyên `true`, 0 thông báo in-app, 0 email. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: SubscriptionReminderWorker (ExecuteAsync/RunOnceAsync). Thiết kế test case chi tiết; chưa chạy thực tế. |

### 155. NOT-SCHEDULE-0155 — SubscriptionReminderWorker — Ma trận mốc thời gian (còn 4 ngày, delta=345600s, SMTP=tắt) [NOT-SCHEDULE-0155]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 155 |
| 2 | **ID/Mã kiểm thử** | NOT-SCHEDULE-0155 |
| 3 | **Tên kiểm thử** | SubscriptionReminderWorker — Ma trận mốc thời gian (còn 4 ngày, delta=345600s, SMTP=tắt) [NOT-SCHEDULE-0155] |
| 4 | **Mô tả kiểm thử** | Xác minh worker tự động nhắc gia hạn trước 3 ngày và thu hồi trạng thái VIP hết hạn (`SubscriptionReminderWorker`): Ma trận mốc thời gian (còn 4 ngày, delta=345600s, SMTP=tắt). |
| 5 | **Môi trường kiểm thử** | Môi trường Worker QA cô lập với đồng hồ UTC cố định (`utcNow` truyền trực tiếp vào `RunOnceAsync`); NotificationDbContext riêng, spy SignalR/FCM/SMTP để đếm chính xác số thông báo phát ra theo từng kỳ `yyyyMMdd` / `yyyyMM` và cửa sổ nhắc hạn 3 ngày; không phụ thuộc đồng hồ hệ thống thực. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp lịch/người nhận: Seed User 2001 (`IsActive=true, Role='MEMBER', SubscriptionEndUtc = utcNow + (345600s)`), SMTP=tắt. 2) Khởi tạo worker với `IServiceScopeFactory` test và gọi `RunOnceAsync` tại mốc UTC cố định: utcNow = 2026-12-19T10:00:00Z. 3) Ghi nhận giá trị số nguyên trả về (số thông báo phát thành công trong chu kỳ). 4) Truy vấn bảng `Notifications`, `NotificationSchedules`/`NotificationRecipients` và spy SignalR/FCM/SMTP: Kiểm tra `Recipients.IsActive`, nội dung số ngày `day/days`, `EventKey` và số lượt gọi SMTP. 5) Gọi lại `RunOnceAsync` thêm lần nữa trong cùng kỳ/cửa sổ để xác nhận chống gửi trùng (idempotency = 0). |
| 7 | **Dữ liệu để kiểm thử** | Seed: Seed User 2001 (`IsActive=true, Role='MEMBER', SubscriptionEndUtc = utcNow + (345600s)`), SMTP=tắt; Clock: `utcNow = 2026-12-19T10:00:00Z`. |
| 8 | **Kết quả mong đợi** | `RunOnceAsync` trả `0`; `IsActive` giữ nguyên `true`, 0 thông báo in-app, 0 email. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: SubscriptionReminderWorker (ExecuteAsync/RunOnceAsync). Thiết kế test case chi tiết; chưa chạy thực tế. |

### 156. NOT-SCHEDULE-0156 — SubscriptionReminderWorker — Ma trận mốc thời gian (còn 4 ngày, delta=345600s, SMTP=bật) [NOT-SCHEDULE-0156]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 156 |
| 2 | **ID/Mã kiểm thử** | NOT-SCHEDULE-0156 |
| 3 | **Tên kiểm thử** | SubscriptionReminderWorker — Ma trận mốc thời gian (còn 4 ngày, delta=345600s, SMTP=bật) [NOT-SCHEDULE-0156] |
| 4 | **Mô tả kiểm thử** | Xác minh worker tự động nhắc gia hạn trước 3 ngày và thu hồi trạng thái VIP hết hạn (`SubscriptionReminderWorker`): Ma trận mốc thời gian (còn 4 ngày, delta=345600s, SMTP=bật). |
| 5 | **Môi trường kiểm thử** | Môi trường Worker QA cô lập với đồng hồ UTC cố định (`utcNow` truyền trực tiếp vào `RunOnceAsync`); NotificationDbContext riêng, spy SignalR/FCM/SMTP để đếm chính xác số thông báo phát ra theo từng kỳ `yyyyMMdd` / `yyyyMM` và cửa sổ nhắc hạn 3 ngày; không phụ thuộc đồng hồ hệ thống thực. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp lịch/người nhận: Seed User 2001 (`IsActive=true, Role='MEMBER', SubscriptionEndUtc = utcNow + (345600s)`), SMTP=bật. 2) Khởi tạo worker với `IServiceScopeFactory` test và gọi `RunOnceAsync` tại mốc UTC cố định: utcNow = 2026-12-19T10:00:00Z. 3) Ghi nhận giá trị số nguyên trả về (số thông báo phát thành công trong chu kỳ). 4) Truy vấn bảng `Notifications`, `NotificationSchedules`/`NotificationRecipients` và spy SignalR/FCM/SMTP: Kiểm tra `Recipients.IsActive`, nội dung số ngày `day/days`, `EventKey` và số lượt gọi SMTP. 5) Gọi lại `RunOnceAsync` thêm lần nữa trong cùng kỳ/cửa sổ để xác nhận chống gửi trùng (idempotency = 0). |
| 7 | **Dữ liệu để kiểm thử** | Seed: Seed User 2001 (`IsActive=true, Role='MEMBER', SubscriptionEndUtc = utcNow + (345600s)`), SMTP=bật; Clock: `utcNow = 2026-12-19T10:00:00Z`. |
| 8 | **Kết quả mong đợi** | `RunOnceAsync` trả `0`; `IsActive` giữ nguyên `true`, 0 thông báo in-app, 0 email. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: SubscriptionReminderWorker (ExecuteAsync/RunOnceAsync). Thiết kế test case chi tiết; chưa chạy thực tế. |

### 157. NOT-SCHEDULE-0157 — SubscriptionReminderWorker — Ma trận mốc thời gian (còn 15 ngày, delta=1296000s, SMTP=tắt) [NOT-SCHEDULE-0157]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 157 |
| 2 | **ID/Mã kiểm thử** | NOT-SCHEDULE-0157 |
| 3 | **Tên kiểm thử** | SubscriptionReminderWorker — Ma trận mốc thời gian (còn 15 ngày, delta=1296000s, SMTP=tắt) [NOT-SCHEDULE-0157] |
| 4 | **Mô tả kiểm thử** | Xác minh worker tự động nhắc gia hạn trước 3 ngày và thu hồi trạng thái VIP hết hạn (`SubscriptionReminderWorker`): Ma trận mốc thời gian (còn 15 ngày, delta=1296000s, SMTP=tắt). |
| 5 | **Môi trường kiểm thử** | Môi trường Worker QA cô lập với đồng hồ UTC cố định (`utcNow` truyền trực tiếp vào `RunOnceAsync`); NotificationDbContext riêng, spy SignalR/FCM/SMTP để đếm chính xác số thông báo phát ra theo từng kỳ `yyyyMMdd` / `yyyyMM` và cửa sổ nhắc hạn 3 ngày; không phụ thuộc đồng hồ hệ thống thực. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp lịch/người nhận: Seed User 2001 (`IsActive=true, Role='MEMBER', SubscriptionEndUtc = utcNow + (1296000s)`), SMTP=tắt. 2) Khởi tạo worker với `IServiceScopeFactory` test và gọi `RunOnceAsync` tại mốc UTC cố định: utcNow = 2026-12-19T10:00:00Z. 3) Ghi nhận giá trị số nguyên trả về (số thông báo phát thành công trong chu kỳ). 4) Truy vấn bảng `Notifications`, `NotificationSchedules`/`NotificationRecipients` và spy SignalR/FCM/SMTP: Kiểm tra `Recipients.IsActive`, nội dung số ngày `day/days`, `EventKey` và số lượt gọi SMTP. 5) Gọi lại `RunOnceAsync` thêm lần nữa trong cùng kỳ/cửa sổ để xác nhận chống gửi trùng (idempotency = 0). |
| 7 | **Dữ liệu để kiểm thử** | Seed: Seed User 2001 (`IsActive=true, Role='MEMBER', SubscriptionEndUtc = utcNow + (1296000s)`), SMTP=tắt; Clock: `utcNow = 2026-12-19T10:00:00Z`. |
| 8 | **Kết quả mong đợi** | `RunOnceAsync` trả `0`; `IsActive` giữ nguyên `true`, 0 thông báo in-app, 0 email. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: SubscriptionReminderWorker (ExecuteAsync/RunOnceAsync). Thiết kế test case chi tiết; chưa chạy thực tế. |

### 158. NOT-SCHEDULE-0158 — SubscriptionReminderWorker — Ma trận mốc thời gian (còn 15 ngày, delta=1296000s, SMTP=bật) [NOT-SCHEDULE-0158]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 158 |
| 2 | **ID/Mã kiểm thử** | NOT-SCHEDULE-0158 |
| 3 | **Tên kiểm thử** | SubscriptionReminderWorker — Ma trận mốc thời gian (còn 15 ngày, delta=1296000s, SMTP=bật) [NOT-SCHEDULE-0158] |
| 4 | **Mô tả kiểm thử** | Xác minh worker tự động nhắc gia hạn trước 3 ngày và thu hồi trạng thái VIP hết hạn (`SubscriptionReminderWorker`): Ma trận mốc thời gian (còn 15 ngày, delta=1296000s, SMTP=bật). |
| 5 | **Môi trường kiểm thử** | Môi trường Worker QA cô lập với đồng hồ UTC cố định (`utcNow` truyền trực tiếp vào `RunOnceAsync`); NotificationDbContext riêng, spy SignalR/FCM/SMTP để đếm chính xác số thông báo phát ra theo từng kỳ `yyyyMMdd` / `yyyyMM` và cửa sổ nhắc hạn 3 ngày; không phụ thuộc đồng hồ hệ thống thực. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp lịch/người nhận: Seed User 2001 (`IsActive=true, Role='MEMBER', SubscriptionEndUtc = utcNow + (1296000s)`), SMTP=bật. 2) Khởi tạo worker với `IServiceScopeFactory` test và gọi `RunOnceAsync` tại mốc UTC cố định: utcNow = 2026-12-19T10:00:00Z. 3) Ghi nhận giá trị số nguyên trả về (số thông báo phát thành công trong chu kỳ). 4) Truy vấn bảng `Notifications`, `NotificationSchedules`/`NotificationRecipients` và spy SignalR/FCM/SMTP: Kiểm tra `Recipients.IsActive`, nội dung số ngày `day/days`, `EventKey` và số lượt gọi SMTP. 5) Gọi lại `RunOnceAsync` thêm lần nữa trong cùng kỳ/cửa sổ để xác nhận chống gửi trùng (idempotency = 0). |
| 7 | **Dữ liệu để kiểm thử** | Seed: Seed User 2001 (`IsActive=true, Role='MEMBER', SubscriptionEndUtc = utcNow + (1296000s)`), SMTP=bật; Clock: `utcNow = 2026-12-19T10:00:00Z`. |
| 8 | **Kết quả mong đợi** | `RunOnceAsync` trả `0`; `IsActive` giữ nguyên `true`, 0 thông báo in-app, 0 email. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: SubscriptionReminderWorker (ExecuteAsync/RunOnceAsync). Thiết kế test case chi tiết; chưa chạy thực tế. |

### 159. NOT-SCHEDULE-0159 — SubscriptionReminderWorker — Ma trận mốc thời gian (còn 365 ngày (gói năm mới mua), delta=31536000s, SMTP=tắt) [NOT-SCHEDULE-0159]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 159 |
| 2 | **ID/Mã kiểm thử** | NOT-SCHEDULE-0159 |
| 3 | **Tên kiểm thử** | SubscriptionReminderWorker — Ma trận mốc thời gian (còn 365 ngày (gói năm mới mua), delta=31536000s, SMTP=tắt) [NOT-SCHEDULE-0159] |
| 4 | **Mô tả kiểm thử** | Xác minh worker tự động nhắc gia hạn trước 3 ngày và thu hồi trạng thái VIP hết hạn (`SubscriptionReminderWorker`): Ma trận mốc thời gian (còn 365 ngày (gói năm mới mua), delta=31536000s, SMTP=tắt). |
| 5 | **Môi trường kiểm thử** | Môi trường Worker QA cô lập với đồng hồ UTC cố định (`utcNow` truyền trực tiếp vào `RunOnceAsync`); NotificationDbContext riêng, spy SignalR/FCM/SMTP để đếm chính xác số thông báo phát ra theo từng kỳ `yyyyMMdd` / `yyyyMM` và cửa sổ nhắc hạn 3 ngày; không phụ thuộc đồng hồ hệ thống thực. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp lịch/người nhận: Seed User 2001 (`IsActive=true, Role='MEMBER', SubscriptionEndUtc = utcNow + (31536000s)`), SMTP=tắt. 2) Khởi tạo worker với `IServiceScopeFactory` test và gọi `RunOnceAsync` tại mốc UTC cố định: utcNow = 2026-12-19T10:00:00Z. 3) Ghi nhận giá trị số nguyên trả về (số thông báo phát thành công trong chu kỳ). 4) Truy vấn bảng `Notifications`, `NotificationSchedules`/`NotificationRecipients` và spy SignalR/FCM/SMTP: Kiểm tra `Recipients.IsActive`, nội dung số ngày `day/days`, `EventKey` và số lượt gọi SMTP. 5) Gọi lại `RunOnceAsync` thêm lần nữa trong cùng kỳ/cửa sổ để xác nhận chống gửi trùng (idempotency = 0). |
| 7 | **Dữ liệu để kiểm thử** | Seed: Seed User 2001 (`IsActive=true, Role='MEMBER', SubscriptionEndUtc = utcNow + (31536000s)`), SMTP=tắt; Clock: `utcNow = 2026-12-19T10:00:00Z`. |
| 8 | **Kết quả mong đợi** | `RunOnceAsync` trả `0`; `IsActive` giữ nguyên `true`, 0 thông báo in-app, 0 email. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: SubscriptionReminderWorker (ExecuteAsync/RunOnceAsync). Thiết kế test case chi tiết; chưa chạy thực tế. |

### 160. NOT-SCHEDULE-0160 — SubscriptionReminderWorker — Ma trận mốc thời gian (còn 365 ngày (gói năm mới mua), delta=31536000s, SMTP=bật) [NOT-SCHEDULE-0160]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 160 |
| 2 | **ID/Mã kiểm thử** | NOT-SCHEDULE-0160 |
| 3 | **Tên kiểm thử** | SubscriptionReminderWorker — Ma trận mốc thời gian (còn 365 ngày (gói năm mới mua), delta=31536000s, SMTP=bật) [NOT-SCHEDULE-0160] |
| 4 | **Mô tả kiểm thử** | Xác minh worker tự động nhắc gia hạn trước 3 ngày và thu hồi trạng thái VIP hết hạn (`SubscriptionReminderWorker`): Ma trận mốc thời gian (còn 365 ngày (gói năm mới mua), delta=31536000s, SMTP=bật). |
| 5 | **Môi trường kiểm thử** | Môi trường Worker QA cô lập với đồng hồ UTC cố định (`utcNow` truyền trực tiếp vào `RunOnceAsync`); NotificationDbContext riêng, spy SignalR/FCM/SMTP để đếm chính xác số thông báo phát ra theo từng kỳ `yyyyMMdd` / `yyyyMM` và cửa sổ nhắc hạn 3 ngày; không phụ thuộc đồng hồ hệ thống thực. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp lịch/người nhận: Seed User 2001 (`IsActive=true, Role='MEMBER', SubscriptionEndUtc = utcNow + (31536000s)`), SMTP=bật. 2) Khởi tạo worker với `IServiceScopeFactory` test và gọi `RunOnceAsync` tại mốc UTC cố định: utcNow = 2026-12-19T10:00:00Z. 3) Ghi nhận giá trị số nguyên trả về (số thông báo phát thành công trong chu kỳ). 4) Truy vấn bảng `Notifications`, `NotificationSchedules`/`NotificationRecipients` và spy SignalR/FCM/SMTP: Kiểm tra `Recipients.IsActive`, nội dung số ngày `day/days`, `EventKey` và số lượt gọi SMTP. 5) Gọi lại `RunOnceAsync` thêm lần nữa trong cùng kỳ/cửa sổ để xác nhận chống gửi trùng (idempotency = 0). |
| 7 | **Dữ liệu để kiểm thử** | Seed: Seed User 2001 (`IsActive=true, Role='MEMBER', SubscriptionEndUtc = utcNow + (31536000s)`), SMTP=bật; Clock: `utcNow = 2026-12-19T10:00:00Z`. |
| 8 | **Kết quả mong đợi** | `RunOnceAsync` trả `0`; `IsActive` giữ nguyên `true`, 0 thông báo in-app, 0 email. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: SubscriptionReminderWorker (ExecuteAsync/RunOnceAsync). Thiết kế test case chi tiết; chưa chạy thực tế. |

### 161. NOT-SCHEDULE-0161 — SubscriptionReminderWorker — Chuẩn hóa DateTimeKind.Unspecified trên SubscriptionEndUtc kịch bản #1 [NOT-SCHEDULE-0161]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 161 |
| 2 | **ID/Mã kiểm thử** | NOT-SCHEDULE-0161 |
| 3 | **Tên kiểm thử** | SubscriptionReminderWorker — Chuẩn hóa DateTimeKind.Unspecified trên SubscriptionEndUtc kịch bản #1 [NOT-SCHEDULE-0161] |
| 4 | **Mô tả kiểm thử** | Xác minh worker tự động nhắc gia hạn trước 3 ngày và thu hồi trạng thái VIP hết hạn (`SubscriptionReminderWorker`): Chuẩn hóa DateTimeKind.Unspecified trên SubscriptionEndUtc kịch bản #1. |
| 5 | **Môi trường kiểm thử** | Môi trường Worker QA cô lập với đồng hồ UTC cố định (`utcNow` truyền trực tiếp vào `RunOnceAsync`); NotificationDbContext riêng, spy SignalR/FCM/SMTP để đếm chính xác số thông báo phát ra theo từng kỳ `yyyyMMdd` / `yyyyMM` và cửa sổ nhắc hạn 3 ngày; không phụ thuộc đồng hồ hệ thống thực. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp lịch/người nhận: Seed 1 hội viên có `SubscriptionEndUtc` kiểu `Unspecified` nằm trong cửa sổ 2 ngày. 2) Khởi tạo worker với `IServiceScopeFactory` test và gọi `RunOnceAsync` tại mốc UTC cố định: utcNow = 2026-12-19T12:00:00Z. 3) Ghi nhận giá trị số nguyên trả về (số thông báo phát thành công trong chu kỳ). 4) Truy vấn bảng `Notifications`, `NotificationSchedules`/`NotificationRecipients` và spy SignalR/FCM/SMTP: Kiểm tra `Recipients.IsActive`, nội dung số ngày `day/days`, `EventKey` và số lượt gọi SMTP. 5) Gọi lại `RunOnceAsync` thêm lần nữa trong cùng kỳ/cửa sổ để xác nhận chống gửi trùng (idempotency = 0). |
| 7 | **Dữ liệu để kiểm thử** | Seed: Seed 1 hội viên có `SubscriptionEndUtc` kiểu `Unspecified` nằm trong cửa sổ 2 ngày; Clock: `utcNow = 2026-12-19T12:00:00Z`. |
| 8 | **Kết quả mong đợi** | `DateTime.SpecifyKind(..., DateTimeKind.Utc)` xử lý đúng chuẩn UTC và phát đủ `1` thông báo nhắc hạn không lệch giờ local server. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: SubscriptionReminderWorker (ExecuteAsync/RunOnceAsync). Thiết kế test case chi tiết; chưa chạy thực tế. |

### 162. NOT-SCHEDULE-0162 — SubscriptionReminderWorker — Chuẩn hóa DateTimeKind.Unspecified trên SubscriptionEndUtc kịch bản #2 [NOT-SCHEDULE-0162]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 162 |
| 2 | **ID/Mã kiểm thử** | NOT-SCHEDULE-0162 |
| 3 | **Tên kiểm thử** | SubscriptionReminderWorker — Chuẩn hóa DateTimeKind.Unspecified trên SubscriptionEndUtc kịch bản #2 [NOT-SCHEDULE-0162] |
| 4 | **Mô tả kiểm thử** | Xác minh worker tự động nhắc gia hạn trước 3 ngày và thu hồi trạng thái VIP hết hạn (`SubscriptionReminderWorker`): Chuẩn hóa DateTimeKind.Unspecified trên SubscriptionEndUtc kịch bản #2. |
| 5 | **Môi trường kiểm thử** | Môi trường Worker QA cô lập với đồng hồ UTC cố định (`utcNow` truyền trực tiếp vào `RunOnceAsync`); NotificationDbContext riêng, spy SignalR/FCM/SMTP để đếm chính xác số thông báo phát ra theo từng kỳ `yyyyMMdd` / `yyyyMM` và cửa sổ nhắc hạn 3 ngày; không phụ thuộc đồng hồ hệ thống thực. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp lịch/người nhận: Seed 2 hội viên có `SubscriptionEndUtc` kiểu `Unspecified` nằm trong cửa sổ 3 ngày. 2) Khởi tạo worker với `IServiceScopeFactory` test và gọi `RunOnceAsync` tại mốc UTC cố định: utcNow = 2026-12-19T12:00:00Z. 3) Ghi nhận giá trị số nguyên trả về (số thông báo phát thành công trong chu kỳ). 4) Truy vấn bảng `Notifications`, `NotificationSchedules`/`NotificationRecipients` và spy SignalR/FCM/SMTP: Kiểm tra `Recipients.IsActive`, nội dung số ngày `day/days`, `EventKey` và số lượt gọi SMTP. 5) Gọi lại `RunOnceAsync` thêm lần nữa trong cùng kỳ/cửa sổ để xác nhận chống gửi trùng (idempotency = 0). |
| 7 | **Dữ liệu để kiểm thử** | Seed: Seed 2 hội viên có `SubscriptionEndUtc` kiểu `Unspecified` nằm trong cửa sổ 3 ngày; Clock: `utcNow = 2026-12-19T12:00:00Z`. |
| 8 | **Kết quả mong đợi** | `DateTime.SpecifyKind(..., DateTimeKind.Utc)` xử lý đúng chuẩn UTC và phát đủ `2` thông báo nhắc hạn không lệch giờ local server. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: SubscriptionReminderWorker (ExecuteAsync/RunOnceAsync). Thiết kế test case chi tiết; chưa chạy thực tế. |

### 163. NOT-SCHEDULE-0163 — SubscriptionReminderWorker — Chuẩn hóa DateTimeKind.Unspecified trên SubscriptionEndUtc kịch bản #3 [NOT-SCHEDULE-0163]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 163 |
| 2 | **ID/Mã kiểm thử** | NOT-SCHEDULE-0163 |
| 3 | **Tên kiểm thử** | SubscriptionReminderWorker — Chuẩn hóa DateTimeKind.Unspecified trên SubscriptionEndUtc kịch bản #3 [NOT-SCHEDULE-0163] |
| 4 | **Mô tả kiểm thử** | Xác minh worker tự động nhắc gia hạn trước 3 ngày và thu hồi trạng thái VIP hết hạn (`SubscriptionReminderWorker`): Chuẩn hóa DateTimeKind.Unspecified trên SubscriptionEndUtc kịch bản #3. |
| 5 | **Môi trường kiểm thử** | Môi trường Worker QA cô lập với đồng hồ UTC cố định (`utcNow` truyền trực tiếp vào `RunOnceAsync`); NotificationDbContext riêng, spy SignalR/FCM/SMTP để đếm chính xác số thông báo phát ra theo từng kỳ `yyyyMMdd` / `yyyyMM` và cửa sổ nhắc hạn 3 ngày; không phụ thuộc đồng hồ hệ thống thực. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp lịch/người nhận: Seed 3 hội viên có `SubscriptionEndUtc` kiểu `Unspecified` nằm trong cửa sổ 1 ngày. 2) Khởi tạo worker với `IServiceScopeFactory` test và gọi `RunOnceAsync` tại mốc UTC cố định: utcNow = 2026-12-19T12:00:00Z. 3) Ghi nhận giá trị số nguyên trả về (số thông báo phát thành công trong chu kỳ). 4) Truy vấn bảng `Notifications`, `NotificationSchedules`/`NotificationRecipients` và spy SignalR/FCM/SMTP: Kiểm tra `Recipients.IsActive`, nội dung số ngày `day/days`, `EventKey` và số lượt gọi SMTP. 5) Gọi lại `RunOnceAsync` thêm lần nữa trong cùng kỳ/cửa sổ để xác nhận chống gửi trùng (idempotency = 0). |
| 7 | **Dữ liệu để kiểm thử** | Seed: Seed 3 hội viên có `SubscriptionEndUtc` kiểu `Unspecified` nằm trong cửa sổ 1 ngày; Clock: `utcNow = 2026-12-19T12:00:00Z`. |
| 8 | **Kết quả mong đợi** | `DateTime.SpecifyKind(..., DateTimeKind.Utc)` xử lý đúng chuẩn UTC và phát đủ `3` thông báo nhắc hạn không lệch giờ local server. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: SubscriptionReminderWorker (ExecuteAsync/RunOnceAsync). Thiết kế test case chi tiết; chưa chạy thực tế. |

### 164. NOT-SCHEDULE-0164 — SubscriptionReminderWorker — Chuẩn hóa DateTimeKind.Unspecified trên SubscriptionEndUtc kịch bản #4 [NOT-SCHEDULE-0164]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 164 |
| 2 | **ID/Mã kiểm thử** | NOT-SCHEDULE-0164 |
| 3 | **Tên kiểm thử** | SubscriptionReminderWorker — Chuẩn hóa DateTimeKind.Unspecified trên SubscriptionEndUtc kịch bản #4 [NOT-SCHEDULE-0164] |
| 4 | **Mô tả kiểm thử** | Xác minh worker tự động nhắc gia hạn trước 3 ngày và thu hồi trạng thái VIP hết hạn (`SubscriptionReminderWorker`): Chuẩn hóa DateTimeKind.Unspecified trên SubscriptionEndUtc kịch bản #4. |
| 5 | **Môi trường kiểm thử** | Môi trường Worker QA cô lập với đồng hồ UTC cố định (`utcNow` truyền trực tiếp vào `RunOnceAsync`); NotificationDbContext riêng, spy SignalR/FCM/SMTP để đếm chính xác số thông báo phát ra theo từng kỳ `yyyyMMdd` / `yyyyMM` và cửa sổ nhắc hạn 3 ngày; không phụ thuộc đồng hồ hệ thống thực. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp lịch/người nhận: Seed 4 hội viên có `SubscriptionEndUtc` kiểu `Unspecified` nằm trong cửa sổ 2 ngày. 2) Khởi tạo worker với `IServiceScopeFactory` test và gọi `RunOnceAsync` tại mốc UTC cố định: utcNow = 2026-12-19T12:00:00Z. 3) Ghi nhận giá trị số nguyên trả về (số thông báo phát thành công trong chu kỳ). 4) Truy vấn bảng `Notifications`, `NotificationSchedules`/`NotificationRecipients` và spy SignalR/FCM/SMTP: Kiểm tra `Recipients.IsActive`, nội dung số ngày `day/days`, `EventKey` và số lượt gọi SMTP. 5) Gọi lại `RunOnceAsync` thêm lần nữa trong cùng kỳ/cửa sổ để xác nhận chống gửi trùng (idempotency = 0). |
| 7 | **Dữ liệu để kiểm thử** | Seed: Seed 4 hội viên có `SubscriptionEndUtc` kiểu `Unspecified` nằm trong cửa sổ 2 ngày; Clock: `utcNow = 2026-12-19T12:00:00Z`. |
| 8 | **Kết quả mong đợi** | `DateTime.SpecifyKind(..., DateTimeKind.Utc)` xử lý đúng chuẩn UTC và phát đủ `4` thông báo nhắc hạn không lệch giờ local server. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: SubscriptionReminderWorker (ExecuteAsync/RunOnceAsync). Thiết kế test case chi tiết; chưa chạy thực tế. |

### 165. NOT-SCHEDULE-0165 — SubscriptionReminderWorker — Chuẩn hóa DateTimeKind.Unspecified trên SubscriptionEndUtc kịch bản #5 [NOT-SCHEDULE-0165]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 165 |
| 2 | **ID/Mã kiểm thử** | NOT-SCHEDULE-0165 |
| 3 | **Tên kiểm thử** | SubscriptionReminderWorker — Chuẩn hóa DateTimeKind.Unspecified trên SubscriptionEndUtc kịch bản #5 [NOT-SCHEDULE-0165] |
| 4 | **Mô tả kiểm thử** | Xác minh worker tự động nhắc gia hạn trước 3 ngày và thu hồi trạng thái VIP hết hạn (`SubscriptionReminderWorker`): Chuẩn hóa DateTimeKind.Unspecified trên SubscriptionEndUtc kịch bản #5. |
| 5 | **Môi trường kiểm thử** | Môi trường Worker QA cô lập với đồng hồ UTC cố định (`utcNow` truyền trực tiếp vào `RunOnceAsync`); NotificationDbContext riêng, spy SignalR/FCM/SMTP để đếm chính xác số thông báo phát ra theo từng kỳ `yyyyMMdd` / `yyyyMM` và cửa sổ nhắc hạn 3 ngày; không phụ thuộc đồng hồ hệ thống thực. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp lịch/người nhận: Seed 5 hội viên có `SubscriptionEndUtc` kiểu `Unspecified` nằm trong cửa sổ 3 ngày. 2) Khởi tạo worker với `IServiceScopeFactory` test và gọi `RunOnceAsync` tại mốc UTC cố định: utcNow = 2026-12-19T12:00:00Z. 3) Ghi nhận giá trị số nguyên trả về (số thông báo phát thành công trong chu kỳ). 4) Truy vấn bảng `Notifications`, `NotificationSchedules`/`NotificationRecipients` và spy SignalR/FCM/SMTP: Kiểm tra `Recipients.IsActive`, nội dung số ngày `day/days`, `EventKey` và số lượt gọi SMTP. 5) Gọi lại `RunOnceAsync` thêm lần nữa trong cùng kỳ/cửa sổ để xác nhận chống gửi trùng (idempotency = 0). |
| 7 | **Dữ liệu để kiểm thử** | Seed: Seed 5 hội viên có `SubscriptionEndUtc` kiểu `Unspecified` nằm trong cửa sổ 3 ngày; Clock: `utcNow = 2026-12-19T12:00:00Z`. |
| 8 | **Kết quả mong đợi** | `DateTime.SpecifyKind(..., DateTimeKind.Utc)` xử lý đúng chuẩn UTC và phát đủ `5` thông báo nhắc hạn không lệch giờ local server. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: SubscriptionReminderWorker (ExecuteAsync/RunOnceAsync). Thiết kế test case chi tiết; chưa chạy thực tế. |

### 166. NOT-SCHEDULE-0166 — SubscriptionReminderWorker — Chuẩn hóa DateTimeKind.Unspecified trên SubscriptionEndUtc kịch bản #6 [NOT-SCHEDULE-0166]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 166 |
| 2 | **ID/Mã kiểm thử** | NOT-SCHEDULE-0166 |
| 3 | **Tên kiểm thử** | SubscriptionReminderWorker — Chuẩn hóa DateTimeKind.Unspecified trên SubscriptionEndUtc kịch bản #6 [NOT-SCHEDULE-0166] |
| 4 | **Mô tả kiểm thử** | Xác minh worker tự động nhắc gia hạn trước 3 ngày và thu hồi trạng thái VIP hết hạn (`SubscriptionReminderWorker`): Chuẩn hóa DateTimeKind.Unspecified trên SubscriptionEndUtc kịch bản #6. |
| 5 | **Môi trường kiểm thử** | Môi trường Worker QA cô lập với đồng hồ UTC cố định (`utcNow` truyền trực tiếp vào `RunOnceAsync`); NotificationDbContext riêng, spy SignalR/FCM/SMTP để đếm chính xác số thông báo phát ra theo từng kỳ `yyyyMMdd` / `yyyyMM` và cửa sổ nhắc hạn 3 ngày; không phụ thuộc đồng hồ hệ thống thực. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp lịch/người nhận: Seed 6 hội viên có `SubscriptionEndUtc` kiểu `Unspecified` nằm trong cửa sổ 1 ngày. 2) Khởi tạo worker với `IServiceScopeFactory` test và gọi `RunOnceAsync` tại mốc UTC cố định: utcNow = 2026-12-19T12:00:00Z. 3) Ghi nhận giá trị số nguyên trả về (số thông báo phát thành công trong chu kỳ). 4) Truy vấn bảng `Notifications`, `NotificationSchedules`/`NotificationRecipients` và spy SignalR/FCM/SMTP: Kiểm tra `Recipients.IsActive`, nội dung số ngày `day/days`, `EventKey` và số lượt gọi SMTP. 5) Gọi lại `RunOnceAsync` thêm lần nữa trong cùng kỳ/cửa sổ để xác nhận chống gửi trùng (idempotency = 0). |
| 7 | **Dữ liệu để kiểm thử** | Seed: Seed 6 hội viên có `SubscriptionEndUtc` kiểu `Unspecified` nằm trong cửa sổ 1 ngày; Clock: `utcNow = 2026-12-19T12:00:00Z`. |
| 8 | **Kết quả mong đợi** | `DateTime.SpecifyKind(..., DateTimeKind.Utc)` xử lý đúng chuẩn UTC và phát đủ `6` thông báo nhắc hạn không lệch giờ local server. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: SubscriptionReminderWorker (ExecuteAsync/RunOnceAsync). Thiết kế test case chi tiết; chưa chạy thực tế. |

### 167. NOT-SCHEDULE-0167 — SubscriptionReminderWorker — Chuẩn hóa DateTimeKind.Unspecified trên SubscriptionEndUtc kịch bản #7 [NOT-SCHEDULE-0167]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 167 |
| 2 | **ID/Mã kiểm thử** | NOT-SCHEDULE-0167 |
| 3 | **Tên kiểm thử** | SubscriptionReminderWorker — Chuẩn hóa DateTimeKind.Unspecified trên SubscriptionEndUtc kịch bản #7 [NOT-SCHEDULE-0167] |
| 4 | **Mô tả kiểm thử** | Xác minh worker tự động nhắc gia hạn trước 3 ngày và thu hồi trạng thái VIP hết hạn (`SubscriptionReminderWorker`): Chuẩn hóa DateTimeKind.Unspecified trên SubscriptionEndUtc kịch bản #7. |
| 5 | **Môi trường kiểm thử** | Môi trường Worker QA cô lập với đồng hồ UTC cố định (`utcNow` truyền trực tiếp vào `RunOnceAsync`); NotificationDbContext riêng, spy SignalR/FCM/SMTP để đếm chính xác số thông báo phát ra theo từng kỳ `yyyyMMdd` / `yyyyMM` và cửa sổ nhắc hạn 3 ngày; không phụ thuộc đồng hồ hệ thống thực. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp lịch/người nhận: Seed 7 hội viên có `SubscriptionEndUtc` kiểu `Unspecified` nằm trong cửa sổ 2 ngày. 2) Khởi tạo worker với `IServiceScopeFactory` test và gọi `RunOnceAsync` tại mốc UTC cố định: utcNow = 2026-12-19T12:00:00Z. 3) Ghi nhận giá trị số nguyên trả về (số thông báo phát thành công trong chu kỳ). 4) Truy vấn bảng `Notifications`, `NotificationSchedules`/`NotificationRecipients` và spy SignalR/FCM/SMTP: Kiểm tra `Recipients.IsActive`, nội dung số ngày `day/days`, `EventKey` và số lượt gọi SMTP. 5) Gọi lại `RunOnceAsync` thêm lần nữa trong cùng kỳ/cửa sổ để xác nhận chống gửi trùng (idempotency = 0). |
| 7 | **Dữ liệu để kiểm thử** | Seed: Seed 7 hội viên có `SubscriptionEndUtc` kiểu `Unspecified` nằm trong cửa sổ 2 ngày; Clock: `utcNow = 2026-12-19T12:00:00Z`. |
| 8 | **Kết quả mong đợi** | `DateTime.SpecifyKind(..., DateTimeKind.Utc)` xử lý đúng chuẩn UTC và phát đủ `7` thông báo nhắc hạn không lệch giờ local server. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: SubscriptionReminderWorker (ExecuteAsync/RunOnceAsync). Thiết kế test case chi tiết; chưa chạy thực tế. |

### 168. NOT-SCHEDULE-0168 — SubscriptionReminderWorker — Chuẩn hóa DateTimeKind.Unspecified trên SubscriptionEndUtc kịch bản #8 [NOT-SCHEDULE-0168]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 168 |
| 2 | **ID/Mã kiểm thử** | NOT-SCHEDULE-0168 |
| 3 | **Tên kiểm thử** | SubscriptionReminderWorker — Chuẩn hóa DateTimeKind.Unspecified trên SubscriptionEndUtc kịch bản #8 [NOT-SCHEDULE-0168] |
| 4 | **Mô tả kiểm thử** | Xác minh worker tự động nhắc gia hạn trước 3 ngày và thu hồi trạng thái VIP hết hạn (`SubscriptionReminderWorker`): Chuẩn hóa DateTimeKind.Unspecified trên SubscriptionEndUtc kịch bản #8. |
| 5 | **Môi trường kiểm thử** | Môi trường Worker QA cô lập với đồng hồ UTC cố định (`utcNow` truyền trực tiếp vào `RunOnceAsync`); NotificationDbContext riêng, spy SignalR/FCM/SMTP để đếm chính xác số thông báo phát ra theo từng kỳ `yyyyMMdd` / `yyyyMM` và cửa sổ nhắc hạn 3 ngày; không phụ thuộc đồng hồ hệ thống thực. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp lịch/người nhận: Seed 8 hội viên có `SubscriptionEndUtc` kiểu `Unspecified` nằm trong cửa sổ 3 ngày. 2) Khởi tạo worker với `IServiceScopeFactory` test và gọi `RunOnceAsync` tại mốc UTC cố định: utcNow = 2026-12-19T12:00:00Z. 3) Ghi nhận giá trị số nguyên trả về (số thông báo phát thành công trong chu kỳ). 4) Truy vấn bảng `Notifications`, `NotificationSchedules`/`NotificationRecipients` và spy SignalR/FCM/SMTP: Kiểm tra `Recipients.IsActive`, nội dung số ngày `day/days`, `EventKey` và số lượt gọi SMTP. 5) Gọi lại `RunOnceAsync` thêm lần nữa trong cùng kỳ/cửa sổ để xác nhận chống gửi trùng (idempotency = 0). |
| 7 | **Dữ liệu để kiểm thử** | Seed: Seed 8 hội viên có `SubscriptionEndUtc` kiểu `Unspecified` nằm trong cửa sổ 3 ngày; Clock: `utcNow = 2026-12-19T12:00:00Z`. |
| 8 | **Kết quả mong đợi** | `DateTime.SpecifyKind(..., DateTimeKind.Utc)` xử lý đúng chuẩn UTC và phát đủ `8` thông báo nhắc hạn không lệch giờ local server. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: SubscriptionReminderWorker (ExecuteAsync/RunOnceAsync). Thiết kế test case chi tiết; chưa chạy thực tế. |

### 169. NOT-SCHEDULE-0169 — SubscriptionReminderWorker — Chuẩn hóa DateTimeKind.Unspecified trên SubscriptionEndUtc kịch bản #9 [NOT-SCHEDULE-0169]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 169 |
| 2 | **ID/Mã kiểm thử** | NOT-SCHEDULE-0169 |
| 3 | **Tên kiểm thử** | SubscriptionReminderWorker — Chuẩn hóa DateTimeKind.Unspecified trên SubscriptionEndUtc kịch bản #9 [NOT-SCHEDULE-0169] |
| 4 | **Mô tả kiểm thử** | Xác minh worker tự động nhắc gia hạn trước 3 ngày và thu hồi trạng thái VIP hết hạn (`SubscriptionReminderWorker`): Chuẩn hóa DateTimeKind.Unspecified trên SubscriptionEndUtc kịch bản #9. |
| 5 | **Môi trường kiểm thử** | Môi trường Worker QA cô lập với đồng hồ UTC cố định (`utcNow` truyền trực tiếp vào `RunOnceAsync`); NotificationDbContext riêng, spy SignalR/FCM/SMTP để đếm chính xác số thông báo phát ra theo từng kỳ `yyyyMMdd` / `yyyyMM` và cửa sổ nhắc hạn 3 ngày; không phụ thuộc đồng hồ hệ thống thực. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp lịch/người nhận: Seed 9 hội viên có `SubscriptionEndUtc` kiểu `Unspecified` nằm trong cửa sổ 1 ngày. 2) Khởi tạo worker với `IServiceScopeFactory` test và gọi `RunOnceAsync` tại mốc UTC cố định: utcNow = 2026-12-19T12:00:00Z. 3) Ghi nhận giá trị số nguyên trả về (số thông báo phát thành công trong chu kỳ). 4) Truy vấn bảng `Notifications`, `NotificationSchedules`/`NotificationRecipients` và spy SignalR/FCM/SMTP: Kiểm tra `Recipients.IsActive`, nội dung số ngày `day/days`, `EventKey` và số lượt gọi SMTP. 5) Gọi lại `RunOnceAsync` thêm lần nữa trong cùng kỳ/cửa sổ để xác nhận chống gửi trùng (idempotency = 0). |
| 7 | **Dữ liệu để kiểm thử** | Seed: Seed 9 hội viên có `SubscriptionEndUtc` kiểu `Unspecified` nằm trong cửa sổ 1 ngày; Clock: `utcNow = 2026-12-19T12:00:00Z`. |
| 8 | **Kết quả mong đợi** | `DateTime.SpecifyKind(..., DateTimeKind.Utc)` xử lý đúng chuẩn UTC và phát đủ `9` thông báo nhắc hạn không lệch giờ local server. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: SubscriptionReminderWorker (ExecuteAsync/RunOnceAsync). Thiết kế test case chi tiết; chưa chạy thực tế. |

### 170. NOT-SCHEDULE-0170 — SubscriptionReminderWorker — Chuẩn hóa DateTimeKind.Unspecified trên SubscriptionEndUtc kịch bản #10 [NOT-SCHEDULE-0170]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 170 |
| 2 | **ID/Mã kiểm thử** | NOT-SCHEDULE-0170 |
| 3 | **Tên kiểm thử** | SubscriptionReminderWorker — Chuẩn hóa DateTimeKind.Unspecified trên SubscriptionEndUtc kịch bản #10 [NOT-SCHEDULE-0170] |
| 4 | **Mô tả kiểm thử** | Xác minh worker tự động nhắc gia hạn trước 3 ngày và thu hồi trạng thái VIP hết hạn (`SubscriptionReminderWorker`): Chuẩn hóa DateTimeKind.Unspecified trên SubscriptionEndUtc kịch bản #10. |
| 5 | **Môi trường kiểm thử** | Môi trường Worker QA cô lập với đồng hồ UTC cố định (`utcNow` truyền trực tiếp vào `RunOnceAsync`); NotificationDbContext riêng, spy SignalR/FCM/SMTP để đếm chính xác số thông báo phát ra theo từng kỳ `yyyyMMdd` / `yyyyMM` và cửa sổ nhắc hạn 3 ngày; không phụ thuộc đồng hồ hệ thống thực. |
| 6 | **Các bước thực hiện** | 1) Khởi tạo NotificationDbContext sạch và nạp lịch/người nhận: Seed 10 hội viên có `SubscriptionEndUtc` kiểu `Unspecified` nằm trong cửa sổ 2 ngày. 2) Khởi tạo worker với `IServiceScopeFactory` test và gọi `RunOnceAsync` tại mốc UTC cố định: utcNow = 2026-12-19T12:00:00Z. 3) Ghi nhận giá trị số nguyên trả về (số thông báo phát thành công trong chu kỳ). 4) Truy vấn bảng `Notifications`, `NotificationSchedules`/`NotificationRecipients` và spy SignalR/FCM/SMTP: Kiểm tra `Recipients.IsActive`, nội dung số ngày `day/days`, `EventKey` và số lượt gọi SMTP. 5) Gọi lại `RunOnceAsync` thêm lần nữa trong cùng kỳ/cửa sổ để xác nhận chống gửi trùng (idempotency = 0). |
| 7 | **Dữ liệu để kiểm thử** | Seed: Seed 10 hội viên có `SubscriptionEndUtc` kiểu `Unspecified` nằm trong cửa sổ 2 ngày; Clock: `utcNow = 2026-12-19T12:00:00Z`. |
| 8 | **Kết quả mong đợi** | `DateTime.SpecifyKind(..., DateTimeKind.Utc)` xử lý đúng chuẩn UTC và phát đủ `10` thông báo nhắc hạn không lệch giờ local server. |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Minor |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: SubscriptionReminderWorker (ExecuteAsync/RunOnceAsync). Thiết kế test case chi tiết; chưa chạy thực tế. |
